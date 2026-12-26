using SteelsFab.CadCam.CAD.Canvases;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Canvases;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.Rendering;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Diagnostics;
using System;
using System.Collections.Generic;
using System.Linq;
using SteelsFab.CadCam.CAM.Nesting;
using MessageBoxButtons = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;

namespace SteelsFab.CadCam.Shared.Commands
{
    internal class ErrorDisplayCommand(IBusyIndicator busyIndicator1, CommandEnums.ErrorDisplayCommandType errorDisplayCommandType1, double maximumErrorTolerance) : BaseCommand
    {

        private readonly double trimTolerance = 0.1;

        private readonly double openEndTolerance = 0.01;

        private readonly double overlapTolerance = 0.01;

        private readonly IBusyIndicator busyIndicator = busyIndicator1;

        private readonly CommandEnums.ErrorDisplayCommandType errorDisplayCommandType = errorDisplayCommandType1;

        private readonly double maximumTolerance = maximumErrorTolerance;

        private readonly string detectTitle = CommonFunction.GetUIMessage("DETECT_ERROR");

        private readonly string fixTitle = CommonFunction.GetUIMessage("FIX_ERROR");

        private readonly string detectingOverlapMessage = CommonFunction.GetUIMessage("DETECTING_OVERLAPPING");

        private readonly string detectingIntersectionMessage = CommonFunction.GetUIMessage("DETECTING_INTERSECTION");

        private readonly string detectingOpenEndMessage = CommonFunction.GetUIMessage("DETECTING_NOT_CONNECTED_POINTS");

        private readonly string resolvingOpenEndMessage = CommonFunction.GetUIMessage("RESOLVEING_NOTCONNECTED_POINTS");

        private readonly string resolvingIntersectionMessage = CommonFunction.GetUIMessage("RESOLVING_INTERSECTION");

        private readonly string highlightedMessage = CommonFunction.GetUIMessage("ERRORS_ARE_HILIGHTED_PLEASE_CORRECT_ERRORS");

        private NestingTaskContext? errorDisplayTaskContext;

        public NestingTaskContext ErrorDisplayTaskContext
        {
            get => errorDisplayTaskContext ?? throw new UnreachableException("ErrorDisplayTaskContext has no value.");
            set => errorDisplayTaskContext = value;
        }

        private void ThrowIfCancelled()
        {
            if (ErrorDisplayTaskContext.CancellationToken.IsCancellationRequested)
            {
                ErrorDisplayTaskContext.CancellationToken.ThrowIfCancellationRequested();
            }
        }

