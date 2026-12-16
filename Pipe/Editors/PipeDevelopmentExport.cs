using System;
using System.IO;
using Avalonia.Controls;
using Avalonia.VisualTree;
using SteelsCAM.CadCam;

namespace SteelsCAM.Pipe;

internal static class PipeDevelopmentExport
{
    internal static string Save(PipeDevelopment drawing, Control owner)
    {
        try
        {
            string path;
            if (owner.FindAncestorOfType<PipeWorkspace>()?.SelectDxfExportPath is { } selectPath)
            {
                path = selectPath();
            }
            else
            {
                if (TopLevel.GetTopLevel(owner) is not Window window)
                    return PipeEditorText.PipeText("TheDXFFileCouldNotBe");

                path = FileManager.SelectSaveFile(window, PipeEditorText.PipeText("ExportPipeDevelopment"),
                    initialDirectory: null, fileName: string.Empty, CommonEnums.FileExtension.DXF);
            }

            if (string.IsNullOrEmpty(path))
                return null;

            using var output = File.Create(path);
            PipeCalculations.WriteDxf(output, drawing.Lines);
            return null;
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        {
            return PipeEditorText.PipeText("TheDXFFileCouldNotBe") + Environment.NewLine + error.Message;
        }
    }
}
