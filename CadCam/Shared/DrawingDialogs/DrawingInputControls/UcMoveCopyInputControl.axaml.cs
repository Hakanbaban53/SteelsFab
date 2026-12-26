using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.DrawingDialogs.DrawingInputControls.Base;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using Avalonia.Controls;
using Avalonia.Interactivity;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.Shared.DrawingDialogs.DrawingInputControls
{
    internal partial class UcMoveCopyInputControl : UcMoveCopyInputControlBase
    {
        public UcMoveCopyInputControl()
        {
            InitializeComponent();
            SetLanguangeDictionary();
            InitializeDrawingInputControl(CommandEnums.CommandStatusExtended.Step1);
        }

        private void UcDrawingInputControlBase_Loaded(object sender, RoutedEventArgs e)
        {
            DataContext = this;
            _ = txtReferencePointX.Focus();
        }

        private void TxtReferencePointXLostFocus(object sender, RoutedEventArgs e)
        {
            OnReferencePointXLostFocus(txtReferencePointX);
        }

        private void TxtReferencePointYLostFocus(object sender, RoutedEventArgs e)
        {
            OnReferencePointYLostFocus(txtReferencePointY);
        }

        private void TxtLengthLostFocus(object sender, RoutedEventArgs e)
        {
            OnLengthLostFocus(txtLength);
        }

        private void TxtAngleLostFocus(object sender, RoutedEventArgs e)
        {
            OnAngleLostFocus(txtAngle);
        }

        protected override void InitializeDrawingInputControl(CommandEnums.CommandStatusExtended commandStatus)
        {
            InitializeProperties();
            UpdateControl(commandStatus);
        }

        protected override void InitializeProperties()
        {
            CreateOrResetProperties(txtReferencePointX, txtReferencePointY, txtLength, txtAngle);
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
                        if (otherFocusedElement != null)
                        {
                            if (otherFocusedElement.Equals(txtLength))
                            {
                                MoveFocus(txtLength, txtAngle, CanMoveFocusFromAngle(txtAngle));
                            }
                            else if (otherFocusedElement.Equals(txtAngle))
                            {
                                MoveFocus(txtAngle, null);
                            }
                        }
                        break;
                    }
                case CommandEnums.CommandStatusExtended.None:
                case CommandEnums.CommandStatusExtended.Step1:
                    {
                        Control? focusedElement = GetFocusedElement();
                        if (focusedElement == null)
                        {
                            break;
                        }
                        if (focusedElement.Equals(txtReferencePointX))
                        {
                            MoveFocus(txtReferencePointX, txtReferencePointY, CanMoveFocusFromReferencePointX(txtReferencePointX));
                            if (ReferencePoint.Status.XStatus == CommandEnums.InputPropertyStatus.Locked)
                            {
                                MoveFocus(txtReferencePointY, txtLength);
                                ReferencePoint.SetPointYStatus(CommandEnums.InputPropertyStatus.Locked);
                            }
                        }
                        else if (focusedElement.Equals(txtReferencePointY))
                        {
                            MoveFocus(txtReferencePointY, txtLength, CanMoveFocusFromReferencePointY(txtReferencePointY));
                            if (ReferencePoint.Status.YStatus == CommandEnums.InputPropertyStatus.Locked)
                            {
                                ReferencePoint.SetPointXStatus(CommandEnums.InputPropertyStatus.Locked);
                            }
                        }
                        break;
                    }
                case CommandEnums.CommandStatusExtended.Select:
                case CommandEnums.CommandStatusExtended.OperationFailed:
                case CommandEnums.CommandStatusExtended.EditProperty:
                case CommandEnums.CommandStatusExtended.Step3:
                case CommandEnums.CommandStatusExtended.Step4:
                default:
                    break;
            }
        }

        public override void OnMouseLeftButtonDown(CommandEnums.CommandStatusExtended commandStatus, UnitPoint mousePoint, IDrawObject? drawingObject)
        {
            ReferencePoint.SetPoint(mousePoint.X, mousePoint.Y);
            UpdateControl(commandStatus);
        }

        public override void OnCompleteAndRepeate(CommandEnums.CommandStatusExtended commandStatus)
        {
            InitializeProperties();
            UpdateControl(commandStatus);
        }

        public override UnitPoint GetMousePoint(CommandEnums.CommandStatusExtended commandStatus, UnitPoint mousePoint, IDrawObject? drawingObject)
        {
            switch (commandStatus)
            {
                case CommandEnums.CommandStatusExtended.Step2:
                    if (Length.Status == CommandEnums.InputPropertyStatus.Locked && Angle.Status == CommandEnums.InputPropertyStatus.Locked)
                    {
                        mousePoint = HitUtil.LineEndpointFloating(ReferencePoint.Point, ConversionHelper.DegressToRadians(Angle.Value), Length.Value, roundToWhole: false);
                    }
                    else if (Length.Status == CommandEnums.InputPropertyStatus.Locked && Angle.Status == CommandEnums.InputPropertyStatus.Unlocked)
                    {
                        Angle.SetValue(LineHelper.LineAngle(ReferencePoint.Point, mousePoint));
                        mousePoint = HitUtil.LineEndpointFloating(ReferencePoint.Point, ConversionHelper.DegressToRadians(Angle.Value), Length.Value, roundToWhole: false);
                    }
                    else if (Length.Status == CommandEnums.InputPropertyStatus.Unlocked && Angle.Status == CommandEnums.InputPropertyStatus.Locked)
                    {
                        Length.SetValue(PointHelper.Distance(ReferencePoint.Point, mousePoint));
                        mousePoint = HitUtil.LineEndpointFloating(ReferencePoint.Point, ConversionHelper.DegressToRadians(Angle.Value), Length.Value, roundToWhole: false);
                    }
                    else
                    {
                        Length.SetValue(PointHelper.Distance(ReferencePoint.Point, mousePoint));
                        Angle.SetValue(LineHelper.LineAngle(ReferencePoint.Point, mousePoint));
                    }
                    break;
                case CommandEnums.CommandStatusExtended.None:
                case CommandEnums.CommandStatusExtended.Step1:
                    ReferencePoint.SetPoint(mousePoint.X, mousePoint.Y);
                    mousePoint = ReferencePoint.Point;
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

        public override bool CanStartOnKeyDown()
        {
            return ReferencePoint.Status.XStatus == CommandEnums.InputPropertyStatus.Locked || ReferencePoint.Status.YStatus == CommandEnums.InputPropertyStatus.Locked;
        }

        public override bool CanCompleteOnKeyDown()
        {
            return Length.Status == CommandEnums.InputPropertyStatus.Locked || Angle.Status == CommandEnums.InputPropertyStatus.Locked;
        }

        protected override void UpdateControl(CommandEnums.CommandStatusExtended commandStatus)
        {
            SetInputsEnabled(isEnabled: true);
            SetInputsVisible(false);
            switch (commandStatus)
            {
                case CommandEnums.CommandStatusExtended.Step1:
                    SetControlsVisibility(true, txtReferencePointX, txtReferencePointY);
                    SetFocus(txtReferencePointX);
                    break;
                case CommandEnums.CommandStatusExtended.Step2:
                    SetInputsVisible(true);
                    EnableDisableControls(false, txtReferencePointX, txtReferencePointY);
                    SetFocus(txtLength);
                    break;
                case CommandEnums.CommandStatusExtended.None:
                case CommandEnums.CommandStatusExtended.Select:
                case CommandEnums.CommandStatusExtended.OperationFailed:
                case CommandEnums.CommandStatusExtended.EditProperty:
                case CommandEnums.CommandStatusExtended.Step3:
                case CommandEnums.CommandStatusExtended.Step4:
                default:
                    break;
            }
        }

        private void SetInputsVisible(bool visible)
        {
            txtReferencePointX.IsVisible = visible;
            txtReferencePointY.IsVisible = visible;
            txtLength.IsVisible = visible;
            txtAngle.IsVisible = visible;
            IsVisible = visible;
        }

        private void SetInputsEnabled(bool isEnabled)
        {
            txtReferencePointX.IsEnabled = isEnabled;
            txtReferencePointY.IsEnabled = isEnabled;
            txtLength.IsEnabled = isEnabled;
            txtAngle.IsEnabled = isEnabled;
        }

    }
}
