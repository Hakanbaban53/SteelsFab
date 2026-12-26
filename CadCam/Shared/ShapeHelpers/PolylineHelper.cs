using SteelsFab.CadCam.Shared.Core;
using System.Collections.Generic;

namespace SteelsFab.CadCam.Shared.ShapeHelpers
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

        public static double GetLength(UnitPoint[] unitPoints)
        {
            double num = 0.0;
            System.ArgumentNullException.ThrowIfNull(unitPoints);
            for (int i = 0; i < unitPoints.Length - 1; i++)
            {
                int nextIndex = i + 1;
                num += PointHelper.Distance(unitPoints[i], unitPoints[nextIndex], isRounded: true).RoundToSmallPrecision();
            }
            return num;
        }
    }
}
