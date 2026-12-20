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
    public class RadiusDimensionTool : CompositeDimensionTool
    {
        public RadiusDimensionParameter RadiusDimensionParameter => (RadiusDimensionParameter)ShapeParam;

        public RadiusDimensionTool(RadiusDimensionParameter radiusDimensionParameter_0)
        {
            ShapeParam = radiusDimensionParameter_0;
            SetDimensionType(CommonEnums.DimensionType.Radius);
        }

        public static CompositeDimensionTool GetDimesion(RadiusDimensionParameter radiusDimensionParameter_0)
        {
            return new RadiusDimensionTool(radiusDimensionParameter_0);
        }

        protected override IDrawObject CloneMembers()
        {
            return new RadiusDimensionTool(RadiusDimensionParameter.CloneParameter() as RadiusDimensionParameter);
        }

        public override string GetInfoAsString()
        {
            StringBuilder stringBuilder = new();
            stringBuilder.Append($"{DimensionType}: ");
            if (!RadiusDimensionParameter.DimensionOwnerDetails.IsNullOrEmpty())
            {
                DimensionOwnerDetail dimensionOwnerDetail = RadiusDimensionParameter.DimensionOwnerDetails.First();
                if (!dimensionOwnerDetail.Points.IsNullOrEmpty())
                {
                    stringBuilder.Append($" Center Point={dimensionOwnerDetail.Points.First().X} : {dimensionOwnerDetail.Points.First().Y} |");
                }
            }
            stringBuilder.Append($" Dimension Value: {RadiusDimensionParameter.DimensionText}");
            return stringBuilder.ToString();
        }

        public override void UpdateDimensionTool(UnitPoint mousePoint)
        {
            if (RadiusDimensionParameter != null)
            {
                RadiusDimensionParameter.UpdateDimensionParameter(mousePoint);
            }
        }

        public override void MoveDimension(UnitPoint offSet, bool moveForcefully = false)
        {
            if (RadiusDimensionParameter != null)
            {
                RadiusDimensionParameter.MoveDimensionParameter(offSet, moveForcefully);
            }
        }

        public override void MoveDimension(UnitPoint offSet, List<DimensionOwnerDetail> participatedOwnerDetails)
        {
            if (RadiusDimensionParameter != null)
            {
                RadiusDimensionParameter.MoveDimensionParameter(offSet, participatedOwnerDetails);
            }
        }

        public override void RotateDimension(double degree, UnitPoint referencePoint)
        {
            if (RadiusDimensionParameter != null)
            {
                RadiusDimensionParameter.RotateDimensionParameter(degree, referencePoint);
            }
        }

        public override void RotateDimension(double degree, UnitPoint referencePoint, List<DimensionOwnerDetail> participatedOwnerDetails)
        {
            if (RadiusDimensionParameter != null)
            {
                RadiusDimensionParameter.RotateDimensionParameter(degree, referencePoint, participatedOwnerDetails);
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
            UnitPoint centerPoint = RadiusDimensionParameter.CenterPoint;
            UnitPoint pointOnTargetObject = RadiusDimensionParameter.PointOnTargetObject;
            if (!centerPoint.IsEmpty && !pointOnTargetObject.IsEmpty)
            {
                RadialDimension radialDimension = new();
                radialDimension.SetDxfDefinitionPoint(new Vector3(centerPoint.XWhole, centerPoint.YWhole, 0.0));
                radialDimension.SetDxfCircumferencePoint(new Vector3(pointOnTargetObject.XWhole, pointOnTargetObject.YWhole, 0.0));
                radialDimension.Block = dimensionBlock;
                radialDimension.SetDxfStep(1, new Vector3(RadiusDimensionParameter.Step1point.XWhole, RadiusDimensionParameter.Step1point.YWhole, 0.0));
                radialDimension.SetDxfStep(3, new Vector3(RadiusDimensionParameter.Step3point.XWhole, RadiusDimensionParameter.Step3point.YWhole, 0.0));
                return radialDimension;
            }
            return null;
        }

        public override void UpdateDimensionPropertiesForOpenedDXF(List<IDrawObject> objectList)
        {
            try
            {
                IDrawObject drawingObjectToMeasure = ShapeHelper.GetDrawingObjectToMeasure(RadiusDimensionParameter.Step1point, objectList);
                if (drawingObjectToMeasure != null)
                {
                    IDrawObject childDrawingObject = ShapeHelper.GetChildDrawingObject(RadiusDimensionParameter.Step1point, drawingObjectToMeasure);
                    RadiusDimensionParameter.UpdatedParameterForImportedDimension(drawingObjectToMeasure, childDrawingObject);
                }
            }
            catch (Exception exception_)
            {
                ExceptionHelper.LogError(exception_);
            }
        }
    }
}
