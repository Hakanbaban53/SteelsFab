using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.Shared.Core
{
    internal class RotateCadOperationEventArgs : CanvasOperationArgs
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
