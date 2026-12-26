using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.CAM.Toolpaths;
using SteelsFab.CadCam.Shared.Core;
using System;
using System.Collections.Generic;
using ProtoBuf;

namespace SteelsFab.CadCam.CAM.Lead
{
    [ProtoContract]
    internal class OuterCloseShapeLeadPoint : CloseShapeLeadPoint
    {
        public static bool IsClickedOnLoop { get; set; }

        public static double HitWidth { get; set; }

        private static LeadPoint? MOldLeadPoint { get; set; }

        public OuterCloseShapeLeadPoint()
        {
        }

        public OuterCloseShapeLeadPoint(LeadPoint leadPoint0)
            : base(leadPoint0)
        {
        }

        public OuterCloseShapeLeadPoint(NewLeadPointInput newLeadPointInput0)
            : base((newLeadPointInput0 ?? throw new ArgumentNullException(nameof(newLeadPointInput0))).GetLeadSettings(), isInner: false)
        {
            CAMShapeTool targetCamShape = newLeadPointInput0.RequireTargetCamShape();
            List<CAMShapeTool> nestedShapes = newLeadPointInput0.NestedShapesOrEmpty;
            bool isAllowedToValidate = newLeadPointInput0.IsAllowedToValidate;
            CloseShapeTool closeShapeTool = newLeadPointInput0.TargetShape as CloseShapeTool
                ?? throw new ArgumentException("TargetShape must be a close-shape tool.", nameof(newLeadPointInput0));
            DrawObjects = MergeBevelToSideWhileSideIsZero(closeShapeTool);
            OriginalDrawObject = closeShapeTool;
            CamShape = targetCamShape;
            IsOuterLead = true;
            bool flag = HasSideAndBevelTransition(closeShapeTool);
            bool useManualLeadInLeadOutSettings = newLeadPointInput0.Configuration.UseManualLeadInLeadOutSettings;
            bool outerCloseShapeLeadPoint = false;
            if (useManualLeadInLeadOutSettings && !flag)
            {
                outerCloseShapeLeadPoint = ManualLeadStrategyHelper.GetOuterCloseShapeLeadPoint(this, nestedShapes, ref isAllowedToValidate, newLeadPointInput0.WarnIntersectionAction, newLeadPointInput0.CanUseAlternativeLeadSettings, newLeadPointInput0.LeadLocationStrategy, newLeadPointInput0.TryLeadAt);
            }
            else
            {
                outerCloseShapeLeadPoint = LeadStrategyHelper.GetOuterCloseShapeLeadPoint(newLeadPointInput0.BevelType, this, nestedShapes, ref isAllowedToValidate, newLeadPointInput0.WarnIntersectionAction, newLeadPointInput0.LeadLocationStrategy, newLeadPointInput0.TryLeadAt, newLeadPointInput0.CanUseAlternativeLeadSettings, flag);
                if (flag)
                {
                    LeadPointType = CommonEnums.LeadPointType.TransitBevelLeadpoint;
                }
            }
            newLeadPointInput0.IsValid = outerCloseShapeLeadPoint;
            newLeadPointInput0.IsAllowedToValidate = isAllowedToValidate;
            IsGeneratedBasedOnNewStrategy = true;
        }

        public OuterCloseShapeLeadPoint(NewLeadPointInput newLeadPointInput0, int shapeIndexAtPoint, UnitPoint meetPoint)
            : base((newLeadPointInput0 ?? throw new ArgumentNullException(nameof(newLeadPointInput0))).GetLeadSettings(), isInner: false)
        {
            _ = newLeadPointInput0.TargetShape;
            CAMShapeTool targetCamShape = newLeadPointInput0.RequireTargetCamShape();
            List<CAMShapeTool> nestedShapes = newLeadPointInput0.NestedShapesOrEmpty;
            bool isAllowedToValidate = newLeadPointInput0.IsAllowedToValidate;
            CamShape = targetCamShape;
            CloseShapeTool closedShapeOuterLayer = targetCamShape.CAMShapeParam.RequireClosedShapeOuterLayer();
            DrawObjects = MergeBevelToSideWhileSideIsZero(closedShapeOuterLayer);
            OriginalDrawObject = closedShapeOuterLayer;
            IsOuterLead = true;
            bool flag = HasSideAndBevelTransition(closedShapeOuterLayer);
            bool useManualLeadInLeadOutSettings = newLeadPointInput0.Configuration.UseManualLeadInLeadOutSettings;
            newLeadPointInput0.IsValid = (!useManualLeadInLeadOutSettings || flag) ? LeadStrategyHelper.GetOuterCloseShapeLeadPoint(newLeadPointInput0.BevelType, this, MOldLeadPoint, nestedShapes, HitWidth, shapeIndexAtPoint, meetPoint, ref isAllowedToValidate, newLeadPointInput0.WarnIntersectionAction, newLeadPointInput0.CanUseAlternativeLeadSettings, IsClickedOnLoop, newLeadPointInput0.TryLeadAt, flag) : ManualLeadStrategyHelper.GetOuterCloseShapeLeadPoint(this, nestedShapes, HitWidth, shapeIndexAtPoint, meetPoint, ref isAllowedToValidate, newLeadPointInput0.WarnIntersectionAction, newLeadPointInput0.CanUseAlternativeLeadSettings, IsClickedOnLoop, newLeadPointInput0.TryLeadAt);
            newLeadPointInput0.IsAllowedToValidate = isAllowedToValidate;
            IsGeneratedBasedOnNewStrategy = true;
        }

