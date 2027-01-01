using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.CAM.ImportExport;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.Rendering;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System;
using System.Globalization;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using SteelsFab.CommonResources;
using netDxf;
using netDxf.Entities;
using SteelsFab.CadCam.Shared.DXFLibrary;
using SteelsFab.CadCam.CAM.Commands;

namespace SteelsFab.CadCam.Shared.Core
{
    internal class CurveTool : IDrawObject
    {
        public CurveParameter CurveParam => (CurveParameter)ShapeParam;

        public override CommonEnums.EShape ObjectType => CommonEnums.EShape.Curve;

        public override int MaxDrawingPoints => 5;

        public override bool IsCloseShape => false;

        public static CurveTool GetCurve(CurveParameter curveParameter)
        {
            CurveTool curveTool = new(curveParameter);
            ArgumentNullException.ThrowIfNull(curveParameter);
            curveParameter.CloneExtraPropertiesTo(curveTool.CurveParam);
            return curveTool;
        }

        private CurveTool(CurveParameter curveParameter)
        {
            ShapeParam = new CurveParameter(curveParameter);
        }

        protected override IDrawObject CloneMembers()
        {
            CurveTool curve = GetCurve(CurveParam);
            curve.CurveParam.OriginalDrawing = CurveParam.OriginalDrawing;
            return curve;
        }

        public override CommonEnums.EDrawObjectMouseDown GetMouseDownDrawingStatus()
        {
            return PointToDraw >= 4 ? CommonEnums.EDrawObjectMouseDown.Done : CommonEnums.EDrawObjectMouseDown.Continue;
        }

        public override void DrawShapeDx(CanvasRenderTarget target, ICanvas canvas, Avalonia.Media.IBrush lineBrush, Avalonia.Media.IDashStyle? strokeStyle, float strokeWidth)
        {
            if (CurveParam.Direction == CommonEnums.EArc3PDirection.kCW)
            {
                Display.DrawArc(target, lineBrush, strokeStyle, strokeWidth, CurveParam.EndPoint, CurveParam.StartPoint, (float)CurveParam.Radius, (float)CurveParam.SweepAngle);
            }
            else
            {
                Display.DrawArc(target, lineBrush, strokeStyle, strokeWidth, CurveParam.StartPoint, CurveParam.EndPoint, (float)CurveParam.Radius, (float)CurveParam.SweepAngle);
            }
        }

        public override string GetInfoAsString()
        {
            return string.Format(CultureInfo.CurrentCulture, CustomResourceManager.GetUIMessage("CURVE") + ": " + CustomResourceManager.GetUIMessage("CENTER_POINT") + "={0} : {1} | " + CustomResourceManager.GetUIMessage("START_POINT") + "={2} : {3} | " + CustomResourceManager.GetUIMessage("END_POINT") + "={4} : {5} | " + CustomResourceManager.GetUIMessage("RADIUS") + "={6} | SA={7} - {8} | Direction: {9} ", CurveParam.CenterPoint.Point.X.RoundToThreePrecision().ToString(CultureInfo.CurrentCulture), CurveParam.CenterPoint.Point.Y.RoundToThreePrecision().ToString(CultureInfo.CurrentCulture), CurveParam.StartPoint.X.RoundToThreePrecision().ToString(CultureInfo.CurrentCulture), CurveParam.StartPoint.Y.RoundToThreePrecision().ToString(CultureInfo.CurrentCulture), CurveParam.EndPoint.X.RoundToThreePrecision().ToString(CultureInfo.CurrentCulture), CurveParam.EndPoint.Y.RoundToThreePrecision().ToString(CultureInfo.CurrentCulture), CurveParam.Radius.RoundToThreePrecision().ToString(CultureInfo.CurrentCulture), CurveParam.StartAngle.RoundToThreePrecision().ToString(CultureInfo.CurrentCulture), CurveParam.EndAngle.RoundToThreePrecision().ToString(CultureInfo.CurrentCulture), CurveParam.Direction);
        }

        public override RectangleF GetRectangle()
        {
            return ScreenUtils.GetRect(CurveParam.StartPoint, CurveParam.EndPoint, CurveParam.CenterPoint, CurveParam.Radius, CurveParam.Direction);
        }

        public override Envelope GetEnvelope()
        {
            return ScreenUtils.GetEnvelope(CurveParam);
        }

