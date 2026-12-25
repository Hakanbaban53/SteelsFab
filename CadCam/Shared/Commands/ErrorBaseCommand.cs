using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Rendering;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Diagnostics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using NetTopologySuite.Index.Strtree;
using NtsEnvelope = NetTopologySuite.Geometries.Envelope;
using SteelsFab.CadCam.CAM.Nesting;
using System.Threading;

namespace SteelsFab.CadCam.Shared.Commands
{
    internal class ErrorBaseCommand : BaseCommand
    {
        internal Action<string, string, CommonEnums.MessageBoxIcon>? PresentResult { get; set; }

        protected void ShowResult(string text, string title, CommonEnums.MessageBoxIcon icon)
        {
            if (PresentResult != null)
            {
                PresentResult(text, title, icon);
            }
            else
            {
                _ = DialogHelper.ShowMessage(GetParentWindow(), text, title, CommonEnums.MessageBoxButtons.Ok, icon);
            }
        }

        protected class IntersectionData(IntersectionResultData intersectionResultData1, QuadrantDrawingObject quadrantDrawingObject2, QuadrantDrawingObject quadrantDrawingObject3)
        {
            public IntersectionResultData IntersectionResultData { get; set; } = intersectionResultData1;

            public QuadrantDrawingObject TargetQuadrantDrawingObject { get; private set; } = quadrantDrawingObject2;

            public QuadrantDrawingObject IntersectingQuadrantDrawingObject { get; private set; } = quadrantDrawingObject3;
        }

        protected class ErrorTools
        {
            public List<IntersectionErrorTool> IntersectionErrorTools { get; set; }

            public List<OverlapErrorTool> OverlapErrorTools { get; set; }

            public List<ConnectionErrorTool> ConnectionErrorTools { get; set; }

            public List<MultipleParentErrorTool> MultipleParentErrorTools { get; set; }

            public ErrorTools()
            {
                IntersectionErrorTools = [];
                OverlapErrorTools = [];
                ConnectionErrorTools = [];
                MultipleParentErrorTools = [];
            }
        }

        protected class DetectErrorResult
        {
            public bool IsPassed { get; set; }

            public bool IsCloseShapeTestPassed { get; set; }

            public bool IsCamShapeTestPassed { get; set; }

            public ErrorTools ErrorTools { get; set; }

            public List<List<IShapeParameter>>? SelftIntersectingObjects { get; set; }

            public DetectErrorResult()
            {
                ErrorTools = new ErrorTools();
            }
        }

        private class CheckedEdgePair(IDrawObject idrawObject_2, IDrawObject idrawObject_3)
        {
            public IDrawObject IDrawObject_0 { get; set; } = idrawObject_2;

            public IDrawObject IDrawObject_1 { get; set; } = idrawObject_3;
        }

        private class EdgeIntersection
        {
            private UnitPoint unitPoint;

            public QuadrantDrawingObject QuadrantDrawingObject_0 { get; set; }

            public QuadrantDrawingObject QuadrantDrawingObject_1 { get; set; }

            public UnitPoint UnitPoint_0
            {
                get => unitPoint;
                set => unitPoint = value;
            }

            public EdgeIntersection(QuadrantDrawingObject quadrantDrawingObject_2, QuadrantDrawingObject quadrantDrawingObject_3, UnitPoint unitPoint_1)
            {
                QuadrantDrawingObject_0 = quadrantDrawingObject_2;
                QuadrantDrawingObject_1 = quadrantDrawingObject_3;
                UnitPoint_0 = unitPoint_1;
            }
        }

        private class QuadrantPairResult(QuadrantDrawingObject quadrantDrawingObject_2, QuadrantDrawingObject quadrantDrawingObject_3, int int_1)
        {
            public QuadrantDrawingObject QuadrantDrawingObject_0 { get; set; } = quadrantDrawingObject_2;

            public QuadrantDrawingObject QuadrantDrawingObject_1 { get; set; } = quadrantDrawingObject_3;

            public int Int32_0 { get; set; } = int_1;

            public UnitPoint Method0()
            {
                return Int32_0 switch
                {
                    0 => UnitPoint.Empty,
                    1 => QuadrantDrawingObject_0.DetectErrorData.PolyPointsToCheck.First(),
                    _ => QuadrantDrawingObject_0.DetectErrorData.PolyPointsToCheck.Last(),
                };
            }
        }

        private readonly string string_0 = CommonFunction.GetUIMessage("FinalizingErrorDetectionProcess");

        private readonly string string_1 = CommonFunction.GetUIMessage("DETECT_ERROR");

        private readonly string string_2 = CommonFunction.GetUIMessage("DetectingOverlappingIntersectionConnection");

        private Dictionary<string, OverlapErrorToolData>? dictionary_0;

        private Dictionary<string, IntersectionErrorToolData>? dictionary_1;

        private Dictionary<string, Dictionary<CommonEnums.DisConnectedPoint, ConnectionErrorToolData>>? dictionary_2;

        private double double_0;

        private double double_1;

        protected double _OverlappingTolerance = 0.01;

        protected double _Tolerance;

        protected IBusyIndicator _BusyIndicator;

        private NestingTaskContext? errorDisplayTaskContext;

        private static readonly object object_0 = new();

        public NestingTaskContext ErrorDisplayTaskContext
        {
            get => errorDisplayTaskContext ?? throw new UnreachableException("ErrorDisplayTaskContext has no value.");
            set => errorDisplayTaskContext = value;
        }

        protected ErrorBaseCommand(double tolerance, IBusyIndicator busyIndicator)
        {
            _Tolerance = tolerance;
            _BusyIndicator = busyIndicator;
        }

