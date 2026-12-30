using SteelsFab.CadCam.Shared.ShapeHelpers;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using ProtoBuf;
using Avalonia;

namespace SteelsFab.CadCam.Shared.Core
{
    [ProtoContract(SkipConstructor = true)]
    internal sealed class AlignDimensionParameter : AxisDimensionParameter
    {
        [ProtoMember(1)]
        public override UnitPoint Step1point { get; set; }

        [ProtoMember(2)]
        public override UnitPoint Step2point { get; set; }

        [ProtoMember(3)]
        public override UnitPoint Step3point { get; set; }

        public AlignDimensionParameter(UnitPoint mousePoint, IDrawObject targetParentObject, IDrawObject? targetChildObject)
        {
            AttachToObject(mousePoint, targetParentObject, targetChildObject);
        }

        public AlignDimensionParameter(UnitPoint mousePoint, UnitPoint targetPoint, UnitPoint otherTargetPoint, IDrawObject? targetObject, IDrawObject? otherTargetObject)
        {
            AttachToPoints(mousePoint, targetPoint, otherTargetPoint, targetObject, otherTargetObject);
        }

        public AlignDimensionParameter(UnitPoint mousePoint, UnitPoint targetPoint, UnitPoint otherTargetPoint, List<IDrawObject> dimensionObjects)
        {
            UsePoints(mousePoint, targetPoint, otherTargetPoint, dimensionObjects);
        }

        private AlignDimensionParameter(CommonEnums.DimensionOwnerType dimensionOwnerType, UnitPoint mousePoint, List<DimensionOwnerDetail>? dimensionData)
        {
            Restore(dimensionOwnerType, mousePoint, dimensionData);
        }

        protected override AxisDimensionParameter CreateCopy()
        {
            return new AlignDimensionParameter(DimensionOwnerType, MousePoint, CloneDimensionOwnerDetails());
        }

        protected override string GetDimensionText(params UnitPoint[] targetPoints)
        {
            return Math.Round(Math.Abs(PointHelper.Distance(targetPoints.First(), targetPoints.Last())), 4).ToString(CultureInfo.CurrentCulture);
        }

        protected override List<IDrawObject> GetAxisDimensionObjects(UnitPoint startPoint, UnitPoint endPoint)
        {
            List<IDrawObject> list = [];
            OrderPointsAccordingToYValues(ref startPoint, ref endPoint);
            double num = LineHelper.LineAngle(startPoint, endPoint);
            double mouseAngle = LineHelper.LineAngle(startPoint, MousePoint);
            int offsetSign = num.GreaterThanInP4(mouseAngle) ? (-90) : 90;
            double length = Math.Cos(ConversionHelper.DegressToRadians(90.0 - Math.Abs(num - mouseAngle))) * PointHelper.Distance(startPoint, MousePoint);
            UnitPoint unitPoint = HitUtil.LineEndpointFloating(startPoint, ConversionHelper.DegressToRadians(num + offsetSign), length, roundToWhole: false);
            UnitPoint otherUnitPoint = HitUtil.LineEndpointFloating(endPoint, ConversionHelper.DegressToRadians(num + offsetSign), length, roundToWhole: false);
            double dimensionAngle = LineHelper.LineAngle(unitPoint, otherUnitPoint);
            UnitPoint textCenter = LineHelper.LineMidpoint(unitPoint, otherUnitPoint);
            string dimensionText = GetDimensionText(startPoint, endPoint);
            Size dimensionTextBoundingBox = GetDimensionTextBounds(dimensionText);
            UnitPoint otherStartPoint = new(textCenter.X - (dimensionTextBoundingBox.Width / 2.0), textCenter.Y + (dimensionTextBoundingBox.Height / 2.0));
            double offsetBy = (dimensionTextBoundingBox.Width / 2.0) + (1.0 * CommonConstants.MMScan);
            UnitPoint thirdUnitPoint = HitUtil.LineEndpoint(textCenter, ConversionHelper.DegressToRadians(dimensionAngle + 180.0), offsetBy, isRounded: false);
            UnitPoint anotherPoint = HitUtil.LineEndpoint(textCenter, ConversionHelper.DegressToRadians(dimensionAngle), offsetBy, isRounded: false);
            double minBirdgeLineLength = GetMinBirdgeLineLength();
            if (PointHelper.Distance(unitPoint, otherUnitPoint) < dimensionTextBoundingBox.Width + (2.0 * minBirdgeLineLength))
            {
                thirdUnitPoint = HitUtil.LineEndpoint(unitPoint, ConversionHelper.DegressToRadians(dimensionAngle + 180.0), minBirdgeLineLength, isRounded: false);
                anotherPoint = HitUtil.LineEndpoint(otherUnitPoint, ConversionHelper.DegressToRadians(dimensionAngle), minBirdgeLineLength, isRounded: false);
                double textRotation = 0.0;
                double extensionAngle = LineHelper.LineAngle(unitPoint, thirdUnitPoint);
                if (extensionAngle is not 0.0 and not 180.0)
                {
                    if (extensionAngle is not 90.0 and not 270.0 and (<= 0.0 or >= 90.0) and (<= 270.0 or >= 360.0))
                    {
                        if (extensionAngle is (> 90.0 and < 180.0) or (> 180.0 and < 270.0))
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
                double dimensionTailLineLength = GetDimensionTailLineLength();
                UnitPoint p = HitUtil.LineEndpoint(thirdUnitPoint, ConversionHelper.DegressToRadians(textRotation), dimensionTailLineLength, isRounded: false);
                list.Add(LineTool.GetLine(new LineParameter(thirdUnitPoint, p)));
                if (textRotation == 0.0)
                {
                    otherStartPoint = new UnitPoint(p.X + (dimensionTextBoundingBox.Height / 2.0), p.Y + (dimensionTextBoundingBox.Height / 2.0));
                }
                else if (textRotation == 180.0)
                {
                    otherStartPoint = new UnitPoint(p.X - (dimensionTextBoundingBox.Width + (dimensionTextBoundingBox.Height / 2.0)), p.Y + (dimensionTextBoundingBox.Height / 2.0));
                }
                else if (textRotation == 90.0)
                {
                    otherStartPoint = new UnitPoint(p.X - (dimensionTextBoundingBox.Width / 2.0), p.Y + dimensionTextBoundingBox.Height + (dimensionTextBoundingBox.Height / 2.0));
                }
            }
            List<UnitPoint> points = [startPoint, unitPoint, thirdUnitPoint];
            PolyLineTool polyLine = PolyLineTool.GetPolyLine(new PolyLineParameter(points));
            List<UnitPoint> unitPoints = [endPoint, otherUnitPoint, anotherPoint];
            PolyLineTool otherPolyLine = PolyLineTool.GetPolyLine(new PolyLineParameter(unitPoints));
            list.Add(polyLine);
            list.Add(otherPolyLine);
            IDrawObject arrow = GetArrow(unitPoint, thirdUnitPoint);
            IDrawObject otherArrow = GetArrow(otherUnitPoint, anotherPoint);
            list.Add(arrow);
            list.Add(otherArrow);
            IDrawObject otherDimensionText = GetDimensionText(otherStartPoint, dimensionText);
            if (otherDimensionText != null)
            {
                list.Add(otherDimensionText);
            }
            DimensionText = dimensionText;
            return list;
        }
    }
}
