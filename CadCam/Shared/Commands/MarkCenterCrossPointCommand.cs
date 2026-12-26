using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.CAM.Toolpaths;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.DrawingDialogs;
using SteelsFab.CadCam.Shared.UndoRedo;
using System.Diagnostics;
using System;
using System.Collections.Generic;
using System.Linq;
using MessageBoxButtons = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;

namespace SteelsFab.CadCam.Shared.Commands
{
    internal class MarkCenterCrossPointCommand(MarkingCommandArgs markingCommandArgs0) : MarkingCommand(markingCommandArgs0)
    {
        public override void Execute()
        {
            if (!CanExecute())
            {
                return;
            }
            bool isCAD = MarkingCommandArgs.IsCAD;
            bool isOverWrite = MarkingCommandArgs.IsOverWrite;
            OperationType currentOperationType = MarkingCommandArgs.CurrentOperationType;
            MarkingOptions selectedMarkingOption = MarkingCommandArgs.SelectedMarkingOption;
            double selectedMarkingValue = MarkingCommandArgs.SelectedMarkingValue;
            List<IDrawObject> shapesToPerformMarking = MarkingCommandArgs.ShapesToPerformMarking;
            CurrentCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            bool hasLeadShapes;
            if (currentOperationType == OperationType.Apply)
            {
                if (!TryApplyMarking(shapesToPerformMarking, selectedMarkingValue, isCAD, out hasLeadShapes, isOverWrite))
                {
                    _ = hasLeadShapes
                        ? Common.ShowMessage(string.Format(System.Globalization.CultureInfo.CurrentCulture, "{0} {1}", CommonFunction.GetUIMessage("NOMATCH_SHAPES_FOUND_FOR_MARKING"), CommonFunction.GetUIMessage("TRYLEADDELETE_INFO")), string.Empty, MessageBoxButtons.Ok, MessageBoxIcon.Information)
                        : Common.ShowMessage(string.Format(System.Globalization.CultureInfo.CurrentCulture, "{0} ", CommonFunction.GetUIMessage("NOMATCH_SHAPES_FOUND_FOR_MARKING")), string.Empty, MessageBoxButtons.Ok, MessageBoxIcon.Information);
                }
            }
            else if (!MarkingCommandOptionHelper.PerformRevertOperation(CurrentCanvas, selectedMarkingOption, shapesToPerformMarking, selectedMarkingValue, isCAD, isSilent: true, out hasLeadShapes))
            {
                _ = hasLeadShapes
                    ? Common.ShowMessage(string.Format(System.Globalization.CultureInfo.CurrentCulture, "{0} {1}", CommonFunction.GetUIMessage("NOMATCH_SHAPES_FOUND_FOR_MARKING"), CommonFunction.GetUIMessage("TRYLEADDELETE_INFO")), string.Empty, MessageBoxButtons.Ok, MessageBoxIcon.Information)
                    : Common.ShowMessage(string.Format(System.Globalization.CultureInfo.CurrentCulture, "{0} ", CommonFunction.GetUIMessage("NOMATCH_SHAPES_FOUND_FOR_MARKING")), string.Empty, MessageBoxButtons.Ok, MessageBoxIcon.Information);
            }
            CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
        }

