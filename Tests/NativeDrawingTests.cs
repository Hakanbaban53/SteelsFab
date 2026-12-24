using SteelsCAM.CadCam.Shared.Core;
using SteelsCAM.CadCam.Shared.ImportExport;
using SteelsCAM.CadCam.Shared.ShapeHelpers;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using Avalonia;
using netDxf.Entities;
using ProtoBuf;
using ProtoBuf.Meta;
using SkiaSharp;
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.CAM.Sheets;
using Xunit;

namespace SteelsCAM.Tests
{
    /// <summary>Native drawing tests.</summary>
    public sealed class NativeDrawingTests
    {
        internal static string Fixture => Path.Combine(AppContext.BaseDirectory, "Fixtures", "Cad", "workspace.CCA");

        /// <summary>Protobuf header requires both magic bytes.</summary>
        [Theory]
        [InlineData("PBpayload", true)]
        [InlineData("PB", true)]
        [InlineData("PPpayload", false)]
        [InlineData("P", false)]
        [InlineData("", false)]
        [InlineData("B", false)]
        public void ProtobufHeaderRequiresBothMagicBytes(string prefix, bool expected)
        {
            using MemoryStream input = new(Encoding.ASCII.GetBytes(prefix));

            Assert.Equal(expected, ProtobufDrawingFile.ReadHeader(input));
            if (expected)
            {
                Assert.Equal(2, input.Position);
            }
        }

        /// <summary>Saving a copy and failed writes preserve the drawing dirty state.</summary>
        [Fact]
        public void SavingACopyAndFailedWritesPreserveTheDrawingDirtyState()
        {
            DataModel drawing = new();
            string source = Path.Combine(Path.GetDirectoryName(Fixture)!, "legacy-r12.DXF");
            List<IDrawObject> original = drawing.Open(source);
            Assert.NotEmpty(original);
            drawing.AddObjects(original);
            drawing.UndoRedoBuffer.Dirty = true;
            DirectoryInfo directory = Directory.CreateTempSubdirectory("steelscam-drawing-save-");
            try
            {
                string copy = Path.Combine(directory.FullName, "copy.DXF");
                drawing.SaveCopy(copy);
                Assert.True(drawing.IsDirty);
                Assert.Equal(original.Count, drawing.Open(copy).Count);

                string selection = Path.Combine(directory.FullName, "selected.DXF");
                drawing.SaveCopy(selection, [original[0]]);
                Assert.Equal(original[0].ObjectType, Assert.Single(drawing.Open(selection)).ObjectType);
                Assert.Equal(original.Count, drawing.DrawingObjects.Count);
                Assert.True(drawing.IsDirty);

                string blocked = Directory.CreateDirectory(Path.Combine(directory.FullName, "blocked.DXF")).FullName;
                _ = Assert.Throws<IOException>(() => drawing.Save(blocked));
                Assert.True(drawing.IsDirty);
                Assert.Equal(original.Count, drawing.DrawingObjects.Count);

                drawing.Save(copy);
                Assert.False(drawing.IsDirty);
            }
            finally
            {
                directory.Delete(recursive: true);
            }
        }

        /// <summary>Native part background retains the legacy string field.</summary>
        [Fact]
        public void NativePartBackgroundRetainsTheLegacyStringField()
        {
            RuntimeTypeModel model = RuntimeTypeModel.Create();
            NativeDrawingModel.RegisterParts(model);
            // IPartInfo subtype 201 contains SinglePartInfo subtype 203 and the background string in field 8.
            using MemoryStream legacy = new([0xCA, 0x0C, 12, 0xDA, 0x0C, 0, 0x42, 7, (byte)'#', (byte)'1',
                (byte)'2', (byte)'3', (byte)'4', (byte)'5', (byte)'6']);
            SinglePartInfo part = Assert.IsType<SinglePartInfo>(model.Deserialize(legacy, null, typeof(IPartInfo)));
            Assert.Equal("#123456", part.BackgroundString);

            using MemoryStream saved = new();
            model.Serialize(saved, part);
            saved.Position = 0;
            SinglePartInfo reopened = Assert.IsType<SinglePartInfo>(model.Deserialize(saved, null, typeof(IPartInfo)));
            Assert.Equal(part.BackgroundString, reopened.BackgroundString);
        }

