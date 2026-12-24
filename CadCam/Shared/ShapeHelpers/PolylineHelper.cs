using SteelsCAM.CadCam.Shared.Core;
using System.Collections.Generic;

namespace SteelsCAM.CadCam.Shared.ShapeHelpers
{
    internal static class PolylineHelper
    {

        public static List<LineTool> DividePolyLineToLines(PolyLineTool polyLineTool0)
        {
            List<LineTool> list = [];
            System.ArgumentNullException.ThrowIfNull(polyLineTool0);
            UnitPoint[] points = polyLineTool0.PolyLineParam.Points;
            for (int i = 1; i < points.Length; i++)
            {
                UnitPoint p = points[i - 1];
                UnitPoint p2 = points[i];
                LineTool line = LineTool.GetLine(new LineParameter(p, p2));
                line.OperationMode = polyLineTool0.OperationMode;
                list.Add(line);
            }
            return list;
        }

        public static double GetLength(UnitPoint[] unitPoint0)
        {
            double num = 0.0;
            System.ArgumentNullException.ThrowIfNull(unitPoint0);
            for (int i = 0; i < unitPoint0.Length - 1; i++)
            {
                int num2 = i + 1;
                num += PointHelper.Distance(unitPoint0[i], unitPoint0[num2], bool0: true).RoundToSmallPrecision();
            }
            return num;
        }
    }
}
