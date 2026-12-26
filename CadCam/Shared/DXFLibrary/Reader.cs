using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ImportExport;
using SteelsFab.Data;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading;
using SteelsFab.Localization;

namespace SteelsFab.CadCam.Shared.DXFLibrary
{
    internal partial class Reader : IDisposable
    {
        private const int HeaderProbeBytes = 64 * 1024;
        private static readonly Encoding LegacyEncoding = CodePagesEncodingProvider.Instance.GetEncoding(1252) ?? Encoding.Latin1;

        private readonly List<string> texts = [];
        // Retain the common groups even when an entity-specific reader has no use for them.
        private readonly Dictionary<int, EntityDisplayAttributes> entityAttributes = [];
        private EntityDisplayAttributes? currentEntityAttributes;
        private int entityAttributeOffset;
        private bool readingProductionRole;

        public Document D { get; } = new();

        private bool isFinished;

        private readonly int linesPerBlock = 100000;

        private int blockNumber;

        private Stream? otherStream;

        private TextReader? textReader;
        private bool leaveOpen;
        private CancellationToken readCancellation;

        private int currentLine;


        public int FileLineNumber => ((blockNumber - 1) * linesPerBlock) + CurrentLineNumber;

        public int CurrentLineNumber
        {
            get => currentLine;
            set
            {
                readCancellation.ThrowIfCancellationRequested();
                currentLine = value;
            }
        }

        public string ReadCurrentLine()
        {
            return ReadCurrentLineUntrimmed().Trim();
        }

        public string ReadCurrentLineUntrimmed()
        {
            if (CurrentLineNumber >= texts.Count)
            {
                CurrentLineNumber -= texts.Count;
                if (isFinished || !ReadLines())
                {
                    throw new InvalidDataException("The DXF file ended before its EOF marker.");
                }
            }
            return texts[CurrentLineNumber];
        }

        public string ReadNextLine()
        {
            int num = CurrentLineNumber + 1;
            if (num >= texts.Count)
            {
                CurrentLineNumber = texts.Count - CurrentLineNumber - 1;
                string item = texts[^1];
                if (isFinished || !ReadLines())
                {
                    throw new InvalidDataException("The DXF file ended before its EOF marker.");
                }
                if (CurrentLineNumber == 0)
                {
                    texts.Insert(0, item);
                    entityAttributeOffset = 1;
                }
            }
            return CurrentLineNumber + 1 >= texts.Count
                ? throw new InvalidDataException("The DXF file ended before its EOF marker.")
                : texts[CurrentLineNumber + 1];
        }

        internal EntityDisplayAttributes? CurrentEntityAttributes =>
            entityAttributes.GetValueOrDefault(CurrentLineNumber - entityAttributeOffset);

        internal void Initialize(string path, CancellationToken cancellationToken)
        {
            readCancellation = cancellationToken;
            readCancellation.ThrowIfCancellationRequested();
            otherStream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            _ = ReadLines();
        }

        public static Document Read(Stream stream, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(stream);

            using Reader reader = new() { otherStream = stream, leaveOpen = true, readCancellation = cancellationToken };
            _ = reader.ReadLines();
            bool valid = reader.ReadDrawing();
            cancellationToken.ThrowIfCancellationRequested();
            return !valid ? throw new InvalidDataException("The file is not a supported DXF drawing.") : reader.D;
        }

        public bool ReadLines()
        {
            readCancellation.ThrowIfCancellationRequested();
            if (isFinished)
            {
                return false;
            }
            textReader ??= OpenGroupReader(otherStream ?? throw new InvalidOperationException());
            texts.Clear();
            entityAttributes.Clear();
            entityAttributeOffset = 0;
            while (texts.Count < linesPerBlock)
            {
                readCancellation.ThrowIfCancellationRequested();
                string? code = textReader.ReadLine();
                if (code == null)
                {
                    break;
                }

                if (string.IsNullOrWhiteSpace(code))
                {
                    continue;
                }

                readCancellation.ThrowIfCancellationRequested();
                string? value = textReader.ReadLine();
                if (value == null)
                {
                    break;
                }

                CaptureEntityAttributes(code.AsSpan().Trim(), value.AsSpan().Trim());
                texts.Add(code);
                texts.Add(value);
            }
            if (texts.Count < linesPerBlock)
            {
                CloseFile();
            }

            if (texts.Count > 0)
            {
                blockNumber++;
            }
            return texts.Count > 0;
        }

