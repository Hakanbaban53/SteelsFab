using SteelsFab.CadCam.CAD.Canvases;
using SteelsFab.CadCam.CAM.ImportExport;
using SteelsFab.CadCam.Shared.Canvases;
using SteelsFab.CadCam.Shared.Rendering;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System;
using System.Globalization;
using SteelsFab.Localization;
using Avalonia.Interactivity;
using Avalonia.Input;
using Avalonia.Platform.Storage;
using Avalonia.Threading;
using AvaloniaDragDrop = Avalonia.Input.DragDrop;
using DrawingKey = Avalonia.Input.Key;
using DrawingModifiers = Avalonia.Input.KeyModifiers;
using SteelsFab.CadCam.Shared.Commands;
using SteelsFab.CadCam.Shared.Core;

namespace SteelsFab.Desktop.Windows
{
    internal sealed partial class MainWorkspace
    {
        public bool IsCompactBottomPanel { get; private set; }
        public bool IsNarrowBottomPanel { get; private set; }
        public int CamPartsCount => camCanvas.ActivePartsCollection.Count;
        public int CamSheetsCount => pnlMultiSheet?.Children.Count ?? 0;

        public bool PartSortingAvailable => CamPartsCount > 1;

        private DrawingStatusBar? drawingStatusBar;
        private CamWorkspacePanel? camWorkspacePanel;
        private CamPartStrip? camPartStrip;
        private CamSheetStrip? camSheetStrip;
        private Avalonia.Controls.Panel? pnlMultiSheet;

        private void InitializeCamWorkspacePanel()
        {
            camWorkspacePanel = new CamWorkspacePanel { DataContext = this };
            camPartStrip = camWorkspacePanel.Parts;
            camSheetStrip = camWorkspacePanel.Sheets;
            pnlMultiSheet = camSheetStrip.SheetCards;
            camPartStrip.SetParts(camCanvas.ActivePartsCollection);
            drawingSurface.PlaceCamTools(camWorkspacePanel, beside: true);
            camCanvas.ActivePartsCollection.CollectionChanged += (_, _) => Dispatcher.UIThread.EnsureUIThread(OnCamPartsCountChanged);
            InitializeCamOverlay();
            InitializeCadTouchTools();
            drawingSurface.SizeChanged += (_, _) => ApplyCamLayout(Bounds.Height);

            void Run(EventHandler<RoutedEventArgs> command)
            {
                Dispatcher.UIThread.Post(() => command(this, new RoutedEventArgs()), DispatcherPriority.Normal);
            }

            camWorkspacePanel.AddPartRequested += () => Run(AddPartButton_Click);
            camWorkspacePanel.AddSheetRequested += () => Run(CamAddSheet_Click);
            camWorkspacePanel.DeleteSheetRequested += () => Run(async (_, _) => await DeleteSelectedCamSheets().ConfigureAwait(true));
            camWorkspacePanel.SheetSizeRequested += () => Run(CamSheetSize_Click);
            camWorkspacePanel.SheetMarginsRequested += () => Run(CamSheetMargins_Click);
            camWorkspacePanel.SimulationRequested += () => Run(SimulationButton_Click);
            camWorkspacePanel.ExportRequested += format => Dispatcher.UIThread.Post(() => _ = ExportCam(format));
            camWorkspacePanel.CustomPartSortRequested += () => Run(ToggleHiddenParts);
            camWorkspacePanel.PartSortRequested += camCanvas.SetPartSort;

            camPartStrip.PartSelected += NestPartManually;
            camPartStrip.PartDeleted += HidePart;
            camPartStrip.CopyToCadRequested += CopyCamPartToCad;
            camPartStrip.EditPartRequested += dialog => DialogHelper.ShowOwnedAvaloniaDialog(OwnerWindow, dialog);
            camPartStrip.EmbeddedEditPartRequested += form => _ = PresentEditPartQuantity(form);
            pnlMultiSheet.Children.CollectionChanged += (_, _) =>
            {
                NotifyPropertyChanged(nameof(CamSheetsCount));
                ScheduleCamState();
            };
        }

