using SteelsCAM.CadCam.CAD.Canvases;
using SteelsCAM.CadCam.CAM.Canvases;
using SteelsCAM.CadCam.CAM.Nesting;
using SteelsCAM.CadCam.Shared.Core;
using SteelsCAM.CadCam.Shared.Graphics.Geometry;
using System.Diagnostics;
using SteelsCAM.Data;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.Shared.ShapeHelpers;
using MessageBoxIcon = SteelsCAM.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;
using SteelsCAM.CadCam.Shared.Commands;

namespace SteelsCAM.CadCam.CAM.Commands
{
    internal class CommonCutCommand : BaseCommand
    {
        public delegate void AutoCommonCutPartCutOrderPostEventHandler();

        private ShapesMatrix? shapesMatrix_0;

        private bool bool_3;

        private CAMShapeTool? camshapeTool_0;

        private RectangleF rectangleF_0;

        private int int_4;

        private UnitPoint unitPoint_1 = UnitPoint.Empty;

        private bool bool_4;

        private bool bool_5;

        private RectangleF rectangleF_1;

        private int int_5 = -1;

        private static double double_4;

        private static double double_5;

        private AutoCommonCutPartCutOrderPostEventHandler? autoCommonCutPartCutOrderPostEventHandler_0;

        private ShapesMatrix Matrix
        {
            get => shapesMatrix_0 ?? throw new UnreachableException("The common cut has no shapes matrix."); set => shapesMatrix_0 = value;
        }

        private CAMShapeTool BaseShape
        {
            get => camshapeTool_0 ?? throw new UnreachableException("The common cut has no base shape."); set => camshapeTool_0 = value;
        }

