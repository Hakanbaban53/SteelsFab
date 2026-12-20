using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam
{
    public class MeasureDimensionOperationEventArgs : CanvasOperationArgs
    {
        [CompilerGenerated]
        private MeasureDimensionOperationData measureDimensionOperationData_0;

        public MeasureDimensionOperationData Data
        {
            [CompilerGenerated]
            get
            {
                return measureDimensionOperationData_0;
            }
            [CompilerGenerated]
            set
            {
                measureDimensionOperationData_0 = value;
            }
        }

        public MeasureDimensionOperationEventArgs()
        {
            Data = new MeasureDimensionOperationData();
        }
    }
}
