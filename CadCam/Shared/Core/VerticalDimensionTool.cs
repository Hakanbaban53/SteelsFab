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
    public class VerticalDimensionTool : CompositeDimensionTool
    {
        public VerticalDimensionParameter VerticalDimensionParameter => (VerticalDimensionParameter)ShapeParam;

        public VerticalDimensionTool(VerticalDimensionParameter verticalDimensionParameter_0)
        {
            ShapeParam = verticalDimensionParameter_0;
            SetDimensionType(CommonEnums.DimensionType.Vertical);
        }

        public static CompositeDimensionTool GetDimesion(VerticalDimensionParameter verticalDimensionParameter_0)
        {
            return new VerticalDimensionTool(verticalDimensionParameter_0);
        }

        protected override IDrawObject CloneMembers()
        {
            return new VerticalDimensionTool(VerticalDimensionParameter.CloneParameter() as VerticalDimensionParameter);
        }

        public override string GetInfoAsString()
        {
            StringBuilder stringBuilder = new();
            stringBuilder.Append($"{DimensionType}: ");
            if (!VerticalDimensionParameter.DimensionOwnerDetails.IsNullOrEmpty())
            {
                UnitPoint roundToThreePrecisionUnitPoint = PointHelper.GetRoundToThreePrecisionUnitPoint(VerticalDimensionParameter.Step1point);
                UnitPoint roundToThreePrecisionUnitPoint2 = PointHelper.GetRoundToThreePrecisionUnitPoint(VerticalDimensionParameter.Step2point);
                stringBuilder.Append($" First Point={roundToThreePrecisionUnitPoint.X} : {roundToThreePrecisionUnitPoint.Y} |");
                stringBuilder.Append($" Second Point={roundToThreePrecisionUnitPoint2.X} : {roundToThreePrecisionUnitPoint2.Y} |");
            }
            stringBuilder.Append($" Dimension Value= {VerticalDimensionParameter.DimensionText}");
            return stringBuilder.ToString();
        }

        public override void UpdateDimensionTool(UnitPoint mousePoint)
        {
            if (VerticalDimensionParameter != null)
            {
                VerticalDimensionParameter.UpdateDimensionParameter(mousePoint);
            }
        }

        public override void MoveDimension(UnitPoint offSet, bool moveForcefully = false)
        {
            if (VerticalDimensionParameter != null)
            {
                VerticalDimensionParameter.MoveDimensionParameter(offSet, moveForcefully);
            }
        }

        public override void MoveDimension(UnitPoint offSet, List<DimensionOwnerDetail> participatedOwnerDetails)
        {
            if (VerticalDimensionParameter != null)
            {
                VerticalDimensionParameter.MoveDimensionParameter(offSet, participatedOwnerDetails);
            }
        }

        public override void RotateDimension(double degree, UnitPoint referencePoint)
        {
            if (VerticalDimensionParameter != null)
            {
                VerticalDimensionParameter.RotateDimensionParameter(degree, referencePoint);
            }
        }

        public override void RotateDimension(double degree, UnitPoint referencePoint, List<DimensionOwnerDetail> participatedOwnerDetails)
        {
            if (VerticalDimensionParameter != null)
            {
                VerticalDimensionParameter.RotateDimensionParameter(degree, referencePoint, participatedOwnerDetails);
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
            VerticalDimensionParameter verticalDimensionParameter = DimensionParameter as VerticalDimensionParameter;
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
                        linearDimension.Rotation = 90.0;
                        linearDimension.Block = dimensionBlock;
                        linearDimension.SetDxfStep(1, new Vector3(verticalDimensionParameter.Step1point.XWhole, verticalDimensionParameter.Step1point.YWhole, 0.0));
                        linearDimension.SetDxfStep(2, new Vector3(verticalDimensionParameter.Step2point.XWhole, verticalDimensionParameter.Step2point.YWhole, 0.0));
                        linearDimension.SetDxfStep(3, new Vector3(verticalDimensionParameter.Step3point.XWhole, verticalDimensionParameter.Step3point.YWhole, 0.0));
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
                linearDimension2.Rotation = 90.0;
                linearDimension2.Block = dimensionBlock;
                linearDimension2.SetDxfStep(1, new Vector3(verticalDimensionParameter.Step1point.XWhole, verticalDimensionParameter.Step1point.YWhole, 0.0));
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
                IDrawObject drawingObjectToMeasure = ShapeHelper.GetDrawingObjectToMeasure(VerticalDimensionParameter.Step1point, objectList);
                IDrawObject drawingObjectToMeasure2 = ShapeHelper.GetDrawingObjectToMeasure(VerticalDimensionParameter.Step2point, objectList);
                VerticalDimensionParameter.UpdatedParameterForImportedDimension(drawingObjectToMeasure, drawingObjectToMeasure2);
            }
            catch (Exception exception_)
            {
                ExceptionHelper.LogError(exception_);
            }
        }
    }
}
