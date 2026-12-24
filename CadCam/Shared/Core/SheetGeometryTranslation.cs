using System.Collections.Generic;

namespace SteelsCAM.CadCam.Shared.Core
{
    internal abstract partial class IDrawObject
    {
        public virtual void Move(UnitPoint offSet)
        {
            ShapeParam.AddOffset(offSet);
        }
    }

    internal partial class CloseShapeTool
    {
        public override void Move(UnitPoint offSet)
        {
            GeometryOffset += offSet;
        }

        internal void MoveBevelContours(UnitPoint offset)
        {
            TopBevelCloseShape?.Move(offset);
            BottomBevelCloseShape?.Move(offset);
        }

        internal IEnumerable<CloseShapeTool> StoredBevelContours()
        {
            if (mTopBevelCloseShape != null)
            {
                yield return mTopBevelCloseShape;
            }

            if (mBottomBevelCloseShape != null)
            {
                yield return mBottomBevelCloseShape;
            }
        }
    }

    internal partial class JoinTool
    {
        public override void Move(UnitPoint offSet)
        {
            JointToolParameter.AddOffset(offSet);
        }
    }
}
