using SteelsCAM.CadCam.CAM.Bevel;
using SteelsCAM.CadCam.CAM.Canvases;
using SteelsCAM.CadCam.CAM.ImportExport;
using SteelsCAM.CadCam.Shared.Core;
using SteelsCAM.CadCam.Shared.Graphics.Geometry;
using SteelsCAM.CadCam.Shared.Rendering;
using SteelsCAM.CadCam.Shared.ShapeHelpers;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using netDxf.Entities;
using SteelsCAM.CadCam.Shared.DXFLibrary;
using ProtoBuf;
using Avalonia.Media;
using SteelsCAM.CadCam.CAM.Commands;

namespace SteelsCAM.CadCam.CAM.Remnants
{
    [Serializable]
    [ProtoContract(SkipConstructor = true)]
    internal class RemnantTool : IDrawObject
    {
        [ProtoMember(1)]
        public bool IsValidRemnant = true;

        public RemnantParameter RemnantParam => (RemnantParameter)ShapeParam;

        public override bool IsCloseShape => false;

        public override CommonEnums.EShape ObjectType => CommonEnums.EShape.Remnant;

        public override int MaxDrawingPoints => -1;

        private RemnantTool(RemnantParameter remnantParameter_0)
        {
            ShapeParam = remnantParameter_0;
        }

        public static RemnantTool GetRemnantShape(RemnantParameter remnantParameter0)
        {
            return new RemnantTool(remnantParameter0);
        }

        public override List<EndPointsInfo> GetEndPointsInfo()
        {
            return RemnantParam.Remnant.GetEndPointsInfo();
        }

        protected override IDrawObject CloneMembers()
        {
            RemnantTool remnantTool = new(new RemnantParameter(RemnantParam.Remnant.ShapeParam.Points))
            {
                IsValidRemnant = IsValidRemnant
            };
            return remnantTool;
        }

        public override CommonEnums.EDrawObjectMouseDown GetMouseDownDrawingStatus()
        {
            return RemnantParam.Remnant.GetMouseDownDrawingStatus();
        }

        internal void DrawOverview(DrawingContext context, DisplayColors colors, float strokeWidth, float viewScale)
        {
            PolyLineTool polyline = RemnantParam.Remnant;
            if (polyline.PolyLineParam.PolylinePoints is { Count: >= 2 } &&
                CanvasContour.CreateGeometry(polyline) is { } contour)
            {
                Color color = IsValidRemnant ? colors.RemnantColor : colors.InvalidRemnantColor;
                context.DrawGeometry(null, new Pen(colors.GetBrush(color), strokeWidth), contour);
            }
            if (!ShowNodePoint || !CanvasViewport.IsValidScale(viewScale))
            {
                return;
            }

            Pen node = new(colors.GetBrush(colors.SnapPointColor), strokeWidth);
            double side = Math.Sqrt(50) / viewScale;
            foreach (UnitPoint point in ShapeParam.Points)
            {
                Avalonia.Point center = CanvasContour.ToContourPoint(point);
                context.DrawRectangle(node, new Avalonia.Rect(center.X - (side / 2), center.Y - (side / 2), side, side));
            }
        }

        public override void DrawShapeDx(CanvasRenderTarget target, ICanvas canvas, IBrush lineBrush, IDashStyle? strokeStyle, float strokeWidth)
        {
            RemnantParam.Remnant.DrawShapeDx(target, canvas, lineBrush, strokeStyle, strokeWidth);
        }

        public override string GetInfoAsString()
        {
            return RemnantParam.Remnant.GetInfoAsString();
        }

        public override RectangleF GetRectangle()
        {
            return ScreenUtils.GetRect(RemnantParam.Points);
        }

        public override Envelope GetEnvelope()
        {
            return ScreenUtils.Smethod_4(RemnantParam.Points);
        }

        public override bool GetPointInShape(ICanvas canvas, UnitPoint point)
        {
            return RemnantParam.Remnant.GetPointInShape(canvas, point);
        }

        public override int IsHitPoint(ICanvas canvas, UnitPoint pointToCheck)
        {
            return RemnantParam.Remnant.IsHitPoint(canvas, pointToCheck);
        }

        public override UnitPoint GetCenterPoint()
        {
            return RemnantParam.Remnant.GetCenterPoint();
        }

        internal override Entity? GetDXFEntity()
        {
            return RemnantParam.Remnant.GetDXFEntity();
        }

        public override void GetGCodeEntity(StreamWriter sr, bool hasBevelLead = false, BevelCuttingType bevelCutting = BevelCuttingType.Side)
        {
            RemnantParam.Remnant.GetGCodeEntity(sr);
        }

        public override UnitPoint[] GetPolylinePoints(bool isAllPoints)
        {
            return RemnantParam.Remnant.GetPolylinePoints(isAllPoints);
        }

        public override UnitPoint[] GetPolyLinePointsForDirection()
        {
            return GetPolylinePoints(isAllPoints: false);
        }

        public override UnitPoint GetNearestPointOnShape(UnitPoint referencePoint, CommonEnums.ENearestPointType type)
        {
            return RemnantParam.Remnant.GetNearestPointOnShape(referencePoint, type);
        }

        public override void OnKeyDown(ICanvas canvas, Avalonia.Input.Key key)
        {
            if (key == Avalonia.Input.Key.Enter)
            {
                IsSelected = false;
                RemnantParam.Remnant.PolyLineParam.PolylinePoints.RemoveAt(RemnantParam.Remnant.PolyLineParam.PolylinePoints.Count - 1);
                CommonEnums.EArc3PDirection direction = ShapeHelper.GetDirection(RemnantParam.Remnant.PolyLineParam.PolylinePoints);
                if (direction == CommonEnums.EArc3PDirection.kCCW)
                {
                    RemnantParam.Remnant.PolyLineParam.PolylinePoints.Reverse();
                }
            }
        }

        public override CommonEnums.EDrawObjectMouseDown OnMouseDown(ICanvas canvas, UnitPoint point)
        {
            ArgumentNullException.ThrowIfNull(canvas);
            CamCanvas wPFCamCanvas = (CamCanvas)canvas;
            if (wPFCamCanvas.CurrentCommand is RemnantCommand)
            {
                if (PointToDraw != MaxDrawingPoints - 1)
                {
                    PointToDraw++;
                }
                ShapeParam.SetPoint(PointToDraw, point);
            }
            return GetMouseDownDrawingStatus();
        }

        public override void OnMouseMove(ICanvas canvas, UnitPoint point)
        {
            ArgumentNullException.ThrowIfNull(canvas);
            CamCanvas wPFCamCanvas = (CamCanvas)canvas;
            if (wPFCamCanvas.CurrentCommand is RemnantCommand)
            {
                ShapeParam.SetPoint(PointToDraw, point);
            }
        }

        public override UnitPoint Minimum()
        {
            return new UnitPoint(RemnantParam.Points.Min(unitPoint_0 => unitPoint_0.XWhole), RemnantParam.Points.Min(unitPoint_0 => unitPoint_0.YWhole));
        }

        public override UnitPoint Maximum()
        {
            return new UnitPoint(RemnantParam.Points.Max(unitPoint_0 => unitPoint_0.XWhole), RemnantParam.Points.Max(unitPoint_0 => unitPoint_0.YWhole));
        }

        public override EntityObject? GetNetDXFEntity()
        {
            return RemnantParam.Remnant.GetNetDXFEntity();
        }

        public override void GetLXDEntity(List<LXDEntity> list, UnitPoint pointOnShape)
        {
            RemnantParam.Remnant.GetLXDEntity(list, pointOnShape);
        }

    }
}
