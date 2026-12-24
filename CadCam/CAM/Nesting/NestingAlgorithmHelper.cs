using SteelsCAM.CadCam.CAM.Nesting.Algorithms;

namespace SteelsCAM.CadCam.CAM.Nesting
{
    internal static class NestingAlgorithmHelper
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
