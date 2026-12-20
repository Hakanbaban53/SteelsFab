using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using SteelsCAM.CadCam.CAMHelper;
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.UndoRedo;
using SteelsCAM.CadCam.Canvases;
using SteelsCAM.DrawingGeometry;
using MessageBoxIcon = SteelsCAM.CadCam.CommonEnums.MessageBoxIcon;

namespace SteelsCAM.CadCam.Command
{
    public class RectangularCommonCutCommand : BaseCommand
    {
        public delegate void AutoCommonCutPartCutOrderPostEventHandler();

        [CompilerGenerated]
        private sealed class Class1054
        {
            private sealed class Class1055
            {

                public string string_0;

                public bool method_0(IDrawObject idrawObject_0)
                {
                    return idrawObject_0.Id.Equals(string_0);
                }
            }

            public CloseShapeTool closeShapeTool_0;

            public HashSet<string> hashSet_0;

            public IEnumerable<IDrawObject> method_0(string string_0)
            {
                return closeShapeTool_0.CloseShapeParam.DrawingObjects.Where((IDrawObject idrawObject_0) => idrawObject_0.Id.Equals(string_0));
            }

            public bool method_1(IDrawObject idrawObject_0)
            {
                return idrawObject_0.Id.Equals(hashSet_0.First());
            }
        }

        [CompilerGenerated]
        private sealed class Class1078
        {
            private sealed class Class1079
            {

                public Edge edge;

                public bool method_0(CloseShapeTool closeShapeTool_0)
                {
                    if (!closeShapeTool_0.IsPointOn(edge.StartPoint, bool_0: true))
                    {
                        return closeShapeTool_0.IsPointOn(edge.EndPoint, bool_0: true);
                    }
                    return true;
                }
            }

            public IEnumerable<CloseShapeTool> ienumerable_0;

            public bool method_0(Edge edge_0)
            {
                return ienumerable_0.Any((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.IsPointOn(edge_0.StartPoint, bool_0: true) || closeShapeTool_0.IsPointOn(edge_0.EndPoint, bool_0: true));
            }
        }

        [CompilerGenerated]
        private sealed class Class1084
        {
            public CommonCutShapeDetails commonCutShapeDetails_0;

            public List<LineTool> list_0;
        }

        [CompilerGenerated]
        private sealed class Class1085
        {
            private sealed class Class1086
            {

                public Class1084 class1084_0;

                public string string_0;

                public bool method_0(IDrawObject idrawObject_0)
                {
                    return idrawObject_0.Id.Equals(string_0);
                }
            }

            public Class1084 class1084_0;

            public List<IDrawObject> list_0;

            public void method_0(string string_0)
            {
                Class1084 class1084_0 = this.class1084_0;
                int num = list_0.FindIndex((IDrawObject idrawObject_0) => idrawObject_0.Id.Equals(string_0));
                if (num != -1)
                {
                    list_0.RemoveAt(num);
                    this.class1084_0.commonCutShapeDetails_0.CollidableEdges.Add(this.class1084_0.list_0[num].Id);
                }
            }
        }

        [CompilerGenerated]
        private sealed class Class1092
        {
            public RectangleF rectangleF_0;

            public bool method_0(ShapesMatrixEntry shapesMatrixEntry_0)
            {
                return shapesMatrixEntry_0.AssociatedCloseShape.BoundingBox.IntersectsWith(rectangleF_0);
            }
        }

        [CompilerGenerated]
        private sealed class Class1094
        {
            private sealed class Class1095
            {

                public Class1092 class1092_0;

                public string string_0;

                public bool method_0(IDrawObject idrawObject_0)
                {
                    return idrawObject_0.Id.Equals(string_0);
                }
            }

            public Class1092 class1092_0;

            public List<string> list_0;

            public CloseShapeTool closeShapeTool_0;

            public IEnumerable<IDrawObject> method_0(string string_0)
            {
                Class1092 class1092_0 = this.class1092_0;
                return closeShapeTool_0.CloseShapeParam.DrawingObjects.Where((IDrawObject idrawObject_0) => idrawObject_0.Id.Equals(string_0));
            }

            public bool method_1(IDrawObject idrawObject_0)
            {
                return idrawObject_0.Id.Equals(list_0.First());
            }
        }

        [CompilerGenerated]
        private sealed class Class1110
        {
            private sealed class Class1111
            {

                public CloseShapeTool closeShapeTool_0;

                public bool method_0(UnitPoint unitPoint_0)
                {
                    if (closeShapeTool_0.IsPointOn(unitPoint_0, bool_0: false, 0.1))
                    {
                        return false;
                    }
                    return closeShapeTool_0.IsPointInside(unitPoint_0);
                }
            }

            public IEnumerable<UnitPoint> ienumerable_0;

            public bool method_0(CloseShapeTool closeShapeTool_0)
            {
                return ienumerable_0.Any((UnitPoint unitPoint_0) => !closeShapeTool_0.IsPointOn(unitPoint_0, bool_0: false, 0.1) && closeShapeTool_0.IsPointInside(unitPoint_0));
            }
        }

        [CompilerGenerated]
        private sealed class Class1112
        {
            private sealed class Class1113
            {

                public CloseShapeTool closeShapeTool_0;

                public bool method_0(UnitPoint unitPoint_0)
                {
                    if (closeShapeTool_0.IsPointOn(unitPoint_0, bool_0: false, 0.1))
                    {
                        return false;
                    }
                    return closeShapeTool_0.IsPointInside(unitPoint_0);
                }
            }

            public IEnumerable<UnitPoint> ienumerable_0;

            public bool method_0(CloseShapeTool closeShapeTool_0)
            {
                return ienumerable_0.Any((UnitPoint unitPoint_0) => !closeShapeTool_0.IsPointOn(unitPoint_0, bool_0: false, 0.1) && closeShapeTool_0.IsPointInside(unitPoint_0));
            }
        }

        private ShapesMatrix shapesMatrix_0;

        private bool bool_3;

        private CAMShapeTool camshapeTool_0;

        private static List<CAMShapeTool> list_0 = new();

        private RectangleF rectangleF_0;

        private int int_4;

        private bool bool_4;

        private bool bool_5;

        private RectangleF rectangleF_1;

        private int int_5 = -1;

        private static double double_4 = 0.0;

        private static double double_5 = 0.0;

        private int int_6;

        private int int_7;

        private List<CAMShapeTool> list_1 = new();

        private List<List<CAMShapeTool>> list_2 = new();

        private bool bool_6;

        private AutoCommonCutPartCutOrderPostEventHandler autoCommonCutPartCutOrderPostEventHandler_0;

        [CompilerGenerated]
        private CommonEnums.ManualCommonCutType manualCommonCutType_0;

        [CompilerGenerated]
        private CommonEnums.ManualCommonCutLevel manualCommonCutLevel_0;

        public CommonEnums.ManualCommonCutType ManualCommonCutType
        {
            [CompilerGenerated]
            get
            {
                return manualCommonCutType_0;
            }
            [CompilerGenerated]
            set
            {
                manualCommonCutType_0 = value;
            }
        }

        public CommonEnums.ManualCommonCutLevel ManualCommonCutLevel
        {
            [CompilerGenerated]
            get
            {
                return manualCommonCutLevel_0;
            }
            [CompilerGenerated]
            set
            {
                manualCommonCutLevel_0 = value;
            }
        }

        public event AutoCommonCutPartCutOrderPostEventHandler AutoCommonCutEventHandler
        {
            add
            {
                AutoCommonCutPartCutOrderPostEventHandler autoCommonCutPartCutOrderPostEventHandler = autoCommonCutPartCutOrderPostEventHandler_0;
                AutoCommonCutPartCutOrderPostEventHandler autoCommonCutPartCutOrderPostEventHandler2;
                do
                {
                    autoCommonCutPartCutOrderPostEventHandler2 = autoCommonCutPartCutOrderPostEventHandler;
                    AutoCommonCutPartCutOrderPostEventHandler value2 = (AutoCommonCutPartCutOrderPostEventHandler)Delegate.Combine(autoCommonCutPartCutOrderPostEventHandler2, value);
                    autoCommonCutPartCutOrderPostEventHandler = Interlocked.CompareExchange(ref autoCommonCutPartCutOrderPostEventHandler_0, value2, autoCommonCutPartCutOrderPostEventHandler2);
                }
                while ((object)autoCommonCutPartCutOrderPostEventHandler != autoCommonCutPartCutOrderPostEventHandler2);
            }
            remove
            {
                AutoCommonCutPartCutOrderPostEventHandler autoCommonCutPartCutOrderPostEventHandler = autoCommonCutPartCutOrderPostEventHandler_0;
                AutoCommonCutPartCutOrderPostEventHandler autoCommonCutPartCutOrderPostEventHandler2;
                do
                {
                    autoCommonCutPartCutOrderPostEventHandler2 = autoCommonCutPartCutOrderPostEventHandler;
                    AutoCommonCutPartCutOrderPostEventHandler value2 = (AutoCommonCutPartCutOrderPostEventHandler)Delegate.Remove(autoCommonCutPartCutOrderPostEventHandler2, value);
                    autoCommonCutPartCutOrderPostEventHandler = Interlocked.CompareExchange(ref autoCommonCutPartCutOrderPostEventHandler_0, value2, autoCommonCutPartCutOrderPostEventHandler2);
                }
                while ((object)autoCommonCutPartCutOrderPostEventHandler != autoCommonCutPartCutOrderPostEventHandler2);
            }
        }

        public override void Execute()
        {
            if (CanExecute())
            {
                if (CurrentCanvas.DataModel.SelectedCount == 0)
                {
                    _ = CurrentCanvas.ShowCommandMessage(CommonFunction.GetUIMessage("SELECTION_ERROR_SELECTSHAPE"), CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxIcon.Error);
                    CurrentCanvas.SetCommand(new NoneCommand());
                    return;
                }
                ManualCommonCutType = CommonEnums.ManualCommonCutType.MovementFirst;
                ManualCommonCutLevel = CommonEnums.ManualCommonCutLevel.MultipleLines;
                CurrentOperationStatus = CommandEnums.CommandStatus.CommonCutEdgeSelect;
                method_3();
                CurrentCanvas.SetCurrentOperationStatus(CurrentOperationStatus);
            }
        }

        public override void Execute(UnitPoint mousePoint, CommandEnums.CommandSenderType commandSenderType)
        {
            if (!CanExecute())
            {
                return;
            }
            MousePoint = mousePoint;
            switch (commandSenderType)
            {
                case CommandEnums.CommandSenderType.MouseMove:
                    if (CurrentOperationStatus == CommandEnums.CommandStatus.CommonCutEdgeSelected)
                    {
                        if (!bool_3)
                        {
                            method_4();
                            bool_3 = true;
                        }
                        else
                        {
                            method_5();
                        }
                    }
                    break;
                case CommandEnums.CommandSenderType.MouseUp:
                    method_0();
                    break;
            }
            CurrentCanvas.DoInvalidate();
            CurrentCanvas.SetCurrentOperationStatus(CurrentOperationStatus);
        }

        public override void Execute(UnitPoint mousePoint, List<IDrawObject> hitList, CommandEnums.CommandSenderType commandSenderType)
        {
            Execute(mousePoint, commandSenderType);
        }

        public override void Cancel()
        {
            if (CurrentOperationStatus != CommandEnums.CommandStatus.CommonCutEdgeSelect)
            {
                UndoRedoCommand undoRedoCommand = new(CommonEnums.eCommandType.Undo);
                undoRedoCommand.CurrentCanvas = CurrentCanvas;
                UndoRedoCommand undoRedoCommand2 = undoRedoCommand;
                undoRedoCommand2.Execute();
            }
        }

        private void method_0()
        {
            switch (CurrentOperationStatus)
            {
                case CommandEnums.CommandStatus.CommonCutEdgeSelect:
                    {
                        if (!(CurrentCanvas is CamCanvas wpfcamCanvas_))
                        {
                            break;
                        }
                        IDrawObject drawObject = CurrentCanvas.DataModel.SelectedObjects.ToList().First();
                        CAMShapeTool camshapeTool_ = drawObject as CAMShapeTool;
                        if (!method_1(wpfcamCanvas_, camshapeTool_))
                        {
                            break;
                        }
                        if (CurrentCanvas.DataModel.SelectedObjects.Any((IDrawObject idrawObject_0) => (idrawObject_0 as CAMShapeTool).CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId))
                        {
                            List<CAMShapeTool> list = CurrentCanvas.DataModel.SelectedObjects.Cast<CAMShapeTool>().ToList();
                            List<int> list2 = list.Select((CAMShapeTool cAMShapeTool) => cAMShapeTool.CommoncutGroupId).Distinct().ToList();
                            if (list2 == null)
                            {
                                break;
                            }
                            if (list2.Count > 1)
                            {
                                _ = CurrentCanvas.ShowCommandMessage(CommonFunction.GetUIMessage("INVALID_SHAPES_FOR_RECTANGULAR_COMMON_CUT"), CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxIcon.Error);
                                CurrentCanvas.SetCommand(new NoneCommand());
                                CurrentCanvas.DataModel.RemoveSelectedObjects();
                                break;
                            }
                            List<string> list3 = list.Select((CAMShapeTool cAMShapeTool) => cAMShapeTool.Id).Distinct().ToList();
                            if (list3 == null)
                            {
                                break;
                            }
                            if (list3.Count > 1)
                            {
                                _ = CurrentCanvas.ShowCommandMessage(CommonFunction.GetUIMessage("INVALID_SHAPES_FOR_RECTANGULAR_COMMON_CUT"), CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxIcon.Error);
                                CurrentCanvas.SetCommand(new NoneCommand());
                                CurrentCanvas.DataModel.RemoveSelectedObjects();
                                break;
                            }
                            bool flag = false;
                            foreach (CAMShapeTool item in list)
                            {
                                if (flag = method_2(item, wpfcamCanvas_))
                                {
                                    camshapeTool_0 = item.Clone() as CAMShapeTool;
                                    break;
                                }
                            }
                            if (!flag)
                            {
                                break;
                            }
                            list_0.Clear();
                            list_0.AddRange(list);
                            CurrentOperationStatus = CommandEnums.CommandStatus.CommonCutEdgeSelected;
                        }
                        else
                        {
                            if (!method_2(camshapeTool_, wpfcamCanvas_))
                            {
                                break;
                            }
                            CurrentOperationStatus = CommandEnums.CommandStatus.CommonCutEdgeSelected;
                        }
                        if (!bool_3)
                        {
                            method_4();
                            bool_3 = true;
                        }
                        break;
                    }
                case CommandEnums.CommandStatus.CommonCutEdgeSelected:
                    if (bool_3)
                    {
                        method_6();
                    }
                    CurrentOperationStatus = CommandEnums.CommandStatus.None;
                    break;
            }
        }

        private bool method_1(CamCanvas wpfcamCanvas_0, CAMShapeTool camshapeTool_1)
        {
            if (wpfcamCanvas_0.ToolPath.FindLeadPointIndex(camshapeTool_1.CAMShapeParam.ClosedShapeOuterLayer) != -1)
            {
                _ = CurrentCanvas.ShowCommandMessage(CommonFunction.GetUIMessage("COMMONCUT_FAIL_LEAD_ALREADY_EXISTS"), CommonFunction.GetUIMessage("COMMONCUT_FAIL"), MessageBoxIcon.Information);
                return false;
            }
            if (LeadHelper.HasMicroJoint(camshapeTool_1.CAMShapeParam.ClosedShapeOuterLayer))
            {
                _ = CurrentCanvas.ShowCommandMessage(CommonFunction.GetUIMessage("COMMONCUT_FAIL_HAS_MICROJOINT"), CommonFunction.GetUIMessage("COMMONCUT_FAIL"), MessageBoxIcon.Information);
                return false;
            }
            if (BevelShapeHelper.HasAnyBevelCloseShapeForCommonCut(camshapeTool_1))
            {
                _ = CurrentCanvas.ShowCommandMessage(CommonFunction.GetUIMessage("COMMONCUT_FAIL_HAS_BEVEL"), CommonFunction.GetUIMessage("COMMONCUT_FAIL"), MessageBoxIcon.Information);
                return false;
            }
            return true;
        }

