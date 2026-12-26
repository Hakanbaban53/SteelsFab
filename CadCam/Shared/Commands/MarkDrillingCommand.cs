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
    internal class MarkDrillingCommand(MarkingCommandArgs markingCommandArgs0) : MarkingCommand(markingCommandArgs0)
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
                        : Common.ShowMessage(string.Format(System.Globalization.CultureInfo.CurrentCulture, "{0}", CommonFunction.GetUIMessage("NOMATCH_SHAPES_FOUND_FOR_MARKING")), string.Empty, MessageBoxButtons.Ok, MessageBoxIcon.Information);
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
                List<CAMShapeTool> camShapes = [.. shapesToPerformMarking.OfType<CAMShapeTool>()];
                List<Tuple<string, List<CloseShapeTool>>> list = MarkingCommandOptionHelper.FindElligibleMarkingCloseShapes(camShapes, selectedMarkingValue, isOverWrite: true);
                if (list.IsNullOrEmpty())
                {
                    return false;
                }
                List<Tuple<string, List<IDrawObject>>> noHoles = [];
                list.ForEach(pair =>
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
                    if (item.Item2.Count == 0)
                    {
                        continue;
                    }
                    foreach (IDrawObject otherDrawObject in item.Item2)
                    {
                        if (otherDrawObject is not CloseShapeTool closeShapeTool)
                        {
                            continue;
                        }
                        IDrawObject? drawObject = closeShapeTool.CloseShapeParam.DrawingObjects.FirstOrDefault();
                        CircleParameter? circleParameter = (drawObject ?? throw new UnreachableException("drawObject has no value.")).ShapeParam as CircleParameter;
                        IDrawObject shapeAt = ShapeFactory.CreateShapeAt(CommonEnums.EShape.Point, (circleParameter ?? throw new UnreachableException("circleParameter has no value.")).CenterPoint);
                        shapeAt.SetOperationMode(CommonEnums.EOperationMode.Marking);
                        shapeAt = ((PointTool)shapeAt).GetIDrawForCAM();
                        shapeAt.IsMarkingCommandApplied = true;
                        CloseShapeTool markedCloseShape = CloseShapeTool.CreateCloseShapeFromDrawObject(shapeAt);
                        markedCloseShape.IsMarkingCommandApplied = true;
                        CAMShapeTool? cAMShapeTool = CurrentCanvas.DataModel.ActiveDrawingObjects.OfType<CAMShapeTool>().FirstOrDefault(camShape => camShape.UniqueID.Equals(shapeId, StringComparison.Ordinal));
                        if (cAMShapeTool != null)
                        {
                            cAMShapeTool.CAMShapeParam.MarkingShapes.Add(markedCloseShape);
                            closeShapeTool.CloseShapeParam.MarkingMappingShapes = [markedCloseShape];
                            _ = CutEdgeNotCutEdgeHelper.MarkAllNotCutEdge(closeShapeTool);
                            cAMShapeTool.SetDirtyFlagOn();
                            cAMShapeTool.UpdateMeasurements();
                            if (!dictionary.ContainsKey(shapeId))
                            {
                                dictionary.Add(shapeId,
                                [
                                    new() {
                                        ParentCloseShapeId = closeShapeTool.Id,
                                        MarkedCloseShape = markedCloseShape
                                    }
                                ]);
                            }
                            else
                            {
                                List<MappedData>? value = [];
                                _ = dictionary.TryGetValue(shapeId, out value);
                                (value ?? throw new UnreachableException("value has no value.")).Add(new MappedData
                                {
                                    ParentCloseShapeId = closeShapeTool.Id,
                                    MarkedCloseShape = markedCloseShape
                                });
                            }
                        }
                    }
                }
                if (dictionary.Count != 0)
                {
                    CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoAddMarkingOption(MarkingOptions.MarkDrillingPoint, dictionary));
                }
            }
            else
            {
                List<IDrawObject>? elligibleMarkingCadObjects = MarkingCommandOptionHelper.FindElligibleMarkingCadObjects([.. shapesToPerformMarking], selectedMarkingValue);
                if (elligibleMarkingCadObjects.IsNullOrEmpty())
                {
                    return false;
                }
                Dictionary<string, List<IDrawObject>> drawObjectsWithParentShapes = [];
                MarkingCommandOptionHelper.FindAndRevertPeformMarkingForCad(CurrentCanvas, isOverWrite, elligibleMarkingCadObjects, [.. shapesToPerformMarking]);
                if (!MarkingCommandOptionHelper.HasAnyHoleFoundFromCad(elligibleMarkingCadObjects))
                {
                    return false;
                }
                foreach (IDrawObject thirdDrawObject in elligibleMarkingCadObjects)
                {
                    List<IDrawObject>? drawObjects = AddMark(thirdDrawObject);
                    if (drawObjects != null)
                    {
                        drawObjectsWithParentShapes.Add(thirdDrawObject.Id, drawObjects);
                    }
                }
                if (drawObjectsWithParentShapes.Count != 0)
                {
                    CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoAddMarkingOption(MarkingOptions.MarkDrillingPoint, drawObjectsWithParentShapes));
                }
            }
            return true;
        }

        private List<IDrawObject>? AddMark(IDrawObject drawObject)
        {
            IDrawObject? shapeWithOperationType = MarkingCommandOptionHelper.CreateShapeWithOperationType(drawObject, CommonEnums.EOperationMode.Marking, MarkingCommandArgs.IsCAD);
            if (shapeWithOperationType == null)
            {
                return null;
            }
            int count = CurrentCanvas.DataModel.DrawingObjects.Count;
            shapeWithOperationType.IsMarkingCommandApplied = true;
            CurrentCanvas.DataModel.InsertSilently(count, shapeWithOperationType);
            CurrentCanvas.DataModel.RemoveFromSelectedObjectList(shapeWithOperationType);
            List<IDrawObject> list = [shapeWithOperationType];
            return list;
        }
    }
}
