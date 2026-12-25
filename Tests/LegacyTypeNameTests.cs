using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ImportExport;
using Xunit;

namespace SteelsFab.Tests
{
    public sealed class LegacyTypeNameTests
    {
        private static readonly Dictionary<string, string> Renamed = new(StringComparer.Ordinal)
        {
            ["ShapeIntersectionHelperExtended"] = "ShapeIntersectionHelper",
            ["MarkigOptionSettingValue"] = "MarkingOptionSettingValue",
            ["ParameterePair"] = "ParameterPair",
            ["UnDoRedoTextMarkAdd"] = "UndoRedoTextMarkAdd",
            ["UnDoRedoTextMarkRemove"] = "UndoRedoTextMarkRemove",
            ["MarkingFailtype"] = "MarkingFailType",
            ["ShapeHelperExtended"] = "ShapeOffsetHelper",
            ["UndoRedoBevelOffsetExtended"] = "UndoRedoBevelContourOffset",
        };

        /// <summary>Binary drawings name their CLR types, so every name once written has to keep loading.</summary>
        [Fact]
        public void EveryTypeNameWrittenByEarlierVersionsStillBinds()
        {
            string[] names = File.ReadAllLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Legacy", "drawing-type-names.txt"));
            string assembly = typeof(LegacyDrawingBinder).Assembly.GetName().Name!;

            string[] lost = [.. names.Where(name =>
                (LegacyDrawingBinder.BindToType(assembly, name) ?? Type.GetType($"{name}, {assembly}"))?.Name
                    != Current(name))];

            Assert.NotEmpty(names);
            Assert.Empty(lost);
        }

        /// <summary>Binary drawings also carry the assembly name the application was built with.</summary>
        [Fact]
        public void EveryTypeNameStillBindsWithTheOriginalAssemblyName()
        {
            const string assembly = "SteelsCAM.CadCam, Version=0.1.3.0, Culture=neutral, PublicKeyToken=null";
            string[] names = File.ReadAllLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Legacy", "drawing-type-names.txt"));

            string[] lost = [.. names.Where(name =>
                (LegacyDrawingBinder.BindToType(assembly, name) ?? Type.GetType($"{name}, {assembly}"))?.Name
                    != Current(name))];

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
            Assert.NotNull(LegacyDrawingBinder.BindToType("System.Private.CoreLib", name));
        }

        private static string Current(string name)
        {
            string simple = name[(name.LastIndexOfAny(['.', '+']) + 1)..];
            simple = Renamed.GetValueOrDefault(simple, simple);
            return simple == "eFPSimplifyTools" ? simple[1..]
                : simple is ['e', var second, ..] && char.IsUpper(second) ? "E" + simple[1..] : simple;
        }
    }
}
