using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.Shared.Core
{
    internal class TrimOperationEventArgs : CanvasOperationArgs
    {
        [field: CompilerGenerated]
        public TrimOperationData Data
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public TrimOperationEventArgs()
        {
            Data = new TrimOperationData();
        }
    }
}
