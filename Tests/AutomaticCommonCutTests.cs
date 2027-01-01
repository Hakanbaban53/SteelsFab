using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Threading;
using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Commands;
using SteelsFab.CadCam.CAM.CommonCut;
using SteelsFab.CadCam.CAM.Lead;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.CAM.Sheets;
using SteelsFab.CadCam.Shared.Commands;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using Xunit;

namespace SteelsFab.Tests
{
    [Collection(nameof(DialogInteractionTests))]
    public sealed class AutomaticCommonCutTests
    {
        private static readonly UnitPoint[] Plate = [new(0, 0), new(100, 0), new(100, 60), new(0, 60)];

        // A leaning side shows a mirrored copy, which a turned one never is.
        private static readonly UnitPoint[] Leaning = [new(0, 0), new(100, 0), new(70, 60), new(0, 60)];

        private static readonly UnitPoint[] Hole = [new(40, 20), new(60, 20), new(60, 40), new(40, 40)];

        [Theory]
        [InlineData(false, 0)]
        [InlineData(false, 90)]
        [InlineData(true, 35)]
        [InlineData(true, 180)]
        [InlineData(true, 270)]
        public async Task TheToolpathCutsTheSharedEdgeOnce(bool leaning, int angle)
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(() =>
            {
                UnitPoint[] corners = leaning ? Leaning : Plate;
                CAMShapeTool part = new([.. Outline(corners), .. Outline(Hole)]) { Data = "part" };
                CommonCutPair pair = CommonCutPair.Create(part, 1000, 1000)!;
                CAMShapeTool nested = (CAMShapeTool)pair.Shape.Clone();
                nested.RotateShape(angle, nested.BoundingBoxCenter);
                nested.Move(new UnitPoint(400, 300));
                nested.UpdateMeasurementsAndLocation();

                CAMShapeTool[] parts = pair.Split(nested);

                Assert.Equal(nested.Area(), parts.Sum(shape => shape.Area()), 3);
                Assert.Equal(nested.CenterOfGravityPoint.X, parts.Average(shape => shape.CenterOfGravityPoint.X), 3);
                Assert.Equal(nested.CenterOfGravityPoint.Y, parts.Average(shape => shape.CenterOfGravityPoint.Y), 3);
                Assert.All(parts, shape => Assert.Equal("part", shape.Data));
                Assert.Equal(parts[0].CommoncutGroupId, parts[1].CommoncutGroupId);
                Assert.NotEqual(parts[0].UniqueID, parts[1].UniqueID);

                CamCanvas canvas = new();
                canvas.Initialize();
                canvas.DirectXCanvas = new CamCanvasControl { CurrentCanvas = canvas };
                canvas.DataModel.AddObjects(canvas.DataModel.ActiveLayer, [.. parts]);
                LeadHelper.InitializeLeadValidationParameters(canvas);
                LeadHelper.SetLeadValidationParameters();
                canvas.ToolPath.GenerateToolPathAsPerSequence();

                double expected = (2 * (Length(corners) + Length(Hole))) - 100;
                Assert.InRange(CutLength(canvas.ToolPath), expected - 2, expected + 2);
                return true;
            }, CancellationToken.None).ConfigureAwait(true);
        }

        [Fact]
        public void APartWithoutAStraightOuterEdgeOrRoomForTwoHasNoPair()
        {
            CAMShapeTool disc = new([CircleTool.GetCircle(new CircleParameter(new UnitPoint(0, 0), 40))]);
            CAMShapeTool plate = new([.. Outline(Plate)]);

            Assert.Null(CommonCutPair.Create(disc, 1000, 1000));
            Assert.Null(CommonCutPair.Create(plate, 110, 110));
            // The long edge would need 120 mm, so the short one is shared.
            Assert.Equal(200, CommonCutPair.Create(plate, 210, 70)!.Shape.BoundingBox.Width, 3);
        }

