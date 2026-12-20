using System;

[AttributeUsage(AttributeTargets.Property, Inherited = false, AllowMultiple = false)]
internal sealed class Attribute0 : Attribute
{
    public int Int32_0 { get; }

    public Attribute0(int int_1)
    {
        if (int_1 < 0)
        {
            throw new ArgumentException("Invalid argument Order");
        }
        Int32_0 = int_1;
    }

    public int Int_1 { get; }
}
