using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Platform.Storage;
using Avalonia.VisualTree;
using SteelsCAM.CadCam;
using SteelsCAM.CadCam.DrawingDialogs;
using SteelsCAM.Localization;
using Buttons = SteelsCAM.CadCam.CommonEnums.MessageBoxButtons;
using IconKind = SteelsCAM.CadCam.CommonEnums.MessageBoxIcon;

namespace SteelsCAM.Desktop
{
    public partial class MainWorkspace
    {
        private async Task<CommonEnums.SheetOperationMode> SelectToolPathScope(bool marking = false)
        {
            ToolPathScope scope = new(marking);
            if (OwnerWindow is { } owner)
            {
                ToolPathDialogWindow dialog = new(scope);
                DialogHelper.FitToWorkingArea(owner, dialog);
                await dialog.ShowDialog(owner).ConfigureAwait(false);
            }
            else
            {
                scope.Classes.Add("touch");
                await ShowWorkspaceDialog(scope, scope.Title, handler => scope.Finished += handler,
                    scope.FocusSelectedChoice, width: 512, compact: true).ConfigureAwait(false);
            }
            return scope.Selection;
        }

        private async Task<bool> EditNewCamSheet(NewSheetInputParam sheet)
        {
            DrawingInputForm form = new(sheet, showMouseInput: false, inlineActions: true);
            DialogHelper.ApplyLocalizedResources(form, "frminputdialogv2");
            form.UseTouchLayout();
            form.SelectStock = async () =>
            {
                if (await SelectCamStockSheet().ConfigureAwait(false) is { } stock)
                {
                    sheet.SelectStock(stock);
                    form.Accept();
                }
            };
            form.ImportSheet = async () =>
            {
                if (await ImportCamSheet(form, sheet.TryImportDxf).ConfigureAwait(false))
                {
                    form.Accept();
                }
            };

            await ShowWorkspaceDialog(form, FindText("AddSheet"), handler => form.Finished += handler,
                form.FocusConfirmation, width: 450, compact: true).ConfigureAwait(false);
            return form.Accepted;
        }

        private async Task<StockSheetInfo> SelectCamStockSheet()
        {
            StockSheetSelection selection = new();
            selection.Classes.Add("touch");
            selection.ShowMessage = ShowWorkspaceMessage;
            selection.EditSheet = async (sheet, creating) =>
            {
                StockSheetEditor editor = new(sheet, creating);
                editor.UseTouchLayout();
                await ShowWorkspaceDialog(editor, editor.Title, handler => editor.Finished += handler, null, width: 700).ConfigureAwait(false);
                return editor.Accepted;
            };
            selection.ExportStock = (name, write) => ExportStockSheet(name, (string)selection.Resources["ExportExcel"], write);
            await ShowWorkspaceDialog(selection, selection.Title, handler => selection.Finished += handler,
                selection.FocusSelection, width: 1000).ConfigureAwait(false);
            return selection.Accepted ? selection.SelectedStockSheetInfo : null;
        }

        private async Task<bool?> ExportStockSheet(string name, string title, Func<string, Task<bool>> write)
        {
            IStorageProvider storage = TopLevel.GetTopLevel(this)?.StorageProvider;
            if (storage?.CanSave != true)
            {
                return false;
            }

            using IStorageFile document = await storage.SaveFilePickerAsync(new FilePickerSaveOptions
            {
                Title = title,
                SuggestedFileName = name,
                DefaultExtension = "xlsx",
                FileTypeChoices = [new FilePickerFileType("XLSX")
                {
                    Patterns = ["*.xlsx"],
                    MimeTypes = ["application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"]
                }]
            }).ConfigureAwait(false);
            if (document == null)
            {
                return null;
            }

            DirectoryInfo folder = Directory.CreateTempSubdirectory();
            try
            {
                string path = Path.Combine(folder.FullName, "stock.xlsx");
                if (!await write(path).ConfigureAwait(false))
                {
                    return false;
                }

                await using FileStream input = File.OpenRead(path).ConfigureAwait(false).ConfigureAwait(false);
                await using Stream output = (await document.OpenWriteAsync().ConfigureAwait(false)).ConfigureAwait(false).ConfigureAwait(false);
                if (output.CanSeek)
                {
                    output.SetLength(0);
                }

                await input.CopyToAsync(output).ConfigureAwait(false);
                return true;
            }
            finally
            {
                folder.Delete(recursive: true);
            }
        }

        private async Task<bool> ImportCamSheet(Control form, Func<string, bool> import)
        {
            IStorageProvider storage = TopLevel.GetTopLevel(this)?.StorageProvider;
            if (storage?.CanOpen != true || !form.IsEnabled)
            {
                return false;
            }

            string title = LocalizedText.Get("Wpf.ucoptiondialog.ImportDxf");
            IInputElement previousFocus = TopLevel.GetTopLevel(this)?.FocusManager?.GetFocusedElement();
            form.IsEnabled = false;
            try
            {
                IReadOnlyList<IStorageFile> documents = await storage.OpenFilePickerAsync(new FilePickerOpenOptions
                {
                    Title = title,
                    // Android providers may publish DXF files with bytestream MIME types.
                    FileTypeFilter = [FilePickerFileTypes.All]
                }).ConfigureAwait(false);
                if (documents.Count == 0)
                {
                    return false;
                }

                using IStorageFile document = documents[0];
                if (!form.IsAttachedToVisualTree())
                {
                    return false;
                }

                if (string.Equals(Path.GetExtension(document.Name), ".dxf", StringComparison.OrdinalIgnoreCase))
                {
                    DirectoryInfo folder = Directory.CreateTempSubdirectory();
                    try
                    {
                        string path = Path.Combine(folder.FullName, "drawing.dxf");
                        await using (Stream input = (await document.OpenReadAsync().ConfigureAwait(false)).ConfigureAwait(false).ConfigureAwait(false))
                        await using (FileStream output = File.Create(path).ConfigureAwait(false).ConfigureAwait(false))
                        {
                            await input.CopyToAsync(output).ConfigureAwait(false);
                        }

                        using OpenFileSelection selection = new(null, fileSystemOnly: false, CommonEnums.FileExtension.DXF);
                        selection.PreviewDocument(path);
                        await ShowWorkspaceDialog(selection, $"{title} · {document.Name}", handler => selection.Finished += handler,
                            selection.FocusCancel, width: 750).ConfigureAwait(false);
                        if (selection.SelectedFiles.Count == 0)
                        {
                            return false;
                        }

                        if (import(path))
                        {
                            return true;
                        }
                    }
                    finally
                    {
                        folder.Delete(recursive: true);
                    }
                }
            }
            catch (Exception error) when (error is IOException or UnauthorizedAccessException)
            {
                ExceptionHelper.LogError(error);
            }
            finally
            {
                form.IsEnabled = true;
                _ = (previousFocus?.Focus());
            }

            _ = await ShowWorkspaceMessage(LocalizedText.Get("Wpf.ucoptiondialog.FailedToAddDXFSheet"), title, Buttons.Ok, IconKind.Warning).ConfigureAwait(false);
            return false;
        }
    }
}
