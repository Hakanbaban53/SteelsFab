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

        public static bool ConvertBevelLead(BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint, BevelLeadPoint bevelLeadPoint, IDrawObject drawObject, bool isLeadIn)
        {
            ArgumentNullException.ThrowIfNull(bevelCloseShapeLeadPoint);
            if (bevelCloseShapeLeadPoint.OriginalDrawObject == null)
            {
                return false;
            }
            CloseShapeTool? originalSideCloseShape = bevelCloseShapeLeadPoint.OriginalSideCloseShape;
            if (originalSideCloseShape == null)
            {
                return false;
            }
            ArgumentNullException.ThrowIfNull(bevelLeadPoint);
            ArgumentNullException.ThrowIfNull(drawObject);
            return originalSideCloseShape.IsOuterShape
                ? ConvertOuterContourLead(originalSideCloseShape, bevelLeadPoint, drawObject, isLeadIn, bevelCloseShapeLeadPoint.Type)
                : ConvertInnerContourLead(originalSideCloseShape, bevelLeadPoint, drawObject, isLeadIn, bevelCloseShapeLeadPoint.Type);
        }

        public static bool ConvertLastCutLead(LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint, LastCutEdgeLeadPoint lastCutEdgeLeadPoint, IDrawObject drawObject, bool isLeadIn)
        {
            ArgumentNullException.ThrowIfNull(lastCutCloseShapeLeadPoint);
            if (lastCutCloseShapeLeadPoint.OriginalDrawObject == null)
            {
                return false;
            }
            CloseShapeTool? originalSideCloseShape = lastCutCloseShapeLeadPoint.OriginalSideCloseShape;
            if (originalSideCloseShape == null)
            {
                return false;
            }
            ArgumentNullException.ThrowIfNull(lastCutEdgeLeadPoint);
            IDrawObject secondDrawObject = lastCutEdgeLeadPoint.DrawObjects.First();
            if (!isLeadIn)
            {
                secondDrawObject = lastCutEdgeLeadPoint.DrawObjects.Last();
            }
            return originalSideCloseShape.IsOuterShape
                ? ConvertOuterLastCutLead(lastCutEdgeLeadPoint, drawObject, secondDrawObject, isLeadIn)
                : ConvertInnerLastCutLead(lastCutEdgeLeadPoint, drawObject, secondDrawObject, isLeadIn);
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
                            case CurveTool otherCurve when otherCurve.ObjectType == CommonEnums.EShape.Curve:
                                return ConvertOuterLeadBetweenCurves(closeShape, leadPoint, firstDrawObject, curve, otherCurve, configuration, isLeadIn);
                            case { ObjectType: CommonEnums.EShape.Line }:
                                return ConvertOuterLeadFromCurveToLine(closeShape, leadPoint, firstDrawObject, curve, (LineTool)thirdDrawObject, configuration, isLeadIn);
                            default:
                                break;
                        }
                        break;
                    case { ObjectType: CommonEnums.EShape.Line }:
                        switch (thirdDrawObject)
                        {
                            case CurveTool secondCurve when secondCurve.ObjectType == CommonEnums.EShape.Curve:
                                return ConvertOuterLeadFromLineToCurve(closeShape, leadPoint, firstDrawObject, (LineTool)secondDrawObject, secondCurve, configuration, isLeadIn);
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
                    leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadInLength, leadInAngleOpposite, isDegrees: true);
                    leadPoint.LeadInLength = leadInLength;
                    leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LeadInPoint, leadPoint.LiloPointOnShape);
                    UpdatePiercingHole(leadPoint, configuration);
                    return true;
                }
                leadPoint.IsLeadOutAsArcSelected = false;
                double leadOutLineAngle = LineHelper.LineAngle(secondLine.LineParam.StartPoint, secondLine.LineParam.EndPoint);
                double leadOutLength = LeadConversionHelper.MeasureLeadChord(drawObject);
                double leadOutDirection = leadOutLineAngle;
                leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength, leadOutDirection, isDegrees: true);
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
                UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(lineAngle + 90.0), leadInRadius, isRounded: false);
                double leadInAngle = LineHelper.LineAngle(unitPoint, leadPoint.LiloPointOnShape) - leadInSweep;
                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadInRadius, leadInAngle, isDegrees: true);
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
                double otherExtraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(secondLine, leadPoint.Type);
                leadOutChord = num + otherExtraOffsetDistance;
            }
            double leadOutSweep = leadOutChord / (Math.PI * 2.0 * leadOutRadius) * 360.0;
            UnitPoint leadOutArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(secondLineAngle + 90.0), leadOutRadius, isRounded: false);
            double leadOutAngle = LineHelper.LineAngle(leadOutArcCenterPoint, leadPoint.LiloPointOnShape) + leadOutSweep;
            leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadOutArcCenterPoint, leadOutRadius, leadOutAngle, isDegrees: true);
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
                    leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadInLength, oppositeAngle, isDegrees: true);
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
                    leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength, offsetRadialAngle, isDegrees: true);
                    leadPoint.LeadOutLength = leadOutLength;
                    leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, leadPoint.LeadOutPoint);
                }
                return true;
            }
            if (isLeadIn)
            {
                leadPoint.IsLeadInAsArcSelected = true;
                double inLineAngle = LineHelper.LineAngle(line.LineParam.StartPoint, line.LineParam.EndPoint);
                double leadInChord = LeadConversionHelper.MeasureLeadChord(drawObject);
                double leadInRadius = 3.0 * num;
                double leadInCircumference = 6.28 * leadInRadius;
                if (leadInChord > leadInCircumference)
                {
                    double extraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(line, leadPoint.Type);
                    leadInChord = (2.0 * num) + extraOffsetDistance;
                }
                double leadInSweep = leadInChord / (Math.PI * 2.0 * leadInRadius) * 360.0;
                UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(inLineAngle + 90.0), leadInRadius, isRounded: false);
                double leadInAngle = LineHelper.LineAngle(unitPoint, leadPoint.LiloPointOnShape) - leadInSweep;
                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadInRadius, leadInAngle, isDegrees: true);
                leadPoint.LeadInArcCenterPoint = unitPoint;
                leadPoint.LeadInLength = leadInChord;
                leadPoint.LeadInRadius = leadInRadius;
                leadPoint.LeadInAngle = leadInAngle;
                UpdatePiercingHole(leadPoint, configuration);
                return true;
            }
            leadPoint.IsLeadOutAsArcSelected = true;
            double outRadialAngle = LineHelper.LineAngle(curve.CurveParam.CenterPoint, leadPoint.LiloPointOnShape);
            if (!ArcHelper.IsCurveCenterPointInsideShape(closeShape, curve))
            {
                outRadialAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, curve.CurveParam.CenterPoint);
            }
            double leadOutChord = LeadConversionHelper.MeasureLeadChord(drawObject);
            double radius = curve.CurveParam.Radius;
            double leadOutCircumference = 6.28 * radius;
            if (leadOutChord > leadOutCircumference)
            {
                double otherExtraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(line, leadPoint.Type);
                leadOutChord = (1.5 * num) + otherExtraOffsetDistance;
            }
            double leadOutSweep = leadOutChord / (Math.PI * 2.0 * radius) * 360.0;
            UnitPoint leadOutArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(outRadialAngle), radius, isRounded: false);
            double leadOutAngle = outRadialAngle + leadOutSweep + 180.0;
            leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadOutArcCenterPoint, radius, leadOutAngle, isDegrees: true);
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
                    leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadInLength, leadInDirection, isDegrees: true);
                    leadPoint.LeadInLength = leadInLength;
                    leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LeadInPoint, leadPoint.LiloPointOnShape);
                    UpdatePiercingHole(leadPoint, configuration);
                    return true;
                }
                leadPoint.IsLeadOutAsArcSelected = false;
                double leadOutLength = LeadConversionHelper.MeasureLeadChord(drawObject);
                double lineAngle = LineHelper.LineAngle(line.LineParam.StartPoint, line.LineParam.EndPoint);
                leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength, lineAngle, isDegrees: true);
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
                double inRadialAngle = LineHelper.LineAngle(curve.CurveParam.CenterPoint, leadPoint.LiloPointOnShape);
                if (!ArcHelper.IsCurveCenterPointInsideShape(closeShape, curve))
                {
                    inRadialAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, curve.CurveParam.CenterPoint);
                }
                double leadInSweep = leadInChord / (Math.PI * 2.0 * radius) * 360.0;
                UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(inRadialAngle), radius, isRounded: false);
                double leadInAngle = inRadialAngle - leadInSweep + 180.0;
                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, radius, leadInAngle, isDegrees: true);
                leadPoint.LeadInArcCenterPoint = unitPoint;
                leadPoint.LeadInLength = leadInChord;
                leadPoint.LeadInRadius = radius;
                leadPoint.LeadInAngle = leadInAngle;
                UpdatePiercingHole(leadPoint, configuration);
                return true;
            }
            leadPoint.IsLeadOutAsArcSelected = true;
            double outLineAngle = LineHelper.LineAngle(line.LineParam.StartPoint, line.LineParam.EndPoint);
            double leadOutChord = LeadConversionHelper.MeasureLeadChord(drawObject);
            double leadOutRadius = 3.0 * num;
            double leadOutCircumference = 6.28 * leadOutRadius;
            if (leadOutChord > leadOutCircumference)
            {
                double otherExtraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(line, leadPoint.Type);
                leadOutChord = (1.5 * num) + otherExtraOffsetDistance;
            }
            double leadOutSweep = leadOutChord / (Math.PI * 2.0 * leadOutRadius) * 360.0;
            UnitPoint leadOutArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(outLineAngle + 90.0), leadOutRadius, isRounded: false);
            double leadOutAngle = LineHelper.LineAngle(leadOutArcCenterPoint, leadPoint.LiloPointOnShape) + leadOutSweep;
            leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadOutArcCenterPoint, leadOutRadius, leadOutAngle, isDegrees: true);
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
                    leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadInLength, leadInDirection, isDegrees: true);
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
                leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength, offsetRadialAngle, isDegrees: true);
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
                UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(radialAngle), leadInRadius, isRounded: false);
                double leadInAngle = radialAngle - leadInSweep + 180.0;
                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadInRadius, leadInAngle, isDegrees: true);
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
            UnitPoint leadOutArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(outRadialAngle), leadOutRadius, isRounded: false);
            double leadOutAngle = outRadialAngle + leadOutSweep + 180.0;
            leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadOutArcCenterPoint, leadOutRadius, leadOutAngle, isDegrees: true);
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
                            double otherLeadInLength = LeadConversionHelper.MeasureLeadChord(firstDrawObject);
                            double inRadialAngle = LineHelper.LineAngle(curveTool.CurveParam.CenterPoint, leadPoint.LiloPointOnShape);
                            double oppositeRadialAngle = inRadialAngle + 180.0;
                            leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, otherLeadInLength, oppositeRadialAngle, isDegrees: true);
                            leadPoint.LeadInLength = otherLeadInLength;
                            leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LeadInPoint, leadPoint.LiloPointOnShape);
                            UpdatePiercingHole(leadPoint, configuration);
                            return true;
                        }
                        leadPoint.IsLeadInAsArcSelected = true;
                        CurveTool drawObject = curve;
                        double leadInChord = LeadConversionHelper.MeasureLeadChord(firstDrawObject);
                        double leadInRadius = 3.0 * num;
                        leadInRadius = LimitArcRadiusForSmallHole(leadInRadius, drawObject);
                        double leadInCircumference = 6.28 * leadInRadius;
                        if (leadInChord > leadInCircumference)
                        {
                            double otherExtraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(secondDrawObject, leadPoint.Type);
                            leadInChord = (leadInRadius * 2.0 * 3.14 / 5.0) + otherExtraOffsetDistance;
                        }
                        double centerDirection = LineHelper.LineAngle(drawObject.CurveParam.CenterPoint, leadPoint.LiloPointOnShape);
                        if (!closeShape.IsPointInside(drawObject.CurveParam.CenterPoint))
                        {
                            centerDirection += 180.0;
                        }
                        leadPoint.LeadInRadius = leadInRadius;
                        leadPoint.LeadInLength = leadInChord;
                        bool isPlacementValid = true;
                        while (leadInChord != 0.0 && leadInRadius != 0.0)
                        {
                            double leadInSweep = leadInChord / (Math.PI * 2.0 * leadInRadius) * 360.0;
                            UnitPoint leadInArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(centerDirection + 180.0), leadInRadius, isRounded: false);
                            double leadInStartAngle = centerDirection - leadInSweep;
                            leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadInArcCenterPoint, leadInRadius, leadInStartAngle, isDegrees: true);
                            leadPoint.LeadInArcCenterPoint = leadInArcCenterPoint;
                            if (!closeShape.IsLeadPointValid(leadPoint.LeadInPoint, leadPoint.IsOuterLead) && isPlacementValid)
                            {
                                centerDirection += 180.0;
                                isPlacementValid = false;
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
                            double shiftedAngle = shapeAngle + value;
                            leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadInLength, shiftedAngle, isDegrees: true);
                            leadPoint.LeadInLength = leadInLength;
                            leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LeadInPoint, leadPoint.LiloPointOnShape);
                            UpdatePiercingHole(leadPoint, configuration);
                            return true;
                        }
                        leadPoint.IsLeadInAsArcSelected = true;
                        LineTool? lineTool = secondDrawObject as LineTool;
                        double leadChord = LeadConversionHelper.MeasureLeadChord(firstDrawObject);
                        double offsetBy = 3.0 * num;
                        double holeCircumference = 6.28 * offsetBy;
                        if (leadChord > holeCircumference)
                        {
                            double extraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(secondDrawObject, leadPoint.Type);
                            leadChord = (offsetBy * 2.0 * 3.14 / 5.0) + extraOffsetDistance;
                        }
                        double lineAngle = LineHelper.LineAngle((lineTool ?? throw new UnreachableException("lineTool has no value.")).LineParam.StartPoint, lineTool.LineParam.EndPoint);
                        double leadInSweepAngle = leadChord / (Math.PI * 2.0 * offsetBy) * 360.0;
                        UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(lineAngle + 90.0), offsetBy, isRounded: false);
                        double directionAngle = LineHelper.LineAngle(unitPoint, leadPoint.LiloPointOnShape);
                        if (leadChord != 0.0 && offsetBy != 0.0)
                        {
                            double startAngle = directionAngle - leadInSweepAngle;
                            leadPoint.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, offsetBy, startAngle, isDegrees: true);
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
                            double otherLeadOutLength = LeadConversionHelper.MeasureLeadChord(firstDrawObject);
                            double outRadialAngle = LineHelper.LineAngle(curveTool.CurveParam.CenterPoint, leadPoint.LiloPointOnShape);
                            double leadOutAngleOnArc = outRadialAngle + 180.0 - arcSweepAngle;
                            leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, otherLeadOutLength, leadOutAngleOnArc, isDegrees: true);
                            leadPoint.LeadOutLength = otherLeadOutLength;
                            leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, leadPoint.LeadOutPoint);
                            return true;
                        }
                        leadPoint.IsLeadOutAsArcSelected = true;
                        CurveTool drawObject = curve;
                        double leadOutChord = LeadConversionHelper.MeasureLeadChord(firstDrawObject);
                        double otherLeadOutRadius = 3.0 * num;
                        otherLeadOutRadius = LimitArcRadiusForSmallHole(otherLeadOutRadius, drawObject);
                        double leadOutCircumference = 6.28 * otherLeadOutRadius;
                        if (leadOutChord > leadOutCircumference)
                        {
                            leadOutChord = CommonConstants.MMScan;
                        }
                        double outCenterDirection = LineHelper.LineAngle(drawObject.CurveParam.CenterPoint, leadPoint.LiloPointOnShape);
                        if (!closeShape.IsPointInside(drawObject.CurveParam.CenterPoint))
                        {
                            outCenterDirection += 180.0;
                        }
                        leadPoint.LeadOutRadius = otherLeadOutRadius;
                        leadPoint.LeadOutLength = leadOutChord;
                        bool isPlacementValid = true;
                        while (leadOutChord != 0.0 && otherLeadOutRadius != 0.0)
                        {
                            double leadOutSweep = leadOutChord / (Math.PI * 2.0 * otherLeadOutRadius) * 360.0;
                            UnitPoint leadOutArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(outCenterDirection + 180.0), otherLeadOutRadius, isRounded: false);
                            double leadOutEndAngle = outCenterDirection + leadOutSweep;
                            leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadOutArcCenterPoint, otherLeadOutRadius, leadOutEndAngle, isDegrees: true);
                            leadPoint.LeadOutArcCenterPoint = leadOutArcCenterPoint;
                            if (!closeShape.IsLeadPointValid(leadPoint.LeadInPoint, leadPoint.IsOuterLead) && isPlacementValid)
                            {
                                outCenterDirection += 180.0;
                                isPlacementValid = false;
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
                            double shiftedAngle = shapeAngle + 90.0 - arcSweepAngle;
                            leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength, shiftedAngle, isDegrees: true);
                            leadPoint.LeadOutLength = leadOutLength;
                            leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, leadPoint.LeadOutPoint);
                            return true;
                        }
                        leadPoint.IsLeadOutAsArcSelected = true;
                        LineTool? lineTool = secondDrawObject as LineTool;
                        double outChord = LeadConversionHelper.MeasureLeadChord(firstDrawObject);
                        double leadOutRadius = 3.0 * num;
                        double outCircumference = 6.28 * leadOutRadius;
                        if (outChord > outCircumference)
                        {
                            outChord = CommonConstants.MMScan;
                        }
                        double lineAngle = LineHelper.LineAngle((lineTool ?? throw new UnreachableException("lineTool has no value.")).LineParam.StartPoint, lineTool.LineParam.EndPoint);
                        double leadOutSweepAngle = outChord / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                        UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(lineAngle + 90.0), leadOutRadius, isRounded: false);
                        double directionAngle = LineHelper.LineAngle(unitPoint, leadPoint.LiloPointOnShape);
                        if (outChord != 0.0 && leadOutRadius != 0.0)
                        {
                            double endAngle = directionAngle + leadOutSweepAngle;
                            leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint, leadOutRadius, endAngle, isDegrees: true);
                            leadPoint.LeadOutArcCenterPoint = unitPoint;
                            leadPoint.LeadOutRadius = leadOutRadius;
                            leadPoint.LeadOutLength = outChord;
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

        private static bool ConvertOuterBevelEdgeLead(BevelLeadPoint? bevelLeadPoint, IDrawObject? firstDrawObject, IDrawObject? secondDrawObject, bool isLeadIn)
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
                CommonEnums.EShape.Curve => ConvertOuterBevelEdgeLeadOnCurve(bevelLeadPoint, firstDrawObject, (CurveTool)secondDrawObject, configuration, isLeadIn),
                CommonEnums.EShape.Line => ConvertOuterBevelEdgeLeadOnLine(bevelLeadPoint, firstDrawObject, (LineTool)secondDrawObject, configuration, isLeadIn),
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

        private static bool ConvertOuterBevelEdgeLeadOnLine(BevelLeadPoint bevelLeadPoint, IDrawObject drawObject, LineTool line, Configuration configuration, bool isLeadIn)
        {
            double num = LeadFormulas.GetCuttingOffset(configuration, isOuterLead: true);
            if (drawObject.ObjectType != CommonEnums.EShape.Line)
            {
                if (isLeadIn)
                {
                    bevelLeadPoint.IsLeadInAsArcSelected = false;
                    double lineAngle = LineHelper.LineAngle(line.LineParam.StartPoint, line.LineParam.EndPoint);
                    double leadInLength = LeadConversionHelper.MeasureLeadChord(drawObject);
                    double oppositeAngle = lineAngle + 180.0;
                    bevelLeadPoint.LeadInPoint = CircleHelper.PointOnCircle(bevelLeadPoint.LiPointOnShape, leadInLength, oppositeAngle, isDegrees: true);
                    bevelLeadPoint.LeadInLength = leadInLength;
                    bevelLeadPoint.LeadInAngle = LineHelper.LineAngle(bevelLeadPoint.LeadInPoint, bevelLeadPoint.LiPointOnShape);
                    UpdatePiercingHole(bevelLeadPoint, configuration);
                    return true;
                }
                bevelLeadPoint.IsLeadOutAsArcSelected = false;
                double outLineAngle = LineHelper.LineAngle(line.LineParam.StartPoint, line.LineParam.EndPoint);
                double leadOutLength = LeadConversionHelper.MeasureLeadChord(drawObject);
                double leadOutDirection = outLineAngle;
                bevelLeadPoint.LeadOutPoint = CircleHelper.PointOnCircle(bevelLeadPoint.LoPointOnShape, leadOutLength, leadOutDirection, isDegrees: true);
                bevelLeadPoint.LeadOutLength = leadOutLength;
                bevelLeadPoint.LeadOutAngle = LineHelper.LineAngle(bevelLeadPoint.LoPointOnShape, bevelLeadPoint.LeadOutPoint);
                return true;
            }
            if (isLeadIn)
            {
                bevelLeadPoint.IsLeadInAsArcSelected = true;
                double inLineAngle = LineHelper.LineAngle(line.LineParam.StartPoint, line.LineParam.EndPoint);
                double leadInChord = LeadConversionHelper.MeasureLeadChord(drawObject);
                double leadInRadius = 3.0 * num;
                double leadInCircumference = 6.28 * leadInRadius;
                if (leadInChord > leadInCircumference)
                {
                    double extraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(line, bevelLeadPoint.Type);
                    leadInChord = (2.0 * num) + extraOffsetDistance;
                }
                double leadInSweep = leadInChord / (Math.PI * 2.0 * leadInRadius) * 360.0;
                UnitPoint unitPoint = HitUtil.LineEndpoint(bevelLeadPoint.LiPointOnShape, ConversionHelper.DegressToRadians(inLineAngle + 90.0), leadInRadius, isRounded: false);
                double leadInAngle = LineHelper.LineAngle(unitPoint, bevelLeadPoint.LiPointOnShape) - leadInSweep;
                bevelLeadPoint.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadInRadius, leadInAngle, isDegrees: true);
                bevelLeadPoint.LeadInArcCenterPoint = unitPoint;
                bevelLeadPoint.LeadInLength = leadInChord;
                bevelLeadPoint.LeadInRadius = leadInRadius;
                bevelLeadPoint.LeadInAngle = leadInAngle;
                UpdatePiercingHole(bevelLeadPoint, configuration);
                return true;
            }
            bevelLeadPoint.IsLeadOutAsArcSelected = true;
            double outBaseLineAngle = LineHelper.LineAngle(line.LineParam.StartPoint, line.LineParam.EndPoint);
            double leadOutChord = LeadConversionHelper.MeasureLeadChord(drawObject);
            double leadOutRadius = 3.0 * num;
            double leadOutCircumference = 6.28 * leadOutRadius;
            if (leadOutChord > leadOutCircumference)
            {
                double otherExtraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(line, bevelLeadPoint.Type);
                leadOutChord = num + otherExtraOffsetDistance;
            }
            double leadOutSweep = leadOutChord / (Math.PI * 2.0 * leadOutRadius) * 360.0;
            UnitPoint leadOutArcCenterPoint = HitUtil.LineEndpoint(bevelLeadPoint.LoPointOnShape, ConversionHelper.DegressToRadians(outBaseLineAngle + 90.0), leadOutRadius, isRounded: false);
            double leadOutAngle = LineHelper.LineAngle(leadOutArcCenterPoint, bevelLeadPoint.LoPointOnShape) + leadOutSweep;
            bevelLeadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadOutArcCenterPoint, leadOutRadius, leadOutAngle, isDegrees: true);
            bevelLeadPoint.LeadOutArcCenterPoint = leadOutArcCenterPoint;
            bevelLeadPoint.LeadOutLength = leadOutChord;
            bevelLeadPoint.LeadOutRadius = leadOutRadius;
            bevelLeadPoint.LeadOutAngle = leadOutAngle;
            return true;
        }

        private static bool ConvertOuterBevelEdgeLeadOnCurve(BevelLeadPoint bevelLeadPoint, IDrawObject drawObject, CurveTool curve, Configuration configuration, bool isLeadIn)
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
                    bevelLeadPoint.IsLeadInAsArcSelected = false;
                    double radialAngle = LineHelper.LineAngle(curve.CurveParam.CenterPoint, bevelLeadPoint.LiPointOnShape);
                    CloseShapeTool? originalSideCloseShape = bevelLeadPoint.OriginalSideCloseShape;
                    IDrawObject originalSideObject = bevelLeadPoint.GetOriginalSideObject(curve);
                    double inBevelOffset = -1.0;
                    if (originalSideObject == curve)
                    {
                        inBevelOffset = BevelShapeHelper.GetBevelOffset(originalSideObject, bevelLeadPoint.Type);
                    }
                    if (originalSideObject.ObjectType == CommonEnums.EShape.Curve)
                    {
                        if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape, (CurveTool)originalSideObject, inBevelOffset))
                        {
                            radialAngle = LineHelper.LineAngle(bevelLeadPoint.LiPointOnShape, curve.CurveParam.CenterPoint);
                        }
                    }
                    else if (originalSideObject.ObjectType == CommonEnums.EShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape, originalSideObject as ArcTool, inBevelOffset))
                    {
                        radialAngle = LineHelper.LineAngle(bevelLeadPoint.LiPointOnShape, curve.CurveParam.CenterPoint);
                    }
                    double leadInLength = LeadConversionHelper.MeasureLeadChord(drawObject);
                    double leadInDirection = radialAngle;
                    bevelLeadPoint.LeadInPoint = CircleHelper.PointOnCircle(bevelLeadPoint.LiPointOnShape, leadInLength, leadInDirection, isDegrees: true);
                    bevelLeadPoint.LeadInLength = leadInLength;
                    bevelLeadPoint.LeadInAngle = LineHelper.LineAngle(bevelLeadPoint.LeadInPoint, bevelLeadPoint.LiPointOnShape);
                    UpdatePiercingHole(bevelLeadPoint, configuration);
                    return true;
                }
                bevelLeadPoint.IsLeadOutAsArcSelected = false;
                double leadOutLength = LeadConversionHelper.MeasureLeadChord(drawObject);
                double outRadialAngle = LineHelper.LineAngle(curve.CurveParam.CenterPoint, bevelLeadPoint.LoPointOnShape);
                CloseShapeTool? otherOriginalSideCloseShape = bevelLeadPoint.OriginalSideCloseShape;
                IDrawObject otherOriginalSideObject = bevelLeadPoint.GetOriginalSideObject(curve);
                double outBevelOffset = -1.0;
                if (otherOriginalSideObject == curve)
                {
                    outBevelOffset = BevelShapeHelper.GetBevelOffset(otherOriginalSideObject, bevelLeadPoint.Type);
                }
                if (otherOriginalSideObject.ObjectType == CommonEnums.EShape.Curve)
                {
                    if (!ArcHelper.IsCurveCenterPointInsideShape(otherOriginalSideCloseShape, (CurveTool)otherOriginalSideObject, outBevelOffset))
                    {
                        outRadialAngle = LineHelper.LineAngle(bevelLeadPoint.LoPointOnShape, curve.CurveParam.CenterPoint);
                    }
                }
                else if (otherOriginalSideObject.ObjectType == CommonEnums.EShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(otherOriginalSideCloseShape, otherOriginalSideObject as ArcTool, outBevelOffset))
                {
                    outRadialAngle = LineHelper.LineAngle(bevelLeadPoint.LoPointOnShape, curve.CurveParam.CenterPoint);
                }
                double offsetRadialAngle = outRadialAngle - 45.0;
                bevelLeadPoint.LeadOutPoint = CircleHelper.PointOnCircle(bevelLeadPoint.LoPointOnShape, leadOutLength, offsetRadialAngle, isDegrees: true);
                bevelLeadPoint.LeadOutLength = leadOutLength;
                bevelLeadPoint.LeadOutAngle = LineHelper.LineAngle(bevelLeadPoint.LoPointOnShape, bevelLeadPoint.LeadOutPoint);
                return true;
            }
            if (isLeadIn)
            {
                bevelLeadPoint.IsLeadInAsArcSelected = true;
                double leadChord = LeadConversionHelper.MeasureLeadChord(drawObject);
                double leadInRadius = leadChord * 5.0 / 6.28;
                double inCenterAngle = LineHelper.LineAngle(curve.CurveParam.CenterPoint, bevelLeadPoint.LiPointOnShape);
                CloseShapeTool? secondOriginalSideCloseShape = bevelLeadPoint.OriginalSideCloseShape;
                IDrawObject secondOriginalSideObject = bevelLeadPoint.GetOriginalSideObject(curve);
                double inArcBevelOffset = -1.0;
                if (secondOriginalSideObject == curve)
                {
                    inArcBevelOffset = BevelShapeHelper.GetBevelOffset(secondOriginalSideObject, bevelLeadPoint.Type);
                }
                if (secondOriginalSideObject.ObjectType == CommonEnums.EShape.Curve)
                {
                    if (!ArcHelper.IsCurveCenterPointInsideShape(secondOriginalSideCloseShape, (CurveTool)secondOriginalSideObject, inArcBevelOffset))
                    {
                        inCenterAngle = LineHelper.LineAngle(bevelLeadPoint.LiPointOnShape, curve.CurveParam.CenterPoint);
                    }
                }
                else if (secondOriginalSideObject.ObjectType == CommonEnums.EShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(secondOriginalSideCloseShape, secondOriginalSideObject as ArcTool, inArcBevelOffset))
                {
                    inCenterAngle = LineHelper.LineAngle(bevelLeadPoint.LiPointOnShape, curve.CurveParam.CenterPoint);
                }
                double leadInSweep = leadChord / (Math.PI * 2.0 * leadInRadius) * 360.0;
                UnitPoint unitPoint = HitUtil.LineEndpoint(bevelLeadPoint.LiPointOnShape, ConversionHelper.DegressToRadians(inCenterAngle), leadInRadius, isRounded: false);
                double leadInAngle = inCenterAngle - leadInSweep + 180.0;
                bevelLeadPoint.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadInRadius, leadInAngle, isDegrees: true);
                bevelLeadPoint.LeadInArcCenterPoint = unitPoint;
                bevelLeadPoint.LeadInLength = leadChord;
                bevelLeadPoint.LeadInRadius = leadInRadius;
                bevelLeadPoint.LeadInAngle = leadInAngle;
                UpdatePiercingHole(bevelLeadPoint, configuration);
                return true;
            }
            bevelLeadPoint.IsLeadOutAsArcSelected = true;
            double leadOutChord = LeadConversionHelper.MeasureLeadChord(drawObject);
            double leadOutRadius = 3.0 * num;
            double leadOutCircumference = 6.28 * leadOutRadius;
            if (leadOutChord > leadOutCircumference)
            {
                double extraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(curve, bevelLeadPoint.Type);
                leadOutChord = (1.5 * num) + extraOffsetDistance;
            }
            double outCenterAngle = LineHelper.LineAngle(curve.CurveParam.CenterPoint, bevelLeadPoint.LoPointOnShape);
            CloseShapeTool? thirdOriginalSideCloseShape = bevelLeadPoint.OriginalSideCloseShape;
            IDrawObject thirdOriginalSideObject = bevelLeadPoint.GetOriginalSideObject(curve);
            double outArcBevelOffset = -1.0;
            if (thirdOriginalSideObject == curve)
            {
                outArcBevelOffset = BevelShapeHelper.GetBevelOffset(thirdOriginalSideObject, bevelLeadPoint.Type);
            }
            if (thirdOriginalSideObject.ObjectType == CommonEnums.EShape.Curve)
            {
                if (!ArcHelper.IsCurveCenterPointInsideShape(thirdOriginalSideCloseShape, (CurveTool)thirdOriginalSideObject, outArcBevelOffset))
                {
                    outCenterAngle = LineHelper.LineAngle(bevelLeadPoint.LoPointOnShape, curve.CurveParam.CenterPoint);
                }
            }
            else if (thirdOriginalSideObject.ObjectType == CommonEnums.EShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(thirdOriginalSideCloseShape, thirdOriginalSideObject as ArcTool, outArcBevelOffset))
            {
                outCenterAngle = LineHelper.LineAngle(bevelLeadPoint.LoPointOnShape, curve.CurveParam.CenterPoint);
            }
            double leadOutSweep = leadOutChord / (Math.PI * 2.0 * leadOutRadius) * 360.0;
            UnitPoint leadOutArcCenterPoint = HitUtil.LineEndpoint(bevelLeadPoint.LoPointOnShape, ConversionHelper.DegressToRadians(outCenterAngle), leadOutRadius, isRounded: false);
            double leadOutAngle = outCenterAngle + leadOutSweep + 180.0;
            bevelLeadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadOutArcCenterPoint, leadOutRadius, leadOutAngle, isDegrees: true);
            bevelLeadPoint.LeadOutArcCenterPoint = leadOutArcCenterPoint;
            bevelLeadPoint.LeadOutLength = leadOutChord;
            bevelLeadPoint.LeadOutRadius = leadOutRadius;
            bevelLeadPoint.LeadOutAngle = leadOutAngle;
            return true;
        }

        private static bool ConvertInnerBevelEdgeLead(BevelCuttingType bevelCuttingType, BevelLeadPoint? bevelLeadPoint, IDrawObject? firstDrawObject, IDrawObject? secondDrawObject, bool isLeadIn)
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
                CommonEnums.EShape.Curve => ConvertInnerBevelEdgeLeadOnCurve(bevelLeadPoint, firstDrawObject, (CurveTool)secondDrawObject, configuration, isLeadIn),
                CommonEnums.EShape.Line => ConvertInnerBevelEdgeLeadOnLine(bevelCuttingType, bevelLeadPoint, firstDrawObject, (LineTool)secondDrawObject, configuration, isLeadIn),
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

        private static bool ConvertInnerBevelEdgeLeadOnLine(BevelCuttingType bevelCuttingType, BevelLeadPoint bevelLeadPoint, IDrawObject drawObject, LineTool line, Configuration configuration, bool isLeadIn)
        {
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
                    bevelLeadPoint.IsLeadInAsArcSelected = false;
                    double leadInLength = LeadConversionHelper.MeasureLeadChord(drawObject);
                    double shapeAngle = ShapeHelper.GetShapeAngle(line);
                    double num = shapeAngle + 90.0;
                    bevelLeadPoint.LeadInPoint = CircleHelper.PointOnCircle(bevelLeadPoint.LiPointOnShape, leadInLength, num, isDegrees: true);
                    bevelLeadPoint.LeadInLength = leadInLength;
                    bevelLeadPoint.LeadInAngle = LineHelper.LineAngle(bevelLeadPoint.LeadInPoint, bevelLeadPoint.LiloPointOnShape);
                    UpdatePiercingHole(bevelLeadPoint, configuration);
                    return true;
                }
                bevelLeadPoint.IsLeadOutAsArcSelected = false;
                _ = LineHelper.LineAngle(line.LineParam.StartPoint, line.LineParam.EndPoint);
                double leadOutLength = LeadConversionHelper.MeasureLeadChord(drawObject);
                double otherShapeAngle = ShapeHelper.GetShapeAngle(line);
                double leadOutDirection = otherShapeAngle + 45.0;
                bevelLeadPoint.LeadOutPoint = CircleHelper.PointOnCircle(bevelLeadPoint.LoPointOnShape, leadOutLength, leadOutDirection, isDegrees: true);
                bevelLeadPoint.LeadOutLength = leadOutLength;
                bevelLeadPoint.LeadOutAngle = LineHelper.LineAngle(bevelLeadPoint.LoPointOnShape, bevelLeadPoint.LeadOutPoint);
                return true;
            }
            if (isLeadIn)
            {
                bevelLeadPoint.IsLeadInAsArcSelected = true;
                _ = LeadStrategyHelper.GetExtraOffsetDistance(line, bevelCuttingType);
                double leadInChord = LeadConversionHelper.MeasureLeadChord(drawObject);
                double leadInRadius = leadInChord * 5.0 / 6.28;
                double secondShapeAngle = ShapeHelper.GetShapeAngle(line);
                double leadInSweep = leadInChord / (Math.PI * 2.0 * leadInRadius) * 360.0;
                UnitPoint unitPoint = HitUtil.LineEndpoint(bevelLeadPoint.LiPointOnShape, ConversionHelper.DegressToRadians(secondShapeAngle + 90.0), leadInRadius, isRounded: false);
                double inDirectionAngle = LineHelper.LineAngle(unitPoint, bevelLeadPoint.LiPointOnShape);
                double leadInAngle = inDirectionAngle - leadInSweep;
                bevelLeadPoint.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadInRadius, leadInAngle, isDegrees: true);
                bevelLeadPoint.LeadInArcCenterPoint = unitPoint;
                bevelLeadPoint.LeadInLength = leadInChord;
                bevelLeadPoint.LeadInRadius = leadInRadius;
                bevelLeadPoint.LeadInAngle = leadInAngle;
                UpdatePiercingHole(bevelLeadPoint, configuration);
                return true;
            }
            bevelLeadPoint.IsLeadOutAsArcSelected = true;
            _ = LeadStrategyHelper.GetExtraOffsetDistance(line, bevelCuttingType);
            double leadOutChord = LeadConversionHelper.MeasureLeadChord(drawObject);
            double leadOutRadius = leadOutChord * 5.0 / 6.28;
            double thirdShapeAngle = ShapeHelper.GetShapeAngle(line);
            double leadOutSweep = leadOutChord / (Math.PI * 2.0 * leadOutRadius) * 360.0;
            UnitPoint leadOutArcCenterPoint = HitUtil.LineEndpoint(bevelLeadPoint.LoPointOnShape, ConversionHelper.DegressToRadians(thirdShapeAngle + 90.0), leadOutRadius, isRounded: false);
            double outDirectionAngle = LineHelper.LineAngle(leadOutArcCenterPoint, bevelLeadPoint.LoPointOnShape);
            double leadOutAngle = outDirectionAngle + leadOutSweep;
            bevelLeadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadOutArcCenterPoint, leadOutRadius, leadOutAngle, isDegrees: true);
            bevelLeadPoint.LeadOutArcCenterPoint = leadOutArcCenterPoint;
            bevelLeadPoint.LeadOutLength = leadOutChord;
            bevelLeadPoint.LeadOutRadius = leadOutRadius;
            bevelLeadPoint.LeadOutAngle = leadOutAngle;
            return true;
        }

        private static bool ConvertInnerBevelEdgeLeadOnCurve(BevelLeadPoint bevelLeadPoint, IDrawObject drawObject, CurveTool curve, Configuration configuration, bool isLeadIn)
        {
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
                    bevelLeadPoint.IsLeadInAsArcSelected = false;
                    double leadInLength = LeadConversionHelper.MeasureLeadChord(drawObject);
                    double num = LineHelper.LineAngle(curve.CurveParam.CenterPoint, bevelLeadPoint.LiPointOnShape);
                    CloseShapeTool? originalSideCloseShape = bevelLeadPoint.OriginalSideCloseShape;
                    IDrawObject originalSideObject = bevelLeadPoint.GetOriginalSideObject(curve);
                    double inBevelOffset = -1.0;
                    if (originalSideObject == curve)
                    {
                        inBevelOffset = BevelShapeHelper.GetBevelOffset(originalSideObject, bevelLeadPoint.Type);
                    }
                    if (originalSideObject.ObjectType == CommonEnums.EShape.Curve)
                    {
                        if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape, (CurveTool)originalSideObject, inBevelOffset))
                        {
                            num = LineHelper.LineAngle(bevelLeadPoint.LiPointOnShape, curve.CurveParam.CenterPoint);
                        }
                    }
                    else if (originalSideObject.ObjectType == CommonEnums.EShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape, originalSideObject as ArcTool, inBevelOffset))
                    {
                        num = LineHelper.LineAngle(bevelLeadPoint.LiPointOnShape, curve.CurveParam.CenterPoint);
                    }
                    double oppositeAngle = num + 180.0;
                    bevelLeadPoint.LeadInPoint = CircleHelper.PointOnCircle(bevelLeadPoint.LiPointOnShape, leadInLength, oppositeAngle, isDegrees: true);
                    bevelLeadPoint.LeadInLength = leadInLength;
                    bevelLeadPoint.LeadInAngle = LineHelper.LineAngle(bevelLeadPoint.LeadInPoint, bevelLeadPoint.LiPointOnShape);
                    UpdatePiercingHole(bevelLeadPoint, configuration);
                    return true;
                }
                bevelLeadPoint.IsLeadOutAsArcSelected = false;
                double leadOutLength = LeadConversionHelper.MeasureLeadChord(drawObject);
                CloseShapeTool? otherOriginalSideCloseShape = bevelLeadPoint.OriginalSideCloseShape;
                double outRadialAngle = LineHelper.LineAngle(curve.CurveParam.CenterPoint, bevelLeadPoint.LoPointOnShape);
                IDrawObject otherOriginalSideObject = bevelLeadPoint.GetOriginalSideObject(curve);
                double outBevelOffset = -1.0;
                if (otherOriginalSideObject == curve)
                {
                    outBevelOffset = BevelShapeHelper.GetBevelOffset(otherOriginalSideObject, bevelLeadPoint.Type);
                }
                if (otherOriginalSideObject.ObjectType == CommonEnums.EShape.Curve)
                {
                    if (!ArcHelper.IsCurveCenterPointInsideShape(otherOriginalSideCloseShape, (CurveTool)otherOriginalSideObject, outBevelOffset))
                    {
                        outRadialAngle = LineHelper.LineAngle(bevelLeadPoint.LoPointOnShape, curve.CurveParam.CenterPoint);
                    }
                }
                else if (otherOriginalSideObject.ObjectType == CommonEnums.EShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(otherOriginalSideCloseShape, otherOriginalSideObject as ArcTool, outBevelOffset))
                {
                    outRadialAngle = LineHelper.LineAngle(bevelLeadPoint.LoPointOnShape, curve.CurveParam.CenterPoint);
                }
                double offsetRadialAngle = outRadialAngle + 180.0 - 45.0;
                bevelLeadPoint.LeadOutPoint = CircleHelper.PointOnCircle(bevelLeadPoint.LoPointOnShape, leadOutLength, offsetRadialAngle, isDegrees: true);
                bevelLeadPoint.LeadOutLength = leadOutLength;
                bevelLeadPoint.LeadOutAngle = LineHelper.LineAngle(bevelLeadPoint.LoPointOnShape, bevelLeadPoint.LeadOutPoint);
                return true;
            }
            if (isLeadIn)
            {
                bevelLeadPoint.IsLeadInAsArcSelected = true;
                double leadInChord = LeadConversionHelper.MeasureLeadChord(drawObject);
                double leadInRadius = leadInChord * 5.0 / 6.28;
                double inCenterAngle = LineHelper.LineAngle(curve.CurveParam.CenterPoint, bevelLeadPoint.LiPointOnShape);
                CloseShapeTool? secondOriginalSideCloseShape = bevelLeadPoint.OriginalSideCloseShape;
                IDrawObject secondOriginalSideObject = bevelLeadPoint.GetOriginalSideObject(curve);
                double inArcBevelOffset = -1.0;
                if (secondOriginalSideObject == curve)
                {
                    inArcBevelOffset = BevelShapeHelper.GetBevelOffset(secondOriginalSideObject, bevelLeadPoint.Type);
                }
                if (secondOriginalSideObject.ObjectType == CommonEnums.EShape.Curve)
                {
                    if (!ArcHelper.IsCurveCenterPointInsideShape(secondOriginalSideCloseShape, (CurveTool)secondOriginalSideObject, inArcBevelOffset))
                    {
                        inCenterAngle = LineHelper.LineAngle(bevelLeadPoint.LiPointOnShape, curve.CurveParam.CenterPoint);
                    }
                }
                else if (secondOriginalSideObject.ObjectType == CommonEnums.EShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(secondOriginalSideCloseShape, secondOriginalSideObject as ArcTool, inArcBevelOffset))
                {
                    inCenterAngle = LineHelper.LineAngle(bevelLeadPoint.LiPointOnShape, curve.CurveParam.CenterPoint);
                }
                double leadInSweep = leadInChord / (Math.PI * 2.0 * leadInRadius) * 360.0;
                UnitPoint unitPoint = HitUtil.LineEndpoint(bevelLeadPoint.LiPointOnShape, ConversionHelper.DegressToRadians(inCenterAngle + 180.0), leadInRadius, isRounded: false);
                double leadInAngle = inCenterAngle - leadInSweep;
                bevelLeadPoint.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadInRadius, leadInAngle, isDegrees: true);
                bevelLeadPoint.LeadInArcCenterPoint = unitPoint;
                bevelLeadPoint.LeadInLength = leadInChord;
                bevelLeadPoint.LeadInRadius = leadInRadius;
                bevelLeadPoint.LeadInAngle = leadInAngle;
                UpdatePiercingHole(bevelLeadPoint, configuration);
                return true;
            }
            bevelLeadPoint.IsLeadOutAsArcSelected = true;
            double leadOutChord = LeadConversionHelper.MeasureLeadChord(drawObject);
            double leadOutRadius = leadOutChord * 5.0 / 6.28;
            double outCenterAngle = LineHelper.LineAngle(curve.CurveParam.CenterPoint, bevelLeadPoint.LoPointOnShape);
            CloseShapeTool? thirdOriginalSideCloseShape = bevelLeadPoint.OriginalSideCloseShape;
            IDrawObject thirdOriginalSideObject = bevelLeadPoint.GetOriginalSideObject(curve);
            double outArcBevelOffset = -1.0;
            if (thirdOriginalSideObject == curve)
            {
                outArcBevelOffset = BevelShapeHelper.GetBevelOffset(thirdOriginalSideObject, bevelLeadPoint.Type);
            }
            if (thirdOriginalSideObject.ObjectType == CommonEnums.EShape.Curve)
            {
                if (!ArcHelper.IsCurveCenterPointInsideShape(thirdOriginalSideCloseShape, (CurveTool)thirdOriginalSideObject, outArcBevelOffset))
                {
                    outCenterAngle = LineHelper.LineAngle(bevelLeadPoint.LoPointOnShape, curve.CurveParam.CenterPoint);
                }
            }
            else if (thirdOriginalSideObject.ObjectType == CommonEnums.EShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(thirdOriginalSideCloseShape, thirdOriginalSideObject as ArcTool, outArcBevelOffset))
            {
                outCenterAngle = LineHelper.LineAngle(bevelLeadPoint.LoPointOnShape, curve.CurveParam.CenterPoint);
            }
            double leadOutSweep = leadOutChord / (Math.PI * 2.0 * leadOutRadius) * 360.0;
            UnitPoint leadOutArcCenterPoint = HitUtil.LineEndpoint(bevelLeadPoint.LoPointOnShape, ConversionHelper.DegressToRadians(outCenterAngle + 180.0), leadOutRadius, isRounded: false);
            double leadOutAngle = outCenterAngle + leadOutSweep;
            bevelLeadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadOutArcCenterPoint, leadOutRadius, leadOutAngle, isDegrees: true);
            bevelLeadPoint.LeadOutArcCenterPoint = leadOutArcCenterPoint;
            bevelLeadPoint.LeadOutLength = leadOutChord;
            bevelLeadPoint.LeadOutRadius = leadOutRadius;
            bevelLeadPoint.LeadOutAngle = leadOutAngle;
            return true;
        }

        private static bool ConvertOuterLastCutLead(LastCutEdgeLeadPoint? lastCutEdgeLeadPoint, IDrawObject? firstDrawObject, IDrawObject? secondDrawObject, bool isLeadIn)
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
                        return ConvertOuterLastCutSideLeadOnCurve(lastCutEdgeLeadPoint, firstDrawObject, curve, configuration, isLeadIn);
                    }
                    return ConvertOuterLastCutLeadOnCurve(lastCutEdgeLeadPoint, firstDrawObject, curve, configuration, isLeadIn);
                case { ObjectType: CommonEnums.EShape.Line }:
                    return ConvertOuterLastCutLeadOnLine(lastCutEdgeLeadPoint, firstDrawObject, (LineTool)secondDrawObject, configuration, isLeadIn);
            }
        }

        private static bool ConvertOuterLastCutLeadOnLine(LastCutEdgeLeadPoint lastCutEdgeLeadPoint, IDrawObject drawObject, LineTool line, Configuration configuration, bool isLeadIn)
        {
            double num = LeadFormulas.GetCuttingOffset(configuration, isOuterLead: true);
            if (drawObject.ObjectType != CommonEnums.EShape.Line)
            {
                if (isLeadIn)
                {
                    lastCutEdgeLeadPoint.IsLeadInAsArcSelected = false;
                    double lineAngle = LineHelper.LineAngle(line.LineParam.StartPoint, line.LineParam.EndPoint);
                    double leadInLength = LeadConversionHelper.MeasureLeadChord(drawObject);
                    double oppositeAngle = lineAngle + 180.0;
                    lastCutEdgeLeadPoint.LeadInPoint = CircleHelper.PointOnCircle(lastCutEdgeLeadPoint.LiPointOnShape, leadInLength, oppositeAngle, isDegrees: true);
                    lastCutEdgeLeadPoint.LeadInLength = leadInLength;
                    lastCutEdgeLeadPoint.LeadInAngle = LineHelper.LineAngle(lastCutEdgeLeadPoint.LeadInPoint, lastCutEdgeLeadPoint.LiPointOnShape);
                    UpdatePiercingHole(lastCutEdgeLeadPoint, configuration);
                    return true;
                }
                lastCutEdgeLeadPoint.IsLeadOutAsArcSelected = false;
                double outLineAngle = LineHelper.LineAngle(line.LineParam.StartPoint, line.LineParam.EndPoint);
                double leadOutLength = LeadConversionHelper.MeasureLeadChord(drawObject);
                double leadOutDirection = outLineAngle;
                lastCutEdgeLeadPoint.LeadOutPoint = CircleHelper.PointOnCircle(lastCutEdgeLeadPoint.LoPointOnShape, leadOutLength, leadOutDirection, isDegrees: true);
                lastCutEdgeLeadPoint.LeadOutLength = leadOutLength;
                lastCutEdgeLeadPoint.LeadOutAngle = LineHelper.LineAngle(lastCutEdgeLeadPoint.LoPointOnShape, lastCutEdgeLeadPoint.LeadOutPoint);
                return true;
            }
            if (isLeadIn)
            {
                lastCutEdgeLeadPoint.IsLeadInAsArcSelected = true;
                double inLineAngle = LineHelper.LineAngle(line.LineParam.StartPoint, line.LineParam.EndPoint);
                double leadInChord = LeadConversionHelper.MeasureLeadChord(drawObject);
                double leadInRadius = 3.0 * num;
                double leadInCircumference = 6.28 * leadInRadius;
                if (leadInChord > leadInCircumference)
                {
                    double extraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(line, lastCutEdgeLeadPoint.Type);
                    leadInChord = (2.0 * num) + extraOffsetDistance;
                }
                double leadInSweep = leadInChord / (Math.PI * 2.0 * leadInRadius) * 360.0;
                UnitPoint unitPoint = HitUtil.LineEndpoint(lastCutEdgeLeadPoint.LiPointOnShape, ConversionHelper.DegressToRadians(inLineAngle + 90.0), leadInRadius, isRounded: false);
                double leadInAngle = LineHelper.LineAngle(unitPoint, lastCutEdgeLeadPoint.LiPointOnShape) - leadInSweep;
                lastCutEdgeLeadPoint.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadInRadius, leadInAngle, isDegrees: true);
                lastCutEdgeLeadPoint.LeadInArcCenterPoint = unitPoint;
                lastCutEdgeLeadPoint.LeadInLength = leadInChord;
                lastCutEdgeLeadPoint.LeadInRadius = leadInRadius;
                lastCutEdgeLeadPoint.LeadInAngle = leadInAngle;
                UpdatePiercingHole(lastCutEdgeLeadPoint, configuration);
                return true;
            }
            lastCutEdgeLeadPoint.IsLeadOutAsArcSelected = true;
            double outBaseLineAngle = LineHelper.LineAngle(line.LineParam.StartPoint, line.LineParam.EndPoint);
            double leadOutChord = LeadConversionHelper.MeasureLeadChord(drawObject);
            double leadOutRadius = 3.0 * num;
            double leadOutCircumference = 6.28 * leadOutRadius;
            if (leadOutChord > leadOutCircumference)
            {
                double otherExtraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(line, lastCutEdgeLeadPoint.Type);
                leadOutChord = num + otherExtraOffsetDistance;
            }
            double leadOutSweep = leadOutChord / (Math.PI * 2.0 * leadOutRadius) * 360.0;
            UnitPoint leadOutArcCenterPoint = HitUtil.LineEndpoint(lastCutEdgeLeadPoint.LoPointOnShape, ConversionHelper.DegressToRadians(outBaseLineAngle + 90.0), leadOutRadius, isRounded: false);
            double leadOutAngle = LineHelper.LineAngle(leadOutArcCenterPoint, lastCutEdgeLeadPoint.LoPointOnShape) + leadOutSweep;
            lastCutEdgeLeadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadOutArcCenterPoint, leadOutRadius, leadOutAngle, isDegrees: true);
            lastCutEdgeLeadPoint.LeadOutArcCenterPoint = leadOutArcCenterPoint;
            lastCutEdgeLeadPoint.LeadOutLength = leadOutChord;
            lastCutEdgeLeadPoint.LeadOutRadius = leadOutRadius;
            lastCutEdgeLeadPoint.LeadOutAngle = leadOutAngle;
            return true;
        }

        private static bool ConvertOuterLastCutSideLeadOnCurve(LastCutEdgeLeadPoint lastCutEdgeLeadPoint, IDrawObject drawObject, CurveTool curve, Configuration configuration, bool isLeadIn)
        {
            double num = LeadFormulas.GetCuttingOffset(configuration, isOuterLead: true);
            bool flag = true;
            if (drawObject.ObjectType is CommonEnums.EShape.Arc or CommonEnums.EShape.Curve)
            {
                flag = false;
            }
            if (flag)
            {
                if (isLeadIn)
                {
                    lastCutEdgeLeadPoint.IsLeadInAsArcSelected = true;
                    _ = LeadStrategyHelper.GetExtraOffsetDistance(curve, lastCutEdgeLeadPoint.Type);
                    double leadInChord = LeadConversionHelper.MeasureLeadChord(drawObject);
                    double leadInRadius = leadInChord * 5.0 / 6.28;
                    double inCenterAngle = LineHelper.LineAngle(curve.CurveParam.CenterPoint, lastCutEdgeLeadPoint.LiPointOnShape);
                    CloseShapeTool? originalSideCloseShape = lastCutEdgeLeadPoint.OriginalSideCloseShape;
                    IDrawObject originalSideObject = lastCutEdgeLeadPoint.GetOriginalSideObject(curve);
                    if (originalSideObject.ObjectType == CommonEnums.EShape.Curve)
                    {
                        if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape, (CurveTool)originalSideObject))
                        {
                            inCenterAngle = LineHelper.LineAngle(lastCutEdgeLeadPoint.LiPointOnShape, curve.CurveParam.CenterPoint);
                        }
                    }
                    else if (originalSideObject.ObjectType == CommonEnums.EShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape, originalSideObject as ArcTool))
                    {
                        inCenterAngle = LineHelper.LineAngle(lastCutEdgeLeadPoint.LiPointOnShape, curve.CurveParam.CenterPoint);
                    }
                    double leadInSweep = leadInChord / (Math.PI * 2.0 * leadInRadius) * 360.0;
                    UnitPoint unitPoint = HitUtil.LineEndpoint(lastCutEdgeLeadPoint.LiPointOnShape, ConversionHelper.DegressToRadians(inCenterAngle), leadInRadius, isRounded: false);
                    double leadInAngle = inCenterAngle - leadInSweep + 180.0;
                    lastCutEdgeLeadPoint.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadInRadius, leadInAngle, isDegrees: true);
                    lastCutEdgeLeadPoint.LeadInArcCenterPoint = unitPoint;
                    lastCutEdgeLeadPoint.LeadInLength = leadInChord;
                    lastCutEdgeLeadPoint.LeadInRadius = leadInRadius;
                    lastCutEdgeLeadPoint.LeadInAngle = leadInAngle;
                    UpdatePiercingHole(lastCutEdgeLeadPoint, configuration);
                    return true;
                }
                lastCutEdgeLeadPoint.IsLeadOutAsArcSelected = true;
                double leadOutChord = LeadConversionHelper.MeasureLeadChord(drawObject);
                double leadOutRadius = 3.0 * num;
                double leadOutCircumference = 6.28 * leadOutRadius;
                if (leadOutChord > leadOutCircumference)
                {
                    double extraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(curve, lastCutEdgeLeadPoint.Type);
                    leadOutChord = (1.5 * num) + extraOffsetDistance;
                }
                double outCenterAngle = LineHelper.LineAngle(curve.CurveParam.CenterPoint, lastCutEdgeLeadPoint.LoPointOnShape);
                CloseShapeTool? otherOriginalSideCloseShape = lastCutEdgeLeadPoint.OriginalSideCloseShape;
                IDrawObject otherOriginalSideObject = lastCutEdgeLeadPoint.GetOriginalSideObject(curve);
                if (otherOriginalSideObject.ObjectType == CommonEnums.EShape.Curve)
                {
                    if (!ArcHelper.IsCurveCenterPointInsideShape(otherOriginalSideCloseShape, (CurveTool)otherOriginalSideObject))
                    {
                        outCenterAngle = LineHelper.LineAngle(lastCutEdgeLeadPoint.LoPointOnShape, curve.CurveParam.CenterPoint);
                    }
                }
                else if (otherOriginalSideObject.ObjectType == CommonEnums.EShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(otherOriginalSideCloseShape, otherOriginalSideObject as ArcTool))
                {
                    outCenterAngle = LineHelper.LineAngle(lastCutEdgeLeadPoint.LoPointOnShape, curve.CurveParam.CenterPoint);
                }
                double leadOutSweep = leadOutChord / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                UnitPoint leadOutArcCenterPoint = HitUtil.LineEndpoint(lastCutEdgeLeadPoint.LoPointOnShape, ConversionHelper.DegressToRadians(outCenterAngle), leadOutRadius, isRounded: false);
                double leadOutAngle = outCenterAngle + leadOutSweep + 180.0;
                lastCutEdgeLeadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadOutArcCenterPoint, leadOutRadius, leadOutAngle, isDegrees: true);
                lastCutEdgeLeadPoint.LeadOutArcCenterPoint = leadOutArcCenterPoint;
                lastCutEdgeLeadPoint.LeadOutLength = leadOutChord;
                lastCutEdgeLeadPoint.LeadOutRadius = leadOutRadius;
                lastCutEdgeLeadPoint.LeadOutAngle = leadOutAngle;
                return true;
            }
            if (isLeadIn)
            {
                lastCutEdgeLeadPoint.IsLeadInAsArcSelected = false;
                double leadInLength = LeadConversionHelper.MeasureLeadChord(drawObject);
                double inPointAngle = LineHelper.LineAngle(lastCutEdgeLeadPoint.LiPointOnShape, lastCutEdgeLeadPoint.LeadInPoint);
                double leadInDirection = inPointAngle;
                lastCutEdgeLeadPoint.LeadInPoint = CircleHelper.PointOnCircle(lastCutEdgeLeadPoint.LiPointOnShape, leadInLength, leadInDirection, isDegrees: true);
                lastCutEdgeLeadPoint.LeadInLength = leadInLength;
                lastCutEdgeLeadPoint.LeadInAngle = LineHelper.LineAngle(lastCutEdgeLeadPoint.LeadInPoint, lastCutEdgeLeadPoint.LiloPointOnShape);
                UpdatePiercingHole(lastCutEdgeLeadPoint, configuration);
                return true;
            }
            lastCutEdgeLeadPoint.IsLeadOutAsArcSelected = false;
            double leadOutLength = LeadConversionHelper.MeasureLeadChord(drawObject);
            double outPointAngle = LineHelper.LineAngle(lastCutEdgeLeadPoint.LoPointOnShape, lastCutEdgeLeadPoint.LeadOutPoint);
            double leadOutDirection = outPointAngle;
            lastCutEdgeLeadPoint.LeadOutPoint = CircleHelper.PointOnCircle(lastCutEdgeLeadPoint.LoPointOnShape, leadOutLength, leadOutDirection, isDegrees: true);
            lastCutEdgeLeadPoint.LeadOutLength = leadOutLength;
            lastCutEdgeLeadPoint.LeadOutAngle = LineHelper.LineAngle(lastCutEdgeLeadPoint.LeadOutPoint, lastCutEdgeLeadPoint.LiloPointOnShape);
            return true;
        }

        private static bool ConvertOuterLastCutLeadOnCurve(LastCutEdgeLeadPoint lastCutEdgeLeadPoint, IDrawObject drawObject, CurveTool curve, Configuration configuration, bool isLeadIn)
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
                    lastCutEdgeLeadPoint.IsLeadInAsArcSelected = false;
                    double leadInLength = LeadConversionHelper.MeasureLeadChord(drawObject);
                    double radialAngle = LineHelper.LineAngle(curve.CurveParam.CenterPoint, lastCutEdgeLeadPoint.LiPointOnShape);
                    IDrawObject originalSideObject = lastCutEdgeLeadPoint.GetOriginalSideObject(curve);
                    CloseShapeTool? originalSideCloseShape = lastCutEdgeLeadPoint.OriginalSideCloseShape;
                    if (originalSideObject.ObjectType == CommonEnums.EShape.Curve)
                    {
                        if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape, (CurveTool)originalSideObject))
                        {
                            radialAngle = LineHelper.LineAngle(lastCutEdgeLeadPoint.LiPointOnShape, curve.CurveParam.CenterPoint);
                        }
                    }
                    else if (originalSideObject.ObjectType == CommonEnums.EShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape, originalSideObject as ArcTool))
                    {
                        radialAngle = LineHelper.LineAngle(lastCutEdgeLeadPoint.LiPointOnShape, curve.CurveParam.CenterPoint);
                    }
                    double leadInDirection = radialAngle;
                    lastCutEdgeLeadPoint.LeadInPoint = CircleHelper.PointOnCircle(lastCutEdgeLeadPoint.LiPointOnShape, leadInLength, leadInDirection, isDegrees: true);
                    lastCutEdgeLeadPoint.LeadInLength = leadInLength;
                    lastCutEdgeLeadPoint.LeadInAngle = LineHelper.LineAngle(lastCutEdgeLeadPoint.LeadInPoint, lastCutEdgeLeadPoint.LiPointOnShape);
                    UpdatePiercingHole(lastCutEdgeLeadPoint, configuration);
                    return true;
                }
                lastCutEdgeLeadPoint.IsLeadOutAsArcSelected = false;
                double leadOutLength = LeadConversionHelper.MeasureLeadChord(drawObject);
                CloseShapeTool? otherOriginalSideCloseShape = lastCutEdgeLeadPoint.OriginalSideCloseShape;
                double outRadialAngle = LineHelper.LineAngle(curve.CurveParam.CenterPoint, lastCutEdgeLeadPoint.LoPointOnShape);
                IDrawObject otherOriginalSideObject = lastCutEdgeLeadPoint.GetOriginalSideObject(curve);
                if (otherOriginalSideObject.ObjectType == CommonEnums.EShape.Curve)
                {
                    if (!ArcHelper.IsCurveCenterPointInsideShape(otherOriginalSideCloseShape, (CurveTool)otherOriginalSideObject))
                    {
                        outRadialAngle = LineHelper.LineAngle(lastCutEdgeLeadPoint.LoPointOnShape, curve.CurveParam.CenterPoint);
                    }
                }
                else if (otherOriginalSideObject.ObjectType == CommonEnums.EShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(otherOriginalSideCloseShape, otherOriginalSideObject as ArcTool))
                {
                    outRadialAngle = LineHelper.LineAngle(lastCutEdgeLeadPoint.LoPointOnShape, curve.CurveParam.CenterPoint);
                }
                double offsetRadialAngle = outRadialAngle - 45.0;
                lastCutEdgeLeadPoint.LeadOutPoint = CircleHelper.PointOnCircle(lastCutEdgeLeadPoint.LoPointOnShape, leadOutLength, offsetRadialAngle, isDegrees: true);
                lastCutEdgeLeadPoint.LeadOutLength = leadOutLength;
                lastCutEdgeLeadPoint.LeadOutAngle = LineHelper.LineAngle(lastCutEdgeLeadPoint.LoPointOnShape, lastCutEdgeLeadPoint.LeadOutPoint);
                return true;
            }
            if (isLeadIn)
            {
                lastCutEdgeLeadPoint.IsLeadInAsArcSelected = true;
                _ = LeadStrategyHelper.GetExtraOffsetDistance(curve, lastCutEdgeLeadPoint.Type);
                double leadChord = LeadConversionHelper.MeasureLeadChord(drawObject);
                double leadInRadius = leadChord * 5.0 / 6.28;
                double inCenterAngle = LineHelper.LineAngle(curve.CurveParam.CenterPoint, lastCutEdgeLeadPoint.LiPointOnShape);
                CloseShapeTool? secondOriginalSideCloseShape = lastCutEdgeLeadPoint.OriginalSideCloseShape;
                IDrawObject secondOriginalSideObject = lastCutEdgeLeadPoint.GetOriginalSideObject(curve);
                if (secondOriginalSideObject.ObjectType == CommonEnums.EShape.Curve)
                {
                    if (!ArcHelper.IsCurveCenterPointInsideShape(secondOriginalSideCloseShape, (CurveTool)secondOriginalSideObject))
                    {
                        inCenterAngle = LineHelper.LineAngle(lastCutEdgeLeadPoint.LiPointOnShape, curve.CurveParam.CenterPoint);
                    }
                }
                else if (secondOriginalSideObject.ObjectType == CommonEnums.EShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(secondOriginalSideCloseShape, secondOriginalSideObject as ArcTool))
                {
                    inCenterAngle = LineHelper.LineAngle(lastCutEdgeLeadPoint.LiPointOnShape, curve.CurveParam.CenterPoint);
                }
                double leadInSweep = leadChord / (Math.PI * 2.0 * leadInRadius) * 360.0;
                UnitPoint unitPoint = HitUtil.LineEndpoint(lastCutEdgeLeadPoint.LiPointOnShape, ConversionHelper.DegressToRadians(inCenterAngle), leadInRadius, isRounded: false);
                double leadInAngle = inCenterAngle - leadInSweep + 180.0;
                lastCutEdgeLeadPoint.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadInRadius, leadInAngle, isDegrees: true);
                lastCutEdgeLeadPoint.LeadInArcCenterPoint = unitPoint;
                lastCutEdgeLeadPoint.LeadInLength = leadChord;
                lastCutEdgeLeadPoint.LeadInRadius = leadInRadius;
                lastCutEdgeLeadPoint.LeadInAngle = leadInAngle;
                UpdatePiercingHole(lastCutEdgeLeadPoint, configuration);
                return true;
            }
            lastCutEdgeLeadPoint.IsLeadOutAsArcSelected = true;
            double leadOutChord = LeadConversionHelper.MeasureLeadChord(drawObject);
            double leadOutRadius = 3.0 * num;
            double leadOutCircumference = 6.28 * leadOutRadius;
            if (leadOutChord > leadOutCircumference)
            {
                double extraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(curve, lastCutEdgeLeadPoint.Type);
                leadOutChord = (1.5 * num) + extraOffsetDistance;
            }
            double outCenterAngle = LineHelper.LineAngle(curve.CurveParam.CenterPoint, lastCutEdgeLeadPoint.LoPointOnShape);
            CloseShapeTool? thirdOriginalSideCloseShape = lastCutEdgeLeadPoint.OriginalSideCloseShape;
            IDrawObject thirdOriginalSideObject = lastCutEdgeLeadPoint.GetOriginalSideObject(curve);
            if (thirdOriginalSideObject.ObjectType == CommonEnums.EShape.Curve)
            {
                if (!ArcHelper.IsCurveCenterPointInsideShape(thirdOriginalSideCloseShape, (CurveTool)thirdOriginalSideObject))
                {
                    outCenterAngle = LineHelper.LineAngle(lastCutEdgeLeadPoint.LoPointOnShape, curve.CurveParam.CenterPoint);
                }
            }
            else if (thirdOriginalSideObject.ObjectType == CommonEnums.EShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(thirdOriginalSideCloseShape, thirdOriginalSideObject as ArcTool))
            {
                outCenterAngle = LineHelper.LineAngle(lastCutEdgeLeadPoint.LoPointOnShape, curve.CurveParam.CenterPoint);
            }
            double leadOutSweep = leadOutChord / (Math.PI * 2.0 * leadOutRadius) * 360.0;
            UnitPoint leadOutArcCenterPoint = HitUtil.LineEndpoint(lastCutEdgeLeadPoint.LoPointOnShape, ConversionHelper.DegressToRadians(outCenterAngle), leadOutRadius, isRounded: false);
            double leadOutAngle = outCenterAngle + leadOutSweep + 180.0;
            lastCutEdgeLeadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadOutArcCenterPoint, leadOutRadius, leadOutAngle, isDegrees: true);
            lastCutEdgeLeadPoint.LeadOutArcCenterPoint = leadOutArcCenterPoint;
            lastCutEdgeLeadPoint.LeadOutLength = leadOutChord;
            lastCutEdgeLeadPoint.LeadOutRadius = leadOutRadius;
            lastCutEdgeLeadPoint.LeadOutAngle = leadOutAngle;
            return true;
        }

        private static bool ConvertInnerLastCutLead(LastCutEdgeLeadPoint lastCutEdgeLeadPoint, IDrawObject firstDrawObject, IDrawObject secondDrawObject, bool isLeadIn)
        {
            if (lastCutEdgeLeadPoint != null && firstDrawObject != null && secondDrawObject != null)
            {
                Configuration configuration = Configuration.GetConfiguration();
                return secondDrawObject.ObjectType switch
                {
                    CommonEnums.EShape.Curve => ConvertInnerLastCutLeadOnCurve(lastCutEdgeLeadPoint, firstDrawObject, (CurveTool)secondDrawObject, configuration, isLeadIn),
                    CommonEnums.EShape.Line => ConvertInnerLastCutLeadOnLine(lastCutEdgeLeadPoint, firstDrawObject, (LineTool)secondDrawObject, configuration, isLeadIn),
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

        private static bool ConvertInnerLastCutLeadOnLine(LastCutEdgeLeadPoint lastCutEdgeLeadPoint, IDrawObject drawObject, LineTool line, Configuration configuration, bool isLeadIn)
        {
            double num = LeadFormulas.GetCuttingOffset(configuration, isOuterLead: false);
            bool flag = true;
            if (drawObject.ObjectType is CommonEnums.EShape.Arc or CommonEnums.EShape.Curve)
            {
                flag = false;
            }
            if (flag)
            {
                if (isLeadIn)
                {
                    lastCutEdgeLeadPoint.IsLeadInAsArcSelected = true;
                    double extraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(line, lastCutEdgeLeadPoint.Type);
                    double offsetBy = 3.0 * num;
                    double leadInLength = (offsetBy * 2.0 * 3.14 / 5.0) + extraOffsetDistance;
                    double shapeAngle = ShapeHelper.GetShapeAngle(line);
                    double offsetSweep = leadInLength / (Math.PI * 2.0 * offsetBy) * 360.0;
                    UnitPoint unitPoint = HitUtil.LineEndpoint(lastCutEdgeLeadPoint.LiPointOnShape, ConversionHelper.DegressToRadians(shapeAngle + 90.0), offsetBy, isRounded: false);
                    double offsetDirectionAngle = LineHelper.LineAngle(unitPoint, lastCutEdgeLeadPoint.LiPointOnShape);
                    double leadInAngle = offsetDirectionAngle - offsetSweep;
                    lastCutEdgeLeadPoint.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, offsetBy, leadInAngle, isDegrees: true);
                    lastCutEdgeLeadPoint.LeadInArcCenterPoint = unitPoint;
                    lastCutEdgeLeadPoint.LeadInLength = leadInLength;
                    lastCutEdgeLeadPoint.LeadInRadius = offsetBy;
                    lastCutEdgeLeadPoint.LeadInAngle = leadInAngle;
                    UpdatePiercingHole(lastCutEdgeLeadPoint, configuration);
                    return true;
                }
                return false;
            }
            if (isLeadIn)
            {
                lastCutEdgeLeadPoint.IsLeadInAsArcSelected = false;
                double lineAngle = LineHelper.LineAngle(line.LineParam.StartPoint, line.LineParam.EndPoint);
                double leadInChord = LeadConversionHelper.MeasureLeadChord(drawObject);
                double chordRadius = leadInChord * 5.0 / 6.28;
                double leadInSweep = leadInChord / (Math.PI * 2.0 * chordRadius) * 360.0;
                UnitPoint leadInArcCenterPoint = HitUtil.LineEndpoint(lastCutEdgeLeadPoint.LiPointOnShape, ConversionHelper.DegressToRadians(lineAngle + 90.0), chordRadius, isRounded: false);
                _ = LineHelper.LineAngle(leadInArcCenterPoint, lastCutEdgeLeadPoint.LiPointOnShape) - leadInSweep;
                double leadInNormalAngle = lineAngle + 90.0;
                lastCutEdgeLeadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadInArcCenterPoint, chordRadius, leadInNormalAngle, isDegrees: true);
                lastCutEdgeLeadPoint.LeadInArcCenterPoint = leadInArcCenterPoint;
                lastCutEdgeLeadPoint.LeadInLength = leadInChord;
                lastCutEdgeLeadPoint.LeadInRadius = chordRadius;
                lastCutEdgeLeadPoint.LeadInAngle = leadInNormalAngle;
                UpdatePiercingHole(lastCutEdgeLeadPoint, configuration);
                return true;
            }
            return false;
        }

        private static bool ConvertInnerLastCutLeadOnCurve(LastCutEdgeLeadPoint lastCutEdgeLeadPoint, IDrawObject drawObject, CurveTool curve, Configuration configuration, bool isLeadIn)
        {
            double num = LeadFormulas.GetCuttingOffset(configuration, isOuterLead: false);
            bool flag = true;
            if (drawObject.ObjectType is CommonEnums.EShape.Arc or CommonEnums.EShape.Curve)
            {
                flag = false;
            }
            if (flag)
            {
                if (isLeadIn)
                {
                    lastCutEdgeLeadPoint.IsLeadInAsArcSelected = true;
                    double extraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(curve, lastCutEdgeLeadPoint.Type);
                    double leadInRadius = 3.0 * num;
                    double arcLeadInLength = (leadInRadius * 2.0 * 3.14 / 5.0) + extraOffsetDistance;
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
                    double leadInSweep = arcLeadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
                    UnitPoint unitPoint = HitUtil.LineEndpoint(lastCutEdgeLeadPoint.LiPointOnShape, ConversionHelper.DegressToRadians(lineAngle), leadInRadius, isRounded: false);
                    double leadInAngle = lineAngle - leadInSweep + 180.0;
                    lastCutEdgeLeadPoint.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadInRadius, leadInAngle, isDegrees: true);
                    lastCutEdgeLeadPoint.LeadInArcCenterPoint = unitPoint;
                    lastCutEdgeLeadPoint.LeadInLength = arcLeadInLength;
                    lastCutEdgeLeadPoint.LeadInRadius = leadInRadius;
                    lastCutEdgeLeadPoint.LeadInAngle = leadInAngle;
                    UpdatePiercingHole(lastCutEdgeLeadPoint, configuration);
                    return true;
                }
                return false;
            }
            if (isLeadIn)
            {
                LineTool lineSegmentFragmentFromCurve = ShapeHelper.GetLineSegmentFragmentFromCurve(curve, atStart: true);
                lastCutEdgeLeadPoint.IsLeadInAsArcSelected = false;
                double leadInLength = LeadConversionHelper.MeasureLeadChord(drawObject);
                _ = LineHelper.LineAngle(lastCutEdgeLeadPoint.LiPointOnShape, lastCutEdgeLeadPoint.LeadInPoint);
                double normalAngle = lineSegmentFragmentFromCurve.LineParam.Angle + 90.0;
                lastCutEdgeLeadPoint.LeadInPoint = CircleHelper.PointOnCircle(lastCutEdgeLeadPoint.LiPointOnShape, leadInLength, normalAngle, isDegrees: true);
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
            double diameter = num * 2.0;
            if (diameter.LessOrEqualsInPrecision4(25.0 * CommonConstants.MMScan))
            {
                leadInRadius = diameter / 4.0;
            }
            return leadInRadius;
        }
    }
}