        public override void Execute()
        {
            if (!CanExecute())
            {
                return;
            }
            busyIndicator.IsBusy = true;
            ErrorDisplayTaskContext.ReportProgress(0.0, null, null);
            if (errorDisplayCommandType == CommandEnums.ErrorDisplayCommandType.Detect)
            {
                ErrorDisplayTaskContext.StartNestingTask(() =>
                {
                    DetectErrors(CurrentCanvas);
                    CommonCanvas.Dispatcher.EnsureUIThread(() =>
                    {
                        busyIndicator.IsBusy = false;
                        CurrentCanvas.DoInvalidate();
                        CurrentCanvas.SetCommand(new SelectCommand());
                    });
                });
                return;
            }
            bool corrected = false;
            ErrorDisplayTaskContext.StartNestingTask(() =>
            {
                corrected = CorrectErrors(CurrentCanvas, maximumTolerance);
                if (corrected)
                {
                    CadCanvas? cadCanvas = CurrentCanvas as CadCanvas;
                    CommonCanvas.Dispatcher.EnsureUIThread(() =>
                    {
                        ShapeHelper.CheckForCloseShape(ref cadCanvas, maximumTolerance);
                    });
                }
                else
                {
                    CommonCanvas.Dispatcher.EnsureUIThread(() =>
                    {
                        _ = Common.ShowMessage(CommonFunction.GetUIMessage("ERROR_SIZE_IS_BIGGER_THAN_GIVEN_TOLERANCE") + Environment.NewLine + CommonFunction.GetUIMessage("PLEASE_INCREASE_TOLERANCE_VALUE"), CommonFunction.GetUIMessage("ERROR_IN_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Information);
                    });
                }
                CommonCanvas.Dispatcher.EnsureUIThread(() =>
                {
                    busyIndicator.IsBusy = false;
                    CurrentCanvas.DoInvalidate();
                    CurrentCanvas.SetCommand(new SelectCommand());
                });
            });
        }

        private void DetectErrors(CommonCanvas commonCanvas)
        {
            List<ErrorTool> list = [.. commonCanvas.DataModel.BackgroundLayer.Objects.OfType<ErrorTool>()];
            List<IDrawObject> drawObjects = [.. commonCanvas.DataModel.ActiveDrawingObjects.Where(shape => !shape.IsSelected)];
            for (int num = 0; num < list.Count; num++)
            {
                ErrorTool error = list[num];
                if (error != null && !error.ErrorParam.ShapesToCheckError.IsNullOrEmpty())
                {
                    if (error.ErrorParam.ShapesToCheckError.Exists(shape => shape.IsSelected))
                    {
                        commonCanvas.DataModel.BackgroundLayer.DeleteObject(error);
                    }
                    else if (!drawObjects.Exists(shape => error.ErrorParam.ShapesToCheckError.Exists(drawObject => drawObject == shape)))
                    {
                        commonCanvas.DataModel.BackgroundLayer.DeleteObject(error);
                    }
                }
            }
            IEnumerable<IDrawObject> source = CuttingShapes(commonCanvas.DataModel.GetSelectedObjects(CommonEnums.EShape.Dimension, CommonEnums.EShape.Image));
            List<ErrorTool> errors = FindErrors([.. source]);
            CommonCanvas.Dispatcher.EnsureUIThread(() =>
            {
                if (errors.Count == 0)
                {
                    CadCanvas? cadCanvas = CurrentCanvas as CadCanvas;
                    ShapeHelper.CheckForCloseShape(ref cadCanvas, maximumTolerance);
                }
                else
                {
                    commonCanvas.DataModel.DeselectedAllShapes();
                    int previousCount = commonCanvas.DataModel.BackgroundLayer.Objects.Count();
                    errors.ForEach(commonCanvas.DataModel.BackgroundLayer.AddObject);
                    errors.ForEach(commonCanvas.DataModel.RemoveFromSelectedObjectList);
                    for (int i = previousCount; i < commonCanvas.DataModel.BackgroundLayer.Objects.Count(); i++)
                    {
                        commonCanvas.DataModel.BackgroundLayer.Objects.ElementAt(i).IsSelected = false;
                    }
                    CommonCanvas.Dispatcher.EnsureUIThread(() =>
                    {
                        _ = Common.ShowMessage(highlightedMessage, detectTitle, MessageBoxButtons.Ok, MessageBoxIcon.Information);
                    });
                }
            });
        }

        private List<ErrorTool> FindErrors(List<IDrawObject> drawObjects)
        {
            double toleranceValue = Configuration.GetConfiguration().ToleranceValue;
            List<ErrorTool> list = [];
            drawObjects = ShapeHelper.ConvertShapesToLinesAndCurvesCAD(drawObjects);
            list.AddRange(FindOverlapErrors(drawObjects, overlapTolerance));
            list.AddRange(FindIntersectionErrors(drawObjects, toleranceValue));
            list.AddRange(FindOpenEndErrors(drawObjects, list, toleranceValue));
            list.AddRange(FindMultipleParentErrors(drawObjects, toleranceValue));
            return list;
        }

        private static List<ErrorTool> FindMultipleParentErrors(IEnumerable<IDrawObject> drawObjects, double toleranceValue)
        {
            List<IDrawObject> list = [.. drawObjects];
            _ = list.RemoveAll(drawObject => drawObject.ObjectType is CommonEnums.EShape.MText or CommonEnums.EShape.Text or CommonEnums.EShape.Insert or CommonEnums.EShape.Dimension or CommonEnums.EShape.ErrorTool);
            List<CloseShapeTool> closedShapes = CloseShapeTool.GetClosedShapes(list, toleranceValue);
            List<CloseShapeTool> closeShapes = ContoursWithMultipleParents(closedShapes);
            List<ErrorTool> errors = [];
            foreach (CloseShapeTool item in closeShapes)
            {
                ErrorParameter errorParameter = new(item.CloseShapeParam.DrawingObjects, item.CloseShapeParam.DrawingObjects);
                errors.Add(new ErrorTool(errorParameter, ErrorToolType.MultipleParent));
            }
            return errors;
        }

        private static List<CloseShapeTool> ContoursWithMultipleParents(List<CloseShapeTool> closeShapes)
        {
            List<CloseShapeTool> list = [.. closeShapes.OrderBy(closeShapeTool2 => closeShapeTool2.Area())];
            for (int num = 0; num < list.Count; num++)
            {
                CloseShapeTool contour = list[num];
                for (int index = num + 1; index < list.Count; index++)
                {
                    CloseShapeTool closeShapeTool = list[index];
                    _ = closeShapeTool.IsIntersectWithAndSetParent(contour);
                }
            }
            return [.. list.Where(closeShapeTool2 => closeShapeTool2.mlstParentObjects.Count > 1)];
        }

        private static bool IsSameId(string first, string second)
        {
            return string.Equals(first, second, StringComparison.Ordinal);
        }

        private static IEnumerable<IDrawObject> CuttingShapes(IEnumerable<IDrawObject> drawObjects)
        {
            return drawObjects.Where(drawObject => drawObject.OperationMode.Mode == CommonEnums.EOperationMode.Cutting && drawObject.ObjectType != CommonEnums.EShape.ErrorTool && drawObject.ObjectType != CommonEnums.EShape.Dimension && drawObject.ObjectType != CommonEnums.EShape.MText && drawObject.ObjectType != CommonEnums.EShape.Text && drawObject.ObjectType != CommonEnums.EShape.Insert && drawObject.ObjectType != CommonEnums.EShape.Remnant);
        }

        private List<ErrorTool> FindIntersectionErrors(IEnumerable<IDrawObject> drawObjects, double toleranceValue)
        {
            List<IDrawObject> list = ShapeHelper.ConvertShapesToLinesAndCurvesCAD([.. drawObjects]);
            int num = list.Count;
            _ = new List<UnitPoint>();
            List<ErrorTool> errors = [];
            for (int i = 0; i < num; i++)
            {
                ThrowIfCancelled();
                ErrorDisplayTaskContext.ReportProgress((i + 1) * 100 / num, detectingIntersectionMessage, detectTitle);
                IDrawObject drawObject = list[i];
                List<ErrorTool> otherErrors = IntersectionErrorsOf(drawObject, list, toleranceValue);
                foreach (ErrorTool item in otherErrors)
                {
                    if (IsNewError(errors, item))
                    {
                        errors.Add(item);
                    }
                }
            }
            return errors;
        }

        private static bool IsNewError(List<ErrorTool> errors, ErrorTool error)
        {
            if (errors.Count == 0)
            {
                return true;
            }
            bool flag = true;
            List<ErrorTool> list = [.. errors];
            for (int i = 0; i < error.ErrorParam.ShapeIds.Count; i++)
            {
                string shapeId = error.ErrorParam.ShapeIds[i];
                list = [.. list.Where(errorTool => errorTool.ErrorParam.ShapeIds.Contains(shapeId))];
                if (list.Count <= 0)
                {
                    flag = false;
                    break;
                }
            }
            return !flag;
        }

        private static List<ErrorTool> IntersectionErrorsOf(IDrawObject firstDrawObject, IEnumerable<IDrawObject> drawObjects, double tolerance)
        {
            List<IDrawObject> list = [.. drawObjects];
            int num = list.Count;
            List<ErrorParameter> errorParameters = [];
            for (int i = 0; i < num; i++)
            {
                List<UnitPoint> unitPoints = [];
                IDrawObject drawObject = list[i];
                if (IsSameId(firstDrawObject.Id, drawObject.Id))
                {
                    continue;
                }
                double firstX = 0.0;
                double firstY = 0.0;
                double secondX = 0.0;
                double secondY = 0.0;
                if (firstDrawObject is CircleTool circle)
                {
                    CircleParameter circleParam = circle.CircleParam;
                    if (drawObject is CircleTool circle2)
                    {
                        CircleParameter circleParam2 = circle2.CircleParam;
                        int intersectionCount = CircleHelper.CircleCirlceIntersection(circleParam.CenterPoint.XWhole, circleParam.CenterPoint.YWhole, circleParam.Radius, circleParam2.CenterPoint.XWhole, circleParam2.CenterPoint.YWhole, circleParam2.Radius, ref firstX, ref firstY, ref secondX, ref secondY);
                        if (intersectionCount == 0)
                        {
                            continue;
                        }
                        AddIfInnerPoint(unitPoints, firstDrawObject, drawObject, new UnitPoint(firstX, firstY), tolerance);
                        if (intersectionCount == 2)
                        {
                            AddIfInnerPoint(unitPoints, firstDrawObject, drawObject, new UnitPoint(secondX, secondY), tolerance);
                        }
                    }
                    else if (drawObject is LineTool line)
                    {
                        LineParameter lineParam = line.LineParam;
                        UnitPoint iP = UnitPoint.Empty;
                        UnitPoint iP2 = UnitPoint.Empty;
                        UnitPoint ciP = UnitPoint.Empty;
                        UnitPoint ciP2 = UnitPoint.Empty;
                        int circleLineCount = IntersectionHelper.CircleLineIntersection(circleParam, lineParam, ref iP, ref iP2, ref ciP, ref ciP2);
                        if (circleLineCount == 0)
                        {
                            continue;
                        }
                        AddIfInnerPoint(unitPoints, firstDrawObject, drawObject, iP, tolerance);
                        if (circleLineCount == 2)
                        {
                            AddIfInnerPoint(unitPoints, firstDrawObject, drawObject, new UnitPoint(iP2), tolerance);
                        }
                    }
                    else if (drawObject is CurveTool curve)
                    {
                        CurveParameter curveParam = curve.CurveParam;
                        UnitPoint iP3 = UnitPoint.Empty;
                        UnitPoint iP4 = UnitPoint.Empty;
                        int curveCircleCount = IntersectionHelper.CurveCircleIntersection(curveParam, circleParam, tolerance, ref iP3, ref iP4);
                        if (curveCircleCount == 0)
                        {
                            continue;
                        }
                        AddIfInnerPoint(unitPoints, firstDrawObject, drawObject, iP3, tolerance);
                        if (curveCircleCount == 2)
                        {
                            AddIfInnerPoint(unitPoints, firstDrawObject, drawObject, iP4, tolerance);
                        }
                    }
                }
                else if (firstDrawObject is CurveTool curve2)
                {
                    CurveParameter curveParam2 = curve2.CurveParam;
                    if (drawObject is CircleTool circle3)
                    {
                        CircleParameter circleParam3 = circle3.CircleParam;
                        UnitPoint iP5 = UnitPoint.Empty;
                        UnitPoint iP6 = UnitPoint.Empty;
                        int secondCurveCircleCount = IntersectionHelper.CurveCircleIntersection(curveParam2, circleParam3, tolerance, ref iP5, ref iP6);
                        if (secondCurveCircleCount == 0)
                        {
                            continue;
                        }
                        AddIfInnerPoint(unitPoints, firstDrawObject, drawObject, iP5, tolerance);
                        if (secondCurveCircleCount == 2)
                        {
                            AddIfInnerPoint(unitPoints, firstDrawObject, drawObject, iP6, tolerance);
                        }
                    }
                    else if (drawObject is LineTool line2)
                    {
                        LineParameter lineParam2 = line2.LineParam;
                        UnitPoint iP7 = UnitPoint.Empty;
                        UnitPoint iP8 = UnitPoint.Empty;
                        int curveLineCount = IntersectionHelper.CurveLineIntersection(curveParam2, lineParam2, tolerance, ref iP7, ref iP8);
                        if (curveLineCount == 0)
                        {
                            continue;
                        }
                        AddIfInnerPoint(unitPoints, firstDrawObject, drawObject, iP7, tolerance);
                        if (curveLineCount == 2)
                        {
                            AddIfInnerPoint(unitPoints, firstDrawObject, drawObject, iP8, tolerance);
                        }
                    }
                    else if (drawObject is CurveTool curve3)
                    {
                        CurveParameter curveParam3 = curve3.CurveParam;
                        UnitPoint iP9 = UnitPoint.Empty;
                        UnitPoint iP10 = UnitPoint.Empty;
                        int curveCurveCount = IntersectionHelper.CurveCurveIntersection(curveParam2, curveParam3, tolerance, ref iP9, ref iP10);
                        if (curveCurveCount == 0)
                        {
                            continue;
                        }
                        AddIfInnerPoint(unitPoints, firstDrawObject, drawObject, iP9, tolerance);
                        if (curveCurveCount == 2)
                        {
                            AddIfInnerPoint(unitPoints, firstDrawObject, drawObject, iP10, tolerance);
                        }
                    }
                }
                else if (firstDrawObject is LineTool line3)
                {
                    LineParameter lineParam3 = line3.LineParam;
                    if (drawObject is CircleTool circle4)
                    {
                        CircleParameter circleParam4 = circle4.CircleParam;
                        UnitPoint iP11 = UnitPoint.Empty;
                        UnitPoint iP12 = UnitPoint.Empty;
                        UnitPoint ciP3 = UnitPoint.Empty;
                        UnitPoint ciP4 = UnitPoint.Empty;
                        int secondCircleLineCount = IntersectionHelper.CircleLineIntersection(circleParam4, lineParam3, ref iP11, ref iP12, ref ciP3, ref ciP4);
                        if (secondCircleLineCount == 0)
                        {
                            continue;
                        }
                        AddIfInnerPoint(unitPoints, firstDrawObject, drawObject, iP11, tolerance);
                        if (secondCircleLineCount == 2)
                        {
                            AddIfInnerPoint(unitPoints, firstDrawObject, drawObject, iP12, tolerance);
                        }
                    }
                    else if (drawObject is LineTool line4)
                    {
                        LineParameter lineParam4 = line4.LineParam;
                        UnitPoint iP13 = UnitPoint.Empty;
                        if (IntersectionHelper.LineLineIntersection(lineParam3, lineParam4, tolerance, ref iP13) == 0)
                        {
                            continue;
                        }
                        AddIfInnerPoint(unitPoints, firstDrawObject, drawObject, iP13, tolerance);
                    }
                    else if (drawObject is CurveTool curve4)
                    {
                        CurveParameter curveParam4 = curve4.CurveParam;
                        UnitPoint iP14 = UnitPoint.Empty;
                        UnitPoint iP15 = UnitPoint.Empty;
                        int secondCurveLineCount = IntersectionHelper.CurveLineIntersection(curveParam4, lineParam3, tolerance, ref iP14, ref iP15);
                        if (secondCurveLineCount == 0)
                        {
                            continue;
                        }
                        AddIfInnerPoint(unitPoints, firstDrawObject, drawObject, iP14, tolerance);
                        if (secondCurveLineCount == 2)
                        {
                            AddIfInnerPoint(unitPoints, firstDrawObject, drawObject, iP15, tolerance);
                        }
                    }
                }
                if (unitPoints.Count <= 0)
                {
                    continue;
                }
                List<string> shapeIds = [firstDrawObject.Id, drawObject.Id];
                List<IDrawObject> shapesToDraw = [];
                for (int j = 0; j < unitPoints.Count; j++)
                {
                    IEnumerable<IDrawObject> source = CreateCrossMarker(unitPoints[j]);
                    CAMShapeTool? cAMShapeTool = CreateErrorShape(ErrorToolType.Intersection, [.. source]);
                    if (cAMShapeTool != null)
                    {
                        shapesToDraw.Add(cAMShapeTool);
                    }
                }
                List<IDrawObject> otherDrawObjects = [firstDrawObject, drawObject];
                List<IDrawObject> shapesToCheck = otherDrawObjects;
                ErrorParameter item = new(shapesToDraw, shapesToCheck);
                errorParameters.Add(item);
            }
            List<ErrorTool> errors = [];
            errorParameters.ForEach(p =>
            {
                errors.Add(new ErrorTool(p, ErrorToolType.Intersection));
            });
            return errors;
        }

        private static void AddIfInnerPoint(List<UnitPoint> unitPoints, IDrawObject firstDrawObject, IDrawObject secondDrawObject, UnitPoint unitPoint, double tolerance)
        {
            if (IsAwayFromEnds(firstDrawObject, secondDrawObject, unitPoint, tolerance))
            {
                unitPoints.Add(unitPoint);
            }
        }

        private static bool IsAwayFromEnds(IDrawObject firstDrawObject, IDrawObject secondDrawObject, UnitPoint unitPoint, double tolerance)
        {
            return !unitPoint.IsNaN && !firstDrawObject.ShapeParam.Points.First().IsConnected(unitPoint, tolerance) && !firstDrawObject.ShapeParam.Points.Last().IsConnected(unitPoint, tolerance) && !secondDrawObject.ShapeParam.Points.First().IsConnected(unitPoint, tolerance) && !secondDrawObject.ShapeParam.Points.Last().IsConnected(unitPoint, tolerance);
        }

        private List<ErrorTool> FindOpenEndErrors(List<IDrawObject> drawObjects, List<ErrorTool> errors, double toleranceValue)
        {
            List<ErrorTool> list = [];
            List<ErrorTool> source = [.. errors.Where(error => error.ErrorType == ErrorToolType.Intersection)];
            int num = drawObjects.Count;
            int processedCount = 0;
            foreach (IDrawObject otherDrawObject in drawObjects)
            {
                processedCount++;
                ThrowIfCancelled();
                ErrorDisplayTaskContext.ReportProgress(processedCount * 100 / num, detectingOpenEndMessage, detectTitle);
                if (otherDrawObject.IsCloseShape)
                {
                    continue;
                }
                List<UnitPoint> unitPoints = [];
                UnitPoint[] polylinePoints = otherDrawObject.GetPolylinePoints(isAllPoints: false);
                unitPoints.Add(polylinePoints.First());
                unitPoints.Add(polylinePoints.Last());
                List<UnitPoint> otherUnitPoints = [];
                foreach (IDrawObject thirdDrawObject in drawObjects.Where(drawObject => !IsSameId(drawObject.Id, otherDrawObject.Id)))
                {
                    if (!thirdDrawObject.IsCloseShape)
                    {
                        UnitPoint[] polylinePoints2 = thirdDrawObject.GetPolylinePoints(isAllPoints: false);
                        otherUnitPoints.Add(polylinePoints2.First());
                        otherUnitPoints.Add(polylinePoints2.Last());
                    }
                }
                List<UnitPoint> thirdUnitPoints = [];
                using (List<UnitPoint>.Enumerator enumerator = unitPoints.GetEnumerator())
                {
                    while (enumerator.MoveNext())
                    {
                        Func<UnitPoint, bool>? func = null;
                        UnitPoint otherUnitPoint = enumerator.Current;
                        func = unitPoint => unitPoint.IsConnected(otherUnitPoint, toleranceValue);
                        if (!otherUnitPoints.Any(func))
                        {
                            thirdUnitPoints.Add(otherUnitPoint);
                        }
                    }
                }
                if (thirdUnitPoints.Count <= 0)
                {
                    continue;
                }
                ErrorTool? errorTool = source.FirstOrDefault(error => error.ErrorParam.ShapeIds.Contains(otherDrawObject.Id));
                if (errorTool != null)
                {
                    List<CAMShapeTool> camShapes = [.. errorTool.ErrorParam.ShapesToDrawError.OfType<CAMShapeTool>()];
                    if (!camShapes.IsNullOrEmpty())
                    {
                        for (int shapeIndex = 0; shapeIndex < camShapes.Count; shapeIndex++)
                        {
                            CAMShapeTool cAMShapeTool = camShapes[shapeIndex];
                            if (cAMShapeTool == null || cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects.IsNullOrEmpty())
                            {
                                continue;
                            }
                            List<CloseShapeTool> closedShapeInnerObjects = cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects;
                            List<IDrawObject> otherDrawObjects = [];
                            closedShapeInnerObjects.ForEach(closeShape =>
                            {
                                otherDrawObjects.AddRange([.. closeShape.CloseShapeParam.DrawingObjects]);
                            });
                            if (otherDrawObjects.IsNullOrEmpty() || otherDrawObjects.Count != 2)
                            {
                                continue;
                            }
                            LineTool? lineTool = otherDrawObjects[0] as LineTool;
                            LineTool? line = otherDrawObjects[1] as LineTool;
                            UnitPoint secondUnitPoint = LineHelper.LinesIntersectPoint((lineTool ?? throw new UnreachableException("lineTool has no value.")).LineParam.StartPoint, lineTool.LineParam.EndPoint, (line ?? throw new UnreachableException("lineTool2 has no value.")).LineParam.StartPoint, line.LineParam.EndPoint);
                            int index = 0;
                            double nearestDistance = PointHelper.Distance(unitPoints[0], secondUnitPoint);
                            for (int pointIndex = 1; pointIndex < unitPoints.Count; pointIndex++)
                            {
                                double candidateDistance = PointHelper.Distance(unitPoints[pointIndex], secondUnitPoint);
                                if (nearestDistance > candidateDistance)
                                {
                                    index = pointIndex;
                                    nearestDistance = candidateDistance;
                                }
                            }
                            UnitPoint item = unitPoints[index];
                            _ = thirdUnitPoints.Remove(item);
                        }
                    }
                }
                List<IDrawObject> shapesToDraw = [];
                thirdUnitPoints.ForEach(p =>
                {
                    IDrawObject shape = ShapeFactory.CreateShape(CommonEnums.EShape.Circle, new CircleParameter(p, ErrorToolDimension.GetToolLength()));
                    CAMShapeTool? cAMShapeTool2 = CreateErrorShape(ErrorToolType.NotConnectedPoint, [shape]);
                    if (cAMShapeTool2 != null)
                    {
                        shapesToDraw.Add(cAMShapeTool2);
                    }
                });
                ErrorParameter errorParameter = new(shapesToDraw, [otherDrawObject]);
                list.Add(new ErrorTool(errorParameter, ErrorToolType.NotConnectedPoint));
            }
            return list;
        }

        private List<ErrorTool> FindOverlapErrors(IEnumerable<IDrawObject> drawObjects, double tolerance)
        {
            List<IDrawObject> list = [.. drawObjects];
            int num = list.Count;
            _ = new List<UnitPoint>();
            List<ErrorTool> errors = [];
            for (int i = 0; i < num; i++)
            {
                ThrowIfCancelled();
                ErrorDisplayTaskContext.ReportProgress((i + 1) * 100 / num, detectingOverlapMessage, detectTitle);
                IDrawObject shape = list[i];
                List<ErrorTool> otherErrors = OverlapErrorsOf(shape, list, tolerance);
                foreach (ErrorTool item in otherErrors)
                {
                    if (IsNewError(errors, item))
                    {
                        errors.Add(item);
                    }
                }
            }
            return errors;
        }

        private static List<ErrorTool> OverlapErrorsOf(IDrawObject target, IEnumerable<IDrawObject> drawObjects, double scanTolerance)
        {
            _ = new List<UnitPoint>();
            double tolerance = scanTolerance * CommonConstants.MMScan;
            List<ErrorTool> list = [];
            List<IDrawObject> otherDrawObjects = SortByLength(drawObjects.Where(drawObject3 => !IsSameId(drawObject3.Id, target.Id)));
            List<UnitPoint> unitPoints = [.. target.GetPolylinePoints(isAllPoints: false)];
            UnitPoint item = unitPoints.First();
            UnitPoint otherUnitPoint = unitPoints.Last();
            unitPoints.Clear();
            unitPoints.Add(item);
            unitPoints.Add(otherUnitPoint);
            for (int num = 0; num < unitPoints.Count; num++)
            {
                UnitPoint unitPoint = unitPoints[num];
                bool flag = true;
                for (int index = 0; index < otherDrawObjects.Count; index++)
                {
                    IDrawObject otherShape = otherDrawObjects[index];
                    if (num == 0 && target.ObjectType == otherShape.ObjectType && unitPoints.All(point => ShapeHelper.IsPointOnGeometry(otherShape, point, tolerance)))
                    {
                        UnitPoint thirdUnitPoint = otherShape.ShapeParam.Points.First();
                        UnitPoint fourthUnitPoint = otherShape.ShapeParam.Points.Last();
                        UnitPoint firstEnd = unitPoints.First();
                        UnitPoint lastEnd = unitPoints.Last();
                        if ((firstEnd.IsConnected(thirdUnitPoint, scanTolerance) && firstEnd.IsConnected(fourthUnitPoint, scanTolerance)) || (lastEnd.IsConnected(thirdUnitPoint, scanTolerance) && lastEnd.IsConnected(fourthUnitPoint, scanTolerance)) || (thirdUnitPoint.IsConnected(firstEnd, scanTolerance) && thirdUnitPoint.IsConnected(lastEnd, scanTolerance)) || (fourthUnitPoint.IsConnected(firstEnd, scanTolerance) && fourthUnitPoint.IsConnected(lastEnd, scanTolerance)))
                        {
                            continue;
                        }
                        UnitPoint midpoint = LineHelper.LineMidpointWhole(unitPoints[0], unitPoints[1]);
                        if (ShapeHelper.IsPointOnGeometry(otherShape, midpoint, tolerance))
                        {
                            flag = false;
                            IDrawObject drawObject = ShapeFactory.CreateShape(CommonEnums.EShape.PolygonUsingInputDialog, new PolygonParameter(midpoint, ErrorToolDimension.GetToolLength(), 3));
                            RefreshPolygonPoints((PolygonTool)drawObject);
                            CloseShapeTool closeShapeFromDrawObject2 = CloseShapeTool.CreateCloseShapeFromDrawObject(drawObject);
                            if (CAMShapeTool.CreateCAMShape(closeShapeFromDrawObject2) is { } cAMShapeTool)
                            {
                                cAMShapeTool.DrawingFillColor = "Red";
                                List<IDrawObject> shapesToDraw = [cAMShapeTool];
                                ErrorParameter errorParameter2 = new(shapesToDraw, [target, otherShape]);
                                list.Add(new ErrorTool(errorParameter2, ErrorToolType.Overlapping, isFullOverlap: true));
                            }
                            break;
                        }
                    }
                    if (ShapeHelper.IsPointOnGeometry(otherShape, unitPoint, tolerance))
                    {
                        UnitPoint[] polylinePoints = otherShape.GetPolylinePoints(isAllPoints: false);
                        if (!polylinePoints.First().EqualsInPrecision(unitPoint, 1.0) && !polylinePoints.Last().EqualsInPrecision(unitPoint, 1.0) && polylinePoints.Any(point => ShapeHelper.IsPointOnGeometry(target, point, tolerance)))
                        {
                            flag = false;
                            IDrawObject shape = ShapeFactory.CreateShape(CommonEnums.EShape.PolygonUsingInputDialog, new PolygonParameter(unitPoint, ErrorToolDimension.GetToolLength(), 3));
                            RefreshPolygonPoints((PolygonTool)shape);
                            CloseShapeTool closeShapeFromDrawObject = CloseShapeTool.CreateCloseShapeFromDrawObject(shape);
                            if (CAMShapeTool.CreateCAMShape(closeShapeFromDrawObject) is { } cAMShapeTool2)
                            {
                                cAMShapeTool2.DrawingFillColor = "Red";
                                List<IDrawObject> otherShapesToDraw = [cAMShapeTool2];
                                ErrorParameter errorParameter = new(otherShapesToDraw, [target, otherShape]);
                                list.Add(new ErrorTool(errorParameter, ErrorToolType.Overlapping));
                            }
                            break;
                        }
                    }
                }
                if (!flag)
                {
                    break;
                }
            }
            return list;
        }

        private static List<IDrawObject> CreateCrossMarker(UnitPoint unitPoint)
        {
            double toolLength = ErrorToolDimension.GetToolLength();
            UnitPoint p = unitPoint - new UnitPoint(toolLength, toolLength);
            UnitPoint p2 = unitPoint + new UnitPoint(toolLength, toolLength);
            UnitPoint p3 = unitPoint + new UnitPoint(0.0 - toolLength, toolLength);
            UnitPoint p4 = unitPoint + new UnitPoint(toolLength, 0.0 - toolLength);
            List<IDrawObject> list =
            [
                ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(p, p2)),
                ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(p3, p4)),
            ];
            return list;
        }

