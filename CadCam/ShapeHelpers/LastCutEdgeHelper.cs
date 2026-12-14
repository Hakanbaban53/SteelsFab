using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.Command;

namespace SteelsCAM.CadCam.ShapeHelpers;

public class LastCutEdgeHelper
{
	[CompilerGenerated]
	private sealed class Class1278
	{
		private sealed class Class1279
		{
			public Class1278 class1278_0;

			public IDrawObject idrawObject_0;

			public void method_0(List<IDrawObject> list_0)
			{
				list_0.Remove(idrawObject_0);
			}
		}

		public List<List<IDrawObject>> list_0;

		public List<IDrawObject> list_1;

		public void method_0(IDrawObject idrawObject_0)
		{
			list_1.Remove(idrawObject_0);
		}

		public void method_1(IDrawObject idrawObject_0)
		{
			list_1.Remove(idrawObject_0);
		}

		public void method_2(IDrawObject idrawObject_0)
		{
			list_0.ForEach((List<IDrawObject> list_0) =>
			{
				list_0.Remove(idrawObject_0);
			});
		}
	}

	[CompilerGenerated]
	private sealed class Class1280
	{
		public Class1278 class1278_0;

		public IDrawObject idrawObject_0;

		public IDrawObject idrawObject_1;

		public bool method_0(IDrawObject idrawObject_2)
		{
			return idrawObject_2.FamilyId == idrawObject_0.FamilyId;
		}

		public bool method_1(IDrawObject idrawObject_2)
		{
			return idrawObject_2.FamilyId == idrawObject_1.FamilyId;
		}
	}

	[CompilerGenerated]
	private sealed class Class1281
	{
		public IDrawObject idrawObject_0;

		public bool _003CCopyLastCutParameter_003Eb__29(IDrawObject x)
		{
			return x.FamilyId == idrawObject_0.FamilyId;
		}
	}

	[CompilerGenerated]
	private sealed class Class1282
	{
		public IDrawObject idrawObject_0;

		public bool _003CCopyMultipleLastCutParameter_003Eb__2e(IDrawObject x)
		{
			return x.FamilyId == idrawObject_0.FamilyId;
		}
	}

	[CompilerGenerated]
	private sealed class Class1283
	{
		public List<IDrawObject> list_0;

		public BevelCuttingType bevelCuttingType_0;

		public bool method_0(LastCutEdgeLeadPoint lastCutEdgeLeadPoint_0)
		{
			return lastCutEdgeLeadPoint_0.Type == bevelCuttingType_0;
		}

		public void method_1(List<IDrawObject> list_1)
		{
			list_0.AddRange(list_1.CloneWithSameId());
		}

		public void method_2(List<IDrawObject> list_1)
		{
			list_0.AddRange(list_1.CloneWithSameId());
		}

		public void method_3(List<IDrawObject> list_1)
		{
			list_0.AddRange(list_1.CloneWithSameId());
		}
	}

	[CompilerGenerated]
	private sealed class Class1284
	{
		public BevelCuttingType bevelCuttingType_0;

		public bool method_0(LastCutEdgeLeadPoint lastCutEdgeLeadPoint_0)
		{
			return lastCutEdgeLeadPoint_0.Type == bevelCuttingType_0;
		}
	}

	[CompilerGenerated]
	private sealed class Class1285
	{
		private sealed class Class1286
		{
			public Class1285 class1285_0;

			public Class1284 class1284_0;

			public IDrawObject idrawObject_0;

			public bool method_0(IDrawObject idrawObject_1)
			{
				return idrawObject_1.FamilyId != idrawObject_0.FamilyId;
			}
		}

		public Class1284 class1284_0;

		public LastCutEdgeLeadPoint lastCutEdgeLeadPoint_0;

		public LastCutEdgeLeadPoint lastCutEdgeLeadPoint_1;

		public bool method_0(IDrawObject idrawObject_0)
		{
			Class1284 class1284_0 = this.class1284_0;
			if (idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.Cutting)
			{
				return lastCutEdgeLeadPoint_1.DrawObjects.All((IDrawObject drawObject) => drawObject.FamilyId != idrawObject_0.FamilyId);
			}
			return false;
		}

		public bool method_1(IDrawObject idrawObject_0)
		{
			return idrawObject_0.FamilyId == lastCutEdgeLeadPoint_0.DrawObjects[0].FamilyId;
		}
	}

	[CompilerGenerated]
	private sealed class Class1287
	{
		public BevelCuttingType bevelCuttingType_0;

		public bool method_0(LastCutEdgeLeadPoint lastCutEdgeLeadPoint_0)
		{
			return lastCutEdgeLeadPoint_0.Type == bevelCuttingType_0;
		}
	}

	[CompilerGenerated]
	private sealed class Class1288
	{
		private sealed class Class1289
		{
			public Class1288 class1288_0;

			public Class1287 class1287_0;

			public IDrawObject idrawObject_0;

			public bool method_0(IDrawObject idrawObject_1)
			{
				return idrawObject_1.FamilyId != idrawObject_0.FamilyId;
			}
		}

		public Class1287 class1287_0;

		public LastCutEdgeLeadPoint lastCutEdgeLeadPoint_0;

		public List<IDrawObject> list_0;

		public void method_0(LastCutEdgeLeadPoint lastCutEdgeLeadPoint_1)
		{
			list_0.AddRange(lastCutEdgeLeadPoint_1.DrawObjects);
		}

		public bool method_1(IDrawObject idrawObject_0)
		{
			Class1287 class1287_0 = this.class1287_0;
			if (idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.Cutting)
			{
				return list_0.All((IDrawObject drawObject) => drawObject.FamilyId != idrawObject_0.FamilyId);
			}
			return false;
		}

		public bool method_2(IDrawObject idrawObject_0)
		{
			return idrawObject_0.FamilyId == lastCutEdgeLeadPoint_0.DrawObjects[0].FamilyId;
		}
	}

	[CompilerGenerated]
	private sealed class Class1290
	{
		public IDrawObject idrawObject_0;

		public bool method_0(IDrawObject idrawObject_1)
		{
			return idrawObject_1.FamilyId == idrawObject_0.FamilyId;
		}

		public bool method_1(IDrawObject idrawObject_1)
		{
			return idrawObject_1.FamilyId == idrawObject_0.FamilyId;
		}

		public bool method_2(IDrawObject idrawObject_1)
		{
			return idrawObject_1.FamilyId == idrawObject_0.FamilyId;
		}

		public bool method_3(IDrawObject idrawObject_1)
		{
			return idrawObject_1.FamilyId == idrawObject_0.FamilyId;
		}

		public bool method_4(IDrawObject idrawObject_1)
		{
			return idrawObject_1.FamilyId == idrawObject_0.FamilyId;
		}

		public bool method_5(IDrawObject idrawObject_1)
		{
			return idrawObject_1.FamilyId == idrawObject_0.FamilyId;
		}
	}

	[CompilerGenerated]
	private sealed class Class1291
	{
		public IDrawObject idrawObject_0;

		public bool _003CSetLastCutParameter_003Eb__6e(IDrawObject x)
		{
			return x.FamilyId == idrawObject_0.FamilyId;
		}

		public bool _003CSetLastCutParameter_003Eb__6f(IDrawObject x)
		{
			return x.FamilyId == idrawObject_0.FamilyId;
		}
	}

	[CompilerGenerated]
	private sealed class Class1292
	{
		public IDrawObject idrawObject_0;

		public bool _003CSetLastCutParameter_003Eb__72(IDrawObject x)
		{
			return x.FamilyId == idrawObject_0.FamilyId;
		}

