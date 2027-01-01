using SteelsFab.CadCam.Shared.Core;
using System.Collections.Generic;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.Shared.UndoRedo
{
    internal class UndoRedoRemoveMarkingOption : IUndoRedoBase
    {

        public Dictionary<string, List<MappedData>>? CamShapeAndMarkedShapesMapping;

        public MarkingOptions MarkingOptionType { get; set; }

        public Dictionary<string, List<CloseShapeTool>>? CamShapeAndMakedShapes { get; set; }

        public Dictionary<string, List<IDrawObject>>? DrawObjectsWithParentShapes { get; set; }

        public UndoRedoRemoveMarkingOption(MarkingOptions markingOptions, Dictionary<string, List<CloseShapeTool>> camShapeAndMakedShapes)
        {
            MarkingOptionType = markingOptions;
            CamShapeAndMakedShapes = camShapeAndMakedShapes;
        }

        public UndoRedoRemoveMarkingOption(MarkingOptions markingOptions, Dictionary<string, List<IDrawObject>> drawObjectsWithParentShapes)
        {
            MarkingOptionType = markingOptions;
            DrawObjectsWithParentShapes = drawObjectsWithParentShapes;
        }

        public UndoRedoRemoveMarkingOption(MarkingOptions markingOptions, Dictionary<string, List<MappedData>> camShapeAndMarkedShapesMapping)
        {
            MarkingOptionType = markingOptions;
            CamShapeAndMarkedShapesMapping = camShapeAndMarkedShapesMapping;
        }

        public bool DoUndo(ICanvas canvas)
        {
            return MarkingStep.Apply(canvas, MarkingOptionType, DrawObjectsWithParentShapes, CamShapeAndMarkedShapesMapping);
        }

        public bool DoRedo(ICanvas canvas)
        {
            return MarkingStep.Revert(canvas, MarkingOptionType, DrawObjectsWithParentShapes, CamShapeAndMarkedShapesMapping);
        }
    }
}
