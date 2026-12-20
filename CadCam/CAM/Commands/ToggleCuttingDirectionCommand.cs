using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.Canvases;
using MessageBoxIcon = SteelsCAM.CadCam.CommonEnums.MessageBoxIcon;

namespace SteelsCAM.CadCam.Command
{
    public class ToggleCuttingDirectionCommand : BaseCommand
    {
        [CompilerGenerated]
        private CommonEnums.ApplyOperationMode applyOperationMode_0;

        private CommonEnums.ApplyOperationMode ApplyOperationMode
        {
            [CompilerGenerated]
            get
            {
                return applyOperationMode_0;
            }
            [CompilerGenerated]
            set
            {
                applyOperationMode_0 = value;
            }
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
            await HandlePointer(mousePoint, commandSenderType);
        }

        public override async void Execute(UnitPoint mousePoint, List<IDrawObject> hitList, CommandEnums.CommandSenderType commandSenderType)
        {
            await HandlePointer(mousePoint, commandSenderType);
        }

        private async Task HandlePointer(UnitPoint unitPoint_1, CommandEnums.CommandSenderType commandSenderType_0)
        {
            if (CanExecute())
            {
                if (commandSenderType_0 == CommandEnums.CommandSenderType.MouseUp)
                {
                    await ToggleAt(CurrentCanvas, unitPoint_1);
                }
                ShowCommandStatus();
                CurrentCanvas.DoInvalidate();
            }
        }

        private async Task ToggleAt(ICanvas icanvas_0, UnitPoint unitPoint_1)
        {
            CamCanvas wPFCamCanvas = icanvas_0 as CamCanvas;
            try
            {
                RemnantTool remnantTool = null;
                ShapeFinder.Class2133 @class = ShapeFinder.smethod_9(wPFCamCanvas, unitPoint_1);
                if (@class == null)
                {
                    remnantTool = RemnantHelper.smethod_34(wPFCamCanvas, unitPoint_1);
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
                    SelectedLeadPoint selectedLeadPoint = LeadSelectionHelper.GetLeadPointBasedOnLeadDrawingObjects(wPFCamCanvas, unitPoint_1);
                    if (selectedLeadPoint == null)
                    {
                        selectedLeadPoint = LeadSelectionHelper.FindLeadPointBasedOnLeadPointOnly(wPFCamCanvas, wPFCamCanvas.ToolPath, unitPoint_1);
                    }
                    if (selectedLeadPoint == null || selectedLeadPoint.OriginalLeadPoint == null)
                    {
                        await CurrentCanvas.ShowCommandMessage(CommonFunction.GetUIMessage("SHAPE_HAS_NO_LEAD"), CommonFunction.GetUIMessage("GENERATE_TOOLPATH"), MessageBoxIcon.Error);
                        CurrentCanvas.SetCommand(new NoneCommand());
                        return;
                    }
                    LeadHelper.smethod_112(bool_2: false);
                    LeadHelper.smethod_4(bool_2: false, bool_3: true);
                    LeadHelper.InitializeLeadValidationParameters(wPFCamCanvas);
                    await ChangeCuttingDirection(selectedLeadPoint, iDrawObject_, cAMShapeTool_, wPFCamCanvas, boolean_, unitPoint_1, @class.BevelCuttingType_0);
                }
                else if (remnantTool != null)
                {
                    SelectedLeadPoint leadPointBasedOnLeadDrawingObjects = LeadSelectionHelper.GetLeadPointBasedOnLeadDrawingObjects(wPFCamCanvas, unitPoint_1);
                    if (leadPointBasedOnLeadDrawingObjects == null)
                    {
                        await CurrentCanvas.ShowCommandMessage(CommonFunction.GetUIMessage("SHAPE_HAS_NO_LEAD"), CommonFunction.GetUIMessage("GENERATE_TOOLPATH"), MessageBoxIcon.Error);
                        CurrentCanvas.SetCommand(new NoneCommand());
                        return;
                    }
                    LeadHelper.smethod_112(bool_2: false);
                    LeadHelper.smethod_4(bool_2: false, bool_3: true);
                    LeadHelper.InitializeLeadValidationParameters(wPFCamCanvas);
                    method_2(leadPointBasedOnLeadDrawingObjects, remnantTool, wPFCamCanvas, unitPoint_1);
                }
            }
            catch (Exception exception_)
            {
                CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.OperationFailed;
                ExceptionHelper.LogError(exception_);
            }
            CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step2;
        }

