using System;
using System.Globalization;
using System.IO;
using SteelsCAM.CadCam;
using SteelsCAM.Localization;

namespace DXFLibrary
{
    public class Header : Section
    {
        internal Header()
            : base(CommonEnums.eDXFSections.HEADER.ToString())
        {
            dataAcceptanceList.AddRange(new int[5] { 999, 10, 20, 30, 70 });
            IsVariable = true;
        }

        public object valueOf(string string2)
        {
            foreach (Variable element in elements)
            {
                if (element.VarName == string2)
                {
                    return element.Value;
                }
            }
            return null;
        }

        public void addVariable(Variable variable0)
        {
            _ = elements.Add(variable0);
        }

        public static Header ReadHeader(Reader reader0, Header header0)
        {
            while (true)
            {
                if (reader0.IsElementNumberOnCurrentLine(CommonEnums.eDXFSections.VARIABLE))
                {
                    Variable variable = null;
                    reader0.IncreaseCurrentLineNumberBy1();
                    if (reader0.CurrentLineString == "$ACADVER")
                    {
                        string string_ = "$ACADVER";
                        reader0.IncreaseCurrentLineNumberBy1();
                        int int_ = Convert.ToInt32(reader0.FileLineNumber);
                        reader0.IncreaseCurrentLineNumberBy1();
                        object object_;
                        if (reader0.CurrentLineString == "AC1015")
                        {
                            object_ = "AC1015";
                        }
                        else if (reader0.CurrentLineString == "AC1006")
                        {
                            object_ = "AC1006";
                        }
                        else if (reader0.CurrentLineString == "AC1012")
                        {
                            object_ = "AC1012";
                        }
                        else
                        {
                            object_ = reader0.CurrentLineString == "AC1009" ? "AC1009" : (!(reader0.CurrentLineString == "AC1021")) ? "Unknown" : "AC1021";
                        }
                        variable = new Variable(string_, int_, object_);
                    }
                    else if (reader0.CurrentLineString == "$LIMMAX")
                    {
                        double double_ = 0.0;
                        double double_2 = 0.0;
                        reader0.IncreaseCurrentLineNumberBy1();
                        if (reader0.CurrentLineString == "10")
                        {
                            double_ = Reader.ReadSingle(reader0.NextLineString);
                        }
                        reader0.IncreaseCurrentLineNumberBy2();
                        if (reader0.CurrentLineString == "20")
                        {
                            double_2 = Reader.ReadSingle(reader0.NextLineString);
                        }
                        reader0.IncreaseCurrentLineNumberBy1();
                        Vertex object_2 = new(double_, double_2, "Layer");
                        variable = new Variable("$LIMMAX", 1, object_2);
                    }
                    else if (reader0.CurrentLineString == "$LIMMIN")
                    {
                        double double_3 = 0.0;
                        double double_4 = 0.0;
                        reader0.IncreaseCurrentLineNumberBy1();
                        if (reader0.CurrentLineString == "10")
                        {
                            double_3 = Reader.ReadSingle(reader0.NextLineString);
                        }
                        reader0.IncreaseCurrentLineNumberBy2();
                        if (reader0.CurrentLineString == "20")
                        {
                            double_4 = Reader.ReadSingle(reader0.NextLineString);
                        }
                        reader0.IncreaseCurrentLineNumberBy1();
                        Vertex object_3 = new(double_3, double_4, "Layer");
                        variable = new Variable("$LIMMIN", 1, object_3);
                    }
                    else if (reader0.CurrentLineString == "$INSBASE")
                    {
                        double double_5 = 0.0;
                        double double_6 = 0.0;
                        reader0.IncreaseCurrentLineNumberBy1();
                        if (reader0.CurrentLineString == "10")
                        {
                            double_5 = Reader.ReadSingle(reader0.NextLineString);
                        }
                        reader0.IncreaseCurrentLineNumberBy2();
                        if (reader0.CurrentLineString == "20")
                        {
                            double_6 = Reader.ReadSingle(reader0.NextLineString);
                        }
                        reader0.IncreaseCurrentLineNumberBy1();
                        Vertex object_4 = new(double_5, double_6, "Layer");
                        variable = new Variable("$INSBASE", 1, object_4);
                    }
                    else if (reader0.CurrentLineString == "$INSUNITS")
                    {
                        reader0.IncreaseCurrentLineNumberBy1();
                        if (reader0.CurrentLineString != "70" ||
                            !short.TryParse(reader0.NextLineString, NumberStyles.Integer, CultureInfo.InvariantCulture, out short units))
                        {
                            throw new InvalidDataException(LocalizedText.Get("DxfImport.InvalidUnits"));
                        }

                        reader0.IncreaseCurrentLineNumberBy1();
                        variable = new Variable("$INSUNITS", 70, units);
                    }
                    else if (reader0.CurrentLineString is not "$EXTMAX" and not "$EXTMIN")
                    {
                        string string_ = reader0.CurrentLineString;
                        reader0.IncreaseCurrentLineNumberBy1();
                        int int_ = Convert.ToInt32(reader0.CurrentLineString);
                        reader0.IncreaseCurrentLineNumberBy1();
                        object object_ = reader0.CurrentLineString;
                        variable = new Variable(string_, int_, object_);
                    }
                    header0 ??= new Header();
                    if (variable != null)
                    {
                        header0.addVariable(variable);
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
