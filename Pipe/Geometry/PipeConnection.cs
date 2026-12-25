using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using static SteelsFab.Pipe.Geometry.PipeEditorText;

namespace SteelsFab.Pipe.Geometry
{
    internal static class PipeConnection
    {
        internal enum Template { Radial, Axial, Expert, Plane }

        internal static bool HasSecondary(Template template)
        {
            return template is Template.Expert or Template.Plane;
        }

        internal static int[] DefaultDimensions(Template template)
        {
            bool expert = template == Template.Expert;
            bool plane = template == Template.Plane;
            int mainDiameter = expert ? 150 : 100;
            int mainLength = expert ? 900 : plane ? 600 : 420;
            int branchDiameter = expert ? 80 : 60;
            int diagonalLength = expert ? 490 : plane ? 260 : 180;
            int centerLength = expert ? 320 : plane ? 165 : 155;
            int diagonalAngle = HasSecondary(template) ? 45 : 50;
            int[] dimensions = new int[23];
            dimensions[1] = mainDiameter;
            dimensions[3] = mainLength;
            dimensions[5] = mainLength / 2;
            dimensions[6] = template == Template.Radial ? 360 : plane ? 160 : mainDiameter;
            dimensions[7] = diagonalAngle;
            dimensions[8] = diagonalLength;
            dimensions[10] = branchDiameter;
            dimensions[12] = 90;
            dimensions[13] = centerLength;
            dimensions[15] = branchDiameter;
            dimensions[16] = mainLength;
            dimensions[17] = 180 - diagonalAngle;
            dimensions[18] = diagonalLength;
            dimensions[20] = branchDiameter;
            dimensions[22] = expert ? 240 : plane ? 160 : 0;
            return dimensions;
        }

        internal static PipePreviewPart[] BuildDefaultModel(Template template)
        {
            return BuildModel(template, Array.ConvertAll(DefaultDimensions(template), value => (double)value));
        }

        internal static PipePreviewPart[] BuildDiagramModel(Template template)
        {
            return BuildModel(template, Array.ConvertAll(DefaultDimensions(template), value => (double)value), seatBranches: true);
        }

        internal static string PartName(Template template, int key)
        {
            return key switch
            {
                0 => PipeText("AMainPipe"),
                4 => template == Template.Plane ? PipeText("BPlate") : PipeText("BSecondPipe"),
                _ => $"B{key} · {PipeText("Branch")} {key}"
            };
        }

        private static readonly int[] BranchAngles = [7, 12, 17];

