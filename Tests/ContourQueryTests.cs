using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.Shared.Core;
using System.Linq;
using SteelsCAM.CadCam.CAM.Nesting;
using Xunit;

namespace SteelsCAM.Tests
{
    /// <summary>Contour query tests.</summary>
    public class ContourQueryTests
    {
        /// <summary>Points are tested against the contour.</summary>
        [Theory]
        [InlineData(50, 50, true)]
        [InlineData(0, 50, true)]
        [InlineData(150, 50, false)]
        [InlineData(-1, -1, false)]
        public void PointsAreTestedAgainstTheContour(double x, double y, bool inside)
        {
            CloseShapeTool contour = new CAMShapeTool([.. Square(100)]).CAMShapeParam.RequireClosedShapeOuterLayer();

            Assert.Equal(inside, contour.IsPointInside(new UnitPoint(x, y)));
        }

        /// <summary>Lead points must be on the waste side.</summary>
        [Theory]
        [InlineData(150, 50, true, true)]
        [InlineData(50, 50, true, false)]
        [InlineData(150, 50, false, false)]
        [InlineData(50, 50, false, true)]
        public void LeadPointsMustBeOnTheWasteSide(double x, double y, bool outerLead, bool valid)
        {
            CloseShapeTool contour = new CAMShapeTool([.. Square(100)]).CAMShapeParam.RequireClosedShapeOuterLayer();

            Assert.Equal(valid, contour.IsLeadPointValid(new UnitPoint(x, y), outerLead));
        }

        /// <summary>Nesting group keeps its part and quantity.</summary>
        [Fact]
        public void NestingGroupKeepsItsPartAndQuantity()
        {
            CAMShapeTool part = new([.. Square(100)]);

            NestingShapeGroup group = new(part, 4);

            Assert.Same(part, Assert.Single(group.Shapes));
            Assert.Equal(4, group.PossibleQuantity);
        }

        private static IDrawObject[] Square(double side)
        {
            UnitPoint[] corners = [new(0, 0), new(side, 0), new(side, side), new(0, side)];
            return [.. corners.Select((start, index) =>
                (IDrawObject)LineTool.GetLine(new LineParameter(start, corners[(index + 1) % corners.Length])))];
        }
    }
}
