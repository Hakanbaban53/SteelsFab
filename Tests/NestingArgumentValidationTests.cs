using System;
using System.Threading.Tasks;
using SteelsCAM.CadCam.CAM.Nesting;
using SteelsCAM.CadCam.CAM.Nesting.Algorithms;
using SteelsCAM.CadCam.Canvases;
using Xunit;

namespace SteelsCAM.Tests
{
    /// <summary>Validates arguments accepted by nesting algorithm entry points.</summary>
    public sealed class NestingArgumentValidationTests
    {
        /// <summary>Rejects missing input before starting either quick-fit algorithm.</summary>
        [Fact]
        public void QuickFitAlgorithmsRejectNullInputs()
        {
            CamCanvas canvas = new();
            using NestingTaskContext context = new(TaskScheduler.Default);
            MultiSheetQuickFitNestingAlgorithm multiSheet = new();
            PipeQuickFitNestingAlgorithm pipe = new();

            _ = Assert.Throws<ArgumentNullException>(() => multiSheet.StartNestingMain(null!, [], canvas, context));
            _ = Assert.Throws<ArgumentNullException>(() => multiSheet.StartNestingMain([], null!, canvas, context));
            _ = Assert.Throws<ArgumentNullException>(() => multiSheet.StartNestingMain([], [], null!, context));
            _ = Assert.Throws<ArgumentNullException>(() => multiSheet.StartNestingMain([], [], canvas, null!));

            _ = Assert.Throws<ArgumentNullException>(() => pipe.StartNestingMain(null!, [], canvas, context));
            _ = Assert.Throws<ArgumentNullException>(() => pipe.StartNestingMain([], null!, canvas, context));
            _ = Assert.Throws<ArgumentNullException>(() => pipe.StartNestingMain([], [], null!, context));
            _ = Assert.Throws<ArgumentNullException>(() => pipe.StartNestingMain([], [], canvas, null!));
        }
    }
}
