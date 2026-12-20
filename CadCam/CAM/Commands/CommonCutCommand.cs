using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using SteelsCAM.CadCam.CAMHelper;
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.Canvases;
using SteelsCAM.DrawingGeometry;
using MessageBoxIcon = SteelsCAM.CadCam.CommonEnums.MessageBoxIcon;

namespace SteelsCAM.CadCam.Command
{
    public class CommonCutCommand : BaseCommand
    {
        public delegate void AutoCommonCutPartCutOrderPostEventHandler();

        [CompilerGenerated]
        private sealed class Class1867
        {
            private sealed class Class1868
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
        private sealed class Class1881
        {
            private sealed class Class1882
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
        private sealed class Class1887
        {
            public CommonCutShapeDetails commonCutShapeDetails_0;

            public List<LineTool> list_0;
        }

        [CompilerGenerated]
        private sealed class Class1888
        {
            private sealed class Class1889
            {

                public Class1887 class1887_0;

                public string string_0;

                public bool method_0(IDrawObject idrawObject_0)
                {
                    return idrawObject_0.Id.Equals(string_0);
                }
            }

            public Class1887 class1887_0;

            public List<IDrawObject> list_0;

            public void method_0(string string_0)
            {
                Class1887 class1887_0 = this.class1887_0;
                int num = list_0.FindIndex((IDrawObject idrawObject_0) => idrawObject_0.Id.Equals(string_0));
                if (num != -1)
                {
                    list_0.RemoveAt(num);
                    this.class1887_0.commonCutShapeDetails_0.CollidableEdges.Add(this.class1887_0.list_0[num].Id);
                }
            }
        }

        [CompilerGenerated]
        private sealed class Class1895
        {
            public RectangleF rectangleF_0;

            public bool method_0(ShapesMatrixEntry shapesMatrixEntry_0)
            {
                return shapesMatrixEntry_0.AssociatedCloseShape.BoundingBox.IntersectsWith(rectangleF_0);
            }
        }

        [CompilerGenerated]
        private sealed class Class1897
        {
            private sealed class Class1898
            {

                public Class1895 class1895_0;

                public string string_0;

                public bool method_0(IDrawObject idrawObject_0)
                {
                    return idrawObject_0.Id.Equals(string_0);
                }
            }

            public Class1895 class1895_0;

            public List<string> list_0;

            public CloseShapeTool closeShapeTool_0;

            public IEnumerable<IDrawObject> method_0(string string_0)
            {
                Class1895 class1895_0 = this.class1895_0;
                return closeShapeTool_0.CloseShapeParam.DrawingObjects.Where((IDrawObject idrawObject_0) => idrawObject_0.Id.Equals(string_0));
            }

            public bool method_1(IDrawObject idrawObject_0)
            {
                return idrawObject_0.Id.Equals(list_0.First());
            }
        }

        private ShapesMatrix shapesMatrix_0;

        private bool bool_3;

        private CAMShapeTool camshapeTool_0;

        private RectangleF rectangleF_0;

        private int int_4;

        private UnitPoint unitPoint_1 = UnitPoint.Empty;

        private bool bool_4;

        private bool bool_5;

        private RectangleF rectangleF_1;

        private int int_5 = -1;

        private static double double_4;

        private static double double_5;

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
                ManualCommonCutType = CommonEnums.ManualCommonCutType.RotationFirst;
                ManualCommonCutLevel = CommonEnums.ManualCommonCutLevel.SingleLine;
                CurrentOperationStatus = CommandEnums.CommandStatus.CommonCutEdgeSelect;
                method_2();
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
                            method_3();
                            bool_3 = true;
                        }
                        else
                        {
                            method_4();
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

        public static Dictionary<CAMShapeTool, List<CommonCutType>> GetAutoCommonCutShapes(CAMShapeTool camshapeTool_1)
        {
            Dictionary<CAMShapeTool, List<CommonCutType>> dictionary = new();
            Configuration configuration = Configuration.GetConfiguration();
            ShapesMatrix shapesMatrix = new();
            if (camshapeTool_1 == null)
            {
                return null;
            }
            shapesMatrix.DrawingFillColor = camshapeTool_1.DrawingFillColor;
            camshapeTool_1 = smethod_14(camshapeTool_1);
            if (camshapeTool_1 == null)
            {
                return null;
            }
            camshapeTool_1 = smethod_39(camshapeTool_1.Clone() as CAMShapeTool, 3);
            camshapeTool_1.DrawingFillColor = shapesMatrix.DrawingFillColor;
            CloseShapeTool closedShapeOuterLayer = camshapeTool_1.CAMShapeParam.ClosedShapeOuterLayer;
            List<LineTool> source = closedShapeOuterLayer.CloseShapeParam.DrawingObjects.OfType<LineTool>().ToList();
            source = source.OrderByDescending((LineTool lineTool_1) => (lineTool_1.ShapeParam as LineParameter).Length).ToList();
            for (int num = 0; num < source.Count; num++)
            {
                try
                {
                    CAMShapeTool camshapeTool_2 = camshapeTool_1.Clone() as CAMShapeTool;
                    shapesMatrix = new ShapesMatrix();
                    shapesMatrix.DrawingFillColor = camshapeTool_2.DrawingFillColor;
                    NormalCommonCut normalCommonCut = new();
                    normalCommonCut.ModifiedShape = camshapeTool_1.Clone() as CAMShapeTool;
                    normalCommonCut.OriginalShape = camshapeTool_1.Clone() as CAMShapeTool;
                    NormalCommonCut normalCommonCut2 = normalCommonCut;
                    shapesMatrix.AddShapesMatrixEntry(camshapeTool_1.CAMShapeParam.ClosedShapeOuterLayer.CenterOfGravityPoint, new List<string>(), camshapeTool_1.CAMShapeParam.ClosedShapeOuterLayer, camshapeTool_1, normalCommonCut2);
                    LineTool lineTool = source[num];
                    LineTool lineTool2 = lineTool.Clone() as LineTool;
                    lineTool2.Id = lineTool.Id;
                    GetMirroredShape(ref camshapeTool_2, lineTool2);
                    CloseShapeTool closeShapeTool_0 = CloseShapeTool.GetClosedShape(camshapeTool_2.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects, configuration.ToleranceValue, bool_0: false, bool_1: false).FirstOrDefault();
                    if (closeShapeTool_0 == null)
                    {
                        continue;
                    }
                    camshapeTool_2.CAMShapeParam.ClosedShapeOuterLayer = closeShapeTool_0;
                    HashSet<string> hashSet_0 = new();
                    List<CloseShapeTool> list = new();
                    list.Add(closedShapeOuterLayer);
                    if (!smethod_18(list, closeShapeTool_0, ref hashSet_0))
                    {
                        continue;
                    }
                    List<string> list2 = new();
                    if (hashSet_0.Count > 1)
                    {
                        list2.AddRange(hashSet_0);
                        int num2 = 0;
                        foreach (IDrawObject item in list2.SelectMany((string string_0) => closeShapeTool_0.CloseShapeParam.DrawingObjects.Where((IDrawObject idrawObject_0) => idrawObject_0.Id.Equals(string_0))))
                        {
                            LineTool lineTool3 = item as LineTool;
                            UnitPoint unitPoint_0 = lineTool3.LineParam.StartPoint;
                            UnitPoint unitPoint_1 = lineTool3.LineParam.EndPoint;
                            Dictionary<ShapesMatrixEntry, List<Edge>> source2 = shapesMatrix.ShapesMatrixEntries.ToDictionary((ShapesMatrixEntry shapesMatrixEntry_0) => shapesMatrixEntry_0, (ShapesMatrixEntry shapesMatrixEntry_0) => shapesMatrixEntry_0.AllEdges.Where((Edge edge_0) =>
                            {
                                if (edge_0.StartPoint.IsEqual(unitPoint_0) && edge_0.EndPoint.IsEqual(unitPoint_1))
                                {
                                    return true;
                                }
                                return edge_0.StartPoint.IsEqual(unitPoint_1) && edge_0.EndPoint.IsEqual(unitPoint_0);
                            }).ToList());
                            using IEnumerator<KeyValuePair<ShapesMatrixEntry, List<Edge>>> enumerator2 = source2.Where((KeyValuePair<ShapesMatrixEntry, List<Edge>> keyValuePair2) => keyValuePair2.Value.Count > 0).GetEnumerator();
                            while (enumerator2.MoveNext())
                            {
                                Action<Edge> action = null;
                                KeyValuePair<ShapesMatrixEntry, List<Edge>> keyValuePair_0 = enumerator2.Current;
                                KeyValuePair<ShapesMatrixEntry, List<Edge>> keyValuePair = keyValuePair_0;
                                List<Edge> value = keyValuePair.Value;
                                action = (Edge edge_0) =>
                                {
                                    KeyValuePair<ShapesMatrixEntry, List<Edge>> keyValuePair2 = keyValuePair_0;
                                    keyValuePair2.Key.AddCommonDrawObjId(edge_0.DrawObject.Id);
                                    edge_0.IsAdded = true;
                                };
                                value.ForEach(action);
                                num2++;
                            }
                        }
                        if (num2 >= list2.Count)
                        {
                            goto IL_0405;
                        }
                        continue;
                    }
                    if (hashSet_0.Count > 0)
                    {
                        int num3 = closeShapeTool_0.CloseShapeParam.DrawingObjects.FindIndex((IDrawObject idrawObject_0) => idrawObject_0.Id.Equals(hashSet_0.First()));
                        if (num3 > -1)
                        {
                            list2.Add(closeShapeTool_0.CloseShapeParam.DrawingObjects[num3].Id);
                        }
                    }
                    shapesMatrix.ShapesMatrixEntries.Last().AddCommonDrawObjId(lineTool.Id);
                    goto IL_0405;
                IL_0405:
                    MirroredCommonCut mirroredCommonCut = new();
                    mirroredCommonCut.ModifiedShape = camshapeTool_2.Clone() as CAMShapeTool;
                    mirroredCommonCut.OriginalShape = camshapeTool_1.Clone() as CAMShapeTool;
                    mirroredCommonCut.RefLine = lineTool2;
                    mirroredCommonCut.Parent = normalCommonCut2;
                    MirroredCommonCut commonCutType_ = mirroredCommonCut;
                    shapesMatrix.AddShapesMatrixEntry(closeShapeTool_0.CenterOfGravityPoint, list2, closeShapeTool_0, camshapeTool_2, commonCutType_, hashSet_0.ToList());
                    smethod_12(shapesMatrix);
                    if (shapesMatrix.OuterCloseshape != null)
                    {
                        smethod_11(shapesMatrix);
                        smethod_10(shapesMatrix);
                        CAMShapeTool cAMShapeTool = smethod_13(shapesMatrix);
                        if (cAMShapeTool != null && !dictionary.ContainsKey(cAMShapeTool))
                        {
                            dictionary.Add(cAMShapeTool, shapesMatrix.CommonCutTypes.ToList());
                        }
                    }
                }
                catch (Exception exception_)
                {
                    ExceptionHelper.LogError(exception_);
                }
            }
            return dictionary;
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
                        if (method_1(camshapeTool_, wpfcamCanvas_))
                        {
                            CurrentOperationStatus = CommandEnums.CommandStatus.CommonCutEdgeSelected;
                            if (!bool_3)
                            {
                                method_3();
                                bool_3 = true;
                            }
                        }
                        break;
                    }
                case CommandEnums.CommandStatus.CommonCutEdgeSelected:
                    if (bool_3)
                    {
                        method_5();
                    }
                    CurrentOperationStatus = CommandEnums.CommandStatus.None;
                    break;
            }
        }

