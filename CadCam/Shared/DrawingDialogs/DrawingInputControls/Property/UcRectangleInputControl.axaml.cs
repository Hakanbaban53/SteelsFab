using SteelsCAM.CadCam.Shared.Core;
using SteelsCAM.CadCam.Shared.DrawingDialogs.DrawingInputControls.Base;
using Avalonia.Interactivity;
using Avalonia.Threading;
using SteelsCAM.CadCam.CAD.Input.InputParamClasses;

namespace SteelsCAM.CadCam.Shared.DrawingDialogs.DrawingInputControls.Property
{
    internal partial class UcRectangleInputControl : UcDrawingPropertyInputControlBase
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
            ShapeType = CommonEnums.EShape.Rectangle;
        }

        private void UcDrawingInputControlBase_Loaded(object sender, RoutedEventArgs e)
        {
            DataContext = this;
            FocusControl(txtStartPointX, DispatcherPriority.Render);
        }
    }
}
