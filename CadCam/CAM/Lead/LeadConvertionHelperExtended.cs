using System.Diagnostics;
using System;
using System.Collections.Generic;
using System.Linq;
using SteelsCAM.CadCam.ShapeHelpers;

namespace SteelsCAM.CadCam.CAM.Lead
{
    public static class LeadConvertionHelperExtended
    {
        private const double double_0 = 90.0;

        private const double double_1 = 45.0;

        public static bool ConvertBevelLead(BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint0, BevelLeadPoint bevelLeadPoint0, IDrawObject idrawObject0, bool bool0)
        {
            ArgumentNullException.ThrowIfNull(bevelCloseShapeLeadPoint0);
            if (bevelCloseShapeLeadPoint0.OriginalDrawObject == null)
            {
                return false;
            }
            CloseShapeTool? originalSideCloseShape = bevelCloseShapeLeadPoint0.OriginalSideCloseShape;
            if (originalSideCloseShape == null)
            {
                return false;
            }
            ArgumentNullException.ThrowIfNull(bevelLeadPoint0);
            ArgumentNullException.ThrowIfNull(idrawObject0);
            return originalSideCloseShape.IsOuterShape
                ? Smethod0(originalSideCloseShape, bevelLeadPoint0, idrawObject0, bool0, bevelCloseShapeLeadPoint0.Type)
                : Smethod6(originalSideCloseShape, bevelLeadPoint0, idrawObject0, bool0, bevelCloseShapeLeadPoint0.Type);
        }

        public static bool ConvertLastCutLead(LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint0, LastCutEdgeLeadPoint lastCutEdgeLeadPoint0, IDrawObject idrawObject0, bool bool0)
        {
            ArgumentNullException.ThrowIfNull(lastCutCloseShapeLeadPoint0);
            if (lastCutCloseShapeLeadPoint0.OriginalDrawObject == null)
            {
                return false;
            }
            CloseShapeTool? originalSideCloseShape = lastCutCloseShapeLeadPoint0.OriginalSideCloseShape;
            if (originalSideCloseShape == null)
            {
                return false;
            }
            ArgumentNullException.ThrowIfNull(lastCutEdgeLeadPoint0);
            IDrawObject idrawObject_1 = lastCutEdgeLeadPoint0.DrawObjects.First();
            if (!bool0)
            {
                idrawObject_1 = lastCutEdgeLeadPoint0.DrawObjects.Last();
            }
            return originalSideCloseShape.IsOuterShape
                ? Smethod25(lastCutEdgeLeadPoint0, idrawObject0, idrawObject_1, bool0)
                : Smethod29(lastCutEdgeLeadPoint0, idrawObject0, idrawObject_1, bool0);
        }

        private static bool Smethod0(CloseShapeTool closeShapeTool_0, LeadPoint leadPoint_0, IDrawObject idrawObject_0, bool bool_0, BevelCuttingType bevelCuttingType_0)
        {
            bool flag;
            if (!(flag = BevelShapeHelper.IsBevelAppliedOnEdges(closeShapeTool_0)))
            {
                flag = BevelShapeHelper.IsBevelExistOnEdgesOnly(closeShapeTool_0, bevelCuttingType_0);
            }
            if (flag)
            {
                IDrawObject idrawObject_1 = bool_0 ? leadPoint_0.DrawObjects.First() : leadPoint_0.DrawObjects.Last();
                return Smethod19(leadPoint_0 as BevelLeadPoint, idrawObject_0, idrawObject_1, bool_0);
            }
            List<IDrawObject> drawObjects = leadPoint_0.DrawObjects;
            if (drawObjects.Count == 0)
            {
                return false;
            }
            CloseShapeTool? closeShapeTool_1 = CloseShapeTool.CreateCloseShapeFromShapes(drawObjects);
            return closeShapeTool_1 is not null
                && Smethod1(closeShapeTool_1, leadPoint_0, idrawObject_0, drawObjects.First(), drawObjects.Last(), bool_0);
        }

        private static bool Smethod1(CloseShapeTool? closeShapeTool_0, LeadPoint? leadPoint_0, IDrawObject? idrawObject_0, IDrawObject idrawObject_1, IDrawObject idrawObject_2, bool bool_0)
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
            if (idrawObject_1 != null && idrawObject_2 != null)
            {
                Configuration configuration = Configuration.GetConfiguration();
                switch (idrawObject_1)
                {
                    case CurveTool curve when curve.ObjectType == CommonEnums.eShape.Curve:
                        switch (idrawObject_2)
                        {
                            case CurveTool curve2 when curve2.ObjectType == CommonEnums.eShape.Curve:
                                return Smethod5(closeShapeTool_0, leadPoint_0, idrawObject_0, curve, curve2, configuration, bool_0);
                            case { ObjectType: CommonEnums.eShape.Line }:
                                return Smethod4(closeShapeTool_0, leadPoint_0, idrawObject_0, curve, (LineTool)idrawObject_2, configuration, bool_0);
                            default:
                                break;
                        }
                        break;
                    case { ObjectType: CommonEnums.eShape.Line }:
                        switch (idrawObject_2)
                        {
                            case CurveTool curve3 when curve3.ObjectType == CommonEnums.eShape.Curve:
                                return Smethod3(closeShapeTool_0, leadPoint_0, idrawObject_0, (LineTool)idrawObject_1, curve3, configuration, bool_0);
                            case { ObjectType: CommonEnums.eShape.Line }:
                                return Smethod2(leadPoint_0, idrawObject_0, (LineTool)idrawObject_1, (LineTool)idrawObject_2, configuration, bool_0);
                            default:
                                break;
                        }
                        break;
                    default:
                        break;
                }
                return false;
            }
            return false;
        }

