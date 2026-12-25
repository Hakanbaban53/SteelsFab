using SteelsFab.CadCam.Shared.Core;

namespace SteelsFab.CadCam.CAM.Parts
{
    internal partial class CAMShapeTool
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
}
