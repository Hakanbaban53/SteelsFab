using System.Runtime.CompilerServices;

namespace SteelsFab.CadCam.Shared.Core
{
    internal class LineToArcOperationEventArgs : CanvasOperationArgs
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
