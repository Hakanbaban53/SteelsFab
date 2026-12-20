using System.Collections.Generic;
using System.Runtime.CompilerServices;

internal static class Class1191
{
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static T smethod_0<T>(this Stack<T> stack_0)
    {
        return stack_0.Count != 0 ? stack_0.Pop() : default;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static T smethod_1<T>(this Stack<T> stack_0)
    {
        return stack_0.Count != 0 ? stack_0.Peek() : default;
    }
}
