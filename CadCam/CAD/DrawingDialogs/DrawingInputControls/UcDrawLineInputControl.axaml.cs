using Avalonia.Controls;
using Avalonia.Interactivity;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.DrawingDialogs.DrawingInputControls.Base;

namespace SteelsCAM.CadCam.DrawingDialogs.DrawingInputControls
{
    public partial class UcDrawLineInputControl : UcLineInputControlBase
    {
        public UcDrawLineInputControl() : this(CommandEnums.CommandStatusExtended.Step1)
        {
        }

        public UcDrawLineInputControl(CommandEnums.CommandStatusExtended commandStatusExtended_0)
        {
            InitializeComponent();
            SetLanguangeDictionary();
            InitializeDrawingInputControl(CommandEnums.CommandStatusExtended.Step1);
            DataContext = this;
        }

        private void UcDrawingInputControlBase_Loaded(object sender, RoutedEventArgs e)
        {
            txtStartPointX.Focus();
        }

        private void txtStartPointX_LostFocus(object sender, RoutedEventArgs e)
        {
            OnStartPointXLostFocus(txtStartPointX);
        }

        private void txtStartPointY_LostFocus(object sender, RoutedEventArgs e)
        {
            OnStartPointYLostFocus(txtStartPointY);
        }

        private void txtLength_LostFocus(object sender, RoutedEventArgs e)
        {
            OnLengthLostFocus(txtLength);
        }

