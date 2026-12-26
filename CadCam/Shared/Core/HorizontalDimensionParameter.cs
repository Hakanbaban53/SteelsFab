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
    internal sealed class HorizontalDimensionParameter : AxisDimensionParameter
    {
        [ProtoMember(1)]
        public override UnitPoint Step1point { get; set; }

        [ProtoMember(2)]
        public override UnitPoint Step2point { get; set; }

        [ProtoMember(3)]
        public override UnitPoint Step3point { get; set; }

        public HorizontalDimensionParameter(UnitPoint mousePoint, IDrawObject targetParentObject, IDrawObject? targetChildObject)
        {
            AttachToObject(mousePoint, targetParentObject, targetChildObject);
        }

        public HorizontalDimensionParameter(UnitPoint mousePoint, UnitPoint targetPoint, UnitPoint otherTargetPoint, IDrawObject? targetObject, IDrawObject? otherTargetObject)
        {
            AttachToPoints(mousePoint, targetPoint, otherTargetPoint, targetObject, otherTargetObject);
        }

        public HorizontalDimensionParameter(UnitPoint mousePoint, UnitPoint targetPoint, UnitPoint otherTargetPoint, List<IDrawObject> dimensionObjects)
        {
            UsePoints(mousePoint, targetPoint, otherTargetPoint, dimensionObjects);
        }

        private HorizontalDimensionParameter(CommonEnums.DimensionOwnerType dimensionOwnerType, UnitPoint mousePoint, List<DimensionOwnerDetail>? dimensionData)
        {
            Restore(dimensionOwnerType, mousePoint, dimensionData);
        }

        protected override AxisDimensionParameter CreateCopy()
        {
            return new HorizontalDimensionParameter(DimensionOwnerType, MousePoint, CloneDimensionOwnerDetails());
        }

        protected override string GetDimensionText(params UnitPoint[] targetPoints)
        {
            return Math.Round(Math.Abs(targetPoints.First().XWhole - targetPoints.Last().XWhole), 4).ToString(CultureInfo.CurrentCulture);
        }

        protected override List<IDrawObject> GetAxisDimensionObjects(UnitPoint startPoint, UnitPoint endPoint)
        {
            List<IDrawObject> list = [];
            OrderPointsAccordingToYValues(ref startPoint, ref endPoint);
            UnitPoint lineStart = new(startPoint.X, MousePoint.Y);
            UnitPoint lineEnd = new(endPoint.X, MousePoint.Y);
            double angle = LineHelper.LineAngle(lineStart, lineEnd);
            UnitPoint middle = LineHelper.LineMidpoint(lineStart, lineEnd);
            string dimensionText = GetDimensionText(startPoint, endPoint);
            Size dimensionTextBoundingBox = GetDimensionTextBounds(dimensionText);
            UnitPoint textPosition = new(middle.X - (dimensionTextBoundingBox.Width / 2.0), middle.Y + (dimensionTextBoundingBox.Height / 2.0));
            double gap = (dimensionTextBoundingBox.Width / 2.0) + (1.0 * CommonConstants.MMScan);
            UnitPoint firstTip = HitUtil.LineEndpoint(middle, ConversionHelper.DegressToRadians(angle + 180.0), gap, isRounded: false);
            UnitPoint secondTip = HitUtil.LineEndpoint(middle, ConversionHelper.DegressToRadians(angle), gap, isRounded: false);
            double minBirdgeLineLength = GetMinBirdgeLineLength();
            if (PointHelper.Distance(lineStart, lineEnd) < dimensionTextBoundingBox.Width + (2.0 * minBirdgeLineLength))
            {
                firstTip = HitUtil.LineEndpoint(lineStart, ConversionHelper.DegressToRadians(angle + 180.0), minBirdgeLineLength, isRounded: false);
                secondTip = HitUtil.LineEndpoint(lineEnd, ConversionHelper.DegressToRadians(angle), minBirdgeLineLength, isRounded: false);
                double direction = LineHelper.LineAngle(lineStart, firstTip) % 360.0;
                if (direction.EqualsInPrecision4(0.0))
                {
                    textPosition = new UnitPoint(firstTip.X + (gap / 2.0), firstTip.Y + (dimensionTextBoundingBox.Height / 2.0));
                }
                else if (direction.EqualsInPrecision4(180.0))
                {
                    textPosition = new UnitPoint(firstTip.X - (gap / 2.0) - dimensionTextBoundingBox.Width, firstTip.Y + (dimensionTextBoundingBox.Height / 2.0));
                }
            }
            List<UnitPoint> firstLeader = [startPoint, lineStart, firstTip];
            PolyLineTool firstPolyLine = PolyLineTool.GetPolyLine(new PolyLineParameter(firstLeader));
            List<UnitPoint> secondLeader = [endPoint, lineEnd, secondTip];
            PolyLineTool secondPolyLine = PolyLineTool.GetPolyLine(new PolyLineParameter(secondLeader));
            list.Add(firstPolyLine);
            list.Add(secondPolyLine);
            IDrawObject firstArrow = GetArrow(lineStart, firstTip);
            IDrawObject secondArrow = GetArrow(lineEnd, secondTip);
            list.Add(firstArrow);
            list.Add(secondArrow);
            IDrawObject textShape = GetDimensionText(textPosition, dimensionText);
            if (textShape != null)
            {
                list.Add(textShape);
            }
            DimensionText = dimensionText;
            return list;
        }
    }
}