        private bool TryApplyMarking(List<IDrawObject> shapesToPerformMarking, double selectedMarkingValue, bool isCAD, out bool hasLeadShapes, bool isOverWrite = false)
        {
            hasLeadShapes = false;
            if (!isCAD)
            {
                List<CAMShapeTool> list = [.. shapesToPerformMarking.OfType<CAMShapeTool>()];
                List<Tuple<string, List<CloseShapeTool>>> elligibleMarkingCloseShapes = MarkingCommandOptionHelper.FindElligibleMarkingCloseShapes(list, selectedMarkingValue, isOverWrite);
                if (elligibleMarkingCloseShapes.IsNullOrEmpty())
                {
                    return false;
                }
                List<Tuple<string, List<IDrawObject>>> noHoles = [];
                elligibleMarkingCloseShapes.ForEach(pair =>
                {
                    noHoles.Add(new Tuple<string, List<IDrawObject>>(pair.Item1, pair.Item2.ConvertAll((Converter<CloseShapeTool, IDrawObject>)(closeShape => closeShape))));
                });
                if (!MarkingCommandOptionHelper.FilterLeadGeneratedShapes(CurrentCanvas, noHoles, out hasLeadShapes))
                {
                    return false;
                }
                MarkingCommandOptionHelper.IgnoreAlreadyPredefineMarkingShapes(noHoles);
                MarkingCommandOptionHelper.FindAndPeformRevertMarkingForCam(CurrentCanvas, isOverWrite, noHoles);
                if (!MarkingCommandOptionHelper.HasAnyHoleFound(noHoles))
                {
                    return false;
                }
                Dictionary<string, List<MappedData>> dictionary = [];
                foreach (Tuple<string, List<IDrawObject>> item in noHoles)
                {
                    string shapeId = item.Item1;
                    foreach (IDrawObject otherDrawObject in item.Item2)
                    {
                        if (otherDrawObject is not CloseShapeTool { IsCircle: not false } closeShapeTool)
                        {
                            continue;
                        }
                        IDrawObject drawObject = closeShapeTool.CloseShapeParam.DrawingObjects.First();
                        CircleParameter circleParameter = (CircleParameter)drawObject.ShapeParam;
                        UnitPoint centerPoint = circleParameter.CenterPoint;
                        double radius = circleParameter.Radius;
                        List<CloseShapeTool> crossMarkedCloseShape = MarkingCommandOptionHelper.CreateCrossLineCloseShape(centerPoint, radius);
                        CAMShapeTool? cAMShapeTool = list.FirstOrDefault(camShape => camShape.UniqueID.Equals(shapeId, StringComparison.Ordinal));
                        if (cAMShapeTool != null)
                        {
                            cAMShapeTool.CAMShapeParam.MarkingShapes.AddRange(crossMarkedCloseShape);
                            closeShapeTool.CloseShapeParam.MarkingMappingShapes = [.. crossMarkedCloseShape];
                            _ = CutEdgeNotCutEdgeHelper.MarkAllNotCutEdge(closeShapeTool);
                            if (!dictionary.ContainsKey(shapeId))
                            {
                                dictionary.Add(shapeId,
                                [
                                    new() {
                                        ParentCloseShapeId = otherDrawObject.Id,
                                        CrossMarkedCloseShape = crossMarkedCloseShape
                                    }
                                ]);
                            }
                            else
                            {
                                List<MappedData>? value = [];
                                _ = dictionary.TryGetValue(shapeId, out value);
                                (value ?? throw new UnreachableException("value has no value.")).Add(new MappedData
                                {
                                    ParentCloseShapeId = otherDrawObject.Id,
                                    CrossMarkedCloseShape = crossMarkedCloseShape
                                });
                            }
                            cAMShapeTool.SetDirtyFlagOn();
                            cAMShapeTool.UpdateMeasurements();
                        }
                    }
                }
                if (dictionary.Count != 0)
                {
                    CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoAddMarkingOption(MarkingOptions.MarkCenterCross, dictionary));
                }
            }
            else
            {
                List<IDrawObject>? elligibleMarkingCadObjects = MarkingCommandOptionHelper.FindElligibleMarkingCadObjects([.. shapesToPerformMarking], selectedMarkingValue);
                if (elligibleMarkingCadObjects.IsNullOrEmpty())
                {
                    return false;
                }
                MarkingCommandOptionHelper.FindAndRevertPeformMarkingForCad(CurrentCanvas, isOverWrite, elligibleMarkingCadObjects, [.. shapesToPerformMarking]);
                if (!MarkingCommandOptionHelper.HasAnyHoleFoundFromCad(elligibleMarkingCadObjects))
                {
                    return false;
                }
                Dictionary<string, List<IDrawObject>> drawObjectsWithParentShapes = [];
                foreach (IDrawObject thirdDrawObject in elligibleMarkingCadObjects)
                {
                    List<IDrawObject> drawObjects = AddMark(thirdDrawObject);
                    drawObjectsWithParentShapes.Add(thirdDrawObject.Id, drawObjects);
                }
                if (drawObjectsWithParentShapes.Count != 0)
                {
                    CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoAddMarkingOption(MarkingOptions.MarkCenterCross, drawObjectsWithParentShapes));
                }
            }
            return true;
        }

        private List<IDrawObject> AddMark(IDrawObject drawObject)
        {
            CircleParameter circleParameter = (CircleParameter)drawObject.ShapeParam;
            UnitPoint centerPoint = circleParameter.CenterPoint;
            double radius = circleParameter.Radius;
            List<IDrawObject> list = MarkingCommandOptionHelper.CreateCadCrossLineIDrawObjects(centerPoint, radius);
            foreach (IDrawObject item in list)
            {
                int num = CurrentCanvas.DataModel.ActiveDrawingObjects.Count;
                CurrentCanvas.DataModel.InsertSilently(num, item);
                CurrentCanvas.DataModel.RemoveFromSelectedObjectList(item);
            }
            return list;
        }
    }
}
