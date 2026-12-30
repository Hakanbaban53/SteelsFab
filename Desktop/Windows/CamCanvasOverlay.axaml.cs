using SteelsFab.Localization;
using System;
using System.Globalization;
using Avalonia.Controls;
using Avalonia.Input;

namespace SteelsFab.Desktop.Windows
{
    /// <summary>What the selection bar shows for the selected parts.</summary>
    internal readonly record struct CamSelection(int Count, string? Name, bool CanCopy);

    /// <summary>The controls floating over the CAM canvas: sheet switcher, job chips, view modes and selection actions.</summary>
    internal partial class CamCanvasOverlay : UserControl
    {
        private CamSelection? selection;
        private string? step;
        private bool commandCanCancel;

        public CamCanvasOverlay()
        {
            InitializeComponent();
            PreviousSheet.Click += (_, _) => SheetStepRequested?.Invoke(-1);
            NextSheet.Click += (_, _) => SheetStepRequested?.Invoke(1);
            RapidPill.Click += (_, _) => RapidMovesRequested?.Invoke(RapidPill.IsChecked == true);
            RapidToggle.Click += (_, _) => RapidMovesRequested?.Invoke(RapidToggle.IsChecked == true);
            FitButton.Click += (_, _) => FitRequested?.Invoke();
            RepeatButton.Click += (_, _) => RepeatRequested?.Invoke();
            CancelButton.Click += (_, _) => CancelRequested?.Invoke();
            SnapToggle.Click += (_, _) => SnapToggleRequested?.Invoke();
            OrthoToggle.Click += (_, _) => OrthogonalToggleRequested?.Invoke();
            StrategyChip.Click += (_, _) => CuttingStrategyRequested?.Invoke();
            MoveButton.Click += (_, _) => MoveRequested?.Invoke();
            RotateButton.Click += (_, _) => RotateRequested?.Invoke();
            CopyButton.Click += (_, _) => CopyRequested?.Invoke();
            MirrorButton.Click += (_, _) => MirrorRequested?.Invoke();
            DeleteButton.Click += (_, _) => DeleteRequested?.Invoke();
            CamPartSpacing.LostFocus += (_, _) => PartSpacingCommitRequested?.Invoke(CamPartSpacing);
            CamPartSpacing.KeyDown += (_, args) =>
            {
                if (args.Key == Key.Enter)
                {
                    args.Handled = true;
                    PartSpacingCommitRequested?.Invoke(CamPartSpacing);
                }
            };
            ShowSelection(null);
        }

        internal event Action<int>? SheetStepRequested;
        internal event Action<bool>? RapidMovesRequested;
        internal event Action? FitRequested;
        internal event Action? RepeatRequested;
        internal event Action? CancelRequested;
        internal event Action? SnapToggleRequested;
        internal event Action? OrthogonalToggleRequested;
        internal event Action? CuttingStrategyRequested;
        internal event Action<TextBox>? PartSpacingCommitRequested;
        internal event Action? MoveRequested;
        internal event Action? RotateRequested;
        internal event Action? CopyRequested;
        internal event Action? MirrorRequested;
        internal event Action? DeleteRequested;

        /// <summary>The job chips. Touch screens show them in the drawer, so they do not cover the sheet.</summary>
        internal Control DetachChips(bool toDrawer)
        {
            ChipsHost.Content = toDrawer ? null : Chips;
            ChipsFrame.IsVisible = !toDrawer;
            Chips.Classes.Set("joined", !toDrawer);
            Chips.ItemSpacing = Chips.LineSpacing = toDrawer ? 6 : 0;
            return Chips;
        }

        internal void SetLayout(bool sidePanel)
        {
            Root.Classes.Set("side", sidePanel);
            ViewTools.IsVisible = sidePanel;
            TouchTools.IsVisible = !sidePanel;
        }

        internal void ShowSheet(int index, int count, string? size)
        {
            SheetSwitcher.IsVisible = count > 0;
            SheetPosition.Text = string.Format(CultureInfo.CurrentCulture, LocalizedText.GetRequired("Cam.SheetPosition"), index + 1, count);
            SheetSize.Text = size;
            // With one sheet there is nowhere to step, so only its name and size show.
            PreviousSheet.IsVisible = NextSheet.IsVisible = count > 1;
            SheetSwitcher.Padding = new Avalonia.Thickness(count > 1 ? 2 : 8, 2);
            PreviousSheet.IsEnabled = index > 0;
            NextSheet.IsEnabled = index >= 0 && index < count - 1;
        }

        internal void ShowJob(string? summary, string? details, string spacing, string unit, string strategy)
        {
            MaterialChip.IsVisible = !string.IsNullOrEmpty(summary);
            Material.Text = summary;
            ToolTip.SetTip(MaterialChip, details);
            SpacingValue.Text = $"{spacing} {unit}";
            SpacingUnit.Text = unit;
            if (!CamPartSpacing.IsKeyboardFocusWithin)
            {
                CamPartSpacing.Text = spacing;
            }

            StrategyChip.Content = strategy;
        }

        internal void ShowSpacingError(bool invalid)
        {
            SpacingError.IsVisible = invalid;
        }

        internal void ShowModes(bool snap, bool orthogonal, bool rapidMoves)
        {
            SnapToggle.IsChecked = snap;
            OrthoToggle.IsChecked = orthogonal;
            RapidToggle.IsChecked = RapidPill.IsChecked = rapidMoves;
        }

        /// <param name="repeatLabel">What the repeat button repeats, or null without one.</param>
        /// <param name="canCancel">Whether a command runs that can be cancelled.</param>
        /// <param name="hint">The running command's next step, or null when there is nothing to tell.</param>
        internal void ShowCommands(string? repeatLabel, bool canCancel, string? hint)
        {
            commandCanCancel = canCancel;
            step = canCancel && !string.IsNullOrEmpty(hint) ? hint : null;
            RepeatButton.IsVisible = repeatLabel != null;
            ToolTip.SetTip(RepeatButton, repeatLabel);
            Avalonia.Automation.AutomationProperties.SetName(RepeatButton, repeatLabel);
            ShowTask();
        }

        internal void ShowSelection(CamSelection? selected)
        {
            selection = selected;
            CopyButton.IsEnabled = selected?.CanCopy == true;
            ShowTask();
        }

        // The step of a running command comes before the selection: its actions would only start another command.
        private void ShowTask()
        {
            bool choosing = step == null && selection != null;
            TaskCard.IsVisible = step != null || selection != null || commandCanCancel;
            SelectionBar.IsVisible = choosing;
            // The view modes help while drawing or moving; beside the actions they would only cover the sheet.
            ModePill.IsVisible = !choosing;
            TaskText.Text = step ?? (selection is { } selected ? Describe(selected) : null);
            TaskDetail.Text = choosing && selection is { CanCopy: false } ? LocalizedText.GetRequired("Cam.NoCopiesLeft") : null;
            TaskDetail.IsVisible = TaskDetail.Text != null;
        }

        private static string Describe(CamSelection selected)
        {
            string note = string.Format(CultureInfo.CurrentCulture, LocalizedText.GetRequired("Cam.SelectionCount"), selected.Count);
            return string.IsNullOrEmpty(selected.Name) ? note : note + " · " + selected.Name;
        }
    }
}
