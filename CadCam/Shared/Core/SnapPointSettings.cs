using System;
using System.Collections.Generic;
using ProtoBuf;

namespace SteelsCAM.CadCam
{
    [Serializable]
    [ProtoContract(SkipConstructor = true)]
    public class SnapPointSettings
    {
        [ProtoMember(1)]
        private bool? _VertexSnapPointEnable = null;

        [ProtoMember(2)]
        private bool? _MidPointSnapPointEnable = null;

        [ProtoMember(3)]
        private bool? _IntersectSnapPointEnable = null;

        [ProtoMember(4)]
        private bool? _CenterSnapPointEnable = null;

        [ProtoMember(5)]
        private bool? _QuadrantSnapPointEnable = null;

        [ProtoMember(6)]
        private bool? _DivisionSnapPointEnable = null;

        [ProtoMember(7)]
        private bool? _PerpendicularSnapPointEnable = null;

        [ProtoMember(8)]
        private bool? _TangentSnapPointEnable = null;

        [ProtoMember(9)]
        private bool? _NearestSnapPointEnable = null;

        [ProtoMember(10)]
        private bool? _NodeSnapPointEnable = null;

        [ProtoMember(11)]
        private bool? _TemporaryTrackSnapPointEnable = null;

        [ProtoMember(12)]
        private bool? _ExtensionSnapPointEnable = null;

        [ProtoMember(13)]
        private bool? _IsAcquisitionModeAutomatic = null;

        [ProtoMember(14)]
        private bool? _TrackOrthogonallyOnly = null;

        [ProtoMember(15, AsReference = true)]
        private List<double> _IncrementAngles;

        [ProtoMember(17)]
        private bool? _SnapPointEnable = null;

        [ProtoMember(16)]
        public double PolarDistance { get; set; }

        public bool VertexSnapPointEnable
        {
            get
            {
                if (!_VertexSnapPointEnable.HasValue)
                {
                    _VertexSnapPointEnable = true;
                }
                return _VertexSnapPointEnable.Value;
            }
            set
            {
                _VertexSnapPointEnable = value;
            }
        }

        public bool MidPointSnapPointEnable
        {
            get
            {
                if (!_MidPointSnapPointEnable.HasValue)
                {
                    _MidPointSnapPointEnable = true;
                }
                return _MidPointSnapPointEnable.Value;
            }
            set
            {
                _MidPointSnapPointEnable = value;
            }
        }

        public bool IntersectSnapPointEnable
        {
            get
            {
                if (!_IntersectSnapPointEnable.HasValue)
                {
                    _IntersectSnapPointEnable = true;
                }
                return _IntersectSnapPointEnable.Value;
            }
            set
            {
                _IntersectSnapPointEnable = value;
            }
        }

        public bool CenterSnapPointEnable
        {
            get
            {
                if (!_CenterSnapPointEnable.HasValue)
                {
                    _CenterSnapPointEnable = true;
                }
                return _CenterSnapPointEnable.Value;
            }
            set
            {
                _CenterSnapPointEnable = value;
            }
        }

        public bool QuadrantSnapPointEnable
        {
            get
            {
                if (!_QuadrantSnapPointEnable.HasValue)
                {
                    _QuadrantSnapPointEnable = true;
                }
                return _QuadrantSnapPointEnable.Value;
            }
            set
            {
                _QuadrantSnapPointEnable = value;
            }
        }

        public bool DivisionSnapPointEnable
        {
            get
            {
                if (!_DivisionSnapPointEnable.HasValue)
                {
                    _DivisionSnapPointEnable = true;
                }
                return _DivisionSnapPointEnable.Value;
            }
            set
            {
                _DivisionSnapPointEnable = value;
            }
        }

        public bool PerpendicularSnapPointEnable
        {
            get
            {
                if (!_PerpendicularSnapPointEnable.HasValue)
                {
                    _PerpendicularSnapPointEnable = true;
                }
                return _PerpendicularSnapPointEnable.Value;
            }
            set
            {
                _PerpendicularSnapPointEnable = value;
            }
        }

