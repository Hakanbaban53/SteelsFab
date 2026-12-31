using SteelsFab.CadCam.Shared.Graphics.Geometry;

namespace SteelsFab.CadCam.Shared.Core
{
    internal class Edge
    {
        private RectangleF mBoundingBox = RectangleF.Null;

        private LWBoundingBox? mlwBoundingBox;

        public UnitPoint StartPoint { get; set; }

        public UnitPoint EndPoint { get; set; }

        public RectangleF BoundingBox
        {
            get
            {
                if (mBoundingBox.IsNull)
                {
                    mBoundingBox = ScreenUtils.GetRect(StartPoint, EndPoint);
                }
                return mBoundingBox;
            }
        }

        public LWBoundingBox LWBoundingBox
        {
            get
            {
                mlwBoundingBox ??= LWBoundingBox.GetLWBoundingBox(BoundingBox);
                return mlwBoundingBox;
            }
        }

        public void Add(UnitPoint unitPoint)
        {
            StartPoint = StartPoint.Add(unitPoint);
            EndPoint = EndPoint.Add(unitPoint);
        }
    }
}