		public bool _003CSetLastCutParameter_003Eb__73(IDrawObject x)
		{
			return x.FamilyId == idrawObject_0.FamilyId;
		}
	}

	[CompilerGenerated]
	private sealed class Class1293
	{
		public IDrawObject idrawObject_0;

		public bool _003CSetMultipleLastCutParameter_003Eb__76(IDrawObject x)
		{
			return x.FamilyId == idrawObject_0.FamilyId;
		}

		public bool _003CSetMultipleLastCutParameter_003Eb__77(IDrawObject x)
		{
			return x.FamilyId == idrawObject_0.FamilyId;
		}

		public bool _003CSetMultipleLastCutParameter_003Eb__78(IDrawObject x)
		{
			return x.FamilyId == idrawObject_0.FamilyId;
		}
	}

	[CompilerGenerated]
	private sealed class Class1294
	{
		public IDrawObject idrawObject_0;

		public bool _003CSetExistingMultipleLastCutParameter_003Eb__7d(IDrawObject x)
		{
			return x.FamilyId == idrawObject_0.FamilyId;
		}
	}

	[CompilerGenerated]
	private sealed class Class1295
	{
		public BevelCuttingType bevelCuttingType_0;

		public bool bool_0;

		public bool method_0(LastCutEdgeLeadPoint lastCutEdgeLeadPoint_0)
		{
			if (lastCutEdgeLeadPoint_0.Type == bevelCuttingType_0)
			{
				return lastCutEdgeLeadPoint_0.HasLastCut == bool_0;
			}
			return false;
		}
	}

	[CompilerGenerated]
	private static Func<LastCutEdgeLeadPoint, bool> func_0;

	[CompilerGenerated]
	private static Func<LastCutEdgeLeadPoint, bool> func_1;

	[CompilerGenerated]
	private static Func<LastCutEdgeLeadPoint, bool> func_2;

	[CompilerGenerated]
	private static Func<LastCutEdgeLeadPoint, bool> func_3;

	[CompilerGenerated]
	private static Func<LastCutEdgeLeadPoint, bool> func_4;

	[CompilerGenerated]
	private static Func<LastCutEdgeLeadPoint, bool> func_5;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_6;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_7;

	[CompilerGenerated]
	private static Predicate<List<IDrawObject>> predicate_0;

	[CompilerGenerated]
	private static Predicate<List<IDrawObject>> predicate_1;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_8;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_9;

	[CompilerGenerated]
	private static Func<LastCutEdgeLeadPoint, bool> func_10;

	[CompilerGenerated]
	private static Func<LastCutEdgeLeadPoint, bool> func_11;

	[CompilerGenerated]
	private static Func<LastCutEdgeLeadPoint, bool> func_12;

	[CompilerGenerated]
	private static Func<LastCutEdgeLeadPoint, bool> func_13;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_14;

	public static bool IsCloseShapeEligible(CloseShapeTool closeShapeTool_0, BevelCuttingType bevelCuttingType_0)
	{
		if (closeShapeTool_0 == null)
		{
			return false;
		}
		switch (bevelCuttingType_0)
		{
		default:
			return false;
		case BevelCuttingType.Side:
			return true;
		case BevelCuttingType.Top:
			if (!BevelShapeHelper.HasBevelCloseShape(closeShapeTool_0, BevelCuttingType.Top))
			{
				return false;
			}
			if (BevelShapeHelper.IsBevelAppliedOnEdges(closeShapeTool_0))
			{
				return false;
			}
			if (BevelShapeHelper.IsBevelExistOnEdgesOnly(closeShapeTool_0, BevelCuttingType.Top))
			{
				return false;
			}
			return true;
		case BevelCuttingType.Bottom:
			if (!BevelShapeHelper.HasBevelCloseShape(closeShapeTool_0, BevelCuttingType.Bottom))
			{
				return false;
			}
			if (BevelShapeHelper.IsBevelAppliedOnEdges(closeShapeTool_0))
			{
				return false;
			}
			if (BevelShapeHelper.IsBevelExistOnEdgesOnly(closeShapeTool_0, BevelCuttingType.Bottom))
			{
				return false;
			}
			return true;
		}
	}

	public static bool IsDrawingObjectEligible(IDrawObject idrawObject_0, bool bool_0)
	{
		if (idrawObject_0 == null)
		{
			return false;
		}
		if (idrawObject_0.ObjectType != CommonEnums.eShape.Circle && idrawObject_0.ObjectType != CommonEnums.eShape.Ellipse)
		{
			if (idrawObject_0.OperationMode.Mode != CommonEnums.eOperationMode.Cutting)
			{
				if (MicroJointHelper.IsMicroJointUsedForBevel(idrawObject_0, bool_0))
				{
					return true;
				}
				return false;
			}
			return true;
		}
		return false;
	}

	public static bool ApplyLastCut(LeadPoint leadPoint_0, IDrawObject idrawObject_0, CloseShapeTool closeShapeTool_0)
	{
		if (leadPoint_0 == null)
		{
			return false;
		}
		if (idrawObject_0 == null)
		{
			return false;
		}
		if (closeShapeTool_0 == null)
		{
			return false;
		}
		switch (leadPoint_0.Type)
		{
		default:
			return false;
		case BevelCuttingType.Side:
			return SetLastCutParameter(idrawObject_0, leadPoint_0.DrawObjects, closeShapeTool_0.CloseShapeParam.DrawingObjects);
		case BevelCuttingType.Top:
		case BevelCuttingType.Bottom:
			if (leadPoint_0 is BevelCloseShapeLeadPoint { BevelLeadPoints: not null } bevelCloseShapeLeadPoint && bevelCloseShapeLeadPoint.BevelLeadPoints.Count != 0)
			{
				BevelLeadPoint bevelLeadPoint = bevelCloseShapeLeadPoint.BevelLeadPoints[0];
				return SetLastCutParameter(idrawObject_0, bevelLeadPoint.DrawObjects, closeShapeTool_0.CloseShapeParam.DrawingObjects);
			}
			return false;
		}
	}

