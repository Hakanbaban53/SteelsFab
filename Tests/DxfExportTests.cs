using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using netDxf;
using netDxf.Entities;
using netDxf.Header;
using netDxf.Units;
using SteelsCAM.CadCam;
using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.Canvases;
using SteelsCAM.CadCam.ShapeHelpers;
using Xunit;

namespace SteelsCAM.Tests;

public sealed class DxfExportTests
{
	[Theory]
	[InlineData("230\n-1\n")]
	[InlineData("210\n0.6\n230\n0.8\n")]
	public void KeepsPlanarDxfPointInWorldCoordinatesThroughCadAndCam(string normal)
	{
		const double x = -12.123456789;
		const double y = 36.987654321;
		var temporary = Directory.CreateTempSubdirectory("steelscam-dxf-point-");
		try
		{
			string source = Path.Combine(temporary.FullName, "mark.dxf");
			File.WriteAllText(source, "0\nSECTION\n2\nHEADER\n9\n$ACADVER\n1\nAC1009\n0\nENDSEC\n" +
				"0\nSECTION\n2\nENTITIES\n0\nPOINT\n8\n0\n" +
				FormattableString.Invariant($"20\n{y:R}\n30\n0\n10\n{x:R}\n") + normal + "0\nENDSEC\n0\nEOF\n");
			var token = TestContext.Current.CancellationToken;
			var mark = Assert.IsType<PointTool>(Assert.Single(StaticCanvas.OpenFile(source, token)));
			Assert.Equal(x, mark.PointParam.Point.XWhole, 9);
			Assert.Equal(y, mark.PointParam.Point.YWhole, 9);

			string savedR12 = Path.Combine(temporary.FullName, "saved-r12.dxf");
			var exporter = new DXFImportExportExtended(CommonEnums.eMeasurementUnit.MM);
			Assert.True(exporter.Save([mark], savedR12));
			mark.AssignProductionRole(ProductionRole.Marking);
			string savedModern = Path.Combine(temporary.FullName, "saved-modern.dxf");
			Assert.True(exporter.Save([mark], savedModern));

			foreach (var file in new[] { source, savedR12, savedModern })
			{
				using var input = File.OpenRead(file);
				var independent = Assert.IsType<Point>(Assert.Single(CadDrawing.Read(input, token).Entities));
				Assert.Equal(x, independent.Position.X, 9);
				Assert.Equal(y, independent.Position.Y, 9);
			}

			var reopened = Assert.IsType<PointTool>(Assert.Single(StaticCanvas.OpenFile(savedModern, token)));
			Assert.Equal(ProductionRole.Marking, reopened.EffectiveProductionRole);
			var outer = ShapeFactory.CreateShape(CommonEnums.eShape.Circle, new CircleParameter(new UnitPoint(-12, 37), 20));
			var segments = ShapeHelper.ConvertShapesToLineCurveCirclEllipseOnly([outer, reopened]);
			var validation = PartTransferGeometry.Check(segments);
			Assert.NotNull(validation);
			var part = new CAMShapeTool(segments.CloneWithSameId());
			Assert.True(validation.Matches([part], 0.1));
			var marking = Assert.Single(Assert.Single(part.CAMShapeParam.MarkingShapes).CloseShapeParam.DrawingObjects);
			var center = marking is LineTool line
				? new UnitPoint((line.LineParam.StartPoint.XWhole + line.LineParam.EndPoint.XWhole) / 2,
					(line.LineParam.StartPoint.YWhole + line.LineParam.EndPoint.YWhole) / 2)
				: Assert.IsType<CircleTool>(marking).CircleParam.CenterPoint;
			Assert.Equal(x, center.XWhole, 9);
			Assert.Equal(y, center.YWhole, 9);
		}
		finally
		{
			temporary.Delete(recursive: true);
		}
	}

	[Theory]
	[InlineData("30\n0.001\n")]
	[InlineData("39\n0.5\n")]
	[InlineData("230\nNaN\n")]
	[InlineData("230\n0\n")]
	[InlineData("10\nInfinity\n")]
	public void RejectsDxfPointWithDepthOrInvalidCoordinates(string group)
	{
		var source = "0\nSECTION\n2\nENTITIES\n0\nPOINT\n10\n-1\n20\n2\n" + group + "0\nENDSEC\n0\nEOF\n";
		using var input = new MemoryStream(Encoding.ASCII.GetBytes(source));
		Assert.Throws<InvalidDataException>(() => DXFLibrary.Reader.Read(input, TestContext.Current.CancellationToken));
	}

	[Theory]
	[InlineData(0, false)]
	[InlineData(1, false)]
	[InlineData(-1, true)]
	public void ReadsLegacyPolylineClosureAndPlanarReflectionThroughCam(int bulge, bool repeatedLastVertex)
	{
		const double left = 1000000.1234567;
		const double right = left + 20;
		var temporary = Directory.CreateTempSubdirectory("steelscam-legacy-polyline-");
		try
		{
			var source = Path.Combine(temporary.FullName, "legacy.dxf");
			var saved = Path.Combine(temporary.FullName, "saved.dxf");
			File.WriteAllText(source,
				"0\nSECTION\n2\nHEADER\n9\n$ACADVER\n1\nAC1009\n0\nENDSEC\n0\nSECTION\n2\nENTITIES\n" +
				"0\nPOLYLINE\n8\n0\n66\n1\n70\n129\n230\n-1\n" +
				Vertex(left, 0, bulge) + Vertex(right, 0) + Vertex(right, 20) + Vertex(left, 20) +
				(repeatedLastVertex ? Vertex(left, 0) : "") + "0\nSEQEND\n0\nENDSEC\n0\nEOF\n");
			var token = TestContext.Current.CancellationToken;
			using (var input = File.OpenRead(source))
			{
				var independent = Assert.IsType<Polyline2D>(Assert.Single(CadDrawing.Read(input, token).Entities));
				Assert.True(independent.IsClosed);
				Assert.Equal(left, independent.Vertexes[0].Position.X, 8);
				Assert.Equal(bulge, independent.Vertexes[0].Bulge);
			}
			var drawing = StaticCanvas.OpenFile(source, token);
			AssertPart(drawing);
			Assert.True(new DXFImportExportExtended(CommonEnums.eMeasurementUnit.MM).Save(drawing, saved));
			AssertPart(StaticCanvas.OpenFile(saved, token));
		}
		finally
		{
			temporary.Delete(recursive: true);
		}

		static string Vertex(double x, double y, int bulge = 0) =>
			FormattableString.Invariant($"0\nVERTEX\n8\n0\n20\n{y:R}\n10\n{x:R}\n42\n{bulge}\n");

		void AssertPart(List<IDrawObject> drawing)
		{
			var segments = ShapeHelper.ConvertShapesToLineCurveCirclEllipseOnly(drawing);
			Assert.Equal(4, segments.Count);
			var validation = PartTransferGeometry.Check(segments);
			Assert.NotNull(validation);
			var part = new CAMShapeTool(segments.CloneWithSameId());
			Assert.True(validation.Matches([part], 0.1));
			Assert.Equal(-right, segments.Min(edge => edge.Minimum().XWhole), 8);
			Assert.Equal(-left, segments.Max(edge => edge.Maximum().XWhole), 8);
			Assert.Equal(60 + (bulge == 0 ? 20 : 10 * Math.PI), segments.Sum(Utils.CalculatePerimeter), 8);
		}
	}

	[Theory]
	[InlineData("30\n-2\n", "")]
	[InlineData("40\n2\n", "")]
	[InlineData("70\n16\n", "")]
	[InlineData("70\n2\n", "")]
	[InlineData("70\n8\n", "42\n1\n")]
	[InlineData("210\n0.1\n", "")]
	[InlineData("", "30\n-2\n")]
	[InlineData("", "41\n0.5\n")]
	[InlineData("", "70\n64\n")]
	public void RejectsLegacyPolylineGeometryOutsideTheSupportedPlanarCenterline(string header, string vertex)
	{
		string data = "0\nSECTION\n2\nENTITIES\n0\nPOLYLINE\n8\n0\n66\n1\n" + header +
			"0\nVERTEX\n10\n0\n20\n0\n" + vertex + "0\nVERTEX\n10\n1\n20\n1\n" +
			"0\nSEQEND\n0\nENDSEC\n0\nEOF\n";
		using var input = new MemoryStream(Encoding.ASCII.GetBytes(data));
		Assert.Throws<InvalidDataException>(() => DXFLibrary.Reader.Read(input, TestContext.Current.CancellationToken));
	}

	[Fact]
	public void OpensPlanarWcsPolylineWrittenByEarlierDesktopVersions()
	{
		const double x = 1234567.1234567;
		var temporary = Directory.CreateTempSubdirectory("steelscam-wcs-polyline-");
		try
		{
			var source = Path.Combine(temporary.FullName, "polyline-3d.dxf");
			var document = new DxfDocument(DxfVersion.AutoCad2000);
			document.AddEntity(new Polyline3D([new Vector3(x, 0, 0), new Vector3(x + 20, 0, 0),
				new Vector3(x + 20, 20, 0), new Vector3(x, 20, 0), new Vector3(x, 0, 0)]));
			Assert.True(document.Save(source));
			var drawing = StaticCanvas.OpenFile(source, TestContext.Current.CancellationToken);
			var segments = ShapeHelper.ConvertShapesToLineCurveCirclEllipseOnly(drawing);
			Assert.Equal(4, segments.Count);
			Assert.Equal(x, segments.Min(edge => edge.Minimum().XWhole), 8);
			Assert.Equal(80, segments.Sum(Utils.CalculatePerimeter), 8);
			Assert.NotNull(PartTransferGeometry.Check(segments));
		}
		finally
		{
			temporary.Delete(recursive: true);
		}
	}

