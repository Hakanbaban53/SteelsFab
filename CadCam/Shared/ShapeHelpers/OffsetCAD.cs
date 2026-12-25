using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Canvases;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using MessageBoxButtons = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.Shared.ShapeHelpers
{
    internal static class OffsetCAD
    {
        /// <summary>Which ends of two consecutive shapes meet.</summary>
        private enum Ends
        {
            StartStart,
            StartEnd,
            EndStart,
            EndEnd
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
            CAMShapeTool cAMShapeTool = OffsetShapeCopy(camshapeTool0, offsetShape0.OffsetBy, offsetShape0.OffsetInside, out bool bool_);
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

        private static CAMShapeTool OffsetShapeCopy(CAMShapeTool camshapeTool_0, double double_0, bool bool_0, out bool bool_1)
        {
            if (double_0 == 0.0)
            {
                bool_1 = true;
                return camshapeTool_0;
            }
            CloseShapeTool closeShapeTool_ = (CloseShapeTool)camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer().Clone();
            CAMShapeTool? cAMShapeTool = BuildOffsetShape(camshapeTool_0, double_0, bool_0, closeShapeTool_);
            if (cAMShapeTool == null)
            {
                bool_1 = false;
                return camshapeTool_0;
            }
            cAMShapeTool.Data = camshapeTool_0.Data;
            bool_1 = true;
            return cAMShapeTool;
        }

        private static CAMShapeTool? BuildOffsetShape(CAMShapeTool camshapeTool_0, double double_0, bool bool_0, CloseShapeTool closeShapeTool_0)
        {
            CloseShapeTool? closeShapeTool = OffsetContourOrKeep(double_0, bool_0, closeShapeTool_0);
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
                CloseShapeTool? offsetContour = OffsetContourOrKeep(double_0, bool_1, closeShapeTool_1);
                if (offsetContour != null)
                {
                    CAMShapeTool cAMShapeTool = new(offsetContour.CloseShapeParam.DrawingObjects);
                    if (cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer != null)
                    {
                        list.Add(offsetContour);
                    }
                }
            }
            CAMShapeTool cAMShapeTool2 = CAMShapeTool.New(camshapeTool_0.Id, closeShapeTool, list, camshapeTool_0.CAMShapeParam.MarkingShapes, camshapeTool_0.CAMShapeParam.OpenShapes);
            cAMShapeTool2.Id = camshapeTool_0.Id;
            cAMShapeTool2.UniqueID = camshapeTool_0.UniqueID;
            CAMShapeTool cAMShapeTool3 = (CAMShapeTool)cAMShapeTool2.Clone();
            List<CloseShapeTool> list2 = [cAMShapeTool3.CAMShapeParam.RequireClosedShapeOuterLayer(), .. cAMShapeTool3.CAMShapeParam.ClosedShapeInnerObjects];
            CAMShapeTool? cAMShapeTool4 = TryCreateShapeTool(list2, cAMShapeTool3.CAMShapeParam.MarkingShapes, cAMShapeTool3.CAMShapeParam.OpenShapes);
            return cAMShapeTool4 != null ? cAMShapeTool2 : null;
        }

        private static CloseShapeTool? OffsetContourOrKeep(double double_0, bool bool_0, CloseShapeTool closeShapeTool_0)
        {
            if (!TryOffsetContour(double_0, bool_0, closeShapeTool_0))
            {
                CAMShapeTool? cAMShapeTool = CAMShapeTool.CreateCAMShape(closeShapeTool_0);
                if (cAMShapeTool == null)
                {
                    return null;
                }
            }
            return closeShapeTool_0;
        }

        private static bool TryOffsetContour(double double_0, bool bool_0, CloseShapeTool closeShapeTool_0)
        {
            OffsetShape offsetShape = new()
            {
                OffsetBy = double_0,
                OffsetInside = bool_0
            };
            OffsetShape offsetShape_ = offsetShape;
            CloseShapeTool? closeShapeTool_1 = (CloseShapeTool)closeShapeTool_0.Clone();
            OffsetContour(ref closeShapeTool_1, offsetShape_);
            if (closeShapeTool_1 != null)
            {
                List<IDrawObject> drawingObjects = closeShapeTool_1.CloseShapeParam.DrawingObjects;
                for (int i = 0; i < drawingObjects.Count; i++)
                {
                    IDrawObject drawObject = drawingObjects[i];
                    if (drawObject.ObjectType == CommonEnums.EShape.Curve)
                    {
                        CurveParameter curveParameter = (CurveParameter)drawObject.ShapeParam;
                        if (curveParameter.Direction == CommonEnums.EArc3PDirection.kCW)
                        {
                            curveParameter.ChangeParameterOrder();
                        }
                        drawingObjects[i] = ShapeFactory.CreateShape(CommonEnums.EShape.Arc, new ArcParameter(curveParameter.CenterPoint, curveParameter.Radius, curveParameter.StartAngle, curveParameter.EndAngle));
                    }
                }
                closeShapeTool_0.CloseShapeParam.DrawingObjects.Clear();
                closeShapeTool_0.CloseShapeParam.DrawingObjects.AddRange(drawingObjects);
                return true;
            }
            return false;
        }

        private static void OffsetContour(ref CloseShapeTool? closeShapeTool_0, OffsetShape offsetShape_0)
        {
            if (closeShapeTool_0 == null)
            {
                return;
            }

            double offsetBy = offsetShape_0.OffsetBy;
            bool offsetInside = offsetShape_0.OffsetInside;
            _ = closeShapeTool_0.BoundingBox;
            if (closeShapeTool_0.CloseShapeParam.DrawingObjects.Count == 1 && closeShapeTool_0.CloseShapeParam.DrawingObjects[0].IsCloseShape && closeShapeTool_0.CloseShapeParam.DrawingObjects[0].ObjectType != CommonEnums.EShape.Rectangle && closeShapeTool_0.CloseShapeParam.DrawingObjects[0].ObjectType != CommonEnums.EShape.Polygon && closeShapeTool_0.CloseShapeParam.DrawingObjects[0].ObjectType != CommonEnums.EShape.PolyLine)
            {
                IDrawObject? drawObject = closeShapeTool_0.CloseShapeParam.DrawingObjects[0].Offset(offsetBy, offsetInside, closeShapeTool_0);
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
                if (drawObject.ObjectType == CommonEnums.EShape.Arc)
                {
                    ArcTool arcTool = (ArcTool)drawObject;
                    if (ArcHelper.GetArcLenght(arcTool.ArcParam) < 0.01)
                    {
                        list_.RemoveAt(i);
                        i--;
                    }
                    else
                    {
                        drawObject = ShapeFactory.CreateShape(CommonEnums.EShape.Curve, new CurveParameter(arcTool.ArcParam.CenterPoint, arcTool.ArcParam.Radius, arcTool.ArcParam.StartPoint, arcTool.ArcParam.EndPoint, arcTool.ArcParam.Direction));
                        list_[i] = drawObject;
                    }
                }
            }
            AlignDirections(ref list_);
            IEnumerable<UnitPoint> enumerable = GetOutlinePoints(list_);
            IEnumerable<UnitPoint> ienumerable_ = enumerable.First().IsEqual(enumerable.Last()) ? enumerable.Take(enumerable.Count() - 1) : enumerable;
            CommonEnums.EArc3PDirection eArc3PDirection = GetArcDirection(ienumerable_);
            if (offsetShape_0.OffsetInside)
            {
                if (eArc3PDirection == CommonEnums.EArc3PDirection.kCW)
                {
                    eArc3PDirection = CommonEnums.EArc3PDirection.kCCW;
                    ReverseContour(ref list_);
                }
            }
            else if (eArc3PDirection == CommonEnums.EArc3PDirection.kCCW)
            {
                eArc3PDirection = CommonEnums.EArc3PDirection.kCW;
                ReverseContour(ref list_);
            }
            List<IDrawObject> list = [];
            for (int j = 0; j < list_.Count; j++)
            {
                list.Add(list_[j].Clone());
            }
            closeShapeTool_0 = CloseShapeTool.CreateCloseShapeFromShapes([.. list_])
                ?? throw new InvalidOperationException("The offset contour must contain drawing objects.");
            for (int k = 0; k < list_.Count; k++)
            {
                switch (list_[k].ObjectType)
                {
                    case CommonEnums.EShape.Curve:
                        {
                            CurveParameter curveParameter_ = (CurveParameter)list_[k].ShapeParam;
                            curveParameter_ = OffsetHelper.OffsetCurve(curveParameter_, offsetShape_0.OffsetBy, offsetShape_0.OffsetInside, eArc3PDirection);
                            if (curveParameter_.Radius > 0.0)
                            {
                                list_[k].ShapeParam = curveParameter_;
                                break;
                            }
                            LineTool lineTool = (LineTool)(list_[k] = ArcHelper.GetTangentLineAtBisectorAngle((CurveTool)list[k]));
                            list[k] = lineTool.Clone();
                            k--;
                            break;
                        }
                    case CommonEnums.EShape.Ellipse:
                        {
                            EllipseTool ellipseTool = (EllipseTool)list_[k];
                            IDrawObject? drawObject2 = ellipseTool.Offset(offsetShape_0.OffsetBy, offsetShape_0.OffsetInside, closeShapeTool_0);
                            if (drawObject2 is EllipseTool ellipseTool2)
                            {
                                ellipseTool.EllipseParam.XRadius = ellipseTool2.EllipseParam.XRadius;
                                ellipseTool.EllipseParam.YRadius = ellipseTool2.EllipseParam.YRadius;
                            }
                            break;
                        }
                    case CommonEnums.EShape.Line:
                        list_[k].ShapeParam = OffsetHelper.OffsetLine((LineParameter)list_[k].ShapeParam, offsetShape_0.OffsetBy, offsetShape_0.OffsetInside, closeShapeTool_0);
                        break;
                    case CommonEnums.EShape.Circle or CommonEnums.EShape.Arc or CommonEnums.EShape.Rectangle or
                        CommonEnums.EShape.PolyLine or CommonEnums.EShape.Polygon or CommonEnums.EShape.Text or
                        CommonEnums.EShape.ClosedShape or CommonEnums.EShape.LeadInLeadOut or
                        CommonEnums.EShape.CAMShape or CommonEnums.EShape.CuttingTool or CommonEnums.EShape.Arc2 or
                        CommonEnums.EShape.Arc3 or CommonEnums.EShape.BezierCurve or
                        CommonEnums.EShape.PolyBezierCurve or CommonEnums.EShape.Remnant or
                        CommonEnums.EShape.Dimension or CommonEnums.EShape.Insert or CommonEnums.EShape.Spline or
                        CommonEnums.EShape.MText or CommonEnums.EShape.RectangleUsingHeightWidth or
                        CommonEnums.EShape.RectangleUsingStartPointEndPoint or
                        CommonEnums.EShape.LineUsingInputDialog or CommonEnums.EShape.CircleUsingInputDialog or
                        CommonEnums.EShape.PolygonUsingInputDialog or CommonEnums.EShape.EllipseUsingInputDialog or
                        CommonEnums.EShape.ErrorTool or CommonEnums.EShape.Point or CommonEnums.EShape.Oval or
                        CommonEnums.EShape.RadiusSlot or CommonEnums.EShape.CommonCutGuide or
                        CommonEnums.EShape.CommonCutLeadGuide or CommonEnums.EShape.CommonCutLeadDirectionGuide or
                        CommonEnums.EShape.JoinTool or CommonEnums.EShape.Square or
                        CommonEnums.EShape.EquilateralTriangle or CommonEnums.EShape.Triangle or
                        CommonEnums.EShape.IrregularShape or CommonEnums.EShape.Image or
                        CommonEnums.EShape.TextMark:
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
                if (drawObject3.ObjectType == CommonEnums.EShape.Line && drawObject4.ObjectType == CommonEnums.EShape.Line)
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
                    if (drawObject6.ObjectType == CommonEnums.EShape.Line && drawObject7.ObjectType == CommonEnums.EShape.Line)
                    {
                        LineTool lineTool_ = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, drawObject6.ShapeParam);
                        LineTool lineTool_2 = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, drawObject7.ShapeParam);
                        LineParameter lineParameter = (LineParameter)list[num].ShapeParam;
                        list2 = JoinLineToLine(lineTool_, lineTool_2, offsetShape_0.OffsetBy, offsetShape_0.OffsetInside, lineParameter.EndPoint, eArc3PDirection);
                    }
                    else if (drawObject6.ObjectType == CommonEnums.EShape.Line && drawObject7.ObjectType == CommonEnums.EShape.Curve)
                    {
                        LineTool lineTool_3 = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, drawObject6.ShapeParam);
                        CurveTool curveTool_ = (CurveTool)ShapeFactory.CreateShape(CommonEnums.EShape.Curve, drawObject7.ShapeParam);
                        LineParameter lineParameter2 = (LineParameter)list[num].ShapeParam;
                        list2 = JoinLineToCurve(lineTool_3, curveTool_, offsetShape_0.OffsetBy, offsetShape_0.OffsetInside, lineParameter2.EndPoint, eArc3PDirection);
                    }
                    else if (drawObject6.ObjectType == CommonEnums.EShape.Curve && drawObject7.ObjectType == CommonEnums.EShape.Line)
                    {
                        CurveTool curveTool_2 = (CurveTool)ShapeFactory.CreateShape(CommonEnums.EShape.Curve, drawObject6.ShapeParam);
                        LineTool lineTool_4 = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, drawObject7.ShapeParam);
                        CurveParameter curveParameter = (CurveParameter)list[num].ShapeParam;
                        list2 = JoinCurveToLine(drawObject5 as CurveTool ?? curveTool_2, lineTool_4, offsetShape_0.OffsetBy, offsetShape_0.OffsetInside, curveParameter.EndPoint, eArc3PDirection);
                    }
                    else if (drawObject6.ObjectType == CommonEnums.EShape.Curve && drawObject7.ObjectType == CommonEnums.EShape.Curve)
                    {
                        CurveTool curveTool_3 = (CurveTool)ShapeFactory.CreateShape(CommonEnums.EShape.Curve, drawObject6.ShapeParam);
                        CurveTool curveTool_4 = (CurveTool)ShapeFactory.CreateShape(CommonEnums.EShape.Curve, drawObject7.ShapeParam);
                        CurveParameter curveParameter2 = (CurveParameter)list[num].ShapeParam;
                        list2 = JoinCurveToCurve(curveTool_3, curveTool_4, offsetShape_0.OffsetBy, offsetShape_0.OffsetInside, curveParameter2.EndPoint, eArc3PDirection);
                    }
                    else if (drawObject6.ObjectType == CommonEnums.EShape.Circle && drawObject7.ObjectType == CommonEnums.EShape.Circle)
                    {
                        list2 ??= [];
                        list2.Add(drawObject6);
                        list2.Add(drawObject7);
                    }
                    if (list2 == null || list2.Count <= 0)
                    {
                        break;
                    }
                    if (num > 0 && drawObject5 != null)
                    {
                        UnitPoint[] points = list2[0].ShapeParam.Points;
                        if (drawObject6.ObjectType == CommonEnums.EShape.Curve && ((CurveParameter)drawObject6.ShapeParam).Direction == CommonEnums.EArc3PDirection.kCW)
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
                        if (drawObject8.ObjectType == CommonEnums.EShape.Curve && ((CurveParameter)drawObject8.ShapeParam).Direction == CommonEnums.EArc3PDirection.kCW)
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
                ShapeOffsetHelper.ResolveLoops(list_2);
                for (int m = 0; m < list_2.Count; m++)
                {
                    IDrawObject drawObject9 = list_2[m];
                    if (drawObject9.ObjectType == CommonEnums.EShape.Curve)
                    {
                        CurveParameter curveParameter3 = (CurveParameter)drawObject9.ShapeParam;
                        if (curveParameter3.Direction == CommonEnums.EArc3PDirection.kCW)
                        {
                            curveParameter3.ChangeParameterOrder();
                        }
                        list_2[m] = ShapeFactory.CreateShape(CommonEnums.EShape.Arc, new ArcParameter(curveParameter3.CenterPoint, curveParameter3.Radius, curveParameter3.StartAngle, curveParameter3.EndAngle));
                    }
                }
                return list_2;
            }
            return null;
        }

        private static List<IDrawObject> JoinLineToLine(LineTool lineTool_0, LineTool lineTool_1, double double_0, bool bool_0, UnitPoint unitPoint_0, CommonEnums.EArc3PDirection eArc3PDirection_0)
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
                UnitPoint p = GetCornerPoint(lineTool_0, lineTool_1, double_0, bool_0, unitPoint_0, eArc3PDirection_0);
                Bridge(list, lineTool_0, lineTool_1, new CurveParameter(lineTool_0.LineParam.EndPoint, p, lineTool_1.LineParam.StartPoint), new LineParameter(lineTool_0.LineParam.EndPoint, lineTool_1.LineParam.StartPoint));
            }
            return list;
        }

        private static List<IDrawObject> JoinLineToCurve(LineTool lineTool_0, CurveTool curveTool_0, double double_0, bool bool_0, UnitPoint unitPoint_0, CommonEnums.EArc3PDirection eArc3PDirection_0)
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
                LineTool lineTool = GetEndTangentLine(curveTool_0, bool_0: true);
                UnitPoint p = GetCornerPoint(lineTool_0, lineTool, double_0, bool_0, unitPoint_0, eArc3PDirection_0);
                Bridge(list, lineTool_0, curveTool_0, new CurveParameter(lineTool_0.LineParam.EndPoint, p, curveTool_0.CurveParam.StartPoint), new LineParameter(lineTool_0.LineParam.EndPoint, lineTool.LineParam.StartPoint));
            }
            else
            {
                UnitPoint unitPoint = new(double_1, double_2);
                UnitPoint unitPoint_1 = new(double_3, double_4);
                if (num == 2)
                {
                    unitPoint = ChooseLineIntersection(lineTool_0, unitPoint, unitPoint_1, bool_0: true);
                }
                bool flag = LineHelper.IsPointInLine(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint, unitPoint, CommonConstants.PointTolerance);
                bool flag2 = ArcHelper.IsPointOnCurve(curveTool_0.CurveParam, unitPoint, CommonConstants.PointTolerance);
                if (flag && !flag2)
                {
                    IDrawObject item3 = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(lineTool_0.LineParam.EndPoint, curveTool_0.CurveParam.StartPoint));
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

        private static List<IDrawObject> JoinCurveToLine(CurveTool curveTool_0, LineTool lineTool_0, double double_0, bool bool_0, UnitPoint unitPoint_0, CommonEnums.EArc3PDirection eArc3PDirection_0)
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
                LineTool lineTool = GetEndTangentLine(curveTool_0, bool_0: false);
                UnitPoint p = GetCornerPoint(lineTool, lineTool_0, double_0, bool_0, unitPoint_0, eArc3PDirection_0);
                Bridge(list, curveTool_0, lineTool_0, new CurveParameter(curveTool_0.CurveParam.EndPoint, p, lineTool_0.LineParam.StartPoint), new LineParameter(lineTool.LineParam.EndPoint, lineTool_0.LineParam.StartPoint));
            }
            else
            {
                UnitPoint unitPoint = new(double_1, double_2);
                UnitPoint unitPoint_1 = new(double_3, double_4);
                if (num == 2)
                {
                    unitPoint = ChooseLineIntersection(lineTool_0, unitPoint, unitPoint_1, bool_0: false);
                }
                lineTool_0.LineParam.StartPoint = unitPoint;
                curveTool_0.CurveParam.EndPoint = unitPoint;
                list.Add(curveTool_0);
                list.Add(lineTool_0);
            }
            return list;
        }

        private static List<IDrawObject> JoinCurveToCurve(CurveTool curveTool_0, CurveTool curveTool_1, double double_0, bool bool_0, UnitPoint unitPoint_0, CommonEnums.EArc3PDirection eArc3PDirection_0)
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
                LineTool lineTool = GetEndTangentLine(curveTool_0, bool_0: false);
                LineTool lineTool2 = GetEndTangentLine(curveTool_1, bool_0: true);
                UnitPoint p = GetCornerPoint(lineTool, lineTool2, double_0, bool_0, unitPoint_0, eArc3PDirection_0);
                Bridge(list, curveTool_0, curveTool_1, new CurveParameter(curveTool_0.CurveParam.EndPoint, p, curveTool_1.CurveParam.StartPoint), new LineParameter(lineTool.LineParam.EndPoint, lineTool2.LineParam.StartPoint));
            }
            else
            {
                UnitPoint unitPoint_1 = new(double_1, double_2);
                UnitPoint unitPoint_2 = new(double_3, double_4);
                unitPoint_1 = ChooseCurveIntersection(curveTool_0, curveTool_1, unitPoint_1, unitPoint_2);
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
                    LineTool lineTool3 = GetEndTangentLine(curveTool_0, bool_0: false);
                    LineTool lineTool4 = GetEndTangentLine(curveTool_1, bool_0: true);
                    IDrawObject item3 = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(lineTool3.LineParam.EndPoint, lineTool4.LineParam.StartPoint));
                    list.Add(curveTool_0);
                    list.Add(item3);
                    list.Add(curveTool_1);
                }
                else
                {
                    IDrawObject item4 = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(curveTool_0.CurveParam.EndPoint, curveTool_1.CurveParam.StartPoint));
                    list.Add(curveTool_0);
                    list.Add(item4);
                    list.Add(curveTool_1);
                }
            }
            return list;
        }

        /// <summary>Joins two segments that do not meet with an arc, or with a line when the points give no arc.</summary>
        private static void Bridge(List<IDrawObject> joined, IDrawObject first, IDrawObject second, CurveParameter arc, LineParameter line)
        {
            joined.Add(first);
            joined.Add(arc.CenterPoint.IsNaN
                ? ShapeFactory.CreateShape(CommonEnums.EShape.Line, line)
                : ShapeFactory.CreateShape(CommonEnums.EShape.Curve, arc));
            joined.Add(second);
        }

        private static UnitPoint ChooseCurveIntersection(CurveTool curveTool_0, CurveTool curveTool_1, UnitPoint unitPoint_0, UnitPoint unitPoint_1)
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

        private static UnitPoint GetCornerPoint(LineTool lineTool_0, LineTool lineTool_1, double double_0, bool bool_0, UnitPoint unitPoint_0, CommonEnums.EArc3PDirection eArc3PDirection_0)
        {
            bool flag = false;
            double num;
            double num2;
            if (eArc3PDirection_0 == CommonEnums.EArc3PDirection.kCW && !bool_0)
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

        private static LineTool GetEndTangentLine(CurveTool curveTool_0, bool bool_0)
        {
            UnitPoint[] polylinePoints = curveTool_0.GetPolylinePoints(isAllPoints: false);
            List<UnitPoint> list = bool_0 ? [.. polylinePoints.Take(2)] : [.. polylinePoints.Skip(polylinePoints.Length - 2)];
            return (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(list[0], list[1]));
        }

        private static UnitPoint ChooseLineIntersection(LineTool lineTool_0, UnitPoint unitPoint_0, UnitPoint unitPoint_1, bool bool_0)
        {
            UnitPoint anchor = bool_0 ? lineTool_0.LineParam.EndPoint : lineTool_0.LineParam.StartPoint;
            return PointHelper.Distance(anchor, unitPoint_0) > PointHelper.Distance(anchor, unitPoint_1) ? unitPoint_1 : unitPoint_0;
        }

        private static CommonEnums.EArc3PDirection GetArcDirection(IEnumerable<UnitPoint> ienumerable_0)
        {
            CommonEnums.ERotationDirection direction = HitUtil.GetDirection([.. ienumerable_0]);
            return direction != CommonEnums.ERotationDirection.CW ? CommonEnums.EArc3PDirection.kCCW : CommonEnums.EArc3PDirection.kCW;
        }

        private static List<UnitPoint> GetOutlinePoints(List<IDrawObject> list_0)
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

        private static void ReverseContour(ref List<IDrawObject> list_0)
        {
            list_0.Reverse();
            for (int i = 0; i < list_0.Count; i++)
            {
                list_0[i].ShapeParam.ChangeParameterOrder();
            }
        }

        private static void AlignDirections(ref List<IDrawObject> list_0)
        {
            for (int i = 0; i < list_0.Count - 1; i++)
            {
                IDrawObject drawObject = list_0[i];
                IDrawObject drawObject2 = list_0[i + 1];
                if (drawObject.ObjectType == CommonEnums.EShape.Circle || drawObject2.ObjectType == CommonEnums.EShape.Circle)
                {
                    continue;
                }
                if (drawObject.ObjectType == CommonEnums.EShape.Line)
                {
                    if (drawObject2.ObjectType == CommonEnums.EShape.Line)
                    {
                        AlignLines((LineTool)drawObject, (LineTool)drawObject2);
                    }
                    else if (drawObject2.ObjectType == CommonEnums.EShape.Curve)
                    {
                        AlignLineAndCurve((LineTool)drawObject, (CurveTool)drawObject2);
                    }
                }
                else if (drawObject.ObjectType == CommonEnums.EShape.Curve)
                {
                    if (drawObject2.ObjectType == CommonEnums.EShape.Line)
                    {
                        AlignCurveAndLine((CurveTool)drawObject, (LineTool)drawObject2);
                    }
                    else if (drawObject2.ObjectType == CommonEnums.EShape.Curve)
                    {
                        AlignCurves((CurveTool)drawObject, (CurveTool)drawObject2);
                    }
                }
            }
        }

        private static Ends? FindNearestEnds(UnitPoint firstStart, UnitPoint firstEnd, UnitPoint secondStart, UnitPoint secondEnd)
        {
            Ends? nearest = null;
            double nearestDistance = double.MaxValue;
            // On equal distances the first pair wins.
            foreach ((Ends ends, UnitPoint first, UnitPoint second) in new[]
            {
                (Ends.StartEnd, firstStart, secondEnd),
                (Ends.StartStart, firstStart, secondStart),
                (Ends.EndEnd, firstEnd, secondEnd),
                (Ends.EndStart, firstEnd, secondStart)
            })
            {
                double distance = double.NaN;
                if (first.IsConnected(second, CommonConstants.ArrangeTolerance, ref distance) && distance < nearestDistance)
                {
                    nearest = ends;
                    nearestDistance = distance;
                }
            }
            return nearest;
        }

        private static void AlignLines(LineTool first, LineTool second)
        {
            LineParameter a = first.LineParam;
            LineParameter b = second.LineParam;
            Ends? ends = a.EndPoint.IsConnected(b.EndPoint) ? Ends.EndEnd
                : a.EndPoint.IsConnected(b.StartPoint) ? Ends.EndStart
                : a.StartPoint.IsConnected(b.StartPoint) ? Ends.StartStart
                : a.StartPoint.IsConnected(b.EndPoint) ? Ends.StartEnd
                : FindNearestEnds(a.StartPoint, a.EndPoint, b.StartPoint, b.EndPoint);
            if (ends is Ends.StartStart or Ends.StartEnd)
            {
                a.ChangeParameterOrder();
            }
            if (ends is Ends.EndEnd or Ends.StartEnd)
            {
                b.ChangeParameterOrder();
            }
        }

        private static void AlignLineAndCurve(LineTool lineTool, CurveTool curveTool)
        {
            LineParameter line = lineTool.LineParam;
            CurveParameter curve = curveTool.CurveParam;
            Ends? ends = line.EndPoint.IsConnected(curve.StartPoint) ? Ends.EndStart
                : line.StartPoint.IsConnected(curve.EndPoint) ? Ends.StartEnd
                : line.StartPoint.IsConnected(curve.StartPoint) ? Ends.StartStart
                : line.EndPoint.IsConnected(curve.EndPoint) ? Ends.EndEnd
                : null;
            if (ends == null)
            {
                ends = FindNearestEnds(line.StartPoint, line.EndPoint, curve.StartPoint, curve.EndPoint);
                // Only nearly touching at the start: keep the line if its end is on the arc.
                if (ends == Ends.StartStart && ArcHelper.IsPointInCurve(curve.CenterPoint, curve.Radius, curve.StartAngle, curve.EndAngle, line.EndPoint, CommonConstants.ArrangeTolerance, curve.Direction))
                {
                    return;
                }
            }
            if (ends is Ends.StartStart or Ends.StartEnd)
            {
                line.ChangeParameterOrder();
            }
            if (ends is Ends.EndEnd or Ends.StartEnd)
            {
                curve.ChangeParameterOrder();
            }
        }

        private static void AlignCurveAndLine(CurveTool curveTool, LineTool lineTool)
        {
            CurveParameter curve = curveTool.CurveParam;
            LineParameter line = lineTool.LineParam;
            Ends? ends = curve.StartPoint.IsConnected(line.EndPoint) ? Ends.StartEnd
                : curve.StartPoint.IsConnected(line.StartPoint) ? Ends.StartStart
                : curve.EndPoint.IsConnected(line.EndPoint) ? Ends.EndEnd
                : curve.EndPoint.IsConnected(line.StartPoint) ? Ends.EndStart
                : null;
            if (ends == null)
            {
                ends = FindNearestEnds(curve.StartPoint, curve.EndPoint, line.StartPoint, line.EndPoint);
                if (ends == Ends.EndStart)
                {
                    double distance = double.NaN;
                    if (!curve.StartPoint.IsConnected(line.EndPoint, CommonConstants.ArrangeTolerance, ref distance)
                        && ArcHelper.IsPointInCurve(curve.CenterPoint, curve.Radius, curve.StartAngle, curve.EndAngle, line.EndPoint, CommonConstants.ArrangeTolerance, curve.Direction))
                    {
                        line.ChangeParameterOrder();
                    }
                    return;
                }
            }
            if (ends is Ends.StartStart or Ends.StartEnd)
            {
                curve.ChangeParameterOrder();
            }
            if (ends is Ends.EndEnd or Ends.StartEnd)
            {
                line.ChangeParameterOrder();
            }
        }

        private static void AlignCurves(CurveTool first, CurveTool second)
        {
            CurveParameter a = first.CurveParam;
            CurveParameter b = second.CurveParam;
            Ends? ends = a.StartPoint.IsConnected(b.EndPoint) ? Ends.StartEnd
                : a.StartPoint.IsConnected(b.StartPoint) ? Ends.StartStart
                : a.EndPoint.IsConnected(b.EndPoint) ? Ends.EndEnd
                : a.EndPoint.IsConnected(b.StartPoint) ? Ends.EndStart
                : FindNearestEnds(a.StartPoint, a.EndPoint, b.StartPoint, b.EndPoint);
            if (ends is Ends.StartStart or Ends.StartEnd)
            {
                a.ChangeParameterOrder();
            }
            if (ends is Ends.EndEnd or Ends.StartEnd)
            {
                b.ChangeParameterOrder();
            }
        }

        private static CAMShapeTool? TryCreateShapeTool(List<CloseShapeTool> list_0, IEnumerable<CloseShapeTool> ienumerable_0, IEnumerable<CloseShapeTool> ienumerable_1)
        {
            if (list_0.Count == 0)
            {
                return null;
            }
            try
            {
                CAMShapeTool cAMShapeTool = new(list_0, ienumerable_0, ienumerable_1);
                return cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer != null ? cAMShapeTool : null;
            }
            catch (Exception caught) when (ErrorPolicy.IsRecoverable(caught))
            {
                return null;
            }
        }
    }
}
