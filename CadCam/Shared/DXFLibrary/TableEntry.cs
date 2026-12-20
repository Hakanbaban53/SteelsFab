namespace DXFLibrary
{
    public class TableEntry : Element
    {
        internal TableEntry(string string_2)
        {
            dataAcceptanceList.AddRange(new int[9] { 0, 5, 70, 80, 105, 102, 330, 360, 100 });
            data_0 = new Data(0, string_2);
        }

        internal TableEntry(string string_2, bool bool_0)
            : base(string_2)
        {
        }
    }
}
