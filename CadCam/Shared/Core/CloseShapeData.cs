using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam
{
    public class CloseShapeData
    {
        [CompilerGenerated]
        private double double_0;

        [CompilerGenerated]
        private bool bool_0;

        [CompilerGenerated]
        private bool bool_1;

        [CompilerGenerated]
        private bool bool_2;

        [CompilerGenerated]
        private StartPointEndPointPair startPointEndPointPair_0;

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

        public bool IsAlreadyCloseShape
        {
            [CompilerGenerated]
            get
            {
                return bool_0;
            }
            [CompilerGenerated]
            set
            {
                bool_0 = value;
            }
        }

        public bool IsLeftOverObject
        {
            [CompilerGenerated]
            get
            {
                return bool_1;
            }
            [CompilerGenerated]
            set
            {
                bool_1 = value;
            }
        }

        public StartPointEndPointPair StartPointEndPointPair
        {
            [CompilerGenerated]
            get
            {
                return startPointEndPointPair_0;
            }
            [CompilerGenerated]
            set
            {
                startPointEndPointPair_0 = value;
            }
        }

        public List<IShapeParameter> LightWeightShapeParameters { get; set; }
    }
}
