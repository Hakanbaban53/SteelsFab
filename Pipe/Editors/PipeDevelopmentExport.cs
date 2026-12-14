using System;
using System.IO;
using System.Windows.Forms;

namespace SteelsCAM.Pipe;

internal static class PipeDevelopmentExport
{
	internal static void Save(PipeDevelopment drawing, Form owner)
	{
		using var dialog = new SaveFileDialog
		{
			RestoreDirectory = true,
			Filter = "DXF (*.dxf)|*.dxf",
			DefaultExt = "dxf",
			Title = PipeEditorText.PipeText("ExportPipeDevelopment")
		};
		if (dialog.ShowDialog(owner) != DialogResult.OK)
			return;

		try
		{
			using var stream = dialog.OpenFile();
			Hesaplamalar.WriteDxf(stream, drawing.Lines);
		}
		catch (Exception error) when (error is IOException or UnauthorizedAccessException)
		{
			PipeAppearance.ShowMessage(owner, PipeEditorText.PipeText("TheDXFFileCouldNotBe")
				+ Environment.NewLine + error.Message, warning: true);
		}
	}
}
