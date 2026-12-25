using SteelsFab.CadCam.Shared.Core;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using SteelsFab.CadCam.CAM.Sheets;
using ProtoBuf;
using ProtoBuf.Meta;

namespace SteelsFab.CadCam.Shared.ImportExport
{
    internal static class NativeDrawingFile
    {
        private const string LegacyStringType = "System.String, mscorlib, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089";
        private static readonly RuntimeTypeModel Model = CreateModel();

        internal static List<IDrawObject> Read(Stream stream, CancellationToken token)
        {
            return Read<List<IDrawObject>>(stream, token) ?? [];
        }

        internal static SheetInfo ReadSheet(Stream stream, CancellationToken token)
        {
            SheetInfo? sheet = Read<SheetInfo>(stream, token);
            return sheet == null || !float.IsFinite(sheet.SheetSize.Width)
                || !float.IsFinite(sheet.SheetSize.Height) || sheet.SheetSize.Width <= 0 || sheet.SheetSize.Height <= 0
                || !double.IsFinite(sheet.OriginPoint.X) || !double.IsFinite(sheet.OriginPoint.Y)
                ? throw new InvalidDataException("The NEST file does not contain a valid sheet.")
                : sheet;
        }

        private static T? Read<T>(Stream stream, CancellationToken token) where T : class
        {
            token.ThrowIfCancellationRequested();
            if (!ProtobufDrawingFile.ReadHeader(stream))
            {
                throw new InvalidDataException("The file does not have a protobuf header.");
            }

            using MemoryStream payload = new();
            stream.CopyTo(payload);
            payload.Position = 0;
            try
            {
                T? drawing = (T?)Model.Deserialize(payload, null, typeof(T));
                token.ThrowIfCancellationRequested();
                if (!ContainsLegacyTypeNames(payload))
                {
                    using MemoryStream verified = new();
                    if (drawing != null)
                    {
                        Model.Serialize(verified, drawing);
                    }

                    if (!payload.GetBuffer().AsSpan(0, (int)payload.Length).SequenceEqual(verified.GetBuffer().AsSpan(0, (int)verified.Length)))
                    {
                        throw new InvalidDataException("The file contains data this version cannot preserve.");
                    }
                }
                return drawing;
            }
            catch (Exception error) when (error is ProtoException or InvalidOperationException or EndOfStreamException or NotSupportedException)
            {
                throw new InvalidDataException("Could not read the drawing file.", error);
            }
        }

        private static bool ContainsLegacyTypeNames(MemoryStream payload)
        {
            string text = System.Text.Encoding.UTF8.GetString(payload.GetBuffer(), 0, checked((int)payload.Length));
            return text.Contains("DimensionToolV7", StringComparison.Ordinal)
                || text.Contains("DimensionParameterV7", StringComparison.Ordinal)
                || text.Contains("ErrorToolV7", StringComparison.Ordinal)
                || text.Contains("UndoRedoMoveDimensionV7", StringComparison.Ordinal)
                || text.Contains("UndoRedoRotateDimensionV7", StringComparison.Ordinal)
                || text.Contains("UndoRedoPropertyEditV2", StringComparison.Ordinal);
        }

        internal static void Save(string path, List<IDrawObject> shapes)
        {
            SaveRecord(path, shapes);
        }

        internal static void SaveSheet(string path, SheetInfo sheet)
        {
            SaveRecord(path, sheet);
        }

        private static void SaveRecord(string path, object record)
        {
            DxfExportCompatibility.SaveFile(path, output =>
        {
            ProtobufDrawingFile.WriteHeader(output);
            Model.Serialize(output, record);
        });
        }

        private static RuntimeTypeModel CreateModel()
        {
            RuntimeTypeModel model = RuntimeTypeModel.Create();
            NativeDrawingModel.RegisterGeometry(model);
            NativeDrawingModel.RegisterSheetSize(model);
            NativeDrawingModel.RegisterParts(model);
            NativeDrawingModel.RegisterToolpaths(model);
            NativeDrawingModel.RegisterSheetHistory(model);
            model.DynamicTypeFormatting += (_, type) =>
            {
                if (type.Type == typeof(string))
                {
                    type.FormattedName = LegacyStringType;
                }
                else
                {
                    type.Type = type.FormattedName == LegacyStringType
                        ? typeof(string)
                        : throw new InvalidDataException("The drawing contains an unsupported part identifier.");
                }
            };
            return model;
        }
    }
}
