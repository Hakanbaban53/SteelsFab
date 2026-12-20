using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.DrawingGeometry;

namespace SteelsCAM.CadCam.CAM.Nesting
{
    public class NestingShapeGroup
    {
        private double double_0;

        public bool IsPairCreated;

        [CompilerGenerated]
        private List<CAMShapeTool> list_0;

        [CompilerGenerated]
        private int int_0;

        [CompilerGenerated]
        private SizeF sizeF_0;

        public RectangleF BoundingRect
        {
            get
            {
                if (Shapes.Count > 0)
                {
                    return RectangleHelper.GetBoundingRectangle(Shapes);
                }
                return new RectangleF(0.0, 0.0, 0.0, 0.0);
            }
        }

        public List<CAMShapeTool> Shapes
        {
            [CompilerGenerated]
            get
            {
                return list_0;
            }
            [CompilerGenerated]
            set
            {
                list_0 = value;
            }
        }

        public int PossibleQuantity
        {
            [CompilerGenerated]
            get
            {
                return int_0;
            }
            [CompilerGenerated]
            set
            {
                int_0 = value;
            }
        }

        public double Area
        {
            get
            {
                if (double_0 == 0.0)
                {
                    double_0 = method_0();
                }
                return double_0;
            }
        }

        public SizeF ArrayOffset
        {
            [CompilerGenerated]
            get
            {
                return sizeF_0;
            }
            [CompilerGenerated]
            set
            {
                sizeF_0 = value;
            }
        }

        public NestingShapeGroup()
        {
        }

        public NestingShapeGroup(List<CAMShapeTool> list_1)
        {
            Shapes = list_1;
            double_0 = method_0();
        }

        private double method_0()
        {
            double double_0 = 0.0;
            Shapes.ForEach((CAMShapeTool camshapeTool_0) =>
            {
                double_0 += camshapeTool_0.Area();
            });
            return double_0;
        }

        public NestingShapeGroup(CAMShapeTool camshapeTool_0, int int_1)
            : this(camshapeTool_0, int_1, Configuration.GetConfiguration().DistanceBetweenShapes, new RectangleF(0.0, 0.0, Configuration.GetConfiguration().SheetWidth, Configuration.GetConfiguration().SheetHeight))
        {
        }

        public NestingShapeGroup(CAMShapeTool camshapeTool_0, int int_1, double double_1, RectangleF rectangleF_0)
        {
            Shapes = new List<CAMShapeTool> { camshapeTool_0 };
            double_0 = method_0();
            PossibleQuantity = int_1;
        }

        public void CreatePair(double double_1, RectangleF rectangleF_0, CancellationToken cancellationToken_0)
        {
            if (!IsPairCreated)
            {
                IsPairCreated = true;
                if (PossibleQuantity > 1)
                {
                    Shapes = NestingHelper.GetCamshapePair(Shapes[0], double_1, rectangleF_0, PossibleQuantity, cancellationToken_0);
                    double_0 = method_0();
                }
            }
        }
    }
}
