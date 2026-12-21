using System.Globalization;
using System.Threading;
using SteelsCAM.CadCam;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.ShapeHelpers;
using Xunit;

namespace SteelsCAM.Tests
{
    public sealed class BevelOffsetLimitTests
    {
        [Fact]
        public void ClearingBevelReturnsTheEdgeToAnUnbeveledState()
        {
            LineParameter edge = new(new UnitPoint(0, 0), new UnitPoint(50, 0));
            Assert.False(edge.HasBevel());
            Assert.Null(BevelShapeHelper.CloneBevelParameters(edge.Bevel));

            edge.Bevel = new BevelVGroove { TopAngle = 30, TopHeight = 2, TopOffsetValue = 1.5 };
            Assert.True(edge.HasBevel(BevelCuttingType.Top));
            Assert.False(edge.HasBevel(BevelCuttingType.Bottom));
            IBevel copy = Assert.IsType<BevelVGroove>(BevelShapeHelper.CloneBevelParameters(edge.Bevel));
            Assert.NotSame(edge.Bevel, copy);
            Assert.Equal(1.5, copy.TopOffsetValue);

            edge.Bevel = null;
            Assert.False(edge.HasBevel(BevelCuttingType.Top));
            Assert.Null(edge.Bevel);
        }

        [Theory]
        [InlineData(BevelCuttingType.Top)]
        [InlineData(BevelCuttingType.Bottom)]
        public void UniformBevelRequiresMatchingParametersOnEveryOriginalEdge(BevelCuttingType type)
        {
            UnitPoint start = new(0, 0);
            UnitPoint corner = new(50, 0);
            UnitPoint end = new(50, 50);
            CloseShapeTool contour = CloseShapeTool.CreateCloseShapeFromShapes([
                LineTool.GetLine(new LineParameter(start, corner)),
                LineTool.GetLine(new LineParameter(corner, end)),
                LineTool.GetLine(new LineParameter(end, start))
            ]);
            foreach (IDrawObject edge in contour.CloseShapeParam.DrawingObjects)
            {
                edge.ShapeParam.Bevel = new BevelVGroove
                {
                    TopAngle = 30,
                    TopHeight = 2,
                    BottomAngle = 30,
                    BottomHeight = 2
                };
            }

            Assert.True(BevelOffset.HasUniformBevelParameters(type, contour));
            Assert.False(BevelOffset.HasUniformBevelParameters(BevelCuttingType.Side, contour));

            IShapeParameter first = contour.CloseShapeParam.DrawingObjects[0].ShapeParam;
            first.Bevel = new BevelVGroove
            {
                TopAngle = 40,
                TopHeight = 2,
                BottomAngle = 40,
                BottomHeight = 2
            };
            Assert.False(BevelOffset.HasUniformBevelParameters(type, contour));

            first.Bevel = null;
            Assert.False(BevelOffset.HasUniformBevelParameters(type, contour));
        }

        [Theory]
        [InlineData(30, 0.1)]
        [InlineData(10, 0.5)]
        [InlineData(45, 0.099)]
        public void OffsetsBelowTheIntersectionToleranceAreExplained(double angle, double height)
        {
            string top = BevelOffsetLimit.GetTooSmallOffsetMessage(BevelCuttingType.Top, height, angle);
            string bottom = BevelOffsetLimit.GetTooSmallOffsetMessage(BevelCuttingType.Bottom, height, angle);

            Assert.NotNull(top);
            Assert.NotNull(bottom);
            Assert.NotEqual(top, bottom);
            Assert.Contains("0.1", top);
            Assert.DoesNotContain("{0}", top);
        }

        [Theory]
        [InlineData(20, 0.4)]
        [InlineData(45, 0.4)]
        [InlineData(45, 0.11)]
        [InlineData(30, 10)]
        [InlineData(0, 5)]
        [InlineData(30, 0)]
        public void OffsetsAtOrAboveTheToleranceOrWithoutBevelAreNotReported(double angle, double height)
        {
            Assert.Null(BevelOffsetLimit.GetTooSmallOffsetMessage(BevelCuttingType.Top, height, angle));
            Assert.Null(BevelOffsetLimit.GetTooSmallOffsetMessage(BevelCuttingType.Bottom, height, angle));
        }

        [Theory]
        [InlineData("en-US")]
        [InlineData("tr-TR")]
        [InlineData("de-DE")]
        [InlineData("es-ES")]
        [InlineData("hu-HU")]
        [InlineData("pl-PL")]
        [InlineData("pt-PT")]
        [InlineData("ru-RU")]
        [InlineData("ar-AE")]
        public void TooSmallOffsetMessagesExistInEveryLanguageWithTheMinimumPlaceholder(string culture)
        {
            CultureInfo previous = Thread.CurrentThread.CurrentUICulture;
            try
            {
                Thread.CurrentThread.CurrentUICulture = new CultureInfo(culture);
                foreach (string key in new[] { "TOP_BEVEL_OFFSET_TOO_SMALL", "BOTTOM_BEVEL_OFFSET_TOO_SMALL" })
                {
                    string text = CommonFunction.GetUIMessage(key);
                    Assert.False(string.IsNullOrWhiteSpace(text), $"{key} missing for {culture}");
                    Assert.Contains("{0}", text);
                }
            }
            finally
            {
                Thread.CurrentThread.CurrentUICulture = previous;
            }
        }
    }
}
