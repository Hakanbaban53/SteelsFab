using System;
using Avalonia.Controls;

namespace SteelsCAM.Desktop;

public partial class DrawingStatusBar : UserControl
{
	public DrawingStatusBar() => InitializeComponent();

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
	}

	internal void SetCoordinates(string x, string y, string unit)
	{
		lblCanvasCordX.Text = x;
		lblCanvasCordY.Text = y;
		CanvasCoordinateUnit.Text = unit;
	}

	internal void SetZoomText(string text) => CanvasZoomReadout.Text = text;

	internal bool SetOperationStatus(string text)
	{
		if (lblOperationStatus.Text == text)
			return false;

		lblOperationStatus.Text = text;
		lblOperationStatus.IsVisible = !string.IsNullOrEmpty(text);
		return true;
	}

	internal void SetPopupStatus(string text)
	{
		lblCadPopupStatus.Text = text;
		lblCadPopupStatus.IsVisible = !string.IsNullOrEmpty(text);
	}
}