	[Theory]
	[InlineData(false)]
	[InlineData(true)]
	public void ExportsPlanarPolylineClosureAndPrecisionInLegacyAndModernDxf(bool closed)
	{
		const double x = 1234567.1234567;
		var points = new List<UnitPoint> { new(x, 0), new(x + 20, 0), new(x + 20, 20), new(x, 20) };
		if (closed)
			points.Add(points[0]);
		var shape = ShapeFactory.CreateShape(CommonEnums.eShape.PolyLine, new PolyLineParameter(points.ToArray()));
		var temporary = Directory.CreateTempSubdirectory("steelscam-polyline-format-");
		try
		{
			var token = TestContext.Current.CancellationToken;
			var exporter = new DXFImportExportExtended(CommonEnums.eMeasurementUnit.MM);
			var legacy = Path.Combine(temporary.FullName, "legacy.dxf");
			var modern = Path.Combine(temporary.FullName, "modern.dxf");
			Assert.True(exporter.Save([shape], legacy));
			shape.ProductionRole = ProductionRole.Cut;
			Assert.True(exporter.Save([shape], modern));
			foreach (var file in new[] { legacy, modern })
			{
				using var input = File.OpenRead(file);
				var polyline = Assert.IsType<Polyline2D>(Assert.Single(CadDrawing.Read(input, token).Entities));
				Assert.Equal(closed, polyline.IsClosed);
				Assert.Equal(4, polyline.Vertexes.Count);
				Assert.Equal(x, polyline.Vertexes[0].Position.X, 8);
				var drawing = StaticCanvas.OpenFile(file, token);
				var segments = ShapeHelper.ConvertShapesToLineCurveCirclEllipseOnly(drawing);
				Assert.Equal(closed ? 4 : 3, segments.Count);
				Assert.Equal(closed ? 80 : 60, segments.Sum(Utils.CalculatePerimeter), 8);
			}
		}
		finally
		{
			temporary.Delete(recursive: true);
		}
	}

	[Theory]
	[InlineData(false)]
	[InlineData(true)]
	public void KeepsFractionalChordPrecisionInPolylineArcs(bool legacy)
	{
		const double startX = 3.123456789, startY = -2.345678901, radius = 1.000000123;
		double endX = startX + radius, endY = startY + radius;
		double bulge = Math.Tan(Math.PI / 8);
		string first = FormattableString.Invariant($"10\n{startX:R}\n20\n{startY:R}\n42\n{bulge:R}\n");
		string last = FormattableString.Invariant($"10\n{endX:R}\n20\n{endY:R}\n");
		string polyline = legacy
			? $"0\nPOLYLINE\n8\n0\n66\n1\n0\nVERTEX\n{first}0\nVERTEX\n{last}0\nSEQEND\n"
			: $"0\nLWPOLYLINE\n8\n0\n90\n2\n{first}{last}";
		var temporary = Directory.CreateTempSubdirectory("steelscam-dxf-bulge-precision-");
		try
		{
			string source = Path.Combine(temporary.FullName, "quarter-arc.dxf");
			string saved = Path.Combine(temporary.FullName, "saved.dxf");
			File.WriteAllText(source, "0\nSECTION\n2\nENTITIES\n" + polyline + "0\nENDSEC\n0\nEOF\n");
			var token = TestContext.Current.CancellationToken;
			var drawing = StaticCanvas.OpenFile(source, token);
			AssertArc(drawing);
			Assert.True(new DXFImportExportExtended(CommonEnums.eMeasurementUnit.MM).Save(drawing, saved));
			AssertArc(StaticCanvas.OpenFile(saved, token));
		}
		finally
		{
			temporary.Delete(recursive: true);
		}

		void AssertArc(List<IDrawObject> drawing)
		{
			var shape = Assert.Single(drawing);
			var arc = Assert.IsType<ArcTool>(shape is JoinTool join
				? Assert.Single(join.JointToolParameter.DrawingObjects) : shape).ArcParam;
			Assert.Equal(startX, arc.CenterPoint.XWhole, 10);
			Assert.Equal(endY, arc.CenterPoint.YWhole, 10);
			Assert.Equal(radius, arc.Radius, 10);
			Assert.Equal(90, arc.SweepAngle, 8);
		}
	}

	[Theory]
	[InlineData(1, 1, false)]
	[InlineData(-1, 1, false)]
	[InlineData(-1, -1, true)]
	public void KeepsClosedLightweightPolylineBulgesAndExtrusionInCam(int normal, int bulge, bool repeatedLastVertex)
	{
		var directory = Directory.CreateTempSubdirectory("steelscam-dxf-lightweight-");
		try
		{
			var source = Path.Combine(directory.FullName, "outline.dxf");
			var saved = Path.Combine(directory.FullName, "saved.dxf");
			File.WriteAllText(source, $"0\nSECTION\n2\nENTITIES\n0\nLWPOLYLINE\n8\n0\n90\n{(repeatedLastVertex ? 5 : 4)}\n" +
				$"70\n129\n10\n3\n20\n0\n42\n{bulge}\n10\n23\n20\n0\n10\n23\n20\n20\n10\n3\n20\n20\n" +
				(repeatedLastVertex ? "10\n3\n20\n0\n" : "") + $"230\n{normal}\n0\nENDSEC\n0\nEOF\n");
			var token = TestContext.Current.CancellationToken;
			var drawing = StaticCanvas.OpenFile(source, token);
			AssertDrawing(drawing);
			Assert.True(new DXFImportExportExtended(CommonEnums.eMeasurementUnit.MM).Save(drawing, saved));
			AssertDrawing(StaticCanvas.OpenFile(saved, token));
			using var file = File.OpenRead(saved);
			var independent = Assert.IsType<Polyline2D>(Assert.Single(CadDrawing.Read(file, token).Entities));
			Assert.True(independent.IsClosed);
			Assert.Equal(4, independent.Vertexes.Count);
			Assert.Single(independent.Vertexes, vertex => Math.Abs(vertex.Bulge) > 0.5);
		}
		finally
		{
			directory.Delete(recursive: true);
		}

		void AssertDrawing(List<IDrawObject> drawing)
		{
			var joined = Assert.IsType<JoinTool>(Assert.Single(drawing));
			var arc = Assert.Single(joined.JointToolParameter.DrawingObjects.OfType<ArcTool>());
			Assert.Equal(13 * normal, arc.ArcParam.CenterPoint.XWhole, 8);
			Assert.Equal(0, arc.ArcParam.CenterPoint.YWhole, 8);
			Assert.Equal(10, arc.ArcParam.Radius, 8);
			Assert.Equal(-10 * bulge, arc.GetPolylinePoints(isAllPoints: true)[90].YWhole, 8);
			var segments = ShapeHelper.ConvertShapesToLineCurveCirclEllipseOnly(drawing);
			Assert.Equal(4, segments.Count);
			var validation = PartTransferGeometry.Check(segments);
			Assert.NotNull(validation);
			var part = new CAMShapeTool(segments.CloneWithSameId());
			Assert.NotNull(part.CAMShapeParam.ClosedShapeOuterLayer);
			Assert.True(validation.Matches([part], 0.1));
		}
	}

	[Theory]
	[InlineData(38, "-0.5", 2)]
	[InlineData(39, "1", 2)]
	[InlineData(40, "0.25", 2)]
	[InlineData(43, "0.25", 2)]
	[InlineData(210, "0.1", 2)]
	[InlineData(42, "NaN", 2)]
	[InlineData(38, "0", 3)]
	public void RejectsLightweightPolylinesWithUnrepresentableGeometryOrWrongVertexCount(int code, string value, int count)
	{
		var input = $"0\nSECTION\n2\nENTITIES\n0\nLWPOLYLINE\n8\n0\n90\n{count}\n70\n0\n" +
			$"10\n0\n20\n0\n{code}\n{value}\n10\n1\n20\n1\n0\nENDSEC\n0\nEOF\n";
		using var stream = new MemoryStream(Encoding.ASCII.GetBytes(input));
		Assert.Throws<InvalidDataException>(() => DXFLibrary.Reader.Read(stream, TestContext.Current.CancellationToken));
	}

	[Theory]
	[InlineData(1, -0.7, 0.95)]
	[InlineData(-1, -0.7, 0.95)]
	[InlineData(1, 0.4, 0.40005)]
	public void KeepsPhysicalEndpointsOfRotatedPartialDxfEllipses(int normal, double start, double end)
	{
		const double x = 1234567.123456789;
		const double y = -987654.7654321;
		const double tolerance = 1e-8;
		var directory = Directory.CreateTempSubdirectory("steelscam-ellipse-dxf-");
		try
		{
			var source = Path.Combine(directory.FullName, "source.dxf");
			var saved = Path.Combine(directory.FullName, "saved.dxf");
			string entity = FormattableString.Invariant(
				$"0\nELLIPSE\n42\n{end:R}\n21\n30\n20\n{y:R}\n10\n{x:R}\n11\n40\n40\n0.4\n41\n{start:R}\n230\n{normal}\n");
			File.WriteAllText(source, "0\nSECTION\n2\nENTITIES\n" + entity + "0\nENDSEC\n0\nEOF\n");
			var token = TestContext.Current.CancellationToken;
			var drawing = StaticCanvas.OpenFile(source, token);
			var expectedStart = Expected(normal > 0 ? start : end);
			var expectedEnd = Expected(normal > 0 ? end : start);
			AssertDesktop(drawing, expectedStart, expectedEnd, x, y);
			Assert.True(new DXFImportExportExtended(CommonEnums.eMeasurementUnit.MM).Save(drawing, saved));
			AssertDesktop(StaticCanvas.OpenFile(saved, token), expectedStart, expectedEnd, x, y);

			using var stream = File.OpenRead(saved);
			var independent = Assert.IsType<Ellipse>(Assert.Single(CadDrawing.Read(stream, token).Entities));
			var independentPoints = Assert.Single(DxfGeometry.PathsFor(independent));
			AssertPoint(expectedStart, independentPoints[0]);
			AssertPoint(expectedEnd, independentPoints[^1]);
		}
		finally
		{
			directory.Delete(recursive: true);
		}

		UnitPoint Expected(double parameter) => new(
			x + 40 * Math.Cos(parameter) - normal * 12 * Math.Sin(parameter),
			y + 30 * Math.Cos(parameter) + normal * 16 * Math.Sin(parameter));

		static void AssertDesktop(List<IDrawObject> drawing, UnitPoint startPoint, UnitPoint endPoint, double x, double y)
		{
			var ellipse = Assert.IsType<EllipseTool>(Assert.Single(drawing));
			Assert.False(ellipse.EllipseParam.IsFullEllipse);
			AssertPoint(new UnitPoint(x, y), ellipse.EllipseParam.CenterPoint);
			Assert.Equal(50, ellipse.EllipseParam.XRadius, 9);
			Assert.Equal(20, ellipse.EllipseParam.YRadius, 9);
			var points = ellipse.GetPolylinePoints(isAllPoints: true);
			AssertPoint(startPoint, points[0]);
			AssertPoint(endPoint, points[^1]);
			var segments = ShapeHelper.ConvertShapesToLineCurveCirclEllipseOnly(drawing).Cast<LineTool>().ToArray();
			AssertPoint(startPoint, segments[0].LineParam.StartPoint);
			AssertPoint(endPoint, segments[^1].LineParam.EndPoint);
			Assert.All(segments, segment =>
			{
				var midpoint = (segment.LineParam.StartPoint + segment.LineParam.EndPoint) / 2;
				double localX = 0.8 * (midpoint.XWhole - x) + 0.6 * (midpoint.YWhole - y);
				double localY = -0.6 * (midpoint.XWhole - x) + 0.8 * (midpoint.YWhole - y);
				double relativeRadius = double.Hypot(localX / 50, localY / 20);
				Assert.InRange(50 * Math.Abs(1 - relativeRadius), 0, 0.02);
			});
		}

		static void AssertPoint(UnitPoint expected, UnitPoint actual)
		{
			Assert.Equal(expected.XWhole, actual.XWhole, tolerance);
			Assert.Equal(expected.YWhole, actual.YWhole, tolerance);
		}
	}

