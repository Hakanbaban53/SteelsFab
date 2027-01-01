using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.UndoRedo;
using System;
using System.Collections.Generic;
using SteelsFab.CadCam.Shared.Commands;
using Xunit;

namespace SteelsFab.Tests
{
    /// <summary>Validates arguments for undo/redo operations.</summary>
    public sealed class UndoRedoArgumentValidationTests
    {
        /// <summary>Rejects a missing canvas before running dimension rotation undo or redo.</summary>
        [Fact]
        public void RotateDimensionUndoAndRedoRejectNullCanvas()
        {
            UndoRedoRotateDimensionSingle command = new("shape-id", 90, default);

            _ = Assert.Throws<ArgumentNullException>(() => command.DoUndo(null!));
            _ = Assert.Throws<ArgumentNullException>(() => command.DoRedo(null!));
        }

        /// <summary>Rejects a missing canvas before running CAD rotation undo or redo.</summary>
        [Fact]
        public void RotateCadUndoAndRedoRejectNullCanvas()
        {
            UndoRedoRotateCAD command = new(90, default, []);

            _ = Assert.Throws<ArgumentNullException>(() => command.DoUndo(null!));
            _ = Assert.Throws<ArgumentNullException>(() => command.DoRedo(null!));
        }

        /// <summary>Rejects a missing canvas before running dimension movement undo or redo.</summary>
        [Fact]
        public void MoveDimensionUndoAndRedoRejectNullCanvas()
        {
            UndoRedoMoveDimensionSingle command = new(default, "shape-id");

            _ = Assert.Throws<ArgumentNullException>(() => command.DoUndo(null!));
            _ = Assert.Throws<ArgumentNullException>(() => command.DoRedo(null!));
        }

        /// <summary>A mark or remnant that is no longer at its index is reported as not undone instead of throwing.</summary>
        [Fact]
        public void RemovingAMissingTextMarkOrRemnantFailsWithoutThrowing()
        {
            CamCanvas canvas = new() { RemanantMarkingTexts = [null!], RemnantShapes = [null!] };

            Assert.False(new UndoRedoTextMarkAdd(null!, 1).DoUndo(canvas));
            Assert.False(new UndoRedoTextMarkRemove(null!, 1).DoRedo(canvas));
            Assert.False(new UndoRedoRemnantAdd(null!, 1).DoUndo(canvas));
            Assert.False(new UndoRedoRemnantRemove(null!, 1).DoRedo(canvas));
        }

        /// <summary>Rejects a missing action without disabling undo capture.</summary>
        [Fact]
        public void ExecuteUnnotifiableRejectsNullActionWithoutChangingCaptureState()
        {
            UndoRedoBuffer buffer = new();

            _ = Assert.Throws<ArgumentNullException>(() => buffer.ExecuteUnnotifiable(null!));

            Assert.True(buffer.CanCapture);
        }

        /// <summary>Rejects a missing drawing layer in either add-command constructor.</summary>
        [Fact]
        public void UndoRedoAddRejectsNullLayerForBothConstructors()
        {
            ArgumentNullException singleObjectException = Assert.Throws<ArgumentNullException>(() =>
                new UndoRedoAdd(null!, (IDrawObject)null!));
            ArgumentNullException objectListException = Assert.Throws<ArgumentNullException>(() =>
                new UndoRedoAdd(null!, (IReadOnlyList<IDrawObject>)null!));

            Assert.Equal("canvasLayer", singleObjectException.ParamName);
            Assert.Equal("canvasLayer", objectListException.ParamName);
        }

        /// <summary>Rejects a missing canvas in marking-option undo and redo commands.</summary>
        [Fact]
        public void MarkingOptionUndoAndRedoRejectNullCanvas()
        {
            UndoRedoAddMarkingOption addCommand = new(default, new Dictionary<string, List<IDrawObject>>());
            UndoRedoRemoveMarkingOption removeCommand = new(default, new Dictionary<string, List<IDrawObject>>());

            _ = Assert.Throws<ArgumentNullException>(() => addCommand.DoUndo(null!));
            _ = Assert.Throws<ArgumentNullException>(() => addCommand.DoRedo(null!));
            _ = Assert.Throws<ArgumentNullException>(() => removeCommand.DoUndo(null!));
            _ = Assert.Throws<ArgumentNullException>(() => removeCommand.DoRedo(null!));
        }

        /// <summary>Rejects missing dimension tools and canvases for composite movement undo/redo.</summary>
        [Fact]
        public void CompositeDimensionMoveRejectsMissingToolOrCanvas()
        {
            _ = Assert.Throws<ArgumentNullException>(() =>
                new UndoRedoMoveCompositeDimension(default, (CompositeDimensionTool)null!));

            UndoRedoMoveCompositeDimension command = new(default, []);
            _ = Assert.Throws<ArgumentNullException>(() => command.DoUndo(null!));
            _ = Assert.Throws<ArgumentNullException>(() => command.DoRedo(null!));
        }

        /// <summary>Rejects missing dimension tools and canvases for composite rotation undo/redo.</summary>
        [Fact]
        public void CompositeDimensionRotateRejectsMissingToolOrCanvas()
        {
            _ = Assert.Throws<ArgumentNullException>(() =>
                new UndoRedoRotateCompositeDimension(90, default, (CompositeDimensionTool)null!));

            UndoRedoRotateCompositeDimension command = new(90, default, []);
            _ = Assert.Throws<ArgumentNullException>(() => command.DoUndo(null!));
            _ = Assert.Throws<ArgumentNullException>(() => command.DoRedo(null!));
        }

        [Fact]
        public void MarkingHelpersRejectMissingCanvasOnActivePaths()
        {
            Dictionary<string, List<MappedData>> emptyMapping = [];
            _ = Assert.Throws<ArgumentNullException>(() =>
                MarkingCommandOptionHelper.PerformRevertCam(null!, default, emptyMapping));

            Tuple<string, List<IDrawObject>>[] noHoles = [];
            MarkingCommandOptionHelper.FindAndPeformRevertMarkingForCam(null!, false, noHoles);
            _ = Assert.Throws<ArgumentNullException>(() =>
                MarkingCommandOptionHelper.FilterLeadGeneratedShapes(null!, noHoles, out _));
            _ = Assert.Throws<ArgumentNullException>(() =>
                MarkingCommandOptionHelper.FilterLeadGeneratedShapesForRevert(null!, noHoles, out _));
            _ = Assert.Throws<ArgumentNullException>(() =>
                MarkingCommandOptionHelper.PerformRevertOperation(null!, default, [], 0, false, out _));
        }
    }
}
