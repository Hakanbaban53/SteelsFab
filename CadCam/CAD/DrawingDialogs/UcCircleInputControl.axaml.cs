using SteelsCAM.CadCam.Shared.Core;
using SteelsCAM.CadCam.Shared.DrawingDialogs.DrawingInputControls.Base;
using Avalonia.Interactivity;
using Avalonia.Threading;
using SteelsCAM.CadCam.CAD.Input.InputParamClasses;

namespace SteelsCAM.CadCam.CAD.DrawingDialogs
{
    internal partial class UcCircleInputControl : UcDrawingPropertyInputControlBase
    {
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
