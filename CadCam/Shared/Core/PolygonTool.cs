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
using ProtoBuf;

namespace SteelsCAM.CadCam
{
    [Serializable]
    [ProtoContract(SkipConstructor = true)]
    public class PolygonTool : IDrawObject
    {
        public PolygonParameter PolygonParam => (PolygonParameter)ShapeParam;

        public override CommonEnums.eShape ObjectType => CommonEnums.eShape.Polygon;

        public override int MaxDrawingPoints => PolygonParam.Sides;

        public override bool IsCloseShape => true;

        private PolygonTool(PolygonParameter polygonParameter_0)
        {
            ShapeParam = new PolygonParameter(polygonParameter_0);
        }

        private PolygonTool(UnitPoint unitPoint_0)
        {
            ShapeParam = new PolygonParameter(unitPoint_0, 0.0, 0);
        }

        public static PolygonTool GetPolygon(PolygonParameter polygonParameter_0)
        {
            return new PolygonTool(polygonParameter_0);
        }

        protected override IDrawObject CloneMembers()
        {
            return GetPolygon(PolygonParam);
        }

        public override CommonEnums.eDrawObjectMouseDown GetMouseDownDrawingStatus()
        {
            if (PointToDraw != 0)
            {
                return CommonEnums.eDrawObjectMouseDown.DoneRepeatNew;
            }
            return CommonEnums.eDrawObjectMouseDown.Continue;
        }

        public override CommonEnums.eDrawObjectMouseDown OnMouseDown(ICanvas canvas, UnitPoint point)
        {
            CommonEnums.eDrawObjectMouseDown result = base.OnMouseDown(canvas, point);
            if (canvas.CommandType == CommonEnums.eCommandType.Draw)
            {
                PolygonParam.Radius = PointHelper.Distance(PolygonParam.CenterPoint, point);
                method_0(point);
            }
            return result;
        }

        public override void OnMouseMove(ICanvas canvas, UnitPoint point)
        {
            PolygonParam.CenterPoint = PolygonParam.PolygonPoints[PolygonParam.PolygonPoints.Count - 1];
            PolygonParam.Radius = PointHelper.Distance(PolygonParam.CenterPoint, point);
            PolygonParam.InclinedAngle = LineHelper.LineAngle(PolygonParam.CenterPoint, point);
            method_0(point);
        }

        public void ReCalculatePolygonPoints()
        {
            UnitPoint unitPoint_ = PolygonParam.PolygonPoints[0];
            method_0(unitPoint_);
        }

        private void method_0(UnitPoint unitPoint_0)
        {
            double[] array = new double[PolygonParam.Sides];
            double[] array2 = new double[PolygonParam.Sides];
            double num = Math.PI * 2.0 / PolygonParam.Sides;
            double num2 = ConversionHelper.RadiansToDegrees(LineHelper.LineAngleR(PolygonParam.PolygonPoints[PolygonParam.PolygonPoints.Count - 1], unitPoint_0, 0.0)) * Math.PI / 180.0;
            PolygonParam.PolygonPoints.Clear();
            for (int i = 0; i < PolygonParam.Sides; i++)
            {
                array[i] = PolygonParam.CenterPoint.X + PolygonParam.Radius * Math.Cos(num2);
                array2[i] = PolygonParam.CenterPoint.Y + PolygonParam.Radius * Math.Sin(num2);
                num2 += num;
                UnitPoint item = new()
                {
                    X = array[i],
                    Y = array2[i]
                };
                PolygonParam.PolygonPoints.Add(item);
            }
            PolygonParam.PolygonPoints.Add(PolygonParam.CenterPoint);
        }

        public override void DrawShapeDx(CanvasRenderTarget target, ICanvas canvas, Avalonia.Media.IBrush lineBrush, Avalonia.Media.IDashStyle strokeStyle, float strokeWidth)
        {
            PolygonParam.InclinedAngle = LineHelper.LineAngle(PolygonParam.CenterPoint, PolygonParam.PolygonPoints[0]);
            method_0(PolygonParam.PolygonPoints[0]);
            Display.Instance.DrawConnectedPoints(target, lineBrush, strokeStyle, strokeWidth, PolygonParam.PolygonPoints.Take(PolygonParam.PolygonPoints.Count - 1).ToList(), closed: true);
        }

