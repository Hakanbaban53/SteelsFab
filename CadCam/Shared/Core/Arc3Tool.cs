using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using SteelsCAM.CadCam.Rendering;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CommonResources;
using SteelsCAM.DrawingGeometry;
using netDxf;
using netDxf.Entities;
using DXFLibrary;

namespace SteelsCAM.CadCam
{
    [Serializable]
    public partial class Arc3Tool : IDrawObject
    {
        public Arc3Parameter Arc3Param => (Arc3Parameter)ShapeParam;

        public override CommonEnums.eShape ObjectType => CommonEnums.eShape.Arc3;

        public override int MaxDrawingPoints => 4;

        public override bool IsCloseShape => false;

        public static Arc3Tool GetArc(Arc3Parameter arc3Parameter_0)
        {
            return new Arc3Tool(arc3Parameter_0);
        }

        private Arc3Tool(Arc3Parameter arc3Parameter_0)
        {
            ShapeParam = new Arc3Parameter(arc3Parameter_0);
        }

        private Arc3Tool(UnitPoint unitPoint_0, UnitPoint unitPoint_1, UnitPoint unitPoint_2)
        {
            ShapeParam = new Arc3Parameter(CommonEnums.eArc3Type.kArc3P132, unitPoint_0, unitPoint_1, unitPoint_2);
        }

        protected override IDrawObject CloneMembers()
        {
            return GetArc(Arc3Param);
        }

        public override CommonEnums.eDrawObjectMouseDown GetMouseDownDrawingStatus()
        {
            if (PointToDraw < 3)
            {
                return CommonEnums.eDrawObjectMouseDown.Continue;
            }
            return CommonEnums.eDrawObjectMouseDown.DoneRepeatNew;
        }

        public override void DrawShapeDx(CanvasRenderTarget target, ICanvas canvas, Avalonia.Media.IBrush lineBrush, Avalonia.Media.IDashStyle strokeStyle, float strokeWidth)
        {
            Arc3Parameter arc3Param = Arc3Param;
            if (!arc3Param.IsPointsInLine() && arc3Param.Radius > 0.0 && arc3Param.Radius < 100000000.0)
            {
                Display.Instance.DrawArcByDirection(target, lineBrush, strokeStyle, strokeWidth, arc3Param.P1, arc3Param.P3, (float)arc3Param.Radius, (float)arc3Param.SweepAngle, arc3Param.Direction);
            }
        }

        public override string GetInfoAsString()
        {
            return string.Format(CustomResourceManager.GetUIMessage("ARC") + ": " + CustomResourceManager.GetUIMessage("CENTER_POINT") + "={0} : {1} | " + CustomResourceManager.GetUIMessage("START_POINT") + "={2} : {3} | " + CustomResourceManager.GetUIMessage("END_POINT") + "={4} : {5} | " + CustomResourceManager.GetUIMessage("RADIUS") + "={6} | SA={7} | EA={8} ", Arc3Param.CenterPoint.X.RoundToThreePrecision().ToString(Thread.CurrentThread.CurrentUICulture), Arc3Param.CenterPoint.Y.RoundToThreePrecision().ToString(Thread.CurrentThread.CurrentUICulture), Arc3Param.P1.X.RoundToThreePrecision().ToString(Thread.CurrentThread.CurrentUICulture), Arc3Param.P1.Y.RoundToThreePrecision().ToString(Thread.CurrentThread.CurrentUICulture), Arc3Param.P3.X.RoundToThreePrecision().ToString(Thread.CurrentThread.CurrentUICulture), Arc3Param.P3.Y.RoundToThreePrecision().ToString(Thread.CurrentThread.CurrentUICulture), Arc3Param.Radius.RoundToThreePrecision().ToString(Thread.CurrentThread.CurrentUICulture), Arc3Param.StartAngle.RoundToThreePrecision().ToString(Thread.CurrentThread.CurrentUICulture), Arc3Param.EndAngle.RoundToThreePrecision().ToString(Thread.CurrentThread.CurrentUICulture));
        }

        public override RectangleF GetRectangle()
        {
            return ScreenUtils.GetRect(Arc3Param.CenterPoint, Arc3Param.Radius);
        }

