using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text;

[CompilerGenerated]
[method: DebuggerHidden]
internal sealed class Class2619<_003CTopAngle_003Ej__TPar, _003CTopHeight_003Ej__TPar>(_003CTopAngle_003Ej__TPar gparam_2, _003CTopHeight_003Ej__TPar gparam_3)
{
    [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
    public _003CTopAngle_003Ej__TPar TopAngle { get; } = gparam_2;

    [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
    public _003CTopHeight_003Ej__TPar TopHeight { get; } = gparam_3;

    [DebuggerHidden]
    public override string ToString()
    {
        StringBuilder stringBuilder = new();
        _ = stringBuilder.Append("{ TopAngle = ");
        _ = stringBuilder.Append(TopAngle);
        _ = stringBuilder.Append(", TopHeight = ");
        _ = stringBuilder.Append(TopHeight);
        _ = stringBuilder.Append(" }");
        return stringBuilder.ToString();
    }

    [DebuggerHidden]
    public override bool Equals(object? value)
    {
        return value is Class2619<_003CTopAngle_003Ej__TPar, _003CTopHeight_003Ej__TPar> @class && EqualityComparer<_003CTopAngle_003Ej__TPar>.Default.Equals(TopAngle, @class.TopAngle) && EqualityComparer<_003CTopHeight_003Ej__TPar>.Default.Equals(TopHeight, @class.TopHeight);
    }

    [DebuggerHidden]
    public override int GetHashCode()
    {
        int num = 1673103434 + EqualityComparer<_003CTopAngle_003Ej__TPar>.Default.GetHashCode(TopAngle);
        return (-1521134295 * num) + EqualityComparer<_003CTopHeight_003Ej__TPar>.Default.GetHashCode(TopHeight);
    }
}