        /// <summary>Flattening glyph outline keeps curved hole and closes both contours.</summary>
        [Fact]
        public void FlatteningGlyphOutlineKeepsCurvedHoleAndClosesBothContours()
        {
            using SKPath path = new();
            path.AddRect(new SKRect(0, 0, 12, 10));
            path.AddOval(new SKRect(3, 2, 9, 8), SKPathDirection.CounterClockwise);

            Matrix transform = Matrix.CreateScale(2, 3) * Matrix.CreateTranslation(100, 200);
            List<List<Avalonia.Point>> contours = TextHelper.FlattenOutline(path, transform);

            Assert.Equal(2, contours.Count);
            Assert.All(contours, contour => Assert.Equal(contour[0], contour[^1]));
            Assert.Equal(5, contours[0].Count);
            Assert.Contains(new Avalonia.Point(124, 230), contours[0]);
            Assert.True(contours[1].Count > 8);
            Assert.Equal(106, contours[1].Min(point => point.X), 3);
            Assert.Equal(224, contours[1].Max(point => point.Y), 3);
        }

        [Theory]
        [InlineData("Arial:12.5:Bold, Italic", "Arial", 12.5f, CadFontStyle.Bold | CadFontStyle.Italic, "Arial:12.5:Bold, Italic")]
        [InlineData("Microsoft Sans Serif:9,75:Underline", "Microsoft Sans Serif", 9.75f, CadFontStyle.Underline, "Microsoft Sans Serif:9.75:Underline")]
        [InlineData("Verdana:0:Strikeout", "Verdana", 10f, CadFontStyle.Strikeout, "Verdana:10:Strikeout")]
        internal void NativeDrawingFontReadsAndWritesTheLegacySurrogate(
            string legacyPayload, string family, float size, CadFontStyle style, string expectedPayload)
        {
            using MemoryStream data = new();
            Serializer.Serialize(data, new LegacyDrawingFont { FontString = legacyPayload });
            data.Position = 0;
            CadFont font = Serializer.Deserialize<CadFont>(data);
            Assert.Equal(family, font.FamilyName);
            Assert.Equal(size, font.Size);
            Assert.Equal(style, font.Style);

            data.SetLength(0);
            Serializer.Serialize(data, font);
            data.Position = 0;
            Assert.Equal(expectedPayload, Serializer.Deserialize<LegacyDrawingFont>(data).FontString);
        }

        [ProtoContract]
        private sealed class LegacyDrawingFont
        {
            [ProtoMember(1)]
            public string FontString { get; set; } = string.Empty;
        }

        /// <summary>Old cca retains wire data and supports an edit round trip.</summary>
        [Fact]
        public void OldCcaRetainsWireDataAndSupportsAnEditRoundTrip()
        {
            using FileStream original = File.OpenRead(Fixture);
            CancellationToken token = TestContext.Current.CancellationToken;
            CadDrawing drawing = CadDrawing.ReadFile(original, Fixture, token);
            Line line = Assert.Single(drawing.Entities.OfType<Line>());
            Assert.Equal((3.25, -7.5, 45.0, -7.5), (line.StartPoint.X, line.StartPoint.Y, line.EndPoint.X, line.EndPoint.Y));
            Circle circle = Assert.Single(drawing.Entities.OfType<Circle>());
            Assert.Equal((18.0, 22.0, 5.75), (circle.Center.X, circle.Center.Y, circle.Radius));
            Assert.False(drawing.IsDirty);

            DirectoryInfo directory = Directory.CreateTempSubdirectory("steelscam-cca-");
            try
            {
                string path = Path.Combine(directory.FullName, "roundtrip.cca");
                Assert.True(drawing.Save(path));
                Assert.Equal(File.ReadAllBytes(Fixture), File.ReadAllBytes(path));

                Assert.True(drawing.Delete(line));
                Assert.True(drawing.Draw(CommonEnums.EShape.Rectangle, new UnitPoint(14, 20), new UnitPoint(100, 70)));
                Assert.True(drawing.IsDirty);
                Assert.True(drawing.Save(path));
                byte[] edition = File.ReadAllBytes(path);
                Assert.True(drawing.Save(path));
                Assert.Equal(edition, File.ReadAllBytes(path));
                using FileStream updated = File.OpenRead(path);
                CadDrawing reopened = CadDrawing.ReadFile(updated, path, token);
                Assert.Empty(reopened.Entities.OfType<Line>());
                Assert.Equal(5.75, Assert.Single(reopened.Entities.OfType<Circle>()).Radius);
                Polyline2D rectangle = Assert.Single(reopened.Entities.OfType<Polyline2D>());
                Assert.True(rectangle.IsClosed);
                Assert.Equal(4, rectangle.Vertexes.Count);
                Assert.Equal((14.0, 20.0), (rectangle.Vertexes[0].Position.X, rectangle.Vertexes[0].Position.Y));
                updated.Position = 0;
                PolyLineTool nativeRectangle = Assert.Single(NativeDrawingFile.Read(updated, token).OfType<PolyLineTool>());
                Assert.True(nativeRectangle.IsParent);
            }
            finally
            {
                directory.Delete(recursive: true);
            }
        }

