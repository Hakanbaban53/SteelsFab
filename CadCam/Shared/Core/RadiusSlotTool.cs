using System.Collections.Generic;
using System.IO;
using System.Linq;
using SteelsCAM.CadCam.Rendering;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.DrawingGeometry;
using netDxf;
using netDxf.Entities;
using DXFLibrary;

namespace SteelsCAM.CadCam
{
    public class RadiusSlotTool : IDrawObject
    {
        public override bool IsCloseShape => true;

        public override CommonEnums.eShape ObjectType => CommonEnums.eShape.Oval;

        public override int MaxDrawingPoints => 2;

        public RadiusSlotParameter RadiusSlotParameter => (RadiusSlotParameter)ShapeParam;

        public override List<EndPointsInfo> GetEndPointsInfo()
        {
            List<EndPointsInfo> result = new();
            foreach (IDrawObject drawingObject in RadiusSlotParameter.DrawingObjects)
            {
                result.AddRange(drawingObject.GetEndPointsInfo() ?? []);
            }

            return result;
        }

        protected override IDrawObject CloneMembers()
        {
            return GetRadiusSlot(RadiusSlotParameter);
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
            RadiusSlotParameter.DrawingObjects.ForEach((IDrawObject idrawObject_0) =>
            {
                idrawObject_0.DrawShapeDx(target, canvas, lineBrush, strokeStyle, strokeWidth);
            });
        }

        public override string GetInfoAsString()
        {
            return string.Empty;
        }

        public override RectangleF GetRectangle()
        {
            return RectangleHelper.GetBoundingRectangle(RadiusSlotParameter.DrawingObjects);
        }

        public override Envelope GetEnvelope()
        {
            return ScreenUtils.smethod_5(RadiusSlotParameter.DrawingObjects);
        }

        public override bool GetPointInShape(ICanvas canvas, UnitPoint point)
        {
            return RadiusSlotParameter.DrawingObjects.Any((IDrawObject idrawObject_0) => idrawObject_0.GetPointInShape(canvas, point));
        }

        public override int IsHitPoint(ICanvas canvas, UnitPoint pointToCheck)
        {
            PointToEdit = -1;
            foreach (LineTool item in RadiusSlotParameter.DrawingObjects.Where((IDrawObject idrawObject_0) => idrawObject_0.ObjectType == CommonEnums.eShape.Line))
            {
                int num = item.IsHitPoint(canvas, pointToCheck);
                if (num > 0)
                {
                    PointToEdit = 4;
                    return PointToEdit;
                }
            }
            foreach (ArcTool item2 in RadiusSlotParameter.DrawingObjects.Where((IDrawObject idrawObject_0) => idrawObject_0.ObjectType == CommonEnums.eShape.Arc))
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
            return RadiusSlotParameter.CenterPoint;
        }

        public override Entity GetDXFEntity()
        {
            List<UnitPoint[]> list = RadiusSlotParameter.DrawingObjects.Select((IDrawObject idrawObject_0) => idrawObject_0.GetPolylinePoints(isAllPoints: true)).ToList();
            List<UnitPoint> list_0 = new();
            list.ForEach((UnitPoint[] unitPoint_0) =>
            {
                list_0.AddRange(unitPoint_0);
            });
            PolyLineParameter polyLineParameter_ = new(list_0.ToArray());
            PolyLineTool polyLine = PolyLineTool.GetPolyLine(polyLineParameter_);
            return polyLine.GetDXFEntity();
        }

        public override void GetGCodeEntity(StreamWriter sr, bool hasBevelLead = false, BevelCuttingType bevelCutting = BevelCuttingType.Side)
        {
            RadiusSlotParameter.DrawingObjects.ForEach((IDrawObject idrawObject_0) =>
            {
                idrawObject_0.GetGCodeEntity(sr, hasBevelLead);
            });
        }

        public override UnitPoint[] GetPolylinePoints(bool isAllPoints)
        {
            List<UnitPoint> list_0 = new();
            RadiusSlotParameter.DrawingObjects.ForEach((IDrawObject idrawObject_0) =>
            {
                list_0.AddRange(idrawObject_0.GetPolylinePoints(isAllPoints));
            });
            return list_0.ToArray();
        }

        public override UnitPoint[] GetPolyLinePointsForDirection()
        {
            List<UnitPoint> list_0 = new();
            RadiusSlotParameter.DrawingObjects.ForEach((IDrawObject idrawObject_0) =>
            {
                list_0.AddRange(idrawObject_0.GetPolyLinePointsForDirection());
            });
            return list_0.ToArray();
        }

        public override UnitPoint GetNearestPointOnShape(UnitPoint referencePoint, CommonEnums.eNearestPointType type)
        {
            UnitPoint[] points = RadiusSlotParameter.Points;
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

        public override IDrawObject Offset(double offsetBy, bool isInsideOffset, CloseShapeTool closeShape, bool canResolveLoops = true)
        {
            return null;
        }

        public override void RotateShape(double degree, UnitPoint referencePoint)
        {
            RadiusSlotParameter.CenterPoint = PointHelper.GetRotatedPoint(RadiusSlotParameter.CenterPoint, referencePoint, degree);
            RadiusSlotParameter.StartAngle += degree;
            RadiusSlotParameter.EndAngle += degree;
            RadiusSlotParameter.DrawingObjects.ForEach((IDrawObject idrawObject_0) =>
            {
                idrawObject_0.RotateShape(degree, referencePoint);
            });
        }

        public static RadiusSlotTool GetRadiusSlot(RadiusSlotParameter radiusSlotParameter_0)
        {
            return new RadiusSlotTool(radiusSlotParameter_0);
        }

        private RadiusSlotTool(RadiusSlotParameter radiusSlotParameter_0)
        {
            ShapeParam = new RadiusSlotParameter(radiusSlotParameter_0);
        }

        public override EntityObject GetNetDXFEntity()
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
