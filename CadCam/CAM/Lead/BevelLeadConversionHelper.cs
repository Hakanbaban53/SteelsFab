using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Diagnostics;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SteelsFab.CadCam.CAM.Lead
{
    internal static class BevelLeadConversionHelper
    {
        private const double value = 90.0;

        private const double arcSweepAngle = 45.0;

        public static bool ConvertBevelLead(BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint0, BevelLeadPoint bevelLeadPoint0, IDrawObject drawObject, bool isLeadIn)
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
            ArgumentNullException.ThrowIfNull(drawObject);
            return originalSideCloseShape.IsOuterShape
                ? ConvertOuterContourLead(originalSideCloseShape, bevelLeadPoint0, drawObject, isLeadIn, bevelCloseShapeLeadPoint0.Type)
                : ConvertInnerContourLead(originalSideCloseShape, bevelLeadPoint0, drawObject, isLeadIn, bevelCloseShapeLeadPoint0.Type);
        }

        public static bool ConvertLastCutLead(LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint0, LastCutEdgeLeadPoint lastCutEdgeLeadPoint0, IDrawObject drawObject, bool isLeadIn)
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
            IDrawObject secondDrawObject = lastCutEdgeLeadPoint0.DrawObjects.First();
            if (!isLeadIn)
            {
                secondDrawObject = lastCutEdgeLeadPoint0.DrawObjects.Last();
            }
            return originalSideCloseShape.IsOuterShape
                ? ConvertOuterLastCutLead(lastCutEdgeLeadPoint0, drawObject, secondDrawObject, isLeadIn)
                : ConvertInnerLastCutLead(lastCutEdgeLeadPoint0, drawObject, secondDrawObject, isLeadIn);
        }

        private static bool ConvertOuterContourLead(CloseShapeTool closeShape, LeadPoint leadPoint, IDrawObject drawObject, bool isLeadIn, BevelCuttingType bevelCuttingType)
        {
            bool flag;
            if (!(flag = BevelShapeHelper.IsBevelAppliedOnEdges(closeShape)))
            {
                flag = BevelShapeHelper.IsBevelExistOnEdgesOnly(closeShape, bevelCuttingType);
            }
            if (flag)
            {
                IDrawObject secondDrawObject = isLeadIn ? leadPoint.DrawObjects.First() : leadPoint.DrawObjects.Last();
                return ConvertOuterBevelEdgeLead(leadPoint as BevelLeadPoint, drawObject, secondDrawObject, isLeadIn);
            }
            List<IDrawObject> drawObjects = leadPoint.DrawObjects;
            if (drawObjects.Count == 0)
            {
                return false;
            }
            CloseShapeTool? closeShapeFromShapes = CloseShapeTool.CreateCloseShapeFromShapes(drawObjects);
            return closeShapeFromShapes is not null
                && ConvertOuterLeadByCorner(closeShapeFromShapes, leadPoint, drawObject, drawObjects.First(), drawObjects.Last(), isLeadIn);
        }

        private static bool ConvertOuterLeadByCorner(CloseShapeTool? closeShape, LeadPoint? leadPoint, IDrawObject? firstDrawObject, IDrawObject secondDrawObject, IDrawObject thirdDrawObject, bool isLeadIn)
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
            if (secondDrawObject != null && thirdDrawObject != null)
            {
                Configuration configuration = Configuration.GetConfiguration();
                switch (secondDrawObject)
                {
                    case CurveTool curve when curve.ObjectType == CommonEnums.EShape.Curve:
                        switch (thirdDrawObject)
                        {
                            case CurveTool curve2 when curve2.ObjectType == CommonEnums.EShape.Curve:
                                return ConvertOuterLeadBetweenCurves(closeShape, leadPoint, firstDrawObject, curve, curve2, configuration, isLeadIn);
                            case { ObjectType: CommonEnums.EShape.Line }:
                                return ConvertOuterLeadFromCurveToLine(closeShape, leadPoint, firstDrawObject, curve, (LineTool)thirdDrawObject, configuration, isLeadIn);
                            default:
                                break;
                        }
                        break;
                    case { ObjectType: CommonEnums.EShape.Line }:
                        switch (thirdDrawObject)
                        {
                            case CurveTool curve3 when curve3.ObjectType == CommonEnums.EShape.Curve:
                                return ConvertOuterLeadFromLineToCurve(closeShape, leadPoint, firstDrawObject, (LineTool)secondDrawObject, curve3, configuration, isLeadIn);
                            case { ObjectType: CommonEnums.EShape.Line }:
                                return ConvertOuterLeadBetweenLines(leadPoint, firstDrawObject, (LineTool)secondDrawObject, (LineTool)thirdDrawObject, configuration, isLeadIn);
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

        private static bool ConvertOuterLeadBetweenLines(LeadPoint leadPoint, IDrawObject drawObject, LineTool firstLine, LineTool secondLine, Configuration configuration, bool isLeadIn)
        {
            double num = LeadFormulas.GetCuttingOffset(configuration, isOuterLead: true);
            if (drawObject.ObjectType != CommonEnums.EShape.Line)
            {
                if (isLeadIn)
                {
                    leadPoint.IsLeadInAsArcSelected = false;
                    double leadInLineAngle = LineHelper.LineAngle(firstLine.LineParam.StartPoint, firstLine.LineParam.EndPoint);
                    double leadInLength = LeadConversionHelper.MeasureLeadChord(drawObject);
                    double leadInAngleOpposite = leadInLineAngle + 180.0;
                    leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadInLength, leadInAngleOpposite, bool0: true);
                    leadPoint.LeadInLength = leadInLength;
                    leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LeadInPoint, leadPoint.LiloPointOnShape);
                    UpdatePiercingHole(leadPoint, configuration);
                    return true;
                }
                leadPoint.IsLeadOutAsArcSelected = false;
                double leadOutLineAngle = LineHelper.LineAngle(secondLine.LineParam.StartPoint, secondLine.LineParam.EndPoint);
                double leadOutLength = LeadConversionHelper.MeasureLeadChord(drawObject);
                double leadOutDirection = leadOutLineAngle;
                leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength, leadOutDirection, bool0: true);
                leadPoint.LeadOutLength = leadOutLength;
                leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, leadPoint.LeadOutPoint);
                return true;
            }
            if (isLeadIn)
            {
                leadPoint.IsLeadInAsArcSelected = true;
                double lineAngle = LineHelper.LineAngle(firstLine.LineParam.StartPoint, firstLine.LineParam.EndPoint);
                double leadInChord = LeadConversionHelper.MeasureLeadChord(drawObject);
                double leadInRadius = 3.0 * num;
                double leadInCircumference = 6.28 * leadInRadius;
                if (leadInChord > leadInCircumference)
                {
                    double extraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(firstLine, leadPoint.Type);
                    leadInChord = (2.0 * num) + extraOffsetDistance;
                }
                double leadInSweep = leadInChord / (Math.PI * 2.0 * leadInRadius) * 360.0;
                UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(lineAngle + 90.0), leadInRadius, bool0: false);
                double leadInAngle = LineHelper.LineAngle(unitPoint, leadPoint.LiloPointOnShape) - leadInSweep;
                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadInRadius, leadInAngle, bool0: true);
                leadPoint.LeadInArcCenterPoint = unitPoint;
                leadPoint.LeadInLength = leadInChord;
                leadPoint.LeadInRadius = leadInRadius;
                leadPoint.LeadInAngle = leadInAngle;
                UpdatePiercingHole(leadPoint, configuration);
                return true;
            }
            leadPoint.IsLeadOutAsArcSelected = true;
            double secondLineAngle = LineHelper.LineAngle(secondLine.LineParam.StartPoint, secondLine.LineParam.EndPoint);
            double leadOutChord = LeadConversionHelper.MeasureLeadChord(drawObject);
            double leadOutRadius = 3.0 * num;
            double leadOutCircumference = 6.28 * leadOutRadius;
            if (leadOutChord > leadOutCircumference)
            {
                double extraOffsetDistance2 = LeadStrategyHelper.GetExtraOffsetDistance(secondLine, leadPoint.Type);
                leadOutChord = num + extraOffsetDistance2;
            }
            double leadOutSweep = leadOutChord / (Math.PI * 2.0 * leadOutRadius) * 360.0;
            UnitPoint leadOutArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(secondLineAngle + 90.0), leadOutRadius, bool0: false);
            double leadOutAngle = LineHelper.LineAngle(leadOutArcCenterPoint, leadPoint.LiloPointOnShape) + leadOutSweep;
            leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadOutArcCenterPoint, leadOutRadius, leadOutAngle, bool0: true);
            leadPoint.LeadOutArcCenterPoint = leadOutArcCenterPoint;
            leadPoint.LeadOutLength = leadOutChord;
            leadPoint.LeadOutRadius = leadOutRadius;
            leadPoint.LeadOutAngle = leadOutAngle;
            return true;
        }

        private static bool ConvertOuterLeadFromLineToCurve(CloseShapeTool closeShape, LeadPoint leadPoint, IDrawObject drawObject, LineTool line, CurveTool curve, Configuration configuration, bool isLeadIn)
        {
            double num = LeadFormulas.GetCuttingOffset(configuration, isOuterLead: true);
            bool flag = true;
            if (isLeadIn)
            {
                if (drawObject.ObjectType == CommonEnums.EShape.Line)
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
                if (isLeadIn)
                {
                    leadPoint.IsLeadInAsArcSelected = false;
                    double leadInLength = LeadConversionHelper.MeasureLeadChord(drawObject);
                    double lineAngle = LineHelper.LineAngle(line.LineParam.StartPoint, line.LineParam.EndPoint);
                    double oppositeAngle = lineAngle + 180.0;
                    leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadInLength, oppositeAngle, bool0: true);
                    leadPoint.LeadInLength = leadInLength;
                    leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, leadPoint.LeadInPoint);
                    UpdatePiercingHole(leadPoint, configuration);
                    return true;
                }
                leadPoint.IsLeadOutAsArcSelected = false;
                double leadOutLength = LeadConversionHelper.MeasureLeadChord(drawObject);
                if (leadOutLength == 0.0)
                {
                    leadPoint.LeadOutPoint = leadPoint.LiloPointOnShape;
                    leadPoint.LeadOutArcCenterPoint = leadPoint.LiloPointOnShape;
                }
                else
                {
                    double radialAngle = LineHelper.LineAngle(curve.CurveParam.CenterPoint, leadPoint.LiloPointOnShape);
                    if (!ArcHelper.IsCurveCenterPointInsideShape(closeShape, curve))
                    {
                        radialAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, curve.CurveParam.CenterPoint);
                    }
                    double offsetRadialAngle = radialAngle - arcSweepAngle;
                    leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength, offsetRadialAngle, bool0: true);
                    leadPoint.LeadOutLength = leadOutLength;
                    leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, leadPoint.LeadOutPoint);
                }
                return true;
            }
            if (isLeadIn)
            {
                leadPoint.IsLeadInAsArcSelected = true;
                double num7 = LineHelper.LineAngle(line.LineParam.StartPoint, line.LineParam.EndPoint);
                double leadInChord = LeadConversionHelper.MeasureLeadChord(drawObject);
                double leadInRadius = 3.0 * num;
                double leadInCircumference = 6.28 * leadInRadius;
                if (leadInChord > leadInCircumference)
                {
                    double extraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(line, leadPoint.Type);
                    leadInChord = (2.0 * num) + extraOffsetDistance;
                }
                double leadInSweep = leadInChord / (Math.PI * 2.0 * leadInRadius) * 360.0;
                UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(num7 + 90.0), leadInRadius, bool0: false);
                double leadInAngle = LineHelper.LineAngle(unitPoint, leadPoint.LiloPointOnShape) - leadInSweep;
                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadInRadius, leadInAngle, bool0: true);
                leadPoint.LeadInArcCenterPoint = unitPoint;
                leadPoint.LeadInLength = leadInChord;
                leadPoint.LeadInRadius = leadInRadius;
                leadPoint.LeadInAngle = leadInAngle;
                UpdatePiercingHole(leadPoint, configuration);
                return true;
            }
            leadPoint.IsLeadOutAsArcSelected = true;
            double num12 = LineHelper.LineAngle(curve.CurveParam.CenterPoint, leadPoint.LiloPointOnShape);
            if (!ArcHelper.IsCurveCenterPointInsideShape(closeShape, curve))
            {
                num12 = LineHelper.LineAngle(leadPoint.LiloPointOnShape, curve.CurveParam.CenterPoint);
            }
            double leadOutChord = LeadConversionHelper.MeasureLeadChord(drawObject);
            double radius = curve.CurveParam.Radius;
            double leadOutCircumference = 6.28 * radius;
            if (leadOutChord > leadOutCircumference)
            {
                double extraOffsetDistance2 = LeadStrategyHelper.GetExtraOffsetDistance(line, leadPoint.Type);
                leadOutChord = (1.5 * num) + extraOffsetDistance2;
            }
            double leadOutSweep = leadOutChord / (Math.PI * 2.0 * radius) * 360.0;
            UnitPoint leadOutArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(num12), radius, bool0: false);
            double leadOutAngle = num12 + leadOutSweep + 180.0;
            leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadOutArcCenterPoint, radius, leadOutAngle, bool0: true);
            leadPoint.LeadOutArcCenterPoint = leadOutArcCenterPoint;
            leadPoint.LeadOutLength = leadOutChord;
            leadPoint.LeadOutRadius = radius;
            leadPoint.LeadOutAngle = leadOutAngle;
            return true;
        }

        private static bool ConvertOuterLeadFromCurveToLine(CloseShapeTool closeShape, LeadPoint leadPoint, IDrawObject drawObject, CurveTool curve, LineTool line, Configuration configuration, bool isLeadIn)
        {
            double num = LeadFormulas.GetCuttingOffset(configuration, isOuterLead: true);
            bool flag = true;
            if (isLeadIn)
            {
                if (drawObject.ObjectType == CommonEnums.EShape.Line)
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
                if (isLeadIn)
                {
                    leadPoint.IsLeadInAsArcSelected = false;
                    double leadInLength = LeadConversionHelper.MeasureLeadChord(drawObject);
                    double radialAngle = LineHelper.LineAngle(curve.CurveParam.CenterPoint, leadPoint.LiloPointOnShape);
                    if (!ArcHelper.IsCurveCenterPointInsideShape(closeShape, curve))
                    {
                        radialAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, curve.CurveParam.CenterPoint);
                    }
                    double leadInDirection = radialAngle;
                    leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadInLength, leadInDirection, bool0: true);
                    leadPoint.LeadInLength = leadInLength;
                    leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LeadInPoint, leadPoint.LiloPointOnShape);
                    UpdatePiercingHole(leadPoint, configuration);
                    return true;
                }
                leadPoint.IsLeadOutAsArcSelected = false;
                double leadOutLength = LeadConversionHelper.MeasureLeadChord(drawObject);
                double lineAngle = LineHelper.LineAngle(line.LineParam.StartPoint, line.LineParam.EndPoint);
                leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength, lineAngle, bool0: true);
                leadPoint.LeadOutLength = leadOutLength;
                leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, leadPoint.LeadOutPoint);
                return true;
            }
            if (isLeadIn)
            {
                leadPoint.IsLeadInAsArcSelected = true;
                double leadInChord = LeadConversionHelper.MeasureLeadChord(drawObject);
                double radius = curve.CurveParam.Radius;
                double leadInCircumference = 6.28 * radius;
                if (leadInChord > leadInCircumference)
                {
                    double extraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(curve, leadPoint.Type);
                    leadInChord = (2.0 * num) + extraOffsetDistance;
                }
                double num7 = LineHelper.LineAngle(curve.CurveParam.CenterPoint, leadPoint.LiloPointOnShape);
                if (!ArcHelper.IsCurveCenterPointInsideShape(closeShape, curve))
                {
                    num7 = LineHelper.LineAngle(leadPoint.LiloPointOnShape, curve.CurveParam.CenterPoint);
                }
                double leadInSweep = leadInChord / (Math.PI * 2.0 * radius) * 360.0;
                UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(num7), radius, bool0: false);
                double leadInAngle = num7 - leadInSweep + 180.0;
                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, radius, leadInAngle, bool0: true);
                leadPoint.LeadInArcCenterPoint = unitPoint;
                leadPoint.LeadInLength = leadInChord;
                leadPoint.LeadInRadius = radius;
                leadPoint.LeadInAngle = leadInAngle;
                UpdatePiercingHole(leadPoint, configuration);
                return true;
            }
            leadPoint.IsLeadOutAsArcSelected = true;
            double num9 = LineHelper.LineAngle(line.LineParam.StartPoint, line.LineParam.EndPoint);
            double leadOutChord = LeadConversionHelper.MeasureLeadChord(drawObject);
            double leadOutRadius = 3.0 * num;
            double leadOutCircumference = 6.28 * leadOutRadius;
            if (leadOutChord > leadOutCircumference)
            {
                double extraOffsetDistance2 = LeadStrategyHelper.GetExtraOffsetDistance(line, leadPoint.Type);
                leadOutChord = (1.5 * num) + extraOffsetDistance2;
            }
            double leadOutSweep = leadOutChord / (Math.PI * 2.0 * leadOutRadius) * 360.0;
            UnitPoint leadOutArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(num9 + 90.0), leadOutRadius, bool0: false);
            double leadOutAngle = LineHelper.LineAngle(leadOutArcCenterPoint, leadPoint.LiloPointOnShape) + leadOutSweep;
            leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadOutArcCenterPoint, leadOutRadius, leadOutAngle, bool0: true);
            leadPoint.LeadOutArcCenterPoint = leadOutArcCenterPoint;
            leadPoint.LeadOutLength = leadOutChord;
            leadPoint.LeadOutRadius = leadOutRadius;
            leadPoint.LeadOutAngle = leadOutAngle;
            return true;
        }

        private static bool ConvertOuterLeadBetweenCurves(CloseShapeTool closeShape, LeadPoint leadPoint, IDrawObject drawObject, CurveTool firstCurve, CurveTool secondCurve, Configuration configuration, bool isLeadIn)
        {
            double num = LeadFormulas.GetCuttingOffset(configuration, isOuterLead: true);
            bool flag = true;
            if (drawObject.ObjectType == CommonEnums.EShape.Line)
            {
                flag = false;
            }
            if (flag)
            {
                if (isLeadIn)
                {
                    leadPoint.IsLeadInAsArcSelected = false;
                    double leadInLength = LeadConversionHelper.MeasureLeadChord(drawObject);
                    double firstRadialAngle = LineHelper.LineAngle(firstCurve.CurveParam.CenterPoint, leadPoint.LiloPointOnShape);
                    if (!ArcHelper.IsCurveCenterPointInsideShape(closeShape, firstCurve))
                    {
                        firstRadialAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, firstCurve.CurveParam.CenterPoint);
                    }
                    double leadInDirection = firstRadialAngle;
                    leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadInLength, leadInDirection, bool0: true);
                    leadPoint.LeadInLength = leadInLength;
                    leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LeadInPoint, leadPoint.LiloPointOnShape);
                    UpdatePiercingHole(leadPoint, configuration);
                    return true;
                }
                leadPoint.IsLeadOutAsArcSelected = false;
                double leadOutLength = LeadConversionHelper.MeasureLeadChord(drawObject);
                double secondRadialAngle = LineHelper.LineAngle(secondCurve.CurveParam.CenterPoint, leadPoint.LiloPointOnShape);
                if (!ArcHelper.IsCurveCenterPointInsideShape(closeShape, secondCurve))
                {
                    secondRadialAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, secondCurve.CurveParam.CenterPoint);
                }
                double offsetRadialAngle = secondRadialAngle - arcSweepAngle;
                leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength, offsetRadialAngle, bool0: true);
                leadPoint.LeadOutLength = leadOutLength;
                leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, leadPoint.LeadOutPoint);
                return true;
            }
            if (isLeadIn)
            {
                leadPoint.IsLeadInAsArcSelected = true;
                double leadInChord = LeadConversionHelper.MeasureLeadChord(drawObject);
                double leadInRadius = leadInChord * 5.0 / 6.28;
                double radialAngle = LineHelper.LineAngle(firstCurve.CurveParam.CenterPoint, leadPoint.LiloPointOnShape);
                if (!ArcHelper.IsCurveCenterPointInsideShape(closeShape, firstCurve))
                {
                    radialAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, firstCurve.CurveParam.CenterPoint);
                }
                double leadInSweep = leadInChord / (Math.PI * 2.0 * leadInRadius) * 360.0;
                UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(radialAngle), leadInRadius, bool0: false);
                double leadInAngle = radialAngle - leadInSweep + 180.0;
                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadInRadius, leadInAngle, bool0: true);
                leadPoint.LeadInArcCenterPoint = unitPoint;
                leadPoint.LeadInLength = leadInChord;
                leadPoint.LeadInRadius = leadInRadius;
                leadPoint.LeadInAngle = leadInAngle;
                UpdatePiercingHole(leadPoint, configuration);
                return true;
            }
            leadPoint.IsLeadOutAsArcSelected = true;
            double leadOutChord = LeadConversionHelper.MeasureLeadChord(drawObject);
            double leadOutRadius = 3.0 * num;
            double leadOutCircumference = 6.28 * leadOutRadius;
            if (leadOutChord > leadOutCircumference)
            {
                double extraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(secondCurve, leadPoint.Type);
                leadOutChord = (1.5 * num) + extraOffsetDistance;
            }
            double outRadialAngle = LineHelper.LineAngle(secondCurve.CurveParam.CenterPoint, leadPoint.LiloPointOnShape);
            if (!ArcHelper.IsCurveCenterPointInsideShape(closeShape, secondCurve))
            {
                outRadialAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, secondCurve.CurveParam.CenterPoint);
            }
            double leadOutSweep = leadOutChord / (Math.PI * 2.0 * leadOutRadius) * 360.0;
            UnitPoint leadOutArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(outRadialAngle), leadOutRadius, bool0: false);
            double leadOutAngle = outRadialAngle + leadOutSweep + 180.0;
            leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadOutArcCenterPoint, leadOutRadius, leadOutAngle, bool0: true);
            leadPoint.LeadOutArcCenterPoint = leadOutArcCenterPoint;
            leadPoint.LeadOutLength = leadOutChord;
            leadPoint.LeadOutRadius = leadOutRadius;
            leadPoint.LeadOutAngle = leadOutAngle;
            return true;
        }

        private static bool ConvertInnerContourLead(CloseShapeTool closeShape, LeadPoint leadPoint, IDrawObject drawObject, bool isLeadIn, BevelCuttingType bevelCuttingType)
        {
            bool flag;
            if (!(flag = BevelShapeHelper.IsBevelAppliedOnEdges(closeShape)))
            {
                flag = BevelShapeHelper.IsBevelExistOnEdgesOnly(closeShape, bevelCuttingType);
            }
            if (flag)
            {
                IDrawObject secondDrawObject = isLeadIn ? leadPoint.DrawObjects.First() : leadPoint.DrawObjects.Last();
                return ConvertInnerBevelEdgeLead(bevelCuttingType, leadPoint as BevelLeadPoint, drawObject, secondDrawObject, isLeadIn);
            }
            List<IDrawObject> drawObjects = leadPoint.DrawObjects;
            if (drawObjects.Count == 0)
            {
                return false;
            }
            CloseShapeTool? closeShapeFromShapes = CloseShapeTool.CreateCloseShapeFromShapes(drawObjects);
            return closeShapeFromShapes is not null
                && ConvertInnerContourLeadSide(closeShapeFromShapes, leadPoint, drawObject, drawObjects.First(), drawObjects.Last(), isLeadIn);
        }

        private static bool ConvertInnerContourLeadSide(CloseShapeTool? closeShape, LeadPoint? leadPoint, IDrawObject? firstDrawObject, IDrawObject firstSecondDrawObject, IDrawObject secondSecondDrawObject, bool isLeadIn)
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
            if (firstSecondDrawObject != null && secondSecondDrawObject != null)
            {
                Configuration configuration = Configuration.GetConfiguration();
                return isLeadIn
                    ? ConvertInnerLeadIn(closeShape, leadPoint, firstDrawObject, firstSecondDrawObject, configuration)
                    : ConvertInnerLeadOut(closeShape, leadPoint, firstDrawObject, secondSecondDrawObject, configuration);
            }
            return false;
        }

        private static bool ConvertInnerLeadIn(CloseShapeTool closeShape, LeadPoint leadPoint, IDrawObject firstDrawObject, IDrawObject secondDrawObject, Configuration configuration)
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
                            CurveTool curveTool = curve;
                            leadPoint.IsLeadInAsArcSelected = false;
                            double leadInLength2 = LeadConversionHelper.MeasureLeadChord(firstDrawObject);
                            double num10 = LineHelper.LineAngle(curveTool.CurveParam.CenterPoint, leadPoint.LiloPointOnShape);
                            double num11 = num10 + 180.0;
                            leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadInLength2, num11, bool0: true);
                            leadPoint.LeadInLength = leadInLength2;
                            leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LeadInPoint, leadPoint.LiloPointOnShape);
                            UpdatePiercingHole(leadPoint, configuration);
                            return true;
                        }
                        leadPoint.IsLeadInAsArcSelected = true;
                        CurveTool drawObject = curve;
                        double num12 = LeadConversionHelper.MeasureLeadChord(firstDrawObject);
                        double leadInRadius = 3.0 * num;
                        leadInRadius = LimitArcRadiusForSmallHole(leadInRadius, drawObject);
                        double num13 = 6.28 * leadInRadius;
                        if (num12 > num13)
                        {
                            double extraOffsetDistance2 = LeadStrategyHelper.GetExtraOffsetDistance(secondDrawObject, leadPoint.Type);
                            num12 = (leadInRadius * 2.0 * 3.14 / 5.0) + extraOffsetDistance2;
                        }
                        double num14 = LineHelper.LineAngle(drawObject.CurveParam.CenterPoint, leadPoint.LiloPointOnShape);
                        if (!closeShape.IsPointInside(drawObject.CurveParam.CenterPoint))
                        {
                            num14 += 180.0;
                        }
                        leadPoint.LeadInRadius = leadInRadius;
                        leadPoint.LeadInLength = num12;
                        bool flag2 = true;
                        while (num12 != 0.0 && leadInRadius != 0.0)
                        {
                            double num15 = num12 / (Math.PI * 2.0 * leadInRadius) * 360.0;
                            UnitPoint leadInArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(num14 + 180.0), leadInRadius, bool0: false);
                            double num16 = num14 - num15;
                            leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadInArcCenterPoint, leadInRadius, num16, bool0: true);
                            leadPoint.LeadInArcCenterPoint = leadInArcCenterPoint;
                            if (!closeShape.IsLeadPointValid(leadPoint.LeadInPoint, leadPoint.IsOuterLead) && flag2)
                            {
                                num14 += 180.0;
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
                case { ObjectType: CommonEnums.EShape.Line }:
                    {
                        if (flag)
                        {
                            leadPoint.IsLeadInAsArcSelected = false;
                            double leadInLength = LeadConversionHelper.MeasureLeadChord(firstDrawObject);
                            double shapeAngle = ShapeHelper.GetShapeAngle(secondDrawObject);
                            double num2 = shapeAngle + value;
                            leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadInLength, num2, bool0: true);
                            leadPoint.LeadInLength = leadInLength;
                            leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LeadInPoint, leadPoint.LiloPointOnShape);
                            UpdatePiercingHole(leadPoint, configuration);
                            return true;
                        }
                        leadPoint.IsLeadInAsArcSelected = true;
                        LineTool? lineTool = secondDrawObject as LineTool;
                        double leadChord = LeadConversionHelper.MeasureLeadChord(firstDrawObject);
                        double offsetBy = 3.0 * num;
                        double num5 = 6.28 * offsetBy;
                        if (leadChord > num5)
                        {
                            double extraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(secondDrawObject, leadPoint.Type);
                            leadChord = (offsetBy * 2.0 * 3.14 / 5.0) + extraOffsetDistance;
                        }
                        double num6 = LineHelper.LineAngle((lineTool ?? throw new UnreachableException("lineTool has no value.")).LineParam.StartPoint, lineTool.LineParam.EndPoint);
                        double num7 = leadChord / (Math.PI * 2.0 * offsetBy) * 360.0;
                        UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(num6 + 90.0), offsetBy, bool0: false);
                        double num8 = LineHelper.LineAngle(unitPoint, leadPoint.LiloPointOnShape);
                        if (leadChord != 0.0 && offsetBy != 0.0)
                        {
                            double num9 = num8 - num7;
                            leadPoint.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, offsetBy, num9, bool0: true);
                            leadPoint.LeadInArcCenterPoint = unitPoint;
                        }
                        else
                        {
                            leadPoint.LeadInPoint = leadPoint.LiloPointOnShape;
                            leadPoint.LeadInArcCenterPoint = leadPoint.LiloPointOnShape;
                        }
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
                            CurveTool curveTool = curve;
                            leadPoint.IsLeadOutAsArcSelected = false;
                            double leadOutLength2 = LeadConversionHelper.MeasureLeadChord(firstDrawObject);
                            double num10 = LineHelper.LineAngle(curveTool.CurveParam.CenterPoint, leadPoint.LiloPointOnShape);
                            double num11 = num10 + 180.0 - arcSweepAngle;
                            leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength2, num11, bool0: true);
                            leadPoint.LeadOutLength = leadOutLength2;
                            leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, leadPoint.LeadOutPoint);
                            return true;
                        }
                        leadPoint.IsLeadOutAsArcSelected = true;
                        CurveTool drawObject = curve;
                        double num12 = LeadConversionHelper.MeasureLeadChord(firstDrawObject);
                        double leadOutRadius2 = 3.0 * num;
                        leadOutRadius2 = LimitArcRadiusForSmallHole(leadOutRadius2, drawObject);
                        double num13 = 6.28 * leadOutRadius2;
                        if (num12 > num13)
                        {
                            num12 = CommonConstants.MMScan;
                        }
                        double num14 = LineHelper.LineAngle(drawObject.CurveParam.CenterPoint, leadPoint.LiloPointOnShape);
                        if (!closeShape.IsPointInside(drawObject.CurveParam.CenterPoint))
                        {
                            num14 += 180.0;
                        }
                        leadPoint.LeadOutRadius = leadOutRadius2;
                        leadPoint.LeadOutLength = num12;
                        bool flag2 = true;
                        while (num12 != 0.0 && leadOutRadius2 != 0.0)
                        {
                            double num15 = num12 / (Math.PI * 2.0 * leadOutRadius2) * 360.0;
                            UnitPoint leadOutArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(num14 + 180.0), leadOutRadius2, bool0: false);
                            double num16 = num14 + num15;
                            leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadOutArcCenterPoint, leadOutRadius2, num16, bool0: true);
                            leadPoint.LeadOutArcCenterPoint = leadOutArcCenterPoint;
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
                case { ObjectType: CommonEnums.EShape.Line }:
                    {
                        if (flag)
                        {
                            leadPoint.IsLeadOutAsArcSelected = false;
                            double shapeAngle = ShapeHelper.GetShapeAngle(secondDrawObject);
                            double leadOutLength = LeadConversionHelper.MeasureLeadChord(firstDrawObject);
                            double num2 = shapeAngle + 90.0 - arcSweepAngle;
                            leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength, num2, bool0: true);
                            leadPoint.LeadOutLength = leadOutLength;
                            leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, leadPoint.LeadOutPoint);
                            return true;
                        }
                        leadPoint.IsLeadOutAsArcSelected = true;
                        LineTool? lineTool = secondDrawObject as LineTool;
                        double num3 = LeadConversionHelper.MeasureLeadChord(firstDrawObject);
                        double leadOutRadius = 3.0 * num;
                        double num5 = 6.28 * leadOutRadius;
                        if (num3 > num5)
                        {
                            num3 = CommonConstants.MMScan;
                        }
                        double num6 = LineHelper.LineAngle((lineTool ?? throw new UnreachableException("lineTool has no value.")).LineParam.StartPoint, lineTool.LineParam.EndPoint);
                        double num7 = num3 / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                        UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(num6 + 90.0), leadOutRadius, bool0: false);
                        double num8 = LineHelper.LineAngle(unitPoint, leadPoint.LiloPointOnShape);
                        if (num3 != 0.0 && leadOutRadius != 0.0)
                        {
                            double num9 = num8 + num7;
                            leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint, leadOutRadius, num9, bool0: true);
                            leadPoint.LeadOutArcCenterPoint = unitPoint;
                            leadPoint.LeadOutRadius = leadOutRadius;
                            leadPoint.LeadOutLength = num3;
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

        private static bool ConvertOuterBevelEdgeLead(BevelLeadPoint? bevelLeadPoint, IDrawObject? firstDrawObject, IDrawObject? secondDrawObject, bool flag9)
        {
            if (bevelLeadPoint == null)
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
            return secondDrawObject.ObjectType switch
            {
                CommonEnums.EShape.Curve => ConvertOuterBevelEdgeLeadOnCurve(bevelLeadPoint, firstDrawObject, (CurveTool)secondDrawObject, configuration, flag9),
                CommonEnums.EShape.Line => ConvertOuterBevelEdgeLeadOnLine(bevelLeadPoint, firstDrawObject, (LineTool)secondDrawObject, configuration, flag9),
                CommonEnums.EShape.Circle
                    or CommonEnums.EShape.Arc
                    or CommonEnums.EShape.Rectangle
                    or CommonEnums.EShape.Ellipse
                    or CommonEnums.EShape.PolyLine
                    or CommonEnums.EShape.Polygon
                    or CommonEnums.EShape.Text
                    or CommonEnums.EShape.ClosedShape
                    or CommonEnums.EShape.LeadInLeadOut
                    or CommonEnums.EShape.CAMShape
                    or CommonEnums.EShape.CuttingTool
                    or CommonEnums.EShape.Arc2
                    or CommonEnums.EShape.Arc3
                    or CommonEnums.EShape.BezierCurve
                    or CommonEnums.EShape.PolyBezierCurve
                    or CommonEnums.EShape.Remnant
                    or CommonEnums.EShape.Dimension
                    or CommonEnums.EShape.Insert
                    or CommonEnums.EShape.Spline
                    or CommonEnums.EShape.MText
                    or CommonEnums.EShape.RectangleUsingHeightWidth
                    or CommonEnums.EShape.RectangleUsingStartPointEndPoint
                    or CommonEnums.EShape.LineUsingInputDialog
                    or CommonEnums.EShape.CircleUsingInputDialog
                    or CommonEnums.EShape.PolygonUsingInputDialog
                    or CommonEnums.EShape.EllipseUsingInputDialog
                    or CommonEnums.EShape.ErrorTool
                    or CommonEnums.EShape.Point
                    or CommonEnums.EShape.Oval
                    or CommonEnums.EShape.RadiusSlot
                    or CommonEnums.EShape.CommonCutGuide
                    or CommonEnums.EShape.CommonCutLeadGuide
                    or CommonEnums.EShape.CommonCutLeadDirectionGuide
                    or CommonEnums.EShape.JoinTool
                    or CommonEnums.EShape.Square
                    or CommonEnums.EShape.EquilateralTriangle
                    or CommonEnums.EShape.Triangle
                    or CommonEnums.EShape.IrregularShape
                    or CommonEnums.EShape.Image
                    or CommonEnums.EShape.TextMark => false,
                _ => false,
            };
        }

        private static bool ConvertOuterBevelEdgeLeadOnLine(BevelLeadPoint bevelLeadPoint, IDrawObject drawObject, LineTool line, Configuration configuration, bool flag9)
        {
            double num = LeadFormulas.GetCuttingOffset(configuration, isOuterLead: true);
            if (drawObject.ObjectType != CommonEnums.EShape.Line)
            {
                if (flag9)
                {
                    bevelLeadPoint.IsLeadInAsArcSelected = false;
                    double num2 = LineHelper.LineAngle(line.LineParam.StartPoint, line.LineParam.EndPoint);
                    double leadInLength = LeadConversionHelper.MeasureLeadChord(drawObject);
                    double num3 = num2 + 180.0;
                    bevelLeadPoint.LeadInPoint = CircleHelper.PointOnCircle(bevelLeadPoint.LiPointOnShape, leadInLength, num3, bool0: true);
                    bevelLeadPoint.LeadInLength = leadInLength;
                    bevelLeadPoint.LeadInAngle = LineHelper.LineAngle(bevelLeadPoint.LeadInPoint, bevelLeadPoint.LiPointOnShape);
                    UpdatePiercingHole(bevelLeadPoint, configuration);
                    return true;
                }
                bevelLeadPoint.IsLeadOutAsArcSelected = false;
                double num4 = LineHelper.LineAngle(line.LineParam.StartPoint, line.LineParam.EndPoint);
                double leadOutLength = LeadConversionHelper.MeasureLeadChord(drawObject);
                double num5 = num4;
                bevelLeadPoint.LeadOutPoint = CircleHelper.PointOnCircle(bevelLeadPoint.LoPointOnShape, leadOutLength, num5, bool0: true);
                bevelLeadPoint.LeadOutLength = leadOutLength;
                bevelLeadPoint.LeadOutAngle = LineHelper.LineAngle(bevelLeadPoint.LoPointOnShape, bevelLeadPoint.LeadOutPoint);
                return true;
            }
            if (flag9)
            {
                bevelLeadPoint.IsLeadInAsArcSelected = true;
                double num6 = LineHelper.LineAngle(line.LineParam.StartPoint, line.LineParam.EndPoint);
                double num7 = LeadConversionHelper.MeasureLeadChord(drawObject);
                double leadInRadius = 3.0 * num;
                double num9 = 6.28 * leadInRadius;
                if (num7 > num9)
                {
                    double extraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(line, bevelLeadPoint.Type);
                    num7 = (2.0 * num) + extraOffsetDistance;
                }
                double num10 = num7 / (Math.PI * 2.0 * leadInRadius) * 360.0;
                UnitPoint unitPoint = HitUtil.LineEndpoint(bevelLeadPoint.LiPointOnShape, ConversionHelper.DegressToRadians(num6 + 90.0), leadInRadius, bool0: false);
                double leadInAngle = LineHelper.LineAngle(unitPoint, bevelLeadPoint.LiPointOnShape) - num10;
                bevelLeadPoint.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadInRadius, leadInAngle, bool0: true);
                bevelLeadPoint.LeadInArcCenterPoint = unitPoint;
                bevelLeadPoint.LeadInLength = num7;
                bevelLeadPoint.LeadInRadius = leadInRadius;
                bevelLeadPoint.LeadInAngle = leadInAngle;
                UpdatePiercingHole(bevelLeadPoint, configuration);
                return true;
            }
            bevelLeadPoint.IsLeadOutAsArcSelected = true;
            double num11 = LineHelper.LineAngle(line.LineParam.StartPoint, line.LineParam.EndPoint);
            double num12 = LeadConversionHelper.MeasureLeadChord(drawObject);
            double leadOutRadius = 3.0 * num;
            double num14 = 6.28 * leadOutRadius;
            if (num12 > num14)
            {
                double extraOffsetDistance2 = LeadStrategyHelper.GetExtraOffsetDistance(line, bevelLeadPoint.Type);
                num12 = num + extraOffsetDistance2;
            }
            double num15 = num12 / (Math.PI * 2.0 * leadOutRadius) * 360.0;
            UnitPoint leadOutArcCenterPoint = HitUtil.LineEndpoint(bevelLeadPoint.LoPointOnShape, ConversionHelper.DegressToRadians(num11 + 90.0), leadOutRadius, bool0: false);
            double leadOutAngle = LineHelper.LineAngle(leadOutArcCenterPoint, bevelLeadPoint.LoPointOnShape) + num15;
            bevelLeadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadOutArcCenterPoint, leadOutRadius, leadOutAngle, bool0: true);
            bevelLeadPoint.LeadOutArcCenterPoint = leadOutArcCenterPoint;
            bevelLeadPoint.LeadOutLength = num12;
            bevelLeadPoint.LeadOutRadius = leadOutRadius;
            bevelLeadPoint.LeadOutAngle = leadOutAngle;
            return true;
        }

        private static bool ConvertOuterBevelEdgeLeadOnCurve(BevelLeadPoint bevelLeadPoint, IDrawObject drawObject, CurveTool curve, Configuration configuration, bool flag9)
        {
            double num = LeadFormulas.GetCuttingOffset(configuration, isOuterLead: true);
            bool flag = true;
            if (drawObject.ObjectType == CommonEnums.EShape.Line)
            {
                flag = false;
            }
            if (flag)
            {
                if (flag9)
                {
                    bevelLeadPoint.IsLeadInAsArcSelected = false;
                    double num2 = LineHelper.LineAngle(curve.CurveParam.CenterPoint, bevelLeadPoint.LiPointOnShape);
                    CloseShapeTool? originalSideCloseShape = bevelLeadPoint.OriginalSideCloseShape;
                    IDrawObject originalSideObject = bevelLeadPoint.GetOriginalSideObject(curve);
                    double num3 = -1.0;
                    if (originalSideObject == curve)
                    {
                        num3 = BevelShapeHelper.GetBevelOffset(originalSideObject, bevelLeadPoint.Type);
                    }
                    if (originalSideObject.ObjectType == CommonEnums.EShape.Curve)
                    {
                        if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape, (CurveTool)originalSideObject, num3))
                        {
                            num2 = LineHelper.LineAngle(bevelLeadPoint.LiPointOnShape, curve.CurveParam.CenterPoint);
                        }
                    }
                    else if (originalSideObject.ObjectType == CommonEnums.EShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape, originalSideObject as ArcTool, num3))
                    {
                        num2 = LineHelper.LineAngle(bevelLeadPoint.LiPointOnShape, curve.CurveParam.CenterPoint);
                    }
                    double leadInLength = LeadConversionHelper.MeasureLeadChord(drawObject);
                    double num4 = num2;
                    bevelLeadPoint.LeadInPoint = CircleHelper.PointOnCircle(bevelLeadPoint.LiPointOnShape, leadInLength, num4, bool0: true);
                    bevelLeadPoint.LeadInLength = leadInLength;
                    bevelLeadPoint.LeadInAngle = LineHelper.LineAngle(bevelLeadPoint.LeadInPoint, bevelLeadPoint.LiPointOnShape);
                    UpdatePiercingHole(bevelLeadPoint, configuration);
                    return true;
                }
                bevelLeadPoint.IsLeadOutAsArcSelected = false;
                double leadOutLength = LeadConversionHelper.MeasureLeadChord(drawObject);
                double num5 = LineHelper.LineAngle(curve.CurveParam.CenterPoint, bevelLeadPoint.LoPointOnShape);
                CloseShapeTool? originalSideCloseShape2 = bevelLeadPoint.OriginalSideCloseShape;
                IDrawObject originalSideObject2 = bevelLeadPoint.GetOriginalSideObject(curve);
                double num6 = -1.0;
                if (originalSideObject2 == curve)
                {
                    num6 = BevelShapeHelper.GetBevelOffset(originalSideObject2, bevelLeadPoint.Type);
                }
                if (originalSideObject2.ObjectType == CommonEnums.EShape.Curve)
                {
                    if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape2, (CurveTool)originalSideObject2, num6))
                    {
                        num5 = LineHelper.LineAngle(bevelLeadPoint.LoPointOnShape, curve.CurveParam.CenterPoint);
                    }
                }
                else if (originalSideObject2.ObjectType == CommonEnums.EShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape2, originalSideObject2 as ArcTool, num6))
                {
                    num5 = LineHelper.LineAngle(bevelLeadPoint.LoPointOnShape, curve.CurveParam.CenterPoint);
                }
                double num7 = num5 - 45.0;
                bevelLeadPoint.LeadOutPoint = CircleHelper.PointOnCircle(bevelLeadPoint.LoPointOnShape, leadOutLength, num7, bool0: true);
                bevelLeadPoint.LeadOutLength = leadOutLength;
                bevelLeadPoint.LeadOutAngle = LineHelper.LineAngle(bevelLeadPoint.LoPointOnShape, bevelLeadPoint.LeadOutPoint);
                return true;
            }
            if (flag9)
            {
                bevelLeadPoint.IsLeadInAsArcSelected = true;
                double num8 = LeadConversionHelper.MeasureLeadChord(drawObject);
                double leadInRadius = num8 * 5.0 / 6.28;
                double num10 = LineHelper.LineAngle(curve.CurveParam.CenterPoint, bevelLeadPoint.LiPointOnShape);
                CloseShapeTool? originalSideCloseShape3 = bevelLeadPoint.OriginalSideCloseShape;
                IDrawObject originalSideObject3 = bevelLeadPoint.GetOriginalSideObject(curve);
                double num11 = -1.0;
                if (originalSideObject3 == curve)
                {
                    num11 = BevelShapeHelper.GetBevelOffset(originalSideObject3, bevelLeadPoint.Type);
                }
                if (originalSideObject3.ObjectType == CommonEnums.EShape.Curve)
                {
                    if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape3, (CurveTool)originalSideObject3, num11))
                    {
                        num10 = LineHelper.LineAngle(bevelLeadPoint.LiPointOnShape, curve.CurveParam.CenterPoint);
                    }
                }
                else if (originalSideObject3.ObjectType == CommonEnums.EShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape3, originalSideObject3 as ArcTool, num11))
                {
                    num10 = LineHelper.LineAngle(bevelLeadPoint.LiPointOnShape, curve.CurveParam.CenterPoint);
                }
                double num12 = num8 / (Math.PI * 2.0 * leadInRadius) * 360.0;
                UnitPoint unitPoint = HitUtil.LineEndpoint(bevelLeadPoint.LiPointOnShape, ConversionHelper.DegressToRadians(num10), leadInRadius, bool0: false);
                double leadInAngle = num10 - num12 + 180.0;
                bevelLeadPoint.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadInRadius, leadInAngle, bool0: true);
                bevelLeadPoint.LeadInArcCenterPoint = unitPoint;
                bevelLeadPoint.LeadInLength = num8;
                bevelLeadPoint.LeadInRadius = leadInRadius;
                bevelLeadPoint.LeadInAngle = leadInAngle;
                UpdatePiercingHole(bevelLeadPoint, configuration);
                return true;
            }
            bevelLeadPoint.IsLeadOutAsArcSelected = true;
            double num13 = LeadConversionHelper.MeasureLeadChord(drawObject);
            double leadOutRadius = 3.0 * num;
            double num15 = 6.28 * leadOutRadius;
            if (num13 > num15)
            {
                double extraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(curve, bevelLeadPoint.Type);
                num13 = (1.5 * num) + extraOffsetDistance;
            }
            double num16 = LineHelper.LineAngle(curve.CurveParam.CenterPoint, bevelLeadPoint.LoPointOnShape);
            CloseShapeTool? originalSideCloseShape4 = bevelLeadPoint.OriginalSideCloseShape;
            IDrawObject originalSideObject4 = bevelLeadPoint.GetOriginalSideObject(curve);
            double num17 = -1.0;
            if (originalSideObject4 == curve)
            {
                num17 = BevelShapeHelper.GetBevelOffset(originalSideObject4, bevelLeadPoint.Type);
            }
            if (originalSideObject4.ObjectType == CommonEnums.EShape.Curve)
            {
                if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape4, (CurveTool)originalSideObject4, num17))
                {
                    num16 = LineHelper.LineAngle(bevelLeadPoint.LoPointOnShape, curve.CurveParam.CenterPoint);
                }
            }
            else if (originalSideObject4.ObjectType == CommonEnums.EShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape4, originalSideObject4 as ArcTool, num17))
            {
                num16 = LineHelper.LineAngle(bevelLeadPoint.LoPointOnShape, curve.CurveParam.CenterPoint);
            }
            double num18 = num13 / (Math.PI * 2.0 * leadOutRadius) * 360.0;
            UnitPoint leadOutArcCenterPoint = HitUtil.LineEndpoint(bevelLeadPoint.LoPointOnShape, ConversionHelper.DegressToRadians(num16), leadOutRadius, bool0: false);
            double leadOutAngle = num16 + num18 + 180.0;
            bevelLeadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadOutArcCenterPoint, leadOutRadius, leadOutAngle, bool0: true);
            bevelLeadPoint.LeadOutArcCenterPoint = leadOutArcCenterPoint;
            bevelLeadPoint.LeadOutLength = num13;
            bevelLeadPoint.LeadOutRadius = leadOutRadius;
            bevelLeadPoint.LeadOutAngle = leadOutAngle;
            return true;
        }

        private static bool ConvertInnerBevelEdgeLead(BevelCuttingType bevelCuttingType, BevelLeadPoint? bevelLeadPoint, IDrawObject? firstDrawObject, IDrawObject? secondDrawObject, bool flag9)
        {
            if (bevelLeadPoint == null)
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
            return secondDrawObject.ObjectType switch
            {
                CommonEnums.EShape.Curve => ConvertInnerBevelEdgeLeadOnCurve(bevelLeadPoint, firstDrawObject, (CurveTool)secondDrawObject, configuration, flag9),
                CommonEnums.EShape.Line => ConvertInnerBevelEdgeLeadOnLine(bevelCuttingType, bevelLeadPoint, firstDrawObject, (LineTool)secondDrawObject, configuration, flag9),
                CommonEnums.EShape.Circle
                    or CommonEnums.EShape.Arc
                    or CommonEnums.EShape.Rectangle
                    or CommonEnums.EShape.Ellipse
                    or CommonEnums.EShape.PolyLine
                    or CommonEnums.EShape.Polygon
                    or CommonEnums.EShape.Text
                    or CommonEnums.EShape.ClosedShape
                    or CommonEnums.EShape.LeadInLeadOut
                    or CommonEnums.EShape.CAMShape
                    or CommonEnums.EShape.CuttingTool
                    or CommonEnums.EShape.Arc2
                    or CommonEnums.EShape.Arc3
                    or CommonEnums.EShape.BezierCurve
                    or CommonEnums.EShape.PolyBezierCurve
                    or CommonEnums.EShape.Remnant
                    or CommonEnums.EShape.Dimension
                    or CommonEnums.EShape.Insert
                    or CommonEnums.EShape.Spline
                    or CommonEnums.EShape.MText
                    or CommonEnums.EShape.RectangleUsingHeightWidth
                    or CommonEnums.EShape.RectangleUsingStartPointEndPoint
                    or CommonEnums.EShape.LineUsingInputDialog
                    or CommonEnums.EShape.CircleUsingInputDialog
                    or CommonEnums.EShape.PolygonUsingInputDialog
                    or CommonEnums.EShape.EllipseUsingInputDialog
                    or CommonEnums.EShape.ErrorTool
                    or CommonEnums.EShape.Point
                    or CommonEnums.EShape.Oval
                    or CommonEnums.EShape.RadiusSlot
                    or CommonEnums.EShape.CommonCutGuide
                    or CommonEnums.EShape.CommonCutLeadGuide
                    or CommonEnums.EShape.CommonCutLeadDirectionGuide
                    or CommonEnums.EShape.JoinTool
                    or CommonEnums.EShape.Square
                    or CommonEnums.EShape.EquilateralTriangle
                    or CommonEnums.EShape.Triangle
                    or CommonEnums.EShape.IrregularShape
                    or CommonEnums.EShape.Image
                    or CommonEnums.EShape.TextMark => false,
                _ => false,
            };
        }

        private static bool ConvertInnerBevelEdgeLeadOnLine(BevelCuttingType bevelCuttingType, BevelLeadPoint bevelLeadPoint, IDrawObject drawObject, LineTool line, Configuration configuration, bool flag9)
        {
            bool flag = true;
            if (flag9)
            {
                if (drawObject.ObjectType == CommonEnums.EShape.Line)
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
                if (flag9)
                {
                    bevelLeadPoint.IsLeadInAsArcSelected = false;
                    double leadInLength = LeadConversionHelper.MeasureLeadChord(drawObject);
                    double shapeAngle = ShapeHelper.GetShapeAngle(line);
                    double num = shapeAngle + 90.0;
                    bevelLeadPoint.LeadInPoint = CircleHelper.PointOnCircle(bevelLeadPoint.LiPointOnShape, leadInLength, num, bool0: true);
                    bevelLeadPoint.LeadInLength = leadInLength;
                    bevelLeadPoint.LeadInAngle = LineHelper.LineAngle(bevelLeadPoint.LeadInPoint, bevelLeadPoint.LiloPointOnShape);
                    UpdatePiercingHole(bevelLeadPoint, configuration);
                    return true;
                }
                bevelLeadPoint.IsLeadOutAsArcSelected = false;
                _ = LineHelper.LineAngle(line.LineParam.StartPoint, line.LineParam.EndPoint);
                double leadOutLength = LeadConversionHelper.MeasureLeadChord(drawObject);
                double shapeAngle2 = ShapeHelper.GetShapeAngle(line);
                double num2 = shapeAngle2 + 45.0;
                bevelLeadPoint.LeadOutPoint = CircleHelper.PointOnCircle(bevelLeadPoint.LoPointOnShape, leadOutLength, num2, bool0: true);
                bevelLeadPoint.LeadOutLength = leadOutLength;
                bevelLeadPoint.LeadOutAngle = LineHelper.LineAngle(bevelLeadPoint.LoPointOnShape, bevelLeadPoint.LeadOutPoint);
                return true;
            }
            if (flag9)
            {
                bevelLeadPoint.IsLeadInAsArcSelected = true;
                _ = LeadStrategyHelper.GetExtraOffsetDistance(line, bevelCuttingType);
                double num3 = LeadConversionHelper.MeasureLeadChord(drawObject);
                double leadInRadius = num3 * 5.0 / 6.28;
                double shapeAngle3 = ShapeHelper.GetShapeAngle(line);
                double num5 = num3 / (Math.PI * 2.0 * leadInRadius) * 360.0;
                UnitPoint unitPoint = HitUtil.LineEndpoint(bevelLeadPoint.LiPointOnShape, ConversionHelper.DegressToRadians(shapeAngle3 + 90.0), leadInRadius, bool0: false);
                double num6 = LineHelper.LineAngle(unitPoint, bevelLeadPoint.LiPointOnShape);
                double leadInAngle = num6 - num5;
                bevelLeadPoint.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadInRadius, leadInAngle, bool0: true);
                bevelLeadPoint.LeadInArcCenterPoint = unitPoint;
                bevelLeadPoint.LeadInLength = num3;
                bevelLeadPoint.LeadInRadius = leadInRadius;
                bevelLeadPoint.LeadInAngle = leadInAngle;
                UpdatePiercingHole(bevelLeadPoint, configuration);
                return true;
            }
            bevelLeadPoint.IsLeadOutAsArcSelected = true;
            _ = LeadStrategyHelper.GetExtraOffsetDistance(line, bevelCuttingType);
            double num7 = LeadConversionHelper.MeasureLeadChord(drawObject);
            double leadOutRadius = num7 * 5.0 / 6.28;
            double shapeAngle4 = ShapeHelper.GetShapeAngle(line);
            double num9 = num7 / (Math.PI * 2.0 * leadOutRadius) * 360.0;
            UnitPoint leadOutArcCenterPoint = HitUtil.LineEndpoint(bevelLeadPoint.LoPointOnShape, ConversionHelper.DegressToRadians(shapeAngle4 + 90.0), leadOutRadius, bool0: false);
            double num10 = LineHelper.LineAngle(leadOutArcCenterPoint, bevelLeadPoint.LoPointOnShape);
            double leadOutAngle = num10 + num9;
            bevelLeadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadOutArcCenterPoint, leadOutRadius, leadOutAngle, bool0: true);
            bevelLeadPoint.LeadOutArcCenterPoint = leadOutArcCenterPoint;
            bevelLeadPoint.LeadOutLength = num7;
            bevelLeadPoint.LeadOutRadius = leadOutRadius;
            bevelLeadPoint.LeadOutAngle = leadOutAngle;
            return true;
        }

        private static bool ConvertInnerBevelEdgeLeadOnCurve(BevelLeadPoint bevelLeadPoint, IDrawObject drawObject, CurveTool curve, Configuration configuration, bool flag9)
        {
            bool flag = true;
            if (flag9)
            {
                if (drawObject.ObjectType == CommonEnums.EShape.Line)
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
                if (flag9)
                {
                    bevelLeadPoint.IsLeadInAsArcSelected = false;
                    double leadInLength = LeadConversionHelper.MeasureLeadChord(drawObject);
                    double num = LineHelper.LineAngle(curve.CurveParam.CenterPoint, bevelLeadPoint.LiPointOnShape);
                    CloseShapeTool? originalSideCloseShape = bevelLeadPoint.OriginalSideCloseShape;
                    IDrawObject originalSideObject = bevelLeadPoint.GetOriginalSideObject(curve);
                    double num2 = -1.0;
                    if (originalSideObject == curve)
                    {
                        num2 = BevelShapeHelper.GetBevelOffset(originalSideObject, bevelLeadPoint.Type);
                    }
                    if (originalSideObject.ObjectType == CommonEnums.EShape.Curve)
                    {
                        if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape, (CurveTool)originalSideObject, num2))
                        {
                            num = LineHelper.LineAngle(bevelLeadPoint.LiPointOnShape, curve.CurveParam.CenterPoint);
                        }
                    }
                    else if (originalSideObject.ObjectType == CommonEnums.EShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape, originalSideObject as ArcTool, num2))
                    {
                        num = LineHelper.LineAngle(bevelLeadPoint.LiPointOnShape, curve.CurveParam.CenterPoint);
                    }
                    double num3 = num + 180.0;
                    bevelLeadPoint.LeadInPoint = CircleHelper.PointOnCircle(bevelLeadPoint.LiPointOnShape, leadInLength, num3, bool0: true);
                    bevelLeadPoint.LeadInLength = leadInLength;
                    bevelLeadPoint.LeadInAngle = LineHelper.LineAngle(bevelLeadPoint.LeadInPoint, bevelLeadPoint.LiPointOnShape);
                    UpdatePiercingHole(bevelLeadPoint, configuration);
                    return true;
                }
                bevelLeadPoint.IsLeadOutAsArcSelected = false;
                double leadOutLength = LeadConversionHelper.MeasureLeadChord(drawObject);
                CloseShapeTool? originalSideCloseShape2 = bevelLeadPoint.OriginalSideCloseShape;
                double num4 = LineHelper.LineAngle(curve.CurveParam.CenterPoint, bevelLeadPoint.LoPointOnShape);
                IDrawObject originalSideObject2 = bevelLeadPoint.GetOriginalSideObject(curve);
                double num5 = -1.0;
                if (originalSideObject2 == curve)
                {
                    num5 = BevelShapeHelper.GetBevelOffset(originalSideObject2, bevelLeadPoint.Type);
                }
                if (originalSideObject2.ObjectType == CommonEnums.EShape.Curve)
                {
                    if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape2, (CurveTool)originalSideObject2, num5))
                    {
                        num4 = LineHelper.LineAngle(bevelLeadPoint.LoPointOnShape, curve.CurveParam.CenterPoint);
                    }
                }
                else if (originalSideObject2.ObjectType == CommonEnums.EShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape2, originalSideObject2 as ArcTool, num5))
                {
                    num4 = LineHelper.LineAngle(bevelLeadPoint.LoPointOnShape, curve.CurveParam.CenterPoint);
                }
                double num6 = num4 + 180.0 - 45.0;
                bevelLeadPoint.LeadOutPoint = CircleHelper.PointOnCircle(bevelLeadPoint.LoPointOnShape, leadOutLength, num6, bool0: true);
                bevelLeadPoint.LeadOutLength = leadOutLength;
                bevelLeadPoint.LeadOutAngle = LineHelper.LineAngle(bevelLeadPoint.LoPointOnShape, bevelLeadPoint.LeadOutPoint);
                return true;
            }
            if (flag9)
            {
                bevelLeadPoint.IsLeadInAsArcSelected = true;
                double num7 = LeadConversionHelper.MeasureLeadChord(drawObject);
                double leadInRadius = num7 * 5.0 / 6.28;
                double num9 = LineHelper.LineAngle(curve.CurveParam.CenterPoint, bevelLeadPoint.LiPointOnShape);
                CloseShapeTool? originalSideCloseShape3 = bevelLeadPoint.OriginalSideCloseShape;
                IDrawObject originalSideObject3 = bevelLeadPoint.GetOriginalSideObject(curve);
                double num10 = -1.0;
                if (originalSideObject3 == curve)
                {
                    num10 = BevelShapeHelper.GetBevelOffset(originalSideObject3, bevelLeadPoint.Type);
                }
                if (originalSideObject3.ObjectType == CommonEnums.EShape.Curve)
                {
                    if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape3, (CurveTool)originalSideObject3, num10))
                    {
                        num9 = LineHelper.LineAngle(bevelLeadPoint.LiPointOnShape, curve.CurveParam.CenterPoint);
                    }
                }
                else if (originalSideObject3.ObjectType == CommonEnums.EShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape3, originalSideObject3 as ArcTool, num10))
                {
                    num9 = LineHelper.LineAngle(bevelLeadPoint.LiPointOnShape, curve.CurveParam.CenterPoint);
                }
                double num11 = num7 / (Math.PI * 2.0 * leadInRadius) * 360.0;
                UnitPoint unitPoint = HitUtil.LineEndpoint(bevelLeadPoint.LiPointOnShape, ConversionHelper.DegressToRadians(num9 + 180.0), leadInRadius, bool0: false);
                double leadInAngle = num9 - num11;
                bevelLeadPoint.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadInRadius, leadInAngle, bool0: true);
                bevelLeadPoint.LeadInArcCenterPoint = unitPoint;
                bevelLeadPoint.LeadInLength = num7;
                bevelLeadPoint.LeadInRadius = leadInRadius;
                bevelLeadPoint.LeadInAngle = leadInAngle;
                UpdatePiercingHole(bevelLeadPoint, configuration);
                return true;
            }
            bevelLeadPoint.IsLeadOutAsArcSelected = true;
            double num12 = LeadConversionHelper.MeasureLeadChord(drawObject);
            double leadOutRadius = num12 * 5.0 / 6.28;
            double num14 = LineHelper.LineAngle(curve.CurveParam.CenterPoint, bevelLeadPoint.LoPointOnShape);
            CloseShapeTool? originalSideCloseShape4 = bevelLeadPoint.OriginalSideCloseShape;
            IDrawObject originalSideObject4 = bevelLeadPoint.GetOriginalSideObject(curve);
            double num15 = -1.0;
            if (originalSideObject4 == curve)
            {
                num15 = BevelShapeHelper.GetBevelOffset(originalSideObject4, bevelLeadPoint.Type);
            }
            if (originalSideObject4.ObjectType == CommonEnums.EShape.Curve)
            {
                if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape4, (CurveTool)originalSideObject4, num15))
                {
                    num14 = LineHelper.LineAngle(bevelLeadPoint.LoPointOnShape, curve.CurveParam.CenterPoint);
                }
            }
            else if (originalSideObject4.ObjectType == CommonEnums.EShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape4, originalSideObject4 as ArcTool, num15))
            {
                num14 = LineHelper.LineAngle(bevelLeadPoint.LoPointOnShape, curve.CurveParam.CenterPoint);
            }
            double num16 = num12 / (Math.PI * 2.0 * leadOutRadius) * 360.0;
            UnitPoint leadOutArcCenterPoint = HitUtil.LineEndpoint(bevelLeadPoint.LoPointOnShape, ConversionHelper.DegressToRadians(num14 + 180.0), leadOutRadius, bool0: false);
            double leadOutAngle = num14 + num16;
            bevelLeadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadOutArcCenterPoint, leadOutRadius, leadOutAngle, bool0: true);
            bevelLeadPoint.LeadOutArcCenterPoint = leadOutArcCenterPoint;
            bevelLeadPoint.LeadOutLength = num12;
            bevelLeadPoint.LeadOutRadius = leadOutRadius;
            bevelLeadPoint.LeadOutAngle = leadOutAngle;
            return true;
        }

        private static bool ConvertOuterLastCutLead(LastCutEdgeLeadPoint? lastCutEdgeLeadPoint, IDrawObject? firstDrawObject, IDrawObject? secondDrawObject, bool flag9)
        {
            if (lastCutEdgeLeadPoint == null)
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
            switch (secondDrawObject)
            {
                default:
                    return false;
                case CurveTool curve when curve.ObjectType == CommonEnums.EShape.Curve:
                    if (lastCutEdgeLeadPoint.Type == BevelCuttingType.Side)
                    {
                        return ConvertOuterLastCutSideLeadOnCurve(lastCutEdgeLeadPoint, firstDrawObject, curve, configuration, flag9);
                    }
                    return ConvertOuterLastCutLeadOnCurve(lastCutEdgeLeadPoint, firstDrawObject, curve, configuration, flag9);
                case { ObjectType: CommonEnums.EShape.Line }:
                    return ConvertOuterLastCutLeadOnLine(lastCutEdgeLeadPoint, firstDrawObject, (LineTool)secondDrawObject, configuration, flag9);
            }
        }

        private static bool ConvertOuterLastCutLeadOnLine(LastCutEdgeLeadPoint lastCutEdgeLeadPoint, IDrawObject drawObject, LineTool line, Configuration configuration, bool flag9)
        {
            double num = LeadFormulas.GetCuttingOffset(configuration, isOuterLead: true);
            if (drawObject.ObjectType != CommonEnums.EShape.Line)
            {
                if (flag9)
                {
                    lastCutEdgeLeadPoint.IsLeadInAsArcSelected = false;
                    double num2 = LineHelper.LineAngle(line.LineParam.StartPoint, line.LineParam.EndPoint);
                    double leadInLength = LeadConversionHelper.MeasureLeadChord(drawObject);
                    double num3 = num2 + 180.0;
                    lastCutEdgeLeadPoint.LeadInPoint = CircleHelper.PointOnCircle(lastCutEdgeLeadPoint.LiPointOnShape, leadInLength, num3, bool0: true);
                    lastCutEdgeLeadPoint.LeadInLength = leadInLength;
                    lastCutEdgeLeadPoint.LeadInAngle = LineHelper.LineAngle(lastCutEdgeLeadPoint.LeadInPoint, lastCutEdgeLeadPoint.LiPointOnShape);
                    UpdatePiercingHole(lastCutEdgeLeadPoint, configuration);
                    return true;
                }
                lastCutEdgeLeadPoint.IsLeadOutAsArcSelected = false;
                double num4 = LineHelper.LineAngle(line.LineParam.StartPoint, line.LineParam.EndPoint);
                double leadOutLength = LeadConversionHelper.MeasureLeadChord(drawObject);
                double num5 = num4;
                lastCutEdgeLeadPoint.LeadOutPoint = CircleHelper.PointOnCircle(lastCutEdgeLeadPoint.LoPointOnShape, leadOutLength, num5, bool0: true);
                lastCutEdgeLeadPoint.LeadOutLength = leadOutLength;
                lastCutEdgeLeadPoint.LeadOutAngle = LineHelper.LineAngle(lastCutEdgeLeadPoint.LoPointOnShape, lastCutEdgeLeadPoint.LeadOutPoint);
                return true;
            }
            if (flag9)
            {
                lastCutEdgeLeadPoint.IsLeadInAsArcSelected = true;
                double num6 = LineHelper.LineAngle(line.LineParam.StartPoint, line.LineParam.EndPoint);
                double num7 = LeadConversionHelper.MeasureLeadChord(drawObject);
                double leadInRadius = 3.0 * num;
                double num9 = 6.28 * leadInRadius;
                if (num7 > num9)
                {
                    double extraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(line, lastCutEdgeLeadPoint.Type);
                    num7 = (2.0 * num) + extraOffsetDistance;
                }
                double num10 = num7 / (Math.PI * 2.0 * leadInRadius) * 360.0;
                UnitPoint unitPoint = HitUtil.LineEndpoint(lastCutEdgeLeadPoint.LiPointOnShape, ConversionHelper.DegressToRadians(num6 + 90.0), leadInRadius, bool0: false);
                double leadInAngle = LineHelper.LineAngle(unitPoint, lastCutEdgeLeadPoint.LiPointOnShape) - num10;
                lastCutEdgeLeadPoint.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadInRadius, leadInAngle, bool0: true);
                lastCutEdgeLeadPoint.LeadInArcCenterPoint = unitPoint;
                lastCutEdgeLeadPoint.LeadInLength = num7;
                lastCutEdgeLeadPoint.LeadInRadius = leadInRadius;
                lastCutEdgeLeadPoint.LeadInAngle = leadInAngle;
                UpdatePiercingHole(lastCutEdgeLeadPoint, configuration);
                return true;
            }
            lastCutEdgeLeadPoint.IsLeadOutAsArcSelected = true;
            double num11 = LineHelper.LineAngle(line.LineParam.StartPoint, line.LineParam.EndPoint);
            double num12 = LeadConversionHelper.MeasureLeadChord(drawObject);
            double leadOutRadius = 3.0 * num;
            double num14 = 6.28 * leadOutRadius;
            if (num12 > num14)
            {
                double extraOffsetDistance2 = LeadStrategyHelper.GetExtraOffsetDistance(line, lastCutEdgeLeadPoint.Type);
                num12 = num + extraOffsetDistance2;
            }
            double num15 = num12 / (Math.PI * 2.0 * leadOutRadius) * 360.0;
            UnitPoint leadOutArcCenterPoint = HitUtil.LineEndpoint(lastCutEdgeLeadPoint.LoPointOnShape, ConversionHelper.DegressToRadians(num11 + 90.0), leadOutRadius, bool0: false);
            double leadOutAngle = LineHelper.LineAngle(leadOutArcCenterPoint, lastCutEdgeLeadPoint.LoPointOnShape) + num15;
            lastCutEdgeLeadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadOutArcCenterPoint, leadOutRadius, leadOutAngle, bool0: true);
            lastCutEdgeLeadPoint.LeadOutArcCenterPoint = leadOutArcCenterPoint;
            lastCutEdgeLeadPoint.LeadOutLength = num12;
            lastCutEdgeLeadPoint.LeadOutRadius = leadOutRadius;
            lastCutEdgeLeadPoint.LeadOutAngle = leadOutAngle;
            return true;
        }

        private static bool ConvertOuterLastCutSideLeadOnCurve(LastCutEdgeLeadPoint lastCutEdgeLeadPoint, IDrawObject drawObject, CurveTool curve, Configuration configuration, bool flag9)
        {
            double num = LeadFormulas.GetCuttingOffset(configuration, isOuterLead: true);
            bool flag = true;
            if (drawObject.ObjectType is CommonEnums.EShape.Arc or CommonEnums.EShape.Curve)
            {
                flag = false;
            }
            if (flag)
            {
                if (flag9)
                {
                    lastCutEdgeLeadPoint.IsLeadInAsArcSelected = true;
                    _ = LeadStrategyHelper.GetExtraOffsetDistance(curve, lastCutEdgeLeadPoint.Type);
                    double num2 = LeadConversionHelper.MeasureLeadChord(drawObject);
                    double leadInRadius = num2 * 5.0 / 6.28;
                    double num4 = LineHelper.LineAngle(curve.CurveParam.CenterPoint, lastCutEdgeLeadPoint.LiPointOnShape);
                    CloseShapeTool? originalSideCloseShape = lastCutEdgeLeadPoint.OriginalSideCloseShape;
                    IDrawObject originalSideObject = lastCutEdgeLeadPoint.GetOriginalSideObject(curve);
                    if (originalSideObject.ObjectType == CommonEnums.EShape.Curve)
                    {
                        if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape, (CurveTool)originalSideObject))
                        {
                            num4 = LineHelper.LineAngle(lastCutEdgeLeadPoint.LiPointOnShape, curve.CurveParam.CenterPoint);
                        }
                    }
                    else if (originalSideObject.ObjectType == CommonEnums.EShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape, originalSideObject as ArcTool))
                    {
                        num4 = LineHelper.LineAngle(lastCutEdgeLeadPoint.LiPointOnShape, curve.CurveParam.CenterPoint);
                    }
                    double num5 = num2 / (Math.PI * 2.0 * leadInRadius) * 360.0;
                    UnitPoint unitPoint = HitUtil.LineEndpoint(lastCutEdgeLeadPoint.LiPointOnShape, ConversionHelper.DegressToRadians(num4), leadInRadius, bool0: false);
                    double leadInAngle = num4 - num5 + 180.0;
                    lastCutEdgeLeadPoint.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadInRadius, leadInAngle, bool0: true);
                    lastCutEdgeLeadPoint.LeadInArcCenterPoint = unitPoint;
                    lastCutEdgeLeadPoint.LeadInLength = num2;
                    lastCutEdgeLeadPoint.LeadInRadius = leadInRadius;
                    lastCutEdgeLeadPoint.LeadInAngle = leadInAngle;
                    UpdatePiercingHole(lastCutEdgeLeadPoint, configuration);
                    return true;
                }
                lastCutEdgeLeadPoint.IsLeadOutAsArcSelected = true;
                double num6 = LeadConversionHelper.MeasureLeadChord(drawObject);
                double leadOutRadius = 3.0 * num;
                double num8 = 6.28 * leadOutRadius;
                if (num6 > num8)
                {
                    double extraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(curve, lastCutEdgeLeadPoint.Type);
                    num6 = (1.5 * num) + extraOffsetDistance;
                }
                double num9 = LineHelper.LineAngle(curve.CurveParam.CenterPoint, lastCutEdgeLeadPoint.LoPointOnShape);
                CloseShapeTool? originalSideCloseShape2 = lastCutEdgeLeadPoint.OriginalSideCloseShape;
                IDrawObject originalSideObject2 = lastCutEdgeLeadPoint.GetOriginalSideObject(curve);
                if (originalSideObject2.ObjectType == CommonEnums.EShape.Curve)
                {
                    if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape2, (CurveTool)originalSideObject2))
                    {
                        num9 = LineHelper.LineAngle(lastCutEdgeLeadPoint.LoPointOnShape, curve.CurveParam.CenterPoint);
                    }
                }
                else if (originalSideObject2.ObjectType == CommonEnums.EShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape2, originalSideObject2 as ArcTool))
                {
                    num9 = LineHelper.LineAngle(lastCutEdgeLeadPoint.LoPointOnShape, curve.CurveParam.CenterPoint);
                }
                double num10 = num6 / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                UnitPoint leadOutArcCenterPoint = HitUtil.LineEndpoint(lastCutEdgeLeadPoint.LoPointOnShape, ConversionHelper.DegressToRadians(num9), leadOutRadius, bool0: false);
                double leadOutAngle = num9 + num10 + 180.0;
                lastCutEdgeLeadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadOutArcCenterPoint, leadOutRadius, leadOutAngle, bool0: true);
                lastCutEdgeLeadPoint.LeadOutArcCenterPoint = leadOutArcCenterPoint;
                lastCutEdgeLeadPoint.LeadOutLength = num6;
                lastCutEdgeLeadPoint.LeadOutRadius = leadOutRadius;
                lastCutEdgeLeadPoint.LeadOutAngle = leadOutAngle;
                return true;
            }
            if (flag9)
            {
                lastCutEdgeLeadPoint.IsLeadInAsArcSelected = false;
                double leadInLength = LeadConversionHelper.MeasureLeadChord(drawObject);
                double num11 = LineHelper.LineAngle(lastCutEdgeLeadPoint.LiPointOnShape, lastCutEdgeLeadPoint.LeadInPoint);
                double num12 = num11;
                lastCutEdgeLeadPoint.LeadInPoint = CircleHelper.PointOnCircle(lastCutEdgeLeadPoint.LiPointOnShape, leadInLength, num12, bool0: true);
                lastCutEdgeLeadPoint.LeadInLength = leadInLength;
                lastCutEdgeLeadPoint.LeadInAngle = LineHelper.LineAngle(lastCutEdgeLeadPoint.LeadInPoint, lastCutEdgeLeadPoint.LiloPointOnShape);
                UpdatePiercingHole(lastCutEdgeLeadPoint, configuration);
                return true;
            }
            lastCutEdgeLeadPoint.IsLeadOutAsArcSelected = false;
            double leadOutLength = LeadConversionHelper.MeasureLeadChord(drawObject);
            double num13 = LineHelper.LineAngle(lastCutEdgeLeadPoint.LoPointOnShape, lastCutEdgeLeadPoint.LeadOutPoint);
            double num14 = num13;
            lastCutEdgeLeadPoint.LeadOutPoint = CircleHelper.PointOnCircle(lastCutEdgeLeadPoint.LoPointOnShape, leadOutLength, num14, bool0: true);
            lastCutEdgeLeadPoint.LeadOutLength = leadOutLength;
            lastCutEdgeLeadPoint.LeadOutAngle = LineHelper.LineAngle(lastCutEdgeLeadPoint.LeadOutPoint, lastCutEdgeLeadPoint.LiloPointOnShape);
            return true;
        }

        private static bool ConvertOuterLastCutLeadOnCurve(LastCutEdgeLeadPoint lastCutEdgeLeadPoint, IDrawObject drawObject, CurveTool curve, Configuration configuration, bool flag9)
        {
            double num = LeadFormulas.GetCuttingOffset(configuration, isOuterLead: true);
            bool flag = true;
            if (drawObject.ObjectType == CommonEnums.EShape.Line)
            {
                flag = false;
            }
            if (flag)
            {
                if (flag9)
                {
                    lastCutEdgeLeadPoint.IsLeadInAsArcSelected = false;
                    double leadInLength = LeadConversionHelper.MeasureLeadChord(drawObject);
                    double num2 = LineHelper.LineAngle(curve.CurveParam.CenterPoint, lastCutEdgeLeadPoint.LiPointOnShape);
                    IDrawObject originalSideObject = lastCutEdgeLeadPoint.GetOriginalSideObject(curve);
                    CloseShapeTool? originalSideCloseShape = lastCutEdgeLeadPoint.OriginalSideCloseShape;
                    if (originalSideObject.ObjectType == CommonEnums.EShape.Curve)
                    {
                        if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape, (CurveTool)originalSideObject))
                        {
                            num2 = LineHelper.LineAngle(lastCutEdgeLeadPoint.LiPointOnShape, curve.CurveParam.CenterPoint);
                        }
                    }
                    else if (originalSideObject.ObjectType == CommonEnums.EShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape, originalSideObject as ArcTool))
                    {
                        num2 = LineHelper.LineAngle(lastCutEdgeLeadPoint.LiPointOnShape, curve.CurveParam.CenterPoint);
                    }
                    double num3 = num2;
                    lastCutEdgeLeadPoint.LeadInPoint = CircleHelper.PointOnCircle(lastCutEdgeLeadPoint.LiPointOnShape, leadInLength, num3, bool0: true);
                    lastCutEdgeLeadPoint.LeadInLength = leadInLength;
                    lastCutEdgeLeadPoint.LeadInAngle = LineHelper.LineAngle(lastCutEdgeLeadPoint.LeadInPoint, lastCutEdgeLeadPoint.LiPointOnShape);
                    UpdatePiercingHole(lastCutEdgeLeadPoint, configuration);
                    return true;
                }
                lastCutEdgeLeadPoint.IsLeadOutAsArcSelected = false;
                double leadOutLength = LeadConversionHelper.MeasureLeadChord(drawObject);
                CloseShapeTool? originalSideCloseShape2 = lastCutEdgeLeadPoint.OriginalSideCloseShape;
                double num4 = LineHelper.LineAngle(curve.CurveParam.CenterPoint, lastCutEdgeLeadPoint.LoPointOnShape);
                IDrawObject originalSideObject2 = lastCutEdgeLeadPoint.GetOriginalSideObject(curve);
                if (originalSideObject2.ObjectType == CommonEnums.EShape.Curve)
                {
                    if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape2, (CurveTool)originalSideObject2))
                    {
                        num4 = LineHelper.LineAngle(lastCutEdgeLeadPoint.LoPointOnShape, curve.CurveParam.CenterPoint);
                    }
                }
                else if (originalSideObject2.ObjectType == CommonEnums.EShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape2, originalSideObject2 as ArcTool))
                {
                    num4 = LineHelper.LineAngle(lastCutEdgeLeadPoint.LoPointOnShape, curve.CurveParam.CenterPoint);
                }
                double num5 = num4 - 45.0;
                lastCutEdgeLeadPoint.LeadOutPoint = CircleHelper.PointOnCircle(lastCutEdgeLeadPoint.LoPointOnShape, leadOutLength, num5, bool0: true);
                lastCutEdgeLeadPoint.LeadOutLength = leadOutLength;
                lastCutEdgeLeadPoint.LeadOutAngle = LineHelper.LineAngle(lastCutEdgeLeadPoint.LoPointOnShape, lastCutEdgeLeadPoint.LeadOutPoint);
                return true;
            }
            if (flag9)
            {
                lastCutEdgeLeadPoint.IsLeadInAsArcSelected = true;
                _ = LeadStrategyHelper.GetExtraOffsetDistance(curve, lastCutEdgeLeadPoint.Type);
                double num6 = LeadConversionHelper.MeasureLeadChord(drawObject);
                double leadInRadius = num6 * 5.0 / 6.28;
                double num8 = LineHelper.LineAngle(curve.CurveParam.CenterPoint, lastCutEdgeLeadPoint.LiPointOnShape);
                CloseShapeTool? originalSideCloseShape3 = lastCutEdgeLeadPoint.OriginalSideCloseShape;
                IDrawObject originalSideObject3 = lastCutEdgeLeadPoint.GetOriginalSideObject(curve);
                if (originalSideObject3.ObjectType == CommonEnums.EShape.Curve)
                {
                    if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape3, (CurveTool)originalSideObject3))
                    {
                        num8 = LineHelper.LineAngle(lastCutEdgeLeadPoint.LiPointOnShape, curve.CurveParam.CenterPoint);
                    }
                }
                else if (originalSideObject3.ObjectType == CommonEnums.EShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape3, originalSideObject3 as ArcTool))
                {
                    num8 = LineHelper.LineAngle(lastCutEdgeLeadPoint.LiPointOnShape, curve.CurveParam.CenterPoint);
                }
                double num9 = num6 / (Math.PI * 2.0 * leadInRadius) * 360.0;
                UnitPoint unitPoint = HitUtil.LineEndpoint(lastCutEdgeLeadPoint.LiPointOnShape, ConversionHelper.DegressToRadians(num8), leadInRadius, bool0: false);
                double leadInAngle = num8 - num9 + 180.0;
                lastCutEdgeLeadPoint.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadInRadius, leadInAngle, bool0: true);
                lastCutEdgeLeadPoint.LeadInArcCenterPoint = unitPoint;
                lastCutEdgeLeadPoint.LeadInLength = num6;
                lastCutEdgeLeadPoint.LeadInRadius = leadInRadius;
                lastCutEdgeLeadPoint.LeadInAngle = leadInAngle;
                UpdatePiercingHole(lastCutEdgeLeadPoint, configuration);
                return true;
            }
            lastCutEdgeLeadPoint.IsLeadOutAsArcSelected = true;
            double num10 = LeadConversionHelper.MeasureLeadChord(drawObject);
            double leadOutRadius = 3.0 * num;
            double num12 = 6.28 * leadOutRadius;
            if (num10 > num12)
            {
                double extraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(curve, lastCutEdgeLeadPoint.Type);
                num10 = (1.5 * num) + extraOffsetDistance;
            }
            double num13 = LineHelper.LineAngle(curve.CurveParam.CenterPoint, lastCutEdgeLeadPoint.LoPointOnShape);
            CloseShapeTool? originalSideCloseShape4 = lastCutEdgeLeadPoint.OriginalSideCloseShape;
            IDrawObject originalSideObject4 = lastCutEdgeLeadPoint.GetOriginalSideObject(curve);
            if (originalSideObject4.ObjectType == CommonEnums.EShape.Curve)
            {
                if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape4, (CurveTool)originalSideObject4))
                {
                    num13 = LineHelper.LineAngle(lastCutEdgeLeadPoint.LoPointOnShape, curve.CurveParam.CenterPoint);
                }
            }
            else if (originalSideObject4.ObjectType == CommonEnums.EShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape4, originalSideObject4 as ArcTool))
            {
                num13 = LineHelper.LineAngle(lastCutEdgeLeadPoint.LoPointOnShape, curve.CurveParam.CenterPoint);
            }
            double num14 = num10 / (Math.PI * 2.0 * leadOutRadius) * 360.0;
            UnitPoint leadOutArcCenterPoint = HitUtil.LineEndpoint(lastCutEdgeLeadPoint.LoPointOnShape, ConversionHelper.DegressToRadians(num13), leadOutRadius, bool0: false);
            double leadOutAngle = num13 + num14 + 180.0;
            lastCutEdgeLeadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadOutArcCenterPoint, leadOutRadius, leadOutAngle, bool0: true);
            lastCutEdgeLeadPoint.LeadOutArcCenterPoint = leadOutArcCenterPoint;
            lastCutEdgeLeadPoint.LeadOutLength = num10;
            lastCutEdgeLeadPoint.LeadOutRadius = leadOutRadius;
            lastCutEdgeLeadPoint.LeadOutAngle = leadOutAngle;
            return true;
        }

        private static bool ConvertInnerLastCutLead(LastCutEdgeLeadPoint lastCutEdgeLeadPoint, IDrawObject firstDrawObject, IDrawObject secondDrawObject, bool flag9)
        {
            if (lastCutEdgeLeadPoint != null && firstDrawObject != null && secondDrawObject != null)
            {
                Configuration configuration = Configuration.GetConfiguration();
                return secondDrawObject.ObjectType switch
                {
                    CommonEnums.EShape.Curve => ConvertInnerLastCutLeadOnCurve(lastCutEdgeLeadPoint, firstDrawObject, (CurveTool)secondDrawObject, configuration, flag9),
                    CommonEnums.EShape.Line => ConvertInnerLastCutLeadOnLine(lastCutEdgeLeadPoint, firstDrawObject, (LineTool)secondDrawObject, configuration, flag9),
                    CommonEnums.EShape.Circle
                        or CommonEnums.EShape.Arc
                        or CommonEnums.EShape.Rectangle
                        or CommonEnums.EShape.Ellipse
                        or CommonEnums.EShape.PolyLine
                        or CommonEnums.EShape.Polygon
                        or CommonEnums.EShape.Text
                        or CommonEnums.EShape.ClosedShape
                        or CommonEnums.EShape.LeadInLeadOut
                        or CommonEnums.EShape.CAMShape
                        or CommonEnums.EShape.CuttingTool
                        or CommonEnums.EShape.Arc2
                        or CommonEnums.EShape.Arc3
                        or CommonEnums.EShape.BezierCurve
                        or CommonEnums.EShape.PolyBezierCurve
                        or CommonEnums.EShape.Remnant
                        or CommonEnums.EShape.Dimension
                        or CommonEnums.EShape.Insert
                        or CommonEnums.EShape.Spline
                        or CommonEnums.EShape.MText
                        or CommonEnums.EShape.RectangleUsingHeightWidth
                        or CommonEnums.EShape.RectangleUsingStartPointEndPoint
                        or CommonEnums.EShape.LineUsingInputDialog
                        or CommonEnums.EShape.CircleUsingInputDialog
                        or CommonEnums.EShape.PolygonUsingInputDialog
                        or CommonEnums.EShape.EllipseUsingInputDialog
                        or CommonEnums.EShape.ErrorTool
                        or CommonEnums.EShape.Point
                        or CommonEnums.EShape.Oval
                        or CommonEnums.EShape.RadiusSlot
                        or CommonEnums.EShape.CommonCutGuide
                        or CommonEnums.EShape.CommonCutLeadGuide
                        or CommonEnums.EShape.CommonCutLeadDirectionGuide
                        or CommonEnums.EShape.JoinTool
                        or CommonEnums.EShape.Square
                        or CommonEnums.EShape.EquilateralTriangle
                        or CommonEnums.EShape.Triangle
                        or CommonEnums.EShape.IrregularShape
                        or CommonEnums.EShape.Image
                        or CommonEnums.EShape.TextMark => false,
                    _ => false,
                };
            }
            return false;
        }

        private static bool ConvertInnerLastCutLeadOnLine(LastCutEdgeLeadPoint lastCutEdgeLeadPoint, IDrawObject drawObject, LineTool line, Configuration configuration, bool flag9)
        {
            double num = LeadFormulas.GetCuttingOffset(configuration, isOuterLead: false);
            bool flag = true;
            if (drawObject.ObjectType is CommonEnums.EShape.Arc or CommonEnums.EShape.Curve)
            {
                flag = false;
            }
            if (flag)
            {
                if (flag9)
                {
                    lastCutEdgeLeadPoint.IsLeadInAsArcSelected = true;
                    double extraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(line, lastCutEdgeLeadPoint.Type);
                    double offsetBy = 3.0 * num;
                    double leadInLength = (offsetBy * 2.0 * 3.14 / 5.0) + extraOffsetDistance;
                    double shapeAngle = ShapeHelper.GetShapeAngle(line);
                    double num4 = leadInLength / (Math.PI * 2.0 * offsetBy) * 360.0;
                    UnitPoint unitPoint = HitUtil.LineEndpoint(lastCutEdgeLeadPoint.LiPointOnShape, ConversionHelper.DegressToRadians(shapeAngle + 90.0), offsetBy, bool0: false);
                    double num5 = LineHelper.LineAngle(unitPoint, lastCutEdgeLeadPoint.LiPointOnShape);
                    double leadInAngle = num5 - num4;
                    lastCutEdgeLeadPoint.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, offsetBy, leadInAngle, bool0: true);
                    lastCutEdgeLeadPoint.LeadInArcCenterPoint = unitPoint;
                    lastCutEdgeLeadPoint.LeadInLength = leadInLength;
                    lastCutEdgeLeadPoint.LeadInRadius = offsetBy;
                    lastCutEdgeLeadPoint.LeadInAngle = leadInAngle;
                    UpdatePiercingHole(lastCutEdgeLeadPoint, configuration);
                    return true;
                }
                return false;
            }
            if (flag9)
            {
                lastCutEdgeLeadPoint.IsLeadInAsArcSelected = false;
                double num6 = LineHelper.LineAngle(line.LineParam.StartPoint, line.LineParam.EndPoint);
                double num7 = LeadConversionHelper.MeasureLeadChord(drawObject);
                double num8 = num7 * 5.0 / 6.28;
                double num9 = num7 / (Math.PI * 2.0 * num8) * 360.0;
                UnitPoint leadInArcCenterPoint = HitUtil.LineEndpoint(lastCutEdgeLeadPoint.LiPointOnShape, ConversionHelper.DegressToRadians(num6 + 90.0), num8, bool0: false);
                _ = LineHelper.LineAngle(leadInArcCenterPoint, lastCutEdgeLeadPoint.LiPointOnShape) - num9;
                double num10 = num6 + 90.0;
                lastCutEdgeLeadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadInArcCenterPoint, num8, num10, bool0: true);
                lastCutEdgeLeadPoint.LeadInArcCenterPoint = leadInArcCenterPoint;
                lastCutEdgeLeadPoint.LeadInLength = num7;
                lastCutEdgeLeadPoint.LeadInRadius = num8;
                lastCutEdgeLeadPoint.LeadInAngle = num10;
                UpdatePiercingHole(lastCutEdgeLeadPoint, configuration);
                return true;
            }
            return false;
        }

        private static bool ConvertInnerLastCutLeadOnCurve(LastCutEdgeLeadPoint lastCutEdgeLeadPoint, IDrawObject drawObject, CurveTool curve, Configuration configuration, bool flag9)
        {
            double num = LeadFormulas.GetCuttingOffset(configuration, isOuterLead: false);
            bool flag = true;
            if (drawObject.ObjectType is CommonEnums.EShape.Arc or CommonEnums.EShape.Curve)
            {
                flag = false;
            }
            if (flag)
            {
                if (flag9)
                {
                    lastCutEdgeLeadPoint.IsLeadInAsArcSelected = true;
                    double extraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(curve, lastCutEdgeLeadPoint.Type);
                    double leadInRadius = 3.0 * num;
                    double num3 = (leadInRadius * 2.0 * 3.14 / 5.0) + extraOffsetDistance;
                    double lineAngle = LineHelper.LineAngle(curve.CurveParam.CenterPoint, lastCutEdgeLeadPoint.LiPointOnShape);
                    lineAngle += 180.0;
                    CloseShapeTool? originalSideCloseShape = lastCutEdgeLeadPoint.OriginalSideCloseShape;
                    IDrawObject originalSideObject = lastCutEdgeLeadPoint.GetOriginalSideObject(curve);
                    if (originalSideObject.ObjectType == CommonEnums.EShape.Curve)
                    {
                        if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape, (CurveTool)originalSideObject))
                        {
                            lineAngle = LineHelper.LineAngle(lastCutEdgeLeadPoint.LiPointOnShape, curve.CurveParam.CenterPoint);
                        }
                    }
                    else if (originalSideObject.ObjectType == CommonEnums.EShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape, originalSideObject as ArcTool))
                    {
                        lineAngle = LineHelper.LineAngle(lastCutEdgeLeadPoint.LiPointOnShape, curve.CurveParam.CenterPoint);
                    }
                    double num5 = num3 / (Math.PI * 2.0 * leadInRadius) * 360.0;
                    UnitPoint unitPoint = HitUtil.LineEndpoint(lastCutEdgeLeadPoint.LiPointOnShape, ConversionHelper.DegressToRadians(lineAngle), leadInRadius, bool0: false);
                    double leadInAngle = lineAngle - num5 + 180.0;
                    lastCutEdgeLeadPoint.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadInRadius, leadInAngle, bool0: true);
                    lastCutEdgeLeadPoint.LeadInArcCenterPoint = unitPoint;
                    lastCutEdgeLeadPoint.LeadInLength = num3;
                    lastCutEdgeLeadPoint.LeadInRadius = leadInRadius;
                    lastCutEdgeLeadPoint.LeadInAngle = leadInAngle;
                    UpdatePiercingHole(lastCutEdgeLeadPoint, configuration);
                    return true;
                }
                return false;
            }
            if (flag9)
            {
                LineTool lineSegmentFragmentFromCurve = ShapeHelper.GetLineSegmentFragmentFromCurve(curve, bool0: true);
                lastCutEdgeLeadPoint.IsLeadInAsArcSelected = false;
                double leadInLength = LeadConversionHelper.MeasureLeadChord(drawObject);
                _ = LineHelper.LineAngle(lastCutEdgeLeadPoint.LiPointOnShape, lastCutEdgeLeadPoint.LeadInPoint);
                double num6 = lineSegmentFragmentFromCurve.LineParam.Angle + 90.0;
                lastCutEdgeLeadPoint.LeadInPoint = CircleHelper.PointOnCircle(lastCutEdgeLeadPoint.LiPointOnShape, leadInLength, num6, bool0: true);
                lastCutEdgeLeadPoint.LeadInLength = leadInLength;
                lastCutEdgeLeadPoint.LeadInAngle = LineHelper.LineAngle(lastCutEdgeLeadPoint.LeadInPoint, lastCutEdgeLeadPoint.LiloPointOnShape);
                UpdatePiercingHole(lastCutEdgeLeadPoint, configuration);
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

        private static double LimitArcRadiusForSmallHole(double leadInRadius, IDrawObject? drawObject)
        {
            if (drawObject == null)
            {
                return leadInRadius;
            }
            double num = LeadFormulas.GetRadius(drawObject);
            double num2 = num * 2.0;
            if (num2.LessOrEqualsInPrecision4(25.0 * CommonConstants.MMScan))
            {
                leadInRadius = num2 / 4.0;
            }
            return leadInRadius;
        }
    }
}
