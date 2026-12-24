using SteelsCAM.CadCam.CAM.Connections;
using System.Collections.Generic;
using System.Linq;

namespace SteelsCAM.CadCam.Shared.Core
{
    internal static class ErrorToolFactory
    {

        public static IReadOnlyList<IntersectionErrorTool> CreateIntersectionErrorToolsV7(IntersectionErrorToolData intersectionErrorToolData0)
        {
            List<IntersectionErrorTool> list = [];
            System.ArgumentNullException.ThrowIfNull(intersectionErrorToolData0);
            IDrawObject drawingObject = intersectionErrorToolData0.ShapesToCheck.First();
            IDrawObject intersectingDrawingObject = intersectionErrorToolData0.ShapesToCheck.Last();
            ConnectionStatus targetObjectConnectionStatus = intersectionErrorToolData0.GetTargetObjectConnectionStatus();
            ConnectionStatus intersectingObjectConnectionStatus = intersectionErrorToolData0.GetIntersectingObjectConnectionStatus();
            for (int i = 0; i < intersectionErrorToolData0.IntersectionPoints.Count; i++)
            {
                IntersectionErrorTool errorTool = IntersectionErrorTool.GetErrorTool(new IntersectionErrorParameter(intersectionErrorToolData0.IntersectionPoints[i], drawingObject, intersectingDrawingObject, targetObjectConnectionStatus, intersectingObjectConnectionStatus));
                if (errorTool != null)
                {
                    list.Add(errorTool);
                }
            }
            return list;
        }

        public static IReadOnlyList<ConnectionErrorTool>? CreateConnectionErrorToolV7(ConnectionErrorToolData connectionErrorToolData0)
        {
            System.ArgumentNullException.ThrowIfNull(connectionErrorToolData0);
            ConnectionErrorTool errorTool = ConnectionErrorTool.GetErrorTool(new ConnectionErrorParameter(connectionErrorToolData0.DisConnectedPointType, connectionErrorToolData0.TargetPoint, connectionErrorToolData0.ShapesToCheck.First(), connectionErrorToolData0.ConnectionStatus));
            if (errorTool == null)
            {
                return null;
            }
            List<ConnectionErrorTool> list = [errorTool];
            return list;
        }

        public static IReadOnlyList<OverlapErrorTool>? CreateOverlappingErrorToolV7(OverlapErrorToolData overlapErrorToolData0)
        {
            System.ArgumentNullException.ThrowIfNull(overlapErrorToolData0);
            OverlapErrorTool errorTool = OverlapErrorTool.GetErrorTool(new OverlapErrorParameter(overlapErrorToolData0.IsFullOverlap, overlapErrorToolData0.TargetPoint, overlapErrorToolData0.ShapesToCheck.First(), overlapErrorToolData0.ShapesToCheck.Last()));
            if (errorTool == null)
            {
                return null;
            }
            List<OverlapErrorTool> list = [errorTool];
            return list;
        }

        public static IReadOnlyList<MultipleParentErrorTool> CreateMultipleParentErrorToolsV7(MultipleParentErrorToolData multipleParentErrorToolData0)
        {
            List<MultipleParentErrorTool> list = [];
            System.ArgumentNullException.ThrowIfNull(multipleParentErrorToolData0);
            MultipleParentErrorTool errorTool = MultipleParentErrorTool.GetErrorTool(new MultipleParentErrorParameter(multipleParentErrorToolData0.ShapesToCheck));
            if (errorTool != null)
            {
                list.Add(errorTool);
            }
            return list;
        }
    }
}
