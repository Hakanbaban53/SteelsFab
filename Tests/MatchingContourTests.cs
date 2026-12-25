using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System;
using System.Collections.Generic;
using Xunit;

namespace SteelsFab.Tests
{
    public sealed class MatchingContourTests
    {
        private static CloseShapeTool Contour(double turn, double offset, params (double X, double Y)[] corners)
        {
            double radians = turn * Math.PI / 180.0;
            UnitPoint Place((double X, double Y) corner)
            {
                return new UnitPoint(
                    offset + (corner.X * Math.Cos(radians)) - (corner.Y * Math.Sin(radians)),
                    offset + (corner.X * Math.Sin(radians)) + (corner.Y * Math.Cos(radians)));
            }

            List<IDrawObject> lines = [];
            for (int i = 0; i < corners.Length; i++)
            {
                lines.Add(ShapeFactory.CreateShape(CommonEnums.EShape.Line,
                    new LineParameter(Place(corners[i]), Place(corners[(i + 1) % corners.Length]))));
            }
            return CloseShapeTool.CreateCloseShapeFromShapes(lines)!;
        }

        [Fact]
        public void FindsTurnedCopiesAndSkipsOtherContours()
        {
            (double, double)[] triangle = [(0, 0), (40, 0), (0, 30)];
            CloseShapeTool reference = Contour(0, 0, triangle);
            CloseShapeTool turned = Contour(90, 200, triangle);
            CloseShapeTool other = Contour(0, 400, (0, 0), (40, 0), (0, 35));

            List<CloseShapeTool> matches = CompareShapeHelper.FindMatchingContours([reference, turned, other], reference);

            Assert.Equal([reference, turned], matches);
            Assert.Equal(90.0, Math.Abs(turned.RotationAngle) % 180.0, 3);
        }
    }
}
