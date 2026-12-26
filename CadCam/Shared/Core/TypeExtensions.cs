using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.CAM.Connections;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Diagnostics;
using SteelsFab.Data;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;

namespace SteelsFab.CadCam.Shared.Core
{
    internal static partial class TypeExtensions
    {

        private static List<IDrawObject> ToProductionObjects(List<IDrawObject> drawObjects)
        {
            List<IDrawObject> list = [];
            foreach (IDrawObject item in drawObjects)
            {
                CommonEnums.EShape objectType = item.ObjectType;
                CommonEnums.EOperationMode mode = item.OperationMode.Mode;
                switch (objectType)
                {
                    case CommonEnums.EShape.Text:
                    case CommonEnums.EShape.Remnant:
                    case CommonEnums.EShape.Dimension:
                    case CommonEnums.EShape.Insert:
                    case CommonEnums.EShape.MText:
                    case CommonEnums.EShape.ErrorTool:
                        continue;
                    case CommonEnums.EShape.Line or CommonEnums.EShape.Circle or CommonEnums.EShape.Arc or
                        CommonEnums.EShape.Rectangle or CommonEnums.EShape.Ellipse or CommonEnums.EShape.PolyLine or
                        CommonEnums.EShape.Polygon or CommonEnums.EShape.ClosedShape or
                        CommonEnums.EShape.LeadInLeadOut or CommonEnums.EShape.CAMShape or
                        CommonEnums.EShape.CuttingTool or CommonEnums.EShape.Arc2 or CommonEnums.EShape.Arc3 or
                        CommonEnums.EShape.BezierCurve or CommonEnums.EShape.PolyBezierCurve or
                        CommonEnums.EShape.Curve or CommonEnums.EShape.Spline or
                        CommonEnums.EShape.RectangleUsingHeightWidth or
                        CommonEnums.EShape.RectangleUsingStartPointEndPoint or
                        CommonEnums.EShape.LineUsingInputDialog or CommonEnums.EShape.CircleUsingInputDialog or
                        CommonEnums.EShape.PolygonUsingInputDialog or CommonEnums.EShape.EllipseUsingInputDialog or
                        CommonEnums.EShape.Point or CommonEnums.EShape.Oval or CommonEnums.EShape.RadiusSlot or
                        CommonEnums.EShape.CommonCutGuide or CommonEnums.EShape.CommonCutLeadGuide or
                        CommonEnums.EShape.CommonCutLeadDirectionGuide or CommonEnums.EShape.JoinTool or
                        CommonEnums.EShape.Square or CommonEnums.EShape.EquilateralTriangle or
                        CommonEnums.EShape.Triangle or CommonEnums.EShape.IrregularShape or
                        CommonEnums.EShape.Image or CommonEnums.EShape.TextMark:
                    default:
                        break;
                }
                switch (mode)
                {
                    case CommonEnums.EOperationMode.Marking:
                    case CommonEnums.EOperationMode.OpenShape:
                        continue;
                    case CommonEnums.EOperationMode.Cutting:
                    case CommonEnums.EOperationMode.Loop:
                    case CommonEnums.EOperationMode.MicroJoint:
                    case CommonEnums.EOperationMode.CommonCutConsider:
                    case CommonEnums.EOperationMode.CommoncutIgnore:
                    default:
                        break;
                }
                list.Add(item);
            }
            return list;
        }

        public static List<IDrawObject> FilterCloseShapeIDrawObjects(this List<IDrawObject> drawObjects)
        {
            ArgumentNullException.ThrowIfNull(drawObjects);
            return ToProductionObjects(drawObjects);
        }

        public static List<IDrawObject> GetFilterCloseShapeIDrawObjects(this IEnumerable<IDrawObject> drawObjects)
        {
            return [.. drawObjects.Where(drawObject => drawObject.ObjectType != CommonEnums.EShape.Dimension && drawObject.ObjectType != CommonEnums.EShape.Text && drawObject.ObjectType != CommonEnums.EShape.MText && drawObject.ObjectType != CommonEnums.EShape.Insert && drawObject.ObjectType != CommonEnums.EShape.ErrorTool && drawObject.ObjectType != CommonEnums.EShape.Remnant && drawObject.OperationMode.Mode != CommonEnums.EOperationMode.Marking && drawObject.OperationMode.Mode != CommonEnums.EOperationMode.OpenShape)];
        }

