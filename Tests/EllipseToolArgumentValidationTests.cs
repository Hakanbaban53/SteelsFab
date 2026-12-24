using SteelsCAM.CadCam.Shared.Core;
using System;
using Xunit;

namespace SteelsCAM.Tests
{
    /// <summary>Validates arguments for ellipse tool operations.</summary>
    public sealed class EllipseToolArgumentValidationTests
    {
        /// <summary>Rejects a missing ellipse parameter when creating an ellipse tool.</summary>
        [Fact]
        public void GetEllipseRejectsNullParameter()
        {
            _ = Assert.Throws<ArgumentNullException>(() => EllipseTool.GetEllipse(null!));
        }

        /// <summary>Rejects a missing canvas before running ellipse hit tests.</summary>
        [Fact]
        public void ShapeHitTestsRejectNullCanvas()
        {
            EllipseTool ellipse = EllipseTool.GetEllipse(new EllipseParameter(new UnitPoint(0, 0)));

            _ = Assert.Throws<ArgumentNullException>(() => ellipse.GetPointInShape(null!, default));
            _ = Assert.Throws<ArgumentNullException>(() => ellipse.IsHitPoint(null!, default));
        }
    }
}