        protected DetectErrorResult GetErrorTools(double overlappingTolerance, IReadOnlyList<IDrawObject> drawObjects, double? connectionTolerance = null)
        {
            DetectErrorResult detectErrorResult = new();
            double toleranceValue = connectionTolerance ?? _Tolerance;
            double double_3 = toleranceValue;
            double double_4 = toleranceValue;
            double tolerance = overlappingTolerance * CommonConstants.MMScan;
            List<QuadrantDrawingObject>? list = QuadrantDrawingObjectHelper.ConvertDrawingObjectsToQuadrantDrawingObjects(CommonEnums.QuadrantWiseOperationType.DetectError, drawObjects);
            Quadrant? quadrant = QuadrantHelper.DistributeDrawingObjectsAccordingToQuadrants(toleranceValue, list);
            if (quadrant == null)
            {
                return detectErrorResult;
            }
            (list ?? throw new UnreachableException("list has no value.")).Clear();
            double_0 = 0.0;
            double_1 = quadrant.TotalDistributedDrawingObjects;
            dictionary_0 = [];
            dictionary_1 = [];
            dictionary_2 = [];
            HashSet<CheckedEdgePair> hashSet_ = [];
            Method3(hashSet_, double_4, double_3, overlappingTolerance, tolerance, quadrant);
            quadrant = null;
            if (Method23())
            {
                double_0 = 0.0;
                double_1 = dictionary_0.Count + dictionary_1.Count + dictionary_2.Sum(keyValuePair_0 => keyValuePair_0.Value.Count);
                if (double_1 > 0.0)
                {
                    detectErrorResult.ErrorTools.OverlapErrorTools.AddRange(Method24());
                    detectErrorResult.ErrorTools.IntersectionErrorTools.AddRange(Method25());
                    detectErrorResult.ErrorTools.ConnectionErrorTools.AddRange(Method26());
                }
                Method28();
            }
            else
            {
                Method28();
                List<QuadrantDrawingObject>? quadrantDrawingObjects = QuadrantDrawingObjectHelper.ConvertDrawingObjectsToQuadrantDrawingObjects(CommonEnums.QuadrantWiseOperationType.CreateCloseShape, drawObjects);
                if (quadrantDrawingObjects.IsNullOrEmpty())
                {
                    return detectErrorResult;
                }
                QuadrantMatrix? quadrantMatrix = QuadrantMatrixHelper.DistributeDrawingObjects(quadrantDrawingObjects);
                if (quadrantMatrix == null)
                {
                    return detectErrorResult;
                }
                CloseShapeTestResult closeShapeTestResult = ContourChainBuilder.IsCloseShape(toleranceValue, quadrantMatrix);
                if (closeShapeTestResult.IsPassed)
                {
                    List<MultipleParentErrorToolData>? multipleParentErrorToolDatas = Method11(closeShapeTestResult.CloseShapes);
                    if (multipleParentErrorToolDatas.IsNullOrEmpty())
                    {
                        detectErrorResult.IsCloseShapeTestPassed = true;
                        CAMShapeTool cAMShapeTool = new(closeShapeTestResult.CloseShapes, MarkingHelper.GetMarkingShapes([.. drawObjects]), OpenShapeHelper.GetOpenShapes([.. drawObjects]), null, bool0: true);
                        if (cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer != null)
                        {
                            detectErrorResult.IsCamShapeTestPassed = true;
                            detectErrorResult.IsPassed = true;
                        }
                    }
                    else
                    {
                        foreach (MultipleParentErrorToolData item in multipleParentErrorToolDatas)
                        {
                            detectErrorResult.ErrorTools.MultipleParentErrorTools.AddRange(ErrorToolFactory.CreateMultipleParentErrorToolsV7(item));
                        }
                    }
                }
            }
            return detectErrorResult;
        }

        protected HashSet<IDrawObject> RetainDistinctEdges(IReadOnlyList<IDrawObject> geometry,
            IEnumerable<OverlapErrorTool> markers, double precision)
        {
            HashSet<IDrawObject> retained = [.. geometry];
            ArgumentNullException.ThrowIfNull(markers);
            foreach (OverlapErrorTool marker in markers)
            {
                ErrorDisplayTaskContext.CancellationToken.ThrowIfCancellationRequested();
                OverlapErrorParameter overlap = marker.OverlapErrorParameter;
                if (overlap.IsFullOverlap && retained.Contains(overlap.DrawingObject)
                    && AreCoincident(overlap.DrawingObject, overlap.OverlappingDrawingObject, precision))
                {
                    marker.HasCoincidentEdges = true;
                    _ = retained.Remove(overlap.OverlappingDrawingObject);
                }
            }
            return retained;
        }

        protected IEnumerable<(ConnectionErrorTool First, ConnectionErrorTool Second)> PairOpenEndpoints(
            IReadOnlyList<ConnectionErrorTool> markers)
        {
            ArgumentNullException.ThrowIfNull(markers);
            if (markers.Count < 2)
            {
                yield break;
            }

            CancellationToken token = ErrorDisplayTaskContext.CancellationToken;
            ConnectionErrorParameter[] endpoints = [.. markers.Select(marker => marker.ConnectionErrorParameter)];
            STRtree<int> index = new();
            for (int i = 0; i < endpoints.Length; i++)
            {
                UnitPoint point = endpoints[i].TargetPoint;
                index.Insert(new NtsEnvelope(point.XWhole, point.XWhole, point.YWhole, point.YWhole), i);
            }
            index.Build();
            int[] neighbors = new int[endpoints.Length];
            Array.Fill(neighbors, -1);
            for (int i = 0; i < endpoints.Length; i++)
            {
                token.ThrowIfCancellationRequested();
                ConnectionErrorParameter endpoint = endpoints[i];
                UnitPoint point = endpoint.TargetPoint;
                NtsEnvelope bounds = new(point.XWhole - _Tolerance, point.XWhole + _Tolerance,
                    point.YWhole - _Tolerance, point.YWhole + _Tolerance);
                int[] matches = [.. index.Query(bounds).Where(j => endpoint.DrawingObject != endpoints[j].DrawingObject
                    && point.IsConnected(endpoints[j].TargetPoint, _Tolerance)).Take(2)];
                if (matches.Length == 1)
                {
                    neighbors[i] = matches[0];
                }
            }

            for (int i = 0; i < endpoints.Length; i++)
            {
                token.ThrowIfCancellationRequested();
                int neighbor = neighbors[i];
                if (neighbor > i && neighbors[neighbor] == i)
                {
                    yield return (markers[i], markers[neighbor]);
                }
            }
        }

        private static bool AreCoincident(IDrawObject first, IDrawObject second, double precision)
        {
            if (first.ObjectType != second.ObjectType)
            {
                return false;
            }

            if (first is CircleTool circle && second is CircleTool otherCircle)
            {
                return circle.CircleParam.CenterPoint.IsConnected(otherCircle.CircleParam.CenterPoint, precision)
                    && Math.Abs(circle.CircleParam.Radius - otherCircle.CircleParam.Radius) <= precision;
            }

            if (first is not (LineTool or CurveTool))
            {
                return false;
            }

            UnitPoint[] firstPoints = first.GetPolylinePoints(isAllPoints: true);
            UnitPoint[] secondPoints = second.GetPolylinePoints(isAllPoints: true);
            return firstPoints.Length == secondPoints.Length &&
                (firstPoints.Zip(secondPoints).All(pair => pair.First.IsConnected(pair.Second, precision)) ||
                 firstPoints.Zip(secondPoints.Reverse()).All(pair => pair.First.IsConnected(pair.Second, precision)));
        }

        protected static IReadOnlyList<IDrawObject> GetValidDrawingObjectsToErrorCheck(IEnumerable<IDrawObject> ienumerable0)
        {
            List<IDrawObject> list = [];
            ArgumentNullException.ThrowIfNull(ienumerable0);
            foreach (IDrawObject item in ienumerable0)
            {
                if (Method2(item))
                {
                    list.Add(item);
                }
            }
            return list;
        }

