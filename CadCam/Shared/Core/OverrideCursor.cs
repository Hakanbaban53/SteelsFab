using SteelsCAM.CadCam.Shared.Canvases;
using SteelsCAM.CadCam.Shared.Rendering;
using System.Diagnostics;
using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Avalonia.Controls;

namespace SteelsCAM.CadCam.Shared.Core
{
    internal sealed class OverrideCursor : IDisposable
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
                KeepCursorValue(window.SetValue(InputElement.CursorProperty, cursor, BindingPriority.Animation));
                foreach (DrawingCanvasSurface surface in window.GetVisualDescendants().OfType<DrawingCanvasSurface>())
                {
                    KeepCursorValue(surface.SetValue(InputElement.CursorProperty, cursor, BindingPriority.Animation));
                }
            });
        }

        private void KeepCursorValue(IDisposable? value)
        {
            cursorValues.Add(value ?? throw new UnreachableException("The cursor value cannot be released."));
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
