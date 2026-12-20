using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam
{
    public class OffsetOperationEventArgs : CanvasOperationArgs
    {
        [CompilerGenerated]
        private OffsetOperationData offsetOperationData_0;

        [CompilerGenerated]
        private bool bool_0;

        [CompilerGenerated]
        private double double_0;

        public OffsetOperationData Data
        {
            [CompilerGenerated]
            get
            {
                return offsetOperationData_0;
            }
            [CompilerGenerated]
            set
            {
                offsetOperationData_0 = value;
            }
        }

        public bool IsDefaultOffsetBy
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

        public double OffsetByValue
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

        public OffsetOperationEventArgs()
        {
            Data = new OffsetOperationData();
        }
    }
}