        private static List<IDrawObject> ExpandInserts(IReadOnlyList<IDrawObject> drawObjects, bool preserveOperations = false)
        {
            List<IDrawObject> list = [];
            List<IDrawObject> otherDrawObjects = [];
            foreach (IDrawObject item in drawObjects)
            {
                if (!item.IsProductionGeometry)
                {
                    continue;
                }

                if (item.ObjectType == CommonEnums.EShape.Insert)
                {
                    list.Add(item);
                }
                else
                {
                    otherDrawObjects.Add(item);
                }
            }
            List<IDrawObject> thirdDrawObjects = preserveOperations ? [.. list.SelectMany(ExpandInsert)] : FlattenCloseShapeObjects(list);
            if (!thirdDrawObjects.IsNullOrEmpty())
            {
                otherDrawObjects.AddRange(thirdDrawObjects);
            }
            return otherDrawObjects;
        }

        private static List<IDrawObject> FlattenCloseShapeObjects(List<IDrawObject> drawObjects)
        {
            List<IDrawObject> list = [];
            foreach (IDrawObject item in drawObjects)
            {
                List<IDrawObject> otherDrawObjects = ExpandInsert(item);
                if (!otherDrawObjects.IsNullOrEmpty())
                {
                    list.AddRange(otherDrawObjects);
                }
            }
            return list.FilterCloseShapeIDrawObjects();
        }

        private static List<IDrawObject> ExpandInsert(IDrawObject drawObject)
        {
            List<IDrawObject> list = [];
            if (drawObject.ShapeParam is not InsertParameter { InsertObjects: var insertObjects })
            {
                return list;
            }
            foreach (IDrawObject item in insertObjects)
            {
                if (!item.IsProductionGeometry)
                {
                    continue;
                }

                if (item.ObjectType == CommonEnums.EShape.Insert)
                {
                    list.AddRange(ExpandInsert(item));
                }
                else
                {
                    list.Add(item);
                }
            }
            return list;
        }

        public static IReadOnlyList<IDrawObject> FilterIdrawObjectsForInsertTool(this IReadOnlyList<IDrawObject> drawObjects)
        {
            ArgumentNullException.ThrowIfNull(drawObjects);
            return ExpandInserts(drawObjects);
        }

        internal static List<IDrawObject> ExpandInsertsForTransfer(this List<IDrawObject> drawing)
        {
            return ExpandInserts(drawing, preserveOperations: true);
        }

        public static List<IDrawObject> CloneWithSameId(this IReadOnlyList<IDrawObject> drawObjects)
        {
            return [.. drawObjects.Select(drawObject2 =>
            {
                IDrawObject drawObject = drawObject2.Clone();
                drawObject.Id = drawObject2.Id;
                return drawObject;
            })];
        }

        public static void WriteGcodeLine(this StreamWriter streamWriter0, string line)
        {
            ArgumentNullException.ThrowIfNull(streamWriter0);
            streamWriter0.WriteLine(line);
        }

        public static bool IsNullOrEmpty([NotNullWhen(false)] this StringBuilder? stringBuilder)
        {
            return stringBuilder == null || stringBuilder.Length <= 0;
        }