	public static bool ApplyLastCut(LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint_0, IDrawObject idrawObject_0, CloseShapeTool closeShapeTool_0, bool bool_0, bool bool_1, bool bool_2, ref bool bool_3)
	{
		if (lastCutCloseShapeLeadPoint_0 == null)
		{
			return false;
		}
		if (idrawObject_0 == null)
		{
			return false;
		}
		if (closeShapeTool_0 == null)
		{
			return false;
		}
		if (lastCutCloseShapeLeadPoint_0 != null && lastCutCloseShapeLeadPoint_0.LastCutEdgeLeadPoints != null && lastCutCloseShapeLeadPoint_0.LastCutEdgeLeadPoints.Count != 0)
		{
			if (bool_0)
			{
				LastCutEdgeLeadPoint lastCutEdgeLeadPoint = lastCutCloseShapeLeadPoint_0.LastCutEdgeLeadPoints.FirstOrDefault((LastCutEdgeLeadPoint lastCutEdgeLeadPoint_0) => lastCutEdgeLeadPoint_0.Type == BevelCuttingType.Side && lastCutEdgeLeadPoint_0.HasLastCut);
				if (lastCutEdgeLeadPoint != null && !SetLastCutParameter(idrawObject_0, lastCutEdgeLeadPoint.DrawObjects, closeShapeTool_0.CloseShapeParam.DrawingObjects, ref bool_3))
				{
					return false;
				}
			}
			if (bool_1)
			{
				bool flag = false;
				LastCutEdgeLeadPoint lastCutEdgeLeadPoint2 = lastCutCloseShapeLeadPoint_0.LastCutEdgeLeadPoints.FirstOrDefault((LastCutEdgeLeadPoint lastCutEdgeLeadPoint_0) => lastCutEdgeLeadPoint_0.Type == BevelCuttingType.Top && lastCutEdgeLeadPoint_0.HasLastCut);
				flag = ((lastCutEdgeLeadPoint2 == null) ? SetLastCutParameter(idrawObject_0, new List<IDrawObject>(), closeShapeTool_0.TopBevelCloseShape.CloseShapeParam.DrawingObjects, ref bool_3) : SetLastCutParameter(idrawObject_0, lastCutEdgeLeadPoint2.DrawObjects, closeShapeTool_0.TopBevelCloseShape.CloseShapeParam.DrawingObjects, ref bool_3));
				if (!flag && idrawObject_0.BevelObjects != null && idrawObject_0.BevelObjects.TopBevelObject != null)
				{
					return false;
				}
			}
			if (bool_2)
			{
				bool flag2 = false;
				LastCutEdgeLeadPoint lastCutEdgeLeadPoint3 = lastCutCloseShapeLeadPoint_0.LastCutEdgeLeadPoints.FirstOrDefault((LastCutEdgeLeadPoint lastCutEdgeLeadPoint_0) => lastCutEdgeLeadPoint_0.Type == BevelCuttingType.Bottom && lastCutEdgeLeadPoint_0.HasLastCut);
				flag2 = ((lastCutEdgeLeadPoint3 == null) ? SetLastCutParameter(idrawObject_0, new List<IDrawObject>(), closeShapeTool_0.BottomBevelCloseShape.CloseShapeParam.DrawingObjects, ref bool_3) : SetLastCutParameter(idrawObject_0, lastCutEdgeLeadPoint3.DrawObjects, closeShapeTool_0.BottomBevelCloseShape.CloseShapeParam.DrawingObjects, ref bool_3));
				if (!flag2 && idrawObject_0.BevelObjects != null && idrawObject_0.BevelObjects.BottomBevelObject != null)
				{
					return false;
				}
			}
			return true;
		}
		return false;
	}

	public static bool ApplyMultipleLastCut(LeadPoint leadPoint_0, IDrawObject idrawObject_0, CloseShapeTool closeShapeTool_0, ref MultipleLastCutEdgeClickOrder multipleLastCutEdgeClickOrder_0)
	{
		if (leadPoint_0 == null)
		{
			return false;
		}
		if (idrawObject_0 == null)
		{
			return false;
		}
		if (closeShapeTool_0 == null)
		{
			return false;
		}
		switch (leadPoint_0.Type)
		{
		default:
			return false;
		case BevelCuttingType.Side:
			return smethod_2(leadPoint_0.Type, idrawObject_0, closeShapeTool_0, new List<LeadPoint> { leadPoint_0 }, multipleLastCutEdgeClickOrder_0);
		case BevelCuttingType.Top:
		case BevelCuttingType.Bottom:
			if (leadPoint_0 is BevelCloseShapeLeadPoint { BevelLeadPoints: not null } bevelCloseShapeLeadPoint && bevelCloseShapeLeadPoint.BevelLeadPoints.Count != 0)
			{
				BevelLeadPoint item = bevelCloseShapeLeadPoint.BevelLeadPoints[0];
				return smethod_2(leadPoint_0.Type, idrawObject_0, closeShapeTool_0, new List<LeadPoint> { item }, multipleLastCutEdgeClickOrder_0);
			}
			return false;
		}
	}

	public static bool ApplyMultipleLastCut(LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint_0, IDrawObject idrawObject_0, CloseShapeTool closeShapeTool_0, bool bool_0, bool bool_1, bool bool_2, ref bool bool_3, ref MultipleLastCutEdgeClickOrder multipleLastCutEdgeClickOrder_0)
	{
		if (lastCutCloseShapeLeadPoint_0 == null)
		{
			return false;
		}
		if (idrawObject_0 == null)
		{
			return false;
		}
		if (closeShapeTool_0 == null)
		{
			return false;
		}
		if (lastCutCloseShapeLeadPoint_0 != null && lastCutCloseShapeLeadPoint_0.LastCutEdgeLeadPoints != null && lastCutCloseShapeLeadPoint_0.LastCutEdgeLeadPoints.Count != 0)
		{
			bool flag = false;
			bool flag2 = false;
			bool flag3 = false;
			if (bool_0)
			{
				SetExistingMultipleLastCutParameter(multipleLastCutEdgeClickOrder_0.SideLastCutEdges, closeShapeTool_0.CloseShapeParam.DrawingObjects);
				List<LastCutEdgeLeadPoint> list = lastCutCloseShapeLeadPoint_0.LastCutEdgeLeadPoints.Where((LastCutEdgeLeadPoint lastCutEdgeLeadPoint_0) => lastCutEdgeLeadPoint_0.Type == BevelCuttingType.Side && lastCutEdgeLeadPoint_0.HasLastCut).ToList();
				if (list != null && list.Count > 0)
				{
					if (!smethod_2(BevelCuttingType.Side, idrawObject_0, closeShapeTool_0, list.Cast<LeadPoint>().ToList(), multipleLastCutEdgeClickOrder_0))
					{
						return false;
					}
					flag2 = IsLastCutApplied(closeShapeTool_0);
				}
				else
				{
					bool flag4;
					if (!(flag4 = BevelShapeHelper.IsBevelAppliedOnEdges(closeShapeTool_0)) && bool_1)
					{
						flag4 = BevelShapeHelper.IsBevelExistOnEdgesOnly(closeShapeTool_0, BevelCuttingType.Top);
					}
					if (!flag4 && bool_2)
					{
						flag4 = BevelShapeHelper.IsBevelExistOnEdgesOnly(closeShapeTool_0, BevelCuttingType.Bottom);
					}
					bool flag5 = MicroJointHelper.HasMicroJoint(closeShapeTool_0);
					if (flag4 && flag5)
					{
						smethod_2(BevelCuttingType.Side, idrawObject_0, closeShapeTool_0, new List<LeadPoint>(), multipleLastCutEdgeClickOrder_0);
					}
				}
			}
			if (bool_1)
			{
				bool flag6 = false;
				List<LastCutEdgeLeadPoint> list2 = lastCutCloseShapeLeadPoint_0.LastCutEdgeLeadPoints.Where((LastCutEdgeLeadPoint lastCutEdgeLeadPoint_0) => lastCutEdgeLeadPoint_0.Type == BevelCuttingType.Top && lastCutEdgeLeadPoint_0.HasLastCut).ToList();
				SetExistingMultipleLastCutParameter(multipleLastCutEdgeClickOrder_0.TopLastCutEdges, closeShapeTool_0.TopBevelCloseShape.CloseShapeParam.DrawingObjects);
				flag6 = ((list2 == null || list2.Count <= 0) ? smethod_2(BevelCuttingType.Top, idrawObject_0, closeShapeTool_0.TopBevelCloseShape, new List<LeadPoint>(), multipleLastCutEdgeClickOrder_0) : smethod_2(BevelCuttingType.Top, idrawObject_0, closeShapeTool_0.TopBevelCloseShape, list2.Cast<LeadPoint>().ToList(), multipleLastCutEdgeClickOrder_0));
				if (!flag6 && idrawObject_0.BevelObjects != null && idrawObject_0.BevelObjects.TopBevelObject != null)
				{
					return false;
				}
				flag = IsLastCutApplied(closeShapeTool_0.TopBevelCloseShape);
			}
			if (bool_2)
			{
				bool flag7 = false;
				List<LastCutEdgeLeadPoint> list3 = lastCutCloseShapeLeadPoint_0.LastCutEdgeLeadPoints.Where((LastCutEdgeLeadPoint lastCutEdgeLeadPoint_0) => lastCutEdgeLeadPoint_0.Type == BevelCuttingType.Bottom && lastCutEdgeLeadPoint_0.HasLastCut).ToList();
				SetExistingMultipleLastCutParameter(multipleLastCutEdgeClickOrder_0.BottomLastCutEdges, closeShapeTool_0.BottomBevelCloseShape.CloseShapeParam.DrawingObjects);
				flag7 = ((list3 == null || list3.Count <= 0) ? smethod_2(BevelCuttingType.Bottom, idrawObject_0, closeShapeTool_0.BottomBevelCloseShape, new List<LeadPoint>(), multipleLastCutEdgeClickOrder_0) : smethod_2(BevelCuttingType.Bottom, idrawObject_0, closeShapeTool_0.BottomBevelCloseShape, list3.Cast<LeadPoint>().ToList(), multipleLastCutEdgeClickOrder_0));
				if (!flag7 && idrawObject_0.BevelObjects != null && idrawObject_0.BevelObjects.BottomBevelObject != null)
				{
					return false;
				}
				flag3 = IsLastCutApplied(closeShapeTool_0.BottomBevelCloseShape);
			}
			bool_3 = true;
			if (flag || flag2 || flag3)
			{
				bool_3 = false;
			}
			return true;
		}
		return false;
	}

