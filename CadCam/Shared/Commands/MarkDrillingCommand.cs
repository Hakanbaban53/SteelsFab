using System;
using System.Collections.Generic;
using System.Linq;
using SteelsCAM.CadCam.Command.CommandHelper;
using SteelsCAM.CadCam.UndoRedo;
using SteelsCAM.CadCam.DrawingDialogs;
using MessageBoxButtons = SteelsCAM.CadCam.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsCAM.CadCam.CommonEnums.MessageBoxIcon;

namespace SteelsCAM.CadCam.Command
{
    public class MarkDrillingCommand : MarkingCommand
    {
        public MarkDrillingCommand(MarkingCommandArgs markingCommandArgs_0)
            : base(markingCommandArgs_0)
        {
        }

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
                if (!method_0(shapesToPerformMarking, selectedMarkingValue, isCAD, out bool_, isOverWrite))
                {
                    if (bool_)
                    {
                        Common.ShowMessage(string.Format("{0} {1}", CommonFunction.GetUIMessage("NOMATCH_SHAPES_FOUND_FOR_MARKING"), CommonFunction.GetUIMessage("TRYLEADDELETE_INFO")), string.Empty, MessageBoxButtons.Ok, MessageBoxIcon.Information);
                    }
                    else
                    {
                        Common.ShowMessage(string.Format("{0}", CommonFunction.GetUIMessage("NOMATCH_SHAPES_FOUND_FOR_MARKING")), string.Empty, MessageBoxButtons.Ok, MessageBoxIcon.Information);
                    }
                }
            }
            else if (!MarkingCommandOptionHelper.PerformRevertOperation(CurrentCanvas, selectedMarkingOption, shapesToPerformMarking, selectedMarkingValue, isCAD, bool_1: true, out bool_))
            {
                if (bool_)
                {
                    Common.ShowMessage(string.Format("{0} {1}", CommonFunction.GetUIMessage("NOMATCH_SHAPES_FOUND_FOR_MARKING"), CommonFunction.GetUIMessage("TRYLEADDELETE_INFO")), string.Empty, MessageBoxButtons.Ok, MessageBoxIcon.Information);
                }
                else
                {
                    Common.ShowMessage(string.Format("{0} ", CommonFunction.GetUIMessage("NOMATCH_SHAPES_FOUND_FOR_MARKING")), string.Empty, MessageBoxButtons.Ok, MessageBoxIcon.Information);
                }
            }
            CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
        }

        private bool method_0(List<IDrawObject> list_0, double double_0, bool bool_3, out bool bool_4, bool bool_5 = false)
        {
            bool_4 = false;
            if (!bool_3)
            {
                List<CAMShapeTool> list_1 = list_0.OfType<CAMShapeTool>().ToList();
                List<Tuple<string, List<CloseShapeTool>>> list = MarkingCommandOptionHelper.FindElligibleMarkingCloseShapes(list_1, double_0, bool_0: true);
                if (list.IsNullOrEmpty())
                {
                    return false;
                }
                List<Tuple<string, List<IDrawObject>>> list_2 = new();
                list.ForEach((Tuple<string, List<CloseShapeTool>> tuple_0) =>
                {
                    list_2.Add(new Tuple<string, List<IDrawObject>>(tuple_0.Item1, tuple_0.Item2.ConvertAll((Converter<CloseShapeTool, IDrawObject>)((CloseShapeTool closeShapeTool_0) => closeShapeTool_0))));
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
                Dictionary<string, List<MappedData>> dictionary = new();
                foreach (Tuple<string, List<IDrawObject>> item in list_2)
                {
                    string string_0 = item.Item1;
                    if (item.Item2.Count == 0)
                    {
                        continue;
                    }
                    foreach (IDrawObject item2 in item.Item2)
                    {
                        if (!(item2 is CloseShapeTool closeShapeTool))
                        {
                            continue;
                        }
                        IDrawObject drawObject = closeShapeTool.CloseShapeParam.DrawingObjects.FirstOrDefault();
                        CircleParameter circleParameter = drawObject.ShapeParam as CircleParameter;
                        IDrawObject drawObject2 = ShapeFactory.smethod_0(CommonEnums.eShape.Point, circleParameter.CenterPoint);
                        if (drawObject2 == null)
                        {
                            continue;
                        }
                        drawObject2.SetOperationMode(CommonEnums.eOperationMode.Marking);
                        drawObject2 = (drawObject2 as PointTool).GetIDrawForCAM();
                        drawObject2.IsMarkingCommandApplied = true;
                        CloseShapeTool closeShapeTool2 = CloseShapeTool.CreateCloseShapeFromDrawObject(drawObject2);
                        if (closeShapeTool2 == null)
                        {
                            continue;
                        }
                        closeShapeTool2.IsMarkingCommandApplied = true;
                        CAMShapeTool cAMShapeTool = CurrentCanvas.DataModel.ActiveDrawingObjects.OfType<CAMShapeTool>().FirstOrDefault((CAMShapeTool camshapeTool_0) => camshapeTool_0.UniqueID.Equals(string_0));
                        if (cAMShapeTool != null)
                        {
                            cAMShapeTool.CAMShapeParam.MarkingShapes.Add(closeShapeTool2);
                            closeShapeTool.CloseShapeParam.MarkingMappingShapes = new List<CloseShapeTool> { closeShapeTool2 };
                            CutEdgeNotCutEdgeHelper.smethod_10(closeShapeTool);
                            cAMShapeTool.SetDirtyFlagOn();
                            cAMShapeTool.UpdateMeasurements();
                            if (!dictionary.ContainsKey(string_0))
                            {
                                dictionary.Add(string_0, new List<MappedData>
                                {
                                    new() {
                                        ParentCloseShapeId = closeShapeTool.Id,
                                        MarkedCloseShape = closeShapeTool2
                                    }
                                });
                            }
                            else
                            {
                                List<MappedData> value = new();
                                dictionary.TryGetValue(string_0, out value);
                                value.Add(new MappedData
                                {
                                    ParentCloseShapeId = closeShapeTool.Id,
                                    MarkedCloseShape = closeShapeTool2
                                });
                            }
                        }
                    }
                }
                if (dictionary.Any())
                {
                    CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoAddMarkingOption(MarkingOptions.MarkDrillingPoint, dictionary));
                }
            }
            else
            {
                List<IDrawObject> list2 = MarkingCommandOptionHelper.FindElligibleMarkingCadObjects(list_0.ToList(), double_0);
                if (list2.IsNullOrEmpty())
                {
                    return false;
                }
                Dictionary<string, List<IDrawObject>> dictionary2 = new();
                MarkingCommandOptionHelper.FindAndRevertPeformMarkingForCad(CurrentCanvas, bool_5, list2, list_0.ToList());
                if (!MarkingCommandOptionHelper.HasAnyHoleFoundFromCad(list2))
                {
                    return false;
                }
                foreach (IDrawObject item3 in list2)
                {
                    List<IDrawObject> list3 = AddMark(item3);
                    if (list3 != null)
                    {
                        dictionary2.Add(item3.Id, list3);
                    }
                }
                if (dictionary2.Any())
                {
                    CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoAddMarkingOption(MarkingOptions.MarkDrillingPoint, dictionary2));
                }
            }
            return true;
        }

        private List<IDrawObject> AddMark(IDrawObject drawObject)
        {
            IDrawObject drawObject2 = MarkingCommandOptionHelper.CreateShapeWithOperationType(drawObject, CommonEnums.eOperationMode.Marking, MarkingCommandArgs.IsCAD);
            if (drawObject2 == null)
            {
                return null;
            }
            int count = CurrentCanvas.DataModel.DrawingObjects.Count;
            drawObject2.IsMarkingCommandApplied = true;
            CurrentCanvas.DataModel.InsertSilently(count, drawObject2);
            CurrentCanvas.DataModel.RemoveFromSelectedObjectList(drawObject2);
            List<IDrawObject> list = new();
            list.Add(drawObject2);
            return list;
        }
    }
}
