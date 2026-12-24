using SteelsCAM.CadCam.CAM.Bevel;
using SteelsCAM.CadCam.Shared.Graphics.Geometry;
using SteelsCAM.CadCam.Shared.Rendering;
using SteelsCAM.CadCam.Shared.ShapeHelpers;
using System.Diagnostics;
using System;
using System.Globalization;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using SteelsCAM.CommonResources;
using netDxf;
using netDxf.Entities;
using SteelsCAM.CadCam.Shared.DXFLibrary;
using ProtoBuf;

namespace SteelsCAM.CadCam.Shared.Core
{
    [Serializable]
    [ProtoContract(SkipConstructor = true)]
    internal class OvalTool : IDrawObject
    {
        public OvalParameter OvalParam => (OvalParameter)ShapeParam;

        public override bool IsCloseShape => true;

        public override CommonEnums.EShape ObjectType => CommonEnums.EShape.Oval;

        public override int MaxDrawingPoints => 2;

        public override List<EndPointsInfo> GetEndPointsInfo()
        {
            List<EndPointsInfo> result = [];
            foreach (IDrawObject drawingObject in OvalParam.DrawingObjects)
            {
                result.AddRange(drawingObject.GetEndPointsInfo() ?? []);
            }

            return result;
        }

        protected override IDrawObject CloneMembers()
        {
            return GetOval(OvalParam);
        }

        public override CommonEnums.EDrawObjectMouseDown GetMouseDownDrawingStatus()
        {
            return PointToDraw == 0 ? CommonEnums.EDrawObjectMouseDown.Continue : CommonEnums.EDrawObjectMouseDown.DoneRepeatNew;
        }

        public override void DrawShapeDx(CanvasRenderTarget target, ICanvas canvas, Avalonia.Media.IBrush lineBrush, Avalonia.Media.IDashStyle? strokeStyle, float strokeWidth)
        {
            OvalParam.DrawingObjects.ForEach(idrawObject_0 =>
            {
                idrawObject_0.DrawShapeDx(target, canvas, lineBrush, strokeStyle, strokeWidth);
            });
        }

        public override string GetInfoAsString()
        {
            return string.Format(CultureInfo.CurrentCulture, CustomResourceManager.GetUIMessage("ELLIPSE") + " : " + CustomResourceManager.GetUIMessage("CENTER_POINT") + "={0} : {1} | " + CustomResourceManager.GetUIMessage("WIDTH") + "={2}  | " + CustomResourceManager.GetUIMessage("HEIGHT") + " {3} ", OvalParam.StartPoint.X.RoundToThreePrecision().ToString(CultureInfo.CurrentCulture), OvalParam.StartPoint.Y.RoundToThreePrecision().ToString(CultureInfo.CurrentCulture), OvalParam.Width.RoundToThreePrecision().ToString(CultureInfo.CurrentCulture), OvalParam.Height.RoundToThreePrecision().ToString(CultureInfo.CurrentCulture));
        }

        public override RectangleF GetRectangle()
        {
            return RectangleHelper.GetBoundingRectangle(OvalParam.DrawingObjects);
        }

        public override Envelope GetEnvelope()
        {
            return ScreenUtils.Smethod5(OvalParam.DrawingObjects);
        }

        public override bool GetPointInShape(ICanvas canvas, UnitPoint point)
        {
            return OvalParam.DrawingObjects.Any(idrawObject_0 => idrawObject_0.GetPointInShape(canvas, point));
        }

        public override int IsHitPoint(ICanvas canvas, UnitPoint pointToCheck)
        {
            PointToEdit = -1;
            foreach (LineTool item in OvalParam.DrawingObjects.Where(idrawObject_0 => idrawObject_0.ObjectType == CommonEnums.EShape.Line).Cast<LineTool>())
            {
                int num = item.IsHitPoint(canvas, pointToCheck);
                if (num > 0)
                {
                    PointToEdit = 4;
                    return PointToEdit;
                }
            }
            foreach (ArcTool item2 in OvalParam.DrawingObjects.Where(idrawObject_0 => idrawObject_0.ObjectType == CommonEnums.EShape.Arc).Cast<ArcTool>())
            {
                int num2 = item2.IsHitPoint(canvas, pointToCheck);
                if (num2 > 0)
                {
                    PointToEdit = 2;
                    return PointToEdit;
                }
            }
            return PointToEdit;
        }

        public override UnitPoint GetCenterPoint()
        {
            return OvalParam.StartPoint;
        }

        internal override Entity GetDXFEntity()
        {
            List<UnitPoint[]> list = [.. OvalParam.DrawingObjects.Select(idrawObject_0 => idrawObject_0.GetPolylinePoints(isAllPoints: true))];
            List<UnitPoint> list_0 = [];
            list.ForEach(list_0.AddRange);
            PolyLineParameter polyLineParameter_ = new([.. list_0]);
            PolyLineTool polyLine = PolyLineTool.GetPolyLine(polyLineParameter_);
            return polyLine.GetDXFEntity();
        }

