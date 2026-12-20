using System;
using System.IO;
using System.Xml.Serialization;
using SteelsCAM.CadCam.CAM.Parts;
using ProtoBuf;

namespace SteelsCAM.CadCam
{
    [Serializable]
    [ProtoContract]
    public class NestingShape
    {
        [ProtoMember(1)]
        private string _shapeName;

        [ProtoMember(2)]
        public string ShapeFilePath { get; set; }

        [ProtoMember(3)]
        public int Quantity { get; set; }

        [XmlElement("ShapeName")]
        public string ShapeName
        {
            get
            {
                if (string.IsNullOrEmpty(_shapeName))
                {
                    _shapeName = Path.GetFileNameWithoutExtension(ShapeFilePath);
                }
                return _shapeName;
            }
            set
            {
                _shapeName = value;
            }
        }

        [ProtoMember(4)]
        public ExtraInfo Notes { get; set; }
    }
}