        private static List<IDrawObject> SortByLength(IEnumerable<IDrawObject> drawObjects)
        {
            Dictionary<IDrawObject, double> source = drawObjects.ToDictionary(drawObject => drawObject, PolylineLength);
            return [.. from pair in source
                    orderby pair.Value
                    select pair.Key];
        }

        private static double PolylineLength(IDrawObject drawObject)
        {
            UnitPoint[] polylinePoints = drawObject.GetPolylinePoints(isAllPoints: false);
            double num = 0.0;
            for (int i = 0; i < polylinePoints.Length - 1; i++)
            {
                num += PointHelper.Distance(polylinePoints[i], polylinePoints[i + 1]);
            }
            return num;
        }

        private static void RefreshPolygonPoints(PolygonTool polygon)
        {
            PolygonParameter polygonParam = polygon.PolygonParam;
            int num = 360 / polygonParam.Sides;
            UnitPoint[] array = new UnitPoint[polygonParam.Sides];
            for (int i = 0; i < polygonParam.Sides; i++)
            {
                double angleRadians = polygonParam.InclinedAngle + (i * num);
                double vertexX = polygonParam.CenterPoint.XWhole + (polygonParam.Radius * Math.Cos(ConversionHelper.DegressToRadians(angleRadians)));
                double vertexY = polygonParam.CenterPoint.YWhole + (polygonParam.Radius * Math.Sin(ConversionHelper.DegressToRadians(angleRadians)));
                ref UnitPoint reference = ref array[i];
                reference = new UnitPoint(vertexX, vertexY);
            }
            polygonParam.PolygonPoints = [.. array];
            polygonParam.PolygonPoints.Add(polygonParam.CenterPoint);
        }

