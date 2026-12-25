using SteelsFab.CadCam.CAD.Canvases;
using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Nesting;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using System.Diagnostics;
using SteelsFab.Data;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using SteelsFab.CadCam.CAM.Lead;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using MessageBoxIcon = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAM.Commands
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

        public CommonEnums.ManualCommonCutType ManualCommonCutType { get; set; }

        public CommonEnums.ManualCommonCutLevel ManualCommonCutLevel { get; set; }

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
                StartFromSelection();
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
                            PrepareBaseShape();
                            bool_3 = true;
                        }
                        else
                        {
                            ApplyCommonCut();
                        }
                    }
                    break;
                case CommandEnums.CommandSenderType.MouseUp:
                    HandleSelectionStep();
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
            camshapeTool1 = ReloadShape(camshapeTool1);
            if (camshapeTool1 == null)
            {
                return null;
            }
            camshapeTool1 = CommonCutGeometry.RoundOutline((CAMShapeTool)camshapeTool1.Clone(), 3);
            camshapeTool1.DrawingFillColor = shapesMatrix.DrawingFillColor;
            CloseShapeTool closedShapeOuterLayer = camshapeTool1.CAMShapeParam.RequireClosedShapeOuterLayer();
            List<LineTool> source = [.. closedShapeOuterLayer.CloseShapeParam.DrawingObjects.OfType<LineTool>()];
            source = [.. source.OrderByDescending(line => line.LineParam.Length)];
            for (int num = 0; num < source.Count; num++)
            {
                try
                {
                    CAMShapeTool camShape = (CAMShapeTool)camshapeTool1.Clone();
                    shapesMatrix = new ShapesMatrix
                    {
                        DrawingFillColor = camShape.DrawingFillColor
                    };
                    NormalCommonCut normalCommonCut = new()
                    {
                        ModifiedShape = (CAMShapeTool)camshapeTool1.Clone(),
                        OriginalShape = (CAMShapeTool)camshapeTool1.Clone()
                    };
                    NormalCommonCut normalCommonCut2 = normalCommonCut;
                    shapesMatrix.AddShapesMatrixEntry(camshapeTool1.CAMShapeParam.RequireClosedShapeOuterLayer().CenterOfGravityPoint, [], camshapeTool1.CAMShapeParam.RequireClosedShapeOuterLayer(), camshapeTool1, normalCommonCut2);
                    LineTool lineTool = source[num];
                    LineTool refLine = (LineTool)lineTool.Clone();
                    refLine.Id = lineTool.Id;
                    GetMirroredShape(ref camShape, refLine);
                    CloseShapeTool? closeShape = CloseShapeTool.GetClosedShape(camShape.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects, configuration.ToleranceValue, bool0: false, bool1: false).FirstOrDefault();
                    if (closeShape == null)
                    {
                        continue;
                    }
                    camShape.CAMShapeParam.ClosedShapeOuterLayer = closeShape;
                    HashSet<string> hashSet_0 = [];
                    List<CloseShapeTool> list = [closedShapeOuterLayer];
                    if (!CollidesWithContours(list, closeShape, ref hashSet_0))
                    {
                        continue;
                    }
                    List<string> sameLineIds = [];
                    if (hashSet_0.Count > 1)
                    {
                        sameLineIds.AddRange(hashSet_0);
                        int num2 = 0;
                        foreach (IDrawObject item in sameLineIds.SelectMany(string_0 => closeShape.CloseShapeParam.DrawingObjects.Where(idrawObject_0 => idrawObject_0.Id.Equals(string_0, StringComparison.Ordinal))))
                        {
                            LineTool otherLine = (LineTool)item;
                            UnitPoint unitPoint = otherLine.LineParam.StartPoint;
                            UnitPoint otherUnitPoint = otherLine.LineParam.EndPoint;
                            Dictionary<ShapesMatrixEntry, List<Edge>> source2 = shapesMatrix.ShapesMatrixEntries.ToDictionary(shapesMatrixEntry_0 => shapesMatrixEntry_0, shapesMatrixEntry_0 => shapesMatrixEntry_0.AllEdges.Where(edge_0 =>
                            {
                                return (edge_0.StartPoint.IsEqual(unitPoint) && edge_0.EndPoint.IsEqual(otherUnitPoint)) || (edge_0.StartPoint.IsEqual(otherUnitPoint) && edge_0.EndPoint.IsEqual(unitPoint));
                            }).ToList());
                            using IEnumerator<KeyValuePair<ShapesMatrixEntry, List<Edge>>> enumerator = source2.Where(keyValuePair2 => keyValuePair2.Value.Count > 0).GetEnumerator();
                            while (enumerator.MoveNext())
                            {
                                Action<Edge>? action = null;
                                KeyValuePair<ShapesMatrixEntry, List<Edge>> current = enumerator.Current;
                                KeyValuePair<ShapesMatrixEntry, List<Edge>> keyValuePair = current;
                                List<Edge> value = keyValuePair.Value;
                                action = edge_0 =>
                                {
                                    KeyValuePair<ShapesMatrixEntry, List<Edge>> keyValuePair2 = current;
                                    keyValuePair2.Key.AddCommonDrawObjId(edge_0.DrawObject.Id);
                                    edge_0.IsAdded = true;
                                };
                                value.ForEach(action);
                                num2++;
                            }
                        }
                        if (num2 < sameLineIds.Count)
                        {
                            continue;
                        }
                    }
                    else
                    {
                        if (hashSet_0.Count > 0)
                        {
                            int index = closeShape.CloseShapeParam.DrawingObjects.FindIndex(idrawObject_0 => idrawObject_0.Id.Equals(hashSet_0.First(), StringComparison.Ordinal));
                            if (index > -1)
                            {
                                sameLineIds.Add(closeShape.CloseShapeParam.DrawingObjects[index].Id);
                            }
                        }
                        shapesMatrix.ShapesMatrixEntries.Last().AddCommonDrawObjId(lineTool.Id);
                    }

                    MirroredCommonCut commonCutType_ = new()
                    {
                        ModifiedShape = (CAMShapeTool)camShape.Clone(),
                        OriginalShape = (CAMShapeTool)camshapeTool1.Clone(),
                        RefLine = refLine,
                        Parent = normalCommonCut2
                    };
                    shapesMatrix.AddShapesMatrixEntry(closeShape.CenterOfGravityPoint, sameLineIds, closeShape, camShape, commonCutType_, [.. hashSet_0]);
                    MarkAddedEdges(shapesMatrix);
                    if (shapesMatrix.OuterCloseshape != null)
                    {
                        CollectAvailableObjects(shapesMatrix);
                        BuildCommonCutObjects(shapesMatrix);
                        CAMShapeTool? cAMShapeTool = CreateCombinedShape(shapesMatrix);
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

        private void HandleSelectionStep()
        {
            CommandEnums.CommandStatus status = CurrentOperationStatus;
            if (status == CommandEnums.CommandStatus.CommonCutEdgeSelected)
            {
                if (bool_3)
                {
                    CommitPreview();
                }
                CurrentOperationStatus = CommandEnums.CommandStatus.None;
                return;
            }

            if (status != CommandEnums.CommandStatus.CommonCutEdgeSelect || CurrentCanvas is not CamCanvas canvas)
            {
                return;
            }

            IDrawObject drawObject = CurrentCanvas.DataModel.SelectedObjects.ToList().First();
            if (HasCuttableLines(drawObject as CAMShapeTool, canvas))
            {
                CurrentOperationStatus = CommandEnums.CommandStatus.CommonCutEdgeSelected;
                if (!bool_3)
                {
                    PrepareBaseShape();
                    bool_3 = true;
                }
            }
        }

        private bool HasCuttableLines(CAMShapeTool? camShape, CamCanvas camCanvas)
        {
            if (camShape == null)
            {
                return false;
            }
            LineTool[] array = [.. camShape.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.OfType<LineTool>()];
            int num = 0;
            while (true)
            {
                if (num < array.Length)
                {
                    LineTool lineTool = array[num];
                    if (lineTool != null && lineTool.PointInObject(camCanvas, MousePoint))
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

        private void StartFromSelection()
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

        private void PrepareBaseShape()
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
                cAMShapeTool = ReloadShape(cAMShapeTool);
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
            _ = HasCuttableLines(BaseShape, wPFCamCanvas);
            BaseShape = CommonCutGeometry.RoundOutline((CAMShapeTool)BaseShape.Clone(), 3);
            CAMShapeTool? camShape = list.First() as CAMShapeTool;
            string? string_ = Convert.ToString((camShape ?? throw new UnreachableException("camshapeTool_0 has no value.")).Data, CultureInfo.CurrentCulture);
            IPartInfo? partInfoFromData = PartPanelHelper.GetPartInfoFromData(string_, wPFCamCanvas);
            if (partInfoFromData != null)
            {
                partInfoFromData.UpdateNestedPartQuantity(-1, wPFCamCanvas.CurrentSheetReplicateCount);
                int_4 = PartPanelHelper.GetRemainingShapeCount(partInfoFromData, wPFCamCanvas.CurrentSheetReplicateCount);
                wPFCamCanvas.ToolPath.RemoveAll(leadPoint => leadPoint.CamShape != null && leadPoint.RequireCamShape().UniqueID == camShape.UniqueID);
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
                    double_4 = CommonCutGeometry.DistanceAcrossParallelLines(cAMShapeTool2.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.OfType<LineTool>(), lineTool, horizontal: true);
                    double_5 = CommonCutGeometry.DistanceAcrossParallelLines(cAMShapeTool2.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.OfType<LineTool>(), lineTool, horizontal: false);
                }
            }
        }

        private void ApplyCommonCut()
        {
            try
            {
                if (BuildPreview(Matrix) && Matrix.ShapesMatrixEntries.Count > 0)
                {
                    ResetAndBuildObjects(Matrix);
                    CurrentCanvas.DataModel.BackgroundLayer.DeleteAll();
                    Matrix.AllCamShapes.ForEach(camShape =>
                    {
                        CurrentCanvas.DataModel.AddObject(CurrentCanvas.DataModel.BackgroundLayer, camShape.Clone());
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

        private void CommitPreview()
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
                    foreach (Edge edge in Matrix.ShapesMatrixEntries.SelectMany(shapesMatrixEntry => shapesMatrixEntry.AllEdges))
                    {
                        edge.IsAdded = false;
                    }
                    MarkAddedEdges(Matrix);
                    if (Matrix.OuterCloseshape == null)
                    {
                        CurrentCanvas.DataModel.BackgroundLayer.DeleteAll();
                        Matrix.ShapesMatrixEntries.Clear();
                        CurrentCanvas.DataModel.AddObject(CurrentCanvas.DataModel.BackgroundLayer, BaseShape);
                        return;
                    }
                    CollectAvailableObjects(Matrix);
                    BuildCommonCutObjects(Matrix);
                }
                CAMShapeTool? cAMShapeTool = CreateCombinedShape(Matrix);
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
                for (int index = 0; index < num2 * num; index++)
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
                    wPFCamCanvas.DataModel.ActiveDrawingObjects.ForEach(drawObject =>
                    {
                        drawObject.IsSelected = false;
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
            CurrentCanvas.SetCommand(new NoneCommand());
        }

        private bool UpdatePreviewArea()
        {
            UnitPoint unitPoint_ = CommonCutGeometry.ClampInside(rectangleF_1, MousePoint);
            RectangleF rectangleF_ = CommonCutGeometry.GridAreaTowards(BaseShape, unitPoint_);
            if (!rectangleF_.Equals(rectangleF_0))
            {
                if (!rectangleF_1.ContainsIn4Precision(rectangleF_))
                {
                    rectangleF_ = CommonCutGeometry.ClampInside(rectangleF_1, rectangleF_);
                }
                rectangleF_0 = rectangleF_;
                return true;
            }
            return false;
        }

        private bool BuildPreview(ShapesMatrix shapesMatrix)
        {
            return ManualCommonCutLevel switch
            {
                CommonEnums.ManualCommonCutLevel.MultipleLines => BuildMultipleLinesPreview(shapesMatrix),
                CommonEnums.ManualCommonCutLevel.SingleLine => BuildSingleLinePreview(shapesMatrix),
                _ => false,
            };
        }

        private void ResetAndBuildObjects(ShapesMatrix shapesMatrix)
        {
            foreach (Edge item in shapesMatrix.ShapesMatrixEntries.SelectMany(shapesMatrixEntry => shapesMatrixEntry.AllEdges))
            {
                item.IsAdded = false;
            }
            MarkAddedEdges(shapesMatrix);
            if (shapesMatrix.OuterCloseshape == null)
            {
                if (ManualCommonCutLevel == CommonEnums.ManualCommonCutLevel.SingleLine)
                {
                    _ = shapesMatrix.ShapesMatrixEntries.Remove(shapesMatrix.ShapesMatrixEntries.Last());
                }
                else
                {
                    shapesMatrix.ShapesMatrixEntries.RemoveRange(1, shapesMatrix.ShapesMatrixEntries.Count - 1);
                }
            }
        }

        private bool BuildMultipleLinesPreview(ShapesMatrix shapesMatrix)
        {
            if (!UpdatePreviewArea())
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
            CAMShapeTool associatedCamShape = shapesMatrix.ShapesMatrixEntries.First().AssociatedCamShape;
            bool bool_ = associatedCamShape.CAMShapeParam.CommonCutObjects.Count > 0;
            RectangleF rectangleF_ = rectangleF_0;
            rectangleF_.Inflate(1.0, 1.0);
            ExtendMultipleLines(shapesMatrix.ShapesMatrixEntries.First().CommonCutType, rectangleF_, shapesMatrix, bool_);
            return true;
        }

        private void ExtendMultipleLines(CommonCutType parent, RectangleF rectangleF, ShapesMatrix shapesMatrix, bool bool_6)
        {
            CAMShapeTool modifiedShape = parent.RequireModifiedShape();
            _ = modifiedShape.CenterOfGravityPoint;
            List<CommonCutType> list = [];
            Configuration configurationSettings = CurrentCanvas.ConfigurationSettings;
            List<IDrawObject> drawObjects = [.. modifiedShape.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.Where(idrawObject_0 => idrawObject_0.ObjectType == CommonEnums.EShape.Line)];
            IDrawObject item = drawObjects[int_5];
            drawObjects = [.. drawObjects.OrderByDescending(idrawObject_0 => ((LineParameter)idrawObject_0.ShapeParam).Length)];
            int itemIndex = drawObjects.IndexOf(item);
            List<int> list3 = [];
            if (itemIndex != -1)
            {
                list3.Add(itemIndex);
                list3.AddRange(from num in Enumerable.Range(0, drawObjects.Count)
                               where num != itemIndex
                               select num);
            }
            else
            {
                list3.AddRange(Enumerable.Range(0, drawObjects.Count));
            }
            List<IDrawObject> list_ = CommonCutGeometry.StartAtLeftmostLine(modifiedShape.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects);
            foreach (int item2 in list3)
            {
                IDrawObject drawObject = drawObjects[item2];
                foreach (CommonCutType commonCutType in CreateCommonCutCandidates(modifiedShape, drawObject as LineTool ?? throw new UnreachableException("drawObject has no value.")))
                {
                    CAMShapeTool? modifiedShape2 = commonCutType.RequireModifiedShape();
                    CloseShapeTool? closeShapeTool = CloseShapeTool.GetClosedShape(modifiedShape2.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects, configurationSettings.ToleranceValue, bool0: false, bool1: false).FirstOrDefault();
                    if (closeShapeTool == null)
                    {
                        continue;
                    }
                    modifiedShape2.CAMShapeParam.ClosedShapeOuterLayer = closeShapeTool;
                    if (!rectangleF.ContainsIn4Precision(closeShapeTool.BoundingBox))
                    {
                        continue;
                    }
                    if (shapesMatrix.ShapesMatrixEntries.Count >= int_4)
                    {
                        break;
                    }
                    if ((!shapesMatrix.CheckIsAllotedCenterPoint(closeShapeTool.CenterOfGravityPoint) || !shapesMatrix.CheckIsAllotedLocation(new UnitPoint(closeShapeTool.CurrentLocation.Location))) && (ManualCommonCutType == CommonEnums.ManualCommonCutType.MovementFirst || !shapesMatrix.IsIntersectWithEntries(closeShapeTool)))
                    {
                        HashSet<string> hashSet_ = [];
                        bool bool_7 = ManualCommonCutType != CommonEnums.ManualCommonCutType.MovementFirst;
                        HashSet<string> commonIds = [];
                        List<string> sameLineIds = [];
                        modifiedShape2 = (CAMShapeTool)modifiedShape2.Clone();
                        if (CommonCutCollision.TrySplitSharedEdges(shapesMatrix.ShapesMatrixEntries, closeShapeTool, hashSet_, commonIds, out sameLineIds, bool_7, bool_6))
                        {
                            list.Add(commonCutType);
                            commonCutType.Parent = parent;
                            shapesMatrix.AddShapesMatrixEntry(closeShapeTool.CenterOfGravityPoint, sameLineIds, closeShapeTool, modifiedShape2, commonCutType, [.. hashSet_.Union(commonIds)]);
                            break;
                        }
                    }
                }
            }
            list.Reverse();
            foreach (CommonCutType otherParent in list)
            {
                if (shapesMatrix.ShapesMatrixEntries.Count < int_4)
                {
                    ExtendMultipleLines(otherParent, rectangleF, shapesMatrix, bool_6);
                    continue;
                }
                break;
            }
        }

        private bool BuildSingleLinePreview(ShapesMatrix shapesMatrix)
        {
            if (shapesMatrix.ShapesMatrixEntries.Count > 0)
            {
                int num = shapesMatrix.ShapesMatrixEntries.FindIndex(shapesMatrixEntry => shapesMatrixEntry.AssociatedCloseShape.IsPointInside(MousePoint));
                if (num != -1)
                {
                    int num2 = shapesMatrix.ShapesMatrixEntries.Count - (num + 1);
                    if (num2 > 0)
                    {
                        shapesMatrix.ShapesMatrixEntries.RemoveRange(num + 1, num2);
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
            CAMShapeTool associatedCamShape = shapesMatrix.ShapesMatrixEntries.Last().AssociatedCamShape;
            bool bool_ = associatedCamShape.CAMShapeParam.CommonCutObjects.Count > 0;
            RectangleF rectangleF_ = rectangleF_0;
            rectangleF_.Inflate(1.0, 1.0);
            ExtendSingleLine(shapesMatrix.ShapesMatrixEntries.Last().CommonCutType, shapesMatrix, bool_);
            return true;
        }

        private void ExtendSingleLine(CommonCutType parent, ShapesMatrix shapesMatrix, bool bool_6)
        {
            CAMShapeTool camShape = parent.RequireModifiedShape();
            UnitPoint centerOfGravityPoint = camShape.CenterOfGravityPoint;
            List<CommonCutType> list = [];
            Configuration configurationSettings = CurrentCanvas.ConfigurationSettings;
            IEnumerable<LineTool> source = camShape.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.OfType<LineTool>();
            LightLineParameter travLightLine = LightLineParameter.NewLine(new LineParameter(centerOfGravityPoint, MousePoint));
            source = [.. source.Where(line =>
            {
                LightLineParameter lightLineParameter_ = LightLineParameter.NewLine(line.LineParam);
                return CommonCutCollision.LineLine(lightLineParameter_, travLightLine, camShape.CAMShapeParam.RequireClosedShapeOuterLayer()) == IntersectionDetectionHelper.IntersectionResult.Intersection;
            })];
            List<IDrawObject> list_ = CommonCutGeometry.StartAtLeftmostLine(camShape.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects);
            foreach (LineTool item in source)
            {
                foreach (CommonCutType commonCutType in CreateCommonCutCandidates(camShape, item))
                {
                    CAMShapeTool? modifiedShape = commonCutType.RequireModifiedShape();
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
                    if (shapesMatrix.ShapesMatrixEntries.Count >= int_4)
                    {
                        break;
                    }
                    if ((!shapesMatrix.CheckIsAllotedCenterPoint(closeShapeTool.CenterOfGravityPoint) || !shapesMatrix.CheckIsAllotedLocation(new UnitPoint(closeShapeTool.CurrentLocation.Location))) && (ManualCommonCutType == CommonEnums.ManualCommonCutType.MovementFirst || !shapesMatrix.IsIntersectWithEntries(closeShapeTool)))
                    {
                        HashSet<string> hashSet_ = [];
                        bool bool_7 = ManualCommonCutType != CommonEnums.ManualCommonCutType.MovementFirst;
                        HashSet<string> commonIds = [];
                        List<string> sameLineIds = [];
                        modifiedShape = (CAMShapeTool)modifiedShape.Clone();
                        if (CommonCutCollision.TrySplitSharedEdges(shapesMatrix.ShapesMatrixEntries, closeShapeTool, hashSet_, commonIds, out sameLineIds, bool_7, bool_6))
                        {
                            list.Add(commonCutType);
                            commonCutType.Parent = parent;
                            shapesMatrix.AddShapesMatrixEntry(closeShapeTool.CenterOfGravityPoint, sameLineIds, closeShapeTool, modifiedShape, commonCutType, [.. hashSet_.Union(commonIds)]);
                            break;
                        }
                    }
                }
            }
        }

        private List<CommonCutType> CreateCommonCutCandidates(CAMShapeTool camShape, LineTool line)
        {
            return ManualCommonCutType switch
            {
                CommonEnums.ManualCommonCutType.MirrorFirst => MirrorFirstCandidates(camShape, line),
                CommonEnums.ManualCommonCutType.RotationFirst => RotationFirstCandidates(camShape, line),
                CommonEnums.ManualCommonCutType.MovementFirst => MovementFirstCandidates(camShape, line),
                _ => MirrorFirstCandidates(camShape, line),
            };
        }

        private List<CommonCutType> MirrorFirstCandidates(CAMShapeTool camShape, LineTool line)
        {
            List<CommonCutType> list = [];
            CAMShapeTool? otherCamShape = (CAMShapeTool)camShape.Clone();
            LineTool lineTool = (LineTool)line.Clone();
            lineTool.Id = line.Id;
            GetMirroredShape(ref otherCamShape, lineTool);
            otherCamShape.CAMShapeParam.ClosedShapeInnerObjects.ForEach(closeShape =>
            {
                closeShape.ForceUpdate();
            });
            if (otherCamShape != null)
            {
                list.Add(new MirroredCommonCut
                {
                    RefLine = lineTool,
                    ModifiedShape = (CAMShapeTool)otherCamShape.Clone(),
                    OriginalShape = (CAMShapeTool)camShape.Clone()
                });
            }
            otherCamShape = (CAMShapeTool)camShape.Clone();
            lineTool = (LineTool)line.Clone();
            if (!bool_5 || !bool_4)
            {
                lineTool.Id = line.Id;
                otherCamShape = FindShapeAcrossLine(otherCamShape, lineTool);
                if (otherCamShape != null)
                {
                    bool flag = true;
                    if (list.Count > 0)
                    {
                        CloseShapeTool closedShapeOuterLayer = list.First().RequireModifiedShape().CAMShapeParam.RequireClosedShapeOuterLayer();
                        CloseShapeTool closedShapeOuterLayer2 = otherCamShape.CAMShapeParam.RequireClosedShapeOuterLayer();
                        UnitPoint unitPoint = new(closedShapeOuterLayer2.CurrentLocation.Location);
                        UnitPoint otherUnitPoint = new(closedShapeOuterLayer.CurrentLocation.Location);
                        if (unitPoint.IsConnected(otherUnitPoint, 0.001))
                        {
                            closedShapeOuterLayer2.SetCenterOfGravity();
                            closedShapeOuterLayer.SetCenterOfGravity();
                            UnitPoint thirdUnitPoint = new UnitPoint(0.0, 0.0) - closedShapeOuterLayer2.CenterOfGravityPoint;
                            UnitPoint centerOfGravityPoint = closedShapeOuterLayer.CenterOfGravityPoint;
                            if (thirdUnitPoint.EqualsInPrecision(centerOfGravityPoint, 0.1))
                            {
                                flag = false;
                            }
                        }
                    }
                    if (flag)
                    {
                        list.Add(new RotatedCommonCut
                        {
                            RefPoint = camShape.CenterOfGravityPoint,
                            Angle = 180.0,
                            ModifiedShape = (CAMShapeTool)otherCamShape.Clone(),
                            OriginalShape = (CAMShapeTool)camShape.Clone()
                        });
                    }
                }
            }
            return list;
        }

        private List<CommonCutType> RotationFirstCandidates(CAMShapeTool camShape, LineTool line)
        {
            List<CommonCutType> list = [];
            CAMShapeTool? otherCamShape = (CAMShapeTool)camShape.Clone();
            LineTool lineTool = (LineTool)line.Clone();
            if (!bool_5 || !bool_4)
            {
                lineTool.Id = line.Id;
                otherCamShape = FindShapeAcrossLine(otherCamShape, lineTool);
                if (otherCamShape != null)
                {
                    list.Add(new RotatedCommonCut
                    {
                        RefPoint = camShape.CenterOfGravityPoint,
                        Angle = 180.0,
                        ModifiedShape = (CAMShapeTool)otherCamShape.Clone(),
                        OriginalShape = (CAMShapeTool)camShape.Clone()
                    });
                }
            }
            otherCamShape = (CAMShapeTool)camShape.Clone();
            lineTool = (LineTool)line.Clone();
            lineTool.Id = line.Id;
            GetMirroredShape(ref otherCamShape, lineTool);
            if (otherCamShape != null)
            {
                if (list.Count > 0)
                {
                    CloseShapeTool closedShapeOuterLayer = list.First().RequireModifiedShape().CAMShapeParam.RequireClosedShapeOuterLayer();
                    CloseShapeTool closedShapeOuterLayer2 = otherCamShape.CAMShapeParam.RequireClosedShapeOuterLayer();
                    UnitPoint unitPoint = new(closedShapeOuterLayer.CurrentLocation.Location);
                    UnitPoint otherUnitPoint = new(closedShapeOuterLayer2.CurrentLocation.Location);
                    if (unitPoint.IsConnected(otherUnitPoint, 0.001))
                    {
                        closedShapeOuterLayer.SetCenterOfGravity();
                        closedShapeOuterLayer2.SetCenterOfGravity();
                        UnitPoint thirdUnitPoint = new UnitPoint(0.0, 0.0) - closedShapeOuterLayer.CenterOfGravityPoint;
                        UnitPoint centerOfGravityPoint = closedShapeOuterLayer2.CenterOfGravityPoint;
                        if (thirdUnitPoint.EqualsInPrecision(centerOfGravityPoint, 0.1))
                        {
                            list.Clear();
                        }
                    }
                }
                list.Add(new MirroredCommonCut
                {
                    RefLine = lineTool,
                    ModifiedShape = (CAMShapeTool)otherCamShape.Clone(),
                    OriginalShape = (CAMShapeTool)camShape.Clone()
                });
            }
            return list;
        }

        private static List<CommonCutType> MovementFirstCandidates(CAMShapeTool camShape, LineTool line)
        {
            List<CommonCutType> list = [];
            CAMShapeTool? otherCamShape = (CAMShapeTool)camShape.Clone();
            LineTool lineTool = (LineTool)line.Clone();
            lineTool.Id = line.Id;
            otherCamShape = MoveAlongLine(otherCamShape, lineTool);
            if (otherCamShape != null)
            {
                list.Add(new NormalCommonCut
                {
                    ModifiedShape = (CAMShapeTool)otherCamShape.Clone(),
                    OriginalShape = (CAMShapeTool)camShape.Clone()
                });
            }
            _ = LineHelper.LineMidpointWhole(line.LineParam.StartPoint, line.LineParam.EndPoint);
            CAMShapeTool thirdCamShape = (CAMShapeTool)camShape.Clone();
            LineTool otherLine = (LineTool)line.Clone();
            otherLine.Id = line.Id;
            foreach (CAMShapeTool item in RotationVariants(thirdCamShape))
            {
                if (item != null)
                {
                    list.Insert(0, new NormalCommonCut
                    {
                        ModifiedShape = (CAMShapeTool)item.Clone(),
                        OriginalShape = (CAMShapeTool)camShape.Clone()
                    });
                }
            }
            return list;
        }

        internal static CAMShapeTool? FindShapeAcrossLine(CAMShapeTool camShape, LineTool lineTool_1)
        {
            CloseShapeTool closedShapeOuterLayer = camShape.CAMShapeParam.RequireClosedShapeOuterLayer();
            LineTool? lineTool = (from lineTool3 in closedShapeOuterLayer.CloseShapeParam.DrawingObjects.OfType<LineTool>()
                                  where lineTool3.LineParam.StartPoint.IsConnected(lineTool_1.LineParam.StartPoint) && lineTool3.LineParam.EndPoint.IsConnected(lineTool_1.LineParam.EndPoint)
                                  select lineTool3).FirstOrDefault();
            if (lineTool == null)
            {
                return null;
            }
            int index = closedShapeOuterLayer.CloseShapeParam.DrawingObjects.IndexOf(lineTool);
            CAMShapeTool cAMShapeTool = (CAMShapeTool)camShape.Clone();
            cAMShapeTool.RotateShape(180.0, camShape.CenterOfGravityPoint);
            LineTool? line = cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects[index] as LineTool;
            UnitPoint offSet = lineTool.LineParam.StartPoint - (line ?? throw new UnreachableException("lineTool2 has no value.")).LineParam.EndPoint;
            cAMShapeTool.Move(offSet);
            cAMShapeTool.UpdateMeasurementsAndLocation();
            cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.ForEach(drawObject =>
            {
                if (drawObject is LineTool)
                {
                    drawObject.ShapeParam.ChangeParameterOrder();
                }
            });
            return cAMShapeTool;
        }

        private static CAMShapeTool? MoveAlongLine(CAMShapeTool camShape, LineTool lineTool_1)
        {
            CloseShapeTool closedShapeOuterLayer = camShape.CAMShapeParam.RequireClosedShapeOuterLayer();
            List<IDrawObject> list = [.. closedShapeOuterLayer.CloseShapeParam.DrawingObjects];
            LineTool? lineTool = (from lineTool2 in closedShapeOuterLayer.CloseShapeParam.DrawingObjects.OfType<LineTool>()
                                  where lineTool2.LineParam.StartPoint.IsConnected(lineTool_1.LineParam.StartPoint) && lineTool2.LineParam.EndPoint.IsConnected(lineTool_1.LineParam.EndPoint)
                                  select lineTool2).FirstOrDefault();
            if (lineTool == null)
            {
                return null;
            }
            _ = list.Remove(lineTool);
            CAMShapeTool cAMShapeTool = (CAMShapeTool)camShape.Clone();
            int index = closedShapeOuterLayer.CloseShapeParam.DrawingObjects.IndexOf(lineTool);
            _ = cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects[index];
            CAMShapeTool otherCamShape = (CAMShapeTool)camShape.Clone();
            LineTool line = LineTool.GetLine(new LineParameter(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint));
            GetMirroredShape(ref otherCamShape, line);
            otherCamShape.UpdateMeasurementsAndLocation();
            if (CommonCutGeometry.Overlap(otherCamShape.BoundingBox, cAMShapeTool.BoundingBox, 3))
            {
                return null;
            }
            cAMShapeTool.MoveShape(otherCamShape.CurrentLocation.Location);
            cAMShapeTool.UpdateMeasurementsAndLocation();
            return cAMShapeTool;
        }

        private static List<CAMShapeTool> RotationVariants(CAMShapeTool camShape)
        {
            List<CAMShapeTool> list = [];
            RectangleF boundingBox = camShape.BoundingBox;
            boundingBox.Inflate(CommonConstants.DigitOneTolerance, CommonConstants.DigitOneTolerance);
            CAMShapeTool cAMShapeTool = (CAMShapeTool)camShape.Clone();
            cAMShapeTool.MoveShape(new UnitPoint(double_4, 0.0));
            cAMShapeTool.UpdateMeasurementsAndLocation();
            RectangleF boundingBox2 = cAMShapeTool.BoundingBox;
            boundingBox2.Inflate(CommonConstants.DigitOneTolerance, CommonConstants.DigitOneTolerance);
            if (CommonCutGeometry.Overlap(boundingBox2, boundingBox, 3))
            {
                list.Add(cAMShapeTool);
            }
            CAMShapeTool cAMShapeTool2 = (CAMShapeTool)camShape.Clone();
            cAMShapeTool2.MoveShape(new UnitPoint(0.0, double_5));
            cAMShapeTool2.UpdateMeasurementsAndLocation();
            RectangleF boundingBox3 = cAMShapeTool2.BoundingBox;
            boundingBox3.Inflate(CommonConstants.DigitOneTolerance, CommonConstants.DigitOneTolerance);
            if (CommonCutGeometry.Overlap(boundingBox3, boundingBox, 3))
            {
                list.Add(cAMShapeTool2);
            }
            return list;
        }

        private static void BuildCommonCutObjects(ShapesMatrix shapesMatrix)
        {
            shapesMatrix.CommonCutObjects = [];
            CloseShapeTool outerCloseshape = shapesMatrix.OuterCloseshape ?? throw new UnreachableException("OuterCloseshape has no value.");
            List<Edge> list = [];
            List<Edge> source = [.. shapesMatrix.ShapesMatrixEntries.SelectMany(shapesMatrixEntry => shapesMatrixEntry.CommonDrawObjs.Select(drawObject => new Edge(drawObject)))];
            CloseShapeTool[] boundaries = [.. shapesMatrix.Holes.Union([outerCloseshape]).Union(shapesMatrix.TempHoles)];
            CloseShapeTool[] holes = [.. shapesMatrix.Holes.Union(shapesMatrix.TempHoles)];
            int num = 0;
            do
            {
                list = [.. source.Where(edge => !edge.IsAdded)];
                if (list.Count == 0)
                {
                    break;
                }
                List<Edge> edges = [];
                Edge? otherEdge = (from edge in list
                                   where boundaries.Any(shape => shape.IsPointOn(edge.StartPoint, isAllPoints: true) || shape.IsPointOn(edge.EndPoint, isAllPoints: true))
                                   orderby edge.BoundingRectangle.Location.X, edge.BoundingRectangle.Location.Y
                                   select edge).FirstOrDefault();
                if (otherEdge == null)
                {
                    break;
                }
                if (!outerCloseshape.IsPointOn(otherEdge.EndPoint, isAllPoints: true)
                    && !outerCloseshape.IsPointOn(otherEdge.StartPoint, isAllPoints: true)
                    && !holes.Any(hole => hole.IsPointOn(otherEdge.EndPoint, isAllPoints: true) || hole.IsPointOn(otherEdge.StartPoint, isAllPoints: true)))
                {
                    otherEdge.IsAdded = true;
                    list = [.. source.Where(edge => !edge.IsAdded)];
                    continue;
                }
                if (outerCloseshape.IsPointOn(otherEdge.EndPoint, isAllPoints: true) && !outerCloseshape.IsPointOn(otherEdge.StartPoint, isAllPoints: true))
                {
                    otherEdge.DrawObject.ShapeParam.ChangeParameterOrder();
                }
                num = list.FindIndex(edge => edge.Id.Equals(otherEdge.Id, StringComparison.Ordinal));
                string id = list[num].Id;
                edges.Add(list[num]);
                list[num].IsAdded = true;
                int num2 = 0;
                bool flag = false;
                while (true)
                {
                    Edge firstEdge = edges[num2];
                    string string_0 = edges[num2].Id;
                    list = [.. source.Where(edge => !edge.IsAdded)];
                    List<Edge> otherEdges = [.. from edge in list.Select(edge =>
                    {
                            if (edge.Id.Equals(string_0, StringComparison.Ordinal))
                            {
                                return null;
                            }
                            if (edge.StartPoint.EqualsInPrecision(firstEdge.EndPoint, 0.01))
                            {
                                edge.StartPoint = firstEdge.EndPoint;
                                return edge;
                            }
                            if (edge.EndPoint.EqualsInPrecision(firstEdge.EndPoint, 0.01))
                            {
                                edge.SwapDirection();
                                edge.StartPoint = firstEdge.EndPoint;
                                return edge;
                            }
                            return null;
                        })
                                        where edge != null
                                        select edge];
                    if (otherEdges.Count == 0)
                    {
                        if (edges.Count > 1)
                        {
                            break;
                        }
                        if (!flag)
                        {
                            firstEdge.SwapDirection();
                            flag = !flag;
                            continue;
                        }
                        flag = !flag;
                        break;
                    }
                    Edge thirdEdge = otherEdges.Aggregate((edge, edge2) =>
                    {
                        double num4 = AngleBetweenEdges(firstEdge, edge);
                        double num5 = AngleBetweenEdges(firstEdge, edge2);
                        double num6 = LineHelper.LineAngle(firstEdge.StartPoint, firstEdge.EndPoint);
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
                    if (thirdEdge.Id.Equals(id, StringComparison.Ordinal))
                    {
                        break;
                    }
                    int num3 = Enumerable.Count(edges, edge => edge.Id.Equals(thirdEdge.Id, StringComparison.Ordinal));
                    if (num3 > 0)
                    {
                        break;
                    }
                    thirdEdge.IsAdded = true;
                    edges.Add(thirdEdge);
                    num2++;
                }
                List<IDrawObject> list_ = [.. edges.Select(edge => edge.DrawObject)];
                PolyLineTool polyLine = PolyLineTool.GetPolyLine([.. ShapeHelper.GetShapePoints(list_)]);
                UnitPoint[] points = polyLine.PolyLineParam.Points;
                if (points.Length > 0 && boundaries.Any(shape => shape.IsPointOn(points[0], isAllPoints: true))
                    && boundaries.Any(shape => shape.IsPointOn(points[^1], isAllPoints: true)))
                {
                    if (shapesMatrix.CommonCutObjects.Count > 0)
                    {
                        UnitPoint unitPoint = shapesMatrix.CommonCutObjects.Last().ShapeParam.Points.Last();
                        UnitPoint firstUnitPoint = polyLine.ShapeParam.Points.First();
                        UnitPoint otherFirstUnitPoint = polyLine.ShapeParam.Points.Last();
                        if (PointHelper.Distance(firstUnitPoint, unitPoint) > PointHelper.Distance(otherFirstUnitPoint, unitPoint))
                        {
                            polyLine.ShapeParam.ChangeParameterOrder();
                        }
                    }
                    shapesMatrix.CommonCutObjects.Add(polyLine);
                    list = [.. source.Where(edge => !edge.IsAdded)];
                }
                else
                {
                    edges.Take(edges.Count - 1).ToList().ForEach(edge =>
                    {
                        edge.IsAdded = false;
                    });
                }
            }
            while (list.Count > 0);
        }

        private static void CollectAvailableObjects(ShapesMatrix shapesMatrix)
        {
            List<Edge> source = [.. shapesMatrix.ShapesMatrixEntries.SelectMany(shapesMatrixEntry_0 => shapesMatrixEntry_0.AvailableEdges)];
            List<IDrawObject> list_ = [.. source.Select(edge => edge.DrawObject)];
            List<CloseShapeTool> closedShape = CloseShapeTool.GetClosedShape(list_, CommonConstants.MeetTolerance, bool0: false, bool1: false, bool2: false);
            closedShape = [.. closedShape.Where(closeShape => closeShape.CloseShapeParam.DrawingObjects.Count > 1)];
            shapesMatrix.Holes = closedShape;
            if (shapesMatrix.ShapesMatrixEntries[0].AssociatedCamShape.CAMShapeParam.CommonCutObjects.Count > 0)
            {
                IEnumerable<CloseShapeTool> collection = shapesMatrix.ShapesMatrixEntries.SelectMany(shapesMatrixEntry_0 => shapesMatrixEntry_0.AssociatedCamShape.CAMShapeParam.ClosedShapeInnerObjects);
                shapesMatrix.TempHoles.AddRange(collection);
            }
        }

        private static void MarkAddedEdges(ShapesMatrix shapesMatrix)
        {
            List<Edge> list = [.. shapesMatrix.ShapesMatrixEntries.SelectMany(shapesMatrixEntry => shapesMatrixEntry.AvailableEdges)];
            if (list.Count == 0)
            {
                return;
            }
            List<Edge> edges = [];
            Edge otherEdge = (from edge in list
                              orderby edge.BoundingRectangle.Location.X, edge.BoundingRectangle.Location.Y
                              select edge).First();
            double num = LineHelper.LineAngle(otherEdge.StartPoint, otherEdge.EndPoint);
            if (num is > 0.0 and <= 180.0)
            {
                otherEdge.DrawObject.ShapeParam.ChangeParameterOrder();
            }
            int index = list.FindIndex(edge => edge.Id.Equals(otherEdge.Id, StringComparison.Ordinal));
            string id = list[index].Id;
            edges.Add(list[index]);
            list[index].IsAdded = true;
            int num2 = 0;
            List<string> list_0 = [list[index].Id];
            while (true)
            {
                Edge firstEdge = edges[num2];
                string string_0 = edges[num2].Id;
                Edge[] candidates = [.. list.Where(edge => !edge.Id.Equals(string_0, StringComparison.Ordinal) && !list_0.Contains(edge.Id)).Select(edge =>
                {
                    if (edge.StartPoint.EqualsInPrecision(firstEdge.EndPoint, 0.01))
                    {
                        edge.StartPoint = firstEdge.EndPoint;
                        return edge;
                    }
                    if (edge.EndPoint.EqualsInPrecision(firstEdge.EndPoint, 0.01))
                    {
                        edge.SwapDirection();
                        edge.StartPoint = firstEdge.EndPoint;
                        return edge;
                    }
                    return null;
                }).OfType<Edge>()];
                if (candidates.Length == 0)
                {
                    break;
                }
                Edge thirdEdge = candidates.Aggregate((edge, edge2) =>
                {
                    double num4 = AngleBetweenEdges(firstEdge, edge);
                    double num5 = AngleBetweenEdges(firstEdge, edge2);
                    return (num4 <= num5) ? edge : edge2;
                });
                if (thirdEdge.Id.Equals(id, StringComparison.Ordinal))
                {
                    break;
                }
                int num3 = Enumerable.Count(edges, edge => edge.Id.Equals(thirdEdge.Id, StringComparison.Ordinal));
                if (num3 > 0)
                {
                    break;
                }
                thirdEdge.IsAdded = true;
                edges.Add(thirdEdge);
                list_0.Add(thirdEdge.Id);
                num2++;
            }
            List<CloseShapeTool> closedShape = CloseShapeTool.GetClosedShape([.. edges.Select(edge => edge.DrawObject)], 0.5, bool0: false, bool1: false);
            shapesMatrix.OuterCloseshape = closedShape != null && closedShape.Count != 0 && closedShape.Count <= 1 ? closedShape.Single() : null;
        }

        private static CAMShapeTool? CreateCombinedShape(ShapesMatrix shapesMatrix)
        {
            if (shapesMatrix.OuterCloseshape != null && (shapesMatrix.ShapesMatrixEntries.Count <= 1 || shapesMatrix.CommonCutObjects.Count != 0))
            {
                List<IDrawObject> drawingObjects = shapesMatrix.OuterCloseshape.CloseShapeParam.DrawingObjects;
                shapesMatrix.OuterCloseshape.CloseShapeParam.DrawingObjects = ShapeHelper.ArrangeShapesInContinuousOrder(drawingObjects, CommonEnums.EArc3PDirection.kCW);
                shapesMatrix.OuterCloseshape.CloseShapeParam.DrawingObjects = ShapeHelper.ConvertCurveToArc(shapesMatrix.OuterCloseshape.CloseShapeParam.DrawingObjects);
                List<CloseShapeTool> list = [shapesMatrix.OuterCloseshape];
                List<CloseShapeTool> closeShapes = list;
                List<CloseShapeTool> otherCloseShapes = [];
                List<CloseShapeTool> thirdCloseShapes = [];
                List<IDrawObject> drawObjects = [];
                if (shapesMatrix.Holes != null && shapesMatrix.Holes.Count > 0)
                {
                    shapesMatrix.Holes.ForEach(closeShapeTool_0 =>
                    {
                        closeShapeTool_0.IsOuterShape = false;
                    });
                    closeShapes.AddRange(shapesMatrix.Holes);
                }
                closeShapes.AddRange(shapesMatrix.InnerCloseShapes);
                otherCloseShapes.AddRange(shapesMatrix.MarkingShapes);
                thirdCloseShapes.AddRange(shapesMatrix.OpenShapes);
                drawObjects.AddRange(shapesMatrix.CommonCutObjects);
                closeShapes.ForEach(closeShapeTool_0 =>
                {
                    closeShapeTool_0.ClearParentObjects();
                });
                CAMShapeTool cAMShapeTool = new(closeShapes, otherCloseShapes, thirdCloseShapes, drawObjects, keepExisting: true);
                if (cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer != null)
                {
                    cAMShapeTool.DrawingFillColor = shapesMatrix.DrawingFillColor;
                    return cAMShapeTool;
                }
                return null;
            }
            return shapesMatrix.ShapesMatrixEntries.First().AssociatedCamShape;
        }

        private static CAMShapeTool? ReloadShape(CAMShapeTool camShape)
        {
            PointF location = camShape.CurrentLocation.Location;
            double rotationAngle = camShape.RotationAngle;
            string fileName = camShape.Data as string ?? throw new UnreachableException("Data has no value.");
            List<IDrawObject> list = DrawingFileFormats.ForPath(fileName).Open(fileName);
            if (list.OfType<CAMShapeTool>().Any())
            {
                camShape = list.OfType<CAMShapeTool>().First();
            }
            else
            {
                list = CorrectContourCommand.CorrectShapesForCam(list);
                camShape = new CAMShapeTool(list);
            }
            camShape.MoveShape(new PointF(0.0, 0.0));
            camShape.UpdateMeasurementsAndLocation();
            Configuration configuration = Configuration.GetConfiguration();
            camShape.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects = ShapeHelper.ConvertShapesToLinesAndCurves(camShape.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects);
            CAMShapeTool cAMShapeTool = (camShape.CAMShapeParam.CommonCutObjects == null || camShape.CAMShapeParam.CommonCutObjects.Count <= 0) ? ShapeOffsetHelper.OffsetCamShapeSharpCorner(camShape, configuration.CuttingOffset / 2.0, bool0: false, out bool flag) : camShape;
            if (cAMShapeTool != null && cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer != null)
            {
                cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects = ShapeHelper.ArrangeShapesInContinuousOrder(cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects, CommonEnums.EArc3PDirection.kCCW);
                List<IDrawObject> drawingObjects = cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects;
                for (int i = 0; i < drawingObjects.Count; i++)
                {
                    int index = (i + 1) % drawingObjects.Count;
                    IDrawObject drawObject = drawingObjects[i];
                    IDrawObject otherDrawObject = drawingObjects[index];
                    if (drawObject.ObjectType == CommonEnums.EShape.Line && otherDrawObject.ObjectType == CommonEnums.EShape.Line)
                    {
                        LineTool? lineTool = drawObject as LineTool;
                        LineTool line = (LineTool)otherDrawObject;
                        if ((lineTool ?? throw new UnreachableException("lineTool has no value.")).LineParam.Angle.EqualsInPrecision(line.LineParam.Angle, 0.01))
                        {
                            lineTool.LineParam.EndPoint = line.LineParam.EndPoint;
                            drawingObjects.RemoveAt(index);
                            i--;
                        }
                    }
                }
                camShape = cAMShapeTool;
                camShape.CAMShapeParam.ClosedShapeOuterLayer = CloseShapeTool.GetClosedShape(cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects, configuration.ToleranceValue, bool0: false, bool1: false, bool2: true).SingleOrDefault();
                if (camShape.CAMShapeParam.ClosedShapeOuterLayer == null)
                {
                    return null;
                }
                camShape.RotateShape(rotationAngle, camShape.CenterOfGravityPoint);
                camShape.MoveShape(location);
                camShape.UpdateMeasurementsAndLocation();
                List<IDrawObject> ienumerable_ = [.. camShape.CAMShapeParam.CommonCutObjects.Select(idrawObject_0 => idrawObject_0.Clone())];
                camShape.CAMShapeParam.CommonCutObjects.Clear();
                camShape.CAMShapeParam.CommonCutObjects.AddRange(SplitPolyLines(ienumerable_));
                return camShape;
            }
            return null;
        }

        private static bool CollidesWithContours(IEnumerable<CloseShapeTool> closeShapes, CloseShapeTool closeShape, ref HashSet<string> hashSet_0)
        {
            RectangleF rectangleF = closeShape.BoundingBox;
            rectangleF.Inflate(1.0, 1.0);
            IEnumerable<CloseShapeTool> enumerable = closeShapes.Where(closeShapeTool => closeShapeTool.BoundingBox.IntersectsWith(rectangleF));
            foreach (CloseShapeTool item in enumerable)
            {
                List<string> list_ = [];
                ManualNestingCollisionResult manualNestingCollisionResult = CommonCutCollision.Collide(item, closeShape, list_, null);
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

        public static void GetMirroredShape(ref CAMShapeTool camshapeTool1, LineTool line)
        {
            ArgumentNullException.ThrowIfNull(camshapeTool1);
            CloseShapeTool closeShapeTool_ = camshapeTool1.CAMShapeParam.RequireClosedShapeOuterLayer();
            ArgumentNullException.ThrowIfNull(line);
            LineMirror.Mirror(closeShapeTool_, line);
            camshapeTool1.CAMShapeParam.ClosedShapeOuterLayer = closeShapeTool_;
            for (int i = 0; i < camshapeTool1.CAMShapeParam.ClosedShapeInnerObjects.Count; i++)
            {
                CloseShapeTool contour = camshapeTool1.CAMShapeParam.ClosedShapeInnerObjects[i];
                LineMirror.Mirror(contour, line);
                camshapeTool1.CAMShapeParam.ClosedShapeInnerObjects[i] = contour;
            }
            for (int j = 0; j < camshapeTool1.CAMShapeParam.MarkingShapes.Count; j++)
            {
                CloseShapeTool closeShape = camshapeTool1.CAMShapeParam.MarkingShapes[j];
                LineMirror.Mirror(closeShape, line);
                camshapeTool1.CAMShapeParam.MarkingShapes[j] = closeShape;
            }
            for (int k = 0; k < camshapeTool1.CAMShapeParam.OpenShapes.Count; k++)
            {
                CloseShapeTool otherContour = camshapeTool1.CAMShapeParam.OpenShapes[k];
                LineMirror.Mirror(otherContour, line);
                camshapeTool1.CAMShapeParam.OpenShapes[k] = otherContour;
            }
            List<IDrawObject> list_ = [.. camshapeTool1.CAMShapeParam.CommonCutObjects];
            LineMirror.Mirror(list_, line);
        }

        private static double AngleBetweenEdges(Edge firstEdge, Edge secondEdge)
        {
            double num = LineHelper.LineAngle(firstEdge.EndPoint, firstEdge.StartPoint);
            double num2 = firstEdge.EndPoint.IsEqual(secondEdge.StartPoint) ? LineHelper.LineAngle(secondEdge.StartPoint, secondEdge.EndPoint) : LineHelper.LineAngle(secondEdge.EndPoint, secondEdge.StartPoint);
            return (360.0 + (num2 - num)) % 360.0;
        }

        private static List<LineTool> SplitPolyLine(PolyLineTool polyLine)
        {
            List<UnitPoint> polylinePoints = polyLine.PolyLineParam.PolylinePoints;
            List<LineTool> list = [];
            for (int i = 0; i < polylinePoints.Count - 1; i++)
            {
                list.Add(LineTool.GetLine(new LineParameter(polylinePoints[i], polylinePoints[i + 1])));
            }
            return list;
        }

        private static List<IDrawObject> SplitPolyLines(IEnumerable<IDrawObject> drawObjects)
        {
            List<IDrawObject> list = [];
            foreach (IDrawObject item in drawObjects)
            {
                if (item is PolyLineTool polyline)
                {
                    list.AddRange(SplitPolyLine(polyline));
                }
                else
                {
                    list.Add(item);
                }
            }
            return list;
        }

    }
}
