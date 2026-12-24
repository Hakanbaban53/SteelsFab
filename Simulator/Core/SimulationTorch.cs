using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Xml.Linq;
using Avalonia.Media;
using SteelsCAM.CadCam.Shared.Graphics.Scene3D;
using Vector = Avalonia.Vector;

namespace SteelsCAM.Simulator.Core
{
    internal sealed class SimulationTorch
    {
        private static readonly Vector3 HeadPivot = new(.08361f, .07401f, 0);
        private static readonly Vector3 HeadAxis = Vector3.Normalize(new Vector3(.09866f, .08914f, 0) - HeadPivot);
        private static readonly Matrix4x4 DefaultRotation = Matrix4x4.CreateRotationX(MathF.PI / 2) * Matrix4x4.CreateRotationZ(MathF.PI);
        private static readonly SceneMaterial BeamFront = SceneMaterial.Emissive(Color.FromRgb(255, 182, 86));
        private static readonly SceneMaterial BeamBack = new(SceneMaterial.LinearRgb(Colors.LightBlue), default, Vector3.One, 100);

        private readonly SceneMeshInstance[] mount;
        private readonly SceneMeshInstance[] head;
        private readonly SceneLight[] worldLights;
        private readonly SceneLight[] bodyLights;
        private readonly SceneLight[] headLights;
        private readonly SceneMesh beam;

        internal static SimulationTorch Model { get; } = new();
        internal Vector3 Ambient { get; }

        private SimulationTorch()
        {
            using Stream resource = typeof(SimulationTorch).Assembly.GetManifestResourceStream("SteelsCAM.Simulator.SimulationTorch.xml")
                ?? throw new InvalidOperationException("SimulationTorch.xml");
            XElement model = XDocument.Load(resource).Root!;
            XElement world = model.Element("World")!;
            XElement body = model.Element("Body")!;
            XElement headElement = model.Element("Head")!;
            XElement mountElement = body.Element("Mount")!;
            float[] matrix = [.. Values(mountElement.Attribute("transform")!.Value).Select(Number)];
            Matrix4x4 mountTransform = new(matrix[0], matrix[1], matrix[2], matrix[3],
                matrix[4], matrix[5], matrix[6], matrix[7], matrix[8], matrix[9], matrix[10], matrix[11],
                matrix[12], matrix[13], matrix[14], matrix[15]);
            mount = ReadMeshes(mountElement, mountTransform);
            head = ReadMeshes(headElement, Matrix4x4.Identity);
            worldLights = ReadLights(world);
            bodyLights = ReadLights(body);
            headLights = ReadLights(headElement);
            foreach (XElement light in model.Descendants("Light").Where(light => light.Attribute("direction") == null))
            {
                Ambient += ReadColor(light, "color");
            }

            (Vector3[] positions, int[] triangles) = SimulationBeamMesh.Create();
            beam = new SceneMesh(positions, [], triangles);
        }

        internal static Matrix4x4 HeadRotation(double angle)
        {
            return Matrix4x4.CreateTranslation(-HeadPivot) * Matrix4x4.CreateFromAxisAngle(HeadAxis, Radians(angle)) * Matrix4x4.CreateTranslation(HeadPivot);
        }

        internal static Matrix4x4 AzimuthRotation(double angle)
        {
            return Matrix4x4.CreateRotationZ(Radians(angle));
        }

        private static Matrix4x4 BodyOrientation(double scale, double azimuth)
        {
            return DefaultRotation * AzimuthRotation(azimuth) * Matrix4x4.CreateScale((float)scale);
        }

        internal static Vector3 CutDirection(double azimuth, double tilt)
        {
            return Vector3.TransformNormal(-Vector3.UnitY, HeadRotation(tilt) * BodyOrientation(1, azimuth));
        }

