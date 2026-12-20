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
    public class DiameterDimensionTool : CompositeDimensionTool
    {
        public DiameterDimensionParameter DiameterDimensionParameter => (DiameterDimensionParameter)ShapeParam;

        public DiameterDimensionTool(DiameterDimensionParameter diameterDimensionParameter_0)
        {
            ShapeParam = diameterDimensionParameter_0;
            SetDimensionType(CommonEnums.DimensionType.Diameter);
        }

        public static CompositeDimensionTool GetDimesion(DiameterDimensionParameter diameterDimensionParameter_0)
        {
            return new DiameterDimensionTool(diameterDimensionParameter_0);
        }

        protected override IDrawObject CloneMembers()
        {
            return new DiameterDimensionTool(DiameterDimensionParameter.CloneParameter() as DiameterDimensionParameter);
        }

        public override string GetInfoAsString()
        {
            StringBuilder stringBuilder = new();
            stringBuilder.Append($"{DimensionType}: ");
            if (!DiameterDimensionParameter.DimensionOwnerDetails.IsNullOrEmpty())
            {
                DimensionOwnerDetail dimensionOwnerDetail = DiameterDimensionParameter.DimensionOwnerDetails.First();
                if (!dimensionOwnerDetail.Points.IsNullOrEmpty())
                {
                    stringBuilder.Append($" Center Point={dimensionOwnerDetail.Points.First().X} : {dimensionOwnerDetail.Points.First().Y} |");
                }
            }
            stringBuilder.Append($" Dimension Value: {DiameterDimensionParameter.DimensionText}");
            return stringBuilder.ToString();
        }

        public override void UpdateDimensionTool(UnitPoint mousePoint)
        {
            if (DiameterDimensionParameter != null)
            {
                DiameterDimensionParameter.UpdateDimensionParameter(mousePoint);
            }
        }

        public override void MoveDimension(UnitPoint offSet, bool moveForcefully = false)
        {
            if (DiameterDimensionParameter != null)
            {
                DiameterDimensionParameter.MoveDimensionParameter(offSet, moveForcefully);
            }
        }

        public override void MoveDimension(UnitPoint offSet, List<DimensionOwnerDetail> participatedOwnerDetails)
        {
            if (DiameterDimensionParameter != null)
            {
                DiameterDimensionParameter.MoveDimensionParameter(offSet, participatedOwnerDetails);
            }
        }

        public override void RotateDimension(double degree, UnitPoint referencePoint)
        {
            if (DiameterDimensionParameter != null)
            {
                DiameterDimensionParameter.RotateDimensionParameter(degree, referencePoint);
            }
        }

        public override void RotateDimension(double degree, UnitPoint referencePoint, List<DimensionOwnerDetail> participatedOwnerDetails)
        {
            if (DiameterDimensionParameter != null)
            {
                DiameterDimensionParameter.RotateDimensionParameter(degree, referencePoint, participatedOwnerDetails);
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
            UnitPoint centerPoint = DiameterDimensionParameter.CenterPoint;
            UnitPoint pointOnTargetObject = DiameterDimensionParameter.PointOnTargetObject;
            if (!centerPoint.IsEmpty && !pointOnTargetObject.IsEmpty)
            {
                DiametricDimension diametricDimension = new();
                diametricDimension.SetDxfDefinitionPoint(new Vector3(centerPoint.XWhole, centerPoint.YWhole, 0.0));
                diametricDimension.SetDxfCircumferencePoint(new Vector3(pointOnTargetObject.XWhole, pointOnTargetObject.YWhole, 0.0));
                diametricDimension.Block = dimensionBlock;
                diametricDimension.SetDxfStep(1, new Vector3(pointOnTargetObject.XWhole, pointOnTargetObject.YWhole, 0.0));
                diametricDimension.SetDxfStep(3, new Vector3(DiameterDimensionParameter.Step3point.XWhole, DiameterDimensionParameter.Step3point.YWhole, 0.0));
                return diametricDimension;
            }
            return null;
        }

        public override void UpdateDimensionPropertiesForOpenedDXF(List<IDrawObject> objectList)
        {
            try
            {
                IDrawObject drawingObjectToMeasure = ShapeHelper.GetDrawingObjectToMeasure(DiameterDimensionParameter.PointOnTargetObject, objectList);
                IDrawObject childDrawingObject = ShapeHelper.GetChildDrawingObject(DiameterDimensionParameter.PointOnTargetObject, drawingObjectToMeasure);
                DiameterDimensionParameter.UpdatedParameterForImportedDimension(drawingObjectToMeasure, childDrawingObject);
            }
            catch (Exception exception_)
            {
                ExceptionHelper.LogError(exception_);
            }
        }
    }
}