        internal List<Entity> GetAllDXFEntity()
        {
            return [.. OvalParam.DrawingObjects.Select(idrawObject_0 => idrawObject_0.GetDXFEntity()).OfType<Entity>()];
        }

        public override void GetGCodeEntity(StreamWriter sr, bool hasBevelLead = false, BevelCuttingType bevelCutting = BevelCuttingType.Side)
        {
            OvalParam.DrawingObjects.ForEach(idrawObject_0 =>
            {
                idrawObject_0.GetGCodeEntity(sr, hasBevelLead);
            });
        }

        public override UnitPoint[] GetPolylinePoints(bool isAllPoints)
        {
            List<UnitPoint> list_0 = [];
            OvalParam.DrawingObjects.ForEach(idrawObject_0 =>
            {
                list_0.AddRange(idrawObject_0.GetPolylinePoints(isAllPoints));
            });
            return [.. list_0];
        }

        public override UnitPoint[] GetPolyLinePointsForDirection()
        {
            List<UnitPoint> list_0 = [];
            OvalParam.DrawingObjects.ForEach(idrawObject_0 =>
            {
                list_0.AddRange(idrawObject_0.GetPolyLinePointsForDirection() ?? throw new UnreachableException("The shape has no direction points."));
            });
            return [.. list_0];
        }

        public override UnitPoint GetNearestPointOnShape(UnitPoint referencePoint, CommonEnums.ENearestPointType type)
        {
            UnitPoint[] points = OvalParam.Points;
            double num = PointHelper.Distance(referencePoint, points[1]);
            UnitPoint result = points[1];
            for (int i = 2; i < points.Length; i++)
            {
                double num2 = PointHelper.Distance(referencePoint, points[i]);
                if (num2 < num)
                {
                    result = points[i];
                    num = num2;
                }
            }
            return result;
        }

        public override UnitPoint Minimum()
        {
            UnitPoint[] polylinePoints = GetPolylinePoints(isAllPoints: true);
            double xWhole = polylinePoints[0].XWhole;
            double yWhole = polylinePoints[0].YWhole;
            for (int i = 1; i < polylinePoints.Length; i++)
            {
                UnitPoint unitPoint = polylinePoints[i];
                if (unitPoint.XWhole < xWhole)
                {
                    xWhole = unitPoint.XWhole;
                }
                if (unitPoint.YWhole < yWhole)
                {
                    yWhole = unitPoint.YWhole;
                }
            }
            return new UnitPoint(xWhole, yWhole);
        }

        public override UnitPoint Maximum()
        {
            UnitPoint[] polylinePoints = GetPolylinePoints(isAllPoints: true);
            double xWhole = polylinePoints[0].XWhole;
            double yWhole = polylinePoints[0].YWhole;
            for (int i = 1; i < polylinePoints.Length; i++)
            {
                UnitPoint unitPoint = polylinePoints[i];
                if (unitPoint.XWhole > xWhole)
                {
                    xWhole = unitPoint.XWhole;
                }
                if (unitPoint.YWhole > yWhole)
                {
                    yWhole = unitPoint.YWhole;
                }
            }
            return new UnitPoint(xWhole, yWhole);
        }

        public override IDrawObject? Offset(double offsetBy, bool isInsideOffset, CloseShapeTool closeShape, bool canResolveLoops = true)
        {
            OvalParameter ovalParameter = OffsetHelper.OffsetOval(OvalParam, offsetBy, isInsideOffset);
            return ovalParameter == null ? null : ShapeFactory.CreateShape(CommonEnums.EShape.Oval, ovalParameter);
        }

        public override void RotateShape(double degree, UnitPoint referencePoint)
        {
            OvalParam.DrawingObjects.ForEach(idrawObject_0 =>
            {
                idrawObject_0.RotateShape(degree, referencePoint);
            });
            OvalParam.StartPoint = PointHelper.GetRotatedPoint(OvalParam.StartPoint, referencePoint, degree);
            OvalParam.Angle += degree;
        }

        public static OvalTool GetOval(OvalParameter ovalParameter0)
        {
            return new OvalTool(ovalParameter0);
        }

        private OvalTool(OvalParameter ovalParameter_0)
        {
            ShapeParam = new OvalParameter(ovalParameter_0);
        }

        public override EntityObject? GetNetDXFEntity()
        {
            UnitPoint[] points = GetPolylinePoints(isAllPoints: true);
            if (points.Length < 2)
            {
                return null;
            }

            Polyline3D polyline = new();
            foreach (UnitPoint point in points)
            {
                polyline.Vertexes.Add(new Vector3(point.XWhole, point.YWhole, 0.0));
            }

            if (!points[0].IsEqual(points[^1]))
            {
                polyline.Vertexes.Add(new Vector3(points[0].XWhole, points[0].YWhole, 0.0));
            }

            polyline.Color = new AciColor(OperationMode.ToColorCode());
            return polyline;
        }

    }
}
