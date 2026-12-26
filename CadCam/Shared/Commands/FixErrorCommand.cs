using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Rendering;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using SteelsFab.Localization;
using Coordinate = NetTopologySuite.Geometries.Coordinate;
using MessageBoxIcon = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;

namespace SteelsFab.CadCam.Shared.Commands
{
    internal class FixErrorCommand(double tolerance, IBusyIndicator busyIndicator) : ErrorBaseCommand(tolerance, busyIndicator)
    {
        private sealed record RepairChange(IDrawObject Original, ICanvasLayer Layer, IDrawObject[] Replacement);
        private sealed record RepairPlan(RepairChange[] Changes, double MaximumDisplacement, double BeforeLength, double AfterLength);

        internal Func<string, Task<bool>>? ConfirmRepair { get; set; }

        public override void Execute()
        {
            if (!CanExecute())
            {
                return;
            }

            IModel model = CurrentCanvas.DataModel;
            ICanvasLayer layer = model.ActiveLayer;
            Dictionary<IDrawObject, IDrawObject> source = GetValidDrawingObjectsToErrorCheck(model.SelectedObjects)
                .Where(shape => shape is not GuideTool && shape.ShapeParam.Layer == layer)
                .ToDictionary(shape => shape, shape => shape.Clone());
            _BusyIndicator.IsBusy = true;
            ErrorDisplayTaskContext.StartNestingTaskAsync(async () =>
            {
                try
                {
                    RepairPlan? plan = ProposeRepair(source, layer);
                    await Canvases.CommonCanvas.Dispatcher.InvokeAsync(() => ReviewRepair(plan, model)).ConfigureAwait(true);
                }
                finally
                {
                    await Canvases.CommonCanvas.Dispatcher.InvokeAsync(() =>
                    {
                        _BusyIndicator.IsBusy = false;
                        if (CurrentCanvas.CurrentCommand == this)
                        {
                            CurrentCanvas.SetCommand(new SelectCommand());
                        }

                        CurrentCanvas.DoInvalidate();
                    });
                }
            });
        }

        private RepairPlan? ProposeRepair(Dictionary<IDrawObject, IDrawObject> source, ICanvasLayer layer)
        {
            Dictionary<IDrawObject, List<IDrawObject>> paths = source.ToDictionary(pair => pair.Key,
                pair => ConvertArcsToCurves(ExplodeDrawingObjects([pair.Value])));
            List<IDrawObject> geometry = [.. paths.Values.SelectMany(path => path)];
            if (geometry.Count == 0)
            {
                return null;
            }

            CancellationToken token = ErrorDisplayTaskContext.CancellationToken;
            // The user's value limits a repair. Closure itself is checked at geometric precision.
            double precision = CommonConstants.ConnectionTolerance * CommonConstants.MMScan;
            ErrorTools errors = GetErrorTools(_OverlappingTolerance, geometry, precision).ErrorTools;
            HashSet<IDrawObject> retained = RetainDistinctEdges(geometry, errors.OverlapErrorTools, precision);

            List<IDrawObject> candidates = [.. geometry.Where(retained.Contains)];
            if (candidates.Count != geometry.Count)
            {
                errors = GetErrorTools(_OverlappingTolerance, candidates, precision).ErrorTools;
            }

            Dictionary<IDrawObject, IDrawObject> replacements = [];
            double maximumDisplacement = 0;
            foreach ((ConnectionErrorTool first, ConnectionErrorTool second) in PairOpenEndpoints(errors.ConnectionErrorTools))
            {
                JoinEnds(first.ConnectionErrorParameter, second.ConnectionErrorParameter, replacements, precision, ref maximumDisplacement);
            }

            if (replacements.Count == 0 && retained.Count == geometry.Count)
            {
                return null;
            }

            DetectErrorResult result = GetErrorTools(_OverlappingTolerance,
                [.. candidates.Select(shape => replacements.GetValueOrDefault(shape, shape))], precision);
            if (!result.IsCloseShapeTestPassed)
            {
                return null;
            }

            List<RepairChange> changes = [];
            foreach ((IDrawObject original, List<IDrawObject> segments) in paths)
            {
                if (segments.All(segment => retained.Contains(segment) && !replacements.ContainsKey(segment)))
                {
                    continue;
                }

                IDrawObject[] after = [.. segments.Where(retained.Contains).Select(segment => ToDrawingObject(replacements.GetValueOrDefault(segment, segment)))];
                if (segments.Count == 1 && after.Length == 1)
                {
                    ShapeHelper.AssignExistingObjectId(original, after[0]);
                }

                changes.Add(new RepairChange(original, layer, after));
            }
            return new RepairPlan([.. changes], maximumDisplacement, geometry.Sum(Utils.CalculatePerimeter),
                candidates.Sum(shape => Utils.CalculatePerimeter(replacements.GetValueOrDefault(shape, shape))));
        }


