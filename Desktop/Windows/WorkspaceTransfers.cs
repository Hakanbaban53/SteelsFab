using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Threading;
using SteelsCAM.CadCam;
using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.Canvases;
using SteelsCAM.CadCam.Command;
using SteelsCAM.Localization;
using MessageBoxIconKind = SteelsCAM.CadCam.CommonEnums.MessageBoxIcon;

namespace SteelsCAM.Desktop;

public partial class MainWorkspace
{
	private IReadOnlyList<string> lastGCodeOutputs = Array.Empty<string>();

	private async void ExportGCode_Click(object sender, RoutedEventArgs e)
	{
		if (IsPipeWorkspaceSelected || CurrentAppMode == CommonEnums.eApplicationMode.CAD || IsCamBusy)
			return;
		var scope = CamSheetsCount > 1
			? await SelectToolPathScope() : CommonEnums.SheetOperationMode.Selected;
		if (scope == CommonEnums.SheetOperationMode.Cancel)
			return;
		var command = new SaveCamFileCommand(CurrentAppMode)
		{
			GCodeOnly = true,
			GCodeWritten = GCodeExportCompleted,
			ExportCurrentSheetOnly = scope == CommonEnums.SheetOperationMode.Selected
		};
		camCanvas.SetCommand(command);
		command.Execute();
		UpdateDocumentTitle();
	}

	private void GCodeExportCompleted(IReadOnlyList<string> paths, int skipped)
	{
		lastGCodeOutputs = paths;
		string message = string.Format(LocalizedText.Get("Program.ExportResult"), paths.Count, skipped) +
			Environment.NewLine + string.Join(Environment.NewLine, paths.Select(Path.GetFileName));
		if (paths.Count == 1)
		{
			if (DialogHelper.ShowMessage(OwnerWindow, message + Environment.NewLine + LocalizedText.Get("Program.SimulateOutput"),
				FindText("LPB_Save"), CommonEnums.MessageBoxButtons.YesNo, MessageBoxIconKind.Question) == CommonEnums.MessageBoxResult.Yes)
				LaunchSimulator(paths[0]);
		}
		else
			DialogHelper.ShowMessage(OwnerWindow, message, CommonFunction.GetUIMessage("FILES_SAVED"));
	}

	private async Task ReadCadProgram(string path)
	{
		try
		{
			List<IDrawObject> geometry = new GCodeImport().Open(path);
			if (geometry.Count == 0)
				throw new InvalidDataException(LocalizedText.Get("Program.UnknownFormat"));
			if (!await ConfirmCadReplacement())
				return;
			method_316(CommonEnums.eApplicationMode.CAD);
			method_161();
			cadCanvas.DataModel.DeleteAllObject();
			cadCanvas.DataModel.UndoRedoBuffer.Clear();
			cadCanvas.SetShapes(geometry, bool_6: false);
			cadCanvas.FileName = path;
			cadCanvas.IsDirty = false;
			cadCanvas.DataModel.UndoRedoBuffer.Dirty = false;
			cadCanvasDx.FitToWindow(geometry);
			UpdateDocumentTitle();
			method_17();
		}
		catch (Exception error) when (error is IOException or InvalidDataException or UnauthorizedAccessException)
		{
			await ShowCamJobMessage(error.Message, LocalizedText.Get("Simulation.CannotOpenJob"), MessageBoxIconKind.Error);
		}
	}

	private DataModel cadBeforeCorrection;
	private string cadFileBeforeCorrection;
	private bool cadDirtyBeforeCorrection;
	private bool applyingCorrection;

