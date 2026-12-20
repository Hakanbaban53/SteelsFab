using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam
{
    public class IntersectionErrorToolData : ErrorToolData
    {
        private readonly QuadrantDrawingObjectConnectionData quadrantDrawingObjectConnectionData_0;

        private readonly QuadrantDrawingObjectConnectionData quadrantDrawingObjectConnectionData_1;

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

        public IntersectionErrorToolData(IDrawObject idrawObject_0, IDrawObject idrawObject_1, List<UnitPoint> list_2)
            : base(ErrorToolType.Intersection)
        {
            IntersectionPoints = list_2;
            ShapesToCheck.Add(idrawObject_0);
            ShapesToCheck.Add(idrawObject_1);
            IsMultipleConnectionError = false;
        }

        public IntersectionErrorToolData(IDrawObject idrawObject_0, IDrawObject idrawObject_1, QuadrantDrawingObjectConnectionData quadrantDrawingObjectConnectionData_2, QuadrantDrawingObjectConnectionData quadrantDrawingObjectConnectionData_3, List<UnitPoint> list_2, bool bool_1 = false)
            : base(ErrorToolType.Intersection)
        {
            quadrantDrawingObjectConnectionData_0 = quadrantDrawingObjectConnectionData_2;
            quadrantDrawingObjectConnectionData_1 = quadrantDrawingObjectConnectionData_3;
            IntersectionPoints = list_2;
            ShapesToCheck.Add(idrawObject_0);
            ShapesToCheck.Add(idrawObject_1);
            IsMultipleConnectionError = bool_1;
        }

        public ConnectionStatus GetTargetObjectConnectionStatus()
        {
            return method_0(quadrantDrawingObjectConnectionData_0);
        }

        public ConnectionStatus GetIntersectingObjectConnectionStatus()
        {
            return method_0(quadrantDrawingObjectConnectionData_1);
        }

        private ConnectionStatus method_0(QuadrantDrawingObjectConnectionData quadrantDrawingObjectConnectionData_2)
        {
            return quadrantDrawingObjectConnectionData_2 != null && quadrantDrawingObjectConnectionData_2.ConnectionStatus != null
                ? quadrantDrawingObjectConnectionData_2.ConnectionStatus
                : new ConnectionStatus();
        }
    }
}