	public static bool IsLastCutApplied(CloseShapeTool closeShapeTool_0)
	{
		if (closeShapeTool_0 == null)
		{
			return false;
		}
		return IsLastCutApplied(closeShapeTool_0.CloseShapeParam.DrawingObjects);
	}

	public static bool IsLastCutApplied(List<IDrawObject> list_0)
	{
		if (list_0 != null && list_0.Count != 0)
		{
			return list_0.Any((IDrawObject idrawObject_0) => idrawObject_0.ShapeParam.IsLastCut);
		}
		return false;
	}

	public static List<IDrawObject> ArrangeShapesAsPerLastCut(List<IDrawObject> list_0, bool bool_0 = true)
	{
		int num = list_0.IndexOf(list_0.FirstOrDefault((IDrawObject idrawObject_0) => idrawObject_0.ShapeParam.IsLastCut));
		if (num < 0)
		{
			return null;
		}
		int num2 = ShapeHelper.GetNextIndex(num, list_0.Count);
		if (bool_0)
		{
			List<IDrawObject> list = new List<IDrawObject>();
			while (list_0[num2].OperationMode.Mode != CommonEnums.eOperationMode.Cutting)
			{
				CommonEnums.eOperationMode mode = list_0[num2].OperationMode.Mode;
				if (mode == CommonEnums.eOperationMode.Loop)
				{
					list.Add(list_0[num2]);
				}
				num2 = ShapeHelper.GetNextIndex(num2, list_0.Count);
			}
			if (list != null && list.Count > 3)
			{
				num2 = ShapeHelper.GetPreviousIndex(num2, list_0.Count);
			}
		}
		List<IDrawObject> list2 = list_0.Skip(num2).ToList();
		list2.AddRange(list_0.Take(num2));
		return list2;
	}

	public static List<List<List<IDrawObject>>> ArrangeShapesAsPerMultipleLastCut(List<IDrawObject> list_0, List<IDrawObject> list_1, bool bool_0 = true)
	{
		if (list_0 != null && list_0.Count != 0)
		{
			if (!IsLastCutApplied(list_0))
			{
				return null;
			}
			List<List<IDrawObject>> list_2 = new List<List<IDrawObject>>();
			List<IDrawObject> list = new List<IDrawObject>();
			List<IDrawObject> list2 = new List<IDrawObject>();
			List<IDrawObject> list3 = new List<IDrawObject>();
			for (int i = 0; i < list_0.Count; i++)
			{
				IDrawObject drawObject = list_0[i];
				if (drawObject == null)
				{
					continue;
				}
				if (!drawObject.ShapeParam.IsLastCut)
				{
					if (list3.Count > 0)
					{
						list2.AddRange(list3.ToList());
						list3.Clear();
					}
					list.Add(drawObject);
				}
				else
				{
					if (list.Count > 0)
					{
						list_2.Add(list.ToList());
						list.Clear();
					}
					list3.Add(drawObject);
				}
			}
			if (list.Count > 0)
			{
				list_2.Add(list.ToList());
				list.Clear();
			}
			if (list3.Count > 0)
			{
				list2.AddRange(list3.ToList());
				list3.Clear();
			}
			if (list_1 != null && list_1.Count != 0)
			{
				List<IDrawObject> list_3 = new List<IDrawObject>();
				List<List<IDrawObject>> list4 = new List<List<IDrawObject>>();
				for (int j = 0; j < list_1.Count; j++)
				{
					IDrawObject idrawObject_0 = list_1[j];
					if (idrawObject_0 != null)
					{
						IDrawObject idrawObject_1 = list2.FirstOrDefault((IDrawObject drawObject4) => drawObject4.FamilyId == idrawObject_0.FamilyId);
						if (idrawObject_1 != null && !list_3.Exists((IDrawObject drawObject4) => drawObject4.FamilyId == idrawObject_1.FamilyId))
						{
							list_3.Add(idrawObject_1);
						}
					}
				}
				if (list_3 != null && list_3.Count != 0)
				{
					List<List<IDrawObject>> list5 = new List<List<IDrawObject>>();
					int num;
					for (num = 0; num < list_3.Count; num++)
					{
						IDrawObject drawObject2 = list_3[num];
						if (drawObject2 != null && drawObject2.OperationMode.Mode != CommonEnums.eOperationMode.MicroJoint)
						{
							list3.Add(drawObject2);
							for (int num2 = num + 1; num2 < list_3.Count; num2++)
							{
								IDrawObject drawObject3 = list_3[num2];
								if (drawObject3 != null && drawObject3.OperationMode.Mode != CommonEnums.eOperationMode.MicroJoint)
								{
									if (!ShapeHelper.IsObjectsConnected(drawObject2, drawObject3, bool_0: false, bool_1: true))
									{
										break;
									}
									list3.Add(drawObject3);
									drawObject2 = drawObject3;
									continue;
								}
								if (list3.Count > 0)
								{
									list5.Add(list3.ToList());
									list3.ForEach((IDrawObject item) =>
									{
										list_3.Remove(item);
									});
									list3.Clear();
								}
								list5.Add(new List<IDrawObject> { drawObject3 });
								list_3.Remove(drawObject3);
								num = -1;
							}
							list5.Add(list3.ToList());
							list3.ForEach((IDrawObject item) =>
							{
								list_3.Remove(item);
							});
							list3.Clear();
							num = -1;
						}
						else
						{
							list5.Add(new List<IDrawObject> { drawObject2 });
							list_3.Remove(drawObject2);
							num = -1;
						}
					}
					for (int num3 = 0; num3 < list_2.Count; num3++)
					{
						List<IDrawObject> list6 = list_2[num3];
						if (list6 == null || list6.Count == 0)
						{
							continue;
						}
						list.AddRange(list6.ToList());
						for (int num4 = num3 + 1; num4 < list_2.Count; num4++)
						{
							List<IDrawObject> list7 = list_2[num4];
							if (list7 != null && list7.Count != 0)
							{
								IDrawObject idrawObject_2 = list6.Last();
								IDrawObject idrawObject_3 = list7.First();
								if (!ShapeHelper.IsObjectsConnected(idrawObject_2, idrawObject_3, bool_0: false, bool_1: true))
								{
									break;
								}
								list.AddRange(list7.ToList());
								list6 = list7;
							}
						}
						list4.Add(list.ToList());
						list.ForEach((IDrawObject item) =>
						{
							list_2.ForEach((List<IDrawObject> list11) =>
							{
								list11.Remove(item);
							});
						});
						list_2.RemoveAll((List<IDrawObject> list11) => list11 == null || list11.Count == 0);
						list.Clear();
						num3 = -1;
					}
					if (list4.Count > 1)
					{
						List<IDrawObject> list8 = list4.First();
						List<IDrawObject> list9 = list4.Last();
						IDrawObject idrawObject_4 = list9.Last();
						IDrawObject idrawObject_5 = list8.First();
						if (ShapeHelper.IsObjectsConnected(idrawObject_4, idrawObject_5, bool_0: false, bool_1: true))
						{
							list9.AddRange(list8.ToList());
							list4.Remove(list8);
						}
					}
					list4.RemoveAll((List<IDrawObject> list11) => list11 == null || list11.Count == 0);
					List<List<List<IDrawObject>>> list10 = new List<List<List<IDrawObject>>>();
					list10.Add(list4);
					list10.Add(list5);
					return list10;
				}
				return null;
			}
			return null;
		}
		return null;
	}

