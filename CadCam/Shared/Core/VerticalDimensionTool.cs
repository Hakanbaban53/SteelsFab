using SteelsCAM.CadCam.Shared.ShapeHelpers;
using System.Diagnostics;
using SteelsCAM.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using netDxf;
using netDxf.Blocks;
using netDxf.Entities;
using ProtoBuf;

namespace SteelsCAM.CadCam.Shared.Core
{
    [Serializable]
    [ProtoContract(SkipConstructor = true)]
    internal class VerticalDimensionTool : CompositeDimensionTool
    {
        public VerticalDimensionParameter VerticalDimensionParameter => (VerticalDimensionParameter)ShapeParam;

        public VerticalDimensionTool(VerticalDimensionParameter verticalDimensionParameter0)
        {
            ShapeParam = verticalDimensionParameter0;
            SetDimensionType(CommonEnums.DimensionType.Vertical);
        }

        public static CompositeDimensionTool GetDimesion(VerticalDimensionParameter verticalDimensionParameter0)
        {
            return new VerticalDimensionTool(verticalDimensionParameter0);
        }

        protected override IDrawObject CloneMembers()
        {
            return new VerticalDimensionTool((VerticalDimensionParameter)VerticalDimensionParameter.CloneParameter());
        }

        public override string GetInfoAsString()
        {
            StringBuilder stringBuilder = new();
            _ = stringBuilder.Append(System.Globalization.CultureInfo.CurrentCulture, $"{DimensionType}: ");
            if (!VerticalDimensionParameter.DimensionOwnerDetails.IsNullOrEmpty())
            {
                UnitPoint roundToThreePrecisionUnitPoint = PointHelper.GetRoundToThreePrecisionUnitPoint(VerticalDimensionParameter.Step1point);
                UnitPoint roundToThreePrecisionUnitPoint2 = PointHelper.GetRoundToThreePrecisionUnitPoint(VerticalDimensionParameter.Step2point);
                _ = stringBuilder.Append(System.Globalization.CultureInfo.CurrentCulture, $" First Point={roundToThreePrecisionUnitPoint.X} : {roundToThreePrecisionUnitPoint.Y} |");
                _ = stringBuilder.Append(System.Globalization.CultureInfo.CurrentCulture, $" Second Point={roundToThreePrecisionUnitPoint2.X} : {roundToThreePrecisionUnitPoint2.Y} |");
            }
            _ = stringBuilder.Append(System.Globalization.CultureInfo.CurrentCulture, $" Dimension Value= {VerticalDimensionParameter.DimensionText}");
            return stringBuilder.ToString();
        }

        public override void UpdateDimensionTool(UnitPoint mousePoint)
        {
            VerticalDimensionParameter?.UpdateDimensionParameter(mousePoint);
        }

        public override void MoveDimension(UnitPoint offSet, bool moveForcefully = false)
        {
            VerticalDimensionParameter?.MoveDimensionParameter(offSet, moveForcefully);
        }

        public override void MoveDimension(UnitPoint offSet, List<DimensionOwnerDetail> participatedOwnerDetails)
        {
            VerticalDimensionParameter?.MoveDimensionParameter(offSet, participatedOwnerDetails);
        }

        public override void RotateDimension(double degree, UnitPoint referencePoint)
        {
            VerticalDimensionParameter?.RotateDimensionParameter(degree, referencePoint);
        }

        public override void RotateDimension(double degree, UnitPoint referencePoint, List<DimensionOwnerDetail> participatedOwnerDetails)
        {
            VerticalDimensionParameter?.RotateDimensionParameter(degree, referencePoint, participatedOwnerDetails);
        }

        public override void ScaleDimension(double xFactor, double yFactor)
        {
        }

