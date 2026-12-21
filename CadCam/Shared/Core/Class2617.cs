using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text;

[CompilerGenerated]
[method: DebuggerHidden]
internal sealed class Class2617<_003CBottomAngle_003Ej__TPar, _003CBottomHeight_003Ej__TPar>(_003CBottomAngle_003Ej__TPar gparam_2, _003CBottomHeight_003Ej__TPar gparam_3)
{
    [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
    public _003CBottomAngle_003Ej__TPar BottomAngle { get; } = gparam_2;

    [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
    public _003CBottomHeight_003Ej__TPar BottomHeight { get; } = gparam_3;

    [DebuggerHidden]
    public override string ToString()
    {
        StringBuilder stringBuilder = new();
        _ = stringBuilder.Append("{ BottomAngle = ");
        _ = stringBuilder.Append(BottomAngle);
        _ = stringBuilder.Append(", BottomHeight = ");
        _ = stringBuilder.Append(BottomHeight);
        _ = stringBuilder.Append(" }");
        return stringBuilder.ToString();
    }

    [DebuggerHidden]
    public override bool Equals(object? value)
    {
        return value is Class2617<_003CBottomAngle_003Ej__TPar, _003CBottomHeight_003Ej__TPar> @class && EqualityComparer<_003CBottomAngle_003Ej__TPar>.Default.Equals(BottomAngle, @class.BottomAngle) && EqualityComparer<_003CBottomHeight_003Ej__TPar>.Default.Equals(BottomHeight, @class.BottomHeight);
    }

    [DebuggerHidden]
    public override int GetHashCode()
    {
        int num = -225611727 + EqualityComparer<_003CBottomAngle_003Ej__TPar>.Default.GetHashCode(BottomAngle);
        return (-1521134295 * num) + EqualityComparer<_003CBottomHeight_003Ej__TPar>.Default.GetHashCode(BottomHeight);
    }
}
