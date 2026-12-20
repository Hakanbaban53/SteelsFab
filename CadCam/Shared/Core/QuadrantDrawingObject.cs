using System.Collections.Generic;
using System.Runtime.CompilerServices;
using SteelsCAM.DrawingGeometry;

namespace SteelsCAM.CadCam
{
    public class QuadrantDrawingObject
    {
        [CompilerGenerated]
        private RectangleF rectangleF_0;

        [field: CompilerGenerated]
        public string Id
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
        public IDrawObject DrawingObject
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

        [field: CompilerGenerated]
        public List<Quadrant> Quadrants
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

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

        [field: CompilerGenerated]
        public CamShapeData CamShapeData
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }
    }
}
