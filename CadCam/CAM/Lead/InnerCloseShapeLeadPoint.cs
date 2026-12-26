using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Core;
using System;
using System.Collections.Generic;
using ProtoBuf;

namespace SteelsFab.CadCam.CAM.Lead
{
    [ProtoContract]
    internal class InnerCloseShapeLeadPoint : CloseShapeLeadPoint
    {
        private static LeadPoint? MOldLeadPoint { get; set; }

        public InnerCloseShapeLeadPoint()
        {
        }

        public InnerCloseShapeLeadPoint(LeadPoint leadPoint0)
            : base(leadPoint0)
        {
        }

        public InnerCloseShapeLeadPoint(NewLeadPointInput newLeadPointInput0)
            : base((newLeadPointInput0 ?? throw new ArgumentNullException(nameof(newLeadPointInput0))).GetLeadSettings(), isInner: true)
        {
            CloseShapeTool closeShapeTool = newLeadPointInput0.RequireTargetCloseShape();
            CAMShapeTool targetCamShape = newLeadPointInput0.RequireTargetCamShape();
            List<CAMShapeTool> nestedShapes = newLeadPointInput0.NestedShapesOrEmpty;
            bool isAllowedToValidate = newLeadPointInput0.IsAllowedToValidate;
            OriginalDrawObject = closeShapeTool;
            DrawObjects = MergeBevelToSideWhileSideIsZero(closeShapeTool);
            bool hasSideAndBevelTransition = HasSideAndBevelTransition(closeShapeTool);
            CamShape = targetCamShape;
            IsOuterLead = false;
            bool useManualLeadInLeadOutSettings = newLeadPointInput0.Configuration.UseManualLeadInLeadOutSettings;
            newLeadPointInput0.IsValid = (!useManualLeadInLeadOutSettings) ? LeadStrategyHelper.GetInnerCloseShapeLeadPoint(newLeadPointInput0.BevelType, this, nestedShapes, newLeadPointInput0.Configuration, newLeadPointInput0.WarnIntersectionAction, isAllowedToValidate, newLeadPointInput0.CanUseAlternativeLeadSettings, hasSideAndBevelTransition) : ManualLeadStrategyHelper.GetInnerCloseShapeLeadPoint(this, nestedShapes, isAllowedToValidate, newLeadPointInput0.CanUseAlternativeLeadSettings, newLeadPointInput0.WarnIntersectionAction, hasSideAndBevelTransition);
            newLeadPointInput0.IsAllowedToValidate = isAllowedToValidate;
            if ((!newLeadPointInput0.IsValid) ?? false)
            {
                throw new LeadPointFailedException();
            }
        }

        public InnerCloseShapeLeadPoint(UpdateLeadPointInput updateLeadPointInput0, bool isInner = false)
        {
            ArgumentNullException.ThrowIfNull(updateLeadPointInput0);
            CloseShapeTool closeShapeTool = updateLeadPointInput0.RequireTargetCloseShape();
            CAMShapeTool targetCamShape = updateLeadPointInput0.RequireTargetCamShape();
            List<CAMShapeTool> nestedShapes = updateLeadPointInput0.NestedShapesOrEmpty;
            bool isAllowedToValidate = updateLeadPointInput0.IsAllowedToValidate;
            OriginalDrawObject = closeShapeTool;
            DrawObjects = closeShapeTool.CloseShapeParam.DrawingObjects.CloneWithSameId();
            CamShape = targetCamShape;
            IsOuterLead = false;
            bool useManualLeadInLeadOutSettings = updateLeadPointInput0.Configuration.UseManualLeadInLeadOutSettings;
            bool flag = false;
            if (!isInner)
            {
                flag = (!useManualLeadInLeadOutSettings) ? LeadStrategyHelper.GetInnerCloseShapeLeadPoint(updateLeadPointInput0.BevelType, this, nestedShapes, updateLeadPointInput0.Configuration, updateLeadPointInput0.WarnIntersectionAction, isAllowedToValidate, canUseAlternativeLeadSettings: false) : ManualLeadStrategyHelper.GetInnerCloseShapeLeadPoint(this, nestedShapes, isAllowedToValidate, canUseAlternativeLeadSettings: false, updateLeadPointInput0.WarnIntersectionAction);
            }
            else
            {
                LeadPoint oldLeadPoint = updateLeadPointInput0.RequireOldLeadPoint();
                MOldLeadPoint = oldLeadPoint;
                if (oldLeadPoint.IsModified)
                {
                    CopyValuesFromLeadPoint(oldLeadPoint);
                }
                LiloPointOnShape = oldLeadPoint.LiloPointOnShape;
                SetManualCuttingDirectionSettings(updateLeadPointInput0);
                LeadCuttingDirection.SetDirection((LeadCuttingDirection.ManualCuttingDirection != CommonEnums.ERotationDirection.CW) ? CommonEnums.ERotationDirection.CW : CommonEnums.ERotationDirection.CCW);
                flag = LeadStrategyHelper.GetInnerCloseShapeLeadPointForObjects(updateLeadPointInput0, this, nestedShapes, updateLeadPointInput0.Configuration, updateLeadPointInput0.IsAllowedToValidate, isInner: false);
                MOldLeadPoint = null;
            }
            updateLeadPointInput0.IsValid = flag;
            updateLeadPointInput0.IsAllowedToValidate = isAllowedToValidate;
            if ((!updateLeadPointInput0.IsValid) ?? false)
            {
                throw new LeadPointFailedException();
            }
        }

