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
            Variable limMin = new("$LIMMIN", 10, "0.0");
            limMin.AddData(20, 0f);
            header.AddVariable(limMin);
            Variable limMax = new("$LIMMAX", 10, "500");
            limMax.AddData(20, 500f);
            header.AddVariable(limMax);
            header.AddVariable(new Variable("$MEASUREMENT", 70, "1"));
            Document document = new();
            document.SetHeader(header);
            return document;
        }

        public static void Write(Document document, Stream stream)
        {
            using StreamWriter streamWriter = new(stream);
            WriteGroup(new DxfGroup(999, $"Created By {ProductIdentity.Name} Version {ProductIdentity.Version}"), streamWriter);
            ArgumentNullException.ThrowIfNull(document);
            WriteHeader(document.Header, streamWriter);
            WriteTables(document.Tables, streamWriter);
            WriteBlocks(document.Blocks, streamWriter);
            WriteEntities(document.Entities, streamWriter);
            WriteGroup(new DxfGroup(0, "EOF"), streamWriter);
            streamWriter.Close();
        }

        private static void WriteHeader(Header? header, StreamWriter streamWriter)
        {
            if (header != null)
            {
                WriteElement(header, streamWriter);
            }
        }

        private static void WriteEntities(Entities? entities, StreamWriter streamWriter)
        {
            if (entities != null)
            {
                WriteElement(entities, streamWriter);
            }
        }

        private static void WriteBlocks(Blocks? blocks, StreamWriter streamWriter)
        {
            if (blocks != null)
            {
                WriteElement(blocks, streamWriter);
            }
        }

        private static void WriteTables(Tables? tables, StreamWriter streamWriter)
        {
            if (tables != null)
            {
                WriteElement(tables, streamWriter);
            }
        }

        private static void WriteElement(Element? element, StreamWriter streamWriter)
        {
            if (element == null)
            {
                return;
            }
            if (element.RawText != null)
            {
                streamWriter.Write(element.RawText);
                return;
            }
            WriteGroup(element.StartGroup, streamWriter);
            for (int i = 0; i < element.GetGroupCount(); i++)
            {
                WriteGroup(element.GetGroupAt(i), streamWriter);
            }
            for (int j = 0; j < element.GetChildCount(); j++)
            {
                WriteElement(element.GetChildAt(j), streamWriter);
            }
            WriteGroup(element.EndGroup, streamWriter);
        }

        private static void WriteGroup(DxfGroup dxfGroup, StreamWriter streamWriter)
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
