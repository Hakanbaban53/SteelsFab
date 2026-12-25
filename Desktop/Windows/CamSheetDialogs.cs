using System.Runtime.CompilerServices;
using SteelsFab.CadCam.CAM.DrawingDialogs;
using SteelsFab.CadCam.CAM.Sheets;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.DrawingDialogs;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Platform.Storage;
using Avalonia.VisualTree;
using SteelsFab.Localization;
using Buttons = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxButtons;
using IconKind = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;

namespace SteelsFab.Desktop.Windows
{
    internal sealed partial class MainWorkspace
    {
        private async Task<CommonEnums.SheetOperationMode> SelectToolPathScope(bool marking = false)
        {
            ToolPathScope scope = new(marking);
            if (OwnerWindow is { } owner)
            {
                ToolPathDialogWindow dialog = new(scope);
                DialogHelper.FitToWorkingArea(owner, dialog);
                await dialog.ShowDialog(owner).ConfigureAwait(true);
            }
            else
            {
                scope.Classes.Add("touch");
                await ShowWorkspaceDialog(scope, scope.Title, handler => scope.Finished += handler,
                    scope.FocusSelectedChoice, width: 512, compact: true).ConfigureAwait(true);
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
                if (await SelectCamStockSheet().ConfigureAwait(true) is { } stock)
                {
                    sheet.SelectStock(stock);
                    form.Accept();
                }
            };
            form.ImportSheet = async () =>
            {
                if (await ImportCamSheet(form, sheet.TryImportDxf).ConfigureAwait(true))
                {
                    form.Accept();
                }
            };

            await ShowWorkspaceDialog(form, FindText("AddSheet"), handler => form.Finished += handler,
                form.FocusConfirmation, width: 450, compact: true).ConfigureAwait(true);
            return form.Accepted;
        }

        private async Task<StockSheetInfo?> SelectCamStockSheet()
        {
            StockSheetSelection selection = new();
            selection.Classes.Add("touch");
            selection.ShowMessage = ShowWorkspaceMessage;
            selection.EditSheet = async (sheet, creating) =>
            {
                StockSheetEditor editor = new(sheet, creating);
                editor.UseTouchLayout();
                await ShowWorkspaceDialog(editor, editor.Title, handler => editor.Finished += handler, null!, width: 700).ConfigureAwait(true);
                return editor.Accepted;
            };
            selection.ExportStock = (name, write) => ExportStockSheet(name, (string)selection.Resources["ExportExcel"]!, write);
            await ShowWorkspaceDialog(selection, selection.Title, handler => selection.Finished += handler,
                selection.FocusSelection, width: 1000).ConfigureAwait(true);
            return selection.Accepted ? selection.SelectedStockSheetInfo : null;
        }

        private async Task<bool?> ExportStockSheet(string name, string title, Func<string, Task<bool>> write)
        {
            IStorageProvider? storage = TopLevel.GetTopLevel(this)?.StorageProvider;
            if (storage?.CanSave != true)
            {
                return false;
            }

            using IStorageFile? document = await storage.SaveFilePickerAsync(new FilePickerSaveOptions
            {
                Title = title,
                SuggestedFileName = name,
                DefaultExtension = "xlsx",
                FileTypeChoices = [new FilePickerFileType("XLSX")
                {
                    Patterns = ["*.xlsx"],
                    MimeTypes = ["application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"]
                }]
            }).ConfigureAwait(true);
            if (document == null)
            {
                return null;
            }

            DirectoryInfo folder = Directory.CreateTempSubdirectory();
            try
            {
                string path = Path.Combine(folder.FullName, "stock.xlsx");
                if (!await write(path).ConfigureAwait(true))
                {
                    return false;
                }

                FileStream input = File.OpenRead(path);
                await using ConfiguredAsyncDisposable inputScope = input.ConfigureAwait(true);
                Stream output = await document.OpenWriteAsync().ConfigureAwait(true);
                await using ConfiguredAsyncDisposable outputScope = output.ConfigureAwait(true);
                if (output.CanSeek)
                {
                    output.SetLength(0);
                }

                await input.CopyToAsync(output).ConfigureAwait(true);
                return true;
            }
            finally
            {
                folder.Delete(recursive: true);
            }
        }

        private async Task<bool> ImportCamSheet(Control form, Func<string, bool> import)
        {
            IStorageProvider? storage = TopLevel.GetTopLevel(this)?.StorageProvider;
            if (storage?.CanOpen != true || !form.IsEnabled)
            {
                return false;
            }

            string? title = LocalizedText.Get("Wpf.ucoptiondialog.ImportDxf");
            IInputElement? previousFocus = TopLevel.GetTopLevel(this)?.FocusManager?.GetFocusedElement();
            form.IsEnabled = false;
            try
            {
                IReadOnlyList<IStorageFile> documents = await storage.OpenFilePickerAsync(new FilePickerOpenOptions
                {
                    Title = title,
                    // Android providers may publish DXF files with bytestream MIME types.
                    FileTypeFilter = [FilePickerFileTypes.All]
                }).ConfigureAwait(true);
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
                        Stream input = await document.OpenReadAsync().ConfigureAwait(true);
                        await using (input.ConfigureAwait(true))
                        {
                            FileStream output = File.Create(path);
                            await using (output.ConfigureAwait(true))
                            {
                                await input.CopyToAsync(output).ConfigureAwait(true);
                            }
                        }

                        using OpenFileSelection selection = new(null, fileSystemOnly: false, CommonEnums.FileExtension.DXF);
                        selection.PreviewDocument(path);
                        await ShowWorkspaceDialog(selection, $"{title} · {document.Name}", handler => selection.Finished += handler,
                            selection.FocusCancel, width: 750).ConfigureAwait(true);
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

            _ = await ShowWorkspaceMessage(LocalizedText.Get("Wpf.ucoptiondialog.FailedToAddDXFSheet")!, title!, Buttons.Ok, IconKind.Warning).ConfigureAwait(true);
            return false;
        }
    }
}
