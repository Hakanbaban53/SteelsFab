using SteelsCAM.CadCam.Shared.Core;
using SteelsCAM.CadCam.Shared.DrawingDialogs.DrawingInputControls.Base;
using Avalonia.Interactivity;
using Avalonia.Threading;
using SteelsCAM.CadCam.CAD.Input.InputParamClasses;

namespace SteelsCAM.CadCam.Shared.DrawingDialogs.DrawingInputControls.Property
{
    internal partial class UcArcInputControl : UcDrawingPropertyInputControlBase
    {
        public UcArcInputControl() : this(new ArcInputParameter(), CommonEnums.eShape.Arc)
        {
        }

        public UcArcInputControl(ArcInputParameter drawingObjectParameter, CommonEnums.eShape shapeType)
            : base(drawingObjectParameter)
        {
            InitializeComponent();
            DialogHelper.ApplyLocalizedResources(this, "ucarcinputcontrol");
            ShapeType = shapeType;
        }

        private void UcDrawingInputControlBase_Loaded(object sender, RoutedEventArgs e)
        {
            DataContext = this;
            FocusControl(txtCenterPointX, DispatcherPriority.Render);
        }
    }
}
