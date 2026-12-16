using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

namespace SteelsCAM.Pipe;

internal static class PipeTemplateModel
{
    internal static PipePreviewPart[] Build(int template, double[] values, IEnumerable<VesselRadialPipes> radial,
        IEnumerable<ExpertPipes> expert)
    {
        float radius = (float)(values[1] * .5);
        switch (template)
        {
            case 1:
            {
                float setback = radius / (float)Math.Tan(Radians(values[2] * .5));
                var first = -Vector3.UnitX;
                var second = Direction(180 - values[2]);
                var joint = second - first;
                return new[] { Tube(Vector3.Zero, first * ((float)values[3] - setback), radius, 0, startPlane: joint),
                    Tube(Vector3.Zero, second * ((float)values[4] - setback), radius, 1, startPlane: joint) };
            }
            case 2:
                return new[] { Tube(Vector3.Zero, Vector3.UnitY * (float)values[2], radius, 0) };
            case 3:
                return SegmentedElbow(radius, values[2], (int)values[3], values[4], values[5], values[6]);
            case 4:
                return YJoint(radius, values[2], values[3], values[4], values[5], values[6]);
            case 5:
            case 6:
                return SaddleAssembly(radius, values[2], values[3], values[4], values[5], template == 6 ? 90 : values[6],
                    template == 6 ? 0 : values[7]);
            case 7:
            {
                float length = (float)(values[2] - radius * Math.Tan(Radians(values[3])));
                var plane = Direction(90 + values[3]);
                var contact = Vector3.UnitY * length;
                var pipe = Tube(Vector3.Zero, contact, radius, 1, endPlane: plane);
                return new[] { PipePreviewPart.SurfaceAround(pipe, contact, plane), pipe };
            }
            case 8:
                return RadialAssembly(radius, values[8] + values[9], new[]
                {
                    (values[10], values[5], values[8], values[2], 0.0),
                    (values[10], values[6], values[8], values[3], 0.0),
                    (values[10], values[7], values[8], values[4], 0.0)
                });
            case 9:
                return RadialVessel(values[1] * .5, values[2], radial);
            case 10:
                return RadialAssembly(radius, values[2], expert.Select(branch => (branch.pipediameter, branch.pipelength,
                    branch.offsetlengthK, branch.zaxisangleW, branch.radialangleVz)));
            case 12:
                return new[] { new PipePreviewPart(Vector3.Zero, Vector3.UnitY * (float)values[3], (float)values[2] * .5f, radius, 0, 0) };
            default:
                return Array.Empty<PipePreviewPart>();
        }
    }

    private static PipePreviewPart[] SegmentedElbow(float radius, double angle, int gores, double first, double last, double bendRadius)
    {
        double increment = angle / (gores + 1);
        double halfTurn = Radians(increment * .5);
        double setback = radius * Math.Tan(halfTurn);
        double middleLength = 2 * ((bendRadius + radius) * Math.Sin(halfTurn) - setback);
        var result = new PipePreviewPart[gores + 2];
        var cursor = Vector3.Zero;
        for (int i = 0; i < result.Length; i++)
        {
            var axis = Direction(increment * i);
            bool firstPart = i == 0;
            bool lastPart = i == result.Length - 1;
            float length = (float)(firstPart ? first - setback : lastPart ? last - setback : middleLength);
            var next = cursor + axis * length;
            result[i] = Tube(cursor, next, radius, firstPart ? 0 : lastPart ? 2 : 1,
                firstPart ? null : Direction(increment * (i - .5)), lastPart ? null : Direction(increment * (i + .5)));
            cursor = next;
        }
        return result;
    }

    private static PipePreviewPart[] YJoint(float radius, double lengthA, double lengthB, double lengthC, double angle1, double angle2)
    {
        var stem = Direction(-90);
        var branchB = Direction(-90 + angle1);
        var branchC = Direction(-90 - angle2);
        return new[] { Branch(stem, branchB, branchC, lengthA, 0), Branch(branchB, stem, branchC, lengthB, 1),
            Branch(branchC, stem, branchB, lengthC, 2) };

        PipePreviewPart Branch(Vector3 axis, Vector3 firstNeighbor, Vector3 secondNeighbor, double length, int color)
        {
            var firstPlane = axis - firstNeighbor;
            var secondPlane = axis - secondNeighbor;
            return Tube(Vector3.Zero, axis * (float)length, radius, color, attach: point =>
            {
                float first = -Vector3.Dot(firstPlane, point) / Vector3.Dot(firstPlane, axis);
                float second = -Vector3.Dot(secondPlane, point) / Vector3.Dot(secondPlane, axis);
                return point + axis * Math.Max(first, second);
            });
        }
    }