	internal static bool CopyLastCutParameter(UpdateLeadPointInput updateLeadPointInput, List<IDrawObject> targetDrawingObjects)
	{
		if (updateLeadPointInput != null && updateLeadPointInput.OldLeadPoint != null)
		{
			return CopyLastCutParameter(updateLeadPointInput.OldLeadPoint.DrawObjects, targetDrawingObjects);
		}
		return false;
	}

	internal static bool CopyLastCutParameter(List<IDrawObject> sourceDrawingObjects, List<IDrawObject> targetDrawingObjects)
	{
		if (!IsLastCutApplied(sourceDrawingObjects))
		{
			return false;
		}
		IDrawObject idrawObject_0 = sourceDrawingObjects.FirstOrDefault((IDrawObject x) => x.ShapeParam.IsLastCut);
		if (idrawObject_0 == null)
		{
			return false;
		}
		IDrawObject drawObject = targetDrawingObjects.FirstOrDefault((IDrawObject x) => x.FamilyId == idrawObject_0.FamilyId);
		if (drawObject == null)
		{
			return false;
		}
		drawObject.ShapeParam.IsLastCut = idrawObject_0.ShapeParam.IsLastCut;
		drawObject.ShapeParam.CutEdgeNotCutEdgeInfo = idrawObject_0.ShapeParam.CutEdgeNotCutEdgeInfo.Clone();
		return true;
	}

	internal static bool CopyMultipleLastCutParameter(List<IDrawObject> sourceDrawingObjects, List<IDrawObject> targetDrawingObjects)
	{
		if (!IsLastCutApplied(sourceDrawingObjects))
		{
			return false;
		}
		List<IDrawObject> list = sourceDrawingObjects.Where((IDrawObject x) => x.ShapeParam.IsLastCut).ToList();
		if (list != null && list.Count != 0)
		{
			bool result = false;
			for (int num = 0; num < list.Count; num++)
			{
				IDrawObject idrawObject_0 = list[num];
				if (idrawObject_0 != null)
				{
					IDrawObject drawObject = targetDrawingObjects.FirstOrDefault((IDrawObject x) => x.FamilyId == idrawObject_0.FamilyId);
					if (drawObject != null)
					{
						drawObject.ShapeParam.IsLastCut = idrawObject_0.ShapeParam.IsLastCut;
						drawObject.ShapeParam.CutEdgeNotCutEdgeInfo = idrawObject_0.ShapeParam.CutEdgeNotCutEdgeInfo.Clone();
						result = true;
					}
				}
			}
			return result;
		}
		return false;
	}

	internal static CloseShapeTool smethod_0(LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint_0, BevelCuttingType bevelCuttingType_0)
	{
		if (lastCutCloseShapeLeadPoint_0 == null)
		{
			return null;
		}
		List<LastCutEdgeLeadPoint> list = lastCutCloseShapeLeadPoint_0.LastCutEdgeLeadPoints.Where((LastCutEdgeLeadPoint lastCutEdgeLeadPoint_0) => lastCutEdgeLeadPoint_0.Type == bevelCuttingType_0).ToList();
		if (list != null && list.Count != 0)
		{
			bool isOuterShape = list.First().OriginalSideCloseShape.IsOuterShape;
			List<IDrawObject> list_0 = new List<IDrawObject>();
			switch (bevelCuttingType_0)
			{
			case BevelCuttingType.Side:
				if (lastCutCloseShapeLeadPoint_0.SideLeadPointsObjectsCollection != null)
				{
					lastCutCloseShapeLeadPoint_0.SideLeadPointsObjectsCollection.ForEach((List<IDrawObject> list_1) =>
					{
						list_0.AddRange(list_1.CloneWithSameId());
					});
				}
				break;
			case BevelCuttingType.Top:
				if (lastCutCloseShapeLeadPoint_0.TopLeadPointsObjectsCollection != null)
				{
					lastCutCloseShapeLeadPoint_0.TopLeadPointsObjectsCollection.ForEach((List<IDrawObject> list_1) =>
					{
						list_0.AddRange(list_1.CloneWithSameId());
					});
				}
				break;
			case BevelCuttingType.Bottom:
				if (lastCutCloseShapeLeadPoint_0.BottomLeadPointsObjectsCollection != null)
				{
					lastCutCloseShapeLeadPoint_0.BottomLeadPointsObjectsCollection.ForEach((List<IDrawObject> list_1) =>
					{
						list_0.AddRange(list_1.CloneWithSameId());
					});
				}
				break;
			}
			CloseShapeTool closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(list_0);
			closeShapeTool.IsOuterShape = isOuterShape;
			return closeShapeTool;
		}
		return null;
	}

	internal static List<IDrawObject> smethod_1(LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint_0, BevelCuttingType bevelCuttingType_0)
	{
		List<IDrawObject> list = new List<IDrawObject>();
		foreach (LastCutEdgeLeadPoint lastCutEdgeLeadPoint in lastCutCloseShapeLeadPoint_0.LastCutEdgeLeadPoints)
		{
			if (lastCutEdgeLeadPoint.Type == bevelCuttingType_0)
			{
				list.AddRange(lastCutEdgeLeadPoint.DrawObjects);
			}
		}
		return list;
	}

