namespace SteelsFab.CadCam.Shared.Core
{
    internal class ScaleInputParam
    {
        private double _currentScalingFactor;

        private double _desiredScalingFactor;

        [LocalizedDisplayName("SCALE_VALUE")]
        [IsUnsignedDouble(true)]
        [LocCategory("SCALE")]
        public double ScalingFactor { get; set; }

        [IsUnsignedDouble(true)]
        [LocalizedDisplayName("CURRENT_DIMENSION")]
        [LocCategory("CURRENT_DESIRED_DIMENSIONS")]
        public double CurrentScalingFactor
        {
            get => _currentScalingFactor;
            set
            {
                _currentScalingFactor = value;
                UpdateScaleFromDimensions();
            }
        }

        [IsUnsignedDouble(true)]
        [LocalizedDisplayName("DESIRED_DIMENSION")]
        [LocCategory("CURRENT_DESIRED_DIMENSIONS")]
        public double DesiredScalingFactor
        {
            get => _desiredScalingFactor;
            set
            {
                _desiredScalingFactor = value;
                UpdateScaleFromDimensions();
            }
        }

        public ScaleInputParam()
        {
            ScalingFactor = 1.0;
            _currentScalingFactor = 1.0;
            _desiredScalingFactor = 1.0;
        }

        internal void UpdateScaleFromDimensions()
        {
            ScalingFactor = _currentScalingFactor != 0.0 && _desiredScalingFactor != 0.0 ? _desiredScalingFactor / _currentScalingFactor : 1.0;
        }
    }
}
