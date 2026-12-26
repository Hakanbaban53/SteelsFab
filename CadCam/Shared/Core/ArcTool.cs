using SteelsFab.CadCam.CAM.Bevel;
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
using SteelsFab.CadCam.CAM.Commands;

namespace SteelsFab.CadCam.Shared.Core
{
    internal partial class ArcTool : IDrawObject
    {
        public ArcParameter ArcParam => (ArcParameter)ShapeParam;

        public override CommonEnums.EShape ObjectType => CommonEnums.EShape.Arc;

        public override int MaxDrawingPoints => 5;

        public override bool IsCloseShape => false;

        public static ArcTool GetArc(ArcParameter arcParameter)
        {
            ArcTool arcTool = new(arcParameter);
            ArgumentNullException.ThrowIfNull(arcParameter);
            arcParameter.CloneExtraPropertiesTo(arcTool.ArcParam);
            return arcTool;
        }

        public ArcTool()
        {
        }

        private ArcTool(ArcParameter arcParameter)
        {
            ShapeParam = new ArcParameter(arcParameter);
        }

        protected override IDrawObject CloneMembers()
        {
            return GetArc(ArcParam);
        }

        public override CommonEnums.EDrawObjectMouseDown GetMouseDownDrawingStatus()
        {
            return PointToDraw >= 4 ? CommonEnums.EDrawObjectMouseDown.DoneRepeatNew : CommonEnums.EDrawObjectMouseDown.Continue;
        }

        public override void DrawShapeDx(CanvasRenderTarget target, ICanvas canvas, Avalonia.Media.IBrush lineBrush, Avalonia.Media.IDashStyle? strokeStyle, float strokeWidth)
        {
            Display.DrawArcByDirection(target, lineBrush, strokeStyle, strokeWidth, ArcParam.StartPoint, ArcParam.EndPoint, (float)ArcParam.Radius, (float)ArcParam.SweepAngle, ArcParam.Direction);
        }

        public override string GetInfoAsString()
        {
            return string.Format(CultureInfo.CurrentCulture, CustomResourceManager.GetUIMessage("ARC") + ": " + CustomResourceManager.GetUIMessage("CENTER_POINT") + "={0} : {1} | " + CustomResourceManager.GetUIMessage("START_POINT") + "={2} : {3} | " + CustomResourceManager.GetUIMessage("END_POINT") + "={4} : {5} | " + CustomResourceManager.GetUIMessage("RADIUS") + "={6} | SA={7} | EA={8} ", ArcParam.CenterPoint.X.RoundToThreePrecision().ToString(CultureInfo.CurrentCulture), ArcParam.CenterPoint.Y.RoundToThreePrecision().ToString(CultureInfo.CurrentCulture), ArcParam.StartPoint.X.RoundToThreePrecision().ToString(CultureInfo.CurrentCulture), ArcParam.StartPoint.Y.RoundToThreePrecision().ToString(CultureInfo.CurrentCulture), ArcParam.EndPoint.X.RoundToThreePrecision().ToString(CultureInfo.CurrentCulture), ArcParam.EndPoint.Y.RoundToThreePrecision().ToString(CultureInfo.CurrentCulture), ArcParam.Radius.RoundToThreePrecision().ToString(CultureInfo.CurrentCulture), ArcParam.StartAngle.RoundToThreePrecision().ToString(CultureInfo.CurrentCulture), ArcParam.EndAngle.RoundToThreePrecision().ToString(CultureInfo.CurrentCulture));
        }

        public override RectangleF GetRectangle()
        {
            return ScreenUtils.GetRect(ArcParam.StartPoint, ArcParam.EndPoint, ArcParam.StartAngle, ArcParam.EndAngle, ArcParam.CenterPoint, ArcParam.Radius);
        }

