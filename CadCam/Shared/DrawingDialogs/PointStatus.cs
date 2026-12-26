using System.ComponentModel;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.Shared.DrawingDialogs
{
    internal class PointStatus : INotifyPropertyChanged
    {
        private CommandEnums.InputPropertyStatus inputPropertyStatus;

        private CommandEnums.InputPropertyStatus otherInputPropertyStatus;

        public CommandEnums.InputPropertyStatus XStatus
        {
            get => inputPropertyStatus;
            set
            {
                inputPropertyStatus = value;
                OnPropertyChanged(nameof(XStatus));
            }
        }

        public CommandEnums.InputPropertyStatus YStatus
        {
            get => otherInputPropertyStatus;
            set
            {
                otherInputPropertyStatus = value;
                OnPropertyChanged(nameof(YStatus));
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        public PointStatus()
        {
            Reset();
        }

        public PointStatus(CommandEnums.InputPropertyStatus inputPropertyStatus, CommandEnums.InputPropertyStatus otherInputPropertyStatus)
        {
            XStatus = inputPropertyStatus;
            YStatus = otherInputPropertyStatus;
        }

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public void Reset()
        {
            XStatus = CommandEnums.InputPropertyStatus.Unlocked;
            YStatus = CommandEnums.InputPropertyStatus.Unlocked;
        }
    }
}