        public OuterCloseShapeLeadPoint(UpdateLeadPointInput updateLeadPointInput0, int shapeIndexAtPoint, UnitPoint meetPoint, double tolerance = 0.0)
        {
            ArgumentNullException.ThrowIfNull(updateLeadPointInput0);
            CAMShapeTool targetCamShape = updateLeadPointInput0.RequireTargetCamShape();
            List<CAMShapeTool> nestedShapes = updateLeadPointInput0.NestedShapesOrEmpty;
            bool isAllowedToValidate = updateLeadPointInput0.IsAllowedToValidate;
            CamShape = targetCamShape;
            CloseShapeTool closeShapeTool = updateLeadPointInput0.TargetShape as CloseShapeTool
                ?? throw new ArgumentException("TargetShape must be a close-shape tool.", nameof(updateLeadPointInput0));
            DrawObjects = MergeBevelToSideWhileSideIsZero(closeShapeTool);
            OriginalDrawObject = closeShapeTool;
            IsOuterLead = true;
            bool flag = HasSideAndBevelTransition(closeShapeTool);
            bool useManualLeadInLeadOutSettings = updateLeadPointInput0.Configuration.UseManualLeadInLeadOutSettings;
            MOldLeadPoint = updateLeadPointInput0.OldLeadPoint;
            bool outerCloseShapeLeadPoint = false;
            bool canUseAlternativeLeadSettings = false;
            if (useManualLeadInLeadOutSettings && !flag)
            {
                LeadPoint leadPoint = this;
                if (LeadStrategyHelper.TryCopyModifiedState(this, MOldLeadPoint))
                {
                    if (!canUseAlternativeLeadSettings)
                    {
                        LeadHelper.ApplyLeadSettings(ref leadPoint, updateLeadPointInput0.Configuration.DefaultLeadSettings);
                    }
                    else
                    {
                        LeadHelper.ApplyLeadSettings(ref leadPoint, updateLeadPointInput0.Configuration.AlternativeLeadSettings);
                    }
                }
                else
                {
                    LeadHelper.CopyModifiedLeadDimensions(leadPoint, MOldLeadPoint, DrawObjects, tolerance);
                }
                outerCloseShapeLeadPoint = ManualLeadStrategyHelper.GetOuterCloseShapeLeadPoint(this, nestedShapes, HitWidth, shapeIndexAtPoint, meetPoint, ref isAllowedToValidate, updateLeadPointInput0.WarnIntersectionAction, canUseAlternativeLeadSettings, IsClickedOnLoop, updateLeadPointInput0.TryLeadAt);
            }
            else
            {
                outerCloseShapeLeadPoint = LeadStrategyHelper.GetOuterCloseShapeLeadPoint(updateLeadPointInput0.BevelType, this, MOldLeadPoint, nestedShapes, HitWidth, shapeIndexAtPoint, meetPoint, ref isAllowedToValidate, updateLeadPointInput0.WarnIntersectionAction, canUseAlternativeLeadSettings, IsClickedOnLoop, updateLeadPointInput0.TryLeadAt, flag);
            }
            MOldLeadPoint = null;
            updateLeadPointInput0.IsValid = outerCloseShapeLeadPoint;
            updateLeadPointInput0.IsAllowedToValidate = isAllowedToValidate;
            IsGeneratedBasedOnNewStrategy = true;
        }

