using SteelsFab.CadCam.Shared.Canvases;
using SteelsFab.CadCam.Shared.Core;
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

        public static CommonEnums.EFlipType FlipType { get; set; }

        [Obsolete("Not in use now", true)]
        public static void MapOriginalCloneObject(CommonCanvas commonCanvas, List<IDrawObject> drawObjects, IDrawObject firstDrawObject, IDrawObject secondDrawObject)
        {
            ArgumentNullException.ThrowIfNull(drawObjects);
            if (drawObjects.Count == 0)
            {
                return;
            }
            FlippedDimensionState? @class = flippedDimensionStates.FirstOrDefault(secondFlippedDimensionState => secondFlippedDimensionState.OriginalId == firstDrawObject.Id);
            if (@class != null)
            {
                ArgumentNullException.ThrowIfNull(secondDrawObject);
                @class.CloneId = secondDrawObject.Id;
                return;
            }
            ArgumentNullException.ThrowIfNull(commonCanvas);
            List<DimensionTool> list = [.. commonCanvas.DataModel.InactiveLayer.Objects.Where(drawObject => drawObject.ObjectType == CommonEnums.EShape.Dimension).Cast<DimensionTool>()];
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

        public static void ClearOriginalCloneObjectMapping()
        {
            flippedDimensionStates.Clear();
        }

        public static bool IsAnyDimensionExistOnCanvas(CommonCanvas commonCanvas)
        {
            ArgumentNullException.ThrowIfNull(commonCanvas);
            return commonCanvas.DataModel.InactiveLayer.Objects.Any();
        }

        public static bool IsAnyDimensionExistOnCanvas(ICanvasLayer canvasLayer)
        {
            ArgumentNullException.ThrowIfNull(canvasLayer);
            return canvasLayer.Objects.Any(drawObject => drawObject.ObjectType == CommonEnums.EShape.Dimension);
        }
    }
}
