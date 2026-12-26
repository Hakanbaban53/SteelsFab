using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.CAM.DrawingDialogs;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Canvases;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Diagnostics;
using System;
using System.Collections.Generic;
using System.Linq;
using SteelsFab.CadCam.CAM.Lead;

namespace SteelsFab.CadCam.CAM.Toolpaths
{
    internal static class CAxisHelper
    {
        private static bool cAxisStatus = true;

        private static bool invalidWarningPending;

        private static CAMShapeTool? camShape;

        public static List<IDrawObject> CalculateCAxis(List<IDrawObject> drawObjects, BevelCuttingType bevelCuttingType, bool isOuterShape, CommonEnums.ERotationDirection rotationDirection, ref bool isReversed, bool hasPartialBevel = false, bool continuePastLimit = true)
        {
            ArgumentNullException.ThrowIfNull(drawObjects);
            bool flag = false;
            if (isOuterShape && rotationDirection == CommonEnums.ERotationDirection.CCW)
            {
                flag = true;
            }
            else if (!isOuterShape && rotationDirection == CommonEnums.ERotationDirection.CW)
            {
                flag = true;
            }
            isOuterShape = rotationDirection == CommonEnums.ERotationDirection.CW;
            if (hasPartialBevel)
            {
                return CalculateCAxisForEdges(drawObjects, bevelCuttingType, isOuterShape, ref isReversed, continuePastLimit);
            }
            double num = 0.0;
            double roundedStartAngle = 0.0;
            double roundedEndAngle = 0.0;
            double startAngle = 0.0;
            double endAngle = 0.0;
            bool isFirstEdge = true;
            bool isFirstPass = true;
            bool hasExceededLimit = false;
            int sideFactor = (bevelCuttingType != BevelCuttingType.Top) ? 1 : 0;
            if (flag)
            {
                sideFactor = (bevelCuttingType == BevelCuttingType.Top) ? 1 : 0;
            }
            int sideCount = isOuterShape ? 2 : 3;
            num = (sideCount != 2) ? 0.0 : 360.0;
            CommonEnums.EArc3PDirection eArc3PDirection = CommonEnums.EArc3PDirection.kCW;
            drawObjects = SplitCircles(isOuterShape, drawObjects);
            drawObjects = ReplaceEllipses(drawObjects);
            List<IDrawObject> list = [];
            bool isFirstSide = true;
            list = LoopMiddleEdges(drawObjects);
            List<IDrawObject> otherDrawObjects = [];
            IDrawObject drawObject = drawObjects[0];
            int edgeIndex = 0;
            for (; edgeIndex < drawObjects.Count; edgeIndex++)
            {
                IDrawObject edge = drawObjects[edgeIndex];
                if (!isFirstSide || list.IsNullOrEmpty() || !list.Exists(otherEdge => otherEdge == edge))
                {
                    switch (edge.ObjectType)
                    {
                        case CommonEnums.EShape.Curve:
                            {
                                hasExceededLimit = false;
                                CurveTool curveTool = (CurveTool)edge;
                                startAngle = curveTool.CurveParam.StartAngle;
                                endAngle = curveTool.CurveParam.EndAngle;
                                eArc3PDirection = curveTool.CurveParam.Direction;
                                break;
                            }
                        case CommonEnums.EShape.Line:
                            {
                                hasExceededLimit = true;
                                double angle = ((LineTool)edge).LineParam.Angle;
                                startAngle = angle;
                                endAngle = angle;
                                startAngle += 180 - (sideFactor * 180);
                                endAngle += 180 - (sideFactor * 180);
                                if (startAngle >= 359.9)
                                {
                                    startAngle -= 360.0;
                                }
                                endAngle = startAngle;
                                break;
                            }
                        case CommonEnums.EShape.Circle:
                            hasExceededLimit = false;
                            startAngle = 0.0;
                            endAngle = 360.0;
                            eArc3PDirection = (rotationDirection != CommonEnums.ERotationDirection.CW) ? CommonEnums.EArc3PDirection.kCCW : CommonEnums.EArc3PDirection.kCW;
                            break;
                        case CommonEnums.EShape.Arc:
                            {
                                hasExceededLimit = false;
                                ArcTool arcTool = (ArcTool)edge;
                                startAngle = arcTool.ArcParam.StartAngle;
                                endAngle = arcTool.ArcParam.EndAngle;
                                eArc3PDirection = arcTool.ArcParam.Direction;
                                break;
                            }
                        case CommonEnums.EShape.Rectangle or CommonEnums.EShape.Ellipse or
                            CommonEnums.EShape.PolyLine or CommonEnums.EShape.Polygon or
                            CommonEnums.EShape.Text or CommonEnums.EShape.ClosedShape or
                            CommonEnums.EShape.LeadInLeadOut or CommonEnums.EShape.CAMShape or
                            CommonEnums.EShape.CuttingTool or CommonEnums.EShape.Arc2 or
                            CommonEnums.EShape.Arc3 or CommonEnums.EShape.BezierCurve or
                            CommonEnums.EShape.PolyBezierCurve or CommonEnums.EShape.Remnant or
                            CommonEnums.EShape.Dimension or CommonEnums.EShape.Insert or
                            CommonEnums.EShape.Spline or CommonEnums.EShape.MText or
                            CommonEnums.EShape.RectangleUsingHeightWidth or
                            CommonEnums.EShape.RectangleUsingStartPointEndPoint or
                            CommonEnums.EShape.LineUsingInputDialog or
                            CommonEnums.EShape.CircleUsingInputDialog or
                            CommonEnums.EShape.PolygonUsingInputDialog or
                            CommonEnums.EShape.EllipseUsingInputDialog or CommonEnums.EShape.ErrorTool or
                            CommonEnums.EShape.Point or CommonEnums.EShape.Oval or
                            CommonEnums.EShape.RadiusSlot or CommonEnums.EShape.CommonCutGuide or
                            CommonEnums.EShape.CommonCutLeadGuide or
                            CommonEnums.EShape.CommonCutLeadDirectionGuide or CommonEnums.EShape.JoinTool or
                            CommonEnums.EShape.Square or CommonEnums.EShape.EquilateralTriangle or
                            CommonEnums.EShape.Triangle or CommonEnums.EShape.IrregularShape or
                            CommonEnums.EShape.Image or CommonEnums.EShape.TextMark:
                        default:
                            break;
                    }
                    if (!hasExceededLimit)
                    {
                        if (rotationDirection == CommonEnums.ERotationDirection.CCW)
                        {
                            switch (eArc3PDirection)
                            {
                                case CommonEnums.EArc3PDirection.kCW:
                                    if (endAngle > startAngle)
                                    {
                                        startAngle = ((startAngle * Math.PI / 180.0) + (Math.PI * 2.0)) * 180.0 / Math.PI;
                                    }
                                    startAngle += 90 - (sideFactor * 180);
                                    endAngle += 90 - (sideFactor * 180);
                                    break;
                                case CommonEnums.EArc3PDirection.kCCW:
                                    if (endAngle < startAngle)
                                    {
                                        endAngle = ((endAngle * Math.PI / 180.0) + (Math.PI * 2.0)) * 180.0 / Math.PI;
                                    }
                                    startAngle += 270 - (sideFactor * 180);
                                    endAngle += 270 - (sideFactor * 180);
                                    break;
                                default:
                                    break;
                            }
                        }
                        else
                        {
                            switch (eArc3PDirection)
                            {
                                case CommonEnums.EArc3PDirection.kCW:
                                    if (endAngle > startAngle)
                                    {
                                        startAngle = ((startAngle * Math.PI / 180.0) + (Math.PI * 2.0)) * 180.0 / Math.PI;
                                    }
                                    startAngle += 90 - (sideFactor * 180);
                                    endAngle += 90 - (sideFactor * 180);
                                    break;
                                case CommonEnums.EArc3PDirection.kCCW:
                                    if (endAngle < startAngle)
                                    {
                                        endAngle = ((endAngle * Math.PI / 180.0) + (Math.PI * 2.0)) * 180.0 / Math.PI;
                                    }
                                    startAngle -= 90 - (sideFactor * 180);
                                    endAngle -= 90 - (sideFactor * 180);
                                    break;
                                default:
                                    break;
                            }
                        }
                        if (startAngle < 0.0 && endAngle < 0.0)
                        {
                            startAngle += 360.0;
                            endAngle += 360.0;
                        }
                        if ((startAngle >= 360.0 && endAngle >= 360.0) || (startAngle >= 267.0 && endAngle >= 450.0) || (startAngle >= 450.0 && endAngle >= 267.0))
                        {
                            startAngle -= 360.0;
                            endAngle -= 360.0;
                        }
                    }
                    roundedStartAngle = startAngle.Round(1);
                    roundedEndAngle = endAngle.Round(1);
                    endAngle -= startAngle;
                    double value = startAngle - num;
                    double positiveTurnDelta = startAngle + 360.0 - num;
                    double negativeTurnDelta = startAngle - 360.0 - num;
                    if (Math.Abs(value) <= Math.Abs(positiveTurnDelta) && Math.Abs(value) <= Math.Abs(negativeTurnDelta))
                    {
                        num = startAngle;
                    }
                    else if (Math.Abs(positiveTurnDelta) <= Math.Abs(value) && Math.Abs(positiveTurnDelta) <= Math.Abs(negativeTurnDelta))
                    {
                        num = startAngle + 360.0;
                    }
                    else if (Math.Abs(negativeTurnDelta) <= Math.Abs(value) && Math.Abs(negativeTurnDelta) <= Math.Abs(positiveTurnDelta))
                    {
                        num = startAngle - 360.0;
                    }
                    startAngle = num;
                    if (drawObjects.Count == 1)
                    {
                        if (startAngle >= -90.0 && startAngle <= 450.0 && endAngle >= -90.0 && endAngle <= 450.0)
                        {
                            roundedStartAngle = startAngle;
                        }
                    }
                    else
                    {
                        roundedStartAngle = startAngle;
                    }
                    num = startAngle + endAngle;
                    endAngle = num;
                    if (drawObjects.Count == 1)
                    {
                        if (startAngle >= -90.0 && startAngle <= 450.0 && endAngle >= -90.0 && endAngle <= 450.0)
                        {
                            roundedEndAngle = endAngle;
                            roundedStartAngle = startAngle;
                        }
                    }
                    else
                    {
                        roundedEndAngle = endAngle;
                    }
                    bool exceedsRange;
                    if ((exceedsRange = ExceedsCAxisRange(roundedStartAngle, roundedEndAngle)) && !hasExceededLimit && !otherDrawObjects.Exists(otherEdge => otherEdge == edge) && edge.OperationMode.Mode == CommonEnums.EOperationMode.Cutting)
                    {
                        switch (edge.ObjectType)
                        {
                            case CommonEnums.EShape.Curve:
                                {
                                    CurveTool curve = (CurveTool)edge;
                                    List<CurveTool>? curves = ArcHelper.BreakCurveAtBisectionalAngle(curve);
                                    if (curves != null)
                                    {
                                        drawObjects.InsertRange(edgeIndex, curves);
                                        _ = drawObjects.Remove(curve);
                                        otherDrawObjects.AddRange(curves);
                                        edgeIndex = -1;
                                        num = (sideCount != 2) ? 0.0 : 360.0;
                                        if (drawObject == edge)
                                        {
                                            drawObject = curves.First();
                                        }
                                        continue;
                                    }
                                    break;
                                }
                            case CommonEnums.EShape.Arc:
                                {
                                    ArcTool otherArcTool = (ArcTool)edge;
                                    IReadOnlyList<ArcTool>? arcs = ArcHelper.BreakArcAtBisectionalAngle(otherArcTool);
                                    if (arcs != null)
                                    {
                                        drawObjects.InsertRange(edgeIndex, arcs);
                                        _ = drawObjects.Remove(otherArcTool);
                                        otherDrawObjects.AddRange(arcs);
                                        edgeIndex = -1;
                                        num = (sideCount != 2) ? 0.0 : 360.0;
                                        if (drawObject == edge)
                                        {
                                            drawObject = arcs[0];
                                        }
                                        continue;
                                    }
                                    break;
                                }
                            case CommonEnums.EShape.Line or CommonEnums.EShape.Circle or
                                CommonEnums.EShape.Rectangle or CommonEnums.EShape.Ellipse or
                                CommonEnums.EShape.PolyLine or CommonEnums.EShape.Polygon or
                                CommonEnums.EShape.Text or CommonEnums.EShape.ClosedShape or
                                CommonEnums.EShape.LeadInLeadOut or CommonEnums.EShape.CAMShape or
                                CommonEnums.EShape.CuttingTool or CommonEnums.EShape.Arc2 or
                                CommonEnums.EShape.Arc3 or CommonEnums.EShape.BezierCurve or
                                CommonEnums.EShape.PolyBezierCurve or CommonEnums.EShape.Remnant or
                                CommonEnums.EShape.Dimension or CommonEnums.EShape.Insert or
                                CommonEnums.EShape.Spline or CommonEnums.EShape.MText or
                                CommonEnums.EShape.RectangleUsingHeightWidth or
                                CommonEnums.EShape.RectangleUsingStartPointEndPoint or
                                CommonEnums.EShape.LineUsingInputDialog or
                                CommonEnums.EShape.CircleUsingInputDialog or
                                CommonEnums.EShape.PolygonUsingInputDialog or
                                CommonEnums.EShape.EllipseUsingInputDialog or CommonEnums.EShape.ErrorTool or
                                CommonEnums.EShape.Point or CommonEnums.EShape.Oval or
                                CommonEnums.EShape.RadiusSlot or CommonEnums.EShape.CommonCutGuide or
                                CommonEnums.EShape.CommonCutLeadGuide or
                                CommonEnums.EShape.CommonCutLeadDirectionGuide or CommonEnums.EShape.JoinTool or
                                CommonEnums.EShape.Square or CommonEnums.EShape.EquilateralTriangle or
                                CommonEnums.EShape.Triangle or CommonEnums.EShape.IrregularShape or
                                CommonEnums.EShape.Image or CommonEnums.EShape.TextMark:
                            default:
                                break;
                        }
                    }
                    if (!continuePastLimit && exceedsRange)
                    {
                        (edge.ShapeParam.Bevel ?? throw new UnreachableException("Bevel has no value.")).CAxisStartAngle = roundedStartAngle.Round(1);
                        edge.ShapeParam.Bevel.CAxisEndAngle = roundedEndAngle.Round(1);
                        isReversed = true;
                        return drawObjects;
                    }
                    if (continuePastLimit && exceedsRange)
                    {
                        if (isFirstEdge)
                        {
                            isFirstEdge = false;
                        }
                        else if (drawObjects[0] == drawObject)
                        {
                            isReversed = true;
                            return drawObjects;
                        }
                        if (isFirstPass)
                        {
                            num = (sideCount != 2) ? 0.0 : 360.0;
                            List<IDrawObject> thirdDrawObjects = MoveLastToFront(drawObjects);
                            drawObjects = thirdDrawObjects;
                            edgeIndex = -1;
                            continue;
                        }
                    }
                    (edge.ShapeParam.Bevel ?? throw new UnreachableException("Bevel has no value.")).CAxisStartAngle = roundedStartAngle.Round(1);
                    edge.ShapeParam.Bevel.CAxisEndAngle = roundedEndAngle.Round(1);
                }
            }
            if (isFirstSide)
            {
                SetCAxisForIngoredObjects(drawObjects, list);
            }
            return drawObjects;
        }

