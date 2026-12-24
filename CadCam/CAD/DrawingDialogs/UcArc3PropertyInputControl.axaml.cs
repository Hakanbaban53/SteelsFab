using SteelsCAM.CadCam.Shared.Core;
using SteelsCAM.CadCam.Shared.DrawingDialogs.DrawingInputControls.Base;
using Avalonia.Interactivity;
using Avalonia.Threading;
using SteelsCAM.CadCam.CAD.Input;

namespace SteelsCAM.CadCam.CAD.DrawingDialogs
{
    internal partial class UcArc3PropertyInputControl : UcDrawingPropertyInputControlBase
    {
        public UcArc3PropertyInputControl() : this(new Arc3Parameter(default, new UnitPoint(0, 0), 1, 0, 90, default))
        {
        }

        public UcArc3PropertyInputControl(IShapeParameter drawingObjectParameter)
            : base(new Arc3InputParam(
                (drawingObjectParameter ?? throw new System.ArgumentNullException(nameof(drawingObjectParameter))).CloneParameter() as Arc3Parameter
                    ?? throw new System.ArgumentException("Expected an Arc3Parameter.", nameof(drawingObjectParameter))))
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
