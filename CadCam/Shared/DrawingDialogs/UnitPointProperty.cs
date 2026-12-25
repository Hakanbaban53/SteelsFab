using SteelsFab.CadCam.Shared.Core;
using System;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Threading;
using Avalonia.Controls;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.Shared.DrawingDialogs
{
    internal class UnitPointProperty : INotifyPropertyChanged
    {
        private UnitPoint unitPoint_0;

        private PointStatus pointStatus_0;
        private PropertyChangedEventHandler? propertyChangedEventHandler_0;

        public UnitPoint Point
        {
            get => unitPoint_0;
            private set
            {
                unitPoint_0 = value;
                OnPropertyChanged("Point");
            }
        }

        public PointStatus Status
        {
            get => pointStatus_0;
            [MemberNotNull(nameof(pointStatus_0))]
            private set
            {
                pointStatus_0 = value;
                OnPropertyChanged("Status");
            }
        }

        public TextBox TextBoxX { get; private set; }

        public TextBox TextBoxY { get; private set; }

        public event PropertyChangedEventHandler? PropertyChanged
        {
            add
            {
                PropertyChangedEventHandler? propertyChangedEventHandler = propertyChangedEventHandler_0;
                PropertyChangedEventHandler? propertyChangedEventHandler2;
                do
                {
                    propertyChangedEventHandler2 = propertyChangedEventHandler;
                    PropertyChangedEventHandler? value2 = (PropertyChangedEventHandler?)Delegate.Combine(propertyChangedEventHandler2, value);
                    propertyChangedEventHandler = Interlocked.CompareExchange(ref propertyChangedEventHandler_0, value2, propertyChangedEventHandler2);
                }
                while ((object?)propertyChangedEventHandler != propertyChangedEventHandler2);
            }
            remove
            {
                PropertyChangedEventHandler? propertyChangedEventHandler = propertyChangedEventHandler_0;
                PropertyChangedEventHandler? propertyChangedEventHandler2;
                do
                {
                    propertyChangedEventHandler2 = propertyChangedEventHandler;
                    PropertyChangedEventHandler? value2 = (PropertyChangedEventHandler?)Delegate.Remove(propertyChangedEventHandler2, value);
                    propertyChangedEventHandler = Interlocked.CompareExchange(ref propertyChangedEventHandler_0, value2, propertyChangedEventHandler2);
                }
                while ((object?)propertyChangedEventHandler != propertyChangedEventHandler2);
            }
        }

        public UnitPointProperty(TextBox textBox2, TextBox textBox3)
        {
            TextBoxX = textBox2;
            TextBoxY = textBox3;
            Status = new PointStatus();
        }

        protected void OnPropertyChanged(string string0)
        {
            propertyChangedEventHandler_0?.Invoke(this, new PropertyChangedEventArgs(string0));
        }

        public virtual void SetPointXStatus(CommandEnums.InputPropertyStatus inputPropertyStatus0)
        {
            Status.XStatus = inputPropertyStatus0;
        }

        public virtual void SetPointYStatus(CommandEnums.InputPropertyStatus inputPropertyStatus0)
        {
            Status.YStatus = inputPropertyStatus0;
        }

        public virtual void SetPoint(double double0, double double1)
        {
            if (Status.XStatus == CommandEnums.InputPropertyStatus.Unlocked)
            {
                Point = new UnitPoint(double0, Point.YWhole);
            }
            if (Status.YStatus == CommandEnums.InputPropertyStatus.Unlocked)
            {
                Point = new UnitPoint(Point.XWhole, double1);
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
