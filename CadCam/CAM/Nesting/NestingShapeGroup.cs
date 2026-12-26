using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Collections.Generic;
using System.Threading;

namespace SteelsFab.CadCam.CAM.Nesting
{
    internal class NestingShapeGroup
    {
        private double cachedTotalArea;

        public bool IsPairCreated { get; set; }
        private SizeF sizeF;

        public RectangleF BoundingRect => Shapes.Count > 0 ? RectangleHelper.GetBoundingRectangle(Shapes) : new RectangleF(0.0, 0.0, 0.0, 0.0);

        public List<CAMShapeTool> Shapes { get; set; }

        public int PossibleQuantity { get; set; }

        public double Area
        {
            get
            {
                if (cachedTotalArea == 0.0)
                {
                    cachedTotalArea = TotalArea();
                }
                return cachedTotalArea;
            }
        }

        public SizeF ArrayOffset
        {
            get => sizeF;
            set => sizeF = value;
        }

        public NestingShapeGroup(List<CAMShapeTool> shapes)
        {
            Shapes = shapes;
            cachedTotalArea = TotalArea();
        }

        private double TotalArea()
        {
            double area = 0.0;
            Shapes.ForEach(camShape =>
            {
                area += camShape.Area();
            });
            return area;
        }

        public NestingShapeGroup(CAMShapeTool camshapeTool0, int possibleQuantity)
        {
            Shapes = [camshapeTool0];
            cachedTotalArea = TotalArea();
            PossibleQuantity = possibleQuantity;
        }

        public void CreatePair(double distanceBetweenShapes, RectangleF sheet, CancellationToken cancellationToken0)
        {
            if (!IsPairCreated)
            {
                IsPairCreated = true;
                if (PossibleQuantity > 1)
                {
                    Shapes = NestingHelper.GetCamshapePair(Shapes[0], distanceBetweenShapes, sheet, PossibleQuantity, cancellationToken0);
                    cachedTotalArea = TotalArea();
                }
            }
        }
    }
}
