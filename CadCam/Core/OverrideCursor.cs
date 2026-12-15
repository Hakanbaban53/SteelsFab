using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Threading;
using Avalonia.VisualTree;
using SteelsCAM.CadCam.Directx2D;
using SteelsCAM.CadCam.WPFCanvas;

namespace SteelsCAM.CadCam;

public class OverrideCursor : IDisposable
{
	private readonly List<IDisposable> cursorValues = new();
	private Cursor cursor;

	public OverrideCursor(WPFCommonCanvas canvas, StandardCursorType type = StandardCursorType.Wait)
	{
		Dispatcher.UIThread.Invoke(() =>
		{
			var window = canvas.GetOwnerWindow() ?? ApplicationExtensions.BaseOwner;
			if (window == null)
				return;

			cursor = new Cursor(type);
			cursorValues.Add(window.SetValue(InputElement.CursorProperty, cursor, BindingPriority.Animation));
			foreach (var surface in window.GetVisualDescendants().OfType<CanvasDirect2D>())
			{
				cursorValues.Add(surface.SetValue(InputElement.CursorProperty, cursor, BindingPriority.Animation));
			}
		});
	}

	public void Dispose()
	{
		Dispatcher.UIThread.Invoke(() =>
		{
			foreach (var value in cursorValues)
				value.Dispose();
			cursorValues.Clear();
			cursor?.Dispose();
			cursor = null;
		});
	}
}
