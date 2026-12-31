using System.Globalization;
using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.CAM.DrawingDialogs;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.DrawingDialogs;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Platform.Storage;
using Avalonia.VisualTree;
using SteelsFab.CadCam.CAM.Commands;
using SteelsFab.Localization;
using SteelsFab.Data;
using Buttons = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxButtons;
using IconKind = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;
using Avalonia.Input;
using SteelsFab.CadCam.CAM.Sheets;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.Desktop.Windows
{
    internal sealed partial class MainWorkspace
    {
        private async Task PresentEditPartQuantity(EditPartQuantityForm form)
        {
            form.UseTouchLayout();
            await ShowWorkspaceDialog(form, LocalizedText.Get("Wpf.frmeditpartquantitydialog.Title"),
                handler => form.Finished += handler, form.FocusQuantity, width: 430, compact: true).ConfigureAwait(true);
        }

        private async Task<bool> StartNewCamJob(Func<AddPart, Task<bool>>? prepare = null)
        {
            if (IsCamBusy || !await ConfirmNewCamJob().ConfigureAwait(true))
            {
                return false;
            }

            UcOptionDialog options = FrmOptionDialog.CreateOptions([
                CommonEnums.OptionDialogTabs.SheetSize, CommonEnums.OptionDialogTabs.SheetMargins,
                CommonEnums.OptionDialogTabs.CuttingPathStrategy]);
            options.CamCanvas = camCanvas;
            options.IsContinuous = false;
            options.IsJobPreparation = true;
            await OpenOptions(options, "NewJob").ConfigureAwait(true);
            if (options.PreparedJob is not { } draft)
            {
                return false;
            }

            AddPart parts = new(camCanvas, [.. camCanvas.PartsCollection])
            {
                JobSettings = draft,
                JobStock = options.PreparedStock
            };
            if (prepare != null && !await prepare(parts).ConfigureAwait(true))
            {
                parts.Dispose();
                return false;
            }
            if (prepare != null)
            {
                SelectRibbonTab(CommonEnums.EApplicationMode.CAM);
            }

            await ShowAddPart(parts).ConfigureAwait(true);
            return await CompleteNewCamJob(parts).ConfigureAwait(true);
        }

        private async Task<bool> CompleteNewCamJob(AddPart parts)
        {
            if (parts.IsEditShape)
            {
                EditPartDrawing(parts);
                return true;
            }
            if (parts.NestingType == CommonEnums.NestingAlgorithm.OpenNestFile)
            {
                if (OwnerWindow != null)
                {
                    OpenDrawingFile([CommonEnums.FileExtension.CCA, CommonEnums.FileExtension.ESSI]);
                }
                else
                {
                    await OpenCamNestingDocument().ConfigureAwait(true);
                }

                return true;
            }
            if (parts.LstCAMShapes is not { Count: > 0 })
            {
                return false;
            }

            try
            {
                Configuration.CommitJobSettings(CommonEnums.EApplicationMode.CAM, parts.JobSettings!);
            }
            catch (Exception error) when (Configuration.IsSettingsStorageException(error) || error is ArgumentException)
            {
                ExceptionHelper.LogError(error);
                parts.DeleteUncommittedTransferFiles();
                parts.Dispose();
                await ShowCamJobMessage(LocalizedText.Get("Settings.SaveFailed")!, CommonFunction.GetUIMessage("ERROR"), IconKind.Error).ConfigureAwait(true);
                return false;
            }

            otherAddPart = null!;
            BevelOffset.ClearMaterialThicknessDetails();
            CommonCutLeadPatternSelectionHelper.ClearCommonCutPattern();
            camCanvas.IsAddPart = false;
            camCanvas.ResetJobDrawing();
            camCanvas.ObjConfiguration = Configuration.GetConfigurationByApplicationMode(CommonEnums.EApplicationMode.CAM);
            StockManager.SelectedSheetInfo = parts.JobStock;
            ApplyConfigurationToCanvas();
            FileManager.DeleteFiles(ApplicationPaths.MultiSheetDirectory);
            FileManager.CheckDirectoryExistsOrCreate(ApplicationPaths.GroupPartsDirectory);
            FileManager.DeleteFiles(ApplicationPaths.GroupPartsDirectory);
            pnlMultiSheet!.Children.Clear();
            camCanvas.DataModel.Clear();
            camCanvas.ClearAll();
            pnlMultiSheet.IsVisible = false;
            camCanvas.DoInvalidate();
            NestAddedParts(parts);
            ShowMaterialSummary();
            UpdateDocumentTitle();
            topTools.txtMicroJointLenght.Text = Math.Round(camCanvas.ConfigurationSettings.MicroJointLength,
                camCanvas.ConfigurationSettings.MeasurementUnit == CommonEnums.EMeasurementUnit.MM ? 2 : 3).ToString(CultureInfo.CurrentCulture);
            return true;
        }

        private async Task<bool> ConfirmNewCamJob()
        {
            // A canvas starts out dirty, so that alone counts only once it holds parts.
            bool hasParts = camCanvas.PartsCollection.Count > 0 || camCanvas.DataModel.DrawingObjects.Count > 0;
            if (!HasUnsavedCamJob && !(CamSheetsCount > 0 && hasParts && camCanvas.IsDirty))
            {
                return true;
            }

            string text = CommonFunction.GetUIMessage("DO_YOU_WANT_TO_SAVE_FILE");
            string title = CommonFunction.GetUIMessage("SAVE_FILE");
            CommonEnums.MessageBoxResult answer = OwnerWindow is { } owner
                ? DialogHelper.ShowMessage(owner, text, title, Buttons.YesNoCancel, IconKind.Question)
                : await ShowWorkspaceMessage(text, title, Buttons.YesNoCancel, IconKind.Question).ConfigureAwait(true);
            if (answer == CommonEnums.MessageBoxResult.No)
            {
                return true;
            }

            if (answer != CommonEnums.MessageBoxResult.Yes)
            {
                return false;
            }

            if (OwnerWindow != null)
            {
                return SaveCamWorkspace(CommonEnums.EApplicationMode.CAM, closing: true);
            }

            string name = Path.GetFileNameWithoutExtension(camCanvas.FileName);
            try
            {
                if (SaveSheetStock(camCanvas, name))
                {
                    return true;
                }
            }
            catch (Exception error) when (Configuration.IsSettingsStorageException(error))
            {
                ExceptionHelper.LogError(error);
            }
            await ShowCamJobMessage(CommonFunction.GetUIMessage("FAILED_TO_SAVE_SHEET"), title, IconKind.Error).ConfigureAwait(true);
            return false;
        }

        private async Task ShowCamJobMessage(string text, string title, IconKind icon)
        {
            _ = OwnerWindow is { } owner
                ? DialogHelper.ShowMessage(owner, text, title, Buttons.Ok, icon)
                : await ShowWorkspaceMessage(text, title, Buttons.Ok, icon).ConfigureAwait(true);
        }

        private bool openingCamDocument;

        private async Task OpenCamNestingDocument()
        {
            TopLevel? topLevel = TopLevel.GetTopLevel(this);
            if (topLevel?.StorageProvider is not { CanOpen: true } storage || openingCamDocument || !workspace.IsEnabled)
            {
                return;
            }

            CommonEnums.EApplicationMode mode = CurrentAppMode;
            IInputElement? previousFocus = topLevel.FocusManager?.GetFocusedElement();
            string title = CommonFunction.GetUIMessage("OPEN_NESTING_CAPTION");
            CommonEnums.FileExtension[] extensions =
                [CommonEnums.FileExtension.CCA, CommonEnums.FileExtension.ESSI];
            openingCamDocument = true;
            try
            {
                IReadOnlyList<IStorageFile> files;
                workspace.IsEnabled = false;
                try
                {
                    files = await storage.OpenFilePickerAsync(new FilePickerOpenOptions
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
                if (files.Count == 0)
                {
                    return;
                }

                using IStorageFile file = files[0];
                if (!this.IsAttachedToVisualTree() || CurrentAppMode != mode || IsPipeWorkspaceSelected)
                {
                    return;
                }

                string name = Path.GetFileName(file.Name);
                FileManager.RejectObsoleteDrawing(name);
                if (!FileManager.HasSupportedExtension(name, extensions))
                {
                    throw new InvalidDataException(CommonFunction.GetUIMessage("INVALID_OPERATION"));
                }

                string path = await PreviewImportedFile(this, file, name, extensions, "ImportedParts").ConfigureAwait(true);
                if (path == null || CurrentAppMode != mode || IsPipeWorkspaceSelected || IsCamBusy)
                {
                    return;
                }

                if (Path.GetExtension(path).Equals(".MPG", StringComparison.OrdinalIgnoreCase))
                {
                    OpenFileCommand command = new();
                    command.EssiImported += ImportEssiFile;
                    command.CurrentCanvas = camCanvas;
                    if (!command.OpenCamEssi(path))
                    {
                        throw new InvalidDataException(CommonFunction.GetUIMessage("FILE_FORMAT"));
                    }

                    RunCommand(new NoneCommand());
                    UpdateToolPathButtons(isEnabled: true);
                }
                else
                {
                    SheetInfo? sheet = SheetHelper.LoadSheet(path);
                    if (sheet is not { ActiveLayer: not null, InformerLayer: not null } ||
                        !float.IsFinite(sheet.SheetSize.Width) || !float.IsFinite(sheet.SheetSize.Height) ||
                        sheet.SheetSize.Width <= 0 || sheet.SheetSize.Height <= 0 ||
                        !double.IsFinite(sheet.OriginPoint.X) || !double.IsFinite(sheet.OriginPoint.Y))
                    {
                        throw new InvalidDataException(CommonFunction.GetUIMessage("FILE_FORMAT"));
                    }

                    await OpenNestingSheets([sheet], camCanvas.ConfigurationSettings.MaterialThicknessId, []).ConfigureAwait(true);
                }
                FitCanvasToWindow();
                UpdateDocumentTitle();
                FocusDrawingInput();
            }
            catch (Exception error) when (error is IOException or InvalidDataException or UnauthorizedAccessException)
            {
                ExceptionHelper.LogError(error);
                if (this.IsAttachedToVisualTree())
                {
                    await ShowCamJobMessage(error.Message, title, IconKind.Warning).ConfigureAwait(true);
                }
            }
            finally
            {
                openingCamDocument = false;
            }
        }

        private async Task ShowAddPart(AddPart form)
        {
            if (OwnerWindow is { } owner)
            {
                await form.ShowInWindow(owner).ConfigureAwait(true);
                return;
            }

            form.UseTouchLayout();
            form.StartPresentation();
            form.PickPartFiles = () => PickCamParts(form);
            form.PresentGallery = ShowStandardParts;
            form.PresentMessage = ShowWorkspaceMessage;
            form.PresentDxfUnits = ShowWorkspaceMessage;
            form.PresentShapeError = error =>
            {
                error.Classes.Add("touch");
                return ShowWorkspaceDialog(error, error.Title, handler => error.Finished += handler,
                    error.FocusCancel, width: 450, compact: true);
            };
            Action? finish = null;
            try
            {
                await ShowWorkspaceDialog(form, form.Title, handler =>
                {
                    finish = handler;
                    form.Finished += handler;
                }, null!, width: 840, canDismiss: () => form.CanDismiss).ConfigureAwait(true);
            }
            finally
            {
                form.Finished -= finish;
                await form.EndPresentation().ConfigureAwait(true);
            }
        }

        private Task ShowStandardParts(StandardPartGallery gallery)
        {
            gallery.Classes.Add("touch");
            gallery.PresentMessage = ShowWorkspaceMessage;
            gallery.PresentEditor = editor =>
            {
                editor.Classes.Add("touch");
                return ShowWorkspaceDialog(editor, editor.Title, handler => editor.Finished += handler, null!, width: 700);
            };
            return ShowWorkspaceDialog(gallery, gallery.Title, handler => gallery.Finished += handler, null!, width: 720);
        }

        private async Task<List<string>> PickCamParts(AddPart form)
        {
            List<string> paths = [];
            IStorageProvider? storage = TopLevel.GetTopLevel(this)?.StorageProvider;
            if (storage?.CanOpen != true)
            {
                return paths;
            }

            IReadOnlyList<IStorageFile> files = await storage.OpenFilePickerAsync(new FilePickerOpenOptions
            {
                Title = form.Title,
                AllowMultiple = true,
                FileTypeFilter = [new FilePickerFileType("DXF") { Patterns = ["*.dxf"] }]
            }).ConfigureAwait(true);
            try
            {
                foreach (IStorageFile file in files)
                {
                    if (!form.IsAttachedToVisualTree())
                    {
                        break;
                    }

                    try
                    {
                        string name = Path.GetFileName(file.Name);
                        if (FileManager.IsObsoleteDrawingPath(name))
                        {
                            _ = await ShowWorkspaceMessage(LocalizedText.GetRequired("Drawing.ObsoleteCadFormat"), form.Title, Buttons.Ok, IconKind.Warning).ConfigureAwait(true);
                            continue;
                        }
                        if (!FileManager.HasSupportedExtension(name, AddPart.SupportedPartFileTypes()))
                        {
                            _ = await ShowWorkspaceMessage(CommonFunction.GetUIMessage("INVALID_OPERATION"), form.Title, Buttons.Ok, IconKind.Warning).ConfigureAwait(true);
                            continue;
                        }
                        if (await PreviewImportedFile(form, file, name, AddPart.SupportedPartFileTypes(), "ImportedParts").ConfigureAwait(true) is { } path)
                        {
                            paths.Add(path);
                        }
                    }
                    catch (Exception error) when (error is IOException or UnauthorizedAccessException)
                    {
                        ExceptionHelper.LogError(error);
                        if (form.IsAttachedToVisualTree())
                        {
                            _ = await ShowWorkspaceMessage(CommonFunction.GetUIMessage("FILE_NOT_FOUND"), form.Title, Buttons.Ok, IconKind.Error).ConfigureAwait(true);
                        }
                    }
                }
            }
            finally
            {
                foreach (IStorageFile file in files)
                {
                    file.Dispose();
                }
            }
            return paths;
        }

        private async Task<string> PreviewImportedFile(Control form, IStorageFile file, string name,
            CommonEnums.FileExtension[] extensions, string profileFolder)
        {
            DirectoryInfo folder = Directory.CreateTempSubdirectory();
            try
            {
                string preview = Path.Combine(folder.FullName, name);
                Stream input = await file.OpenReadAsync().ConfigureAwait(true);
                await using (input.ConfigureAwait(true))
                {
                    FileStream output = File.Create(preview);
                    await using (output.ConfigureAwait(true))
                    {
                        await input.CopyToAsync(output).ConfigureAwait(true);
                    }
                }

                if (!form.IsAttachedToVisualTree())
                {
                    return null!;
                }

                using OpenFileSelection selection = new(null, fileSystemOnly: true, extensions);
                selection.PreviewDocument(preview);
                await ShowWorkspaceDialog(selection, name, handler => selection.Finished += handler, selection.FocusCancel, width: 750).ConfigureAwait(true);
                if (selection.SelectedFiles.Count == 0 || !form.IsAttachedToVisualTree())
                {
                    return null!;
                }

                byte[] hash;
                FileStream hashed = File.OpenRead(preview);
                await using (hashed.ConfigureAwait(true))
                {
                    hash = await SHA256.HashDataAsync(hashed).ConfigureAwait(true);
                }

                string destination = Path.Combine(ApplicationPaths.ProfileRoot, profileFolder, Convert.ToHexString(hash));
                _ = Directory.CreateDirectory(destination);
                string path = Path.Combine(destination, name);
                if (!File.Exists(path))
                {
                    string staged = Path.Combine(destination, Path.GetRandomFileName());
                    try
                    {
                        File.Copy(preview, staged);
                        File.Move(staged, path, overwrite: true);
                    }
                    finally
                    {
                        File.Delete(staged);
                    }
                }
                return path;
            }
            finally
            {
                folder.Delete(recursive: true);
            }
        }
    }
}
