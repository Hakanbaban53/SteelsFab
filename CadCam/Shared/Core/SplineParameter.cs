using SteelsFab.CadCam.Shared.ImportExport;
using System.Diagnostics.CodeAnalysis;
using System;
using System.Collections.Generic;
using System.Linq;
using ProtoBuf;

namespace SteelsFab.CadCam.Shared.Core
{
    [ProtoContract(SkipConstructor = true)]
    internal partial class SplineParameter : IShapeParameter
    {
        internal const int MaxDegree = 10;

        [ProtoMember(1)]
        private readonly int mPointsPerControlPoint = 30;

        [ProtoMember(2)]
        private readonly bool calculateKnotVector;

        [ProtoMember(3)]
        private List<UnitPoint> mControlPoints;

        [ProtoMember(4)]
        private List<UnitPoint> mSplinePoints = [];

        [ProtoMember(5, AsReference = true)]
        private List<float> mKnotVector;

        [ProtoMember(6, AsReference = true)]
        private List<float> mWeights;
        [ProtoMember(10)]
        private List<UnitPoint>? mFitPoints;

        [ProtoMember(11)]
        private List<double>? preciseKnots;

        [ProtoMember(12)]
        private List<double>? preciseWeights;

        [ProtoMember(13)]
        internal bool IsPeriodic { get; private set; }

        public List<UnitPoint> ControlPoints
        {
            get => mControlPoints;
            set
            {
                mControlPoints = value;
                SetDirty(isDirty: true);
            }
        }

        public List<UnitPoint> SplinePoints
        {
            get => mSplinePoints;
            set
            {
                mSplinePoints = value;
                SetDirty(isDirty: true);
            }
        }

        public List<float> KnotVector
        {
            get => mKnotVector;
            set
            {
                mKnotVector = value;
                preciseKnots = null;
                SetDirty(isDirty: true);
            }
        }

        public List<float> Weights
        {
            get => mWeights;
            [MemberNotNull(nameof(mWeights))]
            set
            {
                mWeights = value;
                preciseWeights = null;
                SetDirty(isDirty: true);
            }
        }

        [field: ProtoMember(7)]
        [LegacyName("mDegree")]
        public int Degree { get; } = 3;

        internal IReadOnlyList<double> NurbsKnots => preciseKnots ?? mKnotVector.ConvertAll(value => (double)value);

        internal IReadOnlyList<double> NurbsWeights => preciseWeights ?? mWeights.ConvertAll(value => (double)value);

        [field: ProtoMember(8)]
        [LegacyName("mKnotPointTolerance")]
        public double KnotPointTolerance { get; set; } = 1E-10;

        [field: ProtoMember(9)]
        [LegacyName("mControlPointTolerance")]
        public double ControlPointTolerance { get; set; } = 1E-10;

        public List<UnitPoint>? FitPoints
        {
            get => mFitPoints;
            set
            {
                mFitPoints = value;
                SetDirty(isDirty: true);
            }
        }

        public override UnitPoint[] Points
        {
            get => [.. mControlPoints];
            set
            {
                mControlPoints = [.. value];
                CalculatePoints();
                SetDirty(isDirty: true);
            }
        }

        public SplineParameter(UnitPoint startPoint)
        {
            mControlPoints ??= [];
            mControlPoints.Add(startPoint);
            mWeights = [1f];
            mKnotVector = [];
        }

        public SplineParameter(List<UnitPoint> controlPoints, List<float> knotValues, int degree, double controlPointTolerance, double knotPointTolerance, List<float> weights)
        {
            ArgumentNullException.ThrowIfNull(knotValues);
            calculateKnotVector = knotValues.Count == 0;
            mControlPoints = controlPoints;
            mKnotVector = knotValues;
            Degree = degree;
            ControlPointTolerance = controlPointTolerance;
            KnotPointTolerance = knotPointTolerance;
            Weights = weights;
            CalculatePoints();
        }

