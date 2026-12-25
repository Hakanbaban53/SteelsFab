using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Diagnostics;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SteelsFab.CadCam.CAM.Lead;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAM.Commands
{
    internal class DeleteLeadInLeadOutCommand : BaseCommand
    {
        private CommonEnums.ApplyOperationMode MApplyOperationMode { get; set; }

        public DeleteLeadInLeadOutCommand()
        {
            CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
        }

        public override async void Execute(UnitPoint mousePoint, CommandEnums.CommandSenderType commandSenderType)
        {
            ShowCommandStatus();
            if (CanExecute() && commandSenderType == CommandEnums.CommandSenderType.MouseDown)
            {
                MousePoint = mousePoint;
                if (CurrentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step1)
                {
                    await DeleteAt(mousePoint).ConfigureAwait(true);
                }
            }
        }

        public override void ShowCommandStatus()
        {
            ShowStepStatus(null,
                (CommandEnums.CommandStatusExtended.Step1, "CLICK_ON_LEAD_IN_LEAD_OUT_TO_DELETE"),
                (CommandEnums.CommandStatusExtended.Step2, "SELECT_APPLICATION_ON_THE_WINDOW"));
        }

        private async Task DeleteAt(UnitPoint unitPoint)
        {
            if (CurrentCanvas is not CamCanvas wPFCamCanvas)
            {
                return;
            }
            SelectedLeadPoint? leadPoint = LeadSelectionHelper.GetLeadPoint(wPFCamCanvas, unitPoint);
            if (leadPoint == null)
            {
                return;
            }
            ShowCommandStatus(CommandEnums.CommandStatusExtended.Step2);
            CommonEnums.ApplyOperationMode applyOperationMode = await wPFCamCanvas.SelectPartScope(MApplyOperationMode).ConfigureAwait(true);
            if (applyOperationMode == CommonEnums.ApplyOperationMode.Cancel)
            {
                ShowCommandStatus(CommandEnums.CommandStatusExtended.Step1);
                return;
            }
            ShowCommandStatus(CommandEnums.CommandStatusExtended.Step1);
            MApplyOperationMode = applyOperationMode;
            wPFCamCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            switch (MApplyOperationMode)
            {
                case CommonEnums.ApplyOperationMode.OnlyCurrentPart:
                    Method7(wPFCamCanvas, leadPoint);
                    break;
                case CommonEnums.ApplyOperationMode.SamePositionParts:
                    {
                        bool flag = false;
                        if (leadPoint.OriginalLeadPoint is AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint)
                        {
                            flag = autoOrderedCommonCutCloseShapeLeadPoint.IsSliceCut;
                        }
                        if (!flag)
                        {
                            Method_1(wPFCamCanvas, leadPoint, bool_3: true);
                        }
                        else
                        {
                            Method3(wPFCamCanvas, leadPoint, bool_3: true);
                        }
                        break;
                    }
                case CommonEnums.ApplyOperationMode.AllIdenticalParts:
                    {
                        bool flag = false;
                        if (leadPoint.OriginalLeadPoint is AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint)
                        {
                            flag = autoOrderedCommonCutCloseShapeLeadPoint.IsSliceCut;
                        }
                        if (!flag)
                        {
                            Method_1(wPFCamCanvas, leadPoint, bool_3: false);
                        }
                        else
                        {
                            Method3(wPFCamCanvas, leadPoint, bool_3: false);
                        }
                        break;
                    }
                case CommonEnums.ApplyOperationMode.Cancel:
                default:
                    break;
            }
            wPFCamCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
        }

        private static void Method_1(CamCanvas camCanvas, SelectedLeadPoint selectedLeadPoint_0, bool bool_3)
        {
            Method7(camCanvas, selectedLeadPoint_0);
            ToolPath toolPath = camCanvas.ToolPath;
            CAMShapeTool camShape = selectedLeadPoint_0.OriginalLeadPoint.RequireCamShape();
            CloseShapeTool closeShapeTool = selectedLeadPoint_0.OriginalLeadPoint.RequireOriginalDrawObject() as CloseShapeTool ?? throw new LeadPointFailedException();
            List<CloseShapeTool>? list_ = ShapeHelper.GetOtherInnerContours(camShape, closeShapeTool, selectedLeadPoint_0.Type);
            Method6(camCanvas, toolPath, list_, selectedLeadPoint_0);
            foreach (LeadPoint item in toolPath.ToList())
            {
                if (item is OriginLeadPoint || item is RemnantLeadPoint || selectedLeadPoint_0.Type != item.Type || LeadHelper.GetLeadPointType(selectedLeadPoint_0.OriginalLeadPoint) != LeadHelper.GetLeadPointType(item) || camShape == item.CamShape)
                {
                    continue;
                }
                if (bool_3)
                {
                    double double_ = item.RequireCamShape().RotationAngle % 360.0;
                    double double_2 = camShape.RotationAngle % 360.0;
                    if (!double_.EqualsInPrecision(double_2, 1.0))
                    {
                        continue;
                    }
                }
                if (item.RequireOriginalDrawObject().FamilyId == closeShapeTool.FamilyId)
                {
                    item.RequireCamShape().UpdateMeasurementsAndLocation();
                    SelectedLeadPoint? selectedLeadPoint = LeadSelectionHelper.ConvertLeadPointToSelectedLeadPoint(selectedLeadPoint_0, item, toolPath, camCanvas);
                    if (selectedLeadPoint != null && !selectedLeadPoint.LeadPointIndex.Equals(-1) && list_ != null)
                    {
                        Method7(camCanvas, selectedLeadPoint);
                        List<CloseShapeTool>? closeShapes = ShapeHelper.ApplyRotationToInnerContours(item.RequireCamShape(), list_, selectedLeadPoint_0.Type);
                        Method6(camCanvas, toolPath, closeShapes, selectedLeadPoint_0);
                        ShapeHelper.ResetRotationAngles(closeShapes);
                    }
                }
            }
            ShapeHelper.ResetRotationAngles(list_);
        }

        private static void Method3(CamCanvas camCanvas, SelectedLeadPoint selectedLeadPoint, bool bool_3)
        {
            ToolPath toolPath = camCanvas.ToolPath;
            CAMShapeTool camShape = selectedLeadPoint.OriginalLeadPoint.RequireCamShape();
            List<AutoOrderedCommonCutCloseShapeLeadPoint> source = [.. from autoOrderedCommonCutCloseShapeLeadPoint_0 in toolPath.OfType<AutoOrderedCommonCutCloseShapeLeadPoint>()
                                                                    where autoOrderedCommonCutCloseShapeLeadPoint_0.IsSliceCut
                                                                    select autoOrderedCommonCutCloseShapeLeadPoint_0];
            List<List<AutoOrderedCommonCutCloseShapeLeadPoint>> list = [.. from autoOrderedCommonCutCloseShapeLeadPoint_0 in source
                                                                        group autoOrderedCommonCutCloseShapeLeadPoint_0 by autoOrderedCommonCutCloseShapeLeadPoint_0.RequireCamShape().CommoncutGroupId into igrouping_0
                                                                        select igrouping_0.ToList()];
            if (list == null || list.Count == 0)
            {
                return;
            }
            if (selectedLeadPoint.LeadPoint is not AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint
                || selectedLeadPoint.ChildLeadPoint is not AutoOrderedCommonCutLeadPoint autoOrderedCommonCutLeadPoint)
            {
                return;
            }
            List<int> list2 = [];
            if (!autoOrderedCommonCutLeadPoint.IsOuterLead)
            {
                list2.Add(selectedLeadPoint.ChildLeadPointIndex);
                for (int num = 0; num < autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints.Count; num++)
                {
                    AutoOrderedCommonCutLeadPoint autoOrderedCommonCutLeadPoint2 = autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints[num];
                    if (autoOrderedCommonCutLeadPoint2 != null && autoOrderedCommonCutLeadPoint2 != autoOrderedCommonCutLeadPoint && autoOrderedCommonCutLeadPoint2.IsOuterLead == autoOrderedCommonCutLeadPoint.IsOuterLead && ShapeHelper.SharesAnyFamily(autoOrderedCommonCutLeadPoint.OriginalDrawObject as CloseShapeTool, autoOrderedCommonCutLeadPoint2.OriginalDrawObject as CloseShapeTool))
                    {
                        list2.Add(num);
                    }
                }
            }
            else
            {
                list2.Add(selectedLeadPoint.ChildLeadPointIndex);
            }
            if (list2 != null && list2.Count > 0)
            {
                Method4(camCanvas, toolPath, selectedLeadPoint.OriginalLeadPoint as AutoOrderedCommonCutCloseShapeLeadPoint, autoOrderedCommonCutCloseShapeLeadPoint, !selectedLeadPoint.IsLeadOutSelected, selectedLeadPoint.LeadPointIndex, list2);
            }
            list2 = [];
            for (int num2 = 0; num2 < list.Count; num2++)
            {
                List<AutoOrderedCommonCutCloseShapeLeadPoint> autoOrderedCommonCutCloseShapeLeadPoints = list[num2];
                if (autoOrderedCommonCutCloseShapeLeadPoints == null || autoOrderedCommonCutCloseShapeLeadPoints.Count == 0)
                {
                    continue;
                }
                AutoOrderedCommonCutCloseShapeLeadPoint? autoOrderedCommonCutCloseShapeLeadPoint2 = autoOrderedCommonCutCloseShapeLeadPoints.FirstOrDefault();
                if (autoOrderedCommonCutCloseShapeLeadPoint2 == null || camShape.CommoncutGroupId == autoOrderedCommonCutCloseShapeLeadPoint2.RequireCamShape().CommoncutGroupId)
                {
                    continue;
                }
                int autoOrderedCommonCutCloseShapeLeadPoint2Index = toolPath.IndexOf(autoOrderedCommonCutCloseShapeLeadPoint2);
                if (autoOrderedCommonCutCloseShapeLeadPoint2Index < 0 || (bool_3 && !ShapeHelper.HasSameRotation(camShape, autoOrderedCommonCutCloseShapeLeadPoint2.RequireCamShape())) || autoOrderedCommonCutCloseShapeLeadPoint2.Clone() is not AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint3)
                {
                    continue;
                }
                autoOrderedCommonCutCloseShapeLeadPoint3.RequireCamShape().UpdateMeasurementsAndLocation();
                for (int num4 = 0; num4 < autoOrderedCommonCutCloseShapeLeadPoint3.AutoOrderedCommonCutLeadPoints.Count; num4++)
                {
                    AutoOrderedCommonCutLeadPoint autoOrderedCommonCutLeadPoint3 = autoOrderedCommonCutCloseShapeLeadPoint3.AutoOrderedCommonCutLeadPoints[num4];
                    if (autoOrderedCommonCutLeadPoint3 != null && autoOrderedCommonCutLeadPoint.IsOuterLead == autoOrderedCommonCutLeadPoint3.IsOuterLead && ShapeHelper.SharesAnyFamily(autoOrderedCommonCutLeadPoint.OriginalDrawObject as CloseShapeTool, autoOrderedCommonCutLeadPoint3.OriginalDrawObject as CloseShapeTool))
                    {
                        (list2 ?? throw new UnreachableException("list2 has no value.")).Add(num4);
                    }
                }
                if (list2 != null && list2.Count != 0)
                {
                    Method4(camCanvas, toolPath, autoOrderedCommonCutCloseShapeLeadPoint2, autoOrderedCommonCutCloseShapeLeadPoint3, !selectedLeadPoint.IsLeadOutSelected, autoOrderedCommonCutCloseShapeLeadPoint2Index, list2);
                }
            }
        }

        private static void Method4(CamCanvas camCanvas, ToolPath toolPath, AutoOrderedCommonCutCloseShapeLeadPoint? firstAutoOrderedCommonCutCloseShapeLeadPoint, AutoOrderedCommonCutCloseShapeLeadPoint? secondAutoOrderedCommonCutCloseShapeLeadPoint, bool bool_3, int int_0, List<int>? list_0)
        {
            if (firstAutoOrderedCommonCutCloseShapeLeadPoint == null || secondAutoOrderedCommonCutCloseShapeLeadPoint == null || list_0 == null || list_0.Count == 0)
            {
                return;
            }
            bool flag = false;
            list_0 = [.. list_0.OrderByDescending(result => result)];
            for (int num = 0; num < list_0.Count; num++)
            {
                if (Method5(bool_3, list_0[num], secondAutoOrderedCommonCutCloseShapeLeadPoint))
                {
                    flag = true;
                }
            }
            if (flag)
            {
                if (secondAutoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints.Count > 0)
                {
                    LeadHelper.ReplaceLeadPointWithUndo(camCanvas, toolPath, firstAutoOrderedCommonCutCloseShapeLeadPoint, secondAutoOrderedCommonCutCloseShapeLeadPoint, int_0);
                }
                else
                {
                    _ = DeleteLeadInLeadOutHelper.DeleteLeadIn(toolPath, firstAutoOrderedCommonCutCloseShapeLeadPoint);
                }
            }
        }

        private static bool Method5(bool bool_3, int int_0, AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint)
        {
            if (int_0 < 0)
            {
                return false;
            }
            _ = autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints.Count;
            AutoOrderedCommonCutLeadPoint leadPoint_ = autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints[int_0];
            bool result = false;
            if (bool_3)
            {
                if (autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints.Count > 1)
                {
                    List<LeadPoint> list = [.. autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints.Cast<LeadPoint>()];
                    if (result = DeleteLeadInLeadOutHelper.DeleteLeadIn(list, leadPoint_))
                    {
                        autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints.Clear();
                        autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints.AddRange([.. list.Cast<AutoOrderedCommonCutLeadPoint>()]);
                    }
                }
            }
            else
            {
                result = DeleteLeadInLeadOutHelper.DeleteLeadOut(leadPoint_);
            }
            return result;
        }

        private static void Method6(CamCanvas camCanvas, ToolPath toolPath, List<CloseShapeTool>? closeShapes, SelectedLeadPoint selectedLeadPoint_0)
        {
            if (closeShapes == null || closeShapes.Count == 0)
            {
                return;
            }
            for (int i = 0; i < closeShapes.Count; i++)
            {
                CloseShapeTool closeShapeTool = closeShapes[i];
                if (closeShapeTool == null)
                {
                    continue;
                }
                LeadPoint? leadPoint = toolPath.FindLeadPointByCloseShapeID(closeShapeTool.Id, selectedLeadPoint_0.Type);
                if (leadPoint != null && LeadHelper.GetLeadPointType(selectedLeadPoint_0.OriginalLeadPoint) == LeadHelper.GetLeadPointType(leadPoint))
                {
                    SelectedLeadPoint? selectedLeadPoint = LeadSelectionHelper.ConvertLeadPointToSelectedLeadPoint(selectedLeadPoint_0, leadPoint, toolPath, camCanvas);
                    if (selectedLeadPoint != null)
                    {
                        Method7(camCanvas, selectedLeadPoint);
                    }
                }
            }
        }

        private static void Method7(CamCanvas camCanvas, SelectedLeadPoint selectedLeadPoint)
        {
            selectedLeadPoint?.OriginalLeadPoint.DeleteLead(camCanvas, !selectedLeadPoint.IsLeadOutSelected, selectedLeadPoint.ChildLeadPointIndex);
        }

    }
}