        public static List<IDrawObject> CalculateCAxisForEdges(List<IDrawObject> drawObjects, BevelCuttingType bevelCuttingType, bool isOuterShape, ref bool isReversed, bool continuePastLimit = true, double startOverride = -1.0)
        {
            ArgumentNullException.ThrowIfNull(drawObjects);
            drawObjects = SplitCircles(isOuterShape, drawObjects);
            drawObjects = ReplaceEllipses(drawObjects);
            bool flag = true;
            List<IDrawObject> list = [];
            list = LoopMiddleEdges(drawObjects);
            IDrawObject drawObject = drawObjects[0];
            bool hasSplit = false;
            bool needsRestart = false;
            CommonEnums.EArc3PDirection contourDirection = (!isOuterShape) ? CommonEnums.EArc3PDirection.kCCW : CommonEnums.EArc3PDirection.kCW;
            double previousAngle = isOuterShape ? 360.0 : 0.0;
            List<IDrawObject> otherDrawObjects = [];
            int num = 0;
            for (; num < drawObjects.Count; num++)
            {
                bool rangeExceeded = false;
                bool splitNeeded = false;
                IDrawObject edge = drawObjects[num];
                if (!flag || list.IsNullOrEmpty() || !list.Exists(otherEdge => otherEdge == edge))
                {
                    CommonEnums.EArc3PDirection edgeDirection = CommonEnums.EArc3PDirection.kCW;
                    switch (edge.ObjectType)
                    {
                        case CommonEnums.EShape.Curve:
                            edgeDirection = ((CurveTool)edge).CurveParam.Direction;
                            break;
                        case CommonEnums.EShape.Line:
                            edgeDirection = (!isOuterShape) ? CommonEnums.EArc3PDirection.kCCW : CommonEnums.EArc3PDirection.kCW;
                            break;
                        case CommonEnums.EShape.Arc:
                            edgeDirection = ((ArcTool)edge).ArcParam.Direction;
                            break;
                        case CommonEnums.EShape.Circle or CommonEnums.EShape.Rectangle or
                            CommonEnums.EShape.Ellipse or CommonEnums.EShape.PolyLine or
                            CommonEnums.EShape.Polygon or CommonEnums.EShape.Text or
                            CommonEnums.EShape.ClosedShape or CommonEnums.EShape.LeadInLeadOut or
                            CommonEnums.EShape.CAMShape or CommonEnums.EShape.CuttingTool or
                            CommonEnums.EShape.Arc2 or CommonEnums.EShape.Arc3 or
                            CommonEnums.EShape.BezierCurve or CommonEnums.EShape.PolyBezierCurve or
                            CommonEnums.EShape.Remnant or CommonEnums.EShape.Dimension or
                            CommonEnums.EShape.Insert or CommonEnums.EShape.Spline or CommonEnums.EShape.MText or
                            CommonEnums.EShape.RectangleUsingHeightWidth or
                            CommonEnums.EShape.RectangleUsingStartPointEndPoint or
                            CommonEnums.EShape.LineUsingInputDialog or
                            CommonEnums.EShape.CircleUsingInputDialog or
                            CommonEnums.EShape.PolygonUsingInputDialog or
                            CommonEnums.EShape.EllipseUsingInputDialog or CommonEnums.EShape.ErrorTool or
                            CommonEnums.EShape.Point or CommonEnums.EShape.Oval or
                            CommonEnums.EShape.RadiusSlot or CommonEnums.EShape.CommonCutGuide or
                            CommonEnums.EShape.CommonCutLeadGuide or
                            CommonEnums.EShape.CommonCutLeadDirectionGuide or CommonEnums.EShape.JoinTool or
                            CommonEnums.EShape.Square or CommonEnums.EShape.EquilateralTriangle or
                            CommonEnums.EShape.Triangle or CommonEnums.EShape.IrregularShape or
                            CommonEnums.EShape.Image or CommonEnums.EShape.TextMark:
                        default:
                            break;
                    }
                    if (!TryAssignEdgeCAxis(edge, bevelCuttingType, contourDirection, edgeDirection, otherDrawObjects, ref previousAngle, ref rangeExceeded, ref splitNeeded, startOverride))
                    {
                        if (splitNeeded)
                        {
                            switch (edge.ObjectType)
                            {
                                case CommonEnums.EShape.Curve:
                                    {
                                        CurveTool curveTool = (CurveTool)edge;
                                        List<CurveTool>? curves = ArcHelper.BreakCurveAtBisectionalAngle(curveTool);
                                        if (curves != null)
                                        {
                                            drawObjects.InsertRange(num, curves);
                                            _ = drawObjects.Remove(curveTool);
                                            otherDrawObjects.AddRange(curves);
                                        }
                                        break;
                                    }
                                case CommonEnums.EShape.Arc:
                                    {
                                        ArcTool arcTool = (ArcTool)edge;
                                        IReadOnlyList<ArcTool>? arcs = ArcHelper.BreakArcAtBisectionalAngle(arcTool);
                                        if (arcs != null)
                                        {
                                            drawObjects.InsertRange(num, arcs);
                                            _ = drawObjects.Remove(arcTool);
                                            otherDrawObjects.AddRange(arcs);
                                        }
                                        break;
                                    }
                                case CommonEnums.EShape.Line or CommonEnums.EShape.Circle or
                                    CommonEnums.EShape.Rectangle or CommonEnums.EShape.Ellipse or
                                    CommonEnums.EShape.PolyLine or CommonEnums.EShape.Polygon or
                                    CommonEnums.EShape.Text or CommonEnums.EShape.ClosedShape or
                                    CommonEnums.EShape.LeadInLeadOut or CommonEnums.EShape.CAMShape or
                                    CommonEnums.EShape.CuttingTool or CommonEnums.EShape.Arc2 or
                                    CommonEnums.EShape.Arc3 or CommonEnums.EShape.BezierCurve or
                                    CommonEnums.EShape.PolyBezierCurve or CommonEnums.EShape.Remnant or
                                    CommonEnums.EShape.Dimension or CommonEnums.EShape.Insert or
                                    CommonEnums.EShape.Spline or CommonEnums.EShape.MText or
                                    CommonEnums.EShape.RectangleUsingHeightWidth or
                                    CommonEnums.EShape.RectangleUsingStartPointEndPoint or
                                    CommonEnums.EShape.LineUsingInputDialog or
                                    CommonEnums.EShape.CircleUsingInputDialog or
                                    CommonEnums.EShape.PolygonUsingInputDialog or
                                    CommonEnums.EShape.EllipseUsingInputDialog or CommonEnums.EShape.ErrorTool or
                                    CommonEnums.EShape.Point or CommonEnums.EShape.Oval or
                                    CommonEnums.EShape.RadiusSlot or CommonEnums.EShape.CommonCutGuide or
                                    CommonEnums.EShape.CommonCutLeadGuide or
                                    CommonEnums.EShape.CommonCutLeadDirectionGuide or
                                    CommonEnums.EShape.JoinTool or CommonEnums.EShape.Square or
                                    CommonEnums.EShape.EquilateralTriangle or CommonEnums.EShape.Triangle or
                                    CommonEnums.EShape.IrregularShape or CommonEnums.EShape.Image or
                                    CommonEnums.EShape.TextMark:
                                default:
                                    break;
                            }
                            if (!rangeExceeded)
                            {
                                num = -1;
                                continue;
                            }
                        }
                        if (!continuePastLimit && rangeExceeded)
                        {
                            isReversed = true;
                            return drawObjects;
                        }
                        if (rangeExceeded)
                        {
                            if (needsRestart)
                            {
                                needsRestart = false;
                            }
                            else
                            {
                                if (drawObjects[0] == drawObject)
                                {
                                    isReversed = true;
                                    return drawObjects;
                                }
                                if (splitNeeded && !hasSplit)
                                {
                                    hasSplit = true;
                                }
                            }
                            if (hasSplit)
                            {
                                List<IDrawObject> thirdDrawObjects = MoveLastToFront(drawObjects);
                                drawObjects = thirdDrawObjects;
                                num = -1;
                            }
                        }
                    }
                }
            }
            if (flag)
            {
                SetCAxisForIngoredObjects(drawObjects, list);
            }
            return drawObjects;
        }