	public static void GetLastEdgeCutDrawingsToDraw(CloseShapeTool closeShapeTool_0, LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint_0, BevelCuttingType bevelCuttingType_0, out IDrawObject idrawObject_0, out List<IDrawObject> list_0)
	{
		idrawObject_0 = null;
		list_0 = null;
		CloseShapeTool closeShapeTool = closeShapeTool_0;
		if (bevelCuttingType_0 == BevelCuttingType.Top)
		{
			closeShapeTool = closeShapeTool_0.TopBevelCloseShape;
		}
		else if (bevelCuttingType_0 == BevelCuttingType.Bottom)
		{
			closeShapeTool = closeShapeTool_0.BottomBevelCloseShape;
		}
		List<IDrawObject> list = smethod_1(lastCutCloseShapeLeadPoint_0, bevelCuttingType_0);
		if (list == null || list.Count == 0)
		{
			return;
		}
		List<LastCutEdgeLeadPoint> list2 = lastCutCloseShapeLeadPoint_0.LastCutEdgeLeadPoints.Where((LastCutEdgeLeadPoint lastCutEdgeLeadPoint) => lastCutEdgeLeadPoint.Type == bevelCuttingType_0).ToList();
		if (list2.Count == 2)
		{
			foreach (LastCutEdgeLeadPoint item2 in list2)
			{
				if (item2.HasLastCut)
				{
					idrawObject_0 = item2.DrawObjects.FirstOrDefault();
				}
				else
				{
					list_0 = item2.DrawObjects;
				}
			}
			return;
		}
		LastCutEdgeLeadPoint lastCutEdgeLeadPoint_0 = list2.FirstOrDefault((LastCutEdgeLeadPoint lastCutEdgeLeadPoint) => lastCutEdgeLeadPoint.HasLastCut);
		LastCutEdgeLeadPoint lastCutEdgeLeadPoint_1 = list2.FirstOrDefault((LastCutEdgeLeadPoint lastCutEdgeLeadPoint) => !lastCutEdgeLeadPoint.HasLastCut);
		new List<IDrawObject>();
		if (lastCutEdgeLeadPoint_0 != null)
		{
			idrawObject_0 = lastCutEdgeLeadPoint_0.DrawObjects.FirstOrDefault();
		}
		else
		{
			IEnumerable<IDrawObject> source = closeShapeTool.CloseShapeParam.DrawingObjects.Where((IDrawObject drawObject) => drawObject.OperationMode.Mode == CommonEnums.eOperationMode.Cutting && lastCutEdgeLeadPoint_1.DrawObjects.All((IDrawObject drawObject2) => drawObject2.FamilyId != drawObject.FamilyId));
			idrawObject_0 = source.FirstOrDefault();
		}
		if (lastCutEdgeLeadPoint_1 != null)
		{
			list_0 = lastCutEdgeLeadPoint_1.DrawObjects;
			return;
		}
		IDrawObject item = closeShapeTool.CloseShapeParam.DrawingObjects.FirstOrDefault((IDrawObject drawObject) => drawObject.FamilyId == lastCutEdgeLeadPoint_0.DrawObjects[0].FamilyId);
		int num = closeShapeTool.CloseShapeParam.DrawingObjects.IndexOf(item);
		List<IDrawObject> list3 = closeShapeTool.CloseShapeParam.DrawingObjects.Take(num).ToList();
		if (list3.Count > 0)
		{
			list3.InsertRange(0, closeShapeTool.CloseShapeParam.DrawingObjects.Skip(num + 1).ToList());
		}
		else
		{
			list3.AddRange(closeShapeTool.CloseShapeParam.DrawingObjects.Skip(num + 1).ToList());
		}
		while (list3.Count > 0 && list3[0].OperationMode.Mode != CommonEnums.eOperationMode.Cutting)
		{
			list3.RemoveAt(0);
		}
		while (list3.Count > 0 && list3.Last().OperationMode.Mode != CommonEnums.eOperationMode.Cutting)
		{
			list3.Remove(list3.Last());
		}
		list_0 = list3;
	}

	public static void GetLastEdgeCutDrawingsToDrawNew(CloseShapeTool closeShapeTool_0, LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint_0, BevelCuttingType bevelCuttingType_0, out IDrawObject idrawObject_0, out List<IDrawObject> list_0)
	{
		idrawObject_0 = null;
		list_0 = null;
		CloseShapeTool closeShapeTool = closeShapeTool_0;
		if (bevelCuttingType_0 == BevelCuttingType.Top)
		{
			closeShapeTool = closeShapeTool_0.TopBevelCloseShape;
		}
		else if (bevelCuttingType_0 == BevelCuttingType.Bottom)
		{
			closeShapeTool = closeShapeTool_0.BottomBevelCloseShape;
		}
		List<IDrawObject> list = smethod_1(lastCutCloseShapeLeadPoint_0, bevelCuttingType_0);
		if (list == null || list.Count == 0)
		{
			return;
		}
		List<LastCutEdgeLeadPoint> source = lastCutCloseShapeLeadPoint_0.LastCutEdgeLeadPoints.Where((LastCutEdgeLeadPoint lastCutEdgeLeadPoint) => lastCutEdgeLeadPoint.Type == bevelCuttingType_0).ToList();
		LastCutEdgeLeadPoint lastCutEdgeLeadPoint_0 = source.FirstOrDefault((LastCutEdgeLeadPoint lastCutEdgeLeadPoint) => lastCutEdgeLeadPoint.HasLastCut);
		List<LastCutEdgeLeadPoint> list2 = source.Where((LastCutEdgeLeadPoint lastCutEdgeLeadPoint) => !lastCutEdgeLeadPoint.HasLastCut).ToList();
		List<IDrawObject> list_1 = new List<IDrawObject>();
		list2?.ForEach((LastCutEdgeLeadPoint lastCutEdgeLeadPoint) =>
		{
			list_1.AddRange(lastCutEdgeLeadPoint.DrawObjects);
		});
		if (lastCutEdgeLeadPoint_0 != null)
		{
			idrawObject_0 = lastCutEdgeLeadPoint_0.DrawObjects.FirstOrDefault();
		}
		else
		{
			IEnumerable<IDrawObject> source2 = closeShapeTool.CloseShapeParam.DrawingObjects.Where((IDrawObject drawObject) => drawObject.OperationMode.Mode == CommonEnums.eOperationMode.Cutting && list_1.All((IDrawObject drawObject2) => drawObject2.FamilyId != drawObject.FamilyId));
			idrawObject_0 = source2.FirstOrDefault();
		}
		if (list2 != null)
		{
			list_0 = list_1;
			return;
		}
		IDrawObject item = closeShapeTool.CloseShapeParam.DrawingObjects.FirstOrDefault((IDrawObject drawObject) => drawObject.FamilyId == lastCutEdgeLeadPoint_0.DrawObjects[0].FamilyId);
		int num = closeShapeTool.CloseShapeParam.DrawingObjects.IndexOf(item);
		List<IDrawObject> list3 = closeShapeTool.CloseShapeParam.DrawingObjects.Take(num).ToList();
		if (list3.Count > 0)
		{
			list3.InsertRange(0, closeShapeTool.CloseShapeParam.DrawingObjects.Skip(num + 1).ToList());
		}
		else
		{
			list3.AddRange(closeShapeTool.CloseShapeParam.DrawingObjects.Skip(num + 1).ToList());
		}
		while (list3.Count > 0 && list3[0].OperationMode.Mode != CommonEnums.eOperationMode.Cutting)
		{
			list3.RemoveAt(0);
		}
		while (list3.Count > 0 && list3.Last().OperationMode.Mode != CommonEnums.eOperationMode.Cutting)
		{
			list3.Remove(list3.Last());
		}
		list_0 = list3;
	}

	public static MultipleLastCutEdgeClickOrder GetExistingMultipleLastCutEdgeClickOrder(LeadPoint leadPoint_0)
	{
		MultipleLastCutEdgeClickOrder multipleLastCutEdgeClickOrder = new MultipleLastCutEdgeClickOrder();
		if (leadPoint_0 is LastCutCloseShapeLeadPoint)
		{
			if (!(leadPoint_0 is LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint_))
			{
				return multipleLastCutEdgeClickOrder;
			}
			List<LastCutEdgeLeadPoint> list = smethod_3(lastCutCloseShapeLeadPoint_, BevelCuttingType.Side, bool_0: true);
			if (list != null && list.Count > 0)
			{
				for (int i = 0; i < list.Count; i++)
				{
					LastCutEdgeLeadPoint lastCutEdgeLeadPoint = list[i];
					if (lastCutEdgeLeadPoint != null && lastCutEdgeLeadPoint.DrawObjects != null)
					{
						multipleLastCutEdgeClickOrder.SideLastCutEdges.AddRange(lastCutEdgeLeadPoint.DrawObjects.ToList());
					}
				}
			}
			List<LastCutEdgeLeadPoint> list2 = smethod_3(lastCutCloseShapeLeadPoint_, BevelCuttingType.Top, bool_0: true);
			if (list2 != null && list2.Count > 0)
			{
				for (int j = 0; j < list2.Count; j++)
				{
					LastCutEdgeLeadPoint lastCutEdgeLeadPoint2 = list2[j];
					if (lastCutEdgeLeadPoint2 != null && lastCutEdgeLeadPoint2.DrawObjects != null)
					{
						multipleLastCutEdgeClickOrder.TopLastCutEdges.AddRange(lastCutEdgeLeadPoint2.DrawObjects.ToList());
					}
				}
			}
			List<LastCutEdgeLeadPoint> list3 = smethod_3(lastCutCloseShapeLeadPoint_, BevelCuttingType.Bottom, bool_0: true);
			if (list3 != null && list3.Count > 0)
			{
				for (int k = 0; k < list3.Count; k++)
				{
					LastCutEdgeLeadPoint lastCutEdgeLeadPoint3 = list3[k];
					if (lastCutEdgeLeadPoint3 != null && lastCutEdgeLeadPoint3.DrawObjects != null)
					{
						multipleLastCutEdgeClickOrder.BottomLastCutEdges.AddRange(lastCutEdgeLeadPoint3.DrawObjects.ToList());
					}
				}
			}
		}
		return multipleLastCutEdgeClickOrder;
	}

