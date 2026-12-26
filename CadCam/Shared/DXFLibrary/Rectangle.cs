using SteelsFab.CadCam.Shared.Core;

namespace SteelsFab.CadCam.Shared.DXFLibrary
{
    internal class Rectangle : Entity
    {
        private static readonly int[] SupportedGroupCodes = [39, 10, 20, 30, 40, 41, 210, 220, 230];

        public Rectangle(string layerName, double extrusionX, double extrusionY, double extrusionZ)
            : this(layerName)
        {
            _ = AddGroup(new DxfGroup(210, extrusionX));
            _ = AddGroup(new DxfGroup(220, extrusionY));
            _ = AddGroup(new DxfGroup(230, extrusionZ));
        }

        public Rectangle(string layer)
            : base(CommonEnums.EDXFSections.RECTANGLE.ToString(), layer)
        {
            AcceptedGroupCodes.UnionWith(SupportedGroupCodes);
            _ = AddChild(new SeqEnd(layer));
        }
    }
}
