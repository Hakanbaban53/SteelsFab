using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.Canvases;
using MessageBoxButtons = SteelsCAM.CadCam.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsCAM.CadCam.CommonEnums.MessageBoxIcon;
using SteelsCAM.CadCam.Shared.Commands;

namespace SteelsCAM.CadCam.ShapeHelpers
{
    public static class OffsetCAD
    {
        internal class Class1296
        {
            public enum Enum14
            {

            }

            [field: CompilerGenerated]
            public Enum14 Type
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            public double Double_0
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }
        }

        public static void ProcessOffsetSharpCorner(CommonCanvas wpfcommonCanvas0, CAMShapeTool camshapeTool0, OffsetShape? offsetShape0)
        {
            if (offsetShape0 == null)
            {
                return;
            }
            if (camshapeTool0 == null)
            {
                _ = Common.ShowMessage(CommonFunction.GetUIMessage("INVALID_SHAPE_FOR_OFFSET"), CommonFunction.GetUIMessage("CHECK_CLOSED_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
                return;
            }
            CAMShapeTool cAMShapeTool = Smethod1(camshapeTool0, offsetShape0.OffsetBy, offsetShape0.OffsetInside, out bool bool_);
            if (bool_)
            {
                ArgumentNullException.ThrowIfNull(wpfcommonCanvas0);
                wpfcommonCanvas0.DataModel.AddObjects(wpfcommonCanvas0.DataModel.ActiveLayer, cAMShapeTool.GetDrawingObjects());
                if (bool_ && !offsetShape0.KeepOriginalShape)
                {
                    wpfcommonCanvas0.DataModel.DeleteObjects(wpfcommonCanvas0.DataModel.SelectedObjects);
                }
            }
            else
            {
                _ = Common.ShowMessage(CommonFunction.GetUIMessage("INVALID_SHAPE_FOR_OFFSET"), CommonFunction.GetUIMessage("Offset_Failure_Warning"));
            }
        }

        private static CAMShapeTool Smethod1(CAMShapeTool camshapeTool_0, double double_0, bool bool_0, out bool bool_1)
        {
            if (double_0 == 0.0)
            {
                bool_1 = true;
                return camshapeTool_0;
            }
            CloseShapeTool closeShapeTool_ = (CloseShapeTool)camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.Clone();
            CAMShapeTool? cAMShapeTool = (CAMShapeTool?)Smethod2(camshapeTool_0, double_0, bool_0, closeShapeTool_);
            if (cAMShapeTool == null)
            {
                bool_1 = false;
                return camshapeTool_0;
            }
            cAMShapeTool.Data = camshapeTool_0.Data;
            bool_1 = true;
            return cAMShapeTool;
        }

        private static IDrawObject? Smethod2(CAMShapeTool camshapeTool_0, double double_0, bool bool_0, CloseShapeTool closeShapeTool_0)
        {
            CloseShapeTool? closeShapeTool = (CloseShapeTool?)Smethod3(double_0, bool_0, closeShapeTool_0);
            if (closeShapeTool == null)
            {
                return null;
            }
            List<CloseShapeTool> list = [];
            bool bool_1 = !bool_0;
            for (int i = 0; i < camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects.Count; i++)
            {
                CloseShapeTool closeShapeTool2 = camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects[i];
                closeShapeTool2.IsOuterShape = camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects.Count > 1 && camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects[i].IsOuterShape;
                CloseShapeTool closeShapeTool_1 = (CloseShapeTool)closeShapeTool2.Clone();
                IDrawObject? drawObject = Smethod3(double_0, bool_1, closeShapeTool_1);
                if (drawObject != null)
                {
                    CAMShapeTool cAMShapeTool = new((drawObject as CloseShapeTool).CloseShapeParam.DrawingObjects);
                    if (cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer != null)
                    {
                        list.Add((CloseShapeTool)drawObject);
                    }
                }
            }
            CAMShapeTool cAMShapeTool2 = CAMShapeTool.New(camshapeTool_0.Id, closeShapeTool, list, camshapeTool_0.CAMShapeParam.MarkingShapes, camshapeTool_0.CAMShapeParam.OpenShapes);
            cAMShapeTool2.Id = camshapeTool_0.Id;
            cAMShapeTool2.UniqueID = camshapeTool_0.UniqueID;
            CAMShapeTool cAMShapeTool3 = (CAMShapeTool)cAMShapeTool2.Clone();
            List<CloseShapeTool> list2 = [cAMShapeTool3.CAMShapeParam.ClosedShapeOuterLayer];
            List<CloseShapeTool> list3 = list2;
            list3.AddRange([.. cAMShapeTool3.CAMShapeParam.ClosedShapeInnerObjects]);
            CAMShapeTool? cAMShapeTool4 = Smethod28(list3, cAMShapeTool3.CAMShapeParam.MarkingShapes, cAMShapeTool3.CAMShapeParam.OpenShapes);
            return cAMShapeTool4 != null ? cAMShapeTool2 : (IDrawObject?)null;
        }

        private static IDrawObject? Smethod3(double double_0, bool bool_0, CloseShapeTool closeShapeTool_0)
        {
            if (!Smethod4(double_0, bool_0, closeShapeTool_0))
            {
                CAMShapeTool? cAMShapeTool = CAMShapeTool.CreateCAMShape(closeShapeTool_0);
                if (cAMShapeTool == null)
                {
                    return null;
                }
            }
            return closeShapeTool_0;
        }

        private static bool Smethod4(double double_0, bool bool_0, CloseShapeTool closeShapeTool_0)
        {
            OffsetShape offsetShape = new()
            {
                OffsetBy = double_0,
                OffsetInside = bool_0
            };
            OffsetShape offsetShape_ = offsetShape;
            CloseShapeTool closeShapeTool_1 = (CloseShapeTool)closeShapeTool_0.Clone();
            Smethod5(ref closeShapeTool_1, offsetShape_);
            if (closeShapeTool_1 != null)
            {
                List<IDrawObject> drawingObjects = closeShapeTool_1.CloseShapeParam.DrawingObjects;
                for (int i = 0; i < drawingObjects.Count; i++)
                {
                    IDrawObject drawObject = drawingObjects[i];
                    if (drawObject.ObjectType == CommonEnums.eShape.Curve)
                    {
                        CurveParameter curveParameter = (CurveParameter)drawObject.ShapeParam;
                        if (curveParameter.Direction == CommonEnums.eArc3PDirection.kCW)
                        {
                            curveParameter.ChangeParameterOrder();
                        }
                        drawingObjects[i] = ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(curveParameter.CenterPoint, curveParameter.Radius, curveParameter.StartAngle, curveParameter.EndAngle));
                    }
                }
                closeShapeTool_0.CloseShapeParam.DrawingObjects.Clear();
                closeShapeTool_0.CloseShapeParam.DrawingObjects.AddRange(drawingObjects);
                return true;
            }
            return false;
        }

        private static void Smethod5(ref CloseShapeTool closeShapeTool_0, OffsetShape offsetShape_0)
        {
            double offsetBy = offsetShape_0.OffsetBy;
            bool offsetInside = offsetShape_0.OffsetInside;
            _ = closeShapeTool_0.BoundingBox;
            if (closeShapeTool_0.CloseShapeParam.DrawingObjects.Count == 1 && closeShapeTool_0.CloseShapeParam.DrawingObjects[0].IsCloseShape && closeShapeTool_0.CloseShapeParam.DrawingObjects[0].ObjectType != CommonEnums.eShape.Rectangle && closeShapeTool_0.CloseShapeParam.DrawingObjects[0].ObjectType != CommonEnums.eShape.Polygon && closeShapeTool_0.CloseShapeParam.DrawingObjects[0].ObjectType != CommonEnums.eShape.PolyLine)
            {
                IDrawObject drawObject = closeShapeTool_0.CloseShapeParam.DrawingObjects[0].Offset(offsetBy, offsetInside, closeShapeTool_0);
                if (drawObject == null)
                {
                    closeShapeTool_0 = null;
                }
                else
                {
                    closeShapeTool_0.CloseShapeParam.DrawingObjects[0] = drawObject;
                }
                return;
            }
            List<IDrawObject>? list = Offset(offsetShape_0, closeShapeTool_0);
            if (list == null)
            {
                closeShapeTool_0 = null;
                return;
            }
            _ = RectangleHelper.GetBoundingRectangle(list);
            closeShapeTool_0.CloseShapeParam.DrawingObjects = list;
        }

        private static List<IDrawObject>? Offset(OffsetShape offsetShape_0, CloseShapeTool closeShapeTool_0)
        {
            List<IDrawObject> drawingObjects = closeShapeTool_0.CloseShapeParam.DrawingObjects;
            List<IDrawObject> list_ = ShapeHelper.ConvertShapesToLineCurveCirclEllipseOnly(drawingObjects, bool0: false);
            List<CloseShapeTool> closedShapes = CloseShapeTool.GetClosedShapes(list_);
            if (closedShapes.Count == 0)
            {
                return null;
            }
            CloseShapeTool closeShapeTool = closedShapes.First();
            list_ = closeShapeTool.CloseShapeParam.DrawingObjects;
            for (int i = 0; i < list_.Count; i++)
            {
                IDrawObject drawObject = list_[i];
                if (drawObject.ObjectType == CommonEnums.eShape.Arc)
                {
                    ArcTool arcTool = (ArcTool)drawObject;
                    if (ArcHelper.GetArcLenght(arcTool.ArcParam) < 0.01)
                    {
                        list_.RemoveAt(i);
                        i--;
                    }
                    else
                    {
                        drawObject = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, new CurveParameter(arcTool.ArcParam.CenterPoint, arcTool.ArcParam.Radius, arcTool.ArcParam.StartPoint, arcTool.ArcParam.EndPoint, arcTool.ArcParam.Direction));
                        list_[i] = drawObject;
                    }
                }
            }
            Smethod24(ref list_);
            IEnumerable<UnitPoint> enumerable = Smethod21(list_);
            IEnumerable<UnitPoint> ienumerable_ = enumerable.First().IsEqual(enumerable.Last()) ? enumerable.Take(enumerable.Count() - 1) : enumerable;
            CommonEnums.eArc3PDirection eArc3PDirection = Smethod20(ienumerable_);
            if (offsetShape_0.OffsetInside)
            {
                if (eArc3PDirection == CommonEnums.eArc3PDirection.kCW)
                {
                    eArc3PDirection = CommonEnums.eArc3PDirection.kCCW;
                    Smethod22(ref list_);
                }
            }
            else if (eArc3PDirection == CommonEnums.eArc3PDirection.kCCW)
            {
                eArc3PDirection = CommonEnums.eArc3PDirection.kCW;
                Smethod22(ref list_);
            }
            List<IDrawObject> list = [];
            for (int j = 0; j < list_.Count; j++)
            {
                list.Add(list_[j].Clone());
            }
            closeShapeTool_0 = CloseShapeTool.CreateCloseShapeFromShapes([.. list_]);
            for (int k = 0; k < list_.Count; k++)
            {
                switch (list_[k].ObjectType)
                {
                    case CommonEnums.eShape.Curve:
                        {
                            CurveParameter curveParameter_ = (CurveParameter)list_[k].ShapeParam;
                            curveParameter_ = OffsetHelper.OffsetCurve(curveParameter_, offsetShape_0.OffsetBy, offsetShape_0.OffsetInside, eArc3PDirection);
                            if (curveParameter_.Radius > 0.0)
                            {
                                list_[k].ShapeParam = curveParameter_;
                                break;
                            }
                            LineTool lineTool = (LineTool)(list_[k] = ArcHelper.GetTangentLineAtBisectorAngle(list[k] as CurveTool));
                            list[k] = lineTool.Clone();
                            k--;
                            break;
                        }
                    case CommonEnums.eShape.Ellipse:
                        {
                            EllipseTool ellipseTool = (EllipseTool)list_[k];
                            IDrawObject drawObject2 = ellipseTool.Offset(offsetShape_0.OffsetBy, offsetShape_0.OffsetInside, null);
                            if (drawObject2 != null)
                            {
                                EllipseTool? ellipseTool2 = drawObject2 as EllipseTool;
                                ellipseTool.EllipseParam.XRadius = ellipseTool2.EllipseParam.XRadius;
                                ellipseTool.EllipseParam.YRadius = ellipseTool2.EllipseParam.YRadius;
                            }
                            break;
                        }
                    case CommonEnums.eShape.Line:
                        list_[k].ShapeParam = OffsetHelper.OffsetLine((LineParameter)list_[k].ShapeParam, offsetShape_0.OffsetBy, offsetShape_0.OffsetInside, closeShapeTool_0);
                        break;
                    case CommonEnums.eShape.Circle or CommonEnums.eShape.Arc or CommonEnums.eShape.Rectangle or
                        CommonEnums.eShape.PolyLine or CommonEnums.eShape.Polygon or CommonEnums.eShape.Text or
                        CommonEnums.eShape.ClosedShape or CommonEnums.eShape.LeadInLeadOut or
                        CommonEnums.eShape.CAMShape or CommonEnums.eShape.CuttingTool or CommonEnums.eShape.Arc2 or
                        CommonEnums.eShape.Arc3 or CommonEnums.eShape.BezierCurve or
                        CommonEnums.eShape.PolyBezierCurve or CommonEnums.eShape.Remnant or
                        CommonEnums.eShape.Dimension or CommonEnums.eShape.Insert or CommonEnums.eShape.Spline or
                        CommonEnums.eShape.MText or CommonEnums.eShape.RectangleUsingHeightWidth or
                        CommonEnums.eShape.RectangleUsingStartPointEndPoint or
                        CommonEnums.eShape.LineUsingInputDialog or CommonEnums.eShape.CircleUsingInputDialog or
                        CommonEnums.eShape.PolygonUsingInputDialog or CommonEnums.eShape.EllipseUsingInputDialog or
                        CommonEnums.eShape.ErrorTool or CommonEnums.eShape.Point or CommonEnums.eShape.Oval or
                        CommonEnums.eShape.RadiusSlot or CommonEnums.eShape.CommonCutGuide or
                        CommonEnums.eShape.CommonCutLeadGuide or CommonEnums.eShape.CommonCutLeadDirectionGuide or
                        CommonEnums.eShape.JoinTool or CommonEnums.eShape.Square or
                        CommonEnums.eShape.EquilateralTriangle or CommonEnums.eShape.Triangle or
                        CommonEnums.eShape.IrregularShape or CommonEnums.eShape.Image or
                        CommonEnums.eShape.TextMark:
                    default:
                        break;
                }
            }
            if (list_.Count < 2)
            {
                return null;
            }
            if (list_.Count == 2)
            {
                IDrawObject drawObject3 = list_[0];
                IDrawObject drawObject4 = list_[1];
                if (drawObject3.ObjectType == CommonEnums.eShape.Line && drawObject4.ObjectType == CommonEnums.eShape.Line)
                {
                    return null;
                }
            }
            IDrawObject? drawObject5 = null;
            List<IDrawObject> list_2 = [];
            List<IDrawObject>? list2 = null;
            int num = 0;
            while (true)
            {
                if (num < list_.Count)
                {
                    int num2 = (num + 1) % list_.Count;
                    IDrawObject drawObject6 = list_[num];
                    IDrawObject drawObject7 = list_[num2];
                    if (drawObject6.ObjectType == CommonEnums.eShape.Line && drawObject7.ObjectType == CommonEnums.eShape.Line)
                    {
                        LineTool lineTool_ = (LineTool)ShapeFactory.CreateShape(CommonEnums.eShape.Line, drawObject6.ShapeParam);
                        LineTool lineTool_2 = (LineTool)ShapeFactory.CreateShape(CommonEnums.eShape.Line, drawObject7.ShapeParam);
                        LineParameter lineParameter = (LineParameter)list[num].ShapeParam;
                        list2 = Smethod6(lineTool_, lineTool_2, offsetShape_0.OffsetBy, offsetShape_0.OffsetInside, lineParameter.EndPoint, eArc3PDirection);
                    }
                    else if (drawObject6.ObjectType == CommonEnums.eShape.Line && drawObject7.ObjectType == CommonEnums.eShape.Curve)
                    {
                        LineTool lineTool_3 = (LineTool)ShapeFactory.CreateShape(CommonEnums.eShape.Line, drawObject6.ShapeParam);
                        CurveTool curveTool_ = (CurveTool)ShapeFactory.CreateShape(CommonEnums.eShape.Curve, drawObject7.ShapeParam);
                        LineParameter lineParameter2 = (LineParameter)list[num].ShapeParam;
                        list2 = Smethod7(lineTool_3, curveTool_, offsetShape_0.OffsetBy, offsetShape_0.OffsetInside, lineParameter2.EndPoint, eArc3PDirection);
                    }
                    else if (drawObject6.ObjectType == CommonEnums.eShape.Curve && drawObject7.ObjectType == CommonEnums.eShape.Line)
                    {
                        CurveTool curveTool_2 = (CurveTool)ShapeFactory.CreateShape(CommonEnums.eShape.Curve, drawObject6.ShapeParam);
                        LineTool lineTool_4 = (LineTool)ShapeFactory.CreateShape(CommonEnums.eShape.Line, drawObject7.ShapeParam);
                        CurveParameter curveParameter = (CurveParameter)list[num].ShapeParam;
                        list2 = (drawObject5 == null) ? Smethod8(curveTool_2, lineTool_4, offsetShape_0.OffsetBy, offsetShape_0.OffsetInside, curveParameter.EndPoint, eArc3PDirection) : Smethod8(drawObject5 as CurveTool, lineTool_4, offsetShape_0.OffsetBy, offsetShape_0.OffsetInside, curveParameter.EndPoint, eArc3PDirection);
                    }
                    else if (drawObject6.ObjectType == CommonEnums.eShape.Curve && drawObject7.ObjectType == CommonEnums.eShape.Curve)
                    {
                        CurveTool curveTool_3 = (CurveTool)ShapeFactory.CreateShape(CommonEnums.eShape.Curve, drawObject6.ShapeParam);
                        CurveTool curveTool_4 = (CurveTool)ShapeFactory.CreateShape(CommonEnums.eShape.Curve, drawObject7.ShapeParam);
                        CurveParameter curveParameter2 = (CurveParameter)list[num].ShapeParam;
                        list2 = Smethod9(curveTool_3, curveTool_4, offsetShape_0.OffsetBy, offsetShape_0.OffsetInside, curveParameter2.EndPoint, eArc3PDirection);
                    }
                    else if (drawObject6.ObjectType == CommonEnums.eShape.Circle && drawObject7.ObjectType == CommonEnums.eShape.Circle)
                    {
                        list2 ??= [];
                        list2.Add(drawObject6);
                        list2.Add(drawObject7);
                    }
                    if (list2 == null || list2.Count <= 0)
                    {
                        break;
                    }
                    if (num > 0)
                    {
                        UnitPoint[] points = list2[0].ShapeParam.Points;
                        if (drawObject6.ObjectType == CommonEnums.eShape.Curve && ((CurveParameter)drawObject6.ShapeParam).Direction == CommonEnums.eArc3PDirection.kCW)
                        {
                            points =
                            [
                                drawObject5.ShapeParam.Points[2],
                                points[1],
                                points[0]
                            ];
                            list2[0].ShapeParam.Points = points;
                        }
                        else
                        {
                            ref UnitPoint reference = ref points[0];
                            reference = drawObject5.ShapeParam.Points[0];
                            list2[0].ShapeParam.Points = points;
                        }
                    }
                    if (list2.Count == 2)
                    {
                        list_2.Add(list2[0]);
                    }
                    else if (list2.Count > 2)
                    {
                        for (int l = 0; l < list2.Count - 1; l++)
                        {
                            list_2.Add(list2[l]);
                        }
                    }
                    drawObject5 = list2.Last();
                    if (num2 == 0)
                    {
                        IDrawObject drawObject8 = list_2.First();
                        UnitPoint[] points2 = drawObject8.ShapeParam.Points;
                        if (drawObject8.ObjectType == CommonEnums.eShape.Curve && ((CurveParameter)drawObject8.ShapeParam).Direction == CommonEnums.eArc3PDirection.kCW)
                        {
                            points2 =
                            [
                                drawObject5.ShapeParam.Points[2],
                                points2[1],
                                points2[0]
                            ];
                            drawObject8.ShapeParam.Points = points2;
                        }
                        else
                        {
                            ref UnitPoint reference2 = ref points2[0];
                            reference2 = drawObject5.ShapeParam.Points[0];
                            drawObject8.ShapeParam.Points = points2;
                        }
                    }
                    num++;
                    continue;
                }
                Smethod17(ref list_2);
                for (int m = 0; m < list_2.Count; m++)
                {
                    IDrawObject drawObject9 = list_2[m];
                    if (drawObject9.ObjectType == CommonEnums.eShape.Curve)
                    {
                        CurveParameter curveParameter3 = (CurveParameter)drawObject9.ShapeParam;
                        if (curveParameter3.Direction == CommonEnums.eArc3PDirection.kCW)
                        {
                            curveParameter3.ChangeParameterOrder();
                        }
                        list_2[m] = ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(curveParameter3.CenterPoint, curveParameter3.Radius, curveParameter3.StartAngle, curveParameter3.EndAngle));
                    }
                }
                return list_2;
            }
            return null;
        }

        private static List<IDrawObject> Smethod6(LineTool lineTool_0, LineTool lineTool_1, double double_0, bool bool_0, UnitPoint unitPoint_0, CommonEnums.eArc3PDirection eArc3PDirection_0)
        {
            List<IDrawObject> list = [];
            if (lineTool_0.LineParam.EndPoint.IsConnected(lineTool_1.LineParam.StartPoint, CommonConstants.MeetTolerance))
            {
                lineTool_0.LineParam.EndPoint = lineTool_1.LineParam.StartPoint;
                list.Add(lineTool_0);
                list.Add(lineTool_1);
                return list;
            }
            UnitPoint unitPoint_1 = UnitPoint.Empty;
            bool flag = LineHelper.LinesIntersect(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint, lineTool_1.LineParam.StartPoint, lineTool_1.LineParam.EndPoint, ref unitPoint_1, bool0: true, bool1: true);
            UnitPoint unitPoint_2 = (PointHelper.Distance(lineTool_0.LineParam.StartPoint, unitPoint_1) < PointHelper.Distance(lineTool_0.LineParam.EndPoint, unitPoint_1)) ? lineTool_0.LineParam.StartPoint : lineTool_0.LineParam.EndPoint;
            UnitPoint unitPoint_3 = (PointHelper.Distance(lineTool_1.LineParam.StartPoint, unitPoint_1) < PointHelper.Distance(lineTool_1.LineParam.EndPoint, unitPoint_1)) ? lineTool_1.LineParam.StartPoint : lineTool_1.LineParam.EndPoint;
            if (PointHelper.Distance(unitPoint_2, unitPoint_1) > lineTool_0.LineParam.Length || PointHelper.Distance(unitPoint_3, unitPoint_1) > lineTool_1.LineParam.Length)
            {
                flag = false;
            }
            if (flag)
            {
                lineTool_0.LineParam.EndPoint = unitPoint_1;
                lineTool_1.LineParam.StartPoint = unitPoint_1;
                list.Add(lineTool_0);
                list.Add(lineTool_1);
            }
            else
            {
                UnitPoint p = Smethod13(lineTool_0, lineTool_1, double_0, bool_0, unitPoint_0, eArc3PDirection_0);
                CurveParameter curveParameter = new(lineTool_0.LineParam.EndPoint, p, lineTool_1.LineParam.StartPoint);
                if (!curveParameter.CenterPoint.IsNaN)
                {
                    IDrawObject item = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter);
                    list.Add(lineTool_0);
                    list.Add(item);
                    list.Add(lineTool_1);
                }
                else
                {
                    IDrawObject item2 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(lineTool_0.LineParam.EndPoint, lineTool_1.LineParam.StartPoint));
                    list.Add(lineTool_0);
                    list.Add(item2);
                    list.Add(lineTool_1);
                }
            }
            return list;
        }

        private static List<IDrawObject> Smethod7(LineTool lineTool_0, CurveTool curveTool_0, double double_0, bool bool_0, UnitPoint unitPoint_0, CommonEnums.eArc3PDirection eArc3PDirection_0)
        {
            List<IDrawObject> list = [];
            if (lineTool_0.LineParam.EndPoint.IsConnected(curveTool_0.CurveParam.StartPoint, CommonConstants.MeetTolerance))
            {
                lineTool_0.LineParam.EndPoint = curveTool_0.CurveParam.StartPoint;
                list.Add(lineTool_0);
                list.Add(curveTool_0);
                return list;
            }
            double double_1 = 0.0;
            double double_2 = 0.0;
            double double_3 = 0.0;
            double double_4 = 0.0;
            int num = CircleHelper.FindLineCircleIntersections(curveTool_0.CurveParam.CenterPoint.X, curveTool_0.CurveParam.CenterPoint.Y, curveTool_0.CurveParam.Radius, lineTool_0.LineParam.StartPoint.X, lineTool_0.LineParam.StartPoint.Y, lineTool_0.LineParam.EndPoint.X, lineTool_0.LineParam.EndPoint.Y, ref double_1, ref double_2, ref double_3, ref double_4);
            if (num == 0)
            {
                LineTool lineTool = Smethod14(curveTool_0, bool_0: true);
                UnitPoint p = Smethod13(lineTool_0, lineTool, double_0, bool_0, unitPoint_0, eArc3PDirection_0);
                CurveParameter curveParameter = new(lineTool_0.LineParam.EndPoint, p, curveTool_0.CurveParam.StartPoint);
                if (!curveParameter.CenterPoint.IsNaN)
                {
                    IDrawObject item = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter);
                    list.Add(lineTool_0);
                    list.Add(item);
                    list.Add(curveTool_0);
                }
                else
                {
                    IDrawObject item2 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(lineTool_0.LineParam.EndPoint, lineTool.LineParam.StartPoint));
                    list.Add(lineTool_0);
                    list.Add(item2);
                    list.Add(curveTool_0);
                }
            }
            else
            {
                UnitPoint unitPoint = new(double_1, double_2);
                UnitPoint unitPoint_1 = new(double_3, double_4);
                if (num == 2)
                {
                    unitPoint = Smethod16(lineTool_0, curveTool_0, unitPoint, unitPoint_1, bool_0: true);
                }
                bool flag = LineHelper.IsPointInLine(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint, unitPoint, CommonConstants.PointTolerance);
                bool flag2 = ArcHelper.IsPointOnCurve(curveTool_0.CurveParam, unitPoint, CommonConstants.PointTolerance);
                if (flag && !flag2)
                {
                    IDrawObject item3 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(lineTool_0.LineParam.EndPoint, curveTool_0.CurveParam.StartPoint));
                    list.Add(lineTool_0);
                    list.Add(item3);
                    list.Add(curveTool_0);
                }
                else
                {
                    lineTool_0.LineParam.EndPoint = unitPoint;
                    curveTool_0.CurveParam.StartPoint = unitPoint;
                    list.Add(lineTool_0);
                    list.Add(curveTool_0);
                }
            }
            return list;
        }

        private static List<IDrawObject> Smethod8(CurveTool curveTool_0, LineTool lineTool_0, double double_0, bool bool_0, UnitPoint unitPoint_0, CommonEnums.eArc3PDirection eArc3PDirection_0)
        {
            List<IDrawObject> list = [];
            if (curveTool_0.CurveParam.EndPoint.IsConnected(lineTool_0.LineParam.StartPoint, CommonConstants.MeetTolerance))
            {
                curveTool_0.CurveParam.EndPoint = lineTool_0.LineParam.StartPoint;
                list.Add(curveTool_0);
                list.Add(lineTool_0);
                return list;
            }
            double double_1 = 0.0;
            double double_2 = 0.0;
            double double_3 = 0.0;
            double double_4 = 0.0;
            int num = CircleHelper.FindLineCircleIntersections(curveTool_0.CurveParam.CenterPoint.X, curveTool_0.CurveParam.CenterPoint.Y, curveTool_0.CurveParam.Radius, lineTool_0.LineParam.StartPoint.X, lineTool_0.LineParam.StartPoint.Y, lineTool_0.LineParam.EndPoint.X, lineTool_0.LineParam.EndPoint.Y, ref double_1, ref double_2, ref double_3, ref double_4);
            if (num == 0)
            {
                LineTool lineTool = Smethod14(curveTool_0, bool_0: false);
                UnitPoint p = Smethod13(lineTool, lineTool_0, double_0, bool_0, unitPoint_0, eArc3PDirection_0);
                CurveParameter curveParameter = new(curveTool_0.CurveParam.EndPoint, p, lineTool_0.LineParam.StartPoint);
                if (!curveParameter.CenterPoint.IsNaN)
                {
                    IDrawObject item = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter);
                    list.Add(curveTool_0);
                    list.Add(item);
                    list.Add(lineTool_0);
                }
                else
                {
                    IDrawObject item2 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(lineTool.LineParam.EndPoint, lineTool_0.LineParam.StartPoint));
                    list.Add(curveTool_0);
                    list.Add(item2);
                    list.Add(lineTool_0);
                }
            }
            else
            {
                UnitPoint unitPoint = new(double_1, double_2);
                UnitPoint unitPoint_1 = new(double_3, double_4);
                if (num == 2)
                {
                    unitPoint = Smethod16(lineTool_0, curveTool_0, unitPoint, unitPoint_1, bool_0: false);
                }
                lineTool_0.LineParam.StartPoint = unitPoint;
                curveTool_0.CurveParam.EndPoint = unitPoint;
                list.Add(curveTool_0);
                list.Add(lineTool_0);
            }
            return list;
        }

        private static List<IDrawObject> Smethod9(CurveTool curveTool_0, CurveTool curveTool_1, double double_0, bool bool_0, UnitPoint unitPoint_0, CommonEnums.eArc3PDirection eArc3PDirection_0)
        {
            List<IDrawObject> list = [];
            if (curveTool_0.CurveParam.EndPoint.IsConnected(curveTool_1.CurveParam.StartPoint, CommonConstants.MeetTolerance))
            {
                curveTool_0.CurveParam.EndPoint = curveTool_1.CurveParam.StartPoint;
                list.Add(curveTool_0);
                list.Add(curveTool_1);
                return list;
            }
            double double_1 = 0.0;
            double double_2 = 0.0;
            double double_3 = 0.0;
            double double_4 = 0.0;
            if (CircleHelper.CircleCirlceIntersection(curveTool_0.CurveParam.CenterPoint.X, curveTool_0.CurveParam.CenterPoint.Y, curveTool_0.CurveParam.Radius, curveTool_1.CurveParam.CenterPoint.X, curveTool_1.CurveParam.CenterPoint.Y, curveTool_1.CurveParam.Radius, ref double_1, ref double_2, ref double_3, ref double_4) == 0)
            {
                LineTool lineTool = Smethod14(curveTool_0, bool_0: false);
                LineTool lineTool2 = Smethod14(curveTool_1, bool_0: true);
                UnitPoint p = Smethod13(lineTool, lineTool2, double_0, bool_0, unitPoint_0, eArc3PDirection_0);
                CurveParameter curveParameter = new(curveTool_0.CurveParam.EndPoint, p, curveTool_1.CurveParam.StartPoint);
                if (!curveParameter.CenterPoint.IsNaN)
                {
                    IDrawObject item = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter);
                    list.Add(curveTool_0);
                    list.Add(item);
                    list.Add(curveTool_1);
                }
                else
                {
                    IDrawObject item2 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(lineTool.LineParam.EndPoint, lineTool2.LineParam.StartPoint));
                    list.Add(curveTool_0);
                    list.Add(item2);
                    list.Add(curveTool_1);
                }
            }
            else
            {
                UnitPoint unitPoint_1 = new(double_1, double_2);
                UnitPoint unitPoint_2 = new(double_3, double_4);
                unitPoint_1 = Smethod12(curveTool_0, curveTool_1, unitPoint_1, unitPoint_2);
                bool flag = ArcHelper.IsPointOnCurve(curveTool_0.CurveParam, unitPoint_1, CommonConstants.PointTolerance);
                bool flag2 = ArcHelper.IsPointOnCurve(curveTool_1.CurveParam, unitPoint_1, CommonConstants.PointTolerance);
                if (flag && flag2)
                {
                    curveTool_0.CurveParam.EndPoint = unitPoint_1;
                    curveTool_1.CurveParam.StartPoint = unitPoint_1;
                    list.Add(curveTool_0);
                    list.Add(curveTool_1);
                }
                else if (!flag && !flag2)
                {
                    LineTool lineTool3 = Smethod14(curveTool_0, bool_0: false);
                    LineTool lineTool4 = Smethod14(curveTool_1, bool_0: true);
                    UnitPoint p2 = Smethod13(lineTool3, lineTool4, double_0, bool_0, unitPoint_0, eArc3PDirection_0);
                    _ = new CurveParameter(curveTool_0.CurveParam.EndPoint, p2, curveTool_1.CurveParam.StartPoint);
                    IDrawObject item3 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(lineTool3.LineParam.EndPoint, lineTool4.LineParam.StartPoint));
                    list.Add(curveTool_0);
                    list.Add(item3);
                    list.Add(curveTool_1);
                }
                else
                {
                    IDrawObject item4 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(curveTool_0.CurveParam.EndPoint, curveTool_1.CurveParam.StartPoint));
                    list.Add(curveTool_0);
                    list.Add(item4);
                    list.Add(curveTool_1);
                }
            }
            return list;
        }

        private static UnitPoint Smethod12(CurveTool curveTool_0, CurveTool curveTool_1, UnitPoint unitPoint_0, UnitPoint unitPoint_1)
        {
            bool flag = ArcHelper.IsPointOnCurve(curveTool_0.CurveParam, unitPoint_0, CommonConstants.PointTolerance);
            bool flag2 = ArcHelper.IsPointOnCurve(curveTool_1.CurveParam, unitPoint_0, CommonConstants.PointTolerance);
            bool flag3 = flag && flag2;
            bool flag4 = ArcHelper.IsPointOnCurve(curveTool_0.CurveParam, unitPoint_1, CommonConstants.PointTolerance);
            bool flag5 = ArcHelper.IsPointOnCurve(curveTool_1.CurveParam, unitPoint_1, CommonConstants.PointTolerance);
            bool flag6 = flag4 && flag5;
            return flag3 && flag6
                ? (PointHelper.Distance(curveTool_0.CurveParam.EndPoint, unitPoint_0) < PointHelper.Distance(curveTool_0.CurveParam.EndPoint, unitPoint_1)) ? unitPoint_0 : unitPoint_1
                : flag3
                ? unitPoint_0
                : flag6
                ? unitPoint_1
                : !flag && !flag2
                ? !flag4 && !flag5
                    ? (PointHelper.Distance(curveTool_0.CurveParam.EndPoint, unitPoint_0) < PointHelper.Distance(curveTool_0.CurveParam.EndPoint, unitPoint_1)) ? unitPoint_0 : unitPoint_1
                    : unitPoint_1
                : unitPoint_0;
        }

        private static UnitPoint Smethod13(LineTool lineTool_0, LineTool lineTool_1, double double_0, bool bool_0, UnitPoint unitPoint_0, CommonEnums.eArc3PDirection eArc3PDirection_0)
        {
            bool flag = false;
            double num;
            double num2;
            if (eArc3PDirection_0 == CommonEnums.eArc3PDirection.kCW && !bool_0)
            {
                num = LineHelper.LineAngle(lineTool_0.LineParam.EndPoint, lineTool_0.LineParam.StartPoint);
                num2 = LineHelper.LineAngle(lineTool_1.LineParam.StartPoint, lineTool_1.LineParam.EndPoint);
                flag = true;
            }
            else
            {
                num = LineHelper.LineAngle(lineTool_1.LineParam.StartPoint, lineTool_1.LineParam.EndPoint);
                num2 = LineHelper.LineAngle(lineTool_0.LineParam.EndPoint, lineTool_0.LineParam.StartPoint);
            }
            if (num2 < num)
            {
                num2 += 360.0;
            }
            double num3 = ((num2 - num) / 2.0) + num;
            if (num == num2)
            {
                num3 = num + 90.0;
            }
            if (flag)
            {
                num3 += 180.0;
            }
            if (num3 > 360.0)
            {
                num3 -= 360.0;
            }
            return HitUtil.LineEndpointFloating(unitPoint_0, ConversionHelper.DegressToRadians(num3), double_0, bool0: false);
        }

        private static LineTool Smethod14(CurveTool curveTool_0, bool bool_0)
        {
            UnitPoint[] polylinePoints = curveTool_0.GetPolylinePoints(isAllPoints: false);
            List<UnitPoint> list = bool_0 ? [.. polylinePoints.Take(2)] : [.. polylinePoints.Skip(polylinePoints.Length - 2)];
            return (LineTool)ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(list[0], list[1]));
        }

        private static UnitPoint Smethod16(LineTool lineTool_0, CurveTool curveTool_0, UnitPoint unitPoint_0, UnitPoint unitPoint_1, bool bool_0)
        {
            bool flag = LineHelper.IsPointInLine(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint, unitPoint_0, 0.0);
            bool flag3;
            bool flag2 = (flag3 = ArcHelper.IsPointOnCurve(curveTool_0.CurveParam, unitPoint_0, CommonConstants.LineIntersectionTolerance)) && flag;
            bool flag4 = LineHelper.IsPointInLine(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint, unitPoint_1, 0.0);
            bool flag6;
            bool flag5 = (flag6 = ArcHelper.IsPointOnCurve(curveTool_0.CurveParam, unitPoint_1, CommonConstants.LineIntersectionTolerance)) && flag4;
            if (flag2 && flag5)
            {
                UnitPoint result = (!bool_0) ? ((PointHelper.Distance(lineTool_0.LineParam.StartPoint, unitPoint_0) > PointHelper.Distance(lineTool_0.LineParam.StartPoint, unitPoint_1)) ? unitPoint_1 : unitPoint_0) : ((PointHelper.Distance(lineTool_0.LineParam.EndPoint, unitPoint_0) > PointHelper.Distance(lineTool_0.LineParam.EndPoint, unitPoint_1)) ? unitPoint_1 : unitPoint_0);
                return result;
            }
            if (!flag3 && !flag6)
            {
                if (!flag && !flag4)
                {
                    return bool_0
                        ? (PointHelper.Distance(lineTool_0.LineParam.EndPoint, unitPoint_0) > PointHelper.Distance(lineTool_0.LineParam.EndPoint, unitPoint_1)) ? unitPoint_1 : unitPoint_0
                        : (PointHelper.Distance(lineTool_0.LineParam.StartPoint, unitPoint_0) > PointHelper.Distance(lineTool_0.LineParam.StartPoint, unitPoint_1)) ? unitPoint_1 : unitPoint_0;
                }
                UnitPoint result2 = bool_0
                    ? (PointHelper.Distance(lineTool_0.LineParam.EndPoint, unitPoint_0) > PointHelper.Distance(lineTool_0.LineParam.EndPoint, unitPoint_1)) ? unitPoint_1 : unitPoint_0
                    : (PointHelper.Distance(lineTool_0.LineParam.StartPoint, unitPoint_0) > PointHelper.Distance(lineTool_0.LineParam.StartPoint, unitPoint_1)) ? unitPoint_1 : unitPoint_0;
                return result2;
            }
            UnitPoint result3 = bool_0
                ? (PointHelper.Distance(lineTool_0.LineParam.EndPoint, unitPoint_0) > PointHelper.Distance(lineTool_0.LineParam.EndPoint, unitPoint_1)) ? unitPoint_1 : unitPoint_0
                : (PointHelper.Distance(lineTool_0.LineParam.StartPoint, unitPoint_0) > PointHelper.Distance(lineTool_0.LineParam.StartPoint, unitPoint_1)) ? unitPoint_1 : unitPoint_0;
            return result3;
        }

        private static void Smethod17(ref List<IDrawObject> list_0)
        {
            List<UnitPoint> list = [];
            UnitPoint unitPoint_ = UnitPoint.Empty;
            UnitPoint unitPoint_2 = UnitPoint.Empty;
            LineTool? lineTool = null;
            CurveTool? curveTool = null;
            LineTool? lineTool2 = null;
            CurveTool? curveTool2 = null;
            _ = list_0.Count;
            CommonEnums.eShape eShape = CommonEnums.eShape.Line;
            HitUtil.ResolveIntersectionStatus resolveIntersectionStatus = HitUtil.ResolveIntersectionStatus.NonIntersecting;
            bool flag = false;
            for (int i = 0; i < list_0.Count - 1; i++)
            {
                int num = (i + 1) % list_0.Count;
                IDrawObject drawObject = list_0[i];
                switch (drawObject)
                {
                    case CurveTool curve when curve.ObjectType == CommonEnums.eShape.Curve:
                        curveTool = curve;
                        eShape = CommonEnums.eShape.Curve;
                        break;
                    case { ObjectType: CommonEnums.eShape.Line }:
                        lineTool = (LineTool)drawObject;
                        eShape = CommonEnums.eShape.Line;
                        break;
                    default:
                        break;
                }
                for (int j = num; j < list_0.Count; j++)
                {
                    flag = false;
                    IDrawObject drawObject2 = list_0[j];
                    switch (eShape)
                    {
                        case CommonEnums.eShape.Line:
                            resolveIntersectionStatus = HitUtil.IsIntersectsWithLine(lineTool, drawObject2, ref unitPoint_, ref unitPoint_2, CommonConstants.ResolveTolerance);
                            break;
                        case CommonEnums.eShape.Curve:
                            resolveIntersectionStatus = HitUtil.IsIntersectsWithCurve(curveTool, drawObject2, ref unitPoint_, ref unitPoint_2, CommonConstants.ResolveTolerance);
                            break;
                        case CommonEnums.eShape.Circle or CommonEnums.eShape.Arc or CommonEnums.eShape.Rectangle or
                            CommonEnums.eShape.Ellipse or CommonEnums.eShape.PolyLine or CommonEnums.eShape.Polygon or
                            CommonEnums.eShape.Text or CommonEnums.eShape.ClosedShape or
                            CommonEnums.eShape.LeadInLeadOut or CommonEnums.eShape.CAMShape or
                            CommonEnums.eShape.CuttingTool or CommonEnums.eShape.Arc2 or CommonEnums.eShape.Arc3 or
                            CommonEnums.eShape.BezierCurve or CommonEnums.eShape.PolyBezierCurve or
                            CommonEnums.eShape.Remnant or CommonEnums.eShape.Dimension or CommonEnums.eShape.Insert or
                            CommonEnums.eShape.Spline or CommonEnums.eShape.MText or
                            CommonEnums.eShape.RectangleUsingHeightWidth or
                            CommonEnums.eShape.RectangleUsingStartPointEndPoint or
                            CommonEnums.eShape.LineUsingInputDialog or CommonEnums.eShape.CircleUsingInputDialog or
                            CommonEnums.eShape.PolygonUsingInputDialog or
                            CommonEnums.eShape.EllipseUsingInputDialog or CommonEnums.eShape.ErrorTool or
                            CommonEnums.eShape.Point or CommonEnums.eShape.Oval or CommonEnums.eShape.RadiusSlot or
                            CommonEnums.eShape.CommonCutGuide or CommonEnums.eShape.CommonCutLeadGuide or
                            CommonEnums.eShape.CommonCutLeadDirectionGuide or CommonEnums.eShape.JoinTool or
                            CommonEnums.eShape.Square or CommonEnums.eShape.EquilateralTriangle or
                            CommonEnums.eShape.Triangle or CommonEnums.eShape.IrregularShape or
                            CommonEnums.eShape.Image or CommonEnums.eShape.TextMark:
                        default:
                            break;
                    }
                    if (drawObject2.ObjectType == CommonEnums.eShape.Line)
                    {
                        lineTool2 = (LineTool)drawObject2;
                    }
                    else if (drawObject2.ObjectType == CommonEnums.eShape.Curve)
                    {
                        curveTool2 = (CurveTool)drawObject2;
                    }
                    switch (resolveIntersectionStatus)
                    {
                        case HitUtil.ResolveIntersectionStatus.ShapeClosed:
                            return;
                        case HitUtil.ResolveIntersectionStatus.NonIntersecting:
                        default:
                            continue;
                        case HitUtil.ResolveIntersectionStatus.Shape1InsideShape2:
                            list_0.RemoveAt(i);
                            flag = true;
                            break;
                        case HitUtil.ResolveIntersectionStatus.Parallel:
                        case HitUtil.ResolveIntersectionStatus.Shape2InsideShape1:
                            list_0.RemoveAt(j);
                            flag = true;
                            break;
                        case HitUtil.ResolveIntersectionStatus.IsIntersecting:
                        case HitUtil.ResolveIntersectionStatus.Overlaps:
                            if (Smethod19(list_0, i, j))
                            {
                                if (drawObject.ObjectType == CommonEnums.eShape.Line)
                                {
                                    lineTool.LineParam.EndPoint = unitPoint_;
                                }
                                else if (drawObject.ObjectType == CommonEnums.eShape.Curve)
                                {
                                    curveTool.CurveParam.EndPoint = unitPoint_;
                                }
                                if (drawObject2.ObjectType == CommonEnums.eShape.Line)
                                {
                                    lineTool2.LineParam.StartPoint = unitPoint_;
                                }
                                else if (drawObject2.ObjectType == CommonEnums.eShape.Curve)
                                {
                                    curveTool2.CurveParam.StartPoint = unitPoint_;
                                }
                                for (int k = i + 1; k < j; k++)
                                {
                                    list_0.RemoveAt(i + 1);
                                }
                            }
                            else
                            {
                                if (drawObject.ObjectType == CommonEnums.eShape.Line)
                                {
                                    lineTool.LineParam.StartPoint = unitPoint_;
                                }
                                else if (drawObject.ObjectType == CommonEnums.eShape.Curve)
                                {
                                    curveTool.CurveParam.StartPoint = unitPoint_;
                                }
                                if (drawObject2.ObjectType == CommonEnums.eShape.Line)
                                {
                                    lineTool2.LineParam.EndPoint = unitPoint_;
                                }
                                else if (drawObject2.ObjectType == CommonEnums.eShape.Curve)
                                {
                                    curveTool2.CurveParam.EndPoint = unitPoint_;
                                }
                                Smethod18(list_0, i, j);
                            }
                            list.Add(unitPoint_);
                            flag = true;
                            break;
                    }
                    break;
                }
                if (flag)
                {
                    i = -1;
                }
            }
        }

        private static void Smethod18(List<IDrawObject> list_0, int int_0, int int_1)
        {
            int count = list_0.Count;
            for (int i = int_1 + 1; i < count; i++)
            {
                list_0.RemoveAt(int_1 + 1);
            }
            for (int j = 0; j < int_0; j++)
            {
                list_0.RemoveAt(0);
            }
        }

        private static bool Smethod19(List<IDrawObject> list_0, int int_0, int int_1)
        {
            if (int_0 + 1 == int_1)
            {
                return true;
            }
            double num = 0.0;
            double num2 = 0.0;
            for (int i = int_0 + 1; i < int_1; i++)
            {
                IDrawObject drawObject = list_0[i];
                switch (drawObject)
                {
                    case CurveTool curve when curve.ObjectType == CommonEnums.eShape.Curve:
                        {
                            CurveTool curveTool = curve;
                            num += Math.Abs(Math.PI * 2.0 * curveTool.CurveParam.Radius * curveTool.CurveParam.SweepAngle / 360.0);
                            break;
                        }
                    case { ObjectType: CommonEnums.eShape.Line }:
                        {
                            LineTool lineTool = (LineTool)drawObject;
                            num += PointHelper.Distance(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint);
                            break;
                        }
                    default:
                        break;
                }
            }
            for (int j = int_1 + 1; j < list_0.Count; j++)
            {
                IDrawObject drawObject = list_0[j];
                switch (drawObject)
                {
                    case CurveTool curve2 when curve2.ObjectType == CommonEnums.eShape.Curve:
                        {
                            CurveTool curveTool2 = curve2;
                            num2 += Math.Abs(Math.PI * 2.0 * curveTool2.CurveParam.Radius * curveTool2.CurveParam.SweepAngle / 360.0);
                            break;
                        }
                    case { ObjectType: CommonEnums.eShape.Line }:
                        {
                            LineTool lineTool2 = (LineTool)drawObject;
                            num2 += PointHelper.Distance(lineTool2.LineParam.StartPoint, lineTool2.LineParam.EndPoint);
                            break;
                        }
                    default:
                        break;
                }
            }
            if (int_0 > 0)
            {
                for (int k = 0; k < int_0; k++)
                {
                    IDrawObject drawObject = list_0[k];
                    switch (drawObject)
                    {
                        case CurveTool curve3 when curve3.ObjectType == CommonEnums.eShape.Curve:
                            {
                                CurveTool curveTool3 = curve3;
                                num2 += Math.Abs(Math.PI * 2.0 * curveTool3.CurveParam.Radius * curveTool3.CurveParam.SweepAngle / 360.0);
                                break;
                            }
                        case { ObjectType: CommonEnums.eShape.Line }:
                            {
                                LineTool lineTool3 = (LineTool)drawObject;
                                num2 += PointHelper.Distance(lineTool3.LineParam.StartPoint, lineTool3.LineParam.EndPoint);
                                break;
                            }
                        default:
                            break;
                    }
                }
            }
            return num < num2;
        }

        private static CommonEnums.eArc3PDirection Smethod20(IEnumerable<UnitPoint> ienumerable_0)
        {
            CommonEnums.eRotationDirection direction = HitUtil.GetDirection([.. ienumerable_0]);
            return direction != CommonEnums.eRotationDirection.CW ? CommonEnums.eArc3PDirection.kCCW : CommonEnums.eArc3PDirection.kCW;
        }

        private static IEnumerable<UnitPoint> Smethod21(List<IDrawObject> list_0)
        {
            List<UnitPoint> list = [];
            foreach (UnitPoint[] item in list_0.Select(idrawObject_0 => idrawObject_0.GetPolylinePoints(isAllPoints: true)))
            {
                if (list.Count > 0)
                {
                    list.AddRange(list.Last().IsEqual(item.First()) ? item.Skip(1) : item);
                }
                else
                {
                    list.AddRange(item);
                }
            }
            return list;
        }

        private static void Smethod22(ref List<IDrawObject> list_0)
        {
            list_0.Reverse();
            for (int i = 0; i < list_0.Count; i++)
            {
                list_0[i].ShapeParam.ChangeParameterOrder();
            }
        }

        private static void Smethod24(ref List<IDrawObject> list_0)
        {
            for (int i = 0; i < list_0.Count - 1; i++)
            {
                IDrawObject drawObject = list_0[i];
                IDrawObject drawObject2 = list_0[i + 1];
                if (drawObject.ObjectType == CommonEnums.eShape.Circle || drawObject2.ObjectType == CommonEnums.eShape.Circle)
                {
                    continue;
                }
                if (drawObject.ObjectType == CommonEnums.eShape.Line)
                {
                    if (drawObject2.ObjectType == CommonEnums.eShape.Line)
                    {
                        Smethod25((LineTool)drawObject, (LineTool)drawObject2);
                    }
                    else if (drawObject2.ObjectType == CommonEnums.eShape.Curve)
                    {
                        Smethod26((LineTool)drawObject, (CurveTool)drawObject2, bool_0: true);
                    }
                }
                else if (drawObject.ObjectType == CommonEnums.eShape.Curve)
                {
                    if (drawObject2.ObjectType == CommonEnums.eShape.Line)
                    {
                        Smethod26((LineTool)drawObject2, (CurveTool)drawObject, bool_0: false);
                    }
                    else if (drawObject2.ObjectType == CommonEnums.eShape.Curve)
                    {
                        Smethod27((CurveTool)drawObject, (CurveTool)drawObject2);
                    }
                }
            }
        }

        private static void Smethod25(LineTool lineTool_0, LineTool lineTool_1)
        {
            if (lineTool_0.LineParam.EndPoint.IsConnected(lineTool_1.LineParam.EndPoint))
            {
                lineTool_1.LineParam.ChangeParameterOrder();
            }
            else
            {
                if (lineTool_0.LineParam.EndPoint.IsConnected(lineTool_1.LineParam.StartPoint))
                {
                    return;
                }
                if (lineTool_0.LineParam.StartPoint.IsConnected(lineTool_1.LineParam.StartPoint))
                {
                    lineTool_0.LineParam.ChangeParameterOrder();
                    return;
                }
                if (lineTool_0.LineParam.StartPoint.IsConnected(lineTool_1.LineParam.EndPoint))
                {
                    lineTool_0.ShapeParam.ChangeParameterOrder();
                    lineTool_1.ShapeParam.ChangeParameterOrder();
                    return;
                }
                List<Class1296> list_0 = [];
                double double_ = double.NaN;
                if (lineTool_0.LineParam.StartPoint.IsConnected(lineTool_1.LineParam.EndPoint, CommonConstants.ArrangeTolerance, ref double_))
                {
                    list_0.Add(new Class1296
                    {
                        Type = (Class1296.Enum14)1,
                        Double_0 = double_
                    });
                }
                if (lineTool_0.LineParam.StartPoint.IsConnected(lineTool_1.LineParam.StartPoint, CommonConstants.ArrangeTolerance, ref double_))
                {
                    list_0.Add(new Class1296
                    {
                        Type = 0,
                        Double_0 = double_
                    });
                }
                if (lineTool_0.LineParam.EndPoint.IsConnected(lineTool_1.LineParam.EndPoint, CommonConstants.ArrangeTolerance, ref double_))
                {
                    list_0.Add(new Class1296
                    {
                        Type = (Class1296.Enum14)3,
                        Double_0 = double_
                    });
                }
                if (lineTool_0.LineParam.EndPoint.IsConnected(lineTool_1.LineParam.StartPoint, CommonConstants.ArrangeTolerance, ref double_))
                {
                    list_0.Add(new Class1296
                    {
                        Type = (Class1296.Enum14)2,
                        Double_0 = double_
                    });
                }
                if (list_0.Count == 0)
                {
                    return;
                }
                Class1296? @class = list_0.FirstOrDefault(class1296_0 => class1296_0.Double_0 == list_0.Min(class2 => class2.Double_0));
                if (@class != null)
                {
                    switch (@class.Type)
                    {
                        case 0:
                            lineTool_0.LineParam.ChangeParameterOrder();
                            break;
                        case (Class1296.Enum14)1:
                            lineTool_0.ShapeParam.ChangeParameterOrder();
                            lineTool_1.ShapeParam.ChangeParameterOrder();
                            break;
                        case (Class1296.Enum14)3:
                            lineTool_1.LineParam.ChangeParameterOrder();
                            break;
                        case (Class1296.Enum14)2:
                            break;
                        default:
                            break;
                    }
                }
            }
        }

        private static void Smethod26(LineTool lineTool_0, CurveTool curveTool_0, bool bool_0)
        {
            if (bool_0)
            {
                if (lineTool_0.LineParam.EndPoint.IsConnected(curveTool_0.CurveParam.StartPoint))
                {
                    return;
                }
                if (lineTool_0.LineParam.StartPoint.IsConnected(curveTool_0.CurveParam.EndPoint))
                {
                    lineTool_0.LineParam.ChangeParameterOrder();
                    curveTool_0.CurveParam.ChangeParameterOrder();
                    return;
                }
                if (lineTool_0.LineParam.StartPoint.IsConnected(curveTool_0.CurveParam.StartPoint))
                {
                    lineTool_0.LineParam.ChangeParameterOrder();
                    return;
                }
                if (lineTool_0.LineParam.EndPoint.IsConnected(curveTool_0.CurveParam.EndPoint))
                {
                    curveTool_0.CurveParam.ChangeParameterOrder();
                    return;
                }
                List<Class1296> list_0 = [];
                double double_ = double.NaN;
                if (lineTool_0.LineParam.StartPoint.IsConnected(curveTool_0.CurveParam.EndPoint, CommonConstants.ArrangeTolerance, ref double_))
                {
                    list_0.Add(new Class1296
                    {
                        Type = (Class1296.Enum14)1,
                        Double_0 = double_
                    });
                }
                if (lineTool_0.LineParam.StartPoint.IsConnected(curveTool_0.CurveParam.StartPoint, CommonConstants.ArrangeTolerance, ref double_))
                {
                    list_0.Add(new Class1296
                    {
                        Type = 0,
                        Double_0 = double_
                    });
                }
                if (lineTool_0.LineParam.EndPoint.IsConnected(curveTool_0.CurveParam.EndPoint, CommonConstants.ArrangeTolerance, ref double_))
                {
                    list_0.Add(new Class1296
                    {
                        Type = (Class1296.Enum14)3,
                        Double_0 = double_
                    });
                }
                if (lineTool_0.LineParam.EndPoint.IsConnected(curveTool_0.CurveParam.StartPoint, CommonConstants.ArrangeTolerance, ref double_))
                {
                    list_0.Add(new Class1296
                    {
                        Type = (Class1296.Enum14)2,
                        Double_0 = double_
                    });
                }
                if (list_0.Count == 0)
                {
                    return;
                }
                Class1296? @class = list_0.FirstOrDefault(class1296_0 => class1296_0.Double_0 == list_0.Min(class3 => class3.Double_0));
                if (@class == null)
                {
                    return;
                }
                switch (@class.Type)
                {
                    case 0:
                        {
                            CurveParameter curveParam = curveTool_0.CurveParam;
                            if (!ArcHelper.IsPointInCurve(curveParam.CenterPoint, curveParam.Radius, curveParam.StartAngle, curveParam.EndAngle, lineTool_0.LineParam.EndPoint, CommonConstants.ArrangeTolerance, curveParam.Direction))
                            {
                                lineTool_0.LineParam.ChangeParameterOrder();
                            }
                            break;
                        }
                    case (Class1296.Enum14)1:
                        lineTool_0.LineParam.ChangeParameterOrder();
                        curveTool_0.CurveParam.ChangeParameterOrder();
                        break;
                    case (Class1296.Enum14)3:
                        curveTool_0.CurveParam.ChangeParameterOrder();
                        break;
                    case (Class1296.Enum14)2:
                        break;
                    default:
                        break;
                }
            }
            else if (curveTool_0.CurveParam.StartPoint.IsConnected(lineTool_0.LineParam.EndPoint))
            {
                lineTool_0.LineParam.ChangeParameterOrder();
                curveTool_0.CurveParam.ChangeParameterOrder();
            }
            else if (curveTool_0.CurveParam.StartPoint.IsConnected(lineTool_0.LineParam.StartPoint))
            {
                curveTool_0.CurveParam.ChangeParameterOrder();
            }
            else if (curveTool_0.CurveParam.EndPoint.IsConnected(lineTool_0.LineParam.EndPoint))
            {
                lineTool_0.LineParam.ChangeParameterOrder();
            }
            else
            {
                if (curveTool_0.CurveParam.EndPoint.IsConnected(lineTool_0.LineParam.StartPoint))
                {
                    return;
                }
                List<Class1296> list_1 = [];
                double double_2 = double.NaN;
                if (curveTool_0.CurveParam.StartPoint.IsConnected(lineTool_0.LineParam.EndPoint, CommonConstants.ArrangeTolerance, ref double_2))
                {
                    list_1.Add(new Class1296
                    {
                        Type = (Class1296.Enum14)1,
                        Double_0 = double_2
                    });
                }
                if (curveTool_0.CurveParam.StartPoint.IsConnected(lineTool_0.LineParam.StartPoint, CommonConstants.ArrangeTolerance, ref double_2))
                {
                    list_1.Add(new Class1296
                    {
                        Type = 0,
                        Double_0 = double_2
                    });
                }
                if (curveTool_0.CurveParam.EndPoint.IsConnected(lineTool_0.LineParam.EndPoint, CommonConstants.ArrangeTolerance, ref double_2))
                {
                    list_1.Add(new Class1296
                    {
                        Type = (Class1296.Enum14)3,
                        Double_0 = double_2
                    });
                }
                if (curveTool_0.CurveParam.EndPoint.IsConnected(lineTool_0.LineParam.StartPoint, CommonConstants.ArrangeTolerance, ref double_2))
                {
                    list_1.Add(new Class1296
                    {
                        Type = (Class1296.Enum14)2,
                        Double_0 = double_2
                    });
                }
                if (list_1.Count == 0)
                {
                    return;
                }
                Class1296? class2 = list_1.FirstOrDefault(class1296_0 => class1296_0.Double_0 == list_1.Min(class3 => class3.Double_0));
                if (class2 == null)
                {
                    return;
                }
                switch (class2.Type)
                {
                    case 0:
                        curveTool_0.CurveParam.ChangeParameterOrder();
                        break;
                    case (Class1296.Enum14)1:
                        lineTool_0.LineParam.ChangeParameterOrder();
                        curveTool_0.CurveParam.ChangeParameterOrder();
                        break;
                    case (Class1296.Enum14)2:
                        if (!curveTool_0.CurveParam.StartPoint.IsConnected(lineTool_0.LineParam.EndPoint, CommonConstants.ArrangeTolerance, ref double_2))
                        {
                            CurveParameter curveParam2 = curveTool_0.CurveParam;
                            if (ArcHelper.IsPointInCurve(curveParam2.CenterPoint, curveParam2.Radius, curveParam2.StartAngle, curveParam2.EndAngle, lineTool_0.LineParam.EndPoint, CommonConstants.ArrangeTolerance, curveParam2.Direction))
                            {
                                lineTool_0.LineParam.ChangeParameterOrder();
                            }
                        }
                        break;
                    case (Class1296.Enum14)3:
                        lineTool_0.LineParam.ChangeParameterOrder();
                        break;
                    default:
                        break;
                }
            }
        }

        private static void Smethod27(CurveTool curveTool_0, CurveTool curveTool_1)
        {
            if (curveTool_0.CurveParam.StartPoint.IsConnected(curveTool_1.CurveParam.EndPoint))
            {
                curveTool_0.CurveParam.ChangeParameterOrder();
                curveTool_1.CurveParam.ChangeParameterOrder();
            }
            else if (curveTool_0.CurveParam.StartPoint.IsConnected(curveTool_1.CurveParam.StartPoint))
            {
                curveTool_0.CurveParam.ChangeParameterOrder();
            }
            else if (curveTool_0.CurveParam.EndPoint.IsConnected(curveTool_1.CurveParam.EndPoint))
            {
                curveTool_1.CurveParam.ChangeParameterOrder();
            }
            else
            {
                if (curveTool_0.CurveParam.EndPoint.IsConnected(curveTool_1.CurveParam.StartPoint))
                {
                    return;
                }
                List<Class1296> list_0 = [];
                double double_ = double.NaN;
                if (curveTool_0.CurveParam.StartPoint.IsConnected(curveTool_1.CurveParam.EndPoint, CommonConstants.ArrangeTolerance, ref double_))
                {
                    list_0.Add(new Class1296
                    {
                        Type = (Class1296.Enum14)1,
                        Double_0 = double_
                    });
                }
                if (curveTool_0.CurveParam.StartPoint.IsConnected(curveTool_1.CurveParam.StartPoint, CommonConstants.ArrangeTolerance, ref double_))
                {
                    list_0.Add(new Class1296
                    {
                        Type = 0,
                        Double_0 = double_
                    });
                }
                if (curveTool_0.CurveParam.EndPoint.IsConnected(curveTool_1.CurveParam.EndPoint, CommonConstants.ArrangeTolerance, ref double_))
                {
                    list_0.Add(new Class1296
                    {
                        Type = (Class1296.Enum14)3,
                        Double_0 = double_
                    });
                }
                if (curveTool_0.CurveParam.EndPoint.IsConnected(curveTool_1.CurveParam.StartPoint, CommonConstants.ArrangeTolerance, ref double_))
                {
                    list_0.Add(new Class1296
                    {
                        Type = (Class1296.Enum14)2,
                        Double_0 = double_
                    });
                }
                if (list_0.Count == 0)
                {
                    return;
                }
                Class1296? @class = list_0.FirstOrDefault(class1296_0 => class1296_0.Double_0 == list_0.Min(class2 => class2.Double_0));
                if (@class != null)
                {
                    switch (@class.Type)
                    {
                        case 0:
                            curveTool_0.CurveParam.ChangeParameterOrder();
                            break;
                        case (Class1296.Enum14)1:
                            curveTool_0.CurveParam.ChangeParameterOrder();
                            curveTool_1.CurveParam.ChangeParameterOrder();
                            break;
                        case (Class1296.Enum14)3:
                            curveTool_1.CurveParam.ChangeParameterOrder();
                            break;
                        case (Class1296.Enum14)2:
                            break;
                        default:
                            break;
                    }
                }
            }
        }

        private static CAMShapeTool? Smethod28(List<CloseShapeTool> list_0, IEnumerable<CloseShapeTool> ienumerable_0, IEnumerable<CloseShapeTool> ienumerable_1)
        {
            CAMShapeTool? result = null;
            if (list_0 != null && list_0.Count > 0)
            {
                try
                {
                    CAMShapeTool cAMShapeTool = new(list_0, ienumerable_0, ienumerable_1);
                    if (cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer != null)
                    {
                        return cAMShapeTool;
                    }
                }
                catch
                {
                }
                return result;
            }
            return result;
        }

    }
}
