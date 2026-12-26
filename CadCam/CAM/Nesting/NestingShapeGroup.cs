using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Collections.Generic;
using System.Threading;

namespace SteelsFab.CadCam.CAM.Nesting
{
    internal class NestingShapeGroup
    {
        private double value2;

        public bool IsPairCreated { get; set; }
        private SizeF sizeF;

        public RectangleF BoundingRect => Shapes.Count > 0 ? RectangleHelper.GetBoundingRectangle(Shapes) : new RectangleF(0.0, 0.0, 0.0, 0.0);

        public List<CAMShapeTool> Shapes { get; set; }

        public int PossibleQuantity { get; set; }

        public double Area
        {
            get
            {
                if (value2 == 0.0)
                {
                    value2 = TotalArea();
                }
                return value2;
            }
        }

        public SizeF ArrayOffset
        {
            get => sizeF;
            set => sizeF = value;
        }

        public NestingShapeGroup(List<CAMShapeTool> list1)
        {
            Shapes = list1;
            value2 = TotalArea();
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

        public NestingShapeGroup(CAMShapeTool camshapeTool0, int int1)
        {
            Shapes = [camshapeTool0];
            value2 = TotalArea();
            PossibleQuantity = int1;
        }

        public void CreatePair(double distanceBetweenShapes, RectangleF rectangleF0, CancellationToken cancellationToken0)
        {
            if (!IsPairCreated)
            {
                IsPairCreated = true;
                if (PossibleQuantity > 1)
                {
                    Shapes = NestingHelper.GetCamshapePair(Shapes[0], distanceBetweenShapes, rectangleF0, PossibleQuantity, cancellationToken0);
                    value2 = TotalArea();
                }
            }
        }
    }
}