        private static void UpdateDrawObjectParam(IShapeParameter param, UnitPoint ip1, UnitPoint ip2, int iCount)
        {
            if (iCount == 0 || ip1 == UnitPoint.Empty || (iCount == 0 && ip2 == UnitPoint.Empty))
            {
                return;
            }
            if (param is LineParameter)
            {
                if (iCount > 1)
                {
                    if (PointHelper.Distance(param.Points[0], ip1) < PointHelper.Distance(param.Points[1], ip1))
                    {
                        param.SetPoint(0, ip1);
                    }
                    else
                    {
                        param.SetPoint(1, ip1);
                    }
                    if (PointHelper.Distance(param.Points[0], ip2) < PointHelper.Distance(param.Points[1], ip2))
                    {
                        param.SetPoint(0, ip2);
                    }
                    else
                    {
                        param.SetPoint(1, ip2);
                    }
                    return;
                }
                if (PointHelper.Distance(param.Points[0], ip1) < PointHelper.Distance(param.Points[1], ip1))
                {
                    param.SetPoint(0, ip1);
                }
                else
                {
                    param.SetPoint(1, ip1);
                }
            }
            if (param is CurveParameter curveParameter)
            {
                if (iCount == 2)
                {
                    if (PointHelper.Distance(curveParameter.StartPoint, ip1) < PointHelper.Distance(curveParameter.EndPoint, ip1))
                    {
                        curveParameter.StartPoint = ip1;
                    }
                    else
                    {
                        curveParameter.EndPoint = ip1;
                    }
                    if (PointHelper.Distance(curveParameter.StartPoint, ip2) < PointHelper.Distance(curveParameter.EndPoint, ip2))
                    {
                        curveParameter.StartPoint = ip2;
                    }
                    else
                    {
                        curveParameter.EndPoint = ip2;
                    }
                }
                else if (PointHelper.Distance(curveParameter.StartPoint, ip1) < PointHelper.Distance(curveParameter.EndPoint, ip1))
                {
                    curveParameter.StartPoint = ip1;
                }
                else
                {
                    curveParameter.EndPoint = ip1;
                }
            }
            else
            {
                if (param is not EllipseParameter)
                {
                    return;
                }
                EllipseParameter ellipseParameter = (EllipseParameter)param;
                double num = LineHelper.LineAngle(ellipseParameter.CenterPoint, ip1);
                double pointAngle = LineHelper.LineAngle(ellipseParameter.CenterPoint, ip2);
                double startPointAngle = LineHelper.LineAngle(ellipseParameter.CenterPoint, ellipseParameter.GetRotatedStartPoint());
                double endPointAngle = LineHelper.LineAngle(ellipseParameter.CenterPoint, ellipseParameter.GetRotatedEndPoint());
                if (startPointAngle > endPointAngle)
                {
                    endPointAngle += 360.0;
                    if (num < startPointAngle)
                    {
                        num += 360.0;
                    }
                    if (pointAngle < startPointAngle)
                    {
                        pointAngle += 360.0;
                    }
                }
                if (iCount > 1)
                {
                    if (Math.Abs(num - startPointAngle) < Math.Abs(endPointAngle - num))
                    {
                        ellipseParameter.StartAngleR = num * (Math.PI / 180.0);
                        ellipseParameter.EndAngleR = pointAngle * (Math.PI / 180.0);
                    }
                    else
                    {
                        ellipseParameter.StartAngleR = pointAngle * (Math.PI / 180.0);
                        ellipseParameter.EndAngleR = num * (Math.PI / 180.0);
                    }
                }
                else if (Math.Abs(num - startPointAngle) < Math.Abs(endPointAngle - num))
                {
                    ellipseParameter.StartAngleR = num * (Math.PI / 180.0);
                }
                else
                {
                    ellipseParameter.EndAngleR = num * (Math.PI / 180.0);
                }
            }
        }

        private static void UpdateDrawObjectParam(IShapeParameter param, UnitPoint ip)
        {
            if (param is LineParameter)
            {
                if (PointHelper.Distance(param.Points[0], ip) < PointHelper.Distance(param.Points[1], ip))
                {
                    param.SetPoint(0, ip);
                }
                else
                {
                    param.SetPoint(1, ip);
                }
            }
            else if (param is CurveParameter curveParameter)
            {
                if (PointHelper.Distance(curveParameter.StartPoint, ip) < PointHelper.Distance(curveParameter.EndPoint, ip))
                {
                    curveParameter.StartPoint = ip;
                }
                else
                {
                    curveParameter.EndPoint = ip;
                }
            }
            else if (param is EllipseParameter ellipseParameter)
            {
                if (PointHelper.Distance(ellipseParameter.StartPoint, ip) < PointHelper.Distance(ellipseParameter.EndPoint, ip))
                {
                    ellipseParameter.StartAngleR = LineHelper.LineAngleR(ellipseParameter.CenterPoint, ip, 0.0);
                }
                else
                {
                    ellipseParameter.EndAngleR = LineHelper.LineAngleR(ellipseParameter.CenterPoint, ip, 0.0);
                }
            }
        }

        private static UnitPoint FindJoinPoint(IDrawObject firstDrawObject, IDrawObject secondDrawObject, UnitPoint secondUnitPoint, double halfLineWidth)
        {
            if (IsSameId(firstDrawObject.Id, secondDrawObject.Id))
            {
                return UnitPoint.Empty;
            }
            if (firstDrawObject.ObjectType != CommonEnums.EShape.Circle && secondDrawObject.ObjectType != CommonEnums.EShape.Circle)
            {
                double firstX = 0.0;
                double firstY = 0.0;
                double secondX = 0.0;
                double secondY = 0.0;
                if (firstDrawObject is CurveTool curve5)
                {
                    CurveParameter curveParam = curve5.CurveParam;
                    if (secondDrawObject is LineTool line5)
                    {
                        LineParameter lineParam = line5.LineParam;
                        UnitPoint empty = UnitPoint.Empty;
                        UnitPoint empty2 = UnitPoint.Empty;
                        if (CircleHelper.FindLineCircleIntersections(curveParam.CenterPoint.XWhole, curveParam.CenterPoint.YWhole, curveParam.Radius, lineParam.StartPoint.XWhole, lineParam.StartPoint.YWhole, lineParam.EndPoint.XWhole, lineParam.EndPoint.YWhole, ref firstX, ref firstY, ref secondX, ref secondY) == 0)
                        {
                            return LineHelper.IsFloatingPointInLine(lineParam, curveParam.StartPoint, halfLineWidth)
                                ? curveParam.StartPoint
                                : LineHelper.IsFloatingPointInLine(lineParam, curveParam.EndPoint, halfLineWidth) ? curveParam.EndPoint : UnitPoint.Empty;
                        }
                        empty = new UnitPoint(firstX, firstY);
                        empty2 = new UnitPoint(secondX, secondY);
                        return PointHelper.Distance(empty, secondUnitPoint) < PointHelper.Distance(empty2, secondUnitPoint) ? empty : empty2;
                    }
                    if (secondDrawObject is CurveTool curve6)
                    {
                        CurveParameter curveParam2 = curve6.CurveParam;
                        UnitPoint iP = UnitPoint.Empty;
                        UnitPoint iP2 = UnitPoint.Empty;
                        if (IntersectionHelper.CurveCurveIntersection(curveParam, curveParam2, halfLineWidth, ref iP, ref iP2) == 0)
                        {
                            if (ArcHelper.IsPointOnCurve(curveParam, curveParam2.StartPoint, halfLineWidth))
                            {
                                double angle = CurveParameter.PointToAngle(curveParam.CenterPoint, curveParam2.StartPoint);
                                UnitPoint unitPoint = curveParam.AnglePoint(angle);
                                double angle2 = CurveParameter.PointToAngle(curveParam2.CenterPoint, unitPoint);
                                UnitPoint otherUnitPoint = curveParam2.AnglePoint(angle2);
                                return !unitPoint.IsConnected(otherUnitPoint, 0.001) ? UnitPoint.Empty : unitPoint;
                            }
                            if (ArcHelper.IsPointOnCurve(curveParam, curveParam2.EndPoint, halfLineWidth))
                            {
                                double angle3 = CurveParameter.PointToAngle(curveParam.CenterPoint, curveParam2.EndPoint);
                                UnitPoint point = curveParam.AnglePoint(angle3);
                                double angle4 = CurveParameter.PointToAngle(curveParam2.CenterPoint, point);
                                UnitPoint thirdUnitPoint = curveParam2.AnglePoint(angle4);
                                return !point.IsConnected(thirdUnitPoint, 0.001) ? UnitPoint.Empty : point;
                            }
                        }
                        return PointHelper.Distance(iP, secondUnitPoint) < PointHelper.Distance(iP2, secondUnitPoint) ? iP : iP2;
                    }
                    if (secondDrawObject is EllipseTool ellipse2)
                    {
                        List<UnitPoint> intersectionPoint = EllipseHelper.GetIntersectionPoint(ellipse2, secondDrawObject, onEllipseOnly: false, onShapeOnly: false);
                        if (intersectionPoint.Count > 0)
                        {
                            return intersectionPoint.OrderBy(firstUnitPoint => PointHelper.Distance(firstUnitPoint, secondUnitPoint)).First();
                        }
                    }
                }
                else if (firstDrawObject is LineTool line6)
                {
                    LineParameter lineParam2 = line6.LineParam;
                    if (secondDrawObject is LineTool line7)
                    {
                        LineParameter lineParam3 = line7.LineParam;
                        UnitPoint fourthUnitPoint = UnitPoint.Empty;
                        return !LineHelper.LinesIntersect(lineParam2.StartPoint, lineParam2.EndPoint, lineParam3.StartPoint, lineParam3.EndPoint, ref fourthUnitPoint, requireOnFirst: true, requireOnSecond: true)
                            ? LineHelper.IsFloatingPointInLine(lineParam2, lineParam3.StartPoint, halfLineWidth)
                                ? lineParam2.StartPoint
                                : LineHelper.IsFloatingPointInLine(lineParam2, lineParam3.EndPoint, halfLineWidth) ? lineParam2.EndPoint : UnitPoint.Empty
                            : fourthUnitPoint;
                    }
                    if (secondDrawObject is CurveTool curve7)
                    {
                        CurveParameter curveParam3 = curve7.CurveParam;
                        UnitPoint empty3 = UnitPoint.Empty;
                        UnitPoint empty4 = UnitPoint.Empty;
                        if (CircleHelper.FindLineCircleIntersections(curveParam3.CenterPoint.XWhole, curveParam3.CenterPoint.YWhole, curveParam3.Radius, lineParam2.StartPoint.XWhole, lineParam2.StartPoint.YWhole, lineParam2.EndPoint.XWhole, lineParam2.EndPoint.YWhole, ref firstX, ref firstY, ref secondX, ref secondY) == 0)
                        {
                            return LineHelper.IsFloatingPointInLine(lineParam2, curveParam3.StartPoint, halfLineWidth)
                                ? curveParam3.StartPoint
                                : LineHelper.IsFloatingPointInLine(lineParam2, curveParam3.EndPoint, halfLineWidth) ? curveParam3.EndPoint : UnitPoint.Empty;
                        }
                        empty3 = new UnitPoint(firstX, firstY);
                        empty4 = new UnitPoint(secondX, secondY);
                        return PointHelper.Distance(empty3, secondUnitPoint) < PointHelper.Distance(empty4, secondUnitPoint) ? empty3 : empty4;
                    }
                    if (secondDrawObject is EllipseTool ellipse3)
                    {
                        List<UnitPoint> intersectionPoint2 = EllipseHelper.GetIntersectionPoint(ellipse3, secondDrawObject, onEllipseOnly: false, onShapeOnly: false);
                        if (intersectionPoint2.Count > 0)
                        {
                            return intersectionPoint2.OrderBy(candidate => PointHelper.Distance(candidate, secondUnitPoint)).First();
                        }
                    }
                }
                else if (firstDrawObject is EllipseTool ellipse4)
                {
                    List<UnitPoint> intersectionPoint3 = EllipseHelper.GetIntersectionPoint(ellipse4, secondDrawObject, onEllipseOnly: false, onShapeOnly: false);
                    if (intersectionPoint3.Count > 0)
                    {
                        return intersectionPoint3.OrderBy(candidate => PointHelper.Distance(candidate, secondUnitPoint)).First();
                    }
                }
                return UnitPoint.Empty;
            }
            return UnitPoint.Empty;
        }