        public override EntityObject? GetNetDxfDimension(string blockName)
        {
            Block? dimensionBlock = GetDimensionBlock(blockName);
            if (dimensionBlock == null)
            {
                return null;
            }
            if (DimensionParameter.DimensionOwnerDetails.IsNullOrEmpty())
            {
                return null;
            }
            VerticalDimensionParameter? verticalDimensionParameter = DimensionParameter as VerticalDimensionParameter;
            UnitPoint empty;
            UnitPoint empty2;
            UnitPoint empty3;
            if (DimensionParameter.DimensionOwnerType is not CommonEnums.DimensionOwnerType.NoOwner and not CommonEnums.DimensionOwnerType.SingleOwner)
            {
                DimensionOwnerDetail? dimensionOwnerDetail = DimensionParameter.DimensionOwnerDetails.FirstOrDefault();
                if (dimensionOwnerDetail != null && !dimensionOwnerDetail.Points.IsNullOrEmpty())
                {
                    DimensionOwnerDetail? dimensionOwnerDetail2 = DimensionParameter.DimensionOwnerDetails.LastOrDefault();
                    if (dimensionOwnerDetail2 != null && !dimensionOwnerDetail2.Points.IsNullOrEmpty())
                    {
                        empty = dimensionOwnerDetail.Points.First();
                        empty2 = dimensionOwnerDetail2.Points.First();
                        empty3 = DimensionParameter.MousePoint;
                        LinearDimension linearDimension = new()
                        {
                            FirstReferencePoint = new Vector2(empty.XWhole, empty.YWhole),
                            SecondReferencePoint = new Vector2(empty2.XWhole, empty2.YWhole)
                        };
                        linearDimension.SetDxfDefinitionPoint(new Vector3(empty3.XWhole, empty3.YWhole, 0.0));
                        linearDimension.Rotation = 90.0;
                        linearDimension.Block = dimensionBlock;
                        linearDimension.SetDxfStep(1, new Vector3((verticalDimensionParameter ?? throw new UnreachableException("verticalDimensionParameter has no value.")).Step1point.XWhole, verticalDimensionParameter.Step1point.YWhole, 0.0));
                        linearDimension.SetDxfStep(2, new Vector3(verticalDimensionParameter.Step2point.XWhole, verticalDimensionParameter.Step2point.YWhole, 0.0));
                        linearDimension.SetDxfStep(3, new Vector3(verticalDimensionParameter.Step3point.XWhole, verticalDimensionParameter.Step3point.YWhole, 0.0));
                        return linearDimension;
                    }
                    return null;
                }
                return null;
            }
            DimensionOwnerDetail? dimensionOwnerDetail3 = DimensionParameter.DimensionOwnerDetails.FirstOrDefault();
            if (dimensionOwnerDetail3 != null && !dimensionOwnerDetail3.Points.IsNullOrEmpty())
            {
                empty = dimensionOwnerDetail3.Points.First();
                empty2 = dimensionOwnerDetail3.Points.Last();
                empty3 = DimensionParameter.MousePoint;
                LinearDimension linearDimension2 = new()
                {
                    FirstReferencePoint = new Vector2(empty.XWhole, empty.YWhole),
                    SecondReferencePoint = new Vector2(empty2.XWhole, empty2.YWhole)
                };
                linearDimension2.SetDxfDefinitionPoint(new Vector3(empty3.XWhole, empty3.YWhole, 0.0));
                linearDimension2.Rotation = 90.0;
                linearDimension2.Block = dimensionBlock;
                linearDimension2.SetDxfStep(1, new Vector3((verticalDimensionParameter ?? throw new UnreachableException("verticalDimensionParameter has no value.")).Step1point.XWhole, verticalDimensionParameter.Step1point.YWhole, 0.0));
                linearDimension2.SetDxfStep(2, new Vector3(verticalDimensionParameter.Step2point.XWhole, verticalDimensionParameter.Step2point.YWhole, 0.0));
                linearDimension2.SetDxfStep(3, new Vector3(verticalDimensionParameter.Step3point.XWhole, verticalDimensionParameter.Step3point.YWhole, 0.0));
                return linearDimension2;
            }
            return null;
        }

        public override void UpdateDimensionPropertiesForOpenedDXF(List<IDrawObject> objectList)
        {
            try
            {
                IDrawObject? drawingObjectToMeasure = ShapeHelper.GetDrawingObjectToMeasure(VerticalDimensionParameter.Step1point, objectList);
                IDrawObject? drawingObjectToMeasure2 = ShapeHelper.GetDrawingObjectToMeasure(VerticalDimensionParameter.Step2point, objectList);
                VerticalDimensionParameter.UpdatedParameterForImportedDimension(drawingObjectToMeasure, drawingObjectToMeasure2);
            }
            catch (Exception exception_) when (ErrorPolicy.IsRecoverable(exception_))
            {
                ExceptionHelper.LogError(exception_);
            }
        }
    }
}
