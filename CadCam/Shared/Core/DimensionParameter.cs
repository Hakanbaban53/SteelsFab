using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Diagnostics;
using System;
using System.Collections.Generic;
using ProtoBuf;

namespace SteelsFab.CadCam.Shared.Core
{
    [ProtoContract]
    // This parameter is part of the original CCA dimension contract.
    internal class DimensionParameter : IShapeParameter
    {
        [ProtoMember(1)]
        private readonly double ArrowLength;

        [ProtoMember(2)]
        internal readonly double HalfArrowLength;

        [ProtoMember(3)]
        internal readonly double TextFontSize;

#pragma warning disable CS0414 // Written to and read back by protobuf-net only.
        [ProtoMember(4)]
        internal readonly double ArrowAngle;

        [ProtoMember(5)]
        internal readonly double ConnectingLineMinLength;
#pragma warning restore CS0414

        [ProtoMember(17, AsReference = true)]
        public List<string> AssociatedIDrawObjects;

        [ProtoMember(6)]
        public UnitPoint DimensionReferencePoint1 { get; set; }

        [ProtoMember(7)]
        public UnitPoint DimensionReferencePoint2 { get; set; }

        [ProtoMember(8, AsReference = true)]
        public List<IDrawObject>? DimensionObjects { get; set; }

        [ProtoMember(9)]
        public CommonEnums.DimensionType DimensionType { get; set; }

        [ProtoMember(10)]
        public UnitPoint DimensionLocationPoint { get; set; }

        [ProtoMember(11)]
        public string? DimensionText { get; set; }

        [ProtoMember(12, AsReference = true)]
        public IDrawObject? Object1 { get; set; }

        [ProtoMember(13, AsReference = true)]
        public IDrawObject? Object2 { get; set; }

        [ProtoMember(14, AsReference = true)]
        public LineTool? ReferencedLine1 { get; set; }

        [ProtoMember(15, AsReference = true)]
        public LineTool? ReferencedLine2 { get; set; }

        [ProtoMember(16)]
        public UnitPoint ArcCenterPoint { get; set; }

        public override UnitPoint[] Points
        {
            get => [DimensionReferencePoint1, DimensionLocationPoint, DimensionReferencePoint2];
            set
            {
            }
        }

        public override bool HasEmptyPoint => false;

        public DimensionParameter()
        {
            ArrowLength = 2.5;
            HalfArrowLength = 2.5;
            TextFontSize = 10.0;
            ArrowAngle = 30.0;
            ConnectingLineMinLength = 10.0;
            AssociatedIDrawObjects = [];
            ArrowLength = 2.5 * CommonConstants.MMScan;
            HalfArrowLength = ArrowLength / 2.0;
            TextFontSize = 10.0 * CommonConstants.MMScan;
        }

        public DimensionParameter(UnitPoint dimensionReferencePoint, UnitPoint otherDimensionReferencePoint, UnitPoint dimensionLocationPoint, CommonEnums.DimensionType dimensionType, List<IDrawObject>? dimensionObjects, string? dimensionText)
            : this()
        {
            Action<IDrawObject>? action = null;
            DimensionReferencePoint1 = dimensionReferencePoint;
            DimensionReferencePoint2 = otherDimensionReferencePoint;
            DimensionLocationPoint = dimensionLocationPoint;
            DimensionObjects = [];
            action = s =>
            {
                DimensionObjects.Add(s.Clone());
            };
            ArgumentNullException.ThrowIfNull(dimensionObjects);
            dimensionObjects.ForEach(action);
            DimensionType = dimensionType;
            DimensionText = dimensionText;
            if (DimensionObjects.Count == 0)
            {
                DimensionObjects = GetDimensionObjects();
            }
        }