	[Theory]
	[InlineData(-2, 0.5)]
	[InlineData(-1, 1)]
	[InlineData(2, 0.5)]
	public void ScalesAndMirrorsRoundArcsAndRotatedEllipsesInsideDxfBlocks(double scaleX, double scaleY)
	{
		var directory = Directory.CreateTempSubdirectory("steelscam-dxf-block-curves-");
		try
		{
			var input = Path.Combine(directory.FullName, "curves.dxf");
			var output = Path.Combine(directory.FullName, "saved.dxf");
			string insert = FormattableString.Invariant($"0\nINSERT\n2\ncurves\n10\n100\n20\n200\n41\n{scaleX:R}\n42\n{scaleY:R}\n50\n90\n");
			File.WriteAllText(input, "0\nSECTION\n2\nBLOCKS\n0\nBLOCK\n2\ncurves\n10\n3\n20\n5\n" +
				"0\nARC\n10\n0\n20\n0\n40\n10\n50\n350\n51\n95\n" +
				"0\nELLIPSE\n10\n30\n20\n20\n11\n8\n21\n6\n40\n0.4\n41\n-0.5\n42\n1\n" +
				"0\nENDBLK\n0\nENDSEC\n0\nSECTION\n2\nENTITIES\n" + insert + "0\nENDSEC\n0\nEOF\n");
			var token = TestContext.Current.CancellationToken;
			var drawing = StaticCanvas.OpenFile(input, token);
			AssertBlock(drawing);
			Assert.True(new DXFImportExportExtended(CommonEnums.eMeasurementUnit.MM).Save(drawing, output));
			AssertBlock(StaticCanvas.OpenFile(output, token));
		}
		finally
		{
			directory.Delete(recursive: true);
		}

		void AssertBlock(List<IDrawObject> drawing)
		{
			var block = Assert.IsType<InsertTool>(Assert.Single(drawing));
			Assert.Equal(2, block.InsertParam.InsertObjects.Count);
			var arc = block.InsertParam.InsertObjects[0];
			var ellipse = Assert.IsType<EllipseTool>(block.InsertParam.InsertObjects[1]);
			if (Math.Abs(scaleX) == scaleY)
				Assert.IsType<ArcTool>(arc);
			else
				Assert.IsType<EllipseTool>(arc);
			CheckCurve(arc, t => (10 * Math.Cos(t), 10 * Math.Sin(t)), -Math.PI / 18, 95 * Math.PI / 180);
			CheckCurve(ellipse, t => (30 + 8 * Math.Cos(t) - 2.4 * Math.Sin(t),
				20 + 6 * Math.Cos(t) + 3.2 * Math.Sin(t)), -0.5, 1);
		}

		void CheckCurve(IDrawObject curve, Func<double, (double X, double Y)> equation, double start, double end)
		{
			var samples = curve.GetPolylinePoints(isAllPoints: true);
			var expectedStart = Transform(equation(scaleX < 0 ? end : start));
			var expectedEnd = Transform(equation(scaleX < 0 ? start : end));
			Assert.Equal(expectedStart.XWhole, samples[0].XWhole, 7);
			Assert.Equal(expectedStart.YWhole, samples[0].YWhole, 7);
			Assert.Equal(expectedEnd.XWhole, samples[^1].XWhole, 7);
			Assert.Equal(expectedEnd.YWhole, samples[^1].YWhole, 7);
			for (int i = 1; i < 10; ++i)
			{
				var target = Transform(equation(start + (end - start) * i / 10));
				double distance = samples.Zip(samples.Skip(1), (a, b) =>
					PointDistance(target, a, b)).Min();
				Assert.InRange(distance, 0, 0.02);
			}
		}

		UnitPoint Transform((double X, double Y) p) => new(100 - scaleY * (p.Y - 5), 200 + scaleX * (p.X - 3));

		static double PointDistance(UnitPoint point, UnitPoint start, UnitPoint end)
		{
			var along = end - start;
			double fraction = along.sqrLength() == 0 ? 0 : Math.Clamp((point - start).dot(along) / along.sqrLength(), 0, 1);
			return (point - (start + along * fraction)).length();
		}
	}

	[Theory]
	[InlineData(30, "1")]
	[InlineData(31, "-2")]
	[InlineData(220, "0.125")]
	[InlineData(230, "0")]
	[InlineData(40, "1.25")]
	[InlineData(42, "NaN")]
	public void RejectsInvalidOrNonPlanarDxfEllipses(int code, string value)
	{
		string ellipse = $"0\nSECTION\n2\nENTITIES\n0\nELLIPSE\n10\n13\n20\n-5\n11\n40\n21\n30\n40\n0.4\n{code}\n{value}\n0\nENDSEC\n0\nEOF\n";
		using var stream = new MemoryStream(Encoding.ASCII.GetBytes(ellipse));
		Assert.Throws<InvalidDataException>(() => DXFLibrary.Reader.Read(stream, TestContext.Current.CancellationToken));
	}

	[Fact]
	public void ReadsExplicitProductionRolesWhenDxfColorsChange()
	{
		var directory = Directory.CreateTempSubdirectory("steelscam-dxf-roles-");
		try
		{
			var chosen = new[] { ProductionRole.Cut, ProductionRole.Marking, ProductionRole.Auxiliary, ProductionRole.Excluded };
			var shapes = chosen.Select((role, row) =>
			{
				var shape = LineTool.GetLine(new LineParameter(new UnitPoint(0, row), new UnitPoint(50, row)));
				shape.ProductionRole = role;
				if (role == ProductionRole.Marking)
					shape.SetOperationMode(CommonEnums.eOperationMode.Marking);
				return (IDrawObject)shape;
			}).ToList();
			var path = Path.Combine(directory.FullName, "roles.dxf");
			Assert.True(new DXFImportExportExtended().Save(shapes, path));

			var changed = Path.Combine(directory.FullName, "recolored.dxf");
			var document = DxfDocument.Load(path);
			foreach (var entity in document.Entities.All)
				entity.Color = AciColor.FromCadIndex(93);
			Assert.True(document.Save(changed));

			var reopened = StaticCanvas.OpenFile(changed, TestContext.Current.CancellationToken)
				.OfType<LineTool>().OrderBy(line => line.LineParam.StartPoint.YWhole).ToArray();
			Assert.Equal(chosen, reopened.Select(line => line.ProductionRole));
			Assert.Equal(CommonEnums.eOperationMode.Marking, reopened[1].OperationMode.Mode);
			Assert.Equal(2, reopened.Count(line => line.IsProductionGeometry));
		}
		finally
		{
			directory.Delete(recursive: true);
		}
	}

	[Theory]
	[InlineData("70\n0\n230\n1\n", "73\n1\n")]
	[InlineData("70\n1\n210\n0.6\n230\n0.8\n", "73\n1\n")]
	[InlineData("70\n1\n230\n1\n", "73\n0\n")]
	public void ReportsPatternedNonPlanarAndOpenHatches(string header, string closure)
	{
		var directory = Directory.CreateTempSubdirectory("steelscam-hatch-rejected-");
		try
		{
			string file = Path.Combine(directory.FullName, "hatch.dxf");
			File.WriteAllText(file, "0\nSECTION\n2\nENTITIES\n0\nHATCH\n8\n0\n" + header +
				"91\n1\n92\n3\n72\n0\n" + closure + "93\n3\n10\n1\n20\n1\n10\n5\n20\n1\n" +
				"10\n2\n20\n3\n97\n0\n75\n0\n0\nENDSEC\n0\nEOF\n");
			var error = Assert.Throws<InvalidDataException>(() => StaticCanvas.OpenFile(file, TestContext.Current.CancellationToken));
			Assert.Contains("HATCH", error.Message, StringComparison.Ordinal);
		}
		finally
		{
			directory.Delete(recursive: true);
		}
	}

	[Fact]
	public void KeepsReflectedHatchBulgeAtItsAnalyticCenterAfterSave()
	{
		var directory = Directory.CreateTempSubdirectory("steelscam-hatch-bulge-");
		try
		{
			string file = Path.Combine(directory.FullName, "bulge.dxf");
			string output = Path.Combine(directory.FullName, "saved.dxf");
			File.WriteAllText(file, "0\nSECTION\n2\nENTITIES\n0\nHATCH\n8\n0\n70\n1\n230\n-1\n" +
				"91\n1\n92\n3\n72\n1\n73\n1\n93\n3\n10\n1\n20\n1\n42\n1\n10\n5\n20\n1\n" +
				"10\n3\n20\n3\n97\n0\n75\n0\n0\nENDSEC\n0\nEOF\n");
			var importer = new DXFImportExportExtended(CommonEnums.eMeasurementUnit.MM);
			var drawing = importer.Open(file);
			Assert.True(importer.Save(drawing, output));
			var hatch = Assert.Single(DxfDocument.Load(output).Entities.All.OfType<Hatch>());
			var arc = Assert.Single(hatch.BoundaryPaths.Single().Edges.OfType<HatchBoundaryPath.Arc>());
			Assert.Equal(-3, arc.Center.X, 9);
			Assert.Equal(1, arc.Center.Y, 9);
			Assert.Equal(2, arc.Radius, 9);
			var curve = Assert.IsType<Arc>(arc.ConvertTo());
			Assert.Equal(180, curve.StartAngle, 9);
			Assert.Equal(0, curve.EndAngle, 9);
		}
		finally
		{
			directory.Delete(recursive: true);
		}
	}

