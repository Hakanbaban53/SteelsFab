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
            bool bool_;
            if (currentOperationType == OperationType.Apply)
            {
                if (!Method0(shapesToPerformMarking, selectedMarkingValue, isCAD, out bool_, isOverWrite))
                {
                    _ = bool_
                        ? Common.ShowMessage(string.Format(System.Globalization.CultureInfo.CurrentCulture, "{0} {1}", CommonFunction.GetUIMessage("NOMATCH_SHAPES_FOUND_FOR_MARKING"), CommonFunction.GetUIMessage("TRYLEADDELETE_INFO")), string.Empty, MessageBoxButtons.Ok, MessageBoxIcon.Information)
                        : Common.ShowMessage(string.Format(System.Globalization.CultureInfo.CurrentCulture, "{0} ", CommonFunction.GetUIMessage("NOMATCH_SHAPES_FOUND_FOR_MARKING")), string.Empty, MessageBoxButtons.Ok, MessageBoxIcon.Information);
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
                List<CAMShapeTool> list = [.. list_0.OfType<CAMShapeTool>()];
                List<Tuple<string, List<CloseShapeTool>>> elligibleMarkingCloseShapes = MarkingCommandOptionHelper.FindElligibleMarkingCloseShapes(list, double_0, bool_5);
                if (elligibleMarkingCloseShapes.IsNullOrEmpty())
                {
                    return false;
                }
                List<Tuple<string, List<IDrawObject>>> list_1 = [];
                elligibleMarkingCloseShapes.ForEach(tuple_0 =>
                {
                    list_1.Add(new Tuple<string, List<IDrawObject>>(tuple_0.Item1, tuple_0.Item2.ConvertAll((Converter<CloseShapeTool, IDrawObject>)(closeShape => closeShape))));
                });
                if (!MarkingCommandOptionHelper.FilterLeadGeneratedShapes(CurrentCanvas, list_1, out bool_4))
                {
                    return false;
                }
                MarkingCommandOptionHelper.IgnoreAlreadyPredefineMarkingShapes(list_1);
                MarkingCommandOptionHelper.FindAndPeformRevertMarkingForCam(CurrentCanvas, bool_5, list_1);
                if (!MarkingCommandOptionHelper.HasAnyHoleFound(list_1))
                {
                    return false;
                }
                Dictionary<string, List<MappedData>> dictionary = [];
                foreach (Tuple<string, List<IDrawObject>> item in list_1)
                {
                    string string_0 = item.Item1;
                    foreach (IDrawObject item2 in item.Item2)
                    {
                        if (item2 is not CloseShapeTool { IsCircle: not false } closeShapeTool)
                        {
                            continue;
                        }
                        IDrawObject drawObject = closeShapeTool.CloseShapeParam.DrawingObjects.First();
                        CircleParameter circleParameter = (CircleParameter)drawObject.ShapeParam;
                        UnitPoint centerPoint = circleParameter.CenterPoint;
                        double radius = circleParameter.Radius;
                        List<CloseShapeTool> crossMarkedCloseShape = MarkingCommandOptionHelper.CreateCrossLineCloseShape(centerPoint, radius);
                        CAMShapeTool? cAMShapeTool = list.FirstOrDefault(camShape => camShape.UniqueID.Equals(string_0, StringComparison.Ordinal));
                        if (cAMShapeTool != null)
                        {
                            cAMShapeTool.CAMShapeParam.MarkingShapes.AddRange(crossMarkedCloseShape);
                            closeShapeTool.CloseShapeParam.MarkingMappingShapes = [.. crossMarkedCloseShape];
                            _ = CutEdgeNotCutEdgeHelper.MarkAllNotCutEdge(closeShapeTool);
                            if (!dictionary.ContainsKey(string_0))
                            {
                                dictionary.Add(string_0,
                                [
                                    new() {
                                        ParentCloseShapeId = item2.Id,
                                        CrossMarkedCloseShape = crossMarkedCloseShape
                                    }
                                ]);
                            }
                            else
                            {
                                List<MappedData>? value = [];
                                _ = dictionary.TryGetValue(string_0, out value);
                                (value ?? throw new UnreachableException("value has no value.")).Add(new MappedData
                                {
                                    ParentCloseShapeId = item2.Id,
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
                List<IDrawObject>? elligibleMarkingCadObjects = MarkingCommandOptionHelper.FindElligibleMarkingCadObjects([.. list_0], double_0);
                if (elligibleMarkingCadObjects.IsNullOrEmpty())
                {
                    return false;
                }
                MarkingCommandOptionHelper.FindAndRevertPeformMarkingForCad(CurrentCanvas, bool_5, elligibleMarkingCadObjects, [.. list_0]);
                if (!MarkingCommandOptionHelper.HasAnyHoleFoundFromCad(elligibleMarkingCadObjects))
                {
                    return false;
                }
                Dictionary<string, List<IDrawObject>> dictionary2 = [];
                foreach (IDrawObject item3 in elligibleMarkingCadObjects)
                {
                    List<IDrawObject> list5 = AddMark(item3);
                    dictionary2.Add(item3.Id, list5);
                }
                if (dictionary2.Count != 0)
                {
                    CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoAddMarkingOption(MarkingOptions.MarkCenterCross, dictionary2));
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