        public override Envelope GetEnvelope()
        {
            return ScreenUtils.smethod_2(Arc3Param.Direction, Arc3Param.P1, Arc3Param.P3, Arc3Param.StartAngle, Arc3Param.EndAngle, Arc3Param.CenterPoint, Arc3Param.Radius);
        }

        public override bool GetPointInShape(ICanvas canvas, UnitPoint point)
        {
            return ArcHelper.IsPointInCurve(Arc3Param.CenterPoint, Arc3Param.Radius, Arc3Param.StartAngle, Arc3Param.EndAngle, point, canvas.CoOrdinateSys.GetHitWidth(), Arc3Param.Direction);
        }

        public override int IsHitPoint(ICanvas canvas, UnitPoint PointToCheck)
        {
            PointToEdit = -1;
            if (CircleHelper.PointInPoint(Arc3Param.P1, PointToCheck, canvas.CoOrdinateSys.GetHitWidth()))
            {
                PointToEdit = 0;
                return PointToEdit;
            }
            if (CircleHelper.PointInPoint(Arc3Param.P3, PointToCheck, canvas.CoOrdinateSys.GetHitWidth()))
            {
                PointToEdit = Arc3Param.IsArc2() ? 1 : 2;
                return PointToEdit;
            }
            if (PointToEdit == -1)
            {
                if (Arc3Param.IsArc2())
                {
                    if (ArcHelper.IsPointInCurve(Arc3Param.CenterPoint, Arc3Param.Radius, Arc3Param.StartAngle, Arc3Param.EndAngle, PointToCheck, canvas.CoOrdinateSys.GetHitWidth(), Arc3Param.Direction))
                    {
                        PointToEdit = 2;
                        return PointToEdit;
                    }
                }
                else if (CircleHelper.PointInPoint(Arc3Param.P2, PointToCheck, canvas.CoOrdinateSys.GetHitWidth()))
                {
                    PointToEdit = 1;
                    return PointToEdit;
                }
            }
            return PointToEdit;
        }

        public override UnitPoint GetCenterPoint()
        {
            return Arc3Param.CenterPoint;
        }

        public override void RotateShape(double degree, UnitPoint referencePoint)
        {
            UnitPoint[] array = new UnitPoint[ShapeParam.Points.Length];
            for (int i = 0; i < ShapeParam.Points.Length; i++)
            {
                ref UnitPoint reference = ref array[i];
                reference = PointHelper.GetRotatedPoint(ShapeParam.Points[i], referencePoint, degree);
            }
            ShapeParam.Points = array;
        }

        public override UnitPoint Minimum()
        {
            ArcParameter arcParameter = new(Arc3Param.CenterPoint, Arc3Param.Radius, Arc3Param.StartAngle, Arc3Param.EndAngle);
            double double_;
            if (arcParameter.IsAngleOnArc(180.0, CommonConstants.IntersectionTestTolerance))
            {
                double_ = arcParameter.CenterPoint.XWhole - arcParameter.Radius;
            }
            else
            {
                double_ = (arcParameter.StartPoint.XWhole < arcParameter.EndPoint.XWhole) ? arcParameter.StartPoint.XWhole : arcParameter.EndPoint.XWhole;
            }
            double double_2;
            if (arcParameter.IsAngleOnArc(270.0, CommonConstants.IntersectionTestTolerance))
            {
                double_2 = arcParameter.CenterPoint.YWhole - arcParameter.Radius;
            }
            else
            {
                double_2 = (arcParameter.StartPoint.YWhole < arcParameter.EndPoint.YWhole) ? arcParameter.StartPoint.YWhole : arcParameter.EndPoint.YWhole;
            }
            return new UnitPoint(double_, double_2);
        }