        internal SplineParameter(List<UnitPoint> controlPoints, List<double> knots, int degree, double controlTolerance,
            double knotTolerance, List<double> weights, bool isPeriodic)
        {
            mControlPoints = controlPoints;
            mKnotVector = knots.ConvertAll(value => (float)value);
            mWeights = weights.ConvertAll(value => (float)value);
            preciseKnots = knots.Exists(value => (double)(float)value != value) ? knots : null;
            preciseWeights = weights.Exists(value => (double)(float)value != value) ? weights : null;
            Degree = degree;
            ControlPointTolerance = controlTolerance;
            KnotPointTolerance = knotTolerance;
            IsPeriodic = isPeriodic;
            CalculatePoints();
        }

        public SplineParameter(List<UnitPoint> controlPoints, List<float> knotValues, int degree, double controlPointTolerance, double knotPointTolerance, List<float> weights, List<UnitPoint> calculatedKnotPoints)
        {
            ArgumentNullException.ThrowIfNull(knotValues);
            calculateKnotVector = knotValues.Count == 0;
            mControlPoints = controlPoints;
            mKnotVector = knotValues;
            Degree = degree;
            ControlPointTolerance = controlPointTolerance;
            KnotPointTolerance = knotPointTolerance;
            mWeights = weights;
            mSplinePoints = calculatedKnotPoints;
            SetDirty(isDirty: true);
        }

        public SplineParameter(SplineParameter splineParam)
            : this([.. (splineParam ?? throw new ArgumentNullException(nameof(splineParam))).ControlPoints], [.. splineParam.KnotVector], splineParam.Degree, splineParam.ControlPointTolerance, splineParam.KnotPointTolerance, [.. splineParam.Weights], [.. splineParam.SplinePoints])
        {
            preciseKnots = splineParam.preciseKnots?.ToList();
            preciseWeights = splineParam.preciseWeights?.ToList();
            calculateKnotVector = splineParam.calculateKnotVector;
            IsPeriodic = splineParam.IsPeriodic;
        }

        [ProtoAfterDeserialization]
        private void OnProtoDeserialized()
        {
            mSplinePoints ??= [];
            mKnotVector ??= [];
            mWeights ??= [.. Enumerable.Repeat(1f, mControlPoints?.Count ?? 0)];
        }

        public override void SetPoint(int pointToChange, UnitPoint point)
        {
            if (mControlPoints.Count == pointToChange)
            {
                if (!calculateKnotVector && mKnotVector.Count != 0)
                {
                    return;
                }

                if (mControlPoints.Last() == point)
                {
                    return;
                }
                mControlPoints.Add(point);
                mWeights.Add(1f);
            }
            else
            {
                if (pointToChange >= mControlPoints.Count)
                {
                    return;
                }
                mControlPoints[pointToChange] = point;
                if (IsPeriodic)
                {
                    int cycleLength = mControlPoints.Count - Degree;
                    if (pointToChange < Degree)
                    {
                        mControlPoints[pointToChange + cycleLength] = point;
                    }
                    else if (pointToChange >= cycleLength)
                    {
                        mControlPoints[pointToChange - cycleLength] = point;
                    }
                }
            }
            CalculatePoints();
            SetDirty(isDirty: true);
        }

        public override void AddOffset(UnitPoint offset)
        {
            for (int i = 0; i < SplinePoints.Count; i++)
            {
                UnitPoint value = SplinePoints[i] + offset;
                mSplinePoints[i] = value;
            }
            for (int j = 0; j < ControlPoints.Count; j++)
            {
                UnitPoint unitPoint = ControlPoints[j] + offset;
                mControlPoints[j] = unitPoint;
            }
            SetDirty(isDirty: true);
        }

        public override void ChangeParameterOrder()
        {
            mControlPoints.Reverse();
            mWeights.Reverse();
            preciseWeights?.Reverse();
            if (mKnotVector.Count != 0)
            {
                IReadOnlyList<double> knots = NurbsKnots;
                double start = knots[0], end = knots[^1];
                List<double> reversed = [.. knots.Reverse().Select(value => start + (end - value))];
                mKnotVector = reversed.ConvertAll(value => (float)value);
                preciseKnots = reversed.Exists(value => (double)(float)value != value) ? reversed : null;
            }
            mSplinePoints.Reverse();
            SetDirty(isDirty: true);
        }

        public override IShapeParameter CloneParameter()
        {
            return NewSpline(this);
        }

        public static SplineParameter NewSpline(SplineParameter spline)
        {
            SplineParameter splineParameter = new(spline);
            ArgumentNullException.ThrowIfNull(spline);
            spline.CloneExtraPropertiesTo(splineParameter);
            return splineParameter;
        }

