using SteelsFab.CadCam.CAM.Bevel;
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

namespace SteelsFab.CadCam.Shared.Core
{
    internal partial class Arc3Tool : IDrawObject
    {
        public Arc3Parameter Arc3Param => (Arc3Parameter)ShapeParam;

        public override CommonEnums.EShape ObjectType => CommonEnums.EShape.Arc3;

        public override int MaxDrawingPoints => 4;

        public override bool IsCloseShape => false;

        public static Arc3Tool GetArc(Arc3Parameter arc3Parameter0)
        {
            return new Arc3Tool(arc3Parameter0);
        }

        private Arc3Tool(Arc3Parameter arc3Parameter)
        {
            ShapeParam = new Arc3Parameter(arc3Parameter);
        }

        protected override IDrawObject CloneMembers()
        {
            return GetArc(Arc3Param);
        }

        public override CommonEnums.EDrawObjectMouseDown GetMouseDownDrawingStatus()
        {
            return PointToDraw < 3 ? CommonEnums.EDrawObjectMouseDown.Continue : CommonEnums.EDrawObjectMouseDown.DoneRepeatNew;
        }

        public override void DrawShapeDx(CanvasRenderTarget target, ICanvas canvas, Avalonia.Media.IBrush lineBrush, Avalonia.Media.IDashStyle? strokeStyle, float strokeWidth)
        {
            Arc3Parameter arc3Param = Arc3Param;
            if (!arc3Param.IsPointsInLine() && arc3Param.Radius > 0.0 && arc3Param.Radius < 100000000.0)
            {
                Display.DrawArcByDirection(target, lineBrush, strokeStyle, strokeWidth, arc3Param.P1, arc3Param.P3, (float)arc3Param.Radius, (float)arc3Param.SweepAngle, arc3Param.Direction);
            }
        }

        public override string GetInfoAsString()
        {
            return string.Format(CultureInfo.CurrentCulture, CustomResourceManager.GetUIMessage("ARC") + ": " + CustomResourceManager.GetUIMessage("CENTER_POINT") + "={0} : {1} | " + CustomResourceManager.GetUIMessage("START_POINT") + "={2} : {3} | " + CustomResourceManager.GetUIMessage("END_POINT") + "={4} : {5} | " + CustomResourceManager.GetUIMessage("RADIUS") + "={6} | SA={7} | EA={8} ", Arc3Param.CenterPoint.X.RoundToThreePrecision().ToString(CultureInfo.CurrentCulture), Arc3Param.CenterPoint.Y.RoundToThreePrecision().ToString(CultureInfo.CurrentCulture), Arc3Param.P1.X.RoundToThreePrecision().ToString(CultureInfo.CurrentCulture), Arc3Param.P1.Y.RoundToThreePrecision().ToString(CultureInfo.CurrentCulture), Arc3Param.P3.X.RoundToThreePrecision().ToString(CultureInfo.CurrentCulture), Arc3Param.P3.Y.RoundToThreePrecision().ToString(CultureInfo.CurrentCulture), Arc3Param.Radius.RoundToThreePrecision().ToString(CultureInfo.CurrentCulture), Arc3Param.StartAngle.RoundToThreePrecision().ToString(CultureInfo.CurrentCulture), Arc3Param.EndAngle.RoundToThreePrecision().ToString(CultureInfo.CurrentCulture));
        }

        public override RectangleF GetRectangle()
        {
            return ScreenUtils.GetRect(Arc3Param.CenterPoint, Arc3Param.Radius);
        }

        public override Envelope GetEnvelope()
        {
            return ScreenUtils.GetArcEnvelope(Arc3Param.Direction, Arc3Param.P1, Arc3Param.P3, Arc3Param.StartAngle, Arc3Param.EndAngle, Arc3Param.CenterPoint, Arc3Param.Radius);
        }