        protected static IReadOnlyList<IDrawObject> ExplodeDrawingObjects(IReadOnlyList<IDrawObject> drawObjects)
        {
            List<IDrawObject> list = [];
            ArgumentNullException.ThrowIfNull(drawObjects);
            foreach (IDrawObject sourceDrawingObject in drawObjects)
            {
                switch (sourceDrawingObject.ObjectType)
                {
                    case CommonEnums.EShape.Rectangle:
                        {
                            UnitPoint[] polylinePoints = sourceDrawingObject.GetPolylinePoints(isAllPoints: true);
                            List<IDrawObject> lines = PolyLineTool.GetLines(polylinePoints, bool0: true);
                            lines.ForEach(drawObject2 =>
                            {
                                drawObject2.SetProperties(sourceDrawingObject);
                            });
                            list.AddRange(lines);
                            continue;
                        }
                    case CommonEnums.EShape.PolyLine:
                        {
                            UnitPoint[] points = ((PolyLineTool)sourceDrawingObject).PolyLineParam.Points;
                            for (int num = 0; num < points.Length - 1; num++)
                            {
                                IDrawObject drawObject = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(points[num], points[num + 1]));
                                drawObject.SetProperties(sourceDrawingObject);
                                list.Add(drawObject);
                            }
                            continue;
                        }
                    case CommonEnums.EShape.Polygon:
                        {
                            List<UnitPoint> unitPoints = [.. sourceDrawingObject.GetPolylinePoints(isAllPoints: true)];
                            unitPoints.Add(new UnitPoint(unitPoints[0]));
                            List<IDrawObject> lines2 = PolyLineTool.GetLines(unitPoints);
                            lines2.ForEach(drawObject2 =>
                            {
                                drawObject2.SetProperties(sourceDrawingObject);
                            });
                            list.AddRange(lines2);
                            continue;
                        }
                    case CommonEnums.EShape.Line:
                    case CommonEnums.EShape.Circle:
                    case CommonEnums.EShape.Arc:
                    case CommonEnums.EShape.Ellipse:
                    case CommonEnums.EShape.Arc3:
                    case CommonEnums.EShape.Curve:
                        list.Add(sourceDrawingObject);
                        continue;
                    case CommonEnums.EShape.Text or CommonEnums.EShape.ClosedShape or
                        CommonEnums.EShape.LeadInLeadOut or CommonEnums.EShape.CAMShape or
                        CommonEnums.EShape.CuttingTool or CommonEnums.EShape.Arc2 or CommonEnums.EShape.BezierCurve or
                        CommonEnums.EShape.PolyBezierCurve or CommonEnums.EShape.Remnant or
                        CommonEnums.EShape.Dimension or CommonEnums.EShape.Insert or CommonEnums.EShape.Spline or
                        CommonEnums.EShape.MText or CommonEnums.EShape.RectangleUsingHeightWidth or
                        CommonEnums.EShape.RectangleUsingStartPointEndPoint or
                        CommonEnums.EShape.LineUsingInputDialog or CommonEnums.EShape.CircleUsingInputDialog or
                        CommonEnums.EShape.PolygonUsingInputDialog or CommonEnums.EShape.EllipseUsingInputDialog or
                        CommonEnums.EShape.ErrorTool or CommonEnums.EShape.Point or CommonEnums.EShape.Oval or
                        CommonEnums.EShape.RadiusSlot or CommonEnums.EShape.CommonCutGuide or
                        CommonEnums.EShape.CommonCutLeadGuide or CommonEnums.EShape.CommonCutLeadDirectionGuide or
                        CommonEnums.EShape.JoinTool or CommonEnums.EShape.Square or
                        CommonEnums.EShape.EquilateralTriangle or CommonEnums.EShape.Triangle or
                        CommonEnums.EShape.IrregularShape or CommonEnums.EShape.Image or
                        CommonEnums.EShape.TextMark:
                    default:
                        break;
                }
                UnitPoint[] polylinePoints2 = sourceDrawingObject.GetPolylinePoints(isAllPoints: true);
                if (polylinePoints2.Length == 0)
                {
                    continue;
                }

                if (polylinePoints2[0] == polylinePoints2[^1])
                {
                    List<UnitPoint> otherUnitPoints = [.. polylinePoints2.Take(polylinePoints2.Length - 1).Distinct()];
                    otherUnitPoints.Add(polylinePoints2[0]);
                    polylinePoints2 = [.. otherUnitPoints];
                }
                else
                {
                    polylinePoints2 = [.. polylinePoints2.Distinct()];
                }
                List<IDrawObject> lines3 = PolyLineTool.GetLines(polylinePoints2);
                lines3.ForEach(drawObject2 =>
                {
                    drawObject2.SetProperties(sourceDrawingObject);
                });
                list.AddRange(lines3);
            }
            return list;
        }

        protected static List<IDrawObject> ConvertArcsToCurves(IReadOnlyList<IDrawObject> drawObjects)
        {
            List<IDrawObject> list = [];
            ArgumentNullException.ThrowIfNull(drawObjects);
            foreach (IDrawObject item in drawObjects)
            {
                switch (item)
                {
                    case Arc3Tool arc3 when arc3.ObjectType == CommonEnums.EShape.Arc3:
                        {
                            ArcTool arc = ArcTool.GetArc(arc3.Arc3Param.GetArcParameter());
                            IDrawObject drawObject = ArcHelper.ConvertArcToCurve(arc, bool0: true);
                            drawObject.ShapeParam.OriginalDrawing = item;
                            list.Add(drawObject);
                            break;
                        }
                    case ArcTool arc2 when arc2.ObjectType == CommonEnums.EShape.Arc:
                        {
                            IDrawObject drawObject = ArcHelper.ConvertArcToCurve(arc2, bool0: true);
                            drawObject.ShapeParam.OriginalDrawing = item;
                            list.Add(drawObject);
                            break;
                        }
                    case { ObjectType: CommonEnums.EShape.Line }:
                    case { ObjectType: CommonEnums.EShape.Circle }:
                    case { ObjectType: CommonEnums.EShape.Ellipse }:
                    case { ObjectType: CommonEnums.EShape.Curve }:
                        list.Add(item);
                        break;
                    default:
                        break;
                }
            }
            return list;
        }

        protected void AddErrorToolsToCanvas(IReadOnlyList<IDrawObject> drawObjects)
        {
            ArgumentNullException.ThrowIfNull(drawObjects);
            foreach (IDrawObject item in drawObjects)
            {
                item.IsSelected = false;
            }
            CurrentCanvas.DataModel.AddObjects(CurrentCanvas.DataModel.BackgroundLayer, drawObjects);
            CurrentCanvas.DataModel.RemoveFromSelectedObjectList(drawObjects);
        }

        protected void DeleteErrorToolsFromCanvas(IReadOnlyList<ContourErrorTool> contourErrors)
        {
            CurrentCanvas.DataModel.DeleteObjects(CurrentCanvas.DataModel.BackgroundLayer, contourErrors);
        }

        private static bool Method2(IDrawObject drawObject)
        {
            return drawObject.IsProductionGeometry && drawObject.OperationMode.Mode == CommonEnums.EOperationMode.Cutting && drawObject.ObjectType is not (CommonEnums.EShape.Text or CommonEnums.EShape.Remnant or CommonEnums.EShape.Dimension or CommonEnums.EShape.Insert
                or CommonEnums.EShape.MText or CommonEnums.EShape.ErrorTool or CommonEnums.EShape.Image);
        }

        private void Method3(HashSet<CheckedEdgePair> checkedEdgePairs, double double_2, double double_3, double overlappingTolerance, double tolerance, Quadrant quadrant)
        {
            if (quadrant.HasChildQuadrants())
            {
                foreach (Quadrant childQuadrant in quadrant.ChildQuadrants)
                {
                    Method3(checkedEdgePairs, double_2, double_3, overlappingTolerance, tolerance, childQuadrant);
                }
                return;
            }
            List<QuadrantDrawingObject> list_ = [.. quadrant.QuadrantDrawingObjects.Values.OrderBy(quadrantDrawingObject => quadrantDrawingObject.DetectErrorData.Perimeter)];
            Method4(checkedEdgePairs, double_2, double_3, overlappingTolerance, tolerance, list_);
        }