        private void method_2(SelectedLeadPoint selectedLeadPoint_0, IDrawObject idrawObject_0, CamCanvas wpfcamCanvas_0, UnitPoint unitPoint_1)
        {
            if (idrawObject_0 == null)
            {
                return;
            }
            CommonEnums.eRotationDirection manualCuttingDirection = selectedLeadPoint_0.OriginalLeadPoint.LeadCuttingDirection.ManualCuttingDirection;
            Configuration configurationSettings = wpfcamCanvas_0.ConfigurationSettings;
            ToolPath toolPath = wpfcamCanvas_0.ToolPath;
            double num = wpfcamCanvas_0.CoOrdinateSys.GetHitWidth();
            if (num > 3.0)
            {
                num = 3.0;
            }
            int index = -1;
            LeadPointValidityInput leadPointValidityInput_ = new(bool_0: true);
            UpdateLeadPointInput updateLeadPointInput = new(idrawObject_0, null, null, leadPointValidityInput_, LeadHelper.WarnLeadIntersectsWithNestedShapes, selectedLeadPoint_0.LeadPoint, unitPoint_1, configurationSettings);
            updateLeadPointInput.ForceChangeCuttingDirection = true;
            updateLeadPointInput.ManualCuttingDirection = manualCuttingDirection;
            updateLeadPointInput.BevelType = selectedLeadPoint_0.Type;
            updateLeadPointInput.LeadObjectCuttingDirection = selectedLeadPoint_0.LeadPoint.LeadCuttingDirection;
            UpdateLeadPointInput updateLeadPointInput_ = updateLeadPointInput;
            LeadPoint leadPoint = null;
            if (selectedLeadPoint_0.OriginalLeadPoint is RemnantLeadPoint)
            {
                index = selectedLeadPoint_0.LeadPointIndex;
                leadPoint = method_11(selectedLeadPoint_0, updateLeadPointInput_);
            }
            if (leadPoint != null)
            {
                wpfcamCanvas_0.DataModel.UndoRedoBuffer.StartNewCommandBunch();
                if (LeadHelper.smethod_1(leadPoint))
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
            }
            CurrentCanvas.SetStatusBarMessage(empty, string_);
        }

        internal async Task ChangeCuttingDirection(SelectedLeadPoint selectedLeadPoint_0, IDrawObject idrawObject_0, CAMShapeTool camshapeTool_0, CamCanvas wpfcamCanvas_0, bool bool_3, UnitPoint unitPoint_1, BevelCuttingType bevelCuttingType_0, ToolPath toolPath_0 = null)
        {
            try
            {
                if (camshapeTool_0 == null || idrawObject_0 == null)
                {
                    return;
                }
                CommonEnums.eRotationDirection manualCuttingDirection = selectedLeadPoint_0.OriginalLeadPoint.LeadCuttingDirection.ManualCuttingDirection;
                Configuration configurationSettings = wpfcamCanvas_0.ConfigurationSettings;
                ToolPath toolPath = toolPath_0 ?? wpfcamCanvas_0.ToolPath;
                double num = wpfcamCanvas_0.CoOrdinateSys.GetHitWidth();
                if (num > 3.0)
                {
                    num = 3.0;
                }
                int index = -1;
                LeadPointValidityInput leadPointValidityInput_ = new(bool_0: true);
                List<CAMShapeTool> list_ = (from cAMShapeTool in wpfcamCanvas_0.GetCurrentCamShapes()
                                            where cAMShapeTool.UniqueID != camshapeTool_0.UniqueID
                                            select cAMShapeTool).ToList();
                UpdateLeadPointInput updateLeadPointInput = new(idrawObject_0, camshapeTool_0, list_, leadPointValidityInput_, LeadHelper.WarnLeadIntersectsWithNestedShapes, selectedLeadPoint_0.LeadPoint, unitPoint_1, configurationSettings);
                updateLeadPointInput.ForceChangeCuttingDirection = true;
                updateLeadPointInput.ManualCuttingDirection = manualCuttingDirection;
                updateLeadPointInput.BevelType = selectedLeadPoint_0.Type;
                updateLeadPointInput.LeadObjectCuttingDirection = selectedLeadPoint_0.LeadPoint.LeadCuttingDirection;
                UpdateLeadPointInput updateLeadPointInput2 = updateLeadPointInput;
                LeadPoint leadPoint = null;
                if (selectedLeadPoint_0.OriginalLeadPoint is CloseShapeLeadPoint)
                {
                    index = selectedLeadPoint_0.LeadPointIndex;
                    leadPoint = method_4(selectedLeadPoint_0, updateLeadPointInput2, num, bool_3);
                }
                else if (selectedLeadPoint_0.OriginalLeadPoint is MicroJointCloseShapeLeadPoint)
                {
                    index = selectedLeadPoint_0.LeadPointIndex;
                    leadPoint = method_5(selectedLeadPoint_0, updateLeadPointInput2);
                }
                else if (selectedLeadPoint_0.OriginalLeadPoint is OpenShapeLeadPoint)
                {
                    index = selectedLeadPoint_0.LeadPointIndex;
                    leadPoint = LeadPointFactory.smethod_5(updateLeadPointInput2, bool_3);
                }
                else if (selectedLeadPoint_0.OriginalLeadPoint is MarkingShapeLeadPoint)
                {
                    index = selectedLeadPoint_0.LeadPointIndex;
                    leadPoint = LeadPointFactory.smethod_2(updateLeadPointInput2, bool_3);
                }
                else if (selectedLeadPoint_0.OriginalLeadPoint is CutEdgeNotCutEdgeCloseShapeLeadPoint)
                {
                    index = selectedLeadPoint_0.LeadPointIndex;
                    leadPoint = method_6(selectedLeadPoint_0, updateLeadPointInput2);
                }
                else if (selectedLeadPoint_0.OriginalLeadPoint is AutoOrderedCommonCutCloseShapeLeadPoint)
                {
                    index = selectedLeadPoint_0.LeadPointIndex;
                    leadPoint = method_7(selectedLeadPoint_0, updateLeadPointInput2, wpfcamCanvas_0);
                }
                else if (selectedLeadPoint_0.OriginalLeadPoint is BevelCloseShapeLeadPoint)
                {
                    index = selectedLeadPoint_0.LeadPointIndex;
                    leadPoint = method_8(selectedLeadPoint_0, updateLeadPointInput2, bool_3);
                }
                else if (selectedLeadPoint_0.OriginalLeadPoint is LastCutCloseShapeLeadPoint)
                {
                    index = selectedLeadPoint_0.LeadPointIndex;
                    updateLeadPointInput2.BevelType = bevelCuttingType_0;
                    leadPoint = method_9(selectedLeadPoint_0, updateLeadPointInput2);
                }
                LeadHelper.smethod_5(wpfcamCanvas_0);
                if (updateLeadPointInput2.IsValid != true)
                {
                    CAxisHelper.ShowInvalidCAxisWarningMessage(CurrentCanvas);
                }
                if (leadPoint == null)
                {
                    return;
                }
                CommonEnums.ApplyOperationMode mode = await wpfcamCanvas_0.SelectPartScope(ApplyOperationMode);
                if (mode == CommonEnums.ApplyOperationMode.Cancel)
                {
                    return;
                }

                ApplyOperationMode = mode;
                if (mode == CommonEnums.ApplyOperationMode.OnlyCurrentPart && !LeadHelper.smethod_1(leadPoint))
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
                        method_10(wpfcamCanvas_0, selectedLeadPoint_0, updateLeadPointInput2, bool_3: true);
                        break;
                    case CommonEnums.ApplyOperationMode.AllIdenticalParts:
                        toolPath[index] = leadPoint;
                        method_10(wpfcamCanvas_0, selectedLeadPoint_0, updateLeadPointInput2, bool_3: false);
                        break;
                }
                wpfcamCanvas_0.DataModel.UndoRedoBuffer.CompleteCommandBunch();
            }
            catch (Exception exception_)
            {
                await CurrentCanvas.ShowCommandMessage(Localization.LocalizedText.Get("Cam.CuttingDirectionChangeFailed"), Localization.LocalizedText.Get("Common.OperationFailed"), MessageBoxIcon.Error);
                ExceptionHelper.LogError(exception_);
            }
        }

