using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.CommonCut;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.CAM.Remnants;
using SteelsFab.CadCam.CAM.Toolpaths;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Diagnostics;
using SteelsFab.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SteelsFab.CadCam.CAM.Lead;
using MessageBoxIcon = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAM.Commands
{
    internal class ToggleCuttingDirectionCommand : BaseCommand
    {
        private CommonEnums.ApplyOperationMode ApplyOperationMode { get; set; }

        public ToggleCuttingDirectionCommand()
        {
            CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
        }

        public override void Execute()
        {
            if (!CanExecute())
            {
                CurrentCanvas.SetCommand(new NoneCommand());
            }
            ShowCommandStatus();
        }

        public override bool CanExecute()
        {
            return CurrentCanvas is CamCanvas;
        }

        public override async void Execute(UnitPoint mousePoint, CommandEnums.CommandSenderType commandSenderType)
        {
            await HandlePointer(mousePoint, commandSenderType).ConfigureAwait(true);
        }

        public override async void Execute(UnitPoint mousePoint, List<IDrawObject> hitList, CommandEnums.CommandSenderType commandSenderType)
        {
            await HandlePointer(mousePoint, commandSenderType).ConfigureAwait(true);
        }

        private async Task HandlePointer(UnitPoint unitPoint, CommandEnums.CommandSenderType commandSenderType)
        {
            if (CanExecute())
            {
                if (commandSenderType == CommandEnums.CommandSenderType.MouseUp)
                {
                    await ToggleAt(CurrentCanvas, unitPoint).ConfigureAwait(true);
                }
                ShowCommandStatus();
                CurrentCanvas.DoInvalidate();
            }
        }

        private async Task ToggleAt(ICanvas canvas, UnitPoint unitPoint)
        {
            if (canvas is not CamCanvas wPFCamCanvas)
            {
                return;
            }

            try
            {
                RemnantTool? remnantTool = null;
                ShapeFinder.ShapeHit? @class = ShapeFinder.FindBorderHit(wPFCamCanvas, unitPoint);
                if (@class == null)
                {
                    remnantTool = RemnantHelper.FindRemnantAt(wPFCamCanvas, unitPoint);
                    if (remnantTool == null)
                    {
                        return;
                    }
                }
                if (@class != null)
                {
                    IDrawObject iDrawObject_ = @class.IDrawObject_0;
                    CAMShapeTool cAMShapeTool_ = @class.CAMShapeTool_0;
                    bool boolean_ = @class.Boolean_0;
                    SelectedLeadPoint? selectedLeadPoint = LeadSelectionHelper.GetLeadPointBasedOnLeadDrawingObjects(wPFCamCanvas, unitPoint);
                    selectedLeadPoint ??= LeadSelectionHelper.FindLeadPointBasedOnLeadPointOnly(wPFCamCanvas, wPFCamCanvas.ToolPath, unitPoint);
                    if (selectedLeadPoint == null || selectedLeadPoint.OriginalLeadPoint == null)
                    {
                        await CurrentCanvas.ShowCommandMessage(CommonFunction.GetUIMessage("SHAPE_HAS_NO_LEAD"), CommonFunction.GetUIMessage("GENERATE_TOOLPATH"), MessageBoxIcon.Error).ConfigureAwait(true);
                        CurrentCanvas.SetCommand(new NoneCommand());
                        return;
                    }

                    LeadHelper.SetLeadDistortionWarning(mLeadWillDistortShapes: false, bool_3: true);
                    LeadHelper.InitializeLeadValidationParameters(wPFCamCanvas);
                    await ChangeCuttingDirection(selectedLeadPoint, iDrawObject_, cAMShapeTool_, wPFCamCanvas, boolean_, unitPoint, @class.BevelCuttingType_0).ConfigureAwait(true);
                }
                else if (remnantTool != null)
                {
                    SelectedLeadPoint? leadPointBasedOnLeadDrawingObjects = LeadSelectionHelper.GetLeadPointBasedOnLeadDrawingObjects(wPFCamCanvas, unitPoint);
                    if (leadPointBasedOnLeadDrawingObjects == null)
                    {
                        await CurrentCanvas.ShowCommandMessage(CommonFunction.GetUIMessage("SHAPE_HAS_NO_LEAD"), CommonFunction.GetUIMessage("GENERATE_TOOLPATH"), MessageBoxIcon.Error).ConfigureAwait(true);
                        CurrentCanvas.SetCommand(new NoneCommand());
                        return;
                    }

                    LeadHelper.SetLeadDistortionWarning(mLeadWillDistortShapes: false, bool_3: true);
                    LeadHelper.InitializeLeadValidationParameters(wPFCamCanvas);
                    Method2(leadPointBasedOnLeadDrawingObjects, remnantTool, wPFCamCanvas, unitPoint);
                }
            }
            catch (Exception exception_) when (ErrorPolicy.IsRecoverable(exception_))
            {
                CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.OperationFailed;
                ExceptionHelper.LogError(exception_);
            }
            CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step2;
        }

        private static void Method2(SelectedLeadPoint selectedLeadPoint, IDrawObject? drawObject, CamCanvas camCanvas, UnitPoint unitPoint)
        {
            if (drawObject == null)
            {
                return;
            }
            CommonEnums.ERotationDirection manualCuttingDirection = selectedLeadPoint.OriginalLeadPoint.LeadCuttingDirection.ManualCuttingDirection;
            Configuration configurationSettings = camCanvas.ConfigurationSettings;
            ToolPath toolPath = camCanvas.ToolPath;
            double num = camCanvas.CoOrdinateSys.GetHitWidth();
            if (num > 3.0)
            {
                num = 3.0;
            }
            int index = -1;
            LeadPointValidityInput leadPointValidityInput_ = new(bool0: true);
            UpdateLeadPointInput updateLeadPointInput = new(drawObject, null, null, leadPointValidityInput_, LeadHelper.WarnLeadIntersectsWithNestedShapes, selectedLeadPoint.LeadPoint, unitPoint, configurationSettings)
            {
                ForceChangeCuttingDirection = true,
                ManualCuttingDirection = manualCuttingDirection,
                BevelType = selectedLeadPoint.Type,
                LeadObjectCuttingDirection = selectedLeadPoint.LeadPoint.LeadCuttingDirection
            };
            UpdateLeadPointInput updateLeadPointInput_ = updateLeadPointInput;
            LeadPoint? leadPoint = null;
            if (selectedLeadPoint.OriginalLeadPoint is RemnantLeadPoint)
            {
                index = selectedLeadPoint.LeadPointIndex;
                leadPoint = Method11(selectedLeadPoint, updateLeadPointInput_);
            }
            if (leadPoint != null)
            {
                camCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
                if (LeadHelper.AreLeadPointsInsideSheet(leadPoint))
                {
                    toolPath[index] = leadPoint;
                    camCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
                }
            }
        }

        public override void ShowCommandStatus()
        {
            string string_ = string.Empty;
            string empty = string.Empty;
            switch (CurrentCommandStatusExtended)
            {
                case CommandEnums.CommandStatusExtended.OperationFailed:
                    string_ = CurrentCanvas.GetStatusBarMessage("OPERATION_FAILED");
                    break;
                case CommandEnums.CommandStatusExtended.Step1:
                    string_ = CurrentCanvas.GetStatusBarMessage("SELECT_EDGE_FOR_CUTTING_DIRECTION");
                    break;
                case CommandEnums.CommandStatusExtended.Step2:
                    string_ = "Completed";
                    break;
                case CommandEnums.CommandStatusExtended.None:
                case CommandEnums.CommandStatusExtended.Select:
                case CommandEnums.CommandStatusExtended.EditProperty:
                case CommandEnums.CommandStatusExtended.Step3:
                case CommandEnums.CommandStatusExtended.Step4:
                default:
                    break;
            }
            CurrentCanvas.SetStatusBarMessage(empty, string_);
        }

        internal async Task ChangeCuttingDirection(SelectedLeadPoint selectedLeadPoint, IDrawObject drawObject, CAMShapeTool camShape, CamCanvas camCanvas, bool bool_3, UnitPoint unitPoint, BevelCuttingType bevelType, ToolPath? toolPath_0 = null)
        {
            try
            {
                if (camShape == null || drawObject == null)
                {
                    return;
                }
                CommonEnums.ERotationDirection manualCuttingDirection = selectedLeadPoint.OriginalLeadPoint.LeadCuttingDirection.ManualCuttingDirection;
                Configuration configurationSettings = camCanvas.ConfigurationSettings;
                ToolPath toolPath = toolPath_0 ?? camCanvas.ToolPath;
                double num = camCanvas.CoOrdinateSys.GetHitWidth();
                if (num > 3.0)
                {
                    num = 3.0;
                }
                int index = -1;
                LeadPointValidityInput leadPointValidityInput_ = new(bool0: true);
                List<CAMShapeTool> list_ = [.. from cAMShapeTool in camCanvas.GetCurrentCamShapes()
                                            where cAMShapeTool.UniqueID != camShape.UniqueID
                                            select cAMShapeTool];
                UpdateLeadPointInput updateLeadPointInput = new(drawObject, camShape, list_, leadPointValidityInput_, LeadHelper.WarnLeadIntersectsWithNestedShapes, selectedLeadPoint.LeadPoint, unitPoint, configurationSettings)
                {
                    ForceChangeCuttingDirection = true,
                    ManualCuttingDirection = manualCuttingDirection,
                    BevelType = selectedLeadPoint.Type,
                    LeadObjectCuttingDirection = selectedLeadPoint.LeadPoint.LeadCuttingDirection
                };
                UpdateLeadPointInput updateLeadPointInput2 = updateLeadPointInput;
                LeadPoint? leadPoint = null;
                if (selectedLeadPoint.OriginalLeadPoint is CloseShapeLeadPoint)
                {
                    index = selectedLeadPoint.LeadPointIndex;
                    leadPoint = Method4(selectedLeadPoint, updateLeadPointInput2, num, bool_3);
                }
                else if (selectedLeadPoint.OriginalLeadPoint is MicroJointCloseShapeLeadPoint)
                {
                    index = selectedLeadPoint.LeadPointIndex;
                    leadPoint = Method5(selectedLeadPoint, updateLeadPointInput2);
                }
                else if (selectedLeadPoint.OriginalLeadPoint is OpenShapeLeadPoint)
                {
                    index = selectedLeadPoint.LeadPointIndex;
                    leadPoint = LeadPointFactory.ReverseOpenShapeLead(updateLeadPointInput2, bool_3);
                }
                else if (selectedLeadPoint.OriginalLeadPoint is MarkingShapeLeadPoint)
                {
                    index = selectedLeadPoint.LeadPointIndex;
                    leadPoint = LeadPointFactory.ReverseMarkingShapeLead(updateLeadPointInput2, bool_3);
                }
                else if (selectedLeadPoint.OriginalLeadPoint is CutEdgeNotCutEdgeCloseShapeLeadPoint)
                {
                    index = selectedLeadPoint.LeadPointIndex;
                    leadPoint = Method6(selectedLeadPoint, updateLeadPointInput2);
                }
                else if (selectedLeadPoint.OriginalLeadPoint is AutoOrderedCommonCutCloseShapeLeadPoint)
                {
                    index = selectedLeadPoint.LeadPointIndex;
                    leadPoint = Method7(selectedLeadPoint, updateLeadPointInput2, camCanvas);
                }
                else if (selectedLeadPoint.OriginalLeadPoint is BevelCloseShapeLeadPoint)
                {
                    index = selectedLeadPoint.LeadPointIndex;
                    leadPoint = Method8(selectedLeadPoint, updateLeadPointInput2, bool_3);
                }
                else if (selectedLeadPoint.OriginalLeadPoint is LastCutCloseShapeLeadPoint)
                {
                    index = selectedLeadPoint.LeadPointIndex;
                    updateLeadPointInput2.BevelType = bevelType;
                    leadPoint = Method9(selectedLeadPoint, updateLeadPointInput2);
                }
                LeadHelper.ShowLeadDistortionWarning(camCanvas);
                if (updateLeadPointInput2.IsValid != true)
                {
                    CAxisHelper.ShowInvalidCAxisWarningMessage(CurrentCanvas);
                }
                if (leadPoint == null)
                {
                    return;
                }
                CommonEnums.ApplyOperationMode mode = await camCanvas.SelectPartScope(ApplyOperationMode).ConfigureAwait(true);
                if (mode == CommonEnums.ApplyOperationMode.Cancel)
                {
                    return;
                }

                ApplyOperationMode = mode;
                if (mode == CommonEnums.ApplyOperationMode.OnlyCurrentPart && !LeadHelper.AreLeadPointsInsideSheet(leadPoint))
                {
                    return;
                }

                camCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
                switch (ApplyOperationMode)
                {
                    case CommonEnums.ApplyOperationMode.OnlyCurrentPart:
                        toolPath[index] = leadPoint;
                        break;
                    case CommonEnums.ApplyOperationMode.SamePositionParts:
                        toolPath[index] = leadPoint;
                        _ = Method10(camCanvas, selectedLeadPoint, updateLeadPointInput2, bool_3: true);
                        break;
                    case CommonEnums.ApplyOperationMode.AllIdenticalParts:
                        toolPath[index] = leadPoint;
                        _ = Method10(camCanvas, selectedLeadPoint, updateLeadPointInput2, bool_3: false);
                        break;
                    case CommonEnums.ApplyOperationMode.Cancel:
                    default:
                        break;
                }
                camCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
            }
            catch (Exception exception_) when (ErrorPolicy.IsRecoverable(exception_))
            {
                await CurrentCanvas.ShowCommandMessage(Localization.LocalizedText.GetRequired("Cam.CuttingDirectionChangeFailed"), Localization.LocalizedText.GetRequired("Common.OperationFailed"), MessageBoxIcon.Error).ConfigureAwait(true);
                ExceptionHelper.LogError(exception_);
            }
        }

        private static LeadPoint? Method3(CamCanvas camCanvas, int leadPointIndex, LeadPoint leadPoint, SelectedLeadPoint selectedLeadPoint_0, UpdateLeadPointInput updateLeadPointInput, bool bool_3, double num = 3.0)
        {
            LeadPoint? result = null;
            SelectedLeadPoint selectedLeadPoint = new()
            {
                OriginalLeadPoint = leadPoint,
                LeadPoint = leadPoint,
                LeadPointIndex = leadPointIndex,
                ChildLeadPointIndex = (selectedLeadPoint_0.OriginalChildLeadPoint != null) ? selectedLeadPoint_0.ChildLeadPointIndex : (-1)
            };
            SelectedLeadPoint selectedLeadPoint2 = selectedLeadPoint;
            if (leadPoint is CloseShapeLeadPoint)
            {
                IDrawObject targetShape = (!bool_3) ? leadPoint.RequireCamShape().CAMShapeParam.RequireClosedShapeOuterLayer() : leadPoint.RequireOriginalDrawObject();
                updateLeadPointInput.TargetShape = targetShape;
                result = Method4(selectedLeadPoint2, updateLeadPointInput, num, bool_3);
            }
            else if (leadPoint is MicroJointCloseShapeLeadPoint microJointCloseShapeLeadPoint)
            {
                int childLeadPointIndex = selectedLeadPoint_0.ChildLeadPointIndex;
                if (childLeadPointIndex == -1)
                {
                    return null;
                }
                IDrawObject targetShape2 = (!bool_3) ? leadPoint.RequireCamShape().CAMShapeParam.RequireClosedShapeOuterLayer() : leadPoint.RequireOriginalDrawObject();
                updateLeadPointInput.TargetShape = targetShape2;
                selectedLeadPoint2.ChildLeadPoint = microJointCloseShapeLeadPoint.MicroJointLeadPoints[childLeadPointIndex].Clone() as MicroJointLeadPoint;
                result = Method5(selectedLeadPoint2, updateLeadPointInput);
            }
            else if (leadPoint is OpenShapeLeadPoint)
            {
                IDrawObject targetShape3 = (!bool_3) ? leadPoint.RequireCamShape().CAMShapeParam.RequireClosedShapeOuterLayer() : leadPoint.RequireOriginalDrawObject();
                updateLeadPointInput.TargetShape = targetShape3;
                result = LeadPointFactory.ReverseOpenShapeLead(updateLeadPointInput, bool_3);
            }
            else if (leadPoint is MarkingShapeLeadPoint)
            {
                IDrawObject targetShape4 = (!bool_3) ? leadPoint.RequireCamShape().CAMShapeParam.RequireClosedShapeOuterLayer() : leadPoint.RequireOriginalDrawObject();
                updateLeadPointInput.TargetShape = targetShape4;
                result = LeadPointFactory.ReverseMarkingShapeLead(updateLeadPointInput, bool_3);
            }
            else if (leadPoint is CutEdgeNotCutEdgeCloseShapeLeadPoint cutEdgeNotCutEdgeCloseShapeLeadPoint)
            {
                int childLeadPointIndex2 = selectedLeadPoint_0.ChildLeadPointIndex;
                if (childLeadPointIndex2 == -1)
                {
                    return null;
                }
                selectedLeadPoint2.ChildLeadPoint = cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints[childLeadPointIndex2].Clone() as CutEdgeNotCutEdgeLeadPoint;
                result = Method6(selectedLeadPoint2, updateLeadPointInput);
            }
            else if (leadPoint is AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint)
            {
                int childLeadPointIndex3 = selectedLeadPoint_0.ChildLeadPointIndex;
                if (childLeadPointIndex3 == -1)
                {
                    return null;
                }
                selectedLeadPoint2.ChildLeadPoint = autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints[childLeadPointIndex3].Clone() as AutoOrderedCommonCutLeadPoint;
                result = Method7(selectedLeadPoint2, updateLeadPointInput, camCanvas);
            }
            else if (leadPoint is BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint)
            {
                int childLeadPointIndex4 = selectedLeadPoint_0.ChildLeadPointIndex;
                if (childLeadPointIndex4 == -1)
                {
                    return null;
                }
                selectedLeadPoint2.ChildLeadPoint = bevelCloseShapeLeadPoint.BevelLeadPoints[childLeadPointIndex4].Clone() as BevelLeadPoint;
                IDrawObject targetShape5 = (!bool_3) ? leadPoint.RequireCamShape().CAMShapeParam.RequireClosedShapeOuterLayer() : leadPoint.RequireOriginalDrawObject();
                updateLeadPointInput.TargetShape = targetShape5;
                result = Method8(selectedLeadPoint2, updateLeadPointInput, bool_3);
            }
            else if (leadPoint is LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint)
            {
                int childLeadPointIndex5 = selectedLeadPoint_0.ChildLeadPointIndex;
                if (childLeadPointIndex5 == -1)
                {
                    return null;
                }
                selectedLeadPoint2.ChildLeadPoint = lastCutCloseShapeLeadPoint.LastCutEdgeLeadPoints[childLeadPointIndex5].Clone() as LastCutEdgeLeadPoint;
                selectedLeadPoint2.OriginalChildLeadPoint = lastCutCloseShapeLeadPoint.LastCutEdgeLeadPoints[childLeadPointIndex5];
                IDrawObject targetShape6 = (!bool_3) ? leadPoint.RequireCamShape().CAMShapeParam.RequireClosedShapeOuterLayer() : leadPoint.RequireOriginalDrawObject();
                updateLeadPointInput.TargetShape = targetShape6;
                result = Method9(selectedLeadPoint2, updateLeadPointInput);
            }
            return result;
        }

        private static LeadPoint? Method4(SelectedLeadPoint selectedLeadPoint, UpdateLeadPointInput updateLeadPointInput, double num, bool bool_3)
        {
            return selectedLeadPoint == null
                ? null
                : selectedLeadPoint.LeadPoint is not CloseShapeLeadPoint
                ? null
                : LeadPointFactory.ReverseCloseShapeLead(updateLeadPointInput, num, bool_3);
        }

        private static MicroJointCloseShapeLeadPoint? Method5(SelectedLeadPoint? selectedLeadPoint, UpdateLeadPointInput updateLeadPointInput)
        {
            if (selectedLeadPoint == null)
            {
                return null;
            }
            if (selectedLeadPoint.LeadPoint is not MicroJointCloseShapeLeadPoint microJointCloseShapeLeadPoint)
            {
                return null;
            }
            int childLeadPointIndex = selectedLeadPoint.ChildLeadPointIndex;
            LeadPoint childLeadPoint = selectedLeadPoint.ChildLeadPoint ?? throw new LeadPointFailedException();
            CloseShapeTool closeShapeTool = ShapeHelper.CloneCloseShapeWithSameId(updateLeadPointInput.TargetShape as CloseShapeTool)
                ?? throw new LeadPointFailedException();
            updateLeadPointInput.OldLeadPoint = childLeadPoint;
            updateLeadPointInput.LeadObjectCuttingDirection = childLeadPoint.LeadCuttingDirection;
            List<IDrawObject> list_ = ShapeHelper.ConvertArcToCurve(childLeadPoint.DrawObjects.CloneWithSameId());
            CloseShapeTool targetShape = CloseShapeTool.CreateCloseShapeFromShapes(list_)
                ?? throw new LeadPointFailedException();
            targetShape.IsOuterShape = closeShapeTool.IsOuterShape;
            updateLeadPointInput.TargetShape = targetShape;
            if (LeadPointFactory.RecreateMicroJointLead(updateLeadPointInput, closeShapeTool) is MicroJointLeadPoint item)
            {
                microJointCloseShapeLeadPoint.MicroJointLeadPoints.RemoveAt(childLeadPointIndex);
                microJointCloseShapeLeadPoint.MicroJointLeadPoints.Insert(childLeadPointIndex, item);
                microJointCloseShapeLeadPoint.LeadInPoint = microJointCloseShapeLeadPoint.MicroJointLeadPoints.First().LeadInPoint;
                microJointCloseShapeLeadPoint.LiPointOnShape = microJointCloseShapeLeadPoint.MicroJointLeadPoints.First().LiPointOnShape;
                microJointCloseShapeLeadPoint.LeadOutPoint = microJointCloseShapeLeadPoint.MicroJointLeadPoints.Last().LeadOutPoint;
                microJointCloseShapeLeadPoint.LoPointOnShape = microJointCloseShapeLeadPoint.MicroJointLeadPoints.Last().LoPointOnShape;
                return microJointCloseShapeLeadPoint;
            }
            return null;
        }

        private static CutEdgeNotCutEdgeCloseShapeLeadPoint? Method6(SelectedLeadPoint? selectedLeadPoint, UpdateLeadPointInput updateLeadPointInput)
        {
            if (selectedLeadPoint == null)
            {
                return null;
            }
            if (selectedLeadPoint.LeadPoint is not CutEdgeNotCutEdgeCloseShapeLeadPoint)
            {
                return null;
            }
            CutEdgeNotCutEdgeCloseShapeLeadPoint cutEdgeNotCutEdgeCloseShapeLeadPoint = selectedLeadPoint.LeadPoint as CutEdgeNotCutEdgeCloseShapeLeadPoint ?? throw new LeadPointFailedException();
            int childLeadPointIndex = selectedLeadPoint.ChildLeadPointIndex;
            LeadPoint childLeadPoint = selectedLeadPoint.ChildLeadPoint ?? throw new LeadPointFailedException();
            CloseShapeTool closeShapeTool = ShapeHelper.CloneCloseShapeWithSameId(cutEdgeNotCutEdgeCloseShapeLeadPoint.OriginalSideCloseShape, bool0: true) ?? throw new UnreachableException("OriginalSideCloseShape has no value.");
            bool flag = MicroJointHelper.HasMicroJoint(closeShapeTool);
            bool hasCommonCut = CommonCutHelper.HasCommonCut(closeShapeTool);
            List<IDrawObject> list = [];
            list = (!hasCommonCut) ? childLeadPoint.DrawObjects.CloneWithSameId() : childLeadPoint.OriginalDrawObject is CloseShapeTool originalCloseShape
                ? originalCloseShape.CloseShapeParam.DrawingObjects.CloneWithSameId()
                : throw new LeadPointFailedException();
            if (childLeadPoint.DrawObjects.Any(drawObject => drawObject.ObjectType == CommonEnums.EShape.Arc))
            {
                list = ShapeHelper.ConvertArcToCurve(list);
            }
            CloseShapeTool closeShape = CloseShapeTool.CreateCloseShapeFromShapes(list)
                ?? throw new LeadPointFailedException();
            closeShape.IsOuterShape = closeShapeTool.IsOuterShape;
            closeShape.OperationMode = new OperationInfo(closeShapeTool.OperationMode.Mode);
            NewLeadPointInput newLeadPointInput = new(closeShape, updateLeadPointInput.TargetCamShape, updateLeadPointInput.NestedShapesOrEmpty, updateLeadPointInput.Validity, updateLeadPointInput.WarnIntersectionAction, updateLeadPointInput.Configuration)
            {
                LeadObjectCuttingDirection = childLeadPoint.LeadCuttingDirection,
                OriginalSideCloseShape = cutEdgeNotCutEdgeCloseShapeLeadPoint.OriginalSideCloseShape
            };
            NewLeadPointInput newLeadPointInput_ = newLeadPointInput;
            if (LeadPointFactory.CreateCutEdgeNotCutEdgeLeadFrom(newLeadPointInput_, childLeadPoint, flag, hasCommonCut) is CutEdgeNotCutEdgeLeadPoint cutEdgeNotCutEdgeLeadPoint)
            {
                cutEdgeNotCutEdgeLeadPoint.SetLeadObject();
                cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints.RemoveAt(childLeadPointIndex);
                cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints.Insert(childLeadPointIndex, cutEdgeNotCutEdgeLeadPoint);
                if (!hasCommonCut)
                {
                    LeadPoint leadPoint_ = cutEdgeNotCutEdgeLeadPoint;
                    if (!CutEdgeNotCutEdgeCloseShapeLeadPoint.IsValidLeadPoints(cutEdgeNotCutEdgeLeadPoint.OriginalSideCloseShape, ref leadPoint_, leadPoint_.IsOuterLead ? (!leadPoint_.IsOuterLead) : leadPoint_.IsOuterLead))
                    {
                        LeadHelper.SetLeadDistortionWarning(mLeadWillDistortShapes: true);
                    }
                }
                cutEdgeNotCutEdgeCloseShapeLeadPoint.LeadInPoint = cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints.First().LeadInPoint;
                cutEdgeNotCutEdgeCloseShapeLeadPoint.LiPointOnShape = cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints.First().LiPointOnShape;
                cutEdgeNotCutEdgeCloseShapeLeadPoint.LeadOutPoint = cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints.Last().LeadOutPoint;
                cutEdgeNotCutEdgeCloseShapeLeadPoint.LoPointOnShape = cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints.Last().LoPointOnShape;
                cutEdgeNotCutEdgeCloseShapeLeadPoint.LiloPointOnShape = cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints.Last().LiloPointOnShape;
                return cutEdgeNotCutEdgeCloseShapeLeadPoint;
            }
            return null;
        }

        private static AutoOrderedCommonCutCloseShapeLeadPoint? Method7(SelectedLeadPoint? selectedLeadPoint, UpdateLeadPointInput updateLeadPointInput, CamCanvas camCanvas)
        {
            if (selectedLeadPoint == null)
            {
                return null;
            }
            AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint = selectedLeadPoint.LeadPoint as AutoOrderedCommonCutCloseShapeLeadPoint ?? throw new LeadPointFailedException();
            int childLeadPointIndex = selectedLeadPoint.ChildLeadPointIndex;
            AutoOrderedCommonCutLeadPoint autoOrderedCommonCutLeadPoint = selectedLeadPoint.ChildLeadPoint as AutoOrderedCommonCutLeadPoint ?? throw new LeadPointFailedException();
            CloseShapeTool closeShapeTool = autoOrderedCommonCutLeadPoint.RequireOriginalDrawObject().CloneDrawingObjectWithSameId() as CloseShapeTool ?? throw new LeadPointFailedException();
            closeShapeTool.OperationMode = autoOrderedCommonCutLeadPoint.RequireOriginalDrawObject().OperationMode.Mode == CommonEnums.EOperationMode.CommonCutConsider
                ? new OperationInfo(autoOrderedCommonCutLeadPoint.RequireOriginalDrawObject().OperationMode.Mode)
                : new OperationInfo(autoOrderedCommonCutLeadPoint.OperationMode);
            List<CAMShapeTool> currentCamShapes = camCanvas.GetCurrentCamShapes();
            List<CAMShapeTool> source = [.. currentCamShapes.Where(camshapeTool_0 => camshapeTool_0.CommoncutGroupId == updateLeadPointInput.RequireTargetCamShape().CommoncutGroupId)];
            List<CloseShapeTool> source2 = [.. source.Select(camshapeTool_0 => camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer())];
            List<IDrawObject> list_ = [.. source2.SelectMany(closeShape => closeShape.CloseShapeParam.DrawingObjects.Where(drawObject => drawObject.OperationMode.Mode == CommonEnums.EOperationMode.MicroJoint).ToList())];
            NewLeadPointInput newLeadPointInput = new(closeShapeTool, updateLeadPointInput.TargetCamShape, updateLeadPointInput.NestedShapesOrEmpty, updateLeadPointInput.Validity, updateLeadPointInput.WarnIntersectionAction, updateLeadPointInput.Configuration)
            {
                LeadObjectCuttingDirection = autoOrderedCommonCutLeadPoint.LeadCuttingDirection,
                OriginalSideCloseShape = autoOrderedCommonCutLeadPoint.OriginalSideCloseShape
            };
            if (LeadPointFactory.CreateAutoOrderedCommonCutLeadFrom(newLeadPointInput, autoOrderedCommonCutLeadPoint, autoOrderedCommonCutCloseShapeLeadPoint.IsSliceCut, autoOrderedCommonCutCloseShapeLeadPoint, autoOrderedCommonCutLeadPoint.RequireOriginalDrawObject(), list_) is AutoOrderedCommonCutLeadPoint autoOrderedCommonCutLeadPoint2)
            {
                autoOrderedCommonCutLeadPoint2.SetLeadObject();
                autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints.RemoveAt(childLeadPointIndex);
                autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints.Insert(childLeadPointIndex, autoOrderedCommonCutLeadPoint2);
                autoOrderedCommonCutCloseShapeLeadPoint.LeadInPoint = autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints.First().LeadInPoint;
                autoOrderedCommonCutCloseShapeLeadPoint.LiPointOnShape = autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints.First().LiPointOnShape;
                autoOrderedCommonCutCloseShapeLeadPoint.LeadOutPoint = autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints.Last().LeadOutPoint;
                autoOrderedCommonCutCloseShapeLeadPoint.LoPointOnShape = autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints.Last().LoPointOnShape;
                autoOrderedCommonCutCloseShapeLeadPoint.SetLeadObject();
                return autoOrderedCommonCutCloseShapeLeadPoint;
            }
            return null;
        }

        private static BevelCloseShapeLeadPoint? Method8(SelectedLeadPoint? selectedLeadPoint, UpdateLeadPointInput otherUpdateLeadPointInput, bool bool_3)
        {
            if (selectedLeadPoint == null)
            {
                return null;
            }
            if (selectedLeadPoint.LeadPoint is not BevelCloseShapeLeadPoint)
            {
                return null;
            }
            BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint = selectedLeadPoint.LeadPoint as BevelCloseShapeLeadPoint ?? throw new LeadPointFailedException();
            int childLeadPointIndex = selectedLeadPoint.ChildLeadPointIndex;
            BevelLeadPoint bevelLeadPoint = selectedLeadPoint.ChildLeadPoint as BevelLeadPoint ?? throw new LeadPointFailedException();
            CloseShapeTool idrawObject_ = otherUpdateLeadPointInput.RequireTargetCloseShape();
            if (!bool_3)
            {
                if (bevelLeadPoint.Type == BevelCuttingType.Bottom)
                {
                    idrawObject_ = otherUpdateLeadPointInput.RequireTargetCamShape().CAMShapeParam.RequireClosedShapeOuterLayer().BottomBevelCloseShape
                        ?? throw new LeadPointFailedException();
                }
                else if (bevelLeadPoint.Type == BevelCuttingType.Top)
                {
                    idrawObject_ = otherUpdateLeadPointInput.RequireTargetCamShape().CAMShapeParam.RequireClosedShapeOuterLayer().TopBevelCloseShape
                        ?? throw new LeadPointFailedException();
                }
            }
            UpdateLeadPointInput updateLeadPointInput = new(idrawObject_, otherUpdateLeadPointInput.TargetCamShape, otherUpdateLeadPointInput.NestedShapesOrEmpty, otherUpdateLeadPointInput.Validity, otherUpdateLeadPointInput.WarnIntersectionAction, bevelLeadPoint, UnitPoint.Null, otherUpdateLeadPointInput.Configuration)
            {
                BevelType = bevelLeadPoint.Type,
                OriginalSideCloseShape = bevelLeadPoint.OriginalSideCloseShape,
                LeadObjectCuttingDirection = bevelLeadPoint.LeadCuttingDirection
            };
            otherUpdateLeadPointInput = updateLeadPointInput;
            bool flag;
            if (!(flag = BevelShapeHelper.IsBevelAppliedOnEdges(bevelLeadPoint.OriginalSideCloseShape)))
            {
                flag = BevelShapeHelper.IsBevelExistOnEdgesOnly(otherUpdateLeadPointInput.OriginalSideCloseShape, otherUpdateLeadPointInput.BevelType);
            }
            if (BevelShapeHelper.CanBevelEdgesMakeCloseShapeBasedOnObjectsConnection(otherUpdateLeadPointInput.OriginalSideCloseShape, otherUpdateLeadPointInput.BevelType))
            {
                flag = false;
            }
            if (LeadPointFactory.ReverseBevelLead(otherUpdateLeadPointInput, bevelLeadPoint.RequireOriginalDrawObject(), flag, bool_1: false) is BevelLeadPoint bevelLeadPoint2)
            {
                bevelLeadPoint2.SetLeadObject();
                bevelCloseShapeLeadPoint.BevelLeadPoints.RemoveAt(childLeadPointIndex);
                bevelCloseShapeLeadPoint.BevelLeadPoints.Insert(childLeadPointIndex, bevelLeadPoint2);
                bevelCloseShapeLeadPoint.LeadInPoint = bevelCloseShapeLeadPoint.BevelLeadPoints.First().LeadInPoint;
                bevelCloseShapeLeadPoint.LiPointOnShape = bevelCloseShapeLeadPoint.BevelLeadPoints.First().LiPointOnShape;
                bevelCloseShapeLeadPoint.LeadOutPoint = bevelCloseShapeLeadPoint.BevelLeadPoints.Last().LeadOutPoint;
                bevelCloseShapeLeadPoint.LoPointOnShape = bevelCloseShapeLeadPoint.BevelLeadPoints.Last().LoPointOnShape;
                bevelCloseShapeLeadPoint.LiloPointOnShape = bevelCloseShapeLeadPoint.BevelLeadPoints.Last().LiloPointOnShape;
                bevelCloseShapeLeadPoint.SetLeadObject();
                return bevelCloseShapeLeadPoint;
            }
            return null;
        }

        private static LastCutCloseShapeLeadPoint? Method9(SelectedLeadPoint? selectedLeadPoint, UpdateLeadPointInput updateLeadPointInput)
        {
            if (selectedLeadPoint == null)
            {
                return null;
            }
            if (selectedLeadPoint.LeadPoint is not LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint
                || selectedLeadPoint.ChildLeadPoint is not LastCutEdgeLeadPoint lastCutEdgeLeadPoint)
            {
                return null;
            }
            int childLeadPointIndex = selectedLeadPoint.ChildLeadPointIndex;
            CloseShapeTool? closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(lastCutEdgeLeadPoint.DrawObjects, bool0: true);
            if (closeShapeTool == null)
            {
                return null;
            }
            if (selectedLeadPoint.OriginalChildLeadPoint is not LastCutEdgeLeadPoint originalChildLeadPoint)
            {
                return null;
            }
            CloseShapeTool? originalTargetCloseShape = originalChildLeadPoint.OriginalTargetCloseShape;
            if (originalTargetCloseShape != null)
            {
                closeShapeTool.FamilyId = originalTargetCloseShape.FamilyId;
            }
            CloseShapeTool originalSideCloseShape = lastCutEdgeLeadPoint.RequireOriginalSideCloseShape();
            closeShapeTool.IsOuterShape = originalSideCloseShape.IsOuterShape;
            NewLeadPointInput newLeadPointInput = new(closeShapeTool, updateLeadPointInput.TargetCamShape, updateLeadPointInput.NestedShapesOrEmpty, updateLeadPointInput.Validity, updateLeadPointInput.WarnIntersectionAction, updateLeadPointInput.Configuration)
            {
                ForceChangeCuttingDirection = true,
                OriginalSideCloseShape = lastCutEdgeLeadPoint.OriginalSideCloseShape,
                BevelType = updateLeadPointInput.BevelType
            };
            bool flag = false;
            bool flag2 = false;
            _ = MicroJointHelper.HasMicroJoint(originalSideCloseShape);
            bool isBevelAppliedOnEdges;
            if (!(isBevelAppliedOnEdges = BevelShapeHelper.IsBevelAppliedOnEdges(originalSideCloseShape)))
            {
                isBevelAppliedOnEdges = BevelShapeHelper.IsBevelExistOnEdgesOnly(originalSideCloseShape, BevelCuttingType.Top);
            }
            if (isBevelAppliedOnEdges && originalSideCloseShape.IsOuterShape)
            {
                flag = LeadPoint.HasSideAndBevelTransition(originalSideCloseShape);
            }
            if (isBevelAppliedOnEdges && !flag)
            {
                flag2 = true;
            }

            if (LeadPointFactory.CreateLastCutEdgeLeadFrom(newLeadPointInput, closeShapeTool, lastCutEdgeLeadPoint, flag2) is LastCutEdgeLeadPoint lastCutEdgeLeadPoint3)
            {
                lastCutEdgeLeadPoint3.SetLeadObject();
                lastCutCloseShapeLeadPoint.LastCutEdgeLeadPoints.RemoveAt(childLeadPointIndex);
                lastCutCloseShapeLeadPoint.LastCutEdgeLeadPoints.Insert(childLeadPointIndex, lastCutEdgeLeadPoint3);
                lastCutCloseShapeLeadPoint.LeadInPoint = lastCutCloseShapeLeadPoint.LastCutEdgeLeadPoints.First().LeadInPoint;
                lastCutCloseShapeLeadPoint.LiPointOnShape = lastCutCloseShapeLeadPoint.LastCutEdgeLeadPoints.First().LiPointOnShape;
                lastCutCloseShapeLeadPoint.LeadOutPoint = lastCutCloseShapeLeadPoint.LastCutEdgeLeadPoints.Last().LeadOutPoint;
                lastCutCloseShapeLeadPoint.LoPointOnShape = lastCutCloseShapeLeadPoint.LastCutEdgeLeadPoints.Last().LoPointOnShape;
                lastCutCloseShapeLeadPoint.LiloPointOnShape = lastCutCloseShapeLeadPoint.LastCutEdgeLeadPoints.Last().LiloPointOnShape;
                lastCutCloseShapeLeadPoint.SetLeadObject();
                return lastCutCloseShapeLeadPoint;
            }
            return null;
        }

        public static bool ModifyInnerLeadPoints(CamCanvas wpfcamCanvas0, IReadOnlyList<CloseShapeTool>? closeShapes, UpdateLeadPointInput updateLeadPointInput0, SelectedLeadPoint selectedLeadPoint0, bool bool3)
        {
            int num = -1;
            bool result = false;
            ArgumentNullException.ThrowIfNull(wpfcamCanvas0);
            ToolPath toolPath = wpfcamCanvas0.ToolPath;
            if (closeShapes == null)
            {
                return true;
            }
            if (closeShapes.Count == 0)
            {
                return result;
            }
            ArgumentNullException.ThrowIfNull(selectedLeadPoint0);
            foreach (CloseShapeTool item in closeShapes)
            {
                LeadPoint? otherLeadPoint = item.LeadPoint;
                if (otherLeadPoint == null)
                {
                    continue;
                }
                num = toolPath.IndexOf(otherLeadPoint);
                if (!num.Equals(-1))
                {
                    LeadPoint leadPoint = otherLeadPoint.Clone() as LeadPoint ?? throw new LeadPointFailedException();
                    if (otherLeadPoint.OriginalDrawObject is not CloseShapeTool)
                    {
                        continue;
                    }
                    ArgumentNullException.ThrowIfNull(updateLeadPointInput0);
                    updateLeadPointInput0.OldLeadPoint = leadPoint;
                    updateLeadPointInput0.TargetCamShape = otherLeadPoint.CamShape;
                    updateLeadPointInput0.NestedShapes = [.. from camshapeTool_0 in wpfcamCanvas0.GetCurrentCamShapes()
                                                           where camshapeTool_0.UniqueID != otherLeadPoint.RequireCamShape().UniqueID
                                                           select camshapeTool_0];
                    updateLeadPointInput0.TargetShape = null;
                    updateLeadPointInput0.LeadObjectCuttingDirection = leadPoint.LeadCuttingDirection;
                    LeadPoint? thirdLeadPoint = Method3(wpfcamCanvas0, num, leadPoint, selectedLeadPoint0, updateLeadPointInput0, bool3);
                    if (thirdLeadPoint == null || !LeadHelper.AreLeadPointsInsideSheet(thirdLeadPoint))
                    {
                        continue;
                    }
                    toolPath[num] = thirdLeadPoint;
                }
                result = true;
            }
            return result;
        }

        private static bool Method10(CamCanvas camCanvas, SelectedLeadPoint selectedLeadPoint, UpdateLeadPointInput updateLeadPointInput, bool bool_3)
        {
            bool flag = false;
            ToolPath toolPath = camCanvas.ToolPath;
            CAMShapeTool camShape = selectedLeadPoint.OriginalLeadPoint.RequireCamShape();
            CloseShapeTool closeShapeTool = selectedLeadPoint.OriginalLeadPoint.RequireOriginalDrawObject() as CloseShapeTool ?? throw new LeadPointFailedException();
            bool bool_4 = !closeShapeTool.IsOuterShape;
            List<CloseShapeTool>? list_ = ShapeHelper.GetOtherInnerContours(camShape, closeShapeTool, selectedLeadPoint.Type);
            flag = ModifyInnerLeadPoints(camCanvas, list_, updateLeadPointInput, selectedLeadPoint, bool_4);
            int num = -1;
            num = -1;
            _ = new Dictionary<CAMShapeTool, string>();
            try
            {
                foreach (LeadPoint otherLeadPoint in toolPath.ToList())
                {
                    if (ReferenceEquals(otherLeadPoint, selectedLeadPoint) || !Smethod0(selectedLeadPoint, otherLeadPoint, bool_3))
                    {
                        continue;
                    }
                    num = toolPath.IndexOf(otherLeadPoint);
                    if (!num.Equals(-1))
                    {
                        LeadPoint leadPoint = otherLeadPoint.Clone() as LeadPoint ?? throw new LeadPointFailedException();
                        if (otherLeadPoint.OriginalDrawObject is not CloseShapeTool closeShape)
                        {
                            continue;
                        }
                        updateLeadPointInput.OldLeadPoint = leadPoint;
                        updateLeadPointInput.TargetCamShape = leadPoint.CamShape;
                        updateLeadPointInput.NestedShapes = [.. from camshapeTool_0 in camCanvas.GetCurrentCamShapes()
                                                               where camshapeTool_0.UniqueID != otherLeadPoint.RequireCamShape().UniqueID
                                                               select camshapeTool_0];
                        updateLeadPointInput.TargetShape = null;
                        updateLeadPointInput.LeadObjectCuttingDirection = leadPoint.LeadCuttingDirection;
                        LeadPoint? thirdLeadPoint = Method3(camCanvas, num, leadPoint, selectedLeadPoint, updateLeadPointInput, bool_4);
                        if (thirdLeadPoint == null || !LeadHelper.AreLeadPointsInsideSheet(thirdLeadPoint))
                        {
                            continue;
                        }
                        toolPath[num] = thirdLeadPoint;
                        List<CloseShapeTool>? otherInnerContours = ShapeHelper.GetOtherInnerContours(leadPoint.RequireCamShape(), closeShape, selectedLeadPoint.Type);
                        flag = ModifyInnerLeadPoints(camCanvas, otherInnerContours, updateLeadPointInput, selectedLeadPoint, bool_4);
                        ShapeHelper.ResetRotationAngles(otherInnerContours);
                    }
                    flag = true;
                }
            }
            catch (Exception exception_) when (ErrorPolicy.IsRecoverable(exception_))
            {
                ExceptionHelper.LogError("Error occured while modifying leadpoint index-> " + num, exception_);
            }
            return flag;
        }

        private static bool Smethod0(SelectedLeadPoint selectedLeadPoint, LeadPoint? leadPoint, bool bool_3)
        {
            if (leadPoint == null)
            {
                return false;
            }
            if (leadPoint is OriginLeadPoint)
            {
                return false;
            }
            if (leadPoint is RemnantLeadPoint)
            {
                return false;
            }
            if (selectedLeadPoint.Type != leadPoint.Type)
            {
                return false;
            }
            if (LeadHelper.GetLeadPointType(selectedLeadPoint.OriginalLeadPoint) != LeadHelper.GetLeadPointType(leadPoint))
            {
                return false;
            }
            CAMShapeTool camShape = selectedLeadPoint.OriginalLeadPoint.RequireCamShape();
            CloseShapeTool closeShapeTool = selectedLeadPoint.OriginalLeadPoint.OriginalDrawObject as CloseShapeTool ?? throw new LeadPointFailedException();
            if (camShape == leadPoint.CamShape)
            {
                return false;
            }
            if (bool_3)
            {
                double double_ = leadPoint.RequireCamShape().RotationAngle % 360.0;
                double double_2 = camShape.RotationAngle % 360.0;
                if (!double_.EqualsInPrecision(double_2, 1.0))
                {
                    return false;
                }
            }
            CloseShapeTool closeShape = leadPoint.OriginalDrawObject as CloseShapeTool ?? throw new LeadPointFailedException();
            return closeShape.FamilyId == closeShapeTool.FamilyId;
        }

        private static LeadPoint? Method11(SelectedLeadPoint selectedLeadPoint, UpdateLeadPointInput updateLeadPointInput)
        {
            return selectedLeadPoint == null
                ? null
                : selectedLeadPoint.LeadPoint is not RemnantLeadPoint ? null : LeadPointFactory.RecreateRemnantLead(updateLeadPointInput);
        }
    }
}