        public override Envelope GetEnvelope()
        {
            return ScreenUtils.GetArcEnvelope(ArcParam.Direction, ArcParam.StartPoint, ArcParam.EndPoint, ArcParam.StartAngle, ArcParam.EndAngle, ArcParam.CenterPoint, ArcParam.Radius);
        }

        public override bool GetPointInShape(ICanvas canvas, UnitPoint point)
        {
            ArgumentNullException.ThrowIfNull(canvas);
            return ArcHelper.IsPointInArc(ArcParam.CenterPoint, ArcParam.Radius, ArcParam.StartAngle, ArcParam.EndAngle, point, canvas.CoOrdinateSys.GetHitWidth());
        }

        public override int IsHitPoint(ICanvas canvas, UnitPoint pointToCheck)
        {
            PointToEdit = -1;
            ArgumentNullException.ThrowIfNull(canvas);
            if (CircleHelper.PointInPoint(ArcParam.StartPoint, pointToCheck, canvas.CoOrdinateSys.GetHitWidth()))
            {
                PointToEdit = 2;
                return PointToEdit;
            }
            if (CircleHelper.PointInPoint(ArcParam.EndPoint, pointToCheck, canvas.CoOrdinateSys.GetHitWidth()))
            {
                PointToEdit = 3;
                return PointToEdit;
            }
            if (ArcHelper.IsPointInArc(ArcParam.CenterPoint, ArcParam.Radius, ArcParam.StartAngle, ArcParam.EndAngle, pointToCheck, canvas.CoOrdinateSys.GetHitWidth()))
            {
                PointToEdit = 1;
                return PointToEdit;
            }
            return PointToEdit;
        }

        public override UnitPoint GetCenterPoint()
        {
            return ArcParam.CenterPoint;
        }

        public override void RotateShape(double degree, UnitPoint referencePoint)
        {
            UnitPoint[] array = new UnitPoint[ShapeParam.Points.Length];
            ref UnitPoint reference = ref array[0];
            reference = PointHelper.GetRotatedPoint(ArcParam.StartPoint, referencePoint, degree);
            ref UnitPoint otherReference = ref array[1];
            otherReference = PointHelper.GetRotatedPoint(ArcParam.CenterPoint, referencePoint, degree);
            ref UnitPoint secondReference = ref array[2];
            secondReference = PointHelper.GetRotatedPoint(ArcParam.EndPoint, referencePoint, degree);
            ShapeParam.Points = array;
        }

        public override void ScaleShape(SizeF scaleSize, UnitPoint referencePoint)
        {
            UnitPoint[] array = new UnitPoint[ShapeParam.Points.Length];
            for (int i = 1; i <= ShapeParam.Points.Length; i++)
            {
                ref UnitPoint reference = ref array[i - 1];
                reference = PointHelper.GetScallingOffset(ShapeParam.Points[i - 1], scaleSize, referencePoint);
            }
            ArcParam.Radius = PointHelper.Distance(array[0], array[1]);
            ShapeParam.Points = array;
        }

        public override UnitPoint[] GetPolylinePoints(bool isAllPoints)
        {
            double x = ArcParam.CenterPoint.X;
            double y = ArcParam.CenterPoint.Y;
            double radius = ArcParam.Radius;
            double startAngle = ArcParam.StartAngle;
            double num = ArcParam.EndAngle;
            if (num < startAngle)
            {
                num += 360.0;
            }
            List<UnitPoint> list = [];
            double absoluteSweep = Math.Abs(ArcParam.SweepAngle);
            double segmentCount = absoluteSweep / 10.0;
            if (isAllPoints)
            {
                segmentCount = (int)absoluteSweep;
            }
            if (absoluteSweep < 10.0 && !isAllPoints)
            {
                segmentCount = absoluteSweep;
            }
            if (!double.IsFinite(segmentCount) || segmentCount <= 0.0)
            {
                segmentCount = 1.0;
            }
            absoluteSweep = (absoluteSweep == 0.0) ? 1.0 : absoluteSweep;
            double angleIncrement = absoluteSweep / segmentCount;
            list.Add(ArcParam.StartPoint);
            double angle = startAngle;
            for (int i = 0; i < segmentCount; i++)
            {
                angle += angleIncrement;
                if (angle >= num)
                {
                    break;
                }
                double angleRadians = angle * (Math.PI / 180.0);
                UnitPoint item = new()
                {
                    X = (Math.Cos(angleRadians) * radius) + x,
                    Y = (Math.Sin(angleRadians) * radius) + y
                };
                list.Add(item);
            }
            list.Add(ArcParam.EndPoint);
            if (ArcParam.Direction == CommonEnums.EArc3PDirection.kCW)
            {
                list.Reverse();
            }
            return [.. list];
        }

