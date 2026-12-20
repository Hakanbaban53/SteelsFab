using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam
{
    public class MeasureDimensionOperationEventArgs : CanvasOperationArgs
    {
        [field: CompilerGenerated]
        public MeasureDimensionOperationData Data
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public MeasureDimensionOperationEventArgs()
        {
            Data = new MeasureDimensionOperationData();
        }
    }
}
