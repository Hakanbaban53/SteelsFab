using System;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Input.TextInput;
using Avalonia.Interactivity;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.DrawingDialogs.DrawingInputControls.Base;
using SteelsCAM.CadCam.Shared.Commands;

namespace SteelsCAM.CadCam.DrawingDialogs.DrawingInputControls
{
    public partial class UcRotateInputControl : UcRotateInputControlBase
    {
        private Func<Task>? enterAngleAsync;

        public UcRotateInputControl() : this(CommandEnums.CommandStatusExtended.Step1)
        {
        }

        public UcRotateInputControl(CommandEnums.CommandStatusExtended commandStatusExtended0)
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
            IsHitTestVisible = true;
            TextInputOptions.SetContentType(txtReferencePointX, TextInputContentType.Number);
            TextInputOptions.SetContentType(txtReferencePointY, TextInputContentType.Number);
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
                await action().ConfigureAwait(false);
            }
        }

        protected override void InitializeDrawingInputControl(CommandEnums.CommandStatusExtended commandStatus)
        {
            InitializeProperties();
            UpdateControl(commandStatus);
        }

        protected override void InitializeProperties()
        {
            if (ReferencePoint == null)
            {
                ReferencePoint = new UnitPointProperty(txtReferencePointX, txtReferencePointY);
            }
            else
            {
                ReferencePoint.ResetStatus();
            }
            if (Angle == null)
            {
                Angle = new DoubleProperty(txtAngle);
            }
            else
            {
                Angle.ResetStatus();
            }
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
                        Control? focusedElement2 = GetFocusedElement();
                        if (focusedElement2 != null && focusedElement2.Equals(txtAngle))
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
                        mousePoint = HitUtil.LineEndpointFloating(ReferencePoint.Point, ConversionHelper.DegressToRadians(Angle.Value), PointHelper.Distance(ReferencePoint.Point, mousePoint), bool0: false);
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
            Method_1(bool_1: true);
            Method0(false);
            switch (commandStatus)
            {
                case CommandEnums.CommandStatusExtended.Step1:
                    SetControlsVisibility(true, txtReferencePointX, txtReferencePointY);
                    SetFocus(txtReferencePointX);
                    break;
                case CommandEnums.CommandStatusExtended.Step2:
                    Method0(true);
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

        private void Method0(bool visible)
        {
            txtReferencePointX.IsVisible = visible;
            txtReferencePointY.IsVisible = visible;
            txtAngle.IsVisible = visible;
            enterAngle.IsVisible = false;
            IsVisible = visible;
        }

        private void Method_1(bool bool_1)
        {
            txtReferencePointX.IsEnabled = bool_1;
            txtReferencePointY.IsEnabled = bool_1;
            txtAngle.IsEnabled = bool_1;
        }
    }
}