        public override UnitPoint Maximum()
        {
            ArcParameter arcParameter = new(Arc3Param.CenterPoint, Arc3Param.Radius, Arc3Param.StartAngle, Arc3Param.EndAngle);
            double double_;
            if (arcParameter.IsAngleOnArc(0.0, CommonConstants.IntersectionTestTolerance))
            {
                double_ = arcParameter.CenterPoint.XWhole + arcParameter.Radius;
            }
            else
            {
                double_ = (arcParameter.StartPoint.XWhole > arcParameter.EndPoint.XWhole) ? arcParameter.StartPoint.XWhole : arcParameter.EndPoint.XWhole;
            }
            double double_2;
            if (arcParameter.IsAngleOnArc(90.0, CommonConstants.IntersectionTestTolerance))
            {
                double_2 = arcParameter.CenterPoint.YWhole + arcParameter.Radius;
            }
            else
            {
                double_2 = (arcParameter.StartPoint.YWhole > arcParameter.EndPoint.YWhole) ? arcParameter.StartPoint.YWhole : arcParameter.EndPoint.YWhole;
            }
            return new UnitPoint(double_, double_2);
        }

        public override void ScaleShape(SizeF scaleSize, UnitPoint referencePoint)
        {
            UnitPoint[] array = new UnitPoint[ShapeParam.Points.Length];
            for (int i = 1; i <= ShapeParam.Points.Length; i++)
            {
                ref UnitPoint reference = ref array[i - 1];
                reference = PointHelper.GetScallingOffset(ShapeParam.Points[i - 1], scaleSize, referencePoint);
            }
            Arc3Param.Radius = PointHelper.Distance(array[0], array[1]);
            ShapeParam.Points = array;
        }

        public override UnitPoint[] GetPolylinePoints(bool isAllPoints)
        {
            double x = Arc3Param.CenterPoint.X;
            double y = Arc3Param.CenterPoint.Y;
            double radius = Arc3Param.Radius;
            double startAngle = Arc3Param.StartAngle;
            double endAngle = Arc3Param.EndAngle;
            List<UnitPoint> list = new();
            double num = Arc3Param.SweepAngle / 10.0;
            double num2 = endAngle - startAngle;
            if (isAllPoints)
            {
                num = (int)num2;
            }
            if (Arc3Param.SweepAngle < 10.0 && !isAllPoints)
            {
                num = Arc3Param.SweepAngle;
            }
            if (!double.IsFinite(num) || num <= 0.0)
            {
                num = 1.0;
            }
            num2 = (num2 == 0.0) ? 1.0 : num2;
            double num3 = num2 / num;
            double num4 = startAngle * (Math.PI / 180.0);
            UnitPoint item = new()
            {
                X = Math.Cos(num4) * radius + x,
                Y = Math.Sin(num4) * radius + y
            };
            list.Add(item);
            double num5 = startAngle;
            for (int i = 0; i < num; i++)
            {
                num5 += num3;
                if (num5 >= endAngle)
                {
                    break;
                }
                double num6 = num5 * (Math.PI / 180.0);
                UnitPoint item2 = new()
                {
                    X = Math.Cos(num6) * radius + x,
                    Y = Math.Sin(num6) * radius + y
                };
                list.Add(item2);
            }
            num4 = endAngle * (Math.PI / 180.0);
            item = new UnitPoint
            {
                X = Math.Cos(num4) * radius + x,
                Y = Math.Sin(num4) * radius + y
            };
            list.Add(item);
            if (num <= 1.0)
            {
                if (Arc3Param.Direction == CommonEnums.eArc3PDirection.kCW)
                {
                    list.Reverse();
                }
                return list.ToArray();
            }
            UnitPoint unitPoint_ = LineHelper.LineMidpoint(list[0], list[1]);
            double num7 = Math.Abs(PointHelper.Distance(unitPoint_, Arc3Param.CenterPoint));
            double num8 = Arc3Param.Radius * Arc3Param.Radius / num7 - Arc3Param.Radius;
            _ = num8 / Arc3Param.Radius;
            List<UnitPoint> list2 = new();
            int num9 = list.Count - 1;
            for (int j = 1; j < num9; j++)
            {
                _ = list[j].XWhole;
                _ = Arc3Param.CenterPoint.XWhole;
                _ = list[j].YWhole;
                _ = Arc3Param.CenterPoint.YWhole;
                list2.Add(new UnitPoint(list[j].XWhole, list[j].YWhole));
            }
            list2.Insert(0, list.First());
            list2.Add(list.Last());
            if (Arc3Param.Direction == CommonEnums.eArc3PDirection.kCW)
            {
                list2.Reverse();
            }
            return list2.ToArray();
        }

