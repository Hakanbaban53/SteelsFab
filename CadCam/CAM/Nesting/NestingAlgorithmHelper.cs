using SteelsFab.CadCam.CAM.Nesting.Algorithms;

namespace SteelsFab.CadCam.CAM.Nesting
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