        private static List<List<IDrawObject>> GroupConnectedShapes(List<IDrawObject> shapes, double tolerance)
        {
            List<List<IDrawObject>> list = [];
            shapes = ShapeHelper.ConvertShapesToLinesAndCurvesCAD(shapes);
            _ = shapes.Count;
            while (shapes.Count > 0)
            {
                List<IDrawObject> drawObjects = [];
                UnitPoint unitPoint = shapes[0].ShapeParam.Points.First();
                UnitPoint otherUnitPoint = shapes[0].ShapeParam.Points.Last();
                drawObjects.Add(shapes[0]);
                shapes.RemoveAt(0);
                for (int i = 0; i < shapes.Count; i++)
                {
                    if (otherUnitPoint.IsConnected(unitPoint))
                    {
                        break;
                    }
                    IDrawObject drawObject = shapes[i];
                    UnitPoint thirdUnitPoint = drawObject.ShapeParam.Points.First();
                    UnitPoint fourthUnitPoint = drawObject.ShapeParam.Points.Last();
                    if (otherUnitPoint.IsConnected(thirdUnitPoint, tolerance))
                    {
                        otherUnitPoint = fourthUnitPoint;
                        drawObjects.Add(drawObject);
                        shapes.RemoveAt(i);
                        i = -1;
                    }
                    else if (otherUnitPoint.IsConnected(fourthUnitPoint, tolerance))
                    {
                        otherUnitPoint = thirdUnitPoint;
                        drawObject.ShapeParam.ChangeParameterOrder();
                        drawObjects.Add(drawObject);
                        shapes.RemoveAt(i);
                        i = -1;
                    }
                }
                for (int j = 0; j < shapes.Count; j++)
                {
                    if (otherUnitPoint.IsConnected(unitPoint))
                    {
                        break;
                    }
                    IDrawObject otherDrawObject = shapes[j];
                    UnitPoint startPoint = otherDrawObject.ShapeParam.Points.First();
                    UnitPoint endPoint = otherDrawObject.ShapeParam.Points.Last();
                    if (unitPoint.IsConnected(startPoint, tolerance))
                    {
                        unitPoint = endPoint;
                        otherDrawObject.ShapeParam.ChangeParameterOrder();
                        drawObjects.Insert(0, otherDrawObject);
                        shapes.RemoveAt(j);
                        j = -1;
                    }
                    else if (unitPoint.IsConnected(endPoint, tolerance))
                    {
                        unitPoint = startPoint;
                        drawObjects.Insert(0, otherDrawObject);
                        shapes.RemoveAt(j);
                        j = -1;
                    }
                }
                list.Add(drawObjects);
            }
            _ = list.RemoveAll(chain => chain.Count == 1 && chain[0] is { ObjectType: CommonEnums.EShape.Line, ShapeParam: LineParameter line } && line.Length - tolerance <= 0.0);
            return list;
        }

        private bool CorrectErrors(CommonCanvas commonCanvas, double userTolerance)
        {
            try
            {
                List<ContourErrorTool> list = [.. commonCanvas.DataModel.BackgroundLayer.Objects.Where(shape => shape.ObjectType == CommonEnums.EShape.ErrorTool).OfType<ContourErrorTool>()];
                List<ErrorTool> errors2 = [.. commonCanvas.DataModel.BackgroundLayer.Objects.Where(shape => shape.ObjectType == CommonEnums.EShape.ErrorTool).OfType<ErrorTool>()];
                List<ErrorTool> errors = [.. errors2.Where(errorTool => errorTool.ErrorType == ErrorToolType.Overlapping)];
                List<IDrawObject> drawObjects = [.. from shape in commonCanvas.DataModel.GetSelectedObjects(CommonEnums.EShape.Dimension, CommonEnums.EShape.Image).ToList().GetFilterCloseShapeIDrawObjects()
                                           where Utils.CalculatePerimeter(shape) <= 0.0
                                           select shape];
                drawObjects.ForEach(commonCanvas.DataModel.DeleteObject);
                drawObjects.ForEach(commonCanvas.DataModel.RemoveFromSelectedObjectList);
                List<IDrawObject> otherDrawObjects = [];
                commonCanvas.DataModel.SelectedObjects.ToList().GetFilterCloseShapeIDrawObjects().ForEach(shape =>
                {
                    IDrawObject otherDrawObject = shape.Clone();
                    otherDrawObject.Id = shape.Id;
                    otherDrawObject.OperationMode = shape.OperationMode;
                    otherDrawObjects.Add(otherDrawObject);
                });
                _ = errors2.RemoveAll(errorTool => !otherDrawObjects.Any(shape => IsSameId(shape.Id, errorTool.ErrorParam.ShapeIds[0])));
                _ = list.RemoveAll(contourError => !otherDrawObjects.Any(shape => IsSameId(shape.Id, contourError.ErrorParameter.ErrorDrawingObjects[0].Id)));
                otherDrawObjects = otherDrawObjects.FilterCloseShapeIDrawObjects();
                float simplifyTolerance = Convert.ToSingle(0.1 * CommonConstants.MMScan);
                List<List<IDrawObject>> thirdDrawObjects = GroupConnectedShapes(otherDrawObjects, simplifyTolerance);
                List<IDrawObject> fourthDrawObjects = [];
                thirdDrawObjects.ForEach(group =>
                {
                    fourthDrawObjects.AddRange(DouglasPeucker.DouglasPeuckerSimplify(group, simplifyTolerance));
                });
                otherDrawObjects = fourthDrawObjects;
                otherDrawObjects = ShapeHelper.ConvertShapesToLinesAndCurvesCAD(otherDrawObjects);
                errors = FindOverlapErrors(otherDrawObjects, overlapTolerance);
                foreach (ErrorTool error in errors)
                {
                    if (error.IsFullOverlap)
                    {
                        IDrawObject? drawObject = otherDrawObjects.FirstOrDefault(shape => IsSameId(shape.Id, error.ErrorParam.ShapesToCheckError.First().Id));
                        if (drawObject != null)
                        {
                            _ = errors2.Remove(error);
                            _ = otherDrawObjects.Remove(drawObject);
                        }
                    }
                }
                TrimIntersections(otherDrawObjects, trimTolerance);
                CloseOpenEnds(otherDrawObjects, ref errors2, userTolerance);
                for (int num = 0; num < otherDrawObjects.Count; num++)
                {
                    IDrawObject thirdDrawObject = otherDrawObjects[num];
                    if (thirdDrawObject.ObjectType == CommonEnums.EShape.Curve)
                    {
                        CurveParameter curveParameter = (CurveParameter)thirdDrawObject.ShapeParam;
                        if (curveParameter.Direction == CommonEnums.EArc3PDirection.kCW)
                        {
                            curveParameter.ChangeParameterOrder();
                        }
                        otherDrawObjects.RemoveAt(num);
                        IDrawObject item = ShapeFactory.CreateShape(CommonEnums.EShape.Arc, new ArcParameter(curveParameter.CenterPoint, curveParameter.Radius, curveParameter.StartAngle, curveParameter.EndAngle));
                        otherDrawObjects.Insert(num, item);
                    }
                }
                List<CloseShapeTool> closedShapes = CloseShapeTool.GetClosedShapes(otherDrawObjects, userTolerance);
                if (closedShapes.Count == 0)
                {
                    return false;
                }
                commonCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
                commonCanvas.DataModel.SelectedObjects.ToList().GetFilterCloseShapeIDrawObjects().ForEach(commonCanvas.DataModel.DeleteObject);
                if (!errors2.IsNullOrEmpty())
                {
                    errors2.ForEach(commonCanvas.DataModel.BackgroundLayer.DeleteObject);
                }
                if (!list.IsNullOrEmpty())
                {
                    list.ForEach(commonCanvas.DataModel.BackgroundLayer.DeleteObject);
                }
                commonCanvas.DataModel.RemoveSelectedObjects();
                commonCanvas.DataModel.AddObjects(commonCanvas.DataModel.ActiveLayer, otherDrawObjects);
                otherDrawObjects.ForEach(commonCanvas.DataModel.AddObjectToSelectedList);
                commonCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
                return true;
            }
            catch (Exception)
            {
                throw;
            }
        }

