using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SteelsCAM.CadCam.ShapeHelpers;
using netDxf;
using netDxf.Blocks;
using netDxf.Entities;
using netDxf.Tables;
using ProtoBuf;

namespace SteelsCAM.CadCam
{
    [Serializable]
    [ProtoContract(SkipConstructor = true)]
    public class AngularDimensionTool : CompositeDimensionTool
    {
        public AngularDimensionParameter AngularDimensionParameter => (AngularDimensionParameter)ShapeParam;

        public AngularDimensionTool(AngularDimensionParameter angularDimensionParameter_0)
        {
            ShapeParam = angularDimensionParameter_0;
            SetDimensionType(CommonEnums.DimensionType.Angular);
        }

        public static CompositeDimensionTool GetDimesion(AngularDimensionParameter angularDimensionParameter_0)
        {
            return new AngularDimensionTool(angularDimensionParameter_0);
        }

        protected override IDrawObject CloneMembers()
        {
            return new AngularDimensionTool(AngularDimensionParameter.CloneParameter() as AngularDimensionParameter);
        }

        public override string GetInfoAsString()
        {
            StringBuilder stringBuilder = new();
            stringBuilder.Append($"{DimensionType}: ");
            if (!AngularDimensionParameter.DimensionOwnerDetails.IsNullOrEmpty())
            {
                UnitPoint roundToThreePrecisionUnitPoint = PointHelper.GetRoundToThreePrecisionUnitPoint(AngularDimensionParameter.Step1point);
                UnitPoint roundToThreePrecisionUnitPoint2 = PointHelper.GetRoundToThreePrecisionUnitPoint(AngularDimensionParameter.Step2point);
                stringBuilder.Append($" First Point={roundToThreePrecisionUnitPoint.X} : {roundToThreePrecisionUnitPoint.Y} |");
                stringBuilder.Append($" Second Point={roundToThreePrecisionUnitPoint2.X} : {roundToThreePrecisionUnitPoint2.Y} |");
            }
            stringBuilder.Append($" Dimension Value= {AngularDimensionParameter.DimensionText}");
            return stringBuilder.ToString();
        }

        public override void UpdateDimensionTool(UnitPoint mousePoint)
        {
            if (AngularDimensionParameter != null)
            {
                AngularDimensionParameter.UpdateDimensionParameter(mousePoint);
            }
        }

        public override void MoveDimension(UnitPoint offSet, bool moveForcefully = false)
        {
            if (AngularDimensionParameter != null)
            {
                AngularDimensionParameter.MoveDimensionParameter(offSet, moveForcefully);
            }
        }

        public override void MoveDimension(UnitPoint offSet, List<DimensionOwnerDetail> participatedOwnerDetails)
        {
            if (AngularDimensionParameter != null)
            {
                AngularDimensionParameter.MoveDimensionParameter(offSet, participatedOwnerDetails);
            }
        }

        public override void RotateDimension(double degree, UnitPoint referencePoint)
        {
            if (AngularDimensionParameter != null)
            {
                AngularDimensionParameter.RotateDimensionParameter(degree, referencePoint);
            }
        }

