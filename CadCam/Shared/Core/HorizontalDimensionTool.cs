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
    internal class HorizontalDimensionTool : CompositeDimensionTool
    {
        public HorizontalDimensionParameter HorizontalDimensionParameter => (HorizontalDimensionParameter)ShapeParam;

        public HorizontalDimensionTool(HorizontalDimensionParameter horizontalDimensionParameter0)
        {
            ShapeParam = horizontalDimensionParameter0;
            SetDimensionType(CommonEnums.DimensionType.Horizontal);
        }

        public static CompositeDimensionTool GetDimesion(HorizontalDimensionParameter horizontalDimensionParameter0)
        {
            return new HorizontalDimensionTool(horizontalDimensionParameter0);
        }

        protected override IDrawObject CloneMembers()
        {
            return new HorizontalDimensionTool((HorizontalDimensionParameter)HorizontalDimensionParameter.CloneParameter());
        }

        public override string GetInfoAsString()
        {
            StringBuilder stringBuilder = new();
            _ = stringBuilder.Append(System.Globalization.CultureInfo.CurrentCulture, $"{DimensionType}: ");
            if (!HorizontalDimensionParameter.DimensionOwnerDetails.IsNullOrEmpty())
            {
                UnitPoint roundToThreePrecisionUnitPoint = PointHelper.GetRoundToThreePrecisionUnitPoint(HorizontalDimensionParameter.Step1point);
                UnitPoint roundToThreePrecisionUnitPoint2 = PointHelper.GetRoundToThreePrecisionUnitPoint(HorizontalDimensionParameter.Step2point);
                _ = stringBuilder.Append(System.Globalization.CultureInfo.CurrentCulture, $" First Point={roundToThreePrecisionUnitPoint.X} : {roundToThreePrecisionUnitPoint.Y} |");
                _ = stringBuilder.Append(System.Globalization.CultureInfo.CurrentCulture, $" Second Point={roundToThreePrecisionUnitPoint2.X} : {roundToThreePrecisionUnitPoint2.Y} |");
            }
            _ = stringBuilder.Append(System.Globalization.CultureInfo.CurrentCulture, $" Dimension Value= {HorizontalDimensionParameter.DimensionText}");
            return stringBuilder.ToString();
        }

        public override void UpdateDimensionTool(UnitPoint mousePoint)
        {
            HorizontalDimensionParameter?.UpdateDimensionParameter(mousePoint);
        }

        public override void MoveDimension(UnitPoint offSet, bool moveForcefully = false)
        {
            HorizontalDimensionParameter?.MoveDimensionParameter(offSet, moveForcefully);
        }

        public override void MoveDimension(UnitPoint offSet, List<DimensionOwnerDetail> participatedOwnerDetails)
        {
            HorizontalDimensionParameter?.MoveDimensionParameter(offSet, participatedOwnerDetails);
        }

        public override void RotateDimension(double degree, UnitPoint referencePoint)
        {
            HorizontalDimensionParameter?.RotateDimensionParameter(degree, referencePoint);
        }

        public override void RotateDimension(double degree, UnitPoint referencePoint, List<DimensionOwnerDetail> participatedOwnerDetails)
        {
            HorizontalDimensionParameter?.RotateDimensionParameter(degree, referencePoint, participatedOwnerDetails);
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
            HorizontalDimensionParameter? horizontalDimensionParameter = DimensionParameter as HorizontalDimensionParameter;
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
                        linearDimension.Rotation = 0.0;
                        linearDimension.Block = dimensionBlock;
                        linearDimension.SetDxfStep(1, new Vector3((horizontalDimensionParameter ?? throw new UnreachableException("horizontalDimensionParameter has no value.")).Step1point.XWhole, horizontalDimensionParameter.Step1point.YWhole, 0.0));
                        linearDimension.SetDxfStep(2, new Vector3(horizontalDimensionParameter.Step2point.XWhole, horizontalDimensionParameter.Step2point.YWhole, 0.0));
                        linearDimension.SetDxfStep(3, new Vector3(horizontalDimensionParameter.Step3point.XWhole, horizontalDimensionParameter.Step3point.YWhole, 0.0));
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
                linearDimension2.Rotation = 0.0;
                linearDimension2.Block = dimensionBlock;
                linearDimension2.SetDxfStep(1, new Vector3((horizontalDimensionParameter ?? throw new UnreachableException("horizontalDimensionParameter has no value.")).Step1point.XWhole, horizontalDimensionParameter.Step1point.YWhole, 0.0));
                linearDimension2.SetDxfStep(2, new Vector3(horizontalDimensionParameter.Step2point.XWhole, horizontalDimensionParameter.Step2point.YWhole, 0.0));
                linearDimension2.SetDxfStep(3, new Vector3(horizontalDimensionParameter.Step3point.XWhole, horizontalDimensionParameter.Step3point.YWhole, 0.0));
                return linearDimension2;
            }
            return null;
        }

        public override void UpdateDimensionPropertiesForOpenedDXF(List<IDrawObject> objectList)
        {
            try
            {
                IDrawObject? drawingObjectToMeasure = ShapeHelper.GetDrawingObjectToMeasure(HorizontalDimensionParameter.Step1point, objectList);
                IDrawObject? drawingObjectToMeasure2 = ShapeHelper.GetDrawingObjectToMeasure(HorizontalDimensionParameter.Step2point, objectList);
                HorizontalDimensionParameter.UpdatedParameterForImportedDimension(drawingObjectToMeasure, drawingObjectToMeasure2);
            }
            catch (Exception exception_) when (ErrorPolicy.IsRecoverable(exception_))
            {
                ExceptionHelper.LogError(exception_);
            }
        }
    }
}
