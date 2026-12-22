using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.Controls.RulerControl;
using ProtoBuf;

namespace SteelsCAM.CadCam
{
    [Serializable]
    [ProtoContract]
    public class CompositeDimensionParameter : IShapeParameter
    {
        [ProtoMember(1)]
        private readonly bool _FillDimensionText = true;

        [ProtoMember(6, AsReference = true)]
        private List<IDrawObject> dimensionObjects = [];

        [ProtoMember(2)]
        public UnitPoint MousePoint { get; set; }

        [ProtoMember(3)]
        public string DimensionText { get; set; }

        [ProtoMember(4)]
        public CommonEnums.DimensionOwnerType DimensionOwnerType { get; set; }

        [ProtoMember(5, AsReference = true)]
        public List<DimensionOwnerDetail> DimensionOwnerDetails { get; set; }

        public override UnitPoint[] Points
        {
            get => GetPoints();
            set
            {
            }
        }

        public List<IDrawObject> DimensionObjects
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

        protected List<DimensionOwnerDetail> CloneDimensionOwnerDetails()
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
            return null;
        }

        protected static List<UnitPoint> GetTargetPoints(IDrawObject targetParentObject, IDrawObject? targetChildObject = null)
        {
            ArgumentNullException.ThrowIfNull(targetParentObject);
            if (targetParentObject.ObjectType == CommonEnums.eShape.CAMShape)
            {
                switch (targetChildObject.ObjectType)
                {
                    case CommonEnums.eShape.Line:
                        {
                            LineParameter? lineParameter = targetChildObject.ShapeParam as LineParameter;
                            List<UnitPoint> list3 = [lineParameter.StartPoint, lineParameter.EndPoint];
                            return list3;
                        }
                    case CommonEnums.eShape.Rectangle:
                    case CommonEnums.eShape.PolyLine:
                    case CommonEnums.eShape.Polygon:
                        if (targetChildObject != null && targetChildObject.ObjectType == CommonEnums.eShape.Line)
                        {
                            LineParameter? lineParameter = targetChildObject.ShapeParam as LineParameter;
                            List<UnitPoint> list2 = [lineParameter.StartPoint, lineParameter.EndPoint];
                            return list2;
                        }
                        return null;
                    case CommonEnums.eShape.Circle:
                    case CommonEnums.eShape.Arc:
                    case CommonEnums.eShape.Arc2:
                    case CommonEnums.eShape.Arc3:
                    case CommonEnums.eShape.Curve:
                        {
                            List<UnitPoint> list = [ShapeHelper.Smethod88(targetChildObject)];
                            return list;
                        }
                    case CommonEnums.eShape.Ellipse or CommonEnums.eShape.Text or CommonEnums.eShape.ClosedShape or
                        CommonEnums.eShape.LeadInLeadOut or CommonEnums.eShape.CAMShape or
                        CommonEnums.eShape.CuttingTool or CommonEnums.eShape.BezierCurve or
                        CommonEnums.eShape.PolyBezierCurve or CommonEnums.eShape.Remnant or
                        CommonEnums.eShape.Dimension or CommonEnums.eShape.Insert or CommonEnums.eShape.Spline or
                        CommonEnums.eShape.MText or CommonEnums.eShape.RectangleUsingHeightWidth or
                        CommonEnums.eShape.RectangleUsingStartPointEndPoint or
                        CommonEnums.eShape.LineUsingInputDialog or CommonEnums.eShape.CircleUsingInputDialog or
                        CommonEnums.eShape.PolygonUsingInputDialog or CommonEnums.eShape.EllipseUsingInputDialog or
                        CommonEnums.eShape.ErrorTool or CommonEnums.eShape.Point or CommonEnums.eShape.Oval or
                        CommonEnums.eShape.RadiusSlot or CommonEnums.eShape.CommonCutGuide or
                        CommonEnums.eShape.CommonCutLeadGuide or CommonEnums.eShape.CommonCutLeadDirectionGuide or
                        CommonEnums.eShape.JoinTool or CommonEnums.eShape.Square or
                        CommonEnums.eShape.EquilateralTriangle or CommonEnums.eShape.Triangle or
                        CommonEnums.eShape.IrregularShape or CommonEnums.eShape.Image or
                        CommonEnums.eShape.TextMark:
                    default:
                        break;
                }
            }
            else
            {
                IDrawObject drawObject = targetChildObject ?? targetParentObject;
                switch (drawObject.ObjectType)
                {
                    case CommonEnums.eShape.Line:
                        {
                            LineParameter? lineParameter2 = drawObject.ShapeParam as LineParameter;
                            List<UnitPoint> list6 = [lineParameter2.StartPoint, lineParameter2.EndPoint];
                            return list6;
                        }
                    case CommonEnums.eShape.Rectangle:
                    case CommonEnums.eShape.PolyLine:
                    case CommonEnums.eShape.Polygon:
                        if (drawObject != null && drawObject.ObjectType == CommonEnums.eShape.Line)
                        {
                            LineParameter? lineParameter2 = drawObject.ShapeParam as LineParameter;
                            List<UnitPoint> list5 = [lineParameter2.StartPoint, lineParameter2.EndPoint];
                            return list5;
                        }
                        return null;
                    case CommonEnums.eShape.Circle:
                    case CommonEnums.eShape.Arc:
                    case CommonEnums.eShape.Arc2:
                    case CommonEnums.eShape.Arc3:
                    case CommonEnums.eShape.Curve:
                        {
                            List<UnitPoint> list4 = [ShapeHelper.Smethod88(drawObject)];
                            return list4;
                        }
                    case CommonEnums.eShape.Ellipse or CommonEnums.eShape.Text or CommonEnums.eShape.ClosedShape or
                        CommonEnums.eShape.LeadInLeadOut or CommonEnums.eShape.CAMShape or
                        CommonEnums.eShape.CuttingTool or CommonEnums.eShape.BezierCurve or
                        CommonEnums.eShape.PolyBezierCurve or CommonEnums.eShape.Remnant or
                        CommonEnums.eShape.Dimension or CommonEnums.eShape.Insert or CommonEnums.eShape.Spline or
                        CommonEnums.eShape.MText or CommonEnums.eShape.RectangleUsingHeightWidth or
                        CommonEnums.eShape.RectangleUsingStartPointEndPoint or
                        CommonEnums.eShape.LineUsingInputDialog or CommonEnums.eShape.CircleUsingInputDialog or
                        CommonEnums.eShape.PolygonUsingInputDialog or CommonEnums.eShape.EllipseUsingInputDialog or
                        CommonEnums.eShape.ErrorTool or CommonEnums.eShape.Point or CommonEnums.eShape.Oval or
                        CommonEnums.eShape.RadiusSlot or CommonEnums.eShape.CommonCutGuide or
                        CommonEnums.eShape.CommonCutLeadGuide or CommonEnums.eShape.CommonCutLeadDirectionGuide or
                        CommonEnums.eShape.JoinTool or CommonEnums.eShape.Square or
                        CommonEnums.eShape.EquilateralTriangle or CommonEnums.eShape.Triangle or
                        CommonEnums.eShape.IrregularShape or CommonEnums.eShape.Image or
                        CommonEnums.eShape.TextMark:
                    default:
                        break;
                }
            }
            return null;
        }

        protected void SetDimensionOwnerType(IDrawObject ownerObject)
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
            return ShapeFactory.CreateShape(CommonEnums.eShape.Text, shapeParam);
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
            if (!ApplicationInfo.IsCad() && Configuration.GetConfiguration().MeasurementUnit == CommonEnums.eMeasurementUnit.INCH)
            {
                double_ = 10.0 * CommonConstants.MMScan;
            }
            return DipHelper.PtToDip(double_);
        }

        private static TextParameter? GetDimensionTextParameter(List<IDrawObject> drawingObjects)
        {
            if (drawingObjects.IsNullOrEmpty())
            {
                return null;
            }
            IDrawObject? drawObject = drawingObjects.FirstOrDefault(x => x.ObjectType is CommonEnums.eShape.Text or CommonEnums.eShape.Insert);
            return drawObject == null
                ? null
                : drawObject.ObjectType == CommonEnums.eShape.Text
                ? drawObject.ShapeParam as TextParameter
                : GetDimensionTextParameter((drawObject.ShapeParam as InsertParameter).InsertObjects);
        }
    }
}
