using SteelsCAM.CadCam.CAM.Connections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.Shared.Core
{
    internal class IntersectionErrorToolData : ErrorToolData
    {
        private readonly QuadrantDrawingObjectConnectionData? quadrantDrawingObjectConnectionData_0;

        private readonly QuadrantDrawingObjectConnectionData? quadrantDrawingObjectConnectionData_1;

        [field: CompilerGenerated]
        public List<UnitPoint> IntersectionPoints
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            private set;
        }

        [field: CompilerGenerated]
        public bool IsMultipleConnectionError
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public IntersectionErrorToolData(IDrawObject idrawObject0, IDrawObject idrawObject1, List<UnitPoint> list2)
            : base(ErrorToolType.Intersection)
        {
            IntersectionPoints = list2;
            ShapesToCheck.Add(idrawObject0);
            ShapesToCheck.Add(idrawObject1);
            IsMultipleConnectionError = false;
        }

        public IntersectionErrorToolData(IDrawObject idrawObject0, IDrawObject idrawObject1, QuadrantDrawingObjectConnectionData quadrantDrawingObjectConnectionData2, QuadrantDrawingObjectConnectionData quadrantDrawingObjectConnectionData3, List<UnitPoint> list2, bool bool1 = false)
            : base(ErrorToolType.Intersection)
        {
            quadrantDrawingObjectConnectionData_0 = quadrantDrawingObjectConnectionData2;
            quadrantDrawingObjectConnectionData_1 = quadrantDrawingObjectConnectionData3;
            IntersectionPoints = list2;
            ShapesToCheck.Add(idrawObject0);
            ShapesToCheck.Add(idrawObject1);
            IsMultipleConnectionError = bool1;
        }

        public ConnectionStatus GetTargetObjectConnectionStatus()
        {
            return Method0(quadrantDrawingObjectConnectionData_0);
        }

        public ConnectionStatus GetIntersectingObjectConnectionStatus()
        {
            return Method0(quadrantDrawingObjectConnectionData_1);
        }

        private static ConnectionStatus Method0(QuadrantDrawingObjectConnectionData? quadrantDrawingObjectConnectionData_2)
        {
            return quadrantDrawingObjectConnectionData_2 != null && quadrantDrawingObjectConnectionData_2.ConnectionStatus != null
                ? quadrantDrawingObjectConnectionData_2.ConnectionStatus
                : new ConnectionStatus();
        }
    }
}