        private void txtAngle_LostFocus(object sender, RoutedEventArgs e)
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
            if (StartPoint == null)
            {
                StartPoint = new UnitPointProperty(txtStartPointX, txtStartPointY);
            }
            else
            {
                StartPoint.ResetStatus();
            }
            if (Length == null)
            {
                Length = new DoubleProperty(txtLength);
            }
            else
            {
                Length.ResetStatus();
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

        public override void OnKeyDown(CommandEnums.CommandStatusExtended commandStatus, UnitPoint mousePoint, IDrawObject drawingObject, Avalonia.Input.Key key)
        {
            if (key != Avalonia.Input.Key.Enter)
            {
                return;
            }
            switch (commandStatus)
            {
                case CommandEnums.CommandStatusExtended.Step2:
                    {
                        Control focusedElement2 = GetFocusedElement();
                        if (focusedElement2 != null)
                        {
                            if (focusedElement2.Equals(txtLength))
                            {
                                MoveFocus(txtLength, txtAngle, CanMoveFocusFromAngle(txtAngle));
                            }
                            else if (focusedElement2.Equals(txtAngle))
                            {
                                MoveFocus(txtAngle, null);
                            }
                        }
                        break;
                    }
                case CommandEnums.CommandStatusExtended.None:
                case CommandEnums.CommandStatusExtended.Step1:
                    {
                        Control focusedElement = GetFocusedElement();
                        if (focusedElement == null)
                        {
                            break;
                        }
                        if (focusedElement.Equals(txtStartPointX))
                        {
                            MoveFocus(txtStartPointX, txtStartPointY, CanMoveFocusFromStartPointX(txtStartPointX));
                            if (StartPoint.Status.XStatus == CommandEnums.InputPropertyStatus.Locked)
                            {
                                MoveFocus(txtStartPointY, txtLength);
                                StartPoint.SetPointYStatus(CommandEnums.InputPropertyStatus.Locked);
                            }
                        }
                        else if (focusedElement.Equals(txtStartPointY))
                        {
                            MoveFocus(txtStartPointY, txtLength, CanMoveFocusFromStartPointY(txtStartPointY));
                            if (StartPoint.Status.YStatus == CommandEnums.InputPropertyStatus.Locked)
                            {
                                StartPoint.SetPointXStatus(CommandEnums.InputPropertyStatus.Locked);
                            }
                        }
                        break;
                    }
            }
        }

        public override void OnMouseLeftButtonDown(CommandEnums.CommandStatusExtended commandStatus, UnitPoint mousePoint, IDrawObject drawingObject)
        {
            StartPoint.SetPoint(mousePoint.XWhole, mousePoint.YWhole);
            UpdateControl(commandStatus);
        }

        public override void OnCompleteAndRepeate(CommandEnums.CommandStatusExtended commandStatus)
        {
            InitializeProperties();
            UpdateControl(commandStatus);
        }

        public override UnitPoint GetMousePoint(CommandEnums.CommandStatusExtended commandStatus, UnitPoint mousePoint, IDrawObject drawingObject)
        {
            switch (commandStatus)
            {
                case CommandEnums.CommandStatusExtended.Step2:
                    if (drawingObject == null)
                    {
                        return mousePoint;
                    }
                    if (!(drawingObject.ShapeParam is LineParameter lineParameter))
                    {
                        return mousePoint;
                    }
                    if (Length.Status == CommandEnums.InputPropertyStatus.Locked && Angle.Status == CommandEnums.InputPropertyStatus.Locked)
                    {
                        mousePoint = HitUtil.LineEndpointFloating(StartPoint.Point, ConversionHelper.DegressToRadians(Angle.Value), Length.Value, bool_0: false);
                    }
                    else if (Length.Status == CommandEnums.InputPropertyStatus.Locked && Angle.Status == CommandEnums.InputPropertyStatus.Unlocked)
                    {
                        Angle.SetValue(LineHelper.LineAngle(StartPoint.Point, mousePoint));
                        mousePoint = HitUtil.LineEndpointFloating(StartPoint.Point, ConversionHelper.DegressToRadians(Angle.Value), Length.Value, bool_0: false);
                    }
                    else if (Length.Status == CommandEnums.InputPropertyStatus.Unlocked && Angle.Status == CommandEnums.InputPropertyStatus.Locked)
                    {
                        Length.SetValue(PointHelper.Distance(StartPoint.Point, mousePoint));
                        mousePoint = HitUtil.LineEndpointFloating(StartPoint.Point, ConversionHelper.DegressToRadians(Angle.Value), Length.Value, bool_0: false);
                    }
                    else
                    {
                        // Derive both live values from the pointer used for this frame. Reading
                        // the preview object's parameters here leaves the input one pointer
                        // event behind because the preview is updated after this callback.
                        LineParameter liveLine = new(StartPoint.Point, mousePoint);
                        Length.SetValue(liveLine.Length);
                        Angle.SetValue(liveLine.Angle);
                    }
                    break;
                case CommandEnums.CommandStatusExtended.None:
                case CommandEnums.CommandStatusExtended.Step1:
                    StartPoint.SetPoint(mousePoint.XWhole, mousePoint.YWhole);
                    mousePoint = StartPoint.Point;
                    break;
            }
            SelectAllText(GetFocusedElement());
            return mousePoint;
        }

        public override void SynchronizeFromDrawingObject(IDrawObject drawingObject)
        {
            if (drawingObject?.ShapeParam is not LineParameter lineParameter)
            {
                return;
            }

            if (Length.Status == CommandEnums.InputPropertyStatus.Unlocked)
            {
                Length.SetValue(lineParameter.Length);
            }
            if (Angle.Status == CommandEnums.InputPropertyStatus.Unlocked)
            {
                Angle.SetValue(lineParameter.Angle);
            }
        }

        public override bool CanStartOnKeyDown()
        {
            if (StartPoint.Status.XStatus != CommandEnums.InputPropertyStatus.Locked && StartPoint.Status.YStatus != CommandEnums.InputPropertyStatus.Locked)
            {
                return false;
            }
            return true;
        }

        public override bool CanCompleteOnKeyDown()
        {
            if (Length.Status != CommandEnums.InputPropertyStatus.Locked && Angle.Status != CommandEnums.InputPropertyStatus.Locked)
            {
                return false;
            }
            return true;
        }

        protected override void UpdateControl(CommandEnums.CommandStatusExtended commandStatus)
        {
            method_0(false);
            switch (commandStatus)
            {
                case CommandEnums.CommandStatusExtended.Step1:
                    SetControlsVisibility(true, txtStartPointX, txtStartPointY);
                    break;
                case CommandEnums.CommandStatusExtended.Step2:
                    method_0(true);
                    EnableDisableControls(false, txtStartPointX, txtStartPointY);
                    SetFocus(txtLength);
                    break;
            }
        }

        private void method_0(bool visible)
        {
            txtStartPointX.IsVisible = visible;
            txtStartPointY.IsVisible = visible;
            txtLength.IsVisible = visible;
            txtAngle.IsVisible = visible;
            IsVisible = visible;
        }

    }
}
