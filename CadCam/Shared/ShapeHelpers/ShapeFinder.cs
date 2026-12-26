using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using System.Diagnostics;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SteelsFab.CadCam.Shared.ShapeHelpers
{
    internal static class ShapeFinder
    {
        internal class ShapeHit
        {
            private UnitPoint unitPoint;

            public CAMShapeTool CamShape { get; set; }

            public IDrawObject HitObject { get; set; }

            public IDrawObject? ParentContour { get; set; }

            public UnitPoint Point
            {
                get => unitPoint;
                set => unitPoint = value;
            }

            public double LineAngle { get; set; }

            public bool IsInnerContour { get; set; }

            public BevelCuttingType BevelType { get; set; }

            public ShapeHit(IDrawObject hitObject, UnitPoint point, CAMShapeTool camShape, double lineAngle, bool isInnerContour, BevelCuttingType bevelType = BevelCuttingType.Side, IDrawObject? parentContour = null)
            {
                CamShape = camShape;
                Point = point;
                HitObject = hitObject;
                ParentContour = parentContour;
                LineAngle = lineAngle;
                IsInnerContour = isInnerContour;
                BevelType = bevelType;
            }
        }

        internal class CloseShapeHit
        {
            private UnitPoint unitPoint;

            public CAMShapeTool CamShape { get; set; }

            public CloseShapeTool Contour { get; set; }

            public int SegmentIndex { get; set; }

            public UnitPoint Point
            {
                get => unitPoint;
                set => unitPoint = value;
            }

            public double LineAngle { get; set; }

            public bool IsInnerContour { get; set; }

            public CloseShapeHit(int segmentIndex, CloseShapeTool contour, UnitPoint point, CAMShapeTool camShape, double lineAngle, bool isInnerContour)
            {
                CamShape = camShape;
                Point = point;
                Contour = contour;
                SegmentIndex = segmentIndex;
                LineAngle = lineAngle;
                IsInnerContour = isInnerContour;
            }
        }

        internal static ShapeHit? FindOutlineHit(UnitPoint unitPoint, CamCanvas camCanvas, Func<CAMShapeTool, IDrawObject, bool>? shapeFilter = null)
        {
            return camCanvas.GetCurrentCamShapes()
                .Select(shape => HitOutline(unitPoint, shape, camCanvas, shapeFilter))
                .FirstOrDefault(hit => hit != null);
        }

        internal static ShapeHit? HitOutline(UnitPoint unitPoint, CAMShapeTool camShape, CamCanvas camCanvas, Func<CAMShapeTool, IDrawObject, bool>? shapeFilter = null)
        {
            IDrawObject? hitObject = null;
            double lineAngle = 0.0;
            int innerIndex = -1;
            CAMShapeTool owner;
            UnitPoint pointOnShapeBorder = camShape.GetPointOnShapeBorder(camCanvas, unitPoint, ref hitObject, ref lineAngle, ref innerIndex);
            if (pointOnShapeBorder.IsEmpty)
            {
                return null;
            }
            if (hitObject == null)
            {
                throw new UnreachableException("A point on the border belongs to a shape.");
            }
            if (shapeFilter != null && !shapeFilter(camShape, hitObject))
            {
                return null;
            }
            owner = camShape;
            unitPoint = pointOnShapeBorder;
            bool isInner = innerIndex > -1;
            return new ShapeHit(hitObject, unitPoint, owner, lineAngle, isInner);
        }

        internal static CloseShapeHit? FindSegmentHit(UnitPoint unitPoint, CamCanvas camCanvas, Func<CAMShapeTool, IDrawObject, bool>? shapeFilter = null, Func<IDrawObject, bool>? segmentFilter = null)
        {
            ShapeHit? hit = FindOutlineHit(unitPoint, camCanvas, shapeFilter);
            return hit?.HitObject is CloseShapeTool ? GetSegmentHit(hit, unitPoint, camCanvas, segmentFilter) : null;
        }

        internal static CloseShapeHit? HitSegment(UnitPoint unitPoint, CAMShapeTool camShape, CamCanvas camCanvas, Func<CAMShapeTool, IDrawObject, bool>? shapeFilter = null, Func<IDrawObject, bool>? segmentFilter = null)
        {
            ShapeHit? hit = HitOutline(unitPoint, camShape, camCanvas, shapeFilter);
            return hit == null ? null : GetSegmentHit(hit, unitPoint, camCanvas, segmentFilter);
        }

        internal static CloseShapeHit? GetSegmentHit(ShapeHit hit, UnitPoint unitPoint, CamCanvas camCanvas, Func<IDrawObject, bool>? segmentFilter = null, double hitWidth = -1.0, bool skipLoops = true)
        {
            if (hitWidth == -1.0)
            {
                hitWidth = camCanvas.CoOrdinateSys.GetHitWidth();
            }
            CloseShapeTool closeShapeTool = (CloseShapeTool)hit.HitObject;
            int index = FindSegmentIndex(closeShapeTool, unitPoint, hitWidth, segmentFilter, skipLoops);
            return index == -1
                ? null
                : new CloseShapeHit(index, closeShapeTool, unitPoint, hit.CamShape, hit.LineAngle, hit.IsInnerContour);
        }

        internal static int FindSegmentIndex(CloseShapeTool closeShape, UnitPoint unitPoint, double hitWidth, Func<IDrawObject, bool>? segmentFilter = null, bool skipLoops = true)
        {
            IDrawObject? drawObject = null;
            List<IDrawObject> drawingObjects = closeShape.CloseShapeParam.DrawingObjects;
            int index = -1;
            for (int i = 0; i < drawingObjects.Count; i++)
            {
                bool isFound = false;
                IDrawObject segment = drawingObjects[i];
                UnitPoint[] polylinePoints = segment.GetPolylinePoints(isAllPoints: true);
                for (int j = 0; j < polylinePoints.Length - 1; j++)
                {
                    if (LineHelper.IsFloatingPointInLine(polylinePoints[j], polylinePoints[j + 1], unitPoint, hitWidth) && (segmentFilter == null || segmentFilter(segment)))
                    {
                        if (index == -1)
                        {
                            drawObject = segment;
                            index = i;
                            isFound = true;
                            break;
                        }
                        if (segment.ShapeParam.IsGenerated)
                        {
                            drawObject = segment;
                            index = i;
                            isFound = true;
                            break;
                        }
                    }
                }
                if (isFound)
                {
                    break;
                }
            }
            if (drawObject == null)
            {
                return -1;
            }
            if (skipLoops && drawObject.OperationMode.Mode == CommonEnums.EOperationMode.Loop)
            {
                bool isSkipped = false;
                int loopIndex = index;
                int count = drawingObjects.Count;
                index = ShapeHelper.GetNextIndex(index, count);
                while (drawingObjects[index].OperationMode.Mode == CommonEnums.EOperationMode.Loop)
                {
                    index = ShapeHelper.GetNextIndex(index, count);
                    if (index == loopIndex)
                    {
                        break;
                    }
                }
                if (index != loopIndex)
                {
                    _ = drawingObjects[index];
                    isSkipped = true;
                }
                if (!isSkipped)
                {
                    return -1;
                }
            }
            return index;
        }

        internal static ShapeHit? FindBorderHit(CamCanvas? camCanvas, UnitPoint unitPoint, bool includeBevels = true, bool cuttingShapesOnly = false)
        {
            return camCanvas?.GetCurrentCamShapes()?
                .Select(shape => HitBorder(camCanvas, shape, unitPoint, includeBevels, cuttingShapesOnly))
                .FirstOrDefault(hit => hit != null);
        }

        private static ShapeHit? HitBorder(CamCanvas camCanvas, CAMShapeTool camShape, UnitPoint unitPoint, bool includeBevels, bool cuttingShapesOnly)
        {
            CAMShapeTool owner;
            IDrawObject? hitObject = null;
            IDrawObject? parentContour = null;
            double lineAngle = 0.0;
            int innerIndex = -1;
            BevelCuttingType bevelType = BevelCuttingType.Side;
            UnitPoint pointOnShapeBorder = camShape.GetPointOnShapeBorder(camCanvas, unitPoint, ref hitObject, ref parentContour, ref lineAngle, ref innerIndex, ref bevelType, includeBevels, cuttingShapesOnly);
            if (pointOnShapeBorder.IsEmpty)
            {
                return null;
            }
            owner = camShape;
            unitPoint = pointOnShapeBorder;
            bool isInner = innerIndex > -1;
            return new ShapeHit(hitObject ?? throw new UnreachableException("A point on the border belongs to a shape."), unitPoint, owner, lineAngle, isInner, bevelType, parentContour);
        }

        internal static List<CAMShapeTool>? FindShapesAt(CamCanvas camCanvas, UnitPoint unitPoint, bool includeBevels = true)
        {
            IEnumerable<RTreeNode> nodes = camCanvas.DataModel.ActiveLayer.RTree.Search(unitPoint.XWhole, unitPoint.YWhole, camCanvas.CoOrdinateSys.GetHitWidth());
            List<IDrawObject> list = RTreeHelper.ExtractIDrawObjects(nodes);
            if (list.IsNullOrEmpty())
            {
                return null;
            }
            List<CAMShapeTool> camShapes = [.. list.OfType<CAMShapeTool>()];
            return camShapes.IsNullOrEmpty() ? null : FilterByBoundingBox(camShapes, unitPoint, includeBevels);
        }

        internal static List<CAMShapeTool>? FilterByBoundingBox(List<CAMShapeTool> camShapes, UnitPoint unitPoint, bool includeBevels = true)
        {
            if (camShapes != null && camShapes.Count != 0)
            {
                List<CAMShapeTool> hits = [];
                for (int i = 0; i < camShapes.Count; i++)
                {
                    CAMShapeTool camShape = camShapes[i];
                    RectangleF boundingBox = camShape.BoundingBox;
                    RectangleF topBounds = RectangleF.Empty;
                    RectangleF bottomBounds = RectangleF.Empty;
                    if (includeBevels)
                    {
                        if (camShape.CAMShapeParam.RequireClosedShapeOuterLayer().BottomBevelCloseShape != null)
                        {
                            bottomBounds = (camShape.CAMShapeParam.RequireClosedShapeOuterLayer().BottomBevelCloseShape ?? throw new UnreachableException("BottomBevelCloseShape has no value.")).BoundingBox;
                        }
                        if (camShape.CAMShapeParam.RequireClosedShapeOuterLayer().TopBevelCloseShape != null)
                        {
                            topBounds = (camShape.CAMShapeParam.RequireClosedShapeOuterLayer().TopBevelCloseShape ?? throw new UnreachableException("TopBevelCloseShape has no value.")).BoundingBox;
                        }
                    }
                    RectangleF union = RectangleF.Union(bottomBounds, boundingBox);
                    union = RectangleF.Union(union, topBounds);
                    boundingBox = union;
                    if (RectangleHelper.IsPointInsideRectangle(boundingBox, unitPoint))
                    {
                        hits.Add(camShape);
                    }
                }
                return hits;
            }
            return null;
        }

        internal static List<CloseShapeTool>? FindContoursAt(List<CAMShapeTool>? camShapes, UnitPoint unitPoint, bool includeBevels = true)
        {
            if (camShapes != null && camShapes.Count != 0)
            {
                List<CloseShapeTool> list = [];
                for (int i = 0; i < camShapes.Count; i++)
                {
                    CAMShapeTool camShape = camShapes[i];
                    if (camShape != null)
                    {
                        List<CloseShapeTool>? contoursOfShapeAt = FindContoursOfShapeAt(camShape, unitPoint, includeBevels);
                        if (contoursOfShapeAt != null)
                        {
                            list.AddRange(contoursOfShapeAt);
                        }
                    }
                }
                return list;
            }
            return null;
        }

        internal static List<CloseShapeTool>? FindContoursOfShapeAt(CAMShapeTool? camShape, UnitPoint unitPoint, bool includeBevels = true)
        {
            return camShape == null
                ? null
                : [.. new List<CloseShapeTool?> { camShape.CAMShapeParam.ClosedShapeOuterLayer }.Concat(camShape.CAMShapeParam.ClosedShapeInnerObjects).SelectMany(contour => FindContourAndBevelsAt(contour, unitPoint, includeBevels) ?? [])];
        }

        private static List<CloseShapeTool>? FindContourAndBevelsAt(CloseShapeTool? closeShape, UnitPoint unitPoint, bool includeBevels)
        {
            if (closeShape == null)
            {
                return null;
            }
            List<CloseShapeTool> list = [];
            if (includeBevels)
            {
                CloseShapeTool? bottomBevelCloseShape = closeShape.BottomBevelCloseShape;
                if (bottomBevelCloseShape != null && RectangleHelper.IsPointInsideRectangle(bottomBevelCloseShape.BoundingBox, unitPoint))
                {
                    list.Add(bottomBevelCloseShape);
                }
                CloseShapeTool? topBevelCloseShape = closeShape.TopBevelCloseShape;
                if (topBevelCloseShape != null && RectangleHelper.IsPointInsideRectangle(topBevelCloseShape.BoundingBox, unitPoint))
                {
                    list.Add(topBevelCloseShape);
                }
            }
            if (RectangleHelper.IsPointInsideRectangle(closeShape.BoundingBox, unitPoint))
            {
                list.Add(closeShape);
            }
            return list;
        }

        internal static List<IDrawObject>? FindContourObjectsAt(ICanvas canvas, List<CloseShapeTool>? closeShapes, UnitPoint unitPoint)
        {
            if (closeShapes != null && closeShapes.Count != 0)
            {
                List<IDrawObject> list = [];
                for (int i = 0; i < closeShapes.Count; i++)
                {
                    CloseShapeTool closeShapeTool = closeShapes[i];
                    if (closeShapeTool != null)
                    {
                        List<IDrawObject>? objectsOfContourAt = FindObjectsOfContourAt(canvas, closeShapeTool, unitPoint);
                        if (objectsOfContourAt != null)
                        {
                            list.AddRange(objectsOfContourAt);
                        }
                    }
                }
                return list;
            }
            return null;
        }

        internal static List<IDrawObject> FindObjectsOfContourAt(ICanvas canvas, CloseShapeTool closeShape, UnitPoint unitPoint)
        {
            return FilterUnderPoint(canvas, closeShape.CloseShapeParam.DrawingObjects, unitPoint);
        }

        internal static List<IDrawObject> FindLayerObjectsAt(ICanvas canvas, ICanvasLayer canvasLayer, UnitPoint unitPoint)
        {
            IEnumerable<RTreeNode> nodes = canvasLayer.RTree.Search(unitPoint.XWhole, unitPoint.YWhole, canvas.CoOrdinateSys.GetHitWidth());
            return FilterUnderPoint(canvas, RTreeHelper.ExtractIDrawObjects(nodes), unitPoint);
        }

        internal static List<IDrawObject> FilterUnderPoint(ICanvas canvas, IEnumerable<IDrawObject> drawObjects, UnitPoint unitPoint)
        {
            return drawObjects.IsNullOrEmpty() ? [] : [.. drawObjects.Where(item => IsUnderPoint(canvas, item, unitPoint))];
        }

        internal static bool IsUnderPoint(ICanvas canvas, IDrawObject? drawObject, UnitPoint unitPoint)
        {
            if (drawObject == null)
            {
                return false;
            }
            bool result = false;
            if (drawObject.IsCloseShape)
            {
                switch (drawObject)
                {
                    case ImageTool image when image.ObjectType == CommonEnums.EShape.Image:
                        {
                            RectangleTool displayBoundingRectangle = image.ImageParameter.DisplayBoundingRectangle;
                            if (displayBoundingRectangle != null)
                            {
                                result = RectangleHelper.IsPointInsideRectangleQuick(displayBoundingRectangle, unitPoint);
                            }
                            break;
                        }
                    case CircleTool circle when circle.ObjectType == CommonEnums.EShape.Circle:
                        if (!(result = CircleHelper.IsPointInsideCircle(circle.CircleParam, unitPoint)))
                        {
                            result = drawObject.PointInObject(canvas, unitPoint);
                        }
                        break;
                    case RectangleTool rectangle when rectangle.ObjectType == CommonEnums.EShape.Rectangle:
                        if (!(result = RectangleHelper.IsPointInsideRectangleQuick(rectangle, unitPoint)))
                        {
                            result = drawObject.PointInObject(canvas, unitPoint);
                        }
                        break;
                    case EllipseTool ellipse when ellipse.ObjectType == CommonEnums.EShape.Ellipse:
                        if (!(result = EllipseHelper.IsPointInSideEllipse(ellipse.EllipseParam, unitPoint)))
                        {
                            result = drawObject.PointInObject(canvas, unitPoint);
                        }
                        break;
                    default:
                        result = drawObject.PointInObject(canvas, unitPoint);
                        break;
                    case { ObjectType: CommonEnums.EShape.Polygon }:
                        {
                            UnitPoint[] polylinePoints = drawObject.GetPolylinePoints(isAllPoints: true);
                            List<UnitPoint> list = [.. polylinePoints.Take(polylinePoints.Length).Distinct()];
                            list.Add(polylinePoints[0]);
                            if (!(result = ShapeHelper.IsPointInsidePolygon(unitPoint, list)))
                            {
                                result = drawObject.PointInObject(canvas, unitPoint);
                            }
                            break;
                        }
                }
            }
            else
            {
                switch (drawObject)
                {
                    case Arc3Tool arc3 when arc3.ObjectType == CommonEnums.EShape.Arc3:
                        {
                            Arc3Parameter arc3Param = arc3.Arc3Param;
                            if (!(result = ArcHelper.IsPointInsideArcSegment(arc3Param.CenterPoint, arc3Param.Radius, arc3Param.StartAngle, arc3Param.EndAngle, unitPoint)))
                            {
                                result = drawObject.PointInObject(canvas, unitPoint);
                            }
                            break;
                        }
                    case { ObjectType: CommonEnums.EShape.Line }:
                        if (!drawObject.IsGuideObject())
                        {
                            result = drawObject.PointInObject(canvas, unitPoint);
                        }
                        break;
                    case { ObjectType: CommonEnums.EShape.Arc }:
                    case { ObjectType: CommonEnums.EShape.Arc2 }:
                        {
                            ArcParameter arcParam = ((ArcTool)drawObject).ArcParam;
                            if (!(result = ArcHelper.IsPointInsideArcSegment(arcParam.CenterPoint, arcParam.Radius, arcParam.StartAngle, arcParam.EndAngle, unitPoint)))
                            {
                                result = drawObject.PointInObject(canvas, unitPoint);
                            }
                            break;
                        }
                    default:
                        result = drawObject.PointInObject(canvas, unitPoint);
                        break;
                    case { ObjectType: CommonEnums.EShape.JoinTool }:
                        {
                            JointToolParameter? jointToolParameter = drawObject.ShapeParam as JointToolParameter;
                            for (int i = 0; i < (jointToolParameter ?? throw new UnreachableException("jointToolParameter has no value.")).DrawingObjects.Count; i++)
                            {
                                IDrawObject otherDrawObject = jointToolParameter.DrawingObjects[i];
                                if (result = IsUnderPoint(canvas, otherDrawObject, unitPoint))
                                {
                                    break;
                                }
                            }
                            break;
                        }
                    case CurveTool curve when curve.ObjectType == CommonEnums.EShape.Curve:
                        if (!(result = CircleHelper.IsPointInsideCircle(curve.CurveParam.CenterPoint, curve.CurveParam.Radius, unitPoint)))
                        {
                            result = drawObject.PointInObject(canvas, unitPoint);
                        }
                        break;
                }
            }
            return result;
        }

        internal static List<IDrawObject>? FilterPointInObject(ICanvas canvas, List<IDrawObject> drawObjects, UnitPoint unitPoint)
        {
            if (drawObjects != null && drawObjects.Count != 0 && !unitPoint.IsEmpty)
            {
                List<IDrawObject> list = [];
                for (int i = 0; i < drawObjects.Count; i++)
                {
                    IDrawObject drawObject = drawObjects[i];
                    if (drawObject != null && drawObject.PointInObject(canvas, unitPoint))
                    {
                        list.Add(drawObject);
                    }
                }
                return list;
            }
            return null;
        }

        internal static CAMShapeTool? FindShapeByUniqueId(CamCanvas camCanvas, string camShapeUniqeId)
        {
            return camCanvas.DataModel.DrawingObjects.Find(drawObject => drawObject is CAMShapeTool camShapeTool && camShapeTool.UniqueID.Equals(camShapeUniqeId, StringComparison.OrdinalIgnoreCase)) as CAMShapeTool;
        }
    }
}
