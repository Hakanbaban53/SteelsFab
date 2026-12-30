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
        private ContentControl chipsPlace;

        public CamCanvasOverlay()
        {
            InitializeComponent();
            chipsPlace = ChipsHost;
            PreviousSheet.Click += (_, _) => SheetStepRequested?.Invoke(-1);
            NextSheet.Click += (_, _) => SheetStepRequested?.Invoke(1);
            RapidPill.Click += (_, _) => RapidMovesRequested?.Invoke(RapidPill.IsChecked == true);
            TouchTools.RapidMovesRequested += show => RapidMovesRequested?.Invoke(show);
            StrategyChip.Click += (_, _) => CuttingStrategyRequested?.Invoke();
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
        internal event Action? CuttingStrategyRequested;
        internal event Action<TextBox>? PartSpacingCommitRequested;

        /// <summary>The job chips. Touch screens show them in the drawer, so they do not cover the sheet.</summary>
        /// <param name="drawer">Where the drawer shows them, or null for over the sheet.</param>
        internal void PlaceChips(ContentControl? drawer)
        {
            // Moving them closes the spacing field, and the keyboard that opens for it changes the layout again.
            ContentControl place = drawer ?? ChipsHost;
            if (chipsPlace == place)
            {
                return;
            }

            chipsPlace.Content = null;
            chipsPlace = place;
            ChipsFrame.IsVisible = drawer == null;
            Chips.Classes.Set("joined", drawer == null);
            Chips.ItemSpacing = Chips.LineSpacing = drawer == null ? 0 : 6;
            place.Content = Chips;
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
            TouchTools.ShowModes(snap, orthogonal, rapidMoves);
            RapidPill.IsChecked = rapidMoves;
        }

        internal void ShowSelection(CamSelection? selected)
        {
            TouchTools.ShowSelection(selected is { } parts
                ? new TouchSelection(Describe(parts), parts.CanCopy ? null : LocalizedText.GetRequired("Cam.NoCopiesLeft"), parts.CanCopy) : null);
        }

        private static string Describe(CamSelection selected)
        {
            string note = string.Format(CultureInfo.CurrentCulture, LocalizedText.GetRequired("Cam.SelectionCount"), selected.Count);
            return string.IsNullOrEmpty(selected.Name) ? note : note + " · " + selected.Name;
        }
    }
}
