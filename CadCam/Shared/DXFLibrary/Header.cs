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

        public void AddVariable(Variable variable0)
        {
            _ = ChildElements.Add(variable0);
        }

        public static Header ReadHeader(Reader reader0, Header header0)
        {
            while (true)
            {
                ArgumentNullException.ThrowIfNull(reader0);
                if (reader0.IsElementNumberOnCurrentLine(CommonEnums.EDXFSections.VARIABLE))
                {
                    Variable? variable = null;
                    reader0.IncreaseCurrentLineNumberBy1();
                    if (reader0.ReadCurrentLine() == "$ACADVER")
                    {
                        string versionName = "$ACADVER";
                        reader0.IncreaseCurrentLineNumberBy1();
                        int code = Convert.ToInt32(reader0.FileLineNumber);
                        reader0.IncreaseCurrentLineNumberBy1();
                        object versionCode = reader0.ReadCurrentLine() == "AC1015"
                            ? "AC1015"
                            : reader0.ReadCurrentLine() == "AC1006"
                                ? "AC1006"
                                : reader0.ReadCurrentLine() == "AC1012"
                                ? "AC1012"
                                : reader0.ReadCurrentLine() == "AC1009" ? "AC1009" : (!(reader0.ReadCurrentLine() == "AC1021")) ? "Unknown" : "AC1021";
                        variable = new Variable(versionName, code, versionCode);
                    }
                    else if (reader0.ReadCurrentLine() == "$LIMMAX")
                    {
                        double startX = 0.0;
                        double startY = 0.0;
                        reader0.IncreaseCurrentLineNumberBy1();
                        if (reader0.ReadCurrentLine() == "10")
                        {
                            startX = Reader.ReadSingle(reader0.ReadNextLine());
                        }
                        reader0.IncreaseCurrentLineNumberBy2();
                        if (reader0.ReadCurrentLine() == "20")
                        {
                            startY = Reader.ReadSingle(reader0.ReadNextLine());
                        }
                        reader0.IncreaseCurrentLineNumberBy1();
                        Vertex vertex = new(startX, startY, "Layer");
                        variable = new Variable("$LIMMAX", 1, vertex);
                    }
                    else if (reader0.ReadCurrentLine() == "$LIMMIN")
                    {
                        double endX = 0.0;
                        double endY = 0.0;
                        reader0.IncreaseCurrentLineNumberBy1();
                        if (reader0.ReadCurrentLine() == "10")
                        {
                            endX = Reader.ReadSingle(reader0.ReadNextLine());
                        }
                        reader0.IncreaseCurrentLineNumberBy2();
                        if (reader0.ReadCurrentLine() == "20")
                        {
                            endY = Reader.ReadSingle(reader0.ReadNextLine());
                        }
                        reader0.IncreaseCurrentLineNumberBy1();
                        Vertex otherVertex = new(endX, endY, "Layer");
                        variable = new Variable("$LIMMIN", 1, otherVertex);
                    }
                    else if (reader0.ReadCurrentLine() == "$INSBASE")
                    {
                        double thirdX = 0.0;
                        double thirdY = 0.0;
                        reader0.IncreaseCurrentLineNumberBy1();
                        if (reader0.ReadCurrentLine() == "10")
                        {
                            thirdX = Reader.ReadSingle(reader0.ReadNextLine());
                        }
                        reader0.IncreaseCurrentLineNumberBy2();
                        if (reader0.ReadCurrentLine() == "20")
                        {
                            thirdY = Reader.ReadSingle(reader0.ReadNextLine());
                        }
                        reader0.IncreaseCurrentLineNumberBy1();
                        Vertex thirdVertex = new(thirdX, thirdY, "Layer");
                        variable = new Variable("$INSBASE", 1, thirdVertex);
                    }
                    else if (reader0.ReadCurrentLine() == "$INSUNITS")
                    {
                        reader0.IncreaseCurrentLineNumberBy1();
                        if (reader0.ReadCurrentLine() != "70" ||
                            !short.TryParse(reader0.ReadNextLine(), NumberStyles.Integer, CultureInfo.InvariantCulture, out short units))
                        {
                            throw new InvalidDataException(LocalizedText.Get("DxfImport.InvalidUnits"));
                        }

                        reader0.IncreaseCurrentLineNumberBy1();
                        variable = new Variable("$INSUNITS", 70, units);
                    }
                    else if (reader0.ReadCurrentLine() is not "$EXTMAX" and not "$EXTMIN")
                    {
                        string currentLine = reader0.ReadCurrentLine();
                        reader0.IncreaseCurrentLineNumberBy1();
                        int integerValue = Convert.ToInt32(reader0.ReadCurrentLine(), CultureInfo.InvariantCulture);
                        reader0.IncreaseCurrentLineNumberBy1();
                        object currentLine2 = reader0.ReadCurrentLine();
                        variable = new Variable(currentLine, integerValue, currentLine2);
                    }
                    header0 ??= new Header();
                    if (variable != null)
                    {
                        header0.AddVariable(variable);
                    }
                }
                if (reader0.IsEndSection())
                {
                    break;
                }
                reader0.ThrowExceptionIfEOFBeforeExpected();
                reader0.IncreaseCurrentLineNumberBy1();
            }
            return header0;
        }
    }
}
