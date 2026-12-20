using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam
{
    public class CorrectContoursOperationData
    {
        [CompilerGenerated]
        private double double_0;

        [LocalizedDisplayName("CorrectionTolerance")]
        public double CorrectionTolerance
        {
            [CompilerGenerated]
            get
            {
                return double_0;
            }
            [CompilerGenerated]
            set
            {
                double_0 = value;
            }
        }

        public CorrectContoursOperationData()
        {
            CorrectionTolerance = 0.01;
        }
    }
}