    private static PipePreviewPart[] SaddleAssembly(float radius, double branchDiameter, double branchLength,
        double before, double after, double angle, double offset)
    {
        var center = new Vector3((float)before, 0, (float)offset);
        var branch = new PipePreviewBranch(center, Direction(angle), (float)branchLength, (float)branchDiameter * .5f, 0, 1, 1);
        return Assemble(Vector3.Zero, Vector3.UnitX * (float)(before + after), radius, 0, new[] { branch });
    }

    private static PipePreviewPart[] RadialAssembly(float radius, double length,
        IEnumerable<(double Diameter, double Length, double Station, double Angle, double Rotation)> branches)
    {
        var legs = new List<PipePreviewBranch>();
        foreach (var branch in branches)
        {
            double rotation = Radians(branch.Rotation);
            var radial = new Vector3(0, (float)Math.Cos(rotation), (float)Math.Sin(rotation));
            double angle = Radians(branch.Angle);
            var axis = Vector3.UnitX * (float)Math.Cos(angle) + radial * (float)Math.Sin(angle);
            var center = Vector3.UnitX * (float)branch.Station;
            legs.Add(new PipePreviewBranch(center, axis, (float)branch.Length, (float)branch.Diameter * .5f,
                0, 1 + legs.Count % 3, legs.Count + 1));
        }
        return Assemble(Vector3.Zero, Vector3.UnitX * (float)length, radius, 0, legs);
    }

    private static PipePreviewPart[] RadialVessel(double radius, double length, IEnumerable<VesselRadialPipes> branches)
    {
        var legs = branches.Select((branch, index) =>
        {
            var cut = new RadialVesselCut(radius, branch);
            var radial = new Vector3(0, (float)Math.Cos(cut.Azimuth), (float)Math.Sin(cut.Azimuth));
            var axis = -Vector3.UnitX * (float)Math.Cos(cut.Angle) + radial * (float)Math.Sin(cut.Angle);
            var center = Vector3.UnitX * (float)cut.Station;
            return new PipePreviewBranch(center, axis, (float)cut.FreeEnd, (float)cut.BranchRadius, 0, 1 + index % 3, index + 1);
        }).ToArray();
        return Assemble(Vector3.Zero, Vector3.UnitX * (float)length, (float)radius, 0, legs);
    }

    internal static PipePreviewPart[] Assemble(Vector3 start, Vector3 end, float radius, float wall,
        IReadOnlyList<PipePreviewBranch> branches, PipePreviewPart secondary = null,
        Func<PipePreviewBranch, Vector3, float> endStation = null)
    {
        var axis = Vector3.Normalize(end - start);
        var model = new List<PipePreviewPart> { CutTube(start, end, radius, wall, 0, branches) };
        if (secondary != null)
            model.Add(secondary);
        foreach (var branch in branches)
        {
            var neighbours = branches.Where(other => other.Key != branch.Key && MayIntersect(branch, other)).ToArray();
            Func<Vector3, float> branchEnd = endStation == null ? null : point => endStation(branch, point);
            model.Add(Saddle(start, axis, radius, branch.Origin, branch.Axis, branch.Length,
                branch.Radius, branch.Material, branch.Wall, branch.Key, neighbours, branchEnd));
        }
        return model.ToArray();
    }

    private static bool MayIntersect(PipePreviewBranch first, PipePreviewBranch second)
    {
        var endA = first.Origin + first.Axis * first.Length;
        var endB = second.Origin + second.Axis * second.Length;
        var minimum = Vector3.Max(Vector3.Min(first.Origin, endA), Vector3.Min(second.Origin, endB));
        var maximum = Vector3.Min(Vector3.Max(first.Origin, endA), Vector3.Max(second.Origin, endB));
        float clearance = first.Radius + second.Radius;
        return minimum.X - maximum.X < clearance && minimum.Y - maximum.Y < clearance && minimum.Z - maximum.Z < clearance;
    }

    internal static PipePreviewPart CutTube(Vector3 start, Vector3 end, float radius, float wall, int material,
        IReadOnlyList<PipePreviewBranch> branches, bool crossing = false) =>
        new(start, end, radius, radius, wall, material,
            shell: branches.Count == 0 ? null : new PipeCylinderShell(start, end, radius, wall, branches, crossing));

