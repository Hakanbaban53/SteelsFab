using System;

[AttributeUsage(AttributeTargets.Property, Inherited = false, AllowMultiple = false)]
internal sealed class Attribute0 : Attribute
{
    private readonly int int_0;

    public int Int32_0 => int_0;

    public Attribute0(int int_1)
    {
        if (int_1 < 0)
        {
            throw new ArgumentException("Invalid argument Order");
        }
        int_0 = int_1;
    }
}
