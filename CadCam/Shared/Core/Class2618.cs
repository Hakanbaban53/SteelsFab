using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text;

[CompilerGenerated]
[method: DebuggerHidden]
internal sealed class Class2618<_003CBottomAngle_003Ej__TPar, _003CBottomHeight_003Ej__TPar, _003CAngles_003Ej__TPar>(_003CBottomAngle_003Ej__TPar gparam_3, _003CBottomHeight_003Ej__TPar gparam_4, _003CAngles_003Ej__TPar gparam_5)
{
    [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
    public _003CBottomAngle_003Ej__TPar BottomAngle { get; } = gparam_3;

    [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
    public _003CBottomHeight_003Ej__TPar BottomHeight { get; } = gparam_4;

    [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
    public _003CAngles_003Ej__TPar Angles { get; } = gparam_5;

    [DebuggerHidden]
    public override string ToString()
    {
        StringBuilder stringBuilder = new();
        _ = stringBuilder.Append("{ BottomAngle = ");
        _ = stringBuilder.Append(BottomAngle);
        _ = stringBuilder.Append(", BottomHeight = ");
        _ = stringBuilder.Append(BottomHeight);
        _ = stringBuilder.Append(", Angles = ");
        _ = stringBuilder.Append(Angles);
        _ = stringBuilder.Append(" }");
        return stringBuilder.ToString();
    }

    [DebuggerHidden]
    public override bool Equals(object? value)
    {
        return value is Class2618<_003CBottomAngle_003Ej__TPar, _003CBottomHeight_003Ej__TPar, _003CAngles_003Ej__TPar> @class && EqualityComparer<_003CBottomAngle_003Ej__TPar>.Default.Equals(BottomAngle, @class.BottomAngle) && EqualityComparer<_003CBottomHeight_003Ej__TPar>.Default.Equals(BottomHeight, @class.BottomHeight) && EqualityComparer<_003CAngles_003Ej__TPar>.Default.Equals(Angles, @class.Angles);
    }

    [DebuggerHidden]
    public override int GetHashCode()
    {
        int num = 1115683384 + EqualityComparer<_003CBottomAngle_003Ej__TPar>.Default.GetHashCode(BottomAngle);
        num = (-1521134295 * num) + EqualityComparer<_003CBottomHeight_003Ej__TPar>.Default.GetHashCode(BottomHeight);
        return (-1521134295 * num) + EqualityComparer<_003CAngles_003Ej__TPar>.Default.GetHashCode(Angles);
    }
}
