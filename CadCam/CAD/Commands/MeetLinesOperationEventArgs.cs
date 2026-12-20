using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.Command
{
    public class MeetLinesOperationEventArgs : CanvasOperationArgs
    {
        [CompilerGenerated]
        private MeetLinesOperationData meetLinesOperationData_0;

        public MeetLinesOperationData Data
        {
            [CompilerGenerated]
            get
            {
                return meetLinesOperationData_0;
            }
            [CompilerGenerated]
            set
            {
                meetLinesOperationData_0 = value;
            }
        }

        public MeetLinesOperationEventArgs()
        {
            Data = new MeetLinesOperationData();
        }
    }
}