        public override UnitPoint[] GetPolyLinePointsForDirection()
        {
            double x = ArcParam.CenterPoint.X;
            double y = ArcParam.CenterPoint.Y;
            double radius = ArcParam.Radius;
            double startAngle = ArcParam.StartAngle;
            double endAngle = ArcParam.EndAngle;
            List<UnitPoint> list = [];
            _ = Math.Abs(ArcParam.SweepAngle);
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
            double pointerDistance = Math.Abs(PointHelper.Distance(firstUnitPoint, ArcParam.CenterPoint));
            double radialOffset = (ArcParam.Radius * ArcParam.Radius / pointerDistance) - ArcParam.Radius;
            _ = radialOffset / ArcParam.Radius;
            List<UnitPoint> unitPoints = [];
            int lastIndex = list.Count - 1;
            for (int j = 1; j < lastIndex; j++)
            {
                _ = list[j].XWhole;
                _ = ArcParam.CenterPoint.XWhole;
                _ = list[j].YWhole;
                _ = ArcParam.CenterPoint.YWhole;
                unitPoints.Add(new UnitPoint(list[j].XWhole, list[j].YWhole));
            }
            unitPoints.Insert(0, list.First());
            unitPoints.Add(list.Last());
            if (ArcParam.Direction == CommonEnums.EArc3PDirection.kCW)
            {
                unitPoints.Reverse();
            }
            return [.. unitPoints];
        }

        public override IDrawObject? Offset(double offsetBy, bool isInsideOffset, CloseShapeTool closeShape, bool canResolveLoops = true)
        {
            ArcParameter arcParameter = OffsetHelper.OffsetArc(ArcParam, offsetBy, isInsideOffset, closeShape);
            return !(arcParameter.Radius < CommonConstants.MMScan) ? ShapeFactory.CreateShape(CommonEnums.EShape.Arc, arcParameter) : null;
        }

        public override UnitPoint[] OffsetEndPoints(double offsetBy)
        {
            ArcTool arcTool = (ArcTool)Clone();
            double newRadius = arcTool.ArcParam.Radius + offsetBy;
            arcTool.ArcParam.ChangeRadius(newRadius);
            return
            [
                arcTool.ArcParam.StartPoint,
                arcTool.ArcParam.EndPoint
            ];
        }

        internal override Entity GetDXFEntity()
        {
            string markgroupIdInCommentFormat = GetMarkgroupIdInCommentFormat(MarkingGroupId);
            return new DXFLibrary.Arc(ArcParam.CenterPoint.XWhole, ArcParam.CenterPoint.YWhole, ArcParam.Radius, ArcParam.StartAngle, ArcParam.EndAngle, "0", OperationMode.ToColorCode(), markgroupIdInCommentFormat);
        }

        public override void GetGCodeEntity(StreamWriter sr, bool hasBevelLead = false, BevelCuttingType bevelCutting = BevelCuttingType.Side)
        {
            UnitPoint offset = ArcParam.CenterPoint - ArcParam.StartPoint;
            string direction = ArcParam.SweepAngle < 0 ? "G02" : "G03";
            sr.WriteGcodeLine($"{direction} X{ExportGCodeCommand.Number(ArcParam.EndPoint.XWhole)} " +
                $"Y{ExportGCodeCommand.Number(ArcParam.EndPoint.YWhole)} " +
                $"I{ExportGCodeCommand.Number(offset.XWhole)} J{ExportGCodeCommand.Number(offset.YWhole)}");
        }

