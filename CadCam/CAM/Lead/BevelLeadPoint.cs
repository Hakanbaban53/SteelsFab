using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.CAM.Toolpaths;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System;
using System.Collections.Generic;
using System.Linq;
using ProtoBuf;

namespace SteelsFab.CadCam.CAM.Lead
{
    [ProtoContract]
    internal class BevelLeadPoint : LeadPoint
    {
        [ProtoMember(1, AsReference = true)]
        public CloseShapeTool? OriginalSideCloseShape;

        internal CloseShapeTool RequireOriginalSideCloseShape()
        {
            return OriginalSideCloseShape
                ?? throw new InvalidOperationException("The lead point has no original side shape.");
        }

        [ProtoMember(2)]
        private readonly bool isInnerCloseShape;

        private readonly double cuttingOffset;

        private double MExtraOffsetDistance { get; set; }

        public BevelLeadPoint()
        {
        }

        public BevelLeadPoint(BevelLeadPoint bevelLeadPoint0)
            : base(bevelLeadPoint0)
        {
            ArgumentNullException.ThrowIfNull(bevelLeadPoint0);
            OriginalSideCloseShape = bevelLeadPoint0.OriginalSideCloseShape;
        }

        public BevelLeadPoint(BevelLeadPoint bevelLeadPoint0, bool bool0)
            : base(bevelLeadPoint0, bool0)
        {
            ArgumentNullException.ThrowIfNull(bevelLeadPoint0);
            OriginalSideCloseShape = bevelLeadPoint0.OriginalSideCloseShape;
        }

        public BevelLeadPoint(NewLeadPointInput newLeadPointInput0, IDrawObject idrawObject0)
            : base((newLeadPointInput0 ?? throw new ArgumentNullException(nameof(newLeadPointInput0))).GetLeadSettings(), !GetTargetCloseShape(newLeadPointInput0).IsOuterShape)
        {
            ArgumentNullException.ThrowIfNull(newLeadPointInput0.OriginalSideCloseShape);
            CloseShapeTool closeShapeTool = GetTargetCloseShape(newLeadPointInput0);
            bool flag;
            if (!(flag = BevelShapeHelper.IsBevelAppliedOnEdges(newLeadPointInput0.OriginalSideCloseShape)))
            {
                flag = BevelShapeHelper.IsBevelExistOnEdgesOnly(newLeadPointInput0.OriginalSideCloseShape, newLeadPointInput0.BevelType);
            }
            if (BevelShapeHelper.CanBevelEdgesMakeCloseShapeBasedOnObjectsConnection(newLeadPointInput0.OriginalSideCloseShape, newLeadPointInput0.BevelType))
            {
                flag = false;
            }
            OriginalSideCloseShape = newLeadPointInput0.OriginalSideCloseShape;
            IsLiloPointOnShapeDifferent = false;
            if (flag)
            {
                IsLiloPointOnShapeDifferent = true;
            }
            CAMShapeTool targetCamShape = newLeadPointInput0.RequireTargetCamShape();
            Type = newLeadPointInput0.BevelType;
            isInnerCloseShape = !closeShapeTool.IsOuterShape;
            IsOuterLead = !isInnerCloseShape;
            CuttingDirection = (!isInnerCloseShape) ? CommonEnums.ERotationDirection.CW : CommonEnums.ERotationDirection.CCW;
            LeadCuttingDirection.SetDirection(CuttingDirection);
            OperationMode = CommonEnums.EOperationMode.Cutting;
            DrawObjects = closeShapeTool.CloseShapeParam.DrawingObjects.CloneWithSameId();
            CamShape = targetCamShape;
            OriginalDrawObject = idrawObject0;
            cuttingOffset = LeadFormulas.Smethod1(newLeadPointInput0.Configuration, IsOuterLead);
            if (flag)
            {
                if (!TryPlaceLeads(newLeadPointInput0, this))
                {
                    throw new LeadPointFailedException();
                }
            }
            else
            {
                bool bool_ = newLeadPointInput0.IsAllowedToValidate;
                BevelCloseShapeLeadPoint? bevelCloseShapeLeadPoint = BevelCloseShapeLeadPoint.GetOldLeadPoint();
                if (bevelCloseShapeLeadPoint != null && bevelCloseShapeLeadPoint.BevelLeadPoints.Count == 1)
                {
                    BevelLeadPoint bevelLeadPoint = bevelCloseShapeLeadPoint.BevelLeadPoints[0];
                    if (bevelLeadPoint != null)
                    {
                        _ = LastCutEdgeHelper.CopyLastCutParameter(bevelLeadPoint.DrawObjects, DrawObjects);
                    }
                }
                bool flag2 = TryPlaceOuterContourLead(newLeadPointInput0, closeShapeTool, this, newLeadPointInput0.NestedShapesOrEmpty, ref bool_, newLeadPointInput0.WarnIntersectionAction, newLeadPointInput0.CanUseAlternativeLeadSettings);
                newLeadPointInput0.IsValid = flag2;
                newLeadPointInput0.IsAllowedToValidate = bool_;
                IsGeneratedBasedOnNewStrategy = true;
                if (!flag2)
                {
                    throw new LeadPointFailedException();
                }
            }
            if (newLeadPointInput0.Configuration.IsLaserMachine)
            {
                LeadStrategyHelper.ResetLeadOut(this);
            }
        }

        public BevelLeadPoint(UpdateLeadPointInput updateLeadPointInput0, IDrawObject idrawObject0, bool bool0)
        {
            bool flag = false;
            ArgumentNullException.ThrowIfNull(updateLeadPointInput0);
            OriginalSideCloseShape = updateLeadPointInput0.OriginalSideCloseShape;
            IsLiloPointOnShapeDifferent = false;
            CloseShapeTool closeShapeTool = GetTargetCloseShape(updateLeadPointInput0.RequireTargetShape());
            CAMShapeTool targetCamShape = updateLeadPointInput0.RequireTargetCamShape();
            Type = updateLeadPointInput0.BevelType;
            isInnerCloseShape = !closeShapeTool.IsOuterShape;
            IsOuterLead = !isInnerCloseShape;
            CuttingDirection = (!isInnerCloseShape) ? CommonEnums.ERotationDirection.CW : CommonEnums.ERotationDirection.CCW;
            OperationMode = CommonEnums.EOperationMode.Cutting;
            DrawObjects = closeShapeTool.CloseShapeParam.DrawingObjects.CloneWithSameId();
            CamShape = targetCamShape;
            OriginalDrawObject = idrawObject0;
            cuttingOffset = LeadFormulas.Smethod1(updateLeadPointInput0.Configuration, IsOuterLead);
            if (!flag)
            {
                bool bool_1 = updateLeadPointInput0.IsAllowedToValidate;
                BevelCloseShapeLeadPoint? bevelCloseShapeLeadPoint = BevelCloseShapeLeadPoint.GetOldLeadPoint();
                if (bevelCloseShapeLeadPoint != null && bevelCloseShapeLeadPoint.BevelLeadPoints.Count == 1)
                {
                    BevelLeadPoint bevelLeadPoint = bevelCloseShapeLeadPoint.BevelLeadPoints[0];
                    if (bevelLeadPoint != null)
                    {
                        _ = LastCutEdgeHelper.CopyLastCutParameter(bevelLeadPoint.DrawObjects, DrawObjects);
                    }
                }
                bool flag2 = TryUpdateOuterContourLead(updateLeadPointInput0, closeShapeTool, this, updateLeadPointInput0.NestedShapesOrEmpty, ref bool_1, bool_1: false, bool0);
                updateLeadPointInput0.IsValid = flag2;
                updateLeadPointInput0.IsAllowedToValidate = bool_1;
                IsGeneratedBasedOnNewStrategy = true;
                if (!flag2)
                {
                    throw new LeadPointFailedException();
                }
            }
            if (updateLeadPointInput0.Configuration.IsLaserMachine)
            {
                LeadStrategyHelper.ResetLeadOut(this);
            }
        }

