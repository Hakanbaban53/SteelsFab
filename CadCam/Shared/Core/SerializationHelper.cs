using SteelsFab.CadCam.Shared.ImportExport;
using System.Xml;
using SteelsFab.Data;
using System;
using System.IO;
using System.Xml.Serialization;
using ProtoBuf;

namespace SteelsFab.CadCam.Shared.Core
{
    internal static class SerializationHelper
    {

        public static bool ProtoSerialize<T>(T gparam0, string filePath)
        {
            try
            {
                using FileStream fileStream = new(filePath, FileMode.Create, FileAccess.Write, FileShare.Read);
                ProtobufDrawingFile.Write(fileStream, gparam0);
                fileStream.Close();
            }
            catch (Exception exception) when (ErrorPolicy.IsRecoverable(exception))
            {
                ExceptionHelper.LogError(exception);
                return false;
            }
            return true;
        }

        public static T? ProtoDeserialize<T>(string filePath, FileMode fileMode0 = FileMode.Open, FileAccess fileAccess0 = FileAccess.Read, FileShare fileShare0 = FileShare.Read)
        {
            T? result = default;
            try
            {
                using FileStream fileStream = File.Open(filePath, fileMode0, fileAccess0, fileShare0);
                if (fileStream.Length == 0L)
                {
                    fileStream.Close();
                    return result;
                }
                if (ProtobufDrawingFile.ReadHeader(fileStream))
                {
                    try
                    {
                        result = Serializer.Deserialize<T>(fileStream);
                    }
                    catch (Exception caught) when (ErrorPolicy.IsRecoverable(caught))
                    {
                        _ = fileStream.Seek(0L, SeekOrigin.Begin);
                        result = (T)LegacyDrawingReader.Read(fileStream);
                    }
                }
                else
                {
                    _ = fileStream.Seek(0L, SeekOrigin.Begin);
                    result = (T)LegacyDrawingReader.Read(fileStream);
                }
                fileStream.Close();
                return result;
            }
            catch (Exception exception) when (ErrorPolicy.IsRecoverable(exception))
            {
                ExceptionHelper.LogError(exception);
                return result;
            }
        }

        public static bool XmlSerialize<T>(T gparam0, string legacySheetStock)
        {
            try
            {
                XmlSerializer xmlSerializer = new(typeof(T));
                using FileStream stream = File.Create(legacySheetStock);
                xmlSerializer.Serialize(stream, gparam0);
            }
            catch (Exception exception) when (ErrorPolicy.IsRecoverable(exception))
            {
                ExceptionHelper.LogError(exception);
                return false;
            }
            return true;
        }

        public static T? XmlDeserialize<T>(string legacySheetStock) where T : class
        {
            try
            {
                XmlSerializer xmlSerializer = new(typeof(T));
                using FileStream stream = File.OpenRead(legacySheetStock);
                using XmlReader reader = XmlReader.Create(stream, new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null });
                return (T?)xmlSerializer.Deserialize(reader);
            }
            catch (Exception exception) when (ErrorPolicy.IsRecoverable(exception))
            {
                ExceptionHelper.LogError(exception);
                return null;
            }
        }
    }
}
