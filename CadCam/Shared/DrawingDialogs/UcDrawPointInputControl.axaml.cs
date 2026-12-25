using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.DrawingDialogs.DrawingInputControls.Base;
using Avalonia.Interactivity;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.Shared.DrawingDialogs
{
    internal partial class UcDrawPointInputControl : UcPointInputControlBase
    {
        public UcDrawPointInputControl() : this(CommandEnums.CommandStatusExtended.Step1)
        {
        }

        public UcDrawPointInputControl(CommandEnums.CommandStatusExtended commandStatusExtended0)
        {
            InitializeComponent();
            SetLanguangeDictionary();
            InitializeDrawingInputControl(commandStatusExtended0);
        }

        private void UcDrawingInputControlBase_Loaded(object sender, RoutedEventArgs e)
        {
            DataContext = this;
            _ = txtCenterPointX.Focus();
        }

        private void TxtCenterPointXLostFocus(object sender, RoutedEventArgs e)
        {
            OnCenterPointXLostFocus(txtCenterPointX);
        }

        private void TxtCenterPointYLostFocus(object sender, RoutedEventArgs e)
        {
            OnCenterPointYLostFocus(txtCenterPointY);
        }

        protected override void InitializeDrawingInputControl(CommandEnums.CommandStatusExtended commandStatus)
        {
            InitializeProperties();
            UpdateControl(commandStatus);
        }

        protected override void InitializeProperties()
        {
            CreateOrResetProperties(txtCenterPointX, txtCenterPointY);
        }

        public override void OnKeyDown(CommandEnums.CommandStatusExtended commandStatus, UnitPoint mousePoint, IDrawObject? drawingObject, Avalonia.Input.Key key)
        {
            AdvancePointFocus(commandStatus, key, txtCenterPointX, txtCenterPointY);
        }

        public override void OnCompleteAndRepeateNew(CommandEnums.CommandStatusExtended commandStatus)
        {
            InitializeProperties();
            UpdateControl(commandStatus);
        }

        public override UnitPoint GetMousePoint(CommandEnums.CommandStatusExtended commandStatus, UnitPoint mousePoint, IDrawObject? drawingObject)
        {
            if (commandStatus is CommandEnums.CommandStatusExtended.None or CommandEnums.CommandStatusExtended.Step1)
            {
                CenterPoint.SetPoint(mousePoint.XWhole, mousePoint.YWhole);
                mousePoint = CenterPoint.Point;
            }
            SelectAllText(GetFocusedElement());
            return mousePoint;
        }

        public override bool CanStartOnKeyDown()
        {
            return CenterPoint.Status.XStatus == CommandEnums.InputPropertyStatus.Locked || CenterPoint.Status.YStatus == CommandEnums.InputPropertyStatus.Locked;
        }

        protected override void UpdateControl(CommandEnums.CommandStatusExtended commandStatus)
        {
            Method0(bool_1: true);
        }

        private void Method0(bool bool_1)
        {
            txtCenterPointX.IsEnabled = bool_1;
            txtCenterPointY.IsEnabled = bool_1;
        }
    }
}