        public override UnitPoint[] GetPolyLinePointsForDirection()
        {
            double x = Arc3Param.CenterPoint.X;
            double y = Arc3Param.CenterPoint.Y;
            double radius = Arc3Param.Radius;
            double startAngle = Arc3Param.StartAngle;
            double endAngle = Arc3Param.EndAngle;
            List<UnitPoint> list = new();
            int num = 2;
            double num2 = endAngle - startAngle;
            num2 = (num2 == 0.0) ? 1.0 : num2;
            double num3 = num2 / num;
            double num4 = startAngle * (Math.PI / 180.0);
            UnitPoint item = new()
            {
                X = Math.Cos(num4) * radius + x,
                Y = Math.Sin(num4) * radius + y
            };
            list.Add(item);
            double num5 = startAngle;
            for (int i = 0; i < num; i++)
            {
                num5 += num3;
                if (num5 >= endAngle)
                {
                    break;
                }
                double num6 = num5 * (Math.PI / 180.0);
                UnitPoint item2 = new()
                {
                    X = Math.Cos(num6) * radius + x,
                    Y = Math.Sin(num6) * radius + y
                };
                list.Add(item2);
            }
            num4 = endAngle * (Math.PI / 180.0);
            item = new UnitPoint
            {
                X = Math.Cos(num4) * radius + x,
                Y = Math.Sin(num4) * radius + y
            };
            list.Add(item);
            UnitPoint unitPoint_ = LineHelper.LineMidpoint(list[0], list[1]);
            double num7 = Math.Abs(PointHelper.Distance(unitPoint_, Arc3Param.CenterPoint));
            double num8 = Arc3Param.Radius * Arc3Param.Radius / num7 - Arc3Param.Radius;
            _ = num8 / Arc3Param.Radius;
            List<UnitPoint> list2 = new();
            int num9 = list.Count - 1;
            for (int j = 1; j < num9; j++)
            {
                _ = list[j].XWhole;
                _ = Arc3Param.CenterPoint.XWhole;
                _ = list[j].YWhole;
                _ = Arc3Param.CenterPoint.YWhole;
                list2.Add(new UnitPoint(list[j].XWhole, list[j].YWhole));
            }
            list2.Insert(0, list.First());
            list2.Add(list.Last());
            if (Arc3Param.Direction == CommonEnums.eArc3PDirection.kCW)
            {
                list2.Reverse();
            }
            return list2.ToArray();
        }

        public override IDrawObject Offset(double offsetBy, bool isInsideOffset, CloseShapeTool closeShape, bool canResolveLoops = true)
        {
            ArcParameter arcParameter = OffsetHelper.OffsetArc(Arc3Param.GetArcParameter(), offsetBy, isInsideOffset, closeShape);
            if (arcParameter.Radius < 1.0)
            {
                return null;
            }
            Arc3Parameter arc3Parameter;
            if (Arc3Param.IsArc2())
            {
                arc3Parameter = new Arc3Parameter(Arc3Param.Arc3Type, arcParameter.StartPoint, arcParameter.ArcCenter, arcParameter.EndPoint);
            }
            else
            {
                double num = LineHelper.LineAngle(Arc3Param.CenterPoint, Arc3Param.P2);
                if (arcParameter.IsAngleOnArc(num, 0.0))
                {
                    UnitPoint p = HitUtil.LineEndpointFloating(arcParameter.CenterPoint, ConversionHelper.DegressToRadians(num), arcParameter.Radius, bool_0: false);
                    arc3Parameter = new Arc3Parameter(Arc3Param.Arc3Type, arcParameter.StartPoint, p, arcParameter.EndPoint);
                }
                else
                {
                    arc3Parameter = new Arc3Parameter(Arc3Param.Arc3Type, arcParameter.StartPoint, arcParameter.ArcCenter, arcParameter.EndPoint);
                }
            }
            if (!(arc3Parameter.Radius < 1.0))
            {
                return ShapeFactory.CreateShape(CommonEnums.eShape.Arc3, arc3Parameter);
            }
            return null;
        }

