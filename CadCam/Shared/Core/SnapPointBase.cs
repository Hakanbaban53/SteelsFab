using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.Command;
using SteelsCAM.DrawingGeometry;

namespace SteelsCAM.CadCam
{
    public class SnapPointBase : ISnapPoint
    {
        protected UnitPoint mSnapPoint;

        protected RectangleF mBoundingRect;

        protected IDrawObject mOwner;

        [CompilerGenerated]
        private string string_0;

        [CompilerGenerated]
        private CommonEnums.SnapPointType snapPointType_0;

        [CompilerGenerated]
        private bool bool_0;

        public IDrawObject Owner => mOwner;

        public virtual UnitPoint SnapPoint => mSnapPoint;

        public virtual RectangleF BoundingRect => mBoundingRect;

        public virtual string Text
        {
            [CompilerGenerated]
            get
            {
                return string_0;
            }
            [CompilerGenerated]
            set
            {
                string_0 = value;
            }
        }

        public virtual CommonEnums.SnapPointType Type
        {
            [CompilerGenerated]
            get
            {
                return snapPointType_0;
            }
            [CompilerGenerated]
            set
            {
                snapPointType_0 = value;
            }
        }

        public virtual bool IsAcquired
        {
            [CompilerGenerated]
            get
            {
                return bool_0;
            }
            [CompilerGenerated]
            set
            {
                bool_0 = value;
            }
        }

        public SnapPointBase(IDrawObject idrawObject_0, UnitPoint unitPoint_0)
        {
            double num = 14.0;
            mOwner = idrawObject_0;
            mSnapPoint = unitPoint_0;
            mBoundingRect.X = unitPoint_0.X - 7.0;
            mBoundingRect.Y = unitPoint_0.Y - 7.0;
            mBoundingRect.Width = num;
            mBoundingRect.Height = num;
        }

        protected void SetText(string string_1)
        {
            Text = CommonFunction.GetUIMessage(string_1);
        }
    }
}
