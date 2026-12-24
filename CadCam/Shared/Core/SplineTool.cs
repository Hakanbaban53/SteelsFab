using SteelsCAM.CadCam.CAM.Bevel;
using SteelsCAM.CadCam.Shared.Graphics.Geometry;
using SteelsCAM.CadCam.Shared.Rendering;
using SteelsCAM.CadCam.Shared.ShapeHelpers;
using System.Diagnostics;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using SteelsCAM.CommonResources;
using netDxf;
using netDxf.Entities;
using SteelsCAM.CadCam.Shared.DXFLibrary;
using ProtoBuf;
using SteelsCAM.CadCam.CAM.Commands;

namespace SteelsCAM.CadCam.Shared.Core
{
    [Serializable]
    [ProtoContract(SkipConstructor = true)]
    internal class SplineTool : IDrawObject
    {
        [ProtoMember(1)]
        private UnitPoint mLastMouseDownPoint = UnitPoint.Empty;

        public SplineParameter SplineParam => (SplineParameter)ShapeParam;

        public override bool IsCloseShape => false;

        public override CommonEnums.eShape ObjectType => CommonEnums.eShape.Spline;

        public override int MaxDrawingPoints => 100;

        public SplineTool(SplineParameter splineParameter0)
        {
            ShapeParam = new SplineParameter(splineParameter0);
        }

        public override void OnKeyDown(ICanvas canvas, Avalonia.Input.Key key)
        {
            if (key == Avalonia.Input.Key.Enter)
            {
                IsSelected = false;
                if (SplineParam.Points.Length > 0 && !SplineParam.Points.Last().IsEqual(mLastMouseDownPoint))
                {
                    List<UnitPoint> list = [.. SplineParam.Points];
                    list.RemoveAt(list.Count - 1);
                    SplineParam.Points = [.. list];
                }
                if (SplineParam.ControlPoints.Count >= 4)
                {
                    ArgumentNullException.ThrowIfNull(canvas);
                    canvas.DataModel.AddObject(canvas.DataModel.ActiveLayer, this);
                }
            }
        }

        public override List<EndPointsInfo> GetEndPointsInfo()
        {
            List<EndPointsInfo> list = [];
            for (int i = 0; i < SplineParam.ControlPoints.Count - 1; i++)
            {
                list.Add(new EndPointsInfo(SplineParam.ControlPoints[i], SplineParam.ControlPoints[i + 1]));
            }
            return list;
        }

        protected override IDrawObject CloneMembers()
        {
            return GetSpline(SplineParam);
        }

        public override CommonEnums.eDrawObjectMouseDown GetMouseDownDrawingStatus()
        {
            return CommonEnums.eDrawObjectMouseDown.Continue;
        }

        public override void DrawShapeDx(CanvasRenderTarget target, ICanvas canvas, Avalonia.Media.IBrush lineBrush, Avalonia.Media.IDashStyle? strokeStyle, float strokeWidth)
        {
            Display.DrawConnectedPoints(target, lineBrush, strokeStyle, strokeWidth, SplineParam.SplinePoints, closed: false);
            if (IsSelected)
            {
                Display.DrawConnectedPoints(target, DisplayBrushes.ErrorBrush, Avalonia.Media.DashStyle.Dash, strokeWidth, SplineParam.ControlPoints, closed: false);
            }
        }

        public override string GetInfoAsString()
        {
            return SplineParam.ControlPoints.Count == 0
                ? CustomResourceManager.GetUIMessage("Spline") ?? throw new UnreachableException("Spline has no name.")
                : SplineParam.ControlPoints.Count < 4
                ? string.Format(System.Globalization.CultureInfo.CurrentCulture, CustomResourceManager.GetUIMessage("Spline") + ": " + CustomResourceManager.GetUIMessage("START_POINT") + "={0} : {1} | " + CustomResourceManager.GetUIMessage("END_POINT") + "={2} : {3}", SplineParam.ControlPoints.First().X.RoundToThreePrecision(), SplineParam.ControlPoints.First().Y.RoundToThreePrecision(), SplineParam.ControlPoints.Last().X.RoundToThreePrecision(), SplineParam.ControlPoints.Last().Y.RoundToThreePrecision())
                : string.Format(System.Globalization.CultureInfo.CurrentCulture, CustomResourceManager.GetUIMessage("Spline") + ": " + CustomResourceManager.GetUIMessage("START_POINT") + "={0} : {1} | " + CustomResourceManager.GetUIMessage("ControlPoints") + " : " + CustomResourceManager.GetUIMessage("First") + "={2} : {3} " + CustomResourceManager.GetUIMessage("Last") + "={4} : {5} | " + CustomResourceManager.GetUIMessage("END_POINT") + "={6} : {7}", SplineParam.ControlPoints.First().X.RoundToThreePrecision(), SplineParam.ControlPoints.First().Y.RoundToThreePrecision(), SplineParam.ControlPoints[1].X.RoundToThreePrecision(), SplineParam.ControlPoints[1].Y.RoundToThreePrecision(), SplineParam.ControlPoints[^2].X.RoundToThreePrecision(), SplineParam.ControlPoints[^2].Y.RoundToThreePrecision(), SplineParam.ControlPoints.Last().X.RoundToThreePrecision(), SplineParam.ControlPoints.Last().Y.RoundToThreePrecision());
        }

