using Avalonia.Interactivity;
using Avalonia.Threading;
using SteelsCAM.CadCam.DrawingHelperForms.InputParamClasses;
using SteelsCAM.CadCam.DrawingDialogs.DrawingInputControls.Base;

namespace SteelsCAM.CadCam.DrawingDialogs.DrawingInputControls.Property
{
    public partial class UcArcInputControl : UcDrawingPropertyInputControlBase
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