        public override bool GetPointInShape(ICanvas canvas, UnitPoint point)
        {
            ArgumentNullException.ThrowIfNull(canvas);
            return ArcHelper.IsPointInCurve(CurveParam.CenterPoint, CurveParam.Radius, CurveParam.StartAngle, CurveParam.EndAngle, point, canvas.CoOrdinateSys.GetHitWidth(), CurveParam.Direction);
        }

        public override int IsHitPoint(ICanvas canvas, UnitPoint pointToCheck)
        {
            PointToEdit = -1;
            ArgumentNullException.ThrowIfNull(canvas);
            if (CircleHelper.PointInPoint(CurveParam.StartPoint, pointToCheck, canvas.CoOrdinateSys.GetHitWidth()))
            {
                PointToEdit = 2;
                return PointToEdit;
            }
            if (CircleHelper.PointInPoint(CurveParam.EndPoint, pointToCheck, canvas.CoOrdinateSys.GetHitWidth()))
            {
                PointToEdit = 3;
                return PointToEdit;
            }
            if (ArcHelper.IsPointInCurve(CurveParam.CenterPoint, CurveParam.Radius, CurveParam.StartAngle, CurveParam.EndAngle, pointToCheck, canvas.CoOrdinateSys.GetHitWidth(), CurveParam.Direction))
            {
                PointToEdit = 1;
                return PointToEdit;
            }
            return PointToEdit;
        }

        public override UnitPoint GetCenterPoint()
        {
            return CurveParam.CenterPoint;
        }

        public override void RotateShape(double degree, UnitPoint referencePoint)
        {
            UnitPoint[] array = new UnitPoint[ShapeParam.Points.Length];
            UnitPoint[] unitPoints = [.. ShapeParam.Points];
            if (CurveParam.Direction == CommonEnums.EArc3PDirection.kCW)
            {
                unitPoints = [.. unitPoints.Reverse()];
            }
            for (int i = 0; i < unitPoints.Length; i++)
            {
                ref UnitPoint reference = ref array[i];
                reference = PointHelper.GetRotatedPoint(unitPoints[i], referencePoint, degree);
            }
            ShapeParam.Points = array;
            UnitPoint otherSecondUnitPoint = array[0];
            UnitPoint firstUnitPoint = array[1];
            UnitPoint secondUnitPoint = array[2];
            CurveParam.StartAngle = LineHelper.LineAngle(firstUnitPoint, otherSecondUnitPoint);
            CurveParam.EndAngle = LineHelper.LineAngle(firstUnitPoint, secondUnitPoint);
        }

        public override void ScaleShape(SizeF scaleSize, UnitPoint referencePoint)
        {
            UnitPoint[] array = new UnitPoint[ShapeParam.Points.Length];
            for (int i = 1; i <= ShapeParam.Points.Length; i++)
            {
                ref UnitPoint reference = ref array[i - 1];
                reference = PointHelper.GetScallingOffset(ShapeParam.Points[i - 1], scaleSize, referencePoint);
            }
            CurveParam.Radius = PointHelper.Distance(array[0], array[1]);
            ShapeParam.Points = array;
        }

        public override UnitPoint[] GetPolylinePoints(bool isAllPoints)
        {
            double sweepAngle = Math.Abs(CurveParam.SweepAngle);
            return GetPolylinePoints(isAllPoints ? (int)sweepAngle : sweepAngle < 10.0 ? sweepAngle : sweepAngle / 10.0);
        }

        public override UnitPoint[] GetPolyLinePointsForDirection()
        {
            return GetPolylinePoints(segmentCount: 4.0);
        }