        private void CloseOpenEnds(List<IDrawObject> drawObjects, ref List<ErrorTool> errors, double halfLineWidth)
        {
            List<ErrorTool> list = FindOpenEndErrors(drawObjects, errors, openEndTolerance);
            int count = list.Count;
            int num = 0;
            using List<ErrorTool>.Enumerator enumerator = list.GetEnumerator();
            while (enumerator.MoveNext())
            {
                Func<IDrawObject, bool>? func = null;
                ErrorTool error = enumerator.Current;
                num++;
                ThrowIfCancelled();
                ErrorDisplayTaskContext.ReportProgress(num * 100 / count, resolvingOpenEndMessage, fixTitle);
                func = drawObject => IsSameId(drawObject.Id, error.ErrorParam.ShapesToCheckError.First().Id);
                IDrawObject? firstDrawObject = drawObjects.FirstOrDefault(func);
                if (firstDrawObject == null)
                {
                    continue;
                }
                UnitPoint[] polylinePoints = firstDrawObject.GetPolylinePoints(isAllPoints: false);
                UnitPoint firstPoint = polylinePoints.First();
                UnitPoint unitPoint = polylinePoints.Last();
                _ = new List<UnitPoint>();
                foreach (IDrawObject item in drawObjects.Where(drawObject => !IsSameId(drawObject.Id, firstDrawObject.Id)))
                {
                    if (item.IsCloseShape)
                    {
                        continue;
                    }
                    polylinePoints = item.GetPolylinePoints(isAllPoints: false);
                    UnitPoint otherUnitPoint = polylinePoints.First();
                    UnitPoint thirdUnitPoint = polylinePoints.Last();
                    if (otherUnitPoint.IsConnected(firstPoint, halfLineWidth) || thirdUnitPoint.IsConnected(firstPoint, halfLineWidth))
                    {
                        UnitPoint ip = FindJoinPoint(firstDrawObject, item, firstPoint, halfLineWidth);
                        if (!ip.IsEmpty)
                        {
                            UpdateDrawObjectParam(firstDrawObject.ShapeParam, ip);
                            UpdateDrawObjectParam(item.ShapeParam, ip);
                            _ = errors.Remove(error);
                            polylinePoints = firstDrawObject.GetPolylinePoints(isAllPoints: false);
                            firstPoint = polylinePoints.First();
                            unitPoint = polylinePoints.Last();
                            polylinePoints = item.GetPolylinePoints(isAllPoints: false);
                            otherUnitPoint = polylinePoints.First();
                            thirdUnitPoint = polylinePoints.Last();
                        }
                    }
                    if (otherUnitPoint.IsConnected(unitPoint, halfLineWidth) || thirdUnitPoint.IsConnected(unitPoint, halfLineWidth))
                    {
                        UnitPoint ip2 = FindJoinPoint(firstDrawObject, item, unitPoint, halfLineWidth);
                        if (!ip2.IsEmpty)
                        {
                            UpdateDrawObjectParam(firstDrawObject.ShapeParam, ip2);
                            UpdateDrawObjectParam(item.ShapeParam, ip2);
                            _ = errors.Remove(error);
                            polylinePoints = firstDrawObject.GetPolylinePoints(isAllPoints: false);
                            firstPoint = polylinePoints.First();
                            unitPoint = polylinePoints.Last();
                            polylinePoints = item.GetPolylinePoints(isAllPoints: false);
                            otherUnitPoint = polylinePoints.First();
                            thirdUnitPoint = polylinePoints.Last();
                        }
                    }
                }
            }
        }

        private void TrimIntersections(List<IDrawObject> drawObjects, double tolerance)
        {
            int count = drawObjects.Count;
            for (int i = 0; i < count; i++)
            {
                ThrowIfCancelled();
                ErrorDisplayTaskContext.ReportProgress((i + 100) / count, resolvingIntersectionMessage, fixTitle);
                IDrawObject drawObject = drawObjects[i];
                for (int j = 0; j < count; j++)
                {
                    ThrowIfCancelled();
                    IDrawObject otherDrawObject = drawObjects[j];
                    if (i == j)
                    {
                        continue;
                    }
                    if (drawObject is CircleTool circle5)
                    {
                        CircleParameter circleParam = circle5.CircleParam;
                        if (otherDrawObject is CircleTool)
                        {
                            continue;
                        }
                        if (otherDrawObject is LineTool line8)
                        {
                            LineParameter lineParam = line8.LineParam;
                            UnitPoint iP = UnitPoint.Empty;
                            UnitPoint iP2 = UnitPoint.Empty;
                            UnitPoint ciP = UnitPoint.Empty;
                            UnitPoint ciP2 = UnitPoint.Empty;
                            int num = IntersectionHelper.CircleLineIntersection(circleParam, lineParam, ref iP, ref iP2, ref ciP, ref ciP2);
                            if (num != 0)
                            {
                                UpdateDrawObjectParam(lineParam, iP, iP2, num);
                            }
                        }
                        else if (otherDrawObject is CurveTool curve8)
                        {
                            CurveParameter curveParam = curve8.CurveParam;
                            UnitPoint iP3 = UnitPoint.Empty;
                            UnitPoint iP4 = UnitPoint.Empty;
                            int curveCircleCount = IntersectionHelper.CurveCircleIntersection(curveParam, circleParam, tolerance, ref iP3, ref iP4);
                            if (curveCircleCount != 0)
                            {
                                UpdateDrawObjectParam(curveParam, iP3, iP4, curveCircleCount);
                            }
                        }
                    }
                    else if (drawObject is CurveTool curve9)
                    {
                        CurveParameter curveParam2 = curve9.CurveParam;
                        if (otherDrawObject is CircleTool circle6)
                        {
                            CircleParameter circleParam2 = circle6.CircleParam;
                            UnitPoint iP5 = UnitPoint.Empty;
                            UnitPoint iP6 = UnitPoint.Empty;
                            int secondCurveCircleCount = IntersectionHelper.CurveCircleIntersection(curveParam2, circleParam2, tolerance, ref iP5, ref iP6);
                            if (secondCurveCircleCount != 0)
                            {
                                UpdateDrawObjectParam(curveParam2, iP5, iP6, secondCurveCircleCount);
                            }
                        }
                        else if (otherDrawObject is LineTool line9)
                        {
                            LineParameter lineParam2 = line9.LineParam;
                            UnitPoint iP7 = UnitPoint.Empty;
                            UnitPoint iP8 = UnitPoint.Empty;
                            int curveLineCount = IntersectionHelper.CurveLineIntersection(curveParam2, lineParam2, tolerance, ref iP7, ref iP8);
                            if (curveLineCount != 0)
                            {
                                UpdateDrawObjectParam(curveParam2, iP7, iP8, curveLineCount);
                                UpdateDrawObjectParam(lineParam2, iP7, iP8, curveLineCount);
                            }
                        }
                        else
                        {
                            if (otherDrawObject is not CurveTool curveTool)
                            {
                                continue;
                            }
                            CurveParameter curveParam3 = curveTool.CurveParam;
                            UnitPoint iP9 = UnitPoint.Empty;
                            UnitPoint iP10 = UnitPoint.Empty;
                            int curveCurveCount = IntersectionHelper.CurveCurveIntersection(curveParam2, curveParam3, tolerance, ref iP9, ref iP10);
                            if (curveCurveCount == 0)
                            {
                                if (!curveParam2.CenterPoint.IsEqual(curveParam3.CenterPoint) || !curveParam2.Radius.EqualsInPrecision4(curveParam3.Radius))
                                {
                                    continue;
                                }
                                if (curveParam2.IsAngleOnCurve(curveParam3.StartAngle, tolerance))
                                {
                                    iP9 = curveParam3.StartPoint;
                                    curveCurveCount = 1;
                                }
                                else if (curveParam2.IsAngleOnCurve(curveParam3.EndAngle, tolerance))
                                {
                                    iP9 = curveParam3.EndPoint;
                                    curveCurveCount = 1;
                                }
                            }
                            UpdateDrawObjectParam(curveParam2, iP9, iP10, curveCurveCount);
                            UpdateDrawObjectParam(curveParam3, iP9, iP10, curveCurveCount);
                        }
                    }
                    else if (drawObject is LineTool line10)
                    {
                        LineParameter lineParam3 = line10.LineParam;
                        if (otherDrawObject is CircleTool circle7)
                        {
                            CircleParameter circleParam3 = circle7.CircleParam;
                            UnitPoint iP11 = UnitPoint.Empty;
                            UnitPoint iP12 = UnitPoint.Empty;
                            UnitPoint ciP3 = UnitPoint.Empty;
                            UnitPoint ciP4 = UnitPoint.Empty;
                            int circleLineCount = IntersectionHelper.CircleLineIntersection(circleParam3, lineParam3, ref iP11, ref iP12, ref ciP3, ref ciP4);
                            if (circleLineCount != 0)
                            {
                                UpdateDrawObjectParam(lineParam3, iP11, iP12, circleLineCount);
                            }
                        }
                        else if (otherDrawObject is LineTool line11)
                        {
                            LineParameter lineParam4 = line11.LineParam;
                            UnitPoint iP13 = UnitPoint.Empty;
                            int lineLineCount = IntersectionHelper.LineLineIntersection(lineParam3, lineParam4, tolerance, ref iP13);
                            if (lineLineCount != 0)
                            {
                                if (lineLineCount == 2)
                                {
                                    iP13 = LineHelper.IsFloatingPointInLine(lineParam3, lineParam4.StartPoint, tolerance) ? lineParam4.StartPoint : lineParam4.EndPoint;
                                    lineLineCount = 1;
                                }
                                UpdateDrawObjectParam(lineParam3, iP13, UnitPoint.Empty, lineLineCount);
                                UpdateDrawObjectParam(lineParam4, iP13, UnitPoint.Empty, lineLineCount);
                            }
                        }
                        else if (otherDrawObject is CurveTool curve10)
                        {
                            CurveParameter curveParam4 = curve10.CurveParam;
                            UnitPoint iP14 = UnitPoint.Empty;
                            UnitPoint iP15 = UnitPoint.Empty;
                            int secondCurveLineCount = IntersectionHelper.CurveLineIntersection(curveParam4, lineParam3, tolerance, ref iP14, ref iP15);
                            if (secondCurveLineCount != 0)
                            {
                                UpdateDrawObjectParam(lineParam3, iP14, iP15, secondCurveLineCount);
                                UpdateDrawObjectParam(curveParam4, iP14, iP15, secondCurveLineCount);
                            }
                        }
                    }
                    else
                    {
                        if (drawObject is not EllipseTool ellipse)
                        {
                            continue;
                        }
                        List<UnitPoint> intersectionPoint = EllipseHelper.GetIntersectionPoint(ellipse, otherDrawObject, onEllipseOnly: true, onShapeOnly: true);
                        if (intersectionPoint.Count != 0)
                        {
                            intersectionPoint = [.. intersectionPoint.OrderBy(unitPoint => LineHelper.LineAngle(ellipse.EllipseParam.CenterPoint, unitPoint))];
                            UnitPoint ip = intersectionPoint.First();
                            UnitPoint ip2 = intersectionPoint.Last();
                            UpdateDrawObjectParam(drawObject.ShapeParam, ip, ip2, intersectionPoint.Count);
                            UpdateDrawObjectParam(otherDrawObject.ShapeParam, ip, ip2, intersectionPoint.Count);
                        }
                    }
                }
            }
        }

