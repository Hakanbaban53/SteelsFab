using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using netDxf.Units;
using SteelsFab.CadCam.Shared.Core;
using Xunit;
using DXFLibrary = SteelsFab.CadCam.Shared.DXFLibrary;

namespace SteelsFab.Tests
{
    public sealed class DxfSavedUnitsTests
    {
        [Fact]
        public void LegacyWriterDeclaresMillimetersEvenWithoutEntities()
        {
            DXFLibrary.Document document = DXFLibrary.Writer.CreateR12Document();
            using MemoryStream output = new();
            DXFLibrary.Writer.Write(document, output);
            byte[] bytes = output.ToArray();

            Assert.Contains("9\n$ACADVER\n1\nAC1009\n", Encoding.UTF8.GetString(bytes), StringComparison.Ordinal);
            Assert.Contains("9\n$INSUNITS\n70\n4\n", Encoding.UTF8.GetString(bytes), StringComparison.Ordinal);
            using MemoryStream input = new(bytes);
            DXFLibrary.Document reopened = DXFLibrary.Reader.Read(input, TestContext.Current.CancellationToken);
            Assert.Equal((short)DrawingUnits.Millimeters, reopened.Header!.GetVariableValue("$INSUNITS"));
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void MillimeterCadSaveReopensWithoutUnitPromptOrGeometryChanges(bool modern)
        {
            DirectoryInfo directory = Directory.CreateTempSubdirectory("steelsfab-dxf-saved-units-");
            try
            {
                UnitPoint start = new(-12.5, 6.25);
                UnitPoint end = new(112.75, 6.25);
                UnitPoint center = new(40.5, -15.25);
                const double radius = 3.125;
                LineTool line = LineTool.GetLine(new LineParameter(start, end));
                CircleTool circle = CircleTool.GetCircle(new CircleParameter(center, radius));
                if (modern)
                {
                    line.DxfLayerName = "saved-geometry";
                }

                DxfImportExport format = new(CommonEnums.EMeasurementUnit.MM)
                {
                    CancellationToken = TestContext.Current.CancellationToken
                };
                string path = Path.Combine(directory.FullName, "drawing.dxf");
                Assert.True(format.Save([line, circle], path));

                for (int save = 0; save < 2; save++)
                {
                    string text = File.ReadAllText(path).Replace("\r\n", "\n", StringComparison.Ordinal);
                    Assert.Contains("$INSUNITS\n70\n4\n", text, StringComparison.Ordinal);
                    if (!modern)
                    {
                        Assert.Contains("$ACADVER\n1\nAC1009\n", text, StringComparison.Ordinal);
                    }

                    List<IDrawObject> reopened = format.Open(path, reportInvalidFormat: false, (_, _) =>
                    {
                        Assert.Fail("A saved millimeter drawing must not ask the user to choose units.");
                        return DrawingUnits.Inches;
                    });
                    Assert.Equal(2, reopened.Count);
                    LineTool savedLine = Assert.Single(reopened.OfType<LineTool>());
                    CircleTool savedCircle = Assert.Single(reopened.OfType<CircleTool>());
                    Assert.Equal(start, savedLine.LineParam.StartPoint);
                    Assert.Equal(end, savedLine.LineParam.EndPoint);
                    Assert.Equal(center, savedCircle.CircleParam.CenterPoint);
                    Assert.Equal(radius, savedCircle.CircleParam.Radius);
                    Assert.True(format.Save(reopened, path));
                }
            }
            finally
            {
                directory.Delete(recursive: true);
            }
        }
    }
}
