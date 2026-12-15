using System;
using System.ComponentModel;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Input;
using System.Windows.Interop;
using Avalonia.Controls;
using Avalonia.Controls.Embedding;
using Avalonia.VisualTree;

namespace SteelsCAM.CadCam.Directx2D;

internal sealed class WpfAvaloniaHost : HwndHost
{
	private readonly Control content;
	private readonly bool sizeToContent;
	private readonly bool acceptsDrop;
	private readonly bool focusableContent;
	private readonly bool contentHandlesNavigation;
	private EmbeddableControlRoot root;

	internal WpfAvaloniaHost(Control content, bool sizeToContent = false, bool acceptsDrop = false, bool focusableContent = false,
		bool contentHandlesNavigation = false)
	{
		this.content = content;
		this.sizeToContent = sizeToContent;
		this.acceptsDrop = acceptsDrop;
		this.focusableContent = focusableContent || sizeToContent;
		this.contentHandlesNavigation = contentHandlesNavigation;
		if (this.focusableContent)
		{
			Focusable = true;
			KeyboardNavigation.SetIsTabStop(this, true);
		}
	}

	protected override HandleRef BuildWindowCore(HandleRef parent)
	{
		var view = new EmbeddableControlRoot { Content = content };
		try
		{
			var handle = view.TryGetPlatformHandle().Handle;
			if (SetParent(handle, parent.Handle) == IntPtr.Zero)
				throw new Win32Exception(Marshal.GetLastWin32Error());

			view.Prepare();
			// Dragged files continue to go to the main window while it owns the workspace.
			if (!acceptsDrop)
				RevokeDragDrop(handle);
			view.StartRendering();
			root = view;
			if (sizeToContent)
				InvalidateMeasure();
			if (content is WPFCadCanvasDirect2D)
				ComponentDispatcher.ThreadFilterMessage += ForwardCanvasEditorKey;
			return new HandleRef(this, handle);
		}
		catch
		{
			view.Content = null;
			view.Dispose();
			throw;
		}
	}

	protected override Size MeasureOverride(Size constraint)
	{
		if (!sizeToContent)
			return base.MeasureOverride(constraint);

		content.Measure(new Avalonia.Size(constraint.Width, constraint.Height));
		return new Size(content.DesiredSize.Width, content.DesiredSize.Height);
	}

	protected override void DestroyWindowCore(HandleRef window)
	{
		if (content is WPFCadCanvasDirect2D)
			ComponentDispatcher.ThreadFilterMessage -= ForwardCanvasEditorKey;
		root.StopRendering();
		root.Content = null;
		root.Dispose();
		root = null;
	}

	internal void FocusDrawingInput()
	{
		if (Handle != IntPtr.Zero && content is WPFCadCanvasDirect2D cad
			&& cad.DrawingInputControl is { IsEffectivelyVisible: true } input)
		{
			SetFocus(Handle);
			input.FocusInput();
		}
	}

	private void ForwardCanvasEditorKey(ref MSG message, ref bool handled)
	{
		const int keyDown = 0x0100;
		const int keyUp = 0x0101;
		if (handled || message.hwnd != Handle || message.message is not (keyDown or keyUp)
			|| content is not WPFCadCanvasDirect2D cad
			|| root?.FocusManager?.GetFocusedElement() is not Control focused)
			return;

		if (cad.DrawingInputControl is { } input && input.IsVisualAncestorOf(focused))
		{
			if (!TranslateAcceleratorCore(ref message, Keyboard.Modifiers))
			{
				TranslateMessage(ref message);
				DispatchMessage(ref message);
			}
			handled = true;
		}
		else if (Keyboard.Modifiers == ModifierKeys.None && cad.ImageOpacityControl.IsVisualAncestorOf(focused)
			&& KeyInterop.KeyFromVirtualKey(message.wParam.ToInt32()) is Key.Left or Key.Right or Key.Up or Key.Down
			or Key.PageUp or Key.PageDown or Key.Home or Key.End or Key.Space or Key.Enter)
		{
			// Deliver the key before the WPF window routes it to CAD commands.
			DispatchMessage(ref message);
			handled = true;
		}
	}

