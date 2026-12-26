using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.CAM.ImportExport;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.ImportExport;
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
    internal partial class PolyLineTool : IDrawObject
    {
        public PolyLineParameter PolyLineParam => (PolyLineParameter)ShapeParam;

        public override CommonEnums.EShape ObjectType => CommonEnums.EShape.PolyLine;

        public override int MaxDrawingPoints => -1;

        public override bool IsCloseShape => false;

        public UnitPoint Center
        {
            get
            {
                if (PolyLineParam.Points.Length == 0)
                {
                    return UnitPoint.Empty;
                }

                double num = 0.0;
                double y = 0.0;
                for (int i = 0; i < PolyLineParam.Points.Length; i++)
                {
                    num += PolyLineParam.Points[i].X;
                    y += PolyLineParam.Points[i].Y;
                }
                return new UnitPoint(num / PolyLineParam.Points.Length, y / PolyLineParam.Points.Length);
            }
        }

        private PolyLineTool(PolyLineParameter polyLineParameter)
        {
            ShapeParam = new PolyLineParameter(polyLineParameter);
        }

        private PolyLineTool(UnitPoint[] points)
        {
            ShapeParam = new PolyLineParameter(points);
        }

        public static PolyLineTool GetPolyLine(PolyLineParameter polyLineParameter)
        {
            return new PolyLineTool(polyLineParameter);
        }

        public static PolyLineTool GetPolyLine(UnitPoint[] unitPoints)
        {
            return new PolyLineTool(unitPoints);
        }

        protected override IDrawObject CloneMembers()
        {
            return GetPolyLine(PolyLineParam);
        }

        public override CommonEnums.EDrawObjectMouseDown GetMouseDownDrawingStatus()
        {
            return CommonEnums.EDrawObjectMouseDown.Continue;
        }

        public override void DrawShapeDx(CanvasRenderTarget target, ICanvas canvas, Avalonia.Media.IBrush lineBrush, Avalonia.Media.IDashStyle? strokeStyle, float strokeWidth)
        {
            Display.DrawConnectedPoints(target, lineBrush, strokeStyle, strokeWidth, PolyLineParam.PolylinePoints, closed: false);
        }

        public override void OnKeyDown(ICanvas canvas, Avalonia.Input.Key key)
        {
            if (key == Avalonia.Input.Key.Enter)
            {
                IsSelected = false;
                PolyLineParam.PolylinePoints.RemoveAt(PolyLineParam.PolylinePoints.Count - 1);
                ArgumentNullException.ThrowIfNull(canvas);
                canvas.DataModel.AddObject(canvas.DataModel.ActiveLayer, this);
            }
        }

        public override string GetInfoAsString()
        {
            string text = CustomResourceManager.GetUIMessage("POLY_LINE") + ":";
            for (int i = 0; i < PolyLineParam.PolylinePoints.Count; i++)
            {
                text += string.Format(CultureInfo.CurrentCulture, CustomResourceManager.GetUIMessage("POINT") + i + "={0} : {1} ", PolyLineParam.PolylinePoints[i].X.RoundToThreePrecision().ToString(CultureInfo.CurrentCulture), PolyLineParam.PolylinePoints[i].Y.RoundToThreePrecision().ToString(CultureInfo.CurrentCulture));
            }
            return text;
        }

        public string GetPointInfoAsString()
        {
            string text = CustomResourceManager.GetUIMessage("POLY_LINE") + ":";
            List<UnitPoint> list = [.. PolyLineParam.PolylinePoints];
            if (list.Count > 2)
            {
                list.Clear();
                list.Add(PolyLineParam.PolylinePoints.First());
                list.Add(PolyLineParam.PolylinePoints[^2]);
            }
            for (int i = 0; i < list.Count; i++)
            {
                text += string.Format(CultureInfo.CurrentCulture, CustomResourceManager.GetUIMessage("POINT") + i + "={0} : {1} ", list[i].X.RoundToThreePrecision().ToString(CultureInfo.CurrentCulture), list[i].Y.RoundToThreePrecision().ToString(CultureInfo.CurrentCulture));
            }
            return text;
        }

        public override RectangleF GetRectangle()
        {
            return ScreenUtils.GetRect(PolyLineParam.Points);
        }

        public override Envelope GetEnvelope()
        {
            return ScreenUtils.GetPointsEnvelope(PolyLineParam.Points);
        }

        public override bool GetPointInShape(ICanvas canvas, UnitPoint point)
        {
            bool result = false;
            int num = PolyLineParam.PolylinePoints.Count - 1;
            ArgumentNullException.ThrowIfNull(canvas);
            double hitWidth = canvas.CoOrdinateSys.GetHitWidth();
            for (int i = 0; i < num; i++)
            {
                if (LineHelper.IsPointInLine(PolyLineParam.PolylinePoints[i], PolyLineParam.PolylinePoints[i + 1], point, hitWidth))
                {
                    result = true;
                    break;
                }
            }
            return result;
        }

        public override int IsHitPoint(ICanvas canvas, UnitPoint pointToCheck)
        {
            PointToEdit = -1;
            int num = 0;
            while (true)
            {
                if (num < PolyLineParam.PolylinePoints.Count)
                {
                    ArgumentNullException.ThrowIfNull(canvas);
                    if (CircleHelper.CircleHitPoint(PolyLineParam.PolylinePoints[num], canvas.CoOrdinateSys.GetHitWidth(), pointToCheck))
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
            double num = 0.0;
            double y = 0.0;
            UnitPoint[] points = PolyLineParam.Points;
            if (points.Length == 0)
            {
                return UnitPoint.Empty;
            }

            for (int i = 0; i < points.Length; i++)
            {
                num += points[i].X;
                y += points[i].Y;
            }
            return new UnitPoint(num / points.Length, y / points.Length);
        }

        internal override Entity GetDXFEntity()
        {
            PolyLine polyLine = new("0", OperationMode.ToColorCode());
            polyLine.AddData(66, Convert.ToInt16(1));
            polyLine.AddData(10, 0f);
            polyLine.AddData(20, 0f);
            polyLine.AddData(30, 0f);
            IEnumerable<UnitPoint> vertices = GetDxfVertices(out bool closed);
            polyLine.AddData(70, (short)(PolyLine.ContinuousLinetypeFlag | (closed ? PolyLine.ClosedFlag : 0)));
            polyLine.AddData(40, 0f);
            polyLine.AddData(41, 0f);
            foreach (UnitPoint point in vertices)
            {
                polyLine.AddVertex(point.XWhole, point.YWhole);
            }

            return polyLine;
        }

        public override void GetGCodeEntity(StreamWriter sr, bool hasBevelLead = false, BevelCuttingType bevelCutting = BevelCuttingType.Side)
        {
            UnitPoint[] points = PolyLineParam.Points;
            UnitPoint[] array = points;
            for (int i = 0; i < array.Length; i++)
            {
                UnitPoint unitPoint = array[i];
                sr.WriteGcodeLine("G01 X" + Math.Round(unitPoint.X, 1) + " Y" + Math.Round(unitPoint.Y, 1));
            }
        }

        public override UnitPoint[] GetPolylinePoints(bool isAllPoints)
        {
            return ShapeParam.Points;
        }

        public override UnitPoint[] GetPolyLinePointsForDirection()
        {
            return GetPolylinePoints(isAllPoints: false);
        }

        public override IDrawObject? Offset(double offsetBy, bool isInsideOffset, CloseShapeTool closeShape, bool canResolveLoops = true)
        {
            UnitPoint[] points = PolyLineParam.Points;
            List<LineParameter> list = [];
            for (int i = 1; i < points.Length; i++)
            {
                UnitPoint firstUnitPoint = points[i - 1];
                UnitPoint unitPoint = points[i];
                LineParameter item = OffsetHelper.OffsetLine(firstUnitPoint, unitPoint, offsetBy, isInsideOffset, closeShape);
                list.Add(item);
            }
            int num = list.Count - 1;
            for (int i = 0; i < num; i++)
            {
                LineParameter line = list[i];
                LineParameter otherLine = list[i + 1];
                OffsetHelper.MeetLines(ref line, ref otherLine, changeLine1StartPoint: false, changeLine2StartPoint: true);
            }
            if (points[0].IsConnected(points.Last()))
            {
                LineParameter secondLine = list.Last();
                LineParameter thirdLine = list[0];
                OffsetHelper.MeetLines(ref secondLine, ref thirdLine, changeLine1StartPoint: false, changeLine2StartPoint: true);
            }
            List<UnitPoint> unitPoints = [];
            for (int i = 0; i <= num; i++)
            {
                unitPoints.Add(list[i].StartPoint);
            }
            unitPoints.Add(list[num].EndPoint);
            PolyLineParameter shapeParam = new([.. unitPoints]);
            return ShapeFactory.CreateShape(CommonEnums.EShape.PolyLine, shapeParam);
        }

        public override double Area()
        {
            int count = PolyLineParam.PolylinePoints.Count;
            double num = 0.0;
            for (int i = 0; i < count; i++)
            {
                int index = (i + 1) % PolyLineParam.PolylinePoints.Count;
                num += PolyLineParam.PolylinePoints[i].X * PolyLineParam.PolylinePoints[index].Y;
                num -= PolyLineParam.PolylinePoints[i].Y * PolyLineParam.PolylinePoints[index].X;
            }
            num /= 2.0;
            return !(num < 0.0) ? num : 0.0 - num;
        }

        public override UnitPoint Minimum()
        {
            return PolyLineParam.Points.Length == 0
                ? UnitPoint.Empty
                : new UnitPoint(PolyLineParam.Points.Min(point => point.XWhole), PolyLineParam.Points.Min(vertex => vertex.YWhole));
        }

        public override UnitPoint Maximum()
        {
            return PolyLineParam.Points.Length == 0
                ? UnitPoint.Empty
                : new UnitPoint(PolyLineParam.Points.Max(point => point.XWhole), PolyLineParam.Points.Max(vertex => vertex.YWhole));
        }

        public override UnitPoint CenterOfGravity()
        {
            double num = 0.0;
            double centroidY = 0.0;
            int count = PolyLineParam.PolylinePoints.Count;
            if (count == 0)
            {
                return UnitPoint.Empty;
            }

            double crossProduct;
            for (int i = 0; i < count; i++)
            {
                int index = (i + 1) % count;
                crossProduct = (PolyLineParam.PolylinePoints[i].X * PolyLineParam.PolylinePoints[index].Y) - (PolyLineParam.PolylinePoints[index].X * PolyLineParam.PolylinePoints[i].Y);
                num += (PolyLineParam.PolylinePoints[i].X + PolyLineParam.PolylinePoints[index].X) * crossProduct;
                centroidY += (PolyLineParam.PolylinePoints[i].Y + PolyLineParam.PolylinePoints[index].Y) * crossProduct;
            }
            double area = Area();
            if (!double.IsFinite(area) || area <= double.Epsilon)
            {
                return Center;
            }

            area *= 6.0;
            crossProduct = 1.0 / area;
            num *= crossProduct;
            centroidY *= crossProduct;
            num = Math.Abs(num);
            centroidY = Math.Abs(centroidY);
            return new UnitPoint(num, centroidY);
        }

        public override void GetLXDEntity(List<LXDEntity> list, UnitPoint pointOnShape)
        {
            UnitPoint[] points = PolyLineParam.Points;
            UnitPoint[] array = points;
            foreach (UnitPoint unitPoint in array)
            {
                LXDEntity lXDEntity = new(CommonEnums.EShape.Point);
                lXDEntity.AddCordinate(unitPoint);
                ArgumentNullException.ThrowIfNull(list);
                list.Add(lXDEntity);
            }
        }

        public override UnitPoint GetNearestPointOnShape(UnitPoint referencePoint, CommonEnums.ENearestPointType type)
        {
            List<UnitPoint> list = [];
            for (int i = 0; i < PolyLineParam.PolylinePoints.Count - 1; i++)
            {
                list.Add(LineHelper.LineMidpoint(PolyLineParam.PolylinePoints[i], PolyLineParam.PolylinePoints[i + 1]));
            }
            return PointHelper.GetNearestPoint(referencePoint, list);
        }

        public override List<EndPointsInfo> GetEndPointsInfo()
        {
            List<EndPointsInfo> list = [];
            for (int i = 0; i < PolyLineParam.PolylinePoints.Count - 1; i++)
            {
                list.Add(new EndPointsInfo(PolyLineParam.PolylinePoints[i], PolyLineParam.PolylinePoints[i + 1]));
            }
            return list;
        }

        public static List<IDrawObject> GetLines(IEnumerable<UnitPoint> items)
        {
            return GetLines([.. items]);
        }

        public static List<IDrawObject> GetLines(UnitPoint[] unitPoints)
        {
            List<IDrawObject> list = [];
            ArgumentNullException.ThrowIfNull(unitPoints);
            if (unitPoints.Length < 2)
            {
                return list;
            }
            for (int i = 1; i < unitPoints.Length; i++)
            {
                list.Add(ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(unitPoints[i - 1], unitPoints[i])));
            }
            return list;
        }

        public static List<IDrawObject> GetLines(UnitPoint[] unitPoints, bool skipDuplicates)
        {
            List<IDrawObject> lines = GetLines(unitPoints);
            UnitPoint p = unitPoints.Last();
            UnitPoint unitPoint = unitPoints.First();
            if (skipDuplicates && !p.IsEqual(unitPoint))
            {
                lines.Add(ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(p, unitPoint)));
            }
            return lines;
        }

        public override EntityObject GetNetDXFEntity()
        {
            IEnumerable<UnitPoint> vertices = GetDxfVertices(out bool closed);
            return new Polyline2D(vertices.Select(DxfGeometry.ToVector), closed)
            {
                Color = new AciColor(OperationMode.ToColorCode())
            };
        }

        private IEnumerable<UnitPoint> GetDxfVertices(out bool closed)
        {
            List<UnitPoint> points = PolyLineParam.PolylinePoints;
            closed = points.Count > 2 && points[0].IsConnected(points[^1]);
            return closed ? points.Take(points.Count - 1) : points;
        }

        protected override List<ISnapPoint> CalculateSnapPoints(CommonEnums.SnapPointMode snapPointMode, ICanvas? canvas, SnapPointSettings snapPointSettings, UnitPoint mousePoint, IDrawObject? newDrawingObject)
        {
            List<ISnapPoint> list = [];
            ArgumentNullException.ThrowIfNull(snapPointSettings);
            if (snapPointSettings.VertexSnapPointEnable)
            {
                if (snapPointMode == CommonEnums.SnapPointMode.Calculative)
                {
                    list.Add(new VertexSnapPoint(this, PolyLineParam.Points.First()));
                    list.Add(new VertexSnapPoint(this, PolyLineParam.Points.Last()));
                }
                else
                {
                    UnitPoint[] points = PolyLineParam.Points;
                    foreach (UnitPoint point in points)
                    {
                        list.Add(new VertexSnapPoint(this, point));
                    }
                }
            }
            if (snapPointSettings.MidPointSnapPointEnable)
            {
                List<UnitPoint> unitPoints = [.. GetPolylinePoints(isAllPoints: true).Distinct()];
                for (int j = 0; j < unitPoints.Count - 1; j++)
                {
                    int nextIndex = ShapeHelper.GetNextIndex(j, unitPoints.Count);
                    UnitPoint otherUnitPoint = LineHelper.LineMidpoint(unitPoints[j], unitPoints[nextIndex]);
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
            UnitPoint[] points = PolyLineParam.Points;
            foreach (UnitPoint point in points)
            {
                list.Add(new VertexSnapPoint(this, point));
            }
            ShapeParam.AddNonCalculativeSnapPoints(CommonEnums.SnapPointType.VertexSnapPoint, list);
            List<UnitPoint> unitPoints = [.. GetPolylinePoints(isAllPoints: true).Distinct()];
            list = [];
            for (int j = 0; j < unitPoints.Count - 1; j++)
            {
                int nextIndex = ShapeHelper.GetNextIndex(j, unitPoints.Count);
                UnitPoint unitPoint = LineHelper.LineMidpoint(unitPoints[j], unitPoints[nextIndex]);
                list.Add(new VertexSnapPoint(this, unitPoint));
            }
            ShapeParam.AddNonCalculativeSnapPoints(CommonEnums.SnapPointType.MidPointSnapPoint, list);
        }
    }
}
