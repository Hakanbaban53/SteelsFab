using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam
{
    public class PointOfShape
    {
        public UnitPoint PointOfObject;

        public IDrawObject DrawObject;

        public CommonEnums.eShapePoints WhichPoint;

        [CompilerGenerated]
        private int int_0;

        [CompilerGenerated]
        private PointOfShape pointOfShape_0;

        public int Id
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

        public PointOfShape OtherReference
        {
            [CompilerGenerated]
            get
            {
                return pointOfShape_0;
            }
            [CompilerGenerated]
            set
            {
                pointOfShape_0 = value;
            }
        }
    }
}
