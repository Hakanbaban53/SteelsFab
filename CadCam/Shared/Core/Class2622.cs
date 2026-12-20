using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text;

[CompilerGenerated]
internal sealed class Class2622<_003CTopAngle_003Ej__TPar, _003CTopHeight_003Ej__TPar, _003CBottomAngle_003Ej__TPar, _003CBottomHeight_003Ej__TPar, _003CAngles_003Ej__TPar>
{
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private readonly _003CTopAngle_003Ej__TPar gparam_0;

    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private readonly _003CTopHeight_003Ej__TPar gparam_1;

    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private readonly _003CBottomAngle_003Ej__TPar gparam_2;

    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private readonly _003CBottomHeight_003Ej__TPar gparam_3;

    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private readonly _003CAngles_003Ej__TPar gparam_4;

    public _003CTopAngle_003Ej__TPar TopAngle => gparam_0;

    public _003CTopHeight_003Ej__TPar TopHeight => gparam_1;

    public _003CBottomAngle_003Ej__TPar BottomAngle => gparam_2;

    public _003CBottomHeight_003Ej__TPar BottomHeight => gparam_3;

    public _003CAngles_003Ej__TPar Angles => gparam_4;

    [DebuggerHidden]
    public Class2622(_003CTopAngle_003Ej__TPar gparam_5, _003CTopHeight_003Ej__TPar gparam_6, _003CBottomAngle_003Ej__TPar gparam_7, _003CBottomHeight_003Ej__TPar gparam_8, _003CAngles_003Ej__TPar gparam_9)
    {
        gparam_0 = gparam_5;
        gparam_1 = gparam_6;
        gparam_2 = gparam_7;
        gparam_3 = gparam_8;
        gparam_4 = gparam_9;
    }

    [DebuggerHidden]
    public override string ToString()
    {
        StringBuilder stringBuilder = new();
        stringBuilder.Append("{ TopAngle = ");
        stringBuilder.Append(gparam_0);
        stringBuilder.Append(", TopHeight = ");
        stringBuilder.Append(gparam_1);
        stringBuilder.Append(", BottomAngle = ");
        stringBuilder.Append(gparam_2);
        stringBuilder.Append(", BottomHeight = ");
        stringBuilder.Append(gparam_3);
        stringBuilder.Append(", Angles = ");
        stringBuilder.Append(gparam_4);
        stringBuilder.Append(" }");
        return stringBuilder.ToString();
    }

    [DebuggerHidden]
    public override bool Equals(object value)
    {
        if (value is Class2622<_003CTopAngle_003Ej__TPar, _003CTopHeight_003Ej__TPar, _003CBottomAngle_003Ej__TPar, _003CBottomHeight_003Ej__TPar, _003CAngles_003Ej__TPar> @class && EqualityComparer<_003CTopAngle_003Ej__TPar>.Default.Equals(gparam_0, @class.gparam_0) && EqualityComparer<_003CTopHeight_003Ej__TPar>.Default.Equals(gparam_1, @class.gparam_1) && EqualityComparer<_003CBottomAngle_003Ej__TPar>.Default.Equals(gparam_2, @class.gparam_2) && EqualityComparer<_003CBottomHeight_003Ej__TPar>.Default.Equals(gparam_3, @class.gparam_3))
        {
            return EqualityComparer<_003CAngles_003Ej__TPar>.Default.Equals(gparam_4, @class.gparam_4);
        }
        return false;
    }

    [DebuggerHidden]
    public override int GetHashCode()
    {
        int num = 1270164146 + EqualityComparer<_003CTopAngle_003Ej__TPar>.Default.GetHashCode(gparam_0);
        num = -1521134295 * num + EqualityComparer<_003CTopHeight_003Ej__TPar>.Default.GetHashCode(gparam_1);
        num = -1521134295 * num + EqualityComparer<_003CBottomAngle_003Ej__TPar>.Default.GetHashCode(gparam_2);
        num = -1521134295 * num + EqualityComparer<_003CBottomHeight_003Ej__TPar>.Default.GetHashCode(gparam_3);
        return -1521134295 * num + EqualityComparer<_003CAngles_003Ej__TPar>.Default.GetHashCode(gparam_4);
    }
}
