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
    public class MarkCirclePointCommand : MarkingCommand
    {
        public MarkCirclePointCommand(MarkingCommandArgs markingCommandArgs_0)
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
                    Common.ShowMessage(string.Format("{0}", CommonFunction.GetUIMessage("NOMATCH_SHAPES_FOUND_FOR_MARKING")), string.Empty, MessageBoxButtons.Ok, MessageBoxIcon.Information);
                }
            }
            CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
        }

        private bool method_0(List<IDrawObject> list_0, double double_0, bool bool_3, out bool bool_4, bool bool_5 = false)
        {
            bool_4 = false;
            if (!bool_3)
            {
                List<CAMShapeTool> list = list_0.OfType<CAMShapeTool>().ToList();
                List<Tuple<string, List<CloseShapeTool>>> list2 = MarkingCommandOptionHelper.FindElligibleMarkingCloseShapes(list, double_0, bool_0: true);
                if (list2.IsNullOrEmpty())
                {
                    return false;
                }
                List<Tuple<string, List<IDrawObject>>> list_1 = new();
                list2.ForEach((Tuple<string, List<CloseShapeTool>> tuple_0) =>
                {
                    list_1.Add(new Tuple<string, List<IDrawObject>>(tuple_0.Item1, tuple_0.Item2.ConvertAll((Converter<CloseShapeTool, IDrawObject>)((CloseShapeTool result) => result))));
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
                Dictionary<string, List<MappedData>> dictionary = new();
                foreach (Tuple<string, List<IDrawObject>> item in list_1)
                {
                    string string_0 = item.Item1;
                    foreach (IDrawObject item2 in item.Item2)
                    {
                        CloseShapeTool closeShapeTool_0 = item2 as CloseShapeTool;
                        if (closeShapeTool_0 == null || !closeShapeTool_0.IsCircle)
                        {
                            continue;
                        }
                        CAMShapeTool cAMShapeTool = list.FirstOrDefault((CAMShapeTool camshapeTool_0) => camshapeTool_0.UniqueID.Equals(string_0));
                        if (cAMShapeTool != null)
                        {
                            closeShapeTool_0.SetOperationMode(CommonEnums.eOperationMode.Marking);
                            closeShapeTool_0.IsMarkingCommandApplied = true;
                            closeShapeTool_0.CloseShapeParam.DrawingObjects.ForEach((IDrawObject idrawObject_0) =>
                            {
                                idrawObject_0.SetOperationMode(CommonEnums.eOperationMode.Marking);
                                idrawObject_0.IsMarkingCommandApplied = closeShapeTool_0.IsMarkingCommandApplied;
                            });
                            cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects.Remove(closeShapeTool_0);
                            cAMShapeTool.CAMShapeParam.MarkingShapes.Add(closeShapeTool_0);
                            if (!dictionary.ContainsKey(string_0))
                            {
                                dictionary.Add(string_0, new List<MappedData>
                                {
                                    new() {
                                        ParentCloseShapeId = item2.Id,
                                        MarkedCloseShape = closeShapeTool_0
                                    }
                                });
                            }
                            else
                            {
                                List<MappedData> value = new();
                                dictionary.TryGetValue(string_0, out value);
                                value.Add(new MappedData
                                {
                                    ParentCloseShapeId = closeShapeTool_0.Id,
                                    MarkedCloseShape = closeShapeTool_0
                                });
                            }
                            cAMShapeTool.SetDirtyFlagOn();
                            cAMShapeTool.UpdateMeasurements();
                        }
                    }
                }
                if (dictionary.Any())
                {
                    CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoAddMarkingOption(MarkingOptions.MarkCirclePoint, dictionary));
                }
            }
            else
            {
                List<IDrawObject> list3 = MarkingCommandOptionHelper.FindElligibleMarkingCadObjects(list_0.ToList(), double_0);
                if (list3.IsNullOrEmpty())
                {
                    return false;
                }
                MarkingCommandOptionHelper.FindAndRevertPeformMarkingForCad(CurrentCanvas, bool_5, list3, list_0.ToList());
                if (!MarkingCommandOptionHelper.HasAnyHoleFoundFromCad(list3))
                {
                    return false;
                }
                Dictionary<string, List<IDrawObject>> dictionary2 = new();
                foreach (IDrawObject item3 in list3)
                {
                    List<IDrawObject> list4 = AddMark(item3);
                    if (list4 != null)
                    {
                        dictionary2.Add(item3.Id, list4);
                    }
                }
                if (dictionary2.Any())
                {
                    CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoAddMarkingOption(MarkingOptions.MarkCirclePoint, dictionary2));
                }
            }
            return true;
        }

        private List<IDrawObject> AddMark(IDrawObject drawObject)
        {
            if (drawObject == null)
            {
                return null;
            }
            drawObject.SetOperationMode(CommonEnums.eOperationMode.Marking);
            drawObject.IsMarkingCommandApplied = true;
            List<IDrawObject> list = new();
            list.Add(drawObject);
            return list;
        }
    }
}
