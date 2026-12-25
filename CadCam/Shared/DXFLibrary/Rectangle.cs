using SteelsFab.CadCam.Shared.Core;

namespace SteelsFab.CadCam.Shared.DXFLibrary
{
    internal class Rectangle : Entity
    {
        private static readonly int[] SupportedGroupCodes = [39, 10, 20, 30, 40, 41, 210, 220, 230];

        public Rectangle(string string3, double double0, double double1, double double2)
            : this(string3)
        {
            _ = AddGroup(new DxfGroup(210, double0));
            _ = AddGroup(new DxfGroup(220, double1));
            _ = AddGroup(new DxfGroup(230, double2));
        }

        public Rectangle(string string3)
            : base(CommonEnums.EDXFSections.RECTANGLE.ToString(), string3)
        {
            AcceptedGroupCodes.UnionWith(SupportedGroupCodes);
            _ = AddChild(new SeqEnd(string3));
        }
    }
}