        private bool method_2(CAMShapeTool camshapeTool_1, CamCanvas wpfcamCanvas_0)
        {
            if (camshapeTool_1 == null)
            {
                return false;
            }
            LineTool[] array = camshapeTool_1.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.OfType<LineTool>().ToArray();
            int num = 0;
            while (true)
            {
                if (num < array.Length)
                {
                    LineTool lineTool = array[num];
                    if (lineTool != null && lineTool.PointInObject(wpfcamCanvas_0, MousePoint))
                    {
                        break;
                    }
                    num++;
                    continue;
                }
                return false;
            }
            int_5 = num;
            return true;
        }

        private void method_3()
        {
            shapesMatrix_0 = new ShapesMatrix();
            List<IDrawObject> list = CurrentCanvas.DataModel.SelectedObjects.ToList();
            if (list.Count == 0)
            {
                CurrentCanvas.SetCommand(new NoneCommand());
            }
            else if (!(CurrentCanvas is CadCanvas))
            {
                bool_3 = false;
                CurrentOperationStatus = CommandEnums.CommandStatus.CommonCutEdgeSelect;
            }
        }

        private void method_4()
        {
            CAMShapeTool cAMShapeTool = null;
            shapesMatrix_0 = new ShapesMatrix();
            List<IDrawObject> list_0 = CurrentCanvas.DataModel.SelectedObjects.ToList();
            if (list_0.Count == 0)
            {
                CurrentCanvas.SetCommand(new NoneCommand());
            }
            else
            {
                if (CurrentCanvas is CadCanvas)
                {
                    return;
                }
                CamCanvas wPFCamCanvas = CurrentCanvas as CamCanvas;
                if (list_0.Any((IDrawObject idrawObject_0) => (idrawObject_0 as CAMShapeTool).CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId))
                {
                    List<CAMShapeTool> list = list_0.Cast<CAMShapeTool>().ToList();
                    List<int> list2 = list.Select((CAMShapeTool camshapeTool_1) => camshapeTool_1.CommoncutGroupId).Distinct().ToList();
                    if (list2 == null)
                    {
                        return;
                    }
                    if (list2.Count > 1)
                    {
                        _ = CurrentCanvas.ShowCommandMessage(CommonFunction.GetUIMessage("INVALID_SHAPES_FOR_RECTANGULAR_COMMON_CUT"), CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxIcon.Error);
                        CurrentCanvas.SetCommand(new NoneCommand());
                        CurrentCanvas.DataModel.RemoveSelectedObjects();
                        return;
                    }
                    List<string> list3 = list.Select((CAMShapeTool camshapeTool_1) => camshapeTool_1.Id).Distinct().ToList();
                    if (list3 == null)
                    {
                        return;
                    }
                    if (list3.Count > 1)
                    {
                        _ = CurrentCanvas.ShowCommandMessage(CommonFunction.GetUIMessage("INVALID_SHAPES_FOR_RECTANGULAR_COMMON_CUT"), CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxIcon.Error);
                        CurrentCanvas.SetCommand(new NoneCommand());
                        CurrentCanvas.DataModel.RemoveSelectedObjects();
                        return;
                    }
                    bool_6 = true;
                    cAMShapeTool = list.First();
                    if (cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.smethod_2(0.01))
                    {
                        bool_5 = true;
                    }
                    if (cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.smethod_3(0.01))
                    {
                        bool_4 = true;
                    }
                    using (List<CAMShapeTool>.Enumerator enumerator = list.GetEnumerator())
                    {
                        while (enumerator.MoveNext())
                        {
                            Predicate<LeadPoint> predicate = null;
                            CAMShapeTool shape = enumerator.Current;
                            ToolPath toolPath = wPFCamCanvas.ToolPath;
                            predicate = (LeadPoint leadPoint_0) => leadPoint_0.CamShape != null && leadPoint_0.CamShape.UniqueID == shape.UniqueID;
                            toolPath.RemoveAll(predicate);
                        }
                    }
                    list.ForEach((CAMShapeTool camshapeTool_1) =>
                    {
                        this.list_1.Add(camshapeTool_1.Clone() as CAMShapeTool);
                    });
                    camshapeTool_0 = smethod_43(camshapeTool_0.Clone() as CAMShapeTool, 3);
                    CAMShapeTool cAMShapeTool2 = list_0.First() as CAMShapeTool;
                    GeneratedCurveAddRemoveHelper.RemoveGeneratedCurves(cAMShapeTool);
                    string string_ = Convert.ToString(cAMShapeTool2.Data);
                    IPartInfo partInfoFromData = PartPanelHelper.GetPartInfoFromData(string_, wPFCamCanvas);
                    if (partInfoFromData == null)
                    {
                        return;
                    }
                    partInfoFromData.UpdateNestedPartQuantity(-this.list_1.Count, wPFCamCanvas.CurrentSheetReplicateCount);
                    int_4 = PartPanelHelper.GetRemainingShapeCount(partInfoFromData, wPFCamCanvas.CurrentSheetReplicateCount);
                    CurrentCanvas.DataModel.BackgroundLayer.DeleteAll();
                    CurrentCanvas.DataModel.DeleteSelectedObjects();
                    Configuration configuration = Configuration.GetConfiguration();
                    double num = configuration.SheetWidth - configuration.SheetLeftMargin - configuration.SheetRightMargin;
                    double num2 = configuration.SheetHeight - configuration.SheetTopMargin - configuration.SheetBottomMargin;
                    double sheetLeftMargin = configuration.SheetLeftMargin;
                    double sheetTopMargin = configuration.SheetTopMargin;
                    rectangleF_1 = new RectangleF(sheetLeftMargin, sheetTopMargin, num, num2);
                    rectangleF_0 = RectangleF.Empty;
                    bool_3 = true;
                    if (ManualCommonCutType == CommonEnums.ManualCommonCutType.MovementFirst)
                    {
                        CAMShapeTool cAMShapeTool3 = camshapeTool_0.Clone() as CAMShapeTool;
                        LineTool lineTool_ = cAMShapeTool3.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.OfType<LineTool>().ElementAt(int_5);
                        List<CAMShapeTool> list_1 = list_0.Cast<CAMShapeTool>().ToList();
                        double_4 = smethod_10(list_1, lineTool_, bool_7: true);
                        double_5 = smethod_10(list_1, lineTool_, bool_7: false);
                    }
                    List<IDrawObject> list4 = new();
                    foreach (CAMShapeTool item in list)
                    {
                        list4.AddRange(item.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.Where((IDrawObject idrawObject_0) => idrawObject_0.ObjectType == CommonEnums.eShape.Line && idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.Cutting).ToList());
                    }
                    list4 = ShapeHelper.ArrangeShapesInContinuousOrder(list4, CommonEnums.eArc3PDirection.kCW);
                    int num3 = 0;
                    while (true)
                    {
                        if (num3 < list4.Count)
                        {
                            IDrawObject drawObject = list4[num3];
                            if (drawObject is LineTool && drawObject.PointInObject(wPFCamCanvas, MousePoint))
                            {
                                break;
                            }
                            num3++;
                            continue;
                        }
                        return;
                    }
                    int_5 = num3;
                    return;
                }
                bool_6 = false;
                cAMShapeTool = list_0.First() as CAMShapeTool;
                GeneratedCurveAddRemoveHelper.RemoveGeneratedCurves(cAMShapeTool);
                if (cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.smethod_2(0.01))
                {
                    bool_5 = true;
                }
                if (cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.smethod_3(0.01))
                {
                    bool_4 = true;
                }
                CAMShapeTool cAMShapeTool4 = cAMShapeTool.Clone() as CAMShapeTool;
                cAMShapeTool = cAMShapeTool4;
                camshapeTool_0 = cAMShapeTool;
                wPFCamCanvas.ToolPath.RemoveAll((LeadPoint leadPoint_0) => leadPoint_0.CamShape != null && leadPoint_0.CamShape.UniqueID == (list_0.First() as CAMShapeTool).UniqueID);
                camshapeTool_0 = smethod_43(camshapeTool_0.Clone() as CAMShapeTool, 3);
                CAMShapeTool cAMShapeTool5 = list_0.First() as CAMShapeTool;
                string string_2 = Convert.ToString(cAMShapeTool5.Data);
                IPartInfo partInfoFromData2 = PartPanelHelper.GetPartInfoFromData(string_2, wPFCamCanvas);
                if (partInfoFromData2 != null)
                {
                    partInfoFromData2.UpdateNestedPartQuantity(-1, wPFCamCanvas.CurrentSheetReplicateCount);
                    int_4 = PartPanelHelper.GetRemainingShapeCount(partInfoFromData2, wPFCamCanvas.CurrentSheetReplicateCount);
                    CurrentCanvas.DataModel.BackgroundLayer.DeleteAll();
                    CurrentCanvas.DataModel.DeleteSelectedObjects();
                    Configuration configuration2 = Configuration.GetConfiguration();
                    double num4 = configuration2.SheetWidth - configuration2.SheetLeftMargin - configuration2.SheetRightMargin;
                    double num5 = configuration2.SheetHeight - configuration2.SheetTopMargin - configuration2.SheetBottomMargin;
                    double sheetLeftMargin2 = configuration2.SheetLeftMargin;
                    double sheetTopMargin2 = configuration2.SheetTopMargin;
                    rectangleF_1 = new RectangleF(sheetLeftMargin2, sheetTopMargin2, num4, num5);
                    rectangleF_0 = RectangleF.Empty;
                    bool_3 = true;
                    if (ManualCommonCutType == CommonEnums.ManualCommonCutType.MovementFirst)
                    {
                        CAMShapeTool cAMShapeTool6 = camshapeTool_0.Clone() as CAMShapeTool;
                        LineTool lineTool_2 = cAMShapeTool6.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.OfType<LineTool>().ElementAt(int_5);
                        double_4 = smethod_9(cAMShapeTool6.CAMShapeParam.ClosedShapeOuterLayer, lineTool_2, bool_7: true);
                        double_5 = smethod_9(cAMShapeTool6.CAMShapeParam.ClosedShapeOuterLayer, lineTool_2, bool_7: false);
                    }
                }
            }
        }

        private void method_5()
        {
            try
            {
                if (!method_8(shapesMatrix_0))
                {
                    return;
                }
                if (bool_6)
                {
                    if (list_2.Count <= 0)
                    {
                        return;
                    }
                    CurrentCanvas.DataModel.BackgroundLayer.DeleteAll();
                    int num = 0;
                    {
                        foreach (List<CAMShapeTool> item in list_2)
                        {
                            if (item.Count == 0)
                            {
                                continue;
                            }
                            num += item.Count;
                            if (num <= int_4)
                            {
                                item.ForEach((CAMShapeTool camshapeTool_1) =>
                                {
                                    CurrentCanvas.DataModel.AddObject(CurrentCanvas.DataModel.BackgroundLayer, camshapeTool_1.Clone());
                                });
                            }
                        }
                        return;
                    }
                }
                if (list_1.Count > 0)
                {
                    CurrentCanvas.DataModel.BackgroundLayer.DeleteAll();
                    list_1.ForEach((CAMShapeTool camshapeTool_1) =>
                    {
                        CurrentCanvas.DataModel.AddObject(CurrentCanvas.DataModel.BackgroundLayer, camshapeTool_1.Clone());
                    });
                }
            }
            catch (Exception exception_)
            {
                ExceptionHelper.LogError(exception_);
                CurrentCanvas.DataModel.BackgroundLayer.DeleteAll();
                shapesMatrix_0.ShapesMatrixEntries.Clear();
            }
        }

        private void method_6()
        {
            CurrentCanvas.DataModel.BackgroundLayer.DeleteAll();
            if (CurrentCanvas is CamCanvas)
            {
                if (bool_6)
                {
                    if (list_2.Count > 0)
                    {
                        int num = 0;
                        List<CAMShapeTool> list = new();
                        foreach (List<CAMShapeTool> item in list_2)
                        {
                            if (item.Count != 0)
                            {
                                num += item.Count;
                                if (num <= int_4)
                                {
                                    list.AddRange(item);
                                }
                            }
                        }
                        if (list.Count > 0)
                        {
                            CurrentCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
                            List<CAMShapeTool> shapesInCuttingOrder = CuttingOrderHelper.GetShapesInCuttingOrder(list);
                            CurrentCanvas.DataModel.RectangularCommonCutObjects(shapesInCuttingOrder);
                            CommonCutBySelectionCommand commonCutBySelectionCommand = new();
                            foreach (CAMShapeTool item2 in shapesInCuttingOrder)
                            {
                                List<IDrawObject> list2 = item2.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.CloneWithSameId();
                                GeneratedCurveAddRemoveHelper.RemoveGeneratedCurves(item2);
                                CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoShapeModify(item2.UniqueID, item2.CAMShapeParam.ClosedShapeOuterLayer.Id, list2));
                            }
                            commonCutBySelectionCommand.ProcessCommoncutLinesByLengthForMoveLead(shapesInCuttingOrder);
                            int int_0 = ApplicationExtensions.GetNextBaseIndex();
                            shapesInCuttingOrder.ForEach((CAMShapeTool camshapeTool_0) =>
                            {
                                camshapeTool_0.IsSelected = false;
                                camshapeTool_0.CommoncutGroupId = int_0;
                            });
                            CamCanvas wPFCamCanvas = CurrentCanvas as CamCanvas;
                            PartPanelHelper.GetPartInfoFromData(camshapeTool_0.Data.ToString(), wPFCamCanvas)?.UpdateNestedPartQuantity(shapesInCuttingOrder.Count, wPFCamCanvas.CurrentSheetReplicateCount);
                            CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
                        }
                    }
                }
                else if (list_1.Count > 0)
                {
                    CurrentCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
                    List<CAMShapeTool> shapesInCuttingOrder2 = CuttingOrderHelper.GetShapesInCuttingOrder(list_1);
                    CurrentCanvas.DataModel.RectangularCommonCutObjects(shapesInCuttingOrder2);
                    CommonCutBySelectionCommand commonCutBySelectionCommand2 = new();
                    foreach (CAMShapeTool item3 in shapesInCuttingOrder2)
                    {
                        List<IDrawObject> list3 = item3.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.CloneWithSameId();
                        GeneratedCurveAddRemoveHelper.RemoveGeneratedCurves(item3);
                        CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoShapeModify(item3.UniqueID, item3.CAMShapeParam.ClosedShapeOuterLayer.Id, list3));
                    }
                    commonCutBySelectionCommand2.ProcessCommoncutLinesByLengthForMoveLead(shapesInCuttingOrder2);
                    int int_1 = ApplicationExtensions.GetNextBaseIndex();
                    shapesInCuttingOrder2.ForEach((CAMShapeTool camshapeTool_0) =>
                    {
                        camshapeTool_0.IsSelected = false;
                        camshapeTool_0.CommoncutGroupId = int_1;
                    });
                    CamCanvas wPFCamCanvas2 = CurrentCanvas as CamCanvas;
                    PartPanelHelper.GetPartInfoFromData(camshapeTool_0.Data.ToString(), wPFCamCanvas2)?.UpdateNestedPartQuantity(shapesInCuttingOrder2.Count, wPFCamCanvas2.CurrentSheetReplicateCount);
                    CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
                }
            }
            CurrentCanvas.SetCommand(new NoneCommand());
        }