        public override bool GetPointInShape(ICanvas canvas, UnitPoint point)
        {
            ArgumentNullException.ThrowIfNull(canvas);
            return ArcHelper.IsPointInCurve(Arc3Param.CenterPoint, Arc3Param.Radius, Arc3Param.StartAngle, Arc3Param.EndAngle, point, canvas.CoOrdinateSys.GetHitWidth(), Arc3Param.Direction);
        }

        public override int IsHitPoint(ICanvas canvas, UnitPoint pointToCheck)
        {
            PointToEdit = -1;
            ArgumentNullException.ThrowIfNull(canvas);
            if (CircleHelper.PointInPoint(Arc3Param.P1, pointToCheck, canvas.CoOrdinateSys.GetHitWidth()))
            {
                PointToEdit = 0;
                return PointToEdit;
            }
            if (CircleHelper.PointInPoint(Arc3Param.P3, pointToCheck, canvas.CoOrdinateSys.GetHitWidth()))
            {
                PointToEdit = Arc3Param.IsArc2() ? 1 : 2;
                return PointToEdit;
            }
            if (Arc3Param.IsArc2())
            {
                if (ArcHelper.IsPointInCurve(Arc3Param.CenterPoint, Arc3Param.Radius, Arc3Param.StartAngle, Arc3Param.EndAngle, pointToCheck, canvas.CoOrdinateSys.GetHitWidth(), Arc3Param.Direction))
                {
                    PointToEdit = 2;
                    return PointToEdit;
                }
            }
            else if (CircleHelper.PointInPoint(Arc3Param.P2, pointToCheck, canvas.CoOrdinateSys.GetHitWidth()))
            {
                PointToEdit = 1;
                return PointToEdit;
            }
            return PointToEdit;
        }

        public override UnitPoint GetCenterPoint()
        {
            return Arc3Param.CenterPoint;
        }

        public override void RotateShape(double degree, UnitPoint referencePoint)
        {
            UnitPoint[] array = new UnitPoint[ShapeParam.Points.Length];
            for (int i = 0; i < ShapeParam.Points.Length; i++)
            {
                ref UnitPoint reference = ref array[i];
                reference = PointHelper.GetRotatedPoint(ShapeParam.Points[i], referencePoint, degree);
            }
            ShapeParam.Points = array;
        }

        public override UnitPoint Minimum()
        {
            ArcParameter arcParameter = new(Arc3Param.CenterPoint, Arc3Param.Radius, Arc3Param.StartAngle, Arc3Param.EndAngle);
            double minimumX = arcParameter.IsAngleOnArc(180.0, CommonConstants.IntersectionTestTolerance)
                ? arcParameter.CenterPoint.XWhole - arcParameter.Radius
                : (arcParameter.StartPoint.XWhole < arcParameter.EndPoint.XWhole) ? arcParameter.StartPoint.XWhole : arcParameter.EndPoint.XWhole;
            double minimumY = arcParameter.IsAngleOnArc(270.0, CommonConstants.IntersectionTestTolerance)
                ? arcParameter.CenterPoint.YWhole - arcParameter.Radius
                : (arcParameter.StartPoint.YWhole < arcParameter.EndPoint.YWhole) ? arcParameter.StartPoint.YWhole : arcParameter.EndPoint.YWhole;
            return new UnitPoint(minimumX, minimumY);
        }

        public override UnitPoint Maximum()
        {
            ArcParameter arcParameter = new(Arc3Param.CenterPoint, Arc3Param.Radius, Arc3Param.StartAngle, Arc3Param.EndAngle);
            double maximumX = arcParameter.IsAngleOnArc(0.0, CommonConstants.IntersectionTestTolerance)
                ? arcParameter.CenterPoint.XWhole + arcParameter.Radius
                : (arcParameter.StartPoint.XWhole > arcParameter.EndPoint.XWhole) ? arcParameter.StartPoint.XWhole : arcParameter.EndPoint.XWhole;
            double maximumY = arcParameter.IsAngleOnArc(90.0, CommonConstants.IntersectionTestTolerance)
                ? arcParameter.CenterPoint.YWhole + arcParameter.Radius
                : (arcParameter.StartPoint.YWhole > arcParameter.EndPoint.YWhole) ? arcParameter.StartPoint.YWhole : arcParameter.EndPoint.YWhole;
            return new UnitPoint(maximumX, maximumY);
        }