        [field: CompilerGenerated]
        public CommonEnums.ManualCommonCutType ManualCommonCutType
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public CommonEnums.ManualCommonCutLevel ManualCommonCutLevel
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public event AutoCommonCutPartCutOrderPostEventHandler AutoCommonCutEventHandler
        {
            add
            {
                AutoCommonCutPartCutOrderPostEventHandler? autoCommonCutPartCutOrderPostEventHandler = autoCommonCutPartCutOrderPostEventHandler_0;
                AutoCommonCutPartCutOrderPostEventHandler? autoCommonCutPartCutOrderPostEventHandler2;
                do
                {
                    autoCommonCutPartCutOrderPostEventHandler2 = autoCommonCutPartCutOrderPostEventHandler;
                    AutoCommonCutPartCutOrderPostEventHandler value2 = (AutoCommonCutPartCutOrderPostEventHandler)Delegate.Combine(autoCommonCutPartCutOrderPostEventHandler2, value);
                    autoCommonCutPartCutOrderPostEventHandler = Interlocked.CompareExchange(ref autoCommonCutPartCutOrderPostEventHandler_0, value2, autoCommonCutPartCutOrderPostEventHandler2);
                }
                while ((object?)autoCommonCutPartCutOrderPostEventHandler != autoCommonCutPartCutOrderPostEventHandler2);
            }
            remove
            {
                AutoCommonCutPartCutOrderPostEventHandler? autoCommonCutPartCutOrderPostEventHandler = autoCommonCutPartCutOrderPostEventHandler_0;
                AutoCommonCutPartCutOrderPostEventHandler? autoCommonCutPartCutOrderPostEventHandler2;
                do
                {
                    autoCommonCutPartCutOrderPostEventHandler2 = autoCommonCutPartCutOrderPostEventHandler;
                    AutoCommonCutPartCutOrderPostEventHandler? value2 = (AutoCommonCutPartCutOrderPostEventHandler?)Delegate.Remove(autoCommonCutPartCutOrderPostEventHandler2, value);
                    autoCommonCutPartCutOrderPostEventHandler = Interlocked.CompareExchange(ref autoCommonCutPartCutOrderPostEventHandler_0, value2, autoCommonCutPartCutOrderPostEventHandler2);
                }
                while ((object?)autoCommonCutPartCutOrderPostEventHandler != autoCommonCutPartCutOrderPostEventHandler2);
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
                Method2();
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
                            Method3();
                            bool_3 = true;
                        }
                        else
                        {
                            Method4();
                        }
                    }
                    break;
                case CommandEnums.CommandSenderType.MouseUp:
                    Method0();
                    break;
                case CommandEnums.CommandSenderType.None:
                case CommandEnums.CommandSenderType.MouseDown:
                case CommandEnums.CommandSenderType.MouseDownRight:
                default:
                    break;
            }
            CurrentCanvas.DoInvalidate();
            CurrentCanvas.SetCurrentOperationStatus(CurrentOperationStatus);
        }

        public override void Execute(UnitPoint mousePoint, List<IDrawObject> hitList, CommandEnums.CommandSenderType commandSenderType)
        {
            Execute(mousePoint, commandSenderType);
        }

        public static Dictionary<CAMShapeTool, List<CommonCutType>>? GetAutoCommonCutShapes(CAMShapeTool? camshapeTool1)
        {
            Dictionary<CAMShapeTool, List<CommonCutType>> dictionary = [];
            Configuration configuration = Configuration.GetConfiguration();
            ShapesMatrix shapesMatrix = new();
            if (camshapeTool1 == null)
            {
                return null;
            }
            shapesMatrix.DrawingFillColor = camshapeTool1.DrawingFillColor;
            camshapeTool1 = Smethod14(camshapeTool1);
            if (camshapeTool1 == null)
            {
                return null;
            }
            camshapeTool1 = Smethod39((CAMShapeTool)camshapeTool1.Clone(), 3);
            camshapeTool1.DrawingFillColor = shapesMatrix.DrawingFillColor;
            CloseShapeTool closedShapeOuterLayer = camshapeTool1.CAMShapeParam.RequireClosedShapeOuterLayer();
            List<LineTool> source = [.. closedShapeOuterLayer.CloseShapeParam.DrawingObjects.OfType<LineTool>()];
            source = [.. source.OrderByDescending(lineTool_1 => lineTool_1.LineParam.Length)];
            for (int num = 0; num < source.Count; num++)
            {
                try
                {
                    CAMShapeTool camshapeTool_2 = (CAMShapeTool)camshapeTool1.Clone();
                    shapesMatrix = new ShapesMatrix
                    {
                        DrawingFillColor = camshapeTool_2.DrawingFillColor
                    };
                    NormalCommonCut normalCommonCut = new()
                    {
                        ModifiedShape = (CAMShapeTool)camshapeTool1.Clone(),
                        OriginalShape = (CAMShapeTool)camshapeTool1.Clone()
                    };
                    NormalCommonCut normalCommonCut2 = normalCommonCut;
                    shapesMatrix.AddShapesMatrixEntry(camshapeTool1.CAMShapeParam.RequireClosedShapeOuterLayer().CenterOfGravityPoint, [], camshapeTool1.CAMShapeParam.RequireClosedShapeOuterLayer(), camshapeTool1, normalCommonCut2);
                    LineTool lineTool = source[num];
                    LineTool lineTool2 = (LineTool)lineTool.Clone();
                    lineTool2.Id = lineTool.Id;
                    GetMirroredShape(ref camshapeTool_2, lineTool2);
                    CloseShapeTool? closeShapeTool_0 = CloseShapeTool.GetClosedShape(camshapeTool_2.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects, configuration.ToleranceValue, bool0: false, bool1: false).FirstOrDefault();
                    if (closeShapeTool_0 == null)
                    {
                        continue;
                    }
                    camshapeTool_2.CAMShapeParam.ClosedShapeOuterLayer = closeShapeTool_0;
                    HashSet<string> hashSet_0 = [];
                    List<CloseShapeTool> list = [closedShapeOuterLayer];
                    if (!Smethod18(list, closeShapeTool_0, ref hashSet_0))
                    {
                        continue;
                    }
                    List<string> list2 = [];
                    if (hashSet_0.Count > 1)
                    {
                        list2.AddRange(hashSet_0);
                        int num2 = 0;
                        foreach (IDrawObject item in list2.SelectMany(string_0 => closeShapeTool_0.CloseShapeParam.DrawingObjects.Where(idrawObject_0 => idrawObject_0.Id.Equals(string_0, StringComparison.Ordinal))))
                        {
                            LineTool lineTool3 = (LineTool)item;
                            UnitPoint unitPoint_0 = lineTool3.LineParam.StartPoint;
                            UnitPoint unitPoint_1 = lineTool3.LineParam.EndPoint;
                            Dictionary<ShapesMatrixEntry, List<Edge>> source2 = shapesMatrix.ShapesMatrixEntries.ToDictionary(shapesMatrixEntry_0 => shapesMatrixEntry_0, shapesMatrixEntry_0 => shapesMatrixEntry_0.AllEdges.Where(edge_0 =>
                            {
                                return (edge_0.StartPoint.IsEqual(unitPoint_0) && edge_0.EndPoint.IsEqual(unitPoint_1)) || (edge_0.StartPoint.IsEqual(unitPoint_1) && edge_0.EndPoint.IsEqual(unitPoint_0));
                            }).ToList());
                            using IEnumerator<KeyValuePair<ShapesMatrixEntry, List<Edge>>> enumerator2 = source2.Where(keyValuePair2 => keyValuePair2.Value.Count > 0).GetEnumerator();
                            while (enumerator2.MoveNext())
                            {
                                Action<Edge>? action = null;
                                KeyValuePair<ShapesMatrixEntry, List<Edge>> keyValuePair_0 = enumerator2.Current;
                                KeyValuePair<ShapesMatrixEntry, List<Edge>> keyValuePair = keyValuePair_0;
                                List<Edge> value = keyValuePair.Value;
                                action = edge_0 =>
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
                        int num3 = closeShapeTool_0.CloseShapeParam.DrawingObjects.FindIndex(idrawObject_0 => idrawObject_0.Id.Equals(hashSet_0.First(), StringComparison.Ordinal));
                        if (num3 > -1)
                        {
                            list2.Add(closeShapeTool_0.CloseShapeParam.DrawingObjects[num3].Id);
                        }
                    }
                    shapesMatrix.ShapesMatrixEntries.Last().AddCommonDrawObjId(lineTool.Id);
                    goto IL_0405;
                IL_0405:
                    MirroredCommonCut mirroredCommonCut = new();
                    mirroredCommonCut.ModifiedShape = (CAMShapeTool)camshapeTool_2.Clone();
                    mirroredCommonCut.OriginalShape = (CAMShapeTool)camshapeTool1.Clone();
                    mirroredCommonCut.RefLine = lineTool2;
                    mirroredCommonCut.Parent = normalCommonCut2;
                    MirroredCommonCut commonCutType_ = mirroredCommonCut;
                    shapesMatrix.AddShapesMatrixEntry(closeShapeTool_0.CenterOfGravityPoint, list2, closeShapeTool_0, camshapeTool_2, commonCutType_, [.. hashSet_0]);
                    Smethod12(shapesMatrix);
                    if (shapesMatrix.OuterCloseshape != null)
                    {
                        Smethod11(shapesMatrix);
                        Smethod10(shapesMatrix);
                        CAMShapeTool? cAMShapeTool = Smethod13(shapesMatrix);
                        if (cAMShapeTool != null && !dictionary.ContainsKey(cAMShapeTool))
                        {
                            dictionary.Add(cAMShapeTool, [.. shapesMatrix.CommonCutTypes]);
                        }
                    }
                }
                catch (Exception exception_) when (ErrorPolicy.IsRecoverable(exception_))
                {
                    ExceptionHelper.LogError(exception_);
                }
            }
            return dictionary;
        }

        private void Method0()
        {
            CommandEnums.CommandStatus status = CurrentOperationStatus;
            if (status == CommandEnums.CommandStatus.CommonCutEdgeSelected)
            {
                if (bool_3)
                {
                    Method5();
                }
                CurrentOperationStatus = CommandEnums.CommandStatus.None;
                return;
            }

            if (status != CommandEnums.CommandStatus.CommonCutEdgeSelect || CurrentCanvas is not CamCanvas canvas)
            {
                return;
            }

            IDrawObject drawObject = CurrentCanvas.DataModel.SelectedObjects.ToList().First();
            if (Method_1(drawObject as CAMShapeTool, canvas))
            {
                CurrentOperationStatus = CommandEnums.CommandStatus.CommonCutEdgeSelected;
                if (!bool_3)
                {
                    Method3();
                    bool_3 = true;
                }
            }
        }

        private bool Method_1(CAMShapeTool? camshapeTool_1, CamCanvas wpfcamCanvas_0)
        {
            if (camshapeTool_1 == null)
            {
                return false;
            }
            LineTool[] array = [.. camshapeTool_1.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.OfType<LineTool>()];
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

        private void Method2()
        {
            Matrix = new ShapesMatrix();
            List<IDrawObject> list = [.. CurrentCanvas.DataModel.SelectedObjects];
            if (list.Count == 0)
            {
                CurrentCanvas.SetCommand(new NoneCommand());
                return;
            }
            if (CurrentCanvas is CadCanvas)
            {
                CAMShapeTool? cAMShapeTool = CAMShapeTool.CreateCAMShape(list);
                if (cAMShapeTool == null || cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer == null)
                {
                    return;
                }
            }
            bool_3 = false;
            CurrentOperationStatus = CommandEnums.CommandStatus.CommonCutEdgeSelect;
        }

        private void Method3()
        {
            Matrix = new ShapesMatrix();
            List<IDrawObject> list = [.. CurrentCanvas.DataModel.SelectedObjects];
            if (list.Count == 0)
            {
                CurrentCanvas.SetCommand(new NoneCommand());
                return;
            }
            CAMShapeTool? cAMShapeTool;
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
                if ((cAMShapeTool ?? throw new UnreachableException("cAMShapeTool has no value.")).CAMShapeParam.RequireClosedShapeOuterLayer().IsSymmetricAfterYFlip(0.01))
                {
                    bool_5 = true;
                }
                if (cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().IsSymmetricAfterXFlip(0.01))
                {
                    bool_4 = true;
                }
                unitPoint_1 = new UnitPoint(cAMShapeTool.CurrentLocation.Location);
                Matrix.DrawingFillColor = cAMShapeTool.DrawingFillColor;
                object? data = cAMShapeTool.Data;
                cAMShapeTool = Smethod14(cAMShapeTool);
                if (cAMShapeTool == null)
                {
                    CurrentCanvas.SetCommand(new NoneCommand());
                    return;
                }
                cAMShapeTool.Data = data;
            }
            CurrentCanvas.DataModel.BackgroundLayer.DeleteAll();
            BaseShape = cAMShapeTool;
            CamCanvas wPFCamCanvas = CurrentCanvas as CamCanvas ?? throw new UnreachableException("wPFCamCanvas has no value.");
            _ = Method_1(BaseShape, wPFCamCanvas);
            BaseShape = Smethod39((CAMShapeTool)BaseShape.Clone(), 3);
            CAMShapeTool? camshapeTool_0 = list.First() as CAMShapeTool;
            string? string_ = Convert.ToString((camshapeTool_0 ?? throw new UnreachableException("camshapeTool_0 has no value.")).Data, CultureInfo.CurrentCulture);
            IPartInfo? partInfoFromData = PartPanelHelper.GetPartInfoFromData(string_, wPFCamCanvas);
            if (partInfoFromData != null)
            {
                partInfoFromData.UpdateNestedPartQuantity(-1, wPFCamCanvas.CurrentSheetReplicateCount);
                int_4 = PartPanelHelper.GetRemainingShapeCount(partInfoFromData, wPFCamCanvas.CurrentSheetReplicateCount);
                wPFCamCanvas.ToolPath.RemoveAll(leadPoint_0 => leadPoint_0.CamShape != null && leadPoint_0.RequireCamShape().UniqueID == camshapeTool_0.UniqueID);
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
                    CAMShapeTool cAMShapeTool2 = (CAMShapeTool)BaseShape.Clone();
                    LineTool lineTool = cAMShapeTool2.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.OfType<LineTool>().ElementAt(int_5);
                    _ = LineHelper.LineMidpointWhole(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint);
                    double_4 = Smethod7(cAMShapeTool2.CAMShapeParam.RequireClosedShapeOuterLayer(), lineTool, bool_6: true);
                    double_5 = Smethod7(cAMShapeTool2.CAMShapeParam.RequireClosedShapeOuterLayer(), lineTool, bool_6: false);
                }
            }
        }

        private void Method4()
        {
            try
            {
                if (Method7(Matrix) && Matrix.ShapesMatrixEntries.Count > 0)
                {
                    Method8(Matrix);
                    CurrentCanvas.DataModel.BackgroundLayer.DeleteAll();
                    Matrix.AllCamShapes.ForEach(camshapeTool_1 =>
                    {
                        CurrentCanvas.DataModel.AddObject(CurrentCanvas.DataModel.BackgroundLayer, camshapeTool_1.Clone());
                    });
                }
            }
            catch (Exception exception_) when (ErrorPolicy.IsRecoverable(exception_))
            {
                ExceptionHelper.LogError(exception_);
                CurrentCanvas.DataModel.BackgroundLayer.DeleteAll();
                Matrix.ShapesMatrixEntries.Clear();
            }
        }

        private void Method5()
        {
            CurrentCanvas.DataModel.BackgroundLayer.DeleteAll();
            if (CurrentCanvas is CamCanvas wPFCamCanvas)
            {
                if (Matrix.ShapesMatrixEntries.Count == 0)
                {
                    NormalCommonCut normalCommonCut = new()
                    {
                        ModifiedShape = (CAMShapeTool)BaseShape.Clone(),
                        OriginalShape = (CAMShapeTool)BaseShape.Clone()
                    };
                    NormalCommonCut commonCutType_ = normalCommonCut;
                    Matrix.AddShapesMatrixEntry(BaseShape.CAMShapeParam.RequireClosedShapeOuterLayer().CenterOfGravityPoint, [], BaseShape.CAMShapeParam.RequireClosedShapeOuterLayer(), BaseShape, commonCutType_);
                    BaseShape.DrawingFillColor = Matrix.DrawingFillColor;
                }
                else
                {
                    foreach (Edge item2 in Matrix.ShapesMatrixEntries.SelectMany(shapesMatrixEntry_0 => shapesMatrixEntry_0.AllEdges))
                    {
                        item2.IsAdded = false;
                    }
                    Smethod12(Matrix);
                    if (Matrix.OuterCloseshape == null)
                    {
                        CurrentCanvas.DataModel.BackgroundLayer.DeleteAll();
                        Matrix.ShapesMatrixEntries.Clear();
                        CurrentCanvas.DataModel.AddObject(CurrentCanvas.DataModel.BackgroundLayer, BaseShape);
                        return;
                    }
                    Smethod11(Matrix);
                    Smethod10(Matrix);
                }
                CAMShapeTool? cAMShapeTool = Smethod13(Matrix);
                if (cAMShapeTool == null)
                {
                    return;
                }
                cAMShapeTool.UniqueID = IDrawObject.GenerateNewID("UID");
                string fileName = (string)(cAMShapeTool.Data = ApplicationExtensions.GetUniqueGroupPartFileName());
                _ = new CCAImportExport().Save([cAMShapeTool], fileName);
                CAMShapeTool cAMShapeTool2 = BaseShape;
                int count = Matrix.ShapesMatrixEntries.Count;
                CAMShapeTool cAMShapeTool3 = cAMShapeTool;
                if (count == 0)
                {
                    return;
                }
                if (cAMShapeTool3 != null)
                {
                    int num = 1;
                    List<object?> list = [];
                    int num2 = count;
                    string? item = cAMShapeTool2.Data as string;
                    if (cAMShapeTool2.CAMShapeParam.CommonCutObjects.Count > 0)
                    {
                        CommonCutPartInfo? commonCutPartInfo = PartPanelHelper.GetPartInfoFromData(cAMShapeTool2.Data as string, wPFCamCanvas) as CommonCutPartInfo;
                        num = (commonCutPartInfo ?? throw new UnreachableException("commonCutPartInfo has no value.")).RequireParentParts().Values.ElementAt(0);
                        item = commonCutPartInfo.RequireParentParts().Keys.Last().Data;
                    }
                    for (int num3 = 0; num3 < num2 * num; num3++)
                    {
                        list.Add(item);
                    }
                    CommonCutPartInfo commonCutPartInfo2 = PartPanelHelper.CreateCommonCutPart(cAMShapeTool3, list, [.. Matrix.CommonCutTypes], wPFCamCanvas);
                    bool flag = false;
                    if (!unitPoint_1.IsEmpty)
                    {
                        wPFCamCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
                        CAMShapeTool cAMShapeTool4 = (CAMShapeTool)cAMShapeTool.Clone();
                        cAMShapeTool4.UpdateMeasurementsAndLocation();
                        wPFCamCanvas.DataModel.AddObject(wPFCamCanvas.DataModel.ActiveLayer, cAMShapeTool4);
                        commonCutPartInfo2.UpdateNestedPartQuantity(1, wPFCamCanvas.CurrentSheetReplicateCount);
                        wPFCamCanvas.DataModel.RemoveSelectedObjects();
                        wPFCamCanvas.DataModel.ActiveDrawingObjects.ForEach(idrawObject_0 =>
                        {
                            idrawObject_0.IsSelected = false;
                        });
                        wPFCamCanvas.PartsCollection.Add(commonCutPartInfo2);
                        LeadHelper.SetAutoCommonCutCuttingOrder(ref cAMShapeTool4, wPFCamCanvas);
                        wPFCamCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
                        flag = true;
                        (autoCommonCutPartCutOrderPostEventHandler_0 ?? throw new UnreachableException("autoCommonCutPartCutOrderPostEventHandler_0 has no value."))();
                    }
                    if (!flag)
                    {
                        wPFCamCanvas.PartsCollection.Add(commonCutPartInfo2);
                    }
                }
            }
            CurrentCanvas.SetCommand(new NoneCommand());
        }

        private bool Method6()
        {
            UnitPoint unitPoint_ = Smethod38(rectangleF_1, MousePoint);
            RectangleF rectangleF_ = Smethod9(BaseShape, unitPoint_);
            if (!rectangleF_.Equals(rectangleF_0))
            {
                if (!rectangleF_1.ContainsIn4Precision(rectangleF_))
                {
                    rectangleF_ = Smethod37(rectangleF_1, rectangleF_);
                }
                rectangleF_0 = rectangleF_;
                return true;
            }
            return false;
        }

        private bool Method7(ShapesMatrix shapesMatrix_1)
        {
            return ManualCommonCutLevel switch
            {
                CommonEnums.ManualCommonCutLevel.MultipleLines => Method9(shapesMatrix_1),
                CommonEnums.ManualCommonCutLevel.SingleLine => Method11(shapesMatrix_1),
                _ => false,
            };
        }

        private void Method8(ShapesMatrix shapesMatrix_1)
        {
            foreach (Edge item in shapesMatrix_1.ShapesMatrixEntries.SelectMany(shapesMatrixEntry_0 => shapesMatrixEntry_0.AllEdges))
            {
                item.IsAdded = false;
            }
            Smethod12(shapesMatrix_1);
            if (shapesMatrix_1.OuterCloseshape == null)
            {
                if (ManualCommonCutLevel == CommonEnums.ManualCommonCutLevel.SingleLine)
                {
                    _ = shapesMatrix_1.ShapesMatrixEntries.Remove(shapesMatrix_1.ShapesMatrixEntries.Last());
                }
                else
                {
                    shapesMatrix_1.ShapesMatrixEntries.RemoveRange(1, shapesMatrix_1.ShapesMatrixEntries.Count - 1);
                }
            }
        }

        private bool Method9(ShapesMatrix shapesMatrix_1)
        {
            if (!Method6())
            {
                return false;
            }
            Matrix.ShapesMatrixEntries.Clear();
            NormalCommonCut normalCommonCut = new()
            {
                ModifiedShape = (CAMShapeTool)BaseShape.Clone(),
                OriginalShape = (CAMShapeTool)BaseShape.Clone()
            };
            NormalCommonCut commonCutType_ = normalCommonCut;
            Matrix.AddShapesMatrixEntry(BaseShape.CAMShapeParam.RequireClosedShapeOuterLayer().CenterOfGravityPoint, [], BaseShape.CAMShapeParam.RequireClosedShapeOuterLayer(), BaseShape, commonCutType_);
            CAMShapeTool associatedCamShape = shapesMatrix_1.ShapesMatrixEntries.First().AssociatedCamShape;
            bool bool_ = associatedCamShape.CAMShapeParam.CommonCutObjects.Count > 0;
            RectangleF rectangleF_ = rectangleF_0;
            rectangleF_.Inflate(1.0, 1.0);
            Method10(shapesMatrix_1.ShapesMatrixEntries.First().CommonCutType, rectangleF_, shapesMatrix_1, bool_);
            return true;
        }

        private void Method10(CommonCutType commonCutType_0, RectangleF rectangleF_2, ShapesMatrix shapesMatrix_1, bool bool_6)
        {
            CAMShapeTool modifiedShape = commonCutType_0.RequireModifiedShape();
            _ = modifiedShape.CenterOfGravityPoint;
            List<CommonCutType> list = [];
            Configuration configurationSettings = CurrentCanvas.ConfigurationSettings;
            List<IDrawObject> list2 = [.. modifiedShape.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.Where(idrawObject_0 => idrawObject_0.ObjectType == CommonEnums.eShape.Line)];
            IDrawObject item = list2[int_5];
            list2 = [.. list2.OrderByDescending(idrawObject_0 => ((LineParameter)idrawObject_0.ShapeParam).Length)];
            int int_0 = list2.IndexOf(item);
            List<int> list3 = [];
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
            List<IDrawObject> list_ = Smethod3(modifiedShape.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects);
            foreach (int item2 in list3)
            {
                IDrawObject drawObject = list2[item2];
                foreach (CommonCutType item3 in Method14(modifiedShape, drawObject as LineTool ?? throw new UnreachableException("drawObject has no value.")))
                {
                    CAMShapeTool? modifiedShape2 = item3.RequireModifiedShape();
                    CloseShapeTool? closeShapeTool = CloseShapeTool.GetClosedShape(modifiedShape2.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects, configurationSettings.ToleranceValue, bool0: false, bool1: false).FirstOrDefault();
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
                        HashSet<string> hashSet_ = [];
                        bool bool_7 = ManualCommonCutType != CommonEnums.ManualCommonCutType.MovementFirst;
                        HashSet<string> hashSet_2 = [];
                        List<string> list_2 = [];
                        modifiedShape2 = (CAMShapeTool)modifiedShape2.Clone();
                        if (Smethod17(shapesMatrix_1.ShapesMatrixEntries, closeShapeTool, ref hashSet_, ref hashSet_2, ref list_2, bool_7, bool_6))
                        {
                            list.Add(item3);
                            item3.Parent = commonCutType_0;
                            shapesMatrix_1.AddShapesMatrixEntry(closeShapeTool.CenterOfGravityPoint, list_2, closeShapeTool, modifiedShape2, item3, [.. hashSet_.Union(hashSet_2)]);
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
                    Method10(item4, rectangleF_2, shapesMatrix_1, bool_6);
                    continue;
                }
                break;
            }
        }

        private bool Method11(ShapesMatrix shapesMatrix_1)
        {
            if (shapesMatrix_1.ShapesMatrixEntries.Count > 0)
            {
                int num = shapesMatrix_1.ShapesMatrixEntries.FindIndex(shapesMatrixEntry_0 => shapesMatrixEntry_0.AssociatedCloseShape.IsPointInside(MousePoint));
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
                NormalCommonCut normalCommonCut = new()
                {
                    ModifiedShape = (CAMShapeTool)BaseShape.Clone(),
                    OriginalShape = (CAMShapeTool)BaseShape.Clone()
                };
                NormalCommonCut commonCutType_ = normalCommonCut;
                Matrix.AddShapesMatrixEntry(BaseShape.CAMShapeParam.RequireClosedShapeOuterLayer().CenterOfGravityPoint, [], BaseShape.CAMShapeParam.RequireClosedShapeOuterLayer(), BaseShape, commonCutType_);
            }
            CAMShapeTool associatedCamShape = shapesMatrix_1.ShapesMatrixEntries.Last().AssociatedCamShape;
            bool bool_ = associatedCamShape.CAMShapeParam.CommonCutObjects.Count > 0;
            RectangleF rectangleF_ = rectangleF_0;
            rectangleF_.Inflate(1.0, 1.0);
            Method_12(shapesMatrix_1.ShapesMatrixEntries.Last().CommonCutType, shapesMatrix_1, bool_);
            return true;
        }

        private void Method_12(CommonCutType commonCutType_0, ShapesMatrix shapesMatrix_1, bool bool_6)
        {
            CAMShapeTool camshapeTool_0 = commonCutType_0.RequireModifiedShape();
            UnitPoint centerOfGravityPoint = camshapeTool_0.CenterOfGravityPoint;
            List<CommonCutType> list = [];
            Configuration configurationSettings = CurrentCanvas.ConfigurationSettings;
            IEnumerable<LineTool> source = camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.OfType<LineTool>();
            LightLineParameter travLightLine = LightLineParameter.NewLine(new LineParameter(centerOfGravityPoint, MousePoint));
            source = [.. source.Where(lineTool_0 =>
            {
                LightLineParameter lightLineParameter_ = LightLineParameter.NewLine(lineTool_0.LineParam);
                return LineLineIntersectionOnly(lightLineParameter_, travLightLine, camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer()) == IntersectionDetectionHelper.IntersectionResult.Intersection;
            })];
            List<IDrawObject> list_ = Smethod3(camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects);
            foreach (LineTool item in source)
            {
                foreach (CommonCutType item2 in Method14(camshapeTool_0, item))
                {
                    CAMShapeTool? modifiedShape = item2.RequireModifiedShape();
                    CloseShapeTool? closeShapeTool = CloseShapeTool.GetClosedShape(modifiedShape.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects, configurationSettings.ToleranceValue, bool0: false, bool1: false).FirstOrDefault();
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
                        HashSet<string> hashSet_ = [];
                        bool bool_7 = ManualCommonCutType != CommonEnums.ManualCommonCutType.MovementFirst;
                        HashSet<string> hashSet_2 = [];
                        List<string> list_2 = [];
                        modifiedShape = (CAMShapeTool)modifiedShape.Clone();
                        if (Smethod17(shapesMatrix_1.ShapesMatrixEntries, closeShapeTool, ref hashSet_, ref hashSet_2, ref list_2, bool_7, bool_6))
                        {
                            list.Add(item2);
                            item2.Parent = commonCutType_0;
                            shapesMatrix_1.AddShapesMatrixEntry(closeShapeTool.CenterOfGravityPoint, list_2, closeShapeTool, modifiedShape, item2, [.. hashSet_.Union(hashSet_2)]);
                            break;
                        }
                    }
                }
            }
        }

        private List<CommonCutType> Method14(CAMShapeTool camshapeTool_1, LineTool lineTool_1)
        {
            return ManualCommonCutType switch
            {
                CommonEnums.ManualCommonCutType.MirrorFirst => Method15(camshapeTool_1, lineTool_1),
                CommonEnums.ManualCommonCutType.RotationFirst => Method16(camshapeTool_1, lineTool_1),
                CommonEnums.ManualCommonCutType.MovementFirst => Method17(camshapeTool_1, lineTool_1),
                _ => Method15(camshapeTool_1, lineTool_1),
            };
        }

        private List<CommonCutType> Method15(CAMShapeTool camshapeTool_1, LineTool lineTool_1)
        {
            List<CommonCutType> list = [];
            CAMShapeTool? camshapeTool_2 = (CAMShapeTool)camshapeTool_1.Clone();
            LineTool lineTool = (LineTool)lineTool_1.Clone();
            lineTool.Id = lineTool_1.Id;
            GetMirroredShape(ref camshapeTool_2, lineTool);
            camshapeTool_2.CAMShapeParam.ClosedShapeInnerObjects.ForEach(closeShapeTool_0 =>
            {
                closeShapeTool_0.ForceUpdate();
            });
            if (camshapeTool_2 != null)
            {
                list.Add(new MirroredCommonCut
                {
                    RefLine = lineTool,
                    ModifiedShape = (CAMShapeTool)camshapeTool_2.Clone(),
                    OriginalShape = (CAMShapeTool)camshapeTool_1.Clone()
                });
            }
            camshapeTool_2 = (CAMShapeTool)camshapeTool_1.Clone();
            lineTool = (LineTool)lineTool_1.Clone();
            if (!bool_5 || !bool_4)
            {
                lineTool.Id = lineTool_1.Id;
                camshapeTool_2 = Smethod0(camshapeTool_2, lineTool);
                if (camshapeTool_2 != null)
                {
                    bool flag = true;
                    if (list.Count > 0)
                    {
                        CloseShapeTool closedShapeOuterLayer = list.First().RequireModifiedShape().CAMShapeParam.RequireClosedShapeOuterLayer();
                        CloseShapeTool closedShapeOuterLayer2 = camshapeTool_2.CAMShapeParam.RequireClosedShapeOuterLayer();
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
                            ModifiedShape = (CAMShapeTool)camshapeTool_2.Clone(),
                            OriginalShape = (CAMShapeTool)camshapeTool_1.Clone()
                        });
                    }
                }
            }
            return list;
        }

        private List<CommonCutType> Method16(CAMShapeTool camshapeTool_1, LineTool lineTool_1)
        {
            List<CommonCutType> list = [];
            CAMShapeTool? camshapeTool_2 = (CAMShapeTool)camshapeTool_1.Clone();
            LineTool lineTool = (LineTool)lineTool_1.Clone();
            if (!bool_5 || !bool_4)
            {
                lineTool.Id = lineTool_1.Id;
                camshapeTool_2 = Smethod0(camshapeTool_2, lineTool);
                if (camshapeTool_2 != null)
                {
                    list.Add(new RotatedCommonCut
                    {
                        RefPoint = camshapeTool_1.CenterOfGravityPoint,
                        Angle = 180.0,
                        ModifiedShape = (CAMShapeTool)camshapeTool_2.Clone(),
                        OriginalShape = (CAMShapeTool)camshapeTool_1.Clone()
                    });
                }
            }
            camshapeTool_2 = (CAMShapeTool)camshapeTool_1.Clone();
            lineTool = (LineTool)lineTool_1.Clone();
            lineTool.Id = lineTool_1.Id;
            GetMirroredShape(ref camshapeTool_2, lineTool);
            if (camshapeTool_2 != null)
            {
                if (list.Count > 0)
                {
                    CloseShapeTool closedShapeOuterLayer = list.First().RequireModifiedShape().CAMShapeParam.RequireClosedShapeOuterLayer();
                    CloseShapeTool closedShapeOuterLayer2 = camshapeTool_2.CAMShapeParam.RequireClosedShapeOuterLayer();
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
                    ModifiedShape = (CAMShapeTool)camshapeTool_2.Clone(),
                    OriginalShape = (CAMShapeTool)camshapeTool_1.Clone()
                });
            }
            return list;
        }

        private static List<CommonCutType> Method17(CAMShapeTool camshapeTool_1, LineTool lineTool_1)
        {
            List<CommonCutType> list = [];
            CAMShapeTool? camshapeTool_2 = (CAMShapeTool)camshapeTool_1.Clone();
            LineTool lineTool = (LineTool)lineTool_1.Clone();
            lineTool.Id = lineTool_1.Id;
            camshapeTool_2 = Smethod5(camshapeTool_2, lineTool);
            if (camshapeTool_2 != null)
            {
                list.Add(new NormalCommonCut
                {
                    ModifiedShape = (CAMShapeTool)camshapeTool_2.Clone(),
                    OriginalShape = (CAMShapeTool)camshapeTool_1.Clone()
                });
            }
            _ = LineHelper.LineMidpointWhole(lineTool_1.LineParam.StartPoint, lineTool_1.LineParam.EndPoint);
            CAMShapeTool camshapeTool_3 = (CAMShapeTool)camshapeTool_1.Clone();
            LineTool lineTool2 = (LineTool)lineTool_1.Clone();
            lineTool2.Id = lineTool_1.Id;
            foreach (CAMShapeTool item in Smethod6(camshapeTool_3))
            {
                if (item != null)
                {
                    list.Insert(0, new NormalCommonCut
                    {
                        ModifiedShape = (CAMShapeTool)item.Clone(),
                        OriginalShape = (CAMShapeTool)camshapeTool_1.Clone()
                    });
                }
            }
            return list;
        }

        private static CAMShapeTool? Smethod0(CAMShapeTool camshapeTool_1, LineTool lineTool_1)
        {
            CloseShapeTool closedShapeOuterLayer = camshapeTool_1.CAMShapeParam.RequireClosedShapeOuterLayer();
            LineTool? lineTool = (from lineTool3 in closedShapeOuterLayer.CloseShapeParam.DrawingObjects.OfType<LineTool>()
                                  where lineTool3.LineParam.StartPoint.IsConnected(lineTool_1.LineParam.StartPoint) && lineTool3.LineParam.EndPoint.IsConnected(lineTool_1.LineParam.EndPoint)
                                  select lineTool3).FirstOrDefault();
            if (lineTool == null)
            {
                return null;
            }
            int index = closedShapeOuterLayer.CloseShapeParam.DrawingObjects.IndexOf(lineTool);
            CAMShapeTool cAMShapeTool = (CAMShapeTool)camshapeTool_1.Clone();
            cAMShapeTool.RotateShape(180.0, camshapeTool_1.CenterOfGravityPoint);
            LineTool? lineTool2 = cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects[index] as LineTool;
            UnitPoint offSet = lineTool.LineParam.StartPoint - (lineTool2 ?? throw new UnreachableException("lineTool2 has no value.")).LineParam.EndPoint;
            cAMShapeTool.Move(offSet);
            cAMShapeTool.UpdateMeasurementsAndLocation();
            cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.ForEach(idrawObject_0 =>
            {
                if (idrawObject_0 is LineTool)
                {
                    idrawObject_0.ShapeParam.ChangeParameterOrder();
                }
            });
            return cAMShapeTool;
        }

        private static List<IDrawObject> Smethod3(List<IDrawObject> list_0)
        {
            List<IDrawObject> list = [];
            Dictionary<IDrawObject, RectangleF> source = list_0.ToDictionary(idrawObject_0 => idrawObject_0, idrawObject_0 => idrawObject_0.GetBoundingRect());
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

        private static CAMShapeTool? Smethod5(CAMShapeTool camshapeTool_1, LineTool lineTool_1)
        {
            CloseShapeTool closedShapeOuterLayer = camshapeTool_1.CAMShapeParam.RequireClosedShapeOuterLayer();
            List<IDrawObject> list = [.. closedShapeOuterLayer.CloseShapeParam.DrawingObjects];
            LineTool? lineTool = (from lineTool2 in closedShapeOuterLayer.CloseShapeParam.DrawingObjects.OfType<LineTool>()
                                  where lineTool2.LineParam.StartPoint.IsConnected(lineTool_1.LineParam.StartPoint) && lineTool2.LineParam.EndPoint.IsConnected(lineTool_1.LineParam.EndPoint)
                                  select lineTool2).FirstOrDefault();
            if (lineTool == null)
            {
                return null;
            }
            _ = list.Remove(lineTool);
            CAMShapeTool cAMShapeTool = (CAMShapeTool)camshapeTool_1.Clone();
            int index = closedShapeOuterLayer.CloseShapeParam.DrawingObjects.IndexOf(lineTool);
            _ = cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects[index];
            CAMShapeTool camshapeTool_2 = (CAMShapeTool)camshapeTool_1.Clone();
            LineTool line = LineTool.GetLine(new LineParameter(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint));
            GetMirroredShape(ref camshapeTool_2, line);
            camshapeTool_2.UpdateMeasurementsAndLocation();
            if (Smethod32(camshapeTool_2.BoundingBox, cAMShapeTool.BoundingBox, 3))
            {
                return null;
            }
            cAMShapeTool.MoveShape(camshapeTool_2.CurrentLocation.Location);
            cAMShapeTool.UpdateMeasurementsAndLocation();
            return cAMShapeTool;
        }

        private static List<CAMShapeTool> Smethod6(CAMShapeTool camshapeTool_1)
        {
            List<CAMShapeTool> list = [];
            RectangleF boundingBox = camshapeTool_1.BoundingBox;
            boundingBox.Inflate(CommonConstants.DigitOneTolerance, CommonConstants.DigitOneTolerance);
            CAMShapeTool cAMShapeTool = (CAMShapeTool)camshapeTool_1.Clone();
            cAMShapeTool.MoveShape(new UnitPoint(double_4, 0.0));
            cAMShapeTool.UpdateMeasurementsAndLocation();
            RectangleF boundingBox2 = cAMShapeTool.BoundingBox;
            boundingBox2.Inflate(CommonConstants.DigitOneTolerance, CommonConstants.DigitOneTolerance);
            if (Smethod32(boundingBox2, boundingBox, 3))
            {
                list.Add(cAMShapeTool);
            }
            CAMShapeTool cAMShapeTool2 = (CAMShapeTool)camshapeTool_1.Clone();
            cAMShapeTool2.MoveShape(new UnitPoint(0.0, double_5));
            cAMShapeTool2.UpdateMeasurementsAndLocation();
            RectangleF boundingBox3 = cAMShapeTool2.BoundingBox;
            boundingBox3.Inflate(CommonConstants.DigitOneTolerance, CommonConstants.DigitOneTolerance);
            if (Smethod32(boundingBox3, boundingBox, 3))
            {
                list.Add(cAMShapeTool2);
            }
            return list;
        }

        private static double Smethod7(CloseShapeTool closeShapeTool_0, LineTool lineTool_1, bool bool_6)
        {
            List<LineTool> source = [.. from lineTool in closeShapeTool_0.CloseShapeParam.DrawingObjects.OfType<LineTool>()
                                     where lineTool != lineTool_1
                                     select lineTool];
            double double_0 = LineHelper.LineAngle(lineTool_1.LineParam.StartPoint, lineTool_1.LineParam.EndPoint) % 180.0;
            UnitPoint unitPoint_0 = LineHelper.LineMidpointWhole(lineTool_1.LineParam.StartPoint, lineTool_1.LineParam.EndPoint);
            List<LineTool> source2 = [.. source.Where(lineTool => LineHelper.LineAngle(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint) % 180.0 == double_0)];
            if (bool_6)
            {
                double double_1 = lineTool_1.LineParam.StartPoint.YWhole;
                double double_2 = lineTool_1.LineParam.EndPoint.YWhole;
                if (double_1 > double_2)
                {
                    (double_2, double_1) = (double_1, double_2);
                }
                List<UnitPoint> list = [.. from lineTool in source2.Where(lineTool =>
                {
                        return Smethod8(double_1, double_2, lineTool.LineParam.StartPoint.YWhole) || Smethod8(double_1, double_2, lineTool.LineParam.EndPoint.YWhole) || (lineTool.LineParam.StartPoint.YWhole <= double_1 && !(lineTool.LineParam.EndPoint.YWhole < double_2)) || (lineTool.LineParam.EndPoint.YWhole <= double_1 && lineTool.LineParam.StartPoint.YWhole >= double_2); })
                                        select LineHelper.LineMidpointWhole(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint)];
                if (list.Count > 0)
                {
                    return list.Max(unitPoint => Math.Abs(unitPoint.XWhole - unitPoint_0.XWhole));
                }
            }
            else
            {
                double double_3 = lineTool_1.LineParam.StartPoint.XWhole;
                double double_4 = lineTool_1.LineParam.EndPoint.XWhole;
                if (double_3 > double_4)
                {
                    (double_4, double_3) = (double_3, double_4);
                }
                List<UnitPoint> list2 = [.. from lineTool in source2
                                         where Smethod8(double_3, double_4, lineTool.LineParam.StartPoint.XWhole) || Smethod8(double_3, double_4, lineTool.LineParam.EndPoint.XWhole) || (lineTool.LineParam.StartPoint.XWhole <= double_3 && lineTool.LineParam.EndPoint.XWhole >= double_4)
                                         select LineHelper.LineMidpointWhole(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint)];
                if (list2.Count > 0)
                {
                    return list2.Max(unitPoint => Math.Abs(unitPoint.YWhole - unitPoint_0.YWhole));
                }
            }
            return 0.0;
        }

        private static bool Smethod8(double double_6, double double_7, double double_8)
        {
            if (double_6 > double_7)
            {
                (double_7, double_6) = (double_6, double_7);
            }
            return double_6 <= double_8 && double_8 <= double_7;
        }

        private static RectangleF Smethod9(CAMShapeTool camshapeTool_1, UnitPoint unitPoint_2)
        {
            double num = unitPoint_2.XWhole - camshapeTool_1.CurrentLocation.X;
            double num2 = unitPoint_2.YWhole - camshapeTool_1.CurrentLocation.Y;
            if (num > 0.0 && num2 > 0.0)
            {
                num2 += camshapeTool_1.BoundingBox.Height - (num2 % camshapeTool_1.BoundingBox.Height);
                num += camshapeTool_1.BoundingBox.Width - (num % camshapeTool_1.BoundingBox.Width);
                return new RectangleF(camshapeTool_1.CurrentLocation.X, camshapeTool_1.CurrentLocation.Y, num, num2);
            }
            if (num > 0.0 && num2 < 0.0)
            {
                double left = camshapeTool_1.CurrentLocation.Left;
                double yWhole = unitPoint_2.YWhole;
                num2 = Math.Abs(camshapeTool_1.CurrentLocation.Bottom - unitPoint_2.YWhole);
                double num3 = camshapeTool_1.BoundingBox.Height - (num2 % camshapeTool_1.BoundingBox.Height);
                num2 += num3;
                yWhole -= num3;
                num += camshapeTool_1.BoundingBox.Width - (num % camshapeTool_1.BoundingBox.Width);
                return new RectangleF(left, yWhole, num, num2);
            }
            if (num < 0.0 && num2 > 0.0)
            {
                double xWhole = unitPoint_2.XWhole;
                double top = camshapeTool_1.CurrentLocation.Top;
                num = camshapeTool_1.CurrentLocation.Right - unitPoint_2.XWhole;
                num2 = unitPoint_2.YWhole - camshapeTool_1.CurrentLocation.Top;
                num2 += camshapeTool_1.BoundingBox.Height - (num2 % camshapeTool_1.BoundingBox.Height);
                double num4 = camshapeTool_1.BoundingBox.Width - (num % camshapeTool_1.BoundingBox.Width);
                num += num4;
                xWhole -= num4;
                return new RectangleF(xWhole, top, num, num2);
            }
            double xWhole2 = unitPoint_2.XWhole;
            double yWhole2 = unitPoint_2.YWhole;
            num = camshapeTool_1.CurrentLocation.Right - unitPoint_2.XWhole;
            num2 = camshapeTool_1.CurrentLocation.Bottom - unitPoint_2.YWhole;
            double num5 = camshapeTool_1.BoundingBox.Width - (num % camshapeTool_1.BoundingBox.Width);
            double num6 = camshapeTool_1.BoundingBox.Height - (num2 % camshapeTool_1.BoundingBox.Height);
            num += num5;
            num2 += num6;
            xWhole2 -= num5;
            yWhole2 -= num6;
            return new RectangleF(xWhole2, yWhole2, num, num2);
        }

        private static void Smethod10(ShapesMatrix shapesMatrix_1)
        {
            shapesMatrix_1.CommonCutObjects = [];
            CloseShapeTool outerCloseshape = shapesMatrix_1.OuterCloseshape ?? throw new UnreachableException("OuterCloseshape has no value.");
            List<Edge> list = [];
            List<Edge> source = [.. shapesMatrix_1.ShapesMatrixEntries.SelectMany(shapesMatrixEntry_0 => shapesMatrixEntry_0.CommonDrawObjs.Select(idrawObject_0 => new Edge(idrawObject_0)))];
            CloseShapeTool[] boundaries = [.. shapesMatrix_1.Holes.Union([outerCloseshape]).Union(shapesMatrix_1.TempHoles)];
            CloseShapeTool[] holes = [.. shapesMatrix_1.Holes.Union(shapesMatrix_1.TempHoles)];
            int num = 0;
            do
            {
                list = [.. source.Where(edge => !edge.IsAdded)];
                if (list.Count == 0)
                {
                    break;
                }
                List<Edge> list2 = [];
                Edge? edge_0 = (from edge in list
                                where boundaries.Any(shape => shape.IsPointOn(edge.StartPoint, bool0: true) || shape.IsPointOn(edge.EndPoint, bool0: true))
                                orderby edge.BoundingRectangle.Location.X, edge.BoundingRectangle.Location.Y
                                select edge).FirstOrDefault();
                if (edge_0 == null)
                {
                    break;
                }
                if (!outerCloseshape.IsPointOn(edge_0.EndPoint, bool0: true)
                    && !outerCloseshape.IsPointOn(edge_0.StartPoint, bool0: true)
                    && !holes.Any(hole => hole.IsPointOn(edge_0.EndPoint, bool0: true) || hole.IsPointOn(edge_0.StartPoint, bool0: true)))
                {
                    edge_0.IsAdded = true;
                    list = [.. source.Where(edge => !edge.IsAdded)];
                    continue;
                }
                if (outerCloseshape.IsPointOn(edge_0.EndPoint, bool0: true) && !outerCloseshape.IsPointOn(edge_0.StartPoint, bool0: true))
                {
                    edge_0.DrawObject.ShapeParam.ChangeParameterOrder();
                }
                num = list.FindIndex(edge => edge.Id.Equals(edge_0.Id, StringComparison.Ordinal));
                string id = list[num].Id;
                list2.Add(list[num]);
                list[num].IsAdded = true;
                int num2 = 0;
                bool flag = false;
                while (true)
                {
                    Edge edge_1 = list2[num2];
                    string string_0 = list2[num2].Id;
                    list = [.. source.Where(edge => !edge.IsAdded)];
                    List<Edge> list3 = [.. from edge in list.Select(edge =>
                    {
                            if (edge.Id.Equals(string_0, StringComparison.Ordinal))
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
                                        select edge];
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
                    Edge edge_2 = list3.Aggregate((edge, edge2) =>
                    {
                        double num4 = Smethod29(edge_1, edge);
                        double num5 = Smethod29(edge_1, edge2);
                        double num6 = LineHelper.LineAngle(edge_1.StartPoint, edge_1.EndPoint);
                        double num7 = LineHelper.LineAngle(edge.StartPoint, edge.EndPoint);
                        double num8 = LineHelper.LineAngle(edge2.StartPoint, edge2.EndPoint);
                        return num7.EqualsInPrecision4(num6)
                            ? edge
                            : num8.EqualsInPrecision4(num6)
                            ? edge2
                            : (Math.Round(num4, 3) % 180.0).EqualsInPrecision(0.0, 0.1)
                            ? edge
                            : (Math.Round(num5, 3) % 180.0).EqualsInPrecision(0.0, 0.1) ? edge2 : (num4 < num5) ? edge2 : edge;
                    });
                    if (edge_2.Id.Equals(id, StringComparison.Ordinal))
                    {
                        break;
                    }
                    int num3 = Enumerable.Count(list2, edge => edge.Id.Equals(edge_2.Id, StringComparison.Ordinal));
                    if (num3 > 0)
                    {
                        break;
                    }
                    edge_2.IsAdded = true;
                    list2.Add(edge_2);
                    num2++;
                }
                List<IDrawObject> list_ = [.. list2.Select(edge => edge.DrawObject)];
                PolyLineTool polyLineTool_0 = PolyLineTool.GetPolyLine([.. ShapeHelper.GetShapePoints(list_)]);
                UnitPoint[] points = polyLineTool_0.PolyLineParam.Points;
                if (points.Length > 0 && boundaries.Any(shape => shape.IsPointOn(points[0], bool0: true))
                    && boundaries.Any(shape => shape.IsPointOn(points[^1], bool0: true)))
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
                    list = [.. source.Where(edge => !edge.IsAdded)];
                }
                else
                {
                    list2.Take(list2.Count - 1).ToList().ForEach(edge =>
                    {
                        edge.IsAdded = false;
                    });
                }
            }
            while (list.Count > 0);
        }

        private static void Smethod11(ShapesMatrix shapesMatrix_1)
        {
            List<Edge> source = [.. shapesMatrix_1.ShapesMatrixEntries.SelectMany(shapesMatrixEntry_0 => shapesMatrixEntry_0.AvailableEdges)];
            List<IDrawObject> list_ = [.. source.Select(edge_0 => edge_0.DrawObject)];
            List<CloseShapeTool> closedShape = CloseShapeTool.GetClosedShape(list_, CommonConstants.MeetTolerance, bool0: false, bool1: false, bool2: false);
            closedShape = [.. closedShape.Where(closeShapeTool_0 => closeShapeTool_0.CloseShapeParam.DrawingObjects.Count > 1)];
            shapesMatrix_1.Holes = closedShape;
            if (shapesMatrix_1.ShapesMatrixEntries[0].AssociatedCamShape.CAMShapeParam.CommonCutObjects.Count > 0)
            {
                IEnumerable<CloseShapeTool> collection = shapesMatrix_1.ShapesMatrixEntries.SelectMany(shapesMatrixEntry_0 => shapesMatrixEntry_0.AssociatedCamShape.CAMShapeParam.ClosedShapeInnerObjects);
                shapesMatrix_1.TempHoles.AddRange(collection);
            }
        }

        private static void Smethod12(ShapesMatrix shapesMatrix_1)
        {
            List<Edge> list = [.. shapesMatrix_1.ShapesMatrixEntries.SelectMany(shapesMatrixEntry_0 => shapesMatrixEntry_0.AvailableEdges)];
            if (list.Count == 0)
            {
                return;
            }
            List<Edge> list2 = [];
            Edge edge_0 = (from edge in list
                           orderby edge.BoundingRectangle.Location.X, edge.BoundingRectangle.Location.Y
                           select edge).First();
            double num = LineHelper.LineAngle(edge_0.StartPoint, edge_0.EndPoint);
            if (num is > 0.0 and <= 180.0)
            {
                edge_0.DrawObject.ShapeParam.ChangeParameterOrder();
            }
            int index = list.FindIndex(edge => edge.Id.Equals(edge_0.Id, StringComparison.Ordinal));
            string id = list[index].Id;
            list2.Add(list[index]);
            list[index].IsAdded = true;
            int num2 = 0;
            List<string> list_0 = [list[index].Id];
            while (true)
            {
                Edge edge_1 = list2[num2];
                string string_0 = list2[num2].Id;
                Edge[] candidates = [.. list.Where(edge => !edge.Id.Equals(string_0, StringComparison.Ordinal) && !list_0.Contains(edge.Id)).Select(edge =>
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
                }).OfType<Edge>()];
                if (candidates.Length == 0)
                {
                    break;
                }
                Edge edge_2 = candidates.Aggregate((edge, edge2) =>
                {
                    double num4 = Smethod29(edge_1, edge);
                    double num5 = Smethod29(edge_1, edge2);
                    return (num4 <= num5) ? edge : edge2;
                });
                if (edge_2.Id.Equals(id, StringComparison.Ordinal))
                {
                    break;
                }
                int num3 = Enumerable.Count(list2, edge => edge.Id.Equals(edge_2.Id, StringComparison.Ordinal));
                if (num3 > 0)
                {
                    break;
                }
                edge_2.IsAdded = true;
                list2.Add(edge_2);
                list_0.Add(edge_2.Id);
                num2++;
            }
            List<CloseShapeTool> closedShape = CloseShapeTool.GetClosedShape([.. list2.Select(edge => edge.DrawObject)], 0.5, bool0: false, bool1: false);
            shapesMatrix_1.OuterCloseshape = closedShape != null && closedShape.Count != 0 && closedShape.Count <= 1 ? closedShape.Single() : null;
        }

        private static CAMShapeTool? Smethod13(ShapesMatrix shapesMatrix_1)
        {
            if (shapesMatrix_1.OuterCloseshape != null && (shapesMatrix_1.ShapesMatrixEntries.Count <= 1 || shapesMatrix_1.CommonCutObjects.Count != 0))
            {
                List<IDrawObject> drawingObjects = shapesMatrix_1.OuterCloseshape.CloseShapeParam.DrawingObjects;
                shapesMatrix_1.OuterCloseshape.CloseShapeParam.DrawingObjects = ShapeHelper.ArrangeShapesInContinuousOrder(drawingObjects, CommonEnums.eArc3PDirection.kCW);
                shapesMatrix_1.OuterCloseshape.CloseShapeParam.DrawingObjects = ShapeHelper.ConvertCurveToArc(shapesMatrix_1.OuterCloseshape.CloseShapeParam.DrawingObjects);
                List<CloseShapeTool> list = [shapesMatrix_1.OuterCloseshape];
                List<CloseShapeTool> list2 = list;
                List<CloseShapeTool> list3 = [];
                List<CloseShapeTool> list4 = [];
                List<IDrawObject> list5 = [];
                if (shapesMatrix_1.Holes != null && shapesMatrix_1.Holes.Count > 0)
                {
                    shapesMatrix_1.Holes.ForEach(closeShapeTool_0 =>
                    {
                        closeShapeTool_0.IsOuterShape = false;
                    });
                    list2.AddRange(shapesMatrix_1.Holes);
                }
                list2.AddRange(shapesMatrix_1.InnerCloseShapes);
                list3.AddRange(shapesMatrix_1.MarkingShapes);
                list4.AddRange(shapesMatrix_1.OpenShapes);
                list5.AddRange(shapesMatrix_1.CommonCutObjects);
                list2.ForEach(closeShapeTool_0 =>
                {
                    closeShapeTool_0.ClearParentObjects();
                });
                CAMShapeTool cAMShapeTool = new(list2, list3, list4, list5, bool0: true);
                if (cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer != null)
                {
                    cAMShapeTool.DrawingFillColor = shapesMatrix_1.DrawingFillColor;
                    return cAMShapeTool;
                }
                return null;
            }
            return shapesMatrix_1.ShapesMatrixEntries.First().AssociatedCamShape;
        }

        private static CAMShapeTool? Smethod14(CAMShapeTool camshapeTool_1)
        {
            PointF location = camshapeTool_1.CurrentLocation.Location;
            double rotationAngle = camshapeTool_1.RotationAngle;
            string fileName = camshapeTool_1.Data as string ?? throw new UnreachableException("Data has no value.");
            List<IDrawObject> list = Class2453.Smethod_0(fileName).Open(fileName);
            if (list.OfType<CAMShapeTool>().Any())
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
            camshapeTool_1.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects = ShapeHelper.ConvertShapesToLinesAndCurves(camshapeTool_1.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects);
            CAMShapeTool cAMShapeTool = (camshapeTool_1.CAMShapeParam.CommonCutObjects == null || camshapeTool_1.CAMShapeParam.CommonCutObjects.Count <= 0) ? ShapeHelperExtended.OffsetCamShapeSharpCorner(camshapeTool_1, configuration.CuttingOffset / 2.0, bool0: false, out bool flag) : camshapeTool_1;
            if (cAMShapeTool != null && cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer != null)
            {
                cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects = ShapeHelper.ArrangeShapesInContinuousOrder(cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects, CommonEnums.eArc3PDirection.kCCW);
                List<IDrawObject> drawingObjects = cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects;
                for (int i = 0; i < drawingObjects.Count; i++)
                {
                    int index = (i + 1) % drawingObjects.Count;
                    IDrawObject drawObject = drawingObjects[i];
                    IDrawObject drawObject2 = drawingObjects[index];
                    if (drawObject.ObjectType == CommonEnums.eShape.Line && drawObject2.ObjectType == CommonEnums.eShape.Line)
                    {
                        LineTool? lineTool = drawObject as LineTool;
                        LineTool lineTool2 = (LineTool)drawObject2;
                        if ((lineTool ?? throw new UnreachableException("lineTool has no value.")).LineParam.Angle.EqualsInPrecision(lineTool2.LineParam.Angle, 0.01))
                        {
                            lineTool.LineParam.EndPoint = lineTool2.LineParam.EndPoint;
                            drawingObjects.RemoveAt(index);
                            i--;
                        }
                    }
                }
                camshapeTool_1 = cAMShapeTool;
                camshapeTool_1.CAMShapeParam.ClosedShapeOuterLayer = CloseShapeTool.GetClosedShape(cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects, configuration.ToleranceValue, bool0: false, bool1: false, bool2: true).SingleOrDefault();
                if (camshapeTool_1.CAMShapeParam.ClosedShapeOuterLayer == null)
                {
                    return null;
                }
                camshapeTool_1.RotateShape(rotationAngle, camshapeTool_1.CenterOfGravityPoint);
                camshapeTool_1.MoveShape(location);
                camshapeTool_1.UpdateMeasurementsAndLocation();
                List<IDrawObject> ienumerable_ = [.. camshapeTool_1.CAMShapeParam.CommonCutObjects.Select(idrawObject_0 => idrawObject_0.Clone())];
                camshapeTool_1.CAMShapeParam.CommonCutObjects.Clear();
                camshapeTool_1.CAMShapeParam.CommonCutObjects.AddRange(Smethod35(ienumerable_));
                return camshapeTool_1;
            }
            return null;
        }

        private static bool Smethod17(List<ShapesMatrixEntry> list_0, CloseShapeTool closeShapeTool_0, ref HashSet<string> hashSet_0, ref HashSet<string> hashSet_1, ref List<string> list_1, bool bool_6, bool bool_7)
        {
            list_1 = [];
            RectangleF rectangleF_0 = closeShapeTool_0.BoundingBox;
            rectangleF_0.Inflate(1.0, 1.0);
            ShapesMatrixEntry[] candidates = [.. list_0.Where(entry => entry.AssociatedCloseShape.BoundingBox.IntersectsWith(rectangleF_0))];
            foreach (ShapesMatrixEntry item in candidates)
            {
                CloseShapeTool associatedCloseShape = item.AssociatedCloseShape;
                List<string> list_2 = [];
                Dictionary<string, List<string>> dictionary_ = [];
                ManualNestingCollisionResult manualNestingCollisionResult = Smethod19(associatedCloseShape, closeShapeTool_0, ref list_2, ref dictionary_);
                if (manualNestingCollisionResult.IntersectionResult != IntersectionDetectionHelper.IntersectionResult.NoIntersection)
                {
                    return false;
                }
            }
            foreach (ShapesMatrixEntry item2 in candidates)
            {
                CloseShapeTool associatedCloseShape2 = item2.AssociatedCloseShape;
                List<string> list_3 = [];
                Dictionary<string, List<string>> dictionary_2 = [];
                ManualNestingCollisionResult manualNestingCollisionResult2 = Smethod19(associatedCloseShape2, closeShapeTool_0, ref list_3, ref dictionary_2);
                if (manualNestingCollisionResult2.IntersectionResult != IntersectionDetectionHelper.IntersectionResult.NoIntersection)
                {
                    continue;
                }
                if (!bool_6 && dictionary_2.Count > 0)
                {
                    List<Class1918> list = [];
                    List<Class1918> list2 = [];
                    List<string> list_4 = [.. dictionary_2.Keys.Distinct()];
                    List<IDrawObject> source = [.. associatedCloseShape2.CloseShapeParam.DrawingObjects.Where(idrawObject_0 => list_4.Contains(idrawObject_0.Id))];
                    List<string> list_5 = [.. dictionary_2.Values.SelectMany(result => result).Distinct()];
                    List<IDrawObject> source2 = [.. closeShapeTool_0.CloseShapeParam.DrawingObjects.Where(idrawObject_0 => list_5.Contains(idrawObject_0.Id))];
                    List<UnitPoint> list3 =
                    [
                        .. source.SelectMany(idrawObject_0 => idrawObject_0.ShapeParam.Points),
                        .. source2.SelectMany(idrawObject_0 => idrawObject_0.ShapeParam.Points),
                    ];
                    List<UnitPoint> source3 = [.. list3.Distinct(new UnitPointComparer(1E-05))];
                    list3 = [.. from unitPoint2 in source3
                             orderby unitPoint2.X, unitPoint2.Y
                             select unitPoint2];
                    UnitPoint unitPoint = list3.First();
                    UnitPoint[] unitPoint_0 = new UnitPoint[2];
                    unitPoint_0[0] = unitPoint;
                    foreach (UnitPoint item3 in list3.Skip(1))
                    {
                        unitPoint_0[1] = item3;
                        LineTool line = LineTool.GetLine(new LineParameter(unitPoint_0[0], unitPoint_0[1]));
                        bool flag = source.Cast<LineTool>().Any(lineTool_0 => LineHelper.IsPointInLine(lineTool_0.LineParam, unitPoint_0[0], 0.001) && LineHelper.IsPointInLine(lineTool_0.LineParam, unitPoint_0[1], 0.001));
                        bool flag2;
                        bool boolean_ = (flag2 = source2.Cast<LineTool>().Any(lineTool_0 => LineHelper.IsPointInLine(lineTool_0.LineParam, unitPoint_0[0], 0.001) && LineHelper.IsPointInLine(lineTool_0.LineParam, unitPoint_0[1], 0.001))) & flag;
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
                    _ = closeShapeTool_0.CloseShapeParam.DrawingObjects.RemoveAll(idrawObject_0 => list_5.Contains(idrawObject_0.Id));
                    closeShapeTool_0.CloseShapeParam.DrawingObjects.AddRange(list2.Select(class1918_0 => class1918_0.Line));
                    foreach (string item4 in from class1918_0 in list2
                                             where class1918_0.Boolean_0
                                             select class1918_0.Line.Id)
                    {
                        _ = hashSet_1.Add(item4);
                    }
                    closeShapeTool_0.ForceUpdate();
                    _ = item2.AllEdges.RemoveAll(edge_0 => list_4.Contains(edge_0.DrawObject.Id));
                    _ = item2.AssociatedCloseShape.CloseShapeParam.DrawingObjects.RemoveAll(idrawObject_0 => list_4.Contains(idrawObject_0.Id));
                    item2.AssociatedCloseShape.CloseShapeParam.DrawingObjects.AddRange(list.Select(class1918_0 => class1918_0.Line));
                    item2.CommonCutType.RequireModifiedShape().CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects = item2.AssociatedCloseShape.CloseShapeParam.DrawingObjects;
                    item2.AllEdges.AddRange(list.Select(class1918_0 => new Edge(class1918_0.Line)));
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
                    _ = hashSet_0.Add(item6);
                }
                List<string> list_6 = list_3;
                CloseShapeTool closeShapeTool_1 = closeShapeTool_0;
                if (list_6.Count <= 1 && (list_6.Count <= 0 || !bool_7))
                {
                    if (list_6.Count <= 0)
                    {
                        continue;
                    }
                    int num = closeShapeTool_1.CloseShapeParam.DrawingObjects.FindIndex(idrawObject_0 => idrawObject_0.Id.Equals(list_6.First(), StringComparison.Ordinal));
                    if (num > -1)
                    {
                        list_1.Add(closeShapeTool_1.CloseShapeParam.DrawingObjects[num].Id);
                    }
                    UnitPoint unitPoint_1 = closeShapeTool_1.CloseShapeParam.DrawingObjects[num].ShapeParam.Points.First();
                    UnitPoint unitPoint_2 = closeShapeTool_1.CloseShapeParam.DrawingObjects[num].ShapeParam.Points.Last();
                    int num2 = item2.AllEdges.FindIndex(edge_0 =>
                    {
                        return (edge_0.StartPoint.IsEqual(unitPoint_1) && edge_0.EndPoint.IsEqual(unitPoint_2)) || (edge_0.StartPoint.IsEqual(unitPoint_2) && edge_0.EndPoint.IsEqual(unitPoint_1));
                    });
                    if (num2 > -1)
                    {
                        item2.AddCommonDrawObjId(item2.AllEdges[num2].DrawObject.Id);
                    }
                    continue;
                }
                list_1.AddRange(list_6);
                int num3 = 0;
                foreach (IDrawObject item7 in list_1.SelectMany(value2 => closeShapeTool_1.CloseShapeParam.DrawingObjects.Where(idrawObject_0 => idrawObject_0.Id.Equals(value2, StringComparison.Ordinal))))
                {
                    LineTool lineTool = (LineTool)item7;
                    UnitPoint unitPoint_3 = lineTool.LineParam.StartPoint;
                    UnitPoint unitPoint_4 = lineTool.LineParam.EndPoint;
                    Dictionary<ShapesMatrixEntry, List<Edge>> source4 = list_0.ToDictionary(shapesMatrixEntry_0 => shapesMatrixEntry_0, shapesMatrixEntry_0 => shapesMatrixEntry_0.AllEdges.Where(edge_0 =>
                    {
                        return (edge_0.StartPoint.IsEqual(unitPoint_3) && edge_0.EndPoint.IsEqual(unitPoint_4)) || (edge_0.StartPoint.IsEqual(unitPoint_4) && edge_0.EndPoint.IsEqual(unitPoint_3));
                    }).ToList());
                    using IEnumerator<KeyValuePair<ShapesMatrixEntry, List<Edge>>> enumerator8 = source4.Where(keyValuePair2 => keyValuePair2.Value.Count > 0).GetEnumerator();
                    while (enumerator8.MoveNext())
                    {
                        Action<Edge>? action = null;
                        KeyValuePair<ShapesMatrixEntry, List<Edge>> keyValuePair_0 = enumerator8.Current;
                        KeyValuePair<ShapesMatrixEntry, List<Edge>> keyValuePair = keyValuePair_0;
                        List<Edge> value = keyValuePair.Value;
                        action = edge_0 =>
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

        private static bool Smethod18(IEnumerable<CloseShapeTool> ienumerable_0, CloseShapeTool closeShapeTool_0, ref HashSet<string> hashSet_0)
        {
            RectangleF rectangleF_0 = closeShapeTool_0.BoundingBox;
            rectangleF_0.Inflate(1.0, 1.0);
            IEnumerable<CloseShapeTool> enumerable = ienumerable_0.Where(closeShapeTool => closeShapeTool.BoundingBox.IntersectsWith(rectangleF_0));
            foreach (CloseShapeTool item in enumerable)
            {
                List<string> list_ = [];
                ManualNestingCollisionResult manualNestingCollisionResult = Smethod20(item, closeShapeTool_0, ref list_);
                if (manualNestingCollisionResult.IntersectionResult == IntersectionDetectionHelper.IntersectionResult.NoIntersection)
                {
                    foreach (string item2 in list_)
                    {
                        _ = hashSet_0.Add(item2);
                    }
                }
                else if (manualNestingCollisionResult.IntersectionResult == IntersectionDetectionHelper.IntersectionResult.Intersection)
                {
                    return false;
                }
            }
            return true;
        }

        private static ManualNestingCollisionResult Smethod19(CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, ref List<string> list_0, ref Dictionary<string, List<string>> dictionary_0)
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
            IReadOnlyList<IShapeParameter> list = ShapeIntersectionHelperExtended.RectangleLineCurveIntersectionExtended(ref rectangleF3, lineCurvesLight);
            IReadOnlyList<IShapeParameter> list2 = ShapeIntersectionHelperExtended.RectangleLineCurveIntersectionExtended(ref rectangleF3, lineCurvesLight2);
            foreach (IShapeParameter item in list)
            {
                if (item is LightLineParameter lightLineParameter_)
                {
                    foreach (IShapeParameter item2 in list2)
                    {
                        if (item2 is LightLineParameter lightLineParameter_2)
                        {
                            switch (LineLineIntersectionOnly(lightLineParameter_, lightLineParameter_2, closeShapeTool_0))
                            {
                                case (IntersectionDetectionHelper.IntersectionResult)11:
                                    if (!dictionary_0.TryGetValue(item.RequireOriginalDrawing().Id, out List<string>? value) || value == null)
                                    {
                                        value = [];
                                        dictionary_0.Add(item.RequireOriginalDrawing().Id, value);
                                    }
                                    if (!value.Contains(item2.RequireOriginalDrawing().Id))
                                    {
                                        value.Add(item2.RequireOriginalDrawing().Id);
                                    }
                                    break;
                                case (IntersectionDetectionHelper.IntersectionResult)9:
                                    list_0.Add(item2.RequireOriginalDrawing().Id);
                                    break;
                                case IntersectionDetectionHelper.IntersectionResult.Intersection:
                                    {
                                        CollisionStatus collisionStatus_ = new(CollisionStatus.IntersectionStatus.Intersection);
                                        return Smethod24(collisionStatus_);
                                    }
                                case IntersectionDetectionHelper.IntersectionResult.NoIntersection:
                                case IntersectionDetectionHelper.IntersectionResult.IsInside:
                                case IntersectionDetectionHelper.IntersectionResult.Parallel:
                                default:
                                    break;
                            }
                        }
                        else if (item2 is LightCurveParameter lightCurveParameter_)
                        {
                            CollisionStatus collisionStatus = CurveLineIntersectionOnly(lightCurveParameter_, lightLineParameter_, closeShapeTool_0);
                            if (collisionStatus.Intersection == CollisionStatus.IntersectionStatus.Intersection)
                            {
                                return Smethod24(collisionStatus);
                            }
                        }
                    }
                    continue;
                }
                if (item is not LightCurveParameter lightCurveParameter_2)
                {
                    continue;
                }
                foreach (IShapeParameter item3 in list2)
                {
                    if (item3 is LightLineParameter lightLineParameter_3)
                    {
                        CollisionStatus collisionStatus2 = CurveLineIntersectionOnly(lightCurveParameter_2, lightLineParameter_3, closeShapeTool_0);
                        if (collisionStatus2.Intersection == CollisionStatus.IntersectionStatus.Intersection)
                        {
                            return Smethod24(collisionStatus2);
                        }
                    }
                    else if (item3 is LightCurveParameter lightCurveParameter_3)
                    {
                        CollisionStatus collisionStatus3 = CurveCurveIntersectionOnly(lightCurveParameter_2, lightCurveParameter_3);
                        if (collisionStatus3.Intersection == CollisionStatus.IntersectionStatus.Intersection)
                        {
                            return Smethod24(collisionStatus3);
                        }
                    }
                }
            }
            bool isInside = closeShapeTool_0.CompareContourForNesting(closeShapeTool_1) is ContourRelation.Contains or ContourRelation.Within;
            return new ManualNestingCollisionResult(isInside
                ? IntersectionDetectionHelper.IntersectionResult.IsInside
                : IntersectionDetectionHelper.IntersectionResult.NoIntersection);
        }

        private static ManualNestingCollisionResult Smethod20(CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, ref List<string> list_0)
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
            IReadOnlyList<IShapeParameter> list = ShapeIntersectionHelperExtended.RectangleLineCurveIntersectionExtended(ref rectangleF3, lineCurvesLight);
            IReadOnlyList<IShapeParameter> list2 = ShapeIntersectionHelperExtended.RectangleLineCurveIntersectionExtended(ref rectangleF3, lineCurvesLight2);
            foreach (IShapeParameter item in list)
            {
                if (item is LightLineParameter lightLineParameter_)
                {
                    foreach (IShapeParameter item2 in list2)
                    {
                        if (item2 is LightLineParameter lightLineParameter_2)
                        {
                            IntersectionDetectionHelper.IntersectionResult intersectionResult = LineLineIntersectionOnly(lightLineParameter_, lightLineParameter_2, closeShapeTool_0);
                            if (intersectionResult == (IntersectionDetectionHelper.IntersectionResult)9)
                            {
                                list_0.Add(item2.RequireOriginalDrawing().Id);
                            }
                            if (intersectionResult == IntersectionDetectionHelper.IntersectionResult.Intersection)
                            {
                                CollisionStatus collisionStatus_ = new(CollisionStatus.IntersectionStatus.Intersection);
                                return Smethod24(collisionStatus_);
                            }
                        }
                        else if (item2 is LightCurveParameter lightCurveParameter_)
                        {
                            CollisionStatus collisionStatus = CurveLineIntersectionOnly(lightCurveParameter_, lightLineParameter_, closeShapeTool_0);
                            if (collisionStatus.Intersection == CollisionStatus.IntersectionStatus.Intersection)
                            {
                                return Smethod24(collisionStatus);
                            }
                        }
                    }
                    continue;
                }
                if (item is not LightCurveParameter lightCurveParameter_2)
                {
                    continue;
                }
                foreach (IShapeParameter item3 in list2)
                {
                    if (item3 is LightLineParameter lightLineParameter_3)
                    {
                        CollisionStatus collisionStatus2 = CurveLineIntersectionOnly(lightCurveParameter_2, lightLineParameter_3, closeShapeTool_0);
                        if (collisionStatus2.Intersection == CollisionStatus.IntersectionStatus.Intersection)
                        {
                            return Smethod24(collisionStatus2);
                        }
                    }
                    else if (item3 is LightCurveParameter lightCurveParameter_3)
                    {
                        CollisionStatus collisionStatus3 = CurveCurveIntersectionOnly(lightCurveParameter_2, lightCurveParameter_3);
                        if (collisionStatus3.Intersection == CollisionStatus.IntersectionStatus.Intersection)
                        {
                            return Smethod24(collisionStatus3);
                        }
                    }
                }
            }
            bool isInside = closeShapeTool_0.CompareContourForNesting(closeShapeTool_1) is ContourRelation.Contains or ContourRelation.Within;
            return new ManualNestingCollisionResult(isInside
                ? IntersectionDetectionHelper.IntersectionResult.IsInside
                : IntersectionDetectionHelper.IntersectionResult.NoIntersection);
        }

        public static CollisionStatus CurveCurveIntersectionOnly(LightCurveParameter lightCurveParameter0, LightCurveParameter lightCurveParameter1)
        {
            CollisionStatus collisionStatus = new()
            {
                Intersection = CollisionStatus.IntersectionStatus.NoIntersection
            };
            CollisionStatus collisionStatus2 = collisionStatus;
            UnitPoint iP = UnitPoint.Empty;
            UnitPoint iP2 = UnitPoint.Empty;
            UnitPoint ciP = UnitPoint.Empty;
            UnitPoint ciP2 = UnitPoint.Empty;
            int num = ShapeIntersectionHelperExtended.CurveCurveIntersectionExtended(lightCurveParameter0, lightCurveParameter1, CommonConstants.IntersectionTestTolerance, ref iP, ref iP2, ref ciP, ref ciP2);
            switch (num)
            {
                case -1:
                    {
                        CollisionStatus collisionStatus3 = new()
                        {
                            Intersection = CollisionStatus.IntersectionStatus.IsInside
                        };
                        return collisionStatus3;
                    }
                default:
                    {
                        List<UnitPoint> list = [iP];
                        List<UnitPoint> list2 = list;
                        if (num == 2)
                        {
                            list2.Add(iP2);
                        }
                        ArgumentNullException.ThrowIfNull(lightCurveParameter1);
                        List<UnitPoint> list3 =
                        [
                            new UnitPoint(lightCurveParameter1.X1, lightCurveParameter1.Y1),
                            new UnitPoint(lightCurveParameter1.X2, lightCurveParameter1.Y2),
                        ];
                        List<UnitPoint> list4 = list3;
                        using (List<UnitPoint>.Enumerator enumerator = list2.GetEnumerator())
                        {
                            while (enumerator.MoveNext())
                            {
                                Func<UnitPoint, bool>? func = null;
                                UnitPoint unitPoint_0 = enumerator.Current;
                                func = unitPoint => unitPoint.EqualsInPrecision(unitPoint_0, 0.01);
                                if (list4.Any(func))
                                {
                                    _ = list4[0];
                                    _ = list4[1];
                                    ArgumentNullException.ThrowIfNull(lightCurveParameter0);
                                    List<UnitPoint> list5 =
                                    [
                                        new UnitPoint(lightCurveParameter0.X1, lightCurveParameter0.Y1),
                                        new UnitPoint(lightCurveParameter0.X2, lightCurveParameter0.Y2),
                                    ];
                                    List<UnitPoint> source = list5;
                                    if (source.Any(unitPoint => unitPoint.EqualsInPrecision(unitPoint_0, 0.01)))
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

        public static IntersectionDetectionHelper.IntersectionResult LineLineIntersectionOnly(LightLineParameter lightLineParameter0, LightLineParameter lightLineParameter1, CloseShapeTool closeShapeTool0)
        {
            UnitPoint unitPoint_0 = UnitPoint.Empty;
            ArgumentNullException.ThrowIfNull(lightLineParameter0);
            ArgumentNullException.ThrowIfNull(lightLineParameter1);
            IntersectionDetectionHelper.IntersectionResult result = LineLineIntersection(lightLineParameter0.Points[0], lightLineParameter0.Points[1], lightLineParameter1.Points[0], lightLineParameter1.Points[1], ref unitPoint_0);
            if (!unitPoint_0.IsEmpty)
            {
                if (lightLineParameter1.Points.Any(unitPoint_1 => Smethod23(unitPoint_1, unitPoint_0, 0.001)))
                {
                    UnitPoint unitPoint = LineHelper.LineMidpoint(lightLineParameter1.Points[0], lightLineParameter1.Points[1]);
                    ArgumentNullException.ThrowIfNull(closeShapeTool0);
                    result = (closeShapeTool0.IsPointInside(unitPoint) && !closeShapeTool0.IsPointOn(unitPoint, bool0: true)) ? IntersectionDetectionHelper.IntersectionResult.Intersection : ((IntersectionDetectionHelper.IntersectionResult)10);
                }
                else if (lightLineParameter0.Points.Any(unitPoint_1 => Smethod23(unitPoint_1, unitPoint_0, 0.001)))
                {
                    UnitPoint unitPoint2 = LineHelper.LineMidpoint(lightLineParameter1.Points.First(), lightLineParameter1.Points.Last());
                    ArgumentNullException.ThrowIfNull(closeShapeTool0);
                    result = (closeShapeTool0.IsPointInside(unitPoint2) && !closeShapeTool0.IsPointOn(unitPoint2, bool0: true)) ? IntersectionDetectionHelper.IntersectionResult.Intersection : ((IntersectionDetectionHelper.IntersectionResult)10);
                }
                else
                {
                    result = IntersectionDetectionHelper.IntersectionResult.Intersection;
                }
            }
            return result;
        }

        public static CollisionStatus CurveLineIntersectionOnly(LightCurveParameter lightCurveParameter0, LightLineParameter lightLineParameter0, CloseShapeTool closeShapeTool0)
        {
            CollisionStatus collisionStatus = new();
            UnitPoint iP2;
            UnitPoint ciP;
            UnitPoint ciP2;
            UnitPoint iP = iP2 = ciP = ciP2 = UnitPoint.Empty;
            int num = ShapeIntersectionHelperExtended.CurveLineIntersectionExtended(lightCurveParameter0, lightLineParameter0, CommonConstants.IntersectionTestTolerance, ref iP, ref iP2, ref ciP, ref ciP2);
            if (num == 0)
            {
                return collisionStatus;
            }
            List<UnitPoint> list = [iP];
            List<UnitPoint> list2 = list;
            if (num == 2)
            {
                list2.Add(iP2);
            }
            using (List<UnitPoint>.Enumerator enumerator = list2.GetEnumerator())
            {
                while (enumerator.MoveNext())
                {
                    Func<UnitPoint, bool>? func = null;
                    UnitPoint unitPoint_0 = enumerator.Current;
                    ArgumentNullException.ThrowIfNull(lightLineParameter0);
                    UnitPoint[] points = lightLineParameter0.Points;
                    func = unitPoint_1 => Smethod23(unitPoint_1, unitPoint_0, CommonConstants.IntersectionTestTolerance);
                    if (points.Any(func))
                    {
                        UnitPoint unitPoint = lightLineParameter0.Points.First(unitPoint_1 => !Smethod23(unitPoint_1, unitPoint_0, CommonConstants.IntersectionTestTolerance));
                        ArgumentNullException.ThrowIfNull(closeShapeTool0);
                        if (!closeShapeTool0.IsPointInside(unitPoint) || closeShapeTool0.IsPointOn(unitPoint, bool0: true))
                        {
                            collisionStatus.Intersection = CollisionStatus.IntersectionStatus.NoIntersection;
                            continue;
                        }
                        collisionStatus.Intersection = CollisionStatus.IntersectionStatus.Intersection;
                        break;
                    }
                    ArgumentNullException.ThrowIfNull(lightCurveParameter0);
                    if (lightCurveParameter0.Points.Any(unitPoint_1 => Smethod23(unitPoint_1, unitPoint_0, CommonConstants.IntersectionTestTolerance)))
                    {
                        UnitPoint unitPoint2 = LineHelper.LineMidpoint(lightLineParameter0.Points.First(), lightLineParameter0.Points.Last());
                        ArgumentNullException.ThrowIfNull(closeShapeTool0);
                        if (!closeShapeTool0.IsPointInside(unitPoint2) || closeShapeTool0.IsPointOn(unitPoint2, bool0: true))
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

        private static IntersectionDetectionHelper.IntersectionResult Smethod21(double double_6, double double_7, double double_8, double double_9, double double_10, double double_11, double double_12, double double_13, ref double double_14, ref double double_15, double double_16 = double.NaN)
        {
            double num = ((double_13 - double_11) * (double_8 - double_6)) - ((double_12 - double_10) * (double_9 - double_7));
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
            double num2 = ((double_12 - double_10) * (double_7 - double_11)) - ((double_13 - double_11) * (double_6 - double_10));
            double num3 = ((double_8 - double_6) * (double_7 - double_11)) - ((double_9 - double_7) * (double_6 - double_10));
            double num4 = num2 / num;
            double num5 = num3 / num;
            if (!((double)(float)num4 < 0.0) && !((double)(float)num4 > 1.0) && !((double)(float)num5 < 0.0) && (double)(float)num5 <= 1.0)
            {
                double_14 = double_6 + (num4 * (double_8 - double_6));
                double_15 = double_7 + (num4 * (double_9 - double_7));
                return IntersectionDetectionHelper.IntersectionResult.Intersection;
            }
            return IntersectionDetectionHelper.IntersectionResult.NoIntersection;
        }

        private static bool Smethod22(UnitPoint unitPoint_2, UnitPoint unitPoint_3)
        {
            return unitPoint_2.XWhole.EqualsInPrecision4(unitPoint_3.XWhole) && unitPoint_2.YWhole.EqualsInPrecision4(unitPoint_3.YWhole);
        }

        private static bool Smethod23(UnitPoint unitPoint_2, UnitPoint unitPoint_3, double double_6)
        {
            return unitPoint_2.XWhole.EqualsInPrecision(unitPoint_3.XWhole, double_6) && unitPoint_2.YWhole.EqualsInPrecision(unitPoint_3.YWhole, double_6);
        }

        public static IntersectionDetectionHelper.IntersectionResult LineLineIntersection(UnitPoint unitPoint2, UnitPoint unitPoint3, UnitPoint unitPoint4, UnitPoint unitPoint5, ref UnitPoint unitPoint6)
        {
            double double_ = double.NaN;
            double double_2 = double.NaN;
            IntersectionDetectionHelper.IntersectionResult intersectionResult2;
            if ((Smethod22(unitPoint2, unitPoint4) && Smethod22(unitPoint3, unitPoint5)) || (Smethod22(unitPoint2, unitPoint5) && Smethod22(unitPoint3, unitPoint4)))
            {
                intersectionResult2 = (IntersectionDetectionHelper.IntersectionResult)9;
            }
            else
            {
                IntersectionDetectionHelper.IntersectionResult intersectionResult = Smethod21(unitPoint2.X, unitPoint2.Y, unitPoint3.X, unitPoint3.Y, unitPoint4.X, unitPoint4.Y, unitPoint5.X, unitPoint5.Y, ref double_, ref double_2, 0.01);
                intersectionResult2 = intersectionResult;
                switch (intersectionResult2)
                {
                    case IntersectionDetectionHelper.IntersectionResult.Intersection:
                        if (!double.IsNaN(double_))
                        {
                            unitPoint6 = new UnitPoint(double_, double_2);
                        }
                        return IntersectionDetectionHelper.IntersectionResult.Intersection;
                    case IntersectionDetectionHelper.IntersectionResult.IsInside:
                        goto IL_00c7;
                    case IntersectionDetectionHelper.IntersectionResult.Parallel:
                        goto IL_00c9;
                    case IntersectionDetectionHelper.IntersectionResult.NoIntersection:
                    default:
                        break;
                }
            }
            if (intersectionResult2 != (IntersectionDetectionHelper.IntersectionResult)9)
            {
                goto IL_00c7;
            }
            return (IntersectionDetectionHelper.IntersectionResult)9;
        IL_00c9:
            if (unitPoint2.X.EqualsInPrecision4(unitPoint3.X) && unitPoint4.X.EqualsInPrecision4(unitPoint5.X) && unitPoint2.X.EqualsInPrecision4(unitPoint5.X))
            {
                double y;
                double y2;
                if (unitPoint2.Y > unitPoint3.Y)
                {
                    y = unitPoint2.Y;
                    y2 = unitPoint3.Y;
                }
                else
                {
                    y = unitPoint3.Y;
                    y2 = unitPoint2.Y;
                }
                double y3;
                double y4;
                if (unitPoint4.Y > unitPoint5.Y)
                {
                    y3 = unitPoint4.Y;
                    y4 = unitPoint5.Y;
                }
                else
                {
                    y3 = unitPoint5.Y;
                    y4 = unitPoint4.Y;
                }
                return (y >= y4 && y <= y3) || (y2 >= y4 && y2 <= y3) || (y4 >= y2 && y4 <= y)
                    ? y != y4 && y3 != y2
                        ? (IntersectionDetectionHelper.IntersectionResult)11
                        : IntersectionDetectionHelper.IntersectionResult.Parallel
                    : IntersectionDetectionHelper.IntersectionResult.NoIntersection;
            }
            if (unitPoint2.Y.EqualsInPrecision4(unitPoint3.Y) && unitPoint4.Y.EqualsInPrecision4(unitPoint5.Y) && unitPoint2.Y.EqualsInPrecision4(unitPoint5.Y))
            {
                double x;
                double x2;
                if (unitPoint2.X > unitPoint3.X)
                {
                    x = unitPoint2.X;
                    x2 = unitPoint3.X;
                }
                else
                {
                    x = unitPoint3.X;
                    x2 = unitPoint2.X;
                }
                double x3;
                double x4;
                if (unitPoint4.X > unitPoint5.X)
                {
                    x3 = unitPoint4.X;
                    x4 = unitPoint5.X;
                }
                else
                {
                    x3 = unitPoint5.X;
                    x4 = unitPoint4.X;
                }
                return (x >= x4 && x <= x3) || (x2 >= x4 && x2 <= x3) || (x4 >= x2 && x4 <= x)
                    ? x != x4 && x3 != x2
                        ? (IntersectionDetectionHelper.IntersectionResult)11
                        : IntersectionDetectionHelper.IntersectionResult.Parallel
                    : IntersectionDetectionHelper.IntersectionResult.NoIntersection;
            }
            return IntersectionDetectionHelper.IntersectionResult.Parallel;
        IL_00c7:
            return IntersectionDetectionHelper.IntersectionResult.NoIntersection;
        }

        private static ManualNestingCollisionResult Smethod24(CollisionStatus collisionStatus_0)
        {
            return collisionStatus_0.Intersection switch
            {
                CollisionStatus.IntersectionStatus.NoIntersection => new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.NoIntersection),
                CollisionStatus.IntersectionStatus.Intersection => new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.Intersection),
                CollisionStatus.IntersectionStatus.IsInside => new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.IsInside),
                _ => throw new InvalidOperationException("Unsupported common-cut option."),
            };
        }

        private static void Smethod25(double double_6, IEnumerable<IDrawObject> ienumerable_0, CommonEnums.eFlipType eFlipType_0)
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

        private static void Smethod26(ref List<IDrawObject> list_0, LineTool lineTool_1)
        {
            double xWhole;
            if (lineTool_1.LineParam.StartPoint.XWhole.EqualsInPrecision4(lineTool_1.LineParam.EndPoint.XWhole))
            {
                xWhole = LineHelper.LineMidpoint(lineTool_1.LineParam.StartPoint, lineTool_1.LineParam.EndPoint).XWhole;
                Smethod25(xWhole, list_0, CommonEnums.eFlipType.XFlip);
                return;
            }
            if (lineTool_1.LineParam.StartPoint.YWhole.EqualsInPrecision4(lineTool_1.LineParam.EndPoint.YWhole))
            {
                xWhole = LineHelper.LineMidpoint(lineTool_1.LineParam.StartPoint, lineTool_1.LineParam.EndPoint).YWhole;
                Smethod25(xWhole, list_0, CommonEnums.eFlipType.YFlip);
                return;
            }
            double double_0 = LineHelper.LineAngle(lineTool_1.LineParam.StartPoint, lineTool_1.LineParam.EndPoint);
            UnitPoint unitPoint_0 = lineTool_1.LineParam.StartPoint;
            lineTool_1.RotateShape(0.0 - double_0, unitPoint_0);
            list_0.ForEach(idrawObject_0 =>
            {
                idrawObject_0.RotateShape(0.0 - double_0, unitPoint_0);
            });
            xWhole = LineHelper.LineMidpoint(lineTool_1.LineParam.StartPoint, lineTool_1.LineParam.EndPoint).YWhole;
            Smethod25(xWhole, list_0, CommonEnums.eFlipType.YFlip);
            list_0.ForEach(idrawObject_0 =>
            {
                idrawObject_0.RotateShape(double_0, unitPoint_0);
            });
        }

        private static void Smethod27(ref CloseShapeTool closeShapeTool_0, LineTool lineTool_1)
        {
            List<IDrawObject> list_ = closeShapeTool_0.CloseShapeParam.DrawingObjects;
            Smethod26(ref list_, lineTool_1);
            closeShapeTool_0.CloseShapeParam.DrawingObjects = list_;
        }

        public static void GetMirroredShape(ref CAMShapeTool camshapeTool1, LineTool lineTool1)
        {
            ArgumentNullException.ThrowIfNull(camshapeTool1);
            CloseShapeTool closeShapeTool_ = camshapeTool1.CAMShapeParam.RequireClosedShapeOuterLayer();
            ArgumentNullException.ThrowIfNull(lineTool1);
            Smethod27(ref closeShapeTool_, (LineTool)lineTool1.Clone());
            camshapeTool1.CAMShapeParam.ClosedShapeOuterLayer = closeShapeTool_;
            for (int i = 0; i < camshapeTool1.CAMShapeParam.ClosedShapeInnerObjects.Count; i++)
            {
                CloseShapeTool closeShapeTool_2 = camshapeTool1.CAMShapeParam.ClosedShapeInnerObjects[i];
                Smethod27(ref closeShapeTool_2, (LineTool)lineTool1.Clone());
                camshapeTool1.CAMShapeParam.ClosedShapeInnerObjects[i] = closeShapeTool_2;
            }
            for (int j = 0; j < camshapeTool1.CAMShapeParam.MarkingShapes.Count; j++)
            {
                CloseShapeTool closeShapeTool_3 = camshapeTool1.CAMShapeParam.MarkingShapes[j];
                Smethod27(ref closeShapeTool_3, (LineTool)lineTool1.Clone());
                camshapeTool1.CAMShapeParam.MarkingShapes[j] = closeShapeTool_3;
            }
            for (int k = 0; k < camshapeTool1.CAMShapeParam.OpenShapes.Count; k++)
            {
                CloseShapeTool closeShapeTool_4 = camshapeTool1.CAMShapeParam.OpenShapes[k];
                Smethod27(ref closeShapeTool_4, (LineTool)lineTool1.Clone());
                camshapeTool1.CAMShapeParam.OpenShapes[k] = closeShapeTool_4;
            }
            List<IDrawObject> list_ = [.. camshapeTool1.CAMShapeParam.CommonCutObjects];
            Smethod26(ref list_, (LineTool)lineTool1.Clone());
        }

        private static double Smethod29(Edge edge_0, Edge edge_1)
        {
            double num = LineHelper.LineAngle(edge_0.EndPoint, edge_0.StartPoint);
            double num2 = edge_0.EndPoint.IsEqual(edge_1.StartPoint) ? LineHelper.LineAngle(edge_1.StartPoint, edge_1.EndPoint) : LineHelper.LineAngle(edge_1.EndPoint, edge_1.StartPoint);
            return (360.0 + (num2 - num)) % 360.0;
        }

        private static bool Smethod32(RectangleF rectangleF_2, RectangleF rectangleF_3, int int_6)
        {
            return rectangleF_3.X.LessThanInPrecision(rectangleF_2.X + rectangleF_2.Width, int_6) && rectangleF_2.X.LessThanInPrecision(rectangleF_3.X + rectangleF_3.Width, int_6) && rectangleF_3.Y.LessThanInPrecision(rectangleF_2.Y + rectangleF_2.Height, int_6) && rectangleF_2.Y.LessThanInPrecision(rectangleF_3.Y + rectangleF_3.Height, int_6);
        }

        private static List<LineTool> Smethod34(PolyLineTool polyLineTool_0)
        {
            List<UnitPoint> polylinePoints = polyLineTool_0.PolyLineParam.PolylinePoints;
            List<LineTool> list = [];
            for (int i = 0; i < polylinePoints.Count - 1; i++)
            {
                list.Add(LineTool.GetLine(new LineParameter(polylinePoints[i], polylinePoints[i + 1])));
            }
            return list;
        }

        private static List<IDrawObject> Smethod35(IEnumerable<IDrawObject> ienumerable_0)
        {
            List<IDrawObject> list = [];
            foreach (IDrawObject item in ienumerable_0)
            {
                if (item is PolyLineTool polyline)
                {
                    list.AddRange(Smethod34(polyline));
                }
                else
                {
                    list.Add(item);
                }
            }
            return list;
        }

        private static RectangleF Smethod37(RectangleF rectangleF_2, RectangleF rectangleF_3)
        {
            UnitPoint unitPoint_ = new(rectangleF_3.Left, rectangleF_3.Top);
            UnitPoint unitPoint_2 = new(rectangleF_3.Left, rectangleF_3.Bottom);
            UnitPoint unitPoint_3 = new(rectangleF_3.Right, rectangleF_3.Top);
            UnitPoint unitPoint_4 = new(rectangleF_3.Right, rectangleF_3.Bottom);
            unitPoint_ = Smethod38(rectangleF_2, unitPoint_);
            unitPoint_2 = Smethod38(rectangleF_2, unitPoint_2);
            unitPoint_3 = Smethod38(rectangleF_2, unitPoint_3);
            _ = Smethod38(rectangleF_2, unitPoint_4);
            rectangleF_3.Location = new PointF(unitPoint_.XWhole, unitPoint_.YWhole);
            rectangleF_3.Width = unitPoint_3.XWhole - unitPoint_.XWhole;
            rectangleF_3.Height = unitPoint_2.YWhole - unitPoint_.YWhole;
            return rectangleF_3;
        }

        private static UnitPoint Smethod38(RectangleF rectangleF_2, UnitPoint unitPoint_2)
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

        private static CAMShapeTool Smethod39(CAMShapeTool camshapeTool_1, int int_6)
        {
            Smethod40(camshapeTool_1.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects, int_6);
            camshapeTool_1.CAMShapeParam.RequireClosedShapeOuterLayer().ForceUpdate();
            camshapeTool_1.CAMShapeParam.ClosedShapeInnerObjects.ForEach(closeShapeTool_0 =>
            {
                Smethod40(closeShapeTool_0.CloseShapeParam.DrawingObjects, int_6);
                closeShapeTool_0.ForceUpdate();
            });
            Smethod40(camshapeTool_1.CAMShapeParam.CommonCutObjects, int_6);
            return camshapeTool_1;
        }

        private static void Smethod40(List<IDrawObject> list_0, int int_6)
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
