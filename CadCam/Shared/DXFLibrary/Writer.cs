using System;
using System.Globalization;
using System.IO;
using SteelsCAM.Data;

namespace DXFLibrary
{
    public static class Writer
    {
        internal static Document CreateR12Document()
        {
            Header header = new();
            header.addVariable(new Variable("$ACADVER", 1, "AC1009"));
            Variable variable = new("$INSBASE", 10, 0f);
            variable.AddData(20, 0f);
            variable.AddData(30, 0f);
            header.addVariable(variable);
            variable = new Variable("$EXTMIN", 10, "0.0");
            variable.AddData(20, 0f);
            variable.AddData(30, 0f);
            header.addVariable(variable);
            variable = new Variable("$EXTMAX", 10, "500");
            variable.AddData(20, 500f);
            variable.AddData(30, 0f);
            header.addVariable(variable);
            Variable variable2 = new("$LIMMIN", 10, "0.0");
            variable2.AddData(20, 0f);
            header.addVariable(variable2);
            Variable variable3 = new("$LIMMAX", 10, "500");
            variable3.AddData(20, 500f);
            header.addVariable(variable3);
            header.addVariable(new Variable("$MEASUREMENT", 70, "1"));
            Document document = new();
            document.SetHeader(header);
            return document;
        }

        public static void Write(Document document0, Stream stream0)
        {
            using StreamWriter streamWriter = new(stream0);
            Smethod5(new Data(999, $"Created By {ProductIdentity.Name} Version {ProductIdentity.Version}"), streamWriter);
            ArgumentNullException.ThrowIfNull(document0);
            smethod_0(document0.header_0, streamWriter);
            smethod_3(document0.tables_0, streamWriter);
            Smethod2(document0.blocks_0, streamWriter);
            Smethod1(document0.entities, streamWriter);
            Smethod5(new Data(0, "EOF"), streamWriter);
            streamWriter.Close();
        }

        private static void smethod_0(Header header_0, StreamWriter streamWriter_0)
        {
            if (header_0 != null)
            {
                smethod_4(header_0, streamWriter_0);
            }
        }

        private static void Smethod1(Entities entities_0, StreamWriter streamWriter_0)
        {
            if (entities_0 != null)
            {
                smethod_4(entities_0, streamWriter_0);
            }
        }

        private static void Smethod2(Blocks blocks_0, StreamWriter streamWriter_0)
        {
            if (blocks_0 != null)
            {
                smethod_4(blocks_0, streamWriter_0);
            }
        }

        private static void smethod_3(Tables tables_0, StreamWriter streamWriter_0)
        {
            if (tables_0 != null)
            {
                smethod_4(tables_0, streamWriter_0);
            }
        }

        private static void smethod_4(Element element_0, StreamWriter streamWriter_0)
        {
            if (element_0 == null)
            {
                return;
            }
            if (element_0.string_0 != null)
            {
                streamWriter_0.Write(element_0.string_0);
                return;
            }
            Smethod5(element_0.data_0, streamWriter_0);
            for (int i = 0; i < element_0.method_11(); i++)
            {
                Smethod5(element_0.method_8(i), streamWriter_0);
            }
            for (int j = 0; j < element_0.method_4(); j++)
            {
                smethod_4(element_0.method_3(j), streamWriter_0);
            }
            Smethod5(element_0.data_1, streamWriter_0);
        }

        private static void Smethod5(Data data_0, StreamWriter streamWriter_0)
        {
            if (data_0.code != -10)
            {
                streamWriter_0.Write(data_0.code);
                streamWriter_0.Write("\n");
                if (data_0.data.GetType().ToString() is not "System.Single" and not "System.Double")
                {
                    streamWriter_0.Write(data_0.data);
                }
                else
                {
                    streamWriter_0.Write(Convert.ToDouble(data_0.data, CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture));
                }
                streamWriter_0.Write("\n");
            }
        }
    }
}
