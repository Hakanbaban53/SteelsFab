using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.Shared.Core;
using SteelsCAM.CadCam.Shared.ShapeHelpers;
using System;
using System.Collections.Generic;
using System.Linq;
using SteelsCAM.CadCam.Shared.Commands;

namespace SteelsCAM.CadCam.CAM.Commands
{
    internal class CommonCutLeadPatternRemoveCommand(bool bool4) : BaseCommand
    {
        private readonly List<CloseShapeTool> contours = [];
        private CommonCutLeadPatternSelectionHelper.CommonCutLeadDetail? pattern;

        public override void Execute()
        {
            if (!CanExecute() || CurrentCanvas.DataModel.SelectedCount == 0)
            {
                return;
            }

            if (bool4)
            {
                CommonCutLeadPatternSelectionHelper.ClearSelectionGuides(CurrentCanvas);
                CommonCutLeadPatternSelectionHelper.DeleteCommonCutPattern(CurrentCanvas,
                    [.. CurrentCanvas.DataModel.SelectedObjects.OfType<CAMShapeTool>()]);
                CurrentCanvas.DataModel.RemoveSelectedObjects();
            }
            else if (PrepareRemoval())
            {
                ShowCommandStatus(CommandEnums.CommandStatusExtended.Step1);
            }
        }

        public override void Execute(UnitPoint mousePoint, List<IDrawObject> hitList, CommandEnums.CommandSenderType commandSenderType)
        {
            if (CanExecute() && commandSenderType == CommandEnums.CommandSenderType.MouseUp
                && CurrentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step1 && hitList is { Count: > 0 })
            {
                RemovePatternAt(mousePoint);
            }
        }

        public override void ShowCommandStatus()
        {
            string title = CurrentCanvas.GetStatusBarMessage("DELETE_PATTERN");
            string message = CurrentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step1
                ? CurrentCanvas.GetStatusBarMessage("CLICK_ON_PATTERN_TO_DELETE") : string.Empty;
            CurrentCanvas.SetStatusBarMessage(title, message);
        }

        private bool PrepareRemoval()
        {
            pattern = null;
            contours.Clear();
            int groupId = CommonConstants.DefaultCommonCutGroupId;
            foreach (IDrawObject selected in CurrentCanvas.DataModel.SelectedObjects)
            {
                if (selected is not CAMShapeTool part || part.CommoncutGroupId == CommonConstants.DefaultCommonCutGroupId
                    || (groupId != CommonConstants.DefaultCommonCutGroupId && groupId != part.CommoncutGroupId))
                {
                    return false;
                }

                groupId = part.CommoncutGroupId;
                contours.Add(part.CAMShapeParam.RequireClosedShapeOuterLayer());
            }

            pattern = CommonCutLeadPatternSelectionHelper.CommonCutLeadDetailList.Find(item => item.CommonCutGroupId == groupId);
            if (pattern == null || !contours.Exists(contour => contour.CloseShapeParam.DrawingObjects.Exists(edge =>
                edge.ObjectType != CommonEnums.eShape.Line || edge.OperationMode.Mode != CommonEnums.eOperationMode.CommoncutIgnore)))
            {
                pattern = null;
                return false;
            }

            CurrentCanvas.DataModel.RemoveSelectedObjects();
            return true;
        }

        private void RemovePatternAt(UnitPoint point)
        {
            List<CommonCutLeadPatternSelectionHelper.CommonCutLeadDetail> registered = CommonCutLeadPatternSelectionHelper.CommonCutLeadDetailList;
            if (pattern is not { } current || !registered.Contains(current) || !contours.Exists(contour => contour.IsPointInside(point)))
            {
                return;
            }

            Guid groupId = current.LeadObjects.Find(item => item.LeadObject.PointInObject(CurrentCanvas, point))?.LeadGroupId ?? Guid.Empty;
            if (groupId == Guid.Empty)
            {
                return;
            }

            foreach (CommonCutLeadPatternSelectionHelper.LeadObjectDetail item in current.LeadObjects)
            {
                if (item.LeadGroupId == groupId)
                {
                    CommonCutLeadPatternSelectionHelper.RemoveDirectionGuide(CurrentCanvas, item.LeadDirectionGuideArrow);
                }
            }
            _ = current.LeadObjects.RemoveAll(item => item.LeadGroupId == groupId);
            if (current.LeadObjects.Count == 0)
            {
                _ = registered.Remove(current);
            }
            CurrentCanvas.DoInvalidate();
        }
    }
}
