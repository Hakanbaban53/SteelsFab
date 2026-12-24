using SteelsCAM.CadCam.Shared.Controls.RulerControl;
using SteelsCAM.CadCam.Shared.ShapeHelpers;
using System.Diagnostics;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using ProtoBuf;

namespace SteelsCAM.CadCam.Shared.Core
{
    [Serializable]
    [ProtoContract]
    internal class CompositeDimensionParameter : IShapeParameter
    {
        [ProtoMember(1)]
        private readonly bool _FillDimensionText = true;

        [ProtoMember(6, AsReference = true)]
        private List<IDrawObject>? dimensionObjects = [];

        [ProtoMember(2)]
        public UnitPoint MousePoint { get; set; }

        [ProtoMember(3)]
        public string? DimensionText { get; set; }

        [ProtoMember(4)]
        public CommonEnums.DimensionOwnerType DimensionOwnerType { get; set; }

        [ProtoMember(5, AsReference = true)]
        public List<DimensionOwnerDetail>? DimensionOwnerDetails { get; set; }

        public override UnitPoint[] Points
        {
            get => GetPoints() ?? throw new UnreachableException("DimensionOwnerDetails has no value.");
            set
            {
            }
        }

        public List<IDrawObject>? DimensionObjects
        {
            get => dimensionObjects;
            set
            {
                dimensionObjects = value;
                SetDirty(isDirty: true);
            }
        }

        protected CompositeDimensionParameter()
        {
            DimensionOwnerType = CommonEnums.DimensionOwnerType.NoOwner;
        }

        public override void ChangeParameterOrder()
        {
        }

        public override void SetPoint(int pointToChange, UnitPoint point)
        {
        }

        public override void AddOffset(UnitPoint offset)
        {
            if (!MousePoint.IsEmpty)
            {
                MousePoint += offset;
            }
            if (!DimensionOwnerDetails.IsNullOrEmpty())
            {
                for (int i = 0; i < DimensionOwnerDetails.Count; i++)
                {
                    DimensionOwnerDetail dimensionOwnerDetail = DimensionOwnerDetails[i];
                    if (dimensionOwnerDetail == null || dimensionOwnerDetail.Points.IsNullOrEmpty())
                    {
                        continue;
                    }
                    for (int j = 0; j < dimensionOwnerDetail.Points.Count; j++)
                    {
                        UnitPoint unitPoint = dimensionOwnerDetail.Points[j];
                        if (unitPoint.Point.IsEmpty)
                        {
                        }
                    }
                }
            }
            if (!DimensionObjects.IsNullOrEmpty())
            {
                for (int k = 0; k < DimensionObjects.Count; k++)
                {
                    DimensionObjects[k].ShapeParam.AddOffset(offset);
                }
            }
        }

        public override IShapeParameter CloneParameter()
        {
            CompositeDimensionParameter clone = new()
            {
                MousePoint = MousePoint,
                DimensionText = DimensionText,
                DimensionOwnerType = DimensionOwnerType,
                DimensionOwnerDetails = CloneDimensionOwnerDetails(),
                DimensionObjects = DimensionObjects?.ConvertAll(drawingObject => drawingObject.Clone())
            };
            CloneExtraPropertiesTo(clone);
            return clone;
        }

        protected List<DimensionOwnerDetail>? CloneDimensionOwnerDetails()
        {
            if (DimensionOwnerDetails.IsNullOrEmpty())
            {
                return null;
            }
            List<DimensionOwnerDetail> clonedDimensionOwnerDetails = [];
            DimensionOwnerDetails.ForEach(x =>
            {
                clonedDimensionOwnerDetails.Add(x.Clone());
            });
            return clonedDimensionOwnerDetails;
        }

        protected virtual List<IDrawObject> GetDimensionObjects()
        {
            return [];
        }

        protected static List<UnitPoint> GetTargetPoints(IDrawObject? targetParentObject, IDrawObject? targetChildObject = null)
        {
            ArgumentNullException.ThrowIfNull(targetParentObject);
            IDrawObject edge = targetChildObject ?? targetParentObject;
            return edge switch
            {
                { ObjectType: CommonEnums.EShape.Line, ShapeParam: LineParameter line } => [line.StartPoint, line.EndPoint],
                { ObjectType: CommonEnums.EShape.Circle or CommonEnums.EShape.Arc or CommonEnums.EShape.Arc2 or CommonEnums.EShape.Arc3 or CommonEnums.EShape.Curve } => [ShapeHelper.Smethod88(edge)],
                _ => []
            };
        }

        protected void SetDimensionOwnerType(IDrawObject? ownerObject)
        {
            if (ownerObject != null && !DimensionOwnerDetails.IsNullOrEmpty())
            {
                int num = Enumerable.Count(DimensionOwnerDetails, x => x.OwnerObject != null && x.OwnerObject != ownerObject);
                if (num == 0)
                {
                    DimensionOwnerType = CommonEnums.DimensionOwnerType.SingleOwner;
                }
                else if (num > 0)
                {
                    DimensionOwnerType = CommonEnums.DimensionOwnerType.MultipleOwner;
                }
            }
        }

