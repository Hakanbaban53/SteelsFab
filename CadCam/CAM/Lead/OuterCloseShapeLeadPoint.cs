using System;
using System.Collections.Generic;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.Canvases;
using ProtoBuf;

namespace SteelsCAM.CadCam.CAM.Lead
{
    [Serializable]
    [ProtoContract]
    public class OuterCloseShapeLeadPoint : CloseShapeLeadPoint
    {
        public static bool TryAtBisectionalAngle { get; set; }

        public static bool IsClickedOnLoop { get; set; }

        public static double HitWidth { get; set; }

        private static LeadPoint mOldLeadPoint { get; set; }

        public OuterCloseShapeLeadPoint()
        {
        }

        public OuterCloseShapeLeadPoint(LeadPoint leadPoint_0)
            : base(leadPoint_0)
        {
        }

        public OuterCloseShapeLeadPoint(NewLeadPointInput newLeadPointInput_0)
            : base(newLeadPointInput_0.GetLeadSettings(), bool_0: false)
        {
            CAMShapeTool targetCamShape = newLeadPointInput_0.TargetCamShape;
            List<CAMShapeTool> nestedShapes = newLeadPointInput_0.NestedShapes;
            bool bool_ = newLeadPointInput_0.IsAllowedToValidate;
            CloseShapeTool closeShapeTool = newLeadPointInput_0.TargetShape as CloseShapeTool;
            DrawObjects = MergeBevelToSideWhileSideIsZero(closeShapeTool);
            OriginalDrawObject = closeShapeTool;
            CamShape = targetCamShape;
            IsOuterLead = true;
            bool flag = smethod_3(closeShapeTool);
            bool useManualLeadInLeadOutSettings = newLeadPointInput_0.Configuration.UseManualLeadInLeadOutSettings;
            bool flag2 = false;
            if (useManualLeadInLeadOutSettings && !flag)
            {
                flag2 = ManualLeadStrategyHelper.GetOuterCloseShapeLeadPoint(this, nestedShapes, ref bool_, newLeadPointInput_0.WarnIntersectionAction, newLeadPointInput_0.CanUseAlternativeLeadSettings, newLeadPointInput_0.LeadLocationStrategy, newLeadPointInput_0.TryLeadAt);
            }
            else
            {
                flag2 = LeadStrategyHelper.GetOuterCloseShapeLeadPoint(newLeadPointInput_0.BevelType, this, nestedShapes, ref bool_, newLeadPointInput_0.WarnIntersectionAction, newLeadPointInput_0.LeadLocationStrategy, newLeadPointInput_0.TryLeadAt, newLeadPointInput_0.CanUseAlternativeLeadSettings, TryAtBisectionalAngle, flag);
                if (flag)
                {
                    LeadPointType = CommonEnums.LeadPointType.TransitBevelLeadpoint;
                }
            }
            newLeadPointInput_0.IsValid = flag2;
            newLeadPointInput_0.IsAllowedToValidate = bool_;
            IsGeneratedBasedOnNewStrategy = true;
        }

        public OuterCloseShapeLeadPoint(NewLeadPointInput newLeadPointInput_0, int int_0, UnitPoint unitPoint_0)
            : base(newLeadPointInput_0.GetLeadSettings(), bool_0: false)
        {
            _ = newLeadPointInput_0.TargetShape;
            CAMShapeTool targetCamShape = newLeadPointInput_0.TargetCamShape;
            List<CAMShapeTool> nestedShapes = newLeadPointInput_0.NestedShapes;
            bool bool_ = newLeadPointInput_0.IsAllowedToValidate;
            CamShape = targetCamShape;
            CloseShapeTool closedShapeOuterLayer = targetCamShape.CAMShapeParam.ClosedShapeOuterLayer;
            DrawObjects = MergeBevelToSideWhileSideIsZero(closedShapeOuterLayer);
            OriginalDrawObject = closedShapeOuterLayer;
            IsOuterLead = true;
            bool flag = smethod_3(closedShapeOuterLayer);
            bool useManualLeadInLeadOutSettings = newLeadPointInput_0.Configuration.UseManualLeadInLeadOutSettings;
            newLeadPointInput_0.IsValid = (!useManualLeadInLeadOutSettings || flag) ? LeadStrategyHelper.GetOuterCloseShapeLeadPoint(newLeadPointInput_0.BevelType, this, mOldLeadPoint, nestedShapes, HitWidth, int_0, unitPoint_0, ref bool_, newLeadPointInput_0.WarnIntersectionAction, newLeadPointInput_0.CanUseAlternativeLeadSettings, IsClickedOnLoop, TryAtBisectionalAngle, newLeadPointInput_0.TryLeadAt, flag) : ManualLeadStrategyHelper.GetOuterCloseShapeLeadPoint(this, nestedShapes, HitWidth, int_0, unitPoint_0, ref bool_, newLeadPointInput_0.WarnIntersectionAction, newLeadPointInput_0.CanUseAlternativeLeadSettings, IsClickedOnLoop, newLeadPointInput_0.TryLeadAt);
            newLeadPointInput_0.IsAllowedToValidate = bool_;
            IsGeneratedBasedOnNewStrategy = true;
        }

