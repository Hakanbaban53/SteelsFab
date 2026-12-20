using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam
{
    public class RotateCadOperationEventArgs : CanvasOperationArgs
    {
        [field: CompilerGenerated]
        public RotateCadOperationData Data
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public RotateCadOperationEventArgs()
        {
            Data = new RotateCadOperationData();
        }
    }
}
