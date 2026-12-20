using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam
{
    public class LineToArcOperationEventArgs : CanvasOperationArgs
    {
        [CompilerGenerated]
        private LineToArcOperationData lineToArcOperationData_0;

        public LineToArcOperationData Data
        {
            [CompilerGenerated]
            get
            {
                return lineToArcOperationData_0;
            }
            [CompilerGenerated]
            set
            {
                lineToArcOperationData_0 = value;
            }
        }

        public LineToArcOperationEventArgs()
        {
            Data = new LineToArcOperationData();
        }
    }
}
