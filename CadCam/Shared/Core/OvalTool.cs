using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.Rendering;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Diagnostics;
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
            OvalParam.DrawingObjects.ForEach(drawObject =>
            {
                drawObject.DrawShapeDx(target, canvas, lineBrush, strokeStyle, strokeWidth);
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
            return ScreenUtils.GetObjectsEnvelope(OvalParam.DrawingObjects);
        }

        public override bool GetPointInShape(ICanvas canvas, UnitPoint point)
        {
            return OvalParam.DrawingObjects.Any(drawObject => drawObject.GetPointInShape(canvas, point));
        }

        public override int IsHitPoint(ICanvas canvas, UnitPoint pointToCheck)
        {
            PointToEdit = -1;
            foreach (LineTool item in OvalParam.DrawingObjects.Where(drawObject => drawObject.ObjectType == CommonEnums.EShape.Line).Cast<LineTool>())
            {
                int num = item.IsHitPoint(canvas, pointToCheck);
                if (num > 0)
                {
                    PointToEdit = 4;
                    return PointToEdit;
                }
            }
            foreach (ArcTool arc in OvalParam.DrawingObjects.Where(otherDrawObject => otherDrawObject.ObjectType == CommonEnums.EShape.Arc).Cast<ArcTool>())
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
            return OvalParam.StartPoint;
        }

        internal override Entity GetDXFEntity()
        {
            List<UnitPoint[]> list = [.. OvalParam.DrawingObjects.Select(drawObject => drawObject.GetPolylinePoints(isAllPoints: true))];
            List<UnitPoint> unitPoints = [];
            list.ForEach(unitPoints.AddRange);
            PolyLineParameter polyLineParameter = new([.. unitPoints]);
            PolyLineTool polyLine = PolyLineTool.GetPolyLine(polyLineParameter);
            return polyLine.GetDXFEntity();
        }

        internal List<Entity> GetAllDXFEntity()
        {
            return [.. OvalParam.DrawingObjects.Select(drawObject => drawObject.GetDXFEntity()).OfType<Entity>()];
        }

        public override void GetGCodeEntity(StreamWriter sr, bool hasBevelLead = false, BevelCuttingType bevelCutting = BevelCuttingType.Side)
        {
            OvalParam.DrawingObjects.ForEach(drawObject =>
            {
                drawObject.GetGCodeEntity(sr, hasBevelLead);
            });
        }

        public override UnitPoint[] GetPolylinePoints(bool isAllPoints)
        {
            List<UnitPoint> unitPoints = [];
            OvalParam.DrawingObjects.ForEach(drawObject =>
            {
                unitPoints.AddRange(drawObject.GetPolylinePoints(isAllPoints));
            });
            return [.. unitPoints];
        }

        public override UnitPoint[] GetPolyLinePointsForDirection()
        {
            List<UnitPoint> unitPoints = [];
            OvalParam.DrawingObjects.ForEach(drawObject =>
            {
                unitPoints.AddRange(drawObject.GetPolyLinePointsForDirection() ?? throw new UnreachableException("The shape has no direction points."));
            });
            return [.. unitPoints];
        }

        public override UnitPoint GetNearestPointOnShape(UnitPoint referencePoint, CommonEnums.ENearestPointType type)
        {
            UnitPoint[] points = OvalParam.Points;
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
            OvalParameter ovalParameter = OffsetHelper.OffsetOval(OvalParam, offsetBy, isInsideOffset);
            return ovalParameter == null ? null : ShapeFactory.CreateShape(CommonEnums.EShape.Oval, ovalParameter);
        }

        public override void RotateShape(double degree, UnitPoint referencePoint)
        {
            OvalParam.DrawingObjects.ForEach(drawObject =>
            {
                drawObject.RotateShape(degree, referencePoint);
            });
            OvalParam.StartPoint = PointHelper.GetRotatedPoint(OvalParam.StartPoint, referencePoint, degree);
            OvalParam.Angle += degree;
        }

        public static OvalTool GetOval(OvalParameter ovalParameter)
        {
            return new OvalTool(ovalParameter);
        }

        private OvalTool(OvalParameter ovalParameter)
        {
            ShapeParam = new OvalParameter(ovalParameter);
        }



        public override EntityObject? GetNetDXFEntity()
        {
            return ClosedDxfPolyline(GetPolylinePoints(isAllPoints: true), new AciColor(OperationMode.ToColorCode()));
        }

        internal static EntityObject? ClosedDxfPolyline(UnitPoint[] points, AciColor color)
        {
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

            polyline.Color = color;
            return polyline;
        }
    }
}
