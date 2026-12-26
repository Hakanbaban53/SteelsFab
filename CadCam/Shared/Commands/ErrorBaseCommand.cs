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

        protected class IntersectionData(IntersectionResultData intersectionResultData, QuadrantDrawingObject quadrantDrawingObject, QuadrantDrawingObject otherQuadrantDrawingObject)
        {
            public IntersectionResultData IntersectionResultData { get; set; } = intersectionResultData;

            public QuadrantDrawingObject TargetQuadrantDrawingObject { get; private set; } = quadrantDrawingObject;

            public QuadrantDrawingObject IntersectingQuadrantDrawingObject { get; private set; } = otherQuadrantDrawingObject;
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

        private class CheckedEdgePair(IDrawObject first, IDrawObject second)
        {
            public IDrawObject First { get; set; } = first;

            public IDrawObject Second { get; set; } = second;
        }

        private class EdgeIntersection
        {
            private UnitPoint unitPoint;

            public QuadrantDrawingObject First { get; set; }

            public QuadrantDrawingObject Second { get; set; }

            public UnitPoint Point
            {
                get => unitPoint;
                set => unitPoint = value;
            }

            public EdgeIntersection(QuadrantDrawingObject first, QuadrantDrawingObject second, UnitPoint point)
            {
                First = first;
                Second = second;
                Point = point;
            }
        }

        private class QuadrantPairResult(QuadrantDrawingObject first, QuadrantDrawingObject second, int connectedPointIndex)
        {
            public QuadrantDrawingObject First { get; set; } = first;

            public QuadrantDrawingObject Second { get; set; } = second;

            public int ConnectedPointIndex { get; set; } = connectedPointIndex;

            public UnitPoint ConnectedPoint()
            {
                return ConnectedPointIndex switch
                {
                    0 => UnitPoint.Empty,
                    1 => First.DetectErrorData.PolyPointsToCheck.First(),
                    _ => First.DetectErrorData.PolyPointsToCheck.Last(),
                };
            }
        }

        private readonly string finalizingMessage = CommonFunction.GetUIMessage("FinalizingErrorDetectionProcess");

        private readonly string detectErrorMessage = CommonFunction.GetUIMessage("DETECT_ERROR");

        private readonly string detectingMessage = CommonFunction.GetUIMessage("DetectingOverlappingIntersectionConnection");

        private Dictionary<string, OverlapErrorToolData>? overlapErrors;

        private Dictionary<string, IntersectionErrorToolData>? intersectionErrors;

        private Dictionary<string, Dictionary<CommonEnums.DisConnectedPoint, ConnectionErrorToolData>>? connectionErrors;

        private double checkedShapeCount;

        private double shapeCount;

        protected double _OverlappingTolerance = 0.01;

        protected double _Tolerance;

        protected IBusyIndicator _BusyIndicator;

        private NestingTaskContext? errorDisplayTaskContext;

        private static readonly object checkedEdgePairsLock = new();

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
            double intersectTolerance = toleranceValue;
            double connectTolerance = toleranceValue;
            double tolerance = overlappingTolerance * CommonConstants.MMScan;
            List<QuadrantDrawingObject>? list = QuadrantDrawingObjectHelper.ConvertDrawingObjectsToQuadrantDrawingObjects(CommonEnums.QuadrantWiseOperationType.DetectError, drawObjects);
            Quadrant? quadrant = QuadrantHelper.DistributeDrawingObjectsAccordingToQuadrants(toleranceValue, list);
            if (quadrant == null)
            {
                return detectErrorResult;
            }
            (list ?? throw new UnreachableException("list has no value.")).Clear();
            checkedShapeCount = 0.0;
            shapeCount = quadrant.TotalDistributedDrawingObjects;
            overlapErrors = [];
            intersectionErrors = [];
            connectionErrors = [];
            HashSet<CheckedEdgePair> checkedEdgePairs = [];
            CheckQuadrant(checkedEdgePairs, connectTolerance, intersectTolerance, overlappingTolerance, tolerance, quadrant);
            quadrant = null;
            if (HasErrors())
            {
                checkedShapeCount = 0.0;
                shapeCount = overlapErrors.Count + intersectionErrors.Count + connectionErrors.Sum(entry => entry.Value.Count);
                if (shapeCount > 0.0)
                {
                    detectErrorResult.ErrorTools.OverlapErrorTools.AddRange(CreateOverlapErrors());
                    detectErrorResult.ErrorTools.IntersectionErrorTools.AddRange(CreateIntersectionErrors());
                    detectErrorResult.ErrorTools.ConnectionErrorTools.AddRange(CreateConnectionErrors());
                }
                ClearErrorData();
            }
            else
            {
                ClearErrorData();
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
                    List<MultipleParentErrorToolData>? multipleParentErrorToolDatas = FindMultipleParents(closeShapeTestResult.CloseShapes);
                    if (multipleParentErrorToolDatas.IsNullOrEmpty())
                    {
                        detectErrorResult.IsCloseShapeTestPassed = true;
                        CAMShapeTool cAMShapeTool = new(closeShapeTestResult.CloseShapes, MarkingHelper.GetMarkingShapes([.. drawObjects]), OpenShapeHelper.GetOpenShapes([.. drawObjects]), null, keepExisting: true);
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

        protected static IReadOnlyList<IDrawObject> GetValidDrawingObjectsToErrorCheck(IEnumerable<IDrawObject> items)
        {
            List<IDrawObject> list = [];
            ArgumentNullException.ThrowIfNull(items);
            foreach (IDrawObject item in items)
            {
                if (IsCheckedForErrors(item))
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
                            List<IDrawObject> lines = PolyLineTool.GetLines(polylinePoints, skipDuplicates: true);
                            lines.ForEach(otherDrawObject =>
                            {
                                otherDrawObject.SetProperties(sourceDrawingObject);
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
                            List<IDrawObject> otherLines = PolyLineTool.GetLines(unitPoints);
                            otherLines.ForEach(otherDrawObject =>
                            {
                                otherDrawObject.SetProperties(sourceDrawingObject);
                            });
                            list.AddRange(otherLines);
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
                UnitPoint[] otherPolylinePoints = sourceDrawingObject.GetPolylinePoints(isAllPoints: true);
                if (otherPolylinePoints.Length == 0)
                {
                    continue;
                }

                if (otherPolylinePoints[0] == otherPolylinePoints[^1])
                {
                    List<UnitPoint> otherUnitPoints = [.. otherPolylinePoints.Take(otherPolylinePoints.Length - 1).Distinct()];
                    otherUnitPoints.Add(otherPolylinePoints[0]);
                    otherPolylinePoints = [.. otherUnitPoints];
                }
                else
                {
                    otherPolylinePoints = [.. otherPolylinePoints.Distinct()];
                }
                List<IDrawObject> secondLines = PolyLineTool.GetLines(otherPolylinePoints);
                secondLines.ForEach(otherDrawObject =>
                {
                    otherDrawObject.SetProperties(sourceDrawingObject);
                });
                list.AddRange(secondLines);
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
                    case Arc3Tool otherArc when otherArc.ObjectType == CommonEnums.EShape.Arc3:
                        {
                            ArcTool arc = ArcTool.GetArc(otherArc.Arc3Param.GetArcParameter());
                            IDrawObject drawObject = ArcHelper.ConvertArcToCurve(arc, keepId: true);
                            drawObject.ShapeParam.OriginalDrawing = item;
                            list.Add(drawObject);
                            break;
                        }
                    case ArcTool secondArc when secondArc.ObjectType == CommonEnums.EShape.Arc:
                        {
                            IDrawObject drawObject = ArcHelper.ConvertArcToCurve(secondArc, keepId: true);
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

        private static bool IsCheckedForErrors(IDrawObject drawObject)
        {
            return drawObject.IsProductionGeometry && drawObject.OperationMode.Mode == CommonEnums.EOperationMode.Cutting && drawObject.ObjectType is not (CommonEnums.EShape.Text or CommonEnums.EShape.Remnant or CommonEnums.EShape.Dimension or CommonEnums.EShape.Insert
                or CommonEnums.EShape.MText or CommonEnums.EShape.ErrorTool or CommonEnums.EShape.Image);
        }

        private void CheckQuadrant(HashSet<CheckedEdgePair> checkedEdgePairs, double connectTolerance, double intersectTolerance, double overlappingTolerance, double tolerance, Quadrant quadrant)
        {
            if (quadrant.HasChildQuadrants())
            {
                foreach (Quadrant childQuadrant in quadrant.ChildQuadrants)
                {
                    CheckQuadrant(checkedEdgePairs, connectTolerance, intersectTolerance, overlappingTolerance, tolerance, childQuadrant);
                }
                return;
            }
            List<QuadrantDrawingObject> bySize = [.. quadrant.QuadrantDrawingObjects.Values.OrderBy(quadrantDrawingObject => quadrantDrawingObject.DetectErrorData.Perimeter)];
            CheckShapesInPairs(checkedEdgePairs, connectTolerance, intersectTolerance, overlappingTolerance, tolerance, bySize);
        }

        private void CheckShapesInPairs(HashSet<CheckedEdgePair> checkedEdgePairs, double connectTolerance, double intersectTolerance, double overlappingTolerance, double tolerance, List<QuadrantDrawingObject>? quadrantDrawingObjects)
        {
            if (!quadrantDrawingObjects.IsNullOrEmpty())
            {
                int num;
                for (num = 0; num < quadrantDrawingObjects.Count; num++)
                {
                    IsCancellationRequested(ErrorDisplayTaskContext);
                    ErrorDisplayTaskContext.ReportProgress((checkedShapeCount + 1.0) * 100.0 / shapeCount, detectingMessage, detectErrorMessage);
                    QuadrantDrawingObject subject = quadrantDrawingObjects[num];
                    quadrantDrawingObjects.RemoveAt(num);
                    CheckShapeAgainstOthers(checkedEdgePairs, connectTolerance, intersectTolerance, overlappingTolerance, tolerance, subject, quadrantDrawingObjects);
                    num--;
                    checkedShapeCount++;
                }
            }
        }

        private void CheckShapeAgainstOthers(HashSet<CheckedEdgePair> checkedEdgePairs, double connectTolerance, double intersectTolerance, double overlappingTolerance, double tolerance, QuadrantDrawingObject subject, List<QuadrantDrawingObject> quadrantDrawingObjects)
        {
            if (quadrantDrawingObjects.IsNullOrEmpty())
            {
                if (!subject.IsCloseShape)
                {
                    RecordOpenEnds(subject);
                }
                return;
            }
            IntersectionData[] intersectionDatas = new IntersectionData[quadrantDrawingObjects.Count];
            QuadrantPairResult[] pairResults = new QuadrantPairResult[quadrantDrawingObjects.Count];
            _ = Parallel.For(0, quadrantDrawingObjects.Count, index =>
            {
                QuadrantDrawingObject quadrantDrawingObject = quadrantDrawingObjects[index];
                IntersectionResultData intersectionResultData = Intersect(tolerance, intersectTolerance, connectTolerance, subject.DrawingObject, quadrantDrawingObject.DrawingObject);
                if (intersectionResultData != null && intersectionResultData.CollisionStatus.Intersection != CollisionStatus.IntersectionStatus.NoIntersection)
                {
                    intersectionDatas[index] = new IntersectionData(intersectionResultData, subject, quadrantDrawingObject);
                }
                if (!subject.IsCloseShape && !quadrantDrawingObject.IsCloseShape)
                {
                    pairResults[index] = new QuadrantPairResult(subject, quadrantDrawingObject, ConnectEndPoints(checkedEdgePairs, connectTolerance, subject, quadrantDrawingObject));
                }
            });
            Dictionary<UnitPoint, List<EdgeIntersection>> lookup = [];
            foreach (QuadrantPairResult @class in pairResults)
            {
                if (@class != null && @class.ConnectedPointIndex != 0)
                {
                    AddSharedIntersection(lookup, @class, @class.ConnectedPoint());
                }
            }
            bool flag = false;
            for (int intersectionIndex = 0; intersectionIndex < intersectionDatas.Length; intersectionIndex++)
            {
                flag = false;
                IntersectionData intersectionData = intersectionDatas[intersectionIndex];
                if (intersectionData == null)
                {
                    continue;
                }
                if (AreComparableTypes(intersectionData.TargetQuadrantDrawingObject.ObjectType, intersectionData.IntersectingQuadrantDrawingObject.ObjectType))
                {
                    for (int pointIndex = 0; pointIndex < intersectionData.TargetQuadrantDrawingObject.DetectErrorData.PolyPointsToCheck.Count; pointIndex++)
                    {
                        if (pointIndex == 0)
                        {
                            flag = CheckFullOverlap(overlappingTolerance, intersectionData.TargetQuadrantDrawingObject, intersectionData.IntersectingQuadrantDrawingObject, intersectionData.TargetQuadrantDrawingObject.DetectErrorData.PolyPointsToCheck);
                        }
                        if (!flag)
                        {
                            flag = CheckPartialOverlap(tolerance, intersectionData.TargetQuadrantDrawingObject, intersectionData.IntersectingQuadrantDrawingObject, intersectionData.TargetQuadrantDrawingObject.DetectErrorData.PolyPointsToCheck[pointIndex]);
                        }
                        if (flag)
                        {
                            break;
                        }
                    }
                }
                if (!flag)
                {
                    RecordCrossings(intersectTolerance, intersectionData);
                }
            }
            if (!subject.IsCloseShape)
            {
                RecordOpenEnds(subject);
            }
            if (!subject.IsCloseShape)
            {
                RecordSharedIntersections(lookup);
            }
        }

        private void RecordSharedIntersections(Dictionary<UnitPoint, List<EdgeIntersection>> intersectionsByPoint)
        {
            if (intersectionsByPoint.IsNullOrEmpty())
            {
                return;
            }
            foreach (KeyValuePair<UnitPoint, List<EdgeIntersection>> item in intersectionsByPoint)
            {
                if (item.Value.Count < 2)
                {
                    continue;
                }
                foreach (EdgeIntersection edgeIntersection in item.Value)
                {
                    EdgePairKey @class = GetPairKey(edgeIntersection.First, edgeIntersection.Second);
                    if (IsNewPairError(@class.Key) && (!@class.HasReverse || IsNewPairError(@class.ReverseKey)))
                    {
                        (intersectionErrors ?? throw new UnreachableException("intersectionErrors has no value.")).Add(@class.Key, new IntersectionErrorToolData(edgeIntersection.First.DrawingObject, edgeIntersection.Second.DrawingObject, edgeIntersection.First.DetectErrorData.ConnectionData, edgeIntersection.Second.DetectErrorData.ConnectionData, [edgeIntersection.Point], isMultipleConnectionError: true));
                        continue;
                    }
                    return;
                }
            }
        }

        private static void AddSharedIntersection(Dictionary<UnitPoint, List<EdgeIntersection>> intersectionsByPoint, QuadrantPairResult pairResults, UnitPoint unitPoint)
        {
            if (!intersectionsByPoint.TryGetValue(unitPoint, out List<EdgeIntersection>? value))
            {
                value = [];
                intersectionsByPoint.Add(unitPoint, value);
            }
            value.Add(new EdgeIntersection(pairResults.First, pairResults.Second, unitPoint));
        }

        private static bool AreComparableTypes(CommonEnums.EShape firstEShape, CommonEnums.EShape secondEShape)
        {
            return firstEShape == secondEShape || (firstEShape == CommonEnums.EShape.Circle && secondEShape == CommonEnums.EShape.Curve) || (firstEShape == CommonEnums.EShape.Curve && secondEShape == CommonEnums.EShape.Circle);
        }

        private void RecordOpenEnds(QuadrantDrawingObject quadrantDrawingObject)
        {
            UpdateConnectionData(quadrantDrawingObject);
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
                RecordOpenEndErrors(quadrantDrawingObject, dictionary);
            }
        }

        private void RecordOpenEndErrors(QuadrantDrawingObject quadrantDrawingObject, Dictionary<CommonEnums.DisConnectedPoint, UnitPoint> intersectionsByPoint)
        {
            if (intersectionsByPoint.IsNullOrEmpty())
            {
                return;
            }
            foreach (KeyValuePair<string, OverlapErrorToolData> item in overlapErrors ?? throw new UnreachableException("overlapErrors has no value."))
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
            List<IntersectionErrorToolData> list = [.. (intersectionErrors ?? throw new UnreachableException("intersectionErrors has no value.")).Values.Where(intersectionErrorToolData => intersectionErrorToolData.ShapesToCheck.Contains(quadrantDrawingObject.DrawingObject))];
            foreach (IntersectionErrorToolData otherIntersectionErrorToolData in list)
            {
                foreach (UnitPoint intersectionPoint in otherIntersectionErrorToolData.IntersectionPoints)
                {
                    for (int num = 0; num < intersectionsByPoint.Count; num++)
                    {
                        KeyValuePair<CommonEnums.DisConnectedPoint, UnitPoint> keyValuePair = intersectionsByPoint.ElementAt(num);
                        if (keyValuePair.Value.EqualsInPrecision4(intersectionPoint))
                        {
                            _ = intersectionsByPoint.Remove(keyValuePair.Key);
                            if (intersectionsByPoint.Count != 0)
                            {
                                break;
                            }
                            return;
                        }
                    }
                }
            }
            if (IsNewConnectionError(quadrantDrawingObject.Id))
            {
                Dictionary<CommonEnums.DisConnectedPoint, ConnectionErrorToolData> dictionary = [];
                foreach (KeyValuePair<CommonEnums.DisConnectedPoint, UnitPoint> intersectionEntry in intersectionsByPoint)
                {
                    dictionary.Add(intersectionEntry.Key, new ConnectionErrorToolData(intersectionEntry.Key, intersectionEntry.Value, quadrantDrawingObject.DrawingObject, quadrantDrawingObject.DetectErrorData.ConnectionData.ConnectionStatus));
                }
                (connectionErrors ?? throw new UnreachableException("connectionErrors has no value.")).Add(quadrantDrawingObject.Id, dictionary);
                if (!quadrantDrawingObject.DetectErrorData.ConnectionData.IsDataCollected)
                {
                    quadrantDrawingObject.DetectErrorData.ConnectionData.IsDataCollected = dictionary.Keys.Distinct().Count() == 2;
                }
                return;
            }
            Dictionary<CommonEnums.DisConnectedPoint, ConnectionErrorToolData> existingErrors = (connectionErrors ?? throw new UnreachableException("connectionErrors has no value."))[quadrantDrawingObject.Id];
            if (existingErrors == null)
            {
                return;
            }
            foreach (KeyValuePair<CommonEnums.DisConnectedPoint, UnitPoint> newEntry in intersectionsByPoint)
            {
                if (!existingErrors.ContainsKey(newEntry.Key))
                {
                    existingErrors.Add(newEntry.Key, new ConnectionErrorToolData(newEntry.Key, newEntry.Value, quadrantDrawingObject.DrawingObject, quadrantDrawingObject.DetectErrorData.ConnectionData.ConnectionStatus));
                }
            }
            if (!quadrantDrawingObject.DetectErrorData.ConnectionData.IsDataCollected)
            {
                quadrantDrawingObject.DetectErrorData.ConnectionData.IsDataCollected = existingErrors.Keys.Distinct().Count() == 2;
            }
        }

        private static List<MultipleParentErrorToolData>? FindMultipleParents(List<CloseShapeTool>? closeShapes)
        {
            if (closeShapes.IsNullOrEmpty())
            {
                return null;
            }
            List<CloseShapeTool> list = [.. closeShapes.OrderBy(contour => contour.Area())];
            for (int num = 0; num < list.Count; num++)
            {
                for (int index = num + 1; index < list.Count; index++)
                {
                    _ = list[index].IsIntersectWithAndSetParent(list[num]);
                }
            }
            List<CloseShapeTool> otherCloseShapes = [.. list.Where(otherContour => otherContour.mlstParentObjects.Count > 1)];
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

        private void UpdateConnectionData(QuadrantDrawingObject quadrantDrawingObject)
        {
            string id = quadrantDrawingObject.Id;
            if (string.IsNullOrEmpty(id) || !(connectionErrors ?? throw new UnreachableException("connectionErrors has no value.")).ContainsKey(id))
            {
                return;
            }
            QuadrantDrawingObjectConnectionData connectionData = quadrantDrawingObject.DetectErrorData.ConnectionData;
            if (connectionData.ConnectionStatus.IsConnected)
            {
                _ = connectionErrors.Remove(id);
                return;
            }
            Dictionary<CommonEnums.DisConnectedPoint, ConnectionErrorToolData> dictionary = connectionErrors[id];
            if (connectionData.ConnectionStatus.IsFirstPointConnected && dictionary.ContainsKey(CommonEnums.DisConnectedPoint.FirstPoint))
            {
                _ = dictionary.Remove(CommonEnums.DisConnectedPoint.FirstPoint);
            }
            if (connectionData.ConnectionStatus.IsLastPointConnected && dictionary.ContainsKey(CommonEnums.DisConnectedPoint.LastPoint))
            {
                _ = dictionary.Remove(CommonEnums.DisConnectedPoint.LastPoint);
            }
        }

        private void RecordCrossings(double connectTolerance, IntersectionData intersectionData)
        {
            if (intersectionData.IntersectionResultData == null || intersectionData.IntersectionResultData.IntersectionPoints.IsNullOrEmpty())
            {
                return;
            }
            IDrawObject drawingObject = intersectionData.TargetQuadrantDrawingObject.DrawingObject;
            UnitPoint unitPoint = drawingObject.ShapeParam.Points.First();
            UnitPoint otherUnitPoint = drawingObject.ShapeParam.Points.Last();
            IDrawObject otherDrawingObject = intersectionData.IntersectingQuadrantDrawingObject.DrawingObject;
            UnitPoint thirdUnitPoint = otherDrawingObject.ShapeParam.Points.First();
            UnitPoint fourthUnitPoint = otherDrawingObject.ShapeParam.Points.Last();
            List<UnitPoint> intersectionPoints = intersectionData.IntersectionResultData.IntersectionPoints;
            List<UnitPoint> list = [];
            for (int i = 0; i < intersectionPoints.Count; i++)
            {
                UnitPoint item = intersectionPoints[i];
                if (!item.IsEmpty && ((!unitPoint.IsConnected(item, connectTolerance) && !otherUnitPoint.IsConnected(item, connectTolerance)) || (!thirdUnitPoint.IsConnected(item, connectTolerance) && !fourthUnitPoint.IsConnected(item, connectTolerance))))
                {
                    list.Add(item);
                }
            }
            if (!list.IsNullOrEmpty())
            {
                EdgePairKey @class = GetPairKey(intersectionData.TargetQuadrantDrawingObject, intersectionData.IntersectingQuadrantDrawingObject);
                if (IsNewPairError(@class.Key) && (!@class.HasReverse || IsNewPairError(@class.ReverseKey)))
                {
                    (intersectionErrors ?? throw new UnreachableException("intersectionErrors has no value.")).Add(@class.Key, new IntersectionErrorToolData(drawingObject, otherDrawingObject, intersectionData.TargetQuadrantDrawingObject.DetectErrorData.ConnectionData, intersectionData.IntersectingQuadrantDrawingObject.DetectErrorData.ConnectionData, list));
                }
            }
        }

        private bool CheckFullOverlap(double overlappingTolerance, QuadrantDrawingObject firstQuadrantDrawingObject, QuadrantDrawingObject secondQuadrantDrawingObject, List<UnitPoint> unitPoints)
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
                if (HaveSameEndPoints(overlappingTolerance, unitPoints, secondQuadrantDrawingObject))
                {
                    return true;
                }
                UnitPoint empty = (firstQuadrantDrawingObject.ObjectType != CommonEnums.EShape.Curve) ? LineHelper.LineMidpointWhole(unitPoints.First(), unitPoints.Last()) : ((CurveParameter)firstQuadrantDrawingObject.DrawingObject.ShapeParam).ArcCenter;
                if (!ShapeHelper.IsPointOnGeometry(secondQuadrantDrawingObject.DrawingObject, empty, tolerance))
                {
                    return false;
                }
                EdgePairKey @class = GetPairKey(firstQuadrantDrawingObject, secondQuadrantDrawingObject);
                if (!IsNewPairError(@class.Key))
                {
                    return true;
                }
                if (@class.HasReverse && !IsNewPairError(@class.ReverseKey))
                {
                    return true;
                }
                (overlapErrors ?? throw new UnreachableException("overlapErrors has no value.")).Add(@class.Key, new OverlapErrorToolData(isFullOverlap: true, empty, secondQuadrantDrawingObject.DrawingObject, firstQuadrantDrawingObject.DrawingObject));
                return true;
            }
            return false;
        }

        private bool CheckPartialOverlap(double tolerance, QuadrantDrawingObject firstQuadrantDrawingObject, QuadrantDrawingObject secondQuadrantDrawingObject, UnitPoint point)
        {
            if (!secondQuadrantDrawingObject.DetectErrorData.Points.First().EqualsInPrecision(point, 1.0) && !secondQuadrantDrawingObject.DetectErrorData.Points.Last().EqualsInPrecision(point, 1.0))
            {
                if (!ShapeHelper.IsPointOnGeometry(secondQuadrantDrawingObject.DrawingObject, point, tolerance))
                {
                    return false;
                }
                if (!(secondQuadrantDrawingObject.PolyPoints ?? throw new UnreachableException("PolyPoints has no value.")).Any(unitPoint => ShapeHelper.IsPointOnGeometry(firstQuadrantDrawingObject.DrawingObject, unitPoint, tolerance)))
                {
                    return false;
                }
                EdgePairKey @class = GetPairKey(firstQuadrantDrawingObject, secondQuadrantDrawingObject);
                if (!IsNewPairError(@class.Key))
                {
                    return true;
                }
                if (@class.HasReverse && !IsNewPairError(@class.ReverseKey))
                {
                    return true;
                }
                (overlapErrors ?? throw new UnreachableException("overlapErrors has no value.")).Add(@class.Key, new OverlapErrorToolData(isFullOverlap: false, point, firstQuadrantDrawingObject.DrawingObject, secondQuadrantDrawingObject.DrawingObject));
                return true;
            }
            return false;
        }

        private static int ConnectEndPoints(HashSet<CheckedEdgePair> checkedEdgePairs, double connectTolerance, QuadrantDrawingObject firstQuadrantDrawingObject, QuadrantDrawingObject secondQuadrantDrawingObject)
        {
            List<UnitPoint> polyPointsToCheck = firstQuadrantDrawingObject.DetectErrorData.PolyPointsToCheck;
            List<UnitPoint> otherPolyPointsToCheck = secondQuadrantDrawingObject.DetectErrorData.PolyPointsToCheck;
            if (!polyPointsToCheck.IsNullOrEmpty() && !otherPolyPointsToCheck.IsNullOrEmpty())
            {
                CheckedEdgePair item = new(firstQuadrantDrawingObject.DrawingObject, secondQuadrantDrawingObject.DrawingObject);
                lock (checkedEdgePairsLock)
                {
                    if (!checkedEdgePairs.Contains(item))
                    {
                        _ = checkedEdgePairs.Add(item);
                    }
                }
                UnitPoint unitPoint = polyPointsToCheck.First();
                UnitPoint otherUnitPoint = polyPointsToCheck.Last();
                UnitPoint thirdUnitPoint = otherPolyPointsToCheck.First();
                UnitPoint fourthUnitPoint = otherPolyPointsToCheck.Last();
                int result = 0;
                if (unitPoint.IsConnected(thirdUnitPoint, connectTolerance))
                {
                    firstQuadrantDrawingObject.DetectErrorData.ConnectionData.ConnectionStatus.IsFirstPointConnected = true;
                    secondQuadrantDrawingObject.DetectErrorData.ConnectionData.ConnectionStatus.IsFirstPointConnected = true;
                    result = 1;
                }
                if (unitPoint.IsConnected(fourthUnitPoint, connectTolerance))
                {
                    firstQuadrantDrawingObject.DetectErrorData.ConnectionData.ConnectionStatus.IsFirstPointConnected = true;
                    secondQuadrantDrawingObject.DetectErrorData.ConnectionData.ConnectionStatus.IsLastPointConnected = true;
                    result = 1;
                }
                if (otherUnitPoint.IsConnected(thirdUnitPoint, connectTolerance))
                {
                    firstQuadrantDrawingObject.DetectErrorData.ConnectionData.ConnectionStatus.IsLastPointConnected = true;
                    secondQuadrantDrawingObject.DetectErrorData.ConnectionData.ConnectionStatus.IsFirstPointConnected = true;
                    result = 2;
                }
                if (otherUnitPoint.IsConnected(fourthUnitPoint, connectTolerance))
                {
                    firstQuadrantDrawingObject.DetectErrorData.ConnectionData.ConnectionStatus.IsLastPointConnected = true;
                    secondQuadrantDrawingObject.DetectErrorData.ConnectionData.ConnectionStatus.IsLastPointConnected = true;
                    result = 2;
                }
                return result;
            }
            return 0;
        }

        private static bool HaveSameEndPoints(double overlappingTolerance, List<UnitPoint> unitPoints, QuadrantDrawingObject quadrantDrawingObject)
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

        private bool IsNewPairError(string key)
        {
            return !string.IsNullOrEmpty(key) && (overlapErrors.IsNullOrEmpty() || !overlapErrors.ContainsKey(key)) && (intersectionErrors.IsNullOrEmpty() || !intersectionErrors.ContainsKey(key));
        }

        private bool IsNewConnectionError(string key)
        {
            return !string.IsNullOrEmpty(key) && (connectionErrors.IsNullOrEmpty() || !connectionErrors.ContainsKey(key));
        }

        private static EdgePairKey GetPairKey(QuadrantDrawingObject firstQuadrantDrawingObject, QuadrantDrawingObject secondQuadrantDrawingObject)
        {
            string id = firstQuadrantDrawingObject.Id;
            string id2 = secondQuadrantDrawingObject.Id;
            return firstQuadrantDrawingObject.DetectErrorData.Perimeter.EqualsInPrecision4(secondQuadrantDrawingObject.DetectErrorData.Perimeter)
                ? new EdgePairKey($"{id}|{id2}", $"{id2}|{id}")
                : firstQuadrantDrawingObject.DetectErrorData.Perimeter.LessThanInP4(secondQuadrantDrawingObject.DetectErrorData.Perimeter)
                ? new EdgePairKey($"{id}|{id2}")
                : new EdgePairKey($"{id2}|{id}");
        }

        private bool HasErrors()
        {
            return (overlapErrors ?? throw new UnreachableException("overlapErrors has no value.")).Count > 0 || (intersectionErrors ?? throw new UnreachableException("intersectionErrors has no value.")).Count > 0 || (connectionErrors ?? throw new UnreachableException("connectionErrors has no value.")).Count > 0;
        }

        private List<OverlapErrorTool> CreateOverlapErrors()
        {
            List<OverlapErrorTool> list = [];
            if (overlapErrors.IsNullOrEmpty())
            {
                return list;
            }
            foreach (KeyValuePair<string, OverlapErrorToolData> item in overlapErrors)
            {
                IsCancellationRequested(ErrorDisplayTaskContext);
                ErrorDisplayTaskContext.ReportProgress((checkedShapeCount + 1.0) * 100.0 / shapeCount, finalizingMessage, detectErrorMessage);
                IReadOnlyList<OverlapErrorTool>? overlapErrors = ErrorToolFactory.CreateOverlappingErrorToolV7(item.Value);
                if (!overlapErrors.IsNullOrEmpty())
                {
                    list.AddRange(overlapErrors);
                }
                checkedShapeCount++;
            }
            overlapErrors = null;
            return list;
        }

        private List<IntersectionErrorTool> CreateIntersectionErrors()
        {
            List<IntersectionErrorTool> list = [];
            if (intersectionErrors.IsNullOrEmpty())
            {
                return list;
            }
            foreach (KeyValuePair<string, IntersectionErrorToolData> item in intersectionErrors)
            {
                IsCancellationRequested(ErrorDisplayTaskContext);
                ErrorDisplayTaskContext.ReportProgress((checkedShapeCount + 1.0) * 100.0 / shapeCount, finalizingMessage, detectErrorMessage);
                IReadOnlyList<IntersectionErrorTool> intersectionErrors = ErrorToolFactory.CreateIntersectionErrorToolsV7(item.Value);
                list.AddRange(intersectionErrors);
                checkedShapeCount++;
            }
            intersectionErrors = null;
            return list;
        }

        private List<ConnectionErrorTool> CreateConnectionErrors()
        {
            List<ConnectionErrorTool> list = [];
            if (connectionErrors.IsNullOrEmpty())
            {
                return list;
            }
            foreach (KeyValuePair<string, Dictionary<CommonEnums.DisConnectedPoint, ConnectionErrorToolData>> item in connectionErrors)
            {
                foreach (KeyValuePair<CommonEnums.DisConnectedPoint, ConnectionErrorToolData> errorEntry in item.Value)
                {
                    IsCancellationRequested(ErrorDisplayTaskContext);
                    ErrorDisplayTaskContext.ReportProgress((checkedShapeCount + 1.0) * 100.0 / shapeCount, finalizingMessage, detectErrorMessage);
                    IReadOnlyList<ConnectionErrorTool>? connectionErrors = ErrorToolFactory.CreateConnectionErrorToolV7(errorEntry.Value);
                    if (connectionErrors != null)
                    {
                        list.AddRange(connectionErrors);
                    }
                    checkedShapeCount++;
                }
            }
            connectionErrors = null;
            return list;
        }

        private void ClearErrorData()
        {
            overlapErrors = null;
            intersectionErrors = null;
            connectionErrors = null;
        }

        private static IntersectionResultData Intersect(double firstTolerance, double tolerance, double connectTolerance, IDrawObject firstDrawObject, IDrawObject secondDrawObject)
        {
            if (firstDrawObject is LineTool line)
            {
                if (secondDrawObject is LineTool otherLine)
                {
                    return IntersectLines(firstTolerance, tolerance, line, otherLine);
                }
                if (secondDrawObject is CurveTool curve)
                {
                    return IntersectLineCurve(tolerance, line, curve);
                }
                if (secondDrawObject is CircleTool circle)
                {
                    return IntersectLineCircle(line, circle);
                }
                if (secondDrawObject is EllipseTool ellipse)
                {
                    return IntersectLineEllipse(line, ellipse);
                }
            }
            else if (firstDrawObject is CurveTool otherCurve)
            {
                if (secondDrawObject is CurveTool secondCurve)
                {
                    return IntersectCurves(tolerance, connectTolerance, otherCurve, secondCurve);
                }
                if (secondDrawObject is LineTool secondLine)
                {
                    return IntersectLineCurve(tolerance, secondLine, otherCurve);
                }
                if (secondDrawObject is CircleTool otherCircle)
                {
                    return IntersectCurveCircle(tolerance, otherCurve, otherCircle);
                }
            }
            else if (firstDrawObject is CircleTool secondCircle)
            {
                if (secondDrawObject is CircleTool thirdCircle)
                {
                    return IntersectCircles(secondCircle, thirdCircle);
                }
                if (secondDrawObject is LineTool thirdLine)
                {
                    return IntersectLineCircle(thirdLine, secondCircle);
                }
                if (secondDrawObject is CurveTool thirdCurve)
                {
                    return IntersectCurveCircle(tolerance, thirdCurve, secondCircle);
                }
            }
            else if (firstDrawObject is EllipseTool otherEllipse && secondDrawObject is LineTool fourthLine)
            {
                return IntersectLineEllipse(fourthLine, otherEllipse);
            }
            return NoIntersection();
        }

        private static IntersectionResultData IntersectLines(double firstTolerance, double secondTolerance, LineTool firstLine, LineTool secondLine)
        {
            UnitPoint iP = UnitPoint.Empty;
            if (IntersectionHelper.LineLineIntersection(firstLine.LineParam, secondLine.LineParam, secondTolerance, ref iP) == 0)
            {
                LineParameter lineParam = firstLine.LineParam;
                LineParameter otherLineParam = secondLine.LineParam;
                double num = lineParam.Angle % 180.0;
                double connectTolerance = otherLineParam.Angle % 180.0;
                if (num.EqualsInPrecision(connectTolerance, 0.1))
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
                return NoIntersection();
            }
            return new IntersectionResultData(new CollisionStatus(CollisionStatus.IntersectionStatus.Intersection), [iP]);
        }

        private static IntersectionResultData IntersectLineCurve(double tolerance, LineTool line, CurveTool curve)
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

        private static IntersectionResultData IntersectLineCircle(LineTool line, CircleTool circle)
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

        private static IntersectionResultData IntersectLineEllipse(LineTool line, EllipseTool ellipse)
        {
            return IntersectionHelper.LineEllipseIntersection(line, ellipse, checkForSegmentOnly: true);
        }

        private static IntersectionResultData IntersectCurves(double tolerance, double intersectTolerance, CurveTool firstCurve, CurveTool secondCurve)
        {
            CollisionStatus collisionStatus = new();
            UnitPoint iP = UnitPoint.Empty;
            UnitPoint iP2 = UnitPoint.Empty;
            CurveParameter curveParam = firstCurve.CurveParam;
            CurveParameter otherCurveParam = secondCurve.CurveParam;
            List<UnitPoint> list = [];
            int num = IntersectionHelper.CurveCurveIntersection(curveParam, otherCurveParam, tolerance, ref iP, ref iP2);
            if (num > 0)
            {
                collisionStatus.Intersection = CollisionStatus.IntersectionStatus.Intersection;
                list.Add(iP);
                if (num == 2)
                {
                    list.Add(iP2);
                }
            }
            else if (curveParam.Radius.EqualsInPrecision(otherCurveParam.Radius, 0.01) && curveParam.CenterPoint.IsConnected(otherCurveParam.CenterPoint, intersectTolerance))
            {
                double angleTolerance = 0.1;
                if (ArcHelper.IsAngleOnCurve(secondCurve, curveParam.StartAngle, angleTolerance) && ArcHelper.IsAngleOnCurve(secondCurve, curveParam.EndAngle, angleTolerance))
                {
                    list.Add(curveParam.StartPoint);
                    list.Add(curveParam.EndPoint);
                    collisionStatus.Intersection = CollisionStatus.IntersectionStatus.Intersection;
                }
                else if (ArcHelper.IsAngleOnCurve(firstCurve, otherCurveParam.StartAngle, angleTolerance) && ArcHelper.IsAngleOnCurve(firstCurve, otherCurveParam.EndAngle, angleTolerance))
                {
                    list.Add(otherCurveParam.StartPoint);
                    list.Add(otherCurveParam.EndPoint);
                    collisionStatus.Intersection = CollisionStatus.IntersectionStatus.Intersection;
                }
            }
            return new IntersectionResultData(collisionStatus, list);
        }

        private static IntersectionResultData IntersectCurveCircle(double tolerance, CurveTool curve, CircleTool circle)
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

        private static IntersectionResultData IntersectCircles(CircleTool firstCircle, CircleTool secondCircle)
        {
            CollisionStatus collisionStatus = new();
            double intersectTolerance = 0.0;
            double connectTolerance = 0.0;
            double secondX = 0.0;
            double secondY = 0.0;
            List<UnitPoint> list = [];
            CircleParameter circleParam = firstCircle.CircleParam;
            CircleParameter otherCircleParam = secondCircle.CircleParam;
            int num = CircleHelper.CircleCirlceIntersection(circleParam.CenterPoint.XWhole, circleParam.CenterPoint.YWhole, circleParam.Radius, otherCircleParam.CenterPoint.XWhole, otherCircleParam.CenterPoint.YWhole, otherCircleParam.Radius, ref intersectTolerance, ref connectTolerance, ref secondX, ref secondY);
            if (num > 0)
            {
                collisionStatus.Intersection = CollisionStatus.IntersectionStatus.Intersection;
                list.Add(new UnitPoint(intersectTolerance, connectTolerance));
                if (!intersectTolerance.EqualsInPrecision4(secondX) && !connectTolerance.EqualsInPrecision4(secondY))
                {
                    list.Add(new UnitPoint(secondX, secondY));
                }
            }
            else if (circleParam.CenterPoint.IsEqual(otherCircleParam.CenterPoint) && circleParam.Radius.EqualsInPrecision4(otherCircleParam.Radius))
            {
                collisionStatus.Intersection = CollisionStatus.IntersectionStatus.Intersection;
            }
            return new IntersectionResultData(collisionStatus, list);
        }

        private static IntersectionResultData NoIntersection()
        {
            return new IntersectionResultData(new CollisionStatus(), []);
        }
    }
}
