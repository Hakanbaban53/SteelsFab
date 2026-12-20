using System;
using System.Runtime.CompilerServices;
using System.Threading;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Threading;
using SteelsCAM.CadCam.DrawingHelperForms.InputParamClasses;
using SteelsCAM.CadCam.DrawingDialogs.DrawingInputControls.Base;

namespace SteelsCAM.CadCam.DrawingDialogs.DrawingInputControls.Property
{
    public partial class UcDimensionInputControl : UcDrawingPropertyInputControlBase
    {
        public delegate void OnFirstPointButtonClick(object object_0);

        public delegate void OnSecondPointButtonClick(object object_0);

        public delegate void OnThirdPointButtonClick(object object_0);

        private OnFirstPointButtonClick onFirstPointButtonClick_0;

        private OnSecondPointButtonClick onSecondPointButtonClick_0;

        private OnThirdPointButtonClick onThirdPointButtonClick_0;
        [CompilerGenerated]
        private CommonEnums.DimensionType dimensionType_0;

        public CommonEnums.DimensionType DimensionType
        {
            [CompilerGenerated]
            get
            {
                return dimensionType_0;
            }
            [CompilerGenerated]
            set
            {
                dimensionType_0 = value;
            }
        }

        public event OnFirstPointButtonClick OnFirstPointButton
        {
            add
            {
                OnFirstPointButtonClick onFirstPointButtonClick = onFirstPointButtonClick_0;
                OnFirstPointButtonClick onFirstPointButtonClick2;
                do
                {
                    onFirstPointButtonClick2 = onFirstPointButtonClick;
                    OnFirstPointButtonClick value2 = (OnFirstPointButtonClick)Delegate.Combine(onFirstPointButtonClick2, value);
                    onFirstPointButtonClick = Interlocked.CompareExchange(ref onFirstPointButtonClick_0, value2, onFirstPointButtonClick2);
                }
                while ((object)onFirstPointButtonClick != onFirstPointButtonClick2);
            }
            remove
            {
                OnFirstPointButtonClick onFirstPointButtonClick = onFirstPointButtonClick_0;
                OnFirstPointButtonClick onFirstPointButtonClick2;
                do
                {
                    onFirstPointButtonClick2 = onFirstPointButtonClick;
                    OnFirstPointButtonClick value2 = (OnFirstPointButtonClick)Delegate.Remove(onFirstPointButtonClick2, value);
                    onFirstPointButtonClick = Interlocked.CompareExchange(ref onFirstPointButtonClick_0, value2, onFirstPointButtonClick2);
                }
                while ((object)onFirstPointButtonClick != onFirstPointButtonClick2);
            }
        }

        public event OnSecondPointButtonClick OnSecondPointButton
        {
            add
            {
                OnSecondPointButtonClick onSecondPointButtonClick = onSecondPointButtonClick_0;
                OnSecondPointButtonClick onSecondPointButtonClick2;
                do
                {
                    onSecondPointButtonClick2 = onSecondPointButtonClick;
                    OnSecondPointButtonClick value2 = (OnSecondPointButtonClick)Delegate.Combine(onSecondPointButtonClick2, value);
                    onSecondPointButtonClick = Interlocked.CompareExchange(ref onSecondPointButtonClick_0, value2, onSecondPointButtonClick2);
                }
                while ((object)onSecondPointButtonClick != onSecondPointButtonClick2);
            }
            remove
            {
                OnSecondPointButtonClick onSecondPointButtonClick = onSecondPointButtonClick_0;
                OnSecondPointButtonClick onSecondPointButtonClick2;
                do
                {
                    onSecondPointButtonClick2 = onSecondPointButtonClick;
                    OnSecondPointButtonClick value2 = (OnSecondPointButtonClick)Delegate.Remove(onSecondPointButtonClick2, value);
                    onSecondPointButtonClick = Interlocked.CompareExchange(ref onSecondPointButtonClick_0, value2, onSecondPointButtonClick2);
                }
                while ((object)onSecondPointButtonClick != onSecondPointButtonClick2);
            }
        }

        public event OnThirdPointButtonClick OnThirdPointButton
        {
            add
            {
                OnThirdPointButtonClick onThirdPointButtonClick = onThirdPointButtonClick_0;
                OnThirdPointButtonClick onThirdPointButtonClick2;
                do
                {
                    onThirdPointButtonClick2 = onThirdPointButtonClick;
                    OnThirdPointButtonClick value2 = (OnThirdPointButtonClick)Delegate.Combine(onThirdPointButtonClick2, value);
                    onThirdPointButtonClick = Interlocked.CompareExchange(ref onThirdPointButtonClick_0, value2, onThirdPointButtonClick2);
                }
                while ((object)onThirdPointButtonClick != onThirdPointButtonClick2);
            }
            remove
            {
                OnThirdPointButtonClick onThirdPointButtonClick = onThirdPointButtonClick_0;
                OnThirdPointButtonClick onThirdPointButtonClick2;
                do
                {
                    onThirdPointButtonClick2 = onThirdPointButtonClick;
                    OnThirdPointButtonClick value2 = (OnThirdPointButtonClick)Delegate.Remove(onThirdPointButtonClick2, value);
                    onThirdPointButtonClick = Interlocked.CompareExchange(ref onThirdPointButtonClick_0, value2, onThirdPointButtonClick2);
                }
                while ((object)onThirdPointButtonClick != onThirdPointButtonClick2);
            }
        }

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
            ShapeType = CommonEnums.eShape.Dimension;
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
                    method_3(true);
                    FocusControl(txtFirstPointX, DispatcherPriority.Render);
                    break;
                case CommonEnums.DimensionType.Diameter:
                case CommonEnums.DimensionType.Radius:
                    method_4(false, BtnFirstPoint, BtnSecondPoint, txtFirstPointY, txtFirstPointX, txtSecondPointY, txtSecondPointX);
                    break;
                case CommonEnums.DimensionType.Diagonal:
                    break;
            }
        }

        private void method_3(bool visibility_0)
        {
            method_4(visibility_0, txtFirstPointX, txtFirstPointY, txtSecondPointX, txtSecondPointY, txtLocationPointX, txtLocationPointY);
            method_4(BtnThirdPoint.IsVisible, BtnFirstPoint, BtnSecondPoint);
        }

        private void method_4(bool visibility_0, params Control[] frameworkElement_0)
        {
            if (!frameworkElement_0.IsNullOrEmpty())
            {
                frameworkElement_0.ToList().ForEach((Control frameworkElement) =>
                {
                    frameworkElement.IsVisible = visibility_0;
                });
            }
        }

        private void BtnFirstPoint_Click(object sender, RoutedEventArgs e)
        {
            onFirstPointButtonClick_0?.Invoke(this);
        }

        private void BtnSecondPoint_Click(object sender, RoutedEventArgs e)
        {
            onSecondPointButtonClick_0?.Invoke(this);
        }

        private void BtnThirdPoint_Click(object sender, RoutedEventArgs e)
        {
            onThirdPointButtonClick_0?.Invoke(this);
        }
    }
}
