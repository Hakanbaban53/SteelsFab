using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam
{
    public class RotateCadOperationEventArgs : CanvasOperationArgs
    {
        [CompilerGenerated]
        private RotateCadOperationData rotateCadOperationData_0;

        public RotateCadOperationData Data
        {
            [CompilerGenerated]
            get
            {
                return rotateCadOperationData_0;
            }
            [CompilerGenerated]
            set
            {
                rotateCadOperationData_0 = value;
            }
        }

        public RotateCadOperationEventArgs()
        {
            Data = new RotateCadOperationData();
        }
    }
}