        private static bool TryAssignEdgeCAxis(IDrawObject edge, BevelCuttingType bevelCuttingType, CommonEnums.EArc3PDirection contourDirection, CommonEnums.EArc3PDirection edgeDirection, List<IDrawObject> drawObjects, ref double previousAngle, ref bool rangeExceeded, ref bool splitNeeded, double startOverride = -1.0)
        {
            double num = 0.0;
            double roundedEndAngle = 0.0;
            double startAngle = 0.0;
            double endAngle = 0.0;
            bool flag = false;
            int sideFactor = (bevelCuttingType != BevelCuttingType.Top) ? 1 : 0;
            if (startOverride != -1.0)
            {
                previousAngle = startOverride;
            }
            switch (edge.ObjectType)
            {
                case CommonEnums.EShape.Curve:
                    {
                        flag = false;
                        CurveTool curveTool = (CurveTool)edge;
                        startAngle = curveTool.CurveParam.StartAngle;
                        endAngle = curveTool.CurveParam.EndAngle;
                        edgeDirection = curveTool.CurveParam.Direction;
                        break;
                    }
                case CommonEnums.EShape.Line:
                    {
                        flag = true;
                        double angle = ((LineTool)edge).LineParam.Angle;
                        startAngle = angle;
                        endAngle = angle;
                        startAngle += 180 - (sideFactor * 180);
                        endAngle += 180 - (sideFactor * 180);
                        if (startAngle >= 359.9)
                        {
                            startAngle -= 360.0;
                        }
                        endAngle = startAngle;
                        break;
                    }
                case CommonEnums.EShape.Arc:
                    {
                        flag = false;
                        ArcTool arcTool = (ArcTool)edge;
                        startAngle = arcTool.ArcParam.StartAngle;
                        endAngle = arcTool.ArcParam.EndAngle;
                        edgeDirection = arcTool.ArcParam.Direction;
                        break;
                    }
                case CommonEnums.EShape.Circle or CommonEnums.EShape.Rectangle or CommonEnums.EShape.Ellipse or
                    CommonEnums.EShape.PolyLine or CommonEnums.EShape.Polygon or CommonEnums.EShape.Text or
                    CommonEnums.EShape.ClosedShape or CommonEnums.EShape.LeadInLeadOut or
                    CommonEnums.EShape.CAMShape or CommonEnums.EShape.CuttingTool or CommonEnums.EShape.Arc2 or
                    CommonEnums.EShape.Arc3 or CommonEnums.EShape.BezierCurve or CommonEnums.EShape.PolyBezierCurve or
                    CommonEnums.EShape.Remnant or CommonEnums.EShape.Dimension or CommonEnums.EShape.Insert or
                    CommonEnums.EShape.Spline or CommonEnums.EShape.MText or
                    CommonEnums.EShape.RectangleUsingHeightWidth or
                    CommonEnums.EShape.RectangleUsingStartPointEndPoint or CommonEnums.EShape.LineUsingInputDialog or
                    CommonEnums.EShape.CircleUsingInputDialog or CommonEnums.EShape.PolygonUsingInputDialog or
                    CommonEnums.EShape.EllipseUsingInputDialog or CommonEnums.EShape.ErrorTool or
                    CommonEnums.EShape.Point or CommonEnums.EShape.Oval or CommonEnums.EShape.RadiusSlot or
                    CommonEnums.EShape.CommonCutGuide or CommonEnums.EShape.CommonCutLeadGuide or
                    CommonEnums.EShape.CommonCutLeadDirectionGuide or CommonEnums.EShape.JoinTool or
                    CommonEnums.EShape.Square or CommonEnums.EShape.EquilateralTriangle or
                    CommonEnums.EShape.Triangle or CommonEnums.EShape.IrregularShape or CommonEnums.EShape.Image or
                    CommonEnums.EShape.TextMark:
                default:
                    break;
            }
            if (!flag)
            {
                if (contourDirection == CommonEnums.EArc3PDirection.kCCW)
                {
                    switch (edgeDirection)
                    {
                        case CommonEnums.EArc3PDirection.kCW:
                            if (endAngle > startAngle)
                            {
                                startAngle = ((startAngle * Math.PI / 180.0) + (Math.PI * 2.0)) * 180.0 / Math.PI;
                            }
                            startAngle += 90 - (sideFactor * 180);
                            endAngle += 90 - (sideFactor * 180);
                            break;
                        case CommonEnums.EArc3PDirection.kCCW:
                            if (endAngle < startAngle)
                            {
                                endAngle = ((endAngle * Math.PI / 180.0) + (Math.PI * 2.0)) * 180.0 / Math.PI;
                            }
                            startAngle += 270 - (sideFactor * 180);
                            endAngle += 270 - (sideFactor * 180);
                            break;
                        default:
                            break;
                    }
                }
                else
                {
                    switch (edgeDirection)
                    {
                        case CommonEnums.EArc3PDirection.kCW:
                            if (endAngle > startAngle)
                            {
                                startAngle = ((startAngle * Math.PI / 180.0) + (Math.PI * 2.0)) * 180.0 / Math.PI;
                            }
                            startAngle += 90 - (sideFactor * 180);
                            endAngle += 90 - (sideFactor * 180);
                            break;
                        case CommonEnums.EArc3PDirection.kCCW:
                            if (endAngle < startAngle)
                            {
                                endAngle = ((endAngle * Math.PI / 180.0) + (Math.PI * 2.0)) * 180.0 / Math.PI;
                            }
                            startAngle -= 90 - (sideFactor * 180);
                            endAngle -= 90 - (sideFactor * 180);
                            break;
                        default:
                            break;
                    }
                }
                if (startAngle < 0.0 && endAngle < 0.0)
                {
                    startAngle += 360.0;
                    endAngle += 360.0;
                }
                if ((startAngle >= 360.0 && endAngle >= 360.0) || (startAngle >= 267.0 && endAngle >= 450.0) || (startAngle >= 450.0 && endAngle >= 267.0))
                {
                    startAngle -= 360.0;
                    endAngle -= 360.0;
                }
            }
            num = startAngle.Round(1);
            roundedEndAngle = endAngle.Round(1);
            endAngle -= startAngle;
            double value = startAngle - previousAngle;
            double positiveTurnDelta = startAngle + 360.0 - previousAngle;
            double negativeTurnDelta = startAngle - 360.0 - previousAngle;
            if (Math.Abs(value) <= Math.Abs(positiveTurnDelta) && Math.Abs(value) <= Math.Abs(negativeTurnDelta))
            {
                previousAngle = startAngle;
            }
            else if (Math.Abs(positiveTurnDelta) <= Math.Abs(value) && Math.Abs(positiveTurnDelta) <= Math.Abs(negativeTurnDelta))
            {
                previousAngle = startAngle + 360.0;
            }
            else if (Math.Abs(negativeTurnDelta) <= Math.Abs(value) && Math.Abs(negativeTurnDelta) <= Math.Abs(positiveTurnDelta))
            {
                previousAngle = startAngle - 360.0;
            }
            startAngle = previousAngle;
            if (startAngle >= -90.0 && startAngle <= 450.0 && startAngle + endAngle >= -90.0 && startAngle + endAngle <= 450.0)
            {
                num = startAngle;
            }
            previousAngle = startAngle + endAngle;
            endAngle = previousAngle;
            if (startAngle >= -90.0 && startAngle <= 450.0 && endAngle >= -90.0 && endAngle <= 450.0)
            {
                roundedEndAngle = endAngle;
                num = startAngle;
            }
            bool exceedsRange = ExceedsCAxisRange(num, roundedEndAngle);
            if (exceedsRange)
            {
                splitNeeded = false;
                rangeExceeded = true;
                if (!flag && !drawObjects.Exists(drawObject => drawObject == edge))
                {
                    splitNeeded = true;
                    rangeExceeded = false;
                }
                return false;
            }
            if (edge.ShapeParam.Bevel != null)
            {
                edge.ShapeParam.Bevel.CAxisStartAngle = num.Round(1);
                edge.ShapeParam.Bevel.CAxisEndAngle = roundedEndAngle.Round(1);
            }
            return true;
        }

        public static void SetCAxisForIngoredObjects(IList<IDrawObject> firstDrawObjects, IReadOnlyList<IDrawObject> secondDrawObjects)
        {
            if (secondDrawObjects.IsNullOrEmpty())
            {
                return;
            }
            ArgumentNullException.ThrowIfNull(firstDrawObjects);
            foreach (IDrawObject item in secondDrawObjects)
            {
                if (item.ShapeParam.Bevel == null)
                {
                    continue;
                }
                IDrawObject? drawObject = ShapeHelper.GetPreviousNonLoopShape(item, firstDrawObjects, skipLoops: false);
                IDrawObject? nextNonLoopShape = ShapeHelper.GetNextNonLoopShape(item, firstDrawObjects, skipLoops: false);
                if (drawObject != null && nextNonLoopShape != null && drawObject.ShapeParam.Bevel != null && nextNonLoopShape.ShapeParam.Bevel != null)
                {
                    if (item.ObjectType == CommonEnums.EShape.Line)
                    {
                        item.ShapeParam.Bevel.CAxisStartAngle = drawObject.ShapeParam.Bevel.CAxisEndAngle;
                        item.ShapeParam.Bevel.CAxisEndAngle = nextNonLoopShape.ShapeParam.Bevel.CAxisStartAngle;
                    }
                    else if (item.ObjectType == CommonEnums.EShape.Curve)
                    {
                        item.ShapeParam.Bevel.CAxisStartAngle = drawObject.ShapeParam.Bevel.CAxisEndAngle;
                        item.ShapeParam.Bevel.CAxisEndAngle = nextNonLoopShape.ShapeParam.Bevel.CAxisStartAngle;
                    }
                    else if (item.ObjectType == CommonEnums.EShape.Arc)
                    {
                        item.ShapeParam.Bevel.CAxisStartAngle = drawObject.ShapeParam.Bevel.CAxisEndAngle;
                        item.ShapeParam.Bevel.CAxisEndAngle = nextNonLoopShape.ShapeParam.Bevel.CAxisStartAngle;
                    }
                }
            }
        }

        private static bool ExceedsCAxisRange(double startAngle, double endAngle, int precision = 1)
        {
            if (Configuration.GetConfiguration().IsNewTorch)
            {
                return false;
            }
            bool result;
            if (!(result = IsOutsideCAxisRange(startAngle, precision)))
            {
                result = IsOutsideCAxisRange(endAngle, precision);
            }
            return result;
        }

        internal static bool IsOutsideCAxisRange(double num, int precision = 1)
        {
            return num.GreaterThanInPrecision(450.0, precision) || num.LessThanInPrecision(-90.0, precision);
        }

        private static List<IDrawObject> MoveLastToFront(List<IDrawObject> drawObjects)
        {
            List<IDrawObject> list = [];
            if (drawObjects.Count == 0)
            {
                return drawObjects;
            }
            list.Add(drawObjects.Last());
            if (drawObjects.Count == 1)
            {
                return list;
            }
            for (int i = 0; i < drawObjects.Count - 1; i++)
            {
                list.Add(drawObjects[i]);
            }
            return list;
        }