        public override void ScaleShape(SizeF scaleSize, UnitPoint referencePoint)
        {
            UnitPoint[] array = new UnitPoint[ShapeParam.Points.Length];
            for (int i = 1; i <= ShapeParam.Points.Length; i++)
            {
                ref UnitPoint reference = ref array[i - 1];
                reference = PointHelper.GetScallingOffset(ShapeParam.Points[i - 1], scaleSize, referencePoint);
            }
            Arc3Param.Radius = PointHelper.Distance(array[0], array[1]);
            ShapeParam.Points = array;
        }

        public override UnitPoint[] GetPolylinePoints(bool isAllPoints)
        {
            double x = Arc3Param.CenterPoint.X;
            double y = Arc3Param.CenterPoint.Y;
            double radius = Arc3Param.Radius;
            double startAngle = Arc3Param.StartAngle;
            double endAngle = Arc3Param.EndAngle;
            List<UnitPoint> list = [];
            double num = Arc3Param.SweepAngle / 10.0;
            double sweep = endAngle - startAngle;
            if (isAllPoints)
            {
                num = (int)sweep;
            }
            if (Arc3Param.SweepAngle < 10.0 && !isAllPoints)
            {
                num = Arc3Param.SweepAngle;
            }
            if (!double.IsFinite(num) || num <= 0.0)
            {
                num = 1.0;
            }
            sweep = (sweep == 0.0) ? 1.0 : sweep;
            double angleIncrement = sweep / num;
            double startRadians = startAngle * (Math.PI / 180.0);
            UnitPoint item = new()
            {
                X = (Math.Cos(startRadians) * radius) + x,
                Y = (Math.Sin(startRadians) * radius) + y
            };
            list.Add(item);
            double angle = startAngle;
            for (int i = 0; i < num; i++)
            {
                angle += angleIncrement;
                if (angle >= endAngle)
                {
                    break;
                }
                double angleRadians = angle * (Math.PI / 180.0);
                UnitPoint unitPoint = new()
                {
                    X = (Math.Cos(angleRadians) * radius) + x,
                    Y = (Math.Sin(angleRadians) * radius) + y
                };
                list.Add(unitPoint);
            }
            startRadians = endAngle * (Math.PI / 180.0);
            item = new UnitPoint
            {
                X = (Math.Cos(startRadians) * radius) + x,
                Y = (Math.Sin(startRadians) * radius) + y
            };
            list.Add(item);
            if (num <= 1.0)
            {
                if (Arc3Param.Direction == CommonEnums.EArc3PDirection.kCW)
                {
                    list.Reverse();
                }
                return [.. list];
            }
            UnitPoint firstUnitPoint = LineHelper.LineMidpoint(list[0], list[1]);
            double pointerDistance = Math.Abs(PointHelper.Distance(firstUnitPoint, Arc3Param.CenterPoint));
            double radialOffset = (Arc3Param.Radius * Arc3Param.Radius / pointerDistance) - Arc3Param.Radius;
            _ = radialOffset / Arc3Param.Radius;
            List<UnitPoint> unitPoints = [];
            int lastIndex = list.Count - 1;
            for (int j = 1; j < lastIndex; j++)
            {
                _ = list[j].XWhole;
                _ = Arc3Param.CenterPoint.XWhole;
                _ = list[j].YWhole;
                _ = Arc3Param.CenterPoint.YWhole;
                unitPoints.Add(new UnitPoint(list[j].XWhole, list[j].YWhole));
            }
            unitPoints.Insert(0, list.First());
            unitPoints.Add(list.Last());
            if (Arc3Param.Direction == CommonEnums.EArc3PDirection.kCW)
            {
                unitPoints.Reverse();
            }
            return [.. unitPoints];
        }

