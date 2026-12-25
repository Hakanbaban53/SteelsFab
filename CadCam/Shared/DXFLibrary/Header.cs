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

        public object? GetVariableValue(string string2)
        {
            foreach (Variable element in ChildElements)
            {
                if (element.VarName == string2)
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
                        string string_ = "$ACADVER";
                        reader0.IncreaseCurrentLineNumberBy1();
                        int int_ = Convert.ToInt32(reader0.FileLineNumber);
                        reader0.IncreaseCurrentLineNumberBy1();
                        object object_ = reader0.ReadCurrentLine() == "AC1015"
                            ? "AC1015"
                            : reader0.ReadCurrentLine() == "AC1006"
                                ? "AC1006"
                                : reader0.ReadCurrentLine() == "AC1012"
                                ? "AC1012"
                                : reader0.ReadCurrentLine() == "AC1009" ? "AC1009" : (!(reader0.ReadCurrentLine() == "AC1021")) ? "Unknown" : "AC1021";
                        variable = new Variable(string_, int_, object_);
                    }
                    else if (reader0.ReadCurrentLine() == "$LIMMAX")
                    {
                        double double_ = 0.0;
                        double double_2 = 0.0;
                        reader0.IncreaseCurrentLineNumberBy1();
                        if (reader0.ReadCurrentLine() == "10")
                        {
                            double_ = Reader.ReadSingle(reader0.ReadNextLine());
                        }
                        reader0.IncreaseCurrentLineNumberBy2();
                        if (reader0.ReadCurrentLine() == "20")
                        {
                            double_2 = Reader.ReadSingle(reader0.ReadNextLine());
                        }
                        reader0.IncreaseCurrentLineNumberBy1();
                        Vertex vertex = new(double_, double_2, "Layer");
                        variable = new Variable("$LIMMAX", 1, vertex);
                    }
                    else if (reader0.ReadCurrentLine() == "$LIMMIN")
                    {
                        double double_3 = 0.0;
                        double double_4 = 0.0;
                        reader0.IncreaseCurrentLineNumberBy1();
                        if (reader0.ReadCurrentLine() == "10")
                        {
                            double_3 = Reader.ReadSingle(reader0.ReadNextLine());
                        }
                        reader0.IncreaseCurrentLineNumberBy2();
                        if (reader0.ReadCurrentLine() == "20")
                        {
                            double_4 = Reader.ReadSingle(reader0.ReadNextLine());
                        }
                        reader0.IncreaseCurrentLineNumberBy1();
                        Vertex otherVertex = new(double_3, double_4, "Layer");
                        variable = new Variable("$LIMMIN", 1, otherVertex);
                    }
                    else if (reader0.ReadCurrentLine() == "$INSBASE")
                    {
                        double double_5 = 0.0;
                        double double_6 = 0.0;
                        reader0.IncreaseCurrentLineNumberBy1();
                        if (reader0.ReadCurrentLine() == "10")
                        {
                            double_5 = Reader.ReadSingle(reader0.ReadNextLine());
                        }
                        reader0.IncreaseCurrentLineNumberBy2();
                        if (reader0.ReadCurrentLine() == "20")
                        {
                            double_6 = Reader.ReadSingle(reader0.ReadNextLine());
                        }
                        reader0.IncreaseCurrentLineNumberBy1();
                        Vertex thirdVertex = new(double_5, double_6, "Layer");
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
                        string string_ = reader0.ReadCurrentLine();
                        reader0.IncreaseCurrentLineNumberBy1();
                        int int_ = Convert.ToInt32(reader0.ReadCurrentLine(), CultureInfo.InvariantCulture);
                        reader0.IncreaseCurrentLineNumberBy1();
                        object object_ = reader0.ReadCurrentLine();
                        variable = new Variable(string_, int_, object_);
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
