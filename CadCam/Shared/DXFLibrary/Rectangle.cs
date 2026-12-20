using SteelsCAM.CadCam;

namespace DXFLibrary
{
    public class Rectangle : Entity
    {
        public Rectangle(string string3, double double0, double double1, double double2)
            : this(string3)
        {
            _ = method_5(new Data(210, double0));
            _ = method_5(new Data(220, double1));
            _ = method_5(new Data(230, double2));
        }

        public Rectangle(string string3)
            : base(CommonEnums.eDXFSections.RECTANGLE.ToString(), string3)
        {
            dataAcceptanceList.AddRange(new int[9] { 39, 10, 20, 30, 40, 41, 210, 220, 230 });
            _ = method_0(new SeqEnd(string3));
        }
    }
}
