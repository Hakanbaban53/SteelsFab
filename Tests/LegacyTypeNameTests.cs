using System;
using System.IO;
using System.Linq;
using SteelsCAM.CadCam.Shared.ImportExport;
using Xunit;

namespace SteelsCAM.Tests
{
    public sealed class LegacyTypeNameTests
    {
        /// <summary>Binary drawings name their CLR types, so every name once written has to keep loading.</summary>
        [Fact]
        public void EveryTypeNameWrittenByEarlierVersionsStillBinds()
        {
            string[] names = File.ReadAllLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Legacy", "drawing-type-names.txt"));
            string assembly = typeof(LegacyDrawingBinder).Assembly.GetName().Name!;

            string[] lost = [.. names.Where(name =>
                (LegacyDrawingBinder.Instance.BindToType(assembly, name) ?? Type.GetType($"{name}, {assembly}"))?.Name
                    != Current(name))];

            Assert.NotEmpty(names);
            Assert.Empty(lost);
        }

        private static string Current(string name)
        {
            string simple = name[(name.LastIndexOfAny(['.', '+']) + 1)..];
            return name.Contains("CommonEnums+e", StringComparison.Ordinal) ? "E" + simple[1..] : simple;
        }
    }
}
