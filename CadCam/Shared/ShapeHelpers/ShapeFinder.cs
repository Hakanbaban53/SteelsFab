using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.Canvases;
using SteelsCAM.DrawingGeometry;

namespace SteelsCAM.CadCam.ShapeHelpers
{
    public class ShapeFinder
    {
        internal class Class2133
        {
            [CompilerGenerated]
            private CAMShapeTool camshapeTool_0;

            [CompilerGenerated]
            private IDrawObject idrawObject_0;

            [CompilerGenerated]
            private IDrawObject idrawObject_1;

            [CompilerGenerated]
            private UnitPoint unitPoint_0;

            [CompilerGenerated]
            private double double_0;

            [CompilerGenerated]
            private bool bool_0;

            [CompilerGenerated]
            private BevelCuttingType bevelCuttingType_0;

            public CAMShapeTool CAMShapeTool_0
            {
                [CompilerGenerated]
                get
                {
                    return camshapeTool_0;
                }
                [CompilerGenerated]
                set
                {
                    camshapeTool_0 = value;
                }
            }

            public IDrawObject IDrawObject_0
            {
                [CompilerGenerated]
                get
                {
                    return idrawObject_0;
                }
                [CompilerGenerated]
                set
                {
                    idrawObject_0 = value;
                }
            }

            public IDrawObject IDrawObject_1
            {
                [CompilerGenerated]
                get
                {
                    return idrawObject_1;
                }
                [CompilerGenerated]
                set
                {
                    idrawObject_1 = value;
                }
            }

            public UnitPoint UnitPoint_0
            {
                [CompilerGenerated]
                get
                {
                    return unitPoint_0;
                }
                [CompilerGenerated]
                set
                {
                    unitPoint_0 = value;
                }
            }

            public double Double_0
            {
                [CompilerGenerated]
                get
                {
                    return double_0;
                }
                [CompilerGenerated]
                set
                {
                    double_0 = value;
                }
            }

            public bool Boolean_0
            {
                [CompilerGenerated]
                get
                {
                    return bool_0;
                }
                [CompilerGenerated]
                set
                {
                    bool_0 = value;
                }
            }

            public BevelCuttingType BevelCuttingType_0
            {
                [CompilerGenerated]
                get
                {
                    return bevelCuttingType_0;
                }
                [CompilerGenerated]
                set
                {
                    bevelCuttingType_0 = value;
                }
            }

            public Class2133(IDrawObject idrawObject_2, UnitPoint unitPoint_1, CAMShapeTool camshapeTool_1, double double_1, bool bool_1, BevelCuttingType bevelCuttingType_1 = BevelCuttingType.Side, IDrawObject idrawObject_3 = null)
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

        internal class Class2134
        {
            [CompilerGenerated]
            private CAMShapeTool camshapeTool_0;

            [CompilerGenerated]
            private CloseShapeTool closeShapeTool_0;

            [CompilerGenerated]
            private int int_0;

            [CompilerGenerated]
            private UnitPoint unitPoint_0;

            [CompilerGenerated]
            private double double_0;

            [CompilerGenerated]
            private bool bool_0;

            public CAMShapeTool CAMShapeTool_0
            {
                [CompilerGenerated]
                get
                {
                    return camshapeTool_0;
                }
                [CompilerGenerated]
                set
                {
                    camshapeTool_0 = value;
                }
            }

            public CloseShapeTool CloseShapeTool_0
            {
                [CompilerGenerated]
                get
                {
                    return closeShapeTool_0;
                }
                [CompilerGenerated]
                set
                {
                    closeShapeTool_0 = value;
                }
            }

            public int Int32_0
            {
                [CompilerGenerated]
                get
                {
                    return int_0;
                }
                [CompilerGenerated]
                set
                {
                    int_0 = value;
                }
            }

            public UnitPoint UnitPoint_0
            {
                [CompilerGenerated]
                get
                {
                    return unitPoint_0;
                }
                [CompilerGenerated]
                set
                {
                    unitPoint_0 = value;
                }
            }

