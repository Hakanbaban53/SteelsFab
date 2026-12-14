using System;
using System.Windows.Markup;
using SteelsCAM.Localization;

namespace SteelsCAM.CadCam;

[MarkupExtensionReturnType(typeof(string))]
public sealed class LocalizedTextExtension(string key) : MarkupExtension
{
	public override object ProvideValue(IServiceProvider serviceProvider) => LocalizedText.Get(key);
}
