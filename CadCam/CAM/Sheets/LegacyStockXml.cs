using System;
using System.IO;
using System.Linq;
using System.Xml;
using System.Xml.Linq;

namespace SteelsFab.CadCam.CAM.Sheets
{
    /// <summary>Explicit reader for the former XmlSerializer stock contract; no runtime code generation.</summary>
    internal static class LegacyStockXml
    {
        internal static StockFile Read(string path)
        {
            try
            {
                using XmlReader reader = XmlReader.Create(path, new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null });
                XElement root = XDocument.Load(reader).Root ?? throw new InvalidDataException("Missing stock root.");
                if (root.Name != "StockManager" || root.Elements().Count() != 1 || root.Element("StockSheetInfos") is not { } sheets)
                {
                    throw new InvalidDataException("Invalid stock document structure.");
                }
                string[] containers = ["StockManager", "StockSheetInfos", "StockSheetInfo", "UsedPortionInfo", "UsedSheetPoints", "ArrayOfUnitPoint", "UnitPoint", "RemainingSheetBoundingBox", "Location", "Size", "RemnantMarkingTexts", "RemnantTextMarkInfo", "TextInputParameter"];
                foreach (XElement element in root.DescendantsAndSelf())
                {
                    if ((element.HasElements || containers.Contains(element.Name.LocalName)) &&
                        element.Nodes().OfType<XText>().Any(text => !string.IsNullOrWhiteSpace(text.Value)))
                    {
                        throw new InvalidDataException("Unexpected text in a stock container.");
                    }
                    if (element.Name.LocalName is "StockManager" or "StockSheetInfos" or "UsedSheetPoints" or "ArrayOfUnitPoint" or "RemnantMarkingTexts" &&
                        element.Attribute(XName.Get("nil", "http://www.w3.org/2001/XMLSchema-instance")) != null)
                    {
                        throw new InvalidDataException("Invalid null stock container.");
                    }
                }
                StockFile file = new() { Version = 1, StockSheetInfos = [] };
                foreach (XElement sheet in sheets.Elements())
                {
                    if (sheet.Name != "StockSheetInfo")
                    {
                        throw new InvalidDataException("Unknown stock sheet element.");
                    }
                    string? type = (string?)sheet.Attribute(XName.Get("type", "http://www.w3.org/2001/XMLSchema-instance"));
                    file.StockSheetInfos.Add(type switch
                    {
                        null or "StockSheetInfo" => ReadStockFileSheet(sheet),
                        "StockUsedSheetInfo" => ReadStockFileUsedSheet(sheet),
                        _ => throw new InvalidDataException("Unknown stock sheet type.")
                    });
                }
                return file;
            }
            catch (Exception exception) when (exception is XmlException or FormatException or OverflowException or ArgumentException or InvalidDataException)
            {
                throw new InvalidDataException($"Cannot migrate stock file '{path}'. The XML was not reset or overwritten.", exception);
            }
        }

        private static string? Text(XElement element)
        {
            return element.HasElements
                ? throw new InvalidDataException("Unexpected nested stock value.")
                : (string?)element.Attribute(XName.Get("nil", "http://www.w3.org/2001/XMLSchema-instance")) == "true" ? null : element.Value;
        }

