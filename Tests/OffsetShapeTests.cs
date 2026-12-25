using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Collections.Generic;
using Xunit;

namespace SteelsFab.Tests
{
    public sealed class OffsetShapeTests
    {
        private static CAMShapeTool PlateWithHole()
        {
            UnitPoint[] corners = [new(0, 0), new(100, 0), new(100, 100), new(0, 100)];
            List<IDrawObject> shapes = [];
            for (int i = 0; i < corners.Length; i++)
            {
                shapes.Add(ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(corners[i], corners[(i + 1) % corners.Length])));
            }
            shapes.Add(CircleTool.GetCircle(new CircleParameter(new UnitPoint(50, 50), 2)));
            return CAMShapeTool.CreateCAMShape(shapes)!;
        }

        [Fact]
        public void OffsetsEveryContour()
        {
            CAMShapeTool? offset = OffsetCAD.OffsetShapeCopy(PlateWithHole(), 1, inside: false);

            Assert.NotNull(offset);
            CloseShapeTool hole = Assert.Single(offset.CAMShapeParam.ClosedShapeInnerObjects);
            Assert.Equal(102.0, offset.CAMShapeParam.RequireClosedShapeOuterLayer().BoundingBox.Width, 2);
            Assert.Equal(2.0, hole.BoundingBox.Width, 2);
        }

        [Fact]
        public void FailsWhenAHoleWouldVanishInsteadOfKeepingItUnchanged()
        {
            Assert.Null(OffsetCAD.OffsetShapeCopy(PlateWithHole(), 5, inside: false));
        }
    }
}