        public static double ToPercentage(this double value, int decimals)
        {
            return Math.Round(value * 100.0, decimals);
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

        [return: NotNullIfNotNull(nameof(drawObjects))]
        public static List<IDrawObject>? CloneWithSameId(this List<IDrawObject>? drawObjects, bool includeBevels)
        {
            if (drawObjects == null)
            {
                return null;
            }
            if (!includeBevels)
            {
                return drawObjects.CloneWithSameId();
            }
            List<IDrawObject> list = [];
            foreach (IDrawObject item in drawObjects)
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

        [return: NotNullIfNotNull(nameof(closeShape))]
        public static CloseShapeTool? CloneWithSameId(this CloseShapeTool? closeShape)
        {
            if (closeShape == null)
            {
                return null;
            }
            List<IDrawObject> collection = closeShape.CloseShapeParam.DrawingObjects.CloneWithSameId();
            CloseShapeTool closeShapeTool = (CloseShapeTool)closeShape.Clone();
            closeShapeTool.Id = closeShape.Id;
            closeShapeTool.IsTopBevelDirty = closeShape.IsTopBevelDirty;
            closeShapeTool.IsBottomBevelDirty = closeShape.IsBottomBevelDirty;
            closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
            closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(collection);
            return closeShapeTool;
        }

        [return: NotNullIfNotNull(nameof(closeShape))]
        public static CloseShapeTool? CloneWithSameId(this CloseShapeTool? closeShape, bool includeBevels)
        {
            if (closeShape == null)
            {
                return null;
            }
            if (!includeBevels)
            {
                return closeShape.CloneWithSameId();
            }
            CloseShapeTool closeShapeTool = (CloseShapeTool)closeShape.Clone();
            closeShapeTool.Id = closeShape.Id;
            closeShapeTool.IsTopBevelDirty = closeShape.IsTopBevelDirty;
            closeShapeTool.IsBottomBevelDirty = closeShape.IsBottomBevelDirty;
            CloseShapeTool? topBevelCloseShape = closeShape.TopBevelCloseShape.CloneWithSameId();
            closeShapeTool.SetTopBevelCloseShape(topBevelCloseShape);
            CloseShapeTool? bottomBevelCloseShape = closeShape.BottomBevelCloseShape.CloneWithSameId();
            closeShapeTool.SetBottomBevelCloseShape(bottomBevelCloseShape);
            List<IDrawObject> list = closeShape.CloseShapeParam.DrawingObjects.CloneWithSameId(includeBevels);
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
            CloseShapeTool closedShapeOuterLayer = camshapeTool0.CAMShapeParam.RequireClosedShapeOuterLayer().CloneWithSameId(includeBevels: true);
            cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer = closedShapeOuterLayer;
            for (int i = 0; i < camshapeTool0.CAMShapeParam.ClosedShapeInnerObjects.Count; i++)
            {
                CloseShapeTool value = camshapeTool0.CAMShapeParam.ClosedShapeInnerObjects[i].CloneWithSameId(includeBevels: true);
                cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects[i] = value;
            }
            cAMShapeTool.UpdateMeasurementsAndLocation();
            return cAMShapeTool;
        }

        [GeneratedRegex(@"\d+")]
        private static partial Regex DigitSequence();

        public static IEnumerable<T> OrderByNatural<T>(this IEnumerable<T> ienumerable0, Func<T, string> func3, StringComparer? stringComparer0 = null)
        {
            int longestRun = ienumerable0.SelectMany(t => DigitSequence().Matches(func3(t)).Cast<Match>().Select((Func<Match, int?>)(match => match.Value.Length))).Max() ?? 0;
            return ienumerable0.OrderBy(t2 => DigitSequence().Replace(func3(t2), match2 => match2.Value.PadLeft(longestRun, '0')), stringComparer0 ?? StringComparer.CurrentCulture);
        }

        public static IEnumerable<T> OrderByNaturalDescending<T>(this IEnumerable<T> ienumerable0, Func<T, string> func3, StringComparer? stringComparer0 = null)
        {
            int longestRun = ienumerable0.SelectMany(t => DigitSequence().Matches(func3(t)).Cast<Match>().Select((Func<Match, int?>)(match => match.Value.Length))).Max() ?? 0;
            return ienumerable0.OrderByDescending(t2 => DigitSequence().Replace(func3(t2), match2 => match2.Value.PadLeft(longestRun, '0')), stringComparer0 ?? StringComparer.CurrentCulture);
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

        public static List<IDrawObject> ExcludeDrawingObjects(this IReadOnlyList<IDrawObject> drawObjects, params CommonEnums.EShape[] eShape0)
        {
            List<IDrawObject> list = [];
            if (drawObjects.IsNullOrEmpty())
            {
                return list;
            }
            HashSet<CommonEnums.EShape> hashSet = [.. eShape0];
            foreach (IDrawObject item in drawObjects)
            {
                if (!hashSet.Contains(item.ObjectType))
                {
                    list.Add(item);
                }
            }
            return list;
        }

        public static List<IDrawObject> ExcludeDrawingObjects(this IReadOnlyList<IDrawObject> drawObjects, params CommonEnums.EOperationMode[] eOperationMode0)
        {
            List<IDrawObject> list = [];
            if (drawObjects.IsNullOrEmpty())
            {
                return list;
            }
            HashSet<CommonEnums.EOperationMode> hashSet = [.. eOperationMode0];
            foreach (IDrawObject item in drawObjects)
            {
                if (!hashSet.Contains(item.OperationMode.Mode))
                {
                    list.Add(item);
                }
            }
            return list;
        }

        public static void FilterShapes(this IReadOnlyList<IDrawObject> firstDrawObjects, out List<IDrawObject> secondDrawObjects, out List<IDrawObject> thirdDrawObjects, out List<IDrawObject> fourthDrawObjects)
        {
            secondDrawObjects = [];
            thirdDrawObjects = [];
            fourthDrawObjects = [];
            ArgumentNullException.ThrowIfNull(firstDrawObjects);
            foreach (IDrawObject item in firstDrawObjects)
            {
                switch (item.OperationMode.Mode)
                {
                    case CommonEnums.EOperationMode.Cutting:
                    case CommonEnums.EOperationMode.Loop:
                    case CommonEnums.EOperationMode.MicroJoint:
                    case CommonEnums.EOperationMode.CommonCutConsider:
                    case CommonEnums.EOperationMode.CommoncutIgnore:
                    default:
                        secondDrawObjects.Add(item);
                        break;
                    case CommonEnums.EOperationMode.Marking:
                        thirdDrawObjects.Add(item);
                        break;
                    case CommonEnums.EOperationMode.OpenShape:
                        fourthDrawObjects.Add(item);
                        break;
                }
            }
        }

        public static void FilterShapes(this IReadOnlyList<CloseShapeTool> firstCloseShapes, out List<CloseShapeTool> secondCloseShapes, out List<CloseShapeTool> thirdCloseShapes, out List<CloseShapeTool> fourthCloseShapes)
        {
            secondCloseShapes = [];
            thirdCloseShapes = [];
            fourthCloseShapes = [];
            ArgumentNullException.ThrowIfNull(firstCloseShapes);
            foreach (CloseShapeTool item in firstCloseShapes)
            {
                switch (item.OperationMode.Mode)
                {
                    case CommonEnums.EOperationMode.Cutting:
                        secondCloseShapes.Add(item);
                        break;
                    case CommonEnums.EOperationMode.Marking:
                        thirdCloseShapes.Add(item);
                        break;
                    case CommonEnums.EOperationMode.OpenShape:
                        fourthCloseShapes.Add(item);
                        break;
                    case CommonEnums.EOperationMode.Loop:
                    case CommonEnums.EOperationMode.MicroJoint:
                    case CommonEnums.EOperationMode.CommonCutConsider:
                    case CommonEnums.EOperationMode.CommoncutIgnore:
                    default:
                        break;
                }
            }
        }

        public static bool IsOnePiercing(this BevelCutProcessType bevelCutProcessType0)
        {
            return bevelCutProcessType0 == BevelCutProcessType.OnePiercing;
        }

        public static void UpdateParameterAsPerSide(this CloseShapeTool? closeShape, List<IDrawObject> drawObjects)
        {
            try
            {
                ShapeHelper.ConvertCurveToArc(drawObjects, keepIds: true);
                ArgumentNullException.ThrowIfNull(drawObjects);
                for (int i = 0; i < drawObjects.Count; i++)
                {
                    IDrawObject otherDrawObject = drawObjects[i];
                    ArgumentNullException.ThrowIfNull(closeShape);
                    IDrawObject? drawObject = closeShape.CloseShapeParam.DrawingObjects.FirstOrDefault(d => d.Id.Equals(otherDrawObject.Id, StringComparison.Ordinal));
                    if (!(drawObject ?? throw new UnreachableException("drawObject has no value.")).ShapeParam.HasBevel() || drawObject.BevelObjects == null)
                    {
                        continue;
                    }
                    if (drawObject is CurveTool)
                    {
                        if (drawObject.ShapeParam is CurveParameter curveParameter && otherDrawObject.ShapeParam is CurveParameter otherCurveParameter)
                        {
                            otherCurveParameter.Radius = curveParameter.Radius;
                            otherCurveParameter.CenterPoint = curveParameter.CenterPoint;
                            otherCurveParameter.StartAngle = curveParameter.StartAngle;
                            otherCurveParameter.EndAngle = curveParameter.EndAngle;
                            otherCurveParameter.Direction = curveParameter.Direction;
                        }
                    }
                    else if (drawObject is ArcTool)
                    {
                        if (drawObject.ShapeParam is ArcParameter arcParameter && otherDrawObject.ShapeParam is ArcParameter arcParameter2)
                        {
                            arcParameter2.Radius = arcParameter.Radius;
                            arcParameter2.CenterPoint = arcParameter.CenterPoint;
                            arcParameter2.StartAngle = arcParameter.StartAngle;
                            arcParameter2.EndAngle = arcParameter.EndAngle;
                            arcParameter2.Direction = arcParameter.Direction;
                        }
                    }
                    else if (drawObject is LineTool && drawObject.ShapeParam is LineParameter lineParameter && otherDrawObject.ShapeParam is LineParameter otherLineParameter)
                    {
                        otherLineParameter.StartPoint = lineParameter.StartPoint;
                        otherLineParameter.EndPoint = lineParameter.EndPoint;
                    }
                }
            }
            catch (Exception exception) when (ErrorPolicy.IsRecoverable(exception))
            {
                ExceptionHelper.LogError(exception);
            }
        }

    }
}
