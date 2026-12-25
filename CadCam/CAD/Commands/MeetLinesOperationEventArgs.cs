using SteelsFab.CadCam.Shared.Core;

namespace SteelsFab.CadCam.CAD.Commands
{
    internal class MeetLinesOperationEventArgs : CanvasOperationArgs
    {
        public MeetLinesOperationData Data { get; set; }

        public MeetLinesOperationEventArgs()
        {
            Data = new MeetLinesOperationData();
        }
    }
}
