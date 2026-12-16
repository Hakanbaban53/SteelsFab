using System;
using System.Collections.Generic;
using System.Linq;
using ProtoBuf;

namespace SteelsCAM.CadCam;

[Serializable]
[ProtoContract(SkipConstructor = true)]
public class SplineParameter : IShapeParameter
{
	[ProtoMember(1)]
	private readonly int mPointsPerControlPoint = 30;

	[ProtoMember(2)]
	private bool calculateKnotVector;

	[ProtoMember(3)]
	private List<UnitPoint> mControlPoints;

	[ProtoMember(4)]
	private List<UnitPoint> mSplinePoints = new List<UnitPoint>();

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
			SetDirty(isDirty: true);
		}
	}

	public int Degree => mDegree;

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
	}

	public override void SetPoint(int pointToChange, UnitPoint point)
	{
		if (mControlPoints.Count == pointToChange)
		{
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
		mSplinePoints.Reverse();
		SetDirty(isDirty: true);
	}

	public override IShapeParameter CloneParameter()
	{
		return NewSpline(this);
	}

	public static SplineParameter NewSpline(SplineParameter spline)
	{
		SplineParameter splineParameter = new SplineParameter(spline.ControlPoints.ToList(), spline.KnotVector.ToList(), spline.Degree, spline.ControlPointTolerance, spline.KnotPointTolerance, spline.Weights.ToList(), spline.SplinePoints.ToList());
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
				array[j] = ((float)j - (float)mDegree) / ((float)mControlPoints.Count - 1f - (float)mDegree + 1f);
			}
			for (int k = array.Length - (mDegree + 1); k < array.Length; k++)
			{
				array[k] = 1f;
			}
			mKnotVector = new List<float>(array);
		}
	}

	private UnitPoint GetSplinePoint(double time)
	{
		double num = 0.0;
		double num2 = 0.0;
		double num3 = 0.0;
		double[] array = new double[mControlPoints.Count];
		for (int i = 0; i < mControlPoints.Count; i++)
		{
			array[i] = CalculateRational(time, i);
			num += array[i] * mControlPoints[i].XWhole;
			num2 += array[i] * mControlPoints[i].YWhole;
			num3 += array[i];
		}
		num /= num3;
		num2 /= num3;
		return new UnitPoint(num, num2);
	}

	private double CalculateRational(double time, int controlPointIndex)
	{
		return (double)mWeights[controlPointIndex] * CoxDeBoorBlending(time, controlPointIndex, mDegree);
	}

	private double CoxDeBoorBlending(double time, int controlPointIndex, int degree)
	{
		float num = mKnotVector[controlPointIndex];
		float num2 = mKnotVector[controlPointIndex + 1];
		float num3 = mKnotVector[controlPointIndex + degree];
		float num4 = mKnotVector[controlPointIndex + degree + 1];
		if (degree == 0)
		{
			if ((double)num <= time && time <= (double)num2)
			{
				return 1.0;
			}
			return 0.0;
		}
		double num5 = ((num3 == num) ? 0.0 : ((time - (double)num) / (double)(num3 - num) * CoxDeBoorBlending(time, controlPointIndex, degree - 1)));
		double num6 = ((num4 == num2) ? 0.0 : (((double)num4 - time) / (double)(num4 - num2) * CoxDeBoorBlending(time, controlPointIndex + 1, degree - 1)));
		return num5 + num6;
	}

	private void CalculatePoints()
	{
		mSplinePoints.Clear();
		if (mControlPoints.Count <= 2)
		{
			mSplinePoints.AddRange(mControlPoints);
			return;
		}
		InitKnotVector();
		int num = mControlPoints.Count * mPointsPerControlPoint;
		float num2 = mKnotVector.Last();
		bool flag;
		if (flag = num2 == 0f)
		{
			num2 = mKnotVector.First();
		}
		int num3 = num - 1;
		mSplinePoints.Add(mControlPoints.First());
		for (int i = 0; i < num; i++)
		{
			float num4 = num2 * (float)i / (float)num3;
			if (num4 >= mKnotVector[mDegree])
			{
				UnitPoint splinePoint = GetSplinePoint(num4);
				if (!splinePoint.IsNaN && !splinePoint.IsEmpty && !splinePoint.IsNull)
				{
					mSplinePoints.Add(splinePoint);
				}
			}
		}
		mSplinePoints.Add(mControlPoints.Last());
		if (flag && mSplinePoints.Count > 1)
		{
			UnitPoint value = mSplinePoints.First();
			UnitPoint value2 = mSplinePoints.Last();
			mSplinePoints[0] = value2;
			mSplinePoints[mSplinePoints.Count - 1] = value;
		}
	}
}
