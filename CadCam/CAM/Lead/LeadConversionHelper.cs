using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.CAM.Toolpaths;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System;
using System.Linq;
using SteelsFab.CadCam.CAM.Commands;

namespace SteelsFab.CadCam.CAM.Lead
{
    internal static class LeadConversionHelper
    {
        public static bool ConvertLead(LeadPoint leadPoint0, IDrawObject idrawObject0, bool bool0)
        {
            ArgumentNullException.ThrowIfNull(leadPoint0);
            if (leadPoint0.OriginalDrawObject is not CloseShapeTool contour
                || idrawObject0 == null || leadPoint0.DrawObjects is not { Count: > 0 } drawObjects)
            {
                return false;
            }
            bool isOuterShape = contour.IsOuterShape;
            CloseShapeTool? closeShapeTool_ = CloseShapeTool.CreateCloseShapeFromShapes(drawObjects);
            if (closeShapeTool_ is null)
            {
                return false;
            }
            if (isOuterShape)
            {
                if (leadPoint0.IsGeneratedBasedOnNewStrategy)
                {
                    return ConvertLeadByCorner(closeShapeTool_, leadPoint0, idrawObject0, drawObjects.First(), drawObjects.Last(), bool0);
                }
                IDrawObject idrawObject_1 = bool0 ? drawObjects.First() : drawObjects.Last();
                return ConvertLeadOnSingleShape(closeShapeTool_, leadPoint0, idrawObject0, idrawObject_1, bool0);
            }
            return ConvertInnerLead(closeShapeTool_, leadPoint0, idrawObject0, drawObjects.First(), drawObjects.Last(), bool0);
        }

        public static bool ConvertBevelLead(BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint0, BevelLeadPoint bevelLeadPoint0, IDrawObject idrawObject0, bool bool0)
        {
            return BevelLeadConversionHelper.ConvertBevelLead(bevelCloseShapeLeadPoint0, bevelLeadPoint0, idrawObject0, bool0);
        }

        public static bool ConvertLastCutLead(LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint0, LastCutEdgeLeadPoint lastCutEdgeLeadPoint0, IDrawObject idrawObject0, bool bool0)
        {
            return BevelLeadConversionHelper.ConvertLastCutLead(lastCutCloseShapeLeadPoint0, lastCutEdgeLeadPoint0, idrawObject0, bool0);
        }

        public static bool ConvertMicroJointLead(MicroJointCloseShapeLeadPoint microJointCloseShapeLeadPoint0, MicroJointLeadPoint microJointLeadPoint0, IDrawObject idrawObject0, bool bool0)
        {
            ArgumentNullException.ThrowIfNull(microJointCloseShapeLeadPoint0);
            if (microJointCloseShapeLeadPoint0.OriginalDrawObject == null)
            {
                return false;
            }
            if (microJointCloseShapeLeadPoint0.OriginalDrawObject is not CloseShapeTool closeShapeTool)
            {
                return false;
            }
            Configuration configuration = Configuration.GetConfiguration();
            CloseShapeTool? closeShapeTool_ = MicroJointHelper.Smethod5(microJointCloseShapeLeadPoint0, bool_0: true);
            ArgumentNullException.ThrowIfNull(microJointLeadPoint0);
            if (idrawObject0 == null || closeShapeTool_ == null || microJointLeadPoint0.DrawObjects is not { Count: > 0 } drawObjects)
            {
                return false;
            }
            IDrawObject idrawObject_1 = bool0 ? drawObjects[0] : drawObjects[^1];
            return closeShapeTool.IsOuterShape
                ? ConvertOuterMicroJointLead(closeShapeTool_, microJointLeadPoint0, idrawObject0, idrawObject_1, configuration, bool0)
                : ConvertInnerMicroJointLead(closeShapeTool_, microJointLeadPoint0, idrawObject0, idrawObject_1, bool0);
        }

        public static bool ConvertCutEdgeNotCutEdgeLead(CutEdgeNotCutEdgeCloseShapeLeadPoint cutEdgeNotCutEdgeCloseShapeLeadPoint0, CutEdgeNotCutEdgeLeadPoint cutEdgeNotCutEdgeLeadPoint0, IDrawObject idrawObject0, bool bool0)
        {
            ArgumentNullException.ThrowIfNull(cutEdgeNotCutEdgeCloseShapeLeadPoint0);
            if (cutEdgeNotCutEdgeCloseShapeLeadPoint0.OriginalDrawObject == null)
            {
                return false;
            }
            if (cutEdgeNotCutEdgeCloseShapeLeadPoint0.OriginalDrawObject is not CloseShapeTool closeShapeTool)
            {
                return false;
            }
            Configuration configuration = Configuration.GetConfiguration();
            CloseShapeTool? closeShapeTool_ = CutEdgeNotCutEdgeHelper.ToCloseShape(cutEdgeNotCutEdgeCloseShapeLeadPoint0);
            ArgumentNullException.ThrowIfNull(cutEdgeNotCutEdgeLeadPoint0);
            if (idrawObject0 == null || closeShapeTool_ == null || cutEdgeNotCutEdgeLeadPoint0.DrawObjects is not { Count: > 0 } drawObjects)
            {
                return false;
            }
            IDrawObject idrawObject_1 = bool0 ? drawObjects[0] : drawObjects[^1];
            bool flag = MicroJointHelper.HasMicroJoint(closeShapeTool);
            return closeShapeTool.IsOuterShape
                ? flag
                    ? ConvertOuterMicroJointLead(closeShapeTool_, cutEdgeNotCutEdgeLeadPoint0, idrawObject0, idrawObject_1, configuration, bool0)
                    : ConvertOuterCutEdgeLead(cutEdgeNotCutEdgeLeadPoint0, idrawObject0, idrawObject_1, bool0)
                : flag
                ? ConvertInnerMicroJointLead(closeShapeTool_, cutEdgeNotCutEdgeLeadPoint0, idrawObject0, idrawObject_1, bool0)
                : ConvertInnerCutEdgeLead(cutEdgeNotCutEdgeLeadPoint0, idrawObject0, idrawObject_1, bool0);
        }

        public static bool ConvertCloseShapeLeadUsingManualSettings(LeadPoint leadPoint0, IDrawObject idrawObject0, LeadSettings leadSettings0, bool bool0, bool bool1, bool bool2)
        {
            ArgumentNullException.ThrowIfNull(leadPoint0);
            ArgumentNullException.ThrowIfNull(leadSettings0);
            if (leadPoint0.OriginalDrawObject == null || idrawObject0 == null || leadPoint0.DrawObjects is not { Count: > 0 } drawObjects)
            {
                return false;
            }
            CloseShapeTool? closeShapeTool_ = CloseShapeTool.CreateCloseShapeFromShapes(drawObjects);
            if (closeShapeTool_ is null)
            {
                return false;
            }
            IDrawObject idrawObject_1 = bool0 ? drawObjects.First() : drawObjects.Last();
            return ConvertLeadWithSettings(closeShapeTool_, leadPoint0, idrawObject0, idrawObject_1, leadSettings0, bool0, bool1, bool2);
        }

        private static bool ConvertLeadByCorner(CloseShapeTool closeShapeTool_0, LeadPoint leadPoint_0, IDrawObject idrawObject_0, IDrawObject idrawObject_1, IDrawObject idrawObject_2, bool bool_0)
        {
            if (closeShapeTool_0 != null && leadPoint_0 != null && idrawObject_0 != null && idrawObject_1 != null && idrawObject_2 != null)
            {
                Configuration configuration = Configuration.GetConfiguration();
                return (idrawObject_1, idrawObject_2) switch
                {
                    (CurveTool first, CurveTool second) => ConvertLeadBetweenCurves(closeShapeTool_0, leadPoint_0, idrawObject_0, first, second, configuration, bool_0),
                    (CurveTool curve, LineTool line) => ConvertLeadFromCurveToLine(closeShapeTool_0, leadPoint_0, idrawObject_0, curve, line, configuration, bool_0),
                    (LineTool line, CurveTool curve) => ConvertLeadFromLineToCurve(closeShapeTool_0, leadPoint_0, idrawObject_0, line, curve, configuration, bool_0),
                    (LineTool first, LineTool second) => ConvertLeadBetweenLines(leadPoint_0, idrawObject_0, first, second, configuration, bool_0),
                    _ => false
                };
            }
            return false;
        }

