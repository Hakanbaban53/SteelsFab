using SteelsFab.CadCam.Shared.Core;
using System;
using System.Globalization;
using System.IO;
using SteelsFab.Localization;

namespace SteelsFab.CadCam.Shared.DXFLibrary
{
    internal class Header : Section
    {
        private static readonly int[] SupportedGroupCodes = [999, 10, 20, 30, 70];

        internal Header()
            : base(CommonEnums.EDXFSections.HEADER.ToString())
        {
            AcceptedGroupCodes.UnionWith(SupportedGroupCodes);
            IsVariable = true;
        }

        public object? GetVariableValue(string variableName)
        {
            foreach (Variable element in ChildElements)
            {
                if (element.VarName == variableName)
                {
                    return element.Value;
                }
            }
            return null;
        }

        public void AddVariable(Variable variable)
        {
            _ = ChildElements.Add(variable);
        }

        public static Header ReadHeader(Reader reader, Header header)
        {
            while (true)
            {
                ArgumentNullException.ThrowIfNull(reader);
                if (reader.IsElementNumberOnCurrentLine(CommonEnums.EDXFSections.VARIABLE))
                {
                    Variable? variable = null;
                    reader.IncreaseCurrentLineNumberBy1();
                    if (reader.ReadCurrentLine() == "$ACADVER")
                    {
                        string versionName = "$ACADVER";
                        reader.IncreaseCurrentLineNumberBy1();
                        int code = Convert.ToInt32(reader.FileLineNumber);
                        reader.IncreaseCurrentLineNumberBy1();
                        object versionCode = reader.ReadCurrentLine() == "AC1015"
                            ? "AC1015"
                            : reader.ReadCurrentLine() == "AC1006"
                                ? "AC1006"
                                : reader.ReadCurrentLine() == "AC1012"
                                ? "AC1012"
                                : reader.ReadCurrentLine() == "AC1009" ? "AC1009" : (!(reader.ReadCurrentLine() == "AC1021")) ? "Unknown" : "AC1021";
                        variable = new Variable(versionName, code, versionCode);
                    }
                    else if (reader.ReadCurrentLine() == "$LIMMAX")
                    {
                        double startX = 0.0;
                        double startY = 0.0;
                        reader.IncreaseCurrentLineNumberBy1();
                        if (reader.ReadCurrentLine() == "10")
                        {
                            startX = Reader.ReadSingle(reader.ReadNextLine());
                        }
                        reader.IncreaseCurrentLineNumberBy2();
                        if (reader.ReadCurrentLine() == "20")
                        {
                            startY = Reader.ReadSingle(reader.ReadNextLine());
                        }
                        reader.IncreaseCurrentLineNumberBy1();
                        Vertex vertex = new(startX, startY, "Layer");
                        variable = new Variable("$LIMMAX", 1, vertex);
                    }
                    else if (reader.ReadCurrentLine() == "$LIMMIN")
                    {
                        double endX = 0.0;
                        double endY = 0.0;
                        reader.IncreaseCurrentLineNumberBy1();
                        if (reader.ReadCurrentLine() == "10")
                        {
                            endX = Reader.ReadSingle(reader.ReadNextLine());
                        }
                        reader.IncreaseCurrentLineNumberBy2();
                        if (reader.ReadCurrentLine() == "20")
                        {
                            endY = Reader.ReadSingle(reader.ReadNextLine());
                        }
                        reader.IncreaseCurrentLineNumberBy1();
                        Vertex otherVertex = new(endX, endY, "Layer");
                        variable = new Variable("$LIMMIN", 1, otherVertex);
                    }
                    else if (reader.ReadCurrentLine() == "$INSBASE")
                    {
                        double thirdX = 0.0;
                        double thirdY = 0.0;
                        reader.IncreaseCurrentLineNumberBy1();
                        if (reader.ReadCurrentLine() == "10")
                        {
                            thirdX = Reader.ReadSingle(reader.ReadNextLine());
                        }
                        reader.IncreaseCurrentLineNumberBy2();
                        if (reader.ReadCurrentLine() == "20")
                        {
                            thirdY = Reader.ReadSingle(reader.ReadNextLine());
                        }
                        reader.IncreaseCurrentLineNumberBy1();
                        Vertex thirdVertex = new(thirdX, thirdY, "Layer");
                        variable = new Variable("$INSBASE", 1, thirdVertex);
                    }
                    else if (reader.ReadCurrentLine() == "$INSUNITS")
                    {
                        reader.IncreaseCurrentLineNumberBy1();
                        if (reader.ReadCurrentLine() != "70" ||
                            !short.TryParse(reader.ReadNextLine(), NumberStyles.Integer, CultureInfo.InvariantCulture, out short units))
                        {
                            throw new InvalidDataException(LocalizedText.Get("DxfImport.InvalidUnits"));
                        }

                        reader.IncreaseCurrentLineNumberBy1();
                        variable = new Variable("$INSUNITS", 70, units);
                    }
                    else if (reader.ReadCurrentLine() is not "$EXTMAX" and not "$EXTMIN")
                    {
                        string currentLine = reader.ReadCurrentLine();
                        reader.IncreaseCurrentLineNumberBy1();
                        int integerValue = Convert.ToInt32(reader.ReadCurrentLine(), CultureInfo.InvariantCulture);
                        reader.IncreaseCurrentLineNumberBy1();
                        object otherCurrentLine = reader.ReadCurrentLine();
                        variable = new Variable(currentLine, integerValue, otherCurrentLine);
                    }
                    header ??= new Header();
                    if (variable != null)
                    {
                        header.AddVariable(variable);
                    }
                }
                if (reader.IsEndSection())
                {
                    break;
                }
                reader.ThrowExceptionIfEOFBeforeExpected();
                reader.IncreaseCurrentLineNumberBy1();
            }
            return header;
        }
    }
}
