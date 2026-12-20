using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using NetTopologySuite.Index.Strtree;
using NtsEnvelope = NetTopologySuite.Geometries.Envelope;
using SteelsCAM.CadCam.CAM.Nesting;
using SteelsCAM.CadCam.Rendering;
using SteelsCAM.CadCam.ShapeHelpers;
using System.Threading;

namespace SteelsCAM.CadCam.Command
{
    public class ErrorBaseCommand : BaseCommand
    {
        internal Action<string, string, CommonEnums.MessageBoxIcon> PresentResult { get; set; }

        protected void ShowResult(string text, string title, CommonEnums.MessageBoxIcon icon)
        {
            if (PresentResult != null)
            {
                PresentResult(text, title, icon);
            }
            else
            {
                DialogHelper.ShowMessage(GetParentWindow(), text, title, CommonEnums.MessageBoxButtons.Ok, icon);
            }
        }

        protected class IntersectionData
        {
            [CompilerGenerated]
            private IntersectionResultData intersectionResultData_0;

            [CompilerGenerated]
            private QuadrantDrawingObject quadrantDrawingObject_0;

            [CompilerGenerated]
            private QuadrantDrawingObject quadrantDrawingObject_1;

            public IntersectionResultData IntersectionResultData
            {
                [CompilerGenerated]
                get
                {
                    return intersectionResultData_0;
                }
                [CompilerGenerated]
                set
                {
                    intersectionResultData_0 = value;
                }
            }

            public QuadrantDrawingObject TargetQuadrantDrawingObject
            {
                [CompilerGenerated]
                get
                {
                    return quadrantDrawingObject_0;
                }
                [CompilerGenerated]
                private set
                {
                    quadrantDrawingObject_0 = value;
                }
            }

            public QuadrantDrawingObject IntersectingQuadrantDrawingObject
            {
                [CompilerGenerated]
                get
                {
                    return quadrantDrawingObject_1;
                }
                [CompilerGenerated]
                private set
                {
                    quadrantDrawingObject_1 = value;
                }
            }

            public IntersectionData(IntersectionResultData intersectionResultData_1, QuadrantDrawingObject quadrantDrawingObject_2, QuadrantDrawingObject quadrantDrawingObject_3)
            {
                IntersectionResultData = intersectionResultData_1;
                TargetQuadrantDrawingObject = quadrantDrawingObject_2;
                IntersectingQuadrantDrawingObject = quadrantDrawingObject_3;
            }
        }

        protected class ErrorTools
        {
            [CompilerGenerated]
            private List<IntersectionErrorTool> list_0;

            [CompilerGenerated]
            private List<OverlapErrorTool> list_1;

            [CompilerGenerated]
            private List<ConnectionErrorTool> list_2;

            [CompilerGenerated]
            private List<MultipleParentErrorTool> list_3;

            public List<IntersectionErrorTool> IntersectionErrorTools
            {
                [CompilerGenerated]
                get
                {
                    return list_0;
                }
                [CompilerGenerated]
                set
                {
                    list_0 = value;
                }
            }

            public List<OverlapErrorTool> OverlapErrorTools
            {
                [CompilerGenerated]
                get
                {
                    return list_1;
                }
                [CompilerGenerated]
                set
                {
                    list_1 = value;
                }
            }

            public List<ConnectionErrorTool> ConnectionErrorTools
            {
                [CompilerGenerated]
                get
                {
                    return list_2;
                }
                [CompilerGenerated]
                set
                {
                    list_2 = value;
                }
            }

            public List<MultipleParentErrorTool> MultipleParentErrorTools
            {
                [CompilerGenerated]
                get
                {
                    return list_3;
                }
                [CompilerGenerated]
                set
                {
                    list_3 = value;
                }
            }

            public ErrorTools()
            {
                IntersectionErrorTools = new List<IntersectionErrorTool>();
                OverlapErrorTools = new List<OverlapErrorTool>();
                ConnectionErrorTools = new List<ConnectionErrorTool>();
                MultipleParentErrorTools = new List<MultipleParentErrorTool>();
            }
        }

        protected class DetectErrorResult
        {
            [CompilerGenerated]
            private bool bool_0;

            [CompilerGenerated]
            private bool bool_1;

            [CompilerGenerated]
            private bool bool_2;

            [CompilerGenerated]
            private ErrorTools errorTools_0;

            [CompilerGenerated]
            private List<List<IShapeParameter>> list_0;

            public bool IsPassed
            {
                [CompilerGenerated]
                get
                {
                    return bool_0;
                }
                [CompilerGenerated]
                set
                {
                    bool_0 = value;
                }
            }

            public bool IsCloseShapeTestPassed
            {
                [CompilerGenerated]
                get
                {
                    return bool_1;
                }
                [CompilerGenerated]
                set
                {
                    bool_1 = value;
                }
            }

            public bool IsCamShapeTestPassed
            {
                [CompilerGenerated]
                get
                {
                    return bool_2;
                }
                [CompilerGenerated]
                set
                {
                    bool_2 = value;
                }
            }

            public ErrorTools ErrorTools
            {
                [CompilerGenerated]
                get
                {
                    return errorTools_0;
                }
                [CompilerGenerated]
                set
                {
                    errorTools_0 = value;
                }
            }

            public List<List<IShapeParameter>> SelftIntersectingObjects
            {
                [CompilerGenerated]
                get
                {
                    return list_0;
                }
                [CompilerGenerated]
                set
                {
                    list_0 = value;
                }
            }

            public DetectErrorResult()
            {
                ErrorTools = new ErrorTools();
            }
        }

        private class Class982
        {
            [CompilerGenerated]
            private IDrawObject idrawObject_0;

            [CompilerGenerated]
            private IDrawObject idrawObject_1;

            public IDrawObject IDrawObject_0
            {
                [CompilerGenerated]
                get
                {
                    return idrawObject_0;
                }
                [CompilerGenerated]
                set
                {
                    idrawObject_0 = value;
                }
            }

