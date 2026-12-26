using SteelsFab.CadCam.CAM.Nesting;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Canvases;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System;
using System.Collections.Generic;
using System.Linq;
using SteelsFab.CadCam.CAM.Lead;

namespace SteelsFab.CadCam.CAM.Commands
{
    internal static class CommonCutGuideHelper
    {
        private sealed record GuideIntersection(CAMShapeTool Part, IDrawObject Edge, double Distance);

        private static GuideTool? currentArrow;

        public static CommonCutCombination? CommonCutCombination { get; private set; }

        public static void Reset()
        {
            CommonCutCombination = null;
            currentArrow = null;
        }

        public static void Initialize(CommonCanvas wpfcommonCanvas0, IReadOnlyList<CAMShapeTool>? camShapes, UnitPoint unitPoint)
        {
            ArgumentNullException.ThrowIfNull(wpfcommonCanvas0);
            if (camShapes == null || camShapes.Count == 0)
            {
                return;
            }

            Reset();
            CAMShapeTool? part = camShapes.FirstOrDefault(candidate => candidate.CAMShapeParam.RequireClosedShapeOuterLayer().IsPointInside(unitPoint));
            if (part != null)
            {
                CommonCutCombination = new CommonCutCombination { SelectedCamShape = part };
            }
            else
            {
                GuideTool.RemoveGuideFromCanvas(wpfcommonCanvas0, CommonEnums.EShape.CommonCutGuide);
            }
        }

        public static CommonCutCombination? GetCommonCutGuide(CommonCanvas wpfcommonCanvas0, UnitPoint unitPoint)
        {
            ArgumentNullException.ThrowIfNull(wpfcommonCanvas0);
            if (CommonCutCombination is not { SelectedCamShape: { } part } selection)
            {
                return CommonCutCombination;
            }

            SetArrowCursor(wpfcommonCanvas0);
            bool onArrow = IsMousePointInArrowRange(currentArrow, unitPoint);
            if (onArrow && GuideTool.IsExistOnCanvas(wpfcommonCanvas0, CommonEnums.EShape.CommonCutGuide))
            {
                SetHandCursor(wpfcommonCanvas0);
            }
            else if (!part.CAMShapeParam.RequireClosedShapeOuterLayer().IsPointInside(unitPoint))
            {
                ClearPreview(wpfcommonCanvas0, selection);
                return selection;
            }

            UpdatePreview(wpfcommonCanvas0, selection, part, unitPoint, onArrow);
            return selection;
        }

        public static bool IsMousePointInArrowRange(GuideTool? guideTool1, UnitPoint unitPoint)
        {
            return guideTool1?.GuideParam.GuideObjects is { Count: > 0 }
                && guideTool1.GetRectangle().ContainsIn4Precision(unitPoint.X, unitPoint.Y);
        }

        public static void SetArrowCursor(CommonCanvas wpfcommonCanvas0)
        {
            ArgumentNullException.ThrowIfNull(wpfcommonCanvas0);
            wpfcommonCanvas0.DirectXCanvas?.SetCursor(CommonEnums.CursorType.DefaultArrow);
            wpfcommonCanvas0.DoInvalidate();
        }

        public static void SetHandCursor(CommonCanvas wpfcommonCanvas0)
        {
            ArgumentNullException.ThrowIfNull(wpfcommonCanvas0);
            wpfcommonCanvas0.DirectXCanvas?.SetCursor(CommonEnums.CursorType.Hand);
            wpfcommonCanvas0.DoInvalidate();
        }

