using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam
{
    public class OffsetOperationEventArgs : CanvasOperationArgs
    {
        [field: CompilerGenerated]
        public OffsetOperationData Data
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public bool IsDefaultOffsetBy
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public double OffsetByValue
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public OffsetOperationEventArgs()
        {
            Data = new OffsetOperationData();
        }
    }
}
