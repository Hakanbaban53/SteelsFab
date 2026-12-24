using System.Collections.Generic;
using System.IO;
using ProtoBuf;
using SteelsCAM.CadCam;
using SteelsCAM.CadCam.CAM;
using SteelsCAM.CadCam.UndoRedo;
using SteelsCAM.DrawingGeometry;
using Xunit;

namespace SteelsCAM.Tests
{
    /// <summary>Undo steps are saved with the drawing, often before the values for redo are recorded.</summary>
    public sealed class UndoSerializationTests
    {
        [Fact]
        public void UndoStepsWithoutRedoValuesCanBeSavedAndOpened()
        {
            ProtoBufInitializer.Init();
            LineTool line = LineTool.GetLine(new LineParameter(new UnitPoint(0, 0), new UnitPoint(10, 0)));

            _ = Reload(new UndoRedoShapeModify("cam", "contour", [line]));
            _ = Reload(new UndoRedoCutEdgeNotCutEdge("cam", "contour", [line]));
            _ = Reload(new UndoRedoOperationMode([line], [default]));
            Assert.Null(Reload(new UndoRedoPartConnectionData { CommonCutGroupId = 4 }).Camshape);
            Assert.Null(Reload(new UndoRedoLeadPoint { LeadPointIndex = 3 }).LeadPoint);
        }

        [Fact]
        public void MarkingStepsKeepOnlyTheValuesOfTheirOption()
        {
            ProtoBufInitializer.Init();
            LineTool line = LineTool.GetLine(new LineParameter(new UnitPoint(0, 0), new UnitPoint(10, 0)));
            Dictionary<string, List<IDrawObject>> lines = new() { ["cam"] = [line] };

            UndoRedoAddMarkingOption added = Reload(new UndoRedoAddMarkingOption(default, lines));
            _ = Assert.Single(Assert.Single(added.DrawObjectsWithParentShapes!).Value);
            Assert.Null(added.CamShapeAndMakedShapes);
            Assert.Null(added.CamShapeAndMarkedShapesMapping);

            UndoRedoRemoveMarkingOption removed = Reload(new UndoRedoRemoveMarkingOption(default, lines));
            _ = Assert.Single(Assert.Single(removed.DrawObjectsWithParentShapes!).Value);
            Assert.Null(removed.CamShapeAndMakedShapes);
            Assert.Null(removed.CamShapeAndMarkedShapesMapping);
        }

        private static T Reload<T>(T value)
        {
            using MemoryStream stream = new();
            Serializer.Serialize(stream, value);
            stream.Position = 0;
            return Serializer.Deserialize<T>(stream);
        }
    }
}
