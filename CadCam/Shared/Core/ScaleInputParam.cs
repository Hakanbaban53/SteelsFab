using SteelsCAM.CadCam.Shared.ImportExport;
using ProtoBuf;

namespace SteelsCAM.CadCam.Shared.Core
{
    [ProtoContract]
    internal class ScaleInputParam
    {
        [ProtoMember(2)]
        private double _currentScalingFactor;

        [ProtoMember(3)]
        private double _desiredScalingFactor;

        [field: ProtoMember(1)]
        [LocalizedDisplayName("SCALE_VALUE")]
        [IsUnsignedDouble(true)]
        [LocCategory("SCALE")]
        [LegacyName("_scalingFactor")]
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