        private UnitPoint[] GetPolylinePoints(double segmentCount)
        {
            double startAngle = CurveParam.StartAngle;
            double endAngle = CurveParam.EndAngle;
            startAngle = (startAngle < 0.0 ? startAngle + 360.0 : startAngle) % 360.0;
            endAngle = (endAngle < 0.0 ? endAngle + 360.0 : endAngle) % 360.0;
            double roundedSweep = Math.Round(Math.Abs(CurveParam.SweepAngle));
            roundedSweep = (roundedSweep == 0.0) ? 1.0 : roundedSweep;
            double angleStep = roundedSweep / (segmentCount - 2.0) * (Math.PI / 180.0);
            if (angleStep < 0.0)
            {
                angleStep = Math.PI / 180.0;
            }
            double start = startAngle * (Math.PI / 180.0);
            double end = endAngle * (Math.PI / 180.0);
            List<UnitPoint> list = [PointAt(start)];
            if (CurveParam.Direction == CommonEnums.EArc3PDirection.kCW)
            {
                double from = start;
                if (startAngle < endAngle)
                {
                    for (double angle = start - angleStep; angle >= 0.0; angle -= angleStep)
                    {
                        list.Add(PointAt(angle));
                    }
                    from = Math.PI * 2.0;
                }
                for (double angle = from - angleStep; angle > end; angle -= angleStep)
                {
                    list.Add(PointAt(angle));
                }
            }
            else
            {
                double from = start;
                if (startAngle > endAngle)
                {
                    for (double angle = start + angleStep; angle <= Math.PI * 2.0; angle += angleStep)
                    {
                        list.Add(PointAt(angle));
                    }
                    from = 0.0;
                }
                for (double angle = from + angleStep; angle < end; angle += angleStep)
                {
                    list.Add(PointAt(angle));
                }
            }
            list.Add(PointAt(end));
            if (list.Count <= 2)
            {
                return [.. list];
            }

            // The points between the ends move outwards, so that the lines between them touch the arc instead of cutting it short.
            UnitPoint center = CurveParam.CenterPoint;
            double radius = CurveParam.Radius;
            double distance = PointHelper.Distance(LineHelper.LineMidpoint(list[1], list[2]), center);
            double radialOffset = (radius * radius / distance) - radius;
            for (int i = 1; i < list.Count - 1; i++)
            {
                UnitPoint spoke = list[i] - center;
                list[i] += new UnitPoint(radialOffset * spoke.XWhole / radius, radialOffset * spoke.YWhole / radius);
            }
            return [.. list];
        }

        private UnitPoint PointAt(double radians)
        {
            return new UnitPoint
            {
                X = (Math.Cos(radians) * CurveParam.Radius) + CurveParam.CenterPoint.XWhole,
                Y = (Math.Sin(radians) * CurveParam.Radius) + CurveParam.CenterPoint.YWhole
            };
        }

        public override IDrawObject? Offset(double offsetBy, bool isInsideOffset, CloseShapeTool closeShape, bool canResolveLoops = true)
        {
            CurveParameter curveParameter = OffsetHelper.OffsetCurve(CurveParam, offsetBy, isInsideOffset, closeShape);
            return !(curveParameter.Radius < CommonConstants.MMScan) ? ShapeFactory.CreateShape(CommonEnums.EShape.Curve, curveParameter) : null;
        }

        internal override Entity GetDXFEntity()
        {
            return CurveParam.Direction != CommonEnums.EArc3PDirection.kCW
                ? new DXFLibrary.Arc(CurveParam.CenterPoint.XWhole, CurveParam.CenterPoint.YWhole, CurveParam.Radius, CurveParam.StartAngle, CurveParam.EndAngle, "0", OperationMode.ToColorCode())
                : new DXFLibrary.Arc(CurveParam.CenterPoint.XWhole, CurveParam.CenterPoint.YWhole, CurveParam.Radius, CurveParam.EndAngle, CurveParam.StartAngle, "0", OperationMode.ToColorCode());
        }

        public override void GetGCodeEntity(StreamWriter sr, bool hasBevelLead, BevelCuttingType bevelCutting = BevelCuttingType.Side)
        {
            double num = CurveParam.StartAngle % 360.0;
            double normalizedEndAngle = CurveParam.EndAngle % 360.0;
            if (CurveParam.Direction != CommonEnums.EArc3PDirection.kCCW || normalizedEndAngle >= num)
            {
            }
            string text = string.Empty;
            _ = ShapeParam.HasBevel() ? ShapeParam.Bevel.CAxisEndAngle : double.NaN;
            if (ShapeParam.HasBevel())
            {
                double cAxisEndAngle = ShapeParam.Bevel.CAxisEndAngle;
                text = ExportGCodeCommand.GetBevelString(ShapeParam.Bevel, cAxisEndAngle, bevelCutting);
            }
            if (string.IsNullOrEmpty(text) && hasBevelLead && bevelCutting == BevelCuttingType.Side)
            {
                text = string.Format(CultureInfo.CurrentCulture, ExportGCodeCommand.DefaultBevelFormat, "+0", "+0");
            }
            string command = (CurveParam.Direction == CommonEnums.EArc3PDirection.kCCW) ? "G03 X" : "G02 X";
            UnitPoint unitPoint = CurveParam.CenterPoint.Subtract(CurveParam.StartPoint);
            string empty = (command + Math.Round(CurveParam.EndPoint.X, 1) + " Y" + Math.Round(CurveParam.EndPoint.Y, 1) + " I" + Math.Round(unitPoint.X, 1) + " J" + Math.Round(unitPoint.Y, 1) + text).Trim();
            sr.WriteGcodeLine(empty);
        }

