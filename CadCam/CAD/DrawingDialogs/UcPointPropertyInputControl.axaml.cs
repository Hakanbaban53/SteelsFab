using SteelsCAM.CadCam.Shared.Core;
using SteelsCAM.CadCam.Shared.DrawingDialogs.DrawingInputControls.Base;
using Avalonia.Interactivity;
using Avalonia.Threading;
using SteelsCAM.CadCam.CAD.Input;

namespace SteelsCAM.CadCam.CAD.DrawingDialogs
{
    internal partial class UcPointPropertyInputControl : UcDrawingPropertyInputControlBase
    {
        public UcPointPropertyInputControl() : this(new PointParameter())
        {
        }

        public UcPointPropertyInputControl(IShapeParameter drawingObjectParameter)
            : base(new PointInputParam(
                (drawingObjectParameter ?? throw new System.ArgumentNullException(nameof(drawingObjectParameter))).CloneParameter() as PointParameter
                    ?? throw new System.ArgumentException("Expected a PointParameter.", nameof(drawingObjectParameter))))
        {
            InitializeComponent();
            DialogHelper.ApplyLocalizedResources(this, "ucpointinputcontrol");
            SetButtonEvents(ucButtonsControl);
        }

        private void UcDrawingInputControlBase_Loaded(object sender, RoutedEventArgs e)
        {
            DataContext = this;
            FocusControl(txtCenterPointX, DispatcherPriority.Render);
        }
    }
}
