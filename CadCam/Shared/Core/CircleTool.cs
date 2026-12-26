using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.CAM.ImportExport;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.ImportExport;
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

namespace SteelsFab.CadCam.Shared.Core
{
    internal partial class CircleTool : IDrawObject
    {
        public CircleParameter CircleParam => (CircleParameter)ShapeParam;

        public override CommonEnums.EShape ObjectType => CommonEnums.EShape.Circle;

        public override int MaxDrawingPoints => 2;

        public override bool IsCloseShape => true;

        public static CircleTool GetCircle(CircleParameter circleParameter)
        {
            return new CircleTool(circleParameter);
        }

        private CircleTool(CircleParameter circleParameter)
        {
            ShapeParam = new CircleParameter(circleParameter);
        }

        protected override IDrawObject CloneMembers()
        {
            return GetCircle(CircleParam);
        }

        public override CommonEnums.EDrawObjectMouseDown GetMouseDownDrawingStatus()
        {
            return PointToDraw != 0 ? CommonEnums.EDrawObjectMouseDown.DoneRepeatNew : CommonEnums.EDrawObjectMouseDown.Continue;
        }

        public override void DrawShapeDx(CanvasRenderTarget target, ICanvas canvas, Avalonia.Media.IBrush lineBrush, Avalonia.Media.IDashStyle? strokeStyle, float strokeWidth)
        {
            Display.DrawCircle(target, lineBrush, strokeStyle, strokeWidth, CircleParam.CenterPoint, (float)CircleParam.Radius);
        }

        public override string GetInfoAsString()
        {
            return string.Format(CultureInfo.CurrentCulture, CustomResourceManager.GetUIMessage("CIRCLE") + " :" + CustomResourceManager.GetUIMessage("CENTER_POINT") + "={0} : {1} | " + CustomResourceManager.GetUIMessage("RADIUS") + "={2}", CircleParam.CenterPoint.X.RoundToThreePrecision().ToString(CultureInfo.CurrentCulture), CircleParam.CenterPoint.Y.RoundToThreePrecision().ToString(CultureInfo.CurrentCulture), CircleParam.Radius.RoundToThreePrecision().ToString(CultureInfo.CurrentCulture));
        }

        public override RectangleF GetRectangle()
        {
            return ScreenUtils.GetRect(CircleParam.CenterPoint, CircleParam.Radius);
        }

        public override Envelope GetEnvelope()
        {
            return ScreenUtils.GetEnvelopeAround(CircleParam.CenterPoint, CircleParam.Radius, CircleParam.Radius);
        }

        public override bool GetPointInShape(ICanvas canvas, UnitPoint point)
        {
            ArgumentNullException.ThrowIfNull(canvas);
            return CircleHelper.IsPointInCircle(CircleParam.CenterPoint, CircleParam.Radius, point, canvas.CoOrdinateSys.GetHitWidth());
        }

