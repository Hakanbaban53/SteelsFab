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
using ProtoBuf;
using SteelsFab.CadCam.CAM.Commands;

namespace SteelsFab.CadCam.Shared.Core
{
    [ProtoContract(SkipConstructor = true)]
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
            double xWhole = CurveParam.CenterPoint.XWhole;
            double yWhole = CurveParam.CenterPoint.YWhole;
            double radius = CurveParam.Radius;
            double num = CurveParam.StartAngle;
            double endAngle = CurveParam.EndAngle;
            if (num < 0.0)
            {
                num += 360.0;
            }
            if (endAngle < 0.0)
            {
                endAngle += 360.0;
            }
            num %= 360.0;
            endAngle %= 360.0;
            List<UnitPoint> list = [];
            double absoluteSweepAngle = Math.Abs(CurveParam.SweepAngle);
            double segmentCount = absoluteSweepAngle / 10.0;
            if (absoluteSweepAngle < 10.0)
            {
                segmentCount = absoluteSweepAngle;
            }
            double sweepValue = absoluteSweepAngle;
            if (isAllPoints)
            {
                segmentCount = (int)sweepValue;
            }
            double roundedSweep = Math.Round(sweepValue);
            roundedSweep = (roundedSweep == 0.0) ? 1.0 : roundedSweep;
            double angleStep = roundedSweep / (segmentCount - 2.0) * (Math.PI / 180.0);
            if (angleStep < 0.0)
            {
                angleStep = Math.PI / 180.0;
            }
            double startRadians = num * (Math.PI / 180.0);
            double endRadians = endAngle * (Math.PI / 180.0);
            UnitPoint item = new()
            {
                X = (Math.Cos(startRadians) * radius) + xWhole,
                Y = (Math.Sin(startRadians) * radius) + yWhole
            };
            list.Add(item);
            if (CurveParam.Direction == CommonEnums.EArc3PDirection.kCW)
            {
                if (num < endAngle)
                {
                    for (double angle = startRadians - angleStep; angle >= 0.0; angle -= angleStep)
                    {
                        item = new UnitPoint
                        {
                            X = (Math.Cos(angle) * radius) + xWhole,
                            Y = (Math.Sin(angle) * radius) + yWhole
                        };
                        list.Add(item);
                    }
                    for (double radians = (Math.PI * 2.0) - angleStep; radians > endRadians; radians -= angleStep)
                    {
                        item = new UnitPoint
                        {
                            X = (Math.Cos(radians) * radius) + xWhole,
                            Y = (Math.Sin(radians) * radius) + yWhole
                        };
                        list.Add(item);
                    }
                }
                else
                {
                    for (double loweringRadians = startRadians - angleStep; loweringRadians > endRadians; loweringRadians -= angleStep)
                    {
                        item = new UnitPoint
                        {
                            X = (Math.Cos(loweringRadians) * radius) + xWhole,
                            Y = (Math.Sin(loweringRadians) * radius) + yWhole
                        };
                        list.Add(item);
                    }
                }
            }
            else if (num > endAngle)
            {
                for (double upperRadians = startRadians + angleStep; upperRadians <= Math.PI * 2.0; upperRadians += angleStep)
                {
                    item = new UnitPoint
                    {
                        X = (Math.Cos(upperRadians) * radius) + xWhole,
                        Y = (Math.Sin(upperRadians) * radius) + yWhole
                    };
                    list.Add(item);
                }
                for (double lowerRadians = angleStep; lowerRadians < endRadians; lowerRadians += angleStep)
                {
                    item = new UnitPoint
                    {
                        X = (Math.Cos(lowerRadians) * radius) + xWhole,
                        Y = (Math.Sin(lowerRadians) * radius) + yWhole
                    };
                    list.Add(item);
                }
            }
            else
            {
                for (double spanRadians = startRadians + angleStep; spanRadians < endRadians; spanRadians += angleStep)
                {
                    item = new UnitPoint
                    {
                        X = (Math.Cos(spanRadians) * radius) + xWhole,
                        Y = (Math.Sin(spanRadians) * radius) + yWhole
                    };
                    list.Add(item);
                }
            }
            item = new UnitPoint
            {
                X = (Math.Cos(endRadians) * radius) + xWhole,
                Y = (Math.Sin(endRadians) * radius) + yWhole
            };
            list.Add(item);
            if (list.Count <= 2)
            {
                return [.. list];
            }
            UnitPoint firstUnitPoint = LineHelper.LineMidpoint(list[1], list[2]);
            double distance = PointHelper.Distance(firstUnitPoint, CurveParam.CenterPoint);
            double radialOffset = (CurveParam.Radius * CurveParam.Radius / distance) - CurveParam.Radius;
            List<UnitPoint> unitPoints = [];
            int lastIndex = list.Count - 1;
            for (int i = 1; i < lastIndex; i++)
            {
                UnitPoint unitPoint = list[i] - CurveParam.CenterPoint;
                double offsetX = radialOffset * unitPoint.XWhole / CurveParam.Radius;
                double offsetY = radialOffset * unitPoint.YWhole / CurveParam.Radius;
                unitPoints.Add(list[i] + new UnitPoint(offsetX, offsetY));
            }
            unitPoints.Insert(0, list.First());
            unitPoints.Add(list.Last());
            return [.. unitPoints];
        }

        public override UnitPoint[] GetPolyLinePointsForDirection()
        {
            double xWhole = CurveParam.CenterPoint.XWhole;
            double yWhole = CurveParam.CenterPoint.YWhole;
            double radius = CurveParam.Radius;
            double num = CurveParam.StartAngle;
            if (num < 0.0)
            {
                num += 360.0;
            }
            double endAngle = CurveParam.EndAngle;
            if (endAngle < 0.0)
            {
                endAngle += 360.0;
            }
            num %= 360.0;
            endAngle %= 360.0;
            List<UnitPoint> list = [];
            double a = Math.Abs(CurveParam.SweepAngle);
            int pointCount = 4;
            double roundedSweep = Math.Round(a);
            roundedSweep = (roundedSweep == 0.0) ? 1.0 : roundedSweep;
            double angleStep = roundedSweep / (pointCount - 2) * (Math.PI / 180.0);
            if (angleStep < 0.0)
            {
                angleStep = Math.PI / 180.0;
            }
            double startRadians = num * (Math.PI / 180.0);
            double endRadians = endAngle * (Math.PI / 180.0);
            UnitPoint item = new()
            {
                X = (Math.Cos(startRadians) * radius) + xWhole,
                Y = (Math.Sin(startRadians) * radius) + yWhole
            };
            list.Add(item);
            if (CurveParam.Direction == CommonEnums.EArc3PDirection.kCW)
            {
                if (num < endAngle)
                {
                    for (double radians = startRadians - angleStep; radians >= 0.0; radians -= angleStep)
                    {
                        item = new UnitPoint
                        {
                            X = (Math.Cos(radians) * radius) + xWhole,
                            Y = (Math.Sin(radians) * radius) + yWhole
                        };
                        list.Add(item);
                    }
                    for (double topRadians = (Math.PI * 2.0) - angleStep; topRadians > endRadians; topRadians -= angleStep)
                    {
                        item = new UnitPoint
                        {
                            X = (Math.Cos(topRadians) * radius) + xWhole,
                            Y = (Math.Sin(topRadians) * radius) + yWhole
                        };
                        list.Add(item);
                    }
                }
                else
                {
                    for (double downRadians = startRadians - angleStep; downRadians > endRadians; downRadians -= angleStep)
                    {
                        item = new UnitPoint
                        {
                            X = (Math.Cos(downRadians) * radius) + xWhole,
                            Y = (Math.Sin(downRadians) * radius) + yWhole
                        };
                        list.Add(item);
                    }
                }
            }
            else if (num > endAngle)
            {
                for (double upperRadians = startRadians + angleStep; upperRadians <= Math.PI * 2.0; upperRadians += angleStep)
                {
                    item = new UnitPoint
                    {
                        X = (Math.Cos(upperRadians) * radius) + xWhole,
                        Y = (Math.Sin(upperRadians) * radius) + yWhole
                    };
                    list.Add(item);
                }
                for (double lowerRadians = angleStep; lowerRadians < endRadians; lowerRadians += angleStep)
                {
                    item = new UnitPoint
                    {
                        X = (Math.Cos(lowerRadians) * radius) + xWhole,
                        Y = (Math.Sin(lowerRadians) * radius) + yWhole
                    };
                    list.Add(item);
                }
            }
            else
            {
                for (double spanRadians = startRadians + angleStep; spanRadians < endRadians; spanRadians += angleStep)
                {
                    item = new UnitPoint
                    {
                        X = (Math.Cos(spanRadians) * radius) + xWhole,
                        Y = (Math.Sin(spanRadians) * radius) + yWhole
                    };
                    list.Add(item);
                }
            }
            item = new UnitPoint
            {
                X = (Math.Cos(endRadians) * radius) + xWhole,
                Y = (Math.Sin(endRadians) * radius) + yWhole
            };
            list.Add(item);
            if (list.Count <= 2)
            {
                return [.. list];
            }
            UnitPoint firstUnitPoint = LineHelper.LineMidpoint(list[1], list[2]);
            double distance = PointHelper.Distance(firstUnitPoint, CurveParam.CenterPoint);
            double radialOffset = (CurveParam.Radius * CurveParam.Radius / distance) - CurveParam.Radius;
            List<UnitPoint> unitPoints = [];
            int lastIndex = list.Count - 1;
            for (int i = 1; i < lastIndex; i++)
            {
                UnitPoint unitPoint = list[i] - CurveParam.CenterPoint;
                double offsetX = radialOffset * unitPoint.XWhole / CurveParam.Radius;
                double offsetY = radialOffset * unitPoint.YWhole / CurveParam.Radius;
                unitPoints.Add(list[i] + new UnitPoint(offsetX, offsetY));
            }
            unitPoints.Insert(0, list.First());
            unitPoints.Add(list.Last());
            return [.. unitPoints];
        }

        public override IDrawObject? Offset(double offsetBy, bool isInsideOffset, CloseShapeTool closeShape, bool canResolveLoops = true)
        {
            CurveParameter curveParameter = OffsetHelper.OffsetCurve(CurveParam, offsetBy, isInsideOffset, closeShape);
            return !(curveParameter.Radius < CommonConstants.MMScan) ? ShapeFactory.CreateShape(CommonEnums.EShape.Curve, curveParameter) : null;
        }

        public override UnitPoint[] OffsetEndPoints(double offsetBy)
        {
            CurveTool curveTool = (CurveTool)Clone();
            double newRadius = curveTool.CurveParam.Radius + offsetBy;
            curveTool.CurveParam.ChangeRadius(newRadius);
            return
            [
                curveTool.CurveParam.StartPoint,
                curveTool.CurveParam.EndPoint
            ];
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