        internal static Vector BodyOffsetAtContact(double height, double scale, double azimuth, double tilt)
        {
            if (tilt == 0)
            {
                return default;
            }

            Matrix4x4 head = HeadRotation(tilt) * BodyOrientation(scale, azimuth);
            Vector3 nozzle = head.Translation;
            Vector3 axis = Vector3.TransformNormal(-Vector3.UnitY, head);
            if (axis.Z >= -.0001 * scale)
            {
                return default;
            }
            // Translate the mount so the transformed nozzle axis intersects the programmed entry.
            double travel = -(height + nozzle.Z) / axis.Z;
            return new Vector(-nozzle.X - (axis.X * travel), -nozzle.Y - (axis.Y * travel));
        }

        internal void AddToScene(List<SceneMeshInstance> meshes, List<SceneLight> lights,
            Vector3 position, double scale, double azimuth, double tilt, bool beamVisible, double sheetTopZ, double beamDiameter)
        {
            Matrix4x4 bodyTransform = BodyOrientation(scale, azimuth) * Matrix4x4.CreateTranslation(position);
            Matrix4x4 headTransform = HeadRotation(tilt) * bodyTransform;
            foreach (SceneMeshInstance part in mount)
            {
                meshes.Add(part with { Transform = part.Transform * bodyTransform });
            }

            foreach (SceneMeshInstance part in head)
            {
                meshes.Add(part with { Transform = headTransform });
            }

            if (beamVisible)
            {
                float nozzleZ = headTransform.Translation.Z;
                float directionZ = -headTransform.M23;
                // The lowest point of the tilted rim must stop at the top face.
                double rimDepth = beamDiameter / 2 * Math.Sqrt((headTransform.M13 * headTransform.M13) + (headTransform.M33 * headTransform.M33));
                if (nozzleZ > sheetTopZ + rimDepth && directionZ < -.0001 * scale)
                {
                    float length = (float)((sheetTopZ + rimDepth - nozzleZ) / directionZ);
                    Matrix4x4 beamTransform = Matrix4x4.CreateScale((float)beamDiameter, length, (float)beamDiameter) * headTransform;
                    meshes.Add(new SceneMeshInstance(beam, beamTransform, BeamFront, BeamBack));
                }
            }

            lights.AddRange(worldLights);
            AddLights(bodyLights, bodyTransform);
            AddLights(headLights, headTransform);

            void AddLights(SceneLight[] source, Matrix4x4 transform)
            {
                foreach (SceneLight light in source)
                {
                    lights.Add(light with { Direction = Vector3.Normalize(Vector3.TransformNormal(light.Direction, transform)) });
                }
            }
        }

        private static SceneMeshInstance[] ReadMeshes(XElement group, Matrix4x4 transform)
        {
            return [.. group.Elements("Mesh").Select(part =>
            {
                SceneMesh mesh = new([.. Values(part.Attribute("positions")!.Value).Select(Vector)],
                    [.. Values(part.Attribute("normals")!.Value).Select(Vector)],
                    [.. Values(part.Attribute("indices")!.Value).Select(value => int.Parse(value, CultureInfo.InvariantCulture))]);
                SceneMaterial material = new(ReadColor(part, "diffuse"), default, ReadColor(part, "specular"),
                    Number(part.Attribute("shininess")!.Value));
                return new SceneMeshInstance(mesh, transform, material, null);
            })];
        }

        private static SceneLight[] ReadLights(XElement group)
        {
            return [.. group.Elements("Light").Where(light => light.Attribute("direction") != null).Select(light => new SceneLight(Vector3.Normalize(-Vector(light.Attribute("direction")!.Value)), ReadColor(light, "color")))];
        }

        private static Vector3 ReadColor(XElement element, string attribute)
        {
            return SceneMaterial.LinearRgb(Color.Parse(element.Attribute(attribute)!.Value));
        }

        private static string[] Values(string value)
        {
            return value.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        }

        private static Vector3 Vector(string value)
        {
            string[] components = value.Split(',');
            return new Vector3(Number(components[0]), Number(components[1]), Number(components[2]));
        }

        private static float Number(string value)
        {
            return float.Parse(value, NumberStyles.Float, CultureInfo.InvariantCulture);
        }

        private static float Radians(double angle)
        {
            return (float)(angle * (Math.PI / 180));
        }
    }
}
