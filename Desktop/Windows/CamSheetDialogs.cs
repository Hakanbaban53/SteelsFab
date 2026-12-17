using System;
using System.IO;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Platform.Storage;
using Avalonia.VisualTree;
using SteelsCAM.CadCam;
using SteelsCAM.CadCam.DrawingDialogs;
using SteelsCAM.Localization;
using Buttons = SteelsCAM.CadCam.CommonEnums.MessageBoxButtons;
using IconKind = SteelsCAM.CadCam.CommonEnums.MessageBoxIcon;

namespace SteelsCAM.Desktop;

public partial class MainWorkspace
{
	private async Task<CommonEnums.SheetOperationMode> SelectToolPathScope(bool marking = false)
	{
		var scope = new ToolPathScope(marking);
		if (OwnerWindow is { } owner)
		{
			var dialog = new ToolPathDialogWindow(scope);
			DialogHelper.FitToWorkingArea(owner, dialog);
			await dialog.ShowDialog(owner);
		}
		else
		{
			scope.Classes.Add("touch");
			await ShowWorkspaceDialog(scope, scope.Title, handler => scope.Finished += handler,
				scope.FocusSelectedChoice, width: 512, compact: true);
		}
		return scope.Selection;
	}

	private async Task<bool> EditNewCamSheet(NewSheetInputParam sheet)
	{
		var form = new DrawingInputForm(sheet, showMouseInput: false, inlineActions: true);
		DialogHelper.ApplyLocalizedResources(form, "frminputdialogv2");
		form.UseTouchLayout();
		form.SelectStock = async () =>
		{
			if (await SelectCamStockSheet() is { } stock)
			{
				sheet.SelectStock(stock);
				form.Accept();
			}
		};
		form.ImportSheet = async () =>
		{
			if (await ImportCamSheet(form, sheet.TryImportDxf))
				form.Accept();
		};

		await ShowWorkspaceDialog(form, FindText("AddSheet"), handler => form.Finished += handler,
			form.FocusConfirmation, width: 450, compact: true);
		return form.Accepted;
	}

	private async Task<StockSheetInfo> SelectCamStockSheet()
	{
		var selection = new StockSheetSelection();
		selection.Classes.Add("touch");
		selection.ShowMessage = ShowWorkspaceMessage;
		selection.EditSheet = async (sheet, creating) =>
		{
			var editor = new StockSheetEditor(sheet, creating);
			editor.UseTouchLayout();
			await ShowWorkspaceDialog(editor, editor.Title, handler => editor.Finished += handler, null, width: 700);
			return editor.Accepted;
		};
		selection.ExportStock = (name, write) => ExportStockSheet(name, (string)selection.Resources["ExportExcel"], write);
		await ShowWorkspaceDialog(selection, selection.Title, handler => selection.Finished += handler,
			selection.FocusSelection, width: 1000);
		return selection.Accepted ? selection.SelectedStockSheetInfo : null;
	}

	private async Task<bool?> ExportStockSheet(string name, string title, Func<string, Task<bool>> write)
	{
		var storage = TopLevel.GetTopLevel(this)?.StorageProvider;
		if (storage?.CanSave != true)
			return false;

		using var document = await storage.SaveFilePickerAsync(new FilePickerSaveOptions
		{
			Title = title,
			SuggestedFileName = name,
			DefaultExtension = "xlsx",
			FileTypeChoices = [new FilePickerFileType("XLSX")
			{
				Patterns = ["*.xlsx"],
				MimeTypes = ["application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"]
			}]
		});
		if (document == null)
			return null;

		var folder = Directory.CreateTempSubdirectory();
		try
		{
			string path = Path.Combine(folder.FullName, "stock.xlsx");
			if (!await write(path))
				return false;

			await using var input = File.OpenRead(path);
			await using var output = await document.OpenWriteAsync();
			if (output.CanSeek)
				output.SetLength(0);
			await input.CopyToAsync(output);
			return true;
		}
		finally
		{
			folder.Delete(recursive: true);
		}
	}

	private async Task<bool> ImportCamSheet(Control form, Func<string, bool> import)
	{
		var storage = TopLevel.GetTopLevel(this)?.StorageProvider;
		if (storage?.CanOpen != true || !form.IsEnabled)
			return false;

		string title = LocalizedText.Get("Wpf.ucoptiondialog.ImportDxf");
		var previousFocus = TopLevel.GetTopLevel(this)?.FocusManager?.GetFocusedElement();
		form.IsEnabled = false;
		try
		{
			var documents = await storage.OpenFilePickerAsync(new FilePickerOpenOptions
			{
				Title = title,
				// Android providers may publish DXF files with bytestream MIME types.
				FileTypeFilter = [FilePickerFileTypes.All]
			});
			if (documents.Count == 0)
				return false;

			using var document = documents[0];
			if (!form.IsAttachedToVisualTree())
				return false;

			if (string.Equals(Path.GetExtension(document.Name), ".dxf", StringComparison.OrdinalIgnoreCase))
			{
				var folder = Directory.CreateTempSubdirectory();
				try
				{
					string path = Path.Combine(folder.FullName, "drawing.dxf");
					await using (var input = await document.OpenReadAsync())
					await using (var output = File.Create(path))
						await input.CopyToAsync(output);

					using var selection = new OpenFileSelection(null, fileSystemOnly: false, CommonEnums.FileExtension.DXF);
					selection.PreviewDocument(path);
					await ShowWorkspaceDialog(selection, $"{title} · {document.Name}", handler => selection.Finished += handler,
						selection.FocusCancel, width: 750);
					if (selection.SelectedFiles.Count == 0)
						return false;

					if (import(path))
						return true;
				}
				finally
				{
					folder.Delete(recursive: true);
				}
			}
		}
		catch (Exception error) when (error is IOException or UnauthorizedAccessException)
		{
			ExceptionHelper.LogError(error);
		}
		finally
		{
			form.IsEnabled = true;
			previousFocus?.Focus();
		}

		await ShowWorkspaceMessage(LocalizedText.Get("Wpf.ucoptiondialog.FailedToAddDXFSheet"), title, Buttons.Ok, IconKind.Warning);
		return false;
	}
}
