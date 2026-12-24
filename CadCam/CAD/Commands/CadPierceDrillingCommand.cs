using SteelsCAM.CadCam.Shared.Core;
using SteelsCAM.CadCam.Shared.DrawingDialogs;
using SteelsCAM.CadCam.Shared.UndoRedo;
using System.Collections.Generic;
using System.Linq;
using MessageBoxButtons = SteelsCAM.CadCam.Shared.Core.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsCAM.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;
using SteelsCAM.CadCam.Shared.Commands;

namespace SteelsCAM.CadCam.CAD.Commands
{
    internal class CadPierceDrillingCommand(MarkingCommandArgs markingCommandArgs0) : CadMarkingCommand(markingCommandArgs0)
    {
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
            List<CircleTool> list = [.. from CircleTool circleTool_0 in shapesToPerformMarking.Where(idrawObject_0 => idrawObject_0.ObjectType == CommonEnums.EShape.Circle)
                                     where IsSmallerThan(circleTool_0.CircleParam.Radius * 2.0, MarkingCommandArgs.SelectedMarkingValue)
                                     select circleTool_0];
            if (list.IsNullOrEmpty())
            {
                _ = CurrentCanvas.ShowCommandDialog(CommonFunction.GetUIMessage("NOMATCH_SHAPES_FOUND_FOR_MARKING"), string.Empty, MessageBoxButtons.Ok, MessageBoxIcon.Information);
                return;
            }
            List<IDrawObject> source = [.. CurrentCanvas.DataModel.ActiveDrawingObjects.Where(idrawObject_0 => idrawObject_0.IsMarkingCommandApplied)];
            List<PointTool> list2 = [.. source.Where(idrawObject_0 => idrawObject_0.ObjectType == CommonEnums.EShape.Point && idrawObject_0.OperationMode.Mode == CommonEnums.EOperationMode.OpenShape).Cast<PointTool>()];
            if (list2.IsNullOrEmpty())
            {
                _ = CurrentCanvas.ShowCommandDialog(CommonFunction.GetUIMessage("NOMATCH_SHAPES_FOUND_FOR_MARKING"), string.Empty, MessageBoxButtons.Ok, MessageBoxIcon.Information);
                return;
            }
            List<IDrawObject> list3 = [];
            for (int num = 0; num < list.Count; num++)
            {
                CircleTool circle = list[num];
                PointTool? pointTool = list2.FirstOrDefault(pointTool_0 => IsMatching(pointTool_0.PointParam.Point, circle.CircleParam.CenterPoint));
                if (pointTool != null)
                {
                    list3.Add(pointTool);
                    _ = list2.Remove(pointTool);
                }
            }
            if (list3.IsNullOrEmpty())
            {
                _ = CurrentCanvas.ShowCommandDialog(CommonFunction.GetUIMessage("NOMATCH_SHAPES_FOUND_FOR_MARKING"), string.Empty, MessageBoxButtons.Ok, MessageBoxIcon.Information);
            }
            else
            {
                CurrentCanvas.DataModel.DeleteObjects(list3);
            }
        }

