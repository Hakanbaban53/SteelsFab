using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using System.Collections.Generic;
using System.Threading;

namespace SteelsFab.CadCam.CAM.Nesting
{
    internal class NestingShapeGroup
    {
        public bool IsPairCreated { get; set; }
        private SizeF sizeF;

        public List<CAMShapeTool> Shapes { get; set; }

        public int PossibleQuantity { get; set; }

        public SizeF ArrayOffset
        {
            get => sizeF;
            set => sizeF = value;
        }

        public NestingShapeGroup(List<CAMShapeTool> shapes)
        {
            Shapes = shapes;
        }

        public NestingShapeGroup(CAMShapeTool camShapeTool, int possibleQuantity)
        {
            Shapes = [camShapeTool];
            PossibleQuantity = possibleQuantity;
        }

        public void CreatePair(double distanceBetweenShapes, RectangleF sheet, CancellationToken cancellationToken)
        {
            if (!IsPairCreated)
            {
                IsPairCreated = true;
                if (PossibleQuantity > 1)
                {
                    Shapes = NestingHelper.GetCamshapePair(Shapes[0], distanceBetweenShapes, sheet, PossibleQuantity, cancellationToken);
                }
            }
        }
    }
}
