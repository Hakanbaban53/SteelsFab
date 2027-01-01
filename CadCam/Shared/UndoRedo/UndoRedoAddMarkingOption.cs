using SteelsFab.CadCam.Shared.Core;
using System.Diagnostics;
using System.Collections.Generic;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.Shared.UndoRedo
{
    internal class UndoRedoAddMarkingOption : IUndoRedoBase
    {

        public MarkingOptions MarkingOptionType { get; set; }

        public Dictionary<string, List<CloseShapeTool>>? CamShapeAndMakedShapes { get; set; }

        public Dictionary<string, List<IDrawObject>>? DrawObjectsWithParentShapes { get; set; }

        public Dictionary<string, List<MappedData>>? CamShapeAndMarkedShapesMapping { get; set; }

        public UndoRedoAddMarkingOption(MarkingOptions markingOptions, Dictionary<string, List<CloseShapeTool>> camShapeAndMakedShapes)
        {
            MarkingOptionType = markingOptions;
            CamShapeAndMakedShapes = camShapeAndMakedShapes;
        }

        public UndoRedoAddMarkingOption(MarkingOptions markingOptions, Dictionary<string, List<IDrawObject>> drawObjectsWithParentShapes)
        {
            MarkingOptionType = markingOptions;
            DrawObjectsWithParentShapes = drawObjectsWithParentShapes;
        }

        public UndoRedoAddMarkingOption(MarkingOptions markingOptions, Dictionary<string, List<MappedData>> camShapeAndMarkedShapesMapping)
        {
            MarkingOptionType = markingOptions;
            CamShapeAndMarkedShapesMapping = camShapeAndMarkedShapesMapping;
        }

        internal Dictionary<string, List<IDrawObject>> RequireDrawObjectsWithParentShapes()
        {
            return DrawObjectsWithParentShapes ?? throw new UnreachableException("DrawObjectsWithParentShapes has no value.");
        }

        public bool DoUndo(ICanvas canvas)
        {
            return MarkingStep.Revert(canvas, MarkingOptionType, DrawObjectsWithParentShapes, CamShapeAndMarkedShapesMapping);
        }

        public bool DoRedo(ICanvas canvas)
        {
            return MarkingStep.Apply(canvas, MarkingOptionType, DrawObjectsWithParentShapes, CamShapeAndMarkedShapesMapping);
        }
    }
}