        private bool method_1(CAMShapeTool camshapeTool_1, CamCanvas wpfcamCanvas_0)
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

        private void method_2()
        {
            shapesMatrix_0 = new ShapesMatrix();
            List<IDrawObject> list = CurrentCanvas.DataModel.SelectedObjects.ToList();
            if (list.Count == 0)
            {
                CurrentCanvas.SetCommand(new NoneCommand());
                return;
            }
            if (CurrentCanvas is CadCanvas)
            {
                CAMShapeTool cAMShapeTool = CAMShapeTool.CreateCAMShape(list);
                if (cAMShapeTool == null || cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer == null)
                {
                    return;
                }
            }
            bool_3 = false;
            CurrentOperationStatus = CommandEnums.CommandStatus.CommonCutEdgeSelect;
        }

        private void method_3()
        {
            shapesMatrix_0 = new ShapesMatrix();
            List<IDrawObject> list = CurrentCanvas.DataModel.SelectedObjects.ToList();
            if (list.Count == 0)
            {
                CurrentCanvas.SetCommand(new NoneCommand());
                return;
            }
            CAMShapeTool cAMShapeTool;
            if (CurrentCanvas is CadCanvas)
            {
                cAMShapeTool = CAMShapeTool.CreateCAMShape(list);
                if (cAMShapeTool == null || cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer == null)
                {
                    return;
                }
            }
            else
            {
                cAMShapeTool = list.First() as CAMShapeTool;
                if (cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.smethod_2(0.01))
                {
                    bool_5 = true;
                }
                if (cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.smethod_3(0.01))
                {
                    bool_4 = true;
                }
                unitPoint_1 = new UnitPoint(cAMShapeTool.CurrentLocation.Location);
                shapesMatrix_0.DrawingFillColor = cAMShapeTool.DrawingFillColor;
                object data = cAMShapeTool.Data;
                cAMShapeTool = smethod_14(cAMShapeTool);
                if (cAMShapeTool == null)
                {
                    CurrentCanvas.SetCommand(new NoneCommand());
                    return;
                }
                cAMShapeTool.Data = data;
            }
            CurrentCanvas.DataModel.BackgroundLayer.DeleteAll();
            this.camshapeTool_0 = cAMShapeTool;
            CamCanvas wPFCamCanvas = CurrentCanvas as CamCanvas;
            method_1(this.camshapeTool_0, wPFCamCanvas);
            this.camshapeTool_0 = smethod_39(this.camshapeTool_0.Clone() as CAMShapeTool, 3);
            CAMShapeTool camshapeTool_0 = list.First() as CAMShapeTool;
            string string_ = Convert.ToString(camshapeTool_0.Data);
            IPartInfo partInfoFromData = PartPanelHelper.GetPartInfoFromData(string_, wPFCamCanvas);
            if (partInfoFromData != null)
            {
                partInfoFromData.UpdateNestedPartQuantity(-1, wPFCamCanvas.CurrentSheetReplicateCount);
                int_4 = PartPanelHelper.GetRemainingShapeCount(partInfoFromData, wPFCamCanvas.CurrentSheetReplicateCount);
                wPFCamCanvas.ToolPath.RemoveAll((LeadPoint leadPoint_0) => leadPoint_0.CamShape != null && leadPoint_0.CamShape.UniqueID == camshapeTool_0.UniqueID);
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
                    CAMShapeTool cAMShapeTool2 = this.camshapeTool_0.Clone() as CAMShapeTool;
                    LineTool lineTool = cAMShapeTool2.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.OfType<LineTool>().ElementAt(int_5);
                    LineHelper.LineMidpointWhole(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint);
                    double_4 = smethod_7(cAMShapeTool2.CAMShapeParam.ClosedShapeOuterLayer, lineTool, bool_6: true);
                    double_5 = smethod_7(cAMShapeTool2.CAMShapeParam.ClosedShapeOuterLayer, lineTool, bool_6: false);
                }
            }
        }

