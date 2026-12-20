using System;
using System.ComponentModel;
using System.Globalization;
using System.Threading;
using SteelsCAM.DrawingGeometry;

internal class Class2123 : ExpandableObjectConverter
{
    public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
    {
        if (destinationType == typeof(PointF))
        {
            return true;
        }
        return base.CanConvertTo(context, destinationType);
    }

    public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
    {
        return base.ConvertTo(context, Thread.CurrentThread.CurrentUICulture, value, destinationType);
    }
}
