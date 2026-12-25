namespace SteelsFab.CadCam.Shared.Core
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