        public static bool GetCAxisStatus()
        {
            return cAxisStatus;
        }

        public static void SetCAxisStatus(bool isEnabled)
        {
            cAxisStatus = isEnabled;
        }

        public static void SetInvalidCAxisWarningMessageStatus()
        {
            invalidWarningPending = true;
        }

        public static void SetInvalidShape(CAMShapeTool? camShapeTool)
        {
            camShape ??= camShapeTool;
        }

        public static void ShowInvalidCAxisWarningMessage(CommonCanvas canvas)
        {
            if (!invalidWarningPending)
            {
                return;
            }

            invalidWarningPending = false;
            CAMShapeTool? shape = camShape;
            camShape = null;
            ArgumentNullException.ThrowIfNull(canvas);
            bool fillShape = canvas.ConfigurationSettings.IsFillPartsWithColor;
            if (canvas.PresentInvalidCAxisWarning is { } present)
            {
                void DisplayWarning()
                {
                    _ = present(new InvalidCAxisWarning(fillShape, shape));
                }

                if (CommonCanvas.Dispatcher.CheckAccess())
                {
                    DisplayWarning();
                }
                else
                {
                    CommonCanvas.Dispatcher.Post(DisplayWarning);
                }

                return;
            }

            using OverrideCursor cursor = new(canvas, Avalonia.Input.StandardCursorType.Arrow);
            DialogHelper.ShowAvaloniaDialog(canvas.GetOwnerWindow(), new FrmInvalidCAxisMessageBox(fillShape, shape));
        }

        public static void ReCalculateCAxis(BevelLeadPoint bevelLeadPoint)
        {
            ArgumentNullException.ThrowIfNull(bevelLeadPoint);
            if (bevelLeadPoint.DrawObjects != null && bevelLeadPoint.DrawObjects.Count != 0 && bevelLeadPoint.Type != BevelCuttingType.Side)
            {
                RecalculatePartialLead(bevelLeadPoint, bevelLeadPoint.Type, bevelLeadPoint.CuttingDirection, bevelLeadPoint.RequireOriginalSideCloseShape().IsOuterShape);
            }
        }

        public static void ReCalculateCAxis(LastCutEdgeLeadPoint lastCutEdgeLeadPoint)
        {
            ArgumentNullException.ThrowIfNull(lastCutEdgeLeadPoint);
            if (lastCutEdgeLeadPoint.DrawObjects != null && lastCutEdgeLeadPoint.DrawObjects.Count != 0 && lastCutEdgeLeadPoint.Type != BevelCuttingType.Side)
            {
                RecalculatePartialLead(lastCutEdgeLeadPoint, lastCutEdgeLeadPoint.Type, lastCutEdgeLeadPoint.CuttingDirection, lastCutEdgeLeadPoint.RequireOriginalSideCloseShape().IsOuterShape);
            }
        }

        private static void RecalculatePartialLead(LeadPoint leadPoint, BevelCuttingType bevelCuttingType, CommonEnums.ERotationDirection eRotationDirection, bool isOuterShape)
        {
            List<IDrawObject> list = leadPoint.DrawObjects.CloneWithSameId();
            bool isReversed = false;
            List<IDrawObject> drawObjects = CalculateCAxis(list, bevelCuttingType, isOuterShape, eRotationDirection, ref isReversed, hasPartialBevel: true);
            if (drawObjects != null)
            {
                leadPoint.DrawObjects = drawObjects;
                leadPoint.ApplySideTransitionBevels();
            }
        }

        private static List<IDrawObject> LoopMiddleEdges(List<IDrawObject> drawObjects)
        {
            List<IDrawObject> list = [];
            if (!LoopHelper.HasLoops(drawObjects))
            {
                return list;
            }
            List<List<IDrawObject>> loops = LoopHelper.GetLoops(drawObjects);
            foreach (List<IDrawObject> item in loops)
            {
                if (item.Count == 3)
                {
                    list.Add(item[1]);
                }
                else if (item.Count == 5)
                {
                    list.Add(item[2]);
                }
            }
            return list;
        }

        public static void UpdateCAxisAngles(LeadPoint? leadPoint)
        {
            if (leadPoint != null)
            {
                if (leadPoint.LeadInObject != null && leadPoint.RequireLeadInObject().ShapeParam.Bevel != null)
                {
                    (leadPoint.RequireLeadInObject().ShapeParam.Bevel ?? throw new UnreachableException("Bevel has no value.")).CAxisStartAngle = leadPoint.LeadInCAxisStartAngle;
                    (leadPoint.RequireLeadInObject().ShapeParam.Bevel ?? throw new UnreachableException("Bevel has no value.")).CAxisEndAngle = leadPoint.LeadInCAxisEndAngle;
                }
                if (leadPoint.LeadOutObject != null && leadPoint.RequireLeadOutObject().ShapeParam.Bevel != null)
                {
                    (leadPoint.RequireLeadOutObject().ShapeParam.Bevel ?? throw new UnreachableException("Bevel has no value.")).CAxisStartAngle = leadPoint.LeadOutCAxisStartAngle;
                    (leadPoint.RequireLeadOutObject().ShapeParam.Bevel ?? throw new UnreachableException("Bevel has no value.")).CAxisEndAngle = leadPoint.LeadOutCAxisEndAngle;
                }
            }
        }

        public static bool CalculateCAxisForLeadPoint(LeadPoint leadPoint, BevelCuttingType bevelCuttingType, bool isOuterShape, bool hasPartialBevel, bool isPreview)
        {
            ArgumentNullException.ThrowIfNull(leadPoint);
            List<IDrawObject> drawObjects = leadPoint.DrawObjects;
            bool result = false;
            bool isReversed = false;
            List<IDrawObject> collection = CalculateCAxis(drawObjects.CloneWithSameId(), bevelCuttingType, isOuterShape, leadPoint.CuttingDirection, ref isReversed, hasPartialBevel, isPreview);
            SetCAxisStatus(isEnabled: false);
            if (!isReversed)
            {
                leadPoint.DrawObjects.Clear();
                leadPoint.DrawObjects.AddRange(collection);
                if (result = LeadStrategyHelper.TryApplyLeadBevels(leadPoint))
                {
                    SetCAxisStatus(isEnabled: true);
                }
            }
            return result;
        }

        public static bool CalculateCAxisForLeadPointV2(LeadPoint leadPoint, BevelCuttingType bevelCuttingType, bool isOuterShape, bool hasPartialBevel, bool isPreview, bool isSilent = false)
        {
            ArgumentNullException.ThrowIfNull(leadPoint);
            List<IDrawObject> drawObjects = leadPoint.DrawObjects.CloneWithSameId();
            ShapeHelper.ReverseShapes(ref drawObjects);
            bool result = false;
            bool isReversed = false;
            List<IDrawObject> collection = CalculateCAxis(drawObjects, bevelCuttingType, isOuterShape, leadPoint.LeadCuttingDirection.ManualCuttingDirection, ref isReversed, hasPartialBevel, isPreview);
            SetCAxisStatus(isEnabled: false);
            if (!isReversed)
            {
                if (isSilent)
                {
                    leadPoint.CuttingDrawingObjects ??= [];
                    leadPoint.CuttingDrawingObjects.Clear();
                    leadPoint.CuttingDrawingObjects.AddRange(collection);
                }
                if (result = LeadStrategyHelper.TryApplyLeadBevels(leadPoint))
                {
                    SetCAxisStatus(isEnabled: true);
                }
            }
            return result;
        }

        public static List<IDrawObject>? CalculateCAxisForTranistLeadPointObjects(IReadOnlyList<IDrawObject>? drawObjects, CommonEnums.ERotationDirection rotationDirection, bool isOuterShape)
        {
            if (drawObjects == null)
            {
                return null;
            }
            bool flag = drawObjects.Any(edge => edge.ShapeParam.Bevel != null && LeadPoint.GetTransitType(edge) == BevelCuttingType.Top);
            bool hasBottom = drawObjects.Any(edge => edge.ShapeParam.Bevel != null && LeadPoint.GetTransitType(edge) == BevelCuttingType.Bottom);
            if (!flag && !hasBottom)
            {
                return null;
            }
            bool continuePastLimit = !flag || !hasBottom;
            return ForBothSides(drawObjects, flag, hasBottom, side => CalculatePartialSide(side, drawObjects, rotationDirection, isOuterShape, continuePastLimit), CombineSides);
        }

        public static List<IDrawObject>? CalculateCAxisForTranistLeadPointObjects(IReadOnlyList<IDrawObject>? drawObjects, CommonEnums.ERotationDirection rotationDirection, bool isOuterShape, bool isPreview)
        {
            if (drawObjects == null)
            {
                return null;
            }
            bool flag = drawObjects.Any(edge => edge.ShapeParam.Bevel != null && LeadPoint.GetTransitType(edge) == BevelCuttingType.Top);
            bool hasBottom = drawObjects.Any(edge => edge.ShapeParam.Bevel != null && LeadPoint.GetTransitType(edge) == BevelCuttingType.Bottom);
            return !flag && !hasBottom ? null : ForBothSides(drawObjects, flag, hasBottom, side => CalculatePartialSide(side, drawObjects, rotationDirection, isOuterShape, isPreview), CombineSides);
        }

        public static List<IDrawObject>? CalculateCAxisForTranistLeadPointObjectsV2(IReadOnlyList<IDrawObject>? drawObjects, CommonEnums.ERotationDirection rotationDirection, bool isOuterShape, bool isPreview)
        {
            if (drawObjects == null)
            {
                return null;
            }
            bool flag = drawObjects.Any(edge => edge.ShapeParam.Bevel != null && LeadPoint.GetTransitType(edge) == BevelCuttingType.Top);
            bool hasBottom = drawObjects.Any(edge => edge.ShapeParam.Bevel != null && LeadPoint.GetTransitType(edge) == BevelCuttingType.Bottom);
            return !flag && !hasBottom ? null : ForBothSides(drawObjects, flag, hasBottom, side => CalculateReversedPartialSide(side, drawObjects, rotationDirection, isOuterShape, isPreview), CombineReversedSides);
        }

        /// <summary>Calculates the sides that have a bevel; with both, the two are combined and either one failing fails all.</summary>
        private static List<IDrawObject>? ForBothSides(
            IReadOnlyList<IDrawObject> shapes,
            bool hasTop,
            bool hasBottom,
            Func<BevelCuttingType, List<IDrawObject>?> calculate,
            Func<IReadOnlyList<IDrawObject>, List<IDrawObject>, List<IDrawObject>, List<IDrawObject>?> combine)
        {
            return !hasTop || !hasBottom
                ? calculate(hasTop ? BevelCuttingType.Top : BevelCuttingType.Bottom)
                : calculate(BevelCuttingType.Top) is { } top && calculate(BevelCuttingType.Bottom) is { } bottom
                ? combine(shapes, top, bottom)
                : null;
        }

