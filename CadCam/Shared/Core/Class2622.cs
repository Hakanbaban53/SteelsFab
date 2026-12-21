using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text;

[CompilerGenerated]
[method: DebuggerHidden]
internal sealed class Class2622<_003CTopAngle_003Ej__TPar, _003CTopHeight_003Ej__TPar, _003CBottomAngle_003Ej__TPar, _003CBottomHeight_003Ej__TPar, _003CAngles_003Ej__TPar>(_003CTopAngle_003Ej__TPar gparam_5, _003CTopHeight_003Ej__TPar gparam_6, _003CBottomAngle_003Ej__TPar gparam_7, _003CBottomHeight_003Ej__TPar gparam_8, _003CAngles_003Ej__TPar gparam_9)
{
    [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
    public _003CTopAngle_003Ej__TPar TopAngle { get; } = gparam_5;

    [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
    public _003CTopHeight_003Ej__TPar TopHeight { get; } = gparam_6;

    [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
    public _003CBottomAngle_003Ej__TPar BottomAngle { get; } = gparam_7;

    [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
    public _003CBottomHeight_003Ej__TPar BottomHeight { get; } = gparam_8;

    [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
    public _003CAngles_003Ej__TPar Angles { get; } = gparam_9;

    [DebuggerHidden]
    public override string ToString()
    {
        StringBuilder stringBuilder = new();
        _ = stringBuilder.Append("{ TopAngle = ");
        _ = stringBuilder.Append(TopAngle);
        _ = stringBuilder.Append(", TopHeight = ");
        _ = stringBuilder.Append(TopHeight);
        _ = stringBuilder.Append(", BottomAngle = ");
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
        return value is Class2622<_003CTopAngle_003Ej__TPar, _003CTopHeight_003Ej__TPar, _003CBottomAngle_003Ej__TPar, _003CBottomHeight_003Ej__TPar, _003CAngles_003Ej__TPar> @class && EqualityComparer<_003CTopAngle_003Ej__TPar>.Default.Equals(TopAngle, @class.TopAngle) && EqualityComparer<_003CTopHeight_003Ej__TPar>.Default.Equals(TopHeight, @class.TopHeight) && EqualityComparer<_003CBottomAngle_003Ej__TPar>.Default.Equals(BottomAngle, @class.BottomAngle) && EqualityComparer<_003CBottomHeight_003Ej__TPar>.Default.Equals(BottomHeight, @class.BottomHeight) && EqualityComparer<_003CAngles_003Ej__TPar>.Default.Equals(Angles, @class.Angles);
    }

    [DebuggerHidden]
    public override int GetHashCode()
    {
        int num = 1270164146 + EqualityComparer<_003CTopAngle_003Ej__TPar>.Default.GetHashCode(TopAngle);
        num = (-1521134295 * num) + EqualityComparer<_003CTopHeight_003Ej__TPar>.Default.GetHashCode(TopHeight);
        num = (-1521134295 * num) + EqualityComparer<_003CBottomAngle_003Ej__TPar>.Default.GetHashCode(BottomAngle);
        num = (-1521134295 * num) + EqualityComparer<_003CBottomHeight_003Ej__TPar>.Default.GetHashCode(BottomHeight);
        return (-1521134295 * num) + EqualityComparer<_003CAngles_003Ej__TPar>.Default.GetHashCode(Angles);
    }
}