        internal static PipeDrawingResult Calculate(Template template, double[] values)
        {
            PipeDrawingResult? failure = null;
            int[] diameters = [1, 10, 15, 20];
            int[] walls = [2, 9, 14, 19];
            int[] lengths = [3, 8, 13, 18];
            for (int i = 0; i < diameters.Length; i++)
            {
                if (i > 0 && template == Template.Radial && values[diameters[i]] == 0)
                {
                    continue;
                }

                if (!Check(diameters[i], values[diameters[i]] >= 0.001,
                    PipeText("DiameterMustBeAtLeast0"))
                    || !Check(diameters[i], values[diameters[i]] <= values[1] &&
                        (i == 0 || template != Template.Expert || values[diameters[i]] <= values[6]),
                        PipeText("BranchDiameterCannotExceedTheMating"))
                    || !Check(walls[i], values[walls[i]] >= 0 && 2 * values[walls[i]] < values[diameters[i]],
                        PipeText("WallThicknessMustBeNonnegativeAnd"))
                    || !Check(lengths[i], values[lengths[i]] >= 0.001,
                        PipeText("LengthMustBeAtLeast0")))
                {
                    return failure!;
                }
            }
            if (!Check(5, values[5] >= 0 && values[5] <= values[3],
                PipeText("K1MustLieWithinTheLength"))
                || !Check(7, values[7] >= 0.01 && values[7] < values[12] && values[12] < values[17] && values[17] <= 179.99,
                    PipeText("EnterAnglesInOrder0B1")))
            {
                return failure!;
            }

            if (template == Template.Radial && !Check(6, values[6] is >= 12 and <= 1440 && values[6] == Math.Truncate(values[6]),
                PipeText("EnterAWholeNumberBetween12")))
            {
                return failure!;
            }

            if (HasSecondary(template) && (!Check(6, values[6] >= 0.001, PipeText("TheBDimensionMustBePositive"))
                || !Check(11, values[11] >= 0 && 2 * values[11] < values[6],
                    PipeText("BWallThicknessMustBeSmaller"))
                || !Check(16, values[16] >= 0.001, PipeText("BLengthMustBePositive"))
                || !Check(22, values[22] >= 0, PipeText("K2MustBeNonnegative"))
                || !Check(21, Math.Abs(values[21]) < 90 && BranchAngles.All(i =>
                    Math.Abs(values[i] - values[21]) is >= 0.01 and <= 179.99),
                    PipeText("TheBAngleCannotBeParallel"))))
            {
                return failure!;
            }

            Vector3 axis = MainAxis(template);
            for (int index = 1; index < diameters.Length; index++)
            {
                if (values[diameters[index]] == 0)
                {
                    continue;
                }

                double minimum = PipeTemplateModel.MinimumBranchLength(values[1] / 2, values[diameters[index]] / 2, axis,
                    PipeTemplateModel.Direction(values[2 + (5 * index)]), Vector3.Zero);
                if (!Check(lengths[index], values[lengths[index]] > minimum,
                    $"{PipeText("BranchLengthMustExtendBeyondThe")} ({Format(minimum)} mm)."))
                {
                    return failure!;
                }
            }

            PipeCalculations engine = new();
            ArrayList[] lines = [.. Enumerable.Range(0, 4).Select(_ => new ArrayList())];
            ArrayList[] indices = [.. Enumerable.Range(0, 4).Select(_ => new ArrayList())];
            switch (template)
            {
                case Template.Radial:
                    PipeCalculations.CalculateRadialConnection(values[1], values[3], values[5], values[10], values[9], values[8], values[7], values[15],
    values[14], values[13], values[12], values[20], values[19], values[18], values[17], values[6], lines[0],
    indices[0], lines[1], indices[1], lines[2], indices[2], lines[3], indices[3]);
                    break;
                case Template.Axial:
                    PipeCalculations.CalculateAxialConnection(values[1], values[3], values[5], values[10], values[9], values[8], values[7], values[15],
    values[14], values[13], values[12], values[20], values[19], values[18], values[17], lines[0],
    indices[0], lines[1], indices[1], lines[2], indices[2], lines[3], indices[3]);
                    break;
                case Template.Expert:
                    PipeCalculations.CalculateMultiPipeConnection(values[1], values[3], values[5], values[10], values[9], values[8], values[7], values[15],
    values[14], values[13], values[12], values[20], values[19], values[18], values[17], values[6],
    values[21], lines[0], indices[0], lines[1], indices[1], lines[2], indices[2], lines[3], indices[3]);
                    break;
                case Template.Plane:
                    PipeCalculations.CalculatePlaneConnection(values[1], values[3], values[5], values[10], values[9], values[8], values[7], values[15],
    values[14], values[13], values[12], values[20], values[19], values[18], values[17], values[21],
    lines[0], indices[0], lines[1], indices[1], lines[2], indices[2], lines[3], indices[3]);
                    break;
                default:
                    break;
            }
            PipeDevelopment[] drawings = [.. Enumerable.Range(0, lines.Length)
                .Where(i => template != Template.Radial || values[diameters[i]] > 0)
                .Select(i => new PipeDevelopment(PartName(template, i), lines[i], indices[i], i))];
            if (drawings.Any(drawing => !drawing.IsValid))
            {
                return new PipeDrawingResult(0, PipeText("TheseDimensionsDidNotProduceA"));
            }
            PipePreviewPart[] assembly = BuildModel(template, values);
            return !PipeTemplateModel.TryGetBounds(assembly, out _, out _)
                ? new PipeDrawingResult(0, PipeText("TheseDimensionsDidNotProduceAValid3DAssembly"))
                : new PipeDrawingResult(drawings, assembly);
            bool Check(int id, bool valid, string error)
            {
                if (!valid)
                {
                    failure = new PipeDrawingResult(id, error);
                }

                return valid;
            }
        }