	protected override bool TranslateAcceleratorCore(ref MSG message, ModifierKeys modifiers)
	{
		const int keyDown = 0x0100;
		const int keyUp = 0x0101;
		const int systemKeyDown = 0x0104;
		const int systemKeyUp = 0x0105;
		if (content is not (CanvasDirect2D or WPFCanvasDirect2D))
		{
			const int tab = 0x09;
			if (message.message == keyDown && modifiers == ModifierKeys.None
				&& root?.FocusManager?.GetFocusedElement() is { } focused)
			{
				var key = KeyInterop.KeyFromVirtualKey(message.wParam.ToInt32());
				bool horizontalNavigation = key is Key.Left or Key.Right or Key.Home or Key.End;
				if ((focused is Avalonia.Controls.TabItem && horizontalNavigation)
					|| (contentHandlesNavigation && (horizontalNavigation || key is Key.Up or Key.Down)))
				{
					DispatchMessage(ref message);
					return true;
				}
			}
			if (message.message == keyDown && message.wParam.ToInt32() == tab && root?.FocusManager is { } focus)
			{
				bool backwards = (modifiers & ModifierKeys.Shift) != 0;
				if (focus.GetFocusedElement() == FindTabStop(first: backwards))
				{
					var direction = backwards ? FocusNavigationDirection.Previous : FocusNavigationDirection.Next;
					return ((IKeyboardInputSink)this).KeyboardInputSite?.OnNoMoreTabStops(new TraversalRequest(direction)) == true;
				}
			}
			return base.TranslateAcceleratorCore(ref message, modifiers);
		}

		if (message.message is not (keyDown or keyUp or systemKeyDown or systemKeyUp)
			|| PresentationSource.FromVisual(this) is not { } source)
			return base.TranslateAcceleratorCore(ref message, modifiers);

		var args = new KeyEventArgs(Keyboard.PrimaryDevice, source, message.time,
			KeyInterop.KeyFromVirtualKey(message.wParam.ToInt32()))
		{
			RoutedEvent = message.message is keyDown or systemKeyDown ? Keyboard.PreviewKeyDownEvent : Keyboard.PreviewKeyUpEvent
		};
		RaiseEvent(args);
		return args.Handled;
	}

	protected override bool TabIntoCore(TraversalRequest request)
	{
		bool last = request.FocusNavigationDirection is FocusNavigationDirection.Last or FocusNavigationDirection.Previous;
		if (!focusableContent || root == null || FindTabStop(first: !last) is not { } stop)
			return base.TabIntoCore(request);

		SetFocus(Handle);
		return stop.Focus(Avalonia.Input.NavigationMethod.Tab);
	}

	private Control FindTabStop(bool first)
	{
		var tabStops = content.GetSelfAndVisualDescendants().OfType<Control>()
			.Where(control => control.Focusable && control.IsTabStop
				&& control.IsEffectivelyVisible && control.IsEffectivelyEnabled);
		return first ? tabStops.FirstOrDefault() : tabStops.LastOrDefault();
	}

	protected override IntPtr WndProc(IntPtr hwnd, int message, IntPtr wParam, IntPtr lParam, ref bool handled)
	{
		const int getAutomationObject = 0x003d;
		// Keep the embedded controls' own UI Automation provider available to Windows.
		if (focusableContent && message == getAutomationObject)
		{
			handled = false;
			return IntPtr.Zero;
		}
		return base.WndProc(hwnd, message, wParam, lParam, ref handled);
	}

	[DllImport("user32.dll", SetLastError = true)]
	private static extern IntPtr SetParent(IntPtr child, IntPtr parent);

	[DllImport("user32.dll")]
	private static extern IntPtr SetFocus(IntPtr window);

	[DllImport("user32.dll", EntryPoint = "DispatchMessageW")]
	private static extern IntPtr DispatchMessage(ref MSG message);

	[DllImport("user32.dll")]
	private static extern bool TranslateMessage(ref MSG message);

	[DllImport("ole32.dll")]
	private static extern int RevokeDragDrop(IntPtr handle);
}
