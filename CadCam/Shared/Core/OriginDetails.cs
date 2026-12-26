using System.ComponentModel;

namespace SteelsFab.CadCam.Shared.Core
{
    internal class OriginDetails : INotifyPropertyChanged
    {

        private UnitPoint currentOriginPoint;

        private UnitPoint newOriginPoint;

        private UnitPoint CurrentOriginPointState
        {
            get => currentOriginPoint;
            set => currentOriginPoint = value;
        }

        private UnitPoint NewOriginPointState
        {
            get => newOriginPoint;
            set => newOriginPoint = value;
        }

        public bool PickOriginPoint { get; set; }

        public UnitPoint CurrentOriginPoint
        {
            get => CurrentOriginPointState;
            set
            {
                CurrentOriginPointState = value;
                OnPropertyChanged(nameof(CurrentOriginPoint));
            }
        }

        public UnitPoint NewOriginPoint
        {
            get => NewOriginPointState;
            set
            {
                NewOriginPointState = value;
                OnPropertyChanged(nameof(NewOriginPoint));
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        public OriginDetails(UnitPoint origin)
        {
            CurrentOriginPoint = origin;
            NewOriginPoint = origin;
        }

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