        private void OnCamPartsCountChanged()
        {
            NotifyPropertyChanged(nameof(CamPartsCount));
            NotifyPropertyChanged(nameof(PartSortingAvailable));
        }

        private void ConnectWorkspaceFileDrops(Avalonia.Controls.Control workspace)
        {
            List<string> SupportedPaths(DragEventArgs e)
            {
                if (IsPipeWorkspaceSelected || cadBeforeCorrection != null || transferringParts || e.DataTransfer.TryGetFiles() is not { Length: > 0 } files)
                {
                    return [];
                }

                List<string> paths = [.. files.Select(file => file.TryGetLocalPath()!)];
                return CurrentAppMode == CommonEnums.EApplicationMode.CAM
                    ? !IsCamBusy && paths.All(path => File.Exists(path) &&
                        FileManager.HasSupportedExtension(path, AddPart.SupportedPartFileTypes())) ? paths : []
                    : paths.Count == 1 && File.Exists(paths[0]) &&
                    (GCodeProgram.IsProgramExtension(paths[0]) || Path.GetExtension(paths[0]).ToUpperInvariant()
                        is ".DXF" or ".JPEG" or ".JPG" or ".GIF" or ".PNG" or ".BMP")
                    ? paths : [];
            }

            void OnDragOver(object? sender, DragEventArgs e)
            {
                e.DragEffects = SupportedPaths(e).Count > 0 ? DragDropEffects.Copy : DragDropEffects.None;
            }

            AvaloniaDragDrop.SetAllowDrop(workspace, true);
            AvaloniaDragDrop.AddDragEnterHandler(workspace, OnDragOver);
            AvaloniaDragDrop.AddDragOverHandler(workspace, OnDragOver);
            AvaloniaDragDrop.AddDropHandler(workspace, async (_, e) =>
            {
                List<string> paths = SupportedPaths(e);
                e.DragEffects = paths.Count > 0 ? DragDropEffects.Copy : DragDropEffects.None;
                e.Handled = true;
                if (paths.Count == 0)
                {
                    return;
                }

                if (CurrentAppMode == CommonEnums.EApplicationMode.CAM)
                {
                    await AddWorkspaceParts(parts =>
                    {
                        parts.QueuePartFiles(paths);
                        return Task.FromResult(true);
                    }).ConfigureAwait(true);
                }
                else if (GCodeProgram.IsProgramExtension(paths[0]))
                {
                    await ReadCadProgram(paths[0]).ConfigureAwait(true);
                }
                else if (Path.GetExtension(paths[0]).Equals(".dxf", StringComparison.OrdinalIgnoreCase))
                {
                    if (await ConfirmCadReplacement().ConfigureAwait(true))
                    {
                        await OpenCadDxf(paths[0]).ConfigureAwait(true);
                    }
                }
                else
                {
                    LoadImage(paths[0]);
                }
            });
        }

        private void RefreshCamWorkspaceResources()
        {
            DialogHelper.ApplyThemeResources(camWorkspacePanel!);
            foreach (string key in new[] {
                "Parts", "Sheets", "Simulation", "AddPart", "CamSortParts", "CamSortShort", "AddSheet", "CamSheetActions",
                "CamDeleteSelectedSheet", "SortByName", "SortBySize", "SortByQuantity", "SortByRemainingQuantity",
                "Ascending", "Descending", "CustomSort", "CamEmptyParts", "CamPartPlace", "CamPartExcluded", "NoDataFound", "Edit", "Delete", "CamSelectSheet", "CamSheetWidth", "CamSheetHeight", "CamSheetCopies"
            })
            {
                if (TryFindText(key) is string label)
                {
                    camWorkspacePanel!.Resources[key] = label;
                }
            }
            foreach (string key in new[] { "Cam.Utilization", "Cam.Piercings", "Cam.CutLength" })
            {
                camWorkspacePanel!.Resources[key] = LocalizedText.GetRequired(key);
            }
            camWorkspacePanel!.Resources["CamPanelUnit"] = CamPanelUnit;
            foreach (string key in new[] { "PartSpacing", "CamPartSpacingInvalid" })
            {
                camWorkspacePanel!.Resources[key] = TryFindText(key);
            }
            camWorkspacePanel!.Export.Refresh();
            RefreshCamSheetActionCaptions();
            RefreshCamOverlayResources();
        }

