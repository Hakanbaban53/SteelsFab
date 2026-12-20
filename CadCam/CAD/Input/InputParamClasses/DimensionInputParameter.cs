using System.Collections.Generic;
using System.Linq;
using SteelsCAM.CadCam.Canvases;

namespace SteelsCAM.CadCam.DrawingHelperForms.InputParamClasses
{
    public class DimensionInputParameter : ShapeEditInputParameters
    {
        private double _Xs;

        private double _Ys;

        private double _Xe;

        private double _Ye;

        private double _XLocationPoint;

        private double _YLocationPoint;

        public CommonEnums.DimensionType DimensionType { get; set; }

        public IShapeParameter UpdatedDimensionParameter { get; set; }

        [LocalizedDisplayName("StartPoint", "-X")]
        [LocCategory("COORDINATES")]
        public double Xs
        {
            get
            {
                return _Xs;
            }
            set
            {
                _Xs = value;
                OnChange("Xs");
            }
        }

        [LocCategory("COORDINATES")]
        [LocalizedDisplayName("StartPoint", "-Y")]
        public double Ys
        {
            get
            {
                return _Ys;
            }
            set
            {
                _Ys = value;
                OnChange("Ys");
            }
        }

        [LocCategory("COORDINATES")]
        [LocalizedDisplayName("EndPoint", "-X")]
        public double Xe
        {
            get
            {
                return _Xe;
            }
            set
            {
                _Xe = value;
                OnChange("Xe");
                OnChange("Angle");
                OnChange("Length");
            }
        }

        [LocalizedDisplayName("EndPoint", "-Y")]
        [LocCategory("COORDINATES")]
        public double Ye
        {
            get
            {
                return _Ye;
            }
            set
            {
                _Ye = value;
                OnChange("Ye");
                OnChange("Angle");
                OnChange("Length");
            }
        }

        [LocalizedDisplayName("StartPoint", "-XLocationPoint")]
        [LocCategory("COORDINATES")]
        public double XLocationPoint
        {
            get
            {
                return _XLocationPoint;
            }
            set
            {
                _XLocationPoint = value;
                OnChange("XLocationPoint");
            }
        }

        [LocalizedDisplayName("StartPoint", "-YLocationPoint")]
        [LocCategory("COORDINATES")]
        public double YLocationPoint
        {
            get
            {
                return _YLocationPoint;
            }
            set
            {
                _YLocationPoint = value;
                OnChange("YLocationPoint");
            }
        }

        public DimensionInputParameter(HorizontalDimensionParameter horizontalParam)
        {
            DimensionType = CommonEnums.DimensionType.Horizontal;
            FillPropertyPointsDetails(horizontalParam);
        }

        public DimensionInputParameter(VerticalDimensionParameter verticalParam)
        {
            DimensionType = CommonEnums.DimensionType.Vertical;
            FillPropertyPointsDetails(verticalParam);
        }

        public DimensionInputParameter(AngularDimensionParameter angularParam)
        {
            DimensionType = CommonEnums.DimensionType.Angular;
            FillPropertyPointsDetails(angularParam);
        }

        public DimensionInputParameter(AlignDimensionParameter alignParam)
        {
            DimensionType = CommonEnums.DimensionType.Align;
            FillPropertyPointsDetails(alignParam);
        }

        public DimensionInputParameter(RadiusDimensionParameter radiusParam)
        {
            DimensionType = CommonEnums.DimensionType.Radius;
            FillPropertyPointsDetails(radiusParam);
        }

        public DimensionInputParameter(DiameterDimensionParameter diameterParam)
        {
            DimensionType = CommonEnums.DimensionType.Diameter;
            FillPropertyPointsDetails(diameterParam);
        }

