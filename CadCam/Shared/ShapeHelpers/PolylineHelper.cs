using System.Collections.Generic;

namespace SteelsCAM.CadCam.ShapeHelpers
{
    public class PolylineHelper
    {

        public static List<LineTool> DividePolyLineToLines(PolyLineTool polyLineTool_0)
        {
            List<LineTool> list = new();
            UnitPoint[] points = polyLineTool_0.PolyLineParam.Points;
            for (int i = 1; i < points.Length; i++)
            {
                UnitPoint p = points[i - 1];
                UnitPoint p2 = points[i];
                LineTool line = LineTool.GetLine(new LineParameter(p, p2));
                line.OperationMode = polyLineTool_0.OperationMode;
                list.Add(line);
            }
            return list;
        }

        public static double GetLength(UnitPoint[] unitPoint_0)
        {
            double num = 0.0;
            for (int i = 0; i < unitPoint_0.Length - 1; i++)
            {
                int num2 = i + 1;
                num += PointHelper.Distance(unitPoint_0[i], unitPoint_0[num2], bool_0: true).RoundToSmallPrecision();
            }
            return num;
        }
    }
}
