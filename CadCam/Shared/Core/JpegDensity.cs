using System;
using System.Buffers.Binary;
using System.IO;

namespace SteelsFab.CadCam.Shared.Core
{
    internal static class JpegDensity
    {
        internal static bool ReadStartMarker(Stream stream)
        {
            int first = stream.ReadByte();
            return first == 0xff && stream.ReadByte() == 0xd8;
        }

        internal static (double X, double Y)? Read(Stream stream)
        {
            if (!ReadStartMarker(stream))
            {
                return null;
            }

            (double X, double Y)? jfif = null;
            Span<byte> size = stackalloc byte[2];
            while (stream.ReadByte() == 0xff)
            {
                int marker;
                do
                {
                    marker = stream.ReadByte();
                }
                while (marker == 0xff);

                if (marker is < 0 or 0x00 or 0xda or 0xd9 || stream.Length - stream.Position < size.Length)
                {
                    break;
                }

                stream.ReadExactly(size);
                int length = BinaryPrimitives.ReadUInt16BigEndian(size) - size.Length;
                if (length < 0 || length > stream.Length - stream.Position)
                {
                    break;
                }

                if (marker is 0xe0 or 0xe1)
                {
                    byte[] data = new byte[length];
                    stream.ReadExactly(data);
                    if (marker == 0xe0)
                    {
                        jfif ??= ReadJfif(data);
                    }
                    else if (ReadExif(data) is { } exif)
                    {
                        return exif;
                    }
                }
                else
                {
                    stream.Position += length;
                }
            }
            return jfif;
        }

        private static (double X, double Y)? ReadJfif(ReadOnlySpan<byte> data)
        {
            if (data.Length < 12 || !data.StartsWith("JFIF\0"u8))
            {
                return null;
            }

            int x = BinaryPrimitives.ReadUInt16BigEndian(data[8..]);
            int y = BinaryPrimitives.ReadUInt16BigEndian(data[10..]);
            return x == 0 || y == 0
                ? null
                : data[7] switch
                {
                    1 => (x, y),
                    2 => (x * 2.54, y * 2.54),
                    _ => null
                };
        }

        private static (double X, double Y)? ReadExif(ReadOnlySpan<byte> data)
        {
            if (data.Length < 14 || !data.StartsWith("Exif\0\0"u8))
            {
                return null;
            }

            ReadOnlySpan<byte> tiff = data[6..];
            bool littleEndian = tiff.StartsWith("II"u8);
            if ((!littleEndian && !tiff.StartsWith("MM"u8)) || Read16(tiff[2..], littleEndian) != 42)
            {
                return null;
            }

            uint directory = Read32(tiff[4..], littleEndian);
            if (directory < 8 || directory > tiff.Length - 2)
            {
                return null;
            }

            ReadOnlySpan<byte> entries = tiff[(int)directory..];
            int count = Math.Min(Read16(entries, littleEndian), (entries.Length - 2) / 12);
            double x = 0, y = 0;
            int unit = 2;
            for (int i = 0; i < count; i++)
            {
                ReadOnlySpan<byte> entry = entries[(2 + (i * 12))..];
                if (Read32(entry[4..], littleEndian) != 1)
                {
                    continue;
                }

                int tag = Read16(entry, littleEndian);
                int fieldType = Read16(entry[2..], littleEndian);
                if (tag == 0x0128 && fieldType == 3)
                {
                    unit = Read16(entry[8..], littleEndian);
                }
                else if (fieldType == 5 && tag is 0x011a or 0x011b)
                {
                    uint offset = Read32(entry[8..], littleEndian);
                    if (offset > tiff.Length - 8)
                    {
                        continue;
                    }

                    ReadOnlySpan<byte> rational = tiff[(int)offset..];
                    uint denominator = Read32(rational[4..], littleEndian);
                    if (denominator == 0)
                    {
                        continue;
                    }

                    double value = (double)Read32(rational, littleEndian) / denominator;
                    if (tag == 0x011a)
                    {
                        x = value;
                    }
                    else
                    {
                        y = value;
                    }
                }
            }
            return x <= 0 || y <= 0
                ? null
                : unit switch
                {
                    2 => (x, y),
                    3 => (x * 2.54, y * 2.54),
                    _ => null
                };
        }

        private static ushort Read16(ReadOnlySpan<byte> data, bool littleEndian)
        {
            return littleEndian
            ? BinaryPrimitives.ReadUInt16LittleEndian(data) : BinaryPrimitives.ReadUInt16BigEndian(data);
        }

        private static uint Read32(ReadOnlySpan<byte> data, bool littleEndian)
        {
            return littleEndian
            ? BinaryPrimitives.ReadUInt32LittleEndian(data) : BinaryPrimitives.ReadUInt32BigEndian(data);
        }
    }
}
