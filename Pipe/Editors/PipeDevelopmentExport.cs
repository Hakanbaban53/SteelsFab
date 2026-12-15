using System;
using System.IO;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Platform.Storage;
using Avalonia.VisualTree;

namespace SteelsCAM.Pipe;

internal static class PipeDevelopmentExport
{
    internal static async Task<string> Save(PipeDevelopment drawing, Control owner)
    {
        try
        {
            if (owner.FindAncestorOfType<PipeWorkspace>()?.SelectDxfExportPath is { } selectPath)
            {
                if (selectPath() is { Length: > 0 } path)
                {
                    using var output = File.Create(path);
                    Hesaplamalar.WriteDxf(output, drawing.Lines);
                }
                return null;
            }

            if (TopLevel.GetTopLevel(owner)?.StorageProvider is not { CanSave: true } storage)
                return PipeEditorText.PipeText("TheDXFFileCouldNotBe");

            var file = await storage.SaveFilePickerAsync(new FilePickerSaveOptions
            {
                Title = PipeEditorText.PipeText("ExportPipeDevelopment"),
                DefaultExtension = "dxf",
                ShowOverwritePrompt = true,
                FileTypeChoices = [new FilePickerFileType("DXF") { Patterns = ["*.dxf"] }]
            });
            if (file == null)
                return null;

            await using var stream = await file.OpenWriteAsync();
            if (stream.CanSeek)
                stream.SetLength(0);
            Hesaplamalar.WriteDxf(stream, drawing.Lines);
            return null;
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        {
            return PipeEditorText.PipeText("TheDXFFileCouldNotBe") + Environment.NewLine + error.Message;
        }
    }
}
