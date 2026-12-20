using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam
{
    public class LineToArcOperationEventArgs : CanvasOperationArgs
    {
        [field: CompilerGenerated]
        public LineToArcOperationData Data
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public LineToArcOperationEventArgs()
        {
            Data = new LineToArcOperationData();
        }
    }
}
