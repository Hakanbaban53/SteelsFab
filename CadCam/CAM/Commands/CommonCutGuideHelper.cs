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

        public static void Initialize(CommonCanvas wpfcommonCanvas0, IReadOnlyList<CAMShapeTool>? list0, UnitPoint unitPoint0)
        {
            ArgumentNullException.ThrowIfNull(wpfcommonCanvas0);
            if (list0 == null || list0.Count == 0)
            {
                return;
            }

            Reset();
            CAMShapeTool? part = list0.FirstOrDefault(candidate => candidate.CAMShapeParam.RequireClosedShapeOuterLayer().IsPointInside(unitPoint0));
            if (part != null)
            {
                CommonCutCombination = new CommonCutCombination { SelectedCamShape = part };
            }
            else
            {
                GuideTool.RemoveGuideFromCanvas(wpfcommonCanvas0, CommonEnums.EShape.CommonCutGuide);
            }
        }

        public static CommonCutCombination? GetCommonCutGuide(CommonCanvas wpfcommonCanvas0, UnitPoint unitPoint0)
        {
            ArgumentNullException.ThrowIfNull(wpfcommonCanvas0);
            if (CommonCutCombination is not { SelectedCamShape: { } part } selection)
            {
                return CommonCutCombination;
            }

            SetArrowCursor(wpfcommonCanvas0);
            bool onArrow = IsMousePointInArrowRange(currentArrow, unitPoint0);
            if (onArrow && GuideTool.IsExistOnCanvas(wpfcommonCanvas0, CommonEnums.EShape.CommonCutGuide))
            {
                SetHandCursor(wpfcommonCanvas0);
            }
            else if (!part.CAMShapeParam.RequireClosedShapeOuterLayer().IsPointInside(unitPoint0))
            {
                ClearPreview(wpfcommonCanvas0, selection);
                return selection;
            }

            UpdatePreview(wpfcommonCanvas0, selection, part, unitPoint0, onArrow);
            return selection;
        }

        public static bool IsMousePointInArrowRange(GuideTool? guideTool1, UnitPoint unitPoint0)
        {
            return guideTool1?.GuideParam.GuideObjects is { Count: > 0 }
                && guideTool1.GetRectangle().ContainsIn4Precision(unitPoint0.X, unitPoint0.Y);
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

        public static bool CheckLinesAreParallelBasedOnGapDifference(LineTool lineTool0, LineTool lineTool1)
        {
            ArgumentNullException.ThrowIfNull(lineTool0);
            ArgumentNullException.ThrowIfNull(lineTool1);
            if (!(lineTool0.LineParam.Angle.Round(1) % 180.0).EqualsInPrecision(lineTool1.LineParam.Angle.Round(1) % 180.0, 0.1))
            {
                return false;
            }
            if (lineTool0.LineParam.Angle % 180.0 == lineTool1.LineParam.Angle % 180.0)
            {
                return true;
            }
            LineTool lineTool = (LineTool)lineTool0.Clone();
            LineTool lineTool2 = (LineTool)lineTool1.Clone();
            if (lineTool.LineParam.Length > lineTool2.LineParam.Length)
            {
                (lineTool2, lineTool) = (lineTool, lineTool2);
            }
            int num = Smethod11(lineTool);
            int num2 = Smethod11(lineTool2);
            if (num != num2)
            {
                lineTool2.RotateShape(180.0, lineTool2.LineParam.StartPoint);
            }
            UnitPoint offSet = lineTool2.LineParam.StartPoint - lineTool.LineParam.StartPoint;
            lineTool.Move(offSet);
            UnitPoint unitPoint_ = lineTool2.LineParam.EndPoint;
            if (lineTool.LineParam.Length != lineTool2.LineParam.Length)
            {
                unitPoint_ = HitUtil.LineEndpointFloating(lineTool2.LineParam.StartPoint, ConversionHelper.DegressToRadians(lineTool2.LineParam.Angle), lineTool.LineParam.Length, roundToWhole: false);
            }
            return PointHelper.Distance(unitPoint_, lineTool.LineParam.EndPoint) <= 0.001;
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

        private static bool FindDestination(CommonCanvas wpfcommonCanvas_0, CommonCutCombination selection,
            CAMShapeTool camshapeTool_0, LineTool lineTool_0, GuideTool guideTool_1)
        {
            double arrowAngle = guideTool_1.GuideParam.ArrowAngle;
            double double_ = (wpfcommonCanvas_0.Width > wpfcommonCanvas_0.Height) ? wpfcommonCanvas_0.Width : wpfcommonCanvas_0.Height;
            UnitPoint p = HitUtil.LineEndpointFloating(lineTool_0.LineParam.StartPoint, ConversionHelper.DegressToRadians(arrowAngle), double_, roundToWhole: false);
            LineTool line = LineTool.GetLine(new LineParameter(lineTool_0.LineParam.StartPoint, p));
            UnitPoint unitPoint_ = LineHelper.LineMidpoint(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint);
            UnitPoint p2 = HitUtil.LineEndpointFloating(unitPoint_, ConversionHelper.DegressToRadians(arrowAngle + 180.0), CommonConstants.MMScan, roundToWhole: false);
            p = HitUtil.LineEndpointFloating(unitPoint_, ConversionHelper.DegressToRadians(arrowAngle), double_, roundToWhole: false);
            LineTool line2 = LineTool.GetLine(new LineParameter(p2, p));
            p = HitUtil.LineEndpointFloating(lineTool_0.LineParam.EndPoint, ConversionHelper.DegressToRadians(arrowAngle), double_, roundToWhole: false);
            LineTool line3 = LineTool.GetLine(new LineParameter(lineTool_0.LineParam.EndPoint, p));
            LineTool line4 = LineTool.GetLine(new LineParameter(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint));
            LineTool line5 = LineTool.GetLine(new LineParameter(line.LineParam.EndPoint, line3.LineParam.EndPoint));
            List<IDrawObject> list2 = [line, line4, line3, line5];
            CloseShapeTool? searchArea = CloseShapeTool.GetClosedShape(list2, 0.0, bool0: false, bool1: false).FirstOrDefault();
            if (searchArea == null)
            {
                return false;
            }

            List<CAMShapeTool> candidates = [];
            foreach (CAMShapeTool candidate in wpfcommonCanvas_0.DataModel.ActiveLayer.Objects.OfType<CAMShapeTool>())
            {
                if (candidate == camshapeTool_0 || candidates.Contains(candidate))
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
            if (nearest?.Edge is not LineTool destination || !CheckLinesAreParallelBasedOnGapDifference(lineTool_0, destination))
            {
                return false;
            }

            CAMShapeTool target = nearest.Part;
            if (camshapeTool_0.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId
                && camshapeTool_0.CommoncutGroupId == target.CommoncutGroupId)
            {
                if (lineTool_0.OperationMode.Mode != CommonEnums.EOperationMode.Cutting
                    && destination.OperationMode.Mode != CommonEnums.EOperationMode.Cutting)
                {
                    return false;
                }

                LineParameter longer = lineTool_0.LineParam;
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

            if (!Smethod7(camshapeTool_0, lineTool_0, target, destination))
            {
                return false;
            }

            selection.DestinationCamShape = target;
            selection.DestinationLine = destination;
            return true;
        }

        private static bool Smethod7(CAMShapeTool camshapeTool_0, LineTool lineTool_0, CAMShapeTool camshapeTool_1, LineTool lineTool_1)
        {
            double num = Smethod8(camshapeTool_0, lineTool_0);
            if (num == -1.0)
            {
                return false;
            }
            double num2 = Smethod8(camshapeTool_1, lineTool_1);
            return num2 != -1.0 && Math.Abs(num - num2).Round() == 180.0;
        }

        private static double Smethod8(CAMShapeTool camshapeTool_0, LineTool lineTool_0)
        {
            double result = -1.0;
            double double_ = 1.0 * CommonConstants.MMScan;
            UnitPoint unitPoint = LineHelper.LineMidpoint(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint);
            UnitPoint unitPoint_ = HitUtil.LineEndpointFloating(unitPoint, ConversionHelper.DegressToRadians(lineTool_0.LineParam.Angle + 90.0), double_, roundToWhole: false);
            if (camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer().IsPointInside(unitPoint_))
            {
                return LineHelper.LineAngle(unitPoint_, unitPoint);
            }
            unitPoint_ = HitUtil.LineEndpointFloating(unitPoint, ConversionHelper.DegressToRadians(lineTool_0.LineParam.Angle - 90.0), double_, roundToWhole: false);
            return camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer().IsPointInside(unitPoint_)
                ? LineHelper.LineAngle(unitPoint_, unitPoint)
                : result;
        }

        private static int Smethod11(LineTool lineTool_0)
        {
            double num = LineHelper.LineAngle(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint);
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
