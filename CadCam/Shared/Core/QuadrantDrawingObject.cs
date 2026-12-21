using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;
using SteelsCAM.DrawingGeometry;

namespace SteelsCAM.CadCam
{
    public class QuadrantDrawingObject
    {
        [CompilerGenerated]
        private RectangleF rectangleF_0;

        [field: CompilerGenerated]
        public required string Id
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public CommonEnums.eShape ObjectType
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public required IDrawObject DrawingObject
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public RectangleF BoundingBox
        {
            [CompilerGenerated]
            get => rectangleF_0; [CompilerGenerated]
            set => rectangleF_0 = value;
        }

        [field: CompilerGenerated]
        public bool IsCloseShape
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public List<UnitPoint> PolyPoints
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public Collection<Quadrant> Quadrants { get; } = [];

        [field: CompilerGenerated]
        public DetectErrorData DetectErrorData
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public CloseShapeData CloseShapeData
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }
    }
}
