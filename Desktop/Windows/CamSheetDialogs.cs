using System;
using System.IO;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Markup.Xaml.MarkupExtensions;
using Avalonia.Media;
using Avalonia.Platform.Storage;
using Avalonia.VisualTree;
using SteelsCAM.CadCam;
using SteelsCAM.CadCam.DrawingDialogs;
using SteelsCAM.Localization;
using Buttons = SteelsCAM.CadCam.CommonEnums.MessageBoxButtons;
using IconKind = SteelsCAM.CadCam.CommonEnums.MessageBoxIcon;
using Result = SteelsCAM.CadCam.CommonEnums.MessageBoxResult;

namespace SteelsCAM.Desktop;

public partial class MainWorkspace
{
	private Action dismissSheetDialog;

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
			if (await ImportCamSheet(sheet, form))
				form.Accept();
		};

		await ShowCamSheetView(form, FindText("AddSheet"), handler => form.Finished += handler,
			form.FocusConfirmation, width: 450, compact: true);
		return form.Accepted;
	}

	private async Task<StockSheetInfo> SelectCamStockSheet()
	{
		var selection = new StockSheetSelection();
		selection.Classes.Add("touch");
		selection.ShowMessage = ShowCamSheetMessage;
		selection.EditSheet = async (sheet, creating) =>
		{
			var editor = new StockSheetEditor(sheet, creating);
			editor.UseTouchLayout();
			await ShowCamSheetView(editor, editor.Title, handler => editor.Finished += handler, null, width: 700);
			return editor.Accepted;
		};
		selection.ExportStock = (name, write) => ExportStockSheet(name, (string)selection.Resources["ExportExcel"], write);
		await ShowCamSheetView(selection, selection.Title, handler => selection.Finished += handler,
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

	private async Task<bool> ImportCamSheet(NewSheetInputParam sheet, DrawingInputForm form)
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
				FileTypeFilter = [new FilePickerFileType("DXF")
				{
					Patterns = ["*.dxf", "*.DXF"],
					MimeTypes = ["application/dxf", "image/vnd.dxf", "application/octet-stream", "text/plain"]
				}]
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
					await ShowCamSheetView(selection, $"{title} · {document.Name}", handler => selection.Finished += handler,
						selection.FocusCancel, width: 750);
					if (selection.SelectedFiles.Count == 0)
						return false;

					if (sheet.TryImportDxf(path))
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

		await ShowCamSheetMessage(LocalizedText.Get("Wpf.ucoptiondialog.FailedToAddDXFSheet"), title, Buttons.Ok, IconKind.Warning);
		return false;
	}

	private async Task<Result> ShowCamSheetMessage(string text, string title, Buttons buttons, IconKind icon)
	{
		var message = new DialogMessage(text, buttons, icon, noIsCancel: true);
		message.Classes.Add("touch");
		await ShowCamSheetView(message, title, handler => message.Finished += handler,
			message.FocusPrimaryAction, width: 450, compact: true);
		return message.Outcome == Result.None ? message.CloseResult : message.Outcome;
	}

	private async Task ShowCamSheetView(Control view, string title, Action<Action> subscribeToFinish,
		Action focus, double width, bool compact = false)
	{
		if (Content is not Grid surface || TopLevel.GetTopLevel(this) is not { } topLevel)
			return;

		var previousFocus = topLevel.FocusManager?.GetFocusedElement();
		var previousDismiss = dismissSheetDialog;
		var previousView = surface.Children[^1];
		bool startsTask = previousDismiss == null;
		var completion = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
		void Finish() => completion.TrySetResult();
		subscribeToFinish(Finish);

		var header = new TextBlock
		{
			Text = title, TextWrapping = TextWrapping.Wrap, FontWeight = FontWeight.SemiBold,
			Margin = new Thickness(14, 9, 14, 6),
			[!TextBlock.ForegroundProperty] = new DynamicResourceExtension("ThemeText")
		};
		DockPanel.SetDock(header, Dock.Top);
		var panel = new DockPanel { Children = { header, view } };
		var card = new Border
		{
			Child = panel,
			MaxWidth = width,
			MaxHeight = compact ? double.PositiveInfinity : 760,
			VerticalAlignment = compact ? VerticalAlignment.Center : VerticalAlignment.Stretch,
			[!Border.BackgroundProperty] = new DynamicResourceExtension("ThemeWindow"),
			[!Border.BorderBrushProperty] = new DynamicResourceExtension("ThemeBorder")
		};
		var layer = new Grid
		{
			Children = { card },
			Background = new SolidColorBrush(Color.FromArgb(110, 0, 0, 0)),
			Focusable = true,
			FlowDirection = view.FlowDirection
		};
		KeyboardNavigation.SetTabNavigation(layer, KeyboardNavigationMode.Cycle);
		void SetCardBounds()
		{
			bool framed = Bounds.Width >= width + 48 && Bounds.Height >= 340;
			card.Margin = framed ? new Thickness(24) : compact ? new Thickness(8) : default;
			card.BorderThickness = framed || compact ? new Thickness(1) : default;
			card.CornerRadius = framed || compact ? new CornerRadius(6) : default;
		}
		SetCardBounds();
		layer.SizeChanged += (_, _) => SetCardBounds();
		layer.Loaded += (_, _) =>
		{
			layer.Focus();
			focus?.Invoke();
		};
		layer.KeyDown += (_, args) =>
		{
			if (args.Key == Key.Escape)
			{
				args.Handled = true;
				Finish();
			}
		};
		void BackRequested(object sender, RoutedEventArgs args)
		{
			args.Handled = true;
			dismissSheetDialog?.Invoke();
		}
		void OnDetached(object sender, VisualTreeAttachmentEventArgs args) => dismissSheetDialog?.Invoke();
		if (startsTask)
		{
			topLevel.BackRequested += BackRequested;
			DetachedFromVisualTree += OnDetached;
		}
		dismissSheetDialog = Finish;
		if (startsTask)
			previousView.IsEnabled = false;
		else
			previousView.IsVisible = false;
		surface.Children.Add(layer);
		try
		{
			await completion.Task;
		}
		finally
		{
			dismissSheetDialog = previousDismiss;
			if (startsTask)
			{
				topLevel.BackRequested -= BackRequested;
				DetachedFromVisualTree -= OnDetached;
			}
			surface.Children.Remove(layer);
			if (startsTask)
				previousView.IsEnabled = true;
			else
				previousView.IsVisible = true;
			if (!this.IsAttachedToVisualTree())
				previousDismiss?.Invoke();
			else if (previousFocus?.Focus() != true)
				previousView.Focus();
		}
	}
}
