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
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using SteelsFab.CadCam.CAM.Lead;
using MessageBoxIcon = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAM.Commands
{
    internal class ToggleCuttingDirectionCommand : BaseCommand
    {
        [field: CompilerGenerated]
        private CommonEnums.ApplyOperationMode ApplyOperationMode
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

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

        private async Task HandlePointer(UnitPoint unitPoint_1, CommandEnums.CommandSenderType commandSenderType_0)
        {
            if (CanExecute())
            {
                if (commandSenderType_0 == CommandEnums.CommandSenderType.MouseUp)
                {
                    await ToggleAt(CurrentCanvas, unitPoint_1).ConfigureAwait(true);
                }
                ShowCommandStatus();
                CurrentCanvas.DoInvalidate();
            }
        }

        private async Task ToggleAt(ICanvas icanvas_0, UnitPoint unitPoint_1)
        {
            if (icanvas_0 is not CamCanvas wPFCamCanvas)
            {
                return;
            }

            try
            {
                RemnantTool? remnantTool = null;
                ShapeFinder.ShapeHit? @class = ShapeFinder.FindBorderHit(wPFCamCanvas, unitPoint_1);
                if (@class == null)
                {
                    remnantTool = RemnantHelper.Smethod34(wPFCamCanvas, unitPoint_1);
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
                    SelectedLeadPoint? selectedLeadPoint = LeadSelectionHelper.GetLeadPointBasedOnLeadDrawingObjects(wPFCamCanvas, unitPoint_1);
                    selectedLeadPoint ??= LeadSelectionHelper.FindLeadPointBasedOnLeadPointOnly(wPFCamCanvas, wPFCamCanvas.ToolPath, unitPoint_1);
                    if (selectedLeadPoint == null || selectedLeadPoint.OriginalLeadPoint == null)
                    {
                        await CurrentCanvas.ShowCommandMessage(CommonFunction.GetUIMessage("SHAPE_HAS_NO_LEAD"), CommonFunction.GetUIMessage("GENERATE_TOOLPATH"), MessageBoxIcon.Error).ConfigureAwait(true);
                        CurrentCanvas.SetCommand(new NoneCommand());
                        return;
                    }

                    LeadHelper.SetLeadDistortionWarning(bool_2: false, bool_3: true);
                    LeadHelper.InitializeLeadValidationParameters(wPFCamCanvas);
                    await ChangeCuttingDirection(selectedLeadPoint, iDrawObject_, cAMShapeTool_, wPFCamCanvas, boolean_, unitPoint_1, @class.BevelCuttingType_0).ConfigureAwait(true);
                }
                else if (remnantTool != null)
                {
                    SelectedLeadPoint? leadPointBasedOnLeadDrawingObjects = LeadSelectionHelper.GetLeadPointBasedOnLeadDrawingObjects(wPFCamCanvas, unitPoint_1);
                    if (leadPointBasedOnLeadDrawingObjects == null)
                    {
                        await CurrentCanvas.ShowCommandMessage(CommonFunction.GetUIMessage("SHAPE_HAS_NO_LEAD"), CommonFunction.GetUIMessage("GENERATE_TOOLPATH"), MessageBoxIcon.Error).ConfigureAwait(true);
                        CurrentCanvas.SetCommand(new NoneCommand());
                        return;
                    }

                    LeadHelper.SetLeadDistortionWarning(bool_2: false, bool_3: true);
                    LeadHelper.InitializeLeadValidationParameters(wPFCamCanvas);
                    Method2(leadPointBasedOnLeadDrawingObjects, remnantTool, wPFCamCanvas, unitPoint_1);
                }
            }
            catch (Exception exception_) when (ErrorPolicy.IsRecoverable(exception_))
            {
                CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.OperationFailed;
                ExceptionHelper.LogError(exception_);
            }
            CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step2;
        }

        private static void Method2(SelectedLeadPoint selectedLeadPoint_0, IDrawObject? idrawObject_0, CamCanvas wpfcamCanvas_0, UnitPoint unitPoint_1)
        {
            if (idrawObject_0 == null)
            {
                return;
            }
            CommonEnums.ERotationDirection manualCuttingDirection = selectedLeadPoint_0.OriginalLeadPoint.LeadCuttingDirection.ManualCuttingDirection;
            Configuration configurationSettings = wpfcamCanvas_0.ConfigurationSettings;
            ToolPath toolPath = wpfcamCanvas_0.ToolPath;
            double num = wpfcamCanvas_0.CoOrdinateSys.GetHitWidth();
            if (num > 3.0)
            {
                num = 3.0;
            }
            int index = -1;
            LeadPointValidityInput leadPointValidityInput_ = new(bool0: true);
            UpdateLeadPointInput updateLeadPointInput = new(idrawObject_0, null, null, leadPointValidityInput_, LeadHelper.WarnLeadIntersectsWithNestedShapes, selectedLeadPoint_0.LeadPoint, unitPoint_1, configurationSettings)
            {
                ForceChangeCuttingDirection = true,
                ManualCuttingDirection = manualCuttingDirection,
                BevelType = selectedLeadPoint_0.Type,
                LeadObjectCuttingDirection = selectedLeadPoint_0.LeadPoint.LeadCuttingDirection
            };
            UpdateLeadPointInput updateLeadPointInput_ = updateLeadPointInput;
            LeadPoint? leadPoint = null;
            if (selectedLeadPoint_0.OriginalLeadPoint is RemnantLeadPoint)
            {
                index = selectedLeadPoint_0.LeadPointIndex;
                leadPoint = Method11(selectedLeadPoint_0, updateLeadPointInput_);
            }
            if (leadPoint != null)
            {
                wpfcamCanvas_0.DataModel.UndoRedoBuffer.StartNewCommandBunch();
                if (LeadHelper.AreLeadPointsInsideSheet(leadPoint))
                {
                    toolPath[index] = leadPoint;
                    wpfcamCanvas_0.DataModel.UndoRedoBuffer.CompleteCommandBunch();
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

        internal async Task ChangeCuttingDirection(SelectedLeadPoint selectedLeadPoint_0, IDrawObject idrawObject_0, CAMShapeTool camshapeTool_0, CamCanvas wpfcamCanvas_0, bool bool_3, UnitPoint unitPoint_1, BevelCuttingType bevelCuttingType_0, ToolPath? toolPath_0 = null)
        {
            try
            {
                if (camshapeTool_0 == null || idrawObject_0 == null)
                {
                    return;
                }
                CommonEnums.ERotationDirection manualCuttingDirection = selectedLeadPoint_0.OriginalLeadPoint.LeadCuttingDirection.ManualCuttingDirection;
                Configuration configurationSettings = wpfcamCanvas_0.ConfigurationSettings;
                ToolPath toolPath = toolPath_0 ?? wpfcamCanvas_0.ToolPath;
                double num = wpfcamCanvas_0.CoOrdinateSys.GetHitWidth();
                if (num > 3.0)
                {
                    num = 3.0;
                }
                int index = -1;
                LeadPointValidityInput leadPointValidityInput_ = new(bool0: true);
                List<CAMShapeTool> list_ = [.. from cAMShapeTool in wpfcamCanvas_0.GetCurrentCamShapes()
                                            where cAMShapeTool.UniqueID != camshapeTool_0.UniqueID
                                            select cAMShapeTool];
                UpdateLeadPointInput updateLeadPointInput = new(idrawObject_0, camshapeTool_0, list_, leadPointValidityInput_, LeadHelper.WarnLeadIntersectsWithNestedShapes, selectedLeadPoint_0.LeadPoint, unitPoint_1, configurationSettings)
                {
                    ForceChangeCuttingDirection = true,
                    ManualCuttingDirection = manualCuttingDirection,
                    BevelType = selectedLeadPoint_0.Type,
                    LeadObjectCuttingDirection = selectedLeadPoint_0.LeadPoint.LeadCuttingDirection
                };
                UpdateLeadPointInput updateLeadPointInput2 = updateLeadPointInput;
                LeadPoint? leadPoint = null;
                if (selectedLeadPoint_0.OriginalLeadPoint is CloseShapeLeadPoint)
                {
                    index = selectedLeadPoint_0.LeadPointIndex;
                    leadPoint = Method4(selectedLeadPoint_0, updateLeadPointInput2, num, bool_3);
                }
                else if (selectedLeadPoint_0.OriginalLeadPoint is MicroJointCloseShapeLeadPoint)
                {
                    index = selectedLeadPoint_0.LeadPointIndex;
                    leadPoint = Method5(selectedLeadPoint_0, updateLeadPointInput2);
                }
                else if (selectedLeadPoint_0.OriginalLeadPoint is OpenShapeLeadPoint)
                {
                    index = selectedLeadPoint_0.LeadPointIndex;
                    leadPoint = LeadPointFactory.ReverseOpenShapeLead(updateLeadPointInput2, bool_3);
                }
                else if (selectedLeadPoint_0.OriginalLeadPoint is MarkingShapeLeadPoint)
                {
                    index = selectedLeadPoint_0.LeadPointIndex;
                    leadPoint = LeadPointFactory.ReverseMarkingShapeLead(updateLeadPointInput2, bool_3);
                }
                else if (selectedLeadPoint_0.OriginalLeadPoint is CutEdgeNotCutEdgeCloseShapeLeadPoint)
                {
                    index = selectedLeadPoint_0.LeadPointIndex;
                    leadPoint = Method6(selectedLeadPoint_0, updateLeadPointInput2);
                }
                else if (selectedLeadPoint_0.OriginalLeadPoint is AutoOrderedCommonCutCloseShapeLeadPoint)
                {
                    index = selectedLeadPoint_0.LeadPointIndex;
                    leadPoint = Method7(selectedLeadPoint_0, updateLeadPointInput2, wpfcamCanvas_0);
                }
                else if (selectedLeadPoint_0.OriginalLeadPoint is BevelCloseShapeLeadPoint)
                {
                    index = selectedLeadPoint_0.LeadPointIndex;
                    leadPoint = Method8(selectedLeadPoint_0, updateLeadPointInput2, bool_3);
                }
                else if (selectedLeadPoint_0.OriginalLeadPoint is LastCutCloseShapeLeadPoint)
                {
                    index = selectedLeadPoint_0.LeadPointIndex;
                    updateLeadPointInput2.BevelType = bevelCuttingType_0;
                    leadPoint = Method9(selectedLeadPoint_0, updateLeadPointInput2);
                }
                LeadHelper.ShowLeadDistortionWarning(wpfcamCanvas_0);
                if (updateLeadPointInput2.IsValid != true)
                {
                    CAxisHelper.ShowInvalidCAxisWarningMessage(CurrentCanvas);
                }
                if (leadPoint == null)
                {
                    return;
                }
                CommonEnums.ApplyOperationMode mode = await wpfcamCanvas_0.SelectPartScope(ApplyOperationMode).ConfigureAwait(true);
                if (mode == CommonEnums.ApplyOperationMode.Cancel)
                {
                    return;
                }

                ApplyOperationMode = mode;
                if (mode == CommonEnums.ApplyOperationMode.OnlyCurrentPart && !LeadHelper.AreLeadPointsInsideSheet(leadPoint))
                {
                    return;
                }

                wpfcamCanvas_0.DataModel.UndoRedoBuffer.StartNewCommandBunch();
                switch (ApplyOperationMode)
                {
                    case CommonEnums.ApplyOperationMode.OnlyCurrentPart:
                        toolPath[index] = leadPoint;
                        break;
                    case CommonEnums.ApplyOperationMode.SamePositionParts:
                        toolPath[index] = leadPoint;
                        _ = Method10(wpfcamCanvas_0, selectedLeadPoint_0, updateLeadPointInput2, bool_3: true);
                        break;
                    case CommonEnums.ApplyOperationMode.AllIdenticalParts:
                        toolPath[index] = leadPoint;
                        _ = Method10(wpfcamCanvas_0, selectedLeadPoint_0, updateLeadPointInput2, bool_3: false);
                        break;
                    case CommonEnums.ApplyOperationMode.Cancel:
                    default:
                        break;
                }
                wpfcamCanvas_0.DataModel.UndoRedoBuffer.CompleteCommandBunch();
            }
            catch (Exception exception_) when (ErrorPolicy.IsRecoverable(exception_))
            {
                await CurrentCanvas.ShowCommandMessage(Localization.LocalizedText.GetRequired("Cam.CuttingDirectionChangeFailed"), Localization.LocalizedText.GetRequired("Common.OperationFailed"), MessageBoxIcon.Error).ConfigureAwait(true);
                ExceptionHelper.LogError(exception_);
            }
        }

        private static LeadPoint? Method3(CamCanvas wpfcamCanvas_0, int int_0, LeadPoint leadPoint_0, SelectedLeadPoint selectedLeadPoint_0, UpdateLeadPointInput updateLeadPointInput_0, bool bool_3, double double_0 = 3.0)
        {
            LeadPoint? result = null;
            SelectedLeadPoint selectedLeadPoint = new()
            {
                OriginalLeadPoint = leadPoint_0,
                LeadPoint = leadPoint_0,
                LeadPointIndex = int_0,
                ChildLeadPointIndex = (selectedLeadPoint_0.OriginalChildLeadPoint != null) ? selectedLeadPoint_0.ChildLeadPointIndex : (-1)
            };
            SelectedLeadPoint selectedLeadPoint2 = selectedLeadPoint;
            if (leadPoint_0 is CloseShapeLeadPoint)
            {
                IDrawObject targetShape = (!bool_3) ? leadPoint_0.RequireCamShape().CAMShapeParam.RequireClosedShapeOuterLayer() : leadPoint_0.RequireOriginalDrawObject();
                updateLeadPointInput_0.TargetShape = targetShape;
                result = Method4(selectedLeadPoint2, updateLeadPointInput_0, double_0, bool_3);
            }
            else if (leadPoint_0 is MicroJointCloseShapeLeadPoint microJointCloseShapeLeadPoint)
            {
                int childLeadPointIndex = selectedLeadPoint_0.ChildLeadPointIndex;
                if (childLeadPointIndex == -1)
                {
                    return null;
                }
                IDrawObject targetShape2 = (!bool_3) ? leadPoint_0.RequireCamShape().CAMShapeParam.RequireClosedShapeOuterLayer() : leadPoint_0.RequireOriginalDrawObject();
                updateLeadPointInput_0.TargetShape = targetShape2;
                selectedLeadPoint2.ChildLeadPoint = microJointCloseShapeLeadPoint.MicroJointLeadPoints[childLeadPointIndex].Clone() as MicroJointLeadPoint;
                result = Method5(selectedLeadPoint2, updateLeadPointInput_0);
            }
            else if (leadPoint_0 is OpenShapeLeadPoint)
            {
                IDrawObject targetShape3 = (!bool_3) ? leadPoint_0.RequireCamShape().CAMShapeParam.RequireClosedShapeOuterLayer() : leadPoint_0.RequireOriginalDrawObject();
                updateLeadPointInput_0.TargetShape = targetShape3;
                result = LeadPointFactory.ReverseOpenShapeLead(updateLeadPointInput_0, bool_3);
            }
            else if (leadPoint_0 is MarkingShapeLeadPoint)
            {
                IDrawObject targetShape4 = (!bool_3) ? leadPoint_0.RequireCamShape().CAMShapeParam.RequireClosedShapeOuterLayer() : leadPoint_0.RequireOriginalDrawObject();
                updateLeadPointInput_0.TargetShape = targetShape4;
                result = LeadPointFactory.ReverseMarkingShapeLead(updateLeadPointInput_0, bool_3);
            }
            else if (leadPoint_0 is CutEdgeNotCutEdgeCloseShapeLeadPoint cutEdgeNotCutEdgeCloseShapeLeadPoint)
            {
                int childLeadPointIndex2 = selectedLeadPoint_0.ChildLeadPointIndex;
                if (childLeadPointIndex2 == -1)
                {
                    return null;
                }
                selectedLeadPoint2.ChildLeadPoint = cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints[childLeadPointIndex2].Clone() as CutEdgeNotCutEdgeLeadPoint;
                result = Method6(selectedLeadPoint2, updateLeadPointInput_0);
            }
            else if (leadPoint_0 is AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint)
            {
                int childLeadPointIndex3 = selectedLeadPoint_0.ChildLeadPointIndex;
                if (childLeadPointIndex3 == -1)
                {
                    return null;
                }
                selectedLeadPoint2.ChildLeadPoint = autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints[childLeadPointIndex3].Clone() as AutoOrderedCommonCutLeadPoint;
                result = Method7(selectedLeadPoint2, updateLeadPointInput_0, wpfcamCanvas_0);
            }
            else if (leadPoint_0 is BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint)
            {
                int childLeadPointIndex4 = selectedLeadPoint_0.ChildLeadPointIndex;
                if (childLeadPointIndex4 == -1)
                {
                    return null;
                }
                selectedLeadPoint2.ChildLeadPoint = bevelCloseShapeLeadPoint.BevelLeadPoints[childLeadPointIndex4].Clone() as BevelLeadPoint;
                IDrawObject targetShape5 = (!bool_3) ? leadPoint_0.RequireCamShape().CAMShapeParam.RequireClosedShapeOuterLayer() : leadPoint_0.RequireOriginalDrawObject();
                updateLeadPointInput_0.TargetShape = targetShape5;
                result = Method8(selectedLeadPoint2, updateLeadPointInput_0, bool_3);
            }
            else if (leadPoint_0 is LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint)
            {
                int childLeadPointIndex5 = selectedLeadPoint_0.ChildLeadPointIndex;
                if (childLeadPointIndex5 == -1)
                {
                    return null;
                }
                selectedLeadPoint2.ChildLeadPoint = lastCutCloseShapeLeadPoint.LastCutEdgeLeadPoints[childLeadPointIndex5].Clone() as LastCutEdgeLeadPoint;
                selectedLeadPoint2.OriginalChildLeadPoint = lastCutCloseShapeLeadPoint.LastCutEdgeLeadPoints[childLeadPointIndex5];
                IDrawObject targetShape6 = (!bool_3) ? leadPoint_0.RequireCamShape().CAMShapeParam.RequireClosedShapeOuterLayer() : leadPoint_0.RequireOriginalDrawObject();
                updateLeadPointInput_0.TargetShape = targetShape6;
                result = Method9(selectedLeadPoint2, updateLeadPointInput_0);
            }
            return result;
        }

        private static LeadPoint? Method4(SelectedLeadPoint selectedLeadPoint_0, UpdateLeadPointInput updateLeadPointInput_0, double double_0, bool bool_3)
        {
            return selectedLeadPoint_0 == null
                ? null
                : selectedLeadPoint_0.LeadPoint is not CloseShapeLeadPoint
                ? null
                : LeadPointFactory.ReverseCloseShapeLead(updateLeadPointInput_0, double_0, bool_3);
        }

        private static MicroJointCloseShapeLeadPoint? Method5(SelectedLeadPoint? selectedLeadPoint_0, UpdateLeadPointInput updateLeadPointInput_0)
        {
            if (selectedLeadPoint_0 == null)
            {
                return null;
            }
            if (selectedLeadPoint_0.LeadPoint is not MicroJointCloseShapeLeadPoint microJointCloseShapeLeadPoint)
            {
                return null;
            }
            int childLeadPointIndex = selectedLeadPoint_0.ChildLeadPointIndex;
            LeadPoint childLeadPoint = selectedLeadPoint_0.ChildLeadPoint ?? throw new LeadPointFailedException();
            CloseShapeTool closeShapeTool = ShapeHelper.CloneCloseShapeWithSameId(updateLeadPointInput_0.TargetShape as CloseShapeTool)
                ?? throw new LeadPointFailedException();
            updateLeadPointInput_0.OldLeadPoint = childLeadPoint;
            updateLeadPointInput_0.LeadObjectCuttingDirection = childLeadPoint.LeadCuttingDirection;
            List<IDrawObject> list_ = ShapeHelper.ConvertArcToCurve(childLeadPoint.DrawObjects.CloneWithSameId());
            CloseShapeTool closeShapeTool2 = CloseShapeTool.CreateCloseShapeFromShapes(list_)
                ?? throw new LeadPointFailedException();
            closeShapeTool2.IsOuterShape = closeShapeTool.IsOuterShape;
            updateLeadPointInput_0.TargetShape = closeShapeTool2;
            if (LeadPointFactory.RecreateMicroJointLead(updateLeadPointInput_0, closeShapeTool) is MicroJointLeadPoint item)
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

        private static CutEdgeNotCutEdgeCloseShapeLeadPoint? Method6(SelectedLeadPoint? selectedLeadPoint_0, UpdateLeadPointInput updateLeadPointInput_0)
        {
            if (selectedLeadPoint_0 == null)
            {
                return null;
            }
            if (selectedLeadPoint_0.LeadPoint is not CutEdgeNotCutEdgeCloseShapeLeadPoint)
            {
                return null;
            }
            CutEdgeNotCutEdgeCloseShapeLeadPoint cutEdgeNotCutEdgeCloseShapeLeadPoint = selectedLeadPoint_0.LeadPoint as CutEdgeNotCutEdgeCloseShapeLeadPoint ?? throw new LeadPointFailedException();
            int childLeadPointIndex = selectedLeadPoint_0.ChildLeadPointIndex;
            LeadPoint childLeadPoint = selectedLeadPoint_0.ChildLeadPoint ?? throw new LeadPointFailedException();
            CloseShapeTool closeShapeTool = ShapeHelper.CloneCloseShapeWithSameId(cutEdgeNotCutEdgeCloseShapeLeadPoint.OriginalSideCloseShape, bool0: true) ?? throw new UnreachableException("OriginalSideCloseShape has no value.");
            bool flag = MicroJointHelper.HasMicroJoint(closeShapeTool);
            bool flag2 = CommonCutHelper.HasCommonCut(closeShapeTool);
            List<IDrawObject> list = [];
            list = (!flag2) ? childLeadPoint.DrawObjects.CloneWithSameId() : childLeadPoint.OriginalDrawObject is CloseShapeTool originalCloseShape
                ? originalCloseShape.CloseShapeParam.DrawingObjects.CloneWithSameId()
                : throw new LeadPointFailedException();
            if (childLeadPoint.DrawObjects.Any(idrawObject_0 => idrawObject_0.ObjectType == CommonEnums.EShape.Arc))
            {
                list = ShapeHelper.ConvertArcToCurve(list);
            }
            CloseShapeTool closeShapeTool2 = CloseShapeTool.CreateCloseShapeFromShapes(list)
                ?? throw new LeadPointFailedException();
            closeShapeTool2.IsOuterShape = closeShapeTool.IsOuterShape;
            closeShapeTool2.OperationMode = new OperationInfo(closeShapeTool.OperationMode.Mode);
            NewLeadPointInput newLeadPointInput = new(closeShapeTool2, updateLeadPointInput_0.TargetCamShape, updateLeadPointInput_0.NestedShapesOrEmpty, updateLeadPointInput_0.Validity, updateLeadPointInput_0.WarnIntersectionAction, updateLeadPointInput_0.Configuration)
            {
                LeadObjectCuttingDirection = childLeadPoint.LeadCuttingDirection,
                OriginalSideCloseShape = cutEdgeNotCutEdgeCloseShapeLeadPoint.OriginalSideCloseShape
            };
            NewLeadPointInput newLeadPointInput_ = newLeadPointInput;
            if (LeadPointFactory.CreateCutEdgeNotCutEdgeLeadFrom(newLeadPointInput_, childLeadPoint, flag, flag2) is CutEdgeNotCutEdgeLeadPoint cutEdgeNotCutEdgeLeadPoint)
            {
                cutEdgeNotCutEdgeLeadPoint.SetLeadObject();
                cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints.RemoveAt(childLeadPointIndex);
                cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints.Insert(childLeadPointIndex, cutEdgeNotCutEdgeLeadPoint);
                if (!flag2)
                {
                    LeadPoint leadPoint_ = cutEdgeNotCutEdgeLeadPoint;
                    if (!CutEdgeNotCutEdgeCloseShapeLeadPoint.IsValidLeadPoints(cutEdgeNotCutEdgeLeadPoint.OriginalSideCloseShape, ref leadPoint_, leadPoint_.IsOuterLead ? (!leadPoint_.IsOuterLead) : leadPoint_.IsOuterLead))
                    {
                        LeadHelper.SetLeadDistortionWarning(bool_2: true);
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

        private static AutoOrderedCommonCutCloseShapeLeadPoint? Method7(SelectedLeadPoint? selectedLeadPoint_0, UpdateLeadPointInput updateLeadPointInput_0, CamCanvas wpfcamCanvas_0)
        {
            if (selectedLeadPoint_0 == null)
            {
                return null;
            }
            AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint = selectedLeadPoint_0.LeadPoint as AutoOrderedCommonCutCloseShapeLeadPoint ?? throw new LeadPointFailedException();
            int childLeadPointIndex = selectedLeadPoint_0.ChildLeadPointIndex;
            AutoOrderedCommonCutLeadPoint autoOrderedCommonCutLeadPoint = selectedLeadPoint_0.ChildLeadPoint as AutoOrderedCommonCutLeadPoint ?? throw new LeadPointFailedException();
            CloseShapeTool closeShapeTool = autoOrderedCommonCutLeadPoint.RequireOriginalDrawObject().CloneDrawingObjectWithSameId() as CloseShapeTool ?? throw new LeadPointFailedException();
            closeShapeTool.OperationMode = autoOrderedCommonCutLeadPoint.RequireOriginalDrawObject().OperationMode.Mode == CommonEnums.EOperationMode.CommonCutConsider
                ? new OperationInfo(autoOrderedCommonCutLeadPoint.RequireOriginalDrawObject().OperationMode.Mode)
                : new OperationInfo(autoOrderedCommonCutLeadPoint.OperationMode);
            List<CAMShapeTool> currentCamShapes = wpfcamCanvas_0.GetCurrentCamShapes();
            List<CAMShapeTool> source = [.. currentCamShapes.Where(camshapeTool_0 => camshapeTool_0.CommoncutGroupId == updateLeadPointInput_0.RequireTargetCamShape().CommoncutGroupId)];
            List<CloseShapeTool> source2 = [.. source.Select(camshapeTool_0 => camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer())];
            List<IDrawObject> list_ = [.. source2.SelectMany(closeShapeTool_0 => closeShapeTool_0.CloseShapeParam.DrawingObjects.Where(idrawObject_0 => idrawObject_0.OperationMode.Mode == CommonEnums.EOperationMode.MicroJoint).ToList())];
            NewLeadPointInput newLeadPointInput = new(closeShapeTool, updateLeadPointInput_0.TargetCamShape, updateLeadPointInput_0.NestedShapesOrEmpty, updateLeadPointInput_0.Validity, updateLeadPointInput_0.WarnIntersectionAction, updateLeadPointInput_0.Configuration)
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

        private static BevelCloseShapeLeadPoint? Method8(SelectedLeadPoint? selectedLeadPoint_0, UpdateLeadPointInput updateLeadPointInput_0, bool bool_3)
        {
            if (selectedLeadPoint_0 == null)
            {
                return null;
            }
            if (selectedLeadPoint_0.LeadPoint is not BevelCloseShapeLeadPoint)
            {
                return null;
            }
            BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint = selectedLeadPoint_0.LeadPoint as BevelCloseShapeLeadPoint ?? throw new LeadPointFailedException();
            int childLeadPointIndex = selectedLeadPoint_0.ChildLeadPointIndex;
            BevelLeadPoint bevelLeadPoint = selectedLeadPoint_0.ChildLeadPoint as BevelLeadPoint ?? throw new LeadPointFailedException();
            CloseShapeTool idrawObject_ = updateLeadPointInput_0.RequireTargetCloseShape();
            if (!bool_3)
            {
                if (bevelLeadPoint.Type == BevelCuttingType.Bottom)
                {
                    idrawObject_ = updateLeadPointInput_0.RequireTargetCamShape().CAMShapeParam.RequireClosedShapeOuterLayer().BottomBevelCloseShape
                        ?? throw new LeadPointFailedException();
                }
                else if (bevelLeadPoint.Type == BevelCuttingType.Top)
                {
                    idrawObject_ = updateLeadPointInput_0.RequireTargetCamShape().CAMShapeParam.RequireClosedShapeOuterLayer().TopBevelCloseShape
                        ?? throw new LeadPointFailedException();
                }
            }
            UpdateLeadPointInput updateLeadPointInput = new(idrawObject_, updateLeadPointInput_0.TargetCamShape, updateLeadPointInput_0.NestedShapesOrEmpty, updateLeadPointInput_0.Validity, updateLeadPointInput_0.WarnIntersectionAction, bevelLeadPoint, UnitPoint.Null, updateLeadPointInput_0.Configuration)
            {
                BevelType = bevelLeadPoint.Type,
                OriginalSideCloseShape = bevelLeadPoint.OriginalSideCloseShape,
                LeadObjectCuttingDirection = bevelLeadPoint.LeadCuttingDirection
            };
            updateLeadPointInput_0 = updateLeadPointInput;
            bool flag;
            if (!(flag = BevelShapeHelper.IsBevelAppliedOnEdges(bevelLeadPoint.OriginalSideCloseShape)))
            {
                flag = BevelShapeHelper.IsBevelExistOnEdgesOnly(updateLeadPointInput_0.OriginalSideCloseShape, updateLeadPointInput_0.BevelType);
            }
            if (BevelShapeHelper.CanBevelEdgesMakeCloseShapeBasedOnObjectsConnection(updateLeadPointInput_0.OriginalSideCloseShape, updateLeadPointInput_0.BevelType))
            {
                flag = false;
            }
            if (LeadPointFactory.ReverseBevelLead(updateLeadPointInput_0, bevelLeadPoint.RequireOriginalDrawObject(), flag, bool_1: false) is BevelLeadPoint bevelLeadPoint2)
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

        private static LastCutCloseShapeLeadPoint? Method9(SelectedLeadPoint? selectedLeadPoint_0, UpdateLeadPointInput updateLeadPointInput_0)
        {
            if (selectedLeadPoint_0 == null)
            {
                return null;
            }
            if (selectedLeadPoint_0.LeadPoint is not LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint
                || selectedLeadPoint_0.ChildLeadPoint is not LastCutEdgeLeadPoint lastCutEdgeLeadPoint)
            {
                return null;
            }
            int childLeadPointIndex = selectedLeadPoint_0.ChildLeadPointIndex;
            CloseShapeTool? closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(lastCutEdgeLeadPoint.DrawObjects, bool0: true);
            if (closeShapeTool == null)
            {
                return null;
            }
            if (selectedLeadPoint_0.OriginalChildLeadPoint is not LastCutEdgeLeadPoint originalChildLeadPoint)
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
            NewLeadPointInput newLeadPointInput = new(closeShapeTool, updateLeadPointInput_0.TargetCamShape, updateLeadPointInput_0.NestedShapesOrEmpty, updateLeadPointInput_0.Validity, updateLeadPointInput_0.WarnIntersectionAction, updateLeadPointInput_0.Configuration)
            {
                ForceChangeCuttingDirection = true,
                OriginalSideCloseShape = lastCutEdgeLeadPoint.OriginalSideCloseShape,
                BevelType = updateLeadPointInput_0.BevelType
            };
            bool flag = false;
            bool flag2 = false;
            _ = MicroJointHelper.HasMicroJoint(originalSideCloseShape);
            bool flag3;
            if (!(flag3 = BevelShapeHelper.IsBevelAppliedOnEdges(originalSideCloseShape)))
            {
                flag3 = BevelShapeHelper.IsBevelExistOnEdgesOnly(originalSideCloseShape, BevelCuttingType.Top);
            }
            if (flag3 && originalSideCloseShape.IsOuterShape)
            {
                flag = LeadPoint.HasSideAndBevelTransition(originalSideCloseShape);
            }
            if (flag3 && !flag)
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

        public static bool ModifyInnerLeadPoints(CamCanvas wpfcamCanvas0, IReadOnlyList<CloseShapeTool>? list0, UpdateLeadPointInput updateLeadPointInput0, SelectedLeadPoint selectedLeadPoint0, bool bool3)
        {
            int num = -1;
            bool result = false;
            ArgumentNullException.ThrowIfNull(wpfcamCanvas0);
            ToolPath toolPath = wpfcamCanvas0.ToolPath;
            if (list0 == null)
            {
                return true;
            }
            if (list0.Count == 0)
            {
                return result;
            }
            ArgumentNullException.ThrowIfNull(selectedLeadPoint0);
            foreach (CloseShapeTool item in list0)
            {
                LeadPoint? leadPoint_0 = item.LeadPoint;
                if (leadPoint_0 == null)
                {
                    continue;
                }
                num = toolPath.IndexOf(leadPoint_0);
                if (!num.Equals(-1))
                {
                    LeadPoint leadPoint = leadPoint_0.Clone() as LeadPoint ?? throw new LeadPointFailedException();
                    if (leadPoint_0.OriginalDrawObject is not CloseShapeTool)
                    {
                        continue;
                    }
                    ArgumentNullException.ThrowIfNull(updateLeadPointInput0);
                    updateLeadPointInput0.OldLeadPoint = leadPoint;
                    updateLeadPointInput0.TargetCamShape = leadPoint_0.CamShape;
                    updateLeadPointInput0.NestedShapes = [.. from camshapeTool_0 in wpfcamCanvas0.GetCurrentCamShapes()
                                                           where camshapeTool_0.UniqueID != leadPoint_0.RequireCamShape().UniqueID
                                                           select camshapeTool_0];
                    updateLeadPointInput0.TargetShape = null;
                    updateLeadPointInput0.LeadObjectCuttingDirection = leadPoint.LeadCuttingDirection;
                    LeadPoint? leadPoint2 = Method3(wpfcamCanvas0, num, leadPoint, selectedLeadPoint0, updateLeadPointInput0, bool3);
                    if (leadPoint2 == null || !LeadHelper.AreLeadPointsInsideSheet(leadPoint2))
                    {
                        continue;
                    }
                    toolPath[num] = leadPoint2;
                }
                result = true;
            }
            return result;
        }

        private static bool Method10(CamCanvas wpfcamCanvas_0, SelectedLeadPoint selectedLeadPoint_0, UpdateLeadPointInput updateLeadPointInput_0, bool bool_3)
        {
            bool flag = false;
            ToolPath toolPath = wpfcamCanvas_0.ToolPath;
            CAMShapeTool camShape = selectedLeadPoint_0.OriginalLeadPoint.RequireCamShape();
            CloseShapeTool closeShapeTool = selectedLeadPoint_0.OriginalLeadPoint.RequireOriginalDrawObject() as CloseShapeTool ?? throw new LeadPointFailedException();
            bool bool_4 = !closeShapeTool.IsOuterShape;
            List<CloseShapeTool>? list_ = ShapeHelper.GetOtherInnerContours(camShape, closeShapeTool, selectedLeadPoint_0.Type);
            flag = ModifyInnerLeadPoints(wpfcamCanvas_0, list_, updateLeadPointInput_0, selectedLeadPoint_0, bool_4);
            int num = -1;
            num = -1;
            _ = new Dictionary<CAMShapeTool, string>();
            try
            {
                foreach (LeadPoint leadPoint_0 in toolPath.ToList())
                {
                    if (ReferenceEquals(leadPoint_0, selectedLeadPoint_0) || !Smethod0(selectedLeadPoint_0, leadPoint_0, bool_3))
                    {
                        continue;
                    }
                    num = toolPath.IndexOf(leadPoint_0);
                    if (!num.Equals(-1))
                    {
                        LeadPoint leadPoint = leadPoint_0.Clone() as LeadPoint ?? throw new LeadPointFailedException();
                        if (leadPoint_0.OriginalDrawObject is not CloseShapeTool closeShapeTool2)
                        {
                            continue;
                        }
                        updateLeadPointInput_0.OldLeadPoint = leadPoint;
                        updateLeadPointInput_0.TargetCamShape = leadPoint.CamShape;
                        updateLeadPointInput_0.NestedShapes = [.. from camshapeTool_0 in wpfcamCanvas_0.GetCurrentCamShapes()
                                                               where camshapeTool_0.UniqueID != leadPoint_0.RequireCamShape().UniqueID
                                                               select camshapeTool_0];
                        updateLeadPointInput_0.TargetShape = null;
                        updateLeadPointInput_0.LeadObjectCuttingDirection = leadPoint.LeadCuttingDirection;
                        LeadPoint? leadPoint2 = Method3(wpfcamCanvas_0, num, leadPoint, selectedLeadPoint_0, updateLeadPointInput_0, bool_4);
                        if (leadPoint2 == null || !LeadHelper.AreLeadPointsInsideSheet(leadPoint2))
                        {
                            continue;
                        }
                        toolPath[num] = leadPoint2;
                        List<CloseShapeTool>? list_2 = ShapeHelper.GetOtherInnerContours(leadPoint.RequireCamShape(), closeShapeTool2, selectedLeadPoint_0.Type);
                        flag = ModifyInnerLeadPoints(wpfcamCanvas_0, list_2, updateLeadPointInput_0, selectedLeadPoint_0, bool_4);
                        ShapeHelper.ResetRotationAngles(list_2);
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

        private static bool Smethod0(SelectedLeadPoint selectedLeadPoint_0, LeadPoint? leadPoint_0, bool bool_3)
        {
            if (leadPoint_0 == null)
            {
                return false;
            }
            if (leadPoint_0 is OriginLeadPoint)
            {
                return false;
            }
            if (leadPoint_0 is RemnantLeadPoint)
            {
                return false;
            }
            if (selectedLeadPoint_0.Type != leadPoint_0.Type)
            {
                return false;
            }
            if (LeadHelper.GetLeadPointType(selectedLeadPoint_0.OriginalLeadPoint) != LeadHelper.GetLeadPointType(leadPoint_0))
            {
                return false;
            }
            CAMShapeTool camShape = selectedLeadPoint_0.OriginalLeadPoint.RequireCamShape();
            CloseShapeTool closeShapeTool = selectedLeadPoint_0.OriginalLeadPoint.OriginalDrawObject as CloseShapeTool ?? throw new LeadPointFailedException();
            if (camShape == leadPoint_0.CamShape)
            {
                return false;
            }
            if (bool_3)
            {
                double double_ = leadPoint_0.RequireCamShape().RotationAngle % 360.0;
                double double_2 = camShape.RotationAngle % 360.0;
                if (!double_.EqualsInPrecision(double_2, 1.0))
                {
                    return false;
                }
            }
            CloseShapeTool closeShapeTool2 = leadPoint_0.OriginalDrawObject as CloseShapeTool ?? throw new LeadPointFailedException();
            return closeShapeTool2.FamilyId == closeShapeTool.FamilyId;
        }

        private static LeadPoint? Method11(SelectedLeadPoint selectedLeadPoint_0, UpdateLeadPointInput updateLeadPointInput_0)
        {
            return selectedLeadPoint_0 == null
                ? null
                : selectedLeadPoint_0.LeadPoint is not RemnantLeadPoint ? null : LeadPointFactory.RecreateRemnantLead(updateLeadPointInput_0);
        }
    }
}
