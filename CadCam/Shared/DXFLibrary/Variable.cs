namespace SteelsCAM.CadCam.Shared.DXFLibrary
{
    public class Variable : Element
    {
        private static readonly int[] SupportedGroupCodes = [10, 20, 30, 70];

        public string VarName => (string)GetGroupAt(0).data;

        public object Value => GetGroupAt(1).data;

        public Variable(string string2, int int0, object object0)
        {
            AcceptedGroupCodes.UnionWith(SupportedGroupCodes);
            _ = GroupValues.Add(new Data(9, string2));
            _ = GroupValues.Add(new Data(int0, object0));
        }
    }
}
