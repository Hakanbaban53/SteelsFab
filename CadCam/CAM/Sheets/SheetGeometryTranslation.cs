using System.Collections.Generic;

namespace SteelsCAM.CadCam
{
    public abstract partial class IDrawObject
    {
        public virtual void Move(UnitPoint offSet)
        {
            ShapeParam.AddOffset(offSet);
        }
    }

    public partial class CAMShapeTool
    {
        public override void Move(UnitPoint offSet)
        {
            _drawingOffset += offSet;
            CAMShapeParameter shape = CAMShapeParam;
            shape.ClosedShapeOuterLayer?.Move(offSet);
            foreach (CloseShapeTool contour in shape.ClosedShapeInnerObjects)
            {
                contour.Move(offSet);
            }

            foreach (CloseShapeTool contour in shape.MarkingShapes)
            {
                contour.Move(offSet);
            }

            foreach (CloseShapeTool contour in shape.OpenShapes)
            {
                contour.Move(offSet);
            }

            foreach (IDrawObject commonCut in shape.CommonCutObjects)
            {
                commonCut.Move(offSet);
            }

            shape.ClosedShapeOuterLayer?.MoveBevelContours(offSet);
            foreach (CloseShapeTool contour in shape.ClosedShapeInnerObjects)
            {
                contour.MoveBevelContours(offSet);
            }
        }
    }

    public partial class CloseShapeTool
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

    public partial class JoinTool
    {
        public override void Move(UnitPoint offSet)
        {
            JointToolParameter.AddOffset(offSet);
        }
    }
}
