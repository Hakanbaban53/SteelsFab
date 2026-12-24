using SteelsCAM.CadCam.Shared.Core;
using System;
using Xunit;

namespace SteelsCAM.Tests
{
    /// <summary>Validates arguments for shape parameter properties.</summary>
    public sealed class ShapeParameterArgumentValidationTests
    {
        /// <summary>Rejects null point collections before updating shape parameters.</summary>
        [Fact]
        public void PointsSettersRejectNullValues()
        {
            Arc3Parameter arc3 = new(default, new UnitPoint(0, 0), 1, 0, 90, default);
            ArcParameter arc = new(new UnitPoint(0, 0), 1, 0, 90);
            BezierCurveParameter bezier = new(new UnitPoint(0, 0), new UnitPoint(1, 0), new UnitPoint(2, 0), new UnitPoint(3, 0));
            CircleParameter circle = new(new UnitPoint(0, 0), 1);
            CurveParameter curve = new(new UnitPoint(0, 0), 1);
            EllipseParameter ellipse = new(new UnitPoint(0, 0));
            LineExtendedParameter extendedLine = new(new UnitPoint(0, 0), new UnitPoint(1, 1));
            LineParameter line = new(new UnitPoint(0, 0), new UnitPoint(1, 1));
            MTextParameter multiLineText = new(new UnitPoint(0, 0));
            PointParameter point = new();
            RectangleParameter rectangle = new(new UnitPoint(0, 0), new UnitPoint(1, 1));
            TextParameter text = new(new UnitPoint(0, 0));

            _ = Assert.Throws<ArgumentNullException>(() => arc3.Points = null!);
            _ = Assert.Throws<ArgumentNullException>(() => arc.Points = null!);
            _ = Assert.Throws<ArgumentNullException>(() => bezier.Points = null!);
            _ = Assert.Throws<ArgumentNullException>(() => circle.Points = null!);
            _ = Assert.Throws<ArgumentNullException>(() => curve.Points = null!);
            _ = Assert.Throws<ArgumentNullException>(() => ellipse.Points = null!);
            _ = Assert.Throws<ArgumentNullException>(() => extendedLine.Points = null!);
            _ = Assert.Throws<ArgumentNullException>(() => line.Points = null!);
            _ = Assert.Throws<ArgumentNullException>(() => multiLineText.Points = null!);
            _ = Assert.Throws<ArgumentNullException>(() => point.Points = null!);
            _ = Assert.Throws<ArgumentNullException>(() => rectangle.Points = null!);
            _ = Assert.Throws<ArgumentNullException>(() => text.Points = null!);
        }
    }
}