        public override UnitPoint GetNearestPointOnShape(UnitPoint referencePoint, CommonEnums.ENearestPointType type)
        {
            double angle = (ArcParam.StartAngle + ArcParam.EndAngle) / 2.0;
            return ArcParam.AnglePoint(angle);
        }

        public override List<EndPointsInfo> GetEndPointsInfo()
        {
            List<EndPointsInfo> list = [new EndPointsInfo(ArcParam.StartPoint, ArcParam.EndPoint)];
            return list;
        }

        public override UnitPoint CenterOfGravity()
        {
            UnitPoint firstUnitPoint = LineHelper.LineMidpoint(ArcParam.StartPoint, ArcParam.EndPoint);
            return LineHelper.LineMidpoint(firstUnitPoint, ArcParam.ArcCenter);
        }

        public override double Area()
        {
            double sweepAngle = ArcParam.SweepAngle;
            return ArcParam.Radius * ArcParam.Radius / 2.0 * ((Math.PI / 180.0 * sweepAngle) - Math.Sin(ConversionHelper.DegressToRadians(sweepAngle)));
        }

        public override UnitPoint Minimum()
        {
            double minimumX = ArcParam.IsAngleOnArc(180.0, CommonConstants.IntersectionTestTolerance)
                ? ArcParam.CenterPoint.XWhole - ArcParam.Radius
                : (ArcParam.StartPoint.XWhole < ArcParam.EndPoint.XWhole) ? ArcParam.StartPoint.XWhole : ArcParam.EndPoint.XWhole;
            double minimumY = ArcParam.IsAngleOnArc(270.0, CommonConstants.IntersectionTestTolerance)
                ? ArcParam.CenterPoint.YWhole - ArcParam.Radius
                : (ArcParam.StartPoint.YWhole < ArcParam.EndPoint.YWhole) ? ArcParam.StartPoint.YWhole : ArcParam.EndPoint.YWhole;
            return new UnitPoint(minimumX, minimumY);
        }

        public override UnitPoint Maximum()
        {
            double maximumX = ArcParam.IsAngleOnArc(0.0, CommonConstants.IntersectionTestTolerance)
                ? ArcParam.CenterPoint.XWhole + ArcParam.Radius
                : (ArcParam.StartPoint.XWhole > ArcParam.EndPoint.XWhole) ? ArcParam.StartPoint.XWhole : ArcParam.EndPoint.XWhole;
            double maximumY = ArcParam.IsAngleOnArc(90.0, CommonConstants.IntersectionTestTolerance)
                ? ArcParam.CenterPoint.YWhole + ArcParam.Radius
                : (ArcParam.StartPoint.YWhole > ArcParam.EndPoint.YWhole) ? ArcParam.StartPoint.YWhole : ArcParam.EndPoint.YWhole;
            return new UnitPoint(maximumX, maximumY);
        }

        public override EntityObject GetNetDXFEntity()
        {
            string markgroupIdInCommentFormat = GetMarkgroupIdInCommentFormat(MarkingGroupId);
            netDxf.Entities.Arc arc = DxfGeometry.CreateArc(ArcParam.CenterPoint, ArcParam.Radius, ArcParam.StartAngle, ArcParam.EndAngle);
            arc.Color = new AciColor(OperationMode.ToColorCode());
            arc.SetDxfComment(markgroupIdInCommentFormat);
            return arc;
        }

