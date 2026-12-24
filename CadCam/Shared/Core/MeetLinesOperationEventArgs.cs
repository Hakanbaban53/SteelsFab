using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.Shared.Core
{
    internal class MeetLinesOperationEventArgs : CanvasOperationArgs
    {
        [field: CompilerGenerated]
        public MeetLinesOperationData Data
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public MeetLinesOperationEventArgs()
        {
            Data = new MeetLinesOperationData();
        }
    }
}
