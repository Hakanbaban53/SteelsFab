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
        public static bool IsValidLeadInOutPoints(CloseShapeTool? closeShapeTool0, ref LeadPoint leadPoint0, bool bool0)
        {
            ArgumentNullException.ThrowIfNull(closeShapeTool0);
            ArgumentNullException.ThrowIfNull(leadPoint0);
            bool flag = leadPoint0.LeadOutLength > 0.0;
            bool flag2 = leadPoint0.LeadInLength > 0.0;
            bool flag3 = leadPoint0.LeadOutLength > 0.0;
            bool flag4 = leadPoint0.LeadInLength > 0.0;
            if (leadPoint0.IsLeadInAsArcSelected)
            {
                if (bool0)
                {
                    flag2 = HasLeadInOutLength(leadPoint0.LeadInRadius);
                }
                else
                {
                    flag4 = HasLeadInOutLength(leadPoint0.LeadInRadius);
                }
            }
            if (leadPoint0.IsLeadOutAsArcSelected)
            {
                if (bool0)
                {
                    flag = HasLeadInOutLength(leadPoint0.LeadOutRadius);
                }
                else
                {
                    flag3 = HasLeadInOutLength(leadPoint0.LeadOutRadius);
                }
            }
            bool flag5;
            if (bool0)
            {
                flag5 = !flag2 || closeShapeTool0.IsLeadPointValid(leadPoint0.LeadInPoint, leadPoint0.IsOuterLead);
                if (flag5 && flag)
                {
                    flag5 = closeShapeTool0.IsLeadPointValid(leadPoint0.LeadOutPoint, leadPoint0.IsOuterLead);
                }
            }
            else
            {
                bool flag7;
                bool flag6 = !(flag7 = leadPoint0 is BevelCloseShapeLeadPoint or BevelLeadPoint) && leadPoint0.DrawObjects.First().BevelOperationMode == CommonEnums.BevelOperationMode.Bevel;
                flag5 = !flag4 || flag6 || closeShapeTool0.IsLeadPointValid(leadPoint0.LeadInPoint, leadPoint0.IsOuterLead);
                if (flag5 && flag3 && !flag7 && leadPoint0.DrawObjects.Last().BevelOperationMode != CommonEnums.BevelOperationMode.Bevel)
                {
                    flag5 = closeShapeTool0.IsLeadPointValid(leadPoint0.LeadOutPoint, leadPoint0.IsOuterLead);
                }
            }
            return (_ = (!flag5) ? IsCommonCutLeadTouchingInnerContour(leadPoint0) : flag5) && !CheckLeadPointCloseShapeIntersection(leadPoint0, (CloseShapeTool)closeShapeTool0.Clone());
        }

        public static bool HasLeadInOutLength(double double0)
        {
            return double0 is < 0.0 or > 0.0001;
        }

        public static bool IsValidLeadInOutPointsForOuterCloseShape(CloseShapeTool closeShapeTool0, double double0, double double1, double double2, double double4, ref LeadPoint leadPoint0, double double6 = -1.0)
        {
            ArgumentNullException.ThrowIfNull(closeShapeTool0);
            ArgumentNullException.ThrowIfNull(leadPoint0);
            _ = leadPoint0.LeadOutLength > 0.0;
            _ = leadPoint0.LeadInLength > 0.0;
            bool flag2;
            if (leadPoint0.IsLeadInAsArcSelected)
            {
                flag2 = double2 > 0.0;
                if (double6 is not -1.0 or 0.0)
                {
                    flag2 = false;
                }
            }
            else
            {
                flag2 = double0 > 0.0;
            }

            bool flag;
            if (leadPoint0.IsLeadOutAsArcSelected)
            {
                flag = double4 > 0.0;
                if (double6 is not -1.0 or 0.0)
                {
                    flag = false;
                }
            }
            else
            {
                flag = double1 > 0.0;
            }
            bool flag3 = !flag2 || closeShapeTool0.IsLeadPointValid(leadPoint0.LeadInPoint, leadPoint0.IsOuterLead);
            if (flag3 && flag)
            {
                flag3 = closeShapeTool0.IsLeadPointValid(leadPoint0.LeadOutPoint, leadPoint0.IsOuterLead);
            }
            return (_ = (!flag3) ? IsCommonCutLeadTouchingInnerContour(leadPoint0) : flag3) && !CheckLeadPointCloseShapeIntersection(leadPoint0, (CloseShapeTool)closeShapeTool0.Clone());
        }

        private static bool IsCommonCutLeadTouchingInnerContour(LeadPoint leadPoint_0)
        {
            bool flag = false;
            if (leadPoint_0 is not ManualCommonCutLeadPoint and not AutoCommonCutLeadPoint)
            {
                return flag;
            }
            foreach (CloseShapeTool closedShapeInnerObject in leadPoint_0.RequireCamShape().CAMShapeParam.ClosedShapeInnerObjects)
            {
                bool flag2 = closedShapeInnerObject.IsPointInsideContour(leadPoint_0.LeadInPoint);
                bool flag3 = closedShapeInnerObject.IsPointInsideContour(leadPoint_0.LeadOutPoint);
                if ((flag2 || flag3) && (closedShapeInnerObject.IsPointOn(leadPoint_0.LiPointOnShape, bool0: false) || closedShapeInnerObject.IsPointOn(leadPoint_0.LoPointOnShape, bool0: false)))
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

        public static bool CheckLeadPointInsideCanvas(LeadPoint leadPoint0, CamCanvas wpfcamCanvas0, CommonEnums.CheckLeadPointValidation checkLeadPointValidation0 = CommonEnums.CheckLeadPointValidation.Both)
        {
            ArgumentNullException.ThrowIfNull(leadPoint0);
            ArgumentNullException.ThrowIfNull(wpfcamCanvas0);
            bool result = true;
            switch (checkLeadPointValidation0)
            {
                case CommonEnums.CheckLeadPointValidation.LeadInOnly:
                    {
                        IDrawObject? idrawObject_ = LeadHelper.CreateLeadOutShape(leadPoint0, bool_2: true);
                        result = IsInsideValidationRegion(idrawObject_, wpfcamCanvas0);
                        break;
                    }
                case CommonEnums.CheckLeadPointValidation.LeadOutOnly:
                    {
                        IDrawObject? idrawObject_ = LeadHelper.CreateLeadOutShape(leadPoint0, bool_2: false);
                        result = IsInsideValidationRegion(idrawObject_, wpfcamCanvas0);
                        break;
                    }
                case CommonEnums.CheckLeadPointValidation.Both:
                    {
                        IDrawObject? idrawObject_ = LeadHelper.CreateLeadOutShape(leadPoint0, bool_2: true);
                        if (result = IsInsideValidationRegion(idrawObject_, wpfcamCanvas0))
                        {
                            idrawObject_ = LeadHelper.CreateLeadOutShape(leadPoint0, bool_2: false);
                            result = IsInsideValidationRegion(idrawObject_, wpfcamCanvas0);
                        }
                        break;
                    }
                case CommonEnums.CheckLeadPointValidation.None:
                default:
                    break;
            }
            return result;
        }

        private static bool IsInsideValidationRegion(IDrawObject? idrawObject_0, CamCanvas wpfcamCanvas_0)
        {
            if (idrawObject_0 == null)
            {
                return true;
            }

            CanvasContour? contour;
            if (idrawObject_0.ObjectType == CommonEnums.EShape.Line && idrawObject_0 is LineTool line)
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
                CurveTool? curve = idrawObject_0.ObjectType switch
                {
                    CommonEnums.EShape.Arc => ArcHelper.ConvertArcToCurve((ArcTool)idrawObject_0),
                    CommonEnums.EShape.Curve => (CurveTool)idrawObject_0,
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
            return contour != null && ShapeClippingHelper.ContainsLead(wpfcamCanvas_0.LeadValidationRegion, contour);
        }

        public static bool CheckLeadPointCloseShapeIntersection(LeadPoint leadPoint0, CloseShapeTool closeShapeTool0)
        {
            ArgumentNullException.ThrowIfNull(closeShapeTool0);
            return CheckLeadPointCloseShapeIntersectionV2(leadPoint0, closeShapeTool0, bool0: true, bool1: true);
        }

        public static bool CheckLeadPointCloseShapeIntersection(LeadPoint leadPoint0, CloseShapeTool closeShapeTool0, bool bool0, bool bool1)
        {
            return CheckLeadPointCloseShapeIntersection(leadPoint0, closeShapeTool0, bool0, bool1, CommonEnums.EArc3PDirection.kCCW, CommonEnums.EArc3PDirection.kCCW);
        }

        /// <summary>As above, but the lead arcs turn according to the cutting direction of the lead point.</summary>
        public static bool CheckLeadPointCloseShapeIntersectionV2(LeadPoint leadPoint0, CloseShapeTool closeShapeTool0, bool bool0, bool bool1)
        {
            ArgumentNullException.ThrowIfNull(leadPoint0);
            bool clockwise = leadPoint0.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CW;
            return clockwise
                ? CheckLeadPointCloseShapeIntersection(leadPoint0, closeShapeTool0, bool0, bool1, CommonEnums.EArc3PDirection.kCCW, CommonEnums.EArc3PDirection.kCW)
                : CheckLeadPointCloseShapeIntersection(leadPoint0, closeShapeTool0, bool0, bool1, CommonEnums.EArc3PDirection.kCW, CommonEnums.EArc3PDirection.kCCW);
        }

        private static bool CheckLeadPointCloseShapeIntersection(LeadPoint leadPoint0, CloseShapeTool closeShapeTool0, bool bool0, bool bool1, CommonEnums.EArc3PDirection arc, CommonEnums.EArc3PDirection turnedArc)
        {
            ArgumentNullException.ThrowIfNull(closeShapeTool0);
            ArgumentNullException.ThrowIfNull(leadPoint0);
            bool? Check(UnitPoint inPoint, UnitPoint outPoint, CommonEnums.EArc3PDirection direction)
            {
                return CheckLeads(closeShapeTool0, LeadShapes(leadPoint0, inPoint, outPoint, direction, direction), inPoint, outPoint, bool0, bool1);
            }

            if (leadPoint0 is OuterCloseShapeLeadPoint)
            {
                return Check(leadPoint0.LiloPointOnShape, leadPoint0.LiloPointOnShape, arc) == true;
            }
            if (leadPoint0 is AutoOrderedCommonCutLeadPoint or LastCutEdgeLeadPoint or BevelLeadPoint or MicroJointLeadPoint or CutEdgeNotCutEdgeLeadPoint)
            {
                (UnitPoint inPoint, UnitPoint outPoint) = PointsOnShape(leadPoint0);
                if (leadPoint0 is AutoOrderedCommonCutLeadPoint { IsOuterLead: true } commonCut)
                {
                    if (bool0 && !commonCut.OriginalLiPointOnShape.IsEmpty)
                    {
                        inPoint = commonCut.OriginalLiPointOnShape;
                    }
                    if (bool1 && !commonCut.OriginalLoPointOnShape.IsEmpty)
                    {
                        outPoint = commonCut.OriginalLoPointOnShape;
                    }
                }
                bool? hit = Check(inPoint, outPoint, CommonEnums.EArc3PDirection.kCCW);
                if (closeShapeTool0.IsOuterShape)
                {
                    return hit == true;
                }
                if (hit is { } crosses)
                {
                    return crosses;
                }
            }

            bool bothArcs = leadPoint0.IsLeadInAsArcSelected && leadPoint0.IsLeadOutAsArcSelected;
            return Check(leadPoint0.LiloPointOnShape, leadPoint0.LiloPointOnShape, bothArcs ? CommonEnums.EArc3PDirection.kCCW : turnedArc) == true;
        }

        public static bool CheckLeadPointCamShapeIntersection(LeadPoint leadPoint0, IEnumerable<CAMShapeTool> ienumerable0)
        {
            return CheckLeadPointCamShapeIntersection(leadPoint0, ienumerable0, CommonEnums.EArc3PDirection.kCCW, CommonEnums.EArc3PDirection.kCCW);
        }

        /// <summary>As above, but the lead arcs turn according to the cutting direction of the lead point.</summary>
        public static bool CheckLeadPointCamShapeIntersectionV2(LeadPoint leadPoint0, IEnumerable<CAMShapeTool> ienumerable0)
        {
            ArgumentNullException.ThrowIfNull(leadPoint0);
            bool clockwise = leadPoint0.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CW;
            return clockwise
                ? CheckLeadPointCamShapeIntersection(leadPoint0, ienumerable0, CommonEnums.EArc3PDirection.kCCW, CommonEnums.EArc3PDirection.kCW)
                : CheckLeadPointCamShapeIntersection(leadPoint0, ienumerable0, CommonEnums.EArc3PDirection.kCW, CommonEnums.EArc3PDirection.kCCW);
        }

        private static bool CheckLeadPointCamShapeIntersection(LeadPoint leadPoint0, IEnumerable<CAMShapeTool> ienumerable0, CommonEnums.EArc3PDirection arc, CommonEnums.EArc3PDirection turnedArc)
        {
            ArgumentNullException.ThrowIfNull(leadPoint0);
            ArgumentNullException.ThrowIfNull(ienumerable0);
            IReadOnlyList<CAMShapeTool> nestedShapes = ienumerable0 as IReadOnlyList<CAMShapeTool> ?? [.. ienumerable0];

            // A lead outside its part must miss every other part, and the hole the part may be nested in.
            bool HitsOtherParts(UnitPoint inPoint, UnitPoint outPoint, CommonEnums.EArc3PDirection inArc, CommonEnums.EArc3PDirection outArc)
            {
                return LeadsHitNestedShapes(nestedShapes, LeadShapes(leadPoint0, inPoint, outPoint, inArc, outArc))
                    || LeadsHitSurroundingHole(nestedShapes, leadPoint0, LeadShapes(leadPoint0, inPoint, outPoint, CommonEnums.EArc3PDirection.kCCW, CommonEnums.EArc3PDirection.kCCW));
            }

            if (leadPoint0 is OuterCloseShapeLeadPoint)
            {
                return HitsOtherParts(leadPoint0.LiloPointOnShape, leadPoint0.LiloPointOnShape, arc, arc);
            }
            if (leadPoint0 is BevelLeadPoint or CutEdgeNotCutEdgeLeadPoint)
            {
                (UnitPoint inPoint, UnitPoint outPoint) = PointsOnShape(leadPoint0);
                return HitsOtherParts(inPoint, outPoint, arc, arc);
            }
            if (leadPoint0 is LastCutEdgeLeadPoint)
            {
                _ = (CloseShapeTool?)leadPoint0.OriginalDrawObject ?? throw new UnreachableException("OriginalDrawObject has no value.");
                (UnitPoint inPoint, UnitPoint outPoint) = PointsOnShape(leadPoint0);
                bool bothArcs = leadPoint0.IsLeadInAsArcSelected && leadPoint0.IsLeadOutAsArcSelected;
                return HitsOtherParts(inPoint, outPoint, bothArcs ? CommonEnums.EArc3PDirection.kCCW : arc, arc);
            }
            if (leadPoint0 is AutoOrderedCommonCutLeadPoint { IsOuterLead: true }
                || (leadPoint0 is MicroJointLeadPoint && ((CloseShapeTool?)leadPoint0.OriginalDrawObject ?? throw new UnreachableException("OriginalDrawObject has no value.")).IsOuterShape))
            {
                (UnitPoint inPoint, UnitPoint outPoint) = PointsOnShape(leadPoint0);
                return HitsOtherParts(inPoint, outPoint, arc, arc);
            }

            // A lead inside the part only has to miss the parts nested within that contour.
            RectangleF contourBounds = leadPoint0.OriginalDrawObject is CloseShapeTool contour ? contour.CurrentLocation : RectangleF.Empty;
            (IShapeParameter leadIn, IShapeParameter leadOut) = LeadShapes(leadPoint0, leadPoint0.LiloPointOnShape, leadPoint0.LiloPointOnShape, turnedArc, turnedArc);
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

        private static RectangleF GetNonEmptyBounds(IDrawObject idrawObject_0, IDrawObject idrawObject_1)
        {
            double num = 0.001;
            List<IDrawObject> list = [idrawObject_0, idrawObject_1];
            RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(list);
            bool flag = boundingRectangle.Width.EqualsInPrecision4(0.0);
            bool flag2 = boundingRectangle.Height.EqualsInPrecision4(0.0);
            if ((flag && flag2) || (!flag && !flag2))
            {
                return boundingRectangle;
            }
            if (flag)
            {
                boundingRectangle.Width = num;
            }
            if (flag2)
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
                        CurveParameter curveParameter2 = (CurveParameter)leadShapeParameter;
                        LightCurveParameter second = new(curveParameter2.CenterPoint.XWhole, curveParameter2.CenterPoint.YWhole, curveParameter2.Radius, curveParameter2.StartPoint.XWhole, curveParameter2.StartPoint.YWhole, curveParameter2.EndPoint.XWhole, curveParameter2.EndPoint.YWhole, curveParameter2.StartAngle, curveParameter2.EndAngle, curveParameter2.Direction);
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
                        UnitPoint unitPoint_ = LineHelper.LinesIntersectPoint(lineParameter.StartPoint, lineParameter.EndPoint, new UnitPoint(lightLineParameter.X1, lightLineParameter.Y1), new UnitPoint(lightLineParameter.X2, lightLineParameter.Y2));
                        if (!unitPoint_.IsEmpty && !IsSamePointOrEmpty(unitPoint_, leadInOutPoint))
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
                        LineParameter lineParameter2 = (LineParameter)leadShapeParameter;
                        LightLineParameter line2 = new(lineParameter2.StartPoint.XWhole, lineParameter2.StartPoint.YWhole, lineParameter2.EndPoint.XWhole, lineParameter2.EndPoint.YWhole);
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

        private static bool IsSamePointOrEmpty(UnitPoint unitPoint_0, UnitPoint unitPoint_1)
        {
            if (unitPoint_0.IsEmpty)
            {
                return true;
            }
            double double_ = 0.01;
            double double_2 = 0.1;
            bool result;
            if (!(result = CircleHelper.PointInPoint(unitPoint_0, unitPoint_1, double_)))
            {
                result = CircleHelper.PointInPoint(unitPoint_0, unitPoint_1, double_2);
            }
            return result;
        }

        private static bool IsEitherLeadIntersectingFromOwnPoint(CloseShapeTool closeShapeTool_0, IShapeParameter ishapeParameter_0, IShapeParameter ishapeParameter_1, UnitPoint unitPoint_0, UnitPoint unitPoint_1, bool bool_0, bool bool_1)
        {
            List<IShapeParameter> list = [];
            if (closeShapeTool_0.IsCircle)
            {
                list.Add(closeShapeTool_0.CloseShapeParam.DrawingObjects[0].ShapeParam);
            }
            else
            {
                list = closeShapeTool_0.LineCurvesLight;
            }
            return bool_0 && bool_1
                ? IsLeadIntersectWithShape(ishapeParameter_0, list, unitPoint_0) || IsLeadIntersectWithShape(ishapeParameter_1, list, unitPoint_1)
                : bool_0 && !bool_1
                ? IsLeadIntersectWithShape(ishapeParameter_0, list, unitPoint_0)
                : !bool_0 && bool_1 && IsLeadIntersectWithShape(ishapeParameter_1, list, unitPoint_1);
        }

        public static bool IsValidForSharpCornerLeadGeneration(CloseShapeTool closeShapeTool0, int int0, int int1)
        {
            ArgumentNullException.ThrowIfNull(closeShapeTool0);
            if (int1 < 3 || int1 > closeShapeTool0.CloseShapeParam.DrawingObjects.Count || int0 < 0 || int0 >= int1)
            {
                return false;
            }

            int num = (int0 - 1) % int1;
            int index = (int0 + 1) % int1;
            if (num < 0)
            {
                num += int1;
            }
            if (closeShapeTool0.CloseShapeParam.DrawingObjects[num] is LineTool lineTool && closeShapeTool0.CloseShapeParam.DrawingObjects[index] is LineTool lineTool2)
            {
                if (Math.Abs((lineTool.LineParam.Angle % 180.0) - (lineTool2.LineParam.Angle % 180.0)) < 1.0)
                {
                    return false;
                }
                UnitPoint unitPoint = LineHelper.FindApparentIntersectPoint(lineTool, lineTool2, bool0: true, bool1: true);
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