        private static List<IDrawObject>? CalculatePartialSide(BevelCuttingType bevelCuttingType, IReadOnlyList<IDrawObject> drawObjects, CommonEnums.ERotationDirection eRotationDirection, bool isOuterShape, bool continuePastLimit)
        {
            List<IDrawObject> list = drawObjects.CloneWithSameId();
            BevelVGroove bevelVGroove = new()
            {
                IsTemp = true
            };
            BevelVGroove currentBevel = bevelVGroove;
            foreach (IDrawObject item in list)
            {
                if (item.ShapeParam.Bevel != null)
                {
                    BevelCuttingType transitType = LeadPoint.GetTransitType(item);
                    if (transitType != bevelCuttingType && transitType != BevelCuttingType.Side)
                    {
                        switch (bevelCuttingType)
                        {
                            case BevelCuttingType.Top:
                                item.ShapeParam.Bevel.BottomAngle = 0.0;
                                item.ShapeParam.Bevel.BottomHeight = 0.0;
                                break;
                            case BevelCuttingType.Bottom:
                                item.ShapeParam.Bevel.TopAngle = 0.0;
                                item.ShapeParam.Bevel.TopHeight = 0.0;
                                break;
                            case BevelCuttingType.Side:
                            default:
                                break;
                        }
                        item.ShapeParam.Bevel.IsTemp = true;
                    }
                }
                else
                {
                    item.ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(currentBevel);
                }
            }
            bool isReversed = false;
            List<IDrawObject> result = CalculateCAxis(list, bevelCuttingType, isOuterShape, eRotationDirection, ref isReversed, hasPartialBevel: false, continuePastLimit);
            SetCAxisStatus(isEnabled: false);
            if (isReversed)
            {
                return null;
            }
            SetCAxisStatus(isEnabled: true);
            return result;
        }

        private static List<IDrawObject>? CalculateReversedPartialSide(BevelCuttingType bevelCuttingType, IReadOnlyList<IDrawObject> drawObjects, CommonEnums.ERotationDirection eRotationDirection, bool isOuterShape, bool continuePastLimit)
        {
            List<IDrawObject> otherDrawObjects = drawObjects.CloneWithSameId();
            ShapeHelper.ReverseShapes(ref otherDrawObjects);
            BevelVGroove bevelVGroove = new()
            {
                IsTemp = true
            };
            BevelVGroove currentBevel = bevelVGroove;
            foreach (IDrawObject item in otherDrawObjects)
            {
                if (item.ShapeParam.Bevel != null)
                {
                    BevelCuttingType transitType = LeadPoint.GetTransitType(item);
                    if (transitType != bevelCuttingType && transitType != BevelCuttingType.Side)
                    {
                        switch (bevelCuttingType)
                        {
                            case BevelCuttingType.Top:
                                item.ShapeParam.Bevel.BottomAngle = 0.0;
                                item.ShapeParam.Bevel.BottomHeight = 0.0;
                                break;
                            case BevelCuttingType.Bottom:
                                item.ShapeParam.Bevel.TopAngle = 0.0;
                                item.ShapeParam.Bevel.TopHeight = 0.0;
                                break;
                            case BevelCuttingType.Side:
                            default:
                                break;
                        }
                        item.ShapeParam.Bevel.IsTemp = true;
                    }
                }
                else
                {
                    item.ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(currentBevel);
                }
            }
            bool isReversed = false;
            List<IDrawObject> result = CalculateCAxis(otherDrawObjects, bevelCuttingType, isOuterShape, eRotationDirection, ref isReversed, hasPartialBevel: false, continuePastLimit);
            SetCAxisStatus(isEnabled: false);
            if (isReversed)
            {
                return null;
            }
            SetCAxisStatus(isEnabled: true);
            return result;
        }

        private static List<IDrawObject>? CombineSides(IReadOnlyList<IDrawObject> firstDrawObjects, List<IDrawObject> secondDrawObjects, List<IDrawObject> thirdDrawObjects)
        {
            List<List<IDrawObject>>? list = SplitIntoRuns(secondDrawObjects, IsBevelled);
            List<List<IDrawObject>>? drawObjects = SplitIntoRuns(thirdDrawObjects, IsBevelled);
            List<IDrawObject> otherDrawObjects = firstDrawObjects.CloneWithSameId();
            BevelVGroove bevelVGroove = new()
            {
                IsTemp = true
            };
            BevelVGroove currentBevel = bevelVGroove;
            for (int i = 0; i < otherDrawObjects.Count; i++)
            {
                IDrawObject drawObject = otherDrawObjects[i];
                if (drawObject != null && drawObject.ShapeParam.Bevel == null)
                {
                    drawObject.ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(currentBevel);
                }
            }
            List<List<IDrawObject>>? fourthDrawObjects = SplitIntoRuns(otherDrawObjects, IsTopBevelled);
            if (fourthDrawObjects == null)
            {
                return null;
            }
            int num = 0;
            while (true)
            {
                if (num < fourthDrawObjects.Count)
                {
                    List<IDrawObject> source = fourthDrawObjects[num];
                    IDrawObject? otherDrawObject = source.FirstOrDefault();
                    int insertIndex = otherDrawObject == null ? -1 : otherDrawObjects.IndexOf(otherDrawObject);
                    if (otherDrawObject == null || insertIndex < 0)
                    {
                        break;
                    }
                    List<IDrawObject>? matchedRun = null;
                    for (int j = 0; j < (list ?? throw new UnreachableException("list has no value.")).Count; j++)
                    {
                        List<IDrawObject> candidateRun = list[j];
                        if (candidateRun != null && candidateRun.Exists(secondDrawObject => secondDrawObject.FamilyId == otherDrawObject.FamilyId))
                        {
                            matchedRun = candidateRun;
                            break;
                        }
                    }
                    if (matchedRun != null)
                    {
                        List<IDrawObject> mergedEdges = [];
                        for (int index = 0; index < matchedRun.Count; index++)
                        {
                            IDrawObject thirdDrawObject = matchedRun[index];
                            if (thirdDrawObject != null)
                            {
                                IDrawObject? fourthDrawObject = otherDrawObjects.FirstOrDefault(secondDrawObject => secondDrawObject.FamilyId == thirdDrawObject.FamilyId);
                                if (fourthDrawObject != null)
                                {
                                    mergedEdges.Add(fourthDrawObject);
                                }
                            }
                        }
                        otherDrawObjects.InsertRange(insertIndex, matchedRun);
                        mergedEdges.ForEach(item =>
                        {
                            _ = otherDrawObjects.Remove(item);
                        });
                        _ = list.Remove(matchedRun);
                    }
                    num++;
                    continue;
                }
                List<List<IDrawObject>>? bottomRuns = SplitIntoRuns(otherDrawObjects, IsBottomBevelled);
                if (bottomRuns == null)
                {
                    return null;
                }
                int runIndex = 0;
                while (true)
                {
                    if (runIndex < bottomRuns.Count)
                    {
                        List<IDrawObject> otherSource = bottomRuns[runIndex];
                        IDrawObject? edge = otherSource.FirstOrDefault();
                        int secondInsertIndex = edge == null ? -1 : otherDrawObjects.IndexOf(edge);
                        if (edge == null || secondInsertIndex < 0)
                        {
                            break;
                        }
                        List<IDrawObject>? secondMatchedRun = null;
                        for (int runNumber = 0; runNumber < (drawObjects ?? throw new UnreachableException("list2 has no value.")).Count; runNumber++)
                        {
                            List<IDrawObject> secondCandidateRun = drawObjects[runNumber];
                            if (secondCandidateRun != null && secondCandidateRun.Exists(secondDrawObject => secondDrawObject.FamilyId == edge.FamilyId))
                            {
                                secondMatchedRun = secondCandidateRun;
                                break;
                            }
                        }
                        if (secondMatchedRun != null)
                        {
                            List<IDrawObject> secondMergedEdges = [];
                            for (int edgeNumber = 0; edgeNumber < secondMatchedRun.Count; edgeNumber++)
                            {
                                IDrawObject otherEdge = secondMatchedRun[edgeNumber];
                                if (otherEdge != null)
                                {
                                    IDrawObject? fifthDrawObject = otherDrawObjects.FirstOrDefault(secondDrawObject => secondDrawObject.FamilyId == otherEdge.FamilyId);
                                    if (fifthDrawObject != null)
                                    {
                                        secondMergedEdges.Add(fifthDrawObject);
                                    }
                                }
                            }
                            otherDrawObjects.InsertRange(secondInsertIndex, secondMatchedRun);
                            secondMergedEdges.ForEach(item =>
                            {
                                _ = otherDrawObjects.Remove(item);
                            });
                            _ = drawObjects.Remove(secondMatchedRun);
                        }
                        runIndex++;
                        continue;
                    }
                    foreach (IDrawObject secondEdge in otherDrawObjects)
                    {
                        if (secondEdge.ShapeParam.Bevel != null && !secondEdge.ShapeParam.Bevel.IsTemp)
                        {
                            continue;
                        }
                        IDrawObject? sixthDrawObject = secondDrawObjects.FirstOrDefault(secondDrawObject => secondDrawObject.Id == secondEdge.Id || secondDrawObject.FamilyId == secondEdge.FamilyId);
                        sixthDrawObject ??= thirdDrawObjects.FirstOrDefault(secondDrawObject => secondDrawObject.Id == secondEdge.Id || secondDrawObject.FamilyId == secondEdge.FamilyId);
                        if (sixthDrawObject == null)
                        {
                            IDrawObject? previousNonLoopShape = ShapeHelper.GetPreviousNonLoopShape(secondEdge, otherDrawObjects);
                            if (previousNonLoopShape == null)
                            {
                                continue;
                            }
                            sixthDrawObject = previousNonLoopShape;
                        }
                        IBevel? bevel = BevelShapeHelper.CloneBevelParameters(sixthDrawObject.ShapeParam.Bevel);
                        if (bevel != null)
                        {
                            bevel.IsTemp = true;
                            bevel.TopAngle = 0.0;
                            bevel.TopHeight = 0.0;
                            bevel.BottomAngle = 0.0;
                            bevel.BottomHeight = 0.0;
                        }
                        secondEdge.ShapeParam.Bevel = bevel;
                    }
                    return otherDrawObjects;
                }
                return null;
            }
            return null;
        }

