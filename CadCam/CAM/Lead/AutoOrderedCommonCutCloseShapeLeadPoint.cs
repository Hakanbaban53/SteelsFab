using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.WPFCanvas;
using ProtoBuf;

namespace SteelsCAM.CadCam.CAM.Lead;

[Serializable]
[ProtoContract]
public class AutoOrderedCommonCutCloseShapeLeadPoint : LeadPoint
{
	[CompilerGenerated]
	private sealed class Class260
	{
		public Guid guid_0;

		public bool method_0(CommonCutLeadPatternSelectionHelper.LeadObjectDetail leadObjectDetail_0)
		{
			return leadObjectDetail_0.LeadGroupId == guid_0;
		}
	}

	[CompilerGenerated]
	private sealed class Class261
	{
		public AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint_0;

		public void method_0(AutoOrderedCommonCutLeadPoint autoOrderedCommonCutLeadPoint_0)
		{
			if (autoOrderedCommonCutLeadPoint_0 != null)
			{
				autoOrderedCommonCutCloseShapeLeadPoint_0.AutoOrderedCommonCutLeadPoints.Add(autoOrderedCommonCutLeadPoint_0.Clone() as AutoOrderedCommonCutLeadPoint);
			}
		}
	}

	[CompilerGenerated]
	private sealed class Class263
	{
		public WPFCamCanvas wpfcamCanvas_0;

		public UnitPoint unitPoint_0;

