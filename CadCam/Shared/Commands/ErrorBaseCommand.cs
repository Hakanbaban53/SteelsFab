using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Rendering;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Diagnostics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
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
            [field: CompilerGenerated]
            public IntersectionResultData IntersectionResultData
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            } = intersectionResultData1;

            [field: CompilerGenerated]
            public QuadrantDrawingObject TargetQuadrantDrawingObject
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                private set;
            } = quadrantDrawingObject2;

            [field: CompilerGenerated]
            public QuadrantDrawingObject IntersectingQuadrantDrawingObject
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                private set;
            } = quadrantDrawingObject3;
        }

        protected class ErrorTools
        {
            [field: CompilerGenerated]
            public List<IntersectionErrorTool> IntersectionErrorTools
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            public List<OverlapErrorTool> OverlapErrorTools
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            public List<ConnectionErrorTool> ConnectionErrorTools
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            public List<MultipleParentErrorTool> MultipleParentErrorTools
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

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
            [field: CompilerGenerated]
            public bool IsPassed
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            public bool IsCloseShapeTestPassed
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            public bool IsCamShapeTestPassed
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            public ErrorTools ErrorTools
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            public List<List<IShapeParameter>>? SelftIntersectingObjects
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            public DetectErrorResult()
            {
                ErrorTools = new ErrorTools();
            }
        }

        private class CheckedEdgePair(IDrawObject idrawObject_2, IDrawObject idrawObject_3)
        {
            [field: CompilerGenerated]
            public IDrawObject IDrawObject_0
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            } = idrawObject_2;

            [field: CompilerGenerated]
            public IDrawObject IDrawObject_1
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            } = idrawObject_3;
        }

        private class EdgeIntersection
        {
            [CompilerGenerated]
            private UnitPoint unitPoint_0;

            [field: CompilerGenerated]
            public QuadrantDrawingObject QuadrantDrawingObject_0
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            public QuadrantDrawingObject QuadrantDrawingObject_1
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            public UnitPoint UnitPoint_0
            {
                [CompilerGenerated]
                get => unitPoint_0; [CompilerGenerated]
                set => unitPoint_0 = value;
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
            [field: CompilerGenerated]
            public QuadrantDrawingObject QuadrantDrawingObject_0
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            } = quadrantDrawingObject_2;

            [field: CompilerGenerated]
            public QuadrantDrawingObject QuadrantDrawingObject_1
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            } = quadrantDrawingObject_3;

            [field: CompilerGenerated]
            public int Int32_0
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            } = int_1;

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

        protected DetectErrorResult GetErrorTools(double double2, IReadOnlyList<IDrawObject> list0, double? connectionTolerance = null)
        {
            DetectErrorResult detectErrorResult = new();
            double toleranceValue = connectionTolerance ?? _Tolerance;
            double double_3 = toleranceValue;
            double double_4 = toleranceValue;
            double double_5 = double2 * CommonConstants.MMScan;
            List<QuadrantDrawingObject>? list = QuadrantDrawingObjectHelper.ConvertDrawingObjectsToQuadrantDrawingObjects(CommonEnums.QuadrantWiseOperationType.DetectError, list0);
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
            Method3(hashSet_, double_4, double_3, double2, double_5, quadrant);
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
                List<QuadrantDrawingObject>? list2 = QuadrantDrawingObjectHelper.ConvertDrawingObjectsToQuadrantDrawingObjects(CommonEnums.QuadrantWiseOperationType.CreateCloseShape, list0);
                if (list2.IsNullOrEmpty())
                {
                    return detectErrorResult;
                }
                QuadrantMatrix? quadrantMatrix = QuadrantMatrixHelper.DistributeDrawingObjects(list2);
                if (quadrantMatrix == null)
                {
                    return detectErrorResult;
                }
                ContourChainBuilder closeShapeHelperV = new();
                CloseShapeTestResult closeShapeTestResult = closeShapeHelperV.IsCloseShape(toleranceValue, quadrantMatrix);
                if (closeShapeTestResult.IsPassed)
                {
                    List<MultipleParentErrorToolData>? list3 = Method11(closeShapeTestResult.CloseShapes);
                    if (list3.IsNullOrEmpty())
                    {
                        detectErrorResult.IsCloseShapeTestPassed = true;
                        CAMShapeTool cAMShapeTool = new(closeShapeTestResult.CloseShapes, MarkingHelper.GetMarkingShapes([.. list0]), OpenShapeHelper.GetOpenShapes([.. list0]), null, bool0: true);
                        if (cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer != null)
                        {
                            detectErrorResult.IsCamShapeTestPassed = true;
                            detectErrorResult.IsPassed = true;
                        }
                    }
                    else
                    {
                        foreach (MultipleParentErrorToolData item in list3)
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

        protected static IReadOnlyList<IDrawObject> ExplodeDrawingObjects(IReadOnlyList<IDrawObject> list0)
        {
            List<IDrawObject> list = [];
            ArgumentNullException.ThrowIfNull(list0);
            foreach (IDrawObject idrawObject_0 in list0)
            {
                switch (idrawObject_0.ObjectType)
                {
                    case CommonEnums.EShape.Rectangle:
                        {
                            UnitPoint[] polylinePoints = idrawObject_0.GetPolylinePoints(isAllPoints: true);
                            List<IDrawObject> lines = PolyLineTool.GetLines(polylinePoints, bool0: true);
                            lines.ForEach(drawObject2 =>
                            {
                                drawObject2.SetProperties(idrawObject_0);
                            });
                            list.AddRange(lines);
                            continue;
                        }
                    case CommonEnums.EShape.PolyLine:
                        {
                            UnitPoint[] points = ((PolyLineTool)idrawObject_0).PolyLineParam.Points;
                            for (int num = 0; num < points.Length - 1; num++)
                            {
                                IDrawObject drawObject = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(points[num], points[num + 1]));
                                drawObject.SetProperties(idrawObject_0);
                                list.Add(drawObject);
                            }
                            continue;
                        }
                    case CommonEnums.EShape.Polygon:
                        {
                            List<UnitPoint> list2 = [.. idrawObject_0.GetPolylinePoints(isAllPoints: true)];
                            list2.Add(new UnitPoint(list2[0]));
                            List<IDrawObject> lines2 = PolyLineTool.GetLines(list2);
                            lines2.ForEach(drawObject2 =>
                            {
                                drawObject2.SetProperties(idrawObject_0);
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
                        list.Add(idrawObject_0);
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
                UnitPoint[] polylinePoints2 = idrawObject_0.GetPolylinePoints(isAllPoints: true);
                if (polylinePoints2.Length == 0)
                {
                    continue;
                }

                if (polylinePoints2[0] == polylinePoints2[^1])
                {
                    List<UnitPoint> list3 = [.. polylinePoints2.Take(polylinePoints2.Length - 1).Distinct()];
                    list3.Add(polylinePoints2[0]);
                    polylinePoints2 = [.. list3];
                }
                else
                {
                    polylinePoints2 = [.. polylinePoints2.Distinct()];
                }
                List<IDrawObject> lines3 = PolyLineTool.GetLines(polylinePoints2);
                lines3.ForEach(drawObject2 =>
                {
                    drawObject2.SetProperties(idrawObject_0);
                });
                list.AddRange(lines3);
            }
            return list;
        }

        protected static List<IDrawObject> ConvertArcsToCurves(IReadOnlyList<IDrawObject> list0)
        {
            List<IDrawObject> list = [];
            ArgumentNullException.ThrowIfNull(list0);
            foreach (IDrawObject item in list0)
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

        protected void AddErrorToolsToCanvas(IReadOnlyList<IDrawObject> list0)
        {
            ArgumentNullException.ThrowIfNull(list0);
            foreach (IDrawObject item in list0)
            {
                item.IsSelected = false;
            }
            CurrentCanvas.DataModel.AddObjects(CurrentCanvas.DataModel.BackgroundLayer, list0);
            CurrentCanvas.DataModel.RemoveFromSelectedObjectList(list0);
        }

        protected void DeleteErrorToolsFromCanvas(IReadOnlyList<ContourErrorTool> list0)
        {
            CurrentCanvas.DataModel.DeleteObjects(CurrentCanvas.DataModel.BackgroundLayer, list0);
        }

        private static bool Method2(IDrawObject idrawObject_0)
        {
            return idrawObject_0.IsProductionGeometry && idrawObject_0.OperationMode.Mode == CommonEnums.EOperationMode.Cutting && idrawObject_0.ObjectType is not (CommonEnums.EShape.Text or CommonEnums.EShape.Remnant or CommonEnums.EShape.Dimension or CommonEnums.EShape.Insert
                or CommonEnums.EShape.MText or CommonEnums.EShape.ErrorTool or CommonEnums.EShape.Image);
        }

        private void Method3(HashSet<CheckedEdgePair> hashSet_0, double double_2, double double_3, double double_4, double double_5, Quadrant quadrant_0)
        {
            if (quadrant_0.HasChildQuadrants())
            {
                foreach (Quadrant childQuadrant in quadrant_0.ChildQuadrants)
                {
                    Method3(hashSet_0, double_2, double_3, double_4, double_5, childQuadrant);
                }
                return;
            }
            List<QuadrantDrawingObject> list_ = [.. quadrant_0.QuadrantDrawingObjects.Values.OrderBy(quadrantDrawingObject_0 => quadrantDrawingObject_0.DetectErrorData.Perimeter)];
            Method4(hashSet_0, double_2, double_3, double_4, double_5, list_);
        }

        private void Method4(HashSet<CheckedEdgePair> hashSet_0, double double_2, double double_3, double double_4, double double_5, List<QuadrantDrawingObject>? list_0)
        {
            if (!list_0.IsNullOrEmpty())
            {
                int num;
                for (num = 0; num < list_0.Count; num++)
                {
                    IsCancellationRequested(ErrorDisplayTaskContext);
                    ErrorDisplayTaskContext.ReportProgress((double_0 + 1.0) * 100.0 / double_1, string_2, string_1);
                    QuadrantDrawingObject quadrantDrawingObject_ = list_0[num];
                    list_0.RemoveAt(num);
                    Method5(hashSet_0, double_2, double_3, double_4, double_5, quadrantDrawingObject_, list_0);
                    num--;
                    double_0++;
                }
            }
        }

        private void Method5(HashSet<CheckedEdgePair> hashSet_0, double double_2, double double_3, double double_4, double double_5, QuadrantDrawingObject quadrantDrawingObject_0, List<QuadrantDrawingObject> list_0)
        {
            if (list_0.IsNullOrEmpty())
            {
                if (!quadrantDrawingObject_0.IsCloseShape)
                {
                    Method9(quadrantDrawingObject_0);
                }
                return;
            }
            IntersectionData[] intersectionData_0 = new IntersectionData[list_0.Count];
            QuadrantPairResult[] class984_0 = new QuadrantPairResult[list_0.Count];
            _ = Parallel.For(0, list_0.Count, int_0 =>
            {
                QuadrantDrawingObject quadrantDrawingObject = list_0[int_0];
                IntersectionResultData intersectionResultData = Method29(double_5, double_3, double_2, quadrantDrawingObject_0.DrawingObject, quadrantDrawingObject.DrawingObject);
                if (intersectionResultData != null && intersectionResultData.CollisionStatus.Intersection != CollisionStatus.IntersectionStatus.NoIntersection)
                {
                    intersectionData_0[int_0] = new IntersectionData(intersectionResultData, quadrantDrawingObject_0, quadrantDrawingObject);
                }
                if (!quadrantDrawingObject_0.IsCloseShape && !quadrantDrawingObject.IsCloseShape)
                {
                    class984_0[int_0] = new QuadrantPairResult(quadrantDrawingObject_0, quadrantDrawingObject, Method17(hashSet_0, double_2, quadrantDrawingObject_0, quadrantDrawingObject));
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
            for (int num2 = 0; num2 < intersectionData_0.Length; num2++)
            {
                flag = false;
                IntersectionData intersectionData = intersectionData_0[num2];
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
                            flag = Method15(double_4, intersectionData.TargetQuadrantDrawingObject, intersectionData.IntersectingQuadrantDrawingObject, intersectionData.TargetQuadrantDrawingObject.DetectErrorData.PolyPointsToCheck);
                        }
                        if (!flag)
                        {
                            flag = Method16(double_5, intersectionData.TargetQuadrantDrawingObject, intersectionData.IntersectingQuadrantDrawingObject, intersectionData.TargetQuadrantDrawingObject.DetectErrorData.PolyPointsToCheck[num3]);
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
                foreach (EdgeIntersection item2 in item.Value)
                {
                    EdgePairKey @class = Method22(item2.QuadrantDrawingObject_0, item2.QuadrantDrawingObject_1);
                    if (Method20(@class.String_0) && (!@class.Boolean_0 || Method20(@class.String_1)))
                    {
                        (dictionary_1 ?? throw new UnreachableException("dictionary_1 has no value.")).Add(@class.String_0, new IntersectionErrorToolData(item2.QuadrantDrawingObject_0.DrawingObject, item2.QuadrantDrawingObject_1.DrawingObject, item2.QuadrantDrawingObject_0.DetectErrorData.ConnectionData, item2.QuadrantDrawingObject_1.DetectErrorData.ConnectionData, [item2.UnitPoint_0], bool1: true));
                        continue;
                    }
                    return;
                }
            }
        }

        private static void Method7(Dictionary<UnitPoint, List<EdgeIntersection>> dictionary_3, QuadrantPairResult class984_0, UnitPoint unitPoint_1)
        {
            if (!dictionary_3.TryGetValue(unitPoint_1, out List<EdgeIntersection>? value))
            {
                value = [];
                dictionary_3.Add(unitPoint_1, value);
            }
            value.Add(new EdgeIntersection(class984_0.QuadrantDrawingObject_0, class984_0.QuadrantDrawingObject_1, unitPoint_1));
        }

        private static bool Method8(CommonEnums.EShape eShape_0, CommonEnums.EShape eShape_1)
        {
            return eShape_0 == eShape_1 || (eShape_0 == CommonEnums.EShape.Circle && eShape_1 == CommonEnums.EShape.Curve) || (eShape_0 == CommonEnums.EShape.Curve && eShape_1 == CommonEnums.EShape.Circle);
        }

        private void Method9(QuadrantDrawingObject quadrantDrawingObject_0)
        {
            Method_12(quadrantDrawingObject_0);
            if (!quadrantDrawingObject_0.DetectErrorData.ConnectionData.ConnectionStatus.IsConnected && !quadrantDrawingObject_0.DetectErrorData.ConnectionData.IsDataCollected)
            {
                Dictionary<CommonEnums.DisConnectedPoint, UnitPoint> dictionary = [];
                if (!quadrantDrawingObject_0.DetectErrorData.ConnectionData.ConnectionStatus.IsFirstPointConnected)
                {
                    dictionary.Add(CommonEnums.DisConnectedPoint.FirstPoint, quadrantDrawingObject_0.DetectErrorData.PolyPointsToCheck.First());
                }
                if (!quadrantDrawingObject_0.DetectErrorData.ConnectionData.ConnectionStatus.IsLastPointConnected)
                {
                    dictionary.Add(CommonEnums.DisConnectedPoint.LastPoint, quadrantDrawingObject_0.DetectErrorData.PolyPointsToCheck.Last());
                }
                Method10(quadrantDrawingObject_0, dictionary);
            }
        }

        private void Method10(QuadrantDrawingObject quadrantDrawingObject_0, Dictionary<CommonEnums.DisConnectedPoint, UnitPoint> dictionary_3)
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
                foreach (IDrawObject item2 in item.Value.ShapesToCheck)
                {
                    if (item2 == quadrantDrawingObject_0.DrawingObject)
                    {
                        return;
                    }
                }
            }
            List<IntersectionErrorToolData> list = [.. (dictionary_1 ?? throw new UnreachableException("dictionary_1 has no value.")).Values.Where(intersectionErrorToolData_0 => intersectionErrorToolData_0.ShapesToCheck.Contains(quadrantDrawingObject_0.DrawingObject))];
            foreach (IntersectionErrorToolData item3 in list)
            {
                foreach (UnitPoint intersectionPoint in item3.IntersectionPoints)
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
            if (Method21(quadrantDrawingObject_0.Id))
            {
                Dictionary<CommonEnums.DisConnectedPoint, ConnectionErrorToolData> dictionary = [];
                foreach (KeyValuePair<CommonEnums.DisConnectedPoint, UnitPoint> item4 in dictionary_3)
                {
                    dictionary.Add(item4.Key, new ConnectionErrorToolData(item4.Key, item4.Value, quadrantDrawingObject_0.DrawingObject, quadrantDrawingObject_0.DetectErrorData.ConnectionData.ConnectionStatus));
                }
                (dictionary_2 ?? throw new UnreachableException("dictionary_2 has no value.")).Add(quadrantDrawingObject_0.Id, dictionary);
                if (!quadrantDrawingObject_0.DetectErrorData.ConnectionData.IsDataCollected)
                {
                    quadrantDrawingObject_0.DetectErrorData.ConnectionData.IsDataCollected = dictionary.Keys.Distinct().Count() == 2;
                }
                return;
            }
            Dictionary<CommonEnums.DisConnectedPoint, ConnectionErrorToolData> dictionary2 = (dictionary_2 ?? throw new UnreachableException("dictionary_2 has no value."))[quadrantDrawingObject_0.Id];
            if (dictionary2 == null)
            {
                return;
            }
            foreach (KeyValuePair<CommonEnums.DisConnectedPoint, UnitPoint> item5 in dictionary_3)
            {
                if (!dictionary2.ContainsKey(item5.Key))
                {
                    dictionary2.Add(item5.Key, new ConnectionErrorToolData(item5.Key, item5.Value, quadrantDrawingObject_0.DrawingObject, quadrantDrawingObject_0.DetectErrorData.ConnectionData.ConnectionStatus));
                }
            }
            if (!quadrantDrawingObject_0.DetectErrorData.ConnectionData.IsDataCollected)
            {
                quadrantDrawingObject_0.DetectErrorData.ConnectionData.IsDataCollected = dictionary2.Keys.Distinct().Count() == 2;
            }
        }

        private static List<MultipleParentErrorToolData>? Method11(List<CloseShapeTool>? list_0)
        {
            if (list_0.IsNullOrEmpty())
            {
                return null;
            }
            List<CloseShapeTool> list = [.. list_0.OrderBy(closeShapeTool_0 => closeShapeTool_0.Area())];
            for (int num = 0; num < list.Count; num++)
            {
                for (int num2 = num + 1; num2 < list.Count; num2++)
                {
                    _ = list[num2].IsIntersectWithAndSetParent(list[num]);
                }
            }
            List<CloseShapeTool> list2 = [.. list.Where(closeShapeTool_0 => closeShapeTool_0.mlstParentObjects.Count > 1)];
            if (list2.IsNullOrEmpty())
            {
                return null;
            }
            List<MultipleParentErrorToolData> list3 = [];
            foreach (CloseShapeTool item in list2)
            {
                list3.Add(new MultipleParentErrorToolData([.. item.CloseShapeParam.DrawingObjects]));
            }
            return list3;
        }

        private void Method_12(QuadrantDrawingObject quadrantDrawingObject_0)
        {
            string id = quadrantDrawingObject_0.Id;
            if (string.IsNullOrEmpty(id) || !(dictionary_2 ?? throw new UnreachableException("dictionary_2 has no value.")).ContainsKey(id))
            {
                return;
            }
            QuadrantDrawingObjectConnectionData connectionData = quadrantDrawingObject_0.DetectErrorData.ConnectionData;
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

        private void Method13(double double_2, IntersectionData intersectionData_0)
        {
            if (intersectionData_0.IntersectionResultData == null || intersectionData_0.IntersectionResultData.IntersectionPoints.IsNullOrEmpty())
            {
                return;
            }
            IDrawObject drawingObject = intersectionData_0.TargetQuadrantDrawingObject.DrawingObject;
            UnitPoint unitPoint = drawingObject.ShapeParam.Points.First();
            UnitPoint unitPoint2 = drawingObject.ShapeParam.Points.Last();
            IDrawObject drawingObject2 = intersectionData_0.IntersectingQuadrantDrawingObject.DrawingObject;
            UnitPoint unitPoint3 = drawingObject2.ShapeParam.Points.First();
            UnitPoint unitPoint4 = drawingObject2.ShapeParam.Points.Last();
            List<UnitPoint> intersectionPoints = intersectionData_0.IntersectionResultData.IntersectionPoints;
            List<UnitPoint> list = [];
            for (int i = 0; i < intersectionPoints.Count; i++)
            {
                UnitPoint item = intersectionPoints[i];
                if (!item.IsEmpty && ((!unitPoint.IsConnected(item, double_2) && !unitPoint2.IsConnected(item, double_2)) || (!unitPoint3.IsConnected(item, double_2) && !unitPoint4.IsConnected(item, double_2))))
                {
                    list.Add(item);
                }
            }
            if (!list.IsNullOrEmpty())
            {
                EdgePairKey @class = Method22(intersectionData_0.TargetQuadrantDrawingObject, intersectionData_0.IntersectingQuadrantDrawingObject);
                if (Method20(@class.String_0) && (!@class.Boolean_0 || Method20(@class.String_1)))
                {
                    (dictionary_1 ?? throw new UnreachableException("dictionary_1 has no value.")).Add(@class.String_0, new IntersectionErrorToolData(drawingObject, drawingObject2, intersectionData_0.TargetQuadrantDrawingObject.DetectErrorData.ConnectionData, intersectionData_0.IntersectingQuadrantDrawingObject.DetectErrorData.ConnectionData, list));
                }
            }
        }

        private bool Method15(double double_2, QuadrantDrawingObject quadrantDrawingObject_0, QuadrantDrawingObject quadrantDrawingObject_1, List<UnitPoint> list_0)
        {
            _ = new List<ErrorTool>();
            double double_3 = 0.001 * CommonConstants.MMScan;
            if (quadrantDrawingObject_0.ObjectType == CommonEnums.EShape.Curve)
            {
                double_3 = 0.1 * CommonConstants.MMScan;
            }
            int num = 0;
            while (true)
            {
                if (num < list_0.Count)
                {
                    if (!ShapeHelper.IsPointOnGeometry(quadrantDrawingObject_1.DrawingObject, list_0[num], double_3))
                    {
                        break;
                    }
                    num++;
                    continue;
                }
                if (Method19(double_2, list_0, quadrantDrawingObject_1))
                {
                    return true;
                }
                UnitPoint empty = (quadrantDrawingObject_0.ObjectType != CommonEnums.EShape.Curve) ? LineHelper.LineMidpointWhole(list_0.First(), list_0.Last()) : ((CurveParameter)quadrantDrawingObject_0.DrawingObject.ShapeParam).ArcCenter;
                if (!ShapeHelper.IsPointOnGeometry(quadrantDrawingObject_1.DrawingObject, empty, double_3))
                {
                    return false;
                }
                EdgePairKey @class = Method22(quadrantDrawingObject_0, quadrantDrawingObject_1);
                if (!Method20(@class.String_0))
                {
                    return true;
                }
                if (@class.Boolean_0 && !Method20(@class.String_1))
                {
                    return true;
                }
                (dictionary_0 ?? throw new UnreachableException("dictionary_0 has no value.")).Add(@class.String_0, new OverlapErrorToolData(bool1: true, empty, quadrantDrawingObject_1.DrawingObject, quadrantDrawingObject_0.DrawingObject));
                return true;
            }
            return false;
        }

        private bool Method16(double double_2, QuadrantDrawingObject quadrantDrawingObject_0, QuadrantDrawingObject quadrantDrawingObject_1, UnitPoint unitPoint_1)
        {
            if (!quadrantDrawingObject_1.DetectErrorData.Points.First().EqualsInPrecision(unitPoint_1, 1.0) && !quadrantDrawingObject_1.DetectErrorData.Points.Last().EqualsInPrecision(unitPoint_1, 1.0))
            {
                if (!ShapeHelper.IsPointOnGeometry(quadrantDrawingObject_1.DrawingObject, unitPoint_1, double_2))
                {
                    return false;
                }
                if (!(quadrantDrawingObject_1.PolyPoints ?? throw new UnreachableException("PolyPoints has no value.")).Any(unitPoint => ShapeHelper.IsPointOnGeometry(quadrantDrawingObject_0.DrawingObject, unitPoint, double_2)))
                {
                    return false;
                }
                EdgePairKey @class = Method22(quadrantDrawingObject_0, quadrantDrawingObject_1);
                if (!Method20(@class.String_0))
                {
                    return true;
                }
                if (@class.Boolean_0 && !Method20(@class.String_1))
                {
                    return true;
                }
                (dictionary_0 ?? throw new UnreachableException("dictionary_0 has no value.")).Add(@class.String_0, new OverlapErrorToolData(bool1: false, unitPoint_1, quadrantDrawingObject_0.DrawingObject, quadrantDrawingObject_1.DrawingObject));
                return true;
            }
            return false;
        }

        private static int Method17(HashSet<CheckedEdgePair> hashSet_0, double double_2, QuadrantDrawingObject quadrantDrawingObject_0, QuadrantDrawingObject quadrantDrawingObject_1)
        {
            List<UnitPoint> polyPointsToCheck = quadrantDrawingObject_0.DetectErrorData.PolyPointsToCheck;
            List<UnitPoint> polyPointsToCheck2 = quadrantDrawingObject_1.DetectErrorData.PolyPointsToCheck;
            if (!polyPointsToCheck.IsNullOrEmpty() && !polyPointsToCheck2.IsNullOrEmpty())
            {
                CheckedEdgePair item = new(quadrantDrawingObject_0.DrawingObject, quadrantDrawingObject_1.DrawingObject);
                lock (object_0)
                {
                    if (!hashSet_0.Contains(item))
                    {
                        _ = hashSet_0.Add(item);
                    }
                }
                UnitPoint unitPoint = polyPointsToCheck.First();
                UnitPoint unitPoint2 = polyPointsToCheck.Last();
                UnitPoint unitPoint3 = polyPointsToCheck2.First();
                UnitPoint unitPoint4 = polyPointsToCheck2.Last();
                int result = 0;
                if (unitPoint.IsConnected(unitPoint3, double_2))
                {
                    quadrantDrawingObject_0.DetectErrorData.ConnectionData.ConnectionStatus.IsFirstPointConnected = true;
                    quadrantDrawingObject_1.DetectErrorData.ConnectionData.ConnectionStatus.IsFirstPointConnected = true;
                    result = 1;
                }
                if (unitPoint.IsConnected(unitPoint4, double_2))
                {
                    quadrantDrawingObject_0.DetectErrorData.ConnectionData.ConnectionStatus.IsFirstPointConnected = true;
                    quadrantDrawingObject_1.DetectErrorData.ConnectionData.ConnectionStatus.IsLastPointConnected = true;
                    result = 1;
                }
                if (unitPoint2.IsConnected(unitPoint3, double_2))
                {
                    quadrantDrawingObject_0.DetectErrorData.ConnectionData.ConnectionStatus.IsLastPointConnected = true;
                    quadrantDrawingObject_1.DetectErrorData.ConnectionData.ConnectionStatus.IsFirstPointConnected = true;
                    result = 2;
                }
                if (unitPoint2.IsConnected(unitPoint4, double_2))
                {
                    quadrantDrawingObject_0.DetectErrorData.ConnectionData.ConnectionStatus.IsLastPointConnected = true;
                    quadrantDrawingObject_1.DetectErrorData.ConnectionData.ConnectionStatus.IsLastPointConnected = true;
                    result = 2;
                }
                return result;
            }
            return 0;
        }

        private static bool Method19(double double_2, List<UnitPoint> list_0, QuadrantDrawingObject quadrantDrawingObject_0)
        {
            CommonEnums.EShape objectType = quadrantDrawingObject_0.ObjectType;
            if (objectType is not CommonEnums.EShape.Circle and not CommonEnums.EShape.Ellipse)
            {
                UnitPoint unitPoint = list_0.First();
                UnitPoint unitPoint2 = list_0.Last();
                UnitPoint unitPoint3 = (quadrantDrawingObject_0.PolyPoints ?? throw new UnreachableException("PolyPoints has no value.")).First();
                UnitPoint unitPoint4 = quadrantDrawingObject_0.PolyPoints.Last();
                return (unitPoint.IsConnected(unitPoint3, double_2) && unitPoint.IsConnected(unitPoint4, double_2)) || (unitPoint2.IsConnected(unitPoint3, double_2) && unitPoint2.IsConnected(unitPoint4, double_2)) || (unitPoint3.IsConnected(unitPoint, double_2) && unitPoint3.IsConnected(unitPoint2, double_2)) || (unitPoint4.IsConnected(unitPoint, double_2) && unitPoint4.IsConnected(unitPoint2, double_2));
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

        private static EdgePairKey Method22(QuadrantDrawingObject quadrantDrawingObject_0, QuadrantDrawingObject quadrantDrawingObject_1)
        {
            string id = quadrantDrawingObject_0.Id;
            string id2 = quadrantDrawingObject_1.Id;
            return quadrantDrawingObject_0.DetectErrorData.Perimeter.EqualsInPrecision4(quadrantDrawingObject_1.DetectErrorData.Perimeter)
                ? new EdgePairKey($"{id}|{id2}", $"{id2}|{id}")
                : quadrantDrawingObject_0.DetectErrorData.Perimeter.LessThanInP4(quadrantDrawingObject_1.DetectErrorData.Perimeter)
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
                IReadOnlyList<OverlapErrorTool>? list2 = ErrorToolFactory.CreateOverlappingErrorToolV7(item.Value);
                if (!list2.IsNullOrEmpty())
                {
                    list.AddRange(list2);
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
                IReadOnlyList<IntersectionErrorTool> list2 = ErrorToolFactory.CreateIntersectionErrorToolsV7(item.Value);
                list.AddRange(list2);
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
                    IReadOnlyList<ConnectionErrorTool>? list2 = ErrorToolFactory.CreateConnectionErrorToolV7(item2.Value);
                    if (list2 != null)
                    {
                        list.AddRange(list2);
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

        private static IntersectionResultData Method29(double double_2, double double_3, double double_4, IDrawObject idrawObject_0, IDrawObject idrawObject_1)
        {
            if (idrawObject_0 is LineTool line)
            {
                if (idrawObject_1 is LineTool line2)
                {
                    return Method30(double_2, double_3, line, line2);
                }
                if (idrawObject_1 is CurveTool curve)
                {
                    return Method31(double_3, line, curve);
                }
                if (idrawObject_1 is CircleTool circle2)
                {
                    return Method32(line, circle2);
                }
                if (idrawObject_1 is EllipseTool ellipse)
                {
                    return Method33(line, ellipse);
                }
            }
            else if (idrawObject_0 is CurveTool curve2)
            {
                if (idrawObject_1 is CurveTool curve3)
                {
                    return Method34(double_3, double_4, curve2, curve3);
                }
                if (idrawObject_1 is LineTool line3)
                {
                    return Method31(double_3, line3, curve2);
                }
                if (idrawObject_1 is CircleTool circle3)
                {
                    return Method35(double_3, curve2, circle3);
                }
            }
            else if (idrawObject_0 is CircleTool circle4)
            {
                if (idrawObject_1 is CircleTool circle5)
                {
                    return Method36(circle4, circle5);
                }
                if (idrawObject_1 is LineTool line4)
                {
                    return Method32(line4, circle4);
                }
                if (idrawObject_1 is CurveTool curve4)
                {
                    return Method35(double_3, curve4, circle4);
                }
            }
            else if (idrawObject_0 is EllipseTool ellipse2 && idrawObject_1 is LineTool line5)
            {
                return Method33(line5, ellipse2);
            }
            return Method37();
        }

        private static IntersectionResultData Method30(double double_2, double double_3, LineTool lineTool_1, LineTool lineTool_2)
        {
            UnitPoint iP = UnitPoint.Empty;
            if (IntersectionHelper.LineLineIntersection(lineTool_1.LineParam, lineTool_2.LineParam, double_3, ref iP) == 0)
            {
                LineParameter lineParam = lineTool_1.LineParam;
                LineParameter lineParam2 = lineTool_2.LineParam;
                double num = lineParam.Angle % 180.0;
                double double_4 = lineParam2.Angle % 180.0;
                if (num.EqualsInPrecision(double_4, 0.1))
                {
                    List<UnitPoint> list = [];
                    if (ShapeHelper.IsPointOnGeometry(lineTool_2, lineParam.StartPoint, double_2))
                    {
                        list.Add(lineParam.StartPoint);
                    }
                    if (ShapeHelper.IsPointOnGeometry(lineTool_2, lineParam.EndPoint, double_2))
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

        private static IntersectionResultData Method31(double double_2, LineTool lineTool_1, CurveTool curveTool_0)
        {
            CollisionStatus collisionStatus = new();
            UnitPoint iP = UnitPoint.Empty;
            UnitPoint iP2 = UnitPoint.Empty;
            List<UnitPoint> list = [];
            int num = IntersectionHelper.CurveLineIntersection(curveTool_0.CurveParam, lineTool_1.LineParam, double_2, ref iP, ref iP2);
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

        private static IntersectionResultData Method32(LineTool lineTool_1, CircleTool circleTool_0)
        {
            CollisionStatus collisionStatus = new();
            UnitPoint iP = UnitPoint.Empty;
            UnitPoint iP2 = UnitPoint.Empty;
            UnitPoint ciP = UnitPoint.Empty;
            UnitPoint ciP2 = UnitPoint.Empty;
            List<UnitPoint> list = [];
            int num = IntersectionHelper.CircleLineIntersection(circleTool_0.CircleParam, lineTool_1.LineParam, ref iP, ref iP2, ref ciP, ref ciP2);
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

        private static IntersectionResultData Method33(LineTool lineTool_1, EllipseTool ellipseTool_0)
        {
            return IntersectionHelper.LineEllipseIntersection(lineTool_1, ellipseTool_0, bool0: true);
        }

        private static IntersectionResultData Method34(double double_2, double double_3, CurveTool curveTool_0, CurveTool curveTool_1)
        {
            CollisionStatus collisionStatus = new();
            UnitPoint iP = UnitPoint.Empty;
            UnitPoint iP2 = UnitPoint.Empty;
            CurveParameter curveParam = curveTool_0.CurveParam;
            CurveParameter curveParam2 = curveTool_1.CurveParam;
            List<UnitPoint> list = [];
            int num = IntersectionHelper.CurveCurveIntersection(curveParam, curveParam2, double_2, ref iP, ref iP2);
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
                if (ArcHelper.IsAngleOnCurve(curveTool_1, curveParam.StartAngle, num2) && ArcHelper.IsAngleOnCurve(curveTool_1, curveParam.EndAngle, num2))
                {
                    list.Add(curveParam.StartPoint);
                    list.Add(curveParam.EndPoint);
                    collisionStatus.Intersection = CollisionStatus.IntersectionStatus.Intersection;
                }
                else if (ArcHelper.IsAngleOnCurve(curveTool_0, curveParam2.StartAngle, num2) && ArcHelper.IsAngleOnCurve(curveTool_0, curveParam2.EndAngle, num2))
                {
                    list.Add(curveParam2.StartPoint);
                    list.Add(curveParam2.EndPoint);
                    collisionStatus.Intersection = CollisionStatus.IntersectionStatus.Intersection;
                }
            }
            return new IntersectionResultData(collisionStatus, list);
        }

        private static IntersectionResultData Method35(double double_2, CurveTool curveTool_0, CircleTool circleTool_0)
        {
            CollisionStatus collisionStatus = new();
            UnitPoint iP = UnitPoint.Empty;
            UnitPoint iP2 = UnitPoint.Empty;
            CurveParameter curveParam = curveTool_0.CurveParam;
            CircleParameter circleParam = circleTool_0.CircleParam;
            List<UnitPoint> list = [];
            int num = IntersectionHelper.CurveCircleIntersection(curveParam, circleParam, double_2, ref iP, ref iP2);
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

        private static IntersectionResultData Method36(CircleTool circleTool_0, CircleTool circleTool_1)
        {
            CollisionStatus collisionStatus = new();
            double double_3 = 0.0;
            double double_4 = 0.0;
            double double_5 = 0.0;
            double double_6 = 0.0;
            List<UnitPoint> list = [];
            CircleParameter circleParam = circleTool_0.CircleParam;
            CircleParameter circleParam2 = circleTool_1.CircleParam;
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
