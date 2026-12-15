using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.UndoRedo;
using SteelsCAM.CadCam.WPFDrawingHelperForms;
using MessageBoxButtons = SteelsCAM.CadCam.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsCAM.CadCam.CommonEnums.MessageBoxIcon;

namespace SteelsCAM.CadCam.Command;

public class CadPierceDrillingCommand : CadMarkingCommand
{
	[CompilerGenerated]
	private sealed class Class974
	{
		public CircleTool circle;

		public CadPierceDrillingCommand cadPierceDrillingCommand_0;

		public bool method_0(PointTool pointTool_0)
		{
			return cadPierceDrillingCommand_0.IsMatching(pointTool_0.PointParam.Point, circle.CircleParam.CenterPoint);
		}
	}

	[CompilerGenerated]
	private sealed class Class975
	{
		public List<LineTool> lines;

		public CadPierceDrillingCommand cadPierceDrillingCommand_0;

		public void method_0(LineTool lineTool_0)
		{
			lines.Remove(lineTool_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class976
	{
		public Class975 class975_0;

		public CircleTool circle;

		public bool method_0(PointTool pointTool_0)
		{
			return class975_0.cadPierceDrillingCommand_0.IsMatching(pointTool_0.PointParam.Point, circle.CircleParam.CenterPoint);
		}
	}

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_1;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_2;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_3;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_4;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_5;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_6;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_7;

	[CompilerGenerated]
	private static Func<CircleTool, bool> func_8;

	[CompilerGenerated]
	private static Predicate<CircleTool> predicate_0;

	public CadPierceDrillingCommand(MarkingCommandArgs markingCommandArgs_0)
		: base(markingCommandArgs_0)
	{
	}

	public override void Execute()
	{
		if (CanExecute())
		{
			_ = MarkingCommandArgs.IsCAD;
			_ = MarkingCommandArgs.IsOverWrite;
			OperationType currentOperationType = MarkingCommandArgs.CurrentOperationType;
			_ = MarkingCommandArgs.SelectedMarkingOption;
			_ = MarkingCommandArgs.SelectedMarkingValue;
			_ = MarkingCommandArgs.ShapesToPerformMarking;
			if (currentOperationType == OperationType.Apply)
			{
				Apply();
			}
			else
			{
				Revert();
			}
		}
	}

	private void Revert()
	{
		List<IDrawObject> shapesToPerformMarking = MarkingCommandArgs.ShapesToPerformMarking;
		List<CircleTool> list = (from CircleTool circleTool_0 in shapesToPerformMarking.Where((IDrawObject idrawObject_0) => idrawObject_0.ObjectType == CommonEnums.eShape.Circle)
			where IsSmallerThan(circleTool_0.CircleParam.Radius * 2.0, MarkingCommandArgs.SelectedMarkingValue)
			select circleTool_0).ToList();
		if (list.IsNullOrEmpty())
		{
			Common.ShowMessage(CommonFunction.GetUIMessage("NOMATCH_SHAPES_FOUND_FOR_MARKING"), string.Empty, MessageBoxButtons.Ok, MessageBoxIcon.Information);
			return;
		}
		List<IDrawObject> source = CurrentCanvas.DataModel.ActiveDrawingObjects.Where((IDrawObject idrawObject_0) => idrawObject_0.IsMarkingCommandApplied).ToList();
		List<PointTool> list2 = source.Where((IDrawObject idrawObject_0) => idrawObject_0.ObjectType == CommonEnums.eShape.Point && idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.OpenShape).Cast<PointTool>().ToList();
		if (list2.IsNullOrEmpty())
		{
			Common.ShowMessage(CommonFunction.GetUIMessage("NOMATCH_SHAPES_FOUND_FOR_MARKING"), string.Empty, MessageBoxButtons.Ok, MessageBoxIcon.Information);
			return;
		}
		List<IDrawObject> list3 = new List<IDrawObject>();
		for (int num = 0; num < list.Count; num++)
		{
			CircleTool circle = list[num];
			PointTool pointTool = list2.FirstOrDefault((PointTool pointTool_0) => IsMatching(pointTool_0.PointParam.Point, circle.CircleParam.CenterPoint));
			if (pointTool != null)
			{
				list3.Add(pointTool);
				list2.Remove(pointTool);
			}
		}
		if (list3.IsNullOrEmpty())
		{
			Common.ShowMessage(CommonFunction.GetUIMessage("NOMATCH_SHAPES_FOUND_FOR_MARKING"), string.Empty, MessageBoxButtons.Ok, MessageBoxIcon.Information);
		}
		else
		{
			CurrentCanvas.DataModel.DeleteObjects(list3);
		}
	}

	private void Apply()
	{
		List<IDrawObject> shapesToPerformMarking = MarkingCommandArgs.ShapesToPerformMarking;
		List<CircleTool> list = (from CircleTool circleTool_0 in shapesToPerformMarking.Where((IDrawObject idrawObject_0) => idrawObject_0.ObjectType == CommonEnums.eShape.Circle)
			where IsSmallerThan(circleTool_0.CircleParam.Radius * 2.0, MarkingCommandArgs.SelectedMarkingValue)
			select circleTool_0).ToList();
		if (list.IsNullOrEmpty())
		{
			Common.ShowMessage(CommonFunction.GetUIMessage("NOMATCH_SHAPES_FOUND_FOR_MARKING"), string.Empty, MessageBoxButtons.Ok, MessageBoxIcon.Information);
			return;
		}
		List<IDrawObject> source = CurrentCanvas.DataModel.ActiveDrawingObjects.Where((IDrawObject idrawObject_0) => idrawObject_0.IsMarkingCommandApplied).ToList();
		List<PointTool> list2 = source.Where((IDrawObject idrawObject_0) => idrawObject_0.ObjectType == CommonEnums.eShape.Point).Cast<PointTool>().ToList();
		List<LineTool> lines = source.Where((IDrawObject idrawObject_0) => idrawObject_0.ObjectType == CommonEnums.eShape.Line).Cast<LineTool>().ToList();
		List<IDrawObject> list3 = new List<IDrawObject>();
		bool isOverWrite = MarkingCommandArgs.IsOverWrite;
		for (int num = 0; num < list.Count; num++)
		{
			CircleTool circle = list[num];
			PointTool pointTool = list2.FirstOrDefault((PointTool pointTool_0) => IsMatching(pointTool_0.PointParam.Point, circle.CircleParam.CenterPoint));
			if (pointTool != null)
			{
				if (isOverWrite)
				{
					list3.Add(pointTool);
					list2.Remove(pointTool);
				}
				else
				{
					list.RemoveAt(num);
					num--;
				}
				continue;
			}
			List<LineTool> crossLinesOnCircle = GetCrossLinesOnCircle(circle, lines);
			if (crossLinesOnCircle.IsNullOrEmpty())
			{
				continue;
			}
			if (isOverWrite)
			{
				list3.AddRange(crossLinesOnCircle);
				crossLinesOnCircle.ForEach((LineTool lineTool_0) =>
				{
					lines.Remove(lineTool_0);
				});
			}
			else
			{
				list.RemoveAt(num);
				num--;
			}
		}
		if (list.IsNullOrEmpty())
		{
			Common.ShowMessage(CommonFunction.GetUIMessage("NOMATCH_SHAPES_FOUND_FOR_MARKING"), string.Empty, MessageBoxButtons.Ok, MessageBoxIcon.Information);
			return;
		}
		List<CircleTool> list4 = list.Where((CircleTool circleTool_0) => circleTool_0.OperationMode.Mode == CommonEnums.eOperationMode.Marking).ToList();
		if (!list4.IsNullOrEmpty() && !isOverWrite)
		{
			list.RemoveAll((CircleTool circleTool_0) => circleTool_0.OperationMode.Mode == CommonEnums.eOperationMode.Marking);
			if (list.IsNullOrEmpty())
			{
				Common.ShowMessage(CommonFunction.GetUIMessage("NOMATCH_SHAPES_FOUND_FOR_MARKING"), string.Empty, MessageBoxButtons.Ok, MessageBoxIcon.Information);
				return;
			}
		}
		CurrentCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
		if (!list3.IsNullOrEmpty())
		{
			CurrentCanvas.DataModel.DeleteObjects(list3);
		}
		if (!list4.IsNullOrEmpty() && isOverWrite)
		{
			List<CommonEnums.eOperationMode> list5 = new List<CommonEnums.eOperationMode>();
			foreach (CircleTool item in list4)
			{
				list5.Add(item.OperationMode.Mode);
				item.SetOperationMode(CommonEnums.eOperationMode.Cutting);
				item.IsMarkingCommandApplied = false;
			}
			CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoOperationMode(list4.Cast<IDrawObject>().ToList(), list5));
		}
		list = GetDistinctCircles(list);
		List<IDrawObject> list6 = method_0(list);
		if (!list6.IsNullOrEmpty())
		{
			CurrentCanvas.DataModel.AddObjects(CurrentCanvas.DataModel.ActiveLayer, list6);
			CurrentCanvas.DataModel.RemoveFromSelectedObjectList(list6);
		}
		CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
	}

	private List<IDrawObject> method_0(List<CircleTool> list_0)
	{
		if (list_0.IsNullOrEmpty())
		{
			return null;
		}
		return list_0.Select((CircleTool circleTool_0) => method_1(circleTool_0.CircleParam.CenterPoint)).ToList();
	}

	private IDrawObject method_1(UnitPoint unitPoint_1)
	{
		PointTool pointTool = ShapeFactory.CreateShape(CommonEnums.eShape.Point, new PointParameter(unitPoint_1)) as PointTool;
		pointTool.OperationMode.Mode = CommonEnums.eOperationMode.OpenShape;
		pointTool.IsMarkingCommandApplied = true;
		return pointTool;
	}

	[CompilerGenerated]
	private static bool smethod_1(IDrawObject idrawObject_0)
	{
		return idrawObject_0.ObjectType == CommonEnums.eShape.Circle;
	}

	[CompilerGenerated]
	private bool method_2(CircleTool circleTool_0)
	{
		return IsSmallerThan(circleTool_0.CircleParam.Radius * 2.0, MarkingCommandArgs.SelectedMarkingValue);
	}

	[CompilerGenerated]
	private static bool smethod_2(IDrawObject idrawObject_0)
	{
		return idrawObject_0.IsMarkingCommandApplied;
	}

	[CompilerGenerated]
	private static bool smethod_3(IDrawObject idrawObject_0)
	{
		if (idrawObject_0.ObjectType == CommonEnums.eShape.Point)
		{
			return idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.OpenShape;
		}
		return false;
	}

	[CompilerGenerated]
	private static bool smethod_4(IDrawObject idrawObject_0)
	{
		return idrawObject_0.ObjectType == CommonEnums.eShape.Circle;
	}

	[CompilerGenerated]
	private bool method_3(CircleTool circleTool_0)
	{
		return IsSmallerThan(circleTool_0.CircleParam.Radius * 2.0, MarkingCommandArgs.SelectedMarkingValue);
	}

	[CompilerGenerated]
	private static bool smethod_5(IDrawObject idrawObject_0)
	{
		return idrawObject_0.IsMarkingCommandApplied;
	}

	[CompilerGenerated]
	private static bool smethod_6(IDrawObject idrawObject_0)
	{
		return idrawObject_0.ObjectType == CommonEnums.eShape.Point;
	}

	[CompilerGenerated]
	private static bool smethod_7(IDrawObject idrawObject_0)
	{
		return idrawObject_0.ObjectType == CommonEnums.eShape.Line;
	}

	[CompilerGenerated]
	private static bool smethod_8(CircleTool circleTool_0)
	{
		return circleTool_0.OperationMode.Mode == CommonEnums.eOperationMode.Marking;
	}

	[CompilerGenerated]
	private static bool smethod_9(CircleTool circleTool_0)
	{
		return circleTool_0.OperationMode.Mode == CommonEnums.eOperationMode.Marking;
	}

	[CompilerGenerated]
	private IDrawObject method_4(CircleTool circleTool_0)
	{
		return method_1(circleTool_0.CircleParam.CenterPoint);
	}
}
