using System.IO;
using Avalonia.Controls;

namespace SteelsCAM.CadCam.DrawingDialogs
{
    public partial class UcGalleryPart : UserControl
    {
        public string FilePath { get; }
        public string? FileName { get; }

        public UcGalleryPart()
        {
            InitializeComponent();
        }

        public UcGalleryPart(string filePath) : this()
        {
            FilePath = filePath;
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
