using SteelsFab.CadCam.Shared.Core;
using System;
using System.Globalization;
using System.IO;
using SteelsFab.Localization;

namespace SteelsFab.CadCam.Shared.DXFLibrary
{
    internal class Table : Element
    {
        private static readonly int[] SupportedGroupCodes = [0, 2, 5, 102, 360, 102, 330, 100, 70];

        public Table(string currentLine)
        {
            AcceptedGroupCodes.UnionWith(SupportedGroupCodes);
            AddReplace(2, currentLine);
            StartGroup = new DxfGroup(0, CommonEnums.EDXFSections.TABLE.ToString());
            EndGroup = new DxfGroup(0, CommonEnums.EDXFSections.ENDTAB.ToString());
        }

        public void AddTableEntry(TableEntry tableEntry0)
        {
            _ = AddChild(tableEntry0);
        }

        public static Table ReadTable(Reader reader0)
        {
            Table? table = null;
            TableEntry? tableEntry = null;
            while (true)
            {
                ArgumentNullException.ThrowIfNull(reader0);
                if (!(reader0.ReadCurrentLine() == Convert.ToString(Convert.ToInt16(CommonEnums.EDXFCodes.NAME2, CultureInfo.InvariantCulture), CultureInfo.InvariantCulture)))
                {
                    if (reader0.ReadCurrentLine() == "70")
                    {
                        reader0.IncreaseCurrentLineNumberBy1();
                        tableEntry?.AddData(70, Convert.ToInt16(reader0.ReadCurrentLine(), CultureInfo.InvariantCulture));
                    }
                    else if (reader0.IsStartElement())
                    {
                        reader0.IncreaseCurrentLineNumberBy1();
                        if (reader0.IsSectionByCurrentLine(CommonEnums.EDXFSections.LAYER))
                        {
                            _ = ReadLayer(reader0);
                            tableEntry = new TableEntry(reader0.ReadCurrentLine());
                        }
                        else
                        {
                            if (reader0.IsSectionByCurrentLine(CommonEnums.EDXFSections.STYLE))
                            {
                                (table ?? throw InvalidTable(reader0)).AddTableEntry(ReadStyle(reader0));
                                break;
                            }
                            if (tableEntry != null)
                            {
                                (table ?? throw InvalidTable(reader0)).AddTableEntry(tableEntry);
                            }
                            if (reader0.IsSectionByCurrentLine(CommonEnums.EDXFSections.ENDTAB))
                            {
                                break;
                            }
                        }
                    }
                    else
                    {
                        if (reader0.IsSectionByCurrentLine(CommonEnums.EDXFSections.ENDTAB))
                        {
                            break;
                        }
                        reader0.IncreaseCurrentLineNumberBy1();
                    }
                }
                else
                {
                    reader0.IncreaseCurrentLineNumberBy1();
                    table = new Table(reader0.ReadCurrentLine());
                    if (reader0.IsSectionByCurrentLine(CommonEnums.EDXFSections.LAYER))
                    {
                        return ReadEntries(table, reader0, "LAYER", Layer.ReadLayer);
                    }

                    if (reader0.IsSectionByCurrentLine(CommonEnums.EDXFSections.LTYPE))
                    {
                        return ReadEntries(table, reader0, "LTYPE", LineType.ReadLineType);
                    }
                }
                if (reader0.IsSectionByCurrentLine(CommonEnums.EDXFSections.ENDTAB))
                {
                    break;
                }
                reader0.ThrowExceptionIfEOFBeforeExpected();
                reader0.IncreaseCurrentLineNumberBy1();
            }
            return table ?? throw InvalidTable(reader0);
        }

        private static InvalidDataException InvalidTable(Reader reader)
        {
            return new InvalidDataException(string.Format(CultureInfo.CurrentCulture,
                LocalizedText.GetRequired("DxfImport.UnsupportedEntity"), "TABLE", reader.FileLineNumber));
        }

        private static Table ReadEntries(Table table, Reader reader, string type, Func<Reader, TableEntry> read)
        {
            reader.IncreaseCurrentLineNumberBy1();
            while (true)
            {
                if (reader.IsStartElement())
                {
                    reader.IncreaseCurrentLineNumberBy1();
                    if (reader.IsSectionByCurrentLine(CommonEnums.EDXFSections.ENDTAB))
                    {
                        return table;
                    }

                    reader.ThrowExceptionIfEOFBeforeExpected();
                    bool isEntry = reader.ReadCurrentLine() == type;
                    reader.IncreaseCurrentLineNumberBy1();
                    if (isEntry)
                    {
                        table.AddTableEntry(read(reader));
                    }

                    continue;
                }
                reader.ThrowExceptionIfEOFBeforeExpected();
                reader.IncreaseCurrentLineNumberBy2();
            }
        }

