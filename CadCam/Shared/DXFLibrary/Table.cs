using System;
using SteelsCAM.CadCam;

namespace DXFLibrary
{
    public class Table : Element
    {
        public Table(string string2)
        {
            dataAcceptanceList.AddRange(new int[9] { 0, 2, 5, 102, 360, 102, 330, 100, 70 });
            AddReplace(2, string2);
            data_0 = new Data(0, CommonEnums.eDXFSections.TABLE.ToString());
            data_1 = new Data(0, CommonEnums.eDXFSections.ENDTAB.ToString());
        }

        public void AddTableEntry(TableEntry tableEntry0)
        {
            _ = method_0(tableEntry0);
        }

        public static Table ReadTable(Reader reader0)
        {
            Table? table = null;
            Layer? layer_ = null;
            TableEntry? tableEntry = null;
            while (true)
            {
                ArgumentNullException.ThrowIfNull(reader0);
                if (!(reader0.CurrentLineString == Convert.ToString(Convert.ToInt16(CommonEnums.eDXFCodes.NAME2, System.Globalization.CultureInfo.InvariantCulture), System.Globalization.CultureInfo.InvariantCulture)))
                {
                    if (reader0.CurrentLineString == "70")
                    {
                        reader0.IncreaseCurrentLineNumberBy1();
                        tableEntry?.AddData(70, Convert.ToInt16(reader0.CurrentLineString, System.Globalization.CultureInfo.InvariantCulture));
                    }
                    else if (reader0.IsStartElement())
                    {
                        reader0.IncreaseCurrentLineNumberBy1();
                        if (reader0.IsSectionByCurrentLine(CommonEnums.eDXFSections.LAYER))
                        {
                            layer_ = Smethod1(reader0);
                            tableEntry = new TableEntry(reader0.CurrentLineString);
                        }
                        else
                        {
                            if (reader0.IsSectionByCurrentLine(CommonEnums.eDXFSections.STYLE))
                            {
                                table.AddTableEntry(smethod_0(reader0));
                                break;
                            }
                            if (tableEntry != null)
                            {
                                table.AddTableEntry(tableEntry);
                            }
                            if (reader0.IsSectionByCurrentLine(CommonEnums.eDXFSections.ENDTAB))
                            {
                                break;
                            }
                        }
                    }
                    else
                    {
                        if (reader0.IsSectionByCurrentLine(CommonEnums.eDXFSections.ENDTAB))
                        {
                            break;
                        }
                        reader0.IncreaseCurrentLineNumberBy1();
                    }
                }
                else
                {
                    reader0.IncreaseCurrentLineNumberBy1();
                    table = new Table(reader0.CurrentLineString);
                    if (reader0.IsSectionByCurrentLine(CommonEnums.eDXFSections.LAYER))
                    {
                        return ReadEntries(table, reader0, "LAYER", Layer.ReadLayer);
                    }

                    if (reader0.IsSectionByCurrentLine(CommonEnums.eDXFSections.LTYPE))
                    {
                        return ReadEntries(table, reader0, "LTYPE", global::SteelsCAM.CadCam.Shared.DXFLibrary.LineType.ReadLineType);
                    }
                }
                if (reader0.IsSectionByCurrentLine(CommonEnums.eDXFSections.ENDTAB))
                {
                    break;
                }
                reader0.ThrowExceptionIfEOFBeforeExpected();
                reader0.IncreaseCurrentLineNumberBy1();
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
            string? string_ = null;
            string? string_2 = null;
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
                if (reader_0.CurrentLineString == Convert.ToString(Convert.ToInt16(CommonEnums.eDXFCodes.NAME2, System.Globalization.CultureInfo.InvariantCulture), System.Globalization.CultureInfo.InvariantCulture))
                {
                    reader_0.IncreaseCurrentLineNumberBy1();
                    string_ = reader_0.CurrentLineString;
                }
                else if (reader_0.CurrentLineString == Convert.ToString(Convert.ToInt16(CommonEnums.eDXFCodes.STYLEFONTFILE, System.Globalization.CultureInfo.InvariantCulture), System.Globalization.CultureInfo.InvariantCulture))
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
                else if (!(reader_0.CurrentLineString == "42") && !(reader_0.CurrentLineString == "70") && !(reader_0.CurrentLineString == Convert.ToString(Convert.ToInt16(CommonEnums.eDXFCodes.SUBCLASSMARKER100, System.Globalization.CultureInfo.InvariantCulture), System.Globalization.CultureInfo.InvariantCulture)))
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
            return new Style(string_, bool0: false, result, result2, result3, bool_, bool_2, string_2);
        }

        private static Layer Smethod1(Reader reader_0)
        {
            string string_ = string.Empty;
            string string_2 = string.Empty;
            short short_ = 0;
            while (true)
            {
                if (!reader_0.IsSectionByCurrentLine(CommonEnums.eDXFSections.LAYER))
                {
                    if (reader_0.CurrentLineString == Convert.ToString(Convert.ToInt16(CommonEnums.eDXFCodes.NAME2, System.Globalization.CultureInfo.InvariantCulture), System.Globalization.CultureInfo.InvariantCulture))
                    {
                        reader_0.IncreaseCurrentLineNumberBy1();
                        string_2 = reader_0.CurrentLineString;
                    }
                    else if (reader_0.CurrentLineString == "70")
                    {
                        reader_0.IncreaseCurrentLineNumberBy1();
                        _ = Convert.ToInt16(reader_0.CurrentLineString, System.Globalization.CultureInfo.InvariantCulture);
                    }
                    else if (reader_0.CurrentLineString == Convert.ToString(Convert.ToInt16(CommonEnums.eDXFCodes.COLOR62, System.Globalization.CultureInfo.InvariantCulture), System.Globalization.CultureInfo.InvariantCulture))
                    {
                        reader_0.IncreaseCurrentLineNumberBy1();
                        short_ = Convert.ToInt16(reader_0.CurrentLineString, System.Globalization.CultureInfo.InvariantCulture);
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
