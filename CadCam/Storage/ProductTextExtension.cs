using System;
using System.Windows.Markup;
using SteelsCAM.Data;

namespace SteelsCAM.CadCam;

[MarkupExtensionReturnType(typeof(string))]
public sealed class ProductTextExtension : MarkupExtension
{
    public string Text { get; set; } = "%PRODUCT%";

    public override object ProvideValue(IServiceProvider serviceProvider) => Text.Replace("%PRODUCT%", ProductIdentity.Name);
}
