using System;
using System.Globalization;
using System.IO;
using System.Linq;
using netDxf.Entities;
using SteelsCAM.CadCam;
using Xunit;

namespace SteelsCAM.Tests;

public sealed class StandardPartTests
{
	private static string TemplatePath(string folder, string file) => Path.Combine(AppContext.BaseDirectory, "StandardParts", folder, file);

	[Fact]
	public void ExistingCcaTemplatesProduceTheSameGeometryInBothUnits()
	{
		int[] expectedCounts = [1, 10, 1, 13, 2, 6, 5, 8, 3, 3, 4, 8, 5, 8, 4, 4, 4, 4, 6, 13, 6, 6, 33, 8, 4];
		var previous = CultureInfo.CurrentCulture;
		try
		{
			CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("tr-TR");
			foreach (string folder in new[] { "MM", "INCH" })
			{
				var files = StandardPartLibHelper.EnumeratePartFiles(Path.GetDirectoryName(TemplatePath(folder, "Shape1.cca")))
					.ToDictionary(file => int.Parse(Path.GetFileNameWithoutExtension(file).AsSpan(5), CultureInfo.InvariantCulture));
				Assert.Equal(25, files.Count);
				foreach (var (number, path) in files)
				{
					using var file = File.OpenRead(path);
					var template = StandardPartLibHelper.ReadPart(file);
					var units = folder == "INCH" ? CommonEnums.eMeasurementUnit.INCH : CommonEnums.eMeasurementUnit.MM;
					var drawing = CadDrawing.CreateStandardPart(template, units);
					Assert.Equal(expectedCounts[number - 1], drawing.Entities.Count());
					if (number == 1)
					{
						var circle = Assert.IsType<Circle>(Assert.Single(drawing.Entities));
						Assert.Equal(folder == "MM" ? 200 : 7.86, circle.Radius, 3);
					}
					if (number == 25 && folder == "MM")
					{
						var arc = Assert.Single(drawing.Entities.OfType<Arc>(), value => value.Center.X < 0);
						Assert.Equal(-3.598046, arc.Center.X, 4);
						Assert.Equal(9.830014, arc.Radius, 4);
					}
				}
			}
		}
		finally
		{
			CultureInfo.CurrentCulture = previous;
		}
	}

	[Fact]
	public void PartTemplateRoundTripRetainsEditedDimensionsAndHistory()
	{
		using var original = File.OpenRead(TemplatePath("MM", "Shape1.cca"));
		var template = StandardPartLibHelper.ReadPart(original);
		Assert.IsType<StandardPartLibHelper.PartLibShape>(template);
		template.Inputs.Single(input => input.InputName == "d").InputValue = "102,5";
		using var buffer = new MemoryStream();
		StandardPartLibHelper.WritePart(buffer, template);
		Assert.StartsWith("PB", System.Text.Encoding.ASCII.GetString(buffer.GetBuffer(), 0, 2));
		buffer.Position = 0;
		var reopened = StandardPartLibHelper.ReadPart(buffer);
		var part = CadDrawing.CreateStandardPart(reopened, CommonEnums.eMeasurementUnit.MM);
		var drawing = new CadDrawing();
		drawing.InsertStandardPart(part, new UnitPoint(10, 20));
		var circle = Assert.IsType<Circle>(Assert.Single(drawing.Entities));
		Assert.Equal(51.25, circle.Radius);
		Assert.Equal(10, circle.Center.X);
		Assert.Equal(20, circle.Center.Y);
		drawing.Undo();
		Assert.Empty(drawing.Entities);
		drawing.Redo();
		Assert.Same(circle, Assert.Single(drawing.Entities));
		using var invalid = new MemoryStream(new byte[] { 0, 0, 0, 0 });
		Assert.Throws<InvalidDataException>(() => StandardPartLibHelper.ReadPart(invalid));
	}
}
