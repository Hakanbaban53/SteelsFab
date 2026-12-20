namespace DXFLibrary
{
    public class Variable : Element
    {
        public string VarName => (string)((Data)data[0]).data;

        public object Value => ((Data)data[1]).data;

        public Variable(string string_2, int int_0, object object_0)
        {
            dataAcceptanceList.AddRange(new int[4] { 10, 20, 30, 70 });
            _ = data.Add(new Data(9, string_2));
            _ = data.Add(new Data(int_0, object_0));
        }
    }
}