	private async void method_115(AddPart parts)
	{
		if (cadBeforeCorrection != null)
			return;

		try
		{
			var geometry = StaticCanvas.OpenFile(parts.PathOfFileToEdit);
			if (geometry is not { Count: > 0 })
				throw new InvalidDataException(LocalizedText.Get("Workspace.InvalidTransfer"));

			method_316(CommonEnums.eApplicationMode.CAD);
			method_161();
			cadFileBeforeCorrection = cadCanvas.FileName;
			cadDirtyBeforeCorrection = cadCanvas.IsDirty;
			cadBeforeCorrection = cadCanvas.ExchangeDrawingModel(new DataModel());
			addPart_0 = parts;
			cadCanvas.FileName = parts.DxfToEditInCad;
			cadCanvas.IsDirty = false;
			cadCanvas.SetShapes(geometry, bool_6: false);
			cadCanvasDx.FitToWindow(geometry);
			SetCorrectionActions(true);
			method_17();
			UpdateDocumentTitle();
			cadCanvas.DoInvalidate();
			FocusDrawingInput();
		}
		catch (Exception error) when (error is IOException or InvalidDataException or UnauthorizedAccessException)
		{
			await ShowCamJobMessage(error.Message, FindText("AddPart"), MessageBoxIconKind.Error);
		}
	}

	private async Task FinishCadCorrection(bool apply)
	{
		if (applyingCorrection || cadBeforeCorrection == null || addPart_0 is not { } parts)
			return;
		applyingCorrection = true;
		try
		{
			if (apply && !parts.PrepareCorrection(Path.GetFileNameWithoutExtension(cadCanvas.FileName),
				CopyGeometry(cadCanvas.DataModel.ActiveDrawingObjects)))
			{
				await ShowCamJobMessage(LocalizedText.Get("Workspace.InvalidTransfer"), FindText("AddPart"), MessageBoxIconKind.Warning);
				return;
			}

			method_161();
			cadCanvas.ExchangeDrawingModel(cadBeforeCorrection);
			cadBeforeCorrection = null;
			cadCanvas.FileName = cadFileBeforeCorrection;
			cadCanvas.IsDirty = cadDirtyBeforeCorrection;
			SetCorrectionActions(false);
			addPart_0 = null;
			parts.ContinueAfterCorrection();
			method_316(CommonEnums.eApplicationMode.CAM);
			if (parts.JobSettings != null)
			{
				await ShowAddPart(parts);
				await CompleteNewCamJob(parts);
			}
			else
				await PresentExistingCamParts(parts);
		}
		catch (Exception error) when (error is IOException or UnauthorizedAccessException)
		{
			await ShowCamJobMessage(error.Message, FindText("AddPart"), MessageBoxIconKind.Error);
		}
		finally
		{
			applyingCorrection = false;
			FocusDrawingInput();
		}
	}

	private void SetCorrectionActions(bool active)
	{
		sideTools.ApplyCadCorrection.IsVisible = sideTools.CancelCadCorrection.IsVisible = active;
		sideTools.SendDrawingToCam.IsVisible = !active;
	}

	private bool transferringParts;

	private MenuItem CreateProductionRoleMenu()
	{
		var selected = cadCanvas.DataModel.SelectedObjects.ToList();
		var menu = new MenuItem { Header = LocalizedText.Get("Workspace.ProductionRole") };
		menu.Items.Add(CreateScope("Workspace.ProductionRoleSelection", byLayer: false));
		if (selected.Any(shape => !string.IsNullOrEmpty(shape.DxfLayerName)))
			menu.Items.Add(CreateScope("Workspace.ProductionRoleLayers", byLayer: true));
		return menu;

		MenuItem CreateScope(string title, bool byLayer)
		{
			var scope = new MenuItem { Header = LocalizedText.Get(title) };
			foreach (var (role, key) in new[]
			{
				(ProductionRole.Cut, "Workspace.ProductionRoleCut"),
				(ProductionRole.Marking, "Workspace.ProductionRoleMark"),
				(ProductionRole.Auxiliary, "Workspace.ProductionRoleAuxiliary"),
				(ProductionRole.Excluded, "Workspace.ProductionRoleExclude")
			})
			{
				var targets = CadProductionRoles.Targets(cadCanvas.DataModel, selected, role, byLayer);
				var choice = new MenuItem
				{
					Header = LocalizedText.Get(key),
					IsEnabled = targets.Count > 0,
					ToggleType = MenuItemToggleType.Radio,
					GroupName = title,
					IsChecked = targets.Count > 0 && targets.All(shape => shape.EffectiveProductionRole == role)
				};
				choice.Click += (_, _) => Dispatcher.UIThread.Post(() =>
				{
					if (CadProductionRoles.Assign(cadCanvas.DataModel, selected, role, byLayer))
						cadCanvas.DoInvalidate();
				});
				scope.Items.Add(choice);
			}
			return scope;
		}
	}