        public override UnitPoint[] GetPolyLinePointsForDirection()
        {
            double x = Arc3Param.CenterPoint.X;
            double y = Arc3Param.CenterPoint.Y;
            double radius = Arc3Param.Radius;
            double startAngle = Arc3Param.StartAngle;
            double endAngle = Arc3Param.EndAngle;
            List<UnitPoint> list = [];
            int num = 2;
            double sweep = endAngle - startAngle;
            sweep = (sweep == 0.0) ? 1.0 : sweep;
            double angleIncrement = sweep / num;
            double startRadians = startAngle * (Math.PI / 180.0);
            UnitPoint item = new()
            {
                X = (Math.Cos(startRadians) * radius) + x,
                Y = (Math.Sin(startRadians) * radius) + y
            };
            list.Add(item);
            double angle = startAngle;
            for (int i = 0; i < num; i++)
            {
                angle += angleIncrement;
                if (angle >= endAngle)
                {
                    break;
                }
                double angleRadians = angle * (Math.PI / 180.0);
                UnitPoint unitPoint = new()
                {
                    X = (Math.Cos(angleRadians) * radius) + x,
                    Y = (Math.Sin(angleRadians) * radius) + y
                };
                list.Add(unitPoint);
            }
            startRadians = endAngle * (Math.PI / 180.0);
            item = new UnitPoint
            {
                X = (Math.Cos(startRadians) * radius) + x,
                Y = (Math.Sin(startRadians) * radius) + y
            };
            list.Add(item);
            UnitPoint firstUnitPoint = LineHelper.LineMidpoint(list[0], list[1]);
            double pointerDistance = Math.Abs(PointHelper.Distance(firstUnitPoint, Arc3Param.CenterPoint));
            double radialOffset = (Arc3Param.Radius * Arc3Param.Radius / pointerDistance) - Arc3Param.Radius;
            _ = radialOffset / Arc3Param.Radius;
            List<UnitPoint> unitPoints = [];
            int lastIndex = list.Count - 1;
            for (int j = 1; j < lastIndex; j++)
            {
                _ = list[j].XWhole;
                _ = Arc3Param.CenterPoint.XWhole;
                _ = list[j].YWhole;
                _ = Arc3Param.CenterPoint.YWhole;
                unitPoints.Add(new UnitPoint(list[j].XWhole, list[j].YWhole));
            }
            unitPoints.Insert(0, list.First());
            unitPoints.Add(list.Last());
            if (Arc3Param.Direction == CommonEnums.EArc3PDirection.kCW)
            {
                unitPoints.Reverse();
            }
            return [.. unitPoints];
        }

        public override IDrawObject? Offset(double offsetBy, bool isInsideOffset, CloseShapeTool closeShape, bool canResolveLoops = true)
        {
            ArcParameter arcParameter = OffsetHelper.OffsetArc(Arc3Param.GetArcParameter(), offsetBy, isInsideOffset, closeShape);
            if (arcParameter.Radius < 1.0)
            {
                return null;
            }
            Arc3Parameter arc3Parameter;
            if (Arc3Param.IsArc2())
            {
                arc3Parameter = new Arc3Parameter(Arc3Param.Arc3Type, arcParameter.StartPoint, arcParameter.ArcCenter, arcParameter.EndPoint);
            }
            else
            {
                double num = LineHelper.LineAngle(Arc3Param.CenterPoint, Arc3Param.P2);
                if (arcParameter.IsAngleOnArc(num, 0.0))
                {
                    UnitPoint p = HitUtil.LineEndpointFloating(arcParameter.CenterPoint, ConversionHelper.DegressToRadians(num), arcParameter.Radius, roundToWhole: false);
                    arc3Parameter = new Arc3Parameter(Arc3Param.Arc3Type, arcParameter.StartPoint, p, arcParameter.EndPoint);
                }
                else
                {
                    arc3Parameter = new Arc3Parameter(Arc3Param.Arc3Type, arcParameter.StartPoint, arcParameter.ArcCenter, arcParameter.EndPoint);
                }
            }
            return !(arc3Parameter.Radius < 1.0) ? ShapeFactory.CreateShape(CommonEnums.EShape.Arc3, arc3Parameter) : null;
        }

