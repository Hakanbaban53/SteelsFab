using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Collections.Generic;
using System.Threading;

namespace SteelsFab.CadCam.CAM.Nesting
{
    internal class NestingShapeGroup
    {
        private double double_0;

        public bool IsPairCreated { get; set; }
        private SizeF sizeF_0;

        public RectangleF BoundingRect => Shapes.Count > 0 ? RectangleHelper.GetBoundingRectangle(Shapes) : new RectangleF(0.0, 0.0, 0.0, 0.0);

        public List<CAMShapeTool> Shapes { get; set; }

        public int PossibleQuantity { get; set; }

        public double Area
        {
            get
            {
                if (double_0 == 0.0)
                {
                    double_0 = Method0();
                }
                return double_0;
            }
        }

        public SizeF ArrayOffset
        {
            get => sizeF_0;
            set => sizeF_0 = value;
        }

        public NestingShapeGroup(List<CAMShapeTool> list1)
        {
            Shapes = list1;
            double_0 = Method0();
        }

        private double Method0()
        {
            double double_0 = 0.0;
            Shapes.ForEach(camShape =>
            {
                double_0 += camShape.Area();
            });
            return double_0;
        }

        public NestingShapeGroup(CAMShapeTool camshapeTool0, int int1)
        {
            Shapes = [camshapeTool0];
            double_0 = Method0();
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
                    double_0 = Method0();
                }
            }
        }
    }
}
