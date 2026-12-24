using SteelsCAM.CadCam.Shared.Graphics.Geometry;
using System.Diagnostics;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.Shared.Core
{
    internal class QuadrantDrawingObject
    {
        [CompilerGenerated]
        private RectangleF rectangleF_0;

        private DetectErrorData? detectErrorData;

        private CloseShapeData? closeShapeData;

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
        public List<UnitPoint>? PolyPoints
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public Collection<Quadrant> Quadrants { get; } = [];

        public DetectErrorData DetectErrorData
        {
            get => detectErrorData ?? throw new UnreachableException("DetectErrorData has no value.");
            set => detectErrorData = value;
        }

        public CloseShapeData CloseShapeData
        {
            get => closeShapeData ?? throw new UnreachableException("CloseShapeData has no value.");
            set => closeShapeData = value;
        }
    }
}
