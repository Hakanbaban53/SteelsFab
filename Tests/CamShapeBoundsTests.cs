using System;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Threading;
using SteelsFab.CadCam.CAM.DrawingDialogs;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using Xunit;

namespace SteelsFab.Tests
{
    [Collection(nameof(DialogInteractionTests))]
    public sealed class CamShapeBoundsTests
    {
        [Theory]
        [InlineData(0, true)]
        [InlineData(1, true)]
        [InlineData(2, true)]
        [InlineData(1, false)]
        public async Task PartCaptionUsesNominalBoundsWhenAvailable(double kerf, bool hasNominalPart)
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(() =>
            {
                CAMShapeTool nominal = Flange();
                CAMShapeTool? compensated = ShapeOffsetHelper.OffsetCamShape(kerf / 2, (CAMShapeTool)nominal.Clone());
                Assert.NotNull(compensated);
                SinglePartInfo info = new()
                {
                    RealPart = hasNominalPart ? nominal : null,
                    Part = compensated
                };
                UcPartInfo card = new() { DataContext = info };
                Window host = new() { Content = card, Width = 320, Height = 240 };
                try
                {
                    host.Show();
                    Dispatcher.UIThread.RunJobs();
                    card.RefreshPreview();

                    double expected = hasNominalPart ? 200 : 200 + kerf;
                    Assert.StartsWith($"{expected} × {expected} ", card.FindControl<TextBlock>("PartSizeCaption")!.Text,
                        StringComparison.Ordinal);
                    AssertBounds(nominal.GetBoundingRectWOThreshold(), 10, 20, 200, 200);
                    Assert.Equal(200 + kerf, compensated.GetBoundingRectWOThreshold().Width, 6);
                    Assert.Equal(200 + kerf, compensated.GetBoundingRectWOThreshold().Height, 6);
                }
                finally
                {
                    host.Close();
                    Dispatcher.UIThread.RunJobs();
                }
                return true;
            }, TestContext.Current.CancellationToken).ConfigureAwait(true);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(0.5)]
        [InlineData(1)]
        public void KerfCompensationDoesNotResizeTheNominalFlange(double halfKerf)
        {
            CAMShapeTool nominal = Flange();
            CAMShapeTool? compensated = ShapeOffsetHelper.OffsetCamShape(halfKerf, (CAMShapeTool)nominal.Clone());
            Assert.NotNull(compensated);

            AssertBounds(nominal.GetBoundingRectWOThreshold(), 10, 20, 200, 200);
            AssertBounds(compensated.GetBoundingRectWOThreshold(), 10 - halfKerf, 20 - halfKerf,
                200 + (2 * halfKerf), 200 + (2 * halfKerf));
            Assert.Equal(800, nominal.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects
                .Sum(Utils.CalculatePerimeter), 6);
            Assert.All(nominal.CAMShapeParam.ClosedShapeInnerObjects, hole =>
                Assert.Equal(10, Assert.IsType<CircleTool>(Assert.Single(hole.CloseShapeParam.DrawingObjects)).CircleParam.Radius, 6));
        }

        [Fact]
        public void PartFactoryKeepsNominalBoundsSeparateFromCompensatedBounds()
        {
            CAMShapeTool nominal = Flange();
            CAMShapeTool? compensated = ShapeOffsetHelper.OffsetCamShape(0.5, (CAMShapeTool)nominal.Clone());
            Assert.NotNull(compensated);
            SinglePartInfo? info = PartPanelHelper.CreateSinglePart(nominal, compensated, 1,
                "flange", "flange.CCA", "#808080", new ExtraInfo());
            Assert.NotNull(info);

            AssertBounds(Assert.IsType<CAMShapeTool>(info.RealPart).GetBoundingRectWOThreshold(), 10, 20, 200, 200);
            RectangleF toolBounds = Assert.IsType<CAMShapeTool>(info.Part).GetBoundingRectWOThreshold();
            Assert.Equal(201, toolBounds.Width, 6);
            Assert.Equal(201, toolBounds.Height, 6);
        }

        [Fact]
        public void BoundsFollowPendingAndAppliedMovesWithoutChangingSize()
        {
            CAMShapeTool nominal = Flange();
            AssertBounds(nominal.GetBoundingRectWOThreshold(), 10, 20, 200, 200);

            nominal.MoveShape(new UnitPoint(12.5, -30));
            AssertBounds(nominal.GetBoundingRectWOThreshold(), 22.5, -10, 200, 200);
            nominal.UpdateMeasurementsAndLocation();
            AssertBounds(nominal.GetBoundingRectWOThreshold(), 22.5, -10, 200, 200);
        }

        private static CAMShapeTool Flange()
        {
            UnitPoint[] corners = [new(10, 20), new(210, 20), new(210, 220), new(10, 220)];
            CAMShapeTool? part = CAMShapeTool.CreateCAMShape([
                .. corners.Select((start, index) =>
                    (IDrawObject)LineTool.GetLine(new LineParameter(start, corners[(index + 1) % corners.Length]))),
                CircleTool.GetCircle(new CircleParameter(new UnitPoint(60, 70), 10)),
                CircleTool.GetCircle(new CircleParameter(new UnitPoint(160, 70), 10)),
                CircleTool.GetCircle(new CircleParameter(new UnitPoint(160, 170), 10)),
                CircleTool.GetCircle(new CircleParameter(new UnitPoint(60, 170), 10))]);
            Assert.NotNull(part);
            Assert.Equal(4, part.CAMShapeParam.ClosedShapeInnerObjects.Count);
            return part;
        }

        private static void AssertBounds(RectangleF bounds, double x, double y, double width, double height)
        {
            Assert.Equal(x, bounds.X, 6);
            Assert.Equal(y, bounds.Y, 6);
            Assert.Equal(width, bounds.Width, 6);
            Assert.Equal(height, bounds.Height, 6);
        }
    }
}