        private void Method4(HashSet<CheckedEdgePair> checkedEdgePairs, double double_2, double double_3, double overlappingTolerance, double tolerance, List<QuadrantDrawingObject>? quadrantDrawingObjects)
        {
            if (!quadrantDrawingObjects.IsNullOrEmpty())
            {
                int num;
                for (num = 0; num < quadrantDrawingObjects.Count; num++)
                {
                    IsCancellationRequested(ErrorDisplayTaskContext);
                    ErrorDisplayTaskContext.ReportProgress((double_0 + 1.0) * 100.0 / double_1, string_2, string_1);
                    QuadrantDrawingObject quadrantDrawingObject_ = quadrantDrawingObjects[num];
                    quadrantDrawingObjects.RemoveAt(num);
                    Method5(checkedEdgePairs, double_2, double_3, overlappingTolerance, tolerance, quadrantDrawingObject_, quadrantDrawingObjects);
                    num--;
                    double_0++;
                }
            }
        }

        private void Method5(HashSet<CheckedEdgePair> checkedEdgePairs, double double_2, double double_3, double overlappingTolerance, double tolerance, QuadrantDrawingObject quadrantDrawingObject_0, List<QuadrantDrawingObject> quadrantDrawingObjects)
        {
            if (quadrantDrawingObjects.IsNullOrEmpty())
            {
                if (!quadrantDrawingObject_0.IsCloseShape)
                {
                    Method9(quadrantDrawingObject_0);
                }
                return;
            }
            IntersectionData[] intersectionDatas = new IntersectionData[quadrantDrawingObjects.Count];
            QuadrantPairResult[] class984_0 = new QuadrantPairResult[quadrantDrawingObjects.Count];
            _ = Parallel.For(0, quadrantDrawingObjects.Count, int_0 =>
            {
                QuadrantDrawingObject quadrantDrawingObject = quadrantDrawingObjects[int_0];
                IntersectionResultData intersectionResultData = Method29(tolerance, double_3, double_2, quadrantDrawingObject_0.DrawingObject, quadrantDrawingObject.DrawingObject);
                if (intersectionResultData != null && intersectionResultData.CollisionStatus.Intersection != CollisionStatus.IntersectionStatus.NoIntersection)
                {
                    intersectionDatas[int_0] = new IntersectionData(intersectionResultData, quadrantDrawingObject_0, quadrantDrawingObject);
                }
                if (!quadrantDrawingObject_0.IsCloseShape && !quadrantDrawingObject.IsCloseShape)
                {
                    class984_0[int_0] = new QuadrantPairResult(quadrantDrawingObject_0, quadrantDrawingObject, Method17(checkedEdgePairs, double_2, quadrantDrawingObject_0, quadrantDrawingObject));
                }
            });
            Dictionary<UnitPoint, List<EdgeIntersection>> dictionary_ = [];
            foreach (QuadrantPairResult @class in class984_0)
            {
                if (@class != null && @class.Int32_0 != 0)
                {
                    Method7(dictionary_, @class, @class.Method0());
                }
            }
            bool flag = false;
            for (int num2 = 0; num2 < intersectionDatas.Length; num2++)
            {
                flag = false;
                IntersectionData intersectionData = intersectionDatas[num2];
                if (intersectionData == null)
                {
                    continue;
                }
                if (Method8(intersectionData.TargetQuadrantDrawingObject.ObjectType, intersectionData.IntersectingQuadrantDrawingObject.ObjectType))
                {
                    for (int num3 = 0; num3 < intersectionData.TargetQuadrantDrawingObject.DetectErrorData.PolyPointsToCheck.Count; num3++)
                    {
                        if (num3 == 0)
                        {
                            flag = Method15(overlappingTolerance, intersectionData.TargetQuadrantDrawingObject, intersectionData.IntersectingQuadrantDrawingObject, intersectionData.TargetQuadrantDrawingObject.DetectErrorData.PolyPointsToCheck);
                        }
                        if (!flag)
                        {
                            flag = Method16(tolerance, intersectionData.TargetQuadrantDrawingObject, intersectionData.IntersectingQuadrantDrawingObject, intersectionData.TargetQuadrantDrawingObject.DetectErrorData.PolyPointsToCheck[num3]);
                        }
                        if (flag)
                        {
                            break;
                        }
                    }
                }
                if (!flag)
                {
                    Method13(double_3, intersectionData);
                }
            }
            if (!quadrantDrawingObject_0.IsCloseShape)
            {
                Method9(quadrantDrawingObject_0);
            }
            if (!quadrantDrawingObject_0.IsCloseShape)
            {
                Method6(dictionary_);
            }
        }

        private void Method6(Dictionary<UnitPoint, List<EdgeIntersection>> dictionary_3)
        {
            if (dictionary_3.IsNullOrEmpty())
            {
                return;
            }
            foreach (KeyValuePair<UnitPoint, List<EdgeIntersection>> item in dictionary_3)
            {
                if (item.Value.Count < 2)
                {
                    continue;
                }
                foreach (EdgeIntersection edgeIntersection in item.Value)
                {
                    EdgePairKey @class = Method22(edgeIntersection.QuadrantDrawingObject_0, edgeIntersection.QuadrantDrawingObject_1);
                    if (Method20(@class.Key) && (!@class.HasReverse || Method20(@class.ReverseKey)))
                    {
                        (dictionary_1 ?? throw new UnreachableException("dictionary_1 has no value.")).Add(@class.Key, new IntersectionErrorToolData(edgeIntersection.QuadrantDrawingObject_0.DrawingObject, edgeIntersection.QuadrantDrawingObject_1.DrawingObject, edgeIntersection.QuadrantDrawingObject_0.DetectErrorData.ConnectionData, edgeIntersection.QuadrantDrawingObject_1.DetectErrorData.ConnectionData, [edgeIntersection.UnitPoint_0], isMultipleConnectionError: true));
                        continue;
                    }
                    return;
                }
            }
        }

        private static void Method7(Dictionary<UnitPoint, List<EdgeIntersection>> dictionary_3, QuadrantPairResult class984_0, UnitPoint unitPoint)
        {
            if (!dictionary_3.TryGetValue(unitPoint, out List<EdgeIntersection>? value))
            {
                value = [];
                dictionary_3.Add(unitPoint, value);
            }
            value.Add(new EdgeIntersection(class984_0.QuadrantDrawingObject_0, class984_0.QuadrantDrawingObject_1, unitPoint));
        }

        private static bool Method8(CommonEnums.EShape firstEShape, CommonEnums.EShape secondEShape)
        {
            return firstEShape == secondEShape || (firstEShape == CommonEnums.EShape.Circle && secondEShape == CommonEnums.EShape.Curve) || (firstEShape == CommonEnums.EShape.Curve && secondEShape == CommonEnums.EShape.Circle);
        }

        private void Method9(QuadrantDrawingObject quadrantDrawingObject)
        {
            Method_12(quadrantDrawingObject);
            if (!quadrantDrawingObject.DetectErrorData.ConnectionData.ConnectionStatus.IsConnected && !quadrantDrawingObject.DetectErrorData.ConnectionData.IsDataCollected)
            {
                Dictionary<CommonEnums.DisConnectedPoint, UnitPoint> dictionary = [];
                if (!quadrantDrawingObject.DetectErrorData.ConnectionData.ConnectionStatus.IsFirstPointConnected)
                {
                    dictionary.Add(CommonEnums.DisConnectedPoint.FirstPoint, quadrantDrawingObject.DetectErrorData.PolyPointsToCheck.First());
                }
                if (!quadrantDrawingObject.DetectErrorData.ConnectionData.ConnectionStatus.IsLastPointConnected)
                {
                    dictionary.Add(CommonEnums.DisConnectedPoint.LastPoint, quadrantDrawingObject.DetectErrorData.PolyPointsToCheck.Last());
                }
                Method10(quadrantDrawingObject, dictionary);
            }
        }

