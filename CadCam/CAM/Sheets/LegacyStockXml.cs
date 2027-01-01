using System;
using System.Collections.Generic;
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

        /// <summary>The fields of a stock element, checked to be without a namespace, not repeated and complete.</summary>
        private static IEnumerable<XElement> Fields(XElement element, params string[] required)
        {
            HashSet<string> seen = [];
            return element.Elements().Any(child => child.Name.NamespaceName.Length != 0 || !seen.Add(child.Name.LocalName))
                ? throw new InvalidDataException("Unknown namespace or duplicate stock field.")
                : !seen.IsSupersetOf(required) ? throw new InvalidDataException("Missing stock value.") : element.Elements();
        }

        private static StockFileSheet ReadStockFileSheet(XElement element)
        {
            StockFileSheet value = new();
            foreach (XElement child in Fields(element, "StockSheetInfoId", "MachineId", "MaterialId", "MaterialThicknessId", "MaterialThickness", "Height", "Width", "Quantity", "IsBlocked", "Cost", "Date"))
            {
                ReadSheetField(value, child);
            }
            return value;
        }

        private static void ReadSheetField(StockFileSheet value, XElement child)
        {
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

        private static StockFileUsedSheet ReadStockFileUsedSheet(XElement element)
        {
            StockFileUsedSheet value = new();
            foreach (XElement child in Fields(element, "StockSheetInfoId", "MachineId", "MaterialId", "MaterialThicknessId", "MaterialThickness", "Height", "Width", "Quantity", "IsBlocked", "Cost", "Date", "RemainingSheetWidth", "RemainingSheetHeight"))
            {
                switch (child.Name.LocalName)
                {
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
                        ReadSheetField(value, child);
                        break;
                }
            }
            return value;
        }

        private static StockFilePortion ReadStockFilePortion(XElement element)
        {
            StockFilePortion value = new();
            foreach (XElement child in Fields(element))
            {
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
            foreach (XElement child in Fields(element, "X", "Y", "XWhole", "YWhole"))
            {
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
            return value;
        }

        private static StockFileRectangle ReadStockFileRectangle(XElement element)
        {
            StockFileRectangle value = new();
            foreach (XElement child in Fields(element, "ID", "X", "Y", "Width", "Height"))
            {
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
            return value;
        }

        private static StockFileCorner ReadStockFileCorner(XElement element)
        {
            StockFileCorner value = new();
            foreach (XElement child in Fields(element, "X", "Y"))
            {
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
            return value;
        }

        private static StockFileExtent ReadStockFileExtent(XElement element)
        {
            StockFileExtent value = new();
            foreach (XElement child in Fields(element, "Width", "Height"))
            {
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
            return value;
        }

        private static StockFileMarkingText ReadStockFileMarkingText(XElement element)
        {
            StockFileMarkingText value = new();
            foreach (XElement child in Fields(element))
            {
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
            foreach (XElement child in Fields(element, "FontHeight", "TextWidth", "SkewAngle", "FontAngle"))
            {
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
            return value;
        }
        private static bool TextIsNil(XElement element)
        {
            return (string?)element.Attribute(XName.Get("nil", "http://www.w3.org/2001/XMLSchema-instance")) == "true";
        }
    }
}
