using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Diagnostics;
using SteelsFab.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using netDxf;
using netDxf.Blocks;
using netDxf.Entities;
using ProtoBuf;

namespace SteelsFab.CadCam.Shared.Core
{
    [ProtoContract(SkipConstructor = true)]
    internal class HorizontalDimensionTool : CompositeDimensionTool
    {
        public HorizontalDimensionParameter HorizontalDimensionParameter => (HorizontalDimensionParameter)ShapeParam;

        public HorizontalDimensionTool(HorizontalDimensionParameter horizontalDimensionParameter)
        {
            ShapeParam = horizontalDimensionParameter;
            SetDimensionType(CommonEnums.DimensionType.Horizontal);
        }

        public static CompositeDimensionTool GetDimesion(HorizontalDimensionParameter horizontalDimensionParameter)
        {
            return new HorizontalDimensionTool(horizontalDimensionParameter);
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
                UnitPoint otherRoundToThreePrecisionUnitPoint = PointHelper.GetRoundToThreePrecisionUnitPoint(HorizontalDimensionParameter.Step2point);
                _ = stringBuilder.Append(System.Globalization.CultureInfo.CurrentCulture, $" First Point={roundToThreePrecisionUnitPoint.X} : {roundToThreePrecisionUnitPoint.Y} |");
                _ = stringBuilder.Append(System.Globalization.CultureInfo.CurrentCulture, $" Second Point={otherRoundToThreePrecisionUnitPoint.X} : {otherRoundToThreePrecisionUnitPoint.Y} |");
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
            UnitPoint otherEmpty;
            UnitPoint secondEmpty;
            if (DimensionParameter.DimensionOwnerType is not CommonEnums.DimensionOwnerType.NoOwner and not CommonEnums.DimensionOwnerType.SingleOwner)
            {
                DimensionOwnerDetail? dimensionOwnerDetail = DimensionParameter.DimensionOwnerDetails.FirstOrDefault();
                if (dimensionOwnerDetail != null && !dimensionOwnerDetail.Points.IsNullOrEmpty())
                {
                    DimensionOwnerDetail? otherDimensionOwnerDetail = DimensionParameter.DimensionOwnerDetails.LastOrDefault();
                    if (otherDimensionOwnerDetail != null && !otherDimensionOwnerDetail.Points.IsNullOrEmpty())
                    {
                        empty = dimensionOwnerDetail.Points.First();
                        otherEmpty = otherDimensionOwnerDetail.Points.First();
                        secondEmpty = DimensionParameter.MousePoint;
                        LinearDimension linearDimension = new()
                        {
                            FirstReferencePoint = new Vector2(empty.XWhole, empty.YWhole),
                            SecondReferencePoint = new Vector2(otherEmpty.XWhole, otherEmpty.YWhole)
                        };
                        linearDimension.SetDxfDefinitionPoint(new Vector3(secondEmpty.XWhole, secondEmpty.YWhole, 0.0));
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
            DimensionOwnerDetail? secondDimensionOwnerDetail = DimensionParameter.DimensionOwnerDetails.FirstOrDefault();
            if (secondDimensionOwnerDetail != null && !secondDimensionOwnerDetail.Points.IsNullOrEmpty())
            {
                empty = secondDimensionOwnerDetail.Points.First();
                otherEmpty = secondDimensionOwnerDetail.Points.Last();
                secondEmpty = DimensionParameter.MousePoint;
                LinearDimension otherLinearDimension = new()
                {
                    FirstReferencePoint = new Vector2(empty.XWhole, empty.YWhole),
                    SecondReferencePoint = new Vector2(otherEmpty.XWhole, otherEmpty.YWhole)
                };
                otherLinearDimension.SetDxfDefinitionPoint(new Vector3(secondEmpty.XWhole, secondEmpty.YWhole, 0.0));
                otherLinearDimension.Rotation = 0.0;
                otherLinearDimension.Block = dimensionBlock;
                otherLinearDimension.SetDxfStep(1, new Vector3((horizontalDimensionParameter ?? throw new UnreachableException("horizontalDimensionParameter has no value.")).Step1point.XWhole, horizontalDimensionParameter.Step1point.YWhole, 0.0));
                otherLinearDimension.SetDxfStep(2, new Vector3(horizontalDimensionParameter.Step2point.XWhole, horizontalDimensionParameter.Step2point.YWhole, 0.0));
                otherLinearDimension.SetDxfStep(3, new Vector3(horizontalDimensionParameter.Step3point.XWhole, horizontalDimensionParameter.Step3point.YWhole, 0.0));
                return otherLinearDimension;
            }
            return null;
        }

        public override void UpdateDimensionPropertiesForOpenedDXF(List<IDrawObject> objectList)
        {
            try
            {
                IDrawObject? drawingObjectToMeasure = ShapeHelper.GetDrawingObjectToMeasure(HorizontalDimensionParameter.Step1point, objectList);
                IDrawObject? otherDrawingObjectToMeasure = ShapeHelper.GetDrawingObjectToMeasure(HorizontalDimensionParameter.Step2point, objectList);
                HorizontalDimensionParameter.UpdatedParameterForImportedDimension(drawingObjectToMeasure, otherDrawingObjectToMeasure);
            }
            catch (Exception exception) when (ErrorPolicy.IsRecoverable(exception))
            {
                ExceptionHelper.LogError(exception);
            }
        }
    }
}
