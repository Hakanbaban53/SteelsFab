using System.Collections.Generic;
using System.Linq;
using SteelsCAM.CadCam.UndoRedo;
using SteelsCAM.CadCam.DrawingDialogs;
using MessageBoxButtons = SteelsCAM.CadCam.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsCAM.CadCam.CommonEnums.MessageBoxIcon;

namespace SteelsCAM.CadCam.Command
{
    public class CadPierceDrillingCommand : CadMarkingCommand
    {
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
                _ = CurrentCanvas.ShowCommandDialog(CommonFunction.GetUIMessage("NOMATCH_SHAPES_FOUND_FOR_MARKING"), string.Empty, MessageBoxButtons.Ok, MessageBoxIcon.Information);
                return;
            }
            List<IDrawObject> source = CurrentCanvas.DataModel.ActiveDrawingObjects.Where((IDrawObject idrawObject_0) => idrawObject_0.IsMarkingCommandApplied).ToList();
            List<PointTool> list2 = source.Where((IDrawObject idrawObject_0) => idrawObject_0.ObjectType == CommonEnums.eShape.Point && idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.OpenShape).Cast<PointTool>().ToList();
            if (list2.IsNullOrEmpty())
            {
                _ = CurrentCanvas.ShowCommandDialog(CommonFunction.GetUIMessage("NOMATCH_SHAPES_FOUND_FOR_MARKING"), string.Empty, MessageBoxButtons.Ok, MessageBoxIcon.Information);
                return;
            }
            List<IDrawObject> list3 = new();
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
            List<CircleTool> list = (from CircleTool circleTool_0 in shapesToPerformMarking.Where((IDrawObject idrawObject_0) => idrawObject_0.ObjectType == CommonEnums.eShape.Circle)
                                     where IsSmallerThan(circleTool_0.CircleParam.Radius * 2.0, MarkingCommandArgs.SelectedMarkingValue)
                                     select circleTool_0).ToList();
            if (list.IsNullOrEmpty())
            {
                _ = CurrentCanvas.ShowCommandDialog(CommonFunction.GetUIMessage("NOMATCH_SHAPES_FOUND_FOR_MARKING"), string.Empty, MessageBoxButtons.Ok, MessageBoxIcon.Information);
                return;
            }
            List<IDrawObject> source = CurrentCanvas.DataModel.ActiveDrawingObjects.Where((IDrawObject idrawObject_0) => idrawObject_0.IsMarkingCommandApplied).ToList();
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
            List<CircleTool> list4 = list.Where((CircleTool circleTool_0) => circleTool_0.OperationMode.Mode == CommonEnums.eOperationMode.Marking).ToList();
            if (!list4.IsNullOrEmpty() && !isOverWrite)
            {
                list.RemoveAll((CircleTool circleTool_0) => circleTool_0.OperationMode.Mode == CommonEnums.eOperationMode.Marking);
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
                List<CommonEnums.eOperationMode> list5 = new();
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
    }
}
