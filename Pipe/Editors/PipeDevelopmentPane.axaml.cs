using SteelsFab.Pipe.Geometry;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.VisualTree;
using SteelsFab.Localization;
using SteelsFab.Appearance;

namespace SteelsFab.Pipe.Editors
{
    internal sealed partial class PipeDevelopmentPane : UserControl
    {
        private IReadOnlyList<PipeDevelopment> drawings = [];
        private string? detail;
        private string? unavailablePart;
        private bool updatingPieces;
        private bool exporting;

        internal PipeDevelopmentPane()
        {
            InitializeComponent();
            heading.Text = PipeEditorText.PipeText("2DDevelopment");
            AutomationProperties.SetName(pieces, PipeEditorText.PipeText("DevelopmentPart"));
            pieces.SelectionChanged += (_, _) => SelectDrawing();
            fit.Content = PipeEditorText.PipeText("Fit");
            fit.Click += (_, _) => View.Fit();
            AutomationProperties.SetName(zoomOut, PipeEditorText.PipeText("ZoomOut"));
            AutomationProperties.SetName(zoomIn, PipeEditorText.PipeText("ZoomIn"));
            zoomOut.Click += (_, _) => View.ZoomBy(1 / 1.18);
            zoomIn.Click += (_, _) => View.ZoomBy(1.18);
            export.Content = PipeEditorText.PipeText("ExportDXF");
            export.Click += (_, _) =>
            {
                if (exporting || IsOutdated || View.Drawing is not { IsValid: true } drawing)
                {
                    return;
                }

                exporting = true;
                export.IsEnabled = false;
                try
                {
                    if (PipeDevelopmentExport.Save(drawing, this) is { } error)
                    {
                        status.Text = error;
                    }
                }
                finally
                {
                    exporting = false;
                    UpdateActions();
                }
            };
            copyToCad.Content = LocalizedText.Get("Workspace.CopyToCad");
            sendToCam.Content = LocalizedText.Get("Workspace.SendToCam");
            copyToCad.Click += async (_, _) => await Transfer(false).ConfigureAwait(true);
            sendToCam.Click += async (_, _) => await Transfer(true).ConfigureAwait(true);
            SizeChanged += (_, e) => Classes.Set("short", PipeEditorLayout.ShouldUsePreviewSideTools(e.NewSize));
            Loaded += (_, _) => UpdateActions();
            ActualThemeVariantChanged += (_, _) => ApplyPalette();
            ApplyPalette();
            SetDrawings([]);
        }

        private void ApplyPalette()
        {
            ThemeColors colors = new(ActualThemeVariant == ThemeVariant.Dark);
            Resources["PipePaneSurface"] = new SolidColorBrush(PipeCatalogCard.ColorFromRgb(colors.Surface));
            Resources["PipePaneCanvas"] = new SolidColorBrush(PipeCatalogCard.ColorFromRgb(colors.Canvas));
            Resources["PipePaneBorder"] = new SolidColorBrush(PipeCatalogCard.ColorFromRgb(colors.Border));
            Resources["PipePaneInput"] = new SolidColorBrush(PipeCatalogCard.ColorFromRgb(colors.Input));
            Resources["PipePaneText"] = new SolidColorBrush(PipeCatalogCard.ColorFromRgb(colors.Text));
            Resources["PipePaneMuted"] = new SolidColorBrush(PipeCatalogCard.ColorFromRgb(colors.Muted));
        }

        internal event Action<int>? SelectedPartChanged;

        internal bool IsOutdated { get; private set; }

        internal void SelectPart(int key, string? unavailableName = null)
        {
            for (int i = 0; i < drawings.Count; i++)
            {
                if (drawings[i].ModelPartIndex == key)
                {
                    unavailablePart = null;
                    pieces.SelectedIndex = i;
                    return;
                }
            }

            if (unavailableName != null)
            {
                unavailablePart = unavailableName;
                pieces.SelectedIndex = -1;
                SelectDrawing();
            }
        }

        internal void SetDrawings(IReadOnlyList<PipeDevelopment> next, string? description = null)
        {
            int previous = View.Drawing?.ModelPartIndex ?? -1;
            drawings = next;
            detail = description;
            unavailablePart = null;
            updatingPieces = true;
            try
            {
                pieces.ItemsSource = next;
                if (next.Count > 0)
                {
                    pieces.SelectedItem = next.FirstOrDefault(drawing => drawing.ModelPartIndex == previous) ?? next[0];
                }
            }
            finally
            {
                updatingPieces = false;
            }
            SetOutdated(false);
            SelectDrawing();
        }

        private void MarkOutdated()
        {
            UpdateActions();
            status.Text = PipeEditorText.PipeText("ParametersChangedSelectCalculateToUpdate");
        }

        private void SelectDrawing()
        {
            if (updatingPieces)
            {
                return;
            }

            View.Drawing = pieces.SelectedItem as PipeDevelopment;
            if (View.Drawing != null)
            {
                unavailablePart = null;
                SelectedPartChanged?.Invoke(View.Drawing.ModelPartIndex);
            }
            fit.IsEnabled = zoomIn.IsEnabled = zoomOut.IsEnabled = View.Drawing != null;
            pieces.IsEnabled = drawings.Count > 1 || (drawings.Count == 1 && View.Drawing == null);
            UpdateActions();
            if (IsOutdated)
            {
                MarkOutdated();
                return;
            }
            status.Text = View.Drawing != null
                ? $"{PipeEditorText.Format(View.Drawing.Width)} × {PipeEditorText.Format(View.Drawing.Height)} mm{detail}"
                : unavailablePart == null ? string.Empty : $"{unavailablePart} · " +
                    PipeEditorText.PipeText("NoDevelopmentForThisPart");
        }

        private void UpdateActions()
        {
            copyToCad.IsVisible = sendToCam.IsVisible =
                this.FindAncestorOfType<PipeWorkspace>()?.TransferDevelopment != null;
            export.IsEnabled = copyToCad.IsEnabled = sendToCam.IsEnabled =
                !IsOutdated && !exporting && View.Drawing is { IsValid: true } drawing &&
                drawing.Lines.Any(PipeCalculations.IsCutLine);
        }

        private async System.Threading.Tasks.Task Transfer(bool toCam)
        {
            if (exporting || IsOutdated || View.Drawing is not { IsValid: true } drawing ||
                drawing != pieces.SelectedItem ||
                this.FindAncestorOfType<PipeWorkspace>()?.TransferDevelopment is not { } transfer)
            {
                return;
            }

            List<IDrawObject> geometry = PipeDevelopmentExport.CopyCutGeometry(drawing, CommonConstants.MMScan);
            if (geometry.Count == 0)
            {
                return;
            }

            exporting = true;
            UpdateActions();
            try
            {
                await transfer(drawing.Name, geometry, toCam).ConfigureAwait(true);
            }
            finally
            {
                exporting = false;
                UpdateActions();
            }
        }

        internal event Action<bool>? DraftStateChanged;
        internal void SetOutdated(bool value)
        {
            if (IsOutdated == value)
            {
                return;
            }

            IsOutdated = value;
            if (value)
            {
                MarkOutdated();
            }

            DraftStateChanged?.Invoke(value);
        }
    }
}
