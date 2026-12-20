using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SteelsCAM.CadCam.ShapeHelpers;
using netDxf;
using netDxf.Blocks;
using netDxf.Entities;
using ProtoBuf;

namespace SteelsCAM.CadCam
{
    [Serializable]
    [ProtoContract(SkipConstructor = true)]
    public class HorizontalDimensionTool : CompositeDimensionTool
    {
        public HorizontalDimensionParameter HorizontalDimensionParameter => (HorizontalDimensionParameter)ShapeParam;

        public HorizontalDimensionTool(HorizontalDimensionParameter horizontalDimensionParameter_0)
        {
            ShapeParam = horizontalDimensionParameter_0;
            SetDimensionType(CommonEnums.DimensionType.Horizontal);
        }

        public static CompositeDimensionTool GetDimesion(HorizontalDimensionParameter horizontalDimensionParameter_0)
        {
            return new HorizontalDimensionTool(horizontalDimensionParameter_0);
        }

        protected override IDrawObject CloneMembers()
        {
            return new HorizontalDimensionTool(HorizontalDimensionParameter.CloneParameter() as HorizontalDimensionParameter);
        }

        public override string GetInfoAsString()
        {
            StringBuilder stringBuilder = new();
            stringBuilder.Append($"{DimensionType}: ");
            if (!HorizontalDimensionParameter.DimensionOwnerDetails.IsNullOrEmpty())
            {
                UnitPoint roundToThreePrecisionUnitPoint = PointHelper.GetRoundToThreePrecisionUnitPoint(HorizontalDimensionParameter.Step1point);
                UnitPoint roundToThreePrecisionUnitPoint2 = PointHelper.GetRoundToThreePrecisionUnitPoint(HorizontalDimensionParameter.Step2point);
                stringBuilder.Append($" First Point={roundToThreePrecisionUnitPoint.X} : {roundToThreePrecisionUnitPoint.Y} |");
                stringBuilder.Append($" Second Point={roundToThreePrecisionUnitPoint2.X} : {roundToThreePrecisionUnitPoint2.Y} |");
            }
            stringBuilder.Append($" Dimension Value= {HorizontalDimensionParameter.DimensionText}");
            return stringBuilder.ToString();
        }

        public override void UpdateDimensionTool(UnitPoint mousePoint)
        {
            if (HorizontalDimensionParameter != null)
            {
                HorizontalDimensionParameter.UpdateDimensionParameter(mousePoint);
            }
        }

        public override void MoveDimension(UnitPoint offSet, bool moveForcefully = false)
        {
            if (HorizontalDimensionParameter != null)
            {
                HorizontalDimensionParameter.MoveDimensionParameter(offSet, moveForcefully);
            }
        }

        public override void MoveDimension(UnitPoint offSet, List<DimensionOwnerDetail> participatedOwnerDetails)
        {
            if (HorizontalDimensionParameter != null)
            {
                HorizontalDimensionParameter.MoveDimensionParameter(offSet, participatedOwnerDetails);
            }
        }

        public override void RotateDimension(double degree, UnitPoint referencePoint)
        {
            if (HorizontalDimensionParameter != null)
            {
                HorizontalDimensionParameter.RotateDimensionParameter(degree, referencePoint);
            }
        }

        public override void RotateDimension(double degree, UnitPoint referencePoint, List<DimensionOwnerDetail> participatedOwnerDetails)
        {
            if (HorizontalDimensionParameter != null)
            {
                HorizontalDimensionParameter.RotateDimensionParameter(degree, referencePoint, participatedOwnerDetails);
            }
        }

        public override void ScaleDimension(double xFactor, double yFactor)
        {
        }

