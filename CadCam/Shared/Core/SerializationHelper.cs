using System;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Xml.Serialization;
using ProtoBuf;

// Keep the binary fallback for drawings saved before the protobuf format was introduced.
#pragma warning disable SYSLIB0011

namespace SteelsCAM.CadCam
{
    public static class SerializationHelper
    {

        public static bool ProtoSerialize<T>(T gparam_0, string string_0)
        {
            try
            {
                using FileStream fileStream = new(string_0, FileMode.Create, FileAccess.Write, FileShare.Read);
                ProtobufDrawingFile.Write(fileStream, gparam_0);
                fileStream.Close();
            }
            catch (Exception exception_)
            {
                ExceptionHelper.LogError(exception_);
                return false;
            }
            return true;
        }

        public static T ProtoDeserialize<T>(string string_0, FileMode fileMode_0 = FileMode.Open, FileAccess fileAccess_0 = FileAccess.Read, FileShare fileShare_0 = FileShare.Read)
        {
            T result = default;
            try
            {
                using FileStream fileStream = File.Open(string_0, fileMode_0, fileAccess_0, fileShare_0);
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
                    catch (Exception)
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
            catch (Exception exception_)
            {
                ExceptionHelper.LogError(exception_);
                return result;
            }
        }

        public static bool XmlSerialize<T>(T gparam_0, string string_0)
        {
            try
            {
                XmlSerializer xmlSerializer = new(typeof(T));
                using FileStream stream = File.Create(string_0);
                xmlSerializer.Serialize(stream, gparam_0);
            }
            catch (Exception exception_)
            {
                ExceptionHelper.LogError(exception_);
                return false;
            }
            return true;
        }

        public static T XmlDeserialize<T>(string string_0) where T : class
        {
            try
            {
                XmlSerializer xmlSerializer = new(typeof(T));
                using FileStream stream = File.OpenRead(string_0);
                return (T)xmlSerializer.Deserialize(stream);
            }
            catch (Exception exception_)
            {
                ExceptionHelper.LogError(exception_);
                return null;
            }
        }
    }
}
