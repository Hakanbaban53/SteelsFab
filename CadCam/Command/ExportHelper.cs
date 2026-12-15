using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.WPFCanvas;
using MessageBoxButtons = SteelsCAM.CadCam.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsCAM.CadCam.CommonEnums.MessageBoxIcon;
using MessageBoxResult = SteelsCAM.CadCam.CommonEnums.MessageBoxResult;

namespace SteelsCAM.CadCam.Command;

public class ExportHelper
{
	[CompilerGenerated]
	private sealed class Class2056
	{
		private sealed class Class2057
		{
			public Class2056 class2056_0;

			public string string_0;

			public bool method_0(LeadPoint leadPoint_0)
			{
				return leadPoint_0.OriginalDrawObject.Id.Equals(string_0, StringComparison.InvariantCultureIgnoreCase);
			}
		}

		public CAMShapeTool shape;

		public List<LeadPoint> list_0;

		public bool method_0(LeadPoint leadPoint_0)
		{
			if (leadPoint_0.CamShape != null)
			{
				return leadPoint_0.CamShape.UniqueID.Equals(shape.UniqueID, StringComparison.InvariantCultureIgnoreCase);
			}
			return false;
		}

		public bool method_1(string string_0)
		{
			return Enumerable.Count(list_0, (LeadPoint leadPoint_0) => leadPoint_0.OriginalDrawObject.Id.Equals(string_0, StringComparison.InvariantCultureIgnoreCase)) == 0;
		}
	}

	[CompilerGenerated]
	private sealed class Class2058
	{
		public CAMShapeTool camshapeTool_0;