        protected virtual string GetDimensionText(params UnitPoint[] targetPoints)
        {
            return string.Empty;
        }

        protected static Avalonia.Size GetDimensionTextBounds(string dimensionText)
        {
            return CommonDimensionHelper.GetTextSize(dimensionText, GetDimensionTextSize());
        }

        protected IDrawObject GetDimensionText(UnitPoint startPoint, string dimensionText)
        {
            TextParameter textParameter = new(startPoint, dimensionText)
            {
                FillText = _FillDimensionText,
                FontSize = GetDimensionTextSize(),
                TextWidth = 0.0
            };
            TextParameter shapeParam = textParameter;
            return ShapeFactory.CreateShape(CommonEnums.EShape.Text, shapeParam);
        }

        protected void SetDimensionTextAndFillMode()
        {
            TextParameter? dimensionTextParameter = GetDimensionTextParameter(DimensionObjects);
            if (dimensionTextParameter != null)
            {
                dimensionTextParameter.FillText = _FillDimensionText;
                DimensionText = dimensionTextParameter.Text;
            }
        }

        protected static void OrderPointsAccordingToYValues(ref UnitPoint targetPoint1, ref UnitPoint targetPoint2)
        {
            if (targetPoint1.YWhole > targetPoint2.YWhole)
            {
                (targetPoint2, targetPoint1) = (targetPoint1, targetPoint2);
            }
        }

        protected static double GetMinBirdgeLineLength()
        {
            return 10.0 * CommonConstants.MMScan;
        }

        protected static double GetDimensionTailLineLength()
        {
            return 5.0 * CommonConstants.MMScan;
        }

        protected static IDrawObject GetArrow(UnitPoint targetPoint, UnitPoint anotherPoint)
        {
            double double_ = 2.5 * CommonConstants.MMScan;
            double num = LineHelper.LineAngle(targetPoint, anotherPoint);
            UnitPoint item = HitUtil.LineEndpoint(targetPoint, ConversionHelper.DegressToRadians(num + 30.0), double_, bool0: false);
            UnitPoint item2 = HitUtil.LineEndpoint(targetPoint, ConversionHelper.DegressToRadians(num - 30.0), double_, bool0: false);
            List<UnitPoint> list = [item, targetPoint, item2, item];
            PolyLineTool polyLine = PolyLineTool.GetPolyLine(new PolyLineParameter(list));
            return CloseShapeTool.CreateCloseShapeFromDrawObject(polyLine);
        }

        public virtual void UpdateDimensionParameter(UnitPoint mousePoint)
        {
        }

        public virtual void MoveDimensionParameter(UnitPoint offset, bool moveForcefully)
        {
        }

        public virtual void MoveDimensionParameter(UnitPoint offset, List<DimensionOwnerDetail> participatedOwnerDetails)
        {
        }

        public virtual void RotateDimensionParameter(double degree, UnitPoint referencePoint)
        {
        }

        public virtual void RotateDimensionParameter(double degree, UnitPoint referencePoint, List<DimensionOwnerDetail> participatedOwnerDetails)
        {
        }

        public virtual void ScaleDimensionParameter(double xFactor, double yFactor)
        {
        }

        protected static bool IsNullOrEmpty([NotNullWhen(false)] DimensionOwnerDetail? dimensionOwnerDetail)
        {
            return dimensionOwnerDetail?.Points.IsNullOrEmpty() ?? true;
        }

        private UnitPoint[]? GetPoints()
        {
            if (DimensionOwnerDetails.IsNullOrEmpty())
            {
                return null;
            }
            List<UnitPoint> points = [];
            DimensionOwnerDetails.ForEach(x =>
            {
                if (!x.Points.IsNullOrEmpty())
                {
                    points.AddRange(x.Points);
                }
            });
            return [.. points];
        }

        private static double GetDimensionTextSize()
        {
            double double_ = 10.0 * CommonConstants.MMScan;
            if (!ApplicationInfo.IsCad() && Configuration.GetConfiguration().MeasurementUnit == CommonEnums.EMeasurementUnit.INCH)
            {
                double_ = 10.0 * CommonConstants.MMScan;
            }
            return DipHelper.PtToDip(double_);
        }

        private static TextParameter? GetDimensionTextParameter(List<IDrawObject>? drawingObjects)
        {
            if (drawingObjects.IsNullOrEmpty())
            {
                return null;
            }
            IDrawObject? drawObject = drawingObjects.FirstOrDefault(x => x.ObjectType is CommonEnums.EShape.Text or CommonEnums.EShape.Insert);
            return drawObject == null
                ? null
                : drawObject.ObjectType == CommonEnums.EShape.Text
                ? drawObject.ShapeParam as TextParameter
                : GetDimensionTextParameter(((InsertParameter)drawObject.ShapeParam).InsertObjects);
        }
    }
}