        public override EntityObject GetNetDxfDimension(string blockName)
        {
            Block dimensionBlock = GetDimensionBlock(blockName);
            if (dimensionBlock == null)
            {
                return null;
            }
            if (DimensionParameter.DimensionOwnerDetails.IsNullOrEmpty())
            {
                return null;
            }
            HorizontalDimensionParameter horizontalDimensionParameter = DimensionParameter as HorizontalDimensionParameter;
            UnitPoint empty;
            UnitPoint empty2;
            UnitPoint empty3;
            if (DimensionParameter.DimensionOwnerType != CommonEnums.DimensionOwnerType.NoOwner && DimensionParameter.DimensionOwnerType != CommonEnums.DimensionOwnerType.SingleOwner)
            {
                DimensionOwnerDetail dimensionOwnerDetail = DimensionParameter.DimensionOwnerDetails.FirstOrDefault();
                if (dimensionOwnerDetail != null && !dimensionOwnerDetail.Points.IsNullOrEmpty())
                {
                    DimensionOwnerDetail dimensionOwnerDetail2 = DimensionParameter.DimensionOwnerDetails.LastOrDefault();
                    if (dimensionOwnerDetail2 != null && !dimensionOwnerDetail2.Points.IsNullOrEmpty())
                    {
                        empty = dimensionOwnerDetail.Points.First();
                        empty2 = dimensionOwnerDetail2.Points.First();
                        empty3 = DimensionParameter.MousePoint;
                        LinearDimension linearDimension = new();
                        linearDimension.FirstReferencePoint = new Vector2(empty.XWhole, empty.YWhole);
                        linearDimension.SecondReferencePoint = new Vector2(empty2.XWhole, empty2.YWhole);
                        linearDimension.SetDxfDefinitionPoint(new Vector3(empty3.XWhole, empty3.YWhole, 0.0));
                        linearDimension.Rotation = 0.0;
                        linearDimension.Block = dimensionBlock;
                        linearDimension.SetDxfStep(1, new Vector3(horizontalDimensionParameter.Step1point.XWhole, horizontalDimensionParameter.Step1point.YWhole, 0.0));
                        linearDimension.SetDxfStep(2, new Vector3(horizontalDimensionParameter.Step2point.XWhole, horizontalDimensionParameter.Step2point.YWhole, 0.0));
                        linearDimension.SetDxfStep(3, new Vector3(horizontalDimensionParameter.Step3point.XWhole, horizontalDimensionParameter.Step3point.YWhole, 0.0));
                        return linearDimension;
                    }
                    return null;
                }
                return null;
            }
            DimensionOwnerDetail dimensionOwnerDetail3 = DimensionParameter.DimensionOwnerDetails.FirstOrDefault();
            if (dimensionOwnerDetail3 != null && !dimensionOwnerDetail3.Points.IsNullOrEmpty())
            {
                empty = dimensionOwnerDetail3.Points.First();
                empty2 = dimensionOwnerDetail3.Points.Last();
                empty3 = DimensionParameter.MousePoint;
                LinearDimension linearDimension2 = new();
                linearDimension2.FirstReferencePoint = new Vector2(empty.XWhole, empty.YWhole);
                linearDimension2.SecondReferencePoint = new Vector2(empty2.XWhole, empty2.YWhole);
                linearDimension2.SetDxfDefinitionPoint(new Vector3(empty3.XWhole, empty3.YWhole, 0.0));
                linearDimension2.Rotation = 0.0;
                linearDimension2.Block = dimensionBlock;
                linearDimension2.SetDxfStep(1, new Vector3(horizontalDimensionParameter.Step1point.XWhole, horizontalDimensionParameter.Step1point.YWhole, 0.0));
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
                IDrawObject drawingObjectToMeasure = ShapeHelper.GetDrawingObjectToMeasure(HorizontalDimensionParameter.Step1point, objectList);
                IDrawObject drawingObjectToMeasure2 = ShapeHelper.GetDrawingObjectToMeasure(HorizontalDimensionParameter.Step2point, objectList);
                HorizontalDimensionParameter.UpdatedParameterForImportedDimension(drawingObjectToMeasure, drawingObjectToMeasure2);
            }
            catch (Exception exception_)
            {
                ExceptionHelper.LogError(exception_);
            }
        }
    }
}