        private bool method_7()
        {
            UnitPoint unitPoint_ = smethod_42(rectangleF_1, MousePoint);
            RectangleF rectangleF_ = smethod_12(camshapeTool_0, unitPoint_);
            if (bool_6)
            {
                rectangleF_ = smethod_13(unitPoint_);
            }
            if (!rectangleF_.Equals(rectangleF_0))
            {
                if (!rectangleF_1.ContainsIn4Precision(rectangleF_))
                {
                    rectangleF_ = smethod_41(rectangleF_1, rectangleF_);
                }
                rectangleF_0 = rectangleF_;
                if (bool_6)
                {
                    RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(list_0);
                    int_6 = Convert.ToInt32(rectangleF_0.Height / boundingRectangle.Height);
                    int_7 = Convert.ToInt32(rectangleF_0.Width / boundingRectangle.Width);
                }
                else
                {
                    int_6 = Convert.ToInt32(rectangleF_0.Height / camshapeTool_0.BoundingBox.Height);
                    int_7 = Convert.ToInt32(rectangleF_0.Width / camshapeTool_0.BoundingBox.Width);
                }
                return true;
            }
            return false;
        }

        private bool method_8(ShapesMatrix shapesMatrix_1)
        {
            switch (ManualCommonCutLevel)
            {
                default:
                    return false;
                case CommonEnums.ManualCommonCutLevel.MultipleLines:
                    if (bool_6)
                    {
                        return method_11(list_1);
                    }
                    return method_10();
                case CommonEnums.ManualCommonCutLevel.SingleLine:
                    return method_14(shapesMatrix_1);
            }
        }

        private bool method_10()
        {
            if (!method_7())
            {
                return false;
            }
            list_1.Clear();
            list_1.Add(camshapeTool_0);
            RectangleF rectangleF_ = rectangleF_0;
            rectangleF_.Inflate(1.0, 1.0);
            method_12(0, 1, list_1.Last(), rectangleF_, bool_7: false);
            return true;
        }

        private bool method_11(List<CAMShapeTool> list_3)
        {
            if (!method_7())
            {
                return false;
            }
            list_2.Clear();
            list_2.Add(list_3.ToList());
            RectangleF rectangleF_ = rectangleF_0;
            rectangleF_.Inflate(1.0, 1.0);
            List<CAMShapeTool> list_4 = list_2.Last();
            int num = 1;
            List<CAMShapeTool> list = list_2.Last();
            for (int i = 0; i < int_6; i++)
            {
                for (int j = num; j < int_7; j++)
                {
                    method_13(i, list_4, rectangleF_);
                    list_4 = list_2.Last();
                    if (j == 0)
                    {
                        list = list_2.Last();
                    }
                }
                num = 0;
                list_4 = list;
            }
            return true;
        }

        private void method_12(int int_8, int int_9, CAMShapeTool camshapeTool_1, RectangleF rectangleF_2, bool bool_7)
        {
            CAMShapeTool cAMShapeTool = camshapeTool_1.Clone() as CAMShapeTool;
            Configuration configurationSettings = CurrentCanvas.ConfigurationSettings;
            List<IDrawObject> list = cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.Where((IDrawObject idrawObject_0) => idrawObject_0.ObjectType == CommonEnums.eShape.Line).ToList();
            IDrawObject item = list[int_5];
            list = list.OrderByDescending((IDrawObject idrawObject_0) => (idrawObject_0.ShapeParam as LineParameter).Length).ToList();
            int int_10 = list.IndexOf(item);
            List<int> list2 = new();
            if (int_10 != -1)
            {
                list2.Add(int_10);
                list2.AddRange(from num2 in Enumerable.Range(0, list.Count)
                               where num2 != int_10
                               select num2);
            }
            else
            {
                list2.AddRange(Enumerable.Range(0, list.Count));
            }
            List<IDrawObject> list_ = smethod_3(cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects);
            bool flag = false;
            foreach (int item2 in list2)
            {
                IDrawObject drawObject = list[item2];
                RectangleF rectangleF = method_22(int_8);
                RectangleF rectangleF2 = rectangleF;
                rectangleF2.Inflate(1.0, 1.0);
                foreach (CommonCutType item3 in method_16(cAMShapeTool, drawObject as LineTool))
                {
                    CAMShapeTool modifiedShape = item3.ModifiedShape;
                    CloseShapeTool closeShapeTool = CloseShapeTool.GetClosedShape(modifiedShape.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects, configurationSettings.ToleranceValue, bool_0: false, bool_1: false).FirstOrDefault();
                    if (closeShapeTool == null)
                    {
                        continue;
                    }
                    closeShapeTool.FamilyId = modifiedShape.CAMShapeParam.ClosedShapeOuterLayer.FamilyId;
                    modifiedShape.CAMShapeParam.ClosedShapeOuterLayer = closeShapeTool;
                    if (!rectangleF_2.ContainsIn4Precision(closeShapeTool.BoundingBox) || !rectangleF2.ContainsIn4Precision(closeShapeTool.BoundingBox))
                    {
                        continue;
                    }
                    if (list_1.Count >= int_4)
                    {
                        break;
                    }
                    if (!method_28(modifiedShape.BoundingBoxCenter) && !method_32(closeShapeTool))
                    {
                        HashSet<string> hashSet_ = new();
                        HashSet<string> hashSet_2 = new();
                        List<string> list_2 = new();
                        modifiedShape = modifiedShape.Clone() as CAMShapeTool;
                        if (method_35(closeShapeTool, ref list_2))
                        {
                            list_1.Add(modifiedShape);
                            flag = true;
                            break;
                        }
                    }
                }
                if (flag)
                {
                    break;
                }
            }
            if (list_1.Count >= int_4)
            {
                return;
            }
            int_9++;
            CAMShapeTool camshapeTool_2 = list_1.Last();
            if (int_9 >= int_7)
            {
                int_8++;
                if (int_8 >= int_6)
                {
                    return;
                }
                int num = list_1.Count - int_7;
                if (num < 0 || num > list_1.Count - 1)
                {
                    return;
                }
                int_9 = 0;
                camshapeTool_2 = list_1[num];
            }
            method_12(int_8, int_9, camshapeTool_2, rectangleF_2, bool_7);
        }

        private void method_13(int int_8, List<CAMShapeTool> list_3, RectangleF rectangleF_2)
        {
            int int_10 = 0;
            list_2.ForEach((List<CAMShapeTool> list5) =>
            {
                int_10 += list5.Count;
            });
            Configuration configurationSettings = CurrentCanvas.ConfigurationSettings;
            List<IDrawObject> list = new();
            foreach (CAMShapeTool item2 in list_3)
            {
                list.AddRange(item2.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.Where((IDrawObject idrawObject_0) => idrawObject_0.ObjectType == CommonEnums.eShape.Line && idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.Cutting).ToList());
            }
            list = ShapeHelper.ArrangeShapesInContinuousOrder(list, CommonEnums.eArc3PDirection.kCW);
            IDrawObject item = list[int_5];
            list = list.OrderByDescending((IDrawObject idrawObject_0) => (idrawObject_0.ShapeParam as LineParameter).Length).ToList();
            int int_11 = list.IndexOf(item);
            List<int> list2 = new();
            if (int_11 != -1)
            {
                list2.Add(int_11);
                list2.AddRange(from num in Enumerable.Range(0, list.Count)
                               where num != int_11
                               select num);
            }
            else
            {
                list2.AddRange(Enumerable.Range(0, list.Count));
            }
            List<IDrawObject> list_4 = new();
            list_3.ForEach((CAMShapeTool camshapeTool_0) =>
            {
                list_4.AddRange(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.Where((IDrawObject idrawObject_0) => idrawObject_0.OperationMode.Mode != CommonEnums.eOperationMode.CommoncutIgnore && idrawObject_0.OperationMode.Mode != CommonEnums.eOperationMode.CommonCutConsider).ToList());
            });
            List<IDrawObject> list_5 = smethod_3(list_4);
            bool flag = false;
            bool flag2 = false;
            RectangleF rectangleF = method_23(int_8);
            RectangleF rectangleF2 = rectangleF;
            rectangleF2.Inflate(1.0, 1.0);
            foreach (int item3 in list2)
            {
                IDrawObject drawObject = list[item3];
                List<List<CAMShapeTool>> list3 = new();
                list3 = method_17(list_3, drawObject as LineTool);
                foreach (List<CAMShapeTool> item4 in list3)
                {
                    if (item4.Count < list_3.Count)
                    {
                        continue;
                    }
                    List<CAMShapeTool> list4 = new();
                    foreach (CAMShapeTool item5 in item4)
                    {
                        CAMShapeTool cAMShapeTool = item5;
                        CloseShapeTool closeShapeTool = CloseShapeTool.GetClosedShape(cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects, configurationSettings.ToleranceValue, bool_0: false, bool_1: false).FirstOrDefault();
                        if (closeShapeTool != null)
                        {
                            cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer = closeShapeTool;
                            list4.Add(cAMShapeTool);
                        }
                    }
                    RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(list4);
                    if (!rectangleF_2.ContainsIn4Precision(boundingRectangle) || !rectangleF2.ContainsIn4Precision(boundingRectangle))
                    {
                        continue;
                    }
                    if (int_10 < int_4)
                    {
                        if (!method_29(list4) && !method_34(list4))
                        {
                            List<CAMShapeTool> list_6 = new();
                            list4.ForEach((CAMShapeTool camshapeTool_0) =>
                            {
                                list_6.Add(camshapeTool_0.Clone() as CAMShapeTool);
                            });
                            HashSet<string> hashSet_ = new();
                            HashSet<string> hashSet_2 = new();
                            List<string> list_7 = new();
                            if (method_36(list4, ref list_7))
                            {
                                list_2.Add(list_6);
                                flag = true;
                                break;
                            }
                        }
                        continue;
                    }
                    flag2 = true;
                    break;
                }
                if (flag || flag2)
                {
                    break;
                }
            }
            foreach (List<CAMShapeTool> item6 in list_2.ToList())
            {
                if (item6.Count == 0)
                {
                    list_2.Remove(item6);
                }
            }
        }

        private bool method_14(ShapesMatrix shapesMatrix_1)
        {
            if (shapesMatrix_1.ShapesMatrixEntries.Count > 0)
            {
                int num = shapesMatrix_1.ShapesMatrixEntries.FindIndex((ShapesMatrixEntry shapesMatrixEntry_0) => shapesMatrixEntry_0.AssociatedCloseShape.IsPointInside(MousePoint));
                if (num != -1)
                {
                    int num2 = shapesMatrix_1.ShapesMatrixEntries.Count - (num + 1);
                    if (num2 > 0)
                    {
                        shapesMatrix_1.ShapesMatrixEntries.RemoveRange(num + 1, num2);
                    }
                    return true;
                }
            }
            else
            {
                NormalCommonCut normalCommonCut = new();
                normalCommonCut.ModifiedShape = camshapeTool_0.Clone() as CAMShapeTool;
                normalCommonCut.OriginalShape = camshapeTool_0.Clone() as CAMShapeTool;
                NormalCommonCut commonCutType_ = normalCommonCut;
                shapesMatrix_0.AddShapesMatrixEntry(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.CenterOfGravityPoint, new List<string>(), camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer, camshapeTool_0, commonCutType_);
            }
            CAMShapeTool associatedCamShape = shapesMatrix_1.ShapesMatrixEntries.Last().AssociatedCamShape;
            bool bool_ = associatedCamShape.CAMShapeParam.CommonCutObjects.Count > 0;
            RectangleF rectangleF_ = rectangleF_0;
            rectangleF_.Inflate(1.0, 1.0);
            method_15(shapesMatrix_1.ShapesMatrixEntries.Last().CommonCutType, shapesMatrix_1, bool_);
            return true;
        }

        private void method_15(CommonCutType commonCutType_0, ShapesMatrix shapesMatrix_1, bool bool_7)
        {
            CAMShapeTool camshapeTool_0 = commonCutType_0.ModifiedShape;
            UnitPoint centerOfGravityPoint = camshapeTool_0.CenterOfGravityPoint;
            List<CommonCutType> list = new();
            Configuration configurationSettings = CurrentCanvas.ConfigurationSettings;
            IEnumerable<LineTool> source = camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.OfType<LineTool>();
            LightLineParameter travLightLine = LightLineParameter.NewLine(new LineParameter(centerOfGravityPoint, MousePoint));
            source = source.Where((LineTool lineTool_0) =>
            {
                LightLineParameter lightLineParameter_ = LightLineParameter.NewLine(lineTool_0.LineParam);
                return LineLineIntersectionOnly(lightLineParameter_, travLightLine, camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer) == IntersectionDetectionHelper.IntersectionResult.Intersection;
            }).ToList();
            List<IDrawObject> list_ = smethod_3(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects);
            foreach (LineTool item in source)
            {
                foreach (CommonCutType item2 in method_16(camshapeTool_0, item))
                {
                    CAMShapeTool modifiedShape = item2.ModifiedShape;
                    CloseShapeTool closeShapeTool = CloseShapeTool.GetClosedShape(modifiedShape.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects, configurationSettings.ToleranceValue, bool_0: false, bool_1: false).FirstOrDefault();
                    if (closeShapeTool == null)
                    {
                        continue;
                    }
                    closeShapeTool.FamilyId = modifiedShape.CAMShapeParam.ClosedShapeOuterLayer.FamilyId;
                    modifiedShape.CAMShapeParam.ClosedShapeOuterLayer = closeShapeTool;
                    RectangleF boundingBox = closeShapeTool.BoundingBox;
                    boundingBox.Inflate(CommonConstants.DigitOneTolerance, CommonConstants.DigitOneTolerance);
                    if (!boundingBox.ContainsIn4Precision(MousePoint.X, MousePoint.Y))
                    {
                        continue;
                    }
                    if (shapesMatrix_1.ShapesMatrixEntries.Count >= int_4)
                    {
                        break;
                    }
                    if ((!shapesMatrix_1.CheckIsAllotedCenterPoint(closeShapeTool.CenterOfGravityPoint) || !shapesMatrix_1.CheckIsAllotedLocation(new UnitPoint(closeShapeTool.CurrentLocation.Location))) && (ManualCommonCutType == CommonEnums.ManualCommonCutType.MovementFirst || !shapesMatrix_1.IsIntersectWithEntries(closeShapeTool)))
                    {
                        HashSet<string> hashSet_ = new();
                        bool bool_8 = ManualCommonCutType != CommonEnums.ManualCommonCutType.MovementFirst;
                        HashSet<string> hashSet_2 = new();
                        List<string> list_2 = new();
                        modifiedShape = modifiedShape.Clone() as CAMShapeTool;
                        if (smethod_21(shapesMatrix_1.ShapesMatrixEntries, closeShapeTool, ref hashSet_, ref hashSet_2, ref list_2, bool_8, bool_7))
                        {
                            list.Add(item2);
                            item2.Parent = commonCutType_0;
                            shapesMatrix_1.AddShapesMatrixEntry(closeShapeTool.CenterOfGravityPoint, list_2, closeShapeTool, modifiedShape, item2, hashSet_.Union(hashSet_2).ToList());
                            break;
                        }
                    }
                }
            }
        }

        private List<CommonCutType> method_16(CAMShapeTool camshapeTool_1, LineTool lineTool_1)
        {
            return ManualCommonCutType switch
            {
                CommonEnums.ManualCommonCutType.MirrorFirst => method_18(camshapeTool_1, lineTool_1),
                CommonEnums.ManualCommonCutType.RotationFirst => method_19(camshapeTool_1, lineTool_1),
                CommonEnums.ManualCommonCutType.MovementFirst => method_20(camshapeTool_1, lineTool_1),
                _ => method_18(camshapeTool_1, lineTool_1),
            };
        }