        internal override Entity GetDXFEntity()
        {
            return Arc3Param.Direction == CommonEnums.EArc3PDirection.kCCW
                ? new DXFLibrary.Arc(Arc3Param.CenterPoint.XWhole, Arc3Param.CenterPoint.YWhole, Arc3Param.Radius, Arc3Param.StartAngle, Arc3Param.EndAngle, "0", OperationMode.ToColorCode())
                : new DXFLibrary.Arc(Arc3Param.CenterPoint.XWhole, Arc3Param.CenterPoint.YWhole, Arc3Param.Radius, Arc3Param.EndAngle, Arc3Param.StartAngle, "0", OperationMode.ToColorCode());
        }

        public override void GetGCodeEntity(StreamWriter sr, bool hasBevelLead = false, BevelCuttingType bevelCutting = BevelCuttingType.Side)
        {
            sr.WriteGcodeLine("G00 X" + Convert.ToDouble(Arc3Param.P1.X) + " Y" + Convert.ToSingle(Arc3Param.P1.Y));
            sr.WriteGcodeLine("G03 X" + Convert.ToDouble(Arc3Param.P3.X) + " Y" + Convert.ToSingle(Arc3Param.P3.Y) + " I" + Convert.ToSingle(Arc3Param.CenterPoint.X) + " J" + Convert.ToSingle(Arc3Param.CenterPoint.Y));
        }

        public override UnitPoint GetNearestPointOnShape(UnitPoint referencePoint, CommonEnums.ENearestPointType type)
        {
            double angle = (Arc3Param.StartAngle + Arc3Param.EndAngle) / 2.0;
            return Arc3Param.AnglePoint(angle);
        }

        public override List<EndPointsInfo> GetEndPointsInfo()
        {
            List<EndPointsInfo> list = [new EndPointsInfo(Arc3Param.P1, Arc3Param.P3)];
            return list;
        }

        public override EntityObject GetNetDXFEntity()
        {
            if (Arc3Param.Direction != CommonEnums.EArc3PDirection.kCW)
            {
                netDxf.Entities.Arc arc = new(new Vector2(Arc3Param.CenterPoint.XWhole, Arc3Param.CenterPoint.YWhole), Arc3Param.Radius, Arc3Param.StartAngle, Arc3Param.EndAngle)
                {
                    Color = new AciColor(OperationMode.ToColorCode())
                };
                return arc;
            }
            netDxf.Entities.Arc otherArc = new(new Vector2(Arc3Param.CenterPoint.XWhole, Arc3Param.CenterPoint.YWhole), Arc3Param.Radius, Arc3Param.EndAngle, Arc3Param.StartAngle)
            {
                Color = new AciColor(OperationMode.ToColorCode())
            };
            return otherArc;
        }

