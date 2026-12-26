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
    internal class AlignDimensionTool : CompositeDimensionTool
    {
        public AlignDimensionParameter AlignDimensionParameter => (AlignDimensionParameter)ShapeParam;

        public AlignDimensionTool(AlignDimensionParameter alignDimensionParameter)
        {
            ShapeParam = alignDimensionParameter;
            SetDimensionType(CommonEnums.DimensionType.Align);
        }

        public static CompositeDimensionTool GetDimesion(AlignDimensionParameter alignDimensionParameter)
        {
            return new AlignDimensionTool(alignDimensionParameter);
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
                UnitPoint otherRoundToThreePrecisionUnitPoint = PointHelper.GetRoundToThreePrecisionUnitPoint(AlignDimensionParameter.Step2point);
                _ = stringBuilder.Append(System.Globalization.CultureInfo.CurrentCulture, $" First Point={roundToThreePrecisionUnitPoint.X} : {roundToThreePrecisionUnitPoint.Y} |");
                _ = stringBuilder.Append(System.Globalization.CultureInfo.CurrentCulture, $" Second Point={otherRoundToThreePrecisionUnitPoint.X} : {otherRoundToThreePrecisionUnitPoint.Y} |");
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
            UnitPoint otherUnitPoint = UnitPoint.Empty;
            UnitPoint thirdUnitPoint = UnitPoint.Empty;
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
                    otherUnitPoint = dimensionOwnerDetail.Points.Last();
                    thirdUnitPoint = DimensionParameter.MousePoint;
                }
                else if (DimensionParameter.DimensionOwnerDetails.Count == 2)
                {
                    DimensionOwnerDetail? otherDimensionOwnerDetail = DimensionParameter.DimensionOwnerDetails.FirstOrDefault();
                    if (otherDimensionOwnerDetail == null || otherDimensionOwnerDetail.Points.IsNullOrEmpty())
                    {
                        return null;
                    }
                    DimensionOwnerDetail? secondDimensionOwnerDetail = DimensionParameter.DimensionOwnerDetails.LastOrDefault();
                    if (secondDimensionOwnerDetail == null || secondDimensionOwnerDetail.Points.IsNullOrEmpty())
                    {
                        return null;
                    }
                    unitPoint = otherDimensionOwnerDetail.Points.First();
                    otherUnitPoint = secondDimensionOwnerDetail.Points.First();
                    thirdUnitPoint = DimensionParameter.MousePoint;
                }
                if (!unitPoint.IsEmpty && !otherUnitPoint.IsEmpty && !thirdUnitPoint.IsEmpty)
                {
                    AlignedDimension alignedDimension = new()
                    {
                        FirstReferencePoint = new Vector2(unitPoint.XWhole, unitPoint.YWhole),
                        SecondReferencePoint = new Vector2(otherUnitPoint.XWhole, otherUnitPoint.YWhole)
                    };
                    alignedDimension.SetDxfDefinitionPoint(new Vector3(thirdUnitPoint.XWhole, thirdUnitPoint.YWhole, 0.0));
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
                    DimensionOwnerDetail? thirdDimensionOwnerDetail = DimensionParameter.DimensionOwnerDetails.FirstOrDefault();
                    if (thirdDimensionOwnerDetail == null || thirdDimensionOwnerDetail.Points.IsNullOrEmpty())
                    {
                        return null;
                    }
                    unitPoint = thirdDimensionOwnerDetail.Points.First();
                    otherUnitPoint = thirdDimensionOwnerDetail.Points.Last();
                }
                else if (DimensionParameter.DimensionOwnerDetails.Count == 2)
                {
                    DimensionOwnerDetail? fourthDimensionOwnerDetail = DimensionParameter.DimensionOwnerDetails.FirstOrDefault();
                    if (fourthDimensionOwnerDetail == null || fourthDimensionOwnerDetail.Points.IsNullOrEmpty())
                    {
                        return null;
                    }
                    DimensionOwnerDetail? fifthDimensionOwnerDetail = DimensionParameter.DimensionOwnerDetails.LastOrDefault();
                    if (fifthDimensionOwnerDetail == null || fifthDimensionOwnerDetail.Points.IsNullOrEmpty())
                    {
                        return null;
                    }
                    unitPoint = fourthDimensionOwnerDetail.Points.First();
                    otherUnitPoint = fifthDimensionOwnerDetail.Points.First();
                }
                thirdUnitPoint = DimensionParameter.MousePoint;
                AlignedDimension otherAlignedDimension = new()
                {
                    FirstReferencePoint = new Vector2(unitPoint.XWhole, unitPoint.YWhole),
                    SecondReferencePoint = new Vector2(otherUnitPoint.XWhole, otherUnitPoint.YWhole)
                };
                otherAlignedDimension.SetDxfDefinitionPoint(new Vector3(thirdUnitPoint.XWhole, thirdUnitPoint.YWhole, 0.0));
                otherAlignedDimension.Block = dimensionBlock;
                otherAlignedDimension.SetDxfStep(1, new Vector3((alignDimensionParameter ?? throw new UnreachableException("alignDimensionParameter has no value.")).Step1point.XWhole, alignDimensionParameter.Step1point.YWhole, 0.0));
                otherAlignedDimension.SetDxfStep(2, new Vector3(alignDimensionParameter.Step2point.XWhole, alignDimensionParameter.Step2point.YWhole, 0.0));
                otherAlignedDimension.SetDxfStep(3, new Vector3(alignDimensionParameter.Step3point.XWhole, alignDimensionParameter.Step3point.YWhole, 0.0));
                return otherAlignedDimension;
            }
            DimensionOwnerDetail? sixthDimensionOwnerDetail = DimensionParameter.DimensionOwnerDetails.FirstOrDefault();
            if (sixthDimensionOwnerDetail != null && !sixthDimensionOwnerDetail.Points.IsNullOrEmpty())
            {
                DimensionOwnerDetail? seventhDimensionOwnerDetail = DimensionParameter.DimensionOwnerDetails.LastOrDefault();
                if (seventhDimensionOwnerDetail != null && !seventhDimensionOwnerDetail.Points.IsNullOrEmpty())
                {
                    unitPoint = sixthDimensionOwnerDetail.Points.First();
                    otherUnitPoint = seventhDimensionOwnerDetail.Points.First();
                    thirdUnitPoint = DimensionParameter.MousePoint;
                    AlignedDimension secondAlignedDimension = new()
                    {
                        FirstReferencePoint = new Vector2(unitPoint.XWhole, unitPoint.YWhole),
                        SecondReferencePoint = new Vector2(otherUnitPoint.XWhole, otherUnitPoint.YWhole)
                    };
                    secondAlignedDimension.SetDxfDefinitionPoint(new Vector3(thirdUnitPoint.XWhole, thirdUnitPoint.YWhole, 0.0));
                    secondAlignedDimension.Block = dimensionBlock;
                    secondAlignedDimension.SetDxfStep(1, new Vector3((alignDimensionParameter ?? throw new UnreachableException("alignDimensionParameter has no value.")).Step1point.XWhole, alignDimensionParameter.Step1point.YWhole, 0.0));
                    secondAlignedDimension.SetDxfStep(2, new Vector3(alignDimensionParameter.Step2point.XWhole, alignDimensionParameter.Step2point.YWhole, 0.0));
                    secondAlignedDimension.SetDxfStep(3, new Vector3(alignDimensionParameter.Step3point.XWhole, alignDimensionParameter.Step3point.YWhole, 0.0));
                    return secondAlignedDimension;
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
                IDrawObject? otherDrawingObjectToMeasure = ShapeHelper.GetDrawingObjectToMeasure(AlignDimensionParameter.Step2point, objectList);
                AlignDimensionParameter.UpdatedParameterForImportedDimension(drawingObjectToMeasure, otherDrawingObjectToMeasure);
            }
            catch (Exception exception) when (ErrorPolicy.IsRecoverable(exception))
            {
                ExceptionHelper.LogError(exception);
            }
        }
    }
}
