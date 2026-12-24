using SteelsCAM.CadCam.CAM.Remnants;
using System;
using Xunit;

namespace SteelsCAM.Tests
{
    /// <summary>Validates remnant-tool pointer event arguments.</summary>
    public sealed class RemnantToolArgumentValidationTests
    {
        /// <summary>Rejects missing canvas input before inspecting the active command.</summary>
        [Fact]
        public void PointerHandlersRejectNullCanvas()
        {
            RemnantTool remnant = RemnantTool.GetRemnantShape(new RemnantParameter([]));

            _ = Assert.Throws<ArgumentNullException>(() => remnant.OnMouseDown(null!, default));
            _ = Assert.Throws<ArgumentNullException>(() => remnant.OnMouseMove(null!, default));
        }
    }
}
