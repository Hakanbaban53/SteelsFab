using SteelsFab.CadCam.Shared.Core;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.VisualTree;
using SteelsFab.Localization;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.Shared.DrawingDialogs.DrawingInputControls.Base
{
    internal class UcDrawingInputControlBase : UserControl, INotifyPropertyChanged
    {
        public new event PropertyChangedEventHandler? PropertyChanged;

        public string? ResourceName { get; set; }

        public UcDrawingInputControlBase()
        {
            IsHitTestVisible = false;
            KeyboardNavigation.SetTabNavigation(this, KeyboardNavigationMode.Cycle);
        }

        public void SetLanguangeDictionary()
        {
            foreach (KeyValuePair<string, string> label in LocalizedText.GetSection("Wpf." + string.Concat((ResourceName ?? throw new UnreachableException("ResourceName has no value.")).Select(char.ToLowerInvariant)), CultureInfo.CurrentUICulture))
            {
                Resources[label.Key] = label.Value;
            }
        }

        internal virtual void FocusInput()
        {
            if (IsEffectivelyVisible && !IsKeyboardFocusWithin)
            {
                _ = (this.GetVisualDescendants().OfType<TextBox>()
                    .FirstOrDefault(field => field.IsEffectivelyVisible && field.IsEffectivelyEnabled)?.Focus());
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

        protected static void SetFocus(Control? control)
        {
            _ = (control?.Focus());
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
            if (control is TextBox textBox)
            {
                textBox.SelectAll();
            }
        }

        protected virtual void UpdateControl(CommandEnums.CommandStatusExtended commandStatus)
        {
        }
    }
}