        private static StockFileSheet ReadStockFileSheet(XElement element)
        {
            StockFileSheet value = new();
            System.Collections.Generic.HashSet<string> seen = [];
            foreach (XElement child in element.Elements())
            {
                if (child.Name.NamespaceName.Length != 0 || !seen.Add(child.Name.LocalName))
                {
                    throw new InvalidDataException("Unknown namespace or duplicate stock field.");
                }
                switch (child.Name.LocalName)
                {
                    case "StockSheetInfoId":
                        value.StockSheetInfoId = XmlConvert.ToInt32(Text(child)!);
                        break;
                    case "Code":
                        value.Code = Text(child);
                        break;
                    case "MachineId":
                        value.MachineId = XmlConvert.ToInt32(Text(child)!);
                        break;
                    case "MachineName":
                        value.MachineName = Text(child);
                        break;
                    case "MaterialId":
                        value.MaterialId = XmlConvert.ToInt32(Text(child)!);
                        break;
                    case "MaterialName":
                        value.MaterialName = Text(child);
                        break;
                    case "MaterialThicknessId":
                        value.MaterialThicknessId = XmlConvert.ToInt32(Text(child)!);
                        break;
                    case "MaterialThickness":
                        value.MaterialThickness = XmlConvert.ToDouble(Text(child)!);
                        break;
                    case "Height":
                        value.Height = XmlConvert.ToDouble(Text(child)!);
                        break;
                    case "Width":
                        value.Width = XmlConvert.ToDouble(Text(child)!);
                        break;
                    case "Quantity":
                        value.Quantity = XmlConvert.ToInt32(Text(child)!);
                        break;
                    case "UserData":
                        value.UserData = Text(child);
                        break;
                    case "IsBlocked":
                        value.IsBlocked = XmlConvert.ToBoolean(Text(child)!);
                        break;
                    case "Cost":
                        value.Cost = XmlConvert.ToDouble(Text(child)!);
                        break;
                    case "Date":
                        value.Date = XmlConvert.ToDateTime(Text(child)!, XmlDateTimeSerializationMode.RoundtripKind);
                        break;
                    case "MeasurementUnit":
                        value.MeasurementUnit = Text(child);
                        break;
                    default:
                        throw new InvalidDataException($"Unknown stock field '{child.Name}'.");
                }
            }
            return !seen.Contains("StockSheetInfoId") || !seen.Contains("MachineId") || !seen.Contains("MaterialId") || !seen.Contains("MaterialThicknessId") || !seen.Contains("MaterialThickness") || !seen.Contains("Height") || !seen.Contains("Width") || !seen.Contains("Quantity") || !seen.Contains("IsBlocked") || !seen.Contains("Cost") || !seen.Contains("Date")
                ? throw new InvalidDataException("Missing stock value.")
                : value;
        }

        private static StockFileUsedSheet ReadStockFileUsedSheet(XElement element)
        {
            StockFileUsedSheet value = new();
            System.Collections.Generic.HashSet<string> seen = [];
            foreach (XElement child in element.Elements())
            {
                if (child.Name.NamespaceName.Length != 0 || !seen.Add(child.Name.LocalName))
                {
                    throw new InvalidDataException("Unknown namespace or duplicate stock field.");
                }
                switch (child.Name.LocalName)
                {
                    case "StockSheetInfoId":
                        value.StockSheetInfoId = XmlConvert.ToInt32(Text(child)!);
                        break;
                    case "Code":
                        value.Code = Text(child);
                        break;
                    case "MachineId":
                        value.MachineId = XmlConvert.ToInt32(Text(child)!);
                        break;
                    case "MachineName":
                        value.MachineName = Text(child);
                        break;
                    case "MaterialId":
                        value.MaterialId = XmlConvert.ToInt32(Text(child)!);
                        break;
                    case "MaterialName":
                        value.MaterialName = Text(child);
                        break;
                    case "MaterialThicknessId":
                        value.MaterialThicknessId = XmlConvert.ToInt32(Text(child)!);
                        break;
                    case "MaterialThickness":
                        value.MaterialThickness = XmlConvert.ToDouble(Text(child)!);
                        break;
                    case "Height":
                        value.Height = XmlConvert.ToDouble(Text(child)!);
                        break;
                    case "Width":
                        value.Width = XmlConvert.ToDouble(Text(child)!);
                        break;
                    case "Quantity":
                        value.Quantity = XmlConvert.ToInt32(Text(child)!);
                        break;
                    case "UserData":
                        value.UserData = Text(child);
                        break;
                    case "IsBlocked":
                        value.IsBlocked = XmlConvert.ToBoolean(Text(child)!);
                        break;
                    case "Cost":
                        value.Cost = XmlConvert.ToDouble(Text(child)!);
                        break;
                    case "Date":
                        value.Date = XmlConvert.ToDateTime(Text(child)!, XmlDateTimeSerializationMode.RoundtripKind);
                        break;
                    case "MeasurementUnit":
                        value.MeasurementUnit = Text(child);
                        break;
                    case "UsedPortionInfo":
                        value.UsedPortionInfo = TextIsNil(child) ? null : ReadStockFilePortion(child);
                        break;
                    case "RemainingSheetWidth":
                        value.RemainingSheetWidth = XmlConvert.ToDouble(Text(child)!);
                        break;
                    case "RemainingSheetHeight":
                        value.RemainingSheetHeight = XmlConvert.ToDouble(Text(child)!);
                        break;
                    case "RemainingSheetBoundingBox":
                        value.RemainingSheetBoundingBox = ReadStockFileRectangle(child);
                        break;
                    case "RemnantMarkingTexts":
                        value.RemnantMarkingTextsSpecified = true;
                        foreach (XElement mark in child.Elements())
                        {
                            if (mark.Name != "RemnantTextMarkInfo") { throw new InvalidDataException("Invalid remnant marking."); }
                            value.RemnantMarkingTexts.Add(ReadStockFileMarkingText(mark));
                        }
                        break;
                    default:
                        throw new InvalidDataException($"Unknown stock field '{child.Name}'.");
                }
            }
            return !seen.Contains("StockSheetInfoId") || !seen.Contains("MachineId") || !seen.Contains("MaterialId") || !seen.Contains("MaterialThicknessId") || !seen.Contains("MaterialThickness") || !seen.Contains("Height") || !seen.Contains("Width") || !seen.Contains("Quantity") || !seen.Contains("IsBlocked") || !seen.Contains("Cost") || !seen.Contains("Date") || !seen.Contains("RemainingSheetWidth") || !seen.Contains("RemainingSheetHeight")
                ? throw new InvalidDataException("Missing stock value.")
                : value;
        }

