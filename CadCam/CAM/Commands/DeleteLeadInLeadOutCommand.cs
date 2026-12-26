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

        private async Task DeleteAt(UnitPoint point)
        {
            if (CurrentCanvas is not CamCanvas canvas)
            {
                return;
            }
            SelectedLeadPoint? leadPoint = LeadSelectionHelper.GetLeadPoint(canvas, point);
            if (leadPoint == null)
            {
                return;
            }
            ShowCommandStatus(CommandEnums.CommandStatusExtended.Step2);
            CommonEnums.ApplyOperationMode applyOperationMode = await canvas.SelectPartScope(MApplyOperationMode).ConfigureAwait(true);
            if (applyOperationMode == CommonEnums.ApplyOperationMode.Cancel)
            {
                ShowCommandStatus(CommandEnums.CommandStatusExtended.Step1);
                return;
            }
            ShowCommandStatus(CommandEnums.CommandStatusExtended.Step1);
            MApplyOperationMode = applyOperationMode;
            canvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            switch (MApplyOperationMode)
            {
                case CommonEnums.ApplyOperationMode.OnlyCurrentPart:
                    DeleteLead(canvas, leadPoint);
                    break;
                case CommonEnums.ApplyOperationMode.SamePositionParts:
                    {
                        bool isSliceCut = false;
                        if (leadPoint.OriginalLeadPoint is AutoOrderedCommonCutCloseShapeLeadPoint sliceLead)
                        {
                            isSliceCut = sliceLead.IsSliceCut;
                        }
                        if (!isSliceCut)
                        {
                            DeleteOnMatchingParts(canvas, leadPoint, samePositionOnly: true);
                        }
                        else
                        {
                            DeleteOnMatchingSliceCuts(canvas, leadPoint, samePositionOnly: true);
                        }
                        break;
                    }
                case CommonEnums.ApplyOperationMode.AllIdenticalParts:
                    {
                        bool isSliceCut = false;
                        if (leadPoint.OriginalLeadPoint is AutoOrderedCommonCutCloseShapeLeadPoint sliceLead)
                        {
                            isSliceCut = sliceLead.IsSliceCut;
                        }
                        if (!isSliceCut)
                        {
                            DeleteOnMatchingParts(canvas, leadPoint, samePositionOnly: false);
                        }
                        else
                        {
                            DeleteOnMatchingSliceCuts(canvas, leadPoint, samePositionOnly: false);
                        }
                        break;
                    }
                case CommonEnums.ApplyOperationMode.Cancel:
                default:
                    break;
            }
            canvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
        }

        private static void DeleteOnMatchingParts(CamCanvas camCanvas, SelectedLeadPoint leadPoint, bool samePositionOnly)
        {
            DeleteLead(camCanvas, leadPoint);
            ToolPath toolPath = camCanvas.ToolPath;
            CAMShapeTool camShape = leadPoint.OriginalLeadPoint.RequireCamShape();
            CloseShapeTool contour = leadPoint.OriginalLeadPoint.RequireOriginalDrawObject() as CloseShapeTool ?? throw new LeadPointFailedException();
            List<CloseShapeTool>? innerContours = ShapeHelper.GetOtherInnerContours(camShape, contour, leadPoint.Type);
            DeleteInnerContourLeads(camCanvas, toolPath, innerContours, leadPoint);
            foreach (LeadPoint other in toolPath.ToList())
            {
                if (other is OriginLeadPoint || other is RemnantLeadPoint || leadPoint.Type != other.Type || LeadHelper.GetLeadPointType(leadPoint.OriginalLeadPoint) != LeadHelper.GetLeadPointType(other) || camShape == other.CamShape)
                {
                    continue;
                }
                if (samePositionOnly)
                {
                    double otherAngle = other.RequireCamShape().RotationAngle % 360.0;
                    double angle = camShape.RotationAngle % 360.0;
                    if (!otherAngle.EqualsInPrecision(angle, 1.0))
                    {
                        continue;
                    }
                }
                if (other.RequireOriginalDrawObject().FamilyId == contour.FamilyId)
                {
                    other.RequireCamShape().UpdateMeasurementsAndLocation();
                    SelectedLeadPoint? matched = LeadSelectionHelper.ConvertLeadPointToSelectedLeadPoint(leadPoint, other, toolPath, camCanvas);
                    if (matched != null && !matched.LeadPointIndex.Equals(-1) && innerContours != null)
                    {
                        DeleteLead(camCanvas, matched);
                        List<CloseShapeTool>? rotatedContours = ShapeHelper.ApplyRotationToInnerContours(other.RequireCamShape(), innerContours, leadPoint.Type);
                        DeleteInnerContourLeads(camCanvas, toolPath, rotatedContours, leadPoint);
                        ShapeHelper.ResetRotationAngles(rotatedContours);
                    }
                }
            }
            ShapeHelper.ResetRotationAngles(innerContours);
        }

        private static void DeleteOnMatchingSliceCuts(CamCanvas camCanvas, SelectedLeadPoint clickedLead, bool samePositionOnly)
        {
            ToolPath toolPath = camCanvas.ToolPath;
            CAMShapeTool camShape = clickedLead.OriginalLeadPoint.RequireCamShape();
            List<AutoOrderedCommonCutCloseShapeLeadPoint> sliceLeads = [.. from leadPoint in toolPath.OfType<AutoOrderedCommonCutCloseShapeLeadPoint>()
                                                                    where leadPoint.IsSliceCut
                                                                    select leadPoint];
            List<List<AutoOrderedCommonCutCloseShapeLeadPoint>> sliceGroups = [.. from leadPoint in sliceLeads
                                                                        group leadPoint by leadPoint.RequireCamShape().CommoncutGroupId into sliceGroup
                                                                        select sliceGroup.ToList()];
            if (sliceGroups == null || sliceGroups.Count == 0)
            {
                return;
            }
            if (clickedLead.LeadPoint is not AutoOrderedCommonCutCloseShapeLeadPoint clickedParent
                || clickedLead.ChildLeadPoint is not AutoOrderedCommonCutLeadPoint clickedChild)
            {
                return;
            }
            List<int> indices = [];
            if (!clickedChild.IsOuterLead)
            {
                indices.Add(clickedLead.ChildLeadPointIndex);
                for (int i = 0; i < clickedParent.AutoOrderedCommonCutLeadPoints.Count; i++)
                {
                    AutoOrderedCommonCutLeadPoint sibling = clickedParent.AutoOrderedCommonCutLeadPoints[i];
                    if (sibling != null && sibling != clickedChild && sibling.IsOuterLead == clickedChild.IsOuterLead && ShapeHelper.SharesAnyFamily(clickedChild.OriginalDrawObject as CloseShapeTool, sibling.OriginalDrawObject as CloseShapeTool))
                    {
                        indices.Add(i);
                    }
                }
            }
            else
            {
                indices.Add(clickedLead.ChildLeadPointIndex);
            }
            if (indices != null && indices.Count > 0)
            {
                DeleteCommonCutLeads(camCanvas, toolPath, clickedLead.OriginalLeadPoint as AutoOrderedCommonCutCloseShapeLeadPoint, clickedParent, !clickedLead.IsLeadOutSelected, clickedLead.LeadPointIndex, indices);
            }
            indices = [];
            for (int groupIndex = 0; groupIndex < sliceGroups.Count; groupIndex++)
            {
                List<AutoOrderedCommonCutCloseShapeLeadPoint> sliceGroup = sliceGroups[groupIndex];
                if (sliceGroup == null || sliceGroup.Count == 0)
                {
                    continue;
                }
                AutoOrderedCommonCutCloseShapeLeadPoint? first = sliceGroup.FirstOrDefault();
                if (first == null || camShape.CommoncutGroupId == first.RequireCamShape().CommoncutGroupId)
                {
                    continue;
                }
                int firstIndex = toolPath.IndexOf(first);
                if (firstIndex < 0 || (samePositionOnly && !ShapeHelper.HasSameRotation(camShape, first.RequireCamShape())) || first.Clone() is not AutoOrderedCommonCutCloseShapeLeadPoint clone)
                {
                    continue;
                }
                clone.RequireCamShape().UpdateMeasurementsAndLocation();
                for (int i = 0; i < clone.AutoOrderedCommonCutLeadPoints.Count; i++)
                {
                    AutoOrderedCommonCutLeadPoint candidate = clone.AutoOrderedCommonCutLeadPoints[i];
                    if (candidate != null && clickedChild.IsOuterLead == candidate.IsOuterLead && ShapeHelper.SharesAnyFamily(clickedChild.OriginalDrawObject as CloseShapeTool, candidate.OriginalDrawObject as CloseShapeTool))
                    {
                        (indices ?? throw new UnreachableException("indices has no value.")).Add(i);
                    }
                }
                if (indices != null && indices.Count != 0)
                {
                    DeleteCommonCutLeads(camCanvas, toolPath, first, clone, !clickedLead.IsLeadOutSelected, firstIndex, indices);
                }
            }
        }

        private static void DeleteCommonCutLeads(CamCanvas camCanvas, ToolPath toolPath, AutoOrderedCommonCutCloseShapeLeadPoint? original, AutoOrderedCommonCutCloseShapeLeadPoint? replacement, bool isLeadIn, int originalIndex, List<int>? childIndices)
        {
            if (original == null || replacement == null || childIndices == null || childIndices.Count == 0)
            {
                return;
            }
            bool isDeleted = false;
            childIndices = [.. childIndices.OrderByDescending(index => index)];
            for (int i = 0; i < childIndices.Count; i++)
            {
                if (TryDeleteCommonCutLead(isLeadIn, childIndices[i], replacement))
                {
                    isDeleted = true;
                }
            }
            if (isDeleted)
            {
                if (replacement.AutoOrderedCommonCutLeadPoints.Count > 0)
                {
                    LeadHelper.ReplaceLeadPointWithUndo(camCanvas, toolPath, original, replacement, originalIndex);
                }
                else
                {
                    _ = DeleteLeadInLeadOutHelper.DeleteLeadIn(toolPath, original);
                }
            }
        }

        private static bool TryDeleteCommonCutLead(bool isLeadIn, int childIndex, AutoOrderedCommonCutCloseShapeLeadPoint parent)
        {
            if (childIndex < 0)
            {
                return false;
            }
            _ = parent.AutoOrderedCommonCutLeadPoints.Count;
            AutoOrderedCommonCutLeadPoint child = parent.AutoOrderedCommonCutLeadPoints[childIndex];
            bool isDeleted = false;
            if (isLeadIn)
            {
                if (parent.AutoOrderedCommonCutLeadPoints.Count > 1)
                {
                    List<LeadPoint> children = [.. parent.AutoOrderedCommonCutLeadPoints.Cast<LeadPoint>()];
                    if (isDeleted = DeleteLeadInLeadOutHelper.DeleteLeadIn(children, child))
                    {
                        parent.AutoOrderedCommonCutLeadPoints.Clear();
                        parent.AutoOrderedCommonCutLeadPoints.AddRange([.. children.Cast<AutoOrderedCommonCutLeadPoint>()]);
                    }
                }
            }
            else
            {
                isDeleted = DeleteLeadInLeadOutHelper.DeleteLeadOut(child);
            }
            return isDeleted;
        }

        private static void DeleteInnerContourLeads(CamCanvas camCanvas, ToolPath toolPath, List<CloseShapeTool>? closeShapes, SelectedLeadPoint clickedLead)
        {
            if (closeShapes == null || closeShapes.Count == 0)
            {
                return;
            }
            for (int i = 0; i < closeShapes.Count; i++)
            {
                CloseShapeTool contour = closeShapes[i];
                if (contour == null)
                {
                    continue;
                }
                LeadPoint? leadPoint = toolPath.FindLeadPointByCloseShapeID(contour.Id, clickedLead.Type);
                if (leadPoint != null && LeadHelper.GetLeadPointType(clickedLead.OriginalLeadPoint) == LeadHelper.GetLeadPointType(leadPoint))
                {
                    SelectedLeadPoint? matched = LeadSelectionHelper.ConvertLeadPointToSelectedLeadPoint(clickedLead, leadPoint, toolPath, camCanvas);
                    if (matched != null)
                    {
                        DeleteLead(camCanvas, matched);
                    }
                }
            }
        }

        private static void DeleteLead(CamCanvas camCanvas, SelectedLeadPoint selectedLeadPoint)
        {
            selectedLeadPoint?.OriginalLeadPoint.DeleteLead(camCanvas, !selectedLeadPoint.IsLeadOutSelected, selectedLeadPoint.ChildLeadPointIndex);
        }

    }
}
