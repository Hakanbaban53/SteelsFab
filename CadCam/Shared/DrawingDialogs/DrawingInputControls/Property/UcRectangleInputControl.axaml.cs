using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.DrawingDialogs.DrawingInputControls.Base;
using Avalonia.Interactivity;
using Avalonia.Threading;
using SteelsFab.CadCam.CAD.Input.InputParamClasses;

namespace SteelsFab.CadCam.Shared.DrawingDialogs.DrawingInputControls.Property
{
    internal partial class UcRectangleInputControl : UcDrawingPropertyInputControlBase
    {
        public new RectangleInputParameter InputParameter => (RectangleInputParameter)base.InputParameter!;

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
