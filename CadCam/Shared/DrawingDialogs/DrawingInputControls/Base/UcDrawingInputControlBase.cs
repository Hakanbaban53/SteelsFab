using SteelsFab.CadCam.Shared.ShapeHelpers;
using SteelsFab.CadCam.Shared.Core;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.VisualTree;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.Shared.DrawingDialogs.DrawingInputControls.Base
{
    internal class UcDrawingInputControlBase : UserControl, INotifyPropertyChanged
    {
        private Control? preferredField;

        public new event PropertyChangedEventHandler? PropertyChanged;

        /// <summary>Raised after a typed value has been applied, so the preview can be redrawn.</summary>
        public event System.EventHandler? ValueTyped;

        public string? ResourceName { get; set; }

        /// <summary>Moves the end of a line with the pointer. A typed length or angle stays as typed and the other value follows the pointer.</summary>
        internal static UnitPoint FollowPointer(UnitPoint start, UnitPoint pointer, DoubleProperty length, DoubleProperty angle)
        {
            bool isLengthTyped = length.Status == CommandEnums.InputPropertyStatus.Locked;
            bool isAngleTyped = angle.Status == CommandEnums.InputPropertyStatus.Locked;
            if (!isLengthTyped)
            {
                length.SetValue(PointHelper.Distance(start, pointer));
            }
            if (!isAngleTyped)
            {
                angle.SetValue(LineHelper.LineAngle(start, pointer));
            }
            return isLengthTyped || isAngleTyped
                ? HitUtil.LineEndpointFloating(start, ConversionHelper.DegressToRadians(angle.Value), length.Value, roundToWhole: false)
                : pointer;
        }

        public UcDrawingInputControlBase()
        {
            KeyboardNavigation.SetTabNavigation(this, KeyboardNavigationMode.Cycle);
            // The fields' own value objects handle the event first; this runs as it bubbles up.
            AddHandler(DrawingNumericTextBox.UserEditedEvent, (_, e) =>
            {
                if (e.Source is TextBox field)
                {
                    OnValueTyped(field);
                    ValueTyped?.Invoke(this, System.EventArgs.Empty);
                }
            });
        }

        protected virtual void OnValueTyped(TextBox field)
        {
        }

        public void SetLanguangeDictionary()
        {
            DialogHelper.ApplyLocalizedResources(this,
                string.Concat((ResourceName ?? throw new UnreachableException("ResourceName has no value.")).Select(char.ToLowerInvariant)));
        }

        internal virtual void FocusInput()
        {
            if (IsEffectivelyVisible && !IsKeyboardFocusWithin)
            {
                static bool CanType(Control field)
                {
                    return field.IsEffectivelyVisible && field.IsEffectivelyEnabled;
                }

                Control? target = preferredField is { } preferred && CanType(preferred)
                    ? preferred
                    : this.GetVisualDescendants().OfType<TextBox>().FirstOrDefault(CanType);
                FocusField(target);
            }
        }

        protected virtual void InitializeDrawingInputControl(CommandEnums.CommandStatusExtended commandStatus)
        {
        }

        protected virtual void InitializeProperties()
        {
        }

        protected void SetControlsVisibility(bool visible, params Control[] controls)
        {
            if (visible)
            {
                IsVisible = true;
            }

            System.ArgumentNullException.ThrowIfNull(controls);
            foreach (Control control in controls)
            {
                control.IsVisible = visible;
            }
        }

        protected static void EnableDisableControls(bool enabled, params Control[] controls)
        {
            System.ArgumentNullException.ThrowIfNull(controls);
            foreach (Control control in controls)
            {
                control.IsEnabled = enabled;
            }
        }

        public virtual void OnKeyDown(CommandEnums.CommandStatusExtended commandStatus, UnitPoint mousePoint, IDrawObject? drawingObject, Key key)
        {
        }

        public virtual void OnMouseLeftButtonDown(CommandEnums.CommandStatusExtended commandStatus, UnitPoint mousePoint, IDrawObject? drawingObject)
        {
        }

        public virtual void OnCompleteAndRepeate(CommandEnums.CommandStatusExtended commandStatus)
        {
        }

        public virtual void OnCompleteAndRepeateNew(CommandEnums.CommandStatusExtended commandStatus)
        {
        }

        public virtual void OnContinue(CommandEnums.CommandStatusExtended commandStatus)
        {
        }

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public virtual bool CanStartOnMouseLeftButtonDown()
        {
            return true;
        }

        public virtual bool CanStartOnKeyDown()
        {
            return false;
        }

        public virtual bool CanContinueOnKeyDown(CommandEnums.CommandStatusExtended commandStatus)
        {
            return false;
        }

        public virtual bool CanCompleteOnKeyDown()
        {
            return false;
        }

        public virtual UnitPoint GetMousePoint(CommandEnums.CommandStatusExtended commandStatus, UnitPoint mousePoint, IDrawObject? drawingObject)
        {
            return UnitPoint.Empty;
        }

        public virtual void SynchronizeFromDrawingObject(IDrawObject drawingObject)
        {
        }

        protected Control? GetFocusedElement()
        {
            return TopLevel.GetTopLevel(this)?.FocusManager?.GetFocusedElement() as Control;
        }

        /// <summary>Focuses a field and returns to it after the next click on the drawing.</summary>
        protected void SetFocus(Control? control)
        {
            preferredField = control;
            FocusField(control);
        }

        /// <summary>Focuses a field that the next step asks for.</summary>
        protected void FocusField(Control? field)
        {
            ScreenKeyboard.FocusField(this, field);
        }

        protected void MoveFocus(Control? current, Control? next, NavigationDirection direction = NavigationDirection.Next)
        {
            MoveFocus(current, next, true, direction);
        }

        protected void MoveFocus(Control? current, Control? next, bool showNext, NavigationDirection direction = NavigationDirection.Next)
        {
            if (current == null)
            {
                return;
            }

            if (showNext && next != null)
            {
                next.IsVisible = true;
            }

            _ = (TopLevel.GetTopLevel(this)?.FocusManager?.TryMoveFocus(direction, new FindNextElementOptions { FocusedElement = current }));
        }

        protected static bool IsLostFocusEligible(Control? control)
        {
            return control?.IsEnabled == true;
        }

        /// <summary>Whether an enabled field holds a number that differs from the current value.</summary>
        protected static bool HasNewValue(TextBox field, double current)
        {
            return IsLostFocusEligible(field) && !current.EqualsInPrecision4(field.Text.ConvertToDoubleSafe());
        }

        protected static void SelectAllText(Control? control)
        {
            // A locked field holds what the user is typing, so it must not be selected for replacement.
            if (control is TextBox textBox and not DrawingNumericTextBox { IsLocked: true })
            {
                textBox.SelectAll();
            }
        }

        protected virtual void UpdateControl(CommandEnums.CommandStatusExtended commandStatus)
        {
        }
    }
}