        public OuterCloseShapeLeadPoint(NewLeadPointManuallyInput newLeadPointManuallyInput0, double hitWidth)
            : base(newLeadPointManuallyInput0, isInner: false, hitWidth)
        {
        }

        public OuterCloseShapeLeadPoint(UpdateLeadPointInput updateLeadPointInput0, double hitWidth)
            : base(updateLeadPointInput0, isInner: false, hitWidth)
        {
        }

        public OuterCloseShapeLeadPoint(UpdateLeadPointInput updateLeadPointInput0, double hitWidth, bool _)
            : base((updateLeadPointInput0 ?? throw new ArgumentNullException(nameof(updateLeadPointInput0))).Configuration.DefaultLeadSettings, isInner: false)
        {
            CAMShapeTool targetCamShape = updateLeadPointInput0.RequireTargetCamShape();
            CloseShapeTool closeShapeTool = updateLeadPointInput0.TargetShape as CloseShapeTool
                ?? throw new ArgumentException("TargetShape must be a close-shape tool.", nameof(updateLeadPointInput0));
            CamShape = targetCamShape;
            IsOuterLead = true;
            LeadPoint oldLeadPoint = updateLeadPointInput0.RequireOldLeadPoint();
            MOldLeadPoint = oldLeadPoint;
            DrawObjects = oldLeadPoint.DrawObjects.CloneWithSameId();
            OriginalDrawObject = closeShapeTool;
            bool hasSideAndBevelTransition = HasSideAndBevelTransition(closeShapeTool);
            bool leadRejected = false;
            bool useAlternativeSettings = false;
            if (oldLeadPoint.IsModified)
            {
                CopyValuesFromLeadPoint(oldLeadPoint);
            }
            LiloPointOnShape = oldLeadPoint.LiloPointOnShape;
            SetManualCuttingDirectionSettings(updateLeadPointInput0);
            LeadCuttingDirection.SetDirection((LeadCuttingDirection.ManualCuttingDirection != CommonEnums.ERotationDirection.CW) ? CommonEnums.ERotationDirection.CW : CommonEnums.ERotationDirection.CCW);
            bool outerCloseShapeLeadPointForCuttingDirection = LeadStrategyHelper.GetOuterCloseShapeLeadPointForCuttingDirection(this, updateLeadPointInput0, ref leadRejected, useAlternativeSettings, hitWidth, hasSideAndBevelTransition);
            updateLeadPointInput0.IsValid = outerCloseShapeLeadPointForCuttingDirection;
            updateLeadPointInput0.IsAllowedToValidate = updateLeadPointInput0.IsAllowedToValidate;
            CuttingDrawingObjects = null;
            MOldLeadPoint = null;
        }

        protected override LeadPoint CloneMember()
        {
            return new OuterCloseShapeLeadPoint(this);
        }

        /// <summary>Creates the lead of a mirrored or rotated contour.</summary>
        public static LeadPoint? CreateTransformedOuterLead(CAMShapeTool camshapeTool0, CloseShapeTool closeShape, Configuration configuration0, List<CAMShapeTool> camShapes)
        {
            LeadPointValidityInput leadPointValidityInput = LeadPointValidityInput.EnableValidationConditions();
            NewLeadPointInput newLeadPointInput = new(closeShape, camshapeTool0, camShapes, leadPointValidityInput, null, configuration0)
            {
                IsAllowedToValidate = true
            };
            newLeadPointInput.Validity.IsCheckIntersectionWithOtherShapes = true;
            try
            {
                return new OuterCloseShapeLeadPoint(newLeadPointInput);
            }
            catch (LeadPointFailedException)
            {
                if (!CAxisHelper.GetCAxisStatus())
                {
                    CAxisHelper.SetInvalidCAxisWarningMessageStatus();
                    CAxisHelper.SetInvalidShape(camshapeTool0);
                }
                return null;
            }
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
            int deletedIndex = toolPath.IndexOf(this);
            OuterCloseShapeLeadPoint? outerCloseShapeLeadPoint = Clone() as LeadPoint as OuterCloseShapeLeadPoint;
            if (DeleteLeadInLeadOutHelper.DeleteLeadOut(outerCloseShapeLeadPoint))
            {
                LeadHelper.ReplaceLeadPointWithUndo(camCanvas, toolPath, this, outerCloseShapeLeadPoint, deletedIndex);
            }
        }

    }
}
