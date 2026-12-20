using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Platform.Storage;
using Avalonia.VisualTree;
using SteelsCAM.CadCam;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.DrawingDialogs;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.Localization;
using SteelsCAM.Data;
using Buttons = SteelsCAM.CadCam.CommonEnums.MessageBoxButtons;
using IconKind = SteelsCAM.CadCam.CommonEnums.MessageBoxIcon;
using Avalonia.Input;
using SteelsCAM.CadCam.CAM.Sheets;

namespace SteelsCAM.Desktop
{
    public partial class MainWorkspace
    {
        private async Task PresentEditPartQuantity(EditPartQuantityForm form)
        {
            form.UseTouchLayout();
            await ShowWorkspaceDialog(form, LocalizedText.Get("Wpf.frmeditpartquantitydialog.Title"),
                handler => form.Finished += handler, form.FocusQuantity, width: 430, compact: true).ConfigureAwait(false);
        }

        private async Task<bool> StartNewCamJob(Func<AddPart, Task<bool>> prepare = null)
        {
            if (IsCamBusy)
            {
                return false;
            }

            UcOptionDialog options = FrmOptionDialog.CreateOptions([
                CommonEnums.OptionDialogTabs.SheetSize, CommonEnums.OptionDialogTabs.SheetMargins,
                CommonEnums.OptionDialogTabs.OuterCuttingPathStrategy, CommonEnums.OptionDialogTabs.InnerCuttingPathStrategy]);
            options.CamCanvas = camCanvas;
            options.IsContinuous = false;
            options.IsJobPreparation = true;
            await OpenOptions(options, "NewJob").ConfigureAwait(false);
            if (options.PreparedJob is not { } draft)
            {
                return false;
            }

            AddPart parts = new(camCanvas, [.. camCanvas.PartsCollection])
            {
                JobSettings = draft,
                JobStock = options.PreparedStock
            };
            if (prepare != null && !await prepare(parts).ConfigureAwait(false))
            {
                parts.Dispose();
                return false;
            }
            if (prepare != null)
            {
                method_316(CommonEnums.eApplicationMode.CAM);
            }

            await ShowAddPart(parts).ConfigureAwait(false);
            return await CompleteNewCamJob(parts).ConfigureAwait(false);
        }

        private async Task<bool> CompleteNewCamJob(AddPart parts)
        {
            if (parts.IsEditShape)
            {
                method_115(parts);
                return true;
            }
            if (parts.NestingType == CommonEnums.NestingAlgorithm.OpenNestFile)
            {
                if (OwnerWindow != null)
                {
                    method_106([CommonEnums.FileExtension.CCA, CommonEnums.FileExtension.ESSI]);
                }
                else
                {
                    await OpenCamNestingDocument().ConfigureAwait(false);
                }

                return true;
            }
            if (parts.LstCAMShapes is not { Count: > 0 })
            {
                return false;
            }

            if (!await ConfirmNewCamJob().ConfigureAwait(false))
            {
                parts.DeleteUncommittedTransferFiles();
                parts.Dispose();
                return false;
            }

            try
            {
                Configuration.CommitJobSettings(CommonEnums.eApplicationMode.CAM, parts.JobSettings);
            }
            catch (Exception error) when (Configuration.IsSettingsStorageException(error) || error is ArgumentException)
            {
                ExceptionHelper.LogError(error);
                parts.DeleteUncommittedTransferFiles();
                parts.Dispose();
                await ShowCamJobMessage(LocalizedText.Get("Settings.SaveFailed"), CommonFunction.GetUIMessage("ERROR"), IconKind.Error).ConfigureAwait(false);
                return false;
            }

            addPart_0 = null;
            BevelOffset.ClearMaterialThicknessDetails();
            CommonCutLeadPatternSelectionHelper.ClearCommonCutPattern();
            camCanvas.IsAddPart = false;
            camCanvas.ResetJobDrawing();
            camCanvas.ObjConfiguration = Configuration.GetConfigurationByApplicationMode(CommonEnums.eApplicationMode.CAM);
            StockManager.SelectedSheetInfo = parts.JobStock;
            method_100();
            FileManager.DeleteFiles(ApplicationPaths.MultiSheetDirectory);
            FileManager.CheckDirectoryExistsOrCreate(ApplicationPaths.GroupPartsDirectory);
            FileManager.DeleteFiles(ApplicationPaths.GroupPartsDirectory);
            pnlMultiSheet.Children.Clear();
            camCanvas.DataModel.Clear();
            camCanvas.ClearAll();
            pnlMultiSheet.IsVisible = false;
            camCanvas.DoInvalidate();
            method_54(parts);
            method_11();
            UpdateDocumentTitle();
            topTools.txtMicroJointLenght.Text = Math.Round(camCanvas.ConfigurationSettings.MicroJointLength,
                camCanvas.ConfigurationSettings.MeasurementUnit == CommonEnums.eMeasurementUnit.MM ? 2 : 3).ToString();
            return true;
        }

