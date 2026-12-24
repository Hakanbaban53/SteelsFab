using Avalonia.Media;
using ProtoBuf;

namespace SteelsCAM.CadCam.Shared.Core
{
    internal sealed partial class Configuration
    {
        private static readonly string DefaultOpenShapeColorStr = Color.FromRgb(byte.MaxValue, 128, 0).ToString("X", null);
        private static readonly string DefaultToolPathColorStr = Color.FromRgb(244, 176, 74).ToString("X", null);
        private static readonly string DefaultLeadInColorStr = Color.FromRgb(0, 0, 0).ToString("X", null);
        private static readonly string DefaultLeadOutColorStr = Color.FromRgb(0, 0, 0).ToString("X", null);
        private static readonly string DefaultRemnantColorStr = Color.FromRgb(128, 0, byte.MaxValue).ToString("X", null);
        private static readonly string DefaultInvalidRemnantColorStr = Color.FromRgb(byte.MaxValue, byte.MaxValue, 128).ToString("X", null);
        private static readonly string DefaultBackgroundColorStr = Color.FromRgb(239, 239, 239).ToString("X", null);
        private static readonly string DefaultDrawingColorStr = Color.FromRgb(0, 0, 0).ToString("X", null);
        private static readonly string DefaultObjSelectColorStr = Color.FromRgb(0, 128, byte.MaxValue).ToString("X", null);
        private static readonly string DefaultMarkingColorStr = Color.FromRgb(0, 128, 64).ToString("X", null);
        private static readonly string DefaultSnapPointColorStr = Colors.Blue.ToString("X", null);
        private static readonly string DefaultTrackLineColorStr = Colors.Blue.ToString("X", null);
        private static readonly string DefaultAcquiredSnapPointColorStr = Colors.Green.ToString("X", null);
        private static readonly string DefaultDimensionColorStr = Color.FromRgb(0, 0, byte.MaxValue).ToString("X", null);
        private static readonly string DefaultGuideLineColorStr = Color.FromRgb(byte.MaxValue, 128, 64).ToString("X", null);
        private static readonly string DefaultPiercingHoleColorStr = Color.FromRgb(byte.MaxValue, 0, 0).ToString("X", null);
        private static readonly string DefaultBevelPiercingHoleColorStr = Colors.Orange.ToString("X", null);
        private static readonly string DefaultZeroPiercingHoleColorStr = Color.FromRgb(0, 0, 0).ToString("X", null);
        private static readonly string DefaultTopBevelColorStr = Color.FromRgb(byte.MaxValue, byte.MaxValue, 0).ToString("X", null);
        private static readonly string DefaultBottomBevelColorStr = Color.FromRgb(0, 0, byte.MaxValue).ToString("X", null);
        private static readonly string DefaultCutEdgeColorStr = Color.FromRgb(0, byte.MaxValue, 0).ToString("X", null);
        private static readonly string DefaultNotCutEdgeColorStr = Color.FromRgb(byte.MaxValue, 0, 0).ToString("X", null);
        private static readonly string DefaultCrossHairLinesColorStr = Color.FromRgb(128, 0, 128).ToString("X", null);

        [ProtoMember(1)]
        private string mOpenShapeColorStr = DefaultOpenShapeColorStr;

        [ProtoMember(2)]
        private string mToolPathColorStr = DefaultToolPathColorStr;

        [ProtoMember(3)]
        private string mLeadInColorStr = DefaultLeadInColorStr;

        [ProtoMember(4)]
        private string mLeadOutColorStr = DefaultLeadOutColorStr;

        [ProtoMember(5)]
        private string mRemnantColorStr = DefaultRemnantColorStr;

        [ProtoMember(6)]
        private string mInvalidRemnantColorStr = DefaultInvalidRemnantColorStr;

        [ProtoMember(7)]
        private string mBGColorStr = DefaultBackgroundColorStr;

        [ProtoMember(8)]
        private string mDGColorStr = DefaultDrawingColorStr;

        [ProtoMember(9)]
        private string mObjectColorStr = DefaultObjSelectColorStr;

        [ProtoMember(10)]
        private string mMarkingColorStr = DefaultMarkingColorStr;

        [ProtoMember(11)]
        private string mSnapPointColorStr = DefaultSnapPointColorStr;

        [ProtoMember(12)]
        private string mTrackLineColorStr = DefaultTrackLineColorStr;

        [ProtoMember(13)]
        private string mAcquiredSnapPointColorStr = DefaultAcquiredSnapPointColorStr;

        [ProtoMember(14)]
        private string mDimensionColorStr = DefaultDimensionColorStr;

        [ProtoMember(15)]
        private string mGuideLineColorStr = DefaultGuideLineColorStr;

        [ProtoMember(16)]
        private string mPiercingHoleColorStr = DefaultPiercingHoleColorStr;

        [ProtoMember(17)]
        private string mBevelPiercingHoleColorStr = DefaultBevelPiercingHoleColorStr;

        [ProtoMember(18)]
        private string mZeroPiercingHoleColorStr = DefaultZeroPiercingHoleColorStr;

        [ProtoMember(19)]
        private string mTopBevelColorStr = DefaultTopBevelColorStr;

        [ProtoMember(20)]
        private string mBottomBevelColorStr = DefaultBottomBevelColorStr;

        [ProtoMember(21)]
        private string mCutEdgeColorStr = DefaultCutEdgeColorStr;

