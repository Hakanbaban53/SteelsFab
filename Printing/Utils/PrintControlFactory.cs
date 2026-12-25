using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using SteelsFab.Printing.ViewModels;
using SteelsFab.Printing.Views;

namespace SteelsFab.Printing.Utils
{
    /// <summary>Creates print previews for Avalonia drawings.</summary>
    public static class PrintControlFactory
    {
        /// <summary>Creates a print preview window and uses the supplied file selector for file printers.</summary>
        public static Window Create(Drawing drawing, Size size, Func<Window, string, string?> selectOutputFile)
        {
            ArgumentNullException.ThrowIfNull(drawing);

            return CreateViewModel(drawing, size, selectOutputFile).CreatePrintPreviewWindow();
        }

        /// <summary>Creates an embeddable print preview for a drawing and its bounds.</summary>
        public static PrintControlView CreatePreview(Drawing drawing, Size size)
        {
            ArgumentNullException.ThrowIfNull(drawing);

            return CreateViewModel(drawing, size, null).CreatePreview();
        }

        private static PrintControlViewModel CreateViewModel(Drawing drawing, Size size, Func<Window, string, string?>? selectOutputFile)
        {
            return new(new PrintControlView())
            {
                Drawing = drawing,
                SelectOutputFile = selectOutputFile,
                DrawingBounds = new Rect(size).Union(drawing.GetBounds())
            };
        }
    }
}
