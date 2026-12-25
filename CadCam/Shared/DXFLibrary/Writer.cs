using System;
using System.Globalization;
using System.IO;
using SteelsFab.Data;

namespace SteelsFab.CadCam.Shared.DXFLibrary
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

        private static void Smethod0(Header? header, StreamWriter streamWriter)
        {
            if (header != null)
            {
                Smethod4(header, streamWriter);
            }
        }

        private static void Smethod1(Entities? entities, StreamWriter streamWriter)
        {
            if (entities != null)
            {
                Smethod4(entities, streamWriter);
            }
        }

        private static void Smethod2(Blocks? blocks, StreamWriter streamWriter)
        {
            if (blocks != null)
            {
                Smethod4(blocks, streamWriter);
            }
        }

        private static void Smethod3(Tables? tables, StreamWriter streamWriter)
        {
            if (tables != null)
            {
                Smethod4(tables, streamWriter);
            }
        }

        private static void Smethod4(Element? element, StreamWriter streamWriter)
        {
            if (element == null)
            {
                return;
            }
            if (element.string_0 != null)
            {
                streamWriter.Write(element.string_0);
                return;
            }
            Smethod5(element.data_0, streamWriter);
            for (int i = 0; i < element.GetGroupCount(); i++)
            {
                Smethod5(element.GetGroupAt(i), streamWriter);
            }
            for (int j = 0; j < element.GetChildCount(); j++)
            {
                Smethod4(element.GetChildAt(j), streamWriter);
            }
            Smethod5(element.data_1, streamWriter);
        }

        private static void Smethod5(DxfGroup dxfGroup, StreamWriter streamWriter)
        {
            if (dxfGroup.Code != -10)
            {
                streamWriter.Write(dxfGroup.Code);
                streamWriter.Write("\n");
                if (dxfGroup.Value.GetType().ToString() is not "System.Single" and not "System.Double")
                {
                    streamWriter.Write(dxfGroup.Value);
                }
                else
                {
                    streamWriter.Write(Convert.ToDouble(dxfGroup.Value, CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture));
                }
                streamWriter.Write("\n");
            }
        }
    }
}
