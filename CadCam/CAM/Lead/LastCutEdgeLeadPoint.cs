using SteelsFab.CadCam.Shared.ImportExport;
using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.CAM.Toolpaths;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Diagnostics;
using System;
using System.Collections.Generic;
using System.Linq;
using ProtoBuf;

namespace SteelsFab.CadCam.CAM.Lead
{
    [ProtoContract]
    internal class LastCutEdgeLeadPoint : LeadPoint
    {
        private static bool isInnerCloseShape;

        private static double MExtraOffsetDistance { get; set; }

        private static List<CloseShapeTool> MLastCutCloseShapes { get; set; } = [];

        [ProtoMember(1)]
        [LegacyName("mIsNonTransitBevelEdgesCase")]
        private bool IsNonTransitBevelEdgesCase { get; set; }

        [ProtoMember(2, AsReference = true)]
        [LegacyName("targetCloseShape")]
        private CloseShapeTool? TargetCloseShape { get; set; }

        public CloseShapeTool? OriginalTargetCloseShape => TargetCloseShape;

        [ProtoMember(3, AsReference = true)]
        public CloseShapeTool? OriginalSideCloseShape { get; set; }

        internal CloseShapeTool RequireOriginalSideCloseShape()
        {
            return OriginalSideCloseShape
                ?? throw new InvalidOperationException("The lead point has no original side shape.");
        }

        [ProtoMember(4)]
        public bool HasLastCut { get; set; }

        public LastCutEdgeLeadPoint()
        {
            CuttingDirection = CommonEnums.ERotationDirection.CW;
        }

        public LastCutEdgeLeadPoint(LastCutEdgeLeadPoint lastCutEdgeLeadPoint0)
            : base(lastCutEdgeLeadPoint0)
        {
            CuttingDirection = CommonEnums.ERotationDirection.CW;
        }

        public LastCutEdgeLeadPoint(LastCutEdgeLeadPoint lastCutEdgeLeadPoint0, bool bool0)
            : base(lastCutEdgeLeadPoint0, bool0)
        {
            CuttingDirection = CommonEnums.ERotationDirection.CW;
        }

        public LastCutEdgeLeadPoint(NewLeadPointInput newLeadPointInput0, IDrawObject idrawObject0, bool bool0 = false)
            : base((newLeadPointInput0 ?? throw new ArgumentNullException(nameof(newLeadPointInput0))).GetLeadSettings(), !newLeadPointInput0.RequireTargetCloseShape().IsOuterShape)
        {
            IsLiloPointOnShapeDifferent = true;
            IsNonTransitBevelEdgesCase = bool0;
            CAMShapeTool targetCamShape = newLeadPointInput0.RequireTargetCamShape();
            CamShape = targetCamShape;
            OriginalDrawObject = idrawObject0;
            OriginalSideCloseShape = newLeadPointInput0.OriginalSideCloseShape;
            Type = newLeadPointInput0.BevelType;
            CuttingDirection = (!isInnerCloseShape) ? CommonEnums.ERotationDirection.CW : CommonEnums.ERotationDirection.CCW;
            LeadCuttingDirection.SetDirection(CuttingDirection);
            OperationMode = CommonEnums.EOperationMode.Cutting;
            TargetCloseShape = newLeadPointInput0.TargetShape as CloseShapeTool ?? throw new UnreachableException("TargetCloseShape has no value.");
            isInnerCloseShape = !TargetCloseShape.IsOuterShape;
            DrawObjects = TargetCloseShape.CloseShapeParam.DrawingObjects.CloneWithSameId();
            IsOuterLead = !isInnerCloseShape;
            if (!TryPlaceLeads(newLeadPointInput0, this))
            {
                throw new LeadPointFailedException();
            }
        }

        public LastCutEdgeLeadPoint(NewLeadPointInput newLeadPointInput0, IDrawObject idrawObject0, LeadPoint leadPoint0, bool bool0 = false)
            : base((newLeadPointInput0 ?? throw new ArgumentNullException(nameof(newLeadPointInput0))).GetLeadSettings(), !newLeadPointInput0.RequireTargetCloseShape().IsOuterShape)
        {
            IsLiloPointOnShapeDifferent = true;
            if (newLeadPointInput0.BevelType != BevelCuttingType.Side)
            {
                IsNonTransitBevelEdgesCase = bool0;
            }
            CAMShapeTool targetCamShape = newLeadPointInput0.RequireTargetCamShape();
            CamShape = targetCamShape;
            OriginalDrawObject = idrawObject0;
            OriginalSideCloseShape = newLeadPointInput0.OriginalSideCloseShape;
            Type = newLeadPointInput0.BevelType;
            CuttingDirection = (!isInnerCloseShape) ? CommonEnums.ERotationDirection.CW : CommonEnums.ERotationDirection.CCW;
            OperationMode = CommonEnums.EOperationMode.Cutting;
            TargetCloseShape = newLeadPointInput0.TargetShape as CloseShapeTool ?? throw new UnreachableException("TargetCloseShape has no value.");
            isInnerCloseShape = !TargetCloseShape.IsOuterShape;
            DrawObjects = TargetCloseShape.CloseShapeParam.DrawingObjects.CloneWithSameId();
            IsOuterLead = !isInnerCloseShape;
            if (leadPoint0 != null && leadPoint0.IsModified)
            {
                CopyValuesFromLeadPoint(leadPoint0);
            }
            SetManualCuttingDirectionSettings(newLeadPointInput0);
            LeadCuttingDirection.SetDirection((LeadCuttingDirection.ManualCuttingDirection != CommonEnums.ERotationDirection.CW) ? CommonEnums.ERotationDirection.CW : CommonEnums.ERotationDirection.CCW);
            if (!TryPlaceLeadsInManualDirection(newLeadPointInput0, this))
            {
                throw new LeadPointFailedException();
            }
        }

        internal static void SetLastCutCloseShapes(List<CloseShapeTool> list_0)
        {
            List<CloseShapeTool> list_1 = [];
            list_0.ForEach(closeShapeTool_0 =>
            {
                list_1.Add(ShapeHelper.CloneCloseShapeWithSameId(closeShapeTool_0, bool0: true));
            });
            List<CloseShapeTool> list_2 = [];
            list_2 = ShapeHelper.ChainContours(list_1, list_2, bool_0: false, bool_1: true, CommonConstants.MeetTolerance);
            if (list_2 != null && list_2.Count != 0)
            {
                if (list_2.Count == list_0.Count)
                {
                    MLastCutCloseShapes = list_2;
                }
                MLastCutCloseShapes = list_0;
            }
            else
            {
                MLastCutCloseShapes = list_0;
            }
        }

        private bool TryPlaceLeads(NewLeadPointInput newLeadPointInput_0, LeadPoint leadPoint_0)
        {
            List<IDrawObject> drawObjects = leadPoint_0.DrawObjects;
            bool bool_ = true;
            List<IDrawObject> drawObjects2 = drawObjects;
            leadPoint_0.DrawObjects = drawObjects2;
            Configuration configuration = Configuration.GetConfiguration();
            IDrawObject drawObject = leadPoint_0.DrawObjects.First();
            while (drawObject.OperationMode.Mode == CommonEnums.EOperationMode.Loop)
            {
                _ = leadPoint_0.DrawObjects.Remove(drawObject);
                drawObject = leadPoint_0.DrawObjects.First();
            }
            IDrawObject drawObject2 = leadPoint_0.DrawObjects.Last();
            while (drawObject2.OperationMode.Mode == CommonEnums.EOperationMode.Loop)
            {
                _ = leadPoint_0.DrawObjects.Remove(drawObject2);
                drawObject2 = leadPoint_0.DrawObjects.Last();
            }
            UnitPoint startPoint = ShapeHelper.GetStartPoint(drawObject);
            UnitPoint endPoint = ShapeHelper.GetEndPoint(drawObject2);
            leadPoint_0.LiPointOnShape = startPoint;
            leadPoint_0.LoPointOnShape = endPoint;
            if (isInnerCloseShape)
            {
                leadPoint_0.IsLeadOutAsArcSelected = false;
                leadPoint_0.IsLeadInAsArcSelected = false;
                return TryPlaceBevelCornerLeads(drawObject, drawObject2, leadPoint_0, startPoint, endPoint, configuration, newLeadPointInput_0.BevelType, ref bool_, newLeadPointInput_0.NestedShapesOrEmpty, newLeadPointInput_0.WarnIntersectionAction);
            }
            return TryPlaceCornerLeads(drawObject, drawObject2, leadPoint_0, startPoint, endPoint, isInnerCloseShape, configuration, newLeadPointInput_0.BevelType, ref bool_, newLeadPointInput_0.NestedShapesOrEmpty, newLeadPointInput_0.WarnIntersectionAction);
        }

        private bool TryPlaceLeadsInManualDirection(NewLeadPointInput newLeadPointInput_0, LeadPoint leadPoint_0)
        {
            List<IDrawObject> list_ = leadPoint_0.DrawObjects.CloneWithSameId();
            bool bool_ = true;
            if (leadPoint_0.LeadCuttingDirection.ManualCuttingDirection != leadPoint_0.CuttingDirection)
            {
                ShapeHelper.ReverseShapes(ref list_);
            }
            Configuration configuration = Configuration.GetConfiguration();
            IDrawObject drawObject = list_.First();
            while (drawObject.OperationMode.Mode == CommonEnums.EOperationMode.Loop)
            {
                _ = leadPoint_0.DrawObjects.Remove(drawObject);
                drawObject = list_.First();
            }
            IDrawObject drawObject2 = list_.Last();
            while (drawObject2.OperationMode.Mode == CommonEnums.EOperationMode.Loop)
            {
                _ = list_.Remove(drawObject2);
                drawObject2 = list_.Last();
            }
            UnitPoint startPoint = ShapeHelper.GetStartPoint(drawObject);
            UnitPoint endPoint = ShapeHelper.GetEndPoint(drawObject2);
            leadPoint_0.LiPointOnShape = startPoint;
            leadPoint_0.LoPointOnShape = endPoint;
            if (isInnerCloseShape)
            {
                leadPoint_0.IsLeadOutAsArcSelected = false;
                leadPoint_0.IsLeadInAsArcSelected = false;
                return TryPlaceBevelCornerLeadsKeepingEdits(drawObject, drawObject2, leadPoint_0, startPoint, endPoint, isInnerCloseShape, configuration, newLeadPointInput_0.BevelType, ref bool_, newLeadPointInput_0.NestedShapesOrEmpty, newLeadPointInput_0.WarnIntersectionAction);
            }
            return TryPlaceCornerLeadsKeepingEdits(drawObject, drawObject2, leadPoint_0, startPoint, endPoint, isInnerCloseShape, configuration, newLeadPointInput_0.BevelType, ref bool_, newLeadPointInput_0.NestedShapesOrEmpty, newLeadPointInput_0.WarnIntersectionAction);
        }

        private static void UpdatePiercingHole(LeadPoint leadPoint_0, Configuration configuration_0)
        {
            if (LeadHelper.HasLeadInPoint(leadPoint_0))
            {
                configuration_0 ??= Configuration.GetConfiguration();
                LeadHelper.SetPiercingHoleForLead(leadPoint_0, LeadFormulas.Smethod1(configuration_0, leadPoint_0.IsOuterLead), configuration_0.IsLaserMachine);
            }
        }

        protected override LeadPoint CloneMember()
        {
            LastCutEdgeLeadPoint lastCutEdgeLeadPoint = new(this, bool0: true)
            {
                CuttingDirection = CuttingDirection,
                OriginalSideCloseShape = OriginalSideCloseShape,
                HasLastCut = HasLastCut
            };
            return lastCutEdgeLeadPoint;
        }