        private void method_4()
        {
            try
            {
                if (method_7(shapesMatrix_0) && shapesMatrix_0.ShapesMatrixEntries.Count > 0)
                {
                    method_8(shapesMatrix_0);
                    CurrentCanvas.DataModel.BackgroundLayer.DeleteAll();
                    shapesMatrix_0.AllCamShapes.ForEach((CAMShapeTool camshapeTool_1) =>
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

        private void method_5()
        {
            CurrentCanvas.DataModel.BackgroundLayer.DeleteAll();
            if (CurrentCanvas is CamCanvas)
            {
                if (shapesMatrix_0.ShapesMatrixEntries.Count == 0)
                {
                    NormalCommonCut normalCommonCut = new();
                    normalCommonCut.ModifiedShape = camshapeTool_0.Clone() as CAMShapeTool;
                    normalCommonCut.OriginalShape = camshapeTool_0.Clone() as CAMShapeTool;
                    NormalCommonCut commonCutType_ = normalCommonCut;
                    shapesMatrix_0.AddShapesMatrixEntry(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.CenterOfGravityPoint, new List<string>(), camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer, camshapeTool_0, commonCutType_);
                    camshapeTool_0.DrawingFillColor = shapesMatrix_0.DrawingFillColor;
                }
                else
                {
                    foreach (Edge item2 in shapesMatrix_0.ShapesMatrixEntries.SelectMany((ShapesMatrixEntry shapesMatrixEntry_0) => shapesMatrixEntry_0.AllEdges))
                    {
                        item2.IsAdded = false;
                    }
                    smethod_12(shapesMatrix_0);
                    if (shapesMatrix_0.OuterCloseshape == null)
                    {
                        CurrentCanvas.DataModel.BackgroundLayer.DeleteAll();
                        shapesMatrix_0.ShapesMatrixEntries.Clear();
                        CurrentCanvas.DataModel.AddObject(CurrentCanvas.DataModel.BackgroundLayer, camshapeTool_0);
                        return;
                    }
                    smethod_11(shapesMatrix_0);
                    smethod_10(shapesMatrix_0);
                }
                CAMShapeTool cAMShapeTool = smethod_13(shapesMatrix_0);
                if (cAMShapeTool == null)
                {
                    return;
                }
                cAMShapeTool.UniqueID = IDrawObject.GenerateNewID("UID");
                string fileName = (string)(cAMShapeTool.Data = ApplicationExtensions.GetUniqueGroupPartFileName());
                new CCAImportExport().Save(new List<IDrawObject> { cAMShapeTool }, fileName);
                CAMShapeTool cAMShapeTool2 = camshapeTool_0;
                int count = shapesMatrix_0.ShapesMatrixEntries.Count;
                CAMShapeTool cAMShapeTool3 = cAMShapeTool;
                CamCanvas wPFCamCanvas = CurrentCanvas as CamCanvas;
                if (count == 0)
                {
                    return;
                }
                if (cAMShapeTool3 != null)
                {
                    int num = 1;
                    List<object> list = new();
                    int num2 = count;
                    string item = cAMShapeTool2.Data as string;
                    if (cAMShapeTool2.CAMShapeParam.CommonCutObjects.Count > 0)
                    {
                        CommonCutPartInfo commonCutPartInfo = PartPanelHelper.GetPartInfoFromData(cAMShapeTool2.Data as string, wPFCamCanvas) as CommonCutPartInfo;
                        num = commonCutPartInfo.ParentParts.Values.ElementAt(0);
                        item = commonCutPartInfo.ParentParts.Keys.Last().Data;
                    }
                    for (int num3 = 0; num3 < num2 * num; num3++)
                    {
                        list.Add(item);
                    }
                    CommonCutPartInfo commonCutPartInfo2 = PartPanelHelper.CreateCommonCutPart(cAMShapeTool3, list, shapesMatrix_0.CommonCutTypes.ToList(), wPFCamCanvas);
                    bool flag = false;
                    if (!unitPoint_1.IsEmpty)
                    {
                        wPFCamCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
                        CAMShapeTool cAMShapeTool4 = cAMShapeTool.Clone() as CAMShapeTool;
                        cAMShapeTool4.UpdateMeasurementsAndLocation();
                        wPFCamCanvas.DataModel.AddObject(wPFCamCanvas.DataModel.ActiveLayer, cAMShapeTool4);
                        commonCutPartInfo2.UpdateNestedPartQuantity(1, wPFCamCanvas.CurrentSheetReplicateCount);
                        wPFCamCanvas.DataModel.RemoveSelectedObjects();
                        wPFCamCanvas.DataModel.ActiveDrawingObjects.ForEach((IDrawObject idrawObject_0) =>
                        {
                            idrawObject_0.IsSelected = false;
                        });
                        wPFCamCanvas.PartsCollection.Add(commonCutPartInfo2);
                        LeadHelper.SetAutoCommonCutCuttingOrder(ref cAMShapeTool4, wPFCamCanvas);
                        wPFCamCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
                        flag = true;
                        autoCommonCutPartCutOrderPostEventHandler_0();
                    }
                    if (!flag)
                    {
                        wPFCamCanvas.PartsCollection.Add(commonCutPartInfo2);
                    }
                }
            }
            CurrentCanvas.SetCommand(new NoneCommand());
        }

        private bool method_6()
        {
            UnitPoint unitPoint_ = smethod_38(rectangleF_1, MousePoint);
            RectangleF rectangleF_ = smethod_9(camshapeTool_0, unitPoint_);
            if (!rectangleF_.Equals(rectangleF_0))
            {
                if (!rectangleF_1.ContainsIn4Precision(rectangleF_))
                {
                    rectangleF_ = smethod_37(rectangleF_1, rectangleF_);
                }
                rectangleF_0 = rectangleF_;
                return true;
            }
            return false;
        }

        private bool method_7(ShapesMatrix shapesMatrix_1)
        {
            return ManualCommonCutLevel switch
            {
                CommonEnums.ManualCommonCutLevel.MultipleLines => method_9(shapesMatrix_1),
                CommonEnums.ManualCommonCutLevel.SingleLine => method_11(shapesMatrix_1),
                _ => false,
            };
        }

        private void method_8(ShapesMatrix shapesMatrix_1)
        {
            foreach (Edge item in shapesMatrix_1.ShapesMatrixEntries.SelectMany((ShapesMatrixEntry shapesMatrixEntry_0) => shapesMatrixEntry_0.AllEdges))
            {
                item.IsAdded = false;
            }
            smethod_12(shapesMatrix_1);
            if (shapesMatrix_1.OuterCloseshape == null)
            {
                if (ManualCommonCutLevel == CommonEnums.ManualCommonCutLevel.SingleLine)
                {
                    shapesMatrix_1.ShapesMatrixEntries.Remove(shapesMatrix_1.ShapesMatrixEntries.Last());
                }
                else
                {
                    shapesMatrix_1.ShapesMatrixEntries.RemoveRange(1, shapesMatrix_1.ShapesMatrixEntries.Count - 1);
                }
            }
        }

        private bool method_9(ShapesMatrix shapesMatrix_1)
        {
            if (!method_6())
            {
                return false;
            }
            shapesMatrix_0.ShapesMatrixEntries.Clear();
            NormalCommonCut normalCommonCut = new();
            normalCommonCut.ModifiedShape = camshapeTool_0.Clone() as CAMShapeTool;
            normalCommonCut.OriginalShape = camshapeTool_0.Clone() as CAMShapeTool;
            NormalCommonCut commonCutType_ = normalCommonCut;
            shapesMatrix_0.AddShapesMatrixEntry(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.CenterOfGravityPoint, new List<string>(), camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer, camshapeTool_0, commonCutType_);
            CAMShapeTool associatedCamShape = shapesMatrix_1.ShapesMatrixEntries.First().AssociatedCamShape;
            bool bool_ = associatedCamShape.CAMShapeParam.CommonCutObjects.Count > 0;
            RectangleF rectangleF_ = rectangleF_0;
            rectangleF_.Inflate(1.0, 1.0);
            method_10(shapesMatrix_1.ShapesMatrixEntries.First().CommonCutType, rectangleF_, shapesMatrix_1, bool_);
            return true;
        }

        private void method_10(CommonCutType commonCutType_0, RectangleF rectangleF_2, ShapesMatrix shapesMatrix_1, bool bool_6)
        {
            CAMShapeTool modifiedShape = commonCutType_0.ModifiedShape;
            _ = modifiedShape.CenterOfGravityPoint;
            List<CommonCutType> list = new();
            Configuration configurationSettings = CurrentCanvas.ConfigurationSettings;
            List<IDrawObject> list2 = modifiedShape.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.Where((IDrawObject idrawObject_0) => idrawObject_0.ObjectType == CommonEnums.eShape.Line).ToList();
            IDrawObject item = list2[int_5];
            list2 = list2.OrderByDescending((IDrawObject idrawObject_0) => (idrawObject_0.ShapeParam as LineParameter).Length).ToList();
            int int_0 = list2.IndexOf(item);
            List<int> list3 = new();
            if (int_0 != -1)
            {
                list3.Add(int_0);
                list3.AddRange(from num in Enumerable.Range(0, list2.Count)
                               where num != int_0
                               select num);
            }
            else
            {
                list3.AddRange(Enumerable.Range(0, list2.Count));
            }
            List<IDrawObject> list_ = smethod_3(modifiedShape.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects);
            foreach (int item2 in list3)
            {
                IDrawObject drawObject = list2[item2];
                foreach (CommonCutType item3 in method_14(modifiedShape, drawObject as LineTool))
                {
                    CAMShapeTool modifiedShape2 = item3.ModifiedShape;
                    CloseShapeTool closeShapeTool = CloseShapeTool.GetClosedShape(modifiedShape2.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects, configurationSettings.ToleranceValue, bool_0: false, bool_1: false).FirstOrDefault();
                    if (closeShapeTool == null)
                    {
                        continue;
                    }
                    modifiedShape2.CAMShapeParam.ClosedShapeOuterLayer = closeShapeTool;
                    if (!rectangleF_2.ContainsIn4Precision(closeShapeTool.BoundingBox))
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
                        bool bool_7 = ManualCommonCutType != CommonEnums.ManualCommonCutType.MovementFirst;
                        HashSet<string> hashSet_2 = new();
                        List<string> list_2 = new();
                        modifiedShape2 = modifiedShape2.Clone() as CAMShapeTool;
                        if (smethod_17(shapesMatrix_1.ShapesMatrixEntries, closeShapeTool, ref hashSet_, ref hashSet_2, ref list_2, bool_7, bool_6))
                        {
                            list.Add(item3);
                            item3.Parent = commonCutType_0;
                            shapesMatrix_1.AddShapesMatrixEntry(closeShapeTool.CenterOfGravityPoint, list_2, closeShapeTool, modifiedShape2, item3, hashSet_.Union(hashSet_2).ToList());
                            break;
                        }
                    }
                }
            }
            list.Reverse();
            foreach (CommonCutType item4 in list)
            {
                if (shapesMatrix_1.ShapesMatrixEntries.Count < int_4)
                {
                    method_10(item4, rectangleF_2, shapesMatrix_1, bool_6);
                    continue;
                }
                break;
            }
        }

        private bool method_11(ShapesMatrix shapesMatrix_1)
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
            method_12(shapesMatrix_1.ShapesMatrixEntries.Last().CommonCutType, shapesMatrix_1, bool_);
            return true;
        }

        private void method_12(CommonCutType commonCutType_0, ShapesMatrix shapesMatrix_1, bool bool_6)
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
                foreach (CommonCutType item2 in method_14(camshapeTool_0, item))
                {
                    CAMShapeTool modifiedShape = item2.ModifiedShape;
                    CloseShapeTool closeShapeTool = CloseShapeTool.GetClosedShape(modifiedShape.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects, configurationSettings.ToleranceValue, bool_0: false, bool_1: false).FirstOrDefault();
                    if (closeShapeTool == null)
                    {
                        continue;
                    }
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
                        bool bool_7 = ManualCommonCutType != CommonEnums.ManualCommonCutType.MovementFirst;
                        HashSet<string> hashSet_2 = new();
                        List<string> list_2 = new();
                        modifiedShape = modifiedShape.Clone() as CAMShapeTool;
                        if (smethod_17(shapesMatrix_1.ShapesMatrixEntries, closeShapeTool, ref hashSet_, ref hashSet_2, ref list_2, bool_7, bool_6))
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

        private List<CommonCutType> method_14(CAMShapeTool camshapeTool_1, LineTool lineTool_1)
        {
            return ManualCommonCutType switch
            {
                CommonEnums.ManualCommonCutType.MirrorFirst => method_15(camshapeTool_1, lineTool_1),
                CommonEnums.ManualCommonCutType.RotationFirst => method_16(camshapeTool_1, lineTool_1),
                CommonEnums.ManualCommonCutType.MovementFirst => method_17(camshapeTool_1, lineTool_1),
                _ => method_15(camshapeTool_1, lineTool_1),
            };
        }

        private List<CommonCutType> method_15(CAMShapeTool camshapeTool_1, LineTool lineTool_1)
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

        private List<CommonCutType> method_16(CAMShapeTool camshapeTool_1, LineTool lineTool_1)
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

        private List<CommonCutType> method_17(CAMShapeTool camshapeTool_1, LineTool lineTool_1)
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
            LineHelper.LineMidpointWhole(lineTool_1.LineParam.StartPoint, lineTool_1.LineParam.EndPoint);
            CAMShapeTool camshapeTool_3 = camshapeTool_1.Clone() as CAMShapeTool;
            LineTool lineTool2 = lineTool_1.Clone() as LineTool;
            lineTool2.Id = lineTool_1.Id;
            foreach (CAMShapeTool item in smethod_6(camshapeTool_3))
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

        private static List<IDrawObject> smethod_3(List<IDrawObject> list_0)
        {
            List<IDrawObject> list = new();
            Dictionary<IDrawObject, RectangleF> source = list_0.ToDictionary((IDrawObject idrawObject_0) => idrawObject_0, (IDrawObject idrawObject_0) => idrawObject_0.GetBoundingRect());
            IDrawObject key = (from keyValuePair_0 in source
                               where keyValuePair_0.Key is LineTool
                               orderby keyValuePair_0.Value.Location.X, keyValuePair_0.Value.Location.Y, keyValuePair_0.Value.Width
                               select keyValuePair_0).First().Key;
            int num = list_0.IndexOf(key);
            if (num != 0)
            {
                list.AddRange(list_0.Skip(num));
                list.AddRange(list_0.Take(num));
                return list;
            }
            return list_0;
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
            if (smethod_32(camshapeTool_2.BoundingBox, cAMShapeTool.BoundingBox, 3))
            {
                return null;
            }
            cAMShapeTool.MoveShape(camshapeTool_2.CurrentLocation.Location);
            cAMShapeTool.UpdateMeasurementsAndLocation();
            return cAMShapeTool;
        }

        private static List<CAMShapeTool> smethod_6(CAMShapeTool camshapeTool_1)
        {
            List<CAMShapeTool> list = new();
            RectangleF boundingBox = camshapeTool_1.BoundingBox;
            boundingBox.Inflate(CommonConstants.DigitOneTolerance, CommonConstants.DigitOneTolerance);
            CAMShapeTool cAMShapeTool = camshapeTool_1.Clone() as CAMShapeTool;
            cAMShapeTool.MoveShape(new UnitPoint(double_4, 0.0));
            cAMShapeTool.UpdateMeasurementsAndLocation();
            RectangleF boundingBox2 = cAMShapeTool.BoundingBox;
            boundingBox2.Inflate(CommonConstants.DigitOneTolerance, CommonConstants.DigitOneTolerance);
            if (smethod_32(boundingBox2, boundingBox, 3))
            {
                list.Add(cAMShapeTool);
            }
            CAMShapeTool cAMShapeTool2 = camshapeTool_1.Clone() as CAMShapeTool;
            cAMShapeTool2.MoveShape(new UnitPoint(0.0, double_5));
            cAMShapeTool2.UpdateMeasurementsAndLocation();
            RectangleF boundingBox3 = cAMShapeTool2.BoundingBox;
            boundingBox3.Inflate(CommonConstants.DigitOneTolerance, CommonConstants.DigitOneTolerance);
            if (smethod_32(boundingBox3, boundingBox, 3))
            {
                list.Add(cAMShapeTool2);
            }
            return list;
        }

        private static double smethod_7(CloseShapeTool closeShapeTool_0, LineTool lineTool_1, bool bool_6)
        {
            List<LineTool> source = (from lineTool in closeShapeTool_0.CloseShapeParam.DrawingObjects.OfType<LineTool>()
                                     where lineTool != lineTool_1
                                     select lineTool).ToList();
            double double_0 = LineHelper.LineAngle(lineTool_1.LineParam.StartPoint, lineTool_1.LineParam.EndPoint) % 180.0;
            UnitPoint unitPoint_0 = LineHelper.LineMidpointWhole(lineTool_1.LineParam.StartPoint, lineTool_1.LineParam.EndPoint);
            List<LineTool> source2 = source.Where((LineTool lineTool) => LineHelper.LineAngle(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint) % 180.0 == double_0).ToList();
            if (bool_6)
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
                        if (!smethod_8(double_1, double_2, lineTool.LineParam.StartPoint.YWhole) && !smethod_8(double_1, double_2, lineTool.LineParam.EndPoint.YWhole))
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
                                         where smethod_8(double_3, double_4, lineTool.LineParam.StartPoint.XWhole) || smethod_8(double_3, double_4, lineTool.LineParam.EndPoint.XWhole) || (lineTool.LineParam.StartPoint.XWhole <= double_3 && lineTool.LineParam.EndPoint.XWhole >= double_4)
                                         select LineHelper.LineMidpointWhole(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint)).ToList();
                if (list2.Count > 0)
                {
                    return list2.Max((UnitPoint unitPoint) => Math.Abs(unitPoint.YWhole - unitPoint_0.YWhole));
                }
            }
            return 0.0;
        }

        private static bool smethod_8(double double_6, double double_7, double double_8)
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

        private static RectangleF smethod_9(CAMShapeTool camshapeTool_1, UnitPoint unitPoint_2)
        {
            double num = unitPoint_2.XWhole - camshapeTool_1.CurrentLocation.X;
            double num2 = unitPoint_2.YWhole - camshapeTool_1.CurrentLocation.Y;
            if (num > 0.0 && num2 > 0.0)
            {
                num2 += camshapeTool_1.BoundingBox.Height - num2 % camshapeTool_1.BoundingBox.Height;
                num += camshapeTool_1.BoundingBox.Width - num % camshapeTool_1.BoundingBox.Width;
                return new RectangleF(camshapeTool_1.CurrentLocation.X, camshapeTool_1.CurrentLocation.Y, num, num2);
            }
            if (num > 0.0 && num2 < 0.0)
            {
                double left = camshapeTool_1.CurrentLocation.Left;
                double yWhole = unitPoint_2.YWhole;
                num2 = Math.Abs(camshapeTool_1.CurrentLocation.Bottom - unitPoint_2.YWhole);
                double num3 = camshapeTool_1.BoundingBox.Height - num2 % camshapeTool_1.BoundingBox.Height;
                num2 += num3;
                yWhole -= num3;
                num += camshapeTool_1.BoundingBox.Width - num % camshapeTool_1.BoundingBox.Width;
                return new RectangleF(left, yWhole, num, num2);
            }
            if (num < 0.0 && num2 > 0.0)
            {
                double xWhole = unitPoint_2.XWhole;
                double top = camshapeTool_1.CurrentLocation.Top;
                num = camshapeTool_1.CurrentLocation.Right - unitPoint_2.XWhole;
                num2 = unitPoint_2.YWhole - camshapeTool_1.CurrentLocation.Top;
                num2 += camshapeTool_1.BoundingBox.Height - num2 % camshapeTool_1.BoundingBox.Height;
                double num4 = camshapeTool_1.BoundingBox.Width - num % camshapeTool_1.BoundingBox.Width;
                num += num4;
                xWhole -= num4;
                return new RectangleF(xWhole, top, num, num2);
            }
            double xWhole2 = unitPoint_2.XWhole;
            double yWhole2 = unitPoint_2.YWhole;
            num = camshapeTool_1.CurrentLocation.Right - unitPoint_2.XWhole;
            num2 = camshapeTool_1.CurrentLocation.Bottom - unitPoint_2.YWhole;
            double num5 = camshapeTool_1.BoundingBox.Width - num % camshapeTool_1.BoundingBox.Width;
            double num6 = camshapeTool_1.BoundingBox.Height - num2 % camshapeTool_1.BoundingBox.Height;
            num += num5;
            num2 += num6;
            xWhole2 -= num5;
            yWhole2 -= num6;
            return new RectangleF(xWhole2, yWhole2, num, num2);
        }

        private static void smethod_10(ShapesMatrix shapesMatrix_1)
        {
            shapesMatrix_1.CommonCutObjects = new List<IDrawObject>();
            List<Edge> list = new();
            List<Edge> source = shapesMatrix_1.ShapesMatrixEntries.SelectMany((ShapesMatrixEntry shapesMatrixEntry_0) => shapesMatrixEntry_0.CommonDrawObjs.Select((IDrawObject idrawObject_0) => new Edge(idrawObject_0))).ToList();
            IEnumerable<CloseShapeTool> ienumerable_0 = shapesMatrix_1.Holes.Union(new List<CloseShapeTool> { shapesMatrix_1.OuterCloseshape }).Union(shapesMatrix_1.TempHoles);
            int num = 0;
            do
            {
                list = source.Where((Edge edge) => !edge.IsAdded).ToList();
                if (list.Count == 0)
                {
                    break;
                }
                List<Edge> list2 = new();
                Edge edge_0 = (from edge in list
                               where ienumerable_0.Any((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.IsPointOn(edge.StartPoint, bool_0: true) || closeShapeTool_0.IsPointOn(edge.EndPoint, bool_0: true))
                               orderby edge.BoundingRectangle.Location.X, edge.BoundingRectangle.Location.Y
                               select edge).FirstOrDefault();
                if (edge_0 == null)
                {
                    break;
                }
                IEnumerable<CloseShapeTool> source2 = shapesMatrix_1.Holes.Union(shapesMatrix_1.TempHoles);
                if (!shapesMatrix_1.OuterCloseshape.IsPointOn(edge_0.EndPoint, bool_0: true) && !shapesMatrix_1.OuterCloseshape.IsPointOn(edge_0.StartPoint, bool_0: true) && !source2.Any((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.IsPointOn(edge_0.EndPoint, bool_0: true)) && !source2.Any((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.IsPointOn(edge_0.StartPoint, bool_0: true)))
                {
                    edge_0.IsAdded = true;
                    list = source.Where((Edge edge) => !edge.IsAdded).ToList();
                    continue;
                }
                if (shapesMatrix_1.OuterCloseshape.IsPointOn(edge_0.EndPoint, bool_0: true) && !shapesMatrix_1.OuterCloseshape.IsPointOn(edge_0.StartPoint, bool_0: true))
                {
                    edge_0.DrawObject.ShapeParam.ChangeParameterOrder();
                }
                num = list.FindIndex((Edge edge) => edge.Id.Equals(edge_0.Id));
                string id = list[num].Id;
                list2.Add(list[num]);
                list[num].IsAdded = true;
                int num2 = 0;
                bool flag = false;
                while (true)
                {
                    Edge edge_1 = list2[num2];
                    string string_0 = list2[num2].Id;
                    list = source.Where((Edge edge) => !edge.IsAdded).ToList();
                    List<Edge> list3 = (from edge in list.Select((Edge edge) =>
                        {
                            if (edge.Id.Equals(string_0))
                            {
                                return null;
                            }
                            if (edge.StartPoint.EqualsInPrecision(edge_1.EndPoint, 0.01))
                            {
                                edge.StartPoint = edge_1.EndPoint;
                                return edge;
                            }
                            if (edge.EndPoint.EqualsInPrecision(edge_1.EndPoint, 0.01))
                            {
                                edge.SwapDirection();
                                edge.StartPoint = edge_1.EndPoint;
                                return edge;
                            }
                            return null;
                        })
                                        where edge != null
                                        select edge).ToList();
                    if (list3.Count == 0)
                    {
                        if (list2.Count > 1)
                        {
                            break;
                        }
                        if (!flag)
                        {
                            edge_1.SwapDirection();
                            flag = !flag;
                            continue;
                        }
                        flag = !flag;
                        break;
                    }
                    Edge edge_2 = list3.Aggregate((Edge edge, Edge edge2) =>
                    {
                        double num4 = smethod_29(edge_1, edge);
                        double num5 = smethod_29(edge_1, edge2);
                        double num6 = LineHelper.LineAngle(edge_1.StartPoint, edge_1.EndPoint);
                        double num7 = LineHelper.LineAngle(edge.StartPoint, edge.EndPoint);
                        double num8 = LineHelper.LineAngle(edge2.StartPoint, edge2.EndPoint);
                        if (num7.EqualsInPrecision4(num6))
                        {
                            return edge;
                        }
                        if (num8.EqualsInPrecision4(num6))
                        {
                            return edge2;
                        }
                        if ((Math.Round(num4, 3) % 180.0).EqualsInPrecision(0.0, 0.1))
                        {
                            return edge;
                        }
                        if ((Math.Round(num5, 3) % 180.0).EqualsInPrecision(0.0, 0.1))
                        {
                            return edge2;
                        }
                        return (num4 < num5) ? edge2 : edge;
                    });
                    if (edge_2.Id.Equals(id))
                    {
                        break;
                    }
                    int num3 = Enumerable.Count(list2, (Edge edge) => edge.Id.Equals(edge_2.Id));
                    if (num3 > 0)
                    {
                        break;
                    }
                    edge_2.IsAdded = true;
                    list2.Add(edge_2);
                    num2++;
                }
                List<IDrawObject> list_ = list2.Select((Edge edge) => edge.DrawObject).ToList();
                PolyLineTool polyLineTool_0 = PolyLineTool.GetPolyLine(ShapeHelper.GetShapePoints(list_).ToArray());
                ienumerable_0.SelectMany((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.GetPolylinePoints(isAllPoints: false)).ToArray();
                if (ienumerable_0.Any((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.IsPointOn(polyLineTool_0.PolyLineParam.Points.First(), bool_0: true)) && ienumerable_0.Any((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.IsPointOn(polyLineTool_0.PolyLineParam.Points.Last(), bool_0: true)))
                {
                    if (shapesMatrix_1.CommonCutObjects.Count > 0)
                    {
                        UnitPoint unitPoint = shapesMatrix_1.CommonCutObjects.Last().ShapeParam.Points.Last();
                        UnitPoint unitPoint2 = polyLineTool_0.ShapeParam.Points.First();
                        UnitPoint unitPoint3 = polyLineTool_0.ShapeParam.Points.Last();
                        if (PointHelper.Distance(unitPoint2, unitPoint) > PointHelper.Distance(unitPoint3, unitPoint))
                        {
                            polyLineTool_0.ShapeParam.ChangeParameterOrder();
                        }
                    }
                    shapesMatrix_1.CommonCutObjects.Add(polyLineTool_0);
                    list = source.Where((Edge edge) => !edge.IsAdded).ToList();
                }
                else
                {
                    list2.Take(list2.Count - 1).ToList().ForEach((Edge edge) =>
                    {
                        edge.IsAdded = false;
                    });
                }
            }
            while (list.Count > 0);
        }

        private static void smethod_11(ShapesMatrix shapesMatrix_1)
        {
            List<Edge> source = shapesMatrix_1.ShapesMatrixEntries.SelectMany((ShapesMatrixEntry shapesMatrixEntry_0) => shapesMatrixEntry_0.AvailableEdges).ToList();
            List<IDrawObject> list_ = source.Select((Edge edge_0) => edge_0.DrawObject).ToList();
            List<CloseShapeTool> closedShape = CloseShapeTool.GetClosedShape(list_, CommonConstants.MeetTolerance, bool_0: false, bool_1: false, bool_2: false);
            closedShape = closedShape.Where((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.CloseShapeParam.DrawingObjects.Count > 1).ToList();
            shapesMatrix_1.Holes = closedShape;
            if (shapesMatrix_1.ShapesMatrixEntries[0].AssociatedCamShape.CAMShapeParam.CommonCutObjects.Count > 0)
            {
                IEnumerable<CloseShapeTool> collection = shapesMatrix_1.ShapesMatrixEntries.SelectMany((ShapesMatrixEntry shapesMatrixEntry_0) => shapesMatrixEntry_0.AssociatedCamShape.CAMShapeParam.ClosedShapeInnerObjects);
                shapesMatrix_1.TempHoles.AddRange(collection);
            }
        }

        private static void smethod_12(ShapesMatrix shapesMatrix_1)
        {
            List<Edge> list = shapesMatrix_1.ShapesMatrixEntries.SelectMany((ShapesMatrixEntry shapesMatrixEntry_0) => shapesMatrixEntry_0.AvailableEdges).ToList();
            if (list.Count == 0)
            {
                return;
            }
            List<Edge> list2 = new();
            Edge edge_0 = (from edge in list
                           orderby edge.BoundingRectangle.Location.X, edge.BoundingRectangle.Location.Y
                           select edge).First();
            double num = LineHelper.LineAngle(edge_0.StartPoint, edge_0.EndPoint);
            if (num > 0.0 && num <= 180.0)
            {
                edge_0.DrawObject.ShapeParam.ChangeParameterOrder();
            }
            int index = list.FindIndex((Edge edge) => edge.Id.Equals(edge_0.Id));
            string id = list[index].Id;
            list2.Add(list[index]);
            list[index].IsAdded = true;
            int num2 = 0;
            List<string> list_0 = new();
            list_0.Add(list[index].Id);
            while (true)
            {
                Edge edge_1 = list2[num2];
                string string_0 = list2[num2].Id;
                IEnumerable<Edge> source = from edge in list.Where((Edge edge) => !edge.Id.Equals(string_0) && !list_0.Contains(edge.Id)).Select((Edge edge) =>
                    {
                        if (edge.StartPoint.EqualsInPrecision(edge_1.EndPoint, 0.01))
                        {
                            edge.StartPoint = edge_1.EndPoint;
                            return edge;
                        }
                        if (edge.EndPoint.EqualsInPrecision(edge_1.EndPoint, 0.01))
                        {
                            edge.SwapDirection();
                            edge.StartPoint = edge_1.EndPoint;
                            return edge;
                        }
                        return null;
                    })
                                           where edge != null
                                           select edge;
                if (source.Count() == 0)
                {
                    break;
                }
                Edge edge_2 = source.Aggregate((Edge edge, Edge edge2) =>
                {
                    double num4 = smethod_29(edge_1, edge);
                    double num5 = smethod_29(edge_1, edge2);
                    return (num4 <= num5) ? edge : edge2;
                });
                if (edge_2.Id.Equals(id))
                {
                    break;
                }
                int num3 = Enumerable.Count(list2, (Edge edge) => edge.Id.Equals(edge_2.Id));
                if (num3 > 0)
                {
                    break;
                }
                edge_2.IsAdded = true;
                list2.Add(edge_2);
                list_0.Add(edge_2.Id);
                num2++;
            }
            List<CloseShapeTool> closedShape = CloseShapeTool.GetClosedShape(list2.Select((Edge edge) => edge.DrawObject).ToList(), 0.5, bool_0: false, bool_1: false);
            if (closedShape != null && closedShape.Count != 0 && closedShape.Count <= 1)
            {
                shapesMatrix_1.OuterCloseshape = closedShape.Single();
            }
            else
            {
                shapesMatrix_1.OuterCloseshape = null;
            }
        }

        private static CAMShapeTool smethod_13(ShapesMatrix shapesMatrix_1)
        {
            if (shapesMatrix_1.OuterCloseshape != null && (shapesMatrix_1.ShapesMatrixEntries.Count <= 1 || shapesMatrix_1.CommonCutObjects.Count != 0))
            {
                List<IDrawObject> drawingObjects = shapesMatrix_1.OuterCloseshape.CloseShapeParam.DrawingObjects;
                shapesMatrix_1.OuterCloseshape.CloseShapeParam.DrawingObjects = ShapeHelper.ArrangeShapesInContinuousOrder(drawingObjects, CommonEnums.eArc3PDirection.kCW);
                shapesMatrix_1.OuterCloseshape.CloseShapeParam.DrawingObjects = ShapeHelper.ConvertCurveToArc(shapesMatrix_1.OuterCloseshape.CloseShapeParam.DrawingObjects);
                List<CloseShapeTool> list = new();
                list.Add(shapesMatrix_1.OuterCloseshape);
                List<CloseShapeTool> list2 = list;
                List<CloseShapeTool> list3 = new();
                List<CloseShapeTool> list4 = new();
                List<IDrawObject> list5 = new();
                if (shapesMatrix_1.Holes != null && shapesMatrix_1.Holes.Count > 0)
                {
                    shapesMatrix_1.Holes.ForEach((CloseShapeTool closeShapeTool_0) =>
                    {
                        closeShapeTool_0.IsOuterShape = false;
                    });
                    list2.AddRange(shapesMatrix_1.Holes);
                }
                list2.AddRange(shapesMatrix_1.InnerCloseShapes);
                list3.AddRange(shapesMatrix_1.MarkingShapes);
                list4.AddRange(shapesMatrix_1.OpenShapes);
                list5.AddRange(shapesMatrix_1.CommonCutObjects);
                list2.ForEach((CloseShapeTool closeShapeTool_0) =>
                {
                    closeShapeTool_0.ClearParentObjects();
                });
                CAMShapeTool cAMShapeTool = new(list2, list3, list4, list5, bool_0: true);
                if (cAMShapeTool != null && cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer != null)
                {
                    cAMShapeTool.DrawingFillColor = shapesMatrix_1.DrawingFillColor;
                    return cAMShapeTool;
                }
                return null;
            }
            return shapesMatrix_1.ShapesMatrixEntries.First().AssociatedCamShape;
        }

        private static CAMShapeTool smethod_14(CAMShapeTool camshapeTool_1)
        {
            PointF location = camshapeTool_1.CurrentLocation.Location;
            double rotationAngle = camshapeTool_1.RotationAngle;
            List<IDrawObject> list = Class2453.smethod_0(camshapeTool_1.Data as string).Open(camshapeTool_1.Data as string);
            if (list.OfType<CAMShapeTool>().Count() > 0)
            {
                camshapeTool_1 = list.OfType<CAMShapeTool>().First();
            }
            else
            {
                list = CorrectContourCommand.CorrectShapesForCam(list);
                camshapeTool_1 = new CAMShapeTool(list);
            }
            camshapeTool_1.MoveShape(new PointF(0.0, 0.0));
            camshapeTool_1.UpdateMeasurementsAndLocation();
            Configuration configuration = Configuration.GetConfiguration();
            bool flag = true;
            camshapeTool_1.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects = ShapeHelper.ConvertShapesToLinesAndCurves(camshapeTool_1.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects);
            CAMShapeTool cAMShapeTool = (camshapeTool_1.CAMShapeParam.CommonCutObjects == null || camshapeTool_1.CAMShapeParam.CommonCutObjects.Count <= 0) ? ShapeHelperExtended.OffsetCamShape_SharpCorner(camshapeTool_1, configuration.CuttingOffset / 2.0, bool_0: false, out flag) : camshapeTool_1;
            if (cAMShapeTool != null && cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer != null)
            {
                cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects = ShapeHelper.ArrangeShapesInContinuousOrder(cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects, CommonEnums.eArc3PDirection.kCCW);
                List<IDrawObject> drawingObjects = cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects;
                for (int i = 0; i < drawingObjects.Count; i++)
                {
                    int index = (i + 1) % drawingObjects.Count;
                    IDrawObject drawObject = drawingObjects[i];
                    IDrawObject drawObject2 = drawingObjects[index];
                    if (drawObject.ObjectType == CommonEnums.eShape.Line && drawObject2.ObjectType == CommonEnums.eShape.Line)
                    {
                        LineTool lineTool = drawObject as LineTool;
                        LineTool lineTool2 = drawObject2 as LineTool;
                        if (lineTool.LineParam.Angle.EqualsInPrecision(lineTool2.LineParam.Angle, 0.01))
                        {
                            lineTool.LineParam.EndPoint = lineTool2.LineParam.EndPoint;
                            drawingObjects.RemoveAt(index);
                            i--;
                        }
                    }
                }
                camshapeTool_1 = cAMShapeTool;
                camshapeTool_1.CAMShapeParam.ClosedShapeOuterLayer = CloseShapeTool.GetClosedShape(cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects, configuration.ToleranceValue, bool_0: false, bool_1: false, bool_2: true).SingleOrDefault();
                if (camshapeTool_1.CAMShapeParam.ClosedShapeOuterLayer == null)
                {
                    return null;
                }
                camshapeTool_1.RotateShape(rotationAngle, camshapeTool_1.CenterOfGravityPoint);
                camshapeTool_1.MoveShape(location);
                camshapeTool_1.UpdateMeasurementsAndLocation();
                List<IDrawObject> ienumerable_ = camshapeTool_1.CAMShapeParam.CommonCutObjects.Select((IDrawObject idrawObject_0) => idrawObject_0.Clone()).ToList();
                camshapeTool_1.CAMShapeParam.CommonCutObjects.Clear();
                camshapeTool_1.CAMShapeParam.CommonCutObjects.AddRange(smethod_35(ienumerable_));
                return camshapeTool_1;
            }
            return null;
        }

        private static bool smethod_17(List<ShapesMatrixEntry> list_0, CloseShapeTool closeShapeTool_0, ref HashSet<string> hashSet_0, ref HashSet<string> hashSet_1, ref List<string> list_1, bool bool_6, bool bool_7)
        {
            list_1 = new List<string>();
            RectangleF rectangleF_0 = closeShapeTool_0.BoundingBox;
            rectangleF_0.Inflate(1.0, 1.0);
            IEnumerable<ShapesMatrixEntry> enumerable = list_0.Where((ShapesMatrixEntry shapesMatrixEntry_0) => shapesMatrixEntry_0.AssociatedCloseShape.BoundingBox.IntersectsWith(rectangleF_0));
            foreach (ShapesMatrixEntry item in enumerable)
            {
                CloseShapeTool associatedCloseShape = item.AssociatedCloseShape;
                List<string> list_2 = new();
                Dictionary<string, List<string>> dictionary_ = new();
                ManualNestingCollisionResult manualNestingCollisionResult = smethod_19(associatedCloseShape, closeShapeTool_0, ref list_2, ref dictionary_);
                if (manualNestingCollisionResult.IntersectionResult != IntersectionDetectionHelper.IntersectionResult.NoIntersection)
                {
                    return false;
                }
            }
            foreach (ShapesMatrixEntry item2 in enumerable)
            {
                CloseShapeTool associatedCloseShape2 = item2.AssociatedCloseShape;
                List<string> list_3 = new();
                Dictionary<string, List<string>> dictionary_2 = new();
                ManualNestingCollisionResult manualNestingCollisionResult2 = smethod_19(associatedCloseShape2, closeShapeTool_0, ref list_3, ref dictionary_2);
                if (manualNestingCollisionResult2.IntersectionResult != IntersectionDetectionHelper.IntersectionResult.NoIntersection)
                {
                    continue;
                }
                if (!bool_6 && dictionary_2.Count > 0)
                {
                    List<Class1918> list = new();
                    List<Class1918> list2 = new();
                    List<string> list_4 = dictionary_2.Keys.Distinct().ToList();
                    List<IDrawObject> source = associatedCloseShape2.CloseShapeParam.DrawingObjects.Where((IDrawObject idrawObject_0) => list_4.Contains(idrawObject_0.Id)).ToList();
                    List<string> list_5 = dictionary_2.Values.SelectMany((List<string> result) => result).Distinct().ToList();
                    List<IDrawObject> source2 = closeShapeTool_0.CloseShapeParam.DrawingObjects.Where((IDrawObject idrawObject_0) => list_5.Contains(idrawObject_0.Id)).ToList();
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
                    closeShapeTool_0.CloseShapeParam.DrawingObjects.RemoveAll((IDrawObject idrawObject_0) => list_5.Contains(idrawObject_0.Id));
                    closeShapeTool_0.CloseShapeParam.DrawingObjects.AddRange(list2.Select((Class1918 class1918_0) => class1918_0.Line));
                    foreach (string item4 in from class1918_0 in list2
                                             where class1918_0.Boolean_0
                                             select class1918_0.Line.Id)
                    {
                        hashSet_1.Add(item4);
                    }
                    closeShapeTool_0.ForceUpdate();
                    item2.AllEdges.RemoveAll((Edge edge_0) => list_4.Contains(edge_0.DrawObject.Id));
                    item2.AssociatedCloseShape.CloseShapeParam.DrawingObjects.RemoveAll((IDrawObject idrawObject_0) => list_4.Contains(idrawObject_0.Id));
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
                if (list_3.Count <= 0)
                {
                    continue;
                }
                foreach (string item6 in list_3)
                {
                    hashSet_0.Add(item6);
                }
                List<string> list_6 = list_3;
                CloseShapeTool closeShapeTool_1 = closeShapeTool_0;
                if (list_6.Count <= 1 && (list_6.Count <= 0 || !bool_7))
                {
                    if (list_6.Count <= 0)
                    {
                        continue;
                    }
                    int num = closeShapeTool_1.CloseShapeParam.DrawingObjects.FindIndex((IDrawObject idrawObject_0) => idrawObject_0.Id.Equals(list_6.First()));
                    if (num > -1)
                    {
                        list_1.Add(closeShapeTool_1.CloseShapeParam.DrawingObjects[num].Id);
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
                list_1.AddRange(list_6);
                int num3 = 0;
                foreach (IDrawObject item7 in list_1.SelectMany((string value2) => closeShapeTool_1.CloseShapeParam.DrawingObjects.Where((IDrawObject idrawObject_0) => idrawObject_0.Id.Equals(value2))))
                {
                    LineTool lineTool = item7 as LineTool;
                    UnitPoint unitPoint_3 = lineTool.LineParam.StartPoint;
                    UnitPoint unitPoint_4 = lineTool.LineParam.EndPoint;
                    Dictionary<ShapesMatrixEntry, List<Edge>> source4 = list_0.ToDictionary((ShapesMatrixEntry shapesMatrixEntry_0) => shapesMatrixEntry_0, (ShapesMatrixEntry shapesMatrixEntry_0) => shapesMatrixEntry_0.AllEdges.Where((Edge edge_0) =>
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
                if (num3 < list_1.Count)
                {
                }
            }
            return true;
        }

        private static bool smethod_18(IEnumerable<CloseShapeTool> ienumerable_0, CloseShapeTool closeShapeTool_0, ref HashSet<string> hashSet_0)
        {
            RectangleF rectangleF_0 = closeShapeTool_0.BoundingBox;
            rectangleF_0.Inflate(1.0, 1.0);
            IEnumerable<CloseShapeTool> enumerable = ienumerable_0.Where((CloseShapeTool closeShapeTool) => closeShapeTool.BoundingBox.IntersectsWith(rectangleF_0));
            foreach (CloseShapeTool item in enumerable)
            {
                List<string> list_ = new();
                ManualNestingCollisionResult manualNestingCollisionResult = smethod_20(item, closeShapeTool_0, ref list_);
                if (manualNestingCollisionResult.IntersectionResult == IntersectionDetectionHelper.IntersectionResult.NoIntersection)
                {
                    foreach (string item2 in list_)
                    {
                        hashSet_0.Add(item2);
                    }
                }
                else if (manualNestingCollisionResult.IntersectionResult == IntersectionDetectionHelper.IntersectionResult.Intersection)
                {
                    return false;
                }
            }
            return true;
        }

        private static ManualNestingCollisionResult smethod_19(CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, ref List<string> list_0, ref Dictionary<string, List<string>> dictionary_0)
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
                                    list_0.Add(item2.OriginalDrawing.Id);
                                    break;
                                case IntersectionDetectionHelper.IntersectionResult.Intersection:
                                    {
                                        CollisionStatus collisionStatus_ = new(CollisionStatus.IntersectionStatus.Intersection);
                                        return smethod_24(collisionStatus_);
                                    }
                            }
                        }
                        else
                        {
                            LightCurveParameter lightCurveParameter_ = item2 as LightCurveParameter;
                            CollisionStatus collisionStatus = CurveLineIntersectionOnly(lightCurveParameter_, lightLineParameter_, closeShapeTool_0);
                            if (collisionStatus.Intersection == CollisionStatus.IntersectionStatus.Intersection)
                            {
                                return smethod_24(collisionStatus);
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
                            return smethod_24(collisionStatus2);
                        }
                    }
                    else
                    {
                        LightCurveParameter lightCurveParameter_3 = item3 as LightCurveParameter;
                        CollisionStatus collisionStatus3 = CurveCurveIntersectionOnly(lightCurveParameter_2, lightCurveParameter_3);
                        if (collisionStatus3.Intersection == CollisionStatus.IntersectionStatus.Intersection)
                        {
                            return smethod_24(collisionStatus3);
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

        private static ManualNestingCollisionResult smethod_20(CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, ref List<string> list_0)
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
                            IntersectionDetectionHelper.IntersectionResult intersectionResult = LineLineIntersectionOnly(lightLineParameter_, lightLineParameter_2, closeShapeTool_0);
                            if (intersectionResult == (IntersectionDetectionHelper.IntersectionResult)9)
                            {
                                list_0.Add(item2.OriginalDrawing.Id);
                            }
                            if (intersectionResult == IntersectionDetectionHelper.IntersectionResult.Intersection)
                            {
                                CollisionStatus collisionStatus_ = new(CollisionStatus.IntersectionStatus.Intersection);
                                return smethod_24(collisionStatus_);
                            }
                        }
                        else
                        {
                            LightCurveParameter lightCurveParameter_ = item2 as LightCurveParameter;
                            CollisionStatus collisionStatus = CurveLineIntersectionOnly(lightCurveParameter_, lightLineParameter_, closeShapeTool_0);
                            if (collisionStatus.Intersection == CollisionStatus.IntersectionStatus.Intersection)
                            {
                                return smethod_24(collisionStatus);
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
                            return smethod_24(collisionStatus2);
                        }
                    }
                    else
                    {
                        LightCurveParameter lightCurveParameter_3 = item3 as LightCurveParameter;
                        CollisionStatus collisionStatus3 = CurveCurveIntersectionOnly(lightCurveParameter_2, lightCurveParameter_3);
                        if (collisionStatus3.Intersection == CollisionStatus.IntersectionStatus.Intersection)
                        {
                            return smethod_24(collisionStatus3);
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
                if (lightLineParameter_1.Points.Any((UnitPoint unitPoint_1) => smethod_23(unitPoint_1, unitPoint_0, 0.001)))
                {
                    UnitPoint unitPoint = LineHelper.LineMidpoint(lightLineParameter_1.Points[0], lightLineParameter_1.Points[1]);
                    result = (closeShapeTool_0.IsPointInside(unitPoint) && !closeShapeTool_0.IsPointOn(unitPoint, bool_0: true)) ? IntersectionDetectionHelper.IntersectionResult.Intersection : ((IntersectionDetectionHelper.IntersectionResult)10);
                }
                else if (lightLineParameter_0.Points.Any((UnitPoint unitPoint_1) => smethod_23(unitPoint_1, unitPoint_0, 0.001)))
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
                    func = (UnitPoint unitPoint_1) => smethod_23(unitPoint_1, unitPoint_0, CommonConstants.IntersectionTestTolerance);
                    if (points.Any(func))
                    {
                        UnitPoint unitPoint = lightLineParameter_0.Points.Where((UnitPoint unitPoint_1) => !smethod_23(unitPoint_1, unitPoint_0, CommonConstants.IntersectionTestTolerance)).First();
                        if (!closeShapeTool_0.IsPointInside(unitPoint) || closeShapeTool_0.IsPointOn(unitPoint, bool_0: true))
                        {
                            collisionStatus.Intersection = CollisionStatus.IntersectionStatus.NoIntersection;
                            continue;
                        }
                        collisionStatus.Intersection = CollisionStatus.IntersectionStatus.Intersection;
                        break;
                    }
                    if (lightCurveParameter_0.Points.Any((UnitPoint unitPoint_1) => smethod_23(unitPoint_1, unitPoint_0, CommonConstants.IntersectionTestTolerance)))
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

        private static IntersectionDetectionHelper.IntersectionResult smethod_21(double double_6, double double_7, double double_8, double double_9, double double_10, double double_11, double double_12, double double_13, ref double double_14, ref double double_15, double double_16 = double.NaN)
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

        private static bool smethod_22(UnitPoint unitPoint_2, UnitPoint unitPoint_3)
        {
            if (unitPoint_2.XWhole.EqualsInPrecision4(unitPoint_3.XWhole))
            {
                return unitPoint_2.YWhole.EqualsInPrecision4(unitPoint_3.YWhole);
            }
            return false;
        }

        private static bool smethod_23(UnitPoint unitPoint_2, UnitPoint unitPoint_3, double double_6)
        {
            if (unitPoint_2.XWhole.EqualsInPrecision(unitPoint_3.XWhole, double_6))
            {
                return unitPoint_2.YWhole.EqualsInPrecision(unitPoint_3.YWhole, double_6);
            }
            return false;
        }

        public static IntersectionDetectionHelper.IntersectionResult LineLineIntersection(UnitPoint unitPoint_2, UnitPoint unitPoint_3, UnitPoint unitPoint_4, UnitPoint unitPoint_5, ref UnitPoint unitPoint_6)
        {
            double double_ = double.NaN;
            double double_2 = double.NaN;
            IntersectionDetectionHelper.IntersectionResult intersectionResult2;
            if ((smethod_22(unitPoint_2, unitPoint_4) && smethod_22(unitPoint_3, unitPoint_5)) || (smethod_22(unitPoint_2, unitPoint_5) && smethod_22(unitPoint_3, unitPoint_4)))
            {
                intersectionResult2 = (IntersectionDetectionHelper.IntersectionResult)9;
            }
            else
            {
                IntersectionDetectionHelper.IntersectionResult intersectionResult = smethod_21(unitPoint_2.X, unitPoint_2.Y, unitPoint_3.X, unitPoint_3.Y, unitPoint_4.X, unitPoint_4.Y, unitPoint_5.X, unitPoint_5.Y, ref double_, ref double_2, 0.01);
                intersectionResult2 = intersectionResult;
                switch (intersectionResult2)
                {
                    case IntersectionDetectionHelper.IntersectionResult.Intersection:
                        if (!double.IsNaN(double_))
                        {
                            unitPoint_6 = new UnitPoint(double_, double_2);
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
            if (unitPoint_2.X.EqualsInPrecision4(unitPoint_3.X) && unitPoint_4.X.EqualsInPrecision4(unitPoint_5.X) && unitPoint_2.X.EqualsInPrecision4(unitPoint_5.X))
            {
                double y;
                double y2;
                if (unitPoint_2.Y > unitPoint_3.Y)
                {
                    y = unitPoint_2.Y;
                    y2 = unitPoint_3.Y;
                }
                else
                {
                    y = unitPoint_3.Y;
                    y2 = unitPoint_2.Y;
                }
                double y3;
                double y4;
                if (unitPoint_4.Y > unitPoint_5.Y)
                {
                    y3 = unitPoint_4.Y;
                    y4 = unitPoint_5.Y;
                }
                else
                {
                    y3 = unitPoint_5.Y;
                    y4 = unitPoint_4.Y;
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
            if (unitPoint_2.Y.EqualsInPrecision4(unitPoint_3.Y) && unitPoint_4.Y.EqualsInPrecision4(unitPoint_5.Y) && unitPoint_2.Y.EqualsInPrecision4(unitPoint_5.Y))
            {
                double x;
                double x2;
                if (unitPoint_2.X > unitPoint_3.X)
                {
                    x = unitPoint_2.X;
                    x2 = unitPoint_3.X;
                }
                else
                {
                    x = unitPoint_3.X;
                    x2 = unitPoint_2.X;
                }
                double x3;
                double x4;
                if (unitPoint_4.X > unitPoint_5.X)
                {
                    x3 = unitPoint_4.X;
                    x4 = unitPoint_5.X;
                }
                else
                {
                    x3 = unitPoint_5.X;
                    x4 = unitPoint_4.X;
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

        private static ManualNestingCollisionResult smethod_24(CollisionStatus collisionStatus_0)
        {
            return collisionStatus_0.Intersection switch
            {
                CollisionStatus.IntersectionStatus.NoIntersection => new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.NoIntersection),
                CollisionStatus.IntersectionStatus.Intersection => new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.Intersection),
                CollisionStatus.IntersectionStatus.IsInside => new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.IsInside),
                _ => throw new ArgumentOutOfRangeException(),
            };
        }

        private static void smethod_25(double double_6, IEnumerable<IDrawObject> ienumerable_0, CommonEnums.eFlipType eFlipType_0)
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

        private static void smethod_26(ref List<IDrawObject> list_0, LineTool lineTool_1)
        {
            double xWhole;
            if (lineTool_1.LineParam.StartPoint.XWhole.EqualsInPrecision4(lineTool_1.LineParam.EndPoint.XWhole))
            {
                xWhole = LineHelper.LineMidpoint(lineTool_1.LineParam.StartPoint, lineTool_1.LineParam.EndPoint).XWhole;
                smethod_25(xWhole, list_0, CommonEnums.eFlipType.XFlip);
                return;
            }
            if (lineTool_1.LineParam.StartPoint.YWhole.EqualsInPrecision4(lineTool_1.LineParam.EndPoint.YWhole))
            {
                xWhole = LineHelper.LineMidpoint(lineTool_1.LineParam.StartPoint, lineTool_1.LineParam.EndPoint).YWhole;
                smethod_25(xWhole, list_0, CommonEnums.eFlipType.YFlip);
                return;
            }
            double double_0 = LineHelper.LineAngle(lineTool_1.LineParam.StartPoint, lineTool_1.LineParam.EndPoint);
            UnitPoint unitPoint_0 = lineTool_1.LineParam.StartPoint;
            lineTool_1.RotateShape(0.0 - double_0, unitPoint_0);
            list_0.ForEach((IDrawObject idrawObject_0) =>
            {
                idrawObject_0.RotateShape(0.0 - double_0, unitPoint_0);
            });
            xWhole = LineHelper.LineMidpoint(lineTool_1.LineParam.StartPoint, lineTool_1.LineParam.EndPoint).YWhole;
            smethod_25(xWhole, list_0, CommonEnums.eFlipType.YFlip);
            list_0.ForEach((IDrawObject idrawObject_0) =>
            {
                idrawObject_0.RotateShape(double_0, unitPoint_0);
            });
        }

        private static void smethod_27(ref CloseShapeTool closeShapeTool_0, LineTool lineTool_1)
        {
            List<IDrawObject> list_ = closeShapeTool_0.CloseShapeParam.DrawingObjects;
            smethod_26(ref list_, lineTool_1);
            closeShapeTool_0.CloseShapeParam.DrawingObjects = list_;
        }

        public static void GetMirroredShape(ref CAMShapeTool camshapeTool_1, LineTool lineTool_1)
        {
            CloseShapeTool closeShapeTool_ = camshapeTool_1.CAMShapeParam.ClosedShapeOuterLayer;
            smethod_27(ref closeShapeTool_, lineTool_1.Clone() as LineTool);
            camshapeTool_1.CAMShapeParam.ClosedShapeOuterLayer = closeShapeTool_;
            for (int i = 0; i < camshapeTool_1.CAMShapeParam.ClosedShapeInnerObjects.Count; i++)
            {
                CloseShapeTool closeShapeTool_2 = camshapeTool_1.CAMShapeParam.ClosedShapeInnerObjects[i];
                smethod_27(ref closeShapeTool_2, lineTool_1.Clone() as LineTool);
                camshapeTool_1.CAMShapeParam.ClosedShapeInnerObjects[i] = closeShapeTool_2;
            }
            for (int j = 0; j < camshapeTool_1.CAMShapeParam.MarkingShapes.Count; j++)
            {
                CloseShapeTool closeShapeTool_3 = camshapeTool_1.CAMShapeParam.MarkingShapes[j];
                smethod_27(ref closeShapeTool_3, lineTool_1.Clone() as LineTool);
                camshapeTool_1.CAMShapeParam.MarkingShapes[j] = closeShapeTool_3;
            }
            for (int k = 0; k < camshapeTool_1.CAMShapeParam.OpenShapes.Count; k++)
            {
                CloseShapeTool closeShapeTool_4 = camshapeTool_1.CAMShapeParam.OpenShapes[k];
                smethod_27(ref closeShapeTool_4, lineTool_1.Clone() as LineTool);
                camshapeTool_1.CAMShapeParam.OpenShapes[k] = closeShapeTool_4;
            }
            List<IDrawObject> list_ = camshapeTool_1.CAMShapeParam.CommonCutObjects.ToList();
            smethod_26(ref list_, lineTool_1.Clone() as LineTool);
        }

        private static double smethod_29(Edge edge_0, Edge edge_1)
        {
            double num = LineHelper.LineAngle(edge_0.EndPoint, edge_0.StartPoint);
            double num2 = edge_0.EndPoint.IsEqual(edge_1.StartPoint) ? LineHelper.LineAngle(edge_1.StartPoint, edge_1.EndPoint) : LineHelper.LineAngle(edge_1.EndPoint, edge_1.StartPoint);
            return (360.0 + (num2 - num)) % 360.0;
        }

        private static bool smethod_32(RectangleF rectangleF_2, RectangleF rectangleF_3, int int_6)
        {
            if (rectangleF_3.X.LessThanInPrecision(rectangleF_2.X + rectangleF_2.Width, int_6) && rectangleF_2.X.LessThanInPrecision(rectangleF_3.X + rectangleF_3.Width, int_6) && rectangleF_3.Y.LessThanInPrecision(rectangleF_2.Y + rectangleF_2.Height, int_6))
            {
                return rectangleF_2.Y.LessThanInPrecision(rectangleF_3.Y + rectangleF_3.Height, int_6);
            }
            return false;
        }

        private static List<LineTool> smethod_34(PolyLineTool polyLineTool_0)
        {
            List<UnitPoint> polylinePoints = polyLineTool_0.PolyLineParam.PolylinePoints;
            List<LineTool> list = new();
            for (int i = 0; i < polylinePoints.Count - 1; i++)
            {
                list.Add(LineTool.GetLine(new LineParameter(polylinePoints[i], polylinePoints[i + 1])));
            }
            return list;
        }

        private static List<IDrawObject> smethod_35(IEnumerable<IDrawObject> ienumerable_0)
        {
            List<IDrawObject> list = new();
            if (ienumerable_0.Count() == 0)
            {
                return list;
            }
            foreach (IDrawObject item in ienumerable_0)
            {
                if (item is PolyLineTool)
                {
                    list.AddRange(smethod_34(item as PolyLineTool));
                }
                else
                {
                    list.Add(item);
                }
            }
            return list;
        }

        private static RectangleF smethod_37(RectangleF rectangleF_2, RectangleF rectangleF_3)
        {
            UnitPoint unitPoint_ = new(rectangleF_3.Left, rectangleF_3.Top);
            UnitPoint unitPoint_2 = new(rectangleF_3.Left, rectangleF_3.Bottom);
            UnitPoint unitPoint_3 = new(rectangleF_3.Right, rectangleF_3.Top);
            UnitPoint unitPoint_4 = new(rectangleF_3.Right, rectangleF_3.Bottom);
            unitPoint_ = smethod_38(rectangleF_2, unitPoint_);
            unitPoint_2 = smethod_38(rectangleF_2, unitPoint_2);
            unitPoint_3 = smethod_38(rectangleF_2, unitPoint_3);
            smethod_38(rectangleF_2, unitPoint_4);
            rectangleF_3.Location = new PointF(unitPoint_.XWhole, unitPoint_.YWhole);
            rectangleF_3.Width = unitPoint_3.XWhole - unitPoint_.XWhole;
            rectangleF_3.Height = unitPoint_2.YWhole - unitPoint_.YWhole;
            return rectangleF_3;
        }

        private static UnitPoint smethod_38(RectangleF rectangleF_2, UnitPoint unitPoint_2)
        {
            double num = unitPoint_2.XWhole - rectangleF_2.Left;
            double num2 = rectangleF_2.Right - unitPoint_2.XWhole;
            double num3 = unitPoint_2.YWhole - rectangleF_2.Top;
            double num4 = rectangleF_2.Bottom - unitPoint_2.YWhole;
            UnitPoint result = unitPoint_2;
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

        private static CAMShapeTool smethod_39(CAMShapeTool camshapeTool_1, int int_6)
        {
            smethod_40(camshapeTool_1.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects, int_6);
            camshapeTool_1.CAMShapeParam.ClosedShapeOuterLayer.ForceUpdate();
            camshapeTool_1.CAMShapeParam.ClosedShapeInnerObjects.ForEach((CloseShapeTool closeShapeTool_0) =>
            {
                smethod_40(closeShapeTool_0.CloseShapeParam.DrawingObjects, int_6);
                closeShapeTool_0.ForceUpdate();
            });
            smethod_40(camshapeTool_1.CAMShapeParam.CommonCutObjects, int_6);
            return camshapeTool_1;
        }

        private static void smethod_40(List<IDrawObject> list_0, int int_6)
        {
            for (int i = 0; i < list_0.Count; i++)
            {
                IDrawObject drawObject = list_0[i];
                UnitPoint[] array = new UnitPoint[drawObject.ShapeParam.Points.Length];
                for (int j = 0; j < drawObject.ShapeParam.Points.Length; j++)
                {
                    UnitPoint unitPoint = drawObject.ShapeParam.Points[j];
                    ref UnitPoint reference = ref array[j];
                    reference = new UnitPoint(unitPoint.XWhole.Round(int_6), unitPoint.YWhole.Round(int_6));
                }
                drawObject.ShapeParam.Points = array;
            }
        }

    }
}
