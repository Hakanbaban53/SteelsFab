using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.Shared.Core;
using SteelsCAM.CadCam.Shared.Graphics.Geometry;
using System.Collections.Generic;

namespace SteelsCAM.CadCam.CAM.Nesting
{
    internal interface INestingAlgorithm
    {
        RectangleF CanvasRectangle { get; set; }

        List<CAMShapeTool> GetNestedShapes(List<CAMShapeTool> lstCloseShapes, ICanvas canvas, NestingTaskContext nestingTaskContext);
    }
}