        private bool TryPlaceCornerLeads(IDrawObject idrawObject_0, IDrawObject idrawObject_1, LeadPoint leadPoint_0, UnitPoint unitPoint_0, UnitPoint unitPoint_1, bool bool_0, Configuration configuration_0, BevelCuttingType bevelCuttingType_0, ref bool bool_1, List<CAMShapeTool> list_0, Func<bool>? func_0)
        {
            BevelCuttingType bevelCuttingType = bevelCuttingType_0;
            BevelCuttingType bevelCuttingType2 = bevelCuttingType_0;
            if (!bool_0)
            {
                if (IsSideAndBevelTransitionApplicable(idrawObject_0))
                {
                    bevelCuttingType = GetTransitType(idrawObject_0);
                }
                if (IsSideAndBevelTransitionApplicable(idrawObject_1))
                {
                    bevelCuttingType2 = GetTransitType(idrawObject_1);
                }
            }
            MExtraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(idrawObject_0, bevelCuttingType);
            leadPoint_0.LiPointOnShape = unitPoint_0;
            if (idrawObject_0 is LineTool line)
            {
                if (bevelCuttingType == BevelCuttingType.Side)
                {
                    PlaceArcLeadInOnLine(line, leadPoint_0, configuration_0);
                }
                else
                {
                    PlaceLineLeadInOnLine(line, leadPoint_0, configuration_0);
                }
            }
            else
            {
                if (idrawObject_0 is not CurveTool curveTool)
                {
                    throw new NotImplementedException();
                }
                if (bevelCuttingType == BevelCuttingType.Side)
                {
                    PlaceArcLeadInOnCurve(curveTool, leadPoint_0, bool_0, configuration_0);
                }
                else
                {
                    PlaceLineLeadInOnCurve(curveTool, leadPoint_0, configuration_0);
                }
            }
            MExtraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(idrawObject_1, bevelCuttingType2);
            leadPoint_0.LoPointOnShape = unitPoint_1;
            if (idrawObject_1 is LineTool line2)
            {
                if (bevelCuttingType2 == BevelCuttingType.Side)
                {
                    PlaceArcLeadOutOnLine(line2, leadPoint_0, configuration_0);
                }
                else
                {
                    PlaceLineLeadOutOnLine(line2, leadPoint_0, configuration_0);
                }
            }
            else
            {
                if (idrawObject_1 is not CurveTool curveTool2)
                {
                    throw new NotImplementedException();
                }
                if (bevelCuttingType2 == BevelCuttingType.Side)
                {
                    PlaceArcLeadOutOnCurve(curveTool2, leadPoint_0, bool_0, configuration_0);
                }
                else
                {
                    PlaceLineLeadOutOnCurve(curveTool2, leadPoint_0, configuration_0);
                }
            }
            if (bool_1 && LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_0, list_0) && func_0 != null)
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
            UpdatePiercingHole(leadPoint_0, configuration_0);
            return true;
        }

        private bool TryPlaceCornerLeadsKeepingEdits(IDrawObject idrawObject_0, IDrawObject idrawObject_1, LeadPoint leadPoint_0, UnitPoint unitPoint_0, UnitPoint unitPoint_1, bool bool_0, Configuration configuration_0, BevelCuttingType bevelCuttingType_0, ref bool bool_1, List<CAMShapeTool> list_0, Func<bool>? func_0)
        {
            BevelCuttingType bevelCuttingType = bevelCuttingType_0;
            BevelCuttingType bevelCuttingType2 = bevelCuttingType_0;
            if (!bool_0)
            {
                if (IsSideAndBevelTransitionApplicable(idrawObject_0))
                {
                    bevelCuttingType = GetTransitType(idrawObject_0);
                }
                if (IsSideAndBevelTransitionApplicable(idrawObject_1))
                {
                    bevelCuttingType2 = GetTransitType(idrawObject_1);
                }
            }
            MExtraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(idrawObject_0, bevelCuttingType);
            leadPoint_0.LiPointOnShape = unitPoint_0;
            if (idrawObject_0 is LineTool line3)
            {
                if (bevelCuttingType == BevelCuttingType.Side)
                {
                    RestoreArcLeadInOnLine(line3, leadPoint_0, configuration_0);
                }
                else
                {
                    RestoreLineLeadInOnLine(line3, leadPoint_0, configuration_0);
                }
            }
            else
            {
                if (idrawObject_0 is not CurveTool curveTool)
                {
                    throw new NotImplementedException();
                }
                if (bevelCuttingType == BevelCuttingType.Side)
                {
                    RestoreArcLeadInOnCurve(curveTool, leadPoint_0, bool_0, configuration_0);
                }
                else
                {
                    RestoreLineLeadInOnCurve(curveTool, leadPoint_0, configuration_0);
                }
            }
            MExtraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(idrawObject_1, bevelCuttingType2);
            leadPoint_0.LoPointOnShape = unitPoint_1;
            if (idrawObject_1 is LineTool line4)
            {
                if (bevelCuttingType2 == BevelCuttingType.Side)
                {
                    RestoreArcLeadOutOnLine(line4, leadPoint_0, configuration_0);
                }
                else
                {
                    RestoreLineLeadOutOnLine(line4, leadPoint_0, configuration_0);
                }
            }
            else
            {
                if (idrawObject_1 is not CurveTool curveTool2)
                {
                    throw new NotImplementedException();
                }
                if (bevelCuttingType2 == BevelCuttingType.Side)
                {
                    RestoreArcLeadOutOnCurve(curveTool2, leadPoint_0, bool_0, configuration_0);
                }
                else
                {
                    RestoreLineLeadOutOnCurve(curveTool2, leadPoint_0, configuration_0);
                }
            }
            if (bool_1 && LeadValidationHelper.CheckLeadPointCamShapeIntersectionV2(leadPoint_0, list_0) && func_0 != null)
            {
                _ = func_0();
                if (!LeadPartCheckState.bool_3)
                {
                    throw new NotImplementedException();
                }
                bool_1 = false;
            }
            bool result = true;
            bool bool_2 = !bool_0;
            if (bevelCuttingType_0 != BevelCuttingType.Side)
            {
                result = (leadPoint_0.LeadCuttingDirection.ManualCuttingDirection == leadPoint_0.CuttingDirection) ? CAxisHelper.CalculateCAxisForLeadPoint(leadPoint_0, leadPoint_0.Type, bool_2, bool3: false, bool4: false) : CAxisHelper.CalculateCAxisForLeadPointV2(leadPoint_0, leadPoint_0.Type, bool_2, bool3: false, bool4: false);
            }
            UpdatePiercingHole(leadPoint_0, configuration_0);
            return result;
        }

