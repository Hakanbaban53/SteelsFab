using SteelsCAM.CadCam.Shared.Canvases;
using SteelsCAM.CadCam.Shared.Core;
using SteelsCAM.CadCam.Shared.ImportExport;
using SteelsCAM.CadCam.Shared.ShapeHelpers;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using netDxf;
using netDxf.Blocks;
using netDxf.Entities;
using netDxf.Header;
using netDxf.Units;
using SteelsCAM.CadCam.CAM.Parts;
using Xunit;
using DXFLibrary = SteelsCAM.CadCam.Shared.DXFLibrary;

namespace SteelsCAM.Tests
{
    /// <summary>Dxf export tests.</summary>
    public sealed class DxfExportTests
    {
        /// <summary>Saves modern blocks with only exportable children.</summary>
        [Fact]
        public void SavesModernBlocksWithOnlyExportableChildren()
        {
            DirectoryInfo temporary = Directory.CreateTempSubdirectory("steelscam-dxf-block-children-");
            try
            {
                UnitPoint origin = new(0, 0);
                UnitPoint end = new(12, 0);
                LineTool line = LineTool.GetLine(new LineParameter(origin, end));
                GuideTool guide = GuideTool.GetGuide(new GuideParameter());
                InsertTool insert = InsertTool.GetInsert(new InsertParameter(0, 0, [line, guide], moveObjects: false));
                DXFImportExportExtended exporter = new(CommonEnums.EMeasurementUnit.INCH);
                string output = Path.Combine(temporary.FullName, "nested", "drawing.dxf");

                Assert.True(exporter.Save([insert, guide], output));

                Insert saved = Assert.IsType<Insert>(Assert.Single(DxfDocument.Load(output).Entities.All));
                Line savedLine = Assert.IsType<Line>(Assert.Single(saved.Block.Entities));
                Assert.Equal(0, savedLine.StartPoint.X);
                Assert.Equal(end.XWhole, savedLine.EndPoint.X);
            }
            finally
            {
                temporary.Delete(recursive: true);
            }
        }

        /// <summary>Builds dimension blocks without non exportable children.</summary>
        [Fact]
        public void BuildsDimensionBlocksWithoutNonExportableChildren()
        {
            UnitPoint first = new(10, 5);
            UnitPoint second = new(60, 5);
            UnitPoint location = new(10, 25);
            LineTool line = LineTool.GetLine(new LineParameter(first, second));
            GuideTool guide = GuideTool.GetGuide(new GuideParameter());
            DimensionParameter parameters = new(first, second, location, CommonEnums.DimensionType.Horizontal,
                [line, guide], "50");
            DimensionTool dimension = DimensionTool.GetDimesion(parameters);

            LinearDimension exported = Assert.IsType<LinearDimension>(dimension.GetNetDxfDimension("*D1"));

            Line savedLine = Assert.IsType<Line>(Assert.Single(exported.Block.Entities));
            Assert.Equal(first.XWhole, savedLine.StartPoint.X);
            Assert.Equal(second.XWhole, savedLine.EndPoint.X);
        }

        /// <summary>Hatch with an unexportable boundary does not fill the remaining loops.</summary>
        [Fact]
        public void HatchWithAnUnexportableBoundaryDoesNotFillTheRemainingLoops()
        {
            CircleTool circle = CircleTool.GetCircle(new CircleParameter(new UnitPoint(25, 25), 10));
            GuideTool guide = GuideTool.GetGuide(new GuideParameter());
            JoinTool outer = JoinTool.GetJoinTool(new JointToolParameter { DrawingObjects = [circle] });
            JoinTool inner = JoinTool.GetJoinTool(new JointToolParameter { DrawingObjects = [guide] });
            JoinTool hatch = JoinTool.GetJoinTool(new JointToolParameter { DrawingObjects = [outer, inner] });
            hatch.IsDxfHatch = true;

            Assert.Null(hatch.GetNetDXFEntity());

            Assert.True(hatch.JointToolParameter.DrawingObjects.Remove(inner));
            Hatch exported = Assert.IsType<Hatch>(hatch.GetNetDXFEntity());
            _ = Assert.Single(exported.BoundaryPaths);
        }

        /// <summary>Imports marking groups with or without an identifier.</summary>
        [Theory]
        [InlineData("MarkGroupId|part-17", "part-17")]
        [InlineData("MarkGroupId|", "")]
        public void ImportsMarkingGroupsWithOrWithoutAnIdentifier(string comment, string expectedGroup)
        {
            DXFLibrary.Line source = new(0, 0, 30, 0, 7, comment);

            LineTool line = Assert.IsType<LineTool>(DXFImportExportExtended.DrawLineDXF(source));

            Assert.Equal(expectedGroup, line.MarkingGroupId ?? string.Empty);
            Assert.Equal(new UnitPoint(30, 0), line.LineParam.EndPoint);
        }

        /// <summary>Connects reversed dxf edges and skips geometry without points.</summary>
        [Fact]
        public void ConnectsReversedDxfEdgesAndSkipsGeometryWithoutPoints()
        {
            UnitPoint origin = new(0, 0);
            UnitPoint corner = new(10, 0);
            UnitPoint rightEnd = new(10, 10);
            UnitPoint leftEnd = new(-5, 0);
            LineTool first = LineTool.GetLine(new LineParameter(origin, corner));
            LineTool reversedTail = LineTool.GetLine(new LineParameter(rightEnd, corner));
            LineTool reversedHead = LineTool.GetLine(new LineParameter(origin, leftEnd));
            GuideTool empty = GuideTool.GetGuide(new GuideParameter());

            CloseShapeTool chain = Assert.Single(DXFImportExportExtended.GetConnectedShapes([empty, first, reversedTail, reversedHead], 0.01));
            List<IDrawObject> edges = chain.CloseShapeParam.DrawingObjects;

            Assert.Equal([reversedHead.Id, first.Id, reversedTail.Id], edges.Select(edge => edge.Id));
            Assert.Equal(leftEnd, Assert.IsType<LineTool>(edges[0]).LineParam.StartPoint);
            Assert.Equal(rightEnd, Assert.IsType<LineTool>(edges[^1]).LineParam.EndPoint);
        }

        /// <summary>Opens dxf cam part with cutting contour and separate marking.</summary>
        [Fact]
        public void OpensDxfCamPartWithCuttingContourAndSeparateMarking()
        {
            DirectoryInfo directory = Directory.CreateTempSubdirectory("steelscam-dxf-cam-part-");
            try
            {
                UnitPoint lowerLeft = new(10, 10);
                UnitPoint lowerRight = new(50, 10);
                UnitPoint upperRight = new(50, 50);
                UnitPoint upperLeft = new(10, 50);
                LineTool mark = LineTool.GetLine(new LineParameter(new UnitPoint(22, 22), new UnitPoint(32, 22)));
                mark.OperationMode.Mode = CommonEnums.EOperationMode.Marking;
                LineTool leadIn = LineTool.GetLine(new LineParameter(new UnitPoint(4, 10), lowerLeft));
                LineTool leadOut = LineTool.GetLine(new LineParameter(lowerLeft, new UnitPoint(4, 20)));
                List<IDrawObject> drawing =
                [
                    mark, leadIn,
                    LineTool.GetLine(new LineParameter(lowerLeft, lowerRight)),
                    LineTool.GetLine(new LineParameter(lowerRight, upperRight)),
                    LineTool.GetLine(new LineParameter(upperRight, upperLeft)),
                    LineTool.GetLine(new LineParameter(upperLeft, lowerLeft)),
                    leadOut
                ];
                string path = Path.Combine(directory.FullName, "part.dxf");
                DXFImportExportExtended importer = new(CommonEnums.EMeasurementUnit.MM)
                {
                    CancellationToken_0 = TestContext.Current.CancellationToken
                };
                Assert.True(importer.Save(drawing, path));

                CAMShapeTool part = Assert.Single(importer.OpenCamShapes(path));

                Assert.Equal(4, part.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.Count);
                LineTool marking = Assert.IsType<LineTool>(Assert.Single(
                    Assert.Single(part.CAMShapeParam.MarkingShapes).CloseShapeParam.DrawingObjects));
                Assert.Equal(mark.LineParam.StartPoint, marking.LineParam.StartPoint);
                Assert.Equal(mark.LineParam.EndPoint, marking.LineParam.EndPoint);
                Assert.Equal(CommonEnums.EOperationMode.Marking, marking.OperationMode.Mode);
            }
            finally
            {
                directory.Delete(recursive: true);
            }
        }