        private static Style ReadStyle(Reader reader)
        {
            string styleName = string.Empty;
            string empty = string.Empty;
            bool isBackward = false;
            bool isUpsideDown = false;
            double result = 0.0;
            double widthFactor = 0.0;
            double obliqueAngle = 0.0;
            while (true)
            {
                if (reader.IsSectionByCurrentLine(CommonEnums.EDXFSections.STYLE))
                {
                    reader.IncreaseCurrentLineNumberBy1();
                }
                if (reader.ReadCurrentLine() == Convert.ToString(Convert.ToInt16(CommonEnums.EDXFCodes.NAME2, CultureInfo.InvariantCulture), CultureInfo.InvariantCulture))
                {
                    reader.IncreaseCurrentLineNumberBy1();
                    styleName = reader.ReadCurrentLine();
                }
                else if (reader.ReadCurrentLine() == Convert.ToString(Convert.ToInt16(CommonEnums.EDXFCodes.STYLEFONTFILE, CultureInfo.InvariantCulture), CultureInfo.InvariantCulture))
                {
                    reader.IncreaseCurrentLineNumberBy1();
                    empty = reader.ReadCurrentLine();
                }
                else if (reader.ReadCurrentLine() == "40")
                {
                    reader.IncreaseCurrentLineNumberBy1();
                    _ = Reader.TryReadDouble(reader.ReadCurrentLine(), out result);
                }
                else if (reader.ReadCurrentLine() == "41")
                {
                    reader.IncreaseCurrentLineNumberBy1();
                    _ = Reader.TryReadDouble(reader.ReadCurrentLine(), out widthFactor);
                    if (widthFactor is < 0.01 or > 100.0)
                    {
                        widthFactor = 1.0;
                    }
                }
                else if (reader.ReadCurrentLine() == "50")
                {
                    reader.IncreaseCurrentLineNumberBy1();
                    _ = Reader.TryReadDouble(reader.ReadCurrentLine(), out obliqueAngle);
                    if (obliqueAngle is < -85.0 or > 85.0)
                    {
                        obliqueAngle = 0.0;
                    }
                }
                else if (reader.ReadCurrentLine() == "71")
                {
                    reader.IncreaseCurrentLineNumberBy1();
                    if (reader.ReadCurrentLine() == "6")
                    {
                        isBackward = true;
                        isUpsideDown = true;
                    }
                    else if (reader.ReadCurrentLine() == "2")
                    {
                        isBackward = true;
                    }
                    else if (reader.ReadCurrentLine() == "4")
                    {
                        isUpsideDown = true;
                    }
                }
                else if (!(reader.ReadCurrentLine() == "42") && !(reader.ReadCurrentLine() == "70") && !(reader.ReadCurrentLine() == Convert.ToString(Convert.ToInt16(CommonEnums.EDXFCodes.SUBCLASSMARKER100, CultureInfo.InvariantCulture), CultureInfo.InvariantCulture)))
                {
                    if (reader.IsSectionByCurrentLine(CommonEnums.EDXFSections.ENDTAB))
                    {
                        break;
                    }
                }
                else
                {
                    reader.IncreaseCurrentLineNumberBy1();
                }
                reader.IncreaseCurrentLineNumberBy1();
            }
            return new Style(styleName, isShapeFile: false, result, widthFactor, obliqueAngle, isBackward, isUpsideDown, empty);
        }

        private static Layer ReadLayer(Reader reader)
        {
            string lineType = string.Empty;
            string empty = string.Empty;
            short colorNumber = 0;
            while (true)
            {
                if (!reader.IsSectionByCurrentLine(CommonEnums.EDXFSections.LAYER))
                {
                    if (reader.ReadCurrentLine() == Convert.ToString(Convert.ToInt16(CommonEnums.EDXFCodes.NAME2, CultureInfo.InvariantCulture), CultureInfo.InvariantCulture))
                    {
                        reader.IncreaseCurrentLineNumberBy1();
                        empty = reader.ReadCurrentLine();
                    }
                    else if (reader.ReadCurrentLine() == "70")
                    {
                        reader.IncreaseCurrentLineNumberBy1();
                        _ = Convert.ToInt16(reader.ReadCurrentLine(), CultureInfo.InvariantCulture);
                    }
                    else if (reader.ReadCurrentLine() == Convert.ToString(Convert.ToInt16(CommonEnums.EDXFCodes.COLOR62, CultureInfo.InvariantCulture), CultureInfo.InvariantCulture))
                    {
                        reader.IncreaseCurrentLineNumberBy1();
                        colorNumber = Convert.ToInt16(reader.ReadCurrentLine(), CultureInfo.InvariantCulture);
                    }
                    else if (reader.ReadCurrentLine() == "6")
                    {
                        reader.IncreaseCurrentLineNumberBy1();
                        lineType = reader.ReadCurrentLine();
                    }
                    else if (reader.IsSectionByCurrentLine(CommonEnums.EDXFSections.ENDTAB))
                    {
                        break;
                    }
                }
                else
                {
                    reader.IncreaseCurrentLineNumberBy1();
                }
                reader.ThrowExceptionIfEOFBeforeExpected();
                reader.IncreaseCurrentLineNumberBy1();
            }
            return new Layer(empty, colorNumber, lineType);
        }
    }
}
