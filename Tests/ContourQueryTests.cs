using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Core;
using System.Linq;
using SteelsFab.CadCam.CAM.Nesting;
using Xunit;

namespace SteelsFab.Tests
{
    public class ContourQueryTests
    {
        /// <summary>Nesting moves a part many times and asks for its inside before the move is written to its edges.</summary>
        [Fact]
        public void AMovedContourContainsPointsWhereItIsNow()
        {
            UnitPoint[] corners = [new(0, 0), new(100, 0), new(100, 50), new(0, 50)];
            CloseShapeTool contour = CloseShapeTool.CreateCloseShapeFromDrawObject(
                PolyLineTool.GetPolyLine(new PolyLineParameter([.. corners, corners[0]])));
            Assert.True(contour.IsPointInside(new UnitPoint(50, 25)));

            contour.MoveShape(new UnitPoint(200, 30));

            Assert.False(contour.IsPointInside(new UnitPoint(50, 25)));
            Assert.True(contour.IsPointInside(new UnitPoint(250, 55)));
            contour.UpdateMeasurementsAndLocation();
            Assert.True(contour.IsPointInside(new UnitPoint(250, 55)));
        }

        /// <summary>Two shapes with the same id are taken for one. The former 32-bit ids repeated within a few hundred thousand shapes.</summary>
        [Fact]
        public void ShapeIdsDoNotRepeat()
        {
            const int count = 300_000;

            Assert.Equal(count, Enumerable.Range(0, count).Select(_ => IDrawObject.GenerateNewID("CAM")).Distinct().Count());
        }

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
