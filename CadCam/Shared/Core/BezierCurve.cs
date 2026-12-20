using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.DrawingGeometry;
using netDxf.Entities;
using DXFLibrary;

namespace SteelsCAM.CadCam
{
    public class BezierCurve : IDrawObject
    {
        public BezierCurveParameter BezierCurveParam => (BezierCurveParameter)ShapeParam;

        public override bool IsCloseShape => false;

        public override CommonEnums.eShape ObjectType => CommonEnums.eShape.BezierCurve;

        public override int MaxDrawingPoints => 5;

        public BezierCurve(BezierCurveParameter bezierCurveparam)
        {
            ShapeParam = new BezierCurveParameter(bezierCurveparam);
        }

        public BezierCurve(UnitPoint unitPoint_0)
        {
            ShapeParam = new BezierCurveParameter(unitPoint_0, UnitPoint.Empty, UnitPoint.Empty, UnitPoint.Empty);
        }

        public static BezierCurve GetBezierCurve(BezierCurveParameter bezierCurveParam)
        {
            return new BezierCurve(bezierCurveParam);
        }

        public override List<EndPointsInfo> GetEndPointsInfo()
        {
            List<EndPointsInfo> list = new();
            list.Add(new EndPointsInfo(BezierCurveParam.StartPoint, BezierCurveParam.EndPoint, CommonEnums.eShape.BezierCurve));
            return list;
        }

        protected override IDrawObject CloneMembers()
        {
            return GetBezierCurve(BezierCurveParam);
        }

        public override CommonEnums.eDrawObjectMouseDown GetMouseDownDrawingStatus()
        {
            if (PointToDraw < 4)
            {
                return CommonEnums.eDrawObjectMouseDown.Continue;
            }
            return CommonEnums.eDrawObjectMouseDown.Done;
        }

        public override string GetInfoAsString()
        {
            return $"BezierCurve : StartPoint= {(float)BezierCurveParam.StartPoint.X},{(float)BezierCurveParam.StartPoint.Y} | EndPoint= {(float)BezierCurveParam.EndPoint.X},{(float)BezierCurveParam.EndPoint.Y} | Control Point1= {BezierCurveParam.ControlPoint1.X},{BezierCurveParam.ControlPoint1.Y} | Control Point2= {BezierCurveParam.ControlPoint2.X},{BezierCurveParam.ControlPoint2.Y}";
        }

        public override RectangleF GetRectangle()
        {
            return ScreenUtils.GetRect(BezierCurveParam.Points);
        }

        public override bool GetPointInShape(ICanvas canvas, UnitPoint point)
        {
            return HitUtil.IsPointOnBezierCurve(BezierCurveParam.StartPoint, BezierCurveParam.ControlPoint1, BezierCurveParam.ControlPoint2, BezierCurveParam.EndPoint, point, canvas.CoOrdinateSys.GetHitWidth());
        }

        public override int IsHitPoint(ICanvas canvas, UnitPoint pointToCheck)
        {
            PointToEdit = -1;
            if (CircleHelper.PointInPoint(BezierCurveParam.StartPoint, pointToCheck, canvas.CoOrdinateSys.GetHitWidth()))
            {
                PointToEdit = 0;
                return PointToEdit;
            }
            if (CircleHelper.PointInPoint(BezierCurveParam.ControlPoint1, pointToCheck, canvas.CoOrdinateSys.GetHitWidth()))
            {
                PointToEdit = 1;
                return PointToEdit;
            }
            if (CircleHelper.PointInPoint(BezierCurveParam.ControlPoint2, pointToCheck, canvas.CoOrdinateSys.GetHitWidth()))
            {
                PointToEdit = 2;
                return PointToEdit;
            }
            if (CircleHelper.PointInPoint(BezierCurveParam.EndPoint, pointToCheck, canvas.CoOrdinateSys.GetHitWidth()))
            {
                PointToEdit = 3;
                return PointToEdit;
            }
            return PointToEdit;
        }

        public override UnitPoint GetCenterPoint()
        {
            return GeometryMath.EvaluateBezier(BezierCurveParam.Points, 0.5);
        }

        public override Entity GetDXFEntity()
        {
            UnitPoint[] controls = BezierCurveParam.Points;
            List<double> knots = GeometryMath.CreateClampedUnitKnots(controls.Length);
            List<PointF> controlPoints = controls.Select(point => new PointF(point.XWhole, point.YWhole)).ToList();
            SpLine legacySpline = new(3, knots.ConvertAll(value => (float)value), controlPoints, "0", Enumerable.Repeat(1f, controlPoints.Count).ToList())
            {
                Degree = 3,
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
            return isAllPoints ? BezierCurveParam.Points : GeometryMath.SampleBezier(BezierCurveParam.Points);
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
            UnitPoint[] controls = BezierCurveParam.Points;
            IEnumerable<netDxf.Vector3> controlPoints = controls.Select(point => new netDxf.Vector3(point.XWhole, point.YWhole, 0.0));
            List<double> knots = GeometryMath.CreateClampedUnitKnots(controls.Length);
            Spline spline = new(controlPoints, Enumerable.Repeat(1.0, controls.Length), knots, 3, false)
            {
                Color = new netDxf.AciColor(OperationMode.ToColorCode())
            };
            return spline;
        }
    }
}
