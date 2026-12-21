using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text;

[CompilerGenerated]
[method: DebuggerHidden]
internal sealed class Class2613<_003CUniqueID_003Ej__TPar>(_003CUniqueID_003Ej__TPar gparam_1)
{
    [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
    public _003CUniqueID_003Ej__TPar UniqueID { get; } = gparam_1;

    [DebuggerHidden]
    public override string ToString()
    {
        StringBuilder stringBuilder = new();
        _ = stringBuilder.Append("{ UniqueID = ");
        _ = stringBuilder.Append(UniqueID);
        _ = stringBuilder.Append(" }");
        return stringBuilder.ToString();
    }

    [DebuggerHidden]
    public override bool Equals(object? value)
    {
        return value is Class2613<_003CUniqueID_003Ej__TPar> @class && EqualityComparer<_003CUniqueID_003Ej__TPar>.Default.Equals(UniqueID, @class.UniqueID);
    }

    [DebuggerHidden]
    public override int GetHashCode()
    {
        return -1610644892 + EqualityComparer<_003CUniqueID_003Ej__TPar>.Default.GetHashCode(UniqueID);
    }
}
