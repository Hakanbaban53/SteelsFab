using Avalonia.Controls;
using Avalonia.Interactivity;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.DrawingDialogs.DrawingInputControls.Base;

namespace SteelsCAM.CadCam.DrawingDialogs
{
    public partial class UcDrawPointInputControl : UcPointInputControlBase
    {
        public UcDrawPointInputControl() : this(CommandEnums.CommandStatusExtended.Step1)
        {
        }

        public UcDrawPointInputControl(CommandEnums.CommandStatusExtended commandStatusExtended_0)
        {
            InitializeComponent();
            SetLanguangeDictionary();
            InitializeDrawingInputControl(commandStatusExtended_0);
        }

        private void UcDrawingInputControlBase_Loaded(object sender, RoutedEventArgs e)
        {
            DataContext = this;
            txtCenterPointX.Focus();
        }

        private void txtCenterPointX_LostFocus(object sender, RoutedEventArgs e)
        {
            OnCenterPointXLostFocus(txtCenterPointX);
        }

        private void txtCenterPointY_LostFocus(object sender, RoutedEventArgs e)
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

        public override void OnKeyDown(CommandEnums.CommandStatusExtended commandStatus, UnitPoint mousePoint, IDrawObject drawingObject, Avalonia.Input.Key key)
        {
            if (key != Avalonia.Input.Key.Enter || (commandStatus != CommandEnums.CommandStatusExtended.None && commandStatus != CommandEnums.CommandStatusExtended.Step1))
            {
                return;
            }
            Control focusedElement = GetFocusedElement();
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

        public override void OnCompleteAndRepeateNew(CommandEnums.CommandStatusExtended commandStatus)
        {
            InitializeProperties();
            UpdateControl(commandStatus);
        }

        public override UnitPoint GetMousePoint(CommandEnums.CommandStatusExtended commandStatus, UnitPoint mousePoint, IDrawObject drawingObject)
        {
            if (commandStatus == CommandEnums.CommandStatusExtended.None || commandStatus == CommandEnums.CommandStatusExtended.Step1)
            {
                CenterPoint.SetPoint(mousePoint.XWhole, mousePoint.YWhole);
                mousePoint = CenterPoint.Point;
            }
            SelectAllText(GetFocusedElement());
            return mousePoint;
        }

        public override bool CanStartOnKeyDown()
        {
            if (CenterPoint.Status.XStatus != CommandEnums.InputPropertyStatus.Locked && CenterPoint.Status.YStatus != CommandEnums.InputPropertyStatus.Locked)
            {
                return false;
            }
            return true;
        }

        protected override void UpdateControl(CommandEnums.CommandStatusExtended commandStatus)
        {
            method_0(bool_1: true);
        }

        private void method_0(bool bool_1)
        {
            txtCenterPointX.IsEnabled = bool_1;
            txtCenterPointY.IsEnabled = bool_1;
        }
    }
}