        public bool TangentSnapPointEnable
        {
            get
            {
                if (!_TangentSnapPointEnable.HasValue)
                {
                    _TangentSnapPointEnable = true;
                }
                return _TangentSnapPointEnable.Value;
            }
            set
            {
                _TangentSnapPointEnable = value;
            }
        }

        public bool NearestSnapPointEnable
        {
            get
            {
                if (!_NearestSnapPointEnable.HasValue)
                {
                    _NearestSnapPointEnable = false;
                }
                return _NearestSnapPointEnable.Value;
            }
            set
            {
                _NearestSnapPointEnable = value;
            }
        }

        public bool NodeSnapPointEnable
        {
            get
            {
                if (!_NodeSnapPointEnable.HasValue)
                {
                    _NodeSnapPointEnable = true;
                }
                return _NodeSnapPointEnable.Value;
            }
            set
            {
                _NodeSnapPointEnable = value;
            }
        }

        public bool TemporaryTrackSnapPointEnable
        {
            get
            {
                if (!_TemporaryTrackSnapPointEnable.HasValue)
                {
                    _TemporaryTrackSnapPointEnable = false;
                }
                return _TemporaryTrackSnapPointEnable.Value;
            }
            set
            {
                _TemporaryTrackSnapPointEnable = value;
            }
        }

        public bool ExtensionSnapPointEnable
        {
            get
            {
                if (!_ExtensionSnapPointEnable.HasValue)
                {
                    _ExtensionSnapPointEnable = false;
                }
                return _ExtensionSnapPointEnable.Value;
            }
            set
            {
                _ExtensionSnapPointEnable = value;
            }
        }

        public bool IsAcquisitionModeAutomatic
        {
            get
            {
                if (!_IsAcquisitionModeAutomatic.HasValue)
                {
                    _IsAcquisitionModeAutomatic = true;
                }
                return _IsAcquisitionModeAutomatic.Value;
            }
            set
            {
                _IsAcquisitionModeAutomatic = value;
            }
        }

        public bool TrackOrthogonallyOnly
        {
            get
            {
                if (!_TrackOrthogonallyOnly.HasValue)
                {
                    _TrackOrthogonallyOnly = true;
                }
                return _TrackOrthogonallyOnly.Value;
            }
            set
            {
                _TrackOrthogonallyOnly = value;
            }
        }

        public List<double> IncrementAngles
        {
            get
            {
                if (_IncrementAngles == null)
                {
                    _IncrementAngles = method_0();
                }
                return _IncrementAngles;
            }
            set
            {
                _IncrementAngles = value;
            }
        }

        public bool SnapPointEnable
        {
            get
            {
                if (!_SnapPointEnable.HasValue)
                {
                    _SnapPointEnable = true;
                }
                return _SnapPointEnable.Value;
            }
            set
            {
                _SnapPointEnable = value;
            }
        }

        public SnapPointSettings(bool bool_0)
        {
            _SnapPointEnable = true;
            _VertexSnapPointEnable = bool_0;
            _MidPointSnapPointEnable = bool_0;
            _IntersectSnapPointEnable = bool_0;
            _CenterSnapPointEnable = bool_0;
            _QuadrantSnapPointEnable = bool_0;
            _DivisionSnapPointEnable = bool_0;
            _PerpendicularSnapPointEnable = bool_0;
            _TangentSnapPointEnable = bool_0;
            _NearestSnapPointEnable = false;
            _NodeSnapPointEnable = bool_0;
            _TemporaryTrackSnapPointEnable = false;
            _ExtensionSnapPointEnable = false;
        }

        public bool IsAnySnapPointActive()
        {
            if (!SnapPointEnable || (!VertexSnapPointEnable && !MidPointSnapPointEnable && !CenterSnapPointEnable && !QuadrantSnapPointEnable && !DivisionSnapPointEnable && !NodeSnapPointEnable && !IntersectSnapPointEnable && !PerpendicularSnapPointEnable && !TangentSnapPointEnable && !NearestSnapPointEnable && !TemporaryTrackSnapPointEnable && !ExtensionSnapPointEnable))
            {
                return false;
            }
            return true;
        }

        internal List<double> method_0()
        {
            List<double> list = new();
            list.Add(90.0);
            return list;
        }
    }
}
