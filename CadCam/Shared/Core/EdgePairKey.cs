internal class EdgePairKey
{
    public string String_0 { get; private set; }

    public string String_1 { get; private set; }

    public bool Boolean_0 { get; private set; }

    public EdgePairKey(string string_2)
    {
        String_0 = String_1 = string_2;
        Boolean_0 = false;
    }

    public EdgePairKey(string string_2, string string_3)
    {
        String_0 = string_2;
        String_1 = string_3;
        Boolean_0 = true;
    }
}