        public BevelLeadPoint(UpdateLeadPointInput updateLeadPointInput0, IDrawObject idrawObject0, bool _, bool bool1)
        {
            ArgumentNullException.ThrowIfNull(updateLeadPointInput0);
            OriginalSideCloseShape = updateLeadPointInput0.OriginalSideCloseShape;
            IsLiloPointOnShapeDifferent = false;
            CloseShapeTool closeShapeTool = GetTargetCloseShape(updateLeadPointInput0.RequireTargetShape());
            CAMShapeTool targetCamShape = updateLeadPointInput0.RequireTargetCamShape();
            Type = updateLeadPointInput0.BevelType;
            isInnerCloseShape = !closeShapeTool.IsOuterShape;
            IsOuterLead = !isInnerCloseShape;
            CuttingDirection = (!isInnerCloseShape) ? CommonEnums.ERotationDirection.CW : CommonEnums.ERotationDirection.CCW;
            OperationMode = CommonEnums.EOperationMode.Cutting;
            bool flag = closeShapeTool.CloseShapeParam.DrawingObjects[0].ObjectType == CommonEnums.EShape.Circle;
            DrawObjects = (!bool1) ? updateLeadPointInput0.RequireOldLeadPoint().DrawObjects : closeShapeTool.CloseShapeParam.DrawingObjects.CloneWithSameId();
            if (flag)
            {
                DrawObjects = closeShapeTool.CloseShapeParam.DrawingObjects.CloneWithSameId();
            }
            CamShape = targetCamShape;
            OriginalDrawObject = idrawObject0;
            cuttingOffset = LeadFormulas.Smethod1(updateLeadPointInput0.Configuration, IsOuterLead);
            if (updateLeadPointInput0.RequireOldLeadPoint().IsModified)
            {
                CopyValuesFromLeadPoint(updateLeadPointInput0.RequireOldLeadPoint());
            }
            LiloPointOnShape = updateLeadPointInput0.RequireOldLeadPoint().LiloPointOnShape;
            SetManualCuttingDirectionSettings(updateLeadPointInput0);
            bool bool_2 = updateLeadPointInput0.IsAllowedToValidate;
            BevelCloseShapeLeadPoint? bevelCloseShapeLeadPoint = BevelCloseShapeLeadPoint.GetOldLeadPoint();
            if (bevelCloseShapeLeadPoint != null && bevelCloseShapeLeadPoint.BevelLeadPoints.Count == 1)
            {
                BevelLeadPoint bevelLeadPoint = bevelCloseShapeLeadPoint.BevelLeadPoints[0];
                if (bevelLeadPoint != null)
                {
                    _ = LastCutEdgeHelper.CopyLastCutParameter(bevelLeadPoint.DrawObjects, DrawObjects);
                }
            }
            LeadCuttingDirection.SetDirection((LeadCuttingDirection.ManualCuttingDirection != CommonEnums.ERotationDirection.CW) ? CommonEnums.ERotationDirection.CW : CommonEnums.ERotationDirection.CCW);
            bool flag2 = TryMoveOuterContourLead(updateLeadPointInput0, closeShapeTool, this, ref bool_2);
            updateLeadPointInput0.IsValid = flag2;
            updateLeadPointInput0.IsAllowedToValidate = bool_2;
            IsGeneratedBasedOnNewStrategy = true;
            if (!flag2)
            {
                throw new LeadPointFailedException();
            }
            if (updateLeadPointInput0.Configuration.IsLaserMachine)
            {
                LeadStrategyHelper.ResetLeadOut(this);
            }
        }

        public BevelLeadPoint(UpdateLeadPointInput updateLeadPointInput0, IDrawObject idrawObject0, bool bool0, bool _, bool bool2)
            : base((updateLeadPointInput0 ?? throw new ArgumentNullException(nameof(updateLeadPointInput0))).Configuration.DefaultLeadSettings, bool2)
        {
            OriginalSideCloseShape = updateLeadPointInput0.OriginalSideCloseShape;
            IsLiloPointOnShapeDifferent = false;
            if (bool0)
            {
                IsLiloPointOnShapeDifferent = true;
                CloseShapeTool closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(updateLeadPointInput0.RequireOldLeadPoint().DrawObjects, bool0: true)
                    ?? throw new LeadPointFailedException();
                closeShapeTool.IsOuterShape = !bool2;
                updateLeadPointInput0.TargetShape = closeShapeTool;
            }
            CloseShapeTool closeShapeTool2 = GetTargetCloseShape(updateLeadPointInput0.RequireTargetShape());
            CAMShapeTool targetCamShape = updateLeadPointInput0.RequireTargetCamShape();
            Type = updateLeadPointInput0.BevelType;
            isInnerCloseShape = !closeShapeTool2.IsOuterShape;
            IsOuterLead = !isInnerCloseShape;
            CuttingDirection = (!isInnerCloseShape) ? CommonEnums.ERotationDirection.CW : CommonEnums.ERotationDirection.CCW;
            OperationMode = CommonEnums.EOperationMode.Cutting;
            DrawObjects = closeShapeTool2.CloseShapeParam.DrawingObjects.CloneWithSameId();
            CamShape = targetCamShape;
            OriginalDrawObject = idrawObject0;
            cuttingOffset = LeadFormulas.Smethod1(updateLeadPointInput0.Configuration, IsOuterLead);
            if (updateLeadPointInput0.RequireOldLeadPoint().IsModified)
            {
                CopyValuesFromLeadPoint(updateLeadPointInput0.RequireOldLeadPoint());
            }
            SetManualCuttingDirectionSettings(updateLeadPointInput0);
            LeadCuttingDirection.SetDirection((LeadCuttingDirection.ManualCuttingDirection != CommonEnums.ERotationDirection.CW) ? CommonEnums.ERotationDirection.CW : CommonEnums.ERotationDirection.CCW);
            if (bool0 && !TryUpdateLeads(updateLeadPointInput0, this))
            {
                throw new LeadPointFailedException();
            }
            if (updateLeadPointInput0.Configuration.IsLaserMachine)
            {
                LeadStrategyHelper.ResetLeadOut(this);
            }
            updateLeadPointInput0.IsValid = true;
            updateLeadPointInput0.IsAllowedToValidate = updateLeadPointInput0.IsAllowedToValidate;
            IsGeneratedBasedOnNewStrategy = true;
        }

        private bool TryPlaceLeads(NewLeadPointInput newLeadPointInput_0, LeadPoint leadPoint_0)
        {
            List<IDrawObject> drawObjects = leadPoint_0.DrawObjects;
            bool bool_ = true;
            List<IDrawObject> list_ = ShapeHelper.ConvertShapesToLinesAndCurves(drawObjects);
            ShapeHelper.ConnectShapes(ref list_);
            leadPoint_0.DrawObjects = list_;
            Configuration configuration = Configuration.GetConfiguration();
            IDrawObject idrawObject_ = leadPoint_0.DrawObjects.First();
            IDrawObject drawObject = leadPoint_0.DrawObjects.Last();
            UnitPoint startPoint = ShapeHelper.GetStartPoint(idrawObject_);
            UnitPoint endPoint = ShapeHelper.GetEndPoint(drawObject);
            leadPoint_0.LiPointOnShape = startPoint;
            leadPoint_0.LoPointOnShape = endPoint;
            if (isInnerCloseShape)
            {
                leadPoint_0.IsLeadInAsArcSelected = true;
                leadPoint_0.IsLeadOutAsArcSelected = true;
            }
            return TryPlaceCornerLeads(idrawObject_, drawObject, leadPoint_0, startPoint, endPoint, configuration, newLeadPointInput_0.BevelType, ref bool_, newLeadPointInput_0.NestedShapesOrEmpty, newLeadPointInput_0.WarnIntersectionAction);
        }