            public double Double_0
            {
                [CompilerGenerated]
                get
                {
                    return double_0;
                }
                [CompilerGenerated]
                set
                {
                    double_0 = value;
                }
            }

            public bool Boolean_0
            {
                [CompilerGenerated]
                get
                {
                    return bool_0;
                }
                [CompilerGenerated]
                set
                {
                    bool_0 = value;
                }
            }

            public Class2134(int int_1, CloseShapeTool closeShapeTool_1, UnitPoint unitPoint_1, CAMShapeTool camshapeTool_1, double double_1, bool bool_1)
            {
                CAMShapeTool_0 = camshapeTool_1;
                UnitPoint_0 = unitPoint_1;
                CloseShapeTool_0 = closeShapeTool_1;
                Int32_0 = int_1;
                Double_0 = double_1;
                Boolean_0 = bool_1;
            }
        }

        internal static Class2133 smethod_1(UnitPoint unitPoint_0, CamCanvas wpfcamCanvas_0, Func<CAMShapeTool, IDrawObject, bool> func_0 = null)
        {
            List<CAMShapeTool> currentCamShapes = wpfcamCanvas_0.GetCurrentCamShapes();
            foreach (CAMShapeTool item in currentCamShapes)
            {
                Class2133 @class = smethod_2(unitPoint_0, item, wpfcamCanvas_0, func_0);
                if (@class != null)
                {
                    return @class;
                }
            }
            return null;
        }

        internal static Class2133 smethod_2(UnitPoint unitPoint_0, CAMShapeTool camshapeTool_0, CamCanvas wpfcamCanvas_0, Func<CAMShapeTool, IDrawObject, bool> func_0 = null)
        {
            IDrawObject idrawObject_ = null;
            double double_ = 0.0;
            int int_ = -1;
            CAMShapeTool cAMShapeTool;
            UnitPoint pointOnShapeBorder = camshapeTool_0.GetPointOnShapeBorder(wpfcamCanvas_0, unitPoint_0, ref idrawObject_, ref double_, ref int_);
            if (pointOnShapeBorder.IsEmpty)
            {
                return null;
            }
            if (func_0 != null && !func_0(camshapeTool_0, idrawObject_))
            {
                return null;
            }
            cAMShapeTool = camshapeTool_0;
            unitPoint_0 = pointOnShapeBorder;
            bool bool_ = int_ > -1;
            return new Class2133(idrawObject_, unitPoint_0, cAMShapeTool, double_, bool_);
        }

        internal static Class2134 smethod_3(UnitPoint unitPoint_0, CamCanvas wpfcamCanvas_0, Func<CAMShapeTool, IDrawObject, bool> func_0 = null, Func<IDrawObject, bool> func_1 = null)
        {
            double hitWidth = wpfcamCanvas_0.CoOrdinateSys.GetHitWidth();
            Class2133 @class = smethod_1(unitPoint_0, wpfcamCanvas_0, func_0);
            if (@class != null && @class.IDrawObject_0 is CloseShapeTool)
            {
                CloseShapeTool closeShapeTool = @class.IDrawObject_0 as CloseShapeTool;
                int num = smethod_8(closeShapeTool, unitPoint_0, hitWidth, func_1);
                if (num == -1)
                {
                    return null;
                }
                return new Class2134(num, closeShapeTool, unitPoint_0, @class.CAMShapeTool_0, @class.Double_0, @class.Boolean_0);
            }
            return null;
        }

