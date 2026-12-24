using SteelsCAM.CadCam.CAM.Bevel;
using SteelsCAM.CadCam.Shared.Graphics.Geometry;
using SteelsCAM.CadCam.Shared.ImportExport;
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

namespace SteelsCAM.CadCam.Shared.Core
{
    [Serializable]
    internal partial class EllipseTool : IDrawObject
    {
        public EllipseParameter EllipseParam => (EllipseParameter)ShapeParam;

        public override CommonEnums.EShape ObjectType => CommonEnums.EShape.Ellipse;

        public override int MaxDrawingPoints => 4;

        public override bool IsCloseShape => EllipseParam.IsFullEllipse;

        public static EllipseTool GetEllipse(EllipseParameter ellipseParameter0)
        {
            ArgumentNullException.ThrowIfNull(ellipseParameter0);
            return new EllipseTool(ellipseParameter0);
        }

        private EllipseTool(EllipseParameter ellipseParameter_0)
        {
            ShapeParam = new EllipseParameter(ellipseParameter_0);
            ellipseParameter_0.CloneExtraPropertiesTo(EllipseParam);
        }

        protected override IDrawObject CloneMembers()
        {
            return GetEllipse(EllipseParam);
        }

        public override CommonEnums.EDrawObjectMouseDown GetMouseDownDrawingStatus()
        {
            return PointToDraw is not 1 and not 2
                ? CommonEnums.EDrawObjectMouseDown.DoneRepeatNew
                : CommonEnums.EDrawObjectMouseDown.Continue;
        }

        public override void DrawShapeDx(CanvasRenderTarget target, ICanvas canvas, Avalonia.Media.IBrush lineBrush, Avalonia.Media.IDashStyle? strokeStyle, float strokeWidth)
        {
            UnitPoint centerPoint = EllipseParam.CenterPoint;
            if (!EllipseParam.IsFullEllipse)
            {
                UnitPoint startPoint = EllipseParam.StartPoint;
                UnitPoint endPoint = EllipseParam.EndPoint;
                Display.DrawEllipticalArc(target, lineBrush, strokeStyle, strokeWidth, centerPoint, startPoint, endPoint, (float)EllipseParam.XRadius, (float)EllipseParam.YRadius, (float)EllipseParam.Angle, (float)EllipseParam.SweepAngleR, CommonEnums.EArc3PDirection.kCCW);
            }
            else
            {
                Display.DrawEllipse(target, lineBrush, strokeStyle, strokeWidth, centerPoint, (float)EllipseParam.XRadius, (float)EllipseParam.YRadius, (float)EllipseParam.Angle);
            }
        }

        public override string GetInfoAsString()
        {
            _ = EllipseParam.AnglePoint(Angle, EllipseParam.XRadius);
            _ = EllipseParam.AnglePoint(90 + Angle, EllipseParam.YRadius);
            _ = EllipseParam.AnglePoint(180 + Angle, EllipseParam.XRadius);
            _ = EllipseParam.AnglePoint(270 + Angle, EllipseParam.YRadius);
            return string.Format(CultureInfo.CurrentCulture, CustomResourceManager.GetUIMessage("ELLIPSE") + " : " + CustomResourceManager.GetUIMessage("CENTER_POINT") + "={0} : {1} | " + CustomResourceManager.GetUIMessage("RADIUS") + "={2} : {3} ", EllipseParam.CenterPoint.X.RoundToThreePrecision().ToString(CultureInfo.CurrentCulture), EllipseParam.CenterPoint.Y.RoundToThreePrecision().ToString(CultureInfo.CurrentCulture), EllipseParam.XRadius.RoundToThreePrecision().ToString(CultureInfo.CurrentCulture), EllipseParam.YRadius.RoundToThreePrecision().ToString(CultureInfo.CurrentCulture));
        }

        public override RectangleF GetRectangle()
        {
            return ScreenUtils.GetRect(GetPolylinePoints(isAllPoints: true));
        }

        public override Envelope GetEnvelope()
        {
            return ScreenUtils.Smethod_4(GetPolylinePoints(isAllPoints: true));
        }

        public override bool GetPointInShape(ICanvas canvas, UnitPoint point)
        {
            ArgumentNullException.ThrowIfNull(canvas);
            return GetBoundingRect().Contains(new PointF(point.XWhole, point.YWhole)) && (CircleHelper.PointInPoint(EllipseParam.CenterPoint, point, canvas.CoOrdinateSys.GetHitWidth()) || EllipseHelper.IsPointOnEllipse(EllipseParam, point, canvas.CoOrdinateSys.GetHitWidth()));
        }