        private async Task<bool> ConfirmNewCamJob()
        {
            if (!camWorkspaceChanged && !camCanvas.DataModel.UndoRedoBuffer.Dirty && !camCanvas.IsDirty)
            {
                return true;
            }

            string text = CommonFunction.GetUIMessage("DO_YOU_WANT_TO_SAVE_FILE");
            string title = CommonFunction.GetUIMessage("SAVE_FILE");
            CommonEnums.MessageBoxResult answer = OwnerWindow is { } owner
                ? DialogHelper.ShowMessage(owner, text, title, Buttons.YesNoCancel, IconKind.Question)
                : await ShowWorkspaceMessage(text, title, Buttons.YesNoCancel, IconKind.Question).ConfigureAwait(false);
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
                return SaveCamWorkspace(CommonEnums.eApplicationMode.CAM, closing: true);
            }

            string name = Path.GetFileNameWithoutExtension(camCanvas.FileName);
            try
            {
                if (pnlMultiSheet.Children.Count > 0 && method_177(camCanvas, name))
                {
                    return true;
                }
            }
            catch (Exception error) when (Configuration.IsSettingsStorageException(error))
            {
                ExceptionHelper.LogError(error);
            }
            await ShowCamJobMessage(CommonFunction.GetUIMessage("FAILED_TO_SAVE_SHEET"), title, IconKind.Error).ConfigureAwait(false);
            return false;
        }

        private async Task ShowCamJobMessage(string text, string title, IconKind icon)
        {
            _ = OwnerWindow is { } owner
                ? DialogHelper.ShowMessage(owner, text, title, Buttons.Ok, icon)
                : await ShowWorkspaceMessage(text, title, Buttons.Ok, icon).ConfigureAwait(false);
        }

        private bool openingCamDocument;

