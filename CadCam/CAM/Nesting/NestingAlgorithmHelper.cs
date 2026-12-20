using SteelsCAM.CadCam.CAM.Nesting.Algorithms;

namespace SteelsCAM.CadCam.CAM.Nesting
{
    public class NestingAlgorithmHelper
    {
        public static IGroupedNestingAlgorithm GetPipeNestingAlgorithm()
        {
            return new PipeQuickFitNestingAlgorithm();
        }

        public static IGroupedNestingAlgorithm GetQuickNestingAlgorithm()
        {
            return new MultiSheetQuickFitNestingAlgorithm();
        }

    }
}
