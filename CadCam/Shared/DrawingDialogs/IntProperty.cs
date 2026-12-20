using System;
using System.ComponentModel;
using System.Threading;
using Avalonia.Controls;
using SteelsCAM.CadCam.Command;

namespace SteelsCAM.CadCam.DrawingDialogs
{
    public class IntProperty : INotifyPropertyChanged
    {
        private int int_0;

        private CommandEnums.InputPropertyStatus inputPropertyStatus_0;

        private TextBox textBox_0;

        private PropertyChangedEventHandler propertyChangedEventHandler_0;

        public int Value
        {
            get
            {
                return int_0;
            }
            private set
            {
                int_0 = value;
                OnPropertyChanged("Value");
            }
        }

        public CommandEnums.InputPropertyStatus Status
        {
            get
            {
                return inputPropertyStatus_0;
            }
            private set
            {
                inputPropertyStatus_0 = value;
                OnPropertyChanged("Status");
            }
        }

        public TextBox TextBox
        {
            get
            {
                return textBox_0;
            }
            private set
            {
                textBox_0 = value;
            }
        }

        public event PropertyChangedEventHandler PropertyChanged
        {
            add
            {
                PropertyChangedEventHandler propertyChangedEventHandler = propertyChangedEventHandler_0;
                PropertyChangedEventHandler propertyChangedEventHandler2;
                do
                {
                    propertyChangedEventHandler2 = propertyChangedEventHandler;
                    PropertyChangedEventHandler value2 = (PropertyChangedEventHandler)Delegate.Combine(propertyChangedEventHandler2, value);
                    propertyChangedEventHandler = Interlocked.CompareExchange(ref propertyChangedEventHandler_0, value2, propertyChangedEventHandler2);
                }
                while ((object)propertyChangedEventHandler != propertyChangedEventHandler2);
            }
            remove
            {
                PropertyChangedEventHandler propertyChangedEventHandler = propertyChangedEventHandler_0;
                PropertyChangedEventHandler propertyChangedEventHandler2;
                do
                {
                    propertyChangedEventHandler2 = propertyChangedEventHandler;
                    PropertyChangedEventHandler value2 = (PropertyChangedEventHandler)Delegate.Remove(propertyChangedEventHandler2, value);
                    propertyChangedEventHandler = Interlocked.CompareExchange(ref propertyChangedEventHandler_0, value2, propertyChangedEventHandler2);
                }
                while ((object)propertyChangedEventHandler != propertyChangedEventHandler2);
            }
        }

        public IntProperty(TextBox textBox_1)
        {
            TextBox = textBox_1;
            Status = CommandEnums.InputPropertyStatus.Unlocked;
        }

        protected void OnPropertyChanged(string string_0)
        {
            if (propertyChangedEventHandler_0 != null)
            {
                propertyChangedEventHandler_0(this, new PropertyChangedEventArgs(string_0));
            }
        }

        public virtual void SetStatus(CommandEnums.InputPropertyStatus inputPropertyStatus_1)
        {
            Status = inputPropertyStatus_1;
        }

        public virtual void SetValue(int int_1)
        {
            if (Status == CommandEnums.InputPropertyStatus.Unlocked)
            {
                Value = int_1;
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
