using System.Collections.Generic;
using System.Linq;

namespace SteelsCAM.CadCam
{
    public class ErrorToolFactory
    {

        public static List<IntersectionErrorTool> CreateIntersectionErrorToolsV7(IntersectionErrorToolData intersectionErrorToolData_0)
        {
            List<IntersectionErrorTool> list = new();
            IDrawObject drawingObject = intersectionErrorToolData_0.ShapesToCheck.First();
            IDrawObject intersectingDrawingObject = intersectionErrorToolData_0.ShapesToCheck.Last();
            ConnectionStatus targetObjectConnectionStatus = intersectionErrorToolData_0.GetTargetObjectConnectionStatus();
            ConnectionStatus intersectingObjectConnectionStatus = intersectionErrorToolData_0.GetIntersectingObjectConnectionStatus();
            for (int i = 0; i < intersectionErrorToolData_0.IntersectionPoints.Count; i++)
            {
                IntersectionErrorTool errorTool = IntersectionErrorTool.GetErrorTool(new IntersectionErrorParameter(intersectionErrorToolData_0.IntersectionPoints[i], drawingObject, intersectingDrawingObject, targetObjectConnectionStatus, intersectingObjectConnectionStatus));
                if (errorTool != null)
                {
                    list.Add(errorTool);
                }
            }
            return list;
        }

        public static List<ConnectionErrorTool> CreateConnectionErrorToolV7(ConnectionErrorToolData connectionErrorToolData_0)
        {
            ConnectionErrorTool errorTool = ConnectionErrorTool.GetErrorTool(new ConnectionErrorParameter(connectionErrorToolData_0.DisConnectedPointType, connectionErrorToolData_0.TargetPoint, connectionErrorToolData_0.ShapesToCheck.First(), connectionErrorToolData_0.ConnectionStatus));
            if (errorTool == null)
            {
                return null;
            }
            List<ConnectionErrorTool> list = new();
            list.Add(errorTool);
            return list;
        }

        public static List<OverlapErrorTool> CreateOverlappingErrorToolV7(OverlapErrorToolData overlapErrorToolData_0)
        {
            OverlapErrorTool errorTool = OverlapErrorTool.GetErrorTool(new OverlapErrorParameter(overlapErrorToolData_0.IsFullOverlap, overlapErrorToolData_0.TargetPoint, overlapErrorToolData_0.ShapesToCheck.First(), overlapErrorToolData_0.ShapesToCheck.Last()));
            if (errorTool == null)
            {
                return null;
            }
            List<OverlapErrorTool> list = new();
            list.Add(errorTool);
            return list;
        }

        public static List<MultipleParentErrorTool> CreateMultipleParentErrorToolsV7(MultipleParentErrorToolData multipleParentErrorToolData_0)
        {
            List<MultipleParentErrorTool> list = new();
            MultipleParentErrorTool errorTool = MultipleParentErrorTool.GetErrorTool(new MultipleParentErrorParameter(multipleParentErrorToolData_0.ShapesToCheck));
            if (errorTool != null)
            {
                list.Add(errorTool);
            }
            return list;
        }
    }
}
