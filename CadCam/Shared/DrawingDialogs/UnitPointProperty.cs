using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.DrawingDialogs.DrawingInputControls;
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
            System.ArgumentNullException.ThrowIfNull(textBox);
            System.ArgumentNullException.ThrowIfNull(otherTextBox);
            TextBoxY = otherTextBox;
            Status = new PointStatus();
            textBox.AddHandler(DrawingNumericTextBox.UserEditedEvent, (_, _) => ApplyTypedX());
            otherTextBox.AddHandler(DrawingNumericTextBox.UserEditedEvent, (_, _) => ApplyTypedY());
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
            if (TryParseChanged(TextBoxX, Point.X, out double typed))
            {
                LockX(typed);
            }
        }

        public virtual void UpdatePointY()
        {
            if (TryParseChanged(TextBoxY, Point.Y, out double typed))
            {
                LockY(typed);
            }
        }

        private void ApplyTypedX()
        {
            if (string.IsNullOrWhiteSpace(TextBoxX.Text))
            {
                Status.XStatus = CommandEnums.InputPropertyStatus.Unlocked;
            }
            else if (DoubleProperty.TryParseTyped(TextBoxX.Text, out double typed))
            {
                LockX(typed);
            }
        }

        private void ApplyTypedY()
        {
            if (string.IsNullOrWhiteSpace(TextBoxY.Text))
            {
                Status.YStatus = CommandEnums.InputPropertyStatus.Unlocked;
            }
            else if (DoubleProperty.TryParseTyped(TextBoxY.Text, out double typed))
            {
                LockY(typed);
            }
        }

        private static bool TryParseChanged(TextBox field, double current, out double typed)
        {
            return DoubleProperty.TryParseTyped(field.Text, out typed)
                && !current.RoundToThreePrecision().EqualsInPrecision4(typed.RoundToThreePrecision());
        }

        private void LockX(double typed)
        {
            if (!Point.X.EqualsInPrecision4(typed))
            {
                Point = new UnitPoint(typed, Point.YWhole);
            }
            Status.XStatus = CommandEnums.InputPropertyStatus.Locked;
        }

        private void LockY(double typed)
        {
            if (!Point.Y.EqualsInPrecision4(typed))
            {
                Point = new UnitPoint(Point.XWhole, typed);
            }
            Status.YStatus = CommandEnums.InputPropertyStatus.Locked;
        }
    }
}
