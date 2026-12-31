using System;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Media;
using SteelsFab.Localization;

namespace SteelsFab.Desktop.Windows
{
    /// <summary>What the task card shows for the selection.</summary>
    internal readonly record struct TouchSelection(string Text, string? Detail, bool CanCopy);

    /// <summary>
    /// The controls that touch screens float over the CAD and CAM drawing instead of a status bar: one card for the task at
    /// hand, and the view modes.
    /// </summary>
    internal sealed partial class CanvasTouchTools : UserControl
    {
        private TouchSelection? selection;
        private string? step;
        private bool commandCanCancel;
        private bool compact;
        private bool multi;
        private bool canSelect = true;
        private string? waitingTool;
        private bool canSelectMore = true;

        public CanvasTouchTools()
        {
            InitializeComponent();
            RapidToggle.Click += (_, _) => RapidMovesRequested?.Invoke(RapidToggle.IsChecked == true);
            FitButton.Click += (_, _) => FitRequested?.Invoke();
            RepeatButton.Click += (_, _) => RepeatRequested?.Invoke();
            CancelButton.Click += (_, _) => CancelRequested?.Invoke();
            SnapToggle.Click += (_, _) => SnapToggleRequested?.Invoke();
            OrthoToggle.Click += (_, _) => OrthogonalToggleRequested?.Invoke();
            TrackingToggle.Click += (_, _) => TrackingToggleRequested?.Invoke();
            MultiButton.Click += (_, _) => MultiSelectRequested?.Invoke();
            CardMultiButton.Click += (_, _) => MultiSelectRequested?.Invoke();
            SelectAllButton.Click += (_, _) => SelectAllRequested?.Invoke();
            ContinueButton.Click += (_, _) => ContinueRequested?.Invoke();
            FinishButton.Click += (_, _) => FinishRequested?.Invoke();
            AutomationProperties.SetName(FinishButton, LocalizedText.GetRequired("Common.Ok"));
            MoreButton.Click += (_, _) => MoreRequested?.Invoke();
            ValuesButton.Click += (_, _) => ValuesRequested?.Invoke();
            MoveButton.Click += (_, _) => MoveRequested?.Invoke();
            RotateButton.Click += (_, _) => RotateRequested?.Invoke();
            CopyButton.Click += (_, _) => CopyRequested?.Invoke();
            MirrorButton.Click += (_, _) => MirrorRequested?.Invoke();
            DeleteButton.Click += (_, _) => DeleteRequested?.Invoke();
            ShowTask();
        }

        internal event Action<bool>? RapidMovesRequested;
        internal event Action? FitRequested;
        internal event Action? RepeatRequested;
        internal event Action? CancelRequested;
        internal event Action? SnapToggleRequested;
        internal event Action? OrthogonalToggleRequested;
        internal event Action? TrackingToggleRequested;
        internal event Action? ValuesRequested;
        internal event Action? MultiSelectRequested;
        internal event Action? SelectAllRequested;
        internal event Action? ContinueRequested;
        internal event Action? FinishRequested;
        internal event Action? MoreRequested;
        internal event Action? MoveRequested;
        internal event Action? RotateRequested;
        internal event Action? CopyRequested;
        internal event Action? MirrorRequested;
        internal event Action? DeleteRequested;

        /// <summary>CAD edits the values of a shape and tracks points; CAM shows its rapid moves.</summary>
        internal void UseForCad()
        {
            HasValuesButton = TrackingToggle.IsVisible = true;
            RapidToggle.IsVisible = false;
        }

        /// <summary>Whether an open drawer leaves little of the drawing, so that a card takes the place of the view modes.</summary>
        internal bool IsCompact
        {
            get => compact;
            set
            {
                compact = value;
                ShowTask();
            }
        }

        /// <summary>The values are one tap away in a closed drawer; beside the drawing they are on screen already.</summary>
        internal bool HasValuesButton
        {
            get => ValuesButton.IsVisible;
            set => ValuesButton.IsVisible = value;
        }

        internal void ShowModes(bool snap, bool orthogonal, bool rapidMoves = false, bool tracking = false)
        {
            SnapToggle.IsChecked = snap;
            OrthoToggle.IsChecked = orthogonal;
            RapidToggle.IsChecked = rapidMoves;
            TrackingToggle.IsChecked = tracking;
        }

        /// <param name="repeatLabel">What the repeat button repeats, or null without one.</param>
        /// <param name="canCancel">Whether a command runs that can be cancelled.</param>
        /// <param name="hint">The running command's next step, or null when there is nothing to tell.</param>
        /// <param name="canFinish">Whether the step goes on until it is said to be done, which a keyboard does with Enter.</param>
        internal void ShowCommands(string? repeatLabel, bool canCancel, string? hint, bool canFinish = false)
        {
            FinishButton.IsVisible = canFinish;
            commandCanCancel = canCancel;
            step = canCancel && !string.IsNullOrEmpty(hint) ? hint : null;
            RepeatButton.IsVisible = repeatLabel != null;
            ToolTip.SetTip(RepeatButton, repeatLabel);
            AutomationProperties.SetName(RepeatButton, repeatLabel);
            ShowTask();
        }

        /// <param name="selecting">Whether each tap adds to the selection.</param>
        /// <param name="available">Whether no command runs that would take the taps for itself.</param>
        /// <param name="unselected">How many shapes could still be selected.</param>
        /// <param name="tool">The tool that waits for the selection, or null when the selection comes first.</param>
        internal void ShowMultiSelect(bool selecting, bool available, int unselected, string? tool = null)
        {
            waitingTool = selecting ? tool : null;
            multi = selecting;
            canSelect = available;
            canSelectMore = unselected > 0;
            ShowTask();
        }

        internal void ShowSelection(TouchSelection? selected)
        {
            selection = selected;
            CopyButton.IsEnabled = selected?.CanCopy == true;
            ShowTask();
        }

        // The step of a running command comes before the selection: its actions would only start another command.
        private void ShowTask()
        {
            bool choosing = step == null && selection != null;
            bool picking = step == null && multi;
            TaskCard.IsVisible = step != null || selection != null || commandCanCancel || picking;
            bool waiting = picking && waitingTool != null;
            SelectionBar.IsVisible = choosing && !waiting;
            ContinueButton.IsVisible = waiting && choosing;
            ContinueButton.Content = waitingTool;
            MultiButton.IsVisible = canSelect && (canSelectMore || selection != null);
            CardMultiButton.IsVisible = choosing && !picking && canSelectMore;
            MoreButton.IsVisible = choosing && !waiting;
            SelectAllButton.IsVisible = picking && canSelectMore;
            // The view modes help while drawing or moving; beside the actions they would only cover the drawing.
            ModePill.IsVisible = !choosing && !picking && !(compact && TaskCard.IsVisible);
            TaskText.Text = step ?? selection?.Text ?? (picking ? waitingTool ?? LocalizedText.GetRequired("TouchSelect.Several") : null);
            TaskText.TextWrapping = step == null ? TextWrapping.NoWrap : TextWrapping.Wrap;
            TaskDetail.Text = choosing ? selection?.Detail : picking ? LocalizedText.GetRequired("TouchSelect.Hint") : null;
            TaskDetail.IsVisible = TaskDetail.Text != null;
            // Width stays before height in right-to-left languages; the hint is a sentence.
            if (choosing)
            {
                TaskDetail.FlowDirection = FlowDirection.LeftToRight;
            }
            else
            {
                TaskDetail.ClearValue(FlowDirectionProperty);
            }
        }
    }
}
