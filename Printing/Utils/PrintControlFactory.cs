using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using SteelsCAM.Printing.ViewModels;
using SteelsCAM.Printing.Views;

namespace SteelsCAM.Printing.Utils
{
    public static class PrintControlFactory
    {
        public static Window Create(Drawing drawing, Size size, Func<Window, string, string> selectOutputFile)
        {
            return CreateViewModel(drawing, size, selectOutputFile).CreatePrintPreviewWindow();
        }

        public static PrintControlView CreatePreview(Drawing drawing, Size size)
        {
            return CreateViewModel(drawing, size, null).CreatePreview();
        }

        private static PrintControlViewModel CreateViewModel(Drawing drawing, Size size, Func<Window, string, string> selectOutputFile)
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