        private static List<IDrawObject>? CombineReversedSides(IReadOnlyList<IDrawObject> firstDrawObjects, List<IDrawObject> secondDrawObjects, List<IDrawObject> thirdDrawObjects)
        {
            List<IDrawObject> drawObjects = secondDrawObjects.CloneWithSameId();
            ShapeHelper.ReverseShapes(ref drawObjects);
            List<List<IDrawObject>>? list = SplitIntoRuns(drawObjects, IsBevelled);
            List<IDrawObject> otherDrawObjects = thirdDrawObjects.CloneWithSameId();
            ShapeHelper.ReverseShapes(ref otherDrawObjects);
            List<List<IDrawObject>>? fourthDrawObjects = SplitIntoRuns(otherDrawObjects, IsBevelled);
            List<IDrawObject> reversed = firstDrawObjects.CloneWithSameId();
            ShapeHelper.ReverseShapes(ref reversed);
            BevelVGroove bevelVGroove = new()
            {
                IsTemp = true
            };
            BevelVGroove currentBevel = bevelVGroove;
            for (int i = 0; i < reversed.Count; i++)
            {
                IDrawObject drawObject = reversed[i];
                if (drawObject != null && drawObject.ShapeParam.Bevel == null)
                {
                    drawObject.ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(currentBevel);
                }
            }
            List<List<IDrawObject>>? topRuns = SplitIntoRuns(reversed, IsTopBevelled);
            if (topRuns == null)
            {
                return null;
            }
            int num = 0;
            while (true)
            {
                if (num < topRuns.Count)
                {
                    List<IDrawObject> source = topRuns[num];
                    IDrawObject? otherDrawObject = source.FirstOrDefault();
                    int insertIndex = otherDrawObject == null ? -1 : reversed.IndexOf(otherDrawObject);
                    if (otherDrawObject == null || insertIndex < 0)
                    {
                        break;
                    }
                    List<IDrawObject>? matchedRun = null;
                    for (int j = 0; j < (list ?? throw new UnreachableException("list has no value.")).Count; j++)
                    {
                        List<IDrawObject> candidateRun = list[j];
                        if (candidateRun != null && candidateRun.Exists(secondDrawObject => secondDrawObject.FamilyId == otherDrawObject.FamilyId))
                        {
                            matchedRun = candidateRun;
                            break;
                        }
                    }
                    if (matchedRun != null)
                    {
                        List<IDrawObject> mergedEdges = [];
                        for (int index = 0; index < matchedRun.Count; index++)
                        {
                            IDrawObject thirdDrawObject = matchedRun[index];
                            if (thirdDrawObject != null)
                            {
                                IDrawObject? fourthDrawObject = reversed.FirstOrDefault(secondDrawObject => secondDrawObject.FamilyId == thirdDrawObject.FamilyId);
                                if (fourthDrawObject != null)
                                {
                                    mergedEdges.Add(fourthDrawObject);
                                }
                            }
                        }
                        reversed.InsertRange(insertIndex, matchedRun);
                        mergedEdges.ForEach(item =>
                        {
                            _ = reversed.Remove(item);
                        });
                        _ = list.Remove(matchedRun);
                    }
                    num++;
                    continue;
                }
                List<List<IDrawObject>>? bottomRuns = SplitIntoRuns(reversed, IsBottomBevelled);
                if (bottomRuns == null)
                {
                    return null;
                }
                int runIndex = 0;
                while (true)
                {
                    if (runIndex < bottomRuns.Count)
                    {
                        List<IDrawObject> otherSource = bottomRuns[runIndex];
                        IDrawObject? edge = otherSource.FirstOrDefault();
                        int secondInsertIndex = edge == null ? -1 : reversed.IndexOf(edge);
                        if (edge == null || secondInsertIndex < 0)
                        {
                            break;
                        }
                        List<IDrawObject>? secondMatchedRun = null;
                        for (int runNumber = 0; runNumber < (fourthDrawObjects ?? throw new UnreachableException("list2 has no value.")).Count; runNumber++)
                        {
                            List<IDrawObject> secondCandidateRun = fourthDrawObjects[runNumber];
                            if (secondCandidateRun != null && secondCandidateRun.Exists(secondDrawObject => secondDrawObject.FamilyId == edge.FamilyId))
                            {
                                secondMatchedRun = secondCandidateRun;
                                break;
                            }
                        }
                        if (secondMatchedRun != null)
                        {
                            List<IDrawObject> secondMergedEdges = [];
                            for (int edgeNumber = 0; edgeNumber < secondMatchedRun.Count; edgeNumber++)
                            {
                                IDrawObject otherEdge = secondMatchedRun[edgeNumber];
                                if (otherEdge != null)
                                {
                                    IDrawObject? fifthDrawObject = reversed.FirstOrDefault(secondDrawObject => secondDrawObject.FamilyId == otherEdge.FamilyId);
                                    if (fifthDrawObject != null)
                                    {
                                        secondMergedEdges.Add(fifthDrawObject);
                                    }
                                }
                            }
                            reversed.InsertRange(secondInsertIndex, secondMatchedRun);
                            secondMergedEdges.ForEach(item =>
                            {
                                _ = reversed.Remove(item);
                            });
                            _ = fourthDrawObjects.Remove(secondMatchedRun);
                        }
                        runIndex++;
                        continue;
                    }
                    foreach (IDrawObject secondEdge in reversed)
                    {
                        if (secondEdge.ShapeParam.Bevel != null && !secondEdge.ShapeParam.Bevel.IsTemp)
                        {
                            continue;
                        }
                        IDrawObject? sixthDrawObject = secondDrawObjects.FirstOrDefault(secondDrawObject => secondDrawObject.Id == secondEdge.Id || secondDrawObject.FamilyId == secondEdge.FamilyId);
                        sixthDrawObject ??= thirdDrawObjects.FirstOrDefault(secondDrawObject => secondDrawObject.Id == secondEdge.Id || secondDrawObject.FamilyId == secondEdge.FamilyId);
                        if (sixthDrawObject == null)
                        {
                            IDrawObject? previousNonLoopShape = ShapeHelper.GetPreviousNonLoopShape(secondEdge, reversed);
                            if (previousNonLoopShape == null)
                            {
                                continue;
                            }
                            sixthDrawObject = previousNonLoopShape;
                        }
                        IBevel? bevel = BevelShapeHelper.CloneBevelParameters(sixthDrawObject.ShapeParam.Bevel);
                        if (bevel != null)
                        {
                            bevel.IsTemp = true;
                            bevel.TopAngle = 0.0;
                            bevel.TopHeight = 0.0;
                            bevel.BottomAngle = 0.0;
                            bevel.BottomHeight = 0.0;
                        }
                        secondEdge.ShapeParam.Bevel = bevel;
                    }
                    return reversed;
                }
                return null;
            }
            return null;
        }

        private static List<List<IDrawObject>>? SplitIntoRuns(List<IDrawObject> drawObjects, Func<IDrawObject, bool> belongsToRun)
        {
            if (drawObjects.IsNullOrEmpty())
            {
                return null;
            }
            if (drawObjects.Count == 1)
            {
                List<List<IDrawObject>> list = [[.. drawObjects]];
                return list;
            }
            _ = new List<CloseShapeTool>();
            List<List<IDrawObject>> otherDrawObjects = [];
            List<IDrawObject> thirdDrawObjects = [];
            foreach (IDrawObject item in drawObjects)
            {
                if (belongsToRun(item))
                {
                    thirdDrawObjects.Add(item);
                }
                else if (thirdDrawObjects.Count > 0)
                {
                    otherDrawObjects.Add([.. thirdDrawObjects]);
                    thirdDrawObjects.Clear();
                }
            }
            if (thirdDrawObjects.Count > 0)
            {
                otherDrawObjects.Add([.. thirdDrawObjects]);
                thirdDrawObjects.Clear();
            }
            return otherDrawObjects;
        }

        private static bool IsBevelled(IDrawObject drawObject)
        {
            return !(drawObject.ShapeParam.Bevel ?? throw new UnreachableException("Bevel has no value.")).IsTemp && drawObject.OperationMode.Mode != CommonEnums.EOperationMode.MicroJoint;
        }

        private static bool IsTopBevelled(IDrawObject drawObject)
        {
            return drawObject.ShapeParam.Bevel != null && !drawObject.ShapeParam.Bevel.IsTemp && drawObject.OperationMode.Mode != CommonEnums.EOperationMode.MicroJoint && LeadPoint.GetTransitType(drawObject) == BevelCuttingType.Top;
        }

        private static bool IsBottomBevelled(IDrawObject drawObject)
        {
            return drawObject.ShapeParam.Bevel != null && !drawObject.ShapeParam.Bevel.IsTemp && drawObject.OperationMode.Mode != CommonEnums.EOperationMode.MicroJoint && LeadPoint.GetTransitType(drawObject) == BevelCuttingType.Bottom;
        }

        public static List<CloseShapeTool>? GetSplittedCloseShapesAccordingToCAxis(List<IDrawObject> drawObjects, CloseShapeTool? closeShape, BevelCuttingType bevelCuttingType, bool isInner, CommonEnums.ERotationDirection rotationDirection, bool isPreview = false)
        {
            if (drawObjects.IsNullOrEmpty())
            {
                return null;
            }
            ArgumentNullException.ThrowIfNull(closeShape);
            List<IDrawObject>? list = PrepareContourBevel(drawObjects, closeShape, bevelCuttingType, isPreview);
            if (list == null)
            {
                return null;
            }
            bool isReversed = false;
            bool isBevelAppliedOnEdges = BevelShapeHelper.IsBevelAppliedOnEdges(closeShape);
            List<CloseShapeTool> closeShapes = BuildLoopContours(list);
            if (closeShapes != null)
            {
                closeShapes.ForEach(closeShapeTool =>
                {
                    closeShapeTool.IsOuterShape = !isInner;
                });
                foreach (CloseShapeTool item in closeShapes)
                {
                    item.IsOuterShape = !isInner;
                    List<IDrawObject> drawingObjects = item.CloseShapeParam.DrawingObjects;
                    List<IDrawObject> collection = CalculateCAxis(drawingObjects.CloneWithSameId(), bevelCuttingType, !isInner, rotationDirection, ref isReversed, isBevelAppliedOnEdges);
                    if (!isReversed)
                    {
                        item.CloseShapeParam.DrawingObjects.Clear();
                        item.CloseShapeParam.DrawingObjects.AddRange(collection);
                        continue;
                    }
                    SetCAxisStatus(isEnabled: false);
                    return null;
                }
            }
            return closeShapes;
        }

        public static List<CloseShapeTool>? GetSplittedTransitCloseShapesAccordingToCAxis(List<IDrawObject>? drawObjects, CloseShapeTool? closeShape, CommonEnums.ERotationDirection rotationDirection, bool isInnerContour, bool isLastCutApplied)
        {
            if (drawObjects == null)
            {
                return null;
            }
            bool flag = drawObjects.Any(edge => edge.ShapeParam.Bevel != null && LeadPoint.GetTransitType(edge) == BevelCuttingType.Top);
            bool hasMiddleBevel = drawObjects.Any(edge => edge.ShapeParam.Bevel != null && LeadPoint.GetTransitType(edge) == BevelCuttingType.Bottom);
            if (!flag && !hasMiddleBevel)
            {
                return null;
            }
            bool hasBothBevelKinds = flag && hasMiddleBevel;
            bool continuePastLimit = true;
            if (hasBothBevelKinds)
            {
                continuePastLimit = false;
            }
            if (!hasBothBevelKinds && drawObjects.Count > 1 && isLastCutApplied)
            {
                continuePastLimit = false;
            }
            List<IDrawObject>? list = null;
            List<IDrawObject>? otherDrawObjects = null;
            List<IDrawObject>? thirdDrawObjects = null;
            List<IDrawObject>? fourthDrawObjects = null;
            if (flag)
            {
                ArgumentNullException.ThrowIfNull(closeShape);
                list = PrepareContourBevelForSides(drawObjects, closeShape, BevelCuttingType.Top, startAtFirstEdge: true);
                if (list == null)
                {
                    return null;
                }
                thirdDrawObjects = CalculatePartialSideOfContour(BevelCuttingType.Top, list, rotationDirection, isInnerContour, continuePastLimit);
                if (thirdDrawObjects == null)
                {
                    return null;
                }
                if (!hasBothBevelKinds)
                {
                    List<CloseShapeTool> closeShapes = BuildMatchingContours(thirdDrawObjects, drawObjects);
                    closeShapes?.ForEach(closeShapeTool =>
                    {
                        closeShapeTool.IsOuterShape = !isInnerContour;
                    });
                    return closeShapes;
                }
            }
            if (hasMiddleBevel)
            {
                ArgumentNullException.ThrowIfNull(closeShape);
                otherDrawObjects = PrepareContourBevelForSides(drawObjects, closeShape, BevelCuttingType.Bottom, startAtFirstEdge: true);
                if (otherDrawObjects == null)
                {
                    return null;
                }
                fourthDrawObjects = CalculatePartialSideOfContour(BevelCuttingType.Bottom, otherDrawObjects, rotationDirection, isInnerContour, continuePastLimit);
                if (fourthDrawObjects == null)
                {
                    return null;
                }
                if (!hasBothBevelKinds)
                {
                    List<CloseShapeTool> otherCloseShapes = BuildMatchingContours(fourthDrawObjects, drawObjects);
                    otherCloseShapes?.ForEach(closeShapeTool =>
                    {
                        closeShapeTool.IsOuterShape = !isInnerContour;
                    });
                    return otherCloseShapes;
                }
            }
            if (thirdDrawObjects != null && fourthDrawObjects != null)
            {
                List<IDrawObject>? firstDrawObjects = CombineSides(drawObjects, thirdDrawObjects, fourthDrawObjects);
                if (firstDrawObjects == null)
                {
                    return null;
                }
                List<CloseShapeTool> thirdCloseShapes = BuildMatchingContours(firstDrawObjects, drawObjects);
                thirdCloseShapes?.ForEach(closeShapeTool =>
                {
                    closeShapeTool.IsOuterShape = !isInnerContour;
                });
                return thirdCloseShapes;
            }
            return null;
        }