        public override string GetInfoAsString()
        {
            return string.Format(CustomResourceManager.GetUIMessage("POLYGON") + " : " + CustomResourceManager.GetUIMessage("CENTER_POINT") + "={0} : {1} | " + CustomResourceManager.GetUIMessage("RADIUS") + "={2} | " + CustomResourceManager.GetUIMessage("SIDES") + "={3} ", PolygonParam.CenterPoint.X.RoundToThreePrecision().ToString(Thread.CurrentThread.CurrentUICulture), PolygonParam.CenterPoint.Y.RoundToThreePrecision().ToString(Thread.CurrentThread.CurrentUICulture), PolygonParam.Radius.RoundToThreePrecision().ToString(Thread.CurrentThread.CurrentUICulture), PolygonParam.Sides.ToString(Thread.CurrentThread.CurrentUICulture));
        }

        public override RectangleF GetRectangle()
        {
            return ScreenUtils.GetRect(PolygonParam.Points);
        }

        public override Envelope GetEnvelope()
        {
            return ScreenUtils.smethod_4(PolygonParam.Points);
        }

        public override bool GetPointInShape(ICanvas canvas, UnitPoint point)
        {
            if (!GetBoundingRect().Contains(new PointF(point.XWhole, point.YWhole)))
            {
                return false;
            }
            if (CircleHelper.PointInPoint(PolygonParam.CenterPoint, point, canvas.CoOrdinateSys.GetHitWidth()))
            {
                return true;
            }
            int num = ShapeParam.Points.Length - 1;
            int num2 = 0;
            while (true)
            {
                if (num2 < num)
                {
                    if (LineHelper.IsPointInLine(ShapeParam.Points[num2], ShapeParam.Points[num2 + 1], point, canvas.CoOrdinateSys.GetHitWidth()))
                    {
                        break;
                    }
                    num2++;
                    continue;
                }
                return LineHelper.IsPointInLine(ShapeParam.Points[ShapeParam.Points.Length - 2], ShapeParam.Points[0], point, canvas.CoOrdinateSys.GetHitWidth());
            }
            return true;
        }

        public override int IsHitPoint(ICanvas canvas, UnitPoint pointToCheck)
        {
            PointToEdit = -1;
            int num = ShapeParam.Points.Length - 1;
            int num2 = 0;
            while (true)
            {
                if (num2 < num)
                {
                    if (CircleHelper.PointInPoint(ShapeParam.Points[num2], pointToCheck, canvas.CoOrdinateSys.GetHitWidth()))
                    {
                        break;
                    }
                    num2++;
                    continue;
                }
                return PointToEdit;
            }
            PointToEdit = num2;
            return PointToEdit;
        }

        public override UnitPoint GetCenterPoint()
        {
            return PolygonParam.CenterPoint;
        }

        public override Entity GetDXFEntity()
        {
            PolyLine polyLine = new("0", OperationMode.ToColorCode());
            int num = PolygonParam.Points.Length - 1;
            Vertex vertex_;
            for (int i = 0; i < num; i++)
            {
                vertex_ = new Vertex(PolygonParam.Points[i].XWhole, PolygonParam.Points[i].YWhole, "0");
                polyLine.AddVertex(vertex_);
            }
            vertex_ = new Vertex(PolygonParam.Points[0].XWhole, PolygonParam.Points[0].YWhole, "0");
            polyLine.AddVertex(vertex_);
            return polyLine;
        }

        public override void GetGCodeEntity(StreamWriter sr, bool isCircle = false, BevelCuttingType bevelCutting = BevelCuttingType.Side)
        {
            int num = PolygonParam.PolygonPoints.Count - 1;
            for (int i = 1; i < num; i++)
            {
                sr.Write("G00 X" + PolygonParam.PolygonPoints[i - 1].X + " Y" + PolygonParam.PolygonPoints[i - 1].Y + " \n");
                sr.Write("G01 X" + PolygonParam.PolygonPoints[i].X + " Y" + PolygonParam.PolygonPoints[i].Y + " \n");
            }
            sr.Write("G00 X" + PolygonParam.PolygonPoints[PolygonParam.PolygonPoints.Count - 2].X + " Y" + PolygonParam.PolygonPoints[PolygonParam.PolygonPoints.Count - 2].Y + " \n");
            sr.Write("G01 X" + PolygonParam.PolygonPoints[0].X + " Y" + PolygonParam.PolygonPoints[0].Y + " \n");
        }

