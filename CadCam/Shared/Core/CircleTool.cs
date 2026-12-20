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
    public partial class CircleTool : IDrawObject
    {
        public CircleParameter CircleParam => (CircleParameter)ShapeParam;

        public override CommonEnums.eShape ObjectType => CommonEnums.eShape.Circle;

        public override int MaxDrawingPoints => 2;

        public override bool IsCloseShape => true;

        public static CircleTool GetCircle(CircleParameter circleParameter_0)
        {
            return new CircleTool(circleParameter_0);
        }

        private CircleTool(CircleParameter circleParameter_0)
        {
            ShapeParam = new CircleParameter(circleParameter_0);
        }

        private CircleTool(UnitPoint unitPoint_0)
        {
            ShapeParam = new CircleParameter(unitPoint_0, 0.0);
        }

        protected override IDrawObject CloneMembers()
        {
            return GetCircle(CircleParam);
        }

        public override CommonEnums.eDrawObjectMouseDown GetMouseDownDrawingStatus()
        {
            if (PointToDraw != 0)
            {
                return CommonEnums.eDrawObjectMouseDown.DoneRepeatNew;
            }
            return CommonEnums.eDrawObjectMouseDown.Continue;
        }

        public override void DrawShapeDx(CanvasRenderTarget target, ICanvas canvas, Avalonia.Media.IBrush lineBrush, Avalonia.Media.IDashStyle strokeStyle, float strokeWidth)
        {
            Display.Instance.DrawCircle(target, lineBrush, strokeStyle, strokeWidth, CircleParam.CenterPoint, (float)CircleParam.Radius);
        }

        public override string GetInfoAsString()
        {
            return string.Format(CustomResourceManager.GetUIMessage("CIRCLE") + " :" + CustomResourceManager.GetUIMessage("CENTER_POINT") + "={0} : {1} | " + CustomResourceManager.GetUIMessage("RADIUS") + "={2}", CircleParam.CenterPoint.X.RoundToThreePrecision().ToString(Thread.CurrentThread.CurrentUICulture), CircleParam.CenterPoint.Y.RoundToThreePrecision().ToString(Thread.CurrentThread.CurrentUICulture), CircleParam.Radius.RoundToThreePrecision().ToString(Thread.CurrentThread.CurrentUICulture));
        }

        public override RectangleF GetRectangle()
        {
            return ScreenUtils.GetRect(CircleParam.CenterPoint, CircleParam.Radius);
        }

        public override Envelope GetEnvelope()
        {
            return ScreenUtils.smethod_1(CircleParam.CenterPoint, CircleParam.Radius, CircleParam.Radius);
        }

        public override bool GetPointInShape(ICanvas canvas, UnitPoint point)
        {
            return CircleHelper.IsPointInCircle(CircleParam.CenterPoint, CircleParam.Radius, point, canvas.CoOrdinateSys.GetHitWidth());
        }

        public override int IsHitPoint(ICanvas canvas, UnitPoint pointToCheck)
        {
            PointToEdit = -1;
            int num = 0;
            while (true)
            {
                if (num < ShapeParam.Points.Length)
                {
                    if (CircleHelper.IsPointInCircle(ShapeParam.Points[num], CircleParam.Radius, pointToCheck, canvas.CoOrdinateSys.GetHitWidth()))
                    {
                        break;
                    }
                    num++;
                    continue;
                }
                return PointToEdit;
            }
            PointToEdit = num;
            return PointToEdit;
        }

        public override UnitPoint GetCenterPoint()
        {
            return CircleParam.CenterPoint;
        }

        public override Entity GetDXFEntity()
        {
            return new DXFLibrary.Circle(CircleParam.CenterPoint.XWhole, CircleParam.CenterPoint.YWhole, CircleParam.Radius, "0", OperationMode.ToColorCode());
        }

        public override void GetGCodeEntity(StreamWriter streamWriter, bool isCircle = false, BevelCuttingType bevelCutting = BevelCuttingType.Side)
        {
            UnitPoint unitPoint_ = CircleParam.AnglePoint(0.0);
            UnitPoint unitPoint_2 = CircleParam.AnglePoint(90.0);
            UnitPoint unitPoint_3 = CircleParam.AnglePoint(180.0);
            UnitPoint unitPoint_4 = CircleParam.AnglePoint(270.0);
            streamWriter.WriteGcodeLine("G00 X" + Convert.ToDouble(CircleParam.CenterPoint.X) + " Y" + Convert.ToSingle(CircleParam.CenterPoint.Y));
            streamWriter.WriteGcodeLine("G00 X" + Convert.ToDouble(unitPoint_4.X) + " Y" + Convert.ToSingle(unitPoint_4.Y));
            UnitPoint unitPoint = CircleParam.CenterPoint.Subtract(unitPoint_4);
            streamWriter.WriteGcodeLine("G03 X" + Math.Round(unitPoint_.X, 1) + " Y" + Math.Round(unitPoint_.Y, 1) + " I" + Math.Round(unitPoint.X, 1) + " J" + Math.Round(unitPoint.Y, 1));
            unitPoint = CircleParam.CenterPoint.Subtract(unitPoint_);
            streamWriter.WriteGcodeLine("G03 X" + Math.Round(unitPoint_2.X, 1) + " Y" + Math.Round(unitPoint_2.Y, 1) + " I" + Math.Round(unitPoint.X, 1) + " J" + Math.Round(unitPoint.Y, 1));
            unitPoint = CircleParam.CenterPoint.Subtract(unitPoint_2);
            streamWriter.WriteGcodeLine("G03 X" + Math.Round(unitPoint_3.X, 1) + " Y" + Math.Round(unitPoint_3.Y, 1) + " I" + Math.Round(unitPoint.X, 1) + " J" + Math.Round(unitPoint.Y, 1));
            unitPoint = CircleParam.CenterPoint.Subtract(unitPoint_3);
            streamWriter.WriteGcodeLine("G03 X" + Math.Round(unitPoint_4.X, 1) + " Y" + Math.Round(unitPoint_4.Y, 1) + " I" + Math.Round(unitPoint.X, 1) + " J" + Math.Round(unitPoint.Y, 1));
            streamWriter.WriteGcodeLine("G00 X" + Convert.ToDouble(CircleParam.CenterPoint.X) + " Y" + Convert.ToSingle(CircleParam.CenterPoint.Y));
        }

        public override void ScaleShape(SizeF scaleSize, UnitPoint referencePoint)
        {
            UnitPoint[] array = new UnitPoint[ShapeParam.Points.Length];
            for (int i = 1; i <= ShapeParam.Points.Length; i++)
            {
                ref UnitPoint reference = ref array[i - 1];
                reference = PointHelper.GetScallingOffset(ShapeParam.Points[i - 1], scaleSize, referencePoint);
            }
            CircleParam.Radius *= scaleSize.Height;
            ShapeParam.Points = array;
        }

        public override UnitPoint[] GetPolylinePoints(bool isAllPoints)
        {
            double x = CircleParam.CenterPoint.X;
            double y = CircleParam.CenterPoint.Y;
            double radius = CircleParam.Radius;
            List<UnitPoint> list = new();
            int num = 36;
            if (isAllPoints)
            {
                num = 360;
            }
            else if (CircleParam.Radius > 200.0)
            {
                num = 40;
            }
            else if (CircleParam.Radius > 50.0)
            {
                num = 20;
            }
            else if (CircleParam.Radius == 0.0)
            {
                return new UnitPoint[1] { CircleParam.CenterPoint };
            }
            int num2 = 360 / num;
            for (int i = 0; i < 360; i += num2)
            {
                list.Add(new UnitPoint
                {
                    X = Common.DTORXArray[i] * radius + x,
                    Y = Common.DTORYArray[i] * radius + y
                });
            }
            UnitPoint unitPoint_ = LineHelper.LineMidpoint(list[1], list[2]);
            double num3 = Math.Abs(PointHelper.Distance(unitPoint_, CircleParam.CenterPoint));
            double num4 = CircleParam.Radius * CircleParam.Radius / num3 - CircleParam.Radius;
            double num5 = num4 / CircleParam.Radius;
            List<UnitPoint> list2 = new();
            int count = list.Count;
            for (int j = 1; j < count; j++)
            {
                double num6 = num5 * (list[j].XWhole - CircleParam.CenterPoint.XWhole);
                double num7 = num5 * (list[j].YWhole - CircleParam.CenterPoint.YWhole);
                list2.Add(new UnitPoint(list[j].XWhole + num6, list[j].YWhole + num7));
            }
            list2.Insert(0, list.First());
            list2.Add(list.First());
            return list2.ToArray();
        }

        public override UnitPoint[] GetPolyLinePointsForDirection()
        {
            if (CircleParam.Radius == 0.0)
            {
                return new UnitPoint[1] { CircleParam.CenterPoint };
            }
            double x = CircleParam.CenterPoint.X;
            double y = CircleParam.CenterPoint.Y;
            double radius = CircleParam.Radius;
            List<UnitPoint> list = new();
            int num = 90;
            for (int i = 0; i < 360; i += num)
            {
                list.Add(new UnitPoint
                {
                    X = Common.DTORXArray[i] * radius + x,
                    Y = Common.DTORYArray[i] * radius + y
                });
            }
            UnitPoint unitPoint_ = LineHelper.LineMidpoint(list[1], list[2]);
            double num2 = Math.Abs(PointHelper.Distance(unitPoint_, CircleParam.CenterPoint));
            double num3 = CircleParam.Radius * CircleParam.Radius / num2 - CircleParam.Radius;
            double num4 = num3 / CircleParam.Radius;
            List<UnitPoint> list2 = new();
            int count = list.Count;
            for (int j = 1; j < count; j++)
            {
                double num5 = num4 * (list[j].XWhole - CircleParam.CenterPoint.XWhole);
                double num6 = num4 * (list[j].YWhole - CircleParam.CenterPoint.YWhole);
                list2.Add(new UnitPoint(list[j].XWhole + num5, list[j].YWhole + num6));
            }
            list2.Insert(0, list.First());
            list2.Add(list.First());
            return list2.ToArray();
        }

        public override IDrawObject Offset(double offsetBy, bool isInsideOffset, CloseShapeTool closeShape, bool canResolveLoops = true)
        {
            CircleParameter circleParameter = OffsetHelper.OffsetCircle(CircleParam, offsetBy, isInsideOffset);
            if (!(circleParameter.Radius > 0.0))
            {
                return null;
            }
            return ShapeFactory.CreateShape(CommonEnums.eShape.Circle, circleParameter);
        }

        public override UnitPoint GetNearestPointOnShape(UnitPoint referencePoint, CommonEnums.eNearestPointType type)
        {
            return CircleHelper.NearestPointOnCircle(CircleParam.CenterPoint, CircleParam.Radius, referencePoint, 0.0);
        }

        public override List<EndPointsInfo> GetEndPointsInfo()
        {
            // A full circle has no open endpoints. Returning an empty collection keeps
            // endpoint-based helpers safe without inventing a seam point.
            return new List<EndPointsInfo>();
        }

        public override UnitPoint CenterOfGravity()
        {
            return CircleParam.CenterPoint;
        }

        public override double Area()
        {
            return Math.PI * CircleParam.Radius * CircleParam.Radius;
        }

        public override UnitPoint Minimum()
        {
            return new UnitPoint(CircleParam.CenterPoint.XWhole - CircleParam.Radius, CircleParam.CenterPoint.YWhole - CircleParam.Radius);
        }

        public override UnitPoint Maximum()
        {
            return new UnitPoint(CircleParam.CenterPoint.XWhole + CircleParam.Radius, CircleParam.CenterPoint.YWhole + CircleParam.Radius);
        }

        public override EntityObject GetNetDXFEntity()
        {
            netDxf.Entities.Circle circle = DxfGeometry.CreateCircle(CircleParam.CenterPoint, CircleParam.Radius);
            circle.Color = new AciColor(OperationMode.ToColorCode());
            return circle;
        }

        protected override List<ISnapPoint> CalculateSnapPoints(CommonEnums.SnapPointMode snapPointMode, ICanvas canvas, SnapPointSettings snapPointSettings, UnitPoint mousePoint, IDrawObject newDrawingObject)
        {
            List<ISnapPoint> list = new();
            int i = 0;
            int num = 0;
            if (snapPointSettings.QuadrantSnapPointEnable)
            {
                num = 90;
            }
            if (snapPointSettings.DivisionSnapPointEnable)
            {
                num = 45;
            }
            if (num > 0)
            {
                for (; i < 359; i += num)
                {
                    double double_ = ConversionHelper.DegressToRadians(i);
                    UnitPoint unitPoint_ = HitUtil.LineEndpointFloating(CircleParam.CenterPoint, double_, CircleParam.Radius, bool_0: false);
                    ISnapPoint snapPoint = (snapPointMode != CommonEnums.SnapPointMode.Calculative) ? new VertextSnapPoint(this, unitPoint_) : ((SnapPointBase)new QuadrantSnapPoint(this, unitPoint_));
                    list.Add(snapPoint);
                }
            }
            if (snapPointSettings.CenterSnapPointEnable)
            {
                CenterSnapPoint item = new(this, CircleParam.CenterPoint);
                list.Add(item);
            }
            if (snapPointMode == CommonEnums.SnapPointMode.Calculative && snapPointSettings.SnapPointEnable)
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
            return list;
        }

        protected override void NonCalculativeSnapPoints(ICanvas canvas, SnapPointSettings snapPointSettings, UnitPoint mousePoint, IDrawObject newDrawingObject)
        {
            List<ISnapPoint> list = new();
            int i = 0;
            for (int num = 90; i < 359; i += num)
            {
                double double_ = ConversionHelper.DegressToRadians(i);
                UnitPoint unitPoint_ = HitUtil.LineEndpointFloating(CircleParam.CenterPoint, double_, CircleParam.Radius, bool_0: false);
                ISnapPoint snapPoint = new VertextSnapPoint(this, unitPoint_);
                list.Add(snapPoint);
            }
            ShapeParam.AddNonCalculativeSnapPoints(CommonEnums.SnapPointType.QuadrantSnapPoint, list);
            list = new List<ISnapPoint>();
            i = 0;
            for (int num = 45; i < 359; i += num)
            {
                double double_2 = ConversionHelper.DegressToRadians(i);
                UnitPoint unitPoint_2 = HitUtil.LineEndpointFloating(CircleParam.CenterPoint, double_2, CircleParam.Radius, bool_0: false);
                ISnapPoint snapPoint2 = new VertextSnapPoint(this, unitPoint_2);
                list.Add(snapPoint2);
            }
            ShapeParam.AddNonCalculativeSnapPoints(CommonEnums.SnapPointType.DivisionSnapPoint, list);
            if (snapPointSettings.CenterSnapPointEnable)
            {
                list = new List<ISnapPoint>();
                CenterSnapPoint item = new(this, CircleParam.CenterPoint);
                list.Add(item);
                ShapeParam.AddNonCalculativeSnapPoints(CommonEnums.SnapPointType.CenterSnapPoint, list);
            }
        }

        public override void GetLXDEntity(List<LXDEntity> list, UnitPoint leadInPointOnShape)
        {
            LXDEntity lXDEntity = new(CommonEnums.eShape.Circle);
            double num = LineHelper.LineAngleR(CircleParam.CenterPoint, leadInPointOnShape, 0.0);
            double double_ = 0.414213562373095;
            lXDEntity.AddCordinate(leadInPointOnShape, double_);
            num += 1.5708;
            UnitPoint unitPoint_ = CircleHelper.PointOnCircle(CircleParam.CenterPoint, CircleParam.Radius, num);
            lXDEntity.AddCordinate(unitPoint_, double_);
            num += 1.5708;
            unitPoint_ = CircleHelper.PointOnCircle(CircleParam.CenterPoint, CircleParam.Radius, num);
            lXDEntity.AddCordinate(unitPoint_, double_);
            num += 1.5708;
            unitPoint_ = CircleHelper.PointOnCircle(CircleParam.CenterPoint, CircleParam.Radius, num);
            lXDEntity.AddCordinate(unitPoint_, double_);
            lXDEntity.AddCordinate(leadInPointOnShape);
            list.Add(lXDEntity);
        }
    }
}
