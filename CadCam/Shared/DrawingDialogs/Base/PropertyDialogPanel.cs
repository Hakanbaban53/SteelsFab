using SteelsFab.CadCam.Shared.Core;
using System;
using System.Globalization;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Input.TextInput;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Avalonia.VisualTree;

namespace SteelsFab.CadCam.Shared.DrawingDialogs.Base
{
    internal class PropertyDialogPanel : UserControl
    {
        protected void LoadText()
        {
            DialogHelper.ApplyLocalizedResources(this, string.Concat(GetType().Name.Select(char.ToLowerInvariant)));
        }

        public void FrameworkElementMouseDown(object sender, PointerPressedEventArgs e)
        {
            ArgumentNullException.ThrowIfNull(e);

            if (sender is Control { Tag: string fieldName } && e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
            {
                _ = (this.FindControl<Control>(fieldName)?.Focus());
            }
        }

        public void FrameworkElementGotFocus(object sender, RoutedEventArgs e)
        {
            if (sender is Control field && FindLabel(field) is { } label)
            {
                label.Classes.Set("property-focused", true);
                SetPropertyNameAndDescription(label.Name ?? string.Empty);
            }
        }

        public void FrameworkElementLostFocus(object sender, RoutedEventArgs e)
        {
            if (sender is Control field)
            {
                FindLabel(field)?.Classes.Set("property-focused", false);
            }
        }

        public virtual void SetPropertyNameAndDescription(string controlName)
        {
            SetDescription(null, null);
        }

        protected void SetDescription(string? name, string? description)
        {
            this.FindAncestorOfType<PropertyGridForm>()?.SetDescription(name, description);
        }

        protected bool AcceptDialog()
        {
            return this.FindAncestorOfType<PropertyGridForm>()?.Accept() == true;
        }

        protected static void FocusControl(Control control)
        {
            Dispatcher.UIThread.Post(() =>
            {
                if (control.FindAncestorOfType<PropertyGridForm>()?.Classes.Contains("touch") == true)
                {
                    return;
                }

                if (control.Focus() && control is TextBox textBox)
                {
                    textBox.SelectAll();
                }
            }, DispatcherPriority.Input);
        }

        private TextBlock? FindLabel(Control field)
        {
            return this.GetVisualDescendants().OfType<TextBlock>()
            .FirstOrDefault(label => label.Tag is string target && target == field.Name);
        }
    }

    internal enum PropertyInputRule
    {
        Number,
        NonZero,
        Positive,
        RequiredText
    }

    internal sealed class PropertyInputBox : TextBox
    {
        protected override Type StyleKeyOverride => typeof(TextBox);
        private PropertyInputRule rule;

        public PropertyInputRule Rule
        {
            get => rule;
            set
            {
                rule = value;
                TextInputOptions.SetContentType(this, value == PropertyInputRule.RequiredText ? TextInputContentType.Normal : TextInputContentType.Number);
            }
        }
        public bool AllowNegative { get; set; } = true;
        public bool DefaultToOne { get; set; }

        public PropertyInputBox()
        {
            AddHandler(TextInputEvent, FilterTextInput, RoutingStrategies.Tunnel);
            TextChanged += (_, _) => DialogHelper.ClearInvalidNumber(this);
            TextInputOptions.SetContentType(this, TextInputContentType.Number);
        }

        internal bool TryCommit()
        {
            if (!IsValid())
            {
                return false;
            }

            BindingOperations.GetBindingExpressionBase(this, TextProperty)?.UpdateSource();
            return !DataValidationErrors.GetHasErrors(this);
        }

        private bool IsValid()
        {
            return Rule == PropertyInputRule.RequiredText
                ? !string.IsNullOrWhiteSpace(Text)
                : double.TryParse(Text, out double value) && double.IsFinite(value) && (AllowNegative || value >= 0) && Rule switch
                {
                    PropertyInputRule.NonZero => value != 0,
                    PropertyInputRule.Positive => value > 0,
                    PropertyInputRule.Number or PropertyInputRule.RequiredText or _ => true
                };
        }

        protected override void OnGotFocus(FocusChangedEventArgs e)
        {
            base.OnGotFocus(e);
            ArgumentNullException.ThrowIfNull(e);
            if (e.NavigationMethod != NavigationMethod.Pointer)
            {
                SelectAll();
            }
        }

        protected override void OnLostFocus(FocusChangedEventArgs e)
        {
            if (!IsReadOnly)
            {
                if (Rule != PropertyInputRule.RequiredText && string.IsNullOrEmpty(Text))
                {
                    SetCurrentValue(TextProperty, DefaultToOne ? "1" : "0");
                }

                _ = TryCommit();
            }
            base.OnLostFocus(e);
        }

        private void FilterTextInput(object? sender, TextInputEventArgs e)
        {
            if (Rule == PropertyInputRule.RequiredText || string.IsNullOrEmpty(e.Text))
            {
                return;
            }

            string text = Text ?? string.Empty;
            int start = Math.Min(SelectionStart, SelectionEnd);
            int length = Math.Abs(SelectionStart - SelectionEnd);
            string candidate = text.Remove(start, length).Insert(start, e.Text);
            NumberFormatInfo format = CultureInfo.CurrentCulture.NumberFormat;
            if (candidate == format.NumberDecimalSeparator || (AllowNegative &&
                (candidate == format.NegativeSign || candidate == format.NegativeSign + format.NumberDecimalSeparator)))
            {
                return;
            }

            e.Handled = !double.TryParse(candidate, out double value) || !double.IsFinite(value) || (!AllowNegative && value < 0);
        }
    }
}