        private void JoinEnds(ConnectionErrorParameter first, ConnectionErrorParameter second,
            Dictionary<IDrawObject, IDrawObject> replacements, double precision, ref double maximumDisplacement)
        {
            IDrawObject firstShape = replacements.GetValueOrDefault(first.DrawingObject, first.DrawingObject).Clone();
            IDrawObject secondShape = replacements.GetValueOrDefault(second.DrawingObject, second.DrawingObject).Clone();
            UnitPoint target = FindJoiningPoint(first.TargetPoint, second.TargetPoint, firstShape, secondShape, precision);
            bool firstAtStart = first.DisConnectedPointType == CommonEnums.DisConnectedPoint.FirstPoint;
            bool secondAtStart = second.DisConnectedPointType == CommonEnums.DisConnectedPoint.FirstPoint;

            if (target.IsEmpty || !first.TargetPoint.IsConnected(target, _Tolerance) ||
                !second.TargetPoint.IsConnected(target, _Tolerance))
            {
                return;
            }

            SetEnd(firstShape, firstAtStart, target);
            SetEnd(secondShape, secondAtStart, target);
            UnitPoint firstEnd = firstAtStart ? ShapeHelper.GetStartPoint(firstShape) : ShapeHelper.GetEndPoint(firstShape);
            UnitPoint secondEnd = secondAtStart ? ShapeHelper.GetStartPoint(secondShape) : ShapeHelper.GetEndPoint(secondShape);
            if (!firstEnd.IsConnected(secondEnd, precision) || Utils.CalculatePerimeter(firstShape) <= precision ||
                Utils.CalculatePerimeter(secondShape) <= precision)
            {
                return;
            }

            maximumDisplacement = Math.Max(maximumDisplacement,
                Math.Max(PointHelper.Distance(first.TargetPoint, firstEnd), PointHelper.Distance(second.TargetPoint, secondEnd)));
            if (!first.TargetPoint.IsConnected(firstEnd, precision))
            {
                replacements[first.DrawingObject] = firstShape;
            }

            if (!second.TargetPoint.IsConnected(secondEnd, precision))
            {
                replacements[second.DrawingObject] = secondShape;
            }
        }

        private static void SetEnd(IDrawObject shape, bool start, UnitPoint point)
        {
            switch (shape.ShapeParam)
            {
                case LineParameter line when start: line.StartPoint = point; break;
                case LineParameter line: line.EndPoint = point; break;
                case CurveParameter arc when start: arc.StartPoint = point; break;
                case CurveParameter arc: arc.EndPoint = point; break;
                case EllipseParameter ellipse when start: ellipse.StartAngleR = LineHelper.LineAngleR(ellipse.CenterPoint, point, 0); break;
                case EllipseParameter ellipse: ellipse.EndAngleR = LineHelper.LineAngleR(ellipse.CenterPoint, point, 0); break;
                default:
                    break;
            }
        }

