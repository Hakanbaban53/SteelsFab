using System;
using System.Collections.Generic;
using System.Linq;
using ProtoBuf;

namespace SteelsCAM.CadCam
{
    [Serializable]
    [ProtoContract(SkipConstructor = true)]
    public partial class SplineParameter : IShapeParameter
    {
        internal const int MaxDegree = 10;

        [ProtoMember(1)]
        private readonly int mPointsPerControlPoint = 30;

        [ProtoMember(2)]
        private bool calculateKnotVector;

        [ProtoMember(3)]
        private List<UnitPoint> mControlPoints;

        [ProtoMember(4)]
        private List<UnitPoint> mSplinePoints = new();

        [ProtoMember(5, AsReference = true)]
        private List<float> mKnotVector;

        [ProtoMember(6, AsReference = true)]
        private List<float> mWeights;

        [ProtoMember(7)]
        private int mDegree = 3;

        [ProtoMember(8)]
        private double mKnotPointTolerance = 1E-10;

        [ProtoMember(9)]
        private double mControlPointTolerance = 1E-10;

        [ProtoMember(10)]
        private List<UnitPoint> mFitPoints;

        [ProtoMember(11)]
        private List<double> preciseKnots;

        [ProtoMember(12)]
        private List<double> preciseWeights;

        [ProtoMember(13)]
        internal bool IsPeriodic { get; private set; }

        public List<UnitPoint> ControlPoints
        {
            get
            {
                return mControlPoints;
            }
            set
            {
                mControlPoints = value;
                SetDirty(isDirty: true);
            }
        }

        public List<UnitPoint> SplinePoints
        {
            get
            {
                return mSplinePoints;
            }
            set
            {
                mSplinePoints = value;
                SetDirty(isDirty: true);
            }
        }

        public List<float> KnotVector
        {
            get
            {
                return mKnotVector;
            }
            set
            {
                mKnotVector = value;
                preciseKnots = null;
                SetDirty(isDirty: true);
            }
        }

        public List<float> Weights
        {
            get
            {
                return mWeights;
            }
            set
            {
                mWeights = value;
                preciseWeights = null;
                SetDirty(isDirty: true);
            }
        }

        public int Degree => mDegree;

        internal IReadOnlyList<double> NurbsKnots => preciseKnots ?? mKnotVector.ConvertAll(value => (double)value);

        internal IReadOnlyList<double> NurbsWeights => preciseWeights ?? mWeights.ConvertAll(value => (double)value);

        public double KnotPointTolerance
        {
            get
            {
                return mKnotPointTolerance;
            }
            set
            {
                mKnotPointTolerance = value;
            }
        }

        public double ControlPointTolerance
        {
            get
            {
                return mControlPointTolerance;
            }
            set
            {
                mControlPointTolerance = value;
            }
        }

        public List<UnitPoint> FitPoints
        {
            get
            {
                return mFitPoints;
            }
            set
            {
                mFitPoints = value;
                SetDirty(isDirty: true);
            }
        }

        public override UnitPoint[] Points
        {
            get
            {
                return mControlPoints.ToArray();
            }
            set
            {
                mControlPoints = value.ToList();
                CalculatePoints();
                SetDirty(isDirty: true);
            }
        }

        public SplineParameter(UnitPoint startPoint)
        {
            if (mControlPoints == null)
            {
                mControlPoints = new List<UnitPoint>();
            }
            mControlPoints.Add(startPoint);
            mWeights = new List<float>();
            mWeights.Add(1f);
            mKnotVector = new List<float>();
        }

        public SplineParameter(List<UnitPoint> controlPoints, List<float> knotValues, int degree, double controlPointTolerance, double knotPointTolerance, List<float> weights)
        {
            calculateKnotVector = knotValues.Count == 0;
            mControlPoints = controlPoints;
            mKnotVector = knotValues;
            mDegree = degree;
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
            mDegree = degree;
            mControlPointTolerance = controlTolerance;
            mKnotPointTolerance = knotTolerance;
            IsPeriodic = isPeriodic;
            CalculatePoints();
        }

        public SplineParameter(List<UnitPoint> controlPoints, List<float> knotValues, int degree, double controlPointTolerance, double knotPointTolerance, List<float> weights, List<UnitPoint> calculatedKnotPoints)
        {
            calculateKnotVector = knotValues.Count == 0;
            mControlPoints = controlPoints;
            mKnotVector = knotValues;
            mDegree = degree;
            mControlPointTolerance = controlPointTolerance;
            mKnotPointTolerance = knotPointTolerance;
            mWeights = weights;
            mSplinePoints = calculatedKnotPoints;
            SetDirty(isDirty: true);
        }

