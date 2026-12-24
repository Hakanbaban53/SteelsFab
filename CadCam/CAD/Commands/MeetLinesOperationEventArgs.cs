using SteelsCAM.CadCam.Shared.Core;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.CAD.Commands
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
