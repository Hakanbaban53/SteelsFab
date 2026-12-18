using System;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace SteelsCAM.Desktop;

public partial class DrawingStatusBar : UserControl
{
	private const double SingleRowHeight = 34;
	private bool commandCanCancel;
	internal event EventHandler CancelRequested;

	private void CancelCommand_Click(object sender, RoutedEventArgs e) => CancelRequested?.Invoke(this, EventArgs.Empty);
	public DrawingStatusBar()
	{
		InitializeComponent();
		gridStatusBar.RowDefinitions[0].MinHeight = SingleRowHeight;
	}

	internal void ConnectZoomButtons(Action zoomWindow, Action fitToWindow, Action zoomOut, Action zoomIn)
	{
		stbtnZoomWindow.Click += (_, _) => zoomWindow();
		stbtnFitToWindow.Click += (_, _) => fitToWindow();
		btnZoomWindowZoomOut.Click += (_, _) => zoomOut();
		btnZoomWindowZoomIn.Click += (_, _) => zoomIn();
	}

	internal void SetResponsive(bool compact, bool narrow)
	{
		Classes.Set("compact", compact);
		Classes.Set("narrow", narrow);
		gridStatusBar.RowDefinitions[0].MinHeight = narrow ? 0 : SingleRowHeight;
		btnCancelCommand.IsVisible = compact && commandCanCancel;
	}

	internal void SetCommandCancellation(bool canCancel)
	{
		commandCanCancel = canCancel;
		btnCancelCommand.IsVisible = Classes.Contains("compact") && canCancel;
	}

	internal void SetCoordinates(string x, string y, string unit)
	{
		lblCanvasCordX.Text = x;
		lblCanvasCordY.Text = y;
		CanvasCoordinateUnit.Text = unit;
	}

	internal void SetZoomText(string text) => CanvasZoomReadout.Text = text;

	internal void SetOperationStatus(string text)
	{
		if (lblOperationStatus.Text == text)
			return;

		lblOperationStatus.Text = text;
		lblOperationStatus.IsVisible = !string.IsNullOrEmpty(text);
	}

	internal void SetPopupStatus(string text)
	{
		lblCadPopupStatus.Text = text;
		lblCadPopupStatus.IsVisible = !string.IsNullOrEmpty(text);
	}
}
