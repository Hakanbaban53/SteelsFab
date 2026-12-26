using SteelsFab.CadCam.Shared.Core;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using Avalonia.Controls;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.Shared.DrawingDialogs
{
    internal class UnitPointProperty : INotifyPropertyChanged
    {
        private UnitPoint unitPoint;

        private PointStatus pointStatus;

        public UnitPoint Point
        {
            get => unitPoint;
            private set
            {
                unitPoint = value;
                OnPropertyChanged(nameof(Point));
            }
        }

        public PointStatus Status
        {
            get => pointStatus;
            [MemberNotNull(nameof(pointStatus))]
            private set
            {
                pointStatus = value;
                OnPropertyChanged(nameof(Status));
            }
        }

        public TextBox TextBoxX { get; private set; }

        public TextBox TextBoxY { get; private set; }

        public event PropertyChangedEventHandler? PropertyChanged;

        public UnitPointProperty(TextBox textBox, TextBox otherTextBox)
        {
            TextBoxX = textBox;
            TextBoxY = otherTextBox;
            Status = new PointStatus();
        }

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public virtual void SetPointXStatus(CommandEnums.InputPropertyStatus inputPropertyStatus)
        {
            Status.XStatus = inputPropertyStatus;
        }

        public virtual void SetPointYStatus(CommandEnums.InputPropertyStatus inputPropertyStatus)
        {
            Status.YStatus = inputPropertyStatus;
        }

        public virtual void SetPoint(double x, double y)
        {
            if (Status.XStatus == CommandEnums.InputPropertyStatus.Unlocked)
            {
                Point = new UnitPoint(x, Point.YWhole);
            }
            if (Status.YStatus == CommandEnums.InputPropertyStatus.Unlocked)
            {
                Point = new UnitPoint(Point.XWhole, y);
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
