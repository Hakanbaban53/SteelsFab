using System;
using System.ComponentModel;
using System.Globalization;
using System.Reflection;

internal class DescriptionEnumConverter(Type type_1) : EnumConverter(type_1)
{
    private readonly Type type_0 = type_1;

    public override bool CanConvertTo(ITypeDescriptorContext? context, Type? destType)
    {
        return destType == typeof(string);
    }

    public override object? ConvertTo(ITypeDescriptorContext? context, CultureInfo? culture, object? value, Type destType)
    {
        if (value == null)
        {
            return base.ConvertTo(context, culture, value, destType);
        }

        string? name = Enum.GetName(type_0, value);
        DescriptionAttribute? description = name == null ? null : type_0.GetField(name)?.GetCustomAttribute<DescriptionAttribute>();
        return description?.Description ?? value.ToString();
    }

    public override bool CanConvertFrom(ITypeDescriptorContext? context, Type srcType)
    {
        return srcType == typeof(string);
    }

    public override object ConvertFrom(ITypeDescriptorContext? context, CultureInfo? culture, object value)
    {
        FieldInfo[] fields = type_0.GetFields();
        int num = 0;
        FieldInfo fieldInfo;
        while (true)
        {
            if (num < fields.Length)
            {
                fieldInfo = fields[num];
                DescriptionAttribute? descriptionAttribute = (DescriptionAttribute?)Attribute.GetCustomAttribute(fieldInfo, typeof(DescriptionAttribute));
                if (descriptionAttribute != null && (string)value == descriptionAttribute.Description)
                {
                    break;
                }
                num++;
                continue;
            }
            return Enum.Parse(type_0, (string)value);
        }
        return Enum.Parse(type_0, fieldInfo.Name);
    }
}
