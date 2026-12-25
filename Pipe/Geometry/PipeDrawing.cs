using System;
using System.Collections;
using System.Linq;
using System.Numerics;
using static SteelsFab.Pipe.Geometry.PipeEditorText;

namespace SteelsFab.Pipe.Geometry
{
    internal static class PipeDrawing
    {
        internal static PipeDrawingResult Calculate(int template, double[] values, ArrayList radialBranches, ArrayList expertBranches)
        {
            if (values[1] < (template == 12 ? 0 : 0.001))
            {
                return new PipeDrawingResult(1, PipeText("CheckTheDiameter"));
            }
            if (template is 2 or 9 && values[2] <= 0)
            {
                return new PipeDrawingResult(2, PipeText("LengthMustBePositive"));
            }
            if (template is 5 or 6 or 9 && (values[16] < 12 || values[16] > 1440 || values[16] != Math.Truncate(values[16])))
            {
                return new PipeDrawingResult(16, PipeText("EnterAWholeNumberBetween12"));
            }
            if (template is 5 or 6 && (values[2] < 0.001 || values[2] > values[1]))
            {
                return new PipeDrawingResult(2, PipeText("BranchDiameterMustBePositiveAnd"));
            }
            if (template == 5 && (values[6] <= 0.01 || values[6] >= 179.99 || Math.Abs(values[7]) + (values[2] * 0.5) > values[1] * 0.5))
            {
                return new PipeDrawingResult(7, PipeText("TheAngleOrOffsetIsOutside"));
            }
            if (template is 5 or 6 && (values[3] <= 0 || values[4] < 0 || values[5] < 0 || values[4] + values[5] <= 0))
            {
                return new PipeDrawingResult(3, PipeText("CheckThePipeLengthsAndCut"));
            }
            if (template is 5 or 6)
            {
                double minimum = PipeTemplateModel.MinimumBranchLength(values[1] / 2, values[2] / 2, Vector3.UnitX,
                    PipeTemplateModel.Direction(template == 6 ? 90 : values[6]),
                    Vector3.UnitZ * (float)(template == 6 ? 0 : values[7]));
                if (values[3] <= minimum)
                {
                    return new PipeDrawingResult(3, $"{PipeText("BranchLengthMustExtendBeyondThe")} ({Format(minimum)} mm).");
                }
            }
            if (template == 3 && (values[3] < 1 || values[3] > 64 || values[3] != Math.Truncate(values[3])
                || values[2] <= 0 || values[2] >= 180 || values[4] <= 0 || values[5] <= 0 || values[6] <= values[1] * .5))
            {
                return new PipeDrawingResult(3, PipeText("CheckTheBendAngle164"));
            }
            if (template == 4 && (values[2] <= 0 || values[3] <= 0 || values[4] <= 0 || values[5] <= 0
                || values[6] <= 0 || values[5] >= 180 || values[6] >= 180 || values[5] + values[6] <= 180))
            {
                return new PipeDrawingResult(5, PipeText("CheckTheYJointLengthsAnd"));
            }
            if (template == 3)
            {
                double halfTurn = values[2] * Math.PI / (360 * (values[3] + 1));
                double endMinimum = values[1] * Math.Tan(halfTurn);
                if (values[4] <= endMinimum || values[5] <= endMinimum)
                {
                    return ShortPipe(values[4] <= endMinimum ? 4 : 5, endMinimum);
                }

                double radiusMinimum = (values[1] / Math.Cos(halfTurn)) - (values[1] / 2);
                if (values[6] <= radiusMinimum)
                {
                    return new PipeDrawingResult(6,
                        $"{PipeText("IncreaseTheBendRadiusForThis")} ({Format(radiusMinimum)} mm).");
                }
            }
            if (template == 4)
            {
                double thirdAngle = 360 - values[5] - values[6];
                double Minimum(double angle)
                {
                    return values[1] / (2 * Math.Tan(angle * Math.PI / 360));
                }

                double first = Minimum(values[5]);
                double second = Minimum(values[6]);
                double between = Minimum(thirdAngle);
                if (values[2] <= Math.Max(first, second))
                {
                    return ShortPipe(2, Math.Max(first, second));
                }

                if (values[3] <= Math.Max(first, between))
                {
                    return ShortPipe(3, Math.Max(first, between));
                }

                if (values[4] <= Math.Max(second, between))
                {
                    return ShortPipe(4, Math.Max(second, between));
                }
            }
            if (template == 9 && (radialBranches.Count is 0 or > 99 || radialBranches.Cast<VesselRadialPipes>().Any(pipe =>
                !IsFinite(pipe.B) || pipe.B < 0.001 || pipe.B > values[1] || !IsFinite(pipe.C) || pipe.C <= 0
                || !IsFinite(pipe.D) || pipe.D < 0 || pipe.D > values[2] || !IsFinite(pipe.Vz)
                || !IsFinite(pipe.Ang) || pipe.Ang < 0 || pipe.Ang >= 180)))
            {
                return new PipeDrawingResult(0, PipeText("Enter199BranchesAndCheck"));
            }
            if (template == 9 && radialBranches.Cast<VesselRadialPipes>().Any(pipe => !new RadialVesselCut(values[1] * .5, pipe).Fits(values[2])))
            {
                return new PipeDrawingResult(0, PipeText("EachOpeningMustFitInsideThe"));
            }

            PipeCalculations calculator = new();
            int count = template switch
            {
                1 or 5 or 6 or 7 => 2,
                2 or 12 => 1,
                3 or 4 => 3,
                8 => 4,
                9 => radialBranches.Count + 1,
                10 => expertBranches.Count + 1,
                _ => 0
            };
            ArrayList[] geometry = [.. Enumerable.Range(0, count).Select(_ => new ArrayList())];
            ArrayList[] indices = [.. Enumerable.Range(0, count).Select(_ => new ArrayList())];
            switch (template)
            {
                case 1:
                    {
                        if (values[2] is <= 0 or >= 180)
                        {
                            return new PipeDrawingResult(2, PipeText("TheAngleMustBeBetween0"));
                        }
                        double minimum = values[1] / Math.Tan(values[2] * Math.PI / 360);
                        if (values[3] < minimum || values[4] < minimum)
                        {
                            return new PipeDrawingResult(values[3] < minimum ? 3 : 4,
                                $"{PipeText("MinimumPipeLength")} {Format(minimum)} mm.");
                        }
                        calculator.CalculateTwoPieceElbow(values[1], values[2], values[3], values[4], geometry[0], indices[0], geometry[1], indices[1]);
                        break;
                    }
                case 2:
                    PipeCalculations.CalculateCylinder(values[1], values[2], geometry[0], indices[0]);
                    break;
                case 3:
                    PipeCalculations.CalculateMultiPieceElbow(values[1], values[2], values[3], values[4], values[5], values[6],
                        geometry[0], indices[0], geometry[1], indices[1], geometry[2], indices[2]);
                    break;
                case 4:
                    PipeCalculations.CalculateYConnection(values[1], values[2], values[4], values[3], values[5], values[6],
                        geometry[0], indices[0], geometry[1], indices[1], geometry[2], indices[2]);
                    break;
                case 5:
                    calculator.CalculateAngledOffsetConnection(values[1], values[2], values[3], values[4], values[5], values[6], values[7], values[16],
                        geometry[0], indices[0], geometry[1], indices[1]);
                    break;
                case 6:
                    calculator.CalculateRightAngleConnection(values[1], values[2], values[3], values[4], values[5], values[16],
                        geometry[0], indices[0], geometry[1], indices[1]);
                    break;
                case 7:
                    {
                        if (values[3] is < 0 or >= 90)
                        {
                            return new PipeDrawingResult(3, PipeText("TheAngleMustBeAtLeast"));
                        }
                        double minimum = values[1] * Math.Tan(values[3] * Math.PI / 180);
                        if (values[2] <= 0 || values[2] < minimum)
                        {
                            return new PipeDrawingResult(2, $"{PipeText("MinimumPipeLength")} {Format(minimum)} mm.");
                        }
                        calculator.CalculatePipeOnFlatSurface(values[1], values[2], values[3], geometry[0], indices[0], geometry[1], indices[1]);
                        break;
                    }
                case 8:
                    if (values[2] <= 0 || values[3] <= 0 || values[4] <= 0 || values[2] == values[3])
                    {
                        return new PipeDrawingResult(2, PipeText("CheckTheBranchAngles"));
                    }
                    calculator.CalculateThreeBranchConnection(values[1], values[10], values[11], values[2], values[3], values[4], values[5], values[6],
                        values[7], values[8], values[9], geometry[0], indices[0], geometry[1], indices[1], geometry[2], indices[2], geometry[3], indices[3]);
                    break;
                case 9:
                    PipeCalculations.CalculateVesselWithRadialBranches(values[1], values[2], values[16], radialBranches, geometry, indices);
                    break;
                case 10:
                    calculator.CalculateExpertPipeConnection(values[1], values[2], expertBranches, geometry, indices);
                    break;
                case 12:
                    if (values[2] <= values[1] || values[3] <= 0)
                    {
                        return new PipeDrawingResult(values[2] <= values[1] ? 2 : 3,
                            PipeText("D2MustExceedD1AndThe"));
                    }
                    calculator.CalculateCone(values[2] / 2, values[1] / 2, values[3], geometry[0], indices[0]);
                    break;
                default:
                    break;
            }

            PipeDevelopment[] drawings = [.. Enumerable.Range(0, count)
                .Where(i => indices[i]?.Count > 0)
                .Select(i => new PipeDevelopment(PartName(template, i), geometry[i], indices[i], i))];
            if (drawings.Length == 0 || drawings.Any(drawing => !drawing.IsValid))
            {
                return new PipeDrawingResult(0, PipeText("TheseDimensionsDidNotProduceA"));
            }
            if (template is 5 or 6 && (drawings[0].MaxX > 1e-5 || drawings[0].MinX < -(values[4] + values[5]) - 1e-5))
            {
                return new PipeDrawingResult(4, PipeText("TheCutExtendsPastTheMain"));
            }
            PipePreviewPart[] assembly = PipeTemplateModel.Build(template, values, radialBranches.Cast<VesselRadialPipes>(), expertBranches.Cast<ExpertPipes>());
            if (!PipeTemplateModel.TryGetBounds(assembly, out _, out _))
            {
                return new PipeDrawingResult(0, PipeText("TheseDimensionsDidNotProduceAValid3DAssembly"));
            }
            string? detail = template == 12 ? $" · {PipeText("ConeAngle")} {Format(calculator.HA)}°" : null;
            return new PipeDrawingResult(drawings, assembly, detail);
        }

