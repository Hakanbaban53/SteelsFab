using System.ComponentModel;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.Shared.DrawingDialogs
{
    internal class PointStatus : INotifyPropertyChanged
    {
        private CommandEnums.InputPropertyStatus inputPropertyStatus;

        private CommandEnums.InputPropertyStatus inputPropertyStatus4;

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
            get => inputPropertyStatus4;
            set
            {
                inputPropertyStatus4 = value;
                OnPropertyChanged(nameof(YStatus));
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        public PointStatus()
        {
            Reset();
        }

        public PointStatus(CommandEnums.InputPropertyStatus inputPropertyStatus2, CommandEnums.InputPropertyStatus inputPropertyStatus3)
        {
            XStatus = inputPropertyStatus2;
            YStatus = inputPropertyStatus3;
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
