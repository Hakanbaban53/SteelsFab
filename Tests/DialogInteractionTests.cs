using System.Runtime.CompilerServices;
using SteelsFab.Simulator.Core;
using SteelsFab.Pipe.Editors;
using SteelsFab.Pipe.Geometry;
using SteelsFab.CadCam.CAD.Canvases;
using SteelsFab.CadCam.CAD.DrawingDialogs;
using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Connections;
using SteelsFab.CadCam.CAM.DrawingDialogs;
using SteelsFab.CadCam.Shared.Canvases;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.DrawingDialogs;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.ImportExport;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using SteelsFab.CadCam.Shared.UndoRedo;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Styling;
using Avalonia.Themes.Fluent;
using Avalonia.Threading;
using Avalonia.VisualTree;
using netDxf;
using netDxf.Blocks;
using netDxf.Header;
using netDxf.Tables;
using netDxf.Units;
using SkiaSharp;
using SteelsFab.CadCam.CAM.ImportExport;
using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.CAM.Lead;
using SteelsFab.CadCam.CAM.Commands;
using SteelsFab.CadCam.CAM.Nesting;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.CAM.Sheets;
using SteelsFab.CadCam.Shared.Graphics.Scene3D;
using SteelsFab.Data.Model;
using SteelsFab.Data.Storage;
using SteelsFab.Localization;
using SteelsFab.Printing.Utils;
using SteelsFab.Printing.Views;
using Xunit;
using DxfCircle = netDxf.Entities.Circle;
using DxfLine = netDxf.Entities.Line;
using DxfPolyline = netDxf.Entities.Polyline2D;
using Hatch = netDxf.Entities.Hatch;
using HatchBoundaryPath = netDxf.Entities.HatchBoundaryPath;
using HatchFillType = netDxf.Entities.HatchFillType;
using HatchPattern = netDxf.Entities.HatchPattern;
using DXFLibrary = SteelsFab.CadCam.Shared.DXFLibrary;
using SteelsFab.CadCam.CAD.Commands;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.Tests
{
    internal sealed class DialogTestApplication : Application
    {
        public static AppBuilder BuildAvaloniaApp()
        {
            return AppBuilder.Configure<DialogTestApplication>()
                .UseSkia()
                .UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false });
        }

        public override void Initialize()
        {
            Styles.Add(new FluentTheme());
        }
    }

    [CollectionDefinition(nameof(DialogInteractionTests), DisableParallelization = true)]
    public sealed class DialogInteractionTestGroup;

    [Collection(nameof(DialogInteractionTests))]
    public sealed class DialogInteractionTests
    {
        private static readonly string[] LowerCaseExtensions = ["dxf", "cca"];
        private static readonly string[] UpperCaseExtensions = ["DXF", "CCA"];

        /// <summary>A named group outside a window is shared by the whole process, across instances and threads.</summary>
        [Fact]
        public async Task ChoosingALeadModeLeavesOtherDialogsAlone()
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(() =>
            {
                RadioButton first = new UcLeadSettings().GetControl<RadioButton>("rbtnDefaultOuterLeadInLine");
                RadioButton second = new UcLeadSettings().GetControl<RadioButton>("rbtnDefaultOuterLeadInArc");
                first.IsChecked = true;

                second.IsChecked = true;

                Assert.True(first.IsChecked);
                return true;
            }, CancellationToken.None).ConfigureAwait(true);
        }

        [Fact]
        public async Task LeadSpacingUsesOnlyTheSelectedModeAndToleratesEmptyFields()
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(() =>
            {
                UcLeadSettings settings = new();
                using MaterialDataSet catalog = new();
                Dictionary<string, TextBox> standard = settings.GetLeadEditors(
                    catalog.MaterialLeadSettings.NewMaterialLeadSettingsRow(), alternative: false);
                Dictionary<string, TextBox> alternative = settings.GetLeadEditors(
                    catalog.MaterialAlternativeLeadSettings.NewMaterialAlternativeLeadSettingsRow(), alternative: true);
                Assert.Equal(16, standard.Count);
                Assert.Equal(16, alternative.Count);
                TextBox length = standard["OuterLeadInLineLength"];
                RadioButton line = settings.GetControl<RadioButton>("rbtnDefaultOuterLeadInLine");
                line.IsChecked = true;
                length.Text = null;
                Assert.False(settings.CheckLeadInLeadOutLength(5));
                length.Text = "8";
                Assert.False(settings.CheckLeadInLeadOutLength(8));
                Assert.True(settings.CheckLeadInLeadOutLength(5));
                line.IsChecked = false;
                Assert.False(settings.CheckLeadInLeadOutLength(5));
                return true;
            }, CancellationToken.None).ConfigureAwait(true);
        }

        static DialogInteractionTests()
        {
            ProtoBufInitializer.Init();
        }

        [Theory]
        [InlineData(false, false)]
        [InlineData(true, true)]
        public async Task PreservesSolidHatchAndIslandsAsNonProductionCadReferences(bool binary, bool insideBlock)
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            CancellationToken token = TestContext.Current.CancellationToken;
            _ = await session.Dispatch(() =>
            {
                DirectoryInfo directory = Directory.CreateTempSubdirectory("steelsfab-dxf-hatch-");
                try
                {
                    string source = Path.Combine(directory.FullName, "source.dxf");
                    string native = Path.Combine(directory.FullName, "model.cca");
                    string output = Path.Combine(directory.FullName, "model.dxf");
                    DxfDocument document = new(DxfVersion.AutoCad2007);
                    document.DrawingVariables.InsUnits = DrawingUnits.Inches;
                    document.AddEntity(Rectangle(0, 0, 8, 4));
                    Hatch hatch = new(HatchPattern.Solid,
                        [new HatchBoundaryPath([Rectangle(1, 1, 3, 2)]), new HatchBoundaryPath([new DxfCircle(new Vector2(2, 1.5), 0.25)])],
                        associative: false)
                    {
                        Layer = new Layer("Shading"),
                        Color = AciColor.Red
                    };
                    if (insideBlock)
                    {
                        Block block = new("Detail", [hatch]);
                        document.AddEntity(new netDxf.Entities.Insert(block, new Vector2(1, 1)) { Scale = new Vector3(1.5, 0.75, 1) });
                    }
                    else
                    {
                        document.AddEntity(hatch);
                    }

                    Assert.True(document.Save(source, isBinary: binary));

                    DxfImportExport importer = new(CommonEnums.EMeasurementUnit.MM);
                    List<IDrawObject> drawing = importer.Open(source);
                    JoinTool reference = AssertReference(drawing, new UnitPoint(0, 0));
                    reference.Move(new UnitPoint(8, 12));
                    _ = AssertReference(drawing, new UnitPoint(8, 12));
                    Assert.True(new CCAImportExport().Save(drawing, native));
                    List<IDrawObject> reopened = StaticCanvas.OpenFile(native, token);
                    _ = AssertReference(reopened, new UnitPoint(8, 12));
                    Assert.True(importer.Save(reopened, output));
                    _ = AssertReference(importer.Open(output), new UnitPoint(8, 12));

                    DxfDocument independent = DxfDocument.Load(output);
                    Hatch saved = Assert.Single(insideBlock
                        ? independent.Entities.All.OfType<netDxf.Entities.Insert>().Single().Block.Entities.OfType<Hatch>()
                        : independent.Entities.All.OfType<Hatch>());
                    Assert.Equal("Shading", saved.Layer.Name);
                    Assert.Equal(HatchFillType.SolidFill, saved.Pattern.Fill);
                    Assert.Equal(2, saved.BoundaryPaths.Count);
                    IEnumerable<HatchBoundaryPath.Edge> edges = saved.BoundaryPaths.SelectMany(path => path.Edges);
                    if (insideBlock)
                    {
                        HatchBoundaryPath.Ellipse island = Assert.Single(edges.OfType<HatchBoundaryPath.Ellipse>());
                        Assert.Equal(9.525, island.EndMajorAxis.Modulus(), 7);
                        Assert.Equal(0.5, island.MinorRatio, 7);
                    }
                    else
                    {
                        HatchBoundaryPath.Arc island = Assert.Single(edges.OfType<HatchBoundaryPath.Arc>());
                        Assert.Equal(6.35, island.Radius, 7);
                    }
                    return true;
                }
                finally
                {
                    directory.Delete(recursive: true);
                }
            }, token).ConfigureAwait(true);

            JoinTool AssertReference(List<IDrawObject> drawing, UnitPoint offset)
            {
                JoinTool reference = Assert.IsType<JoinTool>(Assert.Single(drawing.SelectMany(shape => shape.VisibleDxfObjects()),
                    shape => shape.DxfLayerName == "Shading"));
                Assert.False(reference.IsProductionGeometry);
                Geometry geometry = Assert.IsType<Geometry>(CanvasContour.CreateGeometry(reference), exactMatch: false);
                Assert.True(geometry.FillContains(ToCanvas(1.5, 1.5, offset)));
                Assert.False(geometry.FillContains(ToCanvas(2, 1.5, offset)));
                List<IDrawObject> production = drawing.ExpandInsertsForTransfer();
                Assert.DoesNotContain(production, shape => shape.DxfLayerName == "Shading");
                CAMShapeTool part = new(production);
                Assert.Equal(203.2, part.BoundingBox.Width, 4);
                Assert.Equal(101.6, part.BoundingBox.Height, 4);
                Assert.Empty(part.CAMShapeParam.ClosedShapeInnerObjects);
                Assert.Empty(part.CAMShapeParam.MarkingShapes);
                return reference;
            }

            Point ToCanvas(double xInches, double yInches, UnitPoint offset)
            {
                double x = insideBlock ? (xInches * 1.5) + 1 : xInches;
                double y = insideBlock ? (yInches * 0.75) + 1 : yInches;
                return new Point((x * 25.4) + offset.XWhole, -((y * 25.4) + offset.YWhole));
            }

            static DxfPolyline Rectangle(double left, double bottom, double right, double top)
            {
                return new([new Vector2(left, bottom), new Vector2(right, bottom),
                    new Vector2(right, top), new Vector2(left, top)], isClosed: true);
            }
        }

        [Fact]
        public async Task NormalizesLinearDimensionsWithTheirDrawingAndKeepsThemOutOfCam()
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            CancellationToken token = TestContext.Current.CancellationToken;
            _ = await session.Dispatch(() =>
            {
                DirectoryInfo directory = Directory.CreateTempSubdirectory("steelsfab-dxf-dimension-units-");
                try
                {
                    string source = Path.Combine(directory.FullName, "inch.dxf");
                    string native = Path.Combine(directory.FullName, "plate.cca");
                    string saved = Path.Combine(directory.FullName, "plate.dxf");
                    DxfDocument document = new(DxfVersion.AutoCad2007) { BuildDimensionBlocks = true };
                    document.DrawingVariables.InsUnits = DrawingUnits.Inches;
                    document.AddEntity(new DxfPolyline([new Vector2(0, 0), new Vector2(8, 0),
                        new Vector2(8, 4), new Vector2(0, 4)], isClosed: true));
                    document.AddEntity(new netDxf.Entities.LinearDimension(new Vector2(0, 4), new Vector2(8, 4), 1, 0));
                    document.AddEntity(new netDxf.Entities.LinearDimension(new Vector2(8, 0), new Vector2(8, 4), 1, 90));
                    document.AddEntity(new netDxf.Entities.AlignedDimension(new Vector2(0, 4), new Vector2(3, 0), 1) { UserText = "REF" });
                    Assert.True(document.Save(source));

                    DxfImportExport importer = new(CommonEnums.EMeasurementUnit.MM);
                    List<IDrawObject> drawing = importer.Open(source);
                    AssertDrawing(drawing);
                    Assert.True(new CCAImportExport().Save(drawing, native));
                    List<IDrawObject> reopened = StaticCanvas.OpenFile(native, token);
                    AssertDrawing(reopened);
                    Assert.True(importer.Save(reopened, saved));
                    AssertDrawing(importer.Open(saved));

                    netDxf.Entities.Dimension[] dimensions = [.. DxfDocument.Load(saved).Entities.All.OfType<netDxf.Entities.Dimension>()];
                    Assert.Equal(3, dimensions.Length);
                    Assert.Equal(203.2, dimensions[0].Measurement, 6);
                    Assert.Equal(101.6, dimensions[1].Measurement, 6);
                    Assert.Equal(127, dimensions[2].Measurement, 6);
                    Assert.Equal("REF", dimensions[2].UserText);

                    string invalid = Path.Combine(directory.FullName, "scaled-label.dxf");
                    string original = File.ReadAllText(source).ReplaceLineEndings("\n");
                    string mismatched = original.Replace("8.0000\n", "16.0000\n", StringComparison.Ordinal);
                    Assert.NotEqual(original, mismatched);
                    File.WriteAllText(invalid, mismatched);
                    _ = Assert.Throws<InvalidDataException>(() => importer.Open(invalid));
                }
                finally
                {
                    directory.Delete(recursive: true);
                }
                return true;
            }, token).ConfigureAwait(true);

            static void AssertDrawing(List<IDrawObject> drawing)
            {
                CompositeDimensionParameter horizontal = Assert.Single(drawing.OfType<HorizontalDimensionTool>()).DimensionParameter;
                CompositeDimensionParameter vertical = Assert.Single(drawing.OfType<VerticalDimensionTool>()).DimensionParameter;
                double width = 203.2;
                double height = 101.6;
                Assert.Equal(width, horizontal.DimensionOwnerDetails!.Single().Points.Last().XWhole, 6);
                Assert.Equal(height, vertical.DimensionOwnerDetails!.Single().Points.Last().YWhole, 6);
                TextParameter widthLabel = Assert.Single(horizontal.DimensionObjects!.OfType<TextTool>()).TextParam;
                TextParameter heightLabel = Assert.Single(vertical.DimensionObjects!.OfType<TextTool>()).TextParam;
                Assert.Equal(width, double.Parse(widthLabel.Text!, CultureInfo.InvariantCulture), 6);
                Assert.Equal(height, double.Parse(heightLabel.Text!, CultureInfo.InvariantCulture), 6);
                Assert.Equal(0, widthLabel.Angle, 6);
                Assert.Equal(90, heightLabel.Angle, 6);
                CompositeDimensionParameter referenceLabel = Assert.Single(drawing.OfType<AlignDimensionTool>()).DimensionParameter;
                Assert.Equal("REF", Assert.Single(referenceLabel.DimensionObjects!.OfType<TextTool>()).TextParam.Text);
                Assert.All(drawing.OfType<CompositeDimensionTool>(), dimension => Assert.False(dimension.IsProductionGeometry));
                CAMShapeTool part = new([.. drawing.Where(shape => shape.IsProductionGeometry)]);
                Assert.Equal(width, part.BoundingBox.Width, 4);
                Assert.Equal(height, part.BoundingBox.Height, 4);
                Assert.Empty(part.CAMShapeParam.ClosedShapeInnerObjects);
            }
        }

        [Fact]
        public void PreservesSimpleDxfLinetypesAndPhysicalScaleAcrossNestedBlocks()
        {
            DirectoryInfo directory = Directory.CreateTempSubdirectory("steelsfab-dxf-linetypes-");
            try
            {
                string source = Path.Combine(directory.FullName, "pattern.dxf");
                string native = Path.Combine(directory.FullName, "pattern.cca");
                string saved = Path.Combine(directory.FullName, "saved.dxf");
                File.WriteAllText(source, "0\nSECTION\n2\nHEADER\n9\n$ACADVER\n1\nAC1021\n" +
                    "9\n$INSUNITS\n70\n1\n9\n$LTSCALE\n40\n2\n0\nENDSEC\n" +
                    "0\nSECTION\n2\nTABLES\n0\nTABLE\n2\nLTYPE\n70\n2\n" +
                    "0\nLTYPE\n2\nDash\n70\n0\n3\nDash\n72\n65\n73\n2\n40\n0.3\n49\n0.2\n74\n0\n49\n-0.1\n74\n0\n" +
                    "0\nLTYPE\n2\nDot\n70\n0\n3\nDot\n72\n65\n73\n2\n40\n0.2\n49\n0\n74\n0\n49\n-0.2\n74\n0\n0\nENDTAB\n" +
                    "0\nTABLE\n2\nLAYER\n70\n1\n0\nLAYER\n2\nPattern\n70\n0\n62\n1\n6\nDash\n0\nENDTAB\n0\nENDSEC\n" +
                    "0\nSECTION\n2\nBLOCKS\n0\nBLOCK\n2\nInner\n" +
                    Line("0", 1, "6\nBYLAYER\n48\n0.5\n") + Line("0", 2, "6\nBYBLOCK\n48\n2\n") +
                    Line("0", 3, "6\nCONTINUOUS\n") + "0\nENDBLK\n" +
                    "0\nBLOCK\n2\nOuter\n0\nINSERT\n2\nInner\n8\n0\n6\nBYBLOCK\n0\nENDBLK\n0\nENDSEC\n" +
                    "0\nSECTION\n2\nENTITIES\n" + Line("Pattern", 0, "") +
                    "0\nINSERT\n2\nOuter\n8\nPattern\n6\nDot\n0\nENDSEC\n0\nEOF\n");

                DxfImportExport importer = new(CommonEnums.EMeasurementUnit.MM);
                List<IDrawObject> drawing = importer.Open(source);
                Assert.True(new CCAImportExport().Save(drawing, native));
                List<IDrawObject> reopened = StaticCanvas.OpenFile(native, TestContext.Current.CancellationToken);
                Assert.NotNull(reopened);
                Assert.True(importer.Save(reopened, saved));
                DxfDocument independent = DxfDocument.Load(saved);
                Assert.Equal("Dash", independent.Layers["Pattern"].Linetype.Name);
                DxfLine main = Assert.Single(independent.Entities.All.OfType<DxfLine>());
                Assert.Equal("ByLayer", main.Linetype.Name, ignoreCase: true);
                netDxf.Entities.Insert outer = Assert.Single(independent.Entities.All.OfType<netDxf.Entities.Insert>());
                Assert.Equal("Dot", outer.Linetype.Name, ignoreCase: true);
                netDxf.Entities.Insert inner = Assert.Single(outer.Block.Entities.OfType<netDxf.Entities.Insert>());
                Assert.Equal("ByBlock", inner.Linetype.Name, ignoreCase: true);
                DxfLine[] lines = [.. inner.Block.Entities.OfType<DxfLine>().OrderBy(line => line.StartPoint.Y)];
                Assert.Equal(["BYLAYER", "BYBLOCK", "CONTINUOUS"], lines.Select(line => line.Linetype.Name.ToUpperInvariant()));
                Assert.Equal(10.16, main.Layer.Linetype.Segments[0].Length * main.LinetypeScale * independent.DrawingVariables.LtScale, 8);
                Assert.Equal(5.08, independent.Linetypes["Dash"].Segments[0].Length * lines[0].LinetypeScale * independent.DrawingVariables.LtScale, 8);
                Assert.Equal(-20.32, outer.Linetype.Segments[1].Length * lines[1].LinetypeScale * independent.DrawingVariables.LtScale, 8);

                IOrderedEnumerable<LineTool> expected = reopened.ExpandInsertsForTransfer().OfType<LineTool>().OrderBy(line => line.LineParam.StartPoint.YWhole);
                IOrderedEnumerable<LineTool> actual = importer.Open(saved).ExpandInsertsForTransfer().OfType<LineTool>().OrderBy(line => line.LineParam.StartPoint.YWhole);
                Assert.Equal(expected.Select(line => line.LineParam.StartPoint), actual.Select(line => line.LineParam.StartPoint));
                Assert.Equal(expected.Select(line => line.OperationMode.Mode), actual.Select(line => line.OperationMode.Mode));
            }
            finally
            {
                directory.Delete(recursive: true);
            }

            static string Line(string layer, int y, string attributes)
            {
                return $"0\nLINE\n8\n{layer}\n{attributes}10\n0\n20\n{y}\n11\n8\n21\n{y}\n";
            }
        }

        [Theory]
        [InlineData("Missing", "1")]
        [InlineData("Complex", "1")]
        [InlineData("Simple", "0")]
        public void ReportsUnsupportedDxfLinetypesWithTheirNameAndLocation(string name, string scale)
        {
            DirectoryInfo directory = Directory.CreateTempSubdirectory("steelsfab-dxf-linetype-error-");
            try
            {
                string path = Path.Combine(directory.FullName, "invalid.dxf");
                File.WriteAllText(path, "0\nSECTION\n2\nTABLES\n0\nTABLE\n2\nLTYPE\n70\n2\n" +
                    "0\nLTYPE\n2\nComplex\n73\n2\n49\n1\n74\n2\n49\n-1\n74\n0\n" +
                    "0\nLTYPE\n2\nSimple\n73\n2\n49\n1\n74\n0\n49\n-1\n74\n0\n" +
                    "0\nENDTAB\n0\nENDSEC\n0\nSECTION\n2\nENTITIES\n0\nLINE\n8\n0\n" +
                    $"6\n{name}\n48\n{scale}\n10\n0\n20\n0\n11\n2\n21\n0\n0\nENDSEC\n0\nEOF\n");
                InvalidDataException error = Assert.Throws<InvalidDataException>(() => new DxfImportExport().Open(path));
                Assert.Contains(name, error.Message, StringComparison.OrdinalIgnoreCase);
                File.WriteAllText(path, File.ReadAllText(path).Replace($"6\n{name}\n", "6\nCONTINUOUS\n", StringComparison.Ordinal));
                _ = Assert.Single(new DxfImportExport().Open(path));
            }
            finally
            {
                directory.Delete(recursive: true);
            }
        }

        [Fact]
        public void ResolvesDxfColorsAcrossLayersAndNestedBlocksAndPreservesThemOnSave()
        {
            DirectoryInfo directory = Directory.CreateTempSubdirectory("steelsfab-dxf-colors-");
            try
            {
                CancellationToken token = TestContext.Current.CancellationToken;
                string source = Path.Combine(directory.FullName, "colors.dxf");
                string native = Path.Combine(directory.FullName, "colors.cca");
                string saved = Path.Combine(directory.FullName, "saved.dxf");
                File.WriteAllText(source, "0\nSECTION\n2\nHEADER\n9\n$ACADVER\n1\nAC1021\n0\nENDSEC\n" +
                    "0\nSECTION\n2\nTABLES\n0\nTABLE\n2\nLAYER\n70\n3\n" +
                    "0\nLAYER\n2\n0\n70\n0\n62\n7\n6\nCONTINUOUS\n" +
                    "0\nLAYER\n2\nRed\n70\n0\n62\n1\n6\nCONTINUOUS\n" +
                    "0\nLAYER\n2\nCyan\n70\n0\n62\n4\n6\nCONTINUOUS\n0\nENDTAB\n0\nENDSEC\n" +
                    "0\nSECTION\n2\nBLOCKS\n0\nBLOCK\n2\nInner\n" +
                    Line("0", 30) + Line("Cyan", 40, "62\n0\n") + Line("Cyan", 50) +
                    Line("0", 60, "62\n4\n420\n8388736\n") + Line("0", 70, "62\n1\n1001\nSTEELSCAM_ROLE\n1070\n1\n") +
                    "0\nENDBLK\n0\nBLOCK\n2\nOuter\n0\nINSERT\n2\nInner\n8\n0\n62\n0\n" +
                    "0\nENDBLK\n0\nENDSEC\n0\nSECTION\n2\nENTITIES\n" +
                    Line("Red", 10) + Line("Unknown", 20) +
                    "0\nINSERT\n2\nOuter\n8\nRed\n62\n3\n0\nENDSEC\n0\nEOF\n");
                DxfImportExport importer = new(CommonEnums.EMeasurementUnit.MM);
                List<IDrawObject> drawing = importer.Open(source);
                AssertModes(drawing);
                Assert.True(new CCAImportExport().Save(drawing, native));
                List<IDrawObject> reopened = StaticCanvas.OpenFile(native, token);
                AssertModes(reopened);
                Assert.True(importer.Save(reopened, saved));
                AssertModes(importer.Open(saved));

                DxfDocument independent = DxfDocument.Load(saved);
                Assert.Equal(1, independent.Layers["Red"].Color.Index);
                Assert.Equal(4, independent.Layers["Cyan"].Color.Index);
                Assert.All(independent.Entities.All.OfType<DxfLine>(), line => Assert.True(line.Color.IsByLayer));
                netDxf.Entities.Insert outer = Assert.Single(independent.Entities.All.OfType<netDxf.Entities.Insert>());
                Assert.Equal(3, outer.Color.Index);
                netDxf.Entities.Insert inner = Assert.Single(outer.Block.Entities.OfType<netDxf.Entities.Insert>());
                Assert.True(inner.Color.IsByBlock);
                Assert.Equal("0", inner.Layer.Name);
                List<DxfLine> lines = [.. inner.Block.Entities.OfType<DxfLine>().OrderBy(line => line.StartPoint.Y)];
                Assert.Equal(["0", "Cyan", "Cyan", "0", "0"], lines.Select(line => line.Layer.Name));
                Assert.True(lines[0].Color.IsByLayer);
                Assert.True(lines[1].Color.IsByBlock);
                Assert.True(lines[2].Color.IsByLayer);
                Assert.True(lines[3].Color.UseTrueColor);
                Assert.Equal(128, lines[3].Color.R);
                Assert.Equal(0, lines[3].Color.G);
                Assert.Equal(128, lines[3].Color.B);
            }
            finally
            {
                directory.Delete(recursive: true);
            }

            static string Line(string layer, int y, string attributes = "")
            {
                return $"0\nLINE\n8\n{layer}\n{attributes}10\n0\n20\n{y}\n11\n100\n21\n{y}\n";
            }

            static void AssertModes(List<IDrawObject> drawing)
            {
                List<LineTool> lines = [.. drawing.ExpandInsertsForTransfer().OfType<LineTool>().OrderBy(line => line.LineParam.StartPoint.YWhole)];
                Assert.Equal(
                [
                    CommonEnums.EOperationMode.Marking, CommonEnums.EOperationMode.Cutting,
                    CommonEnums.EOperationMode.Marking, CommonEnums.EOperationMode.Cutting,
                    CommonEnums.EOperationMode.OpenShape, CommonEnums.EOperationMode.Cutting,
                    CommonEnums.EOperationMode.Cutting
                ], lines.Select(line => line.OperationMode.Mode));
                Assert.Equal([new(1), new(7), new(1), new(3), new(4), new(7, 0x800080), new(1)],
                    lines.Select(line => line.DxfDisplayColor));
                Assert.Equal(ProductionRole.Cut, lines[^1].EffectiveProductionRole);
            }
        }

        [Fact]
        public void DxfLayerLockProtectsGeometryAndSurvivesBothDrawingFormats()
        {
            DirectoryInfo directory = Directory.CreateTempSubdirectory("steelsfab-dxf-layer-lock-");
            try
            {
                string path = Path.Combine(directory.FullName, "locked.dxf");
                CancellationToken token = TestContext.Current.CancellationToken;
                File.WriteAllText(path, "0\nSECTION\n2\nTABLES\n0\nTABLE\n2\nLAYER\n70\n3\n" +
                    "0\nLAYER\n2\n0\n70\n4\n62\n7\n6\nCONTINUOUS\n" +
                    "0\nLAYER\n2\nProtected\n70\n4\n62\n7\n6\nCONTINUOUS\n" +
                    "0\nLAYER\n2\nEditable\n70\n0\n62\n7\n6\nCONTINUOUS\n0\nENDTAB\n0\nENDSEC\n" +
                    "0\nSECTION\n2\nBLOCKS\n0\nBLOCK\n2\nprofile\n" + Circle("Protected", 5) + "0\nENDBLK\n0\nENDSEC\n" +
                    "0\nSECTION\n2\nENTITIES\n" + Circle("protected", 100) + Circle("Editable", 10) +
                    "0\nCIRCLE\n8\n0\n10\n40\n20\n20\n40\n5\n" +
                    "0\nINSERT\n2\nprofile\n8\nEditable\n10\n25\n20\n20\n0\nENDSEC\n0\nEOF\n");

                List<IDrawObject> drawing = StaticCanvas.OpenFile(path, token);
                CheckSelectionAndTransfer(drawing);
                string native = Path.Combine(directory.FullName, "saved.CCA");
                Assert.True(new CCAImportExport().Save(drawing, native));
                CheckSelectionAndTransfer(StaticCanvas.OpenFile(native, token));
                string dxf = Path.Combine(directory.FullName, "saved.dxf");
                Assert.True(new DxfImportExport(CommonEnums.EMeasurementUnit.MM).Save(drawing, dxf));
                DxfDocument independentlyRead = DxfDocument.Load(dxf);
                Assert.True(independentlyRead.Layers["0"].IsLocked);
                Assert.True(independentlyRead.Layers["Protected"].IsLocked);
                Assert.False(independentlyRead.Layers["Editable"].IsLocked);
                CheckSelectionAndTransfer(StaticCanvas.OpenFile(dxf, token));
            }
            finally
            {
                directory.Delete(recursive: true);
            }

            static string Circle(string layer, int radius)
            {
                return $"0\nCIRCLE\n8\n{layer}\n10\n0\n20\n0\n40\n{radius}\n";
            }

            static void CheckSelectionAndTransfer(List<IDrawObject> shapes)
            {
                DataModel model = new();
                model.AddObjects(model.ActiveLayer, shapes);
                model.AddAllToSelectedObjectList();
                Assert.Equal(10, Assert.IsType<CircleTool>(Assert.Single(model.SelectedObjects)).CircleParam.Radius);
                List<IDrawObject> productionGeometry = shapes.ExpandInsertsForTransfer();
                Assert.Equal(4, productionGeometry.Count);
                PartTransferGeometry? validation = PartTransferGeometry.Check(productionGeometry);
                Assert.NotNull(validation);
                CAMShapeTool part = new(productionGeometry.CloneWithSameId());
                Assert.True(validation.Matches([part], 0.1));
                Assert.Equal(3, part.CAMShapeParam.ClosedShapeInnerObjects.Count);
                model.DeleteSelectedObjects();
                Assert.Equal(3, model.ActiveDrawingObjects.Count);
            }
        }

        [Theory]
        [InlineData(DrawingUnits.Unitless, false)]
        [InlineData(DrawingUnits.Inches, false)]
        [InlineData(DrawingUnits.Inches, true)]
        public void ChecksInchDxfPlateBeforePersistingCamGeometry(DrawingUnits units, bool openCut)
        {
            DirectoryInfo directory = Directory.CreateTempSubdirectory("steelsfab-cam-dxf-");
            try
            {
                string source = Path.Combine(directory.FullName, "inch-plate.dxf");
                DxfDocument document = new(DxfVersion.AutoCad2000);
                document.DrawingVariables.InsUnits = units;
                List<Vector2> outline =
                [ PointInInches(0, 0), PointInInches(200, 0),
                    PointInInches(200, 100), PointInInches(0, 100) ];
                if (openCut)
                {
                    outline.Add(PointInInches(0, 0.08));
                }

                document.AddEntity(new DxfPolyline(outline, !openCut));
                foreach ((int x, int y) in new[] { (15, 15), (185, 15), (15, 85), (185, 85) })
                {
                    document.AddEntity(new DxfCircle(PointInInches(x, y), 5 / 25.4));
                }

                document.AddEntity(new DxfLine(PointInInches(50, 50), PointInInches(150, 50))
                {
                    Color = AciColor.FromCadIndex(100)
                });
                Assert.True(document.Save(source));

                bool asked = false;
                DxfImportExport importer = new(CommonEnums.EMeasurementUnit.MM);
                List<IDrawObject> drawing = importer.Open(source, reportInvalidFormat: false, (bounds, target) =>
                {
                    asked = true;
                    Assert.Equal(DrawingUnits.Millimeters, target);
                    Assert.Equal(200 / 25.4, bounds.Width, 6);
                    return OpenFileCommand.DxfUnitsFromChoice(CommonEnums.MessageBoxResult.No);
                });
                Assert.Equal(units == DrawingUnits.Unitless, asked);
                if (asked)
                {
                    Assert.Empty(importer.Open(source, reportInvalidFormat: false, (_, _) =>
                        OpenFileCommand.DxfUnitsFromChoice(CommonEnums.MessageBoxResult.Cancel)));
                }

                List<IDrawObject> edges = ShapeHelper.ConvertShapesToLineCurveCirclEllipseOnly(drawing);
                PartTransferGeometry? validation = PartTransferGeometry.Check(edges);
                if (openCut)
                {
                    Assert.False(validation?.Matches([new CAMShapeTool(edges.CloneWithSameId())], 0.1) ?? false);
                    return;
                }

                Assert.NotNull(validation);
                CAMShapeTool part = new(edges.CloneWithSameId());
                Assert.True(validation.Matches([part], 0.1));
                string saved = Path.Combine(directory.FullName, "part.CCA");
                Assert.True(new CCAImportExport().Save(part.GetDrawingObjects(), saved));
                CAMShapeTool reopened = new(StaticCanvas.OpenFile(saved, TestContext.Current.CancellationToken));
                Assert.True(validation.Matches([reopened], 0.1));
                Assert.Equal(200, reopened.BoundingBox.Width, 5);
                Assert.Equal(100, reopened.BoundingBox.Height, 5);
                _ = Assert.Single(reopened.CAMShapeParam.MarkingShapes);
                Assert.Equal(4, reopened.CAMShapeParam.ClosedShapeInnerObjects.Count);
                foreach (CloseShapeTool hole in reopened.CAMShapeParam.ClosedShapeInnerObjects)
                {
                    Assert.Equal(5, Assert.IsType<CircleTool>(Assert.Single(hole.CloseShapeParam.DrawingObjects)).CircleParam.Radius, 9);
                }
            }
            finally
            {
                directory.Delete(recursive: true);
            }

            static Vector2 PointInInches(double x, double y)
            {
                return new(x / 25.4, y / 25.4);
            }
        }

        [Fact]
        public async Task ExplicitlyMarksImportedTextWithoutReplacingItsEditableGeometry()
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            CancellationToken token = TestContext.Current.CancellationToken;
            _ = await session.Dispatch(() =>
            {
                DirectoryInfo directory = Directory.CreateTempSubdirectory("steelsfab-dxf-marking-text-");
                try
                {
                    string source = Path.Combine(directory.FullName, "labels.dxf");
                    string native = Path.Combine(directory.FullName, "labels.cca");
                    string exported = Path.Combine(directory.FullName, "labels-export.dxf");
                    DxfDocument document = new(DxfVersion.AutoCad2007);
                    document.DrawingVariables.InsUnits = DrawingUnits.Millimeters;
                    Layer labelLayer = new("Labels") { Color = AciColor.Red };
                    document.AddEntity(new DxfPolyline([new Vector2(0, 0), new Vector2(200, 0),
                        new Vector2(200, 100), new Vector2(0, 100)], isClosed: true));
                    document.AddEntity(new netDxf.Entities.Text("B", new Vector2(45, 35), 8) { Layer = labelLayer, Rotation = 90 });
                    document.AddEntity(new netDxf.Entities.MText("I", new Vector2(90, 40), 8)
                    {
                        Layer = labelLayer,
                        AttachmentPoint = netDxf.Entities.MTextAttachmentPoint.MiddleCenter,
                        Rotation = 30,
                        Value = @"I\PI"
                    });
                    document.AddEntity(new netDxf.Entities.Text("REF", new Vector2(135, 35), 6) { Layer = labelLayer });
                    document.AddEntity(new netDxf.Entities.MText("FMT", new Vector2(135, 60), 6)
                    {
                        Layer = labelLayer,
                        Value = @"{\C1;FMT}"
                    });
                    Assert.True(document.Save(source));

                    List<IDrawObject> drawing = StaticCanvas.OpenFile(source, token);
                    TextTool label = Assert.Single(drawing.OfType<TextTool>(), text => text.TextParam.Text == "B");
                    MTextTool multiline = Assert.Single(drawing.OfType<MTextTool>(), text => !text.MTextParam.ContainsDxfFormatting);
                    MTextTool formatted = Assert.Single(drawing.OfType<MTextTool>(), text => text.MTextParam.ContainsDxfFormatting);
                    CadCanvas canvas = new();
                    canvas.Initialize();
                    canvas.DirectXCanvas = new CadCanvasControl { CurrentCanvas = canvas };
                    IModel model = canvas.DataModel;
                    model.AddObjects(model.ActiveLayer, drawing);
                    model.UndoRedoBuffer.Clear();

                    Assert.Empty(CadProductionRoles.Targets(model, [label], ProductionRole.Marking, byLayer: true));
                    Assert.Empty(CadProductionRoles.Targets(model, [label], ProductionRole.Cut, byLayer: false));
                    Assert.False(CadProductionRoles.Assign(model, [formatted], ProductionRole.Marking, byLayer: false));
                    Assert.True(CadProductionRoles.Assign(model, [label, multiline], ProductionRole.Marking, byLayer: false));
                    Assert.True(model.DoUndo(canvas));
                    Assert.Equal(ProductionRole.Unspecified, label.ProductionRole);
                    Assert.Equal(ProductionRole.Unspecified, multiline.ProductionRole);
                    Assert.True(model.DoRedo(canvas));
                    Assert.Same(label, Assert.Single(model.ActiveDrawingObjects.OfType<TextTool>(), text => text.TextParam.Text == "B"));

                    (RectangleF Text, RectangleF Multiline) marking = AssertMarking(drawing);
                    Assert.True(new CCAImportExport().Save(drawing, native));
                    AssertSameMarking(marking, AssertMarking(StaticCanvas.OpenFile(native, token)));
                    Assert.True(new DxfImportExport().Save(drawing, exported));
                    AssertSameMarking(marking, AssertMarking(StaticCanvas.OpenFile(exported, token)));

                    DxfDocument independent = DxfDocument.Load(exported);
                    netDxf.Entities.Text rotated = Assert.Single(independent.Entities.All.OfType<netDxf.Entities.Text>(), text => text.Value == "B");
                    Assert.Equal(90, rotated.Rotation);
                    Assert.Equal(8, rotated.Height);
                    Assert.Contains(independent.Entities.All.OfType<netDxf.Entities.MText>(), text => text.Value == @"{\C1;FMT}");

                    formatted.AssignProductionRole(ProductionRole.Marking);
                    Assert.Null(PartTransferGeometry.ExpandMarkingText(drawing.ExpandInsertsForTransfer(), out _));
                }
                finally
                {
                    directory.Delete(recursive: true);
                }
                return true;
            }, token).ConfigureAwait(true);

            static (RectangleF Text, RectangleF Multiline) AssertMarking(List<IDrawObject> drawing)
            {
                TextTool label = Assert.Single(drawing.OfType<TextTool>(), text => text.TextParam.Text == "B");
                MTextTool multiline = Assert.Single(drawing.OfType<MTextTool>(), text => !text.MTextParam.ContainsDxfFormatting);
                TextTool reference = Assert.Single(drawing.OfType<TextTool>(), text => text.TextParam.Text == "REF");
                Assert.Equal(ProductionRole.Marking, label.EffectiveProductionRole);
                Assert.Equal(ProductionRole.Marking, multiline.EffectiveProductionRole);
                Assert.Equal(ProductionRole.Unspecified, reference.EffectiveProductionRole);
                UnitPoint[] textPoints = [.. label.TextParam.lstShapePolyLines.SelectMany(outline => outline.ShapeParam.Points)];
                List<IDrawObject>? geometry = PartTransferGeometry.ExpandMarkingText(drawing.ExpandInsertsForTransfer(), out int annotations);
                Assert.Equal(2, annotations);
                Assert.Equal(textPoints, label.TextParam.lstShapePolyLines.SelectMany(outline => outline.ShapeParam.Points));
                List<IDrawObject> vectorGeometry = ShapeHelper.ConvertShapesToLineCurveCirclEllipseOnly(geometry!, convertFullEllipses: false);
                PartTransferGeometry? validation = PartTransferGeometry.Check(vectorGeometry);
                CAMShapeTool part = new(vectorGeometry);
                Assert.NotNull(validation);
                Assert.True(validation.Matches([part], 0.1));
                Assert.Equal(200, part.BoundingBox.Width, 5);
                Assert.Equal(100, part.BoundingBox.Height, 5);
                Assert.Empty(part.CAMShapeParam.ClosedShapeInnerObjects);
                Assert.Equal("I\nI", multiline.MTextParam.Text);
                Assert.Equal(5, part.CAMShapeParam.MarkingShapes.Count);
                Assert.Equal(2, part.CAMShapeParam.MarkingShapes.Select(shape => shape.MarkingGroupId).Distinct().Count());
                return (RectangleHelper.GetBoundingRectangle(label.TextParam.lstShapePolyLines),
                    RectangleHelper.GetBoundingRectangle(multiline.MTextParam.lstShapePolyLines));
            }

            static void AssertSameMarking((RectangleF Text, RectangleF Multiline) expected, (RectangleF Text, RectangleF Multiline) actual)
            {
                AssertSameBounds(expected.Text, actual.Text);
                AssertSameBounds(expected.Multiline, actual.Multiline);
            }

            static void AssertSameBounds(RectangleF expected, RectangleF actual)
            {
                Assert.Equal(expected.X, actual.X, 4);
                Assert.Equal(expected.Y, actual.Y, 4);
                Assert.Equal(expected.Width, actual.Width, 4);
                Assert.Equal(expected.Height, actual.Height, 4);
            }
        }

        [Fact]
        public async Task AppliesCadProductionRolesToTheSelectionOrItsDxfLayerAndUndoesEachChange()
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            CancellationToken token = TestContext.Current.CancellationToken;
            _ = await session.Dispatch(() =>
            {
                CadCanvas canvas = new();
                canvas.Initialize();
                canvas.DirectXCanvas = new CadCanvasControl { CurrentCanvas = canvas };
                IModel model = canvas.DataModel;
                LineTool selected = LineOn("Contour", 0);
                LineTool sameLayer = LineOn("contour", 10);
                LineTool hidden = LineOn("Contour", 20);
                hidden.AssignProductionRole(ProductionRole.Excluded);
                LineTool other = LineOn("Reference", 30);
                model.AddObjects(model.ActiveLayer, [selected, sameLayer, hidden, other]);
                model.UndoRedoBuffer.Clear();

                Assert.True(CadProductionRoles.Assign(model, [selected], ProductionRole.Marking, byLayer: true));
                Assert.Equal(CommonEnums.EOperationMode.Marking, selected.OperationMode.Mode);
                Assert.Equal(CommonEnums.EOperationMode.Marking, sameLayer.OperationMode.Mode);
                Assert.Equal(ProductionRole.Excluded, hidden.ProductionRole);
                Assert.Equal(ProductionRole.Unspecified, other.ProductionRole);

                Assert.True(CadProductionRoles.Assign(model, [sameLayer], ProductionRole.Auxiliary, byLayer: false));
                Assert.False(sameLayer.IsProductionGeometry);
                Assert.Equal(ProductionRole.Marking, selected.ProductionRole);
                Assert.True(model.DoUndo(canvas));
                Assert.Equal(ProductionRole.Marking, sameLayer.ProductionRole);
                Assert.True(model.DoUndo(canvas));
                Assert.Equal(ProductionRole.Unspecified, selected.ProductionRole);
                Assert.Equal(CommonEnums.EOperationMode.Cutting, sameLayer.OperationMode.Mode);
                Assert.False(model.CanUndo());
                Assert.True(model.DoRedo(canvas));
                Assert.Equal(ProductionRole.Marking, sameLayer.ProductionRole);
                Assert.True(model.DoRedo(canvas));
                Assert.Equal(ProductionRole.Auxiliary, sameLayer.ProductionRole);
                Assert.True(CadProductionRoles.Assign(model, [selected], ProductionRole.Cut, byLayer: true));
                Assert.Equal(ProductionRole.Cut, sameLayer.ProductionRole);
                Assert.Equal(ProductionRole.Excluded, hidden.ProductionRole);
                return true;
            }, token).ConfigureAwait(true);

            static LineTool LineOn(string layer, double y)
            {
                LineTool line = LineTool.GetLine(new LineParameter(new UnitPoint(0, y), new UnitPoint(100, y)));
                line.DxfLayerName = layer;
                return line;
            }
        }

        [Fact]
        public void KeepsInvisibleAndLayoutGeometryOutOfCamWithoutRemovingItFromTheDrawing()
        {
            DirectoryInfo directory = Directory.CreateTempSubdirectory("steelsfab-dxf-visibility-");
            try
            {
                string path = Path.Combine(directory.FullName, "visibility.dxf");
                File.WriteAllText(path, "0\nSECTION\n2\nTABLES\n0\nTABLE\n2\nLAYER\n70\n3\n" +
                    "0\nLAYER\n2\nVisible\n70\n0\n62\n7\n6\nCONTINUOUS\n" +
                    "0\nLAYER\n2\nOff\n70\n0\n62\n-7\n6\nCONTINUOUS\n" +
                    "0\nLAYER\n2\nFrozen\n70\n1\n62\n7\n6\nCONTINUOUS\n0\nENDTAB\n0\nENDSEC\n" +
                    "0\nSECTION\n2\nBLOCKS\n0\nBLOCK\n2\nvisible-profile\n" + Circle("Visible", 35) +
                    "0\nENDBLK\n0\nBLOCK\n2\nfrozen-profile\n" + Circle("Frozen", 40) +
                    "0\nENDBLK\n0\nENDSEC\n0\nSECTION\n2\nENTITIES\n" +
                    Circle("Visible", 100) + Circle("Visible", 10) + Circle("off", 15, "1001\nSTEELSCAM_ROLE\n1070\n2\n") + Circle("Frozen", 20) +
                    Circle("Visible", 25, "60\n1\n") + Circle("Visible", 30, "67\n1\n410\nLayout1\n") +
                    Circle("Visible", 12, "1001\nSTEELSCAM_ROLE\n1070\n3\n") +
                    "0\nINSERT\n2\nvisible-profile\n8\nOff\n0\nINSERT\n2\nfrozen-profile\n8\nVisible\n" +
                    "0\nENDSEC\n0\nEOF\n");
                CancellationToken token = TestContext.Current.CancellationToken;
                List<IDrawObject> drawing = StaticCanvas.OpenFile(path, token);
                AssertVisibility(drawing);
                AssertPart(path);

                string native = Path.Combine(directory.FullName, "saved.CCA");
                Assert.True(new CCAImportExport().Save(drawing, native));
                AssertVisibility(StaticCanvas.OpenFile(native, token));
                using (FileStream independent = File.OpenRead(native))
                {
                    AssertVisibility(NativeDrawingFile.Read(independent, token));
                }

                AssertPart(native);

                string dxf = Path.Combine(directory.FullName, "saved.DXF");
                Assert.True(new DxfImportExport().Save(drawing, dxf));
                AssertVisibility(StaticCanvas.OpenFile(dxf, token));
                AssertPart(dxf);
                DxfDocument independentDxf = DxfDocument.Load(dxf);
                Assert.False(independentDxf.Layers["Off"].IsVisible);
                Assert.True(independentDxf.Layers["Frozen"].IsFrozen);
            }
            finally
            {
                directory.Delete(recursive: true);
            }

            static string Circle(string layer, int radius, string commonData = "")
            {
                return $"0\nCIRCLE\n8\n{layer}\n{commonData}10\n0\n20\n0\n40\n{radius}\n";
            }

            static void AssertVisibility(List<IDrawObject> drawing)
            {
                Assert.Equal(9, drawing.Count);
                Assert.Equal(6, drawing.Count(shape => !shape.IsProductionGeometry));
                CircleTool offCircle = Assert.Single(drawing.OfType<CircleTool>(), shape => shape.CircleParam.Radius == 15);
                Assert.Equal("Off", offCircle.DxfLayerName, ignoreCase: true);
                Assert.Equal(ProductionRole.Marking, offCircle.EffectiveProductionRole);
                DataModel model = new();
                model.AddObjects(model.ActiveLayer, drawing);
                model.AddAllToSelectedObjectList();
                Assert.Equal([10, 12, 100],
                    model.SelectedObjects.OfType<CircleTool>().Select(circle => circle.CircleParam.Radius).Order());
                Assert.Equal(3, model.SelectedCount);
                Assert.Equal(3, drawing.SelectMany(shape => shape.VisibleDxfObjects()).Count());
                InsertTool visibleBlock = Assert.Single(drawing.OfType<InsertTool>(), shape => shape.IsProductionGeometry);
                Assert.False(Assert.Single(visibleBlock.InsertParam.InsertObjects).IsProductionGeometry);
            }

            static void AssertPart(string path)
            {
                CAMShapeTool part = StaticCanvas.GetCamShapeFromFile(path);
                Assert.NotNull(part.CAMShapeParam.RequireClosedShapeOuterLayer());
                _ = Assert.Single(part.CAMShapeParam.ClosedShapeInnerObjects);
            }
        }

        [Theory]
        [InlineData(DxfVersion.AutoCad2000, 1254, false)]
        [InlineData(DxfVersion.AutoCad2007, 65001, false)]
        [InlineData(DxfVersion.AutoCad2007, 65001, true)]
        public async Task KeepsTurkishTextWhenOpeningAndSavingDxf(DxfVersion version, int codePage, bool binary)
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            CancellationToken token = TestContext.Current.CancellationToken;
            _ = await session.Dispatch(() =>
            {
                const string annotation = "Ölçü İğış";
                DirectoryInfo directory = Directory.CreateTempSubdirectory("steelsfab-dxf-text-");
                try
                {
                    string source = Path.Combine(directory.FullName, "source.dxf");
                    string saved = Path.Combine(directory.FullName, "saved.dxf");
                    DxfDocument document = new(version);
                    document.AddEntity(new netDxf.Entities.Text(binary ? annotation : "annotation", new Vector2(10, 20), 5));
                    Assert.True(document.Save(source, isBinary: binary));
                    if (!binary)
                    {
                        string template = File.ReadAllText(source);
                        Assert.Contains("ANSI_1252", template, StringComparison.Ordinal);
                        Encoding? encoding = codePage == 65001 ? new UTF8Encoding(false) : CodePagesEncodingProvider.Instance.GetEncoding(codePage);
                        File.WriteAllText(source, template.Replace("annotation", annotation, StringComparison.Ordinal)
                            .Replace("ANSI_1252", "ANSI_1254", StringComparison.Ordinal), encoding!);
                    }

                    AssertText(source);
                    List<IDrawObject> drawing = StaticCanvas.OpenFile(source, token);
                    Assert.Equal(annotation, Assert.IsType<TextTool>(Assert.Single(drawing)).TextParam.Text);

                    Assert.True(new DxfImportExport().Save(drawing, saved));
                    Assert.True(DxfDocument.CheckDxfFileVersion(saved, out _) >= DxfVersion.AutoCad2007);
                    AssertText(saved);
                    Assert.Equal(annotation, Assert.IsType<TextTool>(Assert.Single(StaticCanvas.OpenFile(saved, token))).TextParam.Text);

                    void AssertText(string path)
                    {
                        using FileStream stream = File.OpenRead(path);
                        Assert.Equal(annotation, Assert.IsType<netDxf.Entities.Text>(Assert.Single(CadDrawing.Read(stream, token).Entities)).Value);
                    }
                }
                finally
                {
                    directory.Delete(recursive: true);
                }
                return true;
            }, token).ConfigureAwait(true);
        }

        [Theory]
        [InlineData("Steel's CAM")]
        [InlineData("SteelsFab")]
        public async Task ReadsR12TextNamedByItsCreator(string product)
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            CancellationToken token = TestContext.Current.CancellationToken;
            _ = await session.Dispatch(() =>
            {
                DirectoryInfo directory = Directory.CreateTempSubdirectory("steelsfab-dxf-text-");
                try
                {
                    string filename = Path.Combine(directory.FullName, "r12.DXF");
                    File.WriteAllText(filename, $"999\nCreated By {product} Version 10.0\n0\nSECTION\n2\nHEADER\n" +
                        "9\n$ACADVER\n1\nAC1009\n0\nENDSEC\n0\nSECTION\n2\nENTITIES\n0\nTEXT\n" +
                        "8\n0\n10\n10\n20\n20\n30\n0\n40\n5\n1\nÖlçü İğış\n0\nENDSEC\n0\nEOF\n");
                    List<IDrawObject> drawing = StaticCanvas.OpenFile(filename, token);
                    Assert.Equal("Ölçü İğış", Assert.IsType<TextTool>(Assert.Single(drawing)).TextParam.Text);
                }
                finally
                {
                    directory.Delete(recursive: true);
                }
                return true;
            }, token).ConfigureAwait(true);
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public async Task ContourCheckHighlightsErrorsWithoutEditingDrawingOrSelection(bool selectedOnly)
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            CancellationToken token = TestContext.Current.CancellationToken;
            _ = await session.Dispatch(async () =>
            {
                CadCanvas canvas = new();
                canvas.Initialize();
                CadCanvasControl control = new() { CurrentCanvas = canvas };
                canvas.DirectXCanvas = control;
                RectangleTool rectangle = RectangleTool.GetRectangle(new RectangleParameter(new UnitPoint(15, 60), 100, 50));
                LineTool edge = LineTool.GetLine(new LineParameter(rectangle.RectangleParam.Points[0], rectangle.RectangleParam.Points[1]));
                LineTool mark = LineTool.GetLine(new LineParameter(new UnitPoint(32, 32), new UnitPoint(54, 32)));
                mark.OperationMode.Mode = CommonEnums.EOperationMode.Marking;
                canvas.DataModel.AddObjects(canvas.DataModel.ActiveLayer, [rectangle, edge, mark]);
                if (selectedOnly)
                {
                    canvas.DataModel.AddObjectToSelectedList(rectangle);
                    canvas.DataModel.AddObjectToSelectedList(edge);
                    canvas.DataModel.AddObjectToSelectedList(mark);
                }
                canvas.DataModel.UndoRedoBuffer.Clear();
                canvas.DataModel.UndoRedoBuffer.Dirty = false;
                IDrawObject[] selection = [.. canvas.DataModel.SelectedObjects];
                DetectErrorCommand command = new(0.1, control.ProgressOverlay)
                {
                    CurrentCanvas = canvas,
                    ErrorDisplayTaskContext = new NestingTaskContext(),
                    PresentResult = (_, _, _) => { }
                };

                canvas.SetCommand(command);
                command.Execute();
                await command.ErrorDisplayTaskContext.NestingTask!.WaitAsync(TimeSpan.FromSeconds(10), token).ConfigureAwait(true);

                Assert.Equal<IDrawObject>([rectangle, edge, mark], canvas.DataModel.ActiveDrawingObjects);
                Assert.Equal(selection, canvas.DataModel.SelectedObjects);
                Assert.False(canvas.DataModel.UndoRedoBuffer.Dirty);
                Assert.False(canvas.DataModel.CanUndo());
                Assert.NotEmpty(canvas.DataModel.BackgroundLayer.Objects.OfType<ContourErrorTool>());
                DirectoryInfo directory = Directory.CreateTempSubdirectory("steelsfab-checked-drawing-");
                try
                {
                    string path = Path.Combine(directory.FullName, "checked.DXF");
                    canvas.DataModel.Save(path);
                    using FileStream file = File.OpenRead(path);
                    DXFLibrary.Document saved = DXFLibrary.Reader.Read(file, token);
                    Assert.Equal(3, saved.Entities.GetChildren().Count);

                    string nativePath = Path.Combine(directory.FullName, "checked.CCA");
                    canvas.DataModel.Save(nativePath);
                    List<IDrawObject> reopened = StaticCanvas.OpenFile(nativePath, token);
                    Assert.NotNull(reopened);
                    Assert.Equal(3, reopened.Count);
                    Assert.DoesNotContain(reopened, shape => shape is ContourErrorTool);
                }
                finally
                {
                    directory.Delete(recursive: true);
                }
                return true;
            }, token).ConfigureAwait(true);
        }

        [Fact]
        public async Task DxfDocumentOpenPreservesTheCurrentDrawingWhenUnitSelectionIsCancelled()
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            CancellationToken token = TestContext.Current.CancellationToken;
            _ = await session.Dispatch(() =>
            {
                DirectoryInfo directory = Directory.CreateTempSubdirectory("steelsfab-dxf-open-unit-");
                try
                {
                    string path = Path.Combine(directory.FullName, "unitless.dxf");
                    File.WriteAllText(path, "0\nSECTION\n2\nENTITIES\n0\nLINE\n8\n0\n10\n0\n20\n0\n11\n8\n21\n0\n0\nENDSEC\n0\nEOF\n");
                    CadCanvas canvas = new();
                    canvas.Initialize();
                    canvas.DirectXCanvas = new CadCanvasControl { CurrentCanvas = canvas };
                    IModel model = canvas.DataModel;
                    LineTool existing = LineTool.GetLine(new LineParameter(new UnitPoint(2, 2), new UnitPoint(3, 3)));
                    model.AddObject(model.ActiveLayer, existing);
                    canvas.FileName = "current.cca";
                    canvas.IsDirty = true;

                    int choices = 0;
                    canvas.ReadDXF(path, (bounds, target) =>
                    {
                        choices++;
                        Assert.Equal(8, bounds.Width, 6);
                        Assert.Equal(DrawingUnits.Millimeters, target);
                        return null;
                    });
                    Assert.Equal("current.cca", canvas.FileName);
                    Assert.True(canvas.IsDirty);
                    Assert.Same(existing, Assert.Single(model.ActiveDrawingObjects));

                    canvas.ReadDXF(path, (_, _) =>
                    {
                        choices++;
                        return DrawingUnits.Inches;
                    });
                    Assert.Equal(2, choices);
                    Assert.Equal(path, canvas.FileName);
                    Assert.False(canvas.IsDirty);
                    Assert.False(model.CanUndo());
                    LineTool opened = Assert.IsType<LineTool>(Assert.Single(model.ActiveDrawingObjects));
                    Assert.Equal(203.2, opened.LineParam.EndPoint.XWhole - opened.LineParam.StartPoint.XWhole, 8);
                }
                finally
                {
                    directory.Delete(recursive: true);
                }
                return true;
            }, token).ConfigureAwait(true);
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public async Task BackgroundDxfOpenKeepsTheCurrentDrawingWhenCancelledOrSuperseded(bool changeDrawing)
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            CancellationToken token = TestContext.Current.CancellationToken;
            _ = await session.Dispatch(async () =>
            {
                DirectoryInfo directory = Directory.CreateTempSubdirectory("steelsfab-dxf-background-");
                try
                {
                    string path = Path.Combine(directory.FullName, "unitless.dxf");
                    await File.WriteAllTextAsync(path, "0\nSECTION\n2\nENTITIES\n0\nLINE\n8\n0\n10\n0\n20\n0\n11\n8\n21\n0\n0\nENDSEC\n0\nEOF\n", TestContext.Current.CancellationToken).ConfigureAwait(true);
                    CadCanvas canvas = new();
                    canvas.Initialize();
                    canvas.DirectXCanvas = new CadCanvasControl { CurrentCanvas = canvas };
                    IModel model = canvas.DataModel;
                    LineTool existing = LineTool.GetLine(new LineParameter(new UnitPoint(2, 2), new UnitPoint(3, 3)));
                    model.AddObject(model.ActiveLayer, existing);
                    canvas.FileName = "current.cca";
                    canvas.IsDirty = true;

                    bool opened = await canvas.ReadDXFAsync(path, (_, target) =>
                    {
                        Assert.True(Dispatcher.UIThread.CheckAccess());
                        if (changeDrawing)
                        {
                            model.MoveObjects(new UnitPoint(1, 0), [existing]);
                        }
                        else
                        {
                            canvas.DirectXCanvas.ProgressOverlay.Cancel();
                        }

                        return target;
                    }).ConfigureAwait(true);

                    Assert.False(opened);
                    Assert.Equal("current.cca", canvas.FileName);
                    Assert.True(canvas.IsDirty);
                    Assert.Same(existing, Assert.Single(model.ActiveDrawingObjects));
                    Assert.Equal(changeDrawing ? 3 : 2, existing.LineParam.StartPoint.XWhole);
                    Assert.False(canvas.DirectXCanvas.ProgressOverlay.IsBusy);
                    Assert.False(canvas.CancellationToken.CanBeCanceled);

                    Assert.True(await canvas.ReadDXFAsync(path, (_, target) => target).ConfigureAwait(true));
                    Assert.Equal(path, canvas.FileName);
                    Assert.False(canvas.IsDirty);
                    Assert.False(model.CanUndo());
                }
                finally
                {
                    directory.Delete(recursive: true);
                }
                return true;
            }, token).ConfigureAwait(true);
        }

        [Fact]
        public void CcaSaveFailureKeepsThePreviousDrawing()
        {
            DirectoryInfo directory = Directory.CreateTempSubdirectory("steelsfab-cca-save-failure-");
            try
            {
                string path = Path.Combine(directory.FullName, "drawing.CCA");
                File.Copy(NativeDrawingTests.Fixture, path);
                byte[] original = File.ReadAllBytes(path);
                LineTool line = LineTool.GetLine(new LineParameter(new UnitPoint(1, 2), new UnitPoint(3, 4)));

                Assert.False(new CCAImportExport().Save([line, new UnsupportedLine()], path));
                Assert.Equal(original, File.ReadAllBytes(path));
                Assert.Equal(path, Assert.Single(Directory.GetFiles(directory.FullName)));
            }
            finally
            {
                directory.Delete(recursive: true);
            }
        }

        private sealed class UnsupportedLine : LineTool;

        [Theory]
        [InlineData("workspace.CCA")]
        [InlineData("layered.CCA")]
        public async Task LegacyCcaPreservesWorldCoordinatesThroughDesktopOpenEditAndSave(string fixtureName)
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            CancellationToken token = TestContext.Current.CancellationToken;
            _ = await session.Dispatch(() =>
            {
                string fixture = Path.Combine(AppContext.BaseDirectory, "Fixtures", "Cad", fixtureName);
                DirectoryInfo temporary = Directory.CreateTempSubdirectory("steelsfab-cca-desktop-");
                try
                {
                    using FileStream source = File.OpenRead(fixture);
                    CadDrawing original = CadDrawing.ReadFile(source, fixture, token);
                    DxfLine expectedLine = Assert.Single(original.Entities.OfType<DxfLine>());
                    string path = Path.Combine(temporary.FullName, "edited.CCA");
                    File.Copy(fixture, path);

                    CadCanvas canvas = new();
                    canvas.Initialize();
                    canvas.DirectXCanvas = new CadCanvasControl { CurrentCanvas = canvas };
                    canvas.ReadCCA(path);
                    Assert.Equal(path, canvas.FileName);
                    Assert.False(canvas.IsDirty);
                    Assert.False(canvas.DataModel.CanUndo());
                    LineTool line = Assert.Single(canvas.DataModel.ActiveDrawingObjects.OfType<LineTool>());
                    Assert.Equal(expectedLine.StartPoint.X, line.LineParam.StartPoint.XWhole, 8);
                    Assert.Equal(expectedLine.StartPoint.Y, line.LineParam.StartPoint.YWhole, 8);
                    Assert.Equal(expectedLine.EndPoint.X, line.LineParam.EndPoint.XWhole, 8);
                    Assert.Equal(expectedLine.EndPoint.Y, line.LineParam.EndPoint.YWhole, 8);
                    if (fixtureName == "layered.CCA")
                    {
                        Assert.Equal("fixture-mark", line.MarkingGroupId);
                        Assert.Equal(CommonEnums.EOperationMode.Marking, line.OperationMode.Mode);
                    }

                    string originalId = line.Id;
                    UnitPoint offset = new(10, -5);
                    canvas.DataModel.MoveObjects(offset, [line]);
                    Assert.True(canvas.DataModel.DoUndo(canvas));
                    Assert.Equal(expectedLine.StartPoint.Y, line.LineParam.StartPoint.YWhole, 8);
                    Assert.True(canvas.DataModel.DoRedo(canvas));
                    Assert.True(canvas.Save());

                    using (FileStream saved = File.OpenRead(path))
                    {
                        CadDrawing independentlyRead = CadDrawing.ReadFile(saved, path, token);
                        Assert.Equal(original.Entities.Count(), independentlyRead.Entities.Count());
                        DxfLine edited = Assert.Single(independentlyRead.Entities.OfType<DxfLine>());
                        Assert.Equal(expectedLine.StartPoint.X + offset.XWhole, edited.StartPoint.X, 8);
                        Assert.Equal(expectedLine.StartPoint.Y + offset.YWhole, edited.StartPoint.Y, 8);
                        Assert.Equal(expectedLine.EndPoint.X + offset.XWhole, edited.EndPoint.X, 8);
                        Assert.Equal(expectedLine.EndPoint.Y + offset.YWhole, edited.EndPoint.Y, 8);
                        Assert.Equal(expectedLine.Color.Index, edited.Color.Index);
                        Assert.Equal(DxfExportCompatibility.GetDxfComment(expectedLine), DxfExportCompatibility.GetDxfComment(edited));
                    }
                    canvas.ReadCCA(path);
                    LineTool reopened = Assert.Single(canvas.DataModel.ActiveDrawingObjects.OfType<LineTool>());
                    Assert.Equal(originalId, reopened.Id);
                    Assert.Equal(expectedLine.StartPoint.X + offset.XWhole, reopened.LineParam.StartPoint.XWhole, 8);
                    Assert.Equal(expectedLine.StartPoint.Y + offset.YWhole, reopened.LineParam.StartPoint.YWhole, 8);
                    Assert.Equal(line.OperationMode.Mode, reopened.OperationMode.Mode);
                    Assert.Equal(line.MarkingGroupId, reopened.MarkingGroupId);
                }
                finally
                {
                    temporary.Delete(recursive: true);
                }
                return true;
            }, token).ConfigureAwait(true);
        }

        [Fact]
        public async Task LegacyNestAppliesItsStoredContourOffsetBeforeDrawingAndRotating()
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            CancellationToken token = TestContext.Current.CancellationToken;
            _ = await session.Dispatch(() =>
            {
                string fixture = Path.Combine(AppContext.BaseDirectory, "Fixtures", "Cad", "contours.NEST");
                Assert.True(SheetHelper.LoadSheet(fixture, out SheetInfo? sheet));
                CamCanvas canvas = new();
                canvas.Initialize();
                canvas.DirectXCanvas = new CamCanvasControl { CurrentCanvas = canvas };
                SheetHelper.LoadCanvasFromSheetInfo(sheet, canvas);
                IPartInfo partInfo = Assert.Single(sheet.PartsColletion!);
                canvas.PartsCollection.Add(partInfo);
                PartPanelHelper.RestoreNestedQuantities(canvas);
                Assert.Equal((2, 4), (partInfo.NestedParts, partInfo.RemainingParts));
                CAMShapeTool part = Assert.IsType<CAMShapeTool>(Assert.Single(canvas.DataModel.ActiveDrawingObjects));
                AssertOutline(part, (60, 40), (100, 40), (100, 65), (60, 65));
                part.RotateShape(90, new UnitPoint(80, 52.5));
                AssertOutline(part, (92.5, 32.5), (92.5, 72.5), (67.5, 72.5), (67.5, 32.5));

                DirectoryInfo directory = Directory.CreateTempSubdirectory("steelsfab-legacy-contour-edit-");
                try
                {
                    string copy = Path.Combine(directory.FullName, "rotated.NEST");
                    Assert.True(SheetHelper.SaveNestedSheet(canvas, copy));
                    Assert.Equal((2, 4), (partInfo.NestedParts, partInfo.RemainingParts));
                    Assert.True(SheetHelper.LoadSheet(copy, out SheetInfo? reloaded));
                    CAMShapeTool saved = Assert.Single(reloaded.GetAllCamShapes()!);
                    AssertOutline(saved, (92.5, 32.5), (92.5, 72.5), (67.5, 72.5), (67.5, 32.5));
                    SheetHelper.LoadCanvasFromSheetInfo(reloaded, canvas);
                    IPartInfo reopenedPartInfo = Assert.Single(reloaded.PartsColletion!);
                    Assert.Equal(1, reopenedPartInfo.NestedParts);
                    canvas.PartsCollection.Clear();
                    canvas.PartsCollection.Add(reopenedPartInfo);
                    PartPanelHelper.RestoreNestedQuantities(canvas);
                    Assert.Equal((2, 4), (reopenedPartInfo.NestedParts, reopenedPartInfo.RemainingParts));
                    Assert.Same(saved, reopenedPartInfo.Part);
                }
                finally
                {
                    directory.Delete(recursive: true);
                }
                return true;
            }, token).ConfigureAwait(true);

            static void AssertOutline(CAMShapeTool part, params (double X, double Y)[] expectedVertices)
            {
                CanvasContour[] contours = [.. CanvasContour.DescribeCamContours(part)];
                Assert.Equal(2, contours.Length);
                Point[] vertices = [.. contours[0].Segments.Select(segment => segment.End), contours[0].Start];
                foreach ((double x, double y) in expectedVertices)
                {
                    Assert.Contains(vertices, vertex => Math.Abs(vertex.X - x) < 1e-5 && Math.Abs(vertex.Y + y) < 1e-5);
                }

                Assert.Equal(new Point(80, -52.5), contours[1].Start);
                Assert.Equal(new Size(4, 4), contours[1].EllipseRadii);
            }
        }

        [Fact]
        public async Task RedoingAddedPartsWorksWhileAGroupIsInThePartList()
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(() =>
            {
                CamCanvas canvas = new();
                canvas.Initialize();
                canvas.DirectXCanvas = new CamCanvasControl { CurrentCanvas = canvas };
                CAMShapeTool shape = new([CircleTool.GetCircle(new CircleParameter(new UnitPoint(10, 10), 5))]);
                SinglePartInfo part = new() { Part = shape, TotalParts = 1 };
                GroupedPartInfo group = new() { Title = "Group" };
                canvas.PartsCollection.Add(part);
                canvas.PartsCollection.Add(group);
                UndoRedoAddParts command = new([part]);

                Assert.True(command.DoUndo(canvas));
                Assert.Same(group, Assert.Single(canvas.PartsCollection));
                Assert.True(command.DoRedo(canvas));
                Assert.Equal([group, part], canvas.PartsCollection);
                Assert.False(command.DoRedo(canvas));
                return true;
            }, TestContext.Current.CancellationToken).ConfigureAwait(true);
        }

        [Fact]
        public void SavesAndReopensAnInchDrawingPlacedTwiceWithRotationAndPartHistory()
        {
            CancellationToken token = TestContext.Current.CancellationToken;
            string file = Path.Combine(AppContext.BaseDirectory, "Fixtures", "Cad", "inch-placement.dxf");
            List<IDrawObject> drawing = new DxfImportExport(CommonEnums.EMeasurementUnit.MM)
            { CancellationToken = token }.Open(file, reportInvalidFormat: false);
            List<IDrawObject> contours = ShapeHelper.ConvertShapesToLineCurveCirclEllipseOnly(drawing.ExpandInsertsForTransfer());
            PartTransferGeometry? validation = PartTransferGeometry.Check(contours);
            Assert.NotNull(validation);
            CAMShapeTool nominal = new(contours.CloneWithSameId());
            Assert.True(validation.Matches([nominal], 0.1));

            CAMShapeTool first = (CAMShapeTool)nominal.Clone();
            Place(first, new UnitPoint(20, 30));
            CAMShapeTool turned = (CAMShapeTool)nominal.Clone();
            turned.RotateShape(90, new UnitPoint(0, 0));
            Place(turned, new UnitPoint(410, 40));
            DrawingLayer activeLayer = new(CommonEnums.CanvasLayers.ActiveLayer, true);
            activeLayer.AddObject([first, turned]);
            SinglePartInfo part = new() { Part = nominal, TotalParts = 2, NestedParts = 2 };
            UndoRedoBuffer history = new();
            history.AddCommand(new UndoRedoAddParts([part]));
            SheetInfo sheet = new()
            {
                SheetSize = new System.Drawing.SizeF(600, 400),
                ActiveLayer = activeLayer,
                InformerLayer = new DrawingLayer(CommonEnums.CanvasLayers.InformerLayer, false),
                PartsColletion = [part],
                UndoRedoBuffer = history
            };

            DirectoryInfo directory = Directory.CreateTempSubdirectory("steelsfab-inch-placement-");
            try
            {
                sheet.FileName = Path.Combine(directory.FullName, "two-placements.NEST");
                Assert.True(SheetHelper.SaveSheet(sheet));
                Assert.True(SheetHelper.LoadSheet(sheet.FileName, out SheetInfo? desktopReopened));
                AssertSheet(desktopReopened);
                using FileStream stream = File.OpenRead(sheet.FileName);
                AssertSheet(NativeDrawingFile.ReadSheet(stream, token));
                stream.Close();

                byte[] saved = File.ReadAllBytes(sheet.FileName);
                history.AddCommand(new UnsupportedSheetUndo());
                Assert.False(SheetHelper.SaveSheet(sheet));
                Assert.Equal(saved, File.ReadAllBytes(sheet.FileName));
                _ = Assert.Single(Directory.EnumerateFiles(directory.FullName));
            }
            finally
            {
                directory.Delete(recursive: true);
            }

            static void Place(CAMShapeTool shape, UnitPoint position)
            {
                shape.CAMShapeParam.RequireClosedShapeOuterLayer().Move(position);
                CanvasCommandHelper.MoveExceptOuter(shape, position);
                shape.UpdateMeasurementsAndLocation();
            }

            static void AssertSheet(SheetInfo reopened)
            {
                SinglePartInfo part = Assert.IsType<SinglePartInfo>(Assert.Single(reopened.PartsColletion!));
                Assert.Equal((2, 2, 0), (part.TotalParts, part.NestedParts, part.RemainingParts));
                Assert.True(reopened.UndoRedoBuffer!.CanUndo);
                _ = Assert.IsType<UndoRedoAddParts>(reopened.UndoRedoBuffer.GetLastUndoCommand());
                CAMShapeTool[] placed = [.. reopened.GetAllCamShapes()!.OrderBy(shape => shape.RotationAngle)];
                Assert.Equal(2, placed.Length);
                Assert.Equal(0, placed[0].RotationAngle, 6);
                Assert.Equal(90, placed[1].RotationAngle, 6);
                AssertGeometry(placed[0], 200, 100, (x, y) => new UnitPoint(20 + x, 30 + y));
                AssertGeometry(placed[1], 100, 200, (x, y) => new UnitPoint(410 - y, 40 + x));
            }

            static void AssertGeometry(CAMShapeTool shape, double width, double height, Func<double, double, UnitPoint> transform)
            {
                Assert.Equal(width, shape.BoundingBox.Width, 5);
                Assert.Equal(height, shape.BoundingBox.Height, 5);
                CircleTool[] holes = [.. shape.CAMShapeParam.ClosedShapeInnerObjects.Select(hole => Assert.IsType<CircleTool>(Assert.Single(hole.CloseShapeParam.DrawingObjects)))];
                Assert.Equal(4, holes.Length);
                foreach ((int x, int y) in new[] { (30, 22), (185, 15), (15, 85), (185, 85) })
                {
                    UnitPoint center = transform(x, y);
                    CircleTool hole = Assert.Single(holes, hole => Near(center, hole.CircleParam.CenterPoint));
                    Assert.Equal(5, hole.CircleParam.Radius, 6);
                }
                CloseShapeTool mark = Assert.Single(shape.CAMShapeParam.MarkingShapes);
                LineTool line = Assert.IsType<LineTool>(Assert.Single(mark.CloseShapeParam.DrawingObjects));
                Assert.True(Near(transform(55, 35), line.LineParam.StartPoint));
                Assert.True(Near(transform(148, 55), line.LineParam.EndPoint));
            }

            static bool Near(UnitPoint expected, UnitPoint actual)
            {
                return PointHelper.Distance(expected, actual, true) < 1e-6;
            }
        }

        private sealed class UnsupportedSheetUndo : IUndoRedoBase
        {
            public bool DoUndo(ICanvas canvas)
            {
                return false;
            }

            public bool DoRedo(ICanvas canvas)
            {
                return false;
            }
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public async Task MirrorsNestedRationalSplineUsingTheClickedAxisThroughDxfAndCam(bool previewDifferentAxis)
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            CancellationToken token = TestContext.Current.CancellationToken;
            _ = await session.Dispatch(() =>
            {
                DirectoryInfo directory = Directory.CreateTempSubdirectory("steelsfab-dxf-mirror-");
                try
                {
                    string source = Path.Combine(directory.FullName, "nested-spline.dxf");
                    netDxf.Entities.Spline curve = new([new(100, 0, 0), new(100, 100, 0), new(0, 100, 0)],
                        [1, Math.Sqrt(0.5), 1], [0, 0, 0, 1, 1, 1], 2, false)
                    { Color = AciColor.Red };
                    Block inner = new("Curve", [curve]);
                    Block carrier = new("Carrier", [new netDxf.Entities.Insert(inner, new Vector2(5, 10))]);
                    DxfDocument document = new(DxfVersion.AutoCad2000);
                    document.DrawingVariables.InsUnits = DrawingUnits.Millimeters;
                    document.AddEntity(new netDxf.Entities.Insert(carrier, new Vector2(40, 30)));
                    document.AddEntity(new DxfPolyline([new Vector2(0, 0), new(300, 0), new(300, 220), new(0, 220)], true));
                    Assert.True(document.Save(source));
                    List<IDrawObject> drawing = StaticCanvas.OpenFile(source, token);
                    AssertQuarterCircle(drawing, centerX: 45, direction: 1);

                    CadCanvas canvas = new();
                    canvas.Initialize();
                    canvas.DirectXCanvas = new CadCanvasControl { CurrentCanvas = canvas };
                    IModel model = canvas.DataModel;
                    model.AddObjects(model.ActiveLayer, drawing);
                    model.UndoRedoBuffer.Clear();
                    model.UndoRedoBuffer.Dirty = false;
                    foreach (IDrawObject shape in drawing)
                    {
                        model.AddObjectToSelectedList(shape);
                    }

                    int confirmations = 0;
                    canvas.PresentCommandDialog = (_, _, _, _) =>
                    {
                        confirmations++;
                        return Task.FromResult(CommonEnums.MessageBoxResult.No);
                    };
                    MirrorCadCommand command = new(CommonEnums.EFlipType.YFlip);
                    UnitPoint start = new(150, 0);
                    canvas.SetCommand(command);
                    command.Execute();
                    command.Execute(start, CommandEnums.CommandSenderType.MouseDown);
                    if (previewDifferentAxis)
                    {
                        command.Execute(new UnitPoint(160, 0), CommandEnums.CommandSenderType.MouseMove);
                        command.Execute(new UnitPoint(170, 0), CommandEnums.CommandSenderType.MouseMove);
                    }
                    else
                    {
                        command.Execute(start, CommandEnums.CommandSenderType.MouseDown);
                        Assert.Equal(0, confirmations);
                        Assert.False(model.CanUndo());
                    }
                    command.Execute(new UnitPoint(150, 220), CommandEnums.CommandSenderType.MouseDown);
                    Assert.Equal(1, confirmations);
                    Assert.Empty(model.TemporaryLayer.Objects);
                    AssertQuarterCircle(model.ActiveDrawingObjects, centerX: 255, direction: -1);
                    Assert.True(model.DoUndo(canvas));
                    AssertQuarterCircle(model.ActiveDrawingObjects, centerX: 45, direction: 1);
                    Assert.True(model.DoRedo(canvas));

                    string saved = Path.Combine(directory.FullName, "mirrored.dxf");
                    model.Save(saved);
                    Assert.True(DxfDocument.CheckDxfFileVersion(saved, out _) >= DxfVersion.AutoCad2000);
                    using (FileStream stream = File.OpenRead(saved))
                    {
                        netDxf.Entities.Insert savedCarrier = Assert.Single(CadDrawing.Read(stream, token).Entities.OfType<netDxf.Entities.Insert>());
                        netDxf.Entities.Insert savedInner = Assert.IsType<netDxf.Entities.Insert>(Assert.Single(savedCarrier.Explode()));
                        netDxf.Entities.Spline savedCurve = Assert.IsType<netDxf.Entities.Spline>(Assert.Single(savedInner.Explode()));
                        Assert.Equal(Math.Sqrt(0.5), savedCurve.Weights[1], precision: 14);
                        Assert.Equal(2, savedCurve.Degree);
                        Assert.Equal(new double[] { 0, 0, 0, 1, 1, 1 }, savedCurve.Knots);
                        Assert.Collection(savedCurve.ControlPoints,
                            point => AssertControlPoint(point, 155, 40),
                            point => AssertControlPoint(point, 155, 140),
                            point => AssertControlPoint(point, 255, 140));
                    }

                    List<IDrawObject> reopened = StaticCanvas.OpenFile(saved, token);
                    AssertQuarterCircle(reopened, centerX: 255, direction: -1);
                    string savedCca = Path.Combine(directory.FullName, "mirrored.cca");
                    model.Save(savedCca);
                    List<IDrawObject> reopenedCca = StaticCanvas.OpenFile(savedCca, token);
                    AssertQuarterCircle(reopenedCca, centerX: 255, direction: -1);
                    SplineTool nativeSpline = Assert.Single(reopenedCca.ExpandInsertsForTransfer().OfType<SplineTool>());
                    Assert.Equal(Math.Sqrt(0.5), nativeSpline.SplineParam.NurbsWeights[1], precision: 14);
                    List<IDrawObject> segments = ShapeHelper.ConvertShapesToLineCurveCirclEllipseOnly(reopened.ExpandInsertsForTransfer());
                    PartTransferGeometry? validation = PartTransferGeometry.Check(segments);
                    Assert.NotNull(validation);
                    CAMShapeTool part = new(segments.CloneWithSameId());
                    Assert.True(validation.Matches([part], 0.1));
                    Assert.Equal(300, part.BoundingBox.Width, 5);
                    Assert.Equal(220, part.BoundingBox.Height, 5);
                    CloseShapeTool marking = Assert.Single(part.CAMShapeParam.MarkingShapes);
                    Assert.All(marking.CloseShapeParam.DrawingObjects, segment =>
                    {
                        LineTool line = Assert.IsType<LineTool>(segment);
                        UnitPoint midpoint = (line.LineParam.StartPoint + line.LineParam.EndPoint) / 2;
                        Assert.InRange(PointHelper.Distance(midpoint, new UnitPoint(255, 40), true), 99.95, 100.00001);
                    });
                }
                finally
                {
                    directory.Delete(recursive: true);
                }
                return true;
            }, token).ConfigureAwait(true);

            static void AssertControlPoint(Vector3 point, double x, double y)
            {
                Assert.Equal(x, point.X, 8);
                Assert.Equal(y, point.Y, 8);
                Assert.Equal(0, point.Z, 8);
            }

            static void AssertQuarterCircle(IEnumerable<IDrawObject> drawing, double centerX, int direction)
            {
                InsertTool carrier = Assert.Single(drawing.OfType<InsertTool>());
                InsertTool inner = Assert.IsType<InsertTool>(Assert.Single(carrier.InsertParam.InsertObjects));
                SplineTool spline = Assert.IsType<SplineTool>(Assert.Single(inner.InsertParam.InsertObjects));
                UnitPoint[] points = spline.GetPolylinePoints(isAllPoints: true);
                Assert.Equal(centerX + (direction * 100), points[0].XWhole, 5);
                Assert.Equal(40, points[0].YWhole, 5);
                Assert.Equal(centerX, points[^1].XWhole, 5);
                Assert.Equal(140, points[^1].YWhole, 5);
                Assert.All(points, point =>
                    Assert.InRange(PointHelper.Distance(point, new UnitPoint(centerX, 40), true), 99.99999, 100.00001));
            }
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public async Task ReportsAndRepairsSmallDxfGapsBesideReversedDuplicateEdges(bool duplicateOnOpenEdge)
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            CancellationToken token = TestContext.Current.CancellationToken;
            _ = await session.Dispatch(async () =>
            {
                DirectoryInfo directory = Directory.CreateTempSubdirectory("steelsfab-dxf-check-repair-");
                try
                {
                    string source = Path.Combine(directory.FullName, "unitless.dxf");
                    DxfDocument document = new(DxfVersion.AutoCad2007);
                    document.DrawingVariables.InsUnits = DrawingUnits.Unitless;
                    Layer cut = new("Contour") { Color = AciColor.FromCadIndex(93) };
                    Layer marking = new("Label") { Color = AciColor.Red };
                    document.AddEntity(Line(cut, 0.08, 0, 200, 0));
                    document.AddEntity(Line(cut, 200, 0, 200, 100));
                    document.AddEntity(Line(cut, 200, 100, 0, 100));
                    document.AddEntity(Line(cut, 0, 100, 0, 0));
                    document.AddEntity(duplicateOnOpenEdge ? Line(cut, 200, 0, 0.08, 0) : Line(cut, 200, 100, 200, 0));
                    document.AddEntity(Line(marking, 30, 30, 60, 30));
                    Assert.True(document.Save(source));

                    DxfImportExport importer = new(CommonEnums.EMeasurementUnit.MM) { CancellationToken = token };
                    int prompts = 0;
                    List<IDrawObject> drawing = importer.Open(source, reportInvalidFormat: true, (bounds, target) =>
                    {
                        prompts++;
                        Assert.Equal(DrawingUnits.Millimeters, target);
                        Assert.Equal(200 / 25.4, bounds.Width, 5);
                        return DrawingUnits.Inches;
                    });
                    Assert.Equal(1, prompts);
                    IDrawObject mark = Assert.Single(drawing, shape => shape.OperationMode.Mode == CommonEnums.EOperationMode.Marking);
                    CadCanvas canvas = new();
                    canvas.Initialize();
                    canvas.DirectXCanvas = new CadCanvasControl { CurrentCanvas = canvas };
                    IModel model = canvas.DataModel;
                    model.AddObjects(model.ActiveLayer, drawing);
                    model.UndoRedoBuffer.Clear();
                    model.UndoRedoBuffer.Dirty = false;

                    await Inspect().ConfigureAwait(true);
                    OverlapErrorTool duplicate = Assert.Single(model.BackgroundLayer.Objects.OfType<OverlapErrorTool>());
                    Assert.True(duplicate.OverlapErrorParameter.IsFullOverlap);
                    Assert.True(duplicate.HasCoincidentEdges);
                    Assert.NotNull(duplicate.InspectedSources);
                    Assert.Equal(2, duplicate.InspectedSources.Count);
                    ConnectionErrorTool[] endpoints = [.. model.BackgroundLayer.Objects.OfType<ConnectionErrorTool>().OrderBy(marker => marker.ConnectionErrorParameter.TargetPoint.XWhole)];
                    Assert.Equal(2, endpoints.Length);
                    Assert.Equal(0, endpoints[0].ConnectionErrorParameter.TargetPoint.XWhole, 8);
                    Assert.Equal(0.08, endpoints[1].ConnectionErrorParameter.TargetPoint.XWhole, 8);
                    Assert.All(endpoints, marker => Assert.Equal(0.08, marker.ConnectionErrorParameter.GapDistance!.Value, 8));
                    Assert.Null(PartTransferGeometry.Check(drawing.ExpandInsertsForTransfer()));
                    Assert.All(model.BackgroundLayer.Objects.OfType<ContourErrorTool>(), marker =>
                    {
                        Assert.NotNull(marker.InspectedSources);
                        Assert.DoesNotContain(mark, marker.InspectedSources);
                    });
                    Assert.Equal(drawing, model.ActiveDrawingObjects);
                    Assert.False(model.CanUndo());

                    foreach (IDrawObject shape in drawing)
                    {
                        model.AddObjectToSelectedList(shape);
                    }

                    await Repair(approve: false).ConfigureAwait(true);
                    Assert.Equal(drawing, model.ActiveDrawingObjects);
                    Assert.Equal(drawing, model.SelectedObjects);
                    Assert.False(model.CanUndo());

                    await Repair(approve: true).ConfigureAwait(true);
                    Assert.Equal(5, model.ActiveDrawingObjects.Count);
                    Assert.Contains(mark, model.ActiveDrawingObjects);
                    await Inspect().ConfigureAwait(true);
                    Assert.Empty(model.BackgroundLayer.Objects.OfType<ContourErrorTool>());
                    Assert.True(model.DoUndo(canvas));
                    Assert.True(new HashSet<IDrawObject>(drawing).SetEquals(model.ActiveDrawingObjects));
                    Assert.False(model.CanUndo());
                    Assert.True(model.DoRedo(canvas));
                    foreach (string extension in LowerCaseExtensions)
                    {
                        string output = Path.Combine(directory.FullName, "repaired." + extension);
                        model.Save(output);
                        List<IDrawObject> reopened = StaticCanvas.OpenFile(output, token);
                        List<IDrawObject> geometry = reopened.ExpandInsertsForTransfer();
                        PartTransferGeometry? validation = PartTransferGeometry.Check(geometry);
                        CAMShapeTool part = new(geometry);
                        Assert.NotNull(validation);
                        Assert.True(validation.Matches([part], 0.1));
                        Assert.Equal(200, part.BoundingBox.Width, 5);
                        Assert.Equal(100, part.BoundingBox.Height, 5);
                        _ = Assert.Single(part.CAMShapeParam.MarkingShapes);
                    }

                    async Task Inspect()
                    {
                        DetectErrorCommand check = new(0.1, canvas.DirectXCanvas.ProgressOverlay)
                        {
                            CurrentCanvas = canvas,
                            ErrorDisplayTaskContext = new NestingTaskContext(),
                            PresentResult = (_, _, _) => { }
                        };
                        canvas.SetCommand(check);
                        check.Execute();
                        await check.ErrorDisplayTaskContext.NestingTask!.WaitAsync(TimeSpan.FromSeconds(10), token).ConfigureAwait(true);
                    }

                    async Task Repair(bool approve)
                    {
                        int proposals = 0;
                        FixErrorCommand repair = new(0.1, canvas.DirectXCanvas.ProgressOverlay)
                        {
                            CurrentCanvas = canvas,
                            ErrorDisplayTaskContext = new NestingTaskContext(),
                            PresentResult = (_, _, _) => { },
                            ConfirmRepair = _ =>
                            {
                                proposals++;
                                Assert.Equal(drawing, model.ActiveDrawingObjects);
                                return Task.FromResult(approve);
                            }
                        };
                        canvas.SetCommand(repair);
                        repair.Execute();
                        await repair.ErrorDisplayTaskContext.NestingTask!.WaitAsync(TimeSpan.FromSeconds(10), token).ConfigureAwait(true);
                        Assert.Equal(1, proposals);
                    }
                }
                finally
                {
                    directory.Delete(recursive: true);
                }
                return true;
            }, token).ConfigureAwait(true);

            static DxfLine Line(Layer layer, double x1, double y1, double x2, double y2)
            {
                return new(new Vector2(x1 / 25.4, y1 / 25.4), new Vector2(x2 / 25.4, y2 / 25.4)) { Layer = layer };
            }
        }

        [Theory]
        [InlineData(0.09, true, true, false, false)]
        [InlineData(0.10, true, true, false, false)]
        [InlineData(0.11, true, false, false, false)]
        [InlineData(0.09, false, true, false, false)]
        [InlineData(0, true, true, true, false)]
        [InlineData(0.09, true, true, false, true)]
        [InlineData(0.09, true, false, false, false, true)]
        public async Task ContourRepairOnlyEditsAfterConfirmationAndUndoesAsOneStep(
            double gapMm, bool approve, bool expectsProposal, bool duplicateEdge, bool collinearGap, bool ambiguousGap = false)
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            CancellationToken token = TestContext.Current.CancellationToken;
            _ = await session.Dispatch(async () =>
            {
                CadCanvas canvas = new();
                canvas.Initialize();
                CadCanvasControl control = new() { CurrentCanvas = canvas };
                canvas.DirectXCanvas = control;
                IModel model = canvas.DataModel;
                ICanvasLayer layer = model.ActiveLayer;
                static LineTool MakeLine(double x1, double y1, double x2, double y2)
                {
                    return LineTool.GetLine(new LineParameter(new UnitPoint(x1, y1), new UnitPoint(x2, y2)));
                }

                LineTool bottom = MakeLine(collinearGap ? 40 + gapMm : gapMm, 0, 200, 0);
                List<IDrawObject> contour = [bottom, MakeLine(200, 0, 200, 100), MakeLine(200, 100, 0, 100), MakeLine(0, 100, 0, 0)];
                if (collinearGap)
                {
                    contour.Add(MakeLine(0, 0, 40, 0));
                }

                if (duplicateEdge)
                {
                    contour.Add(MakeLine(200, 0, 0, 0));
                }

                if (ambiguousGap)
                {
                    contour.Add(MakeLine(0.04, -0.03, -10, -10));
                }

                LineTool mark = MakeLine(32, 32, 54, 32);
                mark.OperationMode.Mode = CommonEnums.EOperationMode.Marking;
                LineTool reference = MakeLine(200, 100, 200, 0);
                reference.AssignProductionRole(ProductionRole.Auxiliary);
                model.AddObjects(layer, [.. contour, mark, reference]);
                foreach (IDrawObject shape in model.ActiveDrawingObjects)
                {
                    model.AddObjectToSelectedList(shape);
                }

                IDrawObject[] original = [.. model.ActiveDrawingObjects];
                IDrawObject[] originalSelection = [.. model.SelectedObjects];
                model.UndoRedoBuffer.Clear();
                model.UndoRedoBuffer.Dirty = false;

                int proposals = 0;
                FixErrorCommand command = new(0.1, control.ProgressOverlay)
                {
                    CurrentCanvas = canvas,
                    ErrorDisplayTaskContext = new NestingTaskContext(),
                    PresentResult = (_, _, _) => { },
                    ConfirmRepair = _ =>
                    {
                        proposals++;
                        Assert.Equal(original, model.ActiveDrawingObjects);
                        Assert.Equal(originalSelection, model.SelectedObjects);
                        Assert.False(model.CanUndo());
                        return Task.FromResult(approve);
                    }
                };

                canvas.SetCommand(command);
                command.Execute();
                await command.ErrorDisplayTaskContext.NestingTask!.WaitAsync(TimeSpan.FromSeconds(10), token).ConfigureAwait(true);

                Assert.Equal(expectsProposal ? 1 : 0, proposals);
                Assert.Empty(model.TemporaryLayer.Objects);
                Assert.Contains(mark, model.ActiveDrawingObjects);
                Assert.Contains(reference, model.ActiveDrawingObjects);
                if (expectsProposal && approve)
                {
                    Assert.Equal(collinearGap ? 7 : 6, model.ActiveDrawingObjects.Count);
                    Assert.Equal(600, model.ActiveDrawingObjects.Where(shape => shape != mark && shape != reference).Sum(Utils.CalculatePerimeter), 8);
                    if (duplicateEdge)
                    {
                        DirectoryInfo directory = Directory.CreateTempSubdirectory("steelsfab-repaired-contour-");
                        try
                        {
                            foreach (string extension in UpperCaseExtensions)
                            {
                                string path = Path.Combine(directory.FullName, "repaired." + extension);
                                model.Save(path);
                                List<IDrawObject> reopened = StaticCanvas.OpenFile(path, token);
                                Assert.NotNull(reopened);
                                Assert.Equal(6, reopened.Count);
                                _ = Assert.Single(reopened, shape => shape.OperationMode.Mode == CommonEnums.EOperationMode.Marking);
                                CAMShapeTool part = StaticCanvas.GetCamShapeFromFile(path);
                                Assert.NotNull(part.CAMShapeParam.RequireClosedShapeOuterLayer());
                                Assert.Equal(600, part.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.Sum(Utils.CalculatePerimeter), 8);
                            }
                        }
                        finally
                        {
                            directory.Delete(recursive: true);
                        }
                    }

                    Assert.True(model.DoUndo(canvas));
                    Assert.All(original, shape => Assert.Contains(shape, model.ActiveDrawingObjects));
                    Assert.False(model.CanUndo());
                }
                else
                {
                    Assert.Equal(original, model.ActiveDrawingObjects);
                    Assert.Equal(originalSelection, model.SelectedObjects);
                    Assert.False(model.UndoRedoBuffer.Dirty);
                    Assert.False(model.CanUndo());
                }
                return true;
            }, token).ConfigureAwait(true);
        }

        [Fact]
        public async Task CamEssiImportWithoutCuttingGeometryKeepsTheCurrentSheet()
        {
            DirectoryInfo directory = Directory.CreateTempSubdirectory("steelsfab-empty-essi-");
            try
            {
                string path = Path.Combine(directory.FullName, "empty.mpg");
                await File.WriteAllTextAsync(path, "39\n", TestContext.Current.CancellationToken).ConfigureAwait(true);
                HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
                await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
                _ = await session.Dispatch(() =>
                {
                    CamCanvas canvas = new();
                    canvas.Initialize();
                    LineTool existing = LineTool.GetLine(new LineParameter(new UnitPoint(4, 8), new UnitPoint(12, 16)));
                    canvas.DataModel.AddObject(existing);
                    bool addedParts = false;

                    Assert.False(ESSIImportExport.Open(path, ref canvas, ref addedParts));
                    Assert.Contains(existing, canvas.DataModel.ActiveLayer.Objects);
                    Assert.False(addedParts);
                    return true;
                }, CancellationToken.None).ConfigureAwait(true);
            }
            finally
            {
                directory.Delete(recursive: true);
            }
        }

        [Fact]
        public async Task PipeAssemblyCpuPreviewCentersTheModelAtHighDensity()
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(async () =>
            {
                PipePreviewControl preview = new();
                preview.SetModel(PipeCatalogArt.Drawing(2));
                preview.SetOrientation(false);
                Window window = new() { Width = 360, Height = 240, Content = preview, RequestedThemeVariant = ThemeVariant.Light };
                window.SetRenderScaling(2);
                window.Show();
                try
                {
                    await Dispatcher.UIThread.InvokeAsync(() => { }, DispatcherPriority.Background);
                    using WriteableBitmap? frame = window.CaptureRenderedFrame();
                    Assert.NotNull(frame);
                    using MemoryStream encoded = new();
                    frame.Save(encoded, PngBitmapEncoderOptions.Default);
                    encoded.Position = 0;
                    using SKBitmap image = SKBitmap.Decode(encoded);
                    Assert.Equal(720, image.Width);
                    int row = image.Height / 2;
                    SKColor background = image.GetPixel(image.Width / 4, row);
                    SKColor center = image.GetPixel(image.Width / 2, row);
                    Assert.True(center.Red + 20 < background.Red, $"Center {center}, background {background}.");
                }
                finally
                {
                    window.Close();
                }
                return true;
            }, CancellationToken.None).ConfigureAwait(true);
        }

        [Fact]
        public async Task PipeAssemblyKeepsTheCameraAndGuidesWhenToolsMoveBesideTheModel()
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(async () =>
            {
                PipePreviewControl preview = new();
                PipeModelPane pane = new(preview);
                pane.SetPartLegend([("Main pipe", 0), ("Branch", 1)]);
                Window window = new() { Width = 360, Height = 440, Content = pane };
                window.Show();
                try
                {
                    await Dispatcher.UIThread.InvokeAsync(() => { }, DispatcherPriority.Background);
                    ComboBox? views = pane.FindControl<ComboBox>("views");
                    ToggleButton? guides = pane.FindControl<ToggleButton>("reference");
                    views!.SelectedIndex = 3;
                    guides!.IsChecked = false;

                    window.Width = 560;
                    window.Height = 175;
                    await Dispatcher.UIThread.InvokeAsync(() => { }, DispatcherPriority.Background);
                    Assert.True(preview.Bounds.Height > pane.Bounds.Height / 2,
                        $"Preview {preview.Bounds} inside assembly pane {pane.Bounds}.");
                    Assert.Equal(180, preview.Azimuth);
                    Assert.False(preview.ShowOrientation);

                    window.Width = 360;
                    window.Height = 440;
                    await Dispatcher.UIThread.InvokeAsync(() => { }, DispatcherPriority.Background);
                    Assert.True(preview.Bounds.Width > 300);
                    Assert.Equal(3, views.SelectedIndex);
                    Assert.False(guides.IsChecked);
                }
                finally
                {
                    window.Close();
                }
                return true;
            }, CancellationToken.None).ConfigureAwait(true);
        }

        /// <summary>A phone zooms with two fingers, so its pipe tools fit beside the view list instead of over the model.</summary>
        [Fact]
        public async Task PipeEditorLeavesTheZoomButtonsOutOnAPhone()
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(async () =>
            {
                using DrawingEditor editor = new(9, _ => Task.CompletedTask);
                Window window = new() { Width = 360, Height = 680, Content = editor };
                window.Show();
                try
                {
                    await Dispatcher.UIThread.InvokeAsync(() => { }, DispatcherPriority.Background);
                    PipeModelPane pane = editor.GetVisualDescendants().OfType<PipeModelPane>().Single();
                    Control views = pane.FindControl<ComboBox>("views")!;
                    Control fit = pane.FindControl<Button>("fit")!;
                    Assert.False(pane.FindControl<Button>("zoomIn")!.IsVisible);
                    Assert.True(fit.Bounds.Width >= 44);
                    Assert.True(views.TranslatePoint(new Point(views.Bounds.Width, 0), pane)!.Value.X
                        < fit.TranslatePoint(default, pane)!.Value.X);
                    Assert.Equal(views.TranslatePoint(default, pane)!.Value.Y, fit.TranslatePoint(default, pane)!.Value.Y, 1.0);

                    window.Width = 1300;
                    await Dispatcher.UIThread.InvokeAsync(() => { }, DispatcherPriority.Background);
                    Assert.True(pane.FindControl<Button>("zoomIn")!.IsVisible);
                }
                finally
                {
                    window.Close();
                }
                return true;
            }, CancellationToken.None).ConfigureAwait(true);
        }

        [Fact]
        public async Task PipeDraftWithDimensionsThatDoNotCalculateStillOpens()
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(() =>
            {
                using DrawingEditor editor = new(1, _ => Task.CompletedTask);
                PipeDraft draft = editor.CreateDraft();
                Array.Clear(draft.Values);

                Assert.True(editor.ApplyDraft(draft));
                return true;
            }, TestContext.Current.CancellationToken).ConfigureAwait(true);
        }

        [Fact]
        public async Task PipeDevelopmentPreviewKeepsRoomInShortWorkspace()
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(async () =>
            {
                PipeDevelopmentPane development = new();
                using PipeWorkspace workspace = new("Templates")
                {
                    Content = development,
                    TransferDevelopment = (_, _, _) => Task.CompletedTask
                };
                Window window = new() { Width = 360, Height = 460, Content = workspace };
                window.Show();
                try
                {
                    await Dispatcher.UIThread.InvokeAsync(() => { }, DispatcherPriority.Background);
                    Assert.True(development.View.Bounds.Width > 300);

                    window.Width = 560;
                    window.Height = 156;
                    await Dispatcher.UIThread.InvokeAsync(() => { }, DispatcherPriority.Background);
                    Assert.True(development.View.Bounds.Height >= 100,
                        $"Preview {development.View.Bounds} inside development pane {development.Bounds}.");

                    window.Width = 360;
                    window.Height = 460;
                    await Dispatcher.UIThread.InvokeAsync(() => { }, DispatcherPriority.Background);
                    Assert.True(development.View.Bounds.Width > 300);
                }
                finally
                {
                    window.Close();
                }
                return true;
            }, CancellationToken.None).ConfigureAwait(true);
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public async Task PipeDevelopmentActionsTransferSelectedCutGeometry(bool toCam)
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(async () =>
            {
                PipeConnection.Template template = PipeConnection.Template.Expert;
                double[] values = Array.ConvertAll(PipeConnection.DefaultDimensions(template), value => (double)value);
                PipeDevelopment drawing = PipeConnection.Calculate(template, values).Drawings![0];
                string? name = null;
                List<IDrawObject>? geometry = null;
                bool? receivedToCam = null;
                PipeDevelopmentPane development = new();
                using PipeWorkspace workspace = new("Templates")
                {
                    Content = development,
                    TransferDevelopment = (receivedName, receivedGeometry, target) =>
                    {
                        name = receivedName;
                        geometry = receivedGeometry;
                        receivedToCam = target;
                        return Task.CompletedTask;
                    }
                };
                development.SetDrawings([drawing]);
                Window window = new() { Width = 640, Height = 420, Content = workspace };
                window.Show();
                try
                {
                    await Dispatcher.UIThread.InvokeAsync(() => { }, DispatcherPriority.Background);
                    Button? button = development.FindControl<Button>(toCam ? "sendToCam" : "copyToCad");
                    Assert.True(button!.IsVisible);
                    button.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    await Dispatcher.UIThread.InvokeAsync(() => { }, DispatcherPriority.Background);

                    Assert.Equal(drawing.Name, name);
                    Assert.Equal(toCam, receivedToCam);
                    Assert.NotEmpty(geometry!);
                    Assert.All(geometry!, shape => Assert.IsType<LineTool>(shape));
                }
                finally
                {
                    window.Close();
                }
                return true;
            }, CancellationToken.None).ConfigureAwait(true);
        }

        [Fact]
        public async Task PipeDiagramBackRestoresTheDraftAndReturnsFocus()
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(async () =>
            {
                TextBox diameter = new() { Text = "135" };
                PipeEditorPanels editor = new(diameter, new PipeModelPane(new PipePreviewControl()), new PipeDevelopmentPane());
                Window window = new() { Width = 360, Height = 640, Content = editor };
                window.Show();
                try
                {
                    await Dispatcher.UIThread.InvokeAsync(() => { }, DispatcherPriority.Background);
                    _ = diameter.Focus();
                    editor.ShowDiagram("Dimension diagram", new ScrollViewer());
                    Assert.False(diameter.IsEffectivelyVisible);
                    Button close = editor.GetVisualDescendants().OfType<Button>()
                        .Single(button => Avalonia.Automation.AutomationProperties.GetAutomationId(button) == "ClosePipeDiagram");
                    Assert.False(string.IsNullOrWhiteSpace(close.Content as string));

                    window.Width = 640;
                    window.Height = 360;
                    await Dispatcher.UIThread.InvokeAsync(() => { }, DispatcherPriority.Background);
                    RoutedEventArgs back = new(TopLevel.BackRequestedEvent);
                    window.RaiseEvent(back);

                    Assert.True(back.Handled);
                    Assert.True(window.IsVisible);
                    Assert.True(diameter.IsEffectivelyVisible);
                    Assert.Equal("135", diameter.Text);
                    Assert.Same(diameter, window.FocusManager?.GetFocusedElement());
                }
                finally
                {
                    window.Close();
                }
                return true;
            }, CancellationToken.None).ConfigureAwait(true);
        }

        [Fact]
        public async Task SimulationWorkspaceLoadsDocumentThroughActivityEntryPoint()
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(() =>
            {
                SimulationWorkspace workspace = new();
                string path = Path.Combine(AppContext.BaseDirectory, "Fixtures", "Simulation", "standard-reference.mpg");
                workspace.LoadActivityDocument(Path.GetFileName(path), File.ReadAllText(path));
                try
                {
                    Assert.NotNull(workspace.Controller);
                    Assert.Equal(0, workspace.Viewport.Opacity);
                }
                finally
                {
                    workspace.Controller!.Dispose();
                    workspace.Controller.Dispose();
                }
                return true;
            }, CancellationToken.None).ConfigureAwait(true);
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public async Task StandaloneSimulatorOpensAndListsEssiCutContours(bool dark)
        {
            CancellationToken token = TestContext.Current.CancellationToken;
            string path = Path.Combine(AppContext.BaseDirectory, "Fixtures", "Simulation", "standard-reference.mpg");
            string commands = await File.ReadAllTextAsync(path, token).ConfigureAwait(true);
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(() =>
            {
                SimulationDocument document = new(Path.GetFileName(path), commands);
                SimulationWindow window = new(document)
                {
                    RequestedThemeVariant = dark ? ThemeVariant.Dark : ThemeVariant.Light
                };
                try
                {
                    window.Show();
                    ListBox contours = window.Workspace.Inspector.ContourList;
                    Assert.Contains(contours.Items.OfType<SimulationContour>(),
                        contour => contour.Title == LocalizedText.GetRequired("Wpf.standalonesimulation.SimCut"));
                    Assert.Equal(LocalizedText.GetRequired("Wpf.standalonesimulation.SimReady"),
                        window.Workspace.PlaybackControls.PlaybackStatus.Text);
                }
                finally
                {
                    window.Close();
                }

                return true;
            }, token).ConfigureAwait(true);
        }

        [Fact]
        public async Task SimulationDrawerFollowsItsHandleOnNarrowScreens()
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(async () =>
            {
                SimulationWorkspace workspace = new();
                Window window = new() { Width = 390, Height = 800, Content = workspace };
                window.Show();
                try
                {
                    await Dispatcher.UIThread.InvokeAsync(() => { }, DispatcherPriority.Background);
                    Border handle = workspace.PlaybackControls.DrawerHandle;
                    Assert.True(handle.IsVisible);
                    Assert.False(workspace.Inspector.IsVisible);

                    Drag(-200);
                    Assert.True(workspace.Inspector.IsVisible);
                    double half = workspace.Inspector.Height;

                    Drag(-200);
                    Assert.True(workspace.Inspector.Height > half);

                    Drag(100);
                    Assert.Equal(half, workspace.Inspector.Height);

                    Drag(0);
                    Assert.False(workspace.Inspector.IsVisible);
                    Drag(0);
                    Assert.Equal(half, workspace.Inspector.Height);

                    Drag(600);
                    Assert.False(workspace.Inspector.IsVisible);
                    Drag(200);
                    Assert.False(workspace.Inspector.IsVisible);

                    Drag(-600);
                    double full = workspace.Inspector.Height;
                    Drag(-200);
                    Assert.Equal(full, workspace.Inspector.Height);

                    window.Width = 820;
                    window.Height = 1180;
                    await Dispatcher.UIThread.InvokeAsync(() => { }, DispatcherPriority.Background);
                    Assert.False(handle.IsVisible);

                    void Drag(double distance)
                    {
                        window.UpdateLayout();
                        Point start = handle.TranslatePoint(new Point(handle.Bounds.Width / 2, handle.Bounds.Height / 2), window)!.Value;
                        PointerPointProperties held = new(RawInputModifiers.LeftMouseButton, PointerUpdateKind.LeftButtonPressed);
                        using Pointer finger = new(Pointer.GetNextFreeId(), PointerType.Touch, true);
                        handle.RaiseEvent(new PointerPressedEventArgs(handle, finger, window, start, 0, held, KeyModifiers.None));
                        handle.RaiseEvent(new PointerEventArgs(InputElement.PointerMovedEvent, handle, finger, window,
                            start.WithY(start.Y + distance), 1, held, KeyModifiers.None));
                        finger.Capture(null);
                        window.UpdateLayout();
                    }
                }
                finally
                {
                    window.Close();
                }

                return true;
            }, CancellationToken.None).ConfigureAwait(true);
        }

        [Theory]
        [InlineData(360)]
        [InlineData(412)]
        public async Task SimulationControlsLineUpOnPhones(double width)
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(async () =>
            {
                SimulationWorkspace workspace = new();
                Window window = new() { Width = width, Height = 800, Content = workspace };
                window.Show();
                try
                {
                    await Dispatcher.UIThread.InvokeAsync(() => { }, DispatcherPriority.Background);
                    SimulationPlaybackControls controls = workspace.PlaybackControls;
                    Rect play = BoundsOf(controls.btnPlayPause);
                    Rect stop = BoundsOf(controls.btnStop);
                    Rect mute = BoundsOf(controls.btnMute);
                    Rect rate = BoundsOf(controls.PlaybackRate);
                    Rect panel = BoundsOf(controls.PanelToggle);

                    Assert.Equal(56, play.Height);
                    Assert.Equal(width / 2, play.Center.X, 1.0);
                    Assert.Equal(play.Left - stop.Right, mute.Left - play.Right, 1.0);
                    Assert.Equal(rate.Left, width - panel.Right, 1.0);
                    Assert.All([stop, mute, rate, panel], control =>
                    {
                        Assert.Equal(44, control.Height);
                        Assert.Equal(play.Center.Y, control.Center.Y, 1.0);
                    });

                    Rect BoundsOf(Control control)
                    {
                        return new Rect(control.TranslatePoint(default, window)!.Value, control.Bounds.Size);
                    }
                }
                finally
                {
                    window.Close();
                }

                return true;
            }, CancellationToken.None).ConfigureAwait(true);
        }

        [Fact]
        public async Task SimulationInspectorClosesAfterRotationAndReturnsFocusToTools()
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(async () =>
            {
                SimulationWorkspace workspace = new();
                Window window = new() { Width = 360, Height = 640, Content = workspace };
                window.Show();
                try
                {
                    await Dispatcher.UIThread.InvokeAsync(() => { }, DispatcherPriority.Background);
                    Button tools = workspace.PlaybackControls.PanelToggle;
                    Assert.False(workspace.Inspector.IsVisible);
                    tools.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    Assert.True(workspace.Inspector.IsVisible);
                    Assert.Equal(3, Grid.GetRow(workspace.Inspector));

                    window.Width = 640;
                    window.Height = 360;
                    await Dispatcher.UIThread.InvokeAsync(() => { }, DispatcherPriority.Background);
                    Assert.True(workspace.Inspector.IsVisible);
                    Assert.Equal(1, Grid.GetColumn(workspace.Inspector));
                    Assert.True(workspace.TryCloseInspector());
                    Assert.False(workspace.Inspector.IsVisible);
                    Assert.Same(tools, window.FocusManager?.GetFocusedElement());
                    Assert.False(workspace.TryCloseInspector());

                    window.Width = 820;
                    window.Height = 1180;
                    await Dispatcher.UIThread.InvokeAsync(() => { }, DispatcherPriority.Background);
                    Assert.False(workspace.Inspector.IsVisible);
                    tools.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    workspace.Inspector.InspectorTabs.SelectedIndex = 1;
                    workspace.FlowDirection = FlowDirection.RightToLeft;
                    workspace.PlaybackControls.PlaybackProgress.Value = 0.5;

                    window.Width = 360;
                    window.Height = 640;
                    await Dispatcher.UIThread.InvokeAsync(() => { }, DispatcherPriority.Background);
                    Assert.True(workspace.Inspector.IsVisible);
                    Assert.Equal(1, workspace.Inspector.InspectorTabs.SelectedIndex);
                    Assert.Equal(FlowDirection.LeftToRight, workspace.PlaybackControls.PlaybackProgress.FlowDirection);
                    Assert.Equal(0.5, workspace.PlaybackControls.PlaybackProgress.Value);
                }
                finally
                {
                    window.Close();
                }
                return true;
            }, CancellationToken.None).ConfigureAwait(true);
        }

        [Fact]
        public async Task PrintPreviewRetainsScaleDraftAndZoomWhenSettingsMoveBelowThePage()
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(async () =>
            {
                PrintControlView view = new();
                Window window = new() { Width = 820, Height = 600, Content = view };
                window.Show();
                try
                {
                    await Dispatcher.UIThread.InvokeAsync(() => { }, DispatcherPriority.Background);
                    Border? settings = view.FindControl<Border>("PrintSettingsPanel");
                    TextBox? scale = view.FindControl<TextBox>("txtScaleRatio");
                    Button? actual = view.FindControl<Button>("ActualPreviewButton");
                    Assert.Equal(1, Grid.GetColumn(settings!));
                    scale!.Text = "1:2";
                    actual!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));

                    window.Width = 344;
                    window.Height = 312;
                    await Dispatcher.UIThread.InvokeAsync(() => { }, DispatcherPriority.Background);
                    Assert.Equal(1, Grid.GetRow(settings!));
                    Assert.Equal(0, Grid.GetColumn(settings!));
                    Assert.Equal("1:2", scale.Text);
                    Assert.Contains("selected", actual.Classes);
                    Assert.True(view.FindControl<Button>("PrintButton")!.Bounds.Width > 0);

                    window.Width = 820;
                    await Dispatcher.UIThread.InvokeAsync(() => { }, DispatcherPriority.Background);
                    Assert.Equal(0, Grid.GetRow(settings!));
                    Assert.Equal(1, Grid.GetColumn(settings!));
                    Assert.Equal("1:2", scale.Text);
                }
                finally
                {
                    window.Close();
                }
                return true;
            }, CancellationToken.None).ConfigureAwait(true);
        }

        [Fact]
        public async Task EmbeddedPrintPreviewRendersAndClosesWithoutClosingTheWorkspace()
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(async () =>
            {
                GeometryDrawing drawing = new() { Geometry = new RectangleGeometry(new Rect(0, 0, 120, 80)) };
                PrintControlView preview = PrintControlFactory.CreatePreview(drawing, new Size(120, 80));
                Grid workspace = new() { Children = { preview } };
                Window window = new() { Width = 360, Height = 640, Content = workspace };
                StackPanel? pages = preview.FindControl<StackPanel>("PagePreviewContainer");
                WrapPanel? actions = preview.FindControl<WrapPanel>("PrintActions");
                TaskCompletionSource ready = new(TaskCreationOptions.RunContinuationsAsynchronously);
                actions!.PropertyChanged += (_, args) =>
                {
                    if (args.Property == InputElement.IsEnabledProperty && actions.IsEnabled && pages!.Children.Count > 0)
                    {
                        _ = ready.TrySetResult();
                    }
                };
                preview.Finished += (_, _) => workspace.Children.Remove(preview);
                window.Show();
                try
                {
                    await ready.Task.WaitAsync(TimeSpan.FromSeconds(10)).ConfigureAwait(true);
                    Assert.NotEmpty(pages!.Children);

                    Button? close = preview.FindControl<Button>("ClosePreviewButton");
                    Assert.True(close!.IsEnabled);
                    close.Command!.Execute(close.CommandParameter);
                    await Dispatcher.UIThread.InvokeAsync(() => { }, DispatcherPriority.Background);

                    Assert.Empty(workspace.Children);
                    Assert.Empty(pages.Children);
                    Assert.True(window.IsVisible);
                }
                finally
                {
                    window.Close();
                }
                return true;
            }, CancellationToken.None).ConfigureAwait(true);
        }

        [Fact]
        public async Task InvalidPipeBranchCellKeepsKeyboardFocusUntilTheValueCanBeApplied()
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(async () =>
            {
                VesselRadialPipes branch = new(65, 85, 105, 0, 90);
                PipeBranchEditor content = new([branch]);
                PipesWindow dialog = new(content) { Width = 344, Height = 312 };
                Window owner = new();
                owner.Show();
                try
                {
                    Task completion = dialog.ShowDialog(owner);
                    await Dispatcher.UIThread.InvokeAsync(() => { }, DispatcherPriority.Background);
                    DataGrid? grid = content.FindControl<DataGrid>("BranchDimensions");
                    Assert.NotNull(grid);
                    Assert.True(grid.BeginEdit());
                    await Dispatcher.UIThread.InvokeAsync(() => { }, DispatcherPriority.Background);
                    TextBox editor = Assert.Single(grid.GetVisualDescendants().OfType<TextBox>(), box => box.IsVisible);
                    editor.Text = "invalid";
                    dialog.KeyPressQwerty(PhysicalKey.Tab, RawInputModifiers.None);
                    await Dispatcher.UIThread.InvokeAsync(() => { }, DispatcherPriority.Background);
                    Assert.Same(editor, dialog.FocusManager?.GetFocusedElement());
                    Assert.Equal(editor.Text.Length, Math.Abs(editor.SelectionEnd - editor.SelectionStart));
                    Assert.Null(content.Branches);

                    editor.Text = "70";
                    Button apply = Assert.Single(dialog.GetVisualDescendants().OfType<Button>(), button => button.IsDefault);
                    apply.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    await completion.WaitAsync(TimeSpan.FromSeconds(5)).ConfigureAwait(true);
                    Assert.Equal(70, Assert.Single(content.Branches!).B);
                    Assert.Equal(65, branch.B);
                }
                finally
                {
                    if (dialog.IsVisible)
                    {
                        dialog.Close();
                    }

                    owner.Close();
                }
                return true;
            }, CancellationToken.None).ConfigureAwait(true);
        }

        [Fact]
        public async Task PipeBranchEscapeCancelsCellEditingThenClosesTheDraft()
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(async () =>
            {
                PipeBranchEditor content = new([new VesselRadialPipes(65, 85, 105, 0, 90)]);
                PipesWindow dialog = new(content);
                Window owner = new();
                owner.Show();
                try
                {
                    Task completion = dialog.ShowDialog(owner);
                    await Dispatcher.UIThread.InvokeAsync(() => { }, DispatcherPriority.Background);
                    DataGrid? grid = content.FindControl<DataGrid>("BranchDimensions");
                    Assert.NotNull(grid);
                    Assert.True(grid.BeginEdit());
                    await Dispatcher.UIThread.InvokeAsync(() => { }, DispatcherPriority.Background);
                    TextBox editor = Assert.Single(grid.GetVisualDescendants().OfType<TextBox>(), box => box.IsVisible);
                    editor.Text = "70";
                    dialog.KeyPressQwerty(PhysicalKey.Escape, RawInputModifiers.None);
                    await Dispatcher.UIThread.InvokeAsync(() => { }, DispatcherPriority.Background);
                    Assert.True(dialog.IsVisible);
                    Assert.Same(grid, dialog.FocusManager?.GetFocusedElement());

                    dialog.KeyPressQwerty(PhysicalKey.Escape, RawInputModifiers.None);
                    await completion.WaitAsync(TimeSpan.FromSeconds(5)).ConfigureAwait(true);
                    Assert.Null(content.Branches);
                    Assert.True(owner.IsVisible);
                }
                finally
                {
                    if (dialog.IsVisible)
                    {
                        dialog.Close();
                    }

                    owner.Close();
                }
                return true;
            }, CancellationToken.None).ConfigureAwait(true);
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public async Task CcaStartupReadReportsOpenFailureThroughTheWorkspace(bool exists)
        {
            DirectoryInfo directory = Directory.CreateTempSubdirectory("steelsfab-cca-");
            try
            {
                string path = Path.Combine(directory.FullName, "invalid.cca");
                if (exists)
                {
                    await File.WriteAllTextAsync(path, "invalid drawing", TestContext.Current.CancellationToken).ConfigureAwait(true);
                }

                HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
                await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
                _ = await session.Dispatch(async () =>
                {
                    CadCanvas canvas = new();
                    canvas.Initialize();
                    string originalName = canvas.FileName;
                    int messages = 0;
                    canvas.PresentCommandDialog = (message, title, buttons, icon) =>
                    {
                        Assert.False(string.IsNullOrWhiteSpace(message));
                        Assert.Equal(canvas.GetUIMessage("CCA_FILE_IMPORT"), title);
                        Assert.Equal(CommonEnums.MessageBoxButtons.Ok, buttons);
                        Assert.Equal(CommonEnums.MessageBoxIcon.Error, icon);
                        messages++;
                        return Task.FromResult(CommonEnums.MessageBoxResult.Ok);
                    };

                    Assert.False(await canvas.ReadCcaAsync(path).ConfigureAwait(true));

                    Assert.Equal(1, messages);
                    Assert.Equal(originalName, canvas.FileName);
                    return true;
                }, CancellationToken.None).ConfigureAwait(true);
            }
            finally
            {
                directory.Delete(recursive: true);
            }
        }

        [Fact]
        public async Task OpeningALegacyCadDocumentWaitsForReplacementApproval()
        {
            string path = Path.Combine(AppContext.BaseDirectory, "Fixtures", "Cad", "workspace.CCA");
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(async () =>
            {
                CadCanvas canvas = new();
                canvas.Initialize();
                LineTool existing = LineTool.GetLine(new LineParameter(new UnitPoint(4, 8), new UnitPoint(12, 16)));
                canvas.DataModel.AddObject(existing);
                canvas.IsDirty = true;
                int prompts = 0;
                canvas.PresentCommandDialog = (message, _, _, _) => throw new InvalidOperationException(message);

                Assert.False(await canvas.ReadCcaAsync(path, () =>
                {
                    prompts++;
                    return Task.FromResult(false);
                }).ConfigureAwait(true));
                Assert.Same(existing, Assert.Single(canvas.DataModel.ActiveLayer.Objects));
                Assert.True(canvas.IsDirty);
                Assert.Equal(1, prompts);

                Assert.True(await canvas.ReadCcaAsync(path, () => Task.FromResult(true)).ConfigureAwait(true));
                Assert.Equal(path, canvas.FileName);
                Assert.DoesNotContain(existing, canvas.DataModel.ActiveLayer.Objects);
                Assert.NotEmpty(canvas.DataModel.ActiveLayer.Objects);
                Assert.False(canvas.IsDirty);
                return true;
            }, CancellationToken.None).ConfigureAwait(true);
        }

        /// <summary>Verifies that a cancelled corner-edit draft leaves both selected edges intact.</summary>
        [Theory]
        [InlineData(CommonEnums.PropertyGridUserControlType.Chamfer)]
        [InlineData(CommonEnums.PropertyGridUserControlType.StepLine)]
        [InlineData(CommonEnums.PropertyGridUserControlType.RoundCorner)]
        internal async Task CancellingACadCornerEditPreservesTheSelectedEdges(CommonEnums.PropertyGridUserControlType editType)
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(() =>
            {
                CadCanvas canvas = new();
                canvas.Initialize();
                canvas.DirectXCanvas = new CadCanvasControl { CurrentCanvas = canvas };
                UnitPoint corner = new(30, 10);
                LineTool first = LineTool.GetLine(new LineParameter(new UnitPoint(10, 10), corner));
                LineTool second = LineTool.GetLine(new LineParameter(corner, new UnitPoint(30, 30)));
                canvas.DataModel.AddObject(first);
                canvas.DataModel.AddObject(second);
                BaseCommand command = editType == CommonEnums.PropertyGridUserControlType.Chamfer ? new ChamferLinesCommand()
                    : editType == CommonEnums.PropertyGridUserControlType.StepLine ? new StepLinesCommand()
                    : editType == CommonEnums.PropertyGridUserControlType.RoundCorner ? new RoundCornerCommand()
                    : throw new ArgumentOutOfRangeException(nameof(editType));
                canvas.SetCommand(command);
                int requests = 0;
                canvas.PresentPropertyGrid = _ =>
                {
                    requests++;
                    return Task.CompletedTask;
                };

                command.Execute(new UnitPoint(20, 10), [first], CommandEnums.CommandSenderType.MouseDown);
                Assert.Equal(CommandEnums.CommandStatusExtended.Step2, command.CurrentCommandStatusExtended);
                command.Execute(new UnitPoint(30, 20), [second], CommandEnums.CommandSenderType.MouseDown);

                Assert.Equal(1, requests);
                Assert.Equal(CommandEnums.CommandStatusExtended.Step1, command.CurrentCommandStatusExtended);
                Assert.Equal(2, canvas.DataModel.DrawingObjects.Count);
                Assert.Equal(corner, first.LineParam.EndPoint);
                Assert.Equal(corner, second.LineParam.StartPoint);
                return true;
            }, CancellationToken.None).ConfigureAwait(true);
        }

        /// <summary>Verifies line trimming uses the picked segment and ignores a click away from it.</summary>
        [Fact]
        public async Task CadTrimUsesThePickedSegment()
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(() =>
            {
                CadCanvas canvas = new();
                canvas.Initialize();
                canvas.DirectXCanvas = new CadCanvasControl { CurrentCanvas = canvas };
                LineTool target = LineTool.GetLine(new LineParameter(new UnitPoint(10, 10), new UnitPoint(30, 10)));
                LineTool cutter = LineTool.GetLine(new LineParameter(new UnitPoint(20, 2), new UnitPoint(20, 18)));
                canvas.DataModel.AddObject(target);
                canvas.DataModel.AddObject(cutter);
                TrimCommand trim = new();
                canvas.SetCommand(trim);

                trim.Execute(new UnitPoint(25, 100), [target], CommandEnums.CommandSenderType.MouseDown);
                Assert.Contains(target, canvas.DataModel.DrawingObjects);

                trim.Execute(new UnitPoint(27, 10), [target], CommandEnums.CommandSenderType.MouseDown);
                Assert.DoesNotContain(target, canvas.DataModel.DrawingObjects);
                LineTool remaining = Assert.Single(canvas.DataModel.DrawingObjects.OfType<LineTool>(), line => line != cutter);
                Assert.True(remaining.LineParam.StartPoint.IsEqual(new UnitPoint(10, 10)));
                Assert.True(remaining.LineParam.EndPoint.IsEqual(new UnitPoint(20, 10)));
                return true;
            }, CancellationToken.None).ConfigureAwait(true);
        }

        /// <summary>Verifies line references in both extension commands and ignores a circle in trim and extend.</summary>
        [Fact]
        public async Task CadTrimExtendIgnoresNonLineReferences()
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(() =>
            {
                CadCanvas canvas = new();
                canvas.Initialize();
                canvas.DirectXCanvas = new CadCanvasControl { CurrentCanvas = canvas };
                LineTool target = LineTool.GetLine(new LineParameter(new UnitPoint(10, 10), new UnitPoint(20, 10)));
                LineTool reference = LineTool.GetLine(new LineParameter(new UnitPoint(30, 5), new UnitPoint(30, 15)));
                CircleTool circle = CircleTool.GetCircle(new(new UnitPoint(25, 10), 3));
                canvas.DataModel.AddObject(target);
                canvas.DataModel.AddObject(reference);
                canvas.DataModel.AddObject(circle);
                TrimExtendCommand trimExtend = new();
                canvas.SetCommand(trimExtend);

                trimExtend.Execute(new UnitPoint(19, 10), [target], CommandEnums.CommandSenderType.MouseDown);
                trimExtend.Execute(new UnitPoint(28, 10), [circle], CommandEnums.CommandSenderType.MouseDown);
                Assert.Equal(CommandEnums.CommandStatus.TrimExtendSelectTrimToLine, trimExtend.CurrentOperationStatus);
                Assert.True(target.LineParam.EndPoint.IsEqual(new UnitPoint(20, 10)));

                trimExtend.Execute(new UnitPoint(30, 10), [reference], CommandEnums.CommandSenderType.MouseDown);
                Assert.Equal(CommandEnums.CommandStatus.TrimExtendStarted, trimExtend.CurrentOperationStatus);
                Assert.True(target.LineParam.EndPoint.IsEqual(new UnitPoint(30, 10)));

                LineTool secondTarget = LineTool.GetLine(new LineParameter(new UnitPoint(10, 12), new UnitPoint(20, 12)));
                canvas.DataModel.AddObject(secondTarget);
                ExtendCommand extend = new();
                canvas.SetCommand(extend);
                extend.Execute(new UnitPoint(30, 12), [reference], CommandEnums.CommandSenderType.MouseDown);
                extend.Execute();
                extend.Execute(new UnitPoint(19, 12), [secondTarget], CommandEnums.CommandSenderType.MouseDown);
                Assert.True(secondTarget.LineParam.EndPoint.IsEqual(new UnitPoint(30, 12)));
                return true;
            }, CancellationToken.None).ConfigureAwait(true);
        }

        /// <summary>Verifies that replacing a line requires a successfully created offset.</summary>
        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public async Task CadOffsetKeepsTheOriginalWhenNoOffsetIsCreated(bool validSide)
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(() =>
            {
                CadCanvas canvas = new();
                canvas.Initialize();
                canvas.DirectXCanvas = new CadCanvasControl { CurrentCanvas = canvas };
                LineTool target = LineTool.GetLine(new LineParameter(new UnitPoint(10, 10), new UnitPoint(30, 10)));
                canvas.DataModel.AddObject(target);
                canvas.DataModel.AddObjectToSelectedList(target);
                OffsetCadCommand offset = new();
                canvas.SetCommand(offset);
                offset.CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step2;
                offset.CommandParam.Data.OffsetDrawObjs.Add(new OffsetCadParameter.OffsetData { DrawingObject = target, OffsetBy = 2 });

                UnitPoint side = validSide ? new UnitPoint(10, 15) : UnitPoint.Empty;
                offset.Execute(side, [target], CommandEnums.CommandSenderType.MouseDown);

                LineTool result = Assert.IsType<LineTool>(Assert.Single(canvas.DataModel.DrawingObjects));
                if (validSide)
                {
                    Assert.NotSame(target, result);
                    Assert.Equal(12, result.LineParam.StartPoint.YWhole, 6);
                }
                else
                {
                    Assert.Same(target, result);
                }
                return true;
            }, CancellationToken.None).ConfigureAwait(true);
        }

        [Fact]
        public async Task CadTextIsPlacedOnlyAfterConfirmationAndEditingCanBeCancelled()
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(async () =>
            {
                CadCanvas canvas = new();
                canvas.Initialize();
                canvas.DirectXCanvas = new CadCanvasControl { CurrentCanvas = canvas };
                Window owner = new();
                owner.Show();
                async Task PresentTextDraft(PropertyGridForm form, string text, bool accept)
                {
                    form.UseTouchLayout();
                    owner.Content = form;
                    await Dispatcher.UIThread.InvokeAsync(() => { }, DispatcherPriority.Background);
                    TextBox editor = Assert.Single(form.GetVisualDescendants().OfType<TextBox>(), field => field.Name == "txtText");
                    editor.Text = text;
                    if (accept)
                    {
                        Assert.True(form.Accept());
                    }
                }

                try
                {
                    TextCommand command = new(TextCommand.TextToolsCommandType.TextTool);
                    canvas.SetCommand(command);
                    UnitPoint placement = new(20, 30);
                    TaskCompletionSource open = new(TaskCreationOptions.RunContinuationsAsynchronously);
                    canvas.PresentPropertyGrid = async form =>
                    {
                        await PresentTextDraft(form, "CAD draft", accept: true).ConfigureAwait(true);
                        await open.Task.ConfigureAwait(true);
                    };
                    Task openText = command.OpenSettingsAsync();
                    command.Execute(placement, CommandEnums.CommandSenderType.MouseDown);
                    Assert.Empty(canvas.DataModel.DrawingObjects);
                    open.SetResult();
                    await openText.WaitAsync(TimeSpan.FromSeconds(5)).ConfigureAwait(true);
                    Assert.Equal(CommandEnums.CommandStatusExtended.Step2, command.CurrentCommandStatusExtended);
                    Assert.Empty(canvas.DataModel.DrawingObjects);
                    command.Execute(placement, CommandEnums.CommandSenderType.MouseDown);
                    TextTool text = Assert.IsType<TextTool>(Assert.Single(canvas.DataModel.DrawingObjects));
                    Assert.Equal("CAD draft", text.TextParam.Text);

                    canvas.DataModel.AddObjectToSelectedList(text);
                    TextCommand edit = new(TextCommand.TextToolsCommandType.TextTool);
                    canvas.SetCommand(edit);
                    canvas.PresentPropertyGrid = form => PresentTextDraft(form, "discard this", accept: false);
                    await edit.OpenSettingsAsync().WaitAsync(TimeSpan.FromSeconds(5)).ConfigureAwait(true);
                    Assert.Equal("CAD draft", text.TextParam.Text);
                    _ = Assert.IsType<SelectCommand>(canvas.CurrentCommand);
                }
                finally
                {
                    owner.Close();
                }
                return true;
            }, CancellationToken.None).ConfigureAwait(true);
        }

        /// <summary>Preserves piercing-hole priority and returns an independent draft for the selected lead.</summary>
        [Theory]
        [InlineData(false, false)]
        [InlineData(false, true)]
        [InlineData(true, false)]
        [InlineData(true, true)]
        public async Task PickingALeadRecognizesThePiercingHoleBeforeTheLeadOut(bool compound, bool hitPiercing)
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(() =>
            {
                CamCanvas canvas = new();
                canvas.Initialize();
                canvas.DirectXCanvas = new CamCanvasControl { CurrentCanvas = canvas };
                LineTool leadIn = LineTool.GetLine(new LineParameter(new UnitPoint(5, 10), new UnitPoint(20, 10)));
                LineTool leadOut = LineTool.GetLine(new LineParameter(new UnitPoint(20, 10), new UnitPoint(35, 10)));
                UnitPoint pointer = new(30, 10);
                CloseShapeTool contour = MakeLeadSelectionContour();
                LeadPoint original;
                LeadPoint? child = null;
                if (compound)
                {
                    BevelCloseShapeLeadPoint bevel = new()
                    {
                        OriginalDrawObject = contour,
                        OriginalSideCloseShape = contour,
                        LeadInObject = leadIn,
                        LeadOutObject = leadOut
                    };
                    BevelLeadPoint edge = new() { OriginalDrawObject = contour, LeadInObject = leadIn, LeadOutObject = leadOut };
                    bevel.BevelLeadPoints.Add(edge);
                    child = edge;
                    original = bevel;
                }
                else
                {
                    original = new OuterCloseShapeLeadPoint { OriginalDrawObject = contour, LeadInObject = leadIn, LeadOutObject = leadOut };
                }
                LeadPoint hit = child ?? original;
                hit.PiercingHoleCenterPoint = pointer;
                hit.PiercingHoleRadius = hitPiercing ? 1.0 : 0.0;
                ToolPath path = [original];

                SelectedLeadPoint selection = Assert.IsType<SelectedLeadPoint>(LeadSelectionHelper.GetLeadPoint(canvas, path, pointer));
                Assert.Same(original, selection.OriginalLeadPoint);
                Assert.Same(child, selection.OriginalChildLeadPoint);
                Assert.Equal(path.IndexOf(original), selection.LeadPointIndex);
                Assert.Equal(!hitPiercing, selection.IsLeadOutSelected);
                Assert.NotSame(original, selection.LeadPoint);
                LeadPoint drafted = selection.ChildLeadPoint ?? selection.LeadPoint;
                Assert.NotSame(hit, drafted);
                Assert.Same(hitPiercing ? drafted.LeadInObject : drafted.RequireLeadOutObject(), selection.LeadObject);
                return true;
            }, CancellationToken.None).ConfigureAwait(true);
        }

        /// <summary>Preserves drawing-based selection for a contour whose lead is absent.</summary>
        [Fact]
        public async Task PickingTheDrawingFindsAContourWithoutLeadGeometry()
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(() =>
            {
                CamCanvas canvas = new();
                canvas.Initialize();
                canvas.DirectXCanvas = new CamCanvasControl { CurrentCanvas = canvas };
                UnitPoint pointer = new(10, 10);
                CloseShapeTool contour = MakeLeadSelectionContour();
                IDrawObject segment = contour.CloseShapeParam.DrawingObjects[0];
                LeadPoint lead = new OuterCloseShapeLeadPoint { OriginalDrawObject = contour, DrawObjects = [segment] };
                ToolPath path = [lead];

                Assert.Null(LeadSelectionHelper.GetLeadPoint(canvas, path, pointer));
                SelectedLeadPoint selection = Assert.IsType<SelectedLeadPoint>(
                    LeadSelectionHelper.GetLeadPointBasedOnLeadDrawingObjects(canvas, path, pointer));
                Assert.Same(lead, selection.OriginalLeadPoint);
                Assert.Null(selection.LeadObject);
                Assert.NotSame(segment, Assert.Single(selection.LeadPoint.DrawObjects));
                return true;
            }, CancellationToken.None).ConfigureAwait(true);
        }

        private static CloseShapeTool MakeLeadSelectionContour()
        {
            UnitPoint left = new(4, 10);
            UnitPoint right = new(20, 10);
            UnitPoint upperRight = new(20, 20);
            UnitPoint upperLeft = new(4, 20);
            return CloseShapeTool.CreateCloseShapeFromShapes(
            [
                LineTool.GetLine(new LineParameter(left, right)),
                LineTool.GetLine(new LineParameter(right, upperRight)),
                LineTool.GetLine(new LineParameter(upperRight, upperLeft)),
                LineTool.GetLine(new LineParameter(upperLeft, left))
            ])!;
        }

        [Fact]
        public async Task EssiExportRoundTripsAnArcLeadInWithItsOriginalDirection()
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(() =>
            {
                CommonEnums.EApplicationMode originalMode = ApplicationInfo.ApplicationMode;
                DirectoryInfo output = Directory.CreateTempSubdirectory("steelsfab-essi-");
                try
                {
                    ApplicationInfo.ApplicationMode = CommonEnums.EApplicationMode.CAM;
                    CamCanvas canvas = new();
                    canvas.Initialize();
                    canvas.CurrentSheetReplicateCount = 1;
                    CloseShapeTool contour = MakeLeadSelectionContour();
                    UnitPoint start = new(-1, 5);
                    UnitPoint end = new(4, 10);
                    UnitPoint center = new(4, 5);
                    ArcTool leadIn = ArcTool.GetArc(new ArcParameter(center, 5, start, end, CommonEnums.EArc3PDirection.kCW));
                    OuterCloseShapeLeadPoint lead = new()
                    {
                        OriginalDrawObject = contour,
                        DrawObjects = contour.CloseShapeParam.DrawingObjects,
                        LeadInObject = leadIn,
                        IsLeadInAsArcSelected = true,
                        CuttingDirection = CommonEnums.ERotationDirection.CCW
                    };
                    canvas.ToolPath.Add(lead);

                    string path = Path.Combine(output.FullName, "arc-lead.mpg");
                    ExportEssiCommand exporter = new() { CurrentCanvas = canvas };
                    exporter.GenerateEssiCodeAsPerV6OrV7(path);

                    using StreamReader reader = File.OpenText(path);
                    EssiSimulationJob job = EssiSimulationJob.Read(reader);
                    EssiSimulationMove arc = Assert.Single(job.Contours.SelectMany(item => item.Moves), move => move.Center.HasValue);
                    Assert.Equal(start, arc.Start);
                    Assert.Equal(end, arc.End);
                    Assert.Equal(center, arc.Center);
                    Assert.False(arc.CounterClockwise);
                    return true;
                }
                finally
                {
                    ApplicationInfo.ApplicationMode = originalMode;
                    output.Delete(recursive: true);
                }
            }, TestContext.Current.CancellationToken).ConfigureAwait(true);
        }

        /// <summary>Checks that an accepted lead draft cannot open a scope chooser for a replaced command.</summary>
        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public async Task LeadLengthDraftStopsWhenTheActiveCommandChanges(bool dark)
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(async () =>
            {
                CamCanvas canvas = new();
                canvas.Initialize();
                canvas.DirectXCanvas = new CamCanvasControl { CurrentCanvas = canvas };
                ModifyLeadParentCommand command = new();
                canvas.SetCommand(command);
                ModifyLeadOnCanvasCommand editor = new() { CurrentCanvas = canvas };
                LineTool geometry = LineTool.GetLine(new LineParameter(new UnitPoint(1, 2), new UnitPoint(6, 2)));
                LeadPoint original = new OuterCloseShapeLeadPoint { LeadInObject = geometry };
                SelectedLeadPoint draft = new()
                {
                    OriginalLeadPoint = original,
                    OriginalChildLeadPoint = original,
                    LeadPoint = new OuterCloseShapeLeadPoint { LeadInObject = geometry },
                    LeadObject = geometry
                };
                Window owner = new() { Width = 500, Height = 300, RequestedThemeVariant = dark ? ThemeVariant.Dark : ThemeVariant.Light };
                owner.Show();
                try
                {
                    int scopeRequests = 0;
                    canvas.PresentPartScope = _ =>
                    {
                        scopeRequests++;
                        return Task.CompletedTask;
                    };
                    canvas.PresentPropertyGrid = async form =>
                    {
                        owner.Content = form;
                        owner.Width = 400;
                        await Dispatcher.UIThread.InvokeAsync(() => { }, DispatcherPriority.Background);
                        TextBox input = Assert.Single(form.GetVisualDescendants().OfType<TextBox>(), control => control.Name == "txtLeadLength");
                        Assert.True(input.Focus());
                        input.Text = "8";
                        Assert.True(form.Accept());
                        canvas.SetCommand(new SelectCommand());
                    };
                    await editor.ModifyLeadViaInputDialog(draft).WaitAsync(TimeSpan.FromSeconds(5)).ConfigureAwait(true);

                    Assert.Equal(0, scopeRequests);
                    _ = Assert.IsType<SelectCommand>(canvas.CurrentCommand);
                    Assert.Same(geometry, original.LeadInObject);
                }
                finally
                {
                    owner.Close();
                }
                return true;
            }, CancellationToken.None).ConfigureAwait(true);
        }

        [Fact]
        public async Task CadRotationKeepsItsReferencePointAfterCancellingAngleEntry()
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(async () =>
            {
                CadCanvas canvas = new();
                canvas.Initialize();
                canvas.DirectXCanvas = new CadCanvasControl { CurrentCanvas = canvas };
                UnitPoint pivot = new(20, 20);
                LineTool line = LineTool.GetLine(new LineParameter(pivot, new UnitPoint(60, 20)));
                canvas.DataModel.AddObject(canvas.DataModel.ActiveLayer, line);
                canvas.DataModel.AddObjectToSelectedList(line);
                RotateCadCommand command = new();
                canvas.SetCommand(command);
                command.Execute();
                command.Execute(pivot, CommandEnums.CommandSenderType.MouseDown);

                Window owner = new();
                owner.Show();
                try
                {
                    canvas.PresentPropertyGrid = form =>
                    {
                        owner.Content = form;
                        return Task.CompletedTask;
                    };
                    Assert.False(await command.EnterAngleAsync().ConfigureAwait(true));
                    Assert.Same(command, canvas.CurrentCommand);
                    Assert.Equal(CommandEnums.CommandStatusExtended.Step2, command.CurrentCommandStatusExtended);
                    Assert.Equal(60, line.LineParam.EndPoint.X, 3);
                    Assert.Equal(20, line.LineParam.EndPoint.Y, 3);

                    canvas.PresentPropertyGrid = async form =>
                    {
                        form.UseTouchLayout();
                        owner.Content = form;
                        await Dispatcher.UIThread.InvokeAsync(() => { }, DispatcherPriority.Background);
                        TextBox angle = Assert.Single(form.GetVisualDescendants().OfType<TextBox>());
                        angle.Text = "0";
                        Assert.False(form.Accept());
                        Assert.Equal(60, line.LineParam.EndPoint.X, 3);
                        angle.Text = "90";
                        Assert.True(form.Accept());
                    };
                    Assert.True(await command.EnterAngleAsync().ConfigureAwait(true));
                    _ = Assert.IsType<NoneCommand>(canvas.CurrentCommand);
                    Assert.Equal(pivot, line.LineParam.StartPoint);
                    Assert.Equal(20, line.LineParam.EndPoint.X, 3);
                    Assert.Equal(60, line.LineParam.EndPoint.Y, 3);
                }
                finally
                {
                    owner.Close();
                }
                return true;
            }, CancellationToken.None).ConfigureAwait(true);
        }

        [Fact]
        public async Task RadiusSlotValidationKeepsTheDrawingUnchangedUntilApply()
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(async () =>
            {
                CadCanvas canvas = new();
                canvas.Initialize();
                canvas.DirectXCanvas = new CadCanvasControl { CurrentCanvas = canvas };
                canvas.SetDrawingShape(CommonEnums.EShape.RadiusSlot);
                DrawCommand command = new();
                canvas.SetCommand(command);
                command.Execute();
                RadiusSlotInput? form = null;
                int warnings = 0;
                canvas.PresentRadiusSlotInput = async view =>
                {
                    form = view;
                    TaskCompletionSource finished = new(TaskCreationOptions.RunContinuationsAsynchronously);
                    view.Finished += () => finished.TrySetResult();
                    view.PresentWarning = (_, _) =>
                    {
                        warnings++;
                        return Task.CompletedTask;
                    };
                    await finished.Task.ConfigureAwait(true);
                };

                UnitPoint center = new(20, 30);
                command.Execute(center, CommandEnums.CommandSenderType.MouseDown);
                Assert.NotNull(form);
                form.FindControl<TextBox>("txtOuterRadius")!.Text = "20";
                form.FindControl<TextBox>("txtInnerRadius")!.Text = "30";
                form.FindControl<TextBox>("txtStartAngle")!.Text = "0";
                form.FindControl<TextBox>("txtEndAngle")!.Text = "90";
                form.FindControl<Button>("btnYes")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                Assert.Equal(1, warnings);
                Assert.False(form.Accepted);
                Assert.Empty(canvas.DataModel.DrawingObjects);

                form.FindControl<Button>("btnNo")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                await command.RadiusSlotCompletion.WaitAsync(TimeSpan.FromSeconds(5)).ConfigureAwait(true);
                Assert.Empty(canvas.DataModel.DrawingObjects);

                form = null;
                command.Execute(center, CommandEnums.CommandSenderType.MouseDown);
                Assert.NotNull(form);
                form.FindControl<TextBox>("txtOuterRadius")!.Text = "30";
                form.FindControl<TextBox>("txtInnerRadius")!.Text = "20";
                form.FindControl<TextBox>("txtStartAngle")!.Text = "0";
                form.FindControl<TextBox>("txtEndAngle")!.Text = "90";
                form.FindControl<Button>("btnYes")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                await command.RadiusSlotCompletion.WaitAsync(TimeSpan.FromSeconds(5)).ConfigureAwait(true);
                Assert.True(form.Accepted);
                Assert.Equal(4, canvas.DataModel.DrawingObjects.Count);
                return true;
            }, CancellationToken.None).ConfigureAwait(true);
        }

        [Fact]
        public async Task PreparingADrawingImportWaitsForPlacementOnTheCanvas()
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(async () =>
            {
                CadCanvas canvas = new();
                canvas.Initialize();
                string path = Path.Combine(AppContext.BaseDirectory, "Fixtures", "Cad", "legacy-r12.DXF");
                OpenFileCommand command = new() { CurrentCanvas = canvas };

                Assert.False(await command.PrepareCadImportAsync(null).ConfigureAwait(true));
                Assert.False(command.CaptureSnapPoint);
                Assert.True(await command.PrepareCadImportAsync(path).ConfigureAwait(true));
                Assert.Equal(CommandEnums.CommandStatus.ImportDXFMove, command.CurrentOperationStatus);
                Assert.True(command.CaptureSnapPoint);
                Assert.Empty(canvas.DataModel.DrawingObjects);
                return true;
            }, CancellationToken.None).ConfigureAwait(true);
        }

        /// <summary>Checks that CAM sheet history commands leave the CAD canvas alone.</summary>
        [Fact]
        public void SheetHistoryCommandsRejectCadCanvas()
        {
            CadCanvas canvas = new();
            IUndoRedoBase[] sheetCommands = [new UndoRedoWholeSheet("unused"), new UndoRedoSheetMargin(CommonEnums.MarginType.Left, 0, 4)];

            Assert.All(sheetCommands, command =>
            {
                Assert.False(command.DoUndo(canvas));
                Assert.False(command.DoRedo(canvas));
            });
        }

        /// <summary>Checks that the location action tolerates an editor constructed without text input.</summary>
        [Fact]
        public async Task TextLocationActionHandlesMissingInput()
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(() =>
            {
                UcTextToolsInputDialog dialog = new();
                Button pickLocation = dialog.GetControl<Button>("btnPickLocation");

                Assert.Null(Record.Exception(() => pickLocation.RaiseEvent(new RoutedEventArgs(Button.ClickEvent))));
                return true;
            }, CancellationToken.None).ConfigureAwait(true);
        }

        [Fact]
        public async Task DimensionPropertiesRestoreThePointButtonFocusAfterReturningFromTheCanvas()
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(async () =>
            {
                CadCanvas canvas = new();
                canvas.Initialize();
                HorizontalDimensionTool dimension = new(new HorizontalDimensionParameter(
                    new UnitPoint(0, 20), new UnitPoint(0, 0), new UnitPoint(100, 0), null, null));
                PropertyGridWindow dialog = new(canvas, [dimension]);
                Window owner = new();
                owner.Show();
                try
                {
                    Task original = dialog.ShowDialog(owner);
                    await Dispatcher.UIThread.InvokeAsync(() => { }, DispatcherPriority.Background);
                    Assert.True(dialog.IsActive);
                    Button? pickLocation = dialog.CurrentControl!.FindControl<Button>("BtnThirdPoint");
                    Assert.NotNull(pickLocation);
                    pickLocation.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    Assert.True(dialog.IsHidden);
                    Assert.False(dialog.IsVisible);

                    Task returned = dialog.ShowDialog(owner);
                    await Dispatcher.UIThread.InvokeAsync(() => { }, DispatcherPriority.Background);
                    Assert.Same(pickLocation, dialog.FocusManager?.GetFocusedElement());
                    dialog.KeyPressQwerty(PhysicalKey.Escape, RawInputModifiers.None);
                    await Task.WhenAll(original, returned).WaitAsync(TimeSpan.FromSeconds(5)).ConfigureAwait(true);
                    Assert.False(dialog.IsVisible);
                    Assert.True(owner.IsVisible);
                }
                finally
                {
                    if (dialog.IsVisible || dialog.IsHidden)
                    {
                        dialog.Close();
                    }

                    owner.Close();
                }
                return true;
            }, CancellationToken.None).ConfigureAwait(true);
        }

        [Theory]
        [InlineData(PhysicalKey.Enter, true)]
        [InlineData(PhysicalKey.Escape, false)]
        public async Task CompactLeadWarningReturnsTheKeyboardChoiceToItsOwner(PhysicalKey key, bool accepted)
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(async () =>
            {
                Window owner = new();
                FrmLeadInLeadOutValidationErrorDialog dialog = new() { Width = 344, Height = 312 };
                owner.Show();
                try
                {
                    Task completion = dialog.ShowDialog(owner);
                    dialog.KeyPressQwerty(key, RawInputModifiers.None);
                    await completion.WaitAsync(TimeSpan.FromSeconds(5)).ConfigureAwait(true);
                    Assert.Equal(accepted, dialog.IsOkClicked);
                    Assert.True(owner.IsVisible);
                }
                finally
                {
                    if (dialog.IsVisible)
                    {
                        dialog.Close();
                    }

                    owner.Close();
                }
                return true;
            }, CancellationToken.None).ConfigureAwait(true);
        }

        [Fact]
        public async Task SavingWithoutARemnantReportsTheErrorThroughTheWorkspace()
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(async () =>
            {
                CamCanvas canvas = new();
                canvas.Initialize();
                RemnantCommand command = new(CommandEnums.CommandType.RemnantSave) { CurrentCanvas = canvas };
                int messages = 0;
                canvas.PresentCommandDialog = (message, title, buttons, icon) =>
                {
                    Assert.Equal(CommonFunction.GetUIMessage("REMNANT_IS_REQUIRED"), message);
                    Assert.Equal(CommonFunction.GetUIMessage("ERROR"), title);
                    Assert.Equal(CommonEnums.MessageBoxButtons.Ok, buttons);
                    Assert.Equal(CommonEnums.MessageBoxIcon.Error, icon);
                    messages++;
                    return Task.FromResult(CommonEnums.MessageBoxResult.Ok);
                };
                canvas.PresentRemnantSavePreview = _ => throw new InvalidOperationException("No remnant is available to preview.");

                await command.ExecuteAsync().ConfigureAwait(true);

                Assert.Equal(1, messages);
                return true;
            }, CancellationToken.None).ConfigureAwait(true);
        }

        [Fact]
        public async Task CancellingAnObstructedPartConnectionKeepsTheThreePartsAndClearsTheGuides()
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(async () =>
            {
                CamCanvas canvas = new();
                canvas.Initialize();
                canvas.DirectXCanvas = new CamCanvasControl { CurrentCanvas = canvas };
                CAMShapeTool left = AddPart(50, 50, 80, 90);
                CAMShapeTool middle = AddPart(167, 35, 60, 135);
                CAMShapeTool right = AddPart(280, 50, 80, 90);
                ConnectPartsManuallyCommand command = new() { LineOffset = 2 };
                canvas.SetCommand(command);
                command.Execute();
                TaskCompletionSource<CommonEnums.MessageBoxResult> response = new(TaskCreationOptions.RunContinuationsAsynchronously);
                int shown = 0;
                canvas.PresentCommandDialog = (_, _, buttons, icon) =>
                {
                    Assert.Equal(CommonEnums.MessageBoxButtons.YesNoCancel, buttons);
                    Assert.Equal(CommonEnums.MessageBoxIcon.Warning, icon);
                    shown++;
                    return response.Task;
                };

                await command.ExecuteAsync(new UnitPoint(127, 95), CommandEnums.CommandSenderType.MouseDown).ConfigureAwait(true);
                Assert.Equal(CommandEnums.CommandStatusExtended.Step3, command.CurrentCommandStatusExtended);
                Task pendingConnection = command.ExecuteAsync(new UnitPoint(282, 95), CommandEnums.CommandSenderType.MouseDown);
                Assert.Equal(1, shown);
                Assert.Equal(3, canvas.DataModel.ActiveLayer.Objects.Count());
                await command.ExecuteAsync(new UnitPoint(170, 90), CommandEnums.CommandSenderType.MouseDown).ConfigureAwait(true);
                Assert.Equal(1, shown);

                response.SetResult(CommonEnums.MessageBoxResult.Cancel);
                await pendingConnection.WaitAsync(TimeSpan.FromSeconds(5)).ConfigureAwait(true);
                Assert.Equal(CommandEnums.CommandStatusExtended.Step1, command.CurrentCommandStatusExtended);
                Assert.Empty(canvas.DataModel.BackgroundLayer.Objects);
                Assert.Equal([left, middle, right], canvas.DataModel.ActiveLayer.Objects);
                return true;

                CAMShapeTool AddPart(double x, double y, double width, double height)
                {
                    UnitPoint start = new(x, y);
                    UnitPoint topLeft = new(x, y + height);
                    UnitPoint topRight = new(x + width, y + height);
                    UnitPoint bottomRight = new(x + width, y);
                    CAMShapeTool? shape = CAMShapeTool.CreateCAMShape([
                        LineTool.GetLine(new LineParameter(start, topLeft)),
                        LineTool.GetLine(new LineParameter(topLeft, topRight)),
                        LineTool.GetLine(new LineParameter(topRight, bottomRight)),
                        LineTool.GetLine(new LineParameter(bottomRight, start))]);
                    Assert.NotNull(shape);
                    shape.UniqueID = IDrawObject.GenerateNewID("UID");
                    canvas.DataModel.AddObject(shape);
                    return shape;
                }
            }, CancellationToken.None).ConfigureAwait(true);
        }

        [Fact]
        public async Task DeletingTwoConnectionsRemovesTheLeadForEachJoinedPart()
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(() =>
            {
                CamCanvas canvas = new();
                canvas.Initialize();
                canvas.DirectXCanvas = new CamCanvasControl { CurrentCanvas = canvas };
                CAMShapeTool first = AddConnectedPart(50, "first-group.CCA");
                CAMShapeTool second = AddConnectedPart(150, "second-group.CCA");
                Assert.Equal(3, canvas.ToolPath.Count);

                DeletePartConnectionAllCommand command = new();
                canvas.SetCommand(command);
                command.Execute();

                _ = Assert.IsType<OriginLeadPoint>(Assert.Single(canvas.ToolPath));
                Assert.DoesNotContain(first, canvas.DataModel.ActiveLayer.Objects);
                Assert.DoesNotContain(second, canvas.DataModel.ActiveLayer.Objects);
                Assert.Equal(4, canvas.DataModel.ActiveLayer.Objects.Count());
                return true;

                CAMShapeTool AddConnectedPart(double x, string data)
                {
                    CAMShapeTool part = MakeCircle(x, 20);
                    part.Data = data;
                    ConnectionData connection = new()
                    {
                        ConnectionLine1 = LineTool.GetLine(new LineParameter(new UnitPoint(x, 40), new UnitPoint(x + 1, 40))),
                        ConnectionLine2 = LineTool.GetLine(new LineParameter(new UnitPoint(x, 42), new UnitPoint(x + 1, 42))),
                        ParticipantCamShapes = [MakeCircle(x - 7, 5), MakeCircle(x + 7, 5)]
                    };
                    part.CAMShapeParam.ConnectionDataContainer = new ConnectionDataContainer([connection]);
                    canvas.PartsCollection.Add(new ConnectedPartInfo(part, [], connection.ParticipantCamShapes,
                        [connection.ConnectionLine1, connection.ConnectionLine2]));
                    canvas.DataModel.AddObject(part);
                    canvas.DataModel.AddObjectToSelectedList(part);
                    canvas.ToolPath.Add(new OuterCloseShapeLeadPoint
                    {
                        CamShape = part,
                        OriginalDrawObject = part.CAMShapeParam.RequireClosedShapeOuterLayer()
                    });
                    return part;
                }

                static CAMShapeTool MakeCircle(double x, double radius)
                {
                    CircleTool circle = CircleTool.GetCircle(new CircleParameter(new UnitPoint(x, 50), radius));
                    CAMShapeTool part = CAMShapeTool.CreateDirectCAMShape(CloseShapeTool.CreateCloseShapeFromShapes([circle])!);
                    part.UniqueID = IDrawObject.GenerateNewID("UID");
                    return part;
                }
            }, TestContext.Current.CancellationToken).ConfigureAwait(true);
        }

        [Fact]
        public async Task FullBevelPreviewTriangulatesThePlacedPlateAndItsHole()
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            CancellationToken token = TestContext.Current.CancellationToken;
            _ = await session.Dispatch(() =>
            {
                string fixture = Path.Combine(AppContext.BaseDirectory, "Fixtures", "Cad", "contours.NEST");
                Assert.True(SheetHelper.LoadSheet(fixture, out SheetInfo? sheet));
                CamCanvas canvas = new();
                canvas.Initialize();
                canvas.DirectXCanvas = new CamCanvasControl { CurrentCanvas = canvas };
                SheetHelper.LoadCanvasFromSheetInfo(sheet, canvas);
                CAMShapeTool part = Assert.IsType<CAMShapeTool>(Assert.Single(canvas.DataModel.ActiveDrawingObjects));

                try
                {
                    Preview3DBevelHelper.Initialize3DPreview(canvas, part, 2, 0.5, []);
                    IReadOnlyList<SceneMesh>? initialMeshes = Preview3DBevelHelper.Get3DMeshGeometries();
                    Assert.NotNull(initialMeshes);
                    Assert.Equal(4, initialMeshes.Count);
                    Assert.All(initialMeshes, mesh => Assert.NotEmpty(mesh.Triangles));
                    Preview3DBevelHelper.GeneratePreviewDataOnDemand(new BevelVGroove
                    {
                        TopAngle = 30,
                        TopHeight = 0.2,
                        SideHeight = 0.3,
                        AppliedOn = 2
                    });
                    IReadOnlyList<SceneMesh>? beveledMeshes = Preview3DBevelHelper.Get3DMeshGeometries();
                    Assert.NotNull(beveledMeshes);
                    Assert.Equal(4, beveledMeshes.Count);
                    Assert.All(beveledMeshes, mesh => Assert.NotEmpty(mesh.Triangles));
                }
                finally
                {
                    Preview3DBevelHelper.Dispose();
                }
                return true;
            }, token).ConfigureAwait(true);
        }

        [Fact]
        public async Task BevelScopeReadsTheSelectedPartAfterTheDialogCompletes()
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            CancellationToken token = TestContext.Current.CancellationToken;
            _ = await session.Dispatch(async () =>
            {
                CamCanvas canvas = new()
                {
                    PresentPartScope = async form =>
                    {
                        FrmPartsSelectionDialog dialog = new(form);
                        dialog.Show();
                        try
                        {
                            await Task.Yield();
                            form.Selection = CommonEnums.ApplyOperationMode.SamePositionParts;
                            Button? apply = form.FindControl<Button>("btnApply");
                            Assert.NotNull(apply);
                            apply.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                        }
                        finally
                        {
                            if (dialog.IsVisible)
                            {
                                dialog.Close();
                            }
                        }
                    }
                };

                CommonEnums.ApplyOperationMode result = await canvas.SelectPartScope(
                    CommonEnums.ApplyOperationMode.Cancel, BevelScopePreview.Operation.AllEdges).ConfigureAwait(true);

                Assert.Equal(CommonEnums.ApplyOperationMode.SamePositionParts, result);
                return true;
            }, token).ConfigureAwait(true);
        }

        [Fact]
        public async Task CancellingFullBevelRestoresTheSelectCommandAfterTheDialogCompletes()
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            CancellationToken token = TestContext.Current.CancellationToken;
            _ = await session.Dispatch(async () =>
            {
                CamCanvas canvas = new();
                canvas.Initialize();
                canvas.DirectXCanvas = new CamCanvasControl { CurrentCanvas = canvas };
                CAMShapeTool? part = CAMShapeTool.CreateCAMShape([
                    CircleTool.GetCircle(new CircleParameter(new UnitPoint(80, 80), 30))]);
                Assert.NotNull(part);
                canvas.DataModel.AddObject(part);
                canvas.DataModel.AddObjectToSelectedList(part);
                BevelCommand command = new();
                canvas.SetCommand(command);

                TaskCompletionSource dismissed = new(TaskCreationOptions.RunContinuationsAsynchronously);
                canvas.PresentBevelInput = _ => dismissed.Task;
                Task pending = command.ApplyBevel();
                Assert.False(pending.IsCompleted);
                dismissed.SetResult();
                await pending.WaitAsync(token).ConfigureAwait(true);

                _ = Assert.IsType<SelectCommand>(canvas.CurrentCommand);
                Assert.Same(part, Assert.Single(canvas.DataModel.ActiveDrawingObjects));
                Assert.False(part.NeedToPreviewBevel);
                return true;
            }, token).ConfigureAwait(true);
        }

        [Fact]
        public async Task BevelHistoryRestoresSideGeometryAndAllowsAContourOnlyEntry()
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(() =>
            {
                CamCanvas canvas = new();
                canvas.Initialize();
                canvas.DirectXCanvas = new CamCanvasControl { CurrentCanvas = canvas };
                CAMShapeTool? part = CAMShapeTool.CreateCAMShape([
                    LineTool.GetLine(new LineParameter(new UnitPoint(0, 0), new UnitPoint(50, 0))),
                    LineTool.GetLine(new LineParameter(new UnitPoint(50, 0), new UnitPoint(50, 40))),
                    LineTool.GetLine(new LineParameter(new UnitPoint(50, 40), new UnitPoint(0, 40))),
                    LineTool.GetLine(new LineParameter(new UnitPoint(0, 40), new UnitPoint(0, 0)))]);
                Assert.NotNull(part);
                part.UniqueID = IDrawObject.GenerateNewID("UID");
                canvas.DataModel.AddObject(part);
                CloseShapeTool contour = part.CAMShapeParam.RequireClosedShapeOuterLayer();
                List<IDrawObject> sideBefore = contour.CloseShapeParam.DrawingObjects;
                List<IDrawObject> sideAfter = [.. sideBefore];
                contour.CloseShapeParam.DrawingObjects = sideAfter;

                UndoRedoBevelContourOffset geometryEntry = new(part.UniqueID, contour.Id, null, null, sideBefore);
                Assert.True(geometryEntry.DoUndo(canvas));
                Assert.Same(sideBefore, contour.CloseShapeParam.DrawingObjects);
                Assert.True(geometryEntry.DoRedo(canvas));
                Assert.Same(sideAfter, contour.CloseShapeParam.DrawingObjects);

                UndoRedoBevelContourOffset contourEntry = new(part.UniqueID, contour.Id, null, null, null);
                Assert.True(contourEntry.DoUndo(canvas));
                Assert.True(contourEntry.DoRedo(canvas));
                Assert.Same(sideAfter, contour.CloseShapeParam.DrawingObjects);
                return true;
            }, CancellationToken.None).ConfigureAwait(true);
        }

        /// <summary>Checks that the micro-joint command ignores pointer input outside CAM.</summary>
        [Fact]
        public async Task MicroJointIgnoresClicksOnCadCanvas()
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(() =>
            {
                CadCanvas canvas = new();
                canvas.Initialize();
                MicroJointCommand command = new() { CurrentCanvas = canvas };

                command.Execute(new UnitPoint(10, 10), [], CommandEnums.CommandSenderType.MouseUp);

                Assert.Empty(canvas.DataModel.ActiveDrawingObjects);
                Assert.False(canvas.DataModel.UndoRedoBuffer.CanUndo);
                return true;
            }, CancellationToken.None).ConfigureAwait(true);
        }

        [Fact]
        public async Task MicroJointWithAnExistingLeadWarnsAndKeepsTheToolPath()
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(() =>
            {
                CamCanvas canvas = new();
                canvas.Initialize();
                canvas.DirectXCanvas = new CamCanvasControl { CurrentCanvas = canvas };
                CAMShapeTool? part = CAMShapeTool.CreateCAMShape([CircleTool.GetCircle(new CircleParameter(new UnitPoint(80, 80), 30))]);
                Assert.NotNull(part);
                canvas.DataModel.AddObject(part);
                CloseShapeTool contour = part.CAMShapeParam.RequireClosedShapeOuterLayer();
                OuterCloseShapeLeadPoint lead = new() { OriginalDrawObject = contour, CamShape = part };
                canvas.ToolPath.Add(lead);
                canvas.DataModel.UndoRedoBuffer.Clear();
                int warnings = 0;
                canvas.PresentCommandDialog = (message, _, buttons, icon) =>
                {
                    Assert.Equal(CommonFunction.GetUIMessage("DELETE_LEAD_TO_PERFORM_THIS_OPERATION"), message);
                    Assert.Equal(CommonEnums.MessageBoxButtons.Ok, buttons);
                    Assert.Equal(CommonEnums.MessageBoxIcon.Information, icon);
                    warnings++;
                    return Task.FromResult(CommonEnums.MessageBoxResult.Ok);
                };
                MicroJointCommand command = new();
                canvas.SetCommand(command);
                command.Execute(new UnitPoint(110, 80), [part], CommandEnums.CommandSenderType.MouseUp);
                Assert.Equal(1, warnings);
                Assert.Same(lead, canvas.ToolPath.FindLeadPoint(contour));
                Assert.Same(command, canvas.CurrentCommand);
                Assert.False(canvas.DataModel.UndoRedoBuffer.CanUndo);
                return true;
            }, CancellationToken.None).ConfigureAwait(true);
        }

        [Theory]
        [InlineData(CommonEnums.MessageBoxResult.Yes)]
        [InlineData(CommonEnums.MessageBoxResult.No)]
        internal async Task ExplodingCommonCutWaitsForConfirmation(CommonEnums.MessageBoxResult answer)
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(async () =>
            {
                CamCanvas canvas = new();
                canvas.Initialize();
                canvas.DirectXCanvas = new CamCanvasControl { CurrentCanvas = canvas };
                CAMShapeTool? part = CAMShapeTool.CreateCAMShape([CircleTool.GetCircle(new CircleParameter(new UnitPoint(80, 80), 30))]);
                Assert.NotNull(part);
                part.CommoncutGroupId = 3;
                canvas.DataModel.AddObject(part);
                canvas.DataModel.AddObjectToSelectedList(part);
                canvas.DataModel.UndoRedoBuffer.Clear();
                IDrawObject edge = Assert.Single(part.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects);
                edge.OperationMode.Mode = CommonEnums.EOperationMode.CommonCutConsider;
                TaskCompletionSource<CommonEnums.MessageBoxResult> choice = new(TaskCreationOptions.RunContinuationsAsynchronously);
                canvas.PresentCommandDialog = (_, _, buttons, _) =>
                {
                    Assert.Equal(CommonEnums.MessageBoxButtons.YesNo, buttons);
                    return choice.Task;
                };
                CommonCutBySelectionCommand command = new();
                canvas.SetCommand(command);
                Task operation = command.ExplodeSelectedCommoncutShapesAsync();
                Assert.False(operation.IsCompleted);
                Assert.Equal(3, part.CommoncutGroupId);
                Assert.False(canvas.DataModel.UndoRedoBuffer.IsCommandBunchStarted);
                choice.SetResult(answer);
                await operation.WaitAsync(TimeSpan.FromSeconds(5)).ConfigureAwait(true);

                bool accepted = answer == CommonEnums.MessageBoxResult.Yes;
                Assert.Equal(accepted ? CommonConstants.DefaultCommonCutGroupId : 3, part.CommoncutGroupId);
                Assert.Equal(accepted ? CommonEnums.EOperationMode.Cutting : CommonEnums.EOperationMode.CommonCutConsider, edge.OperationMode.Mode);
                Assert.Equal(accepted, canvas.DataModel.UndoRedoBuffer.CanUndo);
                return true;
            }, CancellationToken.None).ConfigureAwait(true);
        }

        [Fact]
        public async Task CommonCutGuideIgnoresNonPartsAndClearsThePreviousDestination()
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(() =>
            {
                CamCanvas canvas = new() { Width = 400, Height = 320 };
                canvas.Initialize();
                canvas.DirectXCanvas = new CamCanvasControl { CurrentCanvas = canvas };
                CAMShapeTool source = AddPart(40);
                CAMShapeTool target = AddPart(125);
                canvas.DataModel.AddObject(LineTool.GetLine(new LineParameter(new UnitPoint(110, 60), new UnitPoint(110, 80))));

                try
                {
                    CommonCutGuideHelper.Initialize(canvas, [source], new UnitPoint(80, 70));
                    CommonCutCombination? candidate = CommonCutGuideHelper.GetCommonCutGuide(canvas, new UnitPoint(99.999, 70));
                    Assert.NotNull(candidate);
                    Assert.Same(source, candidate.SelectedCamShape);
                    Assert.Same(target, candidate.DestinationCamShape);
                    Assert.NotNull(candidate.SelectedLine);
                    Assert.NotNull(candidate.DestinationLine);
                    Assert.True(GuideTool.IsExistOnCanvas(canvas, CommonEnums.EShape.CommonCutGuide));

                    candidate = CommonCutGuideHelper.GetCommonCutGuide(canvas, new UnitPoint(280, 250));
                    Assert.NotNull(candidate);
                    Assert.Null(candidate.SelectedLine);
                    Assert.Null(candidate.DestinationCamShape);
                    Assert.Null(candidate.DestinationLine);
                    Assert.False(GuideTool.IsExistOnCanvas(canvas, CommonEnums.EShape.CommonCutGuide));
                }
                finally
                {
                    CommonCutGuideHelper.Reset();
                }
                return true;

                CAMShapeTool AddPart(double x)
                {
                    UnitPoint first = new(x, 40);
                    UnitPoint second = new(x, 100);
                    UnitPoint third = new(x + 60, 100);
                    UnitPoint fourth = new(x + 60, 40);
                    CAMShapeTool? part = CAMShapeTool.CreateCAMShape([
                        LineTool.GetLine(new LineParameter(first, second)),
                        LineTool.GetLine(new LineParameter(second, third)),
                        LineTool.GetLine(new LineParameter(third, fourth)),
                        LineTool.GetLine(new LineParameter(fourth, first))]);
                    Assert.NotNull(part);
                    part.UniqueID = IDrawObject.GenerateNewID("UID");
                    canvas.DataModel.AddObject(part);
                    return part;
                }
            }, CancellationToken.None).ConfigureAwait(true);
        }

        [Fact]
        public async Task CommonCutLeadPatternKeepsOnlyGuidesForTheCurrentSelection()
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(() =>
            {
                CamCanvas canvas = new();
                canvas.Initialize();
                canvas.DirectXCanvas = new CamCanvasControl { CurrentCanvas = canvas };
                UnitPoint bottomLeft = new(40, 40);
                UnitPoint topLeft = new(40, 100);
                UnitPoint topRight = new(100, 100);
                UnitPoint bottomRight = new(100, 40);
                CAMShapeTool? part = CAMShapeTool.CreateCAMShape([
                    LineTool.GetLine(new LineParameter(bottomLeft, topLeft)),
                    LineTool.GetLine(new LineParameter(topLeft, topRight)),
                    LineTool.GetLine(new LineParameter(topRight, bottomRight)),
                    LineTool.GetLine(new LineParameter(bottomRight, bottomLeft))]);
                Assert.NotNull(part);
                part.CommoncutGroupId = 37;
                part.UniqueID = IDrawObject.GenerateNewID("UID");
                canvas.DataModel.AddObject(part);
                List<IDrawObject> edges = part.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects;
                LineTool leftEdge = Assert.Single(edges.OfType<LineTool>(), edge =>
                    edge.LineParam.StartPoint.X == bottomLeft.X && edge.LineParam.EndPoint.X == bottomLeft.X);
                foreach (IDrawObject edge in edges.Where(edge => edge != leftEdge))
                {
                    edge.OperationMode.Mode = CommonEnums.EOperationMode.CommoncutIgnore;
                }

                CommonCutLeadPatternSelectionCommand command = new();
                CommonCutLeadPatternSelectionHelper.ClearCommonCutPattern();
                canvas.SetCommand(command);
                const CommandEnums.CommandSenderType click = CommandEnums.CommandSenderType.MouseUp;
                UnitPoint inside = new(70, 70);
                UnitPoint nearEdge = new(40.001, 70);
                try
                {
                    command.Execute(inside, [part, leftEdge], click);
                    Assert.Equal(CommandEnums.CommandStatusExtended.Step1, command.CurrentCommandStatusExtended);

                    command.Execute(inside, [part], click);
                    command.Execute(nearEdge, [part], click);
                    Assert.Equal(CommandEnums.CommandStatusExtended.Step3, command.CurrentCommandStatusExtended);
                    Assert.Equal(2, canvas.DataModel.InformerLayer.Objects.OfType<GuideTool>().Count());

                    command.Execute(new UnitPoint(140, 130), [leftEdge], click);
                    Assert.Equal(CommandEnums.CommandStatusExtended.Step1, command.CurrentCommandStatusExtended);
                    Assert.Empty(canvas.DataModel.InformerLayer.Objects.OfType<GuideTool>());

                    command.Execute(inside, [part], click);
                    command.Execute(nearEdge, [part], click);
                    GuideTool arrow = canvas.DataModel.InformerLayer.Objects.OfType<GuideTool>().First();
                    RectangleF bounds = arrow.GetRectangle();
                    command.Execute(new UnitPoint(bounds.X + (bounds.Width / 2f), bounds.Y + (bounds.Height / 2f)), [], click);

                    Assert.Equal(CommandEnums.CommandStatusExtended.Step2, command.CurrentCommandStatusExtended);
                    Assert.True(CommonCutLeadPatternSelectionHelper.IsPatternExist([part]));
                    GuideTool direction = Assert.Single(canvas.DataModel.InformerLayer.Objects.OfType<GuideTool>());
                    Assert.Equal(CommonEnums.EShape.CommonCutLeadDirectionGuide, direction.ObjectType);

                    canvas.DataModel.AddObjectToSelectedList(part);
                    CommonCutLeadPatternRemoveCommand removal = new(removePattern: false);
                    canvas.SetCommand(removal);
                    removal.Execute();
                    removal.Execute(nearEdge, [part], click);

                    Assert.False(CommonCutLeadPatternSelectionHelper.IsPatternExist([part]));
                    Assert.Empty(canvas.DataModel.InformerLayer.Objects.OfType<GuideTool>());
                }
                finally
                {
                    command.Cancel();
                    CommonCutLeadPatternSelectionHelper.ClearCommonCutPattern();
                }
                return true;
            }, CancellationToken.None).ConfigureAwait(true);
        }

        [Fact]
        public async Task RemnantPreviewSelectsTheSameRegionAfterResizeAndEscapeDiscardsTheDraft()
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(async () =>
            {
                StockUsedSheetInfo remnant = new()
                {
                    Width = 100,
                    Height = 100,
                    RemainingSheetBoundingBox = new RectangleF(450, 200, 100, 100),
                    UsedPortionInfo = StockUsedPortionInfo.CreateNew([], []),
                };
                FrmStockSheetSaveDialogNew dialog = new(new StockHelper.RemnantPreview
                {
                    SheetRectangle = new RectangleF(0, 0, 1000, 500),
                    LatestStockUsedSheetInfos = [remnant],
                })
                { Width = 344, Height = 500 };
                Window owner = new();
                TaskCompletionSource loaded = new(TaskCreationOptions.RunContinuationsAsynchronously);
                dialog.Loaded += (_, _) => loaded.SetResult();
                int saveCount = 0;
                dialog.SaveSheetStockDelegate = (stock, _) =>
                {
                    Assert.Equal("saved", stock.Code);
                    Assert.Equal(100, stock.Width);
                    saveCount++;
                    return true;
                };
                owner.Show();
                try
                {
                    Task completion = dialog.ShowDialog(owner);
                    await loaded.Task.WaitAsync(TimeSpan.FromSeconds(5)).ConfigureAwait(true);
                    RemnantSavePreview preview = Assert.IsType<RemnantSavePreview>(dialog.Content);
                    Grid? viewport = preview.FindControl<Grid>("previewViewport");
                    Grid? editorPanel = preview.FindControl<Grid>("pnlSaveDialog");
                    Assert.NotNull(preview.FindControl<Image>("previewCamCanvas")!.Source);
                    ClickPreview(new Point(5, 5));
                    Assert.False(editorPanel!.IsVisible);

                    ClickPreview(new Rect(viewport!.Bounds.Size).Center);
                    UcStockSheetSaveDialog editor = Assert.IsType<UcStockSheetSaveDialog>(Assert.Single(editorPanel.Children));
                    editor.FindControl<TextBox>("txtSheetCode")!.Text = "discarded";
                    dialog.KeyPressQwerty(PhysicalKey.Escape, RawInputModifiers.None);
                    Assert.False(editorPanel.IsVisible);
                    Assert.Equal(0, saveCount);

                    dialog.Width = 624;
                    dialog.Height = 312;
                    dialog.UpdateLayout();
                    await Dispatcher.UIThread.InvokeAsync(() => { }, DispatcherPriority.Background);
                    ClickPreview(new Rect(viewport.Bounds.Size).Center);
                    editor = Assert.IsType<UcStockSheetSaveDialog>(Assert.Single(editorPanel.Children));
                    TextBox? code = editor.FindControl<TextBox>("txtSheetCode");
                    Assert.True(string.IsNullOrEmpty(code!.Text));
                    code.Text = "saved";
                    editor.FindControl<Button>("btnOK")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    Assert.Equal(1, saveCount);
                    Assert.False(editorPanel.IsVisible);
                    Assert.True(dialog.IsVisible);
                    dialog.Close();
                    await completion.WaitAsync(TimeSpan.FromSeconds(5)).ConfigureAwait(true);
                    Assert.True(owner.IsVisible);

                    void ClickPreview(Point position)
                    {
                        Point target = viewport!.TranslatePoint(position, dialog)!.Value;
                        dialog.MouseDown(target, MouseButton.Left);
                        dialog.MouseUp(target, MouseButton.Left);
                    }
                }
                finally
                {
                    if (dialog.IsVisible)
                    {
                        dialog.Close();
                    }

                    owner.Close();
                }
                return true;
            }, CancellationToken.None).ConfigureAwait(true);
        }

        [Fact]
        public async Task NewSheetRejectsInvalidLengthAndAcceptsCorrectedLengthAfterResize()
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(async () =>
            {
                NewSheetInputParam sheet = new() { Width = 3000, Height = 1500 };
                DrawingInputWindow dialog = new(sheet, false, true);
                Window owner = new();
                owner.Show();

                try
                {
                    Task completion = dialog.ShowDialog(owner);
                    TextBox length = dialog.GetVisualDescendants().OfType<TextBox>().First();
                    Button? ok = ((DrawingInputForm)dialog.Content!).FindControl<Button>("btnOk");
                    length.Text = "0";
                    ok!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    Assert.True(dialog.IsVisible);
                    Assert.False(dialog.Accepted);
                    Assert.Contains("invalid", length.Classes);

                    dialog.Width = 320;
                    dialog.MaxHeight = 200;
                    dialog.UpdateLayout();
                    Assert.Equal("0", length.Text);
                    Assert.Same(length, dialog.FocusManager?.GetFocusedElement());

                    length.Text = "2400";
                    ok.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    await completion.WaitAsync(TimeSpan.FromSeconds(5)).ConfigureAwait(true);
                    Assert.True(dialog.Accepted);
                    Assert.Equal(2400, sheet.Width);
                    Assert.Equal(1500, sheet.Height);
                }
                finally
                {
                    if (dialog.IsVisible)
                    {
                        dialog.Close();
                    }

                    owner.Close();
                }
                return true;
            }, CancellationToken.None).ConfigureAwait(true);
        }

        [Theory]
        [InlineData(true, 160)]
        [InlineData(false, 100)]
        public async Task HostedRectanglePropertiesOnlyUpdateGeometryOnConfirmation(bool accept, double expectedLength)
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(async () =>
            {
                CadCanvas canvas = new();
                canvas.Initialize();
                canvas.DirectXCanvas = new CadCanvasControl { CurrentCanvas = canvas };
                RectangleTool rectangle = RectangleTool.GetRectangle(new RectangleParameter(new UnitPoint(10, 60), 100, 50));
                canvas.DataModel.AddObject(rectangle);
                Window window = new() { Width = 360, Height = 640 };
                window.Show();
                try
                {
                    canvas.PresentProperties = form =>
                    {
                        window.Content = form;
                        form.Init();
                        window.UpdateLayout();
                        TextBox? length = form.CurrentControl!.FindControl<TextBox>("txtWidth");
                        Assert.True(length!.Focus());
                        length.SetCurrentValue(TextBox.TextProperty, "160");

                        window.Width = 640;
                        window.Height = 360;
                        window.UpdateLayout();
                        Assert.Equal("160", length.Text);
                        Control? buttons = form.FindControl<Control>("ucButtonsControl");
                        Button? action = buttons!.FindControl<Button>(accept ? "btnOk" : "btnCancel");
                        action!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                        return Task.CompletedTask;
                    };

                    await new PropertyCommand(canvas).UpdateProperties(canvas, [rectangle]).ConfigureAwait(true);
                    Assert.Equal(expectedLength, rectangle.RectangleParam.Width);
                    Assert.Equal(50, rectangle.RectangleParam.Height);
                    Assert.True(window.IsVisible);
                }
                finally
                {
                    window.Close();
                }
                return true;
            }, CancellationToken.None).ConfigureAwait(true);
        }

        [Theory]
        [InlineData(false, false, true, CommonEnums.SheetOperationMode.All)]
        [InlineData(true, false, true, CommonEnums.SheetOperationMode.Selected)]
        [InlineData(false, true, true, CommonEnums.SheetOperationMode.Selected)]
        [InlineData(false, true, false, CommonEnums.SheetOperationMode.Cancel)]
        internal async Task ToolPathScopeRetainsTheChoiceAcrossResizeAndLeavesItsHostOpen(
            bool marking, bool selectFirst, bool apply, CommonEnums.SheetOperationMode expected)
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(() =>
            {
                ToolPathScope scope = new(marking);
                Window host = new() { Width = 360, Height = 640, Content = scope };
                int completions = 0;
                scope.Finished += () => completions++;
                host.Show();

                try
                {
                    RadioButton? firstChoice = scope.FindControl<RadioButton>("rbtnApplyForThisSheetOnly");
                    if (selectFirst)
                    {
                        firstChoice!.IsChecked = true;
                    }

                    host.Width = 640;
                    host.Height = 360;
                    host.UpdateLayout();
                    Assert.Equal(marking || selectFirst, firstChoice!.IsChecked);
                    Assert.Equal(CommonEnums.SheetOperationMode.Cancel, scope.Selection);

                    Button? action = scope.FindControl<Button>(apply ? "btnApply" : "btnCancel");
                    action!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    Assert.Equal(expected, scope.Selection);
                    Assert.Equal(1, completions);
                    Assert.True(host.IsVisible);
                }
                finally
                {
                    host.Close();
                }
                return true;
            }, CancellationToken.None).ConfigureAwait(true);
        }

        [Theory]
        [InlineData(CommonEnums.ApplyOperationMode.OnlyCurrentPart, true, CommonEnums.ApplyOperationMode.OnlyCurrentPart)]
        [InlineData(CommonEnums.ApplyOperationMode.SamePositionParts, true, CommonEnums.ApplyOperationMode.SamePositionParts)]
        [InlineData(CommonEnums.ApplyOperationMode.AllIdenticalParts, true, CommonEnums.ApplyOperationMode.AllIdenticalParts)]
        [InlineData(CommonEnums.ApplyOperationMode.AllIdenticalParts, false, CommonEnums.ApplyOperationMode.Cancel)]
        internal async Task PartScopeReturnsOnlyTheConfirmedChoiceAfterResize(CommonEnums.ApplyOperationMode choice, bool apply,
            CommonEnums.ApplyOperationMode expected)
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(() =>
            {
                PartScopeSelection scope = new(CommonEnums.ApplyOperationMode.Cancel);
                scope.UseTouchLayout();
                Window host = new() { Width = 360, Height = 640, Content = scope };
                int completions = 0;
                scope.Finished += () => completions++;
                host.Show();
                try
                {
                    Assert.Equal(CommonEnums.ApplyOperationMode.OnlyCurrentPart, scope.Selection);
                    scope.Selection = choice;
                    host.Width = 640;
                    host.Height = 360;
                    host.UpdateLayout();
                    Assert.Equal(choice, scope.Selection);
                    Assert.Equal(CommonEnums.ApplyOperationMode.Cancel, scope.Result);

                    Button? action = scope.FindControl<Button>(apply ? "btnApply" : "btnCancel");
                    action!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    scope.FindControl<Button>("btnApply")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    Assert.Equal(expected, scope.Result);
                    Assert.Equal(1, completions);
                    Assert.True(host.IsVisible);
                }
                finally
                {
                    host.Close();
                }
                return true;
            }, CancellationToken.None).ConfigureAwait(true);
        }

        [Theory]
        [InlineData(0, (int)BevelScopePreview.Operation.RemoveTop)]
        [InlineData(2, (int)BevelScopePreview.Operation.RemoveBottom)]
        [InlineData(3, (int)BevelScopePreview.Operation.RemoveAll)]
        public async Task BevelRemovalScopeCancellationKeepsTheSelectedType(int removalType, int preview)
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(async () =>
            {
                DeleteBevelInput form = new(removalType);
                int completions = 0;
                form.Finished += () => completions++;
                form.SelectScope = operation =>
                {
                    Assert.Equal((BevelScopePreview.Operation)preview, operation);
                    return Task.FromResult(CommonEnums.ApplyOperationMode.Cancel);
                };

                await form.Confirm().ConfigureAwait(true);
                Assert.Equal(CommonEnums.ApplyOperationMode.Cancel, form.Result);
                Assert.Equal(removalType, form.RemovalType);
                Assert.Equal(0, completions);

                form.SelectScope = operation =>
                {
                    Assert.Equal((BevelScopePreview.Operation)preview, operation);
                    return Task.FromResult(CommonEnums.ApplyOperationMode.OnlyCurrentPart);
                };
                await form.Confirm().ConfigureAwait(true);
                await form.Confirm().ConfigureAwait(true);
                Assert.Equal(CommonEnums.ApplyOperationMode.OnlyCurrentPart, form.Result);
                Assert.Equal(1, completions);
                return true;
            }, CancellationToken.None).ConfigureAwait(true);
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public async Task CamContourWarningReturnsTheEditChoiceWithoutClosingItsHost(bool edit)
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(() =>
            {
                CamShapeError warning = new();
                warning.Classes.Add("touch");
                Window host = new() { Width = 360, Height = 640, Content = warning };
                int completions = 0;
                warning.Finished += () => completions++;
                host.Show();

                try
                {
                    host.Width = 640;
                    host.Height = 360;
                    host.UpdateLayout();
                    Assert.False(warning.EditInCad);
                    Button? action = warning.FindControl<Button>(edit ? "btnYes" : "btnNo");
                    action!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    Assert.Equal(edit, warning.EditInCad);
                    Assert.Equal(1, completions);
                    Assert.True(host.IsVisible);
                }
                finally
                {
                    host.Close();
                }
                return true;
            }, CancellationToken.None).ConfigureAwait(true);
        }

        /// <summary>Checks that localized input help follows focus and can be absent from the dialog resources.</summary>
        [Theory]
        [InlineData("en-US", false)]
        [InlineData("ar-AE", true)]
        public async Task SheetSizeHelpUsesLocalizedResources(string cultureName, bool dark)
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(() =>
            {
                CultureInfo previous = CultureInfo.CurrentUICulture;
                CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo(cultureName);
                try
                {
                    PropertyGridForm form = new(CommonEnums.PropertyGridUserControlType.SheetSize,
                        new NewSheetSize { Width = 500, Height = 300 }, useApplyButton: false);
                    Window host = new()
                    {
                        Content = form,
                        Width = 360,
                        Height = 640,
                        RequestedThemeVariant = dark ? ThemeVariant.Dark : ThemeVariant.Light
                    };
                    host.Show();
                    try
                    {
                        UcSheetSizeInputDialog sheet = form.GetVisualDescendants().OfType<UcSheetSizeInputDialog>().Single();
                        sheet.SetPropertyNameAndDescription("tbHeight");
                        TextBlock description = Assert.IsType<TextBlock>(form.FindControl<TextBlock>("helpDescription"));
                        Border help = Assert.IsType<Border>(form.FindControl<Border>("propertyHelp"));
                        Assert.Equal(LocalizedText.GetRequired("Wpf.ucsheetsizeinputdialog.EnterNewSheetSize"), description.Text);
                        Assert.True(help.IsVisible);

                        host.Width = 640;
                        host.Height = 360;
                        host.UpdateLayout();
                        Assert.True(sheet.Resources.Remove("EnterNewSheetSize"));
                        sheet.SetPropertyNameAndDescription("tbWidth");
                        Assert.False(help.IsVisible);
                    }
                    finally
                    {
                        host.Close();
                    }
                }
                finally
                {
                    CultureInfo.CurrentUICulture = previous;
                }
                return true;
            }, CancellationToken.None).ConfigureAwait(true);
        }

        [Fact]
        public async Task SheetSizeFormValidatesAfterResizeAndReturnsOnlyAnAcceptedEdit()
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(async () =>
            {
                NewSheetSize draft = new() { Width = 500, Height = 300, UsedWidth = 100, UsedHeight = 65 };
                PropertyGridForm form = new(CommonEnums.PropertyGridUserControlType.SheetSize, draft, useApplyButton: false);
                form.UseTouchLayout();
                Window host = new() { Width = 360, Height = 640, Content = form };
                int completions = 0;
                form.Finished += () => completions++;
                host.Show();
                try
                {
                    await Dispatcher.UIThread.InvokeAsync(() => { }, DispatcherPriority.Background);
                    UcSheetSizeInputDialog sheet = form.GetVisualDescendants().OfType<UcSheetSizeInputDialog>().Single();
                    TextBox? length = sheet.FindControl<TextBox>("txtActualHeight");
                    Button? ok = form.FindControl<Button>("btnOk");
                    length!.Text = "0";
                    host.Width = 640;
                    host.Height = 360;
                    host.UpdateLayout();
                    ok!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    Assert.False(form.Accepted);
                    Assert.Equal(0, completions);
                    Assert.Equal(500, draft.Width);

                    length.Text = "675";
                    ok.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    ok.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    Assert.True(form.Accepted);
                    Assert.Equal(1, completions);
                    Assert.Equal(675, draft.Width);
                    Assert.Equal(100, draft.UsedWidth);
                    Assert.True(host.IsVisible);

                    PropertyGridForm cancelled = new(CommonEnums.PropertyGridUserControlType.SheetSize,
                        new NewSheetSize { Width = 675, Height = 300 }, useApplyButton: false);
                    cancelled.UseTouchLayout();
                    int cancellations = 0;
                    cancelled.Finished += () => cancellations++;
                    host.Content = cancelled;
                    await Dispatcher.UIThread.InvokeAsync(() => { }, DispatcherPriority.Background);
                    cancelled.FindControl<Button>("btnNo")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    Assert.False(cancelled.Accepted);
                    Assert.Equal(1, cancellations);
                    Assert.True(host.IsVisible);
                }
                finally
                {
                    host.Close();
                }
                return true;
            }, CancellationToken.None).ConfigureAwait(true);
        }

        [Fact]
        public async Task NewCamJobReturnsDraftDimensionsWithoutChangingTheActiveJob()
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(async () =>
            {
                // The lead radio buttons stay outside the window here, where one group is shared across test
                // threads. Collect those left by earlier tests.
                GC.Collect();
                GC.WaitForPendingFinalizers();
                GC.Collect();
                Configuration active = Configuration.GetConfiguration();
                double previousWidth = active.SheetWidth;
                double previousHeight = active.SheetHeight;
                UcOptionDialog options = new() { IsJobPreparation = true, IsContinuous = false };
                options.LoadTabs([CommonEnums.OptionDialogTabs.SheetSize, CommonEnums.OptionDialogTabs.SheetMargins]);
                options.UseTouchLayout();
                SheetSizeSettings? sheet = options.FindControl<SheetSizeSettings>("sheetSizeSettings");
                sheet!.FindControl<Control>("uc3DPartPreview")!.IsVisible = false;
                Window host = new() { Width = 360, Height = 640, Content = options };
                host.Show();
                try
                {
                    await Dispatcher.UIThread.InvokeAsync(() => { }, DispatcherPriority.Background);
                    sheet!.FindControl<TextBox>("txtSheetWidth")!.Text = "875";
                    sheet!.FindControl<TextBox>("txtSheetHeight")!.Text = "425";
                    host.Width = 768;
                    host.Height = 1024;
                    host.UpdateLayout();
                    SheetMarginSettings margins = Assert.IsType<SheetMarginSettings>(options.FindControl<SheetMarginSettings>("sheetMarginSettings"));
                    TextBox leftMargin = Assert.IsType<TextBox>(margins.FindControl<TextBox>("txtSheetLeftMargin"), exactMatch: false);
                    string? originalLeftMargin = leftMargin.Text;
                    leftMargin.Text = null;
                    Assert.False(options.TrySaveAllConfig());
                    Assert.Null(options.PreparedJob);

                    leftMargin.Text = originalLeftMargin;
                    LeadInOutSettings leadSettings = Assert.IsType<LeadInOutSettings>(options.FindControl<LeadInOutSettings>("leadInOutSettings"));
                    CheckBox manualKerf = Assert.IsType<CheckBox>(leadSettings.FindControl<CheckBox>("chkUseOffsetFromDatabase"), exactMatch: false);
                    manualKerf.IsChecked = null;
                    Assert.True(options.TrySaveAllConfig());
                    Configuration prepared = Assert.IsType<Configuration>(options.PreparedJob);
                    Assert.Equal(875, prepared.SheetWidth);
                    Assert.Equal(425, prepared.SheetHeight);
                    Assert.True(prepared.UseOffsetFromDatabase);
                    Assert.Equal(Data.MaterialThickness.GetOffSetValueforSelectedThicknessId(prepared.MaterialThicknessId).ConvertToDouble(), prepared.CuttingOffset);
                    Assert.Equal(previousWidth, active.SheetWidth);
                    Assert.Equal(previousHeight, active.SheetHeight);
                }
                finally
                {
                    host.Close();
                    options.Dispose();
                }
                return true;
            }, CancellationToken.None).ConfigureAwait(true);
        }

        [Fact]
        public async Task DetectErrorKeepsInvalidToleranceOpenAndReturnsTheValidFix()
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(() =>
            {
                DetectErrorInputParam data = new() { Tolerance = 1 };
                DetectErrorInput input = new(data);
                input.UseTouchLayout();
                Window host = new() { Width = 360, Height = 640, Content = input };
                int completions = 0;
                input.Finished += () => completions++;
                host.Show();
                try
                {
                    TextBox? tolerance = input.FindControl<TextBox>("txtTolerance");
                    Button? fix = input.FindControl<Button>("btnFixError");
                    tolerance!.Text = "0";
                    fix!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    Assert.True(input.FindControl<TextBlock>("validationMessage")!.IsVisible);
                    Assert.False(input.IsOkClicked);
                    Assert.Equal(1, data.Tolerance);
                    Assert.Equal(0, completions);

                    tolerance.Text = "2";
                    fix.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    Assert.Equal(2, data.Tolerance);
                    Assert.Equal(CommandEnums.ErrorDisplayCommandType.Fix, input.CommandType);
                    Assert.True(input.IsOkClicked);
                    Assert.Equal(1, completions);
                    Assert.True(host.IsVisible);
                }
                finally
                {
                    host.Close();
                }
                return true;
            }, CancellationToken.None).ConfigureAwait(true);
        }

        [Fact]
        public void InvalidSheetDxfLeavesTheDimensionsAndStockSelectionUntouched()
        {
            DirectoryInfo directory = Directory.CreateTempSubdirectory("steelsfab-sheet-dxf-");
            try
            {
                string file = Path.Combine(directory.FullName, "broken.dxf");
                NewSheetInputParam sheet = new() { Width = 2350, Height = 1500 };
                foreach (string content in new[] { "Not a DXF", "0\nSECTION\n2\nENTITIES\n0\nLINE\n" })
                {
                    File.WriteAllText(file, content);

                    Assert.False(sheet.TryImportDxf(file));
                    Assert.Equal(2350, sheet.Width);
                    Assert.Equal(1500, sheet.Height);
                    Assert.False(sheet.IsDXFSheet);
                    Assert.False(sheet.HasSheetStock);
                    Assert.Null(sheet.SelectedStockSheetInfo);
                }
            }
            finally
            {
                directory.Delete(recursive: true);
            }
        }

        [Fact]
        public async Task StockCancellationInHostedSheetFormKeepsTheDraftAndASelectionCompletesIt()
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(() =>
            {
                NewSheetInputParam sheet = new() { Width = 3000, Height = 1500 };
                DrawingInputForm form = new(sheet, showMouseInput: false, inlineActions: true);
                DialogHelper.ApplyLocalizedResources(form, "frminputdialogv2");
                Window window = new() { Content = form, Width = 360, Height = 640 };
                int completed = 0;
                form.Finished += () => completed++;
                StockSheetInfo stock = new() { Width = 1200, Height = 600 };

                window.Show();
                try
                {
                    TextBox length = form.GetVisualDescendants().OfType<TextBox>().First();
                    Button stockButton = form.GetVisualDescendants().OfType<Button>().Single(button =>
                        Avalonia.Automation.AutomationProperties.GetAutomationId(button) == "SelectStockSheet");
                    _ = length.Focus();
                    length.Text = "2350";
                    _ = stockButton.Focus();
                    form.SelectStock = () => Task.CompletedTask;
                    stockButton.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    window.Width = 640;
                    window.Height = 360;
                    window.UpdateLayout();

                    Assert.False(form.Accepted);
                    Assert.Equal(0, completed);
                    Assert.Equal("2350", length.Text);
                    Assert.Same(stockButton, window.FocusManager?.GetFocusedElement());

                    form.SelectStock = () =>
                    {
                        sheet.SelectStock(stock);
                        form.Accept();
                        return Task.CompletedTask;
                    };
                    stockButton.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    stockButton.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    Assert.Equal(1, completed);
                    Assert.True(form.Accepted);
                    Assert.Same(stock, sheet.SelectedStockSheetInfo);
                    Assert.True(window.IsVisible);
                }
                finally
                {
                    window.Close();
                }
                return true;
            }, CancellationToken.None).ConfigureAwait(true);
        }

        [Theory]
        [InlineData("btnYes", CommonEnums.MessageBoxResult.Yes)]
        [InlineData("btnNo", CommonEnums.MessageBoxResult.No)]
        internal async Task OwnedSheetConfirmationReturnsTheChosenAction(string action, CommonEnums.MessageBoxResult expected)
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(async () =>
            {
                Window owner = new();
                owner.Show();
                try
                {
                    Task<CommonEnums.MessageBoxResult> completion = DialogHelper.ShowOwnedMessageAsync(owner, "Delete sheet 2?", "Delete Sheet",
                        CommonEnums.MessageBoxButtons.YesNo, CommonEnums.MessageBoxIcon.Question);
                    MessageBoxWindow confirmation = Assert.IsType<MessageBoxWindow>(Assert.Single(owner.OwnedWindows));
                    Assert.False(completion.IsCompleted);
                    Assert.IsType<DialogMessage>(confirmation.Content).FindControl<Button>(action)!
                        .RaiseEvent(new RoutedEventArgs(Button.ClickEvent));

                    Assert.Equal(expected, await completion.WaitAsync(TimeSpan.FromSeconds(5)).ConfigureAwait(true));
                    Assert.True(owner.IsVisible);
                    Assert.Empty(owner.OwnedWindows);
                }
                finally
                {
                    owner.Close();
                }
                return true;
            }, CancellationToken.None).ConfigureAwait(true);
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public async Task CanvasWarningOpensAfterInputWhileOwnerRemainsVisible(bool closeOwner)
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(async () =>
            {
                CadCanvas canvas = new();
                canvas.Initialize();
                canvas.DirectXCanvas = new CadCanvasControl { CurrentCanvas = canvas };
                Window owner = new() { Content = canvas.DirectXCanvas };
                owner.Show();
                try
                {
                    Task<CommonEnums.MessageBoxResult> completion = canvas.ShowCommandDialog("Select the part", "Select Shape",
                        CommonEnums.MessageBoxButtons.Ok, CommonEnums.MessageBoxIcon.Error);
                    Assert.Empty(owner.OwnedWindows);
                    if (closeOwner)
                    {
                        owner.Close();
                        Assert.Equal(CommonEnums.MessageBoxResult.Cancel, await completion.WaitAsync(TimeSpan.FromSeconds(5)).ConfigureAwait(true));
                        Assert.Empty(owner.OwnedWindows);
                        return true;
                    }

                    await Dispatcher.UIThread.InvokeAsync(() => { }, DispatcherPriority.Background);
                    MessageBoxWindow warning = Assert.IsType<MessageBoxWindow>(Assert.Single(owner.OwnedWindows));
                    Assert.Equal("Select Shape", warning.Title);
                    Assert.False(completion.IsCompleted);
                    Assert.IsType<DialogMessage>(warning.Content).FindControl<Button>("btnYes")!
                        .RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    Assert.Equal(CommonEnums.MessageBoxResult.Ok, await completion.WaitAsync(TimeSpan.FromSeconds(5)).ConfigureAwait(true));
                    Assert.Empty(owner.OwnedWindows);
                    Assert.True(owner.IsVisible);
                }
                finally
                {
                    owner.Close();
                }
                return true;
            }, CancellationToken.None).ConfigureAwait(true);
        }

        [Fact]
        public async Task PartQuantityKeepsTheDraftOpenUntilAnAllowedValueIsConfirmed()
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(() =>
            {
                SinglePartInfo part = new() { TotalParts = 4, NestedParts = 2 };
                EditPartQuantityForm form = new(part);
                TextBox? quantity = form.FindControl<TextBox>("txtQuantity");
                Button? accept = form.FindControl<Button>("btnOk");
                int finishes = 0;
                form.Finished += () => finishes++;
                Window host = new() { Content = form };
                host.Show();
                try
                {
                    quantity!.Text = "1";
                    accept!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    Assert.True(form.FindControl<TextBlock>("QuantityError")!.IsVisible);
                    Assert.Equal(4, part.TotalParts);
                    Assert.Equal(0, finishes);

                    quantity.Text = "5";
                    accept.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    Assert.False(form.IsCancel);
                    Assert.Equal(5, part.TotalParts);
                    Assert.Equal(1, finishes);
                }
                finally
                {
                    host.Close();
                }
                return true;
            }, CancellationToken.None).ConfigureAwait(true);
        }

        [Fact]
        public async Task PartQuantityAndActionsFitBesideEachOtherInAShortViewport()
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(() =>
            {
                EditPartQuantityForm form = new(new SinglePartInfo { TotalParts = 2 });
                form.UseTouchLayout();
                form.SetSideActions(true);
                Window host = new() { Content = form, Width = 430, Height = 92 };
                host.Show();
                try
                {
                    host.UpdateLayout();
                    ScrollViewer? body = form.FindControl<ScrollViewer>("QuantityBody");
                    TextBox? quantity = form.FindControl<TextBox>("txtQuantity");
                    Border? actions = form.FindControl<Border>("QuantityActions");
                    Assert.True(body!.Viewport.Height >= quantity!.Bounds.Height);
                    Assert.True(quantity.Bounds.Height >= 44);
                    Assert.Equal(1, Grid.GetColumn(actions!));
                    Assert.True(actions!.Bounds.Height >= 44);
                }
                finally
                {
                    host.Close();
                }
                return true;
            }, CancellationToken.None).ConfigureAwait(true);
        }

        [Theory]
        [InlineData(CommonEnums.MessageBoxButtons.YesNoCancel, false, false, CommonEnums.MessageBoxResult.Cancel)]
        [InlineData(CommonEnums.MessageBoxButtons.YesNoCancel, false, true, CommonEnums.MessageBoxResult.Cancel)]
        [InlineData(CommonEnums.MessageBoxButtons.YesNo, true, true, CommonEnums.MessageBoxResult.No)]
        internal async Task DismissingConfirmationLeavesParentDraftOpen(CommonEnums.MessageBoxButtons buttons,
            bool noIsCancel, bool dismissWithEscape, CommonEnums.MessageBoxResult expected)
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(async () =>
            {
                Window owner = new();
                NewSheetInputParam sheet = new() { Width = 3000, Height = 1500 };
                DrawingInputWindow parent = new(sheet, false, true);
                owner.Show();

                try
                {
                    Task parentCompletion = parent.ShowDialog(owner);
                    TextBox length = parent.GetVisualDescendants().OfType<TextBox>().First();
                    length.Text = "2000";
                    MessageBoxWindow confirmation = new(new string('a', 1400), "Confirm",
                        buttons, CommonEnums.MessageBoxIcon.Warning, noIsCancel: noIsCancel);
                    Task confirmationCompletion = confirmation.ShowDialog(parent);
                    if (dismissWithEscape)
                    {
                        confirmation.KeyPressQwerty(PhysicalKey.Escape, RawInputModifiers.None);
                    }
                    else
                    {
                        confirmation.Close();
                    }

                    await confirmationCompletion.WaitAsync(TimeSpan.FromSeconds(5)).ConfigureAwait(true);

                    Assert.Equal(expected, confirmation.Outcome);
                    Assert.True(parent.IsVisible);
                    Assert.False(parentCompletion.IsCompleted);
                    Assert.Equal("2000", length.Text);

                    parent.KeyPressQwerty(PhysicalKey.Escape, RawInputModifiers.None);
                    await parentCompletion.WaitAsync(TimeSpan.FromSeconds(5)).ConfigureAwait(true);
                    Assert.False(parent.Accepted);
                    Assert.True(owner.IsVisible);
                }
                finally
                {
                    if (parent.IsVisible)
                    {
                        parent.Close();
                    }

                    owner.Close();
                }
                return true;
            }, CancellationToken.None).ConfigureAwait(true);
        }

        [Theory]
        [InlineData(CommandEnums.CommandStatusExtended.Step1)]
        [InlineData(CommandEnums.CommandStatusExtended.Step3)]
        internal async Task CancellingPointSelectionClosesTheHiddenDimensionDialog(CommandEnums.CommandStatusExtended placementStep)
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(async () =>
            {
                Window owner = new();
                owner.Show();
                PropertyGridWindow dialog = new();
                bool closed = false;
                dialog.Closed += (_, _) => closed = true;

                try
                {
                    Task completion = dialog.ShowDialog(owner);
                    dialog.IsHidden = true;
                    dialog.Hide();
                    LinearDimensionCommand command = new(true, null, dialog.Form)
                    {
                        CurrentCommandStatusExtended = placementStep
                    };

                    command.Cancel();

                    Assert.True(closed);
                    Assert.True(owner.IsVisible);
                    await completion.WaitAsync(TimeSpan.FromSeconds(5)).ConfigureAwait(true);
                }
                finally
                {
                    if (!closed)
                    {
                        dialog.Close();
                    }

                    owner.Close();
                }
                return true;
            }, CancellationToken.None).ConfigureAwait(true);
        }

        [Fact]
        public async Task EscapeClosesCustomSortWithoutApplying()
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(async () =>
            {
                Window owner = new();
                FrmSortPartsDialog content = new([], Configuration.CreateApplicationDefaults());
                FrmSortPartsDialogWindow window = new(content);
                owner.Show();
                try
                {
                    Task completion = window.ShowDialog(owner);
                    window.KeyPressQwerty(PhysicalKey.Escape, RawInputModifiers.None);
                    await completion.WaitAsync(TimeSpan.FromSeconds(5)).ConfigureAwait(true);

                    Assert.False(content.Accepted);
                    Assert.True(owner.IsVisible);
                }
                finally
                {
                    if (window.IsVisible)
                    {
                        window.Close();
                    }

                    owner.Close();
                }
                return true;
            }, CancellationToken.None).ConfigureAwait(true);
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public async Task RestoringConsumableCostsRevertsPriceAndCurrency(bool embedded)
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(async () =>
            {
                Window owner = new();
                ConsumableCostForm form = new();
                if (embedded)
                {
                    form.Classes.Add("touch");
                }

                Window dialog = embedded ? new Window { Width = 360, Height = 640, Content = form }
                    : new FrmConsumableCostManagement(form);
                TaskCompletionSource loaded = new(TaskCreationOptions.RunContinuationsAsynchronously);
                dialog.Loaded += (_, _) => loaded.SetResult();
                owner.Show();
                try
                {
                    Task completion = dialog.ShowDialog(owner);
                    await loaded.Task.WaitAsync(TimeSpan.FromSeconds(5)).ConfigureAwait(true);
                    ComboBox? currency = form.FindControl<ComboBox>("cbCurrency");
                    TextBox? price = form.FindControl<TextBox>("txtTorchPrice");
                    object? previousCurrency = currency!.SelectedItem;
                    string? previousPrice = price!.Text;
                    Assert.NotNull(previousCurrency);

                    currency.SelectedIndex = (currency.SelectedIndex + 1) % currency.Items.Count;
                    Assert.True(price.Focus());
                    price.SelectAll();
                    dialog.KeyTextInput("19");
                    Assert.NotSame(previousCurrency, currency.SelectedItem);
                    Assert.Equal("19", price.Text);
                    Button? restore = form.FindControl<Button>("btnReset");
                    _ = restore!.Focus();
                    restore.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    await Dispatcher.UIThread.InvokeAsync(() => { }, DispatcherPriority.Background);

                    Assert.Same(previousCurrency, currency.SelectedItem);
                    Assert.Equal(previousPrice, price.Text);
                    dialog.Close();
                    await completion.WaitAsync(TimeSpan.FromSeconds(5)).ConfigureAwait(true);
                }
                finally
                {
                    if (dialog.IsVisible)
                    {
                        dialog.Close();
                    }

                    owner.Close();
                }
                return true;
            }, CancellationToken.None).ConfigureAwait(true);
        }

        [Fact]
        public async Task CompactArrayKeepsBothDraftsAndReturnsThePolarCenterPick()
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(async () =>
            {
                CopyAsArrayByOptionCadInputParam input = new();
                Window owner = new();
                FrmCopyAsArrayDialog dialog = new(input) { Width = 344 };
                owner.Show();
                try
                {
                    Task completion = dialog.ShowDialog(owner);
                    CopyArrayInput form = Assert.IsType<CopyArrayInput>(dialog.Content);
                    RadioButton? rectangular = form.FindControl<RadioButton>("radioAsRectangularArray");
                    RadioButton? polar = form.FindControl<RadioButton>("radioAsPolarArray");
                    TextBox? rows = form.FindControl<TextBox>("txtRowQuantity");
                    TextBox? parts = form.FindControl<TextBox>("txtPartQuantity");
                    rows!.Text = "2";
                    polar!.IsChecked = true;
                    polar.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    Assert.False(rows.IsEffectivelyVisible);
                    Assert.True(parts!.IsEffectivelyVisible);
                    parts.Text = "3";

                    rectangular!.IsChecked = true;
                    rectangular.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    Assert.True(rows.IsEffectivelyVisible);
                    Assert.Equal("2", rows.Text);
                    polar.IsChecked = true;
                    polar.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    Assert.Equal("3", parts.Text);
                    form.FindControl<Button>("btnPickCenterPoint")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    await completion.WaitAsync(TimeSpan.FromSeconds(5)).ConfigureAwait(true);

                    Assert.True(dialog.IsOkClicked);
                    Assert.True(input.IsPcikCenterPoint);
                    Assert.False(input.IsRectangularArray);
                    Assert.Equal(3, input.PartsQty);
                    Assert.True(owner.IsVisible);
                }
                finally
                {
                    if (dialog.IsVisible)
                    {
                        dialog.Close();
                    }

                    owner.Close();
                }
                return true;
            }, CancellationToken.None).ConfigureAwait(true);
        }

        [Fact]
        public async Task CamArrayReportsASelectedPartMissingFromTheStockList()
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(() =>
            {
                CamCanvas canvas = new();
                canvas.Initialize();
                CAMShapeTool? shape = CAMShapeTool.CreateCAMShape([
                    LineTool.GetLine(new LineParameter(new UnitPoint(0, 0), new UnitPoint(30, 0))),
                    LineTool.GetLine(new LineParameter(new UnitPoint(30, 0), new UnitPoint(30, 20))),
                    LineTool.GetLine(new LineParameter(new UnitPoint(30, 20), new UnitPoint(0, 20))),
                    LineTool.GetLine(new LineParameter(new UnitPoint(0, 20), new UnitPoint(0, 0)))]);
                Assert.NotNull(shape);
                shape.Data = "missing-part";
                canvas.DataModel.AddObject(canvas.DataModel.ActiveLayer, shape);
                canvas.DataModel.AddObjectToSelectedList(shape);
                CopyAsArrayCommand command = new();
                canvas.SetCommand(command);
                int messages = 0;
                canvas.PresentCommandDialog = (message, title, buttons, icon) =>
                {
                    Assert.Equal(CommonFunction.GetUIMessage("INSUFFICIENT_COPYASARRAY_PARTS"), message);
                    Assert.Equal(CommonFunction.GetUIMessage("INVALID_COPYASARRAY_SHAPE"), title);
                    Assert.Equal(CommonEnums.MessageBoxButtons.Ok, buttons);
                    Assert.Equal(CommonEnums.MessageBoxIcon.Error, icon);
                    messages++;
                    return Task.FromResult(CommonEnums.MessageBoxResult.Ok);
                };

                command.Execute();

                Assert.Equal(1, messages);
                Assert.Empty(canvas.DataModel.TemporaryLayer.Objects);
                Assert.Same(shape, Assert.Single(canvas.DataModel.DrawingObjects));
                return true;
            }, CancellationToken.None).ConfigureAwait(true);
        }

        [Fact]
        public async Task PolarArrayReturnsToTheSameDraftAndOnlyCopiesAfterConfirmation()
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(async () =>
            {
                CadCanvas canvas = new();
                canvas.Initialize();
                canvas.DirectXCanvas = new CadCanvasControl { CurrentCanvas = canvas };
                IDrawObject source = ShapeFactory.CreateShape(CommonEnums.EShape.Circle, new CircleParameter(new UnitPoint(90, 50), 10));
                canvas.DataModel.AddObject(canvas.DataModel.ActiveLayer, source);
                canvas.DataModel.AddObjectToSelectedList(source);
                CopyAsArrayByOptionCadCommand command = new();
                canvas.SetCommand(command);
                List<CopyArrayInput> shown = [];
                canvas.PresentCopyArrayInput = async form =>
                {
                    shown.Add(form);
                    TaskCompletionSource closed = new(TaskCreationOptions.RunContinuationsAsynchronously);
                    void Finish()
                    {
                        _ = closed.TrySetResult();
                    }

                    form.Finished += Finish;
                    await closed.Task.ConfigureAwait(true);
                    form.Finished -= Finish;
                };

                command.Execute();
                CopyArrayInput input = Assert.Single(shown);
                input.FindControl<TextBox>("txtRowQuantity")!.Text = "2";
                input.FindControl<RadioButton>("radioAsPolarArray")!.IsChecked = true;
                input.FindControl<RadioButton>("radioAsPolarArray")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                input.FindControl<TextBox>("txtPartQuantity")!.Text = "3";
                input.FindControl<Button>("btnPickCenterPoint")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                await command.OptionsCompletion.WaitAsync(TimeSpan.FromSeconds(5)).ConfigureAwait(true);
                Assert.Equal(CommandEnums.CommandStatusExtended.Step2, command.CurrentCommandStatusExtended);
                Assert.True(command.CaptureSnapPoint);
                _ = Assert.Single(canvas.DataModel.DrawingObjects);

                command.Execute(new UnitPoint(40, 50), CommandEnums.CommandSenderType.MouseDown);
                Assert.Equal(2, shown.Count);
                Assert.Same(input, shown[1]);
                Assert.False(input.Accepted);
                Assert.Equal("2", input.FindControl<TextBox>("txtRowQuantity")!.Text);
                Assert.Equal("3", input.FindControl<TextBox>("txtPartQuantity")!.Text);
                Assert.Equal("40", input.FindControl<TextBox>("txtCenterPointX")!.Text);
                Assert.Equal("50", input.FindControl<TextBox>("txtCenterPointY")!.Text);
                _ = Assert.Single(canvas.DataModel.DrawingObjects);

                input.FindControl<Button>("btnYes")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                await command.OptionsCompletion.WaitAsync(TimeSpan.FromSeconds(5)).ConfigureAwait(true);
                Assert.Equal(3, canvas.DataModel.DrawingObjects.Count);
                _ = Assert.IsType<NoneCommand>(canvas.CurrentCommand);
                return true;
            }, CancellationToken.None).ConfigureAwait(true);
        }

        [Theory]
        [InlineData(CommonEnums.MessageBoxResult.Yes)]
        [InlineData(CommonEnums.MessageBoxResult.No)]
        [InlineData(CommonEnums.MessageBoxResult.Cancel)]
        internal async Task MirrorCommitsOnceAfterConfirmationUsingTheTwoClickedPoints(CommonEnums.MessageBoxResult answer)
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(async () =>
            {
                CadCanvas canvas = new();
                canvas.Initialize();
                canvas.DirectXCanvas = new CadCanvasControl { CurrentCanvas = canvas };
                IDrawObject source = ShapeFactory.CreateShape(CommonEnums.EShape.Circle, new CircleParameter(new UnitPoint(20, 30), 5));
                canvas.DataModel.AddObject(canvas.DataModel.ActiveLayer, source);
                canvas.DataModel.UndoRedoBuffer.Clear();
                canvas.DataModel.AddObjectToSelectedList(source);
                TaskCompletionSource<CommonEnums.MessageBoxResult> completion = new(TaskCreationOptions.RunContinuationsAsynchronously);
                int prompts = 0;
                canvas.PresentCommandDialog = (_, _, buttons, _) =>
                {
                    Assert.Equal(CommonEnums.MessageBoxButtons.YesNoCancel, buttons);
                    prompts++;
                    return completion.Task;
                };
                MirrorCadCommand command = new(CommonEnums.EFlipType.YFlip);
                canvas.SetCommand(command);
                command.Execute();
                UnitPoint start = new(60, 10);
                await command.ExecuteAsync(start, CommandEnums.CommandSenderType.MouseDown).ConfigureAwait(true);
                await command.ExecuteAsync(start, CommandEnums.CommandSenderType.MouseDown).ConfigureAwait(true);
                Assert.Equal(0, prompts);
                Task mirror = command.ExecuteAsync(new UnitPoint(60, 90), CommandEnums.CommandSenderType.MouseDown);
                await command.ExecuteAsync(new UnitPoint(80, 20), CommandEnums.CommandSenderType.MouseDown).ConfigureAwait(true);
                Assert.Equal(1, prompts);
                Assert.Same(source, Assert.Single(canvas.DataModel.ActiveLayer.Objects));
                Assert.False(canvas.DataModel.UndoRedoBuffer.IsCommandBunchStarted);

                completion.SetResult(answer);
                await mirror.WaitAsync(TimeSpan.FromSeconds(5)).ConfigureAwait(true);
                _ = Assert.IsType<NoneCommand>(canvas.CurrentCommand);
                Assert.Empty(canvas.DataModel.TemporaryLayer.Objects);
                IEnumerable<IDrawObject> shapes = canvas.DataModel.ActiveLayer.Objects;
                if (answer == CommonEnums.MessageBoxResult.Cancel)
                {
                    Assert.Same(source, Assert.Single(shapes));
                    Assert.False(canvas.DataModel.UndoRedoBuffer.CanUndo);
                }
                else
                {
                    Assert.Equal(answer == CommonEnums.MessageBoxResult.Yes, shapes.Contains(source));
                    CircleTool mirrored = Assert.IsType<CircleTool>(Assert.Single(shapes, shape => !ReferenceEquals(shape, source)));
                    Assert.Equal(100, mirrored.CircleParam.CenterPoint.XWhole, precision: 5);
                    Assert.Equal(30, mirrored.CircleParam.CenterPoint.YWhole, precision: 5);
                    Assert.True(canvas.DataModel.UndoRedoBuffer.DoUndo(canvas));
                    CircleTool restored = Assert.IsType<CircleTool>(Assert.Single(canvas.DataModel.ActiveLayer.Objects));
                    Assert.Equal(20, restored.CircleParam.CenterPoint.XWhole, precision: 5);
                    Assert.Equal(30, restored.CircleParam.CenterPoint.YWhole, precision: 5);
                }
                return true;
            }, CancellationToken.None).ConfigureAwait(true);
        }

        [Fact]
        public async Task CancellingScaleInputKeepsTheDraftOutOfTheDrawingAndSettings()
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(async () =>
            {
                CadCanvas canvas = new();
                canvas.Initialize();
                canvas.DirectXCanvas = new CadCanvasControl { CurrentCanvas = canvas };
                IDrawObject source = ShapeFactory.CreateShape(CommonEnums.EShape.Circle, new CircleParameter(new UnitPoint(40, 50), 10));
                canvas.DataModel.AddObject(canvas.DataModel.ActiveLayer, source);
                canvas.DataModel.AddObjectToSelectedList(source);
                ScaleInputParam saved = canvas.ConfigurationSettings.ScaleInput;
                double previousFactor = saved.ScalingFactor;
                TaskCompletionSource<bool> confirmation = new(TaskCreationOptions.RunContinuationsAsynchronously);
                int presentations = 0;
                canvas.PresentScaleInput = draft =>
                {
                    presentations++;
                    Assert.Equal(previousFactor, draft.ScalingFactor);
                    draft.ScalingFactor = 2.5;
                    return confirmation.Task;
                };
                ScaleCommand command = new();
                canvas.SetCommand(command);
                command.Execute();
                command.Execute(new UnitPoint(0, 0), CommandEnums.CommandSenderType.MouseDown);
                command.Execute(new UnitPoint(10, 10), CommandEnums.CommandSenderType.MouseDown);

                Assert.Equal(1, presentations);
                Assert.Equal(new UnitPoint(0, 0), command.OriginPoint);
                confirmation.SetResult(false);
                await Dispatcher.UIThread.InvokeAsync(() => { }, DispatcherPriority.Background);

                _ = Assert.IsType<NoneCommand>(canvas.CurrentCommand);
                Assert.Same(source, Assert.Single(canvas.DataModel.DrawingObjects));
                Assert.Same(saved, canvas.ConfigurationSettings.ScaleInput);
                Assert.Equal(previousFactor, saved.ScalingFactor);
                Assert.False(canvas.DataModel.UndoRedoBuffer.IsCommandBunchStarted);
                return true;
            }, CancellationToken.None).ConfigureAwait(true);
        }

        [Fact]
        public async Task ShortScaleFormKeepsActionsNextToTheFocusedField()
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(() =>
            {
                DrawingInputForm form = new(new ScaleInputParam(), showMouseInput: false, inlineActions: false);
                DialogHelper.ApplyLocalizedResources(form, "frminputdialogv2");
                form.UseTouchLayout();
                form.Classes.Add("side-actions");
                Window host = new() { Width = 460, Height = 90, Content = form };
                host.Show();
                try
                {
                    ScrollViewer? fields = form.FindControl<ScrollViewer>("inputFields");
                    WrapPanel? actions = form.FindControl<WrapPanel>("inputActions");
                    Assert.Equal(1, Grid.GetColumnSpan(fields!));
                    Assert.Equal(0, Grid.GetRow(actions!));
                    Assert.Equal(1, Grid.GetColumn(actions!));
                    Assert.True(fields!.Bounds.Height >= 44);
                    Assert.True(actions!.Bounds.Left >= fields.Bounds.Right);

                    _ = form.Classes.Remove("side-actions");
                    host.Height = 360;
                    host.UpdateLayout();
                    Assert.Equal(2, Grid.GetColumnSpan(fields));
                    Assert.Equal(1, Grid.GetRow(actions));
                    Assert.True(actions.Bounds.Top >= fields.Bounds.Bottom);
                }
                finally
                {
                    host.Close();
                }
                return true;
            }, CancellationToken.None).ConfigureAwait(true);
        }

        [Theory]
        [InlineData(".NEST")]
        [InlineData(".CCA")]
        public async Task NestingDocumentShowsASheetPreviewBeforeOpening(string extension)
        {
            DirectoryInfo directory = Directory.CreateTempSubdirectory("steelsfab-nesting-preview-");
            try
            {
                string path = Path.Combine(directory.FullName, "sheet" + extension);
                File.Copy(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Cad", "contours.NEST"), path);
                SheetInfo? sheet = SheetHelper.LoadSheet(path);
                Assert.NotNull(sheet);
                Assert.NotEmpty(sheet.ActiveLayer!.Objects);
                HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
                await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
                _ = await session.Dispatch(async () =>
                {
                    using OpenFileSelection selection = new(null, fileSystemOnly: true,
                        CommonEnums.FileExtension.CCA, CommonEnums.FileExtension.LegacyCca, CommonEnums.FileExtension.ESSI);
                    Window host = new() { Width = 360, Height = 640, Content = selection };
                    host.Show();
                    try
                    {
                        selection.PreviewDocument(path);
                        UcDesktopFolderBrowser? browser = (UcDesktopFolderBrowser)selection.FindControl<Border>("fileExplorerHost")!.Child!;
                        await browser!.PreviewCompletion.ConfigureAwait(true);
                        host.UpdateLayout();
                        Assert.True(browser.IsEffectivelyVisible);
                        Assert.True(browser.PreviewHasDrawing);
                        using RenderTargetBitmap? thumbnail = CanvasObjectDrawing.RenderPreview([.. sheet.ActiveLayer.Objects], 240, 120);
                        Assert.NotNull(thumbnail);
                        Assert.Empty(selection.SelectedFiles);
                        selection.FindControl<Button>("btnOpen")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                        Assert.Equal(path, Assert.Single(selection.SelectedFiles));
                    }
                    finally
                    {
                        host.Close();
                    }
                    return true;
                }, CancellationToken.None).ConfigureAwait(true);
            }
            finally
            {
                directory.Delete(recursive: true);
            }
        }

        [Fact]
        public void NestingSheetPreservesPartHistoryWhenSavedToTheWorkingFile()
        {
            DirectoryInfo directory = Directory.CreateTempSubdirectory("steelsfab-nesting-history-");
            try
            {
                ProtoBufInitializer.Init();
                string path = Path.Combine(directory.FullName, "sheet.NEST");
                CamSheetDocument.Create("Sheet", 500, 300).Save(path);
                SheetInfo? sheet = SheetHelper.LoadSheet(path);
                sheet!.FileName = Path.Combine(directory.FullName, "history.CCM");
                sheet.UndoRedoBuffer = new UndoRedoBuffer();
                sheet.UndoRedoBuffer.AddCommand(new UndoRedoAddParts([]));
                Assert.True(SheetHelper.SaveSheet(sheet));
                Assert.True(SheetHelper.LoadSheet(sheet.FileName)!.UndoRedoBuffer!.CanUndo);
            }
            finally
            {
                directory.Delete(recursive: true);
            }
        }

        [Fact]
        public async Task FolderPickerReturnsOnlyTheConfirmedDirectory()
        {
            DirectoryInfo temporary = Directory.CreateTempSubdirectory("steelsfab-folder-picker-");
            try
            {
                HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
                await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
                _ = await session.Dispatch(async () =>
                {
                    TextBox ownerDraft = new() { Text = "Existing setting" };
                    Window owner = new() { Content = ownerDraft };
                    owner.Show();
                    try
                    {
                        FolderSelectionDialog cancelled = new("Choose directory", temporary.FullName, allowNewFolder: true);
                        Task<string> cancellation = cancelled.ShowDialog<string>(owner);
                        cancelled.FindControl<Button>("cancelButton")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                        Assert.Null(await cancellation.WaitAsync(TimeSpan.FromSeconds(5)).ConfigureAwait(true));
                        Assert.True(owner.IsVisible);
                        Assert.Equal("Existing setting", ownerDraft.Text);

                        FolderSelectionDialog selected = new("Choose directory", temporary.FullName, allowNewFolder: true);
                        Task<string> selection = selected.ShowDialog<string>(owner);
                        selected.FindControl<Button>("selectButton")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                        Assert.Equal(temporary.FullName, await selection.WaitAsync(TimeSpan.FromSeconds(5)).ConfigureAwait(true));
                        Assert.True(owner.IsVisible);
                    }
                    finally
                    {
                        owner.Close();
                    }
                    return true;
                }, CancellationToken.None).ConfigureAwait(true);
            }
            finally
            {
                temporary.Delete();
            }
        }

        [Fact]
        public async Task LoopSettingsCommitOnlyAfterTheSelectedStrategyHasAValidLength()
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(async () =>
            {
                LoopSetting setting = new() { IsArc = true, Radius = 5 };
                Window owner = new();
                FrmLoopSettingDialog dialog = new(setting) { Width = 344 };
                owner.Show();
                try
                {
                    Task completion = dialog.ShowDialog(owner);
                    LoopSettingForm form = Assert.IsType<LoopSettingForm>(dialog.Content);
                    TextBox? length = form.FindControl<TextBox>("txtRadius");
                    Button? ok = form.FindControl<Button>("btnOk");
                    form.FindControl<RadioButton>("rbtnStrategy2")!.IsChecked = true;
                    length!.Text = "-1";
                    ok!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    Assert.False(dialog.IsOkClicked);
                    Assert.True(setting.IsArc);
                    Assert.Equal(5, setting.Radius);
                    Assert.Contains("invalid", length.Classes);

                    length.Text = "8";
                    ok.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    await completion.WaitAsync(TimeSpan.FromSeconds(5)).ConfigureAwait(true);
                    Assert.True(dialog.IsOkClicked);
                    Assert.False(setting.IsArc);
                    Assert.Equal(8, setting.Radius);
                }
                finally
                {
                    if (dialog.IsVisible)
                    {
                        dialog.Close();
                    }

                    owner.Close();
                }
                return true;
            }, CancellationToken.None).ConfigureAwait(true);
        }

        [Fact]
        public async Task CancellingHostedLoopSettingsPreservesTheCurrentStrategyAndLength()
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(async () =>
            {
                LoopSetting settings = new() { IsArc = true, Radius = 5 };
                CamCanvas canvas = new()
                {
                    PresentLoopSettings = form =>
                    {
                        form.FindControl<RadioButton>("rbtnStrategy2")!.IsChecked = true;
                        TextBox? length = form.FindControl<TextBox>("txtRadius");
                        length!.Text = "8";
                        form.SetShortLayout(true);
                        Assert.Equal("8", length.Text);
                        Assert.True(form.FindControl<RadioButton>("rbtnStrategy2")!.IsChecked);
                        form.FindControl<Button>("btnCancel")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                        return Task.CompletedTask;
                    }
                };

                Assert.False(await canvas.EditLoopSettings(settings).ConfigureAwait(true));
                Assert.True(settings.IsArc);
                Assert.Equal(5, settings.Radius);
                return true;
            }, CancellationToken.None).ConfigureAwait(true);
        }

        [Fact]
        public async Task DisplaySettingsRefreshSelectedLabelsWithoutChangingSelections()
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            await session.Dispatch(() =>
            {
                CultureInfo originalCulture = CultureInfo.CurrentUICulture;
                try
                {
                    CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("tr-TR");
                    DisplaySettings display = new() { RenderingMode = SceneRenderingMode.Automatic };
                    ComboBox? ruler = display.FindControl<ComboBox>("cmbRulerStyle");
                    ComboBox? rendering = display.FindControl<ComboBox>("cmbRendering3d");
                    ruler!.SelectedIndex = 1;

                    CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("ar-AE");
                    display.RefreshLanguage();

                    Assert.Equal(1, ruler.SelectedIndex);
                    Assert.Equal(LocalizedText.Get("Wpf.ucoptiondialog.ThickRuler"), ruler.SelectionBoxItem);
                    Assert.Equal(SceneRenderingMode.Automatic, display.RenderingMode);
                    Assert.Equal(LocalizedText.Get("Rendering3D.Automatic"), rendering!.SelectionBoxItem);
                }
                finally
                {
                    CultureInfo.CurrentUICulture = originalCulture;
                }
            }, CancellationToken.None).ConfigureAwait(true);
        }

    }
}