        [Fact]
        public void ASavedSheetGetsBothPartsInPlaceOfTheNestedPair()
        {
            string file = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName() + ".CCM");
            try
            {
                CAMShapeTool part = new([.. Outline(Plate)]) { Data = "part" };
                CommonCutPair pair = CommonCutPair.Create(part, 1000, 1000)!;
                DrawingLayer layer = new(CommonEnums.CanvasLayers.ActiveLayer, isSelectable: true);
                layer.AddObject([(CAMShapeTool)pair.Shape.Clone(), part]);
                Assert.True(SheetHelper.SaveSheet(new SheetInfo { FileName = file, SheetSize = new(1000, 1000), ActiveLayer = layer, InformerLayer = new DrawingLayer(CommonEnums.CanvasLayers.InformerLayer, isSelectable: false) }));

                CommonCutPair.SplitOnSheets([pair], [file]);

                CAMShapeTool[] parts = [.. SheetHelper.LoadSheet(file)!.ActiveLayer!.Objects.Cast<CAMShapeTool>()];
                Assert.Equal(3, parts.Length);
                Assert.All(parts, shape => Assert.Equal(6000, shape.Area(), 3));
                _ = Assert.Single(parts, shape => shape.CommoncutGroupId == CommonConstants.DefaultCommonCutGroupId);
            }
            finally
            {
                File.Delete(file);
            }
        }

        /// <summary>The pointer leads the copies over the long edge and then over a short one. Going back takes the last copy off.</summary>
        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public async Task CopiesFollowThePointerAcrossTheSharedEdges(bool touch)
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(() =>
            {
                CamCanvas canvas = new();
                canvas.Initialize();
                CamCanvasControl surface = new() { CurrentCanvas = canvas };
                canvas.DirectXCanvas = surface;
                canvas.ConfigurationSettings.SheetWidth = 2000;
                canvas.ConfigurationSettings.SheetHeight = 1000;
                // The saved settings hold another, smaller sheet; only the one on the canvas counts.
                Configuration saved = Configuration.GetConfiguration();
                (double width, double height) = (saved.SheetWidth, saved.SheetHeight);
                (saved.SheetWidth, saved.SheetHeight) = (500, 300);
                CAMShapeTool part = new([.. Outline([.. Plate.Select(corner => corner + new UnitPoint(300, 300))])]) { Data = "part" };
                canvas.PartsCollection.Add(new SinglePartInfo { Data = "part", TotalParts = 9, NestedParts = 1, RealPart = part });
                canvas.DataModel.AddObject(canvas.DataModel.ActiveLayer, part);
                canvas.DataModel.AddObjectToSelectedList(part);
                RectangularCommonCutCommand command = new(followsPointer: true) { CurrentCanvas = canvas };
                canvas.SetCommand(command);
                command.Execute();
                UnitPoint edge = new(350, 360);
                UnitPoint[] path = [new(350, 390), new(450, 395), new(550, 395), new(450, 395)];
                if (touch)
                {
                    Window window = new() { Content = surface, Width = 412, Height = 600 };
                    window.Show();
                    Dispatcher.UIThread.RunJobs();
                    surface.CanvasD2D.CanvasRenderTarget.Resize(new PixelSize(412, 600));
                    surface.FitToWindow(new RectangleF(250, 250, 400, 250));
                    using TouchSelectionTests.Finger finger = new(surface, window);
                    finger.Tap(edge);
                    finger.Press(edge);
                    foreach (UnitPoint point in path)
                    {
                        finger.Move(point);
                    }
                    finger.Release(path[^1]);
                    window.Close();
                }
                else
                {
                    command.Execute(edge, CommandEnums.CommandSenderType.MouseUp);
                    foreach (UnitPoint point in path)
                    {
                        command.Execute(point, CommandEnums.CommandSenderType.MouseMove);
                    }
                    command.Execute(path[^1], CommandEnums.CommandSenderType.MouseUp);
                }

                (saved.SheetWidth, saved.SheetHeight) = (width, height);

                List<CAMShapeTool> parts = canvas.GetCurrentCamShapes();
                Assert.Equal(3, parts.Count);
                Assert.Equal(3, canvas.PartsCollection.Single().NestedParts);
                _ = Assert.Single(parts.Select(shape => shape.CommoncutGroupId).Distinct());
                Assert.Equal([(350, 330), (350, 390), (450, 390)], parts.Select(shape => shape.BoundingBoxCenter).Select(center => ((int)System.Math.Round(center.X), (int)System.Math.Round(center.Y))).Order());

                LeadHelper.InitializeLeadValidationParameters(canvas);
                LeadHelper.SetLeadValidationParameters();
                canvas.ToolPath.GenerateToolPathAsPerSequence();
                // Three outlines of 320 mm less the shared 100 mm and 60 mm edges; the leads take a few millimetres.
                Assert.InRange(CutLength(canvas.ToolPath), 795, 805);
                return true;
            }, CancellationToken.None).ConfigureAwait(true);
        }

        private static double CutLength(ToolPath path)
        {
            return path.SelectMany(lead => lead is AutoOrderedCommonCutCloseShapeLeadPoint joined ? joined.AutoOrderedCommonCutLeadPoints.Cast<LeadPoint>() : [lead])
                .SelectMany(lead => lead.DrawObjects ?? [])
                .Where(edge => edge.OperationMode.Mode != CommonEnums.EOperationMode.CommoncutIgnore)
                .Sum(edge => Length(edge.ShapeParam.Points) / (edge.ShapeParam.Points.Length == 2 ? 2 : 1));
        }

        private static double Length(UnitPoint[] corners)
        {
            return corners.Select((corner, index) => PointHelper.Distance(corner, corners[(index + 1) % corners.Length])).Sum();
        }

        private static IEnumerable<IDrawObject> Outline(UnitPoint[] corners)
        {
            return corners.Select((corner, index) => LineTool.GetLine(new LineParameter(corner, corners[(index + 1) % corners.Length])));
        }
    }
}