        private static bool Smethod2(LeadPoint leadPoint_0, IDrawObject idrawObject_0, LineTool lineTool_0, LineTool lineTool_1, Configuration configuration_0, bool bool_0)
        {
            double num = Class208.Smethod1(configuration_0, bool_0: true);
            if (idrawObject_0.ObjectType != CommonEnums.eShape.Line)
            {
                if (bool_0)
                {
                    leadPoint_0.IsLeadInAsArcSelected = false;
                    double num2 = LineHelper.LineAngle(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint);
                    double leadInLength = LeadConvertionHelper.MeasureLeadChord(idrawObject_0);
                    double num3 = num2 + 180.0;
                    leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiloPointOnShape, leadInLength, num3, bool0: true);
                    leadPoint_0.LeadInLength = leadInLength;
                    leadPoint_0.LeadInAngle = LineHelper.LineAngle(leadPoint_0.LeadInPoint, leadPoint_0.LiloPointOnShape);
                    Smethod39(leadPoint_0, configuration_0);
                    return true;
                }
                leadPoint_0.IsLeadOutAsArcSelected = false;
                double num4 = LineHelper.LineAngle(lineTool_1.LineParam.StartPoint, lineTool_1.LineParam.EndPoint);
                double leadOutLength = LeadConvertionHelper.MeasureLeadChord(idrawObject_0);
                double num5 = num4;
                leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_0.LiloPointOnShape, leadOutLength, num5, bool0: true);
                leadPoint_0.LeadOutLength = leadOutLength;
                leadPoint_0.LeadOutAngle = LineHelper.LineAngle(leadPoint_0.LiloPointOnShape, leadPoint_0.LeadOutPoint);
                return true;
            }
            if (bool_0)
            {
                leadPoint_0.IsLeadInAsArcSelected = true;
                double num6 = LineHelper.LineAngle(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint);
                double num7 = LeadConvertionHelper.MeasureLeadChord(idrawObject_0);
                double num8 = 3.0 * num;
                double num9 = 6.28 * num8;
                if (num7 > num9)
                {
                    double extraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(lineTool_0, leadPoint_0.Type);
                    num7 = (2.0 * num) + extraOffsetDistance;
                }
                double num10 = num7 / (Math.PI * 2.0 * num8) * 360.0;
                UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint_0.LiloPointOnShape, ConversionHelper.DegressToRadians(num6 + 90.0), num8, bool0: false);
                double leadInAngle = LineHelper.LineAngle(unitPoint, leadPoint_0.LiloPointOnShape) - num10;
                leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, num8, leadInAngle, bool0: true);
                leadPoint_0.LeadInArcCenterPoint = unitPoint;
                leadPoint_0.LeadInLength = num7;
                leadPoint_0.LeadInRadius = num8;
                leadPoint_0.LeadInAngle = leadInAngle;
                Smethod39(leadPoint_0, configuration_0);
                return true;
            }
            leadPoint_0.IsLeadOutAsArcSelected = true;
            double num11 = LineHelper.LineAngle(lineTool_1.LineParam.StartPoint, lineTool_1.LineParam.EndPoint);
            double num12 = LeadConvertionHelper.MeasureLeadChord(idrawObject_0);
            double num13 = 3.0 * num;
            double num14 = 6.28 * num13;
            if (num12 > num14)
            {
                double extraOffsetDistance2 = LeadStrategyHelper.GetExtraOffsetDistance(lineTool_1, leadPoint_0.Type);
                num12 = num + extraOffsetDistance2;
            }
            double num15 = num12 / (Math.PI * 2.0 * num13) * 360.0;
            UnitPoint unitPoint2 = HitUtil.LineEndpoint(leadPoint_0.LiloPointOnShape, ConversionHelper.DegressToRadians(num11 + 90.0), num13, bool0: false);
            double leadOutAngle = LineHelper.LineAngle(unitPoint2, leadPoint_0.LiloPointOnShape) + num15;
            leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint2, num13, leadOutAngle, bool0: true);
            leadPoint_0.LeadOutArcCenterPoint = unitPoint2;
            leadPoint_0.LeadOutLength = num12;
            leadPoint_0.LeadOutRadius = num13;
            leadPoint_0.LeadOutAngle = leadOutAngle;
            return true;
        }

        private static bool Smethod3(CloseShapeTool closeShapeTool_0, LeadPoint leadPoint_0, IDrawObject idrawObject_0, LineTool lineTool_0, CurveTool curveTool_0, Configuration configuration_0, bool bool_0)
        {
            double num = Class208.Smethod1(configuration_0, bool_0: true);
            bool flag = true;
            if (bool_0)
            {
                if (idrawObject_0.ObjectType == CommonEnums.eShape.Line)
                {
                    flag = false;
                }
            }
            else if (idrawObject_0.ObjectType == CommonEnums.eShape.Line)
            {
                flag = false;
            }
            if (flag)
            {
                if (bool_0)
                {
                    leadPoint_0.IsLeadInAsArcSelected = false;
                    double leadInLength = LeadConvertionHelper.MeasureLeadChord(idrawObject_0);
                    double num2 = LineHelper.LineAngle(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint);
                    double num3 = num2 + 180.0;
                    leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiloPointOnShape, leadInLength, num3, bool0: true);
                    leadPoint_0.LeadInLength = leadInLength;
                    leadPoint_0.LeadInAngle = LineHelper.LineAngle(leadPoint_0.LiloPointOnShape, leadPoint_0.LeadInPoint);
                    Smethod39(leadPoint_0, configuration_0);
                    return true;
                }
                leadPoint_0.IsLeadOutAsArcSelected = false;
                double num4 = LeadConvertionHelper.MeasureLeadChord(idrawObject_0);
                if (num4 == 0.0)
                {
                    leadPoint_0.LeadOutPoint = leadPoint_0.LiloPointOnShape;
                    leadPoint_0.LeadOutArcCenterPoint = leadPoint_0.LiloPointOnShape;
                }
                else
                {
                    double num5 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_0.LiloPointOnShape);
                    if (!ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool_0, curveTool_0))
                    {
                        num5 = LineHelper.LineAngle(leadPoint_0.LiloPointOnShape, curveTool_0.CurveParam.CenterPoint);
                    }
                    double num6 = num5 - double_1;
                    leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_0.LiloPointOnShape, num4, num6, bool0: true);
                    leadPoint_0.LeadOutLength = num4;
                    leadPoint_0.LeadOutAngle = LineHelper.LineAngle(leadPoint_0.LiloPointOnShape, leadPoint_0.LeadOutPoint);
                }
                return true;
            }
            if (bool_0)
            {
                leadPoint_0.IsLeadInAsArcSelected = true;
                double num7 = LineHelper.LineAngle(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint);
                double num8 = LeadConvertionHelper.MeasureLeadChord(idrawObject_0);
                double num9 = 3.0 * num;
                double num10 = 6.28 * num9;
                if (num8 > num10)
                {
                    double extraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(lineTool_0, leadPoint_0.Type);
                    num8 = (2.0 * num) + extraOffsetDistance;
                }
                double num11 = num8 / (Math.PI * 2.0 * num9) * 360.0;
                UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint_0.LiloPointOnShape, ConversionHelper.DegressToRadians(num7 + 90.0), num9, bool0: false);
                double leadInAngle = LineHelper.LineAngle(unitPoint, leadPoint_0.LiloPointOnShape) - num11;
                leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, num9, leadInAngle, bool0: true);
                leadPoint_0.LeadInArcCenterPoint = unitPoint;
                leadPoint_0.LeadInLength = num8;
                leadPoint_0.LeadInRadius = num9;
                leadPoint_0.LeadInAngle = leadInAngle;
                Smethod39(leadPoint_0, configuration_0);
                return true;
            }
            leadPoint_0.IsLeadOutAsArcSelected = true;
            double num12 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_0.LiloPointOnShape);
            if (!ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool_0, curveTool_0))
            {
                num12 = LineHelper.LineAngle(leadPoint_0.LiloPointOnShape, curveTool_0.CurveParam.CenterPoint);
            }
            double num13 = LeadConvertionHelper.MeasureLeadChord(idrawObject_0);
            double radius = curveTool_0.CurveParam.Radius;
            double num14 = 6.28 * radius;
            if (num13 > num14)
            {
                double extraOffsetDistance2 = LeadStrategyHelper.GetExtraOffsetDistance(lineTool_0, leadPoint_0.Type);
                num13 = (1.5 * num) + extraOffsetDistance2;
            }
            double num15 = num13 / (Math.PI * 2.0 * radius) * 360.0;
            UnitPoint unitPoint2 = HitUtil.LineEndpoint(leadPoint_0.LiloPointOnShape, ConversionHelper.DegressToRadians(num12), radius, bool0: false);
            double leadOutAngle = num12 + num15 + 180.0;
            leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint2, radius, leadOutAngle, bool0: true);
            leadPoint_0.LeadOutArcCenterPoint = unitPoint2;
            leadPoint_0.LeadOutLength = num13;
            leadPoint_0.LeadOutRadius = radius;
            leadPoint_0.LeadOutAngle = leadOutAngle;
            return true;
        }

        private static bool Smethod4(CloseShapeTool closeShapeTool_0, LeadPoint leadPoint_0, IDrawObject idrawObject_0, CurveTool curveTool_0, LineTool lineTool_0, Configuration configuration_0, bool bool_0)
        {
            double num = Class208.Smethod1(configuration_0, bool_0: true);
            bool flag = true;
            if (bool_0)
            {
                if (idrawObject_0.ObjectType == CommonEnums.eShape.Line)
                {
                    flag = false;
                }
            }
            else if (idrawObject_0.ObjectType == CommonEnums.eShape.Line)
            {
                flag = false;
            }
            if (flag)
            {
                if (bool_0)
                {
                    leadPoint_0.IsLeadInAsArcSelected = false;
                    double leadInLength = LeadConvertionHelper.MeasureLeadChord(idrawObject_0);
                    double num2 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_0.LiloPointOnShape);
                    if (!ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool_0, curveTool_0))
                    {
                        num2 = LineHelper.LineAngle(leadPoint_0.LiloPointOnShape, curveTool_0.CurveParam.CenterPoint);
                    }
                    double num3 = num2;
                    leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiloPointOnShape, leadInLength, num3, bool0: true);
                    leadPoint_0.LeadInLength = leadInLength;
                    leadPoint_0.LeadInAngle = LineHelper.LineAngle(leadPoint_0.LeadInPoint, leadPoint_0.LiloPointOnShape);
                    Smethod39(leadPoint_0, configuration_0);
                    return true;
                }
                leadPoint_0.IsLeadOutAsArcSelected = false;
                double leadOutLength = LeadConvertionHelper.MeasureLeadChord(idrawObject_0);
                double num4 = LineHelper.LineAngle(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint);
                leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_0.LiloPointOnShape, leadOutLength, num4, bool0: true);
                leadPoint_0.LeadOutLength = leadOutLength;
                leadPoint_0.LeadOutAngle = LineHelper.LineAngle(leadPoint_0.LiloPointOnShape, leadPoint_0.LeadOutPoint);
                return true;
            }
            if (bool_0)
            {
                leadPoint_0.IsLeadInAsArcSelected = true;
                double num5 = LeadConvertionHelper.MeasureLeadChord(idrawObject_0);
                double radius = curveTool_0.CurveParam.Radius;
                double num6 = 6.28 * radius;
                if (num5 > num6)
                {
                    double extraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(curveTool_0, leadPoint_0.Type);
                    num5 = (2.0 * num) + extraOffsetDistance;
                }
                double num7 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_0.LiloPointOnShape);
                if (!ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool_0, curveTool_0))
                {
                    num7 = LineHelper.LineAngle(leadPoint_0.LiloPointOnShape, curveTool_0.CurveParam.CenterPoint);
                }
                double num8 = num5 / (Math.PI * 2.0 * radius) * 360.0;
                UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint_0.LiloPointOnShape, ConversionHelper.DegressToRadians(num7), radius, bool0: false);
                double leadInAngle = num7 - num8 + 180.0;
                leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, radius, leadInAngle, bool0: true);
                leadPoint_0.LeadInArcCenterPoint = unitPoint;
                leadPoint_0.LeadInLength = num5;
                leadPoint_0.LeadInRadius = radius;
                leadPoint_0.LeadInAngle = leadInAngle;
                Smethod39(leadPoint_0, configuration_0);
                return true;
            }
            leadPoint_0.IsLeadOutAsArcSelected = true;
            double num9 = LineHelper.LineAngle(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint);
            double num10 = LeadConvertionHelper.MeasureLeadChord(idrawObject_0);
            double num11 = 3.0 * num;
            double num12 = 6.28 * num11;
            if (num10 > num12)
            {
                double extraOffsetDistance2 = LeadStrategyHelper.GetExtraOffsetDistance(lineTool_0, leadPoint_0.Type);
                num10 = (1.5 * num) + extraOffsetDistance2;
            }
            double num13 = num10 / (Math.PI * 2.0 * num11) * 360.0;
            UnitPoint unitPoint2 = HitUtil.LineEndpoint(leadPoint_0.LiloPointOnShape, ConversionHelper.DegressToRadians(num9 + 90.0), num11, bool0: false);
            double leadOutAngle = LineHelper.LineAngle(unitPoint2, leadPoint_0.LiloPointOnShape) + num13;
            leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint2, num11, leadOutAngle, bool0: true);
            leadPoint_0.LeadOutArcCenterPoint = unitPoint2;
            leadPoint_0.LeadOutLength = num10;
            leadPoint_0.LeadOutRadius = num11;
            leadPoint_0.LeadOutAngle = leadOutAngle;
            return true;
        }

        private static bool Smethod5(CloseShapeTool closeShapeTool_0, LeadPoint leadPoint_0, IDrawObject idrawObject_0, CurveTool curveTool_0, CurveTool curveTool_1, Configuration configuration_0, bool bool_0)
        {
            double num = Class208.Smethod1(configuration_0, bool_0: true);
            bool flag = true;
            if (idrawObject_0.ObjectType == CommonEnums.eShape.Line)
            {
                flag = false;
            }
            if (flag)
            {
                if (bool_0)
                {
                    leadPoint_0.IsLeadInAsArcSelected = false;
                    double leadInLength = LeadConvertionHelper.MeasureLeadChord(idrawObject_0);
                    double num2 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_0.LiloPointOnShape);
                    if (!ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool_0, curveTool_0))
                    {
                        num2 = LineHelper.LineAngle(leadPoint_0.LiloPointOnShape, curveTool_0.CurveParam.CenterPoint);
                    }
                    double num3 = num2;
                    leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiloPointOnShape, leadInLength, num3, bool0: true);
                    leadPoint_0.LeadInLength = leadInLength;
                    leadPoint_0.LeadInAngle = LineHelper.LineAngle(leadPoint_0.LeadInPoint, leadPoint_0.LiloPointOnShape);
                    Smethod39(leadPoint_0, configuration_0);
                    return true;
                }
                leadPoint_0.IsLeadOutAsArcSelected = false;
                double leadOutLength = LeadConvertionHelper.MeasureLeadChord(idrawObject_0);
                double num4 = LineHelper.LineAngle(curveTool_1.CurveParam.CenterPoint, leadPoint_0.LiloPointOnShape);
                if (!ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool_0, curveTool_1))
                {
                    num4 = LineHelper.LineAngle(leadPoint_0.LiloPointOnShape, curveTool_1.CurveParam.CenterPoint);
                }
                double num5 = num4 - double_1;
                leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_0.LiloPointOnShape, leadOutLength, num5, bool0: true);
                leadPoint_0.LeadOutLength = leadOutLength;
                leadPoint_0.LeadOutAngle = LineHelper.LineAngle(leadPoint_0.LiloPointOnShape, leadPoint_0.LeadOutPoint);
                return true;
            }
            if (bool_0)
            {
                leadPoint_0.IsLeadInAsArcSelected = true;
                double num6 = LeadConvertionHelper.MeasureLeadChord(idrawObject_0);
                double num7 = num6 * 5.0 / 6.28;
                double num8 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_0.LiloPointOnShape);
                if (!ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool_0, curveTool_0))
                {
                    num8 = LineHelper.LineAngle(leadPoint_0.LiloPointOnShape, curveTool_0.CurveParam.CenterPoint);
                }
                double num9 = num6 / (Math.PI * 2.0 * num7) * 360.0;
                UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint_0.LiloPointOnShape, ConversionHelper.DegressToRadians(num8), num7, bool0: false);
                double leadInAngle = num8 - num9 + 180.0;
                leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, num7, leadInAngle, bool0: true);
                leadPoint_0.LeadInArcCenterPoint = unitPoint;
                leadPoint_0.LeadInLength = num6;
                leadPoint_0.LeadInRadius = num7;
                leadPoint_0.LeadInAngle = leadInAngle;
                Smethod39(leadPoint_0, configuration_0);
                return true;
            }
            leadPoint_0.IsLeadOutAsArcSelected = true;
            double num10 = LeadConvertionHelper.MeasureLeadChord(idrawObject_0);
            double num11 = 3.0 * num;
            double num12 = 6.28 * num11;
            if (num10 > num12)
            {
                double extraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(curveTool_1, leadPoint_0.Type);
                num10 = (1.5 * num) + extraOffsetDistance;
            }
            double num13 = LineHelper.LineAngle(curveTool_1.CurveParam.CenterPoint, leadPoint_0.LiloPointOnShape);
            if (!ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool_0, curveTool_1))
            {
                num13 = LineHelper.LineAngle(leadPoint_0.LiloPointOnShape, curveTool_1.CurveParam.CenterPoint);
            }
            double num14 = num10 / (Math.PI * 2.0 * num11) * 360.0;
            UnitPoint unitPoint2 = HitUtil.LineEndpoint(leadPoint_0.LiloPointOnShape, ConversionHelper.DegressToRadians(num13), num11, bool0: false);
            double leadOutAngle = num13 + num14 + 180.0;
            leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint2, num11, leadOutAngle, bool0: true);
            leadPoint_0.LeadOutArcCenterPoint = unitPoint2;
            leadPoint_0.LeadOutLength = num10;
            leadPoint_0.LeadOutRadius = num11;
            leadPoint_0.LeadOutAngle = leadOutAngle;
            return true;
        }

        private static bool Smethod6(CloseShapeTool closeShapeTool_0, LeadPoint leadPoint_0, IDrawObject idrawObject_0, bool bool_0, BevelCuttingType bevelCuttingType_0)
        {
            bool flag;
            if (!(flag = BevelShapeHelper.IsBevelAppliedOnEdges(closeShapeTool_0)))
            {
                flag = BevelShapeHelper.IsBevelExistOnEdgesOnly(closeShapeTool_0, bevelCuttingType_0);
            }
            if (flag)
            {
                IDrawObject idrawObject_1 = bool_0 ? leadPoint_0.DrawObjects.First() : leadPoint_0.DrawObjects.Last();
                return Smethod22(bevelCuttingType_0, leadPoint_0 as BevelLeadPoint, idrawObject_0, idrawObject_1, bool_0);
            }
            List<IDrawObject> drawObjects = leadPoint_0.DrawObjects;
            if (drawObjects.Count == 0)
            {
                return false;
            }
            CloseShapeTool? closeShapeTool_1 = CloseShapeTool.CreateCloseShapeFromShapes(drawObjects);
            return closeShapeTool_1 is not null
                && Smethod7(closeShapeTool_1, leadPoint_0, idrawObject_0, drawObjects.First(), drawObjects.Last(), bool_0);
        }

        private static bool Smethod7(CloseShapeTool? closeShapeTool_0, LeadPoint? leadPoint_0, IDrawObject? idrawObject_0, IDrawObject idrawObject_1, IDrawObject idrawObject_2, bool bool_0)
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
            if (idrawObject_1 != null && idrawObject_2 != null)
            {
                Configuration configuration = Configuration.GetConfiguration();
                return bool_0
                    ? Smethod8(closeShapeTool_0, leadPoint_0, idrawObject_0, idrawObject_1, configuration)
                    : Smethod9(closeShapeTool_0, leadPoint_0, idrawObject_0, idrawObject_2, configuration);
            }
            return false;
        }

        private static bool Smethod8(CloseShapeTool closeShapeTool_0, LeadPoint leadPoint_0, IDrawObject idrawObject_0, IDrawObject idrawObject_1, Configuration configuration_0)
        {
            double num = Class208.Smethod1(configuration_0, bool_0: false);
            bool flag = true;
            if (idrawObject_0.ObjectType == CommonEnums.eShape.Line)
            {
                flag = false;
            }
            switch (idrawObject_1)
            {
                default:
                    return false;
                case CurveTool curve when curve.ObjectType == CommonEnums.eShape.Curve:
                    {
                        if (flag)
                        {
                            CurveTool curveTool = curve;
                            leadPoint_0.IsLeadInAsArcSelected = false;
                            double leadInLength2 = LeadConvertionHelper.MeasureLeadChord(idrawObject_0);
                            double num10 = LineHelper.LineAngle(curveTool.CurveParam.CenterPoint, leadPoint_0.LiloPointOnShape);
                            double num11 = num10 + 180.0;
                            leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiloPointOnShape, leadInLength2, num11, bool0: true);
                            leadPoint_0.LeadInLength = leadInLength2;
                            leadPoint_0.LeadInAngle = LineHelper.LineAngle(leadPoint_0.LeadInPoint, leadPoint_0.LiloPointOnShape);
                            Smethod39(leadPoint_0, configuration_0);
                            return true;
                        }
                        leadPoint_0.IsLeadInAsArcSelected = true;
                        CurveTool curveTool2 = curve;
                        double num12 = LeadConvertionHelper.MeasureLeadChord(idrawObject_0);
                        double double_ = 3.0 * num;
                        double_ = Smethod40(double_, curveTool2);
                        double num13 = 6.28 * double_;
                        if (num12 > num13)
                        {
                            double extraOffsetDistance2 = LeadStrategyHelper.GetExtraOffsetDistance(idrawObject_1, leadPoint_0.Type);
                            num12 = (double_ * 2.0 * 3.14 / 5.0) + extraOffsetDistance2;
                        }
                        double num14 = LineHelper.LineAngle(curveTool2.CurveParam.CenterPoint, leadPoint_0.LiloPointOnShape);
                        if (!closeShapeTool_0.IsPointInside(curveTool2.CurveParam.CenterPoint))
                        {
                            num14 += 180.0;
                        }
                        leadPoint_0.LeadInRadius = double_;
                        leadPoint_0.LeadInLength = num12;
                        bool flag2 = true;
                        while (num12 != 0.0 && double_ != 0.0)
                        {
                            double num15 = num12 / (Math.PI * 2.0 * double_) * 360.0;
                            UnitPoint unitPoint2 = HitUtil.LineEndpoint(leadPoint_0.LiloPointOnShape, ConversionHelper.DegressToRadians(num14 + 180.0), double_, bool0: false);
                            double num16 = num14 - num15;
                            leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint2, double_, num16, bool0: true);
                            leadPoint_0.LeadInArcCenterPoint = unitPoint2;
                            if (!closeShapeTool_0.IsLeadPointValid(leadPoint_0.LeadInPoint, leadPoint_0.IsOuterLead) && flag2)
                            {
                                num14 += 180.0;
                                flag2 = false;
                                continue;
                            }
                            Smethod39(leadPoint_0, configuration_0);
                            return true;
                        }
                        leadPoint_0.LeadInPoint = leadPoint_0.LiloPointOnShape;
                        leadPoint_0.LeadInArcCenterPoint = leadPoint_0.LiloPointOnShape;
                        return true;
                    }
                case { ObjectType: CommonEnums.eShape.Line }:
                    {
                        if (flag)
                        {
                            leadPoint_0.IsLeadInAsArcSelected = false;
                            double leadInLength = LeadConvertionHelper.MeasureLeadChord(idrawObject_0);
                            double shapeAngle = ShapeHelper.GetShapeAngle(idrawObject_1);
                            double num2 = shapeAngle + double_0;
                            leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiloPointOnShape, leadInLength, num2, bool0: true);
                            leadPoint_0.LeadInLength = leadInLength;
                            leadPoint_0.LeadInAngle = LineHelper.LineAngle(leadPoint_0.LeadInPoint, leadPoint_0.LiloPointOnShape);
                            Smethod39(leadPoint_0, configuration_0);
                            return true;
                        }
                        leadPoint_0.IsLeadInAsArcSelected = true;
                        LineTool? lineTool = idrawObject_1 as LineTool;
                        double num3 = LeadConvertionHelper.MeasureLeadChord(idrawObject_0);
                        double num4 = 3.0 * num;
                        double num5 = 6.28 * num4;
                        if (num3 > num5)
                        {
                            double extraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(idrawObject_1, leadPoint_0.Type);
                            num3 = (num4 * 2.0 * 3.14 / 5.0) + extraOffsetDistance;
                        }
                        double num6 = LineHelper.LineAngle((lineTool ?? throw new UnreachableException("lineTool has no value.")).LineParam.StartPoint, lineTool.LineParam.EndPoint);
                        double num7 = num3 / (Math.PI * 2.0 * num4) * 360.0;
                        UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint_0.LiloPointOnShape, ConversionHelper.DegressToRadians(num6 + 90.0), num4, bool0: false);
                        double num8 = LineHelper.LineAngle(unitPoint, leadPoint_0.LiloPointOnShape);
                        if (num3 != 0.0 && num4 != 0.0)
                        {
                            double num9 = num8 - num7;
                            leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, num4, num9, bool0: true);
                            leadPoint_0.LeadInArcCenterPoint = unitPoint;
                        }
                        else
                        {
                            leadPoint_0.LeadInPoint = leadPoint_0.LiloPointOnShape;
                            leadPoint_0.LeadInArcCenterPoint = leadPoint_0.LiloPointOnShape;
                        }
                        Smethod39(leadPoint_0, configuration_0);
                        return true;
                    }
            }
        }

        private static bool Smethod9(CloseShapeTool closeShapeTool_0, LeadPoint leadPoint_0, IDrawObject idrawObject_0, IDrawObject idrawObject_1, Configuration configuration_0)
        {
            double num = Class208.Smethod1(configuration_0, bool_0: false);
            bool flag = true;
            if (idrawObject_0.ObjectType == CommonEnums.eShape.Line)
            {
                flag = false;
            }
            switch (idrawObject_1)
            {
                default:
                    return false;
                case CurveTool curve when curve.ObjectType == CommonEnums.eShape.Curve:
                    {
                        if (flag)
                        {
                            CurveTool curveTool = curve;
                            leadPoint_0.IsLeadOutAsArcSelected = false;
                            double leadOutLength2 = LeadConvertionHelper.MeasureLeadChord(idrawObject_0);
                            double num10 = LineHelper.LineAngle(curveTool.CurveParam.CenterPoint, leadPoint_0.LiloPointOnShape);
                            double num11 = num10 + 180.0 - double_1;
                            leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_0.LiloPointOnShape, leadOutLength2, num11, bool0: true);
                            leadPoint_0.LeadOutLength = leadOutLength2;
                            leadPoint_0.LeadOutAngle = LineHelper.LineAngle(leadPoint_0.LiloPointOnShape, leadPoint_0.LeadOutPoint);
                            return true;
                        }
                        leadPoint_0.IsLeadOutAsArcSelected = true;
                        CurveTool curveTool2 = curve;
                        double num12 = LeadConvertionHelper.MeasureLeadChord(idrawObject_0);
                        double double_ = 3.0 * num;
                        double_ = Smethod40(double_, curveTool2);
                        double num13 = 6.28 * double_;
                        if (num12 > num13)
                        {
                            num12 = CommonConstants.MMScan;
                        }
                        double num14 = LineHelper.LineAngle(curveTool2.CurveParam.CenterPoint, leadPoint_0.LiloPointOnShape);
                        if (!closeShapeTool_0.IsPointInside(curveTool2.CurveParam.CenterPoint))
                        {
                            num14 += 180.0;
                        }
                        leadPoint_0.LeadOutRadius = double_;
                        leadPoint_0.LeadOutLength = num12;
                        bool flag2 = true;
                        while (num12 != 0.0 && double_ != 0.0)
                        {
                            double num15 = num12 / (Math.PI * 2.0 * double_) * 360.0;
                            UnitPoint unitPoint2 = HitUtil.LineEndpoint(leadPoint_0.LiloPointOnShape, ConversionHelper.DegressToRadians(num14 + 180.0), double_, bool0: false);
                            double num16 = num14 + num15;
                            leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint2, double_, num16, bool0: true);
                            leadPoint_0.LeadOutArcCenterPoint = unitPoint2;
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
                case { ObjectType: CommonEnums.eShape.Line }:
                    {
                        if (flag)
                        {
                            leadPoint_0.IsLeadOutAsArcSelected = false;
                            double shapeAngle = ShapeHelper.GetShapeAngle(idrawObject_1);
                            double leadOutLength = LeadConvertionHelper.MeasureLeadChord(idrawObject_0);
                            double num2 = shapeAngle + 90.0 - double_1;
                            leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_0.LiloPointOnShape, leadOutLength, num2, bool0: true);
                            leadPoint_0.LeadOutLength = leadOutLength;
                            leadPoint_0.LeadOutAngle = LineHelper.LineAngle(leadPoint_0.LiloPointOnShape, leadPoint_0.LeadOutPoint);
                            return true;
                        }
                        leadPoint_0.IsLeadOutAsArcSelected = true;
                        LineTool? lineTool = idrawObject_1 as LineTool;
                        double num3 = LeadConvertionHelper.MeasureLeadChord(idrawObject_0);
                        double num4 = 3.0 * num;
                        double num5 = 6.28 * num4;
                        if (num3 > num5)
                        {
                            num3 = CommonConstants.MMScan;
                        }
                        double num6 = LineHelper.LineAngle((lineTool ?? throw new UnreachableException("lineTool has no value.")).LineParam.StartPoint, lineTool.LineParam.EndPoint);
                        double num7 = num3 / (Math.PI * 2.0 * num4) * 360.0;
                        UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint_0.LiloPointOnShape, ConversionHelper.DegressToRadians(num6 + 90.0), num4, bool0: false);
                        double num8 = LineHelper.LineAngle(unitPoint, leadPoint_0.LiloPointOnShape);
                        if (num3 != 0.0 && num4 != 0.0)
                        {
                            double num9 = num8 + num7;
                            leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint, num4, num9, bool0: true);
                            leadPoint_0.LeadOutArcCenterPoint = unitPoint;
                            leadPoint_0.LeadOutRadius = num4;
                            leadPoint_0.LeadOutLength = num3;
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

        private static bool Smethod19(BevelLeadPoint? bevelLeadPoint_0, IDrawObject? idrawObject_0, IDrawObject? idrawObject_1, bool bool_0)
        {
            if (bevelLeadPoint_0 == null)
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
            return idrawObject_1.ObjectType switch
            {
                CommonEnums.eShape.Curve => Smethod21(bevelLeadPoint_0, idrawObject_0, (CurveTool)idrawObject_1, configuration, bool_0),
                CommonEnums.eShape.Line => Smethod20(bevelLeadPoint_0, idrawObject_0, (LineTool)idrawObject_1, configuration, bool_0),
                CommonEnums.eShape.Circle => throw new NotImplementedException(),
                CommonEnums.eShape.Arc => throw new NotImplementedException(),
                CommonEnums.eShape.Rectangle => throw new NotImplementedException(),
                CommonEnums.eShape.Ellipse => throw new NotImplementedException(),
                CommonEnums.eShape.PolyLine => throw new NotImplementedException(),
                CommonEnums.eShape.Polygon => throw new NotImplementedException(),
                CommonEnums.eShape.Text => throw new NotImplementedException(),
                CommonEnums.eShape.ClosedShape => throw new NotImplementedException(),
                CommonEnums.eShape.LeadInLeadOut => throw new NotImplementedException(),
                CommonEnums.eShape.CAMShape => throw new NotImplementedException(),
                CommonEnums.eShape.CuttingTool => throw new NotImplementedException(),
                CommonEnums.eShape.Arc2 => throw new NotImplementedException(),
                CommonEnums.eShape.Arc3 => throw new NotImplementedException(),
                CommonEnums.eShape.BezierCurve => throw new NotImplementedException(),
                CommonEnums.eShape.PolyBezierCurve => throw new NotImplementedException(),
                CommonEnums.eShape.Remnant => throw new NotImplementedException(),
                CommonEnums.eShape.Dimension => throw new NotImplementedException(),
                CommonEnums.eShape.Insert => throw new NotImplementedException(),
                CommonEnums.eShape.Spline => throw new NotImplementedException(),
                CommonEnums.eShape.MText => throw new NotImplementedException(),
                CommonEnums.eShape.RectangleUsingHeightWidth => throw new NotImplementedException(),
                CommonEnums.eShape.RectangleUsingStartPointEndPoint => throw new NotImplementedException(),
                CommonEnums.eShape.LineUsingInputDialog => throw new NotImplementedException(),
                CommonEnums.eShape.CircleUsingInputDialog => throw new NotImplementedException(),
                CommonEnums.eShape.PolygonUsingInputDialog => throw new NotImplementedException(),
                CommonEnums.eShape.EllipseUsingInputDialog => throw new NotImplementedException(),
                CommonEnums.eShape.ErrorTool => throw new NotImplementedException(),
                CommonEnums.eShape.Point => throw new NotImplementedException(),
                CommonEnums.eShape.Oval => throw new NotImplementedException(),
                CommonEnums.eShape.RadiusSlot => throw new NotImplementedException(),
                CommonEnums.eShape.CommonCutGuide => throw new NotImplementedException(),
                CommonEnums.eShape.CommonCutLeadGuide => throw new NotImplementedException(),
                CommonEnums.eShape.CommonCutLeadDirectionGuide => throw new NotImplementedException(),
                CommonEnums.eShape.JoinTool => throw new NotImplementedException(),
                CommonEnums.eShape.Square => throw new NotImplementedException(),
                CommonEnums.eShape.EquilateralTriangle => throw new NotImplementedException(),
                CommonEnums.eShape.Triangle => throw new NotImplementedException(),
                CommonEnums.eShape.IrregularShape => throw new NotImplementedException(),
                CommonEnums.eShape.Image => throw new NotImplementedException(),
                CommonEnums.eShape.TextMark => throw new NotImplementedException(),
                _ => false,
            };
        }

        private static bool Smethod20(BevelLeadPoint bevelLeadPoint_0, IDrawObject idrawObject_0, LineTool lineTool_0, Configuration configuration_0, bool bool_0)
        {
            double num = Class208.Smethod1(configuration_0, bool_0: true);
            if (idrawObject_0.ObjectType != CommonEnums.eShape.Line)
            {
                if (bool_0)
                {
                    bevelLeadPoint_0.IsLeadInAsArcSelected = false;
                    double num2 = LineHelper.LineAngle(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint);
                    double leadInLength = LeadConvertionHelper.MeasureLeadChord(idrawObject_0);
                    double num3 = num2 + 180.0;
                    bevelLeadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(bevelLeadPoint_0.LiPointOnShape, leadInLength, num3, bool0: true);
                    bevelLeadPoint_0.LeadInLength = leadInLength;
                    bevelLeadPoint_0.LeadInAngle = LineHelper.LineAngle(bevelLeadPoint_0.LeadInPoint, bevelLeadPoint_0.LiPointOnShape);
                    Smethod39(bevelLeadPoint_0, configuration_0);
                    return true;
                }
                bevelLeadPoint_0.IsLeadOutAsArcSelected = false;
                double num4 = LineHelper.LineAngle(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint);
                double leadOutLength = LeadConvertionHelper.MeasureLeadChord(idrawObject_0);
                double num5 = num4;
                bevelLeadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(bevelLeadPoint_0.LoPointOnShape, leadOutLength, num5, bool0: true);
                bevelLeadPoint_0.LeadOutLength = leadOutLength;
                bevelLeadPoint_0.LeadOutAngle = LineHelper.LineAngle(bevelLeadPoint_0.LoPointOnShape, bevelLeadPoint_0.LeadOutPoint);
                return true;
            }
            if (bool_0)
            {
                bevelLeadPoint_0.IsLeadInAsArcSelected = true;
                double num6 = LineHelper.LineAngle(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint);
                double num7 = LeadConvertionHelper.MeasureLeadChord(idrawObject_0);
                double num8 = 3.0 * num;
                double num9 = 6.28 * num8;
                if (num7 > num9)
                {
                    double extraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(lineTool_0, bevelLeadPoint_0.Type);
                    num7 = (2.0 * num) + extraOffsetDistance;
                }
                double num10 = num7 / (Math.PI * 2.0 * num8) * 360.0;
                UnitPoint unitPoint = HitUtil.LineEndpoint(bevelLeadPoint_0.LiPointOnShape, ConversionHelper.DegressToRadians(num6 + 90.0), num8, bool0: false);
                double leadInAngle = LineHelper.LineAngle(unitPoint, bevelLeadPoint_0.LiPointOnShape) - num10;
                bevelLeadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, num8, leadInAngle, bool0: true);
                bevelLeadPoint_0.LeadInArcCenterPoint = unitPoint;
                bevelLeadPoint_0.LeadInLength = num7;
                bevelLeadPoint_0.LeadInRadius = num8;
                bevelLeadPoint_0.LeadInAngle = leadInAngle;
                Smethod39(bevelLeadPoint_0, configuration_0);
                return true;
            }
            bevelLeadPoint_0.IsLeadOutAsArcSelected = true;
            double num11 = LineHelper.LineAngle(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint);
            double num12 = LeadConvertionHelper.MeasureLeadChord(idrawObject_0);
            double num13 = 3.0 * num;
            double num14 = 6.28 * num13;
            if (num12 > num14)
            {
                double extraOffsetDistance2 = LeadStrategyHelper.GetExtraOffsetDistance(lineTool_0, bevelLeadPoint_0.Type);
                num12 = num + extraOffsetDistance2;
            }
            double num15 = num12 / (Math.PI * 2.0 * num13) * 360.0;
            UnitPoint unitPoint2 = HitUtil.LineEndpoint(bevelLeadPoint_0.LoPointOnShape, ConversionHelper.DegressToRadians(num11 + 90.0), num13, bool0: false);
            double leadOutAngle = LineHelper.LineAngle(unitPoint2, bevelLeadPoint_0.LoPointOnShape) + num15;
            bevelLeadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint2, num13, leadOutAngle, bool0: true);
            bevelLeadPoint_0.LeadOutArcCenterPoint = unitPoint2;
            bevelLeadPoint_0.LeadOutLength = num12;
            bevelLeadPoint_0.LeadOutRadius = num13;
            bevelLeadPoint_0.LeadOutAngle = leadOutAngle;
            return true;
        }

        private static bool Smethod21(BevelLeadPoint bevelLeadPoint_0, IDrawObject idrawObject_0, CurveTool curveTool_0, Configuration configuration_0, bool bool_0)
        {
            double num = Class208.Smethod1(configuration_0, bool_0: true);
            bool flag = true;
            if (idrawObject_0.ObjectType == CommonEnums.eShape.Line)
            {
                flag = false;
            }
            if (flag)
            {
                if (bool_0)
                {
                    bevelLeadPoint_0.IsLeadInAsArcSelected = false;
                    double num2 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, bevelLeadPoint_0.LiPointOnShape);
                    CloseShapeTool? originalSideCloseShape = bevelLeadPoint_0.OriginalSideCloseShape;
                    IDrawObject originalSideObject = bevelLeadPoint_0.GetOriginalSideObject(curveTool_0);
                    double num3 = -1.0;
                    if (originalSideObject == curveTool_0)
                    {
                        num3 = BevelShapeHelper.Smethod10(originalSideObject, bevelLeadPoint_0.Type);
                    }
                    if (originalSideObject.ObjectType == CommonEnums.eShape.Curve)
                    {
                        if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape, (CurveTool)originalSideObject, num3))
                        {
                            num2 = LineHelper.LineAngle(bevelLeadPoint_0.LiPointOnShape, curveTool_0.CurveParam.CenterPoint);
                        }
                    }
                    else if (originalSideObject.ObjectType == CommonEnums.eShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape, originalSideObject as ArcTool, num3))
                    {
                        num2 = LineHelper.LineAngle(bevelLeadPoint_0.LiPointOnShape, curveTool_0.CurveParam.CenterPoint);
                    }
                    double leadInLength = LeadConvertionHelper.MeasureLeadChord(idrawObject_0);
                    double num4 = num2;
                    bevelLeadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(bevelLeadPoint_0.LiPointOnShape, leadInLength, num4, bool0: true);
                    bevelLeadPoint_0.LeadInLength = leadInLength;
                    bevelLeadPoint_0.LeadInAngle = LineHelper.LineAngle(bevelLeadPoint_0.LeadInPoint, bevelLeadPoint_0.LiPointOnShape);
                    Smethod39(bevelLeadPoint_0, configuration_0);
                    return true;
                }
                bevelLeadPoint_0.IsLeadOutAsArcSelected = false;
                double leadOutLength = LeadConvertionHelper.MeasureLeadChord(idrawObject_0);
                double num5 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, bevelLeadPoint_0.LoPointOnShape);
                CloseShapeTool? originalSideCloseShape2 = bevelLeadPoint_0.OriginalSideCloseShape;
                IDrawObject originalSideObject2 = bevelLeadPoint_0.GetOriginalSideObject(curveTool_0);
                double num6 = -1.0;
                if (originalSideObject2 == curveTool_0)
                {
                    num6 = BevelShapeHelper.Smethod10(originalSideObject2, bevelLeadPoint_0.Type);
                }
                if (originalSideObject2.ObjectType == CommonEnums.eShape.Curve)
                {
                    if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape2, (CurveTool)originalSideObject2, num6))
                    {
                        num5 = LineHelper.LineAngle(bevelLeadPoint_0.LoPointOnShape, curveTool_0.CurveParam.CenterPoint);
                    }
                }
                else if (originalSideObject2.ObjectType == CommonEnums.eShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape2, originalSideObject2 as ArcTool, num6))
                {
                    num5 = LineHelper.LineAngle(bevelLeadPoint_0.LoPointOnShape, curveTool_0.CurveParam.CenterPoint);
                }
                double num7 = num5 - 45.0;
                bevelLeadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(bevelLeadPoint_0.LoPointOnShape, leadOutLength, num7, bool0: true);
                bevelLeadPoint_0.LeadOutLength = leadOutLength;
                bevelLeadPoint_0.LeadOutAngle = LineHelper.LineAngle(bevelLeadPoint_0.LoPointOnShape, bevelLeadPoint_0.LeadOutPoint);
                return true;
            }
            if (bool_0)
            {
                bevelLeadPoint_0.IsLeadInAsArcSelected = true;
                double num8 = LeadConvertionHelper.MeasureLeadChord(idrawObject_0);
                double num9 = num8 * 5.0 / 6.28;
                double num10 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, bevelLeadPoint_0.LiPointOnShape);
                CloseShapeTool? originalSideCloseShape3 = bevelLeadPoint_0.OriginalSideCloseShape;
                IDrawObject originalSideObject3 = bevelLeadPoint_0.GetOriginalSideObject(curveTool_0);
                double num11 = -1.0;
                if (originalSideObject3 == curveTool_0)
                {
                    num11 = BevelShapeHelper.Smethod10(originalSideObject3, bevelLeadPoint_0.Type);
                }
                if (originalSideObject3.ObjectType == CommonEnums.eShape.Curve)
                {
                    if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape3, (CurveTool)originalSideObject3, num11))
                    {
                        num10 = LineHelper.LineAngle(bevelLeadPoint_0.LiPointOnShape, curveTool_0.CurveParam.CenterPoint);
                    }
                }
                else if (originalSideObject3.ObjectType == CommonEnums.eShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape3, originalSideObject3 as ArcTool, num11))
                {
                    num10 = LineHelper.LineAngle(bevelLeadPoint_0.LiPointOnShape, curveTool_0.CurveParam.CenterPoint);
                }
                double num12 = num8 / (Math.PI * 2.0 * num9) * 360.0;
                UnitPoint unitPoint = HitUtil.LineEndpoint(bevelLeadPoint_0.LiPointOnShape, ConversionHelper.DegressToRadians(num10), num9, bool0: false);
                double leadInAngle = num10 - num12 + 180.0;
                bevelLeadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, num9, leadInAngle, bool0: true);
                bevelLeadPoint_0.LeadInArcCenterPoint = unitPoint;
                bevelLeadPoint_0.LeadInLength = num8;
                bevelLeadPoint_0.LeadInRadius = num9;
                bevelLeadPoint_0.LeadInAngle = leadInAngle;
                Smethod39(bevelLeadPoint_0, configuration_0);
                return true;
            }
            bevelLeadPoint_0.IsLeadOutAsArcSelected = true;
            double num13 = LeadConvertionHelper.MeasureLeadChord(idrawObject_0);
            double num14 = 3.0 * num;
            double num15 = 6.28 * num14;
            if (num13 > num15)
            {
                double extraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(curveTool_0, bevelLeadPoint_0.Type);
                num13 = (1.5 * num) + extraOffsetDistance;
            }
            double num16 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, bevelLeadPoint_0.LoPointOnShape);
            CloseShapeTool? originalSideCloseShape4 = bevelLeadPoint_0.OriginalSideCloseShape;
            IDrawObject originalSideObject4 = bevelLeadPoint_0.GetOriginalSideObject(curveTool_0);
            double num17 = -1.0;
            if (originalSideObject4 == curveTool_0)
            {
                num17 = BevelShapeHelper.Smethod10(originalSideObject4, bevelLeadPoint_0.Type);
            }
            if (originalSideObject4.ObjectType == CommonEnums.eShape.Curve)
            {
                if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape4, (CurveTool)originalSideObject4, num17))
                {
                    num16 = LineHelper.LineAngle(bevelLeadPoint_0.LoPointOnShape, curveTool_0.CurveParam.CenterPoint);
                }
            }
            else if (originalSideObject4.ObjectType == CommonEnums.eShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape4, originalSideObject4 as ArcTool, num17))
            {
                num16 = LineHelper.LineAngle(bevelLeadPoint_0.LoPointOnShape, curveTool_0.CurveParam.CenterPoint);
            }
            double num18 = num13 / (Math.PI * 2.0 * num14) * 360.0;
            UnitPoint unitPoint2 = HitUtil.LineEndpoint(bevelLeadPoint_0.LoPointOnShape, ConversionHelper.DegressToRadians(num16), num14, bool0: false);
            double leadOutAngle = num16 + num18 + 180.0;
            bevelLeadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint2, num14, leadOutAngle, bool0: true);
            bevelLeadPoint_0.LeadOutArcCenterPoint = unitPoint2;
            bevelLeadPoint_0.LeadOutLength = num13;
            bevelLeadPoint_0.LeadOutRadius = num14;
            bevelLeadPoint_0.LeadOutAngle = leadOutAngle;
            return true;
        }

        private static bool Smethod22(BevelCuttingType bevelCuttingType_0, BevelLeadPoint? bevelLeadPoint_0, IDrawObject? idrawObject_0, IDrawObject? idrawObject_1, bool bool_0)
        {
            if (bevelLeadPoint_0 == null)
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
            return idrawObject_1.ObjectType switch
            {
                CommonEnums.eShape.Curve => Smethod24(bevelLeadPoint_0, idrawObject_0, (CurveTool)idrawObject_1, configuration, bool_0),
                CommonEnums.eShape.Line => Smethod23(bevelCuttingType_0, bevelLeadPoint_0, idrawObject_0, (LineTool)idrawObject_1, configuration, bool_0),
                CommonEnums.eShape.Circle => throw new NotImplementedException(),
                CommonEnums.eShape.Arc => throw new NotImplementedException(),
                CommonEnums.eShape.Rectangle => throw new NotImplementedException(),
                CommonEnums.eShape.Ellipse => throw new NotImplementedException(),
                CommonEnums.eShape.PolyLine => throw new NotImplementedException(),
                CommonEnums.eShape.Polygon => throw new NotImplementedException(),
                CommonEnums.eShape.Text => throw new NotImplementedException(),
                CommonEnums.eShape.ClosedShape => throw new NotImplementedException(),
                CommonEnums.eShape.LeadInLeadOut => throw new NotImplementedException(),
                CommonEnums.eShape.CAMShape => throw new NotImplementedException(),
                CommonEnums.eShape.CuttingTool => throw new NotImplementedException(),
                CommonEnums.eShape.Arc2 => throw new NotImplementedException(),
                CommonEnums.eShape.Arc3 => throw new NotImplementedException(),
                CommonEnums.eShape.BezierCurve => throw new NotImplementedException(),
                CommonEnums.eShape.PolyBezierCurve => throw new NotImplementedException(),
                CommonEnums.eShape.Remnant => throw new NotImplementedException(),
                CommonEnums.eShape.Dimension => throw new NotImplementedException(),
                CommonEnums.eShape.Insert => throw new NotImplementedException(),
                CommonEnums.eShape.Spline => throw new NotImplementedException(),
                CommonEnums.eShape.MText => throw new NotImplementedException(),
                CommonEnums.eShape.RectangleUsingHeightWidth => throw new NotImplementedException(),
                CommonEnums.eShape.RectangleUsingStartPointEndPoint => throw new NotImplementedException(),
                CommonEnums.eShape.LineUsingInputDialog => throw new NotImplementedException(),
                CommonEnums.eShape.CircleUsingInputDialog => throw new NotImplementedException(),
                CommonEnums.eShape.PolygonUsingInputDialog => throw new NotImplementedException(),
                CommonEnums.eShape.EllipseUsingInputDialog => throw new NotImplementedException(),
                CommonEnums.eShape.ErrorTool => throw new NotImplementedException(),
                CommonEnums.eShape.Point => throw new NotImplementedException(),
                CommonEnums.eShape.Oval => throw new NotImplementedException(),
                CommonEnums.eShape.RadiusSlot => throw new NotImplementedException(),
                CommonEnums.eShape.CommonCutGuide => throw new NotImplementedException(),
                CommonEnums.eShape.CommonCutLeadGuide => throw new NotImplementedException(),
                CommonEnums.eShape.CommonCutLeadDirectionGuide => throw new NotImplementedException(),
                CommonEnums.eShape.JoinTool => throw new NotImplementedException(),
                CommonEnums.eShape.Square => throw new NotImplementedException(),
                CommonEnums.eShape.EquilateralTriangle => throw new NotImplementedException(),
                CommonEnums.eShape.Triangle => throw new NotImplementedException(),
                CommonEnums.eShape.IrregularShape => throw new NotImplementedException(),
                CommonEnums.eShape.Image => throw new NotImplementedException(),
                CommonEnums.eShape.TextMark => throw new NotImplementedException(),
                _ => false,
            };
        }

        private static bool Smethod23(BevelCuttingType bevelCuttingType_0, BevelLeadPoint bevelLeadPoint_0, IDrawObject idrawObject_0, LineTool lineTool_0, Configuration configuration_0, bool bool_0)
        {
            bool flag = true;
            if (bool_0)
            {
                if (idrawObject_0.ObjectType == CommonEnums.eShape.Line)
                {
                    flag = false;
                }
            }
            else if (idrawObject_0.ObjectType == CommonEnums.eShape.Line)
            {
                flag = false;
            }
            if (flag)
            {
                if (bool_0)
                {
                    bevelLeadPoint_0.IsLeadInAsArcSelected = false;
                    double leadInLength = LeadConvertionHelper.MeasureLeadChord(idrawObject_0);
                    double shapeAngle = ShapeHelper.GetShapeAngle(lineTool_0);
                    double num = shapeAngle + 90.0;
                    bevelLeadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(bevelLeadPoint_0.LiPointOnShape, leadInLength, num, bool0: true);
                    bevelLeadPoint_0.LeadInLength = leadInLength;
                    bevelLeadPoint_0.LeadInAngle = LineHelper.LineAngle(bevelLeadPoint_0.LeadInPoint, bevelLeadPoint_0.LiloPointOnShape);
                    Smethod39(bevelLeadPoint_0, configuration_0);
                    return true;
                }
                bevelLeadPoint_0.IsLeadOutAsArcSelected = false;
                _ = LineHelper.LineAngle(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint);
                double leadOutLength = LeadConvertionHelper.MeasureLeadChord(idrawObject_0);
                double shapeAngle2 = ShapeHelper.GetShapeAngle(lineTool_0);
                double num2 = shapeAngle2 + 45.0;
                bevelLeadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(bevelLeadPoint_0.LoPointOnShape, leadOutLength, num2, bool0: true);
                bevelLeadPoint_0.LeadOutLength = leadOutLength;
                bevelLeadPoint_0.LeadOutAngle = LineHelper.LineAngle(bevelLeadPoint_0.LoPointOnShape, bevelLeadPoint_0.LeadOutPoint);
                return true;
            }
            if (bool_0)
            {
                bevelLeadPoint_0.IsLeadInAsArcSelected = true;
                _ = LeadStrategyHelper.GetExtraOffsetDistance(lineTool_0, bevelCuttingType_0);
                double num3 = LeadConvertionHelper.MeasureLeadChord(idrawObject_0);
                double num4 = num3 * 5.0 / 6.28;
                double shapeAngle3 = ShapeHelper.GetShapeAngle(lineTool_0);
                double num5 = num3 / (Math.PI * 2.0 * num4) * 360.0;
                UnitPoint unitPoint = HitUtil.LineEndpoint(bevelLeadPoint_0.LiPointOnShape, ConversionHelper.DegressToRadians(shapeAngle3 + 90.0), num4, bool0: false);
                double num6 = LineHelper.LineAngle(unitPoint, bevelLeadPoint_0.LiPointOnShape);
                double leadInAngle = num6 - num5;
                bevelLeadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, num4, leadInAngle, bool0: true);
                bevelLeadPoint_0.LeadInArcCenterPoint = unitPoint;
                bevelLeadPoint_0.LeadInLength = num3;
                bevelLeadPoint_0.LeadInRadius = num4;
                bevelLeadPoint_0.LeadInAngle = leadInAngle;
                Smethod39(bevelLeadPoint_0, configuration_0);
                return true;
            }
            bevelLeadPoint_0.IsLeadOutAsArcSelected = true;
            _ = LeadStrategyHelper.GetExtraOffsetDistance(lineTool_0, bevelCuttingType_0);
            double num7 = LeadConvertionHelper.MeasureLeadChord(idrawObject_0);
            double num8 = num7 * 5.0 / 6.28;
            double shapeAngle4 = ShapeHelper.GetShapeAngle(lineTool_0);
            double num9 = num7 / (Math.PI * 2.0 * num8) * 360.0;
            UnitPoint unitPoint2 = HitUtil.LineEndpoint(bevelLeadPoint_0.LoPointOnShape, ConversionHelper.DegressToRadians(shapeAngle4 + 90.0), num8, bool0: false);
            double num10 = LineHelper.LineAngle(unitPoint2, bevelLeadPoint_0.LoPointOnShape);
            double leadOutAngle = num10 + num9;
            bevelLeadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint2, num8, leadOutAngle, bool0: true);
            bevelLeadPoint_0.LeadOutArcCenterPoint = unitPoint2;
            bevelLeadPoint_0.LeadOutLength = num7;
            bevelLeadPoint_0.LeadOutRadius = num8;
            bevelLeadPoint_0.LeadOutAngle = leadOutAngle;
            return true;
        }

        private static bool Smethod24(BevelLeadPoint bevelLeadPoint_0, IDrawObject idrawObject_0, CurveTool curveTool_0, Configuration configuration_0, bool bool_0)
        {
            bool flag = true;
            if (bool_0)
            {
                if (idrawObject_0.ObjectType == CommonEnums.eShape.Line)
                {
                    flag = false;
                }
            }
            else if (idrawObject_0.ObjectType == CommonEnums.eShape.Line)
            {
                flag = false;
            }
            if (flag)
            {
                if (bool_0)
                {
                    bevelLeadPoint_0.IsLeadInAsArcSelected = false;
                    double leadInLength = LeadConvertionHelper.MeasureLeadChord(idrawObject_0);
                    double num = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, bevelLeadPoint_0.LiPointOnShape);
                    CloseShapeTool? originalSideCloseShape = bevelLeadPoint_0.OriginalSideCloseShape;
                    IDrawObject originalSideObject = bevelLeadPoint_0.GetOriginalSideObject(curveTool_0);
                    double num2 = -1.0;
                    if (originalSideObject == curveTool_0)
                    {
                        num2 = BevelShapeHelper.Smethod10(originalSideObject, bevelLeadPoint_0.Type);
                    }
                    if (originalSideObject.ObjectType == CommonEnums.eShape.Curve)
                    {
                        if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape, (CurveTool)originalSideObject, num2))
                        {
                            num = LineHelper.LineAngle(bevelLeadPoint_0.LiPointOnShape, curveTool_0.CurveParam.CenterPoint);
                        }
                    }
                    else if (originalSideObject.ObjectType == CommonEnums.eShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape, originalSideObject as ArcTool, num2))
                    {
                        num = LineHelper.LineAngle(bevelLeadPoint_0.LiPointOnShape, curveTool_0.CurveParam.CenterPoint);
                    }
                    double num3 = num + 180.0;
                    bevelLeadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(bevelLeadPoint_0.LiPointOnShape, leadInLength, num3, bool0: true);
                    bevelLeadPoint_0.LeadInLength = leadInLength;
                    bevelLeadPoint_0.LeadInAngle = LineHelper.LineAngle(bevelLeadPoint_0.LeadInPoint, bevelLeadPoint_0.LiPointOnShape);
                    Smethod39(bevelLeadPoint_0, configuration_0);
                    return true;
                }
                bevelLeadPoint_0.IsLeadOutAsArcSelected = false;
                double leadOutLength = LeadConvertionHelper.MeasureLeadChord(idrawObject_0);
                CloseShapeTool? originalSideCloseShape2 = bevelLeadPoint_0.OriginalSideCloseShape;
                double num4 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, bevelLeadPoint_0.LoPointOnShape);
                IDrawObject originalSideObject2 = bevelLeadPoint_0.GetOriginalSideObject(curveTool_0);
                double num5 = -1.0;
                if (originalSideObject2 == curveTool_0)
                {
                    num5 = BevelShapeHelper.Smethod10(originalSideObject2, bevelLeadPoint_0.Type);
                }
                if (originalSideObject2.ObjectType == CommonEnums.eShape.Curve)
                {
                    if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape2, (CurveTool)originalSideObject2, num5))
                    {
                        num4 = LineHelper.LineAngle(bevelLeadPoint_0.LoPointOnShape, curveTool_0.CurveParam.CenterPoint);
                    }
                }
                else if (originalSideObject2.ObjectType == CommonEnums.eShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape2, originalSideObject2 as ArcTool, num5))
                {
                    num4 = LineHelper.LineAngle(bevelLeadPoint_0.LoPointOnShape, curveTool_0.CurveParam.CenterPoint);
                }
                double num6 = num4 + 180.0 - 45.0;
                bevelLeadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(bevelLeadPoint_0.LoPointOnShape, leadOutLength, num6, bool0: true);
                bevelLeadPoint_0.LeadOutLength = leadOutLength;
                bevelLeadPoint_0.LeadOutAngle = LineHelper.LineAngle(bevelLeadPoint_0.LoPointOnShape, bevelLeadPoint_0.LeadOutPoint);
                return true;
            }
            if (bool_0)
            {
                bevelLeadPoint_0.IsLeadInAsArcSelected = true;
                double num7 = LeadConvertionHelper.MeasureLeadChord(idrawObject_0);
                double num8 = num7 * 5.0 / 6.28;
                double num9 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, bevelLeadPoint_0.LiPointOnShape);
                CloseShapeTool? originalSideCloseShape3 = bevelLeadPoint_0.OriginalSideCloseShape;
                IDrawObject originalSideObject3 = bevelLeadPoint_0.GetOriginalSideObject(curveTool_0);
                double num10 = -1.0;
                if (originalSideObject3 == curveTool_0)
                {
                    num10 = BevelShapeHelper.Smethod10(originalSideObject3, bevelLeadPoint_0.Type);
                }
                if (originalSideObject3.ObjectType == CommonEnums.eShape.Curve)
                {
                    if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape3, (CurveTool)originalSideObject3, num10))
                    {
                        num9 = LineHelper.LineAngle(bevelLeadPoint_0.LiPointOnShape, curveTool_0.CurveParam.CenterPoint);
                    }
                }
                else if (originalSideObject3.ObjectType == CommonEnums.eShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape3, originalSideObject3 as ArcTool, num10))
                {
                    num9 = LineHelper.LineAngle(bevelLeadPoint_0.LiPointOnShape, curveTool_0.CurveParam.CenterPoint);
                }
                double num11 = num7 / (Math.PI * 2.0 * num8) * 360.0;
                UnitPoint unitPoint = HitUtil.LineEndpoint(bevelLeadPoint_0.LiPointOnShape, ConversionHelper.DegressToRadians(num9 + 180.0), num8, bool0: false);
                double leadInAngle = num9 - num11;
                bevelLeadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, num8, leadInAngle, bool0: true);
                bevelLeadPoint_0.LeadInArcCenterPoint = unitPoint;
                bevelLeadPoint_0.LeadInLength = num7;
                bevelLeadPoint_0.LeadInRadius = num8;
                bevelLeadPoint_0.LeadInAngle = leadInAngle;
                Smethod39(bevelLeadPoint_0, configuration_0);
                return true;
            }
            bevelLeadPoint_0.IsLeadOutAsArcSelected = true;
            double num12 = LeadConvertionHelper.MeasureLeadChord(idrawObject_0);
            double num13 = num12 * 5.0 / 6.28;
            double num14 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, bevelLeadPoint_0.LoPointOnShape);
            CloseShapeTool? originalSideCloseShape4 = bevelLeadPoint_0.OriginalSideCloseShape;
            IDrawObject originalSideObject4 = bevelLeadPoint_0.GetOriginalSideObject(curveTool_0);
            double num15 = -1.0;
            if (originalSideObject4 == curveTool_0)
            {
                num15 = BevelShapeHelper.Smethod10(originalSideObject4, bevelLeadPoint_0.Type);
            }
            if (originalSideObject4.ObjectType == CommonEnums.eShape.Curve)
            {
                if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape4, (CurveTool)originalSideObject4, num15))
                {
                    num14 = LineHelper.LineAngle(bevelLeadPoint_0.LoPointOnShape, curveTool_0.CurveParam.CenterPoint);
                }
            }
            else if (originalSideObject4.ObjectType == CommonEnums.eShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape4, originalSideObject4 as ArcTool, num15))
            {
                num14 = LineHelper.LineAngle(bevelLeadPoint_0.LoPointOnShape, curveTool_0.CurveParam.CenterPoint);
            }
            double num16 = num12 / (Math.PI * 2.0 * num13) * 360.0;
            UnitPoint unitPoint2 = HitUtil.LineEndpoint(bevelLeadPoint_0.LoPointOnShape, ConversionHelper.DegressToRadians(num14 + 180.0), num13, bool0: false);
            double leadOutAngle = num14 + num16;
            bevelLeadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint2, num13, leadOutAngle, bool0: true);
            bevelLeadPoint_0.LeadOutArcCenterPoint = unitPoint2;
            bevelLeadPoint_0.LeadOutLength = num12;
            bevelLeadPoint_0.LeadOutRadius = num13;
            bevelLeadPoint_0.LeadOutAngle = leadOutAngle;
            return true;
        }

        private static bool Smethod25(LastCutEdgeLeadPoint? lastCutEdgeLeadPoint_0, IDrawObject? idrawObject_0, IDrawObject? idrawObject_1, bool bool_0)
        {
            if (lastCutEdgeLeadPoint_0 == null)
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
            switch (idrawObject_1)
            {
                default:
                    return false;
                case CurveTool curve when curve.ObjectType == CommonEnums.eShape.Curve:
                    if (lastCutEdgeLeadPoint_0.Type == BevelCuttingType.Side)
                    {
                        return Smethod27(lastCutEdgeLeadPoint_0, idrawObject_0, curve, configuration, bool_0);
                    }
                    return Smethod28(lastCutEdgeLeadPoint_0, idrawObject_0, curve, configuration, bool_0);
                case { ObjectType: CommonEnums.eShape.Line }:
                    return Smethod26(lastCutEdgeLeadPoint_0, idrawObject_0, (LineTool)idrawObject_1, configuration, bool_0);
            }
        }

        private static bool Smethod26(LastCutEdgeLeadPoint lastCutEdgeLeadPoint_0, IDrawObject idrawObject_0, LineTool lineTool_0, Configuration configuration_0, bool bool_0)
        {
            double num = Class208.Smethod1(configuration_0, bool_0: true);
            if (idrawObject_0.ObjectType != CommonEnums.eShape.Line)
            {
                if (bool_0)
                {
                    lastCutEdgeLeadPoint_0.IsLeadInAsArcSelected = false;
                    double num2 = LineHelper.LineAngle(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint);
                    double leadInLength = LeadConvertionHelper.MeasureLeadChord(idrawObject_0);
                    double num3 = num2 + 180.0;
                    lastCutEdgeLeadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(lastCutEdgeLeadPoint_0.LiPointOnShape, leadInLength, num3, bool0: true);
                    lastCutEdgeLeadPoint_0.LeadInLength = leadInLength;
                    lastCutEdgeLeadPoint_0.LeadInAngle = LineHelper.LineAngle(lastCutEdgeLeadPoint_0.LeadInPoint, lastCutEdgeLeadPoint_0.LiPointOnShape);
                    Smethod39(lastCutEdgeLeadPoint_0, configuration_0);
                    return true;
                }
                lastCutEdgeLeadPoint_0.IsLeadOutAsArcSelected = false;
                double num4 = LineHelper.LineAngle(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint);
                double leadOutLength = LeadConvertionHelper.MeasureLeadChord(idrawObject_0);
                double num5 = num4;
                lastCutEdgeLeadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(lastCutEdgeLeadPoint_0.LoPointOnShape, leadOutLength, num5, bool0: true);
                lastCutEdgeLeadPoint_0.LeadOutLength = leadOutLength;
                lastCutEdgeLeadPoint_0.LeadOutAngle = LineHelper.LineAngle(lastCutEdgeLeadPoint_0.LoPointOnShape, lastCutEdgeLeadPoint_0.LeadOutPoint);
                return true;
            }
            if (bool_0)
            {
                lastCutEdgeLeadPoint_0.IsLeadInAsArcSelected = true;
                double num6 = LineHelper.LineAngle(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint);
                double num7 = LeadConvertionHelper.MeasureLeadChord(idrawObject_0);
                double num8 = 3.0 * num;
                double num9 = 6.28 * num8;
                if (num7 > num9)
                {
                    double extraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(lineTool_0, lastCutEdgeLeadPoint_0.Type);
                    num7 = (2.0 * num) + extraOffsetDistance;
                }
                double num10 = num7 / (Math.PI * 2.0 * num8) * 360.0;
                UnitPoint unitPoint = HitUtil.LineEndpoint(lastCutEdgeLeadPoint_0.LiPointOnShape, ConversionHelper.DegressToRadians(num6 + 90.0), num8, bool0: false);
                double leadInAngle = LineHelper.LineAngle(unitPoint, lastCutEdgeLeadPoint_0.LiPointOnShape) - num10;
                lastCutEdgeLeadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, num8, leadInAngle, bool0: true);
                lastCutEdgeLeadPoint_0.LeadInArcCenterPoint = unitPoint;
                lastCutEdgeLeadPoint_0.LeadInLength = num7;
                lastCutEdgeLeadPoint_0.LeadInRadius = num8;
                lastCutEdgeLeadPoint_0.LeadInAngle = leadInAngle;
                Smethod39(lastCutEdgeLeadPoint_0, configuration_0);
                return true;
            }
            lastCutEdgeLeadPoint_0.IsLeadOutAsArcSelected = true;
            double num11 = LineHelper.LineAngle(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint);
            double num12 = LeadConvertionHelper.MeasureLeadChord(idrawObject_0);
            double num13 = 3.0 * num;
            double num14 = 6.28 * num13;
            if (num12 > num14)
            {
                double extraOffsetDistance2 = LeadStrategyHelper.GetExtraOffsetDistance(lineTool_0, lastCutEdgeLeadPoint_0.Type);
                num12 = num + extraOffsetDistance2;
            }
            double num15 = num12 / (Math.PI * 2.0 * num13) * 360.0;
            UnitPoint unitPoint2 = HitUtil.LineEndpoint(lastCutEdgeLeadPoint_0.LoPointOnShape, ConversionHelper.DegressToRadians(num11 + 90.0), num13, bool0: false);
            double leadOutAngle = LineHelper.LineAngle(unitPoint2, lastCutEdgeLeadPoint_0.LoPointOnShape) + num15;
            lastCutEdgeLeadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint2, num13, leadOutAngle, bool0: true);
            lastCutEdgeLeadPoint_0.LeadOutArcCenterPoint = unitPoint2;
            lastCutEdgeLeadPoint_0.LeadOutLength = num12;
            lastCutEdgeLeadPoint_0.LeadOutRadius = num13;
            lastCutEdgeLeadPoint_0.LeadOutAngle = leadOutAngle;
            return true;
        }

        private static bool Smethod27(LastCutEdgeLeadPoint lastCutEdgeLeadPoint_0, IDrawObject idrawObject_0, CurveTool curveTool_0, Configuration configuration_0, bool bool_0)
        {
            double num = Class208.Smethod1(configuration_0, bool_0: true);
            bool flag = true;
            if (idrawObject_0.ObjectType is CommonEnums.eShape.Arc or CommonEnums.eShape.Curve)
            {
                flag = false;
            }
            if (flag)
            {
                if (bool_0)
                {
                    lastCutEdgeLeadPoint_0.IsLeadInAsArcSelected = true;
                    _ = LeadStrategyHelper.GetExtraOffsetDistance(curveTool_0, lastCutEdgeLeadPoint_0.Type);
                    double num2 = LeadConvertionHelper.MeasureLeadChord(idrawObject_0);
                    double num3 = num2 * 5.0 / 6.28;
                    double num4 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, lastCutEdgeLeadPoint_0.LiPointOnShape);
                    CloseShapeTool? originalSideCloseShape = lastCutEdgeLeadPoint_0.OriginalSideCloseShape;
                    IDrawObject originalSideObject = lastCutEdgeLeadPoint_0.GetOriginalSideObject(curveTool_0);
                    if (originalSideObject.ObjectType == CommonEnums.eShape.Curve)
                    {
                        if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape, (CurveTool)originalSideObject))
                        {
                            num4 = LineHelper.LineAngle(lastCutEdgeLeadPoint_0.LiPointOnShape, curveTool_0.CurveParam.CenterPoint);
                        }
                    }
                    else if (originalSideObject.ObjectType == CommonEnums.eShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape, originalSideObject as ArcTool))
                    {
                        num4 = LineHelper.LineAngle(lastCutEdgeLeadPoint_0.LiPointOnShape, curveTool_0.CurveParam.CenterPoint);
                    }
                    double num5 = num2 / (Math.PI * 2.0 * num3) * 360.0;
                    UnitPoint unitPoint = HitUtil.LineEndpoint(lastCutEdgeLeadPoint_0.LiPointOnShape, ConversionHelper.DegressToRadians(num4), num3, bool0: false);
                    double leadInAngle = num4 - num5 + 180.0;
                    lastCutEdgeLeadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, num3, leadInAngle, bool0: true);
                    lastCutEdgeLeadPoint_0.LeadInArcCenterPoint = unitPoint;
                    lastCutEdgeLeadPoint_0.LeadInLength = num2;
                    lastCutEdgeLeadPoint_0.LeadInRadius = num3;
                    lastCutEdgeLeadPoint_0.LeadInAngle = leadInAngle;
                    Smethod39(lastCutEdgeLeadPoint_0, configuration_0);
                    return true;
                }
                lastCutEdgeLeadPoint_0.IsLeadOutAsArcSelected = true;
                double num6 = LeadConvertionHelper.MeasureLeadChord(idrawObject_0);
                double num7 = 3.0 * num;
                double num8 = 6.28 * num7;
                if (num6 > num8)
                {
                    double extraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(curveTool_0, lastCutEdgeLeadPoint_0.Type);
                    num6 = (1.5 * num) + extraOffsetDistance;
                }
                double num9 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, lastCutEdgeLeadPoint_0.LoPointOnShape);
                CloseShapeTool? originalSideCloseShape2 = lastCutEdgeLeadPoint_0.OriginalSideCloseShape;
                IDrawObject originalSideObject2 = lastCutEdgeLeadPoint_0.GetOriginalSideObject(curveTool_0);
                if (originalSideObject2.ObjectType == CommonEnums.eShape.Curve)
                {
                    if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape2, (CurveTool)originalSideObject2))
                    {
                        num9 = LineHelper.LineAngle(lastCutEdgeLeadPoint_0.LoPointOnShape, curveTool_0.CurveParam.CenterPoint);
                    }
                }
                else if (originalSideObject2.ObjectType == CommonEnums.eShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape2, originalSideObject2 as ArcTool))
                {
                    num9 = LineHelper.LineAngle(lastCutEdgeLeadPoint_0.LoPointOnShape, curveTool_0.CurveParam.CenterPoint);
                }
                double num10 = num6 / (Math.PI * 2.0 * num7) * 360.0;
                UnitPoint unitPoint2 = HitUtil.LineEndpoint(lastCutEdgeLeadPoint_0.LoPointOnShape, ConversionHelper.DegressToRadians(num9), num7, bool0: false);
                double leadOutAngle = num9 + num10 + 180.0;
                lastCutEdgeLeadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint2, num7, leadOutAngle, bool0: true);
                lastCutEdgeLeadPoint_0.LeadOutArcCenterPoint = unitPoint2;
                lastCutEdgeLeadPoint_0.LeadOutLength = num6;
                lastCutEdgeLeadPoint_0.LeadOutRadius = num7;
                lastCutEdgeLeadPoint_0.LeadOutAngle = leadOutAngle;
                return true;
            }
            if (bool_0)
            {
                lastCutEdgeLeadPoint_0.IsLeadInAsArcSelected = false;
                double leadInLength = LeadConvertionHelper.MeasureLeadChord(idrawObject_0);
                double num11 = LineHelper.LineAngle(lastCutEdgeLeadPoint_0.LiPointOnShape, lastCutEdgeLeadPoint_0.LeadInPoint);
                double num12 = num11;
                lastCutEdgeLeadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(lastCutEdgeLeadPoint_0.LiPointOnShape, leadInLength, num12, bool0: true);
                lastCutEdgeLeadPoint_0.LeadInLength = leadInLength;
                lastCutEdgeLeadPoint_0.LeadInAngle = LineHelper.LineAngle(lastCutEdgeLeadPoint_0.LeadInPoint, lastCutEdgeLeadPoint_0.LiloPointOnShape);
                Smethod39(lastCutEdgeLeadPoint_0, configuration_0);
                return true;
            }
            lastCutEdgeLeadPoint_0.IsLeadOutAsArcSelected = false;
            double leadOutLength = LeadConvertionHelper.MeasureLeadChord(idrawObject_0);
            double num13 = LineHelper.LineAngle(lastCutEdgeLeadPoint_0.LoPointOnShape, lastCutEdgeLeadPoint_0.LeadOutPoint);
            double num14 = num13;
            lastCutEdgeLeadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(lastCutEdgeLeadPoint_0.LoPointOnShape, leadOutLength, num14, bool0: true);
            lastCutEdgeLeadPoint_0.LeadOutLength = leadOutLength;
            lastCutEdgeLeadPoint_0.LeadOutAngle = LineHelper.LineAngle(lastCutEdgeLeadPoint_0.LeadOutPoint, lastCutEdgeLeadPoint_0.LiloPointOnShape);
            return true;
        }

        private static bool Smethod28(LastCutEdgeLeadPoint lastCutEdgeLeadPoint_0, IDrawObject idrawObject_0, CurveTool curveTool_0, Configuration configuration_0, bool bool_0)
        {
            double num = Class208.Smethod1(configuration_0, bool_0: true);
            bool flag = true;
            if (idrawObject_0.ObjectType == CommonEnums.eShape.Line)
            {
                flag = false;
            }
            if (flag)
            {
                if (bool_0)
                {
                    lastCutEdgeLeadPoint_0.IsLeadInAsArcSelected = false;
                    double leadInLength = LeadConvertionHelper.MeasureLeadChord(idrawObject_0);
                    double num2 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, lastCutEdgeLeadPoint_0.LiPointOnShape);
                    IDrawObject originalSideObject = lastCutEdgeLeadPoint_0.GetOriginalSideObject(curveTool_0);
                    CloseShapeTool? originalSideCloseShape = lastCutEdgeLeadPoint_0.OriginalSideCloseShape;
                    if (originalSideObject.ObjectType == CommonEnums.eShape.Curve)
                    {
                        if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape, (CurveTool)originalSideObject))
                        {
                            num2 = LineHelper.LineAngle(lastCutEdgeLeadPoint_0.LiPointOnShape, curveTool_0.CurveParam.CenterPoint);
                        }
                    }
                    else if (originalSideObject.ObjectType == CommonEnums.eShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape, originalSideObject as ArcTool))
                    {
                        num2 = LineHelper.LineAngle(lastCutEdgeLeadPoint_0.LiPointOnShape, curveTool_0.CurveParam.CenterPoint);
                    }
                    double num3 = num2;
                    lastCutEdgeLeadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(lastCutEdgeLeadPoint_0.LiPointOnShape, leadInLength, num3, bool0: true);
                    lastCutEdgeLeadPoint_0.LeadInLength = leadInLength;
                    lastCutEdgeLeadPoint_0.LeadInAngle = LineHelper.LineAngle(lastCutEdgeLeadPoint_0.LeadInPoint, lastCutEdgeLeadPoint_0.LiPointOnShape);
                    Smethod39(lastCutEdgeLeadPoint_0, configuration_0);
                    return true;
                }
                lastCutEdgeLeadPoint_0.IsLeadOutAsArcSelected = false;
                double leadOutLength = LeadConvertionHelper.MeasureLeadChord(idrawObject_0);
                CloseShapeTool? originalSideCloseShape2 = lastCutEdgeLeadPoint_0.OriginalSideCloseShape;
                double num4 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, lastCutEdgeLeadPoint_0.LoPointOnShape);
                IDrawObject originalSideObject2 = lastCutEdgeLeadPoint_0.GetOriginalSideObject(curveTool_0);
                if (originalSideObject2.ObjectType == CommonEnums.eShape.Curve)
                {
                    if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape2, (CurveTool)originalSideObject2))
                    {
                        num4 = LineHelper.LineAngle(lastCutEdgeLeadPoint_0.LoPointOnShape, curveTool_0.CurveParam.CenterPoint);
                    }
                }
                else if (originalSideObject2.ObjectType == CommonEnums.eShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape2, originalSideObject2 as ArcTool))
                {
                    num4 = LineHelper.LineAngle(lastCutEdgeLeadPoint_0.LoPointOnShape, curveTool_0.CurveParam.CenterPoint);
                }
                double num5 = num4 - 45.0;
                lastCutEdgeLeadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(lastCutEdgeLeadPoint_0.LoPointOnShape, leadOutLength, num5, bool0: true);
                lastCutEdgeLeadPoint_0.LeadOutLength = leadOutLength;
                lastCutEdgeLeadPoint_0.LeadOutAngle = LineHelper.LineAngle(lastCutEdgeLeadPoint_0.LoPointOnShape, lastCutEdgeLeadPoint_0.LeadOutPoint);
                return true;
            }
            if (bool_0)
            {
                lastCutEdgeLeadPoint_0.IsLeadInAsArcSelected = true;
                _ = LeadStrategyHelper.GetExtraOffsetDistance(curveTool_0, lastCutEdgeLeadPoint_0.Type);
                double num6 = LeadConvertionHelper.MeasureLeadChord(idrawObject_0);
                double num7 = num6 * 5.0 / 6.28;
                double num8 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, lastCutEdgeLeadPoint_0.LiPointOnShape);
                CloseShapeTool? originalSideCloseShape3 = lastCutEdgeLeadPoint_0.OriginalSideCloseShape;
                IDrawObject originalSideObject3 = lastCutEdgeLeadPoint_0.GetOriginalSideObject(curveTool_0);
                if (originalSideObject3.ObjectType == CommonEnums.eShape.Curve)
                {
                    if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape3, (CurveTool)originalSideObject3))
                    {
                        num8 = LineHelper.LineAngle(lastCutEdgeLeadPoint_0.LiPointOnShape, curveTool_0.CurveParam.CenterPoint);
                    }
                }
                else if (originalSideObject3.ObjectType == CommonEnums.eShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape3, originalSideObject3 as ArcTool))
                {
                    num8 = LineHelper.LineAngle(lastCutEdgeLeadPoint_0.LiPointOnShape, curveTool_0.CurveParam.CenterPoint);
                }
                double num9 = num6 / (Math.PI * 2.0 * num7) * 360.0;
                UnitPoint unitPoint = HitUtil.LineEndpoint(lastCutEdgeLeadPoint_0.LiPointOnShape, ConversionHelper.DegressToRadians(num8), num7, bool0: false);
                double leadInAngle = num8 - num9 + 180.0;
                lastCutEdgeLeadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, num7, leadInAngle, bool0: true);
                lastCutEdgeLeadPoint_0.LeadInArcCenterPoint = unitPoint;
                lastCutEdgeLeadPoint_0.LeadInLength = num6;
                lastCutEdgeLeadPoint_0.LeadInRadius = num7;
                lastCutEdgeLeadPoint_0.LeadInAngle = leadInAngle;
                Smethod39(lastCutEdgeLeadPoint_0, configuration_0);
                return true;
            }
            lastCutEdgeLeadPoint_0.IsLeadOutAsArcSelected = true;
            double num10 = LeadConvertionHelper.MeasureLeadChord(idrawObject_0);
            double num11 = 3.0 * num;
            double num12 = 6.28 * num11;
            if (num10 > num12)
            {
                double extraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(curveTool_0, lastCutEdgeLeadPoint_0.Type);
                num10 = (1.5 * num) + extraOffsetDistance;
            }
            double num13 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, lastCutEdgeLeadPoint_0.LoPointOnShape);
            CloseShapeTool? originalSideCloseShape4 = lastCutEdgeLeadPoint_0.OriginalSideCloseShape;
            IDrawObject originalSideObject4 = lastCutEdgeLeadPoint_0.GetOriginalSideObject(curveTool_0);
            if (originalSideObject4.ObjectType == CommonEnums.eShape.Curve)
            {
                if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape4, (CurveTool)originalSideObject4))
                {
                    num13 = LineHelper.LineAngle(lastCutEdgeLeadPoint_0.LoPointOnShape, curveTool_0.CurveParam.CenterPoint);
                }
            }
            else if (originalSideObject4.ObjectType == CommonEnums.eShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape4, originalSideObject4 as ArcTool))
            {
                num13 = LineHelper.LineAngle(lastCutEdgeLeadPoint_0.LoPointOnShape, curveTool_0.CurveParam.CenterPoint);
            }
            double num14 = num10 / (Math.PI * 2.0 * num11) * 360.0;
            UnitPoint unitPoint2 = HitUtil.LineEndpoint(lastCutEdgeLeadPoint_0.LoPointOnShape, ConversionHelper.DegressToRadians(num13), num11, bool0: false);
            double leadOutAngle = num13 + num14 + 180.0;
            lastCutEdgeLeadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint2, num11, leadOutAngle, bool0: true);
            lastCutEdgeLeadPoint_0.LeadOutArcCenterPoint = unitPoint2;
            lastCutEdgeLeadPoint_0.LeadOutLength = num10;
            lastCutEdgeLeadPoint_0.LeadOutRadius = num11;
            lastCutEdgeLeadPoint_0.LeadOutAngle = leadOutAngle;
            return true;
        }

        private static bool Smethod29(LastCutEdgeLeadPoint lastCutEdgeLeadPoint_0, IDrawObject idrawObject_0, IDrawObject idrawObject_1, bool bool_0)
        {
            if (lastCutEdgeLeadPoint_0 != null && idrawObject_0 != null && idrawObject_1 != null)
            {
                Configuration configuration = Configuration.GetConfiguration();
                return idrawObject_1.ObjectType switch
                {
                    CommonEnums.eShape.Curve => Smethod31(lastCutEdgeLeadPoint_0, idrawObject_0, (CurveTool)idrawObject_1, configuration, bool_0),
                    CommonEnums.eShape.Line => Smethod30(lastCutEdgeLeadPoint_0, idrawObject_0, (LineTool)idrawObject_1, configuration, bool_0),
                    CommonEnums.eShape.Circle => throw new NotImplementedException(),
                    CommonEnums.eShape.Arc => throw new NotImplementedException(),
                    CommonEnums.eShape.Rectangle => throw new NotImplementedException(),
                    CommonEnums.eShape.Ellipse => throw new NotImplementedException(),
                    CommonEnums.eShape.PolyLine => throw new NotImplementedException(),
                    CommonEnums.eShape.Polygon => throw new NotImplementedException(),
                    CommonEnums.eShape.Text => throw new NotImplementedException(),
                    CommonEnums.eShape.ClosedShape => throw new NotImplementedException(),
                    CommonEnums.eShape.LeadInLeadOut => throw new NotImplementedException(),
                    CommonEnums.eShape.CAMShape => throw new NotImplementedException(),
                    CommonEnums.eShape.CuttingTool => throw new NotImplementedException(),
                    CommonEnums.eShape.Arc2 => throw new NotImplementedException(),
                    CommonEnums.eShape.Arc3 => throw new NotImplementedException(),
                    CommonEnums.eShape.BezierCurve => throw new NotImplementedException(),
                    CommonEnums.eShape.PolyBezierCurve => throw new NotImplementedException(),
                    CommonEnums.eShape.Remnant => throw new NotImplementedException(),
                    CommonEnums.eShape.Dimension => throw new NotImplementedException(),
                    CommonEnums.eShape.Insert => throw new NotImplementedException(),
                    CommonEnums.eShape.Spline => throw new NotImplementedException(),
                    CommonEnums.eShape.MText => throw new NotImplementedException(),
                    CommonEnums.eShape.RectangleUsingHeightWidth => throw new NotImplementedException(),
                    CommonEnums.eShape.RectangleUsingStartPointEndPoint => throw new NotImplementedException(),
                    CommonEnums.eShape.LineUsingInputDialog => throw new NotImplementedException(),
                    CommonEnums.eShape.CircleUsingInputDialog => throw new NotImplementedException(),
                    CommonEnums.eShape.PolygonUsingInputDialog => throw new NotImplementedException(),
                    CommonEnums.eShape.EllipseUsingInputDialog => throw new NotImplementedException(),
                    CommonEnums.eShape.ErrorTool => throw new NotImplementedException(),
                    CommonEnums.eShape.Point => throw new NotImplementedException(),
                    CommonEnums.eShape.Oval => throw new NotImplementedException(),
                    CommonEnums.eShape.RadiusSlot => throw new NotImplementedException(),
                    CommonEnums.eShape.CommonCutGuide => throw new NotImplementedException(),
                    CommonEnums.eShape.CommonCutLeadGuide => throw new NotImplementedException(),
                    CommonEnums.eShape.CommonCutLeadDirectionGuide => throw new NotImplementedException(),
                    CommonEnums.eShape.JoinTool => throw new NotImplementedException(),
                    CommonEnums.eShape.Square => throw new NotImplementedException(),
                    CommonEnums.eShape.EquilateralTriangle => throw new NotImplementedException(),
                    CommonEnums.eShape.Triangle => throw new NotImplementedException(),
                    CommonEnums.eShape.IrregularShape => throw new NotImplementedException(),
                    CommonEnums.eShape.Image => throw new NotImplementedException(),
                    CommonEnums.eShape.TextMark => throw new NotImplementedException(),
                    _ => false,
                };
            }
            return false;
        }

        private static bool Smethod30(LastCutEdgeLeadPoint lastCutEdgeLeadPoint_0, IDrawObject idrawObject_0, LineTool lineTool_0, Configuration configuration_0, bool bool_0)
        {
            double num = Class208.Smethod1(configuration_0, bool_0: false);
            bool flag = true;
            if (idrawObject_0.ObjectType is CommonEnums.eShape.Arc or CommonEnums.eShape.Curve)
            {
                flag = false;
            }
            if (flag)
            {
                if (bool_0)
                {
                    lastCutEdgeLeadPoint_0.IsLeadInAsArcSelected = true;
                    double extraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(lineTool_0, lastCutEdgeLeadPoint_0.Type);
                    double num2 = 3.0 * num;
                    double num3 = (num2 * 2.0 * 3.14 / 5.0) + extraOffsetDistance;
                    double shapeAngle = ShapeHelper.GetShapeAngle(lineTool_0);
                    double num4 = num3 / (Math.PI * 2.0 * num2) * 360.0;
                    UnitPoint unitPoint = HitUtil.LineEndpoint(lastCutEdgeLeadPoint_0.LiPointOnShape, ConversionHelper.DegressToRadians(shapeAngle + 90.0), num2, bool0: false);
                    double num5 = LineHelper.LineAngle(unitPoint, lastCutEdgeLeadPoint_0.LiPointOnShape);
                    double leadInAngle = num5 - num4;
                    lastCutEdgeLeadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, num2, leadInAngle, bool0: true);
                    lastCutEdgeLeadPoint_0.LeadInArcCenterPoint = unitPoint;
                    lastCutEdgeLeadPoint_0.LeadInLength = num3;
                    lastCutEdgeLeadPoint_0.LeadInRadius = num2;
                    lastCutEdgeLeadPoint_0.LeadInAngle = leadInAngle;
                    Smethod39(lastCutEdgeLeadPoint_0, configuration_0);
                    return true;
                }
                return false;
            }
            if (bool_0)
            {
                lastCutEdgeLeadPoint_0.IsLeadInAsArcSelected = false;
                double num6 = LineHelper.LineAngle(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint);
                double num7 = LeadConvertionHelper.MeasureLeadChord(idrawObject_0);
                double num8 = num7 * 5.0 / 6.28;
                double num9 = num7 / (Math.PI * 2.0 * num8) * 360.0;
                UnitPoint unitPoint2 = HitUtil.LineEndpoint(lastCutEdgeLeadPoint_0.LiPointOnShape, ConversionHelper.DegressToRadians(num6 + 90.0), num8, bool0: false);
                _ = LineHelper.LineAngle(unitPoint2, lastCutEdgeLeadPoint_0.LiPointOnShape) - num9;
                double num10 = num6 + 90.0;
                lastCutEdgeLeadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint2, num8, num10, bool0: true);
                lastCutEdgeLeadPoint_0.LeadInArcCenterPoint = unitPoint2;
                lastCutEdgeLeadPoint_0.LeadInLength = num7;
                lastCutEdgeLeadPoint_0.LeadInRadius = num8;
                lastCutEdgeLeadPoint_0.LeadInAngle = num10;
                Smethod39(lastCutEdgeLeadPoint_0, configuration_0);
                return true;
            }
            return false;
        }

        private static bool Smethod31(LastCutEdgeLeadPoint lastCutEdgeLeadPoint_0, IDrawObject idrawObject_0, CurveTool curveTool_0, Configuration configuration_0, bool bool_0)
        {
            double num = Class208.Smethod1(configuration_0, bool_0: false);
            bool flag = true;
            if (idrawObject_0.ObjectType is CommonEnums.eShape.Arc or CommonEnums.eShape.Curve)
            {
                flag = false;
            }
            if (flag)
            {
                if (bool_0)
                {
                    lastCutEdgeLeadPoint_0.IsLeadInAsArcSelected = true;
                    double extraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(curveTool_0, lastCutEdgeLeadPoint_0.Type);
                    double num2 = 3.0 * num;
                    double num3 = (num2 * 2.0 * 3.14 / 5.0) + extraOffsetDistance;
                    double num4 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, lastCutEdgeLeadPoint_0.LiPointOnShape);
                    num4 += 180.0;
                    CloseShapeTool? originalSideCloseShape = lastCutEdgeLeadPoint_0.OriginalSideCloseShape;
                    IDrawObject originalSideObject = lastCutEdgeLeadPoint_0.GetOriginalSideObject(curveTool_0);
                    if (originalSideObject.ObjectType == CommonEnums.eShape.Curve)
                    {
                        if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape, (CurveTool)originalSideObject))
                        {
                            num4 = LineHelper.LineAngle(lastCutEdgeLeadPoint_0.LiPointOnShape, curveTool_0.CurveParam.CenterPoint);
                        }
                    }
                    else if (originalSideObject.ObjectType == CommonEnums.eShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape, originalSideObject as ArcTool))
                    {
                        num4 = LineHelper.LineAngle(lastCutEdgeLeadPoint_0.LiPointOnShape, curveTool_0.CurveParam.CenterPoint);
                    }
                    double num5 = num3 / (Math.PI * 2.0 * num2) * 360.0;
                    UnitPoint unitPoint = HitUtil.LineEndpoint(lastCutEdgeLeadPoint_0.LiPointOnShape, ConversionHelper.DegressToRadians(num4), num2, bool0: false);
                    double leadInAngle = num4 - num5 + 180.0;
                    lastCutEdgeLeadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, num2, leadInAngle, bool0: true);
                    lastCutEdgeLeadPoint_0.LeadInArcCenterPoint = unitPoint;
                    lastCutEdgeLeadPoint_0.LeadInLength = num3;
                    lastCutEdgeLeadPoint_0.LeadInRadius = num2;
                    lastCutEdgeLeadPoint_0.LeadInAngle = leadInAngle;
                    Smethod39(lastCutEdgeLeadPoint_0, configuration_0);
                    return true;
                }
                return false;
            }
            if (bool_0)
            {
                LineTool lineSegmentFragmentFromCurve = ShapeHelper.GetLineSegmentFragmentFromCurve(curveTool_0, bool0: true);
                lastCutEdgeLeadPoint_0.IsLeadInAsArcSelected = false;
                double leadInLength = LeadConvertionHelper.MeasureLeadChord(idrawObject_0);
                _ = LineHelper.LineAngle(lastCutEdgeLeadPoint_0.LiPointOnShape, lastCutEdgeLeadPoint_0.LeadInPoint);
                double num6 = lineSegmentFragmentFromCurve.LineParam.Angle + 90.0;
                lastCutEdgeLeadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(lastCutEdgeLeadPoint_0.LiPointOnShape, leadInLength, num6, bool0: true);
                lastCutEdgeLeadPoint_0.LeadInLength = leadInLength;
                lastCutEdgeLeadPoint_0.LeadInAngle = LineHelper.LineAngle(lastCutEdgeLeadPoint_0.LeadInPoint, lastCutEdgeLeadPoint_0.LiloPointOnShape);
                Smethod39(lastCutEdgeLeadPoint_0, configuration_0);
                return true;
            }
            return false;
        }

        private static void Smethod39(LeadPoint leadPoint_0, Configuration configuration_0)
        {
            if (LeadHelper.Smethod108(leadPoint_0))
            {
                LeadHelper.Smethod110(leadPoint_0, Class208.Smethod1(configuration_0, leadPoint_0.IsOuterLead), configuration_0.IsLaserMachine);
            }
        }

        private static double Smethod40(double double_2, IDrawObject? idrawObject_0)
        {
            if (idrawObject_0 == null)
            {
                return double_2;
            }
            double num = Class208.Smethod14(idrawObject_0);
            double num2 = num * 2.0;
            if (num2.LessOrEqualsInPrecision4(25.0 * CommonConstants.MMScan))
            {
                double_2 = num2 / 4.0;
            }
            return double_2;
        }
    }
}
