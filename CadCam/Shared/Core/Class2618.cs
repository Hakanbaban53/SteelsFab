using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text;

[CompilerGenerated]
internal sealed class Class2618<_003CBottomAngle_003Ej__TPar, _003CBottomHeight_003Ej__TPar, _003CAngles_003Ej__TPar>
{
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private readonly _003CBottomAngle_003Ej__TPar gparam_0;

    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private readonly _003CBottomHeight_003Ej__TPar gparam_1;

    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private readonly _003CAngles_003Ej__TPar gparam_2;

    public _003CBottomAngle_003Ej__TPar BottomAngle => gparam_0;

    public _003CBottomHeight_003Ej__TPar BottomHeight => gparam_1;

    public _003CAngles_003Ej__TPar Angles => gparam_2;

    [DebuggerHidden]
    public Class2618(_003CBottomAngle_003Ej__TPar gparam_3, _003CBottomHeight_003Ej__TPar gparam_4, _003CAngles_003Ej__TPar gparam_5)
    {
        gparam_0 = gparam_3;
        gparam_1 = gparam_4;
        gparam_2 = gparam_5;
    }

    [DebuggerHidden]
    public override string ToString()
    {
        StringBuilder stringBuilder = new();
        stringBuilder.Append("{ BottomAngle = ");
        stringBuilder.Append(gparam_0);
        stringBuilder.Append(", BottomHeight = ");
        stringBuilder.Append(gparam_1);
        stringBuilder.Append(", Angles = ");
        stringBuilder.Append(gparam_2);
        stringBuilder.Append(" }");
        return stringBuilder.ToString();
    }

    [DebuggerHidden]
    public override bool Equals(object value)
    {
        if (value is Class2618<_003CBottomAngle_003Ej__TPar, _003CBottomHeight_003Ej__TPar, _003CAngles_003Ej__TPar> @class && EqualityComparer<_003CBottomAngle_003Ej__TPar>.Default.Equals(gparam_0, @class.gparam_0) && EqualityComparer<_003CBottomHeight_003Ej__TPar>.Default.Equals(gparam_1, @class.gparam_1))
        {
            return EqualityComparer<_003CAngles_003Ej__TPar>.Default.Equals(gparam_2, @class.gparam_2);
        }
        return false;
    }

    [DebuggerHidden]
    public override int GetHashCode()
    {
        int num = 1115683384 + EqualityComparer<_003CBottomAngle_003Ej__TPar>.Default.GetHashCode(gparam_0);
        num = -1521134295 * num + EqualityComparer<_003CBottomHeight_003Ej__TPar>.Default.GetHashCode(gparam_1);
        return -1521134295 * num + EqualityComparer<_003CAngles_003Ej__TPar>.Default.GetHashCode(gparam_2);
    }
}
