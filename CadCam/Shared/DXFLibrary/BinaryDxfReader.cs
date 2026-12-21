using System;
using System.Globalization;
using System.IO;
using System.Text;
using SteelsCAM.Localization;
using DXFLibrary;

namespace SteelsCAM.CadCam.Shared.DXFLibrary
{
    // Present binary DXF groups to the same entity readers that consume the ASCII group and value lines.
    internal sealed class BinaryDxfReader : TextReader
    {
        internal static ReadOnlySpan<byte> Signature => "AutoCAD Binary DXF\r\n\u001a\0"u8;

        private readonly BinaryReader reader;
        private readonly Encoding encoding;
        private readonly bool legacyGroupCodes;
        private readonly byte[] textBuffer = new byte[64 * 1024];
        private int? pendingCode;
        private bool finished;

        internal BinaryDxfReader(Stream input, Encoding encoding, bool leaveOpen)
        {
            this.encoding = encoding;
            input.Position += Signature.Length;
            long firstGroup = input.Position;
            int firstCode = input.ReadByte();
            int secondByte = input.ReadByte();
            input.Position = firstGroup;
            if (firstCode != 0 || secondByte < 0)
            {
                throw ReadError(firstGroup);
            }

            legacyGroupCodes = secondByte != 0;
            reader = new BinaryReader(input, encoding, leaveOpen);
        }

        public override string ReadLine()
        {
            if (finished)
            {
                return null;
            }

            long position = reader.BaseStream.Position;
            try
            {
                if (pendingCode is int code)
                {
                    pendingCode = null;
                    string value = ReadValue(code, position);
                    finished = code == 0 && value == "EOF";
                    return value;
                }

                int firstByte = reader.BaseStream.ReadByte();
                if (firstByte < 0)
                {
                    return null;
                }

                code = legacyGroupCodes ? firstByte : firstByte | (reader.ReadByte() << 8);
                if (legacyGroupCodes && code == byte.MaxValue)
                {
                    code = reader.ReadUInt16();
                }

                pendingCode = code;
                return code.ToString(CultureInfo.InvariantCulture);
            }
            catch (EndOfStreamException error)
            {
                throw ReadError(position, error);
            }
        }

        private string ReadValue(int code, long position)
        {
            return code switch
            {
                (>= 0 and <= 9) or (>= 100 and <= 102) or 105 or (>= 300 and <= 309) or (>= 320 and <= 369)
                    or (>= 390 and <= 399) or (>= 410 and <= 419) or (>= 430 and <= 439) or (>= 470 and <= 481)
                    or (>= 1000 and <= 1003) or (>= 1005 and <= 1009) => ReadText(position),
                (>= 10 and <= 59) or (>= 110 and <= 149) or (>= 210 and <= 239) or (>= 460 and <= 469) or (>= 1010 and <= 1059)
                    => reader.ReadDouble().ToString("R", CultureInfo.InvariantCulture),
                (>= 60 and <= 79) or (>= 170 and <= 179) or (>= 270 and <= 289) or (>= 370 and <= 389)
                    or (>= 400 and <= 409) or (>= 1060 and <= 1070) => reader.ReadInt16().ToString(CultureInfo.InvariantCulture),
                (>= 90 and <= 99) or (>= 420 and <= 429) or (>= 440 and <= 459) or 1071
                    => reader.ReadInt32().ToString(CultureInfo.InvariantCulture),
                >= 160 and <= 169 => reader.ReadInt64().ToString(CultureInfo.InvariantCulture),
                >= 290 and <= 299 => reader.ReadByte().ToString(CultureInfo.InvariantCulture),
                (>= 310 and <= 319) or 1004 => ReadChunk(),
                _ => throw ReadError(position)
            };
        }

        private string ReadText(long position)
        {
            int count = 0;
            for (byte next; (next = reader.ReadByte()) != 0;)
            {
                if (count >= textBuffer.Length)
                {
                    throw ReadError(position);
                }

                textBuffer[count++] = next;
            }
            return encoding.GetString(textBuffer, 0, count);
        }

        private string ReadChunk()
        {
            Span<byte> chunk = stackalloc byte[reader.ReadByte()];
            reader.BaseStream.ReadExactly(chunk);
            return Convert.ToHexString(chunk);
        }

        private static InvalidDataException ReadError(long position, Exception? inner = null)
        {
            return new(string.Format(CultureInfo.CurrentCulture, LocalizedText.Get("DxfImport.InvalidBinary"), position), inner);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                reader.Dispose();
            }

            base.Dispose(disposing);
        }
    }
}