	private async void SendDrawingToCam_Click(object sender, RoutedEventArgs e)
	{
		if (IsPipeWorkspaceSelected || CurrentAppMode != CommonEnums.eApplicationMode.CAD || transferringParts ||
			cadBeforeCorrection != null || cadCanvas.CurrentCommand is not (null or NoneCommand or SelectCommand))
			return;

		var source = (cadCanvas.DataModel.SelectedCount > 0
			? cadCanvas.DataModel.SelectedObjects : cadCanvas.DataModel.ActiveDrawingObjects).ToList();
		var geometry = source.Where(shape => shape is not GuideTool && shape.ObjectType is not
			(CommonEnums.eShape.Dimension or CommonEnums.eShape.Image or CommonEnums.eShape.ErrorTool)).ToList();
		var suggested = geometry.ExpandInsertsForTransfer().Where(shape => !string.IsNullOrEmpty(shape.DxfLayerName) &&
			shape.EffectiveProductionRole == ProductionRole.Unspecified &&
			shape.ObjectType is not (CommonEnums.eShape.Text or CommonEnums.eShape.MText or CommonEnums.eShape.Dimension)).ToList();
		if (suggested.Count > 0)
		{
			string message = string.Format(LocalizedText.Get("Workspace.ConfirmSuggestedProductionRoles"),
				suggested.Count(shape => shape.OperationMode.Mode == CommonEnums.eOperationMode.Cutting),
				suggested.Count(shape => shape.OperationMode.Mode == CommonEnums.eOperationMode.Marking),
				suggested.Count(shape => shape.OperationMode.Mode == CommonEnums.eOperationMode.OpenShape));
			if (DialogHelper.ShowMessage(OwnerWindow, message, LocalizedText.Get("Workspace.ProductionRole"),
				CommonEnums.MessageBoxButtons.YesNo, MessageBoxIconKind.Question) != CommonEnums.MessageBoxResult.Yes)
				return;
		}
		string name = Path.GetFileNameWithoutExtension(cadCanvas.FileName);
		if (string.IsNullOrWhiteSpace(name))
			name = FindText("Part");

		await PrepareWorkspaceParts(parts => parts.PrepareTransferredGeometry(name,
			CopyGeometry(geometry), source.Count - geometry.Count));
	}

	private Task TransferPipeDevelopment(string name, List<IDrawObject> geometry, bool toCam)
	{
		if (!IsPipeWorkspaceSelected || transferringParts)
			return Task.CompletedTask;
		if (toCam)
			return PrepareWorkspaceParts(parts => parts.PrepareTransferredGeometry(name, geometry));
		InsertCadGeometry(geometry);
		return Task.CompletedTask;
	}

	private async Task PrepareWorkspaceParts(Func<AddPart, bool> prepare)
	{
		await AddWorkspaceParts(async parts =>
		{
			if (prepare(parts))
				return true;
			await ShowCamJobMessage(LocalizedText.Get("Workspace.InvalidTransfer"), FindText("AddPart"), MessageBoxIconKind.Warning);
			return false;
		});
	}