        public OuterCloseShapeLeadPoint(UpdateLeadPointInput updateLeadPointInput_0, int int_0, UnitPoint unitPoint_0, double double_0 = 0.0)
        {
            CAMShapeTool targetCamShape = updateLeadPointInput_0.TargetCamShape;
            List<CAMShapeTool> nestedShapes = updateLeadPointInput_0.NestedShapes;
            bool bool_ = updateLeadPointInput_0.IsAllowedToValidate;
            CamShape = targetCamShape;
            CloseShapeTool closeShapeTool = updateLeadPointInput_0.TargetShape as CloseShapeTool;
            DrawObjects = MergeBevelToSideWhileSideIsZero(closeShapeTool);
            OriginalDrawObject = closeShapeTool;
            IsOuterLead = true;
            bool flag = smethod_3(closeShapeTool);
            bool useManualLeadInLeadOutSettings = updateLeadPointInput_0.Configuration.UseManualLeadInLeadOutSettings;
            mOldLeadPoint = updateLeadPointInput_0.OldLeadPoint;
            bool flag2 = false;
            bool flag3 = false;
            if (useManualLeadInLeadOutSettings && !flag)
            {
                LeadPoint leadPoint_ = this;
                if (LeadStrategyHelper.smethod_38(this, mOldLeadPoint))
                {
                    if (!flag3)
                    {
                        LeadHelper.smethod_104(ref leadPoint_, updateLeadPointInput_0.Configuration.DefaultLeadSettings);
                    }
                    else
                    {
                        LeadHelper.smethod_104(ref leadPoint_, updateLeadPointInput_0.Configuration.AlternativeLeadSettings);
                    }
                }
                else
                {
                    LeadHelper.smethod_106(ref leadPoint_, mOldLeadPoint, DrawObjects, double_0);
                }
                flag2 = ManualLeadStrategyHelper.GetOuterCloseShapeLeadPoint(this, nestedShapes, HitWidth, int_0, unitPoint_0, ref bool_, updateLeadPointInput_0.WarnIntersectionAction, flag3, IsClickedOnLoop, updateLeadPointInput_0.TryLeadAt);
            }
            else
            {
                flag2 = LeadStrategyHelper.GetOuterCloseShapeLeadPoint(updateLeadPointInput_0.BevelType, this, mOldLeadPoint, nestedShapes, HitWidth, int_0, unitPoint_0, ref bool_, updateLeadPointInput_0.WarnIntersectionAction, flag3, IsClickedOnLoop, TryAtBisectionalAngle, updateLeadPointInput_0.TryLeadAt, flag);
            }
            mOldLeadPoint = null;
            updateLeadPointInput_0.IsValid = flag2;
            updateLeadPointInput_0.IsAllowedToValidate = bool_;
            IsGeneratedBasedOnNewStrategy = true;
        }

        public OuterCloseShapeLeadPoint(NewLeadPointManuallyInput newLeadPointManuallyInput_0, double double_0)
            : base(newLeadPointManuallyInput_0, bool_0: false, double_0)
        {
        }

        public OuterCloseShapeLeadPoint(UpdateLeadPointInput updateLeadPointInput_0, double double_0)
            : base(updateLeadPointInput_0, bool_0: false, double_0)
        {
        }

