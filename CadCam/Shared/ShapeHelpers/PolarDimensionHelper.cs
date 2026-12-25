using SteelsFab.CadCam.CAM.Connections;
using SteelsFab.CadCam.Shared.Core;
using System;
using System.Collections.Generic;
using Avalonia;

namespace SteelsFab.CadCam.Shared.ShapeHelpers
{
    internal static class PolarDimensionHelper
    {
        public static List<IDrawObject> GetDimensionObjects(UnitPoint dimensionReferencePoint, UnitPoint unitPoint1, UnitPoint dimensionLocationPoint, CommonEnums.DimensionType dimensionType0)
        {
            double dimensionArrowLength = CommonDimensionHelper.GetDimensionArrowLength();
            double dimensionTextSize = CommonDimensionHelper.GetDimensionTextSize();
            double connectingLineMinLength = CommonDimensionHelper.GetConnectingLineMinLength();
            double dimensionTextGuideLineLength = CommonDimensionHelper.GetDimensionTextGuideLineLength();
            List<IDrawObject> list = [];
            CommonDimensionHelper.DecideLineStartPointEndPoint(ref dimensionReferencePoint, ref unitPoint1);
            LineTool line = LineTool.GetLine(new LineParameter(dimensionReferencePoint, unitPoint1));
            double num = PointHelper.Distance(dimensionLocationPoint, dimensionReferencePoint, bool0: false);
            double distance = PointHelper.Distance(dimensionLocationPoint, unitPoint1, bool0: false);
            UnitPoint secondUnitPoint = (num < distance) ? dimensionReferencePoint : unitPoint1;
            double double_ = DistanceAcrossAngle(dimensionLocationPoint, secondUnitPoint, line.LineParam.Angle);
            double double_2 = CommonDimensionHelper.GetMousePointDirection((LineTool)line.Clone(), dimensionLocationPoint) ? (line.LineParam.Angle - 90.0) : (line.LineParam.Angle + 90.0);
            double double_3 = ConversionHelper.DegressToRadians(double_2);
            LineTool dimensionLine = CommonDimensionHelper.GetDimensionLine(dimensionReferencePoint, dimensionLocationPoint, double_3, double_, dimensionType0);
            LineTool dimensionLine2 = CommonDimensionHelper.GetDimensionLine(unitPoint1, dimensionLocationPoint, double_3, double_, dimensionType0);
            ConnectingLineDetails connectingLine = CommonDimensionHelper.GetConnectingLine(dimensionLine.LineParam.EndPoint, dimensionLine2.LineParam.EndPoint);
            double double_4 = (line.LineParam.Angle + 180.0) % 360.0;
            LineTool arrowLine = CommonDimensionHelper.GetArrowLine(dimensionLine.LineParam.EndPoint, double_4, 0.0 - CommonDimensionHelper.ArrowAngle, 0.0 - dimensionArrowLength);
            LineTool arrowLine2 = CommonDimensionHelper.GetArrowLine(dimensionLine.LineParam.EndPoint, double_4, CommonDimensionHelper.ArrowAngle, 0.0 - dimensionArrowLength);
            double angle = line.LineParam.Angle;
            LineTool arrowLine3 = CommonDimensionHelper.GetArrowLine(dimensionLine2.LineParam.EndPoint, angle, 0.0 - CommonDimensionHelper.ArrowAngle, 0.0 - dimensionArrowLength);
            LineTool arrowLine4 = CommonDimensionHelper.GetArrowLine(dimensionLine2.LineParam.EndPoint, angle, CommonDimensionHelper.ArrowAngle, 0.0 - dimensionArrowLength);
            string dimensionValue = CommonDimensionHelper.GetDimensionValue(dimensionReferencePoint, unitPoint1, dimensionType0);
            Size textBoundingBox = CommonDimensionHelper.GetTextSize(dimensionValue, dimensionTextSize);
            UnitPoint unitPoint = new(connectingLine.MidPoint.X - (textBoundingBox.Width / 2.0), connectingLine.MidPoint.Y + (textBoundingBox.Height / 2.0));
            TextParameter textParameter = CommonDimensionHelper.GetTextParameter(unitPoint, dimensionValue, dimensionTextSize);
            double num3 = (textBoundingBox.Width / 2.0) + (1.0 * CommonConstants.MMScan);
            LineTool brokenConnectingLine = CommonDimensionHelper.GetBrokenConnectingLine(connectingLine.MidPoint, connectingLine.Line.LineParam.StartPoint, num3);
            LineTool brokenConnectingLine2 = CommonDimensionHelper.GetBrokenConnectingLine(connectingLine.MidPoint, connectingLine.Line.LineParam.EndPoint, num3);
            if (connectingLine.Line.LineParam.Length < textBoundingBox.Width + (2.0 * connectingLineMinLength))
            {
                if (PointHelper.Distance(connectingLine.MidPoint, connectingLine.Line.LineParam.StartPoint) > num3)
                {
                    brokenConnectingLine.RotateShape(180.0, brokenConnectingLine.LineParam.StartPoint);
                    brokenConnectingLine2.RotateShape(180.0, brokenConnectingLine2.LineParam.StartPoint);
                }
                brokenConnectingLine.LineParam.Length = connectingLineMinLength;
                arrowLine.RotateShape(180.0, brokenConnectingLine.LineParam.StartPoint);
                arrowLine2.RotateShape(180.0, brokenConnectingLine.LineParam.StartPoint);
                brokenConnectingLine2.LineParam.Length = connectingLineMinLength;
                arrowLine3.RotateShape(180.0, brokenConnectingLine2.LineParam.StartPoint);
                arrowLine4.RotateShape(180.0, brokenConnectingLine2.LineParam.StartPoint);
                double num4 = 0.0;
                if (brokenConnectingLine.LineParam.Angle is not 0.0 and not 180.0)
                {
                    if (brokenConnectingLine.LineParam.Angle is not 90.0 and not 270.0 and (<= 0.0 or >= 90.0) and (<= 270.0 or >= 360.0))
                    {
                        if (brokenConnectingLine.LineParam.Angle is (> 90.0 and < 180.0) or (> 180.0 and < 270.0))
                        {
                            num4 = 180.0;
                        }
                    }
                    else
                    {
                        num4 = 0.0;
                    }
                }
                else
                {
                    num4 = 90.0;
                }
                UnitPoint p = HitUtil.LineEndpoint(brokenConnectingLine.LineParam.EndPoint, ConversionHelper.DegressToRadians(num4), dimensionTextGuideLineLength, bool0: false);
                LineParameter lineParameter_ = new(brokenConnectingLine.LineParam.EndPoint, p);
                LineTool line2 = LineTool.GetLine(lineParameter_);
                if (num4 == 0.0)
                {
                    unitPoint = new UnitPoint(line2.LineParam.EndPoint.X + (textBoundingBox.Height / 2.0), line2.LineParam.EndPoint.Y + (textBoundingBox.Height / 2.0));
                }
                else if (num4 == 180.0)
                {
                    unitPoint = new UnitPoint(line2.LineParam.EndPoint.X - (textBoundingBox.Width + (textBoundingBox.Height / 2.0)), line2.LineParam.EndPoint.Y + (textBoundingBox.Height / 2.0));
                }
                else if (num4 == 90.0)
                {
                    unitPoint = new UnitPoint(line2.LineParam.EndPoint.X - (textBoundingBox.Width / 2.0), line2.LineParam.EndPoint.Y + textBoundingBox.Height + (textBoundingBox.Height / 2.0));
                }
                textParameter.FirstPoint = unitPoint;
                list.Add(line2);
            }
            list.Add(dimensionLine);
            list.Add(dimensionLine2);
            list.Add(arrowLine);
            list.Add(arrowLine2);
            list.Add(arrowLine3);
            list.Add(arrowLine4);
            list.Add(ShapeFactory.CreateShape(CommonEnums.EShape.Text, textParameter));
            list.Add(brokenConnectingLine);
            list.Add(brokenConnectingLine2);
            return list;
        }

        private static double DistanceAcrossAngle(UnitPoint firstUnitPoint, UnitPoint secondUnitPoint, double angle)
        {
            LineTool line = LineTool.GetLine(new LineParameter(secondUnitPoint, firstUnitPoint));
            double double_1 = angle - line.LineParam.Angle;
            double value = line.LineParam.Length * Math.Sin(ConversionHelper.DegressToRadians(double_1));
            return Math.Abs(value);
        }
    }
}