        private static void PlaceArcLeadInOnLine(IDrawObject idrawObject_0, LeadPoint leadPoint_0, Configuration configuration_0)
        {
            double shapeAngle = ShapeHelper.GetShapeAngle(idrawObject_0);
            bool isLeadInAsArcSelected = leadPoint_0.IsLeadInAsArcSelected;
            double num = leadPoint_0.LeadInLength;
            double num2 = leadPoint_0.LeadInRadius;
            double leadInAngle = leadPoint_0.LeadInAngle;
            double num3 = leadPoint_0.LeadInLength;
            double num4 = LeadFormulas.Smethod1(configuration_0, leadPoint_0.IsOuterLead);
            bool useManualLeadInLeadOutSettings;
            if (!(useManualLeadInLeadOutSettings = configuration_0.UseManualLeadInLeadOutSettings))
            {
                leadPoint_0.IsLeadInAsArcSelected = false;
                isLeadInAsArcSelected = leadPoint_0.IsLeadInAsArcSelected;
            }
            if (isLeadInAsArcSelected)
            {
                if (num != 0.0 && num2 != 0.0)
                {
                    if (!useManualLeadInLeadOutSettings)
                    {
                        num2 = 3.0 * num4;
                        num = (num2 * 2.0 * 3.14 / 5.0) + MExtraOffsetDistance;
                    }
                    double num5 = num / (Math.PI * 2.0 * num2) * 360.0;
                    UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint_0.LiPointOnShape, ConversionHelper.DegressToRadians(shapeAngle + 90.0), num2, bool0: false);
                    double num6 = LineHelper.LineAngle(unitPoint, leadPoint_0.LiPointOnShape);
                    if (num != 0.0 && num2 != 0.0)
                    {
                        double double_ = num6 - num5;
                        leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, num2, double_, bool0: true);
                        leadPoint_0.LeadInArcCenterPoint = unitPoint;
                    }
                    else
                    {
                        leadPoint_0.LeadInPoint = leadPoint_0.LiPointOnShape;
                        leadPoint_0.LeadInArcCenterPoint = leadPoint_0.LiPointOnShape;
                    }
                }
                else
                {
                    leadPoint_0.LeadInPoint = leadPoint_0.LiPointOnShape;
                    leadPoint_0.LeadInArcCenterPoint = leadPoint_0.LiPointOnShape;
                }
            }
            else
            {
                double num7 = shapeAngle;
                double num8;
                if (!useManualLeadInLeadOutSettings)
                {
                    num8 = num7 + 180.0;
                    num3 = (2.0 * num4) + MExtraOffsetDistance;
                }
                else
                {
                    num8 = shapeAngle + 180.0 - leadInAngle;
                }
                leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiPointOnShape, num3, num8, bool0: true);
                leadPoint_0.LeadInLength = num3;
                leadPoint_0.LeadInAngle = LineHelper.LineAngle(leadPoint_0.LeadInPoint, leadPoint_0.LiPointOnShape);
            }
        }

        private static void RestoreArcLeadInOnLine(IDrawObject idrawObject_0, LeadPoint leadPoint_0, Configuration configuration_0)
        {
            double shapeAngle = ShapeHelper.GetShapeAngle(idrawObject_0);
            bool isLeadInAsArcSelected = leadPoint_0.IsLeadInAsArcSelected;
            double num = leadPoint_0.LeadInLength;
            double num2 = leadPoint_0.LeadInRadius;
            double leadInAngle = leadPoint_0.LeadInAngle;
            double num3 = leadPoint_0.LeadInLength;
            double num4 = LeadFormulas.Smethod1(configuration_0, leadPoint_0.IsOuterLead);
            bool useManualLeadInLeadOutSettings = configuration_0.UseManualLeadInLeadOutSettings;
            if (leadPoint_0.IsModified && leadPoint_0.LeadInObject is LineTool)
            {
                num3 = ((LineParameter)leadPoint_0.RequireLeadInObject().ShapeParam).Length;
            }
            if (!useManualLeadInLeadOutSettings)
            {
                leadPoint_0.IsLeadInAsArcSelected = false;
                isLeadInAsArcSelected = leadPoint_0.IsLeadInAsArcSelected;
            }
            if (isLeadInAsArcSelected)
            {
                if (num != 0.0 && num2 != 0.0)
                {
                    if (!useManualLeadInLeadOutSettings)
                    {
                        num2 = 3.0 * num4;
                        num = (num2 * 2.0 * 3.14 / 5.0) + MExtraOffsetDistance;
                    }
                    double num5 = num / (Math.PI * 2.0 * num2) * 360.0;
                    UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint_0.LiPointOnShape, ConversionHelper.DegressToRadians(shapeAngle + 90.0), num2, bool0: false);
                    double num6 = LineHelper.LineAngle(unitPoint, leadPoint_0.LiPointOnShape);
                    if (num != 0.0 && num2 != 0.0)
                    {
                        double double_ = num6 - num5;
                        leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, num2, double_, bool0: true);
                        leadPoint_0.LeadInArcCenterPoint = unitPoint;
                    }
                    else
                    {
                        leadPoint_0.LeadInPoint = leadPoint_0.LiPointOnShape;
                        leadPoint_0.LeadInArcCenterPoint = leadPoint_0.LiPointOnShape;
                    }
                }
                else
                {
                    leadPoint_0.LeadInPoint = leadPoint_0.LiPointOnShape;
                    leadPoint_0.LeadInArcCenterPoint = leadPoint_0.LiPointOnShape;
                }
                return;
            }
            double num7 = shapeAngle;
            double num8;
            if (!useManualLeadInLeadOutSettings)
            {
                num8 = num7 + 180.0;
                if (!leadPoint_0.IsModified)
                {
                    num3 = (2.0 * num4) + MExtraOffsetDistance;
                }
            }
            else
            {
                num8 = shapeAngle + 180.0 - leadInAngle;
            }
            leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiPointOnShape, num3, num8, bool0: true);
            leadPoint_0.LeadInLength = num3;
            leadPoint_0.LeadInAngle = LineHelper.LineAngle(leadPoint_0.LeadInPoint, leadPoint_0.LiPointOnShape);
        }

        private static void PlaceArcLeadOutOnLine(IDrawObject idrawObject_0, LeadPoint leadPoint_0, Configuration configuration_0)
        {
            double shapeAngle = ShapeHelper.GetShapeAngle(idrawObject_0);
            bool isLeadOutAsArcSelected = leadPoint_0.IsLeadOutAsArcSelected;
            double double_ = leadPoint_0.LeadOutLength;
            double double_2 = leadPoint_0.LeadOutRadius;
            double double_3 = leadPoint_0.LeadOutLength;
            if (configuration_0.IsLaserMachine)
            {
                LeadStrategyHelper.ResetValues(ref double_, ref double_2, ref double_3);
                LeadStrategyHelper.ResetLeadOut(leadPoint_0);
            }
            double num = LeadFormulas.Smethod1(configuration_0, leadPoint_0.IsOuterLead);
            bool useManualLeadInLeadOutSettings;
            if (!(useManualLeadInLeadOutSettings = configuration_0.UseManualLeadInLeadOutSettings))
            {
                leadPoint_0.IsLeadOutAsArcSelected = false;
                isLeadOutAsArcSelected = leadPoint_0.IsLeadOutAsArcSelected;
            }
            if (isLeadOutAsArcSelected)
            {
                if (isInnerCloseShape && leadPoint_0.Type != BevelCuttingType.Side)
                {
                    double_ = 0.0;
                    double_2 = 0.0;
                }
                if (double_ != 0.0 && double_2 != 0.0)
                {
                    double num2 = double_ / (Math.PI * 2.0 * double_2) * 360.0;
                    UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint_0.LoPointOnShape, ConversionHelper.DegressToRadians(shapeAngle + 90.0), double_2, bool0: false);
                    double num3 = LineHelper.LineAngle(unitPoint, leadPoint_0.LoPointOnShape);
                    double double_4 = num3 + num2;
                    leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint, double_2, double_4, bool0: true);
                    leadPoint_0.LeadOutArcCenterPoint = unitPoint;
                }
                else
                {
                    leadPoint_0.LeadOutPoint = leadPoint_0.LoPointOnShape;
                    leadPoint_0.LeadOutArcCenterPoint = leadPoint_0.LoPointOnShape;
                }
            }
            else
            {
                double double_5 = shapeAngle + leadPoint_0.LeadOutAngle;
                if (!useManualLeadInLeadOutSettings)
                {
                    shapeAngle += 180.0;
                    double_5 = shapeAngle + 180.0;
                    double_3 = num + MExtraOffsetDistance;
                }
                if (isInnerCloseShape && leadPoint_0.Type != BevelCuttingType.Side)
                {
                    double_3 = 0.0;
                }
                leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_0.LoPointOnShape, double_3, double_5, bool0: true);
                leadPoint_0.LeadOutLength = double_3;
                leadPoint_0.LeadOutAngle = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, leadPoint_0.LeadOutPoint);
            }
        }

        private void RestoreArcLeadOutOnLine(IDrawObject idrawObject_0, LeadPoint leadPoint_0, Configuration configuration_0)
        {
            double shapeAngle = ShapeHelper.GetShapeAngle(idrawObject_0);
            bool isLeadOutAsArcSelected = leadPoint_0.IsLeadOutAsArcSelected;
            double double_ = leadPoint_0.LeadOutLength;
            double double_2 = leadPoint_0.LeadOutRadius;
            double double_3 = leadPoint_0.LeadOutAngle;
            double double_4 = leadPoint_0.LeadOutLength;
            double double_5 = 0.0;
            double double_6 = 0.0;
            double double_7 = 0.0;
            double double_8 = 0.0;
            if (leadPoint_0.IsModified)
            {
                LeadStrategyHelper.GetLeadInOutObjectValuesFromOldLeadPoint(leadPoint_0, leadPoint_0.DrawObjects, ref double_5, ref double_6, ref double_7, ref double_8, ref double_2, ref double_, ref double_4, ref double_3);
            }
            if (configuration_0.IsLaserMachine)
            {
                LeadStrategyHelper.ResetValues(ref double_, ref double_2, ref double_4);
                LeadStrategyHelper.ResetLeadOut(leadPoint_0);
            }
            double num = LeadFormulas.Smethod1(configuration_0, leadPoint_0.IsOuterLead);
            bool useManualLeadInLeadOutSettings;
            if (!(useManualLeadInLeadOutSettings = configuration_0.UseManualLeadInLeadOutSettings))
            {
                leadPoint_0.IsLeadOutAsArcSelected = false;
                isLeadOutAsArcSelected = leadPoint_0.IsLeadOutAsArcSelected;
            }
            if (isLeadOutAsArcSelected)
            {
                if (isInnerCloseShape && leadPoint_0.Type != BevelCuttingType.Side)
                {
                    double_ = 0.0;
                    double_2 = 0.0;
                }
                if (double_ != 0.0 && double_2 != 0.0)
                {
                    double num2 = double_ / (Math.PI * 2.0 * double_2) * 360.0;
                    UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint_0.LoPointOnShape, ConversionHelper.DegressToRadians(shapeAngle + 90.0), double_2, bool0: false);
                    double num3 = LineHelper.LineAngle(unitPoint, leadPoint_0.LoPointOnShape);
                    double double_9 = num3 + num2;
                    leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint, double_2, double_9, bool0: true);
                    leadPoint_0.LeadOutArcCenterPoint = unitPoint;
                }
                else
                {
                    leadPoint_0.LeadOutPoint = leadPoint_0.LoPointOnShape;
                    leadPoint_0.LeadOutArcCenterPoint = leadPoint_0.LoPointOnShape;
                }
                return;
            }
            double double_10 = shapeAngle + leadPoint_0.LeadOutAngle;
            if (!useManualLeadInLeadOutSettings)
            {
                shapeAngle += 180.0;
                double_10 = shapeAngle + 180.0;
                if (!IsModified)
                {
                    double_4 = num + MExtraOffsetDistance;
                }
            }
            if (isInnerCloseShape && leadPoint_0.Type != BevelCuttingType.Side)
            {
                double_3 = 0.0;
                double_4 = 0.0;
            }
            leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_0.LoPointOnShape, double_4, double_10, bool0: true);
            leadPoint_0.LeadOutLength = double_4;
            leadPoint_0.LeadOutAngle = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, leadPoint_0.LeadOutPoint);
        }

        private static void PlaceLineLeadInOnLine(IDrawObject idrawObject_0, LeadPoint leadPoint_0, Configuration configuration_0)
        {
            leadPoint_0.IsLeadInAsArcSelected = false;
            double shapeAngle = ShapeHelper.GetShapeAngle(idrawObject_0);
            _ = leadPoint_0.LeadInLength;
            double num = LeadFormulas.Smethod1(configuration_0, leadPoint_0.IsOuterLead);
            double leadInLength = (2.0 * num) + MExtraOffsetDistance;
            if (leadInLength == 0.0)
            {
                leadPoint_0.LeadInPoint = leadPoint_0.LiPointOnShape;
                leadPoint_0.LeadInArcCenterPoint = leadPoint_0.LiPointOnShape;
                return;
            }
            double num2 = shapeAngle;
            double double_ = num2 + 180.0;
            leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiPointOnShape, leadInLength, double_, bool0: true);
            leadPoint_0.LeadInLength = leadInLength;
            leadPoint_0.LeadInAngle = LineHelper.LineAngle(leadPoint_0.LeadInPoint, leadPoint_0.LiPointOnShape);
        }

        private static void RestoreLineLeadInOnLine(IDrawObject idrawObject_0, LeadPoint leadPoint_0, Configuration configuration_0)
        {
            leadPoint_0.IsLeadInAsArcSelected = false;
            double shapeAngle = ShapeHelper.GetShapeAngle(idrawObject_0);
            _ = leadPoint_0.LeadInLength;
            double num = LeadFormulas.Smethod1(configuration_0, leadPoint_0.IsOuterLead);
            double leadInLength = (2.0 * num) + MExtraOffsetDistance;
            if (leadPoint_0.IsModified && leadPoint_0.LeadInObject is LineTool)
            {
                leadInLength = ((LineParameter)leadPoint_0.RequireLeadInObject().ShapeParam).Length;
            }
            if (leadInLength == 0.0)
            {
                leadPoint_0.LeadInPoint = leadPoint_0.LiPointOnShape;
                leadPoint_0.LeadInArcCenterPoint = leadPoint_0.LiPointOnShape;
                return;
            }
            double num2 = shapeAngle;
            double double_ = num2 + 180.0;
            leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiPointOnShape, leadInLength, double_, bool0: true);
            leadPoint_0.LeadInLength = leadInLength;
            leadPoint_0.LeadInAngle = LineHelper.LineAngle(leadPoint_0.LeadInPoint, leadPoint_0.LiPointOnShape);
        }

        private static void PlaceLineLeadOutOnLine(IDrawObject idrawObject_0, LeadPoint leadPoint_0, Configuration configuration_0)
        {
            leadPoint_0.IsLeadOutAsArcSelected = false;
            double shapeAngle = ShapeHelper.GetShapeAngle(idrawObject_0);
            _ = leadPoint_0.LeadOutLength;
            double num = LeadFormulas.Smethod1(configuration_0, leadPoint_0.IsOuterLead);
            double leadOutLength = num + MExtraOffsetDistance;
            if (configuration_0.IsLaserMachine)
            {
                LeadStrategyHelper.ResetValues(ref leadOutLength);
                LeadStrategyHelper.ResetLeadOut(leadPoint_0);
            }
            shapeAngle += 180.0;
            double double_ = shapeAngle + 180.0;
            leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_0.LoPointOnShape, leadOutLength, double_, bool0: true);
            leadPoint_0.LeadOutLength = leadOutLength;
            leadPoint_0.LeadOutAngle = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, leadPoint_0.LeadOutPoint);
        }

        private static void RestoreLineLeadOutOnLine(IDrawObject idrawObject_0, LeadPoint leadPoint_0, Configuration configuration_0)
        {
            leadPoint_0.IsLeadOutAsArcSelected = false;
            double shapeAngle = ShapeHelper.GetShapeAngle(idrawObject_0);
            _ = leadPoint_0.LeadOutLength;
            double num = LeadFormulas.Smethod1(configuration_0, leadPoint_0.IsOuterLead);
            double leadOutLength = num + MExtraOffsetDistance;
            if (leadPoint_0.IsModified && leadPoint_0.LeadOutObject is LineTool)
            {
                leadOutLength = ((LineParameter)leadPoint_0.RequireLeadOutObject().ShapeParam).Length;
            }
            if (configuration_0.IsLaserMachine)
            {
                LeadStrategyHelper.ResetValues(ref leadOutLength);
                LeadStrategyHelper.ResetLeadOut(leadPoint_0);
            }
            shapeAngle += 180.0;
            double double_ = shapeAngle + 180.0;
            leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_0.LoPointOnShape, leadOutLength, double_, bool0: true);
            leadPoint_0.LeadOutLength = leadOutLength;
            leadPoint_0.LeadOutAngle = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, leadPoint_0.LeadOutPoint);
        }

        private void PlaceArcLeadInOnCurve(CurveTool curveTool_0, LeadPoint leadPoint_0, bool bool_0, Configuration configuration_0)
        {
            _ = leadPoint_0.LeadInLength;
            _ = leadPoint_0.LeadInRadius;
            bool useManualLeadInLeadOutSettings = configuration_0.UseManualLeadInLeadOutSettings;
            double num = LeadFormulas.Smethod1(configuration_0, leadPoint_0.IsOuterLead);
            double num2 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_0.LiPointOnShape);
            CloseShapeTool? originalSideCloseShape = OriginalSideCloseShape;
            double leadInLength;
            double leadInRadius;
            if (bool_0)
            {
                if (useManualLeadInLeadOutSettings)
                {
                    if (leadPoint_0.IsLeadInAsArcSelected)
                    {
                        if (leadPoint_0.LeadInLength == 0.0 && leadPoint_0.LeadInRadius == 0.0)
                        {
                            leadPoint_0.LeadInPoint = leadPoint_0.LiPointOnShape;
                            leadPoint_0.LeadInArcCenterPoint = leadPoint_0.LiPointOnShape;
                            return;
                        }
                        double num3 = leadPoint_0.LeadInLength / (Math.PI * 2.0 * leadPoint_0.LeadInRadius) * 360.0;
                        if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape, curveTool_0))
                        {
                            num2 = LineHelper.LineAngle(leadPoint_0.LiPointOnShape, curveTool_0.CurveParam.CenterPoint);
                        }
                        UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint_0.LiPointOnShape, (!bool_0) ? ConversionHelper.DegressToRadians(num2) : ConversionHelper.DegressToRadians(num2 + 180.0), leadPoint_0.LeadInRadius, bool0: false);
                        double double_ = (!bool_0) ? (num2 - num3 + 180.0) : (num2 - num3);
                        leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadPoint_0.LeadInRadius, double_, bool0: true);
                        leadPoint_0.LeadInArcCenterPoint = unitPoint;
                    }
                    else if (leadPoint_0.LeadInLength == 0.0)
                    {
                        leadPoint_0.LeadInPoint = leadPoint_0.LiPointOnShape;
                        leadPoint_0.LeadInArcCenterPoint = leadPoint_0.LiPointOnShape;
                    }
                    else
                    {
                        if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape, curveTool_0))
                        {
                            num2 = LineHelper.LineAngle(leadPoint_0.LiPointOnShape, curveTool_0.CurveParam.CenterPoint);
                        }
                        double double_2 = (!bool_0) ? (num2 + 90.0 - leadPoint_0.LeadInAngle) : (num2 - 90.0 - leadPoint_0.LeadInAngle);
                        leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiPointOnShape, leadPoint_0.LeadInLength, double_2, bool0: true);
                    }
                    return;
                }
                leadPoint_0.IsLeadInAsArcSelected = true;
                leadInRadius = 3.0 * num;
                leadInLength = (leadInRadius * 2.0 * 3.14 / 5.0) + MExtraOffsetDistance;
                IDrawObject originalSideObject = GetOriginalSideObject(curveTool_0);
                double double_3 = -1.0;
                if (originalSideObject == curveTool_0)
                {
                    double_3 = BevelShapeHelper.Smethod10(originalSideObject, leadPoint_0.Type);
                }
                if (originalSideObject.ObjectType == CommonEnums.EShape.Curve)
                {
                    if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape, (CurveTool)originalSideObject, double_3))
                    {
                        num2 = LineHelper.LineAngle(leadPoint_0.LiPointOnShape, curveTool_0.CurveParam.CenterPoint);
                    }
                }
                else if (originalSideObject.ObjectType == CommonEnums.EShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape, originalSideObject as ArcTool, double_3))
                {
                    num2 = LineHelper.LineAngle(leadPoint_0.LiPointOnShape, curveTool_0.CurveParam.CenterPoint);
                }
                double num4 = curveTool_0.CurveParam.Radius * 2.0;
                if (num4.LessOrEqualsInPrecision4(25.0 * CommonConstants.MMScan))
                {
                    leadInRadius = num4 / 4.0;
                    leadInLength = 0.79 * num4;
                    leadPoint_0.LeadInRadius = leadInRadius;
                    leadPoint_0.LeadInLength = leadInLength;
                }
                double num5 = leadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
                UnitPoint unitPoint2 = HitUtil.LineEndpoint(leadPoint_0.LiPointOnShape, ConversionHelper.DegressToRadians(num2 + 180.0), leadInRadius, bool0: false);
                double double_4 = num2 - num5;
                leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint2, leadInRadius, double_4, bool0: true);
                leadPoint_0.LeadInArcCenterPoint = unitPoint2;
                return;
            }
            if (useManualLeadInLeadOutSettings)
            {
                if (leadPoint_0.IsLeadInAsArcSelected)
                {
                    if (leadPoint_0.LeadInLength == 0.0 && leadPoint_0.LeadInRadius == 0.0)
                    {
                        leadPoint_0.LeadInPoint = leadPoint_0.LiPointOnShape;
                        leadPoint_0.LeadInArcCenterPoint = leadPoint_0.LiPointOnShape;
                        return;
                    }
                    double num6 = leadPoint_0.LeadInLength / (Math.PI * 2.0 * leadPoint_0.LeadInRadius) * 360.0;
                    if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape, curveTool_0))
                    {
                        num2 = LineHelper.LineAngle(leadPoint_0.LiPointOnShape, curveTool_0.CurveParam.CenterPoint);
                    }
                    UnitPoint unitPoint3 = HitUtil.LineEndpoint(leadPoint_0.LiPointOnShape, (!bool_0) ? ConversionHelper.DegressToRadians(num2) : ConversionHelper.DegressToRadians(num2 + 180.0), leadPoint_0.LeadInRadius, bool0: false);
                    double double_5 = (!bool_0) ? (num2 - num6 + 180.0) : (num2 - num6);
                    leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint3, leadPoint_0.LeadInRadius, double_5, bool0: true);
                    leadPoint_0.LeadInArcCenterPoint = unitPoint3;
                }
                else if (leadPoint_0.LeadInLength == 0.0)
                {
                    leadPoint_0.LeadInPoint = leadPoint_0.LiPointOnShape;
                    leadPoint_0.LeadInArcCenterPoint = leadPoint_0.LiPointOnShape;
                }
                else
                {
                    if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape, curveTool_0))
                    {
                        num2 = LineHelper.LineAngle(leadPoint_0.LiPointOnShape, curveTool_0.CurveParam.CenterPoint);
                    }
                    double double_6 = (!bool_0) ? (num2 + 90.0 - leadPoint_0.LeadInAngle) : (num2 - 90.0 - leadPoint_0.LeadInAngle);
                    leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiPointOnShape, leadPoint_0.LeadInLength, double_6, bool0: true);
                }
                return;
            }
            leadPoint_0.IsLeadInAsArcSelected = true;
            leadInRadius = 3.0 * num;
            leadInLength = (leadInRadius * 2.0 * 3.14 / 5.0) + MExtraOffsetDistance;
            if (leadInLength != 0.0 && leadInRadius != 0.0)
            {
                num2 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_0.LiPointOnShape);
                IDrawObject originalSideObject2 = GetOriginalSideObject(curveTool_0);
                double double_7 = -1.0;
                if (originalSideObject2 == curveTool_0)
                {
                    double_7 = BevelShapeHelper.Smethod10(originalSideObject2, leadPoint_0.Type);
                }
                if (originalSideObject2.ObjectType == CommonEnums.EShape.Curve)
                {
                    if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape, (CurveTool)originalSideObject2, double_7))
                    {
                        num2 = LineHelper.LineAngle(leadPoint_0.LiPointOnShape, curveTool_0.CurveParam.CenterPoint);
                    }
                }
                else if (originalSideObject2.ObjectType == CommonEnums.EShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape, originalSideObject2 as ArcTool, double_7))
                {
                    num2 = LineHelper.LineAngle(leadPoint_0.LiPointOnShape, curveTool_0.CurveParam.CenterPoint);
                }
                double num7 = leadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
                UnitPoint unitPoint4 = HitUtil.LineEndpoint(leadPoint_0.LiPointOnShape, ConversionHelper.DegressToRadians(num2), leadInRadius, bool0: false);
                double num8 = num2 - num7 + 180.0;
                leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint4, leadInRadius, num8, bool0: true);
                leadPoint_0.LeadInArcCenterPoint = unitPoint4;
                leadPoint_0.LeadInLength = leadInLength;
                leadPoint_0.LeadInRadius = leadInRadius;
                leadPoint_0.LeadInAngle = num8;
            }
            else
            {
                leadPoint_0.LeadInPoint = leadPoint_0.LiPointOnShape;
                leadPoint_0.LeadInArcCenterPoint = leadPoint_0.LiPointOnShape;
            }
        }

        private void RestoreArcLeadInOnCurve(CurveTool curveTool_0, LeadPoint leadPoint_0, bool bool_0, Configuration configuration_0)
        {
            double double_ = leadPoint_0.LeadInLength;
            double double_2 = leadPoint_0.LeadInRadius;
            double double_3 = leadPoint_0.LeadInAngle;
            double double_4 = leadPoint_0.LeadInLength;
            bool useManualLeadInLeadOutSettings = configuration_0.UseManualLeadInLeadOutSettings;
            double num = LeadFormulas.Smethod1(configuration_0, leadPoint_0.IsOuterLead);
            double double_5 = 0.0;
            double double_6 = 0.0;
            double double_7 = 0.0;
            double double_8 = 0.0;
            bool isModified;
            if (isModified = leadPoint_0.IsModified)
            {
                LeadStrategyHelper.GetLeadInOutObjectValuesFromOldLeadPoint(leadPoint_0, leadPoint_0.DrawObjects, ref double_2, ref double_, ref double_4, ref double_3, ref double_5, ref double_6, ref double_7, ref double_8);
            }
            double num2 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_0.LiPointOnShape);
            CloseShapeTool? originalSideCloseShape = OriginalSideCloseShape;
            if (bool_0)
            {
                if (useManualLeadInLeadOutSettings)
                {
                    if (leadPoint_0.IsLeadInAsArcSelected)
                    {
                        if (leadPoint_0.LeadInLength == 0.0 && leadPoint_0.LeadInRadius == 0.0)
                        {
                            leadPoint_0.LeadInPoint = leadPoint_0.LiPointOnShape;
                            leadPoint_0.LeadInArcCenterPoint = leadPoint_0.LiPointOnShape;
                            return;
                        }
                        double num3 = leadPoint_0.LeadInLength / (Math.PI * 2.0 * leadPoint_0.LeadInRadius) * 360.0;
                        if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape, curveTool_0))
                        {
                            num2 = LineHelper.LineAngle(leadPoint_0.LiPointOnShape, curveTool_0.CurveParam.CenterPoint);
                        }
                        UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint_0.LiPointOnShape, (!bool_0) ? ConversionHelper.DegressToRadians(num2) : ConversionHelper.DegressToRadians(num2 + 180.0), leadPoint_0.LeadInRadius, bool0: false);
                        double double_9 = (!bool_0) ? (num2 - num3 + 180.0) : (num2 - num3);
                        leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadPoint_0.LeadInRadius, double_9, bool0: true);
                        leadPoint_0.LeadInArcCenterPoint = unitPoint;
                    }
                    else if (leadPoint_0.LeadInLength == 0.0)
                    {
                        leadPoint_0.LeadInPoint = leadPoint_0.LiPointOnShape;
                        leadPoint_0.LeadInArcCenterPoint = leadPoint_0.LiPointOnShape;
                    }
                    else
                    {
                        if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape, curveTool_0))
                        {
                            num2 = LineHelper.LineAngle(leadPoint_0.LiPointOnShape, curveTool_0.CurveParam.CenterPoint);
                        }
                        double double_10 = (!bool_0) ? (num2 + 90.0 - leadPoint_0.LeadInAngle) : (num2 - 90.0 - leadPoint_0.LeadInAngle);
                        leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiPointOnShape, leadPoint_0.LeadInLength, double_10, bool0: true);
                    }
                    return;
                }
                leadPoint_0.IsLeadInAsArcSelected = true;
                double_2 = 3.0 * num;
                double_ = (double_2 * 2.0 * 3.14 / 5.0) + MExtraOffsetDistance;
                IDrawObject originalSideObject = GetOriginalSideObject(curveTool_0);
                double double_11 = -1.0;
                if (originalSideObject == curveTool_0)
                {
                    double_11 = BevelShapeHelper.Smethod10(originalSideObject, leadPoint_0.Type);
                }
                if (originalSideObject.ObjectType == CommonEnums.EShape.Curve)
                {
                    if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape, (CurveTool)originalSideObject, double_11))
                    {
                        num2 = LineHelper.LineAngle(leadPoint_0.LiPointOnShape, curveTool_0.CurveParam.CenterPoint);
                    }
                }
                else if (originalSideObject.ObjectType == CommonEnums.EShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape, originalSideObject as ArcTool, double_11))
                {
                    num2 = LineHelper.LineAngle(leadPoint_0.LiPointOnShape, curveTool_0.CurveParam.CenterPoint);
                }
                double num4 = curveTool_0.CurveParam.Radius * 2.0;
                if (num4.LessOrEqualsInPrecision4(25.0 * CommonConstants.MMScan))
                {
                    double_2 = num4 / 4.0;
                    double_ = 0.79 * num4;
                    leadPoint_0.LeadInRadius = double_2;
                    leadPoint_0.LeadInLength = double_;
                }
                double num5 = double_ / (Math.PI * 2.0 * double_2) * 360.0;
                UnitPoint unitPoint2 = HitUtil.LineEndpoint(leadPoint_0.LiPointOnShape, ConversionHelper.DegressToRadians(num2 + 180.0), double_2, bool0: false);
                double double_12 = num2 - num5;
                leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint2, double_2, double_12, bool0: true);
                leadPoint_0.LeadInArcCenterPoint = unitPoint2;
                return;
            }
            if (useManualLeadInLeadOutSettings)
            {
                if (leadPoint_0.IsLeadInAsArcSelected)
                {
                    if (leadPoint_0.LeadInLength == 0.0 && leadPoint_0.LeadInRadius == 0.0)
                    {
                        leadPoint_0.LeadInPoint = leadPoint_0.LiPointOnShape;
                        leadPoint_0.LeadInArcCenterPoint = leadPoint_0.LiPointOnShape;
                        return;
                    }
                    double num6 = leadPoint_0.LeadInLength / (Math.PI * 2.0 * leadPoint_0.LeadInRadius) * 360.0;
                    if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape, curveTool_0))
                    {
                        num2 = LineHelper.LineAngle(leadPoint_0.LiPointOnShape, curveTool_0.CurveParam.CenterPoint);
                    }
                    UnitPoint unitPoint3 = HitUtil.LineEndpoint(leadPoint_0.LiPointOnShape, (!bool_0) ? ConversionHelper.DegressToRadians(num2) : ConversionHelper.DegressToRadians(num2 + 180.0), leadPoint_0.LeadInRadius, bool0: false);
                    double double_13 = (!bool_0) ? (num2 - num6 + 180.0) : (num2 - num6);
                    leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint3, leadPoint_0.LeadInRadius, double_13, bool0: true);
                    leadPoint_0.LeadInArcCenterPoint = unitPoint3;
                }
                else if (leadPoint_0.LeadInLength == 0.0)
                {
                    leadPoint_0.LeadInPoint = leadPoint_0.LiPointOnShape;
                    leadPoint_0.LeadInArcCenterPoint = leadPoint_0.LiPointOnShape;
                }
                else
                {
                    if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape, curveTool_0))
                    {
                        num2 = LineHelper.LineAngle(leadPoint_0.LiPointOnShape, curveTool_0.CurveParam.CenterPoint);
                    }
                    double double_14 = (!bool_0) ? (num2 + 90.0 - leadPoint_0.LeadInAngle) : (num2 - 90.0 - leadPoint_0.LeadInAngle);
                    leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiPointOnShape, leadPoint_0.LeadInLength, double_14, bool0: true);
                }
                return;
            }
            leadPoint_0.IsLeadInAsArcSelected = true;
            if (!isModified)
            {
                double_2 = 3.0 * num;
                double_ = (double_2 * 2.0 * 3.14 / 5.0) + MExtraOffsetDistance;
            }
            if (double_ != 0.0 && double_2 != 0.0)
            {
                num2 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_0.LiPointOnShape);
                IDrawObject originalSideObject2 = GetOriginalSideObject(curveTool_0);
                double double_15 = -1.0;
                if (originalSideObject2 == curveTool_0)
                {
                    double_15 = BevelShapeHelper.Smethod10(originalSideObject2, leadPoint_0.Type);
                }
                if (originalSideObject2.ObjectType == CommonEnums.EShape.Curve)
                {
                    if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape, (CurveTool)originalSideObject2, double_15))
                    {
                        num2 = LineHelper.LineAngle(leadPoint_0.LiPointOnShape, curveTool_0.CurveParam.CenterPoint);
                    }
                }
                else if (originalSideObject2.ObjectType == CommonEnums.EShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape, originalSideObject2 as ArcTool, double_15))
                {
                    num2 = LineHelper.LineAngle(leadPoint_0.LiPointOnShape, curveTool_0.CurveParam.CenterPoint);
                }
                double num7 = double_ / (Math.PI * 2.0 * double_2) * 360.0;
                UnitPoint unitPoint4 = HitUtil.LineEndpoint(leadPoint_0.LiPointOnShape, ConversionHelper.DegressToRadians(num2), double_2, bool0: false);
                double num8 = num2 - num7 + 180.0;
                if (leadPoint_0.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CCW)
                {
                    num8 = num2 + num7 - 180.0;
                }
                leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint4, double_2, num8, bool0: true);
                leadPoint_0.LeadInArcCenterPoint = unitPoint4;
                leadPoint_0.LeadInLength = double_;
                leadPoint_0.LeadInRadius = double_2;
                leadPoint_0.LeadInAngle = num8;
            }
            else
            {
                leadPoint_0.LeadInPoint = leadPoint_0.LiPointOnShape;
                leadPoint_0.LeadInArcCenterPoint = leadPoint_0.LiPointOnShape;
            }
        }

        private void PlaceArcLeadOutOnCurve(CurveTool curveTool_0, LeadPoint leadPoint_0, bool bool_0, Configuration configuration_0)
        {
            double double_ = leadPoint_0.LeadOutLength;
            double double_2 = leadPoint_0.LeadOutRadius;
            double double_3 = leadPoint_0.LeadOutLength;
            if (configuration_0.IsLaserMachine)
            {
                LeadStrategyHelper.ResetValues(ref double_, ref double_2, ref double_3);
                LeadStrategyHelper.ResetLeadOut(leadPoint_0);
            }
            bool useManualLeadInLeadOutSettings = configuration_0.UseManualLeadInLeadOutSettings;
            double num = LeadFormulas.Smethod1(configuration_0, leadPoint_0.IsOuterLead);
            double num2 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_0.LoPointOnShape);
            CloseShapeTool? originalSideCloseShape = OriginalSideCloseShape;
            if (bool_0)
            {
                if (useManualLeadInLeadOutSettings)
                {
                    if (leadPoint_0.IsLeadOutAsArcSelected)
                    {
                        if (leadPoint_0.LeadOutLength == 0.0 && leadPoint_0.LeadOutRadius == 0.0)
                        {
                            leadPoint_0.LeadOutPoint = leadPoint_0.LoPointOnShape;
                            leadPoint_0.LeadOutArcCenterPoint = leadPoint_0.LoPointOnShape;
                            return;
                        }
                        double num3 = leadPoint_0.LeadOutLength / (Math.PI * 2.0 * leadPoint_0.LeadOutRadius) * 360.0;
                        if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape, curveTool_0))
                        {
                            num2 = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, curveTool_0.CurveParam.CenterPoint);
                        }
                        UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint_0.LoPointOnShape, (!bool_0) ? ConversionHelper.DegressToRadians(num2) : ConversionHelper.DegressToRadians(num2 + 180.0), leadPoint_0.LeadOutRadius, bool0: false);
                        double double_4 = (!bool_0) ? (num2 + num3 + 180.0) : (num2 + num3);
                        leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint, leadPoint_0.LeadOutRadius, double_4, bool0: true);
                        leadPoint_0.LeadOutArcCenterPoint = unitPoint;
                    }
                    else if (leadPoint_0.LeadOutLength == 0.0)
                    {
                        leadPoint_0.LeadOutPoint = leadPoint_0.LoPointOnShape;
                        leadPoint_0.LeadOutArcCenterPoint = leadPoint_0.LoPointOnShape;
                    }
                    else
                    {
                        if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape, curveTool_0))
                        {
                            num2 = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, curveTool_0.CurveParam.CenterPoint);
                        }
                        double double_5 = (!bool_0) ? (num2 - 90.0 + leadPoint_0.LeadOutAngle) : (num2 + 90.0 + leadPoint_0.LeadOutAngle);
                        leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_0.LoPointOnShape, leadPoint_0.LeadOutLength, double_5, bool0: true);
                    }
                    return;
                }
                leadPoint_0.IsLeadOutAsArcSelected = true;
                if (leadPoint_0.Type != BevelCuttingType.Side)
                {
                    double_ = 0.0;
                    double_2 = 0.0;
                }
                if (double_ != 0.0 && double_2 != 0.0)
                {
                    num2 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_0.LoPointOnShape);
                    IDrawObject originalSideObject = GetOriginalSideObject(curveTool_0);
                    double double_6 = -1.0;
                    if (originalSideObject == curveTool_0)
                    {
                        double_6 = BevelShapeHelper.Smethod10(originalSideObject, leadPoint_0.Type);
                    }
                    if (originalSideObject.ObjectType == CommonEnums.EShape.Curve)
                    {
                        if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape, (CurveTool)originalSideObject, double_6))
                        {
                            num2 = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, curveTool_0.CurveParam.CenterPoint);
                        }
                    }
                    else if (originalSideObject.ObjectType == CommonEnums.EShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape, originalSideObject as ArcTool, double_6))
                    {
                        num2 = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, curveTool_0.CurveParam.CenterPoint);
                    }
                    double num4 = double_ / (Math.PI * 2.0 * double_2) * 360.0;
                    UnitPoint unitPoint2 = HitUtil.LineEndpoint(leadPoint_0.LiloPointOnShape, ConversionHelper.DegressToRadians(num2 + 180.0), double_2, bool0: false);
                    double double_7 = num2 + num4;
                    leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint2, double_2, double_7, bool0: true);
                    leadPoint_0.LeadOutArcCenterPoint = unitPoint2;
                }
                else
                {
                    leadPoint_0.LeadOutPoint = leadPoint_0.LoPointOnShape;
                    leadPoint_0.LeadOutArcCenterPoint = leadPoint_0.LoPointOnShape;
                }
                return;
            }
            if (useManualLeadInLeadOutSettings)
            {
                if (leadPoint_0.IsLeadOutAsArcSelected)
                {
                    if (leadPoint_0.LeadOutLength == 0.0 && leadPoint_0.LeadOutRadius == 0.0)
                    {
                        leadPoint_0.LeadOutPoint = leadPoint_0.LoPointOnShape;
                        leadPoint_0.LeadOutArcCenterPoint = leadPoint_0.LoPointOnShape;
                        return;
                    }
                    double num5 = leadPoint_0.LeadOutLength / (Math.PI * 2.0 * leadPoint_0.LeadOutRadius) * 360.0;
                    if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape, curveTool_0))
                    {
                        num2 = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, curveTool_0.CurveParam.CenterPoint);
                    }
                    UnitPoint unitPoint3 = HitUtil.LineEndpoint(leadPoint_0.LoPointOnShape, (!bool_0) ? ConversionHelper.DegressToRadians(num2) : ConversionHelper.DegressToRadians(num2 + 180.0), leadPoint_0.LeadOutRadius, bool0: false);
                    double double_8 = (!bool_0) ? (num2 + num5 + 180.0) : (num2 + num5);
                    leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint3, leadPoint_0.LeadOutRadius, double_8, bool0: true);
                    leadPoint_0.LeadOutArcCenterPoint = unitPoint3;
                }
                else if (leadPoint_0.LeadOutLength == 0.0)
                {
                    leadPoint_0.LeadOutPoint = leadPoint_0.LoPointOnShape;
                    leadPoint_0.LeadOutArcCenterPoint = leadPoint_0.LoPointOnShape;
                }
                else
                {
                    if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape, curveTool_0))
                    {
                        num2 = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, curveTool_0.CurveParam.CenterPoint);
                    }
                    double double_9 = (!bool_0) ? (num2 - 90.0 + leadPoint_0.LeadOutAngle) : (num2 + 90.0 + leadPoint_0.LeadOutAngle);
                    leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_0.LoPointOnShape, leadPoint_0.LeadOutLength, double_9, bool0: true);
                }
                return;
            }
            leadPoint_0.IsLeadOutAsArcSelected = true;
            double_2 = 3.0 * num;
            double_ = (1.5 * num) + MExtraOffsetDistance;
            if (double_ != 0.0 && double_2 != 0.0)
            {
                num2 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_0.LoPointOnShape);
                IDrawObject originalSideObject2 = GetOriginalSideObject(curveTool_0);
                double double_10 = -1.0;
                if (originalSideObject2 == curveTool_0)
                {
                    double_10 = BevelShapeHelper.Smethod10(originalSideObject2, leadPoint_0.Type);
                }
                if (originalSideObject2.ObjectType == CommonEnums.EShape.Curve)
                {
                    if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape, (CurveTool)originalSideObject2, double_10))
                    {
                        num2 = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, curveTool_0.CurveParam.CenterPoint);
                    }
                }
                else if (originalSideObject2.ObjectType == CommonEnums.EShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape, originalSideObject2 as ArcTool, double_10))
                {
                    num2 = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, curveTool_0.CurveParam.CenterPoint);
                }
                double num6 = double_ / (Math.PI * 2.0 * double_2) * 360.0;
                UnitPoint unitPoint4 = HitUtil.LineEndpoint(leadPoint_0.LoPointOnShape, ConversionHelper.DegressToRadians(num2), double_2, bool0: false);
                double num7 = num2 + num6 + 180.0;
                leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint4, double_2, num7, bool0: true);
                leadPoint_0.LeadOutArcCenterPoint = unitPoint4;
                leadPoint_0.LeadOutLength = double_;
                leadPoint_0.LeadOutRadius = double_2;
                leadPoint_0.LeadOutAngle = num7;
            }
            else
            {
                leadPoint_0.LeadOutPoint = leadPoint_0.LoPointOnShape;
                leadPoint_0.LeadOutArcCenterPoint = leadPoint_0.LoPointOnShape;
            }
        }

        private void RestoreArcLeadOutOnCurve(CurveTool curveTool_0, LeadPoint leadPoint_0, bool bool_0, Configuration configuration_0)
        {
            double double_ = leadPoint_0.LeadOutLength;
            double double_2 = leadPoint_0.LeadOutRadius;
            double double_3 = leadPoint_0.LeadOutAngle;
            double double_4 = leadPoint_0.LeadOutLength;
            if (configuration_0.IsLaserMachine)
            {
                LeadStrategyHelper.ResetValues(ref double_, ref double_2, ref double_4);
                LeadStrategyHelper.ResetLeadOut(leadPoint_0);
            }
            double double_5 = 0.0;
            double double_6 = 0.0;
            double double_7 = 0.0;
            double double_8 = 0.0;
            if (leadPoint_0.IsModified)
            {
                LeadStrategyHelper.GetLeadInOutObjectValuesFromOldLeadPoint(leadPoint_0, leadPoint_0.DrawObjects, ref double_5, ref double_6, ref double_7, ref double_8, ref double_2, ref double_, ref double_4, ref double_3);
            }
            bool useManualLeadInLeadOutSettings = configuration_0.UseManualLeadInLeadOutSettings;
            double num = LeadFormulas.Smethod1(configuration_0, leadPoint_0.IsOuterLead);
            double num2 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_0.LoPointOnShape);
            CloseShapeTool? originalSideCloseShape = OriginalSideCloseShape;
            if (bool_0)
            {
                if (useManualLeadInLeadOutSettings)
                {
                    if (leadPoint_0.IsLeadOutAsArcSelected)
                    {
                        if (leadPoint_0.LeadOutLength == 0.0 && leadPoint_0.LeadOutRadius == 0.0)
                        {
                            leadPoint_0.LeadOutPoint = leadPoint_0.LoPointOnShape;
                            leadPoint_0.LeadOutArcCenterPoint = leadPoint_0.LoPointOnShape;
                            return;
                        }
                        double num3 = leadPoint_0.LeadOutLength / (Math.PI * 2.0 * leadPoint_0.LeadOutRadius) * 360.0;
                        if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape, curveTool_0))
                        {
                            num2 = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, curveTool_0.CurveParam.CenterPoint);
                        }
                        UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint_0.LoPointOnShape, (!bool_0) ? ConversionHelper.DegressToRadians(num2) : ConversionHelper.DegressToRadians(num2 + 180.0), leadPoint_0.LeadOutRadius, bool0: false);
                        double double_9 = (!bool_0) ? (num2 + num3 + 180.0) : (num2 + num3);
                        leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint, leadPoint_0.LeadOutRadius, double_9, bool0: true);
                        leadPoint_0.LeadOutArcCenterPoint = unitPoint;
                    }
                    else if (leadPoint_0.LeadOutLength == 0.0)
                    {
                        leadPoint_0.LeadOutPoint = leadPoint_0.LoPointOnShape;
                        leadPoint_0.LeadOutArcCenterPoint = leadPoint_0.LoPointOnShape;
                    }
                    else
                    {
                        if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape, curveTool_0))
                        {
                            num2 = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, curveTool_0.CurveParam.CenterPoint);
                        }
                        double double_10 = (!bool_0) ? (num2 - 90.0 + leadPoint_0.LeadOutAngle) : (num2 + 90.0 + leadPoint_0.LeadOutAngle);
                        leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_0.LoPointOnShape, leadPoint_0.LeadOutLength, double_10, bool0: true);
                    }
                    return;
                }
                leadPoint_0.IsLeadOutAsArcSelected = true;
                if (leadPoint_0.Type != BevelCuttingType.Side)
                {
                    double_ = 0.0;
                    double_2 = 0.0;
                }
                if (double_ != 0.0 && double_2 != 0.0)
                {
                    num2 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_0.LoPointOnShape);
                    IDrawObject originalSideObject = GetOriginalSideObject(curveTool_0);
                    double double_11 = -1.0;
                    if (originalSideObject == curveTool_0)
                    {
                        double_11 = BevelShapeHelper.Smethod10(originalSideObject, leadPoint_0.Type);
                    }
                    if (originalSideObject.ObjectType == CommonEnums.EShape.Curve)
                    {
                        if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape, (CurveTool)originalSideObject, double_11))
                        {
                            num2 = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, curveTool_0.CurveParam.CenterPoint);
                        }
                    }
                    else if (originalSideObject.ObjectType == CommonEnums.EShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape, originalSideObject as ArcTool, double_11))
                    {
                        num2 = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, curveTool_0.CurveParam.CenterPoint);
                    }
                    double num4 = double_ / (Math.PI * 2.0 * double_2) * 360.0;
                    UnitPoint unitPoint2 = HitUtil.LineEndpoint(leadPoint_0.LiloPointOnShape, ConversionHelper.DegressToRadians(num2 + 180.0), double_2, bool0: false);
                    double double_12 = num2 + num4;
                    leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint2, double_2, double_12, bool0: true);
                    leadPoint_0.LeadOutArcCenterPoint = unitPoint2;
                }
                else
                {
                    leadPoint_0.LeadOutPoint = leadPoint_0.LoPointOnShape;
                    leadPoint_0.LeadOutArcCenterPoint = leadPoint_0.LoPointOnShape;
                }
                return;
            }
            if (useManualLeadInLeadOutSettings)
            {
                if (leadPoint_0.IsLeadOutAsArcSelected)
                {
                    if (leadPoint_0.LeadOutLength == 0.0 && leadPoint_0.LeadOutRadius == 0.0)
                    {
                        leadPoint_0.LeadOutPoint = leadPoint_0.LoPointOnShape;
                        leadPoint_0.LeadOutArcCenterPoint = leadPoint_0.LoPointOnShape;
                        return;
                    }
                    double num5 = leadPoint_0.LeadOutLength / (Math.PI * 2.0 * leadPoint_0.LeadOutRadius) * 360.0;
                    if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape, curveTool_0))
                    {
                        num2 = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, curveTool_0.CurveParam.CenterPoint);
                    }
                    UnitPoint unitPoint3 = HitUtil.LineEndpoint(leadPoint_0.LoPointOnShape, (!bool_0) ? ConversionHelper.DegressToRadians(num2) : ConversionHelper.DegressToRadians(num2 + 180.0), leadPoint_0.LeadOutRadius, bool0: false);
                    double double_13 = (!bool_0) ? (num2 + num5 + 180.0) : (num2 + num5);
                    leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint3, leadPoint_0.LeadOutRadius, double_13, bool0: true);
                    leadPoint_0.LeadOutArcCenterPoint = unitPoint3;
                }
                else if (leadPoint_0.LeadOutLength == 0.0)
                {
                    leadPoint_0.LeadOutPoint = leadPoint_0.LoPointOnShape;
                    leadPoint_0.LeadOutArcCenterPoint = leadPoint_0.LoPointOnShape;
                }
                else
                {
                    if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape, curveTool_0))
                    {
                        num2 = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, curveTool_0.CurveParam.CenterPoint);
                    }
                    double double_14 = (!bool_0) ? (num2 - 90.0 + leadPoint_0.LeadOutAngle) : (num2 + 90.0 + leadPoint_0.LeadOutAngle);
                    leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_0.LoPointOnShape, leadPoint_0.LeadOutLength, double_14, bool0: true);
                }
                return;
            }
            leadPoint_0.IsLeadOutAsArcSelected = true;
            if (!IsModified)
            {
                double_2 = 3.0 * num;
                double_ = (1.5 * num) + MExtraOffsetDistance;
            }
            if (double_ != 0.0 && double_2 != 0.0)
            {
                num2 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_0.LoPointOnShape);
                IDrawObject originalSideObject2 = GetOriginalSideObject(curveTool_0);
                double double_15 = -1.0;
                if (originalSideObject2 == curveTool_0)
                {
                    double_15 = BevelShapeHelper.Smethod10(originalSideObject2, leadPoint_0.Type);
                }
                if (originalSideObject2.ObjectType == CommonEnums.EShape.Curve)
                {
                    if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape, (CurveTool)originalSideObject2, double_15))
                    {
                        num2 = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, curveTool_0.CurveParam.CenterPoint);
                    }
                }
                else if (originalSideObject2.ObjectType == CommonEnums.EShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape, originalSideObject2 as ArcTool, double_15))
                {
                    num2 = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, curveTool_0.CurveParam.CenterPoint);
                }
                double num6 = double_ / (Math.PI * 2.0 * double_2) * 360.0;
                UnitPoint unitPoint4 = HitUtil.LineEndpoint(leadPoint_0.LoPointOnShape, ConversionHelper.DegressToRadians(num2), double_2, bool0: false);
                double num7 = num2 + num6 + 180.0;
                if (leadPoint_0.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CCW)
                {
                    num7 = num2 - num6 - 180.0;
                }
                leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint4, double_2, num7, bool0: true);
                leadPoint_0.LeadOutArcCenterPoint = unitPoint4;
                leadPoint_0.LeadOutLength = double_;
                leadPoint_0.LeadOutRadius = double_2;
                leadPoint_0.LeadOutAngle = num7;
            }
            else
            {
                leadPoint_0.LeadOutPoint = leadPoint_0.LoPointOnShape;
                leadPoint_0.LeadOutArcCenterPoint = leadPoint_0.LoPointOnShape;
            }
        }

        private void PlaceLineLeadInOnCurve(CurveTool curveTool_0, LeadPoint leadPoint_0, Configuration configuration_0)
        {
            leadPoint_0.IsLeadInAsArcSelected = false;
            _ = leadPoint_0.LeadInRadius;
            _ = leadPoint_0.LeadInLength;
            double num = LeadFormulas.Smethod1(configuration_0, leadPoint_0.IsOuterLead);
            double leadInRadius = 3.0 * num;
            double leadInLength = (leadInRadius * 2.0 * 3.14 / 5.0) + MExtraOffsetDistance;
            CloseShapeTool? originalSideCloseShape = OriginalSideCloseShape;
            if (leadInLength == 0.0)
            {
                leadPoint_0.LeadInPoint = leadPoint_0.LiPointOnShape;
                leadPoint_0.LeadInArcCenterPoint = leadPoint_0.LiPointOnShape;
                return;
            }
            double num2 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_0.LiPointOnShape);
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
            double double_2 = num2;
            leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiPointOnShape, leadInLength, double_2, bool0: true);
            leadPoint_0.LeadInLength = leadInLength;
            leadPoint_0.LeadInAngle = LineHelper.LineAngle(leadPoint_0.LeadInPoint, leadPoint_0.LiPointOnShape);
        }

        private void RestoreLineLeadInOnCurve(CurveTool curveTool_0, LeadPoint leadPoint_0, Configuration configuration_0)
        {
            leadPoint_0.IsLeadInAsArcSelected = false;
            _ = leadPoint_0.LeadInRadius;
            _ = leadPoint_0.LeadInLength;
            double num = LeadFormulas.Smethod1(configuration_0, leadPoint_0.IsOuterLead);
            double leadInRadius = 3.0 * num;
            double leadInLength = (leadInRadius * 2.0 * 3.14 / 5.0) + MExtraOffsetDistance;
            CloseShapeTool? originalSideCloseShape = OriginalSideCloseShape;
            if (leadPoint_0.IsModified && leadPoint_0.LeadInObject is LineTool)
            {
                leadInLength = ((LineParameter)leadPoint_0.RequireLeadInObject().ShapeParam).Length;
            }
            if (leadInLength == 0.0)
            {
                leadPoint_0.LeadInPoint = leadPoint_0.LiPointOnShape;
                leadPoint_0.LeadInArcCenterPoint = leadPoint_0.LiPointOnShape;
                return;
            }
            double num2 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_0.LiPointOnShape);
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
            double double_2 = num2;
            leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiPointOnShape, leadInLength, double_2, bool0: true);
            leadPoint_0.LeadInLength = leadInLength;
            leadPoint_0.LeadInAngle = LineHelper.LineAngle(leadPoint_0.LeadInPoint, leadPoint_0.LiPointOnShape);
        }

        private void PlaceLineLeadOutOnCurve(CurveTool curveTool_0, LeadPoint leadPoint_0, Configuration configuration_0)
        {
            leadPoint_0.IsLeadOutAsArcSelected = false;
            _ = leadPoint_0.LeadOutRadius;
            _ = leadPoint_0.LeadOutLength;
            double num = LeadFormulas.Smethod1(configuration_0, leadPoint_0.IsOuterLead);
            _ = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_0.LoPointOnShape);
            double leadOutRadius = 3.0 * num;
            double leadOutLength = (1.5 * num) + MExtraOffsetDistance;
            if (configuration_0.IsLaserMachine)
            {
                LeadStrategyHelper.ResetValues(ref leadOutRadius, ref leadOutLength);
                LeadStrategyHelper.ResetLeadOut(leadPoint_0);
            }
            if (leadOutLength == 0.0)
            {
                leadPoint_0.LeadOutPoint = leadPoint_0.LoPointOnShape;
                leadPoint_0.LeadOutArcCenterPoint = leadPoint_0.LoPointOnShape;
                return;
            }
            CloseShapeTool? originalSideCloseShape = OriginalSideCloseShape;
            double num2 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_0.LoPointOnShape);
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
                    num2 = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, curveTool_0.CurveParam.CenterPoint);
                }
            }
            else if (originalSideObject.ObjectType == CommonEnums.EShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape, originalSideObject as ArcTool, double_))
            {
                num2 = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, curveTool_0.CurveParam.CenterPoint);
            }
            double double_2 = num2 - 45.0;
            leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_0.LoPointOnShape, leadOutLength, double_2, bool0: true);
            leadPoint_0.LeadOutLength = leadOutLength;
            leadPoint_0.LeadOutAngle = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, leadPoint_0.LeadOutPoint);
        }

        private void RestoreLineLeadOutOnCurve(CurveTool curveTool_0, LeadPoint leadPoint_0, Configuration configuration_0)
        {
            leadPoint_0.IsLeadOutAsArcSelected = false;
            _ = leadPoint_0.LeadOutRadius;
            _ = leadPoint_0.LeadOutLength;
            double num = LeadFormulas.Smethod1(configuration_0, leadPoint_0.IsOuterLead);
            _ = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_0.LoPointOnShape);
            double leadOutRadius = 3.0 * num;
            double leadOutLength = (1.5 * num) + MExtraOffsetDistance;
            if (leadPoint_0.IsModified && leadPoint_0.LeadOutObject is LineTool)
            {
                leadOutLength = ((LineParameter)leadPoint_0.RequireLeadOutObject().ShapeParam).Length;
            }
            if (configuration_0.IsLaserMachine)
            {
                LeadStrategyHelper.ResetValues(ref leadOutRadius, ref leadOutLength);
                LeadStrategyHelper.ResetLeadOut(leadPoint_0);
            }
            if (leadOutLength == 0.0)
            {
                leadPoint_0.LeadOutPoint = leadPoint_0.LoPointOnShape;
                leadPoint_0.LeadOutArcCenterPoint = leadPoint_0.LoPointOnShape;
                return;
            }
            CloseShapeTool? originalSideCloseShape = OriginalSideCloseShape;
            double num2 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_0.LoPointOnShape);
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
                    num2 = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, curveTool_0.CurveParam.CenterPoint);
                }
            }
            else if (originalSideObject.ObjectType == CommonEnums.EShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape, originalSideObject as ArcTool, double_))
            {
                num2 = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, curveTool_0.CurveParam.CenterPoint);
            }
            double double_2 = num2 - 45.0;
            if (leadPoint_0.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CCW)
            {
                double_2 = num2 + 45.0;
            }
            leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_0.LoPointOnShape, leadOutLength, double_2, bool0: true);
            leadPoint_0.LeadOutLength = leadOutLength;
            leadPoint_0.LeadOutAngle = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, leadPoint_0.LeadOutPoint);
        }

        public IDrawObject GetOriginalSideObject(IDrawObject idrawObject0)
        {
            if (OriginalSideCloseShape == null)
            {
                return idrawObject0;
            }
            IDrawObject? drawObject = OriginalSideCloseShape.CloseShapeParam.DrawingObjects.FirstOrDefault(drawObject2 => drawObject2.Id == idrawObject0.Id);
            return drawObject ?? idrawObject0;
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

        private bool TryPlaceBevelCornerLeads(IDrawObject idrawObject_0, IDrawObject idrawObject_1, LeadPoint leadPoint_0, UnitPoint unitPoint_0, UnitPoint unitPoint_1, Configuration configuration_0, BevelCuttingType bevelCuttingType_0, ref bool bool_1, List<CAMShapeTool> list_0, Func<bool>? func_0)
        {
            MExtraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(idrawObject_0, bevelCuttingType_0);
            leadPoint_0.LiPointOnShape = unitPoint_0;
            if (idrawObject_0 is LineTool line5)
            {
                if (IsNonTransitBevelEdgesCase)
                {
                    PlaceBevelLineLeadInOnLine(idrawObject_0, leadPoint_0, configuration_0);
                }
                else
                {
                    PlaceBevelArcLeadInOnLine(line5, leadPoint_0, configuration_0);
                }
            }
            else
            {
                if (idrawObject_0 is not CurveTool curveTool)
                {
                    throw new NotImplementedException();
                }
                if (IsNonTransitBevelEdgesCase)
                {
                    PlaceBevelLineLeadInOnCurve(curveTool, leadPoint_0, configuration_0);
                }
                else
                {
                    PlaceBevelArcLeadInOnCurve(curveTool, leadPoint_0, configuration_0);
                }
            }
            MExtraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(idrawObject_1, bevelCuttingType_0);
            leadPoint_0.LoPointOnShape = unitPoint_1;
            if (idrawObject_1 is LineTool line6)
            {
                if (IsNonTransitBevelEdgesCase)
                {
                    PlaceBevelLineLeadOutOnLine(idrawObject_1, leadPoint_0, configuration_0);
                }
                else
                {
                    PlaceBevelArcLeadOutOnLine(line6, leadPoint_0, configuration_0);
                }
            }
            else
            {
                if (idrawObject_1 is not CurveTool curveTool2)
                {
                    throw new NotImplementedException();
                }
                if (IsNonTransitBevelEdgesCase)
                {
                    PlaceBevelLineLeadOutOnCurve(curveTool2, leadPoint_0, configuration_0);
                }
                else
                {
                    PlaceBevelArcLeadOutOnCurve(curveTool2, leadPoint_0, configuration_0);
                }
            }
            if (bool_1 && LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_0, list_0) && func_0 != null)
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
            UpdatePiercingHole(leadPoint_0, configuration_0);
            return true;
        }

        private bool TryPlaceBevelCornerLeadsKeepingEdits(IDrawObject idrawObject_0, IDrawObject idrawObject_1, LeadPoint leadPoint_0, UnitPoint unitPoint_0, UnitPoint unitPoint_1, bool bool_0, Configuration configuration_0, BevelCuttingType bevelCuttingType_0, ref bool bool_1, List<CAMShapeTool> list_0, Func<bool>? func_0)
        {
            MExtraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(idrawObject_0, bevelCuttingType_0);
            leadPoint_0.LiPointOnShape = unitPoint_0;
            if (idrawObject_0 is LineTool line7)
            {
                if (IsNonTransitBevelEdgesCase)
                {
                    RestoreBevelLineLeadInOnLine(idrawObject_0, leadPoint_0, configuration_0);
                }
                else
                {
                    PlaceBevelArcLeadInOnLine(line7, leadPoint_0, configuration_0);
                }
            }
            else
            {
                if (idrawObject_0 is not CurveTool curveTool)
                {
                    throw new NotImplementedException();
                }
                if (IsNonTransitBevelEdgesCase)
                {
                    PlaceBevelLineLeadInOnCurve(curveTool, leadPoint_0, configuration_0);
                }
                else
                {
                    PlaceBevelArcLeadInOnCurve(curveTool, leadPoint_0, configuration_0);
                }
            }
            MExtraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(idrawObject_1, bevelCuttingType_0);
            leadPoint_0.LoPointOnShape = unitPoint_1;
            if (idrawObject_1 is LineTool line8)
            {
                if (IsNonTransitBevelEdgesCase)
                {
                    PlaceBevelLineLeadOutOnLine(idrawObject_1, leadPoint_0, configuration_0);
                }
                else
                {
                    PlaceBevelArcLeadOutOnLine(line8, leadPoint_0, configuration_0);
                }
            }
            else
            {
                if (idrawObject_1 is not CurveTool curveTool2)
                {
                    throw new NotImplementedException();
                }
                if (IsNonTransitBevelEdgesCase)
                {
                    PlaceBevelLineLeadOutOnCurve(curveTool2, leadPoint_0, configuration_0);
                }
                else
                {
                    PlaceBevelArcLeadOutOnCurve(curveTool2, leadPoint_0, configuration_0);
                }
            }
            if (bool_1 && LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_0, list_0) && func_0 != null)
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
            UpdatePiercingHole(leadPoint_0, configuration_0);
            return flag;
        }

        private void PlaceBevelArcLeadInOnLine(IDrawObject idrawObject_0, LeadPoint leadPoint_0, Configuration configuration_0)
        {
            _ = ShapeHelper.GetShapeAngle(idrawObject_0);
            _ = leadPoint_0.LeadInLength;
            double num = LeadFormulas.Smethod1(configuration_0, leadPoint_0.IsOuterLead);
            CloseShapeTool? closeShapeTool = ShapeHelper.CloneCloseShapeWithSameId(OriginalDrawObject as CloseShapeTool);
            IDrawObject? drawObject = GetPreviousCloseShapeLastObject();
            double num2;
            LineTool? lineTool = null;
            LineTool? lineTool_ = null;
            if (idrawObject_0.ObjectType == CommonEnums.EShape.Line)
            {
                lineTool = idrawObject_0 as LineTool;
            }
            else if (idrawObject_0.ObjectType == CommonEnums.EShape.Curve)
            {
                lineTool = ShapeHelper.GetLineSegmentFragmentFromCurve((CurveTool)idrawObject_0, bool0: true);
            }
            if (drawObject != null)
            {
                if (drawObject.ObjectType == CommonEnums.EShape.Line)
                {
                    lineTool_ = drawObject as LineTool;
                }
                else if (drawObject.ObjectType == CommonEnums.EShape.Curve)
                {
                    lineTool_ = ShapeHelper.GetLineSegmentFragmentFromCurve((CurveTool)drawObject, bool0: false);
                }
            }
            num2 = LineHelper.GetAngleBetweenLines(lineTool, lineTool_);
            double num3 = leadPoint_0.LeadCuttingDirection.ManualCuttingDirection != CommonEnums.ERotationDirection.CCW
                ? (num2 == -1.0 || num2.EqualsInPrecision4(0.0)) ? ((lineTool ?? throw new UnreachableException("lineTool has no value.")).LineParam.Angle + 90.0) : ((lineTool ?? throw new UnreachableException("lineTool has no value.")).LineParam.Angle + (num2 / 2.0))
                : (num2 == -1.0 || num2.EqualsInPrecision4(0.0)) ? ((lineTool ?? throw new UnreachableException("lineTool has no value.")).LineParam.Angle - 90.0) : ((lineTool ?? throw new UnreachableException("lineTool has no value.")).LineParam.Angle - (num2 / 2.0));
            leadPoint_0.IsLeadInAsArcSelected = false;
            double leadInLength = (2.0 * num) + MExtraOffsetDistance;
            leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiPointOnShape, leadInLength, num3, bool0: true);
            if (!(closeShapeTool ?? throw new UnreachableException("closeShapeTool has no value.")).IsLeadPointValid(leadPoint_0.LeadInPoint, leadPoint_0.IsOuterLead))
            {
                num3 += 180.0;
                leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiPointOnShape, leadInLength, num3, bool0: true);
            }
            leadPoint_0.LeadInLength = leadInLength;
            leadPoint_0.LeadInAngle = LineHelper.LineAngle(leadPoint_0.LeadInPoint, leadPoint_0.LiPointOnShape);
        }

        private void PlaceBevelArcLeadInOnCurve(CurveTool curveTool_0, LeadPoint leadPoint_0, Configuration configuration_0)
        {
            _ = leadPoint_0.LeadInLength;
            _ = leadPoint_0.LeadInRadius;
            double leadInLength2 = leadPoint_0.LeadInLength;
            double num = LeadFormulas.Smethod1(configuration_0, leadPoint_0.IsOuterLead);
            CloseShapeTool? closeShapeTool = ShapeHelper.CloneCloseShapeWithSameId(OriginalDrawObject as CloseShapeTool);
            IDrawObject? drawObject = GetPreviousCloseShapeLastObject();
            double num2;
            LineTool lineTool;
            LineTool? lineTool_ = null;
            lineTool = ShapeHelper.GetLineSegmentFragmentFromCurve(curveTool_0, bool0: true);
            if (drawObject != null)
            {
                if (drawObject.ObjectType == CommonEnums.EShape.Line)
                {
                    lineTool_ = drawObject as LineTool;
                }
                else if (drawObject.ObjectType == CommonEnums.EShape.Curve)
                {
                    lineTool_ = ShapeHelper.GetLineSegmentFragmentFromCurve((CurveTool)drawObject, bool0: false);
                }
            }
            num2 = LineHelper.GetAngleBetweenLines(lineTool, lineTool_);
            double num3;
            num3 = (num2 == -1.0 || num2.EqualsInPrecision4(0.0)) ? (lineTool.LineParam.Angle + 90.0) : (lineTool.LineParam.Angle + (num2 / 2.0));
            UnitPoint startPoint = curveTool_0.CurveParam.StartPoint;
            _ = LeadHelper.MaterialThickness;
            leadPoint_0.LiPointOnShape = startPoint;
            double leadInRadius = 3.0 * num;
            double leadInLength = (leadInRadius * 2.0 * 3.14 / 5.0) + MExtraOffsetDistance;
            double num4 = curveTool_0.CurveParam.Radius * 2.0;
            if (num4.LessOrEqualsInPrecision4(25.0 * CommonConstants.MMScan))
            {
                leadInRadius = num4 / 4.0;
                leadInLength = (0.79 * num4) + MExtraOffsetDistance;
                leadPoint_0.LeadInRadius = leadInRadius;
                leadPoint_0.LeadInLength = leadInLength;
            }
            if (leadInLength != 0.0 && leadInRadius != 0.0)
            {
                leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiPointOnShape, leadInLength, num3, bool0: true);
                if (!(closeShapeTool ?? throw new UnreachableException("closeShapeTool has no value.")).IsLeadPointValid(leadPoint_0.LeadInPoint, leadPoint_0.IsOuterLead))
                {
                    num3 += 180.0;
                    leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiPointOnShape, leadInLength, num3, bool0: true);
                }
                leadPoint_0.LeadInLength = leadInLength2;
                leadPoint_0.LeadInAngle = LineHelper.LineAngle(leadPoint_0.LeadInPoint, leadPoint_0.LiPointOnShape);
            }
            else
            {
                leadPoint_0.LeadInPoint = leadPoint_0.LiPointOnShape;
                leadPoint_0.LeadInArcCenterPoint = leadPoint_0.LiPointOnShape;
            }
        }

        private void PlaceBevelArcLeadOutOnLine(IDrawObject idrawObject_0, LeadPoint leadPoint_0, Configuration configuration_0)
        {
            _ = ShapeHelper.GetShapeAngle(idrawObject_0);
            double double_ = CommonConstants.MMScan;
            double double_2 = CommonConstants.MMScan;
            double double_3 = CommonConstants.MMScan;
            if (configuration_0.IsLaserMachine)
            {
                LeadStrategyHelper.ResetValues(ref double_, ref double_2, ref double_3);
                LeadStrategyHelper.ResetLeadOut(leadPoint_0);
            }
            _ = ShapeHelper.CloneCloseShapeWithSameId(OriginalDrawObject as CloseShapeTool);
            IDrawObject? drawObject = GetNextCloseShapeFirstObject();
            double num;
            LineTool? lineTool_ = null;
            LineTool? lineTool = null;
            if (idrawObject_0.ObjectType == CommonEnums.EShape.Line)
            {
                lineTool_ = idrawObject_0 as LineTool;
            }
            else if (idrawObject_0.ObjectType == CommonEnums.EShape.Curve)
            {
                lineTool_ = ShapeHelper.GetLineSegmentFragmentFromCurve((CurveTool)idrawObject_0, bool0: false);
            }
            if (drawObject != null)
            {
                if (drawObject.ObjectType == CommonEnums.EShape.Line)
                {
                    lineTool = drawObject as LineTool;
                }
                else if (drawObject.ObjectType == CommonEnums.EShape.Curve)
                {
                    lineTool = ShapeHelper.GetLineSegmentFragmentFromCurve((CurveTool)drawObject, bool0: true);
                }
            }
            num = LineHelper.GetAngleBetweenLines(lineTool_, lineTool);
            double num2;
            num2 = (num == -1.0 || num.EqualsInPrecision4(0.0)) ? ((lineTool ?? throw new UnreachableException("lineTool has no value.")).LineParam.Angle + 45.0) : ((lineTool ?? throw new UnreachableException("lineTool has no value.")).LineParam.Angle + (num / 2.0));
            leadPoint_0.IsLeadOutAsArcSelected = false;
            leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_0.LoPointOnShape, double_3, num2, bool0: true);
            leadPoint_0.LeadOutLength = double_3;
            leadPoint_0.LeadOutAngle = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, leadPoint_0.LeadOutPoint);
        }

        private void PlaceBevelArcLeadOutOnCurve(CurveTool curveTool_0, LeadPoint leadPoint_0, Configuration configuration_0)
        {
            double double_ = CommonConstants.MMScan;
            double double_2 = CommonConstants.MMScan;
            double double_3 = CommonConstants.MMScan;
            if (configuration_0.IsLaserMachine)
            {
                LeadStrategyHelper.ResetValues(ref double_, ref double_2, ref double_3);
                LeadStrategyHelper.ResetLeadOut(leadPoint_0);
            }
            leadPoint_0.IsLeadOutAsArcSelected = false;
            CloseShapeTool? closeShapeTool = ShapeHelper.CloneCloseShapeWithSameId(OriginalDrawObject as CloseShapeTool);
            IDrawObject? drawObject = GetNextCloseShapeFirstObject();
            double num;
            LineTool lineTool;
            LineTool? lineTool2 = null;
            lineTool = ShapeHelper.GetLineSegmentFragmentFromCurve(curveTool_0, bool0: false);
            if (drawObject != null)
            {
                if (drawObject.ObjectType == CommonEnums.EShape.Line)
                {
                    lineTool2 = drawObject as LineTool;
                }
                else if (drawObject.ObjectType == CommonEnums.EShape.Curve)
                {
                    lineTool2 = ShapeHelper.GetLineSegmentFragmentFromCurve((CurveTool)drawObject, bool0: true);
                }
            }
            num = LineHelper.GetAngleBetweenLines(lineTool, lineTool2);
            double num2;
            num2 = (num == -1.0 || num.EqualsInPrecision4(0.0)) ? ((lineTool2 ?? throw new UnreachableException("lineTool2 has no value.")).LineParam.Angle + 45.0) : ((lineTool2 ?? throw new UnreachableException("lineTool2 has no value.")).LineParam.Angle + (num / 2.0));
            UnitPoint endPoint = curveTool_0.CurveParam.EndPoint;
            leadPoint_0.LoPointOnShape = endPoint;
            if (double_ != 0.0 && double_2 != 0.0)
            {
                if (curveTool_0.CurveParam.Direction == CommonEnums.EArc3PDirection.kCW)
                {
                    num2 += 180.0;
                }
                leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_0.LoPointOnShape, double_, num2, bool0: true);
                if (!(closeShapeTool ?? throw new UnreachableException("closeShapeTool has no value.")).IsLeadPointValid(leadPoint_0.LeadOutPoint, leadPoint_0.IsOuterLead))
                {
                    num2 += 180.0;
                    leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_0.LoPointOnShape, double_, num2, bool0: true);
                }
                leadPoint_0.LeadOutLength = double_3;
                leadPoint_0.LeadOutAngle = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, leadPoint_0.LeadOutPoint);
            }
            else
            {
                leadPoint_0.LeadOutPoint = leadPoint_0.LoPointOnShape;
                leadPoint_0.LeadOutArcCenterPoint = leadPoint_0.LoPointOnShape;
            }
        }

        private static void PlaceBevelLineLeadInOnLine(IDrawObject idrawObject_0, LeadPoint leadPoint_0, Configuration configuration_0)
        {
            double shapeAngle = ShapeHelper.GetShapeAngle(idrawObject_0);
            double num = LeadFormulas.Smethod1(configuration_0, leadPoint_0.IsOuterLead);
            leadPoint_0.IsLeadInAsArcSelected = false;
            _ = leadPoint_0.LeadInRadius;
            double leadInLength = leadPoint_0.LeadInLength;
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

        private static void RestoreBevelLineLeadInOnLine(IDrawObject idrawObject_0, LeadPoint leadPoint_0, Configuration configuration_0)
        {
            double shapeAngle = ShapeHelper.GetShapeAngle(idrawObject_0);
            double num = LeadFormulas.Smethod1(configuration_0, leadPoint_0.IsOuterLead);
            leadPoint_0.IsLeadInAsArcSelected = false;
            _ = leadPoint_0.LeadInRadius;
            double leadInLength = leadPoint_0.LeadInLength;
            if (leadInLength == 0.0)
            {
                leadPoint_0.LeadInPoint = leadPoint_0.LiPointOnShape;
                leadPoint_0.LeadInArcCenterPoint = leadPoint_0.LiPointOnShape;
                return;
            }
            double leadInRadius = 3.0 * num;
            leadInLength = (leadInRadius * 2.0 * 3.14 / 5.0) + MExtraOffsetDistance;
            double double_ = shapeAngle + 90.0;
            if (leadPoint_0.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CW)
            {
                double_ = shapeAngle - 90.0;
            }
            leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiPointOnShape, leadInLength, double_, bool0: true);
            leadPoint_0.LeadInLength = leadInLength;
            leadPoint_0.LeadInAngle = LineHelper.LineAngle(leadPoint_0.LeadInPoint, leadPoint_0.LiloPointOnShape);
        }

        private void PlaceBevelLineLeadInOnCurve(CurveTool curveTool_0, LeadPoint leadPoint_0, Configuration configuration_0)
        {
            leadPoint_0.IsLeadInAsArcSelected = false;
            _ = leadPoint_0.LeadInRadius;
            _ = leadPoint_0.LeadInLength;
            double num = LeadFormulas.Smethod1(configuration_0, leadPoint_0.IsOuterLead);
            double num2 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_0.LiPointOnShape);
            double leadInRadius = 3.0 * num;
            double leadInLength = (leadInRadius * 2.0 * 3.14 / 5.0) + MExtraOffsetDistance;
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
            double num3 = curveTool_0.CurveParam.Radius * 2.0;
            if (num3.LessOrEqualsInPrecision4(25.0 * CommonConstants.MMScan))
            {
                _ = num3 / 4.0;
                leadInLength = leadPoint_0.LeadInLength = 0.79 * num3;
            }
            double double_2 = num2 + 180.0;
            leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiPointOnShape, leadInLength, double_2, bool0: true);
            leadPoint_0.LeadInLength = leadInLength;
            leadPoint_0.LeadInAngle = LineHelper.LineAngle(leadPoint_0.LeadInPoint, leadPoint_0.LiPointOnShape);
        }

        private static void PlaceBevelLineLeadOutOnLine(IDrawObject idrawObject_0, LeadPoint leadPoint_0, Configuration configuration_0)
        {
            double shapeAngle = ShapeHelper.GetShapeAngle(idrawObject_0);
            leadPoint_0.IsLeadOutAsArcSelected = false;
            double double_ = leadPoint_0.LeadOutLength;
            double double_2 = leadPoint_0.LeadOutRadius;
            _ = leadPoint_0.LeadOutLength;
            double leadOutLength = CommonConstants.MMScan;
            if (configuration_0.IsLaserMachine)
            {
                LeadStrategyHelper.ResetValues(ref double_, ref double_2, ref leadOutLength);
                LeadStrategyHelper.ResetLeadOut(leadPoint_0);
            }
            if (leadOutLength == 0.0)
            {
                leadPoint_0.LeadOutPoint = leadPoint_0.LoPointOnShape;
                leadPoint_0.LeadOutArcCenterPoint = leadPoint_0.LoPointOnShape;
                return;
            }
            double double_3 = shapeAngle + 45.0;
            leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_0.LoPointOnShape, leadOutLength, double_3, bool0: true);
            leadPoint_0.LeadOutLength = leadOutLength;
            leadPoint_0.LeadOutAngle = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, leadPoint_0.LeadOutPoint);
        }

        private void PlaceBevelLineLeadOutOnCurve(CurveTool curveTool_0, LeadPoint leadPoint_0, Configuration configuration_0)
        {
            leadPoint_0.IsLeadOutAsArcSelected = false;
            double double_ = leadPoint_0.LeadOutLength;
            double double_2 = leadPoint_0.LeadOutRadius;
            _ = leadPoint_0.LeadOutLength;
            _ = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_0.LoPointOnShape);
            double leadOutLength = CommonConstants.MMScan;
            if (configuration_0.IsLaserMachine)
            {
                LeadStrategyHelper.ResetValues(ref double_, ref double_2, ref leadOutLength);
                LeadStrategyHelper.ResetLeadOut(leadPoint_0);
            }
            if (leadOutLength == 0.0)
            {
                leadPoint_0.LeadOutPoint = leadPoint_0.LoPointOnShape;
                leadPoint_0.LeadOutArcCenterPoint = leadPoint_0.LoPointOnShape;
                return;
            }
            CloseShapeTool? originalSideCloseShape = OriginalSideCloseShape;
            double num = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_0.LoPointOnShape);
            IDrawObject originalSideObject = GetOriginalSideObject(curveTool_0);
            double double_3 = -1.0;
            if (originalSideObject == curveTool_0)
            {
                double_3 = BevelShapeHelper.Smethod10(originalSideObject, leadPoint_0.Type);
            }
            if (originalSideObject.ObjectType == CommonEnums.EShape.Curve)
            {
                if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape, (CurveTool)originalSideObject, double_3))
                {
                    num = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, curveTool_0.CurveParam.CenterPoint);
                }
            }
            else if (originalSideObject.ObjectType == CommonEnums.EShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape, originalSideObject as ArcTool, double_3))
            {
                num = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, curveTool_0.CurveParam.CenterPoint);
            }
            double double_4 = num + 180.0 - 45.0;
            leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_0.LoPointOnShape, leadOutLength, double_4, bool0: true);
            leadPoint_0.LeadOutLength = leadOutLength;
            leadPoint_0.LeadOutAngle = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, leadPoint_0.LeadOutPoint);
        }

        private IDrawObject? GetPreviousCloseShapeLastObject()
        {
            if (TargetCloseShape == null)
            {
                return null;
            }

            int num = MLastCutCloseShapes.IndexOf(TargetCloseShape);
            if (num == -1)
            {
                num = MLastCutCloseShapes.FindIndex(closeShapeTool_0 => closeShapeTool_0.FamilyId == TargetCloseShape.FamilyId);
                if (num == -1)
                {
                    return null;
                }
            }
            int previousIndex = ShapeHelper.GetPreviousIndex(num, MLastCutCloseShapes.Count);
            if (previousIndex == -1)
            {
                return null;
            }
            if (num == previousIndex)
            {
                return null;
            }
            CloseShapeTool closeShapeTool = MLastCutCloseShapes[previousIndex];
            return closeShapeTool.CloseShapeParam.DrawingObjects.LastOrDefault();
        }

        private IDrawObject? GetNextCloseShapeFirstObject()
        {
            if (TargetCloseShape == null)
            {
                return null;
            }

            int num = MLastCutCloseShapes.IndexOf(TargetCloseShape);
            if (num == -1)
            {
                num = MLastCutCloseShapes.FindIndex(closeShapeTool_0 => closeShapeTool_0.FamilyId == TargetCloseShape.FamilyId);
                if (num == -1)
                {
                    return null;
                }
            }
            int nextIndex = ShapeHelper.GetNextIndex(num, MLastCutCloseShapes.Count);
            if (nextIndex == -1)
            {
                return null;
            }
            CloseShapeTool closeShapeTool = MLastCutCloseShapes[nextIndex];
            return closeShapeTool.CloseShapeParam.DrawingObjects.FirstOrDefault();
        }

        protected override CloseShapeTool? GetSideCloseShape()
        {
            return OriginalSideCloseShape;
        }

    }
}
