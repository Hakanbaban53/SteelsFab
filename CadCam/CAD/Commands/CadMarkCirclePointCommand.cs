using System.Collections.Generic;
using System.Linq;
using SteelsCAM.CadCam.UndoRedo;
using SteelsCAM.CadCam.DrawingDialogs;
using MessageBoxButtons = SteelsCAM.CadCam.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsCAM.CadCam.CommonEnums.MessageBoxIcon;

namespace SteelsCAM.CadCam.Command
{
    public class CadMarkCirclePointCommand : CadMarkingCommand
    {
        public CadMarkCirclePointCommand(MarkingCommandArgs markingCommandArgs_0)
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
            List<CircleTool> list = (from CircleTool circleTool_0 in shapesToPerformMarking.Where((IDrawObject idrawObject_0) => idrawObject_0.ObjectType == CommonEnums.eShape.Circle && idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.Marking)
                                     where IsSmallerThan(circleTool_0.CircleParam.Radius * 2.0, MarkingCommandArgs.SelectedMarkingValue)
                                     select circleTool_0).ToList();
            if (list.IsNullOrEmpty())
            {
                _ = CurrentCanvas.ShowCommandDialog(CommonFunction.GetUIMessage("NOMATCH_SHAPES_FOUND_FOR_MARKING"), string.Empty, MessageBoxButtons.Ok, MessageBoxIcon.Information);
                return;
            }
            List<CommonEnums.eOperationMode> list2 = new();
            foreach (CircleTool item in list)
            {
                list2.Add(item.OperationMode.Mode);
                item.SetOperationMode(CommonEnums.eOperationMode.Cutting);
                item.IsMarkingCommandApplied = false;
            }
            CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoOperationMode(list.Cast<IDrawObject>().ToList(), list2));
        }

        private void Apply()
        {
            List<IDrawObject> shapesToPerformMarking = MarkingCommandArgs.ShapesToPerformMarking;
            List<CircleTool> list = (from CircleTool circleTool_0 in shapesToPerformMarking.Where((IDrawObject idrawObject_0) => idrawObject_0.ObjectType == CommonEnums.eShape.Circle && idrawObject_0.OperationMode.Mode != CommonEnums.eOperationMode.Marking)
                                     where IsSmallerThan(circleTool_0.CircleParam.Radius * 2.0, MarkingCommandArgs.SelectedMarkingValue)
                                     select circleTool_0).ToList();
            if (list.IsNullOrEmpty())
            {
                _ = CurrentCanvas.ShowCommandDialog(CommonFunction.GetUIMessage("NOMATCH_SHAPES_FOUND_FOR_MARKING"), string.Empty, MessageBoxButtons.Ok, MessageBoxIcon.Information);
                return;
            }
            List<IDrawObject> source = CurrentCanvas.DataModel.ActiveDrawingObjects.Where((IDrawObject idrawObject_0) => idrawObject_0.IsMarkingCommandApplied && idrawObject_0.ObjectType != CommonEnums.eShape.Circle).ToList();
            List<PointTool> list2 = source.Where((IDrawObject idrawObject_0) => idrawObject_0.ObjectType == CommonEnums.eShape.Point).Cast<PointTool>().ToList();
            List<LineTool> lines = source.Where((IDrawObject idrawObject_0) => idrawObject_0.ObjectType == CommonEnums.eShape.Line).Cast<LineTool>().ToList();
            List<IDrawObject> list3 = new();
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
                _ = CurrentCanvas.ShowCommandDialog(CommonFunction.GetUIMessage("NOMATCH_SHAPES_FOUND_FOR_MARKING"), string.Empty, MessageBoxButtons.Ok, MessageBoxIcon.Information);
                return;
            }
            CurrentCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            if (!list3.IsNullOrEmpty())
            {
                CurrentCanvas.DataModel.DeleteObjects(list3);
            }
            List<CommonEnums.eOperationMode> list4 = new();
            foreach (CircleTool item in list)
            {
                list4.Add(item.OperationMode.Mode);
                item.SetOperationMode(CommonEnums.eOperationMode.Marking);
                item.IsMarkingCommandApplied = true;
            }
            CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoOperationMode(list.Cast<IDrawObject>().ToList(), list4));
            CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
        }
    }
}