        private void Method10(QuadrantDrawingObject quadrantDrawingObject, Dictionary<CommonEnums.DisConnectedPoint, UnitPoint> dictionary_3)
        {
            if (dictionary_3.IsNullOrEmpty())
            {
                return;
            }
            foreach (KeyValuePair<string, OverlapErrorToolData> item in dictionary_0 ?? throw new UnreachableException("dictionary_0 has no value."))
            {
                if (!item.Value.IsFullOverlap)
                {
                    continue;
                }
                foreach (IDrawObject drawObject in item.Value.ShapesToCheck)
                {
                    if (drawObject == quadrantDrawingObject.DrawingObject)
                    {
                        return;
                    }
                }
            }
            List<IntersectionErrorToolData> list = [.. (dictionary_1 ?? throw new UnreachableException("dictionary_1 has no value.")).Values.Where(intersectionErrorToolData => intersectionErrorToolData.ShapesToCheck.Contains(quadrantDrawingObject.DrawingObject))];
            foreach (IntersectionErrorToolData otherIntersectionErrorToolData in list)
            {
                foreach (UnitPoint intersectionPoint in otherIntersectionErrorToolData.IntersectionPoints)
                {
                    for (int num = 0; num < dictionary_3.Count; num++)
                    {
                        KeyValuePair<CommonEnums.DisConnectedPoint, UnitPoint> keyValuePair = dictionary_3.ElementAt(num);
                        if (keyValuePair.Value.EqualsInPrecision4(intersectionPoint))
                        {
                            _ = dictionary_3.Remove(keyValuePair.Key);
                            if (dictionary_3.Count != 0)
                            {
                                break;
                            }
                            return;
                        }
                    }
                }
            }
            if (Method21(quadrantDrawingObject.Id))
            {
                Dictionary<CommonEnums.DisConnectedPoint, ConnectionErrorToolData> dictionary = [];
                foreach (KeyValuePair<CommonEnums.DisConnectedPoint, UnitPoint> item4 in dictionary_3)
                {
                    dictionary.Add(item4.Key, new ConnectionErrorToolData(item4.Key, item4.Value, quadrantDrawingObject.DrawingObject, quadrantDrawingObject.DetectErrorData.ConnectionData.ConnectionStatus));
                }
                (dictionary_2 ?? throw new UnreachableException("dictionary_2 has no value.")).Add(quadrantDrawingObject.Id, dictionary);
                if (!quadrantDrawingObject.DetectErrorData.ConnectionData.IsDataCollected)
                {
                    quadrantDrawingObject.DetectErrorData.ConnectionData.IsDataCollected = dictionary.Keys.Distinct().Count() == 2;
                }
                return;
            }
            Dictionary<CommonEnums.DisConnectedPoint, ConnectionErrorToolData> dictionary2 = (dictionary_2 ?? throw new UnreachableException("dictionary_2 has no value."))[quadrantDrawingObject.Id];
            if (dictionary2 == null)
            {
                return;
            }
            foreach (KeyValuePair<CommonEnums.DisConnectedPoint, UnitPoint> item5 in dictionary_3)
            {
                if (!dictionary2.ContainsKey(item5.Key))
                {
                    dictionary2.Add(item5.Key, new ConnectionErrorToolData(item5.Key, item5.Value, quadrantDrawingObject.DrawingObject, quadrantDrawingObject.DetectErrorData.ConnectionData.ConnectionStatus));
                }
            }
            if (!quadrantDrawingObject.DetectErrorData.ConnectionData.IsDataCollected)
            {
                quadrantDrawingObject.DetectErrorData.ConnectionData.IsDataCollected = dictionary2.Keys.Distinct().Count() == 2;
            }
        }

        private static List<MultipleParentErrorToolData>? Method11(List<CloseShapeTool>? closeShapes)
        {
            if (closeShapes.IsNullOrEmpty())
            {
                return null;
            }
            List<CloseShapeTool> list = [.. closeShapes.OrderBy(closeShapeTool_0 => closeShapeTool_0.Area())];
            for (int num = 0; num < list.Count; num++)
            {
                for (int index = num + 1; index < list.Count; index++)
                {
                    _ = list[index].IsIntersectWithAndSetParent(list[num]);
                }
            }
            List<CloseShapeTool> otherCloseShapes = [.. list.Where(closeShapeTool_0 => closeShapeTool_0.mlstParentObjects.Count > 1)];
            if (otherCloseShapes.IsNullOrEmpty())
            {
                return null;
            }
            List<MultipleParentErrorToolData> multipleParentErrorToolDatas = [];
            foreach (CloseShapeTool item in otherCloseShapes)
            {
                multipleParentErrorToolDatas.Add(new MultipleParentErrorToolData([.. item.CloseShapeParam.DrawingObjects]));
            }
            return multipleParentErrorToolDatas;
        }

        private void Method_12(QuadrantDrawingObject quadrantDrawingObject)
        {
            string id = quadrantDrawingObject.Id;
            if (string.IsNullOrEmpty(id) || !(dictionary_2 ?? throw new UnreachableException("dictionary_2 has no value.")).ContainsKey(id))
            {
                return;
            }
            QuadrantDrawingObjectConnectionData connectionData = quadrantDrawingObject.DetectErrorData.ConnectionData;
            if (connectionData.ConnectionStatus.IsConnected)
            {
                _ = dictionary_2.Remove(id);
                return;
            }
            Dictionary<CommonEnums.DisConnectedPoint, ConnectionErrorToolData> dictionary = dictionary_2[id];
            if (connectionData.ConnectionStatus.IsFirstPointConnected && dictionary.ContainsKey(CommonEnums.DisConnectedPoint.FirstPoint))
            {
                _ = dictionary.Remove(CommonEnums.DisConnectedPoint.FirstPoint);
            }
            if (connectionData.ConnectionStatus.IsLastPointConnected && dictionary.ContainsKey(CommonEnums.DisConnectedPoint.LastPoint))
            {
                _ = dictionary.Remove(CommonEnums.DisConnectedPoint.LastPoint);
            }
        }

        private void Method13(double double_2, IntersectionData intersectionData)
        {
            if (intersectionData.IntersectionResultData == null || intersectionData.IntersectionResultData.IntersectionPoints.IsNullOrEmpty())
            {
                return;
            }
            IDrawObject drawingObject = intersectionData.TargetQuadrantDrawingObject.DrawingObject;
            UnitPoint unitPoint = drawingObject.ShapeParam.Points.First();
            UnitPoint otherUnitPoint = drawingObject.ShapeParam.Points.Last();
            IDrawObject drawingObject2 = intersectionData.IntersectingQuadrantDrawingObject.DrawingObject;
            UnitPoint thirdUnitPoint = drawingObject2.ShapeParam.Points.First();
            UnitPoint fourthUnitPoint = drawingObject2.ShapeParam.Points.Last();
            List<UnitPoint> intersectionPoints = intersectionData.IntersectionResultData.IntersectionPoints;
            List<UnitPoint> list = [];
            for (int i = 0; i < intersectionPoints.Count; i++)
            {
                UnitPoint item = intersectionPoints[i];
                if (!item.IsEmpty && ((!unitPoint.IsConnected(item, double_2) && !otherUnitPoint.IsConnected(item, double_2)) || (!thirdUnitPoint.IsConnected(item, double_2) && !fourthUnitPoint.IsConnected(item, double_2))))
                {
                    list.Add(item);
                }
            }
            if (!list.IsNullOrEmpty())
            {
                EdgePairKey @class = Method22(intersectionData.TargetQuadrantDrawingObject, intersectionData.IntersectingQuadrantDrawingObject);
                if (Method20(@class.Key) && (!@class.HasReverse || Method20(@class.ReverseKey)))
                {
                    (dictionary_1 ?? throw new UnreachableException("dictionary_1 has no value.")).Add(@class.Key, new IntersectionErrorToolData(drawingObject, drawingObject2, intersectionData.TargetQuadrantDrawingObject.DetectErrorData.ConnectionData, intersectionData.IntersectingQuadrantDrawingObject.DetectErrorData.ConnectionData, list));
                }
            }
        }