        public InnerCloseShapeLeadPoint(NewLeadPointInput newLeadPointInput0, int index, UnitPoint meetPoint)
            : base((newLeadPointInput0 ?? throw new ArgumentNullException(nameof(newLeadPointInput0))).GetLeadSettings(), isInner: true)
        {
            CloseShapeTool closeShapeTool = newLeadPointInput0.RequireTargetCloseShape();
            CAMShapeTool targetCamShape = newLeadPointInput0.RequireTargetCamShape();
            List<CAMShapeTool> nestedShapes = newLeadPointInput0.NestedShapesOrEmpty;
            bool isAllowedToValidate = newLeadPointInput0.IsAllowedToValidate;
            OriginalDrawObject = closeShapeTool;
            DrawObjects = closeShapeTool.CloseShapeParam.DrawingObjects.CloneWithSameId();
            CamShape = targetCamShape;
            IsOuterLead = false;
            bool innerCloseShapeLeadPoint = LeadStrategyHelper.GetInnerCloseShapeLeadPoint(newLeadPointInput0.BevelType, this, null, nestedShapes, index, meetPoint, newLeadPointInput0.Configuration, newLeadPointInput0.WarnIntersectionAction, isAllowedToValidate);
            newLeadPointInput0.IsValid = innerCloseShapeLeadPoint;
            newLeadPointInput0.IsAllowedToValidate = isAllowedToValidate;
            if ((!newLeadPointInput0.IsValid) ?? false)
            {
                throw new LeadPointFailedException();
            }
        }

        public InnerCloseShapeLeadPoint(UpdateLeadPointInput updateLeadPointInput0, int index, UnitPoint meetPoint)
        {
            ArgumentNullException.ThrowIfNull(updateLeadPointInput0);
            CloseShapeTool closeShapeTool = updateLeadPointInput0.RequireTargetCloseShape();
            CAMShapeTool targetCamShape = updateLeadPointInput0.RequireTargetCamShape();
            List<CAMShapeTool> nestedShapes = updateLeadPointInput0.NestedShapesOrEmpty;
            bool isAllowedToValidate = updateLeadPointInput0.IsAllowedToValidate;
            OriginalDrawObject = closeShapeTool;
            DrawObjects = closeShapeTool.CloseShapeParam.DrawingObjects.CloneWithSameId();
            CamShape = targetCamShape;
            IsOuterLead = false;
            MOldLeadPoint = updateLeadPointInput0.OldLeadPoint;
            bool innerCloseShapeLeadPoint = LeadStrategyHelper.GetInnerCloseShapeLeadPoint(updateLeadPointInput0.BevelType, this, MOldLeadPoint, nestedShapes, index, meetPoint, updateLeadPointInput0.Configuration, updateLeadPointInput0.WarnIntersectionAction, isAllowedToValidate);
            MOldLeadPoint = null;
            updateLeadPointInput0.IsValid = innerCloseShapeLeadPoint;
            updateLeadPointInput0.IsAllowedToValidate = isAllowedToValidate;
            if ((!updateLeadPointInput0.IsValid) ?? false)
            {
                throw new LeadPointFailedException();
            }
        }

        public InnerCloseShapeLeadPoint(UpdateLeadPointInput updateLeadPointInput0, double hitWidth)
            : base(updateLeadPointInput0, isInner: true, hitWidth)
        {
        }

        public InnerCloseShapeLeadPoint(NewLeadPointManuallyInput newLeadPointManuallyInput0, double hitWidth)
            : base(newLeadPointManuallyInput0, isInner: true, hitWidth)
        {
        }

        protected override LeadPoint CloneMember()
        {
            return new InnerCloseShapeLeadPoint(this);
        }

        public override void DeleteLead(CamCanvas camCanvas, bool deleteLeadIn, int childLeadPointIndex)
        {
            ArgumentNullException.ThrowIfNull(camCanvas);
            ToolPath toolPath = camCanvas.ToolPath;
            if (deleteLeadIn)
            {
                _ = DeleteLeadInLeadOutHelper.DeleteLeadIn(toolPath, this);
                return;
            }
            int leadIndex = toolPath.IndexOf(this);
            InnerCloseShapeLeadPoint? innerCloseShapeLeadPoint = Clone() as LeadPoint as InnerCloseShapeLeadPoint;
            if (DeleteLeadInLeadOutHelper.DeleteLeadOut(innerCloseShapeLeadPoint))
            {
                LeadHelper.ReplaceLeadPointWithUndo(camCanvas, toolPath, this, innerCloseShapeLeadPoint, leadIndex);
            }
        }

    }
}
