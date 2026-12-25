using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.DrawingDialogs.DrawingInputControls.Base;
using Avalonia.Interactivity;
using Avalonia.Threading;
using SteelsFab.CadCam.CAD.Input;

namespace SteelsFab.CadCam.CAD.DrawingDialogs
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