        private static IDrawObject ToDrawingObject(IDrawObject shape)
        {
            if (shape is not CurveTool curve)
            {
                return shape;
            }

            CurveParameter parameter = (CurveParameter)curve.CurveParam.CloneParameter();
            if (parameter.Direction == CommonEnums.EArc3PDirection.kCW)
            {
                parameter.ChangeParameterOrder();
            }

            ArcTool arc = ArcTool.GetArc(new ArcParameter(parameter.CenterPoint, parameter.Radius, parameter.StartAngle, parameter.EndAngle));
            arc.SetProperties(shape);
            return arc;
        }

        private async Task ReviewRepair(RepairPlan? plan, IModel model)
        {
            CancellationToken token = ErrorDisplayTaskContext.CancellationToken;
            token.ThrowIfCancellationRequested();
            if (CurrentCanvas.CurrentCommand != this)
            {
                return;
            }

            _BusyIndicator.IsBusy = false;

            string title = CommonFunction.GetUIMessage("FIX_ERROR");
            if (plan == null)
            {
                ShowResult(LocalizedText.GetRequired("ContourRepair.NoProposal"), title, MessageBoxIcon.Information);
                return;
            }

            List<IDrawObject> preview = [.. plan.Changes.SelectMany(change => change.Replacement).Select(shape =>
            {
                IDrawObject copy = shape.Clone();
                copy.OperationMode.Mode = CommonEnums.EOperationMode.OpenShape;
                return copy;
            })];
            model.AddObjects(model.TemporaryLayer, preview);
            CurrentCanvas.DoInvalidate();
            try
            {
                string unit = CurrentCanvas.ConfigurationSettings.MeasurementUnit == CommonEnums.EMeasurementUnit.INCH ? "in" : "mm";
                string text = string.Format(CultureInfo.CurrentCulture, LocalizedText.GetRequired("ContourRepair.Preview"),
                    plan.Changes.Length, plan.Changes.Count(change => change.Replacement.Length == 0),
                    plan.MaximumDisplacement, unit, plan.BeforeLength, plan.AfterLength);
                bool approved = ConfirmRepair != null
                    ? await ConfirmRepair(text).ConfigureAwait(true)
                    : DialogHelper.ShowMessage(GetParentWindow(), text, title, CommonEnums.MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question) == CommonEnums.MessageBoxResult.Yes;
                token.ThrowIfCancellationRequested();
                if (approved && CurrentCanvas.CurrentCommand == this && ReferenceEquals(model, CurrentCanvas.DataModel) &&
                    plan.Changes.All(change => change.Layer.Objects.Contains(change.Original)))
                {
                    ApplyRepair(plan, model);
                }
            }
            finally
            {
                model.TemporaryLayer.DeleteObjects(preview);
                CurrentCanvas.DoInvalidate();
            }
        }

        private void ApplyRepair(RepairPlan plan, IModel model)
        {
            model.UndoRedoBuffer.StartNewCommandBunch();
            foreach (RepairChange change in plan.Changes)
            {
                model.RemoveFromSelectedObjectList(change.Original);
                model.DeleteObject(change.Layer, change.Original);
                model.AddObjects(change.Layer, [.. change.Replacement]);
                foreach (IDrawObject replacement in change.Replacement)
                {
                    model.AddObjectToSelectedList(replacement);
                }
            }
            HashSet<IDrawObject> changed = [.. plan.Changes.Select(change => change.Original)];
            List<ContourErrorTool> obsolete = [.. model.BackgroundLayer.Objects.OfType<ContourErrorTool>().Where(marker => (marker.InspectedSources ?? marker.ErrorParameter.ErrorDrawingObjects).Any(changed.Contains))];
            if (obsolete.Count > 0)
            {
                DeleteErrorToolsFromCanvas(obsolete);
            }

            model.UndoRedoBuffer.CompleteCommandBunch();
        }