        private void RefreshCamSheetActionCaptions()
        {
            if (camWorkspacePanel == null)
            {
                return;
            }

            camWorkspacePanel.Resources["CamSelectedSheetSize"] = TryFindText(IsPipeCamPanel ? "PipeSheetSize" : "SheetSize");
            camWorkspacePanel.Resources["CamSelectedSheetMargins"] = TryFindText(IsPipeCamPanel ? "PipeSheetMargins" : "SheetMargins");
        }

        private void InitializeStatusBar()
        {
            drawingStatusBar = drawingSurface.StatusBar;
            drawingStatusBar.CancelRequested += (_, _) => CancelCommand(this, null!);
            drawingStatusBar.CommandsChanged += () =>
            {
                camOverlay?.TouchTools.ShowCommands(drawingStatusBar.RepeatLabel, drawingStatusBar.CanCancel,
                    CamStepHint(drawingStatusBar.OperationStatus));
                RefreshCadTouchTools();
            };
            drawingStatusBar.SnapToggleRequested += (_, _) => ToggleSnapPoints(this, null!);
            drawingStatusBar.OrthogonalToggleRequested += (_, _) => ToggleOrthogonalMode();
            drawingStatusBar.TrackingToggleRequested += (_, _) => ToggleTrackingMode();
            drawingStatusBar.ConnectZoomButtons(
                () => StatusZoomWindow_Click(this, null!), () => StatusFitToWindow_Click(this, null!),
                () => ZoomWindowZoomOutButton_Click(this, null!), () => ZoomWindowZoomInButton_Click(this, null!));
        }

        // A move readied by the selection has no step to tell: the actions for the selection say more.
        private string? CamStepHint(string? status)
        {
            return camCanvas.CurrentCommand is MoveCommand { IsOnlyReadied: true } ? null : status;
        }

        private void ToggleOrthogonalMode()
        {
            CommonCanvas canvas = CurrentAppMode == CommonEnums.EApplicationMode.CAD ? cadCanvas : camCanvas;
            _ = canvas.HandleDrawingKeyDown(DrawingKey.F8, DrawingModifiers.None);
            UpdateInteractionModes();
        }

        private void ToggleTrackingMode()
        {
            if (CurrentAppMode != CommonEnums.EApplicationMode.CAD)
            {
                return;
            }

            TemporaryTrackSnapPointHelper.ToggleTemporaryTracking(cadCanvas);
            cadCanvas.EnableMouseMove();
            UpdateInteractionModes();
        }

        private void RefreshStatusBarResources()
        {
            DialogHelper.ApplyLocalizedResources(drawingStatusBar!, "ucoptiondialog");
            DialogHelper.ApplyThemeResources(drawingStatusBar!);
            foreach (string key in new[] { "ZoomWindow", "FitToWindow", "ZoomOut", "ZoomIn" })
            {
                if (TryFindText(key) is string label)
                {
                    drawingStatusBar!.Resources[key] = label;
                }
            }
        }

        private void UpdateStatusMessage(string text)
        {
            drawingStatusBar!.SetOperationStatus(text);
            UpdateCommandCancellation();
            UpdateInteractionModes();
        }

        private void UpdateInteractionModes()
        {
            if (drawingStatusBar == null)
            {
                return;
            }

            CommonCanvas canvas = CurrentAppMode == CommonEnums.EApplicationMode.CAD
                ? cadCanvas
                : camCanvas;
            SnapPointSettings? snapSettings = canvas?.ConfigurationSettings?.SnapPointSettings;
            drawingStatusBar.SetInteractionModes(
                snapSettings?.SnapPointEnable == true,
                canvas?.CanDrawStraight == true,
                canvas is CadCanvas && snapSettings?.TemporaryTrackSnapPointEnable == true);
        }

