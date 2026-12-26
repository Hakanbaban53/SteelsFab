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

        public OuterCloseShapeLeadPoint(LeadPoint leadPoint)
            : base(leadPoint)
        {
        }

        public OuterCloseShapeLeadPoint(NewLeadPointInput newLeadPointInput)
            : base((newLeadPointInput ?? throw new ArgumentNullException(nameof(newLeadPointInput))).GetLeadSettings(), isInner: false)
        {
            CAMShapeTool targetCamShape = newLeadPointInput.RequireTargetCamShape();
            List<CAMShapeTool> nestedShapes = newLeadPointInput.NestedShapesOrEmpty;
            bool isAllowedToValidate = newLeadPointInput.IsAllowedToValidate;
            CloseShapeTool closeShapeTool = newLeadPointInput.TargetShape as CloseShapeTool
                ?? throw new ArgumentException("TargetShape must be a close-shape tool.", nameof(newLeadPointInput));
            DrawObjects = MergeBevelToSideWhileSideIsZero(closeShapeTool);
            OriginalDrawObject = closeShapeTool;
            CamShape = targetCamShape;
            IsOuterLead = true;
            bool flag = HasSideAndBevelTransition(closeShapeTool);
            bool useManualLeadInLeadOutSettings = newLeadPointInput.Configuration.UseManualLeadInLeadOutSettings;
            bool outerCloseShapeLeadPoint = false;
            if (useManualLeadInLeadOutSettings && !flag)
            {
                outerCloseShapeLeadPoint = ManualLeadStrategyHelper.GetOuterCloseShapeLeadPoint(this, nestedShapes, ref isAllowedToValidate, newLeadPointInput.WarnIntersectionAction, newLeadPointInput.CanUseAlternativeLeadSettings, newLeadPointInput.LeadLocationStrategy, newLeadPointInput.TryLeadAt);
            }
            else
            {
                outerCloseShapeLeadPoint = LeadStrategyHelper.GetOuterCloseShapeLeadPoint(newLeadPointInput.BevelType, this, nestedShapes, ref isAllowedToValidate, newLeadPointInput.WarnIntersectionAction, newLeadPointInput.LeadLocationStrategy, newLeadPointInput.TryLeadAt, newLeadPointInput.CanUseAlternativeLeadSettings, flag);
                if (flag)
                {
                    LeadPointType = CommonEnums.LeadPointType.TransitBevelLeadpoint;
                }
            }
            newLeadPointInput.IsValid = outerCloseShapeLeadPoint;
            newLeadPointInput.IsAllowedToValidate = isAllowedToValidate;
            IsGeneratedBasedOnNewStrategy = true;
        }

        public OuterCloseShapeLeadPoint(NewLeadPointInput newLeadPointInput, int shapeIndexAtPoint, UnitPoint meetPoint)
            : base((newLeadPointInput ?? throw new ArgumentNullException(nameof(newLeadPointInput))).GetLeadSettings(), isInner: false)
        {
            _ = newLeadPointInput.TargetShape;
            CAMShapeTool targetCamShape = newLeadPointInput.RequireTargetCamShape();
            List<CAMShapeTool> nestedShapes = newLeadPointInput.NestedShapesOrEmpty;
            bool isAllowedToValidate = newLeadPointInput.IsAllowedToValidate;
            CamShape = targetCamShape;
            CloseShapeTool closedShapeOuterLayer = targetCamShape.CAMShapeParam.RequireClosedShapeOuterLayer();
            DrawObjects = MergeBevelToSideWhileSideIsZero(closedShapeOuterLayer);
            OriginalDrawObject = closedShapeOuterLayer;
            IsOuterLead = true;
            bool flag = HasSideAndBevelTransition(closedShapeOuterLayer);
            bool useManualLeadInLeadOutSettings = newLeadPointInput.Configuration.UseManualLeadInLeadOutSettings;
            newLeadPointInput.IsValid = (!useManualLeadInLeadOutSettings || flag) ? LeadStrategyHelper.GetOuterCloseShapeLeadPoint(newLeadPointInput.BevelType, this, MOldLeadPoint, nestedShapes, HitWidth, shapeIndexAtPoint, meetPoint, ref isAllowedToValidate, newLeadPointInput.WarnIntersectionAction, newLeadPointInput.CanUseAlternativeLeadSettings, IsClickedOnLoop, newLeadPointInput.TryLeadAt, flag) : ManualLeadStrategyHelper.GetOuterCloseShapeLeadPoint(this, nestedShapes, HitWidth, shapeIndexAtPoint, meetPoint, ref isAllowedToValidate, newLeadPointInput.WarnIntersectionAction, newLeadPointInput.CanUseAlternativeLeadSettings, IsClickedOnLoop, newLeadPointInput.TryLeadAt);
            newLeadPointInput.IsAllowedToValidate = isAllowedToValidate;
            IsGeneratedBasedOnNewStrategy = true;
        }

        public OuterCloseShapeLeadPoint(UpdateLeadPointInput updateLeadPointInput, int shapeIndexAtPoint, UnitPoint meetPoint, double tolerance = 0.0)
        {
            ArgumentNullException.ThrowIfNull(updateLeadPointInput);
            CAMShapeTool targetCamShape = updateLeadPointInput.RequireTargetCamShape();
            List<CAMShapeTool> nestedShapes = updateLeadPointInput.NestedShapesOrEmpty;
            bool isAllowedToValidate = updateLeadPointInput.IsAllowedToValidate;
            CamShape = targetCamShape;
            CloseShapeTool closeShapeTool = updateLeadPointInput.TargetShape as CloseShapeTool
                ?? throw new ArgumentException("TargetShape must be a close-shape tool.", nameof(updateLeadPointInput));
            DrawObjects = MergeBevelToSideWhileSideIsZero(closeShapeTool);
            OriginalDrawObject = closeShapeTool;
            IsOuterLead = true;
            bool flag = HasSideAndBevelTransition(closeShapeTool);
            bool useManualLeadInLeadOutSettings = updateLeadPointInput.Configuration.UseManualLeadInLeadOutSettings;
            MOldLeadPoint = updateLeadPointInput.OldLeadPoint;
            bool outerCloseShapeLeadPoint = false;
            bool canUseAlternativeLeadSettings = false;
            if (useManualLeadInLeadOutSettings && !flag)
            {
                LeadPoint leadPoint = this;
                if (LeadStrategyHelper.TryCopyModifiedState(this, MOldLeadPoint))
                {
                    if (!canUseAlternativeLeadSettings)
                    {
                        LeadHelper.ApplyLeadSettings(ref leadPoint, updateLeadPointInput.Configuration.DefaultLeadSettings);
                    }
                    else
                    {
                        LeadHelper.ApplyLeadSettings(ref leadPoint, updateLeadPointInput.Configuration.AlternativeLeadSettings);
                    }
                }
                else
                {
                    LeadHelper.CopyModifiedLeadDimensions(leadPoint, MOldLeadPoint, DrawObjects, tolerance);
                }
                outerCloseShapeLeadPoint = ManualLeadStrategyHelper.GetOuterCloseShapeLeadPoint(this, nestedShapes, HitWidth, shapeIndexAtPoint, meetPoint, ref isAllowedToValidate, updateLeadPointInput.WarnIntersectionAction, canUseAlternativeLeadSettings, IsClickedOnLoop, updateLeadPointInput.TryLeadAt);
            }
            else
            {
                outerCloseShapeLeadPoint = LeadStrategyHelper.GetOuterCloseShapeLeadPoint(updateLeadPointInput.BevelType, this, MOldLeadPoint, nestedShapes, HitWidth, shapeIndexAtPoint, meetPoint, ref isAllowedToValidate, updateLeadPointInput.WarnIntersectionAction, canUseAlternativeLeadSettings, IsClickedOnLoop, updateLeadPointInput.TryLeadAt, flag);
            }
            MOldLeadPoint = null;
            updateLeadPointInput.IsValid = outerCloseShapeLeadPoint;
            updateLeadPointInput.IsAllowedToValidate = isAllowedToValidate;
            IsGeneratedBasedOnNewStrategy = true;
        }

        public OuterCloseShapeLeadPoint(NewLeadPointManuallyInput newLeadPointManuallyInput, double hitWidth)
            : base(newLeadPointManuallyInput, isInner: false, hitWidth)
        {
        }

        public OuterCloseShapeLeadPoint(UpdateLeadPointInput updateLeadPointInput, double hitWidth)
            : base(updateLeadPointInput, isInner: false, hitWidth)
        {
        }

        public OuterCloseShapeLeadPoint(UpdateLeadPointInput updateLeadPointInput, double hitWidth, bool _)
            : base((updateLeadPointInput ?? throw new ArgumentNullException(nameof(updateLeadPointInput))).Configuration.DefaultLeadSettings, isInner: false)
        {
            CAMShapeTool targetCamShape = updateLeadPointInput.RequireTargetCamShape();
            CloseShapeTool closeShapeTool = updateLeadPointInput.TargetShape as CloseShapeTool
                ?? throw new ArgumentException("TargetShape must be a close-shape tool.", nameof(updateLeadPointInput));
            CamShape = targetCamShape;
            IsOuterLead = true;
            LeadPoint oldLeadPoint = updateLeadPointInput.RequireOldLeadPoint();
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
            SetManualCuttingDirectionSettings(updateLeadPointInput);
            LeadCuttingDirection.SetDirection((LeadCuttingDirection.ManualCuttingDirection != CommonEnums.ERotationDirection.CW) ? CommonEnums.ERotationDirection.CW : CommonEnums.ERotationDirection.CCW);
            bool outerCloseShapeLeadPointForCuttingDirection = LeadStrategyHelper.GetOuterCloseShapeLeadPointForCuttingDirection(this, updateLeadPointInput, ref leadRejected, useAlternativeSettings, hitWidth, hasSideAndBevelTransition);
            updateLeadPointInput.IsValid = outerCloseShapeLeadPointForCuttingDirection;
            updateLeadPointInput.IsAllowedToValidate = updateLeadPointInput.IsAllowedToValidate;
            CuttingDrawingObjects = null;
            MOldLeadPoint = null;
        }

        protected override LeadPoint CloneMember()
        {
            return new OuterCloseShapeLeadPoint(this);
        }

        /// <summary>Creates the lead of a mirrored or rotated contour.</summary>
        public static LeadPoint? CreateTransformedOuterLead(CAMShapeTool camShapeTool, CloseShapeTool closeShape, Configuration configuration, List<CAMShapeTool> camShapes)
        {
            LeadPointValidityInput leadPointValidityInput = LeadPointValidityInput.EnableValidationConditions();
            NewLeadPointInput newLeadPointInput = new(closeShape, camShapeTool, camShapes, leadPointValidityInput, null, configuration)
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
                    CAxisHelper.SetInvalidShape(camShapeTool);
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
