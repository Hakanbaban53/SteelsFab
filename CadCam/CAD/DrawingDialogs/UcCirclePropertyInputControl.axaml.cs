using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.DrawingDialogs.DrawingInputControls.Base;
using Avalonia.Interactivity;
using Avalonia.Threading;
using SteelsFab.CadCam.CAD.Input;

namespace SteelsFab.CadCam.CAD.DrawingDialogs
{
    internal partial class UcCirclePropertyInputControl : UcDrawingPropertyInputControlBase
    {
        public UcCirclePropertyInputControl() : this(new CircleParameter(new UnitPoint(0, 0), 1))
        {
        }

        public UcCirclePropertyInputControl(IShapeParameter drawingObjectParameter)
            : base(new CircleInputParam(
                (drawingObjectParameter ?? throw new System.ArgumentNullException(nameof(drawingObjectParameter))).CloneParameter() as CircleParameter
                    ?? throw new System.ArgumentException("Expected a CircleParameter.", nameof(drawingObjectParameter))))
        {
            InitializeComponent();
            DialogHelper.ApplyLocalizedResources(this, "uccircleinputcontrol");
            SetButtonEvents(ucButtonsControl);
        }

        private void UcDrawingInputControlBase_Loaded(object sender, RoutedEventArgs e)
        {
            DataContext = this;
            FocusControl(txtCenterPointX, DispatcherPriority.Render);
        }
    }
}
