using System;
using System.IO;
using System.Linq;
using SteelsCAM.CadCam.Shared.Core;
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

        /// <summary>The formatter leaves a member at its default when its enumeration does not bind, without failing.</summary>
        [Fact]
        public void EnumerationValuesSurviveLoadingAnEarlierBinaryDrawing()
        {
            ArcTool? arc = SerializationHelper.ProtoDeserialize<ArcTool>(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Legacy", "arc-tool.bin"));

            Assert.NotNull(arc);
            Assert.Equal(CommonEnums.BevelOperationMode.Bevel, arc.BevelOperationMode);
            Assert.Equal(ProductionRole.Cut, arc.ProductionRole);
        }

        /// <summary>Collection names carry their element types, including interfaces.</summary>
        [Theory]
        [InlineData("System.Collections.Generic.List`1[[SteelsCAM.CadCam.UndoRedo.IUndoRedoBase, SteelsCAM.CadCam]]")]
        [InlineData("System.Collections.Generic.Dictionary`2[[SteelsCAM.CadCam.ICanvasLayer, SteelsCAM.CadCam],[System.Collections.Generic.List`1[[SteelsCAM.CadCam.IDrawObject, SteelsCAM.CadCam]], System.Private.CoreLib]]")]
        [InlineData("System.Nullable`1[[SteelsCAM.CadCam.DxfColor, SteelsCAM.CadCam]]")]
        public void CollectionNamesWrittenByEarlierVersionsStillBind(string name)
        {
            Assert.NotNull(LegacyDrawingBinder.Instance.BindToType("System.Private.CoreLib", name));
        }

        private static string Current(string name)
        {
            string simple = name[(name.LastIndexOfAny(['.', '+']) + 1)..];
            if (simple == "eFPSimplifyTools")
            {
                return simple[1..];
            }
            return simple is ['e', var second, ..] && char.IsUpper(second) ? "E" + simple[1..] : simple;
        }
    }
}
