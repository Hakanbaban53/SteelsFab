using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text;

[CompilerGenerated]
[method: DebuggerHidden]
internal sealed class Class2616<_003Clayer_003Ej__TPar, _003Cdrawobject_003Ej__TPar>(_003Clayer_003Ej__TPar gparam_2, _003Cdrawobject_003Ej__TPar gparam_3)
{
    [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
    public _003Clayer_003Ej__TPar layer { get; } = gparam_2;

    [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
    public _003Cdrawobject_003Ej__TPar drawobject { get; } = gparam_3;

    [DebuggerHidden]
    public override string ToString()
    {
        StringBuilder stringBuilder = new();
        _ = stringBuilder.Append("{ layer = ");
        _ = stringBuilder.Append(layer);
        _ = stringBuilder.Append(", drawobject = ");
        _ = stringBuilder.Append(drawobject);
        _ = stringBuilder.Append(" }");
        return stringBuilder.ToString();
    }

    [DebuggerHidden]
    public override bool Equals(object? value)
    {
        return value is Class2616<_003Clayer_003Ej__TPar, _003Cdrawobject_003Ej__TPar> @class && EqualityComparer<_003Clayer_003Ej__TPar>.Default.Equals(layer, @class.layer) && EqualityComparer<_003Cdrawobject_003Ej__TPar>.Default.Equals(drawobject, @class.drawobject);
    }

    [DebuggerHidden]
    public override int GetHashCode()
    {
        int num = -610271371 + EqualityComparer<_003Clayer_003Ej__TPar>.Default.GetHashCode(layer);
        return (-1521134295 * num) + EqualityComparer<_003Cdrawobject_003Ej__TPar>.Default.GetHashCode(drawobject);
    }
}