		public bool method_0(LeadPoint leadPoint_0)
		{
			if (leadPoint_0.CamShape != null)
			{
				return leadPoint_0.CamShape.UniqueID.Equals(camshapeTool_0.UniqueID, StringComparison.InvariantCultureIgnoreCase);
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class Class2059
	{
		private sealed class Class2060
		{
			public Class2059 class2059_0;

			public Class2058 class2058_0;

			public string string_0;

			public bool method_0(LeadPoint leadPoint_0)
			{
				if (leadPoint_0 is LastCutCloseShapeLeadPoint)
				{
					LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint = leadPoint_0 as LastCutCloseShapeLeadPoint;
					return lastCutCloseShapeLeadPoint.LastCutEdgeLeadPoints.Any((LastCutEdgeLeadPoint lastCutEdgeLeadPoint_0) => lastCutEdgeLeadPoint_0.OriginalDrawObject.Id.Equals(string_0, StringComparison.InvariantCultureIgnoreCase));
				}
				return leadPoint_0.OriginalDrawObject.Id.Equals(string_0, StringComparison.InvariantCultureIgnoreCase);
			}

			public bool method_1(LastCutEdgeLeadPoint lastCutEdgeLeadPoint_0)
			{
				return lastCutEdgeLeadPoint_0.OriginalDrawObject.Id.Equals(string_0, StringComparison.InvariantCultureIgnoreCase);
			}
		}

		public Class2058 class2058_0;

		public List<LeadPoint> list_0;

		public int int_0;

		public List<string> list_1;

		public void method_0(CloseShapeTool closeShapeTool_0)
		{
			int_0++;
			list_1.Add(closeShapeTool_0.Id);
		}

		public void method_1(CloseShapeTool closeShapeTool_0)
		{
			int_0++;
			list_1.Add(closeShapeTool_0.Id);
		}

		public bool method_2(string string_0)
		{
			Class2058 class2058_0 = this.class2058_0;
			return Enumerable.Count(list_0, (LeadPoint leadPoint_0) =>
			{
				if (leadPoint_0 is LastCutCloseShapeLeadPoint)
				{
					LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint = leadPoint_0 as LastCutCloseShapeLeadPoint;
					return lastCutCloseShapeLeadPoint.LastCutEdgeLeadPoints.Any((LastCutEdgeLeadPoint lastCutEdgeLeadPoint_0) => lastCutEdgeLeadPoint_0.OriginalDrawObject.Id.Equals(string_0, StringComparison.InvariantCultureIgnoreCase));
				}
				return leadPoint_0.OriginalDrawObject.Id.Equals(string_0, StringComparison.InvariantCultureIgnoreCase);
			}) == 0;
		}
	}

	[CompilerGenerated]
	private sealed class Class2061
	{
		public CAMShapeTool camshapeTool_0;

		public bool method_0(LeadPoint leadPoint_0)
		{
			if (leadPoint_0.CamShape != null)
			{
				return leadPoint_0.CamShape.UniqueID.Equals(camshapeTool_0.UniqueID, StringComparison.InvariantCultureIgnoreCase);
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class Class2062
	{
		private sealed class Class2063
		{
			public Class2062 class2062_0;

			public Class2061 class2061_0;

			public string string_0;

			public bool method_0(LeadPoint leadPoint_0)
			{
				if (leadPoint_0 is LastCutCloseShapeLeadPoint)
				{
					LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint = leadPoint_0 as LastCutCloseShapeLeadPoint;
					return lastCutCloseShapeLeadPoint.LastCutEdgeLeadPoints.Any((LastCutEdgeLeadPoint lastCutEdgeLeadPoint_0) => lastCutEdgeLeadPoint_0.OriginalDrawObject.Id.Equals(string_0, StringComparison.InvariantCultureIgnoreCase));
				}
				return leadPoint_0.OriginalDrawObject.Id.Equals(string_0, StringComparison.InvariantCultureIgnoreCase);
			}

			public bool method_1(LastCutEdgeLeadPoint lastCutEdgeLeadPoint_0)
			{
				return lastCutEdgeLeadPoint_0.OriginalDrawObject.Id.Equals(string_0, StringComparison.InvariantCultureIgnoreCase);
			}
		}

		public Class2061 class2061_0;

		public List<LeadPoint> list_0;

		public int int_0;

		public List<string> list_1;

		public void method_0(CloseShapeTool closeShapeTool_0)
		{
			int_0++;
			list_1.Add(closeShapeTool_0.Id);
		}

		public void method_1(CloseShapeTool closeShapeTool_0)
		{
			int_0++;
			list_1.Add(closeShapeTool_0.Id);
		}

		public bool method_2(string string_0)
		{
			Class2061 class2061_0 = this.class2061_0;
			return Enumerable.Count(list_0, (LeadPoint leadPoint_0) =>
			{
				if (leadPoint_0 is LastCutCloseShapeLeadPoint)
				{
					LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint = leadPoint_0 as LastCutCloseShapeLeadPoint;
					return lastCutCloseShapeLeadPoint.LastCutEdgeLeadPoints.Any((LastCutEdgeLeadPoint lastCutEdgeLeadPoint_0) => lastCutEdgeLeadPoint_0.OriginalDrawObject.Id.Equals(string_0, StringComparison.InvariantCultureIgnoreCase));
				}
				return leadPoint_0.OriginalDrawObject.Id.Equals(string_0, StringComparison.InvariantCultureIgnoreCase);
			}) == 0;
		}
	}

	[CompilerGenerated]
	private sealed class Class2064
	{
		public CAMShapeTool camshapeTool_0;

		public bool method_0(LeadPoint leadPoint_0)
		{
			if (leadPoint_0.CamShape != null)
			{
				return leadPoint_0.CamShape.UniqueID.Equals(camshapeTool_0.UniqueID, StringComparison.InvariantCultureIgnoreCase);
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class Class2065
	{
		public CAMShapeTool camshapeTool_0;

		public bool method_0(CAMShapeTool camshapeTool_1)
		{
			return camshapeTool_1.CommoncutGroupId == camshapeTool_0.CommoncutGroupId;
		}
	}

	[CompilerGenerated]
	private static Func<CloseShapeTool, string> func_0;

	[CompilerGenerated]
	private static Func<CloseShapeTool, string> func_1;

	[CompilerGenerated]
	private static Func<CloseShapeTool, string> func_2;

	[CompilerGenerated]
	private static Func<LeadPoint, bool> func_3;

	[CompilerGenerated]
	private static Func<CAMShapeTool, bool> func_4;

	[CompilerGenerated]
	private static Func<CAMShapeTool, bool> func_5;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_6;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_7;

	[CompilerGenerated]
	private static Func<LeadPoint, bool> func_8;

	[CompilerGenerated]
	private static Func<LeadPoint, bool> func_9;

	[CompilerGenerated]
	private static Func<LeadPoint, bool> func_10;

	public static bool IsValidToExportOld(WPFCamCanvas wpfcamCanvas_0)
	{
		bool flag = false;
		foreach (CAMShapeTool item in wpfcamCanvas_0.DataModel.ActiveDrawingObjects.OfType<CAMShapeTool>())
		{
			CAMShapeTool shape = item;
			List<LeadPoint> list_0 = wpfcamCanvas_0.ToolPath.FindAll((LeadPoint leadPoint_0) => leadPoint_0.CamShape != null && leadPoint_0.CamShape.UniqueID.Equals(shape.UniqueID, StringComparison.InvariantCultureIgnoreCase));
			int num = item.CAMShapeParam.ClosedShapeInnerObjects.Count + 1 + item.CAMShapeParam.MarkingShapes.Count + item.CAMShapeParam.OpenShapes.Count + item.CAMShapeParam.CommonCutObjects.Count;
			if (num == list_0.Count || (item.CAMShapeParam.CommonCutObjects.Count == 1 && Math.Abs(num - list_0.Count) == 1))
			{
				List<string> list = item.CAMShapeParam.ClosedShapeInnerObjects.Select((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.Id).Union(item.CAMShapeParam.OpenShapes.Select((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.Id)).Union(item.CAMShapeParam.MarkingShapes.Select((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.Id))
					.ToList();
				if (item.CAMShapeParam.CommonCutObjects.Count != 1)
				{
					list.Add(item.CAMShapeParam.ClosedShapeOuterLayer.Id);
				}
				if (list.Any((string string_0) => Enumerable.Count(list_0, (LeadPoint leadPoint_0) => leadPoint_0.OriginalDrawObject.Id.Equals(string_0, StringComparison.InvariantCultureIgnoreCase)) == 0))
				{
					flag = true;
					break;
				}
				continue;
			}
			flag = true;
			break;
		}
		if (flag)
		{
			MessageBoxResult dialogResult = Common.ShowMessage(CommonFunction.GetUIMessage("SOME_CONTOURS_HAVE_NOT_BEEN_CUT"), CommonFunction.GetUIMessage("Warning"), MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
			return dialogResult == MessageBoxResult.Yes;
		}
		return true;
	}

	public static bool IsValidToExport(WPFCamCanvas wpfcamCanvas_0)
	{
		bool flag = false;
		ToolPath toolPath = wpfcamCanvas_0.ToolPath;
		List<LeadPoint> list = toolPath.Where((LeadPoint leadPoint_0) => !(leadPoint_0 is OriginLeadPoint) && !(leadPoint_0 is AutoOrderedCommonCutCloseShapeLeadPoint)).ToList();
		List<CAMShapeTool> source = wpfcamCanvas_0.DataModel.ActiveDrawingObjects.OfType<CAMShapeTool>().ToList();
		List<CAMShapeTool> list2 = source.Where((CAMShapeTool cAMShapeTool) => cAMShapeTool.CommoncutGroupId == CommonConstants.DefaultCommonCutGroupId).ToList();
		List<CAMShapeTool> list3 = source.Where((CAMShapeTool cAMShapeTool) => cAMShapeTool.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId).ToList();
		if (list != null && list.Count > 0)
		{
			using List<CAMShapeTool>.Enumerator enumerator = list2.GetEnumerator();
			while (enumerator.MoveNext())
			{
				Predicate<LeadPoint> predicate = null;
				CAMShapeTool camshapeTool_0 = enumerator.Current;
				predicate = (LeadPoint leadPoint_0) => leadPoint_0.CamShape != null && leadPoint_0.CamShape.UniqueID.Equals(camshapeTool_0.UniqueID, StringComparison.InvariantCultureIgnoreCase);
				List<LeadPoint> list_0 = list.FindAll(predicate);
				int int_0 = 0;
				List<string> list_1 = new List<string>();
				CloseShapeTool closedShapeOuterLayer = camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer;
				bool flag2 = LeadHelper.smethod_43(closedShapeOuterLayer);
				bool flag3 = LeadPoint.smethod_3(closedShapeOuterLayer);
				if (flag2)
				{
					bool flag4 = true;
					if (closedShapeOuterLayer.CloseShapeParam.DrawingObjects.Any((IDrawObject idrawObject_0) => idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.CommonCutConsider || idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.CommoncutIgnore))
					{
						flag4 = closedShapeOuterLayer.CloseShapeParam.DrawingObjects.Any((IDrawObject idrawObject_0) => idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.CommonCutConsider);
					}
					if (flag4)
					{
						int_0++;
						list_1.Add(closedShapeOuterLayer.Id);
					}
				}
				bool flag5 = true;
				bool flag6 = true;
				if (flag3 && BevelShapeHelper.IsBevelAppliedOnEdges(closedShapeOuterLayer))
				{
					if (closedShapeOuterLayer.TopBevelCloseShape != null)
					{
						bool flag7 = false;
						foreach (IDrawObject drawingObject in closedShapeOuterLayer.CloseShapeParam.DrawingObjects)
						{
							if (drawingObject.ShapeParam.Bevel != null && !LeadPoint.IsSideAndBevelTransitionApplicable(drawingObject, BevelCuttingType.Top))
							{
								flag7 = true;
								break;
							}
						}
						if (!flag7)
						{
							flag5 = false;
						}
					}
					if (closedShapeOuterLayer.BottomBevelCloseShape != null)
					{
						bool flag8 = false;
						foreach (IDrawObject drawingObject2 in closedShapeOuterLayer.CloseShapeParam.DrawingObjects)
						{
							if (drawingObject2.ShapeParam.Bevel != null && !LeadPoint.IsSideAndBevelTransitionApplicable(drawingObject2, BevelCuttingType.Bottom))
							{
								flag8 = true;
								break;
							}
						}
						if (!flag8)
						{
							flag6 = false;
						}
					}
				}
				if (closedShapeOuterLayer.TopBevelCloseShape != null && flag5)
				{
					int_0++;
					list_1.Add(closedShapeOuterLayer.TopBevelCloseShape.Id);
				}
				if (closedShapeOuterLayer.BottomBevelCloseShape != null && flag6)
				{
					int_0++;
					list_1.Add(closedShapeOuterLayer.BottomBevelCloseShape.Id);
				}
				List<CloseShapeTool> closedShapeInnerObjects = camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects;
				foreach (CloseShapeTool item in closedShapeInnerObjects)
				{
					if (flag2 = LeadHelper.smethod_43(item))
					{
						int_0++;
						list_1.Add(item.Id);
					}
					if (item.TopBevelCloseShape != null)
					{
						int_0++;
						list_1.Add(item.TopBevelCloseShape.Id);
					}
					if (item.BottomBevelCloseShape != null)
					{
						int_0++;
						list_1.Add(item.BottomBevelCloseShape.Id);
					}
				}
				camshapeTool_0.CAMShapeParam.MarkingShapes.ForEach((CloseShapeTool closeShapeTool_0) =>
				{
					int_0++;
					list_1.Add(closeShapeTool_0.Id);
				});
				camshapeTool_0.CAMShapeParam.OpenShapes.ForEach((CloseShapeTool closeShapeTool_0) =>
				{
					int_0++;
					list_1.Add(closeShapeTool_0.Id);
				});
				if (list_1.Any((string string_0) => Enumerable.Count(list_0, (LeadPoint leadPoint_0) =>
				{
					if (leadPoint_0 is LastCutCloseShapeLeadPoint)
					{
						LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint = leadPoint_0 as LastCutCloseShapeLeadPoint;
						return lastCutCloseShapeLeadPoint.LastCutEdgeLeadPoints.Any((LastCutEdgeLeadPoint lastCutEdgeLeadPoint_0) => lastCutEdgeLeadPoint_0.OriginalDrawObject.Id.Equals(string_0, StringComparison.InvariantCultureIgnoreCase));
					}
					return leadPoint_0.OriginalDrawObject.Id.Equals(string_0, StringComparison.InvariantCultureIgnoreCase);
				}) == 0))
				{
					flag = true;
					break;
				}
			}
		}
		if (!flag && list3 != null && list3.Count > 0)
		{
			if (list != null && list.Count > 0)
			{
				using List<CAMShapeTool>.Enumerator enumerator5 = list3.GetEnumerator();
				while (enumerator5.MoveNext())
				{
					Predicate<LeadPoint> predicate2 = null;
					CAMShapeTool camshapeTool_1 = enumerator5.Current;
					predicate2 = (LeadPoint leadPoint_0) => leadPoint_0.CamShape != null && leadPoint_0.CamShape.UniqueID.Equals(camshapeTool_1.UniqueID, StringComparison.InvariantCultureIgnoreCase);
					List<LeadPoint> list_2 = list.FindAll(predicate2);
					int int_1 = 0;
					List<string> list_3 = new List<string>();
					List<CloseShapeTool> closedShapeInnerObjects2 = camshapeTool_1.CAMShapeParam.ClosedShapeInnerObjects;
					foreach (CloseShapeTool item2 in closedShapeInnerObjects2)
					{
						if (LeadHelper.smethod_43(item2))
						{
							int_1++;
							list_3.Add(item2.Id);
						}
						if (item2.TopBevelCloseShape != null)
						{
							int_1++;
							list_3.Add(item2.TopBevelCloseShape.Id);
						}
						if (item2.BottomBevelCloseShape != null)
						{
							int_1++;
							list_3.Add(item2.BottomBevelCloseShape.Id);
						}
					}
					camshapeTool_1.CAMShapeParam.MarkingShapes.ForEach((CloseShapeTool closeShapeTool_0) =>
					{
						int_1++;
						list_3.Add(closeShapeTool_0.Id);
					});
					camshapeTool_1.CAMShapeParam.OpenShapes.ForEach((CloseShapeTool closeShapeTool_0) =>
					{
						int_1++;
						list_3.Add(closeShapeTool_0.Id);
					});
					if (list_3.Any((string string_0) => Enumerable.Count(list_2, (LeadPoint leadPoint_0) =>
					{
						if (leadPoint_0 is LastCutCloseShapeLeadPoint)
						{
							LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint = leadPoint_0 as LastCutCloseShapeLeadPoint;
							return lastCutCloseShapeLeadPoint.LastCutEdgeLeadPoints.Any((LastCutEdgeLeadPoint lastCutEdgeLeadPoint_0) => lastCutEdgeLeadPoint_0.OriginalDrawObject.Id.Equals(string_0, StringComparison.InvariantCultureIgnoreCase));
						}
						return leadPoint_0.OriginalDrawObject.Id.Equals(string_0, StringComparison.InvariantCultureIgnoreCase);
					}) == 0))
					{
						flag = true;
						break;
					}
				}
			}
			if (!flag)
			{
				List<LeadPoint> list4 = toolPath.Where((LeadPoint leadPoint_0) => leadPoint_0 is AutoOrderedCommonCutCloseShapeLeadPoint).ToList();
				if (list4 != null && list4.Count > 0)
				{
					List<LeadPoint> list5 = list4.Where((LeadPoint leadPoint_0) => (leadPoint_0 as AutoOrderedCommonCutCloseShapeLeadPoint).IsSliceCut).ToList();
					List<LeadPoint> list6 = list4.Where((LeadPoint leadPoint_0) => !(leadPoint_0 as AutoOrderedCommonCutCloseShapeLeadPoint).IsSliceCut).ToList();
					if (list6 != null && list6.Count > 0)
					{
						using List<CAMShapeTool>.Enumerator enumerator7 = list3.ToList().GetEnumerator();
						while (enumerator7.MoveNext())
						{
							Func<LeadPoint, bool> func = null;
							CAMShapeTool camshapeTool_2 = enumerator7.Current;
							func = (LeadPoint leadPoint_0) => leadPoint_0.CamShape != null && leadPoint_0.CamShape.UniqueID.Equals(camshapeTool_2.UniqueID, StringComparison.InvariantCultureIgnoreCase);
							LeadPoint leadPoint = list6.FirstOrDefault(func);
							if (leadPoint != null)
							{
								CloseShapeTool closedShapeOuterLayer2 = camshapeTool_2.CAMShapeParam.ClosedShapeOuterLayer;
								if (!leadPoint.OriginalDrawObject.Id.Equals(closedShapeOuterLayer2.Id, StringComparison.InvariantCultureIgnoreCase))
								{
									flag = true;
									break;
								}
								list3.Remove(camshapeTool_2);
							}
						}
					}
					if (!flag && list5 != null && list5.Count > 0)
					{
						foreach (LeadPoint item3 in list5)
						{
							CAMShapeTool camshapeTool_3 = item3.CamShape;
							if (camshapeTool_3 != null)
							{
								list3.RemoveAll((CAMShapeTool cAMShapeTool) => cAMShapeTool.CommoncutGroupId == camshapeTool_3.CommoncutGroupId);
							}
						}
						if (list3.Count > 0)
						{
							flag = true;
						}
					}
				}
			}
		}
		if (flag)
		{
			MessageBoxResult dialogResult = Common.ShowMessage(CommonFunction.GetUIMessage("SOME_CONTOURS_HAVE_NOT_BEEN_CUT"), CommonFunction.GetUIMessage("Warning"), MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
			return dialogResult == MessageBoxResult.Yes;
		}
		return true;
	}

	[CompilerGenerated]
	private static string smethod_0(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.Id;
	}

	[CompilerGenerated]
	private static string smethod_1(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.Id;
	}

	[CompilerGenerated]
	private static string smethod_2(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.Id;
	}

	[CompilerGenerated]
	private static bool smethod_3(LeadPoint leadPoint_0)
	{
		if (!(leadPoint_0 is OriginLeadPoint))
		{
			return !(leadPoint_0 is AutoOrderedCommonCutCloseShapeLeadPoint);
		}
		return false;
	}

	[CompilerGenerated]
	private static bool smethod_4(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.CommoncutGroupId == CommonConstants.DefaultCommonCutGroupId;
	}

	[CompilerGenerated]
	private static bool smethod_5(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId;
	}

	[CompilerGenerated]
	private static bool smethod_6(IDrawObject idrawObject_0)
	{
		if (idrawObject_0.OperationMode.Mode != CommonEnums.eOperationMode.CommonCutConsider)
		{
			return idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.CommoncutIgnore;
		}
		return true;
	}

	[CompilerGenerated]
	private static bool smethod_7(IDrawObject idrawObject_0)
	{
		return idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.CommonCutConsider;
	}

	[CompilerGenerated]
	private static bool smethod_8(LeadPoint leadPoint_0)
	{
		return leadPoint_0 is AutoOrderedCommonCutCloseShapeLeadPoint;
	}

	[CompilerGenerated]
	private static bool smethod_9(LeadPoint leadPoint_0)
	{
		return (leadPoint_0 as AutoOrderedCommonCutCloseShapeLeadPoint).IsSliceCut;
	}

	[CompilerGenerated]
	private static bool smethod_10(LeadPoint leadPoint_0)
	{
		return !(leadPoint_0 as AutoOrderedCommonCutCloseShapeLeadPoint).IsSliceCut;
	}
}
