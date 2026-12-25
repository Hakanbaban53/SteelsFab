namespace SteelsFab.CadCam.Shared.Core
{
    internal class CorrectContoursOperationData
    {
        [LocalizedDisplayName("CorrectionTolerance")]
        public double CorrectionTolerance { get; set; }

        public CorrectContoursOperationData()
        {
            CorrectionTolerance = 0.01;
        }
    }
}
