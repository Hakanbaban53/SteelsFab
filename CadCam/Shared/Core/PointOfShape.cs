using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam
{
    public class PointOfShape
    {
        public UnitPoint PointOfObject;

        public IDrawObject DrawObject;

        public CommonEnums.eShapePoints WhichPoint;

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
