using SteelsFab.CadCam.CAD.Canvases;
using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Nesting;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.UndoRedo;
using System.Diagnostics;
using SteelsFab.Data;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using SteelsFab.CadCam.CAM.Lead;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using MessageBoxIcon = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAM.Commands
{
    internal class RectangularCommonCutCommand : BaseCommand
    {
        public delegate void AutoCommonCutPartCutOrderPostEventHandler();

        private ShapesMatrix? otherShapesMatrix;

        private bool hasPreview;

        private CAMShapeTool? secondCamShape;

        private static readonly List<CAMShapeTool> secondCamShapes = [];

        private RectangleF previousBounds;

        private int number;

        private bool hasBaseShape;

        private bool hasGridArea;

        private RectangleF bounds;

        private int otherIndex = -1;

        private static double horizontalGap;

        private static double verticalGap;

        private int rowCount;

        private int columnCount;

        private readonly List<CAMShapeTool> fifthCamShapes = [];

        private readonly List<List<CAMShapeTool>> camShapesList = [];

        private bool baseFromSelection;

        private ShapesMatrix Matrix
        {
            get => otherShapesMatrix ?? throw new UnreachableException("The common cut has no shapes matrix."); set => otherShapesMatrix = value;
        }

        private CAMShapeTool BaseShape
        {
            get => secondCamShape ?? throw new UnreachableException("The common cut has no base shape."); set => secondCamShape = value;
        }

        public CommonEnums.ManualCommonCutType ManualCommonCutType { get; set; }

        public CommonEnums.ManualCommonCutLevel ManualCommonCutLevel { get; set; }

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
                        if (!hasPreview)
                        {
                            PrepareBaseShape();
                            hasPreview = true;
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

        public override void Cancel()
        {
            if (CurrentOperationStatus != CommandEnums.CommandStatus.CommonCutEdgeSelect)
            {
                UndoRedoCommand undoRedoCommand = new(CommonEnums.ECommandType.Undo)
                {
                    CurrentCanvas = CurrentCanvas
                };
                UndoRedoCommand otherUndoRedoCommand = undoRedoCommand;
                otherUndoRedoCommand.Execute();
            }
        }

        private void HandleSelectionStep()
        {
            switch (CurrentOperationStatus)
            {
                case CommandEnums.CommandStatus.CommonCutEdgeSelect:
                    {
                        if (CurrentCanvas is not CamCanvas camCanvas)
                        {
                            break;
                        }
                        IDrawObject drawObject = CurrentCanvas.DataModel.SelectedObjects.ToList().First();
                        CAMShapeTool? camShape = drawObject as CAMShapeTool;
                        if (!HasNoExistingLead(camCanvas, camShape ?? throw new UnreachableException("camshapeTool_ has no value.")))
                        {
                            break;
                        }
                        if (CurrentCanvas.DataModel.SelectedObjects.Any(otherDrawObject => ((CAMShapeTool)otherDrawObject).CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId))
                        {
                            List<CAMShapeTool> list = [.. CurrentCanvas.DataModel.SelectedObjects.Cast<CAMShapeTool>()];
                            List<int> groupIds = [.. list.Select(cAMShapeTool => cAMShapeTool.CommoncutGroupId).Distinct()];
                            if (groupIds == null)
                            {
                                break;
                            }
                            if (groupIds.Count > 1)
                            {
                                _ = CurrentCanvas.ShowCommandMessage(CommonFunction.GetUIMessage("INVALID_SHAPES_FOR_RECTANGULAR_COMMON_CUT"), CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxIcon.Error);
                                CurrentCanvas.SetCommand(new NoneCommand());
                                CurrentCanvas.DataModel.RemoveSelectedObjects();
                                break;
                            }
                            List<string> partIds = [.. list.Select(cAMShapeTool => cAMShapeTool.Id).Distinct()];
                            if (partIds == null)
                            {
                                break;
                            }
                            if (partIds.Count > 1)
                            {
                                _ = CurrentCanvas.ShowCommandMessage(CommonFunction.GetUIMessage("INVALID_SHAPES_FOR_RECTANGULAR_COMMON_CUT"), CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxIcon.Error);
                                CurrentCanvas.SetCommand(new NoneCommand());
                                CurrentCanvas.DataModel.RemoveSelectedObjects();
                                break;
                            }
                            bool flag = false;
                            foreach (CAMShapeTool item in list)
                            {
                                if (flag = HasCuttableLines(item, camCanvas))
                                {
                                    BaseShape = (CAMShapeTool)item.Clone();
                                    break;
                                }
                            }
                            if (!flag)
                            {
                                break;
                            }
                            secondCamShapes.Clear();
                            secondCamShapes.AddRange(list);
                            CurrentOperationStatus = CommandEnums.CommandStatus.CommonCutEdgeSelected;
                        }
                        else
                        {
                            if (!HasCuttableLines(camShape, camCanvas))
                            {
                                break;
                            }
                            CurrentOperationStatus = CommandEnums.CommandStatus.CommonCutEdgeSelected;
                        }
                        if (!hasPreview)
                        {
                            PrepareBaseShape();
                            hasPreview = true;
                        }
                        break;
                    }
                case CommandEnums.CommandStatus.CommonCutEdgeSelected:
                    if (hasPreview)
                    {
                        CommitPreview();
                    }
                    CurrentOperationStatus = CommandEnums.CommandStatus.None;
                    break;
                case CommandEnums.CommandStatus.None:
                    break;
                case CommandEnums.CommandStatus.Select:
                    break;
                case CommandEnums.CommandStatus.CopyStart:
                    break;
                case CommandEnums.CommandStatus.CopyMove:
                    break;
                case CommandEnums.CommandStatus.CopyEnd:
                    break;
                case CommandEnums.CommandStatus.MoveStart:
                    break;
                case CommandEnums.CommandStatus.Moving:
                    break;
                case CommandEnums.CommandStatus.MoveEnd:
                    break;
                case CommandEnums.CommandStatus.MeetLinesStarted:
                    break;
                case CommandEnums.CommandStatus.MeetLinesSelectLine1:
                    break;
                case CommandEnums.CommandStatus.MeetLinesSelectLine2:
                    break;
                case CommandEnums.CommandStatus.TrimExtendStarted:
                    break;
                case CommandEnums.CommandStatus.TrimExtendSelectObjects:
                    break;
                case CommandEnums.CommandStatus.TrimExtendSelectTrimToLine:
                    break;
                case CommandEnums.CommandStatus.TrimCompleted:
                    break;
                case CommandEnums.CommandStatus.LineToArcStarted:
                    break;
                case CommandEnums.CommandStatus.LineToArcSelectObjects:
                    break;
                case CommandEnums.CommandStatus.LineToArcSelectionDone:
                    break;
                case CommandEnums.CommandStatus.DimensionPoint1:
                    break;
                case CommandEnums.CommandStatus.DimensionPoint2:
                    break;
                case CommandEnums.CommandStatus.DimensionCalculate:
                    break;
                case CommandEnums.CommandStatus.DimensionReset:
                    break;
                case CommandEnums.CommandStatus.DeleteLeadsAndAutoGenerate:
                    break;
                case CommandEnums.CommandStatus.ManualCuttingOrder:
                    break;
                case CommandEnums.CommandStatus.CopyAsArrayStart:
                    break;
                case CommandEnums.CommandStatus.CopyAsArrayMove:
                    break;
                case CommandEnums.CommandStatus.CopyAsArrayEnd:
                    break;
                case CommandEnums.CommandStatus.OffsetStarted:
                    break;
                case CommandEnums.CommandStatus.OffsetSelectObjects:
                    break;
                case CommandEnums.CommandStatus.OffsetSelectOffsetValue:
                    break;
                case CommandEnums.CommandStatus.OffsetSelectOffsetSide:
                    break;
                case CommandEnums.CommandStatus.OffsetSelectionDone:
                    break;
                case CommandEnums.CommandStatus.DrawStart:
                    break;
                case CommandEnums.CommandStatus.DrawMove:
                    break;
                case CommandEnums.CommandStatus.DrawEnd:
                    break;
                case CommandEnums.CommandStatus.SelectStart:
                    break;
                case CommandEnums.CommandStatus.SelectMove:
                    break;
                case CommandEnums.CommandStatus.SelectEnd:
                    break;
                case CommandEnums.CommandStatus.DeletedShape:
                    break;
                case CommandEnums.CommandStatus.AutoToolPathGenerated:
                    break;
                case CommandEnums.CommandStatus.CleardToolPath:
                    break;
                case CommandEnums.CommandStatus.MoveLeadInLeadOut:
                    break;
                case CommandEnums.CommandStatus.RotateSelectReferancePoint:
                    break;
                case CommandEnums.CommandStatus.Rotate:
                    break;
                case CommandEnums.CommandStatus.RotateCamShape:
                    break;
                case CommandEnums.CommandStatus.DrawRemnant:
                    break;
                case CommandEnums.CommandStatus.DrawWithInputDialog:
                    break;
                case CommandEnums.CommandStatus.SLTextDrawingStarted:
                    break;
                case CommandEnums.CommandStatus.ManuallyAutotoolpathForPart:
                    break;
                case CommandEnums.CommandStatus.ImportDXFStart:
                    break;
                case CommandEnums.CommandStatus.ImportDXFMove:
                    break;
                case CommandEnums.CommandStatus.ImportDXFEnd:
                    break;
                case CommandEnums.CommandStatus.ModifyLeadCommandStartSelection:
                    break;
                case CommandEnums.CommandStatus.ModifyLeadCommandStartEdit:
                    break;
                case CommandEnums.CommandStatus.ModifyLeadCommandEndEdit:
                    break;
                case CommandEnums.CommandStatus.ChamferLinesStarted:
                    break;
                case CommandEnums.CommandStatus.ChamferLinesSelectLine1:
                    break;
                case CommandEnums.CommandStatus.ChamferLinesSelectLine2:
                    break;
                case CommandEnums.CommandStatus.StepLinesStarted:
                    break;
                case CommandEnums.CommandStatus.StepLinesSelectLine1:
                    break;
                case CommandEnums.CommandStatus.StepLinesSelectLine2:
                    break;
                case CommandEnums.CommandStatus.RoundCornerLinesStarted:
                    break;
                case CommandEnums.CommandStatus.RoundCornerLinesSelectLine1:
                    break;
                case CommandEnums.CommandStatus.RoundCornerLinesSelectLine2:
                    break;
                case CommandEnums.CommandStatus.ShapeDimensionStartSelect:
                    break;
                case CommandEnums.CommandStatus.CutManyPartsWithSingleLeadInManuallySelectShape1:
                    break;
                case CommandEnums.CommandStatus.CutManyPartsWithSingleLeadInManuallySelectShape2:
                    break;
                case CommandEnums.CommandStatus.SelectShapeToEditProperty:
                    break;
                case CommandEnums.CommandStatus.OperationFailed:
                    break;
                case CommandEnums.CommandStatus.ExtendSpecifyCuttingEdges:
                    break;
                case CommandEnums.CommandStatus.ExtendSpecifySegmentToExtend:
                    break;
                case CommandEnums.CommandStatus.TrimSpecifyCuttingEdges:
                    break;
                case CommandEnums.CommandStatus.TrimSpecifySegmentToTrim:
                    break;
                case CommandEnums.CommandStatus.CorrectContourCountContourAndNodes:
                    break;
                case CommandEnums.CommandStatus.CorrectContourDoCorrection:
                    break;
                case CommandEnums.CommandStatus.CopyAsArrayCadInit:
                    break;
                case CommandEnums.CommandStatus.CopyAsArrayCadInited:
                    break;
                case CommandEnums.CommandStatus.ScaleStarted:
                    break;
                case CommandEnums.CommandStatus.ScaleEnded:
                    break;
                case CommandEnums.CommandStatus.MirrorCadInit:
                    break;
                case CommandEnums.CommandStatus.MirrorCadInited:
                    break;
                case CommandEnums.CommandStatus.SelectObject1:
                    break;
                case CommandEnums.CommandStatus.SelectObject2:
                    break;
                case CommandEnums.CommandStatus.SelectObject:
                    break;
                case CommandEnums.CommandStatus.RotateCadInit:
                    break;
                case CommandEnums.CommandStatus.RotateCadInited:
                    break;
                default:
                    break;
            }
        }

        private bool HasNoExistingLead(CamCanvas camCanvas, CAMShapeTool camShape)
        {
            if (camCanvas.ToolPath.FindLeadPointIndex(camShape.CAMShapeParam.RequireClosedShapeOuterLayer()) != -1)
            {
                _ = CurrentCanvas.ShowCommandMessage(CommonFunction.GetUIMessage("COMMONCUT_FAIL_LEAD_ALREADY_EXISTS"), CommonFunction.GetUIMessage("COMMONCUT_FAIL"), MessageBoxIcon.Information);
                return false;
            }
            if (LeadHelper.HasMicroJoint(camShape.CAMShapeParam.RequireClosedShapeOuterLayer()))
            {
                _ = CurrentCanvas.ShowCommandMessage(CommonFunction.GetUIMessage("COMMONCUT_FAIL_HAS_MICROJOINT"), CommonFunction.GetUIMessage("COMMONCUT_FAIL"), MessageBoxIcon.Information);
                return false;
            }
            if (BevelShapeHelper.HasAnyBevelCloseShapeForCommonCut(camShape))
            {
                _ = CurrentCanvas.ShowCommandMessage(CommonFunction.GetUIMessage("COMMONCUT_FAIL_HAS_BEVEL"), CommonFunction.GetUIMessage("COMMONCUT_FAIL"), MessageBoxIcon.Information);
                return false;
            }
            return true;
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
            otherIndex = num;
            return true;
        }

        private void StartFromSelection()
        {
            Matrix = new ShapesMatrix();
            List<IDrawObject> list = [.. CurrentCanvas.DataModel.SelectedObjects];
            if (list.Count == 0)
            {
                CurrentCanvas.SetCommand(new NoneCommand());
            }
            else if (CurrentCanvas is not CadCanvas)
            {
                hasPreview = false;
                CurrentOperationStatus = CommandEnums.CommandStatus.CommonCutEdgeSelect;
            }
        }

        private void PrepareBaseShape()
        {
            CAMShapeTool? cAMShapeTool = null;
            Matrix = new ShapesMatrix();
            List<IDrawObject> drawObjects = [.. CurrentCanvas.DataModel.SelectedObjects];
            if (drawObjects.Count == 0)
            {
                CurrentCanvas.SetCommand(new NoneCommand());
            }
            else
            {
                if (CurrentCanvas is CadCanvas)
                {
                    return;
                }
                CamCanvas wPFCamCanvas = CurrentCanvas as CamCanvas ?? throw new UnreachableException("wPFCamCanvas has no value.");
                if (drawObjects.Any(otherDrawObject => ((CAMShapeTool)otherDrawObject).CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId))
                {
                    List<CAMShapeTool> list = [.. drawObjects.Cast<CAMShapeTool>()];
                    List<int> groupIds = [.. list.Select(camShape => camShape.CommoncutGroupId).Distinct()];
                    if (groupIds == null)
                    {
                        return;
                    }
                    if (groupIds.Count > 1)
                    {
                        _ = CurrentCanvas.ShowCommandMessage(CommonFunction.GetUIMessage("INVALID_SHAPES_FOR_RECTANGULAR_COMMON_CUT"), CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxIcon.Error);
                        CurrentCanvas.SetCommand(new NoneCommand());
                        CurrentCanvas.DataModel.RemoveSelectedObjects();
                        return;
                    }
                    List<string> partIds = [.. list.Select(otherCamShape => otherCamShape.Id).Distinct()];
                    if (partIds == null)
                    {
                        return;
                    }
                    if (partIds.Count > 1)
                    {
                        _ = CurrentCanvas.ShowCommandMessage(CommonFunction.GetUIMessage("INVALID_SHAPES_FOR_RECTANGULAR_COMMON_CUT"), CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxIcon.Error);
                        CurrentCanvas.SetCommand(new NoneCommand());
                        CurrentCanvas.DataModel.RemoveSelectedObjects();
                        return;
                    }
                    baseFromSelection = true;
                    cAMShapeTool = list.First();
                    if (cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().IsSymmetricAfterYFlip(0.01))
                    {
                        hasGridArea = true;
                    }
                    if (cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().IsSymmetricAfterXFlip(0.01))
                    {
                        hasBaseShape = true;
                    }
                    using (List<CAMShapeTool>.Enumerator enumerator = list.GetEnumerator())
                    {
                        while (enumerator.MoveNext())
                        {
                            Predicate<LeadPoint>? predicate = null;
                            CAMShapeTool shape = enumerator.Current;
                            ToolPath toolPath = wPFCamCanvas.ToolPath;
                            predicate = leadPoint => leadPoint.CamShape != null && leadPoint.RequireCamShape().UniqueID == shape.UniqueID;
                            toolPath.RemoveAll(predicate);
                        }
                    }
                    list.ForEach(secondCamShape =>
                    {
                        fifthCamShapes.Add((CAMShapeTool)secondCamShape.Clone());
                    });
                    BaseShape = CommonCutGeometry.RoundOutline((CAMShapeTool)BaseShape.Clone(), 3);
                    CAMShapeTool? camShapeTool = drawObjects.First() as CAMShapeTool;
                    GeneratedCurveAddRemoveHelper.RemoveGeneratedCurves(cAMShapeTool);
                    string? partData = Convert.ToString((camShapeTool ?? throw new UnreachableException("cAMShapeTool2 has no value.")).Data, CultureInfo.CurrentCulture);
                    IPartInfo? partInfoFromData = PartPanelHelper.GetPartInfoFromData(partData, wPFCamCanvas);
                    if (partInfoFromData == null)
                    {
                        return;
                    }
                    partInfoFromData.UpdateNestedPartQuantity(-fifthCamShapes.Count, wPFCamCanvas.CurrentSheetReplicateCount);
                    number = PartPanelHelper.GetRemainingShapeCount(partInfoFromData, wPFCamCanvas.CurrentSheetReplicateCount);
                    CurrentCanvas.DataModel.BackgroundLayer.DeleteAll();
                    CurrentCanvas.DataModel.DeleteSelectedObjects();
                    Configuration configuration = Configuration.GetConfiguration();
                    double num = configuration.SheetWidth - configuration.SheetLeftMargin - configuration.SheetRightMargin;
                    double usableHeight = configuration.SheetHeight - configuration.SheetTopMargin - configuration.SheetBottomMargin;
                    double sheetLeftMargin = configuration.SheetLeftMargin;
                    double sheetTopMargin = configuration.SheetTopMargin;
                    bounds = new RectangleF(sheetLeftMargin, sheetTopMargin, num, usableHeight);
                    previousBounds = RectangleF.Empty;
                    hasPreview = true;
                    if (ManualCommonCutType == CommonEnums.ManualCommonCutType.MovementFirst)
                    {
                        CAMShapeTool otherCamShapeTool = (CAMShapeTool)BaseShape.Clone();
                        LineTool lineTool = otherCamShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.OfType<LineTool>().ElementAt(otherIndex);
                        List<CAMShapeTool> camShapes = [.. drawObjects.Cast<CAMShapeTool>()];
                        horizontalGap = DistanceAcrossCuttableLines(camShapes, lineTool, horizontal: true);
                        verticalGap = DistanceAcrossCuttableLines(camShapes, lineTool, horizontal: false);
                    }
                    List<IDrawObject> otherDrawObjects = [];
                    foreach (CAMShapeTool item in list)
                    {
                        otherDrawObjects.AddRange([.. item.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.Where(secondDrawObject => secondDrawObject.ObjectType == CommonEnums.EShape.Line && secondDrawObject.OperationMode.Mode == CommonEnums.EOperationMode.Cutting)]);
                    }
                    otherDrawObjects = ShapeHelper.ArrangeShapesInContinuousOrder(otherDrawObjects, CommonEnums.EArc3PDirection.kCW);
                    int objectIndex = 0;
                    while (true)
                    {
                        if (objectIndex < otherDrawObjects.Count)
                        {
                            IDrawObject drawObject = otherDrawObjects[objectIndex];
                            if (drawObject is LineTool && drawObject.PointInObject(wPFCamCanvas, MousePoint))
                            {
                                break;
                            }
                            objectIndex++;
                            continue;
                        }
                        return;
                    }
                    otherIndex = objectIndex;
                    return;
                }
                baseFromSelection = false;
                cAMShapeTool = drawObjects.First() as CAMShapeTool ?? throw new UnreachableException("cAMShapeTool has no value.");
                GeneratedCurveAddRemoveHelper.RemoveGeneratedCurves(cAMShapeTool);
                if (cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().IsSymmetricAfterYFlip(0.01))
                {
                    hasGridArea = true;
                }
                if (cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().IsSymmetricAfterXFlip(0.01))
                {
                    hasBaseShape = true;
                }
                CAMShapeTool secondCamShapeTool = (CAMShapeTool)cAMShapeTool.Clone();
                cAMShapeTool = secondCamShapeTool;
                BaseShape = cAMShapeTool;
                wPFCamCanvas.ToolPath.RemoveAll(otherLeadPoint => otherLeadPoint.CamShape != null && otherLeadPoint.RequireCamShape().UniqueID == ((CAMShapeTool)drawObjects.First()).UniqueID);
                BaseShape = CommonCutGeometry.RoundOutline((CAMShapeTool)BaseShape.Clone(), 3);
                CAMShapeTool? thirdCamShapeTool = drawObjects.First() as CAMShapeTool;
                string? pairPartData = Convert.ToString((thirdCamShapeTool ?? throw new UnreachableException("cAMShapeTool5 has no value.")).Data, CultureInfo.CurrentCulture);
                IPartInfo? otherPartInfoFromData = PartPanelHelper.GetPartInfoFromData(pairPartData, wPFCamCanvas);
                if (otherPartInfoFromData != null)
                {
                    otherPartInfoFromData.UpdateNestedPartQuantity(-1, wPFCamCanvas.CurrentSheetReplicateCount);
                    number = PartPanelHelper.GetRemainingShapeCount(otherPartInfoFromData, wPFCamCanvas.CurrentSheetReplicateCount);
                    CurrentCanvas.DataModel.BackgroundLayer.DeleteAll();
                    // The grid replaces the picked shape only, so the rest of the selection stays on the sheet.
                    CurrentCanvas.DataModel.RemoveFromSelectedObjectList(drawObjects.Skip(1));
                    CurrentCanvas.DataModel.DeleteSelectedObjects();
                    Configuration otherConfiguration = Configuration.GetConfiguration();
                    double usableWidth = otherConfiguration.SheetWidth - otherConfiguration.SheetLeftMargin - otherConfiguration.SheetRightMargin;
                    double pairUsableHeight = otherConfiguration.SheetHeight - otherConfiguration.SheetTopMargin - otherConfiguration.SheetBottomMargin;
                    double otherSheetLeftMargin = otherConfiguration.SheetLeftMargin;
                    double otherSheetTopMargin = otherConfiguration.SheetTopMargin;
                    bounds = new RectangleF(otherSheetLeftMargin, otherSheetTopMargin, usableWidth, pairUsableHeight);
                    previousBounds = RectangleF.Empty;
                    hasPreview = true;
                    if (ManualCommonCutType == CommonEnums.ManualCommonCutType.MovementFirst)
                    {
                        CAMShapeTool fourthCamShapeTool = (CAMShapeTool)BaseShape.Clone();
                        LineTool line = fourthCamShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.OfType<LineTool>().ElementAt(otherIndex);
                        horizontalGap = CommonCutGeometry.DistanceAcrossParallelLines(fourthCamShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.OfType<LineTool>(), line, horizontal: true);
                        verticalGap = CommonCutGeometry.DistanceAcrossParallelLines(fourthCamShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.OfType<LineTool>(), line, horizontal: false);
                    }
                }
            }
        }

        private void ApplyCommonCut()
        {
            try
            {
                if (!BuildPreview(Matrix))
                {
                    return;
                }
                if (baseFromSelection)
                {
                    if (camShapesList.Count <= 0)
                    {
                        return;
                    }
                    CurrentCanvas.DataModel.BackgroundLayer.DeleteAll();
                    int num = 0;
                    {
                        foreach (List<CAMShapeTool> item in camShapesList)
                        {
                            if (item.Count == 0)
                            {
                                continue;
                            }
                            num += item.Count;
                            if (num <= number)
                            {
                                item.ForEach(camShape =>
                                {
                                    CurrentCanvas.DataModel.AddObject(CurrentCanvas.DataModel.BackgroundLayer, camShape.Clone());
                                });
                            }
                        }
                        return;
                    }
                }
                if (fifthCamShapes.Count > 0)
                {
                    CurrentCanvas.DataModel.BackgroundLayer.DeleteAll();
                    fifthCamShapes.ForEach(otherCamShape =>
                    {
                        CurrentCanvas.DataModel.AddObject(CurrentCanvas.DataModel.BackgroundLayer, otherCamShape.Clone());
                    });
                }
            }
            catch (Exception exception) when (ErrorPolicy.IsRecoverable(exception))
            {
                ExceptionHelper.LogError(exception);
                CurrentCanvas.DataModel.BackgroundLayer.DeleteAll();
                Matrix.ShapesMatrixEntries.Clear();
            }
        }

        private void CommitPreview()
        {
            CurrentCanvas.DataModel.BackgroundLayer.DeleteAll();
            if (CurrentCanvas is CamCanvas)
            {
                if (baseFromSelection)
                {
                    if (camShapesList.Count > 0)
                    {
                        int num = 0;
                        List<CAMShapeTool> list = [];
                        foreach (List<CAMShapeTool> item in camShapesList)
                        {
                            if (item.Count != 0)
                            {
                                num += item.Count;
                                if (num <= number)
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
                            foreach (CAMShapeTool camShape in shapesInCuttingOrder)
                            {
                                List<IDrawObject> drawObjects = camShape.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.CloneWithSameId();
                                GeneratedCurveAddRemoveHelper.RemoveGeneratedCurves(camShape);
                                CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoShapeModify(camShape.UniqueID, camShape.CAMShapeParam.RequireClosedShapeOuterLayer().Id, drawObjects));
                            }
                            CommonCutBySelectionCommand.ProcessCommoncutLinesByLengthForMoveLead(shapesInCuttingOrder);
                            int nextBaseIndex = ApplicationExtensions.GetNextBaseIndex();
                            shapesInCuttingOrder.ForEach(secondCamShape =>
                            {
                                secondCamShape.IsSelected = false;
                                secondCamShape.CommoncutGroupId = nextBaseIndex;
                            });
                            CamCanvas wPFCamCanvas = CurrentCanvas as CamCanvas ?? throw new UnreachableException("wPFCamCanvas has no value.");
                            PartPanelHelper.GetPartInfoFromData((BaseShape.Data ?? throw new UnreachableException("Data has no value.")).ToString(), wPFCamCanvas)?.UpdateNestedPartQuantity(shapesInCuttingOrder.Count, wPFCamCanvas.CurrentSheetReplicateCount);
                            CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
                        }
                    }
                }
                else if (fifthCamShapes.Count > 0)
                {
                    CurrentCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
                    List<CAMShapeTool> otherShapesInCuttingOrder = CuttingOrderHelper.GetShapesInCuttingOrder(fifthCamShapes);
                    CurrentCanvas.DataModel.RectangularCommonCutObjects(otherShapesInCuttingOrder);
                    CommonCutBySelectionCommand otherCommonCutBySelectionCommand = new();
                    foreach (CAMShapeTool otherCamShape in otherShapesInCuttingOrder)
                    {
                        List<IDrawObject> otherDrawObjects = otherCamShape.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.CloneWithSameId();
                        GeneratedCurveAddRemoveHelper.RemoveGeneratedCurves(otherCamShape);
                        CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoShapeModify(otherCamShape.UniqueID, otherCamShape.CAMShapeParam.RequireClosedShapeOuterLayer().Id, otherDrawObjects));
                    }
                    CommonCutBySelectionCommand.ProcessCommoncutLinesByLengthForMoveLead(otherShapesInCuttingOrder);
                    int otherNextBaseIndex = ApplicationExtensions.GetNextBaseIndex();
                    otherShapesInCuttingOrder.ForEach(thirdCamShape =>
                    {
                        thirdCamShape.IsSelected = false;
                        thirdCamShape.CommoncutGroupId = otherNextBaseIndex;
                    });
                    CamCanvas camCanvas = CurrentCanvas as CamCanvas ?? throw new UnreachableException("wPFCamCanvas2 has no value.");
                    PartPanelHelper.GetPartInfoFromData((BaseShape.Data ?? throw new UnreachableException("Data has no value.")).ToString(), camCanvas)?.UpdateNestedPartQuantity(otherShapesInCuttingOrder.Count, camCanvas.CurrentSheetReplicateCount);
                    CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
                }
            }
            CurrentCanvas.SetCommand(new NoneCommand());
        }

        private bool UpdatePreviewArea()
        {
            UnitPoint clampedMouse = CommonCutGeometry.ClampInside(bounds, MousePoint);
            RectangleF rectangleF = CommonCutGeometry.GridAreaTowards(BaseShape, clampedMouse);
            if (baseFromSelection)
            {
                rectangleF = SnapAreaToBase(clampedMouse);
            }
            if (!rectangleF.Equals(previousBounds))
            {
                if (!bounds.ContainsIn4Precision(rectangleF))
                {
                    rectangleF = CommonCutGeometry.ClampInside(bounds, rectangleF);
                }
                previousBounds = rectangleF;
                if (baseFromSelection)
                {
                    RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(secondCamShapes);
                    rowCount = Convert.ToInt32(previousBounds.Height / boundingRectangle.Height);
                    columnCount = Convert.ToInt32(previousBounds.Width / boundingRectangle.Width);
                }
                else
                {
                    rowCount = Convert.ToInt32(previousBounds.Height / BaseShape.BoundingBox.Height);
                    columnCount = Convert.ToInt32(previousBounds.Width / BaseShape.BoundingBox.Width);
                }
                return true;
            }
            return false;
        }

        private bool BuildPreview(ShapesMatrix shapesMatrix)
        {
            switch (ManualCommonCutLevel)
            {
                default:
                    return false;
                case CommonEnums.ManualCommonCutLevel.MultipleLines:
                    if (baseFromSelection)
                    {
                        return RepeatShapeGroup(fifthCamShapes);
                    }
                    return BuildMultipleLinesPreview();
                case CommonEnums.ManualCommonCutLevel.SingleLine:
                    return BuildRepeatedPairPreview(shapesMatrix);
            }
        }

        private bool BuildMultipleLinesPreview()
        {
            if (!UpdatePreviewArea())
            {
                return false;
            }
            fifthCamShapes.Clear();
            fifthCamShapes.Add(BaseShape);
            RectangleF rectangleF = previousBounds;
            rectangleF.Inflate(1.0, 1.0);
            FillAreaWithShape(0, 1, fifthCamShapes.Last(), rectangleF, flipped: false);
            return true;
        }

        private bool RepeatShapeGroup(List<CAMShapeTool> camShapes)
        {
            if (!UpdatePreviewArea())
            {
                return false;
            }
            camShapesList.Clear();
            camShapesList.Add([.. camShapes]);
            RectangleF rectangleF = previousBounds;
            rectangleF.Inflate(1.0, 1.0);
            List<CAMShapeTool> otherCamShapes = camShapesList.Last();
            int num = 1;
            List<CAMShapeTool> list = camShapesList.Last();
            for (int i = 0; i < rowCount; i++)
            {
                for (int j = num; j < columnCount; j++)
                {
                    FillAreaWithGroup(i, otherCamShapes, rectangleF);
                    otherCamShapes = camShapesList.Last();
                    if (j == 0)
                    {
                        list = camShapesList.Last();
                    }
                }
                num = 0;
                otherCamShapes = list;
            }
            return true;
        }

        private void FillAreaWithShape(int row, int column, CAMShapeTool camShape, RectangleF nextArea, bool flipped)
        {
            CAMShapeTool cAMShapeTool = (CAMShapeTool)camShape.Clone();
            Configuration configurationSettings = CurrentCanvas.ConfigurationSettings;
            List<IDrawObject> list = [.. cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.Where(otherDrawObject => otherDrawObject.ObjectType == CommonEnums.EShape.Line)];
            IDrawObject item = list[otherIndex];
            list = [.. list.OrderByDescending(secondDrawObject => ((LineParameter)secondDrawObject.ShapeParam).Length)];
            int itemIndex = list.IndexOf(item);
            List<int> itemIndexes = [];
            if (itemIndex != -1)
            {
                itemIndexes.Add(itemIndex);
                itemIndexes.AddRange(from index in Enumerable.Range(0, list.Count)
                                     where index != itemIndex
                                     select index);
            }
            else
            {
                itemIndexes.AddRange(Enumerable.Range(0, list.Count));
            }
            List<IDrawObject> drawObjects = CommonCutGeometry.StartAtLeftmostLine(cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects);
            bool flag = false;
            foreach (int shapeIndex in itemIndexes)
            {
                IDrawObject drawObject = list[shapeIndex];
                RectangleF rectangleF = AreaFromMouse(row);
                RectangleF inflatedArea = rectangleF;
                inflatedArea.Inflate(1.0, 1.0);
                foreach (CommonCutType commonCutType in CreateCommonCutCandidates(cAMShapeTool, drawObject as LineTool ?? throw new UnreachableException("drawObject has no value.")))
                {
                    CAMShapeTool? modifiedShape = commonCutType.RequireModifiedShape();
                    CloseShapeTool? closeShapeTool = CloseShapeTool.GetClosedShape(modifiedShape.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects, configurationSettings.ToleranceValue, keepOpenShapes: false, keepOriginals: false).FirstOrDefault();
                    if (closeShapeTool == null)
                    {
                        continue;
                    }
                    closeShapeTool.FamilyId = modifiedShape.CAMShapeParam.RequireClosedShapeOuterLayer().FamilyId;
                    modifiedShape.CAMShapeParam.ClosedShapeOuterLayer = closeShapeTool;
                    if (!nextArea.ContainsIn4Precision(closeShapeTool.BoundingBox) || !inflatedArea.ContainsIn4Precision(closeShapeTool.BoundingBox))
                    {
                        continue;
                    }
                    if (fifthCamShapes.Count >= number)
                    {
                        break;
                    }
                    if (!HasShapeCenteredAt(modifiedShape.BoundingBoxCenter) && !OverlapsCommonCutLines(closeShapeTool))
                    {
                        HashSet<string> texts = [];
                        HashSet<string> otherTexts = [];
                        List<string> secondTexts = [];
                        modifiedShape = (CAMShapeTool)modifiedShape.Clone();
                        if (CollidesWithPlaced(closeShapeTool, ref secondTexts))
                        {
                            fifthCamShapes.Add(modifiedShape);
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
            if (fifthCamShapes.Count >= number)
            {
                return;
            }
            column++;
            CAMShapeTool otherCamShape = fifthCamShapes.Last();
            if (column >= columnCount)
            {
                row++;
                if (row >= rowCount)
                {
                    return;
                }
                int num = fifthCamShapes.Count - columnCount;
                if (num < 0 || num > fifthCamShapes.Count - 1)
                {
                    return;
                }
                column = 0;
                otherCamShape = fifthCamShapes[num];
            }
            FillAreaWithShape(row, column, otherCamShape, nextArea, flipped);
        }

        private void FillAreaWithGroup(int row, List<CAMShapeTool> secondCamShapes, RectangleF nextArea)
        {
            int placedCount = 0;
            camShapesList.ForEach(camShapeTools =>
            {
                placedCount += camShapeTools.Count;
            });
            Configuration configurationSettings = CurrentCanvas.ConfigurationSettings;
            List<IDrawObject> list = [];
            foreach (CAMShapeTool camShape in secondCamShapes)
            {
                list.AddRange([.. camShape.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.Where(otherDrawObject => otherDrawObject.ObjectType == CommonEnums.EShape.Line && otherDrawObject.OperationMode.Mode == CommonEnums.EOperationMode.Cutting)]);
            }
            list = ShapeHelper.ArrangeShapesInContinuousOrder(list, CommonEnums.EArc3PDirection.kCW);
            IDrawObject item = list[otherIndex];
            list = [.. list.OrderByDescending(secondDrawObject => ((LineParameter)secondDrawObject.ShapeParam).Length)];
            int itemIndex = list.IndexOf(item);
            List<int> itemIndexes = [];
            if (itemIndex != -1)
            {
                itemIndexes.Add(itemIndex);
                itemIndexes.AddRange(from num in Enumerable.Range(0, list.Count)
                                     where num != itemIndex
                                     select num);
            }
            else
            {
                itemIndexes.AddRange(Enumerable.Range(0, list.Count));
            }
            List<IDrawObject> outline = [];
            secondCamShapes.ForEach(secondCamShape =>
            {
                outline.AddRange([.. secondCamShape.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.Where(thirdDrawObject => thirdDrawObject.OperationMode.Mode is not CommonEnums.EOperationMode.CommoncutIgnore and not CommonEnums.EOperationMode.CommonCutConsider)]);
            });
            List<IDrawObject> drawObjects = CommonCutGeometry.StartAtLeftmostLine(outline);
            bool flag = false;
            bool overlaps = false;
            RectangleF rectangleF = GroupAreaFromMouse(row);
            RectangleF inflatedArea = rectangleF;
            inflatedArea.Inflate(1.0, 1.0);
            foreach (int index in itemIndexes)
            {
                IDrawObject drawObject = list[index];
                List<List<CAMShapeTool>> camShapes = [];
                camShapes = MirrorGroup(secondCamShapes, drawObject as LineTool ?? throw new UnreachableException("drawObject has no value."));
                foreach (List<CAMShapeTool> otherCamShapes in camShapes)
                {
                    if (otherCamShapes.Count < secondCamShapes.Count)
                    {
                        continue;
                    }
                    List<CAMShapeTool> thirdCamShapes = [];
                    foreach (CAMShapeTool otherCamShape in otherCamShapes)
                    {
                        CAMShapeTool cAMShapeTool = otherCamShape;
                        CloseShapeTool? closeShapeTool = CloseShapeTool.GetClosedShape(cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects, configurationSettings.ToleranceValue, keepOpenShapes: false, keepOriginals: false).FirstOrDefault();
                        if (closeShapeTool != null)
                        {
                            cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer = closeShapeTool;
                            thirdCamShapes.Add(cAMShapeTool);
                        }
                    }
                    RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(thirdCamShapes);
                    if (!nextArea.ContainsIn4Precision(boundingRectangle) || !inflatedArea.ContainsIn4Precision(boundingRectangle))
                    {
                        continue;
                    }
                    if (placedCount < number)
                    {
                        if (!IsAlreadyPlaced(thirdCamShapes) && !AnyOverlapsPlaced(thirdCamShapes))
                        {
                            List<CAMShapeTool> fourthCamShapes = [];
                            thirdCamShapes.ForEach(thirdCamShape =>
                            {
                                fourthCamShapes.Add((CAMShapeTool)thirdCamShape.Clone());
                            });
                            HashSet<string> texts = [];
                            HashSet<string> otherTexts = [];
                            List<string> secondTexts = [];
                            if (GroupCollidesWithPlaced(thirdCamShapes, ref secondTexts))
                            {
                                camShapesList.Add(fourthCamShapes);
                                flag = true;
                                break;
                            }
                        }
                        continue;
                    }
                    overlaps = true;
                    break;
                }
                if (flag || overlaps)
                {
                    break;
                }
            }
            foreach (List<CAMShapeTool> group in camShapesList.ToList())
            {
                if (group.Count == 0)
                {
                    _ = camShapesList.Remove(group);
                }
            }
        }

        private bool BuildRepeatedPairPreview(ShapesMatrix shapesMatrix)
        {
            if (shapesMatrix.ShapesMatrixEntries.Count > 0)
            {
                int num = shapesMatrix.ShapesMatrixEntries.FindIndex(shapesMatrixEntry => shapesMatrixEntry.AssociatedCloseShape.IsPointInside(MousePoint));
                if (num != -1)
                {
                    int extraCount = shapesMatrix.ShapesMatrixEntries.Count - (num + 1);
                    if (extraCount > 0)
                    {
                        shapesMatrix.ShapesMatrixEntries.RemoveRange(num + 1, extraCount);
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
                NormalCommonCut otherNormalCommonCut = normalCommonCut;
                Matrix.AddShapesMatrixEntry(BaseShape.CAMShapeParam.RequireClosedShapeOuterLayer().CenterOfGravityPoint, [], BaseShape.CAMShapeParam.RequireClosedShapeOuterLayer(), BaseShape, otherNormalCommonCut);
            }
            CAMShapeTool associatedCamShape = shapesMatrix.ShapesMatrixEntries.Last().AssociatedCamShape;
            bool hasCommonCut = associatedCamShape.CAMShapeParam.CommonCutObjects.Count > 0;
            RectangleF rectangleF = previousBounds;
            rectangleF.Inflate(1.0, 1.0);
            ExtendPairs(shapesMatrix.ShapesMatrixEntries.Last().CommonCutType, shapesMatrix, hasCommonCut);
            return true;
        }

        private void ExtendPairs(CommonCutType parent, ShapesMatrix shapesMatrix, bool markSingle)
        {
            CAMShapeTool camShape = parent.RequireModifiedShape();
            UnitPoint centerOfGravityPoint = camShape.CenterOfGravityPoint;
            List<CommonCutType> list = [];
            Configuration configurationSettings = CurrentCanvas.ConfigurationSettings;
            IEnumerable<LineTool> source = camShape.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.OfType<LineTool>();
            LightLineParameter travLightLine = LightLineParameter.NewLine(new LineParameter(centerOfGravityPoint, MousePoint));
            source = [.. source.Where(line =>
            {
                LightLineParameter lightLineParameter = LightLineParameter.NewLine(line.LineParam);
                return CommonCutCollision.LineLine(lightLineParameter, travLightLine, camShape.CAMShapeParam.RequireClosedShapeOuterLayer()) == IntersectionDetectionHelper.IntersectionResult.Intersection;
            })];
            List<IDrawObject> drawObjects = CommonCutGeometry.StartAtLeftmostLine(camShape.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects);
            foreach (LineTool item in source)
            {
                foreach (CommonCutType commonCutType in CreateCommonCutCandidates(camShape, item))
                {
                    CAMShapeTool? modifiedShape = commonCutType.RequireModifiedShape();
                    CloseShapeTool? closeShapeTool = CloseShapeTool.GetClosedShape(modifiedShape.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects, configurationSettings.ToleranceValue, keepOpenShapes: false, keepOriginals: false).FirstOrDefault();
                    if (closeShapeTool == null)
                    {
                        continue;
                    }
                    closeShapeTool.FamilyId = modifiedShape.CAMShapeParam.RequireClosedShapeOuterLayer().FamilyId;
                    modifiedShape.CAMShapeParam.ClosedShapeOuterLayer = closeShapeTool;
                    RectangleF boundingBox = closeShapeTool.BoundingBox;
                    boundingBox.Inflate(CommonConstants.DigitOneTolerance, CommonConstants.DigitOneTolerance);
                    if (!boundingBox.ContainsIn4Precision(MousePoint.X, MousePoint.Y))
                    {
                        continue;
                    }
                    if (shapesMatrix.ShapesMatrixEntries.Count >= number)
                    {
                        break;
                    }
                    if ((!shapesMatrix.CheckIsAllotedCenterPoint(closeShapeTool.CenterOfGravityPoint) || !shapesMatrix.CheckIsAllotedLocation(new UnitPoint(closeShapeTool.CurrentLocation.Location))) && (ManualCommonCutType == CommonEnums.ManualCommonCutType.MovementFirst || !shapesMatrix.IsIntersectWithEntries(closeShapeTool)))
                    {
                        HashSet<string> texts = [];
                        bool keepEdges = ManualCommonCutType != CommonEnums.ManualCommonCutType.MovementFirst;
                        HashSet<string> commonIds = [];
                        List<string> sameLineIds = [];
                        modifiedShape = (CAMShapeTool)modifiedShape.Clone();
                        if (CommonCutCollision.TrySplitSharedEdges(shapesMatrix.ShapesMatrixEntries, closeShapeTool, texts, commonIds, out sameLineIds, keepEdges, markSingle))
                        {
                            list.Add(commonCutType);
                            commonCutType.Parent = parent;
                            shapesMatrix.AddShapesMatrixEntry(closeShapeTool.CenterOfGravityPoint, sameLineIds, closeShapeTool, modifiedShape, commonCutType, [.. texts.Union(commonIds)]);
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

        private static List<List<CAMShapeTool>> MirrorGroup(List<CAMShapeTool> camShapes, LineTool line)
        {
            return MirrorShapeGroup(camShapes, line);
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
            if (!hasGridArea || !hasBaseShape)
            {
                lineTool.Id = line.Id;
                otherCamShape = CommonCutCommand.FindShapeAcrossLine(otherCamShape, lineTool);
                if (otherCamShape != null)
                {
                    bool flag = true;
                    if (list.Count > 0)
                    {
                        CloseShapeTool closedShapeOuterLayer = list.First().RequireModifiedShape().CAMShapeParam.RequireClosedShapeOuterLayer();
                        CloseShapeTool otherClosedShapeOuterLayer = otherCamShape.CAMShapeParam.RequireClosedShapeOuterLayer();
                        UnitPoint unitPoint = new(otherClosedShapeOuterLayer.CurrentLocation.Location);
                        UnitPoint otherUnitPoint = new(closedShapeOuterLayer.CurrentLocation.Location);
                        if (unitPoint.IsConnected(otherUnitPoint, 0.001))
                        {
                            otherClosedShapeOuterLayer.SetCenterOfGravity();
                            closedShapeOuterLayer.SetCenterOfGravity();
                            UnitPoint thirdUnitPoint = new UnitPoint(0.0, 0.0) - otherClosedShapeOuterLayer.CenterOfGravityPoint;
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
            if (!hasGridArea || !hasBaseShape)
            {
                lineTool.Id = line.Id;
                otherCamShape = CommonCutCommand.FindShapeAcrossLine(otherCamShape, lineTool);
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
                    CloseShapeTool otherClosedShapeOuterLayer = otherCamShape.CAMShapeParam.RequireClosedShapeOuterLayer();
                    UnitPoint unitPoint = new(closedShapeOuterLayer.CurrentLocation.Location);
                    UnitPoint otherUnitPoint = new(otherClosedShapeOuterLayer.CurrentLocation.Location);
                    if (unitPoint.IsConnected(otherUnitPoint, 0.001))
                    {
                        closedShapeOuterLayer.SetCenterOfGravity();
                        otherClosedShapeOuterLayer.SetCenterOfGravity();
                        UnitPoint thirdUnitPoint = new UnitPoint(0.0, 0.0) - closedShapeOuterLayer.CenterOfGravityPoint;
                        UnitPoint centerOfGravityPoint = otherClosedShapeOuterLayer.CenterOfGravityPoint;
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

        private static List<List<CAMShapeTool>> MirrorShapeGroup(List<CAMShapeTool> camShapes, LineTool line)
        {
            List<List<CAMShapeTool>> list = [];
            List<CAMShapeTool> otherCamShapes = [];
            foreach (CAMShapeTool item in camShapes)
            {
                otherCamShapes.Add((CAMShapeTool)item.Clone());
            }
            LineTool lineTool = (LineTool)line.Clone();
            lineTool.Id = line.Id;
            List<CAMShapeTool>? thirdCamShapes = MoveGroupAlongLine(otherCamShapes, lineTool);
            if (thirdCamShapes != null)
            {
                List<CAMShapeTool> fourthCamShapes = [];
                thirdCamShapes.ForEach(camShape =>
                {
                    fourthCamShapes.Add((CAMShapeTool)camShape.Clone());
                });
                list.Add(fourthCamShapes);
            }
            List<CAMShapeTool> variants = [];
            foreach (CAMShapeTool otherCamShape in camShapes)
            {
                variants.Add((CAMShapeTool)otherCamShape.Clone());
            }
            LineTool otherLine = (LineTool)line.Clone();
            otherLine.Id = line.Id;
            foreach (List<CAMShapeTool> camShapeTools in GroupVariants(variants))
            {
                if (camShapeTools != null)
                {
                    list.Insert(0, camShapeTools);
                }
            }
            return list;
        }

        private static CAMShapeTool? MoveAlongLine(CAMShapeTool camShape, LineTool otherLineTool)
        {
            CloseShapeTool closedShapeOuterLayer = camShape.CAMShapeParam.RequireClosedShapeOuterLayer();
            List<IDrawObject> list = [.. closedShapeOuterLayer.CloseShapeParam.DrawingObjects];
            LineTool? lineTool = (from secondLineTool in closedShapeOuterLayer.CloseShapeParam.DrawingObjects.OfType<LineTool>()
                                  where secondLineTool.LineParam.StartPoint.IsConnected(otherLineTool.LineParam.StartPoint) && secondLineTool.LineParam.EndPoint.IsConnected(otherLineTool.LineParam.EndPoint)
                                  select secondLineTool).FirstOrDefault();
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
            UnitPoint offSet = FindOffsetToMove(otherCamShape.CurrentLocation.Location, cAMShapeTool);
            cAMShapeTool.Move(offSet);
            cAMShapeTool.UpdateMeasurementsAndLocation();
            return cAMShapeTool;
        }

        public static UnitPoint FindOffsetToMove(PointF pointF, CAMShapeTool camShapeTool)
        {
            ArgumentNullException.ThrowIfNull(camShapeTool);
            UnitPoint unitPoint = new UnitPoint(camShapeTool.BoundingBox.Location) - camShapeTool.GeometryOffset;
            RectangleF rectangleF = new(new PointF(unitPoint.XWhole, unitPoint.YWhole), camShapeTool.BoundingBox.Size);
            if (rectangleF.Location.X == pointF.X && rectangleF.Location.Y == pointF.Y)
            {
                return UnitPoint.Empty;
            }
            UnitPoint result = new(0.0 - rectangleF.Location.X + pointF.X, 0.0 - rectangleF.Location.Y + pointF.Y);
            return result;
        }

        private static List<CAMShapeTool>? MoveGroupAlongLine(List<CAMShapeTool> camShapes, LineTool? lineTool)
        {
            if (lineTool == null)
            {
                return null;
            }
            List<CAMShapeTool> list = [];
            List<CAMShapeTool> otherCamShapes = [];
            foreach (CAMShapeTool item in camShapes)
            {
                list.Add((CAMShapeTool)item.Clone());
                otherCamShapes.Add((CAMShapeTool)item.Clone());
            }
            LineTool line = LineTool.GetLine(new LineParameter(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint));
            for (int i = 0; i < otherCamShapes.Count; i++)
            {
                CAMShapeTool otherCamShape = otherCamShapes[i];
                GetMirroredShape(ref otherCamShape, line);
                otherCamShape.UpdateMeasurementsAndLocation();
                foreach (CAMShapeTool camShape in list)
                {
                    if (CommonCutGeometry.Overlap(otherCamShape.BoundingBox, camShape.BoundingBox, 3))
                    {
                        return null;
                    }
                }
            }
            RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(otherCamShapes);
            RectangleF otherBoundingRectangle = RectangleHelper.GetBoundingRectangle(list);
            UnitPoint unitPoint = default;
            ref UnitPoint reference = ref unitPoint;
            reference = new UnitPoint(boundingRectangle.Left - otherBoundingRectangle.Left, boundingRectangle.Top - otherBoundingRectangle.Top);
            list.ForEach(cAMShapeTool =>
            {
                cAMShapeTool.Move(unitPoint);
                cAMShapeTool.UpdateMeasurementsAndLocation();
            });
            return list;
        }

        private static List<CAMShapeTool> RotationVariants(CAMShapeTool camShape)
        {
            List<CAMShapeTool> list = [];
            RectangleF boundingBox = camShape.BoundingBox;
            boundingBox.Inflate(CommonConstants.DigitOneTolerance, CommonConstants.DigitOneTolerance);
            CAMShapeTool cAMShapeTool = (CAMShapeTool)camShape.Clone();
            cAMShapeTool.Move(new UnitPoint(horizontalGap, 0.0));
            cAMShapeTool.UpdateMeasurementsAndLocation();
            RectangleF otherBoundingBox = cAMShapeTool.BoundingBox;
            otherBoundingBox.Inflate(CommonConstants.DigitOneTolerance, CommonConstants.DigitOneTolerance);
            if (CommonCutGeometry.Overlap(otherBoundingBox, boundingBox, 3))
            {
                list.Add(cAMShapeTool);
            }
            CAMShapeTool camShapeTool = (CAMShapeTool)camShape.Clone();
            camShapeTool.Move(new UnitPoint(0.0, verticalGap));
            camShapeTool.UpdateMeasurementsAndLocation();
            RectangleF secondBoundingBox = camShapeTool.BoundingBox;
            secondBoundingBox.Inflate(CommonConstants.DigitOneTolerance, CommonConstants.DigitOneTolerance);
            if (CommonCutGeometry.Overlap(secondBoundingBox, boundingBox, 3))
            {
                list.Add(camShapeTool);
            }
            return list;
        }

        private static List<List<CAMShapeTool>> GroupVariants(List<CAMShapeTool> camShapes)
        {
            List<List<CAMShapeTool>> list = [];
            RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(camShapes);
            List<CAMShapeTool> otherCamShapes = [];
            for (int i = 0; i < camShapes.Count; i++)
            {
                CAMShapeTool cAMShapeTool = (CAMShapeTool)camShapes[i].Clone();
                cAMShapeTool.Move(new UnitPoint(horizontalGap, 0.0));
                cAMShapeTool.UpdateMeasurementsAndLocation();
                otherCamShapes.Add(cAMShapeTool);
            }
            RectangleF otherBoundingRectangle = RectangleHelper.GetBoundingRectangle(otherCamShapes);
            otherBoundingRectangle.Inflate(CommonConstants.DigitOneTolerance, CommonConstants.DigitOneTolerance);
            if (CommonCutGeometry.Overlap(otherBoundingRectangle, boundingRectangle, 3))
            {
                list.Add(otherCamShapes);
            }
            List<CAMShapeTool> thirdCamShapes = [];
            for (int j = 0; j < camShapes.Count; j++)
            {
                CAMShapeTool camShapeTool = camShapes[j];
                CAMShapeTool otherCamShapeTool = (CAMShapeTool)camShapeTool.Clone();
                otherCamShapeTool.Move(new UnitPoint(0.0, verticalGap));
                otherCamShapeTool.UpdateMeasurementsAndLocation();
                thirdCamShapes.Add(otherCamShapeTool);
            }
            RectangleF secondBoundingRectangle = RectangleHelper.GetBoundingRectangle(thirdCamShapes);
            secondBoundingRectangle.Inflate(CommonConstants.DigitOneTolerance, CommonConstants.DigitOneTolerance);
            if (CommonCutGeometry.Overlap(secondBoundingRectangle, boundingRectangle, 3))
            {
                list.Add(thirdCamShapes);
            }
            return list;
        }

        private static double DistanceAcrossCuttableLines(List<CAMShapeTool> shapes, LineTool line, bool horizontal)
        {
            IEnumerable<LineTool> others = shapes
                .SelectMany(shape => shape.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.OfType<LineTool>())
                .Where(other => other.OperationMode.Mode is not (CommonEnums.EOperationMode.CommonCutConsider or CommonEnums.EOperationMode.CommoncutIgnore));
            return CommonCutGeometry.DistanceAcrossParallelLines(others, line, horizontal);
        }

        private static RectangleF SnapAreaToBase(UnitPoint unitPoint)
        {
            RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(secondCamShapes);
            double num = unitPoint.XWhole - boundingRectangle.Location.X;
            double offsetY = unitPoint.YWhole - boundingRectangle.Location.Y;
            if (num > 0.0 && offsetY > 0.0)
            {
                offsetY += boundingRectangle.Height - (offsetY % boundingRectangle.Height);
                num += boundingRectangle.Width - (num % boundingRectangle.Width);
                return new RectangleF(boundingRectangle.Location.X, boundingRectangle.Location.Y, num, offsetY);
            }
            if (num > 0.0 && offsetY < 0.0)
            {
                double left = boundingRectangle.Left;
                double yWhole = unitPoint.YWhole;
                offsetY = Math.Abs(boundingRectangle.Bottom - unitPoint.YWhole);
                double gapY = boundingRectangle.Height - (offsetY % boundingRectangle.Height);
                offsetY += gapY;
                yWhole -= gapY;
                num += boundingRectangle.Width - (num % boundingRectangle.Width);
                return new RectangleF(left, yWhole, num, offsetY);
            }
            if (num < 0.0 && offsetY > 0.0)
            {
                double xWhole = unitPoint.XWhole;
                double top = boundingRectangle.Top;
                num = boundingRectangle.Right - unitPoint.XWhole;
                offsetY = unitPoint.YWhole - boundingRectangle.Top;
                offsetY += boundingRectangle.Height - (offsetY % boundingRectangle.Height);
                double gapX = boundingRectangle.Width - (num % boundingRectangle.Width);
                num += gapX;
                xWhole -= gapX;
                return new RectangleF(xWhole, top, num, offsetY);
            }
            double otherXWhole = unitPoint.XWhole;
            double otherYWhole = unitPoint.YWhole;
            num = boundingRectangle.Right - unitPoint.XWhole;
            offsetY = boundingRectangle.Bottom - unitPoint.YWhole;
            double secondGapX = boundingRectangle.Width - (num % boundingRectangle.Width);
            double secondGapY = boundingRectangle.Height - (offsetY % boundingRectangle.Height);
            num += secondGapX;
            offsetY += secondGapY;
            otherXWhole -= secondGapX;
            otherYWhole -= secondGapY;
            return new RectangleF(otherXWhole, otherYWhole, num, offsetY);
        }

        private RectangleF AreaFromMouse(int row, CAMShapeTool? camShape = null)
        {
            camShape ??= BaseShape;
            double num = MousePoint.XWhole - camShape.CurrentLocation.X;
            double deltaY = MousePoint.YWhole - camShape.CurrentLocation.Y;
            return num > 0.0 && deltaY > 0.0
                ? new RectangleF(previousBounds.Left, previousBounds.Top + (row * camShape.BoundingBox.Height), previousBounds.Width, camShape.BoundingBox.Height)
                : num > 0.0 && deltaY < 0.0
                ? new RectangleF(previousBounds.Left, camShape.BoundingBox.Top - (row * camShape.BoundingBox.Height), previousBounds.Width, camShape.BoundingBox.Height)
                : num < 0.0 && deltaY > 0.0
                ? new RectangleF(previousBounds.Left, previousBounds.Top + (row * camShape.BoundingBox.Height), previousBounds.Width, camShape.BoundingBox.Height)
                : new RectangleF(previousBounds.Left, camShape.BoundingBox.Top - (row * camShape.BoundingBox.Height), previousBounds.Width, camShape.BoundingBox.Height);
        }

        private RectangleF GroupAreaFromMouse(int row)
        {
            RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(secondCamShapes);
            double num = MousePoint.XWhole - boundingRectangle.X;
            double deltaY = MousePoint.YWhole - boundingRectangle.Y;
            return num > 0.0 && deltaY > 0.0
                ? new RectangleF(previousBounds.Left, previousBounds.Top + (row * boundingRectangle.Height), previousBounds.Width, boundingRectangle.Height)
                : num > 0.0 && deltaY < 0.0
                ? new RectangleF(previousBounds.Left, boundingRectangle.Top - (row * boundingRectangle.Height), previousBounds.Width, boundingRectangle.Height)
                : num < 0.0 && deltaY > 0.0
                ? new RectangleF(previousBounds.Left, previousBounds.Top + (row * boundingRectangle.Height), previousBounds.Width, boundingRectangle.Height)
                : new RectangleF(previousBounds.Left, boundingRectangle.Top - (row * boundingRectangle.Height), previousBounds.Width, boundingRectangle.Height);
        }

        private static void MirrorDrawObjects(double xWhole, IEnumerable<IDrawObject> drawObjects, CommonEnums.EFlipType eFlipType)
        {
            foreach (IDrawObject item in drawObjects)
            {
                if (item is ArcTool)
                {
                    UnitPoint[] points = item.ShapeParam.Points;
                    UnitPoint[] array = new UnitPoint[points.Length];
                    for (int i = 0; i < points.Length; i++)
                    {
                        UnitPoint unitPoint = (eFlipType != CommonEnums.EFlipType.XFlip) ? new UnitPoint(points[i].X, xWhole) : new UnitPoint(xWhole, points[i].Y);
                        ref UnitPoint reference = ref array[points.Length - i - 1];
                        reference = PointHelper.GetRotatedPoint(points[i], unitPoint, 180.0);
                    }
                    item.ShapeParam.Points = array;
                }
                else
                {
                    UnitPoint[] otherPoints = item.ShapeParam.Points;
                    UnitPoint[] unitPoints = new UnitPoint[otherPoints.Length];
                    for (int j = 0; j < otherPoints.Length; j++)
                    {
                        UnitPoint secondUnitPoint = (eFlipType != CommonEnums.EFlipType.XFlip) ? new UnitPoint(otherPoints[j].X, xWhole) : new UnitPoint(xWhole, otherPoints[j].Y);
                        ref UnitPoint otherReference = ref unitPoints[j];
                        otherReference = PointHelper.GetRotatedPoint(otherPoints[j], secondUnitPoint, 180.0);
                    }
                    item.ShapeParam.Points = unitPoints;
                }
            }
        }

        private static void MirrorAcrossLine(ref List<IDrawObject> drawObjects, LineTool line)
        {
            double xWhole;
            if (line.LineParam.StartPoint.XWhole.EqualsInPrecision4(line.LineParam.EndPoint.XWhole))
            {
                xWhole = LineHelper.LineMidpoint(line.LineParam.StartPoint, line.LineParam.EndPoint).XWhole;
                MirrorDrawObjects(xWhole, drawObjects, CommonEnums.EFlipType.XFlip);
                return;
            }
            if (line.LineParam.StartPoint.YWhole.EqualsInPrecision4(line.LineParam.EndPoint.YWhole))
            {
                xWhole = LineHelper.LineMidpoint(line.LineParam.StartPoint, line.LineParam.EndPoint).YWhole;
                MirrorDrawObjects(xWhole, drawObjects, CommonEnums.EFlipType.YFlip);
                return;
            }
            double degree = LineHelper.LineAngle(line.LineParam.StartPoint, line.LineParam.EndPoint);
            UnitPoint unitPoint = line.LineParam.StartPoint;
            line.RotateShape(0.0 - degree, unitPoint);
            drawObjects.ForEach(drawObject =>
            {
                drawObject.RotateShape(0.0 - degree, unitPoint);
            });
            xWhole = LineHelper.LineMidpoint(line.LineParam.StartPoint, line.LineParam.EndPoint).YWhole;
            MirrorDrawObjects(xWhole, drawObjects, CommonEnums.EFlipType.YFlip);
            drawObjects.ForEach(otherDrawObject =>
            {
                otherDrawObject.RotateShape(degree, unitPoint);
            });
        }

        private static void MirrorContour(ref CloseShapeTool closeShape, LineTool line)
        {
            List<IDrawObject> drawingObjects = closeShape.CloseShapeParam.DrawingObjects;
            MirrorAcrossLine(ref drawingObjects, line);
            closeShape.CloseShapeParam.DrawingObjects = drawingObjects;
        }

        public static void GetMirroredShape(ref CAMShapeTool camShapeTool, LineTool line)
        {
            ArgumentNullException.ThrowIfNull(camShapeTool);
            CloseShapeTool contour = camShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer();
            ArgumentNullException.ThrowIfNull(line);
            MirrorContour(ref contour, (LineTool)line.Clone());
            camShapeTool.CAMShapeParam.ClosedShapeOuterLayer = contour;
            camShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().ForceUpdate();
            for (int i = 0; i < camShapeTool.CAMShapeParam.ClosedShapeInnerObjects.Count; i++)
            {
                CloseShapeTool closeShape = camShapeTool.CAMShapeParam.ClosedShapeInnerObjects[i];
                MirrorContour(ref closeShape, (LineTool)line.Clone());
                camShapeTool.CAMShapeParam.ClosedShapeInnerObjects[i] = closeShape;
            }
            for (int j = 0; j < camShapeTool.CAMShapeParam.MarkingShapes.Count; j++)
            {
                CloseShapeTool otherCloseShape = camShapeTool.CAMShapeParam.MarkingShapes[j];
                MirrorContour(ref otherCloseShape, (LineTool)line.Clone());
                camShapeTool.CAMShapeParam.MarkingShapes[j] = otherCloseShape;
            }
            for (int k = 0; k < camShapeTool.CAMShapeParam.OpenShapes.Count; k++)
            {
                CloseShapeTool thirdCloseShape = camShapeTool.CAMShapeParam.OpenShapes[k];
                MirrorContour(ref thirdCloseShape, (LineTool)line.Clone());
                camShapeTool.CAMShapeParam.OpenShapes[k] = thirdCloseShape;
            }
            List<IDrawObject> drawObjects = [.. camShapeTool.CAMShapeParam.CommonCutObjects];
            MirrorAcrossLine(ref drawObjects, (LineTool)line.Clone());
        }

        private bool HasShapeCenteredAt(UnitPoint unitPoint)
        {
            return fifthCamShapes.Any(camShape => camShape.BoundingBoxCenter.EqualsInPrecision(unitPoint, 0.09));
        }

        private bool IsAlreadyPlaced(List<CAMShapeTool> camShapes)
        {
            foreach (List<CAMShapeTool> item in camShapesList)
            {
                using List<CAMShapeTool>.Enumerator enumerator = camShapes.GetEnumerator();
                while (enumerator.MoveNext())
                {
                    Func<CAMShapeTool, bool>? func = null;
                    CAMShapeTool camShape = enumerator.Current;
                    func = cAMShapeTool => cAMShapeTool.BoundingBoxCenter.EqualsInPrecision(camShape.BoundingBoxCenter, 0.09);
                    if (item.Any(func))
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        private bool OverlapsCommonCutLines(CloseShapeTool closeShape)
        {
            UnitPoint[] points = [.. closeShape.CloseShapeParam.DrawingObjects.Select(drawObject =>
            {
                if (drawObject is LineTool line)
                {
                    LineParameter lineParam = line.LineParam;
                    return LineHelper.LineMidpointWhole(lineParam.StartPoint, lineParam.EndPoint);
                }
                return drawObject is CurveTool curveTool
                    ? curveTool.CurveParam.ArcCenter
                    : (drawObject is ArcTool arcTool) ? arcTool.ArcParam.ArcCenter : drawObject.GetPolylinePoints(isAllPoints: false).Last();
            })];
            return IsIntersectWithOthers(points);
        }

        private bool AnyOverlapsPlaced(List<CAMShapeTool> camShapes)
        {
            List<UnitPoint> points = [];
            foreach (CAMShapeTool item in camShapes)
            {
                CloseShapeTool closedShapeOuterLayer = item.CAMShapeParam.RequireClosedShapeOuterLayer();
                _ = closedShapeOuterLayer.CloseShapeParam.DrawingObjects.Select(drawObject =>
                {
                    if (drawObject is LineTool line)
                    {
                        LineParameter lineParam = line.LineParam;
                        return LineHelper.LineMidpointWhole(lineParam.StartPoint, lineParam.EndPoint);
                    }
                    return drawObject is CurveTool curveTool
                        ? curveTool.CurveParam.ArcCenter
                        : (drawObject is ArcTool arcTool) ? arcTool.ArcParam.ArcCenter : drawObject.GetPolylinePoints(isAllPoints: false).Last();
                }).ToArray();
            }
            return IsIntersectWithOthersForMultiSelect(points);
        }

        public bool IsIntersectWithOthers(IEnumerable<UnitPoint> items)
        {
            return fifthCamShapes.Select(camShape => camShape.CAMShapeParam.RequireClosedShapeOuterLayer()).Any(closeShape => items.Any(unitPoint => !closeShape.IsPointOn(unitPoint, isAllPoints: false, 0.1) && closeShape.IsPointInside(unitPoint)));
        }

        public bool IsIntersectWithOthersForMultiSelect(IEnumerable<UnitPoint> items)
        {
            using List<List<CAMShapeTool>>.Enumerator enumerator = camShapesList.GetEnumerator();
            if (enumerator.MoveNext())
            {
                List<CAMShapeTool> current = enumerator.Current;
                return current.Select(camShape => camShape.CAMShapeParam.RequireClosedShapeOuterLayer()).Any(closeShape => items.Any(unitPoint => !closeShape.IsPointOn(unitPoint, isAllPoints: false, 0.1) && closeShape.IsPointInside(unitPoint)));
            }
            return false;
        }

        private bool CollidesWithPlaced(CloseShapeTool closeShape, ref List<string> texts)
        {
            texts = [];
            RectangleF rectangleF = closeShape.BoundingBox;
            rectangleF.Inflate(1.0, 1.0);
            IEnumerable<CAMShapeTool> enumerable = fifthCamShapes.Where(camShape => camShape.CAMShapeParam.RequireClosedShapeOuterLayer().BoundingBox.IntersectsWith(rectangleF));
            foreach (CAMShapeTool item in enumerable)
            {
                CloseShapeTool closedShapeOuterLayer = item.CAMShapeParam.RequireClosedShapeOuterLayer();
                List<string> sameSegmentIds = [];
                Dictionary<string, List<string>> lookup = [];
                ManualNestingCollisionResult manualNestingCollisionResult = CommonCutCollision.Collide(closedShapeOuterLayer, closeShape, sameSegmentIds, lookup);
                if (manualNestingCollisionResult.IntersectionResult != IntersectionDetectionHelper.IntersectionResult.NoIntersection)
                {
                    return false;
                }
            }
            return true;
        }

        private bool GroupCollidesWithPlaced(List<CAMShapeTool> camShapes, ref List<string> texts)
        {
            foreach (CAMShapeTool item in camShapes)
            {
                CloseShapeTool closedShapeOuterLayer = item.CAMShapeParam.RequireClosedShapeOuterLayer();
                texts = [];
                RectangleF rectangleF = closedShapeOuterLayer.BoundingBox;
                rectangleF.Inflate(1.0, 1.0);
                List<CAMShapeTool> list = [];
                foreach (List<CAMShapeTool> otherCamShapes in camShapesList)
                {
                    list.AddRange(otherCamShapes.Where(camShape => camShape.CAMShapeParam.RequireClosedShapeOuterLayer().BoundingBox.IntersectsWith(rectangleF)));
                }
                foreach (CAMShapeTool otherCamShape in list)
                {
                    CloseShapeTool otherClosedShapeOuterLayer = otherCamShape.CAMShapeParam.RequireClosedShapeOuterLayer();
                    List<string> sameSegmentIds = [];
                    Dictionary<string, List<string>> lookup = [];
                    ManualNestingCollisionResult manualNestingCollisionResult = CommonCutCollision.Collide(otherClosedShapeOuterLayer, closedShapeOuterLayer, sameSegmentIds, lookup);
                    if (manualNestingCollisionResult.IntersectionResult != IntersectionDetectionHelper.IntersectionResult.NoIntersection)
                    {
                        return false;
                    }
                }
                foreach (CAMShapeTool thirdCamShape in list)
                {
                    CloseShapeTool secondClosedShapeOuterLayer = thirdCamShape.CAMShapeParam.RequireClosedShapeOuterLayer();
                    List<string> otherSameSegmentIds = [];
                    Dictionary<string, List<string>> overlapIds = [];
                    _ = CommonCutCollision.Collide(secondClosedShapeOuterLayer, closedShapeOuterLayer, otherSameSegmentIds, overlapIds);
                }
            }
            return true;
        }

    }
}
