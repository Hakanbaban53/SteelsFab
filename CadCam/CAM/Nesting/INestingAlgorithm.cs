using System.Collections.Generic;
using SteelsCAM.DrawingGeometry;

namespace SteelsCAM.CadCam.CAM.Nesting
{
    public interface INestingAlgorithm
    {
        RectangleF CanvasRectangle { get; set; }

        List<CAMShapeTool> GetNestedShapes(List<CAMShapeTool> lstCloseShapes, ICanvas canvas, NestingTaskContext nestingTaskContext);
    }
}
