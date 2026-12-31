using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.DrawingDialogs.DrawingInputControls.Base;
using System;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Threading;
using SteelsFab.CadCam.CAD.Input.InputParamClasses;

namespace SteelsFab.CadCam.Shared.DrawingDialogs.DrawingInputControls.Property
{
    internal partial class UcDimensionInputControl : UcDrawingPropertyInputControlBase
    {
        public new DimensionInputParameter InputParameter => (DimensionInputParameter)base.InputParameter!;

        public delegate void OnFirstPointButtonClick(object sender);

        public delegate void OnSecondPointButtonClick(object sender);

        public delegate void OnThirdPointButtonClick(object sender);

        public CommonEnums.DimensionType DimensionType { get; set; }

        public event OnFirstPointButtonClick? OnFirstPointButton;

        public event OnSecondPointButtonClick? OnSecondPointButton;

        public event OnThirdPointButtonClick? OnThirdPointButton;

        public UcDimensionInputControl()
        {
            InitializeComponent();
            DialogHelper.ApplyLocalizedResources(this, "ucdimensioninputcontrol");
        }

        public UcDimensionInputControl(DimensionInputParameter drawingObjectParameter)
            : base(drawingObjectParameter)
        {
            InitializeComponent();
            DialogHelper.ApplyLocalizedResources(this, "ucdimensioninputcontrol");
            DataContext = this;
            ShapeType = CommonEnums.EShape.Dimension;
            ArgumentNullException.ThrowIfNull(drawingObjectParameter);
            DimensionType = drawingObjectParameter.DimensionType;
        }

        private void UcDrawingInputControlBase_Loaded(object sender, RoutedEventArgs e)
        {
            switch (DimensionType)
            {
                case CommonEnums.DimensionType.Horizontal:
                case CommonEnums.DimensionType.Vertical:
                case CommonEnums.DimensionType.Align:
                case CommonEnums.DimensionType.Angular:
                    SetInputsVisible(true);
                    FocusControl(txtFirstPointX, DispatcherPriority.Render);
                    break;
                case CommonEnums.DimensionType.Diameter:
                case CommonEnums.DimensionType.Radius:
                    SetVisible(false, BtnFirstPoint, BtnSecondPoint, txtFirstPointY, txtFirstPointX, txtSecondPointY, txtSecondPointX);
                    break;
                case CommonEnums.DimensionType.Diagonal:
                    break;
                default:
                    break;
            }
        }

        private void SetInputsVisible(bool isVisible)
        {
            SetVisible(isVisible, txtFirstPointX, txtFirstPointY, txtSecondPointX, txtSecondPointY, txtLocationPointX, txtLocationPointY);
            SetVisible(BtnThirdPoint.IsVisible, BtnFirstPoint, BtnSecondPoint);
        }

        private static void SetVisible(bool isVisible, params Control[] controls)
        {
            if (!controls.IsNullOrEmpty())
            {
                controls.ToList().ForEach(frameworkElement =>
                {
                    frameworkElement.IsVisible = isVisible;
                });
            }
        }

        private void BtnFirstPoint_Click(object sender, RoutedEventArgs e)
        {
            OnFirstPointButton?.Invoke(this);
        }

        private void BtnSecondPoint_Click(object sender, RoutedEventArgs e)
        {
            OnSecondPointButton?.Invoke(this);
        }

        private void BtnThirdPoint_Click(object sender, RoutedEventArgs e)
        {
            OnThirdPointButton?.Invoke(this);
        }
    }
}