        public override void RotateDimension(double degree, UnitPoint referencePoint, List<DimensionOwnerDetail> participatedOwnerDetails)
        {
            if (AngularDimensionParameter != null)
            {
                AngularDimensionParameter.RotateDimensionParameter(degree, referencePoint, participatedOwnerDetails);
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

            AngularDimensionParameter.GetArcCenterPoint();
            AngularDimensionParameter.GetIntersectionPoint();
            AngularDimensionParameter angularDimensionParameter = DimensionParameter as AngularDimensionParameter;
            if (DimensionParameter.DimensionOwnerType == CommonEnums.DimensionOwnerType.NoOwner)
            {
                DimensionOwnerDetail dimensionOwnerDetail = DimensionParameter.DimensionOwnerDetails.FirstOrDefault();
                if (dimensionOwnerDetail != null && !dimensionOwnerDetail.Points.IsNullOrEmpty())
                {
                    UnitPoint arcCenterPoint = dimensionOwnerDetail.Points.First();
                    UnitPoint intersectionPoint = dimensionOwnerDetail.Points.Last();
                    Angular2LineDimension angular2LineDimension = new();
                    angular2LineDimension.SetDxfArcDefinitionPoint(new Vector3(arcCenterPoint.XWhole, arcCenterPoint.YWhole, 0.0));
                    angular2LineDimension.SetDxfDefinitionPoint(new Vector3(intersectionPoint.XWhole, intersectionPoint.YWhole, 0.0));
                    angular2LineDimension.Block = dimensionBlock;
                    angular2LineDimension.SetDxfStep(1, new Vector3(angularDimensionParameter.Step1point.XWhole, angularDimensionParameter.Step1point.YWhole, 0.0));
                    angular2LineDimension.SetDxfStep(2, new Vector3(angularDimensionParameter.Step2point.XWhole, angularDimensionParameter.Step2point.YWhole, 0.0));
                    angular2LineDimension.SetDxfStep(3, new Vector3(angularDimensionParameter.Step3point.XWhole, angularDimensionParameter.Step3point.YWhole, 0.0));
                    return angular2LineDimension;
                }
                return null;
            }
            if (DimensionParameter.DimensionOwnerType != CommonEnums.DimensionOwnerType.SingleOwner && DimensionParameter.DimensionOwnerType != CommonEnums.DimensionOwnerType.MultipleOwner)
            {
                return null;
            }
            DimensionOwnerDetail dimensionOwnerDetail2 = DimensionParameter.DimensionOwnerDetails.FirstOrDefault();
            if (dimensionOwnerDetail2 != null && !dimensionOwnerDetail2.Points.IsNullOrEmpty())
            {
                DimensionOwnerDetail dimensionOwnerDetail3 = DimensionParameter.DimensionOwnerDetails.LastOrDefault();
                if (dimensionOwnerDetail3 != null && !dimensionOwnerDetail3.Points.IsNullOrEmpty())
                {
                    UnitPoint unitPoint = dimensionOwnerDetail2.Points.First();
                    UnitPoint unitPoint2 = dimensionOwnerDetail2.Points.Last();
                    UnitPoint unitPoint3 = dimensionOwnerDetail3.Points.First();
                    UnitPoint unitPoint4 = dimensionOwnerDetail3.Points.Last();
                    Angular2LineDimension angular2LineDimension2 = new(new Vector2(unitPoint.XWhole, unitPoint.YWhole), new Vector2(unitPoint2.XWhole, unitPoint2.YWhole), new Vector2(unitPoint3.XWhole, unitPoint3.YWhole), new Vector2(unitPoint4.XWhole, unitPoint4.YWhole), 1.0, DimensionStyle.Default);
                    angular2LineDimension2.SetDimensionLinePosition(new Vector2(DimensionParameter.MousePoint.XWhole, DimensionParameter.MousePoint.YWhole));
                    angular2LineDimension2.Block = dimensionBlock;
                    angular2LineDimension2.SetDxfStep(1, new Vector3(angularDimensionParameter.Step1point.XWhole, angularDimensionParameter.Step1point.YWhole, 0.0));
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
                IDrawObject targetChildObject = null;
                IDrawObject targetChildObject2 = null;
                IDrawObject drawingObjectToMeasure = ShapeHelper.GetDrawingObjectToMeasure(AngularDimensionParameter.Step1point, objectList);
                if (drawingObjectToMeasure != null && drawingObjectToMeasure.ObjectType != CommonEnums.eShape.Line)
                {
                    targetChildObject = ShapeHelper.GetChildDrawingObject(AngularDimensionParameter.Step1point, drawingObjectToMeasure);
                }
                IDrawObject drawingObjectToMeasure2 = ShapeHelper.GetDrawingObjectToMeasure(AngularDimensionParameter.Step2point, objectList);
                if (drawingObjectToMeasure2 != null && drawingObjectToMeasure2.ObjectType != CommonEnums.eShape.Line)
                {
                    targetChildObject2 = ShapeHelper.GetChildDrawingObject(AngularDimensionParameter.Step2point, drawingObjectToMeasure2);
                }
                AngularDimensionParameter.UpdateParametersForImportedDimension(drawingObjectToMeasure, targetChildObject, drawingObjectToMeasure2, targetChildObject2);
            }
            catch (Exception)
            {
            }
        }
    }
}