        private static Vector3 MainAxis(Template template)
        {
            return template == Template.Radial ? -Vector3.UnitZ : Vector3.UnitX;
        }

        private static PipePreviewPart[] BuildModel(Template template, double[] values, bool seatBranches = false)
        {
            Vector3 direction = MainAxis(template);
            List<PipePreviewBranch> branches = [];
            AddBranch(7, 8, 10, 9, 1);
            AddBranch(12, 13, 15, 14, 2);
            AddBranch(17, 18, 20, 19, 3);

            PipePreviewPart? secondary = null;
            Func<PipePreviewBranch, Vector3, float>? branchEnd = null;
            if (HasSecondary(template))
            {
                Vector3 axis = PipeTemplateModel.Direction(values[21]);
                Vector3 origin = Vector3.UnitY * (float)values[22];
                double reference = template == Template.Plane ? values[16] * 0.5 : values[5];
                Vector3 start = origin - (axis * (float)reference);
                Vector3 end = origin + (axis * (float)(values[16] - reference));
                float radius = (float)values[6] * .5f;
                Vector3 planeNormal = Vector3.Cross(Vector3.UnitZ, axis);
                if (template == Template.Plane)
                {
                    secondary = PipePreviewPart.OpenPlate(start, end, radius, 4, branches);
                    if (seatBranches)
                    {
                        branchEnd = (branch, point) => Math.Clamp(PlaneStation(branch, point), 0, branch.Length);
                    }
                }
                else
                {
                    // The assembly view seats one end against the lower wall of B.
                    // Passing the branches to the middle of B cuts only the receiving side.
                    List<PipePreviewBranch> openings = seatBranches
                        ? [.. branches.Select(branch => new PipePreviewBranch(branch.Origin, branch.Axis,
                            Math.Clamp(PlaneStation(branch, branch.Origin), 0, branch.Length), branch.Radius,
                            branch.Wall, branch.Material, branch.Key))]
                        : branches;
                    secondary = PipeTemplateModel.CutTube(start, end, radius, (float)values[11], 4, openings, crossing: true);
                    if (seatBranches)
                    {
                        branchEnd = (branch, point) =>
                        {
                            Vector3 approach = branch.Axis - (Vector3.Dot(branch.Axis, axis) * axis);
                            float contact = PipeTemplateModel.ContactDistance(point, origin, axis, approach, radius, near: true);
                            return Math.Clamp(contact, 0, branch.Length);
                        };
                    }
                }

                float PlaneStation(PipePreviewBranch branch, Vector3 point)
                {
                    return Vector3.Dot(origin - point, planeNormal) / Vector3.Dot(branch.Axis, planeNormal);
                }
            }
            return PipeTemplateModel.Assemble(direction * (float)-values[5], direction * (float)(values[3] - values[5]),
                (float)values[1] * .5f, (float)values[2], branches, secondary, branchEnd);

            void AddBranch(int angle, int length, int diameter, int wall, int color)
            {
                if (values[diameter] > 0)
                {
                    branches.Add(new PipePreviewBranch(Vector3.Zero, PipeTemplateModel.Direction(values[angle]),
                        (float)values[length], (float)values[diameter] * .5f, (float)values[wall], color, color));
                }
            }
        }
    }
}