        private List<List<CAMShapeTool>> method_17(List<CAMShapeTool> list_3, LineTool lineTool_1)
        {
            return method_21(list_3, lineTool_1);
        }

        private List<CommonCutType> method_18(CAMShapeTool camshapeTool_1, LineTool lineTool_1)
        {
            List<CommonCutType> list = new();
            CAMShapeTool camshapeTool_2 = camshapeTool_1.Clone() as CAMShapeTool;
            LineTool lineTool = lineTool_1.Clone() as LineTool;
            lineTool.Id = lineTool_1.Id;
            GetMirroredShape(ref camshapeTool_2, lineTool);
            camshapeTool_2.CAMShapeParam.ClosedShapeInnerObjects.ForEach((CloseShapeTool closeShapeTool_0) =>
            {
                closeShapeTool_0.ForceUpdate();
            });
            if (camshapeTool_2 != null)
            {
                list.Add(new MirroredCommonCut
                {
                    RefLine = lineTool,
                    ModifiedShape = camshapeTool_2.Clone() as CAMShapeTool,
                    OriginalShape = camshapeTool_1.Clone() as CAMShapeTool
                });
            }
            camshapeTool_2 = camshapeTool_1.Clone() as CAMShapeTool;
            lineTool = lineTool_1.Clone() as LineTool;
            if (!bool_5 || !bool_4)
            {
                lineTool.Id = lineTool_1.Id;
                camshapeTool_2 = smethod_0(camshapeTool_2, lineTool);
                if (camshapeTool_2 != null)
                {
                    bool flag = true;
                    if (list.Count > 0)
                    {
                        CloseShapeTool closedShapeOuterLayer = list.First().ModifiedShape.CAMShapeParam.ClosedShapeOuterLayer;
                        CloseShapeTool closedShapeOuterLayer2 = camshapeTool_2.CAMShapeParam.ClosedShapeOuterLayer;
                        UnitPoint unitPoint = new(closedShapeOuterLayer2.CurrentLocation.Location);
                        UnitPoint unitPoint2 = new(closedShapeOuterLayer.CurrentLocation.Location);
                        if (unitPoint.IsConnected(unitPoint2, 0.001))
                        {
                            closedShapeOuterLayer2.SetCenterOfGravity();
                            closedShapeOuterLayer.SetCenterOfGravity();
                            UnitPoint unitPoint3 = new UnitPoint(0.0, 0.0) - closedShapeOuterLayer2.CenterOfGravityPoint;
                            UnitPoint centerOfGravityPoint = closedShapeOuterLayer.CenterOfGravityPoint;
                            if (unitPoint3.EqualsInPrecision(centerOfGravityPoint, 0.1))
                            {
                                flag = false;
                            }
                        }
                    }
                    if (flag)
                    {
                        list.Add(new RotatedCommonCut
                        {
                            RefPoint = camshapeTool_1.CenterOfGravityPoint,
                            Angle = 180.0,
                            ModifiedShape = camshapeTool_2.Clone() as CAMShapeTool,
                            OriginalShape = camshapeTool_1.Clone() as CAMShapeTool
                        });
                    }
                }
            }
            return list;
        }

        private List<CommonCutType> method_19(CAMShapeTool camshapeTool_1, LineTool lineTool_1)
        {
            List<CommonCutType> list = new();
            CAMShapeTool camshapeTool_2 = camshapeTool_1.Clone() as CAMShapeTool;
            LineTool lineTool = lineTool_1.Clone() as LineTool;
            if (!bool_5 || !bool_4)
            {
                lineTool.Id = lineTool_1.Id;
                camshapeTool_2 = smethod_0(camshapeTool_2, lineTool);
                if (camshapeTool_2 != null)
                {
                    list.Add(new RotatedCommonCut
                    {
                        RefPoint = camshapeTool_1.CenterOfGravityPoint,
                        Angle = 180.0,
                        ModifiedShape = camshapeTool_2.Clone() as CAMShapeTool,
                        OriginalShape = camshapeTool_1.Clone() as CAMShapeTool
                    });
                }
            }
            camshapeTool_2 = camshapeTool_1.Clone() as CAMShapeTool;
            lineTool = lineTool_1.Clone() as LineTool;
            lineTool.Id = lineTool_1.Id;
            GetMirroredShape(ref camshapeTool_2, lineTool);
            if (camshapeTool_2 != null)
            {
                if (list.Count > 0)
                {
                    CloseShapeTool closedShapeOuterLayer = list.First().ModifiedShape.CAMShapeParam.ClosedShapeOuterLayer;
                    CloseShapeTool closedShapeOuterLayer2 = camshapeTool_2.CAMShapeParam.ClosedShapeOuterLayer;
                    UnitPoint unitPoint = new(closedShapeOuterLayer.CurrentLocation.Location);
                    UnitPoint unitPoint2 = new(closedShapeOuterLayer2.CurrentLocation.Location);
                    if (unitPoint.IsConnected(unitPoint2, 0.001))
                    {
                        closedShapeOuterLayer.SetCenterOfGravity();
                        closedShapeOuterLayer2.SetCenterOfGravity();
                        UnitPoint unitPoint3 = new UnitPoint(0.0, 0.0) - closedShapeOuterLayer.CenterOfGravityPoint;
                        UnitPoint centerOfGravityPoint = closedShapeOuterLayer2.CenterOfGravityPoint;
                        if (unitPoint3.EqualsInPrecision(centerOfGravityPoint, 0.1))
                        {
                            list.Clear();
                        }
                    }
                }
                list.Add(new MirroredCommonCut
                {
                    RefLine = lineTool,
                    ModifiedShape = camshapeTool_2.Clone() as CAMShapeTool,
                    OriginalShape = camshapeTool_1.Clone() as CAMShapeTool
                });
            }
            return list;
        }

        private List<CommonCutType> method_20(CAMShapeTool camshapeTool_1, LineTool lineTool_1)
        {
            List<CommonCutType> list = new();
            CAMShapeTool camshapeTool_2 = camshapeTool_1.Clone() as CAMShapeTool;
            LineTool lineTool = lineTool_1.Clone() as LineTool;
            lineTool.Id = lineTool_1.Id;
            camshapeTool_2 = smethod_5(camshapeTool_2, lineTool);
            if (camshapeTool_2 != null)
            {
                list.Add(new NormalCommonCut
                {
                    ModifiedShape = camshapeTool_2.Clone() as CAMShapeTool,
                    OriginalShape = camshapeTool_1.Clone() as CAMShapeTool
                });
            }
            CAMShapeTool camshapeTool_3 = camshapeTool_1.Clone() as CAMShapeTool;
            LineTool lineTool2 = lineTool_1.Clone() as LineTool;
            lineTool2.Id = lineTool_1.Id;
            foreach (CAMShapeTool item in smethod_7(camshapeTool_3))
            {
                if (item != null)
                {
                    list.Insert(0, new NormalCommonCut
                    {
                        ModifiedShape = item.Clone() as CAMShapeTool,
                        OriginalShape = camshapeTool_1.Clone() as CAMShapeTool
                    });
                }
            }
            return list;
        }

        private List<List<CAMShapeTool>> method_21(List<CAMShapeTool> list_3, LineTool lineTool_1)
        {
            List<List<CAMShapeTool>> list = new();
            List<CAMShapeTool> list2 = new();
            foreach (CAMShapeTool item in list_3)
            {
                list2.Add(item.Clone() as CAMShapeTool);
            }
            LineTool lineTool = lineTool_1.Clone() as LineTool;
            lineTool.Id = lineTool_1.Id;
            List<CAMShapeTool> list3 = smethod_6(list2, lineTool);
            if (list3 != null)
            {
                List<CAMShapeTool> list_5 = new();
                list3.ForEach((CAMShapeTool camshapeTool_0) =>
                {
                    list_5.Add(camshapeTool_0.Clone() as CAMShapeTool);
                });
                list.Add(list_5);
            }
            List<CAMShapeTool> list4 = new();
            foreach (CAMShapeTool item2 in list_3)
            {
                list4.Add(item2.Clone() as CAMShapeTool);
            }
            LineTool lineTool2 = lineTool_1.Clone() as LineTool;
            lineTool2.Id = lineTool_1.Id;
            foreach (List<CAMShapeTool> item3 in smethod_8(list4))
            {
                if (item3 != null)
                {
                    list.Insert(0, item3);
                }
            }
            return list;
        }

        private static CAMShapeTool smethod_0(CAMShapeTool camshapeTool_1, LineTool lineTool_1)
        {
            CloseShapeTool closedShapeOuterLayer = camshapeTool_1.CAMShapeParam.ClosedShapeOuterLayer;
            LineTool lineTool = (from lineTool3 in closedShapeOuterLayer.CloseShapeParam.DrawingObjects.OfType<LineTool>()
                                 where lineTool3.LineParam.StartPoint.IsConnected(lineTool_1.LineParam.StartPoint) && lineTool3.LineParam.EndPoint.IsConnected(lineTool_1.LineParam.EndPoint)
                                 select lineTool3).FirstOrDefault();
            if (lineTool == null)
            {
                return null;
            }
            int index = closedShapeOuterLayer.CloseShapeParam.DrawingObjects.IndexOf(lineTool);
            CAMShapeTool cAMShapeTool = camshapeTool_1.Clone() as CAMShapeTool;
            cAMShapeTool.RotateShape(180.0, camshapeTool_1.CenterOfGravityPoint);
            LineTool lineTool2 = cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects[index] as LineTool;
            UnitPoint offSet = lineTool.LineParam.StartPoint - lineTool2.LineParam.EndPoint;
            cAMShapeTool.Move(offSet);
            cAMShapeTool.UpdateMeasurementsAndLocation();
            cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.ForEach((IDrawObject idrawObject_0) =>
            {
                if (idrawObject_0 is LineTool)
                {
                    idrawObject_0.ShapeParam.ChangeParameterOrder();
                }
            });
            return cAMShapeTool;
        }

        private static List<IDrawObject> smethod_3(List<IDrawObject> list_3)
        {
            List<IDrawObject> list = new();
            Dictionary<IDrawObject, RectangleF> source = list_3.ToDictionary((IDrawObject idrawObject_0) => idrawObject_0, (IDrawObject idrawObject_0) => idrawObject_0.GetBoundingRect());
            IDrawObject key = (from keyValuePair_0 in source
                               where keyValuePair_0.Key is LineTool
                               orderby keyValuePair_0.Value.Location.X, keyValuePair_0.Value.Location.Y, keyValuePair_0.Value.Width
                               select keyValuePair_0).First().Key;
            int num = list_3.IndexOf(key);
            if (num != 0)
            {
                list.AddRange(list_3.Skip(num));
                list.AddRange(list_3.Take(num));
                return list;
            }
            return list_3;
        }

        private static CAMShapeTool smethod_5(CAMShapeTool camshapeTool_1, LineTool lineTool_1)
        {
            CloseShapeTool closedShapeOuterLayer = camshapeTool_1.CAMShapeParam.ClosedShapeOuterLayer;
            List<IDrawObject> list = new();
            list.AddRange(closedShapeOuterLayer.CloseShapeParam.DrawingObjects);
            LineTool lineTool = (from lineTool2 in closedShapeOuterLayer.CloseShapeParam.DrawingObjects.OfType<LineTool>()
                                 where lineTool2.LineParam.StartPoint.IsConnected(lineTool_1.LineParam.StartPoint) && lineTool2.LineParam.EndPoint.IsConnected(lineTool_1.LineParam.EndPoint)
                                 select lineTool2).FirstOrDefault();
            if (lineTool == null)
            {
                return null;
            }
            list.Remove(lineTool);
            CAMShapeTool cAMShapeTool = camshapeTool_1.Clone() as CAMShapeTool;
            int index = closedShapeOuterLayer.CloseShapeParam.DrawingObjects.IndexOf(lineTool);
            _ = cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects[index];
            CAMShapeTool camshapeTool_2 = camshapeTool_1.Clone() as CAMShapeTool;
            LineTool line = LineTool.GetLine(new LineParameter(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint));
            GetMirroredShape(ref camshapeTool_2, line);
            camshapeTool_2.UpdateMeasurementsAndLocation();
            if (smethod_36(camshapeTool_2.BoundingBox, cAMShapeTool.BoundingBox, 3))
            {
                return null;
            }
            UnitPoint offSet = FindOffsetToMove(camshapeTool_2.CurrentLocation.Location, cAMShapeTool);
            cAMShapeTool.Move(offSet);
            cAMShapeTool.UpdateMeasurementsAndLocation();
            return cAMShapeTool;
        }

        public static UnitPoint FindOffsetToMove(PointF pointF_0, CAMShapeTool camshapeTool_1)
        {
            UnitPoint unitPoint = new UnitPoint(camshapeTool_1.BoundingBox.Location) - camshapeTool_1.GeometryOffset;
            RectangleF rectangleF = new(new PointF(unitPoint.XWhole, unitPoint.YWhole), camshapeTool_1.BoundingBox.Size);
            if (rectangleF.Location.X == pointF_0.X && rectangleF.Location.Y == pointF_0.Y)
            {
                return UnitPoint.Empty;
            }
            UnitPoint result = new(0.0 - rectangleF.Location.X + pointF_0.X, 0.0 - rectangleF.Location.Y + pointF_0.Y);
            return result;
        }

        private static List<CAMShapeTool> smethod_6(List<CAMShapeTool> list_3, LineTool lineTool_1)
        {
            if (lineTool_1 == null)
            {
                return null;
            }
            List<CAMShapeTool> list = new();
            List<CAMShapeTool> list2 = new();
            foreach (CAMShapeTool item in list_3)
            {
                list.Add(item.Clone() as CAMShapeTool);
                list2.Add(item.Clone() as CAMShapeTool);
            }
            LineTool line = LineTool.GetLine(new LineParameter(lineTool_1.LineParam.StartPoint, lineTool_1.LineParam.EndPoint));
            for (int i = 0; i < list2.Count; i++)
            {
                CAMShapeTool camshapeTool_ = list2[i];
                GetMirroredShape(ref camshapeTool_, line);
                camshapeTool_.UpdateMeasurementsAndLocation();
                foreach (CAMShapeTool item2 in list)
                {
                    if (smethod_36(camshapeTool_.BoundingBox, item2.BoundingBox, 3))
                    {
                        return null;
                    }
                }
            }
            RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(list2);
            RectangleF boundingRectangle2 = RectangleHelper.GetBoundingRectangle(list);
            UnitPoint unitPoint_0 = default;
            ref UnitPoint reference = ref unitPoint_0;
            reference = new UnitPoint(boundingRectangle.Left - boundingRectangle2.Left, boundingRectangle.Top - boundingRectangle2.Top);
            list.ForEach((CAMShapeTool cAMShapeTool) =>
            {
                cAMShapeTool.Move(unitPoint_0);
                cAMShapeTool.UpdateMeasurementsAndLocation();
            });
            return list;
        }

        private static List<CAMShapeTool> smethod_7(CAMShapeTool camshapeTool_1)
        {
            List<CAMShapeTool> list = new();
            RectangleF boundingBox = camshapeTool_1.BoundingBox;
            boundingBox.Inflate(CommonConstants.DigitOneTolerance, CommonConstants.DigitOneTolerance);
            CAMShapeTool cAMShapeTool = camshapeTool_1.Clone() as CAMShapeTool;
            cAMShapeTool.Move(new UnitPoint(double_4, 0.0));
            cAMShapeTool.UpdateMeasurementsAndLocation();
            RectangleF boundingBox2 = cAMShapeTool.BoundingBox;
            boundingBox2.Inflate(CommonConstants.DigitOneTolerance, CommonConstants.DigitOneTolerance);
            if (smethod_36(boundingBox2, boundingBox, 3))
            {
                list.Add(cAMShapeTool);
            }
            CAMShapeTool cAMShapeTool2 = camshapeTool_1.Clone() as CAMShapeTool;
            cAMShapeTool2.Move(new UnitPoint(0.0, double_5));
            cAMShapeTool2.UpdateMeasurementsAndLocation();
            RectangleF boundingBox3 = cAMShapeTool2.BoundingBox;
            boundingBox3.Inflate(CommonConstants.DigitOneTolerance, CommonConstants.DigitOneTolerance);
            if (smethod_36(boundingBox3, boundingBox, 3))
            {
                list.Add(cAMShapeTool2);
            }
            return list;
        }

