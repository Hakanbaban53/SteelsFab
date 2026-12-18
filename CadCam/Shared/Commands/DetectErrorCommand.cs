using System.Collections.Generic;
using System.Linq;
using SteelsCAM.CadCam.Rendering;
using MessageBoxIcon = SteelsCAM.CadCam.CommonEnums.MessageBoxIcon;

namespace SteelsCAM.CadCam.Command;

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
			return;

		var model = CurrentCanvas.DataModel;
		bool selectedOnly = model.SelectedCount > 0;
		var source = selectedOnly ? model.SelectedObjects.ToList() : model.ActiveDrawingObjects;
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
				CurrentCanvas.Dispatcher.EnsureUIThread(() =>
				{
					_BusyIndicator.IsBusy = false;
					CurrentCanvas.DoInvalidate();
					if (CurrentCanvas.CurrentCommand == this)
						CurrentCanvas.SetCommand(new SelectCommand());
				});
			}
		});
	}

	private void CheckContours(List<IDrawObject> source, bool selectedOnly)
	{
		var origins = new Dictionary<IDrawObject, IDrawObject>();
		var analysis = new List<IDrawObject>();
		foreach (var shape in source)
		{
			ErrorDisplayTaskContext.CancellationToken.ThrowIfCancellationRequested();
			var eligible = GetValidDrawingObjectsToErrorCheck(ContourMembers(shape)).Where(member => member is not GuideTool);
			foreach (var member in eligible)
			{
				var copy = member.Clone();
				var curves = ConvertArcsToCurves(ExplodeDrawingObjects([copy]));
				foreach (var curve in curves)
					origins.Add(curve, shape);
				analysis.AddRange(curves);
			}
		}
		var result = GetErrorTools(_OverlappingTolerance, analysis);
		var markers = result.ErrorTools.IntersectionErrorTools.Cast<ContourErrorTool>()
			.Concat(result.ErrorTools.OverlapErrorTools).Concat(result.ErrorTools.ConnectionErrorTools)
			.Concat(result.ErrorTools.MultipleParentErrorTools).ToList();

		foreach (var marker in markers)
			marker.InspectedSources = marker.ErrorParameter.ErrorDrawingObjects.Where(origins.ContainsKey)
				.Select(shape => origins[shape]).Distinct().ToArray();

		CurrentCanvas.Dispatcher.EnsureUIThreadSync(() =>
		{
			ErrorDisplayTaskContext.CancellationToken.ThrowIfCancellationRequested();
			if (CurrentCanvas.CurrentCommand != this)
				return;
			ReplaceMarkers(source, selectedOnly, markers);
			_BusyIndicator.IsBusy = false;
			CurrentCanvas.DoInvalidate();
			if (result.IsPassed)
				ShowResult(CommonFunction.GetUIMessage("SHAPE_IS_CLOSED"), CommonFunction.GetUIMessage("CHECK_CLOSED_SHAPE"), MessageBoxIcon.Information);
			else if (markers.Count > 0)
				ShowResult(CommonFunction.GetUIMessage("ERRORS_ARE_HILIGHTED_PLEASE_CORRECT_ERRORS"), CommonFunction.GetUIMessage("DETECT_ERROR"), MessageBoxIcon.Information);
			else
				ShowResult(CommonFunction.GetUIMessage(result.IsCloseShapeTestPassed ? "CAM_SHAPE_CHECK_EEROR" : "CLOSE_SHAPE_CHECK_EEROR"),
					CommonFunction.GetUIMessage("CHECK_CLOSED_SHAPE"), MessageBoxIcon.Error);
		});
	}

	private static IEnumerable<IDrawObject> ContourMembers(IDrawObject shape)
	{
		if (!shape.IsProductionGeometry || shape.OperationMode.Mode != CommonEnums.eOperationMode.Cutting)
			return [];
		return shape switch
		{
			JoinTool join => join.JointToolParameter.DrawingObjects.SelectMany(ContourMembers),
			InsertTool insert => insert.InsertParam.InsertObjects.SelectMany(ContourMembers),
			_ => [shape]
		};
	}

	private void ReplaceMarkers(List<IDrawObject> source, bool selectedOnly, List<ContourErrorTool> markers)
	{
		var model = CurrentCanvas.DataModel;
		var checkedShapes = source.ToHashSet();
		var currentShapes = model.ActiveDrawingObjects.ToHashSet();
		var obsolete = model.BackgroundLayer.Objects.OfType<ContourErrorTool>().Where(marker =>
		{
			if (!selectedOnly)
				return true;
			var related = marker.InspectedSources ?? marker.ErrorParameter.ErrorDrawingObjects;
			return related.Any(checkedShapes.Contains) || !related.Any(currentShapes.Contains);
		}).ToList();

		bool capture = model.UndoRedoBuffer.CanCapture;
		model.UndoRedoBuffer.CanCapture = false;
		try
		{
			DeleteErrorToolsFromCanvas(obsolete);
			AddErrorToolsToCanvas(markers.Cast<IDrawObject>().ToList());
		}
		finally
		{
			model.UndoRedoBuffer.CanCapture = capture;
		}
	}
}
