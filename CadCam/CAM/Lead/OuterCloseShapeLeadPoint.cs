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
            : base((newLeadPointInput0 ?? throw new ArgumentNullException(nameof(newLeadPointInput0))).GetLeadSettings(), bool0: false)
        {
            CAMShapeTool targetCamShape = newLeadPointInput0.RequireTargetCamShape();
            List<CAMShapeTool> nestedShapes = newLeadPointInput0.NestedShapesOrEmpty;
            bool bool_ = newLeadPointInput0.IsAllowedToValidate;
            CloseShapeTool closeShapeTool = newLeadPointInput0.TargetShape as CloseShapeTool
                ?? throw new ArgumentException("TargetShape must be a close-shape tool.", nameof(newLeadPointInput0));
            DrawObjects = MergeBevelToSideWhileSideIsZero(closeShapeTool);
            OriginalDrawObject = closeShapeTool;
            CamShape = targetCamShape;
            IsOuterLead = true;
            bool flag = HasSideAndBevelTransition(closeShapeTool);
            bool useManualLeadInLeadOutSettings = newLeadPointInput0.Configuration.UseManualLeadInLeadOutSettings;
            bool flag2 = false;
            if (useManualLeadInLeadOutSettings && !flag)
            {
                flag2 = ManualLeadStrategyHelper.GetOuterCloseShapeLeadPoint(this, nestedShapes, ref bool_, newLeadPointInput0.WarnIntersectionAction, newLeadPointInput0.CanUseAlternativeLeadSettings, newLeadPointInput0.LeadLocationStrategy, newLeadPointInput0.TryLeadAt);
            }
            else
            {
                flag2 = LeadStrategyHelper.GetOuterCloseShapeLeadPoint(newLeadPointInput0.BevelType, this, nestedShapes, ref bool_, newLeadPointInput0.WarnIntersectionAction, newLeadPointInput0.LeadLocationStrategy, newLeadPointInput0.TryLeadAt, newLeadPointInput0.CanUseAlternativeLeadSettings, flag);
                if (flag)
                {
                    LeadPointType = CommonEnums.LeadPointType.TransitBevelLeadpoint;
                }
            }
            newLeadPointInput0.IsValid = flag2;
            newLeadPointInput0.IsAllowedToValidate = bool_;
            IsGeneratedBasedOnNewStrategy = true;
        }

        public OuterCloseShapeLeadPoint(NewLeadPointInput newLeadPointInput0, int int0, UnitPoint unitPoint0)
            : base((newLeadPointInput0 ?? throw new ArgumentNullException(nameof(newLeadPointInput0))).GetLeadSettings(), bool0: false)
        {
            _ = newLeadPointInput0.TargetShape;
            CAMShapeTool targetCamShape = newLeadPointInput0.RequireTargetCamShape();
            List<CAMShapeTool> nestedShapes = newLeadPointInput0.NestedShapesOrEmpty;
            bool bool_ = newLeadPointInput0.IsAllowedToValidate;
            CamShape = targetCamShape;
            CloseShapeTool closedShapeOuterLayer = targetCamShape.CAMShapeParam.RequireClosedShapeOuterLayer();
            DrawObjects = MergeBevelToSideWhileSideIsZero(closedShapeOuterLayer);
            OriginalDrawObject = closedShapeOuterLayer;
            IsOuterLead = true;
            bool flag = HasSideAndBevelTransition(closedShapeOuterLayer);
            bool useManualLeadInLeadOutSettings = newLeadPointInput0.Configuration.UseManualLeadInLeadOutSettings;
            newLeadPointInput0.IsValid = (!useManualLeadInLeadOutSettings || flag) ? LeadStrategyHelper.GetOuterCloseShapeLeadPoint(newLeadPointInput0.BevelType, this, MOldLeadPoint, nestedShapes, HitWidth, int0, unitPoint0, ref bool_, newLeadPointInput0.WarnIntersectionAction, newLeadPointInput0.CanUseAlternativeLeadSettings, IsClickedOnLoop, newLeadPointInput0.TryLeadAt, flag) : ManualLeadStrategyHelper.GetOuterCloseShapeLeadPoint(this, nestedShapes, HitWidth, int0, unitPoint0, ref bool_, newLeadPointInput0.WarnIntersectionAction, newLeadPointInput0.CanUseAlternativeLeadSettings, IsClickedOnLoop, newLeadPointInput0.TryLeadAt);
            newLeadPointInput0.IsAllowedToValidate = bool_;
            IsGeneratedBasedOnNewStrategy = true;
        }

        public OuterCloseShapeLeadPoint(UpdateLeadPointInput updateLeadPointInput0, int int0, UnitPoint unitPoint0, double double0 = 0.0)
        {
            ArgumentNullException.ThrowIfNull(updateLeadPointInput0);
            CAMShapeTool targetCamShape = updateLeadPointInput0.RequireTargetCamShape();
            List<CAMShapeTool> nestedShapes = updateLeadPointInput0.NestedShapesOrEmpty;
            bool bool_ = updateLeadPointInput0.IsAllowedToValidate;
            CamShape = targetCamShape;
            CloseShapeTool closeShapeTool = updateLeadPointInput0.TargetShape as CloseShapeTool
                ?? throw new ArgumentException("TargetShape must be a close-shape tool.", nameof(updateLeadPointInput0));
            DrawObjects = MergeBevelToSideWhileSideIsZero(closeShapeTool);
            OriginalDrawObject = closeShapeTool;
            IsOuterLead = true;
            bool flag = HasSideAndBevelTransition(closeShapeTool);
            bool useManualLeadInLeadOutSettings = updateLeadPointInput0.Configuration.UseManualLeadInLeadOutSettings;
            MOldLeadPoint = updateLeadPointInput0.OldLeadPoint;
            bool flag2 = false;
            bool flag3 = false;
            if (useManualLeadInLeadOutSettings && !flag)
            {
                LeadPoint leadPoint_ = this;
                if (LeadStrategyHelper.TryCopyModifiedState(this, MOldLeadPoint))
                {
                    if (!flag3)
                    {
                        LeadHelper.ApplyLeadSettings(ref leadPoint_, updateLeadPointInput0.Configuration.DefaultLeadSettings);
                    }
                    else
                    {
                        LeadHelper.ApplyLeadSettings(ref leadPoint_, updateLeadPointInput0.Configuration.AlternativeLeadSettings);
                    }
                }
                else
                {
                    LeadHelper.CopyModifiedLeadDimensions(leadPoint_, MOldLeadPoint, DrawObjects, double0);
                }
                flag2 = ManualLeadStrategyHelper.GetOuterCloseShapeLeadPoint(this, nestedShapes, HitWidth, int0, unitPoint0, ref bool_, updateLeadPointInput0.WarnIntersectionAction, flag3, IsClickedOnLoop, updateLeadPointInput0.TryLeadAt);
            }
            else
            {
                flag2 = LeadStrategyHelper.GetOuterCloseShapeLeadPoint(updateLeadPointInput0.BevelType, this, MOldLeadPoint, nestedShapes, HitWidth, int0, unitPoint0, ref bool_, updateLeadPointInput0.WarnIntersectionAction, flag3, IsClickedOnLoop, updateLeadPointInput0.TryLeadAt, flag);
            }
            MOldLeadPoint = null;
            updateLeadPointInput0.IsValid = flag2;
            updateLeadPointInput0.IsAllowedToValidate = bool_;
            IsGeneratedBasedOnNewStrategy = true;
        }

        public OuterCloseShapeLeadPoint(NewLeadPointManuallyInput newLeadPointManuallyInput0, double double0)
            : base(newLeadPointManuallyInput0, bool0: false, double0)
        {
        }

        public OuterCloseShapeLeadPoint(UpdateLeadPointInput updateLeadPointInput0, double double0)
            : base(updateLeadPointInput0, bool0: false, double0)
        {
        }

        public OuterCloseShapeLeadPoint(UpdateLeadPointInput updateLeadPointInput0, double double0, bool _)
            : base((updateLeadPointInput0 ?? throw new ArgumentNullException(nameof(updateLeadPointInput0))).Configuration.DefaultLeadSettings, bool0: false)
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
            bool bool_1 = HasSideAndBevelTransition(closeShapeTool);
            bool bool_2 = false;
            bool bool_3 = false;
            if (oldLeadPoint.IsModified)
            {
                CopyValuesFromLeadPoint(oldLeadPoint);
            }
            LiloPointOnShape = oldLeadPoint.LiloPointOnShape;
            SetManualCuttingDirectionSettings(updateLeadPointInput0);
            LeadCuttingDirection.SetDirection((LeadCuttingDirection.ManualCuttingDirection != CommonEnums.ERotationDirection.CW) ? CommonEnums.ERotationDirection.CW : CommonEnums.ERotationDirection.CCW);
            bool outerCloseShapeLeadPointForCuttingDirection = LeadStrategyHelper.GetOuterCloseShapeLeadPointForCuttingDirection(this, updateLeadPointInput0, ref bool_2, bool_3, double0, bool_1);
            updateLeadPointInput0.IsValid = outerCloseShapeLeadPointForCuttingDirection;
            updateLeadPointInput0.IsAllowedToValidate = updateLeadPointInput0.IsAllowedToValidate;
            CuttingDrawingObjects = null;
            MOldLeadPoint = null;
        }

        protected override LeadPoint CloneMember()
        {
            return new OuterCloseShapeLeadPoint(this);
        }

        public static LeadPoint? RotateOuterCloseShapeLeadPoint(CAMShapeTool camshapeTool0, CloseShapeTool closeShapeTool0, Configuration configuration0, List<CAMShapeTool> list0)
        {
            LeadPointValidityInput leadPointValidityInput_ = LeadPointValidityInput.EnableValidationConditions();
            NewLeadPointInput newLeadPointInput = new(closeShapeTool0, camshapeTool0, list0, leadPointValidityInput_, null, configuration0)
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

        public static LeadPoint? MirrorOuterCloseShapeLeadPoint(CAMShapeTool camshapeTool0, CloseShapeTool closeShapeTool0, Configuration configuration0, List<CAMShapeTool> list0)
        {
            LeadPointValidityInput leadPointValidityInput_ = LeadPointValidityInput.EnableValidationConditions();
            NewLeadPointInput newLeadPointInput = new(closeShapeTool0, camshapeTool0, list0, leadPointValidityInput_, null, configuration0)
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
            int int_ = toolPath.IndexOf(this);
            OuterCloseShapeLeadPoint? outerCloseShapeLeadPoint = Clone() as LeadPoint as OuterCloseShapeLeadPoint;
            if (DeleteLeadInLeadOutHelper.DeleteLeadOut(outerCloseShapeLeadPoint))
            {
                LeadHelper.ReplaceLeadPointWithUndo(camCanvas, toolPath, this, outerCloseShapeLeadPoint, int_);
            }
        }

    }
}
