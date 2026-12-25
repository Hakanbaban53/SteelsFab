using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.Rendering;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System;
using System.Globalization;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using SteelsFab.CommonResources;
using netDxf;
using netDxf.Entities;
using SteelsFab.CadCam.Shared.DXFLibrary;

namespace SteelsFab.CadCam.Shared.Core
{
    internal partial class RectangleTool : IDrawObject
    {
        public RectangleParameter RectangleParam => (RectangleParameter)ShapeParam;

        public override CommonEnums.EShape ObjectType => CommonEnums.EShape.Rectangle;

        public override int MaxDrawingPoints => 2;

        public override bool IsCloseShape => true;

        private RectangleTool(RectangleParameter rectangleParameter_0)
        {
            ShapeParam = new RectangleParameter(rectangleParameter_0);
        }

        public static RectangleTool GetRectangle(RectangleParameter rectangleParameter0)
        {
            return new RectangleTool(rectangleParameter0);
        }

        protected override IDrawObject CloneMembers()
        {
            RectangleParam.Status = 1;
            return GetRectangle(RectangleParam);
        }

        public override CommonEnums.EDrawObjectMouseDown GetMouseDownDrawingStatus()
        {
            return PointToDraw == 0 ? CommonEnums.EDrawObjectMouseDown.Continue : CommonEnums.EDrawObjectMouseDown.DoneRepeatNew;
        }

        public override void DrawShapeDx(CanvasRenderTarget target, ICanvas canvas, Avalonia.Media.IBrush lineBrush, Avalonia.Media.IDashStyle? strokeStyle, float strokeWidth)
        {
            Display.DrawConnectedPoints(target, lineBrush, strokeStyle, strokeWidth, [.. ShapeParam.Points], closed: true);
        }

        public override string GetInfoAsString()
        {
            return string.Format(CultureInfo.CurrentCulture, CustomResourceManager.GetUIMessage("RECTANGLE") + " : " + CustomResourceManager.GetUIMessage("START_POINT") + "={0} : {1} | " + CustomResourceManager.GetUIMessage("END_POINT") + "={2} : {3} | " + CustomResourceManager.GetUIMessage("HEIGHT") + "= {4} | " + CustomResourceManager.GetUIMessage("WIDTH") + "= {5}", RectangleParam.StartPoint.X.RoundToThreePrecision().ToString(CultureInfo.CurrentCulture), RectangleParam.StartPoint.Y.RoundToThreePrecision().ToString(CultureInfo.CurrentCulture), RectangleParam.EndPoint.X.RoundToThreePrecision().ToString(CultureInfo.CurrentCulture), RectangleParam.EndPoint.Y.RoundToThreePrecision().ToString(CultureInfo.CurrentCulture), PointHelper.Distance(RectangleParam.FirstPoint, RectangleParam.EndPoint, bool0: true).RoundToThreePrecision().ToString(CultureInfo.CurrentCulture), PointHelper.Distance(RectangleParam.StartPoint, RectangleParam.FirstPoint, bool0: true).RoundToThreePrecision().ToString(CultureInfo.CurrentCulture));
        }

        public override RectangleF GetRectangle()
        {
            boundingRectangle = ScreenUtils.GetRect(RectangleParam.Points);
            return boundingRectangle;
        }

        public override Envelope GetEnvelope()
        {
            return ScreenUtils.Smethod_4(RectangleParam.Points);
        }