		public bool method_0(IDrawObject idrawObject_0)
		{
			return idrawObject_0.PointInObject(wpfcamCanvas_0, unitPoint_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class264
	{
		public Class263 class263_0;

		public CloseShapeTool closeShapeTool_0;

		public bool method_0(Tuple<CloseShapeTool, List<CloseShapeTool>> tuple_0)
		{
			return tuple_0.Item1 == closeShapeTool_0;
		}
	}

	[CompilerGenerated]
	private sealed class Class265
	{
		public Class263 class263_0;

		public CloseShapeTool closeShapeTool_0;

		public bool method_0(Tuple<CloseShapeTool, List<CloseShapeTool>> tuple_0)
		{
			return tuple_0.Item2.FirstOrDefault((CloseShapeTool closeShapeTool_1) => closeShapeTool_1 == closeShapeTool_0) != null;
		}

		public bool method_1(CloseShapeTool closeShapeTool_1)
		{
			return closeShapeTool_1 == closeShapeTool_0;
		}
	}

	[CompilerGenerated]
	private sealed class Class266
	{
		public WPFCamCanvas wpfcamCanvas_0;

		public UnitPoint unitPoint_0;

		public bool method_0(IDrawObject idrawObject_0)
		{
			return idrawObject_0.PointInObject(wpfcamCanvas_0, unitPoint_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class267
	{
		public UnitPoint unitPoint_0;

		public double method_0(CloseShapeTool closeShapeTool_0)
		{
			return PointHelper.Distance(ShapeHelper.GetStartPoint(closeShapeTool_0.CloseShapeParam.DrawingObjects.First()), unitPoint_0);
		}

		public double method_1(CloseShapeTool closeShapeTool_0)
		{
			return PointHelper.Distance(ShapeHelper.GetEndPoint(closeShapeTool_0.CloseShapeParam.DrawingObjects.Last()), unitPoint_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class268
	{
		public List<IDrawObject> list_0;

		public List<LineTool> list_1;

		public List<LineTool> list_2;

		public List<CloseShapeTool> list_3;

		public void method_0(CloseShapeTool closeShapeTool_0)
		{
			list_0.AddRange(closeShapeTool_0.CloseShapeParam.DrawingObjects.CloneWithSameId());
		}

		public void method_1(LineTool lineTool_0)
		{
			list_2.Remove(lineTool_0);
		}

		public void method_2(LineTool lineTool_0)
		{
			list_1.Remove(lineTool_0);
		}

		public void method_3(List<LineTool> list_4)
		{
			list_3.Add(CloseShapeTool.CreateCloseShapeFromShapes(list_4.Cast<IDrawObject>().ToList(), bool_0: true));
		}
	}

	[CompilerGenerated]
	private sealed class Class269
	{
		public LineTool lineTool_0;

		public bool method_0(LineTool lineTool_1)
		{
			return LineHelper.IsLinesOverlapping(lineTool_0.LineParam, lineTool_1.LineParam) != CommonEnums.LineOverLapType.NoOverlap;
		}
	}

	[CompilerGenerated]
	private sealed class Class270
	{
		public LineTool lineTool_0;

		public bool method_0(LineTool lineTool_1)
		{
			return LineHelper.IsLinesOverlapping(lineTool_0.LineParam, lineTool_1.LineParam) != CommonEnums.LineOverLapType.NoOverlap;
		}
	}

	[CompilerGenerated]
	private sealed class Class271
	{
		public LineTool lineTool_0;

		public bool method_0(LineTool lineTool_1)
		{
			return LineHelper.IsLinesOverlapping(lineTool_0.LineParam, lineTool_1.LineParam) != CommonEnums.LineOverLapType.NoOverlap;
		}
	}

	[CompilerGenerated]
	private sealed class Class272
	{
		public List<LineTool> list_0;

		public void method_0(LineTool lineTool_0)
		{
			list_0.Remove(lineTool_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class273
	{
		public Class272 class272_0;

		public LineTool lineTool_0;

		public bool method_0(LineTool lineTool_1)
		{
			return smethod_37(lineTool_1.LineParam.Angle, lineTool_0.LineParam.Angle);
		}
	}

	[CompilerGenerated]
	private sealed class Class274
	{
		public Class272 class272_0;

		public UnitPoint unitPoint_0;

		public double method_0(List<LineTool> list_0)
		{
			return PointHelper.Distance(list_0[0].LineParam.StartPoint, unitPoint_0);
		}

		public double method_1(List<LineTool> list_0)
		{
			return PointHelper.Distance(list_0.Last().LineParam.EndPoint, unitPoint_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class275
	{
		public List<LineTool> list_0;

		public void method_0(LineTool lineTool_0)
		{
			list_0.Remove(lineTool_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class276
	{
		public Class275 class275_0;

		public LineTool lineTool_0;

		public bool method_0(LineTool lineTool_1)
		{
			return smethod_37(lineTool_1.LineParam.Angle, lineTool_0.LineParam.Angle);
		}
	}

	[CompilerGenerated]
	private sealed class Class277
	{
		public Class275 class275_0;

		public UnitPoint unitPoint_0;

		public double method_0(List<LineTool> list_0)
		{
			return PointHelper.Distance(list_0[0].LineParam.StartPoint, unitPoint_0);
		}

		public double method_1(List<LineTool> list_0)
		{
			return PointHelper.Distance(list_0.Last().LineParam.EndPoint, unitPoint_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class278
	{
		public int int_0;

		public WPFCamCanvas camCanvas;

		public bool method_0(LeadPoint leadPoint_0)
		{
			if (leadPoint_0.CamShape != null)
			{
				return leadPoint_0.CamShape.CommoncutGroupId == int_0;
			}
			return false;
		}

		public void method_1(LeadPoint leadPoint_0)
		{
			camCanvas.ToolPath.Remove(leadPoint_0);
		}
	}

	[ProtoMember(1)]
	private bool mIsSliceCut;

	[ProtoMember(2, AsReference = true)]
	public List<AutoOrderedCommonCutLeadPoint> AutoOrderedCommonCutLeadPoints { get; private set; }

	[ProtoMember(3)]
	public Dictionary<string, int> PartQtyDetails { get; set; }

	[ProtoMember(4, AsReference = true)]
	public List<string> ParticipatedCamShapesUniqueIds { get; set; }

	public bool IsSliceCut
	{
		get
		{
			return mIsSliceCut;
		}
		set
		{
			mIsSliceCut = value;
		}
	}

	public static WPFCamCanvas CurrentCanvas { get; set; }

	public AutoOrderedCommonCutCloseShapeLeadPoint()
	{
		AutoOrderedCommonCutLeadPoints = new List<AutoOrderedCommonCutLeadPoint>();
		PartQtyDetails = new Dictionary<string, int>();
		ParticipatedCamShapesUniqueIds = new List<string>();
	}

	internal AutoOrderedCommonCutCloseShapeLeadPoint(LeadPoint leadPoint_0)
		: base(leadPoint_0)
	{
		AutoOrderedCommonCutLeadPoints = new List<AutoOrderedCommonCutLeadPoint>();
		PartQtyDetails = new Dictionary<string, int>();
		ParticipatedCamShapesUniqueIds = new List<string>();
	}

	internal AutoOrderedCommonCutCloseShapeLeadPoint(LeadSettings leadSettings_0, bool bool_0)
		: base(leadSettings_0, bool_0)
	{
		AutoOrderedCommonCutLeadPoints = new List<AutoOrderedCommonCutLeadPoint>();
		PartQtyDetails = new Dictionary<string, int>();
		ParticipatedCamShapesUniqueIds = new List<string>();
		IsLiloPointOnShapeDifferent = true;
		IsOuterLead = true;
		OperationMode = CommonEnums.eOperationMode.Cutting;
		if (bool_0)
		{
			CuttingDirection = CommonEnums.eRotationDirection.CCW;
		}
		else
		{
			CuttingDirection = CommonEnums.eRotationDirection.CW;
		}
	}

	internal AutoOrderedCommonCutCloseShapeLeadPoint(NewLeadPointInput newLeadPointInput_0, bool bool_0)
		: this(newLeadPointInput_0.GetLeadSettings(), bool_0)
	{
		CloseShapeTool closeShapeTool = newLeadPointInput_0.TargetShape as CloseShapeTool;
		CAMShapeTool targetCamShape = newLeadPointInput_0.TargetCamShape;
		_ = newLeadPointInput_0.NestedShapes;
		bool isAllowedToValidate = newLeadPointInput_0.IsAllowedToValidate;
		IsOuterLead = true;
		CamShape = targetCamShape;
		DrawObjects = closeShapeTool.CloseShapeParam.DrawingObjects.CloneWithSameId();
		OriginalDrawObject = closeShapeTool;
		DrawObjects = ShapeHelper.ArrangeShapesInContinuousOrder(DrawObjects, bool_0 ? CommonEnums.eArc3PDirection.kCCW : CommonEnums.eArc3PDirection.kCW, bool_0: true);
		newLeadPointInput_0.IsValid = method_7(this, newLeadPointInput_0);
		newLeadPointInput_0.IsAllowedToValidate = isAllowedToValidate;
		if (!newLeadPointInput_0.IsValid.Value)
		{
			throw new LeadPointFailedException();
		}
	}

	internal AutoOrderedCommonCutCloseShapeLeadPoint(NewLeadPointManuallyInput newLeadPointManuallyInput_0, bool bool_0, double double_0)
		: this(newLeadPointManuallyInput_0.GetLeadSettings(), bool_0)
	{
		CAMShapeTool targetCamShape = newLeadPointManuallyInput_0.TargetCamShape;
		CloseShapeTool closeShapeTool = newLeadPointManuallyInput_0.TargetShape as CloseShapeTool;
		_ = newLeadPointManuallyInput_0.MousePoint;
		_ = newLeadPointManuallyInput_0.NestedShapes;
		bool isAllowedToValidate = newLeadPointManuallyInput_0.IsAllowedToValidate;
		IsOuterLead = true;
		CamShape = targetCamShape;
		DrawObjects = closeShapeTool.CloseShapeParam.DrawingObjects.CloneWithSameId();
		OriginalDrawObject = closeShapeTool;
		closeShapeTool.LeadPoint = this;
		DrawObjects = ShapeHelper.ArrangeShapesInContinuousOrder(DrawObjects, bool_0 ? CommonEnums.eArc3PDirection.kCCW : CommonEnums.eArc3PDirection.kCW, bool_0: true);
		newLeadPointManuallyInput_0.IsValid = method_7(this, newLeadPointManuallyInput_0);
		newLeadPointManuallyInput_0.IsAllowedToValidate = isAllowedToValidate;
		if (!newLeadPointManuallyInput_0.IsValid.Value)
		{
			throw new LeadPointFailedException();
		}
	}

	internal AutoOrderedCommonCutCloseShapeLeadPoint(NewLeadPointInput newLeadPointInput_0, bool bool_0, List<CommonCutLeadPatternSelectionHelper.LeadObjectDetail> list_0)
		: this(newLeadPointInput_0.GetLeadSettings(), bool_0)
	{
		CloseShapeTool originalDrawObject = newLeadPointInput_0.TargetShape as CloseShapeTool;
		CAMShapeTool targetCamShape = newLeadPointInput_0.TargetCamShape;
		_ = newLeadPointInput_0.NestedShapes;
		bool isAllowedToValidate = newLeadPointInput_0.IsAllowedToValidate;
		CamShape = targetCamShape;
		OriginalDrawObject = originalDrawObject;
		List<Guid> list = list_0.Select((CommonCutLeadPatternSelectionHelper.LeadObjectDetail leadObjectDetail_0) => leadObjectDetail_0.LeadGroupId).Distinct().ToList();
		using List<Guid>.Enumerator enumerator = list.GetEnumerator();
		while (enumerator.MoveNext())
		{
			Func<CommonCutLeadPatternSelectionHelper.LeadObjectDetail, bool> func = null;
			Guid guid_0 = enumerator.Current;
			func = (CommonCutLeadPatternSelectionHelper.LeadObjectDetail leadObjectDetail_0) => leadObjectDetail_0.LeadGroupId == guid_0;
			DrawObjects = (from leadObjectDetail_0 in list_0.Where(func)
				select leadObjectDetail_0.LeadObject.Clone()).ToList();
			// Keep the original contour ordering when handling legacy common-cut patterns.
#pragma warning disable CS0618
			DrawObjects = ShapeHelper.ArrangeShapesInContinuousOrderForPatternSelection(DrawObjects);
#pragma warning restore CS0618
			DrawObjects.ForEach((IDrawObject idrawObject_0) =>
			{
				idrawObject_0.OperationMode.Mode = CommonEnums.eOperationMode.CommonCutConsider;
			});
			newLeadPointInput_0.IsValid = method_9(this, DrawObjects, newLeadPointInput_0);
			newLeadPointInput_0.IsAllowedToValidate = isAllowedToValidate;
			if (!newLeadPointInput_0.IsValid.Value)
			{
				throw new LeadPointFailedException();
			}
		}
	}

	internal AutoOrderedCommonCutCloseShapeLeadPoint(NewLeadPointInput newLeadPointInput_0, bool bool_0, UnitPoint unitPoint_0)
		: this(newLeadPointInput_0.GetLeadSettings(), bool_0)
	{
		CloseShapeTool closeShapeTool = newLeadPointInput_0.TargetShape as CloseShapeTool;
		CAMShapeTool targetCamShape = newLeadPointInput_0.TargetCamShape;
		_ = newLeadPointInput_0.NestedShapes;
		bool isAllowedToValidate = newLeadPointInput_0.IsAllowedToValidate;
		CamShape = targetCamShape;
		DrawObjects = closeShapeTool.CloseShapeParam.DrawingObjects.CloneWithSameId();
		OriginalDrawObject = closeShapeTool;
		DrawObjects = ShapeHelper.ArrangeShapesInContinuousOrder(DrawObjects, bool_0 ? CommonEnums.eArc3PDirection.kCCW : CommonEnums.eArc3PDirection.kCW, bool_0: true);
		newLeadPointInput_0.IsValid = method_8(this, newLeadPointInput_0, unitPoint_0);
		newLeadPointInput_0.IsAllowedToValidate = isAllowedToValidate;
		if (!newLeadPointInput_0.IsValid.Value)
		{
			throw new LeadPointFailedException();
		}
	}

	private List<CloseShapeTool> method_5(List<IDrawObject> list_0)
	{
		List<IDrawObject> list = list_0.Where((IDrawObject idrawObject_0) => idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.CommoncutIgnore || idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.MicroJoint).ToList();
		if (list.Count == 0)
		{
			CloseShapeTool item = CloseShapeTool.CreateCloseShapeFromShapes(list_0.ToList(), bool_0: true);
			List<CloseShapeTool> list2 = new List<CloseShapeTool>();
			list2.Add(item);
			return list2;
		}
		List<IDrawObject> list3 = list_0.ToList();
		for (int num = 0; num < list.Count; num++)
		{
			int num2 = list3.IndexOf(list[num]);
			List<IDrawObject> list4 = list3.Skip(num2 + 1).ToList();
			list4.AddRange(list3.Take(num2).ToList());
			list3 = list4;
		}
		list_0 = list3;
		if (list_0.Count == 0)
		{
			return new List<CloseShapeTool>();
		}
		if (list_0.Count == 1)
		{
			CloseShapeTool item2 = CloseShapeTool.CreateCloseShapeFromShapes(list_0.ToList(), bool_0: true);
			List<CloseShapeTool> list5 = new List<CloseShapeTool>();
			list5.Add(item2);
			return list5;
		}
		List<CloseShapeTool> list6 = new List<CloseShapeTool>();
		List<IDrawObject> list7 = new List<IDrawObject>();
		double meetTolerance = CommonConstants.MeetTolerance;
		for (int num3 = 0; num3 < list_0.Count - 1; num3++)
		{
			IDrawObject drawObject = list_0[num3];
			IDrawObject drawObject2 = list_0[num3 + 1];
			list7.Add(drawObject);
			List<UnitPoint> source = drawObject.ShapeParam.Points.ToList();
			List<UnitPoint> source2 = drawObject2.ShapeParam.Points.ToList();
			if (!source.First().EqualsInPrecision(source2.First(), meetTolerance) && !source.First().EqualsInPrecision(source2.Last(), meetTolerance) && !source.Last().EqualsInPrecision(source2.First(), meetTolerance) && !source.Last().EqualsInPrecision(source2.Last(), meetTolerance))
			{
				CloseShapeTool item3 = CloseShapeTool.CreateCloseShapeFromShapes(list7.ToList(), bool_0: true);
				list6.Add(item3);
				list7.Clear();
				if (num3 + 1 == list_0.Count - 1)
				{
					list7.Add(drawObject2);
					CloseShapeTool item4 = CloseShapeTool.CreateCloseShapeFromShapes(list7.ToList(), bool_0: true);
					list6.Add(item4);
					list7.Clear();
					break;
				}
			}
			else if (num3 + 1 == list_0.Count - 1)
			{
				list7.Add(drawObject2);
				CloseShapeTool item5 = CloseShapeTool.CreateCloseShapeFromShapes(list7.ToList(), bool_0: true);
				list6.Add(item5);
				list7.Clear();
				break;
			}
		}
		new List<double>();
		return list6.ToList();
	}

	private List<CloseShapeTool> method_6(List<IDrawObject> list_0)
	{
		List<IDrawObject> list = list_0.Where((IDrawObject idrawObject_0) => idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.CommoncutIgnore).ToList();
		if (list.Count == 0)
		{
			CloseShapeTool item = CloseShapeTool.CreateCloseShapeFromShapes(list_0.ToList(), bool_0: true);
			List<CloseShapeTool> list2 = new List<CloseShapeTool>();
			list2.Add(item);
			return list2;
		}
		List<IDrawObject> list3 = list_0.Where((IDrawObject idrawObject_0) => idrawObject_0.OperationMode.Mode != CommonEnums.eOperationMode.CommoncutIgnore).ToList();
		list_0 = list3;
		if (list_0.Count == 0)
		{
			return new List<CloseShapeTool>();
		}
		List<CloseShapeTool> list4 = new List<CloseShapeTool>();
		List<IDrawObject> list5 = new List<IDrawObject>();
		double meetTolerance = CommonConstants.MeetTolerance;
		for (int num = 0; num < list_0.Count - 1; num++)
		{
			IDrawObject drawObject = list_0[num];
			IDrawObject drawObject2 = list_0[num + 1];
			list5.Add(drawObject);
			List<UnitPoint> source = drawObject.ShapeParam.Points.ToList();
			List<UnitPoint> source2 = drawObject2.ShapeParam.Points.ToList();
			if (!source.First().EqualsInPrecision(source2.First(), meetTolerance) && !source.First().EqualsInPrecision(source2.Last(), meetTolerance) && !source.Last().EqualsInPrecision(source2.First(), meetTolerance) && !source.Last().EqualsInPrecision(source2.Last(), meetTolerance))
			{
				CloseShapeTool item2 = CloseShapeTool.CreateCloseShapeFromShapes(list5.ToList(), bool_0: true);
				list4.Add(item2);
				list5.Clear();
				if (num + 1 == list_0.Count - 1)
				{
					list5.Add(drawObject2);
					CloseShapeTool item3 = CloseShapeTool.CreateCloseShapeFromShapes(list5.ToList(), bool_0: true);
					list4.Add(item3);
					list5.Clear();
					break;
				}
			}
			else if (num + 1 == list_0.Count - 1)
			{
				list5.Add(drawObject2);
				CloseShapeTool item4 = CloseShapeTool.CreateCloseShapeFromShapes(list5.ToList(), bool_0: true);
				list4.Add(item4);
				list5.Clear();
				break;
			}
		}
		return list4;
	}

	private bool method_7(AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint_0, NewLeadPointInput newLeadPointInput_0)
	{
		CloseShapeTool closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(DrawObjects, bool_0: true);
		List<IDrawObject> list_ = ShapeHelper.ConvertShapesToLinesAndCurves(closeShapeTool.CloseShapeParam.DrawingObjects, bool_0: true);
		ShapeHelper.ConnectShapes(ref list_);
		CommonEnums.eArc3PDirection direction = ShapeHelper.GetDirection(list_, new List<CommonEnums.eOperationMode> { CommonEnums.eOperationMode.Loop });
		if (direction == CommonEnums.eArc3PDirection.kCCW)
		{
			ShapeHelper.ReverseShapes(ref list_);
		}
		autoOrderedCommonCutCloseShapeLeadPoint_0.DrawObjects.Clear();
		autoOrderedCommonCutCloseShapeLeadPoint_0.DrawObjects.AddRange(list_);
		closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
		closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(list_);
		List<CloseShapeTool> list = method_5(closeShapeTool.CloseShapeParam.DrawingObjects);
		List<CloseShapeTool> list2 = (from closeShapeTool_0 in list
			orderby closeShapeTool_0.CloseShapeParam.DrawingObjects[0].ShapeParam.Points[0].X, closeShapeTool_0.CloseShapeParam.DrawingObjects[0].ShapeParam.Points[0].Y descending
			select closeShapeTool_0).ToList();
		for (int num = 0; num < list2.Count; num++)
		{
			CloseShapeTool closeShapeTool2 = list[num];
			List<IDrawObject> list_2 = ShapeHelper.ConvertShapesToLinesAndCurves(closeShapeTool2.CloseShapeParam.DrawingObjects, bool_0: true);
			list_2 = GetOrderedShapeForCommoncutCutting(list_2);
			closeShapeTool2 = CloseShapeTool.CreateCloseShapeFromShapes(list_2, bool_0: true);
			NewLeadPointInput newLeadPointInput = new NewLeadPointInput(closeShapeTool2, newLeadPointInput_0.TargetCamShape, new List<CAMShapeTool>(), newLeadPointInput_0.Validity, newLeadPointInput_0.WarnIntersectionAction, newLeadPointInput_0.Configuration);
			newLeadPointInput.OriginalSideCloseShape = OriginalDrawObject as CloseShapeTool;
			NewLeadPointInput newLeadPointInput_1 = newLeadPointInput;
			List<CloseShapeTool> list3 = new List<CloseShapeTool>();
			list3.Add(closeShapeTool);
			List<CloseShapeTool> list_3 = list3;
			List<IDrawObject> list_4 = smethod_24(list_3);
			if (LeadPointFactory.smethod_20(autoOrderedCommonCutCloseShapeLeadPoint_0.IsSliceCut, newLeadPointInput_1, this, closeShapeTool2, list_4) is AutoOrderedCommonCutLeadPoint item)
			{
				autoOrderedCommonCutCloseShapeLeadPoint_0.AutoOrderedCommonCutLeadPoints.Add(item);
			}
		}
		if (autoOrderedCommonCutCloseShapeLeadPoint_0.AutoOrderedCommonCutLeadPoints != null && autoOrderedCommonCutCloseShapeLeadPoint_0.AutoOrderedCommonCutLeadPoints.Count != 0)
		{
			autoOrderedCommonCutCloseShapeLeadPoint_0.DrawObjects.Clear();
			autoOrderedCommonCutCloseShapeLeadPoint_0.DrawObjects.AddRange(closeShapeTool.CloseShapeParam.DrawingObjects);
			autoOrderedCommonCutCloseShapeLeadPoint_0.LeadInPoint = autoOrderedCommonCutCloseShapeLeadPoint_0.AutoOrderedCommonCutLeadPoints.First().LeadInPoint;
			autoOrderedCommonCutCloseShapeLeadPoint_0.LiPointOnShape = autoOrderedCommonCutCloseShapeLeadPoint_0.AutoOrderedCommonCutLeadPoints.First().LiPointOnShape;
			autoOrderedCommonCutCloseShapeLeadPoint_0.LeadOutPoint = autoOrderedCommonCutCloseShapeLeadPoint_0.AutoOrderedCommonCutLeadPoints.Last().LeadOutPoint;
			autoOrderedCommonCutCloseShapeLeadPoint_0.LoPointOnShape = autoOrderedCommonCutCloseShapeLeadPoint_0.AutoOrderedCommonCutLeadPoints.Last().LoPointOnShape;
			base.SetLeadObject();
			return true;
		}
		return false;
	}

	private bool method_8(AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint_0, NewLeadPointInput newLeadPointInput_0, UnitPoint unitPoint_0)
	{
		bool flag = DrawObjects.Any((IDrawObject idrawObject_0) => idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.Loop);
		CloseShapeTool closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(DrawObjects, bool_0: true);
		string id = closeShapeTool.Id;
		List<IDrawObject> drawingObjects = closeShapeTool.CloseShapeParam.DrawingObjects;
		List<IDrawObject> list_ = ShapeHelper.ConvertShapesToLinesAndCurves(drawingObjects, bool_0: true);
		ShapeHelper.ConnectShapes(ref list_);
		CommonEnums.eArc3PDirection direction = ShapeHelper.GetDirection(list_, new List<CommonEnums.eOperationMode> { CommonEnums.eOperationMode.Loop });
		if (direction == CommonEnums.eArc3PDirection.kCCW)
		{
			ShapeHelper.ReverseShapes(ref list_);
		}
		CloseShapeTool closeShapeTool2 = (CloseShapeTool)closeShapeTool.Clone();
		closeShapeTool2.Id = id;
		closeShapeTool2.CloseShapeParam.DrawingObjects.Clear();
		closeShapeTool2.CloseShapeParam.DrawingObjects.AddRange(list_);
		closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
		closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(list_);
		IDrawObject drawObject = null;
		UnitPoint unitPoint = UnitPoint.Empty;
		List<IDrawObject> list = new List<IDrawObject>();
		for (int num = 0; num < list_.Count; num++)
		{
			IDrawObject drawObject2 = list_[num];
			if (drawObject2 == null)
			{
				continue;
			}
			switch (drawObject2.ObjectType)
			{
			case CommonEnums.eShape.Curve:
				if ((drawObject2 as CurveTool).PointInObject(CurrentCanvas, unitPoint_0))
				{
					drawObject = drawObject2;
					_ = drawObject2.ShapeParam.Points[0];
					_ = drawObject2.ShapeParam.Points[1];
					CurveTool curveTool = drawObject2 as CurveTool;
					unitPoint = CircleHelper.NearestPointOnCircle(curveTool.CurveParam.CenterPoint, curveTool.CurveParam.Radius, unitPoint_0, 0.0001);
				}
				break;
			case CommonEnums.eShape.Line:
				if ((drawObject2 as LineTool).PointInObject(CurrentCanvas, unitPoint_0))
				{
					drawObject = drawObject2;
					UnitPoint unitPoint_1 = drawObject2.ShapeParam.Points[0];
					UnitPoint unitPoint_2 = drawObject2.ShapeParam.Points[1];
					unitPoint = LineHelper.NearestPointOnLineShortExtended(ref unitPoint_1, ref unitPoint_2, ref unitPoint_0, bool_0: false);
				}
				break;
			}
			if (drawObject != null)
			{
				break;
			}
		}
		if (drawObject != null && !(unitPoint == UnitPoint.Empty))
		{
			List<LoopDetails> list_2 = new List<LoopDetails>();
			if (flag)
			{
				list_2 = LeadHelper.GetLoopDetails(closeShapeTool2);
				LeadHelper.RemoveLoops(list_2, closeShapeTool2.CloseShapeParam.DrawingObjects);
				LeadHelper.RemoveLoops(list_2, closeShapeTool.CloseShapeParam.DrawingObjects);
				LeadHelper.RemoveLoops(list_2, list_);
			}
			LoopDetails loopDetails = null;
			loopDetails = ((drawObject.OperationMode.Mode != CommonEnums.eOperationMode.Loop) ? LeadHelper.FindLoopBasedOnPoint(unitPoint_0, list_2, CurrentCanvas.CoOrdinateSys.GetHitWidth()) : LeadHelper.FindLoopBasedOnLoopObject(drawObject, list_2));
			LeadHelper.AddLoops(list_2, loopDetails, closeShapeTool2.CloseShapeParam.DrawingObjects);
			LeadHelper.AddLoops(list_2, loopDetails, closeShapeTool.CloseShapeParam.DrawingObjects);
			LeadHelper.AddLoops(list_2, loopDetails, list_);
			if (loopDetails != null && list_.Count > loopDetails.Index)
			{
				drawObject = list_[loopDetails.Index];
				unitPoint = loopDetails.MeetPoint;
			}
			DrawObjects.Clear();
			DrawObjects.AddRange(list_);
			bool flag2 = false;
			bool flag3 = false;
			if (drawObject.OperationMode.Mode != CommonEnums.eOperationMode.Loop)
			{
				if (drawObject.ObjectType == CommonEnums.eShape.Line)
				{
					LineTool lineTool = drawObject as LineTool;
					if (!lineTool.LineParam.StartPoint.EqualsInPrecision4(unitPoint) && !lineTool.LineParam.EndPoint.EqualsInPrecision4(unitPoint))
					{
						flag2 = true;
						IDrawObject drawObject3 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(lineTool.LineParam.StartPoint, unitPoint));
						drawObject3.OperationMode.Mode = drawObject.OperationMode.Mode;
						list.Add(drawObject3);
						IDrawObject drawObject4 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(unitPoint, lineTool.LineParam.EndPoint));
						drawObject4.OperationMode.Mode = drawObject.OperationMode.Mode;
						list.Add(drawObject4);
					}
					else
					{
						flag3 = lineTool.LineParam.StartPoint.EqualsInPrecision4(unitPoint);
					}
				}
				else if (drawObject.ObjectType == CommonEnums.eShape.Curve)
				{
					CurveTool curveTool2 = drawObject as CurveTool;
					if (!curveTool2.CurveParam.StartPoint.EqualsInPrecision4(unitPoint) && !curveTool2.CurveParam.EndPoint.EqualsInPrecision4(unitPoint))
					{
						flag2 = true;
						CurveParameter shapeParam = new CurveParameter(curveTool2.CurveParam.CenterPoint, curveTool2.CurveParam.Radius, curveTool2.CurveParam.StartPoint, unitPoint, curveTool2.CurveParam.Direction);
						IDrawObject drawObject5 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, shapeParam);
						drawObject5.OperationMode.Mode = drawObject.OperationMode.Mode;
						list.Add(drawObject5);
						CurveParameter shapeParam2 = new CurveParameter(curveTool2.CurveParam.CenterPoint, curveTool2.CurveParam.Radius, unitPoint, curveTool2.CurveParam.EndPoint, curveTool2.CurveParam.Direction);
						IDrawObject drawObject6 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, shapeParam2);
						drawObject6.OperationMode.Mode = drawObject.OperationMode.Mode;
						list.Add(drawObject6);
					}
					else
					{
						flag3 = curveTool2.CurveParam.StartPoint.EqualsInPrecision4(unitPoint);
					}
				}
			}
			int num2 = DrawObjects.IndexOf(drawObject);
			List<IDrawObject> list2 = new List<IDrawObject>();
			if (flag2)
			{
				list2.Add(list.Last());
				if (num2 != DrawObjects.Count - 1)
				{
					list2.AddRange(DrawObjects.Skip(num2 + 1));
				}
				if (num2 > 0)
				{
					list2.AddRange(DrawObjects.Take(num2));
				}
				list2.Add(list.First());
			}
			else
			{
				if (!flag3)
				{
					while (drawObject.OperationMode.Mode == CommonEnums.eOperationMode.Loop)
					{
						num2 = ((num2 != DrawObjects.Count - 1) ? (num2 + 1) : 0);
						drawObject = DrawObjects[num2];
					}
				}
				list2.Add(drawObject);
				if (num2 != DrawObjects.Count - 1)
				{
					list2.AddRange(DrawObjects.Skip(num2 + 1));
				}
				if (num2 > 0)
				{
					list2.AddRange(DrawObjects.Take(num2));
				}
			}
			DrawObjects = list2;
			List<CloseShapeTool> list3 = method_6(DrawObjects);
			int num3 = 0;
			while (true)
			{
				if (num3 < list3.Count)
				{
					CloseShapeTool closeShapeTool3 = list3[num3];
					List<IDrawObject> list_3 = ShapeHelper.ConvertShapesToLinesAndCurves(closeShapeTool3.CloseShapeParam.DrawingObjects, bool_0: true);
					list_3 = GetOrderedShapeForCommoncutCutting(list_3);
					closeShapeTool3 = CloseShapeTool.CreateCloseShapeFromShapes(list_3, bool_0: true);
					NewLeadPointInput newLeadPointInput_1 = new NewLeadPointInput(closeShapeTool3, newLeadPointInput_0.TargetCamShape, new List<CAMShapeTool>(), newLeadPointInput_0.Validity, newLeadPointInput_0.WarnIntersectionAction, newLeadPointInput_0.Configuration);
					if (!(LeadPointFactory.smethod_21(autoOrderedCommonCutCloseShapeLeadPoint_0.IsSliceCut, newLeadPointInput_1, autoOrderedCommonCutCloseShapeLeadPoint_0, closeShapeTool3, unitPoint_0) is AutoOrderedCommonCutLeadPoint item))
					{
						break;
					}
					autoOrderedCommonCutCloseShapeLeadPoint_0.AutoOrderedCommonCutLeadPoints.Add(item);
					num3++;
					continue;
				}
				autoOrderedCommonCutCloseShapeLeadPoint_0.LeadInPoint = autoOrderedCommonCutCloseShapeLeadPoint_0.AutoOrderedCommonCutLeadPoints.First().LeadInPoint;
				autoOrderedCommonCutCloseShapeLeadPoint_0.LiPointOnShape = autoOrderedCommonCutCloseShapeLeadPoint_0.AutoOrderedCommonCutLeadPoints.First().LiPointOnShape;
				autoOrderedCommonCutCloseShapeLeadPoint_0.LeadOutPoint = autoOrderedCommonCutCloseShapeLeadPoint_0.AutoOrderedCommonCutLeadPoints.Last().LeadOutPoint;
				autoOrderedCommonCutCloseShapeLeadPoint_0.LoPointOnShape = autoOrderedCommonCutCloseShapeLeadPoint_0.AutoOrderedCommonCutLeadPoints.Last().LoPointOnShape;
				base.SetLeadObject();
				return true;
			}
			LeadHelper.AddLoops(list_2, null, DrawObjects);
			return false;
		}
		return false;
	}

	private bool method_9(AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint_0, List<IDrawObject> list_0, NewLeadPointInput newLeadPointInput_0)
	{
		List<CloseShapeTool> list = method_5(DrawObjects);
		int num = 0;
		while (true)
		{
			if (num < list.Count)
			{
				CloseShapeTool closeShapeTool = list[num];
				List<IDrawObject> list_1 = ShapeHelper.ConvertShapesToLinesAndCurves(closeShapeTool.CloseShapeParam.DrawingObjects, bool_0: true);
				list_1 = GetOrderedShapeForCommoncutCutting(list_1);
				closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(list_1, bool_0: true);
				NewLeadPointInput newLeadPointInput_1 = new NewLeadPointInput(closeShapeTool, newLeadPointInput_0.TargetCamShape, new List<CAMShapeTool>(), newLeadPointInput_0.Validity, newLeadPointInput_0.WarnIntersectionAction, newLeadPointInput_0.Configuration);
				if (!(LeadPointFactory.smethod_24(newLeadPointInput_1, closeShapeTool) is AutoOrderedCommonCutLeadPoint item))
				{
					break;
				}
				autoOrderedCommonCutCloseShapeLeadPoint_0.AutoOrderedCommonCutLeadPoints.Add(item);
				num++;
				continue;
			}
			autoOrderedCommonCutCloseShapeLeadPoint_0.LeadInPoint = autoOrderedCommonCutCloseShapeLeadPoint_0.AutoOrderedCommonCutLeadPoints.First().LeadInPoint;
			autoOrderedCommonCutCloseShapeLeadPoint_0.LiPointOnShape = autoOrderedCommonCutCloseShapeLeadPoint_0.AutoOrderedCommonCutLeadPoints.First().LiPointOnShape;
			autoOrderedCommonCutCloseShapeLeadPoint_0.LeadOutPoint = autoOrderedCommonCutCloseShapeLeadPoint_0.AutoOrderedCommonCutLeadPoints.Last().LeadOutPoint;
			autoOrderedCommonCutCloseShapeLeadPoint_0.LoPointOnShape = autoOrderedCommonCutCloseShapeLeadPoint_0.AutoOrderedCommonCutLeadPoints.Last().LoPointOnShape;
			base.SetLeadObject();
			return true;
		}
		return false;
	}

	protected override LeadPoint CloneMember()
	{
		AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint_0 = new AutoOrderedCommonCutCloseShapeLeadPoint(this);
		autoOrderedCommonCutCloseShapeLeadPoint_0.IsSliceCut = IsSliceCut;
		AutoOrderedCommonCutLeadPoints.ForEach((AutoOrderedCommonCutLeadPoint autoOrderedCommonCutLeadPoint_0) =>
		{
			if (autoOrderedCommonCutLeadPoint_0 != null)
			{
				autoOrderedCommonCutCloseShapeLeadPoint_0.AutoOrderedCommonCutLeadPoints.Add(autoOrderedCommonCutLeadPoint_0.Clone() as AutoOrderedCommonCutLeadPoint);
			}
		});
		if (PartQtyDetails != null)
		{
			autoOrderedCommonCutCloseShapeLeadPoint_0.PartQtyDetails = PartQtyDetails.ToDictionary((KeyValuePair<string, int> keyValuePair_0) => keyValuePair_0.Key, (KeyValuePair<string, int> keyValuePair_0) => keyValuePair_0.Value);
		}
		if (ParticipatedCamShapesUniqueIds != null)
		{
			autoOrderedCommonCutCloseShapeLeadPoint_0.ParticipatedCamShapesUniqueIds = ParticipatedCamShapesUniqueIds.ToList();
		}
		return autoOrderedCommonCutCloseShapeLeadPoint_0;
	}

	public override void DrawLeadPoint(ICanvas canvas)
	{
		LeadPoint leadPoint = null;
		foreach (AutoOrderedCommonCutLeadPoint autoOrderedCommonCutLeadPoint in AutoOrderedCommonCutLeadPoints)
		{
			if (leadPoint != null)
			{
				Display.DrawLine(leadPoint.LeadOutPoint.DrawingPoint, autoOrderedCommonCutLeadPoint.LeadInPoint.DrawingPoint, CommonEnums.eDrawingColorType.ToolPathColor);
			}
			autoOrderedCommonCutLeadPoint.DrawLeadPoint(canvas);
			leadPoint = autoOrderedCommonCutLeadPoint;
		}
	}

	public override IEnumerable<Tuple<IDrawObject, CommonEnums.eDrawingColorType>> GetLeadPointIDrawObjs()
	{
		LeadPoint leadPoint = null;
		foreach (AutoOrderedCommonCutLeadPoint autoOrderedCommonCutLeadPoint in AutoOrderedCommonCutLeadPoints)
		{
			if (leadPoint != null)
			{
				LineTool line = LineTool.GetLine(new LineParameter(leadPoint.LeadOutPoint, autoOrderedCommonCutLeadPoint.LeadInPoint));
				yield return new Tuple<IDrawObject, CommonEnums.eDrawingColorType>(line, CommonEnums.eDrawingColorType.ToolPathColor);
			}
			foreach (Tuple<IDrawObject, CommonEnums.eDrawingColorType> leadPointIDrawObj in autoOrderedCommonCutLeadPoint.GetLeadPointIDrawObjs())
			{
				yield return leadPointIDrawObj;
			}
			leadPoint = autoOrderedCommonCutLeadPoint;
		}
	}

	public override void SetLeadObject()
	{
		base.SetLeadObject();
		foreach (AutoOrderedCommonCutLeadPoint autoOrderedCommonCutLeadPoint in AutoOrderedCommonCutLeadPoints)
		{
			autoOrderedCommonCutLeadPoint.SetLeadObject();
		}
	}

	public override bool Move(UnitPoint offset)
	{
		LiPointOnShape += offset;
		LoPointOnShape += offset;
		foreach (AutoOrderedCommonCutLeadPoint autoOrderedCommonCutLeadPoint in AutoOrderedCommonCutLeadPoints)
		{
			if (!autoOrderedCommonCutLeadPoint.Move(offset))
			{
				return false;
			}
		}
		return base.Move(offset);
	}

	public override bool Rotate(double degree, UnitPoint refPoint)
	{
		LiPointOnShape = PointHelper.GetRotatedPoint(LiPointOnShape, refPoint, degree);
		LoPointOnShape = PointHelper.GetRotatedPoint(LoPointOnShape, refPoint, degree);
		int num = 0;
		while (true)
		{
			if (num < AutoOrderedCommonCutLeadPoints.Count)
			{
				AutoOrderedCommonCutLeadPoint autoOrderedCommonCutLeadPoint = AutoOrderedCommonCutLeadPoints[num];
				if (autoOrderedCommonCutLeadPoint != null && !autoOrderedCommonCutLeadPoint.Rotate(degree, refPoint))
				{
					break;
				}
				num++;
				continue;
			}
			return base.Rotate(degree, refPoint);
		}
		return false;
	}

	public override bool Mirror(double axisForFlip, CommonEnums.eFlipType flipType)
	{
		LiPointOnShape = LeadPoint.GetMirroredPoint(LiPointOnShape, axisForFlip, flipType);
		LoPointOnShape = LeadPoint.GetMirroredPoint(LoPointOnShape, axisForFlip, flipType);
		UnitPoint liPointOnShape = LiPointOnShape;
		LiPointOnShape = LoPointOnShape;
		LoPointOnShape = liPointOnShape;
		foreach (AutoOrderedCommonCutLeadPoint autoOrderedCommonCutLeadPoint in AutoOrderedCommonCutLeadPoints)
		{
			if (!autoOrderedCommonCutLeadPoint.Mirror(axisForFlip, flipType))
			{
				return false;
			}
		}
		return base.Mirror(axisForFlip, flipType);
	}

	public static List<IDrawObject> GetOrderedShapeForCommoncutCutting(List<IDrawObject> list_0)
	{
		List<IDrawObject> list = list_0.Where((IDrawObject idrawObject_0) => idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.CommoncutIgnore).ToList();
		List<IDrawObject> list2 = list_0.ToList();
		for (int num = 0; num < list.Count; num++)
		{
			int num2 = list2.IndexOf(list[num]);
			List<IDrawObject> list3 = list2.Skip(num2 + 1).ToList();
			list3.AddRange(list2.Take(num2).ToList());
			list2 = list3;
		}
		return list2;
	}

	private static List<IDrawObject> smethod_24(List<CloseShapeTool> list_0)
	{
		if (list_0 != null && list_0.Count != 0)
		{
			List<IDrawObject> list = new List<IDrawObject>();
			for (int i = 0; i < list_0.Count; i++)
			{
				CloseShapeTool closeShapeTool = list_0[i];
				if (closeShapeTool != null)
				{
					list.AddRange(closeShapeTool.CloseShapeParam.DrawingObjects.Where((IDrawObject idrawObject_0) => idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.MicroJoint).ToList());
				}
			}
			return list;
		}
		return null;
	}

	internal static bool smethod_25(WPFCamCanvas wpfcamCanvas_0, AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint_0, NewLeadPointInput newLeadPointInput_0, List<CloseShapeTool> list_0, UnitPoint unitPoint_0)
	{
		List<CloseShapeTool> list = smethod_28(list_0);
		if (list != null && list.Count != 0)
		{
			List<IDrawObject> list_1 = smethod_24(list_0);
			CloseShapeTool closeShapeTool = list.Last();
			List<IDrawObject> list_2 = ShapeHelper.ConvertShapesToLinesAndCurves(closeShapeTool.CloseShapeParam.DrawingObjects, bool_0: true);
			ShapeHelper.ConnectShapes(ref list_2);
			CommonEnums.eArc3PDirection direction = ShapeHelper.GetDirection(list_2, new List<CommonEnums.eOperationMode> { CommonEnums.eOperationMode.Loop });
			if (direction == CommonEnums.eArc3PDirection.kCCW)
			{
				ShapeHelper.ReverseShapes(ref list_2);
			}
			autoOrderedCommonCutCloseShapeLeadPoint_0.IsSliceCut = true;
			autoOrderedCommonCutCloseShapeLeadPoint_0.DrawObjects.Clear();
			autoOrderedCommonCutCloseShapeLeadPoint_0.DrawObjects.AddRange(list_2);
			closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
			closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(list_2);
			list[list.Count - 1] = closeShapeTool;
			List<CloseShapeTool> list2 = new List<CloseShapeTool>();
			List<Tuple<CloseShapeTool, List<CloseShapeTool>>> list3 = new List<Tuple<CloseShapeTool, List<CloseShapeTool>>>();
			int num = 0;
			while (true)
			{
				if (num < list.Count)
				{
					CloseShapeTool closeShapeTool_0 = list[num];
					List<IDrawObject> list4 = ShapeHelper.ConvertShapesToLinesAndCurves(closeShapeTool_0.CloseShapeParam.DrawingObjects, bool_0: true);
					if (num == list.Count - 1)
					{
						if (!unitPoint_0.IsEmpty && wpfcamCanvas_0 != null)
						{
							IDrawObject drawObject = list4.FirstOrDefault((IDrawObject idrawObject_0) => idrawObject_0.PointInObject(wpfcamCanvas_0, unitPoint_0));
							if (drawObject == null)
							{
								break;
							}
							UnitPoint unitPoint_1 = unitPoint_0;
							switch (drawObject.ObjectType)
							{
							case CommonEnums.eShape.Curve:
							{
								CurveParameter curveParameter = drawObject.ShapeParam as CurveParameter;
								unitPoint_1 = CircleHelper.NearestPointOnCircle(curveParameter.CenterPoint, curveParameter.Radius, unitPoint_0, 0.0);
								break;
							}
							case CommonEnums.eShape.Line:
							{
								LineParameter lineParameter = drawObject.ShapeParam as LineParameter;
								UnitPoint unitPoint_2 = lineParameter.StartPoint;
								UnitPoint unitPoint_3 = lineParameter.EndPoint;
								unitPoint_1 = LineHelper.NearestPointOnLineShortExtended(ref unitPoint_2, ref unitPoint_3, ref unitPoint_1, bool_0: false);
								break;
							}
							case CommonEnums.eShape.Circle:
							{
								CircleParameter circleParameter = drawObject.ShapeParam as CircleParameter;
								unitPoint_1 = CircleHelper.NearestPointOnCircle(circleParameter.CenterPoint, circleParameter.Radius, unitPoint_0, 0.0);
								break;
							}
							}
							List<IDrawObject> list5 = ShapeHelper.SplitObject(unitPoint_1, drawObject);
							int count = list4.IndexOf(drawObject);
							IEnumerable<IDrawObject> collection = list4.Take(count);
							List<IDrawObject> list6 = list4.Skip(count).ToList();
							list6.AddRange(collection);
							list6.RemoveAt(0);
							list6.Insert(0, list5.Last());
							list5.RemoveAt(list5.Count - 1);
							if (list5.Count > 0)
							{
								list6.AddRange(list5);
							}
							list4.Clear();
							list4.AddRange(list6);
						}
						else
						{
							List<IDrawObject> rightBottomObjects = CuttingOrderHelper.GetRightBottomObjects(closeShapeTool_0, list4);
							rightBottomObjects = (from idrawObject_0 in rightBottomObjects
								orderby ShapeHelper.GetStartPoint(idrawObject_0).XWhole descending, ShapeHelper.GetStartPoint(idrawObject_0).YWhole
								select idrawObject_0).ToList();
							if (rightBottomObjects != null && rightBottomObjects.Count > 0)
							{
								int num2 = list4.IndexOf(rightBottomObjects[0]);
								if (num2 > -1)
								{
									List<IDrawObject> list7 = list4.Skip(num2).ToList();
									List<IDrawObject> collection2 = list4.Take(num2).ToList();
									list4 = list7;
									list4.AddRange(collection2);
								}
							}
						}
					}
					List<List<IDrawObject>> list8 = MicroJointHelper.smethod_13(list4);
					List<CloseShapeTool> list9 = new List<CloseShapeTool>();
					for (int num3 = 0; num3 < list8.Count; num3++)
					{
						CloseShapeTool closeShapeTool2 = CloseShapeTool.CreateCloseShapeFromShapes(list8[num3].Cast<IDrawObject>().ToList(), bool_0: true);
						if (closeShapeTool2 != null)
						{
							closeShapeTool2.IsOuterShape = closeShapeTool_0.IsOuterShape;
						}
						list9.Add(closeShapeTool2);
						list2.Add(closeShapeTool2);
					}
					if (!list3.Exists((Tuple<CloseShapeTool, List<CloseShapeTool>> tuple_0) => tuple_0.Item1 == closeShapeTool_0))
					{
						list3.Add(Tuple.Create(closeShapeTool_0, list9));
					}
					num++;
					continue;
				}
				list = list2;
				List<CloseShapeTool> list10 = new List<CloseShapeTool>();
				for (int num4 = 0; num4 < list.Count; num4++)
				{
					CloseShapeTool closeShapeTool3 = list[num4];
					if (closeShapeTool3 != null && !closeShapeTool3.IsOuterShape)
					{
						list10.Add(closeShapeTool3);
						list.RemoveAt(num4);
						num4--;
					}
				}
				if (list10 != null && list10.Count > 0)
				{
					list.InsertRange(0, list10);
				}
				for (int num5 = 0; num5 < list.Count; num5++)
				{
					CloseShapeTool closeShapeTool_1 = list[num5];
					NewLeadPointInput newLeadPointInput = new NewLeadPointInput(closeShapeTool_1, newLeadPointInput_0.TargetCamShape, newLeadPointInput_0.NestedShapes, newLeadPointInput_0.Validity, newLeadPointInput_0.WarnIntersectionAction, newLeadPointInput_0.Configuration);
					if (closeShapeTool_1.IsOuterShape)
					{
						newLeadPointInput.OriginalSideCloseShape = closeShapeTool;
					}
					else if (list3 != null)
					{
						Tuple<CloseShapeTool, List<CloseShapeTool>> tuple = list3.FirstOrDefault((Tuple<CloseShapeTool, List<CloseShapeTool>> tuple_0) => tuple_0.Item2.FirstOrDefault((CloseShapeTool closeShapeTool4) => closeShapeTool4 == closeShapeTool_1) != null);
						if (tuple != null)
						{
							newLeadPointInput.OriginalSideCloseShape = tuple.Item1;
						}
					}
					if (LeadPointFactory.smethod_20(autoOrderedCommonCutCloseShapeLeadPoint_0.IsSliceCut, newLeadPointInput, autoOrderedCommonCutCloseShapeLeadPoint_0, closeShapeTool_1, list_1) is AutoOrderedCommonCutLeadPoint item)
					{
						autoOrderedCommonCutCloseShapeLeadPoint_0.AutoOrderedCommonCutLeadPoints.Add(item);
					}
				}
				if (autoOrderedCommonCutCloseShapeLeadPoint_0.AutoOrderedCommonCutLeadPoints != null && autoOrderedCommonCutCloseShapeLeadPoint_0.AutoOrderedCommonCutLeadPoints.Count != 0)
				{
					autoOrderedCommonCutCloseShapeLeadPoint_0.DrawObjects.Clear();
					autoOrderedCommonCutCloseShapeLeadPoint_0.DrawObjects.AddRange(closeShapeTool.CloseShapeParam.DrawingObjects);
					autoOrderedCommonCutCloseShapeLeadPoint_0.LeadInPoint = autoOrderedCommonCutCloseShapeLeadPoint_0.AutoOrderedCommonCutLeadPoints.First().LeadInPoint;
					autoOrderedCommonCutCloseShapeLeadPoint_0.LiPointOnShape = autoOrderedCommonCutCloseShapeLeadPoint_0.AutoOrderedCommonCutLeadPoints.First().LiPointOnShape;
					autoOrderedCommonCutCloseShapeLeadPoint_0.LeadOutPoint = autoOrderedCommonCutCloseShapeLeadPoint_0.AutoOrderedCommonCutLeadPoints.Last().LeadOutPoint;
					autoOrderedCommonCutCloseShapeLeadPoint_0.LoPointOnShape = autoOrderedCommonCutCloseShapeLeadPoint_0.AutoOrderedCommonCutLeadPoints.Last().LoPointOnShape;
					autoOrderedCommonCutCloseShapeLeadPoint_0.SetLeadObject();
					return true;
				}
				return false;
			}
			autoOrderedCommonCutCloseShapeLeadPoint_0 = null;
			return false;
		}
		return false;
	}

	internal static bool smethod_26(WPFCamCanvas wpfcamCanvas_0, AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint_0, NewLeadPointInput newLeadPointInput_0, List<CloseShapeTool> list_0, UnitPoint unitPoint_0)
	{
		List<CloseShapeTool> list = smethod_28(list_0);
		if (list != null && list.Count != 0)
		{
			CloseShapeTool closeShapeTool = list.Last();
			List<IDrawObject> list_1 = ShapeHelper.ConvertShapesToLinesAndCurves(closeShapeTool.CloseShapeParam.DrawingObjects, bool_0: true);
			ShapeHelper.ConnectShapes(ref list_1);
			CommonEnums.eArc3PDirection direction = ShapeHelper.GetDirection(list_1, new List<CommonEnums.eOperationMode> { CommonEnums.eOperationMode.Loop });
			if (direction == CommonEnums.eArc3PDirection.kCCW)
			{
				ShapeHelper.ReverseShapes(ref list_1);
			}
			autoOrderedCommonCutCloseShapeLeadPoint_0.DrawObjects.Clear();
			autoOrderedCommonCutCloseShapeLeadPoint_0.DrawObjects.AddRange(list_1);
			closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
			closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(list_1);
			list[list.Count - 1] = closeShapeTool;
			int num = 0;
			while (true)
			{
				if (num < list.Count)
				{
					CloseShapeTool closeShapeTool2 = list[num];
					List<IDrawObject> list2 = ShapeHelper.ConvertShapesToLinesAndCurves(closeShapeTool2.CloseShapeParam.DrawingObjects, bool_0: true);
					if (num == list.Count - 1)
					{
						if (!unitPoint_0.IsEmpty && wpfcamCanvas_0 != null)
						{
							IDrawObject drawObject = list2.FirstOrDefault((IDrawObject idrawObject_0) => idrawObject_0.PointInObject(wpfcamCanvas_0, unitPoint_0));
							if (drawObject == null)
							{
								autoOrderedCommonCutCloseShapeLeadPoint_0 = null;
								return false;
							}
							UnitPoint unitPoint_1 = unitPoint_0;
							switch (drawObject.ObjectType)
							{
							case CommonEnums.eShape.Curve:
							{
								CurveParameter curveParameter = drawObject.ShapeParam as CurveParameter;
								unitPoint_1 = CircleHelper.NearestPointOnCircle(curveParameter.CenterPoint, curveParameter.Radius, unitPoint_0, 0.0);
								break;
							}
							case CommonEnums.eShape.Line:
							{
								LineParameter lineParameter = drawObject.ShapeParam as LineParameter;
								UnitPoint unitPoint_2 = lineParameter.StartPoint;
								UnitPoint unitPoint_3 = lineParameter.EndPoint;
								unitPoint_1 = LineHelper.NearestPointOnLineShortExtended(ref unitPoint_2, ref unitPoint_3, ref unitPoint_1, bool_0: false);
								break;
							}
							case CommonEnums.eShape.Circle:
							{
								CircleParameter circleParameter = drawObject.ShapeParam as CircleParameter;
								unitPoint_1 = CircleHelper.NearestPointOnCircle(circleParameter.CenterPoint, circleParameter.Radius, unitPoint_0, 0.0);
								break;
							}
							}
							List<IDrawObject> list3 = ShapeHelper.SplitObject(unitPoint_1, drawObject);
							int count = list2.IndexOf(drawObject);
							IEnumerable<IDrawObject> collection = list2.Take(count);
							List<IDrawObject> list4 = list2.Skip(count).ToList();
							list4.AddRange(collection);
							list4.RemoveAt(0);
							list4.Insert(0, list3.Last());
							list3.RemoveAt(list3.Count - 1);
							if (list3.Count > 0)
							{
								list4.AddRange(list3);
							}
							list2.Clear();
							list2.AddRange(list4);
						}
						else
						{
							List<IDrawObject> rightBottomObjects = CuttingOrderHelper.GetRightBottomObjects(closeShapeTool2, list2);
							rightBottomObjects = (from idrawObject_0 in rightBottomObjects
								orderby ShapeHelper.GetStartPoint(idrawObject_0).XWhole descending, ShapeHelper.GetStartPoint(idrawObject_0).YWhole
								select idrawObject_0).ToList();
							if (rightBottomObjects != null && rightBottomObjects.Count > 0)
							{
								int num2 = list2.IndexOf(rightBottomObjects[0]);
								if (num2 > -1)
								{
									List<IDrawObject> list5 = list2.Skip(num2).ToList();
									List<IDrawObject> collection2 = list2.Take(num2).ToList();
									list2 = list5;
									list2.AddRange(collection2);
								}
							}
						}
					}
					closeShapeTool2 = CloseShapeTool.CreateCloseShapeFromShapes(list2, bool_0: true);
					NewLeadPointInput newLeadPointInput_1 = new NewLeadPointInput(closeShapeTool2, newLeadPointInput_0.TargetCamShape, new List<CAMShapeTool>(), newLeadPointInput_0.Validity, newLeadPointInput_0.WarnIntersectionAction, newLeadPointInput_0.Configuration);
					if (!(LeadPointFactory.smethod_20(bool_0: true, newLeadPointInput_1, autoOrderedCommonCutCloseShapeLeadPoint_0, closeShapeTool2) is AutoOrderedCommonCutLeadPoint item))
					{
						break;
					}
					autoOrderedCommonCutCloseShapeLeadPoint_0.AutoOrderedCommonCutLeadPoints.Add(item);
					num++;
					continue;
				}
				autoOrderedCommonCutCloseShapeLeadPoint_0.DrawObjects.Clear();
				autoOrderedCommonCutCloseShapeLeadPoint_0.DrawObjects.AddRange(closeShapeTool.CloseShapeParam.DrawingObjects);
				autoOrderedCommonCutCloseShapeLeadPoint_0.LeadInPoint = autoOrderedCommonCutCloseShapeLeadPoint_0.AutoOrderedCommonCutLeadPoints.First().LeadInPoint;
				autoOrderedCommonCutCloseShapeLeadPoint_0.LiPointOnShape = autoOrderedCommonCutCloseShapeLeadPoint_0.AutoOrderedCommonCutLeadPoints.First().LiPointOnShape;
				autoOrderedCommonCutCloseShapeLeadPoint_0.LeadOutPoint = autoOrderedCommonCutCloseShapeLeadPoint_0.AutoOrderedCommonCutLeadPoints.Last().LeadOutPoint;
				autoOrderedCommonCutCloseShapeLeadPoint_0.LoPointOnShape = autoOrderedCommonCutCloseShapeLeadPoint_0.AutoOrderedCommonCutLeadPoints.Last().LoPointOnShape;
				autoOrderedCommonCutCloseShapeLeadPoint_0.IsSliceCut = true;
				autoOrderedCommonCutCloseShapeLeadPoint_0.SetLeadObject();
				return true;
			}
			return false;
		}
		return false;
	}

	public static List<CloseShapeTool> TestSlictingCut(WPFCommonCanvas wpfcommonCanvas_0)
	{
		List<CAMShapeTool> list = wpfcommonCanvas_0.DataModel.DrawingObjects.Cast<CAMShapeTool>().ToList();
		new CommonCutBySelectionCommand().PrepeareShapeForToolPathGeneration(list);
		List<CloseShapeTool> list_ = list.Select((CAMShapeTool camshapeTool_0) => camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer).ToList();
		return smethod_28(list_);
	}

	private static List<CloseShapeTool> smethod_27(List<CloseShapeTool> list_0)
	{
		if (list_0.Count == 0)
		{
			return list_0;
		}
		CloseShapeTool closeShapeTool = list_0[0];
		List<CloseShapeTool> list = new List<CloseShapeTool>();
		list.Add(closeShapeTool);
		list_0.RemoveAt(0);
		UnitPoint unitPoint_0 = ShapeHelper.GetEndPoint(closeShapeTool.CloseShapeParam.DrawingObjects.Last());
		while (list_0.Count > 0)
		{
			IEnumerable<double> source = list_0.Select((CloseShapeTool closeShapeTool_0) => PointHelper.Distance(ShapeHelper.GetStartPoint(closeShapeTool_0.CloseShapeParam.DrawingObjects.First()), unitPoint_0));
			IEnumerable<double> source2 = list_0.Select((CloseShapeTool closeShapeTool_0) => PointHelper.Distance(ShapeHelper.GetEndPoint(closeShapeTool_0.CloseShapeParam.DrawingObjects.Last()), unitPoint_0));
			int num = source.ToList().IndexOf(source.Min());
			int num2 = source2.ToList().IndexOf(source2.Min());
			CloseShapeTool closeShapeTool2 = list_0[num];
			int index = num;
			if (source2.ElementAt(num2) < source.ElementAt(num))
			{
				closeShapeTool2 = list_0[num2];
				List<IDrawObject> list_1 = closeShapeTool2.CloseShapeParam.DrawingObjects;
				ShapeHelper.ReverseShapes(ref list_1);
				index = num2;
			}
			list.Add(closeShapeTool2);
			list_0.RemoveAt(index);
			unitPoint_0 = ShapeHelper.GetEndPoint(closeShapeTool2.CloseShapeParam.DrawingObjects.Last());
		}
		return list;
	}

	private static List<CloseShapeTool> smethod_28(List<CloseShapeTool> list_0)
	{
		List<IDrawObject> list_1 = new List<IDrawObject>();
		list_0.ForEach((CloseShapeTool closeShapeTool_0) =>
		{
			list_1.AddRange(closeShapeTool_0.CloseShapeParam.DrawingObjects.CloneWithSameId());
		});
		List<LineTool> source = list_1.Where((IDrawObject idrawObject_0) => idrawObject_0.ObjectType == CommonEnums.eShape.Line).Cast<LineTool>().ToList();
		List<LineTool> list_2 = source.Where((LineTool lineTool_0) => lineTool_0.OperationMode.Mode == CommonEnums.eOperationMode.CommonCutConsider).ToList();
		List<LineTool> list = source.Where((LineTool lineTool_0) => lineTool_0.OperationMode.Mode == CommonEnums.eOperationMode.CommoncutIgnore).ToList();
		smethod_32(list_2, list);
		IEnumerable<LineTool> source2 = list_1.Where((IDrawObject idrawObject_0) => idrawObject_0.ObjectType == CommonEnums.eShape.Line && idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.MicroJoint).Cast<LineTool>();
		List<LineTool> source3 = source2.Where((LineTool lineTool_0) => smethod_29(lineTool_0, CommonEnums.eOperationMode.CommonCutConsider)).ToList();
		List<LineTool> list2 = source2.Where((LineTool lineTool_0) => smethod_29(lineTool_0, CommonEnums.eOperationMode.CommoncutIgnore)).ToList();
		List<LineTool> list_3 = source3.ToList();
		smethod_33(list_3, list2);
		list_3.ForEach((LineTool lineTool_0) =>
		{
			lineTool_0.OperationMode.Mode = CommonEnums.eOperationMode.CommoncutIgnore;
		});
		list2.AddRange(list);
		smethod_31(list_3, list2, CommonEnums.eOperationMode.MicroJoint);
		List<LineTool> list3 = list_3.Where((LineTool lineTool_0) => lineTool_0.OperationMode.Mode != CommonEnums.eOperationMode.MicroJoint).ToList();
		list3.ForEach((LineTool lineTool_0) =>
		{
			list_3.Remove(lineTool_0);
		});
		List<LineTool> collection = list_1.Where((IDrawObject idrawObject_0) => idrawObject_0 is LineTool && idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.MicroJoint).Cast<LineTool>().ToList();
		List<LineTool> list4 = list.ToList();
		list4.AddRange(collection);
		list_1.RemoveAll((IDrawObject idrawObject_0) => idrawObject_0.ObjectType == CommonEnums.eShape.Line && (idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.CommonCutConsider || smethod_29(idrawObject_0, CommonEnums.eOperationMode.CommonCutConsider) || idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.CommoncutIgnore || smethod_29(idrawObject_0, CommonEnums.eOperationMode.CommoncutIgnore)));
		smethod_31(list_2, list4);
		List<LineTool> list5 = list_2.Where((LineTool lineTool_0) => lineTool_0.OperationMode.Mode == CommonEnums.eOperationMode.Cutting).ToList();
		list5.ForEach((LineTool lineTool_0) =>
		{
			list_2.Remove(lineTool_0);
		});
		list_1.AddRange(list5);
		list_1.AddRange(list_3);
		foreach (IDrawObject item in list_1)
		{
			if (item.OperationMode.Mode == CommonEnums.eOperationMode.CommonCutConsider || item.OperationMode.Mode == CommonEnums.eOperationMode.CommoncutIgnore)
			{
				item.OperationMode.Mode = CommonEnums.eOperationMode.Cutting;
			}
		}
		CAMShapeTool cAMShapeTool = CAMShapeTool.CreateCAMShape(list_1);
		if (cAMShapeTool != null && cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer != null)
		{
			CloseShapeTool closedShapeOuterLayer = cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer;
			List<CloseShapeTool> closedShapeInnerObjects = cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects;
			for (int num = 0; num < closedShapeInnerObjects.Count; num++)
			{
				CloseShapeTool closeShapeTool = closedShapeInnerObjects[num];
				closeShapeTool.IsOuterShape = false;
				if (ShapeHelper.GetDirection(closeShapeTool.CloseShapeParam.DrawingObjects) == CommonEnums.eArc3PDirection.kCW)
				{
					closeShapeTool.CloseShapeParam.DrawingObjects = ShapeHelper.ArrangeShapesInContinuousOrder(closeShapeTool.CloseShapeParam.DrawingObjects, CommonEnums.eArc3PDirection.kCCW, bool_0: true);
				}
			}
			List<CloseShapeTool> list_4 = new List<CloseShapeTool>();
			List<List<LineTool>> list6 = smethod_36(list_2);
			list6.ForEach((List<LineTool> source4) =>
			{
				list_4.Add(CloseShapeTool.CreateCloseShapeFromShapes(source4.Cast<IDrawObject>().ToList(), bool_0: true));
			});
			list_4 = smethod_27(list_4);
			smethod_30(closedShapeOuterLayer);
			list_4.AddRange(closedShapeInnerObjects);
			list_4.Add(closedShapeOuterLayer);
			return list_4;
		}
		return null;
	}

	private static bool smethod_29(IDrawObject idrawObject_0, CommonEnums.eOperationMode eOperationMode_0)
	{
		if (idrawObject_0.OperationMode.PreviousMode == eOperationMode_0)
		{
			return idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.MicroJoint;
		}
		return false;
	}

	private static void smethod_30(CloseShapeTool closeShapeTool_0)
	{
		if (closeShapeTool_0 == null || !LoopHelper.HasLoops(closeShapeTool_0))
		{
			return;
		}
		List<IDrawObject> list = ShapeHelper.ArrangeShapesInContinuousOrder(closeShapeTool_0.CloseShapeParam.DrawingObjects, CommonEnums.eArc3PDirection.kCW, bool_0: true);
		if (list == null)
		{
			return;
		}
		closeShapeTool_0.CloseShapeParam.DrawingObjects.Clear();
		closeShapeTool_0.CloseShapeParam.DrawingObjects.AddRange(list);
		List<List<IDrawObject>> loops = LoopHelper.GetLoops(closeShapeTool_0);
		if (loops == null || loops.Count == 0)
		{
			return;
		}
		foreach (List<IDrawObject> item in loops)
		{
			if (item.Count < 3)
			{
				continue;
			}
			LoopSetting loopSetting = LoopHelper.GetLoopSetting(item);
			if (loopSetting == null)
			{
				continue;
			}
			UnitPoint connectionPoint = LoopHelper.GetConnectionPoint(item);
			if (connectionPoint == UnitPoint.Empty)
			{
				continue;
			}
			IDrawObject drawObject = ShapeHelper.smethod_64(item.First(), list, bool_0: false);
			if (drawObject == null)
			{
				continue;
			}
			IDrawObject drawObject2 = ShapeHelper.smethod_65(item.Last(), list, bool_0: false);
			if (drawObject2 == null || !LoopHelper.DeleteLoopsManually(BevelCuttingType.Side, closeShapeTool_0, item))
			{
				continue;
			}
			list = closeShapeTool_0.CloseShapeParam.DrawingObjects;
			IDrawObject drawObject3 = ShapeHelper.smethod_65(drawObject, list, bool_0: false);
			if (drawObject3 != null)
			{
				int num = -1;
				num = ((drawObject2 != drawObject3) ? list.IndexOf(drawObject3) : list.IndexOf(drawObject));
				if (num != -1)
				{
					LoopHelper.CreateLoopsManually(BevelCuttingType.Side, closeShapeTool_0, loopSetting, num, null);
				}
			}
		}
		ShapeHelper.ConvertCurveToArc(closeShapeTool_0.CloseShapeParam.DrawingObjects, bool_0: true);
	}

	private static void smethod_31(List<LineTool> list_0, List<LineTool> list_1, CommonEnums.eOperationMode eOperationMode_0 = CommonEnums.eOperationMode.Cutting)
	{
		for (int i = 0; i < list_0.Count; i++)
		{
			LineTool lineTool_0 = list_0[i];
			if (!list_1.Any((LineTool lineTool) => LineHelper.IsLinesOverlapping(lineTool_0.LineParam, lineTool.LineParam) != CommonEnums.LineOverLapType.NoOverlap))
			{
				lineTool_0.OperationMode.Mode = eOperationMode_0;
			}
		}
	}

	private static void smethod_32(List<LineTool> list_0, List<LineTool> list_1)
	{
		for (int i = 0; i < list_0.Count; i++)
		{
			LineTool lineTool_0 = list_0[i];
			List<LineTool> list = list_1.Where((LineTool lineTool3) => LineHelper.IsLinesOverlapping(lineTool_0.LineParam, lineTool3.LineParam) != CommonEnums.LineOverLapType.NoOverlap).ToList();
			for (int num = 0; num < list.Count; num++)
			{
				LineTool lineTool = list[num];
				CommonEnums.LineOverLapType lineOverLapType = LineHelper.IsLinesOverlapping(lineTool_0.LineParam, lineTool.LineParam);
				if (lineOverLapType == CommonEnums.LineOverLapType.NoOverlap || lineOverLapType == CommonEnums.LineOverLapType.FullOverlap || lineOverLapType == CommonEnums.LineOverLapType.Line1FullyInsideLine2)
				{
					continue;
				}
				List<UnitPoint> list2 = new List<UnitPoint>();
				if (lineOverLapType == CommonEnums.LineOverLapType.Line2FullyInsideLine1)
				{
					list2.Add(lineTool_0.LineParam.StartPoint);
					if (lineTool_0.LineParam.Angle.Round() == lineTool.LineParam.Angle.Round())
					{
						list2.Add(lineTool.LineParam.StartPoint);
						list2.Add(lineTool.LineParam.EndPoint);
					}
					else
					{
						list2.Add(lineTool.LineParam.EndPoint);
						list2.Add(lineTool.LineParam.StartPoint);
					}
					list2.Add(lineTool_0.LineParam.EndPoint);
				}
				else
				{
					list2.Add(lineTool_0.LineParam.StartPoint);
					if (lineTool_0.LineParam.Angle.Round() == lineTool.LineParam.Angle.Round())
					{
						double double_ = LineHelper.LineAngle(lineTool_0.LineParam.StartPoint, lineTool.LineParam.StartPoint);
						if (double_.Round() == lineTool_0.LineParam.Angle.Round())
						{
							list2.Add(lineTool.LineParam.StartPoint);
						}
						else
						{
							list2.Add(lineTool.LineParam.EndPoint);
						}
					}
					else
					{
						double double_2 = LineHelper.LineAngle(lineTool_0.LineParam.StartPoint, lineTool.LineParam.EndPoint);
						if (double_2.Round() == lineTool_0.LineParam.Angle.Round())
						{
							list2.Add(lineTool.LineParam.EndPoint);
						}
						else
						{
							list2.Add(lineTool.LineParam.StartPoint);
						}
					}
					list2.Add(lineTool_0.LineParam.EndPoint);
				}
				List<LineTool> list3 = new List<LineTool>();
				int num2;
				for (num2 = 0; num2 < list2.Count - 1; num2++)
				{
					int num3 = num2 + 1;
					for (int num4 = num3; num4 < list2.Count; num4++)
					{
						num3 = num4;
						LineTool lineTool2 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(list2[num2], list2[num4])) as LineTool;
						if (lineTool2.LineParam.Length != 0.0)
						{
							lineTool2.OperationMode.Mode = CommonEnums.eOperationMode.CommonCutConsider;
							list3.Add(lineTool2);
							break;
						}
					}
					num2 = num3 - 1;
				}
				list_0.RemoveAt(i);
				if (list_0.Count == i)
				{
					list_0.AddRange(list3);
				}
				else
				{
					list_0.InsertRange(i, list3);
				}
				i--;
				break;
			}
		}
	}

	private static void smethod_33(List<LineTool> list_0, List<LineTool> list_1)
	{
		for (int i = 0; i < list_0.Count; i++)
		{
			LineTool lineTool_0 = list_0[i];
			List<LineTool> list = list_1.Where((LineTool lineTool3) => LineHelper.IsLinesOverlapping(lineTool_0.LineParam, lineTool3.LineParam) != CommonEnums.LineOverLapType.NoOverlap).ToList();
			for (int num = 0; num < list.Count; num++)
			{
				LineTool lineTool = list[num];
				CommonEnums.LineOverLapType lineOverLapType = LineHelper.IsLinesOverlapping(lineTool_0.LineParam, lineTool.LineParam);
				if (lineOverLapType == CommonEnums.LineOverLapType.NoOverlap || lineOverLapType == CommonEnums.LineOverLapType.FullOverlap || lineOverLapType == CommonEnums.LineOverLapType.Line1FullyInsideLine2)
				{
					continue;
				}
				List<UnitPoint> list2 = new List<UnitPoint>();
				if (lineOverLapType == CommonEnums.LineOverLapType.Line2FullyInsideLine1)
				{
					list2.Add(lineTool_0.LineParam.StartPoint);
					if (lineTool_0.LineParam.Angle.Round() == lineTool.LineParam.Angle.Round())
					{
						list2.Add(lineTool.LineParam.StartPoint);
						list2.Add(lineTool.LineParam.EndPoint);
					}
					else
					{
						list2.Add(lineTool.LineParam.EndPoint);
						list2.Add(lineTool.LineParam.StartPoint);
					}
					list2.Add(lineTool_0.LineParam.EndPoint);
				}
				else
				{
					list2.Add(lineTool_0.LineParam.StartPoint);
					if (smethod_34(lineTool_0.LineParam.Angle, lineTool.LineParam.Angle))
					{
						double double_ = LineHelper.LineAngle(lineTool_0.LineParam.StartPoint, lineTool.LineParam.StartPoint);
						if (smethod_34(double_, lineTool_0.LineParam.Angle))
						{
							list2.Add(lineTool.LineParam.StartPoint);
						}
						else
						{
							list2.Add(lineTool.LineParam.EndPoint);
						}
					}
					else
					{
						double double_2 = LineHelper.LineAngle(lineTool_0.LineParam.StartPoint, lineTool.LineParam.EndPoint);
						if (smethod_34(double_2, lineTool_0.LineParam.Angle))
						{
							list2.Add(lineTool.LineParam.EndPoint);
						}
						else
						{
							list2.Add(lineTool.LineParam.StartPoint);
						}
					}
					list2.Add(lineTool_0.LineParam.EndPoint);
				}
				List<LineTool> list3 = new List<LineTool>();
				int num2;
				for (num2 = 0; num2 < list2.Count - 1; num2++)
				{
					int num3 = num2 + 1;
					for (int num4 = num3; num4 < list2.Count; num4++)
					{
						num3 = num4;
						LineTool lineTool2 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(list2[num2], list2[num4])) as LineTool;
						if (lineTool2.LineParam.Length != 0.0)
						{
							lineTool2.OperationMode.Mode = CommonEnums.eOperationMode.CommonCutConsider;
							list3.Add(lineTool2);
							break;
						}
					}
					num2 = num3 - 1;
				}
				list_0.RemoveAt(i);
				if (list_0.Count == i)
				{
					list_0.AddRange(list3);
				}
				else
				{
					list_0.InsertRange(i, list3);
				}
				i--;
				break;
			}
		}
	}

	private static bool smethod_34(double double_0, double double_1)
	{
		return double_0.Round() % 360.0 == double_1.Round() % 360.0;
	}

	private static List<List<LineTool>> smethod_35(List<LineTool> list_0)
	{
		List<List<LineTool>> list = new List<List<LineTool>>();
		int num;
		for (num = 0; num < list_0.Count; num++)
		{
			LineTool lineTool_0 = list_0[num];
			List<UnitPoint> list2 = new List<UnitPoint>();
			list2.Add(lineTool_0.LineParam.StartPoint);
			list2.Add(lineTool_0.LineParam.EndPoint);
			List<LineTool> list3 = new List<LineTool>();
			list3.Add(lineTool_0);
			List<LineTool> list4 = (from lineTool5 in list_0.Skip(1)
				where smethod_37(lineTool5.LineParam.Angle, lineTool_0.LineParam.Angle)
				select lineTool5).ToList();
			UnitPoint unitPoint = lineTool_0.LineParam.EndPoint;
			for (int num2 = 0; num2 < list4.Count; num2++)
			{
				LineTool lineTool = list4[num2];
				if (unitPoint.IsEqual(lineTool.LineParam.StartPoint))
				{
					unitPoint = lineTool.LineParam.EndPoint;
					list2.Add(lineTool.LineParam.EndPoint);
					list3.Add(lineTool);
					list4.RemoveAt(num2);
					num2 = -1;
				}
				else if (unitPoint.IsEqual(lineTool.LineParam.EndPoint))
				{
					unitPoint = lineTool.LineParam.StartPoint;
					list2.Add(lineTool.LineParam.StartPoint);
					list3.Add(lineTool);
					list4.RemoveAt(num2);
					num2 = -1;
				}
			}
			UnitPoint unitPoint2 = lineTool_0.LineParam.StartPoint;
			for (int num3 = 0; num3 < list4.Count; num3++)
			{
				LineTool lineTool2 = list4[num3];
				if (unitPoint2.IsEqual(lineTool2.LineParam.StartPoint))
				{
					unitPoint2 = lineTool2.LineParam.EndPoint;
					list3.Insert(0, lineTool2);
					list2.Insert(0, lineTool2.LineParam.EndPoint);
					list4.RemoveAt(num3);
					num3 = -1;
				}
				else if (unitPoint2.IsEqual(lineTool2.LineParam.EndPoint))
				{
					unitPoint2 = lineTool2.LineParam.StartPoint;
					list3.Insert(0, lineTool2);
					list2.Insert(0, lineTool2.LineParam.StartPoint);
					list4.RemoveAt(num3);
					num3 = -1;
				}
			}
			List<LineTool> list5 = list3.Select((LineTool lineTool5) => lineTool5.Clone() as LineTool).ToList();
			LineTool lineTool3 = list5.First();
			List<LineTool> list6 = new List<LineTool>();
			list6.Add(lineTool3);
			List<LineTool> list7 = list6;
			list5.RemoveAt(0);
			for (int num4 = 0; num4 < list5.Count; num4++)
			{
				LineTool lineTool4 = list5[num4];
				if (lineTool3.LineParam.StartPoint.IsConnected(lineTool4.LineParam.EndPoint) || lineTool3.LineParam.StartPoint.IsConnected(lineTool4.LineParam.StartPoint))
				{
					lineTool3.LineParam.ChangeParameterOrder();
				}
				if (lineTool3.LineParam.EndPoint.IsConnected(lineTool4.LineParam.EndPoint))
				{
					lineTool4.LineParam.ChangeParameterOrder();
				}
				if (lineTool3.LineParam.EndPoint.IsConnected(lineTool4.LineParam.StartPoint))
				{
					list7.Add(lineTool4);
					list5.RemoveAt(num4);
					lineTool3 = lineTool4;
					num4--;
				}
			}
			list.Add(list7);
			list3.ForEach((LineTool item2) =>
			{
				list_0.Remove(item2);
			});
			num--;
		}
		for (int num5 = 0; num5 < list.Count; num5++)
		{
			List<LineTool> list8 = list[num5];
			UnitPoint startPoint = list8.First().LineParam.StartPoint;
			UnitPoint endPoint = list8.Last().LineParam.EndPoint;
			for (int num6 = 0; num6 < list.Count; num6++)
			{
				if (num5 == num6)
				{
					continue;
				}
				List<LineTool> list9 = list[num6];
				UnitPoint startPoint2 = list9.First().LineParam.StartPoint;
				UnitPoint endPoint2 = list9.Last().LineParam.EndPoint;
				bool flag = false;
				if (endPoint.IsEqual(startPoint2))
				{
					list8.AddRange(list9);
					flag = true;
				}
				else if (startPoint.IsEqual(endPoint2))
				{
					list8.InsertRange(0, list9);
					flag = true;
				}
				else if (endPoint.IsEqual(endPoint2))
				{
					list9.ForEach((LineTool lineTool5) =>
					{
						lineTool5.LineParam.ChangeParameterOrder();
					});
					list9.Reverse();
					list8.AddRange(list9);
					flag = true;
				}
				else if (startPoint.IsEqual(startPoint2))
				{
					list9.ForEach((LineTool lineTool5) =>
					{
						lineTool5.LineParam.ChangeParameterOrder();
					});
					list9.Reverse();
					list8.InsertRange(0, list9);
					flag = true;
				}
				if (flag)
				{
					list.RemoveAt(num6);
					num6--;
					num5--;
					break;
				}
			}
		}
		List<List<LineTool>> list10 = new List<List<LineTool>>();
		list10.Add(list[0]);
		list.RemoveAt(0);
		for (int count = list.Count; count > 0; count = list.Count)
		{
			List<LineTool> source = list10.Last();
			UnitPoint unitPoint_0 = source.Last().LineParam.EndPoint;
			List<LineTool> list11 = list.OrderBy((List<LineTool> list14) => PointHelper.Distance(list14[0].LineParam.StartPoint, unitPoint_0)).First();
			List<LineTool> list12 = list.OrderBy((List<LineTool> source2) => PointHelper.Distance(source2.Last().LineParam.EndPoint, unitPoint_0)).Last();
			double num7 = PointHelper.Distance(list11.First().LineParam.StartPoint, unitPoint_0).RoundToThreePrecision();
			double num8 = PointHelper.Distance(list12.Last().LineParam.EndPoint, unitPoint_0).RoundToThreePrecision();
			if (num8 > num7)
			{
				List<LineTool> item = list11;
				list.Remove(item);
				list10.Add(item);
			}
			else
			{
				List<LineTool> list13 = list12;
				list.Remove(list13);
				list13.ForEach((LineTool lineTool5) =>
				{
					lineTool5.LineParam.ChangeParameterOrder();
				});
				list13.Reverse();
				list10.Add(list13);
			}
		}
		return list10;
	}

	private static List<List<LineTool>> smethod_36(List<LineTool> list_0)
	{
		List<List<LineTool>> list = new List<List<LineTool>>();
		int num;
		for (num = 0; num < list_0.Count; num++)
		{
			LineTool lineTool_0 = list_0[num];
			List<UnitPoint> list2 = new List<UnitPoint>();
			list2.Add(lineTool_0.LineParam.StartPoint);
			list2.Add(lineTool_0.LineParam.EndPoint);
			List<LineTool> list3 = new List<LineTool>();
			list3.Add(lineTool_0);
			List<LineTool> list4 = (from lineTool3 in list_0.Skip(1).ToList()
				where smethod_37(lineTool3.LineParam.Angle, lineTool_0.LineParam.Angle)
				select lineTool3).ToList();
			UnitPoint unitPoint = lineTool_0.LineParam.EndPoint;
			for (int num2 = 0; num2 < list4.Count; num2++)
			{
				LineTool lineTool = list4[num2];
				if (unitPoint.IsEqual(lineTool.LineParam.StartPoint))
				{
					unitPoint = lineTool.LineParam.EndPoint;
					list2.Add(lineTool.LineParam.EndPoint);
					list3.Add(lineTool);
					list4.RemoveAt(num2);
					num2 = -1;
				}
				else if (unitPoint.IsEqual(lineTool.LineParam.EndPoint))
				{
					unitPoint = lineTool.LineParam.StartPoint;
					list2.Add(lineTool.LineParam.StartPoint);
					list3.Add(lineTool);
					list4.RemoveAt(num2);
					num2 = -1;
				}
			}
			UnitPoint unitPoint2 = lineTool_0.LineParam.StartPoint;
			for (int num3 = 0; num3 < list4.Count; num3++)
			{
				LineTool lineTool2 = list4[num3];
				if (unitPoint2.IsEqual(lineTool2.LineParam.StartPoint))
				{
					unitPoint2 = lineTool2.LineParam.EndPoint;
					list3.Add(lineTool2);
					list2.Insert(0, lineTool2.LineParam.EndPoint);
					list4.RemoveAt(num3);
					num3 = -1;
				}
				else if (unitPoint2.IsEqual(lineTool2.LineParam.EndPoint))
				{
					unitPoint2 = lineTool2.LineParam.StartPoint;
					list3.Add(lineTool2);
					list2.Insert(0, lineTool2.LineParam.StartPoint);
					list4.RemoveAt(num3);
					num3 = -1;
				}
			}
			List<LineTool> list5 = PolyLineTool.GetLines(list2).Cast<LineTool>().ToList();
			list5.ForEach((LineTool lineTool3) =>
			{
				lineTool3.OperationMode.Mode = CommonEnums.eOperationMode.CommonCutConsider;
			});
			list.Add(list5);
			list3.ForEach((LineTool item2) =>
			{
				list_0.Remove(item2);
			});
			num--;
		}
		for (int num4 = 0; num4 < list.Count; num4++)
		{
			List<LineTool> list6 = list[num4];
			UnitPoint startPoint = list6.First().LineParam.StartPoint;
			UnitPoint endPoint = list6.Last().LineParam.EndPoint;
			for (int num5 = 0; num5 < list.Count; num5++)
			{
				if (num4 == num5)
				{
					continue;
				}
				List<LineTool> list7 = list[num5];
				UnitPoint startPoint2 = list7.First().LineParam.StartPoint;
				UnitPoint endPoint2 = list7.Last().LineParam.EndPoint;
				bool flag = false;
				if (endPoint.IsEqual(startPoint2))
				{
					list6.AddRange(list7);
					flag = true;
				}
				else if (startPoint.IsEqual(endPoint2))
				{
					list6.InsertRange(0, list7);
					flag = true;
				}
				else if (endPoint.IsEqual(endPoint2))
				{
					list7.ForEach((LineTool lineTool3) =>
					{
						lineTool3.LineParam.ChangeParameterOrder();
					});
					list7.Reverse();
					list6.AddRange(list7);
					flag = true;
				}
				else if (startPoint.IsEqual(startPoint2))
				{
					list7.ForEach((LineTool lineTool3) =>
					{
						lineTool3.LineParam.ChangeParameterOrder();
					});
					list7.Reverse();
					list6.InsertRange(0, list7);
					flag = true;
				}
				if (flag)
				{
					list.RemoveAt(num5);
					num5--;
					num4--;
					break;
				}
			}
		}
		List<List<LineTool>> list8 = new List<List<LineTool>>();
		list8.Add(list[0]);
		list.RemoveAt(0);
		for (int count = list.Count; count > 0; count = list.Count)
		{
			List<LineTool> source = list8.Last();
			UnitPoint unitPoint_0 = source.Last().LineParam.EndPoint;
			List<LineTool> list9 = list.OrderBy((List<LineTool> list12) => PointHelper.Distance(list12[0].LineParam.StartPoint, unitPoint_0)).First();
			List<LineTool> list10 = list.OrderBy((List<LineTool> source2) => PointHelper.Distance(source2.Last().LineParam.EndPoint, unitPoint_0)).Last();
			double num6 = PointHelper.Distance(list9.First().LineParam.StartPoint, unitPoint_0).RoundToThreePrecision();
			double num7 = PointHelper.Distance(list10.Last().LineParam.EndPoint, unitPoint_0).RoundToThreePrecision();
			if (num7 > num6)
			{
				List<LineTool> item = list9;
				list.Remove(item);
				list8.Add(item);
			}
			else
			{
				List<LineTool> list11 = list10;
				list.Remove(list11);
				list11.ForEach((LineTool lineTool3) =>
				{
					lineTool3.LineParam.ChangeParameterOrder();
				});
				list11.Reverse();
				list8.Add(list11);
			}
		}
		return list8;
	}

	private static bool smethod_37(double double_0, double double_1)
	{
		return smethod_38(double_0).Round() % 180.0 == smethod_38(double_1).Round() % 180.0;
	}

	private static double smethod_38(double double_0)
	{
		return (360.0 + double_0) % 360.0;
	}

	public void DeleteLeadOld(WPFCamCanvas wpfcamCanvas_0, bool bool_0, int int_0)
	{
		int int_1 = CamShape.CommoncutGroupId;
		List<LeadPoint> list = wpfcamCanvas_0.ToolPath.Where((LeadPoint leadPoint_0) => leadPoint_0.CamShape != null && leadPoint_0.CamShape.CommoncutGroupId == int_1).ToList();
		wpfcamCanvas_0.ToolPath.Remove(this);
		list.ForEach((LeadPoint leadPoint_0) =>
		{
			wpfcamCanvas_0.ToolPath.Remove(leadPoint_0);
		});
	}

	public override void DeleteLead(WPFCamCanvas camCanvas, bool deleteLeadIn, int childLeadPointIndex)
	{
		if (childLeadPointIndex < 0)
		{
			return;
		}
		ToolPath toolPath = camCanvas.ToolPath;
		int int_ = toolPath.IndexOf(this);
		AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint = (Clone() as LeadPoint) as AutoOrderedCommonCutCloseShapeLeadPoint;
		AutoOrderedCommonCutLeadPoint leadPoint_ = autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints[childLeadPointIndex];
		if (deleteLeadIn)
		{
			if (AutoOrderedCommonCutLeadPoints.Count > 1)
			{
				List<LeadPoint> list = autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints.Cast<LeadPoint>().ToList();
				if (DeleteLeadInLeadOutHelper.DeleteLeadIn(list, leadPoint_))
				{
					autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints = list.Cast<AutoOrderedCommonCutLeadPoint>().ToList();
					LeadHelper.smethod_91(camCanvas, toolPath, this, autoOrderedCommonCutCloseShapeLeadPoint, int_);
				}
			}
			else
			{
				DeleteLeadInLeadOutHelper.DeleteLeadIn(toolPath, this);
			}
		}
		else if (DeleteLeadInLeadOutHelper.DeleteLeadOut(leadPoint_))
		{
			LeadHelper.smethod_91(camCanvas, toolPath, this, autoOrderedCommonCutCloseShapeLeadPoint, int_);
		}
	}

	public override List<LeadPoint> Export()
	{
		return AutoOrderedCommonCutLeadPoints.Cast<LeadPoint>().ToList();
	}

	[CompilerGenerated]
	private static Guid smethod_39(CommonCutLeadPatternSelectionHelper.LeadObjectDetail leadObjectDetail_0)
	{
		return leadObjectDetail_0.LeadGroupId;
	}

	[CompilerGenerated]
	private static IDrawObject smethod_40(CommonCutLeadPatternSelectionHelper.LeadObjectDetail leadObjectDetail_0)
	{
		return leadObjectDetail_0.LeadObject.Clone();
	}

	[CompilerGenerated]
	private static void smethod_41(IDrawObject idrawObject_0)
	{
		idrawObject_0.OperationMode.Mode = CommonEnums.eOperationMode.CommonCutConsider;
	}

	[CompilerGenerated]
	private static bool smethod_42(IDrawObject idrawObject_0)
	{
		if (idrawObject_0.OperationMode.Mode != CommonEnums.eOperationMode.CommoncutIgnore)
		{
			return idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.MicroJoint;
		}
		return true;
	}

	[CompilerGenerated]
	private static bool smethod_43(IDrawObject idrawObject_0)
	{
		return idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.CommoncutIgnore;
	}

	[CompilerGenerated]
	private static bool smethod_44(IDrawObject idrawObject_0)
	{
		return idrawObject_0.OperationMode.Mode != CommonEnums.eOperationMode.CommoncutIgnore;
	}

	[CompilerGenerated]
	private static double smethod_45(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.CloseShapeParam.DrawingObjects[0].ShapeParam.Points[0].X;
	}

	[CompilerGenerated]
	private static double smethod_46(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.CloseShapeParam.DrawingObjects[0].ShapeParam.Points[0].Y;
	}

	[CompilerGenerated]
	private static bool smethod_47(IDrawObject idrawObject_0)
	{
		return idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.Loop;
	}

	[CompilerGenerated]
	private static string smethod_48(KeyValuePair<string, int> keyValuePair_0)
	{
		return keyValuePair_0.Key;
	}

	[CompilerGenerated]
	private static int smethod_49(KeyValuePair<string, int> keyValuePair_0)
	{
		return keyValuePair_0.Value;
	}

	[CompilerGenerated]
	private static bool smethod_50(IDrawObject idrawObject_0)
	{
		return idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.CommoncutIgnore;
	}

	[CompilerGenerated]
	private static bool smethod_51(IDrawObject idrawObject_0)
	{
		return idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.MicroJoint;
	}

	[CompilerGenerated]
	private static double smethod_52(IDrawObject idrawObject_0)
	{
		return ShapeHelper.GetStartPoint(idrawObject_0).XWhole;
	}

	[CompilerGenerated]
	private static double smethod_53(IDrawObject idrawObject_0)
	{
		return ShapeHelper.GetStartPoint(idrawObject_0).YWhole;
	}

	[CompilerGenerated]
	private static double smethod_54(IDrawObject idrawObject_0)
	{
		return ShapeHelper.GetStartPoint(idrawObject_0).XWhole;
	}

	[CompilerGenerated]
	private static double smethod_55(IDrawObject idrawObject_0)
	{
		return ShapeHelper.GetStartPoint(idrawObject_0).YWhole;
	}

	[CompilerGenerated]
	private static CloseShapeTool smethod_56(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer;
	}

	[CompilerGenerated]
	private static bool smethod_57(IDrawObject idrawObject_0)
	{
		return idrawObject_0.ObjectType == CommonEnums.eShape.Line;
	}

	[CompilerGenerated]
	private static bool smethod_58(LineTool lineTool_0)
	{
		return lineTool_0.OperationMode.Mode == CommonEnums.eOperationMode.CommonCutConsider;
	}

	[CompilerGenerated]
	private static bool smethod_59(LineTool lineTool_0)
	{
		return lineTool_0.OperationMode.Mode == CommonEnums.eOperationMode.CommoncutIgnore;
	}

	[CompilerGenerated]
	private static bool smethod_60(IDrawObject idrawObject_0)
	{
		if (idrawObject_0.ObjectType == CommonEnums.eShape.Line)
		{
			return idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.MicroJoint;
		}
		return false;
	}

	[CompilerGenerated]
	private static bool smethod_61(LineTool lineTool_0)
	{
		return smethod_29(lineTool_0, CommonEnums.eOperationMode.CommonCutConsider);
	}

	[CompilerGenerated]
	private static bool smethod_62(LineTool lineTool_0)
	{
		return smethod_29(lineTool_0, CommonEnums.eOperationMode.CommoncutIgnore);
	}

	[CompilerGenerated]
	private static void smethod_63(LineTool lineTool_0)
	{
		lineTool_0.OperationMode.Mode = CommonEnums.eOperationMode.CommoncutIgnore;
	}

	[CompilerGenerated]
	private static bool smethod_64(LineTool lineTool_0)
	{
		return lineTool_0.OperationMode.Mode != CommonEnums.eOperationMode.MicroJoint;
	}

	[CompilerGenerated]
	private static bool smethod_65(IDrawObject idrawObject_0)
	{
		if (idrawObject_0 is LineTool)
		{
			return idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.MicroJoint;
		}
		return false;
	}

	[CompilerGenerated]
	private static bool smethod_66(IDrawObject idrawObject_0)
	{
		if (idrawObject_0.ObjectType == CommonEnums.eShape.Line)
		{
			if (idrawObject_0.OperationMode.Mode != CommonEnums.eOperationMode.CommonCutConsider && !smethod_29(idrawObject_0, CommonEnums.eOperationMode.CommonCutConsider) && idrawObject_0.OperationMode.Mode != CommonEnums.eOperationMode.CommoncutIgnore)
			{
				return smethod_29(idrawObject_0, CommonEnums.eOperationMode.CommoncutIgnore);
			}
			return true;
		}
		return false;
	}

	[CompilerGenerated]
	private static bool smethod_67(LineTool lineTool_0)
	{
		return lineTool_0.OperationMode.Mode == CommonEnums.eOperationMode.Cutting;
	}

	[CompilerGenerated]
	private static LineTool smethod_68(LineTool lineTool_0)
	{
		return lineTool_0.Clone() as LineTool;
	}

	[CompilerGenerated]
	private static void smethod_69(LineTool lineTool_0)
	{
		lineTool_0.LineParam.ChangeParameterOrder();
	}

	[CompilerGenerated]
	private static void smethod_70(LineTool lineTool_0)
	{
		lineTool_0.LineParam.ChangeParameterOrder();
	}

	[CompilerGenerated]
	private static void smethod_71(LineTool lineTool_0)
	{
		lineTool_0.LineParam.ChangeParameterOrder();
	}

	[CompilerGenerated]
	private static void smethod_72(LineTool lineTool_0)
	{
		lineTool_0.OperationMode.Mode = CommonEnums.eOperationMode.CommonCutConsider;
	}

	[CompilerGenerated]
	private static void smethod_73(LineTool lineTool_0)
	{
		lineTool_0.LineParam.ChangeParameterOrder();
	}

	[CompilerGenerated]
	private static void smethod_74(LineTool lineTool_0)
	{
		lineTool_0.LineParam.ChangeParameterOrder();
	}

	[CompilerGenerated]
	private static void smethod_75(LineTool lineTool_0)
	{
		lineTool_0.LineParam.ChangeParameterOrder();
	}
}
