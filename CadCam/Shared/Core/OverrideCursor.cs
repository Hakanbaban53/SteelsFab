using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Threading;
using Avalonia.VisualTree;
using SteelsCAM.CadCam.Rendering;
using SteelsCAM.CadCam.Canvases;
using Avalonia.Controls;

namespace SteelsCAM.CadCam
{
    public sealed class OverrideCursor : IDisposable
    {
        private readonly List<IDisposable> cursorValues = [];
        private Cursor? cursor;

        public OverrideCursor(CommonCanvas canvas, StandardCursorType type = StandardCursorType.Wait)
        {
            Dispatcher.UIThread.Invoke(() =>
            {
                Window? window = canvas.GetOwnerWindow() ?? ApplicationExtensions.BaseOwner;
                if (window == null)
                {
                    return;
                }

                cursor = new Cursor(type);
                cursorValues.Add(window.SetValue(InputElement.CursorProperty, cursor, BindingPriority.Animation));
                foreach (DrawingCanvasSurface surface in window.GetVisualDescendants().OfType<DrawingCanvasSurface>())
                {
                    cursorValues.Add(surface.SetValue(InputElement.CursorProperty, cursor, BindingPriority.Animation));
                }
            });
        }

        public void Dispose()
        {
            Dispatcher.UIThread.Invoke(() =>
            {
                foreach (IDisposable value in cursorValues)
                {
                    value.Dispose();
                }

                cursorValues.Clear();
                cursor?.Dispose();
                cursor = null;
            });
        }
    }
}