        private static List<List<CAMShapeTool>> smethod_8(List<CAMShapeTool> list_3)
        {
            List<List<CAMShapeTool>> list = new();
            RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(list_3);
            List<CAMShapeTool> list2 = new();
            for (int i = 0; i < list_3.Count; i++)
            {
                CAMShapeTool cAMShapeTool = list_3[i].Clone() as CAMShapeTool;
                cAMShapeTool.Move(new UnitPoint(double_4, 0.0));
                cAMShapeTool.UpdateMeasurementsAndLocation();
                list2.Add(cAMShapeTool);
            }
            RectangleF boundingRectangle2 = RectangleHelper.GetBoundingRectangle(list2);
            boundingRectangle2.Inflate(CommonConstants.DigitOneTolerance, CommonConstants.DigitOneTolerance);
            if (smethod_36(boundingRectangle2, boundingRectangle, 3))
            {
                list.Add(list2);
            }
            List<CAMShapeTool> list3 = new();
            for (int j = 0; j < list_3.Count; j++)
            {
                CAMShapeTool cAMShapeTool2 = list_3[j];
                CAMShapeTool cAMShapeTool3 = cAMShapeTool2.Clone() as CAMShapeTool;
                cAMShapeTool3.Move(new UnitPoint(0.0, double_5));
                cAMShapeTool3.UpdateMeasurementsAndLocation();
                list3.Add(cAMShapeTool3);
            }
            RectangleF boundingRectangle3 = RectangleHelper.GetBoundingRectangle(list3);
            boundingRectangle3.Inflate(CommonConstants.DigitOneTolerance, CommonConstants.DigitOneTolerance);
            if (smethod_36(boundingRectangle3, boundingRectangle, 3))
            {
                list.Add(list3);
            }
            return list;
        }

        private static double smethod_9(CloseShapeTool closeShapeTool_0, LineTool lineTool_1, bool bool_7)
        {
            List<LineTool> source = (from lineTool in closeShapeTool_0.CloseShapeParam.DrawingObjects.OfType<LineTool>()
                                     where lineTool != lineTool_1
                                     select lineTool).ToList();
            double double_0 = LineHelper.LineAngle(lineTool_1.LineParam.StartPoint, lineTool_1.LineParam.EndPoint) % 180.0;
            UnitPoint unitPoint_0 = LineHelper.LineMidpointWhole(lineTool_1.LineParam.StartPoint, lineTool_1.LineParam.EndPoint);
            List<LineTool> source2 = source.Where((LineTool lineTool) => LineHelper.LineAngle(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint) % 180.0 == double_0).ToList();
            if (bool_7)
            {
                double double_1 = lineTool_1.LineParam.StartPoint.YWhole;
                double double_2 = lineTool_1.LineParam.EndPoint.YWhole;
                if (double_1 > double_2)
                {
                    double num = double_1;
                    double_1 = double_2;
                    double_2 = num;
                }
                List<UnitPoint> list = (from lineTool in source2.Where((LineTool lineTool) =>
                    {
                        if (!smethod_11(double_1, double_2, lineTool.LineParam.StartPoint.YWhole) && !smethod_11(double_1, double_2, lineTool.LineParam.EndPoint.YWhole))
                        {
                            if (lineTool.LineParam.StartPoint.YWhole <= double_1 && !(lineTool.LineParam.EndPoint.YWhole < double_2))
                            {
                                return true;
                            }
                            if (lineTool.LineParam.EndPoint.YWhole <= double_1)
                            {
                                return lineTool.LineParam.StartPoint.YWhole >= double_2;
                            }
                            return false;
                        }
                        return true;
                    })
                                        select LineHelper.LineMidpointWhole(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint)).ToList();
                if (list.Count > 0)
                {
                    return list.Max((UnitPoint unitPoint) => Math.Abs(unitPoint.XWhole - unitPoint_0.XWhole));
                }
            }
            else
            {
                double double_3 = lineTool_1.LineParam.StartPoint.XWhole;
                double double_4 = lineTool_1.LineParam.EndPoint.XWhole;
                if (double_3 > double_4)
                {
                    double num2 = double_3;
                    double_3 = double_4;
                    double_4 = num2;
                }
                List<UnitPoint> list2 = (from lineTool in source2
                                         where smethod_11(double_3, double_4, lineTool.LineParam.StartPoint.XWhole) || smethod_11(double_3, double_4, lineTool.LineParam.EndPoint.XWhole) || (lineTool.LineParam.StartPoint.XWhole <= double_3 && lineTool.LineParam.EndPoint.XWhole >= double_4)
                                         select LineHelper.LineMidpointWhole(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint)).ToList();
                if (list2.Count > 0)
                {
                    return list2.Max((UnitPoint unitPoint) => Math.Abs(unitPoint.YWhole - unitPoint_0.YWhole));
                }
            }
            return 0.0;
        }

        private static double smethod_10(List<CAMShapeTool> list_3, LineTool lineTool_1, bool bool_7)
        {
            List<LineTool> list_4 = new();
            list_3.ForEach((CAMShapeTool camshapeTool_0) =>
            {
                list_4.AddRange((from lineTool in camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.OfType<LineTool>()
                                 where lineTool != lineTool_1 && lineTool.OperationMode.Mode != CommonEnums.eOperationMode.CommonCutConsider && lineTool.OperationMode.Mode != CommonEnums.eOperationMode.CommoncutIgnore
                                 select lineTool).ToList());
            });
            double double_0 = LineHelper.LineAngle(lineTool_1.LineParam.StartPoint, lineTool_1.LineParam.EndPoint) % 180.0;
            UnitPoint unitPoint_0 = LineHelper.LineMidpointWhole(lineTool_1.LineParam.StartPoint, lineTool_1.LineParam.EndPoint);
            List<LineTool> source = list_4.Where((LineTool lineTool) => LineHelper.LineAngle(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint) % 180.0 == double_0).ToList();
            if (bool_7)
            {
                double double_1 = lineTool_1.LineParam.StartPoint.YWhole;
                double double_2 = lineTool_1.LineParam.EndPoint.YWhole;
                if (double_1 > double_2)
                {
                    double num = double_1;
                    double_1 = double_2;
                    double_2 = num;
                }
                List<UnitPoint> list = (from lineTool in source.Where((LineTool lineTool) =>
                    {
                        if (!smethod_11(double_1, double_2, lineTool.LineParam.StartPoint.YWhole) && !smethod_11(double_1, double_2, lineTool.LineParam.EndPoint.YWhole))
                        {
                            if (lineTool.LineParam.StartPoint.YWhole <= double_1 && !(lineTool.LineParam.EndPoint.YWhole < double_2))
                            {
                                return true;
                            }
                            if (lineTool.LineParam.EndPoint.YWhole <= double_1)
                            {
                                return lineTool.LineParam.StartPoint.YWhole >= double_2;
                            }
                            return false;
                        }
                        return true;
                    })
                                        select LineHelper.LineMidpointWhole(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint)).ToList();
                if (list.Count > 0)
                {
                    return list.Max((UnitPoint unitPoint) => Math.Abs(unitPoint.XWhole - unitPoint_0.XWhole));
                }
            }
            else
            {
                double double_3 = lineTool_1.LineParam.StartPoint.XWhole;
                double double_4 = lineTool_1.LineParam.EndPoint.XWhole;
                if (double_3 > double_4)
                {
                    double num2 = double_3;
                    double_3 = double_4;
                    double_4 = num2;
                }
                List<UnitPoint> list2 = (from lineTool in source
                                         where smethod_11(double_3, double_4, lineTool.LineParam.StartPoint.XWhole) || smethod_11(double_3, double_4, lineTool.LineParam.EndPoint.XWhole) || (lineTool.LineParam.StartPoint.XWhole <= double_3 && lineTool.LineParam.EndPoint.XWhole >= double_4)
                                         select LineHelper.LineMidpointWhole(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint)).ToList();
                if (list2.Count > 0)
                {
                    return list2.Max((UnitPoint unitPoint) => Math.Abs(unitPoint.YWhole - unitPoint_0.YWhole));
                }
            }
            return 0.0;
        }

        private static bool smethod_11(double double_6, double double_7, double double_8)
        {
            if (double_6 > double_7)
            {
                double num = double_6;
                double_6 = double_7;
                double_7 = num;
            }
            if (double_6 <= double_8)
            {
                return double_8 <= double_7;
            }
            return false;
        }

        private static RectangleF smethod_12(CAMShapeTool camshapeTool_1, UnitPoint unitPoint_1)
        {
            double num = unitPoint_1.XWhole - camshapeTool_1.CurrentLocation.X;
            double num2 = unitPoint_1.YWhole - camshapeTool_1.CurrentLocation.Y;
            if (num > 0.0 && num2 > 0.0)
            {
                num2 += camshapeTool_1.BoundingBox.Height - num2 % camshapeTool_1.BoundingBox.Height;
                num += camshapeTool_1.BoundingBox.Width - num % camshapeTool_1.BoundingBox.Width;
                return new RectangleF(camshapeTool_1.CurrentLocation.X, camshapeTool_1.CurrentLocation.Y, num, num2);
            }
            if (num > 0.0 && num2 < 0.0)
            {
                double left = camshapeTool_1.CurrentLocation.Left;
                double yWhole = unitPoint_1.YWhole;
                num2 = Math.Abs(camshapeTool_1.CurrentLocation.Bottom - unitPoint_1.YWhole);
                double num3 = camshapeTool_1.BoundingBox.Height - num2 % camshapeTool_1.BoundingBox.Height;
                num2 += num3;
                yWhole -= num3;
                num += camshapeTool_1.BoundingBox.Width - num % camshapeTool_1.BoundingBox.Width;
                return new RectangleF(left, yWhole, num, num2);
            }
            if (num < 0.0 && num2 > 0.0)
            {
                double xWhole = unitPoint_1.XWhole;
                double top = camshapeTool_1.CurrentLocation.Top;
                num = camshapeTool_1.CurrentLocation.Right - unitPoint_1.XWhole;
                num2 = unitPoint_1.YWhole - camshapeTool_1.CurrentLocation.Top;
                num2 += camshapeTool_1.BoundingBox.Height - num2 % camshapeTool_1.BoundingBox.Height;
                double num4 = camshapeTool_1.BoundingBox.Width - num % camshapeTool_1.BoundingBox.Width;
                num += num4;
                xWhole -= num4;
                return new RectangleF(xWhole, top, num, num2);
            }
            double xWhole2 = unitPoint_1.XWhole;
            double yWhole2 = unitPoint_1.YWhole;
            num = camshapeTool_1.CurrentLocation.Right - unitPoint_1.XWhole;
            num2 = camshapeTool_1.CurrentLocation.Bottom - unitPoint_1.YWhole;
            double num5 = camshapeTool_1.BoundingBox.Width - num % camshapeTool_1.BoundingBox.Width;
            double num6 = camshapeTool_1.BoundingBox.Height - num2 % camshapeTool_1.BoundingBox.Height;
            num += num5;
            num2 += num6;
            xWhole2 -= num5;
            yWhole2 -= num6;
            return new RectangleF(xWhole2, yWhole2, num, num2);
        }

        private static RectangleF smethod_13(UnitPoint unitPoint_1)
        {
            RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(list_0);
            double num = unitPoint_1.XWhole - boundingRectangle.Location.X;
            double num2 = unitPoint_1.YWhole - boundingRectangle.Location.Y;
            if (num > 0.0 && num2 > 0.0)
            {
                num2 += boundingRectangle.Height - num2 % boundingRectangle.Height;
                num += boundingRectangle.Width - num % boundingRectangle.Width;
                return new RectangleF(boundingRectangle.Location.X, boundingRectangle.Location.Y, num, num2);
            }
            if (num > 0.0 && num2 < 0.0)
            {
                double left = boundingRectangle.Left;
                double yWhole = unitPoint_1.YWhole;
                num2 = Math.Abs(boundingRectangle.Bottom - unitPoint_1.YWhole);
                double num3 = boundingRectangle.Height - num2 % boundingRectangle.Height;
                num2 += num3;
                yWhole -= num3;
                num += boundingRectangle.Width - num % boundingRectangle.Width;
                return new RectangleF(left, yWhole, num, num2);
            }
            if (num < 0.0 && num2 > 0.0)
            {
                double xWhole = unitPoint_1.XWhole;
                double top = boundingRectangle.Top;
                num = boundingRectangle.Right - unitPoint_1.XWhole;
                num2 = unitPoint_1.YWhole - boundingRectangle.Top;
                num2 += boundingRectangle.Height - num2 % boundingRectangle.Height;
                double num4 = boundingRectangle.Width - num % boundingRectangle.Width;
                num += num4;
                xWhole -= num4;
                return new RectangleF(xWhole, top, num, num2);
            }
            double xWhole2 = unitPoint_1.XWhole;
            double yWhole2 = unitPoint_1.YWhole;
            num = boundingRectangle.Right - unitPoint_1.XWhole;
            num2 = boundingRectangle.Bottom - unitPoint_1.YWhole;
            double num5 = boundingRectangle.Width - num % boundingRectangle.Width;
            double num6 = boundingRectangle.Height - num2 % boundingRectangle.Height;
            num += num5;
            num2 += num6;
            xWhole2 -= num5;
            yWhole2 -= num6;
            return new RectangleF(xWhole2, yWhole2, num, num2);
        }

        private RectangleF method_22(int int_8, CAMShapeTool camshapeTool_1 = null)
        {
            if (camshapeTool_1 == null)
            {
                camshapeTool_1 = camshapeTool_0;
            }
            double num = MousePoint.XWhole - camshapeTool_1.CurrentLocation.X;
            double num2 = MousePoint.YWhole - camshapeTool_1.CurrentLocation.Y;
            if (num > 0.0 && num2 > 0.0)
            {
                return new RectangleF(rectangleF_0.Left, rectangleF_0.Top + int_8 * camshapeTool_1.BoundingBox.Height, rectangleF_0.Width, camshapeTool_1.BoundingBox.Height);
            }
            if (num > 0.0 && num2 < 0.0)
            {
                return new RectangleF(rectangleF_0.Left, camshapeTool_1.BoundingBox.Top - int_8 * camshapeTool_1.BoundingBox.Height, rectangleF_0.Width, camshapeTool_1.BoundingBox.Height);
            }
            if (num < 0.0 && num2 > 0.0)
            {
                return new RectangleF(rectangleF_0.Left, rectangleF_0.Top + int_8 * camshapeTool_1.BoundingBox.Height, rectangleF_0.Width, camshapeTool_1.BoundingBox.Height);
            }
            return new RectangleF(rectangleF_0.Left, camshapeTool_1.BoundingBox.Top - int_8 * camshapeTool_1.BoundingBox.Height, rectangleF_0.Width, camshapeTool_1.BoundingBox.Height);
        }