        /// <summary>Shared layer and marking references are preserved.</summary>
        [Fact]
        public void SharedLayerAndMarkingReferencesArePreserved()
        {
            string fixture = Path.Combine(Path.GetDirectoryName(Fixture)!, "layered.CCA");
            using FileStream input = File.OpenRead(fixture);
            CadDrawing drawing = CadDrawing.ReadFile(input, fixture, TestContext.Current.CancellationToken);
            Line line = Assert.Single(drawing.Entities.OfType<Line>());
            Assert.Equal(100, line.Color.Index);
            Assert.Equal("MarkGroupId|fixture-mark", DxfExportCompatibility.GetDxfComment(line));
            Assert.Equal((350.0, 20.0), (Assert.Single(drawing.Entities.OfType<Arc>()).StartAngle,
                Assert.Single(drawing.Entities.OfType<Arc>()).EndAngle));
            Assert.True(Assert.Single(drawing.Entities.OfType<Polyline2D>()).IsClosed);
            DirectoryInfo temporary = Directory.CreateTempSubdirectory("steelscam-cca-layer-");
            try
            {
                string path = Path.Combine(temporary.FullName, "layered.cca");
                Assert.True(drawing.Save(path));
                Assert.Equal(File.ReadAllBytes(fixture), File.ReadAllBytes(path));
            }
            finally
            {
                temporary.Delete(recursive: true);
            }
        }

        /// <summary>Legacy nested part keeps its outer offset hole and wire references.</summary>
        [Fact]
        public void LegacyNestedPartKeepsItsOuterOffsetHoleAndWireReferences()
        {
            string fixture = Path.Combine(Path.GetDirectoryName(Fixture)!, "contours.NEST");
            using FileStream input = File.OpenRead(fixture);
            CamSheetDocument sheet = CamSheetDocument.Read(input, TestContext.Current.CancellationToken);
            Line[] edges = [.. sheet.Entities.OfType<Line>()];
            Assert.Equal(4, edges.Length);
            Assert.Equal((60.0, 40.0, 100.0, 40.0), (edges[0].StartPoint.X, edges[0].StartPoint.Y, edges[0].EndPoint.X, edges[0].EndPoint.Y));
            Circle hole = Assert.Single(sheet.Entities.OfType<Circle>());
            Assert.Equal((80.0, 52.5, 4.0), (hole.Center.X, hole.Center.Y, hole.Radius));
            IPartInfo part = Assert.Single(sheet.Parts);
            Assert.Equal(("Plate", 6, 2, 4), (part.Title, part.TotalParts, part.NestedParts, part.RemainingParts));
            SheetInfo? workspaceSheet = SheetHelper.LoadSheet(fixture);
            Assert.NotNull(workspaceSheet);
            Assert.Same(Assert.Single(workspaceSheet.ActiveLayer!.Objects), Assert.Single(workspaceSheet.PartsColletion!).Part);

            DirectoryInfo directory = Directory.CreateTempSubdirectory("steelscam-nest-part-");
            try
            {
                string destination = Path.Combine(directory.FullName, "copy.NEST");
                sheet.Save(destination);
                Assert.Equal(File.ReadAllBytes(fixture), File.ReadAllBytes(destination));
                using FileStream saved = File.OpenRead(destination);
                SheetInfo reopened = NativeDrawingFile.ReadSheet(saved, TestContext.Current.CancellationToken);
                Assert.Same(Assert.Single(reopened.ActiveLayer!.Objects), Assert.Single(reopened.PartsColletion!).Part);
                Assert.True(reopened.UndoRedoBuffer!.CanUndo);
                _ = Assert.IsType<CadCam.Shared.UndoRedo.UndoRedoAdd>(reopened.UndoRedoBuffer.GetLastUndoCommand());
            }
            finally
            {
                directory.Delete(recursive: true);
            }
        }

