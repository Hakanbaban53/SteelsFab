using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.Shapes.DataClasses.ConnectPartData;

namespace SteelsCAM.CadCam
{
    public static partial class TypeExtensions
    {
        [CompilerGenerated]
        private sealed class Class2577<T>
        {
            public Regex regex_0;

            public int int_0;

            public Func<T, string> func_0;

            public IEnumerable<int?> method_0(T gparam_0)
            {
                return regex_0.Matches(func_0(gparam_0)).Cast<Match>().Select((Func<Match, int?>)((Match match_0) => match_0.Value.Length));
            }

            public string method_1(T gparam_0)
            {
                return regex_0.Replace(func_0(gparam_0), (Match match_0) => match_0.Value.PadLeft(int_0, '0'));
            }
        }

        [CompilerGenerated]
        private sealed class Class2578<T>
        {
            public Regex regex_0;

            public int int_0;

            public Func<T, string> func_0;

            public IEnumerable<int?> method_0(T gparam_0)
            {
                return regex_0.Matches(func_0(gparam_0)).Cast<Match>().Select((Func<Match, int?>)((Match match_0) => match_0.Value.Length));
            }

            public string method_1(T gparam_0)
            {
                return regex_0.Replace(func_0(gparam_0), (Match match_0) => match_0.Value.PadLeft(int_0, '0'));
            }
        }

        public static List<T> ToListExtended<T>(this T[] gparam_0)
        {
            List<T> list = new();
            list.AddRange(gparam_0.Select((T result) => result));
            return list;
        }

        private static List<IDrawObject> smethod_1(List<IDrawObject> list_0)
        {
            List<IDrawObject> list = new();
            foreach (IDrawObject item in list_0)
            {
                CommonEnums.eShape objectType = item.ObjectType;
                CommonEnums.eOperationMode mode = item.OperationMode.Mode;
                switch (objectType)
                {
                    case CommonEnums.eShape.Text:
                    case CommonEnums.eShape.Remnant:
                    case CommonEnums.eShape.Dimension:
                    case CommonEnums.eShape.Insert:
                    case CommonEnums.eShape.MText:
                    case CommonEnums.eShape.ErrorTool:
                        continue;
                }
                switch (mode)
                {
                    case CommonEnums.eOperationMode.Marking:
                    case CommonEnums.eOperationMode.OpenShape:
                        continue;
                }
                list.Add(item);
            }
            return list;
        }

        public static List<IDrawObject> FilterCloseShapeIDrawObjects(this List<IDrawObject> list_0)
        {
            return smethod_1(list_0);
        }

        public static List<IDrawObject> GetFilterCloseShapeIDrawObjects(this List<IDrawObject> list_0)
        {
            return list_0.Where((IDrawObject idrawObject_0) => idrawObject_0.ObjectType != CommonEnums.eShape.Dimension && idrawObject_0.ObjectType != CommonEnums.eShape.Text && idrawObject_0.ObjectType != CommonEnums.eShape.MText && idrawObject_0.ObjectType != CommonEnums.eShape.Insert && idrawObject_0.ObjectType != CommonEnums.eShape.ErrorTool && idrawObject_0.ObjectType != CommonEnums.eShape.Remnant && idrawObject_0.OperationMode.Mode != CommonEnums.eOperationMode.Marking && idrawObject_0.OperationMode.Mode != CommonEnums.eOperationMode.OpenShape).ToList();
        }

        private static List<IDrawObject> smethod_2(List<IDrawObject> list_0, bool preserveOperations = false)
        {
            List<IDrawObject> list = new();
            List<IDrawObject> list2 = new();
            foreach (IDrawObject item in list_0)
            {
                if (!item.IsProductionGeometry)
                {
                    continue;
                }

                if (item.ObjectType == CommonEnums.eShape.Insert)
                {
                    list.Add(item);
                }
                else
                {
                    list2.Add(item);
                }
            }
            List<IDrawObject> list3 = preserveOperations ? list.SelectMany(smethod_4).ToList() : smethod_3(list);
            if (!list3.IsNullOrEmpty())
            {
                list2.AddRange(list3);
            }
            return list2;
        }

        private static List<IDrawObject> smethod_3(List<IDrawObject> list_0)
        {
            List<IDrawObject> list = new();
            foreach (IDrawObject item in list_0)
            {
                List<IDrawObject> list2 = smethod_4(item);
                if (!list2.IsNullOrEmpty())
                {
                    list.AddRange(list2);
                }
            }
            return list.FilterCloseShapeIDrawObjects();
        }

