using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.Shared.Core
{
    internal class CorrectContoursOperationData
    {
        [field: CompilerGenerated]
        [LocalizedDisplayName("CorrectionTolerance")]
        public double CorrectionTolerance
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public CorrectContoursOperationData()
        {
            CorrectionTolerance = 0.01;
        }
    }
}
