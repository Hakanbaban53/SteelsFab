using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam
{
    public class DetectErrorData
    {
        [CompilerGenerated]
        private double double_0;

        [CompilerGenerated]
        private List<UnitPoint> list_0;

        [CompilerGenerated]
        private List<UnitPoint> list_1;

        [CompilerGenerated]
        private QuadrantDrawingObjectConnectionData quadrantDrawingObjectConnectionData_0;

        public double Perimeter
        {
            [CompilerGenerated]
            get
            {
                return double_0;
            }
            [CompilerGenerated]
            set
            {
                double_0 = value;
            }
        }

        public List<UnitPoint> Points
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

        public List<UnitPoint> PolyPointsToCheck
        {
            [CompilerGenerated]
            get
            {
                return list_1;
            }
            [CompilerGenerated]
            set
            {
                list_1 = value;
            }
        }

        public QuadrantDrawingObjectConnectionData ConnectionData
        {
            [CompilerGenerated]
            get
            {
                return quadrantDrawingObjectConnectionData_0;
            }
            [CompilerGenerated]
            set
            {
                quadrantDrawingObjectConnectionData_0 = value;
            }
        }
    }
}
