using SteelsCAM.CadCam;

namespace DXFLibrary
{
    public class Polygon : Entity
    {
        public Polygon(int int_0, double double_0, double double_1, double double_2, string string_3, double double_3, double double_4, double double_5)
            : this(double_0, double_1, double_2, string_3)
        {
            _ = method_5(new Data(210, double_3));
            _ = method_5(new Data(220, double_4));
            _ = method_5(new Data(230, double_5));
        }

        public Polygon(double double_0, double double_1, double double_2, string string_3)
            : base(CommonEnums.eDXFSections.POLYGON.ToString(), string_3)
        {
            dataAcceptanceList.AddRange(new int[8] { 10, 20, 30, 39, 40, 210, 220, 230 });
            AddReplace(10, double_0);
            AddReplace(20, double_1);
            AddReplace(40, double_2);
        }
    }
}