        private void CaptureEntityAttributes(ReadOnlySpan<char> code, ReadOnlySpan<char> value)
        {
            switch (code)
            {
                case "0":
                    currentEntityAttributes = new EntityDisplayAttributes();
                    entityAttributes.Add(texts.Count, currentEntityAttributes);
                    readingProductionRole = false;
                    break;
                case "8" when currentEntityAttributes != null:
                    currentEntityAttributes.Layer = value.ToString();
                    break;
                case "6" when currentEntityAttributes != null:
                    currentEntityAttributes.Linetype = value.ToString();
                    break;
                case "48" when currentEntityAttributes != null:
                    currentEntityAttributes.LinetypeScale = double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture,
                        out double scale) ? scale : double.NaN;
                    break;
                case "60" when currentEntityAttributes != null:
                    currentEntityAttributes.Invisible = IsNonzero(value);
                    break;
                case "62" when currentEntityAttributes != null:
                    if (short.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out short color))
                    {
                        currentEntityAttributes.LayerOff = color < 0;
                        int index = Math.Abs((int)color);
                        if (index <= DxfColor.ByLayer)
                        {
                            currentEntityAttributes.ColorIndex = (short)index;
                        }
                    }
                    break;
                case "420" when currentEntityAttributes != null:
                    if (TryReadTrueColor(value, out int rgb))
                    {
                        currentEntityAttributes.TrueColor = rgb;
                    }

                    break;
                case "67" when currentEntityAttributes != null:
                    currentEntityAttributes.PaperSpace = IsNonzero(value);
                    break;
                case "1001":
                    readingProductionRole = value.SequenceEqual(EntityDisplayAttributes.ProductionRoleApplication)
                        || value.SequenceEqual(EntityDisplayAttributes.OriginalProductionRoleApplication);
                    break;
                case "1070" when currentEntityAttributes != null && readingProductionRole:
                    currentEntityAttributes.ProductionRole = short.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out short role)
                        && Enum.IsDefined((ProductionRole)role)
                        ? (ProductionRole)role
                        : ProductionRole.Excluded;