        private UnitPoint FindJoiningPoint(UnitPoint firstEnd, UnitPoint secondEnd, IDrawObject first, IDrawObject second, double precision)
        {
            if (first is LineTool firstLine && second is LineTool secondLine)
            {
                UnitPoint point = UnitPoint.Empty;
                LineParameter a = firstLine.LineParam;
                LineParameter b = secondLine.LineParam;
                if (LineHelper.LinesIntersect(a.StartPoint, a.EndPoint, b.StartPoint, b.EndPoint, ref point, requireOnFirst: true, requireOnSecond: true))
                {
                    return point;
                }

                // A collinear gap has no single support-line intersection. Keep the edges on that line.
                UnitPoint middle = LineHelper.LineMidpoint(firstEnd, secondEnd);
                Coordinate coordinate = new(middle.XWhole, middle.YWhole);
                return DistanceToLine(coordinate, a) <= precision && DistanceToLine(coordinate, b) <= precision
                    ? middle : UnitPoint.Empty;
            }

            UnitPoint[] intersections = [.. GetJoiningIntersections(first, second).Where(point => !point.IsEmpty &&
                firstEnd.IsConnected(point, _Tolerance) && secondEnd.IsConnected(point, _Tolerance))];
            return intersections.Length == 1 || (intersections.Length == 2 && intersections[0].IsConnected(intersections[1], precision))
                ? intersections[0]
                : UnitPoint.Empty;
        }

        private static double DistanceToLine(Coordinate point, LineParameter line)
        {
            return NetTopologySuite.Algorithm.DistanceComputer.PointToLinePerpendicular(point,
                new Coordinate(line.StartPoint.XWhole, line.StartPoint.YWhole),
                new Coordinate(line.EndPoint.XWhole, line.EndPoint.YWhole));
        }

        private static List<UnitPoint> GetJoiningIntersections(IDrawObject first, IDrawObject second)
        {
            if (first is EllipseTool firstEllipse)
            {
                return EllipseHelper.GetIntersectionPoint(firstEllipse, second, onEllipseOnly: false, onShapeOnly: false);
            }

            if (second is EllipseTool secondEllipse)
            {
                return EllipseHelper.GetIntersectionPoint(secondEllipse, first, onEllipseOnly: false, onShapeOnly: false);
            }

            UnitPoint point = UnitPoint.Empty;
            UnitPoint secondPoint = UnitPoint.Empty;
            int count;
            if (first is CurveTool firstCurve && second is CurveTool secondCurve)
            {
                count = IntersectionHelper.CurveCurveIntersectionByConsideringCircles(firstCurve, secondCurve, ref point, ref secondPoint);
            }
            else if (first is CurveTool curve && second is LineTool line)
            {
                count = IntersectLineAndCircle(curve, line, out point, out secondPoint);
            }
            else if (first is LineTool otherLine && second is CurveTool otherCurve)
            {
                count = IntersectLineAndCircle(otherCurve, otherLine, out point, out secondPoint);
            }
            else
            {
                return [];
            }

            return count switch
            {
                1 => [point],
                2 => [point, secondPoint],
                _ => []
            };
        }

        private static int IntersectLineAndCircle(CurveTool curve, LineTool line, out UnitPoint first, out UnitPoint second)
        {
            CurveParameter arc = curve.CurveParam;
            UnitPoint a = line.LineParam.StartPoint;
            UnitPoint b = line.LineParam.EndPoint;
            double firstX = 0, firstY = 0, secondX = 0, secondY = 0;
            int count = CircleHelper.FindLineCircleIntersections(arc.CenterPoint.XWhole, arc.CenterPoint.YWhole, arc.Radius,
                a.XWhole, a.YWhole, b.XWhole, b.YWhole, ref firstX, ref firstY, ref secondX, ref secondY);
            first = new UnitPoint(firstX, firstY);
            second = new UnitPoint(secondX, secondY);
            return count;
        }
    }
}
