using SteelsCAM.CadCam.Shared.Core;
using SteelsCAM.CadCam.Shared.UndoRedo;
using System;
using System.Collections.Generic;
using SteelsCAM.CadCam.Shared.Commands;
using Xunit;

namespace SteelsCAM.Tests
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
            UndoRedoRotateCAD command = new(90, default, new List<IDrawObject>());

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

            Assert.Equal("icanvasLayer0", singleObjectException.ParamName);
            Assert.Equal("icanvasLayer0", objectListException.ParamName);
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

            UndoRedoMoveCompositeDimension command = new(default, Array.Empty<CompositeDimensionTool>());
            _ = Assert.Throws<ArgumentNullException>(() => command.DoUndo(null!));
            _ = Assert.Throws<ArgumentNullException>(() => command.DoRedo(null!));
        }

        /// <summary>Rejects missing dimension tools and canvases for composite rotation undo/redo.</summary>
        [Fact]
        public void CompositeDimensionRotateRejectsMissingToolOrCanvas()
        {
            _ = Assert.Throws<ArgumentNullException>(() =>
                new UndoRedoRotateCompositeDimension(90, default, (CompositeDimensionTool)null!));

            UndoRedoRotateCompositeDimension command = new(90, default, Array.Empty<CompositeDimensionTool>());
            _ = Assert.Throws<ArgumentNullException>(() => command.DoUndo(null!));
            _ = Assert.Throws<ArgumentNullException>(() => command.DoRedo(null!));
        }

        /// <summary>Validates revert inputs before the catch and preserves the disabled no-op path.</summary>
        [Fact]
        public void PerformRevertCadRejectsNullInputsOnlyWhenEnabled()
        {
            MarkingCommandOptionHelper.PerformRevertCad(null!, null!, null!, false);

            ArgumentNullException exception = Assert.Throws<ArgumentNullException>(() =>
                MarkingCommandOptionHelper.PerformRevertCad(null!, null!, null!, true));

            Assert.Equal("icanvas0", exception.ParamName);
        }

        /// <summary>Validates marking-helper canvases while preserving disabled and empty no-op paths.</summary>
        [Fact]
        public void MarkingHelpersRejectMissingCanvasOnActivePaths()
        {
            Dictionary<string, List<MappedData>> emptyMapping = [];
            MarkingCommandOptionHelper.PerformRevertCam(null!, default, emptyMapping, true);
            _ = Assert.Throws<ArgumentNullException>(() =>
                MarkingCommandOptionHelper.PerformRevertCam(null!, default, emptyMapping, false));

            Tuple<string, List<IDrawObject>>[] noHoles = [];
            MarkingCommandOptionHelper.FindAndPeformRevertMarkingForCam(null!, false, noHoles);
            _ = Assert.Throws<ArgumentNullException>(() =>
                MarkingCommandOptionHelper.FilterLeadGeneratedShapes(null!, noHoles, out _));
            _ = Assert.Throws<ArgumentNullException>(() =>
                MarkingCommandOptionHelper.FilterLeadGeneratedShapesForRevert(null!, noHoles, out _));
            _ = Assert.Throws<ArgumentNullException>(() =>
                MarkingCommandOptionHelper.PerformRevertOperation(null!, default, Array.Empty<IDrawObject>(), 0, false, false, out _));
            _ = Assert.Throws<ArgumentNullException>(() =>
                MarkingCommandOptionHelper.PerformRevertOperation(null!, default, Array.Empty<IDrawObject>(), 0, true, false, out _));
        }
    }
}
