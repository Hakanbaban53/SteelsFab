using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using Avalonia.Automation;
using Avalonia.Controls;

namespace SteelsFab.CadCam.Shared.DrawingDialogs
{
    internal partial class UcStandardPartInfo : UserControl
    {
        private readonly string? path;

        public string? FileName { get; set; }

        public string FilePath => path ?? throw new UnreachableException("FilePath has no value.");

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
            path = filePath;
            FileName = Path.GetFileName(filePath);
        }

        public void DisposeResources()
        {
            imgPart.DrawingShapes = [];
        }
    }
}