        public override RectangleF GetRectangle()
        {
            return ScreenUtils.GetRect(IsSelected ? SplineParam.ControlPoints : CurvePoints);
        }

        public override Envelope GetEnvelope()
        {
            return ScreenUtils.Smethod_4(IsSelected ? SplineParam.ControlPoints : CurvePoints);
        }

        public override bool GetPointInShape(ICanvas canvas, UnitPoint point)
        {
            bool flag = false;
            if (IsSelected)
            {
                for (int i = 0; i < SplineParam.Points.Length - 1; i++)
                {
                    ArgumentNullException.ThrowIfNull(canvas);
                    if (LineHelper.IsPointInLine(SplineParam.Points[i], SplineParam.Points[i + 1], point, canvas.CoOrdinateSys.GetHitWidth()))
                    {
                        flag = true;
                        break;
                    }
                }
            }
            if (!flag)
            {
                for (int j = 0; j < SplineParam.SplinePoints.Count - 1; j++)
                {
                    ArgumentNullException.ThrowIfNull(canvas);
                    if (LineHelper.IsPointInLine(SplineParam.SplinePoints[j], SplineParam.SplinePoints[j + 1], point, canvas.CoOrdinateSys.GetHitWidth()))
                    {
                        flag = true;
                        break;
                    }
                }
            }
            return flag;
        }

        public override int IsHitPoint(ICanvas canvas, UnitPoint pointToCheck)
        {
            PointToEdit = -1;
            int num = 0;
            while (true)
            {
                if (num < SplineParam.ControlPoints.Count)
                {
                    ArgumentNullException.ThrowIfNull(canvas);
                    if (CircleHelper.CircleHitPoint(SplineParam.ControlPoints[num], canvas.CoOrdinateSys.GetHitWidth(), pointToCheck))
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
            double num2 = 0.0;
            UnitPoint[] points = SplineParam.Points;
            if (points.Length == 0)
            {
                return UnitPoint.Empty;
            }

            for (int i = 0; i < points.Length; i++)
            {
                num += points[i].X;
                num2 += points[i].Y;
            }
            return new UnitPoint(num / points.Length, num2 / points.Length);
        }

        internal override Entity GetDXFEntity()
        {
            List<PointF> list = [];
            foreach (UnitPoint controlPoint in SplineParam.ControlPoints)
            {
                list.Add(new PointF(controlPoint.XWhole, controlPoint.YWhole));
            }
            return new SpLine(SplineParam.Degree, SplineParam.KnotVector, list, "0", SplineParam.Weights);
        }

        public override void GetGCodeEntity(StreamWriter sr, bool hasBevelLead = false, BevelCuttingType bevelCutting = BevelCuttingType.Side)
        {
            List<UnitPoint> points = CurvePoints;
            for (int i = 0; i < points.Count; i++)
            {
                sr.WriteGcodeLine($"G01 X{ExportGCodeCommand.Number(points[i].XWhole)} Y{ExportGCodeCommand.Number(points[i].YWhole)}");
            }
        }

        public override UnitPoint[] GetPolylinePoints(bool isAllPoints)
        {
            return [.. CurvePoints];
        }

        public override UnitPoint[] GetPolyLinePointsForDirection()
        {
            return GetPolylinePoints(isAllPoints: false);
        }

        public override UnitPoint GetNearestPointOnShape(UnitPoint referencePoint, CommonEnums.eNearestPointType type)
        {
            if (CurvePoints.Count == 0)
            {
                return UnitPoint.Empty;
            }

            UnitPoint nearest = CurvePoints[0];
            double distance = PointHelper.Distance(referencePoint, nearest);
            for (int i = 1; i < CurvePoints.Count; i++)
            {
                double candidateDistance = PointHelper.Distance(referencePoint, CurvePoints[i]);
                if (candidateDistance < distance)
                {
                    nearest = CurvePoints[i];
                    distance = candidateDistance;
                }
            }
            return nearest;
        }

        public override UnitPoint Minimum()
        {
            return CurvePoints.Count == 0
                ? UnitPoint.Empty
                : new UnitPoint(CurvePoints.Min(point => point.XWhole), CurvePoints.Min(point => point.YWhole));
        }

        public override UnitPoint Maximum()
        {
            return CurvePoints.Count == 0
                ? UnitPoint.Empty
                : new UnitPoint(CurvePoints.Max(point => point.XWhole), CurvePoints.Max(point => point.YWhole));
        }

        private List<UnitPoint> CurvePoints => SplineParam.SplinePoints.Count == 0 ? SplineParam.ControlPoints : SplineParam.SplinePoints;

        public static SplineTool GetSpline(SplineParameter splineParameter0)
        {
            return new SplineTool(splineParameter0);
        }

        public static IReadOnlyList<IDrawObject> GetLines(UnitPoint[] unitPoint0)
        {
            List<IDrawObject> list = [];
            ArgumentNullException.ThrowIfNull(unitPoint0);
            if (unitPoint0.Length < 2)
            {
                return list;
            }
            for (int i = 1; i < unitPoint0.Length; i++)
            {
                list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(unitPoint0[i - 1], unitPoint0[i])));
            }
            return list;
        }

