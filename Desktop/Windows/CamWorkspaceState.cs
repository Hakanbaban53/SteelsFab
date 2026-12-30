using SteelsFab.CadCam.CAM.DrawingDialogs;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.CAM.Reports;
using SteelsFab.CadCam.Shared.Canvases;
using SteelsFab.CadCam.Shared.Commands;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.Data;
using SteelsFab.Localization;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Avalonia.Interactivity;
using Avalonia.Threading;
using DrawingModifiers = Avalonia.Input.KeyModifiers;

namespace SteelsFab.Desktop.Windows
{
    /// <summary>Keeps the canvas overlay, the sheet figures, undo and the selection-dependent commands in step with the canvas.</summary>
    internal sealed partial class MainWorkspace
    {
        private CamCanvasOverlay? camOverlay;
        private bool camStateScheduled;
        private (long Revision, int Leads, bool Current, string? Sheet, int Shapes, double Width, double Height)? figuresKey;

        private void InitializeCamOverlay()
        {
            camOverlay = new CamCanvasOverlay();
            drawingSurface.CamOverlay.Content = camOverlay;
            void Run(Action<object?, RoutedEventArgs> command)
            {
                Dispatcher.UIThread.Post(() => command(this, new RoutedEventArgs()));
            }

            camOverlay.SheetStepRequested += StepSheet;
            camOverlay.RapidMovesRequested += ShowRapidMoves;
            camOverlay.TouchTools.FitRequested += FitCanvasToWindow;
            ConnectSelecting(camOverlay.TouchTools, () => camCanvas, camCanvasDx);
            camOverlay.TouchTools.RepeatRequested += () => drawingStatusBar?.Repeat();
            camOverlay.TouchTools.SnapToggleRequested += () => Run(ToggleSnapPoints);
            camOverlay.TouchTools.OrthogonalToggleRequested += () =>
            {
                ToggleOrthogonalMode();
                ScheduleCamState();
            };
            camOverlay.CuttingStrategyRequested += () => Run(CamCuttingStrategy_Click);
            camOverlay.PartSpacingCommitRequested += CommitCamPartSpacing;
            camOverlay.TouchTools.MoveRequested += () => Run(QuickAccessMoveShape_Click);
            camOverlay.TouchTools.RotateRequested += () => Run(QuickAccessRotateWithAngleCAM_Click);
            camOverlay.TouchTools.CopyRequested += () => Run(QuickAccessCopyShape_Click);
            camOverlay.TouchTools.MirrorRequested += () => Run(QuickAccessHMirror_Click);
            camOverlay.TouchTools.DeleteRequested += () => Run(QuickAccessDeleteShape_Click);

            CamEmptyJob emptyJob = drawingSurface.EmptyJob;
            emptyJob.NewJob.Click += (_, _) => Run(NewJobButton_Click);
            emptyJob.OpenNesting.Click += (_, _) => Run(QuickAccessOpen_Click);
            emptyJob.AddSheet.Click += (_, _) => Run(CamAddSheet_Click);
        }

        private void RefreshCamOverlayResources()
        {
            if (camOverlay == null)
            {
                return;
            }

            drawingSurface.EmptyJob.RefreshResources();
            drawingSurface.EmptyJob.FlowDirection = camWorkspacePanel!.FlowDirection;
            DialogHelper.ApplyThemeResources(camOverlay);
            DialogHelper.ApplyLocalizedResources(camOverlay, "ucoptiondialog");
            foreach (string key in new[] { "PartSpacing", "CamPartSpacingInvalid", "FitToWindow", "LPB_MoveShape", "LPB_RotateShape",
                         "LPB_CopyShape", "LPB_Mirror", "LPB_DeleteShape" })
            {
                if (TryFindText(key) is string text)
                {
                    camOverlay.Resources[key] = text;
                }
            }

            SetSelectingTexts(camOverlay.TouchTools);
            camOverlay.Resources["Cam.ShowRapidMoves"] = LocalizedText.GetRequired("Cam.ShowRapidMoves");
            camOverlay.FlowDirection = camWorkspacePanel.FlowDirection;
            drawingSurface.DescribeSidePanel(TryFindText("Parts") ?? string.Empty);
            ScheduleCamState();
        }

        /// <summary>Refreshes once after a burst of canvas changes.</summary>
        private void ScheduleCamState()
        {
            if (camStateScheduled || camOverlay == null)
            {
                return;
            }

            camStateScheduled = true;
            Dispatcher.UIThread.Post(() =>
            {
                camStateScheduled = false;
                RefreshCamState();
            }, DispatcherPriority.Background);
        }

