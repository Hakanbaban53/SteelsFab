using System;
using System.Collections.Concurrent;
using System.IO;
using Avalonia.Media;
using PdfSharp.Fonts;

namespace SteelsFab.CadCam.CAM.Reports
{
    internal sealed class PdfReportFontResolver : IFontResolver
    {
        private readonly ConcurrentDictionary<string, byte[]> fontFiles = new();

        public FontResolverInfo? ResolveTypeface(string familyName, bool isBold, bool isItalic)
        {
            if (string.Equals(familyName, "Arial MT", StringComparison.OrdinalIgnoreCase))
            {
                familyName = "Arial";
            }

            FontManager manager = FontManager.Current;
            FontFamily[] candidates = [new(familyName), new("Arial"), new("Liberation Sans"), new("DejaVu Sans"), manager.DefaultFontFamily];
            FontWeight weight = isBold ? FontWeight.Bold : FontWeight.Normal;
            FontStyle style = isItalic ? FontStyle.Italic : FontStyle.Normal;
            foreach (FontFamily family in candidates)
            {
                if (!manager.TryGetGlyphTypeface(new Typeface(family, style, weight), out GlyphTypeface? face) ||
                    // The default family is the last resort and reports its real name, such as Roboto on Android.
                    (family != manager.DefaultFontFamily && !string.Equals(face.FamilyName, family.Name, StringComparison.OrdinalIgnoreCase)) ||
                    !face.PlatformTypeface.TryGetStream(out Stream? stream))
                {
                    continue;
                }

                using (stream)
                using (MemoryStream buffer = new())
                {
                    stream.CopyTo(buffer);
                    byte[] fontFile = buffer.ToArray();
                    // PDFsharp needs a single font face, while the system may return an entire collection.
                    if (fontFile.AsSpan().StartsWith("ttcf"u8))
                    {
                        continue;
                    }
                    string faceName = $"{face.FamilyName}:{face.Weight}:{face.Style}:{face.FontSimulations}";
                    _ = fontFiles.TryAdd(faceName, fontFile);
                    return new FontResolverInfo(faceName,
                        face.FontSimulations.HasFlag(FontSimulations.Bold),
                        face.FontSimulations.HasFlag(FontSimulations.Oblique));
                }
            }
            return null;
        }

        public byte[] GetFont(string faceName)
        {
            return fontFiles[faceName];
        }
    }
}
