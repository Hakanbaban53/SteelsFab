using System;
using System.IO;
using System.Linq;
using netDxf.Entities;
using ProtoBuf;
using ProtoBuf.Meta;
using SkiaSharp;
using SteelsCAM.CadCam;
using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.ShapeHelpers;
using Xunit;

namespace SteelsCAM.Tests;

public sealed class NativeDrawingTests
{
	internal static string Fixture => Path.Combine(AppContext.BaseDirectory, "Fixtures", "Cad", "workspace.CCA");

	[Fact]
	public void SavingACopyAndFailedWritesPreserveTheDrawingDirtyState()
	{
		var drawing = new DataModel();
		string source = Path.Combine(Path.GetDirectoryName(Fixture)!, "legacy-r12.DXF");
		var original = drawing.Open(source);
		Assert.NotEmpty(original);
		drawing.AddObjects(original);
		drawing.UndoRedoBuffer.Dirty = true;
		var directory = Directory.CreateTempSubdirectory("steelscam-drawing-save-");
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
			Assert.Throws<IOException>(() => drawing.Save(blocked));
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

	[Fact]
	public void NativePartBackgroundRetainsTheLegacyStringField()
	{
		var model = RuntimeTypeModel.Create();
		NativeDrawingModel.RegisterParts(model);
		// IPartInfo subtype 201 contains SinglePartInfo subtype 203 and the background string in field 8.
		using var legacy = new MemoryStream([0xCA, 0x0C, 12, 0xDA, 0x0C, 0, 0x42, 7, (byte)'#', (byte)'1',
			(byte)'2', (byte)'3', (byte)'4', (byte)'5', (byte)'6']);
		var part = Assert.IsType<SinglePartInfo>(model.Deserialize(legacy, null, typeof(IPartInfo)));
		Assert.Equal("#123456", part.BackgroundString);

		using var saved = new MemoryStream();
		model.Serialize(saved, part);
		saved.Position = 0;
		var reopened = Assert.IsType<SinglePartInfo>(model.Deserialize(saved, null, typeof(IPartInfo)));
		Assert.Equal(part.BackgroundString, reopened.BackgroundString);
	}

	[Fact]
	public void FlatteningGlyphOutlineKeepsCurvedHoleAndClosesBothContours()
	{
		using var path = new SKPath();
		path.AddRect(new SKRect(0, 0, 12, 10));
		path.AddOval(new SKRect(3, 2, 9, 8), SKPathDirection.CounterClockwise);

		var transform = Avalonia.Matrix.CreateScale(2, 3) * Avalonia.Matrix.CreateTranslation(100, 200);
		var contours = TextHelper.FlattenOutline(path, transform);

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
	public void NativeDrawingFontReadsAndWritesTheLegacySurrogate(
		string legacyPayload, string family, float size, CadFontStyle style, string expectedPayload)
	{
		using var data = new MemoryStream();
		Serializer.Serialize(data, new LegacyDrawingFont { FontString = legacyPayload });
		data.Position = 0;
		var font = Serializer.Deserialize<CadFont>(data);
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
		public string FontString { get; set; }
	}

	[Fact]
	public void OldCcaRetainsWireDataAndSupportsAnEditRoundTrip()
	{
		using var original = File.OpenRead(Fixture);
		var token = TestContext.Current.CancellationToken;
		var drawing = CadDrawing.ReadFile(original, Fixture, token);
		var line = Assert.Single(drawing.Entities.OfType<Line>());
		Assert.Equal((3.25, -7.5, 45.0, -7.5), (line.StartPoint.X, line.StartPoint.Y, line.EndPoint.X, line.EndPoint.Y));
		var circle = Assert.Single(drawing.Entities.OfType<Circle>());
		Assert.Equal((18.0, 22.0, 5.75), (circle.Center.X, circle.Center.Y, circle.Radius));
		Assert.False(drawing.IsDirty);

		var directory = Directory.CreateTempSubdirectory("steelscam-cca-");
		try
		{
			var path = Path.Combine(directory.FullName, "roundtrip.cca");
			Assert.True(drawing.Save(path));
			Assert.Equal(File.ReadAllBytes(Fixture), File.ReadAllBytes(path));

			Assert.True(drawing.Delete(line));
			Assert.True(drawing.Draw(CommonEnums.eShape.Rectangle, new UnitPoint(14, 20), new UnitPoint(100, 70)));
			Assert.True(drawing.IsDirty);
			Assert.True(drawing.Save(path));
			byte[] edition = File.ReadAllBytes(path);
			Assert.True(drawing.Save(path));
			Assert.Equal(edition, File.ReadAllBytes(path));
			using var updated = File.OpenRead(path);
			var reopened = CadDrawing.ReadFile(updated, path, token);
			Assert.Empty(reopened.Entities.OfType<Line>());
			Assert.Equal(5.75, Assert.Single(reopened.Entities.OfType<Circle>()).Radius);
			var rectangle = Assert.Single(reopened.Entities.OfType<Polyline2D>());
			Assert.True(rectangle.IsClosed);
			Assert.Equal(4, rectangle.Vertexes.Count);
			Assert.Equal((14.0, 20.0), (rectangle.Vertexes[0].Position.X, rectangle.Vertexes[0].Position.Y));
		}
		finally
		{
			directory.Delete(recursive: true);
		}
	}

	[Fact]
	public void SharedLayerAndMarkingReferencesArePreserved()
	{
		string fixture = Path.Combine(Path.GetDirectoryName(Fixture), "layered.CCA");
		using var input = File.OpenRead(fixture);
		var drawing = CadDrawing.ReadFile(input, fixture, TestContext.Current.CancellationToken);
		var line = Assert.Single(drawing.Entities.OfType<Line>());
		Assert.Equal(100, line.Color.Index);
		Assert.Equal("MarkGroupId|fixture-mark", DxfExportCompatibility.GetDxfComment(line));
		Assert.Equal((350.0, 20.0), (Assert.Single(drawing.Entities.OfType<Arc>()).StartAngle,
			Assert.Single(drawing.Entities.OfType<Arc>()).EndAngle));
		Assert.True(Assert.Single(drawing.Entities.OfType<Polyline2D>()).IsClosed);
		var temporary = Directory.CreateTempSubdirectory("steelscam-cca-layer-");
		try
		{
			var path = Path.Combine(temporary.FullName, "layered.cca");
			Assert.True(drawing.Save(path));
			Assert.Equal(File.ReadAllBytes(fixture), File.ReadAllBytes(path));
		}
		finally
		{
			temporary.Delete(recursive: true);
		}
	}

	[Fact]
	public void LegacyNestedPartKeepsItsOuterOffsetHoleAndWireReferences()
	{
		string fixture = Path.Combine(Path.GetDirectoryName(Fixture), "contours.NEST");
		using var input = File.OpenRead(fixture);
		var sheet = CamSheetDocument.Read(input, TestContext.Current.CancellationToken);
		var edges = sheet.Entities.OfType<Line>().ToArray();
		Assert.Equal(4, edges.Length);
		Assert.Equal((60.0, 40.0, 100.0, 40.0), (edges[0].StartPoint.X, edges[0].StartPoint.Y, edges[0].EndPoint.X, edges[0].EndPoint.Y));
		var hole = Assert.Single(sheet.Entities.OfType<Circle>());
		Assert.Equal((80.0, 52.5, 4.0), (hole.Center.X, hole.Center.Y, hole.Radius));
		var part = Assert.Single(sheet.Parts);
		Assert.Equal(("Plate", 6, 2, 4), (part.Title, part.TotalParts, part.NestedParts, part.RemainingParts));
		var workspaceSheet = SheetHelper.LoadSheet(fixture);
		Assert.NotNull(workspaceSheet);
		Assert.Same(Assert.Single(workspaceSheet.ActiveLayer.Objects), Assert.Single(workspaceSheet.PartsColletion).Part);

		var directory = Directory.CreateTempSubdirectory("steelscam-nest-part-");
		try
		{
			string destination = Path.Combine(directory.FullName, "copy.NEST");
			sheet.Save(destination);
			Assert.Equal(File.ReadAllBytes(fixture), File.ReadAllBytes(destination));
			using var saved = File.OpenRead(destination);
			var reopened = NativeDrawingFile.ReadSheet(saved, TestContext.Current.CancellationToken);
			Assert.Same(Assert.Single(reopened.ActiveLayer.Objects), Assert.Single(reopened.PartsColletion).Part);
			Assert.True(reopened.UndoRedoBuffer.CanUndo);
			Assert.IsType<SteelsCAM.CadCam.UndoRedo.UndoRedoAdd>(reopened.UndoRedoBuffer.GetLastUndoCommand());
		}
		finally
		{
			directory.Delete(recursive: true);
		}
	}

	[Fact]
	public void MarginChangesTranslatePlacedPartsAndKeepTheLegacyUndoRecordOnDisk()
	{
		string fixture = Path.Combine(Path.GetDirectoryName(Fixture), "contours.NEST");
		using var input = File.OpenRead(fixture);
		var sheet = CamSheetDocument.Read(input, TestContext.Current.CancellationToken);
		var margins = sheet.GetMargins();
		margins.Left = -1;
		Assert.False(sheet.TrySetMargins(margins, allowOutside: true));
		margins.Left = 13;
		margins.Top = 3;
		margins.Right = 450;
		Assert.False(sheet.TrySetMargins(margins));
		Assert.False(sheet.IsDirty);
		Assert.Equal(8, sheet.GetMargins().Left);
		var oldHole = Assert.Single(sheet.Entities.OfType<Circle>());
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
		var restored = Assert.Single(sheet.Entities.OfType<Circle>());
		Assert.Equal((80.0, 52.5), (restored.Center.X, restored.Center.Y));
		Assert.True(sheet.Redo());
		AssertMoved(sheet);

		var directory = Directory.CreateTempSubdirectory("steelscam-nest-margins-");
		try
		{
			string path = Path.Combine(directory.FullName, "updated.NEST");
			sheet.Save(path);
			using var saved = File.OpenRead(path);
			var reopened = CamSheetDocument.Read(saved, TestContext.Current.CancellationToken);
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
			var hole = Assert.Single(document.Entities.OfType<Circle>());
			Assert.Equal((85.0, 55.5), (hole.Center.X, hole.Center.Y));
			var edge = document.Entities.OfType<Line>().First();
			Assert.Equal((65.0, 43.0, 105.0, 43.0), (edge.StartPoint.X, edge.StartPoint.Y, edge.EndPoint.X, edge.EndPoint.Y));
		}
	}

	[Fact]
	public void ResizingPreservesContoursHistoryAndMarginsAndOnlySuccessfulSaveClearsChanges()
	{
		string fixture = Path.Combine(Path.GetDirectoryName(Fixture), "contours.NEST");
		using var input = File.OpenRead(fixture);
		var sheet = CamSheetDocument.Read(input, TestContext.Current.CancellationToken);
		Assert.Equal(new UnitPoint(100, 65), sheet.GetUsedSize());
		Assert.True(sheet.TryResize(500, 300));
		Assert.False(sheet.IsDirty);
		Assert.False(sheet.TryResize(0, 100));
		Assert.False(sheet.TryResize(double.MaxValue, 100));
		Assert.Equal((500.0, 300.0), (sheet.Width, sheet.Height));
		Assert.True(sheet.TryResize(620.5, 405));
		Assert.True(sheet.IsDirty);

		var directory = Directory.CreateTempSubdirectory("steelscam-nest-resize-");
		try
		{
			Assert.Throws<DirectoryNotFoundException>(() => sheet.Save(Path.Combine(directory.FullName, "missing", "sheet.nest")));
			Assert.True(sheet.IsDirty);
			string path = Path.Combine(directory.FullName, "updated.NEST");
			sheet.Save(path);
			Assert.False(sheet.IsDirty);
			using var saved = File.OpenRead(path);
			var reopened = NativeDrawingFile.ReadSheet(saved, TestContext.Current.CancellationToken);
			Assert.Equal((620.5f, 405f), (reopened.SheetSize.Width, reopened.SheetSize.Height));
			Assert.Equal(8, reopened.SheetMargins.Left);
			Assert.Same(Assert.Single(reopened.ActiveLayer.Objects), Assert.Single(reopened.PartsColletion).Part);
			Assert.True(reopened.UndoRedoBuffer.CanUndo);

			var newSheet = CamSheetDocument.Create("Sheet 2", 700, 450, sheet);
			Assert.True(newSheet.IsDirty);
			Assert.Empty(newSheet.Entities);
			Assert.Empty(newSheet.Parts);
			string newPath = Path.Combine(directory.FullName, "new.NEST");
			newSheet.Save(newPath);
			using var newSaved = File.OpenRead(newPath);
			var newRecord = NativeDrawingFile.ReadSheet(newSaved, TestContext.Current.CancellationToken);
			Assert.Equal(CommonEnums.CanvasLayers.ActiveLayer, newRecord.ActiveLayer.Type);
			Assert.Equal(CommonEnums.CanvasLayers.InformerLayer, newRecord.InformerLayer.Type);
			Assert.Equal(8, newRecord.SheetMargins.Left);
			Assert.Equal(1, newRecord.ReplicationCount);
			Assert.Equal(2.5, newRecord.DistanceBetweenShapes);
		}
		finally
		{
			directory.Delete(recursive: true);
		}
	}

	[Fact]
	public void EmptySheetCanOmitLayersButRequiresPositiveDimensions()
	{
		var directory = Directory.CreateTempSubdirectory("steelscam-nest-empty-");
		try
		{
			string path = Path.Combine(directory.FullName, "empty.NEST");
			var sheet = new SteelsCAM.CadCam.CAM.Sheets.SheetInfo { SheetSize = new System.Drawing.SizeF(150, 100) };
			NativeDrawingFile.SaveSheet(path, sheet);
			using (var input = File.OpenRead(path))
			{
				var opened = CamSheetDocument.Read(input, TestContext.Current.CancellationToken);
				Assert.Equal((150.0, 100.0), (opened.Width, opened.Height));
				Assert.Empty(opened.Entities);
			}

			sheet.SheetSize = new System.Drawing.SizeF(0, 100);
			NativeDrawingFile.SaveSheet(path, sheet);
			using var invalid = File.OpenRead(path);
			Assert.Throws<InvalidDataException>(() => CamSheetDocument.Read(invalid, TestContext.Current.CancellationToken));
		}
		finally
		{
			directory.Delete(recursive: true);
		}
	}

	[Fact]
	public void ReadsAndRewritesTheLegacyNestSheetMetadataAndLayer()
	{
		string fixture = Path.Combine(Path.GetDirectoryName(Fixture), "workspace.NEST");
		using var input = File.OpenRead(fixture);
		var sheet = NativeDrawingFile.ReadSheet(input, TestContext.Current.CancellationToken);
		Assert.Equal("workspace.NEST", sheet.FileName);
		Assert.Equal((500f, 300f), (sheet.SheetSize.Width, sheet.SheetSize.Height));
		Assert.Equal((10.0, 20.0), (sheet.OriginPoint.XWhole, sheet.OriginPoint.YWhole));
		Assert.Equal(3, sheet.ReplicationCount);
		Assert.Equal(2.5, sheet.DistanceBetweenShapes);
		Assert.Empty(sheet.InformerLayer.Objects);
		var shape = Assert.Single(sheet.ActiveLayer.Objects);
		var circle = Assert.IsType<Circle>(shape.ToDxf());
		Assert.Equal((18.0, 22.0, 5.75), (circle.Center.X, circle.Center.Y, circle.Radius));
		string directory = Directory.CreateTempSubdirectory("steelscam-nest-").FullName;
		try
		{
			string path = Path.Combine(directory, "sheet.nest");
			NativeDrawingFile.SaveSheet(path, sheet);
			Assert.Equal(File.ReadAllBytes(fixture), File.ReadAllBytes(path));

			sheet.ReplicationCount = 2;
			NativeDrawingFile.SaveSheet(path, sheet);
			using var updated = File.OpenRead(path);
			var reopened = NativeDrawingFile.ReadSheet(updated, TestContext.Current.CancellationToken);
			Assert.Equal(2, reopened.ReplicationCount);
			Assert.Equal(sheet.SheetSize, reopened.SheetSize);
		}
		finally
		{
			Directory.Delete(directory, recursive: true);
		}
	}

	[Fact]
	public void RejectsTruncatedAndForeignCcaPayloads()
	{
		var token = TestContext.Current.CancellationToken;
		byte[] original = File.ReadAllBytes(Fixture);
		using var truncated = new MemoryStream(original, 0, original.Length - 3);
		Assert.Throws<InvalidDataException>(() => CadDrawing.ReadFile(truncated, Fixture, token));
		using var template = File.OpenRead(Path.Combine(AppContext.BaseDirectory, "StandardParts", "MM", "Shape1.cca"));
		Assert.Throws<InvalidDataException>(() => CadDrawing.ReadFile(template, Fixture, token));
		using var newer = new MemoryStream([.. original, 0xa0, 0x06, 0x01]);
		Assert.Throws<InvalidDataException>(() => CadDrawing.ReadFile(newer, Fixture, token));
	}
}