        private bool TryUpdateLeads(UpdateLeadPointInput updateLeadPointInput_0, LeadPoint leadPoint_0)
        {
            List<IDrawObject> list_ = leadPoint_0.DrawObjects.CloneWithSameId();
            bool bool_ = true;
            List<IDrawObject> list_2 = ShapeHelper.ConvertShapesToLinesAndCurves(list_);
            ShapeHelper.ConnectShapes(ref list_2);
            if (leadPoint_0.LeadCuttingDirection.ManualCuttingDirection != leadPoint_0.CuttingDirection)
            {
                ShapeHelper.ReverseShapes(ref list_2);
            }
            Configuration configuration = Configuration.GetConfiguration();
            leadPoint_0.CuttingDrawingObjects = list_2;
            IDrawObject idrawObject_ = list_2.First();
            IDrawObject drawObject = list_2.Last();
            UnitPoint startPoint = ShapeHelper.GetStartPoint(idrawObject_);
            UnitPoint endPoint = ShapeHelper.GetEndPoint(drawObject);
            leadPoint_0.LiPointOnShape = startPoint;
            leadPoint_0.LoPointOnShape = endPoint;
            if (isInnerCloseShape)
            {
                leadPoint_0.IsLeadInAsArcSelected = true;
                leadPoint_0.IsLeadOutAsArcSelected = true;
            }
            return TryUpdateCornerLeads(idrawObject_, drawObject, leadPoint_0, startPoint, endPoint, isInnerCloseShape, configuration, updateLeadPointInput_0.BevelType, ref bool_, updateLeadPointInput_0.NestedShapesOrEmpty, updateLeadPointInput_0.WarnIntersectionAction);
        }

        protected override LeadPoint CloneMember()
        {
            BevelLeadPoint bevelLeadPoint = new(this, bool0: true)
            {
                CuttingDirection = CuttingDirection,
                OriginalSideCloseShape = OriginalSideCloseShape
            };
            return bevelLeadPoint;
        }

        private bool TryPlaceCornerLeads(IDrawObject idrawObject_0, IDrawObject idrawObject_1, LeadPoint leadPoint_0, UnitPoint unitPoint_0, UnitPoint unitPoint_1, Configuration configuration_0, BevelCuttingType bevelCuttingType_0, ref bool bool_1, List<CAMShapeTool> list_1, Func<bool>? func_0)
        {
            MExtraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(idrawObject_0, bevelCuttingType_0);
            leadPoint_0.LiPointOnShape = unitPoint_0;
            if (idrawObject_0 is LineTool line)
            {
                PlaceLeadInOnLine(line, leadPoint_0, configuration_0);
            }
            else
            {
                if (idrawObject_0 is not CurveTool curveTool)
                {
                    throw new NotImplementedException();
                }
                PlaceLeadInOnCurve(curveTool, leadPoint_0, configuration_0);
            }
            MExtraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(idrawObject_1, bevelCuttingType_0);
            leadPoint_0.LoPointOnShape = unitPoint_1;
            if (idrawObject_1 is LineTool line2)
            {
                PlaceLeadOutOnLine(line2, leadPoint_0, configuration_0);
            }
            else
            {
                if (idrawObject_1 is not CurveTool curveTool2)
                {
                    throw new NotImplementedException();
                }
                PlaceLeadOutOnCurve(curveTool2, leadPoint_0, configuration_0);
            }
            if (bool_1 && LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_0, list_1) && func_0 != null)
            {
                _ = func_0();
                if (!LeadPartCheckState.bool_3)
                {
                    throw new NotImplementedException();
                }
                bool_1 = false;
            }
            if (!LeadStrategyHelper.TryApplyLeadBevels(leadPoint_0))
            {
                return false;
            }
            CAxisHelper.SetCAxisStatus(bool2: true);
            if (LeadHelper.HasLeadInPoint(leadPoint_0))
            {
                LeadHelper.SetPiercingHoleForLead(leadPoint_0, cuttingOffset, configuration_0.IsLaserMachine);
            }
            return true;
        }