        public override int IsHitPoint(ICanvas canvas, UnitPoint pointToCheck)
        {
            ArgumentNullException.ThrowIfNull(canvas);
            PointToEdit = -1;
            int num = 1;
            while (true)
            {
                if (num < ShapeParam.Points.Length)
                {
                    if (num is not 1 and not 3)
                    {
                        if (CircleHelper.CircleHitPoint(ShapeParam.Points[num], canvas.CoOrdinateSys.GetHitWidth(), pointToCheck))
                        {
                            PointToEdit = 4;
                            return PointToEdit;
                        }
                    }
                    else if (CircleHelper.CircleHitPoint(ShapeParam.Points[num], canvas.CoOrdinateSys.GetHitWidth(), pointToCheck))
                    {
                        break;
                    }
                    num++;
                    continue;
                }
                return PointToEdit;
            }
            PointToEdit = 2;
            return PointToEdit;
        }

        public override UnitPoint GetCenterPoint()
        {
            return EllipseParam.CenterPoint;
        }

        public override void GetGCodeEntity(StreamWriter sr, bool hasBevelLead = false, BevelCuttingType bevelCutting = BevelCuttingType.Side)
        {
            UnitPoint[] polylinePoints = GetPolylinePoints(isAllPoints: false);
            for (int i = 1; i < polylinePoints.Length; i++)
            {
                sr.WriteGcodeLine("G00 X" + polylinePoints[i - 1].X + " Y" + polylinePoints[i - 1].Y);
                sr.WriteGcodeLine("G01 X" + polylinePoints[i].X + " Y" + polylinePoints[i].Y);
            }
        }

        public override void ScaleShape(SizeF scaleSize, UnitPoint referencePoint)
        {
            UnitPoint[] array = new UnitPoint[ShapeParam.Points.Length];
            for (int i = 1; i <= ShapeParam.Points.Length; i++)
            {
                ref UnitPoint reference = ref array[i - 1];
                reference = PointHelper.GetScallingOffset(ShapeParam.Points[i - 1], scaleSize, referencePoint);
            }
            EllipseParam.XRadius = PointHelper.Distance(array[0], array[1]);
            EllipseParam.YRadius = PointHelper.Distance(array[0], array[2]);
            ShapeParam.Points = array;
        }

        public override void RotateShape(double degree, UnitPoint referencePoint)
        {
            EllipseParam.CenterPoint = PointHelper.GetRotatedPoint(EllipseParam.CenterPoint, referencePoint, degree);
            EllipseParam.Angle = MathHelper.NormalizeAngle(EllipseParam.Angle + degree);
        }

        public override UnitPoint[] GetPolylinePoints(bool isAllPoints)
        {
            EllipseParameter parameter = EllipseParam;
            bool closed = parameter.IsFullEllipse;
            double start = closed ? 0 : ParametricAngle(parameter.StartAngleR);
            double end = closed ? Math.Tau : ParametricAngle(parameter.EndAngleR);
            double sweep = end >= start ? end - start : end - start + Math.Tau;
            double step = (isAllPoints ? 1 : 5) * (Math.PI / 180);
            int segments = Math.Max(1, (int)Math.Ceiling(sweep / step));
            UnitPoint[] points = new UnitPoint[segments + 1];
            (double rotationSin, double rotationCos) = Math.SinCos(ConversionHelper.DegressToRadians(parameter.Angle));
            for (int i = 0; i <= segments; i++)
            {
                (double sin, double cos) = Math.SinCos(start + (sweep * i / segments));
                double x = parameter.XRadius * cos;
                double y = parameter.YRadius * sin;
                points[i] = new UnitPoint(parameter.CenterPoint.XWhole + (x * rotationCos) - (y * rotationSin),
                    parameter.CenterPoint.YWhole + (x * rotationSin) + (y * rotationCos));
            }
            if (closed)
            {
                points[^1] = points[0];
            }

            return points;

            double ParametricAngle(double polarAngle)
            {
                return Math.Atan2(parameter.XRadius * Math.Sin(polarAngle), parameter.YRadius * Math.Cos(polarAngle));
            }
        }

        public override UnitPoint[] GetPolyLinePointsForDirection()
        {
            double num = 0.0;
            double num3 = 360.0;
            double num4 = 90.0;
            double num5 = num4;
            if (!EllipseParam.IsFullEllipse)
            {
                num4 *= 180.0 / Math.PI;
                num = EllipseParam.StartAngleR * (180.0 / Math.PI);
                double num2 = EllipseParam.SweepAngleR * (180.0 / Math.PI);
                num3 = num + num2;
                num5 = Convert.ToInt32(num + (num4 - (num % num4)));
            }
            List<UnitPoint> list = [EllipseHelper.GetPointOnEllipse(this, num)];
            for (double num6 = num5; num6 < num3; num6 += num4)
            {
                list.Add(EllipseHelper.GetPointOnEllipse(this, num6));
            }
            list.Add(EllipseHelper.GetPointOnEllipse(this, num3));
            return [.. list];
        }

