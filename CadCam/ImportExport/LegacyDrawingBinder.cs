using System;
using System.Reflection;
using System.Runtime.Serialization;

namespace SteelsCAM.CadCam;

internal sealed class LegacyDrawingBinder : SerializationBinder
{
	internal static readonly LegacyDrawingBinder Instance = new();

	public override Type BindToType(string assemblyName, string typeName)
	{
		if (new AssemblyName(assemblyName).Name is "System.Drawing" or "System.Drawing.Common")
		{
			return typeName switch
			{
				"System.Drawing.Font" => typeof(LegacyDrawingFont),
				"System.Drawing.FontStyle" => typeof(CadFontStyle),
				"System.Drawing.GraphicsUnit" => typeof(LegacyDrawingFont.Unit),
				_ => null
			};
		}
		return null;
	}
}

[Serializable]
internal sealed class LegacyDrawingFont : ISerializable
{
	internal enum Unit { World, Display, Pixel, Point, Inch, Document, Millimeter }

	internal CadFont Font { get; }
	private readonly Unit unit;

	private LegacyDrawingFont(SerializationInfo info, StreamingContext context)
	{
		Font = new CadFont(info.GetString("Name"), info.GetSingle("Size"),
			(CadFontStyle)info.GetValue("Style", typeof(CadFontStyle)));
		unit = (Unit)info.GetValue("Unit", typeof(Unit));
	}

	public void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		info.AddValue("Name", Font.FamilyName);
		info.AddValue("Size", Font.Size);
		info.AddValue("Style", Font.Style);
		info.AddValue("Unit", unit);
	}
}