        private bool TryUpdateCornerLeads(IDrawObject idrawObject_0, IDrawObject idrawObject_1, LeadPoint leadPoint_0, UnitPoint unitPoint_0, UnitPoint unitPoint_1, bool bool_0, Configuration configuration_0, BevelCuttingType bevelCuttingType_0, ref bool bool_1, List<CAMShapeTool> list_1, Func<bool>? func_0)
        {
            MExtraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(idrawObject_0, bevelCuttingType_0);
            leadPoint_0.LiPointOnShape = unitPoint_0;
            if (idrawObject_0 is LineTool line3)
            {
                RestoreLeadInOnLine(line3, leadPoint_0, configuration_0);
            }
            else
            {
                if (idrawObject_0 is not CurveTool curveTool)
                {
                    throw new NotImplementedException();
                }
                RestoreLeadInOnCurve(curveTool, leadPoint_0, configuration_0);
            }
            MExtraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(idrawObject_1, bevelCuttingType_0);
            leadPoint_0.LoPointOnShape = unitPoint_1;
            if (idrawObject_1 is LineTool line4)
            {
                RestoreLeadOutOnLine(line4, leadPoint_0, configuration_0);
            }
            else
            {
                if (idrawObject_1 is not CurveTool curveTool2)
                {
                    throw new NotImplementedException();
                }
                RestoreLeadOutOnCurve(curveTool2, leadPoint_0, configuration_0);
            }
            if (bool_1 && LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_0, list_1) && func_0 != null)
            {
                _ = func_0();
                if (!LeadPartCheckState.bool_3)
                {
                    throw new NotImplementedException();
                }
                bool_1 = false;
            }
            bool flag;
            bool bool_2 = !bool_0;
            flag = (leadPoint_0.LeadCuttingDirection.ManualCuttingDirection == leadPoint_0.CuttingDirection) ? CAxisHelper.CalculateCAxisForLeadPoint(leadPoint_0, leadPoint_0.Type, bool_2, bool3: false, bool4: false) : CAxisHelper.CalculateCAxisForLeadPointV2(leadPoint_0, leadPoint_0.Type, bool_2, bool3: false, bool4: false);
            CAxisHelper.SetCAxisStatus(flag);
            if (LeadHelper.HasLeadInPoint(leadPoint_0))
            {
                LeadHelper.SetPiercingHoleForLead(leadPoint_0, cuttingOffset, configuration_0.IsLaserMachine);
            }
            return flag;
        }

        public IDrawObject GetOriginalSideObject(IDrawObject idrawObject0)
        {
            if (OriginalSideCloseShape == null)
            {
                return idrawObject0;
            }
            IDrawObject? drawObject = OriginalSideCloseShape.CloseShapeParam.DrawingObjects.FirstOrDefault(drawObject2 => drawObject2.Id == idrawObject0.Id || drawObject2.FamilyId == idrawObject0.FamilyId);
            return drawObject ?? idrawObject0;
        }

        private void PlaceLeadInOnLine(IDrawObject idrawObject_0, LeadPoint leadPoint_0, Configuration configuration_0)
        {
            double shapeAngle = ShapeHelper.GetShapeAngle(idrawObject_0);
            leadPoint_0.IsLeadInAsArcSelected = false;
            _ = leadPoint_0.LeadInRadius;
            double leadInLength = leadPoint_0.LeadInLength;
            double num = LeadFormulas.Smethod1(configuration_0, leadPoint_0.IsOuterLead);
            if (isInnerCloseShape)
            {
                if (leadInLength == 0.0)
                {
                    leadPoint_0.LeadInPoint = leadPoint_0.LiPointOnShape;
                    leadPoint_0.LeadInArcCenterPoint = leadPoint_0.LiPointOnShape;
                    return;
                }
                double leadInRadius = 3.0 * num;
                leadInLength = (leadInRadius * 2.0 * 3.14 / 5.0) + MExtraOffsetDistance;
                double double_ = shapeAngle + 90.0;
                leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiPointOnShape, leadInLength, double_, bool0: true);
                leadPoint_0.LeadInLength = leadInLength;
                leadPoint_0.LeadInAngle = LineHelper.LineAngle(leadPoint_0.LeadInPoint, leadPoint_0.LiloPointOnShape);
            }
            else
            {
                double num2 = shapeAngle;
                leadInLength = (2.0 * num) + MExtraOffsetDistance;
                double double_2 = num2 + 180.0;
                leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiPointOnShape, leadInLength, double_2, bool0: true);
                leadPoint_0.LeadInLength = leadInLength;
                leadPoint_0.LeadInAngle = LineHelper.LineAngle(leadPoint_0.LeadInPoint, leadPoint_0.LiPointOnShape);
            }
        }

        private void RestoreLeadInOnLine(IDrawObject idrawObject_0, LeadPoint leadPoint_0, Configuration configuration_0)
        {
            double shapeAngle = ShapeHelper.GetShapeAngle(idrawObject_0);
            leadPoint_0.IsLeadInAsArcSelected = false;
            _ = leadPoint_0.LeadInRadius;
            double num = leadPoint_0.LeadInLength;
            double num2 = LeadFormulas.Smethod1(configuration_0, leadPoint_0.IsOuterLead);
            if (leadPoint_0.IsModified && leadPoint_0.LeadInObject is LineTool)
            {
                num = GetLineLength(leadPoint_0.LeadInObject);
            }
            if (isInnerCloseShape)
            {
                if (num == 0.0)
                {
                    leadPoint_0.LeadInPoint = leadPoint_0.LiPointOnShape;
                    leadPoint_0.LeadInArcCenterPoint = leadPoint_0.LiPointOnShape;
                    return;
                }
                if (!leadPoint_0.IsModified)
                {
                    double leadInRadius = 3.0 * num2;
                    num = (leadInRadius * 2.0 * 3.14 / 5.0) + MExtraOffsetDistance;
                }
                double double_ = shapeAngle + 90.0;
                if (leadPoint_0.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CW)
                {
                    double_ = shapeAngle - 90.0;
                }
                leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiPointOnShape, num, double_, bool0: true);
                leadPoint_0.LeadInLength = num;
                leadPoint_0.LeadInAngle = LineHelper.LineAngle(leadPoint_0.LeadInPoint, leadPoint_0.LiloPointOnShape);
            }
            else
            {
                double num3 = shapeAngle;
                if (!leadPoint_0.IsModified)
                {
                    num = (2.0 * num2) + MExtraOffsetDistance;
                }
                double double_2 = num3 + 180.0;
                leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiPointOnShape, num, double_2, bool0: true);
                leadPoint_0.LeadInLength = num;
                leadPoint_0.LeadInAngle = LineHelper.LineAngle(leadPoint_0.LeadInPoint, leadPoint_0.LiPointOnShape);
            }
        }

        private void PlaceLeadInOnCurve(CurveTool curveTool_0, LeadPoint leadPoint_0, Configuration configuration_0)
        {
            leadPoint_0.IsLeadInAsArcSelected = false;
            _ = leadPoint_0.LeadInRadius;
            _ = leadPoint_0.LeadInLength;
            double num = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_0.LiPointOnShape);
            double num2 = LeadFormulas.Smethod1(configuration_0, leadPoint_0.IsOuterLead);
            double leadInLength;
            if (isInnerCloseShape)
            {
                double leadInRadius = 3.0 * num2;
                leadInLength = (leadInRadius * 2.0 * 3.14 / 5.0) + MExtraOffsetDistance;
                CloseShapeTool? originalSideCloseShape = OriginalSideCloseShape;
                IDrawObject originalSideObject = GetOriginalSideObject(curveTool_0);
                double double_ = -1.0;
                if (originalSideObject == curveTool_0)
                {
                    double_ = BevelShapeHelper.Smethod10(originalSideObject, leadPoint_0.Type);
                }
                if (originalSideObject.ObjectType == CommonEnums.EShape.Curve)
                {
                    if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape, (CurveTool)originalSideObject, double_))
                    {
                        num = LineHelper.LineAngle(leadPoint_0.LiPointOnShape, curveTool_0.CurveParam.CenterPoint);
                    }
                }
                else if (originalSideObject.ObjectType == CommonEnums.EShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape, originalSideObject as ArcTool, double_))
                {
                    num = LineHelper.LineAngle(leadPoint_0.LiPointOnShape, curveTool_0.CurveParam.CenterPoint);
                }
                double num3 = curveTool_0.CurveParam.Radius * 2.0;
                if (num3.LessOrEqualsInPrecision4(25.0 * CommonConstants.MMScan) && !leadPoint_0.IsModified)
                {
                    _ = num3 / 4.0;
                    leadInLength = leadPoint_0.LeadInLength = 0.79 * num3;
                }
                double double_2 = num + 180.0;
                leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiPointOnShape, leadInLength, double_2, bool0: true);
                leadPoint_0.LeadInLength = leadInLength;
                leadPoint_0.LeadInAngle = LineHelper.LineAngle(leadPoint_0.LeadInPoint, leadPoint_0.LiPointOnShape);
                return;
            }
            leadInLength = (2.0 * num2) + MExtraOffsetDistance;
            CloseShapeTool? originalSideCloseShape2 = OriginalSideCloseShape;
            if (leadInLength == 0.0)
            {
                leadPoint_0.LeadInPoint = leadPoint_0.LiPointOnShape;
                leadPoint_0.LeadInArcCenterPoint = leadPoint_0.LiPointOnShape;
                return;
            }
            num = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_0.LiPointOnShape);
            IDrawObject originalSideObject2 = GetOriginalSideObject(curveTool_0);
            double double_3 = -1.0;
            if (originalSideObject2 == curveTool_0)
            {
                double_3 = BevelShapeHelper.Smethod10(originalSideObject2, leadPoint_0.Type);
            }
            if (originalSideObject2.ObjectType == CommonEnums.EShape.Curve)
            {
                if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape2, (CurveTool)originalSideObject2, double_3))
                {
                    num = LineHelper.LineAngle(leadPoint_0.LiPointOnShape, curveTool_0.CurveParam.CenterPoint);
                }
            }
            else if (originalSideObject2.ObjectType == CommonEnums.EShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape2, originalSideObject2 as ArcTool, double_3))
            {
                num = LineHelper.LineAngle(leadPoint_0.LiPointOnShape, curveTool_0.CurveParam.CenterPoint);
            }
            double double_4 = num;
            leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiPointOnShape, leadInLength, double_4, bool0: true);
            leadPoint_0.LeadInLength = leadInLength;
            leadPoint_0.LeadInAngle = LineHelper.LineAngle(leadPoint_0.LeadInPoint, leadPoint_0.LiPointOnShape);
        }

        private void RestoreLeadInOnCurve(CurveTool curveTool_0, LeadPoint leadPoint_0, Configuration configuration_0)
        {
            leadPoint_0.IsLeadInAsArcSelected = false;
            _ = leadPoint_0.LeadInRadius;
            double num = leadPoint_0.LeadInLength;
            double num2 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_0.LiPointOnShape);
            double num3 = LeadFormulas.Smethod1(configuration_0, leadPoint_0.IsOuterLead);
            if (leadPoint_0.IsModified && leadPoint_0.LeadInObject is LineTool)
            {
                num = GetLineLength(leadPoint_0.LeadInObject);
            }
            if (isInnerCloseShape)
            {
                if (!leadPoint_0.IsModified)
                {
                    double leadInRadius = 3.0 * num3;
                    num = (leadInRadius * 2.0 * 3.14 / 5.0) + MExtraOffsetDistance;
                }
                CloseShapeTool? originalSideCloseShape = OriginalSideCloseShape;
                IDrawObject originalSideObject = GetOriginalSideObject(curveTool_0);
                double double_ = -1.0;
                if (originalSideObject == curveTool_0)
                {
                    double_ = BevelShapeHelper.Smethod10(originalSideObject, leadPoint_0.Type);
                }
                if (originalSideObject.ObjectType == CommonEnums.EShape.Curve)
                {
                    if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape, (CurveTool)originalSideObject, double_))
                    {
                        num2 = LineHelper.LineAngle(leadPoint_0.LiPointOnShape, curveTool_0.CurveParam.CenterPoint);
                    }
                }
                else if (originalSideObject.ObjectType == CommonEnums.EShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape, originalSideObject as ArcTool, double_))
                {
                    num2 = LineHelper.LineAngle(leadPoint_0.LiPointOnShape, curveTool_0.CurveParam.CenterPoint);
                }
                double num4 = curveTool_0.CurveParam.Radius * 2.0;
                if (num4.LessOrEqualsInPrecision4(25.0 * CommonConstants.MMScan) && !leadPoint_0.IsModified)
                {
                    _ = num4 / 4.0;
                    num = leadPoint_0.LeadInLength = 0.79 * num4;
                }
                double double_2 = num2 + 180.0;
                if (leadPoint_0.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CW)
                {
                    double_2 = num2 - 180.0;
                }
                leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiPointOnShape, num, double_2, bool0: true);
                leadPoint_0.LeadInLength = num;
                leadPoint_0.LeadInAngle = LineHelper.LineAngle(leadPoint_0.LeadInPoint, leadPoint_0.LiPointOnShape);
                return;
            }
            if (!leadPoint_0.IsModified)
            {
                num = (2.0 * num3) + MExtraOffsetDistance;
            }
            CloseShapeTool? originalSideCloseShape2 = OriginalSideCloseShape;
            if (num == 0.0)
            {
                leadPoint_0.LeadInPoint = leadPoint_0.LiPointOnShape;
                leadPoint_0.LeadInArcCenterPoint = leadPoint_0.LiPointOnShape;
                return;
            }
            num2 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_0.LiPointOnShape);
            IDrawObject originalSideObject2 = GetOriginalSideObject(curveTool_0);
            double double_3 = -1.0;
            if (originalSideObject2 == curveTool_0)
            {
                double_3 = BevelShapeHelper.Smethod10(originalSideObject2, leadPoint_0.Type);
            }
            if (originalSideObject2.ObjectType == CommonEnums.EShape.Curve)
            {
                if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape2, (CurveTool)originalSideObject2, double_3))
                {
                    num2 = LineHelper.LineAngle(leadPoint_0.LiPointOnShape, curveTool_0.CurveParam.CenterPoint);
                }
            }
            else if (originalSideObject2.ObjectType == CommonEnums.EShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape2, originalSideObject2 as ArcTool, double_3))
            {
                num2 = LineHelper.LineAngle(leadPoint_0.LiPointOnShape, curveTool_0.CurveParam.CenterPoint);
            }
            double double_4 = num2;
            if (leadPoint_0.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CCW)
            {
                double_4 = num2 - 45.0;
            }
            leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiPointOnShape, num, double_4, bool0: true);
            leadPoint_0.LeadInLength = num;
            leadPoint_0.LeadInAngle = LineHelper.LineAngle(leadPoint_0.LeadInPoint, leadPoint_0.LiPointOnShape);
        }

        private void PlaceLeadOutOnLine(IDrawObject idrawObject_0, LeadPoint leadPoint_0, Configuration configuration_0)
        {
            double shapeAngle = ShapeHelper.GetShapeAngle(idrawObject_0);
            leadPoint_0.IsLeadOutAsArcSelected = false;
            double leadOutLength = leadPoint_0.LeadOutLength;
            double num = LeadFormulas.Smethod1(configuration_0, leadPoint_0.IsOuterLead);
            if (leadPoint_0.IsModified && leadPoint_0.LeadInObject is LineTool)
            {
                leadOutLength = GetLineLength(leadPoint_0.LeadInObject);
            }
            if (isInnerCloseShape)
            {
                leadOutLength = CommonConstants.MMScan;
                if (configuration_0.IsLaserMachine)
                {
                    LeadStrategyHelper.ResetValues(ref leadOutLength);
                    LeadStrategyHelper.ResetLeadOut(leadPoint_0);
                }
                if (leadOutLength == 0.0)
                {
                    leadPoint_0.LeadOutPoint = leadPoint_0.LoPointOnShape;
                    leadPoint_0.LeadOutArcCenterPoint = leadPoint_0.LoPointOnShape;
                    return;
                }
                double double_ = shapeAngle + 45.0;
                leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_0.LoPointOnShape, leadOutLength, double_, bool0: true);
                leadPoint_0.LeadOutLength = leadOutLength;
                leadPoint_0.LeadOutAngle = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, leadPoint_0.LeadOutPoint);
            }
            else
            {
                shapeAngle += 180.0;
                double double_2 = shapeAngle + 180.0;
                leadOutLength = num + MExtraOffsetDistance;
                if (configuration_0.IsLaserMachine)
                {
                    LeadStrategyHelper.ResetValues(ref leadOutLength);
                    LeadStrategyHelper.ResetLeadOut(leadPoint_0);
                }
                leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_0.LoPointOnShape, leadOutLength, double_2, bool0: true);
                leadPoint_0.LeadOutLength = leadOutLength;
                leadPoint_0.LeadOutAngle = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, leadPoint_0.LeadOutPoint);
            }
        }

        private void RestoreLeadOutOnLine(IDrawObject idrawObject_0, LeadPoint leadPoint_0, Configuration configuration_0)
        {
            double shapeAngle = ShapeHelper.GetShapeAngle(idrawObject_0);
            leadPoint_0.IsLeadOutAsArcSelected = false;
            double double_ = leadPoint_0.LeadOutLength;
            double num = LeadFormulas.Smethod1(configuration_0, leadPoint_0.IsOuterLead);
            if (leadPoint_0.IsModified && leadPoint_0.LeadInObject is LineTool)
            {
                double_ = GetLineLength(leadPoint_0.LeadOutObject);
            }
            if (isInnerCloseShape)
            {
                if (!leadPoint_0.IsModified)
                {
                    double_ = CommonConstants.MMScan;
                }
                if (configuration_0.IsLaserMachine)
                {
                    LeadStrategyHelper.ResetValues(ref double_);
                    LeadStrategyHelper.ResetLeadOut(leadPoint_0);
                }
                if (double_ == 0.0)
                {
                    leadPoint_0.LeadOutPoint = leadPoint_0.LoPointOnShape;
                    leadPoint_0.LeadOutArcCenterPoint = leadPoint_0.LoPointOnShape;
                    return;
                }
                double double_2 = shapeAngle + 45.0;
                if (leadPoint_0.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CW)
                {
                    double_2 = shapeAngle - 45.0;
                }
                leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_0.LoPointOnShape, double_, double_2, bool0: true);
                leadPoint_0.LeadOutLength = double_;
                leadPoint_0.LeadOutAngle = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, leadPoint_0.LeadOutPoint);
            }
            else
            {
                shapeAngle += 180.0;
                double double_3 = shapeAngle + 180.0;
                if (!leadPoint_0.IsModified)
                {
                    double_ = num + MExtraOffsetDistance;
                }
                if (configuration_0.IsLaserMachine)
                {
                    LeadStrategyHelper.ResetValues(ref double_);
                    LeadStrategyHelper.ResetLeadOut(leadPoint_0);
                }
                leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_0.LoPointOnShape, double_, double_3, bool0: true);
                leadPoint_0.LeadOutLength = double_;
                leadPoint_0.LeadOutAngle = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, leadPoint_0.LeadOutPoint);
            }
        }

        private void PlaceLeadOutOnCurve(CurveTool curveTool_0, LeadPoint leadPoint_0, Configuration configuration_0)
        {
            leadPoint_0.IsLeadOutAsArcSelected = false;
            double leadOutLength = leadPoint_0.LeadOutLength;
            _ = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_0.LoPointOnShape);
            double num2 = LeadFormulas.Smethod1(configuration_0, leadPoint_0.IsOuterLead);
            double num;
            if (isInnerCloseShape)
            {
                leadOutLength = CommonConstants.MMScan;
                if (configuration_0.IsLaserMachine)
                {
                    LeadStrategyHelper.ResetValues(ref leadOutLength);
                    LeadStrategyHelper.ResetLeadOut(leadPoint_0);
                }
                if (leadOutLength == 0.0)
                {
                    leadPoint_0.LeadOutPoint = leadPoint_0.LoPointOnShape;
                    leadPoint_0.LeadOutArcCenterPoint = leadPoint_0.LoPointOnShape;
                    return;
                }
                CloseShapeTool? originalSideCloseShape = OriginalSideCloseShape;
                num = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_0.LoPointOnShape);
                IDrawObject originalSideObject = GetOriginalSideObject(curveTool_0);
                double double_ = -1.0;
                if (originalSideObject == curveTool_0)
                {
                    double_ = BevelShapeHelper.Smethod10(originalSideObject, leadPoint_0.Type);
                }
                if (originalSideObject.ObjectType == CommonEnums.EShape.Curve)
                {
                    if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape, (CurveTool)originalSideObject, double_))
                    {
                        num = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, curveTool_0.CurveParam.CenterPoint);
                    }
                }
                else if (originalSideObject.ObjectType == CommonEnums.EShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape, originalSideObject as ArcTool, double_))
                {
                    num = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, curveTool_0.CurveParam.CenterPoint);
                }
                double double_2 = num + 180.0 - 45.0;
                leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_0.LoPointOnShape, leadOutLength, double_2, bool0: true);
                leadPoint_0.LeadOutLength = leadOutLength;
                leadPoint_0.LeadOutAngle = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, leadPoint_0.LeadOutPoint);
                return;
            }
            leadOutLength = num2 + MExtraOffsetDistance;
            if (configuration_0.IsLaserMachine)
            {
                LeadStrategyHelper.ResetValues(ref leadOutLength);
                LeadStrategyHelper.ResetLeadOut(leadPoint_0);
            }
            if (leadOutLength == 0.0)
            {
                leadPoint_0.LeadOutPoint = leadPoint_0.LoPointOnShape;
                leadPoint_0.LeadOutArcCenterPoint = leadPoint_0.LoPointOnShape;
                return;
            }
            CloseShapeTool? originalSideCloseShape2 = OriginalSideCloseShape;
            num = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_0.LoPointOnShape);
            IDrawObject originalSideObject2 = GetOriginalSideObject(curveTool_0);
            double double_3 = -1.0;
            if (originalSideObject2 == curveTool_0)
            {
                double_3 = BevelShapeHelper.Smethod10(originalSideObject2, leadPoint_0.Type);
            }
            if (originalSideObject2.ObjectType == CommonEnums.EShape.Curve)
            {
                if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape2, (CurveTool)originalSideObject2, double_3))
                {
                    num = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, curveTool_0.CurveParam.CenterPoint);
                }
            }
            else if (originalSideObject2.ObjectType == CommonEnums.EShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape2, originalSideObject2 as ArcTool, double_3))
            {
                num = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, curveTool_0.CurveParam.CenterPoint);
            }
            double double_4 = num - 45.0;
            leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_0.LoPointOnShape, leadOutLength, double_4, bool0: true);
            leadPoint_0.LeadOutLength = leadOutLength;
            leadPoint_0.LeadOutAngle = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, leadPoint_0.LeadOutPoint);
        }

        private void RestoreLeadOutOnCurve(CurveTool curveTool_0, LeadPoint leadPoint_0, Configuration configuration_0)
        {
            leadPoint_0.IsLeadOutAsArcSelected = false;
            double double_ = leadPoint_0.LeadOutLength;
            _ = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_0.LoPointOnShape);
            double num2 = LeadFormulas.Smethod1(configuration_0, leadPoint_0.IsOuterLead);
            if (leadPoint_0.IsModified && leadPoint_0.LeadInObject is LineTool)
            {
                double_ = GetLineLength(leadPoint_0.LeadOutObject);
            }

            double num;
            if (isInnerCloseShape)
            {
                if (!leadPoint_0.IsModified)
                {
                    double_ = CommonConstants.MMScan;
                }
                if (configuration_0.IsLaserMachine)
                {
                    LeadStrategyHelper.ResetValues(ref double_);
                    LeadStrategyHelper.ResetLeadOut(leadPoint_0);
                }
                if (double_ == 0.0)
                {
                    leadPoint_0.LeadOutPoint = leadPoint_0.LoPointOnShape;
                    leadPoint_0.LeadOutArcCenterPoint = leadPoint_0.LoPointOnShape;
                    return;
                }
                CloseShapeTool? originalSideCloseShape = OriginalSideCloseShape;
                num = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_0.LoPointOnShape);
                IDrawObject originalSideObject = GetOriginalSideObject(curveTool_0);
                double double_2 = -1.0;
                if (originalSideObject == curveTool_0)
                {
                    double_2 = BevelShapeHelper.Smethod10(originalSideObject, leadPoint_0.Type);
                }
                if (originalSideObject.ObjectType == CommonEnums.EShape.Curve)
                {
                    if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape, (CurveTool)originalSideObject, double_2))
                    {
                        num = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, curveTool_0.CurveParam.CenterPoint);
                    }
                }
                else if (originalSideObject.ObjectType == CommonEnums.EShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape, originalSideObject as ArcTool, double_2))
                {
                    num = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, curveTool_0.CurveParam.CenterPoint);
                }
                double double_3 = num + 180.0 - 45.0;
                if (leadPoint_0.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CW)
                {
                    double_3 = num + 180.0 + 45.0;
                }
                leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_0.LoPointOnShape, double_, double_3, bool0: true);
                leadPoint_0.LeadOutLength = double_;
                leadPoint_0.LeadOutAngle = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, leadPoint_0.LeadOutPoint);
                return;
            }
            if (!leadPoint_0.IsModified)
            {
                double_ = num2 + MExtraOffsetDistance;
            }
            if (configuration_0.IsLaserMachine)
            {
                LeadStrategyHelper.ResetValues(ref double_);
                LeadStrategyHelper.ResetLeadOut(leadPoint_0);
            }
            if (double_ == 0.0)
            {
                leadPoint_0.LeadOutPoint = leadPoint_0.LoPointOnShape;
                leadPoint_0.LeadOutArcCenterPoint = leadPoint_0.LoPointOnShape;
                return;
            }
            CloseShapeTool? originalSideCloseShape2 = OriginalSideCloseShape;
            num = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_0.LoPointOnShape);
            IDrawObject originalSideObject2 = GetOriginalSideObject(curveTool_0);
            double double_4 = -1.0;
            if (originalSideObject2 == curveTool_0)
            {
                double_4 = BevelShapeHelper.Smethod10(originalSideObject2, leadPoint_0.Type);
            }
            if (originalSideObject2.ObjectType == CommonEnums.EShape.Curve)
            {
                if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape2, (CurveTool)originalSideObject2, double_4))
                {
                    num = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, curveTool_0.CurveParam.CenterPoint);
                }
            }
            else if (originalSideObject2.ObjectType == CommonEnums.EShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape2, originalSideObject2 as ArcTool, double_4))
            {
                num = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, curveTool_0.CurveParam.CenterPoint);
            }
            double double_5 = num - 45.0;
            if (leadPoint_0.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CCW)
            {
                double_5 = num;
            }
            leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_0.LoPointOnShape, double_, double_5, bool0: true);
            leadPoint_0.LeadOutLength = double_;
            leadPoint_0.LeadOutAngle = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, leadPoint_0.LeadOutPoint);
        }

        public override bool Move(UnitPoint offset)
        {
            LiPointOnShape += offset;
            LoPointOnShape += offset;
            return base.Move(offset);
        }

        public override bool Rotate(double degree, UnitPoint refPoint)
        {
            LiPointOnShape = PointHelper.GetRotatedPoint(LiPointOnShape, refPoint, degree);
            LoPointOnShape = PointHelper.GetRotatedPoint(LoPointOnShape, refPoint, degree);
            bool result;
            if (result = base.Rotate(degree, refPoint))
            {
                CAxisHelper.ReCalculateCAxis(this);
            }
            return result;
        }

        public override bool Rotate(double degree, UnitPoint refPoint, bool validateCAxis)
        {
            LiPointOnShape = PointHelper.GetRotatedPoint(LiPointOnShape, refPoint, degree);
            LoPointOnShape = PointHelper.GetRotatedPoint(LoPointOnShape, refPoint, degree);
            bool result;
            if ((result = base.Rotate(degree, refPoint)) && validateCAxis)
            {
                CAxisHelper.ReCalculateCAxis(this);
            }
            return result;
        }

        protected override CloseShapeTool? GetSideCloseShape()
        {
            return OriginalSideCloseShape;
        }

        private bool TryPlaceOuterContourLead(NewLeadPointInput newLeadPointInput_0, CloseShapeTool closeShapeTool_0, LeadPoint leadPoint_0, List<CAMShapeTool> list_0, ref bool bool_0, Func<bool>? func_0, bool bool_1)
        {
            List<IDrawObject> drawObjects = leadPoint_0.DrawObjects;
            List<IDrawObject> list_1 = ShapeHelper.ConvertShapesToLinesAndCurves(drawObjects);
            ShapeHelper.ConnectShapes(ref list_1);
            CloseShapeTool? closeShapeTool = CreateContourWithShapes(closeShapeTool_0, ref list_1);
            CloseShapeTool? closeShapeTool_1 = CreateContourWithShapes(closeShapeTool_0, ref list_1);
            leadPoint_0.DrawObjects.Clear();
            leadPoint_0.DrawObjects.AddRange(list_1);
            bool bool_2 = false;
            Configuration configuration = Configuration.GetConfiguration();
            bool flag = false;
            List<IDrawObject> list = [];
            if (!isInnerCloseShape)
            {
                if (newLeadPointInput_0.LeadLocationStrategy != CuttingOrderHelper.GetDefaultLeadLocation())
                {
                    list = CuttingOrderHelper.ArrangeObjectsByLeadLocation(newLeadPointInput_0.LeadLocationStrategy, list_1);
                }
                else
                {
                    list = CuttingOrderHelper.GetRightBottomObjects(list_1);
                    list = [.. list.Where(idrawObject_0 => !LeadHelper.HasMicroJoint(idrawObject_0))];
                }
            }
            if (list.Count == 0)
            {
                list = list_1;
            }
            if (isInnerCloseShape)
            {
                for (int num = 0; num < list.Count; num++)
                {
                    IDrawObject item = list[num];
                    int int_ = closeShapeTool.CloseShapeParam.DrawingObjects.IndexOf(item);
                    bool bevelInnerCloseShapeLeadPointUsingFormulas;
                    if (!(bevelInnerCloseShapeLeadPointUsingFormulas = LeadStrategyHelper.GetBevelInnerCloseShapeLeadPointUsingFormulas(newLeadPointInput_0.BevelType, list_1, int_, closeShapeTool_1, closeShapeTool, list_0, configuration, ref leadPoint_0, ref bool_0, ref bool_2)))
                    {
                        if (bool_2 && num == list.Count - 1 && func_0 != null)
                        {
                            _ = func_0();
                            if (LeadPartCheckState.bool_3)
                            {
                                num = -1;
                                bool_0 = false;
                            }
                        }
                        continue;
                    }
                    return bevelInnerCloseShapeLeadPointUsingFormulas;
                }
                for (int num2 = 0; num2 < list.Count; num2++)
                {
                    IDrawObject item2 = list[num2];
                    int int_2 = closeShapeTool.CloseShapeParam.DrawingObjects.IndexOf(item2);
                    bool bevelInnerCloseShapeLeadPoint;
                    if (!(bevelInnerCloseShapeLeadPoint = LeadStrategyHelper.GetBevelInnerCloseShapeLeadPoint(newLeadPointInput_0.BevelType, list_1, int_2, closeShapeTool_1, closeShapeTool, list_0, configuration, ref leadPoint_0, ref bool_0, ref bool_2, bool_1, UnitPoint.Empty)))
                    {
                        if (bool_2 && num2 == list.Count - 1 && func_0 != null)
                        {
                            _ = func_0();
                            if (LeadPartCheckState.bool_3)
                            {
                                num2 = -1;
                                bool_0 = false;
                            }
                        }
                        continue;
                    }
                    return bevelInnerCloseShapeLeadPoint;
                }
            }
            else
            {
                for (int num3 = 0; num3 < list.Count; num3++)
                {
                    IDrawObject drawObject = list[num3];
                    int int_3 = closeShapeTool.CloseShapeParam.DrawingObjects.IndexOf(drawObject);
                    bool bevelOuterCloseShapeLeadPoint;
                    if (!(bevelOuterCloseShapeLeadPoint = LeadStrategyHelper.GetBevelOuterCloseShapeLeadPoint(newLeadPointInput_0.BevelType, list_1, int_3, closeShapeTool_1, closeShapeTool, list_0, ref leadPoint_0, ref bool_0, ref bool_2, bool_1, flag)) && !LeadPartCheckState.bool_3)
                    {
                        if (drawObject.ObjectType == CommonEnums.EShape.Curve && drawObject.OperationMode.Mode != CommonEnums.EOperationMode.Loop && !drawObject.ShapeParam.IsGeneratedObject())
                        {
                            if (!flag)
                            {
                                flag = true;
                                num3--;
                                continue;
                            }
                            flag = false;
                        }
                        if (bool_2 && num3 == list.Count - 1 && func_0 != null)
                        {
                            _ = func_0();
                            if (LeadPartCheckState.bool_3)
                            {
                                num3 = -1;
                                bool_0 = false;
                            }
                        }
                        continue;
                    }
                    return bevelOuterCloseShapeLeadPoint;
                }
            }
            return false;
        }

        private bool TryUpdateOuterContourLead(UpdateLeadPointInput updateLeadPointInput_0, CloseShapeTool closeShapeTool_0, LeadPoint leadPoint_0, List<CAMShapeTool> list_0, ref bool bool_0, bool bool_1, bool bool_2)
        {
            List<IDrawObject> drawObjects = leadPoint_0.DrawObjects;
            List<IDrawObject> list_1 = ShapeHelper.ConvertShapesToLinesAndCurves(drawObjects);
            ShapeHelper.ConnectShapes(ref list_1);
            CloseShapeTool? closeShapeTool_1 = CreateContourWithShapes(closeShapeTool_0, ref list_1);
            CloseShapeTool? closeShapeTool_2 = CreateContourWithShapes(closeShapeTool_0, ref list_1);
            leadPoint_0.DrawObjects.Clear();
            leadPoint_0.DrawObjects.AddRange(list_1);
            bool bool_3 = false;
            Configuration configuration = Configuration.GetConfiguration();
            bool bool_4 = false;
            int int_ = 0;
            if (isInnerCloseShape)
            {
                bool flag;
                bool flag2 = true;
                if (!updateLeadPointInput_0.MousePoint.IsEmpty && closeShapeTool_0.CloseShapeParam.DrawingObjects.Count == 1)
                {
                    CommonEnums.EShape objectType = closeShapeTool_0.CloseShapeParam.DrawingObjects[0].ObjectType;
                    if (objectType is CommonEnums.EShape.Circle or CommonEnums.EShape.Ellipse)
                    {
                        flag2 = false;
                    }
                }
                if (flag2 && (flag = LeadStrategyHelper.GetBevelInnerCloseShapeLeadPointUsingFormulas(updateLeadPointInput_0.BevelType, list_1, int_, closeShapeTool_2, closeShapeTool_1, list_0, configuration, ref leadPoint_0, ref bool_0, ref bool_3)))
                {
                    return flag;
                }
                if (flag = LeadStrategyHelper.GetBevelInnerCloseShapeLeadPoint(updateLeadPointInput_0.BevelType, list_1, int_, closeShapeTool_2, closeShapeTool_1, list_0, configuration, ref leadPoint_0, ref bool_0, ref bool_3, bool_1, updateLeadPointInput_0.MousePoint))
                {
                    return flag;
                }
            }
            else
            {
                bool flag3;
                flag3 = (!bool_2) ? LeadStrategyHelper.GetBevelOuterCloseShapeLeadPoint(updateLeadPointInput_0.BevelType, list_1, int_, closeShapeTool_2, closeShapeTool_1, list_0, ref leadPoint_0, ref bool_0, ref bool_3, bool_1, bool_4) : LeadStrategyHelper.GetBevelOuterCloseShapeLeadPointOnMove(updateLeadPointInput_0.BevelType, list_1, int_, closeShapeTool_2, closeShapeTool_1, list_0, ref leadPoint_0, ref bool_0, ref bool_3, bool_1, bool_4);
                if (flag3)
                {
                    return flag3;
                }
            }
            return false;
        }

        private bool TryMoveOuterContourLead(UpdateLeadPointInput updateLeadPointInput_0, CloseShapeTool closeShapeTool_0, LeadPoint leadPoint_0, ref bool bool_0)
        {
            List<IDrawObject> list_1 = leadPoint_0.DrawObjects.CloneWithSameId();
            List<IDrawObject> list_2 = ShapeHelper.ConvertShapesToLinesAndCurves(list_1);
            ShapeHelper.ConnectShapes(ref list_2);
            CloseShapeTool? closeShapeTool_1 = CreateContourWithShapes(closeShapeTool_0, ref list_2);
            CloseShapeTool? closeShapeTool_2 = CreateContourWithShapes(closeShapeTool_0, ref list_2);
            bool bool_2 = false;
            bool bool_3 = false;
            bool bool_4 = false;
            int int_ = 0;
            return isInnerCloseShape
                ? LeadStrategyHelper.GetBevelInnerCloseShapeLeadPoint(updateLeadPointInput_0, list_2, closeShapeTool_1, closeShapeTool_2, ref bool_2, ref leadPoint_0, ref bool_0)
                : LeadStrategyHelper.GetBevelOuterCloseShapeLeadPoint(updateLeadPointInput_0, list_2, int_, closeShapeTool_1, closeShapeTool_2, ref leadPoint_0, ref bool_0, ref bool_3, bool_2, bool_4);
        }

        private static CloseShapeTool CreateContourWithShapes(CloseShapeTool closeShapeTool_0, ref List<IDrawObject> list_0)
        {
            CloseShapeTool closeShapeTool = (CloseShapeTool)closeShapeTool_0.Clone();
            closeShapeTool.Id = closeShapeTool_0.Id;
            closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
            closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(list_0);
            return closeShapeTool;
        }

        private static CloseShapeTool GetTargetCloseShape(NewLeadPointInput? newLeadPointInput)
        {
            ArgumentNullException.ThrowIfNull(newLeadPointInput);
            return GetTargetCloseShape(newLeadPointInput.RequireTargetShape());
        }

        private static CloseShapeTool GetTargetCloseShape(IDrawObject targetShape)
        {
            return targetShape as CloseShapeTool
                ?? throw new ArgumentException("TargetShape must be a close-shape tool.", nameof(targetShape));
        }

        private static double GetLineLength(IDrawObject? drawObject)
        {
            return drawObject is not LineTool lineTool || lineTool.ShapeParam is not LineParameter lineParameter
                ? throw new InvalidOperationException("Expected a line with a line parameter.")
                : lineParameter.Length;
        }

        public override List<IDrawObject> GetLeadPointDrawingBasedOnCuttingDirection(LeadPoint currentLeadPoint)
        {
            ArgumentNullException.ThrowIfNull(currentLeadPoint);
            List<IDrawObject> list = currentLeadPoint.DrawObjects.CloneWithSameId();
            if (list != null && currentLeadPoint.LeadCuttingDirection != null && currentLeadPoint.LeadCuttingDirection.ManualCuttingDirection != currentLeadPoint.CuttingDirection)
            {
                bool bool_ = currentLeadPoint.CuttingDirection == CommonEnums.ERotationDirection.CW;
                if (!CAxisHelper.CalculateCAxisForLeadPointV2(currentLeadPoint, currentLeadPoint.Type, bool_, bool3: false, bool4: false, bool5: true))
                {
                    return [];
                }
                list = currentLeadPoint.CuttingDrawingObjects ?? throw new LeadPointFailedException();
                currentLeadPoint.CuttingDrawingObjects = null;
            }
            return list ?? throw new LeadPointFailedException();
        }

    }
}
