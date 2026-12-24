using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.Shared.Core
{
    internal class CorrectContoursOperationEventArgs : CanvasOperationArgs
    {
        [field: CompilerGenerated]
        public CorrectContoursOperationData Data
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public CorrectContoursOperationEventArgs()
        {
            Data = new CorrectContoursOperationData();
        }
    }
}
