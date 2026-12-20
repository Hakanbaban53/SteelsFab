using System.Runtime.CompilerServices;

internal class Class1182
{
    [CompilerGenerated]
    private string string_0;

    [CompilerGenerated]
    private string string_1;

    [CompilerGenerated]
    private bool bool_0;

    public string String_0
    {
        [CompilerGenerated]
        get
        {
            return string_0;
        }
        [CompilerGenerated]
        private set
        {
            string_0 = value;
        }
    }

    public string String_1
    {
        [CompilerGenerated]
        get
        {
            return string_1;
        }
        [CompilerGenerated]
        private set
        {
            string_1 = value;
        }
    }

    public bool Boolean_0
    {
        [CompilerGenerated]
        get
        {
            return bool_0;
        }
        [CompilerGenerated]
        private set
        {
            bool_0 = value;
        }
    }

    public Class1182(string string_2)
    {
        String_0 = String_1 = string_2;
        Boolean_0 = false;
    }

    public Class1182(string string_2, string string_3)
    {
        String_0 = string_2;
        String_1 = string_3;
        Boolean_0 = true;
    }
}