	private async Task AddWorkspaceParts(Func<AddPart, Task<bool>> prepare)
	{
		if (transferringParts || IsCamBusy || addPart_0 != null)
			return;
		int sourceTab = ribbonMain1.SelectedTabIndex;
		bool accepted = false;
		transferringParts = true;
		try
		{
			if (SelectedPanel == null || pnlMultiSheet.Children.Count == 0)
			{
				accepted = await StartNewCamJob(prepare);
				return;
			}

			var parts = new AddPart(camCanvas, camCanvas.PartsCollection.ToList()) { IsAddPart = true };
			if (!await prepare(parts))
			{
				parts.Dispose();
				return;
			}
			method_316(CommonEnums.eApplicationMode.CAM);
			camWorkspacePanel.ShowParts();
			accepted = await PresentExistingCamParts(parts);
		}
		catch (Exception error)
		{
			ExceptionHelper.LogError(error);
			await ShowCamJobMessage(LocalizedText.Get("Workspace.InvalidTransfer"), FindText("AddPart"), MessageBoxIconKind.Error);
		}
		finally
		{
			transferringParts = false;
			if (!accepted && cadBeforeCorrection == null)
				ribbonMain1.SelectedTabIndex = sourceTab;
			if (!IsPipeWorkspaceSelected)
				FocusDrawingInput();
		}
	}

	private SinglePartInfo SelectedCamPart()
	{
		var placed = camCanvas.DataModel.SelectedObjects.OfType<CAMShapeTool>().Take(2).ToArray();
		if (placed.Length == 1 && placed[0].Data is string source)
			return PartPanelHelper.GetPartInfoFromData(source, camCanvas) as SinglePartInfo;
		return placed.Length == 0 ? camPartStrip.SelectedPart as SinglePartInfo : null;
	}

	private void CopyCamPartToCad(SinglePartInfo part)
	{
		if (IsPipeWorkspaceSelected || CurrentAppMode != CommonEnums.eApplicationMode.CAM ||
			IsCamBusy || part.RealPart is not CAMShapeTool original)
			return;
		InsertCadGeometry(CopyGeometry(((CAMShapeTool)original.Clone()).GetDrawingObjects()));
	}

	private void InsertCadGeometry(List<IDrawObject> geometry)
	{
		if (geometry.Count == 0)
			return;
		method_316(CommonEnums.eApplicationMode.CAD);
		method_161();
		cadCanvas.DataModel.DeselectedAllShapes();
		cadCanvas.DataModel.AddObjects(cadCanvas.DataModel.ActiveLayer, geometry);
		geometry.ForEach(cadCanvas.DataModel.AddObjectToSelectedList);
		cadCanvas.IsDirty = true;
		method_17();
		cadCanvas.DoInvalidate();
		UpdateDocumentTitle();
		FocusDrawingInput();
	}

	private async Task<bool> ConfirmCadReplacement()
	{
		if (!cadCanvas.IsDirty && !cadCanvas.DataModel.UndoRedoBuffer.Dirty)
			return true;
		string message = CommonFunction.GetUIMessage("DO_YOU_WANT_TO_SAVE_FILE");
		string title = CommonFunction.GetUIMessage("SAVE_FILE");
		var answer = OwnerWindow is { } owner
			? DialogHelper.ShowMessage(owner, message, title, CommonEnums.MessageBoxButtons.YesNoCancel, MessageBoxIconKind.Question)
			: await ShowWorkspaceMessage(message, title, CommonEnums.MessageBoxButtons.YesNoCancel, MessageBoxIconKind.Question);
		return answer == CommonEnums.MessageBoxResult.No ||
			(answer == CommonEnums.MessageBoxResult.Yes && SaveCadOnClose());
	}

	private static List<IDrawObject> CopyGeometry(IEnumerable<IDrawObject> source)
	{
		Dictionary<string, string> families = [];
		Dictionary<string, string> markingGroups = [];
		var copies = new List<IDrawObject>();
		foreach (var original in source)
		{
			var copy = original.Clone();
			if (copy.Id == original.Id)
				copy.Id = IDrawObject.GenerateNewID(copy.ObjectType.ToString());
			copy.FamilyId = Remap(families, original.FamilyId, "Family");
			copy.MarkingGroupId = Remap(markingGroups, original.MarkingGroupId, "Mark");
			copy.IsSelected = false;
			copies.Add(copy);
		}
		return copies;

		static string Remap(Dictionary<string, string> ids, string id, string prefix)
		{
			if (string.IsNullOrEmpty(id))
				return id;
			if (!ids.TryGetValue(id, out string replacement))
				ids.Add(id, replacement = IDrawObject.GenerateNewID(prefix));
			return replacement;
		}
	}
}
