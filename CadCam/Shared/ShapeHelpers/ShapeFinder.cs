using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using System.Diagnostics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

namespace SteelsFab.CadCam.Shared.ShapeHelpers
{
    internal static class ShapeFinder
    {
        internal class ShapeHit
        {
            [CompilerGenerated]
            private UnitPoint unitPoint_0;

            [field: CompilerGenerated]
            public CAMShapeTool CAMShapeTool_0
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            public IDrawObject IDrawObject_0
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            public IDrawObject? IDrawObject_1
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            public UnitPoint UnitPoint_0
            {
                [CompilerGenerated]
                get => unitPoint_0; [CompilerGenerated]
                set => unitPoint_0 = value;
            }

            [field: CompilerGenerated]
            public double Double_0
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            public bool Boolean_0
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            public BevelCuttingType BevelCuttingType_0
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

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
            [CompilerGenerated]
            private UnitPoint unitPoint_0;

            [field: CompilerGenerated]
            public CAMShapeTool CAMShapeTool_0
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            public CloseShapeTool CloseShapeTool_0
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            public int Int32_0
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            public UnitPoint UnitPoint_0
            {
                [CompilerGenerated]
                get => unitPoint_0; [CompilerGenerated]
                set => unitPoint_0 = value;
            }

            [field: CompilerGenerated]
            public double Double_0
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            public bool Boolean_0
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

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

        internal static ShapeHit? FindOutlineHit(UnitPoint unitPoint_0, CamCanvas wpfcamCanvas_0, Func<CAMShapeTool, IDrawObject, bool>? func_0 = null)
        {
            return wpfcamCanvas_0.GetCurrentCamShapes()
                .Select(shape => HitOutline(unitPoint_0, shape, wpfcamCanvas_0, func_0))
                .FirstOrDefault(hit => hit != null);
        }

        internal static ShapeHit? HitOutline(UnitPoint unitPoint_0, CAMShapeTool camshapeTool_0, CamCanvas wpfcamCanvas_0, Func<CAMShapeTool, IDrawObject, bool>? func_0 = null)
        {
            IDrawObject? idrawObject_ = null;
            double double_ = 0.0;
            int int_ = -1;
            CAMShapeTool cAMShapeTool;
            UnitPoint pointOnShapeBorder = camshapeTool_0.GetPointOnShapeBorder(wpfcamCanvas_0, unitPoint_0, ref idrawObject_, ref double_, ref int_);
            if (pointOnShapeBorder.IsEmpty)
            {
                return null;
            }
            if (idrawObject_ == null)
            {
                throw new UnreachableException("A point on the border belongs to a shape.");
            }
            if (func_0 != null && !func_0(camshapeTool_0, idrawObject_))
            {
                return null;
            }
            cAMShapeTool = camshapeTool_0;
            unitPoint_0 = pointOnShapeBorder;
            bool bool_ = int_ > -1;
            return new ShapeHit(idrawObject_, unitPoint_0, cAMShapeTool, double_, bool_);
        }

        internal static CloseShapeHit? FindSegmentHit(UnitPoint unitPoint_0, CamCanvas wpfcamCanvas_0, Func<CAMShapeTool, IDrawObject, bool>? func_0 = null, Func<IDrawObject, bool>? func_1 = null)
        {
            ShapeHit? hit = FindOutlineHit(unitPoint_0, wpfcamCanvas_0, func_0);
            return hit?.IDrawObject_0 is CloseShapeTool ? GetSegmentHit(hit, unitPoint_0, wpfcamCanvas_0, func_1) : null;
        }

        internal static CloseShapeHit? HitSegment(UnitPoint unitPoint_0, CAMShapeTool camshapeTool_0, CamCanvas wpfcamCanvas_0, Func<CAMShapeTool, IDrawObject, bool>? func_0 = null, Func<IDrawObject, bool>? func_1 = null)
        {
            ShapeHit? hit = HitOutline(unitPoint_0, camshapeTool_0, wpfcamCanvas_0, func_0);
            return hit == null ? null : GetSegmentHit(hit, unitPoint_0, wpfcamCanvas_0, func_1);
        }

        internal static CloseShapeHit? GetSegmentHit(ShapeHit class2133_0, UnitPoint unitPoint_0, CamCanvas wpfcamCanvas_0, Func<IDrawObject, bool>? func_0 = null, double double_0 = -1.0, bool bool_0 = true)
        {
            if (double_0 == -1.0)
            {
                double_0 = wpfcamCanvas_0.CoOrdinateSys.GetHitWidth();
            }
            CloseShapeTool closeShapeTool = (CloseShapeTool)class2133_0.IDrawObject_0;
            int num = FindSegmentIndex(closeShapeTool, unitPoint_0, double_0, func_0, bool_0);
            return num == -1
                ? null
                : new CloseShapeHit(num, closeShapeTool, unitPoint_0, class2133_0.CAMShapeTool_0, class2133_0.Double_0, class2133_0.Boolean_0);
        }