        private void RefreshCamState()
        {
            CommonCanvas canvas = CurrentAppMode == CommonEnums.EApplicationMode.CAD ? cadCanvas : camCanvas;
            RefreshCadTouchTools();
            sideTools.qabtnUndo.IsEnabled = canvas.DataModel?.CanUndo() == true;
            sideTools.qabtnRedo.IsEnabled = canvas.DataModel?.CanRedo() == true;
            bool cam = CurrentAppMode is CommonEnums.EApplicationMode.CAM or CommonEnums.EApplicationMode.PipeCam;
            List<CAMShapeTool> selected = cam && camCanvas.DataModel != null
                ? [.. camCanvas.DataModel.SelectedObjects.OfType<CAMShapeTool>()] : [];
            bool hasSelection = selected.Count > 0;
            bool canCopy = hasSelection && PartPanelHelper.CanPlaceCopies(selected, camCanvas);
            UpdateSelectionCommands(cam, hasSelection, canCopy);
            if (!cam || camCanvas.DataModel == null)
            {
                return;
            }

            camWorkspacePanel!.Export.CanExport = CamSheetsCount > 1 || camCanvas.DataModel.ActiveDrawingObjects.OfType<CAMShapeTool>().Any();
            camOverlay!.ShowSelection(hasSelection
                ? new CamSelection(selected.Count, SelectedPartName(selected), canCopy) : null);
            camOverlay.TouchTools.ShowMultiSelect(camCanvas.IsMultiSelecting,
                camCanvas.CurrentCommand is SelectCommand or NoneCommand or MoveCommand { IsOnlyReadied: true }, Unselected(camCanvas));
            UcSheetInfo? sheet = SelectedPanel;
            int index = sheet == null ? -1 : pnlMultiSheet!.Children.IndexOf(sheet);
            camOverlay.ShowSheet(index, pnlMultiSheet!.Children.Count, sheet == null ? null : string.Create(CultureInfo.CurrentUICulture.NumberFormat,
                $"{sheet.SheetSize.Width} × {sheet.SheetSize.Height} {CamPanelUnit}"));
            camOverlay.ShowJob(CamJobSummary, SheetInfoToopTip, DistanceBwShapes ?? string.Empty, CamPanelUnit,
                TryFindText(IsPipeCamPanel ? "PipeCuttingDirection" : "CuttingStrategy") ?? string.Empty);
            camOverlay.ShowModes(camCanvas.ConfigurationSettings?.SnapPointSettings?.SnapPointEnable == true,
                camCanvas.CanDrawStraight, Configuration.GetConfiguration().ShowRapidMoves);
            drawingSurface.ShowEmptyJob(CamSheetsCount == 0 && !IsCamBusy, canAddSheet: CamPartsCount > 0);
            camSheetStrip!.ShowTitles();
            RefreshSheetFigures(sheet);
        }

        private void UpdateSelectionCommands(bool cam, bool hasSelection, bool canCopy)
        {
            // CAD asks for a selection as part of its commands, so only CAM disables them.
            bool enabled = !cam || hasSelection;
            sideTools.qabtnMoveShape.IsEnabled = sideTools.qabtnDeleteShape.IsEnabled = enabled;
            sideTools.qabtnCopyShape.IsEnabled = !cam || canCopy;
            sideTools.LeftRotateCam.IsEnabled = sideTools.LeftMirrorCam.IsEnabled = sideTools.qabtnCopyAsArray.IsEnabled =
                sideTools.qabtnMakeGroup.IsEnabled = sideTools.qabtnMark.IsEnabled = enabled;
            topTools.btnRotateShape.IsEnabled = topTools.btnRotateWithAngle.IsEnabled = topTools.btnMirrorVertical.IsEnabled =
                topTools.btnMirrorHorizontal.IsEnabled = topTools.btnCopyAsArray.IsEnabled = topTools.btnMakeGroup.IsEnabled = enabled;
            if (cam)
            {
                topTools.btnAutoLoop.IsEnabled = topTools.btnCommonCutExplode.IsEnabled = hasSelection;
            }

            sideTools.ShowSelectionHint(cam && !hasSelection);
        }

        private string? SelectedPartName(List<CAMShapeTool> selected)
        {
            string[] names = [.. selected.Select(shape => Convert.ToString(shape.Data, CultureInfo.CurrentCulture)).Distinct()
                .Select(data => PartPanelHelper.GetPartInfoFromData(data, camCanvas)?.Title).OfType<string>().Take(2)];
            return names.Length == 1 ? names[0] : null;
        }

        private void RefreshSheetFigures(UcSheetInfo? sheet)
        {
            (long, int, bool, string?, int, double, double) key = (camCanvas.DataModel.UndoRedoBuffer.GeometryRevision, camCanvas.ToolPath.Count, camCanvas.IsToolPathCurrent,
                sheet?.Name, camCanvas.DataModel.ActiveDrawingObjects.Count, camCanvas.Width, camCanvas.Height);
            if (key == figuresKey)
            {
                return;
            }

            figuresKey = key;
            sheet?.ShowContents([.. camCanvas.DataModel.ActiveDrawingObjects.OfType<CAMShapeTool>()]);
            SheetFigures? figures = null;
            try
            {
                figures = sheet == null ? null : ReportHelper.SummarizeSheet(camCanvas);
            }
            catch (Exception error) when (ErrorPolicy.IsRecoverable(error))
            {
                ExceptionHelper.LogError(error);
            }

            camWorkspacePanel!.ShowFigures(figures,
                camCanvas.ConfigurationSettings.MeasurementUnit == CommonEnums.EMeasurementUnit.INCH);
        }

        private void StepSheet(int step)
        {
            int index = SelectedPanel == null ? -1 : pnlMultiSheet!.Children.IndexOf(SelectedPanel);
            int target = index + step;
            if (!IsCamBusy && index >= 0 && target >= 0 && target < pnlMultiSheet!.Children.Count)
            {
                SheetClicked((UcSheetInfo)pnlMultiSheet.Children[target], DrawingModifiers.None);
            }
        }

        private void ShowRapidMoves(bool show)
        {
            Configuration configuration = Configuration.GetConfiguration();
            configuration.ShowRapidMoves = show;
            Configuration.Save(configuration);
            camCanvas.DataModel.ActiveLayer.IsDirty = true;
            camCanvas.DoInvalidate();
        }
    }
}
