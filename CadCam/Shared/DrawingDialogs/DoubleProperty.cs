using SteelsFab.CadCam.Shared.Core;
using System.ComponentModel;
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

        public DoubleProperty(TextBox textBox1)
        {
            TextBox = textBox1;
            Status = CommandEnums.InputPropertyStatus.Unlocked;
        }

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public virtual void SetStatus(CommandEnums.InputPropertyStatus inputPropertyStatus1)
        {
            Status = inputPropertyStatus1;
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
            double num = TextBox.Text.ConvertToDoubleSafe();
            if (Status == CommandEnums.InputPropertyStatus.Unlocked)
            {
                if (!Value.EqualsInPrecision4(num))
                {
                    SetValue(num);
                    Status = CommandEnums.InputPropertyStatus.Locked;
                }
            }
            else if (Status == CommandEnums.InputPropertyStatus.Locked && !Value.EqualsInPrecision4(num))
            {
                Status = CommandEnums.InputPropertyStatus.Unlocked;
                SetValue(num);
                Status = CommandEnums.InputPropertyStatus.Locked;
            }
        }
    }
}
