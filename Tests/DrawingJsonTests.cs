using SteelsFab.CadCam.CAM.Sheets;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ImportExport;
using SteelsFab.CadCam.Shared.UndoRedo;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json.Nodes;
using Xunit;

namespace SteelsFab.Tests
{
    public sealed class DrawingJsonTests
    {
        [Fact]
        public void EveryStaticContractAccessorResolvesToItsDeclaredMember()
        {
            foreach (System.Type type in DrawingJson.StoredObjectTypes)
            {
                object value = DrawingJson.Create(type);
                foreach (DrawingMember member in DrawingJson.Members(type))
                {
                    object? current = member.Get(value);
                    member.Set(value, current);
                }
            }
        }

        [Fact]
        public void SheetsAreCompressedAndPlainSheetsStillOpen()
        {
            SheetInfo sheet = new() { SheetSize = new System.Drawing.SizeF(2000, 1000) };
            using MemoryStream plain = new();
            DrawingJson.Serialize(plain, sheet);
            string path = Path.Combine(Directory.CreateTempSubdirectory("steelsfab-compressed-").FullName, "sheet.NEST");
            try
            {
                NativeDrawingFile.SaveSheet(path, sheet);
                byte[] saved = File.ReadAllBytes(path);

                Assert.Equal([0x1F, 0x8B], saved[..2]);
                Assert.True(saved.Length < plain.Length / 2);
                foreach (byte[] content in new[] { saved, plain.ToArray() })
                {
                    using MemoryStream input = new(content);
                    Assert.Equal(sheet.SheetSize, NativeDrawingFile.ReadSheet(input, TestContext.Current.CancellationToken).SheetSize);
                }
                using MemoryStream truncated = new(saved[..(saved.Length / 2)]);
                _ = Assert.Throws<InvalidDataException>(() => NativeDrawingFile.ReadSheet(truncated, TestContext.Current.CancellationToken));
            }
            finally
            {
                Directory.Delete(Path.GetDirectoryName(path)!, recursive: true);
            }
        }

        /// <summary>Each part sent to the nesting is saved on its own, so its size must not grow with the drawing it comes from.</summary>
        [Fact]
        public void PartFilesDoNotHoldTheRestOfTheDrawing()
        {
            DrawingLayer layer = new(CommonEnums.CanvasLayers.ActiveLayer, isSelectable: true);
            List<IDrawObject> drawing = [.. Enumerable.Range(0, 50).Select(index =>
                CircleTool.GetCircle(new CircleParameter(new UnitPoint(index * 10, 0), 4)))];
            drawing.ForEach(layer.AddObject);
            string directory = Directory.CreateTempSubdirectory("steelsfab-part-").FullName;
            try
            {
                string path = Path.Combine(directory, "part.CCA");
                Assert.True(new CCAImportExport().Save([drawing[3]], path));

                Assert.DoesNotContain("DrawingLayer", File.ReadAllText(path), System.StringComparison.Ordinal);
                IDrawObject reopened = Assert.Single(new CCAImportExport().Open(path));
                Assert.Equal(((CircleParameter)drawing[3].ShapeParam).CenterPoint, ((CircleParameter)reopened.ShapeParam).CenterPoint);
                Assert.Same(layer, drawing[3].ShapeParam.Layer);
            }
            finally
            {
                Directory.Delete(directory, recursive: true);
            }
        }

        [Fact]
        public void ContourBackReferencesCanFormCycles()
        {
            CloseShapeTool contour = CloseShapeTool.CreateCloseShapeFromDrawObject(
                CircleTool.GetCircle(new CircleParameter(new UnitPoint(0, 0), 5)));
            DrawingMember reference = DrawingJson.Members(typeof(CloseShapeTool)).Single(member => member.Name == "OffsettedInner");
            reference.Set(contour, contour);

            CloseShapeTool reopened = DrawingJson.DeepClone(contour);

            Assert.Same(reopened, reference.Get(reopened));
        }

        [Fact]
        public void SheetHistoryAndLayerKeepTheSameDrawingObject()
        {
            LineTool line = LineTool.GetLine(new LineParameter(new UnitPoint(1, 2), new UnitPoint(3, 4)));
            DrawingLayer layer = new(CommonEnums.CanvasLayers.ActiveLayer, true);
            layer.AddObject(line);
            UndoRedoBuffer history = new();
            history.AddCommand(new UndoRedoAdd(layer, line));
            SheetInfo original = new()
            {
                SheetSize = new System.Drawing.SizeF(100, 200),
                ActiveLayer = layer,
                UndoRedoBuffer = history
            };

            SheetInfo reopened = DrawingJson.DeepClone(original);

            IDrawObject placed = Assert.Single(reopened.ActiveLayer!.Objects);
            UndoRedoAdd undo = Assert.IsType<UndoRedoAdd>(reopened.UndoRedoBuffer!.GetLastUndoCommand());
            Assert.Same(placed, undo.GetFirstDrawingObject());
            Assert.NotSame(line, placed);
            Assert.True(reopened.UndoRedoBuffer.CanUndo);
            Assert.True(reopened.UndoRedoBuffer.Dirty);
        }

        [Fact]
        public void RepeatedReferencesStaySharedButCopiesStayIndependent()
        {
            LineTool line = LineTool.GetLine(new LineParameter(new UnitPoint(1.12345678901234, 2), new UnitPoint(3, 4)));
            List<IDrawObject> source = [line, line, line.Clone()];

            List<IDrawObject> reopened = DrawingJson.DeepClone(source);

            Assert.Same(reopened[0], reopened[1]);
            Assert.NotSame(reopened[0], reopened[2]);
            Assert.Equal(line.ShapeParam.Points[0], reopened[0].ShapeParam.Points[0]);
        }

