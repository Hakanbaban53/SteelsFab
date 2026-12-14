using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.WPFCanvas;

namespace SteelsCAM.CadCam.Command;

public class CommonCutLeadPatternRemoveCommand : BaseCommand
{
	[CompilerGenerated]
	private sealed class Class902
	{
		public CommonEnums.eOperationMode eOperationMode_0;

		public bool method_0(IDrawObject idrawObject_0)
		{
			if (idrawObject_0.ObjectType == CommonEnums.eShape.Line)
			{
				return idrawObject_0.OperationMode.Mode == eOperationMode_0;
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class Class903
	{
		public Guid guid_0;

		public CommonCutLeadPatternRemoveCommand commonCutLeadPatternRemoveCommand_0;

		public bool method_0(CommonCutLeadPatternSelectionHelper.LeadObjectDetail leadObjectDetail_0)
		{
			return leadObjectDetail_0.LeadGroupId == guid_0;
		}

		public bool method_1(CommonCutLeadPatternSelectionHelper.LeadObjectDetail leadObjectDetail_0)
		{
			return leadObjectDetail_0.LeadGroupId == guid_0;
		}
	}

	[CompilerGenerated]
	private sealed class Class904
	{
		public int int_0;

		public bool method_0(LeadPoint leadPoint_0)
		{
			return leadPoint_0.CamShape.CommoncutGroupId == int_0;
		}
	}

	[CompilerGenerated]
	private List<CAMShapeTool> list_0;

	[CompilerGenerated]
	private List<CloseShapeTool> list_1;

	[CompilerGenerated]
	private List<IDrawObject> list_2;

	[CompilerGenerated]
	private CommonCutLeadPatternSelectionHelper.CommonCutLeadDetail commonCutLeadDetail_0;

	[CompilerGenerated]
	private CloseShapeTool closeShapeTool_0;

	[CompilerGenerated]
	private bool bool_3;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_0;

	[CompilerGenerated]
	private static Func<IDrawObject, int> func_1;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_2;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_3;

	private List<CAMShapeTool> mCommonCutShape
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

	private List<CloseShapeTool> mCommonCutOuterCloseShapes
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

	private List<IDrawObject> mAllDrawingObjects
	{
		[CompilerGenerated]
		get
		{
			return list_2;
		}
		[CompilerGenerated]
		set
		{
			list_2 = value;
		}
	}

	private CommonCutLeadPatternSelectionHelper.CommonCutLeadDetail mCommonCutLeadDetail
	{
		[CompilerGenerated]
		get
		{
			return commonCutLeadDetail_0;
		}
		[CompilerGenerated]
		set
		{
			commonCutLeadDetail_0 = value;
		}
	}

	private CloseShapeTool mCommonCutOuterCloseShape
	{
		[CompilerGenerated]
		get
		{
			return closeShapeTool_0;
		}
		[CompilerGenerated]
		set
		{
			closeShapeTool_0 = value;
		}
	}

	private bool mRemoveAllPattern
	{
		[CompilerGenerated]
		get
		{
			return bool_3;
		}
		[CompilerGenerated]
		set
		{
			bool_3 = value;
		}
	}

	public CommonCutLeadPatternRemoveCommand(bool bool_4)
	{
		mRemoveAllPattern = bool_4;
	}

	public override void Execute()
	{
		if (!CanExecute() || !method_0())
		{
			return;
		}
		if (!mRemoveAllPattern)
		{
			if (method_1() && method_5())
			{
				ShowCommandStatus(CommandEnums.CommandStatusExtended.Step1);
				method_3();
			}
		}
		else
		{
			GuideTool.RemoveGuideFromCanvas(CurrentCanvas, CommonEnums.eShape.CommonCutLeadGuide);
			CommonCutLeadPatternSelectionHelper.DeleteCommonCutPattern(CurrentCanvas, CurrentCanvas.DataModel.SelectedObjects.OfType<CAMShapeTool>().ToList());
			CurrentCanvas.DataModel.RemoveSelectedObjects();
		}
	}

	public override void Execute(UnitPoint mousePoint, List<IDrawObject> hitList, CommandEnums.CommandSenderType commandSenderType)
	{
		if (CanExecute())
		{
			if (commandSenderType == CommandEnums.CommandSenderType.MouseUp && CurrentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step1 && hitList != null && hitList.Count != 0)
			{
				method_7(mousePoint);
			}
		}
	}

	public override void ShowCommandStatus()
	{
		string string_ = string.Empty;
		string statusBarMessage = CurrentCanvas.GetStatusBarMessage("DELETE_PATTERN");
		CommandEnums.CommandStatusExtended currentCommandStatusExtended = CurrentCommandStatusExtended;
		if (currentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step1)
		{
			string_ = CurrentCanvas.GetStatusBarMessage("CLICK_ON_PATTERN_TO_DELETE");
		}
		CurrentCanvas.SetStatusBarMessage(statusBarMessage, string_);
	}

	private bool method_0()
	{
		return CurrentCanvas.DataModel.SelectedCount > 0;
	}

	private bool method_1()
	{
		if (CurrentCanvas.DataModel.SelectedObjects.Any((IDrawObject idrawObject_0) => (idrawObject_0 as CAMShapeTool).CommoncutGroupId == CommonConstants.DefaultCommonCutGroupId))
		{
			return false;
		}
		if (CommonCutLeadPatternSelectionHelper.CommonCutLeadDetailList != null && CommonCutLeadPatternSelectionHelper.CommonCutLeadDetailList.Count != 0)
		{
			if (CurrentCanvas.DataModel.SelectedObjects.Select((IDrawObject idrawObject_0) => (idrawObject_0 as CAMShapeTool).CommoncutGroupId).Distinct().ToList()
				.Count > 1)
			{
				return false;
			}
			mCommonCutShape = new List<CAMShapeTool>();
			foreach (IDrawObject selectedObject in CurrentCanvas.DataModel.SelectedObjects)
			{
				CAMShapeTool cAMShapeTool = selectedObject as CAMShapeTool;
				if (cAMShapeTool.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId)
				{
					mCommonCutShape.Add(cAMShapeTool);
					continue;
				}
				mCommonCutShape.Clear();
				return false;
			}
			mAllDrawingObjects = method_2(CommonEnums.eOperationMode.CommoncutIgnore);
			CurrentCanvas.DataModel.RemoveSelectedObjects();
			return true;
		}
		return false;
	}

	private List<IDrawObject> method_2(CommonEnums.eOperationMode eOperationMode_0)
	{
		if (mCommonCutShape == null)
		{
			return null;
		}
		List<IDrawObject> list = new List<IDrawObject>();
		foreach (CAMShapeTool item in mCommonCutShape)
		{
			list.AddRange(item.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects);
			list.RemoveAll((IDrawObject idrawObject_0) => idrawObject_0.ObjectType == CommonEnums.eShape.Line && idrawObject_0.OperationMode.Mode == eOperationMode_0);
		}
		return list;
	}

	private bool method_3()
	{
		if (CommonCutLeadPatternSelectionHelper.CommonCutLeadDetailList != null && CommonCutLeadPatternSelectionHelper.CommonCutLeadDetailList.Count != 0)
		{
			mCommonCutLeadDetail = CommonCutLeadPatternSelectionHelper.CommonCutLeadDetailList.Where((CommonCutLeadPatternSelectionHelper.CommonCutLeadDetail commonCutLeadDetail_1) => commonCutLeadDetail_1.CommonCutGroupId == mCommonCutShape.First().CommoncutGroupId).FirstOrDefault();
			if (mCommonCutLeadDetail == null)
			{
				return false;
			}
			return true;
		}
		return false;
	}

	[Obsolete]
	private bool method_4()
	{
		if (mCommonCutShape == null)
		{
			return false;
		}
		List<IDrawObject> list = new List<IDrawObject>();
		foreach (CAMShapeTool item in mCommonCutShape)
		{
			List<IDrawObject> list2 = item.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.Where((IDrawObject idrawObject_0) => (idrawObject_0.OperationMode.Mode != CommonEnums.eOperationMode.CommonCutConsider && idrawObject_0.OperationMode.Mode != CommonEnums.eOperationMode.CommoncutIgnore) || idrawObject_0.ShapeParam.IsGenerated).ToList();
			if (list2 != null)
			{
				list.AddRange(list2);
			}
		}
		if (list.Count == 0)
		{
			return false;
		}
		List<CloseShapeTool> list3 = CloseShapeTool.GetClosedShape(list, CommonConstants.ConnectionTolerance, bool_0: false, bool_1: false).ToList();
		if (list3 != null && list3.Count != 0)
		{
			IOrderedEnumerable<CloseShapeTool> source = list3.OrderByDescending((CloseShapeTool closeShapeTool_1) => closeShapeTool_1.BoundingArea);
			mCommonCutOuterCloseShape = source.FirstOrDefault();
			if (mCommonCutOuterCloseShape == null)
			{
				return false;
			}
			return true;
		}
		return false;
	}

	private bool method_5()
	{
		if (mCommonCutShape == null)
		{
			return false;
		}
		if (mCommonCutOuterCloseShapes == null)
		{
			mCommonCutOuterCloseShapes = new List<CloseShapeTool>();
		}
		else
		{
			mCommonCutOuterCloseShapes.Clear();
		}
		foreach (CAMShapeTool item in mCommonCutShape)
		{
			mCommonCutOuterCloseShapes.Add(item.CAMShapeParam.ClosedShapeOuterLayer);
		}
		if (mCommonCutOuterCloseShapes != null && mCommonCutOuterCloseShapes.Count != 0)
		{
			return true;
		}
		return false;
	}

	private bool method_6(UnitPoint unitPoint_1)
	{
		if (mCommonCutOuterCloseShapes != null && mCommonCutOuterCloseShapes.Count != 0)
		{
			foreach (CloseShapeTool mCommonCutOuterCloseShape in mCommonCutOuterCloseShapes)
			{
				if (mCommonCutOuterCloseShape.IsPointInside(unitPoint_1))
				{
					return true;
				}
			}
			return false;
		}
		return false;
	}

	private bool method_7(UnitPoint unitPoint_1)
	{
		if (CurrentCanvas == null)
		{
			return false;
		}
		if (mCommonCutLeadDetail == null)
		{
			return false;
		}
		if (mAllDrawingObjects != null && mAllDrawingObjects.Count != 0)
		{
			if (mCommonCutOuterCloseShapes != null && mCommonCutOuterCloseShapes.Count != 0)
			{
				if (!method_6(unitPoint_1))
				{
					return false;
				}
				Guid guid_0 = Guid.Empty;
				foreach (CommonCutLeadPatternSelectionHelper.LeadObjectDetail leadObject in mCommonCutLeadDetail.LeadObjects)
				{
					if (leadObject.LeadObject.PointInObject(CurrentCanvas, unitPoint_1))
					{
						guid_0 = leadObject.LeadGroupId;
						break;
					}
				}
				if (guid_0 == Guid.Empty)
				{
					return false;
				}
				List<CommonCutLeadPatternSelectionHelper.LeadObjectDetail> source = mCommonCutLeadDetail.LeadObjects.Where((CommonCutLeadPatternSelectionHelper.LeadObjectDetail leadObjectDetail_0) => leadObjectDetail_0.LeadGroupId == guid_0).ToList();
				foreach (CommonCutLeadPatternSelectionHelper.LeadObjectDetail item in source.ToList())
				{
					GuideTool.RemoveGuideFromCanvas(CurrentCanvas, item.LeadDirectionGuideArrow);
				}
				CommonCutLeadPatternSelectionHelper.CommonCutLeadDetailList.Where((CommonCutLeadPatternSelectionHelper.CommonCutLeadDetail commonCutLeadDetail_1) => commonCutLeadDetail_1.CommonCutGroupId == mCommonCutLeadDetail.CommonCutGroupId).FirstOrDefault().LeadObjects.RemoveAll((CommonCutLeadPatternSelectionHelper.LeadObjectDetail leadObjectDetail_0) => leadObjectDetail_0.LeadGroupId == guid_0);
				foreach (CommonCutLeadPatternSelectionHelper.CommonCutLeadDetail item2 in CommonCutLeadPatternSelectionHelper.CommonCutLeadDetailList.ToList())
				{
					if (item2.LeadObjects.Count == 0)
					{
						CommonCutLeadPatternSelectionHelper.CommonCutLeadDetailList.Remove(item2);
					}
				}
				return true;
			}
			return false;
		}
		return false;
	}

	[Obsolete]
	private bool method_8(UnitPoint unitPoint_1, int int_0)
	{
		if (CurrentCanvas == null)
		{
			return false;
		}
		WPFCamCanvas wPFCamCanvas = CurrentCanvas as WPFCamCanvas;
		if (wPFCamCanvas.ToolPath.Count == 0)
		{
			return true;
		}
		LeadPoint leadPoint = wPFCamCanvas.ToolPath.Where((LeadPoint leadPoint_0) => leadPoint_0.CamShape.CommoncutGroupId == int_0).FirstOrDefault();
		if (leadPoint == null)
		{
			return false;
		}
		if (leadPoint is AutoOrderedCommonCutCloseShapeLeadPoint)
		{
			foreach (AutoOrderedCommonCutLeadPoint item in (leadPoint as AutoOrderedCommonCutCloseShapeLeadPoint).AutoOrderedCommonCutLeadPoints.ToList())
			{
				bool flag = false;
				foreach (IDrawObject drawObject in item.DrawObjects)
				{
					if (drawObject.PointInObject(CurrentCanvas, unitPoint_1))
					{
						flag = true;
						break;
					}
				}
				if (flag)
				{
					(leadPoint as AutoOrderedCommonCutCloseShapeLeadPoint).AutoOrderedCommonCutLeadPoints.Remove(item);
				}
			}
		}
		return true;
	}

	[CompilerGenerated]
	private static bool smethod_0(IDrawObject idrawObject_0)
	{
		return (idrawObject_0 as CAMShapeTool).CommoncutGroupId == CommonConstants.DefaultCommonCutGroupId;
	}

	[CompilerGenerated]
	private static int smethod_1(IDrawObject idrawObject_0)
	{
		return (idrawObject_0 as CAMShapeTool).CommoncutGroupId;
	}

	[CompilerGenerated]
	private bool method_9(CommonCutLeadPatternSelectionHelper.CommonCutLeadDetail commonCutLeadDetail_1)
	{
		return commonCutLeadDetail_1.CommonCutGroupId == mCommonCutShape.First().CommoncutGroupId;
	}

	[CompilerGenerated]
	private static bool smethod_2(IDrawObject idrawObject_0)
	{
		if (idrawObject_0.OperationMode.Mode != CommonEnums.eOperationMode.CommonCutConsider && idrawObject_0.OperationMode.Mode != CommonEnums.eOperationMode.CommoncutIgnore)
		{
			return true;
		}
		return idrawObject_0.ShapeParam.IsGenerated;
	}

	[CompilerGenerated]
	private static double smethod_3(CloseShapeTool closeShapeTool_1)
	{
		return closeShapeTool_1.BoundingArea;
	}

	[CompilerGenerated]
	private bool method_10(CommonCutLeadPatternSelectionHelper.CommonCutLeadDetail commonCutLeadDetail_1)
	{
		return commonCutLeadDetail_1.CommonCutGroupId == mCommonCutLeadDetail.CommonCutGroupId;
	}
}