        protected override List<ISnapPoint> CalculateSnapPoints(CommonEnums.SnapPointMode snapPointMode, ICanvas? canvas, SnapPointSettings snapPointSettings, UnitPoint mousePoint, IDrawObject? newDrawingObject)
        {
            List<ISnapPoint> list = [];
            ArgumentNullException.ThrowIfNull(snapPointSettings);
            if (snapPointSettings.VertexSnapPointEnable)
            {
                VertexSnapPoint item = new(this, ArcParam.StartPoint);
                list.Add(item);
                VertexSnapPoint vertexSnapPoint = new(this, ArcParam.EndPoint);
                list.Add(vertexSnapPoint);
            }
            if (snapPointSettings.CenterSnapPointEnable)
            {
                CenterSnapPoint centerSnapPoint = new(this, ArcParam.CenterPoint);
                list.Add(centerSnapPoint);
            }
            if (snapPointMode == CommonEnums.SnapPointMode.Calculative)
            {
                if (snapPointSettings.QuadrantSnapPointEnable)
                {
                    double arcBisectorAngle = ArcParam.GetArcBisectorAngle();
                    double num = arcBisectorAngle;
                    int quadrantStep;
                    for (quadrantStep = 90; num < ArcParam.EndAngle; num += quadrantStep)
                    {
                        double otherAngle = ConversionHelper.DegressToRadians(num);
                        UnitPoint quadrantPoint = HitUtil.LineEndpointFloating(ArcParam.CenterPoint, otherAngle, ArcParam.Radius, roundToWhole: false);
                        QuadrantSnapPoint quadrantSnapPoint = new(this, quadrantPoint);
                        list.Add(quadrantSnapPoint);
                    }
                    quadrantStep = -90;
                    for (num = arcBisectorAngle - -90.0; num > ArcParam.StartAngle; num += quadrantStep)
                    {
                        double angle = ConversionHelper.DegressToRadians(num);
                        UnitPoint otherUnitPoint = HitUtil.LineEndpointFloating(ArcParam.CenterPoint, angle, ArcParam.Radius, roundToWhole: false);
                        QuadrantSnapPoint otherQuadrantSnapPoint = new(this, otherUnitPoint);
                        list.Add(otherQuadrantSnapPoint);
                    }
                }
                if (snapPointSettings.MidPointSnapPointEnable)
                {
                    MidPointSnapPoint midPointSnapPoint = new(this, ArcParam.ArcCenter);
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
                VertexSnapPoint otherVertexSnapPoint = new(this, ArcParam.ArcCenter);
                list.Add(otherVertexSnapPoint);
            }
            return list;
        }

        protected override void NonCalculativeSnapPoints(ICanvas? canvas, SnapPointSettings snapPointSettings, UnitPoint mousePoint, IDrawObject? newDrawingObject)
        {
            List<ISnapPoint> list = [];
            ArgumentNullException.ThrowIfNull(snapPointSettings);
            if (snapPointSettings.VertexSnapPointEnable)
            {
                VertexSnapPoint item = new(this, ArcParam.StartPoint);
                list.Add(item);
                VertexSnapPoint vertexSnapPoint = new(this, ArcParam.EndPoint);
                list.Add(vertexSnapPoint);
                ShapeParam.AddNonCalculativeSnapPoints(CommonEnums.SnapPointType.VertexSnapPoint, list);
            }
            if (snapPointSettings.CenterSnapPointEnable)
            {
                list = [];
                CenterSnapPoint centerSnapPoint = new(this, ArcParam.CenterPoint);
                list.Add(centerSnapPoint);
                ShapeParam.AddNonCalculativeSnapPoints(CommonEnums.SnapPointType.CenterSnapPoint, list);
            }
            if (snapPointSettings.MidPointSnapPointEnable)
            {
                list = [];
                VertexSnapPoint otherVertexSnapPoint = new(this, ArcParam.ArcCenter);
                list.Add(otherVertexSnapPoint);
                ShapeParam.AddNonCalculativeSnapPoints(CommonEnums.SnapPointType.MidPointSnapPoint, list);
            }
        }
    }
}
