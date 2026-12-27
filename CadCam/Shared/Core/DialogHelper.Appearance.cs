using SteelsFab.CadCam.Shared.DrawingDialogs;
using System;
using System.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Platform;
using Avalonia.Styling;
using Avalonia.Threading;
using SteelsFab.Data;

namespace SteelsFab.CadCam.Shared.Core
{
    internal static partial class DialogHelper
    {
        public static void ApplyDialogResources(Window window, string? section = null)
        {
            ArgumentNullException.ThrowIfNull(window);
            if (section != null)
            {
                ApplyLocalizedResources(window, section);
            }

            void ApplyTheme(object? sender, EventArgs args)
            {
                window.RequestedThemeVariant = AppTheme.IsDark ? ThemeVariant.Dark : ThemeVariant.Light;
                ApplyThemeResources(window);
            }
            ApplyTheme(null, EventArgs.Empty);
            AppTheme.Changed += ApplyTheme;
            window.Closed += (_, _) => AppTheme.Changed -= ApplyTheme;
        }

        internal static void ApplyThemeResources(Control control)
        {
            AppTheme.ApplyResources(control);
        }

        /// <summary>
        /// Set on single-view platforms (Android), which cannot open a message window or block until it closes.
        /// </summary>
        internal static Action<string, string, CommonEnums.MessageBoxIcon>? PresentInline { get; set; }

        internal static CommonEnums.MessageBoxResult ShowMessage(Window? owner, string? text, string? title = null,
            CommonEnums.MessageBoxButtons buttons = CommonEnums.MessageBoxButtons.Ok,
            CommonEnums.MessageBoxIcon icon = CommonEnums.MessageBoxIcon.None, bool noIsCancel = false,
            (string Yes, string No)? choices = null)
        {
            if (!Dispatcher.UIThread.CheckAccess())
            {
                return Dispatcher.UIThread.Invoke(() => ShowMessage(owner, text, title, buttons, icon, noIsCancel, choices));
            }

            if (PresentInline is { } present)
            {
                // A question cannot wait for its answer here, so it is only shown and nothing gets confirmed.
                present(text ?? string.Empty, title ?? ProductIdentity.Name, icon);
                return buttons switch
                {
                    CommonEnums.MessageBoxButtons.Ok or CommonEnums.MessageBoxButtons.DoNotShowAgainOk => CommonEnums.MessageBoxResult.Ok,
                    CommonEnums.MessageBoxButtons.YesNo => CommonEnums.MessageBoxResult.No,
                    CommonEnums.MessageBoxButtons.OkCancel or CommonEnums.MessageBoxButtons.ContinueCancel
                        or CommonEnums.MessageBoxButtons.YesNoCancel => CommonEnums.MessageBoxResult.Cancel,
                    _ => CommonEnums.MessageBoxResult.Cancel
                };
            }

            MessageBoxWindow dialog = CreateMessage(text, title, buttons, icon, noIsCancel);
            if (choices is { } labels)
            {
                dialog.SetChoiceLabels(labels.Yes, labels.No);
            }
            ShowAvaloniaDialog(owner, dialog);
            return dialog.Outcome;
        }

        internal static async Task<CommonEnums.MessageBoxResult> ShowOwnedMessageAsync(Window owner,
            string? text, string? title, CommonEnums.MessageBoxButtons buttons, CommonEnums.MessageBoxIcon icon)
        {
            MessageBoxWindow dialog = CreateMessage(text, title, buttons, icon, noIsCancel: false);
            FitToWorkingArea(owner, dialog);
            await dialog.ShowDialog(owner).ConfigureAwait(true);
            return dialog.Outcome;
        }

        private static MessageBoxWindow CreateMessage(string? text, string? title, CommonEnums.MessageBoxButtons buttons,
            CommonEnums.MessageBoxIcon icon, bool noIsCancel)
        {
            MessageBoxWindow dialog = new(text, title ?? ProductIdentity.Name, buttons, icon, noIsCancel: noIsCancel);
            ApplyDialogResources(dialog);
            return dialog;
        }

        public static void ShowAvaloniaDialog(Window? owner, Window dialog)
        {
            ArgumentNullException.ThrowIfNull(dialog);
            if (owner is not { IsVisible: true }
                && Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
            {
                owner = desktop.Windows.FirstOrDefault(window => window.IsActive && window.IsVisible) ?? desktop.MainWindow;
            }

            ShowOwnedAvaloniaDialog(owner is { IsVisible: true } ? owner : null, dialog);
        }

        internal static void ShowOwnedAvaloniaDialog(Window? owner, Window dialog, bool allowHide = false)
        {
            if (dialog.Classes.Contains("fit-work-area"))
            {
                FitToWorkingArea(owner, dialog);
            }

            DispatcherFrame frame = new();
            void EndFrameOnClose(object? sender, EventArgs e)
            {
                frame.Continue = false;
            }

            void EndFrameOnHide(object? sender, AvaloniaPropertyChangedEventArgs e)
            {
                if (e.Property == Visual.IsVisibleProperty && !dialog.IsVisible)
                {
                    frame.Continue = false;
                }
            }

            dialog.Closed += EndFrameOnClose;
            if (allowHide)
            {
                dialog.PropertyChanged += EndFrameOnHide;
            }

            try
            {
                if (owner == null)
                {
                    dialog.Show();
                    if (dialog.IsVisible)
                    {
                        Dispatcher.UIThread.PushFrame(frame);
                    }

                    return;
                }

                Task completion = dialog.ShowDialog(owner);
                if (dialog.IsVisible && !completion.IsCompleted)
                {
                    Dispatcher.UIThread.PushFrame(frame);
                }

                if (!allowHide || completion.IsCompleted)
                {
                    completion.GetAwaiter().GetResult();
                }
            }
            finally
            {
                dialog.Closed -= EndFrameOnClose;
                if (allowHide)
                {
                    dialog.PropertyChanged -= EndFrameOnHide;
                }
            }
        }

        internal static void FitToWorkingArea(Window? owner, Window dialog)
        {
            Screen? screen = (owner?.Screens.ScreenFromWindow(owner))
                ?? dialog.Screens.Primary ?? (dialog.Screens.All is { Count: > 0 } screens ? screens[0] : null);
            if (screen == null)
            {
                return;
            }

            // WorkingArea excludes reserved desktop space, but the window still needs room for its frame.
            const double horizontalFrameAllowance = 16;
            const double verticalFrameAllowance = 48;
            double width = Math.Max(dialog.MinWidth, (screen.WorkingArea.Width / screen.Scaling) - horizontalFrameAllowance);
            double height = Math.Max(dialog.MinHeight, (screen.WorkingArea.Height / screen.Scaling) - verticalFrameAllowance);
            dialog.MaxWidth = Math.Min(dialog.MaxWidth, width);
            dialog.MaxHeight = Math.Min(dialog.MaxHeight, height);
            if (dialog.Width > width)
            {
                dialog.Width = width;
            }

            if (dialog.Height > height)
            {
                dialog.Height = height;
            }
        }
    }
}