	public static MultipleLastCutEdgeClickOrder UpdateMultipleLastCutEdgeClickOrder(MultipleLastCutEdgeClickOrder multipleLastCutEdgeClickOrder_0, IDrawObject idrawObject_0, BevelCuttingType bevelCuttingType_0)
	{
		if (multipleLastCutEdgeClickOrder_0 == null)
		{
			return multipleLastCutEdgeClickOrder_0;
		}
		switch (bevelCuttingType_0)
		{
		case BevelCuttingType.Side:
			if (multipleLastCutEdgeClickOrder_0.SideLastCutEdges != null)
			{
				IDrawObject drawObject2 = multipleLastCutEdgeClickOrder_0.SideLastCutEdges.FirstOrDefault((IDrawObject drawObject4) => drawObject4.FamilyId == idrawObject_0.FamilyId);
				if (drawObject2 != null && !idrawObject_0.ShapeParam.IsLastCut)
				{
					multipleLastCutEdgeClickOrder_0.SideLastCutEdges.Remove(drawObject2);
				}
				else if (idrawObject_0.ShapeParam.IsLastCut && !multipleLastCutEdgeClickOrder_0.SideLastCutEdges.Exists((IDrawObject drawObject4) => drawObject4.FamilyId == idrawObject_0.FamilyId))
				{
					multipleLastCutEdgeClickOrder_0.SideLastCutEdges.Insert(0, idrawObject_0);
				}
			}
			break;
		case BevelCuttingType.Top:
			if (multipleLastCutEdgeClickOrder_0.TopLastCutEdges != null)
			{
				IDrawObject drawObject3 = multipleLastCutEdgeClickOrder_0.TopLastCutEdges.FirstOrDefault((IDrawObject drawObject4) => drawObject4.FamilyId == idrawObject_0.FamilyId);
				if (drawObject3 != null && !idrawObject_0.ShapeParam.IsLastCut)
				{
					multipleLastCutEdgeClickOrder_0.TopLastCutEdges.Remove(drawObject3);
				}
				else if (idrawObject_0.ShapeParam.IsLastCut && !multipleLastCutEdgeClickOrder_0.TopLastCutEdges.Exists((IDrawObject drawObject4) => drawObject4.FamilyId == idrawObject_0.FamilyId))
				{
					multipleLastCutEdgeClickOrder_0.TopLastCutEdges.Insert(0, idrawObject_0);
				}
			}
			break;
		case BevelCuttingType.Bottom:
			if (multipleLastCutEdgeClickOrder_0.BottomLastCutEdges != null)
			{
				IDrawObject drawObject = multipleLastCutEdgeClickOrder_0.BottomLastCutEdges.FirstOrDefault((IDrawObject drawObject4) => drawObject4.FamilyId == idrawObject_0.FamilyId);
				if (drawObject != null && !idrawObject_0.ShapeParam.IsLastCut)
				{
					multipleLastCutEdgeClickOrder_0.BottomLastCutEdges.Remove(drawObject);
				}
				else if (idrawObject_0.ShapeParam.IsLastCut && !multipleLastCutEdgeClickOrder_0.BottomLastCutEdges.Exists((IDrawObject drawObject4) => drawObject4.FamilyId == idrawObject_0.FamilyId))
				{
					multipleLastCutEdgeClickOrder_0.BottomLastCutEdges.Insert(0, idrawObject_0);
				}
			}
			break;
		}
		return multipleLastCutEdgeClickOrder_0;
	}

	public static List<IDrawObject> GetMultipleLastCutEdgeClickOrder(BevelCuttingType bevelCuttingType_0, MultipleLastCutEdgeClickOrder multipleLastCutEdgeClickOrder_0)
	{
		if (multipleLastCutEdgeClickOrder_0 == null)
		{
			return null;
		}
		return bevelCuttingType_0 switch
		{
			BevelCuttingType.Side => multipleLastCutEdgeClickOrder_0.SideLastCutEdges, 
			BevelCuttingType.Top => multipleLastCutEdgeClickOrder_0.TopLastCutEdges, 
			BevelCuttingType.Bottom => multipleLastCutEdgeClickOrder_0.BottomLastCutEdges, 
			_ => null, 
		};
	}

	public static bool HasMultipleLastCutEdges(CloseShapeTool closeShapeTool_0)
	{
		if (closeShapeTool_0 == null)
		{
			return false;
		}
		int num = Enumerable.Count(closeShapeTool_0.CloseShapeParam.DrawingObjects, (IDrawObject idrawObject_0) => idrawObject_0.ShapeParam.IsLastCut);
		if (num > 1)
		{
			return true;
		}
		return false;
	}

	private static bool SetLastCutParameter(IDrawObject targetDrawingObject, List<IDrawObject> leadPointDrawingObjects, List<IDrawObject> closeShapeDrawingObjects)
	{
		if (targetDrawingObject == null)
		{
			return false;
		}
		if (leadPointDrawingObjects == null)
		{
			return false;
		}
		if (closeShapeDrawingObjects == null)
		{
			return false;
		}
		IDrawObject drawObject = closeShapeDrawingObjects.FirstOrDefault((IDrawObject x) => x.FamilyId == targetDrawingObject.FamilyId);
		if (drawObject == null)
		{
			return false;
		}
		IDrawObject drawObject2 = leadPointDrawingObjects.FirstOrDefault((IDrawObject x) => x.FamilyId == targetDrawingObject.FamilyId);
		if (drawObject2 != null)
		{
			drawObject.ShapeParam.IsLastCut = !drawObject2.ShapeParam.IsLastCut;
		}
		else
		{
			drawObject.ShapeParam.IsLastCut = true;
		}
		return true;
	}

	private static bool SetLastCutParameter(IDrawObject targetDrawingObject, List<IDrawObject> leadPointDrawingObjects, List<IDrawObject> closeShapeDrawingObjects, ref bool isLastCutRemoved)
	{
		if (targetDrawingObject == null)
		{
			return false;
		}
		if (leadPointDrawingObjects == null)
		{
			return false;
		}
		if (closeShapeDrawingObjects == null)
		{
			return false;
		}
		IDrawObject drawObject = closeShapeDrawingObjects.FirstOrDefault((IDrawObject x) => x.FamilyId == targetDrawingObject.FamilyId);
		if (drawObject == null)
		{
			return false;
		}
		isLastCutRemoved = false;
		IDrawObject drawObject2 = leadPointDrawingObjects.FirstOrDefault((IDrawObject x) => x.FamilyId == targetDrawingObject.FamilyId);
		if (drawObject2 != null)
		{
			if (drawObject2.ShapeParam.IsLastCut)
			{
				isLastCutRemoved = true;
			}
			drawObject.ShapeParam.IsLastCut = !drawObject2.ShapeParam.IsLastCut;
		}
		else
		{
			drawObject.ShapeParam.IsLastCut = true;
		}
		return true;
	}

