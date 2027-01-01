using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.CAM.Toolpaths;
using SteelsFab.CadCam.Shared.Canvases;
using SteelsFab.CadCam.Shared.Commands;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.Data;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace SteelsFab.CadCam.Shared.UndoRedo
{
    /// <summary>Puts marks on a drawing or a nested part and takes them off again. Adding and removing marks undo each other.</summary>
    internal static class MarkingStep
    {
        public static bool Apply(ICanvas canvas, MarkingOptions option, Dictionary<string, List<IDrawObject>>? shapes, Dictionary<string, List<MappedData>>? marks)
        {
            return Run(canvas, option, shapes, marks, AddToDrawing, AddToPart);
        }

        public static bool Revert(ICanvas canvas, MarkingOptions option, Dictionary<string, List<IDrawObject>>? shapes, Dictionary<string, List<MappedData>>? marks)
        {
            return Run(canvas, option, shapes, marks, RemoveFromDrawing, RemoveFromPart);
        }

        private static bool Run(ICanvas canvas, MarkingOptions option, Dictionary<string, List<IDrawObject>>? shapes, Dictionary<string, List<MappedData>>? marks,
            Action<ICanvas, MarkingOptions, List<IDrawObject>> changeDrawing, Action<CAMShapeParameter, MarkingOptions, MappedData> changePart)
        {
            ArgumentNullException.ThrowIfNull(canvas);
            try
            {
                if (((CommonCanvas)canvas).CurrentApplicationMode is not CommonEnums.EApplicationMode.CAM and not CommonEnums.EApplicationMode.PipeCam)
                {
                    foreach (List<IDrawObject>? group in (shapes ?? throw new UnreachableException("The marking step has no shapes.")).Values)
                    {
                        if (group != null)
                        {
                            changeDrawing(canvas, option, group);
                        }
                    }
                    return true;
                }

                foreach ((string partId, List<MappedData>? partMarks) in marks ?? throw new UnreachableException("The marking step has no marks."))
                {
                    CAMShapeTool? part = ((CamCanvas)canvas).GetCamShapes().FirstOrDefault(shape => shape.UniqueID.Equals(partId, StringComparison.Ordinal));
                    if (part == null || partMarks == null)
                    {
                        continue;
                    }
                    partMarks.ForEach(mark => changePart(part.CAMShapeParam, option, mark));
                    part.SetDirtyFlagOn();
                }
            }
            catch (Exception exception) when (ErrorPolicy.IsRecoverable(exception))
            {
                ExceptionHelper.LogError(exception);
                return false;
            }
            return true;
        }

        private static void AddToDrawing(ICanvas canvas, MarkingOptions option, List<IDrawObject> shapes)
        {
            if (option == MarkingOptions.MarkCirclePoint)
            {
                shapes.ForEach(shape => shape.SetOperationMode(CommonEnums.EOperationMode.Marking));
                return;
            }
            canvas.DataModel.AddObjects(shapes);
        }

        private static void RemoveFromDrawing(ICanvas canvas, MarkingOptions option, List<IDrawObject> shapes)
        {
            if (option == MarkingOptions.MarkCirclePoint)
            {
                shapes.ForEach(shape => shape.SetOperationMode(CommonEnums.EOperationMode.Cutting));
                return;
            }
            foreach (IDrawObject shape in shapes)
            {
                int index = canvas.DataModel.ActiveDrawingObjects.FindIndex(drawn => drawn.Id.Equals(shape.Id, StringComparison.Ordinal));
                if (index >= 0)
                {
                    canvas.DataModel.RemoveAtSilently(index);
                }
            }
        }

        private static void AddToPart(CAMShapeParameter part, MarkingOptions option, MappedData mark)
        {
            if (option == MarkingOptions.MarkCirclePoint)
            {
                MoveContour(part.ClosedShapeInnerObjects, part.MarkingShapes, mark, CommonEnums.EOperationMode.Marking);
                return;
            }

            List<CloseShapeTool> added = MarkShapes(option, mark);
            MarkLayer(part, option).AddRange(added);
            CloseShapeTool? contour = part.ClosedShapeInnerObjects.Find(shape => shape.Id.Equals(mark.ParentCloseShapeId, StringComparison.Ordinal));
            if (contour != null)
            {
                contour.CloseShapeParam.RequireMarkingMappingShapes().AddRange(added);
                _ = CutEdgeNotCutEdgeHelper.MarkAllNotCutEdge(contour);
            }
        }

        private static void RemoveFromPart(CAMShapeParameter part, MarkingOptions option, MappedData mark)
        {
            if (option == MarkingOptions.MarkCirclePoint)
            {
                MoveContour(part.MarkingShapes, part.ClosedShapeInnerObjects, mark, CommonEnums.EOperationMode.Cutting);
                return;
            }

            // A step opened from a file holds its own copies, so the marks are told apart by their id.
            HashSet<string> removed = [.. MarkShapes(option, mark).Select(shape => shape.Id)];
            _ = MarkLayer(part, option).RemoveAll(shape => removed.Contains(shape.Id));
            foreach (CloseShapeTool contour in part.ClosedShapeInnerObjects.ToList())
            {
                if (contour.CloseShapeParam.MarkingMappingShapes?.RemoveAll(shape => removed.Contains(shape.Id)) > 0)
                {
                    CutEdgeNotCutEdgeHelper.RemoveCutEdgeNotCutEdge(CutEdgeNotCutEdgeHelper.RemoveCutEdgeNotCutEdgeMode.NotCutEdge, contour);
                }
            }
        }

        private static List<CloseShapeTool> MarkShapes(MarkingOptions option, MappedData mark)
        {
            return option == MarkingOptions.MarkCenterCross ? mark.CrossMarkedCloseShape : [mark.MarkedCloseShape];
        }

        private static List<CloseShapeTool> MarkLayer(CAMShapeParameter part, MarkingOptions option)
        {
            return option == MarkingOptions.PierceDrillingPoint ? part.OpenShapes : part.MarkingShapes;
        }

        /// <summary>A marked circle is the contour itself, which changes between being cut and being marked.</summary>
        private static void MoveContour(List<CloseShapeTool> from, List<CloseShapeTool> to, MappedData mark, CommonEnums.EOperationMode mode)
        {
            CloseShapeTool? contour = from.Find(shape => shape.Id.Equals(mark.ParentCloseShapeId, StringComparison.Ordinal));
            if (contour == null)
            {
                return;
            }

            bool isMarked = mode == CommonEnums.EOperationMode.Marking;
            contour.SetOperationMode(mode);
            contour.IsMarkingCommandApplied = isMarked;
            foreach (IDrawObject shape in contour.CloseShapeParam.DrawingObjects)
            {
                shape.SetOperationMode(mode);
                shape.IsMarkingCommandApplied = isMarked;
            }
            _ = from.Remove(contour);
            to.Add(contour);
        }
    }
}
