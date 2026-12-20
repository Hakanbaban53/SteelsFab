using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam;
using SteelsCAM.DrawingGeometry;
using SteelsCAM.Localization;

namespace DXFLibrary
{
    public class SpLine : Entity
    {
        internal List<UnitPoint> PreciseControls { get; private init; }
        internal List<double> PreciseKnots { get; private init; }
        internal List<double> PreciseWeights { get; private init; }
        internal double KnotTolerance { get; private init; } = 1e-7;
        internal double ControlTolerance { get; private init; } = 1e-7;
        internal bool IsPeriodic { get; private init; }

        [CompilerGenerated]
        private short short_0;

        [CompilerGenerated]
        private int int_0;

        [CompilerGenerated]
        private double double_0;

        [CompilerGenerated]
        private double double_1;

        [CompilerGenerated]
        private List<float> list_0;

        [CompilerGenerated]
        private List<PointF> list_1;

        [CompilerGenerated]
        private List<float> weightList;

        [CompilerGenerated]
        private double double_2;

        [CompilerGenerated]
        private double double_3;

        [CompilerGenerated]
        private double double_4;

        public short Color
        {
            [CompilerGenerated]
            get
            {
                return short_0;
            }
            [CompilerGenerated]
            set
            {
                short_0 = value;
            }
        }

        public int Degree
        {
            [CompilerGenerated]
            get
            {
                return int_0;
            }
            [CompilerGenerated]
            set
            {
                int_0 = value;
            }
        }

        public double KnotPointCount
        {
            [CompilerGenerated]
            get
            {
                return double_0;
            }
            [CompilerGenerated]
            set
            {
                double_0 = value;
            }
        }

        public double ControlPointCount
        {
            [CompilerGenerated]
            get
            {
                return double_1;
            }
            [CompilerGenerated]
            set
            {
                double_1 = value;
            }
        }

        public List<float> KnotPoints
        {
            [CompilerGenerated]
            get
            {
                return list_0;
            }
            [CompilerGenerated]
            set
            {
                list_0 = value;
            }
        }

        public List<PointF> ControlPoints
        {
            [CompilerGenerated]
            get
            {
                return list_1;
            }
            [CompilerGenerated]
            set
            {
                list_1 = value;
            }
        }

        public List<float> Weights
        {
            [CompilerGenerated]
            get
            {
                return weightList;
            }
            [CompilerGenerated]
            set
            {
                weightList = value;
            }
        }

        public double ExtrusionX
        {
            [CompilerGenerated]
            get
            {
                return double_2;
            }
            [CompilerGenerated]
            set
            {
                double_2 = value;
            }
        }

        public double ExtrusionY
        {
            [CompilerGenerated]
            get
            {
                return double_3;
            }
            [CompilerGenerated]
            set
            {
                double_3 = value;
            }
        }

        public double ExtrusionZ
        {
            [CompilerGenerated]
            get
            {
                return double_4;
            }
            [CompilerGenerated]
            set
            {
                double_4 = value;
            }
        }

        public SpLine(short short_1, int int_1, int int_2, int int_3, List<float> list_2, List<PointF> list_3, double double_5, double double_6, double double_7)
        {
            Color = short_1;
            Degree = int_1;
            KnotPointCount = int_2;
            ControlPointCount = int_3;
            KnotPoints = list_2;
            ControlPoints = list_3;
            Weights = new List<float>();
            ExtrusionX = double_5;
            ExtrusionY = double_6;
            ExtrusionZ = double_7;
        }

        public SpLine(double double_5, int int_1, int int_2, List<float> list_2, List<PointF> list_3, string string_3, double double_6, double double_7, double double_8)
            : this(double_5, list_2, list_3, string_3)
        {
            method_5(new Data(210, double_6));
            method_5(new Data(220, double_7));
            method_5(new Data(230, double_8));
        }

        public SpLine(double double_5, List<float> list_2, List<PointF> list_3, string string_3, List<float> weights = null)
            : base(CommonEnums.eDXFSections.SPLINE.ToString(), string_3)
        {
            dataAcceptanceList.AddRange(new int[21]
            {
                39, 10, 20, 30, 11, 21, 31, 210, 220, 230,
                40, 41, 42, 43, 44, 70, 71, 72, 73, 74,
                100
            });
            data.Add(new Data(100, "AcDbSpline"));
            data.Add(new Data(70, 4));
            data.Add(new Data(71, double_5));
            Weights = weights == null ? new List<float>() : new List<float>(weights);
            if (Weights.Count != 0 && Weights.Count != list_3.Count)
            {
                throw new ArgumentException("A SPLINE weight must be provided for every control point.", nameof(weights));
            }
            if (Weights.Exists(weight => !float.IsFinite(weight) || weight <= 0f))
            {
                throw new ArgumentException("SPLINE weights must be finite positive numbers.", nameof(weights));
            }
            if (Weights.Count == 0)
            {
                Weights.AddRange(new float[list_3.Count]);
                for (int i = 0; i < Weights.Count; i++)
                {
                    Weights[i] = 1f;
                }
            }
            for (int i = 0; i < list_2.Count; i++)
            {
                AddData(40, list_2[i]);
            }
            for (int j = 0; j < list_3.Count; j++)
            {
                PointF pointF = list_3[j];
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
            List<double> x = new();
            List<double> y = new();
            List<double> knots = new();
            List<double> weights = new();
            int degree = 0, flags = 0;
            int? declaredKnots = null, declaredControls = null;
            double nx = 0, ny = 0, nz = 1;
            double knotTolerance = 1e-7, controlTolerance = 1e-7;
            short color = 0;
            while (!reader.IsStartElement())
            {
                reader.ThrowExceptionIfEOFBeforeExpected();
                string value = reader.NextLineString;
                switch (reader.CurrentLineString)
                {
                    case "10": x.Add(reader.ReadFiniteCoordinate(entity, value)); break;
                    case "20": y.Add(reader.ReadFiniteCoordinate(entity, value)); break;
                    case "11":
                    case "12":
                    case "13":
                    case "21":
                    case "22":
                    case "23":
                        reader.ReadFiniteCoordinate(entity, value);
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
                }
                reader.IncreaseCurrentLineNumberBy2();
            }

            int count = x.Count;
            if (degree is < 1 or > SplineParameter.MaxDegree || count <= degree || count != y.Count ||
                declaredControls.HasValue && count != declaredControls || declaredKnots.HasValue && knots.Count != declaredKnots ||
                knots.Count != (long)count + degree + 1 || weights.Count != 0 && weights.Count != count ||
                knotTolerance < 0 || controlTolerance < 0 || nx == 0 && ny == 0 && nz == 0)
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

            return new SpLine(color, degree, knots.Count, count, knots.ConvertAll(k => (float)k),
                points.ConvertAll(point => new PointF(point.XWhole, point.YWhole)), nx, ny, nz)
            {
                Weights = weights.ConvertAll(weight => (float)weight),
                PreciseControls = points,
                PreciseKnots = knots,
                PreciseWeights = weights,
                KnotTolerance = knotTolerance,
                ControlTolerance = controlTolerance,
                IsPeriodic = periodic
            };

            int ReadInteger(string value)
            {
                if (!int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out int number) || number < 0)
                {
                    throw InvalidDefinition(line);
                }

                return number;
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
                    weights.Count != 0 && weights[i] != weights[uniqueCount + i])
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

        internal static InvalidDataException InvalidDefinition(int line) =>
            new(string.Format(CultureInfo.CurrentCulture, LocalizedText.Get("DxfImport.InvalidSpline"), line));
    }
}