        private bool Method15(double overlappingTolerance, QuadrantDrawingObject firstQuadrantDrawingObject, QuadrantDrawingObject secondQuadrantDrawingObject, List<UnitPoint> unitPoints)
        {
            _ = new List<ErrorTool>();
            double tolerance = 0.001 * CommonConstants.MMScan;
            if (firstQuadrantDrawingObject.ObjectType == CommonEnums.EShape.Curve)
            {
                tolerance = 0.1 * CommonConstants.MMScan;
            }
            int num = 0;
            while (true)
            {
                if (num < unitPoints.Count)
                {
                    if (!ShapeHelper.IsPointOnGeometry(secondQuadrantDrawingObject.DrawingObject, unitPoints[num], tolerance))
                    {
                        break;
                    }
                    num++;
                    continue;
                }
                if (Method19(overlappingTolerance, unitPoints, secondQuadrantDrawingObject))
                {
                    return true;
                }
                UnitPoint empty = (firstQuadrantDrawingObject.ObjectType != CommonEnums.EShape.Curve) ? LineHelper.LineMidpointWhole(unitPoints.First(), unitPoints.Last()) : ((CurveParameter)firstQuadrantDrawingObject.DrawingObject.ShapeParam).ArcCenter;
                if (!ShapeHelper.IsPointOnGeometry(secondQuadrantDrawingObject.DrawingObject, empty, tolerance))
                {
                    return false;
                }
                EdgePairKey @class = Method22(firstQuadrantDrawingObject, secondQuadrantDrawingObject);
                if (!Method20(@class.Key))
                {
                    return true;
                }
                if (@class.HasReverse && !Method20(@class.ReverseKey))
                {
                    return true;
                }
                (dictionary_0 ?? throw new UnreachableException("dictionary_0 has no value.")).Add(@class.Key, new OverlapErrorToolData(isFullOverlap: true, empty, secondQuadrantDrawingObject.DrawingObject, firstQuadrantDrawingObject.DrawingObject));
                return true;
            }
            return false;
        }

        private bool Method16(double tolerance, QuadrantDrawingObject firstQuadrantDrawingObject, QuadrantDrawingObject secondQuadrantDrawingObject, UnitPoint unitPoint_1)
        {
            if (!secondQuadrantDrawingObject.DetectErrorData.Points.First().EqualsInPrecision(unitPoint_1, 1.0) && !secondQuadrantDrawingObject.DetectErrorData.Points.Last().EqualsInPrecision(unitPoint_1, 1.0))
            {
                if (!ShapeHelper.IsPointOnGeometry(secondQuadrantDrawingObject.DrawingObject, unitPoint_1, tolerance))
                {
                    return false;
                }
                if (!(secondQuadrantDrawingObject.PolyPoints ?? throw new UnreachableException("PolyPoints has no value.")).Any(unitPoint => ShapeHelper.IsPointOnGeometry(firstQuadrantDrawingObject.DrawingObject, unitPoint, tolerance)))
                {
                    return false;
                }
                EdgePairKey @class = Method22(firstQuadrantDrawingObject, secondQuadrantDrawingObject);
                if (!Method20(@class.Key))
                {
                    return true;
                }
                if (@class.HasReverse && !Method20(@class.ReverseKey))
                {
                    return true;
                }
                (dictionary_0 ?? throw new UnreachableException("dictionary_0 has no value.")).Add(@class.Key, new OverlapErrorToolData(isFullOverlap: false, unitPoint_1, firstQuadrantDrawingObject.DrawingObject, secondQuadrantDrawingObject.DrawingObject));
                return true;
            }
            return false;
        }

        private static int Method17(HashSet<CheckedEdgePair> checkedEdgePairs, double double_2, QuadrantDrawingObject firstQuadrantDrawingObject, QuadrantDrawingObject secondQuadrantDrawingObject)
        {
            List<UnitPoint> polyPointsToCheck = firstQuadrantDrawingObject.DetectErrorData.PolyPointsToCheck;
            List<UnitPoint> polyPointsToCheck2 = secondQuadrantDrawingObject.DetectErrorData.PolyPointsToCheck;
            if (!polyPointsToCheck.IsNullOrEmpty() && !polyPointsToCheck2.IsNullOrEmpty())
            {
                CheckedEdgePair item = new(firstQuadrantDrawingObject.DrawingObject, secondQuadrantDrawingObject.DrawingObject);
                lock (object_0)
                {
                    if (!checkedEdgePairs.Contains(item))
                    {
                        _ = checkedEdgePairs.Add(item);
                    }
                }
                UnitPoint unitPoint = polyPointsToCheck.First();
                UnitPoint otherUnitPoint = polyPointsToCheck.Last();
                UnitPoint thirdUnitPoint = polyPointsToCheck2.First();
                UnitPoint fourthUnitPoint = polyPointsToCheck2.Last();
                int result = 0;
                if (unitPoint.IsConnected(thirdUnitPoint, double_2))
                {
                    firstQuadrantDrawingObject.DetectErrorData.ConnectionData.ConnectionStatus.IsFirstPointConnected = true;
                    secondQuadrantDrawingObject.DetectErrorData.ConnectionData.ConnectionStatus.IsFirstPointConnected = true;
                    result = 1;
                }
                if (unitPoint.IsConnected(fourthUnitPoint, double_2))
                {
                    firstQuadrantDrawingObject.DetectErrorData.ConnectionData.ConnectionStatus.IsFirstPointConnected = true;
                    secondQuadrantDrawingObject.DetectErrorData.ConnectionData.ConnectionStatus.IsLastPointConnected = true;
                    result = 1;
                }
                if (otherUnitPoint.IsConnected(thirdUnitPoint, double_2))
                {
                    firstQuadrantDrawingObject.DetectErrorData.ConnectionData.ConnectionStatus.IsLastPointConnected = true;
                    secondQuadrantDrawingObject.DetectErrorData.ConnectionData.ConnectionStatus.IsFirstPointConnected = true;
                    result = 2;
                }
                if (otherUnitPoint.IsConnected(fourthUnitPoint, double_2))
                {
                    firstQuadrantDrawingObject.DetectErrorData.ConnectionData.ConnectionStatus.IsLastPointConnected = true;
                    secondQuadrantDrawingObject.DetectErrorData.ConnectionData.ConnectionStatus.IsLastPointConnected = true;
                    result = 2;
                }
                return result;
            }
            return 0;
        }

