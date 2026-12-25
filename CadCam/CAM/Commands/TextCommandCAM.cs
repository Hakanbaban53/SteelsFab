using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.CAM.Remnants;
using SteelsFab.CadCam.CAM.Sheets;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Diagnostics;
using SteelsFab.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SteelsFab.CadCam.CAM.Lead;
using SteelsFab.CadCam.CAM.UndoRedo;
using MessageBoxButtons = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;
using MessageBoxResult = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxResult;
using SteelsFab.CadCam.CAD.Commands;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAM.Commands
{
    internal class TextCommandCAM : BaseCommand
    {

        public TextMarkType TextMarkCommandType { get; set; }

        private object? InputParam { get; set; }

        public TextCommand.TextToolsCommandType CommandType { get; set; }

        private CommonEnums.ApplyOperationMode ApplyOperationMode { get; set; }

        public CommonEnums.TextMarkOperationType OperationType { get; set; }

        public TextCommandCAM(TextCommand.TextToolsCommandType commandType, CommonEnums.TextMarkOperationType operationType)
        {
            CommandType = commandType;
            CaptureSnapPoint = true;
            OperationType = operationType;
        }

        public override bool CanExecute()
        {
            if (CurrentCanvas == null)
            {
                return false;
            }
            CamCanvas? camCanvasView = CurrentCanvas as CamCanvas;
            if (OperationType == CommonEnums.TextMarkOperationType.InsertTextMark)
            {
                if ((camCanvasView ?? throw new UnreachableException("camCanvasView has no value.")).DataModel.SelectedCount == 0 && (camCanvasView.RemnantShapes.IsNullOrEmpty() || camCanvasView.RemnantShapes.Where(remnant => remnant.IsValidRemnant).ToList().IsNullOrEmpty()))
                {
                    _ = CurrentCanvas.ShowCommandDialog(CommonFunction.GetUIMessage("SELECTION_ERROR_SELECTSHAPE"), CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
                    CurrentCanvas.SetCommand(new SelectCommand());
                    return false;
                }
                if (CurrentCanvas.DataModel.SelectedCount > 1)
                {
                    CurrentCanvas.DataModel.RemoveSelectedObjects();
                    CurrentCanvas.SetCommand(new SelectCommand());
                    return false;
                }
            }
            else if (OperationType == CommonEnums.TextMarkOperationType.DeleteTextMark && (camCanvasView ?? throw new UnreachableException("camCanvasView has no value.")).RemanantMarkingTexts.IsNullOrEmpty())
            {
                CurrentCanvas.SetCommand(new NoneCommand());
                return false;
            }
            return true;
        }

        public override async void Execute(UnitPoint mousePoint, CommandEnums.CommandSenderType commandSenderType)
        {
            if (commandSenderType != CommandEnums.CommandSenderType.MouseDown)
            {
                return;
            }
            if (OperationType == CommonEnums.TextMarkOperationType.InsertTextMark)
            {
                double xLocation = mousePoint.XWhole.RoundToThreePrecision();
                double yLocation = mousePoint.YWhole.RoundToThreePrecision();
                UnitPoint location = new(xLocation, yLocation);
                CAMShapeTool? part = CurrentCanvas.DataModel.SelectedObjects.OfType<CAMShapeTool>().FirstOrDefault();
                if (part == null)
                {
                    return;
                }
                if (!((CAMShapeParameter)part.ShapeParam).RequireClosedShapeOuterLayer().IsPointInsideContour(location))
                {
                    _ = CurrentCanvas.ShowCommandDialog(CommonFunction.GetUIMessage("MARKING_OUT_OF_SHAPE"), CommonFunction.GetUIMessage("MARKING_OPERATION_FAIL"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
                    return;
                }
                TextToolInputData textToolInputData = (TextToolInputData)(InputParam ?? throw new UnreachableException("InputParam has no value."));
                textToolInputData.XLocation = xLocation;
                textToolInputData.YLocation = yLocation;
                textToolInputData.IsPickLocationPoint = false;
                InputParam = textToolInputData;
                if (!await EditTextSettings(InputParam).ConfigureAwait(true))
                {
                    return;
                }
                if (!textToolInputData.IsPickLocationPoint)
                {
                    if (TextMarkCommandType == TextMarkType.OnPart)
                    {
                        await MarkPart().ConfigureAwait(true);
                    }
                    else
                    {
                        MarkRemnant((CamCanvas)CurrentCanvas);
                    }
                }
            }
            else if (OperationType == CommonEnums.TextMarkOperationType.DeleteTextMark)
            {
                DeleteTextMarkAt(mousePoint);
            }
            else
            {
                _ = OperationType;
            }
            CurrentCanvas.SetCommand(new SelectCommand());
        }

        public override async void Execute()
        {
            CamCanvas? camCanvasView = CurrentCanvas as CamCanvas;
            if (!(camCanvasView ?? throw new UnreachableException("camCanvasView has no value.")).RemnantShapes.IsNullOrEmpty())
            {
                TextMarkCommandType = TextMarkType.OnRemnantArea;
            }
            else
            {
                if (camCanvasView.DataModel.SelectedCount <= 0)
                {
                    return;
                }
                TextMarkCommandType = TextMarkType.OnPart;
            }
            ShowCommandStatus(CommandEnums.CommandStatusExtended.Step1);
            EnsureTextInput();
            if (!await EditTextSettings(InputParam ?? throw new UnreachableException("InputParam has no value.")).ConfigureAwait(true))
            {
                return;
            }
            if (TextMarkCommandType == TextMarkType.OnPart)
            {
                if (!((TextToolInputData)InputParam).IsPickLocationPoint)
                {
                    await MarkPart().ConfigureAwait(true);
                    CurrentCanvas.SetCommand(new SelectCommand());
                }
            }
            else if (!((TextToolInputData)InputParam).IsPickLocationPoint)
            {
                MarkRemnant((CamCanvas)CurrentCanvas);
            }
        }

        private async Task MarkPart()
        {
            if (InputParam is not TextToolInputData textToolInputData)
            {
                return;
            }
            if (CommandType != TextCommand.TextToolsCommandType.VectorTextTool && textToolInputData.IsVector)
            {
                CommandType = TextCommand.TextToolsCommandType.VectorTextTool;
            }
            CAMShapeTool? camShape = CurrentCanvas.DataModel.SelectedObjects.OfType<CAMShapeTool>().FirstOrDefault();
            if (camShape == null || CommandType != TextCommand.TextToolsCommandType.VectorTextTool)
            {
                return;
            }
            MarkingFailType failType = MarkingFailType.None;
            List<CloseShapeTool>? markings = [];
            UnitPoint location = new(textToolInputData.XLocation, textToolInputData.YLocation);
            CommonEnums.ApplyOperationMode mode = await ((CamCanvas)CurrentCanvas).SelectPartScope(ApplyOperationMode).ConfigureAwait(true);
            if (mode == CommonEnums.ApplyOperationMode.Cancel)
            {
                return;
            }

            ApplyOperationMode = mode;
            CurrentCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            switch (ApplyOperationMode)
            {
                case CommonEnums.ApplyOperationMode.OnlyCurrentPart:
                    _ = MarkCurrentPart(camShape, location, out failType, out markings);
                    break;
                case CommonEnums.ApplyOperationMode.SamePositionParts:
                    _ = MarkCurrentPart(camShape, location, out failType, out markings);
                    if (!markings.IsNullOrEmpty())
                    {
                        List<CAMShapeTool> camShapes = [.. from other in CurrentCanvas.DataModel.ActiveDrawingObjects.OfType<CAMShapeTool>()
                                                     where other.UniqueID != camShape.UniqueID
                                                     select other];
                        MarkOtherParts(camShape, camShapes, ApplyOperationMode == CommonEnums.ApplyOperationMode.SamePositionParts, markings, location);
                    }
                    break;
                case CommonEnums.ApplyOperationMode.AllIdenticalParts:
                    _ = MarkCurrentPart(camShape, location, out failType, out markings);
                    if (!markings.IsNullOrEmpty())
                    {
                        List<CAMShapeTool> otherCamShapes = [.. from other in CurrentCanvas.DataModel.ActiveDrawingObjects.OfType<CAMShapeTool>()
                                                     where other.UniqueID != camShape.UniqueID
                                                     select other];
                        MarkOtherParts(camShape, otherCamShapes, ApplyOperationMode != CommonEnums.ApplyOperationMode.AllIdenticalParts, markings, location);
                    }
                    break;
                case CommonEnums.ApplyOperationMode.Cancel:
                default:
                    break;
            }
            CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
        }

        private void MarkRemnant(CamCanvas camCanvas)
        {
            if (InputParam is not TextToolInputData textToolInputData)
            {
                return;
            }
            VectorTextParam? vectorTextParam = ToVectorTextParam(textToolInputData);
            MarkingFailType failType = MarkingFailType.None;
            _ = new List<CloseShapeTool>();
            if (vectorTextParam == null)
            {
                return;
            }
            List<CloseShapeTool> markings = [];
            RemnantTextInputParam remnantTextInputParam = new()
            {
                FontAngle = vectorTextParam.FontAngle,
                FontHeight = vectorTextParam.FontHeight,
                SkewAngle = vectorTextParam.SkewAngle,
                Text = vectorTextParam.Text ?? throw new UnreachableException("Text has no value."),
                TextWidth = vectorTextParam.TextWidth,
                Units = vectorTextParam.Units,
                VectorTextType = vectorTextParam.VectorTextType
            };
            RemnantTextInputParam textInputParameter = remnantTextInputParam;
            try
            {
                List<IDrawObject>? drawObjects = [];
                UnitPoint location = new(textToolInputData.XLocation, textToolInputData.YLocation);
                drawObjects = CreateVectorText(location, vectorTextParam);
                if (drawObjects.IsNullOrEmpty())
                {
                    return;
                }
                drawObjects.ForEach(drawObject =>
                {
                    drawObject.OperationMode.Mode = CommonEnums.EOperationMode.Marking;
                });
                markings = MarkingHelper.GetMarkingShapes(drawObjects);
                if (!markings.IsNullOrEmpty())
                {
                    if (!FitsRemnant(camCanvas, markings, out failType) && failType != MarkingFailType.None)
                    {
                        string message = (failType == MarkingFailType.MarkingTextFailed) ? CommonFunction.GetUIMessage("REMNANT_MARKING_NOT_ALLOW") : CommonFunction.GetUIMessage("MARKING_OUT_OF_REMNANT");
                        _ = CurrentCanvas.ShowCommandDialog(message, CommonFunction.GetUIMessage("MARKING_OPERATION_FAIL"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
                        _ = markings.ToList();
                        markings.Clear();
                        ShowCommandStatus(CommandEnums.CommandStatusExtended.OperationFailed);
                        CurrentCanvas.SetCommand(new SelectCommand());
                        return;
                    }
                    TextMarkTool textmarkShape = TextMarkTool.GetTextmarkShape(new TextMarkParameters(markings, textInputParameter, location));
                    camCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
                    camCanvas.AddTextMark(textmarkShape, bool12: true);
                    camCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
                }
                CurrentCanvas.SetCommand(new SelectCommand());
            }
            catch (Exception caught) when (ErrorPolicy.IsRecoverable(caught))
            {
                ExceptionHelper.LogError(caught);
            }
        }

        public static void CreateAndAddRemnantTextsToCanvas(CamCanvas camCanvas, IReadOnlyList<RemnantTextMarkInfo> remnantTextMarkInfos)
        {
            if (remnantTextMarkInfos.IsNullOrEmpty())
            {
                return;
            }
            try
            {
                ArgumentNullException.ThrowIfNull(camCanvas);
                camCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
                foreach (RemnantTextMarkInfo info in remnantTextMarkInfos)
                {
                    List<CloseShapeTool> markings = [];
                    try
                    {
                        List<IDrawObject>? drawObjects = [];
                        UnitPoint location = info.Location;
                        VectorTextParam vectorTextParam = new()
                        {
                            FontAngle = (info.TextInputParameter ?? throw new UnreachableException("TextInputParameter has no value.")).FontAngle,
                            FontHeight = info.TextInputParameter.FontHeight,
                            SkewAngle = info.TextInputParameter.SkewAngle,
                            Text = info.TextInputParameter.Text ?? throw new UnreachableException("Text has no value."),
                            TextWidth = info.TextInputParameter.TextWidth,
                            Units = info.TextInputParameter.Units,
                            VectorTextType = info.TextInputParameter.VectorTextType
                        };
                        VectorTextParam textParam = vectorTextParam;
                        drawObjects = CreateVectorText(location, textParam);
                        if (drawObjects.IsNullOrEmpty())
                        {
                            return;
                        }
                        drawObjects.ForEach(drawObject =>
                        {
                            drawObject.OperationMode.Mode = CommonEnums.EOperationMode.Marking;
                        });
                        markings = MarkingHelper.GetMarkingShapes(drawObjects);
                        if (!markings.IsNullOrEmpty())
                        {
                            TextMarkTool textmarkShape = TextMarkTool.GetTextmarkShape(new TextMarkParameters(markings, info.TextInputParameter, location));
                            camCanvas.AddTextMark(textmarkShape, bool12: true);
                        }
                    }
                    catch (Exception caught) when (ErrorPolicy.IsRecoverable(caught))
                    {
                        ExceptionHelper.LogError(caught);
                    }
                }
                camCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
            }
            catch (Exception caught) when (ErrorPolicy.IsRecoverable(caught))
            {
                ExceptionHelper.LogError(caught);
            }
        }

        private bool FitsRemnant(CamCanvas camCanvas, List<CloseShapeTool> closeShapes, out MarkingFailType markingFailType)
        {
            markingFailType = MarkingFailType.None;
            if (closeShapes.IsNullOrEmpty())
            {
                return false;
            }
            StockHelper.DummyUsedSheetInfo? dummyUsedSheetInfo = StockHelper.Smethod7(camCanvas);
            RectangleLight bounds = RectangleHelper.GetBoundingRectangleLightCached(closeShapes);
            bool fits = false;
            if (dummyUsedSheetInfo == null)
            {
                markingFailType = MarkingFailType.MarkingTextFailed;
                return false;
            }
            foreach (CloseShapeTool reusableCloseShape in dummyUsedSheetInfo.ReusableCloseShapes)
            {
                CAMShapeTool? sheetPart = CAMShapeTool.CreateCAMShape(reusableCloseShape);
                if (sheetPart != null && FitsSheet(bounds, sheetPart, out markingFailType))
                {
                    fits = true;
                }
            }
            return fits;
        }

        private static List<IDrawObject>? CreateVectorText(UnitPoint unitPoint, VectorTextParam vectorTextParam)
        {
            List<IDrawObject> vectorTextDrawObjs = VectorTextCommand.GetVectorTextDrawObjs(unitPoint, vectorTextParam);
            return vectorTextDrawObjs.Count == 0 ? null : vectorTextDrawObjs;
        }

        private static bool IsSamePartFamily(CAMShapeTool firstCamShape, CAMShapeTool secondCamShape, bool requireSameRotation)
        {
            if (firstCamShape.FamilyId != secondCamShape.FamilyId)
            {
                return false;
            }
            if (requireSameRotation)
            {
                double firstAngle = firstCamShape.RotationAngle % 360.0;
                double secondAngle = secondCamShape.RotationAngle % 360.0;
                if (!firstAngle.EqualsInPrecision(secondAngle, 1.0))
                {
                    return false;
                }
            }
            return true;
        }

        private bool FitsSheet(RectangleLight bounds, CAMShapeTool camShape, out MarkingFailType markingFailType)
        {
            markingFailType = MarkingFailType.None;
            CamCanvas camCanvas = (CamCanvas)CurrentCanvas;
            RectangleLight sheetBounds = CanvasCommandHelper.SetSheetRectange(camCanvas);
            return CheckMarkingPlacement(camShape, bounds, sheetBounds, out markingFailType);
        }

        private bool MarkCurrentPart(CAMShapeTool camShape, UnitPoint unitPoint, out MarkingFailType markingFailType, out List<CloseShapeTool>? closeShapes)
        {
            closeShapes = [];
            markingFailType = MarkingFailType.None;
            Dictionary<string, List<CloseShapeTool>> markingsByPart = [];
            try
            {
                double rotation = camShape.RotationAngle + camShape.RotationAngleAdjusted;
                camShape.RotateShape(0.0 - rotation, camShape.CenterOfGravityPoint);
                UnitPoint rotatedPoint = PointHelper.GetRotatedPoint(unitPoint, camShape.CenterOfGravityPoint, 0.0 - rotation);
                closeShapes = CreateMarkingShapes(rotatedPoint);
                if (closeShapes.IsNullOrEmpty())
                {
                    return false;
                }
                List<CloseShapeTool> added = [];
                closeShapes.ForEach(shape =>
                {
                    CloseShapeTool copy = shape.CloneWithSameId();
                    camShape.CAMShapeParam.MarkingShapes.Add(copy);
                    added.Add(copy);
                });
                closeShapes.Clear();
                closeShapes.AddRange(added);
                RectangleLight bounds = RectangleHelper.GetBoundingRectangleLightCached(closeShapes.Cast<CloseShapeTool>().ToList());
                if (!FitsSheet(bounds, camShape, out markingFailType))
                {
                    camShape.RotateShape(rotation, camShape.CenterOfGravityPoint);
                    if (markingFailType == MarkingFailType.MarkingShapeIsBigger)
                    {
                        _ = CurrentCanvas.ShowCommandDialog(CommonFunction.GetUIMessage("MARKING_NOTFIT"), CommonFunction.GetUIMessage("MARKING_OPERATION_FAIL"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
                        List<CloseShapeTool> tooBig = [.. closeShapes];
                        _ = camShape.CAMShapeParam.MarkingShapes.RemoveAll(shape => tooBig.Any(markingShape => markingShape.Id == shape.Id));
                        closeShapes.Clear();
                        ShowCommandStatus(CommandEnums.CommandStatusExtended.OperationFailed);
                        return false;
                    }
                    if (markingFailType == MarkingFailType.MarkingShapeInterSectWithHole)
                    {
                        MessageBoxResult dialogResult = Common.ShowMessage(CommonFunction.GetUIMessage("MARKING_INTERSECT_HOLE"), CommonFunction.GetUIMessage("MARKING_OPERATION_FAIL"), MessageBoxButtons.OkCancel, MessageBoxIcon.Warning);
                        if (dialogResult == MessageBoxResult.Cancel)
                        {
                            List<CloseShapeTool> rejected = [.. closeShapes];
                            _ = camShape.CAMShapeParam.MarkingShapes.RemoveAll(shape => rejected.Any(markingShape => markingShape.Id == shape.Id));
                            closeShapes.Clear();
                            return false;
                        }
                    }
                    else if (markingFailType == MarkingFailType.MarkingShapeIsOutOfShape)
                    {
                        _ = CurrentCanvas.ShowCommandDialog(CommonFunction.GetUIMessage("MARKING_OUT_OF_SHAPE"), CommonFunction.GetUIMessage("MARKING_OPERATION_FAIL"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
                        List<CloseShapeTool> outside = [.. closeShapes];
                        _ = camShape.CAMShapeParam.MarkingShapes.RemoveAll(shape => outside.Any(markingShape => markingShape.Id == shape.Id));
                        closeShapes.Clear();
                        ShowCommandStatus(CommandEnums.CommandStatusExtended.OperationFailed);
                        return false;
                    }
                }
                camShape.RotateShape(rotation, camShape.CenterOfGravityPoint);
                camShape.SetDirtyFlagOn();
                camShape.UpdateMeasurementsAndLocation();
                List<CloseShapeTool> placed = [.. closeShapes];
                List<CloseShapeTool> partMarkings = [.. camShape.CAMShapeParam.MarkingShapes.Where(shape => placed.Any(markingShape => markingShape.Id == shape.Id))];
                markingsByPart.Add(camShape.UniqueID, partMarkings);
                CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoTextMark(markingsByPart));
                CurrentCanvas.DoInvalidate();
            }
            catch (Exception caught) when (ErrorPolicy.IsRecoverable(caught))
            {
                ShowCommandStatus(CommandEnums.CommandStatusExtended.OperationFailed);
                ExceptionHelper.LogError(caught);
                return false;
            }
            return true;
        }

        private void MarkOtherParts(CAMShapeTool camShape, List<CAMShapeTool>? camShapes, bool requireSameRotation, List<CloseShapeTool> closeShapes, UnitPoint unitPoint)
        {
            if (closeShapes.IsNullOrEmpty() || camShapes.IsNullOrEmpty())
            {
                return;
            }
            Dictionary<string, List<CloseShapeTool>> markingsByPart = [];
            try
            {
                for (int i = 0; i < camShapes.Count; i++)
                {
                    CAMShapeTool part = camShapes[i];
                    if (IsSamePartFamily(part, camShape, requireSameRotation) && part.UniqueID != camShape.UniqueID)
                    {
                        List<CloseShapeTool>? markings = AddMarkingToPart(camShape, part, unitPoint);
                        if (!markings.IsNullOrEmpty())
                        {
                            List<CloseShapeTool> source = markings;
                            markingsByPart.Add(part.UniqueID, [.. source]);
                        }
                    }
                }
                CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoTextMark(markingsByPart));
            }
            catch (Exception caught) when (ErrorPolicy.IsRecoverable(caught))
            {
                ShowCommandStatus(CommandEnums.CommandStatusExtended.OperationFailed);
                ExceptionHelper.LogError(caught);
            }
            CurrentCanvas.DoInvalidate();
        }

        private List<CloseShapeTool>? AddMarkingToPart(CAMShapeTool source, CAMShapeTool target, UnitPoint point)
        {
            List<CloseShapeTool> added = [];
            try
            {
                double rotation = source.RotationAngle + source.RotationAngleAdjusted;
                source.RotateShape(0.0 - rotation, source.CenterOfGravityPoint);
                UnitPoint rotatedPoint = PointHelper.GetRotatedPoint(point, source.CenterOfGravityPoint, 0.0 - rotation);
                UnitPoint sourceCorner = new(source.BoundingBox.Left, source.BoundingBox.Top);
                UnitPoint offset = rotatedPoint - sourceCorner;
                source.RotateShape(rotation, source.CenterOfGravityPoint);
                double targetRotation = target.RotationAngle + target.RotationAngleAdjusted;
                target.RotateShape(0.0 - targetRotation, target.CenterOfGravityPoint);
                UnitPoint targetCorner = new(target.BoundingBox.Left, target.BoundingBox.Top);
                UnitPoint targetPoint = targetCorner + offset;
                List<CloseShapeTool>? markings = CreateMarkingShapes(targetPoint);
                if (markings.IsNullOrEmpty())
                {
                    return null;
                }
                markings.ForEach(closeShape =>
                {
                    target.CAMShapeParam.MarkingShapes.Add(closeShape);
                    added.Add(closeShape);
                });
                target.RotateShape(targetRotation, target.CenterOfGravityPoint);
                target.SetDirtyFlagOn();
            }
            catch (Exception caught) when (ErrorPolicy.IsRecoverable(caught))
            {
                ExceptionHelper.LogError(caught);
            }
            return added;
        }

        private List<CloseShapeTool>? CreateMarkingShapes(UnitPoint unitPoint)
        {
            if (InputParam == null)
            {
                return null;
            }
            List<CloseShapeTool> markings = [];
            TextToolInputData? textInput = InputParam as TextToolInputData;
            VectorTextParam? vectorTextParam = ToVectorTextParam(textInput);
            if (vectorTextParam == null)
            {
                return null;
            }
            List<IDrawObject>? drawObjects = CreateVectorText(unitPoint, vectorTextParam);
            if (drawObjects.IsNullOrEmpty())
            {
                return null;
            }
            drawObjects.ForEach(drawObject =>
            {
                drawObject.OperationMode.Mode = CommonEnums.EOperationMode.Marking;
            });
            markings = MarkingHelper.GetMarkingShapes(drawObjects);
            return markings ?? null;
        }

        private async Task<bool> EditTextSettings(object input)
        {
            if (!await CurrentCanvas.EditProperties(CommonEnums.PropertyGridUserControlType.TextSettings, input).ConfigureAwait(true))
            {
                CurrentCanvas.SetCommand(new SelectCommand());
                ShowCommandStatus(CommandEnums.CommandStatusExtended.Select);
                return false;
            }
            InputParam = input;
            ApplyFont(InputParam);
            return true;
        }

        private static void ApplyFont(object inputParam)
        {
            if (inputParam != null && inputParam is TextToolInputData textToolInputData && TextHelper.IsStyleAvailable(textToolInputData.FontFamily, CadFontStyle.Regular))
            {
                CadFont font = new(textToolInputData.FontFamily, 10f);
                textToolInputData.Font = font;
            }
        }

        private void EnsureTextInput()
        {
            switch (CommandType)
            {
                case TextCommand.TextToolsCommandType.TextTool:
                    InputParam ??= new TextToolInputData();
                    break;
                case TextCommand.TextToolsCommandType.VectorTextTool:
                    InputParam ??= new TextToolInputData
                    {
                        IsVector = true,
                        IsForCam = true,
                        IsForRemnantMarking = true
                    };
                    break;
                case TextCommand.TextToolsCommandType.TextToVectorTool:
                default:
                    break;
            }
        }

        private static VectorTextParam? ToVectorTextParam(TextToolInputData? textToolInputData)
        {
            if (textToolInputData == null)
            {
                return null;
            }
            VectorTextParam vectorTextParam = new()
            {
                FontAngle = textToolInputData.FontAngle,
                FontHeight = textToolInputData.FontSize,
                SkewAngle = textToolInputData.SkewAngle,
                Text = textToolInputData.Text,
                TextWidth = textToolInputData.TextWidth,
                Units = textToolInputData.Units,
                VectorTextType = textToolInputData.VectorTextType
            };
            return vectorTextParam;
        }

        public override void ShowCommandStatus()
        {
            ShowStepStatus("TEXTTOOLS",
                (CommandEnums.CommandStatusExtended.OperationFailed, "OPERATION_FAILED"),
                (CommandEnums.CommandStatusExtended.Step1, "INPUT_TEXT_VARIABLE"));
        }

        private static bool CheckMarkingPlacement(CAMShapeTool camShape, RectangleLight textBounds, RectangleLight sheetBounds, out MarkingFailType markingFailType)
        {
            markingFailType = MarkingFailType.None;
            List<IDrawObject> lines =
            [
                LineTool.GetLine(new LineParameter(new UnitPoint(textBounds.Left, textBounds.Top), new UnitPoint(textBounds.Right, textBounds.Top))),
                LineTool.GetLine(new LineParameter(new UnitPoint(textBounds.Right, textBounds.Top), new UnitPoint(textBounds.Right, textBounds.Bottom))),
                LineTool.GetLine(new LineParameter(new UnitPoint(textBounds.Right, textBounds.Bottom), new UnitPoint(textBounds.Left, textBounds.Bottom))),
                LineTool.GetLine(new LineParameter(new UnitPoint(textBounds.Left, textBounds.Bottom), new UnitPoint(textBounds.Left, textBounds.Top))),
            ];
            CloseShapeTool outline = CloseShapeTool.CreateCloseShapeFromShapes(lines)
                ?? throw new InvalidOperationException("The text outline must contain drawing objects.");
            CloseShapeTool rotatedOutline = outline.CloneWithSameId();
            double degree = camShape.RotationAngle + camShape.RotationAngleAdjusted;
            UnitPoint referencePoint = new(textBounds.Left, textBounds.Top);
            rotatedOutline.RotateShape(degree, referencePoint);
            return CheckMarkingAgainstParts(outline, rotatedOutline, [camShape], textBounds, sheetBounds, out markingFailType);
        }

        private static bool CheckMarkingAgainstParts(CloseShapeTool outline, CloseShapeTool rotatedOutline, List<CAMShapeTool>? camShapes, RectangleLight textBounds, RectangleLight sheetBounds, out MarkingFailType markingFailType)
        {
            markingFailType = MarkingFailType.None;
            if (!Utils.IsInsideSheet(textBounds, sheetBounds))
            {
                markingFailType = MarkingFailType.MarkingShapeIsBigger;
                return false;
            }
            if (camShapes == null)
            {
                return false;
            }
            List<CAMShapeTool> parts = [.. camShapes];
            CloseShapeTool? bevelOutline = null;
            bool checkBothSideShapes = false;
            bool hasBottomBevel = false;
            List<CanvasCommandHelper.PreparedDataShape> preparedParts = [.. parts.Select(CanvasCommandHelper.PrepareSideData)];
            if (hasBottomBevel = BevelShapeHelper.HasBevelCloseShape(rotatedOutline, BevelCuttingType.Bottom))
            {
                bevelOutline = rotatedOutline.BottomBevelCloseShape;
                checkBothSideShapes = ShapeIntersectionRemovalHelper.CheckIntersectionForBothCloseShapes(outline);
            }
            CanvasCommandHelper.PreparedData prepared = new()
            {
                SideShape = rotatedOutline,
                SideBevelShape = bevelOutline,
                CheckBothSideShapes = checkBothSideShapes,
                ShapeHasBottomBevel = hasBottomBevel
            };
            CanvasCommandHelper.PreparedData text = prepared;
            CanvasCommandHelper.PreparedDataShape textShape = new()
            {
                Outer = text
            };
            bool result = false;
            List<CanvasCommandHelper.PreparedDataShape> candidates = [.. preparedParts];
            for (int i = 0; i < candidates.Count; i++)
            {
                CanvasCommandHelper.PreparedDataShape candidate = candidates[i];
                CanvasCommandHelper.PreparedData part = candidate.Outer;
                switch (CanvasCommandHelper.CheckIntersection(rotatedOutline, bevelOutline, part.SideShape, part.SideBevelShape, checkBothSideShapes, hasBottomBevel, part.CheckBothSideShapes, part.ShapeHasBottomBevel))
                {
                    case IntersectionDetectionHelper.IntersectionResult.NoIntersection:
                        markingFailType = MarkingFailType.MarkingShapeIsOutOfShape;
                        break;
                    case IntersectionDetectionHelper.IntersectionResult.IsInside:
                        markingFailType = MarkingFailType.None;
                        result = true;
                        foreach (CanvasCommandHelper.PreparedData hole in candidate.Inner)
                        {
                            switch (CanvasCommandHelper.CheckIntersection(rotatedOutline, bevelOutline, hole.SideShape, hole.SideBevelShape, checkBothSideShapes, hasBottomBevel, hole.CheckBothSideShapes, hole.ShapeHasBottomBevel))
                            {
                                case IntersectionDetectionHelper.IntersectionResult.NoIntersection:
                                    markingFailType = MarkingFailType.None;
                                    break;
                                case IntersectionDetectionHelper.IntersectionResult.Intersection:
                                    markingFailType = MarkingFailType.MarkingShapeInterSectWithHole;
                                    return false;
                                case IntersectionDetectionHelper.IntersectionResult.IsInside:
                                    markingFailType = MarkingFailType.MarkingShapeIsOutOfShape;
                                    return false;
                                case IntersectionDetectionHelper.IntersectionResult.Parallel:
                                default:
                                    break;
                            }
                        }
                        break;
                    case IntersectionDetectionHelper.IntersectionResult.Intersection:
                        markingFailType = MarkingFailType.MarkingShapeIsBigger;
                        return false;
                    case IntersectionDetectionHelper.IntersectionResult.Parallel:
                    default:
                        break;
                }
            }
            return result;
        }

        private void DeleteTextMarkAt(UnitPoint unitPoint)
        {
            CamCanvas camCanvasView = (CamCanvas)CurrentCanvas;
            TextMarkTool? textMarkTool = FindTextMarkAt(camCanvasView, unitPoint);
            if (textMarkTool == null)
            {
                return;
            }
            camCanvasView.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            camCanvasView.DeleteTextMarkShape(textMarkTool, bool12: true);
            foreach (CloseShapeTool textMarkCloseShape in textMarkTool.TextMarkToolParam.TextMarkCloseShapes)
            {
                LeadPoint? leadPoint = camCanvasView.ToolPath.FindLeadPoint(textMarkCloseShape);
                if (leadPoint != null)
                {
                    _ = camCanvasView.ToolPath.Remove(leadPoint);
                }
            }
            camCanvasView.DataModel.UndoRedoBuffer.CompleteCommandBunch();
            camCanvasView.DoInvalidate();
        }

        private static TextMarkTool? FindTextMarkAt(CamCanvas camCanvas, UnitPoint unitPoint)
        {
            if (camCanvas.RemanantMarkingTexts.IsNullOrEmpty())
            {
                return null;
            }
            foreach (TextMarkTool textMark in camCanvas.RemanantMarkingTexts)
            {
                if (textMark.TextMarkToolParam.TextMarkCloseShapes.IsNullOrEmpty())
                {
                    break;
                }
                _ = RectangleHelper.GetBoundingRectangle(textMark.TextMarkToolParam.TextMarkCloseShapes.Cast<IDrawObject>().ToList());
                _ = RectangleHelper.GetBoundingRectangleLightCached(textMark.TextMarkToolParam.TextMarkCloseShapes.ToList());
                foreach (CloseShapeTool textMarkCloseShape in textMark.TextMarkToolParam.TextMarkCloseShapes)
                {
                    if (textMarkCloseShape.CloseShapeParam.DrawingObjects.Any(drawObject => ShapeHelper.IsPointOnGeometry(drawObject, unitPoint, 0.5)))
                    {
                        return textMark;
                    }
                }
            }
            return null;
        }

    }
}