        public DimensionParameter(UnitPoint dimensionReferencePoint, UnitPoint otherDimensionReferencePoint, UnitPoint dimensionLocationPoint, CommonEnums.DimensionType dimensionType)
            : this()
        {
            DimensionReferencePoint1 = dimensionReferencePoint;
            DimensionReferencePoint2 = otherDimensionReferencePoint;
            DimensionLocationPoint = dimensionLocationPoint;
            DimensionType = dimensionType;
            DimensionObjects = GetDimensionObjects();
            DimensionText = GetDimensionValue(dimensionReferencePoint, otherDimensionReferencePoint, dimensionType);
        }

        [Obsolete("Not in use now", true)]
        public DimensionParameter(DimensionParameter dimensionParameter, bool AngularDimension = true)
            : this((dimensionParameter ?? throw new ArgumentNullException(nameof(dimensionParameter))).Object1, dimensionParameter.Object2, dimensionParameter.DimensionLocationPoint, dimensionParameter.DimensionType, dimensionParameter.DimensionObjects, dimensionParameter.DimensionText)
        {
        }

        public DimensionParameter(IDrawObject? otherObject, IDrawObject? secondObject, UnitPoint dimensionLocationPoint, CommonEnums.DimensionType dimensionType)
            : this()
        {
            Object1 = otherObject;
            Object2 = secondObject;
            DimensionLocationPoint = dimensionLocationPoint;
            DimensionType = dimensionType;
            DimensionObjects = GetDimensionObjects();
            DimensionText = string.Empty;
        }

        public DimensionParameter(IDrawObject? otherObject, IDrawObject? secondObject, UnitPoint dimensionLocationPoint, CommonEnums.DimensionType dimensionType, List<IDrawObject>? dimensionObjects, string? dimensionText)
            : this()
        {
            Action<IDrawObject>? action = null;
            Object1 = otherObject;
            Object2 = secondObject;
            DimensionLocationPoint = dimensionLocationPoint;
            DimensionObjects = [];
            action = s =>
            {
                DimensionObjects.Add(s.Clone());
            };
            ArgumentNullException.ThrowIfNull(dimensionObjects);
            dimensionObjects.ForEach(action);
            DimensionType = dimensionType;
            DimensionText = dimensionText;
            if (DimensionObjects.Count == 0)
            {
                DimensionObjects = GetDimensionObjects();
            }
        }

        public DimensionParameter(IDrawObject otherObject, UnitPoint dimensionLocationPoint, CommonEnums.DimensionType dimensionType)
            : this()
        {
            Object1 = otherObject;
            DimensionLocationPoint = dimensionLocationPoint;
            DimensionType = dimensionType;
            DimensionObjects = GetDimensionObjects();
            DimensionText = string.Empty;
        }

        public DimensionParameter(IDrawObject? otherObject, UnitPoint dimensionLocationPoint, CommonEnums.DimensionType dimensionType, List<IDrawObject>? dimensionObjects, string? dimensionText)
            : this()
        {
            Object1 = otherObject;
            DimensionLocationPoint = dimensionLocationPoint;
            DimensionObjects = [];
            ArgumentNullException.ThrowIfNull(dimensionObjects);
            if (dimensionObjects.Count > 0 && dimensionObjects[0] == null)
            {
                dimensionObjects.Clear();
            }
            dimensionObjects.ForEach(s =>
            {
                DimensionObjects.Add(s.Clone());
            });
            DimensionType = dimensionType;
            DimensionText = dimensionText;
            if (DimensionObjects.Count == 0)
            {
                DimensionObjects = GetDimensionObjects();
            }
            if (DimensionObjects.Count > 0 && DimensionObjects[0] == null)
            {
                DimensionObjects.Clear();
            }
        }

        public DimensionParameter(DimensionParameter dimensionParameter)
            : this((dimensionParameter ?? throw new ArgumentNullException(nameof(dimensionParameter))).DimensionReferencePoint1, dimensionParameter.DimensionReferencePoint2, dimensionParameter.DimensionLocationPoint, dimensionParameter.DimensionType, dimensionParameter.DimensionObjects, dimensionParameter.DimensionText)
        {
        }

