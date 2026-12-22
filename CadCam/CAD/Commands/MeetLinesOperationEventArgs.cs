using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.CAD.Commands
{
    public class MeetLinesOperationEventArgs : CanvasOperationArgs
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
