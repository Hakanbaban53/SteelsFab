using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.Shared.Core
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

        public CommonEnums.eShapePoints WhichPoint { get; set; }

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
