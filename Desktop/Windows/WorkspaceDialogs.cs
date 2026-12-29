using SteelsFab.Pipe.Editors;
using SteelsFab.Pipe.Geometry;
using SteelsFab.CadCam.CAD.DrawingDialogs;
using SteelsFab.CadCam.CAM.DrawingDialogs;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.DrawingDialogs;
using System;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Markup.Xaml.MarkupExtensions;
using Avalonia.Media;
using Avalonia.VisualTree;
using SteelsFab.Data;
using SteelsFab.Localization;
using SteelsFab.Printing.Views;
using Buttons = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxButtons;
using IconKind = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;
using Result = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxResult;

namespace SteelsFab.Desktop.Windows
{
    internal sealed partial class MainWorkspace
    {
        private Action? dismissWorkspaceDialog;

        private Task ShowPrintPreview(PrintControlView preview)
        {
            preview.Classes.Add("touch");
            return ShowWorkspaceDialog(preview, PrintControlView.PreviewLabel, handler => preview.Finished += (_, _) => handler(),
                focus: null!, width: 760, canDismiss: () => preview.CanDismiss);
        }

        private Task ShowPipeBranchEditor(PipeBranchEditor editor)
        {
            editor.Classes.Add("touch");
            return ShowWorkspaceDialog(editor, PipeEditorText.PipeText("ConnectionBranches"),
                handler => editor.Finished += handler, editor.FocusFirstBranch, width: 650, compact: true);
        }

        private async Task PresentHostedWindow(Window dialog)
        {
            if (dialog.Content is not Control content)
            {
                return;
            }

            if (dialog is FrmPipeOptionDialog pipeOptions)
            {
                pipeOptions.ucPipesOptionDialog.PresentRequiredMessage = message =>
                    ShowWorkspaceMessage(message, dialog.Title!, Buttons.Ok, IconKind.Error);
            }

            dialog.Content = null;
            try
            {
                await ShowWorkspaceDialog(content, dialog.Title, handler =>
                    dialog.Closed += (_, _) => handler(), focus: null!, width: 700).ConfigureAwait(true);
            }
            finally
            {
                if (dialog is FrmPipeOptionDialog hostedPipeOptions)
                {
                    hostedPipeOptions.ucPipesOptionDialog.PresentRequiredMessage = null;
                }

                if (dialog.IsVisible)
                {
                    dialog.Close();
                }
            }
        }

        private async Task ShowCadProperties(DrawingProperties form)
        {
            form.Classes.Add("touch");
            await ShowWorkspaceDialog(form, LocalizedText.Get("Wpf.frmpropertydialogv2.Properties"),
                handler => form.Finished += handler, () =>
                {
                    form.Init();
                    form.FocusSelection();
                }, width: 560).ConfigureAwait(true);
        }

        private Task ShowRadiusSlotInput(RadiusSlotInput form)
        {
            form.Classes.Add("touch");
            form.PresentWarning = (message, title) => ShowWorkspaceMessage(message, title, Buttons.Ok, IconKind.Warning);
            return ShowWorkspaceDialog(form, form.Title, handler => form.Finished += handler,
                form.FocusCancel, width: 720);
        }

        private async Task ShowCopyArrayInput(CopyArrayInput form)
        {
            form.Classes.Add("touch");
            Action? finish = null;
            try
            {
                await ShowWorkspaceDialog(form, form.Title, handler =>
                {
                    finish = handler;
                    form.Finished += handler;
                }, form.FocusCancel, width: 620).ConfigureAwait(true);
            }
            finally
            {
                form.Finished -= finish;
            }
        }

        private async Task<bool> ShowScaleInput(ScaleInputParam draft)
        {
            DrawingInputForm form = new(draft, showMouseInput: false, inlineActions: false);
            DialogHelper.ApplyLocalizedResources(form, "frminputdialogv2");
            form.UseTouchLayout();
            await ShowWorkspaceDialog(form, LocalizedText.Get("Wpf.frminputdialogv2.Title"),
                handler => form.Finished += handler, form.FocusConfirmation, width: 460, compact: true).ConfigureAwait(true);
            return form.Accepted;
        }

        private void PresentWorkspaceCommandMessage(string message, string title, IconKind icon)
        {
            _ = ShowWorkspaceMessage(message, title, Buttons.Ok, icon);
        }

        private Task ShowRemnantSavePreview(RemnantSavePreview preview)
        {
            preview.Classes.Add("touch");
            return ShowWorkspaceDialog(preview, RemnantSavePreview.Title, handler => preview.Finished += handler,
                preview.FocusClose, width: 750, canDismiss: preview.TryDismiss);
        }

