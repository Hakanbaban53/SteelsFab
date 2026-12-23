using Avalonia.Controls;
using Avalonia.Interactivity;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.DrawingDialogs.DrawingInputControls.Base;
using SteelsCAM.CadCam.Shared.Commands;

namespace SteelsCAM.CadCam.DrawingDialogs
{
    public partial class UcEditCircleInputControl : UcCircleInputControlBase
    {
        public UcEditCircleInputControl() : this(CommandEnums.CommandStatusExtended.Step1)
        {
        }

        public UcEditCircleInputControl(CommandEnums.CommandStatusExtended commandStatusExtended0)
        {
            InitializeComponent();
            SetLanguangeDictionary();
            InitializeDrawingInputControl(commandStatusExtended0);
        }

        private void UcDrawingInputControlBase_Loaded(object sender, RoutedEventArgs e)
        {
            DataContext = this;
            _ = txtDiameter.Focus();
        }

        private void TxtCenterPointXLostFocus(object sender, RoutedEventArgs e)
        {
            OnCenterPointXLostFocus(txtCenterPointX);
        }

        private void TxtCenterPointYLostFocus(object sender, RoutedEventArgs e)
        {
            OnCenterPointYLostFocus(txtCenterPointY);
        }

        private void TxtRadiusLostFocus(object sender, RoutedEventArgs e)
        {
            OnRadiusLostFocus(txtRadius);
        }

        private void TxtDiameterLostFocus(object sender, RoutedEventArgs e)
        {
            OnDiameterLostFocus(txtDiameter);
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
            if (Radius == null)
            {
                Radius = new DoubleProperty(txtRadius);
            }
            else
            {
                Radius.ResetStatus();
            }
            if (Diameter == null)
            {
                Diameter = new DoubleProperty(txtDiameter);
            }
            else
            {
                Diameter.ResetStatus();
            }
        }

        public override void OnKeyDown(CommandEnums.CommandStatusExtended commandStatus, UnitPoint mousePoint, IDrawObject? drawingObject, Avalonia.Input.Key key)
        {
            if (key != Avalonia.Input.Key.Enter || commandStatus != CommandEnums.CommandStatusExtended.Step2)
            {
                return;
            }
            Control? focusedElement = GetFocusedElement();
            if (focusedElement != null)
            {
                if (focusedElement.Equals(txtDiameter))
                {
                    MoveFocus(txtDiameter, txtRadius, CanMoveFocusFromDiameter(txtDiameter));
                }
                else if (focusedElement.Equals(txtRadius))
                {
                    OnRadiusLostFocus(txtRadius);
                }
            }
        }

        public override void OnMouseLeftButtonDown(CommandEnums.CommandStatusExtended commandStatus, UnitPoint mousePoint, IDrawObject? drawingObject)
        {
            CenterPoint.SetPoint(mousePoint.X, mousePoint.Y);
            UpdateControl(commandStatus);
        }

        public override UnitPoint GetMousePoint(CommandEnums.CommandStatusExtended commandStatus, UnitPoint mousePoint, IDrawObject? drawingObject)
        {
            switch (commandStatus)
            {
                case CommandEnums.CommandStatusExtended.Step2:
                    if (drawingObject == null)
                    {
                        return mousePoint;
                    }
                    if (drawingObject.ShapeParam is not CircleParameter circleParameter)
                    {
                        return mousePoint;
                    }
                    if (Radius.Status == CommandEnums.InputPropertyStatus.Locked)
                    {
                        mousePoint = HitUtil.LineEndpointFloating(CenterPoint.Point, ConversionHelper.DegressToRadians(LineHelper.LineAngle(CenterPoint.Point, mousePoint)), Radius.Value, bool0: false);
                        break;
                    }
                    Radius.SetValue(circleParameter.Radius);
                    Diameter.SetValue(Radius.Value * 2.0);
                    break;
                case CommandEnums.CommandStatusExtended.None:
                case CommandEnums.CommandStatusExtended.Step1:
                    CenterPoint.SetPoint(mousePoint.X, mousePoint.Y);
                    mousePoint = CenterPoint.Point;
                    break;
                case CommandEnums.CommandStatusExtended.Select:
                case CommandEnums.CommandStatusExtended.OperationFailed:
                case CommandEnums.CommandStatusExtended.EditProperty:
                case CommandEnums.CommandStatusExtended.Step3:
                case CommandEnums.CommandStatusExtended.Step4:
                default:
                    break;
            }
            SelectAllText(GetFocusedElement());
            return mousePoint;
        }

        public override bool CanCompleteOnKeyDown()
        {
            return Radius.Status == CommandEnums.InputPropertyStatus.Locked || Diameter.Status == CommandEnums.InputPropertyStatus.Locked;
        }

        protected override void UpdateControl(CommandEnums.CommandStatusExtended commandStatus)
        {
            Method0(false);
            if (commandStatus == CommandEnums.CommandStatusExtended.Step2)
            {
                SetControlsVisibility(true, txtDiameter, txtRadius);
                EnableDisableControls(false, txtCenterPointX, txtCenterPointY);
                SetFocus(txtDiameter);
            }
        }

        private void Method0(bool visible)
        {
            txtCenterPointX.IsVisible = visible;
            txtCenterPointY.IsVisible = visible;
            txtRadius.IsVisible = visible;
            txtDiameter.IsVisible = visible;
            IsVisible = visible;
        }
    }
}
