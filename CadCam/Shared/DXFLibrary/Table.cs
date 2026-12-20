using System;
using SteelsCAM.CadCam;

namespace DXFLibrary
{
    public class Table : Element
    {
        public Table(string string_2)
        {
            dataAcceptanceList.AddRange(new int[9] { 0, 2, 5, 102, 360, 102, 330, 100, 70 });
            AddReplace(2, string_2);
            data_0 = new Data(0, CommonEnums.eDXFSections.TABLE.ToString());
            data_1 = new Data(0, CommonEnums.eDXFSections.ENDTAB.ToString());
        }

        public void AddTableEntry(TableEntry tableEntry_0)
        {
            _ = method_0(tableEntry_0);
        }

        public static Table ReadTable(Reader reader_0)
        {
            Table table = null;
            Layer layer_ = null;
            TableEntry tableEntry = null;
            while (true)
            {
                if (!(reader_0.CurrentLineString == Convert.ToString(Convert.ToInt16(CommonEnums.eDXFCodes.NAME_2))))
                {
                    if (reader_0.CurrentLineString == "70")
                    {
                        reader_0.IncreaseCurrentLineNumberBy1();
                        tableEntry?.AddData(70, Convert.ToInt16(reader_0.CurrentLineString));
                    }
                    else if (reader_0.IsStartElement())
                    {
                        reader_0.IncreaseCurrentLineNumberBy1();
                        if (reader_0.IsSectionByCurrentLine(CommonEnums.eDXFSections.LAYER))
                        {
                            layer_ = smethod_1(reader_0);
                            tableEntry = new TableEntry(reader_0.CurrentLineString);
                        }
                        else
                        {
                            if (reader_0.IsSectionByCurrentLine(CommonEnums.eDXFSections.STYLE))
                            {
                                table.AddTableEntry(smethod_0(reader_0));
                                break;
                            }
                            if (tableEntry != null)
                            {
                                table.AddTableEntry(tableEntry);
                            }
                            if (reader_0.IsSectionByCurrentLine(CommonEnums.eDXFSections.ENDTAB))
                            {
                                break;
                            }
                        }
                    }
                    else
                    {
                        if (reader_0.IsSectionByCurrentLine(CommonEnums.eDXFSections.ENDTAB))
                        {
                            break;
                        }
                        reader_0.IncreaseCurrentLineNumberBy1();
                    }
                }
                else
                {
                    reader_0.IncreaseCurrentLineNumberBy1();
                    table = new Table(reader_0.CurrentLineString);
                    if (reader_0.IsSectionByCurrentLine(CommonEnums.eDXFSections.LAYER))
                    {
                        return ReadEntries(table, reader_0, "LAYER", Layer.ReadLayer);
                    }

                    if (reader_0.IsSectionByCurrentLine(CommonEnums.eDXFSections.LTYPE))
                    {
                        return ReadEntries(table, reader_0, "LTYPE", LineType.ReadLineType);
                    }
                }
                if (reader_0.IsSectionByCurrentLine(CommonEnums.eDXFSections.ENDTAB))
                {
                    break;
                }
                reader_0.ThrowExceptionIfEOFBeforeExpected();
                reader_0.IncreaseCurrentLineNumberBy1();
            }
            return table;
        }