        private Task ShowPropertyGrid(PropertyGridForm form)
        {
            form.UseTouchLayout();
            return ShowWorkspaceDialog(form, form.Title, handler => form.Finished += handler,
                focus: null!, width: 480, compact: true);
        }

        private Task ShowPartScope(PartScopeSelection form)
        {
            form.UseTouchLayout();
            return ShowWorkspaceDialog(form, form.Title, handler => form.Finished += handler,
                form.FocusSelection, width: 510, compact: true);
        }

        private Task ShowInvalidCAxisWarning(InvalidCAxisWarning form)
        {
            form.Classes.Add("touch");
            return ShowWorkspaceDialog(form, form.Title, handler => form.Finished += handler,
                form.FocusAction, width: 480, compact: true);
        }

        private Task ShowDeleteBevelInput(DeleteBevelInput form)
        {
            form.Classes.Add("touch");
            return ShowWorkspaceDialog(form, form.Title, handler => form.Finished += handler,
                form.FocusType, width: 380, compact: true);
        }

        private Task ShowBevelInput(BevelInputWithPreview form)
        {
            form.Classes.Add("touch");
            form.PresentMessage = ShowWorkspaceMessage;
            return ShowWorkspaceDialog(form, form.Title, handler => form.Finished += handler,
                focus: null!, width: 1120, canDismiss: form.TryClose);
        }

        private async Task ShowLoopSettings(LoopSettingForm form)
        {
            form.Classes.Add("touch");
            Action? finish = null;
            try
            {
                await ShowWorkspaceDialog(form, LoopSettingForm.Title, handler =>
                {
                    finish = handler;
                    form.Finished += handler;
                }, form.FocusCancel, width: 400, compact: true).ConfigureAwait(true);
            }
            finally
            {
                form.Finished -= finish;
            }
        }

        private async Task<Result> ShowWorkspaceMessage(string text, string title, Buttons buttons, IconKind icon)
        {
            DialogMessage message = new(text, buttons, icon, noIsCancel: true);
            await ShowWorkspaceMessage(message, title ?? ProductIdentity.Name).ConfigureAwait(true);
            return message.Outcome == Result.None ? message.CloseResult : message.Outcome;
        }

        private Task ShowWorkspaceMessage(DialogMessage message, string title)
        {
            message.Classes.Add("touch");
            return ShowWorkspaceDialog(message, title, handler => message.Finished += handler,
                message.FocusPrimaryAction, width: 450, compact: true, canDismiss: () => !message.RequireChoice);
        }

