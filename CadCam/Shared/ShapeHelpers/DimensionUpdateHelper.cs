using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.Canvases;

namespace SteelsCAM.CadCam.ShapeHelpers
{
    public static class DimensionUpdateHelper
    {
        private class Class1254
        {
            [field: CompilerGenerated]
            public required string String_0
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            public required string String_1
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }
        }

        private static readonly List<Class1254> list_0 = [];

        public static double AxisForFlip { get; internal set; } = -1.0;
        [CompilerGenerated]
        private static UnitPoint unitPoint_0;
        [CompilerGenerated]
        private static UnitPoint unitPoint_1;
        [CompilerGenerated]
        private static UnitPoint unitPoint_2;

        public static UnitPoint OffsetPoint
        {
            [CompilerGenerated]
            get => unitPoint_0; [CompilerGenerated]
            set => unitPoint_0 = value;
        }

        public static UnitPoint ReferencePoint
        {
            [CompilerGenerated]
            get => unitPoint_1; [CompilerGenerated]
            set => unitPoint_1 = value;
        }

        [field: CompilerGenerated]
        public static double RotationAngle
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public static UnitPoint OriginPoint
        {
            [CompilerGenerated]
            get => unitPoint_2; [CompilerGenerated]
            set => unitPoint_2 = value;
        }

        [field: CompilerGenerated]
        public static double XScaleFactor
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public static CommonEnums.eFlipType FlipType
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public static void UpdateDimensions(CommonCanvas wpfcommonCanvas0, IReadOnlyList<IDrawObject> list1, CommonEnums.eCommandType eCommandType0, bool bool3 = true)
        {
        }

        [Obsolete("Not in use now", true)]
        public static void MapOriginalCloneObject(CommonCanvas wpfcommonCanvas0, List<IDrawObject> list1, IDrawObject idrawObject0, IDrawObject idrawObject1)
        {
            ArgumentNullException.ThrowIfNull(list1);
            if (list1.Count == 0)
            {
                return;
            }
            Class1254? @class = list_0.FirstOrDefault(class1254_0 => class1254_0.String_0 == idrawObject0.Id);
            if (@class != null)
            {
                ArgumentNullException.ThrowIfNull(idrawObject1);
                @class.String_1 = idrawObject1.Id;
                return;
            }
            ArgumentNullException.ThrowIfNull(wpfcommonCanvas0);
            List<DimensionTool> list = [.. wpfcommonCanvas0.DataModel.InactiveLayer.Objects.Where(drawObject => drawObject.ObjectType == CommonEnums.eShape.Dimension).Cast<DimensionTool>()];
            if (list == null || list.Count == 0)
            {
                return;
            }
            foreach (DimensionTool dimensionTool_0 in list)
            {
                if (!dimensionTool_0.DimensionParam.AssociatedIDrawObjects.Exists(string_0 => string_0 == idrawObject0.Id))
                {
                    continue;
                }
                if (dimensionTool_0.DimensionParam.AssociatedIDrawObjects.Count > 1)
                {
                    ArgumentNullException.ThrowIfNull(idrawObject0);
                    if (dimensionTool_0.DimensionParam.AssociatedIDrawObjects.First() == idrawObject0.Id)
                    {
                        if (list1.Exists(drawObject => drawObject.Id == dimensionTool_0.DimensionParam.AssociatedIDrawObjects.Last()))
                        {
                            Class1254 class2 = new()
                            {
                                String_0 = dimensionTool_0.DimensionParam.AssociatedIDrawObjects.Last(),
                                String_1 = string.Empty
                            };
                            Class1254 item = class2;
                            list_0.Add(item);
                        }
                    }
                    else if (list1.Exists(drawObject => drawObject.Id == dimensionTool_0.DimensionParam.AssociatedIDrawObjects.First()))
                    {
                        Class1254 class3 = new()
                        {
                            String_0 = dimensionTool_0.DimensionParam.AssociatedIDrawObjects.First(),
                            String_1 = string.Empty
                        };
                        Class1254 item2 = class3;
                        list_0.Add(item2);
                    }
                }
                else
                {
                    ArgumentNullException.ThrowIfNull(idrawObject0);
                    ArgumentNullException.ThrowIfNull(idrawObject1);
                    Class1254 class4 = new()
                    {
                        String_0 = idrawObject0.Id,
                        String_1 = idrawObject1.Id
                    };
                    Class1254 item3 = class4;
                    list_0.Add(item3);
                }
            }
        }

        public static void MapOriginalCloneObject(IReadOnlyList<IDrawObject> list1, IReadOnlyList<IDrawObject> list2)
        {
            ArgumentNullException.ThrowIfNull(list1);
            for (int i = 0; i < list1.Count; i++)
            {
                ArgumentNullException.ThrowIfNull(list2);
                Class1254 @class = new()
                {
                    String_0 = list1[i].Id,
                    String_1 = list2[i].Id
                };
                Class1254 item = @class;
                list_0.Add(item);
            }
        }

        public static void UpdateCloneObjectsInMapping(IReadOnlyList<IDrawObject> list1)
        {
            for (int i = 0; i < list_0.Count; i++)
            {
                ArgumentNullException.ThrowIfNull(list1);
                list_0[i].String_1 = list1[i].Id;
            }
        }

        public static void UpdateAssociatedDrawingObjectIds(DataModel dataModel0, IReadOnlyList<IDrawObject> list1)
        {
            if (list1 == null || list1.Count == 0 || list_0.Count == 0)
            {
                return;
            }
            ArgumentNullException.ThrowIfNull(dataModel0);
            List<DimensionTool> list = [.. dataModel0.InactiveLayer.Objects.Where(idrawObject_0 => idrawObject_0.ObjectType == CommonEnums.eShape.Dimension).Cast<DimensionTool>()];
            if (list == null || list.Count == 0)
            {
                return;
            }
            for (int num = 0; num < list_0.Count; num++)
            {
                string string_0 = list_0[num].String_1;
                string id = list1[num].Id;
                List<DimensionTool> list2 = [.. list.Where(dimensionTool_0 => dimensionTool_0.DimensionParam.AssociatedIDrawObjects.Any(text => text == string_0))];
                if (list2 == null || list2.Count <= 0)
                {
                    continue;
                }
                for (int num2 = 0; num2 < list2.Count; num2++)
                {
                    DimensionTool dimensionTool = list2[num2];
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

        public static IReadOnlyList<IDrawObject> GetIDrawObjectsFromCamShape(IReadOnlyList<IDrawObject> list1)
        {
            List<IDrawObject> list = [];
            foreach (IDrawObject item in list1.ToList())
            {
                if (item is not CAMShapeTool)
                {
                    continue;
                }
                CAMShapeTool? cAMShapeTool = item as CAMShapeTool;
                foreach (IDrawObject drawingObject in cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects)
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
            return icanvasLayer0.Objects.Any(idrawObject_0 => idrawObject_0.ObjectType == CommonEnums.eShape.Dimension);
        }

    }
}
