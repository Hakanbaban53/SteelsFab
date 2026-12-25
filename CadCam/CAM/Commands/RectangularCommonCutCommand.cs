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
using System.Threading;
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

        private ShapesMatrix? shapesMatrix_0;

        private bool bool_3;

        private CAMShapeTool? camshapeTool_0;

        private static readonly List<CAMShapeTool> list_0 = [];

        private RectangleF rectangleF_0;

        private int int_4;

        private bool bool_4;

        private bool bool_5;

        private RectangleF rectangleF_1;

        private int int_5 = -1;

        private static double double_4;

        private static double double_5;

        private int int_6;

        private int int_7;

        private readonly List<CAMShapeTool> list_1 = [];

        private readonly List<List<CAMShapeTool>> list_2 = [];

        private bool bool_6;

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

        public override void Cancel()
        {
            if (CurrentOperationStatus != CommandEnums.CommandStatus.CommonCutEdgeSelect)
            {
                UndoRedoCommand undoRedoCommand = new(CommonEnums.ECommandType.Undo)
                {
                    CurrentCanvas = CurrentCanvas
                };
                UndoRedoCommand undoRedoCommand2 = undoRedoCommand;
                undoRedoCommand2.Execute();
            }
        }

        private void HandleSelectionStep()
        {
            switch (CurrentOperationStatus)
            {
                case CommandEnums.CommandStatus.CommonCutEdgeSelect:
                    {
                        if (CurrentCanvas is not CamCanvas wpfcamCanvas_)
                        {
                            break;
                        }
                        IDrawObject drawObject = CurrentCanvas.DataModel.SelectedObjects.ToList().First();
                        CAMShapeTool? camshapeTool_ = drawObject as CAMShapeTool;
                        if (!HasNoExistingLead(wpfcamCanvas_, camshapeTool_ ?? throw new UnreachableException("camshapeTool_ has no value.")))
                        {
                            break;
                        }
                        if (CurrentCanvas.DataModel.SelectedObjects.Any(idrawObject_0 => ((CAMShapeTool)idrawObject_0).CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId))
                        {
                            List<CAMShapeTool> list = [.. CurrentCanvas.DataModel.SelectedObjects.Cast<CAMShapeTool>()];
                            List<int> list2 = [.. list.Select(cAMShapeTool => cAMShapeTool.CommoncutGroupId).Distinct()];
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
                            List<string> list3 = [.. list.Select(cAMShapeTool => cAMShapeTool.Id).Distinct()];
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
                                if (flag = HasCuttableLines(item, wpfcamCanvas_))
                                {
                                    BaseShape = (CAMShapeTool)item.Clone();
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
                            if (!HasCuttableLines(camshapeTool_, wpfcamCanvas_))
                            {
                                break;
                            }
                            CurrentOperationStatus = CommandEnums.CommandStatus.CommonCutEdgeSelected;
                        }
                        if (!bool_3)
                        {
                            PrepareBaseShape();
                            bool_3 = true;
                        }
                        break;
                    }
                case CommandEnums.CommandStatus.CommonCutEdgeSelected:
                    if (bool_3)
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
            }
            else if (CurrentCanvas is not CadCanvas)
            {
                bool_3 = false;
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
                if (drawObjects.Any(idrawObject_0 => ((CAMShapeTool)idrawObject_0).CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId))
                {
                    List<CAMShapeTool> list = [.. drawObjects.Cast<CAMShapeTool>()];
                    List<int> list2 = [.. list.Select(camshapeTool_1 => camshapeTool_1.CommoncutGroupId).Distinct()];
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
                    List<string> list3 = [.. list.Select(camshapeTool_1 => camshapeTool_1.Id).Distinct()];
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
                    if (cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().IsSymmetricAfterYFlip(0.01))
                    {
                        bool_5 = true;
                    }
                    if (cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().IsSymmetricAfterXFlip(0.01))
                    {
                        bool_4 = true;
                    }
                    using (List<CAMShapeTool>.Enumerator enumerator = list.GetEnumerator())
                    {
                        while (enumerator.MoveNext())
                        {
                            Predicate<LeadPoint>? predicate = null;
                            CAMShapeTool shape = enumerator.Current;
                            ToolPath toolPath = wPFCamCanvas.ToolPath;
                            predicate = leadPoint_0 => leadPoint_0.CamShape != null && leadPoint_0.RequireCamShape().UniqueID == shape.UniqueID;
                            toolPath.RemoveAll(predicate);
                        }
                    }
                    list.ForEach(camshapeTool_1 =>
                    {
                        list_1.Add((CAMShapeTool)camshapeTool_1.Clone());
                    });
                    BaseShape = CommonCutGeometry.RoundOutline((CAMShapeTool)BaseShape.Clone(), 3);
                    CAMShapeTool? cAMShapeTool2 = drawObjects.First() as CAMShapeTool;
                    GeneratedCurveAddRemoveHelper.RemoveGeneratedCurves(cAMShapeTool);
                    string? string_ = Convert.ToString((cAMShapeTool2 ?? throw new UnreachableException("cAMShapeTool2 has no value.")).Data, CultureInfo.CurrentCulture);
                    IPartInfo? partInfoFromData = PartPanelHelper.GetPartInfoFromData(string_, wPFCamCanvas);
                    if (partInfoFromData == null)
                    {
                        return;
                    }
                    partInfoFromData.UpdateNestedPartQuantity(-list_1.Count, wPFCamCanvas.CurrentSheetReplicateCount);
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
                        CAMShapeTool cAMShapeTool3 = (CAMShapeTool)BaseShape.Clone();
                        LineTool lineTool_ = cAMShapeTool3.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.OfType<LineTool>().ElementAt(int_5);
                        List<CAMShapeTool> camShapes = [.. drawObjects.Cast<CAMShapeTool>()];
                        double_4 = DistanceAcrossCuttableLines(camShapes, lineTool_, horizontal: true);
                        double_5 = DistanceAcrossCuttableLines(camShapes, lineTool_, horizontal: false);
                    }
                    List<IDrawObject> otherDrawObjects = [];
                    foreach (CAMShapeTool item in list)
                    {
                        otherDrawObjects.AddRange([.. item.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.Where(idrawObject_0 => idrawObject_0.ObjectType == CommonEnums.EShape.Line && idrawObject_0.OperationMode.Mode == CommonEnums.EOperationMode.Cutting)]);
                    }
                    otherDrawObjects = ShapeHelper.ArrangeShapesInContinuousOrder(otherDrawObjects, CommonEnums.EArc3PDirection.kCW);
                    int num3 = 0;
                    while (true)
                    {
                        if (num3 < otherDrawObjects.Count)
                        {
                            IDrawObject drawObject = otherDrawObjects[num3];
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
                cAMShapeTool = drawObjects.First() as CAMShapeTool ?? throw new UnreachableException("cAMShapeTool has no value.");
                GeneratedCurveAddRemoveHelper.RemoveGeneratedCurves(cAMShapeTool);
                if (cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().IsSymmetricAfterYFlip(0.01))
                {
                    bool_5 = true;
                }
                if (cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().IsSymmetricAfterXFlip(0.01))
                {
                    bool_4 = true;
                }
                CAMShapeTool cAMShapeTool4 = (CAMShapeTool)cAMShapeTool.Clone();
                cAMShapeTool = cAMShapeTool4;
                BaseShape = cAMShapeTool;
                wPFCamCanvas.ToolPath.RemoveAll(leadPoint_0 => leadPoint_0.CamShape != null && leadPoint_0.RequireCamShape().UniqueID == ((CAMShapeTool)drawObjects.First()).UniqueID);
                BaseShape = CommonCutGeometry.RoundOutline((CAMShapeTool)BaseShape.Clone(), 3);
                CAMShapeTool? cAMShapeTool5 = drawObjects.First() as CAMShapeTool;
                string? string_2 = Convert.ToString((cAMShapeTool5 ?? throw new UnreachableException("cAMShapeTool5 has no value.")).Data, CultureInfo.CurrentCulture);
                IPartInfo? partInfoFromData2 = PartPanelHelper.GetPartInfoFromData(string_2, wPFCamCanvas);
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
                        CAMShapeTool cAMShapeTool6 = (CAMShapeTool)BaseShape.Clone();
                        LineTool line = cAMShapeTool6.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.OfType<LineTool>().ElementAt(int_5);
                        double_4 = CommonCutGeometry.DistanceAcrossParallelLines(cAMShapeTool6.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.OfType<LineTool>(), line, horizontal: true);
                        double_5 = CommonCutGeometry.DistanceAcrossParallelLines(cAMShapeTool6.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.OfType<LineTool>(), line, horizontal: false);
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
                                item.ForEach(camshapeTool_1 =>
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
                    list_1.ForEach(camshapeTool_1 =>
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

        private void CommitPreview()
        {
            CurrentCanvas.DataModel.BackgroundLayer.DeleteAll();
            if (CurrentCanvas is CamCanvas)
            {
                if (bool_6)
                {
                    if (list_2.Count > 0)
                    {
                        int num = 0;
                        List<CAMShapeTool> list = [];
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
                            foreach (CAMShapeTool camShape in shapesInCuttingOrder)
                            {
                                List<IDrawObject> drawObjects = camShape.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.CloneWithSameId();
                                GeneratedCurveAddRemoveHelper.RemoveGeneratedCurves(camShape);
                                CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoShapeModify(camShape.UniqueID, camShape.CAMShapeParam.RequireClosedShapeOuterLayer().Id, drawObjects));
                            }
                            CommonCutBySelectionCommand.ProcessCommoncutLinesByLengthForMoveLead(shapesInCuttingOrder);
                            int int_0 = ApplicationExtensions.GetNextBaseIndex();
                            shapesInCuttingOrder.ForEach(camshapeTool_0 =>
                            {
                                camshapeTool_0.IsSelected = false;
                                camshapeTool_0.CommoncutGroupId = int_0;
                            });
                            CamCanvas wPFCamCanvas = CurrentCanvas as CamCanvas ?? throw new UnreachableException("wPFCamCanvas has no value.");
                            PartPanelHelper.GetPartInfoFromData((BaseShape.Data ?? throw new UnreachableException("Data has no value.")).ToString(), wPFCamCanvas)?.UpdateNestedPartQuantity(shapesInCuttingOrder.Count, wPFCamCanvas.CurrentSheetReplicateCount);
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
                    foreach (CAMShapeTool otherCamShape in shapesInCuttingOrder2)
                    {
                        List<IDrawObject> otherDrawObjects = otherCamShape.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.CloneWithSameId();
                        GeneratedCurveAddRemoveHelper.RemoveGeneratedCurves(otherCamShape);
                        CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoShapeModify(otherCamShape.UniqueID, otherCamShape.CAMShapeParam.RequireClosedShapeOuterLayer().Id, otherDrawObjects));
                    }
                    CommonCutBySelectionCommand.ProcessCommoncutLinesByLengthForMoveLead(shapesInCuttingOrder2);
                    int int_1 = ApplicationExtensions.GetNextBaseIndex();
                    shapesInCuttingOrder2.ForEach(camshapeTool_0 =>
                    {
                        camshapeTool_0.IsSelected = false;
                        camshapeTool_0.CommoncutGroupId = int_1;
                    });
                    CamCanvas wPFCamCanvas2 = CurrentCanvas as CamCanvas ?? throw new UnreachableException("wPFCamCanvas2 has no value.");
                    PartPanelHelper.GetPartInfoFromData((BaseShape.Data ?? throw new UnreachableException("Data has no value.")).ToString(), wPFCamCanvas2)?.UpdateNestedPartQuantity(shapesInCuttingOrder2.Count, wPFCamCanvas2.CurrentSheetReplicateCount);
                    CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
                }
            }
            CurrentCanvas.SetCommand(new NoneCommand());
        }

        private bool UpdatePreviewArea()
        {
            UnitPoint unitPoint_ = CommonCutGeometry.ClampInside(rectangleF_1, MousePoint);
            RectangleF rectangleF_ = CommonCutGeometry.GridAreaTowards(BaseShape, unitPoint_);
            if (bool_6)
            {
                rectangleF_ = SnapAreaToBase(unitPoint_);
            }
            if (!rectangleF_.Equals(rectangleF_0))
            {
                if (!rectangleF_1.ContainsIn4Precision(rectangleF_))
                {
                    rectangleF_ = CommonCutGeometry.ClampInside(rectangleF_1, rectangleF_);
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
                    int_6 = Convert.ToInt32(rectangleF_0.Height / BaseShape.BoundingBox.Height);
                    int_7 = Convert.ToInt32(rectangleF_0.Width / BaseShape.BoundingBox.Width);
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
                    if (bool_6)
                    {
                        return RepeatShapeGroup(list_1);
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
            list_1.Clear();
            list_1.Add(BaseShape);
            RectangleF rectangleF_ = rectangleF_0;
            rectangleF_.Inflate(1.0, 1.0);
            FillAreaWithShape(0, 1, list_1.Last(), rectangleF_, bool_7: false);
            return true;
        }

        private bool RepeatShapeGroup(List<CAMShapeTool> camShapes)
        {
            if (!UpdatePreviewArea())
            {
                return false;
            }
            list_2.Clear();
            list_2.Add([.. camShapes]);
            RectangleF rectangleF_ = rectangleF_0;
            rectangleF_.Inflate(1.0, 1.0);
            List<CAMShapeTool> otherCamShapes = list_2.Last();
            int num = 1;
            List<CAMShapeTool> list = list_2.Last();
            for (int i = 0; i < int_6; i++)
            {
                for (int j = num; j < int_7; j++)
                {
                    FillAreaWithGroup(i, otherCamShapes, rectangleF_);
                    otherCamShapes = list_2.Last();
                    if (j == 0)
                    {
                        list = list_2.Last();
                    }
                }
                num = 0;
                otherCamShapes = list;
            }
            return true;
        }

        private void FillAreaWithShape(int int_8, int int_9, CAMShapeTool camShape, RectangleF rectangleF_2, bool bool_7)
        {
            CAMShapeTool cAMShapeTool = (CAMShapeTool)camShape.Clone();
            Configuration configurationSettings = CurrentCanvas.ConfigurationSettings;
            List<IDrawObject> list = [.. cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.Where(idrawObject_0 => idrawObject_0.ObjectType == CommonEnums.EShape.Line)];
            IDrawObject item = list[int_5];
            list = [.. list.OrderByDescending(idrawObject_0 => ((LineParameter)idrawObject_0.ShapeParam).Length)];
            int itemIndex = list.IndexOf(item);
            List<int> list2 = [];
            if (itemIndex != -1)
            {
                list2.Add(itemIndex);
                list2.AddRange(from num2 in Enumerable.Range(0, list.Count)
                               where num2 != itemIndex
                               select num2);
            }
            else
            {
                list2.AddRange(Enumerable.Range(0, list.Count));
            }
            List<IDrawObject> list_ = CommonCutGeometry.StartAtLeftmostLine(cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects);
            bool flag = false;
            foreach (int item2 in list2)
            {
                IDrawObject drawObject = list[item2];
                RectangleF rectangleF = AreaFromMouse(int_8);
                RectangleF rectangleF2 = rectangleF;
                rectangleF2.Inflate(1.0, 1.0);
                foreach (CommonCutType commonCutType in CreateCommonCutCandidates(cAMShapeTool, drawObject as LineTool ?? throw new UnreachableException("drawObject has no value.")))
                {
                    CAMShapeTool? modifiedShape = commonCutType.RequireModifiedShape();
                    CloseShapeTool? closeShapeTool = CloseShapeTool.GetClosedShape(modifiedShape.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects, configurationSettings.ToleranceValue, bool0: false, bool1: false).FirstOrDefault();
                    if (closeShapeTool == null)
                    {
                        continue;
                    }
                    closeShapeTool.FamilyId = modifiedShape.CAMShapeParam.RequireClosedShapeOuterLayer().FamilyId;
                    modifiedShape.CAMShapeParam.ClosedShapeOuterLayer = closeShapeTool;
                    if (!rectangleF_2.ContainsIn4Precision(closeShapeTool.BoundingBox) || !rectangleF2.ContainsIn4Precision(closeShapeTool.BoundingBox))
                    {
                        continue;
                    }
                    if (list_1.Count >= int_4)
                    {
                        break;
                    }
                    if (!HasShapeCenteredAt(modifiedShape.BoundingBoxCenter) && !OverlapsCommonCutLines(closeShapeTool))
                    {
                        HashSet<string> hashSet_ = [];
                        HashSet<string> hashSet_2 = [];
                        List<string> list_2 = [];
                        modifiedShape = (CAMShapeTool)modifiedShape.Clone();
                        if (CollidesWithPlaced(closeShapeTool, ref list_2))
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
            CAMShapeTool otherCamShape = list_1.Last();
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
                otherCamShape = list_1[num];
            }
            FillAreaWithShape(int_8, int_9, otherCamShape, rectangleF_2, bool_7);
        }

        private void FillAreaWithGroup(int int_8, List<CAMShapeTool> list_3, RectangleF rectangleF_2)
        {
            int int_10 = 0;
            list_2.ForEach(list5 =>
            {
                int_10 += list5.Count;
            });
            Configuration configurationSettings = CurrentCanvas.ConfigurationSettings;
            List<IDrawObject> list = [];
            foreach (CAMShapeTool camShape in list_3)
            {
                list.AddRange([.. camShape.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.Where(idrawObject_0 => idrawObject_0.ObjectType == CommonEnums.EShape.Line && idrawObject_0.OperationMode.Mode == CommonEnums.EOperationMode.Cutting)]);
            }
            list = ShapeHelper.ArrangeShapesInContinuousOrder(list, CommonEnums.EArc3PDirection.kCW);
            IDrawObject item = list[int_5];
            list = [.. list.OrderByDescending(idrawObject_0 => ((LineParameter)idrawObject_0.ShapeParam).Length)];
            int itemIndex = list.IndexOf(item);
            List<int> list2 = [];
            if (itemIndex != -1)
            {
                list2.Add(itemIndex);
                list2.AddRange(from num in Enumerable.Range(0, list.Count)
                               where num != itemIndex
                               select num);
            }
            else
            {
                list2.AddRange(Enumerable.Range(0, list.Count));
            }
            List<IDrawObject> outline = [];
            list_3.ForEach(camshapeTool_0 =>
            {
                outline.AddRange([.. camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.Where(idrawObject_0 => idrawObject_0.OperationMode.Mode is not CommonEnums.EOperationMode.CommoncutIgnore and not CommonEnums.EOperationMode.CommonCutConsider)]);
            });
            List<IDrawObject> drawObjects = CommonCutGeometry.StartAtLeftmostLine(outline);
            bool flag = false;
            bool flag2 = false;
            RectangleF rectangleF = GroupAreaFromMouse(int_8);
            RectangleF rectangleF2 = rectangleF;
            rectangleF2.Inflate(1.0, 1.0);
            foreach (int item3 in list2)
            {
                IDrawObject drawObject = list[item3];
                List<List<CAMShapeTool>> camShapes = [];
                camShapes = MirrorGroup(list_3, drawObject as LineTool ?? throw new UnreachableException("drawObject has no value."));
                foreach (List<CAMShapeTool> otherCamShapes in camShapes)
                {
                    if (otherCamShapes.Count < list_3.Count)
                    {
                        continue;
                    }
                    List<CAMShapeTool> thirdCamShapes = [];
                    foreach (CAMShapeTool otherCamShape in otherCamShapes)
                    {
                        CAMShapeTool cAMShapeTool = otherCamShape;
                        CloseShapeTool? closeShapeTool = CloseShapeTool.GetClosedShape(cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects, configurationSettings.ToleranceValue, bool0: false, bool1: false).FirstOrDefault();
                        if (closeShapeTool != null)
                        {
                            cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer = closeShapeTool;
                            thirdCamShapes.Add(cAMShapeTool);
                        }
                    }
                    RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(thirdCamShapes);
                    if (!rectangleF_2.ContainsIn4Precision(boundingRectangle) || !rectangleF2.ContainsIn4Precision(boundingRectangle))
                    {
                        continue;
                    }
                    if (int_10 < int_4)
                    {
                        if (!IsAlreadyPlaced(thirdCamShapes) && !AnyOverlapsPlaced(thirdCamShapes))
                        {
                            List<CAMShapeTool> fourthCamShapes = [];
                            thirdCamShapes.ForEach(camshapeTool_0 =>
                            {
                                fourthCamShapes.Add((CAMShapeTool)camshapeTool_0.Clone());
                            });
                            HashSet<string> hashSet_ = [];
                            HashSet<string> hashSet_2 = [];
                            List<string> list_7 = [];
                            if (GroupCollidesWithPlaced(thirdCamShapes, ref list_7))
                            {
                                list_2.Add(fourthCamShapes);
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
                    _ = list_2.Remove(item6);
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
            ExtendPairs(shapesMatrix.ShapesMatrixEntries.Last().CommonCutType, shapesMatrix, bool_);
            return true;
        }

        private void ExtendPairs(CommonCutType parent, ShapesMatrix shapesMatrix, bool bool_7)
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
                    closeShapeTool.FamilyId = modifiedShape.CAMShapeParam.RequireClosedShapeOuterLayer().FamilyId;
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
                        bool bool_8 = ManualCommonCutType != CommonEnums.ManualCommonCutType.MovementFirst;
                        HashSet<string> commonIds = [];
                        List<string> sameLineIds = [];
                        modifiedShape = (CAMShapeTool)modifiedShape.Clone();
                        if (CommonCutCollision.TrySplitSharedEdges(shapesMatrix.ShapesMatrixEntries, closeShapeTool, hashSet_, commonIds, out sameLineIds, bool_8, bool_7))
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
            if (!bool_5 || !bool_4)
            {
                lineTool.Id = line.Id;
                otherCamShape = CommonCutCommand.FindShapeAcrossLine(otherCamShape, lineTool);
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
            List<CAMShapeTool> list4 = [];
            foreach (CAMShapeTool otherCamShape in camShapes)
            {
                list4.Add((CAMShapeTool)otherCamShape.Clone());
            }
            LineTool otherLine = (LineTool)line.Clone();
            otherLine.Id = line.Id;
            foreach (List<CAMShapeTool> item3 in GroupVariants(list4))
            {
                if (item3 != null)
                {
                    list.Insert(0, item3);
                }
            }
            return list;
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
            UnitPoint offSet = FindOffsetToMove(otherCamShape.CurrentLocation.Location, cAMShapeTool);
            cAMShapeTool.Move(offSet);
            cAMShapeTool.UpdateMeasurementsAndLocation();
            return cAMShapeTool;
        }

        public static UnitPoint FindOffsetToMove(PointF pointF0, CAMShapeTool camshapeTool1)
        {
            ArgumentNullException.ThrowIfNull(camshapeTool1);
            UnitPoint unitPoint = new UnitPoint(camshapeTool1.BoundingBox.Location) - camshapeTool1.GeometryOffset;
            RectangleF rectangleF = new(new PointF(unitPoint.XWhole, unitPoint.YWhole), camshapeTool1.BoundingBox.Size);
            if (rectangleF.Location.X == pointF0.X && rectangleF.Location.Y == pointF0.Y)
            {
                return UnitPoint.Empty;
            }
            UnitPoint result = new(0.0 - rectangleF.Location.X + pointF0.X, 0.0 - rectangleF.Location.Y + pointF0.Y);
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
                CAMShapeTool camshapeTool_ = otherCamShapes[i];
                GetMirroredShape(ref camshapeTool_, line);
                camshapeTool_.UpdateMeasurementsAndLocation();
                foreach (CAMShapeTool camShape in list)
                {
                    if (CommonCutGeometry.Overlap(camshapeTool_.BoundingBox, camShape.BoundingBox, 3))
                    {
                        return null;
                    }
                }
            }
            RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(otherCamShapes);
            RectangleF boundingRectangle2 = RectangleHelper.GetBoundingRectangle(list);
            UnitPoint unitPoint = default;
            ref UnitPoint reference = ref unitPoint;
            reference = new UnitPoint(boundingRectangle.Left - boundingRectangle2.Left, boundingRectangle.Top - boundingRectangle2.Top);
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
            cAMShapeTool.Move(new UnitPoint(double_4, 0.0));
            cAMShapeTool.UpdateMeasurementsAndLocation();
            RectangleF boundingBox2 = cAMShapeTool.BoundingBox;
            boundingBox2.Inflate(CommonConstants.DigitOneTolerance, CommonConstants.DigitOneTolerance);
            if (CommonCutGeometry.Overlap(boundingBox2, boundingBox, 3))
            {
                list.Add(cAMShapeTool);
            }
            CAMShapeTool cAMShapeTool2 = (CAMShapeTool)camShape.Clone();
            cAMShapeTool2.Move(new UnitPoint(0.0, double_5));
            cAMShapeTool2.UpdateMeasurementsAndLocation();
            RectangleF boundingBox3 = cAMShapeTool2.BoundingBox;
            boundingBox3.Inflate(CommonConstants.DigitOneTolerance, CommonConstants.DigitOneTolerance);
            if (CommonCutGeometry.Overlap(boundingBox3, boundingBox, 3))
            {
                list.Add(cAMShapeTool2);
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
                cAMShapeTool.Move(new UnitPoint(double_4, 0.0));
                cAMShapeTool.UpdateMeasurementsAndLocation();
                otherCamShapes.Add(cAMShapeTool);
            }
            RectangleF boundingRectangle2 = RectangleHelper.GetBoundingRectangle(otherCamShapes);
            boundingRectangle2.Inflate(CommonConstants.DigitOneTolerance, CommonConstants.DigitOneTolerance);
            if (CommonCutGeometry.Overlap(boundingRectangle2, boundingRectangle, 3))
            {
                list.Add(otherCamShapes);
            }
            List<CAMShapeTool> thirdCamShapes = [];
            for (int j = 0; j < camShapes.Count; j++)
            {
                CAMShapeTool cAMShapeTool2 = camShapes[j];
                CAMShapeTool cAMShapeTool3 = (CAMShapeTool)cAMShapeTool2.Clone();
                cAMShapeTool3.Move(new UnitPoint(0.0, double_5));
                cAMShapeTool3.UpdateMeasurementsAndLocation();
                thirdCamShapes.Add(cAMShapeTool3);
            }
            RectangleF boundingRectangle3 = RectangleHelper.GetBoundingRectangle(thirdCamShapes);
            boundingRectangle3.Inflate(CommonConstants.DigitOneTolerance, CommonConstants.DigitOneTolerance);
            if (CommonCutGeometry.Overlap(boundingRectangle3, boundingRectangle, 3))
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
            RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(list_0);
            double num = unitPoint.XWhole - boundingRectangle.Location.X;
            double num2 = unitPoint.YWhole - boundingRectangle.Location.Y;
            if (num > 0.0 && num2 > 0.0)
            {
                num2 += boundingRectangle.Height - (num2 % boundingRectangle.Height);
                num += boundingRectangle.Width - (num % boundingRectangle.Width);
                return new RectangleF(boundingRectangle.Location.X, boundingRectangle.Location.Y, num, num2);
            }
            if (num > 0.0 && num2 < 0.0)
            {
                double left = boundingRectangle.Left;
                double yWhole = unitPoint.YWhole;
                num2 = Math.Abs(boundingRectangle.Bottom - unitPoint.YWhole);
                double num3 = boundingRectangle.Height - (num2 % boundingRectangle.Height);
                num2 += num3;
                yWhole -= num3;
                num += boundingRectangle.Width - (num % boundingRectangle.Width);
                return new RectangleF(left, yWhole, num, num2);
            }
            if (num < 0.0 && num2 > 0.0)
            {
                double xWhole = unitPoint.XWhole;
                double top = boundingRectangle.Top;
                num = boundingRectangle.Right - unitPoint.XWhole;
                num2 = unitPoint.YWhole - boundingRectangle.Top;
                num2 += boundingRectangle.Height - (num2 % boundingRectangle.Height);
                double num4 = boundingRectangle.Width - (num % boundingRectangle.Width);
                num += num4;
                xWhole -= num4;
                return new RectangleF(xWhole, top, num, num2);
            }
            double xWhole2 = unitPoint.XWhole;
            double yWhole2 = unitPoint.YWhole;
            num = boundingRectangle.Right - unitPoint.XWhole;
            num2 = boundingRectangle.Bottom - unitPoint.YWhole;
            double num5 = boundingRectangle.Width - (num % boundingRectangle.Width);
            double num6 = boundingRectangle.Height - (num2 % boundingRectangle.Height);
            num += num5;
            num2 += num6;
            xWhole2 -= num5;
            yWhole2 -= num6;
            return new RectangleF(xWhole2, yWhole2, num, num2);
        }

        private RectangleF AreaFromMouse(int int_8, CAMShapeTool? camShape = null)
        {
            camShape ??= BaseShape;
            double num = MousePoint.XWhole - camShape.CurrentLocation.X;
            double num2 = MousePoint.YWhole - camShape.CurrentLocation.Y;
            return num > 0.0 && num2 > 0.0
                ? new RectangleF(rectangleF_0.Left, rectangleF_0.Top + (int_8 * camShape.BoundingBox.Height), rectangleF_0.Width, camShape.BoundingBox.Height)
                : num > 0.0 && num2 < 0.0
                ? new RectangleF(rectangleF_0.Left, camShape.BoundingBox.Top - (int_8 * camShape.BoundingBox.Height), rectangleF_0.Width, camShape.BoundingBox.Height)
                : num < 0.0 && num2 > 0.0
                ? new RectangleF(rectangleF_0.Left, rectangleF_0.Top + (int_8 * camShape.BoundingBox.Height), rectangleF_0.Width, camShape.BoundingBox.Height)
                : new RectangleF(rectangleF_0.Left, camShape.BoundingBox.Top - (int_8 * camShape.BoundingBox.Height), rectangleF_0.Width, camShape.BoundingBox.Height);
        }

        private RectangleF GroupAreaFromMouse(int int_8)
        {
            RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(list_0);
            double num = MousePoint.XWhole - boundingRectangle.X;
            double num2 = MousePoint.YWhole - boundingRectangle.Y;
            return num > 0.0 && num2 > 0.0
                ? new RectangleF(rectangleF_0.Left, rectangleF_0.Top + (int_8 * boundingRectangle.Height), rectangleF_0.Width, boundingRectangle.Height)
                : num > 0.0 && num2 < 0.0
                ? new RectangleF(rectangleF_0.Left, boundingRectangle.Top - (int_8 * boundingRectangle.Height), rectangleF_0.Width, boundingRectangle.Height)
                : num < 0.0 && num2 > 0.0
                ? new RectangleF(rectangleF_0.Left, rectangleF_0.Top + (int_8 * boundingRectangle.Height), rectangleF_0.Width, boundingRectangle.Height)
                : new RectangleF(rectangleF_0.Left, boundingRectangle.Top - (int_8 * boundingRectangle.Height), rectangleF_0.Width, boundingRectangle.Height);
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
                    UnitPoint[] points2 = item.ShapeParam.Points;
                    UnitPoint[] unitPoints = new UnitPoint[points2.Length];
                    for (int j = 0; j < points2.Length; j++)
                    {
                        UnitPoint secondUnitPoint = (eFlipType != CommonEnums.EFlipType.XFlip) ? new UnitPoint(points2[j].X, xWhole) : new UnitPoint(xWhole, points2[j].Y);
                        ref UnitPoint reference2 = ref unitPoints[j];
                        reference2 = PointHelper.GetRotatedPoint(points2[j], secondUnitPoint, 180.0);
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
            drawObjects.ForEach(idrawObject_0 =>
            {
                idrawObject_0.RotateShape(0.0 - degree, unitPoint);
            });
            xWhole = LineHelper.LineMidpoint(line.LineParam.StartPoint, line.LineParam.EndPoint).YWhole;
            MirrorDrawObjects(xWhole, drawObjects, CommonEnums.EFlipType.YFlip);
            drawObjects.ForEach(idrawObject_0 =>
            {
                idrawObject_0.RotateShape(degree, unitPoint);
            });
        }

        private static void MirrorContour(ref CloseShapeTool closeShape, LineTool line)
        {
            List<IDrawObject> list_ = closeShape.CloseShapeParam.DrawingObjects;
            MirrorAcrossLine(ref list_, line);
            closeShape.CloseShapeParam.DrawingObjects = list_;
        }

        public static void GetMirroredShape(ref CAMShapeTool camshapeTool1, LineTool line)
        {
            ArgumentNullException.ThrowIfNull(camshapeTool1);
            CloseShapeTool closeShapeTool_ = camshapeTool1.CAMShapeParam.RequireClosedShapeOuterLayer();
            ArgumentNullException.ThrowIfNull(line);
            MirrorContour(ref closeShapeTool_, (LineTool)line.Clone());
            camshapeTool1.CAMShapeParam.ClosedShapeOuterLayer = closeShapeTool_;
            camshapeTool1.CAMShapeParam.RequireClosedShapeOuterLayer().ForceUpdate();
            for (int i = 0; i < camshapeTool1.CAMShapeParam.ClosedShapeInnerObjects.Count; i++)
            {
                CloseShapeTool closeShape = camshapeTool1.CAMShapeParam.ClosedShapeInnerObjects[i];
                MirrorContour(ref closeShape, (LineTool)line.Clone());
                camshapeTool1.CAMShapeParam.ClosedShapeInnerObjects[i] = closeShape;
            }
            for (int j = 0; j < camshapeTool1.CAMShapeParam.MarkingShapes.Count; j++)
            {
                CloseShapeTool otherCloseShape = camshapeTool1.CAMShapeParam.MarkingShapes[j];
                MirrorContour(ref otherCloseShape, (LineTool)line.Clone());
                camshapeTool1.CAMShapeParam.MarkingShapes[j] = otherCloseShape;
            }
            for (int k = 0; k < camshapeTool1.CAMShapeParam.OpenShapes.Count; k++)
            {
                CloseShapeTool thirdCloseShape = camshapeTool1.CAMShapeParam.OpenShapes[k];
                MirrorContour(ref thirdCloseShape, (LineTool)line.Clone());
                camshapeTool1.CAMShapeParam.OpenShapes[k] = thirdCloseShape;
            }
            List<IDrawObject> list_ = [.. camshapeTool1.CAMShapeParam.CommonCutObjects];
            MirrorAcrossLine(ref list_, (LineTool)line.Clone());
        }

        private bool HasShapeCenteredAt(UnitPoint unitPoint)
        {
            return list_1.Any(camShape => camShape.BoundingBoxCenter.EqualsInPrecision(unitPoint, 0.09));
        }

        private bool IsAlreadyPlaced(List<CAMShapeTool> camShapes)
        {
            foreach (List<CAMShapeTool> item in list_2)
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
            UnitPoint[] ienumerable_ = [.. closeShape.CloseShapeParam.DrawingObjects.Select(drawObject =>
            {
                if (drawObject is LineTool line2)
                {
                    LineParameter lineParam = line2.LineParam;
                    return LineHelper.LineMidpointWhole(lineParam.StartPoint, lineParam.EndPoint);
                }
                return drawObject is CurveTool curveTool
                    ? curveTool.CurveParam.ArcCenter
                    : (drawObject is ArcTool arcTool) ? arcTool.ArcParam.ArcCenter : drawObject.GetPolylinePoints(isAllPoints: false).Last();
            })];
            return IsIntersectWithOthers(ienumerable_);
        }

        private bool AnyOverlapsPlaced(List<CAMShapeTool> camShapes)
        {
            List<UnitPoint> ienumerable_ = [];
            foreach (CAMShapeTool item in camShapes)
            {
                CloseShapeTool closedShapeOuterLayer = item.CAMShapeParam.RequireClosedShapeOuterLayer();
                _ = closedShapeOuterLayer.CloseShapeParam.DrawingObjects.Select(drawObject =>
                {
                    if (drawObject is LineTool line3)
                    {
                        LineParameter lineParam = line3.LineParam;
                        return LineHelper.LineMidpointWhole(lineParam.StartPoint, lineParam.EndPoint);
                    }
                    return drawObject is CurveTool curveTool
                        ? curveTool.CurveParam.ArcCenter
                        : (drawObject is ArcTool arcTool2) ? arcTool2.ArcParam.ArcCenter : drawObject.GetPolylinePoints(isAllPoints: false).Last();
                }).ToArray();
            }
            return IsIntersectWithOthersForMultiSelect(ienumerable_);
        }

        public bool IsIntersectWithOthers(IEnumerable<UnitPoint> ienumerable0)
        {
            return list_1.Select(camShape => camShape.CAMShapeParam.RequireClosedShapeOuterLayer()).Any(closeShape => ienumerable0.Any(unitPoint => !closeShape.IsPointOn(unitPoint, isAllPoints: false, 0.1) && closeShape.IsPointInside(unitPoint)));
        }

        public bool IsIntersectWithOthersForMultiSelect(IEnumerable<UnitPoint> ienumerable0)
        {
            using List<List<CAMShapeTool>>.Enumerator enumerator = list_2.GetEnumerator();
            if (enumerator.MoveNext())
            {
                List<CAMShapeTool> current = enumerator.Current;
                return current.Select(camShape => camShape.CAMShapeParam.RequireClosedShapeOuterLayer()).Any(closeShape => ienumerable0.Any(unitPoint => !closeShape.IsPointOn(unitPoint, isAllPoints: false, 0.1) && closeShape.IsPointInside(unitPoint)));
            }
            return false;
        }

        private bool CollidesWithPlaced(CloseShapeTool closeShape, ref List<string> list_3)
        {
            list_3 = [];
            RectangleF rectangleF = closeShape.BoundingBox;
            rectangleF.Inflate(1.0, 1.0);
            IEnumerable<CAMShapeTool> enumerable = list_1.Where(camShape => camShape.CAMShapeParam.RequireClosedShapeOuterLayer().BoundingBox.IntersectsWith(rectangleF));
            foreach (CAMShapeTool item in enumerable)
            {
                CloseShapeTool closedShapeOuterLayer = item.CAMShapeParam.RequireClosedShapeOuterLayer();
                List<string> sameSegmentIds = [];
                Dictionary<string, List<string>> dictionary_ = [];
                ManualNestingCollisionResult manualNestingCollisionResult = CommonCutCollision.Collide(closedShapeOuterLayer, closeShape, sameSegmentIds, dictionary_);
                if (manualNestingCollisionResult.IntersectionResult != IntersectionDetectionHelper.IntersectionResult.NoIntersection)
                {
                    return false;
                }
            }
            return true;
        }

        private bool GroupCollidesWithPlaced(List<CAMShapeTool> camShapes, ref List<string> list_4)
        {
            foreach (CAMShapeTool item in camShapes)
            {
                CloseShapeTool closedShapeOuterLayer = item.CAMShapeParam.RequireClosedShapeOuterLayer();
                list_4 = [];
                RectangleF rectangleF = closedShapeOuterLayer.BoundingBox;
                rectangleF.Inflate(1.0, 1.0);
                List<CAMShapeTool> list = [];
                foreach (List<CAMShapeTool> otherCamShapes in list_2)
                {
                    list.AddRange(otherCamShapes.Where(camShape => camShape.CAMShapeParam.RequireClosedShapeOuterLayer().BoundingBox.IntersectsWith(rectangleF)));
                }
                foreach (CAMShapeTool otherCamShape in list)
                {
                    CloseShapeTool closedShapeOuterLayer2 = otherCamShape.CAMShapeParam.RequireClosedShapeOuterLayer();
                    List<string> sameSegmentIds = [];
                    Dictionary<string, List<string>> dictionary_ = [];
                    ManualNestingCollisionResult manualNestingCollisionResult = CommonCutCollision.Collide(closedShapeOuterLayer2, closedShapeOuterLayer, sameSegmentIds, dictionary_);
                    if (manualNestingCollisionResult.IntersectionResult != IntersectionDetectionHelper.IntersectionResult.NoIntersection)
                    {
                        return false;
                    }
                }
                foreach (CAMShapeTool thirdCamShape in list)
                {
                    CloseShapeTool closedShapeOuterLayer3 = thirdCamShape.CAMShapeParam.RequireClosedShapeOuterLayer();
                    List<string> otherSameSegmentIds = [];
                    Dictionary<string, List<string>> overlapIds = [];
                    _ = CommonCutCollision.Collide(closedShapeOuterLayer3, closedShapeOuterLayer, otherSameSegmentIds, overlapIds);
                }
            }
            return true;
        }

    }
}