        /// <summary>Margin changes translate placed parts and keep the legacy undo record on disk.</summary>
        [Fact]
        public void MarginChangesTranslatePlacedPartsAndKeepTheLegacyUndoRecordOnDisk()
        {
            string fixture = Path.Combine(Path.GetDirectoryName(Fixture)!, "contours.NEST");
            using FileStream input = File.OpenRead(fixture);
            CamSheetDocument sheet = CamSheetDocument.Read(input, TestContext.Current.CancellationToken);
            SheetMargins margins = sheet.GetMargins();
            margins.Left = -1;
            Assert.False(sheet.TrySetMargins(margins, allowOutside: true));
            margins.Left = 13;
            margins.Top = 3;
            margins.Right = 450;
            Assert.False(sheet.TrySetMargins(margins));
            Assert.False(sheet.IsDirty);
            Assert.Equal(8, sheet.GetMargins().Left);
            Circle oldHole = Assert.Single(sheet.Entities.OfType<Circle>());
            Assert.Equal((80.0, 52.5), (oldHole.Center.X, oldHole.Center.Y));

            margins.Right = 0;
            Assert.True(sheet.TrySetMargins(margins));
            Assert.True(sheet.IsDirty);
            Assert.True(sheet.CanUndo);
            AssertMoved(sheet);
            Assert.True(sheet.Undo());
            Assert.False(sheet.CanUndo);
            Assert.True(sheet.CanRedo);
            Assert.Equal(8, sheet.GetMargins().Left);
            Circle restored = Assert.Single(sheet.Entities.OfType<Circle>());
            Assert.Equal((80.0, 52.5), (restored.Center.X, restored.Center.Y));
            Assert.True(sheet.Redo());
            AssertMoved(sheet);

            DirectoryInfo directory = Directory.CreateTempSubdirectory("steelscam-nest-margins-");
            try
            {
                string path = Path.Combine(directory.FullName, "updated.NEST");
                sheet.Save(path);
                using FileStream saved = File.OpenRead(path);
                CamSheetDocument reopened = CamSheetDocument.Read(saved, TestContext.Current.CancellationToken);
                AssertMoved(reopened);
                Assert.True(reopened.Undo());
                Assert.Equal(8, reopened.GetMargins().Left);
            }
            finally
            {
                directory.Delete(recursive: true);
            }

            static void AssertMoved(CamSheetDocument document)
            {
                Assert.Equal(13, document.GetMargins().Left);
                Circle hole = Assert.Single(document.Entities.OfType<Circle>());
                Assert.Equal((85.0, 55.5), (hole.Center.X, hole.Center.Y));
                Line edge = document.Entities.OfType<Line>().First();
                Assert.Equal((65.0, 43.0, 105.0, 43.0), (edge.StartPoint.X, edge.StartPoint.Y, edge.EndPoint.X, edge.EndPoint.Y));
            }
        }