        public static bool CheckLinesAreParallelBasedOnGapDifference(LineTool precedingLine, LineTool line)
        {
            ArgumentNullException.ThrowIfNull(precedingLine);
            ArgumentNullException.ThrowIfNull(line);
            if (!(precedingLine.LineParam.Angle.Round(1) % 180.0).EqualsInPrecision(line.LineParam.Angle.Round(1) % 180.0, 0.1))
            {
                return false;
            }
            if (precedingLine.LineParam.Angle % 180.0 == line.LineParam.Angle % 180.0)
            {
                return true;
            }
            LineTool lineTool = (LineTool)precedingLine.Clone();
            LineTool otherLine = (LineTool)line.Clone();
            if (lineTool.LineParam.Length > otherLine.LineParam.Length)
            {
                (otherLine, lineTool) = (lineTool, otherLine);
            }
            int num = GetQuadrant(lineTool);
            int quadrant = GetQuadrant(otherLine);
            if (num != quadrant)
            {
                otherLine.RotateShape(180.0, otherLine.LineParam.StartPoint);
            }
            UnitPoint offSet = otherLine.LineParam.StartPoint - lineTool.LineParam.StartPoint;
            lineTool.Move(offSet);
            UnitPoint endPoint = otherLine.LineParam.EndPoint;
            if (lineTool.LineParam.Length != otherLine.LineParam.Length)
            {
                endPoint = HitUtil.LineEndpointFloating(otherLine.LineParam.StartPoint, ConversionHelper.DegressToRadians(otherLine.LineParam.Angle), lineTool.LineParam.Length, roundToWhole: false);
            }
            return PointHelper.Distance(endPoint, lineTool.LineParam.EndPoint) <= 0.001;
        }

        private static void ClearPreview(CommonCanvas canvas, CommonCutCombination selection)
        {
            currentArrow = null;
            selection.SelectedLine = null;
            selection.DestinationCamShape = null;
            selection.DestinationLine = null;
            GuideTool.RemoveGuideFromCanvas(canvas, CommonEnums.EShape.CommonCutGuide);
        }

        private static void UpdatePreview(CommonCanvas canvas, CommonCutCombination selection, CAMShapeTool part, UnitPoint point, bool onArrow)
        {
            CloseShapeTool contour = part.CAMShapeParam.RequireClosedShapeOuterLayer();
            int index = ShapeFinder.FindSegmentIndex(contour, point, canvas.MCoOrdinateSystem.GetHitWidth());
            if (index < 0)
            {
                if (!onArrow)
                {
                    ClearPreview(canvas, selection);
                }
                return;
            }

            if (contour.CloseShapeParam.DrawingObjects[index] is not LineTool sourceLine || LeadHelper.HasMicroJoint(sourceLine))
            {
                ClearPreview(canvas, selection);
                return;
            }

            UnitPoint midpoint = LineHelper.LineMidpoint(sourceLine.LineParam.StartPoint, sourceLine.LineParam.EndPoint);
            if (currentArrow is { } existing && selection.SelectedLine?.Id == sourceLine.Id
                && existing.GuideParam.ArrowReferencePoint.EqualsInPrecision(midpoint, 0.001))
            {
                PublishArrow(canvas, existing);
                return;
            }

            ClearPreview(canvas, selection);
            GuideTool guide = GuideTool.GetGuide(new GuideParameter(sourceLine, contour, CommonEnums.GuideType.CommonCutGuide));
            if (guide.GuideParam.GuideObjects is { Count: > 0 } && FindDestination(canvas, selection, part, sourceLine, guide))
            {
                selection.SelectedLine = sourceLine;
                currentArrow = guide;
                PublishArrow(canvas, guide);
            }
            else
            {
                canvas.DoInvalidate();
            }
        }

        private static void PublishArrow(CommonCanvas canvas, GuideTool guide)
        {
            GuideTool.RemoveGuideFromCanvas(canvas, CommonEnums.EShape.CommonCutGuide);
            canvas.DataModel.TemporaryLayer.AddGuideObject(guide);
            canvas.DoInvalidate();
        }

