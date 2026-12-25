using System;

[AttributeUsage(AttributeTargets.Property, Inherited = false, AllowMultiple = false)]
internal sealed class PropertyOrderAttribute : Attribute
{
    public int Order { get; }

    public PropertyOrderAttribute(int order)
    {
        if (order < 0)
        {
            throw new ArgumentException("Invalid argument Order");
        }
        Order = order;
    }
}
