using SteelsFab.CadCam.Shared.Graphics.Geometry;
using System.Diagnostics;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace SteelsFab.CadCam.Shared.Core
{
    internal class QuadrantDrawingObject
    {
        private RectangleF rectangleF_0;

        private DetectErrorData? detectErrorData;

        private CloseShapeData? closeShapeData;

        public required string Id { get; set; }

        public CommonEnums.EShape ObjectType { get; set; }

        public required IDrawObject DrawingObject { get; set; }

        public RectangleF BoundingBox
        {
            get => rectangleF_0;
            set => rectangleF_0 = value;
        }

        public bool IsCloseShape { get; set; }

        public List<UnitPoint>? PolyPoints { get; set; }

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
