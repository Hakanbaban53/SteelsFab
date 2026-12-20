using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam
{
    public class CorrectContoursOperationEventArgs : CanvasOperationArgs
    {
        [CompilerGenerated]
        private CorrectContoursOperationData correctContoursOperationData_0;

        public CorrectContoursOperationData Data
        {
            [CompilerGenerated]
            get
            {
                return correctContoursOperationData_0;
            }
            [CompilerGenerated]
            set
            {
                correctContoursOperationData_0 = value;
            }
        }

        public CorrectContoursOperationEventArgs()
        {
            Data = new CorrectContoursOperationData();
        }
    }
}
