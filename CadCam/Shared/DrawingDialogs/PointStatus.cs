using System.ComponentModel;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.Shared.DrawingDialogs
{
    internal class PointStatus : INotifyPropertyChanged
    {
        private CommandEnums.InputPropertyStatus inputPropertyStatus;

        private CommandEnums.InputPropertyStatus inputPropertyStatus_1;

        public CommandEnums.InputPropertyStatus XStatus
        {
            get => inputPropertyStatus;
            set
            {
                inputPropertyStatus = value;
                OnPropertyChanged("XStatus");
            }
        }

        public CommandEnums.InputPropertyStatus YStatus
        {
            get => inputPropertyStatus_1;
            set
            {
                inputPropertyStatus_1 = value;
                OnPropertyChanged("YStatus");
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

        protected void OnPropertyChanged(string string0)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(string0));
        }

        public void Reset()
        {
            XStatus = CommandEnums.InputPropertyStatus.Unlocked;
            YStatus = CommandEnums.InputPropertyStatus.Unlocked;
        }
    }
}