        /// <summary>Resizing preserves contours history and margins and only successful save clears changes.</summary>
        [Fact]
        public void ResizingPreservesContoursHistoryAndMarginsAndOnlySuccessfulSaveClearsChanges()
        {
            string fixture = Path.Combine(Path.GetDirectoryName(Fixture)!, "contours.NEST");
            using FileStream input = File.OpenRead(fixture);
            CamSheetDocument sheet = CamSheetDocument.Read(input, TestContext.Current.CancellationToken);
            Assert.Equal(new UnitPoint(100, 65), sheet.GetUsedSize());
            Assert.True(sheet.TryResize(500, 300));
            Assert.False(sheet.IsDirty);
            Assert.False(sheet.TryResize(0, 100));
            Assert.False(sheet.TryResize(double.MaxValue, 100));
            Assert.Equal((500.0, 300.0), (sheet.Width, sheet.Height));
            Assert.True(sheet.TryResize(620.5, 405));
            Assert.True(sheet.IsDirty);

            DirectoryInfo directory = Directory.CreateTempSubdirectory("steelscam-nest-resize-");
            try
            {
                _ = Assert.Throws<DirectoryNotFoundException>(() => sheet.Save(Path.Combine(directory.FullName, "missing", "sheet.nest")));
                Assert.True(sheet.IsDirty);
                string path = Path.Combine(directory.FullName, "updated.NEST");
                sheet.Save(path);
                Assert.False(sheet.IsDirty);
                using FileStream saved = File.OpenRead(path);
                SheetInfo reopened = NativeDrawingFile.ReadSheet(saved, TestContext.Current.CancellationToken);
                Assert.Equal((620.5f, 405f), (reopened.SheetSize.Width, reopened.SheetSize.Height));
                Assert.Equal(8, reopened.SheetMargins!.Left);
                Assert.Same(Assert.Single(reopened.ActiveLayer!.Objects), Assert.Single(reopened.PartsColletion!).Part);
                Assert.True(reopened.UndoRedoBuffer!.CanUndo);

                CamSheetDocument newSheet = CamSheetDocument.Create("Sheet 2", 700, 450, sheet);
                Assert.True(newSheet.IsDirty);
                Assert.Empty(newSheet.Entities);
                Assert.Empty(newSheet.Parts);
                string newPath = Path.Combine(directory.FullName, "new.NEST");
                newSheet.Save(newPath);
                using FileStream newSaved = File.OpenRead(newPath);
                SheetInfo newRecord = NativeDrawingFile.ReadSheet(newSaved, TestContext.Current.CancellationToken);
                Assert.Equal(CommonEnums.CanvasLayers.ActiveLayer, newRecord.ActiveLayer!.Type);
                Assert.Equal(CommonEnums.CanvasLayers.InformerLayer, newRecord.InformerLayer!.Type);
                Assert.Equal(8, newRecord.SheetMargins!.Left);
                Assert.Equal(1, newRecord.ReplicationCount);
                Assert.Equal(2.5, newRecord.DistanceBetweenShapes);
            }
            finally
            {
                directory.Delete(recursive: true);
            }
        }

        /// <summary>Empty sheet can omit layers but requires positive dimensions.</summary>
        [Fact]
        public void EmptySheetCanOmitLayersButRequiresPositiveDimensions()
        {
            DirectoryInfo directory = Directory.CreateTempSubdirectory("steelscam-nest-empty-");
            try
            {
                string path = Path.Combine(directory.FullName, "empty.NEST");
                SheetInfo sheet = new() { SheetSize = new System.Drawing.SizeF(150, 100) };
                NativeDrawingFile.SaveSheet(path, sheet);
                using (FileStream input = File.OpenRead(path))
                {
                    CamSheetDocument opened = CamSheetDocument.Read(input, TestContext.Current.CancellationToken);
                    Assert.Equal((150.0, 100.0), (opened.Width, opened.Height));
                    Assert.Empty(opened.Entities);
                }

                sheet.SheetSize = new System.Drawing.SizeF(0, 100);
                NativeDrawingFile.SaveSheet(path, sheet);
                using FileStream invalid = File.OpenRead(path);
                _ = Assert.Throws<InvalidDataException>(() => CamSheetDocument.Read(invalid, TestContext.Current.CancellationToken));
            }
            finally
            {
                directory.Delete(recursive: true);
            }
        }

