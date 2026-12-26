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
using ProtoBuf;

namespace SteelsFab.CadCam.Shared.Core
{
    [ProtoContract(SkipConstructor = true)]
    internal class PolygonTool : IDrawObject
    {
        public PolygonParameter PolygonParam => (PolygonParameter)ShapeParam;

        public override CommonEnums.EShape ObjectType => CommonEnums.EShape.Polygon;

        public override int MaxDrawingPoints => PolygonParam.Sides;

        public override bool IsCloseShape => true;

        private PolygonTool(PolygonParameter polygonParameter)
        {
            ShapeParam = new PolygonParameter(polygonParameter);
        }

        public static PolygonTool GetPolygon(PolygonParameter polygonParameter0)
        {
            return new PolygonTool(polygonParameter0);
        }

        protected override IDrawObject CloneMembers()
        {
            return GetPolygon(PolygonParam);
        }

        public override CommonEnums.EDrawObjectMouseDown GetMouseDownDrawingStatus()
        {
            return PointToDraw != 0 ? CommonEnums.EDrawObjectMouseDown.DoneRepeatNew : CommonEnums.EDrawObjectMouseDown.Continue;
        }

        public override CommonEnums.EDrawObjectMouseDown OnMouseDown(ICanvas canvas, UnitPoint point)
        {
            CommonEnums.EDrawObjectMouseDown result = base.OnMouseDown(canvas, point);
            ArgumentNullException.ThrowIfNull(canvas);
            if (canvas.CommandType == CommonEnums.ECommandType.Draw)
            {
                PolygonParam.Radius = PointHelper.Distance(PolygonParam.CenterPoint, point);
                UpdatePolygonPoints(point);
            }
            return result;
        }

        public override void OnMouseMove(ICanvas canvas, UnitPoint point)
        {
            PolygonParam.CenterPoint = PolygonParam.PolygonPoints[^1];
            PolygonParam.Radius = PointHelper.Distance(PolygonParam.CenterPoint, point);
            PolygonParam.InclinedAngle = LineHelper.LineAngle(PolygonParam.CenterPoint, point);
            UpdatePolygonPoints(point);
        }

        private void UpdatePolygonPoints(UnitPoint unitPoint)
        {
            double[] array = new double[PolygonParam.Sides];
            double[] yCoordinates = new double[PolygonParam.Sides];
            double num = Math.PI * 2.0 / PolygonParam.Sides;
            double angleRadians = ConversionHelper.RadiansToDegrees(LineHelper.LineAngleR(PolygonParam.PolygonPoints[^1], unitPoint, 0.0)) * Math.PI / 180.0;
            PolygonParam.PolygonPoints.Clear();
            for (int i = 0; i < PolygonParam.Sides; i++)
            {
                array[i] = PolygonParam.CenterPoint.X + (PolygonParam.Radius * Math.Cos(angleRadians));
                yCoordinates[i] = PolygonParam.CenterPoint.Y + (PolygonParam.Radius * Math.Sin(angleRadians));
                angleRadians += num;
                UnitPoint item = new()
                {
                    X = array[i],
                    Y = yCoordinates[i]
                };
                PolygonParam.PolygonPoints.Add(item);
            }
            PolygonParam.PolygonPoints.Add(PolygonParam.CenterPoint);
        }

        public override void DrawShapeDx(CanvasRenderTarget target, ICanvas canvas, Avalonia.Media.IBrush lineBrush, Avalonia.Media.IDashStyle? strokeStyle, float strokeWidth)
        {
            PolygonParam.InclinedAngle = LineHelper.LineAngle(PolygonParam.CenterPoint, PolygonParam.PolygonPoints[0]);
            UpdatePolygonPoints(PolygonParam.PolygonPoints[0]);
            Display.DrawConnectedPoints(target, lineBrush, strokeStyle, strokeWidth, [.. PolygonParam.PolygonPoints.Take(PolygonParam.PolygonPoints.Count - 1)], closed: true);
        }

        public override string GetInfoAsString()
        {
            return string.Format(CultureInfo.CurrentCulture, CustomResourceManager.GetUIMessage("POLYGON") + " : " + CustomResourceManager.GetUIMessage("CENTER_POINT") + "={0} : {1} | " + CustomResourceManager.GetUIMessage("RADIUS") + "={2} | " + CustomResourceManager.GetUIMessage("SIDES") + "={3} ", PolygonParam.CenterPoint.X.RoundToThreePrecision().ToString(CultureInfo.CurrentCulture), PolygonParam.CenterPoint.Y.RoundToThreePrecision().ToString(CultureInfo.CurrentCulture), PolygonParam.Radius.RoundToThreePrecision().ToString(CultureInfo.CurrentCulture), PolygonParam.Sides.ToString(CultureInfo.CurrentCulture));
        }

