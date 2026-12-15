using System;
using System.Collections.Concurrent;
using System.IO;
using Avalonia.Media;
using PdfSharp.Fonts;

namespace SteelsCAM.CadCam;

internal sealed class PdfReportFontResolver : IFontResolver
{
	private readonly ConcurrentDictionary<string, byte[]> fontFiles = new();

	public FontResolverInfo ResolveTypeface(string familyName, bool isBold, bool isItalic)
	{
		if (string.Equals(familyName, "Arial MT", StringComparison.OrdinalIgnoreCase))
		{
			familyName = "Arial";
		}

		var manager = FontManager.Current;
		FontFamily[] candidates = [new(familyName), new("Arial"), new("Liberation Sans"), new("DejaVu Sans"), manager.DefaultFontFamily];
		var weight = isBold ? FontWeight.Bold : FontWeight.Normal;
		var style = isItalic ? FontStyle.Italic : FontStyle.Normal;
		foreach (var family in candidates)
		{
			if (!manager.TryGetGlyphTypeface(new Typeface(family, style, weight), out var face) ||
				!string.Equals(face.FamilyName, family.Name, StringComparison.OrdinalIgnoreCase) ||
				!face.PlatformTypeface.TryGetStream(out var stream))
			{
				continue;
			}

			using (stream)
			using (var buffer = new MemoryStream())
			{
				stream.CopyTo(buffer);
				var fontFile = buffer.ToArray();
				// PDFsharp needs a single font face, while the system may return an entire collection.
				if (fontFile.AsSpan().StartsWith("ttcf"u8))
				{
					continue;
				}
				var faceName = $"{face.FamilyName}:{face.Weight}:{face.Style}:{face.FontSimulations}";
				fontFiles.TryAdd(faceName, fontFile);
				return new FontResolverInfo(faceName,
					face.FontSimulations.HasFlag(FontSimulations.Bold),
					face.FontSimulations.HasFlag(FontSimulations.Oblique));
			}
		}
		return null;
	}

	public byte[] GetFont(string faceName) => fontFiles[faceName];
}
