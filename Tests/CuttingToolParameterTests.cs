using SteelsCAM.CadCam;
using SteelsCAM.DrawingGeometry;
using Xunit;

namespace SteelsCAM.Tests
{
    public class CuttingToolParameterTests
    {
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
