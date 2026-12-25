using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using SteelsFab.CadCam.Shared.UndoRedo;
using System.Linq;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.CAM.Bevel;

namespace SteelsFab.CadCam.CAM.Commands
{
    /// <summary>Puts bevel settings on drawing objects, shared by the bevel commands.</summary>
    internal static class BevelAssignment
    {
        public static void Assign(IDrawObject drawingObject, IBevel newBevel, ref bool changed)
        {
            if (!BevelShapeHelper.includeGeneratedObjects && drawingObject.ShapeParam.IsGeneratedObject())
            {
                return;
            }
            if (drawingObject.ShapeParam.Bevel != null && drawingObject.ShapeParam.HasBevel())
            {
                IBevel bevel = BevelShapeHelper.CloneBevelParameters(drawingObject.ShapeParam.Bevel);
                bool topChanged = false;
                bool sideChanged = false;
                bool bottomChanged = false;
                if (bevel.AppliedOn != newBevel.AppliedOn)
                {
                    changed = true;
                    drawingObject.ShapeParam.Bevel.AppliedOn = newBevel.AppliedOn;
                }
                if (bevel.TopAngle != newBevel.TopAngle || bevel.TopHeight != newBevel.TopHeight)
                {
                    topChanged = true;
                    changed = true;
                    drawingObject.ShapeParam.Bevel.AppliedOn = newBevel.AppliedOn;
                    drawingObject.ShapeParam.Bevel.TopAngle = newBevel.TopAngle;
                    drawingObject.ShapeParam.Bevel.TopHeight = newBevel.TopHeight;
                    drawingObject.ShapeParam.Bevel.OffsetTopBevel = true;
                }
                if (bevel.SideHeight != newBevel.SideHeight)
                {
                    sideChanged = true;
                    changed = true;
                    drawingObject.ShapeParam.Bevel.AppliedOn = newBevel.AppliedOn;
                    drawingObject.ShapeParam.Bevel.SideHeight = newBevel.SideHeight;
                }
                if (bevel.BottomAngle != newBevel.BottomAngle || bevel.BottomHeight != newBevel.BottomHeight)
                {
                    bottomChanged = true;
                    changed = true;
                    drawingObject.ShapeParam.Bevel.AppliedOn = newBevel.AppliedOn;
                    drawingObject.ShapeParam.Bevel.BottomAngle = newBevel.BottomAngle;
                    drawingObject.ShapeParam.Bevel.BottomHeight = newBevel.BottomHeight;
                    drawingObject.ShapeParam.Bevel.OffsetBottomBevel = true;
                }
                if (!bottomChanged && (topChanged || sideChanged))
                {
                    changed = true;
                    drawingObject.ShapeParam.Bevel.AppliedOn = newBevel.AppliedOn;
                    drawingObject.ShapeParam.Bevel.OffsetBottomBevel = true;
                }
            }
            else
            {
                drawingObject.ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(newBevel);
                drawingObject.ShapeParam.Bevel.OffsetTopBevel = true;
                if (newBevel.TopAngle == 0.0 || newBevel.TopHeight == 0.0)
                {
                    drawingObject.ShapeParam.Bevel.OffsetTopBevel = false;
                }
                drawingObject.ShapeParam.Bevel.OffsetBottomBevel = true;
                if (newBevel.BottomAngle == 0.0 || newBevel.BottomHeight == 0.0)
                {
                    drawingObject.ShapeParam.Bevel.OffsetBottomBevel = false;
                }
                changed = true;
            }
        }

        /// <summary>Bevels the outline and the holes of the shape, recording an undo step for each contour that changed.</summary>
        public static void AssignToShape(ICanvas canvas, CAMShapeTool shape, IBevel bevel, ref bool changed)
        {
            CloseShapeTool outer = shape.CAMShapeParam.RequireClosedShapeOuterLayer();
            foreach (CloseShapeTool contour in new[] { outer }.Concat(shape.CAMShapeParam.ClosedShapeInnerObjects))
            {
                CloseShapeTool before = ShapeHelper.CloneCloseShapeWithSameId(contour, bool0: true);
                foreach (IDrawObject drawingObject in contour.CloseShapeParam.DrawingObjects)
                {
                    Assign(drawingObject, bevel, ref changed);
                }
                if (changed)
                {
                    canvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoBevelContourOffset(shape.UniqueID, contour.Id, before.TopBevelCloseShape, before.BottomBevelCloseShape, before.CloseShapeParam.DrawingObjects));
                }
                changed = false;
            }
        }
    }
}
