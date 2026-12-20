using SteelsCAM.CadCam;

namespace DXFLibrary
{
    public class Polygon : Entity
    {
        public Polygon(int int0, double double0, double double1, double double2, string string3, double double3, double double4, double double5)
            : this(double0, double1, double2, string3)
        {
            _ = method_5(new Data(210, double3));
            _ = method_5(new Data(220, double4));
            _ = method_5(new Data(230, double5));
        }

        public Polygon(double double0, double double1, double double2, string string3)
            : base(CommonEnums.eDXFSections.POLYGON.ToString(), string3)
        {
            dataAcceptanceList.AddRange(new int[8] { 10, 20, 30, 39, 40, 210, 220, 230 });
            AddReplace(10, double0);
            AddReplace(20, double1);
            AddReplace(40, double2);
        }
    }
}