    internal static PipePreviewPart Saddle(Vector3 mainOrigin, Vector3 mainAxis, float mainRadius,
        Vector3 branchOrigin, Vector3 branchAxis, float length, float branchRadius, int color, float wall = 0,
        int selectionKey = -1, IReadOnlyList<PipePreviewBranch> neighbours = null, Func<Vector3, float> endStation = null)
    {
        branchAxis = Vector3.Normalize(branchAxis);
        var direction = branchAxis - Vector3.Dot(branchAxis, mainAxis) * mainAxis;
        var end = branchOrigin + branchAxis * length;
        if (direction.LengthSquared() < 1e-8f)
            return new PipePreviewPart(branchOrigin, end, branchRadius, branchRadius, wall, color, selectionKey: selectionKey);

        bool sharedJoint = neighbours?.Count > 0;
        var shell = sharedJoint
            ? new PipeCylinderShell(branchOrigin, end, branchRadius, wall, neighbours, crossing: true,
                firstStation: point => Math.Max(0, Contact(point)), lastStation: endStation)
            : null;
        var branchOffset = branchAxis * length;
        Func<Vector3, Vector3> adjustEnd = endStation == null ? null : point =>
        {
            var radialPoint = point - branchOffset;
            return radialPoint + branchAxis * endStation(radialPoint);
        };
        return new PipePreviewPart(branchOrigin, end, branchRadius, branchRadius, wall, color,
            attach: point => point + branchAxis * Contact(point), selectionKey: selectionKey, shell: shell, sharedJoint: sharedJoint,
            adjustEnd: adjustEnd);

        float Contact(Vector3 point) =>
            Math.Min(ContactDistance(point, mainOrigin, mainAxis, direction, mainRadius), length);
    }

    internal static double MinimumBranchLength(double mainRadius, double branchRadius, Vector3 mainAxis,
        Vector3 branchAxis, Vector3 branchOrigin)
    {
        var projection = branchAxis - Vector3.Dot(branchAxis, mainAxis) * mainAxis;
        if (projection.LengthSquared() < 1e-8f)
            return double.PositiveInfinity;

        var across = PipePreviewPart.RadialBase(branchAxis);
        var around = Vector3.Cross(branchAxis, across);
        double maximum = 0;
        for (int i = 0; i < 360; i++)
        {
            double phase = i * Math.PI / 180;
            var radial = across * (float)Math.Cos(phase) + around * (float)Math.Sin(phase);
            var candidate = branchOrigin + radial * (float)branchRadius;
            maximum = Math.Max(maximum, ContactDistance(candidate, Vector3.Zero, mainAxis, projection, (float)mainRadius));
        }
        return maximum;
    }

    internal static float ContactDistance(Vector3 point, Vector3 origin, Vector3 axis, Vector3 direction, float radius,
        bool near = false)
    {
        var delta = point - origin;
        delta -= Vector3.Dot(delta, axis) * axis;
        double a = direction.LengthSquared();
        double b = Vector3.Dot(delta, direction);
        double discriminant = b * b + a * (radius * radius - delta.LengthSquared());
        double root = Math.Sqrt(Math.Max(0, discriminant));
        return (float)(((near ? -root : root) - b) / a);
    }

    private static PipePreviewPart Tube(Vector3 start, Vector3 end, float radius, int color, Vector3? startPlane = null,
        Vector3? endPlane = null, Func<Vector3, Vector3> attach = null) =>
        new(start, end, radius, radius, 0, color, startPlane: startPlane, endPlane: endPlane, attach: attach);

    internal static Vector3 Direction(double degrees)
    {
        double radians = Radians(degrees);
        return new Vector3((float)Math.Cos(radians), (float)Math.Sin(radians), 0);
    }

    private static double Radians(double degrees) => degrees * Math.PI / 180;

    internal static bool TryGetBounds(IEnumerable<PipePreviewPart> parts, out Vector3 min, out Vector3 max)
    {
        min = new Vector3(float.PositiveInfinity);
        max = new Vector3(float.NegativeInfinity);
        bool hasPoint = false;
        foreach (var part in parts)
        {
            foreach (var point in part.Vertices)
            {
                if (!PipeEditorText.IsFinite(point.X) || !PipeEditorText.IsFinite(point.Y) || !PipeEditorText.IsFinite(point.Z))
                    return false;
                min = Vector3.Min(min, point);
                max = Vector3.Max(max, point);
                hasPoint = true;
            }
        }
        return hasPoint && min != max;
    }

    internal static (Vector3 Center, float Radius) GetFrame(PipePreviewPart[] parts)
    {
        if (!TryGetBounds(parts, out var min, out var max))
            return (Vector3.Zero, .001f);
        var center = min + (max - min) * .5f;
        float radius = .001f;
        foreach (var part in parts)
            foreach (var point in part.Vertices)
                radius = Math.Max(radius, (point - center).Length());
        return (center, radius);
    }
}
