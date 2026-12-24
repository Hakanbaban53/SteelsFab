using System.Diagnostics;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Platform;
using Avalonia.Controls.Primitives;
using Avalonia.Markup.Xaml.MarkupExtensions;
using Avalonia.Threading;

namespace SteelsCAM.CadCam.Shared.Core
{
    internal static class ActivityInsets
    {
        internal static void ApplyTo(TemplatedControl view)
        {
            view[!TemplatedControl.BackgroundProperty] = new DynamicResourceExtension("ThemeWindow");
            Thickness margin = view.Margin;
            TopLevel? host = null;
            IInputPane? inputPane = null;
            view.Loaded += (_, _) =>
            {
                if (TopLevel.GetTopLevel(view) is not { InsetsManager: { } insets } topLevel)
                {
                    return;
                }

                insets.DisplayEdgeToEdgePreference = true;
                inputPane = topLevel.InputPane;
                if (inputPane == null)
                {
                    return;
                }

                host = topLevel;
                inputPane.StateChanged += InputPaneStateChanged;
                insets.SafeAreaChanged += SafeAreaChanged;
                host.SizeChanged += HostSizeChanged;
                RefreshKeyboardMargin();
            };
            view.Unloaded += (_, _) =>
            {
                if (inputPane == null)
                {
                    return;
                }

                inputPane.StateChanged -= InputPaneStateChanged;
                ((host ?? throw new UnreachableException("host has no value.")).InsetsManager ?? throw new UnreachableException("InsetsManager has no value.")).SafeAreaChanged -= SafeAreaChanged;
                host.SizeChanged -= HostSizeChanged;
                host = null;
                inputPane = null;
                view.Margin = margin;
            };

            void InputPaneStateChanged(object? sender, InputPaneStateEventArgs e)
            {
                SetKeyboardMargin(e.NewState == InputPaneState.Open ? e.EndRect.Height : 0);
            }

            void SafeAreaChanged(object? sender, SafeAreaChangedArgs e)
            {
                ScheduleKeyboardRefresh();
            }

            void HostSizeChanged(object? sender, SizeChangedEventArgs e)
            {
                ScheduleKeyboardRefresh();
            }

            // Android can resize the input pane during rotation without a keyboard visibility change.
            void ScheduleKeyboardRefresh()
            {
                Dispatcher.UIThread.Post(RefreshKeyboardMargin, DispatcherPriority.Loaded);
            }

            void RefreshKeyboardMargin()
            {
                SetKeyboardMargin(inputPane is { State: InputPaneState.Open } pane ? pane.OccludedRect.Height : 0);
            }

            void SetKeyboardMargin(double keyboardHeight)
            {
                view.Margin = new Thickness(margin.Left, margin.Top, margin.Right, margin.Bottom + keyboardHeight);
            }
        }
    }
}