        public override bool GetPointInShape(ICanvas canvas, UnitPoint point)
        {
            ArgumentNullException.ThrowIfNull(canvas);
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

        public override int IsHitPoint(ICanvas canvas, UnitPoint pointToCheck)
        {
            PointToEdit = -1;
            int num = 0;
            while (true)
            {
                if (num < ShapeParam.Points.Length)
                {
                    ArgumentNullException.ThrowIfNull(canvas);
                    if (CircleHelper.CircleHitPoint(ShapeParam.Points[num], canvas.CoOrdinateSys.GetHitWidth(), pointToCheck))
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
            double y = 0.0;
            UnitPoint[] points = RectangleParam.Points;
            for (int i = 0; i < points.Length; i++)
            {
                UnitPoint unitPoint = points[i];
                num += unitPoint.X;
                y += unitPoint.Y;
            }
            return new UnitPoint(num / 4.0, y / 4.0);
        }

        internal override Entity GetDXFEntity()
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

        public override void GetGCodeEntity(StreamWriter sr, bool hasBevelLead = false, BevelCuttingType bevelCutting = BevelCuttingType.Side)
        {
            for (int i = 1; i < RectangleParam.Points.Length; i++)
            {
                sr.WriteGcodeLine("G00 X" + RectangleParam.Points[i - 1].X + " Y" + RectangleParam.Points[i - 1].Y);
                sr.WriteGcodeLine("G01 X" + RectangleParam.Points[i].X + " Y" + RectangleParam.Points[i].Y);
            }
            sr.WriteGcodeLine("G00 X" + RectangleParam.Points[^1].X + " Y" + RectangleParam.Points[^1].Y);
            sr.WriteGcodeLine("G01 X" + RectangleParam.Points[0].X + " Y" + RectangleParam.Points[0].Y);
        }

        public override UnitPoint[] GetPolylinePoints(bool isAllPoints)
        {
            UnitPoint[] points = RectangleParam.Points;
            return
            [
                points[0],
                points[1],
                points[2],
                points[3],
                points[0]
            ];
        }

        public override UnitPoint[] GetPolyLinePointsForDirection()
        {
            return GetPolylinePoints(isAllPoints: false);
        }

        public override IDrawObject? Offset(double offsetBy, bool isInsideOffset, CloseShapeTool closeShape, bool canResolveLoops = true)
        {
            RectangleParameter? rectangleParameter = OffsetHelper.OffsetRectangle(RectangleParam, offsetBy, isInsideOffset);
            return rectangleParameter == null ? null : ShapeFactory.CreateShape(CommonEnums.EShape.Rectangle, rectangleParameter);
        }

        public override UnitPoint GetNearestPointOnShape(UnitPoint referencePoint, CommonEnums.ENearestPointType type)
        {
            return GetPolyLine().GetNearestPointOnShape(referencePoint, type);
        }

        public override List<EndPointsInfo> GetEndPointsInfo()
        {
            UnitPoint[] points = RectangleParam.Points;
            List<EndPointsInfo> result = [];
            if (points == null || points.Length < 2)
            {
                return result;
            }

            for (int i = 0; i < points.Length; i++)
            {
                result.Add(new EndPointsInfo(points[i], points[(i + 1) % points.Length]));
            }

            return result;
        }

        public override UnitPoint CenterOfGravity()
        {
            RectangleF rectangle = GetRectangle();
            return new UnitPoint(rectangle.Location.X + (rectangle.Width / 2.0), rectangle.Location.Y + (rectangle.Height / 2.0));
        }

        public override double Area()
        {
            RectangleF rectangle = GetRectangle();
            return rectangle.Width * rectangle.Height;
        }

        public override UnitPoint Minimum()
        {
            return new UnitPoint(RectangleParam.Points.Min(unitPoint_0 => unitPoint_0.XWhole), RectangleParam.Points.Min(unitPoint_0 => unitPoint_0.YWhole));
        }

        public override UnitPoint Maximum()
        {
            return new UnitPoint(RectangleParam.Points.Max(unitPoint_0 => unitPoint_0.XWhole), RectangleParam.Points.Max(unitPoint_0 => unitPoint_0.YWhole));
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

        protected override List<ISnapPoint> CalculateSnapPoints(CommonEnums.SnapPointMode snapPointMode, ICanvas? canvas, SnapPointSettings snapPointSettings, UnitPoint mousePoint, IDrawObject? newDrawingObject)
        {
            List<ISnapPoint> list = [];
            ArgumentNullException.ThrowIfNull(snapPointSettings);
            if (snapPointSettings.VertexSnapPointEnable)
            {
                UnitPoint[] points = RectangleParam.Points;
                foreach (UnitPoint unitPoint_ in points)
                {
                    list.Add(new VertexSnapPoint(this, unitPoint_));
                }
            }
            if (snapPointSettings.CenterSnapPointEnable)
            {
                UnitPoint centerPoint = GetCenterPoint();
                list.Add(new CenterSnapPoint(this, centerPoint));
            }
            if (snapPointSettings.MidPointSnapPointEnable)
            {
                List<UnitPoint> unitPoints = [.. GetPolylinePoints(isAllPoints: true).Distinct()];
                for (int j = 0; j < unitPoints.Count; j++)
                {
                    int nextIndex = ShapeHelper.GetNextIndex(j, unitPoints.Count);
                    UnitPoint firstUnitPoint = unitPoints[j];
                    UnitPoint secondUnitPoint = unitPoints[nextIndex];
                    UnitPoint otherUnitPoint = LineHelper.LineMidpoint(firstUnitPoint, secondUnitPoint);
                    if (snapPointMode == CommonEnums.SnapPointMode.Calculative)
                    {
                        list.Add(new MidPointSnapPoint(this, otherUnitPoint));
                    }
                    else
                    {
                        list.Add(new VertexSnapPoint(this, otherUnitPoint));
                    }
                }
            }
            if (snapPointMode == CommonEnums.SnapPointMode.Calculative && snapPointSettings.SnapPointEnable)
            {
                if (snapPointSettings.PerpendicularSnapPointEnable)
                {
                    UnitPoint unitPoint = SnapPointHelper.FindPerpendicularSnap(canvas, newDrawingObject, this, mousePoint);
                    if (unitPoint != UnitPoint.Empty)
                    {
                        list.Add(new PerpendicularSnapPoint(this, unitPoint));
                    }
                }
                if (snapPointSettings.NearestSnapPointEnable)
                {
                    UnitPoint directionalSnap = SnapPointHelper.FindDirectionalSnap(canvas, newDrawingObject, this);
                    if (directionalSnap != UnitPoint.Empty)
                    {
                        list.Add(new NearestSnapPoint(this, directionalSnap));
                    }
                }
                if (snapPointSettings.IntersectSnapPointEnable && canvas?.DataModel.ActiveDrawingObjects.Count >= 2)
                {
                    list.AddRange(CalculateIntersectingSnapPoints(canvas, mousePoint));
                }
            }
            return list;
        }

        protected override void NonCalculativeSnapPoints(ICanvas? canvas, SnapPointSettings snapPointSettings, UnitPoint mousePoint, IDrawObject? newDrawingObject)
        {
            List<ISnapPoint> list = [];
            UnitPoint[] points = RectangleParam.Points;
            foreach (UnitPoint unitPoint_ in points)
            {
                list.Add(new VertexSnapPoint(this, unitPoint_));
            }
            ShapeParam.AddNonCalculativeSnapPoints(CommonEnums.SnapPointType.VertexSnapPoint, list);
            list = [];
            UnitPoint centerPoint = GetCenterPoint();
            list.Add(new CenterSnapPoint(this, centerPoint));
            ShapeParam.AddNonCalculativeSnapPoints(CommonEnums.SnapPointType.CenterSnapPoint, list);
            List<UnitPoint> unitPoints = [.. GetPolylinePoints(isAllPoints: true).Distinct()];
            list = [];
            for (int j = 0; j < unitPoints.Count; j++)
            {
                int nextIndex = ShapeHelper.GetNextIndex(j, unitPoints.Count);
                UnitPoint firstUnitPoint = unitPoints[j];
                UnitPoint secondUnitPoint = unitPoints[nextIndex];
                UnitPoint unitPoint = LineHelper.LineMidpoint(firstUnitPoint, secondUnitPoint);
                list.Add(new VertexSnapPoint(this, unitPoint));
            }
            ShapeParam.AddNonCalculativeSnapPoints(CommonEnums.SnapPointType.MidPointSnapPoint, list);
        }

    }
}
