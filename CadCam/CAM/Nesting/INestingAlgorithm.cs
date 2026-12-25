using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using System.Collections.Generic;

namespace SteelsFab.CadCam.CAM.Nesting
{
    internal interface INestingAlgorithm
    {
        RectangleF CanvasRectangle { get; set; }

        List<CAMShapeTool> GetNestedShapes(List<CAMShapeTool> lstCloseShapes, ICanvas canvas, NestingTaskContext nestingTaskContext);
    }
}
