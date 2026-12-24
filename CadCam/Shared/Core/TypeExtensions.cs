using SteelsCAM.CadCam.CAM.Bevel;
using SteelsCAM.CadCam.CAM.Connections;
using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.Shared.ShapeHelpers;
using System.Diagnostics;
using SteelsCAM.Data;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;

namespace SteelsCAM.CadCam.Shared.Core
{
    internal static partial class TypeExtensions
    {

        public static List<T> ToListExtended<T>(this T[] gparam0)
        {
            List<T> list = [.. gparam0.Select(result => result)];
            return list;
        }

        private static List<IDrawObject> Smethod1(List<IDrawObject> list_0)
        {
            List<IDrawObject> list = [];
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
                    case CommonEnums.eShape.Line or CommonEnums.eShape.Circle or CommonEnums.eShape.Arc or
                        CommonEnums.eShape.Rectangle or CommonEnums.eShape.Ellipse or CommonEnums.eShape.PolyLine or
                        CommonEnums.eShape.Polygon or CommonEnums.eShape.ClosedShape or
                        CommonEnums.eShape.LeadInLeadOut or CommonEnums.eShape.CAMShape or
                        CommonEnums.eShape.CuttingTool or CommonEnums.eShape.Arc2 or CommonEnums.eShape.Arc3 or
                        CommonEnums.eShape.BezierCurve or CommonEnums.eShape.PolyBezierCurve or
                        CommonEnums.eShape.Curve or CommonEnums.eShape.Spline or
                        CommonEnums.eShape.RectangleUsingHeightWidth or
                        CommonEnums.eShape.RectangleUsingStartPointEndPoint or
                        CommonEnums.eShape.LineUsingInputDialog or CommonEnums.eShape.CircleUsingInputDialog or
                        CommonEnums.eShape.PolygonUsingInputDialog or CommonEnums.eShape.EllipseUsingInputDialog or
                        CommonEnums.eShape.Point or CommonEnums.eShape.Oval or CommonEnums.eShape.RadiusSlot or
                        CommonEnums.eShape.CommonCutGuide or CommonEnums.eShape.CommonCutLeadGuide or
                        CommonEnums.eShape.CommonCutLeadDirectionGuide or CommonEnums.eShape.JoinTool or
                        CommonEnums.eShape.Square or CommonEnums.eShape.EquilateralTriangle or
                        CommonEnums.eShape.Triangle or CommonEnums.eShape.IrregularShape or
                        CommonEnums.eShape.Image or CommonEnums.eShape.TextMark:
                    default:
                        break;
                }
                switch (mode)
                {
                    case CommonEnums.eOperationMode.Marking:
                    case CommonEnums.eOperationMode.OpenShape:
                        continue;
                    case CommonEnums.eOperationMode.Cutting:
                    case CommonEnums.eOperationMode.Loop:
                    case CommonEnums.eOperationMode.MicroJoint:
                    case CommonEnums.eOperationMode.CommonCutConsider:
                    case CommonEnums.eOperationMode.CommoncutIgnore:
                    default:
                        break;
                }
                list.Add(item);
            }
            return list;
        }

        public static List<IDrawObject> FilterCloseShapeIDrawObjects(this List<IDrawObject> list0)
        {
            ArgumentNullException.ThrowIfNull(list0);
            return Smethod1(list0);
        }

        public static List<IDrawObject> GetFilterCloseShapeIDrawObjects(this IEnumerable<IDrawObject> list0)
        {
            return [.. list0.Where(idrawObject_0 => idrawObject_0.ObjectType != CommonEnums.eShape.Dimension && idrawObject_0.ObjectType != CommonEnums.eShape.Text && idrawObject_0.ObjectType != CommonEnums.eShape.MText && idrawObject_0.ObjectType != CommonEnums.eShape.Insert && idrawObject_0.ObjectType != CommonEnums.eShape.ErrorTool && idrawObject_0.ObjectType != CommonEnums.eShape.Remnant && idrawObject_0.OperationMode.Mode != CommonEnums.eOperationMode.Marking && idrawObject_0.OperationMode.Mode != CommonEnums.eOperationMode.OpenShape)];
        }

        private static List<IDrawObject> Smethod2(IReadOnlyList<IDrawObject> list_0, bool preserveOperations = false)
        {
            List<IDrawObject> list = [];
            List<IDrawObject> list2 = [];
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
            List<IDrawObject> list3 = preserveOperations ? [.. list.SelectMany(Smethod4)] : Smethod3(list);
            if (!list3.IsNullOrEmpty())
            {
                list2.AddRange(list3);
            }
            return list2;
        }

        private static List<IDrawObject> Smethod3(List<IDrawObject> list_0)
        {
            List<IDrawObject> list = [];
            foreach (IDrawObject item in list_0)
            {
                List<IDrawObject> list2 = Smethod4(item);
                if (!list2.IsNullOrEmpty())
                {
                    list.AddRange(list2);
                }
            }
            return list.FilterCloseShapeIDrawObjects();
        }

        private static List<IDrawObject> Smethod4(IDrawObject idrawObject_0)
        {
            List<IDrawObject> list = [];
            if (idrawObject_0.ShapeParam is not InsertParameter { InsertObjects: var insertObjects })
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
                    list.AddRange(Smethod4(item));
                }
                else
                {
                    list.Add(item);
                }
            }
            return list;
        }

        public static IReadOnlyList<IDrawObject> FilterIdrawObjectsForInsertTool(this IReadOnlyList<IDrawObject> list0)
        {
            ArgumentNullException.ThrowIfNull(list0);
            return Smethod2(list0);
        }

        internal static List<IDrawObject> ExpandInsertsForTransfer(this List<IDrawObject> drawing)
        {
            return Smethod2(drawing, preserveOperations: true);
        }

        public static List<IDrawObject> CloneWithSameId(this IReadOnlyList<IDrawObject> list0)
        {
            return [.. list0.Select(idrawObject_0 =>
            {
                IDrawObject drawObject = idrawObject_0.Clone();
                drawObject.Id = idrawObject_0.Id;
                return drawObject;
            })];
        }

        public static void WriteGcodeLine(this StreamWriter streamWriter0, string string0)
        {
            ArgumentNullException.ThrowIfNull(streamWriter0);
            streamWriter0.WriteLine(string0);
        }

        public static bool IsNullOrEmpty([NotNullWhen(false)] this StringBuilder? stringBuilder0)
        {
            return stringBuilder0 == null || stringBuilder0.Length <= 0;
        }

        public static double ToPercentage(this double double1, int int0)
        {
            return Math.Round(double1 * 100.0, int0);
        }

        [return: NotNullIfNotNull(nameof(idrawObject0))]
        public static IDrawObject? CloneDrawingObjectWithSameId(this IDrawObject? idrawObject0)
        {
            if (idrawObject0 == null)
            {
                return null;
            }
            IDrawObject drawObject = idrawObject0.Clone();
            drawObject.Id = idrawObject0.Id;
            return drawObject;
        }

        [return: NotNullIfNotNull(nameof(list0))]
        public static List<IDrawObject>? CloneWithSameId(this List<IDrawObject>? list0, bool bool0)
        {
            if (list0 == null)
            {
                return null;
            }
            if (!bool0)
            {
                return list0.CloneWithSameId();
            }
            List<IDrawObject> list = [];
            foreach (IDrawObject item in list0)
            {
                IDrawObject drawObject = item.Clone();
                drawObject.Id = item.Id;
                if (item.BevelObjects.TopBevelObject != null)
                {
                    (drawObject.BevelObjects.TopBevelObject ?? throw new UnreachableException("TopBevelObject has no value.")).Id = item.BevelObjects.TopBevelObject.Id;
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
                    (drawObject.BevelObjects.BottomBevelObject ?? throw new UnreachableException("BottomBevelObject has no value.")).Id = item.BevelObjects.BottomBevelObject.Id;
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

        [return: NotNullIfNotNull(nameof(closeShapeTool0))]
        public static CloseShapeTool? CloneWithSameId(this CloseShapeTool? closeShapeTool0)
        {
            if (closeShapeTool0 == null)
            {
                return null;
            }
            List<IDrawObject> collection = closeShapeTool0.CloseShapeParam.DrawingObjects.CloneWithSameId();
            CloseShapeTool closeShapeTool = (CloseShapeTool)closeShapeTool0.Clone();
            closeShapeTool.Id = closeShapeTool0.Id;
            closeShapeTool.IsTopBevelDirty = closeShapeTool0.IsTopBevelDirty;
            closeShapeTool.IsBottomBevelDirty = closeShapeTool0.IsBottomBevelDirty;
            closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
            closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(collection);
            return closeShapeTool;
        }

        [return: NotNullIfNotNull(nameof(closeShapeTool0))]
        public static CloseShapeTool? CloneWithSameId(this CloseShapeTool? closeShapeTool0, bool bool0)
        {
            if (closeShapeTool0 == null)
            {
                return null;
            }
            if (!bool0)
            {
                return closeShapeTool0.CloneWithSameId();
            }
            CloseShapeTool closeShapeTool = (CloseShapeTool)closeShapeTool0.Clone();
            closeShapeTool.Id = closeShapeTool0.Id;
            closeShapeTool.IsTopBevelDirty = closeShapeTool0.IsTopBevelDirty;
            closeShapeTool.IsBottomBevelDirty = closeShapeTool0.IsBottomBevelDirty;
            CloseShapeTool? topBevelCloseShape = closeShapeTool0.TopBevelCloseShape.CloneWithSameId();
            closeShapeTool.SetTopBevelCloseShape(topBevelCloseShape);
            CloseShapeTool? bottomBevelCloseShape = closeShapeTool0.BottomBevelCloseShape.CloneWithSameId();
            closeShapeTool.SetBottomBevelCloseShape(bottomBevelCloseShape);
            List<IDrawObject> list = closeShapeTool0.CloseShapeParam.DrawingObjects.CloneWithSameId(bool0);
            if (list != null)
            {
                closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
                closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(list);
            }
            return closeShapeTool;
        }

        [return: NotNullIfNotNull(nameof(camshapeTool0))]
        public static CAMShapeTool? CloneWithSameId(this CAMShapeTool? camshapeTool0)
        {
            if (camshapeTool0 == null)
            {
                return null;
            }
            CAMShapeTool cAMShapeTool = (CAMShapeTool)camshapeTool0.Clone();
            cAMShapeTool.Id = camshapeTool0.Id;
            cAMShapeTool.UniqueID = camshapeTool0.UniqueID;
            CloseShapeTool closedShapeOuterLayer = camshapeTool0.CAMShapeParam.RequireClosedShapeOuterLayer().CloneWithSameId(bool0: true);
            cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer = closedShapeOuterLayer;
            for (int i = 0; i < camshapeTool0.CAMShapeParam.ClosedShapeInnerObjects.Count; i++)
            {
                CloseShapeTool value = camshapeTool0.CAMShapeParam.ClosedShapeInnerObjects[i].CloneWithSameId(bool0: true);
                cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects[i] = value;
            }
            cAMShapeTool.UpdateMeasurementsAndLocation();
            return cAMShapeTool;
        }

        [GeneratedRegex(@"\d+")]
        private static partial Regex DigitSequence();

        public static IEnumerable<T> OrderByNatural<T>(this IEnumerable<T> ienumerable0, Func<T, string> func3, StringComparer? stringComparer0 = null)
        {
            int int_0 = ienumerable0.SelectMany(gparam_0 => DigitSequence().Matches(func3(gparam_0)).Cast<Match>().Select((Func<Match, int?>)(match_0 => match_0.Value.Length))).Max() ?? 0;
            return ienumerable0.OrderBy(gparam_0 => DigitSequence().Replace(func3(gparam_0), match_0 => match_0.Value.PadLeft(int_0, '0')), stringComparer0 ?? StringComparer.CurrentCulture);
        }

        public static IEnumerable<T> OrderByNaturalDescending<T>(this IEnumerable<T> ienumerable0, Func<T, string> func3, StringComparer? stringComparer0 = null)
        {
            int int_0 = ienumerable0.SelectMany(gparam_0 => DigitSequence().Matches(func3(gparam_0)).Cast<Match>().Select((Func<Match, int?>)(match_0 => match_0.Value.Length))).Max() ?? 0;
            return ienumerable0.OrderByDescending(gparam_0 => DigitSequence().Replace(func3(gparam_0), match_0 => match_0.Value.PadLeft(int_0, '0')), stringComparer0 ?? StringComparer.CurrentCulture);
        }

        public static bool IsNullOrEmpty([NotNullWhen(false)] this ConnectionDataContainer? connectionDataContainer0)
        {
            return connectionDataContainer0?.ConnectionsList.IsNullOrEmpty() ?? true;
        }

        public static bool IsNullOrEmpty<T>([NotNullWhen(false)] this IEnumerable<T>? ienumerable0)
        {
            return ienumerable0 == null || !ienumerable0.Any();
        }

        public static List<T> ToList<T>(this T[] gparam0)
        {
            List<T> list = [];
            ArgumentNullException.ThrowIfNull(gparam0);
            foreach (T val in gparam0)
            {
                if (val != null)
                {
                    list.Add(val);
                }
            }
            return list;
        }

        public static HashSet<T> ToHashSet<T>(this IEnumerable<T> ienumerable0)
        {
            HashSet<T> hashSet = [.. ienumerable0];
            return hashSet;
        }

        public static bool IsDefault<T>(this T gparam0) where T : struct
        {
            return gparam0.Equals(default(T));
        }

        public static bool IsCancelled(this CancellationToken cancellationToken0)
        {
            return cancellationToken0.CanBeCanceled && cancellationToken0.IsCancellationRequested;
        }

        public static List<IDrawObject> ExcludeDrawingObjects(this IReadOnlyList<IDrawObject> list0, params CommonEnums.eShape[] eShape0)
        {
            List<IDrawObject> list = [];
            if (list0.IsNullOrEmpty())
            {
                return list;
            }
            HashSet<CommonEnums.eShape> hashSet = [.. eShape0];
            foreach (IDrawObject item in list0)
            {
                if (!hashSet.Contains(item.ObjectType))
                {
                    list.Add(item);
                }
            }
            return list;
        }

        public static List<IDrawObject> ExcludeDrawingObjects(this IReadOnlyList<IDrawObject> list0, params CommonEnums.eOperationMode[] eOperationMode0)
        {
            List<IDrawObject> list = [];
            if (list0.IsNullOrEmpty())
            {
                return list;
            }
            HashSet<CommonEnums.eOperationMode> hashSet = [.. eOperationMode0];
            foreach (IDrawObject item in list0)
            {
                if (!hashSet.Contains(item.OperationMode.Mode))
                {
                    list.Add(item);
                }
            }
            return list;
        }

        public static void FilterShapes(this IReadOnlyList<IDrawObject> list0, out List<IDrawObject> list1, out List<IDrawObject> list2, out List<IDrawObject> list3)
        {
            list1 = [];
            list2 = [];
            list3 = [];
            ArgumentNullException.ThrowIfNull(list0);
            foreach (IDrawObject item in list0)
            {
                switch (item.OperationMode.Mode)
                {
                    case CommonEnums.eOperationMode.Cutting:
                    case CommonEnums.eOperationMode.Loop:
                    case CommonEnums.eOperationMode.MicroJoint:
                    case CommonEnums.eOperationMode.CommonCutConsider:
                    case CommonEnums.eOperationMode.CommoncutIgnore:
                    default:
                        list1.Add(item);
                        break;
                    case CommonEnums.eOperationMode.Marking:
                        list2.Add(item);
                        break;
                    case CommonEnums.eOperationMode.OpenShape:
                        list3.Add(item);
                        break;
                }
            }
        }

        public static void FilterShapes(this IReadOnlyList<CloseShapeTool> list0, out List<CloseShapeTool> list1, out List<CloseShapeTool> list2, out List<CloseShapeTool> list3)
        {
            list1 = [];
            list2 = [];
            list3 = [];
            ArgumentNullException.ThrowIfNull(list0);
            foreach (CloseShapeTool item in list0)
            {
                switch (item.OperationMode.Mode)
                {
                    case CommonEnums.eOperationMode.Cutting:
                        list1.Add(item);
                        break;
                    case CommonEnums.eOperationMode.Marking:
                        list2.Add(item);
                        break;
                    case CommonEnums.eOperationMode.OpenShape:
                        list3.Add(item);
                        break;
                    case CommonEnums.eOperationMode.Loop:
                    case CommonEnums.eOperationMode.MicroJoint:
                    case CommonEnums.eOperationMode.CommonCutConsider:
                    case CommonEnums.eOperationMode.CommoncutIgnore:
                    default:
                        break;
                }
            }
        }

        public static bool IsOnePiercing(this BevelCutProcessType bevelCutProcessType0)
        {
            return bevelCutProcessType0 == BevelCutProcessType.OnePiercing;
        }

        public static void UpdateParameterAsPerSide(this CloseShapeTool? closeShapeTool0, List<IDrawObject> list0)
        {
            try
            {
                ShapeHelper.ConvertCurveToArc(list0, bool0: true);
                ArgumentNullException.ThrowIfNull(list0);
                for (int i = 0; i < list0.Count; i++)
                {
                    IDrawObject idrawObject_0 = list0[i];
                    ArgumentNullException.ThrowIfNull(closeShapeTool0);
                    IDrawObject? drawObject = closeShapeTool0.CloseShapeParam.DrawingObjects.FirstOrDefault(d => d.Id.Equals(idrawObject_0.Id, StringComparison.Ordinal));
                    if (!(drawObject ?? throw new UnreachableException("drawObject has no value.")).ShapeParam.HasBevel() || drawObject.BevelObjects == null)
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
            catch (Exception exception_) when (ErrorPolicy.IsRecoverable(exception_))
            {
                ExceptionHelper.LogError(exception_);
            }
        }

    }
}
