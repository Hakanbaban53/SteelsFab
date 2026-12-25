namespace SteelsFab.CadCam.Shared.DXFLibrary
{
    internal class Variable : Element
    {
        private static readonly int[] SupportedGroupCodes = [10, 20, 30, 70];

        public string VarName => (string)GetGroupAt(0).Value;

        public object Value => GetGroupAt(1).Value;

        public Variable(string string2, int int0, object object0)
        {
            AcceptedGroupCodes.UnionWith(SupportedGroupCodes);
            _ = GroupValues.Add(new DxfGroup(9, string2));
            _ = GroupValues.Add(new DxfGroup(int0, object0));
        }
    }
}
