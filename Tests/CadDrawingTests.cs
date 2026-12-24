using SteelsCAM.CadCam.Shared.Core;
using SteelsCAM.CadCam.Shared.ImportExport;
using System;
using System.IO;
using System.Linq;
using netDxf.Entities;
using Xunit;

namespace SteelsCAM.Tests
{
    /// <summary>Cad drawing tests.</summary>
    public sealed class CadDrawingTests
    {
        internal static string LegacyDxf => Path.Combine(AppContext.BaseDirectory, "Fixtures", "Cad", "legacy-r12.DXF");

        /// <summary>Legacy drawing can be edited saved and reopened.</summary>
        [Fact]
        public void LegacyDrawingCanBeEditedSavedAndReopened()
        {
            using FileStream input = File.OpenRead(LegacyDxf);
            CadDrawing drawing = CadDrawing.Read(input, TestContext.Current.CancellationToken);
            Assert.Equal(3, drawing.Entities.Count());
            Assert.False(drawing.IsDirty);
            UnitPoint first = new(66, 30);
            UnitPoint second = new(70, 33);
            Assert.False(drawing.Draw(CommonEnums.EShape.Circle, first, first));
            Assert.False(drawing.Draw(CommonEnums.EShape.Rectangle, first, new UnitPoint(66, 33)));
            Assert.False(drawing.CanUndo);
            Assert.True(drawing.Draw(CommonEnums.EShape.Circle, first, second));
            Assert.True(drawing.Draw(CommonEnums.EShape.Rectangle, first, second));
            Assert.True(drawing.IsDirty);
            drawing.Undo();
            Assert.True(drawing.CanRedo);
            Assert.DoesNotContain(drawing.Entities, entity => entity is Polyline2D);
            drawing.Redo();
            _ = Assert.Single(drawing.Entities.OfType<Polyline2D>());

            DirectoryInfo temporary = Directory.CreateTempSubdirectory("steelscam-cad-");
            try
            {
                _ = Assert.Throws<DirectoryNotFoundException>(() => drawing.Save(Path.Combine(temporary.FullName, "missing", "drawing.dxf")));
                Assert.True(drawing.IsDirty);
                string path = Path.Combine(temporary.FullName, "drawing.dxf");
                File.WriteAllText(path, "previous version");
                Assert.True(drawing.Save(path));
                Assert.False(drawing.IsDirty);
                using FileStream saved = File.OpenRead(path);
                Assert.Equal(netDxf.Header.DxfVersion.AutoCad12, netDxf.DxfDocument.CheckDxfFileVersion(saved));
                saved.Position = 0;
                CadDrawing reopened = CadDrawing.Read(saved, TestContext.Current.CancellationToken);
                Assert.Equal(5, reopened.Entities.Count());
                Assert.Contains(reopened.Entities.OfType<Circle>(), circle => circle.Center.X == 66 && circle.Radius == 5);
                Assert.True(Assert.Single(reopened.Entities.OfType<Polyline2D>()).IsClosed);
                Assert.Equal(350, Assert.Single(reopened.Entities.OfType<Arc>()).StartAngle, 8);
                Assert.Equal(1.25, Assert.Single(reopened.Entities.OfType<Line>()).StartPoint.X);
                Polyline2D rectangle = Assert.Single(drawing.Entities.OfType<Polyline2D>());
                Assert.True(drawing.Delete(rectangle));
                Assert.True(drawing.IsDirty);
                drawing.Undo();
                Assert.False(drawing.IsDirty);
            }
            finally
            {
                temporary.Delete(recursive: true);
            }
        }
    }
}