        public override Entity GetDXFEntity()
        {
            if (Arc3Param.Direction == CommonEnums.eArc3PDirection.kCCW)
            {
                return new DXFLibrary.Arc(Arc3Param.CenterPoint.XWhole, Arc3Param.CenterPoint.YWhole, Arc3Param.Radius, Arc3Param.StartAngle, Arc3Param.EndAngle, "0", OperationMode.ToColorCode());
            }
            return new DXFLibrary.Arc(Arc3Param.CenterPoint.XWhole, Arc3Param.CenterPoint.YWhole, Arc3Param.Radius, Arc3Param.EndAngle, Arc3Param.StartAngle, "0", OperationMode.ToColorCode());
        }

        public override void GetGCodeEntity(StreamWriter sr, bool isCircle = false, BevelCuttingType bevelCutting = BevelCuttingType.Side)
        {
            sr.WriteGcodeLine("G00 X" + Convert.ToDouble(Arc3Param.P1.X) + " Y" + Convert.ToSingle(Arc3Param.P1.Y));
            sr.WriteGcodeLine("G03 X" + Convert.ToDouble(Arc3Param.P3.X) + " Y" + Convert.ToSingle(Arc3Param.P3.Y) + " I" + Convert.ToSingle(Arc3Param.CenterPoint.X) + " J" + Convert.ToSingle(Arc3Param.CenterPoint.Y));
        }

        public override UnitPoint GetNearestPointOnShape(UnitPoint referencePoint, CommonEnums.eNearestPointType type)
        {
            double angle = (Arc3Param.StartAngle + Arc3Param.EndAngle) / 2.0;
            return Arc3Param.AnglePoint(angle);
        }

        public override List<EndPointsInfo> GetEndPointsInfo()
        {
            List<EndPointsInfo> list = new();
            list.Add(new EndPointsInfo(Arc3Param.P1, Arc3Param.P3, CommonEnums.eShape.Arc));
            return list;
        }

        public override EntityObject GetNetDXFEntity()
        {
            if (Arc3Param.Direction != CommonEnums.eArc3PDirection.kCW)
            {
                netDxf.Entities.Arc arc = new(new Vector2(Arc3Param.CenterPoint.XWhole, Arc3Param.CenterPoint.YWhole), Arc3Param.Radius, Arc3Param.StartAngle, Arc3Param.EndAngle);
                arc.Color = new AciColor(OperationMode.ToColorCode());
                return arc;
            }
            netDxf.Entities.Arc arc2 = new(new Vector2(Arc3Param.CenterPoint.XWhole, Arc3Param.CenterPoint.YWhole), Arc3Param.Radius, Arc3Param.EndAngle, Arc3Param.StartAngle);
            arc2.Color = new AciColor(OperationMode.ToColorCode());
            return arc2;
        }

