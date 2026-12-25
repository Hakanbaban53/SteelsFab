using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.DrawingDialogs.DrawingInputControls.Base;
using System.Diagnostics;
using Avalonia.Controls;
using Avalonia.Interactivity;
using System;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.Shared.DrawingDialogs
{
    internal partial class UcDrawSlotInputControl : UcDrawingInputControlBase
    {
        private UnitPointProperty? startPointProperty;

        private DoubleProperty? slotWidthProperty;

        private DoubleProperty? slotHeightProperty;

        public UnitPointProperty StartPoint
        {
            get => startPointProperty ?? throw new UnreachableException("StartPoint has no value.");
            private set
            {
                startPointProperty = value;
                OnPropertyChanged(nameof(StartPoint));
            }
        }

        public DoubleProperty SlotWidth
        {
            get => slotWidthProperty ?? throw new UnreachableException("SlotWidth has no value.");
            private set
            {
                slotWidthProperty = value;
                OnPropertyChanged(nameof(SlotWidth));
            }
        }

        public DoubleProperty SlotHeight
        {
            get => slotHeightProperty ?? throw new UnreachableException("SlotHeight has no value.");
            private set
            {
                slotHeightProperty = value;
                OnPropertyChanged(nameof(SlotHeight));
            }
        }

        public UcDrawSlotInputControl() : this(CommandEnums.CommandStatusExtended.Step1)
        {
        }

        public UcDrawSlotInputControl(CommandEnums.CommandStatusExtended commandStatus)
        {
            InitializeComponent();
            SetLanguangeDictionary();
            InitializeDrawingInputControl(commandStatus);
            DataContext = this;
        }

        private void UcDrawingInputControlBase_Loaded(object sender, RoutedEventArgs e)
        {
            _ = txtStartPointX.Focus();
        }

        private void OnStartPointXLostFocus(object sender, RoutedEventArgs e)
        {
            if (IsLostFocusEligible(txtStartPointX))
            {
                StartPoint.UpdatePointX();
            }
        }

        private void OnStartPointYLostFocus(object sender, RoutedEventArgs e)
        {
            if (IsLostFocusEligible(txtStartPointY))
            {
                StartPoint.UpdatePointY();
            }
        }

        private void OnWidthLostFocus(object sender, RoutedEventArgs e)
        {
            if (IsLostFocusEligible(txtWidth))
            {
                SlotWidth.UpdateValue();
            }
        }

        private void OnHeightLostFocus(object sender, RoutedEventArgs e)
        {
            if (IsLostFocusEligible(txtHeight))
            {
                SlotHeight.UpdateValue();
            }
        }

        protected override void InitializeDrawingInputControl(CommandEnums.CommandStatusExtended commandStatus)
        {
            ResetInputs();
            UpdateControl(commandStatus);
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
                        Control? focused = GetFocusedElement();
                        if (focused == null)
                        {
                            break;
                        }
                        if (focused.Equals(txtWidth))
                        {
                            MoveFocus(txtWidth, txtHeight, HasNewValue(txtWidth, SlotWidth.Value));
                            if (SlotWidth.Status == CommandEnums.InputPropertyStatus.Locked)
                            {
                                MoveFocus(txtHeight, null);
                                SlotHeight.SetStatus(CommandEnums.InputPropertyStatus.Locked);
                            }
                        }
                        else if (focused.Equals(txtHeight))
                        {
                            MoveFocus(txtHeight, null);
                            if (SlotHeight.Status == CommandEnums.InputPropertyStatus.Locked)
                            {
                                SlotWidth.SetStatus(CommandEnums.InputPropertyStatus.Locked);
                            }
                        }
                        break;
                    }
                case CommandEnums.CommandStatusExtended.None:
                case CommandEnums.CommandStatusExtended.Step1:
                    {
                        Control? focused = GetFocusedElement();
                        if (focused == null)
                        {
                            break;
                        }
                        if (focused.Equals(txtStartPointX))
                        {
                            MoveFocus(txtStartPointX, txtStartPointY, HasNewValue(txtStartPointX, StartPoint.Point.X));
                            if (StartPoint.Status.XStatus == CommandEnums.InputPropertyStatus.Locked)
                            {
                                MoveFocus(txtStartPointY, txtWidth);
                                StartPoint.SetPointYStatus(CommandEnums.InputPropertyStatus.Locked);
                            }
                        }
                        else if (focused.Equals(txtStartPointY))
                        {
                            MoveFocus(txtStartPointY, txtWidth, HasNewValue(txtStartPointY, StartPoint.Point.Y));
                            if (StartPoint.Status.YStatus == CommandEnums.InputPropertyStatus.Locked)
                            {
                                StartPoint.SetPointXStatus(CommandEnums.InputPropertyStatus.Locked);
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
            StartPoint.SetPoint(mousePoint.XWhole, mousePoint.YWhole);
            UpdateControl(commandStatus);
        }

        public override void OnCompleteAndRepeateNew(CommandEnums.CommandStatusExtended commandStatus)
        {
            ResetInputs();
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
                    if (drawingObject.ShapeParam is not OvalParameter ovalParameter)
                    {
                        return mousePoint;
                    }
                    if (SlotWidth.Status == CommandEnums.InputPropertyStatus.Locked && SlotHeight.Status == CommandEnums.InputPropertyStatus.Locked)
                    {
                        mousePoint = new UnitPoint(StartPoint.Point.X + SlotWidth.Value, StartPoint.Point.Y + SlotHeight.Value);
                    }
                    else if (SlotWidth.Status == CommandEnums.InputPropertyStatus.Locked && SlotHeight.Status == CommandEnums.InputPropertyStatus.Unlocked)
                    {
                        mousePoint = new UnitPoint(StartPoint.Point.X + SlotWidth.Value, mousePoint.Y);
                        SlotHeight.SetValue(StartPoint.Point.Y + Math.Abs(mousePoint.Y));
                    }
                    else if (SlotWidth.Status == CommandEnums.InputPropertyStatus.Unlocked && SlotHeight.Status == CommandEnums.InputPropertyStatus.Locked)
                    {
                        mousePoint = new UnitPoint(mousePoint.X, StartPoint.Point.Y + SlotHeight.Value);
                        SlotWidth.SetValue(StartPoint.Point.X + Math.Abs(mousePoint.X));
                    }
                    else
                    {
                        SlotWidth.SetValue(ovalParameter.Width);
                        SlotHeight.SetValue(ovalParameter.Height);
                    }
                    break;
                case CommandEnums.CommandStatusExtended.None:
                case CommandEnums.CommandStatusExtended.Step1:
                    StartPoint.SetPoint(mousePoint.XWhole, mousePoint.YWhole);
                    mousePoint = StartPoint.Point;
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
            return StartPoint.Status.XStatus == CommandEnums.InputPropertyStatus.Locked || StartPoint.Status.YStatus == CommandEnums.InputPropertyStatus.Locked;
        }

        public override bool CanCompleteOnKeyDown()
        {
            return SlotWidth.Status == CommandEnums.InputPropertyStatus.Locked || SlotHeight.Status == CommandEnums.InputPropertyStatus.Locked;
        }

        protected override void UpdateControl(CommandEnums.CommandStatusExtended commandStatus)
        {
            EnableDisableControls(true, txtStartPointX, txtStartPointY, txtWidth, txtHeight);
            ShowInputs(false);
            switch (commandStatus)
            {
                case CommandEnums.CommandStatusExtended.Step1:
                    SetControlsVisibility(true, txtStartPointX, txtStartPointY);
                    SetFocus(txtStartPointX);
                    break;
                case CommandEnums.CommandStatusExtended.Step2:
                    ShowInputs(true);
                    EnableDisableControls(false, txtStartPointX, txtStartPointY);
                    SetFocus(txtWidth);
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

        private void ResetInputs()
        {
            if (startPointProperty == null)
            {
                StartPoint = new UnitPointProperty(txtStartPointX, txtStartPointY);
            }
            else
            {
                startPointProperty.ResetStatus();
            }
            if (slotWidthProperty == null)
            {
                SlotWidth = new DoubleProperty(txtWidth);
            }
            else
            {
                slotWidthProperty.ResetStatus();
            }
            if (slotHeightProperty == null)
            {
                SlotHeight = new DoubleProperty(txtHeight);
            }
            else
            {
                slotHeightProperty.ResetStatus();
            }
        }

        private void ShowInputs(bool visible)
        {
            txtStartPointX.IsVisible = visible;
            txtStartPointY.IsVisible = visible;
            txtWidth.IsVisible = visible;
            txtHeight.IsVisible = visible;
            IsVisible = visible;
        }
    }
}
