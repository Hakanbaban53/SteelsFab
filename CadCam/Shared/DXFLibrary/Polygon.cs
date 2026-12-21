namespace SteelsCAM.CadCam.Shared.DXFLibrary
{
    public class Polygon : Entity
    {
        private static readonly int[] SupportedGroupCodes = [10, 20, 30, 39, 40, 210, 220, 230];

        public Polygon(int int0, double double0, double double1, double double2, string string3, double double3, double double4, double double5)
            : this(double0, double1, double2, string3)
        {
            _ = AddGroup(new Data(210, double3));
            _ = AddGroup(new Data(220, double4));
            _ = AddGroup(new Data(230, double5));
        }

        public Polygon(double double0, double double1, double double2, string string3)
            : base(CommonEnums.eDXFSections.POLYGON.ToString(), string3)
        {
            AcceptedGroupCodes.UnionWith(SupportedGroupCodes);
            AddReplace(10, double0);
            AddReplace(20, double1);
            AddReplace(40, double2);
        }
    }
}
