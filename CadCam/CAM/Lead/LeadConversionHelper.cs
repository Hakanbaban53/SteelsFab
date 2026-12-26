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
        public static bool ConvertLead(LeadPoint leadPoint, IDrawObject geometry, bool isLeadIn)
        {
            ArgumentNullException.ThrowIfNull(leadPoint);
            if (leadPoint.OriginalDrawObject is not CloseShapeTool contour
                || geometry == null || leadPoint.DrawObjects is not { Count: > 0 } drawObjects)
            {
                return false;
            }
            bool isOuterShape = contour.IsOuterShape;
            CloseShapeTool? closeShapeFromShapes = CloseShapeTool.CreateCloseShapeFromShapes(drawObjects);
            if (closeShapeFromShapes is null)
            {
                return false;
            }
            if (isOuterShape)
            {
                if (leadPoint.IsGeneratedBasedOnNewStrategy)
                {
                    return ConvertLeadByCorner(closeShapeFromShapes, leadPoint, geometry, drawObjects.First(), drawObjects.Last(), isLeadIn);
                }
                IDrawObject secondDrawObject = isLeadIn ? drawObjects.First() : drawObjects.Last();
                return ConvertLeadOnSingleShape(closeShapeFromShapes, leadPoint, geometry, secondDrawObject, isLeadIn);
            }
            return ConvertInnerLead(closeShapeFromShapes, leadPoint, geometry, drawObjects.First(), drawObjects.Last(), isLeadIn);
        }

        public static bool ConvertBevelLead(BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint, BevelLeadPoint bevelLeadPoint, IDrawObject drawObject, bool isLeadIn)
        {
            return BevelLeadConversionHelper.ConvertBevelLead(bevelCloseShapeLeadPoint, bevelLeadPoint, drawObject, isLeadIn);
        }

        public static bool ConvertLastCutLead(LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint, LastCutEdgeLeadPoint lastCutEdgeLeadPoint, IDrawObject drawObject, bool isLeadIn)
        {
            return BevelLeadConversionHelper.ConvertLastCutLead(lastCutCloseShapeLeadPoint, lastCutEdgeLeadPoint, drawObject, isLeadIn);
        }

        public static bool ConvertMicroJointLead(MicroJointCloseShapeLeadPoint microJointCloseShapeLeadPoint, MicroJointLeadPoint microJointLeadPoint, IDrawObject geometry, bool isLeadIn)
        {
            ArgumentNullException.ThrowIfNull(microJointCloseShapeLeadPoint);
            if (microJointCloseShapeLeadPoint.OriginalDrawObject == null)
            {
                return false;
            }
            if (microJointCloseShapeLeadPoint.OriginalDrawObject is not CloseShapeTool closeShapeTool)
            {
                return false;
            }
            Configuration configuration = Configuration.GetConfiguration();
            CloseShapeTool? closeShapeFromLeadPoints = MicroJointHelper.CreateCloseShapeFromLeadPoints(microJointCloseShapeLeadPoint, keepMicroJoints: true);
            ArgumentNullException.ThrowIfNull(microJointLeadPoint);
            if (geometry == null || closeShapeFromLeadPoints == null || microJointLeadPoint.DrawObjects is not { Count: > 0 } drawObjects)
            {
                return false;
            }
            IDrawObject secondDrawObject = isLeadIn ? drawObjects[0] : drawObjects[^1];
            return closeShapeTool.IsOuterShape
                ? ConvertOuterMicroJointLead(closeShapeFromLeadPoints, microJointLeadPoint, geometry, secondDrawObject, configuration, isLeadIn)
                : ConvertInnerMicroJointLead(closeShapeFromLeadPoints, microJointLeadPoint, geometry, secondDrawObject, isLeadIn);
        }

        public static bool ConvertCutEdgeNotCutEdgeLead(CutEdgeNotCutEdgeCloseShapeLeadPoint cutEdgeNotCutEdgeCloseShapeLeadPoint, CutEdgeNotCutEdgeLeadPoint cutEdgeNotCutEdgeLeadPoint, IDrawObject geometry, bool isLeadIn)
        {
            ArgumentNullException.ThrowIfNull(cutEdgeNotCutEdgeCloseShapeLeadPoint);
            if (cutEdgeNotCutEdgeCloseShapeLeadPoint.OriginalDrawObject == null)
            {
                return false;
            }
            if (cutEdgeNotCutEdgeCloseShapeLeadPoint.OriginalDrawObject is not CloseShapeTool closeShapeTool)
            {
                return false;
            }
            Configuration configuration = Configuration.GetConfiguration();
            CloseShapeTool? contour = CutEdgeNotCutEdgeHelper.ToCloseShape(cutEdgeNotCutEdgeCloseShapeLeadPoint);
            ArgumentNullException.ThrowIfNull(cutEdgeNotCutEdgeLeadPoint);
            if (geometry == null || contour == null || cutEdgeNotCutEdgeLeadPoint.DrawObjects is not { Count: > 0 } drawObjects)
            {
                return false;
            }
            IDrawObject secondDrawObject = isLeadIn ? drawObjects[0] : drawObjects[^1];
            bool flag = MicroJointHelper.HasMicroJoint(closeShapeTool);
            return closeShapeTool.IsOuterShape
                ? flag
                    ? ConvertOuterMicroJointLead(contour, cutEdgeNotCutEdgeLeadPoint, geometry, secondDrawObject, configuration, isLeadIn)
                    : ConvertOuterCutEdgeLead(cutEdgeNotCutEdgeLeadPoint, geometry, secondDrawObject, isLeadIn)
                : flag
                ? ConvertInnerMicroJointLead(contour, cutEdgeNotCutEdgeLeadPoint, geometry, secondDrawObject, isLeadIn)
                : ConvertInnerCutEdgeLead(cutEdgeNotCutEdgeLeadPoint, geometry, secondDrawObject, isLeadIn);
        }

        public static bool ConvertCloseShapeLeadUsingManualSettings(LeadPoint leadPoint, IDrawObject geometry, LeadSettings leadSettings, bool isLeadIn, bool isOuterShape, bool keepModified)
        {
            ArgumentNullException.ThrowIfNull(leadPoint);
            ArgumentNullException.ThrowIfNull(leadSettings);
            if (leadPoint.OriginalDrawObject == null || geometry == null || leadPoint.DrawObjects is not { Count: > 0 } drawObjects)
            {
                return false;
            }
            CloseShapeTool? closeShapeFromShapes = CloseShapeTool.CreateCloseShapeFromShapes(drawObjects);
            if (closeShapeFromShapes is null)
            {
                return false;
            }
            IDrawObject secondDrawObject = isLeadIn ? drawObjects.First() : drawObjects.Last();
            return ConvertLeadWithSettings(closeShapeFromShapes, leadPoint, geometry, secondDrawObject, leadSettings, isLeadIn, isOuterShape, keepModified);
        }

        private static bool ConvertLeadByCorner(CloseShapeTool closeShape, LeadPoint leadPoint, IDrawObject firstDrawObject, IDrawObject secondDrawObject, IDrawObject thirdDrawObject, bool isLeadIn)
        {
            if (closeShape != null && leadPoint != null && firstDrawObject != null && secondDrawObject != null && thirdDrawObject != null)
            {
                Configuration configuration = Configuration.GetConfiguration();
                return (secondDrawObject, thirdDrawObject) switch
                {
                    (CurveTool first, CurveTool second) => ConvertLeadBetweenCurves(closeShape, leadPoint, firstDrawObject, first, second, configuration, isLeadIn),
                    (CurveTool curve, LineTool line) => ConvertLeadFromCurveToLine(closeShape, leadPoint, firstDrawObject, curve, line, configuration, isLeadIn),
                    (LineTool line, CurveTool curve) => ConvertLeadFromLineToCurve(closeShape, leadPoint, firstDrawObject, line, curve, configuration, isLeadIn),
                    (LineTool first, LineTool second) => ConvertLeadBetweenLines(leadPoint, firstDrawObject, first, second, configuration, isLeadIn),
                    _ => false
                };
            }
            return false;
        }

        private static bool ConvertLeadBetweenLines(LeadPoint leadPoint, IDrawObject drawObject, LineTool firstLine, LineTool secondLine, Configuration configuration, bool isLeadIn)
        {
            double num = LeadFormulas.GetCuttingOffset(configuration, isOuterLead: true);
            if (drawObject.ObjectType != CommonEnums.EShape.Line)
            {
                if (isLeadIn)
                {
                    leadPoint.IsLeadInAsArcSelected = false;
                    double lineAngle = LineHelper.LineAngle(firstLine.LineParam.StartPoint, firstLine.LineParam.EndPoint);
                    double leadInLength = MeasureLeadChord(drawObject);
                    double oppositeAngle = lineAngle + 180.0;
                    leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadInLength, oppositeAngle, isDegrees: true);
                    leadPoint.LeadInLength = leadInLength;
                    leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LeadInPoint, leadPoint.LiloPointOnShape);
                    UpdatePiercingHole(leadPoint, configuration);
                    return true;
                }
                leadPoint.IsLeadOutAsArcSelected = false;
                double outLineAngle = LineHelper.LineAngle(secondLine.LineParam.StartPoint, secondLine.LineParam.EndPoint);
                double leadOutLength = MeasureLeadChord(drawObject);
                double leadOutDirection = outLineAngle;
                leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength, leadOutDirection, isDegrees: true);
                leadPoint.LeadOutLength = leadOutLength;
                leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, leadPoint.LeadOutPoint);
                return true;
            }
            if (isLeadIn)
            {
                leadPoint.IsLeadInAsArcSelected = true;
                double inLineAngle = LineHelper.LineAngle(firstLine.LineParam.StartPoint, firstLine.LineParam.EndPoint);
                double leadInChord = MeasureLeadChord(drawObject);
                double leadInRadius = 3.0 * num;
                double leadInCircumference = 6.28 * leadInRadius;
                if (leadInChord > leadInCircumference)
                {
                    double extraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(firstLine, leadPoint.Type);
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
            double outBaseLineAngle = LineHelper.LineAngle(secondLine.LineParam.StartPoint, secondLine.LineParam.EndPoint);
            double leadOutChord = MeasureLeadChord(drawObject);
            double leadOutRadius = 3.0 * num;
            double leadOutCircumference = 6.28 * leadOutRadius;
            if (leadOutChord > leadOutCircumference)
            {
                double otherExtraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(secondLine, leadPoint.Type);
                leadOutChord = num + otherExtraOffsetDistance;
            }
            double leadOutSweep = leadOutChord / (Math.PI * 2.0 * leadOutRadius) * 360.0;
            UnitPoint leadOutArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(outBaseLineAngle + 90.0), leadOutRadius, isRounded: false);
            double leadOutAngle = LineHelper.LineAngle(leadOutArcCenterPoint, leadPoint.LiloPointOnShape) + leadOutSweep;
            leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadOutArcCenterPoint, leadOutRadius, leadOutAngle, isDegrees: true);
            leadPoint.LeadOutArcCenterPoint = leadOutArcCenterPoint;
            leadPoint.LeadOutLength = leadOutChord;
            leadPoint.LeadOutRadius = leadOutRadius;
            leadPoint.LeadOutAngle = leadOutAngle;
            return true;
        }

        private static bool ConvertLeadFromLineToCurve(CloseShapeTool closeShape, LeadPoint leadPoint, IDrawObject drawObject, LineTool line, CurveTool curve, Configuration configuration, bool isLeadIn)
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
            else if (drawObject.ObjectType is CommonEnums.EShape.Arc or CommonEnums.EShape.Curve)
            {
                flag = false;
            }
            if (flag)
            {
                if (isLeadIn)
                {
                    leadPoint.IsLeadInAsArcSelected = false;
                    double leadInLength = MeasureLeadChord(drawObject);
                    double lineAngle = LineHelper.LineAngle(line.LineParam.StartPoint, line.LineParam.EndPoint);
                    double oppositeAngle = lineAngle + 180.0;
                    leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadInLength, oppositeAngle, isDegrees: true);
                    leadPoint.LeadInLength = leadInLength;
                    leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, leadPoint.LeadInPoint);
                    UpdatePiercingHole(leadPoint, configuration);
                    return true;
                }
                leadPoint.IsLeadOutAsArcSelected = true;
                double radialAngle = LineHelper.LineAngle(curve.CurveParam.CenterPoint, leadPoint.LiloPointOnShape);
                if (!ArcHelper.IsCurveCenterPointInsideShape(closeShape, curve))
                {
                    radialAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, curve.CurveParam.CenterPoint);
                }
                double leadOutLength = MeasureLeadChord(drawObject);
                double radius = curve.CurveParam.Radius;
                double leadOutCircumference = 6.28 * radius;
                if (leadOutLength > leadOutCircumference)
                {
                    double extraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(line, leadPoint.Type);
                    leadOutLength = (1.5 * num) + extraOffsetDistance;
                }
                double leadOutSweep = leadOutLength / (Math.PI * 2.0 * radius) * 360.0;
                UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(radialAngle), radius, isRounded: false);
                double leadOutAngle = radialAngle + leadOutSweep + 180.0;
                leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint, radius, leadOutAngle, isDegrees: true);
                leadPoint.LeadOutArcCenterPoint = unitPoint;
                leadPoint.LeadOutLength = leadOutLength;
                leadPoint.LeadOutRadius = radius;
                leadPoint.LeadOutAngle = leadOutAngle;
                return true;
            }
            if (isLeadIn)
            {
                leadPoint.IsLeadInAsArcSelected = true;
                double inLineAngle = LineHelper.LineAngle(line.LineParam.StartPoint, line.LineParam.EndPoint);
                double leadInChord = MeasureLeadChord(drawObject);
                double leadInRadius = 3.0 * num;
                double leadInCircumference = 6.28 * leadInRadius;
                if (leadInChord > leadInCircumference)
                {
                    double otherExtraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(line, leadPoint.Type);
                    leadInChord = (2.0 * num) + otherExtraOffsetDistance;
                }
                double leadInSweep = leadInChord / (Math.PI * 2.0 * leadInRadius) * 360.0;
                UnitPoint leadInArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(inLineAngle + 90.0), leadInRadius, isRounded: false);
                double leadInAngle = LineHelper.LineAngle(leadInArcCenterPoint, leadPoint.LiloPointOnShape) - leadInSweep;
                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadInArcCenterPoint, leadInRadius, leadInAngle, isDegrees: true);
                leadPoint.LeadInArcCenterPoint = leadInArcCenterPoint;
                leadPoint.LeadInLength = leadInChord;
                leadPoint.LeadInRadius = leadInRadius;
                leadPoint.LeadInAngle = leadInAngle;
                UpdatePiercingHole(leadPoint, configuration);
                return true;
            }
            leadPoint.IsLeadOutAsArcSelected = false;
            double newOutLength = MeasureLeadChord(drawObject);
            double newOutAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, leadPoint.LeadOutPoint);
            double leadOutDirection = newOutAngle;
            leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, newOutLength, leadOutDirection, isDegrees: true);
            leadPoint.LeadOutLength = newOutLength;
            leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LeadOutPoint, leadPoint.LiloPointOnShape);
            return true;
        }

        private static bool ConvertLeadFromCurveToLine(CloseShapeTool closeShape, LeadPoint leadPoint, IDrawObject drawObject, CurveTool curve, LineTool line, Configuration configuration, bool isLeadIn)
        {
            bool flag = true;
            double num = LeadFormulas.GetCuttingOffset(configuration, isOuterLead: true);
            if (isLeadIn)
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
                if (isLeadIn)
                {
                    leadPoint.IsLeadInAsArcSelected = true;
                    double leadInLength = MeasureLeadChord(drawObject);
                    double radius = curve.CurveParam.Radius;
                    double leadInCircumference = 6.28 * radius;
                    if (leadInLength > leadInCircumference)
                    {
                        double extraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(curve, leadPoint.Type);
                        leadInLength = (2.0 * num) + extraOffsetDistance;
                    }
                    double radialAngle = LineHelper.LineAngle(curve.CurveParam.CenterPoint, leadPoint.LiloPointOnShape);
                    if (!ArcHelper.IsCurveCenterPointInsideShape(closeShape, curve))
                    {
                        radialAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, curve.CurveParam.CenterPoint);
                    }
                    double leadInSweep = leadInLength / (Math.PI * 2.0 * radius) * 360.0;
                    UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(radialAngle), radius, isRounded: false);
                    double leadInAngle = radialAngle - leadInSweep + 180.0;
                    leadPoint.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, radius, leadInAngle, isDegrees: true);
                    leadPoint.LeadInArcCenterPoint = unitPoint;
                    leadPoint.LeadInLength = leadInLength;
                    leadPoint.LeadInRadius = radius;
                    leadPoint.LeadInAngle = leadInAngle;
                    UpdatePiercingHole(leadPoint, configuration);
                    return true;
                }
                leadPoint.IsLeadOutAsArcSelected = false;
                double leadOutLength = MeasureLeadChord(drawObject);
                double lineAngle = LineHelper.LineAngle(line.LineParam.StartPoint, line.LineParam.EndPoint);
                leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength, lineAngle, isDegrees: true);
                leadPoint.LeadOutLength = leadOutLength;
                leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, leadPoint.LeadOutPoint);
                return true;
            }
            if (isLeadIn)
            {
                leadPoint.IsLeadInAsArcSelected = false;
                double newInLength = MeasureLeadChord(drawObject);
                double newInAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, leadPoint.LeadInPoint);
                double leadInDirection = newInAngle;
                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, newInLength, leadInDirection, isDegrees: true);
                leadPoint.LeadInLength = newInLength;
                leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LeadInPoint, leadPoint.LiloPointOnShape);
                UpdatePiercingHole(leadPoint, configuration);
                return true;
            }
            leadPoint.IsLeadOutAsArcSelected = true;
            double outLineAngle = LineHelper.LineAngle(line.LineParam.StartPoint, line.LineParam.EndPoint);
            double leadOutChord = MeasureLeadChord(drawObject);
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

        private static bool ConvertLeadBetweenCurves(CloseShapeTool closeShape, LeadPoint leadPoint, IDrawObject drawObject, CurveTool firstCurve, CurveTool secondCurve, Configuration configuration, bool isLeadIn)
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
                    leadPoint.IsLeadInAsArcSelected = true;
                    double leadInLength = MeasureLeadChord(drawObject);
                    double leadInRadius = leadInLength * 5.0 / 6.28;
                    double inRadialAngle = LineHelper.LineAngle(firstCurve.CurveParam.CenterPoint, leadPoint.LiloPointOnShape);
                    if (!ArcHelper.IsCurveCenterPointInsideShape(closeShape, firstCurve))
                    {
                        inRadialAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, firstCurve.CurveParam.CenterPoint);
                    }
                    double leadInSweep = leadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
                    UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(inRadialAngle), leadInRadius, isRounded: false);
                    double leadInAngle = inRadialAngle - leadInSweep + 180.0;
                    leadPoint.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadInRadius, leadInAngle, isDegrees: true);
                    leadPoint.LeadInArcCenterPoint = unitPoint;
                    leadPoint.LeadInLength = leadInLength;
                    leadPoint.LeadInRadius = leadInRadius;
                    leadPoint.LeadInAngle = leadInAngle;
                    UpdatePiercingHole(leadPoint, configuration);
                    return true;
                }
                leadPoint.IsLeadOutAsArcSelected = true;
                double leadOutLength = MeasureLeadChord(drawObject);
                double leadOutRadius = 3.0 * num;
                double leadOutCircumference = 6.28 * leadOutRadius;
                if (leadOutLength > leadOutCircumference)
                {
                    double extraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(secondCurve, leadPoint.Type);
                    leadOutLength = (1.5 * num) + extraOffsetDistance;
                }
                double outRadialAngle = LineHelper.LineAngle(secondCurve.CurveParam.CenterPoint, leadPoint.LiloPointOnShape);
                if (!ArcHelper.IsCurveCenterPointInsideShape(closeShape, secondCurve))
                {
                    outRadialAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, secondCurve.CurveParam.CenterPoint);
                }
                double leadOutSweep = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                UnitPoint leadOutArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(outRadialAngle), leadOutRadius, isRounded: false);
                double leadOutAngle = outRadialAngle + leadOutSweep + 180.0;
                leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadOutArcCenterPoint, leadOutRadius, leadOutAngle, isDegrees: true);
                leadPoint.LeadOutArcCenterPoint = leadOutArcCenterPoint;
                leadPoint.LeadOutLength = leadOutLength;
                leadPoint.LeadOutRadius = leadOutRadius;
                leadPoint.LeadOutAngle = leadOutAngle;
                return true;
            }
            if (isLeadIn)
            {
                leadPoint.IsLeadInAsArcSelected = false;
                double newInLength = MeasureLeadChord(drawObject);
                double newInAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, leadPoint.LeadInPoint);
                double leadInDirection = newInAngle;
                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, newInLength, leadInDirection, isDegrees: true);
                leadPoint.LeadInLength = newInLength;
                leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LeadInPoint, leadPoint.LiloPointOnShape);
                UpdatePiercingHole(leadPoint, configuration);
                return true;
            }
            leadPoint.IsLeadOutAsArcSelected = false;
            double newOutLength = MeasureLeadChord(drawObject);
            double newOutAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, leadPoint.LeadOutPoint);
            double leadOutDirection = newOutAngle;
            leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, newOutLength, leadOutDirection, isDegrees: true);
            leadPoint.LeadOutLength = newOutLength;
            leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LeadOutPoint, leadPoint.LiloPointOnShape);
            return true;
        }

        private static bool ConvertLeadOnSingleShape(CloseShapeTool closeShape, LeadPoint leadPoint, IDrawObject firstDrawObject, IDrawObject secondDrawObject, bool isLeadIn)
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
                if (isLeadIn)
                {
                    leadPoint.IsLeadInAsArcSelected = true;
                    double leadInLength = MeasureLeadChord(firstDrawObject);
                    double leadInRadius = leadInLength * 5.0 / 6.28;
                    if (leadInLength != 0.0 && leadInRadius != 0.0)
                    {
                        if (secondDrawObject is LineTool lineEdge)
                        {
                            double leadInSweep = leadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
                            UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(lineEdge.LineParam.Angle + 90.0), leadInRadius, isRounded: false);
                            double directionAngle = LineHelper.LineAngle(unitPoint, leadPoint.LiloPointOnShape);
                            double startAngle = directionAngle - leadInSweep;
                            leadPoint.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadInRadius, startAngle, isDegrees: true);
                            leadPoint.LeadInArcCenterPoint = unitPoint;
                            leadPoint.LeadInLength = leadInLength;
                            leadPoint.LeadInRadius = leadInRadius;
                        }
                        else if (secondDrawObject.ObjectType == CommonEnums.EShape.Curve)
                        {
                            CurveParameter curveParam = ((CurveTool)secondDrawObject).CurveParam;
                            double radialAngle = LineHelper.LineAngle(curveParam.CenterPoint, leadPoint.LiloPointOnShape);
                            double transitionBevelOffset = BevelShapeHelper.GetTransitionBevelOffset(secondDrawObject);
                            UnitPoint probePoint = HitUtil.LineEndpointFloating(curveParam.CenterPoint, ConversionHelper.DegressToRadians(radialAngle), curveParam.Radius + transitionBevelOffset + CommonConstants.MMScan, roundToWhole: false);
                            if (closeShape.IsPointInside(probePoint))
                            {
                                radialAngle += 180.0;
                            }
                            double holeInSweep = leadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
                            UnitPoint leadInArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(radialAngle), leadInRadius, isRounded: false);
                            double holeInAngle = radialAngle - holeInSweep + 180.0;
                            leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadInArcCenterPoint, leadInRadius, holeInAngle, isDegrees: true);
                            leadPoint.LeadInArcCenterPoint = leadInArcCenterPoint;
                            leadPoint.LeadInLength = leadInLength;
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
                double leadOutCircumference = 6.28 * leadOutRadius;
                if (leadChord > leadOutCircumference)
                {
                    double extraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(secondDrawObject, leadPoint.Type);
                    leadChord = (1.5 * num) + extraOffsetDistance;
                }
                if (leadChord != 0.0 && leadOutRadius != 0.0)
                {
                    if (secondDrawObject is LineTool lineEdge)
                    {
                        double leadOutSweep = leadChord / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                        UnitPoint leadOutArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(lineEdge.LineParam.Angle + 90.0), leadOutRadius, isRounded: false);
                        double outDirectionAngle = LineHelper.LineAngle(leadOutArcCenterPoint, leadPoint.LiloPointOnShape);
                        double endAngle = outDirectionAngle + leadOutSweep;
                        leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadOutArcCenterPoint, leadOutRadius, endAngle, isDegrees: true);
                        leadPoint.LeadOutArcCenterPoint = leadOutArcCenterPoint;
                        leadPoint.LeadOutRadius = leadOutRadius;
                    }
                    else if (secondDrawObject.ObjectType == CommonEnums.EShape.Curve)
                    {
                        CurveParameter otherCurveParam = ((CurveTool)secondDrawObject).CurveParam;
                        double outRadialAngle = LineHelper.LineAngle(otherCurveParam.CenterPoint, leadPoint.LiloPointOnShape);
                        double transitionOffset = BevelShapeHelper.GetTransitionBevelOffset(secondDrawObject);
                        UnitPoint otherUnitPoint = HitUtil.LineEndpointFloating(otherCurveParam.CenterPoint, ConversionHelper.DegressToRadians(outRadialAngle), otherCurveParam.Radius + transitionOffset + CommonConstants.MMScan, roundToWhole: false);
                        if (closeShape.IsPointInside(otherUnitPoint))
                        {
                            outRadialAngle += 180.0;
                        }
                        double holeOutSweep = leadChord / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                        UnitPoint otherLeadOutArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(outRadialAngle), leadOutRadius, isRounded: false);
                        double holeOutAngle = outRadialAngle + holeOutSweep + 180.0;
                        leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(otherLeadOutArcCenterPoint, leadOutRadius, holeOutAngle, isDegrees: true);
                        leadPoint.LeadOutArcCenterPoint = otherLeadOutArcCenterPoint;
                        leadPoint.LeadOutRadius = leadOutRadius;
                    }
                    return true;
                }
                leadPoint.LeadOutPoint = leadPoint.LiloPointOnShape;
                leadPoint.LeadOutArcCenterPoint = leadPoint.LiloPointOnShape;
                return true;
            }
            if (isLeadIn)
            {
                leadPoint.IsLeadInAsArcSelected = false;
                double newInLength = MeasureLeadChord(firstDrawObject);
                double newInAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, leadPoint.LeadInPoint);
                double leadInDirection = newInAngle;
                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, newInLength, leadInDirection, isDegrees: true);
                leadPoint.LeadInLength = newInLength;
                leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LeadInPoint, leadPoint.LiloPointOnShape);
                UpdatePiercingHole(leadPoint, configuration);
                return true;
            }
            leadPoint.IsLeadOutAsArcSelected = false;
            double leadOutLength = MeasureLeadChord(firstDrawObject);
            double newOutAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, leadPoint.LeadOutPoint);
            double leadOutDirection = newOutAngle;
            leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength, leadOutDirection, isDegrees: true);
            leadPoint.LeadOutLength = leadOutLength;
            leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LeadOutPoint, leadPoint.LiloPointOnShape);
            return true;
        }

        private static bool ConvertInnerLead(CloseShapeTool? closeShape, LeadPoint leadPoint, IDrawObject firstDrawObject, IDrawObject firstSecondDrawObject, IDrawObject secondSecondDrawObject, bool isLeadIn)
        {
            if (closeShape != null && leadPoint != null && firstDrawObject != null && firstSecondDrawObject != null && secondSecondDrawObject != null)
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
                            double leadInLength = MeasureLeadChord(firstDrawObject);
                            double leadInRadius = 3.0 * num;
                            leadInRadius = LimitArcRadiusForSmallHole(leadInRadius, curveTool);
                            double leadInCircumference = 6.28 * leadInRadius;
                            if (leadInLength > leadInCircumference)
                            {
                                double otherExtraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(secondDrawObject, leadPoint.Type);
                                leadInLength = (leadInRadius * 2.0 * 3.14 / 5.0) + otherExtraOffsetDistance;
                            }
                            double radialAngle = LineHelper.LineAngle(curveTool.CurveParam.CenterPoint, leadPoint.LiloPointOnShape);
                            if (!closeShape.IsPointInside(curveTool.CurveParam.CenterPoint))
                            {
                                radialAngle += 180.0;
                            }
                            leadPoint.LeadInRadius = leadInRadius;
                            leadPoint.LeadInLength = leadInLength;
                            bool isPlacementValid = true;
                            while (leadInLength != 0.0 && leadInRadius != 0.0)
                            {
                                double leadInSweep = leadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
                                UnitPoint leadInArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(radialAngle + 180.0), leadInRadius, isRounded: false);
                                double startAngle = radialAngle - leadInSweep;
                                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadInArcCenterPoint, leadInRadius, startAngle, isDegrees: true);
                                leadPoint.LeadInArcCenterPoint = leadInArcCenterPoint;
                                leadPoint.LeadInRadius = leadInRadius;
                                if (!closeShape.IsLeadPointValid(leadPoint.LeadInPoint, leadPoint.IsOuterLead) && isPlacementValid)
                                {
                                    radialAngle += 180.0;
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
                        leadPoint.IsLeadInAsArcSelected = false;
                        double newInLength = MeasureLeadChord(firstDrawObject);
                        double newInAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, leadPoint.LeadInPoint);
                        double leadInDirection = newInAngle;
                        leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, newInLength, leadInDirection, isDegrees: true);
                        leadPoint.LeadInLength = newInLength;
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
                            double offsetBy = 3.0 * num;
                            double holeCircumference = 6.28 * offsetBy;
                            if (leadChord > holeCircumference)
                            {
                                double extraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(secondDrawObject, leadPoint.Type);
                                leadChord = (offsetBy * 2.0 * 3.14 / 5.0) + extraOffsetDistance;
                            }
                            double lineAngle = LineHelper.LineAngle(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint);
                            double lineSweep = leadChord / (Math.PI * 2.0 * offsetBy) * 360.0;
                            UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(lineAngle + 90.0), offsetBy, isRounded: false);
                            double directionAngle = LineHelper.LineAngle(unitPoint, leadPoint.LiloPointOnShape);
                            if (leadChord != 0.0 && offsetBy != 0.0)
                            {
                                double lineStartAngle = directionAngle - lineSweep;
                                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, offsetBy, lineStartAngle, isDegrees: true);
                                leadPoint.LeadInArcCenterPoint = unitPoint;
                                leadPoint.LeadInRadius = offsetBy;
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
                        double shortLeadLength = MeasureLeadChord(firstDrawObject);
                        double shortLeadAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, leadPoint.LeadInPoint);
                        double shortLeadDirection = shortLeadAngle;
                        leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, shortLeadLength, shortLeadDirection, isDegrees: true);
                        leadPoint.LeadInLength = shortLeadLength;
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
                            double leadOutLength = MeasureLeadChord(firstDrawObject);
                            double keptOutAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, leadPoint.LeadOutPoint);
                            double keptOutDirection = keptOutAngle;
                            leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength, keptOutDirection, isDegrees: true);
                            leadPoint.LeadOutLength = leadOutLength;
                            leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LeadOutPoint, leadPoint.LiloPointOnShape);
                            return true;
                        }
                        leadPoint.IsLeadOutAsArcSelected = true;
                        CurveTool curveTool = curve;
                        double leadOutChord = MeasureLeadChord(firstDrawObject);
                        double leadOutRadius = 3.0 * num;
                        leadOutRadius = LimitArcRadiusForSmallHole(leadOutRadius, curveTool);
                        double leadOutCircumference = 6.28 * leadOutRadius;
                        if (leadOutChord > leadOutCircumference)
                        {
                            leadOutChord = CommonConstants.MMScan;
                        }
                        double radialAngle = LineHelper.LineAngle(curveTool.CurveParam.CenterPoint, leadPoint.LiloPointOnShape);
                        if (!closeShape.IsPointInside(curveTool.CurveParam.CenterPoint))
                        {
                            radialAngle += 180.0;
                        }
                        leadPoint.LeadOutRadius = leadOutRadius;
                        leadPoint.LeadOutLength = leadOutChord;
                        bool isPlacementValid = true;
                        while (leadOutChord != 0.0 && leadOutRadius != 0.0)
                        {
                            double leadOutSweep = leadOutChord / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                            UnitPoint leadOutArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(radialAngle + 180.0), leadOutRadius, isRounded: false);
                            double endAngle = radialAngle + leadOutSweep;
                            leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadOutArcCenterPoint, leadOutRadius, endAngle, isDegrees: true);
                            leadPoint.LeadOutArcCenterPoint = leadOutArcCenterPoint;
                            leadPoint.LeadOutRadius = leadOutRadius;
                            leadPoint.LeadOutLength = leadOutChord;
                            if (!closeShape.IsLeadPointValid(leadPoint.LeadInPoint, leadPoint.IsOuterLead) && isPlacementValid)
                            {
                                radialAngle += 180.0;
                                isPlacementValid = false;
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
                            double newOutLength = MeasureLeadChord(firstDrawObject);
                            double newOutAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, leadPoint.LeadOutPoint);
                            double leadOutDirection = newOutAngle;
                            leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, newOutLength, leadOutDirection, isDegrees: true);
                            leadPoint.LeadOutLength = newOutLength;
                            leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LeadOutPoint, leadPoint.LiloPointOnShape);
                            return true;
                        }
                        leadPoint.IsLeadOutAsArcSelected = true;
                        double holeChord = MeasureLeadChord(firstDrawObject);
                        double offsetBy = 3.0 * num;
                        double holeCircumference = 6.28 * offsetBy;
                        if (holeChord > holeCircumference)
                        {
                            holeChord = CommonConstants.MMScan;
                        }
                        double lineAngle = LineHelper.LineAngle(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint);
                        double lineSweep = holeChord / (Math.PI * 2.0 * offsetBy) * 360.0;
                        UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(lineAngle + 90.0), offsetBy, isRounded: false);
                        double directionAngle = LineHelper.LineAngle(unitPoint, leadPoint.LiloPointOnShape);
                        if (holeChord != 0.0 && offsetBy != 0.0)
                        {
                            double lineEndAngle = directionAngle + lineSweep;
                            leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint, offsetBy, lineEndAngle, isDegrees: true);
                            leadPoint.LeadOutArcCenterPoint = unitPoint;
                            leadPoint.LeadOutRadius = offsetBy;
                            leadPoint.LeadOutLength = holeChord;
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

        private static bool ConvertOuterMicroJointLead(CloseShapeTool closeShape, LeadPoint leadPoint, IDrawObject firstDrawObject, IDrawObject secondDrawObject, Configuration configuration, bool isLeadIn)
        {
            double num = LeadFormulas.GetCuttingOffset(configuration, isOuterLead: true);
            bool flag = true;
            if (firstDrawObject.ObjectType == CommonEnums.EShape.Line)
            {
                flag = false;
            }
            if (flag)
            {
                if (isLeadIn)
                {
                    leadPoint.IsLeadInAsArcSelected = false;
                    double inShapeAngle = 0.0;
                    if (secondDrawObject is LineTool lineEdge)
                    {
                        inShapeAngle = ShapeHelper.GetShapeAngle(lineEdge);
                    }
                    else if (secondDrawObject.ObjectType == CommonEnums.EShape.Curve)
                    {
                        LineTool lineSegmentFragmentFromCurve = ShapeHelper.GetLineSegmentFragmentFromCurve((CurveTool)secondDrawObject, atStart: true);
                        inShapeAngle = lineSegmentFragmentFromCurve.LineParam.Angle;
                    }
                    double inNormalAngle = inShapeAngle + 90.0;
                    double leadInLength = MeasureLeadChord(firstDrawObject);
                    leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiPointOnShape, leadInLength, inNormalAngle, isDegrees: true);
                    leadPoint.LeadInLength = leadInLength;
                    leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LeadInPoint, leadPoint.LiloPointOnShape);
                    UpdatePiercingHole(leadPoint, configuration);
                    return true;
                }
                leadPoint.IsLeadOutAsArcSelected = false;
                double outShapeAngle = 0.0;
                if (secondDrawObject.ObjectType == CommonEnums.EShape.Line)
                {
                    outShapeAngle = ShapeHelper.GetShapeAngle(secondDrawObject);
                }
                else if (secondDrawObject.ObjectType == CommonEnums.EShape.Curve)
                {
                    LineTool otherLineSegmentFragmentFromCurve = ShapeHelper.GetLineSegmentFragmentFromCurve((CurveTool)secondDrawObject, atStart: false);
                    outShapeAngle = otherLineSegmentFragmentFromCurve.LineParam.Angle;
                }
                double outNormalAngle = outShapeAngle + 180.0 - 90.0;
                double leadOutLength = MeasureLeadChord(firstDrawObject);
                leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LoPointOnShape, leadOutLength, outNormalAngle, isDegrees: true);
                leadPoint.LeadOutLength = leadOutLength;
                leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LoPointOnShape, leadPoint.LeadOutPoint);
                return true;
            }
            if (isLeadIn)
            {
                leadPoint.IsLeadInAsArcSelected = true;
                double leadInChord = MeasureLeadChord(firstDrawObject);
                double leadInRadius = leadInChord * 5.0 / 6.28;
                if (leadInChord != 0.0 && leadInRadius != 0.0)
                {
                    if (secondDrawObject is LineTool leadInEdge)
                    {
                        double leadInSweep = leadInChord / (Math.PI * 2.0 * leadInRadius) * 360.0;
                        UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint.LiPointOnShape, ConversionHelper.DegressToRadians(leadInEdge.LineParam.Angle + 90.0), leadInRadius, isRounded: false);
                        double directionAngle = LineHelper.LineAngle(unitPoint, leadPoint.LiPointOnShape);
                        double startAngle = directionAngle - leadInSweep;
                        leadPoint.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadInRadius, startAngle, isDegrees: true);
                        leadPoint.LeadInArcCenterPoint = unitPoint;
                        leadPoint.LeadInLength = leadInChord;
                        leadPoint.LeadInRadius = leadInRadius;
                    }
                    else if (secondDrawObject.ObjectType == CommonEnums.EShape.Curve)
                    {
                        CurveParameter curveParam = ((CurveTool)secondDrawObject).CurveParam;
                        double radialAngle = LineHelper.LineAngle(curveParam.CenterPoint, leadPoint.LiPointOnShape);
                        double transitionBevelOffset = BevelShapeHelper.GetTransitionBevelOffset(secondDrawObject);
                        UnitPoint probePoint = HitUtil.LineEndpointFloating(curveParam.CenterPoint, ConversionHelper.DegressToRadians(radialAngle), curveParam.Radius + transitionBevelOffset + CommonConstants.MMScan, roundToWhole: false);
                        if (closeShape.IsPointInside(probePoint))
                        {
                            radialAngle += 180.0;
                        }
                        double holeInSweep = leadInChord / (Math.PI * 2.0 * leadInRadius) * 360.0;
                        UnitPoint leadInArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LiPointOnShape, ConversionHelper.DegressToRadians(radialAngle), leadInRadius, isRounded: false);
                        double holeInAngle = radialAngle - holeInSweep + 180.0;
                        leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadInArcCenterPoint, leadInRadius, holeInAngle, isDegrees: true);
                        leadPoint.LeadInArcCenterPoint = leadInArcCenterPoint;
                        leadPoint.LeadInLength = leadInChord;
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
            double leadOutChord = MeasureLeadChord(firstDrawObject);
            double leadOutRadius = 3.0 * num;
            double leadOutCircumference = 6.28 * leadOutRadius;
            if (leadOutChord > leadOutCircumference)
            {
                double extraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(secondDrawObject, leadPoint.Type);
                leadOutChord = (1.5 * num) + extraOffsetDistance;
            }
            if (leadOutChord != 0.0 && leadOutRadius != 0.0)
            {
                if (secondDrawObject is LineTool lineEdge)
                {
                    double leadOutSweep = leadOutChord / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                    UnitPoint leadOutArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LoPointOnShape, ConversionHelper.DegressToRadians(lineEdge.LineParam.Angle + 90.0), leadOutRadius, isRounded: false);
                    double outDirectionAngle = LineHelper.LineAngle(leadOutArcCenterPoint, leadPoint.LoPointOnShape);
                    double endAngle = outDirectionAngle + leadOutSweep;
                    leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadOutArcCenterPoint, leadOutRadius, endAngle, isDegrees: true);
                    leadPoint.LeadOutArcCenterPoint = leadOutArcCenterPoint;
                    leadPoint.LeadOutLength = leadOutChord;
                    leadPoint.LeadOutRadius = leadOutRadius;
                }
                else if (secondDrawObject.ObjectType == CommonEnums.EShape.Curve)
                {
                    CurveParameter otherCurveParam = ((CurveTool)secondDrawObject).CurveParam;
                    double outRadialAngle = LineHelper.LineAngle(otherCurveParam.CenterPoint, leadPoint.LoPointOnShape);
                    double transitionOffset = BevelShapeHelper.GetTransitionBevelOffset(secondDrawObject);
                    UnitPoint otherUnitPoint = HitUtil.LineEndpointFloating(otherCurveParam.CenterPoint, ConversionHelper.DegressToRadians(outRadialAngle), otherCurveParam.Radius + transitionOffset + CommonConstants.MMScan, roundToWhole: false);
                    if (closeShape.IsPointInside(otherUnitPoint))
                    {
                        outRadialAngle += 180.0;
                    }
                    double holeOutSweep = leadOutChord / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                    UnitPoint otherLeadOutArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LoPointOnShape, ConversionHelper.DegressToRadians(outRadialAngle), leadOutRadius, isRounded: false);
                    double holeOutAngle = outRadialAngle + holeOutSweep + 180.0;
                    leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(otherLeadOutArcCenterPoint, leadOutRadius, holeOutAngle, isDegrees: true);
                    leadPoint.LeadOutArcCenterPoint = otherLeadOutArcCenterPoint;
                    leadPoint.LeadOutLength = leadOutChord;
                    leadPoint.LeadOutRadius = leadOutRadius;
                }
                return true;
            }
            leadPoint.LeadOutPoint = leadPoint.LoPointOnShape;
            leadPoint.LeadOutArcCenterPoint = leadPoint.LoPointOnShape;
            return true;
        }

        private static bool ConvertInnerMicroJointLead(CloseShapeTool? closeShape, LeadPoint? leadPoint, IDrawObject? firstDrawObject, IDrawObject? secondDrawObject, bool isLeadIn)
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
            return isLeadIn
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
                            double leadInLength = MeasureLeadChord(firstDrawObject);
                            LineTool lineSegmentFragmentFromCurve = ShapeHelper.GetLineSegmentFragmentFromCurve(curve, atStart: true);
                            double angle = lineSegmentFragmentFromCurve.LineParam.Angle;
                            double normalAngle = angle + 90.0;
                            leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiPointOnShape, leadInLength, normalAngle, isDegrees: true);
                            leadPoint.LeadInLength = leadInLength;
                            leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LeadInPoint, leadPoint.LiPointOnShape);
                            UpdatePiercingHole(leadPoint, configuration);
                            return true;
                        }
                        leadPoint.IsLeadInAsArcSelected = true;
                        CurveTool curveTool = curve;
                        double leadInChord = MeasureLeadChord(firstDrawObject);
                        double leadInRadius = leadInChord * 5.0 / 6.28;
                        leadInRadius = LimitArcRadiusForSmallHole(leadInRadius, curveTool);
                        double radialAngle = LineHelper.LineAngle(curveTool.CurveParam.CenterPoint, leadPoint.LiPointOnShape);
                        if (!closeShape.IsPointInside(curveTool.CurveParam.CenterPoint))
                        {
                            radialAngle += 180.0;
                        }
                        leadPoint.LeadInRadius = leadInRadius;
                        leadPoint.LeadInLength = leadInChord;
                        bool isPlacementValid = true;
                        while (leadInChord != 0.0 && leadInRadius != 0.0)
                        {
                            double leadInSweep = leadInChord / (Math.PI * 2.0 * leadInRadius) * 360.0;
                            UnitPoint leadInArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LiPointOnShape, ConversionHelper.DegressToRadians(radialAngle + 180.0), leadInRadius, isRounded: false);
                            double startAngle = radialAngle - leadInSweep;
                            leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadInArcCenterPoint, leadInRadius, startAngle, isDegrees: true);
                            leadPoint.LeadInArcCenterPoint = leadInArcCenterPoint;
                            leadPoint.LeadInRadius = leadInRadius;
                            leadPoint.LeadInLength = leadInChord;
                            if (!closeShape.IsLeadPointValid(leadPoint.LeadInPoint, leadPoint.IsOuterLead) && isPlacementValid)
                            {
                                radialAngle += 180.0;
                                isPlacementValid = false;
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
                            double fallbackAngle = shapeAngle + 90.0;
                            leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiPointOnShape, num, fallbackAngle, isDegrees: true);
                            leadPoint.LeadInLength = num;
                            leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LeadInPoint, leadPoint.LiloPointOnShape);
                            UpdatePiercingHole(leadPoint, configuration);
                            return true;
                        }
                        leadPoint.IsLeadInAsArcSelected = true;
                        double holeChord = MeasureLeadChord(firstDrawObject);
                        double offsetBy = holeChord * 5.0 / 6.28;
                        double lineAngle = LineHelper.LineAngle(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint);
                        double lineSweep = holeChord / (Math.PI * 2.0 * offsetBy) * 360.0;
                        UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint.LiPointOnShape, ConversionHelper.DegressToRadians(lineAngle + 90.0), offsetBy, isRounded: false);
                        double directionAngle = LineHelper.LineAngle(unitPoint, leadPoint.LiPointOnShape);
                        if (holeChord != 0.0 && offsetBy != 0.0)
                        {
                            double lineStartAngle = directionAngle - lineSweep;
                            leadPoint.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, offsetBy, lineStartAngle, isDegrees: true);
                            leadPoint.LeadInArcCenterPoint = unitPoint;
                            leadPoint.LeadInRadius = offsetBy;
                            leadPoint.LeadInLength = holeChord;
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
                            double leadOutLength = MeasureLeadChord(firstDrawObject);
                            LineTool lineSegmentFragmentFromCurve = ShapeHelper.GetLineSegmentFragmentFromCurve(curve, atStart: false);
                            double angle = lineSegmentFragmentFromCurve.LineParam.Angle;
                            double normalAngle = angle + 180.0 - 90.0;
                            leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LoPointOnShape, leadOutLength, normalAngle, isDegrees: true);
                            leadPoint.LeadOutLength = leadOutLength;
                            leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LoPointOnShape, leadPoint.LeadOutPoint);
                            return true;
                        }
                        leadPoint.IsLeadOutAsArcSelected = true;
                        CurveTool curveTool = curve;
                        double leadOutChord = MeasureLeadChord(firstDrawObject);
                        double leadOutRadius = 3.0 * num;
                        leadOutRadius = LimitArcRadiusForSmallHole(leadOutRadius, curveTool);
                        double leadOutCircumference = 6.28 * leadOutRadius;
                        if (leadOutChord > leadOutCircumference)
                        {
                            leadOutChord = CommonConstants.MMScan;
                        }
                        double radialAngle = LineHelper.LineAngle(curveTool.CurveParam.CenterPoint, leadPoint.LoPointOnShape);
                        if (!closeShape.IsPointInside(curveTool.CurveParam.CenterPoint))
                        {
                            radialAngle += 180.0;
                        }
                        leadPoint.LeadOutRadius = leadOutRadius;
                        leadPoint.LeadOutLength = leadOutChord;
                        bool isPlacementValid = true;
                        while (leadOutChord != 0.0 && leadOutRadius != 0.0)
                        {
                            double leadOutSweep = leadOutChord / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                            UnitPoint leadOutArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LoPointOnShape, ConversionHelper.DegressToRadians(radialAngle + 180.0), leadOutRadius, isRounded: false);
                            double endAngle = radialAngle + leadOutSweep;
                            leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadOutArcCenterPoint, leadOutRadius, endAngle, isDegrees: true);
                            leadPoint.LeadOutArcCenterPoint = leadOutArcCenterPoint;
                            leadPoint.LeadOutRadius = leadOutRadius;
                            leadPoint.LeadOutLength = leadOutChord;
                            if (!closeShape.IsLeadPointValid(leadPoint.LeadInPoint, leadPoint.IsOuterLead) && isPlacementValid)
                            {
                                radialAngle += 180.0;
                                isPlacementValid = false;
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
                            double newOutLength = MeasureLeadChord(firstDrawObject);
                            double shapeAngle = ShapeHelper.GetShapeAngle(secondDrawObject);
                            double fallbackAngle = shapeAngle + 180.0 - 90.0;
                            leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LoPointOnShape, newOutLength, fallbackAngle, isDegrees: true);
                            leadPoint.LeadOutLength = newOutLength;
                            leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LoPointOnShape, leadPoint.LeadOutPoint);
                            return true;
                        }
                        leadPoint.IsLeadOutAsArcSelected = true;
                        double holeChord = MeasureLeadChord(firstDrawObject);
                        double offsetBy = 3.0 * num;
                        double holeCircumference = 6.28 * offsetBy;
                        if (holeChord > holeCircumference)
                        {
                            holeChord = CommonConstants.MMScan;
                        }
                        double lineAngle = LineHelper.LineAngle(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint);
                        double lineSweep = holeChord / (Math.PI * 2.0 * offsetBy) * 360.0;
                        UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint.LoPointOnShape, ConversionHelper.DegressToRadians(lineAngle + 90.0), offsetBy, isRounded: false);
                        double directionAngle = LineHelper.LineAngle(unitPoint, leadPoint.LoPointOnShape);
                        if (holeChord != 0.0 && offsetBy != 0.0)
                        {
                            double lineEndAngle = directionAngle + lineSweep;
                            leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint, offsetBy, lineEndAngle, isDegrees: true);
                            leadPoint.LeadOutArcCenterPoint = unitPoint;
                            leadPoint.LeadOutRadius = offsetBy;
                            leadPoint.LeadOutLength = holeChord;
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

        private static bool ConvertLeadWithSettings(CloseShapeTool closeShape, LeadPoint leadPoint, IDrawObject firstDrawObject, IDrawObject secondDrawObject, LeadSettings leadSettings, bool isLeadIn, bool isOuterShape, bool keepModified)
        {
            Configuration configuration = Configuration.GetConfiguration();
            if (isLeadIn)
            {
                if (firstDrawObject is LineTool lineTool)
                {
                    double outerLeadInArcLength = leadSettings.OuterLeadInArcLength;
                    double num = leadSettings.OuterLeadInArcRadius;
                    if (!isOuterShape)
                    {
                        outerLeadInArcLength = leadSettings.InnerLeadInArcLength;
                        num = leadSettings.InnerLeadInArcRadius;
                    }
                    if (keepModified)
                    {
                        double inCircumference = 6.28 * num;
                        double length = lineTool.LineParam.Length;
                        if (length < inCircumference)
                        {
                            outerLeadInArcLength = length;
                        }
                    }
                    return PlaceArcLeadIn(closeShape, leadPoint, secondDrawObject, outerLeadInArcLength, num, isOuterShape, configuration);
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
                    if (keepModified)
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
                    if (keepModified)
                    {
                        double outCircumference = 6.28 * outerLeadOutArcRadius;
                        double otherLength = line.LineParam.Length;
                        if (otherLength < outCircumference)
                        {
                            outerLeadOutArcLength = otherLength;
                        }
                    }
                    return PlaceArcLeadOut(closeShape, leadPoint, secondDrawObject, outerLeadOutArcLength, outerLeadOutArcRadius, isOuterShape);
                }
                if (firstDrawObject.ObjectType == CommonEnums.EShape.Arc)
                {
                    ArcTool otherArcTool = (ArcTool)firstDrawObject;
                    double outerLeadOutLength = leadSettings.OuterLeadOutLength;
                    double outerLeadOutAngle = leadSettings.OuterLeadOutAngle;
                    if (!isOuterShape)
                    {
                        outerLeadOutLength = leadSettings.InnerLeadOutLength;
                        outerLeadOutAngle = leadSettings.InnerLeadOutAngle;
                    }
                    if (keepModified)
                    {
                        outerLeadOutLength = ArcHelper.GetArcLenght(otherArcTool.ArcParam);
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
                    UnitPoint leadInArcCenterPoint = HitUtil.LineEndpoint(unitPoint, ConversionHelper.DegressToRadians(shapeAngle + 90.0), leadInRadius, isRounded: false);
                    double centerAngle = LineHelper.LineAngle(leadInArcCenterPoint, unitPoint);
                    double startAngle = centerAngle - num;
                    leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadInArcCenterPoint, leadInRadius, startAngle, isDegrees: true);
                    leadPoint.LeadInArcCenterPoint = leadInArcCenterPoint;
                    leadPoint.LeadInRadius = leadInRadius;
                    leadPoint.LeadInLength = leadInLength;
                }
                else if (drawObject.ObjectType == CommonEnums.EShape.Curve)
                {
                    CurveTool curveTool = (CurveTool)drawObject;
                    double curveSweep = leadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
                    double radialAngle = LineHelper.LineAngle(curveTool.CurveParam.CenterPoint, unitPoint);
                    if (!ArcHelper.IsCurveCenterPointInsideShape(closeShape, curveTool))
                    {
                        radialAngle = LineHelper.LineAngle(unitPoint, curveTool.CurveParam.CenterPoint);
                    }
                    UnitPoint otherLeadInArcCenterPoint = HitUtil.LineEndpoint(unitPoint, isOuterShape ? ConversionHelper.DegressToRadians(radialAngle) : ConversionHelper.DegressToRadians(radialAngle + 180.0), leadInRadius, isRounded: false);
                    double curveStartAngle = isOuterShape ? (radialAngle - curveSweep + 180.0) : (radialAngle - curveSweep);
                    leadPoint.LeadInPoint = CircleHelper.PointOnCircle(otherLeadInArcCenterPoint, leadInRadius, curveStartAngle, isDegrees: true);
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
                double leadDirection = shapeAngle + 180.0 - leadInAngle;
                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadInLength, leadDirection, isDegrees: true);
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
                double leadDirectionAngle;
                leadDirectionAngle = (!isOuterShape) ? (num - 90.0 - leadInAngle) : (num + 90.0 - leadInAngle);
                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadInLength, leadDirectionAngle, isDegrees: true);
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
                    UnitPoint leadOutArcCenterPoint = HitUtil.LineEndpoint(unitPoint, ConversionHelper.DegressToRadians(shapeAngle + 90.0), leadOutRadius, isRounded: false);
                    double centerAngle = LineHelper.LineAngle(leadOutArcCenterPoint, unitPoint);
                    double endAngle = centerAngle + num;
                    leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadOutArcCenterPoint, leadOutRadius, endAngle, isDegrees: true);
                    leadPoint.LeadOutArcCenterPoint = leadOutArcCenterPoint;
                    leadPoint.LeadOutRadius = leadOutRadius;
                    leadPoint.LeadOutLength = leadOutLength;
                }
                else if (drawObject.ObjectType == CommonEnums.EShape.Curve)
                {
                    CurveTool curveTool = (CurveTool)drawObject;
                    double curveSweep = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                    double radialAngle = LineHelper.LineAngle(curveTool.CurveParam.CenterPoint, unitPoint);
                    if (!ArcHelper.IsCurveCenterPointInsideShape(closeShape, curveTool))
                    {
                        radialAngle = LineHelper.LineAngle(unitPoint, curveTool.CurveParam.CenterPoint);
                    }
                    UnitPoint otherLeadOutArcCenterPoint = HitUtil.LineEndpoint(unitPoint, isOuterShape ? ConversionHelper.DegressToRadians(radialAngle) : ConversionHelper.DegressToRadians(radialAngle + 180.0), leadOutRadius, isRounded: false);
                    double curveEndAngle = isOuterShape ? (radialAngle + curveSweep + 180.0) : (radialAngle + curveSweep);
                    leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(otherLeadOutArcCenterPoint, leadOutRadius, curveEndAngle, isDegrees: true);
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
                leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint, leadOutLength, num, isDegrees: true);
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
                leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint, leadOutLength, leadOutAngle, isDegrees: true);
                leadPoint.LeadOutLength = leadOutLength;
                leadPoint.LeadOutAngle = leadOutAngle;
            }
            return true;
        }

        private static bool ConvertOuterCutEdgeLead(CutEdgeNotCutEdgeLeadPoint? cutEdgeNotCutEdgeLeadPoint, IDrawObject? firstDrawObject, IDrawObject? secondDrawObject, bool isLeadIn)
        {
            if (cutEdgeNotCutEdgeLeadPoint == null || firstDrawObject == null)
            {
                return false;
            }

            Configuration configuration = Configuration.GetConfiguration();
            return secondDrawObject switch
            {
                CurveTool curve => ConvertOuterCutEdgeLeadOnCurve(cutEdgeNotCutEdgeLeadPoint, firstDrawObject, curve, configuration, isLeadIn),
                LineTool line => ConvertOuterCutEdgeLeadOnLine(cutEdgeNotCutEdgeLeadPoint, firstDrawObject, line, configuration, isLeadIn),
                _ => false
            };
        }

        private static bool ConvertOuterCutEdgeLeadOnLine(CutEdgeNotCutEdgeLeadPoint cutEdgeNotCutEdgeLeadPoint, IDrawObject drawObject, LineTool line, Configuration configuration, bool isLeadIn)
        {
            double num = LeadFormulas.GetCuttingOffset(configuration, isOuterLead: true);
            if (drawObject.ObjectType != CommonEnums.EShape.Line)
            {
                if (isLeadIn)
                {
                    cutEdgeNotCutEdgeLeadPoint.IsLeadInAsArcSelected = false;
                    double lineAngle = LineHelper.LineAngle(line.LineParam.StartPoint, line.LineParam.EndPoint);
                    double leadInLength = MeasureLeadChord(drawObject);
                    double oppositeAngle = lineAngle + 180.0;
                    cutEdgeNotCutEdgeLeadPoint.LeadInPoint = CircleHelper.PointOnCircle(cutEdgeNotCutEdgeLeadPoint.LiPointOnShape, leadInLength, oppositeAngle, isDegrees: true);
                    cutEdgeNotCutEdgeLeadPoint.LeadInLength = leadInLength;
                    cutEdgeNotCutEdgeLeadPoint.LeadInAngle = LineHelper.LineAngle(cutEdgeNotCutEdgeLeadPoint.LeadInPoint, cutEdgeNotCutEdgeLeadPoint.LiPointOnShape);
                    UpdatePiercingHole(cutEdgeNotCutEdgeLeadPoint, configuration);
                    return true;
                }
                cutEdgeNotCutEdgeLeadPoint.IsLeadOutAsArcSelected = false;
                double outLineAngle = LineHelper.LineAngle(line.LineParam.StartPoint, line.LineParam.EndPoint);
                double leadOutLength = MeasureLeadChord(drawObject);
                double leadOutDirection = outLineAngle;
                cutEdgeNotCutEdgeLeadPoint.LeadOutPoint = CircleHelper.PointOnCircle(cutEdgeNotCutEdgeLeadPoint.LoPointOnShape, leadOutLength, leadOutDirection, isDegrees: true);
                cutEdgeNotCutEdgeLeadPoint.LeadOutLength = leadOutLength;
                cutEdgeNotCutEdgeLeadPoint.LeadOutAngle = LineHelper.LineAngle(cutEdgeNotCutEdgeLeadPoint.LoPointOnShape, cutEdgeNotCutEdgeLeadPoint.LeadOutPoint);
                return true;
            }
            if (isLeadIn)
            {
                cutEdgeNotCutEdgeLeadPoint.IsLeadInAsArcSelected = true;
                double inLineAngle = LineHelper.LineAngle(line.LineParam.StartPoint, line.LineParam.EndPoint);
                double leadInChord = MeasureLeadChord(drawObject);
                double leadInRadius = 3.0 * num;
                double leadInCircumference = 6.28 * leadInRadius;
                if (leadInChord > leadInCircumference)
                {
                    double extraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(line, cutEdgeNotCutEdgeLeadPoint.Type);
                    leadInChord = (2.0 * num) + extraOffsetDistance;
                }
                double leadInSweep = leadInChord / (Math.PI * 2.0 * leadInRadius) * 360.0;
                UnitPoint unitPoint = HitUtil.LineEndpoint(cutEdgeNotCutEdgeLeadPoint.LiPointOnShape, ConversionHelper.DegressToRadians(inLineAngle + 90.0), leadInRadius, isRounded: false);
                double leadInAngle = LineHelper.LineAngle(unitPoint, cutEdgeNotCutEdgeLeadPoint.LiPointOnShape) - leadInSweep;
                cutEdgeNotCutEdgeLeadPoint.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadInRadius, leadInAngle, isDegrees: true);
                cutEdgeNotCutEdgeLeadPoint.LeadInArcCenterPoint = unitPoint;
                cutEdgeNotCutEdgeLeadPoint.LeadInLength = leadInChord;
                cutEdgeNotCutEdgeLeadPoint.LeadInRadius = leadInRadius;
                cutEdgeNotCutEdgeLeadPoint.LeadInAngle = leadInAngle;
                UpdatePiercingHole(cutEdgeNotCutEdgeLeadPoint, configuration);
                return true;
            }
            cutEdgeNotCutEdgeLeadPoint.IsLeadOutAsArcSelected = true;
            double outBaseLineAngle = LineHelper.LineAngle(line.LineParam.StartPoint, line.LineParam.EndPoint);
            double leadOutChord = MeasureLeadChord(drawObject);
            double leadOutRadius = 3.0 * num;
            double leadOutCircumference = 6.28 * leadOutRadius;
            if (leadOutChord > leadOutCircumference)
            {
                double otherExtraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(line, cutEdgeNotCutEdgeLeadPoint.Type);
                leadOutChord = num + otherExtraOffsetDistance;
            }
            double leadOutSweep = leadOutChord / (Math.PI * 2.0 * leadOutRadius) * 360.0;
            UnitPoint leadOutArcCenterPoint = HitUtil.LineEndpoint(cutEdgeNotCutEdgeLeadPoint.LoPointOnShape, ConversionHelper.DegressToRadians(outBaseLineAngle + 90.0), leadOutRadius, isRounded: false);
            double leadOutAngle = LineHelper.LineAngle(leadOutArcCenterPoint, cutEdgeNotCutEdgeLeadPoint.LoPointOnShape) + leadOutSweep;
            cutEdgeNotCutEdgeLeadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadOutArcCenterPoint, leadOutRadius, leadOutAngle, isDegrees: true);
            cutEdgeNotCutEdgeLeadPoint.LeadOutArcCenterPoint = leadOutArcCenterPoint;
            cutEdgeNotCutEdgeLeadPoint.LeadOutLength = leadOutChord;
            cutEdgeNotCutEdgeLeadPoint.LeadOutRadius = leadOutRadius;
            cutEdgeNotCutEdgeLeadPoint.LeadOutAngle = leadOutAngle;
            return true;
        }

        private static bool ConvertOuterCutEdgeLeadOnCurve(CutEdgeNotCutEdgeLeadPoint cutEdgeNotCutEdgeLeadPoint, IDrawObject drawObject, CurveTool curve, Configuration configuration, bool isLeadIn)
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
                    cutEdgeNotCutEdgeLeadPoint.IsLeadInAsArcSelected = true;
                    _ = LeadStrategyHelper.GetExtraOffsetDistance(curve, cutEdgeNotCutEdgeLeadPoint.Type);
                    double leadInLength = MeasureLeadChord(drawObject);
                    double leadInRadius = leadInLength * 5.0 / 6.28;
                    double inRadialAngle = LineHelper.LineAngle(curve.CurveParam.CenterPoint, cutEdgeNotCutEdgeLeadPoint.LiPointOnShape);
                    CloseShapeTool? originalSideCloseShape = cutEdgeNotCutEdgeLeadPoint.OriginalSideCloseShape;
                    IDrawObject originalSideObject = cutEdgeNotCutEdgeLeadPoint.GetOriginalSideObject(curve);
                    if (originalSideObject.ObjectType == CommonEnums.EShape.Curve)
                    {
                        if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape, (CurveTool)originalSideObject))
                        {
                            inRadialAngle = LineHelper.LineAngle(cutEdgeNotCutEdgeLeadPoint.LiPointOnShape, curve.CurveParam.CenterPoint);
                        }
                    }
                    else if (originalSideObject.ObjectType == CommonEnums.EShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape, originalSideObject as ArcTool))
                    {
                        inRadialAngle = LineHelper.LineAngle(cutEdgeNotCutEdgeLeadPoint.LiPointOnShape, curve.CurveParam.CenterPoint);
                    }
                    double leadInSweep = leadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
                    UnitPoint unitPoint = HitUtil.LineEndpoint(cutEdgeNotCutEdgeLeadPoint.LiPointOnShape, ConversionHelper.DegressToRadians(inRadialAngle), leadInRadius, isRounded: false);
                    double leadInAngle = inRadialAngle - leadInSweep + 180.0;
                    cutEdgeNotCutEdgeLeadPoint.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadInRadius, leadInAngle, isDegrees: true);
                    cutEdgeNotCutEdgeLeadPoint.LeadInArcCenterPoint = unitPoint;
                    cutEdgeNotCutEdgeLeadPoint.LeadInLength = leadInLength;
                    cutEdgeNotCutEdgeLeadPoint.LeadInRadius = leadInRadius;
                    cutEdgeNotCutEdgeLeadPoint.LeadInAngle = leadInAngle;
                    UpdatePiercingHole(cutEdgeNotCutEdgeLeadPoint, configuration);
                    return true;
                }
                cutEdgeNotCutEdgeLeadPoint.IsLeadOutAsArcSelected = true;
                double leadOutLength = MeasureLeadChord(drawObject);
                double leadOutRadius = 3.0 * num;
                double leadOutCircumference = 6.28 * leadOutRadius;
                if (leadOutLength > leadOutCircumference)
                {
                    double extraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(curve, cutEdgeNotCutEdgeLeadPoint.Type);
                    leadOutLength = (1.5 * num) + extraOffsetDistance;
                }
                double outRadialAngle = LineHelper.LineAngle(curve.CurveParam.CenterPoint, cutEdgeNotCutEdgeLeadPoint.LoPointOnShape);
                CloseShapeTool? otherOriginalSideCloseShape = cutEdgeNotCutEdgeLeadPoint.OriginalSideCloseShape;
                IDrawObject otherOriginalSideObject = cutEdgeNotCutEdgeLeadPoint.GetOriginalSideObject(curve);
                if (otherOriginalSideObject.ObjectType == CommonEnums.EShape.Curve)
                {
                    if (!ArcHelper.IsCurveCenterPointInsideShape(otherOriginalSideCloseShape, (CurveTool)otherOriginalSideObject))
                    {
                        outRadialAngle = LineHelper.LineAngle(cutEdgeNotCutEdgeLeadPoint.LoPointOnShape, curve.CurveParam.CenterPoint);
                    }
                }
                else if (otherOriginalSideObject.ObjectType == CommonEnums.EShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(otherOriginalSideCloseShape, otherOriginalSideObject as ArcTool))
                {
                    outRadialAngle = LineHelper.LineAngle(cutEdgeNotCutEdgeLeadPoint.LoPointOnShape, curve.CurveParam.CenterPoint);
                }
                double leadOutSweep = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                UnitPoint leadOutArcCenterPoint = HitUtil.LineEndpoint(cutEdgeNotCutEdgeLeadPoint.LoPointOnShape, ConversionHelper.DegressToRadians(outRadialAngle), leadOutRadius, isRounded: false);
                double leadOutAngle = outRadialAngle + leadOutSweep + 180.0;
                cutEdgeNotCutEdgeLeadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadOutArcCenterPoint, leadOutRadius, leadOutAngle, isDegrees: true);
                cutEdgeNotCutEdgeLeadPoint.LeadOutArcCenterPoint = leadOutArcCenterPoint;
                cutEdgeNotCutEdgeLeadPoint.LeadOutLength = leadOutLength;
                cutEdgeNotCutEdgeLeadPoint.LeadOutRadius = leadOutRadius;
                cutEdgeNotCutEdgeLeadPoint.LeadOutAngle = leadOutAngle;
                return true;
            }
            if (isLeadIn)
            {
                cutEdgeNotCutEdgeLeadPoint.IsLeadInAsArcSelected = false;
                double newInLength = MeasureLeadChord(drawObject);
                double newInAngle = LineHelper.LineAngle(cutEdgeNotCutEdgeLeadPoint.LiPointOnShape, cutEdgeNotCutEdgeLeadPoint.LeadInPoint);
                double leadInDirection = newInAngle;
                cutEdgeNotCutEdgeLeadPoint.LeadInPoint = CircleHelper.PointOnCircle(cutEdgeNotCutEdgeLeadPoint.LiPointOnShape, newInLength, leadInDirection, isDegrees: true);
                cutEdgeNotCutEdgeLeadPoint.LeadInLength = newInLength;
                cutEdgeNotCutEdgeLeadPoint.LeadInAngle = LineHelper.LineAngle(cutEdgeNotCutEdgeLeadPoint.LeadInPoint, cutEdgeNotCutEdgeLeadPoint.LiloPointOnShape);
                UpdatePiercingHole(cutEdgeNotCutEdgeLeadPoint, configuration);
                return true;
            }
            cutEdgeNotCutEdgeLeadPoint.IsLeadOutAsArcSelected = false;
            double newOutLength = MeasureLeadChord(drawObject);
            double newOutAngle = LineHelper.LineAngle(cutEdgeNotCutEdgeLeadPoint.LoPointOnShape, cutEdgeNotCutEdgeLeadPoint.LeadOutPoint);
            double leadOutDirection = newOutAngle;
            cutEdgeNotCutEdgeLeadPoint.LeadOutPoint = CircleHelper.PointOnCircle(cutEdgeNotCutEdgeLeadPoint.LoPointOnShape, newOutLength, leadOutDirection, isDegrees: true);
            cutEdgeNotCutEdgeLeadPoint.LeadOutLength = newOutLength;
            cutEdgeNotCutEdgeLeadPoint.LeadOutAngle = LineHelper.LineAngle(cutEdgeNotCutEdgeLeadPoint.LeadOutPoint, cutEdgeNotCutEdgeLeadPoint.LiloPointOnShape);
            return true;
        }

        private static bool ConvertInnerCutEdgeLead(CutEdgeNotCutEdgeLeadPoint? cutEdgeNotCutEdgeLeadPoint, IDrawObject? firstDrawObject, IDrawObject? secondDrawObject, bool isLeadIn)
        {
            if (cutEdgeNotCutEdgeLeadPoint == null || firstDrawObject == null)
            {
                return false;
            }

            Configuration configuration = Configuration.GetConfiguration();
            return secondDrawObject switch
            {
                CurveTool curve => ConvertInnerCutEdgeLeadOnCurve(cutEdgeNotCutEdgeLeadPoint, firstDrawObject, curve, configuration, isLeadIn),
                LineTool line => ConvertInnerCutEdgeLeadOnLine(cutEdgeNotCutEdgeLeadPoint, firstDrawObject, line, configuration, isLeadIn),
                _ => false
            };
        }

        private static bool ConvertInnerCutEdgeLeadOnLine(CutEdgeNotCutEdgeLeadPoint cutEdgeNotCutEdgeLeadPoint, IDrawObject drawObject, LineTool line, Configuration configuration, bool isLeadIn)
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
                    cutEdgeNotCutEdgeLeadPoint.IsLeadInAsArcSelected = true;
                    double extraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(line, cutEdgeNotCutEdgeLeadPoint.Type);
                    double offsetBy = 3.0 * num;
                    double leadInLength = (offsetBy * 2.0 * 3.14 / 5.0) + extraOffsetDistance;
                    double shapeAngle = ShapeHelper.GetShapeAngle(line);
                    double offsetSweep = leadInLength / (Math.PI * 2.0 * offsetBy) * 360.0;
                    UnitPoint unitPoint = HitUtil.LineEndpoint(cutEdgeNotCutEdgeLeadPoint.LiPointOnShape, ConversionHelper.DegressToRadians(shapeAngle + 90.0), offsetBy, isRounded: false);
                    double offsetDirectionAngle = LineHelper.LineAngle(unitPoint, cutEdgeNotCutEdgeLeadPoint.LiPointOnShape);
                    double leadInAngle = offsetDirectionAngle - offsetSweep;
                    cutEdgeNotCutEdgeLeadPoint.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, offsetBy, leadInAngle, isDegrees: true);
                    cutEdgeNotCutEdgeLeadPoint.LeadInArcCenterPoint = unitPoint;
                    cutEdgeNotCutEdgeLeadPoint.LeadInLength = leadInLength;
                    cutEdgeNotCutEdgeLeadPoint.LeadInRadius = offsetBy;
                    cutEdgeNotCutEdgeLeadPoint.LeadInAngle = leadInAngle;
                    UpdatePiercingHole(cutEdgeNotCutEdgeLeadPoint, configuration);
                    return true;
                }
                return false;
            }
            if (isLeadIn)
            {
                cutEdgeNotCutEdgeLeadPoint.IsLeadInAsArcSelected = false;
                double lineAngle = LineHelper.LineAngle(line.LineParam.StartPoint, line.LineParam.EndPoint);
                double leadInChord = MeasureLeadChord(drawObject);
                double chordRadius = leadInChord * 5.0 / 6.28;
                double leadInSweep = leadInChord / (Math.PI * 2.0 * chordRadius) * 360.0;
                UnitPoint leadInArcCenterPoint = HitUtil.LineEndpoint(cutEdgeNotCutEdgeLeadPoint.LiPointOnShape, ConversionHelper.DegressToRadians(lineAngle + 90.0), chordRadius, isRounded: false);
                _ = LineHelper.LineAngle(leadInArcCenterPoint, cutEdgeNotCutEdgeLeadPoint.LiPointOnShape) - leadInSweep;
                double leadInNormalAngle = lineAngle + 90.0;
                cutEdgeNotCutEdgeLeadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadInArcCenterPoint, chordRadius, leadInNormalAngle, isDegrees: true);
                cutEdgeNotCutEdgeLeadPoint.LeadInArcCenterPoint = leadInArcCenterPoint;
                cutEdgeNotCutEdgeLeadPoint.LeadInLength = leadInChord;
                cutEdgeNotCutEdgeLeadPoint.LeadInRadius = chordRadius;
                cutEdgeNotCutEdgeLeadPoint.LeadInAngle = leadInNormalAngle;
                UpdatePiercingHole(cutEdgeNotCutEdgeLeadPoint, configuration);
                return true;
            }
            return false;
        }

        private static bool ConvertInnerCutEdgeLeadOnCurve(CutEdgeNotCutEdgeLeadPoint cutEdgeNotCutEdgeLeadPoint, IDrawObject drawObject, CurveTool curve, Configuration configuration, bool isLeadIn)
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
                    cutEdgeNotCutEdgeLeadPoint.IsLeadInAsArcSelected = true;
                    double extraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(curve, cutEdgeNotCutEdgeLeadPoint.Type);
                    double leadInRadius = 3.0 * num;
                    double leadInLength = (leadInRadius * 2.0 * 3.14 / 5.0) + extraOffsetDistance;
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
                    double leadInSweep = leadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
                    UnitPoint unitPoint = HitUtil.LineEndpoint(cutEdgeNotCutEdgeLeadPoint.LiPointOnShape, ConversionHelper.DegressToRadians(lineAngle), leadInRadius, isRounded: false);
                    double leadInAngle = lineAngle - leadInSweep + 180.0;
                    cutEdgeNotCutEdgeLeadPoint.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadInRadius, leadInAngle, isDegrees: true);
                    cutEdgeNotCutEdgeLeadPoint.LeadInArcCenterPoint = unitPoint;
                    cutEdgeNotCutEdgeLeadPoint.LeadInLength = leadInLength;
                    cutEdgeNotCutEdgeLeadPoint.LeadInRadius = leadInRadius;
                    cutEdgeNotCutEdgeLeadPoint.LeadInAngle = leadInAngle;
                    UpdatePiercingHole(cutEdgeNotCutEdgeLeadPoint, configuration);
                    return true;
                }
                return false;
            }
            if (isLeadIn)
            {
                LineTool lineSegmentFragmentFromCurve = ShapeHelper.GetLineSegmentFragmentFromCurve(curve, atStart: true);
                cutEdgeNotCutEdgeLeadPoint.IsLeadInAsArcSelected = false;
                double newInLength = MeasureLeadChord(drawObject);
                _ = LineHelper.LineAngle(cutEdgeNotCutEdgeLeadPoint.LiPointOnShape, cutEdgeNotCutEdgeLeadPoint.LeadInPoint);
                double normalAngle = lineSegmentFragmentFromCurve.LineParam.Angle + 90.0;
                cutEdgeNotCutEdgeLeadPoint.LeadInPoint = CircleHelper.PointOnCircle(cutEdgeNotCutEdgeLeadPoint.LiPointOnShape, newInLength, normalAngle, isDegrees: true);
                cutEdgeNotCutEdgeLeadPoint.LeadInLength = newInLength;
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
                CurveParameter curve => PointHelper.Distance(curve.StartPoint, curve.EndPoint, isRounded: true),
                LineParameter line => line.Length,
                ArcParameter arc => PointHelper.Distance(arc.StartPoint, arc.EndPoint, isRounded: true),
                _ => 0.0
            };
        }

        private static double LimitArcRadiusForSmallHole(double radius, IDrawObject? drawObject)
        {
            if (drawObject == null)
            {
                return radius;
            }
            double num = LeadFormulas.GetRadius(drawObject);
            double diameter = num * 2.0;
            if (diameter.LessOrEqualsInPrecision4(25.0 * CommonConstants.MMScan))
            {
                radius = diameter / 4.0;
            }
            return radius;
        }
    }
}
