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
            if (canvas is not CamCanvas camCanvas)
            {
                return;
            }

            try
            {
                RemnantTool? remnantTool = null;
                ShapeFinder.ShapeHit? hit = ShapeFinder.FindBorderHit(camCanvas, unitPoint);
                if (hit == null)
                {
                    remnantTool = RemnantHelper.FindRemnantAt(camCanvas, unitPoint);
                    if (remnantTool == null)
                    {
                        return;
                    }
                }
                if (hit != null)
                {
                    IDrawObject drawObject = hit.IDrawObject_0;
                    CAMShapeTool camShape = hit.CAMShapeTool_0;
                    bool isInner = hit.Boolean_0;
                    SelectedLeadPoint? selectedLeadPoint = LeadSelectionHelper.GetLeadPointBasedOnLeadDrawingObjects(camCanvas, unitPoint);
                    selectedLeadPoint ??= LeadSelectionHelper.FindLeadPointBasedOnLeadPointOnly(camCanvas, camCanvas.ToolPath, unitPoint);
                    if (selectedLeadPoint == null || selectedLeadPoint.OriginalLeadPoint == null)
                    {
                        await CurrentCanvas.ShowCommandMessage(CommonFunction.GetUIMessage("SHAPE_HAS_NO_LEAD"), CommonFunction.GetUIMessage("GENERATE_TOOLPATH"), MessageBoxIcon.Error).ConfigureAwait(true);
                        CurrentCanvas.SetCommand(new NoneCommand());
                        return;
                    }

                    LeadHelper.SetLeadDistortionWarning(mLeadWillDistortShapes: false, bool_3: true);
                    LeadHelper.InitializeLeadValidationParameters(camCanvas);
                    await ChangeCuttingDirection(selectedLeadPoint, drawObject, camShape, camCanvas, isInner, unitPoint, hit.BevelCuttingType_0).ConfigureAwait(true);
                }
                else if (remnantTool != null)
                {
                    SelectedLeadPoint? remnantLead = LeadSelectionHelper.GetLeadPointBasedOnLeadDrawingObjects(camCanvas, unitPoint);
                    if (remnantLead == null)
                    {
                        await CurrentCanvas.ShowCommandMessage(CommonFunction.GetUIMessage("SHAPE_HAS_NO_LEAD"), CommonFunction.GetUIMessage("GENERATE_TOOLPATH"), MessageBoxIcon.Error).ConfigureAwait(true);
                        CurrentCanvas.SetCommand(new NoneCommand());
                        return;
                    }

                    LeadHelper.SetLeadDistortionWarning(mLeadWillDistortShapes: false, bool_3: true);
                    LeadHelper.InitializeLeadValidationParameters(camCanvas);
                    ToggleRemnantLead(remnantLead, remnantTool, camCanvas, unitPoint);
                }
            }
            catch (Exception exception) when (ErrorPolicy.IsRecoverable(exception))
            {
                CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.OperationFailed;
                ExceptionHelper.LogError(exception);
            }
            CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step2;
        }

        private static void ToggleRemnantLead(SelectedLeadPoint selectedLeadPoint, IDrawObject? drawObject, CamCanvas camCanvas, UnitPoint unitPoint)
        {
            if (drawObject == null)
            {
                return;
            }
            CommonEnums.ERotationDirection manualCuttingDirection = selectedLeadPoint.OriginalLeadPoint.LeadCuttingDirection.ManualCuttingDirection;
            Configuration configurationSettings = camCanvas.ConfigurationSettings;
            ToolPath toolPath = camCanvas.ToolPath;
            double hitWidth = camCanvas.CoOrdinateSys.GetHitWidth();
            if (hitWidth > 3.0)
            {
                hitWidth = 3.0;
            }
            int index = -1;
            LeadPointValidityInput validity = new(bool0: true);
            UpdateLeadPointInput updateLeadPointInput = new(drawObject, null, null, validity, LeadHelper.WarnLeadIntersectsWithNestedShapes, selectedLeadPoint.LeadPoint, unitPoint, configurationSettings)
            {
                ForceChangeCuttingDirection = true,
                ManualCuttingDirection = manualCuttingDirection,
                BevelType = selectedLeadPoint.Type,
                LeadObjectCuttingDirection = selectedLeadPoint.LeadPoint.LeadCuttingDirection
            };
            UpdateLeadPointInput input = updateLeadPointInput;
            LeadPoint? leadPoint = null;
            if (selectedLeadPoint.OriginalLeadPoint is RemnantLeadPoint)
            {
                index = selectedLeadPoint.LeadPointIndex;
                leadPoint = RecreateRemnantLead(selectedLeadPoint, input);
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
            string message = string.Empty;
            string title = string.Empty;
            switch (CurrentCommandStatusExtended)
            {
                case CommandEnums.CommandStatusExtended.OperationFailed:
                    message = CurrentCanvas.GetStatusBarMessage("OPERATION_FAILED");
                    break;
                case CommandEnums.CommandStatusExtended.Step1:
                    message = CurrentCanvas.GetStatusBarMessage("SELECT_EDGE_FOR_CUTTING_DIRECTION");
                    break;
                case CommandEnums.CommandStatusExtended.Step2:
                    message = "Completed";
                    break;
                case CommandEnums.CommandStatusExtended.None:
                case CommandEnums.CommandStatusExtended.Select:
                case CommandEnums.CommandStatusExtended.EditProperty:
                case CommandEnums.CommandStatusExtended.Step3:
                case CommandEnums.CommandStatusExtended.Step4:
                default:
                    break;
            }
            CurrentCanvas.SetStatusBarMessage(title, message);
        }

        internal async Task ChangeCuttingDirection(SelectedLeadPoint selectedLeadPoint, IDrawObject drawObject, CAMShapeTool camShape, CamCanvas camCanvas, bool isInner, UnitPoint unitPoint, BevelCuttingType bevelType, ToolPath? targetToolPath = null)
        {
            try
            {
                if (camShape == null || drawObject == null)
                {
                    return;
                }
                CommonEnums.ERotationDirection manualCuttingDirection = selectedLeadPoint.OriginalLeadPoint.LeadCuttingDirection.ManualCuttingDirection;
                Configuration configurationSettings = camCanvas.ConfigurationSettings;
                ToolPath toolPath = targetToolPath ?? camCanvas.ToolPath;
                double hitWidth = camCanvas.CoOrdinateSys.GetHitWidth();
                if (hitWidth > 3.0)
                {
                    hitWidth = 3.0;
                }
                int index = -1;
                LeadPointValidityInput validity = new(bool0: true);
                List<CAMShapeTool> otherShapes = [.. from shape in camCanvas.GetCurrentCamShapes()
                                            where shape.UniqueID != camShape.UniqueID
                                            select shape];
                UpdateLeadPointInput updateLeadPointInput = new(drawObject, camShape, otherShapes, validity, LeadHelper.WarnLeadIntersectsWithNestedShapes, selectedLeadPoint.LeadPoint, unitPoint, configurationSettings)
                {
                    ForceChangeCuttingDirection = true,
                    ManualCuttingDirection = manualCuttingDirection,
                    BevelType = selectedLeadPoint.Type,
                    LeadObjectCuttingDirection = selectedLeadPoint.LeadPoint.LeadCuttingDirection
                };
                UpdateLeadPointInput input = updateLeadPointInput;
                LeadPoint? leadPoint = null;
                if (selectedLeadPoint.OriginalLeadPoint is CloseShapeLeadPoint)
                {
                    index = selectedLeadPoint.LeadPointIndex;
                    leadPoint = ReverseCloseShape(selectedLeadPoint, input, hitWidth, isInner);
                }
                else if (selectedLeadPoint.OriginalLeadPoint is MicroJointCloseShapeLeadPoint)
                {
                    index = selectedLeadPoint.LeadPointIndex;
                    leadPoint = ReverseMicroJoint(selectedLeadPoint, input);
                }
                else if (selectedLeadPoint.OriginalLeadPoint is OpenShapeLeadPoint)
                {
                    index = selectedLeadPoint.LeadPointIndex;
                    leadPoint = LeadPointFactory.ReverseOpenShapeLead(input, isInner);
                }
                else if (selectedLeadPoint.OriginalLeadPoint is MarkingShapeLeadPoint)
                {
                    index = selectedLeadPoint.LeadPointIndex;
                    leadPoint = LeadPointFactory.ReverseMarkingShapeLead(input, isInner);
                }
                else if (selectedLeadPoint.OriginalLeadPoint is CutEdgeNotCutEdgeCloseShapeLeadPoint)
                {
                    index = selectedLeadPoint.LeadPointIndex;
                    leadPoint = ReverseCutEdge(selectedLeadPoint, input);
                }
                else if (selectedLeadPoint.OriginalLeadPoint is AutoOrderedCommonCutCloseShapeLeadPoint)
                {
                    index = selectedLeadPoint.LeadPointIndex;
                    leadPoint = ReverseCommonCut(selectedLeadPoint, input, camCanvas);
                }
                else if (selectedLeadPoint.OriginalLeadPoint is BevelCloseShapeLeadPoint)
                {
                    index = selectedLeadPoint.LeadPointIndex;
                    leadPoint = ReverseBevel(selectedLeadPoint, input, isInner);
                }
                else if (selectedLeadPoint.OriginalLeadPoint is LastCutCloseShapeLeadPoint)
                {
                    index = selectedLeadPoint.LeadPointIndex;
                    input.BevelType = bevelType;
                    leadPoint = ReverseLastCutEdge(selectedLeadPoint, input);
                }
                LeadHelper.ShowLeadDistortionWarning(camCanvas);
                if (input.IsValid != true)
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
                        _ = ApplyToMatchingParts(camCanvas, selectedLeadPoint, input, samePositionOnly: true);
                        break;
                    case CommonEnums.ApplyOperationMode.AllIdenticalParts:
                        toolPath[index] = leadPoint;
                        _ = ApplyToMatchingParts(camCanvas, selectedLeadPoint, input, samePositionOnly: false);
                        break;
                    case CommonEnums.ApplyOperationMode.Cancel:
                    default:
                        break;
                }
                camCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
            }
            catch (Exception exception) when (ErrorPolicy.IsRecoverable(exception))
            {
                await CurrentCanvas.ShowCommandMessage(Localization.LocalizedText.GetRequired("Cam.CuttingDirectionChangeFailed"), Localization.LocalizedText.GetRequired("Common.OperationFailed"), MessageBoxIcon.Error).ConfigureAwait(true);
                ExceptionHelper.LogError(exception);
            }
        }

        private static LeadPoint? ReverseLeadPoint(CamCanvas camCanvas, int leadPointIndex, LeadPoint leadPoint, SelectedLeadPoint source, UpdateLeadPointInput updateLeadPointInput, bool isInner, double hitWidth = 3.0)
        {
            LeadPoint? result = null;
            SelectedLeadPoint initial = new()
            {
                OriginalLeadPoint = leadPoint,
                LeadPoint = leadPoint,
                LeadPointIndex = leadPointIndex,
                ChildLeadPointIndex = (source.OriginalChildLeadPoint != null) ? source.ChildLeadPointIndex : (-1)
            };
            SelectedLeadPoint selection = initial;
            if (leadPoint is CloseShapeLeadPoint)
            {
                IDrawObject targetShape = (!isInner) ? leadPoint.RequireCamShape().CAMShapeParam.RequireClosedShapeOuterLayer() : leadPoint.RequireOriginalDrawObject();
                updateLeadPointInput.TargetShape = targetShape;
                result = ReverseCloseShape(selection, updateLeadPointInput, hitWidth, isInner);
            }
            else if (leadPoint is MicroJointCloseShapeLeadPoint microJointCloseShapeLeadPoint)
            {
                int childLeadPointIndex = source.ChildLeadPointIndex;
                if (childLeadPointIndex == -1)
                {
                    return null;
                }
                IDrawObject targetShape = (!isInner) ? leadPoint.RequireCamShape().CAMShapeParam.RequireClosedShapeOuterLayer() : leadPoint.RequireOriginalDrawObject();
                updateLeadPointInput.TargetShape = targetShape;
                selection.ChildLeadPoint = microJointCloseShapeLeadPoint.MicroJointLeadPoints[childLeadPointIndex].Clone() as MicroJointLeadPoint;
                result = ReverseMicroJoint(selection, updateLeadPointInput);
            }
            else if (leadPoint is OpenShapeLeadPoint)
            {
                IDrawObject targetShape = (!isInner) ? leadPoint.RequireCamShape().CAMShapeParam.RequireClosedShapeOuterLayer() : leadPoint.RequireOriginalDrawObject();
                updateLeadPointInput.TargetShape = targetShape;
                result = LeadPointFactory.ReverseOpenShapeLead(updateLeadPointInput, isInner);
            }
            else if (leadPoint is MarkingShapeLeadPoint)
            {
                IDrawObject targetShape = (!isInner) ? leadPoint.RequireCamShape().CAMShapeParam.RequireClosedShapeOuterLayer() : leadPoint.RequireOriginalDrawObject();
                updateLeadPointInput.TargetShape = targetShape;
                result = LeadPointFactory.ReverseMarkingShapeLead(updateLeadPointInput, isInner);
            }
            else if (leadPoint is CutEdgeNotCutEdgeCloseShapeLeadPoint cutEdgeNotCutEdgeCloseShapeLeadPoint)
            {
                int childLeadPointIndex = source.ChildLeadPointIndex;
                if (childLeadPointIndex == -1)
                {
                    return null;
                }
                selection.ChildLeadPoint = cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints[childLeadPointIndex].Clone() as CutEdgeNotCutEdgeLeadPoint;
                result = ReverseCutEdge(selection, updateLeadPointInput);
            }
            else if (leadPoint is AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint)
            {
                int childLeadPointIndex = source.ChildLeadPointIndex;
                if (childLeadPointIndex == -1)
                {
                    return null;
                }
                selection.ChildLeadPoint = autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints[childLeadPointIndex].Clone() as AutoOrderedCommonCutLeadPoint;
                result = ReverseCommonCut(selection, updateLeadPointInput, camCanvas);
            }
            else if (leadPoint is BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint)
            {
                int childLeadPointIndex = source.ChildLeadPointIndex;
                if (childLeadPointIndex == -1)
                {
                    return null;
                }
                selection.ChildLeadPoint = bevelCloseShapeLeadPoint.BevelLeadPoints[childLeadPointIndex].Clone() as BevelLeadPoint;
                IDrawObject targetShape = (!isInner) ? leadPoint.RequireCamShape().CAMShapeParam.RequireClosedShapeOuterLayer() : leadPoint.RequireOriginalDrawObject();
                updateLeadPointInput.TargetShape = targetShape;
                result = ReverseBevel(selection, updateLeadPointInput, isInner);
            }
            else if (leadPoint is LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint)
            {
                int childLeadPointIndex = source.ChildLeadPointIndex;
                if (childLeadPointIndex == -1)
                {
                    return null;
                }
                selection.ChildLeadPoint = lastCutCloseShapeLeadPoint.LastCutEdgeLeadPoints[childLeadPointIndex].Clone() as LastCutEdgeLeadPoint;
                selection.OriginalChildLeadPoint = lastCutCloseShapeLeadPoint.LastCutEdgeLeadPoints[childLeadPointIndex];
                IDrawObject targetShape = (!isInner) ? leadPoint.RequireCamShape().CAMShapeParam.RequireClosedShapeOuterLayer() : leadPoint.RequireOriginalDrawObject();
                updateLeadPointInput.TargetShape = targetShape;
                result = ReverseLastCutEdge(selection, updateLeadPointInput);
            }
            return result;
        }

        private static LeadPoint? ReverseCloseShape(SelectedLeadPoint selectedLeadPoint, UpdateLeadPointInput updateLeadPointInput, double hitWidth, bool isInner)
        {
            return selectedLeadPoint == null
                ? null
                : selectedLeadPoint.LeadPoint is not CloseShapeLeadPoint
                ? null
                : LeadPointFactory.ReverseCloseShapeLead(updateLeadPointInput, hitWidth, isInner);
        }

        private static MicroJointCloseShapeLeadPoint? ReverseMicroJoint(SelectedLeadPoint? selectedLeadPoint, UpdateLeadPointInput updateLeadPointInput)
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
            List<IDrawObject> curves = ShapeHelper.ConvertArcToCurve(childLeadPoint.DrawObjects.CloneWithSameId());
            CloseShapeTool targetShape = CloseShapeTool.CreateCloseShapeFromShapes(curves)
                ?? throw new LeadPointFailedException();
            targetShape.IsOuterShape = closeShapeTool.IsOuterShape;
            updateLeadPointInput.TargetShape = targetShape;
            if (LeadPointFactory.RecreateMicroJointLead(updateLeadPointInput, closeShapeTool) is MicroJointLeadPoint recreated)
            {
                microJointCloseShapeLeadPoint.MicroJointLeadPoints.RemoveAt(childLeadPointIndex);
                microJointCloseShapeLeadPoint.MicroJointLeadPoints.Insert(childLeadPointIndex, recreated);
                microJointCloseShapeLeadPoint.LeadInPoint = microJointCloseShapeLeadPoint.MicroJointLeadPoints.First().LeadInPoint;
                microJointCloseShapeLeadPoint.LiPointOnShape = microJointCloseShapeLeadPoint.MicroJointLeadPoints.First().LiPointOnShape;
                microJointCloseShapeLeadPoint.LeadOutPoint = microJointCloseShapeLeadPoint.MicroJointLeadPoints.Last().LeadOutPoint;
                microJointCloseShapeLeadPoint.LoPointOnShape = microJointCloseShapeLeadPoint.MicroJointLeadPoints.Last().LoPointOnShape;
                return microJointCloseShapeLeadPoint;
            }
            return null;
        }

        private static CutEdgeNotCutEdgeCloseShapeLeadPoint? ReverseCutEdge(SelectedLeadPoint? selectedLeadPoint, UpdateLeadPointInput updateLeadPointInput)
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
            CloseShapeTool originalSide = ShapeHelper.CloneCloseShapeWithSameId(cutEdgeNotCutEdgeCloseShapeLeadPoint.OriginalSideCloseShape, bool0: true) ?? throw new UnreachableException("OriginalSideCloseShape has no value.");
            bool hasMicroJoint = MicroJointHelper.HasMicroJoint(originalSide);
            bool hasCommonCut = CommonCutHelper.HasCommonCut(originalSide);
            List<IDrawObject> shapes = [];
            shapes = (!hasCommonCut) ? childLeadPoint.DrawObjects.CloneWithSameId() : childLeadPoint.OriginalDrawObject is CloseShapeTool originalCloseShape
                ? originalCloseShape.CloseShapeParam.DrawingObjects.CloneWithSameId()
                : throw new LeadPointFailedException();
            if (childLeadPoint.DrawObjects.Any(drawObject => drawObject.ObjectType == CommonEnums.EShape.Arc))
            {
                shapes = ShapeHelper.ConvertArcToCurve(shapes);
            }
            CloseShapeTool closeShape = CloseShapeTool.CreateCloseShapeFromShapes(shapes)
                ?? throw new LeadPointFailedException();
            closeShape.IsOuterShape = originalSide.IsOuterShape;
            closeShape.OperationMode = new OperationInfo(originalSide.OperationMode.Mode);
            NewLeadPointInput newLeadPointInput = new(closeShape, updateLeadPointInput.TargetCamShape, updateLeadPointInput.NestedShapesOrEmpty, updateLeadPointInput.Validity, updateLeadPointInput.WarnIntersectionAction, updateLeadPointInput.Configuration)
            {
                LeadObjectCuttingDirection = childLeadPoint.LeadCuttingDirection,
                OriginalSideCloseShape = cutEdgeNotCutEdgeCloseShapeLeadPoint.OriginalSideCloseShape
            };
            NewLeadPointInput input = newLeadPointInput;
            if (LeadPointFactory.CreateCutEdgeNotCutEdgeLeadFrom(input, childLeadPoint, hasMicroJoint, hasCommonCut) is CutEdgeNotCutEdgeLeadPoint cutEdgeNotCutEdgeLeadPoint)
            {
                cutEdgeNotCutEdgeLeadPoint.SetLeadObject();
                cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints.RemoveAt(childLeadPointIndex);
                cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints.Insert(childLeadPointIndex, cutEdgeNotCutEdgeLeadPoint);
                if (!hasCommonCut)
                {
                    LeadPoint checkedLead = cutEdgeNotCutEdgeLeadPoint;
                    if (!CutEdgeNotCutEdgeCloseShapeLeadPoint.IsValidLeadPoints(cutEdgeNotCutEdgeLeadPoint.OriginalSideCloseShape, ref checkedLead, checkedLead.IsOuterLead ? (!checkedLead.IsOuterLead) : checkedLead.IsOuterLead))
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

        private static AutoOrderedCommonCutCloseShapeLeadPoint? ReverseCommonCut(SelectedLeadPoint? selectedLeadPoint, UpdateLeadPointInput updateLeadPointInput, CamCanvas camCanvas)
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
            List<CAMShapeTool> groupShapes = [.. currentCamShapes.Where(shape => shape.CommoncutGroupId == updateLeadPointInput.RequireTargetCamShape().CommoncutGroupId)];
            List<CloseShapeTool> groupContours = [.. groupShapes.Select(shape => shape.CAMShapeParam.RequireClosedShapeOuterLayer())];
            List<IDrawObject> microJoints = [.. groupContours.SelectMany(closeShape => closeShape.CloseShapeParam.DrawingObjects.Where(drawObject => drawObject.OperationMode.Mode == CommonEnums.EOperationMode.MicroJoint).ToList())];
            NewLeadPointInput newLeadPointInput = new(closeShapeTool, updateLeadPointInput.TargetCamShape, updateLeadPointInput.NestedShapesOrEmpty, updateLeadPointInput.Validity, updateLeadPointInput.WarnIntersectionAction, updateLeadPointInput.Configuration)
            {
                LeadObjectCuttingDirection = autoOrderedCommonCutLeadPoint.LeadCuttingDirection,
                OriginalSideCloseShape = autoOrderedCommonCutLeadPoint.OriginalSideCloseShape
            };
            if (LeadPointFactory.CreateAutoOrderedCommonCutLeadFrom(newLeadPointInput, autoOrderedCommonCutLeadPoint, autoOrderedCommonCutCloseShapeLeadPoint.IsSliceCut, autoOrderedCommonCutCloseShapeLeadPoint, autoOrderedCommonCutLeadPoint.RequireOriginalDrawObject(), microJoints) is AutoOrderedCommonCutLeadPoint recreated)
            {
                recreated.SetLeadObject();
                autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints.RemoveAt(childLeadPointIndex);
                autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints.Insert(childLeadPointIndex, recreated);
                autoOrderedCommonCutCloseShapeLeadPoint.LeadInPoint = autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints.First().LeadInPoint;
                autoOrderedCommonCutCloseShapeLeadPoint.LiPointOnShape = autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints.First().LiPointOnShape;
                autoOrderedCommonCutCloseShapeLeadPoint.LeadOutPoint = autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints.Last().LeadOutPoint;
                autoOrderedCommonCutCloseShapeLeadPoint.LoPointOnShape = autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints.Last().LoPointOnShape;
                autoOrderedCommonCutCloseShapeLeadPoint.SetLeadObject();
                return autoOrderedCommonCutCloseShapeLeadPoint;
            }
            return null;
        }

        private static BevelCloseShapeLeadPoint? ReverseBevel(SelectedLeadPoint? selectedLeadPoint, UpdateLeadPointInput input, bool isInner)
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
            CloseShapeTool targetShape = input.RequireTargetCloseShape();
            if (!isInner)
            {
                if (bevelLeadPoint.Type == BevelCuttingType.Bottom)
                {
                    targetShape = input.RequireTargetCamShape().CAMShapeParam.RequireClosedShapeOuterLayer().BottomBevelCloseShape
                        ?? throw new LeadPointFailedException();
                }
                else if (bevelLeadPoint.Type == BevelCuttingType.Top)
                {
                    targetShape = input.RequireTargetCamShape().CAMShapeParam.RequireClosedShapeOuterLayer().TopBevelCloseShape
                        ?? throw new LeadPointFailedException();
                }
            }
            UpdateLeadPointInput bevelInput = new(targetShape, input.TargetCamShape, input.NestedShapesOrEmpty, input.Validity, input.WarnIntersectionAction, bevelLeadPoint, UnitPoint.Null, input.Configuration)
            {
                BevelType = bevelLeadPoint.Type,
                OriginalSideCloseShape = bevelLeadPoint.OriginalSideCloseShape,
                LeadObjectCuttingDirection = bevelLeadPoint.LeadCuttingDirection
            };
            input = bevelInput;
            bool onEdgesOnly;
            if (!(onEdgesOnly = BevelShapeHelper.IsBevelAppliedOnEdges(bevelLeadPoint.OriginalSideCloseShape)))
            {
                onEdgesOnly = BevelShapeHelper.IsBevelExistOnEdgesOnly(input.OriginalSideCloseShape, input.BevelType);
            }
            if (BevelShapeHelper.CanBevelEdgesMakeCloseShapeBasedOnObjectsConnection(input.OriginalSideCloseShape, input.BevelType))
            {
                onEdgesOnly = false;
            }
            if (LeadPointFactory.ReverseBevelLead(input, bevelLeadPoint.RequireOriginalDrawObject(), onEdgesOnly, bool_1: false) is BevelLeadPoint reversed)
            {
                reversed.SetLeadObject();
                bevelCloseShapeLeadPoint.BevelLeadPoints.RemoveAt(childLeadPointIndex);
                bevelCloseShapeLeadPoint.BevelLeadPoints.Insert(childLeadPointIndex, reversed);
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

        private static LastCutCloseShapeLeadPoint? ReverseLastCutEdge(SelectedLeadPoint? selectedLeadPoint, UpdateLeadPointInput updateLeadPointInput)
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
            bool hasTransition = false;
            bool cutAsEdge = false;
            _ = MicroJointHelper.HasMicroJoint(originalSideCloseShape);
            bool isBevelAppliedOnEdges;
            if (!(isBevelAppliedOnEdges = BevelShapeHelper.IsBevelAppliedOnEdges(originalSideCloseShape)))
            {
                isBevelAppliedOnEdges = BevelShapeHelper.IsBevelExistOnEdgesOnly(originalSideCloseShape, BevelCuttingType.Top);
            }
            if (isBevelAppliedOnEdges && originalSideCloseShape.IsOuterShape)
            {
                hasTransition = LeadPoint.HasSideAndBevelTransition(originalSideCloseShape);
            }
            if (isBevelAppliedOnEdges && !hasTransition)
            {
                cutAsEdge = true;
            }

            if (LeadPointFactory.CreateLastCutEdgeLeadFrom(newLeadPointInput, closeShapeTool, lastCutEdgeLeadPoint, cutAsEdge) is LastCutEdgeLeadPoint recreated)
            {
                recreated.SetLeadObject();
                lastCutCloseShapeLeadPoint.LastCutEdgeLeadPoints.RemoveAt(childLeadPointIndex);
                lastCutCloseShapeLeadPoint.LastCutEdgeLeadPoints.Insert(childLeadPointIndex, recreated);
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

        public static bool ModifyInnerLeadPoints(CamCanvas camCanvas, IReadOnlyList<CloseShapeTool>? closeShapes, UpdateLeadPointInput input, SelectedLeadPoint source, bool isInner)
        {
            int index = -1;
            bool modified = false;
            ArgumentNullException.ThrowIfNull(camCanvas);
            ToolPath toolPath = camCanvas.ToolPath;
            if (closeShapes == null)
            {
                return true;
            }
            if (closeShapes.Count == 0)
            {
                return modified;
            }
            ArgumentNullException.ThrowIfNull(source);
            foreach (CloseShapeTool contour in closeShapes)
            {
                LeadPoint? current = contour.LeadPoint;
                if (current == null)
                {
                    continue;
                }
                index = toolPath.IndexOf(current);
                if (!index.Equals(-1))
                {
                    LeadPoint copy = current.Clone() as LeadPoint ?? throw new LeadPointFailedException();
                    if (current.OriginalDrawObject is not CloseShapeTool)
                    {
                        continue;
                    }
                    ArgumentNullException.ThrowIfNull(input);
                    input.OldLeadPoint = copy;
                    input.TargetCamShape = current.CamShape;
                    input.NestedShapes = [.. from shape in camCanvas.GetCurrentCamShapes()
                                                           where shape.UniqueID != current.RequireCamShape().UniqueID
                                                           select shape];
                    input.TargetShape = null;
                    input.LeadObjectCuttingDirection = copy.LeadCuttingDirection;
                    LeadPoint? reversed = ReverseLeadPoint(camCanvas, index, copy, source, input, isInner);
                    if (reversed == null || !LeadHelper.AreLeadPointsInsideSheet(reversed))
                    {
                        continue;
                    }
                    toolPath[index] = reversed;
                }
                modified = true;
            }
            return modified;
        }

        private static bool ApplyToMatchingParts(CamCanvas camCanvas, SelectedLeadPoint selectedLeadPoint, UpdateLeadPointInput updateLeadPointInput, bool samePositionOnly)
        {
            bool modified = false;
            ToolPath toolPath = camCanvas.ToolPath;
            CAMShapeTool camShape = selectedLeadPoint.OriginalLeadPoint.RequireCamShape();
            CloseShapeTool closeShapeTool = selectedLeadPoint.OriginalLeadPoint.RequireOriginalDrawObject() as CloseShapeTool ?? throw new LeadPointFailedException();
            bool isInner = !closeShapeTool.IsOuterShape;
            List<CloseShapeTool>? innerContours = ShapeHelper.GetOtherInnerContours(camShape, closeShapeTool, selectedLeadPoint.Type);
            modified = ModifyInnerLeadPoints(camCanvas, innerContours, updateLeadPointInput, selectedLeadPoint, isInner);
            int index = -1;
            index = -1;
            _ = new Dictionary<CAMShapeTool, string>();
            try
            {
                foreach (LeadPoint current in toolPath.ToList())
                {
                    if (ReferenceEquals(current, selectedLeadPoint) || !IsMatchingLeadPoint(selectedLeadPoint, current, samePositionOnly))
                    {
                        continue;
                    }
                    index = toolPath.IndexOf(current);
                    if (!index.Equals(-1))
                    {
                        LeadPoint copy = current.Clone() as LeadPoint ?? throw new LeadPointFailedException();
                        if (current.OriginalDrawObject is not CloseShapeTool closeShape)
                        {
                            continue;
                        }
                        updateLeadPointInput.OldLeadPoint = copy;
                        updateLeadPointInput.TargetCamShape = copy.CamShape;
                        updateLeadPointInput.NestedShapes = [.. from shape in camCanvas.GetCurrentCamShapes()
                                                               where shape.UniqueID != current.RequireCamShape().UniqueID
                                                               select shape];
                        updateLeadPointInput.TargetShape = null;
                        updateLeadPointInput.LeadObjectCuttingDirection = copy.LeadCuttingDirection;
                        LeadPoint? reversed = ReverseLeadPoint(camCanvas, index, copy, selectedLeadPoint, updateLeadPointInput, isInner);
                        if (reversed == null || !LeadHelper.AreLeadPointsInsideSheet(reversed))
                        {
                            continue;
                        }
                        toolPath[index] = reversed;
                        List<CloseShapeTool>? otherInnerContours = ShapeHelper.GetOtherInnerContours(copy.RequireCamShape(), closeShape, selectedLeadPoint.Type);
                        modified = ModifyInnerLeadPoints(camCanvas, otherInnerContours, updateLeadPointInput, selectedLeadPoint, isInner);
                        ShapeHelper.ResetRotationAngles(otherInnerContours);
                    }
                    modified = true;
                }
            }
            catch (Exception exception) when (ErrorPolicy.IsRecoverable(exception))
            {
                ExceptionHelper.LogError("Error occured while modifying leadpoint index-> " + index, exception);
            }
            return modified;
        }

        private static bool IsMatchingLeadPoint(SelectedLeadPoint selectedLeadPoint, LeadPoint? leadPoint, bool samePositionOnly)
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
            CloseShapeTool selectedContour = selectedLeadPoint.OriginalLeadPoint.OriginalDrawObject as CloseShapeTool ?? throw new LeadPointFailedException();
            if (camShape == leadPoint.CamShape)
            {
                return false;
            }
            if (samePositionOnly)
            {
                double rotation = leadPoint.RequireCamShape().RotationAngle % 360.0;
                double selectedRotation = camShape.RotationAngle % 360.0;
                if (!rotation.EqualsInPrecision(selectedRotation, 1.0))
                {
                    return false;
                }
            }
            CloseShapeTool contour = leadPoint.OriginalDrawObject as CloseShapeTool ?? throw new LeadPointFailedException();
            return contour.FamilyId == selectedContour.FamilyId;
        }

        private static LeadPoint? RecreateRemnantLead(SelectedLeadPoint selectedLeadPoint, UpdateLeadPointInput updateLeadPointInput)
        {
            return selectedLeadPoint == null
                ? null
                : selectedLeadPoint.LeadPoint is not RemnantLeadPoint ? null : LeadPointFactory.RecreateRemnantLead(updateLeadPointInput);
        }
    }
}
