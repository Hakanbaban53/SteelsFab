using Avalonia.Interactivity;
using Avalonia.Threading;
using SteelsCAM.CadCam.DrawingHelperForms.InputParamClasses;
using SteelsCAM.CadCam.DrawingDialogs.DrawingInputControls.Base;

namespace SteelsCAM.CadCam.DrawingDialogs.DrawingInputControls.Property
{
    public partial class UcRectangleInputControl : UcDrawingPropertyInputControlBase
    {
        public UcRectangleInputControl()
        {
        }

        public UcRectangleInputControl(RectangleInputParameter drawingObjectParameter)
            : base(drawingObjectParameter)
        {
            InitializeComponent();
            DialogHelper.ApplyLocalizedResources(this, "ucrectangleinputcontrol");
            DataContext = this;
            ShapeType = CommonEnums.eShape.Rectangle;
        }

        private void UcDrawingInputControlBase_Loaded(object sender, RoutedEventArgs e)
        {
            DataContext = this;
            FocusControl(txtStartPointX, DispatcherPriority.Render);
        }
    }
}
