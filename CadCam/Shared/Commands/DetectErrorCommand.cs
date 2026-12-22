using System.Collections.Generic;
using System.Linq;
using SteelsCAM.CadCam.Rendering;
using SteelsCAM.CadCam.ShapeHelpers;
using MessageBoxIcon = SteelsCAM.CadCam.CommonEnums.MessageBoxIcon;

namespace SteelsCAM.CadCam.Shared.Commands
{
    public class DetectErrorCommand : ErrorBaseCommand
    {
        public DetectErrorCommand(double tolerance, IBusyIndicator busyIndicator)
        {
            _Tolerance = tolerance;
            _BusyIndicator = busyIndicator;
        }

        public override void Execute()
        {
            if (!CanExecute())
            {
                return;
            }

            IModel model = CurrentCanvas.DataModel;
            bool selectedOnly = model.SelectedCount > 0;
            List<IDrawObject> source = selectedOnly ? [.. model.SelectedObjects] : model.ActiveDrawingObjects;
            _BusyIndicator.IsBusy = true;
            ErrorDisplayTaskContext.ReportProgress(0, null, null);
            ErrorDisplayTaskContext.StartNestingTask(() =>
            {
                try
                {
                    CheckContours(source, selectedOnly);
                }
                finally
                {
                    Canvases.CommonCanvas.Dispatcher.EnsureUIThread(() =>
                    {
                        _BusyIndicator.IsBusy = false;
                        CurrentCanvas.DoInvalidate();
                        if (CurrentCanvas.CurrentCommand == this)
                        {
                            CurrentCanvas.SetCommand(new SelectCommand());
                        }
                    });
                }
            });
        }

        private void CheckContours(List<IDrawObject> source, bool selectedOnly)
        {
            Dictionary<IDrawObject, IDrawObject> origins = [];
            List<IDrawObject> analysis = [];
            foreach (IDrawObject shape in source)
            {
                ErrorDisplayTaskContext.CancellationToken.ThrowIfCancellationRequested();
                IEnumerable<IDrawObject> eligible = GetValidDrawingObjectsToErrorCheck(ContourMembers(shape)).Where(member => member is not GuideTool);
                foreach (IDrawObject member in eligible)
                {
                    IDrawObject copy = member.Clone();
                    List<IDrawObject> curves = ConvertArcsToCurves(ExplodeDrawingObjects([copy]));
                    foreach (IDrawObject curve in curves)
                    {
                        origins.Add(curve, shape);
                    }

                    analysis.AddRange(curves);
                }
            }
            // Use the same closure precision as CAM. The entered tolerance defines which open endpoints are paired.
            double precision = CommonConstants.ConnectionTolerance * CommonConstants.MMScan;
            DetectErrorResult result = GetErrorTools(_OverlappingTolerance, analysis, precision);
            DetectErrorResult contourResult = result;
            if (result.ErrorTools.OverlapErrorTools.Count > 0)
            {
                HashSet<IDrawObject> retained = RetainDistinctEdges(analysis, result.ErrorTools.OverlapErrorTools, precision);
                if (retained.Count != analysis.Count)
                {
                    contourResult = GetErrorTools(_OverlappingTolerance, [.. analysis.Where(retained.Contains)], precision);
                }
            }
            foreach ((ConnectionErrorTool first, ConnectionErrorTool second) in PairOpenEndpoints(contourResult.ErrorTools.ConnectionErrorTools))
            {
                ConnectionErrorParameter firstEndpoint = first.ConnectionErrorParameter;
                ConnectionErrorParameter secondEndpoint = second.ConnectionErrorParameter;
                double gap = PointHelper.Distance(firstEndpoint.TargetPoint, secondEndpoint.TargetPoint);
                firstEndpoint.GapDistance = secondEndpoint.GapDistance = gap;
            }
            List<ContourErrorTool> markers =
            [
                .. contourResult.ErrorTools.IntersectionErrorTools.Cast<ContourErrorTool>()
,
                .. result.ErrorTools.OverlapErrorTools,
                .. contourResult.ErrorTools.ConnectionErrorTools,
                .. contourResult.ErrorTools.MultipleParentErrorTools,
            ];

            foreach (ContourErrorTool marker in markers)
            {
                marker.InspectedSources = [.. marker.ErrorParameter.ErrorDrawingObjects.Where(origins.ContainsKey)
                    .Select(shape => origins[shape]).Distinct()];
            }

            Canvases.CommonCanvas.Dispatcher.EnsureUIThreadSync(() =>
            {
                ErrorDisplayTaskContext.CancellationToken.ThrowIfCancellationRequested();
                if (CurrentCanvas.CurrentCommand != this)
                {
                    return;
                }

                ReplaceMarkers(source, selectedOnly, markers);
                _BusyIndicator.IsBusy = false;
                CurrentCanvas.DoInvalidate();
                if (result.IsPassed)
                {
                    ShowResult(CommonFunction.GetUIMessage("SHAPE_IS_CLOSED"), CommonFunction.GetUIMessage("CHECK_CLOSED_SHAPE"), MessageBoxIcon.Information);
                }
                else if (markers.Count > 0)
                {
                    ShowResult(CommonFunction.GetUIMessage("ERRORS_ARE_HILIGHTED_PLEASE_CORRECT_ERRORS"), CommonFunction.GetUIMessage("DETECT_ERROR"), MessageBoxIcon.Information);
                }
                else
                {
                    ShowResult(CommonFunction.GetUIMessage(result.IsCloseShapeTestPassed ? "CAM_SHAPE_CHECK_EEROR" : "CLOSE_SHAPE_CHECK_EEROR"),
                        CommonFunction.GetUIMessage("CHECK_CLOSED_SHAPE"), MessageBoxIcon.Error);
                }
            });
        }

        private static IEnumerable<IDrawObject> ContourMembers(IDrawObject shape)
        {
            return !shape.IsProductionGeometry || shape.OperationMode.Mode != CommonEnums.eOperationMode.Cutting
                ? []
                : shape switch
                {
                    JoinTool join => join.JointToolParameter.DrawingObjects.SelectMany(ContourMembers),
                    InsertTool insert => insert.InsertParam.InsertObjects.SelectMany(ContourMembers),
                    _ => [shape]
                };
        }

        private void ReplaceMarkers(List<IDrawObject> source, bool selectedOnly, List<ContourErrorTool> markers)
        {
            IModel model = CurrentCanvas.DataModel;
            HashSet<IDrawObject> checkedShapes = [.. source];
            HashSet<IDrawObject> currentShapes = [.. model.ActiveDrawingObjects];
            List<ContourErrorTool> obsolete = [.. model.BackgroundLayer.Objects.OfType<ContourErrorTool>().Where(marker =>
            {
                if (!selectedOnly)
                {
                    return true;
                }

                IReadOnlyList<IDrawObject> related = marker.InspectedSources ?? marker.ErrorParameter.ErrorDrawingObjects;
                return related.Any(checkedShapes.Contains) || !related.Any(currentShapes.Contains);
            })];

            bool capture = model.UndoRedoBuffer.CanCapture;
            model.UndoRedoBuffer.CanCapture = false;
            try
            {
                DeleteErrorToolsFromCanvas(obsolete);
                AddErrorToolsToCanvas([.. markers.Cast<IDrawObject>()]);
            }
            finally
            {
                model.UndoRedoBuffer.CanCapture = capture;
            }
        }
    }
}
