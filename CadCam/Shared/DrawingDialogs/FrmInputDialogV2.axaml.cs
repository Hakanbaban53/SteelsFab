using System;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Input;
using SteelsCAM.CadCam.ShapeHelpers;

namespace SteelsCAM.CadCam.DrawingDialogs;

public partial class FrmInputDialogV2 : Window
{
	private readonly DrawingInputForm form;

	public object SelectedObject => form.SelectedObject;
	internal bool Accepted => form.Accepted;

	public FrmInputDialogV2() : this(null, false, false)
	{
	}

	public FrmInputDialogV2(object inputParameter, bool showMouseInput, bool inlineActions)
	{
		InitializeComponent();
		form = new DrawingInputForm(inputParameter, showMouseInput, inlineActions);
		Content = form;
		FlowDirection = form.FlowDirection;
		form.Finished += Close;

		if (inputParameter is NewSheetInputParam sheet)
		{
			form.SelectStock = () =>
			{
				var dialog = new FrmStockSheetSelection();
				DialogHelper.ShowOwnedAvaloniaDialog(this, dialog);
				if (dialog.Accepted)
				{
					sheet.SelectStock(dialog.SelectedStockSheetInfo);
					form.Accept();
				}
				return Task.CompletedTask;
			};
			form.ImportSheet = () =>
			{
				using var selector = new OpenFileDialogWithPreview(CommonEnums.FileExtension.DXF);
				if (selector.OpenForSelection(this))
				{
					if (sheet.TryImportDxf(selector.SelectedFiles[0]))
						form.Accept();
					else
						ImportDxfHelper.ShowFailedToLoadDXFSheet(this);
				}
				return Task.CompletedTask;
			};
		}
	}

	protected override void OnOpened(EventArgs e)
	{
		base.OnOpened(e);
		if (SelectedObject == null)
			Close();
		else
			form.FocusFirstField();
	}

	private void Window_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.Key == Key.Escape)
		{
			e.Handled = true;
			Close();
		}
	}
}
