using System;
using System.Globalization;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Interactivity;

namespace SteelsFab.CadCam.Shared.Controls
{
    /// <summary>A whole number that is typed in, or stepped with buttons on touch screens.</summary>
    internal partial class CountStepper : UserControl
    {
        public static readonly StyledProperty<int> ValueProperty =
            AvaloniaProperty.Register<CountStepper, int>(nameof(Value), 1, defaultBindingMode: BindingMode.TwoWay);

        public CountStepper()
        {
            InitializeComponent();
            Field.TextChanging += (_, _) => ReadField();
            ShowValue();
        }

        public int Value
        {
            get => GetValue(ValueProperty);
            set => SetValue(ValueProperty, value);
        }

        /// <summary>The smallest number that can be typed. The buttons stop at one.</summary>
        public int Minimum { get; set; } = 1;

        protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
        {
            base.OnPropertyChanged(change);
            if (change.Property == ValueProperty)
            {
                ShowValue();
            }
            else if (change.Property == AutomationProperties.NameProperty)
            {
                AutomationProperties.SetName(Field, AutomationProperties.GetName(this));
            }
        }

        private void ShowValue()
        {
            Fewer.IsEnabled = Value > 1;
            if (!int.TryParse(Field.Text, out int shown) || shown != Value)
            {
                Field.Text = Value.ToString(CultureInfo.CurrentCulture);
            }
        }

        private void ReadField()
        {
            if (int.TryParse(Field.Text, out int typed) && typed >= Minimum)
            {
                SetCurrentValue(ValueProperty, typed);
            }
        }

        private void Fewer_Click(object? sender, RoutedEventArgs e)
        {
            SetCurrentValue(ValueProperty, Math.Max(1, Value - 1));
        }

        private void More_Click(object? sender, RoutedEventArgs e)
        {
            SetCurrentValue(ValueProperty, Value + 1);
        }

        private void Field_GotFocus(object? sender, RoutedEventArgs e)
        {
            Field.SelectAll();
        }

        private void Field_LostFocus(object? sender, RoutedEventArgs e)
        {
            // An empty or invalid entry goes back to the last good number.
            Field.Text = Value.ToString(CultureInfo.CurrentCulture);
        }
    }
}
