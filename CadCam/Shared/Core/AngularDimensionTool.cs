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
using netDxf.Tables;
using ProtoBuf;

namespace SteelsFab.CadCam.Shared.Core
{
    [ProtoContract(SkipConstructor = true)]
    internal class AngularDimensionTool : CompositeDimensionTool
    {
        public AngularDimensionParameter AngularDimensionParameter => (AngularDimensionParameter)ShapeParam;

        public AngularDimensionTool(AngularDimensionParameter angularDimensionParameter0)
        {
            ShapeParam = angularDimensionParameter0;
            SetDimensionType(CommonEnums.DimensionType.Angular);
        }

        public static CompositeDimensionTool GetDimesion(AngularDimensionParameter angularDimensionParameter0)
        {
            return new AngularDimensionTool(angularDimensionParameter0);
        }

        protected override IDrawObject CloneMembers()
        {
            return new AngularDimensionTool((AngularDimensionParameter)AngularDimensionParameter.CloneParameter());
        }

        public override string GetInfoAsString()
        {
            StringBuilder stringBuilder = new();
            _ = stringBuilder.Append(System.Globalization.CultureInfo.CurrentCulture, $"{DimensionType}: ");
            if (!AngularDimensionParameter.DimensionOwnerDetails.IsNullOrEmpty())
            {
                UnitPoint roundToThreePrecisionUnitPoint = PointHelper.GetRoundToThreePrecisionUnitPoint(AngularDimensionParameter.Step1point);
                UnitPoint roundToThreePrecisionUnitPoint2 = PointHelper.GetRoundToThreePrecisionUnitPoint(AngularDimensionParameter.Step2point);
                _ = stringBuilder.Append(System.Globalization.CultureInfo.CurrentCulture, $" First Point={roundToThreePrecisionUnitPoint.X} : {roundToThreePrecisionUnitPoint.Y} |");
                _ = stringBuilder.Append(System.Globalization.CultureInfo.CurrentCulture, $" Second Point={roundToThreePrecisionUnitPoint2.X} : {roundToThreePrecisionUnitPoint2.Y} |");
            }
            _ = stringBuilder.Append(System.Globalization.CultureInfo.CurrentCulture, $" Dimension Value= {AngularDimensionParameter.DimensionText}");
            return stringBuilder.ToString();
        }

        public override void UpdateDimensionTool(UnitPoint mousePoint)
        {
            AngularDimensionParameter?.UpdateDimensionParameter(mousePoint);
        }

        public override void MoveDimension(UnitPoint offSet, bool moveForcefully = false)
        {
            AngularDimensionParameter?.MoveDimensionParameter(offSet, moveForcefully);
        }

        public override void MoveDimension(UnitPoint offSet, List<DimensionOwnerDetail> participatedOwnerDetails)
        {
            AngularDimensionParameter?.MoveDimensionParameter(offSet, participatedOwnerDetails);
        }

        public override void RotateDimension(double degree, UnitPoint referencePoint)
        {
            AngularDimensionParameter?.RotateDimensionParameter(degree, referencePoint);
        }