	[Theory]
	[InlineData("HATCH", false, true)]
	[InlineData("BODY", false, true)]
	[InlineData("HATCH", true, true)]
	[InlineData("HATCH", true, false)]
	public void ReportsUnsupportedDxfEntitiesWhenTheyWouldAffectImportedGeometry(string entity, bool inBlock, bool referenced)
	{
		var directory = Directory.CreateTempSubdirectory("steelscam-dxf-unsupported-");
		try
		{
			var source = Path.Combine(directory.FullName, "unsupported.dxf");
			string unsupportedRecord = $"0\n{entity}\n8\nReference\n";
			string blocks = inBlock
				? $"0\nSECTION\n2\nBLOCKS\n0\nBLOCK\n2\nreference\n{unsupportedRecord}0\nENDBLK\n0\nENDSEC\n"
				: string.Empty;
			string additionalEntity = inBlock
				? referenced ? "0\nINSERT\n2\nreference\n" : string.Empty
				: unsupportedRecord;
			File.WriteAllText(source, blocks + "0\nSECTION\n2\nENTITIES\n" +
				"0\nLINE\n10\n0\n20\n0\n11\n10\n21\n0\n" + additionalEntity + "0\nENDSEC\n0\nEOF\n");
			var token = TestContext.Current.CancellationToken;
			if (referenced)
			{
				var error = Assert.Throws<InvalidDataException>(() => StaticCanvas.OpenFile(source, token));
				Assert.Contains(entity, error.Message, StringComparison.Ordinal);
			}
			else
			{
				Assert.IsType<LineTool>(Assert.Single(StaticCanvas.OpenFile(source, token)));
			}
		}
		finally
		{
			directory.Delete(recursive: true);
		}
	}

	[Fact]
	public void OpensBinaryDxfThroughTheDesktopGeometryAndUnitConversion()
	{
		var directory = Directory.CreateTempSubdirectory("steelscam-binary-dxf-");
		try
		{
			var source = Path.Combine(directory.FullName, "binary.dxf");
			var saved = Path.Combine(directory.FullName, "saved.dxf");
			var document = new DxfDocument(DxfVersion.AutoCad2007);
			document.DrawingVariables.InsUnits = DrawingUnits.Inches;
			document.AddEntity(new Line(new Vector2(-2, 1), new Vector2(6, 1)));
			document.AddEntity(new Circle(new Vector2(2, 3), 0.25));
			Assert.True(document.Save(source, isBinary: true));
			Assert.Equal(DxfVersion.AutoCad2007, DxfDocument.CheckDxfFileVersion(source, out bool binary));
			Assert.True(binary);
			var token = TestContext.Current.CancellationToken;
			using (var stream = File.OpenRead(source))
			{
				var independent = CadDrawing.Read(stream, token);
				var line = Assert.Single(independent.Entities.OfType<Line>());
				Assert.Equal(8, line.EndPoint.X - line.StartPoint.X);
				Assert.Equal(0.25, Assert.Single(independent.Entities.OfType<Circle>()).Radius);
			}

			var reader = new DXFImportExportExtended(CommonEnums.eMeasurementUnit.MM) { CancellationToken_0 = token };
			var drawing = reader.Open(source, reportInvalidFormat: false);
			AssertGeometry(drawing, 1e-9);
			Assert.True(reader.Save(drawing, saved));
			AssertGeometry(reader.Open(saved, reportInvalidFormat: false), 1e-9);
		}
		finally
		{
			directory.Delete(recursive: true);
		}

		static void AssertGeometry(List<IDrawObject> drawing, double tolerance)
		{
			var line = Assert.Single(drawing.OfType<LineTool>()).LineParam;
			Assert.Equal(-50.8, line.StartPoint.XWhole, tolerance);
			Assert.Equal(152.4, line.EndPoint.XWhole, tolerance);
			Assert.Equal(25.4, line.StartPoint.YWhole, tolerance);
			var circle = Assert.Single(drawing.OfType<CircleTool>()).CircleParam;
			Assert.Equal(6.35, circle.Radius, tolerance);
			Assert.Equal(50.8, circle.CenterPoint.XWhole, tolerance);
			Assert.Equal(76.2, circle.CenterPoint.YWhole, tolerance);
		}
	}

	[Theory]
	[InlineData(false)]
	[InlineData(true)]
	public void KeepsRoundEntityCenterAndMirroredArcAnglesWithReorderedDxfGroups(bool insideBlock)
	{
		var directory = Directory.CreateTempSubdirectory("steelscam-round-dxf-");
		try
		{
			var source = Path.Combine(directory.FullName, "round.dxf");
			var saved = Path.Combine(directory.FullName, "saved.dxf");
			const string roundEntities = "0\nCIRCLE\n20\n-987654.7654321\n10\n1234567.123456789\n40\n7.123456789\n" +
				"0\nARC\n51\n10\n230\n-1\n20\n3.123456789\n40\n0.123456789\n10\n2.123456789\n50\n350\n";
			string sections = insideBlock
				? $"0\nSECTION\n2\nBLOCKS\n0\nBLOCK\n2\nround\n{roundEntities}0\nENDBLK\n0\nENDSEC\n" +
					"0\nSECTION\n2\nENTITIES\n0\nINSERT\n2\nround\n10\n0\n20\n0\n"
				: $"0\nSECTION\n2\nENTITIES\n{roundEntities}";
			File.WriteAllText(source, sections + "0\nENDSEC\n0\nEOF\n");
			var token = TestContext.Current.CancellationToken;
			var drawing = StaticCanvas.OpenFile(source, token);
			AssertRoundGeometry(drawing);
			Assert.True(new DXFImportExportExtended(CommonEnums.eMeasurementUnit.MM).Save(drawing, saved));
			AssertRoundGeometry(StaticCanvas.OpenFile(saved, token));
		}
		finally
		{
			directory.Delete(recursive: true);
		}

		void AssertRoundGeometry(List<IDrawObject> drawing)
		{
			if (insideBlock)
				drawing = Assert.IsType<InsertTool>(Assert.Single(drawing)).InsertParam.InsertObjects;
			var circle = Assert.Single(drawing.OfType<CircleTool>()).CircleParam;
			Assert.Equal(1234567.123456789, circle.CenterPoint.XWhole, 9);
			Assert.Equal(-987654.7654321, circle.CenterPoint.YWhole, 9);
			Assert.Equal(7.123456789, circle.Radius, 9);
			var arc = Assert.Single(drawing.OfType<ArcTool>()).ArcParam;
			Assert.Equal(-2.123456789, arc.CenterPoint.XWhole, 9);
			Assert.Equal(3.123456789, arc.CenterPoint.YWhole, 9);
			Assert.Equal(0.123456789, arc.Radius, 9);
			Assert.Equal(170, arc.StartAngle, 9);
			Assert.Equal(190, arc.EndAngle, 9);
		}
	}

	[Theory]
	[InlineData("CIRCLE", "30", "-1")]
	[InlineData("CIRCLE", "40", "NaN")]
	[InlineData("ARC", "39", "0.25")]
	[InlineData("ARC", "210", "0.25")]
	public void RejectsRoundDxfEntitiesWithDepthOrInvalidNumbers(string entity, string code, string value)
	{
		var input = $"0\nSECTION\n2\nENTITIES\n0\n{entity}\n10\n9\n20\n8\n40\n10\n" +
			$"50\n20\n51\n90\n{code}\n{value}\n0\nENDSEC\n0\nEOF\n";
		using var stream = new MemoryStream(Encoding.ASCII.GetBytes(input));
		Assert.Throws<InvalidDataException>(() => DXFLibrary.Reader.Read(stream, TestContext.Current.CancellationToken));
	}

	[Theory]
	[InlineData(false)]
	[InlineData(true)]
	public void ReadsLegacyBinaryDxfGroupsAndRejectsTruncation(bool truncated)
	{
		using var input = new MemoryStream();
		using var writer = new BinaryWriter(input, Encoding.ASCII, leaveOpen: true);
		writer.Write("AutoCAD Binary DXF\r\n\u001a\0"u8);
		WriteText(0, "SECTION");
		WriteText(2, "HEADER");
		WriteText(9, "$ACADVER");
		WriteText(1, "AC1009");
		WriteText(0, "ENDSEC");
		WriteText(0, "SECTION");
		WriteText(2, "ENTITIES");
		WriteText(0, "LINE");
		WriteText(8, "0");
		WriteCoordinate(10, -3.125);
		WriteCoordinate(20, 9.5);
		WriteCoordinate(11, 10.25);
		WriteCoordinate(21, 17.75);
		writer.Write(byte.MaxValue);
		writer.Write((ushort)1071);
		writer.Write(300_000);
		WriteText(0, "ENDSEC");
		if (truncated)
		{
			writer.Write((byte)0);
			writer.Write("EOF"u8);
		}
		else
		{
			WriteText(0, "EOF");
		}
		writer.Flush();
		input.Position = 0;
		var token = TestContext.Current.CancellationToken;
		if (truncated)
		{
			Assert.Throws<InvalidDataException>(() => DXFLibrary.Reader.Read(input, token));
			return;
		}

		var document = DXFLibrary.Reader.Read(input, token);
		var line = Assert.IsType<DXFLibrary.Line>(Assert.Single(document.entities.method_12()));
		Assert.Equal((-3.125, 9.5, 10.25, 17.75), (line.StartX, line.StartY, line.EndX, line.EndY));
		Assert.True(input.CanRead);

		void WriteText(byte code, string value)
		{
			writer.Write(code);
			writer.Write(Encoding.ASCII.GetBytes(value));
			writer.Write((byte)0);
		}

		void WriteCoordinate(byte code, double coordinate)
		{
			writer.Write(code);
			writer.Write(coordinate);
		}
	}

	[Fact]
	public void KeepsDxfGroupsAlignedAfterEmptyValue()
	{
		var input = "0\nSECTION\n2\nENTITIES\n0\nLINE\n8\n0\n999\n\n" +
			"10\n1\n20\n2\n11\n3\n21\n4\n0\nENDSEC\n0\nEOF\n";
		using var stream = new MemoryStream(Encoding.ASCII.GetBytes(input));
		var document = DXFLibrary.Reader.Read(stream, TestContext.Current.CancellationToken);
		var line = Assert.IsType<DXFLibrary.Line>(Assert.Single(document.entities.method_12()));
		Assert.Equal((1d, 2d, 3d, 4d), (line.StartX, line.StartY, line.EndX, line.EndY));
	}

