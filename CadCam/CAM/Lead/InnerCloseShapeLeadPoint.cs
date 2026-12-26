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

        public InnerCloseShapeLeadPoint(LeadPoint leadPoint)
            : base(leadPoint)
        {
        }

        public InnerCloseShapeLeadPoint(NewLeadPointInput newLeadPointInput)
            : base((newLeadPointInput ?? throw new ArgumentNullException(nameof(newLeadPointInput))).GetLeadSettings(), isInner: true)
        {
            CloseShapeTool closeShapeTool = newLeadPointInput.RequireTargetCloseShape();
            CAMShapeTool targetCamShape = newLeadPointInput.RequireTargetCamShape();
            List<CAMShapeTool> nestedShapes = newLeadPointInput.NestedShapesOrEmpty;
            bool isAllowedToValidate = newLeadPointInput.IsAllowedToValidate;
            OriginalDrawObject = closeShapeTool;
            DrawObjects = MergeBevelToSideWhileSideIsZero(closeShapeTool);
            bool hasSideAndBevelTransition = HasSideAndBevelTransition(closeShapeTool);
            CamShape = targetCamShape;
            IsOuterLead = false;
            bool useManualLeadInLeadOutSettings = newLeadPointInput.Configuration.UseManualLeadInLeadOutSettings;
            newLeadPointInput.IsValid = (!useManualLeadInLeadOutSettings) ? LeadStrategyHelper.GetInnerCloseShapeLeadPoint(newLeadPointInput.BevelType, this, nestedShapes, newLeadPointInput.Configuration, newLeadPointInput.WarnIntersectionAction, isAllowedToValidate, newLeadPointInput.CanUseAlternativeLeadSettings, hasSideAndBevelTransition) : ManualLeadStrategyHelper.GetInnerCloseShapeLeadPoint(this, nestedShapes, isAllowedToValidate, newLeadPointInput.CanUseAlternativeLeadSettings, newLeadPointInput.WarnIntersectionAction, hasSideAndBevelTransition);
            newLeadPointInput.IsAllowedToValidate = isAllowedToValidate;
            if ((!newLeadPointInput.IsValid) ?? false)
            {
                throw new LeadPointFailedException();
            }
        }

        public InnerCloseShapeLeadPoint(UpdateLeadPointInput updateLeadPointInput, bool isInner = false)
        {
            ArgumentNullException.ThrowIfNull(updateLeadPointInput);
            CloseShapeTool closeShapeTool = updateLeadPointInput.RequireTargetCloseShape();
            CAMShapeTool targetCamShape = updateLeadPointInput.RequireTargetCamShape();
            List<CAMShapeTool> nestedShapes = updateLeadPointInput.NestedShapesOrEmpty;
            bool isAllowedToValidate = updateLeadPointInput.IsAllowedToValidate;
            OriginalDrawObject = closeShapeTool;
            DrawObjects = closeShapeTool.CloseShapeParam.DrawingObjects.CloneWithSameId();
            CamShape = targetCamShape;
            IsOuterLead = false;
            bool useManualLeadInLeadOutSettings = updateLeadPointInput.Configuration.UseManualLeadInLeadOutSettings;
            bool flag = false;
            if (!isInner)
            {
                flag = (!useManualLeadInLeadOutSettings) ? LeadStrategyHelper.GetInnerCloseShapeLeadPoint(updateLeadPointInput.BevelType, this, nestedShapes, updateLeadPointInput.Configuration, updateLeadPointInput.WarnIntersectionAction, isAllowedToValidate, canUseAlternativeLeadSettings: false) : ManualLeadStrategyHelper.GetInnerCloseShapeLeadPoint(this, nestedShapes, isAllowedToValidate, canUseAlternativeLeadSettings: false, updateLeadPointInput.WarnIntersectionAction);
            }
            else
            {
                LeadPoint oldLeadPoint = updateLeadPointInput.RequireOldLeadPoint();
                MOldLeadPoint = oldLeadPoint;
                if (oldLeadPoint.IsModified)
                {
                    CopyValuesFromLeadPoint(oldLeadPoint);
                }
                LiloPointOnShape = oldLeadPoint.LiloPointOnShape;
                SetManualCuttingDirectionSettings(updateLeadPointInput);
                LeadCuttingDirection.SetDirection((LeadCuttingDirection.ManualCuttingDirection != CommonEnums.ERotationDirection.CW) ? CommonEnums.ERotationDirection.CW : CommonEnums.ERotationDirection.CCW);
                flag = LeadStrategyHelper.GetInnerCloseShapeLeadPointForObjects(updateLeadPointInput, this, nestedShapes, updateLeadPointInput.Configuration, updateLeadPointInput.IsAllowedToValidate, isInner: false);
                MOldLeadPoint = null;
            }
            updateLeadPointInput.IsValid = flag;
            updateLeadPointInput.IsAllowedToValidate = isAllowedToValidate;
            if ((!updateLeadPointInput.IsValid) ?? false)
            {
                throw new LeadPointFailedException();
            }
        }

        public InnerCloseShapeLeadPoint(NewLeadPointInput newLeadPointInput, int index, UnitPoint meetPoint)
            : base((newLeadPointInput ?? throw new ArgumentNullException(nameof(newLeadPointInput))).GetLeadSettings(), isInner: true)
        {
            CloseShapeTool closeShapeTool = newLeadPointInput.RequireTargetCloseShape();
            CAMShapeTool targetCamShape = newLeadPointInput.RequireTargetCamShape();
            List<CAMShapeTool> nestedShapes = newLeadPointInput.NestedShapesOrEmpty;
            bool isAllowedToValidate = newLeadPointInput.IsAllowedToValidate;
            OriginalDrawObject = closeShapeTool;
            DrawObjects = closeShapeTool.CloseShapeParam.DrawingObjects.CloneWithSameId();
            CamShape = targetCamShape;
            IsOuterLead = false;
            bool innerCloseShapeLeadPoint = LeadStrategyHelper.GetInnerCloseShapeLeadPoint(newLeadPointInput.BevelType, this, null, nestedShapes, index, meetPoint, newLeadPointInput.Configuration, newLeadPointInput.WarnIntersectionAction, isAllowedToValidate);
            newLeadPointInput.IsValid = innerCloseShapeLeadPoint;
            newLeadPointInput.IsAllowedToValidate = isAllowedToValidate;
            if ((!newLeadPointInput.IsValid) ?? false)
            {
                throw new LeadPointFailedException();
            }
        }

        public InnerCloseShapeLeadPoint(UpdateLeadPointInput updateLeadPointInput, int index, UnitPoint meetPoint)
        {
            ArgumentNullException.ThrowIfNull(updateLeadPointInput);
            CloseShapeTool closeShapeTool = updateLeadPointInput.RequireTargetCloseShape();
            CAMShapeTool targetCamShape = updateLeadPointInput.RequireTargetCamShape();
            List<CAMShapeTool> nestedShapes = updateLeadPointInput.NestedShapesOrEmpty;
            bool isAllowedToValidate = updateLeadPointInput.IsAllowedToValidate;
            OriginalDrawObject = closeShapeTool;
            DrawObjects = closeShapeTool.CloseShapeParam.DrawingObjects.CloneWithSameId();
            CamShape = targetCamShape;
            IsOuterLead = false;
            MOldLeadPoint = updateLeadPointInput.OldLeadPoint;
            bool innerCloseShapeLeadPoint = LeadStrategyHelper.GetInnerCloseShapeLeadPoint(updateLeadPointInput.BevelType, this, MOldLeadPoint, nestedShapes, index, meetPoint, updateLeadPointInput.Configuration, updateLeadPointInput.WarnIntersectionAction, isAllowedToValidate);
            MOldLeadPoint = null;
            updateLeadPointInput.IsValid = innerCloseShapeLeadPoint;
            updateLeadPointInput.IsAllowedToValidate = isAllowedToValidate;
            if ((!updateLeadPointInput.IsValid) ?? false)
            {
                throw new LeadPointFailedException();
            }
        }

        public InnerCloseShapeLeadPoint(UpdateLeadPointInput updateLeadPointInput, double hitWidth)
            : base(updateLeadPointInput, isInner: true, hitWidth)
        {
        }

        public InnerCloseShapeLeadPoint(NewLeadPointManuallyInput newLeadPointManuallyInput, double hitWidth)
            : base(newLeadPointManuallyInput, isInner: true, hitWidth)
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
