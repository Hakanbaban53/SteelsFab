using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam
{
    public class PointOfShape
    {
        public UnitPoint PointOfObject;

        public IDrawObject DrawObject { get; set; }

        public CommonEnums.eShapePoints WhichPoint { get; set; }

        [field: CompilerGenerated]
        public int Id
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public PointOfShape OtherReference
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }
    }
}
