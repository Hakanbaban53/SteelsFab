using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.Canvases;

namespace SteelsCAM.CadCam.ShapeHelpers
{
    public class DimensionUpdateHelper
    {
        private class Class1254
        {
            [CompilerGenerated]
            private string string_0;

            [CompilerGenerated]
            private string string_1;

            public string String_0
            {
                [CompilerGenerated]
                get
                {
                    return string_0;
                }
                [CompilerGenerated]
                set
                {
                    string_0 = value;
                }
            }

            public string String_1
            {
                [CompilerGenerated]
                get
                {
                    return string_1;
                }
                [CompilerGenerated]
                set
                {
                    string_1 = value;
                }
            }
        }

        private static List<Class1254> list_0 = new();

        public static double AxisForFlip = -1.0;
        [CompilerGenerated]
        private static UnitPoint unitPoint_0;

        [CompilerGenerated]
        private static bool bool_1;

        [CompilerGenerated]
        private static UnitPoint unitPoint_1;

        [CompilerGenerated]
        private static double double_0;

        [CompilerGenerated]
        private static UnitPoint unitPoint_2;

        [CompilerGenerated]
        private static double double_1;

        [CompilerGenerated]
        private static double double_2;

        [CompilerGenerated]
        private static bool bool_2;

        [CompilerGenerated]
        private static CommonEnums.eFlipType eFlipType_0;

        public static UnitPoint OffsetPoint
        {
            [CompilerGenerated]
            get
            {
                return unitPoint_0;
            }
            [CompilerGenerated]
            set
            {
                unitPoint_0 = value;
            }
        }

        public static UnitPoint ReferencePoint
        {
            [CompilerGenerated]
            get
            {
                return unitPoint_1;
            }
            [CompilerGenerated]
            set
            {
                unitPoint_1 = value;
            }
        }

        public static double RotationAngle
        {
            [CompilerGenerated]
            get
            {
                return double_0;
            }
            [CompilerGenerated]
            set
            {
                double_0 = value;
            }
        }

        public static UnitPoint OriginPoint
        {
            [CompilerGenerated]
            get
            {
                return unitPoint_2;
            }
            [CompilerGenerated]
            set
            {
                unitPoint_2 = value;
            }
        }

        public static double XScaleFactor
        {
            [CompilerGenerated]
            get
            {
                return double_1;
            }
            [CompilerGenerated]
            set
            {
                double_1 = value;
            }
        }

        public static CommonEnums.eFlipType FlipType
        {
            [CompilerGenerated]
            get
            {
                return eFlipType_0;
            }
            [CompilerGenerated]
            set
            {
                eFlipType_0 = value;
            }
        }

        public static void UpdateDimensions(CommonCanvas wpfcommonCanvas_0, List<IDrawObject> list_1, CommonEnums.eCommandType eCommandType_0, bool bool_3 = true)
        {
        }

        [Obsolete("Not in use now", true)]
        public static void MapOriginalCloneObject(CommonCanvas wpfcommonCanvas_0, List<IDrawObject> list_1, IDrawObject idrawObject_0, IDrawObject idrawObject_1)
        {
            if (list_1.Count == 0)
            {
                return;
            }
            Class1254 @class = list_0.Where((Class1254 class1254_0) => class1254_0.String_0 == idrawObject_0.Id).FirstOrDefault();
            if (@class != null)
            {
                @class.String_1 = idrawObject_1.Id;
                return;
            }
            List<DimensionTool> list = wpfcommonCanvas_0.DataModel.InactiveLayer.Objects.Where((IDrawObject drawObject) => drawObject.ObjectType == CommonEnums.eShape.Dimension).Cast<DimensionTool>().ToList();
            if (list == null || list.Count == 0)
            {
                return;
            }
            foreach (DimensionTool dimensionTool_0 in list)
            {
                if (!dimensionTool_0.DimensionParam.AssociatedIDrawObjects.Exists((string string_0) => string_0 == idrawObject_0.Id))
                {
                    continue;
                }
                if (dimensionTool_0.DimensionParam.AssociatedIDrawObjects.Count > 1)
                {
                    if (dimensionTool_0.DimensionParam.AssociatedIDrawObjects.First() == idrawObject_0.Id)
                    {
                        if (list_1.Exists((IDrawObject drawObject) => drawObject.Id == dimensionTool_0.DimensionParam.AssociatedIDrawObjects.Last()))
                        {
                            Class1254 class2 = new();
                            class2.String_0 = dimensionTool_0.DimensionParam.AssociatedIDrawObjects.Last();
                            class2.String_1 = string.Empty;
                            Class1254 item = class2;
                            list_0.Add(item);
                        }
                    }
                    else if (list_1.Exists((IDrawObject drawObject) => drawObject.Id == dimensionTool_0.DimensionParam.AssociatedIDrawObjects.First()))
                    {
                        Class1254 class3 = new();
                        class3.String_0 = dimensionTool_0.DimensionParam.AssociatedIDrawObjects.First();
                        class3.String_1 = string.Empty;
                        Class1254 item2 = class3;
                        list_0.Add(item2);
                    }
                }
                else
                {
                    Class1254 class4 = new();
                    class4.String_0 = idrawObject_0.Id;
                    class4.String_1 = idrawObject_1.Id;
                    Class1254 item3 = class4;
                    list_0.Add(item3);
                }
            }
        }

