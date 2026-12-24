using SteelsCAM.CadCam.Shared.Core;
using SteelsCAM.CadCam.Shared.Graphics.Geometry;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.Localization;

namespace SteelsCAM.CadCam.Shared.DXFLibrary
{
    internal class SpLine : Entity
    {
        private static readonly int[] SupportedGroupCodes =
        [
            39, 10, 20, 30, 11, 21, 31, 210, 220, 230,
            40, 41, 42, 43, 44, 70, 71, 72, 73, 74,
            100
        ];

        internal List<UnitPoint>? PreciseControls { get; private init; }
        internal List<double>? PreciseKnots { get; private init; }
        internal List<double>? PreciseWeights { get; private init; }
        internal double KnotTolerance { get; private init; } = 1e-7;
        internal double ControlTolerance { get; private init; } = 1e-7;
        internal bool IsPeriodic { get; private init; }

        [field: CompilerGenerated]
        public short Color
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public int Degree
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public double KnotPointCount
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public double ControlPointCount
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public Collection<float> KnotPoints { get; }

        public Collection<PointF> ControlPoints { get; }

        public Collection<float> Weights { get; }

        [field: CompilerGenerated]
        public double ExtrusionX
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public double ExtrusionY
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public double ExtrusionZ
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        private SpLine(short color, int degree, Collection<float> knots, Collection<PointF> controls,
            Collection<float> weights, double normalX, double normalY, double normalZ)
        {
            Color = color;
            Degree = degree;
            KnotPointCount = knots.Count;
            ControlPointCount = controls.Count;
            KnotPoints = knots;
            ControlPoints = controls;
            Weights = weights;
            ExtrusionX = normalX;
            ExtrusionY = normalY;
            ExtrusionZ = normalZ;
        }

        public SpLine(double double5, IReadOnlyList<float> list2, IReadOnlyList<PointF> list3, string string3, IReadOnlyList<float>? weights = null)
            : base(CommonEnums.EDXFSections.SPLINE.ToString(), string3)
        {
            ArgumentNullException.ThrowIfNull(list2);
            ArgumentNullException.ThrowIfNull(list3);
            KnotPoints = [.. list2];
            ControlPoints = [.. list3];
            AcceptedGroupCodes.UnionWith(SupportedGroupCodes);
            _ = GroupValues.Add(new DxfGroup(100, "AcDbSpline"));
            _ = GroupValues.Add(new DxfGroup(70, 4));
            _ = GroupValues.Add(new DxfGroup(71, double5));
            Weights = weights == null ? [] : [.. weights];
            if (Weights.Count != 0 && Weights.Count != list3.Count)
            {
                throw new ArgumentException("A SPLINE weight must be provided for every control point.", nameof(weights));
            }
            if (Weights.Any(weight => !float.IsFinite(weight) || weight <= 0f))
            {
                throw new ArgumentException("SPLINE weights must be finite positive numbers.", nameof(weights));
            }
            if (Weights.Count == 0)
            {
                for (int i = 0; i < list3.Count; i++)
                {
                    Weights.Add(1f);
                }
            }
            for (int i = 0; i < list2.Count; i++)
            {
                AddData(40, list2[i]);
            }
            for (int j = 0; j < list3.Count; j++)
            {
                PointF pointF = list3[j];
                AddData(41, Weights[j]);
                AddData(10, pointF.X);
                AddData(20, pointF.Y);
                AddData(30, 0.0);
            }
        }

        internal static SpLine DxfSpLineRead(Reader reader, int line)
        {
            const string entity = "SPLINE";
            const int closedFlag = 1;
            const int periodicFlags = 2 | 2048; // Autodesk flag and the flag written by netDxf.
            List<double> x = [];
            List<double> y = [];
            List<double> knots = [];
            List<double> weights = [];
            int degree = 0, flags = 0;
            int? declaredKnots = null, declaredControls = null;
            double nx = 0, ny = 0, nz = 1;
            double knotTolerance = 1e-7, controlTolerance = 1e-7;
            short color = 0;
            while (!reader.IsStartElement())
            {
                reader.ThrowExceptionIfEOFBeforeExpected();
                string value = reader.ReadNextLine();
                switch (reader.ReadCurrentLine())
                {
                    case "10": x.Add(reader.ReadFiniteCoordinate(entity, value)); break;
                    case "20": y.Add(reader.ReadFiniteCoordinate(entity, value)); break;
                    case "11":
                    case "12":
                    case "13":
                    case "21":
                    case "22":
                    case "23":
                        _ = reader.ReadFiniteCoordinate(entity, value);
                        break;
                    case "30":
                    case "31":
                    case "32":
                    case "33":
                    case "39":
                        reader.RequireZeroDepth(entity, value);
                        break;
                    case "40":
                        double knot = reader.ReadFiniteCoordinate(entity, value);
                        if (!float.IsFinite((float)knot))
                        {
                            throw InvalidDefinition(line);
                        }

                        knots.Add(knot);
                        break;
                    case "41":
                        double weight = reader.ReadFiniteCoordinate(entity, value);
                        if (!float.IsFinite((float)weight) || (float)weight <= 0)
                        {
                            throw InvalidDefinition(line);
                        }

                        weights.Add(weight);
                        break;
                    case "42": knotTolerance = reader.ReadFiniteCoordinate(entity, value); break;
                    case "43": controlTolerance = reader.ReadFiniteCoordinate(entity, value); break;
                    case "62":
                        if (!short.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out color))
                        {
                            throw InvalidDefinition(line);
                        }

                        break;
                    case "70": flags = ReadInteger(value); break;
                    case "71": degree = ReadInteger(value); break;
                    case "72": declaredKnots = ReadInteger(value); break;
                    case "73": declaredControls = ReadInteger(value); break;
                    case "210": nx = reader.ReadFiniteCoordinate(entity, value); break;
                    case "220": ny = reader.ReadFiniteCoordinate(entity, value); break;
                    case "230": nz = reader.ReadFiniteCoordinate(entity, value); break;
                    default:
                        break;
                }
                reader.IncreaseCurrentLineNumberBy2();
            }

