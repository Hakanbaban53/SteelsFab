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
    public partial class RectangleTool : IDrawObject
    {
        public RectangleParameter RectangleParam => (RectangleParameter)ShapeParam;

        public override CommonEnums.eShape ObjectType => CommonEnums.eShape.Rectangle;

        public override int MaxDrawingPoints => 2;

        public override bool IsCloseShape => true;

        private RectangleTool(RectangleParameter rectangleParameter_0)
        {
            ShapeParam = new RectangleParameter(rectangleParameter_0);
        }

        private RectangleTool(UnitPoint unitPoint_0)
        {
            ShapeParam = new RectangleParameter(unitPoint_0, UnitPoint.Empty);
        }

        public static RectangleTool GetRectangle(RectangleParameter rectangleParameter_0)
        {
            return new RectangleTool(rectangleParameter_0);
        }

        protected override IDrawObject CloneMembers()
        {
            RectangleParam.Status = 1;
            return GetRectangle(RectangleParam);
        }

        public override CommonEnums.eDrawObjectMouseDown GetMouseDownDrawingStatus()
        {
            if (PointToDraw == 0)
            {
                return CommonEnums.eDrawObjectMouseDown.Continue;
            }
            return CommonEnums.eDrawObjectMouseDown.DoneRepeatNew;
        }

        public override void DrawShapeDx(CanvasRenderTarget target, ICanvas canvas, Avalonia.Media.IBrush lineBrush, Avalonia.Media.IDashStyle strokeStyle, float strokeWidth)
        {
            Display.Instance.DrawConnectedPoints(target, lineBrush, strokeStyle, strokeWidth, ShapeParam.Points.ToList(), closed: true);
        }

        public override string GetInfoAsString()
        {
            return string.Format(CustomResourceManager.GetUIMessage("RECTANGLE") + " : " + CustomResourceManager.GetUIMessage("START_POINT") + "={0} : {1} | " + CustomResourceManager.GetUIMessage("END_POINT") + "={2} : {3} | " + CustomResourceManager.GetUIMessage("HEIGHT") + "= {4} | " + CustomResourceManager.GetUIMessage("WIDTH") + "= {5}", RectangleParam.StartPoint.X.RoundToThreePrecision().ToString(Thread.CurrentThread.CurrentUICulture), RectangleParam.StartPoint.Y.RoundToThreePrecision().ToString(Thread.CurrentThread.CurrentUICulture), RectangleParam.EndPoint.X.RoundToThreePrecision().ToString(Thread.CurrentThread.CurrentUICulture), RectangleParam.EndPoint.Y.RoundToThreePrecision().ToString(Thread.CurrentThread.CurrentUICulture), PointHelper.Distance(RectangleParam.FirstPoint, RectangleParam.EndPoint, bool_0: true).RoundToThreePrecision().ToString(Thread.CurrentThread.CurrentUICulture), PointHelper.Distance(RectangleParam.StartPoint, RectangleParam.FirstPoint, bool_0: true).RoundToThreePrecision().ToString(Thread.CurrentThread.CurrentUICulture));
        }

        public override RectangleF GetRectangle()
        {
            boundingRectangle = ScreenUtils.GetRect(RectangleParam.Points);
            return boundingRectangle;
        }

        public override Envelope GetEnvelope()
        {
            return ScreenUtils.smethod_4(RectangleParam.Points);
        }

        public override bool GetPointInShape(ICanvas canvas, UnitPoint point)
        {
            if (CircleHelper.PointInPoint(GetCenterPoint(), point, canvas.CoOrdinateSys.GetHitWidth()))
            {
                return true;
            }
            int num = 0;
            while (true)
            {
                if (num < ShapeParam.Points.Length)
                {
                    if (num < ShapeParam.Points.Length - 1)
                    {
                        if (LineHelper.IsPointInLine(ShapeParam.Points[num], ShapeParam.Points[num + 1], point, canvas.CoOrdinateSys.GetHitWidth()))
                        {
                            return true;
                        }
                    }
                    else if (LineHelper.IsPointInLine(ShapeParam.Points[num], ShapeParam.Points[0], point, canvas.CoOrdinateSys.GetHitWidth()))
                    {
                        break;
                    }
                    num++;
                    continue;
                }
                return false;
            }
            return true;
        }

        public override int IsHitPoint(ICanvas canvas, UnitPoint PointToCheck)
        {
            PointToEdit = -1;
            int num = 0;
            while (true)
            {
                if (num < ShapeParam.Points.Length)
                {
                    if (CircleHelper.CircleHitPoint(ShapeParam.Points[num], canvas.CoOrdinateSys.GetHitWidth(), PointToCheck))
                    {
                        break;
                    }
                    num++;
                    continue;
                }
                return PointToEdit;
            }
            if (num == 1)
            {
                PointToEdit = 4;
                return PointToEdit;
            }
            PointToEdit = num;
            return PointToEdit;
        }

        public override UnitPoint GetCenterPoint()
        {
            double num = 0.0;
            double num2 = 0.0;
            UnitPoint[] points = RectangleParam.Points;
            for (int i = 0; i < points.Length; i++)
            {
                UnitPoint unitPoint = points[i];
                num += unitPoint.X;
                num2 += unitPoint.Y;
            }
            return new UnitPoint(num / 4.0, num2 / 4.0);
        }

        public override Entity GetDXFEntity()
        {
            PolyLine polyLine = new("0", OperationMode.ToColorCode());
            polyLine.AddData(66, Convert.ToInt16(1));
            polyLine.AddData(10, 0f);
            polyLine.AddData(20, 0f);
            polyLine.AddData(30, 0f);
            polyLine.AddData(70, Convert.ToInt16(1));
            polyLine.AddData(40, 0f);
            polyLine.AddData(41, 0f);
            for (int i = 0; i < RectangleParam.Points.Length; i++)
            {
                Vertex vertex_ = new(RectangleParam.Points[i].XWhole, RectangleParam.Points[i].YWhole, "0");
                polyLine.AddVertex(vertex_);
            }
            return polyLine;
        }

        public override void GetGCodeEntity(StreamWriter sr, bool isCircle = false, BevelCuttingType bevelCutting = BevelCuttingType.Side)
        {
            for (int i = 1; i < RectangleParam.Points.Length; i++)
            {
                sr.WriteGcodeLine("G00 X" + RectangleParam.Points[i - 1].X + " Y" + RectangleParam.Points[i - 1].Y);
                sr.WriteGcodeLine("G01 X" + RectangleParam.Points[i].X + " Y" + RectangleParam.Points[i].Y);
            }
            sr.WriteGcodeLine("G00 X" + RectangleParam.Points[RectangleParam.Points.Length - 1].X + " Y" + RectangleParam.Points[RectangleParam.Points.Length - 1].Y);
            sr.WriteGcodeLine("G01 X" + RectangleParam.Points[0].X + " Y" + RectangleParam.Points[0].Y);
        }

        public override UnitPoint[] GetPolylinePoints(bool isAllPoints)
        {
            UnitPoint[] points = RectangleParam.Points;
            return new UnitPoint[5]
            {
                points[0],
                points[1],
                points[2],
                points[3],
                points[0]
            };
        }

        public override UnitPoint[] GetPolyLinePointsForDirection()
        {
            return GetPolylinePoints(isAllPoints: false);
        }

        public override IDrawObject Offset(double offsetBy, bool isInsideOffset, CloseShapeTool closeShape, bool canResolveLoops = true)
        {
            RectangleParameter rectangleParameter = OffsetHelper.OffsetRectangle(RectangleParam, offsetBy, isInsideOffset);
            if (rectangleParameter == null)
            {
                return null;
            }
            return ShapeFactory.CreateShape(CommonEnums.eShape.Rectangle, rectangleParameter);
        }

        public override UnitPoint GetNearestPointOnShape(UnitPoint referencePoint, CommonEnums.eNearestPointType type)
        {
            return GetPolyLine().GetNearestPointOnShape(referencePoint, type);
        }

        public override List<EndPointsInfo> GetEndPointsInfo()
        {
            UnitPoint[] points = RectangleParam.Points;
            List<EndPointsInfo> result = new();
            if (points == null || points.Length < 2)
            {
                return result;
            }

            for (int i = 0; i < points.Length; i++)
            {
                result.Add(new EndPointsInfo(points[i], points[(i + 1) % points.Length], CommonEnums.eShape.Line));
            }

            return result;
        }

        public override UnitPoint CenterOfGravity()
        {
            RectangleF rectangle = GetRectangle();
            return new UnitPoint(rectangle.Location.X + rectangle.Width / 2.0, rectangle.Location.Y + rectangle.Height / 2.0);
        }

        public override double Area()
        {
            RectangleF rectangle = GetRectangle();
            return rectangle.Width * rectangle.Height;
        }

        public override UnitPoint Minimum()
        {
            return new UnitPoint(RectangleParam.Points.Min((UnitPoint unitPoint_0) => unitPoint_0.XWhole), RectangleParam.Points.Min((UnitPoint unitPoint_0) => unitPoint_0.YWhole));
        }

        public override UnitPoint Maximum()
        {
            return new UnitPoint(RectangleParam.Points.Max((UnitPoint unitPoint_0) => unitPoint_0.XWhole), RectangleParam.Points.Max((UnitPoint unitPoint_0) => unitPoint_0.YWhole));
        }

        public override EntityObject GetNetDXFEntity()
        {
            Polyline3D polyline = new();
            UnitPoint[] points = RectangleParam.Points;
            for (int i = 0; i < points.Length; i++)
            {
                UnitPoint unitPoint = points[i];
                polyline.Vertexes.Add(new Vector3(unitPoint.XWhole, unitPoint.YWhole, 0.0));
            }
            polyline.Vertexes.Add(new Vector3(RectangleParam.Points[0].XWhole, RectangleParam.Points[0].YWhole, 0.0));
            polyline.Color = new AciColor(OperationMode.ToColorCode());
            return polyline;
        }

        protected override List<ISnapPoint> CalculateSnapPoints(CommonEnums.SnapPointMode snapPointMode, ICanvas canvas, SnapPointSettings snapPointSettings, UnitPoint mousePoint, IDrawObject newDrawingObject)
        {
            List<ISnapPoint> list = new();
            if (snapPointSettings.VertexSnapPointEnable)
            {
                UnitPoint[] points = RectangleParam.Points;
                foreach (UnitPoint unitPoint_ in points)
                {
                    list.Add(new VertextSnapPoint(this, unitPoint_));
                }
            }
            if (snapPointSettings.CenterSnapPointEnable)
            {
                UnitPoint centerPoint = GetCenterPoint();
                list.Add(new CenterSnapPoint(this, centerPoint));
            }
            if (snapPointSettings.MidPointSnapPointEnable)
            {
                List<UnitPoint> list2 = GetPolylinePoints(isAllPoints: true).Distinct().ToList();
                for (int j = 0; j < list2.Count; j++)
                {
                    int nextIndex = ShapeHelper.GetNextIndex(j, list2.Count);
                    UnitPoint unitPoint_2 = list2[j];
                    UnitPoint unitPoint_3 = list2[nextIndex];
                    UnitPoint unitPoint_4 = LineHelper.LineMidpoint(unitPoint_2, unitPoint_3);
                    if (snapPointMode == CommonEnums.SnapPointMode.Calculative)
                    {
                        list.Add(new MidPointSnapPoint(this, unitPoint_4));
                    }
                    else
                    {
                        list.Add(new VertextSnapPoint(this, unitPoint_4));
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
            UnitPoint[] points = RectangleParam.Points;
            foreach (UnitPoint unitPoint_ in points)
            {
                list.Add(new VertextSnapPoint(this, unitPoint_));
            }
            ShapeParam.AddNonCalculativeSnapPoints(CommonEnums.SnapPointType.VertexSnapPoint, list);
            list = new List<ISnapPoint>();
            UnitPoint centerPoint = GetCenterPoint();
            list.Add(new CenterSnapPoint(this, centerPoint));
            ShapeParam.AddNonCalculativeSnapPoints(CommonEnums.SnapPointType.CenterSnapPoint, list);
            List<UnitPoint> list2 = GetPolylinePoints(isAllPoints: true).Distinct().ToList();
            list = new List<ISnapPoint>();
            for (int j = 0; j < list2.Count; j++)
            {
                int nextIndex = ShapeHelper.GetNextIndex(j, list2.Count);
                UnitPoint unitPoint_2 = list2[j];
                UnitPoint unitPoint_3 = list2[nextIndex];
                UnitPoint unitPoint_4 = LineHelper.LineMidpoint(unitPoint_2, unitPoint_3);
                list.Add(new VertextSnapPoint(this, unitPoint_4));
            }
            ShapeParam.AddNonCalculativeSnapPoints(CommonEnums.SnapPointType.MidPointSnapPoint, list);
        }

    }
}