	private static bool smethod_2(BevelCuttingType bevelCuttingType_0, IDrawObject idrawObject_0, CloseShapeTool closeShapeTool_0, List<LeadPoint> list_0, MultipleLastCutEdgeClickOrder multipleLastCutEdgeClickOrder_0)
	{
		if (list_0 == null)
		{
			return false;
		}
		if (idrawObject_0 == null)
		{
			return false;
		}
		if (closeShapeTool_0 == null)
		{
			return false;
		}
		LeadPoint leadPoint = null;
		for (int i = 0; i < list_0.Count; i++)
		{
			LeadPoint leadPoint2 = list_0[i];
			if (leadPoint2 != null && leadPoint2.DrawObjects.Exists((IDrawObject x) => x.FamilyId == idrawObject_0.FamilyId))
			{
				leadPoint = leadPoint2;
				break;
			}
		}
		IDrawObject drawObject = closeShapeTool_0.CloseShapeParam.DrawingObjects.FirstOrDefault((IDrawObject x) => x.FamilyId == idrawObject_0.FamilyId);
		if (drawObject == null)
		{
			return false;
		}
		if (bevelCuttingType_0 == BevelCuttingType.Side)
		{
			_ = drawObject.OperationMode.Mode;
		}
		drawObject.ShapeParam.IsLastCut = true;
		if (leadPoint != null)
		{
			IDrawObject drawObject2 = leadPoint.DrawObjects.FirstOrDefault((IDrawObject x) => x.FamilyId == idrawObject_0.FamilyId);
			if (drawObject2 != null)
			{
				drawObject.ShapeParam.IsLastCut = !drawObject2.ShapeParam.IsLastCut;
			}
		}
		multipleLastCutEdgeClickOrder_0 = UpdateMultipleLastCutEdgeClickOrder(multipleLastCutEdgeClickOrder_0, drawObject, bevelCuttingType_0);
		return true;
	}

	private static void SetExistingMultipleLastCutParameter(List<IDrawObject> existingLastCutEdges, List<IDrawObject> closeShapeDrawingObjects)
	{
		if (existingLastCutEdges == null || existingLastCutEdges.Count == 0 || closeShapeDrawingObjects == null || closeShapeDrawingObjects.Count == 0)
		{
			return;
		}
		for (int i = 0; i < existingLastCutEdges.Count; i++)
		{
			IDrawObject idrawObject_0 = existingLastCutEdges[i];
			if (idrawObject_0 != null)
			{
				IDrawObject drawObject = closeShapeDrawingObjects.FirstOrDefault((IDrawObject x) => x.FamilyId == idrawObject_0.FamilyId);
				if (drawObject != null)
				{
					drawObject.ShapeParam.IsLastCut = idrawObject_0.ShapeParam.IsLastCut;
				}
			}
		}
	}

	private static List<LastCutEdgeLeadPoint> smethod_3(LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint_0, BevelCuttingType bevelCuttingType_0, bool bool_0)
	{
		if (lastCutCloseShapeLeadPoint_0 != null && lastCutCloseShapeLeadPoint_0.LastCutEdgeLeadPoints != null)
		{
			return lastCutCloseShapeLeadPoint_0.LastCutEdgeLeadPoints.Where((LastCutEdgeLeadPoint lastCutEdgeLeadPoint_0) => lastCutEdgeLeadPoint_0.Type == bevelCuttingType_0 && lastCutEdgeLeadPoint_0.HasLastCut == bool_0).ToList();
		}
		return null;
	}

	[CompilerGenerated]
	private static bool smethod_4(LastCutEdgeLeadPoint lastCutEdgeLeadPoint_0)
	{
		if (lastCutEdgeLeadPoint_0.Type == BevelCuttingType.Side)
		{
			return lastCutEdgeLeadPoint_0.HasLastCut;
		}
		return false;
	}

	[CompilerGenerated]
	private static bool smethod_5(LastCutEdgeLeadPoint lastCutEdgeLeadPoint_0)
	{
		if (lastCutEdgeLeadPoint_0.Type == BevelCuttingType.Top)
		{
			return lastCutEdgeLeadPoint_0.HasLastCut;
		}
		return false;
	}

	[CompilerGenerated]
	private static bool smethod_6(LastCutEdgeLeadPoint lastCutEdgeLeadPoint_0)
	{
		if (lastCutEdgeLeadPoint_0.Type == BevelCuttingType.Bottom)
		{
			return lastCutEdgeLeadPoint_0.HasLastCut;
		}
		return false;
	}

	[CompilerGenerated]
	private static bool smethod_7(LastCutEdgeLeadPoint lastCutEdgeLeadPoint_0)
	{
		if (lastCutEdgeLeadPoint_0.Type == BevelCuttingType.Side)
		{
			return lastCutEdgeLeadPoint_0.HasLastCut;
		}
		return false;
	}

	[CompilerGenerated]
	private static bool smethod_8(LastCutEdgeLeadPoint lastCutEdgeLeadPoint_0)
	{
		if (lastCutEdgeLeadPoint_0.Type == BevelCuttingType.Top)
		{
			return lastCutEdgeLeadPoint_0.HasLastCut;
		}
		return false;
	}

	[CompilerGenerated]
	private static bool smethod_9(LastCutEdgeLeadPoint lastCutEdgeLeadPoint_0)
	{
		if (lastCutEdgeLeadPoint_0.Type == BevelCuttingType.Bottom)
		{
			return lastCutEdgeLeadPoint_0.HasLastCut;
		}
		return false;
	}

	[CompilerGenerated]
	private static bool smethod_10(IDrawObject idrawObject_0)
	{
		return idrawObject_0.ShapeParam.IsLastCut;
	}

	[CompilerGenerated]
	private static bool smethod_11(IDrawObject idrawObject_0)
	{
		return idrawObject_0.ShapeParam.IsLastCut;
	}

	[CompilerGenerated]
	private static bool smethod_12(List<IDrawObject> list_0)
	{
		if (list_0 != null)
		{
			return list_0.Count == 0;
		}
		return true;
	}

	[CompilerGenerated]
	private static bool smethod_13(List<IDrawObject> list_0)
	{
		if (list_0 != null)
		{
			return list_0.Count == 0;
		}
		return true;
	}

	[CompilerGenerated]
	private static bool smethod_14(LastCutEdgeLeadPoint lastCutEdgeLeadPoint_0)
	{
		return lastCutEdgeLeadPoint_0.HasLastCut;
	}

	[CompilerGenerated]
	private static bool smethod_15(LastCutEdgeLeadPoint lastCutEdgeLeadPoint_0)
	{
		return !lastCutEdgeLeadPoint_0.HasLastCut;
	}

	[CompilerGenerated]
	private static bool smethod_16(LastCutEdgeLeadPoint lastCutEdgeLeadPoint_0)
	{
		return lastCutEdgeLeadPoint_0.HasLastCut;
	}

	[CompilerGenerated]
	private static bool smethod_17(LastCutEdgeLeadPoint lastCutEdgeLeadPoint_0)
	{
		return !lastCutEdgeLeadPoint_0.HasLastCut;
	}

	[CompilerGenerated]
	private static bool smethod_18(IDrawObject idrawObject_0)
	{
		return idrawObject_0.ShapeParam.IsLastCut;
	}
}
