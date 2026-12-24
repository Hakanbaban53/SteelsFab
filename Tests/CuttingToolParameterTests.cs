using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.Shared.Core;
using Xunit;

namespace SteelsCAM.Tests
{
    /// <summary>Cutting tool parameter tests.</summary>
    public class CuttingToolParameterTests
    {
        /// <summary>A copy keeps the same shape.</summary>
        [Fact]
        public void ACopyKeepsTheSameShape()
        {
            CAMShapeTool shape = new([LineTool.GetLine(new LineParameter(new(0, 0), new(100, 0)))]);
            CuttingToolParameter parameter = new() { CAMShape = shape };

            CuttingToolParameter copy = Assert.IsType<CuttingToolParameter>(parameter.CloneParameter());

            Assert.Same(shape, copy.CAMShape);
        }
    }
}
