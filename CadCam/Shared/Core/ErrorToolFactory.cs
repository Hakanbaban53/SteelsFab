using SteelsFab.CadCam.CAM.Connections;
using System.Collections.Generic;
using System.Linq;

namespace SteelsFab.CadCam.Shared.Core
{
    internal static class ErrorToolFactory
    {

        public static IReadOnlyList<IntersectionErrorTool> CreateIntersectionErrorToolsV7(IntersectionErrorToolData intersectionErrorToolData)
        {
            List<IntersectionErrorTool> list = [];
            System.ArgumentNullException.ThrowIfNull(intersectionErrorToolData);
            IDrawObject drawingObject = intersectionErrorToolData.ShapesToCheck.First();
            IDrawObject intersectingDrawingObject = intersectionErrorToolData.ShapesToCheck.Last();
            ConnectionStatus targetObjectConnectionStatus = intersectionErrorToolData.GetTargetObjectConnectionStatus();
            ConnectionStatus intersectingObjectConnectionStatus = intersectionErrorToolData.GetIntersectingObjectConnectionStatus();
            for (int i = 0; i < intersectionErrorToolData.IntersectionPoints.Count; i++)
            {
                IntersectionErrorTool errorTool = IntersectionErrorTool.GetErrorTool(new IntersectionErrorParameter(intersectionErrorToolData.IntersectionPoints[i], drawingObject, intersectingDrawingObject, targetObjectConnectionStatus, intersectingObjectConnectionStatus));
                if (errorTool != null)
                {
                    list.Add(errorTool);
                }
            }
            return list;
        }

        public static IReadOnlyList<ConnectionErrorTool>? CreateConnectionErrorToolV7(ConnectionErrorToolData connectionErrorToolData)
        {
            System.ArgumentNullException.ThrowIfNull(connectionErrorToolData);
            ConnectionErrorTool errorTool = ConnectionErrorTool.GetErrorTool(new ConnectionErrorParameter(connectionErrorToolData.DisConnectedPointType, connectionErrorToolData.TargetPoint, connectionErrorToolData.ShapesToCheck.First(), connectionErrorToolData.ConnectionStatus));
            if (errorTool == null)
            {
                return null;
            }
            List<ConnectionErrorTool> list = [errorTool];
            return list;
        }

        public static IReadOnlyList<OverlapErrorTool>? CreateOverlappingErrorToolV7(OverlapErrorToolData overlapErrorToolData)
        {
            System.ArgumentNullException.ThrowIfNull(overlapErrorToolData);
            OverlapErrorTool errorTool = OverlapErrorTool.GetErrorTool(new OverlapErrorParameter(overlapErrorToolData.IsFullOverlap, overlapErrorToolData.TargetPoint, overlapErrorToolData.ShapesToCheck.First(), overlapErrorToolData.ShapesToCheck.Last()));
            if (errorTool == null)
            {
                return null;
            }
            List<OverlapErrorTool> list = [errorTool];
            return list;
        }

        public static IReadOnlyList<MultipleParentErrorTool> CreateMultipleParentErrorToolsV7(MultipleParentErrorToolData multipleParentErrorToolData)
        {
            List<MultipleParentErrorTool> list = [];
            System.ArgumentNullException.ThrowIfNull(multipleParentErrorToolData);
            MultipleParentErrorTool errorTool = MultipleParentErrorTool.GetErrorTool(new MultipleParentErrorParameter(multipleParentErrorToolData.ShapesToCheck));
            if (errorTool != null)
            {
                list.Add(errorTool);
            }
            return list;
        }
    }
}
