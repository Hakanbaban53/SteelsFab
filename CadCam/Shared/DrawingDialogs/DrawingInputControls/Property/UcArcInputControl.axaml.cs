using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.DrawingDialogs.DrawingInputControls.Base;
using Avalonia.Interactivity;
using Avalonia.Threading;
using SteelsFab.CadCam.CAD.Input.InputParamClasses;

namespace SteelsFab.CadCam.Shared.DrawingDialogs.DrawingInputControls.Property
{
    internal partial class UcArcInputControl : UcDrawingPropertyInputControlBase
    {
        public new ArcInputParameter InputParameter => (ArcInputParameter)base.InputParameter!;

        public UcArcInputControl() : this(new ArcInputParameter(), CommonEnums.EShape.Arc)
        {
        }

        public UcArcInputControl(ArcInputParameter drawingObjectParameter, CommonEnums.EShape shapeType)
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
