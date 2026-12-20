using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text;

[CompilerGenerated]
internal sealed class Class2616<_003Clayer_003Ej__TPar, _003Cdrawobject_003Ej__TPar>
{
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private readonly _003Clayer_003Ej__TPar gparam_0;

    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private readonly _003Cdrawobject_003Ej__TPar gparam_1;

    public _003Clayer_003Ej__TPar layer => gparam_0;

    public _003Cdrawobject_003Ej__TPar drawobject => gparam_1;

    [DebuggerHidden]
    public Class2616(_003Clayer_003Ej__TPar gparam_2, _003Cdrawobject_003Ej__TPar gparam_3)
    {
        gparam_0 = gparam_2;
        gparam_1 = gparam_3;
    }

    [DebuggerHidden]
    public override string ToString()
    {
        StringBuilder stringBuilder = new();
        stringBuilder.Append("{ layer = ");
        stringBuilder.Append(gparam_0);
        stringBuilder.Append(", drawobject = ");
        stringBuilder.Append(gparam_1);
        stringBuilder.Append(" }");
        return stringBuilder.ToString();
    }

    [DebuggerHidden]
    public override bool Equals(object value)
    {
        if (value is Class2616<_003Clayer_003Ej__TPar, _003Cdrawobject_003Ej__TPar> @class && EqualityComparer<_003Clayer_003Ej__TPar>.Default.Equals(gparam_0, @class.gparam_0))
        {
            return EqualityComparer<_003Cdrawobject_003Ej__TPar>.Default.Equals(gparam_1, @class.gparam_1);
        }
        return false;
    }

    [DebuggerHidden]
    public override int GetHashCode()
    {
        int num = -610271371 + EqualityComparer<_003Clayer_003Ej__TPar>.Default.GetHashCode(gparam_0);
        return -1521134295 * num + EqualityComparer<_003Cdrawobject_003Ej__TPar>.Default.GetHashCode(gparam_1);
    }
}
