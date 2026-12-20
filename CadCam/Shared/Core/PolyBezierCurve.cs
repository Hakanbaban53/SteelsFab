using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.DrawingGeometry;
using netDxf.Entities;
using DXFLibrary;
using netDxf;

namespace SteelsCAM.CadCam
{
    public class PolyBezierCurve : IDrawObject
    {
        public PolyBezierCurveParameter PolybezierCurveParam => (PolyBezierCurveParameter)ShapeParam;

        public override bool IsCloseShape => false;

        public override CommonEnums.eShape ObjectType => CommonEnums.eShape.PolyBezierCurve;

        public override int MaxDrawingPoints => -1;

        private PolyBezierCurve(PolyBezierCurveParameter shapeParam)
        {
            ShapeParam = new PolyBezierCurveParameter(shapeParam);
        }

        private PolyBezierCurve(UnitPoint[] unitPoint_0)
        {
            ShapeParam = new PolyBezierCurveParameter(unitPoint_0);
        }

        public static PolyBezierCurve GetPolyBezierCurve(PolyBezierCurveParameter shapeParam)
        {
            return new PolyBezierCurve(shapeParam);
        }

        public static PolyBezierCurve GetPolyBezierCurve(UnitPoint[] unitPoint_0)
        {
            return new PolyBezierCurve(unitPoint_0);
        }

        public override List<EndPointsInfo> GetEndPointsInfo()
        {
            UnitPoint[] points = PolybezierCurveParam.Points;
            if (points.Length < 2)
            {
                return new List<EndPointsInfo>();
            }

            return new List<EndPointsInfo>
            {
                new(points[0], points[^1], CommonEnums.eShape.PolyBezierCurve)
            };
        }

        protected override IDrawObject CloneMembers()
        {
            return GetPolyBezierCurve(PolybezierCurveParam);
        }

        public override CommonEnums.eDrawObjectMouseDown GetMouseDownDrawingStatus()
        {
            return CommonEnums.eDrawObjectMouseDown.Continue;
        }

        public override string GetInfoAsString()
        {
            string text = "PolyBezierCurve:";
            for (int i = 0; i < PolybezierCurveParam.PolyBezierPoints.Count; i++)
            {
                text += string.Format(" Point" + i + "= {0},{1}", PolybezierCurveParam.PolyBezierPoints[i].X, PolybezierCurveParam.PolyBezierPoints[i].Y);
            }
            return text;
        }

        public override RectangleF GetRectangle()
        {
            return ScreenUtils.GetRect(PolybezierCurveParam.Points);
        }

        public override Envelope GetEnvelope()
        {
            return ScreenUtils.smethod_4(PolybezierCurveParam.Points);
        }

        public override bool GetPointInShape(ICanvas canvas, UnitPoint point)
        {
            UnitPoint[] points = GetPolylinePoints(isAllPoints: false);
            double hitWidth = canvas.CoOrdinateSys.GetHitWidth();
            for (int i = 1; i < points.Length; i++)
            {
                if (LineHelper.IsPointInLine(points[i - 1], points[i], point, hitWidth))
                {
                    return true;
                }
            }

            return false;
        }

