namespace SteelsFab.CadCam.Shared.DXFLibrary
{
    internal class TableEntry : Element
    {
        private static readonly int[] SupportedGroupCodes = [0, 5, 70, 80, 105, 102, 330, 360, 100];

        internal TableEntry(string string_2)
        {
            AcceptedGroupCodes.UnionWith(SupportedGroupCodes);
            StartGroup = new DxfGroup(0, string_2);
        }
    }
}
