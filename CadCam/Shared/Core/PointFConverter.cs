using SteelsFab.CadCam.Shared.Graphics.Geometry;
using System;
using System.ComponentModel;
using System.Globalization;
using System.Threading;

internal class PointFConverter : ExpandableObjectConverter
{
    public override bool CanConvertTo(ITypeDescriptorContext? context, Type? destinationType)
    {
        return destinationType == typeof(PointF) || base.CanConvertTo(context, destinationType);
    }

    public override object? ConvertTo(ITypeDescriptorContext? context, CultureInfo? culture, object? value, Type destinationType)
    {
        return base.ConvertTo(context, Thread.CurrentThread.CurrentUICulture, value, destinationType);
    }
}