        internal static int FindSegmentIndex(CloseShapeTool closeShapeTool_0, UnitPoint unitPoint_0, double double_0, Func<IDrawObject, bool>? func_0 = null, bool bool_0 = true)
        {
            IDrawObject? drawObject = null;
            List<IDrawObject> drawingObjects = closeShapeTool_0.CloseShapeParam.DrawingObjects;
            int num = -1;
            for (int i = 0; i < drawingObjects.Count; i++)
            {
                bool flag = false;
                IDrawObject drawObject2 = drawingObjects[i];
                UnitPoint[] polylinePoints = drawObject2.GetPolylinePoints(isAllPoints: true);
                for (int j = 0; j < polylinePoints.Length - 1; j++)
                {
                    if (LineHelper.IsFloatingPointInLine(polylinePoints[j], polylinePoints[j + 1], unitPoint_0, double_0) && (func_0 == null || func_0(drawObject2)))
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

        internal static ShapeHit? FindBorderHit(CamCanvas? wpfcamCanvas_0, UnitPoint unitPoint_0, bool bool_0 = true, bool bool_1 = false)
        {
            return wpfcamCanvas_0?.GetCurrentCamShapes()?
                .Select(shape => HitBorder(wpfcamCanvas_0, shape, unitPoint_0, bool_0, bool_1))
                .FirstOrDefault(hit => hit != null);
        }

        private static ShapeHit? HitBorder(CamCanvas wpfcamCanvas_0, CAMShapeTool camshapeTool_0, UnitPoint unitPoint_0, bool bool_0, bool bool_1)
        {
            CAMShapeTool cAMShapeTool;
            IDrawObject? idrawObject_ = null;
            IDrawObject? idrawObject_2 = null;
            double double_ = 0.0;
            int int_ = -1;
            BevelCuttingType bevelCuttingType_ = BevelCuttingType.Side;
            UnitPoint pointOnShapeBorder = camshapeTool_0.GetPointOnShapeBorder(wpfcamCanvas_0, unitPoint_0, ref idrawObject_, ref idrawObject_2, ref double_, ref int_, ref bevelCuttingType_, bool_0, bool_1);
            if (pointOnShapeBorder.IsEmpty)
            {
                return null;
            }
            cAMShapeTool = camshapeTool_0;
            unitPoint_0 = pointOnShapeBorder;
            bool bool_2 = int_ > -1;
            return new ShapeHit(idrawObject_ ?? throw new UnreachableException("A point on the border belongs to a shape."), unitPoint_0, cAMShapeTool, double_, bool_2, bevelCuttingType_, idrawObject_2);
        }

        internal static List<CAMShapeTool>? FindShapesAt(CamCanvas wpfcamCanvas_0, UnitPoint unitPoint_0, bool bool_0 = true)
        {
            IEnumerable<RTreeNode> ienumerable_ = wpfcamCanvas_0.DataModel.ActiveLayer.RTree.Search(unitPoint_0.XWhole, unitPoint_0.YWhole, wpfcamCanvas_0.CoOrdinateSys.GetHitWidth());
            List<IDrawObject> list = RTreeHelper.ExtractIDrawObjects(ienumerable_);
            if (list.IsNullOrEmpty())
            {
                return null;
            }
            List<CAMShapeTool> list2 = [.. list.OfType<CAMShapeTool>()];
            return list2.IsNullOrEmpty() ? null : FilterByBoundingBox(list2, unitPoint_0, bool_0);
        }

        internal static List<CAMShapeTool>? FilterByBoundingBox(List<CAMShapeTool> list_0, UnitPoint unitPoint_0, bool bool_0 = true)
        {
            if (list_0 != null && list_0.Count != 0)
            {
                List<CAMShapeTool> list = [];
                for (int i = 0; i < list_0.Count; i++)
                {
                    CAMShapeTool cAMShapeTool = list_0[i];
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
                    if (RectangleHelper.IsPointInsideRectangle(boundingBox, unitPoint_0))
                    {
                        list.Add(cAMShapeTool);
                    }
                }
                return list;
            }
            return null;
        }

        internal static List<CloseShapeTool>? FindContoursAt(List<CAMShapeTool>? list_0, UnitPoint unitPoint_0, bool bool_0 = true)
        {
            if (list_0 != null && list_0.Count != 0)
            {
                List<CloseShapeTool> list = [];
                for (int i = 0; i < list_0.Count; i++)
                {
                    CAMShapeTool cAMShapeTool = list_0[i];
                    if (cAMShapeTool != null)
                    {
                        List<CloseShapeTool>? list2 = FindContoursOfShapeAt(cAMShapeTool, unitPoint_0, bool_0);
                        if (list2 != null)
                        {
                            list.AddRange(list2);
                        }
                    }
                }
                return list;
            }
            return null;
        }

        internal static List<CloseShapeTool>? FindContoursOfShapeAt(CAMShapeTool? camshapeTool_0, UnitPoint unitPoint_0, bool bool_0 = true)
        {
            return camshapeTool_0 == null
                ? null
                : [.. new List<CloseShapeTool?> { camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer }.Concat(camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects).SelectMany(contour => FindContourAndBevelsAt(contour, unitPoint_0, bool_0) ?? [])];
        }

        private static List<CloseShapeTool>? FindContourAndBevelsAt(CloseShapeTool? closeShapeTool_0, UnitPoint unitPoint_0, bool bool_0)
        {
            if (closeShapeTool_0 == null)
            {
                return null;
            }
            List<CloseShapeTool> list = [];
            if (bool_0)
            {
                CloseShapeTool? bottomBevelCloseShape = closeShapeTool_0.BottomBevelCloseShape;
                if (bottomBevelCloseShape != null && RectangleHelper.IsPointInsideRectangle(bottomBevelCloseShape.BoundingBox, unitPoint_0))
                {
                    list.Add(bottomBevelCloseShape);
                }
                CloseShapeTool? topBevelCloseShape = closeShapeTool_0.TopBevelCloseShape;
                if (topBevelCloseShape != null && RectangleHelper.IsPointInsideRectangle(topBevelCloseShape.BoundingBox, unitPoint_0))
                {
                    list.Add(topBevelCloseShape);
                }
            }
            if (RectangleHelper.IsPointInsideRectangle(closeShapeTool_0.BoundingBox, unitPoint_0))
            {
                list.Add(closeShapeTool_0);
            }
            return list;
        }

        internal static List<IDrawObject>? FindContourObjectsAt(ICanvas icanvas_0, List<CloseShapeTool>? list_0, UnitPoint unitPoint_0)
        {
            if (list_0 != null && list_0.Count != 0)
            {
                List<IDrawObject> list = [];
                for (int i = 0; i < list_0.Count; i++)
                {
                    CloseShapeTool closeShapeTool = list_0[i];
                    if (closeShapeTool != null)
                    {
                        List<IDrawObject>? list2 = FindObjectsOfContourAt(icanvas_0, closeShapeTool, unitPoint_0);
                        if (list2 != null)
                        {
                            list.AddRange(list2);
                        }
                    }
                }
                return list;
            }
            return null;
        }

        internal static List<IDrawObject> FindObjectsOfContourAt(ICanvas icanvas_0, CloseShapeTool closeShapeTool_0, UnitPoint unitPoint_0)
        {
            return FilterUnderPoint(icanvas_0, closeShapeTool_0.CloseShapeParam.DrawingObjects, unitPoint_0);
        }

        internal static List<IDrawObject> FindLayerObjectsAt(ICanvas icanvas_0, ICanvasLayer icanvasLayer_0, UnitPoint unitPoint_0)
        {
            IEnumerable<RTreeNode> nodes = icanvasLayer_0.RTree.Search(unitPoint_0.XWhole, unitPoint_0.YWhole, icanvas_0.CoOrdinateSys.GetHitWidth());
            return FilterUnderPoint(icanvas_0, RTreeHelper.ExtractIDrawObjects(nodes), unitPoint_0);
        }

        internal static List<IDrawObject> FilterUnderPoint(ICanvas icanvas_0, IEnumerable<IDrawObject> ienumerable_0, UnitPoint unitPoint_0)
        {
            return ienumerable_0.IsNullOrEmpty() ? [] : [.. ienumerable_0.Where(item => IsUnderPoint(icanvas_0, item, unitPoint_0))];
        }

        internal static bool IsUnderPoint(ICanvas icanvas_0, IDrawObject? idrawObject_0, UnitPoint unitPoint_0)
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
                                result = RectangleHelper.IsPointInsideRectangleQuick(displayBoundingRectangle, unitPoint_0);
                            }
                            break;
                        }
                    case CircleTool circle when circle.ObjectType == CommonEnums.EShape.Circle:
                        if (!(result = CircleHelper.IsPointInsideCircle(circle.CircleParam, unitPoint_0)))
                        {
                            result = idrawObject_0.PointInObject(icanvas_0, unitPoint_0);
                        }
                        break;
                    case RectangleTool rectangle when rectangle.ObjectType == CommonEnums.EShape.Rectangle:
                        if (!(result = RectangleHelper.IsPointInsideRectangleQuick(rectangle, unitPoint_0)))
                        {
                            result = idrawObject_0.PointInObject(icanvas_0, unitPoint_0);
                        }
                        break;
                    case EllipseTool ellipse when ellipse.ObjectType == CommonEnums.EShape.Ellipse:
                        if (!(result = EllipseHelper.IsPointInSideEllipse(ellipse.EllipseParam, unitPoint_0)))
                        {
                            result = idrawObject_0.PointInObject(icanvas_0, unitPoint_0);
                        }
                        break;
                    default:
                        result = idrawObject_0.PointInObject(icanvas_0, unitPoint_0);
                        break;
                    case { ObjectType: CommonEnums.EShape.Polygon }:
                        {
                            UnitPoint[] polylinePoints = idrawObject_0.GetPolylinePoints(isAllPoints: true);
                            List<UnitPoint> list = [.. polylinePoints.Take(polylinePoints.Length).Distinct()];
                            list.Add(polylinePoints[0]);
                            if (!(result = ShapeHelper.IsPointInsidePolygon(unitPoint_0, list)))
                            {
                                result = idrawObject_0.PointInObject(icanvas_0, unitPoint_0);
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
                            if (!(result = ArcHelper.IsPointInsideArcSegment(arc3Param.CenterPoint, arc3Param.Radius, arc3Param.StartAngle, arc3Param.EndAngle, unitPoint_0)))
                            {
                                result = idrawObject_0.PointInObject(icanvas_0, unitPoint_0);
                            }
                            break;
                        }
                    case { ObjectType: CommonEnums.EShape.Line }:
                        if (!idrawObject_0.IsGuideObject())
                        {
                            result = idrawObject_0.PointInObject(icanvas_0, unitPoint_0);
                        }
                        break;
                    case { ObjectType: CommonEnums.EShape.Arc }:
                    case { ObjectType: CommonEnums.EShape.Arc2 }:
                        {
                            ArcParameter arcParam = ((ArcTool)idrawObject_0).ArcParam;
                            if (!(result = ArcHelper.IsPointInsideArcSegment(arcParam.CenterPoint, arcParam.Radius, arcParam.StartAngle, arcParam.EndAngle, unitPoint_0)))
                            {
                                result = idrawObject_0.PointInObject(icanvas_0, unitPoint_0);
                            }
                            break;
                        }
                    default:
                        result = idrawObject_0.PointInObject(icanvas_0, unitPoint_0);
                        break;
                    case { ObjectType: CommonEnums.EShape.JoinTool }:
                        {
                            JointToolParameter? jointToolParameter = idrawObject_0.ShapeParam as JointToolParameter;
                            for (int i = 0; i < (jointToolParameter ?? throw new UnreachableException("jointToolParameter has no value.")).DrawingObjects.Count; i++)
                            {
                                IDrawObject idrawObject_1 = jointToolParameter.DrawingObjects[i];
                                if (result = IsUnderPoint(icanvas_0, idrawObject_1, unitPoint_0))
                                {
                                    break;
                                }
                            }
                            break;
                        }
                    case CurveTool curve when curve.ObjectType == CommonEnums.EShape.Curve:
                        if (!(result = CircleHelper.IsPointInsideCircle(curve.CurveParam.CenterPoint, curve.CurveParam.Radius, unitPoint_0)))
                        {
                            result = idrawObject_0.PointInObject(icanvas_0, unitPoint_0);
                        }
                        break;
                }
            }
            return result;
        }

        internal static List<IDrawObject>? FilterPointInObject(ICanvas icanvas_0, List<IDrawObject> list_0, UnitPoint unitPoint_0)
        {
            if (list_0 != null && list_0.Count != 0 && !unitPoint_0.IsEmpty)
            {
                List<IDrawObject> list = [];
                for (int i = 0; i < list_0.Count; i++)
                {
                    IDrawObject drawObject = list_0[i];
                    if (drawObject != null && drawObject.PointInObject(icanvas_0, unitPoint_0))
                    {
                        list.Add(drawObject);
                    }
                }
                return list;
            }
            return null;
        }

        internal static CAMShapeTool? FindShapeByUniqueId(CamCanvas wpfcamCanvas_0, string string_0)
        {
            return wpfcamCanvas_0.DataModel.DrawingObjects.Find(idrawObject_0 => idrawObject_0 is CAMShapeTool camShapeTool && camShapeTool.UniqueID.Equals(string_0, StringComparison.OrdinalIgnoreCase)) as CAMShapeTool;
        }
    }
}
