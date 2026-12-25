using System.Diagnostics;
using System.Runtime.CompilerServices;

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

        [field: CompilerGenerated]
        public int Id
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public PointOfShape? OtherReference
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }
    }
}
