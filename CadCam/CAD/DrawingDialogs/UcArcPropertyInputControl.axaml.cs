using SteelsCAM.CadCam.Shared.Core;
using SteelsCAM.CadCam.Shared.DrawingDialogs.DrawingInputControls.Base;
using Avalonia.Interactivity;
using Avalonia.Threading;
using SteelsCAM.CadCam.CAD.Input;

namespace SteelsCAM.CadCam.CAD.DrawingDialogs
{
    internal partial class UcArcPropertyInputControl : UcDrawingPropertyInputControlBase
    {
        public UcArcPropertyInputControl() : this(new ArcParameter(new UnitPoint(0, 0), 1, 0, 90))
        {
        }

        public UcArcPropertyInputControl(IShapeParameter drawingObjectParameter)
            : base((drawingObjectParameter ?? throw new System.ArgumentNullException(nameof(drawingObjectParameter))) is Arc3Parameter arc3Parameter
                ? new ArcInputParam(arc3Parameter.GetArcParameter())
                : new ArcInputParam(drawingObjectParameter.CloneParameter() as ArcParameter
                    ?? throw new System.ArgumentException("Expected an ArcParameter.", nameof(drawingObjectParameter))))
        {
            InitializeComponent();
            DialogHelper.ApplyLocalizedResources(this, "ucarcinputcontrol");
            SetButtonEvents(ucButtonsControl);
        }

        private void UcDrawingInputControlBase_Loaded(object sender, RoutedEventArgs e)
        {
            DataContext = this;
            FocusControl(txtCenterPointX, DispatcherPriority.Render);
        }
    }
}
