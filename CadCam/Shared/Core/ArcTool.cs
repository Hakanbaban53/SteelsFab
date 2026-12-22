using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.Rendering;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CommonResources;
using SteelsCAM.DrawingGeometry;
using netDxf;
using netDxf.Entities;
using SteelsCAM.CadCam.Shared.DXFLibrary;
using DXFLibrary = SteelsCAM.CadCam.Shared.DXFLibrary;
using SteelsCAM.CadCam.Shared.Core;

namespace SteelsCAM.CadCam
{
    [Serializable]
    public partial class ArcTool : IDrawObject
    {
        public ArcParameter ArcParam => (ArcParameter)ShapeParam;

        public override CommonEnums.eShape ObjectType => CommonEnums.eShape.Arc;

        public override int MaxDrawingPoints => 5;

        public override bool IsCloseShape => false;

        public static ArcTool GetArc(ArcParameter arcParameter0)
        {
            ArcTool arcTool = new(arcParameter0);
            ArgumentNullException.ThrowIfNull(arcParameter0);
            arcParameter0.CloneExtraPropertiesTo(arcTool.ArcParam);
            return arcTool;
        }

        public ArcTool()
        {
        }

        private ArcTool(ArcParameter arcParameter_0)
        {
            ShapeParam = new ArcParameter(arcParameter_0);
        }

        protected override IDrawObject CloneMembers()
        {
            return GetArc(ArcParam);
        }

        public override CommonEnums.eDrawObjectMouseDown GetMouseDownDrawingStatus()
        {
            return PointToDraw >= 4 ? CommonEnums.eDrawObjectMouseDown.DoneRepeatNew : CommonEnums.eDrawObjectMouseDown.Continue;
        }

        public override void DrawShapeDx(CanvasRenderTarget target, ICanvas canvas, Avalonia.Media.IBrush lineBrush, Avalonia.Media.IDashStyle strokeStyle, float strokeWidth)
        {
            Display.DrawArcByDirection(target, lineBrush, strokeStyle, strokeWidth, ArcParam.StartPoint, ArcParam.EndPoint, (float)ArcParam.Radius, (float)ArcParam.SweepAngle, ArcParam.Direction);
        }

        public override string GetInfoAsString()
        {
            return string.Format(System.Globalization.CultureInfo.CurrentCulture, CustomResourceManager.GetUIMessage("ARC") + ": " + CustomResourceManager.GetUIMessage("CENTER_POINT") + "={0} : {1} | " + CustomResourceManager.GetUIMessage("START_POINT") + "={2} : {3} | " + CustomResourceManager.GetUIMessage("END_POINT") + "={4} : {5} | " + CustomResourceManager.GetUIMessage("RADIUS") + "={6} | SA={7} | EA={8} ", ArcParam.CenterPoint.X.RoundToThreePrecision().ToString(Thread.CurrentThread.CurrentUICulture), ArcParam.CenterPoint.Y.RoundToThreePrecision().ToString(Thread.CurrentThread.CurrentUICulture), ArcParam.StartPoint.X.RoundToThreePrecision().ToString(Thread.CurrentThread.CurrentUICulture), ArcParam.StartPoint.Y.RoundToThreePrecision().ToString(Thread.CurrentThread.CurrentUICulture), ArcParam.EndPoint.X.RoundToThreePrecision().ToString(Thread.CurrentThread.CurrentUICulture), ArcParam.EndPoint.Y.RoundToThreePrecision().ToString(Thread.CurrentThread.CurrentUICulture), ArcParam.Radius.RoundToThreePrecision().ToString(Thread.CurrentThread.CurrentUICulture), ArcParam.StartAngle.RoundToThreePrecision().ToString(Thread.CurrentThread.CurrentUICulture), ArcParam.EndAngle.RoundToThreePrecision().ToString(Thread.CurrentThread.CurrentUICulture));
        }

        public override RectangleF GetRectangle()
        {
            return ScreenUtils.GetRect(ArcParam.StartPoint, ArcParam.EndPoint, ArcParam.StartAngle, ArcParam.EndAngle, ArcParam.CenterPoint, ArcParam.Radius);
        }

