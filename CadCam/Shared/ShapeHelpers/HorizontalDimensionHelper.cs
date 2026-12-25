using SteelsFab.CadCam.CAM.Connections;
using SteelsFab.CadCam.Shared.Core;
using System;
using System.Collections.Generic;
using Avalonia;

namespace SteelsFab.CadCam.Shared.ShapeHelpers
{
    internal static class HorizontalDimensionHelper
    {
        public static List<IDrawObject> GetDimensionObjects(UnitPoint dimensionReferencePoint, UnitPoint secondUnitPoint, UnitPoint dimensionLocationPoint, CommonEnums.DimensionType dimensionType0)
        {
            double dimensionArrowLength = CommonDimensionHelper.GetDimensionArrowLength();
            double dimensionTextSize = CommonDimensionHelper.GetDimensionTextSize();
            double connectingLineMinLength = CommonDimensionHelper.GetConnectingLineMinLength();
            double dimensionTextGuideLineLength = CommonDimensionHelper.GetDimensionTextGuideLineLength();
            List<IDrawObject> list = [];
            CommonDimensionHelper.DecideLineStartPointEndPoint(ref dimensionReferencePoint, ref secondUnitPoint);
            UnitPoint p = dimensionReferencePoint;
            UnitPoint p2 = new(secondUnitPoint.X, dimensionReferencePoint.Y);
            LineTool lineTool = LineTool.GetLine(new LineParameter(p, p2));
            double double_ = Math.Abs(dimensionLocationPoint.Y - dimensionLocationPoint.Y);
            double double_2 = CommonDimensionHelper.GetMousePointDirection((LineTool)lineTool.Clone(), dimensionLocationPoint) ? (lineTool.LineParam.Angle - 90.0) : (lineTool.LineParam.Angle + 90.0);
            double double_3 = ConversionHelper.DegressToRadians(double_2);
            LineTool dimensionLine = CommonDimensionHelper.GetDimensionLine(dimensionReferencePoint, dimensionLocationPoint, double_3, double_, dimensionType0);
            LineTool dimensionLine2 = CommonDimensionHelper.GetDimensionLine(secondUnitPoint, dimensionLocationPoint, double_3, double_, dimensionType0);
            ConnectingLineDetails connectingLine = CommonDimensionHelper.GetConnectingLine(dimensionLine.LineParam.EndPoint, dimensionLine2.LineParam.EndPoint);
            double double_4 = (lineTool.LineParam.Angle + 180.0) % 360.0;
            LineTool arrowLine = CommonDimensionHelper.GetArrowLine(dimensionLine.LineParam.EndPoint, double_4, 0.0 - CommonDimensionHelper.ArrowAngle, 0.0 - dimensionArrowLength);
            LineTool arrowLine2 = CommonDimensionHelper.GetArrowLine(dimensionLine.LineParam.EndPoint, double_4, CommonDimensionHelper.ArrowAngle, 0.0 - dimensionArrowLength);
            double angle = lineTool.LineParam.Angle;
            LineTool arrowLine3 = CommonDimensionHelper.GetArrowLine(dimensionLine2.LineParam.EndPoint, angle, 0.0 - CommonDimensionHelper.ArrowAngle, 0.0 - dimensionArrowLength);
            LineTool arrowLine4 = CommonDimensionHelper.GetArrowLine(dimensionLine2.LineParam.EndPoint, angle, CommonDimensionHelper.ArrowAngle, 0.0 - dimensionArrowLength);
            string dimensionValue = CommonDimensionHelper.GetDimensionValue(dimensionReferencePoint, secondUnitPoint, dimensionType0);
            Size textBoundingBox = CommonDimensionHelper.GetTextSize(dimensionValue, dimensionTextSize);
            UnitPoint unitPoint = new(connectingLine.MidPoint.X - (textBoundingBox.Width / 2.0), connectingLine.MidPoint.Y + (textBoundingBox.Height / 2.0));
            TextParameter textParameter = CommonDimensionHelper.GetTextParameter(unitPoint, dimensionValue, dimensionTextSize);
            double num = (textBoundingBox.Width / 2.0) + (1.0 * CommonConstants.MMScan);
            LineTool brokenConnectingLine = CommonDimensionHelper.GetBrokenConnectingLine(connectingLine.MidPoint, connectingLine.Line.LineParam.StartPoint, num);
            LineTool brokenConnectingLine2 = CommonDimensionHelper.GetBrokenConnectingLine(connectingLine.MidPoint, connectingLine.Line.LineParam.EndPoint, num);
            if (connectingLine.Line.LineParam.Length < textBoundingBox.Width + (2.0 * connectingLineMinLength))
            {
                if (PointHelper.Distance(connectingLine.MidPoint, connectingLine.Line.LineParam.StartPoint) > num)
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
                double num2 = 0.0;
                if (brokenConnectingLine.LineParam.Angle is not 0.0 and not 180.0)
                {
                    if (brokenConnectingLine.LineParam.Angle is not 90.0 and not 270.0 and (<= 0.0 or >= 90.0) and (<= 270.0 or >= 360.0))
                    {
                        if (brokenConnectingLine.LineParam.Angle is (> 90.0 and < 180.0) or (> 180.0 and < 270.0))
                        {
                            num2 = 180.0;
                        }
                    }
                    else
                    {
                        num2 = 0.0;
                    }
                }
                else
                {
                    num2 = 90.0;
                }
                UnitPoint p3 = HitUtil.LineEndpoint(brokenConnectingLine.LineParam.EndPoint, ConversionHelper.DegressToRadians(num2), dimensionTextGuideLineLength, bool0: false);
                LineParameter lineParameter_ = new(brokenConnectingLine.LineParam.EndPoint, p3);
                LineTool line = LineTool.GetLine(lineParameter_);
                if (num2 == 0.0)
                {
                    unitPoint = new UnitPoint(line.LineParam.EndPoint.X + (textBoundingBox.Height / 2.0), line.LineParam.EndPoint.Y + (textBoundingBox.Height / 2.0));
                }
                else if (num2 == 180.0)
                {
                    unitPoint = new UnitPoint(line.LineParam.EndPoint.X - (textBoundingBox.Width + (textBoundingBox.Height / 2.0)), line.LineParam.EndPoint.Y + (textBoundingBox.Height / 2.0));
                }
                else if (num2 == 90.0)
                {
                    unitPoint = new UnitPoint(line.LineParam.EndPoint.X - (textBoundingBox.Width / 2.0), line.LineParam.EndPoint.Y + textBoundingBox.Height + (textBoundingBox.Height / 2.0));
                }
                textParameter.FirstPoint = unitPoint;
                list.Add(line);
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
    }
}
