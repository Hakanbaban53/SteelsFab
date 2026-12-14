using System.Collections.Generic;

namespace SteelsCAM.CadCam.CAM.Nesting;

public interface INestingAlgorithmV6 : INestingAlgorithm
{
	List<CAMShapeTool> StartNestingMain(List<NestingShapeGroup> lstNestingShapeGroup, List<CAMShapeTool> lstCloseShapes, ICanvas canvas, NestingTaskContext nestingTaskContext);
}
