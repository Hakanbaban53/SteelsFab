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
    internal class AlignDimensionTool : CompositeDimensionTool
    {
        public AlignDimensionParameter AlignDimensionParameter => (AlignDimensionParameter)ShapeParam;

        public AlignDimensionTool(AlignDimensionParameter alignDimensionParameter0)
        {
            ShapeParam = alignDimensionParameter0;
            SetDimensionType(CommonEnums.DimensionType.Align);
        }

        public static CompositeDimensionTool GetDimesion(AlignDimensionParameter alignDimensionParameter0)
        {
            return new AlignDimensionTool(alignDimensionParameter0);
        }

        protected override IDrawObject CloneMembers()
        {
            return new AlignDimensionTool((AlignDimensionParameter)AlignDimensionParameter.CloneParameter());
        }

        public override string GetInfoAsString()
        {
            StringBuilder stringBuilder = new();
            _ = stringBuilder.Append(System.Globalization.CultureInfo.CurrentCulture, $"{DimensionType}: ");
            if (!AlignDimensionParameter.DimensionOwnerDetails.IsNullOrEmpty())
            {
                DimensionOwnerDetail dimensionOwnerDetail = AlignDimensionParameter.DimensionOwnerDetails.First();
                _ = dimensionOwnerDetail.Points.IsNullOrEmpty();
                UnitPoint roundToThreePrecisionUnitPoint = PointHelper.GetRoundToThreePrecisionUnitPoint(AlignDimensionParameter.Step1point);
                UnitPoint roundToThreePrecisionUnitPoint2 = PointHelper.GetRoundToThreePrecisionUnitPoint(AlignDimensionParameter.Step2point);
                _ = stringBuilder.Append(System.Globalization.CultureInfo.CurrentCulture, $" First Point={roundToThreePrecisionUnitPoint.X} : {roundToThreePrecisionUnitPoint.Y} |");
                _ = stringBuilder.Append(System.Globalization.CultureInfo.CurrentCulture, $" Second Point={roundToThreePrecisionUnitPoint2.X} : {roundToThreePrecisionUnitPoint2.Y} |");
            }
            _ = stringBuilder.Append(System.Globalization.CultureInfo.CurrentCulture, $" Dimension Value= {AlignDimensionParameter.DimensionText}");
            return stringBuilder.ToString();
        }

        public override void UpdateDimensionTool(UnitPoint mousePoint)
        {
            AlignDimensionParameter?.UpdateDimensionParameter(mousePoint);
        }

        public override void MoveDimension(UnitPoint offSet, bool moveForcefully = false)
        {
            AlignDimensionParameter?.MoveDimensionParameter(offSet, moveForcefully);
        }

        public override void MoveDimension(UnitPoint offSet, List<DimensionOwnerDetail> participatedOwnerDetails)
        {
            AlignDimensionParameter?.MoveDimensionParameter(offSet, participatedOwnerDetails);
        }

        public override void RotateDimension(double degree, UnitPoint referencePoint)
        {
            AlignDimensionParameter?.RotateDimensionParameter(degree, referencePoint);
        }

        public override void RotateDimension(double degree, UnitPoint referencePoint, List<DimensionOwnerDetail> participatedOwnerDetails)
        {
            AlignDimensionParameter?.RotateDimensionParameter(degree, referencePoint, participatedOwnerDetails);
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
            AlignDimensionParameter? alignDimensionParameter = DimensionParameter as AlignDimensionParameter;
            UnitPoint unitPoint = UnitPoint.Empty;
            UnitPoint unitPoint2 = UnitPoint.Empty;
            UnitPoint unitPoint3 = UnitPoint.Empty;
            if (DimensionParameter.DimensionOwnerType == CommonEnums.DimensionOwnerType.NoOwner)
            {
                if (DimensionParameter.DimensionOwnerDetails.Count == 1)
                {
                    DimensionOwnerDetail? dimensionOwnerDetail = DimensionParameter.DimensionOwnerDetails.FirstOrDefault();
                    if (dimensionOwnerDetail == null || dimensionOwnerDetail.Points.IsNullOrEmpty())
                    {
                        return null;
                    }
                    unitPoint = dimensionOwnerDetail.Points.First();
                    unitPoint2 = dimensionOwnerDetail.Points.Last();
                    unitPoint3 = DimensionParameter.MousePoint;
                }
                else if (DimensionParameter.DimensionOwnerDetails.Count == 2)
                {
                    DimensionOwnerDetail? dimensionOwnerDetail2 = DimensionParameter.DimensionOwnerDetails.FirstOrDefault();
                    if (dimensionOwnerDetail2 == null || dimensionOwnerDetail2.Points.IsNullOrEmpty())
                    {
                        return null;
                    }
                    DimensionOwnerDetail? dimensionOwnerDetail3 = DimensionParameter.DimensionOwnerDetails.LastOrDefault();
                    if (dimensionOwnerDetail3 == null || dimensionOwnerDetail3.Points.IsNullOrEmpty())
                    {
                        return null;
                    }
                    unitPoint = dimensionOwnerDetail2.Points.First();
                    unitPoint2 = dimensionOwnerDetail3.Points.First();
                    unitPoint3 = DimensionParameter.MousePoint;
                }
                if (!unitPoint.IsEmpty && !unitPoint2.IsEmpty && !unitPoint3.IsEmpty)
                {
                    AlignedDimension alignedDimension = new()
                    {
                        FirstReferencePoint = new Vector2(unitPoint.XWhole, unitPoint.YWhole),
                        SecondReferencePoint = new Vector2(unitPoint2.XWhole, unitPoint2.YWhole)
                    };
                    alignedDimension.SetDxfDefinitionPoint(new Vector3(unitPoint3.XWhole, unitPoint3.YWhole, 0.0));
                    alignedDimension.Block = dimensionBlock;
                    alignedDimension.SetDxfStep(1, new Vector3((alignDimensionParameter ?? throw new UnreachableException("alignDimensionParameter has no value.")).Step1point.XWhole, alignDimensionParameter.Step1point.YWhole, 0.0));
                    alignedDimension.SetDxfStep(2, new Vector3(alignDimensionParameter.Step2point.XWhole, alignDimensionParameter.Step2point.YWhole, 0.0));
                    alignedDimension.SetDxfStep(3, new Vector3(alignDimensionParameter.Step3point.XWhole, alignDimensionParameter.Step3point.YWhole, 0.0));
                    return alignedDimension;
                }
                return null;
            }
            if (DimensionParameter.DimensionOwnerType == CommonEnums.DimensionOwnerType.SingleOwner)
            {
                if (DimensionParameter.DimensionOwnerDetails.Count == 1)
                {
                    DimensionOwnerDetail? dimensionOwnerDetail4 = DimensionParameter.DimensionOwnerDetails.FirstOrDefault();
                    if (dimensionOwnerDetail4 == null || dimensionOwnerDetail4.Points.IsNullOrEmpty())
                    {
                        return null;
                    }
                    unitPoint = dimensionOwnerDetail4.Points.First();
                    unitPoint2 = dimensionOwnerDetail4.Points.Last();
                }
                else if (DimensionParameter.DimensionOwnerDetails.Count == 2)
                {
                    DimensionOwnerDetail? dimensionOwnerDetail5 = DimensionParameter.DimensionOwnerDetails.FirstOrDefault();
                    if (dimensionOwnerDetail5 == null || dimensionOwnerDetail5.Points.IsNullOrEmpty())
                    {
                        return null;
                    }
                    DimensionOwnerDetail? dimensionOwnerDetail6 = DimensionParameter.DimensionOwnerDetails.LastOrDefault();
                    if (dimensionOwnerDetail6 == null || dimensionOwnerDetail6.Points.IsNullOrEmpty())
                    {
                        return null;
                    }
                    unitPoint = dimensionOwnerDetail5.Points.First();
                    unitPoint2 = dimensionOwnerDetail6.Points.First();
                }
                unitPoint3 = DimensionParameter.MousePoint;
                AlignedDimension alignedDimension2 = new()
                {
                    FirstReferencePoint = new Vector2(unitPoint.XWhole, unitPoint.YWhole),
                    SecondReferencePoint = new Vector2(unitPoint2.XWhole, unitPoint2.YWhole)
                };
                alignedDimension2.SetDxfDefinitionPoint(new Vector3(unitPoint3.XWhole, unitPoint3.YWhole, 0.0));
                alignedDimension2.Block = dimensionBlock;
                alignedDimension2.SetDxfStep(1, new Vector3((alignDimensionParameter ?? throw new UnreachableException("alignDimensionParameter has no value.")).Step1point.XWhole, alignDimensionParameter.Step1point.YWhole, 0.0));
                alignedDimension2.SetDxfStep(2, new Vector3(alignDimensionParameter.Step2point.XWhole, alignDimensionParameter.Step2point.YWhole, 0.0));
                alignedDimension2.SetDxfStep(3, new Vector3(alignDimensionParameter.Step3point.XWhole, alignDimensionParameter.Step3point.YWhole, 0.0));
                return alignedDimension2;
            }
            DimensionOwnerDetail? dimensionOwnerDetail7 = DimensionParameter.DimensionOwnerDetails.FirstOrDefault();
            if (dimensionOwnerDetail7 != null && !dimensionOwnerDetail7.Points.IsNullOrEmpty())
            {
                DimensionOwnerDetail? dimensionOwnerDetail8 = DimensionParameter.DimensionOwnerDetails.LastOrDefault();
                if (dimensionOwnerDetail8 != null && !dimensionOwnerDetail8.Points.IsNullOrEmpty())
                {
                    unitPoint = dimensionOwnerDetail7.Points.First();
                    unitPoint2 = dimensionOwnerDetail8.Points.First();
                    unitPoint3 = DimensionParameter.MousePoint;
                    AlignedDimension alignedDimension3 = new()
                    {
                        FirstReferencePoint = new Vector2(unitPoint.XWhole, unitPoint.YWhole),
                        SecondReferencePoint = new Vector2(unitPoint2.XWhole, unitPoint2.YWhole)
                    };
                    alignedDimension3.SetDxfDefinitionPoint(new Vector3(unitPoint3.XWhole, unitPoint3.YWhole, 0.0));
                    alignedDimension3.Block = dimensionBlock;
                    alignedDimension3.SetDxfStep(1, new Vector3((alignDimensionParameter ?? throw new UnreachableException("alignDimensionParameter has no value.")).Step1point.XWhole, alignDimensionParameter.Step1point.YWhole, 0.0));
                    alignedDimension3.SetDxfStep(2, new Vector3(alignDimensionParameter.Step2point.XWhole, alignDimensionParameter.Step2point.YWhole, 0.0));
                    alignedDimension3.SetDxfStep(3, new Vector3(alignDimensionParameter.Step3point.XWhole, alignDimensionParameter.Step3point.YWhole, 0.0));
                    return alignedDimension3;
                }
                return null;
            }
            return null;
        }

        public override void UpdateDimensionPropertiesForOpenedDXF(List<IDrawObject> objectList)
        {
            try
            {
                IDrawObject? drawingObjectToMeasure = ShapeHelper.GetDrawingObjectToMeasure(AlignDimensionParameter.Step1point, objectList);
                IDrawObject? drawingObjectToMeasure2 = ShapeHelper.GetDrawingObjectToMeasure(AlignDimensionParameter.Step2point, objectList);
                AlignDimensionParameter.UpdatedParameterForImportedDimension(drawingObjectToMeasure, drawingObjectToMeasure2);
            }
            catch (Exception exception_) when (ErrorPolicy.IsRecoverable(exception_))
            {
                ExceptionHelper.LogError(exception_);
            }
        }
    }
}
