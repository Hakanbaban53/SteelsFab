using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.DrawingDialogs.DrawingInputControls.Base;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Interactivity;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.Shared.DrawingDialogs.DrawingInputControls
{
    internal partial class UcRotateInputControl : UcRotateInputControlBase
    {
        private Func<Task>? enterAngleAsync;

        public UcRotateInputControl()
        {
            InitializeComponent();
            SetLanguangeDictionary();
            InitializeDrawingInputControl(CommandEnums.CommandStatusExtended.Step1);
        }

        private void UcDrawingInputControlBase_Loaded(object sender, RoutedEventArgs e)
        {
            DataContext = this;
            FocusInput();
        }

        private void TxtReferencePointXLostFocus(object sender, RoutedEventArgs e)
        {
            OnReferencePointXLostFocus(txtReferencePointX);
        }

        private void TxtReferencePointYLostFocus(object sender, RoutedEventArgs e)
        {
            OnReferencePointYLostFocus(txtReferencePointY);
        }

        private void TxtAngleLostFocus(object sender, RoutedEventArgs e)
        {
            OnAngleLostFocus(txtAngle);
        }

        internal void UseTouchAngleInput(Func<Task> action)
        {
            enterAngleAsync = action;
        }

        internal override void FocusInput()
        {
            if (enterAngleAsync == null)
            {
                base.FocusInput();
            }
        }

        private async void EnterAngle_Click(object sender, RoutedEventArgs e)
        {
            if (enterAngleAsync is { } action)
            {
                await action().ConfigureAwait(true);
            }
        }

        protected override void InitializeDrawingInputControl(CommandEnums.CommandStatusExtended commandStatus)
        {
            InitializeProperties();
            UpdateControl(commandStatus);
        }

        protected override void InitializeProperties()
        {
            CreateOrResetProperties(txtReferencePointX, txtReferencePointY, txtAngle);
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
                        if (otherFocusedElement != null && otherFocusedElement.Equals(txtAngle))
                        {
                            OnAngleLostFocus(txtAngle);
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
                                MoveFocus(txtReferencePointY, txtAngle);
                                ReferencePoint.SetPointYStatus(CommandEnums.InputPropertyStatus.Locked);
                            }
                        }
                        else if (focusedElement.Equals(txtReferencePointY))
                        {
                            MoveFocus(txtReferencePointY, txtAngle, CanMoveFocusFromReferencePointY(txtReferencePointY));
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
                    if (Angle.Status == CommandEnums.InputPropertyStatus.Locked)
                    {
                        // A typed angle defines a direction even when the pointer is still on the
                        // pivot. A zero-length guide would otherwise silently apply zero degrees.
                        double guideLength = Math.Max(1, PointHelper.Distance(ReferencePoint.Point, mousePoint));
                        mousePoint = HitUtil.LineEndpointFloating(ReferencePoint.Point, ConversionHelper.DegressToRadians(Angle.Value), guideLength, roundToWhole: false);
                    }
                    else
                    {
                        Angle.SetValue(LineHelper.LineAngle(ReferencePoint.Point, mousePoint).Round(0));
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
            return Angle.Status == CommandEnums.InputPropertyStatus.Locked;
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
                    if (enterAngleAsync == null)
                    {
                        SetFocus(txtAngle);
                    }
                    else
                    {
                        txtAngle.IsVisible = false;
                        enterAngle.IsVisible = true;
                    }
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
            txtAngle.IsVisible = visible;
            enterAngle.IsVisible = false;
            IsVisible = visible;
        }

        private void SetInputsEnabled(bool isEnabled)
        {
            txtReferencePointX.IsEnabled = isEnabled;
            txtReferencePointY.IsEnabled = isEnabled;
            txtAngle.IsEnabled = isEnabled;
        }
    }
}
