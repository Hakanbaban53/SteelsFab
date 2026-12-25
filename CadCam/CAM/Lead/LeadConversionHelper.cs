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
        public static bool ConvertLead(LeadPoint leadPoint, IDrawObject geometry, bool bool0)
        {
            ArgumentNullException.ThrowIfNull(leadPoint);
            if (leadPoint.OriginalDrawObject is not CloseShapeTool contour
                || geometry == null || leadPoint.DrawObjects is not { Count: > 0 } drawObjects)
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
                if (leadPoint.IsGeneratedBasedOnNewStrategy)
                {
                    return ConvertLeadByCorner(closeShapeTool_, leadPoint, geometry, drawObjects.First(), drawObjects.Last(), bool0);
                }
                IDrawObject secondDrawObject = bool0 ? drawObjects.First() : drawObjects.Last();
                return ConvertLeadOnSingleShape(closeShapeTool_, leadPoint, geometry, secondDrawObject, bool0);
            }
            return ConvertInnerLead(closeShapeTool_, leadPoint, geometry, drawObjects.First(), drawObjects.Last(), bool0);
        }

        public static bool ConvertBevelLead(BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint0, BevelLeadPoint bevelLeadPoint0, IDrawObject drawObject, bool bool0)
        {
            return BevelLeadConversionHelper.ConvertBevelLead(bevelCloseShapeLeadPoint0, bevelLeadPoint0, drawObject, bool0);
        }

        public static bool ConvertLastCutLead(LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint0, LastCutEdgeLeadPoint lastCutEdgeLeadPoint0, IDrawObject drawObject, bool bool0)
        {
            return BevelLeadConversionHelper.ConvertLastCutLead(lastCutCloseShapeLeadPoint0, lastCutEdgeLeadPoint0, drawObject, bool0);
        }

        public static bool ConvertMicroJointLead(MicroJointCloseShapeLeadPoint microJointCloseShapeLeadPoint0, MicroJointLeadPoint microJointLeadPoint0, IDrawObject geometry, bool bool0)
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
            CloseShapeTool? closeShapeTool_ = MicroJointHelper.CreateCloseShapeFromLeadPoints(microJointCloseShapeLeadPoint0, keepMicroJoints: true);
            ArgumentNullException.ThrowIfNull(microJointLeadPoint0);
            if (geometry == null || closeShapeTool_ == null || microJointLeadPoint0.DrawObjects is not { Count: > 0 } drawObjects)
            {
                return false;
            }
            IDrawObject secondDrawObject = bool0 ? drawObjects[0] : drawObjects[^1];
            return closeShapeTool.IsOuterShape
                ? ConvertOuterMicroJointLead(closeShapeTool_, microJointLeadPoint0, geometry, secondDrawObject, configuration, bool0)
                : ConvertInnerMicroJointLead(closeShapeTool_, microJointLeadPoint0, geometry, secondDrawObject, bool0);
        }

        public static bool ConvertCutEdgeNotCutEdgeLead(CutEdgeNotCutEdgeCloseShapeLeadPoint cutEdgeNotCutEdgeCloseShapeLeadPoint0, CutEdgeNotCutEdgeLeadPoint cutEdgeNotCutEdgeLeadPoint0, IDrawObject geometry, bool bool0)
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
            if (geometry == null || closeShapeTool_ == null || cutEdgeNotCutEdgeLeadPoint0.DrawObjects is not { Count: > 0 } drawObjects)
            {
                return false;
            }
            IDrawObject secondDrawObject = bool0 ? drawObjects[0] : drawObjects[^1];
            bool flag = MicroJointHelper.HasMicroJoint(closeShapeTool);
            return closeShapeTool.IsOuterShape
                ? flag
                    ? ConvertOuterMicroJointLead(closeShapeTool_, cutEdgeNotCutEdgeLeadPoint0, geometry, secondDrawObject, configuration, bool0)
                    : ConvertOuterCutEdgeLead(cutEdgeNotCutEdgeLeadPoint0, geometry, secondDrawObject, bool0)
                : flag
                ? ConvertInnerMicroJointLead(closeShapeTool_, cutEdgeNotCutEdgeLeadPoint0, geometry, secondDrawObject, bool0)
                : ConvertInnerCutEdgeLead(cutEdgeNotCutEdgeLeadPoint0, geometry, secondDrawObject, bool0);
        }

        public static bool ConvertCloseShapeLeadUsingManualSettings(LeadPoint leadPoint, IDrawObject geometry, LeadSettings leadSettings0, bool bool0, bool isOuterShape, bool bool2)
        {
            ArgumentNullException.ThrowIfNull(leadPoint);
            ArgumentNullException.ThrowIfNull(leadSettings0);
            if (leadPoint.OriginalDrawObject == null || geometry == null || leadPoint.DrawObjects is not { Count: > 0 } drawObjects)
            {
                return false;
            }
            CloseShapeTool? closeShapeTool_ = CloseShapeTool.CreateCloseShapeFromShapes(drawObjects);
            if (closeShapeTool_ is null)
            {
                return false;
            }
            IDrawObject secondDrawObject = bool0 ? drawObjects.First() : drawObjects.Last();
            return ConvertLeadWithSettings(closeShapeTool_, leadPoint, geometry, secondDrawObject, leadSettings0, bool0, isOuterShape, bool2);
        }

        private static bool ConvertLeadByCorner(CloseShapeTool closeShape, LeadPoint leadPoint, IDrawObject firstDrawObject, IDrawObject secondDrawObject, IDrawObject thirdDrawObject, bool bool_0)
        {
            if (closeShape != null && leadPoint != null && firstDrawObject != null && secondDrawObject != null && thirdDrawObject != null)
            {
                Configuration configuration = Configuration.GetConfiguration();
                return (secondDrawObject, thirdDrawObject) switch
                {
                    (CurveTool first, CurveTool second) => ConvertLeadBetweenCurves(closeShape, leadPoint, firstDrawObject, first, second, configuration, bool_0),
                    (CurveTool curve, LineTool line) => ConvertLeadFromCurveToLine(closeShape, leadPoint, firstDrawObject, curve, line, configuration, bool_0),
                    (LineTool line, CurveTool curve) => ConvertLeadFromLineToCurve(closeShape, leadPoint, firstDrawObject, line, curve, configuration, bool_0),
                    (LineTool first, LineTool second) => ConvertLeadBetweenLines(leadPoint, firstDrawObject, first, second, configuration, bool_0),
                    _ => false
                };
            }
            return false;
        }

        private static bool ConvertLeadBetweenLines(LeadPoint leadPoint, IDrawObject drawObject, LineTool firstLine, LineTool secondLine, Configuration configuration, bool bool_0)
        {
            double num = LeadFormulas.GetCuttingOffset(configuration, isOuterLead: true);
            if (drawObject.ObjectType != CommonEnums.EShape.Line)
            {
                if (bool_0)
                {
                    leadPoint.IsLeadInAsArcSelected = false;
                    double num2 = LineHelper.LineAngle(firstLine.LineParam.StartPoint, firstLine.LineParam.EndPoint);
                    double num3 = MeasureLeadChord(drawObject);
                    double double_ = num2 + 180.0;
                    leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, num3, double_, bool0: true);
                    leadPoint.LeadInLength = num3;
                    leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LeadInPoint, leadPoint.LiloPointOnShape);
                    UpdatePiercingHole(leadPoint, configuration);
                    return true;
                }
                leadPoint.IsLeadOutAsArcSelected = false;
                double num4 = LineHelper.LineAngle(secondLine.LineParam.StartPoint, secondLine.LineParam.EndPoint);
                double num5 = MeasureLeadChord(drawObject);
                double double_2 = num4;
                leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, num5, double_2, bool0: true);
                leadPoint.LeadOutLength = num5;
                leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, leadPoint.LeadOutPoint);
                return true;
            }
            if (bool_0)
            {
                leadPoint.IsLeadInAsArcSelected = true;
                double num6 = LineHelper.LineAngle(firstLine.LineParam.StartPoint, firstLine.LineParam.EndPoint);
                double num7 = MeasureLeadChord(drawObject);
                double leadInRadius = 3.0 * num;
                double num9 = 6.28 * leadInRadius;
                if (num7 > num9)
                {
                    double extraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(firstLine, leadPoint.Type);
                    num7 = (2.0 * num) + extraOffsetDistance;
                }
                double num10 = num7 / (Math.PI * 2.0 * leadInRadius) * 360.0;
                UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(num6 + 90.0), leadInRadius, bool0: false);
                double leadInAngle = LineHelper.LineAngle(unitPoint, leadPoint.LiloPointOnShape) - num10;
                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadInRadius, leadInAngle, bool0: true);
                leadPoint.LeadInArcCenterPoint = unitPoint;
                leadPoint.LeadInLength = num7;
                leadPoint.LeadInRadius = leadInRadius;
                leadPoint.LeadInAngle = leadInAngle;
                UpdatePiercingHole(leadPoint, configuration);
                return true;
            }
            leadPoint.IsLeadOutAsArcSelected = true;
            double num12 = LineHelper.LineAngle(secondLine.LineParam.StartPoint, secondLine.LineParam.EndPoint);
            double num13 = MeasureLeadChord(drawObject);
            double leadOutRadius = 3.0 * num;
            double num15 = 6.28 * leadOutRadius;
            if (num13 > num15)
            {
                double extraOffsetDistance2 = LeadStrategyHelper.GetExtraOffsetDistance(secondLine, leadPoint.Type);
                num13 = num + extraOffsetDistance2;
            }
            double num16 = num13 / (Math.PI * 2.0 * leadOutRadius) * 360.0;
            UnitPoint leadOutArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(num12 + 90.0), leadOutRadius, bool0: false);
            double leadOutAngle = LineHelper.LineAngle(leadOutArcCenterPoint, leadPoint.LiloPointOnShape) + num16;
            leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadOutArcCenterPoint, leadOutRadius, leadOutAngle, bool0: true);
            leadPoint.LeadOutArcCenterPoint = leadOutArcCenterPoint;
            leadPoint.LeadOutLength = num13;
            leadPoint.LeadOutRadius = leadOutRadius;
            leadPoint.LeadOutAngle = leadOutAngle;
            return true;
        }

        private static bool ConvertLeadFromLineToCurve(CloseShapeTool closeShape, LeadPoint leadPoint, IDrawObject drawObject, LineTool line, CurveTool curve, Configuration configuration, bool bool_0)
        {
            double num = LeadFormulas.GetCuttingOffset(configuration, isOuterLead: true);
            bool flag = true;
            if (bool_0)
            {
                if (drawObject.ObjectType == CommonEnums.EShape.Line)
                {
                    flag = false;
                }
            }
            else if (drawObject.ObjectType is CommonEnums.EShape.Arc or CommonEnums.EShape.Curve)
            {
                flag = false;
            }
            if (flag)
            {
                if (bool_0)
                {
                    leadPoint.IsLeadInAsArcSelected = false;
                    double num2 = MeasureLeadChord(drawObject);
                    double num3 = LineHelper.LineAngle(line.LineParam.StartPoint, line.LineParam.EndPoint);
                    double double_ = num3 + 180.0;
                    leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, num2, double_, bool0: true);
                    leadPoint.LeadInLength = num2;
                    leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, leadPoint.LeadInPoint);
                    UpdatePiercingHole(leadPoint, configuration);
                    return true;
                }
                leadPoint.IsLeadOutAsArcSelected = true;
                double num4 = LineHelper.LineAngle(curve.CurveParam.CenterPoint, leadPoint.LiloPointOnShape);
                if (!ArcHelper.IsCurveCenterPointInsideShape(closeShape, curve))
                {
                    num4 = LineHelper.LineAngle(leadPoint.LiloPointOnShape, curve.CurveParam.CenterPoint);
                }
                double num5 = MeasureLeadChord(drawObject);
                double radius = curve.CurveParam.Radius;
                double num6 = 6.28 * radius;
                if (num5 > num6)
                {
                    double extraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(line, leadPoint.Type);
                    num5 = (1.5 * num) + extraOffsetDistance;
                }
                double num7 = num5 / (Math.PI * 2.0 * radius) * 360.0;
                UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(num4), radius, bool0: false);
                double leadOutAngle = num4 + num7 + 180.0;
                leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint, radius, leadOutAngle, bool0: true);
                leadPoint.LeadOutArcCenterPoint = unitPoint;
                leadPoint.LeadOutLength = num5;
                leadPoint.LeadOutRadius = radius;
                leadPoint.LeadOutAngle = leadOutAngle;
                return true;
            }
            if (bool_0)
            {
                leadPoint.IsLeadInAsArcSelected = true;
                double num9 = LineHelper.LineAngle(line.LineParam.StartPoint, line.LineParam.EndPoint);
                double num10 = MeasureLeadChord(drawObject);
                double leadInRadius = 3.0 * num;
                double num12 = 6.28 * leadInRadius;
                if (num10 > num12)
                {
                    double extraOffsetDistance2 = LeadStrategyHelper.GetExtraOffsetDistance(line, leadPoint.Type);
                    num10 = (2.0 * num) + extraOffsetDistance2;
                }
                double num13 = num10 / (Math.PI * 2.0 * leadInRadius) * 360.0;
                UnitPoint leadInArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(num9 + 90.0), leadInRadius, bool0: false);
                double leadInAngle = LineHelper.LineAngle(leadInArcCenterPoint, leadPoint.LiloPointOnShape) - num13;
                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadInArcCenterPoint, leadInRadius, leadInAngle, bool0: true);
                leadPoint.LeadInArcCenterPoint = leadInArcCenterPoint;
                leadPoint.LeadInLength = num10;
                leadPoint.LeadInRadius = leadInRadius;
                leadPoint.LeadInAngle = leadInAngle;
                UpdatePiercingHole(leadPoint, configuration);
                return true;
            }
            leadPoint.IsLeadOutAsArcSelected = false;
            double num15 = MeasureLeadChord(drawObject);
            double num16 = LineHelper.LineAngle(leadPoint.LiloPointOnShape, leadPoint.LeadOutPoint);
            double double_2 = num16;
            leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, num15, double_2, bool0: true);
            leadPoint.LeadOutLength = num15;
            leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LeadOutPoint, leadPoint.LiloPointOnShape);
            return true;
        }

        private static bool ConvertLeadFromCurveToLine(CloseShapeTool closeShape, LeadPoint leadPoint, IDrawObject drawObject, CurveTool curve, LineTool line, Configuration configuration, bool bool_0)
        {
            bool flag = true;
            double num = LeadFormulas.GetCuttingOffset(configuration, isOuterLead: true);
            if (bool_0)
            {
                if (drawObject.ObjectType is CommonEnums.EShape.Arc or CommonEnums.EShape.Curve)
                {
                    flag = false;
                }
            }
            else if (drawObject.ObjectType == CommonEnums.EShape.Line)
            {
                flag = false;
            }
            if (flag)
            {
                if (bool_0)
                {
                    leadPoint.IsLeadInAsArcSelected = true;
                    double num2 = MeasureLeadChord(drawObject);
                    double radius = curve.CurveParam.Radius;
                    double num3 = 6.28 * radius;
                    if (num2 > num3)
                    {
                        double extraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(curve, leadPoint.Type);
                        num2 = (2.0 * num) + extraOffsetDistance;
                    }
                    double num4 = LineHelper.LineAngle(curve.CurveParam.CenterPoint, leadPoint.LiloPointOnShape);
                    if (!ArcHelper.IsCurveCenterPointInsideShape(closeShape, curve))
                    {
                        num4 = LineHelper.LineAngle(leadPoint.LiloPointOnShape, curve.CurveParam.CenterPoint);
                    }
                    double num5 = num2 / (Math.PI * 2.0 * radius) * 360.0;
                    UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(num4), radius, bool0: false);
                    double leadInAngle = num4 - num5 + 180.0;
                    leadPoint.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, radius, leadInAngle, bool0: true);
                    leadPoint.LeadInArcCenterPoint = unitPoint;
                    leadPoint.LeadInLength = num2;
                    leadPoint.LeadInRadius = radius;
                    leadPoint.LeadInAngle = leadInAngle;
                    UpdatePiercingHole(leadPoint, configuration);
                    return true;
                }
                leadPoint.IsLeadOutAsArcSelected = false;
                double num7 = MeasureLeadChord(drawObject);
                double double_ = LineHelper.LineAngle(line.LineParam.StartPoint, line.LineParam.EndPoint);
                leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, num7, double_, bool0: true);
                leadPoint.LeadOutLength = num7;
                leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, leadPoint.LeadOutPoint);
                return true;
            }
            if (bool_0)
            {
                leadPoint.IsLeadInAsArcSelected = false;
                double num8 = MeasureLeadChord(drawObject);
                double num9 = LineHelper.LineAngle(leadPoint.LiloPointOnShape, leadPoint.LeadInPoint);
                double double_2 = num9;
                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, num8, double_2, bool0: true);
                leadPoint.LeadInLength = num8;
                leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LeadInPoint, leadPoint.LiloPointOnShape);
                UpdatePiercingHole(leadPoint, configuration);
                return true;
            }
            leadPoint.IsLeadOutAsArcSelected = true;
            double num10 = LineHelper.LineAngle(line.LineParam.StartPoint, line.LineParam.EndPoint);
            double num11 = MeasureLeadChord(drawObject);
            double leadOutRadius = 3.0 * num;
            double num13 = 6.28 * leadOutRadius;
            if (num11 > num13)
            {
                double extraOffsetDistance2 = LeadStrategyHelper.GetExtraOffsetDistance(line, leadPoint.Type);
                num11 = (1.5 * num) + extraOffsetDistance2;
            }
            double num14 = num11 / (Math.PI * 2.0 * leadOutRadius) * 360.0;
            UnitPoint leadOutArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(num10 + 90.0), leadOutRadius, bool0: false);
            double leadOutAngle = LineHelper.LineAngle(leadOutArcCenterPoint, leadPoint.LiloPointOnShape) + num14;
            leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadOutArcCenterPoint, leadOutRadius, leadOutAngle, bool0: true);
            leadPoint.LeadOutArcCenterPoint = leadOutArcCenterPoint;
            leadPoint.LeadOutLength = num11;
            leadPoint.LeadOutRadius = leadOutRadius;
            leadPoint.LeadOutAngle = leadOutAngle;
            return true;
        }

        private static bool ConvertLeadBetweenCurves(CloseShapeTool closeShape, LeadPoint leadPoint, IDrawObject drawObject, CurveTool firstCurve, CurveTool secondCurve, Configuration configuration, bool bool_0)
        {
            double num = LeadFormulas.GetCuttingOffset(configuration, isOuterLead: true);
            bool flag = true;
            if (drawObject.ObjectType is CommonEnums.EShape.Arc or CommonEnums.EShape.Curve)
            {
                flag = false;
            }
            if (flag)
            {
                if (bool_0)
                {
                    leadPoint.IsLeadInAsArcSelected = true;
                    double num2 = MeasureLeadChord(drawObject);
                    double leadInRadius = num2 * 5.0 / 6.28;
                    double num4 = LineHelper.LineAngle(firstCurve.CurveParam.CenterPoint, leadPoint.LiloPointOnShape);
                    if (!ArcHelper.IsCurveCenterPointInsideShape(closeShape, firstCurve))
                    {
                        num4 = LineHelper.LineAngle(leadPoint.LiloPointOnShape, firstCurve.CurveParam.CenterPoint);
                    }
                    double num5 = num2 / (Math.PI * 2.0 * leadInRadius) * 360.0;
                    UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(num4), leadInRadius, bool0: false);
                    double leadInAngle = num4 - num5 + 180.0;
                    leadPoint.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadInRadius, leadInAngle, bool0: true);
                    leadPoint.LeadInArcCenterPoint = unitPoint;
                    leadPoint.LeadInLength = num2;
                    leadPoint.LeadInRadius = leadInRadius;
                    leadPoint.LeadInAngle = leadInAngle;
                    UpdatePiercingHole(leadPoint, configuration);
                    return true;
                }
                leadPoint.IsLeadOutAsArcSelected = true;
                double num7 = MeasureLeadChord(drawObject);
                double leadOutRadius = 3.0 * num;
                double num9 = 6.28 * leadOutRadius;
                if (num7 > num9)
                {
                    double extraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(secondCurve, leadPoint.Type);
                    num7 = (1.5 * num) + extraOffsetDistance;
                }
                double num10 = LineHelper.LineAngle(secondCurve.CurveParam.CenterPoint, leadPoint.LiloPointOnShape);
                if (!ArcHelper.IsCurveCenterPointInsideShape(closeShape, secondCurve))
                {
                    num10 = LineHelper.LineAngle(leadPoint.LiloPointOnShape, secondCurve.CurveParam.CenterPoint);
                }
                double num11 = num7 / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                UnitPoint leadOutArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(num10), leadOutRadius, bool0: false);
                double leadOutAngle = num10 + num11 + 180.0;
                leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadOutArcCenterPoint, leadOutRadius, leadOutAngle, bool0: true);
                leadPoint.LeadOutArcCenterPoint = leadOutArcCenterPoint;
                leadPoint.LeadOutLength = num7;
                leadPoint.LeadOutRadius = leadOutRadius;
                leadPoint.LeadOutAngle = leadOutAngle;
                return true;
            }
            if (bool_0)
            {
                leadPoint.IsLeadInAsArcSelected = false;
                double num13 = MeasureLeadChord(drawObject);
                double num14 = LineHelper.LineAngle(leadPoint.LiloPointOnShape, leadPoint.LeadInPoint);
                double double_ = num14;
                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, num13, double_, bool0: true);
                leadPoint.LeadInLength = num13;
                leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LeadInPoint, leadPoint.LiloPointOnShape);
                UpdatePiercingHole(leadPoint, configuration);
                return true;
            }
            leadPoint.IsLeadOutAsArcSelected = false;
            double num15 = MeasureLeadChord(drawObject);
            double num16 = LineHelper.LineAngle(leadPoint.LiloPointOnShape, leadPoint.LeadOutPoint);
            double double_2 = num16;
            leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, num15, double_2, bool0: true);
            leadPoint.LeadOutLength = num15;
            leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LeadOutPoint, leadPoint.LiloPointOnShape);
            return true;
        }

        private static bool ConvertLeadOnSingleShape(CloseShapeTool closeShape, LeadPoint leadPoint, IDrawObject firstDrawObject, IDrawObject secondDrawObject, bool bool_0)
        {
            Configuration configuration = Configuration.GetConfiguration();
            double num = LeadFormulas.GetCuttingOffset(configuration, isOuterLead: true);
            bool flag = true;
            if (firstDrawObject.ObjectType is CommonEnums.EShape.Arc or CommonEnums.EShape.Curve)
            {
                flag = false;
            }
            if (flag)
            {
                if (bool_0)
                {
                    leadPoint.IsLeadInAsArcSelected = true;
                    double num2 = MeasureLeadChord(firstDrawObject);
                    double leadInRadius = num2 * 5.0 / 6.28;
                    if (num2 != 0.0 && leadInRadius != 0.0)
                    {
                        if (secondDrawObject is LineTool lineEdge)
                        {
                            double num4 = num2 / (Math.PI * 2.0 * leadInRadius) * 360.0;
                            UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(lineEdge.LineParam.Angle + 90.0), leadInRadius, bool0: false);
                            double num5 = LineHelper.LineAngle(unitPoint, leadPoint.LiloPointOnShape);
                            double double_ = num5 - num4;
                            leadPoint.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadInRadius, double_, bool0: true);
                            leadPoint.LeadInArcCenterPoint = unitPoint;
                            leadPoint.LeadInLength = num2;
                            leadPoint.LeadInRadius = leadInRadius;
                        }
                        else if (secondDrawObject.ObjectType == CommonEnums.EShape.Curve)
                        {
                            CurveParameter curveParam = ((CurveTool)secondDrawObject).CurveParam;
                            double num6 = LineHelper.LineAngle(curveParam.CenterPoint, leadPoint.LiloPointOnShape);
                            double num7 = BevelShapeHelper.GetTransitionBevelOffset(secondDrawObject);
                            UnitPoint unitPoint_ = HitUtil.LineEndpointFloating(curveParam.CenterPoint, ConversionHelper.DegressToRadians(num6), curveParam.Radius + num7 + CommonConstants.MMScan, roundToWhole: false);
                            if (closeShape.IsPointInside(unitPoint_))
                            {
                                num6 += 180.0;
                            }
                            double num8 = num2 / (Math.PI * 2.0 * leadInRadius) * 360.0;
                            UnitPoint leadInArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(num6), leadInRadius, bool0: false);
                            double double_2 = num6 - num8 + 180.0;
                            leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadInArcCenterPoint, leadInRadius, double_2, bool0: true);
                            leadPoint.LeadInArcCenterPoint = leadInArcCenterPoint;
                            leadPoint.LeadInLength = num2;
                            leadPoint.LeadInRadius = leadInRadius;
                        }
                        UpdatePiercingHole(leadPoint, configuration);
                        return true;
                    }
                    leadPoint.LeadInPoint = leadPoint.LiloPointOnShape;
                    leadPoint.LeadInArcCenterPoint = leadPoint.LiloPointOnShape;
                    return true;
                }
                leadPoint.IsLeadOutAsArcSelected = true;
                double leadChord = MeasureLeadChord(firstDrawObject);
                double leadOutRadius = 3.0 * num;
                double num11 = 6.28 * leadOutRadius;
                if (leadChord > num11)
                {
                    double extraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(secondDrawObject, leadPoint.Type);
                    leadChord = (1.5 * num) + extraOffsetDistance;
                }
                if (leadChord != 0.0 && leadOutRadius != 0.0)
                {
                    if (secondDrawObject is LineTool lineEdge)
                    {
                        double num12 = leadChord / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                        UnitPoint leadOutArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(lineEdge.LineParam.Angle + 90.0), leadOutRadius, bool0: false);
                        double num13 = LineHelper.LineAngle(leadOutArcCenterPoint, leadPoint.LiloPointOnShape);
                        double double_3 = num13 + num12;
                        leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadOutArcCenterPoint, leadOutRadius, double_3, bool0: true);
                        leadPoint.LeadOutArcCenterPoint = leadOutArcCenterPoint;
                        leadPoint.LeadOutRadius = leadOutRadius;
                    }
                    else if (secondDrawObject.ObjectType == CommonEnums.EShape.Curve)
                    {
                        CurveParameter curveParam2 = ((CurveTool)secondDrawObject).CurveParam;
                        double num14 = LineHelper.LineAngle(curveParam2.CenterPoint, leadPoint.LiloPointOnShape);
                        double num15 = BevelShapeHelper.GetTransitionBevelOffset(secondDrawObject);
                        UnitPoint otherUnitPoint = HitUtil.LineEndpointFloating(curveParam2.CenterPoint, ConversionHelper.DegressToRadians(num14), curveParam2.Radius + num15 + CommonConstants.MMScan, roundToWhole: false);
                        if (closeShape.IsPointInside(otherUnitPoint))
                        {
                            num14 += 180.0;
                        }
                        double num16 = leadChord / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                        UnitPoint otherLeadOutArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(num14), leadOutRadius, bool0: false);
                        double double_4 = num14 + num16 + 180.0;
                        leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(otherLeadOutArcCenterPoint, leadOutRadius, double_4, bool0: true);
                        leadPoint.LeadOutArcCenterPoint = otherLeadOutArcCenterPoint;
                        leadPoint.LeadOutRadius = leadOutRadius;
                    }
                    return true;
                }
                leadPoint.LeadOutPoint = leadPoint.LiloPointOnShape;
                leadPoint.LeadOutArcCenterPoint = leadPoint.LiloPointOnShape;
                return true;
            }
            if (bool_0)
            {
                leadPoint.IsLeadInAsArcSelected = false;
                double num17 = MeasureLeadChord(firstDrawObject);
                double num18 = LineHelper.LineAngle(leadPoint.LiloPointOnShape, leadPoint.LeadInPoint);
                double double_5 = num18;
                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, num17, double_5, bool0: true);
                leadPoint.LeadInLength = num17;
                leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LeadInPoint, leadPoint.LiloPointOnShape);
                UpdatePiercingHole(leadPoint, configuration);
                return true;
            }
            leadPoint.IsLeadOutAsArcSelected = false;
            double leadOutLength = MeasureLeadChord(firstDrawObject);
            double num20 = LineHelper.LineAngle(leadPoint.LiloPointOnShape, leadPoint.LeadOutPoint);
            double double_6 = num20;
            leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength, double_6, bool0: true);
            leadPoint.LeadOutLength = leadOutLength;
            leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LeadOutPoint, leadPoint.LiloPointOnShape);
            return true;
        }

        private static bool ConvertInnerLead(CloseShapeTool? closeShape, LeadPoint leadPoint, IDrawObject firstDrawObject, IDrawObject firstSecondDrawObject, IDrawObject secondSecondDrawObject, bool bool_0)
        {
            if (closeShape != null && leadPoint != null && firstDrawObject != null && firstSecondDrawObject != null && secondSecondDrawObject != null)
            {
                Configuration configuration = Configuration.GetConfiguration();
                return bool_0
                    ? ConvertInnerLeadIn(closeShape, leadPoint, firstDrawObject, firstSecondDrawObject, configuration)
                    : ConvertInnerLeadOut(closeShape, leadPoint, firstDrawObject, secondSecondDrawObject, configuration);
            }
            return false;
        }

        private static bool ConvertInnerLeadIn(CloseShapeTool closeShape, LeadPoint leadPoint, IDrawObject firstDrawObject, IDrawObject secondDrawObject, Configuration configuration)
        {
            double num = LeadFormulas.GetCuttingOffset(configuration, isOuterLead: false);
            bool flag = true;
            if (firstDrawObject.ObjectType is CommonEnums.EShape.Arc or CommonEnums.EShape.Curve)
            {
                flag = false;
            }
            switch (secondDrawObject)
            {
                default:
                    return false;
                case CurveTool curve when curve.ObjectType == CommonEnums.EShape.Curve:
                    {
                        if (flag)
                        {
                            leadPoint.IsLeadInAsArcSelected = true;
                            CurveTool curveTool = curve;
                            double num10 = MeasureLeadChord(firstDrawObject);
                            double double_3 = 3.0 * num;
                            double_3 = LimitArcRadiusForSmallHole(double_3, curveTool);
                            double num11 = 6.28 * double_3;
                            if (num10 > num11)
                            {
                                double extraOffsetDistance2 = LeadStrategyHelper.GetExtraOffsetDistance(secondDrawObject, leadPoint.Type);
                                num10 = (double_3 * 2.0 * 3.14 / 5.0) + extraOffsetDistance2;
                            }
                            double num12 = LineHelper.LineAngle(curveTool.CurveParam.CenterPoint, leadPoint.LiloPointOnShape);
                            if (!closeShape.IsPointInside(curveTool.CurveParam.CenterPoint))
                            {
                                num12 += 180.0;
                            }
                            leadPoint.LeadInRadius = double_3;
                            leadPoint.LeadInLength = num10;
                            bool flag2 = true;
                            while (num10 != 0.0 && double_3 != 0.0)
                            {
                                double num13 = num10 / (Math.PI * 2.0 * double_3) * 360.0;
                                UnitPoint leadInArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(num12 + 180.0), double_3, bool0: false);
                                double double_4 = num12 - num13;
                                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadInArcCenterPoint, double_3, double_4, bool0: true);
                                leadPoint.LeadInArcCenterPoint = leadInArcCenterPoint;
                                leadPoint.LeadInRadius = double_3;
                                if (!closeShape.IsLeadPointValid(leadPoint.LeadInPoint, leadPoint.IsOuterLead) && flag2)
                                {
                                    num12 += 180.0;
                                    flag2 = false;
                                    continue;
                                }
                                UpdatePiercingHole(leadPoint, configuration);
                                return true;
                            }
                            leadPoint.LeadInPoint = leadPoint.LiloPointOnShape;
                            leadPoint.LeadInArcCenterPoint = leadPoint.LiloPointOnShape;
                            return true;
                        }
                        leadPoint.IsLeadInAsArcSelected = false;
                        double num14 = MeasureLeadChord(firstDrawObject);
                        double num15 = LineHelper.LineAngle(leadPoint.LiloPointOnShape, leadPoint.LeadInPoint);
                        double double_5 = num15;
                        leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, num14, double_5, bool0: true);
                        leadPoint.LeadInLength = num14;
                        leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LeadInPoint, leadPoint.LiloPointOnShape);
                        UpdatePiercingHole(leadPoint, configuration);
                        return true;
                    }
                case LineTool lineTool:
                    {
                        if (flag)
                        {
                            leadPoint.IsLeadInAsArcSelected = true;
                            double leadChord = MeasureLeadChord(firstDrawObject);
                            double num3 = 3.0 * num;
                            double num4 = 6.28 * num3;
                            if (leadChord > num4)
                            {
                                double extraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(secondDrawObject, leadPoint.Type);
                                leadChord = (num3 * 2.0 * 3.14 / 5.0) + extraOffsetDistance;
                            }
                            double num5 = LineHelper.LineAngle(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint);
                            double num6 = leadChord / (Math.PI * 2.0 * num3) * 360.0;
                            UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(num5 + 90.0), num3, bool0: false);
                            double num7 = LineHelper.LineAngle(unitPoint, leadPoint.LiloPointOnShape);
                            if (leadChord != 0.0 && num3 != 0.0)
                            {
                                double double_ = num7 - num6;
                                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, num3, double_, bool0: true);
                                leadPoint.LeadInArcCenterPoint = unitPoint;
                                leadPoint.LeadInRadius = num3;
                            }
                            else
                            {
                                leadPoint.LeadInPoint = leadPoint.LiloPointOnShape;
                                leadPoint.LeadInArcCenterPoint = leadPoint.LiloPointOnShape;
                            }
                            UpdatePiercingHole(leadPoint, configuration);
                            return true;
                        }
                        leadPoint.IsLeadInAsArcSelected = false;
                        double num8 = MeasureLeadChord(firstDrawObject);
                        double num9 = LineHelper.LineAngle(leadPoint.LiloPointOnShape, leadPoint.LeadInPoint);
                        double double_2 = num9;
                        leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, num8, double_2, bool0: true);
                        leadPoint.LeadInLength = num8;
                        leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LeadInPoint, leadPoint.LiloPointOnShape);
                        UpdatePiercingHole(leadPoint, configuration);
                        return true;
                    }
            }
        }

        private static bool ConvertInnerLeadOut(CloseShapeTool closeShape, LeadPoint leadPoint, IDrawObject firstDrawObject, IDrawObject secondDrawObject, Configuration configuration)
        {
            double num = LeadFormulas.GetCuttingOffset(configuration, isOuterLead: false);
            bool flag = true;
            if (firstDrawObject.ObjectType == CommonEnums.EShape.Line)
            {
                flag = false;
            }
            switch (secondDrawObject)
            {
                default:
                    return false;
                case CurveTool curve when curve.ObjectType == CommonEnums.EShape.Curve:
                    {
                        if (flag)
                        {
                            leadPoint.IsLeadOutAsArcSelected = false;
                            double num10 = MeasureLeadChord(firstDrawObject);
                            double num11 = LineHelper.LineAngle(leadPoint.LiloPointOnShape, leadPoint.LeadOutPoint);
                            double double_3 = num11;
                            leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, num10, double_3, bool0: true);
                            leadPoint.LeadOutLength = num10;
                            leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LeadOutPoint, leadPoint.LiloPointOnShape);
                            return true;
                        }
                        leadPoint.IsLeadOutAsArcSelected = true;
                        CurveTool curveTool = curve;
                        double num12 = MeasureLeadChord(firstDrawObject);
                        double double_4 = 3.0 * num;
                        double_4 = LimitArcRadiusForSmallHole(double_4, curveTool);
                        double num13 = 6.28 * double_4;
                        if (num12 > num13)
                        {
                            num12 = CommonConstants.MMScan;
                        }
                        double num14 = LineHelper.LineAngle(curveTool.CurveParam.CenterPoint, leadPoint.LiloPointOnShape);
                        if (!closeShape.IsPointInside(curveTool.CurveParam.CenterPoint))
                        {
                            num14 += 180.0;
                        }
                        leadPoint.LeadOutRadius = double_4;
                        leadPoint.LeadOutLength = num12;
                        bool flag2 = true;
                        while (num12 != 0.0 && double_4 != 0.0)
                        {
                            double num15 = num12 / (Math.PI * 2.0 * double_4) * 360.0;
                            UnitPoint leadOutArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(num14 + 180.0), double_4, bool0: false);
                            double double_5 = num14 + num15;
                            leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadOutArcCenterPoint, double_4, double_5, bool0: true);
                            leadPoint.LeadOutArcCenterPoint = leadOutArcCenterPoint;
                            leadPoint.LeadOutRadius = double_4;
                            leadPoint.LeadOutLength = num12;
                            if (!closeShape.IsLeadPointValid(leadPoint.LeadInPoint, leadPoint.IsOuterLead) && flag2)
                            {
                                num14 += 180.0;
                                flag2 = false;
                                continue;
                            }
                            return true;
                        }
                        leadPoint.LeadOutPoint = leadPoint.LiloPointOnShape;
                        leadPoint.LeadOutArcCenterPoint = leadPoint.LiloPointOnShape;
                        return true;
                    }
                case LineTool lineTool:
                    {
                        if (flag)
                        {
                            leadPoint.IsLeadOutAsArcSelected = false;
                            double num2 = MeasureLeadChord(firstDrawObject);
                            double num3 = LineHelper.LineAngle(leadPoint.LiloPointOnShape, leadPoint.LeadOutPoint);
                            double double_ = num3;
                            leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, num2, double_, bool0: true);
                            leadPoint.LeadOutLength = num2;
                            leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LeadOutPoint, leadPoint.LiloPointOnShape);
                            return true;
                        }
                        leadPoint.IsLeadOutAsArcSelected = true;
                        double num4 = MeasureLeadChord(firstDrawObject);
                        double num5 = 3.0 * num;
                        double num6 = 6.28 * num5;
                        if (num4 > num6)
                        {
                            num4 = CommonConstants.MMScan;
                        }
                        double num7 = LineHelper.LineAngle(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint);
                        double num8 = num4 / (Math.PI * 2.0 * num5) * 360.0;
                        UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(num7 + 90.0), num5, bool0: false);
                        double num9 = LineHelper.LineAngle(unitPoint, leadPoint.LiloPointOnShape);
                        if (num4 != 0.0 && num5 != 0.0)
                        {
                            double double_2 = num9 + num8;
                            leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint, num5, double_2, bool0: true);
                            leadPoint.LeadOutArcCenterPoint = unitPoint;
                            leadPoint.LeadOutRadius = num5;
                            leadPoint.LeadOutLength = num4;
                        }
                        else
                        {
                            leadPoint.LeadOutPoint = leadPoint.LiloPointOnShape;
                            leadPoint.LeadOutArcCenterPoint = leadPoint.LiloPointOnShape;
                        }
                        return true;
                    }
            }
        }

        private static bool ConvertOuterMicroJointLead(CloseShapeTool closeShape, LeadPoint leadPoint, IDrawObject firstDrawObject, IDrawObject secondDrawObject, Configuration configuration, bool bool_0)
        {
            double num = LeadFormulas.GetCuttingOffset(configuration, isOuterLead: true);
            bool flag = true;
            if (firstDrawObject.ObjectType == CommonEnums.EShape.Line)
            {
                flag = false;
            }
            if (flag)
            {
                if (bool_0)
                {
                    leadPoint.IsLeadInAsArcSelected = false;
                    double num2 = 0.0;
                    if (secondDrawObject is LineTool lineEdge)
                    {
                        num2 = ShapeHelper.GetShapeAngle(lineEdge);
                    }
                    else if (secondDrawObject.ObjectType == CommonEnums.EShape.Curve)
                    {
                        LineTool lineSegmentFragmentFromCurve = ShapeHelper.GetLineSegmentFragmentFromCurve((CurveTool)secondDrawObject, bool0: true);
                        num2 = lineSegmentFragmentFromCurve.LineParam.Angle;
                    }
                    double double_ = num2 + 90.0;
                    double num3 = MeasureLeadChord(firstDrawObject);
                    leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiPointOnShape, num3, double_, bool0: true);
                    leadPoint.LeadInLength = num3;
                    leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LeadInPoint, leadPoint.LiloPointOnShape);
                    UpdatePiercingHole(leadPoint, configuration);
                    return true;
                }
                leadPoint.IsLeadOutAsArcSelected = false;
                double num4 = 0.0;
                if (secondDrawObject.ObjectType == CommonEnums.EShape.Line)
                {
                    num4 = ShapeHelper.GetShapeAngle(secondDrawObject);
                }
                else if (secondDrawObject.ObjectType == CommonEnums.EShape.Curve)
                {
                    LineTool lineSegmentFragmentFromCurve2 = ShapeHelper.GetLineSegmentFragmentFromCurve((CurveTool)secondDrawObject, bool0: false);
                    num4 = lineSegmentFragmentFromCurve2.LineParam.Angle;
                }
                double double_2 = num4 + 180.0 - 90.0;
                double num5 = MeasureLeadChord(firstDrawObject);
                leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LoPointOnShape, num5, double_2, bool0: true);
                leadPoint.LeadOutLength = num5;
                leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LoPointOnShape, leadPoint.LeadOutPoint);
                return true;
            }
            if (bool_0)
            {
                leadPoint.IsLeadInAsArcSelected = true;
                double num6 = MeasureLeadChord(firstDrawObject);
                double leadInRadius = num6 * 5.0 / 6.28;
                if (num6 != 0.0 && leadInRadius != 0.0)
                {
                    if (secondDrawObject is LineTool leadInEdge)
                    {
                        double num8 = num6 / (Math.PI * 2.0 * leadInRadius) * 360.0;
                        UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint.LiPointOnShape, ConversionHelper.DegressToRadians(leadInEdge.LineParam.Angle + 90.0), leadInRadius, bool0: false);
                        double num9 = LineHelper.LineAngle(unitPoint, leadPoint.LiPointOnShape);
                        double double_3 = num9 - num8;
                        leadPoint.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadInRadius, double_3, bool0: true);
                        leadPoint.LeadInArcCenterPoint = unitPoint;
                        leadPoint.LeadInLength = num6;
                        leadPoint.LeadInRadius = leadInRadius;
                    }
                    else if (secondDrawObject.ObjectType == CommonEnums.EShape.Curve)
                    {
                        CurveParameter curveParam = ((CurveTool)secondDrawObject).CurveParam;
                        double num10 = LineHelper.LineAngle(curveParam.CenterPoint, leadPoint.LiPointOnShape);
                        double num11 = BevelShapeHelper.GetTransitionBevelOffset(secondDrawObject);
                        UnitPoint unitPoint_ = HitUtil.LineEndpointFloating(curveParam.CenterPoint, ConversionHelper.DegressToRadians(num10), curveParam.Radius + num11 + CommonConstants.MMScan, roundToWhole: false);
                        if (closeShape.IsPointInside(unitPoint_))
                        {
                            num10 += 180.0;
                        }
                        double num12 = num6 / (Math.PI * 2.0 * leadInRadius) * 360.0;
                        UnitPoint leadInArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LiPointOnShape, ConversionHelper.DegressToRadians(num10), leadInRadius, bool0: false);
                        double double_4 = num10 - num12 + 180.0;
                        leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadInArcCenterPoint, leadInRadius, double_4, bool0: true);
                        leadPoint.LeadInArcCenterPoint = leadInArcCenterPoint;
                        leadPoint.LeadInLength = num6;
                        leadPoint.LeadInRadius = leadInRadius;
                    }
                    UpdatePiercingHole(leadPoint, configuration);
                    return true;
                }
                leadPoint.LeadInPoint = leadPoint.LiPointOnShape;
                leadPoint.LeadInArcCenterPoint = leadPoint.LiPointOnShape;
                return true;
            }
            leadPoint.IsLeadOutAsArcSelected = true;
            double num13 = MeasureLeadChord(firstDrawObject);
            double leadOutRadius = 3.0 * num;
            double num15 = 6.28 * leadOutRadius;
            if (num13 > num15)
            {
                double extraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(secondDrawObject, leadPoint.Type);
                num13 = (1.5 * num) + extraOffsetDistance;
            }
            if (num13 != 0.0 && leadOutRadius != 0.0)
            {
                if (secondDrawObject is LineTool lineEdge)
                {
                    double num16 = num13 / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                    UnitPoint leadOutArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LoPointOnShape, ConversionHelper.DegressToRadians(lineEdge.LineParam.Angle + 90.0), leadOutRadius, bool0: false);
                    double num17 = LineHelper.LineAngle(leadOutArcCenterPoint, leadPoint.LoPointOnShape);
                    double double_5 = num17 + num16;
                    leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadOutArcCenterPoint, leadOutRadius, double_5, bool0: true);
                    leadPoint.LeadOutArcCenterPoint = leadOutArcCenterPoint;
                    leadPoint.LeadOutLength = num13;
                    leadPoint.LeadOutRadius = leadOutRadius;
                }
                else if (secondDrawObject.ObjectType == CommonEnums.EShape.Curve)
                {
                    CurveParameter curveParam2 = ((CurveTool)secondDrawObject).CurveParam;
                    double num18 = LineHelper.LineAngle(curveParam2.CenterPoint, leadPoint.LoPointOnShape);
                    double num19 = BevelShapeHelper.GetTransitionBevelOffset(secondDrawObject);
                    UnitPoint otherUnitPoint = HitUtil.LineEndpointFloating(curveParam2.CenterPoint, ConversionHelper.DegressToRadians(num18), curveParam2.Radius + num19 + CommonConstants.MMScan, roundToWhole: false);
                    if (closeShape.IsPointInside(otherUnitPoint))
                    {
                        num18 += 180.0;
                    }
                    double num20 = num13 / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                    UnitPoint otherLeadOutArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LoPointOnShape, ConversionHelper.DegressToRadians(num18), leadOutRadius, bool0: false);
                    double double_6 = num18 + num20 + 180.0;
                    leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(otherLeadOutArcCenterPoint, leadOutRadius, double_6, bool0: true);
                    leadPoint.LeadOutArcCenterPoint = otherLeadOutArcCenterPoint;
                    leadPoint.LeadOutLength = num13;
                    leadPoint.LeadOutRadius = leadOutRadius;
                }
                return true;
            }
            leadPoint.LeadOutPoint = leadPoint.LoPointOnShape;
            leadPoint.LeadOutArcCenterPoint = leadPoint.LoPointOnShape;
            return true;
        }

        private static bool ConvertInnerMicroJointLead(CloseShapeTool? closeShape, LeadPoint? leadPoint, IDrawObject? firstDrawObject, IDrawObject? secondDrawObject, bool bool_0)
        {
            if (closeShape == null)
            {
                return false;
            }
            if (leadPoint == null)
            {
                return false;
            }
            if (firstDrawObject == null)
            {
                return false;
            }
            if (secondDrawObject == null)
            {
                return false;
            }
            Configuration configuration = Configuration.GetConfiguration();
            return bool_0
                ? ConvertInnerMicroJointLeadIn(closeShape, leadPoint, firstDrawObject, secondDrawObject, configuration)
                : ConvertInnerMicroJointLeadOut(closeShape, leadPoint, firstDrawObject, secondDrawObject, configuration);
        }

        private static bool ConvertInnerMicroJointLeadIn(CloseShapeTool closeShape, LeadPoint leadPoint, IDrawObject firstDrawObject, IDrawObject secondDrawObject, Configuration configuration)
        {
            bool flag = true;
            if (firstDrawObject.ObjectType == CommonEnums.EShape.Line)
            {
                flag = false;
            }
            switch (secondDrawObject)
            {
                default:
                    return false;
                case CurveTool curve when curve.ObjectType == CommonEnums.EShape.Curve:
                    {
                        if (flag)
                        {
                            leadPoint.IsLeadInAsArcSelected = false;
                            double num7 = MeasureLeadChord(firstDrawObject);
                            LineTool lineSegmentFragmentFromCurve = ShapeHelper.GetLineSegmentFragmentFromCurve(curve, bool0: true);
                            double angle = lineSegmentFragmentFromCurve.LineParam.Angle;
                            double double_3 = angle + 90.0;
                            leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiPointOnShape, num7, double_3, bool0: true);
                            leadPoint.LeadInLength = num7;
                            leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LeadInPoint, leadPoint.LiPointOnShape);
                            UpdatePiercingHole(leadPoint, configuration);
                            return true;
                        }
                        leadPoint.IsLeadInAsArcSelected = true;
                        CurveTool curveTool = curve;
                        double num8 = MeasureLeadChord(firstDrawObject);
                        double double_4 = num8 * 5.0 / 6.28;
                        double_4 = LimitArcRadiusForSmallHole(double_4, curveTool);
                        double num9 = LineHelper.LineAngle(curveTool.CurveParam.CenterPoint, leadPoint.LiPointOnShape);
                        if (!closeShape.IsPointInside(curveTool.CurveParam.CenterPoint))
                        {
                            num9 += 180.0;
                        }
                        leadPoint.LeadInRadius = double_4;
                        leadPoint.LeadInLength = num8;
                        bool flag2 = true;
                        while (num8 != 0.0 && double_4 != 0.0)
                        {
                            double num10 = num8 / (Math.PI * 2.0 * double_4) * 360.0;
                            UnitPoint leadInArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LiPointOnShape, ConversionHelper.DegressToRadians(num9 + 180.0), double_4, bool0: false);
                            double double_5 = num9 - num10;
                            leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadInArcCenterPoint, double_4, double_5, bool0: true);
                            leadPoint.LeadInArcCenterPoint = leadInArcCenterPoint;
                            leadPoint.LeadInRadius = double_4;
                            leadPoint.LeadInLength = num8;
                            if (!closeShape.IsLeadPointValid(leadPoint.LeadInPoint, leadPoint.IsOuterLead) && flag2)
                            {
                                num9 += 180.0;
                                flag2 = false;
                                continue;
                            }
                            UpdatePiercingHole(leadPoint, configuration);
                            return true;
                        }
                        leadPoint.LeadInPoint = leadPoint.LiPointOnShape;
                        leadPoint.LeadInArcCenterPoint = leadPoint.LiPointOnShape;
                        return true;
                    }
                case LineTool lineTool:
                    {
                        if (flag)
                        {
                            leadPoint.IsLeadInAsArcSelected = false;
                            double num = MeasureLeadChord(firstDrawObject);
                            double shapeAngle = ShapeHelper.GetShapeAngle(secondDrawObject);
                            double double_ = shapeAngle + 90.0;
                            leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiPointOnShape, num, double_, bool0: true);
                            leadPoint.LeadInLength = num;
                            leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LeadInPoint, leadPoint.LiloPointOnShape);
                            UpdatePiercingHole(leadPoint, configuration);
                            return true;
                        }
                        leadPoint.IsLeadInAsArcSelected = true;
                        double num2 = MeasureLeadChord(firstDrawObject);
                        double num3 = num2 * 5.0 / 6.28;
                        double num4 = LineHelper.LineAngle(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint);
                        double num5 = num2 / (Math.PI * 2.0 * num3) * 360.0;
                        UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint.LiPointOnShape, ConversionHelper.DegressToRadians(num4 + 90.0), num3, bool0: false);
                        double num6 = LineHelper.LineAngle(unitPoint, leadPoint.LiPointOnShape);
                        if (num2 != 0.0 && num3 != 0.0)
                        {
                            double double_2 = num6 - num5;
                            leadPoint.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, num3, double_2, bool0: true);
                            leadPoint.LeadInArcCenterPoint = unitPoint;
                            leadPoint.LeadInRadius = num3;
                            leadPoint.LeadInLength = num2;
                        }
                        else
                        {
                            leadPoint.LeadInPoint = leadPoint.LiPointOnShape;
                            leadPoint.LeadInArcCenterPoint = leadPoint.LiPointOnShape;
                        }
                        UpdatePiercingHole(leadPoint, configuration);
                        return true;
                    }
            }
        }

        private static bool ConvertInnerMicroJointLeadOut(CloseShapeTool closeShape, LeadPoint leadPoint, IDrawObject firstDrawObject, IDrawObject secondDrawObject, Configuration configuration)
        {
            double num = LeadFormulas.GetCuttingOffset(configuration, isOuterLead: false);
            bool flag = true;
            if (firstDrawObject.ObjectType == CommonEnums.EShape.Line)
            {
                flag = false;
            }
            switch (secondDrawObject)
            {
                default:
                    return false;
                case CurveTool curve when curve.ObjectType == CommonEnums.EShape.Curve:
                    {
                        if (flag)
                        {
                            leadPoint.IsLeadOutAsArcSelected = false;
                            double num9 = MeasureLeadChord(firstDrawObject);
                            LineTool lineSegmentFragmentFromCurve = ShapeHelper.GetLineSegmentFragmentFromCurve(curve, bool0: false);
                            double angle = lineSegmentFragmentFromCurve.LineParam.Angle;
                            double double_3 = angle + 180.0 - 90.0;
                            leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LoPointOnShape, num9, double_3, bool0: true);
                            leadPoint.LeadOutLength = num9;
                            leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LoPointOnShape, leadPoint.LeadOutPoint);
                            return true;
                        }
                        leadPoint.IsLeadOutAsArcSelected = true;
                        CurveTool curveTool = curve;
                        double num10 = MeasureLeadChord(firstDrawObject);
                        double double_4 = 3.0 * num;
                        double_4 = LimitArcRadiusForSmallHole(double_4, curveTool);
                        double num11 = 6.28 * double_4;
                        if (num10 > num11)
                        {
                            num10 = CommonConstants.MMScan;
                        }
                        double num12 = LineHelper.LineAngle(curveTool.CurveParam.CenterPoint, leadPoint.LoPointOnShape);
                        if (!closeShape.IsPointInside(curveTool.CurveParam.CenterPoint))
                        {
                            num12 += 180.0;
                        }
                        leadPoint.LeadOutRadius = double_4;
                        leadPoint.LeadOutLength = num10;
                        bool flag2 = true;
                        while (num10 != 0.0 && double_4 != 0.0)
                        {
                            double num13 = num10 / (Math.PI * 2.0 * double_4) * 360.0;
                            UnitPoint leadOutArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LoPointOnShape, ConversionHelper.DegressToRadians(num12 + 180.0), double_4, bool0: false);
                            double double_5 = num12 + num13;
                            leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadOutArcCenterPoint, double_4, double_5, bool0: true);
                            leadPoint.LeadOutArcCenterPoint = leadOutArcCenterPoint;
                            leadPoint.LeadOutRadius = double_4;
                            leadPoint.LeadOutLength = num10;
                            if (!closeShape.IsLeadPointValid(leadPoint.LeadInPoint, leadPoint.IsOuterLead) && flag2)
                            {
                                num12 += 180.0;
                                flag2 = false;
                                continue;
                            }
                            return true;
                        }
                        leadPoint.LeadOutPoint = leadPoint.LoPointOnShape;
                        leadPoint.LeadOutArcCenterPoint = leadPoint.LoPointOnShape;
                        return true;
                    }
                case LineTool lineTool:
                    {
                        if (flag)
                        {
                            leadPoint.IsLeadOutAsArcSelected = false;
                            double num2 = MeasureLeadChord(firstDrawObject);
                            double shapeAngle = ShapeHelper.GetShapeAngle(secondDrawObject);
                            double double_ = shapeAngle + 180.0 - 90.0;
                            leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LoPointOnShape, num2, double_, bool0: true);
                            leadPoint.LeadOutLength = num2;
                            leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LoPointOnShape, leadPoint.LeadOutPoint);
                            return true;
                        }
                        leadPoint.IsLeadOutAsArcSelected = true;
                        double num3 = MeasureLeadChord(firstDrawObject);
                        double num4 = 3.0 * num;
                        double num5 = 6.28 * num4;
                        if (num3 > num5)
                        {
                            num3 = CommonConstants.MMScan;
                        }
                        double num6 = LineHelper.LineAngle(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint);
                        double num7 = num3 / (Math.PI * 2.0 * num4) * 360.0;
                        UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint.LoPointOnShape, ConversionHelper.DegressToRadians(num6 + 90.0), num4, bool0: false);
                        double num8 = LineHelper.LineAngle(unitPoint, leadPoint.LoPointOnShape);
                        if (num3 != 0.0 && num4 != 0.0)
                        {
                            double double_2 = num8 + num7;
                            leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint, num4, double_2, bool0: true);
                            leadPoint.LeadOutArcCenterPoint = unitPoint;
                            leadPoint.LeadOutRadius = num4;
                            leadPoint.LeadOutLength = num3;
                        }
                        else
                        {
                            leadPoint.LeadOutPoint = leadPoint.LoPointOnShape;
                            leadPoint.LeadOutArcCenterPoint = leadPoint.LoPointOnShape;
                        }
                        return true;
                    }
            }
        }

        private static bool ConvertLeadWithSettings(CloseShapeTool closeShape, LeadPoint leadPoint, IDrawObject firstDrawObject, IDrawObject secondDrawObject, LeadSettings leadSettings, bool bool_0, bool isOuterShape, bool bool_2)
        {
            Configuration configuration = Configuration.GetConfiguration();
            if (bool_0)
            {
                if (firstDrawObject is LineTool lineTool)
                {
                    double double_ = leadSettings.OuterLeadInArcLength;
                    double num = leadSettings.OuterLeadInArcRadius;
                    if (!isOuterShape)
                    {
                        double_ = leadSettings.InnerLeadInArcLength;
                        num = leadSettings.InnerLeadInArcRadius;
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
                    return PlaceArcLeadIn(closeShape, leadPoint, secondDrawObject, double_, num, isOuterShape, configuration);
                }
                if (firstDrawObject.ObjectType == CommonEnums.EShape.Arc)
                {
                    ArcTool arcTool = (ArcTool)firstDrawObject;
                    double outerLeadInLength = leadSettings.OuterLeadInLength;
                    double outerLeadInAngle = leadSettings.OuterLeadInAngle;
                    if (!isOuterShape)
                    {
                        outerLeadInLength = leadSettings.InnerLeadInLength;
                        outerLeadInAngle = leadSettings.InnerLeadInAngle;
                    }
                    if (bool_2)
                    {
                        outerLeadInLength = ArcHelper.GetArcLenght(arcTool.ArcParam);
                    }
                    return PlaceLineLeadIn(closeShape, leadPoint, secondDrawObject, outerLeadInLength, outerLeadInAngle, isOuterShape, configuration);
                }
            }
            else
            {
                if (firstDrawObject is LineTool line)
                {
                    double outerLeadOutArcLength = leadSettings.OuterLeadOutArcLength;
                    double outerLeadOutArcRadius = leadSettings.OuterLeadOutArcRadius;
                    if (!isOuterShape)
                    {
                        outerLeadOutArcLength = leadSettings.InnerLeadOutArcLength;
                        outerLeadOutArcRadius = leadSettings.InnerLeadOutArcRadius;
                    }
                    if (bool_2)
                    {
                        double num4 = 6.28 * outerLeadOutArcRadius;
                        double length2 = line.LineParam.Length;
                        if (length2 < num4)
                        {
                            outerLeadOutArcLength = length2;
                        }
                    }
                    return PlaceArcLeadOut(closeShape, leadPoint, secondDrawObject, outerLeadOutArcLength, outerLeadOutArcRadius, isOuterShape);
                }
                if (firstDrawObject.ObjectType == CommonEnums.EShape.Arc)
                {
                    ArcTool arcTool2 = (ArcTool)firstDrawObject;
                    double outerLeadOutLength = leadSettings.OuterLeadOutLength;
                    double outerLeadOutAngle = leadSettings.OuterLeadOutAngle;
                    if (!isOuterShape)
                    {
                        outerLeadOutLength = leadSettings.InnerLeadOutLength;
                        outerLeadOutAngle = leadSettings.InnerLeadOutAngle;
                    }
                    if (bool_2)
                    {
                        outerLeadOutLength = ArcHelper.GetArcLenght(arcTool2.ArcParam);
                    }
                    return PlaceLineLeadOut(closeShape, leadPoint, secondDrawObject, outerLeadOutLength, outerLeadOutAngle, isOuterShape);
                }
            }
            return false;
        }

        private static bool PlaceArcLeadIn(CloseShapeTool closeShape, LeadPoint leadPoint, IDrawObject drawObject, double leadInLength, double leadInRadius, bool isOuterShape, Configuration configuration)
        {
            if (leadInLength != 0.0 && leadInRadius != 0.0)
            {
                leadPoint.IsLeadInAsArcSelected = true;
                UnitPoint unitPoint = leadPoint.LiloPointOnShape;
                if (leadPoint.IsLiloPointOnShapeDifferent)
                {
                    unitPoint = leadPoint.LiPointOnShape;
                }
                if (drawObject.ObjectType == CommonEnums.EShape.Line)
                {
                    double shapeAngle = ShapeHelper.GetShapeAngle(drawObject);
                    double num = leadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
                    UnitPoint leadInArcCenterPoint = HitUtil.LineEndpoint(unitPoint, ConversionHelper.DegressToRadians(shapeAngle + 90.0), leadInRadius, bool0: false);
                    double num2 = LineHelper.LineAngle(leadInArcCenterPoint, unitPoint);
                    double double_2 = num2 - num;
                    leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadInArcCenterPoint, leadInRadius, double_2, bool0: true);
                    leadPoint.LeadInArcCenterPoint = leadInArcCenterPoint;
                    leadPoint.LeadInRadius = leadInRadius;
                    leadPoint.LeadInLength = leadInLength;
                }
                else if (drawObject.ObjectType == CommonEnums.EShape.Curve)
                {
                    CurveTool curveTool = (CurveTool)drawObject;
                    double num3 = leadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
                    double num4 = LineHelper.LineAngle(curveTool.CurveParam.CenterPoint, unitPoint);
                    if (!ArcHelper.IsCurveCenterPointInsideShape(closeShape, curveTool))
                    {
                        num4 = LineHelper.LineAngle(unitPoint, curveTool.CurveParam.CenterPoint);
                    }
                    UnitPoint otherLeadInArcCenterPoint = HitUtil.LineEndpoint(unitPoint, isOuterShape ? ConversionHelper.DegressToRadians(num4) : ConversionHelper.DegressToRadians(num4 + 180.0), leadInRadius, bool0: false);
                    double double_3 = isOuterShape ? (num4 - num3 + 180.0) : (num4 - num3);
                    leadPoint.LeadInPoint = CircleHelper.PointOnCircle(otherLeadInArcCenterPoint, leadInRadius, double_3, bool0: true);
                    leadPoint.LeadInArcCenterPoint = otherLeadInArcCenterPoint;
                    leadPoint.LeadInRadius = leadInRadius;
                    leadPoint.LeadInLength = leadInLength;
                }
                UpdatePiercingHole(leadPoint, configuration);
                return true;
            }
            return false;
        }

        private static bool PlaceLineLeadIn(CloseShapeTool closeShape, LeadPoint leadPoint, IDrawObject drawObject, double leadInLength, double leadInAngle, bool isOuterShape, Configuration configuration)
        {
            if (leadInLength == 0.0)
            {
                return false;
            }
            leadPoint.IsLeadInAsArcSelected = false;
            UnitPoint unitPoint = leadPoint.LiloPointOnShape;
            if (leadPoint.IsLiloPointOnShapeDifferent)
            {
                unitPoint = leadPoint.LiPointOnShape;
            }
            if (drawObject.ObjectType == CommonEnums.EShape.Line)
            {
                double shapeAngle = ShapeHelper.GetShapeAngle(drawObject);
                double double_2 = shapeAngle + 180.0 - leadInAngle;
                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadInLength, double_2, bool0: true);
                leadPoint.LeadInLength = leadInLength;
                leadPoint.LeadInAngle = leadInAngle;
            }
            else if (drawObject.ObjectType == CommonEnums.EShape.Curve)
            {
                CurveTool curveTool = (CurveTool)drawObject;
                double num = LineHelper.LineAngle(curveTool.CurveParam.CenterPoint, unitPoint);
                if (!ArcHelper.IsCurveCenterPointInsideShape(closeShape, curveTool))
                {
                    num = LineHelper.LineAngle(unitPoint, curveTool.CurveParam.CenterPoint);
                }
                double num2;
                num2 = (!isOuterShape) ? (num - 90.0 - leadInAngle) : (num + 90.0 - leadInAngle);
                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadInLength, num2, bool0: true);
                leadPoint.LeadInLength = leadInLength;
                leadPoint.LeadInAngle = leadInAngle;
            }
            UpdatePiercingHole(leadPoint, configuration);
            return true;
        }

        private static bool PlaceArcLeadOut(CloseShapeTool closeShape, LeadPoint leadPoint, IDrawObject drawObject, double leadOutLength, double leadOutRadius, bool isOuterShape)
        {
            if (leadOutLength != 0.0 && leadOutRadius != 0.0)
            {
                leadPoint.IsLeadOutAsArcSelected = true;
                UnitPoint unitPoint = leadPoint.LiloPointOnShape;
                if (leadPoint.IsLiloPointOnShapeDifferent)
                {
                    unitPoint = leadPoint.LoPointOnShape;
                }
                if (drawObject.ObjectType == CommonEnums.EShape.Line)
                {
                    double shapeAngle = ShapeHelper.GetShapeAngle(drawObject);
                    double num = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                    UnitPoint leadOutArcCenterPoint = HitUtil.LineEndpoint(unitPoint, ConversionHelper.DegressToRadians(shapeAngle + 90.0), leadOutRadius, bool0: false);
                    double num2 = LineHelper.LineAngle(leadOutArcCenterPoint, unitPoint);
                    double double_2 = num2 + num;
                    leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadOutArcCenterPoint, leadOutRadius, double_2, bool0: true);
                    leadPoint.LeadOutArcCenterPoint = leadOutArcCenterPoint;
                    leadPoint.LeadOutRadius = leadOutRadius;
                    leadPoint.LeadOutLength = leadOutLength;
                }
                else if (drawObject.ObjectType == CommonEnums.EShape.Curve)
                {
                    CurveTool curveTool = (CurveTool)drawObject;
                    double num3 = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                    double num4 = LineHelper.LineAngle(curveTool.CurveParam.CenterPoint, unitPoint);
                    if (!ArcHelper.IsCurveCenterPointInsideShape(closeShape, curveTool))
                    {
                        num4 = LineHelper.LineAngle(unitPoint, curveTool.CurveParam.CenterPoint);
                    }
                    UnitPoint otherLeadOutArcCenterPoint = HitUtil.LineEndpoint(unitPoint, isOuterShape ? ConversionHelper.DegressToRadians(num4) : ConversionHelper.DegressToRadians(num4 + 180.0), leadOutRadius, bool0: false);
                    double double_3 = isOuterShape ? (num4 + num3 + 180.0) : (num4 + num3);
                    leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(otherLeadOutArcCenterPoint, leadOutRadius, double_3, bool0: true);
                    leadPoint.LeadOutArcCenterPoint = otherLeadOutArcCenterPoint;
                    leadPoint.LeadOutRadius = leadOutRadius;
                    leadPoint.LeadOutLength = leadOutLength;
                }
                return true;
            }
            return false;
        }

        private static bool PlaceLineLeadOut(CloseShapeTool closeShape, LeadPoint leadPoint, IDrawObject drawObject, double leadOutLength, double outerLeadOutAngle, bool isOuterShape)
        {
            if (leadOutLength == 0.0)
            {
                return false;
            }
            leadPoint.IsLeadOutAsArcSelected = false;
            UnitPoint unitPoint = leadPoint.LiloPointOnShape;
            if (leadPoint.IsLiloPointOnShapeDifferent)
            {
                unitPoint = leadPoint.LoPointOnShape;
            }
            if (drawObject.ObjectType == CommonEnums.EShape.Line)
            {
                double shapeAngle = ShapeHelper.GetShapeAngle(drawObject);
                double num = shapeAngle + outerLeadOutAngle;
                leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint, leadOutLength, num, bool0: true);
                leadPoint.LeadOutLength = leadOutLength;
                leadPoint.LeadOutAngle = num;
            }
            else if (drawObject.ObjectType == CommonEnums.EShape.Curve)
            {
                CurveTool curveTool = (CurveTool)drawObject;
                double lineAngle = LineHelper.LineAngle(curveTool.CurveParam.CenterPoint, unitPoint);
                if (!ArcHelper.IsCurveCenterPointInsideShape(closeShape, curveTool))
                {
                    lineAngle = LineHelper.LineAngle(unitPoint, curveTool.CurveParam.CenterPoint);
                }
                double leadOutAngle;
                leadOutAngle = (!isOuterShape) ? (lineAngle + 90.0 + outerLeadOutAngle) : (lineAngle - 90.0 + outerLeadOutAngle);
                leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint, leadOutLength, leadOutAngle, bool0: true);
                leadPoint.LeadOutLength = leadOutLength;
                leadPoint.LeadOutAngle = leadOutAngle;
            }
            return true;
        }

        private static bool ConvertOuterCutEdgeLead(CutEdgeNotCutEdgeLeadPoint? cutEdgeNotCutEdgeLeadPoint, IDrawObject? firstDrawObject, IDrawObject? secondDrawObject, bool bool_0)
        {
            if (cutEdgeNotCutEdgeLeadPoint == null || firstDrawObject == null)
            {
                return false;
            }

            Configuration configuration = Configuration.GetConfiguration();
            return secondDrawObject switch
            {
                CurveTool curve => ConvertOuterCutEdgeLeadOnCurve(cutEdgeNotCutEdgeLeadPoint, firstDrawObject, curve, configuration, bool_0),
                LineTool line => ConvertOuterCutEdgeLeadOnLine(cutEdgeNotCutEdgeLeadPoint, firstDrawObject, line, configuration, bool_0),
                _ => false
            };
        }

        private static bool ConvertOuterCutEdgeLeadOnLine(CutEdgeNotCutEdgeLeadPoint cutEdgeNotCutEdgeLeadPoint, IDrawObject drawObject, LineTool line, Configuration configuration, bool bool_0)
        {
            double num = LeadFormulas.GetCuttingOffset(configuration, isOuterLead: true);
            if (drawObject.ObjectType != CommonEnums.EShape.Line)
            {
                if (bool_0)
                {
                    cutEdgeNotCutEdgeLeadPoint.IsLeadInAsArcSelected = false;
                    double num2 = LineHelper.LineAngle(line.LineParam.StartPoint, line.LineParam.EndPoint);
                    double num3 = MeasureLeadChord(drawObject);
                    double double_ = num2 + 180.0;
                    cutEdgeNotCutEdgeLeadPoint.LeadInPoint = CircleHelper.PointOnCircle(cutEdgeNotCutEdgeLeadPoint.LiPointOnShape, num3, double_, bool0: true);
                    cutEdgeNotCutEdgeLeadPoint.LeadInLength = num3;
                    cutEdgeNotCutEdgeLeadPoint.LeadInAngle = LineHelper.LineAngle(cutEdgeNotCutEdgeLeadPoint.LeadInPoint, cutEdgeNotCutEdgeLeadPoint.LiPointOnShape);
                    UpdatePiercingHole(cutEdgeNotCutEdgeLeadPoint, configuration);
                    return true;
                }
                cutEdgeNotCutEdgeLeadPoint.IsLeadOutAsArcSelected = false;
                double num4 = LineHelper.LineAngle(line.LineParam.StartPoint, line.LineParam.EndPoint);
                double num5 = MeasureLeadChord(drawObject);
                double double_2 = num4;
                cutEdgeNotCutEdgeLeadPoint.LeadOutPoint = CircleHelper.PointOnCircle(cutEdgeNotCutEdgeLeadPoint.LoPointOnShape, num5, double_2, bool0: true);
                cutEdgeNotCutEdgeLeadPoint.LeadOutLength = num5;
                cutEdgeNotCutEdgeLeadPoint.LeadOutAngle = LineHelper.LineAngle(cutEdgeNotCutEdgeLeadPoint.LoPointOnShape, cutEdgeNotCutEdgeLeadPoint.LeadOutPoint);
                return true;
            }
            if (bool_0)
            {
                cutEdgeNotCutEdgeLeadPoint.IsLeadInAsArcSelected = true;
                double num6 = LineHelper.LineAngle(line.LineParam.StartPoint, line.LineParam.EndPoint);
                double num7 = MeasureLeadChord(drawObject);
                double leadInRadius = 3.0 * num;
                double num9 = 6.28 * leadInRadius;
                if (num7 > num9)
                {
                    double extraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(line, cutEdgeNotCutEdgeLeadPoint.Type);
                    num7 = (2.0 * num) + extraOffsetDistance;
                }
                double num10 = num7 / (Math.PI * 2.0 * leadInRadius) * 360.0;
                UnitPoint unitPoint = HitUtil.LineEndpoint(cutEdgeNotCutEdgeLeadPoint.LiPointOnShape, ConversionHelper.DegressToRadians(num6 + 90.0), leadInRadius, bool0: false);
                double leadInAngle = LineHelper.LineAngle(unitPoint, cutEdgeNotCutEdgeLeadPoint.LiPointOnShape) - num10;
                cutEdgeNotCutEdgeLeadPoint.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadInRadius, leadInAngle, bool0: true);
                cutEdgeNotCutEdgeLeadPoint.LeadInArcCenterPoint = unitPoint;
                cutEdgeNotCutEdgeLeadPoint.LeadInLength = num7;
                cutEdgeNotCutEdgeLeadPoint.LeadInRadius = leadInRadius;
                cutEdgeNotCutEdgeLeadPoint.LeadInAngle = leadInAngle;
                UpdatePiercingHole(cutEdgeNotCutEdgeLeadPoint, configuration);
                return true;
            }
            cutEdgeNotCutEdgeLeadPoint.IsLeadOutAsArcSelected = true;
            double num12 = LineHelper.LineAngle(line.LineParam.StartPoint, line.LineParam.EndPoint);
            double num13 = MeasureLeadChord(drawObject);
            double leadOutRadius = 3.0 * num;
            double num15 = 6.28 * leadOutRadius;
            if (num13 > num15)
            {
                double extraOffsetDistance2 = LeadStrategyHelper.GetExtraOffsetDistance(line, cutEdgeNotCutEdgeLeadPoint.Type);
                num13 = num + extraOffsetDistance2;
            }
            double num16 = num13 / (Math.PI * 2.0 * leadOutRadius) * 360.0;
            UnitPoint leadOutArcCenterPoint = HitUtil.LineEndpoint(cutEdgeNotCutEdgeLeadPoint.LoPointOnShape, ConversionHelper.DegressToRadians(num12 + 90.0), leadOutRadius, bool0: false);
            double leadOutAngle = LineHelper.LineAngle(leadOutArcCenterPoint, cutEdgeNotCutEdgeLeadPoint.LoPointOnShape) + num16;
            cutEdgeNotCutEdgeLeadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadOutArcCenterPoint, leadOutRadius, leadOutAngle, bool0: true);
            cutEdgeNotCutEdgeLeadPoint.LeadOutArcCenterPoint = leadOutArcCenterPoint;
            cutEdgeNotCutEdgeLeadPoint.LeadOutLength = num13;
            cutEdgeNotCutEdgeLeadPoint.LeadOutRadius = leadOutRadius;
            cutEdgeNotCutEdgeLeadPoint.LeadOutAngle = leadOutAngle;
            return true;
        }

        private static bool ConvertOuterCutEdgeLeadOnCurve(CutEdgeNotCutEdgeLeadPoint cutEdgeNotCutEdgeLeadPoint, IDrawObject drawObject, CurveTool curve, Configuration configuration, bool bool_0)
        {
            double num = LeadFormulas.GetCuttingOffset(configuration, isOuterLead: true);
            bool flag = true;
            if (drawObject.ObjectType is CommonEnums.EShape.Arc or CommonEnums.EShape.Curve)
            {
                flag = false;
            }
            if (flag)
            {
                if (bool_0)
                {
                    cutEdgeNotCutEdgeLeadPoint.IsLeadInAsArcSelected = true;
                    _ = LeadStrategyHelper.GetExtraOffsetDistance(curve, cutEdgeNotCutEdgeLeadPoint.Type);
                    double num2 = MeasureLeadChord(drawObject);
                    double leadInRadius = num2 * 5.0 / 6.28;
                    double num4 = LineHelper.LineAngle(curve.CurveParam.CenterPoint, cutEdgeNotCutEdgeLeadPoint.LiPointOnShape);
                    CloseShapeTool? originalSideCloseShape = cutEdgeNotCutEdgeLeadPoint.OriginalSideCloseShape;
                    IDrawObject originalSideObject = cutEdgeNotCutEdgeLeadPoint.GetOriginalSideObject(curve);
                    if (originalSideObject.ObjectType == CommonEnums.EShape.Curve)
                    {
                        if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape, (CurveTool)originalSideObject))
                        {
                            num4 = LineHelper.LineAngle(cutEdgeNotCutEdgeLeadPoint.LiPointOnShape, curve.CurveParam.CenterPoint);
                        }
                    }
                    else if (originalSideObject.ObjectType == CommonEnums.EShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape, originalSideObject as ArcTool))
                    {
                        num4 = LineHelper.LineAngle(cutEdgeNotCutEdgeLeadPoint.LiPointOnShape, curve.CurveParam.CenterPoint);
                    }
                    double num5 = num2 / (Math.PI * 2.0 * leadInRadius) * 360.0;
                    UnitPoint unitPoint = HitUtil.LineEndpoint(cutEdgeNotCutEdgeLeadPoint.LiPointOnShape, ConversionHelper.DegressToRadians(num4), leadInRadius, bool0: false);
                    double leadInAngle = num4 - num5 + 180.0;
                    cutEdgeNotCutEdgeLeadPoint.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadInRadius, leadInAngle, bool0: true);
                    cutEdgeNotCutEdgeLeadPoint.LeadInArcCenterPoint = unitPoint;
                    cutEdgeNotCutEdgeLeadPoint.LeadInLength = num2;
                    cutEdgeNotCutEdgeLeadPoint.LeadInRadius = leadInRadius;
                    cutEdgeNotCutEdgeLeadPoint.LeadInAngle = leadInAngle;
                    UpdatePiercingHole(cutEdgeNotCutEdgeLeadPoint, configuration);
                    return true;
                }
                cutEdgeNotCutEdgeLeadPoint.IsLeadOutAsArcSelected = true;
                double num7 = MeasureLeadChord(drawObject);
                double leadOutRadius = 3.0 * num;
                double num9 = 6.28 * leadOutRadius;
                if (num7 > num9)
                {
                    double extraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(curve, cutEdgeNotCutEdgeLeadPoint.Type);
                    num7 = (1.5 * num) + extraOffsetDistance;
                }
                double num10 = LineHelper.LineAngle(curve.CurveParam.CenterPoint, cutEdgeNotCutEdgeLeadPoint.LoPointOnShape);
                CloseShapeTool? originalSideCloseShape2 = cutEdgeNotCutEdgeLeadPoint.OriginalSideCloseShape;
                IDrawObject originalSideObject2 = cutEdgeNotCutEdgeLeadPoint.GetOriginalSideObject(curve);
                if (originalSideObject2.ObjectType == CommonEnums.EShape.Curve)
                {
                    if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape2, (CurveTool)originalSideObject2))
                    {
                        num10 = LineHelper.LineAngle(cutEdgeNotCutEdgeLeadPoint.LoPointOnShape, curve.CurveParam.CenterPoint);
                    }
                }
                else if (originalSideObject2.ObjectType == CommonEnums.EShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape2, originalSideObject2 as ArcTool))
                {
                    num10 = LineHelper.LineAngle(cutEdgeNotCutEdgeLeadPoint.LoPointOnShape, curve.CurveParam.CenterPoint);
                }
                double num11 = num7 / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                UnitPoint leadOutArcCenterPoint = HitUtil.LineEndpoint(cutEdgeNotCutEdgeLeadPoint.LoPointOnShape, ConversionHelper.DegressToRadians(num10), leadOutRadius, bool0: false);
                double leadOutAngle = num10 + num11 + 180.0;
                cutEdgeNotCutEdgeLeadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadOutArcCenterPoint, leadOutRadius, leadOutAngle, bool0: true);
                cutEdgeNotCutEdgeLeadPoint.LeadOutArcCenterPoint = leadOutArcCenterPoint;
                cutEdgeNotCutEdgeLeadPoint.LeadOutLength = num7;
                cutEdgeNotCutEdgeLeadPoint.LeadOutRadius = leadOutRadius;
                cutEdgeNotCutEdgeLeadPoint.LeadOutAngle = leadOutAngle;
                return true;
            }
            if (bool_0)
            {
                cutEdgeNotCutEdgeLeadPoint.IsLeadInAsArcSelected = false;
                double num13 = MeasureLeadChord(drawObject);
                double num14 = LineHelper.LineAngle(cutEdgeNotCutEdgeLeadPoint.LiPointOnShape, cutEdgeNotCutEdgeLeadPoint.LeadInPoint);
                double double_ = num14;
                cutEdgeNotCutEdgeLeadPoint.LeadInPoint = CircleHelper.PointOnCircle(cutEdgeNotCutEdgeLeadPoint.LiPointOnShape, num13, double_, bool0: true);
                cutEdgeNotCutEdgeLeadPoint.LeadInLength = num13;
                cutEdgeNotCutEdgeLeadPoint.LeadInAngle = LineHelper.LineAngle(cutEdgeNotCutEdgeLeadPoint.LeadInPoint, cutEdgeNotCutEdgeLeadPoint.LiloPointOnShape);
                UpdatePiercingHole(cutEdgeNotCutEdgeLeadPoint, configuration);
                return true;
            }
            cutEdgeNotCutEdgeLeadPoint.IsLeadOutAsArcSelected = false;
            double num15 = MeasureLeadChord(drawObject);
            double num16 = LineHelper.LineAngle(cutEdgeNotCutEdgeLeadPoint.LoPointOnShape, cutEdgeNotCutEdgeLeadPoint.LeadOutPoint);
            double double_2 = num16;
            cutEdgeNotCutEdgeLeadPoint.LeadOutPoint = CircleHelper.PointOnCircle(cutEdgeNotCutEdgeLeadPoint.LoPointOnShape, num15, double_2, bool0: true);
            cutEdgeNotCutEdgeLeadPoint.LeadOutLength = num15;
            cutEdgeNotCutEdgeLeadPoint.LeadOutAngle = LineHelper.LineAngle(cutEdgeNotCutEdgeLeadPoint.LeadOutPoint, cutEdgeNotCutEdgeLeadPoint.LiloPointOnShape);
            return true;
        }

        private static bool ConvertInnerCutEdgeLead(CutEdgeNotCutEdgeLeadPoint? cutEdgeNotCutEdgeLeadPoint, IDrawObject? firstDrawObject, IDrawObject? secondDrawObject, bool bool_0)
        {
            if (cutEdgeNotCutEdgeLeadPoint == null || firstDrawObject == null)
            {
                return false;
            }

            Configuration configuration = Configuration.GetConfiguration();
            return secondDrawObject switch
            {
                CurveTool curve => ConvertInnerCutEdgeLeadOnCurve(cutEdgeNotCutEdgeLeadPoint, firstDrawObject, curve, configuration, bool_0),
                LineTool line => ConvertInnerCutEdgeLeadOnLine(cutEdgeNotCutEdgeLeadPoint, firstDrawObject, line, configuration, bool_0),
                _ => false
            };
        }

        private static bool ConvertInnerCutEdgeLeadOnLine(CutEdgeNotCutEdgeLeadPoint cutEdgeNotCutEdgeLeadPoint, IDrawObject drawObject, LineTool line, Configuration configuration, bool bool_0)
        {
            double num = LeadFormulas.GetCuttingOffset(configuration, isOuterLead: false);
            bool flag = true;
            if (drawObject.ObjectType is CommonEnums.EShape.Arc or CommonEnums.EShape.Curve)
            {
                flag = false;
            }
            if (flag)
            {
                if (bool_0)
                {
                    cutEdgeNotCutEdgeLeadPoint.IsLeadInAsArcSelected = true;
                    double extraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(line, cutEdgeNotCutEdgeLeadPoint.Type);
                    double num2 = 3.0 * num;
                    double num3 = (num2 * 2.0 * 3.14 / 5.0) + extraOffsetDistance;
                    double shapeAngle = ShapeHelper.GetShapeAngle(line);
                    double num4 = num3 / (Math.PI * 2.0 * num2) * 360.0;
                    UnitPoint unitPoint = HitUtil.LineEndpoint(cutEdgeNotCutEdgeLeadPoint.LiPointOnShape, ConversionHelper.DegressToRadians(shapeAngle + 90.0), num2, bool0: false);
                    double num5 = LineHelper.LineAngle(unitPoint, cutEdgeNotCutEdgeLeadPoint.LiPointOnShape);
                    double num6 = num5 - num4;
                    cutEdgeNotCutEdgeLeadPoint.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, num2, num6, bool0: true);
                    cutEdgeNotCutEdgeLeadPoint.LeadInArcCenterPoint = unitPoint;
                    cutEdgeNotCutEdgeLeadPoint.LeadInLength = num3;
                    cutEdgeNotCutEdgeLeadPoint.LeadInRadius = num2;
                    cutEdgeNotCutEdgeLeadPoint.LeadInAngle = num6;
                    UpdatePiercingHole(cutEdgeNotCutEdgeLeadPoint, configuration);
                    return true;
                }
                return false;
            }
            if (bool_0)
            {
                cutEdgeNotCutEdgeLeadPoint.IsLeadInAsArcSelected = false;
                double num7 = LineHelper.LineAngle(line.LineParam.StartPoint, line.LineParam.EndPoint);
                double num8 = MeasureLeadChord(drawObject);
                double num9 = num8 * 5.0 / 6.28;
                double num10 = num8 / (Math.PI * 2.0 * num9) * 360.0;
                UnitPoint leadInArcCenterPoint = HitUtil.LineEndpoint(cutEdgeNotCutEdgeLeadPoint.LiPointOnShape, ConversionHelper.DegressToRadians(num7 + 90.0), num9, bool0: false);
                _ = LineHelper.LineAngle(leadInArcCenterPoint, cutEdgeNotCutEdgeLeadPoint.LiPointOnShape) - num10;
                double num11 = num7 + 90.0;
                cutEdgeNotCutEdgeLeadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadInArcCenterPoint, num9, num11, bool0: true);
                cutEdgeNotCutEdgeLeadPoint.LeadInArcCenterPoint = leadInArcCenterPoint;
                cutEdgeNotCutEdgeLeadPoint.LeadInLength = num8;
                cutEdgeNotCutEdgeLeadPoint.LeadInRadius = num9;
                cutEdgeNotCutEdgeLeadPoint.LeadInAngle = num11;
                UpdatePiercingHole(cutEdgeNotCutEdgeLeadPoint, configuration);
                return true;
            }
            return false;
        }

        private static bool ConvertInnerCutEdgeLeadOnCurve(CutEdgeNotCutEdgeLeadPoint cutEdgeNotCutEdgeLeadPoint, IDrawObject drawObject, CurveTool curve, Configuration configuration, bool bool_0)
        {
            double num = LeadFormulas.GetCuttingOffset(configuration, isOuterLead: false);
            bool flag = true;
            if (drawObject.ObjectType is CommonEnums.EShape.Arc or CommonEnums.EShape.Curve)
            {
                flag = false;
            }
            if (flag)
            {
                if (bool_0)
                {
                    cutEdgeNotCutEdgeLeadPoint.IsLeadInAsArcSelected = true;
                    double extraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(curve, cutEdgeNotCutEdgeLeadPoint.Type);
                    double leadInRadius = 3.0 * num;
                    double num3 = (leadInRadius * 2.0 * 3.14 / 5.0) + extraOffsetDistance;
                    double lineAngle = LineHelper.LineAngle(curve.CurveParam.CenterPoint, cutEdgeNotCutEdgeLeadPoint.LiPointOnShape);
                    lineAngle += 180.0;
                    CloseShapeTool? originalSideCloseShape = cutEdgeNotCutEdgeLeadPoint.OriginalSideCloseShape;
                    IDrawObject originalSideObject = cutEdgeNotCutEdgeLeadPoint.GetOriginalSideObject(curve);
                    if (originalSideObject.ObjectType == CommonEnums.EShape.Curve)
                    {
                        if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape, (CurveTool)originalSideObject))
                        {
                            lineAngle = LineHelper.LineAngle(cutEdgeNotCutEdgeLeadPoint.LiPointOnShape, curve.CurveParam.CenterPoint);
                        }
                    }
                    else if (originalSideObject.ObjectType == CommonEnums.EShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape, originalSideObject as ArcTool))
                    {
                        lineAngle = LineHelper.LineAngle(cutEdgeNotCutEdgeLeadPoint.LiPointOnShape, curve.CurveParam.CenterPoint);
                    }
                    double num5 = num3 / (Math.PI * 2.0 * leadInRadius) * 360.0;
                    UnitPoint unitPoint = HitUtil.LineEndpoint(cutEdgeNotCutEdgeLeadPoint.LiPointOnShape, ConversionHelper.DegressToRadians(lineAngle), leadInRadius, bool0: false);
                    double leadInAngle = lineAngle - num5 + 180.0;
                    cutEdgeNotCutEdgeLeadPoint.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadInRadius, leadInAngle, bool0: true);
                    cutEdgeNotCutEdgeLeadPoint.LeadInArcCenterPoint = unitPoint;
                    cutEdgeNotCutEdgeLeadPoint.LeadInLength = num3;
                    cutEdgeNotCutEdgeLeadPoint.LeadInRadius = leadInRadius;
                    cutEdgeNotCutEdgeLeadPoint.LeadInAngle = leadInAngle;
                    UpdatePiercingHole(cutEdgeNotCutEdgeLeadPoint, configuration);
                    return true;
                }
                return false;
            }
            if (bool_0)
            {
                LineTool lineSegmentFragmentFromCurve = ShapeHelper.GetLineSegmentFragmentFromCurve(curve, bool0: true);
                cutEdgeNotCutEdgeLeadPoint.IsLeadInAsArcSelected = false;
                double num7 = MeasureLeadChord(drawObject);
                _ = LineHelper.LineAngle(cutEdgeNotCutEdgeLeadPoint.LiPointOnShape, cutEdgeNotCutEdgeLeadPoint.LeadInPoint);
                double double_ = lineSegmentFragmentFromCurve.LineParam.Angle + 90.0;
                cutEdgeNotCutEdgeLeadPoint.LeadInPoint = CircleHelper.PointOnCircle(cutEdgeNotCutEdgeLeadPoint.LiPointOnShape, num7, double_, bool0: true);
                cutEdgeNotCutEdgeLeadPoint.LeadInLength = num7;
                cutEdgeNotCutEdgeLeadPoint.LeadInAngle = LineHelper.LineAngle(cutEdgeNotCutEdgeLeadPoint.LeadInPoint, cutEdgeNotCutEdgeLeadPoint.LiloPointOnShape);
                UpdatePiercingHole(cutEdgeNotCutEdgeLeadPoint, configuration);
                return true;
            }
            return false;
        }

        private static void UpdatePiercingHole(LeadPoint leadPoint, Configuration configuration)
        {
            if (LeadHelper.HasLeadInPoint(leadPoint))
            {
                LeadHelper.SetPiercingHoleForLead(leadPoint, LeadFormulas.GetCuttingOffset(configuration, leadPoint.IsOuterLead), configuration.IsLaserMachine);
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

        private static double LimitArcRadiusForSmallHole(double double_0, IDrawObject? drawObject)
        {
            if (drawObject == null)
            {
                return double_0;
            }
            double num = LeadFormulas.GetRadius(drawObject);
            double num2 = num * 2.0;
            if (num2.LessOrEqualsInPrecision4(25.0 * CommonConstants.MMScan))
            {
                double_0 = num2 / 4.0;
            }
            return double_0;
        }
    }
}