        private RectangleF method_23(int int_8)
        {
            RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(list_0);
            double num = MousePoint.XWhole - boundingRectangle.X;
            double num2 = MousePoint.YWhole - boundingRectangle.Y;
            if (num > 0.0 && num2 > 0.0)
            {
                return new RectangleF(rectangleF_0.Left, rectangleF_0.Top + int_8 * boundingRectangle.Height, rectangleF_0.Width, boundingRectangle.Height);
            }
            if (num > 0.0 && num2 < 0.0)
            {
                return new RectangleF(rectangleF_0.Left, boundingRectangle.Top - int_8 * boundingRectangle.Height, rectangleF_0.Width, boundingRectangle.Height);
            }
            if (num < 0.0 && num2 > 0.0)
            {
                return new RectangleF(rectangleF_0.Left, rectangleF_0.Top + int_8 * boundingRectangle.Height, rectangleF_0.Width, boundingRectangle.Height);
            }
            return new RectangleF(rectangleF_0.Left, boundingRectangle.Top - int_8 * boundingRectangle.Height, rectangleF_0.Width, boundingRectangle.Height);
        }

        private static bool smethod_21(List<ShapesMatrixEntry> list_3, CloseShapeTool closeShapeTool_0, ref HashSet<string> hashSet_0, ref HashSet<string> hashSet_1, ref List<string> list_4, bool bool_7, bool bool_8)
        {
            list_4 = new List<string>();
            RectangleF rectangleF_0 = closeShapeTool_0.BoundingBox;
            rectangleF_0.Inflate(1.0, 1.0);
            IEnumerable<ShapesMatrixEntry> enumerable = list_3.Where((ShapesMatrixEntry shapesMatrixEntry_0) => shapesMatrixEntry_0.AssociatedCloseShape.BoundingBox.IntersectsWith(rectangleF_0));
            foreach (ShapesMatrixEntry item in enumerable)
            {
                CloseShapeTool associatedCloseShape = item.AssociatedCloseShape;
                List<string> list_5 = new();
                Dictionary<string, List<string>> dictionary_ = new();
                ManualNestingCollisionResult manualNestingCollisionResult = smethod_23(associatedCloseShape, closeShapeTool_0, ref list_5, ref dictionary_);
                if (manualNestingCollisionResult.IntersectionResult != IntersectionDetectionHelper.IntersectionResult.NoIntersection)
                {
                    return false;
                }
            }
            foreach (ShapesMatrixEntry item2 in enumerable)
            {
                CloseShapeTool associatedCloseShape2 = item2.AssociatedCloseShape;
                List<string> list_6 = new();
                Dictionary<string, List<string>> dictionary_2 = new();
                ManualNestingCollisionResult manualNestingCollisionResult2 = smethod_23(associatedCloseShape2, closeShapeTool_0, ref list_6, ref dictionary_2);
                if (manualNestingCollisionResult2.IntersectionResult != IntersectionDetectionHelper.IntersectionResult.NoIntersection)
                {
                    continue;
                }
                if (!bool_7 && dictionary_2.Count > 0)
                {
                    List<Class1918> list = new();
                    List<Class1918> list2 = new();
                    List<string> list_7 = dictionary_2.Keys.Distinct().ToList();
                    List<IDrawObject> source = associatedCloseShape2.CloseShapeParam.DrawingObjects.Where((IDrawObject idrawObject_0) => list_7.Contains(idrawObject_0.Id)).ToList();
                    List<string> list_8 = dictionary_2.Values.SelectMany((List<string> result) => result).Distinct().ToList();
                    List<IDrawObject> source2 = closeShapeTool_0.CloseShapeParam.DrawingObjects.Where((IDrawObject idrawObject_0) => list_8.Contains(idrawObject_0.Id)).ToList();
                    List<UnitPoint> list3 = new();
                    list3.AddRange(source.SelectMany((IDrawObject idrawObject_0) => idrawObject_0.ShapeParam.Points));
                    list3.AddRange(source2.SelectMany((IDrawObject idrawObject_0) => idrawObject_0.ShapeParam.Points));
                    List<UnitPoint> source3 = list3.Distinct(new UnitPointComparer(1E-05)).ToList();
                    list3 = (from unitPoint2 in source3
                             orderby unitPoint2.X, unitPoint2.Y
                             select unitPoint2).ToList();
                    UnitPoint unitPoint = list3.First();
                    UnitPoint[] unitPoint_0 = new UnitPoint[2];
                    unitPoint_0[0] = unitPoint;
                    foreach (UnitPoint item3 in list3.Skip(1))
                    {
                        unitPoint_0[1] = item3;
                        LineTool line = LineTool.GetLine(new LineParameter(unitPoint_0[0], unitPoint_0[1]));
                        bool flag = source.Cast<LineTool>().Any((LineTool lineTool_0) => LineHelper.IsPointInLine(lineTool_0.LineParam, unitPoint_0[0], 0.001) && LineHelper.IsPointInLine(lineTool_0.LineParam, unitPoint_0[1], 0.001));
                        bool flag2;
                        bool boolean_ = (flag2 = source2.Cast<LineTool>().Any((LineTool lineTool_0) => LineHelper.IsPointInLine(lineTool_0.LineParam, unitPoint_0[0], 0.001) && LineHelper.IsPointInLine(lineTool_0.LineParam, unitPoint_0[1], 0.001))) & flag;
                        if (flag)
                        {
                            list.Add(new Class1918
                            {
                                Line = line,
                                Boolean_0 = boolean_
                            });
                        }
                        if (flag2)
                        {
                            list2.Add(new Class1918
                            {
                                Line = line,
                                Boolean_0 = boolean_
                            });
                        }
                        unitPoint_0[0] = item3;
                    }
                    closeShapeTool_0.CloseShapeParam.DrawingObjects.RemoveAll((IDrawObject idrawObject_0) => list_8.Contains(idrawObject_0.Id));
                    closeShapeTool_0.CloseShapeParam.DrawingObjects.AddRange(list2.Select((Class1918 class1918_0) => class1918_0.Line));
                    foreach (string item4 in from class1918_0 in list2
                                             where class1918_0.Boolean_0
                                             select class1918_0.Line.Id)
                    {
                        hashSet_1.Add(item4);
                    }
                    closeShapeTool_0.ForceUpdate();
                    item2.AllEdges.RemoveAll((Edge edge_0) => list_7.Contains(edge_0.DrawObject.Id));
                    item2.AssociatedCloseShape.CloseShapeParam.DrawingObjects.RemoveAll((IDrawObject idrawObject_0) => list_7.Contains(idrawObject_0.Id));
                    item2.AssociatedCloseShape.CloseShapeParam.DrawingObjects.AddRange(list.Select((Class1918 class1918_0) => class1918_0.Line));
                    item2.CommonCutType.ModifiedShape.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects = item2.AssociatedCloseShape.CloseShapeParam.DrawingObjects;
                    item2.AllEdges.AddRange(list.Select((Class1918 class1918_0) => new Edge(class1918_0.Line)));
                    foreach (string item5 in from class1918_0 in list
                                             where class1918_0.Boolean_0
                                             select class1918_0.Line.Id)
                    {
                        item2.AddCommonDrawObjId(item5);
                    }
                    item2.AssociatedCloseShape.ForceUpdate();
                }
                if (list_6.Count <= 0)
                {
                    continue;
                }
                foreach (string item6 in list_6)
                {
                    hashSet_0.Add(item6);
                }
                List<string> list_9 = list_6;
                CloseShapeTool closeShapeTool_1 = closeShapeTool_0;
                if (list_9.Count <= 1 && (list_9.Count <= 0 || !bool_8))
                {
                    if (list_9.Count <= 0)
                    {
                        continue;
                    }
                    int num = closeShapeTool_1.CloseShapeParam.DrawingObjects.FindIndex((IDrawObject idrawObject_0) => idrawObject_0.Id.Equals(list_9.First()));
                    if (num > -1)
                    {
                        list_4.Add(closeShapeTool_1.CloseShapeParam.DrawingObjects[num].Id);
                    }
                    UnitPoint unitPoint_1 = closeShapeTool_1.CloseShapeParam.DrawingObjects[num].ShapeParam.Points.First();
                    UnitPoint unitPoint_2 = closeShapeTool_1.CloseShapeParam.DrawingObjects[num].ShapeParam.Points.Last();
                    int num2 = item2.AllEdges.FindIndex((Edge edge_0) =>
                    {
                        if (edge_0.StartPoint.IsEqual(unitPoint_1) && edge_0.EndPoint.IsEqual(unitPoint_2))
                        {
                            return true;
                        }
                        return edge_0.StartPoint.IsEqual(unitPoint_2) && edge_0.EndPoint.IsEqual(unitPoint_1);
                    });
                    if (num2 > -1)
                    {
                        item2.AddCommonDrawObjId(item2.AllEdges[num2].DrawObject.Id);
                    }
                    continue;
                }
                list_4.AddRange(list_9);
                int num3 = 0;
                foreach (IDrawObject item7 in list_4.SelectMany((string value2) => closeShapeTool_1.CloseShapeParam.DrawingObjects.Where((IDrawObject idrawObject_0) => idrawObject_0.Id.Equals(value2))))
                {
                    LineTool lineTool = item7 as LineTool;
                    UnitPoint unitPoint_3 = lineTool.LineParam.StartPoint;
                    UnitPoint unitPoint_4 = lineTool.LineParam.EndPoint;
                    Dictionary<ShapesMatrixEntry, List<Edge>> source4 = list_3.ToDictionary((ShapesMatrixEntry shapesMatrixEntry_0) => shapesMatrixEntry_0, (ShapesMatrixEntry shapesMatrixEntry_0) => shapesMatrixEntry_0.AllEdges.Where((Edge edge_0) =>
                    {
                        if (edge_0.StartPoint.IsEqual(unitPoint_3) && edge_0.EndPoint.IsEqual(unitPoint_4))
                        {
                            return true;
                        }
                        return edge_0.StartPoint.IsEqual(unitPoint_4) && edge_0.EndPoint.IsEqual(unitPoint_3);
                    }).ToList());
                    using IEnumerator<KeyValuePair<ShapesMatrixEntry, List<Edge>>> enumerator8 = source4.Where((KeyValuePair<ShapesMatrixEntry, List<Edge>> keyValuePair2) => keyValuePair2.Value.Count > 0).GetEnumerator();
                    while (enumerator8.MoveNext())
                    {
                        Action<Edge> action = null;
                        KeyValuePair<ShapesMatrixEntry, List<Edge>> keyValuePair_0 = enumerator8.Current;
                        KeyValuePair<ShapesMatrixEntry, List<Edge>> keyValuePair = keyValuePair_0;
                        List<Edge> value = keyValuePair.Value;
                        action = (Edge edge_0) =>
                        {
                            KeyValuePair<ShapesMatrixEntry, List<Edge>> keyValuePair2 = keyValuePair_0;
                            keyValuePair2.Key.AddCommonDrawObjId(edge_0.DrawObject.Id);
                            edge_0.IsAdded = true;
                        };
                        value.ForEach(action);
                        num3++;
                    }
                }
                if (num3 < list_4.Count)
                {
                }
            }
            return true;
        }

