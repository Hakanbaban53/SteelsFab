using SteelsCAM.CadCam.CAM.Bevel;
using SteelsCAM.CadCam.Shared.Rendering;
using SteelsCAM.CadCam.Shared.ShapeHelpers;
using System;
using System.Globalization;
using System.Collections.Generic;
using System.IO;
using SteelsCAM.CommonResources;
using netDxf;
using netDxf.Entities;
using SteelsCAM.CadCam.Shared.DXFLibrary;
using ProtoBuf;
using Avalonia;

namespace SteelsCAM.CadCam.Shared.Core
{
    [Serializable]
    [ProtoContract(SkipConstructor = true)]
    internal class PointTool : IDrawObject
    {
        private readonly double pointRadius = Configuration.GetConfiguration().PointRadius;

        private readonly bool isPointAsLine;

        public PointParameter PointParam => (PointParameter)ShapeParam;

        public override bool IsCloseShape => true;

        public override CommonEnums.eShape ObjectType => CommonEnums.eShape.Point;

        public override int MaxDrawingPoints => 1;

        public PointTool(PointParameter pointParameter0)
        {
            isPointAsLine = pointRadius <= CommonConstants.MMScan * 0.3;
            ShapeParam = new PointParameter(pointParameter0);
        }

        public static PointTool GetPoint(PointParameter pointParameter0)
        {
            return new PointTool(pointParameter0);
        }

        public IDrawObject GetIDrawForCAM()
        {
            CommonEnums.eOperationMode mode = OperationMode.Mode;
            IDrawObject drawObject = (!isPointAsLine) ? ShapeFactory.CreateShape(CommonEnums.eShape.Circle, new CircleParameter(PointParam.Point, pointRadius)) : ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(PointParam.Point.XWhole - pointRadius, PointParam.Point.YWhole), new UnitPoint(PointParam.Point.XWhole + pointRadius, PointParam.Point.YWhole)));
            drawObject.ObjectTypePresentingFor = CommonEnums.eShape.Point;
            drawObject.OperationMode.Mode = mode;
            return drawObject;
        }

        public override List<EndPointsInfo> GetEndPointsInfo()
        {
            return [];
        }

        protected override IDrawObject CloneMembers()
        {
            return new PointTool(PointParam);
        }

        public override CommonEnums.eDrawObjectMouseDown GetMouseDownDrawingStatus()
        {
            return CommonEnums.eDrawObjectMouseDown.DoneRepeatNew;
        }

        public override void DrawShapeDx(CanvasRenderTarget target, ICanvas canvas, Avalonia.Media.IBrush lineBrush, Avalonia.Media.IDashStyle? strokeStyle, float strokeWidth)
        {
            if (isPointAsLine)
            {
                UnitPoint unitPoint_ = new(PointParam.Point.XWhole - pointRadius, PointParam.Point.YWhole);
                UnitPoint unitPoint_2 = new(PointParam.Point.XWhole + pointRadius, PointParam.Point.YWhole);
                Display.DrawLine(target, lineBrush, strokeStyle, strokeWidth, unitPoint_, unitPoint_2);
                return;
            }
            Avalonia.Point center = CanvasContour.ToContourPoint(PointParam.Point);
            Rect bounds = new(center.X - pointRadius, center.Y - pointRadius, pointRadius * 2, pointRadius * 2);
            ArgumentNullException.ThrowIfNull(target);
            target.DrawAvaloniaLayer(bounds,
                context => context.DrawEllipse(lineBrush, null, center, pointRadius, pointRadius), Avalonia.Media.EdgeMode.Antialias);
        }

        public override string GetInfoAsString()
        {
            return string.Format(CultureInfo.CurrentCulture, "{0}: X= {1} ,Y= {2}", CustomResourceManager.GetUIMessage("POINT"), PointParam.X.RoundToThreePrecision().ToString(CultureInfo.CurrentCulture), PointParam.Y.RoundToThreePrecision().ToString(CultureInfo.CurrentCulture));
        }

        public override SteelsCAM.CadCam.Shared.Graphics.Geometry.RectangleF GetRectangle()
        {
            return new SteelsCAM.CadCam.Shared.Graphics.Geometry.RectangleF(PointParam.X, PointParam.Y, 0.0, 0.0);
        }

        public override Envelope GetEnvelope()
        {
            return ScreenUtils.Smethod1(PointParam.Point, pointRadius, pointRadius);
        }

        public override bool GetPointInShape(ICanvas canvas, UnitPoint point)
        {
            return CircleHelper.CircleHitPoint(PointParam.Point, pointRadius, point);
        }

        public override int IsHitPoint(ICanvas canvas, UnitPoint pointToCheck)
        {
            ArgumentNullException.ThrowIfNull(canvas);
            return CircleHelper.CircleHitPoint(ShapeParam.Points[0], canvas.CoOrdinateSys.GetHitWidth(), pointToCheck) ? 0 : -1;
        }

        public override UnitPoint GetCenterPoint()
        {
            return PointParam.Point;
        }

        internal override Entity GetDXFEntity()
        {
            return new DXFLibrary.Point("0", PointParam.X, PointParam.Y, PointParam.Thickness, OperationMode.ToColorCode());
        }

        public override void GetGCodeEntity(StreamWriter sr, bool hasBevelLead = false, BevelCuttingType bevelCutting = BevelCuttingType.Side)
        {
            ArgumentNullException.ThrowIfNull(sr);
            sr.Write("G01 X" + Math.Round(ShapeParam.Points[0].X, 1) + " Y" + Math.Round(ShapeParam.Points[0].Y, 1) + " \n");
        }

        public override UnitPoint[] GetPolylinePoints(bool isAllPoints)
        {
            return PointParam.Points;
        }

        public override UnitPoint[] GetPolyLinePointsForDirection()
        {
            return GetPolylinePoints(isAllPoints: false);
        }

        public override UnitPoint GetNearestPointOnShape(UnitPoint referencePoint, CommonEnums.eNearestPointType type)
        {
            return PointParam.Point;
        }

        public override UnitPoint Minimum()
        {
            return PointParam.Point;
        }

        public override UnitPoint Maximum()
        {
            return PointParam.Point;
        }

        public override EntityObject GetNetDXFEntity()
        {
            netDxf.Entities.Point point = new(new Vector2(PointParam.X, PointParam.Y))
            {
                Color = new AciColor(OperationMode.ToColorCode()),
                Thickness = PointParam.Thickness
            };
            return point;
        }

        protected override List<ISnapPoint> CalculateSnapPoints(CommonEnums.SnapPointMode snapPointMode, ICanvas? canvas, SnapPointSettings snapPointSettings, UnitPoint mousePoint, IDrawObject? newDrawingObject)
        {
            List<ISnapPoint> list = [];
            ArgumentNullException.ThrowIfNull(snapPointSettings);
            if (snapPointSettings.NodeSnapPointEnable)
            {
                if (snapPointMode == CommonEnums.SnapPointMode.NonCalculative)
                {
                    list.Add(new VertextSnapPoint(this, PointParam.Point));
                }
                else
                {
                    list.Add(new Class1419(this, PointParam.Point));
                }
            }
            return list;
        }

        protected override void NonCalculativeSnapPoints(ICanvas? canvas, SnapPointSettings snapPointSettings, UnitPoint mousePoint, IDrawObject? newDrawingObject)
        {
            List<ISnapPoint> list = [new VertextSnapPoint(this, PointParam.Point)];
            ShapeParam.AddNonCalculativeSnapPoints(CommonEnums.SnapPointType.NodeSnapPoint, list);
        }
    }
}
