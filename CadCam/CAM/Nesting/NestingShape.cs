using System.IO;
using System.Xml.Serialization;
using SteelsFab.CadCam.CAM.Parts;

namespace SteelsFab.CadCam.CAM.Nesting
{
    internal class NestingShape
    {
        private string? _shapeName;

        public string? ShapeFilePath { get; set; }

        public int Quantity { get; set; }

        [XmlElement("ShapeName")]
        public string? ShapeName
        {
            get
            {
                if (string.IsNullOrEmpty(_shapeName))
                {
                    _shapeName = Path.GetFileNameWithoutExtension(ShapeFilePath);
                }
                return _shapeName;
            }

            set => _shapeName = value;
        }

        public ExtraInfo? Notes { get; set; }
    }
}