        private static bool Method19(double overlappingTolerance, List<UnitPoint> unitPoints, QuadrantDrawingObject quadrantDrawingObject)
        {
            CommonEnums.EShape objectType = quadrantDrawingObject.ObjectType;
            if (objectType is not CommonEnums.EShape.Circle and not CommonEnums.EShape.Ellipse)
            {
                UnitPoint unitPoint = unitPoints.First();
                UnitPoint otherUnitPoint = unitPoints.Last();
                UnitPoint thirdUnitPoint = (quadrantDrawingObject.PolyPoints ?? throw new UnreachableException("PolyPoints has no value.")).First();
                UnitPoint fourthUnitPoint = quadrantDrawingObject.PolyPoints.Last();
                return (unitPoint.IsConnected(thirdUnitPoint, overlappingTolerance) && unitPoint.IsConnected(fourthUnitPoint, overlappingTolerance)) || (otherUnitPoint.IsConnected(thirdUnitPoint, overlappingTolerance) && otherUnitPoint.IsConnected(fourthUnitPoint, overlappingTolerance)) || (thirdUnitPoint.IsConnected(unitPoint, overlappingTolerance) && thirdUnitPoint.IsConnected(otherUnitPoint, overlappingTolerance)) || (fourthUnitPoint.IsConnected(unitPoint, overlappingTolerance) && fourthUnitPoint.IsConnected(otherUnitPoint, overlappingTolerance));
            }
            return false;
        }

        private bool Method20(string string_4)
        {
            return !string.IsNullOrEmpty(string_4) && (dictionary_0.IsNullOrEmpty() || !dictionary_0.ContainsKey(string_4)) && (dictionary_1.IsNullOrEmpty() || !dictionary_1.ContainsKey(string_4));
        }

        private bool Method21(string string_4)
        {
            return !string.IsNullOrEmpty(string_4) && (dictionary_2.IsNullOrEmpty() || !dictionary_2.ContainsKey(string_4));
        }

        private static EdgePairKey Method22(QuadrantDrawingObject firstQuadrantDrawingObject, QuadrantDrawingObject secondQuadrantDrawingObject)
        {
            string id = firstQuadrantDrawingObject.Id;
            string id2 = secondQuadrantDrawingObject.Id;
            return firstQuadrantDrawingObject.DetectErrorData.Perimeter.EqualsInPrecision4(secondQuadrantDrawingObject.DetectErrorData.Perimeter)
                ? new EdgePairKey($"{id}|{id2}", $"{id2}|{id}")
                : firstQuadrantDrawingObject.DetectErrorData.Perimeter.LessThanInP4(secondQuadrantDrawingObject.DetectErrorData.Perimeter)
                ? new EdgePairKey($"{id}|{id2}")
                : new EdgePairKey($"{id2}|{id}");
        }

        private bool Method23()
        {
            return (dictionary_0 ?? throw new UnreachableException("dictionary_0 has no value.")).Count > 0 || (dictionary_1 ?? throw new UnreachableException("dictionary_1 has no value.")).Count > 0 || (dictionary_2 ?? throw new UnreachableException("dictionary_2 has no value.")).Count > 0;
        }

        private List<OverlapErrorTool> Method24()
        {
            List<OverlapErrorTool> list = [];
            if (dictionary_0.IsNullOrEmpty())
            {
                return list;
            }
            foreach (KeyValuePair<string, OverlapErrorToolData> item in dictionary_0)
            {
                IsCancellationRequested(ErrorDisplayTaskContext);
                ErrorDisplayTaskContext.ReportProgress((double_0 + 1.0) * 100.0 / double_1, string_0, string_1);
                IReadOnlyList<OverlapErrorTool>? overlapErrors = ErrorToolFactory.CreateOverlappingErrorToolV7(item.Value);
                if (!overlapErrors.IsNullOrEmpty())
                {
                    list.AddRange(overlapErrors);
                }
                double_0++;
            }
            dictionary_0 = null;
            return list;
        }

        private List<IntersectionErrorTool> Method25()
        {
            List<IntersectionErrorTool> list = [];
            if (dictionary_1.IsNullOrEmpty())
            {
                return list;
            }
            foreach (KeyValuePair<string, IntersectionErrorToolData> item in dictionary_1)
            {
                IsCancellationRequested(ErrorDisplayTaskContext);
                ErrorDisplayTaskContext.ReportProgress((double_0 + 1.0) * 100.0 / double_1, string_0, string_1);
                IReadOnlyList<IntersectionErrorTool> intersectionErrors = ErrorToolFactory.CreateIntersectionErrorToolsV7(item.Value);
                list.AddRange(intersectionErrors);
                double_0++;
            }
            dictionary_1 = null;
            return list;
        }

        private List<ConnectionErrorTool> Method26()
        {
            List<ConnectionErrorTool> list = [];
            if (dictionary_2.IsNullOrEmpty())
            {
                return list;
            }
            foreach (KeyValuePair<string, Dictionary<CommonEnums.DisConnectedPoint, ConnectionErrorToolData>> item in dictionary_2)
            {
                foreach (KeyValuePair<CommonEnums.DisConnectedPoint, ConnectionErrorToolData> item2 in item.Value)
                {
                    IsCancellationRequested(ErrorDisplayTaskContext);
                    ErrorDisplayTaskContext.ReportProgress((double_0 + 1.0) * 100.0 / double_1, string_0, string_1);
                    IReadOnlyList<ConnectionErrorTool>? connectionErrors = ErrorToolFactory.CreateConnectionErrorToolV7(item2.Value);
                    if (connectionErrors != null)
                    {
                        list.AddRange(connectionErrors);
                    }
                    double_0++;
                }
            }
            dictionary_2 = null;
            return list;
        }

        private void Method28()
        {
            dictionary_0 = null;
            dictionary_1 = null;
            dictionary_2 = null;
        }

        private static IntersectionResultData Method29(double firstTolerance, double tolerance, double double_4, IDrawObject firstDrawObject, IDrawObject secondDrawObject)
        {
            if (firstDrawObject is LineTool line)
            {
                if (secondDrawObject is LineTool line2)
                {
                    return Method30(firstTolerance, tolerance, line, line2);
                }
                if (secondDrawObject is CurveTool curve)
                {
                    return Method31(tolerance, line, curve);
                }
                if (secondDrawObject is CircleTool circle2)
                {
                    return Method32(line, circle2);
                }
                if (secondDrawObject is EllipseTool ellipse)
                {
                    return Method33(line, ellipse);
                }
            }
            else if (firstDrawObject is CurveTool curve2)
            {
                if (secondDrawObject is CurveTool curve3)
                {
                    return Method34(tolerance, double_4, curve2, curve3);
                }
                if (secondDrawObject is LineTool line3)
                {
                    return Method31(tolerance, line3, curve2);
                }
                if (secondDrawObject is CircleTool circle3)
                {
                    return Method35(tolerance, curve2, circle3);
                }
            }
            else if (firstDrawObject is CircleTool circle4)
            {
                if (secondDrawObject is CircleTool circle5)
                {
                    return Method36(circle4, circle5);
                }
                if (secondDrawObject is LineTool line4)
                {
                    return Method32(line4, circle4);
                }
                if (secondDrawObject is CurveTool curve4)
                {
                    return Method35(tolerance, curve4, circle4);
                }
            }
            else if (firstDrawObject is EllipseTool ellipse2 && secondDrawObject is LineTool line5)
            {
                return Method33(line5, ellipse2);
            }
            return Method37();
        }

