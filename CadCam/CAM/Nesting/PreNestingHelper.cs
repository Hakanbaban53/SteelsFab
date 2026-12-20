using System.Collections.Generic;
using System.Linq;
using SteelsCAM.DrawingGeometry;

namespace SteelsCAM.CadCam.CAM.Nesting
{
    public class PreNestingHelper
    {
        private readonly Configuration configuration_0;
        private RectangleF rectangleF_0;

        private readonly double double_2;

        private readonly double double_3;

        private readonly List<List<CAMShapeTool>> list_0 = [];

        public PreNestingHelper()
        {
            configuration_0 = Configuration.GetConfiguration();
            rectangleF_0 = new RectangleF(0.0, 0.0, configuration_0.SheetWidth, configuration_0.SheetWidth);
            double_2 = configuration_0.DistanceBetweenShapes;
            double_3 = (double_2 - 1.0) / 2.0;
        }

        private List<CAMShapeTool> method_1(CAMShapeTool camshapeTool_0)
        {
            return [.. list_0.Find(list_0 => list_0.First().Id == camshapeTool_0.Id)];
        }

    }
}