        private static List<IDrawObject> smethod_4(IDrawObject idrawObject_0)
        {
            List<IDrawObject> list = new();
            if (!(idrawObject_0.ShapeParam is InsertParameter { InsertObjects: var insertObjects }))
            {
                return list;
            }
            foreach (IDrawObject item in insertObjects)
            {
                if (!item.IsProductionGeometry)
                {
                    continue;
                }

                if (item.ObjectType == CommonEnums.eShape.Insert)
                {
                    list.AddRange(smethod_4(item));
                }
                else
                {
                    list.Add(item);
                }
            }
            return list;
        }

        public static List<IDrawObject> FilterIdrawObjectsForInsertTool(this List<IDrawObject> list_0)
        {
            return smethod_2(list_0);
        }

        internal static List<IDrawObject> ExpandInsertsForTransfer(this List<IDrawObject> drawing) =>
            smethod_2(drawing, preserveOperations: true);

        public static List<IDrawObject> CloneWithSameId(this List<IDrawObject> list_0)
        {
            return list_0.Select((IDrawObject idrawObject_0) =>
            {
                IDrawObject drawObject = idrawObject_0.Clone();
                drawObject.Id = idrawObject_0.Id;
                return drawObject;
            }).ToList();
        }

        public static void WriteGcodeLine(this StreamWriter streamWriter_0, string string_0)
        {
            streamWriter_0.WriteLine(string_0);
        }

        public static bool IsNullOrEmpty(this StringBuilder stringBuilder_0)
        {
            if (stringBuilder_0 == null)
            {
                return true;
            }
            return stringBuilder_0.Length <= 0;
        }

        public static double ToPercentage(this double double_1, int int_0)
        {
            return Math.Round(double_1 * 100.0, int_0);
        }

        public static IDrawObject CloneDrawingObjectWithSameId(this IDrawObject idrawObject_0)
        {
            if (idrawObject_0 == null)
            {
                return null;
            }
            IDrawObject drawObject = idrawObject_0.Clone();
            drawObject.Id = idrawObject_0.Id;
            return drawObject;
        }

        public static List<IDrawObject> CloneWithSameId(this List<IDrawObject> list_0, bool bool_0)
        {
            if (list_0 == null)
            {
                return null;
            }
            if (!bool_0)
            {
                return list_0.CloneWithSameId();
            }
            List<IDrawObject> list = new();
            foreach (IDrawObject item in list_0)
            {
                IDrawObject drawObject = item.Clone();
                drawObject.Id = item.Id;
                if (item.BevelObjects.TopBevelObject != null)
                {
                    drawObject.BevelObjects.TopBevelObject.Id = item.BevelObjects.TopBevelObject.Id;
                }
                if (item.BevelObjects.TopBevelAttachedObjects != null)
                {
                    for (int i = 0; i < item.BevelObjects.TopBevelAttachedObjects.Count; i++)
                    {
                        drawObject.BevelObjects.TopBevelAttachedObjects[i].Id = item.BevelObjects.TopBevelAttachedObjects[i].Id;
                    }
                }
                if (item.BevelObjects.BottomBevelObject != null)
                {
                    drawObject.BevelObjects.BottomBevelObject.Id = item.BevelObjects.BottomBevelObject.Id;
                }
                if (item.BevelObjects.BottomBevelAttachedObjects != null)
                {
                    for (int j = 0; j < item.BevelObjects.BottomBevelAttachedObjects.Count; j++)
                    {
                        drawObject.BevelObjects.BottomBevelAttachedObjects[j].Id = item.BevelObjects.BottomBevelAttachedObjects[j].Id;
                    }
                }
                list.Add(drawObject);
            }
            return list;
        }

        public static CloseShapeTool CloneWithSameId(this CloseShapeTool closeShapeTool_0)
        {
            if (closeShapeTool_0 == null)
            {
                return null;
            }
            List<IDrawObject> collection = closeShapeTool_0.CloseShapeParam.DrawingObjects.CloneWithSameId();
            CloseShapeTool closeShapeTool = closeShapeTool_0.Clone() as CloseShapeTool;
            closeShapeTool.Id = closeShapeTool_0.Id;
            closeShapeTool.IsTopBevelDirty = closeShapeTool_0.IsTopBevelDirty;
            closeShapeTool.IsBottomBevelDirty = closeShapeTool_0.IsBottomBevelDirty;
            closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
            closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(collection);
            return closeShapeTool;
        }

