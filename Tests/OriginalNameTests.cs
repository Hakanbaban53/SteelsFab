using System.IO;
using SteelsFab.CadCam.CAM.ImportExport;
using Xunit;

namespace SteelsFab.Tests
{
    public sealed class OriginalNameTests
    {
        [Fact]
        public void ReadsAnEssiJobHeaderThatHasOnlyTheOriginalProductLine()
        {
            using StringReader reader = new("Steel's CAM V0.1.3\n4\n");
            string? line = null;
            int lineNumber = 0;
            string shapeId = "none";

            Assert.NotNull(ESSIImportExport.ReadEssiComment(reader, ref line, ref lineNumber, ref shapeId));
            Assert.Equal("none", shapeId);
        }
    }
}