        protected override List<ISnapPoint> CalculateSnapPoints(CommonEnums.SnapPointMode snapPointMode, ICanvas? canvas, SnapPointSettings snapPointSettings, UnitPoint mousePoint, IDrawObject? newDrawingObject)
        {
            List<ISnapPoint> list = [];
            ArgumentNullException.ThrowIfNull(snapPointSettings);
            if (snapPointSettings.VertexSnapPointEnable)
            {
                VertexSnapPoint item = new(this, Arc3Param.P1);
                list.Add(item);
                VertexSnapPoint vertexSnapPoint = new(this, Arc3Param.P3);
                list.Add(vertexSnapPoint);
            }
            if (snapPointSettings.CenterSnapPointEnable)
            {
                CenterSnapPoint centerSnapPoint = new(this, Arc3Param.CenterPoint);
                list.Add(centerSnapPoint);
            }
            if (snapPointMode == CommonEnums.SnapPointMode.Calculative)
            {
                if (snapPointSettings.QuadrantSnapPointEnable)
                {
                    double arcBisectorAngle = Arc3Param.GetArcBisectorAngle();
                    double num = arcBisectorAngle;
                    int quadrantStep;
                    for (quadrantStep = 90; num < Arc3Param.EndAngle; num += quadrantStep)
                    {
                        double otherAngle = ConversionHelper.DegressToRadians(num);
                        UnitPoint quadrantPoint = HitUtil.LineEndpointFloating(Arc3Param.CenterPoint, otherAngle, Arc3Param.Radius, roundToWhole: false);
                        QuadrantSnapPoint quadrantSnapPoint = new(this, quadrantPoint);
                        list.Add(quadrantSnapPoint);
                    }
                    quadrantStep = -90;
                    for (num = arcBisectorAngle - -90.0; num > Arc3Param.StartAngle; num += quadrantStep)
                    {
                        double angle = ConversionHelper.DegressToRadians(num);
                        UnitPoint otherUnitPoint = HitUtil.LineEndpointFloating(Arc3Param.CenterPoint, angle, Arc3Param.Radius, roundToWhole: false);
                        QuadrantSnapPoint otherQuadrantSnapPoint = new(this, otherUnitPoint);
                        list.Add(otherQuadrantSnapPoint);
                    }
                }
                if (snapPointSettings.MidPointSnapPointEnable)
                {
                    MidPointSnapPoint midPointSnapPoint = new(this, Arc3Param.ArcCenter);
                    list.Add(midPointSnapPoint);
                }
                if (snapPointSettings.SnapPointEnable)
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
            }
            else if (snapPointSettings.MidPointSnapPointEnable)
            {
                VertexSnapPoint otherVertexSnapPoint = new(this, Arc3Param.ArcCenter);
                list.Add(otherVertexSnapPoint);
            }
            return list;
        }

        protected override void NonCalculativeSnapPoints(ICanvas? canvas, SnapPointSettings snapPointSettings, UnitPoint mousePoint, IDrawObject? newDrawingObject)
        {
            List<ISnapPoint> list = [];
            VertexSnapPoint vertextSnapPoint = new(this, Arc3Param.P1);
            if (!vertextSnapPoint.SnapPoint.IsNullOrEmpty())
            {
                list.Add(vertextSnapPoint);
            }
            VertexSnapPoint otherVertextSnapPoint = new(this, Arc3Param.P3);
            if (!otherVertextSnapPoint.SnapPoint.IsNullOrEmpty())
            {
                list.Add(otherVertextSnapPoint);
            }
            ShapeParam.AddNonCalculativeSnapPoints(CommonEnums.SnapPointType.VertexSnapPoint, list);
            list = [];
            CenterSnapPoint centerSnapPoint = new(this, Arc3Param.CenterPoint);
            if (!centerSnapPoint.SnapPoint.IsNullOrEmpty())
            {
                list.Add(centerSnapPoint);
            }
            ShapeParam.AddNonCalculativeSnapPoints(CommonEnums.SnapPointType.CenterSnapPoint, list);
            list = [];
            VertexSnapPoint secondVertextSnapPoint = new(this, Arc3Param.ArcCenter);
            if (!secondVertextSnapPoint.SnapPoint.IsNullOrEmpty())
            {
                list.Add(secondVertextSnapPoint);
            }
            ShapeParam.AddNonCalculativeSnapPoints(CommonEnums.SnapPointType.MidPointSnapPoint, list);
        }
    }
}
