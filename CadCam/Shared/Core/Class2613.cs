using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text;

[CompilerGenerated]
internal sealed class Class2613<_003CUniqueID_003Ej__TPar>
{
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private readonly _003CUniqueID_003Ej__TPar gparam_0;

    public _003CUniqueID_003Ej__TPar UniqueID => gparam_0;

    [DebuggerHidden]
    public Class2613(_003CUniqueID_003Ej__TPar gparam_1)
    {
        gparam_0 = gparam_1;
    }

    [DebuggerHidden]
    public override string ToString()
    {
        StringBuilder stringBuilder = new();
        stringBuilder.Append("{ UniqueID = ");
        stringBuilder.Append(gparam_0);
        stringBuilder.Append(" }");
        return stringBuilder.ToString();
    }

    [DebuggerHidden]
    public override bool Equals(object value)
    {
        if (value is Class2613<_003CUniqueID_003Ej__TPar> @class)
        {
            return EqualityComparer<_003CUniqueID_003Ej__TPar>.Default.Equals(gparam_0, @class.gparam_0);
        }
        return false;
    }

    [DebuggerHidden]
    public override int GetHashCode()
    {
        return -1610644892 + EqualityComparer<_003CUniqueID_003Ej__TPar>.Default.GetHashCode(gparam_0);
    }
}
