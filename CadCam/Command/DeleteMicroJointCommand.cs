using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.UndoRedo;
using SteelsCAM.CadCam.WPFCanvas;

namespace SteelsCAM.CadCam.Command;

public class DeleteMicroJointCommand : BaseCommand
{
	private class Class1132
	{
		public CAMShapeTool camshapeTool_0;

		public CloseShapeTool closeShapeTool_0;

		public List<IDrawObject> list_0;

		public List<IDrawObject> list_1;

		public Class1132(CAMShapeTool camshapeTool_1, CloseShapeTool closeShapeTool_1, List<IDrawObject> list_2, List<IDrawObject> list_3)
		{
			camshapeTool_0 = camshapeTool_1;
			closeShapeTool_0 = closeShapeTool_1;
			list_0 = list_2;
			list_1 = list_3;
		}
	}

	[CompilerGenerated]
	private sealed class Class1133
	{
		public CloseShapeTool closeShapeTool_0;

		public bool method_0(IDrawObject idrawObject_0)
		{
			return MicroJointHelper.IsMicroJointUsedForBevel(idrawObject_0, closeShapeTool_0.IsOuterShape);
		}
	}

	[CompilerGenerated]
	private sealed class Class1134
	{
		public WPFCamCanvas camCanvas;

		public ShapeFinder.Class2134 class2134_0;

		public DeleteMicroJointCommand deleteMicroJointCommand_0;

		public bool method_0(CAMShapeTool camshapeTool_0)
		{
			return camshapeTool_0.CommoncutGroupId == class2134_0.CAMShapeTool_0.CommoncutGroupId;
		}

		public void method_1(Class1132 class1132_0)
		{
			MicroJointHelper.smethod_3(class1132_0.closeShapeTool_0, camCanvas.ToolPath);
			UndoRedoMicroJoint iundoRedoBase_ = new UndoRedoMicroJoint(class1132_0.camshapeTool_0.UniqueID, class1132_0.closeShapeTool_0.Id, class1132_0.list_0, class1132_0.list_1);
			deleteMicroJointCommand_0.CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(iundoRedoBase_);
		}
	}

	[CompilerGenerated]
	private sealed class Class1135
	{
		public Class1134 class1134_0;

		public CloseShapeTool closeShapeTool_0;

		public bool method_0(IDrawObject idrawObject_0)
		{
			return MicroJointHelper.IsMicroJointUsedForBevel(idrawObject_0, closeShapeTool_0.IsOuterShape);
		}
	}

	private double double_0 = 0.01;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_0;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_1;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_2;

	public override void Execute()
	{
		if (!CanExecute())
		{
			CurrentCanvas.SetCommand(new NoneCommand());
		}
	}

	public override void Execute(UnitPoint mousePoint, List<IDrawObject> hitList, CommandEnums.CommandSenderType commandSenderType)
	{
		if (CanExecute())
		{
			MousePoint = mousePoint;
			if (commandSenderType == CommandEnums.CommandSenderType.MouseUp)
			{
				method_1();
			}
		}
	}

	public override bool CanExecute()
	{
		return CurrentCanvas is WPFCamCanvas;
	}

