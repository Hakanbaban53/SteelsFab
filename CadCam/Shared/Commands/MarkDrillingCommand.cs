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
                    : Common.ShowMessage(string.Format(System.Globalization.CultureInfo.CurrentCulture, "{0} ", CommonFunction.GetUIMessage("NOMATCH_SHAPES_FOUND_FOR_MARKING")), string.Empty, MessageBoxButtons.Ok, MessageBoxIcon.Information);
            }
            CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
        }

        private bool Method0(List<IDrawObject> list_0, double double_0, bool bool_3, out bool bool_4, bool bool_5 = false)
        {
            bool_4 = false;
            if (!bool_3)
            {
                List<CAMShapeTool> camShapes = [.. list_0.OfType<CAMShapeTool>()];
                List<Tuple<string, List<CloseShapeTool>>> list = MarkingCommandOptionHelper.FindElligibleMarkingCloseShapes(camShapes, double_0, bool0: true);
                if (list.IsNullOrEmpty())
                {
                    return false;
                }
                List<Tuple<string, List<IDrawObject>>> list_2 = [];
                list.ForEach(tuple_0 =>
                {
                    list_2.Add(new Tuple<string, List<IDrawObject>>(tuple_0.Item1, tuple_0.Item2.ConvertAll((Converter<CloseShapeTool, IDrawObject>)(closeShape => closeShape))));
                });
                if (!MarkingCommandOptionHelper.FilterLeadGeneratedShapes(CurrentCanvas, list_2, out bool_4))
                {
                    return false;
                }
                MarkingCommandOptionHelper.IgnoreAlreadyPredefineMarkingShapes(list_2);
                MarkingCommandOptionHelper.FindAndPeformRevertMarkingForCam(CurrentCanvas, bool_5, list_2);
                if (!MarkingCommandOptionHelper.HasAnyHoleFound(list_2))
                {
                    return false;
                }
                Dictionary<string, List<MappedData>> dictionary = [];
                foreach (Tuple<string, List<IDrawObject>> item in list_2)
                {
                    string string_0 = item.Item1;
                    if (item.Item2.Count == 0)
                    {
                        continue;
                    }
                    foreach (IDrawObject item2 in item.Item2)
                    {
                        if (item2 is not CloseShapeTool closeShapeTool)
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
                        CAMShapeTool? cAMShapeTool = CurrentCanvas.DataModel.ActiveDrawingObjects.OfType<CAMShapeTool>().FirstOrDefault(camShape => camShape.UniqueID.Equals(string_0, StringComparison.Ordinal));
                        if (cAMShapeTool != null)
                        {
                            cAMShapeTool.CAMShapeParam.MarkingShapes.Add(markedCloseShape);
                            closeShapeTool.CloseShapeParam.MarkingMappingShapes = [markedCloseShape];
                            _ = CutEdgeNotCutEdgeHelper.MarkAllNotCutEdge(closeShapeTool);
                            cAMShapeTool.SetDirtyFlagOn();
                            cAMShapeTool.UpdateMeasurements();
                            if (!dictionary.ContainsKey(string_0))
                            {
                                dictionary.Add(string_0,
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
                                _ = dictionary.TryGetValue(string_0, out value);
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
                List<IDrawObject>? elligibleMarkingCadObjects = MarkingCommandOptionHelper.FindElligibleMarkingCadObjects([.. list_0], double_0);
                if (elligibleMarkingCadObjects.IsNullOrEmpty())
                {
                    return false;
                }
                Dictionary<string, List<IDrawObject>> dictionary2 = [];
                MarkingCommandOptionHelper.FindAndRevertPeformMarkingForCad(CurrentCanvas, bool_5, elligibleMarkingCadObjects, [.. list_0]);
                if (!MarkingCommandOptionHelper.HasAnyHoleFoundFromCad(elligibleMarkingCadObjects))
                {
                    return false;
                }
                foreach (IDrawObject item3 in elligibleMarkingCadObjects)
                {
                    List<IDrawObject>? list3 = AddMark(item3);
                    if (list3 != null)
                    {
                        dictionary2.Add(item3.Id, list3);
                    }
                }
                if (dictionary2.Count != 0)
                {
                    CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoAddMarkingOption(MarkingOptions.MarkDrillingPoint, dictionary2));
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
