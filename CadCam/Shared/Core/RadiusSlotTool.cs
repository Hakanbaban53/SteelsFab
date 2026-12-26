using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.Rendering;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Diagnostics;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using netDxf;
using netDxf.Entities;
using SteelsFab.CadCam.Shared.DXFLibrary;

namespace SteelsFab.CadCam.Shared.Core
{
    internal class RadiusSlotTool : IDrawObject
    {
        public override bool IsCloseShape => true;

        public override CommonEnums.EShape ObjectType => CommonEnums.EShape.Oval;

        public override int MaxDrawingPoints => 2;

        public RadiusSlotParameter RadiusSlotParameter => (RadiusSlotParameter)ShapeParam;

        public override List<EndPointsInfo> GetEndPointsInfo()
        {
            List<EndPointsInfo> result = [];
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

        public override CommonEnums.EDrawObjectMouseDown GetMouseDownDrawingStatus()
        {
            return PointToDraw == 0 ? CommonEnums.EDrawObjectMouseDown.Continue : CommonEnums.EDrawObjectMouseDown.DoneRepeatNew;
        }

        public override void DrawShapeDx(CanvasRenderTarget target, ICanvas canvas, Avalonia.Media.IBrush lineBrush, Avalonia.Media.IDashStyle? strokeStyle, float strokeWidth)
        {
            RadiusSlotParameter.DrawingObjects.ForEach(drawObject =>
            {
                drawObject.DrawShapeDx(target, canvas, lineBrush, strokeStyle, strokeWidth);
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
            return ScreenUtils.GetObjectsEnvelope(RadiusSlotParameter.DrawingObjects);
        }

        public override bool GetPointInShape(ICanvas canvas, UnitPoint point)
        {
            return RadiusSlotParameter.DrawingObjects.Any(drawObject => drawObject.GetPointInShape(canvas, point));
        }

        public override int IsHitPoint(ICanvas canvas, UnitPoint pointToCheck)
        {
            PointToEdit = -1;
            foreach (LineTool item in RadiusSlotParameter.DrawingObjects.Where(drawObject => drawObject.ObjectType == CommonEnums.EShape.Line).Cast<LineTool>())
            {
                int num = item.IsHitPoint(canvas, pointToCheck);
                if (num > 0)
                {
                    PointToEdit = 4;
                    return PointToEdit;
                }
            }
            foreach (ArcTool arc in RadiusSlotParameter.DrawingObjects.Where(otherDrawObject => otherDrawObject.ObjectType == CommonEnums.EShape.Arc).Cast<ArcTool>())
            {
                int hitIndex = arc.IsHitPoint(canvas, pointToCheck);
                if (hitIndex > 0)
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

        internal override Entity GetDXFEntity()
        {
            List<UnitPoint[]> list = [.. RadiusSlotParameter.DrawingObjects.Select(drawObject => drawObject.GetPolylinePoints(isAllPoints: true))];
            List<UnitPoint> unitPoints = [];
            list.ForEach(unitPoints.AddRange);
            PolyLineParameter polyLineParameter = new([.. unitPoints]);
            PolyLineTool polyLine = PolyLineTool.GetPolyLine(polyLineParameter);
            return polyLine.GetDXFEntity();
        }

        public override void GetGCodeEntity(StreamWriter sr, bool hasBevelLead = false, BevelCuttingType bevelCutting = BevelCuttingType.Side)
        {
            RadiusSlotParameter.DrawingObjects.ForEach(drawObject =>
            {
                drawObject.GetGCodeEntity(sr, hasBevelLead);
            });
        }

        public override UnitPoint[] GetPolylinePoints(bool isAllPoints)
        {
            List<UnitPoint> unitPoints = [];
            RadiusSlotParameter.DrawingObjects.ForEach(drawObject =>
            {
                unitPoints.AddRange(drawObject.GetPolylinePoints(isAllPoints));
            });
            return [.. unitPoints];
        }

        public override UnitPoint[] GetPolyLinePointsForDirection()
        {
            List<UnitPoint> unitPoints = [];
            RadiusSlotParameter.DrawingObjects.ForEach(drawObject =>
            {
                unitPoints.AddRange(drawObject.GetPolyLinePointsForDirection() ?? throw new UnreachableException("The shape has no direction points."));
            });
            return [.. unitPoints];
        }

        public override UnitPoint GetNearestPointOnShape(UnitPoint referencePoint, CommonEnums.ENearestPointType type)
        {
            UnitPoint[] points = RadiusSlotParameter.Points;
            double num = PointHelper.Distance(referencePoint, points[1]);
            UnitPoint result = points[1];
            for (int i = 2; i < points.Length; i++)
            {
                double distance = PointHelper.Distance(referencePoint, points[i]);
                if (distance < num)
                {
                    result = points[i];
                    num = distance;
                }
            }
            return result;
        }

        public override UnitPoint Minimum()
        {
            return PointHelper.Minimum(GetPolylinePoints(isAllPoints: true));
        }

        public override UnitPoint Maximum()
        {
            return PointHelper.Maximum(GetPolylinePoints(isAllPoints: true));
        }

        public override IDrawObject? Offset(double offsetBy, bool isInsideOffset, CloseShapeTool closeShape, bool canResolveLoops = true)
        {
            return null;
        }

        public override void RotateShape(double degree, UnitPoint referencePoint)
        {
            RadiusSlotParameter.CenterPoint = PointHelper.GetRotatedPoint(RadiusSlotParameter.CenterPoint, referencePoint, degree);
            RadiusSlotParameter.StartAngle += degree;
            RadiusSlotParameter.EndAngle += degree;
            RadiusSlotParameter.DrawingObjects.ForEach(drawObject =>
            {
                drawObject.RotateShape(degree, referencePoint);
            });
        }

        public static RadiusSlotTool GetRadiusSlot(RadiusSlotParameter radiusSlotParameter)
        {
            return new RadiusSlotTool(radiusSlotParameter);
        }

        private RadiusSlotTool(RadiusSlotParameter radiusSlotParameter)
        {
            ShapeParam = new RadiusSlotParameter(radiusSlotParameter);
        }


        public override EntityObject? GetNetDXFEntity()
        {
            return OvalTool.ClosedDxfPolyline(GetPolylinePoints(isAllPoints: true), new AciColor(OperationMode.ToColorCode()));
        }

    }
}
