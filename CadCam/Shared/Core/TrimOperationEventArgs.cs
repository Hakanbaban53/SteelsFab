using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam
{
    public class TrimOperationEventArgs : CanvasOperationArgs
    {
        [CompilerGenerated]
        private TrimOperationData trimOperationData_0;

        public TrimOperationData Data
        {
            [CompilerGenerated]
            get
            {
                return trimOperationData_0;
            }
            [CompilerGenerated]
            set
            {
                trimOperationData_0 = value;
            }
        }

        public TrimOperationEventArgs()
        {
            Data = new TrimOperationData();
        }
    }
}