        [Fact]
        public void NonFiniteGeometrySentinelsSurviveTheJsonFormat()
        {
            UnitPoint empty = DrawingJson.DeepClone(UnitPoint.Empty);
            UnitPoint sentinel = DrawingJson.DeepClone(new UnitPoint(double.NaN, double.PositiveInfinity));

            Assert.Equal(UnitPoint.Empty, empty);
            Assert.True(double.IsNaN(sentinel.XWhole));
            Assert.True(double.IsPositiveInfinity(sentinel.YWhole));
        }

        [Theory]
        [InlineData("PB")]
        [InlineData("PBpayload")]
        [InlineData("")]
        [InlineData("{")]
        [InlineData("{}")]
        [InlineData("""{"Format":"SteelsFab.Json","Version":1,"Root":{},"Objects":null}""")]
        [InlineData("""{"Format":"SteelsFab.Json","Version":1,"Root":{"Reference":1},"Objects":[null]}""")]
        public void ObsoleteAndCorruptFilesAreRejectedWithALocalizedMessage(string content)
        {
            using MemoryStream stream = new(Encoding.UTF8.GetBytes(content));

            InvalidDataException error = Assert.Throws<InvalidDataException>(() => DrawingJson.Deserialize<List<IDrawObject>>(stream));

            Assert.Equal(Localization.LocalizedText.GetRequired("Drawing.UnsupportedNativeFormat"), error.Message);
        }

        [Theory]
        [InlineData("CCA")]
        [InlineData("PIPE")]
        [InlineData("NEST")]
        [InlineData("CCM")]
        public void OldFilesCannotSilentlyOpenAsEmptyDocuments(string extension)
        {
            string directory = Directory.CreateTempSubdirectory("steelsfab-obsolete-").FullName;
            try
            {
                string path = Path.Combine(directory, "old." + extension);
                File.WriteAllBytes(path, [0x50, 0x42, 0x0a, 0x00]);
                _ = Assert.Throws<InvalidDataException>(() =>
                {
                    _ = extension is "NEST" or "CCM" ? (object?)SheetHelper.LoadSheet(path) : new CCAImportExport().Open(path);
                });
            }
            finally
            {
                Directory.Delete(directory, recursive: true);
            }
        }

        [Fact]
        public void DuplicateVersionFieldsAreRejectedInsteadOfUsingTheLastOne()
        {
            string valid = Encoding.UTF8.GetString(DrawingJson.Encode(new List<IDrawObject>()));
            string ambiguous = valid.Replace("\"Version\":1", "\"Version\":2,\"Version\":1", System.StringComparison.Ordinal);

            _ = Assert.Throws<InvalidDataException>(() => DrawingJson.Decode(Encoding.UTF8.GetBytes(ambiguous)));
        }

        [Theory]
        [InlineData("\"Type\":\"float64\"", "\"Type\":\"float64\",\"Type\":\"float64\"")]
        [InlineData("\"Type\":\"float64\"", "\"Type\":\"float64\",\"Other\":\"1\"")]
        [InlineData("{\"Type\":\"float64\",\"Text\":\"2\"}", "null")]
        public void MalformedValuesAreRejected(string valid, string malformed)
        {
            string document = Encoding.UTF8.GetString(DrawingJson.Encode(new UnitPoint(1, 2)));
            Assert.Contains(valid, document, System.StringComparison.Ordinal);

            _ = Assert.Throws<InvalidDataException>(() =>
                DrawingJson.Decode(Encoding.UTF8.GetBytes(document.Replace(valid, malformed, System.StringComparison.Ordinal))));
        }

        [Fact]
        public void FieldsOpenInAnyOrder()
        {
            JsonObject document = JsonNode.Parse(DrawingJson.Encode(new UnitPoint(1, 2)))!.AsObject();
            JsonObject fields = document["Objects"]![0]!["Fields"]!.AsObject();
            document["Objects"]![0]!["Fields"] = new JsonObject(fields.Reverse().Select(field =>
                new System.Collections.Generic.KeyValuePair<string, JsonNode?>(field.Key, field.Value!.DeepClone())));

            Assert.Equal(new UnitPoint(1, 2), DrawingJson.Decode(Encoding.UTF8.GetBytes(document.ToJsonString())));
        }

        [Fact]
        public void UnsupportedVersionsFieldsTypesAndDanglingReferencesAreRejected()
        {
            byte[] valid = DrawingJson.Encode(new List<IDrawObject>());
            JsonObject future = JsonNode.Parse(valid)!.AsObject();
            future["Version"] = 2;
            _ = Assert.Throws<InvalidDataException>(() => DrawingJson.Decode(Encoding.UTF8.GetBytes(future.ToJsonString())));

            JsonObject unknown = JsonNode.Parse(valid)!.AsObject();
            unknown["Objects"]![0]!["Type"] = "arbitrary.clr.Type, arbitrary.Assembly";
            _ = Assert.Throws<InvalidDataException>(() => DrawingJson.Decode(Encoding.UTF8.GetBytes(unknown.ToJsonString())));

            JsonObject reference = JsonNode.Parse(valid)!.AsObject();
            reference["Root"]!["Reference"] = 200;
            _ = Assert.Throws<InvalidDataException>(() => DrawingJson.Decode(Encoding.UTF8.GetBytes(reference.ToJsonString())));

            JsonObject field = JsonNode.Parse(DrawingJson.Encode(new UnitPoint(1, 2)))!.AsObject();
            field["Objects"]![0]!["Fields"]!["future-field"] = new JsonObject();
            _ = Assert.Throws<InvalidDataException>(() => DrawingJson.Decode(Encoding.UTF8.GetBytes(field.ToJsonString())));
        }
    }
}