        public override UnitPoint[] GetPolylinePoints(bool isAllPoints)
        {
            List<UnitPoint> list = new();
            list.AddRange(ShapeParam.Points);
            list.RemoveAt(list.Count - 1);
            list.Add(list.First());
            return list.ToArray();
        }

        public override UnitPoint[] GetPolyLinePointsForDirection()
        {
            return GetPolylinePoints(isAllPoints: false);
        }

        public override void ScaleShape(SizeF scaleSize, UnitPoint referencePoint)
        {
            UnitPoint[] array = new UnitPoint[ShapeParam.Points.Length];
            for (int i = 1; i <= ShapeParam.Points.Length; i++)
            {
                ref UnitPoint reference = ref array[i - 1];
                reference = PointHelper.GetScallingOffset(ShapeParam.Points[i - 1], scaleSize, referencePoint);
            }
            ShapeParam.Points = array;
            PolygonParam.CenterPoint = array[array.Length - 1];
            PolygonParam.Radius = PointHelper.Distance(array[array.Length - 1], array[0]);
        }

        public override void RotateShape(double degree, UnitPoint referencePoint)
        {
            PolygonParam.InclinedAngle += degree;
            UnitPoint[] array = new UnitPoint[ShapeParam.Points.Length];
            for (int i = 0; i < ShapeParam.Points.Length; i++)
            {
                ref UnitPoint reference = ref array[i];
                reference = PointHelper.GetRotatedPoint(ShapeParam.Points[i], referencePoint, degree);
            }
            ShapeParam.Points = array;
            PolygonParam.CenterPoint = array[array.Length - 1];
            PolygonParam.Radius = PointHelper.Distance(array[array.Length - 1], array[0]);
        }

        public override IDrawObject Offset(double offsetBy, bool isInsideOffset, CloseShapeTool closeShape, bool canResolveLoops = true)
        {
            PolygonParameter polygonParameter = OffsetHelper.OffsetPolygon(PolygonParam, offsetBy, isInsideOffset);
            if (!(polygonParameter.Radius <= 0.0))
            {
                return ShapeFactory.CreateShape(CommonEnums.eShape.Polygon, polygonParameter);
            }
            return null;
        }

        public override UnitPoint GetNearestPointOnShape(UnitPoint referencePoint, CommonEnums.eNearestPointType type)
        {
            return GetPolyLine().GetNearestPointOnShape(referencePoint, type);
        }

        public override List<EndPointsInfo> GetEndPointsInfo()
        {
            UnitPoint[] points = PolygonParam.Points;
            List<EndPointsInfo> result = new();
            if (points == null || points.Length < 3)
            {
                return result;
            }

            int vertexCount = points.Length - 1;
            for (int i = 0; i < vertexCount; i++)
            {
                result.Add(new EndPointsInfo(points[i], points[(i + 1) % vertexCount], CommonEnums.eShape.Line));
            }

            return result;
        }

        public override UnitPoint CenterOfGravity()
        {
            return PolygonParam.CenterPoint;
        }

        public override double Area()
        {
            return PolygonParam.Radius * PolygonParam.Radius * PolygonParam.Sides * Math.Sin(Math.PI * 2.0 / PolygonParam.Sides) / 2.0;
        }

        public override UnitPoint Minimum()
        {
            return new UnitPoint(PolygonParam.Points.Min((UnitPoint unitPoint_0) => unitPoint_0.XWhole), PolygonParam.Points.Min((UnitPoint unitPoint_0) => unitPoint_0.YWhole));
        }

        public override UnitPoint Maximum()
        {
            return new UnitPoint(PolygonParam.Points.Max((UnitPoint unitPoint_0) => unitPoint_0.XWhole), PolygonParam.Points.Max((UnitPoint unitPoint_0) => unitPoint_0.YWhole));
        }