        public override int IsHitPoint(ICanvas canvas, UnitPoint pointToCheck)
        {
            PointToEdit = -1;
            int num = 0;
            while (true)
            {
                if (num < ShapeParam.Points.Length)
                {
                    ArgumentNullException.ThrowIfNull(canvas);
                    if (CircleHelper.IsPointInCircle(ShapeParam.Points[num], CircleParam.Radius, pointToCheck, canvas.CoOrdinateSys.GetHitWidth()))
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
            return CircleParam.CenterPoint;
        }

        internal override Entity GetDXFEntity()
        {
            return new DXFLibrary.Circle(CircleParam.CenterPoint.XWhole, CircleParam.CenterPoint.YWhole, CircleParam.Radius, "0", OperationMode.ToColorCode());
        }

        public override void GetGCodeEntity(StreamWriter sr, bool hasBevelLead = false, BevelCuttingType bevelCutting = BevelCuttingType.Side)
        {
            UnitPoint startPoint = CircleParam.AnglePoint(0.0);
            UnitPoint otherUnitPoint = CircleParam.AnglePoint(90.0);
            UnitPoint thirdUnitPoint = CircleParam.AnglePoint(180.0);
            UnitPoint fourthUnitPoint = CircleParam.AnglePoint(270.0);
            sr.WriteGcodeLine("G00 X" + Convert.ToDouble(CircleParam.CenterPoint.X) + " Y" + Convert.ToSingle(CircleParam.CenterPoint.Y));
            sr.WriteGcodeLine("G00 X" + Convert.ToDouble(fourthUnitPoint.X) + " Y" + Convert.ToSingle(fourthUnitPoint.Y));
            UnitPoint unitPoint = CircleParam.CenterPoint.Subtract(fourthUnitPoint);
            sr.WriteGcodeLine("G03 X" + Math.Round(startPoint.X, 1) + " Y" + Math.Round(startPoint.Y, 1) + " I" + Math.Round(unitPoint.X, 1) + " J" + Math.Round(unitPoint.Y, 1));
            unitPoint = CircleParam.CenterPoint.Subtract(startPoint);
            sr.WriteGcodeLine("G03 X" + Math.Round(otherUnitPoint.X, 1) + " Y" + Math.Round(otherUnitPoint.Y, 1) + " I" + Math.Round(unitPoint.X, 1) + " J" + Math.Round(unitPoint.Y, 1));
            unitPoint = CircleParam.CenterPoint.Subtract(otherUnitPoint);
            sr.WriteGcodeLine("G03 X" + Math.Round(thirdUnitPoint.X, 1) + " Y" + Math.Round(thirdUnitPoint.Y, 1) + " I" + Math.Round(unitPoint.X, 1) + " J" + Math.Round(unitPoint.Y, 1));
            unitPoint = CircleParam.CenterPoint.Subtract(thirdUnitPoint);
            sr.WriteGcodeLine("G03 X" + Math.Round(fourthUnitPoint.X, 1) + " Y" + Math.Round(fourthUnitPoint.Y, 1) + " I" + Math.Round(unitPoint.X, 1) + " J" + Math.Round(unitPoint.Y, 1));
            sr.WriteGcodeLine("G00 X" + Convert.ToDouble(CircleParam.CenterPoint.X) + " Y" + Convert.ToSingle(CircleParam.CenterPoint.Y));
        }

        public override void ScaleShape(SizeF scaleSize, UnitPoint referencePoint)
        {
            UnitPoint[] array = new UnitPoint[ShapeParam.Points.Length];
            for (int i = 1; i <= ShapeParam.Points.Length; i++)
            {
                ref UnitPoint reference = ref array[i - 1];
                reference = PointHelper.GetScallingOffset(ShapeParam.Points[i - 1], scaleSize, referencePoint);
            }
            CircleParam.Radius *= scaleSize.Height;
            ShapeParam.Points = array;
        }

        public override UnitPoint[] GetPolylinePoints(bool isAllPoints)
        {
            double x = CircleParam.CenterPoint.X;
            double y = CircleParam.CenterPoint.Y;
            double radius = CircleParam.Radius;
            List<UnitPoint> list = [];
            int num = 36;
            if (isAllPoints)
            {
                num = 360;
            }
            else if (CircleParam.Radius > 200.0)
            {
                num = 40;
            }
            else if (CircleParam.Radius > 50.0)
            {
                num = 20;
            }
            else if (CircleParam.Radius == 0.0)
            {
                return [CircleParam.CenterPoint];
            }
            int angleStep = 360 / num;
            for (int i = 0; i < 360; i += angleStep)
            {
                list.Add(new UnitPoint
                {
                    X = (Common.DTORXArray[i] * radius) + x,
                    Y = (Common.DTORYArray[i] * radius) + y
                });
            }
            UnitPoint firstUnitPoint = LineHelper.LineMidpoint(list[1], list[2]);
            double pointerDistance = Math.Abs(PointHelper.Distance(firstUnitPoint, CircleParam.CenterPoint));
            double radialOffset = (CircleParam.Radius * CircleParam.Radius / pointerDistance) - CircleParam.Radius;
            double offsetRatio = radialOffset / CircleParam.Radius;
            List<UnitPoint> unitPoints = [];
            int count = list.Count;
            for (int j = 1; j < count; j++)
            {
                double offsetX = offsetRatio * (list[j].XWhole - CircleParam.CenterPoint.XWhole);
                double offsetY = offsetRatio * (list[j].YWhole - CircleParam.CenterPoint.YWhole);
                unitPoints.Add(new UnitPoint(list[j].XWhole + offsetX, list[j].YWhole + offsetY));
            }
            unitPoints.Insert(0, list.First());
            unitPoints.Add(list.First());
            return [.. unitPoints];
        }

        public override UnitPoint[] GetPolyLinePointsForDirection()
        {
            if (CircleParam.Radius == 0.0)
            {
                return [CircleParam.CenterPoint];
            }
            double x = CircleParam.CenterPoint.X;
            double y = CircleParam.CenterPoint.Y;
            double radius = CircleParam.Radius;
            List<UnitPoint> list = [];
            int num = 90;
            for (int i = 0; i < 360; i += num)
            {
                list.Add(new UnitPoint
                {
                    X = (Common.DTORXArray[i] * radius) + x,
                    Y = (Common.DTORYArray[i] * radius) + y
                });
            }
            UnitPoint firstUnitPoint = LineHelper.LineMidpoint(list[1], list[2]);
            double pointerDistance = Math.Abs(PointHelper.Distance(firstUnitPoint, CircleParam.CenterPoint));
            double radialOffset = (CircleParam.Radius * CircleParam.Radius / pointerDistance) - CircleParam.Radius;
            double offsetRatio = radialOffset / CircleParam.Radius;
            List<UnitPoint> unitPoints = [];
            int count = list.Count;
            for (int j = 1; j < count; j++)
            {
                double offsetX = offsetRatio * (list[j].XWhole - CircleParam.CenterPoint.XWhole);
                double offsetY = offsetRatio * (list[j].YWhole - CircleParam.CenterPoint.YWhole);
                unitPoints.Add(new UnitPoint(list[j].XWhole + offsetX, list[j].YWhole + offsetY));
            }
            unitPoints.Insert(0, list.First());
            unitPoints.Add(list.First());
            return [.. unitPoints];
        }

        public override IDrawObject? Offset(double offsetBy, bool isInsideOffset, CloseShapeTool closeShape, bool canResolveLoops = true)
        {
            CircleParameter circleParameter = OffsetHelper.OffsetCircle(CircleParam, offsetBy, isInsideOffset);
            return !(circleParameter.Radius > 0.0) ? null : ShapeFactory.CreateShape(CommonEnums.EShape.Circle, circleParameter);
        }

        public override UnitPoint GetNearestPointOnShape(UnitPoint referencePoint, CommonEnums.ENearestPointType type)
        {
            return CircleHelper.NearestPointOnCircle(CircleParam.CenterPoint, CircleParam.Radius, referencePoint, 0.0);
        }

        public override List<EndPointsInfo> GetEndPointsInfo()
        {
            // A full circle has no open endpoints. Returning an empty collection keeps
            // endpoint-based helpers safe without inventing a seam point.
            return [];
        }

        public override UnitPoint CenterOfGravity()
        {
            return CircleParam.CenterPoint;
        }

        public override double Area()
        {
            return Math.PI * CircleParam.Radius * CircleParam.Radius;
        }

        public override UnitPoint Minimum()
        {
            return new UnitPoint(CircleParam.CenterPoint.XWhole - CircleParam.Radius, CircleParam.CenterPoint.YWhole - CircleParam.Radius);
        }

        public override UnitPoint Maximum()
        {
            return new UnitPoint(CircleParam.CenterPoint.XWhole + CircleParam.Radius, CircleParam.CenterPoint.YWhole + CircleParam.Radius);
        }

        public override EntityObject GetNetDXFEntity()
        {
            netDxf.Entities.Circle circle = DxfGeometry.CreateCircle(CircleParam.CenterPoint, CircleParam.Radius);
            circle.Color = new AciColor(OperationMode.ToColorCode());
            return circle;
        }

        protected override List<ISnapPoint> CalculateSnapPoints(CommonEnums.SnapPointMode snapPointMode, ICanvas? canvas, SnapPointSettings snapPointSettings, UnitPoint mousePoint, IDrawObject? newDrawingObject)
        {
            List<ISnapPoint> list = [];
            int i = 0;
            int num = 0;
            ArgumentNullException.ThrowIfNull(snapPointSettings);
            if (snapPointSettings.QuadrantSnapPointEnable)
            {
                num = 90;
            }
            if (snapPointSettings.DivisionSnapPointEnable)
            {
                num = 45;
            }
            if (num > 0)
            {
                for (; i < 359; i += num)
                {
                    double angle = ConversionHelper.DegressToRadians(i);
                    UnitPoint quadrantPoint = HitUtil.LineEndpointFloating(CircleParam.CenterPoint, angle, CircleParam.Radius, roundToWhole: false);
                    ISnapPoint snapPoint = (snapPointMode != CommonEnums.SnapPointMode.Calculative) ? new VertexSnapPoint(this, quadrantPoint) : ((SnapPointBase)new QuadrantSnapPoint(this, quadrantPoint));
                    list.Add(snapPoint);
                }
            }
            if (snapPointSettings.CenterSnapPointEnable)
            {
                CenterSnapPoint item = new(this, CircleParam.CenterPoint);
                list.Add(item);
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
                    UnitPoint tangentSnap = SnapPointHelper.FindTangentSnap(canvas, newDrawingObject, this, mousePoint);
                    if (tangentSnap != UnitPoint.Empty)
                    {
                        list.Add(new TangentSnapPoint(this, tangentSnap));
                    }
                }
                if (snapPointSettings.NearestSnapPointEnable)
                {
                    UnitPoint directionalSnap = SnapPointHelper.FindDirectionalSnap(canvas, newDrawingObject, this);
                    if (directionalSnap != UnitPoint.Empty)
                    {
                        list.Add(new NearestSnapPoint(this, directionalSnap));
                    }
                }
                if (snapPointSettings.IntersectSnapPointEnable && canvas?.DataModel.ActiveDrawingObjects.Count >= 2)
                {
                    list.AddRange(CalculateIntersectingSnapPoints(canvas, mousePoint));
                }
            }
            return list;
        }

        protected override void NonCalculativeSnapPoints(ICanvas? canvas, SnapPointSettings snapPointSettings, UnitPoint mousePoint, IDrawObject? newDrawingObject)
        {
            List<ISnapPoint> list = [];
            int i = 0;
            for (int num = 90; i < 359; i += num)
            {
                double otherAngle = ConversionHelper.DegressToRadians(i);
                UnitPoint quadrantPoint = HitUtil.LineEndpointFloating(CircleParam.CenterPoint, otherAngle, CircleParam.Radius, roundToWhole: false);
                ISnapPoint snapPoint = new VertexSnapPoint(this, quadrantPoint);
                list.Add(snapPoint);
            }
            ShapeParam.AddNonCalculativeSnapPoints(CommonEnums.SnapPointType.QuadrantSnapPoint, list);
            list = [];
            i = 0;
            for (int num = 45; i < 359; i += num)
            {
                double angle = ConversionHelper.DegressToRadians(i);
                UnitPoint unitPoint = HitUtil.LineEndpointFloating(CircleParam.CenterPoint, angle, CircleParam.Radius, roundToWhole: false);
                ISnapPoint otherSnapPoint = new VertexSnapPoint(this, unitPoint);
                list.Add(otherSnapPoint);
            }
            ShapeParam.AddNonCalculativeSnapPoints(CommonEnums.SnapPointType.DivisionSnapPoint, list);
            ArgumentNullException.ThrowIfNull(snapPointSettings);
            if (snapPointSettings.CenterSnapPointEnable)
            {
                list = [];
                CenterSnapPoint item = new(this, CircleParam.CenterPoint);
                list.Add(item);
                ShapeParam.AddNonCalculativeSnapPoints(CommonEnums.SnapPointType.CenterSnapPoint, list);
            }
        }

        public override void GetLXDEntity(List<LXDEntity> list, UnitPoint pointOnShape)
        {
            LXDEntity lXDEntity = new(CommonEnums.EShape.Circle);
            double num = LineHelper.LineAngleR(CircleParam.CenterPoint, pointOnShape, 0.0);
            double bulge = 0.414213562373095;
            lXDEntity.AddCordinate(pointOnShape, bulge);
            num += 1.5708;
            UnitPoint unitPoint = CircleHelper.PointOnCircle(CircleParam.CenterPoint, CircleParam.Radius, num);
            lXDEntity.AddCordinate(unitPoint, bulge);
            num += 1.5708;
            unitPoint = CircleHelper.PointOnCircle(CircleParam.CenterPoint, CircleParam.Radius, num);
            lXDEntity.AddCordinate(unitPoint, bulge);
            num += 1.5708;
            unitPoint = CircleHelper.PointOnCircle(CircleParam.CenterPoint, CircleParam.Radius, num);
            lXDEntity.AddCordinate(unitPoint, bulge);
            lXDEntity.AddCordinate(pointOnShape);
            ArgumentNullException.ThrowIfNull(list);
            list.Add(lXDEntity);
        }
    }
}
