using System;
using System.IO;
using System.Linq;
using netDxf.Entities;
using SteelsCAM.CadCam;
using Xunit;

namespace SteelsCAM.Tests;

public sealed class CadDrawingTests
{
	internal static string LegacyDxf => Path.Combine(AppContext.BaseDirectory, "Fixtures", "Cad", "legacy-r12.DXF");

	[Fact]
	public void LegacyDrawingCanBeEditedSavedAndReopened()
	{
		using var input = File.OpenRead(LegacyDxf);
		var drawing = CadDrawing.Read(input, TestContext.Current.CancellationToken);
		Assert.Equal(3, drawing.Entities.Count());
		Assert.False(drawing.IsDirty);
		var first = new UnitPoint(66, 30);
		var second = new UnitPoint(70, 33);
		Assert.False(drawing.Draw(CommonEnums.eShape.Circle, first, first));
		Assert.False(drawing.Draw(CommonEnums.eShape.Rectangle, first, new UnitPoint(66, 33)));
		Assert.False(drawing.CanUndo);
		Assert.True(drawing.Draw(CommonEnums.eShape.Circle, first, second));
		Assert.True(drawing.Draw(CommonEnums.eShape.Rectangle, first, second));
		Assert.True(drawing.IsDirty);
		drawing.Undo();
		Assert.True(drawing.CanRedo);
		Assert.DoesNotContain(drawing.Entities, entity => entity is Polyline2D);
		drawing.Redo();
		Assert.Single(drawing.Entities.OfType<Polyline2D>());

		var temporary = Directory.CreateTempSubdirectory("steelscam-cad-");
		try
		{
			Assert.Throws<DirectoryNotFoundException>(() => drawing.Save(Path.Combine(temporary.FullName, "missing", "drawing.dxf")));
			Assert.True(drawing.IsDirty);
			var path = Path.Combine(temporary.FullName, "drawing.dxf");
			File.WriteAllText(path, "previous version");
			Assert.True(drawing.Save(path));
			Assert.False(drawing.IsDirty);
			using var saved = File.OpenRead(path);
			Assert.Equal(netDxf.Header.DxfVersion.AutoCad12, netDxf.DxfDocument.CheckDxfFileVersion(saved));
			saved.Position = 0;
			var reopened = CadDrawing.Read(saved, TestContext.Current.CancellationToken);
			Assert.Equal(5, reopened.Entities.Count());
			Assert.Contains(reopened.Entities.OfType<Circle>(), circle => circle.Center.X == 66 && circle.Radius == 5);
			Assert.True(Assert.Single(reopened.Entities.OfType<Polyline2D>()).IsClosed);
			Assert.Equal(350, Assert.Single(reopened.Entities.OfType<Arc>()).StartAngle, 8);
			Assert.Equal(1.25, Assert.Single(reopened.Entities.OfType<Line>()).StartPoint.X);
			var rectangle = Assert.Single(drawing.Entities.OfType<Polyline2D>());
			Assert.True(drawing.Delete(rectangle));
			Assert.True(drawing.IsDirty);
			drawing.Undo();
			Assert.False(drawing.IsDirty);
		}
		finally
		{
			temporary.Delete(recursive: true);
		}
	}
}