        private static bool FindDestination(CommonCanvas commonCanvas, CommonCutCombination selection,
            CAMShapeTool camShape, LineTool sourceLine, GuideTool guide)
        {
            double arrowAngle = guide.GuideParam.ArrowAngle;
            double length = (commonCanvas.Width > commonCanvas.Height) ? commonCanvas.Width : commonCanvas.Height;
            UnitPoint p = HitUtil.LineEndpointFloating(sourceLine.LineParam.StartPoint, ConversionHelper.DegressToRadians(arrowAngle), length, roundToWhole: false);
            LineTool line = LineTool.GetLine(new LineParameter(sourceLine.LineParam.StartPoint, p));
            UnitPoint start = LineHelper.LineMidpoint(sourceLine.LineParam.StartPoint, sourceLine.LineParam.EndPoint);
            UnitPoint p2 = HitUtil.LineEndpointFloating(start, ConversionHelper.DegressToRadians(arrowAngle + 180.0), CommonConstants.MMScan, roundToWhole: false);
            p = HitUtil.LineEndpointFloating(start, ConversionHelper.DegressToRadians(arrowAngle), length, roundToWhole: false);
            LineTool line2 = LineTool.GetLine(new LineParameter(p2, p));
            p = HitUtil.LineEndpointFloating(sourceLine.LineParam.EndPoint, ConversionHelper.DegressToRadians(arrowAngle), length, roundToWhole: false);
            LineTool line3 = LineTool.GetLine(new LineParameter(sourceLine.LineParam.EndPoint, p));
            LineTool line4 = LineTool.GetLine(new LineParameter(sourceLine.LineParam.StartPoint, sourceLine.LineParam.EndPoint));
            LineTool line5 = LineTool.GetLine(new LineParameter(line.LineParam.EndPoint, line3.LineParam.EndPoint));
            List<IDrawObject> drawObjects = [line, line4, line3, line5];
            CloseShapeTool? searchArea = CloseShapeTool.GetClosedShape(drawObjects, 0.0, keepOpenShapes: false, keepOriginals: false).FirstOrDefault();
            if (searchArea == null)
            {
                return false;
            }

            List<CAMShapeTool> candidates = [];
            foreach (CAMShapeTool candidate in commonCanvas.DataModel.ActiveLayer.Objects.OfType<CAMShapeTool>())
            {
                if (candidate == camShape || candidates.Contains(candidate))
                {
                    continue;
                }

                ManualNestingCollisionResult collision = ShapeIntersectionRemovalHelper.ManualNestingInsideCloseShapeIntersects(
                    searchArea, candidate.CAMShapeParam.RequireClosedShapeOuterLayer());
                if (collision.IntersectionResult is IntersectionDetectionHelper.IntersectionResult.Intersection
                    or IntersectionDetectionHelper.IntersectionResult.IsInside)
                {
                    candidates.Add(candidate);
                }
            }

            GuideIntersection? nearest = FindIntersections(candidates, line2).MinBy(hit => hit.Distance);
            if (nearest?.Edge is not LineTool destination || !CheckLinesAreParallelBasedOnGapDifference(sourceLine, destination))
            {
                return false;
            }

            CAMShapeTool target = nearest.Part;
            if (camShape.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId
                && camShape.CommoncutGroupId == target.CommoncutGroupId)
            {
                if (sourceLine.OperationMode.Mode != CommonEnums.EOperationMode.Cutting
                    && destination.OperationMode.Mode != CommonEnums.EOperationMode.Cutting)
                {
                    return false;
                }

                LineParameter longer = sourceLine.LineParam;
                LineParameter shorter = destination.LineParam;
                if (shorter.Length >= longer.Length)
                {
                    (longer, shorter) = (shorter, longer);
                }
                if (LineHelper.IsPointInLine(longer, shorter.StartPoint, 0.0)
                    || LineHelper.IsPointInLine(longer, shorter.EndPoint, 0.0))
                {
                    return false;
                }
            }

            if (!AreNormalsOpposite(camShape, sourceLine, target, destination))
            {
                return false;
            }

            selection.DestinationCamShape = target;
            selection.DestinationLine = destination;
            return true;
        }

        private static bool AreNormalsOpposite(CAMShapeTool firstCamShape, LineTool firstLine, CAMShapeTool secondCamShape, LineTool secondLine)
        {
            double num = GetOutwardNormalAngle(firstCamShape, firstLine);
            if (num == -1.0)
            {
                return false;
            }
            double outwardNormalAngle = GetOutwardNormalAngle(secondCamShape, secondLine);
            return outwardNormalAngle != -1.0 && Math.Abs(num - outwardNormalAngle).Round() == 180.0;
        }