        public override RectangleF GetRectangle()
        {
            return ScreenUtils.GetRect(PolygonParam.Points);
        }

        public override Envelope GetEnvelope()
        {
            return ScreenUtils.GetPointsEnvelope(PolygonParam.Points);
        }

        public override bool GetPointInShape(ICanvas canvas, UnitPoint point)
        {
            if (!GetBoundingRect().Contains(new PointF(point.XWhole, point.YWhole)))
            {
                return false;
            }
            ArgumentNullException.ThrowIfNull(canvas);
            if (CircleHelper.PointInPoint(PolygonParam.CenterPoint, point, canvas.CoOrdinateSys.GetHitWidth()))
            {
                return true;
            }
            int num = ShapeParam.Points.Length - 1;
            int segmentIndex = 0;
            while (true)
            {
                if (segmentIndex < num)
                {
                    if (LineHelper.IsPointInLine(ShapeParam.Points[segmentIndex], ShapeParam.Points[segmentIndex + 1], point, canvas.CoOrdinateSys.GetHitWidth()))
                    {
                        break;
                    }
                    segmentIndex++;
                    continue;
                }
                return LineHelper.IsPointInLine(ShapeParam.Points[^2], ShapeParam.Points[0], point, canvas.CoOrdinateSys.GetHitWidth());
            }
            return true;
        }

        public override int IsHitPoint(ICanvas canvas, UnitPoint pointToCheck)
        {
            PointToEdit = -1;
            int num = ShapeParam.Points.Length - 1;
            int pointToEdit = 0;
            while (true)
            {
                if (pointToEdit < num)
                {
                    ArgumentNullException.ThrowIfNull(canvas);
                    if (CircleHelper.PointInPoint(ShapeParam.Points[pointToEdit], pointToCheck, canvas.CoOrdinateSys.GetHitWidth()))
                    {
                        break;
                    }
                    pointToEdit++;
                    continue;
                }
                return PointToEdit;
            }
            PointToEdit = pointToEdit;
            return PointToEdit;
        }

        public override UnitPoint GetCenterPoint()
        {
            return PolygonParam.CenterPoint;
        }

        internal override Entity GetDXFEntity()
        {
            PolyLine polyLine = new("0", OperationMode.ToColorCode());
            int num = PolygonParam.Points.Length - 1;
            Vertex vertex;
            for (int i = 0; i < num; i++)
            {
                vertex = new Vertex(PolygonParam.Points[i].XWhole, PolygonParam.Points[i].YWhole, "0");
                polyLine.AddVertex(vertex);
            }
            vertex = new Vertex(PolygonParam.Points[0].XWhole, PolygonParam.Points[0].YWhole, "0");
            polyLine.AddVertex(vertex);
            return polyLine;
        }

        public override void GetGCodeEntity(StreamWriter sr, bool hasBevelLead = false, BevelCuttingType bevelCutting = BevelCuttingType.Side)
        {
            int num = PolygonParam.PolygonPoints.Count - 1;
            for (int i = 1; i < num; i++)
            {
                ArgumentNullException.ThrowIfNull(sr);
                sr.Write("G00 X" + PolygonParam.PolygonPoints[i - 1].X + " Y" + PolygonParam.PolygonPoints[i - 1].Y + " \n");
                sr.Write("G01 X" + PolygonParam.PolygonPoints[i].X + " Y" + PolygonParam.PolygonPoints[i].Y + " \n");
            }
            ArgumentNullException.ThrowIfNull(sr);
            sr.Write("G00 X" + PolygonParam.PolygonPoints[^2].X + " Y" + PolygonParam.PolygonPoints[^2].Y + " \n");
            sr.Write("G01 X" + PolygonParam.PolygonPoints[0].X + " Y" + PolygonParam.PolygonPoints[0].Y + " \n");
        }

        public override UnitPoint[] GetPolylinePoints(bool isAllPoints)
        {
            List<UnitPoint> list = [.. ShapeParam.Points];
            list.RemoveAt(list.Count - 1);
            list.Add(list.First());
            return [.. list];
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
            PolygonParam.CenterPoint = array[^1];
            PolygonParam.Radius = PointHelper.Distance(array[^1], array[0]);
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
            PolygonParam.CenterPoint = array[^1];
            PolygonParam.Radius = PointHelper.Distance(array[^1], array[0]);
        }

