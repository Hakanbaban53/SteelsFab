using System;
using System.Globalization;
using System.IO;
using SteelsCAM.Data;

namespace SteelsCAM.CadCam.Shared.DXFLibrary
{
    internal static class Writer
    {
        internal static Document CreateR12Document()
        {
            Header header = new();
            header.AddVariable(new Variable("$ACADVER", 1, "AC1009"));
            Variable variable = new("$INSBASE", 10, 0f);
            variable.AddData(20, 0f);
            variable.AddData(30, 0f);
            header.AddVariable(variable);
            variable = new Variable("$EXTMIN", 10, "0.0");
            variable.AddData(20, 0f);
            variable.AddData(30, 0f);
            header.AddVariable(variable);
            variable = new Variable("$EXTMAX", 10, "500");
            variable.AddData(20, 500f);
            variable.AddData(30, 0f);
            header.AddVariable(variable);
            Variable variable2 = new("$LIMMIN", 10, "0.0");
            variable2.AddData(20, 0f);
            header.AddVariable(variable2);
            Variable variable3 = new("$LIMMAX", 10, "500");
            variable3.AddData(20, 500f);
            header.AddVariable(variable3);
            header.AddVariable(new Variable("$MEASUREMENT", 70, "1"));
            Document document = new();
            document.SetHeader(header);
            return document;
        }

        public static void Write(Document document0, Stream stream0)
        {
            using StreamWriter streamWriter = new(stream0);
            Smethod5(new DxfGroup(999, $"Created By {ProductIdentity.Name} Version {ProductIdentity.Version}"), streamWriter);
            ArgumentNullException.ThrowIfNull(document0);
            Smethod0(document0.header_0, streamWriter);
            Smethod3(document0.Tables, streamWriter);
            Smethod2(document0.Blocks, streamWriter);
            Smethod1(document0.Entities, streamWriter);
            Smethod5(new DxfGroup(0, "EOF"), streamWriter);
            streamWriter.Close();
        }

        private static void Smethod0(Header? header_0, StreamWriter streamWriter_0)
        {
            if (header_0 != null)
            {
                Smethod4(header_0, streamWriter_0);
            }
        }

        private static void Smethod1(Entities? entities_0, StreamWriter streamWriter_0)
        {
            if (entities_0 != null)
            {
                Smethod4(entities_0, streamWriter_0);
            }
        }

        private static void Smethod2(Blocks? blocks_0, StreamWriter streamWriter_0)
        {
            if (blocks_0 != null)
            {
                Smethod4(blocks_0, streamWriter_0);
            }
        }

        private static void Smethod3(Tables? tables_0, StreamWriter streamWriter_0)
        {
            if (tables_0 != null)
            {
                Smethod4(tables_0, streamWriter_0);
            }
        }

        private static void Smethod4(Element? element_0, StreamWriter streamWriter_0)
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
            for (int i = 0; i < element_0.GetGroupCount(); i++)
            {
                Smethod5(element_0.GetGroupAt(i), streamWriter_0);
            }
            for (int j = 0; j < element_0.GetChildCount(); j++)
            {
                Smethod4(element_0.GetChildAt(j), streamWriter_0);
            }
            Smethod5(element_0.data_1, streamWriter_0);
        }

        private static void Smethod5(DxfGroup data_0, StreamWriter streamWriter_0)
        {
            if (data_0.Code != -10)
            {
                streamWriter_0.Write(data_0.Code);
                streamWriter_0.Write("\n");
                if (data_0.Value.GetType().ToString() is not "System.Single" and not "System.Double")
                {
                    streamWriter_0.Write(data_0.Value);
                }
                else
                {
                    streamWriter_0.Write(Convert.ToDouble(data_0.Value, CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture));
                }
                streamWriter_0.Write("\n");
            }
        }
    }
}
