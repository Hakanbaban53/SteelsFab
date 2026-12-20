using SteelsCAM.CadCam;

namespace DXFLibrary
{
    public class Style : TableEntry
    {
        public Style(string string_2, bool bool_0, double double_0, double double_1, double double_2, bool bool_1, bool bool_2, string string_3)
            : base(CommonEnums.eDXFSections.STYLE.ToString())
        {
            dataAcceptanceList.AddRange(new int[9] { 2, 3, 4, 40, 41, 42, 50, 70, 71 });
            AddData(2, string_2);
            AddData(3, string_3);
            AddData(40, double_0);
            AddData(41, double_1);
            AddData(42, double_0);
            AddData(50, double_2);
            short num = 0;
            if (bool_0)
            {
                num++;
            }
            AddData(70, num);
            short num2 = 0;
            if (bool_1)
            {
                num2 += 2;
            }
            if (bool_2)
            {
                num2 += 4;
            }
            AddData(71, num2);
        }
    }
}
