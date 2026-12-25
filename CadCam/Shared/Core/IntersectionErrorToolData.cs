using SteelsFab.CadCam.CAM.Connections;
using System.Collections.Generic;

namespace SteelsFab.CadCam.Shared.Core
{
    internal class IntersectionErrorToolData : ErrorToolData
    {
        private readonly QuadrantDrawingObjectConnectionData? targetConnection;

        private readonly QuadrantDrawingObjectConnectionData? intersectingConnection;

        public List<UnitPoint> IntersectionPoints { get; private set; }

        public bool IsMultipleConnectionError { get; set; }

        public IntersectionErrorToolData(IDrawObject first, IDrawObject second, List<UnitPoint> intersectionPoints)
            : base(ErrorToolType.Intersection)
        {
            IntersectionPoints = intersectionPoints;
            ShapesToCheck.Add(first);
            ShapesToCheck.Add(second);
            IsMultipleConnectionError = false;
        }

        public IntersectionErrorToolData(IDrawObject first, IDrawObject second, QuadrantDrawingObjectConnectionData target, QuadrantDrawingObjectConnectionData intersecting, List<UnitPoint> intersectionPoints, bool isMultipleConnectionError = false)
            : base(ErrorToolType.Intersection)
        {
            targetConnection = target;
            intersectingConnection = intersecting;
            IntersectionPoints = intersectionPoints;
            ShapesToCheck.Add(first);
            ShapesToCheck.Add(second);
            IsMultipleConnectionError = isMultipleConnectionError;
        }

        public ConnectionStatus GetTargetObjectConnectionStatus()
        {
            return GetStatus(targetConnection);
        }

        public ConnectionStatus GetIntersectingObjectConnectionStatus()
        {
            return GetStatus(intersectingConnection);
        }

        private static ConnectionStatus GetStatus(QuadrantDrawingObjectConnectionData? data)
        {
            return data != null && data.ConnectionStatus != null
                ? data.ConnectionStatus
                : new ConnectionStatus();
        }
    }
}