        private static IntersectionResultData Method30(double firstTolerance, double secondTolerance, LineTool firstLine, LineTool secondLine)
        {
            UnitPoint iP = UnitPoint.Empty;
            if (IntersectionHelper.LineLineIntersection(firstLine.LineParam, secondLine.LineParam, secondTolerance, ref iP) == 0)
            {
                LineParameter lineParam = firstLine.LineParam;
                LineParameter lineParam2 = secondLine.LineParam;
                double num = lineParam.Angle % 180.0;
                double double_4 = lineParam2.Angle % 180.0;
                if (num.EqualsInPrecision(double_4, 0.1))
                {
                    List<UnitPoint> list = [];
                    if (ShapeHelper.IsPointOnGeometry(secondLine, lineParam.StartPoint, firstTolerance))
                    {
                        list.Add(lineParam.StartPoint);
                    }
                    if (ShapeHelper.IsPointOnGeometry(secondLine, lineParam.EndPoint, firstTolerance))
                    {
                        list.Add(lineParam.EndPoint);
                    }
                    if (!list.IsNullOrEmpty())
                    {
                        return new IntersectionResultData(new CollisionStatus(CollisionStatus.IntersectionStatus.Intersection), list);
                    }
                }
                return Method37();
            }
            return new IntersectionResultData(new CollisionStatus(CollisionStatus.IntersectionStatus.Intersection), [iP]);
        }

        private static IntersectionResultData Method31(double tolerance, LineTool line, CurveTool curve)
        {
            CollisionStatus collisionStatus = new();
            UnitPoint iP = UnitPoint.Empty;
            UnitPoint iP2 = UnitPoint.Empty;
            List<UnitPoint> list = [];
            int num = IntersectionHelper.CurveLineIntersection(curve.CurveParam, line.LineParam, tolerance, ref iP, ref iP2);
            if (num > 0)
            {
                collisionStatus.Intersection = CollisionStatus.IntersectionStatus.Intersection;
                list.Add(iP);
                if (num == 2)
                {
                    list.Add(iP2);
                }
            }
            return new IntersectionResultData(collisionStatus, list);
        }

        private static IntersectionResultData Method32(LineTool line, CircleTool circle)
        {
            CollisionStatus collisionStatus = new();
            UnitPoint iP = UnitPoint.Empty;
            UnitPoint iP2 = UnitPoint.Empty;
            UnitPoint ciP = UnitPoint.Empty;
            UnitPoint ciP2 = UnitPoint.Empty;
            List<UnitPoint> list = [];
            int num = IntersectionHelper.CircleLineIntersection(circle.CircleParam, line.LineParam, ref iP, ref iP2, ref ciP, ref ciP2);
            if (num > 0)
            {
                collisionStatus.Intersection = CollisionStatus.IntersectionStatus.Intersection;
                list.Add(iP);
                if (num == 2)
                {
                    list.Add(iP2);
                }
            }
            return new IntersectionResultData(collisionStatus, list);
        }

        private static IntersectionResultData Method33(LineTool line, EllipseTool ellipse)
        {
            return IntersectionHelper.LineEllipseIntersection(line, ellipse, checkForSegmentOnly: true);
        }

        private static IntersectionResultData Method34(double tolerance, double double_3, CurveTool firstCurve, CurveTool secondCurve)
        {
            CollisionStatus collisionStatus = new();
            UnitPoint iP = UnitPoint.Empty;
            UnitPoint iP2 = UnitPoint.Empty;
            CurveParameter curveParam = firstCurve.CurveParam;
            CurveParameter curveParam2 = secondCurve.CurveParam;
            List<UnitPoint> list = [];
            int num = IntersectionHelper.CurveCurveIntersection(curveParam, curveParam2, tolerance, ref iP, ref iP2);
            if (num > 0)
            {
                collisionStatus.Intersection = CollisionStatus.IntersectionStatus.Intersection;
                list.Add(iP);
                if (num == 2)
                {
                    list.Add(iP2);
                }
            }
            else if (curveParam.Radius.EqualsInPrecision(curveParam2.Radius, 0.01) && curveParam.CenterPoint.IsConnected(curveParam2.CenterPoint, double_3))
            {
                double num2 = 0.1;
                if (ArcHelper.IsAngleOnCurve(secondCurve, curveParam.StartAngle, num2) && ArcHelper.IsAngleOnCurve(secondCurve, curveParam.EndAngle, num2))
                {
                    list.Add(curveParam.StartPoint);
                    list.Add(curveParam.EndPoint);
                    collisionStatus.Intersection = CollisionStatus.IntersectionStatus.Intersection;
                }
                else if (ArcHelper.IsAngleOnCurve(firstCurve, curveParam2.StartAngle, num2) && ArcHelper.IsAngleOnCurve(firstCurve, curveParam2.EndAngle, num2))
                {
                    list.Add(curveParam2.StartPoint);
                    list.Add(curveParam2.EndPoint);
                    collisionStatus.Intersection = CollisionStatus.IntersectionStatus.Intersection;
                }
            }
            return new IntersectionResultData(collisionStatus, list);
        }

        private static IntersectionResultData Method35(double tolerance, CurveTool curve, CircleTool circle)
        {
            CollisionStatus collisionStatus = new();
            UnitPoint iP = UnitPoint.Empty;
            UnitPoint iP2 = UnitPoint.Empty;
            CurveParameter curveParam = curve.CurveParam;
            CircleParameter circleParam = circle.CircleParam;
            List<UnitPoint> list = [];
            int num = IntersectionHelper.CurveCircleIntersection(curveParam, circleParam, tolerance, ref iP, ref iP2);
            if (num > 0)
            {
                collisionStatus.Intersection = CollisionStatus.IntersectionStatus.Intersection;
                list.Add(iP);
                if (num == 2)
                {
                    list.Add(iP2);
                }
            }
            else if (curveParam.Radius.EqualsInPrecision(circleParam.Radius, 0.01) && curveParam.CenterPoint.EqualsInPrecision4(circleParam.CenterPoint))
            {
                list.Add(curveParam.StartPoint);
                list.Add(curveParam.EndPoint);
                collisionStatus.Intersection = CollisionStatus.IntersectionStatus.Intersection;
            }
            return new IntersectionResultData(collisionStatus, list);
        }

        private static IntersectionResultData Method36(CircleTool firstCircle, CircleTool secondCircle)
        {
            CollisionStatus collisionStatus = new();
            double double_3 = 0.0;
            double double_4 = 0.0;
            double double_5 = 0.0;
            double double_6 = 0.0;
            List<UnitPoint> list = [];
            CircleParameter circleParam = firstCircle.CircleParam;
            CircleParameter circleParam2 = secondCircle.CircleParam;
            int num = CircleHelper.CircleCirlceIntersection(circleParam.CenterPoint.XWhole, circleParam.CenterPoint.YWhole, circleParam.Radius, circleParam2.CenterPoint.XWhole, circleParam2.CenterPoint.YWhole, circleParam2.Radius, ref double_3, ref double_4, ref double_5, ref double_6);
            if (num > 0)
            {
                collisionStatus.Intersection = CollisionStatus.IntersectionStatus.Intersection;
                list.Add(new UnitPoint(double_3, double_4));
                if (!double_3.EqualsInPrecision4(double_5) && !double_4.EqualsInPrecision4(double_6))
                {
                    list.Add(new UnitPoint(double_5, double_6));
                }
            }
            else if (circleParam.CenterPoint.IsEqual(circleParam2.CenterPoint) && circleParam.Radius.EqualsInPrecision4(circleParam2.Radius))
            {
                collisionStatus.Intersection = CollisionStatus.IntersectionStatus.Intersection;
            }
            return new IntersectionResultData(collisionStatus, list);
        }

        private static IntersectionResultData Method37()
        {
            return new IntersectionResultData(new CollisionStatus(), []);
        }
    }
}
