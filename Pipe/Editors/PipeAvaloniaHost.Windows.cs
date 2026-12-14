using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Avalonia.Controls.Embedding;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.VisualTree;
using AvaloniaControl = Avalonia.Controls.Control;

namespace SteelsCAM.Pipe;

internal sealed class PipeAvaloniaHost(AvaloniaControl content) : Control
{
    private EmbeddableControlRoot root;

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        var view = new EmbeddableControlRoot { Content = content };
        try
        {
            IntPtr window = view.TryGetPlatformHandle().Handle;
            if (SetParent(window, Handle) == IntPtr.Zero)
                throw new Win32Exception(Marshal.GetLastWin32Error());
            view.Prepare();
            root = view;
            view.AddHandler(InputElement.PointerPressedEvent, FocusEmbeddedWindow, RoutingStrategies.Tunnel);
            if (content is PipeModelPane model)
                model.Preview.PointerEntered += FocusAssemblyOnEnter;
            UpdateClientSize();
            view.StartRendering();
        }
        catch
        {
            if (content is PipeModelPane model)
                model.Preview.PointerEntered -= FocusAssemblyOnEnter;
            root = null;
            view.Content = null;
            view.Dispose();
            throw;
        }
    }

    protected override void OnHandleDestroyed(EventArgs e)
    {
        if (root != null)
        {
            if (content is PipeModelPane model)
                model.Preview.PointerEntered -= FocusAssemblyOnEnter;
            root.StopRendering();
            root.Content = null;
            root.Dispose();
            root = null;
        }
        base.OnHandleDestroyed(e);
    }

    protected override void OnSizeChanged(EventArgs e)
    {
        base.OnSizeChanged(e);
        UpdateClientSize();
    }

    private void UpdateClientSize()
    {
        if (root?.TryGetPlatformHandle() is { } window)
            MoveWindow(window.Handle, 0, 0, ClientSize.Width, ClientSize.Height, true);
    }

    private void FocusEmbeddedWindow(object sender, PointerPressedEventArgs e)
    {
        if (e.Source is PipeDevelopmentView or PipePreviewControl && root?.TryGetPlatformHandle() is { } window)
            SetFocus(window.Handle);
    }

    private void FocusAssemblyOnEnter(object sender, PointerEventArgs e)
    {
        if (FindForm()?.ActiveControl is not TextBoxBase && root?.TryGetPlatformHandle() is { } window)
        {
            SetFocus(window.Handle);
            ((PipePreviewControl)sender).Focus(NavigationMethod.Pointer);
        }
    }

    protected override bool IsInputKey(Keys keyData)
    {
        // Let the embedded viewport and open part picker consume their navigation keys.
        return root?.FocusManager?.GetFocusedElement() switch
        {
            PipeDevelopmentView or PipePreviewControl when keyData is Keys.Left or Keys.Right or Keys.Up or Keys.Down or Keys.Home
                or Keys.Add or Keys.Subtract or Keys.Oemplus or Keys.OemMinus => true,
            Avalonia.Controls.ComboBox { IsDropDownOpen: true } or Avalonia.Controls.ComboBoxItem
                when keyData is Keys.Up or Keys.Down or Keys.Home or Keys.End or Keys.Enter or Keys.Escape => true,
            _ => base.IsInputKey(keyData)
        };
    }

    protected override void OnGotFocus(EventArgs e)
    {
        base.OnGotFocus(e);
        if (root?.TryGetPlatformHandle() is not { } window)
            return;
        SetFocus(window.Handle);
        foreach (var child in content.GetVisualDescendants())
        {
            if (child is AvaloniaControl { Focusable: true, IsTabStop: true, IsEffectivelyEnabled: true, IsEffectivelyVisible: true } stop
                && stop.Focus(NavigationMethod.Tab))
                break;
        }
    }

    [DllImport("user32.dll", SetLastError = true)]
    private static extern IntPtr SetParent(IntPtr window, IntPtr parent);

    [DllImport("user32.dll")]
    private static extern IntPtr SetFocus(IntPtr window);

    [DllImport("user32.dll")]
    private static extern bool MoveWindow(IntPtr window, int x, int y, int width, int height, bool repaint);
}