            public IDrawObject IDrawObject_1
            {
                [CompilerGenerated]
                get
                {
                    return idrawObject_1;
                }
                [CompilerGenerated]
                set
                {
                    idrawObject_1 = value;
                }
            }

            public Class982(IDrawObject idrawObject_2, IDrawObject idrawObject_3)
            {
                IDrawObject_0 = idrawObject_2;
                IDrawObject_1 = idrawObject_3;
            }
        }

        private class Class983
        {
            [CompilerGenerated]
            private QuadrantDrawingObject quadrantDrawingObject_0;

            [CompilerGenerated]
            private QuadrantDrawingObject quadrantDrawingObject_1;

            [CompilerGenerated]
            private UnitPoint unitPoint_0;

            public QuadrantDrawingObject QuadrantDrawingObject_0
            {
                [CompilerGenerated]
                get
                {
                    return quadrantDrawingObject_0;
                }
                [CompilerGenerated]
                set
                {
                    quadrantDrawingObject_0 = value;
                }
            }

            public QuadrantDrawingObject QuadrantDrawingObject_1
            {
                [CompilerGenerated]
                get
                {
                    return quadrantDrawingObject_1;
                }
                [CompilerGenerated]
                set
                {
                    quadrantDrawingObject_1 = value;
                }
            }

            public UnitPoint UnitPoint_0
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

            public Class983(QuadrantDrawingObject quadrantDrawingObject_2, QuadrantDrawingObject quadrantDrawingObject_3, UnitPoint unitPoint_1)
            {
                QuadrantDrawingObject_0 = quadrantDrawingObject_2;
                QuadrantDrawingObject_1 = quadrantDrawingObject_3;
                UnitPoint_0 = unitPoint_1;
            }
        }

        private class Class984
        {
            [CompilerGenerated]
            private QuadrantDrawingObject quadrantDrawingObject_0;

            [CompilerGenerated]
            private QuadrantDrawingObject quadrantDrawingObject_1;

            [CompilerGenerated]
            private int int_0;

            public QuadrantDrawingObject QuadrantDrawingObject_0
            {
                [CompilerGenerated]
                get
                {
                    return quadrantDrawingObject_0;
                }
                [CompilerGenerated]
                set
                {
                    quadrantDrawingObject_0 = value;
                }
            }

            public QuadrantDrawingObject QuadrantDrawingObject_1
            {
                [CompilerGenerated]
                get
                {
                    return quadrantDrawingObject_1;
                }
                [CompilerGenerated]
                set
                {
                    quadrantDrawingObject_1 = value;
                }
            }

            public int Int32_0
            {
                [CompilerGenerated]
                get
                {
                    return int_0;
                }
                [CompilerGenerated]
                set
                {
                    int_0 = value;
                }
            }

            public Class984(QuadrantDrawingObject quadrantDrawingObject_2, QuadrantDrawingObject quadrantDrawingObject_3, int int_1)
            {
                QuadrantDrawingObject_0 = quadrantDrawingObject_2;
                QuadrantDrawingObject_1 = quadrantDrawingObject_3;
                Int32_0 = int_1;
            }

            public UnitPoint method_0()
            {
                return Int32_0 switch
                {
                    0 => UnitPoint.Empty,
                    1 => QuadrantDrawingObject_0.DetectErrorData.PolyPointsToCheck.First(),
                    _ => QuadrantDrawingObject_0.DetectErrorData.PolyPointsToCheck.Last(),
                };
            }
        }

        private string string_0 = CommonFunction.GetUIMessage("FinalizingErrorDetectionProcess");

        private string string_1 = CommonFunction.GetUIMessage("DETECT_ERROR");

        private string string_2 = CommonFunction.GetUIMessage("DetectingOverlappingIntersectionConnection");

        private Dictionary<string, OverlapErrorToolData> dictionary_0;

        private Dictionary<string, IntersectionErrorToolData> dictionary_1;

        private Dictionary<string, Dictionary<CommonEnums.DisConnectedPoint, ConnectionErrorToolData>> dictionary_2;

        private double double_0;

        private double double_1;

        protected double _OverlappingTolerance = 0.01;

        protected double _Tolerance;

        protected IBusyIndicator _BusyIndicator;

        private static object object_0 = new();

        [CompilerGenerated]
        private NestingTaskContext nestingTaskContext_0;

        public NestingTaskContext ErrorDisplayTaskContext
        {
            [CompilerGenerated]
            get
            {
                return nestingTaskContext_0;
            }
            [CompilerGenerated]
            set
            {
                nestingTaskContext_0 = value;
            }
        }

        protected ErrorBaseCommand()
        {
        }

