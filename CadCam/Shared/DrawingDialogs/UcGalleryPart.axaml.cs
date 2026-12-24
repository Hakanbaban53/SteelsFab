using System.Diagnostics;
using System.IO;
using Avalonia.Controls;

namespace SteelsCAM.CadCam.Shared.DrawingDialogs
{
    internal partial class UcGalleryPart : UserControl
    {
        private readonly string? path;

        public string FilePath => path ?? throw new UnreachableException("FilePath has no value.");
        public string? FileName { get; }

        public UcGalleryPart()
        {
            InitializeComponent();
        }

        public UcGalleryPart(string filePath) : this()
        {
            path = filePath;
            FileName = Path.GetFileName(filePath);
            txtPartName.Text = Path.GetFileNameWithoutExtension(filePath);
            imgPart.SetPreview(filePath);
        }

        internal void SetSelected(bool selected)
        {
            partBorder.Classes.Set("selected", selected);
        }
    }
}