        private void InitKnotVector()
        {
            if (calculateKnotVector)
            {
                float[] array = new float[mControlPoints.Count + Degree + 1];
                for (int i = 0; i < Degree; i++)
                {
                    array[i] = 0f;
                }
                for (int j = Degree + 1; j < array.Length - (Degree + 1); j++)
                {
                    array[j] = (j - (float)Degree) / (mControlPoints.Count - 1f - Degree + 1f);
                }
                for (int k = array.Length - (Degree + 1); k < array.Length; k++)
                {
                    array[k] = 1f;
                }
                mKnotVector = [.. array];
            }
        }

        private readonly record struct WeightedPoint(double X, double Y, double Weight)
        {
            public UnitPoint Position => new(X, Y);
            public bool IsFinite => double.IsFinite(X) && double.IsFinite(Y) && double.IsFinite(Weight) && Weight > 0;

            public static WeightedPoint Blend(WeightedPoint left, WeightedPoint right, double fraction)
            {
                if (fraction == 0)
                {
                    return left;
                }

                if (fraction == 1)
                {
                    return right;
                }

                // Keep positions divided by weight to avoid overflowing X * Weight or Y * Weight.
                double rightWeight = fraction * right.Weight;
                double weight = ((1 - fraction) * left.Weight) + rightWeight;
                double mix = rightWeight / weight;
                return new(((1 - mix) * left.X) + (mix * right.X), ((1 - mix) * left.Y) + (mix * right.Y), weight);
            }
        }

        private WeightedPoint EvaluateBlossom(IReadOnlyList<double> knots, IReadOnlyList<double> weights, int span,
            double start, double end, int endArgumentCount, Span<WeightedPoint> work)
        {
            for (int i = 0; i <= Degree; i++)
            {
                int index = span - Degree + i;
                UnitPoint point = mControlPoints[index];
                work[i] = new(point.XWhole, point.YWhole, weights[index]);
            }

            for (int level = 1; level <= Degree; level++)
            {
                double argument = level <= Degree - endArgumentCount ? start : end;
                for (int i = Degree; i >= level; i--)
                {
                    int index = span - Degree + i;
                    double fraction = (argument - knots[index]) / (knots[index + Degree + 1 - level] - knots[index]);
                    work[i] = WeightedPoint.Blend(work[i - 1], work[i], fraction);
                }
            }
            return work[Degree];
        }

        private void CalculatePoints()
        {
            mSplinePoints.Clear();
            int count = mControlPoints.Count;
            if (count <= Degree || Degree is < 1 or > MaxDegree)
            {
                mSplinePoints.AddRange(mControlPoints);
                return;
            }

            InitKnotVector();
            IReadOnlyList<double> knots = NurbsKnots;
            IReadOnlyList<double> weights = NurbsWeights;
            if (knots.Count != count + Degree + 1 || weights.Count != count)
            {
                mSplinePoints.AddRange(mControlPoints);
                return;
            }

            int spanCount = 0;
            for (int span = Degree; span < count; span++)
            {
                if (knots[span] < knots[span + 1])
                {
                    spanCount++;
                }
            }
            if (spanCount == 0)
            {
                mSplinePoints.AddRange(mControlPoints);
                return;
            }

            int stepsPerSpan = Math.Max(1, count * Math.Max(1, mPointsPerControlPoint) / spanCount);
            Span<WeightedPoint> work = stackalloc WeightedPoint[Degree + 1];
            int lastSpan = Degree;
            for (int span = Degree; span < count; span++)
            {
                double start = knots[span], end = knots[span + 1];
                if (start >= end)
                {
                    continue;
                }

                for (int step = 0; step < stepsPerSpan; step++)
                {
                    double parameter = start + ((end - start) * ((double)step / stepsPerSpan));
                    mSplinePoints.Add(EvaluateBlossom(knots, weights, span, parameter, parameter, 0, work).Position);
                }
                lastSpan = span;
            }
            mSplinePoints.Add(IsPeriodic ? mSplinePoints[0] : EvaluateBlossom(knots, weights, lastSpan, knots[count], knots[count], 0, work).Position);
        }
    }
}
