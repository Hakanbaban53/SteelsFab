using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Avalonia.Headless;
using SteelsFab.CadCam.CAD.Canvases;
using SteelsFab.CadCam.CAD.Commands;
using SteelsFab.CadCam.Shared.Commands;
using SteelsFab.CadCam.Shared.Core;
using Xunit;

namespace SteelsFab.Tests
{
    [Collection(nameof(DialogInteractionTests))]
    public sealed class TrimPreviewTests
    {
        [Theory]
        [InlineData((int)CommonEnums.EShape.Line)]
        [InlineData((int)CommonEnums.EShape.Circle)]
        [InlineData((int)CommonEnums.EShape.Arc)]
        [InlineData((int)CommonEnums.EShape.Arc2)]
        [InlineData((int)CommonEnums.EShape.Arc3)]
        [InlineData((int)CommonEnums.EShape.Curve)]
        public async Task HoverIdentifiesOnlyThePieceRemovedByClick(int shapeValue)
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(() =>
            {
                CommonEnums.EShape shape = (CommonEnums.EShape)shapeValue;
                CadCanvas canvas = new();
                canvas.Initialize();
                canvas.DirectXCanvas = new CadCanvasControl { CurrentCanvas = canvas };
                UnitPoint center = new(50, 50);
                IDrawObject target = shapeValue switch
                {
                    (int)CommonEnums.EShape.Line => ShapeFactory.CreateShape(shape, new LineParameter(new UnitPoint(10, 50), new UnitPoint(90, 50))),
                    (int)CommonEnums.EShape.Circle => ShapeFactory.CreateShape(shape, new CircleParameter(center, 30)),
                    (int)CommonEnums.EShape.Arc => ShapeFactory.CreateShape(shape, new ArcParameter(center, 30, 0, 180)),
                    (int)CommonEnums.EShape.Curve => ShapeFactory.CreateShape(shape, new ArcParameter(center, 30, 0, 180).GetCurveParameter()),
                    _ => ShapeFactory.CreateShape(shape, new Arc3Parameter(CommonEnums.EArc3Type.kArc3P123, center, 30, 0, 180, CommonEnums.EArc3PDirection.kCCW))
                };
                LineTool cutter = LineTool.GetLine(new LineParameter(new UnitPoint(50, 0), new UnitPoint(50, 100)));
                canvas.DataModel.AddObject(target);
                TrimCommand trim = new();
                canvas.SetCommand(trim);
                UnitPoint hoverPoint = shape == CommonEnums.EShape.Line ? new UnitPoint(70, 50) : new UnitPoint(74, 68);
                canvas.DataModel.AddToMouseHoverList(target);
                trim.Execute(hoverPoint, CommandEnums.CommandSenderType.MouseMove);
                Assert.Empty(trim.RemovalPreview); // No cut is possible without a boundary.

                canvas.DataModel.AddObject(cutter);
                trim.Execute(hoverPoint, CommandEnums.CommandSenderType.MouseMove);
                IDrawObject preview = Assert.Single(trim.RemovalPreview);
                Assert.NotSame(target, preview);
                Assert.True(preview.IsMouseHover);
                Assert.True(preview.GetPointInShape(canvas, hoverPoint));
                UnitPoint keptPoint = shape == CommonEnums.EShape.Line ? new UnitPoint(30, 50) : new UnitPoint(26, 68);
                Assert.False(preview.GetPointInShape(canvas, keptPoint));
                Assert.Equal(2, canvas.DataModel.DrawingObjects.Count);
                Assert.Same(target, Assert.Single(canvas.DataModel.MouseHoverObjects));

                canvas.DataModel.ClearMouseHoverList();
                trim.Execute(new UnitPoint(500, 500), CommandEnums.CommandSenderType.MouseMove);
                Assert.Empty(trim.RemovalPreview);
                canvas.DataModel.AddToMouseHoverList(target);
                trim.Execute(keptPoint, CommandEnums.CommandSenderType.MouseMove);
                Assert.True(Assert.Single(trim.RemovalPreview).GetPointInShape(canvas, keptPoint));
                trim.Cancel();
                Assert.Empty(trim.RemovalPreview);
                trim.Execute(hoverPoint, CommandEnums.CommandSenderType.MouseMove);
                trim.Complete();
                Assert.Empty(trim.RemovalPreview);

                trim.Execute(hoverPoint, CommandEnums.CommandSenderType.MouseMove);
                trim.Execute(hoverPoint, [target], CommandEnums.CommandSenderType.MouseDown);
                Assert.Empty(trim.RemovalPreview);
                Assert.DoesNotContain(target, canvas.DataModel.DrawingObjects);
                IDrawObject[] remaining = [.. canvas.DataModel.DrawingObjects.Where(item => item != cutter)];
                Assert.NotEmpty(remaining);
                Assert.DoesNotContain(remaining, item => item.GetPointInShape(canvas, hoverPoint));
                Assert.Contains(remaining, item => item.GetPointInShape(canvas, keptPoint));
                return true;
            }, CancellationToken.None).ConfigureAwait(true);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(1)]
        [InlineData(2)]
        [InlineData(3)]
        [InlineData(4)]
        public async Task CompoundPreviewMatchesTheRemovedContourWithoutEditingIt(int shapeKind)
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(() =>
            {
                CadCanvas canvas = new();
                canvas.Initialize();
                canvas.DirectXCanvas = new CadCanvasControl { CurrentCanvas = canvas };
                IDrawObject target = shapeKind switch
                {
                    0 => ShapeFactory.CreateShape(CommonEnums.EShape.Rectangle, new RectangleParameter(new UnitPoint(10, 10), 80, 60)),
                    1 => ShapeFactory.CreateShape(CommonEnums.EShape.PolyLine, new PolyLineParameter([new UnitPoint(10, 10), new UnitPoint(90, 10), new UnitPoint(90, 70)])),
                    2 => ShapeFactory.CreateShape(CommonEnums.EShape.Polygon, new PolygonParameter([new UnitPoint(10, 10), new UnitPoint(90, 10), new UnitPoint(90, 70), new UnitPoint(10, 70), new UnitPoint(10, 10)], new UnitPoint(50, 40), 50, 4, 0)),
                    3 => ShapeFactory.CreateShape(CommonEnums.EShape.Ellipse, new EllipseParameter(new UnitPoint(50, 40), 40, 30, 0)),
                    _ => ShapeFactory.CreateShape(CommonEnums.EShape.Spline, new SplineParameter([new UnitPoint(10, 10), new UnitPoint(90, 10), new UnitPoint(90, 70)], [], 1, .001, .001, [1, 1, 1]))
                };
                double cutX = shapeKind == 3 ? 55 : 50;
                LineTool cutter = LineTool.GetLine(new LineParameter(new UnitPoint(cutX, 0), new UnitPoint(cutX, 80)));
                canvas.DataModel.AddObject(target);
                UnitPoint[] originalPoints = target.GetPolylinePoints(isAllPoints: true);
                TrimCommand trim = new();
                canvas.SetCommand(trim);
                canvas.DataModel.AddToMouseHoverList(target);
                UnitPoint picked = shapeKind == 3 ? new UnitPoint(26, 64) : new UnitPoint(70, 10);
                UnitPoint kept = shapeKind == 3 ? new UnitPoint(74, 64) : new UnitPoint(30, 10);

                trim.Execute(picked, CommandEnums.CommandSenderType.MouseMove);
                Assert.Empty(trim.RemovalPreview);
                canvas.DataModel.AddObject(cutter);

                trim.Execute(picked, CommandEnums.CommandSenderType.MouseMove);
                Assert.NotEmpty(trim.RemovalPreview);
                Assert.Contains(trim.RemovalPreview, part => part.GetPointInShape(canvas, picked));
                Assert.DoesNotContain(trim.RemovalPreview, part => part.GetPointInShape(canvas, kept));
                Assert.Equal(originalPoints, target.GetPolylinePoints(isAllPoints: true));
                Assert.Equal(2, canvas.DataModel.DrawingObjects.Count);
                Assert.Contains(target, canvas.DataModel.DrawingObjects);
                IDrawObject[] preview = [.. trim.RemovalPreview];
                Assert.All(preview, part => Assert.True(part.IsMouseHover));
                Assert.DoesNotContain(preview, part => canvas.DataModel.DrawingObjects.Contains(part));

                trim.Execute(picked, [target], CommandEnums.CommandSenderType.MouseDown);
                Assert.Empty(trim.RemovalPreview);
                Assert.DoesNotContain(target, canvas.DataModel.DrawingObjects);
                IDrawObject[] remaining = [.. canvas.DataModel.DrawingObjects.Where(item => item != cutter)];
                Assert.Contains(remaining, part => part.GetPointInShape(canvas, kept));
                foreach (LineTool removed in preview.Cast<LineTool>())
                {
                    UnitPoint start = removed.LineParam.StartPoint;
                    UnitPoint end = removed.LineParam.EndPoint;
                    UnitPoint middle = new((start.XWhole + end.XWhole) / 2, (start.YWhole + end.YWhole) / 2);
                    Assert.DoesNotContain(remaining, part => part.GetPointInShape(canvas, middle));
                }
                return true;
            }, CancellationToken.None).ConfigureAwait(true);
        }

        [Fact]
        public async Task PreviewUsesClickHitOrderInsteadOfAnEnclosingCirclesInterior()
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(() =>
            {
                CadCanvas canvas = new();
                canvas.Initialize();
                canvas.DirectXCanvas = new CadCanvasControl { CurrentCanvas = canvas };
                IDrawObject circle = ShapeFactory.CreateShape(CommonEnums.EShape.Circle, new CircleParameter(new UnitPoint(50, 50), 100));
                LineTool line = LineTool.GetLine(new LineParameter(new UnitPoint(10, 50), new UnitPoint(90, 50)));
                LineTool cutter = LineTool.GetLine(new LineParameter(new UnitPoint(50, 0), new UnitPoint(50, 100)));
                canvas.DataModel.AddObject(circle);
                canvas.DataModel.AddObject(line);
                canvas.DataModel.AddObject(cutter);
                canvas.DataModel.AddToMouseHoverList(circle);
                canvas.DataModel.AddToMouseHoverList(line);
                TrimCommand trim = new();
                canvas.SetCommand(trim);
                UnitPoint point = new(70, 50);
                trim.Execute(point, CommandEnums.CommandSenderType.MouseMove);
                LineTool preview = Assert.IsType<LineTool>(Assert.Single(trim.RemovalPreview));
                Assert.Equal(new UnitPoint(50, 50), preview.LineParam.StartPoint);
                Assert.Equal(3, canvas.DataModel.DrawingObjects.Count);
                return true;
            }, CancellationToken.None).ConfigureAwait(true);
        }
    }
}
