using System.Diagnostics;

namespace SteelsFab.CadCam.Shared.Core
{
    internal class PointOfShape
    {
        public UnitPoint PointOfObject;

        private IDrawObject? drawObject;

        public IDrawObject DrawObject
        {
            get => drawObject ?? throw new UnreachableException("DrawObject has no value.");
            set => drawObject = value;
        }

        public CommonEnums.EShapePoints WhichPoint { get; set; }

        public int Id { get; set; }

        public PointOfShape? OtherReference { get; set; }
    }
}
