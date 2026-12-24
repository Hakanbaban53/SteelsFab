using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.Shared.Core;
using System.Collections.Generic;

namespace SteelsCAM.CadCam.CAM.Nesting
{
    internal interface IGroupedNestingAlgorithm : INestingAlgorithm
    {
        List<CAMShapeTool> StartNestingMain(List<NestingShapeGroup> lstNestingShapeGroup, List<CAMShapeTool> lstCloseShapes, ICanvas canvas, NestingTaskContext nestingTaskContext);
    }
}
