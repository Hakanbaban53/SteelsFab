using System.Globalization;
using System.Runtime.CompilerServices;
using SteelsFab.Data;
using SteelsFab.CadCam.Shared.Canvases;
using SteelsFab.CadCam.Shared.Core;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using Avalonia.VisualTree;
using Avalonia.Threading;
using SteelsFab.CadCam.CAM.ImportExport;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.CAM.Sheets;
using SteelsFab.Localization;
using MessageBoxIconKind = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;
using Avalonia.Input;
using SteelsFab.CadCam.CAD.Commands;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.Desktop.Windows
{
    internal sealed partial class MainWorkspace
    {
        private IReadOnlyList<string> lastGCodeOutputs = [];
        private (IStorageFile? File, string? Name) cadSaveDestination;

        private async Task SaveCamWithStorage(CommonEnums.FileExtension? chosenFormat = null, bool currentSheetOnly = false)
        {
            if (TopLevel.GetTopLevel(this)?.StorageProvider is not { CanPickFolder: true } storage || !workspace.IsEnabled ||
                IsCamBusy || cadBeforeCorrection != null || CamSheetsCount == 0)
            {
                return;
            }

            string title = FindText("LPB_Save");
            if (IsRemnantToolPathMissing() && await ShowWorkspaceMessage(RemnantWithoutToolPathQuestion(), title,
                    CommonEnums.MessageBoxButtons.YesNo, MessageBoxIconKind.Question).ConfigureAwait(true) != CommonEnums.MessageBoxResult.Yes)
            {
                return;
            }

            CommonEnums.FileExtension? format = chosenFormat ?? await PickSaveFormat(title,
                SaveCamFileCommand.GetSaveFormats(camCanvas.ToolPath.Count > 1, SaveCamFileCommand.IsBlankSheet(camCanvas))).ConfigureAwait(true);
            if (format is not { } chosen)
            {
                return;
            }

            string name = Path.GetFileNameWithoutExtension(camCanvas.FileName);
            if (chosen == CommonEnums.FileExtension.CCA)
            {
                await SaveNestingWithStorage(storage, title, name).ConfigureAwait(true);
                return;
            }

            workspace.IsEnabled = false;
            DirectoryInfo output = Directory.CreateTempSubdirectory();
            Configuration configuration = Configuration.GetConfiguration();
            string exportDirectory = configuration.ExportDirectoryPath;
            Action<string, string, MessageBoxIconKind>? present = DialogHelper.PresentInline;
            List<(string Text, string Title, MessageBoxIconKind Icon)> messages = [];
            try
            {
                IReadOnlyList<IStorageFolder> folders = await storage.OpenFolderPickerAsync(
                    new FolderPickerOpenOptions { Title = title }).ConfigureAwait(true);
                if (folders.Count == 0)
                {
                    return;
                }

                using IStorageFolder folder = folders[0];
                // The export cannot wait for an answer here, so the stock question is asked before it.
                if (chosen == CommonEnums.FileExtension.ESSIPDF)
                {
                    await ConfirmStockBeforeExport().ConfigureAwait(true);
                }

                // The export writes to a temporary folder first; its messages wait until the files reach the chosen one.
                DialogHelper.PresentInline = (text, caption, icon) => messages.Add((text, caption, icon));
                SaveCam(new SaveCamFileCommand(CurrentAppMode)
                {
                    Destination = (Path.Combine(output.FullName, name + FileManager.GetFileExtension(chosen)), chosen),
                    ExportCurrentSheetOnly = currentSheetOnly
                });
                DialogHelper.PresentInline = present;
                if (!await CopyToFolder(output, folder).ConfigureAwait(true))
                {
                    return;
                }

                foreach ((string text, string caption, MessageBoxIconKind icon) in messages)
                {
                    _ = await ShowWorkspaceMessage(text, caption, CommonEnums.MessageBoxButtons.Ok, icon).ConfigureAwait(true);
                }
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
            {
                ExceptionHelper.LogError(exception);
                _ = await ShowWorkspaceMessage(exception.Message, CommonFunction.GetUIMessage("EXPORT_ERROR"),
                    CommonEnums.MessageBoxButtons.Ok, MessageBoxIconKind.Error).ConfigureAwait(true);
            }
            finally
            {
                DialogHelper.PresentInline = present;
                configuration.ExportDirectoryPath = exportDirectory;
                Configuration.Save(configuration);
                output.Delete(recursive: true);
                workspace.IsEnabled = true;
            }
        }

        /// <summary>
        /// Keeps the nesting in the sheet stock and writes the same sheets where the user chooses, because the stock folder
        /// is private to the application on a phone.
        /// </summary>
        private async Task SaveNestingWithStorage(IStorageProvider storage, string title, string name)
        {
            workspace.IsEnabled = false;
            DirectoryInfo copies = Directory.CreateTempSubdirectory("steelsfab-nest-");
            IStorageFile? document = null;
            IStorageFolder? folder = null;
            bool inStock = false;
            try
            {
                // Each sheet is a file of its own, so several sheets need a folder.
                if (CamSheetsCount > 1 || !storage.CanSave)
                {
                    IReadOnlyList<IStorageFolder> folders = await storage.OpenFolderPickerAsync(
                        new FolderPickerOpenOptions { Title = title }).ConfigureAwait(true);
                    folder = folders.Count == 0 ? null : folders[0];
                }
                else
                {
                    document = await storage.SaveFilePickerAsync(new FilePickerSaveOptions
                    {
                        Title = title,
                        // Android adds the default extension to the suggested name itself.
                        SuggestedFileName = name,
                        DefaultExtension = "nest",
                        FileTypeChoices = [new FilePickerFileType("NEST")
                        {
                            Patterns = ["*.nest"],
                            MimeTypes = ["application/octet-stream"]
                        }]
                    }).ConfigureAwait(true);
                }

                if ((document == null && folder == null) || !this.IsAttachedToVisualTree())
                {
                    return;
                }

                SaveCam(new SaveCamFileCommand(CurrentAppMode)
                {
                    Destination = (name + FileManager.GetFileExtension(CommonEnums.FileExtension.CCA), CommonEnums.FileExtension.CCA),
                    SaveNesting = nesting => inStock = SaveCamNesting(nesting, showSuccess: false, copies)
                });
                if (!inStock)
                {
                    return;
                }

                string saved = CommonFunction.GetUIMessage("SHEET_NESTING_SAVED");
                if (document != null)
                {
                    await CopyToFile(copies.EnumerateFiles().Single(), document).ConfigureAwait(true);
                    saved += Environment.NewLine + string.Format(CultureInfo.CurrentCulture, LocalizedText.Get("Diagnostics.SavedFile")!, document.Name);
                }
                else if (await CopyToFolder(copies, folder!).ConfigureAwait(true))
                {
                    saved += Environment.NewLine + string.Format(CultureInfo.CurrentCulture, LocalizedText.Get("Diagnostics.SavedFile")!, folder!.Name);
                }

                _ = await ShowWorkspaceMessage(saved, title, CommonEnums.MessageBoxButtons.Ok, MessageBoxIconKind.Information).ConfigureAwait(true);
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
            {
                ExceptionHelper.LogError(exception);
                string message = inStock
                    ? CommonFunction.GetUIMessage("SHEET_NESTING_SAVED") + Environment.NewLine + exception.Message : exception.Message;
                _ = await ShowWorkspaceMessage(message, CommonFunction.GetUIMessage("EXPORT_ERROR"),
                    CommonEnums.MessageBoxButtons.Ok, MessageBoxIconKind.Error).ConfigureAwait(true);
            }
            finally
            {
                document?.Dispose();
                folder?.Dispose();
                copies.Delete(recursive: true);
                workspace.IsEnabled = true;
            }
        }

        private async Task ConfirmStockBeforeExport()
        {
            List<SheetInfo> sheets = StockHelper.GetSheetsPendingStockUpdate(camCanvas, currentSheetOnly: false);
            string title = CommonFunction.GetUIMessage("UPDATE_SHEET_STOCK");
            if (sheets.Count > 0 && await ShowWorkspaceMessage(CommonFunction.GetUIMessage("DO_YOU_WANT_TO_UPDATE_SHEET_STOCK_QUANTITY_IN_DATABASE"), title,
                    CommonEnums.MessageBoxButtons.YesNo, MessageBoxIconKind.Question).ConfigureAwait(true) == CommonEnums.MessageBoxResult.Yes)
            {
                StockHelper.DeductSheetStock(camCanvas, sheets);
            }
        }

        private void SaveCam(SaveCamFileCommand command)
        {
            camCanvas.SetCommand(command);
            command.Execute();
            if (command.WorkspaceSaved)
            {
                camWorkspaceChanged = false;
                camCanvas.DataModel.UndoRedoBuffer.Dirty = false;
                camCanvas.IsDirty = false;
            }
            UpdateDocumentTitle();
        }

        private async Task<CommonEnums.FileExtension?> PickSaveFormat(string title, List<CommonEnums.FileExtension> formats)
        {
            StackPanel choices = new() { Margin = new Thickness(14, 4, 14, 14), Spacing = 8 };
            CommonEnums.FileExtension? picked = null;
            Action? finish = null;
            foreach ((CommonEnums.FileExtension format, string label) in FileManager.GetFilters([.. formats])!)
            {
                Button choice = new()
                {
                    Content = label,
                    MinHeight = 44,
                    HorizontalAlignment = HorizontalAlignment.Stretch,
                    VerticalContentAlignment = VerticalAlignment.Center
                };
                choice.Click += (_, _) =>
                {
                    picked = format;
                    finish?.Invoke();
                };
                choices.Children.Add(choice);
            }

            await ShowWorkspaceDialog(new ScrollViewer { Content = choices }, title, handler => finish = handler,
                focus: null!, width: 420, compact: true).ConfigureAwait(true);
            return picked;
        }

        private async Task<bool> CopyToFolder(DirectoryInfo source, IStorageFolder folder)
        {
            List<FileInfo> files = [.. source.EnumerateFiles("*", SearchOption.AllDirectories)];
            foreach (FileInfo file in files)
            {
                using IStorageFile? existing = await folder.GetFileAsync(file.Name).ConfigureAwait(true);
                if (existing == null)
                {
                    continue;
                }

                string question = $"{file.Name} {LocalizedText.Get("Wpf.savefiledialogwithpreview.FileAlreadyExists")}{Environment.NewLine}" +
                    LocalizedText.Get("Wpf.savefiledialogwithpreview.DoYouWantToReplaceIt");
                if (await ShowWorkspaceMessage(question, FindText("LPB_Save"), CommonEnums.MessageBoxButtons.YesNo,
                        MessageBoxIconKind.Question).ConfigureAwait(true) != CommonEnums.MessageBoxResult.Yes)
                {
                    return false;
                }

                break;
            }

            foreach (FileInfo file in files)
            {
                using IStorageFile target = await folder.CreateFileAsync(file.Name).ConfigureAwait(true)
                    ?? throw new IOException(CommonFunction.GetUIMessage("OPERATION_FAILED"));
                await CopyToFile(file, target).ConfigureAwait(true);
            }

            return true;
        }

        private static async Task CopyToFile(FileInfo source, IStorageFile target)
        {
            using Stream input = source.OpenRead();
            using Stream output = await target.OpenWriteAsync().ConfigureAwait(true);
            if (output.CanSeek)
            {
                output.SetLength(0);
            }

            await input.CopyToAsync(output).ConfigureAwait(true);
        }

        /// <summary>Lists the written files and offers to simulate the machine program among them.</summary>
        private void ShowExportedFiles(IReadOnlyList<string> paths, int skipped)
        {
            lastGCodeOutputs = [.. paths.Where(GCodeProgram.IsProgramExtension)];
            List<string> lines = [.. paths.Select(Path.GetFileName).OfType<string>(), Path.GetDirectoryName(paths[0]) ?? string.Empty];
            if (skipped > 0)
            {
                lines.Add(string.Format(CultureInfo.CurrentCulture, LocalizedText.GetRequired("Cam.SheetsSkipped"), skipped));
            }

            bool canSimulate = lastGCodeOutputs.Count == 1;
            if (DialogHelper.ShowMessage(OwnerWindow, string.Join(Environment.NewLine, lines), LocalizedText.GetRequired("Cam.Exported"),
                    canSimulate ? CommonEnums.MessageBoxButtons.YesNo : CommonEnums.MessageBoxButtons.Ok, MessageBoxIconKind.Information,
                    noIsCancel: true, choices: canSimulate
                        ? (LocalizedText.GetRequired("Cam.Simulate"), LocalizedText.GetRequired("Common.Ok")) : null)
                == CommonEnums.MessageBoxResult.Yes)
            {
                LaunchSimulator(lastGCodeOutputs[0]);
            }
        }

        private async Task ReadCadProgram(string path)
        {
            try
            {
                List<IDrawObject> geometry = new GCodeImport().Open(path);
                if (geometry.Count == 0)
                {
                    throw new InvalidDataException(LocalizedText.Get("Program.UnknownFormat"));
                }

                if (!await ConfirmCadReplacement().ConfigureAwait(true))
                {
                    return;
                }

                SelectRibbonTab(CommonEnums.EApplicationMode.CAD);
                CancelActiveCommand();
                cadCanvas.DataModel.DeleteAllObject();
                cadCanvas.DataModel.UndoRedoBuffer.Clear();
                cadCanvas.SetShapes(geometry, moveToOrigin: false);
                cadCanvas.FileName = path;
                cadCanvas.IsDirty = false;
                cadCanvas.DataModel.UndoRedoBuffer.Dirty = false;
                cadCanvasDx.FitToWindow(geometry);
                UpdateDocumentTitle();
                FitCanvasToWindow();
            }
            catch (Exception error) when (error is IOException or InvalidDataException or UnauthorizedAccessException)
            {
                await ShowCamJobMessage(error.Message, LocalizedText.Get("Simulation.CannotOpenJob")!, MessageBoxIconKind.Error).ConfigureAwait(true);
            }
        }

        private DataModel? cadBeforeCorrection;
        private string? cadFileBeforeCorrection;
        private bool cadDirtyBeforeCorrection;
        private bool applyingCorrection;

        private async void EditPartDrawing(AddPart parts)
        {
            if (cadBeforeCorrection != null)
            {
                return;
            }

            try
            {
                List<IDrawObject> geometry = parts.CorrectionGeometry ?? StaticCanvas.OpenFile(parts.PathOfFileToEdit);
                if (geometry is not { Count: > 0 })
                {
                    throw new InvalidDataException(LocalizedText.Get("Workspace.InvalidTransfer"));
                }

                SelectRibbonTab(CommonEnums.EApplicationMode.CAD);
                CancelActiveCommand();
                cadFileBeforeCorrection = cadCanvas.FileName;
                cadDirtyBeforeCorrection = cadCanvas.IsDirty;
                cadBeforeCorrection = cadCanvas.ExchangeDrawingModel(new DataModel());
                otherAddPart = parts;
                cadCanvas.FileName = parts.DxfToEditInCad;
                cadCanvas.IsDirty = false;
                cadCanvas.SetShapes(geometry, moveToOrigin: false);
                cadCanvasDx.FitToWindow(geometry);
                SetCorrectionActions(true);
                FitCanvasToWindow();
                UpdateDocumentTitle();
                cadCanvas.DoInvalidate();
                FocusDrawingInput();
            }
            catch (Exception error) when (error is IOException or InvalidDataException or UnauthorizedAccessException)
            {
                await ShowCamJobMessage(error.Message, FindText("AddPart"), MessageBoxIconKind.Error).ConfigureAwait(true);
            }
        }

        private async Task FinishCadCorrection(bool apply)
        {
            if (applyingCorrection || cadBeforeCorrection == null || otherAddPart is not { } parts)
            {
                return;
            }

            applyingCorrection = true;
            try
            {
                if (apply && !parts.PrepareCorrection(Path.GetFileNameWithoutExtension(cadCanvas.FileName),
                    CopyGeometry(cadCanvas.DataModel.ActiveDrawingObjects)))
                {
                    await ShowCamJobMessage(LocalizedText.Get("Workspace.InvalidTransfer")!, FindText("AddPart"), MessageBoxIconKind.Warning).ConfigureAwait(true);
                    return;
                }

                CancelActiveCommand();
                _ = cadCanvas.ExchangeDrawingModel(cadBeforeCorrection);
                cadBeforeCorrection = null!;
                cadCanvas.FileName = cadFileBeforeCorrection!;
                cadCanvas.IsDirty = cadDirtyBeforeCorrection;
                SetCorrectionActions(false);
                otherAddPart = null!;
                parts.ContinueAfterCorrection();
                SelectRibbonTab(CommonEnums.EApplicationMode.CAM);
                if (parts.JobSettings != null)
                {
                    await ShowAddPart(parts).ConfigureAwait(true);
                    _ = await CompleteNewCamJob(parts).ConfigureAwait(true);
                }
                else
                {
                    _ = await PresentExistingCamParts(parts).ConfigureAwait(true);
                }
            }
            catch (Exception error) when (error is IOException or InvalidDataException or UnauthorizedAccessException)
            {
                await ShowCamJobMessage(error.Message, FindText("AddPart"), MessageBoxIconKind.Error).ConfigureAwait(true);
            }
            finally
            {
                applyingCorrection = false;
                FocusDrawingInput();
            }
        }

        private void SetCorrectionActions(bool active)
        {
            sideTools.ApplyCadCorrection.IsVisible = sideTools.CancelCadCorrection.IsVisible = active;
            sideTools.SendDrawingToCam.IsVisible = !active;
            drawingSurface.CadDrawer.ShowCorrection(active);
        }

        private bool transferringParts;

        private MenuItem CreateProductionRoleMenu()
        {
            List<IDrawObject> selected = [.. cadCanvas.DataModel.SelectedObjects];
            MenuItem menu = new() { Header = LocalizedText.Get("Workspace.ProductionRole") };
            _ = menu.Items.Add(CreateScope("Workspace.ProductionRoleSelection", byLayer: false));
            if (selected.Any(shape => !string.IsNullOrEmpty(shape.DxfLayerName)))
            {
                _ = menu.Items.Add(CreateScope("Workspace.ProductionRoleLayers", byLayer: true));
            }

            return menu;

            MenuItem CreateScope(string title, bool byLayer)
            {
                MenuItem scope = new() { Header = LocalizedText.Get(title) };
                foreach ((ProductionRole role, string key) in new[]
                {
                    (ProductionRole.Cut, "Workspace.ProductionRoleCut"),
                    (ProductionRole.Marking, "Workspace.ProductionRoleMark"),
                    (ProductionRole.Auxiliary, "Workspace.ProductionRoleAuxiliary"),
                    (ProductionRole.Excluded, "Workspace.ProductionRoleExclude")
                })
                {
                    List<IDrawObject> targets = CadProductionRoles.Targets(cadCanvas.DataModel, selected, role, byLayer);
                    MenuItem choice = new()
                    {
                        Header = LocalizedText.Get(key),
                        IsEnabled = targets.Count > 0,
                        ToggleType = MenuItemToggleType.Radio,
                        GroupName = title,
                        IsChecked = targets.Count > 0 && targets.All(shape => shape.EffectiveProductionRole == role)
                    };
                    choice.Click += (_, _) => Dispatcher.UIThread.Post(() =>
                    {
                        if (CadProductionRoles.Assign(cadCanvas.DataModel, selected, role, byLayer))
                        {
                            cadCanvas.DoInvalidate();
                        }
                    });
                    _ = scope.Items.Add(choice);
                }
                return scope;
            }
        }

        private async void SendDrawingToCam_Click(object? sender, RoutedEventArgs e)
        {
            if (IsPipeWorkspaceSelected || CurrentAppMode != CommonEnums.EApplicationMode.CAD || transferringParts ||
                cadBeforeCorrection != null)
            {
                return;
            }

            CancelActiveCommand();

            List<IDrawObject> source = [.. cadCanvas.DataModel.SelectedCount > 0
                ? cadCanvas.DataModel.SelectedObjects : cadCanvas.DataModel.ActiveDrawingObjects];
            List<IDrawObject> geometry = [.. source.Where(shape => shape is not GuideTool && shape.ObjectType is not
                (CommonEnums.EShape.Dimension or CommonEnums.EShape.Image or CommonEnums.EShape.ErrorTool))];
            if (AddPart.DescribeSuggestedProductionRoles(geometry) is { } message)
            {
                string title = LocalizedText.Get("Workspace.ProductionRole")!;
                CommonEnums.MessageBoxResult answer = OwnerWindow is { } owner
                    ? DialogHelper.ShowMessage(owner, message, title, CommonEnums.MessageBoxButtons.YesNo, MessageBoxIconKind.Question)
                    : await ShowWorkspaceMessage(message, title, CommonEnums.MessageBoxButtons.YesNo, MessageBoxIconKind.Question).ConfigureAwait(true);
                if (answer != CommonEnums.MessageBoxResult.Yes)
                {
                    return;
                }
            }

            string name = Path.GetFileNameWithoutExtension(cadCanvas.FileName);
            if (string.IsNullOrWhiteSpace(name))
            {
                name = FindText("Part");
            }

            await PrepareWorkspaceParts(parts => parts.PrepareTransferredGeometry(name,
                CopyGeometry(geometry), source.Count - geometry.Count)).ConfigureAwait(true);
        }

        private Task TransferPipeDevelopment(string name, List<IDrawObject> geometry, bool toCam)
        {
            if (!IsPipeWorkspaceSelected || transferringParts)
            {
                return Task.CompletedTask;
            }

            if (toCam)
            {
                return PrepareWorkspaceParts(parts => parts.PrepareTransferredGeometry(name, geometry));
            }

            InsertCadGeometry(geometry);
            return Task.CompletedTask;
        }

        private async Task PrepareWorkspaceParts(Func<AddPart, bool> prepare)
        {
            await AddWorkspaceParts(async parts =>
            {
                string message;
                try
                {
                    if (prepare(parts))
                    {
                        return true;
                    }

                    message = LocalizedText.Get("Workspace.InvalidTransfer")!;
                }
                catch (InvalidDataException error)
                {
                    message = error.Message;
                }
                await ShowCamJobMessage(message!, FindText("AddPart"), MessageBoxIconKind.Warning).ConfigureAwait(true);
                return false;
            }).ConfigureAwait(true);
        }

        private async Task AddWorkspaceParts(Func<AddPart, Task<bool>> prepare)
        {
            if (transferringParts || IsCamBusy || otherAddPart != null)
            {
                return;
            }

            int sourceTab = ribbonMain!.SelectedTabIndex;
            bool accepted = false;
            transferringParts = true;
            try
            {
                if (SelectedPanel == null || pnlMultiSheet!.Children.Count == 0)
                {
                    accepted = await StartNewCamJob(prepare).ConfigureAwait(true);
                    return;
                }

                AddPart parts = new(camCanvas, [.. camCanvas.PartsCollection]) { IsAddPart = true };
                if (!await prepare(parts).ConfigureAwait(true))
                {
                    parts.Dispose();
                    return;
                }
                SelectRibbonTab(CommonEnums.EApplicationMode.CAM);
                camWorkspacePanel!.ShowParts();
                accepted = await PresentExistingCamParts(parts).ConfigureAwait(true);
            }
            catch (Exception error) when (ErrorPolicy.IsRecoverable(error))
            {
                ExceptionHelper.LogError(error);
                await ShowCamJobMessage(LocalizedText.Get("Workspace.InvalidTransfer")!, FindText("AddPart"), MessageBoxIconKind.Error).ConfigureAwait(true);
            }
            finally
            {
                transferringParts = false;
                if (!accepted && cadBeforeCorrection == null)
                {
                    ribbonMain.SelectedTabIndex = sourceTab;
                }

                if (!IsPipeWorkspaceSelected)
                {
                    FocusDrawingInput();
                }
            }
        }

        private SinglePartInfo? SelectedCamPart()
        {
            CAMShapeTool[] placed = [.. camCanvas.DataModel.SelectedObjects.OfType<CAMShapeTool>().Take(2)];
            return placed.Length == 1 && placed[0].Data is string source
                ? PartPanelHelper.GetPartInfoFromData(source, camCanvas) as SinglePartInfo
                : placed.Length == 0 ? camPartStrip!.SelectedPart as SinglePartInfo : null;
        }

        private void CopyCamPartToCad(SinglePartInfo part)
        {
            if (IsPipeWorkspaceSelected || CurrentAppMode != CommonEnums.EApplicationMode.CAM ||
                IsCamBusy || part.RealPart is not CAMShapeTool original)
            {
                return;
            }

            InsertCadGeometry(CopyGeometry(((CAMShapeTool)original.Clone()).GetDrawingObjects()));
        }

        private void InsertCadGeometry(List<IDrawObject> geometry)
        {
            if (geometry.Count == 0)
            {
                return;
            }

            SelectRibbonTab(CommonEnums.EApplicationMode.CAD);
            CancelActiveCommand();
            cadCanvas.DataModel.DeselectedAllShapes();
            cadCanvas.DataModel.AddObjects(cadCanvas.DataModel.ActiveLayer, geometry);
            geometry.ForEach(cadCanvas.DataModel.AddObjectToSelectedList);
            cadCanvas.IsDirty = true;
            FitCanvasToWindow();
            cadCanvas.DoInvalidate();
            UpdateDocumentTitle();
            FocusDrawingInput();
        }

        private async Task<bool> ConfirmCadReplacement(bool saveCurrentDxf = false)
        {
            if (!cadCanvas.IsDirty && !cadCanvas.DataModel.UndoRedoBuffer.Dirty)
            {
                return true;
            }

            string message = CommonFunction.GetUIMessage("DO_YOU_WANT_TO_SAVE_FILE");
            string title = CommonFunction.GetUIMessage("SAVE_FILE");
            CommonEnums.MessageBoxResult answer = OwnerWindow is { } owner
                ? await DialogHelper.ShowOwnedMessageAsync(owner, message, title, CommonEnums.MessageBoxButtons.YesNoCancel, MessageBoxIconKind.Question).ConfigureAwait(true)
                : await ShowWorkspaceMessage(message, title, CommonEnums.MessageBoxButtons.YesNoCancel, MessageBoxIconKind.Question).ConfigureAwait(true);
            return answer != CommonEnums.MessageBoxResult.Yes
                ? answer == CommonEnums.MessageBoxResult.No
                : OwnerWindow != null ? SaveCadOnClose(saveCurrentDxf) : await SaveCadWithStorage(title).ConfigureAwait(true) != null;
        }

        private async Task PickCadDrawing()
        {
            TopLevel? topLevel = TopLevel.GetTopLevel(this);
            if (topLevel?.StorageProvider is not { CanOpen: true } storage || !workspace.IsEnabled)
            {
                return;
            }

            string title = FindText("LPB_Open");
            CommonEnums.FileExtension[] extensions = OpenFileCommand.CadFileTypes();
            IInputElement? previousFocus = topLevel.FocusManager?.GetFocusedElement();
            OpenFileCommand? command = null;
            try
            {
                IReadOnlyList<IStorageFile> documents;
                workspace.IsEnabled = false;
                try
                {
                    documents = await storage.OpenFilePickerAsync(new FilePickerOpenOptions
                    {
                        Title = title,
                        FileTypeFilter = [.. FileManager.GetFilters(extensions)!.Select(option =>
                            new FilePickerFileType(option.Value) { Patterns = [.. FileManager.GetSearchPattern(option.Key).Split('|')] })]
                    }).ConfigureAwait(true);
                }
                finally
                {
                    workspace.IsEnabled = true;
                    _ = (previousFocus?.Focus());
                }

                if (documents.Count == 0)
                {
                    return;
                }

                using IStorageFile file = documents[0];
                if (!this.IsAttachedToVisualTree())
                {
                    return;
                }

                string name = Path.GetFileName(file.Name);
                FileManager.RejectObsoleteDrawing(name);
                if (!FileManager.HasSupportedExtension(name, extensions))
                {
                    throw new InvalidDataException(CommonFunction.GetUIMessage("INVALID_OPERATION"));
                }

                string path = await PreviewImportedFile(this, file, name, extensions, "ImportedDrawings").ConfigureAwait(true);
                if (path == null || IsPipeWorkspaceSelected || CurrentAppMode != CommonEnums.EApplicationMode.CAD)
                {
                    return;
                }

                command = new OpenFileCommand();
                RunCommand(command);
                cadCanvas.SetCurrentCommandPostfixResourceKey(sideTools.qabtnOpen.HeaderResourceKey);
                if (!await command.PrepareCadImportAsync(path).ConfigureAwait(true))
                {
                    if (cadCanvas.CurrentCommand == command)
                    {
                        cadCanvas.SetCommand(new NoneCommand());
                    }

                    return;
                }
                UpdateDocumentTitle();
                FocusDrawingInput();
            }
            catch (Exception error) when (error is IOException or InvalidDataException or UnauthorizedAccessException)
            {
                if (command != null && cadCanvas.CurrentCommand == command)
                {
                    cadCanvas.SetCommand(new NoneCommand());
                }

                if (this.IsAttachedToVisualTree())
                {
                    _ = await ShowWorkspaceMessage(error.Message, title, CommonEnums.MessageBoxButtons.Ok, MessageBoxIconKind.Warning).ConfigureAwait(true);
                }
            }
        }

        private async Task SaveCadFromToolbar(bool saveAs)
        {
            if (!workspace.IsEnabled || (saveAs && cadCanvas.DataModel.DrawingObjects.Count == 0))
            {
                return;
            }

            List<IDrawObject>? selection = null;
            if (saveAs && cadCanvas.DataModel.SelectedCount > 0)
            {
                selection = [.. cadCanvas.DataModel.SelectedObjects.Where(shape => shape.ObjectType != CommonEnums.EShape.Image)];
                if (selection.Count == 0)
                {
                    return;
                }

                cadCanvas.AddAssociatedDrawingDimensions(selection);
            }

            string title = FindText(saveAs ? "LPB_SaveAs" : "LPB_Save");
            if (await SaveCadWithStorage(title, saveAs, selection!).ConfigureAwait(true) is { } savedName)
            {
                _ = await ShowWorkspaceMessage(string.Format(CultureInfo.CurrentCulture, LocalizedText.Get("Diagnostics.SavedFile")!, savedName), title,
                    CommonEnums.MessageBoxButtons.Ok, MessageBoxIconKind.Information).ConfigureAwait(true);
            }
        }

        private async Task<string> SaveCadWithStorage(string title, bool saveAs = false, List<IDrawObject>? selection = null)
        {
            TopLevel? topLevel = TopLevel.GetTopLevel(this);
            if (topLevel == null || cadCanvas.DataModel is not DataModel drawing || !workspace.IsEnabled)
            {
                return null!;
            }

            string currentPath = cadCanvas.FileName;
            string? extension = Path.GetExtension(currentPath)?.ToUpperInvariant();
            IStorageFile? currentDocument = extension == ".DXF" && cadSaveDestination.Name == currentPath ? cadSaveDestination.File : null;
            IStorageFile? document = saveAs ? null : currentDocument;
            string? localPath = !saveAs && document == null && extension == ".DXF" && Path.IsPathFullyQualified(currentPath)
                ? currentPath : null;
            IStorageProvider storage = topLevel.StorageProvider;
            bool needsPicker = document == null && localPath == null;
            if (needsPicker && storage?.CanSave != true)
            {
                return null!;
            }

            IInputElement? previousFocus = topLevel.FocusManager?.GetFocusedElement();
            IStorageFile? pickedDocument = null;
            string? pickedName = null;
            bool writesCurrentDocument = false;
            workspace.IsEnabled = false;
            try
            {
                if (needsPicker)
                {
                    FilePickerFileType dxf = new("DXF") { Patterns = ["*.dxf"] };
                    pickedDocument = await storage.SaveFilePickerAsync(new FilePickerSaveOptions
                    {
                        Title = title,
                        SuggestedFileName = Path.GetFileNameWithoutExtension(currentPath),
                        DefaultExtension = "dxf",
                        FileTypeChoices = [dxf]
                    }).ConfigureAwait(true);
                    if (pickedDocument == null || !this.IsAttachedToVisualTree())
                    {
                        return null!;
                    }

                    pickedName = pickedDocument.Name;
                    extension = Path.GetExtension(pickedName)?.ToUpperInvariant()!;
                    if (extension != ".DXF")
                    {
                        throw new IOException(CommonFunction.GetUIMessage("FILE_FORMAT"));
                    }

                    document = pickedDocument;
                }
                writesCurrentDocument = currentDocument != null && currentDocument.Path == document?.Path;
                await WriteCadDrawing(drawing, selection!, document!, localPath!, extension!).ConfigureAwait(true);
                if (!this.IsAttachedToVisualTree() || cadCanvas.DataModel != drawing)
                {
                    return null!;
                }

                if (selection == null)
                {
                    if (pickedDocument != null)
                    {
                        ReleaseCadSaveDestination();
                        cadSaveDestination = (pickedDocument, pickedName);
                        pickedDocument = null!;
                        cadCanvas.FileName = pickedName!;
                    }
                    cadCanvas.IsDirty = false;
                    drawing.UndoRedoBuffer.Dirty = false;
                    UpdateDocumentTitle();
                }
                else if (writesCurrentDocument)
                {
                    drawing.UndoRedoBuffer.Dirty = true;
                }

                return pickedName ?? Path.GetFileName(currentPath);
            }
            catch (Exception error) when (error is IOException or UnauthorizedAccessException)
            {
                if (writesCurrentDocument)
                {
                    drawing.UndoRedoBuffer.Dirty = true;
                }

                ExceptionHelper.LogError(error);
            }
            finally
            {
                pickedDocument?.Dispose();
                workspace.IsEnabled = true;
                _ = (previousFocus?.Focus());
            }
            if (this.IsAttachedToVisualTree())
            {
                _ = await ShowWorkspaceMessage(LocalizedText.Get("Workspace.DrawingSaveFailed")!, title,
                    CommonEnums.MessageBoxButtons.Ok, MessageBoxIconKind.Error).ConfigureAwait(true);
            }

            return null!;
        }

        private static async Task WriteCadDrawing(DataModel drawing, List<IDrawObject> selection, IStorageFile document,
            string localPath, string extension)
        {
            DirectoryInfo folder = localPath == null ? Directory.CreateTempSubdirectory("steelsfab-cad-")
                : Directory.CreateDirectory(Path.Combine(Path.GetDirectoryName(localPath)!, Path.GetRandomFileName()));
            try
            {
                string stagedPath = Path.Combine(folder.FullName, "drawing" + extension.ToUpperInvariant());
                drawing.SaveCopy(stagedPath, selection);
                if (localPath != null)
                {
                    File.Move(stagedPath, localPath, overwrite: true);
                    return;
                }
                FileStream input = File.OpenRead(stagedPath);
                await using ConfiguredAsyncDisposable inputScope = input.ConfigureAwait(true);
                Stream output = await document.OpenWriteAsync().ConfigureAwait(true);
                await using ConfiguredAsyncDisposable outputScope = output.ConfigureAwait(true);
                if (output.CanSeek)
                {
                    output.SetLength(0);
                }

                await input.CopyToAsync(output).ConfigureAwait(true);
            }
            finally
            {
                folder.Delete(recursive: true);
            }
        }

        private void ReleaseCadSaveDestination()
        {
            cadSaveDestination.File?.Dispose();
            cadSaveDestination = default;
        }

        private static List<IDrawObject> CopyGeometry(IEnumerable<IDrawObject> source)
        {
            Dictionary<string, string> families = [];
            Dictionary<string, string> markingGroups = [];
            List<IDrawObject> copies = [];
            foreach (IDrawObject original in source)
            {
                IDrawObject copy = original.Clone();
                copy.ShapeParam.Layer = null;
                if (copy.Id == original.Id)
                {
                    copy.Id = IDrawObject.GenerateNewID(copy.ObjectType.ToString());
                }

                copy.FamilyId = Remap(families, original.FamilyId, "Family");
                copy.MarkingGroupId = Remap(markingGroups, original.MarkingGroupId, "Mark");
                copy.IsSelected = false;
                copies.Add(copy);
            }
            return copies;

            static string Remap(Dictionary<string, string> ids, string id, string prefix)
            {
                if (string.IsNullOrEmpty(id))
                {
                    return id;
                }

                if (!ids.TryGetValue(id, out string? replacement))
                {
                    ids.Add(id, replacement = IDrawObject.GenerateNewID(prefix));
                }

                return replacement;
            }
        }
    }
}
