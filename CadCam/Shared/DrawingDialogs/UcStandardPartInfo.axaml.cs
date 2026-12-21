using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using Avalonia.Automation;
using Avalonia.Controls;
using SteelsCAM.CadCam.ShapeHelpers;

namespace SteelsCAM.CadCam.DrawingDialogs
{
    public partial class UcStandardPartInfo : UserControl
    {
        public string FileName { get; set; }

        public string FilePath { get; set; }

        public UcStandardPartInfo()
        {
            InitializeComponent();
        }

        public UcStandardPartInfo(string filePath) : this()
        {
            List<IDrawObject> drawing = StandardPartLibHelper.ReadStandradPart(filePath);
            CAMShapeTool? part = CAMShapeTool.CreateCAMShape(drawing);
            if (part != null)
            {
                part.DrawingFillColor = ShapeHelper.ConvertColotToHexString(Color.FromArgb(208, 0, 0));
            }

            imgPart.DrawingShapes = part == null ? drawing : [part];
            txtPartName.Text = CultureInfo.GetCultureInfo("en-US").TextInfo.ToTitleCase(Path.GetFileNameWithoutExtension(filePath));
            AutomationProperties.SetName(this, txtPartName.Text);
            FilePath = filePath;
            FileName = Path.GetFileName(filePath);
        }

        public void DisposeResources()
        {
            imgPart.DrawingShapes = null;
        }
    }
}
