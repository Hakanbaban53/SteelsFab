using Avalonia.Interactivity;
using Avalonia.Threading;
using SteelsCAM.CadCam.DrawingHelperForms.InputParamClasses;
using SteelsCAM.CadCam.DrawingDialogs.DrawingInputControls.Base;

namespace SteelsCAM.CadCam.DrawingDialogs
{
    public partial class UcCircleInputControl : UcDrawingPropertyInputControlBase
    {
        public UcCircleInputControl() : this(new CircleInputParameter())
        {
        }

        public UcCircleInputControl(CircleInputParameter drawingObjectParameter)
            : base(drawingObjectParameter)
        {
            InitializeComponent();
            DialogHelper.ApplyLocalizedResources(this, "uccircleinputcontrol");
            ShapeType = CommonEnums.eShape.Circle;
        }

        private void UcDrawingInputControlBase_Loaded(object sender, RoutedEventArgs e)
        {
            DataContext = this;
            FocusControl(txtCenterPointX, DispatcherPriority.Render);
        }
    }
}