	[Theory]
	[InlineData(DrawingUnits.Inches, 50.8)]
	[InlineData(DrawingUnits.Millimeters, 2)]
	[InlineData(DrawingUnits.Centimeters, 20)]
	[InlineData(DrawingUnits.Unitless, 2)]
	public void DeclaredDxfUnitsConvertOnceToTheProjectUnit(DrawingUnits sourceUnit, double expectedLengthMm)
	{
		var directory = Directory.CreateTempSubdirectory("steelscam-dxf-units-");
		try
		{
			var source = Path.Combine(directory.FullName, "source.DXF");
			var document = new DxfDocument();
			document.DrawingVariables.InsUnits = sourceUnit;
			document.AddEntity(new Line(new Vector2(-1, 2), new Vector2(1, 2)) { Color = AciColor.FromCadIndex(100) });
			document.AddEntity(new Circle(new Vector2(4, 5), 0.5));
			Assert.True(document.Save(source));

			var reader = new DXFImportExportExtended(CommonEnums.eMeasurementUnit.MM)
			{
				CancellationToken_0 = TestContext.Current.CancellationToken
			};
			var shapes = reader.Open(source);
			AssertGeometry(shapes, expectedLengthMm);
			var confirmed = reader.Open(source, reportInvalidFormat: false, (bounds, project) =>
			{
				Assert.Equal(DrawingUnits.Unitless, sourceUnit);
				Assert.Equal(DrawingUnits.Millimeters, project);
				Assert.Equal(5.5, bounds.Width, 9);
				return DrawingUnits.Inches;
			});
			AssertGeometry(confirmed, sourceUnit == DrawingUnits.Unitless ? 50.8 : expectedLengthMm);
			var saved = Path.Combine(directory.FullName, "saved.DXF");
			Assert.True(reader.Save(shapes, saved));
			AssertGeometry(reader.Open(saved), expectedLengthMm);

			if (sourceUnit == DrawingUnits.Unitless)
			{
				Assert.Empty(reader.Open(source, reportInvalidFormat: false, (_, _) => null));
				return;
			}
			var inchReader = new DXFImportExportExtended(CommonEnums.eMeasurementUnit.INCH)
			{
				CancellationToken_0 = TestContext.Current.CancellationToken
			};
			var inchShapes = inchReader.Open(source);
			AssertGeometry(inchShapes, expectedLengthMm / 25.4);
			var savedInches = Path.Combine(directory.FullName, "saved-inches.DXF");
			Assert.True(inchReader.Save(inchShapes, savedInches));
			Assert.Equal(DrawingUnits.Inches, DxfDocument.Load(savedInches).DrawingVariables.InsUnits);
			AssertGeometry(inchReader.Open(savedInches), expectedLengthMm / 25.4);
			AssertGeometry(reader.Open(savedInches), expectedLengthMm);
		}
		finally
		{
			directory.Delete(recursive: true);
		}

		static void AssertGeometry(List<IDrawObject> shapes, double length)
		{
			var line = Assert.Single(shapes.OfType<LineTool>());
			Assert.Equal(-length / 2, line.LineParam.StartPoint.XWhole, 9);
			Assert.Equal(length / 2, line.LineParam.EndPoint.XWhole, 9);
			Assert.Equal(CommonEnums.eOperationMode.Marking, line.OperationMode.Mode);
			var circle = Assert.Single(shapes.OfType<CircleTool>());
			Assert.Equal(length / 4, circle.CircleParam.Radius, 9);
		}
	}

	[Theory]
	[InlineData("1", "4")]
	[InlineData("70", "bad")]
	[InlineData("70", "25")]
	public void RejectsInvalidDxfUnits(string group, string value)
	{
		var directory = Directory.CreateTempSubdirectory("steelscam-dxf-units-");
		try
		{
			var path = Path.Combine(directory.FullName, "invalid.DXF");
			File.WriteAllText(path, $"0\nSECTION\n2\nHEADER\n9\n$INSUNITS\n{group}\n{value}\n0\nENDSEC\n0\nEOF\n");
			Assert.Throws<InvalidDataException>(() => StaticCanvas.OpenFile(path, TestContext.Current.CancellationToken));
		}
		finally
		{
			directory.Delete(recursive: true);
		}
	}

	[Fact]
	public void RationalSplineKeepsItsGeometryWhenSavedFromTheDesktopDrawing()
	{
		var path = Path.Combine(AppContext.BaseDirectory, "Fixtures", "Cad", "rational-quarter-circle.dxf");
		var original = StaticCanvas.OpenFile(path, TestContext.Current.CancellationToken);
		AssertQuarterCircle(original);

		var directory = Directory.CreateTempSubdirectory("steelscam-spline-");
		try
		{
			var saved = Path.Combine(directory.FullName, "saved.DXF");
			Assert.True(new DXFImportExportExtended().Save(original.Select(shape => shape.Clone()).ToList(), saved));
			Assert.True(DxfDocument.CheckDxfFileVersion(saved, out _) >= DxfVersion.AutoCad2000);
			AssertNetDxfQuarterCircle(saved);
			AssertQuarterCircle(StaticCanvas.OpenFile(saved, TestContext.Current.CancellationToken));
		}
		finally
		{
			directory.Delete(recursive: true);
		}

		static void AssertQuarterCircle(List<IDrawObject> geometry)
		{
			var spline = Assert.IsType<SplineTool>(Assert.Single(geometry));
			Assert.Equal(MathF.Sqrt(0.5f), spline.SplineParam.Weights[1], precision: 6);
			var points = spline.GetPolylinePoints(isAllPoints: true);
			Assert.Equal((100, 0), (points[0].XWhole, points[0].YWhole));
			Assert.Equal((0, 100), (points[^1].XWhole, points[^1].YWhole));
			Assert.All(points, point =>
				Assert.InRange(Math.Sqrt(point.XWhole * point.XWhole + point.YWhole * point.YWhole), 99.99999, 100.00001));
			var segments = ShapeHelper.ConvertShapesToLineCurveCirclEllipseOnly(geometry);
			Assert.NotEmpty(segments);
			Assert.All(segments, segment =>
			{
				var line = Assert.IsType<LineTool>(segment);
				var midpoint = (line.LineParam.StartPoint + line.LineParam.EndPoint) / 2;
				Assert.InRange(Math.Sqrt(midpoint.XWhole * midpoint.XWhole + midpoint.YWhole * midpoint.YWhole), 99.95, 100.00001);
			});
		}

		static void AssertNetDxfQuarterCircle(string filename)
		{
			using var stream = File.OpenRead(filename);
			var spline = Assert.IsType<Spline>(Assert.Single(CadDrawing.Read(stream).Entities));
			Assert.Equal(Math.Sqrt(0.5), spline.Weights[1], precision: 6);
		}
	}

	[Fact]
	public void ReadsRationalSplineWeightsThroughTheDrawingConversion()
	{
		using var input = new MemoryStream(Encoding.ASCII.GetBytes(CreateSplineDxf("10\n100\n20\n0\n30\n0\n41\n1\n10\n100\n20\n100\n30\n0\n41\n0.7071067812\n10\n0\n20\n100\n30\n0\n41\n1")));
		var document = DXFLibrary.Reader.Read(input, TestContext.Current.CancellationToken);
		var entity = Assert.Single(document.entities.method_12().OfType<DXFLibrary.SpLine>());
		Assert.Equal(3, entity.Weights.Count);
		Assert.Equal(1f, entity.Weights[0], precision: 6);
		Assert.Equal(0.7071067812f, entity.Weights[1], precision: 6);
		Assert.Equal(1f, entity.Weights[2], precision: 6);

		var splineTool = Assert.IsType<SplineTool>(DXFImportExportExtended.DrawSPLineDXF(entity));
		var writtenEntity = Assert.IsType<DXFLibrary.SpLine>(splineTool.GetDXFEntity());
		Assert.Equal(entity.Weights, writtenEntity.Weights);
		var closestPoint = splineTool.SplineParam.SplinePoints
			.OrderBy(point => Math.Abs(point.X - 70.7106781187) + Math.Abs(point.Y - 70.7106781187))
			.First();
		Assert.InRange(closestPoint.X, 70.0, 72.0);
		Assert.InRange(closestPoint.Y, 70.0, 72.0);
	}

	[Fact]
	public void MirroredNestedBlockKeepsSplineGeometryWhenSavedFromTheDesktopDrawing()
	{
		var directory = Directory.CreateTempSubdirectory("steelscam-spline-block-");
		try
		{
			var controlPoints = new Vector3[] { new(100, 0, 0), new(100, 100, 0), new(0, 100, 0) };
			var curve = new Spline(controlPoints, [1, Math.Sqrt(0.5), 1], [0, 0, 0, 1, 1, 1], 2, false);
			var innerBlock = new netDxf.Blocks.Block("Curve", [curve]) { Origin = new Vector3(2, 3, 0) };
			var outerBlock = new netDxf.Blocks.Block("Carrier", [new Insert(innerBlock, new Vector2(10, 20))]);
			var document = new DxfDocument();
			document.DrawingVariables.InsUnits = DrawingUnits.Unitless;
			document.AddEntity(new Insert(outerBlock, new Vector2(200, 300))
			{
				Rotation = 270,
				Scale = new Vector3(-1, 1, 1)
			});
			var source = Path.Combine(directory.FullName, "source.DXF");
			Assert.True(document.Save(source));
			using (var input = File.OpenRead(source))
			{
				var parsed = DXFLibrary.Reader.Read(input, TestContext.Current.CancellationToken);
				Assert.Contains(parsed.getBlocks().method_12().OfType<DXFLibrary.Block>(),
					block => block.BlockName == "Curve");
				Assert.Equal("Carrier", Assert.IsType<DXFLibrary.Insert>(Assert.Single(parsed.getEntities().method_12())).Block);
			}
			var drawing = StaticCanvas.OpenFile(source, TestContext.Current.CancellationToken);
			AssertMirroredQuarterCircle(drawing);

			var exporter = new DXFImportExportExtended(CommonEnums.eMeasurementUnit.MM);
			var legacy = Path.Combine(directory.FullName, "legacy.DXF");
			File.WriteAllText(legacy, "previous drawing");
			Assert.False(exporter.SaveInOldFormat(drawing, legacy));
			Assert.False(exporter.Save_old(drawing, legacy));
			Assert.Equal("previous drawing", File.ReadAllText(legacy));

			var saved = Path.Combine(directory.FullName, "saved.DXF");
			Assert.True(exporter.Save(drawing, saved));
			Assert.NotNull(DXFImportExportExtended.GetSplineSaveNotice(saved, drawing));
			Assert.True(DxfDocument.CheckDxfFileVersion(saved, out _) >= DxfVersion.AutoCad2000);
			AssertMirroredQuarterCircle(StaticCanvas.OpenFile(saved, TestContext.Current.CancellationToken));
			using var stream = File.OpenRead(saved);
			var outer = Assert.IsType<Insert>(Assert.Single(CadDrawing.Read(stream, TestContext.Current.CancellationToken).Entities));
			var inner = Assert.IsType<Insert>(Assert.Single(outer.Block.Entities));
			var spline = Assert.IsType<Spline>(Assert.Single(inner.Block.Entities));
			Assert.Equal(Math.Sqrt(0.5), spline.Weights[1], precision: 6);
		}
		finally
		{
			directory.Delete(recursive: true);
		}

		static void AssertMirroredQuarterCircle(List<IDrawObject> drawing)
		{
			var outer = Assert.IsType<InsertTool>(Assert.Single(drawing));
			var inner = Assert.IsType<InsertTool>(Assert.Single(outer.InsertParam.InsertObjects));
			var spline = Assert.IsType<SplineTool>(Assert.Single(inner.InsertParam.InsertObjects));
			var points = spline.GetPolylinePoints(isAllPoints: true);
			Assert.Equal(217, points[0].XWhole, 5);
			Assert.Equal(408, points[0].YWhole, 5);
			Assert.Equal(317, points[^1].XWhole, 5);
			Assert.Equal(308, points[^1].YWhole, 5);
			Assert.All(points, point =>
			{
				var x = point.XWhole - 217;
				var y = point.YWhole - 308;
				Assert.InRange(Math.Sqrt(x * x + y * y), 99.99999, 100.00001);
			});
		}
	}

