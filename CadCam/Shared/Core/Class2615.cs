using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text;

[CompilerGenerated]
[method: DebuggerHidden]
internal sealed class Class2615<_003CoffsetLine_003Ej__TPar, _003CdrawObj_003Ej__TPar>(_003CoffsetLine_003Ej__TPar gparam_2, _003CdrawObj_003Ej__TPar gparam_3)
{
    [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
    public _003CoffsetLine_003Ej__TPar offsetLine { get; } = gparam_2;

    [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
    public _003CdrawObj_003Ej__TPar drawObj { get; } = gparam_3;

    [DebuggerHidden]
    public override string ToString()
    {
        StringBuilder stringBuilder = new();
        _ = stringBuilder.Append("{ offsetLine = ");
        _ = stringBuilder.Append(offsetLine);
        _ = stringBuilder.Append(", drawObj = ");
        _ = stringBuilder.Append(drawObj);
        _ = stringBuilder.Append(" }");
        return stringBuilder.ToString();
    }

    [DebuggerHidden]
    public override bool Equals(object? value)
    {
        return value is Class2615<_003CoffsetLine_003Ej__TPar, _003CdrawObj_003Ej__TPar> @class && EqualityComparer<_003CoffsetLine_003Ej__TPar>.Default.Equals(offsetLine, @class.offsetLine) && EqualityComparer<_003CdrawObj_003Ej__TPar>.Default.Equals(drawObj, @class.drawObj);
    }

    [DebuggerHidden]
    public override int GetHashCode()
    {
        int num = 750302765 + EqualityComparer<_003CoffsetLine_003Ej__TPar>.Default.GetHashCode(offsetLine);
        return (-1521134295 * num) + EqualityComparer<_003CdrawObj_003Ej__TPar>.Default.GetHashCode(drawObj);
    }
}
