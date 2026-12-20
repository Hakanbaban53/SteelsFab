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
        private SizeF sizeF_0;

        public RectangleF BoundingRect => Shapes.Count > 0 ? RectangleHelper.GetBoundingRectangle(Shapes) : new RectangleF(0.0, 0.0, 0.0, 0.0);

        [field: CompilerGenerated]
        public List<CAMShapeTool> Shapes
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public int PossibleQuantity
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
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
            get => sizeF_0; [CompilerGenerated]
            set => sizeF_0 = value;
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
            Shapes.ForEach(camshapeTool_0 =>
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
            Shapes = [camshapeTool_0];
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