            int count = x.Count;
            if (degree is < 1 or > SplineParameter.MaxDegree || count <= degree || count != y.Count ||
                (declaredControls.HasValue && count != declaredControls) || (declaredKnots.HasValue && knots.Count != declaredKnots) ||
                knots.Count != (long)count + degree + 1 || (weights.Count != 0 && weights.Count != count) ||
                knotTolerance < 0 || controlTolerance < 0 || (nx == 0 && ny == 0 && nz == 0))
            {
                throw InvalidDefinition(line);
            }

            ValidateKnots(knots, degree, count, line);
            List<UnitPoint> points = new(count);
            for (int i = 0; i < count; i++)
            {
                points.Add(new UnitPoint(x[i], y[i]));
            }

            bool periodic = (flags & periodicFlags) != 0;
            if (periodic)
            {
                ValidatePeriodic(points, knots, weights, degree, line);
            }
            // netDxf 3.0.1 and older Steel's CAM files emit 37 for open curves and omit the counts.
            else if ((flags & closedFlag) != 0 && !(flags == 37 && declaredKnots == null && declaredControls == null) &&
                (points[0] != points[^1] ||
                knots[0] != knots[degree] || knots[^1] != knots[count]))
            {
                throw InvalidDefinition(line);
            }

            return new SpLine(color, degree,
                new Collection<float>(knots.ConvertAll(knot => (float)knot)),
                new Collection<PointF>(points.ConvertAll(point => new PointF(point.XWhole, point.YWhole))),
                new Collection<float>(weights.ConvertAll(weight => (float)weight)), nx, ny, nz)
            {
                PreciseControls = points,
                PreciseKnots = knots,
                PreciseWeights = weights,
                KnotTolerance = knotTolerance,
                ControlTolerance = controlTolerance,
                IsPeriodic = periodic
            };

            int ReadInteger(string value)
            {
                return !int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out int number) || number < 0
                    ? throw InvalidDefinition(line)
                    : number;
            }
        }

        private static void ValidateKnots(List<double> knots, int degree, int count, int line)
        {
            double start = knots[degree], end = knots[count];
            if (start >= end)
            {
                throw InvalidDefinition(line);
            }

            int multiplicity = 1;
            for (int i = 1; i < knots.Count; i++)
            {
                if (knots[i] < knots[i - 1])
                {
                    throw InvalidDefinition(line);
                }

                multiplicity = knots[i] == knots[i - 1] ? multiplicity + 1 : 1;
                int maxMultiplicity = knots[i] > start && knots[i] < end ? degree : degree + 1;
                if (multiplicity > maxMultiplicity)
                {
                    throw InvalidDefinition(line);
                }
            }
        }

        private static void ValidatePeriodic(List<UnitPoint> points, List<double> knots, List<double> weights, int degree, int line)
        {
            int uniqueCount = points.Count - degree;
            if (uniqueCount <= degree)
            {
                throw InvalidDefinition(line);
            }

            for (int i = 0; i < degree; i++)
            {
                if (points[i] != points[uniqueCount + i] ||
                    (weights.Count != 0 && weights[i] != weights[uniqueCount + i]))
                {
                    throw InvalidDefinition(line);
                }
            }

            double period = knots[points.Count] - knots[degree];
            for (int i = uniqueCount; i < knots.Count; i++)
            {
                double span = knots[i] - knots[i - uniqueCount];
                if (Math.Abs(span - period) > period * 1e-7)
                {
                    throw InvalidDefinition(line);
                }
            }
        }

        internal static InvalidDataException InvalidDefinition(int line)
        {
            return new(string.Format(CultureInfo.CurrentCulture, LocalizedText.GetRequired("DxfImport.InvalidSpline"), line));
        }
    }
}
