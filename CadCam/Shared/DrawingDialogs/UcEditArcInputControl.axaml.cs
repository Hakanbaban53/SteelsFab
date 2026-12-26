using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.DrawingDialogs.DrawingInputControls.Base;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using Avalonia.Controls;
using Avalonia.Interactivity;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.Shared.DrawingDialogs
{
    internal partial class UcEditArcInputControl : UcArcInputControlBase
    {
        private CommandEnums.CommandStatusExtended CommandStatus { get; set; }

        public UcEditArcInputControl() : this(CommandEnums.CommandStatusExtended.Step1)
        {
        }

        public UcEditArcInputControl(CommandEnums.CommandStatusExtended commandStatusExtended)
        {
            InitializeComponent();
            SetLanguangeDictionary();
            InitializeDrawingInputControl(commandStatusExtended);
        }

        private void UcDrawingInputControlBase_Loaded(object sender, RoutedEventArgs e)
        {
            DataContext = this;
            TextBox field = CommandStatus == CommandEnums.CommandStatusExtended.Step2 ? txtRadius
                : CommandStatus == CommandEnums.CommandStatusExtended.Step3 ? txtStartAngle
                : CommandStatus == CommandEnums.CommandStatusExtended.Step4 ? txtEndAngle
                : txtCenterPointX;
            _ = field.Focus();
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

        private void TxtStartAngleLostFocus(object sender, RoutedEventArgs e)
        {
            OnStartAngleLostFocus(txtStartAngle);
        }

        private void TxtEndAngleLostFocus(object sender, RoutedEventArgs e)
        {
            OnEndAngleLostFocus(txtEndAngle);
        }

        protected override void InitializeDrawingInputControl(CommandEnums.CommandStatusExtended commandStatus)
        {
            InitializeProperties();
            UpdateControl(commandStatus);
        }

        protected override void InitializeProperties()
        {
            CreateOrResetProperties(txtCenterPointX, txtCenterPointY, txtRadius, txtStartAngle, txtEndAngle);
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
                        if (otherFocusedElement != null && otherFocusedElement.Equals(txtRadius))
                        {
                            MoveFocus(txtRadius, txtStartAngle, CanMoveFocusFromRadius(txtRadius));
                        }
                        break;
                    }
                case CommandEnums.CommandStatusExtended.Step3:
                    {
                        Control? secondFocusedElement = GetFocusedElement();
                        if (secondFocusedElement != null && secondFocusedElement.Equals(txtStartAngle))
                        {
                            MoveFocus(txtStartAngle, txtEndAngle, CanMoveFocusFromStartAngle(txtStartAngle));
                        }
                        break;
                    }
                case CommandEnums.CommandStatusExtended.Step4:
                    {
                        Control? focusedElement = GetFocusedElement();
                        if (focusedElement != null && focusedElement.Equals(txtEndAngle))
                        {
                            OnEndAngleLostFocus(txtEndAngle);
                        }
                        break;
                    }
                case CommandEnums.CommandStatusExtended.None:
                case CommandEnums.CommandStatusExtended.Select:
                case CommandEnums.CommandStatusExtended.OperationFailed:
                case CommandEnums.CommandStatusExtended.EditProperty:
                case CommandEnums.CommandStatusExtended.Step1:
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
            if (drawingObject == null)
            {
                return mousePoint;
            }
            if (drawingObject.ShapeParam is not ArcParameter arcParameter)
            {
                return mousePoint;
            }
            switch (commandStatus)
            {
                case CommandEnums.CommandStatusExtended.Step2:
                    if (Radius.Status == CommandEnums.InputPropertyStatus.Locked)
                    {
                        mousePoint = HitUtil.LineEndpointFloating(CenterPoint.Point, ConversionHelper.DegressToRadians(LineHelper.LineAngle(CenterPoint.Point, mousePoint)), Radius.Value, roundToWhole: false);
                    }
                    else
                    {
                        Radius.SetValue(arcParameter.Radius);
                    }
                    break;
                case CommandEnums.CommandStatusExtended.Step3:
                    Radius.SetValue(arcParameter.Radius);
                    if (StartAngle.Status == CommandEnums.InputPropertyStatus.Locked)
                    {
                        mousePoint = HitUtil.LineEndpointFloating(CenterPoint.Point, ConversionHelper.DegressToRadians(StartAngle.Value), Radius.Value, roundToWhole: false);
                        break;
                    }
                    StartAngle.SetValue(arcParameter.StartAngle);
                    mousePoint = HitUtil.LineEndpointFloating(CenterPoint.Point, ConversionHelper.DegressToRadians(LineHelper.LineAngle(CenterPoint.Point, mousePoint)), Radius.Value, roundToWhole: false);
                    break;
                case CommandEnums.CommandStatusExtended.Step4:
                    Radius.SetValue(arcParameter.Radius);
                    if (EndAngle.Status == CommandEnums.InputPropertyStatus.Locked)
                    {
                        mousePoint = HitUtil.LineEndpointFloating(CenterPoint.Point, ConversionHelper.DegressToRadians(EndAngle.Value), Radius.Value, roundToWhole: false);
                        break;
                    }
                    EndAngle.SetValue(arcParameter.EndAngle);
                    mousePoint = HitUtil.LineEndpointFloating(CenterPoint.Point, ConversionHelper.DegressToRadians(LineHelper.LineAngle(CenterPoint.Point, mousePoint)), Radius.Value, roundToWhole: false);
                    break;
                case CommandEnums.CommandStatusExtended.None:
                case CommandEnums.CommandStatusExtended.Select:
                case CommandEnums.CommandStatusExtended.OperationFailed:
                case CommandEnums.CommandStatusExtended.EditProperty:
                case CommandEnums.CommandStatusExtended.Step1:
                default:
                    break;
            }
            SelectAllText(GetFocusedElement());
            return mousePoint;
        }

        public override bool CanCompleteOnKeyDown()
        {
            return Radius.Status == CommandEnums.InputPropertyStatus.Locked || StartAngle.Status == CommandEnums.InputPropertyStatus.Locked || EndAngle.Status == CommandEnums.InputPropertyStatus.Locked;
        }

        protected override void UpdateControl(CommandEnums.CommandStatusExtended commandStatus)
        {
            SetInputsEnabled(isEnabled: true);
            SetInputsVisible(false);
            switch (commandStatus)
            {
                case CommandEnums.CommandStatusExtended.Step2:
                    SetControlsVisibility(true, txtRadius);
                    EnableDisableControls(false, txtCenterPointX, txtCenterPointY);
                    SetFocus(txtRadius);
                    break;
                case CommandEnums.CommandStatusExtended.Step3:
                    SetControlsVisibility(true, txtStartAngle);
                    EnableDisableControls(false, txtCenterPointX, txtCenterPointY, txtRadius);
                    SetFocus(txtStartAngle);
                    break;
                case CommandEnums.CommandStatusExtended.Step4:
                    SetControlsVisibility(true, txtEndAngle);
                    EnableDisableControls(false, txtCenterPointX, txtCenterPointY, txtRadius, txtStartAngle);
                    SetFocus(txtEndAngle);
                    break;
                case CommandEnums.CommandStatusExtended.None:
                case CommandEnums.CommandStatusExtended.Select:
                case CommandEnums.CommandStatusExtended.OperationFailed:
                case CommandEnums.CommandStatusExtended.EditProperty:
                case CommandEnums.CommandStatusExtended.Step1:
                default:
                    break;
            }
        }

        private void SetInputsVisible(bool visible)
        {
            txtCenterPointX.IsVisible = visible;
            txtCenterPointY.IsVisible = visible;
            txtRadius.IsVisible = visible;
            txtStartAngle.IsVisible = visible;
            txtEndAngle.IsVisible = visible;
            IsVisible = visible;
        }

        private void SetInputsEnabled(bool isEnabled)
        {
            txtCenterPointX.IsEnabled = isEnabled;
            txtCenterPointY.IsEnabled = isEnabled;
            txtRadius.IsEnabled = isEnabled;
            txtStartAngle.IsEnabled = isEnabled;
            txtEndAngle.IsEnabled = isEnabled;
        }

    }
}