        private static List<IDrawObject>? CalculatePartialSideOfContour(BevelCuttingType bevelCuttingType, List<IDrawObject> drawObjects, CommonEnums.ERotationDirection eRotationDirection, bool isInnerContour, bool continuePastLimit)
        {
            return CalculatePartialSide(bevelCuttingType, drawObjects, eRotationDirection, !isInnerContour, continuePastLimit);
        }

        private static List<IDrawObject>? PrepareContourBevel(List<IDrawObject> drawObjects, CloseShapeTool closeShape, BevelCuttingType bevelCuttingType, bool startAtFirstEdge = false)
        {
            if (drawObjects.IsNullOrEmpty())
            {
                return null;
            }
            List<IDrawObject> otherDrawObjects = closeShape.CloseShapeParam.DrawingObjects.CloneWithSameId();
            otherDrawObjects = ShapeHelper.ArrangeShapesInContinuousOrder(otherDrawObjects, (!closeShape.IsOuterShape) ? CommonEnums.EArc3PDirection.kCCW : CommonEnums.EArc3PDirection.kCW, keepIds: true);
            if (startAtFirstEdge)
            {
                int num = otherDrawObjects.FindIndex(secondDrawObject => secondDrawObject.FamilyId == drawObjects.First().FamilyId);
                if (num >= 0)
                {
                    List<IDrawObject> list = [.. otherDrawObjects.Skip(num)];
                    list.AddRange(otherDrawObjects.Take(num));
                    otherDrawObjects = list;
                }
            }
            BevelVGroove bevelVGroove = new()
            {
                IsTemp = true
            };
            BevelVGroove currentBevel = bevelVGroove;
            foreach (IDrawObject item in otherDrawObjects)
            {
                if (item.ShapeParam.Bevel == null)
                {
                    item.ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(currentBevel);
                    continue;
                }
                item.ShapeParam.Bevel.IsTemp = true;
                switch (bevelCuttingType)
                {
                    case BevelCuttingType.Top:
                        item.ShapeParam.Bevel.TopAngle = 0.0;
                        item.ShapeParam.Bevel.TopHeight = 0.0;
                        break;
                    case BevelCuttingType.Bottom:
                        item.ShapeParam.Bevel.BottomAngle = 0.0;
                        item.ShapeParam.Bevel.BottomHeight = 0.0;
                        break;
                    case BevelCuttingType.Side:
                    default:
                        break;
                }
            }
            List<List<IDrawObject>> loops = LoopHelper.GetLoops(drawObjects);
            if (!loops.IsNullOrEmpty())
            {
                _ = drawObjects.RemoveAll(secondDrawObject => secondDrawObject.OperationMode.Mode == CommonEnums.EOperationMode.Loop);
            }
            List<List<IDrawObject>> otherLoops = LoopHelper.GetLoops(otherDrawObjects);
            if (!otherLoops.IsNullOrEmpty())
            {
                _ = otherDrawObjects.RemoveAll(secondDrawObject => secondDrawObject.OperationMode.Mode == CommonEnums.EOperationMode.Loop);
            }
            for (int index = 0; index < otherDrawObjects.Count; index++)
            {
                IDrawObject fourthDrawObject = otherDrawObjects[index];
                Tuple<int, IDrawObject>? tuple = ShapeHelper.FindWithIndex(fourthDrawObject, drawObjects, IsSameEdge);
                if (tuple != null)
                {
                    otherDrawObjects[index] = tuple.Item2;
                    drawObjects.RemoveAt(tuple.Item1);
                }
            }
            for (int removalIndex = 0; removalIndex < otherDrawObjects.Count; removalIndex++)
            {
                IDrawObject drawObject = otherDrawObjects[removalIndex];
                if (drawObject != null && drawObject.ShapeParam.Bevel != null && drawObject.ShapeParam.Bevel.IsTemp && drawObject.ShapeParam.IsGeneratedObject())
                {
                    otherDrawObjects.RemoveAt(removalIndex);
                    removalIndex--;
                }
            }
            IEnumerable<IDrawObject> enumerable = drawObjects.Where(secondDrawObject => secondDrawObject.ShapeParam.IsGeneratedObject());
            if (!enumerable.IsNullOrEmpty())
            {
                foreach (IDrawObject otherDrawObject in enumerable)
                {
                    if (otherDrawObject.OperationMode.Mode == CommonEnums.EOperationMode.Loop)
                    {
                        continue;
                    }
                    List<int> connectedShapeIndices = ShapeHelper.GetConnectedShapeIndices(otherDrawObject, otherDrawObjects);
                    if (connectedShapeIndices.IsNullOrEmpty())
                    {
                        continue;
                    }
                    int connectedIndex = connectedShapeIndices.First();
                    IDrawObject firstDrawObject = otherDrawObjects[connectedIndex];
                    if (firstDrawObject != null)
                    {
                        int matchIndex = -1;
                        matchIndex = (!ShapeHelper.IsObjectsConnected(firstDrawObject, otherDrawObject, fromStart: true)) ? ShapeHelper.GetNextIndex(connectedIndex, otherDrawObjects.Count) : connectedIndex;
                        if (matchIndex >= 0)
                        {
                            otherDrawObjects.Insert(matchIndex, otherDrawObject);
                        }
                    }
                }
            }
            if (!loops.IsNullOrEmpty())
            {
                foreach (List<IDrawObject> thirdDrawObjects in loops)
                {
                    IDrawObject fifthDrawObject = thirdDrawObjects.First();
                    IDrawObject thirdDrawObject = thirdDrawObjects.Last();
                    List<int> otherConnectedShapeIndices = ShapeHelper.GetConnectedShapeIndices(fifthDrawObject, otherDrawObjects);
                    if (otherConnectedShapeIndices.IsNullOrEmpty())
                    {
                        otherConnectedShapeIndices = ShapeHelper.GetConnectedShapeIndices(thirdDrawObject, otherDrawObjects);
                        if (!otherConnectedShapeIndices.IsNullOrEmpty())
                        {
                            otherDrawObjects.InsertRange(otherConnectedShapeIndices.First(), thirdDrawObjects);
                        }
                        continue;
                    }
                    int previousIndex = otherConnectedShapeIndices.First();
                    if (previousIndex == 0)
                    {
                        previousIndex = otherDrawObjects.Count - 1;
                    }
                    int nextIndex = ShapeHelper.GetNextIndex(previousIndex, otherDrawObjects.Count);
                    if (nextIndex >= 0)
                    {
                        otherDrawObjects.InsertRange(nextIndex, thirdDrawObjects);
                    }
                }
            }
            return otherDrawObjects;
        }

        private static bool IsSameEdge(IDrawObject firstDrawObject, IDrawObject secondDrawObject)
        {
            return firstDrawObject.Id == secondDrawObject.Id || firstDrawObject.FamilyId == secondDrawObject.FamilyId;
        }

        private static List<IDrawObject>? PrepareContourBevelForSides(List<IDrawObject> drawObjects, CloseShapeTool closeShape, BevelCuttingType bevelCuttingType, bool startAtFirstEdge = false)
        {
            if (drawObjects.IsNullOrEmpty())
            {
                return null;
            }
            List<IDrawObject> otherDrawObjects = closeShape.CloseShapeParam.DrawingObjects.CloneWithSameId();
            otherDrawObjects = ShapeHelper.ArrangeShapesInContinuousOrder(otherDrawObjects, (!closeShape.IsOuterShape) ? CommonEnums.EArc3PDirection.kCCW : CommonEnums.EArc3PDirection.kCW, keepIds: true);
            if (startAtFirstEdge)
            {
                IDrawObject? otherDrawObject = null;
                List<IDrawObject> list = [];
                for (int i = 0; i < drawObjects.Count; i++)
                {
                    IDrawObject thirdDrawObject = drawObjects[i];
                    if (thirdDrawObject == null)
                    {
                        continue;
                    }
                    int num = otherDrawObjects.FindIndex(secondDrawObject => secondDrawObject.FamilyId == thirdDrawObject.FamilyId);
                    if (num < 0)
                    {
                        (list ?? throw new UnreachableException("list has no value.")).Add(ShapeHelper.CloneDrawingObjectWithSameId(thirdDrawObject));
                        continue;
                    }
                    otherDrawObject = thirdDrawObject;
                    if (list != null && list.Count > 0)
                    {
                        otherDrawObjects.InsertRange(num, list);
                        list.Clear();
                    }
                }
                if (otherDrawObject == null)
                {
                    if (list != null && list.Count > 0)
                    {
                        otherDrawObjects.InsertRange(0, list);
                        list.Clear();
                    }
                }
                else if (list != null && list.Count > 0)
                {
                    int index = otherDrawObjects.FindIndex(secondDrawObject => secondDrawObject.FamilyId == otherDrawObject.FamilyId);
                    if (index != -1)
                    {
                        int nextIndex = ShapeHelper.GetNextIndex(index, otherDrawObjects.Count);
                        if (nextIndex != -1)
                        {
                            otherDrawObjects.InsertRange(nextIndex, list);
                            list.Clear();
                        }
                    }
                }
                if (otherDrawObject != null && list != null && list.Count > 0)
                {
                    int matchedIndex = otherDrawObjects.FindIndex(secondDrawObject => secondDrawObject.FamilyId == otherDrawObject.FamilyId);
                    if (matchedIndex != -1)
                    {
                        int otherNextIndex = ShapeHelper.GetNextIndex(matchedIndex, otherDrawObjects.Count);
                        if (otherNextIndex != -1)
                        {
                            otherDrawObjects.InsertRange(otherNextIndex, list);
                            list.Clear();
                        }
                    }
                }
                int startIndex = otherDrawObjects.FindIndex(secondDrawObject => secondDrawObject.FamilyId == drawObjects.First().FamilyId);
                if (startIndex != -1)
                {
                    List<IDrawObject> thirdDrawObjects = [.. otherDrawObjects.Skip(startIndex)];
                    thirdDrawObjects.AddRange(otherDrawObjects.Take(startIndex));
                    otherDrawObjects = thirdDrawObjects;
                }
            }
            bool flag = LoopHelper.HasLoops(otherDrawObjects);
            List<List<IDrawObject>>? loops = null;
            if (flag)
            {
                loops = LoopHelper.GetLoops(otherDrawObjects);
            }
            BevelVGroove bevelVGroove = new()
            {
                IsTemp = true
            };
            BevelVGroove currentBevel = bevelVGroove;
            foreach (IDrawObject item in otherDrawObjects)
            {
                if (item.ShapeParam.Bevel == null)
                {
                    item.ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(currentBevel);
                    continue;
                }
                item.ShapeParam.Bevel.IsTemp = true;
                switch (bevelCuttingType)
                {
                    case BevelCuttingType.Top:
                        item.ShapeParam.Bevel.TopAngle = 0.0;
                        item.ShapeParam.Bevel.TopHeight = 0.0;
                        break;
                    case BevelCuttingType.Bottom:
                        item.ShapeParam.Bevel.BottomAngle = 0.0;
                        item.ShapeParam.Bevel.BottomHeight = 0.0;
                        break;
                    case BevelCuttingType.Side:
                    default:
                        break;
                }
            }
            using (List<IDrawObject>.Enumerator enumerator = otherDrawObjects.ToList().GetEnumerator())
            {
                while (enumerator.MoveNext())
                {
                    Func<IDrawObject, bool>? func = null;
                    IDrawObject fourthDrawObject = enumerator.Current;
                    List<IDrawObject> source = drawObjects;
                    func = secondDrawObject => secondDrawObject.Id == fourthDrawObject.Id || secondDrawObject.FamilyId == fourthDrawObject.FamilyId;
                    IDrawObject? drawObject = source.FirstOrDefault(func);
                    if (drawObject == null)
                    {
                        continue;
                    }
                    List<List<IDrawObject>>? connectedLoops = null;
                    if (flag)
                    {
                        connectedLoops = LoopHelper.GetConnectedLoops(loops, fourthDrawObject);
                    }
                    int fourthDrawObjectIndex = otherDrawObjects.IndexOf(fourthDrawObject);
                    if (fourthDrawObjectIndex != -1)
                    {
                        otherDrawObjects[fourthDrawObjectIndex] = drawObject;
                    }
                    if (connectedLoops == null)
                    {
                        continue;
                    }
                    foreach (List<IDrawObject> fourthDrawObjects in connectedLoops)
                    {
                        fourthDrawObjects.ForEach(item =>
                        {
                            _ = otherDrawObjects.Remove(item);
                        });
                        _ = (loops ?? throw new UnreachableException("list3 has no value.")).Remove(fourthDrawObjects);
                    }
                }
            }
            return otherDrawObjects;
        }