        public override int IsHitPoint(ICanvas canvas, UnitPoint pointToCheck)
        {
            PointToEdit = -1;
            int num = 0;
            while (true)
            {
                if (num < PolybezierCurveParam.PolyBezierPoints.Count)
                {
                    if (CircleHelper.CircleHitPoint(PolybezierCurveParam.PolyBezierPoints[num], canvas.CoOrdinateSys.GetHitWidth(), pointToCheck))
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
            return GeometryMath.EvaluateBezier(PolybezierCurveParam.Points, 0.5);
        }

        public override Entity GetDXFEntity()
        {
            if (PolybezierCurveParam.PolyBezierPoints.Count < 2)
            {
                return new PolyLine("0", OperationMode.ToColorCode());
            }

            List<UnitPoint> controls = PolybezierCurveParam.PolyBezierPoints;
            if (controls.Count > 11)
            {
                PolyLine approximation = new("0", OperationMode.ToColorCode());
                foreach (UnitPoint point in GetPolylinePoints(isAllPoints: false))
                {
                    approximation.AddVertex(point.XWhole, point.YWhole);
                }

                return approximation;
            }
            List<double> knots = GeometryMath.CreateClampedUnitKnots(controls.Count);
            List<PointF> controlPoints = controls.Select(point => new PointF(point.XWhole, point.YWhole)).ToList();
            SpLine legacySpline = new(controls.Count - 1, knots.ConvertAll(value => (float)value), controlPoints, "0", Enumerable.Repeat(1f, controlPoints.Count).ToList())
            {
                Degree = controls.Count - 1,
                KnotPointCount = knots.Count,
                ControlPointCount = controlPoints.Count,
                KnotPoints = knots.ConvertAll(value => (float)value),
                ControlPoints = controlPoints
            };
            return legacySpline;
        }

        public override void GetGCodeEntity(StreamWriter sr, bool isCircle = false, BevelCuttingType bevelCutting = BevelCuttingType.Side)
        {
            UnitPoint[] points = GetPolylinePoints(isAllPoints: false);
            for (int i = 1; i < points.Length; i++)
            {
                sr.WriteGcodeLine($"G01 X{ExportGCodeCommand.Number(points[i].XWhole)} Y{ExportGCodeCommand.Number(points[i].YWhole)}");
            }
        }

        public override UnitPoint[] GetPolylinePoints(bool isAllPoints)
        {
            return isAllPoints ? PolybezierCurveParam.Points : GeometryMath.SampleBezier(PolybezierCurveParam.Points);
        }

        public override UnitPoint GetNearestPointOnShape(UnitPoint referencePoint, CommonEnums.eNearestPointType type)
        {
            UnitPoint[] points = GetPolylinePoints(isAllPoints: false);
            if (points.Length == 0)
            {
                return UnitPoint.Empty;
            }

            UnitPoint nearest = points[0];
            double distance = PointHelper.Distance(referencePoint, nearest);
            for (int i = 1; i < points.Length; i++)
            {
                double candidateDistance = PointHelper.Distance(referencePoint, points[i]);
                if (candidateDistance < distance)
                {
                    nearest = points[i];
                    distance = candidateDistance;
                }
            }
            return nearest;
        }

        public override void OnKeyDown(ICanvas canvas, Avalonia.Input.Key key)
        {
            if (key == Avalonia.Input.Key.Enter)
            {
                IsSelected = false;
                if (PolybezierCurveParam.PolyBezierPoints.Count > 0)
                {
                    PolybezierCurveParam.PolyBezierPoints.RemoveAt(PolybezierCurveParam.PolyBezierPoints.Count - 1);
                }

                canvas.DataModel.AddObject(this);
            }
        }

        public override UnitPoint Minimum()
        {
            UnitPoint[] points = GetPolylinePoints(isAllPoints: false);
            if (points.Length == 0)
            {
                return UnitPoint.Empty;
            }

            return new UnitPoint(points.Min(point => point.XWhole), points.Min(point => point.YWhole));
        }

        public override UnitPoint Maximum()
        {
            UnitPoint[] points = GetPolylinePoints(isAllPoints: false);
            if (points.Length == 0)
            {
                return UnitPoint.Empty;
            }

            return new UnitPoint(points.Max(point => point.XWhole), points.Max(point => point.YWhole));
        }

        public override EntityObject GetNetDXFEntity()
        {
            List<UnitPoint> controls = PolybezierCurveParam.PolyBezierPoints;
            if (controls.Count < 2)
            {
                return new Polyline3D();
            }

            if (controls.Count > 11)
            {
                Polyline3D approximation = new();
                foreach (UnitPoint point in GetPolylinePoints(isAllPoints: false))
                {
                    approximation.Vertexes.Add(new netDxf.Vector3(point.XWhole, point.YWhole, 0.0));
                }

                approximation.Color = new netDxf.AciColor(OperationMode.ToColorCode());
                return approximation;
            }

            List<double> knots = GeometryMath.CreateClampedUnitKnots(controls.Count);
            IEnumerable<Vector3> controlPoints = controls.Select(point => new netDxf.Vector3(point.XWhole, point.YWhole, 0.0));
            Spline spline = new(controlPoints, Enumerable.Repeat(1.0, controls.Count), knots, (short)(controls.Count - 1), false)
            {
                Color = new netDxf.AciColor(OperationMode.ToColorCode())
            };
            return spline;
        }
    }
}
