namespace SteelsCAM.CadCam.Shared.DXFLibrary
{
    public class TableEntry : Element
    {
        private static readonly int[] SupportedGroupCodes = [0, 5, 70, 80, 105, 102, 330, 360, 100];

        internal TableEntry(string string_2)
        {
            AcceptedGroupCodes.UnionWith(SupportedGroupCodes);
            data_0 = new Data(0, string_2);
        }

        internal TableEntry(string string_2, bool bool_0)
            : base(string_2)
        {
        }
    }
}
