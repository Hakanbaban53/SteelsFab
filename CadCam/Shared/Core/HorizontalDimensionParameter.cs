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

        public HorizontalDimensionParameter(UnitPoint mousePoint, UnitPoint targetPoint1, UnitPoint targetPoint2, IDrawObject? targetObject1, IDrawObject? targetObject2)
        {
            AttachToPoints(mousePoint, targetPoint1, targetPoint2, targetObject1, targetObject2);
        }

        public HorizontalDimensionParameter(UnitPoint mousePoint, UnitPoint targetPoint1, UnitPoint targetPoint2, List<IDrawObject> dimensionObjects)
        {
            UsePoints(mousePoint, targetPoint1, targetPoint2, dimensionObjects);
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
            UnitPoint unitPoint = new(startPoint.X, MousePoint.Y);
            UnitPoint unitPoint2 = new(endPoint.X, MousePoint.Y);
            double num = LineHelper.LineAngle(unitPoint, unitPoint2);
            UnitPoint unitPoint_ = LineHelper.LineMidpoint(unitPoint, unitPoint2);
            string dimensionText = GetDimensionText(startPoint, endPoint);
            Size dimensionTextBoundingBox = GetDimensionTextBounds(dimensionText);
            UnitPoint startPoint2 = new(unitPoint_.X - (dimensionTextBoundingBox.Width / 2.0), unitPoint_.Y + (dimensionTextBoundingBox.Height / 2.0));
            double num2 = (dimensionTextBoundingBox.Width / 2.0) + (1.0 * CommonConstants.MMScan);
            UnitPoint unitPoint3 = HitUtil.LineEndpoint(unitPoint_, ConversionHelper.DegressToRadians(num + 180.0), num2, bool0: false);
            UnitPoint unitPoint4 = HitUtil.LineEndpoint(unitPoint_, ConversionHelper.DegressToRadians(num), num2, bool0: false);
            double minBirdgeLineLength = GetMinBirdgeLineLength();
            if (PointHelper.Distance(unitPoint, unitPoint2) < dimensionTextBoundingBox.Width + (2.0 * minBirdgeLineLength))
            {
                unitPoint3 = HitUtil.LineEndpoint(unitPoint, ConversionHelper.DegressToRadians(num + 180.0), minBirdgeLineLength, bool0: false);
                unitPoint4 = HitUtil.LineEndpoint(unitPoint2, ConversionHelper.DegressToRadians(num), minBirdgeLineLength, bool0: false);
                double double_ = LineHelper.LineAngle(unitPoint, unitPoint3) % 360.0;
                if (double_.EqualsInPrecision4(0.0))
                {
                    startPoint2 = new UnitPoint(unitPoint3.X + (num2 / 2.0), unitPoint3.Y + (dimensionTextBoundingBox.Height / 2.0));
                }
                else if (double_.EqualsInPrecision4(180.0))
                {
                    startPoint2 = new UnitPoint(unitPoint3.X - (num2 / 2.0) - dimensionTextBoundingBox.Width, unitPoint3.Y + (dimensionTextBoundingBox.Height / 2.0));
                }
            }
            List<UnitPoint> list2 = [startPoint, unitPoint, unitPoint3];
            PolyLineTool polyLine = PolyLineTool.GetPolyLine(new PolyLineParameter(list2));
            List<UnitPoint> list3 = [endPoint, unitPoint2, unitPoint4];
            PolyLineTool polyLine2 = PolyLineTool.GetPolyLine(new PolyLineParameter(list3));
            list.Add(polyLine);
            list.Add(polyLine2);
            IDrawObject arrow = GetArrow(unitPoint, unitPoint3);
            IDrawObject arrow2 = GetArrow(unitPoint2, unitPoint4);
            list.Add(arrow);
            list.Add(arrow2);
            IDrawObject dimensionText2 = GetDimensionText(startPoint2, dimensionText);
            if (dimensionText2 != null)
            {
                list.Add(dimensionText2);
            }
            DimensionText = dimensionText;
            return list;
        }
    }
}
