using System;
using ProtoBuf;

namespace SteelsCAM.CadCam.Shared.Core
{
    [Serializable]
    [ProtoContract]
    internal class ScaleInputParam
    {
        [ProtoMember(1)]
        private double _scalingFactor;

        [ProtoMember(2)]
        private double _currentScalingFactor;

        [ProtoMember(3)]
        private double _desiredScalingFactor;

        [LocalizedDisplayName("SCALE_VALUE")]
        [IsUnsignedDouble(true)]
        [LocCategory("SCALE")]
        public double ScalingFactor
        {
            get => _scalingFactor; set => _scalingFactor = value;
        }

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
            _scalingFactor = 1.0;
            _currentScalingFactor = 1.0;
            _desiredScalingFactor = 1.0;
        }

        internal void UpdateScaleFromDimensions()
        {
            ScalingFactor = _currentScalingFactor != 0.0 && _desiredScalingFactor != 0.0 ? _desiredScalingFactor / _currentScalingFactor : 1.0;
        }
    }
}