        /// <summary>Reads and rewrites the legacy nest sheet metadata and layer.</summary>
        [Fact]
        public void ReadsAndRewritesTheLegacyNestSheetMetadataAndLayer()
        {
            string fixture = Path.Combine(Path.GetDirectoryName(Fixture)!, "workspace.NEST");
            using FileStream input = File.OpenRead(fixture);
            SheetInfo sheet = NativeDrawingFile.ReadSheet(input, TestContext.Current.CancellationToken);
            Assert.Equal("workspace.NEST", sheet.FileName);
            Assert.Equal((500f, 300f), (sheet.SheetSize.Width, sheet.SheetSize.Height));
            Assert.Equal((10.0, 20.0), (sheet.OriginPoint.XWhole, sheet.OriginPoint.YWhole));
            Assert.Equal(3, sheet.ReplicationCount);
            Assert.Equal(2.5, sheet.DistanceBetweenShapes);
            Assert.Empty(sheet.InformerLayer!.Objects);
            IDrawObject shape = Assert.Single(sheet.ActiveLayer!.Objects);
            Circle circle = Assert.IsType<Circle>(shape.ToDxf());
            Assert.Equal((18.0, 22.0, 5.75), (circle.Center.X, circle.Center.Y, circle.Radius));
            string directory = Directory.CreateTempSubdirectory("steelscam-nest-").FullName;
            try
            {
                string path = Path.Combine(directory, "sheet.nest");
                NativeDrawingFile.SaveSheet(path, sheet);
                Assert.Equal(File.ReadAllBytes(fixture), File.ReadAllBytes(path));

                sheet.ReplicationCount = 2;
                NativeDrawingFile.SaveSheet(path, sheet);
                using FileStream updated = File.OpenRead(path);
                SheetInfo reopened = NativeDrawingFile.ReadSheet(updated, TestContext.Current.CancellationToken);
                Assert.Equal(2, reopened.ReplicationCount);
                Assert.Equal(sheet.SheetSize, reopened.SheetSize);
            }
            finally
            {
                Directory.Delete(directory, recursive: true);
            }
        }

        /// <summary>Verifies that a NEST save restores the toolpath origin and an empty parts list.</summary>
        [Fact]
        public void NestRoundTripRestoresTheToolpathOrigin()
        {
            DirectoryInfo directory = Directory.CreateTempSubdirectory("steelscam-nest-toolpath-");
            try
            {
                SheetInfo sheet = new() { SheetSize = new System.Drawing.SizeF(500, 300) };
                sheet.ToolPath.Add(new OriginLeadPoint(new UnitPoint(12.5, -4.25)));
                string path = Path.Combine(directory.FullName, "toolpath.NEST");
                NativeDrawingFile.SaveSheet(path, sheet);

                using FileStream input = File.OpenRead(path);
                SheetInfo reopened = NativeDrawingFile.ReadSheet(input, TestContext.Current.CancellationToken);
                OriginLeadPoint origin = Assert.IsType<OriginLeadPoint>(Assert.Single(reopened.ToolPath));
                Assert.Equal((12.5, -4.25), (origin.LiloPointOnShape.XWhole, origin.LiloPointOnShape.YWhole));
                Assert.Empty(reopened.PartsColletion!);
            }
            finally
            {
                directory.Delete(recursive: true);
            }
        }

        /// <summary>Rejects truncated and foreign cca payloads.</summary>
        [Fact]
        public void RejectsTruncatedAndForeignCcaPayloads()
        {
            CancellationToken token = TestContext.Current.CancellationToken;
            byte[] original = File.ReadAllBytes(Fixture);
            using MemoryStream truncated = new(original, 0, original.Length - 3);
            _ = Assert.Throws<InvalidDataException>(() => CadDrawing.ReadFile(truncated, Fixture, token));
            using FileStream template = File.OpenRead(Path.Combine(AppContext.BaseDirectory, "StandardParts", "MM", "Shape1.cca"));
            _ = Assert.Throws<InvalidDataException>(() => CadDrawing.ReadFile(template, Fixture, token));
            using MemoryStream newer = new([.. original, 0xa0, 0x06, 0x01]);
            _ = Assert.Throws<InvalidDataException>(() => CadDrawing.ReadFile(newer, Fixture, token));
        }
    }
}
