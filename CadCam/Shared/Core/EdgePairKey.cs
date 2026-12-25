using System.Runtime.CompilerServices;

internal class EdgePairKey
{
    [field: CompilerGenerated]
    public string String_0
    {
        [CompilerGenerated]
        get; [CompilerGenerated]
        private set;
    }

    [field: CompilerGenerated]
    public string String_1
    {
        [CompilerGenerated]
        get; [CompilerGenerated]
        private set;
    }

    [field: CompilerGenerated]
    public bool Boolean_0
    {
        [CompilerGenerated]
        get; [CompilerGenerated]
        private set;
    }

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
