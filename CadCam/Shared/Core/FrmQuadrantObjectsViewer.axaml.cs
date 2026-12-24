using System.Collections.Generic;
using Avalonia.Controls;
using Avalonia.Interactivity;
using SteelsCAM.Localization;

namespace SteelsCAM.CadCam.Shared.Core
{
    internal partial class FrmQuadrantObjectsViewer : Window
    {
        private readonly List<IDrawObject>? drawingObjects;

        public FrmQuadrantObjectsViewer()
        {
            InitializeComponent();
            Title = LocalizedText.Get("Cad.QuadrantObjects");
            DialogHelper.ApplyDialogResources(this);
        }

        public FrmQuadrantObjectsViewer(List<IDrawObject> shapes) : this()
        {
            drawingObjects = shapes;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            imgPreview.SetPreview(drawingObjects);
        }
    }
}
