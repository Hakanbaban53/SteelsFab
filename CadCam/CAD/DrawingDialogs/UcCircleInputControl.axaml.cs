using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.DrawingDialogs.DrawingInputControls.Base;
using Avalonia.Interactivity;
using Avalonia.Threading;
using SteelsFab.CadCam.CAD.Input.InputParamClasses;

namespace SteelsFab.CadCam.CAD.DrawingDialogs
{
    internal partial class UcCircleInputControl : UcDrawingPropertyInputControlBase
    {
        public new CircleInputParameter InputParameter => (CircleInputParameter)base.InputParameter!;

        public UcCircleInputControl() : this(new CircleInputParameter())
        {
        }

        public UcCircleInputControl(CircleInputParameter drawingObjectParameter)
            : base(drawingObjectParameter)
        {
            InitializeComponent();
            DialogHelper.ApplyLocalizedResources(this, "uccircleinputcontrol");
            ShapeType = CommonEnums.EShape.Circle;
        }

        private void UcDrawingInputControlBase_Loaded(object sender, RoutedEventArgs e)
        {
            DataContext = this;
            FocusControl(txtCenterPointX, DispatcherPriority.Render);
        }
    }
}