        private static StockFilePortion ReadStockFilePortion(XElement element)
        {
            StockFilePortion value = new();
            System.Collections.Generic.HashSet<string> seen = [];
            foreach (XElement child in element.Elements())
            {
                if (child.Name.NamespaceName.Length != 0 || !seen.Add(child.Name.LocalName))
                {
                    throw new InvalidDataException("Unknown namespace or duplicate stock field.");
                }
                switch (child.Name.LocalName)
                {
                    case "UsedSheetPoints":
                        foreach (XElement outline in child.Elements())
                        {
                            if (outline.Name != "ArrayOfUnitPoint") { throw new InvalidDataException("Invalid outline."); }
                            System.Collections.ObjectModel.Collection<StockFilePoint> points = [];
                            foreach (XElement point in outline.Elements())
                            {
                                if (point.Name != "UnitPoint") { throw new InvalidDataException("Invalid outline point."); }
                                points.Add(ReadStockFilePoint(point));
                            }
                            value.UsedSheetPoints.Add(points);
                        }
                        break;
                    default:
                        throw new InvalidDataException($"Unknown stock field '{child.Name}'.");
                }
            }
            return value;
        }

        private static StockFilePoint ReadStockFilePoint(XElement element)
        {
            StockFilePoint value = new();
            System.Collections.Generic.HashSet<string> seen = [];
            foreach (XElement child in element.Elements())
            {
                if (child.Name.NamespaceName.Length != 0 || !seen.Add(child.Name.LocalName))
                {
                    throw new InvalidDataException("Unknown namespace or duplicate stock field.");
                }
                switch (child.Name.LocalName)
                {
                    case "X":
                        value.X = XmlConvert.ToDouble(Text(child)!);
                        break;
                    case "Y":
                        value.Y = XmlConvert.ToDouble(Text(child)!);
                        break;
                    case "XWhole":
                        value.XWhole = XmlConvert.ToDouble(Text(child)!);
                        break;
                    case "YWhole":
                        value.YWhole = XmlConvert.ToDouble(Text(child)!);
                        break;
                    default:
                        throw new InvalidDataException($"Unknown stock field '{child.Name}'.");
                }
            }
            return !seen.Contains("X") || !seen.Contains("Y") || !seen.Contains("XWhole") || !seen.Contains("YWhole")
                ? throw new InvalidDataException("Missing stock value.")
                : value;
        }

        private static StockFileRectangle ReadStockFileRectangle(XElement element)
        {
            StockFileRectangle value = new();
            System.Collections.Generic.HashSet<string> seen = [];
            foreach (XElement child in element.Elements())
            {
                if (child.Name.NamespaceName.Length != 0 || !seen.Add(child.Name.LocalName))
                {
                    throw new InvalidDataException("Unknown namespace or duplicate stock field.");
                }
                switch (child.Name.LocalName)
                {
                    case "ID":
                        value.ID = XmlConvert.ToInt32(Text(child)!);
                        break;
                    case "X":
                        value.X = XmlConvert.ToDouble(Text(child)!);
                        break;
                    case "Y":
                        value.Y = XmlConvert.ToDouble(Text(child)!);
                        break;
                    case "Width":
                        value.Width = XmlConvert.ToDouble(Text(child)!);
                        break;
                    case "Height":
                        value.Height = XmlConvert.ToDouble(Text(child)!);
                        break;
                    case "Location":
                        value.Location = ReadStockFileCorner(child);
                        break;
                    case "Size":
                        value.Size = ReadStockFileExtent(child);
                        break;
                    default:
                        throw new InvalidDataException($"Unknown stock field '{child.Name}'.");
                }
            }
            return !seen.Contains("ID") || !seen.Contains("X") || !seen.Contains("Y") || !seen.Contains("Width") || !seen.Contains("Height")
                ? throw new InvalidDataException("Missing stock value.")
                : value;
        }