        [ProtoMember(22)]
        private string mNotCutEdgeColorStr = DefaultNotCutEdgeColorStr;

        [ProtoMember(23)]
        private string mCrossHairLinesColorStr = DefaultCrossHairLinesColorStr;

        public Color BackgroundColor
        {
            get => Color.Parse((mBGColorStr ?? DefaultBackgroundColorStr).Trim());
            set => mBGColorStr = value.ToString("X", null);
        }

        public Color DrawingColor
        {
            get => Color.Parse((mDGColorStr ?? DefaultDrawingColorStr).Trim());
            set => mDGColorStr = value.ToString("X", null);
        }

        public Color SelectedObjectColor
        {
            get => Color.Parse((mObjectColorStr ?? DefaultObjSelectColorStr).Trim());
            set => mObjectColorStr = value.ToString("X", null);
        }

        public Color MarkingColor
        {
            get => Color.Parse((mMarkingColorStr ?? DefaultMarkingColorStr).Trim());
            set => mMarkingColorStr = value.ToString("X", null);
        }

        public Color OpenShapeColor
        {
            get => Color.Parse((mOpenShapeColorStr ?? DefaultOpenShapeColorStr).Trim());
            set => mOpenShapeColorStr = value.ToString("X", null);
        }

        public Color ToolPathColor
        {
            get => Color.Parse((mToolPathColorStr ?? DefaultToolPathColorStr).Trim());
            set => mToolPathColorStr = value.ToString("X", null);
        }

        public Color RemnantColor
        {
            get => Color.Parse((mRemnantColorStr ?? DefaultRemnantColorStr).Trim());
            set => mRemnantColorStr = value.ToString("X", null);
        }

        public Color InvalidRemnantColor
        {
            get => Color.Parse((mInvalidRemnantColorStr ?? DefaultInvalidRemnantColorStr).Trim());
            set => mInvalidRemnantColorStr = value.ToString("X", null);
        }

        public Color DimensionColor
        {
            get => Color.Parse((mDimensionColorStr ?? DefaultDimensionColorStr).Trim());
            set => mDimensionColorStr = value.ToString("X", null);
        }

        public Color GuideLineColor
        {
            get => Color.Parse((mGuideLineColorStr ?? DefaultGuideLineColorStr).Trim());
            set => mGuideLineColorStr = value.ToString("X", null);
        }

        public Color PiercingHoleColor
        {
            get => Color.Parse((mPiercingHoleColorStr ?? DefaultPiercingHoleColorStr).Trim());
            set => mPiercingHoleColorStr = value.ToString("X", null);
        }

        public Color BevelPiercingHoleColor
        {
            get => Color.Parse((mBevelPiercingHoleColorStr ?? DefaultBevelPiercingHoleColorStr).Trim());
            set => mBevelPiercingHoleColorStr = value.ToString("X", null);
        }

        public Color ZeroPiercingHoleColor
        {
            get => Color.Parse((mZeroPiercingHoleColorStr ?? DefaultZeroPiercingHoleColorStr).Trim());
            set => mZeroPiercingHoleColorStr = value.ToString("X", null);
        }

        public Color CrossHairLinesColor
        {
            get => Color.Parse((mCrossHairLinesColorStr ?? DefaultCrossHairLinesColorStr).Trim());
            set => mCrossHairLinesColorStr = value.ToString("X", null);
        }

        public Color TopBevelColor
        {
            get => Color.Parse((mTopBevelColorStr ?? DefaultTopBevelColorStr).Trim());
            set => mTopBevelColorStr = value.ToString("X", null);
        }

        public Color BottomBevelColor
        {
            get => Color.Parse((mBottomBevelColorStr ?? DefaultBottomBevelColorStr).Trim());
            set => mBottomBevelColorStr = value.ToString("X", null);
        }

        public Color CutEdgeColor
        {
            get => Color.Parse((mCutEdgeColorStr ?? DefaultCutEdgeColorStr).Trim());
            set => mCutEdgeColorStr = value.ToString("X", null);
        }

        public Color NotCutEdgeColor
        {
            get => Color.Parse((mNotCutEdgeColorStr ?? DefaultNotCutEdgeColorStr).Trim());
            set => mNotCutEdgeColorStr = value.ToString("X", null);
        }

        public Color SnapPointColor
        {
            get => Color.Parse((mSnapPointColorStr ?? DefaultSnapPointColorStr).Trim());
            set => mSnapPointColorStr = value.ToString("X", null);
        }

        public Color AcquiredSnapPointColor
        {
            get => Color.Parse((mAcquiredSnapPointColorStr ?? DefaultAcquiredSnapPointColorStr).Trim());
            set => mAcquiredSnapPointColorStr = value.ToString("X", null);
        }

        public Color TrackLineColor
        {
            get => Color.Parse((mTrackLineColorStr ?? DefaultTrackLineColorStr).Trim());
            set => mTrackLineColorStr = value.ToString("X", null);
        }

        public Color LeadInColor
        {
            get => Color.Parse((mLeadInColorStr ?? DefaultLeadInColorStr).Trim());
            set => mLeadInColorStr = value.ToString("X", null);
        }

        public Color LeadOutColor
        {
            get => Color.Parse((mLeadOutColorStr ?? DefaultLeadOutColorStr).Trim());
            set => mLeadOutColorStr = value.ToString("X", null);
        }
    }
}
