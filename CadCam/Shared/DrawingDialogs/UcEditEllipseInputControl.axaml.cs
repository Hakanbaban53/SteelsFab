using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.DrawingDialogs.DrawingInputControls.Base;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using Avalonia.Controls;
using Avalonia.Interactivity;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.Shared.DrawingDialogs
{
    internal partial class UcEditEllipseInputControl : UcEllipseInputControlBase
    {
        private CommandEnums.CommandStatusExtended CommandStatus { get; set; }

        public UcEditEllipseInputControl() : this(CommandEnums.CommandStatusExtended.Step1)
        {
        }

        public UcEditEllipseInputControl(CommandEnums.CommandStatusExtended commandStatusExtended)
        {
            InitializeComponent();
            SetLanguangeDictionary();
            InitializeDrawingInputControl(commandStatusExtended);
        }

        private void UcDrawingInputControlBase_Loaded(object sender, RoutedEventArgs e)
        {
            DataContext = this;
            if (CommandStatus == CommandEnums.CommandStatusExtended.Step2)
            {
                _ = txtYRadius.Focus();
            }
            else if (CommandStatus == CommandEnums.CommandStatusExtended.Step3)
            {
                _ = txtXRadius.Focus();
            }
        }

        private void TxtCenterPointXLostFocus(object sender, RoutedEventArgs e)
        {
            OnCenterPointXLostFocus(txtCenterPointX);
        }

        private void TxtCenterPointYLostFocus(object sender, RoutedEventArgs e)
        {
            OnCenterPointYLostFocus(txtCenterPointY);
        }

        private void TxtXRadiusLostFocus(object sender, RoutedEventArgs e)
        {
            OnXRadiusLostFocus(txtXRadius);
        }

        private void TxtYRadiusLostFocus(object sender, RoutedEventArgs e)
        {
            OnYRadiusLostFocus(txtYRadius);
        }

        protected override void InitializeDrawingInputControl(CommandEnums.CommandStatusExtended commandStatus)
        {
            InitializeProperties();
            UpdateControl(commandStatus);
        }

        protected override void InitializeProperties()
        {
            CreateOrResetProperties(txtCenterPointX, txtCenterPointY, txtXRadius, txtYRadius);
        }

        public override void OnKeyDown(CommandEnums.CommandStatusExtended commandStatus, UnitPoint mousePoint, IDrawObject? drawingObject, Avalonia.Input.Key key)
        {
            if (key != Avalonia.Input.Key.Enter)
            {
                return;
            }
            switch (commandStatus)
            {
                case CommandEnums.CommandStatusExtended.Step2:
                    {
                        Control? otherFocusedElement = GetFocusedElement();
                        if (otherFocusedElement != null && otherFocusedElement.Equals(txtYRadius))
                        {
                            MoveFocus(txtYRadius, txtXRadius, CanMoveFocusFromYRadius(txtYRadius));
                        }
                        break;
                    }
                case CommandEnums.CommandStatusExtended.Step3:
                    {
                        Control? focusedElement = GetFocusedElement();
                        if (focusedElement != null && focusedElement.Equals(txtXRadius))
                        {
                            OnXRadiusLostFocus(txtXRadius);
                        }
                        break;
                    }
                case CommandEnums.CommandStatusExtended.None:
                case CommandEnums.CommandStatusExtended.Select:
                case CommandEnums.CommandStatusExtended.OperationFailed:
                case CommandEnums.CommandStatusExtended.EditProperty:
                case CommandEnums.CommandStatusExtended.Step1:
                case CommandEnums.CommandStatusExtended.Step4:
                default:
                    break;
            }
        }

        public override void OnMouseLeftButtonDown(CommandEnums.CommandStatusExtended commandStatus, UnitPoint mousePoint, IDrawObject? drawingObject)
        {
            CommandStatus = commandStatus;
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
                    if (drawingObject.ShapeParam is not EllipseParameter otherEllipseParameter)
                    {
                        return mousePoint;
                    }
                    if (YRadius.Status == CommandEnums.InputPropertyStatus.Locked)
                    {
                        XRadius.SetValue(GetDiameter(PointHelper.Distance(CenterPoint.Point, mousePoint)));
                        mousePoint = HitUtil.LineEndpointFloating(CenterPoint.Point, ConversionHelper.DegressToRadians(LineHelper.LineAngle(CenterPoint.Point, mousePoint)), GetRadius(YRadius.Value), roundToWhole: false);
                    }
                    else
                    {
                        YRadius.SetValue(GetDiameter(otherEllipseParameter.YRadius));
                    }
                    break;
                case CommandEnums.CommandStatusExtended.Step3:
                    if (drawingObject == null)
                    {
                        return mousePoint;
                    }
                    if (drawingObject.ShapeParam is not EllipseParameter ellipseParameter)
                    {
                        return mousePoint;
                    }
                    if (XRadius.Status == CommandEnums.InputPropertyStatus.Locked)
                    {
                        mousePoint = HitUtil.LineEndpointFloating(CenterPoint.Point, ConversionHelper.DegressToRadians(LineHelper.LineAngle(CenterPoint.Point, mousePoint)), GetRadius(XRadius.Value), roundToWhole: false);
                    }
                    else
                    {
                        XRadius.SetValue(GetDiameter(ellipseParameter.XRadius));
                    }
                    break;
                case CommandEnums.CommandStatusExtended.None:
                case CommandEnums.CommandStatusExtended.Select:
                case CommandEnums.CommandStatusExtended.OperationFailed:
                case CommandEnums.CommandStatusExtended.EditProperty:
                case CommandEnums.CommandStatusExtended.Step1:
                case CommandEnums.CommandStatusExtended.Step4:
                default:
                    break;
            }
            SelectAllText(GetFocusedElement());
            return mousePoint;
        }

        public override bool CanCompleteOnKeyDown()
        {
            return XRadius.Status == CommandEnums.InputPropertyStatus.Locked || YRadius.Status == CommandEnums.InputPropertyStatus.Locked;
        }

        protected override void UpdateControl(CommandEnums.CommandStatusExtended commandStatus)
        {
            SetInputsEnabled(isEnabled: true);
            SetInputsVisible(false);
            switch (commandStatus)
            {
                case CommandEnums.CommandStatusExtended.Step2:
                    SetControlsVisibility(true, txtYRadius);
                    EnableDisableControls(false, txtCenterPointX, txtCenterPointY);
                    SetFocus(txtYRadius);
                    break;
                case CommandEnums.CommandStatusExtended.Step3:
                    SetControlsVisibility(true, txtXRadius);
                    EnableDisableControls(false, txtCenterPointX, txtCenterPointY, txtYRadius);
                    SetFocus(txtXRadius);
                    break;
                case CommandEnums.CommandStatusExtended.None:
                case CommandEnums.CommandStatusExtended.Select:
                case CommandEnums.CommandStatusExtended.OperationFailed:
                case CommandEnums.CommandStatusExtended.EditProperty:
                case CommandEnums.CommandStatusExtended.Step1:
                case CommandEnums.CommandStatusExtended.Step4:
                default:
                    break;
            }
        }

        private void SetInputsVisible(bool visible)
        {
            txtCenterPointX.IsVisible = visible;
            txtCenterPointY.IsVisible = visible;
            txtXRadius.IsVisible = visible;
            txtYRadius.IsVisible = visible;
            IsVisible = visible;
        }

        private void SetInputsEnabled(bool isEnabled)
        {
            txtCenterPointX.IsEnabled = isEnabled;
            txtCenterPointY.IsEnabled = isEnabled;
            txtXRadius.IsEnabled = isEnabled;
            txtYRadius.IsEnabled = isEnabled;
        }
    }
}
