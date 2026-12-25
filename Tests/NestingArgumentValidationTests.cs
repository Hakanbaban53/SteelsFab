using SteelsFab.CadCam.CAM.Canvases;
using System;
using SteelsFab.CadCam.CAM.Nesting;
using SteelsFab.CadCam.CAM.Nesting.Algorithms;
using Xunit;

namespace SteelsFab.Tests
{
    /// <summary>Validates arguments accepted by nesting algorithm entry points.</summary>
    public sealed class NestingArgumentValidationTests
    {
        /// <summary>Rejects missing input before starting either quick-fit algorithm.</summary>
        [Fact]
        public void QuickFitAlgorithmsRejectNullInputs()
        {
            CamCanvas canvas = new();
            using NestingTaskContext context = new();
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