        public SplineParameter(SplineParameter splineParam)
            : this(splineParam.ControlPoints.ToList(), splineParam.KnotVector.ToList(), splineParam.Degree, splineParam.ControlPointTolerance, splineParam.KnotPointTolerance, splineParam.Weights.ToList(), splineParam.SplinePoints.ToList())
        {
            preciseKnots = splineParam.preciseKnots?.ToList();
            preciseWeights = splineParam.preciseWeights?.ToList();
            calculateKnotVector = splineParam.calculateKnotVector;
            IsPeriodic = splineParam.IsPeriodic;
        }

        [ProtoAfterDeserialization]
        private void OnProtoDeserialized()
        {
            if (mSplinePoints == null)
            {
                mSplinePoints = new List<UnitPoint>();
            }
            if (mKnotVector == null)
            {
                mKnotVector = new List<float>();
            }
            mWeights ??= Enumerable.Repeat(1f, mControlPoints?.Count ?? 0).ToList();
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
                    int cycleLength = mControlPoints.Count - mDegree;
                    if (pointToChange < mDegree)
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
                UnitPoint value2 = ControlPoints[j] + offset;
                mControlPoints[j] = value2;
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
                List<double> reversed = knots.Reverse().Select(value => start + (end - value)).ToList();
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
            spline.CloneExtraPropertiesTo(splineParameter);
            return splineParameter;
        }

        private void InitKnotVector()
        {
            if (calculateKnotVector)
            {
                float[] array = new float[mControlPoints.Count + mDegree + 1];
                for (int i = 0; i < mDegree; i++)
                {
                    array[i] = 0f;
                }
                for (int j = mDegree + 1; j < array.Length - (mDegree + 1); j++)
                {
                    array[j] = (j - (float)mDegree) / (mControlPoints.Count - 1f - mDegree + 1f);
                }
                for (int k = array.Length - (mDegree + 1); k < array.Length; k++)
                {
                    array[k] = 1f;
                }
                mKnotVector = new List<float>(array);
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
                double weight = (1 - fraction) * left.Weight + rightWeight;
                double mix = rightWeight / weight;
                return new((1 - mix) * left.X + mix * right.X, (1 - mix) * left.Y + mix * right.Y, weight);
            }
        }

        private WeightedPoint EvaluateBlossom(IReadOnlyList<double> knots, IReadOnlyList<double> weights, int span,
            double start, double end, int endArgumentCount, Span<WeightedPoint> work)
        {
            for (int i = 0; i <= mDegree; i++)
            {
                int index = span - mDegree + i;
                UnitPoint point = mControlPoints[index];
                work[i] = new(point.XWhole, point.YWhole, weights[index]);
            }

            for (int level = 1; level <= mDegree; level++)
            {
                double argument = level <= mDegree - endArgumentCount ? start : end;
                for (int i = mDegree; i >= level; i--)
                {
                    int index = span - mDegree + i;
                    double fraction = (argument - knots[index]) / (knots[index + mDegree + 1 - level] - knots[index]);
                    work[i] = WeightedPoint.Blend(work[i - 1], work[i], fraction);
                }
            }
            return work[mDegree];
        }

        private void CalculatePoints()
        {
            mSplinePoints.Clear();
            int count = mControlPoints.Count;
            if (count <= mDegree || mDegree is < 1 or > MaxDegree)
            {
                mSplinePoints.AddRange(mControlPoints);
                return;
            }

            InitKnotVector();
            IReadOnlyList<double> knots = NurbsKnots;
            IReadOnlyList<double> weights = NurbsWeights;
            if (knots.Count != count + mDegree + 1 || weights.Count != count)
            {
                mSplinePoints.AddRange(mControlPoints);
                return;
            }

            int spanCount = 0;
            for (int span = mDegree; span < count; span++)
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
            Span<WeightedPoint> work = stackalloc WeightedPoint[mDegree + 1];
            int lastSpan = mDegree;
            for (int span = mDegree; span < count; span++)
            {
                double start = knots[span], end = knots[span + 1];
                if (start >= end)
                {
                    continue;
                }

                for (int step = 0; step < stepsPerSpan; step++)
                {
                    double parameter = start + (end - start) * ((double)step / stepsPerSpan);
                    mSplinePoints.Add(EvaluateBlossom(knots, weights, span, parameter, parameter, 0, work).Position);
                }
                lastSpan = span;
            }
            mSplinePoints.Add(IsPeriodic ? mSplinePoints[0] : EvaluateBlossom(knots, weights, lastSpan, knots[count], knots[count], 0, work).Position);
        }
    }
}