        public OuterCloseShapeLeadPoint(UpdateLeadPointInput updateLeadPointInput_0, double double_0, bool bool_0)
            : base(updateLeadPointInput_0.Configuration.DefaultLeadSettings, bool_0: false)
        {
            CAMShapeTool targetCamShape = updateLeadPointInput_0.TargetCamShape;
            CloseShapeTool closeShapeTool = updateLeadPointInput_0.TargetShape as CloseShapeTool;
            CamShape = targetCamShape;
            IsOuterLead = true;
            mOldLeadPoint = updateLeadPointInput_0.OldLeadPoint;
            DrawObjects = mOldLeadPoint.DrawObjects.CloneWithSameId();
            OriginalDrawObject = closeShapeTool;
            bool bool_1 = smethod_3(closeShapeTool);
            bool bool_2 = false;
            bool bool_3 = false;
            bool bool_4 = false;
            if (mOldLeadPoint.IsModified)
            {
                CopyValuesFromLeadPoint(mOldLeadPoint);
            }
            LiloPointOnShape = mOldLeadPoint.LiloPointOnShape;
            SetManualCuttingDirectionSettings(updateLeadPointInput_0);
            LeadCuttingDirection.SetDirection((LeadCuttingDirection.ManualCuttingDirection != CommonEnums.eRotationDirection.CW) ? CommonEnums.eRotationDirection.CW : CommonEnums.eRotationDirection.CCW);
            bool outerCloseShapeLeadPointForCuttingDirection = LeadStrategyHelper.GetOuterCloseShapeLeadPointForCuttingDirection(this, updateLeadPointInput_0, ref bool_2, CuttingOrderHelper.smethod_34(), bool_3, bool_4, double_0, bool_1);
            updateLeadPointInput_0.IsValid = outerCloseShapeLeadPointForCuttingDirection;
            updateLeadPointInput_0.IsAllowedToValidate = updateLeadPointInput_0.IsAllowedToValidate;
            CuttingDrawingObjects = null;
            mOldLeadPoint = null;
        }

        protected override LeadPoint CloneMember()
        {
            return new OuterCloseShapeLeadPoint(this);
        }

        public static LeadPoint RotateOuterCloseShapeLeadPoint(CAMShapeTool camshapeTool_0, CloseShapeTool closeShapeTool_0, Configuration configuration_0, List<CAMShapeTool> list_0)
        {
            LeadPointValidityInput leadPointValidityInput_ = LeadPointValidityInput.EnableValidationConditions();
            NewLeadPointInput newLeadPointInput = new(null, camshapeTool_0, null, leadPointValidityInput_, null, configuration_0);
            newLeadPointInput.IsAllowedToValidate = true;
            newLeadPointInput.TargetCamShape = camshapeTool_0;
            newLeadPointInput.TargetShape = closeShapeTool_0;
            newLeadPointInput.Validity.IsCheckIntersectionWithOtherShapes = true;
            newLeadPointInput.NestedShapes = list_0;
            try
            {
                return new OuterCloseShapeLeadPoint(newLeadPointInput);
            }
            catch (LeadPointFailedException)
            {
                if (!CAxisHelper.GetCAxisStatus())
                {
                    CAxisHelper.SetInvalidCAxisWarningMessageStatus();
                    CAxisHelper.SetInvalidShape(camshapeTool_0);
                }
                return null;
            }
        }

        public static LeadPoint MirrorOuterCloseShapeLeadPoint(CAMShapeTool camshapeTool_0, CloseShapeTool closeShapeTool_0, Configuration configuration_0, List<CAMShapeTool> list_0)
        {
            LeadPointValidityInput leadPointValidityInput_ = LeadPointValidityInput.EnableValidationConditions();
            NewLeadPointInput newLeadPointInput = new(null, camshapeTool_0, null, leadPointValidityInput_, null, configuration_0);
            newLeadPointInput.IsAllowedToValidate = true;
            newLeadPointInput.TargetCamShape = camshapeTool_0;
            newLeadPointInput.TargetShape = closeShapeTool_0;
            newLeadPointInput.Validity.IsCheckIntersectionWithOtherShapes = true;
            newLeadPointInput.NestedShapes = list_0;
            try
            {
                return new OuterCloseShapeLeadPoint(newLeadPointInput);
            }
            catch (LeadPointFailedException)
            {
                if (!CAxisHelper.GetCAxisStatus())
                {
                    CAxisHelper.SetInvalidCAxisWarningMessageStatus();
                    CAxisHelper.SetInvalidShape(camshapeTool_0);
                }
                return null;
            }
        }

        public override void DeleteLead(CamCanvas camCanvas, bool deleteLeadIn, int childLeadPointIndex)
        {
            ToolPath toolPath = camCanvas.ToolPath;
            if (deleteLeadIn)
            {
                DeleteLeadInLeadOutHelper.DeleteLeadIn(toolPath, this);
                return;
            }
            int int_ = toolPath.IndexOf(this);
            OuterCloseShapeLeadPoint outerCloseShapeLeadPoint = Clone() as LeadPoint as OuterCloseShapeLeadPoint;
            if (DeleteLeadInLeadOutHelper.DeleteLeadOut(outerCloseShapeLeadPoint))
            {
                LeadHelper.smethod_91(camCanvas, toolPath, this, outerCloseShapeLeadPoint, int_);
            }
        }

    }
}