                    readingProductionRole = false;
                    break;
                default:
                    break;
            }

            static bool IsNonzero(ReadOnlySpan<char> flag)
            {
                return short.TryParse(flag, NumberStyles.Integer, CultureInfo.InvariantCulture, out short number) && number != 0;
            }
        }

        internal static bool TryReadTrueColor(ReadOnlySpan<char> value, out int rgb)
        {
            bool read = int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out rgb);
            // Writers may use the high byte as a color flag. The low three bytes contain RGB.
            rgb &= 0xFFFFFF;
            return read;
        }

        private TextReader OpenGroupReader(Stream stream)
        {
            if (!stream.CanSeek)
            {
                return new StreamReader(stream, LegacyEncoding, true, 1024, leaveOpen: true);
            }

            long start = stream.Position;
            byte[] bytes = new byte[HeaderProbeBytes];
            int length = 0;
            try
            {
                while (length < bytes.Length)
                {
                    readCancellation.ThrowIfCancellationRequested();
                    int count = stream.Read(bytes.AsSpan(length));
                    if (count == 0)
                    {
                        break;
                    }

                    length += count;
                }
            }
            finally
            {
                stream.Position = start;
            }

            readCancellation.ThrowIfCancellationRequested();
            bool binary = bytes.AsSpan(0, length).StartsWith(BinaryDxfReader.Signature);
            using MemoryStream? probeStream = binary ? new MemoryStream(bytes, 0, length) : null;
            using TextReader probe = probeStream == null
                ? new StringReader(Encoding.Latin1.GetString(bytes, 0, length))
                : new BinaryDxfReader(probeStream, Encoding.Latin1, leaveOpen: true);
            Encoding encoding = ReadDrawingEncoding(probe);
            return binary ? new BinaryDxfReader(stream, encoding, leaveOpen: true)
                : new StreamReader(stream, encoding, true, 1024, leaveOpen: true);
        }

        private static Encoding ReadDrawingEncoding(TextReader probe)
        {
            // Group codes and the two header declarations use ASCII even when drawing text uses a different code page.
            string? variable = null;
            Encoding? declared = null;
            bool legacySteelCam = false;
            while (probe.ReadLine() is string code)
            {
                if (string.IsNullOrWhiteSpace(code))
                {
                    continue;
                }

                string? value = probe.ReadLine()?.Trim();
                code = code.Trim();
                if (code == "0")
                {
                    if (value == "SECTION" && probe.ReadLine()?.Trim() == "2" && probe.ReadLine()?.Trim() == "HEADER")
                    {
                        continue;
                    }

                    break;
                }
                switch (code)
                {
                    case "999":
                        legacySteelCam |= value?.StartsWith(Common.DXFCREATEDBY, StringComparison.OrdinalIgnoreCase) == true
                            || value?.StartsWith($"Created By {ProductIdentity.Name} V", StringComparison.OrdinalIgnoreCase) == true;
                        continue;
                    case "9":
                        variable = value;
                        continue;
                    case "1" when variable == "$ACADVER":
                        if (value is { Length: 6 } && value.StartsWith("AC", StringComparison.Ordinal)
                            && int.TryParse(value.AsSpan(2), NumberStyles.None, CultureInfo.InvariantCulture, out int version)
                            && version >= 1021)
                        {
                            return Encoding.UTF8;
                        }

                        break;
                    case "3" when variable == "$DWGCODEPAGE":
                        declared = ReadCodePage(value);
                        break;
                    default:
                        break;
                }
                variable = null;
            }
            return declared ?? (legacySteelCam ? Encoding.UTF8 : LegacyEncoding);
        }

        private static Encoding? ReadCodePage(string? value)
        {
            if (value == null)
            {
                return null;
            }

            int prefixLength = value.StartsWith("ANSI_", StringComparison.OrdinalIgnoreCase) ? 5
                : value.StartsWith("DOS", StringComparison.OrdinalIgnoreCase) ? 3 : 0;
            return prefixLength > 0
                && int.TryParse(value.AsSpan(prefixLength), NumberStyles.None, CultureInfo.InvariantCulture, out int codePage)
                && codePage is > 0 and <= ushort.MaxValue
                ? CodePagesEncodingProvider.Instance.GetEncoding(codePage) : null;
        }

        public void CloseFile()
        {
            isFinished = true;
            TextReader? groupReader = textReader;
            Stream? input = otherStream;
            textReader = null;
            otherStream = null;
            try
            {
                groupReader?.Dispose();
            }
            finally
            {
                if (!leaveOpen)
                {
                    input?.Dispose();
                }
            }
        }

        internal bool ReadDxfContents()
        {
            bool readable = ReadDrawing();
            readCancellation.ThrowIfCancellationRequested();
            return readable;
        }

        private bool ReadDrawing()
        {
            readCancellation.ThrowIfCancellationRequested();
            while (true)
            {
                if (IsStartElement())
                {
                    if (IsSectionByNextLine(CommonEnums.EDXFSections.SECTION))
                    {
                        IncreaseCurrentLineNumberBy2();
                        switch (Section.ReadSection(this))
                        {
                            case Header header:
                                D.SetHeader(Header.ReadHeader(this, header));
                                break;
                            case Tables tables:
                                D.SetTables(Tables.ReadTables(this, tables));
                                break;
                            case Blocks blocks:
                                D.SetBlocks(Blocks.ReadBlocks(this, blocks));
                                break;
                            case Entities entities:
                                D.SetEntities(Entities.ReadEntities(this, entities));
                                break;
                            default:
                                break;
                        }
                    }
                    else if (IsSectionByNextLine(CommonEnums.EDXFSections.EOF))
                    {
                        return true;
                    }
                    IncreaseCurrentLineNumberBy1();
                }
                else
                {
                    if (!IsCommentGroup())
                    {
                        break;
                    }
                    IncreaseCurrentLineNumberBy1();
                    D.CreatedBy = ReadCurrentLine();
                    IncreaseCurrentLineNumberBy1();
                }
            }
            return false;
        }

        static partial void ReportReadError(Exception error);

        internal static float ReadSingle(string value)
        {
            return float.Parse(value, NumberStyles.Float, CultureInfo.InvariantCulture);
        }

        internal static bool TryReadDouble(string value, out double number)
        {
            return double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out number);
        }

        internal double ReadFiniteCoordinate(string entity, string value)
        {
            return !TryReadDouble(value, out double coordinate) || !double.IsFinite(coordinate)
                ? throw InvalidCoordinate(entity, FileLineNumber, value)
                : coordinate;
        }

        internal static InvalidDataException InvalidCoordinate(string entity, int line, string value)
        {
            return new(string.Format(CultureInfo.CurrentCulture, LocalizedText.GetRequired("DxfImport.InvalidCoordinate"), entity, line, value));
        }

        internal void RequireZeroDepth(string entity, string value)
        {
            if (ReadFiniteCoordinate(entity, value) != 0)
            {
                throw new InvalidDataException(string.Format(CultureInfo.CurrentCulture,
                    LocalizedText.GetRequired("DxfImport.EntityDepth"), entity, FileLineNumber));
            }
        }

        internal void RequireZeroPolylineWidth(string entity, string value)
        {
            if (ReadFiniteCoordinate(entity, value) != 0)
            {
                throw new InvalidDataException(string.Format(CultureInfo.CurrentCulture,
                    LocalizedText.GetRequired("DxfImport.PolylineWidth"), entity, FileLineNumber));
            }
        }

        internal static InvalidDataException InvalidPolyline(string entity, int line)
        {
            return new(string.Format(CultureInfo.CurrentCulture, LocalizedText.GetRequired("DxfImport.PolylineDefinition"), entity, line));
        }

        private bool IsCommentGroup()
        {
            return ReadCurrentLine() == "999";
        }

        public bool IsSectionByNextLine(CommonEnums.EDXFSections dxfSections)
        {
            return ReadNextLine() == dxfSections.ToString();
        }

        public bool IsSectionByCurrentLine(CommonEnums.EDXFSections dxfSections)
        {
            string text = dxfSections.ToString();
            return ReadCurrentLine().Length == text.Length && ReadCurrentLine() == text;
        }

        public bool IsElementNumberOnCurrentLine(CommonEnums.EDXFSections dxfSections)
        {
            string currentLineString = ReadCurrentLine();
            int num = (int)dxfSections;
            return currentLineString == num.ToString(CultureInfo.InvariantCulture);
        }

        public bool IsStartElement()
        {
            return ReadCurrentLine() == Convert.ToString(Convert.ToInt16(CommonEnums.EDXFCodes.STARTELEMENT0, CultureInfo.InvariantCulture), CultureInfo.InvariantCulture);
        }

        public void ThrowExceptionIfEOFBeforeExpected()
        {
            if (IsSectionByCurrentLine(CommonEnums.EDXFSections.EOF))
            {
                throw new InvalidDataException("The DXF section ended before ENDSEC.");
            }
        }

        public bool IsEndSection()
        {
            return ReadCurrentLine() == "ENDSEC";
        }

        public bool IsExtendedData()
        {
            if (Expressions.NumericRegex.IsMatch(ReadCurrentLine()))
            {
                if (!int.TryParse(ReadCurrentLine(), out int result))
                {
                    return false;
                }
                if (result is > 999 and < 1072)
                {
                    return true;
                }
            }
            return false;
        }

        public void IncreaseCurrentLineNumberBy2()
        {
            CurrentLineNumber += 2;
        }

        public void IncreaseCurrentLineNumberBy1()
        {
            CurrentLineNumber++;
        }

        internal static void GetPointsFromComment(string? comment, out PointF pointF, out PointF otherPointF, out PointF secondPointF)
        {
            pointF = otherPointF = secondPointF = PointF.Empty;
            if (string.IsNullOrEmpty(comment))
            {
                return;
            }
            char[] symbols = [':', ','];
            try
            {
                string[] array = comment.Split(['|'], StringSplitOptions.RemoveEmptyEntries);
                if (array.Length <= 0)
                {
                    return;
                }
                if (array.Length > 0)
                {
                    string[]? firstParts = SplitLine(array[0], symbols);
                    if (firstParts?.Length >= 3)
                    {
                        float x = ReadSingle(firstParts[1]);
                        float y = ReadSingle(firstParts[2]);
                        pointF = new PointF(x, y);
                    }
                }
                if (array.Length > 1)
                {
                    string[]? secondParts = SplitLine(array[1], symbols);
                    if (secondParts?.Length >= 3)
                    {
                        float x2 = ReadSingle(secondParts[1]);
                        float y2 = ReadSingle(secondParts[2]);
                        otherPointF = new PointF(x2, y2);
                    }
                }
                if (array.Length > 2)
                {
                    string[]? thirdParts = SplitLine(array[2], symbols);
                    if (thirdParts?.Length >= 3)
                    {
                        float x3 = ReadSingle(thirdParts[1]);
                        float y3 = ReadSingle(thirdParts[2]);
                        secondPointF = new PointF(x3, y3);
                    }
                }
            }
            catch (FormatException error)
            {
                ReportReadError(error);
            }
        }

        private static string[]? SplitLine(string line, char[] symbols)
        {
            return !string.IsNullOrEmpty(line) ? line.Split(symbols, StringSplitOptions.RemoveEmptyEntries) : null;
        }

        public void Dispose()
        {
            Dispose(disposing: true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                CloseFile();
            }
        }
    }
}