        protected override List<ISnapPoint> CalculateSnapPoints(CommonEnums.SnapPointMode snapPointMode, ICanvas canvas, SnapPointSettings snapPointSettings, UnitPoint mousePoint, IDrawObject newDrawingObject)
        {
            List<ISnapPoint> list = new();
            if (snapPointSettings.VertexSnapPointEnable)
            {
                VertextSnapPoint item = new(this, Arc3Param.P1);
                list.Add(item);
                VertextSnapPoint item2 = new(this, Arc3Param.P3);
                list.Add(item2);
            }
            if (snapPointSettings.CenterSnapPointEnable)
            {
                CenterSnapPoint item3 = new(this, Arc3Param.CenterPoint);
                list.Add(item3);
            }
            if (snapPointMode == CommonEnums.SnapPointMode.Calculative)
            {
                if (snapPointSettings.QuadrantSnapPointEnable)
                {
                    double arcBisectorAngle = Arc3Param.GetArcBisectorAngle();
                    double num = arcBisectorAngle;
                    int num2;
                    for (num2 = 90; num < Arc3Param.EndAngle; num += num2)
                    {
                        double double_ = ConversionHelper.DegressToRadians(num);
                        UnitPoint unitPoint_ = HitUtil.LineEndpointFloating(Arc3Param.CenterPoint, double_, Arc3Param.Radius, bool_0: false);
                        QuadrantSnapPoint item4 = new(this, unitPoint_);
                        list.Add(item4);
                    }
                    num2 = -90;
                    for (num = arcBisectorAngle - -90.0; num > Arc3Param.StartAngle; num += num2)
                    {
                        double double_2 = ConversionHelper.DegressToRadians(num);
                        UnitPoint unitPoint_2 = HitUtil.LineEndpointFloating(Arc3Param.CenterPoint, double_2, Arc3Param.Radius, bool_0: false);
                        QuadrantSnapPoint item5 = new(this, unitPoint_2);
                        list.Add(item5);
                    }
                }
                if (snapPointSettings.MidPointSnapPointEnable)
                {
                    MidPointSnapPoint item6 = new(this, Arc3Param.ArcCenter);
                    list.Add(item6);
                }
                if (snapPointSettings.SnapPointEnable)
                {
                    if (snapPointSettings.PerpendicularSnapPointEnable)
                    {
                        UnitPoint unitPoint = SnapPointHelper.smethod_2(canvas, newDrawingObject, this, mousePoint);
                        if (unitPoint != UnitPoint.Empty)
                        {
                            list.Add(new PerpendicularSnapPoint(this, unitPoint));
                        }
                    }
                    if (snapPointSettings.TangentSnapPointEnable)
                    {
                        UnitPoint unitPoint2 = SnapPointHelper.smethod_3(canvas, newDrawingObject, this, mousePoint);
                        if (unitPoint2 != UnitPoint.Empty)
                        {
                            list.Add(new TangentSnapPoint(this, unitPoint2));
                        }
                    }
                    if (snapPointSettings.NearestSnapPointEnable)
                    {
                        UnitPoint unitPoint3 = SnapPointHelper.smethod_4(canvas, newDrawingObject, this);
                        if (unitPoint3 != UnitPoint.Empty)
                        {
                            list.Add(new NearestSnapPoint(this, unitPoint3));
                        }
                    }
                    if (snapPointSettings.IntersectSnapPointEnable && canvas.DataModel.ActiveDrawingObjects.Count >= 2)
                    {
                        list.AddRange(CalculateIntersectingSnapPoints(canvas, mousePoint));
                    }
                }
            }
            else if (snapPointSettings.MidPointSnapPointEnable)
            {
                VertextSnapPoint item7 = new(this, Arc3Param.ArcCenter);
                list.Add(item7);
            }
            return list;
        }

        protected override void NonCalculativeSnapPoints(ICanvas canvas, SnapPointSettings snapPointSettings, UnitPoint mousePoint, IDrawObject newDrawingObject)
        {
            List<ISnapPoint> list = new();
            VertextSnapPoint vertextSnapPoint = new(this, Arc3Param.P1);
            if (!vertextSnapPoint.SnapPoint.IsNullOrEmpty())
            {
                list.Add(vertextSnapPoint);
            }
            VertextSnapPoint vertextSnapPoint2 = new(this, Arc3Param.P3);
            if (!vertextSnapPoint2.SnapPoint.IsNullOrEmpty())
            {
                list.Add(vertextSnapPoint2);
            }
            ShapeParam.AddNonCalculativeSnapPoints(CommonEnums.SnapPointType.VertexSnapPoint, list);
            list = new List<ISnapPoint>();
            CenterSnapPoint centerSnapPoint = new(this, Arc3Param.CenterPoint);
            if (!centerSnapPoint.SnapPoint.IsNullOrEmpty())
            {
                list.Add(centerSnapPoint);
            }
            ShapeParam.AddNonCalculativeSnapPoints(CommonEnums.SnapPointType.CenterSnapPoint, list);
            list = new List<ISnapPoint>();
            VertextSnapPoint vertextSnapPoint3 = new(this, Arc3Param.ArcCenter);
            if (!vertextSnapPoint3.SnapPoint.IsNullOrEmpty())
            {
                list.Add(vertextSnapPoint3);
            }
            ShapeParam.AddNonCalculativeSnapPoints(CommonEnums.SnapPointType.MidPointSnapPoint, list);
        }
    }
}
