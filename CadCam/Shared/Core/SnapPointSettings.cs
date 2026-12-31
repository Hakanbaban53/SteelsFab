using System.Collections.Generic;

namespace SteelsFab.CadCam.Shared.Core
{
    internal class SnapPointSettings(bool vertexEnabled)
    {
        private bool? _VertexSnapPointEnable = vertexEnabled;

        private bool? _MidPointSnapPointEnable = vertexEnabled;

        private bool? _IntersectSnapPointEnable = vertexEnabled;

        private bool? _CenterSnapPointEnable = vertexEnabled;

        private bool? _QuadrantSnapPointEnable = vertexEnabled;

        private bool? _DivisionSnapPointEnable = vertexEnabled;

        private bool? _PerpendicularSnapPointEnable = vertexEnabled;

        private bool? _TangentSnapPointEnable = vertexEnabled;

        private bool? _NearestSnapPointEnable = false;

        private bool? _NodeSnapPointEnable = vertexEnabled;

        private bool? _TemporaryTrackSnapPointEnable = false;

        private bool? _ExtensionSnapPointEnable = false;

        private bool? _IsAcquisitionModeAutomatic;

        private bool? _TrackOrthogonallyOnly;

        private List<double>? _IncrementAngles;

        private bool? _SnapPointEnable = true;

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

            set => _VertexSnapPointEnable = value;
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

            set => _MidPointSnapPointEnable = value;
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

            set => _IntersectSnapPointEnable = value;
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

            set => _CenterSnapPointEnable = value;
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

            set => _QuadrantSnapPointEnable = value;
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

            set => _DivisionSnapPointEnable = value;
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

            set => _PerpendicularSnapPointEnable = value;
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

            set => _TangentSnapPointEnable = value;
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

            set => _NearestSnapPointEnable = value;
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

            set => _NodeSnapPointEnable = value;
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

            set => _TemporaryTrackSnapPointEnable = value;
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

            set => _ExtensionSnapPointEnable = value;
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

            set => _IsAcquisitionModeAutomatic = value;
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

            set => _TrackOrthogonallyOnly = value;
        }

        public List<double> IncrementAngles
        {
            get
            {
                _IncrementAngles ??= GetDefaultTrackingAngles();
                return _IncrementAngles;
            }

            set => _IncrementAngles = value;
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

            set => _SnapPointEnable = value;
        }

        public bool IsAnySnapPointActive()
        {
            return SnapPointEnable && (VertexSnapPointEnable || MidPointSnapPointEnable || CenterSnapPointEnable || QuadrantSnapPointEnable || DivisionSnapPointEnable || NodeSnapPointEnable || IntersectSnapPointEnable || PerpendicularSnapPointEnable || TangentSnapPointEnable || NearestSnapPointEnable || TemporaryTrackSnapPointEnable || ExtensionSnapPointEnable);
        }

        internal static List<double> GetDefaultTrackingAngles()
        {
            List<double> list = [90.0];
            return list;
        }
    }
}