        private void InitializeBottomPanel()
        {
            RefreshStatusBarResources();
            RefreshCamWorkspaceResources();
            ResetBottomCoordinates();
            UpdateBottomZoom();
            UpdateInteractionModes();
        }

        private void ResetBottomCoordinates()
        {
            CommonCanvas drawing = CurrentAppMode == CommonEnums.EApplicationMode.CAD
                ? cadCanvas : camCanvas;
            if (drawingStatusBar != null && drawing?.ConfigurationSettings != null)
            {
                ShowCoordinates(0.0, 0.0, drawing.ConfigurationSettings.MeasurementUnit);
            }
        }

        private void UpdateBottomPanelLayout(double width, double height)
        {
            if (width <= 0 || height <= 0)
            {
                return;
            }

            ApplyCamLayout(height);
            UpdateStatusBarLayout();
        }

        /// <summary>The bar follows the room beside the menu and the side panel, not the whole window.</summary>
        private void UpdateStatusBarLayout()
        {
            double width = drawingStatusBar is { Bounds.Width: > 0 } bar ? bar.Bounds.Width : Bounds.Width;
            IsCompactBottomPanel = width < 640;
            IsNarrowBottomPanel = width < (commandLayout == CommandLayout.Phone ? 465 : 560);
            drawingStatusBar?.SetResponsive(IsCompactBottomPanel, IsNarrowBottomPanel);
        }

        private void ApplyCamLayout(double height)
        {
            if (camWorkspacePanel == null)
            {
                return;
            }

            bool side = commandLayout == CommandLayout.Desktop;
            bool phone = commandLayout == CommandLayout.Phone;
            drawingSurface.PlaceCamTools(camWorkspacePanel, side);
            // An upright tablet has the width of its drawing taken by a side panel, so it gets the drawer as CAM does.
            bool cadBeside = side || (!phone && Bounds.Width >= MainWindowTopTools.CadRowWidth);
            drawingSurface.PlaceCadPanel(cadBeside, side ? 260 : 280, touch: !side);
            camWorkspacePanel.SetLayout(side, phone, drawingSurface.Bounds.Height > 0 ? drawingSurface.Bounds.Height : height);
            if (camOverlay != null)
            {
                camOverlay.SetLayout(side);
                camWorkspacePanel.Chips.Content = null;
                Avalonia.Controls.Control chips = camOverlay.DetachChips(!side);
                camWorkspacePanel.Chips.Content = side ? null : chips;
            }

            ShowPanelCommandsOnce();
            ScheduleCamState();
        }

        /// <summary>
        /// The open side panel has its own Add Part and Export, and the drawer keeps Export on screen, so the rail only
        /// offers what is not there already.
        /// </summary>
        private void ShowPanelCommandsOnce()
        {
            sideTools.btnAddPart.IsVisible = !drawingSurface.IsSidePanelOpen;
            sideTools.ShowExport(commandLayout == CommandLayout.Desktop && !drawingSurface.IsSidePanelOpen);
        }

        private void CadViewportPanned(object? sender, EventArgs e)
        {
            if (CurrentAppMode != CommonEnums.EApplicationMode.CAD)
            {
                return;
            }

            UnitPoint point = cadCanvasDx.MousePoint;
            ShowCoordinates(Math.Round(point.X, 3), Math.Round(point.Y, 3), cadCanvas.ConfigurationSettings.MeasurementUnit);
            RefreshCadRulers();
        }

        private void UpdateBottomZoom()
        {
            if (drawingStatusBar == null)
            {
                return;
            }

            DrawingCanvasControl canvas = CurrentAppMode == CommonEnums.EApplicationMode.CAD
                ? cadCanvasDx : camCanvasDx;
            double scale = canvas?.GetZoomValue() ?? 1.0;
            drawingStatusBar.SetZoomText((scale * 100).ToString("0.##", CultureInfo.CurrentUICulture.NumberFormat) + "%");
        }
    }
}
