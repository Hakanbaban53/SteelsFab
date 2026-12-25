using System.IO;
using ProtoBuf;

namespace SteelsFab.CadCam.Shared.ImportExport
{
    internal static class ProtobufDrawingFile
    {
        internal static bool ReadHeader(Stream input)
        {
            int first = input.ReadByte();
            return first == 'P' && input.ReadByte() == 'B';
        }

        internal static void WriteHeader(Stream output)
        {
            output.WriteByte((byte)'P');
            output.WriteByte((byte)'B');
        }

        internal static T Read<T>(Stream input)
        {
            return !ReadHeader(input)
                ? throw new InvalidDataException("The drawing does not have a protobuf header.")
                : Serializer.Deserialize<T>(input);
        }

        internal static void Write<T>(Stream output, T value)
        {
            WriteHeader(output);
            Serializer.Serialize(output, value);
        }
    }
}
