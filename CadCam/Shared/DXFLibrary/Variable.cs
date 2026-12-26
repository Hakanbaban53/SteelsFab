namespace SteelsFab.CadCam.Shared.DXFLibrary
{
    internal class Variable : Element
    {
        private static readonly int[] SupportedGroupCodes = [10, 20, 30, 70];

        public string VarName => (string)GetGroupAt(0).Value;

        public object Value => GetGroupAt(1).Value;

        public Variable(string currentLine, int code, object object0)
        {
            AcceptedGroupCodes.UnionWith(SupportedGroupCodes);
            _ = GroupValues.Add(new DxfGroup(9, currentLine));
            _ = GroupValues.Add(new DxfGroup(code, object0));
        }
    }
}
