using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam
{
    public class CorrectContoursOperationEventArgs : CanvasOperationArgs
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