	[Fact]
	public void ReadsSplineWithoutWeightsAsAnUnweightedSpline()
	{
		using var input = new MemoryStream(Encoding.ASCII.GetBytes(CreateSplineDxf("10\n100\n20\n0\n30\n0\n10\n100\n20\n100\n30\n0\n10\n0\n20\n100\n30\n0")));
		var document = DXFLibrary.Reader.Read(input, TestContext.Current.CancellationToken);
		var entity = Assert.Single(document.entities.method_12().OfType<DXFLibrary.SpLine>());
		var splineTool = Assert.IsType<SplineTool>(DXFImportExportExtended.DrawSPLineDXF(entity));

		var closestPoint = splineTool.SplineParam.SplinePoints
			.OrderBy(point => Math.Abs(point.X - 75) + Math.Abs(point.Y - 75))
			.First();
		Assert.InRange(closestPoint.X, 74.0, 76.0);
		Assert.InRange(closestPoint.Y, 74.0, 76.0);
	}

	[Fact]
	public void RejectsSplineWithAnIncompleteWeightList()
	{
		using var input = new MemoryStream(Encoding.ASCII.GetBytes(CreateSplineDxf("41\n1\n10\n100\n20\n0\n30\n0\n10\n100\n20\n100\n30\n0\n10\n0\n20\n100\n30\n0")));
		Assert.Throws<InvalidDataException>(() => DXFLibrary.Reader.Read(input, TestContext.Current.CancellationToken));
	}

	[Theory]
	[InlineData(false)]
	[InlineData(true)]
	public void SamplesOnlyTheActualDomainOfAnUnclampedDxfSpline(bool weighted)
	{
		const double origin = 100000000.125;
		double startX = origin + (weighted ? 20.0 / 3.0 : 5);
		double startY = weighted ? 40.0 / 3.0 : 10;
		double endX = origin + (weighted ? 180.0 / 7.0 : 25);
		double endY = weighted ? 80.0 / 7.0 : 10;
		string source = SplineDxf([3, 4, 5, 6, 7, 8, 9],
			[(origin, 0), (origin + 10, 20), (origin + 20, 0), (origin + 30, 20)], weighted ? [1, 2, 3, 4] : []);
		var temporary = Directory.CreateTempSubdirectory("steelscam-spline-domain-");
		try
		{
			var token = TestContext.Current.CancellationToken;
			string input = Path.Combine(temporary.FullName, "unclamped.dxf");
			File.WriteAllText(input, source);
			var exporter = new DXFImportExportExtended(CommonEnums.eMeasurementUnit.MM);
			var original = StaticCanvas.OpenFile(input, token);
			CheckEndpoints(original);
			string output = Path.Combine(temporary.FullName, "saved.dxf");
			Assert.True(exporter.Save(original.Select(shape => shape.Clone()).ToList(), output));
			CheckEndpoints(StaticCanvas.OpenFile(output, token));
			using var stream = File.OpenRead(output);
			var dxf = Assert.IsType<Spline>(Assert.Single(CadDrawing.Read(stream, token).Entities));
			Assert.Equal(origin, dxf.ControlPoints[0].X);
			Assert.Equal(new double[] { 3, 4, 5, 6, 7, 8, 9 }, dxf.Knots);
			var reversed = Assert.IsType<SplineTool>(Assert.Single(original.CloneWithSameId()));
			reversed.SplineParam.ChangeParameterOrder();
			string reversedPath = Path.Combine(temporary.FullName, "reversed.dxf");
			Assert.True(exporter.Save([reversed], reversedPath));
			var reopened = Assert.IsType<SplineTool>(Assert.Single(StaticCanvas.OpenFile(reversedPath, token)));
			var samples = reopened.GetPolylinePoints(isAllPoints: true);
			Assert.Equal(endX, samples[0].XWhole, 5);
			Assert.Equal(endY, samples[0].YWhole, 8);
			Assert.Equal(startX, samples[^1].XWhole, 5);
			Assert.Equal(startY, samples[^1].YWhole, 8);
		}
		finally
		{
			temporary.Delete(recursive: true);
		}

		void CheckEndpoints(List<IDrawObject> geometry)
		{
			var part = Assert.IsType<SplineTool>(Assert.Single(geometry));
			var samples = part.GetPolylinePoints(isAllPoints: true);
			Assert.Equal(startX, samples[0].XWhole, 5);
			Assert.Equal(startY, samples[0].YWhole, 8);
			Assert.Equal(endX, samples[^1].XWhole, 5);
			Assert.Equal(endY, samples[^1].YWhole, 8);
			Assert.Equal(startX, part.Minimum().XWhole, 5);
			Assert.Equal(endX, part.Maximum().XWhole, 5);
			var toolpath = ShapeHelper.ConvertShapesToLineCurveCirclEllipseOnly(geometry);
			Assert.NotEmpty(toolpath);
			Assert.All(toolpath, item =>
			{
				var line = Assert.IsType<LineTool>(item);
				Assert.InRange(line.LineParam.StartPoint.XWhole, startX - 1e-6, endX + 1e-6);
				Assert.InRange(line.LineParam.EndPoint.XWhole, startX - 1e-6, endX + 1e-6);
			});
		}
	}

	[Theory]
	[InlineData(CommonEnums.eMeasurementUnit.MM, 1)]
	[InlineData(CommonEnums.eMeasurementUnit.INCH, 25.4)]
	public void CamPolylineKeepsALargeRationalQuarterCircleWithinPhysicalTolerance(
		CommonEnums.eMeasurementUnit units, double millimetersPerUnit)
	{
		const double radiusMillimeters = 2000;
		const double toleranceMillimeters = 0.05;
		double radius = radiusMillimeters / millimetersPerUnit;
		var temporary = Directory.CreateTempSubdirectory("steelscam-cam-spline-tolerance-");
		try
		{
			string path = Path.Combine(temporary.FullName, "large-spline.dxf");
			File.WriteAllText(path, SplineDxf([0, 0, 0, 1, 1, 1],
				[(radiusMillimeters, 0), (radiusMillimeters, radiusMillimeters), (0, radiusMillimeters)], [1, Math.Sqrt(0.5), 1], flags: 4));
			var importer = new DXFImportExportExtended(units) { CancellationToken_0 = TestContext.Current.CancellationToken };
			var drawing = importer.Open(path, reportInvalidFormat: false);
			var source = Assert.IsType<SplineTool>(Assert.Single(drawing));

			var edges = ShapeHelper.ConvertShapesToLineCurveCirclEllipseOnly(ShapeHelper.ConvertSplinesToPolylines(drawing, units))
				.Cast<LineTool>().ToArray();

			Assert.Equal(radius, edges[0].LineParam.StartPoint.XWhole, 10);
			Assert.Equal(radius, edges[^1].LineParam.EndPoint.YWhole, 10);
			Assert.Equal(3, source.SplineParam.ControlPoints.Count);
			double maxSagitta = edges.Max(line =>
			{
				var a = line.LineParam.StartPoint;
				var b = line.LineParam.EndPoint;
				// For a chord of a circle the largest distance from the circle is at the chord's midpoint.
				return radius - double.Hypot((a.XWhole + b.XWhole) / 2, (a.YWhole + b.YWhole) / 2);
			});
			Assert.InRange(maxSagitta * millimetersPerUnit, 0, toleranceMillimeters);
		}
		finally
		{
			temporary.Delete(recursive: true);
		}
	}

	[Fact]
	public void CamPolylineResolvesBothSidesOfAnInflectionAndAShortKnotSpan()
	{
		(double X, double Y)[] controls = [(0, 0), (25, 50), (50, -50), (75, 0), (100, 55), (120, 75), (150, 60)];
		double[] weights = [1, 1, 1, 1, 0.1, 4, 1];
		using var stream = new MemoryStream(Encoding.ASCII.GetBytes(SplineDxf(
			[0, 0, 0, 0, 1e-6, 1e-6, 1e-6, 1, 1, 1, 1], controls, weights, flags: 4, degree: 3)));
		var document = DXFLibrary.Reader.Read(stream, TestContext.Current.CancellationToken);
		var source = DXFImportExportExtended.DrawSPLineDXF(Assert.Single(document.entities.method_12().OfType<DXFLibrary.SpLine>()));
		source.AssignProductionRole(ProductionRole.Marking);
		var join = JoinTool.GetJoinTool(new JointToolParameter(source));

		var converted = ShapeHelper.ConvertSplinesToPolylines([join], CommonEnums.eMeasurementUnit.MM);
		var chords = ShapeHelper.ConvertShapesToLineCurveCirclEllipseOnly(converted).Cast<LineTool>().ToArray();

		Assert.Contains(chords, chord => chord.LineParam.EndPoint.XWhole == 75 && chord.LineParam.EndPoint.YWhole == 0);
		Assert.All(chords, chord => Assert.Equal(ProductionRole.Marking, chord.ProductionRole));
		for (int span = 0; span < 2; span++)
		{
			for (int step = 0; step <= 512; step++)
			{
				double t = step / 512.0, u = 1 - t;
				double[] bernstein = [u * u * u, 3 * u * u * t, 3 * u * t * t, t * t * t];
				double x = 0, y = 0, weight = 0;
				for (int i = 0; i < 4; i++)
				{
					int index = 3 * span + i;
					double term = bernstein[i] * weights[index];
					x += term * controls[index].X;
					y += term * controls[index].Y;
					weight += term;
				}
				var point = new UnitPoint(x / weight, y / weight);
				Assert.InRange(chords.Min(chord => LineHelper.FindDistanceToSegment(
					point, chord.LineParam.StartPoint, chord.LineParam.EndPoint)), 0, 0.05);
			}
		}
	}

