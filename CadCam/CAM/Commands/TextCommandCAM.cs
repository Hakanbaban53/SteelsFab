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
using System.Runtime.CompilerServices;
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

        [field: CompilerGenerated]
        public TextMarkType TextMarkCommandType
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        private object? InputParam
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public TextCommand.TextToolsCommandType CommandType
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        private CommonEnums.ApplyOperationMode ApplyOperationMode
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public CommonEnums.TextMarkOperationType OperationType
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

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
                if ((wPFCamCanvas ?? throw new UnreachableException("wPFCamCanvas has no value.")).DataModel.SelectedCount == 0 && (wPFCamCanvas.RemnantShapes.IsNullOrEmpty() || wPFCamCanvas.RemnantShapes.Where(remnantTool_0 => remnantTool_0.IsValidRemnant).ToList().IsNullOrEmpty()))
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
                double num2 = mousePoint.YWhole.RoundToThreePrecision();
                UnitPoint unitPoint = new(num, num2);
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
                textToolInputData.YLocation = num2;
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
            CAMShapeTool? camshapeTool_0 = CurrentCanvas.DataModel.SelectedObjects.OfType<CAMShapeTool>().FirstOrDefault();
            if (camshapeTool_0 == null || CommandType != TextCommand.TextToolsCommandType.VectorTextTool)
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
                    _ = Method7(camshapeTool_0, unitPoint_, out markingFailtype_, out list_);
                    break;
                case CommonEnums.ApplyOperationMode.SamePositionParts:
                    _ = Method7(camshapeTool_0, unitPoint_, out markingFailtype_, out list_);
                    if (!list_.IsNullOrEmpty())
                    {
                        List<CAMShapeTool> list_3 = [.. from cAMShapeTool in CurrentCanvas.DataModel.ActiveDrawingObjects.OfType<CAMShapeTool>()
                                                     where cAMShapeTool.UniqueID != camshapeTool_0.UniqueID
                                                     select cAMShapeTool];
                        Method8(camshapeTool_0, list_3, ApplyOperationMode == CommonEnums.ApplyOperationMode.SamePositionParts, list_, unitPoint_);
                    }
                    break;
                case CommonEnums.ApplyOperationMode.AllIdenticalParts:
                    _ = Method7(camshapeTool_0, unitPoint_, out markingFailtype_, out list_);
                    if (!list_.IsNullOrEmpty())
                    {
                        List<CAMShapeTool> list_2 = [.. from cAMShapeTool in CurrentCanvas.DataModel.ActiveDrawingObjects.OfType<CAMShapeTool>()
                                                     where cAMShapeTool.UniqueID != camshapeTool_0.UniqueID
                                                     select cAMShapeTool];
                        Method8(camshapeTool_0, list_2, ApplyOperationMode != CommonEnums.ApplyOperationMode.AllIdenticalParts, list_, unitPoint_);
                    }
                    break;
                case CommonEnums.ApplyOperationMode.Cancel:
                default:
                    break;
            }
            CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
        }

        private void Method_1(CamCanvas wpfcamCanvas_0)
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
                List<IDrawObject>? list2 = [];
                UnitPoint unitPoint = new(textToolInputData.XLocation, textToolInputData.YLocation);
                list2 = Method3(unitPoint, vectorTextParam);
                if (list2.IsNullOrEmpty())
                {
                    return;
                }
                list2.ForEach(idrawObject_0 =>
                {
                    idrawObject_0.OperationMode.Mode = CommonEnums.EOperationMode.Marking;
                });
                list = MarkingHelper.GetMarkingShapes(list2);
                if (!list.IsNullOrEmpty())
                {
                    if (!Method2(wpfcamCanvas_0, list, out markingFailtype_) && markingFailtype_ != MarkingFailType.None)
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
                    wpfcamCanvas_0.DataModel.UndoRedoBuffer.StartNewCommandBunch();
                    wpfcamCanvas_0.AddTextMark(textmarkShape, bool12: true);
                    wpfcamCanvas_0.DataModel.UndoRedoBuffer.CompleteCommandBunch();
                }
                CurrentCanvas.SetCommand(new SelectCommand());
            }
            catch (Exception exception_) when (ErrorPolicy.IsRecoverable(exception_))
            {
                ExceptionHelper.LogError(exception_);
            }
        }

        public static void CreateAndAddRemnantTextsToCanvas(CamCanvas wpfcamCanvas0, IReadOnlyList<RemnantTextMarkInfo> list0)
        {
            if (list0.IsNullOrEmpty())
            {
                return;
            }
            try
            {
                ArgumentNullException.ThrowIfNull(wpfcamCanvas0);
                wpfcamCanvas0.DataModel.UndoRedoBuffer.StartNewCommandBunch();
                foreach (RemnantTextMarkInfo item in list0)
                {
                    List<CloseShapeTool> list = [];
                    try
                    {
                        List<IDrawObject>? list2 = [];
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
                        list2 = Method3(location, vectorTextParam_);
                        if (list2.IsNullOrEmpty())
                        {
                            return;
                        }
                        list2.ForEach(idrawObject_0 =>
                        {
                            idrawObject_0.OperationMode.Mode = CommonEnums.EOperationMode.Marking;
                        });
                        list = MarkingHelper.GetMarkingShapes(list2);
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

        private bool Method2(CamCanvas wpfcamCanvas_0, List<CloseShapeTool> list_0, out MarkingFailType markingFailType_0)
        {
            markingFailType_0 = MarkingFailType.None;
            if (list_0.IsNullOrEmpty())
            {
                return false;
            }
            StockHelper.DummyUsedSheetInfo? dummyUsedSheetInfo = StockHelper.Smethod7(wpfcamCanvas_0);
            RectangleLight boundingRectangleLightCached = RectangleHelper.GetBoundingRectangleLightCached(list_0);
            bool result = false;
            if (dummyUsedSheetInfo == null)
            {
                markingFailType_0 = MarkingFailType.MarkingTextFailed;
                return false;
            }
            foreach (CloseShapeTool reusableCloseShape in dummyUsedSheetInfo.ReusableCloseShapes)
            {
                CAMShapeTool? camshapeTool_ = CAMShapeTool.CreateCAMShape(reusableCloseShape);
                if (camshapeTool_ != null && Method5(boundingRectangleLightCached, camshapeTool_, out markingFailType_0))
                {
                    result = true;
                }
            }
            return result;
        }

        private static List<IDrawObject>? Method3(UnitPoint unitPoint_1, VectorTextParam vectorTextParam_0)
        {
            List<IDrawObject> vectorTextDrawObjs = VectorTextCommand.GetVectorTextDrawObjs(unitPoint_1, vectorTextParam_0);
            return vectorTextDrawObjs.Count == 0 ? null : vectorTextDrawObjs;
        }

        private static bool Method4(CAMShapeTool camshapeTool_0, CAMShapeTool camshapeTool_1, bool bool_3)
        {
            if (camshapeTool_0.FamilyId != camshapeTool_1.FamilyId)
            {
                return false;
            }
            if (bool_3)
            {
                double double_ = camshapeTool_0.RotationAngle % 360.0;
                double double_2 = camshapeTool_1.RotationAngle % 360.0;
                if (!double_.EqualsInPrecision(double_2, 1.0))
                {
                    return false;
                }
            }
            return true;
        }

        private bool Method5(RectangleLight rectangleLight_0, CAMShapeTool camshapeTool_0, out MarkingFailType markingFailType_0)
        {
            markingFailType_0 = MarkingFailType.None;
            CamCanvas sheetRectange = (CamCanvas)CurrentCanvas;
            RectangleLight rectangleLight_1 = CanvasCommandHelper.SetSheetRectange(sheetRectange);
            return Smethod0(camshapeTool_0, rectangleLight_0, rectangleLight_1, out markingFailType_0);
        }

        private bool Method7(CAMShapeTool camshapeTool_0, UnitPoint unitPoint_1, out MarkingFailType markingFailType_0, out List<CloseShapeTool>? list_0)
        {
            list_0 = [];
            markingFailType_0 = MarkingFailType.None;
            Dictionary<string, List<CloseShapeTool>> dictionary = [];
            try
            {
                double num = camshapeTool_0.RotationAngle + camshapeTool_0.RotationAngleAdjusted;
                camshapeTool_0.RotateShape(0.0 - num, camshapeTool_0.CenterOfGravityPoint);
                UnitPoint rotatedPoint = PointHelper.GetRotatedPoint(unitPoint_1, camshapeTool_0.CenterOfGravityPoint, 0.0 - num);
                list_0 = Method_12(rotatedPoint);
                if (list_0.IsNullOrEmpty())
                {
                    return false;
                }
                List<CloseShapeTool> list_1 = [];
                list_0.ForEach(closeShapeTool_0 =>
                {
                    CloseShapeTool item = closeShapeTool_0.CloneWithSameId();
                    camshapeTool_0.CAMShapeParam.MarkingShapes.Add(item);
                    list_1.Add(item);
                });
                list_0.Clear();
                list_0.AddRange(list_1);
                RectangleLight boundingRectangleLightCached = RectangleHelper.GetBoundingRectangleLightCached(list_0.Cast<CloseShapeTool>().ToList());
                if (!Method5(boundingRectangleLightCached, camshapeTool_0, out markingFailType_0))
                {
                    camshapeTool_0.RotateShape(num, camshapeTool_0.CenterOfGravityPoint);
                    if (markingFailType_0 == MarkingFailType.MarkingShapeIsBigger)
                    {
                        _ = CurrentCanvas.ShowCommandDialog(CommonFunction.GetUIMessage("MARKING_NOTFIT"), CommonFunction.GetUIMessage("MARKING_OPERATION_FAIL"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
                        List<CloseShapeTool> list_2 = [.. list_0];
                        _ = camshapeTool_0.CAMShapeParam.MarkingShapes.RemoveAll(closeShapeTool_0 => list_2.Any(closeShapeTool => closeShapeTool.Id == closeShapeTool_0.Id));
                        list_0.Clear();
                        ShowCommandStatus(CommandEnums.CommandStatusExtended.OperationFailed);
                        return false;
                    }
                    if (markingFailType_0 == MarkingFailType.MarkingShapeInterSectWithHole)
                    {
                        MessageBoxResult dialogResult = Common.ShowMessage(CommonFunction.GetUIMessage("MARKING_INTERSECT_HOLE"), CommonFunction.GetUIMessage("MARKING_OPERATION_FAIL"), MessageBoxButtons.OkCancel, MessageBoxIcon.Warning);
                        if (dialogResult == MessageBoxResult.Cancel)
                        {
                            List<CloseShapeTool> list_3 = [.. list_0];
                            _ = camshapeTool_0.CAMShapeParam.MarkingShapes.RemoveAll(closeShapeTool_0 => list_3.Any(closeShapeTool => closeShapeTool.Id == closeShapeTool_0.Id));
                            list_0.Clear();
                            return false;
                        }
                    }
                    else if (markingFailType_0 == MarkingFailType.MarkingShapeIsOutOfShape)
                    {
                        _ = CurrentCanvas.ShowCommandDialog(CommonFunction.GetUIMessage("MARKING_OUT_OF_SHAPE"), CommonFunction.GetUIMessage("MARKING_OPERATION_FAIL"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
                        List<CloseShapeTool> list_4 = [.. list_0];
                        _ = camshapeTool_0.CAMShapeParam.MarkingShapes.RemoveAll(closeShapeTool_0 => list_4.Any(closeShapeTool => closeShapeTool.Id == closeShapeTool_0.Id));
                        list_0.Clear();
                        ShowCommandStatus(CommandEnums.CommandStatusExtended.OperationFailed);
                        return false;
                    }
                }
                camshapeTool_0.RotateShape(num, camshapeTool_0.CenterOfGravityPoint);
                camshapeTool_0.SetDirtyFlagOn();
                camshapeTool_0.UpdateMeasurementsAndLocation();
                List<CloseShapeTool> list_5 = [.. list_0];
                List<CloseShapeTool> value = [.. camshapeTool_0.CAMShapeParam.MarkingShapes.Where(closeShapeTool_0 => list_5.Any(closeShapeTool => closeShapeTool.Id == closeShapeTool_0.Id))];
                dictionary.Add(camshapeTool_0.UniqueID, value);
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

        private void Method8(CAMShapeTool camshapeTool_0, List<CAMShapeTool>? list_0, bool bool_3, List<CloseShapeTool> list_1, UnitPoint unitPoint_1)
        {
            if (list_1.IsNullOrEmpty() || list_0.IsNullOrEmpty())
            {
                return;
            }
            Dictionary<string, List<CloseShapeTool>> dictionary = [];
            try
            {
                for (int i = 0; i < list_0.Count; i++)
                {
                    CAMShapeTool cAMShapeTool = list_0[i];
                    if (Method4(cAMShapeTool, camshapeTool_0, bool_3) && cAMShapeTool.UniqueID != camshapeTool_0.UniqueID)
                    {
                        List<CloseShapeTool>? list = Method10(camshapeTool_0, cAMShapeTool, unitPoint_1);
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

        private List<CloseShapeTool>? Method10(CAMShapeTool camshapeTool_0, CAMShapeTool camshapeTool_1, UnitPoint unitPoint_1)
        {
            List<CloseShapeTool> list_1 = [];
            try
            {
                double num = camshapeTool_0.RotationAngle + camshapeTool_0.RotationAngleAdjusted;
                camshapeTool_0.RotateShape(0.0 - num, camshapeTool_0.CenterOfGravityPoint);
                UnitPoint rotatedPoint = PointHelper.GetRotatedPoint(unitPoint_1, camshapeTool_0.CenterOfGravityPoint, 0.0 - num);
                UnitPoint unitPoint = new(camshapeTool_0.BoundingBox.Left, camshapeTool_0.BoundingBox.Top);
                UnitPoint unitPoint2 = rotatedPoint - unitPoint;
                camshapeTool_0.RotateShape(num, camshapeTool_0.CenterOfGravityPoint);
                double num2 = camshapeTool_1.RotationAngle + camshapeTool_1.RotationAngleAdjusted;
                camshapeTool_1.RotateShape(0.0 - num2, camshapeTool_1.CenterOfGravityPoint);
                UnitPoint unitPoint3 = new(camshapeTool_1.BoundingBox.Left, camshapeTool_1.BoundingBox.Top);
                UnitPoint unitPoint_2 = unitPoint3 + unitPoint2;
                List<CloseShapeTool>? list = Method_12(unitPoint_2);
                if (list.IsNullOrEmpty())
                {
                    return null;
                }
                list.ForEach(closeShapeTool_0 =>
                {
                    camshapeTool_1.CAMShapeParam.MarkingShapes.Add(closeShapeTool_0);
                    list_1.Add(closeShapeTool_0);
                });
                camshapeTool_1.RotateShape(num2, camshapeTool_1.CenterOfGravityPoint);
                camshapeTool_1.SetDirtyFlagOn();
            }
            catch (Exception exception_) when (ErrorPolicy.IsRecoverable(exception_))
            {
                ExceptionHelper.LogError(exception_);
            }
            return list_1;
        }

        private List<CloseShapeTool>? Method_12(UnitPoint unitPoint_1)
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
            List<IDrawObject>? list2 = Method3(unitPoint_1, vectorTextParam);
            if (list2.IsNullOrEmpty())
            {
                return null;
            }
            list2.ForEach(idrawObject_0 =>
            {
                idrawObject_0.OperationMode.Mode = CommonEnums.EOperationMode.Marking;
            });
            list = MarkingHelper.GetMarkingShapes(list2);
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

        private static void Method14(object object_1)
        {
            if (object_1 != null && object_1 is TextToolInputData textToolInputData && TextHelper.IsStyleAvailable(textToolInputData.FontFamily, CadFontStyle.Regular))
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

        private static VectorTextParam? Method17(TextToolInputData? textToolInputData_0)
        {
            if (textToolInputData_0 == null)
            {
                return null;
            }
            VectorTextParam vectorTextParam = new()
            {
                FontAngle = textToolInputData_0.FontAngle,
                FontHeight = textToolInputData_0.FontSize,
                SkewAngle = textToolInputData_0.SkewAngle,
                Text = textToolInputData_0.Text,
                TextWidth = textToolInputData_0.TextWidth,
                Units = textToolInputData_0.Units,
                VectorTextType = textToolInputData_0.VectorTextType
            };
            return vectorTextParam;
        }

        public override void ShowCommandStatus()
        {
            string string_ = string.Empty;
            string statusBarMessage = CurrentCanvas.GetStatusBarMessage("TEXTTOOLS");
            switch (CurrentCommandStatusExtended)
            {
                case CommandEnums.CommandStatusExtended.OperationFailed:
                    string_ = CurrentCanvas.GetStatusBarMessage("OPERATION_FAILED");
                    break;
                case CommandEnums.CommandStatusExtended.Step1:
                    string_ = CurrentCanvas.GetStatusBarMessage("INPUT_TEXT_VARIABLE");
                    break;
                case CommandEnums.CommandStatusExtended.None:
                case CommandEnums.CommandStatusExtended.Select:
                case CommandEnums.CommandStatusExtended.EditProperty:
                case CommandEnums.CommandStatusExtended.Step2:
                case CommandEnums.CommandStatusExtended.Step3:
                case CommandEnums.CommandStatusExtended.Step4:
                default:
                    break;
            }
            CurrentCanvas.SetStatusBarMessage(statusBarMessage, string_);
        }

        private static bool Smethod0(CAMShapeTool camshapeTool_0, RectangleLight rectangleLight_0, RectangleLight rectangleLight_1, out MarkingFailType markingFailType_0)
        {
            markingFailType_0 = MarkingFailType.None;
            List<IDrawObject> list =
            [
                LineTool.GetLine(new LineParameter(new UnitPoint(rectangleLight_0.Left, rectangleLight_0.Top), new UnitPoint(rectangleLight_0.Right, rectangleLight_0.Top))),
                LineTool.GetLine(new LineParameter(new UnitPoint(rectangleLight_0.Right, rectangleLight_0.Top), new UnitPoint(rectangleLight_0.Right, rectangleLight_0.Bottom))),
                LineTool.GetLine(new LineParameter(new UnitPoint(rectangleLight_0.Right, rectangleLight_0.Bottom), new UnitPoint(rectangleLight_0.Left, rectangleLight_0.Bottom))),
                LineTool.GetLine(new LineParameter(new UnitPoint(rectangleLight_0.Left, rectangleLight_0.Bottom), new UnitPoint(rectangleLight_0.Left, rectangleLight_0.Top))),
            ];
            CloseShapeTool closeShapeTool_ = CloseShapeTool.CreateCloseShapeFromShapes(list)
                ?? throw new InvalidOperationException("The text outline must contain drawing objects.");
            CloseShapeTool closeShapeTool = closeShapeTool_.CloneWithSameId();
            double degree = camshapeTool_0.RotationAngle + camshapeTool_0.RotationAngleAdjusted;
            UnitPoint referencePoint = new(rectangleLight_0.Left, rectangleLight_0.Top);
            closeShapeTool.RotateShape(degree, referencePoint);
            return Smethod1(closeShapeTool_, closeShapeTool, [camshapeTool_0], rectangleLight_0, rectangleLight_1, out markingFailType_0);
        }

        private static bool Smethod1(CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, List<CAMShapeTool>? list_0, RectangleLight rectangleLight_0, RectangleLight rectangleLight_1, out MarkingFailType markingFailType_0)
        {
            markingFailType_0 = MarkingFailType.None;
            if (!Utils.IsInsideSheet(rectangleLight_0, rectangleLight_1))
            {
                markingFailType_0 = MarkingFailType.MarkingShapeIsBigger;
                return false;
            }
            if (list_0 == null)
            {
                return false;
            }
            List<CAMShapeTool> source = [.. list_0];
            CloseShapeTool? closeShapeTool = null;
            bool checkBothSideShapes = false;
            bool flag = false;
            List<CanvasCommandHelper.PreparedDataShape> source2 = [.. source.Select(CanvasCommandHelper.PrepareSideData)];
            if (flag = BevelShapeHelper.HasBevelCloseShape(closeShapeTool_1, BevelCuttingType.Bottom))
            {
                closeShapeTool = closeShapeTool_1.BottomBevelCloseShape;
                checkBothSideShapes = ShapeIntersectionRemovalHelper.CheckIntersectionForBothCloseShapes(closeShapeTool_0);
            }
            CanvasCommandHelper.PreparedData preparedData = new()
            {
                SideShape = closeShapeTool_1,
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
                switch (CanvasCommandHelper.CheckIntersection(closeShapeTool_1, closeShapeTool, outer2.SideShape, outer2.SideBevelShape, checkBothSideShapes, flag, outer2.CheckBothSideShapes, outer2.ShapeHasBottomBevel))
                {
                    case IntersectionDetectionHelper.IntersectionResult.NoIntersection:
                        markingFailType_0 = MarkingFailType.MarkingShapeIsOutOfShape;
                        break;
                    case IntersectionDetectionHelper.IntersectionResult.IsInside:
                        markingFailType_0 = MarkingFailType.None;
                        result = true;
                        foreach (CanvasCommandHelper.PreparedData item in preparedDataShape2.Inner)
                        {
                            switch (CanvasCommandHelper.CheckIntersection(closeShapeTool_1, closeShapeTool, item.SideShape, item.SideBevelShape, checkBothSideShapes, flag, item.CheckBothSideShapes, item.ShapeHasBottomBevel))
                            {
                                case IntersectionDetectionHelper.IntersectionResult.NoIntersection:
                                    markingFailType_0 = MarkingFailType.None;
                                    break;
                                case IntersectionDetectionHelper.IntersectionResult.Intersection:
                                    markingFailType_0 = MarkingFailType.MarkingShapeInterSectWithHole;
                                    return false;
                                case IntersectionDetectionHelper.IntersectionResult.IsInside:
                                    markingFailType_0 = MarkingFailType.MarkingShapeIsOutOfShape;
                                    return false;
                                case IntersectionDetectionHelper.IntersectionResult.Parallel:
                                default:
                                    break;
                            }
                        }
                        break;
                    case IntersectionDetectionHelper.IntersectionResult.Intersection:
                        markingFailType_0 = MarkingFailType.MarkingShapeIsBigger;
                        return false;
                    case IntersectionDetectionHelper.IntersectionResult.Parallel:
                    default:
                        break;
                }
            }
            return result;
        }

        private void Method18(UnitPoint unitPoint_1)
        {
            CamCanvas wPFCamCanvas = (CamCanvas)CurrentCanvas;
            TextMarkTool? textMarkTool = Method19(wPFCamCanvas, unitPoint_1);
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

        private static TextMarkTool? Method19(CamCanvas wpfcamCanvas_0, UnitPoint unitPoint_1)
        {
            if (wpfcamCanvas_0.RemanantMarkingTexts.IsNullOrEmpty())
            {
                return null;
            }
            foreach (TextMarkTool remanantMarkingText in wpfcamCanvas_0.RemanantMarkingTexts)
            {
                if (remanantMarkingText.TextMarkToolParam.TextMarkCloseShapes.IsNullOrEmpty())
                {
                    break;
                }
                _ = RectangleHelper.GetBoundingRectangle(remanantMarkingText.TextMarkToolParam.TextMarkCloseShapes.Cast<IDrawObject>().ToList());
                _ = RectangleHelper.GetBoundingRectangleLightCached(remanantMarkingText.TextMarkToolParam.TextMarkCloseShapes.ToList());
                foreach (CloseShapeTool textMarkCloseShape in remanantMarkingText.TextMarkToolParam.TextMarkCloseShapes)
                {
                    if (textMarkCloseShape.CloseShapeParam.DrawingObjects.Any(idrawObject_0 => ShapeHelper.IsPointOnGeometry(idrawObject_0, unitPoint_1, 0.5)))
                    {
                        return remanantMarkingText;
                    }
                }
            }
            return null;
        }

    }
}
