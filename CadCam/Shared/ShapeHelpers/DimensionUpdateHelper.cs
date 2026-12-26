using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Canvases;
using SteelsFab.CadCam.Shared.Core;
using System.Diagnostics;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SteelsFab.CadCam.Shared.ShapeHelpers
{
    internal static class DimensionUpdateHelper
    {
        private class FlippedDimensionState
        {
            public required string OriginalId { get; set; }

            public required string CloneId { get; set; }
        }

        private static readonly List<FlippedDimensionState> flippedDimensionStates = [];

        public static double AxisForFlip { get; internal set; } = -1.0;
        private static UnitPoint unitPoint;
        private static UnitPoint point;
        private static UnitPoint cachedPoint;

        public static UnitPoint OffsetPoint
        {
            get => unitPoint;
            set => unitPoint = value;
        }

        public static UnitPoint ReferencePoint
        {
            get => point;
            set => point = value;
        }

        public static double RotationAngle { get; set; }

        public static UnitPoint OriginPoint
        {
            get => cachedPoint;
            set => cachedPoint = value;
        }

        public static double XScaleFactor { get; set; }

        public static CommonEnums.EFlipType FlipType { get; set; }

        [Obsolete("Not in use now", true)]
        public static void MapOriginalCloneObject(CommonCanvas wpfcommonCanvas0, List<IDrawObject> drawObjects, IDrawObject firstDrawObject, IDrawObject secondDrawObject)
        {
            ArgumentNullException.ThrowIfNull(drawObjects);
            if (drawObjects.Count == 0)
            {
                return;
            }
            FlippedDimensionState? @class = flippedDimensionStates.FirstOrDefault(flippedDimensionState2 => flippedDimensionState2.OriginalId == firstDrawObject.Id);
            if (@class != null)
            {
                ArgumentNullException.ThrowIfNull(secondDrawObject);
                @class.CloneId = secondDrawObject.Id;
                return;
            }
            ArgumentNullException.ThrowIfNull(wpfcommonCanvas0);
            List<DimensionTool> list = [.. wpfcommonCanvas0.DataModel.InactiveLayer.Objects.Where(drawObject => drawObject.ObjectType == CommonEnums.EShape.Dimension).Cast<DimensionTool>()];
            if (list == null || list.Count == 0)
            {
                return;
            }
            foreach (DimensionTool dimension in list)
            {
                if (!dimension.DimensionParam.AssociatedIDrawObjects.Exists(existing => existing == firstDrawObject.Id))
                {
                    continue;
                }
                if (dimension.DimensionParam.AssociatedIDrawObjects.Count > 1)
                {
                    ArgumentNullException.ThrowIfNull(firstDrawObject);
                    if (dimension.DimensionParam.AssociatedIDrawObjects.First() == firstDrawObject.Id)
                    {
                        if (drawObjects.Exists(drawObject => drawObject.Id == dimension.DimensionParam.AssociatedIDrawObjects.Last()))
                        {
                            FlippedDimensionState class2 = new()
                            {
                                OriginalId = dimension.DimensionParam.AssociatedIDrawObjects.Last(),
                                CloneId = string.Empty
                            };
                            FlippedDimensionState item = class2;
                            flippedDimensionStates.Add(item);
                        }
                    }
                    else if (drawObjects.Exists(drawObject => drawObject.Id == dimension.DimensionParam.AssociatedIDrawObjects.First()))
                    {
                        FlippedDimensionState class3 = new()
                        {
                            OriginalId = dimension.DimensionParam.AssociatedIDrawObjects.First(),
                            CloneId = string.Empty
                        };
                        FlippedDimensionState flippedDimensionState = class3;
                        flippedDimensionStates.Add(flippedDimensionState);
                    }
                }
                else
                {
                    ArgumentNullException.ThrowIfNull(firstDrawObject);
                    ArgumentNullException.ThrowIfNull(secondDrawObject);
                    FlippedDimensionState class4 = new()
                    {
                        OriginalId = firstDrawObject.Id,
                        CloneId = secondDrawObject.Id
                    };
                    FlippedDimensionState otherFlippedDimensionState = class4;
                    flippedDimensionStates.Add(otherFlippedDimensionState);
                }
            }
        }

        public static void MapOriginalCloneObject(IReadOnlyList<IDrawObject> firstDrawObjects, IReadOnlyList<IDrawObject> secondDrawObjects)
        {
            ArgumentNullException.ThrowIfNull(firstDrawObjects);
            for (int i = 0; i < firstDrawObjects.Count; i++)
            {
                ArgumentNullException.ThrowIfNull(secondDrawObjects);
                FlippedDimensionState @class = new()
                {
                    OriginalId = firstDrawObjects[i].Id,
                    CloneId = secondDrawObjects[i].Id
                };
                FlippedDimensionState item = @class;
                flippedDimensionStates.Add(item);
            }
        }

        public static void UpdateCloneObjectsInMapping(IReadOnlyList<IDrawObject> drawObjects)
        {
            for (int i = 0; i < flippedDimensionStates.Count; i++)
            {
                ArgumentNullException.ThrowIfNull(drawObjects);
                flippedDimensionStates[i].CloneId = drawObjects[i].Id;
            }
        }

        public static void UpdateAssociatedDrawingObjectIds(DataModel dataModel0, IReadOnlyList<IDrawObject> drawObjects)
        {
            if (drawObjects == null || drawObjects.Count == 0 || flippedDimensionStates.Count == 0)
            {
                return;
            }
            ArgumentNullException.ThrowIfNull(dataModel0);
            List<DimensionTool> list = [.. dataModel0.InactiveLayer.Objects.Where(drawObject => drawObject.ObjectType == CommonEnums.EShape.Dimension).Cast<DimensionTool>()];
            if (list == null || list.Count == 0)
            {
                return;
            }
            for (int num = 0; num < flippedDimensionStates.Count; num++)
            {
                string cloneId = flippedDimensionStates[num].CloneId;
                string id = drawObjects[num].Id;
                List<DimensionTool> dimensions = [.. list.Where(dimension => dimension.DimensionParam.AssociatedIDrawObjects.Any(text => text == cloneId))];
                if (dimensions == null || dimensions.Count <= 0)
                {
                    continue;
                }
                for (int index = 0; index < dimensions.Count; index++)
                {
                    DimensionTool dimensionTool = dimensions[index];
                    if (dimensionTool != null && dimensionTool.DimensionParam.AssociatedIDrawObjects.Exists(text => text == cloneId))
                    {
                        _ = dimensionTool.DimensionParam.AssociatedIDrawObjects.Remove(cloneId);
                        dimensionTool.DimensionParam.AssociatedIDrawObjects.Add(id);
                    }
                }
            }
        }

        public static void ClearOriginalCloneObjectMapping()
        {
            flippedDimensionStates.Clear();
        }

        public static IReadOnlyList<IDrawObject> GetIDrawObjectsFromCamShape(IReadOnlyList<IDrawObject> drawObjects)
        {
            List<IDrawObject> list = [];
            foreach (IDrawObject item in drawObjects.ToList())
            {
                if (item is not CAMShapeTool)
                {
                    continue;
                }
                CAMShapeTool? cAMShapeTool = item as CAMShapeTool;
                foreach (IDrawObject drawingObject in (cAMShapeTool ?? throw new UnreachableException("cAMShapeTool has no value.")).CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects)
                {
                    list.Add(drawingObject);
                }
                foreach (CloseShapeTool closedShapeInnerObject in cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects)
                {
                    foreach (IDrawObject drawingObject2 in closedShapeInnerObject.CloseShapeParam.DrawingObjects)
                    {
                        list.Add(drawingObject2);
                    }
                }
            }
            return list;
        }

        public static bool IsAnyDimensionExistOnCanvas(CommonCanvas wpfcommonCanvas0)
        {
            ArgumentNullException.ThrowIfNull(wpfcommonCanvas0);
            return wpfcommonCanvas0.DataModel.InactiveLayer.Objects.Any();
        }

        public static bool IsAnyDimensionExistOnCanvas(ICanvasLayer icanvasLayer0)
        {
            ArgumentNullException.ThrowIfNull(icanvasLayer0);
            return icanvasLayer0.Objects.Any(drawObject => drawObject.ObjectType == CommonEnums.EShape.Dimension);
        }

    }
}
