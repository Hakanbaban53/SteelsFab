using SteelsFab.CadCam.CAM.Parts;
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
    internal class MarkCirclePointCommand(MarkingCommandArgs markingCommandArgs0) : MarkingCommand(markingCommandArgs0)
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
            bool bool_;
            if (currentOperationType == OperationType.Apply)
            {
                if (!Method0(shapesToPerformMarking, selectedMarkingValue, isCAD, out bool_, isOverWrite))
                {
                    _ = bool_
                        ? Common.ShowMessage(string.Format(System.Globalization.CultureInfo.CurrentCulture, "{0} {1}", CommonFunction.GetUIMessage("NOMATCH_SHAPES_FOUND_FOR_MARKING"), CommonFunction.GetUIMessage("TRYLEADDELETE_INFO")), string.Empty, MessageBoxButtons.Ok, MessageBoxIcon.Information)
                        : Common.ShowMessage(string.Format(System.Globalization.CultureInfo.CurrentCulture, "{0}", CommonFunction.GetUIMessage("NOMATCH_SHAPES_FOUND_FOR_MARKING")), string.Empty, MessageBoxButtons.Ok, MessageBoxIcon.Information);
                }
            }
            else if (!MarkingCommandOptionHelper.PerformRevertOperation(CurrentCanvas, selectedMarkingOption, shapesToPerformMarking, selectedMarkingValue, isCAD, bool1: true, out bool_))
            {
                _ = bool_
                    ? Common.ShowMessage(string.Format(System.Globalization.CultureInfo.CurrentCulture, "{0} {1}", CommonFunction.GetUIMessage("NOMATCH_SHAPES_FOUND_FOR_MARKING"), CommonFunction.GetUIMessage("TRYLEADDELETE_INFO")), string.Empty, MessageBoxButtons.Ok, MessageBoxIcon.Information)
                    : Common.ShowMessage(string.Format(System.Globalization.CultureInfo.CurrentCulture, "{0}", CommonFunction.GetUIMessage("NOMATCH_SHAPES_FOUND_FOR_MARKING")), string.Empty, MessageBoxButtons.Ok, MessageBoxIcon.Information);
            }
            CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
        }

        private bool Method0(List<IDrawObject> shapesToPerformMarking, double selectedMarkingValue, bool isCAD, out bool bool_4, bool isOverWrite = false)
        {
            bool_4 = false;
            if (!isCAD)
            {
                List<CAMShapeTool> list = [.. shapesToPerformMarking.OfType<CAMShapeTool>()];
                List<Tuple<string, List<CloseShapeTool>>> elligibleMarkingCloseShapes = MarkingCommandOptionHelper.FindElligibleMarkingCloseShapes(list, selectedMarkingValue, isOverWrite: true);
                if (elligibleMarkingCloseShapes.IsNullOrEmpty())
                {
                    return false;
                }
                List<Tuple<string, List<IDrawObject>>> noHoles = [];
                elligibleMarkingCloseShapes.ForEach(tuple_0 =>
                {
                    noHoles.Add(new Tuple<string, List<IDrawObject>>(tuple_0.Item1, tuple_0.Item2.ConvertAll((Converter<CloseShapeTool, IDrawObject>)(result => result))));
                });
                if (!MarkingCommandOptionHelper.FilterLeadGeneratedShapes(CurrentCanvas, noHoles, out bool_4))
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
                    string string_0 = item.Item1;
                    foreach (IDrawObject drawObject in item.Item2)
                    {
                        if (drawObject is not CloseShapeTool markedCloseShape || !markedCloseShape.IsCircle)
                        {
                            continue;
                        }
                        CAMShapeTool? cAMShapeTool = list.FirstOrDefault(camShape => camShape.UniqueID.Equals(string_0, StringComparison.Ordinal));
                        if (cAMShapeTool != null)
                        {
                            markedCloseShape.SetOperationMode(CommonEnums.EOperationMode.Marking);
                            markedCloseShape.IsMarkingCommandApplied = true;
                            markedCloseShape.CloseShapeParam.DrawingObjects.ForEach(idrawObject_0 =>
                            {
                                idrawObject_0.SetOperationMode(CommonEnums.EOperationMode.Marking);
                                idrawObject_0.IsMarkingCommandApplied = markedCloseShape.IsMarkingCommandApplied;
                            });
                            _ = cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects.Remove(markedCloseShape);
                            cAMShapeTool.CAMShapeParam.MarkingShapes.Add(markedCloseShape);
                            if (!dictionary.ContainsKey(string_0))
                            {
                                dictionary.Add(string_0,
                                [
                                    new() {
                                        ParentCloseShapeId = drawObject.Id,
                                        MarkedCloseShape = markedCloseShape
                                    }
                                ]);
                            }
                            else
                            {
                                List<MappedData>? value = [];
                                _ = dictionary.TryGetValue(string_0, out value);
                                (value ?? throw new UnreachableException("value has no value.")).Add(new MappedData
                                {
                                    ParentCloseShapeId = markedCloseShape.Id,
                                    MarkedCloseShape = markedCloseShape
                                });
                            }
                            cAMShapeTool.SetDirtyFlagOn();
                            cAMShapeTool.UpdateMeasurements();
                        }
                    }
                }
                if (dictionary.Count != 0)
                {
                    CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoAddMarkingOption(MarkingOptions.MarkCirclePoint, dictionary));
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
                Dictionary<string, List<IDrawObject>> dictionary2 = [];
                foreach (IDrawObject otherDrawObject in elligibleMarkingCadObjects)
                {
                    List<IDrawObject>? drawObjects = AddMark(otherDrawObject);
                    if (drawObjects != null)
                    {
                        dictionary2.Add(otherDrawObject.Id, drawObjects);
                    }
                }
                if (dictionary2.Count != 0)
                {
                    CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoAddMarkingOption(MarkingOptions.MarkCirclePoint, dictionary2));
                }
            }
            return true;
        }

        private static List<IDrawObject>? AddMark(IDrawObject? drawObject)
        {
            if (drawObject == null)
            {
                return null;
            }
            drawObject.SetOperationMode(CommonEnums.EOperationMode.Marking);
            drawObject.IsMarkingCommandApplied = true;
            List<IDrawObject> list = [drawObject];
            return list;
        }
    }
}