        public override void RotateDimension(double degree, UnitPoint referencePoint, List<DimensionOwnerDetail> participatedOwnerDetails)
        {
            AngularDimensionParameter?.RotateDimensionParameter(degree, referencePoint, participatedOwnerDetails);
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

            _ = AngularDimensionParameter.GetArcCenterPoint();
            _ = AngularDimensionParameter.GetIntersectionPoint();
            AngularDimensionParameter? angularDimensionParameter = DimensionParameter as AngularDimensionParameter;
            if (DimensionParameter.DimensionOwnerType == CommonEnums.DimensionOwnerType.NoOwner)
            {
                DimensionOwnerDetail? dimensionOwnerDetail = DimensionParameter.DimensionOwnerDetails.FirstOrDefault();
                if (dimensionOwnerDetail != null && !dimensionOwnerDetail.Points.IsNullOrEmpty())
                {
                    UnitPoint arcCenterPoint = dimensionOwnerDetail.Points.First();
                    UnitPoint intersectionPoint = dimensionOwnerDetail.Points.Last();
                    Angular2LineDimension angular2LineDimension = new();
                    angular2LineDimension.SetDxfArcDefinitionPoint(new Vector3(arcCenterPoint.XWhole, arcCenterPoint.YWhole, 0.0));
                    angular2LineDimension.SetDxfDefinitionPoint(new Vector3(intersectionPoint.XWhole, intersectionPoint.YWhole, 0.0));
                    angular2LineDimension.Block = dimensionBlock;
                    angular2LineDimension.SetDxfStep(1, new Vector3((angularDimensionParameter ?? throw new UnreachableException("angularDimensionParameter has no value.")).Step1point.XWhole, angularDimensionParameter.Step1point.YWhole, 0.0));
                    angular2LineDimension.SetDxfStep(2, new Vector3(angularDimensionParameter.Step2point.XWhole, angularDimensionParameter.Step2point.YWhole, 0.0));
                    angular2LineDimension.SetDxfStep(3, new Vector3(angularDimensionParameter.Step3point.XWhole, angularDimensionParameter.Step3point.YWhole, 0.0));
                    return angular2LineDimension;
                }
                return null;
            }
            if (DimensionParameter.DimensionOwnerType is not CommonEnums.DimensionOwnerType.SingleOwner and not CommonEnums.DimensionOwnerType.MultipleOwner)
            {
                return null;
            }
            DimensionOwnerDetail? dimensionOwnerDetail2 = DimensionParameter.DimensionOwnerDetails.FirstOrDefault();
            if (dimensionOwnerDetail2 != null && !dimensionOwnerDetail2.Points.IsNullOrEmpty())
            {
                DimensionOwnerDetail? dimensionOwnerDetail3 = DimensionParameter.DimensionOwnerDetails.LastOrDefault();
                if (dimensionOwnerDetail3 != null && !dimensionOwnerDetail3.Points.IsNullOrEmpty())
                {
                    UnitPoint unitPoint = dimensionOwnerDetail2.Points.First();
                    UnitPoint otherUnitPoint = dimensionOwnerDetail2.Points.Last();
                    UnitPoint thirdUnitPoint = dimensionOwnerDetail3.Points.First();
                    UnitPoint fourthUnitPoint = dimensionOwnerDetail3.Points.Last();
                    Angular2LineDimension angular2LineDimension2 = new(new Vector2(unitPoint.XWhole, unitPoint.YWhole), new Vector2(otherUnitPoint.XWhole, otherUnitPoint.YWhole), new Vector2(thirdUnitPoint.XWhole, thirdUnitPoint.YWhole), new Vector2(fourthUnitPoint.XWhole, fourthUnitPoint.YWhole), 1.0, DimensionStyle.Default);
                    angular2LineDimension2.SetDimensionLinePosition(new Vector2(DimensionParameter.MousePoint.XWhole, DimensionParameter.MousePoint.YWhole));
                    angular2LineDimension2.Block = dimensionBlock;
                    angular2LineDimension2.SetDxfStep(1, new Vector3((angularDimensionParameter ?? throw new UnreachableException("angularDimensionParameter has no value.")).Step1point.XWhole, angularDimensionParameter.Step1point.YWhole, 0.0));
                    angular2LineDimension2.SetDxfStep(2, new Vector3(angularDimensionParameter.Step2point.XWhole, angularDimensionParameter.Step2point.YWhole, 0.0));
                    angular2LineDimension2.SetDxfStep(3, new Vector3(angularDimensionParameter.Step3point.XWhole, angularDimensionParameter.Step3point.YWhole, 0.0));
                    return angular2LineDimension2;
                }
                return null;
            }
            return null;
        }

        public override void UpdateDimensionPropertiesForOpenedDXF(List<IDrawObject> objectList)
        {
            try
            {
                IDrawObject? targetChildObject = null;
                IDrawObject? targetChildObject2 = null;
                IDrawObject? drawingObjectToMeasure = ShapeHelper.GetDrawingObjectToMeasure(AngularDimensionParameter.Step1point, objectList);
                if (drawingObjectToMeasure != null && drawingObjectToMeasure.ObjectType != CommonEnums.EShape.Line)
                {
                    targetChildObject = ShapeHelper.GetChildDrawingObject(AngularDimensionParameter.Step1point, drawingObjectToMeasure);
                }
                IDrawObject? drawingObjectToMeasure2 = ShapeHelper.GetDrawingObjectToMeasure(AngularDimensionParameter.Step2point, objectList);
                if (drawingObjectToMeasure2 != null && drawingObjectToMeasure2.ObjectType != CommonEnums.EShape.Line)
                {
                    targetChildObject2 = ShapeHelper.GetChildDrawingObject(AngularDimensionParameter.Step2point, drawingObjectToMeasure2);
                }
                if (drawingObjectToMeasure != null && drawingObjectToMeasure2 != null)
                {
                    AngularDimensionParameter.UpdateParametersForImportedDimension(drawingObjectToMeasure, targetChildObject, drawingObjectToMeasure2, targetChildObject2);
                }
            }
            catch (Exception caught) when (ErrorPolicy.IsRecoverable(caught))
            {
            }
        }
    }
}
