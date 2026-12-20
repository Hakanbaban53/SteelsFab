using System;
using ProtoBuf;

namespace SteelsCAM.CadCam
{
    [Serializable]
    [ProtoContract]
    public class ScaleInputParam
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
            get
            {
                return _scalingFactor;
            }
            set
            {
                _scalingFactor = value;
            }
        }

        [IsUnsignedDouble(true)]
        [LocalizedDisplayName("CURRENT_DIMENSION")]
        [LocCategory("CURRENT_DESIRED_DIMENSIONS")]
        public double CurrentScalingFactor
        {
            get
            {
                return _currentScalingFactor;
            }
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
            get
            {
                return _desiredScalingFactor;
            }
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
            if (_currentScalingFactor != 0.0 && _desiredScalingFactor != 0.0)
            {
                ScalingFactor = _desiredScalingFactor / _currentScalingFactor;
            }
            else
            {
                ScalingFactor = 1.0;
            }
        }
    }
}
