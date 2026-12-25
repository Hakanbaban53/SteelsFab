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
            public required string String_0 { get; set; }

            public required string String_1 { get; set; }
        }

        private static readonly List<FlippedDimensionState> list_0 = [];

        public static double AxisForFlip { get; internal set; } = -1.0;
        private static UnitPoint unitPoint_0;
        private static UnitPoint unitPoint_1;
        private static UnitPoint unitPoint_2;

        public static UnitPoint OffsetPoint
        {
            get => unitPoint_0;
            set => unitPoint_0 = value;
        }

        public static UnitPoint ReferencePoint
        {
            get => unitPoint_1;
            set => unitPoint_1 = value;
        }

        public static double RotationAngle { get; set; }

        public static UnitPoint OriginPoint
        {
            get => unitPoint_2;
            set => unitPoint_2 = value;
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
            FlippedDimensionState? @class = list_0.FirstOrDefault(class1254_0 => class1254_0.String_0 == firstDrawObject.Id);
            if (@class != null)
            {
                ArgumentNullException.ThrowIfNull(secondDrawObject);
                @class.String_1 = secondDrawObject.Id;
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
                if (!dimension.DimensionParam.AssociatedIDrawObjects.Exists(string_0 => string_0 == firstDrawObject.Id))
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
                                String_0 = dimension.DimensionParam.AssociatedIDrawObjects.Last(),
                                String_1 = string.Empty
                            };
                            FlippedDimensionState item = class2;
                            list_0.Add(item);
                        }
                    }
                    else if (drawObjects.Exists(drawObject => drawObject.Id == dimension.DimensionParam.AssociatedIDrawObjects.First()))
                    {
                        FlippedDimensionState class3 = new()
                        {
                            String_0 = dimension.DimensionParam.AssociatedIDrawObjects.First(),
                            String_1 = string.Empty
                        };
                        FlippedDimensionState item2 = class3;
                        list_0.Add(item2);
                    }
                }
                else
                {
                    ArgumentNullException.ThrowIfNull(firstDrawObject);
                    ArgumentNullException.ThrowIfNull(secondDrawObject);
                    FlippedDimensionState class4 = new()
                    {
                        String_0 = firstDrawObject.Id,
                        String_1 = secondDrawObject.Id
                    };
                    FlippedDimensionState item3 = class4;
                    list_0.Add(item3);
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
                    String_0 = firstDrawObjects[i].Id,
                    String_1 = secondDrawObjects[i].Id
                };
                FlippedDimensionState item = @class;
                list_0.Add(item);
            }
        }

        public static void UpdateCloneObjectsInMapping(IReadOnlyList<IDrawObject> drawObjects)
        {
            for (int i = 0; i < list_0.Count; i++)
            {
                ArgumentNullException.ThrowIfNull(drawObjects);
                list_0[i].String_1 = drawObjects[i].Id;
            }
        }

        public static void UpdateAssociatedDrawingObjectIds(DataModel dataModel0, IReadOnlyList<IDrawObject> drawObjects)
        {
            if (drawObjects == null || drawObjects.Count == 0 || list_0.Count == 0)
            {
                return;
            }
            ArgumentNullException.ThrowIfNull(dataModel0);
            List<DimensionTool> list = [.. dataModel0.InactiveLayer.Objects.Where(drawObject => drawObject.ObjectType == CommonEnums.EShape.Dimension).Cast<DimensionTool>()];
            if (list == null || list.Count == 0)
            {
                return;
            }
            for (int num = 0; num < list_0.Count; num++)
            {
                string string_0 = list_0[num].String_1;
                string id = drawObjects[num].Id;
                List<DimensionTool> dimensions = [.. list.Where(dimension => dimension.DimensionParam.AssociatedIDrawObjects.Any(text => text == string_0))];
                if (dimensions == null || dimensions.Count <= 0)
                {
                    continue;
                }
                for (int index = 0; index < dimensions.Count; index++)
                {
                    DimensionTool dimensionTool = dimensions[index];
                    if (dimensionTool != null && dimensionTool.DimensionParam.AssociatedIDrawObjects.Exists(text => text == string_0))
                    {
                        _ = dimensionTool.DimensionParam.AssociatedIDrawObjects.Remove(string_0);
                        dimensionTool.DimensionParam.AssociatedIDrawObjects.Add(id);
                    }
                }
            }
        }

        public static void ClearOriginalCloneObjectMapping()
        {
            list_0.Clear();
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
