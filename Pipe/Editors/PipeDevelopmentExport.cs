using SteelsCAM.Pipe.Geometry;
using SteelsCAM.CadCam.Shared.Core;
using System;
using System.IO;
using System.Collections.Generic;
using Avalonia.Controls;
using Avalonia.VisualTree;

namespace SteelsCAM.Pipe.Editors
{
    internal static class PipeDevelopmentExport
    {
        internal static List<IDrawObject> CopyCutGeometry(PipeDevelopment drawing, double scale)
        {
            List<IDrawObject> geometry = [];
            foreach (Line line in drawing.Lines)
            {
                if (!PipeCalculations.IsCutLine(line))
                {
                    continue;
                }

                UnitPoint start = new(line.GetStartPointX * scale, line.GetStartPointY * scale);
                UnitPoint end = new(line.GetEndPointX * scale, line.GetEndPointY * scale);
                geometry.Add(LineTool.GetLine(new LineParameter(start, end)));
            }
            return geometry;
        }

        internal static string? Save(PipeDevelopment drawing, Control owner)
        {
            try
            {
                string? path;
                if (owner.FindAncestorOfType<PipeWorkspace>()?.SelectDxfExportPath is { } selectPath)
                {
                    path = selectPath();
                }
                else
                {
                    if (TopLevel.GetTopLevel(owner) is not Window window)
                    {
                        return PipeEditorText.PipeText("TheDXFFileCouldNotBe");
                    }

                    path = FileManager.SelectSaveFile(window, PipeEditorText.PipeText("ExportPipeDevelopment"),
                        initialDirectory: null, fileName: string.Empty, CommonEnums.FileExtension.DXF);
                }

                if (string.IsNullOrEmpty(path))
                {
                    return null;
                }

                using FileStream output = File.Create(path);
                PipeCalculations.WriteDxf(output, drawing.Lines);
                return null;
            }
            catch (Exception error) when (error is IOException or UnauthorizedAccessException)
            {
                return PipeEditorText.PipeText("TheDXFFileCouldNotBe") + Environment.NewLine + error.Message;
            }
        }
    }
}