        private static double GetOutwardNormalAngle(CAMShapeTool camShape, LineTool line)
        {
            double result = -1.0;
            double length = 1.0 * CommonConstants.MMScan;
            UnitPoint unitPoint = LineHelper.LineMidpoint(line.LineParam.StartPoint, line.LineParam.EndPoint);
            UnitPoint offsetPoint = HitUtil.LineEndpointFloating(unitPoint, ConversionHelper.DegressToRadians(line.LineParam.Angle + 90.0), length, roundToWhole: false);
            if (camShape.CAMShapeParam.RequireClosedShapeOuterLayer().IsPointInside(offsetPoint))
            {
                return LineHelper.LineAngle(offsetPoint, unitPoint);
            }
            offsetPoint = HitUtil.LineEndpointFloating(unitPoint, ConversionHelper.DegressToRadians(line.LineParam.Angle - 90.0), length, roundToWhole: false);
            return camShape.CAMShapeParam.RequireClosedShapeOuterLayer().IsPointInside(offsetPoint)
                ? LineHelper.LineAngle(offsetPoint, unitPoint)
                : result;
        }

        private static int GetQuadrant(LineTool line)
        {
            double num = LineHelper.LineAngle(line.LineParam.StartPoint, line.LineParam.EndPoint);
            return num is > 0.0 and <= 90.0
                ? 1
                : num is > 90.0 and <= 180.0 ? 2 : num is > 180.0 and <= 270.0 ? 3 : num is (> 270.0 and <= 360.0) or 0.0 ? 4 : -1;
        }

        private static List<GuideIntersection> FindIntersections(List<CAMShapeTool> candidates, LineTool ray)
        {
            List<GuideIntersection> intersections = [];
            foreach (CAMShapeTool part in candidates)
            {
                foreach (IDrawObject edge in part.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects)
                {
                    UnitPoint first = UnitPoint.Empty;
                    UnitPoint second = UnitPoint.Empty;
                    int count = 0;
                    switch (edge)
                    {
                        case LineTool { ObjectType: CommonEnums.EShape.Line } line:
                            count = IntersectionHelper.LineLineIntersection(ray.LineParam, line.LineParam,
                                CommonConstants.IntersectionTestTolerance, ref first) == 1 ? 1 : 0;
                            break;
                        case CurveTool { ObjectType: CommonEnums.EShape.Curve } curve:
                            count = IntersectionHelper.CurveLineIntersection(curve.CurveParam, ray.LineParam,
                                CommonConstants.IntersectionTestTolerance, ref first, ref second);
                            break;
                        case ArcTool { ObjectType: CommonEnums.EShape.Arc } arc:
                            CurveTool arcAsCurve = ArcHelper.ConvertArcToCurve(arc);
                            count = IntersectionHelper.CurveLineIntersection(arcAsCurve.CurveParam, ray.LineParam,
                                CommonConstants.IntersectionTestTolerance, ref first, ref second);
                            break;
                        case CircleTool { ObjectType: CommonEnums.EShape.Circle } circle:
                            UnitPoint firstExtension = UnitPoint.Empty;
                            UnitPoint secondExtension = UnitPoint.Empty;
                            count = IntersectionHelper.CircleLineIntersection(circle.CircleParam, ray.LineParam,
                                ref first, ref second, ref firstExtension, ref secondExtension);
                            break;
                        default:
                            break;
                    }

                    if (count is 1 or 2)
                    {
                        intersections.Add(new GuideIntersection(part, edge, PointHelper.Distance(ray.LineParam.StartPoint, first)));
                    }
                    if (count == 2)
                    {
                        intersections.Add(new GuideIntersection(part, edge, PointHelper.Distance(ray.LineParam.StartPoint, second)));
                    }
                }
            }
            return intersections;
        }
    }
}