        private static bool ConvertLeadBetweenLines(LeadPoint leadPoint_0, IDrawObject idrawObject_0, LineTool lineTool_0, LineTool lineTool_1, Configuration configuration_0, bool bool_0)
        {
            double num = LeadFormulas.Smethod1(configuration_0, bool_0: true);
            if (idrawObject_0.ObjectType != CommonEnums.EShape.Line)
            {
                if (bool_0)
                {
                    leadPoint_0.IsLeadInAsArcSelected = false;
                    double num2 = LineHelper.LineAngle(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint);
                    double num3 = MeasureLeadChord(idrawObject_0);
                    double double_ = num2 + 180.0;
                    leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiloPointOnShape, num3, double_, bool0: true);
                    leadPoint_0.LeadInLength = num3;
                    leadPoint_0.LeadInAngle = LineHelper.LineAngle(leadPoint_0.LeadInPoint, leadPoint_0.LiloPointOnShape);
                    UpdatePiercingHole(leadPoint_0, configuration_0);
                    return true;
                }
                leadPoint_0.IsLeadOutAsArcSelected = false;
                double num4 = LineHelper.LineAngle(lineTool_1.LineParam.StartPoint, lineTool_1.LineParam.EndPoint);
                double num5 = MeasureLeadChord(idrawObject_0);
                double double_2 = num4;
                leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_0.LiloPointOnShape, num5, double_2, bool0: true);
                leadPoint_0.LeadOutLength = num5;
                leadPoint_0.LeadOutAngle = LineHelper.LineAngle(leadPoint_0.LiloPointOnShape, leadPoint_0.LeadOutPoint);
                return true;
            }
            if (bool_0)
            {
                leadPoint_0.IsLeadInAsArcSelected = true;
                double num6 = LineHelper.LineAngle(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint);
                double num7 = MeasureLeadChord(idrawObject_0);
                double num8 = 3.0 * num;
                double num9 = 6.28 * num8;
                if (num7 > num9)
                {
                    double extraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(lineTool_0, leadPoint_0.Type);
                    num7 = (2.0 * num) + extraOffsetDistance;
                }
                double num10 = num7 / (Math.PI * 2.0 * num8) * 360.0;
                UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint_0.LiloPointOnShape, ConversionHelper.DegressToRadians(num6 + 90.0), num8, bool0: false);
                double num11 = LineHelper.LineAngle(unitPoint, leadPoint_0.LiloPointOnShape) - num10;
                leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, num8, num11, bool0: true);
                leadPoint_0.LeadInArcCenterPoint = unitPoint;
                leadPoint_0.LeadInLength = num7;
                leadPoint_0.LeadInRadius = num8;
                leadPoint_0.LeadInAngle = num11;
                UpdatePiercingHole(leadPoint_0, configuration_0);
                return true;
            }
            leadPoint_0.IsLeadOutAsArcSelected = true;
            double num12 = LineHelper.LineAngle(lineTool_1.LineParam.StartPoint, lineTool_1.LineParam.EndPoint);
            double num13 = MeasureLeadChord(idrawObject_0);
            double num14 = 3.0 * num;
            double num15 = 6.28 * num14;
            if (num13 > num15)
            {
                double extraOffsetDistance2 = LeadStrategyHelper.GetExtraOffsetDistance(lineTool_1, leadPoint_0.Type);
                num13 = num + extraOffsetDistance2;
            }
            double num16 = num13 / (Math.PI * 2.0 * num14) * 360.0;
            UnitPoint unitPoint2 = HitUtil.LineEndpoint(leadPoint_0.LiloPointOnShape, ConversionHelper.DegressToRadians(num12 + 90.0), num14, bool0: false);
            double num17 = LineHelper.LineAngle(unitPoint2, leadPoint_0.LiloPointOnShape) + num16;
            leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint2, num14, num17, bool0: true);
            leadPoint_0.LeadOutArcCenterPoint = unitPoint2;
            leadPoint_0.LeadOutLength = num13;
            leadPoint_0.LeadOutRadius = num14;
            leadPoint_0.LeadOutAngle = num17;
            return true;
        }

        private static bool ConvertLeadFromLineToCurve(CloseShapeTool closeShapeTool_0, LeadPoint leadPoint_0, IDrawObject idrawObject_0, LineTool lineTool_0, CurveTool curveTool_0, Configuration configuration_0, bool bool_0)
        {
            double num = LeadFormulas.Smethod1(configuration_0, bool_0: true);
            bool flag = true;
            if (bool_0)
            {
                if (idrawObject_0.ObjectType == CommonEnums.EShape.Line)
                {
                    flag = false;
                }
            }
            else if (idrawObject_0.ObjectType is CommonEnums.EShape.Arc or CommonEnums.EShape.Curve)
            {
                flag = false;
            }
            if (flag)
            {
                if (bool_0)
                {
                    leadPoint_0.IsLeadInAsArcSelected = false;
                    double num2 = MeasureLeadChord(idrawObject_0);
                    double num3 = LineHelper.LineAngle(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint);
                    double double_ = num3 + 180.0;
                    leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiloPointOnShape, num2, double_, bool0: true);
                    leadPoint_0.LeadInLength = num2;
                    leadPoint_0.LeadInAngle = LineHelper.LineAngle(leadPoint_0.LiloPointOnShape, leadPoint_0.LeadInPoint);
                    UpdatePiercingHole(leadPoint_0, configuration_0);
                    return true;
                }
                leadPoint_0.IsLeadOutAsArcSelected = true;
                double num4 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_0.LiloPointOnShape);
                if (!ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool_0, curveTool_0))
                {
                    num4 = LineHelper.LineAngle(leadPoint_0.LiloPointOnShape, curveTool_0.CurveParam.CenterPoint);
                }
                double num5 = MeasureLeadChord(idrawObject_0);
                double radius = curveTool_0.CurveParam.Radius;
                double num6 = 6.28 * radius;
                if (num5 > num6)
                {
                    double extraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(lineTool_0, leadPoint_0.Type);
                    num5 = (1.5 * num) + extraOffsetDistance;
                }
                double num7 = num5 / (Math.PI * 2.0 * radius) * 360.0;
                UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint_0.LiloPointOnShape, ConversionHelper.DegressToRadians(num4), radius, bool0: false);
                double num8 = num4 + num7 + 180.0;
                leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint, radius, num8, bool0: true);
                leadPoint_0.LeadOutArcCenterPoint = unitPoint;
                leadPoint_0.LeadOutLength = num5;
                leadPoint_0.LeadOutRadius = radius;
                leadPoint_0.LeadOutAngle = num8;
                return true;
            }
            if (bool_0)
            {
                leadPoint_0.IsLeadInAsArcSelected = true;
                double num9 = LineHelper.LineAngle(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint);
                double num10 = MeasureLeadChord(idrawObject_0);
                double num11 = 3.0 * num;
                double num12 = 6.28 * num11;
                if (num10 > num12)
                {
                    double extraOffsetDistance2 = LeadStrategyHelper.GetExtraOffsetDistance(lineTool_0, leadPoint_0.Type);
                    num10 = (2.0 * num) + extraOffsetDistance2;
                }
                double num13 = num10 / (Math.PI * 2.0 * num11) * 360.0;
                UnitPoint unitPoint2 = HitUtil.LineEndpoint(leadPoint_0.LiloPointOnShape, ConversionHelper.DegressToRadians(num9 + 90.0), num11, bool0: false);
                double num14 = LineHelper.LineAngle(unitPoint2, leadPoint_0.LiloPointOnShape) - num13;
                leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint2, num11, num14, bool0: true);
                leadPoint_0.LeadInArcCenterPoint = unitPoint2;
                leadPoint_0.LeadInLength = num10;
                leadPoint_0.LeadInRadius = num11;
                leadPoint_0.LeadInAngle = num14;
                UpdatePiercingHole(leadPoint_0, configuration_0);
                return true;
            }
            leadPoint_0.IsLeadOutAsArcSelected = false;
            double num15 = MeasureLeadChord(idrawObject_0);
            double num16 = LineHelper.LineAngle(leadPoint_0.LiloPointOnShape, leadPoint_0.LeadOutPoint);
            double double_2 = num16;
            leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_0.LiloPointOnShape, num15, double_2, bool0: true);
            leadPoint_0.LeadOutLength = num15;
            leadPoint_0.LeadOutAngle = LineHelper.LineAngle(leadPoint_0.LeadOutPoint, leadPoint_0.LiloPointOnShape);
            return true;
        }

        private static bool ConvertLeadFromCurveToLine(CloseShapeTool closeShapeTool_0, LeadPoint leadPoint_0, IDrawObject idrawObject_0, CurveTool curveTool_0, LineTool lineTool_0, Configuration configuration_0, bool bool_0)
        {
            bool flag = true;
            double num = LeadFormulas.Smethod1(configuration_0, bool_0: true);
            if (bool_0)
            {
                if (idrawObject_0.ObjectType is CommonEnums.EShape.Arc or CommonEnums.EShape.Curve)
                {
                    flag = false;
                }
            }
            else if (idrawObject_0.ObjectType == CommonEnums.EShape.Line)
            {
                flag = false;
            }
            if (flag)
            {
                if (bool_0)
                {
                    leadPoint_0.IsLeadInAsArcSelected = true;
                    double num2 = MeasureLeadChord(idrawObject_0);
                    double radius = curveTool_0.CurveParam.Radius;
                    double num3 = 6.28 * radius;
                    if (num2 > num3)
                    {
                        double extraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(curveTool_0, leadPoint_0.Type);
                        num2 = (2.0 * num) + extraOffsetDistance;
                    }
                    double num4 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_0.LiloPointOnShape);
                    if (!ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool_0, curveTool_0))
                    {
                        num4 = LineHelper.LineAngle(leadPoint_0.LiloPointOnShape, curveTool_0.CurveParam.CenterPoint);
                    }
                    double num5 = num2 / (Math.PI * 2.0 * radius) * 360.0;
                    UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint_0.LiloPointOnShape, ConversionHelper.DegressToRadians(num4), radius, bool0: false);
                    double num6 = num4 - num5 + 180.0;
                    leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, radius, num6, bool0: true);
                    leadPoint_0.LeadInArcCenterPoint = unitPoint;
                    leadPoint_0.LeadInLength = num2;
                    leadPoint_0.LeadInRadius = radius;
                    leadPoint_0.LeadInAngle = num6;
                    UpdatePiercingHole(leadPoint_0, configuration_0);
                    return true;
                }
                leadPoint_0.IsLeadOutAsArcSelected = false;
                double num7 = MeasureLeadChord(idrawObject_0);
                double double_ = LineHelper.LineAngle(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint);
                leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_0.LiloPointOnShape, num7, double_, bool0: true);
                leadPoint_0.LeadOutLength = num7;
                leadPoint_0.LeadOutAngle = LineHelper.LineAngle(leadPoint_0.LiloPointOnShape, leadPoint_0.LeadOutPoint);
                return true;
            }
            if (bool_0)
            {
                leadPoint_0.IsLeadInAsArcSelected = false;
                double num8 = MeasureLeadChord(idrawObject_0);
                double num9 = LineHelper.LineAngle(leadPoint_0.LiloPointOnShape, leadPoint_0.LeadInPoint);
                double double_2 = num9;
                leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiloPointOnShape, num8, double_2, bool0: true);
                leadPoint_0.LeadInLength = num8;
                leadPoint_0.LeadInAngle = LineHelper.LineAngle(leadPoint_0.LeadInPoint, leadPoint_0.LiloPointOnShape);
                UpdatePiercingHole(leadPoint_0, configuration_0);
                return true;
            }
            leadPoint_0.IsLeadOutAsArcSelected = true;
            double num10 = LineHelper.LineAngle(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint);
            double num11 = MeasureLeadChord(idrawObject_0);
            double num12 = 3.0 * num;
            double num13 = 6.28 * num12;
            if (num11 > num13)
            {
                double extraOffsetDistance2 = LeadStrategyHelper.GetExtraOffsetDistance(lineTool_0, leadPoint_0.Type);
                num11 = (1.5 * num) + extraOffsetDistance2;
            }
            double num14 = num11 / (Math.PI * 2.0 * num12) * 360.0;
            UnitPoint unitPoint2 = HitUtil.LineEndpoint(leadPoint_0.LiloPointOnShape, ConversionHelper.DegressToRadians(num10 + 90.0), num12, bool0: false);
            double num15 = LineHelper.LineAngle(unitPoint2, leadPoint_0.LiloPointOnShape) + num14;
            leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint2, num12, num15, bool0: true);
            leadPoint_0.LeadOutArcCenterPoint = unitPoint2;
            leadPoint_0.LeadOutLength = num11;
            leadPoint_0.LeadOutRadius = num12;
            leadPoint_0.LeadOutAngle = num15;
            return true;
        }

        private static bool ConvertLeadBetweenCurves(CloseShapeTool closeShapeTool_0, LeadPoint leadPoint_0, IDrawObject idrawObject_0, CurveTool curveTool_0, CurveTool curveTool_1, Configuration configuration_0, bool bool_0)
        {
            double num = LeadFormulas.Smethod1(configuration_0, bool_0: true);
            bool flag = true;
            if (idrawObject_0.ObjectType is CommonEnums.EShape.Arc or CommonEnums.EShape.Curve)
            {
                flag = false;
            }
            if (flag)
            {
                if (bool_0)
                {
                    leadPoint_0.IsLeadInAsArcSelected = true;
                    double num2 = MeasureLeadChord(idrawObject_0);
                    double num3 = num2 * 5.0 / 6.28;
                    double num4 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_0.LiloPointOnShape);
                    if (!ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool_0, curveTool_0))
                    {
                        num4 = LineHelper.LineAngle(leadPoint_0.LiloPointOnShape, curveTool_0.CurveParam.CenterPoint);
                    }
                    double num5 = num2 / (Math.PI * 2.0 * num3) * 360.0;
                    UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint_0.LiloPointOnShape, ConversionHelper.DegressToRadians(num4), num3, bool0: false);
                    double num6 = num4 - num5 + 180.0;
                    leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, num3, num6, bool0: true);
                    leadPoint_0.LeadInArcCenterPoint = unitPoint;
                    leadPoint_0.LeadInLength = num2;
                    leadPoint_0.LeadInRadius = num3;
                    leadPoint_0.LeadInAngle = num6;
                    UpdatePiercingHole(leadPoint_0, configuration_0);
                    return true;
                }
                leadPoint_0.IsLeadOutAsArcSelected = true;
                double num7 = MeasureLeadChord(idrawObject_0);
                double num8 = 3.0 * num;
                double num9 = 6.28 * num8;
                if (num7 > num9)
                {
                    double extraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(curveTool_1, leadPoint_0.Type);
                    num7 = (1.5 * num) + extraOffsetDistance;
                }
                double num10 = LineHelper.LineAngle(curveTool_1.CurveParam.CenterPoint, leadPoint_0.LiloPointOnShape);
                if (!ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool_0, curveTool_1))
                {
                    num10 = LineHelper.LineAngle(leadPoint_0.LiloPointOnShape, curveTool_1.CurveParam.CenterPoint);
                }
                double num11 = num7 / (Math.PI * 2.0 * num8) * 360.0;
                UnitPoint unitPoint2 = HitUtil.LineEndpoint(leadPoint_0.LiloPointOnShape, ConversionHelper.DegressToRadians(num10), num8, bool0: false);
                double num12 = num10 + num11 + 180.0;
                leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint2, num8, num12, bool0: true);
                leadPoint_0.LeadOutArcCenterPoint = unitPoint2;
                leadPoint_0.LeadOutLength = num7;
                leadPoint_0.LeadOutRadius = num8;
                leadPoint_0.LeadOutAngle = num12;
                return true;
            }
            if (bool_0)
            {
                leadPoint_0.IsLeadInAsArcSelected = false;
                double num13 = MeasureLeadChord(idrawObject_0);
                double num14 = LineHelper.LineAngle(leadPoint_0.LiloPointOnShape, leadPoint_0.LeadInPoint);
                double double_ = num14;
                leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiloPointOnShape, num13, double_, bool0: true);
                leadPoint_0.LeadInLength = num13;
                leadPoint_0.LeadInAngle = LineHelper.LineAngle(leadPoint_0.LeadInPoint, leadPoint_0.LiloPointOnShape);
                UpdatePiercingHole(leadPoint_0, configuration_0);
                return true;
            }
            leadPoint_0.IsLeadOutAsArcSelected = false;
            double num15 = MeasureLeadChord(idrawObject_0);
            double num16 = LineHelper.LineAngle(leadPoint_0.LiloPointOnShape, leadPoint_0.LeadOutPoint);
            double double_2 = num16;
            leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_0.LiloPointOnShape, num15, double_2, bool0: true);
            leadPoint_0.LeadOutLength = num15;
            leadPoint_0.LeadOutAngle = LineHelper.LineAngle(leadPoint_0.LeadOutPoint, leadPoint_0.LiloPointOnShape);
            return true;
        }

        private static bool ConvertLeadOnSingleShape(CloseShapeTool closeShapeTool_0, LeadPoint leadPoint_0, IDrawObject idrawObject_0, IDrawObject idrawObject_1, bool bool_0)
        {
            Configuration configuration = Configuration.GetConfiguration();
            double num = LeadFormulas.Smethod1(configuration, bool_0: true);
            bool flag = true;
            if (idrawObject_0.ObjectType is CommonEnums.EShape.Arc or CommonEnums.EShape.Curve)
            {
                flag = false;
            }
            if (flag)
            {
                if (bool_0)
                {
                    leadPoint_0.IsLeadInAsArcSelected = true;
                    double num2 = MeasureLeadChord(idrawObject_0);
                    double num3 = num2 * 5.0 / 6.28;
                    if (num2 != 0.0 && num3 != 0.0)
                    {
                        if (idrawObject_1 is LineTool lineEdge)
                        {
                            double num4 = num2 / (Math.PI * 2.0 * num3) * 360.0;
                            UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint_0.LiloPointOnShape, ConversionHelper.DegressToRadians(lineEdge.LineParam.Angle + 90.0), num3, bool0: false);
                            double num5 = LineHelper.LineAngle(unitPoint, leadPoint_0.LiloPointOnShape);
                            double double_ = num5 - num4;
                            leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, num3, double_, bool0: true);
                            leadPoint_0.LeadInArcCenterPoint = unitPoint;
                            leadPoint_0.LeadInLength = num2;
                            leadPoint_0.LeadInRadius = num3;
                        }
                        else if (idrawObject_1.ObjectType == CommonEnums.EShape.Curve)
                        {
                            CurveParameter curveParam = ((CurveTool)idrawObject_1).CurveParam;
                            double num6 = LineHelper.LineAngle(curveParam.CenterPoint, leadPoint_0.LiloPointOnShape);
                            double num7 = BevelShapeHelper.Smethod11(idrawObject_1);
                            UnitPoint unitPoint_ = HitUtil.LineEndpointFloating(curveParam.CenterPoint, ConversionHelper.DegressToRadians(num6), curveParam.Radius + num7 + CommonConstants.MMScan, roundToWhole: false);
                            if (closeShapeTool_0.IsPointInside(unitPoint_))
                            {
                                num6 += 180.0;
                            }
                            double num8 = num2 / (Math.PI * 2.0 * num3) * 360.0;
                            UnitPoint unitPoint2 = HitUtil.LineEndpoint(leadPoint_0.LiloPointOnShape, ConversionHelper.DegressToRadians(num6), num3, bool0: false);
                            double double_2 = num6 - num8 + 180.0;
                            leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint2, num3, double_2, bool0: true);
                            leadPoint_0.LeadInArcCenterPoint = unitPoint2;
                            leadPoint_0.LeadInLength = num2;
                            leadPoint_0.LeadInRadius = num3;
                        }
                        UpdatePiercingHole(leadPoint_0, configuration);
                        return true;
                    }
                    leadPoint_0.LeadInPoint = leadPoint_0.LiloPointOnShape;
                    leadPoint_0.LeadInArcCenterPoint = leadPoint_0.LiloPointOnShape;
                    return true;
                }
                leadPoint_0.IsLeadOutAsArcSelected = true;
                double num9 = MeasureLeadChord(idrawObject_0);
                double num10 = 3.0 * num;
                double num11 = 6.28 * num10;
                if (num9 > num11)
                {
                    double extraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(idrawObject_1, leadPoint_0.Type);
                    num9 = (1.5 * num) + extraOffsetDistance;
                }
                if (num9 != 0.0 && num10 != 0.0)
                {
                    if (idrawObject_1 is LineTool lineEdge)
                    {
                        double num12 = num9 / (Math.PI * 2.0 * num10) * 360.0;
                        UnitPoint unitPoint3 = HitUtil.LineEndpoint(leadPoint_0.LiloPointOnShape, ConversionHelper.DegressToRadians(lineEdge.LineParam.Angle + 90.0), num10, bool0: false);
                        double num13 = LineHelper.LineAngle(unitPoint3, leadPoint_0.LiloPointOnShape);
                        double double_3 = num13 + num12;
                        leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint3, num10, double_3, bool0: true);
                        leadPoint_0.LeadOutArcCenterPoint = unitPoint3;
                        leadPoint_0.LeadOutRadius = num10;
                    }
                    else if (idrawObject_1.ObjectType == CommonEnums.EShape.Curve)
                    {
                        CurveParameter curveParam2 = ((CurveTool)idrawObject_1).CurveParam;
                        double num14 = LineHelper.LineAngle(curveParam2.CenterPoint, leadPoint_0.LiloPointOnShape);
                        double num15 = BevelShapeHelper.Smethod11(idrawObject_1);
                        UnitPoint unitPoint_2 = HitUtil.LineEndpointFloating(curveParam2.CenterPoint, ConversionHelper.DegressToRadians(num14), curveParam2.Radius + num15 + CommonConstants.MMScan, roundToWhole: false);
                        if (closeShapeTool_0.IsPointInside(unitPoint_2))
                        {
                            num14 += 180.0;
                        }
                        double num16 = num9 / (Math.PI * 2.0 * num10) * 360.0;
                        UnitPoint unitPoint4 = HitUtil.LineEndpoint(leadPoint_0.LiloPointOnShape, ConversionHelper.DegressToRadians(num14), num10, bool0: false);
                        double double_4 = num14 + num16 + 180.0;
                        leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint4, num10, double_4, bool0: true);
                        leadPoint_0.LeadOutArcCenterPoint = unitPoint4;
                        leadPoint_0.LeadOutRadius = num10;
                    }
                    return true;
                }
                leadPoint_0.LeadOutPoint = leadPoint_0.LiloPointOnShape;
                leadPoint_0.LeadOutArcCenterPoint = leadPoint_0.LiloPointOnShape;
                return true;
            }
            if (bool_0)
            {
                leadPoint_0.IsLeadInAsArcSelected = false;
                double num17 = MeasureLeadChord(idrawObject_0);
                double num18 = LineHelper.LineAngle(leadPoint_0.LiloPointOnShape, leadPoint_0.LeadInPoint);
                double double_5 = num18;
                leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiloPointOnShape, num17, double_5, bool0: true);
                leadPoint_0.LeadInLength = num17;
                leadPoint_0.LeadInAngle = LineHelper.LineAngle(leadPoint_0.LeadInPoint, leadPoint_0.LiloPointOnShape);
                UpdatePiercingHole(leadPoint_0, configuration);
                return true;
            }
            leadPoint_0.IsLeadOutAsArcSelected = false;
            double num19 = MeasureLeadChord(idrawObject_0);
            double num20 = LineHelper.LineAngle(leadPoint_0.LiloPointOnShape, leadPoint_0.LeadOutPoint);
            double double_6 = num20;
            leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_0.LiloPointOnShape, num19, double_6, bool0: true);
            leadPoint_0.LeadOutLength = num19;
            leadPoint_0.LeadOutAngle = LineHelper.LineAngle(leadPoint_0.LeadOutPoint, leadPoint_0.LiloPointOnShape);
            return true;
        }

        private static bool ConvertInnerLead(CloseShapeTool? closeShapeTool_0, LeadPoint leadPoint_0, IDrawObject idrawObject_0, IDrawObject idrawObject_1, IDrawObject idrawObject_2, bool bool_0)
        {
            if (closeShapeTool_0 != null && leadPoint_0 != null && idrawObject_0 != null && idrawObject_1 != null && idrawObject_2 != null)
            {
                Configuration configuration = Configuration.GetConfiguration();
                return bool_0
                    ? ConvertInnerLeadIn(closeShapeTool_0, leadPoint_0, idrawObject_0, idrawObject_1, configuration)
                    : ConvertInnerLeadOut(closeShapeTool_0, leadPoint_0, idrawObject_0, idrawObject_2, configuration);
            }
            return false;
        }

        private static bool ConvertInnerLeadIn(CloseShapeTool closeShapeTool_0, LeadPoint leadPoint_0, IDrawObject idrawObject_0, IDrawObject idrawObject_1, Configuration configuration_0)
        {
            double num = LeadFormulas.Smethod1(configuration_0, bool_0: false);
            bool flag = true;
            if (idrawObject_0.ObjectType is CommonEnums.EShape.Arc or CommonEnums.EShape.Curve)
            {
                flag = false;
            }
            switch (idrawObject_1)
            {
                default:
                    return false;
                case CurveTool curve when curve.ObjectType == CommonEnums.EShape.Curve:
                    {
                        if (flag)
                        {
                            leadPoint_0.IsLeadInAsArcSelected = true;
                            CurveTool curveTool = curve;
                            double num10 = MeasureLeadChord(idrawObject_0);
                            double double_3 = 3.0 * num;
                            double_3 = LimitArcRadiusForSmallHole(double_3, curveTool);
                            double num11 = 6.28 * double_3;
                            if (num10 > num11)
                            {
                                double extraOffsetDistance2 = LeadStrategyHelper.GetExtraOffsetDistance(idrawObject_1, leadPoint_0.Type);
                                num10 = (double_3 * 2.0 * 3.14 / 5.0) + extraOffsetDistance2;
                            }
                            double num12 = LineHelper.LineAngle(curveTool.CurveParam.CenterPoint, leadPoint_0.LiloPointOnShape);
                            if (!closeShapeTool_0.IsPointInside(curveTool.CurveParam.CenterPoint))
                            {
                                num12 += 180.0;
                            }
                            leadPoint_0.LeadInRadius = double_3;
                            leadPoint_0.LeadInLength = num10;
                            bool flag2 = true;
                            while (num10 != 0.0 && double_3 != 0.0)
                            {
                                double num13 = num10 / (Math.PI * 2.0 * double_3) * 360.0;
                                UnitPoint unitPoint2 = HitUtil.LineEndpoint(leadPoint_0.LiloPointOnShape, ConversionHelper.DegressToRadians(num12 + 180.0), double_3, bool0: false);
                                double double_4 = num12 - num13;
                                leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint2, double_3, double_4, bool0: true);
                                leadPoint_0.LeadInArcCenterPoint = unitPoint2;
                                leadPoint_0.LeadInRadius = double_3;
                                if (!closeShapeTool_0.IsLeadPointValid(leadPoint_0.LeadInPoint, leadPoint_0.IsOuterLead) && flag2)
                                {
                                    num12 += 180.0;
                                    flag2 = false;
                                    continue;
                                }
                                UpdatePiercingHole(leadPoint_0, configuration_0);
                                return true;
                            }
                            leadPoint_0.LeadInPoint = leadPoint_0.LiloPointOnShape;
                            leadPoint_0.LeadInArcCenterPoint = leadPoint_0.LiloPointOnShape;
                            return true;
                        }
                        leadPoint_0.IsLeadInAsArcSelected = false;
                        double num14 = MeasureLeadChord(idrawObject_0);
                        double num15 = LineHelper.LineAngle(leadPoint_0.LiloPointOnShape, leadPoint_0.LeadInPoint);
                        double double_5 = num15;
                        leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiloPointOnShape, num14, double_5, bool0: true);
                        leadPoint_0.LeadInLength = num14;
                        leadPoint_0.LeadInAngle = LineHelper.LineAngle(leadPoint_0.LeadInPoint, leadPoint_0.LiloPointOnShape);
                        UpdatePiercingHole(leadPoint_0, configuration_0);
                        return true;
                    }
                case LineTool lineTool:
                    {
                        if (flag)
                        {
                            leadPoint_0.IsLeadInAsArcSelected = true;
                            double num2 = MeasureLeadChord(idrawObject_0);
                            double num3 = 3.0 * num;
                            double num4 = 6.28 * num3;
                            if (num2 > num4)
                            {
                                double extraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(idrawObject_1, leadPoint_0.Type);
                                num2 = (num3 * 2.0 * 3.14 / 5.0) + extraOffsetDistance;
                            }
                            double num5 = LineHelper.LineAngle(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint);
                            double num6 = num2 / (Math.PI * 2.0 * num3) * 360.0;
                            UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint_0.LiloPointOnShape, ConversionHelper.DegressToRadians(num5 + 90.0), num3, bool0: false);
                            double num7 = LineHelper.LineAngle(unitPoint, leadPoint_0.LiloPointOnShape);
                            if (num2 != 0.0 && num3 != 0.0)
                            {
                                double double_ = num7 - num6;
                                leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, num3, double_, bool0: true);
                                leadPoint_0.LeadInArcCenterPoint = unitPoint;
                                leadPoint_0.LeadInRadius = num3;
                            }
                            else
                            {
                                leadPoint_0.LeadInPoint = leadPoint_0.LiloPointOnShape;
                                leadPoint_0.LeadInArcCenterPoint = leadPoint_0.LiloPointOnShape;
                            }
                            UpdatePiercingHole(leadPoint_0, configuration_0);
                            return true;
                        }
                        leadPoint_0.IsLeadInAsArcSelected = false;
                        double num8 = MeasureLeadChord(idrawObject_0);
                        double num9 = LineHelper.LineAngle(leadPoint_0.LiloPointOnShape, leadPoint_0.LeadInPoint);
                        double double_2 = num9;
                        leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiloPointOnShape, num8, double_2, bool0: true);
                        leadPoint_0.LeadInLength = num8;
                        leadPoint_0.LeadInAngle = LineHelper.LineAngle(leadPoint_0.LeadInPoint, leadPoint_0.LiloPointOnShape);
                        UpdatePiercingHole(leadPoint_0, configuration_0);
                        return true;
                    }
            }
        }

        private static bool ConvertInnerLeadOut(CloseShapeTool closeShapeTool_0, LeadPoint leadPoint_0, IDrawObject idrawObject_0, IDrawObject idrawObject_1, Configuration configuration_0)
        {
            double num = LeadFormulas.Smethod1(configuration_0, bool_0: false);
            bool flag = true;
            if (idrawObject_0.ObjectType == CommonEnums.EShape.Line)
            {
                flag = false;
            }
            switch (idrawObject_1)
            {
                default:
                    return false;
                case CurveTool curve when curve.ObjectType == CommonEnums.EShape.Curve:
                    {
                        if (flag)
                        {
                            leadPoint_0.IsLeadOutAsArcSelected = false;
                            double num10 = MeasureLeadChord(idrawObject_0);
                            double num11 = LineHelper.LineAngle(leadPoint_0.LiloPointOnShape, leadPoint_0.LeadOutPoint);
                            double double_3 = num11;
                            leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_0.LiloPointOnShape, num10, double_3, bool0: true);
                            leadPoint_0.LeadOutLength = num10;
                            leadPoint_0.LeadOutAngle = LineHelper.LineAngle(leadPoint_0.LeadOutPoint, leadPoint_0.LiloPointOnShape);
                            return true;
                        }
                        leadPoint_0.IsLeadOutAsArcSelected = true;
                        CurveTool curveTool = curve;
                        double num12 = MeasureLeadChord(idrawObject_0);
                        double double_4 = 3.0 * num;
                        double_4 = LimitArcRadiusForSmallHole(double_4, curveTool);
                        double num13 = 6.28 * double_4;
                        if (num12 > num13)
                        {
                            num12 = CommonConstants.MMScan;
                        }
                        double num14 = LineHelper.LineAngle(curveTool.CurveParam.CenterPoint, leadPoint_0.LiloPointOnShape);
                        if (!closeShapeTool_0.IsPointInside(curveTool.CurveParam.CenterPoint))
                        {
                            num14 += 180.0;
                        }
                        leadPoint_0.LeadOutRadius = double_4;
                        leadPoint_0.LeadOutLength = num12;
                        bool flag2 = true;
                        while (num12 != 0.0 && double_4 != 0.0)
                        {
                            double num15 = num12 / (Math.PI * 2.0 * double_4) * 360.0;
                            UnitPoint unitPoint2 = HitUtil.LineEndpoint(leadPoint_0.LiloPointOnShape, ConversionHelper.DegressToRadians(num14 + 180.0), double_4, bool0: false);
                            double double_5 = num14 + num15;
                            leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint2, double_4, double_5, bool0: true);
                            leadPoint_0.LeadOutArcCenterPoint = unitPoint2;
                            leadPoint_0.LeadOutRadius = double_4;
                            leadPoint_0.LeadOutLength = num12;
                            if (!closeShapeTool_0.IsLeadPointValid(leadPoint_0.LeadInPoint, leadPoint_0.IsOuterLead) && flag2)
                            {
                                num14 += 180.0;
                                flag2 = false;
                                continue;
                            }
                            return true;
                        }
                        leadPoint_0.LeadOutPoint = leadPoint_0.LiloPointOnShape;
                        leadPoint_0.LeadOutArcCenterPoint = leadPoint_0.LiloPointOnShape;
                        return true;
                    }
                case LineTool lineTool:
                    {
                        if (flag)
                        {
                            leadPoint_0.IsLeadOutAsArcSelected = false;
                            double num2 = MeasureLeadChord(idrawObject_0);
                            double num3 = LineHelper.LineAngle(leadPoint_0.LiloPointOnShape, leadPoint_0.LeadOutPoint);
                            double double_ = num3;
                            leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_0.LiloPointOnShape, num2, double_, bool0: true);
                            leadPoint_0.LeadOutLength = num2;
                            leadPoint_0.LeadOutAngle = LineHelper.LineAngle(leadPoint_0.LeadOutPoint, leadPoint_0.LiloPointOnShape);
                            return true;
                        }
                        leadPoint_0.IsLeadOutAsArcSelected = true;
                        double num4 = MeasureLeadChord(idrawObject_0);
                        double num5 = 3.0 * num;
                        double num6 = 6.28 * num5;
                        if (num4 > num6)
                        {
                            num4 = CommonConstants.MMScan;
                        }
                        double num7 = LineHelper.LineAngle(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint);
                        double num8 = num4 / (Math.PI * 2.0 * num5) * 360.0;
                        UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint_0.LiloPointOnShape, ConversionHelper.DegressToRadians(num7 + 90.0), num5, bool0: false);
                        double num9 = LineHelper.LineAngle(unitPoint, leadPoint_0.LiloPointOnShape);
                        if (num4 != 0.0 && num5 != 0.0)
                        {
                            double double_2 = num9 + num8;
                            leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint, num5, double_2, bool0: true);
                            leadPoint_0.LeadOutArcCenterPoint = unitPoint;
                            leadPoint_0.LeadOutRadius = num5;
                            leadPoint_0.LeadOutLength = num4;
                        }
                        else
                        {
                            leadPoint_0.LeadOutPoint = leadPoint_0.LiloPointOnShape;
                            leadPoint_0.LeadOutArcCenterPoint = leadPoint_0.LiloPointOnShape;
                        }
                        return true;
                    }
            }
        }

        private static bool ConvertOuterMicroJointLead(CloseShapeTool closeShapeTool_0, LeadPoint leadPoint_0, IDrawObject idrawObject_0, IDrawObject idrawObject_1, Configuration configuration_0, bool bool_0)
        {
            double num = LeadFormulas.Smethod1(configuration_0, bool_0: true);
            bool flag = true;
            if (idrawObject_0.ObjectType == CommonEnums.EShape.Line)
            {
                flag = false;
            }
            if (flag)
            {
                if (bool_0)
                {
                    leadPoint_0.IsLeadInAsArcSelected = false;
                    double num2 = 0.0;
                    if (idrawObject_1 is LineTool lineEdge)
                    {
                        num2 = ShapeHelper.GetShapeAngle(lineEdge);
                    }
                    else if (idrawObject_1.ObjectType == CommonEnums.EShape.Curve)
                    {
                        LineTool lineSegmentFragmentFromCurve = ShapeHelper.GetLineSegmentFragmentFromCurve((CurveTool)idrawObject_1, bool0: true);
                        num2 = lineSegmentFragmentFromCurve.LineParam.Angle;
                    }
                    double double_ = num2 + 90.0;
                    double num3 = MeasureLeadChord(idrawObject_0);
                    leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiPointOnShape, num3, double_, bool0: true);
                    leadPoint_0.LeadInLength = num3;
                    leadPoint_0.LeadInAngle = LineHelper.LineAngle(leadPoint_0.LeadInPoint, leadPoint_0.LiloPointOnShape);
                    UpdatePiercingHole(leadPoint_0, configuration_0);
                    return true;
                }
                leadPoint_0.IsLeadOutAsArcSelected = false;
                double num4 = 0.0;
                if (idrawObject_1.ObjectType == CommonEnums.EShape.Line)
                {
                    num4 = ShapeHelper.GetShapeAngle(idrawObject_1);
                }
                else if (idrawObject_1.ObjectType == CommonEnums.EShape.Curve)
                {
                    LineTool lineSegmentFragmentFromCurve2 = ShapeHelper.GetLineSegmentFragmentFromCurve((CurveTool)idrawObject_1, bool0: false);
                    num4 = lineSegmentFragmentFromCurve2.LineParam.Angle;
                }
                double double_2 = num4 + 180.0 - 90.0;
                double num5 = MeasureLeadChord(idrawObject_0);
                leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_0.LoPointOnShape, num5, double_2, bool0: true);
                leadPoint_0.LeadOutLength = num5;
                leadPoint_0.LeadOutAngle = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, leadPoint_0.LeadOutPoint);
                return true;
            }
            if (bool_0)
            {
                leadPoint_0.IsLeadInAsArcSelected = true;
                double num6 = MeasureLeadChord(idrawObject_0);
                double num7 = num6 * 5.0 / 6.28;
                if (num6 != 0.0 && num7 != 0.0)
                {
                    if (idrawObject_1 is LineTool leadInEdge)
                    {
                        double num8 = num6 / (Math.PI * 2.0 * num7) * 360.0;
                        UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint_0.LiPointOnShape, ConversionHelper.DegressToRadians(leadInEdge.LineParam.Angle + 90.0), num7, bool0: false);
                        double num9 = LineHelper.LineAngle(unitPoint, leadPoint_0.LiPointOnShape);
                        double double_3 = num9 - num8;
                        leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, num7, double_3, bool0: true);
                        leadPoint_0.LeadInArcCenterPoint = unitPoint;
                        leadPoint_0.LeadInLength = num6;
                        leadPoint_0.LeadInRadius = num7;
                    }
                    else if (idrawObject_1.ObjectType == CommonEnums.EShape.Curve)
                    {
                        CurveParameter curveParam = ((CurveTool)idrawObject_1).CurveParam;
                        double num10 = LineHelper.LineAngle(curveParam.CenterPoint, leadPoint_0.LiPointOnShape);
                        double num11 = BevelShapeHelper.Smethod11(idrawObject_1);
                        UnitPoint unitPoint_ = HitUtil.LineEndpointFloating(curveParam.CenterPoint, ConversionHelper.DegressToRadians(num10), curveParam.Radius + num11 + CommonConstants.MMScan, roundToWhole: false);
                        if (closeShapeTool_0.IsPointInside(unitPoint_))
                        {
                            num10 += 180.0;
                        }
                        double num12 = num6 / (Math.PI * 2.0 * num7) * 360.0;
                        UnitPoint unitPoint2 = HitUtil.LineEndpoint(leadPoint_0.LiPointOnShape, ConversionHelper.DegressToRadians(num10), num7, bool0: false);
                        double double_4 = num10 - num12 + 180.0;
                        leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint2, num7, double_4, bool0: true);
                        leadPoint_0.LeadInArcCenterPoint = unitPoint2;
                        leadPoint_0.LeadInLength = num6;
                        leadPoint_0.LeadInRadius = num7;
                    }
                    UpdatePiercingHole(leadPoint_0, configuration_0);
                    return true;
                }
                leadPoint_0.LeadInPoint = leadPoint_0.LiPointOnShape;
                leadPoint_0.LeadInArcCenterPoint = leadPoint_0.LiPointOnShape;
                return true;
            }
            leadPoint_0.IsLeadOutAsArcSelected = true;
            double num13 = MeasureLeadChord(idrawObject_0);
            double num14 = 3.0 * num;
            double num15 = 6.28 * num14;
            if (num13 > num15)
            {
                double extraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(idrawObject_1, leadPoint_0.Type);
                num13 = (1.5 * num) + extraOffsetDistance;
            }
            if (num13 != 0.0 && num14 != 0.0)
            {
                if (idrawObject_1 is LineTool lineEdge)
                {
                    double num16 = num13 / (Math.PI * 2.0 * num14) * 360.0;
                    UnitPoint unitPoint3 = HitUtil.LineEndpoint(leadPoint_0.LoPointOnShape, ConversionHelper.DegressToRadians(lineEdge.LineParam.Angle + 90.0), num14, bool0: false);
                    double num17 = LineHelper.LineAngle(unitPoint3, leadPoint_0.LoPointOnShape);
                    double double_5 = num17 + num16;
                    leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint3, num14, double_5, bool0: true);
                    leadPoint_0.LeadOutArcCenterPoint = unitPoint3;
                    leadPoint_0.LeadOutLength = num13;
                    leadPoint_0.LeadOutRadius = num14;
                }
                else if (idrawObject_1.ObjectType == CommonEnums.EShape.Curve)
                {
                    CurveParameter curveParam2 = ((CurveTool)idrawObject_1).CurveParam;
                    double num18 = LineHelper.LineAngle(curveParam2.CenterPoint, leadPoint_0.LoPointOnShape);
                    double num19 = BevelShapeHelper.Smethod11(idrawObject_1);
                    UnitPoint unitPoint_2 = HitUtil.LineEndpointFloating(curveParam2.CenterPoint, ConversionHelper.DegressToRadians(num18), curveParam2.Radius + num19 + CommonConstants.MMScan, roundToWhole: false);
                    if (closeShapeTool_0.IsPointInside(unitPoint_2))
                    {
                        num18 += 180.0;
                    }
                    double num20 = num13 / (Math.PI * 2.0 * num14) * 360.0;
                    UnitPoint unitPoint4 = HitUtil.LineEndpoint(leadPoint_0.LoPointOnShape, ConversionHelper.DegressToRadians(num18), num14, bool0: false);
                    double double_6 = num18 + num20 + 180.0;
                    leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint4, num14, double_6, bool0: true);
                    leadPoint_0.LeadOutArcCenterPoint = unitPoint4;
                    leadPoint_0.LeadOutLength = num13;
                    leadPoint_0.LeadOutRadius = num14;
                }
                return true;
            }
            leadPoint_0.LeadOutPoint = leadPoint_0.LoPointOnShape;
            leadPoint_0.LeadOutArcCenterPoint = leadPoint_0.LoPointOnShape;
            return true;
        }

        private static bool ConvertInnerMicroJointLead(CloseShapeTool? closeShapeTool_0, LeadPoint? leadPoint_0, IDrawObject? idrawObject_0, IDrawObject? idrawObject_1, bool bool_0)
        {
            if (closeShapeTool_0 == null)
            {
                return false;
            }
            if (leadPoint_0 == null)
            {
                return false;
            }
            if (idrawObject_0 == null)
            {
                return false;
            }
            if (idrawObject_1 == null)
            {
                return false;
            }
            Configuration configuration = Configuration.GetConfiguration();
            return bool_0
                ? ConvertInnerMicroJointLeadIn(closeShapeTool_0, leadPoint_0, idrawObject_0, idrawObject_1, configuration)
                : ConvertInnerMicroJointLeadOut(closeShapeTool_0, leadPoint_0, idrawObject_0, idrawObject_1, configuration);
        }

        private static bool ConvertInnerMicroJointLeadIn(CloseShapeTool closeShapeTool_0, LeadPoint leadPoint_0, IDrawObject idrawObject_0, IDrawObject idrawObject_1, Configuration configuration_0)
        {
            bool flag = true;
            if (idrawObject_0.ObjectType == CommonEnums.EShape.Line)
            {
                flag = false;
            }
            switch (idrawObject_1)
            {
                default:
                    return false;
                case CurveTool curve when curve.ObjectType == CommonEnums.EShape.Curve:
                    {
                        if (flag)
                        {
                            leadPoint_0.IsLeadInAsArcSelected = false;
                            double num7 = MeasureLeadChord(idrawObject_0);
                            LineTool lineSegmentFragmentFromCurve = ShapeHelper.GetLineSegmentFragmentFromCurve(curve, bool0: true);
                            double angle = lineSegmentFragmentFromCurve.LineParam.Angle;
                            double double_3 = angle + 90.0;
                            leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiPointOnShape, num7, double_3, bool0: true);
                            leadPoint_0.LeadInLength = num7;
                            leadPoint_0.LeadInAngle = LineHelper.LineAngle(leadPoint_0.LeadInPoint, leadPoint_0.LiPointOnShape);
                            UpdatePiercingHole(leadPoint_0, configuration_0);
                            return true;
                        }
                        leadPoint_0.IsLeadInAsArcSelected = true;
                        CurveTool curveTool = curve;
                        double num8 = MeasureLeadChord(idrawObject_0);
                        double double_4 = num8 * 5.0 / 6.28;
                        double_4 = LimitArcRadiusForSmallHole(double_4, curveTool);
                        double num9 = LineHelper.LineAngle(curveTool.CurveParam.CenterPoint, leadPoint_0.LiPointOnShape);
                        if (!closeShapeTool_0.IsPointInside(curveTool.CurveParam.CenterPoint))
                        {
                            num9 += 180.0;
                        }
                        leadPoint_0.LeadInRadius = double_4;
                        leadPoint_0.LeadInLength = num8;
                        bool flag2 = true;
                        while (num8 != 0.0 && double_4 != 0.0)
                        {
                            double num10 = num8 / (Math.PI * 2.0 * double_4) * 360.0;
                            UnitPoint unitPoint2 = HitUtil.LineEndpoint(leadPoint_0.LiPointOnShape, ConversionHelper.DegressToRadians(num9 + 180.0), double_4, bool0: false);
                            double double_5 = num9 - num10;
                            leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint2, double_4, double_5, bool0: true);
                            leadPoint_0.LeadInArcCenterPoint = unitPoint2;
                            leadPoint_0.LeadInRadius = double_4;
                            leadPoint_0.LeadInLength = num8;
                            if (!closeShapeTool_0.IsLeadPointValid(leadPoint_0.LeadInPoint, leadPoint_0.IsOuterLead) && flag2)
                            {
                                num9 += 180.0;
                                flag2 = false;
                                continue;
                            }
                            UpdatePiercingHole(leadPoint_0, configuration_0);
                            return true;
                        }
                        leadPoint_0.LeadInPoint = leadPoint_0.LiPointOnShape;
                        leadPoint_0.LeadInArcCenterPoint = leadPoint_0.LiPointOnShape;
                        return true;
                    }
                case LineTool lineTool:
                    {
                        if (flag)
                        {
                            leadPoint_0.IsLeadInAsArcSelected = false;
                            double num = MeasureLeadChord(idrawObject_0);
                            double shapeAngle = ShapeHelper.GetShapeAngle(idrawObject_1);
                            double double_ = shapeAngle + 90.0;
                            leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiPointOnShape, num, double_, bool0: true);
                            leadPoint_0.LeadInLength = num;
                            leadPoint_0.LeadInAngle = LineHelper.LineAngle(leadPoint_0.LeadInPoint, leadPoint_0.LiloPointOnShape);
                            UpdatePiercingHole(leadPoint_0, configuration_0);
                            return true;
                        }
                        leadPoint_0.IsLeadInAsArcSelected = true;
                        double num2 = MeasureLeadChord(idrawObject_0);
                        double num3 = num2 * 5.0 / 6.28;
                        double num4 = LineHelper.LineAngle(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint);
                        double num5 = num2 / (Math.PI * 2.0 * num3) * 360.0;
                        UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint_0.LiPointOnShape, ConversionHelper.DegressToRadians(num4 + 90.0), num3, bool0: false);
                        double num6 = LineHelper.LineAngle(unitPoint, leadPoint_0.LiPointOnShape);
                        if (num2 != 0.0 && num3 != 0.0)
                        {
                            double double_2 = num6 - num5;
                            leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, num3, double_2, bool0: true);
                            leadPoint_0.LeadInArcCenterPoint = unitPoint;
                            leadPoint_0.LeadInRadius = num3;
                            leadPoint_0.LeadInLength = num2;
                        }
                        else
                        {
                            leadPoint_0.LeadInPoint = leadPoint_0.LiPointOnShape;
                            leadPoint_0.LeadInArcCenterPoint = leadPoint_0.LiPointOnShape;
                        }
                        UpdatePiercingHole(leadPoint_0, configuration_0);
                        return true;
                    }
            }
        }

        private static bool ConvertInnerMicroJointLeadOut(CloseShapeTool closeShapeTool_0, LeadPoint leadPoint_0, IDrawObject idrawObject_0, IDrawObject idrawObject_1, Configuration configuration_0)
        {
            double num = LeadFormulas.Smethod1(configuration_0, bool_0: false);
            bool flag = true;
            if (idrawObject_0.ObjectType == CommonEnums.EShape.Line)
            {
                flag = false;
            }
            switch (idrawObject_1)
            {
                default:
                    return false;
                case CurveTool curve when curve.ObjectType == CommonEnums.EShape.Curve:
                    {
                        if (flag)
                        {
                            leadPoint_0.IsLeadOutAsArcSelected = false;
                            double num9 = MeasureLeadChord(idrawObject_0);
                            LineTool lineSegmentFragmentFromCurve = ShapeHelper.GetLineSegmentFragmentFromCurve(curve, bool0: false);
                            double angle = lineSegmentFragmentFromCurve.LineParam.Angle;
                            double double_3 = angle + 180.0 - 90.0;
                            leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_0.LoPointOnShape, num9, double_3, bool0: true);
                            leadPoint_0.LeadOutLength = num9;
                            leadPoint_0.LeadOutAngle = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, leadPoint_0.LeadOutPoint);
                            return true;
                        }
                        leadPoint_0.IsLeadOutAsArcSelected = true;
                        CurveTool curveTool = curve;
                        double num10 = MeasureLeadChord(idrawObject_0);
                        double double_4 = 3.0 * num;
                        double_4 = LimitArcRadiusForSmallHole(double_4, curveTool);
                        double num11 = 6.28 * double_4;
                        if (num10 > num11)
                        {
                            num10 = CommonConstants.MMScan;
                        }
                        double num12 = LineHelper.LineAngle(curveTool.CurveParam.CenterPoint, leadPoint_0.LoPointOnShape);
                        if (!closeShapeTool_0.IsPointInside(curveTool.CurveParam.CenterPoint))
                        {
                            num12 += 180.0;
                        }
                        leadPoint_0.LeadOutRadius = double_4;
                        leadPoint_0.LeadOutLength = num10;
                        bool flag2 = true;
                        while (num10 != 0.0 && double_4 != 0.0)
                        {
                            double num13 = num10 / (Math.PI * 2.0 * double_4) * 360.0;
                            UnitPoint unitPoint2 = HitUtil.LineEndpoint(leadPoint_0.LoPointOnShape, ConversionHelper.DegressToRadians(num12 + 180.0), double_4, bool0: false);
                            double double_5 = num12 + num13;
                            leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint2, double_4, double_5, bool0: true);
                            leadPoint_0.LeadOutArcCenterPoint = unitPoint2;
                            leadPoint_0.LeadOutRadius = double_4;
                            leadPoint_0.LeadOutLength = num10;
                            if (!closeShapeTool_0.IsLeadPointValid(leadPoint_0.LeadInPoint, leadPoint_0.IsOuterLead) && flag2)
                            {
                                num12 += 180.0;
                                flag2 = false;
                                continue;
                            }
                            return true;
                        }
                        leadPoint_0.LeadOutPoint = leadPoint_0.LoPointOnShape;
                        leadPoint_0.LeadOutArcCenterPoint = leadPoint_0.LoPointOnShape;
                        return true;
                    }
                case LineTool lineTool:
                    {
                        if (flag)
                        {
                            leadPoint_0.IsLeadOutAsArcSelected = false;
                            double num2 = MeasureLeadChord(idrawObject_0);
                            double shapeAngle = ShapeHelper.GetShapeAngle(idrawObject_1);
                            double double_ = shapeAngle + 180.0 - 90.0;
                            leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_0.LoPointOnShape, num2, double_, bool0: true);
                            leadPoint_0.LeadOutLength = num2;
                            leadPoint_0.LeadOutAngle = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, leadPoint_0.LeadOutPoint);
                            return true;
                        }
                        leadPoint_0.IsLeadOutAsArcSelected = true;
                        double num3 = MeasureLeadChord(idrawObject_0);
                        double num4 = 3.0 * num;
                        double num5 = 6.28 * num4;
                        if (num3 > num5)
                        {
                            num3 = CommonConstants.MMScan;
                        }
                        double num6 = LineHelper.LineAngle(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint);
                        double num7 = num3 / (Math.PI * 2.0 * num4) * 360.0;
                        UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint_0.LoPointOnShape, ConversionHelper.DegressToRadians(num6 + 90.0), num4, bool0: false);
                        double num8 = LineHelper.LineAngle(unitPoint, leadPoint_0.LoPointOnShape);
                        if (num3 != 0.0 && num4 != 0.0)
                        {
                            double double_2 = num8 + num7;
                            leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint, num4, double_2, bool0: true);
                            leadPoint_0.LeadOutArcCenterPoint = unitPoint;
                            leadPoint_0.LeadOutRadius = num4;
                            leadPoint_0.LeadOutLength = num3;
                        }
                        else
                        {
                            leadPoint_0.LeadOutPoint = leadPoint_0.LoPointOnShape;
                            leadPoint_0.LeadOutArcCenterPoint = leadPoint_0.LoPointOnShape;
                        }
                        return true;
                    }
            }
        }

        private static bool ConvertLeadWithSettings(CloseShapeTool closeShapeTool_0, LeadPoint leadPoint_0, IDrawObject idrawObject_0, IDrawObject idrawObject_1, LeadSettings leadSettings_0, bool bool_0, bool bool_1, bool bool_2)
        {
            Configuration configuration = Configuration.GetConfiguration();
            if (bool_0)
            {
                if (idrawObject_0 is LineTool lineTool)
                {
                    double double_ = leadSettings_0.OuterLeadInArcLength;
                    double num = leadSettings_0.OuterLeadInArcRadius;
                    if (!bool_1)
                    {
                        double_ = leadSettings_0.InnerLeadInArcLength;
                        num = leadSettings_0.InnerLeadInArcRadius;
                    }
                    if (bool_2)
                    {
                        double num2 = 6.28 * num;
                        double length = lineTool.LineParam.Length;
                        if (length < num2)
                        {
                            double_ = length;
                        }
                    }
                    return PlaceArcLeadIn(closeShapeTool_0, leadPoint_0, idrawObject_1, double_, num, bool_1, configuration);
                }
                if (idrawObject_0.ObjectType == CommonEnums.EShape.Arc)
                {
                    ArcTool arcTool = (ArcTool)idrawObject_0;
                    double double_2 = leadSettings_0.OuterLeadInLength;
                    double double_3 = leadSettings_0.OuterLeadInAngle;
                    if (!bool_1)
                    {
                        double_2 = leadSettings_0.InnerLeadInLength;
                        double_3 = leadSettings_0.InnerLeadInAngle;
                    }
                    if (bool_2)
                    {
                        double_2 = ArcHelper.GetArcLenght(arcTool.ArcParam);
                    }
                    return PlaceLineLeadIn(closeShapeTool_0, leadPoint_0, idrawObject_1, double_2, double_3, bool_1, configuration);
                }
            }
            else
            {
                if (idrawObject_0 is LineTool lineTool2)
                {
                    double double_4 = leadSettings_0.OuterLeadOutArcLength;
                    double num3 = leadSettings_0.OuterLeadOutArcRadius;
                    if (!bool_1)
                    {
                        double_4 = leadSettings_0.InnerLeadOutArcLength;
                        num3 = leadSettings_0.InnerLeadOutArcRadius;
                    }
                    if (bool_2)
                    {
                        double num4 = 6.28 * num3;
                        double length2 = lineTool2.LineParam.Length;
                        if (length2 < num4)
                        {
                            double_4 = length2;
                        }
                    }
                    return PlaceArcLeadOut(closeShapeTool_0, leadPoint_0, idrawObject_1, double_4, num3, bool_1);
                }
                if (idrawObject_0.ObjectType == CommonEnums.EShape.Arc)
                {
                    ArcTool arcTool2 = (ArcTool)idrawObject_0;
                    double double_5 = leadSettings_0.OuterLeadOutLength;
                    double double_6 = leadSettings_0.OuterLeadOutAngle;
                    if (!bool_1)
                    {
                        double_5 = leadSettings_0.InnerLeadOutLength;
                        double_6 = leadSettings_0.InnerLeadOutAngle;
                    }
                    if (bool_2)
                    {
                        double_5 = ArcHelper.GetArcLenght(arcTool2.ArcParam);
                    }
                    return PlaceLineLeadOut(closeShapeTool_0, leadPoint_0, idrawObject_1, double_5, double_6, bool_1);
                }
            }
            return false;
        }

        private static bool PlaceArcLeadIn(CloseShapeTool closeShapeTool_0, LeadPoint leadPoint_0, IDrawObject idrawObject_0, double double_0, double double_1, bool bool_0, Configuration configuration_0)
        {
            if (double_0 != 0.0 && double_1 != 0.0)
            {
                leadPoint_0.IsLeadInAsArcSelected = true;
                UnitPoint unitPoint = leadPoint_0.LiloPointOnShape;
                if (leadPoint_0.IsLiloPointOnShapeDifferent)
                {
                    unitPoint = leadPoint_0.LiPointOnShape;
                }
                if (idrawObject_0.ObjectType == CommonEnums.EShape.Line)
                {
                    double shapeAngle = ShapeHelper.GetShapeAngle(idrawObject_0);
                    double num = double_0 / (Math.PI * 2.0 * double_1) * 360.0;
                    UnitPoint unitPoint2 = HitUtil.LineEndpoint(unitPoint, ConversionHelper.DegressToRadians(shapeAngle + 90.0), double_1, bool0: false);
                    double num2 = LineHelper.LineAngle(unitPoint2, unitPoint);
                    double double_2 = num2 - num;
                    leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint2, double_1, double_2, bool0: true);
                    leadPoint_0.LeadInArcCenterPoint = unitPoint2;
                    leadPoint_0.LeadInRadius = double_1;
                    leadPoint_0.LeadInLength = double_0;
                }
                else if (idrawObject_0.ObjectType == CommonEnums.EShape.Curve)
                {
                    CurveTool curveTool = (CurveTool)idrawObject_0;
                    double num3 = double_0 / (Math.PI * 2.0 * double_1) * 360.0;
                    double num4 = LineHelper.LineAngle(curveTool.CurveParam.CenterPoint, unitPoint);
                    if (!ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool_0, curveTool))
                    {
                        num4 = LineHelper.LineAngle(unitPoint, curveTool.CurveParam.CenterPoint);
                    }
                    UnitPoint unitPoint3 = HitUtil.LineEndpoint(unitPoint, bool_0 ? ConversionHelper.DegressToRadians(num4) : ConversionHelper.DegressToRadians(num4 + 180.0), double_1, bool0: false);
                    double double_3 = bool_0 ? (num4 - num3 + 180.0) : (num4 - num3);
                    leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint3, double_1, double_3, bool0: true);
                    leadPoint_0.LeadInArcCenterPoint = unitPoint3;
                    leadPoint_0.LeadInRadius = double_1;
                    leadPoint_0.LeadInLength = double_0;
                }
                UpdatePiercingHole(leadPoint_0, configuration_0);
                return true;
            }
            return false;
        }

        private static bool PlaceLineLeadIn(CloseShapeTool closeShapeTool_0, LeadPoint leadPoint_0, IDrawObject idrawObject_0, double double_0, double double_1, bool bool_0, Configuration configuration_0)
        {
            if (double_0 == 0.0)
            {
                return false;
            }
            leadPoint_0.IsLeadInAsArcSelected = false;
            UnitPoint unitPoint = leadPoint_0.LiloPointOnShape;
            if (leadPoint_0.IsLiloPointOnShapeDifferent)
            {
                unitPoint = leadPoint_0.LiPointOnShape;
            }
            if (idrawObject_0.ObjectType == CommonEnums.EShape.Line)
            {
                double shapeAngle = ShapeHelper.GetShapeAngle(idrawObject_0);
                double double_2 = shapeAngle + 180.0 - double_1;
                leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, double_0, double_2, bool0: true);
                leadPoint_0.LeadInLength = double_0;
                leadPoint_0.LeadInAngle = double_1;
            }
            else if (idrawObject_0.ObjectType == CommonEnums.EShape.Curve)
            {
                CurveTool curveTool = (CurveTool)idrawObject_0;
                double num = LineHelper.LineAngle(curveTool.CurveParam.CenterPoint, unitPoint);
                if (!ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool_0, curveTool))
                {
                    num = LineHelper.LineAngle(unitPoint, curveTool.CurveParam.CenterPoint);
                }
                double num2;
                num2 = (!bool_0) ? (num - 90.0 - double_1) : (num + 90.0 - double_1);
                leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, double_0, num2, bool0: true);
                leadPoint_0.LeadInLength = double_0;
                leadPoint_0.LeadInAngle = double_1;
            }
            UpdatePiercingHole(leadPoint_0, configuration_0);
            return true;
        }

        private static bool PlaceArcLeadOut(CloseShapeTool closeShapeTool_0, LeadPoint leadPoint_0, IDrawObject idrawObject_0, double double_0, double double_1, bool bool_0)
        {
            if (double_0 != 0.0 && double_1 != 0.0)
            {
                leadPoint_0.IsLeadOutAsArcSelected = true;
                UnitPoint unitPoint = leadPoint_0.LiloPointOnShape;
                if (leadPoint_0.IsLiloPointOnShapeDifferent)
                {
                    unitPoint = leadPoint_0.LoPointOnShape;
                }
                if (idrawObject_0.ObjectType == CommonEnums.EShape.Line)
                {
                    double shapeAngle = ShapeHelper.GetShapeAngle(idrawObject_0);
                    double num = double_0 / (Math.PI * 2.0 * double_1) * 360.0;
                    UnitPoint unitPoint2 = HitUtil.LineEndpoint(unitPoint, ConversionHelper.DegressToRadians(shapeAngle + 90.0), double_1, bool0: false);
                    double num2 = LineHelper.LineAngle(unitPoint2, unitPoint);
                    double double_2 = num2 + num;
                    leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint2, double_1, double_2, bool0: true);
                    leadPoint_0.LeadOutArcCenterPoint = unitPoint2;
                    leadPoint_0.LeadOutRadius = double_1;
                    leadPoint_0.LeadOutLength = double_0;
                }
                else if (idrawObject_0.ObjectType == CommonEnums.EShape.Curve)
                {
                    CurveTool curveTool = (CurveTool)idrawObject_0;
                    double num3 = double_0 / (Math.PI * 2.0 * double_1) * 360.0;
                    double num4 = LineHelper.LineAngle(curveTool.CurveParam.CenterPoint, unitPoint);
                    if (!ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool_0, curveTool))
                    {
                        num4 = LineHelper.LineAngle(unitPoint, curveTool.CurveParam.CenterPoint);
                    }
                    UnitPoint unitPoint3 = HitUtil.LineEndpoint(unitPoint, bool_0 ? ConversionHelper.DegressToRadians(num4) : ConversionHelper.DegressToRadians(num4 + 180.0), double_1, bool0: false);
                    double double_3 = bool_0 ? (num4 + num3 + 180.0) : (num4 + num3);
                    leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint3, double_1, double_3, bool0: true);
                    leadPoint_0.LeadOutArcCenterPoint = unitPoint3;
                    leadPoint_0.LeadOutRadius = double_1;
                    leadPoint_0.LeadOutLength = double_0;
                }
                return true;
            }
            return false;
        }

        private static bool PlaceLineLeadOut(CloseShapeTool closeShapeTool_0, LeadPoint leadPoint_0, IDrawObject idrawObject_0, double double_0, double double_1, bool bool_0)
        {
            if (double_0 == 0.0)
            {
                return false;
            }
            leadPoint_0.IsLeadOutAsArcSelected = false;
            UnitPoint unitPoint = leadPoint_0.LiloPointOnShape;
            if (leadPoint_0.IsLiloPointOnShapeDifferent)
            {
                unitPoint = leadPoint_0.LoPointOnShape;
            }
            if (idrawObject_0.ObjectType == CommonEnums.EShape.Line)
            {
                double shapeAngle = ShapeHelper.GetShapeAngle(idrawObject_0);
                double num = shapeAngle + double_1;
                leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint, double_0, num, bool0: true);
                leadPoint_0.LeadOutLength = double_0;
                leadPoint_0.LeadOutAngle = num;
            }
            else if (idrawObject_0.ObjectType == CommonEnums.EShape.Curve)
            {
                CurveTool curveTool = (CurveTool)idrawObject_0;
                double num2 = LineHelper.LineAngle(curveTool.CurveParam.CenterPoint, unitPoint);
                if (!ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool_0, curveTool))
                {
                    num2 = LineHelper.LineAngle(unitPoint, curveTool.CurveParam.CenterPoint);
                }
                double num3;
                num3 = (!bool_0) ? (num2 + 90.0 + double_1) : (num2 - 90.0 + double_1);
                leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint, double_0, num3, bool0: true);
                leadPoint_0.LeadOutLength = double_0;
                leadPoint_0.LeadOutAngle = num3;
            }
            return true;
        }

        private static bool ConvertOuterCutEdgeLead(CutEdgeNotCutEdgeLeadPoint? cutEdgeNotCutEdgeLeadPoint_0, IDrawObject? idrawObject_0, IDrawObject? idrawObject_1, bool bool_0)
        {
            if (cutEdgeNotCutEdgeLeadPoint_0 == null || idrawObject_0 == null)
            {
                return false;
            }

            Configuration configuration = Configuration.GetConfiguration();
            return idrawObject_1 switch
            {
                CurveTool curve => ConvertOuterCutEdgeLeadOnCurve(cutEdgeNotCutEdgeLeadPoint_0, idrawObject_0, curve, configuration, bool_0),
                LineTool line => ConvertOuterCutEdgeLeadOnLine(cutEdgeNotCutEdgeLeadPoint_0, idrawObject_0, line, configuration, bool_0),
                _ => false
            };
        }

        private static bool ConvertOuterCutEdgeLeadOnLine(CutEdgeNotCutEdgeLeadPoint cutEdgeNotCutEdgeLeadPoint_0, IDrawObject idrawObject_0, LineTool lineTool_0, Configuration configuration_0, bool bool_0)
        {
            double num = LeadFormulas.Smethod1(configuration_0, bool_0: true);
            if (idrawObject_0.ObjectType != CommonEnums.EShape.Line)
            {
                if (bool_0)
                {
                    cutEdgeNotCutEdgeLeadPoint_0.IsLeadInAsArcSelected = false;
                    double num2 = LineHelper.LineAngle(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint);
                    double num3 = MeasureLeadChord(idrawObject_0);
                    double double_ = num2 + 180.0;
                    cutEdgeNotCutEdgeLeadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(cutEdgeNotCutEdgeLeadPoint_0.LiPointOnShape, num3, double_, bool0: true);
                    cutEdgeNotCutEdgeLeadPoint_0.LeadInLength = num3;
                    cutEdgeNotCutEdgeLeadPoint_0.LeadInAngle = LineHelper.LineAngle(cutEdgeNotCutEdgeLeadPoint_0.LeadInPoint, cutEdgeNotCutEdgeLeadPoint_0.LiPointOnShape);
                    UpdatePiercingHole(cutEdgeNotCutEdgeLeadPoint_0, configuration_0);
                    return true;
                }
                cutEdgeNotCutEdgeLeadPoint_0.IsLeadOutAsArcSelected = false;
                double num4 = LineHelper.LineAngle(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint);
                double num5 = MeasureLeadChord(idrawObject_0);
                double double_2 = num4;
                cutEdgeNotCutEdgeLeadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(cutEdgeNotCutEdgeLeadPoint_0.LoPointOnShape, num5, double_2, bool0: true);
                cutEdgeNotCutEdgeLeadPoint_0.LeadOutLength = num5;
                cutEdgeNotCutEdgeLeadPoint_0.LeadOutAngle = LineHelper.LineAngle(cutEdgeNotCutEdgeLeadPoint_0.LoPointOnShape, cutEdgeNotCutEdgeLeadPoint_0.LeadOutPoint);
                return true;
            }
            if (bool_0)
            {
                cutEdgeNotCutEdgeLeadPoint_0.IsLeadInAsArcSelected = true;
                double num6 = LineHelper.LineAngle(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint);
                double num7 = MeasureLeadChord(idrawObject_0);
                double num8 = 3.0 * num;
                double num9 = 6.28 * num8;
                if (num7 > num9)
                {
                    double extraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(lineTool_0, cutEdgeNotCutEdgeLeadPoint_0.Type);
                    num7 = (2.0 * num) + extraOffsetDistance;
                }
                double num10 = num7 / (Math.PI * 2.0 * num8) * 360.0;
                UnitPoint unitPoint = HitUtil.LineEndpoint(cutEdgeNotCutEdgeLeadPoint_0.LiPointOnShape, ConversionHelper.DegressToRadians(num6 + 90.0), num8, bool0: false);
                double num11 = LineHelper.LineAngle(unitPoint, cutEdgeNotCutEdgeLeadPoint_0.LiPointOnShape) - num10;
                cutEdgeNotCutEdgeLeadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, num8, num11, bool0: true);
                cutEdgeNotCutEdgeLeadPoint_0.LeadInArcCenterPoint = unitPoint;
                cutEdgeNotCutEdgeLeadPoint_0.LeadInLength = num7;
                cutEdgeNotCutEdgeLeadPoint_0.LeadInRadius = num8;
                cutEdgeNotCutEdgeLeadPoint_0.LeadInAngle = num11;
                UpdatePiercingHole(cutEdgeNotCutEdgeLeadPoint_0, configuration_0);
                return true;
            }
            cutEdgeNotCutEdgeLeadPoint_0.IsLeadOutAsArcSelected = true;
            double num12 = LineHelper.LineAngle(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint);
            double num13 = MeasureLeadChord(idrawObject_0);
            double num14 = 3.0 * num;
            double num15 = 6.28 * num14;
            if (num13 > num15)
            {
                double extraOffsetDistance2 = LeadStrategyHelper.GetExtraOffsetDistance(lineTool_0, cutEdgeNotCutEdgeLeadPoint_0.Type);
                num13 = num + extraOffsetDistance2;
            }
            double num16 = num13 / (Math.PI * 2.0 * num14) * 360.0;
            UnitPoint unitPoint2 = HitUtil.LineEndpoint(cutEdgeNotCutEdgeLeadPoint_0.LoPointOnShape, ConversionHelper.DegressToRadians(num12 + 90.0), num14, bool0: false);
            double num17 = LineHelper.LineAngle(unitPoint2, cutEdgeNotCutEdgeLeadPoint_0.LoPointOnShape) + num16;
            cutEdgeNotCutEdgeLeadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint2, num14, num17, bool0: true);
            cutEdgeNotCutEdgeLeadPoint_0.LeadOutArcCenterPoint = unitPoint2;
            cutEdgeNotCutEdgeLeadPoint_0.LeadOutLength = num13;
            cutEdgeNotCutEdgeLeadPoint_0.LeadOutRadius = num14;
            cutEdgeNotCutEdgeLeadPoint_0.LeadOutAngle = num17;
            return true;
        }

        private static bool ConvertOuterCutEdgeLeadOnCurve(CutEdgeNotCutEdgeLeadPoint cutEdgeNotCutEdgeLeadPoint_0, IDrawObject idrawObject_0, CurveTool curveTool_0, Configuration configuration_0, bool bool_0)
        {
            double num = LeadFormulas.Smethod1(configuration_0, bool_0: true);
            bool flag = true;
            if (idrawObject_0.ObjectType is CommonEnums.EShape.Arc or CommonEnums.EShape.Curve)
            {
                flag = false;
            }
            if (flag)
            {
                if (bool_0)
                {
                    cutEdgeNotCutEdgeLeadPoint_0.IsLeadInAsArcSelected = true;
                    _ = LeadStrategyHelper.GetExtraOffsetDistance(curveTool_0, cutEdgeNotCutEdgeLeadPoint_0.Type);
                    double num2 = MeasureLeadChord(idrawObject_0);
                    double num3 = num2 * 5.0 / 6.28;
                    double num4 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, cutEdgeNotCutEdgeLeadPoint_0.LiPointOnShape);
                    CloseShapeTool? originalSideCloseShape = cutEdgeNotCutEdgeLeadPoint_0.OriginalSideCloseShape;
                    IDrawObject originalSideObject = cutEdgeNotCutEdgeLeadPoint_0.GetOriginalSideObject(curveTool_0);
                    if (originalSideObject.ObjectType == CommonEnums.EShape.Curve)
                    {
                        if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape, (CurveTool)originalSideObject))
                        {
                            num4 = LineHelper.LineAngle(cutEdgeNotCutEdgeLeadPoint_0.LiPointOnShape, curveTool_0.CurveParam.CenterPoint);
                        }
                    }
                    else if (originalSideObject.ObjectType == CommonEnums.EShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape, originalSideObject as ArcTool))
                    {
                        num4 = LineHelper.LineAngle(cutEdgeNotCutEdgeLeadPoint_0.LiPointOnShape, curveTool_0.CurveParam.CenterPoint);
                    }
                    double num5 = num2 / (Math.PI * 2.0 * num3) * 360.0;
                    UnitPoint unitPoint = HitUtil.LineEndpoint(cutEdgeNotCutEdgeLeadPoint_0.LiPointOnShape, ConversionHelper.DegressToRadians(num4), num3, bool0: false);
                    double num6 = num4 - num5 + 180.0;
                    cutEdgeNotCutEdgeLeadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, num3, num6, bool0: true);
                    cutEdgeNotCutEdgeLeadPoint_0.LeadInArcCenterPoint = unitPoint;
                    cutEdgeNotCutEdgeLeadPoint_0.LeadInLength = num2;
                    cutEdgeNotCutEdgeLeadPoint_0.LeadInRadius = num3;
                    cutEdgeNotCutEdgeLeadPoint_0.LeadInAngle = num6;
                    UpdatePiercingHole(cutEdgeNotCutEdgeLeadPoint_0, configuration_0);
                    return true;
                }
                cutEdgeNotCutEdgeLeadPoint_0.IsLeadOutAsArcSelected = true;
                double num7 = MeasureLeadChord(idrawObject_0);
                double num8 = 3.0 * num;
                double num9 = 6.28 * num8;
                if (num7 > num9)
                {
                    double extraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(curveTool_0, cutEdgeNotCutEdgeLeadPoint_0.Type);
                    num7 = (1.5 * num) + extraOffsetDistance;
                }
                double num10 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, cutEdgeNotCutEdgeLeadPoint_0.LoPointOnShape);
                CloseShapeTool? originalSideCloseShape2 = cutEdgeNotCutEdgeLeadPoint_0.OriginalSideCloseShape;
                IDrawObject originalSideObject2 = cutEdgeNotCutEdgeLeadPoint_0.GetOriginalSideObject(curveTool_0);
                if (originalSideObject2.ObjectType == CommonEnums.EShape.Curve)
                {
                    if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape2, (CurveTool)originalSideObject2))
                    {
                        num10 = LineHelper.LineAngle(cutEdgeNotCutEdgeLeadPoint_0.LoPointOnShape, curveTool_0.CurveParam.CenterPoint);
                    }
                }
                else if (originalSideObject2.ObjectType == CommonEnums.EShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape2, originalSideObject2 as ArcTool))
                {
                    num10 = LineHelper.LineAngle(cutEdgeNotCutEdgeLeadPoint_0.LoPointOnShape, curveTool_0.CurveParam.CenterPoint);
                }
                double num11 = num7 / (Math.PI * 2.0 * num8) * 360.0;
                UnitPoint unitPoint2 = HitUtil.LineEndpoint(cutEdgeNotCutEdgeLeadPoint_0.LoPointOnShape, ConversionHelper.DegressToRadians(num10), num8, bool0: false);
                double num12 = num10 + num11 + 180.0;
                cutEdgeNotCutEdgeLeadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint2, num8, num12, bool0: true);
                cutEdgeNotCutEdgeLeadPoint_0.LeadOutArcCenterPoint = unitPoint2;
                cutEdgeNotCutEdgeLeadPoint_0.LeadOutLength = num7;
                cutEdgeNotCutEdgeLeadPoint_0.LeadOutRadius = num8;
                cutEdgeNotCutEdgeLeadPoint_0.LeadOutAngle = num12;
                return true;
            }
            if (bool_0)
            {
                cutEdgeNotCutEdgeLeadPoint_0.IsLeadInAsArcSelected = false;
                double num13 = MeasureLeadChord(idrawObject_0);
                double num14 = LineHelper.LineAngle(cutEdgeNotCutEdgeLeadPoint_0.LiPointOnShape, cutEdgeNotCutEdgeLeadPoint_0.LeadInPoint);
                double double_ = num14;
                cutEdgeNotCutEdgeLeadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(cutEdgeNotCutEdgeLeadPoint_0.LiPointOnShape, num13, double_, bool0: true);
                cutEdgeNotCutEdgeLeadPoint_0.LeadInLength = num13;
                cutEdgeNotCutEdgeLeadPoint_0.LeadInAngle = LineHelper.LineAngle(cutEdgeNotCutEdgeLeadPoint_0.LeadInPoint, cutEdgeNotCutEdgeLeadPoint_0.LiloPointOnShape);
                UpdatePiercingHole(cutEdgeNotCutEdgeLeadPoint_0, configuration_0);
                return true;
            }
            cutEdgeNotCutEdgeLeadPoint_0.IsLeadOutAsArcSelected = false;
            double num15 = MeasureLeadChord(idrawObject_0);
            double num16 = LineHelper.LineAngle(cutEdgeNotCutEdgeLeadPoint_0.LoPointOnShape, cutEdgeNotCutEdgeLeadPoint_0.LeadOutPoint);
            double double_2 = num16;
            cutEdgeNotCutEdgeLeadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(cutEdgeNotCutEdgeLeadPoint_0.LoPointOnShape, num15, double_2, bool0: true);
            cutEdgeNotCutEdgeLeadPoint_0.LeadOutLength = num15;
            cutEdgeNotCutEdgeLeadPoint_0.LeadOutAngle = LineHelper.LineAngle(cutEdgeNotCutEdgeLeadPoint_0.LeadOutPoint, cutEdgeNotCutEdgeLeadPoint_0.LiloPointOnShape);
            return true;
        }

        private static bool ConvertInnerCutEdgeLead(CutEdgeNotCutEdgeLeadPoint? cutEdgeNotCutEdgeLeadPoint_0, IDrawObject? idrawObject_0, IDrawObject? idrawObject_1, bool bool_0)
        {
            if (cutEdgeNotCutEdgeLeadPoint_0 == null || idrawObject_0 == null)
            {
                return false;
            }

            Configuration configuration = Configuration.GetConfiguration();
            return idrawObject_1 switch
            {
                CurveTool curve => ConvertInnerCutEdgeLeadOnCurve(cutEdgeNotCutEdgeLeadPoint_0, idrawObject_0, curve, configuration, bool_0),
                LineTool line => ConvertInnerCutEdgeLeadOnLine(cutEdgeNotCutEdgeLeadPoint_0, idrawObject_0, line, configuration, bool_0),
                _ => false
            };
        }

        private static bool ConvertInnerCutEdgeLeadOnLine(CutEdgeNotCutEdgeLeadPoint cutEdgeNotCutEdgeLeadPoint_0, IDrawObject idrawObject_0, LineTool lineTool_0, Configuration configuration_0, bool bool_0)
        {
            double num = LeadFormulas.Smethod1(configuration_0, bool_0: false);
            bool flag = true;
            if (idrawObject_0.ObjectType is CommonEnums.EShape.Arc or CommonEnums.EShape.Curve)
            {
                flag = false;
            }
            if (flag)
            {
                if (bool_0)
                {
                    cutEdgeNotCutEdgeLeadPoint_0.IsLeadInAsArcSelected = true;
                    double extraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(lineTool_0, cutEdgeNotCutEdgeLeadPoint_0.Type);
                    double num2 = 3.0 * num;
                    double num3 = (num2 * 2.0 * 3.14 / 5.0) + extraOffsetDistance;
                    double shapeAngle = ShapeHelper.GetShapeAngle(lineTool_0);
                    double num4 = num3 / (Math.PI * 2.0 * num2) * 360.0;
                    UnitPoint unitPoint = HitUtil.LineEndpoint(cutEdgeNotCutEdgeLeadPoint_0.LiPointOnShape, ConversionHelper.DegressToRadians(shapeAngle + 90.0), num2, bool0: false);
                    double num5 = LineHelper.LineAngle(unitPoint, cutEdgeNotCutEdgeLeadPoint_0.LiPointOnShape);
                    double num6 = num5 - num4;
                    cutEdgeNotCutEdgeLeadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, num2, num6, bool0: true);
                    cutEdgeNotCutEdgeLeadPoint_0.LeadInArcCenterPoint = unitPoint;
                    cutEdgeNotCutEdgeLeadPoint_0.LeadInLength = num3;
                    cutEdgeNotCutEdgeLeadPoint_0.LeadInRadius = num2;
                    cutEdgeNotCutEdgeLeadPoint_0.LeadInAngle = num6;
                    UpdatePiercingHole(cutEdgeNotCutEdgeLeadPoint_0, configuration_0);
                    return true;
                }
                return false;
            }
            if (bool_0)
            {
                cutEdgeNotCutEdgeLeadPoint_0.IsLeadInAsArcSelected = false;
                double num7 = LineHelper.LineAngle(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint);
                double num8 = MeasureLeadChord(idrawObject_0);
                double num9 = num8 * 5.0 / 6.28;
                double num10 = num8 / (Math.PI * 2.0 * num9) * 360.0;
                UnitPoint unitPoint2 = HitUtil.LineEndpoint(cutEdgeNotCutEdgeLeadPoint_0.LiPointOnShape, ConversionHelper.DegressToRadians(num7 + 90.0), num9, bool0: false);
                _ = LineHelper.LineAngle(unitPoint2, cutEdgeNotCutEdgeLeadPoint_0.LiPointOnShape) - num10;
                double num11 = num7 + 90.0;
                cutEdgeNotCutEdgeLeadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint2, num9, num11, bool0: true);
                cutEdgeNotCutEdgeLeadPoint_0.LeadInArcCenterPoint = unitPoint2;
                cutEdgeNotCutEdgeLeadPoint_0.LeadInLength = num8;
                cutEdgeNotCutEdgeLeadPoint_0.LeadInRadius = num9;
                cutEdgeNotCutEdgeLeadPoint_0.LeadInAngle = num11;
                UpdatePiercingHole(cutEdgeNotCutEdgeLeadPoint_0, configuration_0);
                return true;
            }
            return false;
        }

        private static bool ConvertInnerCutEdgeLeadOnCurve(CutEdgeNotCutEdgeLeadPoint cutEdgeNotCutEdgeLeadPoint_0, IDrawObject idrawObject_0, CurveTool curveTool_0, Configuration configuration_0, bool bool_0)
        {
            double num = LeadFormulas.Smethod1(configuration_0, bool_0: false);
            bool flag = true;
            if (idrawObject_0.ObjectType is CommonEnums.EShape.Arc or CommonEnums.EShape.Curve)
            {
                flag = false;
            }
            if (flag)
            {
                if (bool_0)
                {
                    cutEdgeNotCutEdgeLeadPoint_0.IsLeadInAsArcSelected = true;
                    double extraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(curveTool_0, cutEdgeNotCutEdgeLeadPoint_0.Type);
                    double num2 = 3.0 * num;
                    double num3 = (num2 * 2.0 * 3.14 / 5.0) + extraOffsetDistance;
                    double num4 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, cutEdgeNotCutEdgeLeadPoint_0.LiPointOnShape);
                    num4 += 180.0;
                    CloseShapeTool? originalSideCloseShape = cutEdgeNotCutEdgeLeadPoint_0.OriginalSideCloseShape;
                    IDrawObject originalSideObject = cutEdgeNotCutEdgeLeadPoint_0.GetOriginalSideObject(curveTool_0);
                    if (originalSideObject.ObjectType == CommonEnums.EShape.Curve)
                    {
                        if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape, (CurveTool)originalSideObject))
                        {
                            num4 = LineHelper.LineAngle(cutEdgeNotCutEdgeLeadPoint_0.LiPointOnShape, curveTool_0.CurveParam.CenterPoint);
                        }
                    }
                    else if (originalSideObject.ObjectType == CommonEnums.EShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape, originalSideObject as ArcTool))
                    {
                        num4 = LineHelper.LineAngle(cutEdgeNotCutEdgeLeadPoint_0.LiPointOnShape, curveTool_0.CurveParam.CenterPoint);
                    }
                    double num5 = num3 / (Math.PI * 2.0 * num2) * 360.0;
                    UnitPoint unitPoint = HitUtil.LineEndpoint(cutEdgeNotCutEdgeLeadPoint_0.LiPointOnShape, ConversionHelper.DegressToRadians(num4), num2, bool0: false);
                    double num6 = num4 - num5 + 180.0;
                    cutEdgeNotCutEdgeLeadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, num2, num6, bool0: true);
                    cutEdgeNotCutEdgeLeadPoint_0.LeadInArcCenterPoint = unitPoint;
                    cutEdgeNotCutEdgeLeadPoint_0.LeadInLength = num3;
                    cutEdgeNotCutEdgeLeadPoint_0.LeadInRadius = num2;
                    cutEdgeNotCutEdgeLeadPoint_0.LeadInAngle = num6;
                    UpdatePiercingHole(cutEdgeNotCutEdgeLeadPoint_0, configuration_0);
                    return true;
                }
                return false;
            }
            if (bool_0)
            {
                LineTool lineSegmentFragmentFromCurve = ShapeHelper.GetLineSegmentFragmentFromCurve(curveTool_0, bool0: true);
                cutEdgeNotCutEdgeLeadPoint_0.IsLeadInAsArcSelected = false;
                double num7 = MeasureLeadChord(idrawObject_0);
                _ = LineHelper.LineAngle(cutEdgeNotCutEdgeLeadPoint_0.LiPointOnShape, cutEdgeNotCutEdgeLeadPoint_0.LeadInPoint);
                double double_ = lineSegmentFragmentFromCurve.LineParam.Angle + 90.0;
                cutEdgeNotCutEdgeLeadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(cutEdgeNotCutEdgeLeadPoint_0.LiPointOnShape, num7, double_, bool0: true);
                cutEdgeNotCutEdgeLeadPoint_0.LeadInLength = num7;
                cutEdgeNotCutEdgeLeadPoint_0.LeadInAngle = LineHelper.LineAngle(cutEdgeNotCutEdgeLeadPoint_0.LeadInPoint, cutEdgeNotCutEdgeLeadPoint_0.LiloPointOnShape);
                UpdatePiercingHole(cutEdgeNotCutEdgeLeadPoint_0, configuration_0);
                return true;
            }
            return false;
        }

        private static void UpdatePiercingHole(LeadPoint leadPoint_0, Configuration configuration_0)
        {
            if (LeadHelper.HasLeadInPoint(leadPoint_0))
            {
                LeadHelper.SetPiercingHoleForLead(leadPoint_0, LeadFormulas.Smethod1(configuration_0, leadPoint_0.IsOuterLead), configuration_0.IsLaserMachine);
            }
        }

        internal static double MeasureLeadChord(IDrawObject? lead)
        {
            return lead?.ShapeParam switch
            {
                CurveParameter curve => PointHelper.Distance(curve.StartPoint, curve.EndPoint, bool0: true),
                LineParameter line => line.Length,
                ArcParameter arc => PointHelper.Distance(arc.StartPoint, arc.EndPoint, bool0: true),
                _ => 0.0
            };
        }

        private static double LimitArcRadiusForSmallHole(double double_0, IDrawObject? idrawObject_0)
        {
            if (idrawObject_0 == null)
            {
                return double_0;
            }
            double num = LeadFormulas.Smethod14(idrawObject_0);
            double num2 = num * 2.0;
            if (num2.LessOrEqualsInPrecision4(25.0 * CommonConstants.MMScan))
            {
                double_0 = num2 / 4.0;
            }
            return double_0;
        }
    }
}