        public override Envelope GetEnvelope()
        {
            return ScreenUtils.Smethod2(ArcParam.Direction, ArcParam.StartPoint, ArcParam.EndPoint, ArcParam.StartAngle, ArcParam.EndAngle, ArcParam.CenterPoint, ArcParam.Radius);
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
            if (PointToEdit == -1 && ArcHelper.IsPointInArc(ArcParam.CenterPoint, ArcParam.Radius, ArcParam.StartAngle, ArcParam.EndAngle, pointToCheck, canvas.CoOrdinateSys.GetHitWidth()))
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
            ref UnitPoint reference2 = ref array[1];
            reference2 = PointHelper.GetRotatedPoint(ArcParam.CenterPoint, referencePoint, degree);
            ref UnitPoint reference3 = ref array[2];
            reference3 = PointHelper.GetRotatedPoint(ArcParam.EndPoint, referencePoint, degree);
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
            double num2 = Math.Abs(ArcParam.SweepAngle);
            double num3 = num2 / 10.0;
            if (isAllPoints)
            {
                num3 = (int)num2;
            }
            if (num2 < 10.0 && !isAllPoints)
            {
                num3 = num2;
            }
            if (!double.IsFinite(num3) || num3 <= 0.0)
            {
                num3 = 1.0;
            }
            num2 = (num2 == 0.0) ? 1.0 : num2;
            double num4 = num2 / num3;
            list.Add(ArcParam.StartPoint);
            double num5 = startAngle;
            for (int i = 0; i < num3; i++)
            {
                num5 += num4;
                if (num5 >= num)
                {
                    break;
                }
                double num6 = num5 * (Math.PI / 180.0);
                UnitPoint item = new()
                {
                    X = (Math.Cos(num6) * radius) + x,
                    Y = (Math.Sin(num6) * radius) + y
                };
                list.Add(item);
            }
            list.Add(ArcParam.EndPoint);
            if (ArcParam.Direction == CommonEnums.eArc3PDirection.kCW)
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
            double num2 = endAngle - startAngle;
            num2 = (num2 == 0.0) ? 1.0 : num2;
            double num3 = num2 / num;
            double num4 = startAngle * (Math.PI / 180.0);
            UnitPoint item = new()
            {
                X = (Math.Cos(num4) * radius) + x,
                Y = (Math.Sin(num4) * radius) + y
            };
            list.Add(item);
            double num5 = startAngle;
            for (int i = 0; i < num; i++)
            {
                num5 += num3;
                if (num5 >= endAngle)
                {
                    break;
                }
                double num6 = num5 * (Math.PI / 180.0);
                UnitPoint item2 = new()
                {
                    X = (Math.Cos(num6) * radius) + x,
                    Y = (Math.Sin(num6) * radius) + y
                };
                list.Add(item2);
            }
            num4 = endAngle * (Math.PI / 180.0);
            item = new UnitPoint
            {
                X = (Math.Cos(num4) * radius) + x,
                Y = (Math.Sin(num4) * radius) + y
            };
            list.Add(item);
            UnitPoint unitPoint_ = LineHelper.LineMidpoint(list[0], list[1]);
            double num7 = Math.Abs(PointHelper.Distance(unitPoint_, ArcParam.CenterPoint));
            double num8 = (ArcParam.Radius * ArcParam.Radius / num7) - ArcParam.Radius;
            _ = num8 / ArcParam.Radius;
            List<UnitPoint> list2 = [];
            int num9 = list.Count - 1;
            for (int j = 1; j < num9; j++)
            {
                _ = list[j].XWhole;
                _ = ArcParam.CenterPoint.XWhole;
                _ = list[j].YWhole;
                _ = ArcParam.CenterPoint.YWhole;
                list2.Add(new UnitPoint(list[j].XWhole, list[j].YWhole));
            }
            list2.Insert(0, list.First());
            list2.Add(list.Last());
            if (ArcParam.Direction == CommonEnums.eArc3PDirection.kCW)
            {
                list2.Reverse();
            }
            return [.. list2];
        }

        public override IDrawObject Offset(double offsetBy, bool isInsideOffset, CloseShapeTool closeShape, bool canResolveLoops = true)
        {
            ArcParameter arcParameter = OffsetHelper.OffsetArc(ArcParam, offsetBy, isInsideOffset, closeShape);
            return !(arcParameter.Radius < CommonConstants.MMScan) ? ShapeFactory.CreateShape(CommonEnums.eShape.Arc, arcParameter) : null;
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

        public override Entity GetDXFEntity()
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

        public override UnitPoint GetNearestPointOnShape(UnitPoint referencePoint, CommonEnums.eNearestPointType type)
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
            UnitPoint unitPoint_ = LineHelper.LineMidpoint(ArcParam.StartPoint, ArcParam.EndPoint);
            return LineHelper.LineMidpoint(unitPoint_, ArcParam.ArcCenter);
        }

        public override double Area()
        {
            double sweepAngle = ArcParam.SweepAngle;
            return ArcParam.Radius * ArcParam.Radius / 2.0 * ((Math.PI / 180.0 * sweepAngle) - Math.Sin(ConversionHelper.DegressToRadians(sweepAngle)));
        }

        public override UnitPoint Minimum()
        {
            double double_ = ArcParam.IsAngleOnArc(180.0, CommonConstants.IntersectionTestTolerance)
                ? ArcParam.CenterPoint.XWhole - ArcParam.Radius
                : (ArcParam.StartPoint.XWhole < ArcParam.EndPoint.XWhole) ? ArcParam.StartPoint.XWhole : ArcParam.EndPoint.XWhole;
            double double_2 = ArcParam.IsAngleOnArc(270.0, CommonConstants.IntersectionTestTolerance)
                ? ArcParam.CenterPoint.YWhole - ArcParam.Radius
                : (ArcParam.StartPoint.YWhole < ArcParam.EndPoint.YWhole) ? ArcParam.StartPoint.YWhole : ArcParam.EndPoint.YWhole;
            return new UnitPoint(double_, double_2);
        }

