using System;
using System.ComponentModel;
using System.Globalization;
using System.Reflection;

internal class Class775 : EnumConverter
{
    private Type type_0;

    public Class775(Type type_1)
        : base(type_1)
    {
        type_0 = type_1;
    }

    public override bool CanConvertTo(ITypeDescriptorContext context, Type destType)
    {
        return destType == typeof(string);
    }

    public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destType)
    {
        FieldInfo field = type_0.GetField(Enum.GetName(type_0, value));
        DescriptionAttribute descriptionAttribute = (DescriptionAttribute)Attribute.GetCustomAttribute(field, typeof(DescriptionAttribute));
        if (descriptionAttribute != null)
        {
            return descriptionAttribute.Description;
        }
        return value.ToString();
    }

    public override bool CanConvertFrom(ITypeDescriptorContext context, Type srcType)
    {
        return srcType == typeof(string);
    }

    public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
    {
        FieldInfo[] fields = type_0.GetFields();
        int num = 0;
        FieldInfo fieldInfo;
        while (true)
        {
            if (num < fields.Length)
            {
                fieldInfo = fields[num];
                DescriptionAttribute descriptionAttribute = (DescriptionAttribute)Attribute.GetCustomAttribute(fieldInfo, typeof(DescriptionAttribute));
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