        private void FillPropertyPointsDetails(CompositeDimensionParameter dimenstionParameter)
        {
            switch (DimensionType)
            {
                case CommonEnums.DimensionType.Horizontal:
                    {
                        HorizontalDimensionParameter horizontalDimensionParameter = dimenstionParameter as HorizontalDimensionParameter;
                        SetMembers(horizontalDimensionParameter.Step1point, horizontalDimensionParameter.Step2point, horizontalDimensionParameter.Step3point);
                        break;
                    }
                case CommonEnums.DimensionType.Vertical:
                    {
                        VerticalDimensionParameter verticalDimensionParameter = dimenstionParameter as VerticalDimensionParameter;
                        SetMembers(verticalDimensionParameter.Step1point, verticalDimensionParameter.Step2point, verticalDimensionParameter.Step3point);
                        break;
                    }
                case CommonEnums.DimensionType.Align:
                    {
                        AlignDimensionParameter alignDimensionParameter = dimenstionParameter as AlignDimensionParameter;
                        SetMembers(alignDimensionParameter.Step1point, alignDimensionParameter.Step2point, alignDimensionParameter.Step3point);
                        break;
                    }
                case CommonEnums.DimensionType.Angular:
                    {
                        AngularDimensionParameter angularDimensionParameter = dimenstionParameter as AngularDimensionParameter;
                        _ = angularDimensionParameter.Points;
                        SetMembers(angularDimensionParameter.Step1point, angularDimensionParameter.Step2point, angularDimensionParameter.Step3point);
                        break;
                    }
                case CommonEnums.DimensionType.Diameter:
                    {
                        DiameterDimensionParameter diameterDimensionParameter = dimenstionParameter as DiameterDimensionParameter;
                        SetMembers(diameterDimensionParameter.PointOnTargetObject, UnitPoint.Empty, diameterDimensionParameter.Step3point);
                        break;
                    }
                case CommonEnums.DimensionType.Radius:
                    {
                        RadiusDimensionParameter radiusDimensionParameter = dimenstionParameter as RadiusDimensionParameter;
                        SetMembers(radiusDimensionParameter.PointOnTargetObject, UnitPoint.Empty, radiusDimensionParameter.Step3point);
                        break;
                    }
                case CommonEnums.DimensionType.Diagonal:
                    break;
            }
        }

        private void SetMembers(UnitPoint step1Point, UnitPoint step2Point, UnitPoint step3Point)
        {
            if (!step1Point.IsNullOrEmpty())
            {
                Xs = step1Point.XWhole;
                Ys = step1Point.YWhole;
            }
            if (!step2Point.IsNullOrEmpty())
            {
                Xe = step2Point.XWhole;
                Ye = step2Point.YWhole;
            }
            if (!step3Point.IsNullOrEmpty())
            {
                XLocationPoint = step3Point.XWhole;
                YLocationPoint = step3Point.YWhole;
            }
        }

        public override void UpdateOriginalObjects(List<IDrawObject> shapesToUpdate)
        {
        }

        public override void UpdateOriginalObjects(List<IDrawObject> shapesToUpdate, ICanvas iCurrentCanvas)
        {
            foreach (IDrawObject idrawObject in shapesToUpdate)
            {
                if (idrawObject.ObjectType != CommonEnums.eShape.Dimension)
                {
                    continue;
                }
                _ = (CompositeDimensionParameter)idrawObject.ShapeParam;
                if (UpdatedDimensionParameter == null)
                {
                    break;
                }
                switch (DimensionType)
                {
                    case CommonEnums.DimensionType.Horizontal:
                    case CommonEnums.DimensionType.Vertical:
                        {
                            if (DimensionType == (idrawObject as CompositeDimensionTool).DimensionType)
                            {
                                ICanvasLayer layer4 = idrawObject.ShapeParam.Layer;
                                idrawObject.ShapeParam = UpdatedDimensionParameter;
                                idrawObject.ShapeParam.Layer = layer4;
                                break;
                            }
                            _ = idrawObject.Id;
                            _ = idrawObject.ShapeParam.Layer;
                            CadCanvas wPFCadCanvas = iCurrentCanvas as CadCanvas;
                            if (wPFCadCanvas.NewDrawingObject is CompositeDimensionTool drawobject)
                            {
                                IDrawObject drawObject = wPFCadCanvas.DataModel.DimensionLayer.Objects.FirstOrDefault((IDrawObject d) => d.Id == idrawObject.Id);
                                if (drawObject != null)
                                {
                                    wPFCadCanvas.DataModel.DeleteObject(wPFCadCanvas.DataModel.DimensionLayer, drawObject);
                                }
                                wPFCadCanvas.DataModel.AddObject(wPFCadCanvas.DataModel.DimensionLayer, drawobject);
                            }
                            break;
                        }
                    case CommonEnums.DimensionType.Align:
                    case CommonEnums.DimensionType.Angular:
                        {
                            ICanvasLayer layer3 = idrawObject.ShapeParam.Layer;
                            idrawObject.ShapeParam = UpdatedDimensionParameter;
                            idrawObject.ShapeParam.Layer = layer3;
                            break;
                        }
                    case CommonEnums.DimensionType.Diameter:
                        {
                            ICanvasLayer layer2 = idrawObject.ShapeParam.Layer;
                            idrawObject.ShapeParam = UpdatedDimensionParameter;
                            idrawObject.ShapeParam.Layer = layer2;
                            break;
                        }
                    case CommonEnums.DimensionType.Radius:
                        {
                            ICanvasLayer layer = idrawObject.ShapeParam.Layer;
                            idrawObject.ShapeParam = UpdatedDimensionParameter;
                            idrawObject.ShapeParam.Layer = layer;
                            break;
                        }
                }
                idrawObject.UpdateInRTree();
            }
        }
    }
}
