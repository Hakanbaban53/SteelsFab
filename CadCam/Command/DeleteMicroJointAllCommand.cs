using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.UndoRedo;
using SteelsCAM.CadCam.WPFCanvas;
using MessageBoxButtons = SteelsCAM.CadCam.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsCAM.CadCam.CommonEnums.MessageBoxIcon;

namespace SteelsCAM.CadCam.Command;

public class DeleteMicroJointAllCommand : BaseCommand
{
	[CompilerGenerated]
	private sealed class Class1131
	{
		public CloseShapeTool closeShapeTool_0;

		public bool method_0(IDrawObject idrawObject_0)
		{
			return MicroJointHelper.IsMicroJointUsedForBevel(idrawObject_0, closeShapeTool_0.IsOuterShape);
		}

		public bool method_1(IDrawObject idrawObject_0)
		{
			return !MicroJointHelper.IsMicroJointUsedForBevel(idrawObject_0, closeShapeTool_0.IsOuterShape);
		}
	}

	private double double_0 = 0.01;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_0;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_1;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_2;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_3;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_4;

	public override void Execute()
	{
		if (!CanExecute())
		{
			CurrentCanvas.SetCommand(new NoneCommand());
		}
		if (CurrentCanvas.DataModel.SelectedCount == 0)
		{
			Common.ShowMessage(CommonFunction.GetUIMessage("SELECTION_ERROR_SELECTSHAPE"), CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
			CurrentCanvas.SetCommand(new NoneCommand());
		}
		else
		{
			method_0();
		}
	}

	public override bool CanExecute()
	{
		return CurrentCanvas is WPFCamCanvas;
	}

	private void method_0()
	{
		WPFCamCanvas wPFCamCanvas = CurrentCanvas as WPFCamCanvas;
		wPFCamCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
		List<IDrawObject> list = wPFCamCanvas.DataModel.SelectedObjects.Where((IDrawObject idrawObject_0) => idrawObject_0.ObjectType != CommonEnums.eShape.Dimension).ToList();
		foreach (CAMShapeTool item in list)
		{
			bool flag = method_1(wPFCamCanvas, item, item.CAMShapeParam.ClosedShapeOuterLayer);
			List<CloseShapeTool> closedShapeInnerObjects = item.CAMShapeParam.ClosedShapeInnerObjects;
			foreach (CloseShapeTool item2 in closedShapeInnerObjects)
			{
				bool flag2 = method_1(wPFCamCanvas, item, item2);
				if (!flag)
				{
					flag = flag2;
				}
			}
			if (flag)
			{
				item.InvalidateOverlayGeometry();
				item.SetDirtyFlagOn();
			}
		}
		wPFCamCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
		wPFCamCanvas.DoInvalidate();
	}

	private bool method_1(WPFCamCanvas wpfcamCanvas_0, CAMShapeTool camshapeTool_0, CloseShapeTool closeShapeTool_0)
	{
		bool flag;
		if (!(flag = MicroJointHelper.HasMicroJoint(closeShapeTool_0)))
		{
			return false;
		}
		List<IDrawObject> list = closeShapeTool_0.CloseShapeParam.DrawingObjects;
		List<IDrawObject> list_ = closeShapeTool_0.CloseShapeParam.DrawingObjects.CloneWithSameId();
		int num = list.IndexOf(list.Where((IDrawObject idrawObject_0) => LeadHelper.HasMicroJoint(idrawObject_0)).First());
		int num2 = num;
		bool flag2 = false;
		while (flag)
		{
			IDrawObject drawObject = list[num];
			while (MicroJointHelper.IsMicroJointUsedForBevel(drawObject, closeShapeTool_0.IsOuterShape))
			{
				int nextIndex = ShapeHelper.GetNextIndex(num, list.Count);
				if (nextIndex == num2)
				{
					break;
				}
				drawObject = list[nextIndex];
				while (drawObject.OperationMode.Mode != CommonEnums.eOperationMode.MicroJoint)
				{
					nextIndex = ShapeHelper.GetNextIndex(nextIndex, list.Count);
					if (nextIndex == num2)
					{
						break;
					}
					drawObject = list[nextIndex];
				}
				num = nextIndex;
			}
			int num3 = num;
			List<IDrawObject> list2 = new List<IDrawObject>();
			list2.Add(drawObject);
			int num4 = -1;
			bool flag3 = true;
			while (flag3)
			{
				if (num4 != -1)
				{
					num = num4;
					list2.Insert(0, list[num4]);
				}
				num4 = ShapeHelper.GetPreviousIndex(num, list.Count);
				flag3 = !MicroJointHelper.IsValidObjectToGenerateMicroJoint(list[num4]);
			}
			num4 = -1;
			num = num3;
			flag3 = true;
			while (flag3)
			{
				if (num4 != -1)
				{
					num = num4;
					list2.Add(list[num4]);
				}
				num4 = ShapeHelper.GetNextIndex(num, list.Count);
				flag3 = !MicroJointHelper.IsValidObjectToGenerateMicroJoint(list[num4]);
			}
			if (list2 != null && list2.Count > 0)
			{
				int nextIndex2 = ShapeHelper.GetNextIndex(list.IndexOf(list2.Last()), list.Count);
				if (nextIndex2 != -1)
				{
					IDrawObject drawObject2 = list[nextIndex2];
					if (MicroJointHelper.IsValidObjectToGenerateMicroJoint(drawObject2))
					{
						list2.Add(drawObject2);
					}
				}
			}
			list2.RemoveAll((IDrawObject idrawObject_0) => MicroJointHelper.IsMicroJointUsedForBevel(idrawObject_0, closeShapeTool_0.IsOuterShape));
			if (list2.Count > 0 && !MicroJointHelper.HasMicroJoint(list2))
			{
				list2.Clear();
			}
			foreach (IDrawObject item in list2)
			{
				int int_ = list.IndexOf(item);
				if (list.Count >= 3 || !list.All((IDrawObject idrawObject_0) => idrawObject_0.ObjectType == CommonEnums.eShape.Arc) || LeadHelper.HasMicroJoint(item))
				{
					list = MicroJointHelper.DeleteMicroJoints(list, closeShapeTool_0.IsOuterShape, int_);
					flag2 = true;
					continue;
				}
				break;
			}
			if (list.Count == 1 && list.First().ObjectType == CommonEnums.eShape.Arc)
			{
				CircleTool circleTool = ArcHelper.ConvertArcToCircle(list.First() as ArcTool);
				if (circleTool != null)
				{
					circleTool.Id = list.First().Id;
					list.Clear();
					list.Add(circleTool);
				}
			}
			if (flag = MicroJointHelper.HasMicroJoint(list))
			{
				List<IDrawObject> source = list.Where((IDrawObject idrawObject_0) => idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.MicroJoint).ToList();
				if (!source.Any((IDrawObject idrawObject_0) => !MicroJointHelper.IsMicroJointUsedForBevel(idrawObject_0, closeShapeTool_0.IsOuterShape)))
				{
					flag = false;
				}
			}
			if (flag)
			{
				num = list.IndexOf(list.Where((IDrawObject idrawObject_0) => LeadHelper.HasMicroJoint(idrawObject_0)).First());
			}
		}
		if (!flag2)
		{
			return flag2;
		}
		MicroJointHelper.smethod_3(closeShapeTool_0, wpfcamCanvas_0.ToolPath);
		UndoRedoMicroJoint iundoRedoBase_ = new UndoRedoMicroJoint(camshapeTool_0.UniqueID, closeShapeTool_0.Id, list, list_);
		CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(iundoRedoBase_);
		return flag2;
	}

	[CompilerGenerated]
	private static bool smethod_0(IDrawObject idrawObject_0)
	{
		return idrawObject_0.ObjectType != CommonEnums.eShape.Dimension;
	}

	[CompilerGenerated]
	private static bool smethod_1(IDrawObject idrawObject_0)
	{
		return LeadHelper.HasMicroJoint(idrawObject_0);
	}

	[CompilerGenerated]
	private static bool smethod_2(IDrawObject idrawObject_0)
	{
		return idrawObject_0.ObjectType == CommonEnums.eShape.Arc;
	}

	[CompilerGenerated]
	private static bool smethod_3(IDrawObject idrawObject_0)
	{
		return idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.MicroJoint;
	}

	[CompilerGenerated]
	private static bool smethod_4(IDrawObject idrawObject_0)
	{
		return LeadHelper.HasMicroJoint(idrawObject_0);
	}
}