        private void Apply()
        {
            List<IDrawObject> shapesToPerformMarking = MarkingCommandArgs.ShapesToPerformMarking;
            List<CircleTool> list = [.. from CircleTool circleTool_0 in shapesToPerformMarking.Where(idrawObject_0 => idrawObject_0.ObjectType == CommonEnums.EShape.Circle)
                                     where IsSmallerThan(circleTool_0.CircleParam.Radius * 2.0, MarkingCommandArgs.SelectedMarkingValue)
                                     select circleTool_0];
            if (list.IsNullOrEmpty())
            {
                _ = CurrentCanvas.ShowCommandDialog(CommonFunction.GetUIMessage("NOMATCH_SHAPES_FOUND_FOR_MARKING"), string.Empty, MessageBoxButtons.Ok, MessageBoxIcon.Information);
                return;
            }
            List<IDrawObject> source = [.. CurrentCanvas.DataModel.ActiveDrawingObjects.Where(idrawObject_0 => idrawObject_0.IsMarkingCommandApplied)];
            List<PointTool> list2 = [.. source.Where(idrawObject_0 => idrawObject_0.ObjectType == CommonEnums.EShape.Point).Cast<PointTool>()];
            List<LineTool> lines = [.. source.Where(idrawObject_0 => idrawObject_0.ObjectType == CommonEnums.EShape.Line).Cast<LineTool>()];
            List<IDrawObject> list3 = [];
            bool isOverWrite = MarkingCommandArgs.IsOverWrite;
            for (int num = 0; num < list.Count; num++)
            {
                CircleTool circle = list[num];
                PointTool? pointTool = list2.FirstOrDefault(pointTool_0 => IsMatching(pointTool_0.PointParam.Point, circle.CircleParam.CenterPoint));
                if (pointTool != null)
                {
                    if (isOverWrite)
                    {
                        list3.Add(pointTool);
                        _ = list2.Remove(pointTool);
                    }
                    else
                    {
                        list.RemoveAt(num);
                        num--;
                    }
                    continue;
                }
                List<LineTool>? crossLinesOnCircle = GetCrossLinesOnCircle(circle, lines);
                if (crossLinesOnCircle.IsNullOrEmpty())
                {
                    continue;
                }
                if (isOverWrite)
                {
                    list3.AddRange(crossLinesOnCircle);
                    crossLinesOnCircle.ForEach(lineTool_0 =>
                    {
                        _ = lines.Remove(lineTool_0);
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
                _ = CurrentCanvas.ShowCommandDialog(CommonFunction.GetUIMessage("NOMATCH_SHAPES_FOUND_FOR_MARKING"), string.Empty, MessageBoxButtons.Ok, MessageBoxIcon.Information);
                return;
            }
            List<CircleTool> list4 = [.. list.Where(circleTool_0 => circleTool_0.OperationMode.Mode == CommonEnums.EOperationMode.Marking)];
            if (!list4.IsNullOrEmpty() && !isOverWrite)
            {
                _ = list.RemoveAll(circleTool_0 => circleTool_0.OperationMode.Mode == CommonEnums.EOperationMode.Marking);
                if (list.IsNullOrEmpty())
                {
                    _ = CurrentCanvas.ShowCommandDialog(CommonFunction.GetUIMessage("NOMATCH_SHAPES_FOUND_FOR_MARKING"), string.Empty, MessageBoxButtons.Ok, MessageBoxIcon.Information);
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
                List<CommonEnums.EOperationMode> list5 = [];
                foreach (CircleTool item in list4)
                {
                    list5.Add(item.OperationMode.Mode);
                    item.SetOperationMode(CommonEnums.EOperationMode.Cutting);
                    item.IsMarkingCommandApplied = false;
                }
                CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoOperationMode([.. list4.Cast<IDrawObject>()], list5));
            }
            list = GetDistinctCircles(list);
            List<IDrawObject>? list6 = Method0(list);
            if (!list6.IsNullOrEmpty())
            {
                CurrentCanvas.DataModel.AddObjects(CurrentCanvas.DataModel.ActiveLayer, list6);
                CurrentCanvas.DataModel.RemoveFromSelectedObjectList(list6);
            }
            CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
        }

        private static List<IDrawObject>? Method0(List<CircleTool> list_0)
        {
            return list_0.IsNullOrEmpty()
                ? null
                : [.. list_0.Select((CircleTool circleTool_0) => Method_1(circleTool_0.CircleParam.CenterPoint))];
        }

        private static PointTool Method_1(UnitPoint unitPoint_1)
        {
            PointTool pointTool = (PointTool)ShapeFactory.CreateShape(CommonEnums.EShape.Point, new PointParameter(unitPoint_1));
            pointTool.OperationMode.Mode = CommonEnums.EOperationMode.OpenShape;
            pointTool.IsMarkingCommandApplied = true;
            return pointTool;
        }
    }
}
