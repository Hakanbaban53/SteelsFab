using SteelsFab.CadCam.CAM.Connections;
using SteelsFab.CadCam.Shared.Core;
using System;
using System.Collections.Generic;
using Avalonia;

namespace SteelsFab.CadCam.Shared.ShapeHelpers
{
    internal static class PolarDimensionHelper
    {
        public static List<IDrawObject> GetDimensionObjects(UnitPoint dimensionReferencePoint, UnitPoint secondReferencePoint, UnitPoint dimensionLocationPoint, CommonEnums.DimensionType dimensionType)
        {
            double dimensionArrowLength = CommonDimensionHelper.GetDimensionArrowLength();
            double dimensionTextSize = CommonDimensionHelper.GetDimensionTextSize();
            double connectingLineMinLength = CommonDimensionHelper.GetConnectingLineMinLength();
            double dimensionTextGuideLineLength = CommonDimensionHelper.GetDimensionTextGuideLineLength();
            List<IDrawObject> list = [];
            CommonDimensionHelper.DecideLineStartPointEndPoint(ref dimensionReferencePoint, ref secondReferencePoint);
            LineTool line = LineTool.GetLine(new LineParameter(dimensionReferencePoint, secondReferencePoint));
            double num = PointHelper.Distance(dimensionLocationPoint, dimensionReferencePoint, isRounded: false);
            double distance = PointHelper.Distance(dimensionLocationPoint, secondReferencePoint, isRounded: false);
            UnitPoint secondUnitPoint = (num < distance) ? dimensionReferencePoint : secondReferencePoint;
            double offsetBy = DistanceAcrossAngle(dimensionLocationPoint, secondUnitPoint, line.LineParam.Angle);
            double mouseAngle = CommonDimensionHelper.GetMousePointDirection((LineTool)line.Clone(), dimensionLocationPoint) ? (line.LineParam.Angle - 90.0) : (line.LineParam.Angle + 90.0);
            double angleRadians = ConversionHelper.DegressToRadians(mouseAngle);
            LineTool dimensionLine = CommonDimensionHelper.GetDimensionLine(dimensionReferencePoint, dimensionLocationPoint, angleRadians, offsetBy, dimensionType);
            LineTool otherDimensionLine = CommonDimensionHelper.GetDimensionLine(secondReferencePoint, dimensionLocationPoint, angleRadians, offsetBy, dimensionType);
            ConnectingLineDetails connectingLine = CommonDimensionHelper.GetConnectingLine(dimensionLine.LineParam.EndPoint, otherDimensionLine.LineParam.EndPoint);
            double otherAngle = (line.LineParam.Angle + 180.0) % 360.0;
            LineTool arrowLine = CommonDimensionHelper.GetArrowLine(dimensionLine.LineParam.EndPoint, otherAngle, 0.0 - CommonDimensionHelper.ArrowAngle, 0.0 - dimensionArrowLength);
            LineTool otherArrowLine = CommonDimensionHelper.GetArrowLine(dimensionLine.LineParam.EndPoint, otherAngle, CommonDimensionHelper.ArrowAngle, 0.0 - dimensionArrowLength);
            double angle = line.LineParam.Angle;
            LineTool secondArrowLine = CommonDimensionHelper.GetArrowLine(otherDimensionLine.LineParam.EndPoint, angle, 0.0 - CommonDimensionHelper.ArrowAngle, 0.0 - dimensionArrowLength);
            LineTool thirdArrowLine = CommonDimensionHelper.GetArrowLine(otherDimensionLine.LineParam.EndPoint, angle, CommonDimensionHelper.ArrowAngle, 0.0 - dimensionArrowLength);
            string dimensionValue = CommonDimensionHelper.GetDimensionValue(dimensionReferencePoint, secondReferencePoint, dimensionType);
            Size textBoundingBox = CommonDimensionHelper.GetTextSize(dimensionValue, dimensionTextSize);
            UnitPoint unitPoint = new(connectingLine.MidPoint.X - (textBoundingBox.Width / 2.0), connectingLine.MidPoint.Y + (textBoundingBox.Height / 2.0));
            TextParameter textParameter = CommonDimensionHelper.GetTextParameter(unitPoint, dimensionValue, dimensionTextSize);
            double textClearance = (textBoundingBox.Width / 2.0) + (1.0 * CommonConstants.MMScan);
            LineTool brokenConnectingLine = CommonDimensionHelper.GetBrokenConnectingLine(connectingLine.MidPoint, connectingLine.Line.LineParam.StartPoint, textClearance);
            LineTool otherBrokenConnectingLine = CommonDimensionHelper.GetBrokenConnectingLine(connectingLine.MidPoint, connectingLine.Line.LineParam.EndPoint, textClearance);
            if (connectingLine.Line.LineParam.Length < textBoundingBox.Width + (2.0 * connectingLineMinLength))
            {
                if (PointHelper.Distance(connectingLine.MidPoint, connectingLine.Line.LineParam.StartPoint) > textClearance)
                {
                    brokenConnectingLine.RotateShape(180.0, brokenConnectingLine.LineParam.StartPoint);
                    otherBrokenConnectingLine.RotateShape(180.0, otherBrokenConnectingLine.LineParam.StartPoint);
                }
                brokenConnectingLine.LineParam.Length = connectingLineMinLength;
                arrowLine.RotateShape(180.0, brokenConnectingLine.LineParam.StartPoint);
                otherArrowLine.RotateShape(180.0, brokenConnectingLine.LineParam.StartPoint);
                otherBrokenConnectingLine.LineParam.Length = connectingLineMinLength;
                secondArrowLine.RotateShape(180.0, otherBrokenConnectingLine.LineParam.StartPoint);
                thirdArrowLine.RotateShape(180.0, otherBrokenConnectingLine.LineParam.StartPoint);
                double textRotation = 0.0;
                if (brokenConnectingLine.LineParam.Angle is not 0.0 and not 180.0)
                {
                    if (brokenConnectingLine.LineParam.Angle is not 90.0 and not 270.0 and (<= 0.0 or >= 90.0) and (<= 270.0 or >= 360.0))
                    {
                        if (brokenConnectingLine.LineParam.Angle is (> 90.0 and < 180.0) or (> 180.0 and < 270.0))
                        {
                            textRotation = 180.0;
                        }
                    }
                    else
                    {
                        textRotation = 0.0;
                    }
                }
                else
                {
                    textRotation = 90.0;
                }
                UnitPoint p = HitUtil.LineEndpoint(brokenConnectingLine.LineParam.EndPoint, ConversionHelper.DegressToRadians(textRotation), dimensionTextGuideLineLength, isRounded: false);
                LineParameter lineParameter = new(brokenConnectingLine.LineParam.EndPoint, p);
                LineTool otherLine = LineTool.GetLine(lineParameter);
                if (textRotation == 0.0)
                {
                    unitPoint = new UnitPoint(otherLine.LineParam.EndPoint.X + (textBoundingBox.Height / 2.0), otherLine.LineParam.EndPoint.Y + (textBoundingBox.Height / 2.0));
                }
                else if (textRotation == 180.0)
                {
                    unitPoint = new UnitPoint(otherLine.LineParam.EndPoint.X - (textBoundingBox.Width + (textBoundingBox.Height / 2.0)), otherLine.LineParam.EndPoint.Y + (textBoundingBox.Height / 2.0));
                }
                else if (textRotation == 90.0)
                {
                    unitPoint = new UnitPoint(otherLine.LineParam.EndPoint.X - (textBoundingBox.Width / 2.0), otherLine.LineParam.EndPoint.Y + textBoundingBox.Height + (textBoundingBox.Height / 2.0));
                }
                textParameter.FirstPoint = unitPoint;
                list.Add(otherLine);
            }
            list.Add(dimensionLine);
            list.Add(otherDimensionLine);
            list.Add(arrowLine);
            list.Add(otherArrowLine);
            list.Add(secondArrowLine);
            list.Add(thirdArrowLine);
            list.Add(ShapeFactory.CreateShape(CommonEnums.EShape.Text, textParameter));
            list.Add(brokenConnectingLine);
            list.Add(otherBrokenConnectingLine);
            return list;
        }

        private static double DistanceAcrossAngle(UnitPoint firstUnitPoint, UnitPoint secondUnitPoint, double angle)
        {
            LineTool line = LineTool.GetLine(new LineParameter(secondUnitPoint, firstUnitPoint));
            double angleDifference = angle - line.LineParam.Angle;
            double value = line.LineParam.Length * Math.Sin(ConversionHelper.DegressToRadians(angleDifference));
            return Math.Abs(value);
        }
    }
}