        public static List<IDrawObject>? CorrectObjectsForCloseshape(IList<IDrawObject> sourceObjects, double tolerance)
        {
            List<IDrawObject> collection = [.. sourceObjects.Where(drawObject4 => drawObject4.OperationMode.Mode is CommonEnums.EOperationMode.Marking or CommonEnums.EOperationMode.OpenShape)];
            List<IDrawObject> list = [.. from drawObject3 in sourceObjects.GetFilterCloseShapeIDrawObjects()
                                      where Utils.CalculatePerimeter(drawObject3) <= 0.0
                                      select drawObject3];
            list.ForEach(item =>
            {
                _ = sourceObjects.Remove(item);
            });
            List<IDrawObject> drawObjects = [];
            sourceObjects.ToList().GetFilterCloseShapeIDrawObjects().ForEach(drawObject5 =>
            {
                IDrawObject otherDrawObject = drawObject5.Clone();
                otherDrawObject.Id = drawObject5.Id;
                otherDrawObject.OperationMode = drawObject5.OperationMode;
                drawObjects.Add(otherDrawObject);
            });
            drawObjects = drawObjects.FilterCloseShapeIDrawObjects();
            float simplifyTolerance = Convert.ToSingle(0.1 * CommonConstants.MMScan);
            List<List<IDrawObject>> otherDrawObjects = GroupConnectedShapes(drawObjects, simplifyTolerance);
            List<IDrawObject> thirdDrawObjects = [];
            otherDrawObjects.ForEach(group =>
            {
                thirdDrawObjects.AddRange(DouglasPeucker.DouglasPeuckerSimplify(group, simplifyTolerance));
            });
            drawObjects = thirdDrawObjects;
            drawObjects = ShapeHelper.ConvertShapesToLinesAndCurvesCAD(drawObjects);
            List<IDrawObject> fourthDrawObjects = [.. drawObjects];
            int num = fourthDrawObjects.Count;
            _ = new List<UnitPoint>();
            List<ErrorTool> errors = [];
            for (int index = 0; index < num; index++)
            {
                IDrawObject drawObject2 = fourthDrawObjects[index];
                List<ErrorTool> otherErrors = OverlapErrorsOf(drawObject2, fourthDrawObjects, tolerance);
                foreach (ErrorTool item in otherErrors)
                {
                    if (IsNewError(errors, item))
                    {
                        errors.Add(item);
                    }
                }
            }
            foreach (ErrorTool error in errors)
            {
                if (error.IsFullOverlap)
                {
                    IDrawObject? drawObject = drawObjects.FirstOrDefault(drawObject4 => IsSameId(drawObject4.Id, error.ErrorParam.ShapesToCheckError.First().Id));
                    if (drawObject != null)
                    {
                        _ = drawObjects.Remove(drawObject);
                    }
                }
            }
            num = drawObjects.Count;
            for (int firstIndex = 0; firstIndex < num; firstIndex++)
            {
                IDrawObject thirdDrawObject = drawObjects[firstIndex];
                for (int secondIndex = 0; secondIndex < num; secondIndex++)
                {
                    IDrawObject fourthDrawObject = drawObjects[secondIndex];
                    if (firstIndex == secondIndex)
                    {
                        continue;
                    }
                    if (thirdDrawObject is CircleTool circle8)
                    {
                        CircleParameter circleParam = circle8.CircleParam;
                        if (fourthDrawObject is CircleTool)
                        {
                            continue;
                        }
                        if (fourthDrawObject is LineTool line12)
                        {
                            LineParameter lineParam = line12.LineParam;
                            UnitPoint iP = UnitPoint.Empty;
                            UnitPoint iP2 = UnitPoint.Empty;
                            UnitPoint ciP = UnitPoint.Empty;
                            UnitPoint ciP2 = UnitPoint.Empty;
                            int circleLineCount = IntersectionHelper.CircleLineIntersection(circleParam, lineParam, ref iP, ref iP2, ref ciP, ref ciP2);
                            if (circleLineCount != 0)
                            {
                                UpdateDrawObjectParam(lineParam, iP, iP2, circleLineCount);
                            }
                        }
                        else if (fourthDrawObject is CurveTool curve11)
                        {
                            CurveParameter curveParam = curve11.CurveParam;
                            UnitPoint iP3 = UnitPoint.Empty;
                            UnitPoint iP4 = UnitPoint.Empty;
                            int curveCircleCount = IntersectionHelper.CurveCircleIntersection(curveParam, circleParam, tolerance, ref iP3, ref iP4);
                            if (curveCircleCount != 0)
                            {
                                UpdateDrawObjectParam(curveParam, iP3, iP4, curveCircleCount);
                            }
                        }
                    }
                    else if (thirdDrawObject is CurveTool curve12)
                    {
                        CurveParameter curveParam2 = curve12.CurveParam;
                        if (fourthDrawObject is CircleTool circle9)
                        {
                            CircleParameter circleParam2 = circle9.CircleParam;
                            UnitPoint iP5 = UnitPoint.Empty;
                            UnitPoint iP6 = UnitPoint.Empty;
                            int secondCurveCircleCount = IntersectionHelper.CurveCircleIntersection(curveParam2, circleParam2, tolerance, ref iP5, ref iP6);
                            if (secondCurveCircleCount != 0)
                            {
                                UpdateDrawObjectParam(curveParam2, iP5, iP6, secondCurveCircleCount);
                            }
                        }
                        else if (fourthDrawObject is LineTool line13)
                        {
                            LineParameter lineParam2 = line13.LineParam;
                            UnitPoint iP7 = UnitPoint.Empty;
                            UnitPoint iP8 = UnitPoint.Empty;
                            int curveLineCount = IntersectionHelper.CurveLineIntersection(curveParam2, lineParam2, tolerance, ref iP7, ref iP8);
                            if (curveLineCount != 0)
                            {
                                UpdateDrawObjectParam(curveParam2, iP7, iP8, curveLineCount);
                                UpdateDrawObjectParam(lineParam2, iP7, iP8, curveLineCount);
                            }
                        }
                        else
                        {
                            if (fourthDrawObject is not CurveTool curveTool)
                            {
                                continue;
                            }
                            CurveParameter curveParam3 = curveTool.CurveParam;
                            UnitPoint iP9 = UnitPoint.Empty;
                            UnitPoint iP10 = UnitPoint.Empty;
                            int curveCurveCount = IntersectionHelper.CurveCurveIntersection(curveParam2, curveParam3, tolerance, ref iP9, ref iP10);
                            if (curveCurveCount == 0)
                            {
                                if (!curveParam2.CenterPoint.IsEqual(curveParam3.CenterPoint) || !curveParam2.Radius.EqualsInPrecision4(curveParam3.Radius))
                                {
                                    continue;
                                }
                                if (curveParam2.IsAngleOnCurve(curveParam3.StartAngle, tolerance))
                                {
                                    iP9 = curveParam3.StartPoint;
                                    curveCurveCount = 1;
                                }
                                else if (curveParam2.IsAngleOnCurve(curveParam3.EndAngle, tolerance))
                                {
                                    iP9 = curveParam3.EndPoint;
                                    curveCurveCount = 1;
                                }
                            }
                            UpdateDrawObjectParam(curveParam2, iP9, iP10, curveCurveCount);
                            UpdateDrawObjectParam(curveParam3, iP9, iP10, curveCurveCount);
                        }
                    }
                    else
                    {
                        if (thirdDrawObject is not LineTool lineTool)
                        {
                            continue;
                        }
                        LineParameter lineParam3 = lineTool.LineParam;
                        if (fourthDrawObject is CircleTool circle10)
                        {
                            CircleParameter circleParam3 = circle10.CircleParam;
                            UnitPoint iP11 = UnitPoint.Empty;
                            UnitPoint iP12 = UnitPoint.Empty;
                            UnitPoint ciP3 = UnitPoint.Empty;
                            UnitPoint ciP4 = UnitPoint.Empty;
                            int secondCircleLineCount = IntersectionHelper.CircleLineIntersection(circleParam3, lineParam3, ref iP11, ref iP12, ref ciP3, ref ciP4);
                            if (secondCircleLineCount != 0)
                            {
                                UpdateDrawObjectParam(lineParam3, iP11, iP12, secondCircleLineCount);
                            }
                        }
                        else if (fourthDrawObject is LineTool line14)
                        {
                            LineParameter lineParam4 = line14.LineParam;
                            UnitPoint iP13 = UnitPoint.Empty;
                            int lineLineCount = IntersectionHelper.LineLineIntersection(lineParam3, lineParam4, tolerance, ref iP13);
                            if (lineLineCount != 0)
                            {
                                if (lineLineCount == 2)
                                {
                                    iP13 = LineHelper.IsFloatingPointInLine(lineParam3, lineParam4.StartPoint, tolerance) ? lineParam4.StartPoint : lineParam4.EndPoint;
                                    lineLineCount = 1;
                                }
                                UpdateDrawObjectParam(lineParam3, iP13, UnitPoint.Empty, lineLineCount);
                                UpdateDrawObjectParam(lineParam4, iP13, UnitPoint.Empty, lineLineCount);
                            }
                        }
                        else if (fourthDrawObject is CurveTool curve13)
                        {
                            CurveParameter curveParam4 = curve13.CurveParam;
                            UnitPoint iP14 = UnitPoint.Empty;
                            UnitPoint iP15 = UnitPoint.Empty;
                            int secondCurveLineCount = IntersectionHelper.CurveLineIntersection(curveParam4, lineParam3, tolerance, ref iP14, ref iP15);
                            if (secondCurveLineCount != 0)
                            {
                                UpdateDrawObjectParam(lineParam3, iP14, iP15, secondCurveLineCount);
                                UpdateDrawObjectParam(curveParam4, iP14, iP15, secondCurveLineCount);
                            }
                        }
                    }
                }
            }
            List<ErrorTool> thirdErrors = [];
            BridgeOpenEnds(drawObjects, ref thirdErrors, tolerance);
            List<CloseShapeTool> closedShapes = CloseShapeTool.GetClosedShapes(drawObjects, tolerance);
            if (closedShapes.Count == 0)
            {
                return null;
            }
            drawObjects.AddRange(collection);
            return drawObjects;
        }