        public override UnitPoint Maximum()
        {
            double double_ = ArcParam.IsAngleOnArc(0.0, CommonConstants.IntersectionTestTolerance)
                ? ArcParam.CenterPoint.XWhole + ArcParam.Radius
                : (ArcParam.StartPoint.XWhole > ArcParam.EndPoint.XWhole) ? ArcParam.StartPoint.XWhole : ArcParam.EndPoint.XWhole;
            double double_2 = ArcParam.IsAngleOnArc(90.0, CommonConstants.IntersectionTestTolerance)
                ? ArcParam.CenterPoint.YWhole + ArcParam.Radius
                : (ArcParam.StartPoint.YWhole > ArcParam.EndPoint.YWhole) ? ArcParam.StartPoint.YWhole : ArcParam.EndPoint.YWhole;
            return new UnitPoint(double_, double_2);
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
                VertextSnapPoint item = new(this, ArcParam.StartPoint);
                list.Add(item);
                VertextSnapPoint item2 = new(this, ArcParam.EndPoint);
                list.Add(item2);
            }
            if (snapPointSettings.CenterSnapPointEnable)
            {
                CenterSnapPoint item3 = new(this, ArcParam.CenterPoint);
                list.Add(item3);
            }
            if (snapPointMode == CommonEnums.SnapPointMode.Calculative)
            {
                if (snapPointSettings.QuadrantSnapPointEnable)
                {
                    double arcBisectorAngle = ArcParam.GetArcBisectorAngle();
                    double num = arcBisectorAngle;
                    int num2;
                    for (num2 = 90; num < ArcParam.EndAngle; num += num2)
                    {
                        double double_ = ConversionHelper.DegressToRadians(num);
                        UnitPoint unitPoint_ = HitUtil.LineEndpointFloating(ArcParam.CenterPoint, double_, ArcParam.Radius, bool0: false);
                        QuadrantSnapPoint item4 = new(this, unitPoint_);
                        list.Add(item4);
                    }
                    num2 = -90;
                    for (num = arcBisectorAngle - -90.0; num > ArcParam.StartAngle; num += num2)
                    {
                        double double_2 = ConversionHelper.DegressToRadians(num);
                        UnitPoint unitPoint_2 = HitUtil.LineEndpointFloating(ArcParam.CenterPoint, double_2, ArcParam.Radius, bool0: false);
                        QuadrantSnapPoint item5 = new(this, unitPoint_2);
                        list.Add(item5);
                    }
                }
                if (snapPointSettings.MidPointSnapPointEnable)
                {
                    MidPointSnapPoint item6 = new(this, ArcParam.ArcCenter);
                    list.Add(item6);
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
                        UnitPoint unitPoint2 = SnapPointHelper.FindTangentSnap(canvas, newDrawingObject, this, mousePoint);
                        if (unitPoint2 != UnitPoint.Empty)
                        {
                            list.Add(new TangentSnapPoint(this, unitPoint2));
                        }
                    }
                    if (snapPointSettings.NearestSnapPointEnable)
                    {
                        UnitPoint unitPoint3 = SnapPointHelper.FindDirectionalSnap(canvas, newDrawingObject, this);
                        if (unitPoint3 != UnitPoint.Empty)
                        {
                            list.Add(new NearestSnapPoint(this, unitPoint3));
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
                VertextSnapPoint item7 = new(this, ArcParam.ArcCenter);
                list.Add(item7);
            }
            return list;
        }

        protected override void NonCalculativeSnapPoints(ICanvas? canvas, SnapPointSettings snapPointSettings, UnitPoint mousePoint, IDrawObject? newDrawingObject)
        {
            List<ISnapPoint> list = [];
            ArgumentNullException.ThrowIfNull(snapPointSettings);
            if (snapPointSettings.VertexSnapPointEnable)
            {
                VertextSnapPoint item = new(this, ArcParam.StartPoint);
                list.Add(item);
                VertextSnapPoint item2 = new(this, ArcParam.EndPoint);
                list.Add(item2);
                ShapeParam.AddNonCalculativeSnapPoints(CommonEnums.SnapPointType.VertexSnapPoint, list);
            }
            if (snapPointSettings.CenterSnapPointEnable)
            {
                list = [];
                CenterSnapPoint item3 = new(this, ArcParam.CenterPoint);
                list.Add(item3);
                ShapeParam.AddNonCalculativeSnapPoints(CommonEnums.SnapPointType.CenterSnapPoint, list);
            }
            if (snapPointSettings.MidPointSnapPointEnable)
            {
                list = [];
                VertextSnapPoint item4 = new(this, ArcParam.ArcCenter);
                list.Add(item4);
                ShapeParam.AddNonCalculativeSnapPoints(CommonEnums.SnapPointType.MidPointSnapPoint, list);
            }
        }
    }
}