        public override EntityObject GetNetDXFEntity()
        {
            // netDxf writes the repeated leading controls when exporting a periodic spline.
            int wrappedControls = SplineParam.IsPeriodic ? SplineParam.Degree : 0;
            IEnumerable<Vector3> controlPoints = SplineParam.ControlPoints.Skip(wrappedControls)
                .Select(point => new Vector3(point.XWhole, point.YWhole, 0));
            IEnumerable<double> weights = SplineParam.NurbsWeights.Skip(wrappedControls);
            Spline spline = new(controlPoints, weights, SplineParam.NurbsKnots, (short)SplineParam.Degree, SplineParam.IsPeriodic)
            {
                Color = new AciColor(OperationMode.ToColorCode())
            };
            if (SplineParam.KnotPointTolerance > 0 && double.IsFinite(SplineParam.KnotPointTolerance))
            {
                spline.KnotTolerance = SplineParam.KnotPointTolerance;
            }

            if (SplineParam.ControlPointTolerance > 0 && double.IsFinite(SplineParam.ControlPointTolerance))
            {
                spline.CtrlPointTolerance = SplineParam.ControlPointTolerance;
            }

            return spline;
        }

        public override void OnMouseUp(ICanvas canvas, UnitPoint point)
        {
            base.OnMouseUp(canvas, point);
            mLastMouseDownPoint = point;
        }

        protected override List<ISnapPoint> CalculateSnapPoints(CommonEnums.SnapPointMode snapPointMode, ICanvas? canvas, SnapPointSettings snapPointSettings, UnitPoint mousePoint, IDrawObject? newDrawingObject)
        {
            List<ISnapPoint> list = [];
            ArgumentNullException.ThrowIfNull(snapPointSettings);
            if (snapPointSettings.VertexSnapPointEnable)
            {
                if (snapPointMode == CommonEnums.SnapPointMode.NonCalculative)
                {
                    UnitPoint[] points = ShapeParam.Points;
                    foreach (UnitPoint unitPoint_ in points)
                    {
                        list.Add(new VertextSnapPoint(this, unitPoint_));
                    }
                }
                else
                {
                    list.Add(new VertextSnapPoint(this, ShapeParam.Points.First()));
                    list.Add(new VertextSnapPoint(this, ShapeParam.Points.Last()));
                }
            }
            return list;
        }

        protected override void NonCalculativeSnapPoints(ICanvas? canvas, SnapPointSettings snapPointSettings, UnitPoint mousePoint, IDrawObject? newDrawingObject)
        {
            List<ISnapPoint> list = [];
            UnitPoint[] points = ShapeParam.Points;
            foreach (UnitPoint unitPoint_ in points)
            {
                list.Add(new VertextSnapPoint(this, unitPoint_));
            }
            ShapeParam.AddNonCalculativeSnapPoints(CommonEnums.SnapPointType.VertexSnapPoint, list);
        }

    }
}