        public static CloseShapeTool CloneWithSameId(this CloseShapeTool closeShapeTool_0, bool bool_0)
        {
            if (closeShapeTool_0 == null)
            {
                return null;
            }
            if (!bool_0)
            {
                return closeShapeTool_0.CloneWithSameId();
            }
            CloseShapeTool closeShapeTool = closeShapeTool_0.Clone() as CloseShapeTool;
            closeShapeTool.Id = closeShapeTool_0.Id;
            closeShapeTool.IsTopBevelDirty = closeShapeTool_0.IsTopBevelDirty;
            closeShapeTool.IsBottomBevelDirty = closeShapeTool_0.IsBottomBevelDirty;
            CloseShapeTool topBevelCloseShape = closeShapeTool_0.TopBevelCloseShape.CloneWithSameId();
            closeShapeTool.SetTopBevelCloseShape(topBevelCloseShape);
            CloseShapeTool bottomBevelCloseShape = closeShapeTool_0.BottomBevelCloseShape.CloneWithSameId();
            closeShapeTool.SetBottomBevelCloseShape(bottomBevelCloseShape);
            List<IDrawObject> list = closeShapeTool_0.CloseShapeParam.DrawingObjects.CloneWithSameId(bool_0);
            if (list != null)
            {
                closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
                closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(list);
            }
            return closeShapeTool;
        }

        public static CAMShapeTool CloneWithSameId(this CAMShapeTool camshapeTool_0)
        {
            if (camshapeTool_0 == null)
            {
                return null;
            }
            CAMShapeTool cAMShapeTool = camshapeTool_0.Clone() as CAMShapeTool;
            cAMShapeTool.Id = camshapeTool_0.Id;
            cAMShapeTool.UniqueID = camshapeTool_0.UniqueID;
            CloseShapeTool closedShapeOuterLayer = camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.CloneWithSameId(bool_0: true);
            cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer = closedShapeOuterLayer;
            for (int i = 0; i < camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects.Count; i++)
            {
                CloseShapeTool value = camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects[i].CloneWithSameId(bool_0: true);
                cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects[i] = value;
            }
            cAMShapeTool.UpdateMeasurementsAndLocation();
            return cAMShapeTool;
        }

        public static IEnumerable<T> OrderByNatural<T>(this IEnumerable<T> ienumerable_0, Func<T, string> func_3, StringComparer stringComparer_0 = null)
        {
            Regex regex_0 = new("\\d+", RegexOptions.Compiled);
            int int_0 = ienumerable_0.SelectMany((T gparam_0) => regex_0.Matches(func_3(gparam_0)).Cast<Match>().Select((Func<Match, int?>)((Match match_0) => match_0.Value.Length))).Max() ?? 0;
            return ienumerable_0.OrderBy((T gparam_0) => regex_0.Replace(func_3(gparam_0), (Match match_0) => match_0.Value.PadLeft(int_0, '0')), stringComparer_0 ?? StringComparer.CurrentCulture);
        }

        public static IEnumerable<T> OrderByNaturalDescending<T>(this IEnumerable<T> ienumerable_0, Func<T, string> func_3, StringComparer stringComparer_0 = null)
        {
            Regex regex_0 = new("\\d+", RegexOptions.Compiled);
            int int_0 = ienumerable_0.SelectMany((T gparam_0) => regex_0.Matches(func_3(gparam_0)).Cast<Match>().Select((Func<Match, int?>)((Match match_0) => match_0.Value.Length))).Max() ?? 0;
            return ienumerable_0.OrderByDescending((T gparam_0) => regex_0.Replace(func_3(gparam_0), (Match match_0) => match_0.Value.PadLeft(int_0, '0')), stringComparer_0 ?? StringComparer.CurrentCulture);
        }

        public static bool IsNullOrEmpty(this ConnectionDataContainer connectionDataContainer_0)
        {
            return connectionDataContainer_0?.ConnectionsList.IsNullOrEmpty() ?? true;
        }

        public static bool IsNullOrEmpty<T>(this IEnumerable<T> ienumerable_0)
        {
            if (ienumerable_0 == null)
            {
                return true;
            }
            return !ienumerable_0.Any();
        }

        public static List<T> ToList<T>(this T[] gparam_0)
        {
            List<T> list = new();
            foreach (T val in gparam_0)
            {
                if (val != null)
                {
                    list.Add(val);
                }
            }
            return list;
        }

        public static HashSet<T> ToHashSet<T>(this IEnumerable<T> ienumerable_0)
        {
            HashSet<T> hashSet = new();
            foreach (T item in ienumerable_0)
            {
                hashSet.Add(item);
            }
            return hashSet;
        }

        public static bool IsDefault<T>(this T gparam_0) where T : struct
        {
            return gparam_0.Equals(default(T));
        }

        public static bool IsCancelled(this CancellationToken cancellationToken_0)
        {
            if (!cancellationToken_0.CanBeCanceled)
            {
                return false;
            }
            return cancellationToken_0.IsCancellationRequested;
        }

        public static List<IDrawObject> ExcludeDrawingObjects(this List<IDrawObject> list_0, params CommonEnums.eShape[] eShape_0)
        {
            List<IDrawObject> list = new();
            if (list_0.IsNullOrEmpty())
            {
                return list;
            }
            HashSet<CommonEnums.eShape> hashSet = eShape_0.ToHashSet();
            foreach (IDrawObject item in list_0)
            {
                if (!hashSet.Contains(item.ObjectType))
                {
                    list.Add(item);
                }
            }
            return list;
        }