        public static void MapOriginalCloneObject(List<IDrawObject> list_1, List<IDrawObject> list_2)
        {
            for (int i = 0; i < list_1.Count; i++)
            {
                Class1254 @class = new();
                @class.String_0 = list_1[i].Id;
                @class.String_1 = list_2[i].Id;
                Class1254 item = @class;
                list_0.Add(item);
            }
        }

        public static void UpdateCloneObjectsInMapping(List<IDrawObject> list_1)
        {
            for (int i = 0; i < list_0.Count; i++)
            {
                list_0[i].String_1 = list_1[i].Id;
            }
        }

        public static void UpdateAssociatedDrawingObjectIds(DataModel dataModel_0, List<IDrawObject> list_1)
        {
            if (list_1 == null || list_1.Count == 0 || list_0.Count == 0)
            {
                return;
            }
            List<DimensionTool> list = dataModel_0.InactiveLayer.Objects.Where((IDrawObject idrawObject_0) => idrawObject_0.ObjectType == CommonEnums.eShape.Dimension).Cast<DimensionTool>().ToList();
            if (list == null || list.Count == 0)
            {
                return;
            }
            for (int num = 0; num < list_0.Count; num++)
            {
                string string_0 = list_0[num].String_1;
                string id = list_1[num].Id;
                List<DimensionTool> list2 = list.Where((DimensionTool dimensionTool_0) => dimensionTool_0.DimensionParam.AssociatedIDrawObjects.Any((string text) => text == string_0)).ToList();
                if (list2 == null || list2.Count <= 0)
                {
                    continue;
                }
                for (int num2 = 0; num2 < list2.Count; num2++)
                {
                    DimensionTool dimensionTool = list2[num2];
                    if (dimensionTool != null && dimensionTool.DimensionParam.AssociatedIDrawObjects.Exists((string text) => text == string_0))
                    {
                        dimensionTool.DimensionParam.AssociatedIDrawObjects.Remove(string_0);
                        dimensionTool.DimensionParam.AssociatedIDrawObjects.Add(id);
                    }
                }
            }
        }

        public static void ClearOriginalCloneObjectMapping()
        {
            list_0.Clear();
        }

        public static List<IDrawObject> GetIDrawObjectsFromCamShape(List<IDrawObject> list_1)
        {
            List<IDrawObject> list = new();
            foreach (IDrawObject item in list_1.ToList())
            {
                if (!(item is CAMShapeTool))
                {
                    continue;
                }
                CAMShapeTool cAMShapeTool = item as CAMShapeTool;
                foreach (IDrawObject drawingObject in cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects)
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

        public static bool IsAnyDimensionExistOnCanvas(CommonCanvas wpfcommonCanvas_0)
        {
            return wpfcommonCanvas_0.DataModel.InactiveLayer.Objects.Count() > 0;
        }

        public static bool IsAnyDimensionExistOnCanvas(ICanvasLayer icanvasLayer_0)
        {
            return icanvasLayer_0.Objects.Where((IDrawObject idrawObject_0) => idrawObject_0.ObjectType == CommonEnums.eShape.Dimension).Count() > 0;
        }

    }
}