        public override IDrawObject? Offset(double offsetBy, bool isInsideOffset, CloseShapeTool closeShape, bool canResolveLoops = true)
        {
            EllipseParameter ellipseParameter = OffsetHelper.OffsetEllipse(EllipseParam, offsetBy, isInsideOffset);
            return !(ellipseParameter.XRadius <= 0.0) && ellipseParameter.YRadius > 0.0
                ? ShapeFactory.CreateShape(CommonEnums.EShape.Ellipse, ellipseParameter)
                : null;
        }

        public override UnitPoint GetNearestPointOnShape(UnitPoint referencePoint, CommonEnums.ENearestPointType type)
        {
            UnitPoint[] points = EllipseParam.Points;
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

        public override List<EndPointsInfo> GetEndPointsInfo()
        {
            return EllipseParam.IsFullEllipse
                ? []
                : [
                new(EllipseParam.StartPoint, EllipseParam.EndPoint)
            ];
        }

        public override UnitPoint CenterOfGravity()
        {
            return EllipseParam.CenterPoint;
        }

        public override double Area()
        {
            return Math.PI * EllipseParam.XRadius * EllipseParam.YRadius;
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

        internal override Entity GetDXFEntity()
        {
            (double major, double minor, double angle, double shift) = DxfAxes();
            (double sin, double cos) = Math.SinCos(ConversionHelper.DegressToRadians(angle));
            double start = EllipseParam.IsFullEllipse ? 0 : ToCurveParameter(EllipseParam.StartAngleR - shift);
            double end = EllipseParam.IsFullEllipse ? Math.Tau : ToCurveParameter(EllipseParam.EndAngleR - shift);
            return new DXFLibrary.Ellipse(EllipseParam.CenterPoint.XWhole, EllipseParam.CenterPoint.YWhole,
                major * cos, major * sin, minor / major, start, end, "0", OperationMode.ToColorCode());

            double ToCurveParameter(double angleR)
            {
                return Math.Atan2(major * Math.Sin(angleR), minor * Math.Cos(angleR));
            }
        }

        public override EntityObject GetNetDXFEntity()
        {
            (double major, double minor, double angle, double shift) = DxfAxes();
            netDxf.Entities.Ellipse ellipse = new(DxfGeometry.ToVector(EllipseParam.CenterPoint), 2 * major, 2 * minor)
            {
                Color = new AciColor(OperationMode.ToColorCode()),
                Rotation = angle
            };
            if (!EllipseParam.IsFullEllipse)
            {
                ellipse.StartAngle = (EllipseParam.StartAngleR - shift) * (180 / Math.PI);
                ellipse.EndAngle = (EllipseParam.EndAngleR - shift) * (180 / Math.PI);
            }
            return ellipse;
        }

        private (double Major, double Minor, double Angle, double Shift) DxfAxes()
        {
            return EllipseParam.XRadius >= EllipseParam.YRadius
                ? (EllipseParam.XRadius, EllipseParam.YRadius, EllipseParam.Angle, 0)
                : (EllipseParam.YRadius, EllipseParam.XRadius, EllipseParam.Angle + 90, Math.PI / 2);
        }

        protected override List<ISnapPoint> CalculateSnapPoints(CommonEnums.SnapPointMode snapPointMode, ICanvas? canvas, SnapPointSettings snapPointSettings, UnitPoint mousePoint, IDrawObject? newDrawingObject)
        {
            List<ISnapPoint> list = [];
            UnitPoint unitPoint_ = EllipseParam.Points[1];
            double num = LineHelper.LineAngle(EllipseParam.CenterPoint, unitPoint_);
            double num2 = num + 359.0;
            if (!EllipseParam.IsFullEllipse)
            {
                num *= 180.0 / Math.PI;
                num2 *= 180.0 / Math.PI;
                if (num2 < num)
                {
                    num2 += 360.0;
                }
            }
            int num3 = 0;
            ArgumentNullException.ThrowIfNull(snapPointSettings);
            if (snapPointSettings.QuadrantSnapPointEnable)
            {
                num3 = 90;
            }
            if (snapPointSettings.DivisionSnapPointEnable)
            {
                num3 = 45;
            }
            if (num3 > 0)
            {
                int num4 = 0;
                while (num < num2)
                {
                    UnitPoint pointOnEllipseUsingLinearEqn = EllipseHelper.GetPointOnEllipseUsingLinearEqn(EllipseParam, ConversionHelper.DegressToRadians(num4));
                    if (EllipseHelper.IsPointOnEllipse(EllipseParam, pointOnEllipseUsingLinearEqn))
                    {
                        ISnapPoint snapPoint = (snapPointMode != CommonEnums.SnapPointMode.Calculative) ? new VertextSnapPoint(this, pointOnEllipseUsingLinearEqn) : ((SnapPointBase)new QuadrantSnapPoint(this, pointOnEllipseUsingLinearEqn));
                        list.Add(snapPoint);
                    }
                    num += num3;
                    num4 += num3;
                }
            }
            if (!EllipseParam.IsFullEllipse && (snapPointSettings.QuadrantSnapPointEnable || snapPointSettings.DivisionSnapPointEnable))
            {
                UnitPoint pointOnEllipseUsingLinearEqn2 = EllipseHelper.GetPointOnEllipseUsingLinearEqn(EllipseParam, ConversionHelper.DegressToRadians(num));
                VertextSnapPoint item = new(this, pointOnEllipseUsingLinearEqn2);
                list.Add(item);
                pointOnEllipseUsingLinearEqn2 = EllipseHelper.GetPointOnEllipseUsingLinearEqn(EllipseParam, ConversionHelper.DegressToRadians(num2));
                item = new VertextSnapPoint(this, pointOnEllipseUsingLinearEqn2);
                list.Add(item);
            }
            if (snapPointSettings.CenterSnapPointEnable)
            {
                CenterSnapPoint item2 = new(this, EllipseParam.CenterPoint);
                list.Add(item2);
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
                if (snapPointSettings.TangentSnapPointEnable)
                {
                    UnitPoint unitPoint2 = SnapPointHelper.FindTangentSnap(canvas, newDrawingObject, this, mousePoint);
                    if (unitPoint2 != UnitPoint.Empty)
                    {
                        list.Add(new TangentSnapPoint(this, unitPoint2));
                    }
                }
                if (snapPointSettings.IntersectSnapPointEnable && canvas?.DataModel.ActiveDrawingObjects.Count >= 2)
                {
                    list.AddRange(CalculateIntersectingSnapPoints(canvas, mousePoint));
                }
                if (snapPointSettings.NearestSnapPointEnable)
                {
                    UnitPoint unitPoint3 = SnapPointHelper.FindDirectionalSnap(canvas, newDrawingObject, this);
                    if (unitPoint3 != UnitPoint.Empty)
                    {
                        list.Add(new NearestSnapPoint(this, unitPoint3));
                    }
                }
            }
            return list;
        }

        protected override void NonCalculativeSnapPoints(ICanvas? canvas, SnapPointSettings snapPointSettings, UnitPoint mousePoint, IDrawObject? newDrawingObject)
        {
            List<ISnapPoint> list = [];
            UnitPoint unitPoint_ = EllipseParam.Points[1];
            double num = LineHelper.LineAngle(EllipseParam.CenterPoint, unitPoint_);
            double num2 = num + 359.0;
            if (!EllipseParam.IsFullEllipse)
            {
                num *= 180.0 / Math.PI;
                num2 *= 180.0 / Math.PI;
                if (num2 < num)
                {
                    num2 += 360.0;
                }
            }
            int num3 = 45;
            int num4 = 0;
            while (num < num2)
            {
                UnitPoint pointOnEllipseUsingLinearEqn = EllipseHelper.GetPointOnEllipseUsingLinearEqn(EllipseParam, ConversionHelper.DegressToRadians(num4));
                if (EllipseHelper.IsPointOnEllipse(EllipseParam, pointOnEllipseUsingLinearEqn))
                {
                    VertextSnapPoint item = new(this, pointOnEllipseUsingLinearEqn);
                    list.Add(item);
                }
                num += num3;
                num4 += num3;
            }
            if (!EllipseParam.IsFullEllipse)
            {
                list = [];
                UnitPoint pointOnEllipseUsingLinearEqn2 = EllipseHelper.GetPointOnEllipseUsingLinearEqn(EllipseParam, ConversionHelper.DegressToRadians(num));
                VertextSnapPoint item2 = new(this, pointOnEllipseUsingLinearEqn2);
                list.Add(item2);
                pointOnEllipseUsingLinearEqn2 = EllipseHelper.GetPointOnEllipseUsingLinearEqn(EllipseParam, ConversionHelper.DegressToRadians(num2));
                item2 = new VertextSnapPoint(this, pointOnEllipseUsingLinearEqn2);
                list.Add(item2);
            }
            ShapeParam.AddNonCalculativeSnapPoints(CommonEnums.SnapPointType.VertexSnapPoint, list);
            list = [];
            CenterSnapPoint item3 = new(this, EllipseParam.CenterPoint);
            list.Add(item3);
            ShapeParam.AddNonCalculativeSnapPoints(CommonEnums.SnapPointType.CenterSnapPoint, list);
        }
    }
}