        public override UnitPoint GetNearestPointOnShape(UnitPoint referencePoint, CommonEnums.ENearestPointType type)
        {
            double angle = (CurveParam.StartAngle + CurveParam.EndAngle) / 2.0;
            return CurveParam.AnglePoint(angle);
        }

        public override List<EndPointsInfo> GetEndPointsInfo()
        {
            List<EndPointsInfo> list = [new EndPointsInfo(CurveParam.StartPoint, CurveParam.EndPoint)];
            return list;
        }

        public override UnitPoint CenterOfGravity()
        {
            UnitPoint firstUnitPoint = LineHelper.LineMidpoint(CurveParam.StartPoint, CurveParam.EndPoint);
            return LineHelper.LineMidpoint(firstUnitPoint, CurveParam.ArcCenter);
        }

        public override double Area()
        {
            double sweepAngle = CurveParam.SweepAngle;
            return CurveParam.Radius * CurveParam.Radius / 2.0 * ((Math.PI / 180.0 * sweepAngle) - Math.Sin(ConversionHelper.DegressToRadians(sweepAngle)));
        }

        public override UnitPoint Minimum()
        {
            double minimumX = CurveParam.IsAngleOnCurve(180.0, CommonConstants.IntersectionTestTolerance)
                ? CurveParam.CenterPoint.XWhole - CurveParam.Radius
                : (CurveParam.StartPoint.XWhole < CurveParam.EndPoint.XWhole) ? CurveParam.StartPoint.XWhole : CurveParam.EndPoint.XWhole;
            double minimumY = CurveParam.IsAngleOnCurve(270.0, CommonConstants.IntersectionTestTolerance)
                ? CurveParam.CenterPoint.YWhole - CurveParam.Radius
                : (CurveParam.StartPoint.YWhole < CurveParam.EndPoint.YWhole) ? CurveParam.StartPoint.YWhole : CurveParam.EndPoint.YWhole;
            return new UnitPoint(minimumX, minimumY);
        }

        public override UnitPoint Maximum()
        {
            double maximumX = CurveParam.IsAngleOnCurve(180.0, CommonConstants.IntersectionTestTolerance)
                ? CurveParam.CenterPoint.XWhole + CurveParam.Radius
                : (CurveParam.StartPoint.XWhole > CurveParam.EndPoint.XWhole) ? CurveParam.StartPoint.XWhole : CurveParam.EndPoint.XWhole;
            double maximumY = CurveParam.IsAngleOnCurve(270.0, CommonConstants.IntersectionTestTolerance)
                ? CurveParam.CenterPoint.YWhole + CurveParam.Radius
                : (CurveParam.StartPoint.YWhole > CurveParam.EndPoint.YWhole) ? CurveParam.StartPoint.YWhole : CurveParam.EndPoint.YWhole;
            return new UnitPoint(maximumX, maximumY);
        }

        public override void GetLXDEntity(List<LXDEntity> list, UnitPoint pointOnShape)
        {
            LXDEntity lXDEntity = new(CommonEnums.EShape.Curve);
            double bulge = ConversionHelper.CalculateBulge(CurveParam.Direction == CommonEnums.EArc3PDirection.kCW, CurveParam.StartAngle, CurveParam.EndAngle);
            lXDEntity.AddCordinate(CurveParam.StartPoint, bulge);
            lXDEntity.AddCordinate(CurveParam.EndPoint);
            ArgumentNullException.ThrowIfNull(list);
            list.Add(lXDEntity);
        }

        public override EntityObject GetNetDXFEntity()
        {
            if (CurveParam.Direction != CommonEnums.EArc3PDirection.kCW)
            {
                netDxf.Entities.Arc arc = new(new Vector2(CurveParam.CenterPoint.XWhole, CurveParam.CenterPoint.YWhole), CurveParam.Radius, CurveParam.StartAngle, CurveParam.EndAngle)
                {
                    Color = new AciColor(OperationMode.ToColorCode())
                };
                return arc;
            }
            netDxf.Entities.Arc otherArc = new(new Vector2(CurveParam.CenterPoint.XWhole, CurveParam.CenterPoint.YWhole), CurveParam.Radius, CurveParam.EndAngle, CurveParam.StartAngle)
            {
                Color = new AciColor(OperationMode.ToColorCode())
            };
            return otherArc;
        }
    }
}
