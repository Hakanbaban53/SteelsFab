using System;
using System.ComponentModel;
using System.IO;
using System.Data;
using System.Linq;
using System.Text.Json;
using SteelsFab.CadCam.CAD.Input.InputParamClasses;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.DrawingDialogs;
using SteelsFab.Data.Storage;
using SteelsFab.Data.Model;
using SteelsFab.Pipe.Editors;
using SteelsFab.Pipe.Geometry;
using Xunit;

namespace SteelsFab.Tests
{
    public sealed class AotContractTests
    {
        private static readonly JsonSerializerOptions LegacyPipeOptions = new() { WriteIndented = true, IncludeFields = true };

        [Fact]
        public void PipeJobBytesMatchTheExistingReflectionContract()
        {
            DirectoryInfo directory = Directory.CreateTempSubdirectory("steelsfab-aot-pipejob-");
            try
            {
                PipeDraft draft = new()
                {
                    Editor = 9,
                    Values = [0, 200, 6, 37.25],
                    Branches = [new VesselRadialPipes(80, 120, 350, -15, 37) { indexNo = 7 }]
                };
                string path = Path.Combine(directory.FullName, "legacy.pipejob");
                string legacy = JsonSerializer.Serialize(draft, LegacyPipeOptions);
                File.WriteAllText(path, legacy);
                PipeDraft reopened = PipeDraftFile.Load(path);
                Assert.Equal(7, Assert.Single(reopened.Branches).indexNo);
                PipeDraftFile.Save(path, reopened);
                Assert.Equal(legacy, File.ReadAllText(path));
            }
            finally
            {
                directory.Delete(recursive: true);
            }
        }

        [Fact]
        public void UpdatePreferenceBytesAndOldUserFilesStayCompatible()
        {
            DirectoryInfo directory = Directory.CreateTempSubdirectory("steelsfab-aot-update-");
            try
            {
                UpdatePreference saved = new(false, true, "1.2.3-önizleme");
                string path = Path.Combine(directory.FullName, "updates.json");
                string legacy = JsonSerializer.Serialize(saved);
                File.WriteAllText(path, legacy);
                Assert.Equal(saved, UpdatePreference.Read(path));
                saved.Save(path);
                Assert.Equal(legacy, File.ReadAllText(path));
                File.WriteAllText(path, /*lang=json,strict*/ "{\"AutoCheck\":false}");
                Assert.Equal(new UpdatePreference(false), UpdatePreference.Read(path));
            }
            finally
            {
                directory.Delete(recursive: true);
            }
        }

        [Theory]
        [InlineData("single")]
        [InlineData("group")]
        [InlineData("common")]
        [InlineData("connected")]
        public void PartCloneKeepsEveryConcreteRuntimeType(string kind)
        {
            BasePartInfo source = kind switch
            {
                "single" => new SinglePartInfo(),
                "group" => new GroupedPartInfo { Parts = [] },
                "common" => new CommonCutPartInfo { CommonCutTypes = [] },
                "connected" => new ConnectedPartInfo { CommonCutTypes = [] },
                _ => throw new ArgumentOutOfRangeException(nameof(kind))
            };
            source.Title = "AOT clone";
            source.Data = "part.dxf";
            source.TotalParts = 7;
            source.NestedParts = 2;
            BasePartInfo clone = (BasePartInfo)source.Clone();
            Assert.Equal(source.GetType(), clone.GetType());
            Assert.NotSame(source, clone);
            Assert.Equal((source.Title, source.Data, source.TotalParts, source.NestedParts),
                (clone.Title, clone.Data, clone.TotalParts, clone.NestedParts));
        }

        [Fact]
        public void RegisteredPropertyContractKeepsConvertersAndWritableProperties()
        {
            EditorMetadata.Register<ProbeInput>();
            ProbeInput input = new();
            PropertyDescriptor property = TypeDescriptor.GetPropertiesFromRegisteredType(input)[nameof(ProbeInput.Distance)]!;
            Assert.Null(PropertyInputValues.SetFromText(input, property, "12"));
            Assert.Equal(12, input.Distance);
            Assert.Equal("INVALID_PROPERTY_VALUE_MESSAGE", PropertyInputValues.SetFromText(input, property, "NaN"));
            Assert.Equal(12, input.Distance);
        }

        [Fact]
        public void ShapePropertyConvertersHaveExplicitRegisteredContracts()
        {
            EditorMetadata.EnsureRegistered();
            Type[] inputs = [.. typeof(SteelsFab.CadCam.Shared.Core.UnitPoint).Assembly.GetTypes()
                .Where(type => type.IsDefined(typeof(TypeConverterAttribute), inherit: false))];
            foreach (Type input in inputs)
            {
                foreach (PropertyDescriptor property in TypeDescriptor.GetProperties(input).Cast<PropertyDescriptor>()
                    .Where(property => property.IsBrowsable))
                {
                    Assert.True(TypeDescriptor.GetProvider(property.PropertyType).IsRegisteredType(property.PropertyType),
                        $"{input.Name}.{property.Name}: register {property.PropertyType} in EditorMetadata.");
                }
            }
        }

        [Fact]
        public void NotifyAllUsesTheStandardAllPropertiesEvent()
        {
            ProbeShape input = new();
            string? name = "unchanged";
            input.PropertyChanged += (_, change) => name = change.PropertyName;
            input.NotifyAll();
            Assert.Equal(string.Empty, name);
        }

        [Fact]
        public void MaterialFiltersUseOnlyThePrimitiveCatalogSchema()
        {
            MaterialCatalogStore store = new(false, Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".json"));
            using MaterialDataSet data = store.Read();
            Assert.All(data.Tables.Cast<DataTable>().SelectMany(table => table.Columns.Cast<DataColumn>()), column =>
            {
                Assert.Contains(column.DataType, new[] { typeof(string), typeof(long), typeof(double), typeof(bool) });
                Assert.Empty(column.Expression);
            });
            DataRow row = data.MaterialThickness.Rows[0];
            long id = row.Field<long>("MaterialThicknessId");
            _ = Assert.Single(data.MaterialThickness.Select($"MaterialThicknessId={id}"));
            Assert.NotEmpty(data.MaterialThickness.Select("Thickness > 0", "Thickness ASC"));
            Assert.NotEmpty(data.MaterialThickness.Select($"MaterialTypeId IN ({row.Field<long>("MaterialTypeId")})"));
        }

        private sealed class ProbeInput
        {
            public double Distance { get; set; }
        }

        private sealed class ProbeShape : ShapeEditInputParameters
        {
            public override void UpdateOriginalObjects(System.Collections.Generic.IReadOnlyList<SteelsFab.CadCam.Shared.Core.IDrawObject> shapesToUpdate)
            {
            }
        }
    }
}