        protected DetectErrorResult GetErrorTools(double double_2, List<IDrawObject> list_0, double? connectionTolerance = null)
        {
            DetectErrorResult detectErrorResult = new();
            double toleranceValue = connectionTolerance ?? _Tolerance;
            double double_3 = toleranceValue;
            double double_4 = toleranceValue;
            double double_5 = double_2 * CommonConstants.MMScan;
            List<QuadrantDrawingObject> list = QuadrantDrawingObjectHelper.ConvertDrawingObjectsToQuadrantDrawingObjects(CommonEnums.QuadrantWiseOperationType.DetectError, list_0);
            Quadrant quadrant = QuadrantHelper.DistributeDrawingObjectsAccordingToQuadrants(toleranceValue, list);
            if (quadrant == null)
            {
                return detectErrorResult;
            }
            list.Clear();
            double_0 = 0.0;
            double_1 = quadrant.TotalDistributedDrawingObjects;
            dictionary_0 = new Dictionary<string, OverlapErrorToolData>();
            dictionary_1 = new Dictionary<string, IntersectionErrorToolData>();
            dictionary_2 = new Dictionary<string, Dictionary<CommonEnums.DisConnectedPoint, ConnectionErrorToolData>>();
            HashSet<Class982> hashSet_ = new();
            method_3(hashSet_, double_4, double_3, double_2, double_5, quadrant);
            quadrant = null;
            if (method_23())
            {
                double_0 = 0.0;
                double_1 = dictionary_0.Count + dictionary_1.Count + dictionary_2.Sum((KeyValuePair<string, Dictionary<CommonEnums.DisConnectedPoint, ConnectionErrorToolData>> keyValuePair_0) => keyValuePair_0.Value.Count);
                if (double_1 > 0.0)
                {
                    detectErrorResult.ErrorTools.OverlapErrorTools.AddRange(method_24());
                    detectErrorResult.ErrorTools.IntersectionErrorTools.AddRange(method_25());
                    detectErrorResult.ErrorTools.ConnectionErrorTools.AddRange(method_26());
                }
                method_28();
            }
            else
            {
                method_28();
                List<QuadrantDrawingObject> list2 = QuadrantDrawingObjectHelper.ConvertDrawingObjectsToQuadrantDrawingObjects(CommonEnums.QuadrantWiseOperationType.CreateCloseShape, list_0);
                if (list2.IsNullOrEmpty())
                {
                    return detectErrorResult;
                }
                QuadrantMatrix quadrantMatrix = QuadrantMatrixHelper.DistributeDrawingObjects(list2);
                if (quadrantMatrix == null)
                {
                    return detectErrorResult;
                }
                ContourChainBuilder closeShapeHelperV = new();
                CloseShapeTestResult closeShapeTestResult = closeShapeHelperV.IsCloseShape(toleranceValue, quadrantMatrix);
                if (closeShapeTestResult.IsPassed)
                {
                    List<MultipleParentErrorToolData> list3 = method_11(closeShapeTestResult.CloseShapes);
                    if (list3.IsNullOrEmpty())
                    {
                        detectErrorResult.IsCloseShapeTestPassed = true;
                        CAMShapeTool cAMShapeTool = new(closeShapeTestResult.CloseShapes, MarkingHelper.GetMarkingShapes(list_0.ToList()), OpenShapeHelper.GetOpenShapes(list_0.ToList()), null, bool_0: true);
                        if (cAMShapeTool != null && cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer != null)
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

        protected HashSet<IDrawObject> RetainDistinctEdges(List<IDrawObject> geometry,
            IEnumerable<OverlapErrorTool> markers, double precision)
        {
            HashSet<IDrawObject> retained = new(geometry);
            foreach (OverlapErrorTool marker in markers)
            {
                ErrorDisplayTaskContext.CancellationToken.ThrowIfCancellationRequested();
                OverlapErrorParameter overlap = marker.OverlapErrorParameter;
                if (overlap.IsFullOverlap && retained.Contains(overlap.DrawingObject)
                    && AreCoincident(overlap.DrawingObject, overlap.OverlappingDrawingObject, precision))
                {
                    marker.HasCoincidentEdges = true;
                    retained.Remove(overlap.OverlappingDrawingObject);
                }
            }
            return retained;
        }

        protected IEnumerable<(ConnectionErrorTool First, ConnectionErrorTool Second)> PairOpenEndpoints(
            IReadOnlyList<ConnectionErrorTool> markers)
        {
            if (markers.Count < 2)
            {
                yield break;
            }

            CancellationToken token = ErrorDisplayTaskContext.CancellationToken;
            ConnectionErrorParameter[] endpoints = markers.Select(marker => marker.ConnectionErrorParameter).ToArray();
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
                int[] matches = index.Query(bounds).Where(j => endpoint.DrawingObject != endpoints[j].DrawingObject
                    && point.IsConnected(endpoints[j].TargetPoint, _Tolerance)).Take(2).ToArray();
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

        protected List<IDrawObject> GetValidDrawingObjectsToErrorCheck(IEnumerable<IDrawObject> ienumerable_0)
        {
            List<IDrawObject> list = new();
            foreach (IDrawObject item in ienumerable_0)
            {
                if (method_2(item))
                {
                    list.Add(item);
                }
            }
            return list;
        }

        protected List<IDrawObject> ExplodeDrawingObjects(List<IDrawObject> list_0)
        {
            List<IDrawObject> list = new();
            foreach (IDrawObject idrawObject_0 in list_0)
            {
                switch (idrawObject_0.ObjectType)
                {
                    case CommonEnums.eShape.Rectangle:
                        {
                            UnitPoint[] polylinePoints = idrawObject_0.GetPolylinePoints(isAllPoints: true);
                            List<IDrawObject> lines = PolyLineTool.GetLines(polylinePoints, bool_0: true);
                            lines.ForEach((IDrawObject drawObject2) =>
                            {
                                drawObject2.SetProperties(idrawObject_0);
                            });
                            list.AddRange(lines);
                            continue;
                        }
                    case CommonEnums.eShape.PolyLine:
                        {
                            UnitPoint[] points = ((PolyLineTool)idrawObject_0).PolyLineParam.Points;
                            for (int num = 0; num < points.Length - 1; num++)
                            {
                                IDrawObject drawObject = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(points[num], points[num + 1]));
                                drawObject.SetProperties(idrawObject_0);
                                list.Add(drawObject);
                            }
                            continue;
                        }
                    case CommonEnums.eShape.Polygon:
                        {
                            List<UnitPoint> list2 = idrawObject_0.GetPolylinePoints(isAllPoints: true).ToList();
                            list2.Add(new UnitPoint(list2[0]));
                            List<IDrawObject> lines2 = PolyLineTool.GetLines(list2);
                            lines2.ForEach((IDrawObject drawObject2) =>
                            {
                                drawObject2.SetProperties(idrawObject_0);
                            });
                            list.AddRange(lines2);
                            continue;
                        }
                    case CommonEnums.eShape.Line:
                    case CommonEnums.eShape.Circle:
                    case CommonEnums.eShape.Arc:
                    case CommonEnums.eShape.Ellipse:
                    case CommonEnums.eShape.Arc3:
                    case CommonEnums.eShape.Curve:
                        list.Add(idrawObject_0);
                        continue;
                }
                UnitPoint[] polylinePoints2 = idrawObject_0.GetPolylinePoints(isAllPoints: true);
                if (polylinePoints2.Length == 0)
                {
                    continue;
                }

                if (polylinePoints2[0] == polylinePoints2[polylinePoints2.Length - 1])
                {
                    List<UnitPoint> list3 = polylinePoints2.Take(polylinePoints2.Length - 1).Distinct().ToList();
                    list3.Add(polylinePoints2[0]);
                    polylinePoints2 = list3.ToArray();
                }
                else
                {
                    polylinePoints2 = polylinePoints2.Distinct().ToArray();
                }
                List<IDrawObject> lines3 = PolyLineTool.GetLines(polylinePoints2);
                lines3.ForEach((IDrawObject drawObject2) =>
                {
                    drawObject2.SetProperties(idrawObject_0);
                });
                list.AddRange(lines3);
            }
            return list;
        }

        protected List<IDrawObject> ConvertArcsToCurves(List<IDrawObject> list_0)
        {
            List<IDrawObject> list = new();
            foreach (IDrawObject item in list_0)
            {
                switch (item.ObjectType)
                {
                    case CommonEnums.eShape.Arc3:
                        {
                            ArcTool arc = ArcTool.GetArc((item as Arc3Tool).Arc3Param.GetArcParameter());
                            IDrawObject drawObject = ArcHelper.ConvertArcToCurve(arc, bool_0: true);
                            drawObject.ShapeParam.OriginalDrawing = item;
                            list.Add(drawObject);
                            break;
                        }
                    case CommonEnums.eShape.Arc:
                        {
                            IDrawObject drawObject = ArcHelper.ConvertArcToCurve(item as ArcTool, bool_0: true);
                            drawObject.ShapeParam.OriginalDrawing = item;
                            list.Add(drawObject);
                            break;
                        }
                    case CommonEnums.eShape.Line:
                    case CommonEnums.eShape.Circle:
                    case CommonEnums.eShape.Ellipse:
                    case CommonEnums.eShape.Curve:
                        list.Add(item);
                        break;
                }
            }
            return list;
        }

        protected void AddErrorToolsToCanvas(List<IDrawObject> list_0)
        {
            foreach (IDrawObject item in list_0)
            {
                item.IsSelected = false;
            }
            CurrentCanvas.DataModel.AddObjects(CurrentCanvas.DataModel.BackgroundLayer, list_0);
            CurrentCanvas.DataModel.RemoveFromSelectedObjectList(list_0);
        }

        protected void DeleteErrorToolsFromCanvas(List<ContourErrorTool> list_0)
        {
            CurrentCanvas.DataModel.DeleteObjects(CurrentCanvas.DataModel.BackgroundLayer, list_0);
        }

        private bool method_2(IDrawObject idrawObject_0)
        {
            if (!idrawObject_0.IsProductionGeometry || idrawObject_0.OperationMode.Mode != CommonEnums.eOperationMode.Cutting)
            {
                return false;
            }
            switch (idrawObject_0.ObjectType)
            {
                default:
                    return true;
                case CommonEnums.eShape.Text:
                case CommonEnums.eShape.Remnant:
                case CommonEnums.eShape.Dimension:
                case CommonEnums.eShape.Insert:
                case CommonEnums.eShape.MText:
                case CommonEnums.eShape.ErrorTool:
                case CommonEnums.eShape.Image:
                    return false;
            }
        }

        private void method_3(HashSet<Class982> hashSet_0, double double_2, double double_3, double double_4, double double_5, Quadrant quadrant_0)
        {
            if (quadrant_0.HasChildQuadrants())
            {
                foreach (Quadrant childQuadrant in quadrant_0.ChildQuadrants)
                {
                    method_3(hashSet_0, double_2, double_3, double_4, double_5, childQuadrant);
                }
                return;
            }
            List<QuadrantDrawingObject> list_ = quadrant_0.QuadrantDrawingObjects.Values.OrderBy((QuadrantDrawingObject quadrantDrawingObject_0) => quadrantDrawingObject_0.DetectErrorData.Perimeter).ToList();
            method_4(hashSet_0, double_2, double_3, double_4, double_5, list_);
        }

        private void method_4(HashSet<Class982> hashSet_0, double double_2, double double_3, double double_4, double double_5, List<QuadrantDrawingObject> list_0)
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
                    method_5(hashSet_0, double_2, double_3, double_4, double_5, quadrantDrawingObject_, list_0);
                    num--;
                    double_0++;
                }
            }
        }

        private void method_5(HashSet<Class982> hashSet_0, double double_2, double double_3, double double_4, double double_5, QuadrantDrawingObject quadrantDrawingObject_0, List<QuadrantDrawingObject> list_0)
        {
            if (list_0.IsNullOrEmpty())
            {
                if (!quadrantDrawingObject_0.IsCloseShape)
                {
                    method_9(quadrantDrawingObject_0);
                }
                return;
            }
            IntersectionData[] intersectionData_0 = new IntersectionData[list_0.Count];
            Class984[] class984_0 = new Class984[list_0.Count];
            Parallel.For(0, list_0.Count, (int int_0) =>
            {
                QuadrantDrawingObject quadrantDrawingObject = list_0[int_0];
                IntersectionResultData intersectionResultData = method_29(double_5, double_3, double_2, quadrantDrawingObject_0.DrawingObject, quadrantDrawingObject.DrawingObject);
                if (intersectionResultData != null && intersectionResultData.CollisionStatus.Intersection != CollisionStatus.IntersectionStatus.NoIntersection)
                {
                    intersectionData_0[int_0] = new IntersectionData(intersectionResultData, quadrantDrawingObject_0, quadrantDrawingObject);
                }
                if (!quadrantDrawingObject_0.IsCloseShape && !quadrantDrawingObject.IsCloseShape)
                {
                    class984_0[int_0] = new Class984(quadrantDrawingObject_0, quadrantDrawingObject, method_17(hashSet_0, double_2, quadrantDrawingObject_0, quadrantDrawingObject));
                }
            });
            Dictionary<UnitPoint, List<Class983>> dictionary_ = new();
            foreach (Class984 @class in class984_0)
            {
                if (@class != null && @class.Int32_0 != 0)
                {
                    method_7(dictionary_, @class, @class.method_0());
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
                if (method_8(intersectionData.TargetQuadrantDrawingObject.ObjectType, intersectionData.IntersectingQuadrantDrawingObject.ObjectType))
                {
                    for (int num3 = 0; num3 < intersectionData.TargetQuadrantDrawingObject.DetectErrorData.PolyPointsToCheck.Count; num3++)
                    {
                        if (num3 == 0)
                        {
                            flag = method_15(double_4, double_5, intersectionData.TargetQuadrantDrawingObject, intersectionData.IntersectingQuadrantDrawingObject, intersectionData.TargetQuadrantDrawingObject.DetectErrorData.PolyPointsToCheck);
                        }
                        if (!flag)
                        {
                            flag = method_16(double_5, intersectionData.TargetQuadrantDrawingObject, intersectionData.IntersectingQuadrantDrawingObject, intersectionData.TargetQuadrantDrawingObject.DetectErrorData.PolyPointsToCheck[num3]);
                        }
                        if (flag)
                        {
                            break;
                        }
                    }
                }
                if (!flag)
                {
                    method_13(double_3, intersectionData);
                }
            }
            if (!quadrantDrawingObject_0.IsCloseShape)
            {
                method_9(quadrantDrawingObject_0);
            }
            if (!quadrantDrawingObject_0.IsCloseShape)
            {
                method_6(dictionary_);
            }
        }

        private void method_6(Dictionary<UnitPoint, List<Class983>> dictionary_3)
        {
            if (dictionary_3.IsNullOrEmpty())
            {
                return;
            }
            foreach (KeyValuePair<UnitPoint, List<Class983>> item in dictionary_3)
            {
                if (item.Value.Count < 2)
                {
                    continue;
                }
                foreach (Class983 item2 in item.Value)
                {
                    Class1182 @class = method_22(item2.QuadrantDrawingObject_0, item2.QuadrantDrawingObject_1);
                    if (method_20(@class.String_0) && (!@class.Boolean_0 || method_20(@class.String_1)))
                    {
                        dictionary_1.Add(@class.String_0, new IntersectionErrorToolData(item2.QuadrantDrawingObject_0.DrawingObject, item2.QuadrantDrawingObject_1.DrawingObject, item2.QuadrantDrawingObject_0.DetectErrorData.ConnectionData, item2.QuadrantDrawingObject_1.DetectErrorData.ConnectionData, new List<UnitPoint> { item2.UnitPoint_0 }, bool_1: true));
                        continue;
                    }
                    return;
                }
            }
        }

        private void method_7(Dictionary<UnitPoint, List<Class983>> dictionary_3, Class984 class984_0, UnitPoint unitPoint_1)
        {
            if (!dictionary_3.TryGetValue(unitPoint_1, out List<Class983> value))
            {
                value = new List<Class983>();
                dictionary_3.Add(unitPoint_1, value);
            }
            value.Add(new Class983(class984_0.QuadrantDrawingObject_0, class984_0.QuadrantDrawingObject_1, unitPoint_1));
        }

        private bool method_8(CommonEnums.eShape eShape_0, CommonEnums.eShape eShape_1)
        {
            if (eShape_0 == eShape_1)
            {
                return true;
            }
            if (eShape_0 == CommonEnums.eShape.Circle && eShape_1 == CommonEnums.eShape.Curve)
            {
                return true;
            }
            if (eShape_0 == CommonEnums.eShape.Curve && eShape_1 == CommonEnums.eShape.Circle)
            {
                return true;
            }
            return false;
        }

        private void method_9(QuadrantDrawingObject quadrantDrawingObject_0)
        {
            method_12(quadrantDrawingObject_0);
            if (!quadrantDrawingObject_0.DetectErrorData.ConnectionData.ConnectionStatus.IsConnected && !quadrantDrawingObject_0.DetectErrorData.ConnectionData.IsDataCollected)
            {
                Dictionary<CommonEnums.DisConnectedPoint, UnitPoint> dictionary = new();
                if (!quadrantDrawingObject_0.DetectErrorData.ConnectionData.ConnectionStatus.IsFirstPointConnected)
                {
                    dictionary.Add(CommonEnums.DisConnectedPoint.FirstPoint, quadrantDrawingObject_0.DetectErrorData.PolyPointsToCheck.First());
                }
                if (!quadrantDrawingObject_0.DetectErrorData.ConnectionData.ConnectionStatus.IsLastPointConnected)
                {
                    dictionary.Add(CommonEnums.DisConnectedPoint.LastPoint, quadrantDrawingObject_0.DetectErrorData.PolyPointsToCheck.Last());
                }
                method_10(quadrantDrawingObject_0, dictionary);
            }
        }

        private void method_10(QuadrantDrawingObject quadrantDrawingObject_0, Dictionary<CommonEnums.DisConnectedPoint, UnitPoint> dictionary_3)
        {
            if (dictionary_3.IsNullOrEmpty())
            {
                return;
            }
            foreach (KeyValuePair<string, OverlapErrorToolData> item in dictionary_0)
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
            List<IntersectionErrorToolData> list = dictionary_1.Values.Where((IntersectionErrorToolData intersectionErrorToolData_0) => intersectionErrorToolData_0.ShapesToCheck.Contains(quadrantDrawingObject_0.DrawingObject)).ToList();
            foreach (IntersectionErrorToolData item3 in list)
            {
                foreach (UnitPoint intersectionPoint in item3.IntersectionPoints)
                {
                    for (int num = 0; num < dictionary_3.Count; num++)
                    {
                        KeyValuePair<CommonEnums.DisConnectedPoint, UnitPoint> keyValuePair = dictionary_3.ElementAt(num);
                        if (keyValuePair.Value.EqualsInPrecision4(intersectionPoint))
                        {
                            dictionary_3.Remove(keyValuePair.Key);
                            if (dictionary_3.Count != 0)
                            {
                                break;
                            }
                            return;
                        }
                    }
                }
            }
            if (method_21(quadrantDrawingObject_0.Id))
            {
                Dictionary<CommonEnums.DisConnectedPoint, ConnectionErrorToolData> dictionary = new();
                foreach (KeyValuePair<CommonEnums.DisConnectedPoint, UnitPoint> item4 in dictionary_3)
                {
                    dictionary.Add(item4.Key, new ConnectionErrorToolData(item4.Key, item4.Value, quadrantDrawingObject_0.DrawingObject, quadrantDrawingObject_0.DetectErrorData.ConnectionData.ConnectionStatus));
                }
                dictionary_2.Add(quadrantDrawingObject_0.Id, dictionary);
                if (!quadrantDrawingObject_0.DetectErrorData.ConnectionData.IsDataCollected)
                {
                    quadrantDrawingObject_0.DetectErrorData.ConnectionData.IsDataCollected = dictionary.Keys.Distinct().Count() == 2;
                }
                return;
            }
            Dictionary<CommonEnums.DisConnectedPoint, ConnectionErrorToolData> dictionary2 = dictionary_2[quadrantDrawingObject_0.Id];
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

        private List<MultipleParentErrorToolData> method_11(List<CloseShapeTool> list_0)
        {
            if (list_0.IsNullOrEmpty())
            {
                return null;
            }
            List<CloseShapeTool> list = list_0.OrderBy((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.Area()).ToList();
            for (int num = 0; num < list.Count; num++)
            {
                for (int num2 = num + 1; num2 < list.Count; num2++)
                {
                    list[num2].IsIntersectWithAndSetParent(list[num]);
                }
            }
            List<CloseShapeTool> list2 = list.Where((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.mlstParentObjects.Count > 1).ToList();
            if (list2.IsNullOrEmpty())
            {
                return null;
            }
            List<MultipleParentErrorToolData> list3 = new();
            foreach (CloseShapeTool item in list2)
            {
                list3.Add(new MultipleParentErrorToolData(item.CloseShapeParam.DrawingObjects.ToList()));
            }
            return list3;
        }

        private void method_12(QuadrantDrawingObject quadrantDrawingObject_0)
        {
            string id = quadrantDrawingObject_0.Id;
            if (string.IsNullOrEmpty(id) || !dictionary_2.ContainsKey(id))
            {
                return;
            }
            QuadrantDrawingObjectConnectionData connectionData = quadrantDrawingObject_0.DetectErrorData.ConnectionData;
            if (connectionData.ConnectionStatus.IsConnected)
            {
                dictionary_2.Remove(id);
                return;
            }
            Dictionary<CommonEnums.DisConnectedPoint, ConnectionErrorToolData> dictionary = dictionary_2[id];
            if (connectionData.ConnectionStatus.IsFirstPointConnected && dictionary.ContainsKey(CommonEnums.DisConnectedPoint.FirstPoint))
            {
                dictionary.Remove(CommonEnums.DisConnectedPoint.FirstPoint);
            }
            if (connectionData.ConnectionStatus.IsLastPointConnected && dictionary.ContainsKey(CommonEnums.DisConnectedPoint.LastPoint))
            {
                dictionary.Remove(CommonEnums.DisConnectedPoint.LastPoint);
            }
        }

        private void method_13(double double_2, IntersectionData intersectionData_0)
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
            List<UnitPoint> list = new();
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
                Class1182 @class = method_22(intersectionData_0.TargetQuadrantDrawingObject, intersectionData_0.IntersectingQuadrantDrawingObject);
                if (method_20(@class.String_0) && (!@class.Boolean_0 || method_20(@class.String_1)))
                {
                    dictionary_1.Add(@class.String_0, new IntersectionErrorToolData(drawingObject, drawingObject2, intersectionData_0.TargetQuadrantDrawingObject.DetectErrorData.ConnectionData, intersectionData_0.IntersectingQuadrantDrawingObject.DetectErrorData.ConnectionData, list));
                }
            }
        }

        private bool method_15(double double_2, double double_3, QuadrantDrawingObject quadrantDrawingObject_0, QuadrantDrawingObject quadrantDrawingObject_1, List<UnitPoint> list_0)
        {
            new List<ErrorTool>();
            double_3 = 0.001 * CommonConstants.MMScan;
            if (quadrantDrawingObject_0.ObjectType == CommonEnums.eShape.Curve)
            {
                double_3 = 0.1 * CommonConstants.MMScan;
            }
            int num = 0;
            while (true)
            {
                if (num < list_0.Count)
                {
                    if (!ShapeHelper.smethod_105(quadrantDrawingObject_1.DrawingObject, list_0[num], double_3))
                    {
                        break;
                    }
                    num++;
                    continue;
                }
                if (method_19(double_2, list_0, quadrantDrawingObject_1))
                {
                    return true;
                }
                UnitPoint empty = (quadrantDrawingObject_0.ObjectType != CommonEnums.eShape.Curve) ? LineHelper.LineMidpointWhole(list_0.First(), list_0.Last()) : (quadrantDrawingObject_0.DrawingObject.ShapeParam as CurveParameter).ArcCenter;
                if (!ShapeHelper.smethod_105(quadrantDrawingObject_1.DrawingObject, empty, double_3))
                {
                    return false;
                }
                Class1182 @class = method_22(quadrantDrawingObject_0, quadrantDrawingObject_1);
                if (!method_20(@class.String_0))
                {
                    return true;
                }
                if (@class.Boolean_0 && !method_20(@class.String_1))
                {
                    return true;
                }
                dictionary_0.Add(@class.String_0, new OverlapErrorToolData(bool_1: true, empty, quadrantDrawingObject_1.DrawingObject, quadrantDrawingObject_0.DrawingObject));
                return true;
            }
            return false;
        }

        private bool method_16(double double_2, QuadrantDrawingObject quadrantDrawingObject_0, QuadrantDrawingObject quadrantDrawingObject_1, UnitPoint unitPoint_1)
        {
            if (!quadrantDrawingObject_1.DetectErrorData.Points.First().EqualsInPrecision(unitPoint_1, 1.0) && !quadrantDrawingObject_1.DetectErrorData.Points.Last().EqualsInPrecision(unitPoint_1, 1.0))
            {
                if (!ShapeHelper.smethod_105(quadrantDrawingObject_1.DrawingObject, unitPoint_1, double_2))
                {
                    return false;
                }
                if (!quadrantDrawingObject_1.PolyPoints.Any((UnitPoint unitPoint) => ShapeHelper.smethod_105(quadrantDrawingObject_0.DrawingObject, unitPoint, double_2)))
                {
                    return false;
                }
                Class1182 @class = method_22(quadrantDrawingObject_0, quadrantDrawingObject_1);
                if (!method_20(@class.String_0))
                {
                    return true;
                }
                if (@class.Boolean_0 && !method_20(@class.String_1))
                {
                    return true;
                }
                dictionary_0.Add(@class.String_0, new OverlapErrorToolData(bool_1: false, unitPoint_1, quadrantDrawingObject_0.DrawingObject, quadrantDrawingObject_1.DrawingObject));
                return true;
            }
            return false;
        }

        private int method_17(HashSet<Class982> hashSet_0, double double_2, QuadrantDrawingObject quadrantDrawingObject_0, QuadrantDrawingObject quadrantDrawingObject_1)
        {
            List<UnitPoint> polyPointsToCheck = quadrantDrawingObject_0.DetectErrorData.PolyPointsToCheck;
            List<UnitPoint> polyPointsToCheck2 = quadrantDrawingObject_1.DetectErrorData.PolyPointsToCheck;
            if (!polyPointsToCheck.IsNullOrEmpty() && !polyPointsToCheck2.IsNullOrEmpty())
            {
                Class982 item = new(quadrantDrawingObject_0.DrawingObject, quadrantDrawingObject_1.DrawingObject);
                lock (object_0)
                {
                    if (!hashSet_0.Contains(item))
                    {
                        hashSet_0.Add(item);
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

        private bool method_19(double double_2, List<UnitPoint> list_0, QuadrantDrawingObject quadrantDrawingObject_0)
        {
            CommonEnums.eShape objectType = quadrantDrawingObject_0.ObjectType;
            if (objectType != CommonEnums.eShape.Circle && objectType != CommonEnums.eShape.Ellipse)
            {
                UnitPoint unitPoint = list_0.First();
                UnitPoint unitPoint2 = list_0.Last();
                UnitPoint unitPoint3 = quadrantDrawingObject_0.PolyPoints.First();
                UnitPoint unitPoint4 = quadrantDrawingObject_0.PolyPoints.Last();
                if ((unitPoint.IsConnected(unitPoint3, double_2) && unitPoint.IsConnected(unitPoint4, double_2)) || (unitPoint2.IsConnected(unitPoint3, double_2) && unitPoint2.IsConnected(unitPoint4, double_2)))
                {
                    return true;
                }
                if ((unitPoint3.IsConnected(unitPoint, double_2) && unitPoint3.IsConnected(unitPoint2, double_2)) || (unitPoint4.IsConnected(unitPoint, double_2) && unitPoint4.IsConnected(unitPoint2, double_2)))
                {
                    return true;
                }
                return false;
            }
            return false;
        }

        private bool method_20(string string_4)
        {
            if (string.IsNullOrEmpty(string_4))
            {
                return false;
            }
            if (!dictionary_0.IsNullOrEmpty() && dictionary_0.ContainsKey(string_4))
            {
                return false;
            }
            if (!dictionary_1.IsNullOrEmpty() && dictionary_1.ContainsKey(string_4))
            {
                return false;
            }
            return true;
        }

        private bool method_21(string string_4)
        {
            if (string.IsNullOrEmpty(string_4))
            {
                return false;
            }
            if (dictionary_2.IsNullOrEmpty())
            {
                return true;
            }
            if (dictionary_2.ContainsKey(string_4))
            {
                return false;
            }
            return true;
        }

        private Class1182 method_22(QuadrantDrawingObject quadrantDrawingObject_0, QuadrantDrawingObject quadrantDrawingObject_1)
        {
            string id = quadrantDrawingObject_0.Id;
            string id2 = quadrantDrawingObject_1.Id;
            if (quadrantDrawingObject_0.DetectErrorData.Perimeter.EqualsInPrecision4(quadrantDrawingObject_1.DetectErrorData.Perimeter))
            {
                return new Class1182($"{id}|{id2}", $"{id2}|{id}");
            }
            if (quadrantDrawingObject_0.DetectErrorData.Perimeter.LessThanInP4(quadrantDrawingObject_1.DetectErrorData.Perimeter))
            {
                return new Class1182($"{id}|{id2}");
            }
            return new Class1182($"{id2}|{id}");
        }

        private bool method_23()
        {
            if (dictionary_0.Count > 0)
            {
                return true;
            }
            if (dictionary_1.Count > 0)
            {
                return true;
            }
            if (dictionary_2.Count > 0)
            {
                return true;
            }
            return false;
        }

        private List<OverlapErrorTool> method_24()
        {
            List<OverlapErrorTool> list = new();
            if (dictionary_0.IsNullOrEmpty())
            {
                return list;
            }
            foreach (KeyValuePair<string, OverlapErrorToolData> item in dictionary_0)
            {
                IsCancellationRequested(ErrorDisplayTaskContext);
                ErrorDisplayTaskContext.ReportProgress((double_0 + 1.0) * 100.0 / double_1, string_0, string_1);
                List<OverlapErrorTool> list2 = ErrorToolFactory.CreateOverlappingErrorToolV7(item.Value);
                if (!list2.IsNullOrEmpty())
                {
                    list.AddRange(list2);
                }
                double_0++;
            }
            dictionary_0 = null;
            return list;
        }

        private List<IntersectionErrorTool> method_25()
        {
            List<IntersectionErrorTool> list = new();
            if (dictionary_1.IsNullOrEmpty())
            {
                return list;
            }
            foreach (KeyValuePair<string, IntersectionErrorToolData> item in dictionary_1)
            {
                IsCancellationRequested(ErrorDisplayTaskContext);
                ErrorDisplayTaskContext.ReportProgress((double_0 + 1.0) * 100.0 / double_1, string_0, string_1);
                List<IntersectionErrorTool> list2 = ErrorToolFactory.CreateIntersectionErrorToolsV7(item.Value);
                if (list2 != null)
                {
                    list.AddRange(list2);
                }
                double_0++;
            }
            dictionary_1 = null;
            return list;
        }

        private List<ConnectionErrorTool> method_26()
        {
            List<ConnectionErrorTool> list = new();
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
                    List<ConnectionErrorTool> list2 = ErrorToolFactory.CreateConnectionErrorToolV7(item2.Value);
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

        private void method_28()
        {
            dictionary_0 = null;
            dictionary_1 = null;
            dictionary_2 = null;
        }

        private IntersectionResultData method_29(double double_2, double double_3, double double_4, IDrawObject idrawObject_0, IDrawObject idrawObject_1)
        {
            if (idrawObject_0 is LineTool)
            {
                if (idrawObject_1 is LineTool)
                {
                    return method_30(double_2, double_3, idrawObject_0 as LineTool, idrawObject_1 as LineTool);
                }
                if (idrawObject_1 is CurveTool)
                {
                    return method_31(double_3, idrawObject_0 as LineTool, idrawObject_1 as CurveTool);
                }
                if (idrawObject_1 is CircleTool)
                {
                    return method_32(idrawObject_0 as LineTool, idrawObject_1 as CircleTool);
                }
                if (idrawObject_1 is EllipseTool)
                {
                    return method_33(idrawObject_0 as LineTool, idrawObject_1 as EllipseTool);
                }
            }
            else if (idrawObject_0 is CurveTool)
            {
                if (idrawObject_1 is CurveTool)
                {
                    return method_34(double_3, double_4, idrawObject_0 as CurveTool, idrawObject_1 as CurveTool);
                }
                if (idrawObject_1 is LineTool)
                {
                    return method_31(double_3, idrawObject_1 as LineTool, idrawObject_0 as CurveTool);
                }
                if (idrawObject_1 is CircleTool)
                {
                    return method_35(double_3, idrawObject_0 as CurveTool, idrawObject_1 as CircleTool);
                }
            }
            else if (idrawObject_0 is CircleTool)
            {
                if (idrawObject_1 is CircleTool)
                {
                    return method_36(idrawObject_0 as CircleTool, idrawObject_1 as CircleTool);
                }
                if (idrawObject_1 is LineTool)
                {
                    return method_32(idrawObject_1 as LineTool, idrawObject_0 as CircleTool);
                }
                if (idrawObject_1 is CurveTool)
                {
                    return method_35(double_3, idrawObject_1 as CurveTool, idrawObject_0 as CircleTool);
                }
            }
            else if (idrawObject_0 is EllipseTool && idrawObject_1 is LineTool)
            {
                return method_33(idrawObject_1 as LineTool, idrawObject_0 as EllipseTool);
            }
            return method_37();
        }

        private IntersectionResultData method_30(double double_2, double double_3, LineTool lineTool_1, LineTool lineTool_2)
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
                    List<UnitPoint> list = new();
                    if (ShapeHelper.smethod_105(lineTool_2, lineParam.StartPoint, double_2))
                    {
                        list.Add(lineParam.StartPoint);
                    }
                    if (ShapeHelper.smethod_105(lineTool_2, lineParam.EndPoint, double_2))
                    {
                        list.Add(lineParam.EndPoint);
                    }
                    if (!list.IsNullOrEmpty())
                    {
                        return new IntersectionResultData(new CollisionStatus(CollisionStatus.IntersectionStatus.Intersection), list);
                    }
                }
                return method_37();
            }
            return new IntersectionResultData(new CollisionStatus(CollisionStatus.IntersectionStatus.Intersection), new List<UnitPoint> { iP });
        }

        private IntersectionResultData method_31(double double_2, LineTool lineTool_1, CurveTool curveTool_0)
        {
            CollisionStatus collisionStatus = new();
            UnitPoint iP = UnitPoint.Empty;
            UnitPoint iP2 = UnitPoint.Empty;
            List<UnitPoint> list = new();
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

        private IntersectionResultData method_32(LineTool lineTool_1, CircleTool circleTool_0)
        {
            CollisionStatus collisionStatus = new();
            UnitPoint iP = UnitPoint.Empty;
            UnitPoint iP2 = UnitPoint.Empty;
            UnitPoint ciP = UnitPoint.Empty;
            UnitPoint ciP2 = UnitPoint.Empty;
            List<UnitPoint> list = new();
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

        private IntersectionResultData method_33(LineTool lineTool_1, EllipseTool ellipseTool_0)
        {
            return IntersectionHelper.LineEllipseIntersection(lineTool_1, ellipseTool_0, bool_0: true);
        }

        private IntersectionResultData method_34(double double_2, double double_3, CurveTool curveTool_0, CurveTool curveTool_1)
        {
            CollisionStatus collisionStatus = new();
            UnitPoint iP = UnitPoint.Empty;
            UnitPoint iP2 = UnitPoint.Empty;
            CurveParameter curveParam = curveTool_0.CurveParam;
            CurveParameter curveParam2 = curveTool_1.CurveParam;
            List<UnitPoint> list = new();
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

        private IntersectionResultData method_35(double double_2, CurveTool curveTool_0, CircleTool circleTool_0)
        {
            CollisionStatus collisionStatus = new();
            UnitPoint iP = UnitPoint.Empty;
            UnitPoint iP2 = UnitPoint.Empty;
            CurveParameter curveParam = curveTool_0.CurveParam;
            CircleParameter circleParam = circleTool_0.CircleParam;
            List<UnitPoint> list = new();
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

        private IntersectionResultData method_36(CircleTool circleTool_0, CircleTool circleTool_1)
        {
            CollisionStatus collisionStatus = new();
            double double_3 = 0.0;
            double double_4 = 0.0;
            double double_5 = 0.0;
            double double_6 = 0.0;
            List<UnitPoint> list = new();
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

        private IntersectionResultData method_37()
        {
            return new IntersectionResultData(new CollisionStatus(), new List<UnitPoint>());
        }
    }
}
