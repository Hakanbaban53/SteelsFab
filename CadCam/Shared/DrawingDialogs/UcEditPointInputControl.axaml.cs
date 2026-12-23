using Avalonia.Controls;
using Avalonia.Interactivity;
using SteelsCAM.CadCam.DrawingDialogs.DrawingInputControls.Base;
using SteelsCAM.CadCam.Shared.Commands;

namespace SteelsCAM.CadCam.DrawingDialogs
{
    public partial class UcEditPointInputControl : UcPointInputControlBase
    {
        public UcEditPointInputControl() : this(CommandEnums.CommandStatusExtended.Step1)
        {
        }

        public UcEditPointInputControl(CommandEnums.CommandStatusExtended commandStatusExtended0)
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
            if (CenterPoint == null)
            {
                CenterPoint = new UnitPointProperty(txtCenterPointX, txtCenterPointY);
            }
            else
            {
                CenterPoint.ResetStatus();
            }
        }

        public override bool CanCompleteOnKeyDown()
        {
            return CenterPoint.Status.XStatus == CommandEnums.InputPropertyStatus.Locked || CenterPoint.Status.YStatus == CommandEnums.InputPropertyStatus.Locked;
        }

        public override void OnKeyDown(CommandEnums.CommandStatusExtended commandStatus, UnitPoint mousePoint, IDrawObject? drawingObject, Avalonia.Input.Key key)
        {
            if (key != Avalonia.Input.Key.Enter || (commandStatus != CommandEnums.CommandStatusExtended.None && commandStatus != CommandEnums.CommandStatusExtended.Step1))
            {
                return;
            }
            Control? focusedElement = GetFocusedElement();
            if (focusedElement == null)
            {
                return;
            }
            if (focusedElement.Equals(txtCenterPointX))
            {
                MoveFocus(txtCenterPointX, txtCenterPointY, CanMoveFocusFromCenterPointX(txtCenterPointX));
                if (CenterPoint.Status.XStatus == CommandEnums.InputPropertyStatus.Locked)
                {
                    MoveFocus(txtCenterPointY, null);
                    CenterPoint.SetPointYStatus(CommandEnums.InputPropertyStatus.Locked);
                }
            }
            else if (focusedElement.Equals(txtCenterPointY))
            {
                MoveFocus(txtCenterPointY, null);
                if (CenterPoint.Status.YStatus == CommandEnums.InputPropertyStatus.Locked)
                {
                    CenterPoint.SetPointXStatus(CommandEnums.InputPropertyStatus.Locked);
                }
            }
        }

        public override UnitPoint GetMousePoint(CommandEnums.CommandStatusExtended commandStatus, UnitPoint mousePoint, IDrawObject? drawingObject)
        {
            if (commandStatus is CommandEnums.CommandStatusExtended.None or CommandEnums.CommandStatusExtended.Step1)
            {
                CenterPoint.SetPoint(mousePoint.X, mousePoint.Y);
                mousePoint = CenterPoint.Point;
            }
            SelectAllText(GetFocusedElement());
            return mousePoint;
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