        private async Task ShowWorkspaceDialog(Control view, string? title, Action<Action> subscribeToFinish,
            Action focus, double width, bool compact = false, string? titleResource = null, Func<bool>? canDismiss = null)
        {
            if (Content is not Grid surface || TopLevel.GetTopLevel(this) is not { } topLevel)
            {
                return;
            }

            IInputElement? previousFocus = topLevel.FocusManager?.GetFocusedElement();
            Action? previousDismiss = dismissWorkspaceDialog;
            Control previousView = surface.Children[^1];
            bool startsTask = previousDismiss == null;
            TaskCompletionSource completion = new(TaskCreationOptions.RunContinuationsAsynchronously);
            void Finish()
            {
                _ = completion.TrySetResult();
            }

            subscribeToFinish(Finish);

            DockPanel? panel = null;
            Control cardContent = view;
            if (!string.IsNullOrWhiteSpace(title) || titleResource != null)
            {
                TextBlock header = new()
                {
                    Text = title,
                    TextWrapping = TextWrapping.Wrap,
                    FontWeight = FontWeight.SemiBold,
                    Margin = new Thickness(14, 9, 14, 6),
                    [!TextBlock.ForegroundProperty] = new DynamicResourceExtension("ThemeText")
                };
                if (titleResource != null)
                {
                    header[!TextBlock.TextProperty] = new DynamicResourceExtension(titleResource);
                }

                _ = header.Bind(FlowDirectionProperty, view.GetObservable(FlowDirectionProperty));
                DockPanel.SetDock(header, Dock.Top);
                panel = new DockPanel { Children = { header, view } };
                cardContent = panel;
            }
            Border card = new()
            {
                Child = cardContent,
                MaxWidth = width,
                VerticalAlignment = compact ? VerticalAlignment.Center : VerticalAlignment.Stretch,
                [!Border.BackgroundProperty] = new DynamicResourceExtension("ThemeWindow"),
                [!Border.BorderBrushProperty] = new DynamicResourceExtension("ThemeBorder")
            };
            Grid layer = new()
            {
                Children = { card },
                Background = new SolidColorBrush(Color.FromArgb(110, 0, 0, 0)),
                Focusable = true,
                FlowDirection = view.FlowDirection
            };
            if (view is DrawingProperties properties)
            {
                properties.SelectPoint = () =>
                {
                    layer.IsVisible = false;
                    workspace.IsEnabled = true;
                    cadCanvas.Focus();
                };
                properties.ResumeEmbedded = pointButton =>
                {
                    workspace.IsEnabled = false;
                    layer.IsVisible = true;
                    if (pointButton?.Focus(NavigationMethod.Tab) != true)
                    {
                        properties.FocusSelection();
                    }
                };
            }
            KeyboardNavigation.SetTabNavigation(layer, KeyboardNavigationMode.Cycle);
            void SetCardBounds(Size availableSize)
            {
                bool framed = availableSize.Width >= width + 48 && availableSize.Height >= 340;
                // Without a frame the card covers the whole view, so a tall phone leaves no strips above and below it.
                card.MaxHeight = framed && !compact ? 760 : double.PositiveInfinity;
                card.Margin = framed ? new Thickness(24) : compact ? new Thickness(8) : default;
                card.BorderThickness = framed || compact ? new Thickness(1) : default;
                card.CornerRadius = framed || compact ? new CornerRadius(6) : default;
                if (view is EditPartQuantityForm quantity)
                {
                    quantity.SetSideActions(availableSize.Width >= 480 && availableSize.Height < 190);
                }

                if (view is PropertyGridForm propertiesForm)
                {
                    propertiesForm.SetSideActions(availableSize.Width >= 480 && availableSize.Height < 210);
                }

                if (view is DrawingInputForm { SelectedObject: ScaleInputParam } scale)
                {
                    scale.Classes.Set("side-actions", availableSize.Width >= 480 && availableSize.Height < 190);
                }

                if (view is LoopSettingForm loop)
                {
                    loop.SetShortLayout(availableSize.Height < 350);
                }
            }
            SetCardBounds(Bounds.Size);
            layer.SizeChanged += (_, args) => SetCardBounds(args.NewSize);
            layer.Loaded += (_, _) =>
            {
                _ = layer.Focus();
                focus?.Invoke();
            };
            layer.KeyDown += (_, args) =>
            {
                if (args.Key == Key.Escape)
                {
                    args.Handled = true;
                    if (canDismiss?.Invoke() != false)
                    {
                        Finish();
                    }
                }
            };
            void BackRequested(object? sender, RoutedEventArgs args)
            {
                args.Handled = true;
                foreach (Visual control in surface.Children[^1].GetVisualDescendants())
                {
                    switch (control)
                    {
                        case ComboBox { IsDropDownOpen: true } comboBox:
                            comboBox.IsDropDownOpen = false;
                            return;
                        case CalendarDatePicker { IsDropDownOpen: true } calendar:
                            calendar.IsDropDownOpen = false;
                            return;
                        case Control { ContextMenu: { IsOpen: true } menu }:
                            menu.Close();
                            return;
                        default:
                            break;
                    }
                }
                dismissWorkspaceDialog?.Invoke();
            }
            void OnDetached(object? sender, VisualTreeAttachmentEventArgs args)
            {
                dismissWorkspaceDialog?.Invoke();
            }

            if (startsTask)
            {
                topLevel.BackRequested += BackRequested;
                DetachedFromVisualTree += OnDetached;
            }
            dismissWorkspaceDialog = () =>
            {
                if (!this.IsAttachedToVisualTree() || canDismiss?.Invoke() != false)
                {
                    Finish();
                }
            };
            if (startsTask)
            {
                previousView.IsEnabled = false;
            }
            else
            {
                previousView.IsVisible = false;
            }

            surface.Children.Add(layer);
            try
            {
                await completion.Task.ConfigureAwait(true);
            }
            finally
            {
                dismissWorkspaceDialog = previousDismiss;
                if (startsTask)
                {
                    topLevel.BackRequested -= BackRequested;
                    DetachedFromVisualTree -= OnDetached;
                }
                if (view is DrawingProperties form)
                {
                    form.ReleasePointSelection();
                    form.SelectPoint = null;
                    form.ResumeEmbedded = null;
                }
                _ = surface.Children.Remove(layer);
                if (panel != null)
                {
                    _ = panel.Children.Remove(view);
                }

                if (startsTask)
                {
                    previousView.IsEnabled = true;
                }
                else
                {
                    previousView.IsVisible = true;
                }

                if (!this.IsAttachedToVisualTree())
                {
                    previousDismiss?.Invoke();
                }
                else if (previousFocus?.Focus() != true)
                {
                    _ = previousView.Focus();
                }
            }
        }
    }
}
