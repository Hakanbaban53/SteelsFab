using SteelsFab.CadCam.Shared.Core;

namespace SteelsFab.CadCam.Shared.DXFLibrary
{
    internal class Style : TableEntry
    {
        private static readonly int[] SupportedGroupCodes = [2, 3, 4, 40, 41, 42, 50, 70, 71];

        public Style(string string2, bool bool0, double double0, double double1, double double2, bool bool1, bool bool2, string string3)
            : base(CommonEnums.EDXFSections.STYLE.ToString())
        {
            AcceptedGroupCodes.UnionWith(SupportedGroupCodes);
            AddData(2, string2);
            AddData(3, string3);
            AddData(40, double0);
            AddData(41, double1);
            AddData(42, double0);
            AddData(50, double2);
            short num = 0;
            if (bool0)
            {
                num++;
            }
            AddData(70, num);
            short num2 = 0;
            if (bool1)
            {
                num2 += 2;
            }
            if (bool2)
            {
                num2 += 4;
            }
            AddData(71, num2);
        }
    }
}