        private static ManualNestingCollisionResult smethod_23(CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, ref List<string> list_3, ref Dictionary<string, List<string>> dictionary_0)
        {
            RectangleF currentLocation = closeShapeTool_0.CurrentLocation;
            RectangleF currentLocation2 = closeShapeTool_1.CurrentLocation;
            RectangleF rectangleF = currentLocation;
            rectangleF.Inflate(1.0, 1.0);
            RectangleF rectangleF2 = currentLocation2;
            rectangleF2.Inflate(1.0, 1.0);
            if (!rectangleF.IntersectsWith(rectangleF2))
            {
                return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.NoIntersection);
            }
            List<IShapeParameter> lineCurvesLight = closeShapeTool_0.LineCurvesLight;
            List<IShapeParameter> lineCurvesLight2 = closeShapeTool_1.LineCurvesLight;
            RectangleF rectangleF3 = RectangleF.Intersect(rectangleF, rectangleF2);
            rectangleF3.Inflate(1.0, 1.0);
            List<IShapeParameter> list = ShapeIntersectionHelperExtended.RectangleLineCurveIntersectionExtended(ref rectangleF3, lineCurvesLight);
            List<IShapeParameter> list2 = ShapeIntersectionHelperExtended.RectangleLineCurveIntersectionExtended(ref rectangleF3, lineCurvesLight2);
            foreach (IShapeParameter item in list)
            {
                if (item is LightLineParameter)
                {
                    LightLineParameter lightLineParameter_ = item as LightLineParameter;
                    foreach (IShapeParameter item2 in list2)
                    {
                        if (item2 is LightLineParameter)
                        {
                            LightLineParameter lightLineParameter_2 = item2 as LightLineParameter;
                            switch (LineLineIntersectionOnly(lightLineParameter_, lightLineParameter_2, closeShapeTool_0))
                            {
                                case (IntersectionDetectionHelper.IntersectionResult)11:
                                    if (!dictionary_0.ContainsKey(item.OriginalDrawing.Id) || dictionary_0[item.OriginalDrawing.Id] == null)
                                    {
                                        dictionary_0.Add(item.OriginalDrawing.Id, new List<string>());
                                    }
                                    if (!dictionary_0[item.OriginalDrawing.Id].Contains(item2.OriginalDrawing.Id))
                                    {
                                        dictionary_0[item.OriginalDrawing.Id].Add(item2.OriginalDrawing.Id);
                                    }
                                    break;
                                case (IntersectionDetectionHelper.IntersectionResult)9:
                                    list_3.Add(item2.OriginalDrawing.Id);
                                    break;
                                case IntersectionDetectionHelper.IntersectionResult.Intersection:
                                    {
                                        CollisionStatus collisionStatus_ = new(CollisionStatus.IntersectionStatus.Intersection);
                                        return smethod_28(collisionStatus_);
                                    }
                            }
                        }
                        else
                        {
                            LightCurveParameter lightCurveParameter_ = item2 as LightCurveParameter;
                            CollisionStatus collisionStatus = CurveLineIntersectionOnly(lightCurveParameter_, lightLineParameter_, closeShapeTool_0);
                            if (collisionStatus.Intersection == CollisionStatus.IntersectionStatus.Intersection)
                            {
                                return smethod_28(collisionStatus);
                            }
                        }
                    }
                    continue;
                }
                LightCurveParameter lightCurveParameter_2 = item as LightCurveParameter;
                foreach (IShapeParameter item3 in list2)
                {
                    if (item3 is LightLineParameter)
                    {
                        LightLineParameter lightLineParameter_3 = item3 as LightLineParameter;
                        CollisionStatus collisionStatus2 = CurveLineIntersectionOnly(lightCurveParameter_2, lightLineParameter_3, closeShapeTool_0);
                        if (collisionStatus2.Intersection == CollisionStatus.IntersectionStatus.Intersection)
                        {
                            return smethod_28(collisionStatus2);
                        }
                    }
                    else
                    {
                        LightCurveParameter lightCurveParameter_3 = item3 as LightCurveParameter;
                        CollisionStatus collisionStatus3 = CurveCurveIntersectionOnly(lightCurveParameter_2, lightCurveParameter_3);
                        if (collisionStatus3.Intersection == CollisionStatus.IntersectionStatus.Intersection)
                        {
                            return smethod_28(collisionStatus3);
                        }
                    }
                }
            }
            lock (closeShapeTool_0)
            {
                ContourRelation intersectionDetail = closeShapeTool_0.CompareContour(closeShapeTool_1, 0.5);
                if (intersectionDetail == ContourRelation.Contains || intersectionDetail == ContourRelation.Within)
                {
                    return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.IsInside);
                }
            }
            return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.NoIntersection);
        }

        public static CollisionStatus CurveCurveIntersectionOnly(LightCurveParameter lightCurveParameter_0, LightCurveParameter lightCurveParameter_1)
        {
            CollisionStatus collisionStatus = new();
            collisionStatus.Intersection = CollisionStatus.IntersectionStatus.NoIntersection;
            CollisionStatus collisionStatus2 = collisionStatus;
            UnitPoint iP = UnitPoint.Empty;
            UnitPoint iP2 = UnitPoint.Empty;
            UnitPoint ciP = UnitPoint.Empty;
            UnitPoint ciP2 = UnitPoint.Empty;
            int num = ShapeIntersectionHelperExtended.CurveCurveIntersectionExtended(lightCurveParameter_0, lightCurveParameter_1, CommonConstants.IntersectionTestTolerance, ref iP, ref iP2, ref ciP, ref ciP2);
            switch (num)
            {
                case -1:
                    {
                        CollisionStatus collisionStatus3 = new();
                        collisionStatus3.Intersection = CollisionStatus.IntersectionStatus.IsInside;
                        return collisionStatus3;
                    }
                default:
                    {
                        List<UnitPoint> list = new();
                        list.Add(iP);
                        List<UnitPoint> list2 = list;
                        if (num == 2)
                        {
                            list2.Add(iP2);
                        }
                        List<UnitPoint> list3 = new();
                        list3.Add(new UnitPoint(lightCurveParameter_1.X1, lightCurveParameter_1.Y1));
                        list3.Add(new UnitPoint(lightCurveParameter_1.X2, lightCurveParameter_1.Y2));
                        List<UnitPoint> list4 = list3;
                        using (List<UnitPoint>.Enumerator enumerator = list2.GetEnumerator())
                        {
                            while (enumerator.MoveNext())
                            {
                                Func<UnitPoint, bool> func = null;
                                UnitPoint unitPoint_0 = enumerator.Current;
                                func = (UnitPoint unitPoint) => unitPoint.EqualsInPrecision(unitPoint_0, 0.01);
                                if (list4.Any(func))
                                {
                                    _ = list4[0];
                                    _ = list4[1];
                                    List<UnitPoint> list5 = new();
                                    list5.Add(new UnitPoint(lightCurveParameter_0.X1, lightCurveParameter_0.Y1));
                                    list5.Add(new UnitPoint(lightCurveParameter_0.X2, lightCurveParameter_0.Y2));
                                    List<UnitPoint> source = list5;
                                    if (source.Any((UnitPoint unitPoint) => unitPoint.EqualsInPrecision(unitPoint_0, 0.01)))
                                    {
                                        collisionStatus2.Intersection = CollisionStatus.IntersectionStatus.NoIntersection;
                                        continue;
                                    }
                                    collisionStatus2.Intersection = CollisionStatus.IntersectionStatus.Intersection;
                                    break;
                                }
                                collisionStatus2.Intersection = CollisionStatus.IntersectionStatus.Intersection;
                                break;
                            }
                        }
                        return collisionStatus2;
                    }
                case 0:
                case 3:
                    return collisionStatus2;
            }
        }

        public static IntersectionDetectionHelper.IntersectionResult LineLineIntersectionOnly(LightLineParameter lightLineParameter_0, LightLineParameter lightLineParameter_1, CloseShapeTool closeShapeTool_0)
        {
            UnitPoint unitPoint_0 = UnitPoint.Empty;
            IntersectionDetectionHelper.IntersectionResult result = LineLineIntersection(lightLineParameter_0.Points[0], lightLineParameter_0.Points[1], lightLineParameter_1.Points[0], lightLineParameter_1.Points[1], ref unitPoint_0);
            if (!unitPoint_0.IsEmpty)
            {
                if (lightLineParameter_1.Points.Any((UnitPoint unitPoint_1) => smethod_27(unitPoint_1, unitPoint_0, 0.001)))
                {
                    UnitPoint unitPoint = LineHelper.LineMidpoint(lightLineParameter_1.Points[0], lightLineParameter_1.Points[1]);
                    result = (closeShapeTool_0.IsPointInside(unitPoint) && !closeShapeTool_0.IsPointOn(unitPoint, bool_0: true)) ? IntersectionDetectionHelper.IntersectionResult.Intersection : ((IntersectionDetectionHelper.IntersectionResult)10);
                }
                else if (lightLineParameter_0.Points.Any((UnitPoint unitPoint_1) => smethod_27(unitPoint_1, unitPoint_0, 0.001)))
                {
                    UnitPoint unitPoint2 = LineHelper.LineMidpoint(lightLineParameter_1.Points.First(), lightLineParameter_1.Points.Last());
                    result = (closeShapeTool_0.IsPointInside(unitPoint2) && !closeShapeTool_0.IsPointOn(unitPoint2, bool_0: true)) ? IntersectionDetectionHelper.IntersectionResult.Intersection : ((IntersectionDetectionHelper.IntersectionResult)10);
                }
                else
                {
                    result = IntersectionDetectionHelper.IntersectionResult.Intersection;
                }
            }
            return result;
        }

        public static CollisionStatus CurveLineIntersectionOnly(LightCurveParameter lightCurveParameter_0, LightLineParameter lightLineParameter_0, CloseShapeTool closeShapeTool_0)
        {
            CollisionStatus collisionStatus = new();
            UnitPoint iP2;
            UnitPoint ciP;
            UnitPoint ciP2;
            UnitPoint iP = iP2 = ciP = ciP2 = UnitPoint.Empty;
            int num = ShapeIntersectionHelperExtended.CurveLineIntersectionExtended(lightCurveParameter_0, lightLineParameter_0, CommonConstants.IntersectionTestTolerance, ref iP, ref iP2, ref ciP, ref ciP2);
            if (num == 0)
            {
                return collisionStatus;
            }
            List<UnitPoint> list = new();
            list.Add(iP);
            List<UnitPoint> list2 = list;
            if (num == 2)
            {
                list2.Add(iP2);
            }
            using (List<UnitPoint>.Enumerator enumerator = list2.GetEnumerator())
            {
                while (enumerator.MoveNext())
                {
                    Func<UnitPoint, bool> func = null;
                    UnitPoint unitPoint_0 = enumerator.Current;
                    UnitPoint[] points = lightLineParameter_0.Points;
                    func = (UnitPoint unitPoint_1) => smethod_27(unitPoint_1, unitPoint_0, CommonConstants.IntersectionTestTolerance);
                    if (points.Any(func))
                    {
                        UnitPoint unitPoint = lightLineParameter_0.Points.Where((UnitPoint unitPoint_1) => !smethod_27(unitPoint_1, unitPoint_0, CommonConstants.IntersectionTestTolerance)).First();
                        if (!closeShapeTool_0.IsPointInside(unitPoint) || closeShapeTool_0.IsPointOn(unitPoint, bool_0: true))
                        {
                            collisionStatus.Intersection = CollisionStatus.IntersectionStatus.NoIntersection;
                            continue;
                        }
                        collisionStatus.Intersection = CollisionStatus.IntersectionStatus.Intersection;
                        break;
                    }
                    if (lightCurveParameter_0.Points.Any((UnitPoint unitPoint_1) => smethod_27(unitPoint_1, unitPoint_0, CommonConstants.IntersectionTestTolerance)))
                    {
                        UnitPoint unitPoint2 = LineHelper.LineMidpoint(lightLineParameter_0.Points.First(), lightLineParameter_0.Points.Last());
                        if (!closeShapeTool_0.IsPointInside(unitPoint2) || closeShapeTool_0.IsPointOn(unitPoint2, bool_0: true))
                        {
                            collisionStatus.Intersection = CollisionStatus.IntersectionStatus.NoIntersection;
                            continue;
                        }
                        collisionStatus.Intersection = CollisionStatus.IntersectionStatus.Intersection;
                        break;
                    }
                    collisionStatus.Intersection = CollisionStatus.IntersectionStatus.Intersection;
                    break;
                }
            }
            return collisionStatus;
        }

        private static IntersectionDetectionHelper.IntersectionResult smethod_25(double double_6, double double_7, double double_8, double double_9, double double_10, double double_11, double double_12, double double_13, ref double double_14, ref double double_15, double double_16 = double.NaN)
        {
            double num = (double_13 - double_11) * (double_8 - double_6) - (double_12 - double_10) * (double_9 - double_7);
            if (double.IsNaN(double_16))
            {
                if ((float)num == 0f)
                {
                    return IntersectionDetectionHelper.IntersectionResult.Parallel;
                }
            }
            else if (num.EqualsInPrecision(0.0, double_16))
            {
                return IntersectionDetectionHelper.IntersectionResult.Parallel;
            }
            double num2 = (double_12 - double_10) * (double_7 - double_11) - (double_13 - double_11) * (double_6 - double_10);
            double num3 = (double_8 - double_6) * (double_7 - double_11) - (double_9 - double_7) * (double_6 - double_10);
            double num4 = num2 / num;
            double num5 = num3 / num;
            if (!((double)(float)num4 < 0.0) && !((double)(float)num4 > 1.0) && !((double)(float)num5 < 0.0) && (double)(float)num5 <= 1.0)
            {
                double_14 = double_6 + num4 * (double_8 - double_6);
                double_15 = double_7 + num4 * (double_9 - double_7);
                return IntersectionDetectionHelper.IntersectionResult.Intersection;
            }
            return IntersectionDetectionHelper.IntersectionResult.NoIntersection;
        }

        private static bool smethod_26(UnitPoint unitPoint_1, UnitPoint unitPoint_2)
        {
            if (unitPoint_1.XWhole.EqualsInPrecision4(unitPoint_2.XWhole))
            {
                return unitPoint_1.YWhole.EqualsInPrecision4(unitPoint_2.YWhole);
            }
            return false;
        }

        private static bool smethod_27(UnitPoint unitPoint_1, UnitPoint unitPoint_2, double double_6)
        {
            if (unitPoint_1.XWhole.EqualsInPrecision(unitPoint_2.XWhole, double_6))
            {
                return unitPoint_1.YWhole.EqualsInPrecision(unitPoint_2.YWhole, double_6);
            }
            return false;
        }

        public static IntersectionDetectionHelper.IntersectionResult LineLineIntersection(UnitPoint unitPoint_1, UnitPoint unitPoint_2, UnitPoint unitPoint_3, UnitPoint unitPoint_4, ref UnitPoint unitPoint_5)
        {
            double double_ = double.NaN;
            double double_2 = double.NaN;
            IntersectionDetectionHelper.IntersectionResult intersectionResult2;
            if ((smethod_26(unitPoint_1, unitPoint_3) && smethod_26(unitPoint_2, unitPoint_4)) || (smethod_26(unitPoint_1, unitPoint_4) && smethod_26(unitPoint_2, unitPoint_3)))
            {
                intersectionResult2 = (IntersectionDetectionHelper.IntersectionResult)9;
            }
            else
            {
                IntersectionDetectionHelper.IntersectionResult intersectionResult = smethod_25(unitPoint_1.X, unitPoint_1.Y, unitPoint_2.X, unitPoint_2.Y, unitPoint_3.X, unitPoint_3.Y, unitPoint_4.X, unitPoint_4.Y, ref double_, ref double_2, 0.01);
                intersectionResult2 = intersectionResult;
                switch (intersectionResult2)
                {
                    case IntersectionDetectionHelper.IntersectionResult.Intersection:
                        if (!double.IsNaN(double_))
                        {
                            unitPoint_5 = new UnitPoint(double_, double_2);
                        }
                        return IntersectionDetectionHelper.IntersectionResult.Intersection;
                    case IntersectionDetectionHelper.IntersectionResult.IsInside:
                        goto IL_00c7;
                    case IntersectionDetectionHelper.IntersectionResult.Parallel:
                        goto IL_00c9;
                }
            }
            if (intersectionResult2 != (IntersectionDetectionHelper.IntersectionResult)9)
            {
                goto IL_00c7;
            }
            return (IntersectionDetectionHelper.IntersectionResult)9;
        IL_00c9:
            if (unitPoint_1.X.EqualsInPrecision4(unitPoint_2.X) && unitPoint_3.X.EqualsInPrecision4(unitPoint_4.X) && unitPoint_1.X.EqualsInPrecision4(unitPoint_4.X))
            {
                double y;
                double y2;
                if (unitPoint_1.Y > unitPoint_2.Y)
                {
                    y = unitPoint_1.Y;
                    y2 = unitPoint_2.Y;
                }
                else
                {
                    y = unitPoint_2.Y;
                    y2 = unitPoint_1.Y;
                }
                double y3;
                double y4;
                if (unitPoint_3.Y > unitPoint_4.Y)
                {
                    y3 = unitPoint_3.Y;
                    y4 = unitPoint_4.Y;
                }
                else
                {
                    y3 = unitPoint_4.Y;
                    y4 = unitPoint_3.Y;
                }
                if ((y >= y4 && y <= y3) || (y2 >= y4 && y2 <= y3) || (y4 >= y2 && y4 <= y))
                {
                    if (y != y4 && y3 != y2)
                    {
                        return (IntersectionDetectionHelper.IntersectionResult)11;
                    }
                    return IntersectionDetectionHelper.IntersectionResult.Parallel;
                }
                return IntersectionDetectionHelper.IntersectionResult.NoIntersection;
            }
            if (unitPoint_1.Y.EqualsInPrecision4(unitPoint_2.Y) && unitPoint_3.Y.EqualsInPrecision4(unitPoint_4.Y) && unitPoint_1.Y.EqualsInPrecision4(unitPoint_4.Y))
            {
                double x;
                double x2;
                if (unitPoint_1.X > unitPoint_2.X)
                {
                    x = unitPoint_1.X;
                    x2 = unitPoint_2.X;
                }
                else
                {
                    x = unitPoint_2.X;
                    x2 = unitPoint_1.X;
                }
                double x3;
                double x4;
                if (unitPoint_3.X > unitPoint_4.X)
                {
                    x3 = unitPoint_3.X;
                    x4 = unitPoint_4.X;
                }
                else
                {
                    x3 = unitPoint_4.X;
                    x4 = unitPoint_3.X;
                }
                if ((x >= x4 && x <= x3) || (x2 >= x4 && x2 <= x3) || (x4 >= x2 && x4 <= x))
                {
                    if (x != x4 && x3 != x2)
                    {
                        return (IntersectionDetectionHelper.IntersectionResult)11;
                    }
                    return IntersectionDetectionHelper.IntersectionResult.Parallel;
                }
                return IntersectionDetectionHelper.IntersectionResult.NoIntersection;
            }
            return IntersectionDetectionHelper.IntersectionResult.Parallel;
        IL_00c7:
            return IntersectionDetectionHelper.IntersectionResult.NoIntersection;
        }

        private static ManualNestingCollisionResult smethod_28(CollisionStatus collisionStatus_0)
        {
            return collisionStatus_0.Intersection switch
            {
                CollisionStatus.IntersectionStatus.NoIntersection => new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.NoIntersection),
                CollisionStatus.IntersectionStatus.Intersection => new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.Intersection),
                CollisionStatus.IntersectionStatus.IsInside => new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.IsInside),
                _ => throw new ArgumentOutOfRangeException(),
            };
        }

        private static void smethod_29(double double_6, IEnumerable<IDrawObject> ienumerable_0, CommonEnums.eFlipType eFlipType_0)
        {
            foreach (IDrawObject item in ienumerable_0)
            {
                if (item is ArcTool)
                {
                    UnitPoint[] points = item.ShapeParam.Points;
                    UnitPoint[] array = new UnitPoint[points.Length];
                    for (int i = 0; i < points.Length; i++)
                    {
                        UnitPoint unitPoint = (eFlipType_0 != CommonEnums.eFlipType.XFlip) ? new UnitPoint(points[i].X, double_6) : new UnitPoint(double_6, points[i].Y);
                        ref UnitPoint reference = ref array[points.Length - i - 1];
                        reference = PointHelper.GetRotatedPoint(points[i], unitPoint, 180.0);
                    }
                    item.ShapeParam.Points = array;
                }
                else
                {
                    UnitPoint[] points2 = item.ShapeParam.Points;
                    UnitPoint[] array2 = new UnitPoint[points2.Length];
                    for (int j = 0; j < points2.Length; j++)
                    {
                        UnitPoint unitPoint2 = (eFlipType_0 != CommonEnums.eFlipType.XFlip) ? new UnitPoint(points2[j].X, double_6) : new UnitPoint(double_6, points2[j].Y);
                        ref UnitPoint reference2 = ref array2[j];
                        reference2 = PointHelper.GetRotatedPoint(points2[j], unitPoint2, 180.0);
                    }
                    item.ShapeParam.Points = array2;
                }
            }
        }

        private static void smethod_30(ref List<IDrawObject> list_3, LineTool lineTool_1)
        {
            double xWhole;
            if (lineTool_1.LineParam.StartPoint.XWhole.EqualsInPrecision4(lineTool_1.LineParam.EndPoint.XWhole))
            {
                xWhole = LineHelper.LineMidpoint(lineTool_1.LineParam.StartPoint, lineTool_1.LineParam.EndPoint).XWhole;
                smethod_29(xWhole, list_3, CommonEnums.eFlipType.XFlip);
                return;
            }
            if (lineTool_1.LineParam.StartPoint.YWhole.EqualsInPrecision4(lineTool_1.LineParam.EndPoint.YWhole))
            {
                xWhole = LineHelper.LineMidpoint(lineTool_1.LineParam.StartPoint, lineTool_1.LineParam.EndPoint).YWhole;
                smethod_29(xWhole, list_3, CommonEnums.eFlipType.YFlip);
                return;
            }
            double double_0 = LineHelper.LineAngle(lineTool_1.LineParam.StartPoint, lineTool_1.LineParam.EndPoint);
            UnitPoint unitPoint_0 = lineTool_1.LineParam.StartPoint;
            lineTool_1.RotateShape(0.0 - double_0, unitPoint_0);
            list_3.ForEach((IDrawObject idrawObject_0) =>
            {
                idrawObject_0.RotateShape(0.0 - double_0, unitPoint_0);
            });
            xWhole = LineHelper.LineMidpoint(lineTool_1.LineParam.StartPoint, lineTool_1.LineParam.EndPoint).YWhole;
            smethod_29(xWhole, list_3, CommonEnums.eFlipType.YFlip);
            list_3.ForEach((IDrawObject idrawObject_0) =>
            {
                idrawObject_0.RotateShape(double_0, unitPoint_0);
            });
        }

        private static void smethod_31(ref CloseShapeTool closeShapeTool_0, LineTool lineTool_1)
        {
            List<IDrawObject> list_ = closeShapeTool_0.CloseShapeParam.DrawingObjects;
            smethod_30(ref list_, lineTool_1);
            closeShapeTool_0.CloseShapeParam.DrawingObjects = list_;
        }

        public static void GetMirroredShape(ref CAMShapeTool camshapeTool_1, LineTool lineTool_1)
        {
            CloseShapeTool closeShapeTool_ = camshapeTool_1.CAMShapeParam.ClosedShapeOuterLayer;
            smethod_31(ref closeShapeTool_, lineTool_1.Clone() as LineTool);
            camshapeTool_1.CAMShapeParam.ClosedShapeOuterLayer = closeShapeTool_;
            camshapeTool_1.CAMShapeParam.ClosedShapeOuterLayer.ForceUpdate();
            for (int i = 0; i < camshapeTool_1.CAMShapeParam.ClosedShapeInnerObjects.Count; i++)
            {
                CloseShapeTool closeShapeTool_2 = camshapeTool_1.CAMShapeParam.ClosedShapeInnerObjects[i];
                smethod_31(ref closeShapeTool_2, lineTool_1.Clone() as LineTool);
                camshapeTool_1.CAMShapeParam.ClosedShapeInnerObjects[i] = closeShapeTool_2;
            }
            for (int j = 0; j < camshapeTool_1.CAMShapeParam.MarkingShapes.Count; j++)
            {
                CloseShapeTool closeShapeTool_3 = camshapeTool_1.CAMShapeParam.MarkingShapes[j];
                smethod_31(ref closeShapeTool_3, lineTool_1.Clone() as LineTool);
                camshapeTool_1.CAMShapeParam.MarkingShapes[j] = closeShapeTool_3;
            }
            for (int k = 0; k < camshapeTool_1.CAMShapeParam.OpenShapes.Count; k++)
            {
                CloseShapeTool closeShapeTool_4 = camshapeTool_1.CAMShapeParam.OpenShapes[k];
                smethod_31(ref closeShapeTool_4, lineTool_1.Clone() as LineTool);
                camshapeTool_1.CAMShapeParam.OpenShapes[k] = closeShapeTool_4;
            }
            List<IDrawObject> list_ = camshapeTool_1.CAMShapeParam.CommonCutObjects.ToList();
            smethod_30(ref list_, lineTool_1.Clone() as LineTool);
        }

        private static bool smethod_36(RectangleF rectangleF_2, RectangleF rectangleF_3, int int_8)
        {
            if (rectangleF_3.X.LessThanInPrecision(rectangleF_2.X + rectangleF_2.Width, int_8) && rectangleF_2.X.LessThanInPrecision(rectangleF_3.X + rectangleF_3.Width, int_8) && rectangleF_3.Y.LessThanInPrecision(rectangleF_2.Y + rectangleF_2.Height, int_8))
            {
                return rectangleF_2.Y.LessThanInPrecision(rectangleF_3.Y + rectangleF_3.Height, int_8);
            }
            return false;
        }

        private static RectangleF smethod_41(RectangleF rectangleF_2, RectangleF rectangleF_3)
        {
            UnitPoint unitPoint_ = new(rectangleF_3.Left, rectangleF_3.Top);
            UnitPoint unitPoint_2 = new(rectangleF_3.Left, rectangleF_3.Bottom);
            UnitPoint unitPoint_3 = new(rectangleF_3.Right, rectangleF_3.Top);
            UnitPoint unitPoint_4 = new(rectangleF_3.Right, rectangleF_3.Bottom);
            unitPoint_ = smethod_42(rectangleF_2, unitPoint_);
            unitPoint_2 = smethod_42(rectangleF_2, unitPoint_2);
            unitPoint_3 = smethod_42(rectangleF_2, unitPoint_3);
            smethod_42(rectangleF_2, unitPoint_4);
            rectangleF_3.Location = new PointF(unitPoint_.XWhole, unitPoint_.YWhole);
            rectangleF_3.Width = unitPoint_3.XWhole - unitPoint_.XWhole;
            rectangleF_3.Height = unitPoint_2.YWhole - unitPoint_.YWhole;
            return rectangleF_3;
        }

        private static UnitPoint smethod_42(RectangleF rectangleF_2, UnitPoint unitPoint_1)
        {
            double num = unitPoint_1.XWhole - rectangleF_2.Left;
            double num2 = rectangleF_2.Right - unitPoint_1.XWhole;
            double num3 = unitPoint_1.YWhole - rectangleF_2.Top;
            double num4 = rectangleF_2.Bottom - unitPoint_1.YWhole;
            UnitPoint result = unitPoint_1;
            if (num3 < 0.0 || num2 < 0.0 || num4 < 0.0 || num < 0.0)
            {
                if (num3 < 0.0)
                {
                    result.YWhole -= num3;
                }
                if (num2 < 0.0)
                {
                    result.XWhole += num2;
                }
                if (num4 < 0.0)
                {
                    result.YWhole += num4;
                }
                if (num < 0.0)
                {
                    result.XWhole -= num;
                }
            }
            return result;
        }

        private static CAMShapeTool smethod_43(CAMShapeTool camshapeTool_1, int int_8)
        {
            smethod_44(camshapeTool_1.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects, int_8);
            camshapeTool_1.CAMShapeParam.ClosedShapeOuterLayer.ForceUpdate();
            camshapeTool_1.CAMShapeParam.ClosedShapeInnerObjects.ForEach((CloseShapeTool closeShapeTool_0) =>
            {
                smethod_44(closeShapeTool_0.CloseShapeParam.DrawingObjects, int_8);
                closeShapeTool_0.ForceUpdate();
            });
            smethod_44(camshapeTool_1.CAMShapeParam.CommonCutObjects, int_8);
            return camshapeTool_1;
        }

        private static void smethod_44(List<IDrawObject> list_3, int int_8)
        {
            for (int i = 0; i < list_3.Count; i++)
            {
                IDrawObject drawObject = list_3[i];
                UnitPoint[] array = new UnitPoint[drawObject.ShapeParam.Points.Length];
                for (int j = 0; j < drawObject.ShapeParam.Points.Length; j++)
                {
                    UnitPoint unitPoint = drawObject.ShapeParam.Points[j];
                    ref UnitPoint reference = ref array[j];
                    reference = new UnitPoint(unitPoint.XWhole.Round(int_8), unitPoint.YWhole.Round(int_8));
                }
                drawObject.ShapeParam.Points = array;
            }
        }

        private bool method_28(UnitPoint unitPoint_1)
        {
            return list_1.Any((CAMShapeTool camshapeTool_0) => camshapeTool_0.BoundingBoxCenter.EqualsInPrecision(unitPoint_1, 0.09));
        }

        private bool method_29(List<CAMShapeTool> list_3)
        {
            foreach (List<CAMShapeTool> item in list_2)
            {
                using List<CAMShapeTool>.Enumerator enumerator2 = list_3.GetEnumerator();
                while (enumerator2.MoveNext())
                {
                    Func<CAMShapeTool, bool> func = null;
                    CAMShapeTool camshapeTool_0 = enumerator2.Current;
                    func = (CAMShapeTool cAMShapeTool) => cAMShapeTool.BoundingBoxCenter.EqualsInPrecision(camshapeTool_0.BoundingBoxCenter, 0.09);
                    if (item.Any(func))
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        private bool method_32(CloseShapeTool closeShapeTool_0)
        {
            UnitPoint[] ienumerable_ = closeShapeTool_0.CloseShapeParam.DrawingObjects.Select((IDrawObject idrawObject_0) =>
            {
                if (idrawObject_0 is LineTool)
                {
                    LineParameter lineParam = (idrawObject_0 as LineTool).LineParam;
                    return LineHelper.LineMidpointWhole(lineParam.StartPoint, lineParam.EndPoint);
                }
                if (idrawObject_0 is CurveTool)
                {
                    return (idrawObject_0 as CurveTool).CurveParam.ArcCenter;
                }
                return (idrawObject_0 is ArcTool) ? (idrawObject_0 as ArcTool).ArcParam.ArcCenter : idrawObject_0.GetPolylinePoints(isAllPoints: false).Last();
            }).ToArray();
            return IsIntersectWithOthers(ienumerable_);
        }

        private bool method_34(List<CAMShapeTool> list_3)
        {
            List<UnitPoint> ienumerable_ = new();
            foreach (CAMShapeTool item in list_3)
            {
                CloseShapeTool closedShapeOuterLayer = item.CAMShapeParam.ClosedShapeOuterLayer;
                closedShapeOuterLayer.CloseShapeParam.DrawingObjects.Select((IDrawObject idrawObject_0) =>
                {
                    if (idrawObject_0 is LineTool)
                    {
                        LineParameter lineParam = (idrawObject_0 as LineTool).LineParam;
                        return LineHelper.LineMidpointWhole(lineParam.StartPoint, lineParam.EndPoint);
                    }
                    if (idrawObject_0 is CurveTool)
                    {
                        return (idrawObject_0 as CurveTool).CurveParam.ArcCenter;
                    }
                    return (idrawObject_0 is ArcTool) ? (idrawObject_0 as ArcTool).ArcParam.ArcCenter : idrawObject_0.GetPolylinePoints(isAllPoints: false).Last();
                }).ToArray();
            }
            return IsIntersectWithOthersForMultiSelect(ienumerable_);
        }

        public bool IsIntersectWithOthers(IEnumerable<UnitPoint> ienumerable_0)
        {
            return list_1.Select((CAMShapeTool camshapeTool_1) => camshapeTool_1.CAMShapeParam.ClosedShapeOuterLayer).Any((CloseShapeTool closeShapeTool_0) => ienumerable_0.Any((UnitPoint unitPoint_0) => !closeShapeTool_0.IsPointOn(unitPoint_0, bool_0: false, 0.1) && closeShapeTool_0.IsPointInside(unitPoint_0)));
        }

        public bool IsIntersectWithOthersForMultiSelect(IEnumerable<UnitPoint> ienumerable_0)
        {
            using (List<List<CAMShapeTool>>.Enumerator enumerator = list_2.GetEnumerator())
            {
                if (enumerator.MoveNext())
                {
                    List<CAMShapeTool> current = enumerator.Current;
                    return current.Select((CAMShapeTool camshapeTool_1) => camshapeTool_1.CAMShapeParam.ClosedShapeOuterLayer).Any((CloseShapeTool closeShapeTool_0) => ienumerable_0.Any((UnitPoint unitPoint_0) => !closeShapeTool_0.IsPointOn(unitPoint_0, bool_0: false, 0.1) && closeShapeTool_0.IsPointInside(unitPoint_0)));
                }
            }
            return false;
        }

        private bool method_35(CloseShapeTool closeShapeTool_0, ref List<string> list_3)
        {
            list_3 = new List<string>();
            RectangleF rectangleF_0 = closeShapeTool_0.BoundingBox;
            rectangleF_0.Inflate(1.0, 1.0);
            IEnumerable<CAMShapeTool> enumerable = list_1.Where((CAMShapeTool camshapeTool_0) => camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.BoundingBox.IntersectsWith(rectangleF_0));
            foreach (CAMShapeTool item in enumerable)
            {
                CloseShapeTool closedShapeOuterLayer = item.CAMShapeParam.ClosedShapeOuterLayer;
                List<string> list_4 = new();
                Dictionary<string, List<string>> dictionary_ = new();
                ManualNestingCollisionResult manualNestingCollisionResult = smethod_23(closedShapeOuterLayer, closeShapeTool_0, ref list_4, ref dictionary_);
                if (manualNestingCollisionResult.IntersectionResult != IntersectionDetectionHelper.IntersectionResult.NoIntersection)
                {
                    return false;
                }
            }
            return true;
        }

        private bool method_36(List<CAMShapeTool> list_3, ref List<string> list_4)
        {
            foreach (CAMShapeTool item in list_3)
            {
                CloseShapeTool closedShapeOuterLayer = item.CAMShapeParam.ClosedShapeOuterLayer;
                list_4 = new List<string>();
                RectangleF rectangleF_0 = closedShapeOuterLayer.BoundingBox;
                rectangleF_0.Inflate(1.0, 1.0);
                List<CAMShapeTool> list = new();
                foreach (List<CAMShapeTool> item2 in list_2)
                {
                    list.AddRange(item2.Where((CAMShapeTool camshapeTool_0) => camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.BoundingBox.IntersectsWith(rectangleF_0)));
                }
                foreach (CAMShapeTool item3 in list)
                {
                    CloseShapeTool closedShapeOuterLayer2 = item3.CAMShapeParam.ClosedShapeOuterLayer;
                    List<string> list_5 = new();
                    Dictionary<string, List<string>> dictionary_ = new();
                    ManualNestingCollisionResult manualNestingCollisionResult = smethod_23(closedShapeOuterLayer2, closedShapeOuterLayer, ref list_5, ref dictionary_);
                    if (manualNestingCollisionResult.IntersectionResult != IntersectionDetectionHelper.IntersectionResult.NoIntersection)
                    {
                        return false;
                    }
                }
                foreach (CAMShapeTool item4 in list)
                {
                    CloseShapeTool closedShapeOuterLayer3 = item4.CAMShapeParam.ClosedShapeOuterLayer;
                    List<string> list_6 = new();
                    Dictionary<string, List<string>> dictionary_2 = new();
                    smethod_23(closedShapeOuterLayer3, closedShapeOuterLayer, ref list_6, ref dictionary_2);
                }
            }
            return true;
        }

    }
}