        private static Table ReadEntries(Table table, Reader reader, string type, Func<Reader, TableEntry> read)
        {
            reader.IncreaseCurrentLineNumberBy1();
            while (true)
            {
                if (reader.IsStartElement())
                {
                    reader.IncreaseCurrentLineNumberBy1();
                    if (reader.IsSectionByCurrentLine(CommonEnums.eDXFSections.ENDTAB))
                    {
                        return table;
                    }

                    reader.ThrowExceptionIfEOFBeforeExpected();
                    bool isEntry = reader.CurrentLineString == type;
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

        private static Style smethod_0(Reader reader_0)
        {
            string string_ = null;
            string string_2 = null;
            bool bool_ = false;
            bool bool_2 = false;
            double result = 0.0;
            double result2 = 0.0;
            double result3 = 0.0;
            while (true)
            {
                if (reader_0.IsSectionByCurrentLine(CommonEnums.eDXFSections.STYLE))
                {
                    reader_0.IncreaseCurrentLineNumberBy1();
                }
                if (reader_0.CurrentLineString == Convert.ToString(Convert.ToInt16(CommonEnums.eDXFCodes.NAME_2)))
                {
                    reader_0.IncreaseCurrentLineNumberBy1();
                    string_ = reader_0.CurrentLineString;
                }
                else if (reader_0.CurrentLineString == Convert.ToString(Convert.ToInt16(CommonEnums.eDXFCodes.STYLE_FONT_FILE)))
                {
                    reader_0.IncreaseCurrentLineNumberBy1();
                    string_2 = reader_0.CurrentLineString;
                }
                else if (reader_0.CurrentLineString == "40")
                {
                    reader_0.IncreaseCurrentLineNumberBy1();
                    _ = Reader.TryReadDouble(reader_0.CurrentLineString, out result);
                }
                else if (reader_0.CurrentLineString == "41")
                {
                    reader_0.IncreaseCurrentLineNumberBy1();
                    _ = Reader.TryReadDouble(reader_0.CurrentLineString, out result2);
                    if (result2 is < 0.01 or > 100.0)
                    {
                        result2 = 1.0;
                    }
                }
                else if (reader_0.CurrentLineString == "50")
                {
                    reader_0.IncreaseCurrentLineNumberBy1();
                    _ = Reader.TryReadDouble(reader_0.CurrentLineString, out result3);
                    if (result3 is < -85.0 or > 85.0)
                    {
                        result3 = 0.0;
                    }
                }
                else if (reader_0.CurrentLineString == "71")
                {
                    reader_0.IncreaseCurrentLineNumberBy1();
                    if (reader_0.CurrentLineString == "6")
                    {
                        bool_ = true;
                        bool_2 = true;
                    }
                    else if (reader_0.CurrentLineString == "2")
                    {
                        bool_ = true;
                    }
                    else if (reader_0.CurrentLineString == "4")
                    {
                        bool_2 = true;
                    }
                }
                else if (!(reader_0.CurrentLineString == "42") && !(reader_0.CurrentLineString == "70") && !(reader_0.CurrentLineString == Convert.ToString(Convert.ToInt16(CommonEnums.eDXFCodes.SUBCLASS_MARKER_100))))
                {
                    if (reader_0.IsSectionByCurrentLine(CommonEnums.eDXFSections.ENDTAB))
                    {
                        break;
                    }
                }
                else
                {
                    reader_0.IncreaseCurrentLineNumberBy1();
                }
                reader_0.IncreaseCurrentLineNumberBy1();
            }
            return new Style(string_, bool_0: false, result, result2, result3, bool_, bool_2, string_2);
        }

        private static Layer smethod_1(Reader reader_0)
        {
            string string_ = string.Empty;
            string string_2 = string.Empty;
            short short_ = 0;
            while (true)
            {
                if (!reader_0.IsSectionByCurrentLine(CommonEnums.eDXFSections.LAYER))
                {
                    if (reader_0.CurrentLineString == Convert.ToString(Convert.ToInt16(CommonEnums.eDXFCodes.NAME_2)))
                    {
                        reader_0.IncreaseCurrentLineNumberBy1();
                        string_2 = reader_0.CurrentLineString;
                    }
                    else if (reader_0.CurrentLineString == "70")
                    {
                        reader_0.IncreaseCurrentLineNumberBy1();
                        _ = Convert.ToInt16(reader_0.CurrentLineString);
                    }
                    else if (reader_0.CurrentLineString == Convert.ToString(Convert.ToInt16(CommonEnums.eDXFCodes.COLOR_62)))
                    {
                        reader_0.IncreaseCurrentLineNumberBy1();
                        short_ = Convert.ToInt16(reader_0.CurrentLineString);
                    }
                    else if (reader_0.CurrentLineString == "6")
                    {
                        reader_0.IncreaseCurrentLineNumberBy1();
                        string_ = reader_0.CurrentLineString;
                    }
                    else if (reader_0.IsSectionByCurrentLine(CommonEnums.eDXFSections.ENDTAB))
                    {
                        break;
                    }
                }
                else
                {
                    reader_0.IncreaseCurrentLineNumberBy1();
                }
                reader_0.ThrowExceptionIfEOFBeforeExpected();
                reader_0.IncreaseCurrentLineNumberBy1();
            }
            return new Layer(string_2, short_, string_);
        }
    }
}