	[Fact]
	public void CamPolylineKeepsGeometryWhenAllSplineWeightsShareAVerySmallScale()
	{
		const double scale = 1e-318;
		double[] knots = [0, 0, 0, 1, 1, 1];
		(double X, double Y)[] controls = [(100, 0), (100, 100), (0, 100)];
		double[] weights = [scale, Math.Sqrt(0.5) * scale, scale];
		using var stream = new MemoryStream(Encoding.ASCII.GetBytes(SplineDxf(knots, controls, weights, flags: 4)));
		var document = DXFLibrary.Reader.Read(stream, TestContext.Current.CancellationToken);
		var source = DXFImportExportExtended.DrawSPLineDXF(Assert.Single(document.entities.method_12().OfType<DXFLibrary.SpLine>()));

		var converted = ShapeHelper.ConvertSplinesToPolylines([source], CommonEnums.eMeasurementUnit.MM);

		var vertices = Assert.IsType<PolyLineTool>(Assert.Single(converted)).PolyLineParam.Points;
		Assert.All(vertices, point => Assert.InRange(double.Hypot(point.XWhole, point.YWhole), 99.9997, 100.0003));
	}

	[Fact]
	public void CamPolylineRejectsASplineThatWouldExhaustTheSegmentBudget()
	{
		const double radius = 1e9;
		using var stream = new MemoryStream(Encoding.ASCII.GetBytes(SplineDxf(
			[0, 0, 0, 1, 1, 1], [(radius, 0), (radius, radius), (0, radius)], [1, Math.Sqrt(0.5), 1], flags: 4)));
		var document = DXFLibrary.Reader.Read(stream, TestContext.Current.CancellationToken);
		var source = DXFImportExportExtended.DrawSPLineDXF(Assert.Single(document.entities.method_12().OfType<DXFLibrary.SpLine>()));

		Assert.Throws<InvalidDataException>(() => ShapeHelper.ConvertSplinesToPolylines([source], CommonEnums.eMeasurementUnit.MM));
		Assert.IsType<SplineTool>(source);
		Assert.Equal(radius, source.GetPolylinePoints(isAllPoints: true)[0].XWhole);
	}

	[Fact]
	public void SamplesARepeatedKnotEvenWhenItsSplineSpanIsShort()
	{
		using var input = new MemoryStream(Encoding.ASCII.GetBytes(SplineDxf([0, 0, 0, 1e-6, 1e-6, 1, 1, 1],
			[(5, 20), (5, 50), (15, 40), (25, 30), (40, 35)], [])));
		var doc = DXFLibrary.Reader.Read(input, TestContext.Current.CancellationToken);
		var shape = Assert.IsType<SplineTool>(DXFImportExportExtended.DrawSPLineDXF(Assert.Single(doc.entities.method_12().OfType<DXFLibrary.SpLine>())));
		var points = shape.GetPolylinePoints(isAllPoints: true);
		Assert.Contains(points, point => point.XWhole == 15 && point.YWhole == 40);
		Assert.Contains(points, point => point.XWhole is > 7 and < 10 && point.YWhole > 36);
	}

	[Fact]
	public void RoundTripsTheWrappedControlsAndGeometryOfAPeriodicDxfSpline()
	{
		var temporary = Directory.CreateTempSubdirectory("steelscam-spline-periodic-");
		try
		{
			var token = TestContext.Current.CancellationToken;
			var controls = new (double X, double Y)[] { (30, 30), (0, 30), (0, 0), (30, 0), (30, 30), (0, 30) };
			string source = Path.Combine(temporary.FullName, "periodic.dxf");
			File.WriteAllText(source, SplineDxf([-2, -1, 0, 1, 2, 3, 4, 5, 6], controls, [], flags: 3,
				otherEntities: "0\nCIRCLE\n10\n15\n20\n15\n40\n2\n"));
			var drawing = StaticCanvas.OpenFile(source, token);
			Check(drawing);
			string target = Path.Combine(temporary.FullName, "saved.dxf");
			Assert.True(new DXFImportExportExtended(CommonEnums.eMeasurementUnit.MM).Save(drawing, target));
			Check(StaticCanvas.OpenFile(target, token));
			using var stream = File.OpenRead(target);
			var saved = Assert.Single(CadDrawing.Read(stream, token).Entities.OfType<Spline>());
			Assert.True(saved.IsClosedPeriodic);
			Assert.Equal(controls.Skip(2).ToArray(), saved.ControlPoints.Select(point => (point.X, point.Y)).ToArray());
			Assert.Equal(new double[] { -2, -1, 0, 1, 2, 3, 4, 5, 6 }, saved.Knots);
		}
		finally
		{
			temporary.Delete(recursive: true);
		}

		static void Check(List<IDrawObject> drawing)
		{
			var spline = Assert.Single(drawing.OfType<SplineTool>());
			var points = spline.GetPolylinePoints(isAllPoints: true);
			Assert.Equal((15.0, 30.0), (points[0].XWhole, points[0].YWhole));
			Assert.Equal((points[0].XWhole, points[0].YWhole), (points[^1].XWhole, points[^1].YWhole));
			var paths = ShapeHelper.ConvertShapesToLineCurveCirclEllipseOnly(ShapeHelper.ConvertSplinesToPolylines(drawing));
			Assert.NotNull(PartTransferGeometry.Check(paths));
			var part = new CAMShapeTool(paths.CloneWithSameId());
			Assert.Single(part.CAMShapeParam.ClosedShapeInnerObjects);
		}
	}

	[Fact]
	public void KeepsAClampedClosedSplineInWcsWithANegativeNormal()
	{
		const string normal = "210\n0\n220\n0\n230\n-1\n";
		string source = SplineDxf([-2, -2, -2, -1, 0, 0, 0], [(35, 25), (20, 60), (50, 60), (35, 25)], [], flags: 9);
		int firstKnot = source.IndexOf("40\n-2\n", StringComparison.Ordinal);
		source = source.Insert(firstKnot, normal);
		using var input = new MemoryStream(Encoding.ASCII.GetBytes(source));
		var doc = DXFLibrary.Reader.Read(input, TestContext.Current.CancellationToken);
		var shape = Assert.IsType<SplineTool>(DXFImportExportExtended.DrawSPLineDXF(Assert.Single(doc.entities.method_12().OfType<DXFLibrary.SpLine>())));
		var points = shape.GetPolylinePoints(isAllPoints: true);
		Assert.Equal((35.0, 25.0), (points[0].XWhole, points[0].YWhole));
		Assert.Equal(points[0], points[^1]);
		Assert.Contains(points, point => point.XWhole < 30 && point.YWhole > 40);
		Assert.True(Assert.IsType<Spline>(shape.GetNetDXFEntity()).IsClosed);
	}

	[Theory]
	[InlineData("40\nNaN", "40\n0")]
	[InlineData("40\n-1", "40\n1")]
	[InlineData("72\n7", "72\n6")]
	[InlineData("71\n10", "71\n2")]
	[InlineData("70\n2", "70\n0")]
	[InlineData("70\n1", "70\n0")]
	[InlineData("30\n2", "30\n0")]
	[InlineData("20\nInfinity", "20\n0")]
	[InlineData("41\n0", "41\n1")]
	public void RejectsAnInvalidSplineAtTheDxfEntity(string replacement, string original)
	{
		string source = CreateSplineDxf("41\n1\n41\n1\n41\n1\n10\n100\n20\n0\n30\n0\n10\n100\n20\n100\n30\n0\n10\n0\n20\n100\n30\n0");
		int index = source.LastIndexOf(original + "\n", StringComparison.Ordinal);
		Assert.True(index >= 0);
		using var input = new MemoryStream(Encoding.ASCII.GetBytes(source[..index] + replacement + source[(index + original.Length)..]));
		Assert.Throws<InvalidDataException>(() => DXFLibrary.Reader.Read(input, TestContext.Current.CancellationToken));
	}

	[Fact]
	public void AppliesNegativeInsertRotationToBlockGeometry()
	{
		var block = new DXFLibrary.Block();
		block.AddEntity(new DXFLibrary.Line(0, 0, 10, 0, 0));
		block.SetName("ROTATED");
		var blocks = new DXFLibrary.Blocks();
		blocks.addBlock(block);

		var insert = new DXFLibrary.Insert("ROTATED", 0, 0, 0, 0, 0, 1, 1, 1, -90);
		var insertTool = Assert.IsType<InsertTool>(DXFImportExportExtended.DrawInsertDXF(insert, blocks, bool_0: false));
		var line = Assert.IsType<LineTool>(Assert.Single(insertTool.InsertParam.InsertObjects));

		Assert.Equal(0, line.LineParam.StartPoint.XWhole, 8);
		Assert.Equal(0, line.LineParam.StartPoint.YWhole, 8);
		Assert.Equal(0, line.LineParam.EndPoint.XWhole, 8);
		Assert.Equal(-10, line.LineParam.EndPoint.YWhole, 8);
	}

	[Theory]
	[InlineData("Absent", "")]
	[InlineData("Body", "30\n-2\n")]
	[InlineData("Body", "70\n2\n44\n100\n")]
	public void InvalidBlockReferencesCannotSilentlyDropGeometry(string blockName, string extraGroups)
	{
		var directory = Directory.CreateTempSubdirectory("steelscam-dxf-insert-");
		try
		{
			var path = Path.Combine(directory.FullName, "fixture.DXF");
			File.WriteAllText(path, $"0\nSECTION\n2\nBLOCKS\n0\nBLOCK\n2\nBody\n0\nLINE\n10\n0\n20\n0\n11\n10\n21\n0\n0\nENDBLK\n0\nENDSEC\n0\nSECTION\n2\nENTITIES\n0\nINSERT\n2\n{blockName}\n{extraGroups}0\nENDSEC\n0\nEOF\n");
			var error = Assert.Throws<InvalidDataException>(() => StaticCanvas.OpenFile(path, TestContext.Current.CancellationToken));
			Assert.Contains(blockName, error.Message);
		}
		finally
		{
			directory.Delete(recursive: true);
		}
	}