        private static StockFileCorner ReadStockFileCorner(XElement element)
        {
            StockFileCorner value = new();
            System.Collections.Generic.HashSet<string> seen = [];
            foreach (XElement child in element.Elements())
            {
                if (child.Name.NamespaceName.Length != 0 || !seen.Add(child.Name.LocalName))
                {
                    throw new InvalidDataException("Unknown namespace or duplicate stock field.");
                }
                switch (child.Name.LocalName)
                {
                    case "X":
                        value.X = XmlConvert.ToDouble(Text(child)!);
                        break;
                    case "Y":
                        value.Y = XmlConvert.ToDouble(Text(child)!);
                        break;
                    default:
                        throw new InvalidDataException($"Unknown stock field '{child.Name}'.");
                }
            }
            return !seen.Contains("X") || !seen.Contains("Y") ? throw new InvalidDataException("Missing stock value.") : value;
        }

        private static StockFileExtent ReadStockFileExtent(XElement element)
        {
            StockFileExtent value = new();
            System.Collections.Generic.HashSet<string> seen = [];
            foreach (XElement child in element.Elements())
            {
                if (child.Name.NamespaceName.Length != 0 || !seen.Add(child.Name.LocalName))
                {
                    throw new InvalidDataException("Unknown namespace or duplicate stock field.");
                }
                switch (child.Name.LocalName)
                {
                    case "Width":
                        value.Width = XmlConvert.ToDouble(Text(child)!);
                        break;
                    case "Height":
                        value.Height = XmlConvert.ToDouble(Text(child)!);
                        break;
                    default:
                        throw new InvalidDataException($"Unknown stock field '{child.Name}'.");
                }
            }
            return !seen.Contains("Width") || !seen.Contains("Height") ? throw new InvalidDataException("Missing stock value.") : value;
        }

        private static StockFileMarkingText ReadStockFileMarkingText(XElement element)
        {
            StockFileMarkingText value = new();
            System.Collections.Generic.HashSet<string> seen = [];
            foreach (XElement child in element.Elements())
            {
                if (child.Name.NamespaceName.Length != 0 || !seen.Add(child.Name.LocalName))
                {
                    throw new InvalidDataException("Unknown namespace or duplicate stock field.");
                }
                switch (child.Name.LocalName)
                {
                    case "TextInputParameter":
                        value.TextInputParameter = TextIsNil(child) ? null : ReadStockFileTextInput(child);
                        break;
                    case "Location":
                        value.Location = ReadStockFilePoint(child);
                        break;
                    default:
                        throw new InvalidDataException($"Unknown stock field '{child.Name}'.");
                }
            }
            return value;
        }

        private static StockFileTextInput ReadStockFileTextInput(XElement element)
        {
            StockFileTextInput value = new();
            System.Collections.Generic.HashSet<string> seen = [];
            foreach (XElement child in element.Elements())
            {
                if (child.Name.NamespaceName.Length != 0 || !seen.Add(child.Name.LocalName))
                {
                    throw new InvalidDataException("Unknown namespace or duplicate stock field.");
                }
                switch (child.Name.LocalName)
                {
                    case "Text":
                        value.Text = Text(child);
                        break;
                    case "FontHeight":
                        value.FontHeight = XmlConvert.ToDouble(Text(child)!);
                        break;
                    case "TextWidth":
                        value.TextWidth = XmlConvert.ToDouble(Text(child)!);
                        break;
                    case "SkewAngle":
                        value.SkewAngle = XmlConvert.ToDouble(Text(child)!);
                        break;
                    case "FontAngle":
                        value.FontAngle = XmlConvert.ToDouble(Text(child)!);
                        break;
                    case "VectorTextType":
                        value.VectorTextType = Text(child);
                        break;
                    case "Units":
                        value.Units = Text(child);
                        break;
                    default:
                        throw new InvalidDataException($"Unknown stock field '{child.Name}'.");
                }
            }
            return !seen.Contains("FontHeight") || !seen.Contains("TextWidth") || !seen.Contains("SkewAngle") || !seen.Contains("FontAngle")
                ? throw new InvalidDataException("Missing stock value.")
                : value;
        }
        private static bool TextIsNil(XElement element)
        {
            return (string?)element.Attribute(XName.Get("nil", "http://www.w3.org/2001/XMLSchema-instance")) == "true";
        }
    }
}
