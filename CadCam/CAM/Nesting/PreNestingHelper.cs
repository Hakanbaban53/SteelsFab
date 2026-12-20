using System.Collections.Generic;
using System.Linq;
using SteelsCAM.DrawingGeometry;

namespace SteelsCAM.CadCam.CAM.Nesting
{
    public class PreNestingHelper
    {
        private Configuration configuration_0;

        private double double_0 = 1.0;

        private double double_1 = 1.0;

        private RectangleF rectangleF_0;

        private double double_2;

        private double double_3;

        private List<List<CAMShapeTool>> list_0 = new();

        public PreNestingHelper()
        {
            configuration_0 = Configuration.GetConfiguration();
            rectangleF_0 = new RectangleF(0.0, 0.0, configuration_0.SheetWidth, configuration_0.SheetWidth);
            double_2 = configuration_0.DistanceBetweenShapes;
            double_3 = (double_2 - 1.0) / 2.0;
        }

        private List<CAMShapeTool> method_0(CAMShapeTool camshapeTool_0)
        {
            List<CAMShapeTool> list = new();
            List<CAMShapeTool> list_ = method_1(camshapeTool_0);
            NestingHelper.FilterRotations(ref list_, rectangleF_0);
            if (list_.Count == 0)
            {
                return null;
            }
            list_.ForEach((CAMShapeTool camshapeTool_1) =>
            {
                NestingHelper.MoveAndUpdateShape(ref camshapeTool_1, new UnitPoint(0.0 - camshapeTool_1.CurrentLocation.Left, 0.0 - camshapeTool_1.CurrentLocation.Top));
            });
            int int_0 = NestingHelper.FindOptimumRotation(list_);
            CAMShapeTool cAMShapeTool = list_.Find((CAMShapeTool cAMShapeTool3) => cAMShapeTool3.Rotation == int_0);
            list.Add(cAMShapeTool);
            double double_0 = cAMShapeTool.RotationAngle + 180.0;
            CAMShapeTool cAMShapeTool2 = list_.FirstOrDefault((CAMShapeTool cAMShapeTool3) => cAMShapeTool3.RotationAngle == double_0);
            if (cAMShapeTool2 == null)
            {
                return list;
            }
            list.Add(cAMShapeTool2);
            return list;
        }

        private List<CAMShapeTool> method_1(CAMShapeTool camshapeTool_0)
        {
            return list_0.Find((List<CAMShapeTool> list_0) => list_0.First().Id == camshapeTool_0.Id).ToList();
        }

    }
}