        private static List<ErrorTool> FindRemainingOpenEnds(List<IDrawObject> drawObjects, List<ErrorTool> errors, double tolerance)
        {
            List<ErrorTool> list = [];
            List<ErrorTool> source = [.. errors.Where(error => error.ErrorType == ErrorToolType.Intersection)];
            foreach (IDrawObject otherDrawObject in drawObjects)
            {
                if (otherDrawObject.IsCloseShape)
                {
                    continue;
                }
                List<UnitPoint> unitPoints = [];
                UnitPoint[] polylinePoints = otherDrawObject.GetPolylinePoints(isAllPoints: false);
                unitPoints.Add(polylinePoints.First());
                unitPoints.Add(polylinePoints.Last());
                List<UnitPoint> otherUnitPoints = [];
                foreach (IDrawObject thirdDrawObject in drawObjects.Where(drawObject => !IsSameId(drawObject.Id, otherDrawObject.Id)))
                {
                    if (!thirdDrawObject.IsCloseShape)
                    {
                        UnitPoint[] polylinePoints2 = thirdDrawObject.GetPolylinePoints(isAllPoints: false);
                        otherUnitPoints.Add(polylinePoints2.First());
                        otherUnitPoints.Add(polylinePoints2.Last());
                    }
                }
                List<UnitPoint> thirdUnitPoints = [];
                using (List<UnitPoint>.Enumerator enumerator = unitPoints.GetEnumerator())
                {
                    while (enumerator.MoveNext())
                    {
                        Func<UnitPoint, bool>? func = null;
                        UnitPoint otherUnitPoint = enumerator.Current;
                        func = unitPoint => unitPoint.IsConnected(otherUnitPoint, tolerance);
                        if (!otherUnitPoints.Any(func))
                        {
                            thirdUnitPoints.Add(otherUnitPoint);
                        }
                    }
                }
                if (thirdUnitPoints.Count <= 0)
                {
                    continue;
                }
                ErrorTool? errorTool = source.FirstOrDefault(error => error.ErrorParam.ShapeIds.Contains(otherDrawObject.Id));
                if (errorTool != null)
                {
                    LineTool? lineTool = errorTool.ErrorParam.ShapesToDrawError[0] as LineTool;
                    LineTool? line = errorTool.ErrorParam.ShapesToDrawError[1] as LineTool;
                    UnitPoint secondUnitPoint = LineHelper.LinesIntersectPoint((lineTool ?? throw new UnreachableException("lineTool has no value.")).LineParam.StartPoint, lineTool.LineParam.EndPoint, (line ?? throw new UnreachableException("lineTool2 has no value.")).LineParam.StartPoint, line.LineParam.EndPoint);
                    int index = 0;
                    double num = PointHelper.Distance(unitPoints[0], secondUnitPoint);
                    for (int pointIndex = 1; pointIndex < unitPoints.Count; pointIndex++)
                    {
                        double distance = PointHelper.Distance(unitPoints[pointIndex], secondUnitPoint);
                        if (num > distance)
                        {
                            index = pointIndex;
                            num = distance;
                        }
                    }
                    UnitPoint item = unitPoints[index];
                    _ = thirdUnitPoints.Remove(item);
                }
                List<IDrawObject> shapesToDraw = [];
                thirdUnitPoints.ForEach(p =>
                {
                    IDrawObject shape = ShapeFactory.CreateShape(CommonEnums.EShape.Circle, new CircleParameter(p, ErrorToolDimension.GetToolLength()));
                    CAMShapeTool? cAMShapeTool = CreateErrorShape(ErrorToolType.NotConnectedPoint, [shape]);
                    if (cAMShapeTool != null)
                    {
                        shapesToDraw.Add(cAMShapeTool);
                    }
                });
                ErrorParameter errorParameter = new(shapesToDraw, [otherDrawObject]);
                list.Add(new ErrorTool(errorParameter, ErrorToolType.NotConnectedPoint));
            }
            return list;
        }

        private static void BridgeOpenEnds(List<IDrawObject> drawObjects, ref List<ErrorTool> errors, double tolerance)
        {
            List<ErrorTool> list = FindRemainingOpenEnds(drawObjects, errors, tolerance);
            if (list.Count == 0)
            {
                return;
            }
            int num = 0;
            List<IDrawObject> otherDrawObjects = [];
            double toleranceValue = Configuration.GetConfiguration().ToleranceValue;
            using List<ErrorTool>.Enumerator enumerator = list.GetEnumerator();
            while (enumerator.MoveNext())
            {
                Func<IDrawObject, bool>? func = null;
                ErrorTool error = enumerator.Current;
                num++;
                func = drawObject3 => IsSameId(drawObject3.Id, error.ErrorParam.ShapesToCheckError.First().Id);
                IDrawObject? firstDrawObject = drawObjects.FirstOrDefault(func);
                if (firstDrawObject == null)
                {
                    continue;
                }
                UnitPoint[] polylinePoints = firstDrawObject.GetPolylinePoints(isAllPoints: false);
                UnitPoint otherUnitPoint = polylinePoints.First();
                UnitPoint thirdUnitPoint = polylinePoints.Last();
                _ = new List<UnitPoint>();
                List<UnitPoint> unitPoints = [];
                List<IDrawObject> thirdDrawObjects = [];
                List<UnitPoint> otherUnitPoints = [];
                List<IDrawObject> fourthDrawObjects = [];
                foreach (IDrawObject otherDrawObject in drawObjects.Where(drawObject3 => !IsSameId(drawObject3.Id, firstDrawObject.Id)))
                {
                    if (!otherDrawObject.IsCloseShape && otherDrawObjects.Count(drawObject3 => IsSameId(drawObject3.Id, otherDrawObject.Id)) < 2)
                    {
                        polylinePoints = otherDrawObject.GetPolylinePoints(isAllPoints: false);
                        UnitPoint item = polylinePoints.First();
                        UnitPoint fourthUnitPoint = polylinePoints.Last();
                        if (item.IsConnected(otherUnitPoint, toleranceValue))
                        {
                            unitPoints.Add(item);
                            thirdDrawObjects.Add(otherDrawObject);
                        }
                        if (fourthUnitPoint.IsConnected(otherUnitPoint, toleranceValue))
                        {
                            unitPoints.Add(fourthUnitPoint);
                            thirdDrawObjects.Add(otherDrawObject);
                        }
                        if (item.IsConnected(thirdUnitPoint, toleranceValue))
                        {
                            otherUnitPoints.Add(item);
                            fourthDrawObjects.Add(otherDrawObject);
                        }
                        if (fourthUnitPoint.IsConnected(thirdUnitPoint, toleranceValue))
                        {
                            otherUnitPoints.Add(fourthUnitPoint);
                            fourthDrawObjects.Add(otherDrawObject);
                        }
                    }
                }
                if (unitPoints.Count > 0)
                {
                    UnitPoint unitPoint = unitPoints.OrderBy(firstUnitPoint => PointHelper.Distance(firstUnitPoint, otherUnitPoint)).First();
                    int index = unitPoints.IndexOf(unitPoint);
                    IDrawObject drawObject = thirdDrawObjects[index];
                    UnitPoint ip = FindJoinPoint(firstDrawObject, drawObject, otherUnitPoint, tolerance);
                    if (!ip.IsEmpty)
                    {
                        UpdateDrawObjectParam(firstDrawObject.ShapeParam, ip);
                        UpdateDrawObjectParam(drawObject.ShapeParam, ip);
                        _ = errors.Remove(error);
                        otherDrawObjects.Add(drawObject);
                    }
                }
                if (otherUnitPoints.Count > 0)
                {
                    UnitPoint nearestPoint = otherUnitPoints.OrderBy(candidate => PointHelper.Distance(candidate, thirdUnitPoint)).First();
                    int index2 = otherUnitPoints.IndexOf(nearestPoint);
                    IDrawObject secondDrawObject = fourthDrawObjects[index2];
                    UnitPoint ip2 = FindJoinPoint(firstDrawObject, secondDrawObject, thirdUnitPoint, tolerance);
                    if (!ip2.IsEmpty)
                    {
                        UpdateDrawObjectParam(firstDrawObject.ShapeParam, ip2);
                        UpdateDrawObjectParam(secondDrawObject.ShapeParam, ip2);
                        _ = errors.Remove(error);
                        otherDrawObjects.Add(secondDrawObject);
                    }
                }
            }
        }

        private static CAMShapeTool? CreateErrorShape(ErrorToolType errorToolType, List<IDrawObject> drawObjects)
        {
            if (drawObjects.IsNullOrEmpty())
            {
                return null;
            }
            if (errorToolType == ErrorToolType.Intersection)
            {
                List<LineTool> list = [.. drawObjects.OfType<LineTool>()];
                if (list != null && list.Count == 2)
                {
                    LineTool lineTool = list.First();
                    LineTool line = list.Last();
                    RectangleTool rectangle = RectangleTool.GetRectangle(new RectangleParameter(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint, line.LineParam.StartPoint, line.LineParam.EndPoint));
                    CloseShapeTool closeShapeTool = CloseShapeTool.CreateCloseShapeFromDrawObject(rectangle);
                    CAMShapeTool? cAMShapeTool = CAMShapeTool.CreateCAMShape(closeShapeTool);
                    if (cAMShapeTool == null)
                    {
                        return null;
                    }
                    cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects.Add(CloseShapeTool.CreateCloseShapeFromDrawObject(lineTool));
                    cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects.Add(CloseShapeTool.CreateCloseShapeFromDrawObject(line));
                    return cAMShapeTool;
                }
                return null;
            }
            CloseShapeTool? closeShapeFromShapes = CloseShapeTool.CreateCloseShapeFromShapes(drawObjects);
            return closeShapeFromShapes == null ? null : CAMShapeTool.CreateCAMShape(closeShapeFromShapes);
        }
    }
}