        public override EntityObject GetNetDXFEntity()
        {
            Polyline3D polyline = new();
            for (int i = 0; i < PolygonParam.Points.Length - 1; i++)
            {
                polyline.Vertexes.Add(new Vector3(PolygonParam.Points[i].XWhole, PolygonParam.Points[i].YWhole, 0.0));
            }
            polyline.Vertexes.Add(new Vector3(PolygonParam.Points[0].XWhole, PolygonParam.Points[0].YWhole, 0.0));
            polyline.Color = new AciColor(OperationMode.ToColorCode());
            return polyline;
        }

        protected override List<ISnapPoint> CalculateSnapPoints(CommonEnums.SnapPointMode snapPointMode, ICanvas canvas, SnapPointSettings snapPointSettings, UnitPoint mousePoint, IDrawObject newDrawingObject)
        {
            List<ISnapPoint> list = new();
            if (snapPointSettings.VertexSnapPointEnable)
            {
                IEnumerable<UnitPoint> enumerable = PolygonParam.Points.Take(PolygonParam.Points.Count() - 1);
                foreach (UnitPoint item3 in enumerable)
                {
                    VertextSnapPoint item = new(this, item3);
                    list.Add(item);
                }
            }
            if (snapPointSettings.CenterSnapPointEnable)
            {
                CenterSnapPoint item2 = new(this, PolygonParam.CenterPoint);
                list.Add(item2);
            }
            if (snapPointSettings.MidPointSnapPointEnable)
            {
                List<UnitPoint> list2 = PolygonParam.Points.Take(PolygonParam.Points.Count() - 1).ToList();
                for (int i = 0; i < list2.Count; i++)
                {
                    int nextIndex = ShapeHelper.GetNextIndex(i, list2.Count);
                    UnitPoint unitPoint_ = list2[i];
                    UnitPoint unitPoint_2 = list2[nextIndex];
                    UnitPoint unitPoint_3 = LineHelper.LineMidpoint(unitPoint_, unitPoint_2);
                    if (snapPointMode == CommonEnums.SnapPointMode.Calculative)
                    {
                        list.Add(new MidPointSnapPoint(this, unitPoint_3));
                    }
                    else
                    {
                        list.Add(new VertextSnapPoint(this, unitPoint_3));
                    }
                }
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
                if (snapPointSettings.NearestSnapPointEnable)
                {
                    UnitPoint unitPoint2 = SnapPointHelper.smethod_4(canvas, newDrawingObject, this);
                    if (unitPoint2 != UnitPoint.Empty)
                    {
                        list.Add(new NearestSnapPoint(this, unitPoint2));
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
            IEnumerable<UnitPoint> enumerable = PolygonParam.Points.Take(PolygonParam.Points.Count() - 1);
            foreach (UnitPoint item3 in enumerable)
            {
                VertextSnapPoint item = new(this, item3);
                list.Add(item);
            }
            ShapeParam.AddNonCalculativeSnapPoints(CommonEnums.SnapPointType.VertexSnapPoint, list);
            list = new List<ISnapPoint>();
            CenterSnapPoint item2 = new(this, PolygonParam.CenterPoint);
            list.Add(item2);
            ShapeParam.AddNonCalculativeSnapPoints(CommonEnums.SnapPointType.CenterSnapPoint, list);
            List<UnitPoint> list2 = PolygonParam.Points.Take(PolygonParam.Points.Count() - 1).ToList();
            list = new List<ISnapPoint>();
            for (int i = 0; i < list2.Count; i++)
            {
                int nextIndex = ShapeHelper.GetNextIndex(i, list2.Count);
                UnitPoint unitPoint_ = list2[i];
                UnitPoint unitPoint_2 = list2[nextIndex];
                UnitPoint unitPoint_3 = LineHelper.LineMidpoint(unitPoint_, unitPoint_2);
                list.Add(new VertextSnapPoint(this, unitPoint_3));
            }
            ShapeParam.AddNonCalculativeSnapPoints(CommonEnums.SnapPointType.MidPointSnapPoint, list);
        }

    }
}