        internal static Class2134 smethod_4(UnitPoint unitPoint_0, CAMShapeTool camshapeTool_0, CamCanvas wpfcamCanvas_0, Func<CAMShapeTool, IDrawObject, bool> func_0 = null, Func<IDrawObject, bool> func_1 = null)
        {
            Class2133 @class = smethod_2(unitPoint_0, camshapeTool_0, wpfcamCanvas_0, func_0);
            if (@class == null)
            {
                return null;
            }
            CloseShapeTool closeShapeTool = @class.IDrawObject_0 as CloseShapeTool;
            double hitWidth = wpfcamCanvas_0.CoOrdinateSys.GetHitWidth();
            int num = smethod_8(closeShapeTool, unitPoint_0, hitWidth, func_1);
            if (num == -1)
            {
                return null;
            }
            return new Class2134(num, closeShapeTool, unitPoint_0, @class.CAMShapeTool_0, @class.Double_0, @class.Boolean_0);
        }

        internal static Class2134 smethod_7(Class2133 class2133_0, UnitPoint unitPoint_0, CamCanvas wpfcamCanvas_0, Func<IDrawObject, bool> func_0 = null, double double_0 = -1.0, bool bool_0 = true)
        {
            if (double_0 == -1.0)
            {
                double_0 = wpfcamCanvas_0.CoOrdinateSys.GetHitWidth();
            }
            CloseShapeTool closeShapeTool = class2133_0.IDrawObject_0 as CloseShapeTool;
            int num = smethod_8(closeShapeTool, unitPoint_0, double_0, func_0, bool_0);
            if (num == -1)
            {
                return null;
            }
            return new Class2134(num, closeShapeTool, unitPoint_0, class2133_0.CAMShapeTool_0, class2133_0.Double_0, class2133_0.Boolean_0);
        }

        internal static int smethod_8(CloseShapeTool closeShapeTool_0, UnitPoint unitPoint_0, double double_0, Func<IDrawObject, bool> func_0 = null, bool bool_0 = true)
        {
            IDrawObject drawObject = null;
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
            if (bool_0 && drawObject.OperationMode.Mode == CommonEnums.eOperationMode.Loop)
            {
                bool flag2 = false;
                int num2 = num;
                int count = drawingObjects.Count;
                num = ShapeHelper.GetNextIndex(num, count);
                while (drawingObjects[num].OperationMode.Mode == CommonEnums.eOperationMode.Loop)
                {
                    num = ShapeHelper.GetNextIndex(num, count);
                    if (num == num2)
                    {
                        break;
                    }
                }
                if (num != num2)
                {
                    drawObject = drawingObjects[num];
                    flag2 = true;
                }
                if (!flag2)
                {
                    return -1;
                }
            }
            return num;
        }

        internal static Class2133 smethod_9(CamCanvas wpfcamCanvas_0, UnitPoint unitPoint_0, bool bool_0 = true, bool bool_1 = false)
        {
            List<CAMShapeTool> currentCamShapes = wpfcamCanvas_0.GetCurrentCamShapes();
            if (currentCamShapes.IsNullOrEmpty())
            {
                return null;
            }
            return smethod_10(wpfcamCanvas_0, currentCamShapes, unitPoint_0, bool_0, bool_1);
        }

        private static Class2133 smethod_10(CamCanvas wpfcamCanvas_0, List<CAMShapeTool> list_0, UnitPoint unitPoint_0, bool bool_0, bool bool_1)
        {
            foreach (CAMShapeTool item in list_0)
            {
                Class2133 @class = smethod_11(wpfcamCanvas_0, item, unitPoint_0, bool_0, bool_1);
                if (@class != null)
                {
                    return @class;
                }
            }
            return null;
        }

        private static Class2133 smethod_11(CamCanvas wpfcamCanvas_0, CAMShapeTool camshapeTool_0, UnitPoint unitPoint_0, bool bool_0, bool bool_1)
        {
            CAMShapeTool cAMShapeTool;
            IDrawObject idrawObject_ = null;
            IDrawObject idrawObject_2 = null;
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
            return new Class2133(idrawObject_, unitPoint_0, cAMShapeTool, double_, bool_2, bevelCuttingType_, idrawObject_2);
        }

