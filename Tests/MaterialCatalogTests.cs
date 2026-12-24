using System.IO;
using System.Text.Json;
using SteelsCAM.Data.Model;
using SteelsCAM.Data.Providers;
using Xunit;

namespace SteelsCAM.Tests
{
    /// <summary>Isolates tests that reset the active material catalog.</summary>
    [CollectionDefinition(nameof(MaterialCatalogTests), DisableParallelization = true)]
    public sealed class MaterialCatalogTestScope;

    /// <summary>Material catalog tests.</summary>
    [Collection(nameof(MaterialCatalogTests))]
    public sealed class MaterialCatalogTests
    {
        /// <summary>Thickness override round trips without changing defaults.</summary>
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
                MaterialDataSet.MaterialThicknessRow thickness = Assert.IsType<MaterialDataSet.MaterialThicknessRow>(catalog.GetThickness(51));
                Assert.Equal(expectedSpeed, thickness.CuttingSpeed);
                Assert.Null(catalog.GetThickness(long.MaxValue));
                Assert.False(File.Exists(path));
                catalog.SaveThickness(51, thickness.Thickness, thickness.Offset, expectedSpeed + 17);

                using MaterialCatalog reopened = new(inch, path);
                Assert.Equal(expectedSpeed + 17, Assert.IsType<MaterialDataSet.MaterialThicknessRow>(reopened.GetThickness(51)).CuttingSpeed);
                using JsonDocument edits = JsonDocument.Parse(File.ReadAllText(path));
                JsonElement fields = edits.RootElement.GetProperty("Tables").GetProperty("MaterialThickness")
                    .GetProperty("51").GetProperty("Fields");
                _ = Assert.Single(fields.EnumerateObject());
                Assert.Equal(expectedSpeed + 17, fields.GetProperty("CuttingSpeed").GetInt64());

                using MaterialCatalog original = new(inch, Path.Combine(directory.FullName, "fresh.json"));
                Assert.Equal(expectedSpeed, Assert.IsType<MaterialDataSet.MaterialThicknessRow>(original.GetThickness(51)).CuttingSpeed);
            }
            finally
            {
                directory.Delete(recursive: true);
            }
        }

        /// <summary>Verifies that new material types use the active provider after a flush.</summary>
        [Fact]
        public void FlushingTheMaterialTypeProviderReplacesItsNewRowDefaults()
        {
            MaterialDataProvider.FlushDataSet();
            try
            {
                MaterialDataSet.MaterialTypeDataTable types = MaterialDataProvider.MaterialDataSet.MaterialType;
                _ = MaterialTypeDataProvider.Instance.GetMaterialTypes(51);
                Assert.Equal(51, Assert.IsType<MaterialDataSet.MaterialTypeRow>(types.NewRow()).MaterialId);

                MaterialTypeDataProvider.Flush();
                _ = MaterialTypeDataProvider.Instance.GetMaterialTypes(52);

                Assert.Equal(52, Assert.IsType<MaterialDataSet.MaterialTypeRow>(types.NewRow()).MaterialId);
            }
            finally
            {
                MaterialDataProvider.FlushDataSet();
            }
        }
    }
}
