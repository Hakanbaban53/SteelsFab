using SteelsCAM.CadCam.CAD.Canvases;
using SteelsCAM.CadCam.Shared.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SteelsCAM.CadCam.CAD.Input.InputParamClasses
{
    internal class DimensionInputParameter : ShapeEditInputParameters
    {
        private double _Xs;

        private double _Ys;

        private double _Xe;

        private double _Ye;

        private double _XLocationPoint;

        private double _YLocationPoint;

        public CommonEnums.DimensionType DimensionType { get; set; }

        public IShapeParameter? UpdatedDimensionParameter { get; set; }

        [LocalizedDisplayName("StartPoint", "-X")]
        [LocCategory("COORDINATES")]
        public double Xs
        {
            get => _Xs;
            set
            {
                _Xs = value;
                OnChange(nameof(Xs));
            }
        }

        [LocCategory("COORDINATES")]
        [LocalizedDisplayName("StartPoint", "-Y")]
        public double Ys
        {
            get => _Ys;
            set
            {
                _Ys = value;
                OnChange(nameof(Ys));
            }
        }

        [LocCategory("COORDINATES")]
        [LocalizedDisplayName("EndPoint", "-X")]
        public double Xe
        {
            get => _Xe;
            set
            {
                _Xe = value;
                OnChange(nameof(Xe));
                OnChange("Angle");
                OnChange("Length");
            }
        }

        [LocalizedDisplayName("EndPoint", "-Y")]
        [LocCategory("COORDINATES")]
        public double Ye
        {
            get => _Ye;
            set
            {
                _Ye = value;
                OnChange(nameof(Ye));
                OnChange("Angle");
                OnChange("Length");
            }
        }

        [LocalizedDisplayName("StartPoint", "-XLocationPoint")]
        [LocCategory("COORDINATES")]
        public double XLocationPoint
        {
            get => _XLocationPoint;
            set
            {
                _XLocationPoint = value;
                OnChange(nameof(XLocationPoint));
            }
        }

        [LocalizedDisplayName("StartPoint", "-YLocationPoint")]
        [LocCategory("COORDINATES")]
        public double YLocationPoint
        {
            get => _YLocationPoint;
            set
            {
                _YLocationPoint = value;
                OnChange(nameof(YLocationPoint));
            }
        }

        public DimensionInputParameter(HorizontalDimensionParameter horizontalParam)
        {
            ArgumentNullException.ThrowIfNull(horizontalParam);
            DimensionType = CommonEnums.DimensionType.Horizontal;
            SetMembers(horizontalParam.Step1point, horizontalParam.Step2point, horizontalParam.Step3point);
        }

        public DimensionInputParameter(VerticalDimensionParameter verticalParam)
        {
            ArgumentNullException.ThrowIfNull(verticalParam);
            DimensionType = CommonEnums.DimensionType.Vertical;
            SetMembers(verticalParam.Step1point, verticalParam.Step2point, verticalParam.Step3point);
        }

        public DimensionInputParameter(AngularDimensionParameter angularParam)
        {
            ArgumentNullException.ThrowIfNull(angularParam);
            DimensionType = CommonEnums.DimensionType.Angular;
            SetMembers(angularParam.Step1point, angularParam.Step2point, angularParam.Step3point);
        }

        public DimensionInputParameter(AlignDimensionParameter alignParam)
        {
            ArgumentNullException.ThrowIfNull(alignParam);
            DimensionType = CommonEnums.DimensionType.Align;
            SetMembers(alignParam.Step1point, alignParam.Step2point, alignParam.Step3point);
        }

        public DimensionInputParameter(RadiusDimensionParameter radiusParam)
        {
            ArgumentNullException.ThrowIfNull(radiusParam);
            DimensionType = CommonEnums.DimensionType.Radius;
            SetMembers(radiusParam.PointOnTargetObject, UnitPoint.Empty, radiusParam.Step3point);
        }

        public DimensionInputParameter(DiameterDimensionParameter diameterParam)
        {
            ArgumentNullException.ThrowIfNull(diameterParam);
            DimensionType = CommonEnums.DimensionType.Diameter;
            SetMembers(diameterParam.PointOnTargetObject, UnitPoint.Empty, diameterParam.Step3point);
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

        public override void UpdateOriginalObjects(IReadOnlyList<IDrawObject> shapesToUpdate)
        {
        }

        public override void UpdateOriginalObjects(IReadOnlyList<IDrawObject> shapesToUpdate, ICanvas iCurrentCanvas)
        {
            ArgumentNullException.ThrowIfNull(shapesToUpdate);
            foreach (IDrawObject target in shapesToUpdate)
            {
                if (target is not CompositeDimensionTool dimension)
                {
                    continue;
                }
                if (UpdatedDimensionParameter is not { } parameter)
                {
                    break;
                }
                switch (DimensionType)
                {
                    case CommonEnums.DimensionType.Horizontal or CommonEnums.DimensionType.Vertical when DimensionType != dimension.DimensionType:
                        {
                            if (iCurrentCanvas is CadCanvas { NewDrawingObject: CompositeDimensionTool replacement } canvas)
                            {
                                ICanvasLayer dimensionLayer = canvas.DataModel.DimensionLayer;
                                IDrawObject? previous = dimensionLayer.Objects.FirstOrDefault(item => item.Id == dimension.Id);
                                if (previous != null)
                                {
                                    canvas.DataModel.DeleteObject(dimensionLayer, previous);
                                }
                                canvas.DataModel.AddObject(dimensionLayer, replacement);
                            }
                            break;
                        }
                    case CommonEnums.DimensionType.Horizontal:
                    case CommonEnums.DimensionType.Vertical:
                    case CommonEnums.DimensionType.Align:
                    case CommonEnums.DimensionType.Angular:
                    case CommonEnums.DimensionType.Diameter:
                    case CommonEnums.DimensionType.Radius:
                        {
                            ICanvasLayer? layer = dimension.ShapeParam.Layer;
                            dimension.ShapeParam = parameter;
                            dimension.ShapeParam.Layer = layer;
                            break;
                        }
                    case CommonEnums.DimensionType.Diagonal:
                    default:
                        break;
                }
                dimension.UpdateInRTree();
            }
        }
    }
}