	private void method_0()
	{
		WPFCamCanvas wPFCamCanvas = CurrentCanvas as WPFCamCanvas;
		ShapeFinder.Class2134 @class = ShapeFinder.smethod_3(MousePoint, wPFCamCanvas, null, (IDrawObject idrawObject_0) => LeadHelper.HasMicroJoint(idrawObject_0));
		if (@class == null)
		{
			return;
		}
		CloseShapeTool closeShapeTool_0 = @class.CloseShapeTool_0;
		int num = @class.Int32_0;
		CAMShapeTool cAMShapeTool_ = @class.CAMShapeTool_0;
		List<IDrawObject> list_ = closeShapeTool_0.CloseShapeParam.DrawingObjects.CloneWithSameId();
		List<IDrawObject> list = closeShapeTool_0.CloseShapeParam.DrawingObjects;
		if (MicroJointHelper.HasMicroJoint(list))
		{
			List<IDrawObject> list2 = new List<IDrawObject>();
			int num2 = num;
			IDrawObject drawObject = list[num];
			if (MicroJointHelper.IsMicroJointUsedForBevel(drawObject, closeShapeTool_0.IsOuterShape))
			{
				return;
			}
			list2.Add(drawObject);
			int num3 = -1;
			bool flag = true;
			while (flag)
			{
				if (num3 != -1)
				{
					num = num3;
					list2.Insert(0, list[num3]);
				}
				num3 = ShapeHelper.GetPreviousIndex(num, list.Count);
				if (list[num3].OperationMode.Mode == CommonEnums.eOperationMode.Cutting)
				{
					flag = false;
				}
			}
			num3 = -1;
			num = num2;
			flag = true;
			while (flag)
			{
				if (num3 != -1)
				{
					num = num3;
					list2.Add(list[num3]);
				}
				num3 = ShapeHelper.GetNextIndex(num, list.Count);
				if (list[num3].OperationMode.Mode == CommonEnums.eOperationMode.Cutting)
				{
					flag = false;
				}
			}
			if (list2 != null && list2.Count > 0)
			{
				int nextIndex = ShapeHelper.GetNextIndex(list.IndexOf(list2.Last()), list.Count);
				if (nextIndex != -1)
				{
					IDrawObject drawObject2 = list[nextIndex];
					if (drawObject2.OperationMode.Mode == CommonEnums.eOperationMode.Cutting)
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
				list = MicroJointHelper.DeleteMicroJoints(list, closeShapeTool_0.IsOuterShape, int_);
			}
			CurrentCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
			if (list2 != null && list2.Count > 0)
			{
				MicroJointHelper.smethod_3(closeShapeTool_0, wPFCamCanvas.ToolPath);
			}
			UndoRedoMicroJoint iundoRedoBase_ = new UndoRedoMicroJoint(cAMShapeTool_.UniqueID, closeShapeTool_0.Id, list, list_);
			CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(iundoRedoBase_);
			CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
		}
		cAMShapeTool_.InvalidateOverlayGeometry();
		wPFCamCanvas.DoInvalidate();
	}

	private void method_1()
	{
		WPFCamCanvas camCanvas = CurrentCanvas as WPFCamCanvas;
		ShapeFinder.Class2134 class2134_0 = ShapeFinder.smethod_3(MousePoint, camCanvas, null, (IDrawObject idrawObject_0) => LeadHelper.HasMicroJoint(idrawObject_0));
		if (class2134_0 == null)
		{
			return;
		}
		List<CAMShapeTool> list = null;
		if (class2134_0.CAMShapeTool_0.CommoncutGroupId > 0)
		{
			list = (from CAMShapeTool camshapeTool_0 in camCanvas.DataModel.DrawingObjects
				where camshapeTool_0.CommoncutGroupId == class2134_0.CAMShapeTool_0.CommoncutGroupId
				select camshapeTool_0).ToList();
		}
		else
		{
			List<CAMShapeTool> list2 = new List<CAMShapeTool>();
			list2.Add(class2134_0.CAMShapeTool_0);
			list = list2;
		}
		List<Class1132> list3 = new List<Class1132>();
		foreach (CAMShapeTool item in list)
		{
			class2134_0 = ShapeFinder.smethod_4(MousePoint, item, camCanvas, null, (IDrawObject idrawObject_0) => LeadHelper.HasMicroJoint(idrawObject_0));
			if (class2134_0 == null)
			{
				continue;
			}
			CloseShapeTool closeShapeTool_0 = class2134_0.CloseShapeTool_0;
			int num = class2134_0.Int32_0;
			List<IDrawObject> list_ = closeShapeTool_0.CloseShapeParam.DrawingObjects.CloneWithSameId();
			List<IDrawObject> list4 = closeShapeTool_0.CloseShapeParam.DrawingObjects;
			if (!MicroJointHelper.HasMicroJoint(list4))
			{
				continue;
			}
			List<IDrawObject> list5 = new List<IDrawObject>();
			int num2 = num;
			IDrawObject drawObject = list4[num];
			if (MicroJointHelper.IsMicroJointUsedForBevel(drawObject, closeShapeTool_0.IsOuterShape))
			{
				return;
			}
			list5.Add(drawObject);
			int num3 = -1;
			bool flag = true;
			while (flag)
			{
				if (num3 != -1)
				{
					num = num3;
					list5.Insert(0, list4[num3]);
				}
				num3 = ShapeHelper.GetPreviousIndex(num, list4.Count);
				if (list4[num3].OperationMode.Mode != CommonEnums.eOperationMode.MicroJoint)
				{
					flag = false;
				}
			}
			num3 = -1;
			num = num2;
			flag = true;
			while (flag)
			{
				if (num3 != -1)
				{
					num = num3;
					list5.Add(list4[num3]);
				}
				num3 = ShapeHelper.GetNextIndex(num, list4.Count);
				if (list4[num3].OperationMode.Mode != CommonEnums.eOperationMode.MicroJoint)
				{
					flag = false;
				}
			}
			if (list5 != null && list5.Count > 0)
			{
				int nextIndex = ShapeHelper.GetNextIndex(list4.IndexOf(list5.Last()), list4.Count);
				if (nextIndex != -1)
				{
					IDrawObject drawObject2 = list4[nextIndex];
					if (drawObject2.OperationMode.Mode != CommonEnums.eOperationMode.MicroJoint)
					{
						list5.Add(drawObject2);
					}
				}
			}
			list5.RemoveAll((IDrawObject idrawObject_0) => MicroJointHelper.IsMicroJointUsedForBevel(idrawObject_0, closeShapeTool_0.IsOuterShape));
			if (list5.Count > 0 && !MicroJointHelper.HasMicroJoint(list5))
			{
				list5.Clear();
			}
			foreach (IDrawObject item2 in list5)
			{
				int int_ = list4.IndexOf(item2);
				list4 = MicroJointHelper.DeleteMicroJoints(list4, closeShapeTool_0.IsOuterShape, int_);
			}
			list3.Add(new Class1132(item, closeShapeTool_0, list4, list_));
			if (list5.Any())
			{
				item.InvalidateOverlayGeometry();
				item.SetDirtyFlagOn();
			}
		}
		CurrentCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
		list3.ForEach((Class1132 class1132_0) =>
		{
			MicroJointHelper.smethod_3(class1132_0.closeShapeTool_0, camCanvas.ToolPath);
			UndoRedoMicroJoint iundoRedoBase_ = new UndoRedoMicroJoint(class1132_0.camshapeTool_0.UniqueID, class1132_0.closeShapeTool_0.Id, class1132_0.list_0, class1132_0.list_1);
			CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(iundoRedoBase_);
		});
		CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
		camCanvas.DoInvalidate();
	}

	[CompilerGenerated]
	private static bool smethod_0(IDrawObject idrawObject_0)
	{
		return LeadHelper.HasMicroJoint(idrawObject_0);
	}

	[CompilerGenerated]
	private static bool smethod_1(IDrawObject idrawObject_0)
	{
		return LeadHelper.HasMicroJoint(idrawObject_0);
	}

	[CompilerGenerated]
	private static bool smethod_2(IDrawObject idrawObject_0)
	{
		return LeadHelper.HasMicroJoint(idrawObject_0);
	}
}