        public static List<IDrawObject> ExcludeDrawingObjects(this List<IDrawObject> list_0, params CommonEnums.eOperationMode[] eOperationMode_0)
        {
            List<IDrawObject> list = new();
            if (list_0.IsNullOrEmpty())
            {
                return list;
            }
            HashSet<CommonEnums.eOperationMode> hashSet = eOperationMode_0.ToHashSet();
            foreach (IDrawObject item in list_0)
            {
                if (!hashSet.Contains(item.OperationMode.Mode))
                {
                    list.Add(item);
                }
            }
            return list;
        }

        public static void FilterShapes(this List<IDrawObject> list_0, out List<IDrawObject> list_1, out List<IDrawObject> list_2, out List<IDrawObject> list_3)
        {
            list_1 = new List<IDrawObject>();
            list_2 = new List<IDrawObject>();
            list_3 = new List<IDrawObject>();
            foreach (IDrawObject item in list_0)
            {
                switch (item.OperationMode.Mode)
                {
                    default:
                        list_1.Add(item);
                        break;
                    case CommonEnums.eOperationMode.Marking:
                        list_2.Add(item);
                        break;
                    case CommonEnums.eOperationMode.OpenShape:
                        list_3.Add(item);
                        break;
                }
            }
        }

        public static void FilterShapes(this List<CloseShapeTool> list_0, out List<CloseShapeTool> list_1, out List<CloseShapeTool> list_2, out List<CloseShapeTool> list_3)
        {
            list_1 = new List<CloseShapeTool>();
            list_2 = new List<CloseShapeTool>();
            list_3 = new List<CloseShapeTool>();
            foreach (CloseShapeTool item in list_0)
            {
                switch (item.OperationMode.Mode)
                {
                    case CommonEnums.eOperationMode.Cutting:
                        list_1.Add(item);
                        break;
                    case CommonEnums.eOperationMode.Marking:
                        list_2.Add(item);
                        break;
                    case CommonEnums.eOperationMode.OpenShape:
                        list_3.Add(item);
                        break;
                }
            }
        }

        public static bool IsOnePiercing(this BevelCutProcessType bevelCutProcessType_0)
        {
            return bevelCutProcessType_0 == BevelCutProcessType.OnePiercing;
        }

        public static void UpdateParameterAsPerSide(this CloseShapeTool closeShapeTool_0, List<IDrawObject> list_0)
        {
            try
            {
                ShapeHelper.ConvertCurveToArc(list_0, bool_0: true);
                for (int i = 0; i < list_0.Count; i++)
                {
                    IDrawObject idrawObject_0 = list_0[i];
                    IDrawObject drawObject = closeShapeTool_0.CloseShapeParam.DrawingObjects.FirstOrDefault((IDrawObject d) => d.Id.Equals(idrawObject_0.Id));
                    if (!drawObject.ShapeParam.HasBevel() || drawObject.BevelObjects == null)
                    {
                        continue;
                    }
                    if (drawObject is CurveTool)
                    {
                        if (drawObject.ShapeParam is CurveParameter curveParameter && idrawObject_0.ShapeParam is CurveParameter curveParameter2)
                        {
                            curveParameter2.Radius = curveParameter.Radius;
                            curveParameter2.CenterPoint = curveParameter.CenterPoint;
                            curveParameter2.StartAngle = curveParameter.StartAngle;
                            curveParameter2.EndAngle = curveParameter.EndAngle;
                            curveParameter2.Direction = curveParameter.Direction;
                        }
                    }
                    else if (drawObject is ArcTool)
                    {
                        if (drawObject.ShapeParam is ArcParameter arcParameter && idrawObject_0.ShapeParam is ArcParameter arcParameter2)
                        {
                            arcParameter2.Radius = arcParameter.Radius;
                            arcParameter2.CenterPoint = arcParameter.CenterPoint;
                            arcParameter2.StartAngle = arcParameter.StartAngle;
                            arcParameter2.EndAngle = arcParameter.EndAngle;
                            arcParameter2.Direction = arcParameter.Direction;
                        }
                    }
                    else if (drawObject is LineTool && drawObject.ShapeParam is LineParameter lineParameter && idrawObject_0.ShapeParam is LineParameter lineParameter2)
                    {
                        lineParameter2.StartPoint = lineParameter.StartPoint;
                        lineParameter2.EndPoint = lineParameter.EndPoint;
                    }
                }
            }
            catch (Exception exception_)
            {
                ExceptionHelper.LogError(exception_);
            }
        }

    }
}