        public override IDrawObject? Offset(double offsetBy, bool isInsideOffset, CloseShapeTool closeShape, bool canResolveLoops = true)
        {
            PolygonParameter polygonParameter = OffsetHelper.OffsetPolygon(PolygonParam, offsetBy, isInsideOffset);
            return !(polygonParameter.Radius <= 0.0) ? ShapeFactory.CreateShape(CommonEnums.EShape.Polygon, polygonParameter) : null;
        }

        public override UnitPoint GetNearestPointOnShape(UnitPoint referencePoint, CommonEnums.ENearestPointType type)
        {
            return GetPolyLine().GetNearestPointOnShape(referencePoint, type);
        }

        public override List<EndPointsInfo> GetEndPointsInfo()
        {
            UnitPoint[] points = PolygonParam.Points;
            List<EndPointsInfo> result = [];
            if (points == null || points.Length < 3)
            {
                return result;
            }

            int vertexCount = points.Length - 1;
            for (int i = 0; i < vertexCount; i++)
            {
                result.Add(new EndPointsInfo(points[i], points[(i + 1) % vertexCount]));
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
            return new UnitPoint(PolygonParam.Points.Min(point => point.XWhole), PolygonParam.Points.Min(vertex => vertex.YWhole));
        }

        public override UnitPoint Maximum()
        {
            return new UnitPoint(PolygonParam.Points.Max(point => point.XWhole), PolygonParam.Points.Max(vertex => vertex.YWhole));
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

        protected override List<ISnapPoint> CalculateSnapPoints(CommonEnums.SnapPointMode snapPointMode, ICanvas? canvas, SnapPointSettings snapPointSettings, UnitPoint mousePoint, IDrawObject? newDrawingObject)
        {
            List<ISnapPoint> list = [];
            ArgumentNullException.ThrowIfNull(snapPointSettings);
            if (snapPointSettings.VertexSnapPointEnable)
            {
                IEnumerable<UnitPoint> enumerable = PolygonParam.Points.Take(PolygonParam.Points.Length - 1);
                foreach (UnitPoint otherUnitPoint in enumerable)
                {
                    VertexSnapPoint item = new(this, otherUnitPoint);
                    list.Add(item);
                }
            }
            if (snapPointSettings.CenterSnapPointEnable)
            {
                CenterSnapPoint centerSnapPoint = new(this, PolygonParam.CenterPoint);
                list.Add(centerSnapPoint);
            }
            if (snapPointSettings.MidPointSnapPointEnable)
            {
                List<UnitPoint> unitPoints = [.. PolygonParam.Points.Take(PolygonParam.Points.Length - 1)];
                for (int i = 0; i < unitPoints.Count; i++)
                {
                    int nextIndex = ShapeHelper.GetNextIndex(i, unitPoints.Count);
                    UnitPoint firstUnitPoint = unitPoints[i];
                    UnitPoint secondUnitPoint = unitPoints[nextIndex];
                    UnitPoint thirdUnitPoint = LineHelper.LineMidpoint(firstUnitPoint, secondUnitPoint);
                    if (snapPointMode == CommonEnums.SnapPointMode.Calculative)
                    {
                        list.Add(new MidPointSnapPoint(this, thirdUnitPoint));
                    }
                    else
                    {
                        list.Add(new VertexSnapPoint(this, thirdUnitPoint));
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
            IEnumerable<UnitPoint> enumerable = PolygonParam.Points.Take(PolygonParam.Points.Length - 1);
            foreach (UnitPoint unitPoint in enumerable)
            {
                VertexSnapPoint item = new(this, unitPoint);
                list.Add(item);
            }
            ShapeParam.AddNonCalculativeSnapPoints(CommonEnums.SnapPointType.VertexSnapPoint, list);
            list = [];
            CenterSnapPoint centerSnapPoint = new(this, PolygonParam.CenterPoint);
            list.Add(centerSnapPoint);
            ShapeParam.AddNonCalculativeSnapPoints(CommonEnums.SnapPointType.CenterSnapPoint, list);
            List<UnitPoint> unitPoints = [.. PolygonParam.Points.Take(PolygonParam.Points.Length - 1)];
            list = [];
            for (int i = 0; i < unitPoints.Count; i++)
            {
                int nextIndex = ShapeHelper.GetNextIndex(i, unitPoints.Count);
                UnitPoint firstUnitPoint = unitPoints[i];
                UnitPoint secondUnitPoint = unitPoints[nextIndex];
                UnitPoint otherUnitPoint = LineHelper.LineMidpoint(firstUnitPoint, secondUnitPoint);
                list.Add(new VertexSnapPoint(this, otherUnitPoint));
            }
            ShapeParam.AddNonCalculativeSnapPoints(CommonEnums.SnapPointType.MidPointSnapPoint, list);
        }

    }
}
