using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Diagnostics;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SteelsFab.CadCam.CAM.Lead
{
    internal static class LeadValidationHelper
    {
        public static bool IsValidLeadInOutPoints(CloseShapeTool? closeShape, ref LeadPoint leadPoint, bool allowIntersection)
        {
            ArgumentNullException.ThrowIfNull(closeShape);
            ArgumentNullException.ThrowIfNull(leadPoint);
            bool flag = leadPoint.LeadOutLength > 0.0;
            bool hasLeadIn = leadPoint.LeadInLength > 0.0;
            bool hasLeadOut = leadPoint.LeadOutLength > 0.0;
            bool hasSecondLeadIn = leadPoint.LeadInLength > 0.0;
            if (leadPoint.IsLeadInAsArcSelected)
            {
                if (allowIntersection)
                {
                    hasLeadIn = HasLeadInOutLength(leadPoint.LeadInRadius);
                }
                else
                {
                    hasSecondLeadIn = HasLeadInOutLength(leadPoint.LeadInRadius);
                }
            }
            if (leadPoint.IsLeadOutAsArcSelected)
            {
                if (allowIntersection)
                {
                    flag = HasLeadInOutLength(leadPoint.LeadOutRadius);
                }
                else
                {
                    hasLeadOut = HasLeadInOutLength(leadPoint.LeadOutRadius);
                }
            }
            bool isLeadPointValid;
            if (allowIntersection)
            {
                isLeadPointValid = !hasLeadIn || closeShape.IsLeadPointValid(leadPoint.LeadInPoint, leadPoint.IsOuterLead);
                if (isLeadPointValid && flag)
                {
                    isLeadPointValid = closeShape.IsLeadPointValid(leadPoint.LeadOutPoint, leadPoint.IsOuterLead);
                }
            }
            else
            {
                bool isBevelLead;
                bool skipLeadInCheck = !(isBevelLead = leadPoint is BevelCloseShapeLeadPoint or BevelLeadPoint) && leadPoint.DrawObjects.First().BevelOperationMode == CommonEnums.BevelOperationMode.Bevel;
                isLeadPointValid = !hasSecondLeadIn || skipLeadInCheck || closeShape.IsLeadPointValid(leadPoint.LeadInPoint, leadPoint.IsOuterLead);
                if (isLeadPointValid && hasLeadOut && !isBevelLead && leadPoint.DrawObjects.Last().BevelOperationMode != CommonEnums.BevelOperationMode.Bevel)
                {
                    isLeadPointValid = closeShape.IsLeadPointValid(leadPoint.LeadOutPoint, leadPoint.IsOuterLead);
                }
            }
            return (_ = (!isLeadPointValid) ? IsCommonCutLeadTouchingInnerContour(leadPoint) : isLeadPointValid) && !CheckLeadPointCloseShapeIntersection(leadPoint, (CloseShapeTool)closeShape.Clone());
        }

        public static bool HasLeadInOutLength(double length)
        {
            return length is < 0.0 or > 0.0001;
        }

        public static bool IsValidLeadInOutPointsForOuterCloseShape(CloseShapeTool closeShape, double leadInLength, double leadOutLength, double leadInRadius, double leadOutRadius, ref LeadPoint leadPoint, double cuttingOffset = -1.0)
        {
            ArgumentNullException.ThrowIfNull(closeShape);
            ArgumentNullException.ThrowIfNull(leadPoint);
            _ = leadPoint.LeadOutLength > 0.0;
            _ = leadPoint.LeadInLength > 0.0;
            bool hasRadius;
            if (leadPoint.IsLeadInAsArcSelected)
            {
                hasRadius = leadInRadius > 0.0;
                if (cuttingOffset is not -1.0 or 0.0)
                {
                    hasRadius = false;
                }
            }
            else
            {
                hasRadius = leadInLength > 0.0;
            }

            bool flag;
            if (leadPoint.IsLeadOutAsArcSelected)
            {
                flag = leadOutRadius > 0.0;
                if (cuttingOffset is not -1.0 or 0.0)
                {
                    flag = false;
                }
            }
            else
            {
                flag = leadOutLength > 0.0;
            }
            bool isValid = !hasRadius || closeShape.IsLeadPointValid(leadPoint.LeadInPoint, leadPoint.IsOuterLead);
            if (isValid && flag)
            {
                isValid = closeShape.IsLeadPointValid(leadPoint.LeadOutPoint, leadPoint.IsOuterLead);
            }
            return (_ = (!isValid) ? IsCommonCutLeadTouchingInnerContour(leadPoint) : isValid) && !CheckLeadPointCloseShapeIntersection(leadPoint, (CloseShapeTool)closeShape.Clone());
        }

        private static bool IsCommonCutLeadTouchingInnerContour(LeadPoint leadPoint)
        {
            bool flag = false;
            if (leadPoint is not ManualCommonCutLeadPoint and not AutoCommonCutLeadPoint)
            {
                return flag;
            }
            foreach (CloseShapeTool closedShapeInnerObject in leadPoint.RequireCamShape().CAMShapeParam.ClosedShapeInnerObjects)
            {
                bool isPointInsideContour = closedShapeInnerObject.IsPointInsideContour(leadPoint.LeadInPoint);
                bool isOutPointInside = closedShapeInnerObject.IsPointInsideContour(leadPoint.LeadOutPoint);
                if ((isPointInsideContour || isOutPointInside) && (closedShapeInnerObject.IsPointOn(leadPoint.LiPointOnShape, isAllPoints: false) || closedShapeInnerObject.IsPointOn(leadPoint.LoPointOnShape, isAllPoints: false)))
                {
                    flag = true;
                }
                if (flag)
                {
                    break;
                }
            }
            return flag;
        }

        public static bool CheckLeadPointInsideCanvas(LeadPoint leadPoint, CamCanvas wpfcamCanvas0, CommonEnums.CheckLeadPointValidation checkLeadPointValidation0 = CommonEnums.CheckLeadPointValidation.Both)
        {
            ArgumentNullException.ThrowIfNull(leadPoint);
            ArgumentNullException.ThrowIfNull(wpfcamCanvas0);
            bool result = true;
            switch (checkLeadPointValidation0)
            {
                case CommonEnums.CheckLeadPointValidation.LeadInOnly:
                    {
                        IDrawObject? leadOutShape = LeadHelper.CreateLeadOutShape(leadPoint, isLeadOut: true);
                        result = IsInsideValidationRegion(leadOutShape, wpfcamCanvas0);
                        break;
                    }
                case CommonEnums.CheckLeadPointValidation.LeadOutOnly:
                    {
                        IDrawObject? leadOutShape2 = LeadHelper.CreateLeadOutShape(leadPoint, isLeadOut: false);
                        result = IsInsideValidationRegion(leadOutShape2, wpfcamCanvas0);
                        break;
                    }
                case CommonEnums.CheckLeadPointValidation.Both:
                    {
                        IDrawObject? leadOutShape3 = LeadHelper.CreateLeadOutShape(leadPoint, isLeadOut: true);
                        if (result = IsInsideValidationRegion(leadOutShape3, wpfcamCanvas0))
                        {
                            leadOutShape3 = LeadHelper.CreateLeadOutShape(leadPoint, isLeadOut: false);
                            result = IsInsideValidationRegion(leadOutShape3, wpfcamCanvas0);
                        }
                        break;
                    }
                case CommonEnums.CheckLeadPointValidation.None:
                default:
                    break;
            }
            return result;
        }

        private static bool IsInsideValidationRegion(IDrawObject? drawObject, CamCanvas camCanvas)
        {
            if (drawObject == null)
            {
                return true;
            }

            CanvasContour? contour;
            if (drawObject.ObjectType == CommonEnums.EShape.Line && drawObject is LineTool line)
            {
                if (line.LineParam.Length.EqualsInPrecision4(0.0) || double.IsNaN(line.LineParam.Length))
                {
                    return true;
                }

                UnitPoint start = line.LineParam.StartPoint;
                UnitPoint end = line.LineParam.EndPoint;
                contour = new CanvasContour(new Avalonia.Point(start.XWhole, -start.YWhole),
                    [new(new Avalonia.Point(end.XWhole, -end.YWhole))]);
            }
            else
            {
                CurveTool? curve = drawObject.ObjectType switch
                {
                    CommonEnums.EShape.Arc => ArcHelper.ConvertArcToCurve((ArcTool)drawObject),
                    CommonEnums.EShape.Curve => (CurveTool)drawObject,
                    CommonEnums.EShape.Line
                        or CommonEnums.EShape.Circle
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
                        or CommonEnums.EShape.TextMark => null,
                    _ => null
                };
                if (curve == null)
                {
                    return false;
                }

                double length = ArcHelper.GetCurveLenght(curve.CurveParam);
                if (length.EqualsInPrecision4(0.0) || double.IsNaN(length))
                {
                    return true;
                }

                contour = CanvasContour.DescribeCadContours(curve).SingleOrDefault();
            }
            return contour != null && ShapeClippingHelper.ContainsLead(camCanvas.LeadValidationRegion, contour);
        }

        public static bool CheckLeadPointCloseShapeIntersection(LeadPoint leadPoint, CloseShapeTool closeShape)
        {
            ArgumentNullException.ThrowIfNull(closeShape);
            return CheckLeadPointCloseShapeIntersectionV2(leadPoint, closeShape, checkIn: true, checkOut: true);
        }

        public static bool CheckLeadPointCloseShapeIntersection(LeadPoint leadPoint, CloseShapeTool closeShape, bool checkIn, bool isLeadOutSelected)
        {
            return CheckLeadPointCloseShapeIntersection(leadPoint, closeShape, checkIn, isLeadOutSelected, CommonEnums.EArc3PDirection.kCCW, CommonEnums.EArc3PDirection.kCCW);
        }

        /// <summary>As above, but the lead arcs turn according to the cutting direction of the lead point.</summary>
        public static bool CheckLeadPointCloseShapeIntersectionV2(LeadPoint leadPoint, CloseShapeTool closeShape, bool checkIn, bool checkOut)
        {
            ArgumentNullException.ThrowIfNull(leadPoint);
            bool clockwise = leadPoint.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CW;
            return clockwise
                ? CheckLeadPointCloseShapeIntersection(leadPoint, closeShape, checkIn, checkOut, CommonEnums.EArc3PDirection.kCCW, CommonEnums.EArc3PDirection.kCW)
                : CheckLeadPointCloseShapeIntersection(leadPoint, closeShape, checkIn, checkOut, CommonEnums.EArc3PDirection.kCW, CommonEnums.EArc3PDirection.kCCW);
        }

        private static bool CheckLeadPointCloseShapeIntersection(LeadPoint leadPoint, CloseShapeTool closeShape, bool checkIn, bool checkOut, CommonEnums.EArc3PDirection arc, CommonEnums.EArc3PDirection turnedArc)
        {
            ArgumentNullException.ThrowIfNull(closeShape);
            ArgumentNullException.ThrowIfNull(leadPoint);
            bool? Check(UnitPoint inPoint, UnitPoint outPoint, CommonEnums.EArc3PDirection direction)
            {
                return CheckLeads(closeShape, LeadShapes(leadPoint, inPoint, outPoint, direction, direction), inPoint, outPoint, checkIn, checkOut);
            }

            if (leadPoint is OuterCloseShapeLeadPoint)
            {
                return Check(leadPoint.LiloPointOnShape, leadPoint.LiloPointOnShape, arc) == true;
            }
            if (leadPoint is AutoOrderedCommonCutLeadPoint or LastCutEdgeLeadPoint or BevelLeadPoint or MicroJointLeadPoint or CutEdgeNotCutEdgeLeadPoint)
            {
                (UnitPoint inPoint, UnitPoint outPoint) = PointsOnShape(leadPoint);
                if (leadPoint is AutoOrderedCommonCutLeadPoint { IsOuterLead: true } commonCut)
                {
                    if (checkIn && !commonCut.OriginalLiPointOnShape.IsEmpty)
                    {
                        inPoint = commonCut.OriginalLiPointOnShape;
                    }
                    if (checkOut && !commonCut.OriginalLoPointOnShape.IsEmpty)
                    {
                        outPoint = commonCut.OriginalLoPointOnShape;
                    }
                }
                bool? hit = Check(inPoint, outPoint, CommonEnums.EArc3PDirection.kCCW);
                if (closeShape.IsOuterShape)
                {
                    return hit == true;
                }
                if (hit is { } crosses)
                {
                    return crosses;
                }
            }

            bool bothArcs = leadPoint.IsLeadInAsArcSelected && leadPoint.IsLeadOutAsArcSelected;
            return Check(leadPoint.LiloPointOnShape, leadPoint.LiloPointOnShape, bothArcs ? CommonEnums.EArc3PDirection.kCCW : turnedArc) == true;
        }

        public static bool CheckLeadPointCamShapeIntersection(LeadPoint leadPoint, IEnumerable<CAMShapeTool> ienumerable0)
        {
            return CheckLeadPointCamShapeIntersection(leadPoint, ienumerable0, CommonEnums.EArc3PDirection.kCCW, CommonEnums.EArc3PDirection.kCCW);
        }

        /// <summary>As above, but the lead arcs turn according to the cutting direction of the lead point.</summary>
        public static bool CheckLeadPointCamShapeIntersectionV2(LeadPoint leadPoint, IEnumerable<CAMShapeTool> ienumerable0)
        {
            ArgumentNullException.ThrowIfNull(leadPoint);
            bool clockwise = leadPoint.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CW;
            return clockwise
                ? CheckLeadPointCamShapeIntersection(leadPoint, ienumerable0, CommonEnums.EArc3PDirection.kCCW, CommonEnums.EArc3PDirection.kCW)
                : CheckLeadPointCamShapeIntersection(leadPoint, ienumerable0, CommonEnums.EArc3PDirection.kCW, CommonEnums.EArc3PDirection.kCCW);
        }

        private static bool CheckLeadPointCamShapeIntersection(LeadPoint leadPoint, IEnumerable<CAMShapeTool> ienumerable0, CommonEnums.EArc3PDirection arc, CommonEnums.EArc3PDirection turnedArc)
        {
            ArgumentNullException.ThrowIfNull(leadPoint);
            ArgumentNullException.ThrowIfNull(ienumerable0);
            IReadOnlyList<CAMShapeTool> nestedShapes = ienumerable0 as IReadOnlyList<CAMShapeTool> ?? [.. ienumerable0];

            // A lead outside its part must miss every other part, and the hole the part may be nested in.
            bool HitsOtherParts(UnitPoint inPoint, UnitPoint outPoint, CommonEnums.EArc3PDirection inArc, CommonEnums.EArc3PDirection outArc)
            {
                return LeadsHitNestedShapes(nestedShapes, LeadShapes(leadPoint, inPoint, outPoint, inArc, outArc))
                    || LeadsHitSurroundingHole(nestedShapes, leadPoint, LeadShapes(leadPoint, inPoint, outPoint, CommonEnums.EArc3PDirection.kCCW, CommonEnums.EArc3PDirection.kCCW));
            }

            if (leadPoint is OuterCloseShapeLeadPoint)
            {
                return HitsOtherParts(leadPoint.LiloPointOnShape, leadPoint.LiloPointOnShape, arc, arc);
            }
            if (leadPoint is BevelLeadPoint or CutEdgeNotCutEdgeLeadPoint)
            {
                (UnitPoint inPoint, UnitPoint outPoint) = PointsOnShape(leadPoint);
                return HitsOtherParts(inPoint, outPoint, arc, arc);
            }
            if (leadPoint is LastCutEdgeLeadPoint)
            {
                _ = (CloseShapeTool?)leadPoint.OriginalDrawObject ?? throw new UnreachableException("OriginalDrawObject has no value.");
                (UnitPoint inPoint, UnitPoint outPoint) = PointsOnShape(leadPoint);
                bool bothArcs = leadPoint.IsLeadInAsArcSelected && leadPoint.IsLeadOutAsArcSelected;
                return HitsOtherParts(inPoint, outPoint, bothArcs ? CommonEnums.EArc3PDirection.kCCW : arc, arc);
            }
            if (leadPoint is AutoOrderedCommonCutLeadPoint { IsOuterLead: true }
                || (leadPoint is MicroJointLeadPoint && ((CloseShapeTool?)leadPoint.OriginalDrawObject ?? throw new UnreachableException("OriginalDrawObject has no value.")).IsOuterShape))
            {
                (UnitPoint inPoint, UnitPoint outPoint) = PointsOnShape(leadPoint);
                return HitsOtherParts(inPoint, outPoint, arc, arc);
            }

            // A lead inside the part only has to miss the parts nested within that contour.
            RectangleF contourBounds = leadPoint.OriginalDrawObject is CloseShapeTool contour ? contour.CurrentLocation : RectangleF.Empty;
            (IShapeParameter leadIn, IShapeParameter leadOut) = LeadShapes(leadPoint, leadPoint.LiloPointOnShape, leadPoint.LiloPointOnShape, turnedArc, turnedArc);
            return nestedShapes.Where(shape => contourBounds.Contains(shape.BoundingBox))
                .Any(shape => ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(shape.CAMShapeParam.RequireClosedShapeOuterLayer(), leadIn, leadOut));
        }

        private static (UnitPoint In, UnitPoint Out) PointsOnShape(LeadPoint lead)
        {
            return lead.IsLiloPointOnShapeDifferent ? (lead.LiPointOnShape, lead.LoPointOnShape) : (lead.LiloPointOnShape, lead.LiloPointOnShape);
        }

        private static bool LeadsHitSurroundingHole(IReadOnlyList<CAMShapeTool> nestedShapes, LeadPoint lead, (IShapeParameter In, IShapeParameter Out) leads)
        {
            foreach (CAMShapeTool shape in nestedShapes
                .Where(shape => shape.CAMShapeParam.RequireClosedShapeOuterLayer().IsPointInsideExtended(lead.RequireCamShape().CenterOfGravityPoint))
                .OrderBy(shape => shape.Area()))
            {
                CloseShapeTool? hole = shape.CAMShapeParam.ClosedShapeInnerObjects.FirstOrDefault(inner => inner.IsPointInsideExtended(lead.RequireCamShape().CenterOfGravityPoint));
                if (hole != null && ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(hole, leads.In, leads.Out))
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>The lead-in that ends and the lead-out that starts at the given points, each an arc or a line.</summary>
        private static (IShapeParameter In, IShapeParameter Out) LeadShapes(LeadPoint lead, UnitPoint inPoint, UnitPoint outPoint, CommonEnums.EArc3PDirection inArc, CommonEnums.EArc3PDirection outArc)
        {
            IShapeParameter leadIn = lead.IsLeadInAsArcSelected
                ? new CurveParameter(lead.LeadInArcCenterPoint, PointHelper.Distance(lead.LeadInArcCenterPoint, lead.LeadInPoint), lead.LeadInPoint, inPoint, inArc)
                : new LineParameter(lead.LeadInPoint, inPoint);
            IShapeParameter leadOut = lead.IsLeadOutAsArcSelected
                ? new CurveParameter(lead.LeadOutArcCenterPoint, PointHelper.Distance(lead.LeadOutArcCenterPoint, lead.LeadOutPoint), outPoint, lead.LeadOutPoint, outArc)
                : new LineParameter(outPoint, lead.LeadOutPoint);
            return (leadIn, leadOut);
        }

        private static IDrawObject LeadObject(IShapeParameter lead)
        {
            return ShapeFactory.CreateShape(lead is CurveParameter ? CommonEnums.EShape.Curve : CommonEnums.EShape.Line, lead);
        }

        /// <returns>Whether a lead crosses the contour, or null when the leads are nowhere near it.</returns>
        private static bool? CheckLeads(CloseShapeTool contour, (IShapeParameter In, IShapeParameter Out) leads, UnitPoint inPoint, UnitPoint outPoint, bool checkIn, bool checkOut)
        {
            RectangleF bounds = RectangleHelper.GetBoundingRectangle([LeadObject(leads.In), LeadObject(leads.Out)]);
            return contour.BoundingBox.IntersectsWith(bounds)
                ? IsEitherLeadIntersectingFromOwnPoint(contour, leads.In, leads.Out, inPoint, outPoint, checkIn, checkOut)
                : null;
        }

        private static bool LeadsHitNestedShapes(IReadOnlyList<CAMShapeTool> nestedShapes, (IShapeParameter In, IShapeParameter Out) leads)
        {
            (IShapeParameter leadIn, IShapeParameter leadOut) = leads;
            RectangleF bounds = GetNonEmptyBounds(LeadObject(leadIn), LeadObject(leadOut));
            foreach (CAMShapeTool shape in nestedShapes)
            {
                CloseShapeTool outer = shape.CAMShapeParam.RequireClosedShapeOuterLayer();
                List<CloseShapeTool> inners = shape.CAMShapeParam.ClosedShapeInnerObjects;
                if (IntersectsBottomBevel(outer, bounds, leadIn, leadOut) || inners.Any(inner => IntersectsBottomBevel(inner, bounds, leadIn, leadOut)))
                {
                    return true;
                }
                if (outer.BoundingBox.IntersectsWith(bounds) &&
                    (ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(outer, leadIn, leadOut, bounds)
                    || inners.Any(inner => ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(inner, leadIn, leadOut, bounds))))
                {
                    return true;
                }
            }
            return false;
        }

        private static RectangleF GetNonEmptyBounds(IDrawObject firstDrawObject, IDrawObject secondDrawObject)
        {
            double num = 0.001;
            List<IDrawObject> list = [firstDrawObject, secondDrawObject];
            RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(list);
            bool flag = boundingRectangle.Width.EqualsInPrecision4(0.0);
            bool isFlat = boundingRectangle.Height.EqualsInPrecision4(0.0);
            if ((flag && isFlat) || (!flag && !isFlat))
            {
                return boundingRectangle;
            }
            if (flag)
            {
                boundingRectangle.Width = num;
            }
            if (isFlat)
            {
                boundingRectangle.Height = num;
            }
            return boundingRectangle;
        }

        private static bool IsLeadIntersectWithShape(IShapeParameter leadShapeParameter, List<IShapeParameter> lstShapeParameters, UnitPoint leadInOutPoint)
        {
            double tolerance = 0.01;
            if (leadShapeParameter is CurveParameter)
            {
                foreach (IShapeParameter lstShapeParameter in lstShapeParameters)
                {
                    if (lstShapeParameter is LightLineParameter line)
                    {
                        CurveParameter curveParameter = (CurveParameter)leadShapeParameter;
                        LightCurveParameter curve = new(curveParameter.CenterPoint.XWhole, curveParameter.CenterPoint.YWhole, curveParameter.Radius, curveParameter.StartPoint.XWhole, curveParameter.StartPoint.YWhole, curveParameter.EndPoint.XWhole, curveParameter.EndPoint.YWhole, curveParameter.StartAngle, curveParameter.EndAngle, curveParameter.Direction);
                        UnitPoint iP = UnitPoint.Null;
                        UnitPoint iP2 = UnitPoint.Null;
                        switch (ShapeIntersectionHelper.CurveLineIntersectionExtended(curve, line, tolerance, ref iP, ref iP2))
                        {
                            case 1:
                                if (!IsSamePointOrEmpty(iP, leadInOutPoint))
                                {
                                    return true;
                                }
                                break;
                            case 2:
                                if (!IsSamePointOrEmpty(iP, leadInOutPoint) || !IsSamePointOrEmpty(iP2, leadInOutPoint))
                                {
                                    return true;
                                }
                                break;
                            default:
                                break;
                        }
                    }
                    else
                    {
                        if (lstShapeParameter is not LightCurveParameter)
                        {
                            continue;
                        }
                        LightCurveParameter first = (LightCurveParameter)lstShapeParameter;
                        CurveParameter otherCurveParameter = (CurveParameter)leadShapeParameter;
                        LightCurveParameter second = new(otherCurveParameter.CenterPoint.XWhole, otherCurveParameter.CenterPoint.YWhole, otherCurveParameter.Radius, otherCurveParameter.StartPoint.XWhole, otherCurveParameter.StartPoint.YWhole, otherCurveParameter.EndPoint.XWhole, otherCurveParameter.EndPoint.YWhole, otherCurveParameter.StartAngle, otherCurveParameter.EndAngle, otherCurveParameter.Direction);
                        UnitPoint iP3 = UnitPoint.Null;
                        UnitPoint iP4 = UnitPoint.Null;
                        UnitPoint ciP = UnitPoint.Null;
                        UnitPoint ciP2 = UnitPoint.Null;
                        switch (ShapeIntersectionHelper.CurveCurveIntersectionExtended(first, second, tolerance, ref iP3, ref iP4, ref ciP, ref ciP2))
                        {
                            case 1:
                                if (!IsSamePointOrEmpty(iP3, leadInOutPoint))
                                {
                                    return true;
                                }
                                break;
                            case 2:
                                if (!IsSamePointOrEmpty(iP3, leadInOutPoint) || !IsSamePointOrEmpty(iP4, leadInOutPoint))
                                {
                                    return true;
                                }
                                break;
                            default:
                                break;
                        }
                    }
                }
            }
            if (leadShapeParameter is LineParameter)
            {
                foreach (IShapeParameter lstShapeParameter2 in lstShapeParameters)
                {
                    if (lstShapeParameter2 is LightLineParameter)
                    {
                        LineParameter lineParameter = (LineParameter)leadShapeParameter;
                        LightLineParameter lightLineParameter = (LightLineParameter)lstShapeParameter2;
                        UnitPoint firstUnitPoint = LineHelper.LinesIntersectPoint(lineParameter.StartPoint, lineParameter.EndPoint, new UnitPoint(lightLineParameter.X1, lightLineParameter.Y1), new UnitPoint(lightLineParameter.X2, lightLineParameter.Y2));
                        if (!firstUnitPoint.IsEmpty && !IsSamePointOrEmpty(firstUnitPoint, leadInOutPoint))
                        {
                            return true;
                        }
                    }
                    else
                    {
                        if (lstShapeParameter2 is not LightCurveParameter)
                        {
                            continue;
                        }
                        LineParameter otherLineParameter = (LineParameter)leadShapeParameter;
                        LightLineParameter line2 = new(otherLineParameter.StartPoint.XWhole, otherLineParameter.StartPoint.YWhole, otherLineParameter.EndPoint.XWhole, otherLineParameter.EndPoint.YWhole);
                        LightCurveParameter curve2 = (LightCurveParameter)lstShapeParameter2;
                        UnitPoint iP5 = UnitPoint.Null;
                        UnitPoint iP6 = UnitPoint.Null;
                        switch (ShapeIntersectionHelper.CurveLineIntersectionExtended(curve2, line2, tolerance, ref iP5, ref iP6))
                        {
                            case 1:
                                if (!IsSamePointOrEmpty(iP5, leadInOutPoint))
                                {
                                    return true;
                                }
                                break;
                            case 2:
                                if (!IsSamePointOrEmpty(iP5, leadInOutPoint) || !IsSamePointOrEmpty(iP6, leadInOutPoint))
                                {
                                    return true;
                                }
                                break;
                            default:
                                break;
                        }
                    }
                }
            }
            return false;
        }

        private static bool IsSamePointOrEmpty(UnitPoint firstUnitPoint, UnitPoint secondUnitPoint)
        {
            if (firstUnitPoint.IsEmpty)
            {
                return true;
            }
            double tolerance = 0.01;
            double looseTolerance = 0.1;
            bool result;
            if (!(result = CircleHelper.PointInPoint(firstUnitPoint, secondUnitPoint, tolerance)))
            {
                result = CircleHelper.PointInPoint(firstUnitPoint, secondUnitPoint, looseTolerance);
            }
            return result;
        }

        private static bool IsEitherLeadIntersectingFromOwnPoint(CloseShapeTool closeShape, IShapeParameter firstShapeParameter, IShapeParameter secondShapeParameter, UnitPoint firstUnitPoint, UnitPoint secondUnitPoint, bool checkIn, bool checkOut)
        {
            List<IShapeParameter> list = [];
            if (closeShape.IsCircle)
            {
                list.Add(closeShape.CloseShapeParam.DrawingObjects[0].ShapeParam);
            }
            else
            {
                list = closeShape.LineCurvesLight;
            }
            return checkIn && checkOut
                ? IsLeadIntersectWithShape(firstShapeParameter, list, firstUnitPoint) || IsLeadIntersectWithShape(secondShapeParameter, list, secondUnitPoint)
                : checkIn && !checkOut
                ? IsLeadIntersectWithShape(firstShapeParameter, list, firstUnitPoint)
                : !checkIn && checkOut && IsLeadIntersectWithShape(secondShapeParameter, list, secondUnitPoint);
        }

        public static bool IsValidForSharpCornerLeadGeneration(CloseShapeTool closeShape, int cornerIndex, int originalObjectCount)
        {
            ArgumentNullException.ThrowIfNull(closeShape);
            if (originalObjectCount < 3 || originalObjectCount > closeShape.CloseShapeParam.DrawingObjects.Count || cornerIndex < 0 || cornerIndex >= originalObjectCount)
            {
                return false;
            }

            int num = (cornerIndex - 1) % originalObjectCount;
            int index = (cornerIndex + 1) % originalObjectCount;
            if (num < 0)
            {
                num += originalObjectCount;
            }
            if (closeShape.CloseShapeParam.DrawingObjects[num] is LineTool lineTool && closeShape.CloseShapeParam.DrawingObjects[index] is LineTool line)
            {
                if (Math.Abs((lineTool.LineParam.Angle % 180.0) - (line.LineParam.Angle % 180.0)) < 1.0)
                {
                    return false;
                }
                UnitPoint unitPoint = LineHelper.FindApparentIntersectPoint(lineTool, line, requireOnFirst: true, requireOnSecond: true);
                return !unitPoint.IsNaN && !unitPoint.IsNull;
            }
            return false;
        }

        internal static bool IntersectsBottomBevel(CloseShapeTool contour, RectangleF bounds, IShapeParameter first, IShapeParameter second)
        {
            return contour.BottomBevelCloseShape is { } bottom &&
                !ShapeIntersectionRemovalHelper.CheckIntersectionForBothCloseShapes(contour) &&
                bottom.BoundingBox.IntersectsWith(bounds) &&
                ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(bottom, first, second, bounds);
        }
    }
}