        /// <summary>Keeps planar dxf point in world coordinates through cad and cam.</summary>
        [Theory]
        [InlineData("230\n-1\n")]
        [InlineData("210\n0.6\n230\n0.8\n")]
        public void KeepsPlanarDxfPointInWorldCoordinatesThroughCadAndCam(string normal)
        {
            const double x = -12.123456789;
            const double y = 36.987654321;
            DirectoryInfo temporary = Directory.CreateTempSubdirectory("steelscam-dxf-point-");
            try
            {
                string source = Path.Combine(temporary.FullName, "mark.dxf");
                File.WriteAllText(source, "0\nSECTION\n2\nHEADER\n9\n$ACADVER\n1\nAC1009\n0\nENDSEC\n" +
                    "0\nSECTION\n2\nENTITIES\n0\nPOINT\n8\n0\n" +
                    FormattableString.Invariant($"20\n{y:R}\n30\n0\n10\n{x:R}\n") + normal + "0\nENDSEC\n0\nEOF\n");
                CancellationToken token = TestContext.Current.CancellationToken;
                PointTool mark = Assert.IsType<PointTool>(Assert.Single(StaticCanvas.OpenFile(source, token)));
                Assert.Equal(x, mark.PointParam.Point.XWhole, 9);
                Assert.Equal(y, mark.PointParam.Point.YWhole, 9);

                string savedR12 = Path.Combine(temporary.FullName, "saved-r12.dxf");
                DXFImportExportExtended exporter = new(CommonEnums.EMeasurementUnit.MM);
                Assert.True(exporter.Save([mark], savedR12));
                mark.AssignProductionRole(ProductionRole.Marking);
                string savedModern = Path.Combine(temporary.FullName, "saved-modern.dxf");
                Assert.True(exporter.Save([mark], savedModern));

                foreach (string file in new[] { source, savedR12, savedModern })
                {
                    using FileStream input = File.OpenRead(file);
                    Point independent = Assert.IsType<Point>(Assert.Single(CadDrawing.Read(input, token).Entities));
                    Assert.Equal(x, independent.Position.X, 9);
                    Assert.Equal(y, independent.Position.Y, 9);
                }

                PointTool reopened = Assert.IsType<PointTool>(Assert.Single(StaticCanvas.OpenFile(savedModern, token)));
                Assert.Equal(ProductionRole.Marking, reopened.EffectiveProductionRole);
                IDrawObject outer = ShapeFactory.CreateShape(CommonEnums.EShape.Circle, new CircleParameter(new UnitPoint(-12, 37), 20));
                List<IDrawObject> segments = ShapeHelper.ConvertShapesToLineCurveCirclEllipseOnly([outer, reopened]);
                PartTransferGeometry? validation = PartTransferGeometry.Check(segments);
                Assert.NotNull(validation);
                CAMShapeTool part = new(segments.CloneWithSameId());
                Assert.True(validation.Matches([part], 0.1));
                IDrawObject marking = Assert.Single(Assert.Single(part.CAMShapeParam.MarkingShapes).CloseShapeParam.DrawingObjects);
                UnitPoint center = marking is LineTool line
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

        /// <summary>Rejects dxf point with depth or invalid coordinates.</summary>
        [Theory]
        [InlineData("30\n0.001\n")]
        [InlineData("39\n0.5\n")]
        [InlineData("230\nNaN\n")]
        [InlineData("230\n0\n")]
        [InlineData("10\nInfinity\n")]
        public void RejectsDxfPointWithDepthOrInvalidCoordinates(string group)
        {
            string source = "0\nSECTION\n2\nENTITIES\n0\nPOINT\n10\n-1\n20\n2\n" + group + "0\nENDSEC\n0\nEOF\n";
            using MemoryStream input = new(Encoding.ASCII.GetBytes(source));
            _ = Assert.Throws<InvalidDataException>(() => DXFLibrary.Reader.Read(input, TestContext.Current.CancellationToken));
        }

        /// <summary>Reads legacy polyline closure and planar reflection through cam.</summary>
        [Theory]
        [InlineData(0, false)]
        [InlineData(1, false)]
        [InlineData(-1, true)]
        public void ReadsLegacyPolylineClosureAndPlanarReflectionThroughCam(int bulge, bool repeatedLastVertex)
        {
            const double left = 1000000.1234567;
            const double right = left + 20;
            DirectoryInfo temporary = Directory.CreateTempSubdirectory("steelscam-legacy-polyline-");
            try
            {
                string source = Path.Combine(temporary.FullName, "legacy.dxf");
                string saved = Path.Combine(temporary.FullName, "saved.dxf");
                File.WriteAllText(source,
                    "0\nSECTION\n2\nHEADER\n9\n$ACADVER\n1\nAC1009\n0\nENDSEC\n0\nSECTION\n2\nENTITIES\n" +
                    "0\nPOLYLINE\n8\n0\n66\n1\n70\n129\n230\n-1\n" +
                    Vertex(left, 0, bulge) + Vertex(right, 0) + Vertex(right, 20) + Vertex(left, 20) +
                    (repeatedLastVertex ? Vertex(left, 0) : "") + "0\nSEQEND\n0\nENDSEC\n0\nEOF\n");
                CancellationToken token = TestContext.Current.CancellationToken;
                using (FileStream input = File.OpenRead(source))
                {
                    Polyline2D independent = Assert.IsType<Polyline2D>(Assert.Single(CadDrawing.Read(input, token).Entities));
                    Assert.True(independent.IsClosed);
                    Assert.Equal(left, independent.Vertexes[0].Position.X, 8);
                    Assert.Equal(bulge, independent.Vertexes[0].Bulge);
                }
                List<IDrawObject> drawing = StaticCanvas.OpenFile(source, token);
                AssertPart(drawing);
                Assert.True(new DXFImportExportExtended(CommonEnums.EMeasurementUnit.MM).Save(drawing, saved));
                AssertPart(StaticCanvas.OpenFile(saved, token));
            }
            finally
            {
                temporary.Delete(recursive: true);
            }

            static string Vertex(double x, double y, int bulge = 0)
            {
                return FormattableString.Invariant($"0\nVERTEX\n8\n0\n20\n{y:R}\n10\n{x:R}\n42\n{bulge}\n");
            }

            void AssertPart(List<IDrawObject> drawing)
            {
                List<IDrawObject> segments = ShapeHelper.ConvertShapesToLineCurveCirclEllipseOnly(drawing);
                Assert.Equal(4, segments.Count);
                PartTransferGeometry? validation = PartTransferGeometry.Check(segments);
                Assert.NotNull(validation);
                CAMShapeTool part = new(segments.CloneWithSameId());
                Assert.True(validation.Matches([part], 0.1));
                Assert.Equal(-right, segments.Min(edge => edge.Minimum().XWhole), 8);
                Assert.Equal(-left, segments.Max(edge => edge.Maximum().XWhole), 8);
                Assert.Equal(60 + (bulge == 0 ? 20 : 10 * Math.PI), segments.Sum(Utils.CalculatePerimeter), 8);
            }
        }

        /// <summary>Rejects legacy polyline geometry outside the supported planar centerline.</summary>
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
            using MemoryStream input = new(Encoding.ASCII.GetBytes(data));
            _ = Assert.Throws<InvalidDataException>(() => DXFLibrary.Reader.Read(input, TestContext.Current.CancellationToken));
        }

        /// <summary>Opens planar wcs polyline written by earlier desktop versions.</summary>
        [Fact]
        public void OpensPlanarWcsPolylineWrittenByEarlierDesktopVersions()
        {
            const double x = 1234567.1234567;
            DirectoryInfo temporary = Directory.CreateTempSubdirectory("steelscam-wcs-polyline-");
            try
            {
                string source = Path.Combine(temporary.FullName, "polyline-3d.dxf");
                DxfDocument document = new(DxfVersion.AutoCad2000);
                document.AddEntity(new Polyline3D([new Vector3(x, 0, 0), new Vector3(x + 20, 0, 0),
                    new Vector3(x + 20, 20, 0), new Vector3(x, 20, 0), new Vector3(x, 0, 0)]));
                Assert.True(document.Save(source));
                List<IDrawObject> drawing = StaticCanvas.OpenFile(source, TestContext.Current.CancellationToken);
                List<IDrawObject> segments = ShapeHelper.ConvertShapesToLineCurveCirclEllipseOnly(drawing);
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

        /// <summary>Exports planar polyline closure and precision in legacy and modern dxf.</summary>
        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void ExportsPlanarPolylineClosureAndPrecisionInLegacyAndModernDxf(bool closed)
        {
            const double x = 1234567.1234567;
            List<UnitPoint> points = [new(x, 0), new(x + 20, 0), new(x + 20, 20), new(x, 20)];
            if (closed)
            {
                points.Add(points[0]);
            }

            IDrawObject shape = ShapeFactory.CreateShape(CommonEnums.EShape.PolyLine, new PolyLineParameter([.. points]));
            DirectoryInfo temporary = Directory.CreateTempSubdirectory("steelscam-polyline-format-");
            try
            {
                CancellationToken token = TestContext.Current.CancellationToken;
                DXFImportExportExtended exporter = new(CommonEnums.EMeasurementUnit.MM);
                string legacy = Path.Combine(temporary.FullName, "legacy.dxf");
                string modern = Path.Combine(temporary.FullName, "modern.dxf");
                Assert.True(exporter.Save([shape], legacy));
                shape.ProductionRole = ProductionRole.Cut;
                Assert.True(exporter.Save([shape], modern));
                foreach (string file in new[] { legacy, modern })
                {
                    using FileStream input = File.OpenRead(file);
                    Polyline2D polyline = Assert.IsType<Polyline2D>(Assert.Single(CadDrawing.Read(input, token).Entities));
                    Assert.Equal(closed, polyline.IsClosed);
                    Assert.Equal(4, polyline.Vertexes.Count);
                    Assert.Equal(x, polyline.Vertexes[0].Position.X, 8);
                    List<IDrawObject> drawing = StaticCanvas.OpenFile(file, token);
                    List<IDrawObject> segments = ShapeHelper.ConvertShapesToLineCurveCirclEllipseOnly(drawing);
                    Assert.Equal(closed ? 4 : 3, segments.Count);
                    Assert.Equal(closed ? 80 : 60, segments.Sum(Utils.CalculatePerimeter), 8);
                }
            }
            finally
            {
                temporary.Delete(recursive: true);
            }
        }

        /// <summary>Keeps fractional chord precision in polyline arcs.</summary>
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
            DirectoryInfo temporary = Directory.CreateTempSubdirectory("steelscam-dxf-bulge-precision-");
            try
            {
                string source = Path.Combine(temporary.FullName, "quarter-arc.dxf");
                string saved = Path.Combine(temporary.FullName, "saved.dxf");
                File.WriteAllText(source, "0\nSECTION\n2\nENTITIES\n" + polyline + "0\nENDSEC\n0\nEOF\n");
                CancellationToken token = TestContext.Current.CancellationToken;
                List<IDrawObject> drawing = StaticCanvas.OpenFile(source, token);
                AssertArc(drawing);
                Assert.True(new DXFImportExportExtended(CommonEnums.EMeasurementUnit.MM).Save(drawing, saved));
                AssertArc(StaticCanvas.OpenFile(saved, token));
            }
            finally
            {
                temporary.Delete(recursive: true);
            }

            void AssertArc(List<IDrawObject> drawing)
            {
                IDrawObject shape = Assert.Single(drawing);
                ArcParameter arc = Assert.IsType<ArcTool>(shape is JoinTool join
                    ? Assert.Single(join.JointToolParameter.DrawingObjects) : shape).ArcParam;
                Assert.Equal(startX, arc.CenterPoint.XWhole, 10);
                Assert.Equal(endY, arc.CenterPoint.YWhole, 10);
                Assert.Equal(radius, arc.Radius, 10);
                Assert.Equal(90, arc.SweepAngle, 8);
            }
        }

        /// <summary>Keeps closed lightweight polyline bulges and extrusion in cam.</summary>
        [Theory]
        [InlineData(1, 1, false)]
        [InlineData(-1, 1, false)]
        [InlineData(-1, -1, true)]
        public void KeepsClosedLightweightPolylineBulgesAndExtrusionInCam(int normal, int bulge, bool repeatedLastVertex)
        {
            DirectoryInfo directory = Directory.CreateTempSubdirectory("steelscam-dxf-lightweight-");
            try
            {
                string source = Path.Combine(directory.FullName, "outline.dxf");
                string saved = Path.Combine(directory.FullName, "saved.dxf");
                File.WriteAllText(source, $"0\nSECTION\n2\nENTITIES\n0\nLWPOLYLINE\n8\n0\n90\n{(repeatedLastVertex ? 5 : 4)}\n" +
                    $"70\n129\n10\n3\n20\n0\n42\n{bulge}\n10\n23\n20\n0\n10\n23\n20\n20\n10\n3\n20\n20\n" +
                    (repeatedLastVertex ? "10\n3\n20\n0\n" : "") + $"230\n{normal}\n0\nENDSEC\n0\nEOF\n");
                CancellationToken token = TestContext.Current.CancellationToken;
                List<IDrawObject> drawing = StaticCanvas.OpenFile(source, token);
                AssertDrawing(drawing);
                Assert.True(new DXFImportExportExtended(CommonEnums.EMeasurementUnit.MM).Save(drawing, saved));
                AssertDrawing(StaticCanvas.OpenFile(saved, token));
                using FileStream file = File.OpenRead(saved);
                Polyline2D independent = Assert.IsType<Polyline2D>(Assert.Single(CadDrawing.Read(file, token).Entities));
                Assert.True(independent.IsClosed);
                Assert.Equal(4, independent.Vertexes.Count);
                _ = Assert.Single(independent.Vertexes, vertex => Math.Abs(vertex.Bulge) > 0.5);
            }
            finally
            {
                directory.Delete(recursive: true);
            }

            void AssertDrawing(List<IDrawObject> drawing)
            {
                JoinTool joined = Assert.IsType<JoinTool>(Assert.Single(drawing));
                ArcTool arc = Assert.Single(joined.JointToolParameter.DrawingObjects.OfType<ArcTool>());
                Assert.Equal(13 * normal, arc.ArcParam.CenterPoint.XWhole, 8);
                Assert.Equal(0, arc.ArcParam.CenterPoint.YWhole, 8);
                Assert.Equal(10, arc.ArcParam.Radius, 8);
                Assert.Equal(-10 * bulge, arc.GetPolylinePoints(isAllPoints: true)[90].YWhole, 8);
                List<IDrawObject> segments = ShapeHelper.ConvertShapesToLineCurveCirclEllipseOnly(drawing);
                Assert.Equal(4, segments.Count);
                PartTransferGeometry? validation = PartTransferGeometry.Check(segments);
                Assert.NotNull(validation);
                CAMShapeTool part = new(segments.CloneWithSameId());
                Assert.NotNull(part.CAMShapeParam.RequireClosedShapeOuterLayer());
                Assert.True(validation.Matches([part], 0.1));
            }
        }

        /// <summary>Rejects lightweight polylines with unrepresentable geometry or wrong vertex count.</summary>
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
            string input = $"0\nSECTION\n2\nENTITIES\n0\nLWPOLYLINE\n8\n0\n90\n{count}\n70\n0\n" +
                $"10\n0\n20\n0\n{code}\n{value}\n10\n1\n20\n1\n0\nENDSEC\n0\nEOF\n";
            using MemoryStream stream = new(Encoding.ASCII.GetBytes(input));
            _ = Assert.Throws<InvalidDataException>(() => DXFLibrary.Reader.Read(stream, TestContext.Current.CancellationToken));
        }

        /// <summary>Keeps physical endpoints of rotated partial dxf ellipses.</summary>
        [Theory]
        [InlineData(1, -0.7, 0.95)]
        [InlineData(-1, -0.7, 0.95)]
        [InlineData(1, 0.4, 0.40005)]
        public void KeepsPhysicalEndpointsOfRotatedPartialDxfEllipses(int normal, double start, double end)
        {
            const double x = 1234567.123456789;
            const double y = -987654.7654321;
            const double tolerance = 1e-8;
            DirectoryInfo directory = Directory.CreateTempSubdirectory("steelscam-ellipse-dxf-");
            try
            {
                string source = Path.Combine(directory.FullName, "source.dxf");
                string saved = Path.Combine(directory.FullName, "saved.dxf");
                string entity = FormattableString.Invariant(
                    $"0\nELLIPSE\n42\n{end:R}\n21\n30\n20\n{y:R}\n10\n{x:R}\n11\n40\n40\n0.4\n41\n{start:R}\n230\n{normal}\n");
                File.WriteAllText(source, "0\nSECTION\n2\nENTITIES\n" + entity + "0\nENDSEC\n0\nEOF\n");
                CancellationToken token = TestContext.Current.CancellationToken;
                List<IDrawObject> drawing = StaticCanvas.OpenFile(source, token);
                UnitPoint expectedStart = Expected(normal > 0 ? start : end);
                UnitPoint expectedEnd = Expected(normal > 0 ? end : start);
                AssertDesktop(drawing, expectedStart, expectedEnd, x, y);
                Assert.True(new DXFImportExportExtended(CommonEnums.EMeasurementUnit.MM).Save(drawing, saved));
                AssertDesktop(StaticCanvas.OpenFile(saved, token), expectedStart, expectedEnd, x, y);

                using FileStream stream = File.OpenRead(saved);
                Ellipse independent = Assert.IsType<Ellipse>(Assert.Single(CadDrawing.Read(stream, token).Entities));
                UnitPoint[] independentPoints = Assert.Single(DxfGeometry.PathsFor(independent));
                AssertPoint(expectedStart, independentPoints[0]);
                AssertPoint(expectedEnd, independentPoints[^1]);
            }
            finally
            {
                directory.Delete(recursive: true);
            }

            UnitPoint Expected(double parameter)
            {
                return new(
                x + (40 * Math.Cos(parameter)) - (normal * 12 * Math.Sin(parameter)),
                y + (30 * Math.Cos(parameter)) + (normal * 16 * Math.Sin(parameter)));
            }

            static void AssertDesktop(List<IDrawObject> drawing, UnitPoint startPoint, UnitPoint endPoint, double x, double y)
            {
                EllipseTool ellipse = Assert.IsType<EllipseTool>(Assert.Single(drawing));
                Assert.False(ellipse.EllipseParam.IsFullEllipse);
                AssertPoint(new UnitPoint(x, y), ellipse.EllipseParam.CenterPoint);
                Assert.Equal(50, ellipse.EllipseParam.XRadius, 9);
                Assert.Equal(20, ellipse.EllipseParam.YRadius, 9);
                UnitPoint[] points = ellipse.GetPolylinePoints(isAllPoints: true);
                AssertPoint(startPoint, points[0]);
                AssertPoint(endPoint, points[^1]);
                LineTool[] segments = [.. ShapeHelper.ConvertShapesToLineCurveCirclEllipseOnly(drawing).Cast<LineTool>()];
                AssertPoint(startPoint, segments[0].LineParam.StartPoint);
                AssertPoint(endPoint, segments[^1].LineParam.EndPoint);
                Assert.All(segments, segment =>
                {
                    UnitPoint midpoint = (segment.LineParam.StartPoint + segment.LineParam.EndPoint) / 2;
                    double localX = (0.8 * (midpoint.XWhole - x)) + (0.6 * (midpoint.YWhole - y));
                    double localY = (-0.6 * (midpoint.XWhole - x)) + (0.8 * (midpoint.YWhole - y));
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

        /// <summary>Scales and mirrors round arcs and rotated ellipses inside dxf blocks.</summary>
        [Theory]
        [InlineData(-2, 0.5)]
        [InlineData(-1, 1)]
        [InlineData(2, 0.5)]
        public void ScalesAndMirrorsRoundArcsAndRotatedEllipsesInsideDxfBlocks(double scaleX, double scaleY)
        {
            DirectoryInfo directory = Directory.CreateTempSubdirectory("steelscam-dxf-block-curves-");
            try
            {
                string input = Path.Combine(directory.FullName, "curves.dxf");
                string output = Path.Combine(directory.FullName, "saved.dxf");
                string insert = FormattableString.Invariant($"0\nINSERT\n2\ncurves\n10\n100\n20\n200\n41\n{scaleX:R}\n42\n{scaleY:R}\n50\n90\n");
                File.WriteAllText(input, "0\nSECTION\n2\nBLOCKS\n0\nBLOCK\n2\ncurves\n10\n3\n20\n5\n" +
                    "0\nARC\n10\n0\n20\n0\n40\n10\n50\n350\n51\n95\n" +
                    "0\nELLIPSE\n10\n30\n20\n20\n11\n8\n21\n6\n40\n0.4\n41\n-0.5\n42\n1\n" +
                    "0\nENDBLK\n0\nENDSEC\n0\nSECTION\n2\nENTITIES\n" + insert + "0\nENDSEC\n0\nEOF\n");
                CancellationToken token = TestContext.Current.CancellationToken;
                List<IDrawObject> drawing = StaticCanvas.OpenFile(input, token);
                AssertBlock(drawing);
                Assert.True(new DXFImportExportExtended(CommonEnums.EMeasurementUnit.MM).Save(drawing, output));
                AssertBlock(StaticCanvas.OpenFile(output, token));
            }
            finally
            {
                directory.Delete(recursive: true);
            }

            void AssertBlock(List<IDrawObject> drawing)
            {
                InsertTool block = Assert.IsType<InsertTool>(Assert.Single(drawing));
                Assert.Equal(2, block.InsertParam.InsertObjects.Count);
                IDrawObject arc = block.InsertParam.InsertObjects[0];
                EllipseTool ellipse = Assert.IsType<EllipseTool>(block.InsertParam.InsertObjects[1]);
                if (Math.Abs(scaleX) == scaleY)
                {
                    _ = Assert.IsType<ArcTool>(arc);
                }
                else
                {
                    _ = Assert.IsType<EllipseTool>(arc);
                }

                CheckCurve(arc, t => (10 * Math.Cos(t), 10 * Math.Sin(t)), -Math.PI / 18, 95 * Math.PI / 180);
                CheckCurve(ellipse, t => (30 + (8 * Math.Cos(t)) - (2.4 * Math.Sin(t)),
                    20 + (6 * Math.Cos(t)) + (3.2 * Math.Sin(t))), -0.5, 1);
            }

            void CheckCurve(IDrawObject curve, Func<double, (double X, double Y)> equation, double start, double end)
            {
                UnitPoint[] samples = curve.GetPolylinePoints(isAllPoints: true);
                UnitPoint expectedStart = Transform(equation(scaleX < 0 ? end : start));
                UnitPoint expectedEnd = Transform(equation(scaleX < 0 ? start : end));
                Assert.Equal(expectedStart.XWhole, samples[0].XWhole, 7);
                Assert.Equal(expectedStart.YWhole, samples[0].YWhole, 7);
                Assert.Equal(expectedEnd.XWhole, samples[^1].XWhole, 7);
                Assert.Equal(expectedEnd.YWhole, samples[^1].YWhole, 7);
                for (int i = 1; i < 10; ++i)
                {
                    UnitPoint target = Transform(equation(start + ((end - start) * i / 10)));
                    double distance = samples.Zip(samples.Skip(1), (a, b) =>
                        PointDistance(target, a, b)).Min();
                    Assert.InRange(distance, 0, 0.02);
                }
            }

            UnitPoint Transform((double X, double Y) p)
            {
                return new(100 - (scaleY * (p.Y - 5)), 200 + (scaleX * (p.X - 3)));
            }

            static double PointDistance(UnitPoint point, UnitPoint start, UnitPoint end)
            {
                UnitPoint along = end - start;
                double fraction = along.SquaredLength() == 0 ? 0 : Math.Clamp((point - start).Dot(along) / along.SquaredLength(), 0, 1);
                return (point - (start + (along * fraction))).Length();
            }
        }

        /// <summary>Rejects invalid or non planar dxf ellipses.</summary>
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
            using MemoryStream stream = new(Encoding.ASCII.GetBytes(ellipse));
            _ = Assert.Throws<InvalidDataException>(() => DXFLibrary.Reader.Read(stream, TestContext.Current.CancellationToken));
        }

        /// <summary>Reads explicit production roles when dxf colors change.</summary>
        [Fact]
        public void ReadsExplicitProductionRolesWhenDxfColorsChange()
        {
            DirectoryInfo directory = Directory.CreateTempSubdirectory("steelscam-dxf-roles-");
            try
            {
                ProductionRole[] chosen = [ProductionRole.Cut, ProductionRole.Marking, ProductionRole.Auxiliary, ProductionRole.Excluded];
                List<IDrawObject> shapes = [.. chosen.Select((role, row) =>
                {
                    LineTool shape = LineTool.GetLine(new LineParameter(new UnitPoint(0, row), new UnitPoint(50, row)));
                    shape.ProductionRole = role;
                    if (role == ProductionRole.Marking)
                    {
                        shape.SetOperationMode(CommonEnums.EOperationMode.Marking);
                    }

                    return (IDrawObject)shape;
                })];
                string path = Path.Combine(directory.FullName, "roles.dxf");
                Assert.True(new DXFImportExportExtended().Save(shapes, path));

                string changed = Path.Combine(directory.FullName, "recolored.dxf");
                DxfDocument document = DxfDocument.Load(path);
                foreach (EntityObject entity in document.Entities.All)
                {
                    entity.Color = AciColor.FromCadIndex(93);
                }

                Assert.True(document.Save(changed));

                LineTool[] reopened = [.. StaticCanvas.OpenFile(changed, TestContext.Current.CancellationToken)
                    .OfType<LineTool>().OrderBy(line => line.LineParam.StartPoint.YWhole)];
                Assert.Equal(chosen, reopened.Select(line => line.ProductionRole));
                Assert.Equal(CommonEnums.EOperationMode.Marking, reopened[1].OperationMode.Mode);
                Assert.Equal(2, reopened.Count(line => line.IsProductionGeometry));
            }
            finally
            {
                directory.Delete(recursive: true);
            }
        }

        /// <summary>Reports patterned non planar and open hatches.</summary>
        [Theory]
        [InlineData("70\n0\n230\n1\n", "73\n1\n")]
        [InlineData("70\n1\n210\n0.6\n230\n0.8\n", "73\n1\n")]
        [InlineData("70\n1\n230\n1\n", "73\n0\n")]
        public void ReportsPatternedNonPlanarAndOpenHatches(string header, string closure)
        {
            DirectoryInfo directory = Directory.CreateTempSubdirectory("steelscam-hatch-rejected-");
            try
            {
                string file = Path.Combine(directory.FullName, "hatch.dxf");
                File.WriteAllText(file, "0\nSECTION\n2\nENTITIES\n0\nHATCH\n8\n0\n" + header +
                    "91\n1\n92\n3\n72\n0\n" + closure + "93\n3\n10\n1\n20\n1\n10\n5\n20\n1\n" +
                    "10\n2\n20\n3\n97\n0\n75\n0\n0\nENDSEC\n0\nEOF\n");
                InvalidDataException error = Assert.Throws<InvalidDataException>(() => StaticCanvas.OpenFile(file, TestContext.Current.CancellationToken));
                Assert.Contains("HATCH", error.Message, StringComparison.Ordinal);
            }
            finally
            {
                directory.Delete(recursive: true);
            }
        }

        /// <summary>Keeps reflected hatch bulge at its analytic center after save.</summary>
        [Fact]
        public void KeepsReflectedHatchBulgeAtItsAnalyticCenterAfterSave()
        {
            DirectoryInfo directory = Directory.CreateTempSubdirectory("steelscam-hatch-bulge-");
            try
            {
                string file = Path.Combine(directory.FullName, "bulge.dxf");
                string output = Path.Combine(directory.FullName, "saved.dxf");
                File.WriteAllText(file, "0\nSECTION\n2\nENTITIES\n0\nHATCH\n8\n0\n70\n1\n230\n-1\n" +
                    "91\n1\n92\n3\n72\n1\n73\n1\n93\n3\n10\n1\n20\n1\n42\n1\n10\n5\n20\n1\n" +
                    "10\n3\n20\n3\n97\n0\n75\n0\n0\nENDSEC\n0\nEOF\n");
                DXFImportExportExtended importer = new(CommonEnums.EMeasurementUnit.MM);
                List<IDrawObject> drawing = importer.Open(file);
                Assert.True(importer.Save(drawing, output));
                Hatch hatch = Assert.Single(DxfDocument.Load(output).Entities.All.OfType<Hatch>());
                HatchBoundaryPath.Arc arc = Assert.Single(hatch.BoundaryPaths.Single().Edges.OfType<HatchBoundaryPath.Arc>());
                Assert.Equal(-3, arc.Center.X, 9);
                Assert.Equal(1, arc.Center.Y, 9);
                Assert.Equal(2, arc.Radius, 9);
                Arc curve = Assert.IsType<Arc>(arc.ConvertTo());
                Assert.Equal(180, curve.StartAngle, 9);
                Assert.Equal(0, curve.EndAngle, 9);
            }
            finally
            {
                directory.Delete(recursive: true);
            }
        }

        /// <summary>Reports unsupported dxf entities when they would affect imported geometry.</summary>
        [Theory]
        [InlineData("HATCH", false, true)]
        [InlineData("BODY", false, true)]
        [InlineData("HATCH", true, true)]
        [InlineData("HATCH", true, false)]
        public void ReportsUnsupportedDxfEntitiesWhenTheyWouldAffectImportedGeometry(string entity, bool inBlock, bool referenced)
        {
            DirectoryInfo directory = Directory.CreateTempSubdirectory("steelscam-dxf-unsupported-");
            try
            {
                string source = Path.Combine(directory.FullName, "unsupported.dxf");
                string unsupportedRecord = $"0\n{entity}\n8\nReference\n";
                string blocks = inBlock
                    ? $"0\nSECTION\n2\nBLOCKS\n0\nBLOCK\n2\nreference\n{unsupportedRecord}0\nENDBLK\n0\nENDSEC\n"
                    : string.Empty;
                string additionalEntity = inBlock
                    ? referenced ? "0\nINSERT\n2\nreference\n" : string.Empty
                    : unsupportedRecord;
                File.WriteAllText(source, blocks + "0\nSECTION\n2\nENTITIES\n" +
                    "0\nLINE\n10\n0\n20\n0\n11\n10\n21\n0\n" + additionalEntity + "0\nENDSEC\n0\nEOF\n");
                CancellationToken token = TestContext.Current.CancellationToken;
                if (referenced)
                {
                    InvalidDataException error = Assert.Throws<InvalidDataException>(() => StaticCanvas.OpenFile(source, token));
                    Assert.Contains(entity, error.Message, StringComparison.Ordinal);
                }
                else
                {
                    _ = Assert.IsType<LineTool>(Assert.Single(StaticCanvas.OpenFile(source, token)));
                }
            }
            finally
            {
                directory.Delete(recursive: true);
            }
        }

        /// <summary>Opens binary dxf through the desktop geometry and unit conversion.</summary>
        [Fact]
        public void OpensBinaryDxfThroughTheDesktopGeometryAndUnitConversion()
        {
            DirectoryInfo directory = Directory.CreateTempSubdirectory("steelscam-binary-dxf-");
            try
            {
                string source = Path.Combine(directory.FullName, "binary.dxf");
                string saved = Path.Combine(directory.FullName, "saved.dxf");
                DxfDocument document = new(DxfVersion.AutoCad2007);
                document.DrawingVariables.InsUnits = DrawingUnits.Inches;
                document.AddEntity(new Line(new Vector2(-2, 1), new Vector2(6, 1)));
                document.AddEntity(new Circle(new Vector2(2, 3), 0.25));
                Assert.True(document.Save(source, isBinary: true));
                Assert.Equal(DxfVersion.AutoCad2007, DxfDocument.CheckDxfFileVersion(source, out bool binary));
                Assert.True(binary);
                CancellationToken token = TestContext.Current.CancellationToken;
                using (FileStream stream = File.OpenRead(source))
                {
                    CadDrawing independent = CadDrawing.Read(stream, token);
                    Line line = Assert.Single(independent.Entities.OfType<Line>());
                    Assert.Equal(8, line.EndPoint.X - line.StartPoint.X);
                    Assert.Equal(0.25, Assert.Single(independent.Entities.OfType<Circle>()).Radius);
                }

                DXFImportExportExtended reader = new(CommonEnums.EMeasurementUnit.MM) { CancellationToken_0 = token };
                List<IDrawObject> drawing = reader.Open(source, reportInvalidFormat: false);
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
                LineParameter line = Assert.Single(drawing.OfType<LineTool>()).LineParam;
                Assert.Equal(-50.8, line.StartPoint.XWhole, tolerance);
                Assert.Equal(152.4, line.EndPoint.XWhole, tolerance);
                Assert.Equal(25.4, line.StartPoint.YWhole, tolerance);
                CircleParameter circle = Assert.Single(drawing.OfType<CircleTool>()).CircleParam;
                Assert.Equal(6.35, circle.Radius, tolerance);
                Assert.Equal(50.8, circle.CenterPoint.XWhole, tolerance);
                Assert.Equal(76.2, circle.CenterPoint.YWhole, tolerance);
            }
        }

        /// <summary>Keeps round entity center and mirrored arc angles with reordered dxf groups.</summary>
        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void KeepsRoundEntityCenterAndMirroredArcAnglesWithReorderedDxfGroups(bool insideBlock)
        {
            DirectoryInfo directory = Directory.CreateTempSubdirectory("steelscam-round-dxf-");
            try
            {
                string source = Path.Combine(directory.FullName, "round.dxf");
                string saved = Path.Combine(directory.FullName, "saved.dxf");
                const string roundEntities = "0\nCIRCLE\n20\n-987654.7654321\n10\n1234567.123456789\n40\n7.123456789\n" +
                    "0\nARC\n51\n10\n230\n-1\n20\n3.123456789\n40\n0.123456789\n10\n2.123456789\n50\n350\n";
                string sections = insideBlock
                    ? $"0\nSECTION\n2\nBLOCKS\n0\nBLOCK\n2\nround\n{roundEntities}0\nENDBLK\n0\nENDSEC\n" +
                        "0\nSECTION\n2\nENTITIES\n0\nINSERT\n2\nround\n10\n0\n20\n0\n"
                    : $"0\nSECTION\n2\nENTITIES\n{roundEntities}";
                File.WriteAllText(source, sections + "0\nENDSEC\n0\nEOF\n");
                CancellationToken token = TestContext.Current.CancellationToken;
                List<IDrawObject> drawing = StaticCanvas.OpenFile(source, token);
                AssertRoundGeometry(drawing);
                Assert.True(new DXFImportExportExtended(CommonEnums.EMeasurementUnit.MM).Save(drawing, saved));
                AssertRoundGeometry(StaticCanvas.OpenFile(saved, token));
            }
            finally
            {
                directory.Delete(recursive: true);
            }

            void AssertRoundGeometry(List<IDrawObject> drawing)
            {
                if (insideBlock)
                {
                    drawing = Assert.IsType<InsertTool>(Assert.Single(drawing)).InsertParam.InsertObjects;
                }

                CircleParameter circle = Assert.Single(drawing.OfType<CircleTool>()).CircleParam;
                Assert.Equal(1234567.123456789, circle.CenterPoint.XWhole, 9);
                Assert.Equal(-987654.7654321, circle.CenterPoint.YWhole, 9);
                Assert.Equal(7.123456789, circle.Radius, 9);
                ArcParameter arc = Assert.Single(drawing.OfType<ArcTool>()).ArcParam;
                Assert.Equal(-2.123456789, arc.CenterPoint.XWhole, 9);
                Assert.Equal(3.123456789, arc.CenterPoint.YWhole, 9);
                Assert.Equal(0.123456789, arc.Radius, 9);
                Assert.Equal(170, arc.StartAngle, 9);
                Assert.Equal(190, arc.EndAngle, 9);
            }
        }

        /// <summary>Rejects round dxf entities with depth or invalid numbers.</summary>
        [Theory]
        [InlineData("CIRCLE", "30", "-1")]
        [InlineData("CIRCLE", "40", "NaN")]
        [InlineData("ARC", "39", "0.25")]
        [InlineData("ARC", "210", "0.25")]
        public void RejectsRoundDxfEntitiesWithDepthOrInvalidNumbers(string entity, string code, string value)
        {
            string input = $"0\nSECTION\n2\nENTITIES\n0\n{entity}\n10\n9\n20\n8\n40\n10\n" +
                $"50\n20\n51\n90\n{code}\n{value}\n0\nENDSEC\n0\nEOF\n";
            using MemoryStream stream = new(Encoding.ASCII.GetBytes(input));
            _ = Assert.Throws<InvalidDataException>(() => DXFLibrary.Reader.Read(stream, TestContext.Current.CancellationToken));
        }

        /// <summary>Reads legacy binary dxf groups and rejects truncation.</summary>
        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void ReadsLegacyBinaryDxfGroupsAndRejectsTruncation(bool truncated)
        {
            using MemoryStream input = new();
            using BinaryWriter writer = new(input, Encoding.ASCII, leaveOpen: true);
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
            CancellationToken token = TestContext.Current.CancellationToken;
            if (truncated)
            {
                _ = Assert.Throws<InvalidDataException>(() => DXFLibrary.Reader.Read(input, token));
                return;
            }

            DXFLibrary.Document document = DXFLibrary.Reader.Read(input, token);
            DXFLibrary.Line line = Assert.IsType<DXFLibrary.Line>(Assert.Single(document.Entities.GetChildren()));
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

        /// <summary>Keeps dxf groups aligned after empty value.</summary>
        [Fact]
        public void KeepsDxfGroupsAlignedAfterEmptyValue()
        {
            string input = "0\nSECTION\n2\nENTITIES\n0\nLINE\n8\n0\n999\n\n" +
                "10\n1\n20\n2\n11\n3\n21\n4\n0\nENDSEC\n0\nEOF\n";
            using MemoryStream stream = new(Encoding.ASCII.GetBytes(input));
            DXFLibrary.Document document = DXFLibrary.Reader.Read(stream, TestContext.Current.CancellationToken);
            DXFLibrary.Line line = Assert.IsType<DXFLibrary.Line>(Assert.Single(document.Entities.GetChildren()));
            Assert.Equal((1d, 2d, 3d, 4d), (line.StartX, line.StartY, line.EndX, line.EndY));
        }

        /// <summary>Legacy reader skips objects and requires their section terminator.</summary>
        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void LegacyReaderSkipsObjectsAndRequiresTheirSectionTerminator(bool truncated)
        {
            const string objects = "0\nSECTION\n2\nOBJECTS\n0\nDICTIONARY\n5\nA\n";
            const string entities = "0\nENDSEC\n0\nSECTION\n2\nENTITIES\n0\nLINE\n8\n0\n" +
                "10\n1\n20\n2\n11\n3\n21\n4\n0\nENDSEC\n";
            using MemoryStream stream = new(Encoding.ASCII.GetBytes(objects + (truncated ? string.Empty : entities) + "0\nEOF\n"));
            CancellationToken token = TestContext.Current.CancellationToken;
            if (truncated)
            {
                _ = Assert.Throws<InvalidDataException>(() => DXFLibrary.Reader.Read(stream, token));
                return;
            }

            DXFLibrary.Document document = DXFLibrary.Reader.Read(stream, token);
            DXFLibrary.Line line = Assert.IsType<DXFLibrary.Line>(Assert.Single(document.Entities.GetChildren()));
            Assert.Equal((1d, 2d, 3d, 4d), (line.StartX, line.StartY, line.EndX, line.EndY));
        }

        /// <summary>Legacy writer skips shapes without a dxf entity.</summary>
        [Fact]
        public void LegacyWriterSkipsShapesWithoutADxfEntity()
        {
            DXFLibrary.Document document = DXFLibrary.Writer.CreateR12Document();
            document.Add((DXFLibrary.Entity?)null);
            document.Add(new DXFLibrary.Line("0", 1, 2, 3, 4, 7));
            using MemoryStream written = new();
            DXFLibrary.Writer.Write(document, written);
            using MemoryStream input = new(written.ToArray());

            DXFLibrary.Line line = Assert.IsType<DXFLibrary.Line>(
                Assert.Single(DXFLibrary.Reader.Read(input, TestContext.Current.CancellationToken).Entities.GetChildren()));
            Assert.Equal((1d, 2d, 3d, 4d), (line.StartX, line.StartY, line.EndX, line.EndY));
        }

        /// <summary>Declared dxf units convert once to the project unit.</summary>
        [Theory]
        [InlineData(DrawingUnits.Inches, 50.8)]
        [InlineData(DrawingUnits.Millimeters, 2)]
        [InlineData(DrawingUnits.Centimeters, 20)]
        [InlineData(DrawingUnits.Unitless, 2)]
        public void DeclaredDxfUnitsConvertOnceToTheProjectUnit(DrawingUnits sourceUnit, double expectedLengthMm)
        {
            DirectoryInfo directory = Directory.CreateTempSubdirectory("steelscam-dxf-units-");
            try
            {
                string source = Path.Combine(directory.FullName, "source.DXF");
                DxfDocument document = new();
                document.DrawingVariables.InsUnits = sourceUnit;
                document.AddEntity(new Line(new Vector2(-1, 2), new Vector2(1, 2)) { Color = AciColor.FromCadIndex(100) });
                document.AddEntity(new Circle(new Vector2(4, 5), 0.5));
                Assert.True(document.Save(source));

                DXFImportExportExtended reader = new(CommonEnums.EMeasurementUnit.MM)
                {
                    CancellationToken_0 = TestContext.Current.CancellationToken
                };
                List<IDrawObject> shapes = reader.Open(source);
                AssertGeometry(shapes, expectedLengthMm);
                List<IDrawObject> confirmed = reader.Open(source, reportInvalidFormat: false, (bounds, project) =>
                {
                    Assert.Equal(DrawingUnits.Unitless, sourceUnit);
                    Assert.Equal(DrawingUnits.Millimeters, project);
                    Assert.Equal(5.5, bounds.Width, 9);
                    return DrawingUnits.Inches;
                });
                AssertGeometry(confirmed, sourceUnit == DrawingUnits.Unitless ? 50.8 : expectedLengthMm);
                string saved = Path.Combine(directory.FullName, "saved.DXF");
                Assert.True(reader.Save(shapes, saved));
                AssertGeometry(reader.Open(saved), expectedLengthMm);

                if (sourceUnit == DrawingUnits.Unitless)
                {
                    Assert.Empty(reader.Open(source, reportInvalidFormat: false, (_, _) => null));
                    return;
                }
                DXFImportExportExtended inchReader = new(CommonEnums.EMeasurementUnit.INCH)
                {
                    CancellationToken_0 = TestContext.Current.CancellationToken
                };
                List<IDrawObject> inchShapes = inchReader.Open(source);
                AssertGeometry(inchShapes, expectedLengthMm / 25.4);
                string savedInches = Path.Combine(directory.FullName, "saved-inches.DXF");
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
                LineTool line = Assert.Single(shapes.OfType<LineTool>());
                Assert.Equal(-length / 2, line.LineParam.StartPoint.XWhole, 9);
                Assert.Equal(length / 2, line.LineParam.EndPoint.XWhole, 9);
                Assert.Equal(CommonEnums.EOperationMode.Marking, line.OperationMode.Mode);
                CircleTool circle = Assert.Single(shapes.OfType<CircleTool>());
                Assert.Equal(length / 4, circle.CircleParam.Radius, 9);
            }
        }

        /// <summary>Rejects invalid dxf units.</summary>
        [Theory]
        [InlineData("1", "4")]
        [InlineData("70", "bad")]
        [InlineData("70", "25")]
        public void RejectsInvalidDxfUnits(string group, string value)
        {
            DirectoryInfo directory = Directory.CreateTempSubdirectory("steelscam-dxf-units-");
            try
            {
                string path = Path.Combine(directory.FullName, "invalid.DXF");
                File.WriteAllText(path, $"0\nSECTION\n2\nHEADER\n9\n$INSUNITS\n{group}\n{value}\n0\nENDSEC\n0\nEOF\n");
                _ = Assert.Throws<InvalidDataException>(() => StaticCanvas.OpenFile(path, TestContext.Current.CancellationToken));
            }
            finally
            {
                directory.Delete(recursive: true);
            }
        }

        /// <summary>Rational spline keeps its geometry when saved from the desktop drawing.</summary>
        [Fact]
        public void RationalSplineKeepsItsGeometryWhenSavedFromTheDesktopDrawing()
        {
            string path = Path.Combine(AppContext.BaseDirectory, "Fixtures", "Cad", "rational-quarter-circle.dxf");
            List<IDrawObject> original = StaticCanvas.OpenFile(path, TestContext.Current.CancellationToken);
            AssertQuarterCircle(original);

            DirectoryInfo directory = Directory.CreateTempSubdirectory("steelscam-spline-");
            try
            {
                string saved = Path.Combine(directory.FullName, "saved.DXF");
                Assert.True(new DXFImportExportExtended().Save([.. original.Select(shape => shape.Clone())], saved));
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
                SplineTool spline = Assert.IsType<SplineTool>(Assert.Single(geometry));
                Assert.Equal(MathF.Sqrt(0.5f), spline.SplineParam.Weights[1], precision: 6);
                UnitPoint[] points = spline.GetPolylinePoints(isAllPoints: true);
                Assert.Equal((100, 0), (points[0].XWhole, points[0].YWhole));
                Assert.Equal((0, 100), (points[^1].XWhole, points[^1].YWhole));
                Assert.All(points, point =>
                    Assert.InRange(Math.Sqrt((point.XWhole * point.XWhole) + (point.YWhole * point.YWhole)), 99.99999, 100.00001));
                List<IDrawObject> segments = ShapeHelper.ConvertShapesToLineCurveCirclEllipseOnly(geometry);
                Assert.NotEmpty(segments);
                Assert.All(segments, segment =>
                {
                    LineTool line = Assert.IsType<LineTool>(segment);
                    UnitPoint midpoint = (line.LineParam.StartPoint + line.LineParam.EndPoint) / 2;
                    Assert.InRange(Math.Sqrt((midpoint.XWhole * midpoint.XWhole) + (midpoint.YWhole * midpoint.YWhole)), 99.95, 100.00001);
                });
            }

            static void AssertNetDxfQuarterCircle(string filename)
            {
                using FileStream stream = File.OpenRead(filename);
                Spline spline = Assert.IsType<Spline>(Assert.Single(CadDrawing.Read(stream).Entities));
                Assert.Equal(Math.Sqrt(0.5), spline.Weights[1], precision: 6);
            }
        }

        /// <summary>Reads rational spline weights through the drawing conversion.</summary>
        [Fact]
        public void ReadsRationalSplineWeightsThroughTheDrawingConversion()
        {
            using MemoryStream input = new(Encoding.ASCII.GetBytes(CreateSplineDxf("10\n100\n20\n0\n30\n0\n41\n1\n10\n100\n20\n100\n30\n0\n41\n0.7071067812\n10\n0\n20\n100\n30\n0\n41\n1")));
            DXFLibrary.Document document = DXFLibrary.Reader.Read(input, TestContext.Current.CancellationToken);
            DXFLibrary.SpLine entity = Assert.Single(document.Entities.GetChildren().OfType<DXFLibrary.SpLine>());
            Assert.Equal(3, entity.Weights.Count);
            Assert.Equal(1f, entity.Weights[0], precision: 6);
            Assert.Equal(0.7071067812f, entity.Weights[1], precision: 6);
            Assert.Equal(1f, entity.Weights[2], precision: 6);

            SplineTool splineTool = Assert.IsType<SplineTool>(DXFImportExportExtended.DrawSPLineDXF(entity));
            DXFLibrary.SpLine writtenEntity = Assert.IsType<DXFLibrary.SpLine>(splineTool.GetDXFEntity());
            Assert.Equal(entity.Weights, writtenEntity.Weights);
            Assert.Equal(entity.KnotPoints, writtenEntity.KnotPoints);
            Assert.Equal(entity.ControlPoints, writtenEntity.ControlPoints);
            UnitPoint closestPoint = splineTool.SplineParam.SplinePoints
                .OrderBy(point => Math.Abs(point.X - 70.7106781187) + Math.Abs(point.Y - 70.7106781187))
                .First();
            Assert.InRange(closestPoint.X, 70.0, 72.0);
            Assert.InRange(closestPoint.Y, 70.0, 72.0);
        }

        /// <summary>Mirrored nested block keeps spline geometry when saved from the desktop drawing.</summary>
        [Fact]
        public void MirroredNestedBlockKeepsSplineGeometryWhenSavedFromTheDesktopDrawing()
        {
            DirectoryInfo directory = Directory.CreateTempSubdirectory("steelscam-spline-block-");
            try
            {
                Vector3[] controlPoints = [new(100, 0, 0), new(100, 100, 0), new(0, 100, 0)];
                Spline curve = new(controlPoints, [1, Math.Sqrt(0.5), 1], [0, 0, 0, 1, 1, 1], 2, false);
                Block innerBlock = new("Curve", [curve]) { Origin = new Vector3(2, 3, 0) };
                Block outerBlock = new("Carrier", [new Insert(innerBlock, new Vector2(10, 20))]);
                DxfDocument document = new();
                document.DrawingVariables.InsUnits = DrawingUnits.Unitless;
                document.AddEntity(new Insert(outerBlock, new Vector2(200, 300))
                {
                    Rotation = 270,
                    Scale = new Vector3(-1, 1, 1)
                });
                string source = Path.Combine(directory.FullName, "source.DXF");
                Assert.True(document.Save(source));
                using (FileStream input = File.OpenRead(source))
                {
                    DXFLibrary.Document parsed = DXFLibrary.Reader.Read(input, TestContext.Current.CancellationToken);
                    Assert.Contains(parsed.Blocks.GetChildren().OfType<DXFLibrary.Block>(),
                        block => block.BlockName == "Curve");
                    Assert.Equal("Carrier", Assert.IsType<DXFLibrary.Insert>(Assert.Single(parsed.Entities.GetChildren())).Block);
                }
                List<IDrawObject> drawing = StaticCanvas.OpenFile(source, TestContext.Current.CancellationToken);
                AssertMirroredQuarterCircle(drawing);

                DXFImportExportExtended exporter = new(CommonEnums.EMeasurementUnit.MM);
                string legacy = Path.Combine(directory.FullName, "legacy.DXF");
                File.WriteAllText(legacy, "previous drawing");
                Assert.False(DXFImportExportExtended.SaveInOldFormat(drawing, legacy));
                Assert.False(DXFImportExportExtended.SaveOld(drawing, legacy));
                Assert.Equal("previous drawing", File.ReadAllText(legacy));

                string saved = Path.Combine(directory.FullName, "saved.DXF");
                Assert.True(exporter.Save(drawing, saved));
                Assert.NotNull(DXFImportExportExtended.GetSplineSaveNotice(saved, drawing));
                Assert.True(DxfDocument.CheckDxfFileVersion(saved, out _) >= DxfVersion.AutoCad2000);
                AssertMirroredQuarterCircle(StaticCanvas.OpenFile(saved, TestContext.Current.CancellationToken));
                using FileStream stream = File.OpenRead(saved);
                Insert outer = Assert.IsType<Insert>(Assert.Single(CadDrawing.Read(stream, TestContext.Current.CancellationToken).Entities));
                Insert inner = Assert.IsType<Insert>(Assert.Single(outer.Block.Entities));
                Spline spline = Assert.IsType<Spline>(Assert.Single(inner.Block.Entities));
                Assert.Equal(Math.Sqrt(0.5), spline.Weights[1], precision: 6);
            }
            finally
            {
                directory.Delete(recursive: true);
            }

            static void AssertMirroredQuarterCircle(List<IDrawObject> drawing)
            {
                InsertTool outer = Assert.IsType<InsertTool>(Assert.Single(drawing));
                InsertTool inner = Assert.IsType<InsertTool>(Assert.Single(outer.InsertParam.InsertObjects));
                SplineTool spline = Assert.IsType<SplineTool>(Assert.Single(inner.InsertParam.InsertObjects));
                UnitPoint[] points = spline.GetPolylinePoints(isAllPoints: true);
                Assert.Equal(217, points[0].XWhole, 5);
                Assert.Equal(408, points[0].YWhole, 5);
                Assert.Equal(317, points[^1].XWhole, 5);
                Assert.Equal(308, points[^1].YWhole, 5);
                Assert.All(points, point =>
                {
                    double x = point.XWhole - 217;
                    double y = point.YWhole - 308;
                    Assert.InRange(Math.Sqrt((x * x) + (y * y)), 99.99999, 100.00001);
                });
            }
        }

        /// <summary>Reads spline without weights as an unweighted spline.</summary>
        [Fact]
        public void ReadsSplineWithoutWeightsAsAnUnweightedSpline()
        {
            using MemoryStream input = new(Encoding.ASCII.GetBytes(CreateSplineDxf("10\n100\n20\n0\n30\n0\n10\n100\n20\n100\n30\n0\n10\n0\n20\n100\n30\n0")));
            DXFLibrary.Document document = DXFLibrary.Reader.Read(input, TestContext.Current.CancellationToken);
            DXFLibrary.SpLine entity = Assert.Single(document.Entities.GetChildren().OfType<DXFLibrary.SpLine>());
            SplineTool splineTool = Assert.IsType<SplineTool>(DXFImportExportExtended.DrawSPLineDXF(entity));

            UnitPoint closestPoint = splineTool.SplineParam.SplinePoints
                .OrderBy(point => Math.Abs(point.X - 75) + Math.Abs(point.Y - 75))
                .First();
            Assert.InRange(closestPoint.X, 74.0, 76.0);
            Assert.InRange(closestPoint.Y, 74.0, 76.0);
        }

        /// <summary>Rejects spline with an incomplete weight list.</summary>
        [Fact]
        public void RejectsSplineWithAnIncompleteWeightList()
        {
            using MemoryStream input = new(Encoding.ASCII.GetBytes(CreateSplineDxf("41\n1\n10\n100\n20\n0\n30\n0\n10\n100\n20\n100\n30\n0\n10\n0\n20\n100\n30\n0")));
            _ = Assert.Throws<InvalidDataException>(() => DXFLibrary.Reader.Read(input, TestContext.Current.CancellationToken));
        }

        /// <summary>Samples only the actual domain of an unclamped dxf spline.</summary>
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
            DirectoryInfo temporary = Directory.CreateTempSubdirectory("steelscam-spline-domain-");
            try
            {
                CancellationToken token = TestContext.Current.CancellationToken;
                string input = Path.Combine(temporary.FullName, "unclamped.dxf");
                File.WriteAllText(input, source);
                DXFImportExportExtended exporter = new(CommonEnums.EMeasurementUnit.MM);
                List<IDrawObject> original = StaticCanvas.OpenFile(input, token);
                CheckEndpoints(original);
                string output = Path.Combine(temporary.FullName, "saved.dxf");
                Assert.True(exporter.Save([.. original.Select(shape => shape.Clone())], output));
                CheckEndpoints(StaticCanvas.OpenFile(output, token));
                using FileStream stream = File.OpenRead(output);
                Spline dxf = Assert.IsType<Spline>(Assert.Single(CadDrawing.Read(stream, token).Entities));
                Assert.Equal(origin, dxf.ControlPoints[0].X);
                Assert.Equal(new double[] { 3, 4, 5, 6, 7, 8, 9 }, dxf.Knots);
                SplineTool reversed = Assert.IsType<SplineTool>(Assert.Single(original.CloneWithSameId()));
                reversed.SplineParam.ChangeParameterOrder();
                string reversedPath = Path.Combine(temporary.FullName, "reversed.dxf");
                Assert.True(exporter.Save([reversed], reversedPath));
                SplineTool reopened = Assert.IsType<SplineTool>(Assert.Single(StaticCanvas.OpenFile(reversedPath, token)));
                UnitPoint[] samples = reopened.GetPolylinePoints(isAllPoints: true);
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
                SplineTool part = Assert.IsType<SplineTool>(Assert.Single(geometry));
                UnitPoint[] samples = part.GetPolylinePoints(isAllPoints: true);
                Assert.Equal(startX, samples[0].XWhole, 5);
                Assert.Equal(startY, samples[0].YWhole, 8);
                Assert.Equal(endX, samples[^1].XWhole, 5);
                Assert.Equal(endY, samples[^1].YWhole, 8);
                Assert.Equal(startX, part.Minimum().XWhole, 5);
                Assert.Equal(endX, part.Maximum().XWhole, 5);
                List<IDrawObject> toolpath = ShapeHelper.ConvertShapesToLineCurveCirclEllipseOnly(geometry);
                Assert.NotEmpty(toolpath);
                Assert.All(toolpath, item =>
                {
                    LineTool line = Assert.IsType<LineTool>(item);
                    Assert.InRange(line.LineParam.StartPoint.XWhole, startX - 1e-6, endX + 1e-6);
                    Assert.InRange(line.LineParam.EndPoint.XWhole, startX - 1e-6, endX + 1e-6);
                });
            }
        }

        [Theory]
        [InlineData(CommonEnums.EMeasurementUnit.MM, 1)]
        [InlineData(CommonEnums.EMeasurementUnit.INCH, 25.4)]
        internal void CamPolylineKeepsALargeRationalQuarterCircleWithinPhysicalTolerance(
            CommonEnums.EMeasurementUnit units, double millimetersPerUnit)
        {
            const double radiusMillimeters = 2000;
            const double toleranceMillimeters = 0.05;
            double radius = radiusMillimeters / millimetersPerUnit;
            DirectoryInfo temporary = Directory.CreateTempSubdirectory("steelscam-cam-spline-tolerance-");
            try
            {
                string path = Path.Combine(temporary.FullName, "large-spline.dxf");
                File.WriteAllText(path, SplineDxf([0, 0, 0, 1, 1, 1],
                    [(radiusMillimeters, 0), (radiusMillimeters, radiusMillimeters), (0, radiusMillimeters)], [1, Math.Sqrt(0.5), 1], flags: 4));
                DXFImportExportExtended importer = new(units) { CancellationToken_0 = TestContext.Current.CancellationToken };
                List<IDrawObject> drawing = importer.Open(path, reportInvalidFormat: false);
                SplineTool source = Assert.IsType<SplineTool>(Assert.Single(drawing));

                LineTool[] edges = [.. ShapeHelper.ConvertShapesToLineCurveCirclEllipseOnly(ShapeHelper.ConvertSplinesToPolylines(drawing, units)).Cast<LineTool>()];

                Assert.Equal(radius, edges[0].LineParam.StartPoint.XWhole, 10);
                Assert.Equal(radius, edges[^1].LineParam.EndPoint.YWhole, 10);
                Assert.Equal(3, source.SplineParam.ControlPoints.Count);
                double maxSagitta = edges.Max(line =>
                {
                    UnitPoint a = line.LineParam.StartPoint;
                    UnitPoint b = line.LineParam.EndPoint;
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

        /// <summary>Cam polyline resolves both sides of an inflection and a short knot span.</summary>
        [Fact]
        public void CamPolylineResolvesBothSidesOfAnInflectionAndAShortKnotSpan()
        {
            (double X, double Y)[] controls = [(0, 0), (25, 50), (50, -50), (75, 0), (100, 55), (120, 75), (150, 60)];
            double[] weights = [1, 1, 1, 1, 0.1, 4, 1];
            using MemoryStream stream = new(Encoding.ASCII.GetBytes(SplineDxf(
                [0, 0, 0, 0, 1e-6, 1e-6, 1e-6, 1, 1, 1, 1], controls, weights, flags: 4, degree: 3)));
            DXFLibrary.Document document = DXFLibrary.Reader.Read(stream, TestContext.Current.CancellationToken);
            IDrawObject source = DXFImportExportExtended.DrawSPLineDXF(Assert.Single(document.Entities.GetChildren().OfType<DXFLibrary.SpLine>()));
            source.AssignProductionRole(ProductionRole.Marking);
            JoinTool join = JoinTool.GetJoinTool(new JointToolParameter(source));

            List<IDrawObject> converted = ShapeHelper.ConvertSplinesToPolylines([join], CommonEnums.EMeasurementUnit.MM);
            LineTool[] chords = [.. ShapeHelper.ConvertShapesToLineCurveCirclEllipseOnly(converted).Cast<LineTool>()];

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
                        int index = (3 * span) + i;
                        double term = bernstein[i] * weights[index];
                        x += term * controls[index].X;
                        y += term * controls[index].Y;
                        weight += term;
                    }
                    UnitPoint point = new(x / weight, y / weight);
                    Assert.InRange(chords.Min(chord => LineHelper.FindDistanceToSegment(
                        point, chord.LineParam.StartPoint, chord.LineParam.EndPoint)), 0, 0.05);
                }
            }
        }

        /// <summary>Cam polyline keeps geometry when all spline weights share a very small scale.</summary>
        [Fact]
        public void CamPolylineKeepsGeometryWhenAllSplineWeightsShareAVerySmallScale()
        {
            const double scale = 1e-40;
            double[] knots = [0, 0, 0, 1, 1, 1];
            (double X, double Y)[] controls = [(100, 0), (100, 100), (0, 100)];
            double[] weights = [scale, Math.Sqrt(0.5) * scale, scale];
            using MemoryStream stream = new(Encoding.ASCII.GetBytes(SplineDxf(knots, controls, weights, flags: 4)));
            DXFLibrary.Document document = DXFLibrary.Reader.Read(stream, TestContext.Current.CancellationToken);
            IDrawObject source = DXFImportExportExtended.DrawSPLineDXF(Assert.Single(document.Entities.GetChildren().OfType<DXFLibrary.SpLine>()));

            List<IDrawObject> converted = ShapeHelper.ConvertSplinesToPolylines([source], CommonEnums.EMeasurementUnit.MM);

            UnitPoint[] vertices = Assert.IsType<PolyLineTool>(Assert.Single(converted)).PolyLineParam.Points;
            Assert.All(vertices, point => Assert.InRange(double.Hypot(point.XWhole, point.YWhole), 99.9997, 100.0003));
        }

        /// <summary>Cam polyline rejects a spline that would exhaust the segment budget.</summary>
        [Fact]
        public void CamPolylineRejectsASplineThatWouldExhaustTheSegmentBudget()
        {
            const double radius = 1e9;
            using MemoryStream stream = new(Encoding.ASCII.GetBytes(SplineDxf(
                [0, 0, 0, 1, 1, 1], [(radius, 0), (radius, radius), (0, radius)], [1, Math.Sqrt(0.5), 1], flags: 4)));
            DXFLibrary.Document document = DXFLibrary.Reader.Read(stream, TestContext.Current.CancellationToken);
            IDrawObject source = DXFImportExportExtended.DrawSPLineDXF(Assert.Single(document.Entities.GetChildren().OfType<DXFLibrary.SpLine>()));

            _ = Assert.Throws<InvalidDataException>(() => ShapeHelper.ConvertSplinesToPolylines([source], CommonEnums.EMeasurementUnit.MM));
            _ = Assert.IsType<SplineTool>(source);
            Assert.Equal(radius, source.GetPolylinePoints(isAllPoints: true)[0].XWhole);
        }

        /// <summary>Samples a repeated knot even when its spline span is short.</summary>
        [Fact]
        public void SamplesARepeatedKnotEvenWhenItsSplineSpanIsShort()
        {
            using MemoryStream input = new(Encoding.ASCII.GetBytes(SplineDxf([0, 0, 0, 1e-6, 1e-6, 1, 1, 1],
                [(5, 20), (5, 50), (15, 40), (25, 30), (40, 35)], [])));
            DXFLibrary.Document doc = DXFLibrary.Reader.Read(input, TestContext.Current.CancellationToken);
            SplineTool shape = Assert.IsType<SplineTool>(DXFImportExportExtended.DrawSPLineDXF(Assert.Single(doc.Entities.GetChildren().OfType<DXFLibrary.SpLine>())));
            UnitPoint[] points = shape.GetPolylinePoints(isAllPoints: true);
            Assert.Contains(points, point => point.XWhole == 15 && point.YWhole == 40);
            Assert.Contains(points, point => point.XWhole is > 7 and < 10 && point.YWhole > 36);
        }

        /// <summary>Round trips the wrapped controls and geometry of a periodic dxf spline.</summary>
        [Fact]
        public void RoundTripsTheWrappedControlsAndGeometryOfAPeriodicDxfSpline()
        {
            DirectoryInfo temporary = Directory.CreateTempSubdirectory("steelscam-spline-periodic-");
            try
            {
                CancellationToken token = TestContext.Current.CancellationToken;
                (double X, double Y)[] controls = [(30, 30), (0, 30), (0, 0), (30, 0), (30, 30), (0, 30)];
                string source = Path.Combine(temporary.FullName, "periodic.dxf");
                File.WriteAllText(source, SplineDxf([-2, -1, 0, 1, 2, 3, 4, 5, 6], controls, [], flags: 3,
                    otherEntities: "0\nCIRCLE\n10\n15\n20\n15\n40\n2\n"));
                List<IDrawObject> drawing = StaticCanvas.OpenFile(source, token);
                Check(drawing);
                string target = Path.Combine(temporary.FullName, "saved.dxf");
                Assert.True(new DXFImportExportExtended(CommonEnums.EMeasurementUnit.MM).Save(drawing, target));
                Check(StaticCanvas.OpenFile(target, token));
                using FileStream stream = File.OpenRead(target);
                Spline saved = Assert.Single(CadDrawing.Read(stream, token).Entities.OfType<Spline>());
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
                SplineTool spline = Assert.Single(drawing.OfType<SplineTool>());
                UnitPoint[] points = spline.GetPolylinePoints(isAllPoints: true);
                Assert.Equal((15.0, 30.0), (points[0].XWhole, points[0].YWhole));
                Assert.Equal((points[0].XWhole, points[0].YWhole), (points[^1].XWhole, points[^1].YWhole));
                List<IDrawObject> paths = ShapeHelper.ConvertShapesToLineCurveCirclEllipseOnly(ShapeHelper.ConvertSplinesToPolylines(drawing));
                // Both ends can match adjacent fragments while the contour is being assembled.
                for (int attempt = 0; attempt < 8; attempt++)
                {
                    Assert.NotNull(PartTransferGeometry.Check(paths));
                }
                CAMShapeTool part = new(paths.CloneWithSameId());
                _ = Assert.Single(part.CAMShapeParam.ClosedShapeInnerObjects);
            }
        }

        /// <summary>Keeps a clamped closed spline in wcs with a negative normal.</summary>
        [Fact]
        public void KeepsAClampedClosedSplineInWcsWithANegativeNormal()
        {
            const string normal = "210\n0\n220\n0\n230\n-1\n";
            string source = SplineDxf([-2, -2, -2, -1, 0, 0, 0], [(35, 25), (20, 60), (50, 60), (35, 25)], [], flags: 9);
            int firstKnot = source.IndexOf("40\n-2\n", StringComparison.Ordinal);
            source = source.Insert(firstKnot, normal);
            using MemoryStream input = new(Encoding.ASCII.GetBytes(source));
            DXFLibrary.Document doc = DXFLibrary.Reader.Read(input, TestContext.Current.CancellationToken);
            SplineTool shape = Assert.IsType<SplineTool>(DXFImportExportExtended.DrawSPLineDXF(Assert.Single(doc.Entities.GetChildren().OfType<DXFLibrary.SpLine>())));
            UnitPoint[] points = shape.GetPolylinePoints(isAllPoints: true);
            Assert.Equal((35.0, 25.0), (points[0].XWhole, points[0].YWhole));
            Assert.Equal(points[0], points[^1]);
            Assert.Contains(points, point => point.XWhole < 30 && point.YWhole > 40);
            Assert.True(Assert.IsType<Spline>(shape.GetNetDXFEntity()).IsClosed);
        }

        /// <summary>Rejects an invalid spline at the dxf entity.</summary>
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
            ArgumentNullException.ThrowIfNull(original);
            ArgumentNullException.ThrowIfNull(replacement);
            using MemoryStream input = new(Encoding.ASCII.GetBytes(source[..index] + replacement + source[(index + original.Length)..]));
            _ = Assert.Throws<InvalidDataException>(() => DXFLibrary.Reader.Read(input, TestContext.Current.CancellationToken));
        }

        /// <summary>Applies negative insert rotation to block geometry.</summary>
        [Fact]
        public void AppliesNegativeInsertRotationToBlockGeometry()
        {
            DXFLibrary.Block block = new();
            block.AddEntity(new DXFLibrary.Line(0, 0, 10, 0, 0));
            block.SetName("ROTATED");
            DXFLibrary.Blocks blocks = new();
            blocks.AddBlock(block);

            DXFLibrary.Insert insert = new("ROTATED", 0, 0, 0, 0, 0, 1, 1, 1, -90);
            InsertTool insertTool = Assert.IsType<InsertTool>(DXFImportExportExtended.DrawInsertDXF(insert, blocks, bool0: false));
            LineTool line = Assert.IsType<LineTool>(Assert.Single(insertTool.InsertParam.InsertObjects));

            Assert.Equal(0, line.LineParam.StartPoint.XWhole, 8);
            Assert.Equal(0, line.LineParam.StartPoint.YWhole, 8);
            Assert.Equal(0, line.LineParam.EndPoint.XWhole, 8);
            Assert.Equal(-10, line.LineParam.EndPoint.YWhole, 8);
        }

        /// <summary>Invalid block references cannot silently drop geometry.</summary>
        [Theory]
        [InlineData("Absent", "")]
        [InlineData("Body", "30\n-2\n")]
        [InlineData("Body", "70\n2\n44\n100\n")]
        public void InvalidBlockReferencesCannotSilentlyDropGeometry(string blockName, string extraGroups)
        {
            DirectoryInfo directory = Directory.CreateTempSubdirectory("steelscam-dxf-insert-");
            try
            {
                string path = Path.Combine(directory.FullName, "fixture.DXF");
                File.WriteAllText(path, $"0\nSECTION\n2\nBLOCKS\n0\nBLOCK\n2\nBody\n0\nLINE\n10\n0\n20\n0\n11\n10\n21\n0\n0\nENDBLK\n0\nENDSEC\n0\nSECTION\n2\nENTITIES\n0\nINSERT\n2\n{blockName}\n{extraGroups}0\nENDSEC\n0\nEOF\n");
                InvalidDataException error = Assert.Throws<InvalidDataException>(() => StaticCanvas.OpenFile(path, TestContext.Current.CancellationToken));
                Assert.Contains(blockName, error.Message, StringComparison.Ordinal);
            }
            finally
            {
                directory.Delete(recursive: true);
            }
        }

        /// <summary>Reading nested blocks stops at cycles and the depth limit.</summary>
        [Theory]
        [InlineData(2, true)]
        [InlineData(33, false)]
        public void ReadingNestedBlocksStopsAtCyclesAndTheDepthLimit(int depth, bool cycle)
        {
            DirectoryInfo directory = Directory.CreateTempSubdirectory("steelscam-dxf-nesting-");
            try
            {
                string path = Path.Combine(directory.FullName, "fixture.DXF");
                StringBuilder contents = new("0\nSECTION\n2\nBLOCKS\n");
                for (int i = 0; i < depth; i++)
                {
                    _ = contents.Append(CultureInfo.InvariantCulture, $"0\nBLOCK\n2\nBlock{i}\n");
                    if (i < depth - 1)
                    {
                        _ = contents.Append(CultureInfo.InvariantCulture, $"0\nINSERT\n2\nblock{i + 1}\n");
                    }
                    else if (cycle)
                    {
                        _ = contents.Append("0\nINSERT\n2\nblock0\n");
                    }

                    _ = contents.Append("0\nENDBLK\n");
                }
                _ = contents.Append("0\nENDSEC\n0\nSECTION\n2\nENTITIES\n0\nINSERT\n2\nBLOCK0\n0\nENDSEC\n0\nEOF\n");
                File.WriteAllText(path, contents.ToString());
                InvalidDataException error = Assert.Throws<InvalidDataException>(() => StaticCanvas.OpenFile(path, TestContext.Current.CancellationToken));
                Assert.Contains(cycle ? "block0" : "block32", error.Message, StringComparison.Ordinal);
            }
            finally
            {
                directory.Delete(recursive: true);
            }
        }

        /// <summary>Non uniform block scaling keeps both axes of the ellipse on save.</summary>
        [Fact]
        public void NonUniformBlockScalingKeepsBothAxesOfTheEllipseOnSave()
        {
            DirectoryInfo directory = Directory.CreateTempSubdirectory("steelscam-ellipse-block-");
            try
            {
                Circle circle = new(new Vector2(4, 8), 10);
                Block block = new("CircleBlock", [circle]);
                DxfDocument document = new();
                document.AddEntity(new Insert(block, new Vector2(100, 200))
                {
                    Rotation = 90,
                    Scale = new Vector3(-2, 0.5, 1)
                });
                string source = Path.Combine(directory.FullName, "source.DXF");
                Assert.True(document.Save(source));
                List<IDrawObject> drawing = StaticCanvas.OpenFile(source, TestContext.Current.CancellationToken);
                AssertEllipse(drawing);

                string saved = Path.Combine(directory.FullName, "saved.DXF");
                Assert.True(new DXFImportExportExtended().Save(drawing, saved));
                AssertEllipse(StaticCanvas.OpenFile(saved, TestContext.Current.CancellationToken));
            }
            finally
            {
                directory.Delete(recursive: true);
            }

            static void AssertEllipse(List<IDrawObject> drawing)
            {
                InsertTool insert = Assert.IsType<InsertTool>(Assert.Single(drawing));
                EllipseParameter ellipse = Assert.IsType<EllipseTool>(Assert.Single(insert.InsertParam.InsertObjects)).EllipseParam;
                Assert.Equal(96, ellipse.CenterPoint.XWhole, 6);
                Assert.Equal(192, ellipse.CenterPoint.YWhole, 6);
                Assert.Equal(20, ellipse.XRadius, 6);
                Assert.Equal(5, ellipse.YRadius, 6);
                Assert.Equal(90, ellipse.Angle, 6);
                Assert.True(ellipse.IsFullEllipse);
            }
        }

        /// <summary>Does not discard line z when importing a dxf.</summary>
        [Theory]
        [InlineData("0", "2.5")]
        [InlineData("-2.5", "-2.5")]
        [InlineData("NaN", "0")]
        public void DoesNotDiscardLineZWhenImportingADxf(string startZ, string endZ)
        {
            const string start = "0\nSECTION\n2\nENTITIES\n0\nLINE\n10\n1\n20\n2\n";
            string contents = start + $"30\n{startZ}\n11\n10\n21\n12\n31\n{endZ}\n0\nENDSEC\n0\nEOF\n";
            using MemoryStream input = new(Encoding.ASCII.GetBytes(contents));
            _ = Assert.Throws<InvalidDataException>(() => DXFLibrary.Reader.Read(input, TestContext.Current.CancellationToken));
        }

        private static string CreateSplineDxf(string controlPointData)
        {
            return $"0\nSECTION\n2\nENTITIES\n0\nSPLINE\n70\n0\n71\n2\n72\n6\n73\n3\n40\n0\n40\n0\n40\n0\n40\n1\n40\n1\n40\n1\n{controlPointData}\n0\nENDSEC\n0\nEOF\n";
        }

        private static string SplineDxf(double[] knots, (double X, double Y)[] controls, double[] weights, int flags = 0, string otherEntities = "", int degree = 2)
        {
            StringBuilder groups = new(FormattableString.Invariant(
                $"0\nSECTION\n2\nHEADER\n9\n$ACADVER\n1\nAC1015\n9\n$INSUNITS\n70\n4\n0\nENDSEC\n0\nSECTION\n2\nENTITIES\n0\nSPLINE\n71\n{degree}\n70\n{flags}\n72\n{knots.Length}\n73\n{controls.Length}\n"));
            foreach (double knot in knots)
            {
                _ = groups.Append(FormattableString.Invariant($"40\n{knot:R}\n"));
            }

            foreach (double weight in weights)
            {
                _ = groups.Append(FormattableString.Invariant($"41\n{weight:R}\n"));
            }

            foreach ((double x, double y) in controls)
            {
                _ = groups.Append(FormattableString.Invariant($"10\n{x:R}\n20\n{y:R}\n30\n0\n"));
            }

            return groups.Append(otherEntities).Append("0\nENDSEC\n0\nEOF\n").ToString();
        }

        /// <summary>Reads legacy R12 entities in turkish culture.</summary>
        [Fact]
        public void ReadsLegacyR12EntitiesInTurkishCulture()
        {
            CultureInfo originalCulture = CultureInfo.CurrentCulture;
            try
            {
                CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("tr-TR");
                using FileStream input = File.OpenRead(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Cad", "legacy-r12.DXF"));
                DXFLibrary.Document document = DXFLibrary.Reader.Read(input, TestContext.Current.CancellationToken);
                Assert.True(input.CanRead);
                Assert.Contains("Steel's CAM", document.CreatedBy, StringComparison.Ordinal);
                DXFLibrary.Entity[] entities = [.. document.Entities.GetChildren().Cast<DXFLibrary.Entity>()];
                Assert.Collection(entities,
                    entity =>
                    {
                        DXFLibrary.Line line = Assert.IsType<DXFLibrary.Line>(entity);
                        Assert.Equal((1.25, -7.5, 13.75, -7.5), (line.StartX, line.StartY, line.EndX, line.EndY));
                    },
                    entity =>
                    {
                        DXFLibrary.Circle circle = Assert.IsType<DXFLibrary.Circle>(entity);
                        Assert.Equal((8.25, 10.5, 2.75), (circle.X, circle.Y, circle.Radius));
                    },
                    entity =>
                    {
                        DXFLibrary.Arc arc = Assert.IsType<DXFLibrary.Arc>(entity);
                        Assert.Equal((8.25, 10.5, 4.25, 350.0, 25.0), (arc.X, arc.Y, arc.Radius, arc.StartAngle, arc.EndAngle));
                    });
            }
            finally
            {
                CultureInfo.CurrentCulture = originalCulture;
            }
        }

        /// <summary>Verifies that DXF block coordinates use the same decimal separator in both cultures.</summary>
        [Theory]
        [InlineData("en-US")]
        [InlineData("tr-TR")]
        public void ReadsTheSameDxfBlockOriginAcrossCultures(string cultureName)
        {
            CultureInfo previousCulture = CultureInfo.CurrentCulture;
            try
            {
                CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo(cultureName);
                const string content = "0\nSECTION\n2\nBLOCKS\n0\nBLOCK\n2\nBody\n10\n2.75\n20\n-1.25\n30\n0.5\n" +
                    "0\nLINE\n10\n0\n20\n0\n11\n10\n21\n0\n0\nENDBLK\n0\nENDSEC\n" +
                    "0\nSECTION\n2\nENTITIES\n0\nINSERT\n2\nBody\n10\n0\n20\n0\n0\nENDSEC\n0\nEOF\n";
                using MemoryStream input = new(Encoding.ASCII.GetBytes(content));
                DXFLibrary.Document document = DXFLibrary.Reader.Read(input, TestContext.Current.CancellationToken);
                DXFLibrary.Block block = Assert.Single(document.Blocks.GetChildren().OfType<DXFLibrary.Block>(), item => item.BlockName == "Body");

                Assert.Equal((2.75, -1.25), (block.BasePoint.X, block.BasePoint.Y));
                Assert.Equal(0.5, block.Elevation);
            }
            finally
            {
                CultureInfo.CurrentCulture = previousCulture;
            }
        }

        /// <summary>Invalid or truncated drawings fail without closing the input.</summary>
        [Theory]
        [InlineData("not a DXF drawing")]
        [InlineData("0\nSECTION\n2\nCLASSES\n")]
        [InlineData("0\nSECTION\n2\nENTITIES\n0\nLINE\n10\n1.25\n")]
        public void InvalidOrTruncatedDrawingsFailWithoutClosingTheInput(string content)
        {
            using MemoryStream input = new(Encoding.ASCII.GetBytes(content));
            _ = Assert.Throws<InvalidDataException>(() => DXFLibrary.Reader.Read(input, TestContext.Current.CancellationToken));
            Assert.True(input.CanRead);
        }

        /// <summary>Desktop open rejects a complete entity followed by an invalid file ending.</summary>
        [Fact]
        public void DesktopOpenRejectsACompleteEntityFollowedByAnInvalidFileEnding()
        {
            DirectoryInfo directory = Directory.CreateTempSubdirectory("steelscam-invalid-dxf-");
            try
            {
                string path = Path.Combine(directory.FullName, "bad-ending.dxf");
                File.WriteAllText(path, "0\nSECTION\n2\nENTITIES\n0\nLINE\n8\n0\n10\n1\n20\n2\n11\n3\n21\n4\n" +
                    "0\nENDSEC\ninvalid\nEOF\n");

                _ = Assert.Throws<InvalidDataException>(() => StaticCanvas.OpenFile(path, TestContext.Current.CancellationToken));
            }
            finally
            {
                directory.Delete(recursive: true);
            }
        }

        /// <summary>Export replaces an existing file and preserves legacy comments and coordinates.</summary>
        [Fact]
        public void ExportReplacesAnExistingFileAndPreservesLegacyCommentsAndCoordinates()
        {
            DirectoryInfo directory = Directory.CreateTempSubdirectory("steelscam-dxf-");
            try
            {
                string path = Path.Combine(directory.FullName, "ölçü.dxf");
                File.WriteAllText(path, "previous file");
                DxfDocument document = new();
                Line line = new(new Vector2(1.25, -7.5), new Vector2(13.75, -7.5));
                line.SetDxfComment("cutting");
                document.AddEntity(line);

                Assert.True(DxfExportCompatibility.Save(document, path));
                Assert.Contains("\n999\ncutting\n", File.ReadAllText(path).ReplaceLineEndings("\n"), StringComparison.Ordinal);
                _ = Assert.Single(Directory.EnumerateFiles(directory.FullName));
                DxfDocument reopened = DxfDocument.Load(path);
                Line savedLine = Assert.Single(reopened.Entities.Lines);
                Assert.Equal(line.StartPoint, savedLine.StartPoint);
                Assert.Equal(line.EndPoint, savedLine.EndPoint);
                using FileStream stream = File.OpenRead(path);
                DXFLibrary.Document imported = DXFLibrary.Reader.Read(stream, TestContext.Current.CancellationToken);
                DXFLibrary.Line legacyLine = Assert.Single(imported.Entities.GetChildren().OfType<DXFLibrary.Line>());
                Assert.Equal((1.25, -7.5, 13.75, -7.5), (legacyLine.StartX, legacyLine.StartY, legacyLine.EndX, legacyLine.EndY));
                Assert.Equal("cutting", legacyLine.Comment);
            }
            finally
            {
                directory.Delete(recursive: true);
            }
        }

        /// <summary>Failed desktop dxf save keeps the drawing dirty and can be retried.</summary>
        [Fact]
        public void FailedDesktopDxfSaveKeepsTheDrawingDirtyAndCanBeRetried()
        {
            DirectoryInfo directory = Directory.CreateTempSubdirectory("steelscam-dxf-save-");
            try
            {
                DataModel model = new();
                LineTool line = LineTool.GetLine(new LineParameter(new UnitPoint(0, 0), new UnitPoint(25, 5)));
                model.AddObject(model.ActiveLayer, line);
                Assert.True(model.IsDirty);
                DirectoryInfo blocked = directory.CreateSubdirectory("blocked.DXF");
                string existing = Path.Combine(blocked.FullName, "sentinel.txt");
                File.WriteAllText(existing, "keep");
                _ = Assert.Throws<IOException>(() => model.Save(blocked.FullName));
                Assert.True(model.IsDirty);
                Assert.Equal("keep", File.ReadAllText(existing));
                Assert.Equal(blocked.FullName, Assert.Single(Directory.EnumerateFileSystemEntries(directory.FullName)));

                string saved = Path.Combine(directory.FullName, "drawing.dxf");
                File.Copy(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Cad", "legacy-r12.DXF"), saved);
                model.Save(saved);
                Assert.False(model.IsDirty);
                Assert.Equal(2, Directory.EnumerateFileSystemEntries(directory.FullName).Count());
                LineTool reopened = Assert.IsType<LineTool>(Assert.Single(StaticCanvas.OpenFile(saved, TestContext.Current.CancellationToken)));
                Assert.Equal((25, 5), (reopened.LineParam.EndPoint.XWhole, reopened.LineParam.EndPoint.YWhole));
            }
            finally
            {
                directory.Delete(recursive: true);
            }
        }
    }
}
