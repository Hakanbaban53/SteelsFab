using SteelsCAM.CadCam.Shared.ImportExport;
using System.Xml;
using SteelsCAM.Data;
using System;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Xml.Serialization;
using ProtoBuf;

// Keep the binary fallback for drawings saved before the protobuf format was introduced.
#pragma warning disable SYSLIB0011

namespace SteelsCAM.CadCam.Shared.Core
{
    internal static class SerializationHelper
    {

        public static bool ProtoSerialize<T>(T gparam0, string string0)
        {
            try
            {
                using FileStream fileStream = new(string0, FileMode.Create, FileAccess.Write, FileShare.Read);
                ProtobufDrawingFile.Write(fileStream, gparam0);
                fileStream.Close();
            }
            catch (Exception exception_) when (ErrorPolicy.IsRecoverable(exception_))
            {
                ExceptionHelper.LogError(exception_);
                return false;
            }
            return true;
        }

        public static T? ProtoDeserialize<T>(string string0, FileMode fileMode0 = FileMode.Open, FileAccess fileAccess0 = FileAccess.Read, FileShare fileShare0 = FileShare.Read)
        {
            T? result = default;
            try
            {
                using FileStream fileStream = File.Open(string0, fileMode0, fileAccess0, fileShare0);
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
                        result = (T)new BinaryFormatter { Binder = LegacyDrawingBinder.Instance }.Deserialize(fileStream);
                    }
                }
                else
                {
                    _ = fileStream.Seek(0L, SeekOrigin.Begin);
                    result = (T)new BinaryFormatter { Binder = LegacyDrawingBinder.Instance }.Deserialize(fileStream);
                }
                fileStream.Close();
                return result;
            }
            catch (Exception exception_) when (ErrorPolicy.IsRecoverable(exception_))
            {
                ExceptionHelper.LogError(exception_);
                return result;
            }
        }

        public static bool XmlSerialize<T>(T gparam0, string string0)
        {
            try
            {
                XmlSerializer xmlSerializer = new(typeof(T));
                using FileStream stream = File.Create(string0);
                xmlSerializer.Serialize(stream, gparam0);
            }
            catch (Exception exception_) when (ErrorPolicy.IsRecoverable(exception_))
            {
                ExceptionHelper.LogError(exception_);
                return false;
            }
            return true;
        }

        public static T? XmlDeserialize<T>(string string0) where T : class
        {
            try
            {
                XmlSerializer xmlSerializer = new(typeof(T));
                using FileStream stream = File.OpenRead(string0);
                using XmlReader reader = XmlReader.Create(stream, new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null });
                return (T?)xmlSerializer.Deserialize(reader);
            }
            catch (Exception exception_) when (ErrorPolicy.IsRecoverable(exception_))
            {
                ExceptionHelper.LogError(exception_);
                return null;
            }
        }
    }
}