        internal static List<CAMShapeTool> smethod_12(CamCanvas wpfcamCanvas_0, UnitPoint unitPoint_0, bool bool_0 = true)
        {
            IEnumerable<RTreeNode> ienumerable_ = wpfcamCanvas_0.DataModel.ActiveLayer.RTree.Search(unitPoint_0.XWhole, unitPoint_0.YWhole, wpfcamCanvas_0.CoOrdinateSys.GetHitWidth());
            List<IDrawObject> list = RTreeHelper.ExtractIDrawObjects(ienumerable_);
            if (list.IsNullOrEmpty())
            {
                return null;
            }
            List<CAMShapeTool> list2 = list.OfType<CAMShapeTool>().ToList();
            if (list2.IsNullOrEmpty())
            {
                return null;
            }
            return smethod_13(list2, unitPoint_0, bool_0);
        }

        internal static List<CAMShapeTool> smethod_13(List<CAMShapeTool> list_0, UnitPoint unitPoint_0, bool bool_0 = true)
        {
            if (list_0 != null && list_0.Count != 0)
            {
                List<CAMShapeTool> list = new();
                for (int i = 0; i < list_0.Count; i++)
                {
                    CAMShapeTool cAMShapeTool = list_0[i];
                    RectangleF boundingBox = cAMShapeTool.BoundingBox;
                    RectangleF rectangleF_ = RectangleF.Empty;
                    RectangleF rectangleF_2 = RectangleF.Empty;
                    if (bool_0)
                    {
                        if (cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.BottomBevelCloseShape != null)
                        {
                            rectangleF_2 = cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.BottomBevelCloseShape.BoundingBox;
                        }
                        if (cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.TopBevelCloseShape != null)
                        {
                            rectangleF_ = cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.TopBevelCloseShape.BoundingBox;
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

        internal static List<CloseShapeTool> smethod_14(List<CAMShapeTool> list_0, UnitPoint unitPoint_0, bool bool_0 = true)
        {
            if (list_0 != null && list_0.Count != 0)
            {
                List<CloseShapeTool> list = new();
                for (int i = 0; i < list_0.Count; i++)
                {
                    CAMShapeTool cAMShapeTool = list_0[i];
                    if (cAMShapeTool != null)
                    {
                        List<CloseShapeTool> list2 = smethod_15(cAMShapeTool, unitPoint_0, bool_0);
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

        internal static List<CloseShapeTool> smethod_15(CAMShapeTool camshapeTool_0, UnitPoint unitPoint_0, bool bool_0 = true)
        {
            if (camshapeTool_0 == null)
            {
                return null;
            }
            List<CloseShapeTool> list = new();
            List<CloseShapeTool> list2 = smethod_16(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer, unitPoint_0, bool_0);
            if (list2 != null)
            {
                list.AddRange(list2);
            }
            List<CloseShapeTool> closedShapeInnerObjects = camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects;
            for (int i = 0; i < closedShapeInnerObjects.Count; i++)
            {
                CloseShapeTool closeShapeTool_ = closedShapeInnerObjects[i];
                List<CloseShapeTool> list3 = smethod_16(closeShapeTool_, unitPoint_0, bool_0);
                if (list3 != null)
                {
                    list.AddRange(list3);
                }
            }
            return list;
        }

        private static List<CloseShapeTool> smethod_16(CloseShapeTool closeShapeTool_0, UnitPoint unitPoint_0, bool bool_0)
        {
            if (closeShapeTool_0 == null)
            {
                return null;
            }
            List<CloseShapeTool> list = new();
            if (bool_0)
            {
                CloseShapeTool bottomBevelCloseShape = closeShapeTool_0.BottomBevelCloseShape;
                if (bottomBevelCloseShape != null && RectangleHelper.IsPointInsideRectangle(bottomBevelCloseShape.BoundingBox, unitPoint_0))
                {
                    list.Add(bottomBevelCloseShape);
                }
                CloseShapeTool topBevelCloseShape = closeShapeTool_0.TopBevelCloseShape;
                if (topBevelCloseShape != null && RectangleHelper.IsPointInsideRectangle(topBevelCloseShape.BoundingBox, unitPoint_0))
                {
                    list.Add(topBevelCloseShape);
                }
            }
            if (closeShapeTool_0 != null && RectangleHelper.IsPointInsideRectangle(closeShapeTool_0.BoundingBox, unitPoint_0))
            {
                list.Add(closeShapeTool_0);
            }
            return list;
        }

        internal static List<IDrawObject> smethod_17(ICanvas icanvas_0, List<CloseShapeTool> list_0, UnitPoint unitPoint_0)
        {
            if (list_0 != null && list_0.Count != 0)
            {
                List<IDrawObject> list = new();
                for (int i = 0; i < list_0.Count; i++)
                {
                    CloseShapeTool closeShapeTool = list_0[i];
                    if (closeShapeTool != null)
                    {
                        List<IDrawObject> list2 = smethod_18(icanvas_0, closeShapeTool, unitPoint_0);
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

        internal static List<IDrawObject> smethod_18(ICanvas icanvas_0, CloseShapeTool closeShapeTool_0, UnitPoint unitPoint_0)
        {
            if (closeShapeTool_0 == null)
            {
                return null;
            }
            return smethod_20(icanvas_0, closeShapeTool_0.CloseShapeParam.DrawingObjects, unitPoint_0);
        }

        internal static List<IDrawObject> smethod_19(ICanvas icanvas_0, ICanvasLayer icanvasLayer_0, UnitPoint unitPoint_0)
        {
            List<IDrawObject> list = new();
            IEnumerable<RTreeNode> ienumerable_ = icanvasLayer_0.RTree.Search(unitPoint_0.XWhole, unitPoint_0.YWhole, icanvas_0.CoOrdinateSys.GetHitWidth());
            List<IDrawObject> ienumerable_2 = RTreeHelper.ExtractIDrawObjects(ienumerable_);
            if (ienumerable_2.IsNullOrEmpty())
            {
                return list;
            }
            List<IDrawObject> list2 = smethod_20(icanvas_0, ienumerable_2, unitPoint_0);
            if (list2.IsNullOrEmpty())
            {
                return list;
            }
            list.AddRange(list2);
            return list;
        }

        internal static List<IDrawObject> smethod_20(ICanvas icanvas_0, IEnumerable<IDrawObject> ienumerable_0, UnitPoint unitPoint_0)
        {
            List<IDrawObject> list = new();
            if (ienumerable_0.IsNullOrEmpty())
            {
                return list;
            }
            foreach (IDrawObject item in ienumerable_0)
            {
                if (smethod_21(icanvas_0, item, unitPoint_0))
                {
                    list.Add(item);
                }
            }
            return list;
        }

        internal static bool smethod_21(ICanvas icanvas_0, IDrawObject idrawObject_0, UnitPoint unitPoint_0)
        {
            if (idrawObject_0 == null)
            {
                return false;
            }
            bool result = false;
            if (idrawObject_0.IsCloseShape)
            {
                switch (idrawObject_0.ObjectType)
                {
                    case CommonEnums.eShape.Image:
                        {
                            RectangleTool displayBoundingRectangle = (idrawObject_0 as ImageTool).ImageParameter.DisplayBoundingRectangle;
                            if (displayBoundingRectangle != null)
                            {
                                result = RectangleHelper.IsPointInsideRectangleQuick(displayBoundingRectangle, unitPoint_0);
                            }
                            break;
                        }
                    case CommonEnums.eShape.Circle:
                        if (!(result = CircleHelper.IsPointInsideCircle((idrawObject_0 as CircleTool).CircleParam, unitPoint_0)))
                        {
                            result = idrawObject_0.PointInObject(icanvas_0, unitPoint_0);
                        }
                        break;
                    case CommonEnums.eShape.Rectangle:
                        if (!(result = RectangleHelper.IsPointInsideRectangleQuick(idrawObject_0 as RectangleTool, unitPoint_0)))
                        {
                            result = idrawObject_0.PointInObject(icanvas_0, unitPoint_0);
                        }
                        break;
                    case CommonEnums.eShape.Ellipse:
                        if (!(result = EllipseHelper.IsPointInSideEllipse((idrawObject_0 as EllipseTool).EllipseParam, unitPoint_0)))
                        {
                            result = idrawObject_0.PointInObject(icanvas_0, unitPoint_0);
                        }
                        break;
                    default:
                        result = idrawObject_0.PointInObject(icanvas_0, unitPoint_0);
                        break;
                    case CommonEnums.eShape.Polygon:
                        {
                            UnitPoint[] polylinePoints = idrawObject_0.GetPolylinePoints(isAllPoints: true);
                            List<UnitPoint> list = polylinePoints.Take(polylinePoints.Length).Distinct().ToList();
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
                switch (idrawObject_0.ObjectType)
                {
                    case CommonEnums.eShape.Arc3:
                        {
                            Arc3Parameter arc3Param = (idrawObject_0 as Arc3Tool).Arc3Param;
                            if (!(result = ArcHelper.IsPointInsideArcSegment(arc3Param.CenterPoint, arc3Param.Radius, arc3Param.StartAngle, arc3Param.EndAngle, unitPoint_0)))
                            {
                                result = idrawObject_0.PointInObject(icanvas_0, unitPoint_0);
                            }
                            break;
                        }
                    case CommonEnums.eShape.Line:
                        if (!idrawObject_0.IsGuideObject())
                        {
                            result = idrawObject_0.PointInObject(icanvas_0, unitPoint_0);
                        }
                        break;
                    case CommonEnums.eShape.Arc:
                    case CommonEnums.eShape.Arc2:
                        {
                            ArcParameter arcParam = (idrawObject_0 as ArcTool).ArcParam;
                            if (!(result = ArcHelper.IsPointInsideArcSegment(arcParam.CenterPoint, arcParam.Radius, arcParam.StartAngle, arcParam.EndAngle, unitPoint_0)))
                            {
                                result = idrawObject_0.PointInObject(icanvas_0, unitPoint_0);
                            }
                            break;
                        }
                    default:
                        result = idrawObject_0.PointInObject(icanvas_0, unitPoint_0);
                        break;
                    case CommonEnums.eShape.JoinTool:
                        {
                            JointToolParameter jointToolParameter = idrawObject_0.ShapeParam as JointToolParameter;
                            for (int i = 0; i < jointToolParameter.DrawingObjects.Count; i++)
                            {
                                IDrawObject idrawObject_1 = jointToolParameter.DrawingObjects[i];
                                if (result = smethod_21(icanvas_0, idrawObject_1, unitPoint_0))
                                {
                                    break;
                                }
                            }
                            break;
                        }
                    case CommonEnums.eShape.Curve:
                        if (!(result = CircleHelper.IsPointInsideCircle((idrawObject_0 as CurveTool).CurveParam.CenterPoint, (idrawObject_0 as CurveTool).CurveParam.Radius, unitPoint_0)))
                        {
                            result = idrawObject_0.PointInObject(icanvas_0, unitPoint_0);
                        }
                        break;
                }
            }
            return result;
        }

        internal static List<IDrawObject> smethod_22(ICanvas icanvas_0, List<IDrawObject> list_0, UnitPoint unitPoint_0)
        {
            if (list_0 != null && list_0.Count != 0 && !unitPoint_0.IsEmpty)
            {
                List<IDrawObject> list = new();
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

        internal static CAMShapeTool smethod_23(CamCanvas wpfcamCanvas_0, string string_0)
        {
            return wpfcamCanvas_0.DataModel.DrawingObjects.Find((IDrawObject idrawObject_0) => idrawObject_0 is CAMShapeTool && (idrawObject_0 as CAMShapeTool).UniqueID.Equals(string_0, StringComparison.InvariantCultureIgnoreCase)) as CAMShapeTool;
        }
    }
}
