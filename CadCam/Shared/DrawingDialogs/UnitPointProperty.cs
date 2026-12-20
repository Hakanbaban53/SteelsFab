using System;
using System.ComponentModel;
using System.Threading;
using Avalonia.Controls;
using SteelsCAM.CadCam.Command;

namespace SteelsCAM.CadCam.DrawingDialogs
{
    public class UnitPointProperty : INotifyPropertyChanged
    {
        private UnitPoint unitPoint_0;

        private PointStatus pointStatus_0;

        private TextBox textBox_0;

        private TextBox textBox_1;

        private PropertyChangedEventHandler propertyChangedEventHandler_0;

        public UnitPoint Point
        {
            get
            {
                return unitPoint_0;
            }
            private set
            {
                unitPoint_0 = value;
                OnPropertyChanged("Point");
            }
        }

        public PointStatus Status
        {
            get
            {
                return pointStatus_0;
            }
            private set
            {
                pointStatus_0 = value;
                OnPropertyChanged("Status");
            }
        }

        public TextBox TextBoxX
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

        public TextBox TextBoxY
        {
            get
            {
                return textBox_1;
            }
            private set
            {
                textBox_1 = value;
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

        public UnitPointProperty(TextBox textBox_2, TextBox textBox_3)
        {
            TextBoxX = textBox_2;
            TextBoxY = textBox_3;
            Status = new PointStatus();
        }

        protected void OnPropertyChanged(string string_0)
        {
            if (propertyChangedEventHandler_0 != null)
            {
                propertyChangedEventHandler_0(this, new PropertyChangedEventArgs(string_0));
            }
        }

        public virtual void SetPointXStatus(CommandEnums.InputPropertyStatus inputPropertyStatus_0)
        {
            Status.XStatus = inputPropertyStatus_0;
        }

        public virtual void SetPointYStatus(CommandEnums.InputPropertyStatus inputPropertyStatus_0)
        {
            Status.YStatus = inputPropertyStatus_0;
        }

        public virtual void SetPoint(double double_0, double double_1)
        {
            if (Status.XStatus == CommandEnums.InputPropertyStatus.Unlocked)
            {
                Point = new UnitPoint(double_0, Point.YWhole);
            }
            if (Status.YStatus == CommandEnums.InputPropertyStatus.Unlocked)
            {
                Point = new UnitPoint(Point.XWhole, double_1);
            }
        }

        public virtual void ResetStatus()
        {
            if (Status == null)
            {
                Status = new PointStatus();
            }
            else
            {
                Status.Reset();
            }
        }

        public virtual void UpdatePointX()
        {
            double num = TextBoxX.Text.ConvertToDoubleSafe();
            if (Status.XStatus == CommandEnums.InputPropertyStatus.Unlocked)
            {
                if (!Point.X.EqualsInPrecision4(num))
                {
                    SetPoint(num, Point.Y);
                    Status.XStatus = CommandEnums.InputPropertyStatus.Locked;
                }
            }
            else if (Status.XStatus == CommandEnums.InputPropertyStatus.Locked)
            {
                if (Point.X.EqualsInPrecision4(num))
                {
                    Status.XStatus = CommandEnums.InputPropertyStatus.Unlocked;
                    return;
                }
                Status.XStatus = CommandEnums.InputPropertyStatus.Unlocked;
                SetPoint(num, Point.Y);
                Status.XStatus = CommandEnums.InputPropertyStatus.Locked;
            }
        }

        public virtual void UpdatePointY()
        {
            double num = TextBoxY.Text.ConvertToDoubleSafe();
            if (Status.YStatus == CommandEnums.InputPropertyStatus.Unlocked)
            {
                if (!Point.Y.EqualsInPrecision4(num))
                {
                    SetPoint(Point.X, num);
                    Status.YStatus = CommandEnums.InputPropertyStatus.Locked;
                }
            }
            else if (Status.YStatus == CommandEnums.InputPropertyStatus.Locked)
            {
                if (Point.Y.EqualsInPrecision4(num))
                {
                    Status.YStatus = CommandEnums.InputPropertyStatus.Unlocked;
                    return;
                }
                Status.YStatus = CommandEnums.InputPropertyStatus.Unlocked;
                SetPoint(Point.X, num);
                Status.YStatus = CommandEnums.InputPropertyStatus.Locked;
            }
        }
    }
}
