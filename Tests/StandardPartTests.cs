using SteelsCAM.CadCam.Shared.Core;
using SteelsCAM.CadCam.Shared.ImportExport;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using netDxf.Entities;
using Xunit;

namespace SteelsCAM.Tests
{
    /// <summary>Standard part tests.</summary>
    public sealed class StandardPartTests
    {
        private static string TemplatePath(string folder, string file)
        {
            return Path.Combine(AppContext.BaseDirectory, "StandardParts", folder, file);
        }

        /// <summary>Rejects missing standard-part templates before conversion.</summary>
        [Fact]
        public void StandardPartConversionsRejectNullTemplate()
        {
            _ = Assert.Throws<ArgumentNullException>(() => StandardPartLibHelper.GetCamShapeOfPartLibShape(null!));
            _ = Assert.Throws<ArgumentNullException>(() =>
                CadDrawing.CreateStandardPart(null!, CommonEnums.EMeasurementUnit.MM));
        }

        /// <summary>Existing cca templates produce the same geometry in both units.</summary>
        [Fact]
        public void ExistingCcaTemplatesProduceTheSameGeometryInBothUnits()
        {
            int[] expectedCounts = [1, 10, 1, 13, 2, 6, 5, 8, 3, 3, 4, 8, 5, 8, 4, 4, 4, 4, 6, 13, 6, 6, 33, 8, 4];
            CultureInfo previous = CultureInfo.CurrentCulture;
            try
            {
                CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("tr-TR");
                foreach (string folder in new[] { "MM", "INCH" })
                {
                    Dictionary<int, string> files = StandardPartLibHelper.EnumeratePartFiles(Path.GetDirectoryName(TemplatePath(folder, "Shape1.cca"))!)
                        .ToDictionary(file => int.Parse(Path.GetFileNameWithoutExtension(file).AsSpan(5), CultureInfo.InvariantCulture));
                    Assert.Equal(25, files.Count);
                    foreach ((int number, string path) in files)
                    {
                        using FileStream file = File.OpenRead(path);
                        StandardPartLibHelper.PartLibShape template = StandardPartLibHelper.ReadPart(file);
                        CommonEnums.EMeasurementUnit units = folder == "INCH" ? CommonEnums.EMeasurementUnit.INCH : CommonEnums.EMeasurementUnit.MM;
                        CadDrawing drawing = CadDrawing.CreateStandardPart(template, units);
                        Assert.Equal(expectedCounts[number - 1], drawing.Entities.Count());
                        if (number == 1)
                        {
                            Circle circle = Assert.IsType<Circle>(Assert.Single(drawing.Entities));
                            Assert.Equal(folder == "MM" ? 200 : 7.86, circle.Radius, 3);
                        }
                        if (number == 25 && folder == "MM")
                        {
                            Arc arc = Assert.Single(drawing.Entities.OfType<Arc>(), value => value.Center.X < 0);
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

        /// <summary>Part template round trip retains edited dimensions and history.</summary>
        [Fact]
        public void PartTemplateRoundTripRetainsEditedDimensionsAndHistory()
        {
            using FileStream original = File.OpenRead(TemplatePath("MM", "Shape1.cca"));
            StandardPartLibHelper.PartLibShape template = StandardPartLibHelper.ReadPart(original);
            _ = Assert.IsType<StandardPartLibHelper.PartLibShape>(template);
            template.Inputs.Single(input => input.InputName == "d").InputValue = "102,5";
            using MemoryStream buffer = new();
            StandardPartLibHelper.WritePart(buffer, template);
            Assert.StartsWith("PB", System.Text.Encoding.ASCII.GetString(buffer.GetBuffer(), 0, 2), StringComparison.Ordinal);
            buffer.Position = 0;
            StandardPartLibHelper.PartLibShape reopened = StandardPartLibHelper.ReadPart(buffer);
            CadDrawing part = CadDrawing.CreateStandardPart(reopened, CommonEnums.EMeasurementUnit.MM);
            CadDrawing drawing = new();
            drawing.InsertStandardPart(part, new UnitPoint(10, 20));
            Circle circle = Assert.IsType<Circle>(Assert.Single(drawing.Entities));
            Assert.Equal(51.25, circle.Radius);
            Assert.Equal(10, circle.Center.X);
            Assert.Equal(20, circle.Center.Y);
            drawing.Undo();
            Assert.Empty(drawing.Entities);
            drawing.Redo();
            Assert.Same(circle, Assert.Single(drawing.Entities));
            using MemoryStream invalid = new([0, 0, 0, 0]);
            _ = Assert.Throws<InvalidDataException>(() => StandardPartLibHelper.ReadPart(invalid));
        }
    }
}
