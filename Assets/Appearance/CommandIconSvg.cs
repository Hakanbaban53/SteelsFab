#nullable enable

using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Xml.Linq;

namespace SteelsCAM.Appearance
{
    internal sealed class CommandIconSvg
    {
        private static readonly XNamespace Svg = "http://www.w3.org/2000/svg";

        internal double[] ViewBox { get; }
        internal Layer[] Layers { get; }

        private CommandIconSvg(XElement root)
        {
            ViewBox = Numbers((string?)root.Attribute("viewBox") ?? throw new InvalidDataException("SVG viewBox is missing"));
            Layers = root.Elements(Svg + "path").Select(path => new Layer(root, path)).ToArray();
        }

        internal static CommandIconSvg Read(Stream stream)
        {
            return new CommandIconSvg(XElement.Load(stream));
        }

        private static double[] Numbers(string text) => text
            .Split(new[] { ' ', ',', '\t', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)
            .Select(value => double.Parse(value, CultureInfo.InvariantCulture)).ToArray();

        internal sealed class Layer
        {
            internal string Path { get; }
            internal bool Fill { get; }
            internal string? FillColor { get; }
            internal string? StrokeColor { get; }
            internal double Width { get; }
            internal double Opacity { get; }
            internal double[]? Transform { get; }
            internal double[] Dashes { get; }
            internal double DashOffset { get; }
            internal string? LineCap { get; }
            internal string? LineJoin { get; }

            internal Layer(XElement root, XElement path)
            {
                string? transform = (string?)path.Attribute("transform");
                string? dash = (string?)path.Attribute("stroke-dasharray");
                Path = ((string?)path.Attribute("fill-rule") == "evenodd" ? "F0 " : "F1 ") + (string?)path.Attribute("d");
                string fill = (string?)path.Attribute("fill") ?? (string?)root.Attribute("fill") ?? "black";
                string? stroke = (string?)path.Attribute("stroke");
                Fill = fill != "none";
                FillColor = fill.StartsWith("#", StringComparison.Ordinal) ? fill : null;
                StrokeColor = stroke?.StartsWith("#", StringComparison.Ordinal) == true ? stroke : null;
                Width = stroke is null or "none" ? 0 : (double?)path.Attribute("stroke-width") ?? 1;
                Opacity = (double?)path.Attribute("opacity") ?? 1;
                Transform = transform == null ? null : Numbers(transform.Substring(7, transform.Length - 8));
                Dashes = dash == null || dash == "none" || Width == 0 ? Array.Empty<double>() :
                    Numbers(dash).Select(length => length / Width).ToArray();
                DashOffset = Width > 0 ? ((double?)path.Attribute("stroke-dashoffset") ?? 0) / Width : 0;
                LineCap = (string?)path.Attribute("stroke-linecap");
                LineJoin = (string?)path.Attribute("stroke-linejoin");
            }
        }
    }
}