        private static List<CloseShapeTool> BuildLoopContours(List<IDrawObject> drawObjects)
        {
            if (drawObjects.IsNullOrEmpty())
            {
                return [];
            }
            if (drawObjects.Count == 1)
            {
                CloseShapeTool item = CloseShapeTool.CreateCloseShapeFromShapes([.. drawObjects])
                    ?? throw new InvalidOperationException("A non-empty cutting shape list must produce a close shape.");
                List<CloseShapeTool> list = [item];
                return list;
            }
            ShapeHelper.ConvertArcToCurve(drawObjects, keepIds: true);
            ShapeHelper.ArrangeShapesInStartEndFormat(ref drawObjects);
            List<CloseShapeTool> closeShapes = [];
            List<List<IDrawObject>> otherDrawObjects = [];
            List<IDrawObject> thirdDrawObjects = [];
            foreach (IDrawObject drawObject in drawObjects)
            {
                if (drawObject.ShapeParam.Bevel != null && !drawObject.ShapeParam.Bevel.IsTemp)
                {
                    thirdDrawObjects.Add(drawObject);
                }
                else if (thirdDrawObjects.Count > 0)
                {
                    otherDrawObjects.Add([.. thirdDrawObjects]);
                    thirdDrawObjects.Clear();
                }
            }
            if (thirdDrawObjects.Count > 0)
            {
                otherDrawObjects.Add([.. thirdDrawObjects]);
                thirdDrawObjects.Clear();
            }
            for (int i = 0; i < otherDrawObjects.Count; i++)
            {
                List<IDrawObject> fourthDrawObjects = otherDrawObjects[i];
                for (int j = 0; j < fourthDrawObjects.Count; j++)
                {
                    int nextIndex = ShapeHelper.GetNextIndex(j, fourthDrawObjects.Count);
                    if (nextIndex == 0)
                    {
                        break;
                    }
                    IDrawObject thirdDrawObject = fourthDrawObjects[j];
                    IDrawObject secondDrawObject = fourthDrawObjects[nextIndex];
                    if (!ShapeHelper.IsObjectsConnected(thirdDrawObject, secondDrawObject, useFirstStart: false, useSecondStart: true))
                    {
                        List<IDrawObject> tailEdges = [.. fourthDrawObjects.Skip(nextIndex)];
                        tailEdges.ForEach(tailEdge =>
                        {
                            _ = fourthDrawObjects.Remove(tailEdge);
                        });
                        int num = otherDrawObjects.IndexOf(fourthDrawObjects);
                        int insertPosition = num + 1;
                        if (insertPosition >= otherDrawObjects.Count)
                        {
                            otherDrawObjects.Add(tailEdges);
                        }
                        else
                        {
                            otherDrawObjects.Insert(insertPosition, tailEdges);
                        }
                        break;
                    }
                }
            }
            for (int index = 0; index < otherDrawObjects.Count; index++)
            {
                List<IDrawObject> loopRun = otherDrawObjects[index];
                UnitPoint startPoint = ShapeHelper.GetStartPoint(loopRun.First());
                UnitPoint endPoint = ShapeHelper.GetEndPoint(loopRun.Last());
                for (int otherIndex = index + 1; otherIndex < otherDrawObjects.Count; otherIndex++)
                {
                    List<IDrawObject> otherRun = otherDrawObjects[otherIndex];
                    UnitPoint otherStartPoint = ShapeHelper.GetStartPoint(otherRun.First());
                    UnitPoint otherEndPoint = ShapeHelper.GetEndPoint(otherRun.Last());
                    if (!endPoint.IsConnected(otherStartPoint, CommonConstants.MeetTolerance))
                    {
                        if (startPoint.IsConnected(otherEndPoint, CommonConstants.MeetTolerance))
                        {
                            loopRun.InsertRange(0, otherRun);
                            otherDrawObjects.RemoveAt(otherIndex);
                            index--;
                            break;
                        }
                        continue;
                    }
                    loopRun.AddRange(otherRun);
                    otherDrawObjects.RemoveAt(otherIndex);
                    index--;
                    break;
                }
            }
            foreach (List<IDrawObject> otherDrawObject in otherDrawObjects)
            {
                CloseShapeTool closeShape = CloseShapeTool.CreateCloseShapeFromShapes([.. otherDrawObject])
                    ?? throw new InvalidOperationException("A connected cutting shape group must not be empty.");
                closeShapes.Add(closeShape);
            }
            return closeShapes;
        }

        private static List<CloseShapeTool> BuildMatchingContours(List<IDrawObject> firstDrawObjects, List<IDrawObject> secondDrawObjects)
        {
            if (firstDrawObjects.IsNullOrEmpty())
            {
                return [];
            }
            if (firstDrawObjects.Count == 1)
            {
                CloseShapeTool item = CloseShapeTool.CreateCloseShapeFromShapes([.. firstDrawObjects])
                    ?? throw new InvalidOperationException("A non-empty cutting shape list must produce a close shape.");
                List<CloseShapeTool> list = [item];
                return list;
            }
            List<CloseShapeTool> closeShapes = [];
            List<List<IDrawObject>> drawObjects = [];
            List<IDrawObject> otherDrawObjects = [];
            foreach (IDrawObject otherDrawObject in firstDrawObjects)
            {
                bool flag;
                if (!(flag = !(otherDrawObject.ShapeParam.Bevel ?? throw new UnreachableException("Bevel has no value.")).IsTemp) && otherDrawObject.ShapeParam.Bevel.IsTemp && secondDrawObjects.Exists(drawObject => drawObject.FamilyId == otherDrawObject.FamilyId))
                {
                    flag = true;
                }
                if (flag)
                {
                    otherDrawObjects.Add(otherDrawObject);
                }
                else if (otherDrawObjects.Count > 0)
                {
                    drawObjects.Add([.. otherDrawObjects]);
                    otherDrawObjects.Clear();
                }
            }
            if (otherDrawObjects.Count > 0)
            {
                drawObjects.Add([.. otherDrawObjects]);
                otherDrawObjects.Clear();
            }
            for (int num = 0; num < drawObjects.Count; num++)
            {
                List<IDrawObject> thirdDrawObjects = drawObjects[num];
                for (int index = 0; index < thirdDrawObjects.Count; index++)
                {
                    int nextIndex = ShapeHelper.GetNextIndex(index, thirdDrawObjects.Count);
                    if (nextIndex == 0)
                    {
                        break;
                    }
                    IDrawObject firstDrawObject = thirdDrawObjects[index];
                    IDrawObject secondDrawObject = thirdDrawObjects[nextIndex];
                    if (!ShapeHelper.IsObjectsConnected(firstDrawObject, secondDrawObject, useFirstStart: false, useSecondStart: true))
                    {
                        List<IDrawObject> fourthDrawObjects = [.. thirdDrawObjects.Skip(nextIndex)];
                        fourthDrawObjects.ForEach(matchedEdge =>
                        {
                            _ = thirdDrawObjects.Remove(matchedEdge);
                        });
                        int thirdDrawObjectsIndex = drawObjects.IndexOf(thirdDrawObjects);
                        int insertIndex = thirdDrawObjectsIndex + 1;
                        if (insertIndex >= drawObjects.Count)
                        {
                            drawObjects.Add(fourthDrawObjects);
                        }
                        else
                        {
                            drawObjects.Insert(insertIndex, fourthDrawObjects);
                        }
                        break;
                    }
                }
            }
            foreach (List<IDrawObject> contourEdges in drawObjects)
            {
                CloseShapeTool closeShape = CloseShapeTool.CreateCloseShapeFromShapes([.. contourEdges])
                    ?? throw new InvalidOperationException("A connected cutting shape group must not be empty.");
                closeShapes.Add(closeShape);
            }
            return closeShapes;
        }

        private static List<IDrawObject> SplitCircles(bool isOuterShape, List<IDrawObject> drawObjects)
        {
            List<IDrawObject> list = [];
            if (drawObjects.Any(edge => edge.ObjectType == CommonEnums.EShape.Arc))
            {
                for (int num = 0; num < drawObjects.Count; num++)
                {
                    IDrawObject drawObject = drawObjects[num];
                    if (drawObject.ObjectType != CommonEnums.EShape.Circle)
                    {
                        list.Add(drawObject);
                        continue;
                    }
                    IReadOnlyList<IDrawObject>? otherDrawObjects = CircleHelper.ConvertCircleToArcs(drawObject as CircleTool, isOuterShape, 2);
                    if (otherDrawObjects != null && otherDrawObjects.Count == 2)
                    {
                        list.AddRange(otherDrawObjects);
                    }
                }
            }
            else
            {
                for (int index = 0; index < drawObjects.Count; index++)
                {
                    IDrawObject otherDrawObject = drawObjects[index];
                    if (otherDrawObject.ObjectType != CommonEnums.EShape.Circle)
                    {
                        list.Add(otherDrawObject);
                        continue;
                    }
                    List<IDrawObject>? thirdDrawObjects = CircleHelper.ConvertCircleToCurves(otherDrawObject as CircleTool, isOuterShape, 2);
                    if (thirdDrawObjects != null && thirdDrawObjects.Count == 2)
                    {
                        list.AddRange(thirdDrawObjects);
                    }
                }
            }
            return list;
        }

        private static List<IDrawObject> ReplaceEllipses(List<IDrawObject> drawObjects)
        {
            List<IDrawObject> list = [];
            for (int i = 0; i < drawObjects.Count; i++)
            {
                IDrawObject drawObject = drawObjects[i];
                if (drawObject.ObjectType != CommonEnums.EShape.Ellipse)
                {
                    list.Add(drawObject);
                    continue;
                }
                List<IDrawObject> collection = EllipseHelper.ConvertEllipseToPolyLines((EllipseTool)drawObject);
                list.AddRange(collection);
            }
            return list;
        }

    }
}