        public override void ChangeParameterOrder()
        {
            (DimensionReferencePoint1, DimensionReferencePoint2) =
                (DimensionReferencePoint2, DimensionReferencePoint1);
            if (DimensionObjects.IsNullOrEmpty())
            {
                return;
            }

            DimensionObjects.Reverse();
            foreach (IDrawObject dimensionObject in DimensionObjects)
            {
                dimensionObject?.ShapeParam?.ChangeParameterOrder();
            }

            SetDirty(isDirty: true);
        }

        public override void SetPoint(int pointToChange, UnitPoint point)
        {
        }

        public override void AddOffset(UnitPoint offset)
        {
            DimensionReferencePoint1 += offset;
            DimensionReferencePoint2 += offset;
            DimensionLocationPoint += offset;
            (DimensionObjects ?? throw new UnreachableException("DimensionObjects has no value.")).ForEach(drawing =>
            {
                drawing.ShapeParam.AddOffset(offset);
            });
        }

        public override IShapeParameter CloneParameter()
        {
            DimensionParameter dimensionParameter = new(DimensionReferencePoint1, DimensionReferencePoint2, DimensionLocationPoint, DimensionType, DimensionObjects, DimensionText);
            CloneExtraPropertiesTo(dimensionParameter);
            return dimensionParameter;
        }

        private static string GetDimensionValue(UnitPoint p1, UnitPoint p2, CommonEnums.DimensionType dimensionType)
        {
            double num = 0.0;
            switch (dimensionType)
            {
                case CommonEnums.DimensionType.Horizontal:
                    num = Math.Round(Math.Abs(p1.XWhole - p2.XWhole), 4);
                    break;
                case CommonEnums.DimensionType.Vertical:
                    num = Math.Round(Math.Abs(p1.YWhole - p2.YWhole), 4);
                    break;
                case CommonEnums.DimensionType.Align:
                    num = Math.Round(Math.Abs(PointHelper.Distance(p1, p2)), 4);
                    break;
                case CommonEnums.DimensionType.Diagonal:
                case CommonEnums.DimensionType.Angular:
                case CommonEnums.DimensionType.Diameter:
                case CommonEnums.DimensionType.Radius:
                default:
                    break;
            }
            return num.ToString(System.Globalization.CultureInfo.CurrentCulture);
        }

        private List<IDrawObject> GetDimensionObjects()
        {
            List<IDrawObject> result = [];
            UnitPoint dimensionReferencePoint = DimensionReferencePoint1;
            UnitPoint otherDimensionReferencePoint = DimensionReferencePoint2;
            IDrawObject? @object = Object1;
            IDrawObject? secondObject = Object2;
            UnitPoint dimensionLocationPoint = DimensionLocationPoint;
            switch (DimensionType)
            {
                case CommonEnums.DimensionType.Horizontal:
                    result = HorizontalDimensionHelper.GetDimensionObjects(dimensionReferencePoint, otherDimensionReferencePoint, dimensionLocationPoint, DimensionType);
                    break;
                case CommonEnums.DimensionType.Vertical:
                    result = VerticalDimensionHelper.GetDimensionObjects(dimensionReferencePoint, otherDimensionReferencePoint, dimensionLocationPoint, DimensionType);
                    break;
                case CommonEnums.DimensionType.Align:
                    result = PolarDimensionHelper.GetDimensionObjects(dimensionReferencePoint, otherDimensionReferencePoint, dimensionLocationPoint, DimensionType);
                    break;
                case CommonEnums.DimensionType.Angular:
                    result = AngularDimensionHelper.GetDimensionObjects(@object, secondObject, dimensionLocationPoint, this);
                    break;
                case CommonEnums.DimensionType.Diameter:
                    result = DiameterDimensionHelper.GetDimensionObjects(@object, dimensionLocationPoint, DimensionType);
                    break;
                case CommonEnums.DimensionType.Diagonal:
                case CommonEnums.DimensionType.Radius:
                default:
                    break;
            }
            return result;
        }

        internal static Avalonia.Size GetTextSize(string text, double fontSize)
        {
            return CommonDimensionHelper.GetTextSize(text, fontSize);
        }
    }
}