        private static PipeDrawingResult ShortPipe(int field, double minimum)
        {
            return new(field, $"{PipeText("PipeLengthMustExtendBeyondThe")} ({Format(minimum)} mm).");
        }

        internal static string PartName(int template, int index)
        {
            return (template, index) switch
            {
                (1 or 3, 0) => PipeText("L1FirstSection"),
                (1, 1) or (3, 2) => PipeText("L2LastSection"),
                (3, 1) => PipeText("MiddleSections"),
                (2, _) => PipeText("Cylinder"),
                (4, 0) => PipeText("L1Stem"),
                (4, 1) => PipeText("L2Branch1"),
                (4, 2) => PipeText("L3Branch2"),
                (5 or 6, 0) => PipeText("AMainPipe"),
                (5 or 6, 1) => PipeText("BBranchPipe"),
                (7, 0) => PipeText("FlatSurface"),
                (7, 1) => PipeText("AngledPipe"),
                (9 or 10, 0) => PipeText("AMainVessel"),
                (9 or 10, _) => $"{PipeText("Branch")} {index}",
                (12, _) => PipeText("Cone"),
                _ => $"{PipeText("Part")} {index + 1}"
            };
        }

        internal static (string Label, int Part) FieldCaption(int template, int field, string original = "")
        {
            return (template, field) switch
            {
                (_, 16) => (PipeText("SamplesPerTurn"), -1),
                (2, 1) => (PipeText("PipeDiameterMm"), 0),
                (2, 2) => (PipeText("PipeLengthMm"), 0),
                (1 or 3 or 4, 1) => (PipeText("SharedDiameterMm"), -1),
                (1 or 3, 2) => (PipeText("ElbowAngle"), -1),
                (1, 3) or (3, 4) => (PipeText("L1FirstLengthMm"), 0),
                (1, 4) => (PipeText("L2LastLengthMm"), 1),
                (3, 3) => (PipeText("MiddleSectionCount"), 1),
                (3, 5) => (PipeText("L2LastLengthMm"), 2),
                (3, 6) => (PipeText("ElbowRadiusMm"), -1),
                (4, 2) => (PipeText("L1StemLengthMm"), 0),
                (4, 3) => (PipeText("L2Branch1LengthMm"), 1),
                (4, 4) => (PipeText("L3Branch2LengthMm"), 2),
                (4, 5) => (PipeText("W1Branch1Angle"), 1),
                (4, 6) => (PipeText("W2Branch2Angle"), 2),
                (5 or 6, 1) => (PipeText("AMainPipeMm"), 0),
                (5 or 6, 2) => (PipeText("BBranchMm"), 1),
                (5 or 6, 3) => (PipeText("BBranchLengthMm"), 1),
                (5 or 6, 4) => (PipeText("K1BeforeJointMm"), 0),
                (5 or 6, 5) => (PipeText("K2AfterJointMm"), 0),
                (5, 6) => (PipeText("BBranchAngle"), 1),
                (5, 7) => (PipeText("BAxisOffsetMm"), 1),
                (7, 1) => (PipeText("PipeDiameterMm"), 1),
                (7, 2) => (PipeText("PipeLengthMm"), 1),
                (7, 3) => (PipeText("SurfaceAngle"), 0),
                (9 or 10, 1) => (PipeText("AVesselDiameterMm"), 0),
                (9 or 10, 2) => (PipeText("AVesselLengthMm"), 0),
                (12, 1) => (PipeText("D1TopDiameterMm"), 0),
                (12, 2) => (PipeText("D2BaseDiameterMm"), 0),
                (12, 3) => (PipeText("HHeightMm"), 0),
                _ => (original switch
                {
                    "A" or "B" => original + " Ø (mm)",
                    "H" or "R" or "L" or "L1" or "L2" or "L3" or "K1" or "K2" => original + " (mm)",
                    "W" or "W1" or "W2" or "W3" => original + " (°)",
                    "Offset" => PipeText("OffsetMm"),
                    "C" => PipeText("CCount"),
                    _ => original
                }, -1)
            };
        }
    }
}
