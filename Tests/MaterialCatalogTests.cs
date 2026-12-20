using System.IO;
using System.Text.Json;
using SteelsCAM.Data.Model;
using SteelsCAM.Data.Providers;
using Xunit;

namespace SteelsCAM.Tests
{
    public sealed class MaterialCatalogTests
    {
        [Theory]
        [InlineData(false, 5400)]
        [InlineData(true, 212)]
        public void ThicknessOverrideRoundTripsWithoutChangingDefaults(bool inch, long expectedSpeed)
        {
            DirectoryInfo directory = Directory.CreateTempSubdirectory("steelscam-catalog-");
            try
            {
                string path = Path.Combine(directory.FullName, "miş-ölçü.json");
                using MaterialCatalog catalog = new(inch, path);
                MaterialDataSet.MaterialThicknessRow thickness = catalog.GetThickness(51);
                Assert.Equal(expectedSpeed, thickness.CuttingSpeed);
                Assert.False(File.Exists(path));
                catalog.SaveThickness(51, thickness.Thickness, thickness.Offset, expectedSpeed + 17);

                using MaterialCatalog reopened = new(inch, path);
                Assert.Equal(expectedSpeed + 17, reopened.GetThickness(51).CuttingSpeed);
                using JsonDocument edits = JsonDocument.Parse(File.ReadAllText(path));
                JsonElement fields = edits.RootElement.GetProperty("Tables").GetProperty("MaterialThickness")
                    .GetProperty("51").GetProperty("Fields");
                _ = Assert.Single(fields.EnumerateObject());
                Assert.Equal(expectedSpeed + 17, fields.GetProperty("CuttingSpeed").GetInt64());

                using MaterialCatalog original = new(inch, Path.Combine(directory.FullName, "fresh.json"));
                Assert.Equal(expectedSpeed, original.GetThickness(51).CuttingSpeed);
            }
            finally
            {
                directory.Delete(recursive: true);
            }
        }
    }
}
