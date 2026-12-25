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
            private UnitPoint unitPoint_0;

            public CAMShapeTool CAMShapeTool_0 { get; set; }

            public IDrawObject IDrawObject_0 { get; set; }

            public IDrawObject? IDrawObject_1 { get; set; }

            public UnitPoint UnitPoint_0
            {
                get => unitPoint_0;
                set => unitPoint_0 = value;
            }

            public double Double_0 { get; set; }

            public bool Boolean_0 { get; set; }

            public BevelCuttingType BevelCuttingType_0 { get; set; }

            public ShapeHit(IDrawObject idrawObject_2, UnitPoint unitPoint_1, CAMShapeTool camshapeTool_1, double double_1, bool bool_1, BevelCuttingType bevelCuttingType_1 = BevelCuttingType.Side, IDrawObject? idrawObject_3 = null)
            {
                CAMShapeTool_0 = camshapeTool_1;
                UnitPoint_0 = unitPoint_1;
                IDrawObject_0 = idrawObject_2;
                IDrawObject_1 = idrawObject_3;
                Double_0 = double_1;
                Boolean_0 = bool_1;
                BevelCuttingType_0 = bevelCuttingType_1;
            }
        }

        internal class CloseShapeHit
        {
            private UnitPoint unitPoint_0;

            public CAMShapeTool CAMShapeTool_0 { get; set; }

            public CloseShapeTool CloseShapeTool_0 { get; set; }

            public int Int32_0 { get; set; }

            public UnitPoint UnitPoint_0
            {
                get => unitPoint_0;
                set => unitPoint_0 = value;
            }

            public double Double_0 { get; set; }

            public bool Boolean_0 { get; set; }

            public CloseShapeHit(int int_1, CloseShapeTool closeShapeTool_1, UnitPoint unitPoint_1, CAMShapeTool camshapeTool_1, double double_1, bool bool_1)
            {
                CAMShapeTool_0 = camshapeTool_1;
                UnitPoint_0 = unitPoint_1;
                CloseShapeTool_0 = closeShapeTool_1;
                Int32_0 = int_1;
                Double_0 = double_1;
                Boolean_0 = bool_1;
            }
        }

        internal static ShapeHit? FindOutlineHit(UnitPoint unitPoint, CamCanvas camCanvas, Func<CAMShapeTool, IDrawObject, bool>? func_0 = null)
        {
            return camCanvas.GetCurrentCamShapes()
                .Select(shape => HitOutline(unitPoint, shape, camCanvas, func_0))
                .FirstOrDefault(hit => hit != null);
        }

        internal static ShapeHit? HitOutline(UnitPoint unitPoint, CAMShapeTool camShape, CamCanvas camCanvas, Func<CAMShapeTool, IDrawObject, bool>? func_0 = null)
        {
            IDrawObject? idrawObject_ = null;
            double double_ = 0.0;
            int int_ = -1;
            CAMShapeTool cAMShapeTool;
            UnitPoint pointOnShapeBorder = camShape.GetPointOnShapeBorder(camCanvas, unitPoint, ref idrawObject_, ref double_, ref int_);
            if (pointOnShapeBorder.IsEmpty)
            {
                return null;
            }
            if (idrawObject_ == null)
            {
                throw new UnreachableException("A point on the border belongs to a shape.");
            }
            if (func_0 != null && !func_0(camShape, idrawObject_))
            {
                return null;
            }
            cAMShapeTool = camShape;
            unitPoint = pointOnShapeBorder;
            bool bool_ = int_ > -1;
            return new ShapeHit(idrawObject_, unitPoint, cAMShapeTool, double_, bool_);
        }

        internal static CloseShapeHit? FindSegmentHit(UnitPoint unitPoint, CamCanvas camCanvas, Func<CAMShapeTool, IDrawObject, bool>? func_0 = null, Func<IDrawObject, bool>? func_1 = null)
        {
            ShapeHit? hit = FindOutlineHit(unitPoint, camCanvas, func_0);
            return hit?.IDrawObject_0 is CloseShapeTool ? GetSegmentHit(hit, unitPoint, camCanvas, func_1) : null;
        }

        internal static CloseShapeHit? HitSegment(UnitPoint unitPoint, CAMShapeTool camShape, CamCanvas camCanvas, Func<CAMShapeTool, IDrawObject, bool>? func_0 = null, Func<IDrawObject, bool>? func_1 = null)
        {
            ShapeHit? hit = HitOutline(unitPoint, camShape, camCanvas, func_0);
            return hit == null ? null : GetSegmentHit(hit, unitPoint, camCanvas, func_1);
        }

        internal static CloseShapeHit? GetSegmentHit(ShapeHit class2133_0, UnitPoint unitPoint, CamCanvas camCanvas, Func<IDrawObject, bool>? func_0 = null, double double_0 = -1.0, bool bool_0 = true)
        {
            if (double_0 == -1.0)
            {
                double_0 = camCanvas.CoOrdinateSys.GetHitWidth();
            }
            CloseShapeTool closeShapeTool = (CloseShapeTool)class2133_0.IDrawObject_0;
            int num = FindSegmentIndex(closeShapeTool, unitPoint, double_0, func_0, bool_0);
            return num == -1
                ? null
                : new CloseShapeHit(num, closeShapeTool, unitPoint, class2133_0.CAMShapeTool_0, class2133_0.Double_0, class2133_0.Boolean_0);
        }

        internal static int FindSegmentIndex(CloseShapeTool closeShape, UnitPoint unitPoint, double double_0, Func<IDrawObject, bool>? func_0 = null, bool bool_0 = true)
        {
            IDrawObject? drawObject = null;
            List<IDrawObject> drawingObjects = closeShape.CloseShapeParam.DrawingObjects;
            int num = -1;
            for (int i = 0; i < drawingObjects.Count; i++)
            {
                bool flag = false;
                IDrawObject drawObject2 = drawingObjects[i];
                UnitPoint[] polylinePoints = drawObject2.GetPolylinePoints(isAllPoints: true);
                for (int j = 0; j < polylinePoints.Length - 1; j++)
                {
                    if (LineHelper.IsFloatingPointInLine(polylinePoints[j], polylinePoints[j + 1], unitPoint, double_0) && (func_0 == null || func_0(drawObject2)))
                    {
                        if (num == -1)
                        {
                            drawObject = drawObject2;
                            num = i;
                            flag = true;
                            break;
                        }
                        if (drawObject2.ShapeParam.IsGenerated)
                        {
                            drawObject = drawObject2;
                            num = i;
                            flag = true;
                            break;
                        }
                    }
                }
                if (flag)
                {
                    break;
                }
            }
            if (drawObject == null)
            {
                return -1;
            }
            if (bool_0 && drawObject.OperationMode.Mode == CommonEnums.EOperationMode.Loop)
            {
                bool flag2 = false;
                int num2 = num;
                int count = drawingObjects.Count;
                num = ShapeHelper.GetNextIndex(num, count);
                while (drawingObjects[num].OperationMode.Mode == CommonEnums.EOperationMode.Loop)
                {
                    num = ShapeHelper.GetNextIndex(num, count);
                    if (num == num2)
                    {
                        break;
                    }
                }
                if (num != num2)
                {
                    _ = drawingObjects[num];
                    flag2 = true;
                }
                if (!flag2)
                {
                    return -1;
                }
            }
            return num;
        }

        internal static ShapeHit? FindBorderHit(CamCanvas? camCanvas, UnitPoint unitPoint, bool bool_0 = true, bool bool_1 = false)
        {
            return camCanvas?.GetCurrentCamShapes()?
                .Select(shape => HitBorder(camCanvas, shape, unitPoint, bool_0, bool_1))
                .FirstOrDefault(hit => hit != null);
        }

        private static ShapeHit? HitBorder(CamCanvas camCanvas, CAMShapeTool camShape, UnitPoint unitPoint, bool bool_0, bool bool_1)
        {
            CAMShapeTool cAMShapeTool;
            IDrawObject? idrawObject_ = null;
            IDrawObject? drawObject = null;
            double double_ = 0.0;
            int int_ = -1;
            BevelCuttingType bevelCuttingType_ = BevelCuttingType.Side;
            UnitPoint pointOnShapeBorder = camShape.GetPointOnShapeBorder(camCanvas, unitPoint, ref idrawObject_, ref drawObject, ref double_, ref int_, ref bevelCuttingType_, bool_0, bool_1);
            if (pointOnShapeBorder.IsEmpty)
            {
                return null;
            }
            cAMShapeTool = camShape;
            unitPoint = pointOnShapeBorder;
            bool bool_2 = int_ > -1;
            return new ShapeHit(idrawObject_ ?? throw new UnreachableException("A point on the border belongs to a shape."), unitPoint, cAMShapeTool, double_, bool_2, bevelCuttingType_, drawObject);
        }

        internal static List<CAMShapeTool>? FindShapesAt(CamCanvas camCanvas, UnitPoint unitPoint, bool bool_0 = true)
        {
            IEnumerable<RTreeNode> ienumerable_ = camCanvas.DataModel.ActiveLayer.RTree.Search(unitPoint.XWhole, unitPoint.YWhole, camCanvas.CoOrdinateSys.GetHitWidth());
            List<IDrawObject> list = RTreeHelper.ExtractIDrawObjects(ienumerable_);
            if (list.IsNullOrEmpty())
            {
                return null;
            }
            List<CAMShapeTool> camShapes = [.. list.OfType<CAMShapeTool>()];
            return camShapes.IsNullOrEmpty() ? null : FilterByBoundingBox(camShapes, unitPoint, bool_0);
        }

        internal static List<CAMShapeTool>? FilterByBoundingBox(List<CAMShapeTool> camShapes, UnitPoint unitPoint, bool bool_0 = true)
        {
            if (camShapes != null && camShapes.Count != 0)
            {
                List<CAMShapeTool> list = [];
                for (int i = 0; i < camShapes.Count; i++)
                {
                    CAMShapeTool cAMShapeTool = camShapes[i];
                    RectangleF boundingBox = cAMShapeTool.BoundingBox;
                    RectangleF rectangleF_ = RectangleF.Empty;
                    RectangleF rectangleF_2 = RectangleF.Empty;
                    if (bool_0)
                    {
                        if (cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().BottomBevelCloseShape != null)
                        {
                            rectangleF_2 = (cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().BottomBevelCloseShape ?? throw new UnreachableException("BottomBevelCloseShape has no value.")).BoundingBox;
                        }
                        if (cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().TopBevelCloseShape != null)
                        {
                            rectangleF_ = (cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().TopBevelCloseShape ?? throw new UnreachableException("TopBevelCloseShape has no value.")).BoundingBox;
                        }
                    }
                    RectangleF rectangleF_3 = RectangleF.Union(rectangleF_2, boundingBox);
                    rectangleF_3 = RectangleF.Union(rectangleF_3, rectangleF_);
                    boundingBox = rectangleF_3;
                    if (RectangleHelper.IsPointInsideRectangle(boundingBox, unitPoint))
                    {
                        list.Add(cAMShapeTool);
                    }
                }
                return list;
            }
            return null;
        }

        internal static List<CloseShapeTool>? FindContoursAt(List<CAMShapeTool>? camShapes, UnitPoint unitPoint, bool bool_0 = true)
        {
            if (camShapes != null && camShapes.Count != 0)
            {
                List<CloseShapeTool> list = [];
                for (int i = 0; i < camShapes.Count; i++)
                {
                    CAMShapeTool cAMShapeTool = camShapes[i];
                    if (cAMShapeTool != null)
                    {
                        List<CloseShapeTool>? contoursOfShapeAt = FindContoursOfShapeAt(cAMShapeTool, unitPoint, bool_0);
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

        internal static List<CloseShapeTool>? FindContoursOfShapeAt(CAMShapeTool? camShape, UnitPoint unitPoint, bool bool_0 = true)
        {
            return camShape == null
                ? null
                : [.. new List<CloseShapeTool?> { camShape.CAMShapeParam.ClosedShapeOuterLayer }.Concat(camShape.CAMShapeParam.ClosedShapeInnerObjects).SelectMany(contour => FindContourAndBevelsAt(contour, unitPoint, bool_0) ?? [])];
        }

        private static List<CloseShapeTool>? FindContourAndBevelsAt(CloseShapeTool? closeShape, UnitPoint unitPoint, bool bool_0)
        {
            if (closeShape == null)
            {
                return null;
            }
            List<CloseShapeTool> list = [];
            if (bool_0)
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

        internal static bool IsUnderPoint(ICanvas canvas, IDrawObject? idrawObject_0, UnitPoint unitPoint)
        {
            if (idrawObject_0 == null)
            {
                return false;
            }
            bool result = false;
            if (idrawObject_0.IsCloseShape)
            {
                switch (idrawObject_0)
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
                            result = idrawObject_0.PointInObject(canvas, unitPoint);
                        }
                        break;
                    case RectangleTool rectangle when rectangle.ObjectType == CommonEnums.EShape.Rectangle:
                        if (!(result = RectangleHelper.IsPointInsideRectangleQuick(rectangle, unitPoint)))
                        {
                            result = idrawObject_0.PointInObject(canvas, unitPoint);
                        }
                        break;
                    case EllipseTool ellipse when ellipse.ObjectType == CommonEnums.EShape.Ellipse:
                        if (!(result = EllipseHelper.IsPointInSideEllipse(ellipse.EllipseParam, unitPoint)))
                        {
                            result = idrawObject_0.PointInObject(canvas, unitPoint);
                        }
                        break;
                    default:
                        result = idrawObject_0.PointInObject(canvas, unitPoint);
                        break;
                    case { ObjectType: CommonEnums.EShape.Polygon }:
                        {
                            UnitPoint[] polylinePoints = idrawObject_0.GetPolylinePoints(isAllPoints: true);
                            List<UnitPoint> list = [.. polylinePoints.Take(polylinePoints.Length).Distinct()];
                            list.Add(polylinePoints[0]);
                            if (!(result = ShapeHelper.IsPointInsidePolygon(unitPoint, list)))
                            {
                                result = idrawObject_0.PointInObject(canvas, unitPoint);
                            }
                            break;
                        }
                }
            }
            else
            {
                switch (idrawObject_0)
                {
                    case Arc3Tool arc3 when arc3.ObjectType == CommonEnums.EShape.Arc3:
                        {
                            Arc3Parameter arc3Param = arc3.Arc3Param;
                            if (!(result = ArcHelper.IsPointInsideArcSegment(arc3Param.CenterPoint, arc3Param.Radius, arc3Param.StartAngle, arc3Param.EndAngle, unitPoint)))
                            {
                                result = idrawObject_0.PointInObject(canvas, unitPoint);
                            }
                            break;
                        }
                    case { ObjectType: CommonEnums.EShape.Line }:
                        if (!idrawObject_0.IsGuideObject())
                        {
                            result = idrawObject_0.PointInObject(canvas, unitPoint);
                        }
                        break;
                    case { ObjectType: CommonEnums.EShape.Arc }:
                    case { ObjectType: CommonEnums.EShape.Arc2 }:
                        {
                            ArcParameter arcParam = ((ArcTool)idrawObject_0).ArcParam;
                            if (!(result = ArcHelper.IsPointInsideArcSegment(arcParam.CenterPoint, arcParam.Radius, arcParam.StartAngle, arcParam.EndAngle, unitPoint)))
                            {
                                result = idrawObject_0.PointInObject(canvas, unitPoint);
                            }
                            break;
                        }
                    default:
                        result = idrawObject_0.PointInObject(canvas, unitPoint);
                        break;
                    case { ObjectType: CommonEnums.EShape.JoinTool }:
                        {
                            JointToolParameter? jointToolParameter = idrawObject_0.ShapeParam as JointToolParameter;
                            for (int i = 0; i < (jointToolParameter ?? throw new UnreachableException("jointToolParameter has no value.")).DrawingObjects.Count; i++)
                            {
                                IDrawObject idrawObject_1 = jointToolParameter.DrawingObjects[i];
                                if (result = IsUnderPoint(canvas, idrawObject_1, unitPoint))
                                {
                                    break;
                                }
                            }
                            break;
                        }
                    case CurveTool curve when curve.ObjectType == CommonEnums.EShape.Curve:
                        if (!(result = CircleHelper.IsPointInsideCircle(curve.CurveParam.CenterPoint, curve.CurveParam.Radius, unitPoint)))
                        {
                            result = idrawObject_0.PointInObject(canvas, unitPoint);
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
