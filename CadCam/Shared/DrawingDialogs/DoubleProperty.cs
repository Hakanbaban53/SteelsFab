using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.DrawingDialogs.DrawingInputControls;
using System.ComponentModel;
using System.Globalization;
using Avalonia.Controls;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.Shared.DrawingDialogs
{
    internal class DoubleProperty : INotifyPropertyChanged
    {
        private double currentValue;

        private CommandEnums.InputPropertyStatus inputPropertyStatus;

        public double Value
        {
            get => currentValue;
            private set
            {
                currentValue = value;
                OnPropertyChanged(nameof(Value));
            }
        }

        public CommandEnums.InputPropertyStatus Status
        {
            get => inputPropertyStatus;
            private set
            {
                inputPropertyStatus = value;
                OnPropertyChanged(nameof(Status));
            }
        }

        public TextBox TextBox { get; private set; }

        public event PropertyChangedEventHandler? PropertyChanged;

        public DoubleProperty(TextBox textBox)
        {
            System.ArgumentNullException.ThrowIfNull(textBox);
            TextBox = textBox;
            Status = CommandEnums.InputPropertyStatus.Unlocked;
            textBox.AddHandler(DrawingNumericTextBox.UserEditedEvent, (_, _) => ApplyTyped());
        }

        /// <summary>Reads typed text. A comma and a dot are both the decimal separator, never a thousands separator.</summary>
        internal static bool TryParseTyped(string? text, out double value)
        {
            return double.TryParse(text?.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out value)
                && double.IsFinite(value);
        }

        /// <summary>A typed value is kept at once; clearing the field follows the pointer again.</summary>
        private void ApplyTyped()
        {
            if (string.IsNullOrWhiteSpace(TextBox.Text))
            {
                Status = CommandEnums.InputPropertyStatus.Unlocked;
            }
            else if (TryParseTyped(TextBox.Text, out double typed))
            {
                Lock(typed);
            }
        }

        private void Lock(double typed)
        {
            // Raising the same value would rewrite the text while it is still being typed ("12." to "12").
            if (!Value.EqualsInPrecision4(typed))
            {
                Value = typed;
            }
            Status = CommandEnums.InputPropertyStatus.Locked;
        }

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public virtual void SetStatus(CommandEnums.InputPropertyStatus inputPropertyStatus)
        {
            Status = inputPropertyStatus;
        }

        public virtual void SetValue(double newValue)
        {
            if (Status == CommandEnums.InputPropertyStatus.Unlocked && double.IsFinite(newValue))
            {
                // Keep the model value at drawing precision. The input converter controls
                // the three-decimal display and must not round the geometry itself.
                Value = newValue;
            }
        }

        public virtual void ResetStatus()
        {
            Status = CommandEnums.InputPropertyStatus.Unlocked;
        }

        public virtual void UpdateValue()
        {
            // Compare at the displayed precision so that leaving an untouched field does not lock it.
            if (TryParseTyped(TextBox.Text, out double typed)
                && !Value.RoundToThreePrecision().EqualsInPrecision4(typed.RoundToThreePrecision()))
            {
                Lock(typed);
            }
        }
    }
}
