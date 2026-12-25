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

        public TextCommandCAM(TextCommand.TextToolsCommandType textToolsCommandType1, CommonEnums.TextMarkOperationType textMarkOperationType1)
        {
            CommandType = textToolsCommandType1;
            CaptureSnapPoint = true;
            OperationType = textMarkOperationType1;
        }

        public override bool CanExecute()
        {
            if (CurrentCanvas == null)
            {
                return false;
            }
            CamCanvas? wPFCamCanvas = CurrentCanvas as CamCanvas;
            if (OperationType == CommonEnums.TextMarkOperationType.InsertTextMark)
            {
                if ((wPFCamCanvas ?? throw new UnreachableException("wPFCamCanvas has no value.")).DataModel.SelectedCount == 0 && (wPFCamCanvas.RemnantShapes.IsNullOrEmpty() || wPFCamCanvas.RemnantShapes.Where(remnant => remnant.IsValidRemnant).ToList().IsNullOrEmpty()))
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
            else if (OperationType == CommonEnums.TextMarkOperationType.DeleteTextMark && (wPFCamCanvas ?? throw new UnreachableException("wPFCamCanvas has no value.")).RemanantMarkingTexts.IsNullOrEmpty())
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
                double num = mousePoint.XWhole.RoundToThreePrecision();
                double yLocation = mousePoint.YWhole.RoundToThreePrecision();
                UnitPoint unitPoint = new(num, yLocation);
                CAMShapeTool? cAMShapeTool = CurrentCanvas.DataModel.SelectedObjects.OfType<CAMShapeTool>().FirstOrDefault();
                if (cAMShapeTool == null)
                {
                    return;
                }
                if (!((CAMShapeParameter)cAMShapeTool.ShapeParam).RequireClosedShapeOuterLayer().IsPointInsideContour(unitPoint))
                {
                    _ = CurrentCanvas.ShowCommandDialog(CommonFunction.GetUIMessage("MARKING_OUT_OF_SHAPE"), CommonFunction.GetUIMessage("MARKING_OPERATION_FAIL"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
                    return;
                }
                TextToolInputData textToolInputData = (TextToolInputData)(InputParam ?? throw new UnreachableException("InputParam has no value."));
                textToolInputData.XLocation = num;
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
                        Method_1((CamCanvas)CurrentCanvas);
                    }
                }
            }
            else if (OperationType == CommonEnums.TextMarkOperationType.DeleteTextMark)
            {
                Method18(mousePoint);
            }
            else
            {
                _ = OperationType;
            }
            CurrentCanvas.SetCommand(new SelectCommand());
        }

        public override async void Execute()
        {
            CamCanvas? wPFCamCanvas = CurrentCanvas as CamCanvas;
            if (!(wPFCamCanvas ?? throw new UnreachableException("wPFCamCanvas has no value.")).RemnantShapes.IsNullOrEmpty())
            {
                TextMarkCommandType = TextMarkType.OnRemnantArea;
            }
            else
            {
                if (wPFCamCanvas.DataModel.SelectedCount <= 0)
                {
                    return;
                }
                TextMarkCommandType = TextMarkType.OnPart;
            }
            ShowCommandStatus(CommandEnums.CommandStatusExtended.Step1);
            Method16();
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
                Method_1((CamCanvas)CurrentCanvas);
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
            MarkingFailType markingFailtype_ = MarkingFailType.None;
            List<CloseShapeTool>? list_ = [];
            UnitPoint unitPoint_ = new(textToolInputData.XLocation, textToolInputData.YLocation);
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
                    _ = Method7(camShape, unitPoint_, out markingFailtype_, out list_);
                    break;
                case CommonEnums.ApplyOperationMode.SamePositionParts:
                    _ = Method7(camShape, unitPoint_, out markingFailtype_, out list_);
                    if (!list_.IsNullOrEmpty())
                    {
                        List<CAMShapeTool> camShapes = [.. from cAMShapeTool in CurrentCanvas.DataModel.ActiveDrawingObjects.OfType<CAMShapeTool>()
                                                     where cAMShapeTool.UniqueID != camShape.UniqueID
                                                     select cAMShapeTool];
                        Method8(camShape, camShapes, ApplyOperationMode == CommonEnums.ApplyOperationMode.SamePositionParts, list_, unitPoint_);
                    }
                    break;
                case CommonEnums.ApplyOperationMode.AllIdenticalParts:
                    _ = Method7(camShape, unitPoint_, out markingFailtype_, out list_);
                    if (!list_.IsNullOrEmpty())
                    {
                        List<CAMShapeTool> otherCamShapes = [.. from cAMShapeTool in CurrentCanvas.DataModel.ActiveDrawingObjects.OfType<CAMShapeTool>()
                                                     where cAMShapeTool.UniqueID != camShape.UniqueID
                                                     select cAMShapeTool];
                        Method8(camShape, otherCamShapes, ApplyOperationMode != CommonEnums.ApplyOperationMode.AllIdenticalParts, list_, unitPoint_);
                    }
                    break;
                case CommonEnums.ApplyOperationMode.Cancel:
                default:
                    break;
            }
            CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
        }

        private void Method_1(CamCanvas camCanvas)
        {
            if (InputParam is not TextToolInputData textToolInputData)
            {
                return;
            }
            VectorTextParam? vectorTextParam = Method17(textToolInputData);
            MarkingFailType markingFailtype_ = MarkingFailType.None;
            _ = new List<CloseShapeTool>();
            if (vectorTextParam == null)
            {
                return;
            }
            List<CloseShapeTool> list = [];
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
                UnitPoint unitPoint = new(textToolInputData.XLocation, textToolInputData.YLocation);
                drawObjects = Method3(unitPoint, vectorTextParam);
                if (drawObjects.IsNullOrEmpty())
                {
                    return;
                }
                drawObjects.ForEach(drawObject =>
                {
                    drawObject.OperationMode.Mode = CommonEnums.EOperationMode.Marking;
                });
                list = MarkingHelper.GetMarkingShapes(drawObjects);
                if (!list.IsNullOrEmpty())
                {
                    if (!Method2(camCanvas, list, out markingFailtype_) && markingFailtype_ != MarkingFailType.None)
                    {
                        string string_ = (markingFailtype_ == MarkingFailType.MarkingTextFailed) ? CommonFunction.GetUIMessage("REMNANT_MARKING_NOT_ALLOW") : CommonFunction.GetUIMessage("MARKING_OUT_OF_REMNANT");
                        _ = CurrentCanvas.ShowCommandDialog(string_, CommonFunction.GetUIMessage("MARKING_OPERATION_FAIL"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
                        _ = list.ToList();
                        list.Clear();
                        ShowCommandStatus(CommandEnums.CommandStatusExtended.OperationFailed);
                        CurrentCanvas.SetCommand(new SelectCommand());
                        return;
                    }
                    TextMarkTool textmarkShape = TextMarkTool.GetTextmarkShape(new TextMarkParameters(list, textInputParameter, unitPoint));
                    camCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
                    camCanvas.AddTextMark(textmarkShape, bool12: true);
                    camCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
                }
                CurrentCanvas.SetCommand(new SelectCommand());
            }
            catch (Exception exception_) when (ErrorPolicy.IsRecoverable(exception_))
            {
                ExceptionHelper.LogError(exception_);
            }
        }

        public static void CreateAndAddRemnantTextsToCanvas(CamCanvas wpfcamCanvas0, IReadOnlyList<RemnantTextMarkInfo> remnantTextMarkInfos)
        {
            if (remnantTextMarkInfos.IsNullOrEmpty())
            {
                return;
            }
            try
            {
                ArgumentNullException.ThrowIfNull(wpfcamCanvas0);
                wpfcamCanvas0.DataModel.UndoRedoBuffer.StartNewCommandBunch();
                foreach (RemnantTextMarkInfo item in remnantTextMarkInfos)
                {
                    List<CloseShapeTool> list = [];
                    try
                    {
                        List<IDrawObject>? drawObjects = [];
                        UnitPoint location = item.Location;
                        VectorTextParam vectorTextParam = new()
                        {
                            FontAngle = (item.TextInputParameter ?? throw new UnreachableException("TextInputParameter has no value.")).FontAngle,
                            FontHeight = item.TextInputParameter.FontHeight,
                            SkewAngle = item.TextInputParameter.SkewAngle,
                            Text = item.TextInputParameter.Text ?? throw new UnreachableException("Text has no value."),
                            TextWidth = item.TextInputParameter.TextWidth,
                            Units = item.TextInputParameter.Units,
                            VectorTextType = item.TextInputParameter.VectorTextType
                        };
                        VectorTextParam vectorTextParam_ = vectorTextParam;
                        drawObjects = Method3(location, vectorTextParam_);
                        if (drawObjects.IsNullOrEmpty())
                        {
                            return;
                        }
                        drawObjects.ForEach(drawObject =>
                        {
                            drawObject.OperationMode.Mode = CommonEnums.EOperationMode.Marking;
                        });
                        list = MarkingHelper.GetMarkingShapes(drawObjects);
                        if (!list.IsNullOrEmpty())
                        {
                            TextMarkTool textmarkShape = TextMarkTool.GetTextmarkShape(new TextMarkParameters(list, item.TextInputParameter, location));
                            wpfcamCanvas0.AddTextMark(textmarkShape, bool12: true);
                        }
                    }
                    catch (Exception exception_) when (ErrorPolicy.IsRecoverable(exception_))
                    {
                        ExceptionHelper.LogError(exception_);
                    }
                }
                wpfcamCanvas0.DataModel.UndoRedoBuffer.CompleteCommandBunch();
            }
            catch (Exception exception_2) when (ErrorPolicy.IsRecoverable(exception_2))
            {
                ExceptionHelper.LogError(exception_2);
            }
        }

        private bool Method2(CamCanvas camCanvas, List<CloseShapeTool> closeShapes, out MarkingFailType markingFailType)
        {
            markingFailType = MarkingFailType.None;
            if (closeShapes.IsNullOrEmpty())
            {
                return false;
            }
            StockHelper.DummyUsedSheetInfo? dummyUsedSheetInfo = StockHelper.Smethod7(camCanvas);
            RectangleLight boundingRectangleLightCached = RectangleHelper.GetBoundingRectangleLightCached(closeShapes);
            bool result = false;
            if (dummyUsedSheetInfo == null)
            {
                markingFailType = MarkingFailType.MarkingTextFailed;
                return false;
            }
            foreach (CloseShapeTool reusableCloseShape in dummyUsedSheetInfo.ReusableCloseShapes)
            {
                CAMShapeTool? camshapeTool_ = CAMShapeTool.CreateCAMShape(reusableCloseShape);
                if (camshapeTool_ != null && Method5(boundingRectangleLightCached, camshapeTool_, out markingFailType))
                {
                    result = true;
                }
            }
            return result;
        }

        private static List<IDrawObject>? Method3(UnitPoint unitPoint, VectorTextParam vectorTextParam)
        {
            List<IDrawObject> vectorTextDrawObjs = VectorTextCommand.GetVectorTextDrawObjs(unitPoint, vectorTextParam);
            return vectorTextDrawObjs.Count == 0 ? null : vectorTextDrawObjs;
        }

        private static bool Method4(CAMShapeTool firstCamShape, CAMShapeTool secondCamShape, bool bool_3)
        {
            if (firstCamShape.FamilyId != secondCamShape.FamilyId)
            {
                return false;
            }
            if (bool_3)
            {
                double double_ = firstCamShape.RotationAngle % 360.0;
                double double_2 = secondCamShape.RotationAngle % 360.0;
                if (!double_.EqualsInPrecision(double_2, 1.0))
                {
                    return false;
                }
            }
            return true;
        }

        private bool Method5(RectangleLight boundingRectangleLightCached, CAMShapeTool camShape, out MarkingFailType markingFailType)
        {
            markingFailType = MarkingFailType.None;
            CamCanvas sheetRectange = (CamCanvas)CurrentCanvas;
            RectangleLight secondRectangleLight = CanvasCommandHelper.SetSheetRectange(sheetRectange);
            return Smethod0(camShape, boundingRectangleLightCached, secondRectangleLight, out markingFailType);
        }

        private bool Method7(CAMShapeTool camShape, UnitPoint unitPoint, out MarkingFailType markingFailType, out List<CloseShapeTool>? closeShapes)
        {
            closeShapes = [];
            markingFailType = MarkingFailType.None;
            Dictionary<string, List<CloseShapeTool>> dictionary = [];
            try
            {
                double num = camShape.RotationAngle + camShape.RotationAngleAdjusted;
                camShape.RotateShape(0.0 - num, camShape.CenterOfGravityPoint);
                UnitPoint rotatedPoint = PointHelper.GetRotatedPoint(unitPoint, camShape.CenterOfGravityPoint, 0.0 - num);
                closeShapes = Method_12(rotatedPoint);
                if (closeShapes.IsNullOrEmpty())
                {
                    return false;
                }
                List<CloseShapeTool> otherCloseShapes = [];
                closeShapes.ForEach(closeShapeTool_0 =>
                {
                    CloseShapeTool item = closeShapeTool_0.CloneWithSameId();
                    camShape.CAMShapeParam.MarkingShapes.Add(item);
                    otherCloseShapes.Add(item);
                });
                closeShapes.Clear();
                closeShapes.AddRange(otherCloseShapes);
                RectangleLight boundingRectangleLightCached = RectangleHelper.GetBoundingRectangleLightCached(closeShapes.Cast<CloseShapeTool>().ToList());
                if (!Method5(boundingRectangleLightCached, camShape, out markingFailType))
                {
                    camShape.RotateShape(num, camShape.CenterOfGravityPoint);
                    if (markingFailType == MarkingFailType.MarkingShapeIsBigger)
                    {
                        _ = CurrentCanvas.ShowCommandDialog(CommonFunction.GetUIMessage("MARKING_NOTFIT"), CommonFunction.GetUIMessage("MARKING_OPERATION_FAIL"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
                        List<CloseShapeTool> thirdCloseShapes = [.. closeShapes];
                        _ = camShape.CAMShapeParam.MarkingShapes.RemoveAll(closeShapeTool_0 => thirdCloseShapes.Any(closeShapeTool => closeShapeTool.Id == closeShapeTool_0.Id));
                        closeShapes.Clear();
                        ShowCommandStatus(CommandEnums.CommandStatusExtended.OperationFailed);
                        return false;
                    }
                    if (markingFailType == MarkingFailType.MarkingShapeInterSectWithHole)
                    {
                        MessageBoxResult dialogResult = Common.ShowMessage(CommonFunction.GetUIMessage("MARKING_INTERSECT_HOLE"), CommonFunction.GetUIMessage("MARKING_OPERATION_FAIL"), MessageBoxButtons.OkCancel, MessageBoxIcon.Warning);
                        if (dialogResult == MessageBoxResult.Cancel)
                        {
                            List<CloseShapeTool> fourthCloseShapes = [.. closeShapes];
                            _ = camShape.CAMShapeParam.MarkingShapes.RemoveAll(closeShapeTool_0 => fourthCloseShapes.Any(closeShapeTool => closeShapeTool.Id == closeShapeTool_0.Id));
                            closeShapes.Clear();
                            return false;
                        }
                    }
                    else if (markingFailType == MarkingFailType.MarkingShapeIsOutOfShape)
                    {
                        _ = CurrentCanvas.ShowCommandDialog(CommonFunction.GetUIMessage("MARKING_OUT_OF_SHAPE"), CommonFunction.GetUIMessage("MARKING_OPERATION_FAIL"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
                        List<CloseShapeTool> list_4 = [.. closeShapes];
                        _ = camShape.CAMShapeParam.MarkingShapes.RemoveAll(closeShapeTool_0 => list_4.Any(closeShapeTool => closeShapeTool.Id == closeShapeTool_0.Id));
                        closeShapes.Clear();
                        ShowCommandStatus(CommandEnums.CommandStatusExtended.OperationFailed);
                        return false;
                    }
                }
                camShape.RotateShape(num, camShape.CenterOfGravityPoint);
                camShape.SetDirtyFlagOn();
                camShape.UpdateMeasurementsAndLocation();
                List<CloseShapeTool> list_5 = [.. closeShapes];
                List<CloseShapeTool> value = [.. camShape.CAMShapeParam.MarkingShapes.Where(closeShapeTool_0 => list_5.Any(closeShapeTool => closeShapeTool.Id == closeShapeTool_0.Id))];
                dictionary.Add(camShape.UniqueID, value);
                CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoTextMark(dictionary));
                CurrentCanvas.DoInvalidate();
            }
            catch (Exception exception_) when (ErrorPolicy.IsRecoverable(exception_))
            {
                ShowCommandStatus(CommandEnums.CommandStatusExtended.OperationFailed);
                ExceptionHelper.LogError(exception_);
                return false;
            }
            return true;
        }

        private void Method8(CAMShapeTool camShape, List<CAMShapeTool>? camShapes, bool bool_3, List<CloseShapeTool> closeShapes, UnitPoint unitPoint)
        {
            if (closeShapes.IsNullOrEmpty() || camShapes.IsNullOrEmpty())
            {
                return;
            }
            Dictionary<string, List<CloseShapeTool>> dictionary = [];
            try
            {
                for (int i = 0; i < camShapes.Count; i++)
                {
                    CAMShapeTool cAMShapeTool = camShapes[i];
                    if (Method4(cAMShapeTool, camShape, bool_3) && cAMShapeTool.UniqueID != camShape.UniqueID)
                    {
                        List<CloseShapeTool>? list = Method10(camShape, cAMShapeTool, unitPoint);
                        if (!list.IsNullOrEmpty())
                        {
                            List<CloseShapeTool> source = list;
                            dictionary.Add(cAMShapeTool.UniqueID, [.. source]);
                        }
                    }
                }
                CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoTextMark(dictionary));
            }
            catch (Exception exception_) when (ErrorPolicy.IsRecoverable(exception_))
            {
                ShowCommandStatus(CommandEnums.CommandStatusExtended.OperationFailed);
                ExceptionHelper.LogError(exception_);
            }
            CurrentCanvas.DoInvalidate();
        }

        private List<CloseShapeTool>? Method10(CAMShapeTool firstCamShape, CAMShapeTool secondCamShape, UnitPoint unitPoint_1)
        {
            List<CloseShapeTool> closeShapes = [];
            try
            {
                double num = firstCamShape.RotationAngle + firstCamShape.RotationAngleAdjusted;
                firstCamShape.RotateShape(0.0 - num, firstCamShape.CenterOfGravityPoint);
                UnitPoint rotatedPoint = PointHelper.GetRotatedPoint(unitPoint_1, firstCamShape.CenterOfGravityPoint, 0.0 - num);
                UnitPoint unitPoint = new(firstCamShape.BoundingBox.Left, firstCamShape.BoundingBox.Top);
                UnitPoint otherUnitPoint = rotatedPoint - unitPoint;
                firstCamShape.RotateShape(num, firstCamShape.CenterOfGravityPoint);
                double degree = secondCamShape.RotationAngle + secondCamShape.RotationAngleAdjusted;
                secondCamShape.RotateShape(0.0 - degree, secondCamShape.CenterOfGravityPoint);
                UnitPoint thirdUnitPoint = new(secondCamShape.BoundingBox.Left, secondCamShape.BoundingBox.Top);
                UnitPoint fourthUnitPoint = thirdUnitPoint + otherUnitPoint;
                List<CloseShapeTool>? list = Method_12(fourthUnitPoint);
                if (list.IsNullOrEmpty())
                {
                    return null;
                }
                list.ForEach(closeShape =>
                {
                    secondCamShape.CAMShapeParam.MarkingShapes.Add(closeShape);
                    closeShapes.Add(closeShape);
                });
                secondCamShape.RotateShape(degree, secondCamShape.CenterOfGravityPoint);
                secondCamShape.SetDirtyFlagOn();
            }
            catch (Exception exception_) when (ErrorPolicy.IsRecoverable(exception_))
            {
                ExceptionHelper.LogError(exception_);
            }
            return closeShapes;
        }

        private List<CloseShapeTool>? Method_12(UnitPoint unitPoint)
        {
            if (InputParam == null)
            {
                return null;
            }
            List<CloseShapeTool> list = [];
            TextToolInputData? textToolInputData_ = InputParam as TextToolInputData;
            VectorTextParam? vectorTextParam = Method17(textToolInputData_);
            if (vectorTextParam == null)
            {
                return null;
            }
            List<IDrawObject>? drawObjects = Method3(unitPoint, vectorTextParam);
            if (drawObjects.IsNullOrEmpty())
            {
                return null;
            }
            drawObjects.ForEach(drawObject =>
            {
                drawObject.OperationMode.Mode = CommonEnums.EOperationMode.Marking;
            });
            list = MarkingHelper.GetMarkingShapes(drawObjects);
            return list ?? null;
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
            Method14(InputParam);
            return true;
        }

        private static void Method14(object inputParam)
        {
            if (inputParam != null && inputParam is TextToolInputData textToolInputData && TextHelper.IsStyleAvailable(textToolInputData.FontFamily, CadFontStyle.Regular))
            {
                CadFont font = new(textToolInputData.FontFamily, 10f);
                textToolInputData.Font = font;
            }
        }

        private void Method16()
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

        private static VectorTextParam? Method17(TextToolInputData? textToolInputData)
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

        private static bool Smethod0(CAMShapeTool camShape, RectangleLight firstRectangleLight, RectangleLight secondRectangleLight, out MarkingFailType markingFailType)
        {
            markingFailType = MarkingFailType.None;
            List<IDrawObject> list =
            [
                LineTool.GetLine(new LineParameter(new UnitPoint(firstRectangleLight.Left, firstRectangleLight.Top), new UnitPoint(firstRectangleLight.Right, firstRectangleLight.Top))),
                LineTool.GetLine(new LineParameter(new UnitPoint(firstRectangleLight.Right, firstRectangleLight.Top), new UnitPoint(firstRectangleLight.Right, firstRectangleLight.Bottom))),
                LineTool.GetLine(new LineParameter(new UnitPoint(firstRectangleLight.Right, firstRectangleLight.Bottom), new UnitPoint(firstRectangleLight.Left, firstRectangleLight.Bottom))),
                LineTool.GetLine(new LineParameter(new UnitPoint(firstRectangleLight.Left, firstRectangleLight.Bottom), new UnitPoint(firstRectangleLight.Left, firstRectangleLight.Top))),
            ];
            CloseShapeTool closeShapeTool_ = CloseShapeTool.CreateCloseShapeFromShapes(list)
                ?? throw new InvalidOperationException("The text outline must contain drawing objects.");
            CloseShapeTool closeShapeTool = closeShapeTool_.CloneWithSameId();
            double degree = camShape.RotationAngle + camShape.RotationAngleAdjusted;
            UnitPoint referencePoint = new(firstRectangleLight.Left, firstRectangleLight.Top);
            closeShapeTool.RotateShape(degree, referencePoint);
            return Smethod1(closeShapeTool_, closeShapeTool, [camShape], firstRectangleLight, secondRectangleLight, out markingFailType);
        }

        private static bool Smethod1(CloseShapeTool closeShape, CloseShapeTool sideShape, List<CAMShapeTool>? camShapes, RectangleLight firstRectangleLight, RectangleLight secondRectangleLight, out MarkingFailType markingFailType)
        {
            markingFailType = MarkingFailType.None;
            if (!Utils.IsInsideSheet(firstRectangleLight, secondRectangleLight))
            {
                markingFailType = MarkingFailType.MarkingShapeIsBigger;
                return false;
            }
            if (camShapes == null)
            {
                return false;
            }
            List<CAMShapeTool> source = [.. camShapes];
            CloseShapeTool? closeShapeTool = null;
            bool checkBothSideShapes = false;
            bool flag = false;
            List<CanvasCommandHelper.PreparedDataShape> source2 = [.. source.Select(CanvasCommandHelper.PrepareSideData)];
            if (flag = BevelShapeHelper.HasBevelCloseShape(sideShape, BevelCuttingType.Bottom))
            {
                closeShapeTool = sideShape.BottomBevelCloseShape;
                checkBothSideShapes = ShapeIntersectionRemovalHelper.CheckIntersectionForBothCloseShapes(closeShape);
            }
            CanvasCommandHelper.PreparedData preparedData = new()
            {
                SideShape = sideShape,
                SideBevelShape = closeShapeTool,
                CheckBothSideShapes = checkBothSideShapes,
                ShapeHasBottomBevel = flag
            };
            CanvasCommandHelper.PreparedData outer = preparedData;
            CanvasCommandHelper.PreparedDataShape preparedDataShape = new()
            {
                Outer = outer
            };
            bool result = false;
            List<CanvasCommandHelper.PreparedDataShape> list = [.. source2];
            for (int num = 0; num < list.Count; num++)
            {
                CanvasCommandHelper.PreparedDataShape preparedDataShape2 = list[num];
                CanvasCommandHelper.PreparedData outer2 = preparedDataShape2.Outer;
                switch (CanvasCommandHelper.CheckIntersection(sideShape, closeShapeTool, outer2.SideShape, outer2.SideBevelShape, checkBothSideShapes, flag, outer2.CheckBothSideShapes, outer2.ShapeHasBottomBevel))
                {
                    case IntersectionDetectionHelper.IntersectionResult.NoIntersection:
                        markingFailType = MarkingFailType.MarkingShapeIsOutOfShape;
                        break;
                    case IntersectionDetectionHelper.IntersectionResult.IsInside:
                        markingFailType = MarkingFailType.None;
                        result = true;
                        foreach (CanvasCommandHelper.PreparedData item in preparedDataShape2.Inner)
                        {
                            switch (CanvasCommandHelper.CheckIntersection(sideShape, closeShapeTool, item.SideShape, item.SideBevelShape, checkBothSideShapes, flag, item.CheckBothSideShapes, item.ShapeHasBottomBevel))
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

        private void Method18(UnitPoint unitPoint)
        {
            CamCanvas wPFCamCanvas = (CamCanvas)CurrentCanvas;
            TextMarkTool? textMarkTool = Method19(wPFCamCanvas, unitPoint);
            if (textMarkTool == null)
            {
                return;
            }
            wPFCamCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            wPFCamCanvas.DeleteTextMarkShape(textMarkTool, bool12: true);
            foreach (CloseShapeTool textMarkCloseShape in textMarkTool.TextMarkToolParam.TextMarkCloseShapes)
            {
                LeadPoint? leadPoint = wPFCamCanvas.ToolPath.FindLeadPoint(textMarkCloseShape);
                if (leadPoint != null)
                {
                    _ = wPFCamCanvas.ToolPath.Remove(leadPoint);
                }
            }
            wPFCamCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
            wPFCamCanvas.DoInvalidate();
        }

        private static TextMarkTool? Method19(CamCanvas camCanvas, UnitPoint unitPoint)
        {
            if (camCanvas.RemanantMarkingTexts.IsNullOrEmpty())
            {
                return null;
            }
            foreach (TextMarkTool remanantMarkingText in camCanvas.RemanantMarkingTexts)
            {
                if (remanantMarkingText.TextMarkToolParam.TextMarkCloseShapes.IsNullOrEmpty())
                {
                    break;
                }
                _ = RectangleHelper.GetBoundingRectangle(remanantMarkingText.TextMarkToolParam.TextMarkCloseShapes.Cast<IDrawObject>().ToList());
                _ = RectangleHelper.GetBoundingRectangleLightCached(remanantMarkingText.TextMarkToolParam.TextMarkCloseShapes.ToList());
                foreach (CloseShapeTool textMarkCloseShape in remanantMarkingText.TextMarkToolParam.TextMarkCloseShapes)
                {
                    if (textMarkCloseShape.CloseShapeParam.DrawingObjects.Any(drawObject => ShapeHelper.IsPointOnGeometry(drawObject, unitPoint, 0.5)))
                    {
                        return remanantMarkingText;
                    }
                }
            }
            return null;
        }

    }
}