	[Theory]
	[InlineData(2, true)]
	[InlineData(33, false)]
	public void ReadingNestedBlocksStopsAtCyclesAndTheDepthLimit(int depth, bool cycle)
	{
		var directory = Directory.CreateTempSubdirectory("steelscam-dxf-nesting-");
		try
		{
			var path = Path.Combine(directory.FullName, "fixture.DXF");
			var contents = new StringBuilder("0\nSECTION\n2\nBLOCKS\n");
			for (int i = 0; i < depth; i++)
			{
				contents.Append($"0\nBLOCK\n2\nBlock{i}\n");
				if (i < depth - 1)
					contents.Append($"0\nINSERT\n2\nblock{i + 1}\n");
				else if (cycle)
					contents.Append("0\nINSERT\n2\nblock0\n");
				contents.Append("0\nENDBLK\n");
			}
			contents.Append("0\nENDSEC\n0\nSECTION\n2\nENTITIES\n0\nINSERT\n2\nBLOCK0\n0\nENDSEC\n0\nEOF\n");
			File.WriteAllText(path, contents.ToString());
			var error = Assert.Throws<InvalidDataException>(() => StaticCanvas.OpenFile(path, TestContext.Current.CancellationToken));
			Assert.Contains(cycle ? "block0" : "block32", error.Message);
		}
		finally
		{
			directory.Delete(recursive: true);
		}
	}

	[Fact]
	public void NonUniformBlockScalingKeepsBothAxesOfTheEllipseOnSave()
	{
		var directory = Directory.CreateTempSubdirectory("steelscam-ellipse-block-");
		try
		{
			var circle = new Circle(new Vector2(4, 8), 10);
			var block = new netDxf.Blocks.Block("CircleBlock", [circle]);
			var document = new DxfDocument();
			document.AddEntity(new Insert(block, new Vector2(100, 200))
			{
				Rotation = 90,
				Scale = new Vector3(-2, 0.5, 1)
			});
			var source = Path.Combine(directory.FullName, "source.DXF");
			Assert.True(document.Save(source));
			var drawing = StaticCanvas.OpenFile(source, TestContext.Current.CancellationToken);
			AssertEllipse(drawing);

			var saved = Path.Combine(directory.FullName, "saved.DXF");
			Assert.True(new DXFImportExportExtended().Save(drawing, saved));
			AssertEllipse(StaticCanvas.OpenFile(saved, TestContext.Current.CancellationToken));
		}
		finally
		{
			directory.Delete(recursive: true);
		}

		static void AssertEllipse(List<IDrawObject> drawing)
		{
			var insert = Assert.IsType<InsertTool>(Assert.Single(drawing));
			var ellipse = Assert.IsType<EllipseTool>(Assert.Single(insert.InsertParam.InsertObjects)).EllipseParam;
			Assert.Equal(96, ellipse.CenterPoint.XWhole, 6);
			Assert.Equal(192, ellipse.CenterPoint.YWhole, 6);
			Assert.Equal(20, ellipse.XRadius, 6);
			Assert.Equal(5, ellipse.YRadius, 6);
			Assert.Equal(90, ellipse.Angle, 6);
			Assert.True(ellipse.IsFullEllipse);
		}
	}

	[Theory]
	[InlineData("0", "2.5")]
	[InlineData("-2.5", "-2.5")]
	[InlineData("NaN", "0")]
	public void DoesNotDiscardLineZWhenImportingADxf(string startZ, string endZ)
	{
		const string start = "0\nSECTION\n2\nENTITIES\n0\nLINE\n10\n1\n20\n2\n";
		string contents = start + $"30\n{startZ}\n11\n10\n21\n12\n31\n{endZ}\n0\nENDSEC\n0\nEOF\n";
		using var input = new MemoryStream(Encoding.ASCII.GetBytes(contents));
		Assert.Throws<InvalidDataException>(() => DXFLibrary.Reader.Read(input, TestContext.Current.CancellationToken));
	}

	private static string CreateSplineDxf(string controlPointData)
	{
		return $"0\nSECTION\n2\nENTITIES\n0\nSPLINE\n70\n0\n71\n2\n72\n6\n73\n3\n40\n0\n40\n0\n40\n0\n40\n1\n40\n1\n40\n1\n{controlPointData}\n0\nENDSEC\n0\nEOF\n";
	}

	private static string SplineDxf(double[] knots, (double X, double Y)[] controls, double[] weights, int flags = 0, string otherEntities = "", int degree = 2)
	{
		var groups = new StringBuilder(FormattableString.Invariant(
			$"0\nSECTION\n2\nHEADER\n9\n$ACADVER\n1\nAC1015\n9\n$INSUNITS\n70\n4\n0\nENDSEC\n0\nSECTION\n2\nENTITIES\n0\nSPLINE\n71\n{degree}\n70\n{flags}\n72\n{knots.Length}\n73\n{controls.Length}\n"));
		foreach (double knot in knots)
			groups.Append(FormattableString.Invariant($"40\n{knot:R}\n"));
		foreach (double weight in weights)
			groups.Append(FormattableString.Invariant($"41\n{weight:R}\n"));
		foreach (var (x, y) in controls)
			groups.Append(FormattableString.Invariant($"10\n{x:R}\n20\n{y:R}\n30\n0\n"));
		return groups.Append(otherEntities).Append("0\nENDSEC\n0\nEOF\n").ToString();
	}

    [Fact]
    public void ReadsLegacyR12EntitiesInTurkishCulture()
    {
        var originalCulture = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("tr-TR");
            using var input = File.OpenRead(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Cad", "legacy-r12.DXF"));
            var document = DXFLibrary.Reader.Read(input, TestContext.Current.CancellationToken);
            Assert.True(input.CanRead);
            Assert.Contains("Steel's CAM", document.CreatedBy);
            var entities = document.entities.method_12().Cast<DXFLibrary.Entity>().ToArray();
            Assert.Collection(entities,
                entity =>
                {
                    var line = Assert.IsType<DXFLibrary.Line>(entity);
                    Assert.Equal((1.25, -7.5, 13.75, -7.5), (line.StartX, line.StartY, line.EndX, line.EndY));
                },
                entity =>
                {
                    var circle = Assert.IsType<DXFLibrary.Circle>(entity);
                    Assert.Equal((8.25, 10.5, 2.75), (circle.X, circle.Y, circle.Radius));
                },
                entity =>
                {
                    var arc = Assert.IsType<DXFLibrary.Arc>(entity);
                    Assert.Equal((8.25, 10.5, 4.25, 350.0, 25.0), (arc.X, arc.Y, arc.Radius, arc.StartAngle, arc.EndAngle));
                });
        }
        finally
        {
            CultureInfo.CurrentCulture = originalCulture;
        }
    }

    [Theory]
    [InlineData("not a DXF drawing")]
    [InlineData("0\nSECTION\n2\nCLASSES\n")]
    [InlineData("0\nSECTION\n2\nENTITIES\n0\nLINE\n10\n1.25\n")]
    public void InvalidOrTruncatedDrawingsFailWithoutClosingTheInput(string content)
    {
        using var input = new MemoryStream(Encoding.ASCII.GetBytes(content));
        Assert.Throws<InvalidDataException>(() => DXFLibrary.Reader.Read(input, TestContext.Current.CancellationToken));
        Assert.True(input.CanRead);
    }

	[Fact]
	public void DesktopOpenRejectsACompleteEntityFollowedByAnInvalidFileEnding()
	{
		var directory = Directory.CreateTempSubdirectory("steelscam-invalid-dxf-");
		try
		{
			var path = Path.Combine(directory.FullName, "bad-ending.dxf");
			File.WriteAllText(path, "0\nSECTION\n2\nENTITIES\n0\nLINE\n8\n0\n10\n1\n20\n2\n11\n3\n21\n4\n" +
				"0\nENDSEC\ninvalid\nEOF\n");

			Assert.Throws<InvalidDataException>(() => StaticCanvas.OpenFile(path, TestContext.Current.CancellationToken));
		}
		finally
		{
			directory.Delete(recursive: true);
		}
	}

    [Fact]
    public void ExportReplacesAnExistingFileAndPreservesLegacyCommentsAndCoordinates()
    {
        var directory = Directory.CreateTempSubdirectory("steelscam-dxf-");
        try
        {
            var path = Path.Combine(directory.FullName, "ölçü.dxf");
            File.WriteAllText(path, "previous file");
            var document = new DxfDocument();
            var line = new Line(new Vector2(1.25, -7.5), new Vector2(13.75, -7.5));
            line.SetDxfComment("cutting");
            document.AddEntity(line);

            Assert.True(DxfExportCompatibility.Save(document, path));
            Assert.Contains("\n999\ncutting\n", File.ReadAllText(path).ReplaceLineEndings("\n"));
            Assert.Single(Directory.EnumerateFiles(directory.FullName));
            var reopened = DxfDocument.Load(path);
            var savedLine = Assert.Single(reopened.Entities.Lines);
            Assert.Equal(line.StartPoint, savedLine.StartPoint);
            Assert.Equal(line.EndPoint, savedLine.EndPoint);
            using var stream = File.OpenRead(path);
            var imported = DXFLibrary.Reader.Read(stream, TestContext.Current.CancellationToken);
            var legacyLine = Assert.Single(imported.entities.method_12().OfType<DXFLibrary.Line>());
            Assert.Equal((1.25, -7.5, 13.75, -7.5), (legacyLine.StartX, legacyLine.StartY, legacyLine.EndX, legacyLine.EndY));
            Assert.Equal("cutting", legacyLine.Comment);
        }
        finally
        {
            directory.Delete(recursive: true);
        }
    }

	[Fact]
	public void FailedDesktopDxfSaveKeepsTheDrawingDirtyAndCanBeRetried()
	{
		var directory = Directory.CreateTempSubdirectory("steelscam-dxf-save-");
		try
		{
			var model = new DataModel();
			var line = LineTool.GetLine(new LineParameter(new UnitPoint(0, 0), new UnitPoint(25, 5)));
			model.AddObject(model.ActiveLayer, line);
			Assert.True(model.IsDirty);
			var blocked = directory.CreateSubdirectory("blocked.DXF");
			var existing = Path.Combine(blocked.FullName, "sentinel.txt");
			File.WriteAllText(existing, "keep");
			Assert.Throws<IOException>(() => model.Save(blocked.FullName));
			Assert.True(model.IsDirty);
			Assert.Equal("keep", File.ReadAllText(existing));
			Assert.Equal(blocked.FullName, Assert.Single(Directory.EnumerateFileSystemEntries(directory.FullName)));

			var saved = Path.Combine(directory.FullName, "drawing.dxf");
			File.Copy(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Cad", "legacy-r12.DXF"), saved);
			model.Save(saved);
			Assert.False(model.IsDirty);
			Assert.Equal(2, Directory.EnumerateFileSystemEntries(directory.FullName).Count());
			var reopened = Assert.IsType<LineTool>(Assert.Single(StaticCanvas.OpenFile(saved, TestContext.Current.CancellationToken)));
			Assert.Equal((25, 5), (reopened.LineParam.EndPoint.XWhole, reopened.LineParam.EndPoint.YWhole));
		}
		finally
		{
			directory.Delete(recursive: true);
		}
	}
}
