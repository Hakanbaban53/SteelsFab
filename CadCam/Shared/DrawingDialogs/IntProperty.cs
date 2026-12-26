using SteelsFab.CadCam.Shared.Core;
using System.ComponentModel;
using Avalonia.Controls;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.Shared.DrawingDialogs
{
    internal class IntProperty : INotifyPropertyChanged
    {
        private int number;

        private CommandEnums.InputPropertyStatus inputPropertyStatus;

        public int Value
        {
            get => number;
            private set
            {
                number = value;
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

        public IntProperty(TextBox textBox1)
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

        public virtual void SetValue(int newValue)
        {
            if (Status == CommandEnums.InputPropertyStatus.Unlocked)
            {
                Value = newValue;
            }
        }

        public virtual void ResetStatus()
        {
            Status = CommandEnums.InputPropertyStatus.Unlocked;
        }

        public virtual void UpdateValue()
        {
            int num = TextBox.Text.ConvertToInt32Safe();
            if (Status == CommandEnums.InputPropertyStatus.Unlocked)
            {
                if (!Value.Equals(num))
                {
                    SetValue(num);
                    Status = CommandEnums.InputPropertyStatus.Locked;
                }
            }
            else if (Status == CommandEnums.InputPropertyStatus.Locked && !Value.Equals(num))
            {
                Status = CommandEnums.InputPropertyStatus.Unlocked;
                SetValue(num);
                Status = CommandEnums.InputPropertyStatus.Locked;
            }
        }
    }
}