        private LeadPoint method_3(CamCanvas wpfcamCanvas_0, int int_0, LeadPoint leadPoint_0, SelectedLeadPoint selectedLeadPoint_0, UpdateLeadPointInput updateLeadPointInput_0, bool bool_3, double double_0 = 3.0)
        {
            LeadPoint result = null;
            SelectedLeadPoint selectedLeadPoint = new();
            selectedLeadPoint.LeadPoint = leadPoint_0;
            selectedLeadPoint.LeadPointIndex = int_0;
            selectedLeadPoint.ChildLeadPointIndex = (selectedLeadPoint_0.OriginalChildLeadPoint != null) ? selectedLeadPoint_0.ChildLeadPointIndex : (-1);
            SelectedLeadPoint selectedLeadPoint2 = selectedLeadPoint;
            if (leadPoint_0 is CloseShapeLeadPoint)
            {
                IDrawObject targetShape = (!bool_3) ? leadPoint_0.CamShape.CAMShapeParam.ClosedShapeOuterLayer : leadPoint_0.OriginalDrawObject;
                updateLeadPointInput_0.TargetShape = targetShape;
                result = method_4(selectedLeadPoint2, updateLeadPointInput_0, double_0, bool_3);
            }
            else if (leadPoint_0 is MicroJointCloseShapeLeadPoint)
            {
                int childLeadPointIndex = selectedLeadPoint_0.ChildLeadPointIndex;
                if (childLeadPointIndex == -1)
                {
                    return null;
                }
                IDrawObject targetShape2 = (!bool_3) ? leadPoint_0.CamShape.CAMShapeParam.ClosedShapeOuterLayer : leadPoint_0.OriginalDrawObject;
                updateLeadPointInput_0.TargetShape = targetShape2;
                selectedLeadPoint2.ChildLeadPoint = (leadPoint_0 as MicroJointCloseShapeLeadPoint).MicroJointLeadPoints[childLeadPointIndex].Clone() as MicroJointLeadPoint;
                result = method_5(selectedLeadPoint2, updateLeadPointInput_0);
            }
            else if (leadPoint_0 is OpenShapeLeadPoint)
            {
                IDrawObject targetShape3 = (!bool_3) ? leadPoint_0.CamShape.CAMShapeParam.ClosedShapeOuterLayer : leadPoint_0.OriginalDrawObject;
                updateLeadPointInput_0.TargetShape = targetShape3;
                result = LeadPointFactory.smethod_5(updateLeadPointInput_0, bool_3);
            }
            else if (leadPoint_0 is MarkingShapeLeadPoint)
            {
                IDrawObject targetShape4 = (!bool_3) ? leadPoint_0.CamShape.CAMShapeParam.ClosedShapeOuterLayer : leadPoint_0.OriginalDrawObject;
                updateLeadPointInput_0.TargetShape = targetShape4;
                result = LeadPointFactory.smethod_2(updateLeadPointInput_0, bool_3);
            }
            else if (leadPoint_0 is CutEdgeNotCutEdgeCloseShapeLeadPoint)
            {
                int childLeadPointIndex2 = selectedLeadPoint_0.ChildLeadPointIndex;
                if (childLeadPointIndex2 == -1)
                {
                    return null;
                }
                selectedLeadPoint2.ChildLeadPoint = (leadPoint_0 as CutEdgeNotCutEdgeCloseShapeLeadPoint).CutEdgeNotCutEdgeLeadPoints[childLeadPointIndex2].Clone() as CutEdgeNotCutEdgeLeadPoint;
                result = method_6(selectedLeadPoint2, updateLeadPointInput_0);
            }
            else if (leadPoint_0 is AutoOrderedCommonCutCloseShapeLeadPoint)
            {
                int childLeadPointIndex3 = selectedLeadPoint_0.ChildLeadPointIndex;
                if (childLeadPointIndex3 == -1)
                {
                    return null;
                }
                selectedLeadPoint2.ChildLeadPoint = (leadPoint_0 as AutoOrderedCommonCutCloseShapeLeadPoint).AutoOrderedCommonCutLeadPoints[childLeadPointIndex3].Clone() as AutoOrderedCommonCutLeadPoint;
                result = method_7(selectedLeadPoint2, updateLeadPointInput_0, wpfcamCanvas_0);
            }
            else if (leadPoint_0 is BevelCloseShapeLeadPoint)
            {
                int childLeadPointIndex4 = selectedLeadPoint_0.ChildLeadPointIndex;
                if (childLeadPointIndex4 == -1)
                {
                    return null;
                }
                selectedLeadPoint2.ChildLeadPoint = (leadPoint_0 as BevelCloseShapeLeadPoint).BevelLeadPoints[childLeadPointIndex4].Clone() as BevelLeadPoint;
                IDrawObject targetShape5 = (!bool_3) ? leadPoint_0.CamShape.CAMShapeParam.ClosedShapeOuterLayer : leadPoint_0.OriginalDrawObject;
                updateLeadPointInput_0.TargetShape = targetShape5;
                result = method_8(selectedLeadPoint2, updateLeadPointInput_0, bool_3);
            }
            else if (leadPoint_0 is LastCutCloseShapeLeadPoint)
            {
                int childLeadPointIndex5 = selectedLeadPoint_0.ChildLeadPointIndex;
                if (childLeadPointIndex5 == -1)
                {
                    return null;
                }
                selectedLeadPoint2.ChildLeadPoint = (leadPoint_0 as LastCutCloseShapeLeadPoint).LastCutEdgeLeadPoints[childLeadPointIndex5].Clone() as LastCutEdgeLeadPoint;
                selectedLeadPoint2.OriginalChildLeadPoint = (leadPoint_0 as LastCutCloseShapeLeadPoint).LastCutEdgeLeadPoints[childLeadPointIndex5];
                IDrawObject targetShape6 = (!bool_3) ? leadPoint_0.CamShape.CAMShapeParam.ClosedShapeOuterLayer : leadPoint_0.OriginalDrawObject;
                updateLeadPointInput_0.TargetShape = targetShape6;
                result = method_9(selectedLeadPoint2, updateLeadPointInput_0);
            }
            return result;
        }