        private async Task OpenCamNestingDocument()
        {
            TopLevel topLevel = TopLevel.GetTopLevel(this);
            if (topLevel?.StorageProvider is not { CanOpen: true } storage || openingCamDocument || !workspace.IsEnabled)
            {
                return;
            }

            CommonEnums.eApplicationMode mode = CurrentAppMode;
            IInputElement previousFocus = topLevel.FocusManager?.GetFocusedElement();
            string title = CommonFunction.GetUIMessage("OPEN_NESTING_CAPTION");
            CommonEnums.FileExtension[] extensions =
                [CommonEnums.FileExtension.CCA, CommonEnums.FileExtension.LegacyCca, CommonEnums.FileExtension.ESSI];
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
                        FileTypeFilter = [FilePickerFileTypes.All]
                    }).ConfigureAwait(false);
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
                if (!FileManager.HasSupportedExtension(name, extensions))
                {
                    throw new InvalidDataException(CommonFunction.GetUIMessage("INVALID_OPERATION"));
                }

                string path = await PreviewImportedFile(this, file, name, extensions, "ImportedParts").ConfigureAwait(false);
                if (path == null || CurrentAppMode != mode || IsPipeWorkspaceSelected || IsCamBusy)
                {
                    return;
                }

                if (Path.GetExtension(path).Equals(".MPG", StringComparison.OrdinalIgnoreCase))
                {
                    OpenFileCommand command = new();
                    command.EssiImported += method_107;
                    command.CurrentCanvas = camCanvas;
                    if (!command.OpenCamEssi(path))
                    {
                        throw new InvalidDataException(CommonFunction.GetUIMessage("FILE_FORMAT"));
                    }

                    method_1(new NoneCommand());
                    method_134(bool_6: true);
                }
                else
                {
                    SheetInfo sheet = SheetHelper.LoadSheet(path);
                    if (sheet is not { ActiveLayer: not null, InformerLayer: not null } ||
                        !float.IsFinite(sheet.SheetSize.Width) || !float.IsFinite(sheet.SheetSize.Height) ||
                        sheet.SheetSize.Width <= 0 || sheet.SheetSize.Height <= 0 ||
                        !double.IsFinite(sheet.OriginPoint.X) || !double.IsFinite(sheet.OriginPoint.Y))
                    {
                        throw new InvalidDataException(CommonFunction.GetUIMessage("FILE_FORMAT"));
                    }

                    await OpenNestingSheets([sheet], camCanvas.ConfigurationSettings.MaterialThicknessId, []).ConfigureAwait(false);
                }
                method_17();
                UpdateDocumentTitle();
                FocusDrawingInput();
            }
            catch (Exception error) when (error is IOException or InvalidDataException or UnauthorizedAccessException)
            {
                ExceptionHelper.LogError(error);
                if (this.IsAttachedToVisualTree())
                {
                    await ShowCamJobMessage(error.Message, title, IconKind.Warning).ConfigureAwait(false);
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
                await form.ShowInWindow(owner).ConfigureAwait(false);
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
            Action finish = null;
            try
            {
                await ShowWorkspaceDialog(form, form.Title, handler =>
                {
                    finish = handler;
                    form.Finished += handler;
                }, null, width: 840, canDismiss: () => form.CanDismiss).ConfigureAwait(false);
            }
            finally
            {
                form.Finished -= finish;
                await form.EndPresentation().ConfigureAwait(false);
            }
        }

        private Task ShowStandardParts(StandardPartGallery gallery)
        {
            gallery.Classes.Add("touch");
            gallery.PresentMessage = ShowWorkspaceMessage;
            gallery.PresentEditor = editor =>
            {
                editor.Classes.Add("touch");
                return ShowWorkspaceDialog(editor, editor.Title, handler => editor.Finished += handler, null, width: 700);
            };
            return ShowWorkspaceDialog(gallery, gallery.Title, handler => gallery.Finished += handler, null, width: 720);
        }

        private async Task<List<string>> PickCamParts(AddPart form)
        {
            List<string> paths = [];
            IStorageProvider storage = TopLevel.GetTopLevel(this)?.StorageProvider;
            if (storage?.CanOpen != true)
            {
                return paths;
            }

            IReadOnlyList<IStorageFile> files = await storage.OpenFilePickerAsync(new FilePickerOpenOptions
            {
                Title = form.Title,
                AllowMultiple = true,
                FileTypeFilter = [FilePickerFileTypes.All]
            }).ConfigureAwait(false);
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
                        if (!FileManager.HasSupportedExtension(name, AddPart.SupportedPartFileTypes()))
                        {
                            _ = await ShowWorkspaceMessage(CommonFunction.GetUIMessage("INVALID_OPERATION"), form.Title, Buttons.Ok, IconKind.Warning).ConfigureAwait(false);
                            continue;
                        }
                        if (await PreviewImportedFile(form, file, name, AddPart.SupportedPartFileTypes(), "ImportedParts").ConfigureAwait(false) is { } path)
                        {
                            paths.Add(path);
                        }
                    }
                    catch (Exception error) when (error is IOException or UnauthorizedAccessException)
                    {
                        ExceptionHelper.LogError(error);
                        if (form.IsAttachedToVisualTree())
                        {
                            _ = await ShowWorkspaceMessage(CommonFunction.GetUIMessage("FILE_NOT_FOUND"), form.Title, Buttons.Ok, IconKind.Error).ConfigureAwait(false);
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
                await using (Stream input = (await file.OpenReadAsync().ConfigureAwait(false)).ConfigureAwait(false).ConfigureAwait(false))
                await using (FileStream output = File.Create(preview).ConfigureAwait(false).ConfigureAwait(false))
                {
                    await input.CopyToAsync(output).ConfigureAwait(false);
                }

                if (!form.IsAttachedToVisualTree())
                {
                    return null;
                }

                using OpenFileSelection selection = new(null, fileSystemOnly: true, extensions);
                selection.PreviewDocument(preview);
                await ShowWorkspaceDialog(selection, name, handler => selection.Finished += handler, selection.FocusCancel, width: 750).ConfigureAwait(false);
                if (selection.SelectedFiles.Count == 0 || !form.IsAttachedToVisualTree())
                {
                    return null;
                }

                byte[] hash;
                await using (FileStream input = File.OpenRead(preview).ConfigureAwait(false).ConfigureAwait(false))
                {
                    hash = await SHA256.HashDataAsync(input).ConfigureAwait(false);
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