        private LeadPoint method_4(SelectedLeadPoint selectedLeadPoint_0, UpdateLeadPointInput updateLeadPointInput_0, double double_0, bool bool_3)
        {
            if (selectedLeadPoint_0 == null)
            {
                return null;
            }
            if (!(selectedLeadPoint_0.LeadPoint is CloseShapeLeadPoint))
            {
                return null;
            }
            return LeadPointFactory.smethod_15(updateLeadPointInput_0, double_0, bool_3);
        }

        private LeadPoint method_5(SelectedLeadPoint selectedLeadPoint_0, UpdateLeadPointInput updateLeadPointInput_0)
        {
            if (selectedLeadPoint_0 == null)
            {
                return null;
            }
            if (!(selectedLeadPoint_0.LeadPoint is MicroJointCloseShapeLeadPoint))
            {
                return null;
            }
            MicroJointCloseShapeLeadPoint microJointCloseShapeLeadPoint = selectedLeadPoint_0.LeadPoint as MicroJointCloseShapeLeadPoint;
            int childLeadPointIndex = selectedLeadPoint_0.ChildLeadPointIndex;
            LeadPoint childLeadPoint = selectedLeadPoint_0.ChildLeadPoint;
            CloseShapeTool closeShapeTool = ShapeHelper.CloneCloseShapeWithSameId(updateLeadPointInput_0.TargetShape as CloseShapeTool);
            updateLeadPointInput_0.OldLeadPoint = childLeadPoint;
            updateLeadPointInput_0.LeadObjectCuttingDirection = childLeadPoint.LeadCuttingDirection;
            List<IDrawObject> list_ = ShapeHelper.ConvertArcToCurve(childLeadPoint.DrawObjects.CloneWithSameId());
            CloseShapeTool closeShapeTool2 = CloseShapeTool.CreateCloseShapeFromShapes(list_);
            closeShapeTool2.IsOuterShape = closeShapeTool.IsOuterShape;
            updateLeadPointInput_0.TargetShape = closeShapeTool2;
            if (LeadPointFactory.smethod_46(updateLeadPointInput_0, closeShapeTool) is MicroJointLeadPoint item)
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

        private LeadPoint method_6(SelectedLeadPoint selectedLeadPoint_0, UpdateLeadPointInput updateLeadPointInput_0)
        {
            if (selectedLeadPoint_0 == null)
            {
                return null;
            }
            if (!(selectedLeadPoint_0.LeadPoint is CutEdgeNotCutEdgeCloseShapeLeadPoint))
            {
                return null;
            }
            CutEdgeNotCutEdgeCloseShapeLeadPoint cutEdgeNotCutEdgeCloseShapeLeadPoint = selectedLeadPoint_0.LeadPoint as CutEdgeNotCutEdgeCloseShapeLeadPoint;
            int childLeadPointIndex = selectedLeadPoint_0.ChildLeadPointIndex;
            LeadPoint childLeadPoint = selectedLeadPoint_0.ChildLeadPoint;
            CloseShapeTool closeShapeTool = ShapeHelper.CloneCloseShapeWithSameId(cutEdgeNotCutEdgeCloseShapeLeadPoint.OriginalSideCloseShape, bool_0: true);
            bool flag = MicroJointHelper.HasMicroJoint(closeShapeTool);
            bool flag2 = CommonCutHelper.HasCommonCut(closeShapeTool);
            List<IDrawObject> list = new();
            list = (!flag2) ? childLeadPoint.DrawObjects.CloneWithSameId() : (childLeadPoint.OriginalDrawObject as CloseShapeTool).CloseShapeParam.DrawingObjects.CloneWithSameId();
            if (childLeadPoint.DrawObjects.Any((IDrawObject idrawObject_0) => idrawObject_0.ObjectType == CommonEnums.eShape.Arc))
            {
                list = ShapeHelper.ConvertArcToCurve(list);
            }
            CloseShapeTool closeShapeTool2 = CloseShapeTool.CreateCloseShapeFromShapes(list);
            closeShapeTool2.IsOuterShape = closeShapeTool.IsOuterShape;
            closeShapeTool2.OperationMode = new OperationInfo(closeShapeTool.OperationMode.Mode);
            NewLeadPointInput newLeadPointInput = new(closeShapeTool2, updateLeadPointInput_0.TargetCamShape, updateLeadPointInput_0.NestedShapes, updateLeadPointInput_0.Validity, updateLeadPointInput_0.WarnIntersectionAction, updateLeadPointInput_0.Configuration);
            newLeadPointInput.LeadObjectCuttingDirection = childLeadPoint.LeadCuttingDirection;
            newLeadPointInput.OriginalSideCloseShape = cutEdgeNotCutEdgeCloseShapeLeadPoint.OriginalSideCloseShape;
            NewLeadPointInput newLeadPointInput_ = newLeadPointInput;
            if (LeadPointFactory.smethod_39(newLeadPointInput_, childLeadPoint, flag, flag2) is CutEdgeNotCutEdgeLeadPoint cutEdgeNotCutEdgeLeadPoint)
            {
                cutEdgeNotCutEdgeLeadPoint.SetLeadObject();
                cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints.RemoveAt(childLeadPointIndex);
                cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints.Insert(childLeadPointIndex, cutEdgeNotCutEdgeLeadPoint);
                if (!flag2)
                {
                    LeadPoint leadPoint_ = cutEdgeNotCutEdgeLeadPoint;
                    if (!cutEdgeNotCutEdgeCloseShapeLeadPoint.IsValidLeadPoints(cutEdgeNotCutEdgeLeadPoint.OriginalSideCloseShape, ref leadPoint_, leadPoint_.IsOuterLead ? (!leadPoint_.IsOuterLead) : leadPoint_.IsOuterLead))
                    {
                        LeadHelper.smethod_4(bool_2: true);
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

        private LeadPoint method_7(SelectedLeadPoint selectedLeadPoint_0, UpdateLeadPointInput updateLeadPointInput_0, CamCanvas wpfcamCanvas_0)
        {
            if (selectedLeadPoint_0 == null)
            {
                return null;
            }
            AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint = selectedLeadPoint_0.LeadPoint as AutoOrderedCommonCutCloseShapeLeadPoint;
            int childLeadPointIndex = selectedLeadPoint_0.ChildLeadPointIndex;
            AutoOrderedCommonCutLeadPoint autoOrderedCommonCutLeadPoint = selectedLeadPoint_0.ChildLeadPoint as AutoOrderedCommonCutLeadPoint;
            CloseShapeTool closeShapeTool = autoOrderedCommonCutLeadPoint.OriginalDrawObject.CloneDrawingObjectWithSameId() as CloseShapeTool;
            if (autoOrderedCommonCutLeadPoint.OriginalDrawObject.OperationMode.Mode == CommonEnums.eOperationMode.CommonCutConsider)
            {
                closeShapeTool.OperationMode = new OperationInfo(autoOrderedCommonCutLeadPoint.OriginalDrawObject.OperationMode.Mode);
            }
            else
            {
                closeShapeTool.OperationMode = new OperationInfo(autoOrderedCommonCutLeadPoint.OperationMode);
            }
            List<CAMShapeTool> currentCamShapes = wpfcamCanvas_0.GetCurrentCamShapes();
            List<CAMShapeTool> source = currentCamShapes.Where((CAMShapeTool camshapeTool_0) => camshapeTool_0.CommoncutGroupId == updateLeadPointInput_0.TargetCamShape.CommoncutGroupId).ToList();
            List<CloseShapeTool> source2 = source.Select((CAMShapeTool camshapeTool_0) => camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer).ToList();
            List<IDrawObject> list_ = source2.SelectMany((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.CloseShapeParam.DrawingObjects.Where((IDrawObject idrawObject_0) => idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.MicroJoint).ToList()).ToList();
            NewLeadPointInput newLeadPointInput = new(closeShapeTool, updateLeadPointInput_0.TargetCamShape, updateLeadPointInput_0.NestedShapes, updateLeadPointInput_0.Validity, updateLeadPointInput_0.WarnIntersectionAction, updateLeadPointInput_0.Configuration);
            newLeadPointInput.LeadObjectCuttingDirection = autoOrderedCommonCutLeadPoint.LeadCuttingDirection;
            newLeadPointInput.OriginalSideCloseShape = autoOrderedCommonCutLeadPoint.OriginalSideCloseShape;
            if (LeadPointFactory.smethod_22(newLeadPointInput, selectedLeadPoint_0.ChildLeadPoint, autoOrderedCommonCutCloseShapeLeadPoint.IsSliceCut, autoOrderedCommonCutCloseShapeLeadPoint, autoOrderedCommonCutLeadPoint.OriginalDrawObject, list_) is AutoOrderedCommonCutLeadPoint autoOrderedCommonCutLeadPoint2)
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

        private LeadPoint method_8(SelectedLeadPoint selectedLeadPoint_0, UpdateLeadPointInput updateLeadPointInput_0, bool bool_3)
        {
            if (selectedLeadPoint_0 == null)
            {
                return null;
            }
            if (!(selectedLeadPoint_0.LeadPoint is BevelCloseShapeLeadPoint))
            {
                return null;
            }
            BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint = selectedLeadPoint_0.LeadPoint as BevelCloseShapeLeadPoint;
            int childLeadPointIndex = selectedLeadPoint_0.ChildLeadPointIndex;
            BevelLeadPoint bevelLeadPoint = selectedLeadPoint_0.ChildLeadPoint as BevelLeadPoint;
            CloseShapeTool idrawObject_ = updateLeadPointInput_0.TargetShape as CloseShapeTool;
            if (!bool_3)
            {
                if (bevelLeadPoint.Type == BevelCuttingType.Bottom)
                {
                    idrawObject_ = updateLeadPointInput_0.TargetCamShape.CAMShapeParam.ClosedShapeOuterLayer.BottomBevelCloseShape;
                }
                else if (bevelLeadPoint.Type == BevelCuttingType.Top)
                {
                    idrawObject_ = updateLeadPointInput_0.TargetCamShape.CAMShapeParam.ClosedShapeOuterLayer.TopBevelCloseShape;
                }
            }
            UpdateLeadPointInput updateLeadPointInput = new(idrawObject_, updateLeadPointInput_0.TargetCamShape, updateLeadPointInput_0.NestedShapes, updateLeadPointInput_0.Validity, updateLeadPointInput_0.WarnIntersectionAction, bevelLeadPoint, UnitPoint.Null, updateLeadPointInput_0.Configuration);
            updateLeadPointInput.BevelType = bevelLeadPoint.Type;
            updateLeadPointInput.OriginalSideCloseShape = bevelLeadPoint.OriginalSideCloseShape;
            updateLeadPointInput.LeadObjectCuttingDirection = bevelLeadPoint.LeadCuttingDirection;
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
            if (LeadPointFactory.smethod_32(updateLeadPointInput_0, bevelLeadPoint.OriginalDrawObject, flag, bool_1: false) is BevelLeadPoint bevelLeadPoint2)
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

        private LeadPoint method_9(SelectedLeadPoint selectedLeadPoint_0, UpdateLeadPointInput updateLeadPointInput_0)
        {
            if (selectedLeadPoint_0 == null)
            {
                return null;
            }
            LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint = selectedLeadPoint_0.LeadPoint as LastCutCloseShapeLeadPoint;
            int childLeadPointIndex = selectedLeadPoint_0.ChildLeadPointIndex;
            LastCutEdgeLeadPoint lastCutEdgeLeadPoint = selectedLeadPoint_0.ChildLeadPoint as LastCutEdgeLeadPoint;
            CloseShapeTool closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(lastCutEdgeLeadPoint.DrawObjects, bool_0: true);
            if (closeShapeTool == null)
            {
                return null;
            }
            CloseShapeTool originalTargetCloseShape = (selectedLeadPoint_0.OriginalChildLeadPoint as LastCutEdgeLeadPoint).OriginalTargetCloseShape;
            if (originalTargetCloseShape != null)
            {
                closeShapeTool.FamilyId = originalTargetCloseShape.FamilyId;
            }
            CloseShapeTool originalSideCloseShape = lastCutEdgeLeadPoint.OriginalSideCloseShape;
            closeShapeTool.IsOuterShape = originalSideCloseShape.IsOuterShape;
            NewLeadPointInput newLeadPointInput = new(closeShapeTool, updateLeadPointInput_0.TargetCamShape, updateLeadPointInput_0.NestedShapes, updateLeadPointInput_0.Validity, updateLeadPointInput_0.WarnIntersectionAction, updateLeadPointInput_0.Configuration);
            newLeadPointInput.ForceChangeCuttingDirection = true;
            newLeadPointInput.OriginalSideCloseShape = lastCutEdgeLeadPoint.OriginalSideCloseShape;
            newLeadPointInput.BevelType = updateLeadPointInput_0.BevelType;
            bool flag = false;
            bool flag2 = false;
            MicroJointHelper.HasMicroJoint(originalSideCloseShape);
            bool flag3;
            if (!(flag3 = BevelShapeHelper.IsBevelAppliedOnEdges(originalSideCloseShape)))
            {
                flag3 = BevelShapeHelper.IsBevelExistOnEdgesOnly(originalSideCloseShape, BevelCuttingType.Top);
            }
            if (flag3 && originalSideCloseShape.IsOuterShape)
            {
                flag = LeadPoint.smethod_3(originalSideCloseShape);
            }
            if (flag3 && !flag)
            {
                flag2 = true;
            }

            if (LeadPointFactory.smethod_36(newLeadPointInput, closeShapeTool, lastCutEdgeLeadPoint, flag2) is LastCutEdgeLeadPoint lastCutEdgeLeadPoint3)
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

        public bool ModifyInnerLeadPoints(CamCanvas wpfcamCanvas_0, List<CloseShapeTool> list_0, UpdateLeadPointInput updateLeadPointInput_0, SelectedLeadPoint selectedLeadPoint_0, bool bool_3)
        {
            int num = -1;
            bool result = false;
            ToolPath toolPath = wpfcamCanvas_0.ToolPath;
            if (list_0 == null)
            {
                return true;
            }
            foreach (CloseShapeTool item in list_0)
            {
                LeadPoint leadPoint_0 = item.LeadPoint;
                num = toolPath.IndexOf(leadPoint_0);
                if (!num.Equals(-1))
                {
                    LeadPoint leadPoint = leadPoint_0.Clone() as LeadPoint;
                    _ = (leadPoint_0.OriginalDrawObject as CloseShapeTool).IsOuterShape;
                    updateLeadPointInput_0.OldLeadPoint = leadPoint;
                    updateLeadPointInput_0.TargetCamShape = leadPoint_0.CamShape;
                    updateLeadPointInput_0.NestedShapes = (from camshapeTool_0 in wpfcamCanvas_0.GetCurrentCamShapes()
                                                           where camshapeTool_0.UniqueID != leadPoint_0.CamShape.UniqueID
                                                           select camshapeTool_0).ToList();
                    updateLeadPointInput_0.TargetShape = null;
                    updateLeadPointInput_0.LeadObjectCuttingDirection = leadPoint.LeadCuttingDirection;
                    LeadPoint leadPoint2 = method_3(wpfcamCanvas_0, num, leadPoint, selectedLeadPoint_0, updateLeadPointInput_0, bool_3);
                    if (leadPoint2 == null || !LeadHelper.smethod_1(leadPoint2))
                    {
                        continue;
                    }
                    toolPath[num] = leadPoint2;
                }
                result = true;
            }
            return result;
        }

        private bool method_10(CamCanvas wpfcamCanvas_0, SelectedLeadPoint selectedLeadPoint_0, UpdateLeadPointInput updateLeadPointInput_0, bool bool_3)
        {
            bool flag = false;
            ToolPath toolPath = wpfcamCanvas_0.ToolPath;
            CAMShapeTool camShape = selectedLeadPoint_0.OriginalLeadPoint.CamShape;
            CloseShapeTool closeShapeTool = selectedLeadPoint_0.OriginalLeadPoint.OriginalDrawObject as CloseShapeTool;
            bool bool_4 = !closeShapeTool.IsOuterShape;
            List<CloseShapeTool> list_ = ShapeHelper.smethod_72(camShape, closeShapeTool, selectedLeadPoint_0.Type);
            flag = ModifyInnerLeadPoints(wpfcamCanvas_0, list_, updateLeadPointInput_0, selectedLeadPoint_0, bool_4);
            int num = -1;
            num = -1;
            new Dictionary<CAMShapeTool, string>();
            try
            {
                foreach (LeadPoint leadPoint_0 in toolPath.ToList())
                {
                    if (ReferenceEquals(leadPoint_0, selectedLeadPoint_0) || !smethod_0(selectedLeadPoint_0, leadPoint_0, bool_3))
                    {
                        continue;
                    }
                    num = toolPath.IndexOf(leadPoint_0);
                    if (!num.Equals(-1))
                    {
                        LeadPoint leadPoint = leadPoint_0.Clone() as LeadPoint;
                        CloseShapeTool closeShapeTool2 = leadPoint_0.OriginalDrawObject as CloseShapeTool;
                        _ = closeShapeTool2.IsOuterShape;
                        updateLeadPointInput_0.OldLeadPoint = leadPoint;
                        updateLeadPointInput_0.TargetCamShape = leadPoint.CamShape;
                        updateLeadPointInput_0.NestedShapes = (from camshapeTool_0 in wpfcamCanvas_0.GetCurrentCamShapes()
                                                               where camshapeTool_0.UniqueID != leadPoint_0.CamShape.UniqueID
                                                               select camshapeTool_0).ToList();
                        updateLeadPointInput_0.TargetShape = null;
                        updateLeadPointInput_0.LeadObjectCuttingDirection = leadPoint.LeadCuttingDirection;
                        LeadPoint leadPoint2 = method_3(wpfcamCanvas_0, num, leadPoint, selectedLeadPoint_0, updateLeadPointInput_0, bool_4);
                        if (leadPoint2 == null || !LeadHelper.smethod_1(leadPoint2))
                        {
                            continue;
                        }
                        toolPath[num] = leadPoint2;
                        List<CloseShapeTool> list_2 = ShapeHelper.smethod_72(leadPoint.CamShape, closeShapeTool2, selectedLeadPoint_0.Type);
                        flag = ModifyInnerLeadPoints(wpfcamCanvas_0, list_2, updateLeadPointInput_0, selectedLeadPoint_0, bool_4);
                        ShapeHelper.smethod_79(list_2);
                    }
                    flag = true;
                }
            }
            catch (Exception exception_)
            {
                ExceptionHelper.LogError("Error occured while modifying leadpoint index-> " + num, exception_);
            }
            return flag;
        }

        private static bool smethod_0(SelectedLeadPoint selectedLeadPoint_0, LeadPoint leadPoint_0, bool bool_3)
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
            if (LeadHelper.smethod_89(selectedLeadPoint_0.OriginalLeadPoint) != LeadHelper.smethod_89(leadPoint_0))
            {
                return false;
            }
            CAMShapeTool camShape = selectedLeadPoint_0.OriginalLeadPoint.CamShape;
            CloseShapeTool closeShapeTool = selectedLeadPoint_0.OriginalLeadPoint.OriginalDrawObject as CloseShapeTool;
            if (camShape == leadPoint_0.CamShape)
            {
                return false;
            }
            if (bool_3)
            {
                double double_ = leadPoint_0.CamShape.RotationAngle % 360.0;
                double double_2 = camShape.RotationAngle % 360.0;
                if (!double_.EqualsInPrecision(double_2, 1.0))
                {
                    return false;
                }
            }
            CloseShapeTool closeShapeTool2 = leadPoint_0.OriginalDrawObject as CloseShapeTool;
            if (closeShapeTool2.FamilyId != closeShapeTool.FamilyId)
            {
                return false;
            }
            return true;
        }

        private LeadPoint method_11(SelectedLeadPoint selectedLeadPoint_0, UpdateLeadPointInput updateLeadPointInput_0)
        {
            if (selectedLeadPoint_0 == null)
            {
                return null;
            }
            if (!(selectedLeadPoint_0.LeadPoint is RemnantLeadPoint))
            {
                return null;
            }
            return LeadPointFactory.smethod_41(updateLeadPointInput_0);
        }
    }
}
