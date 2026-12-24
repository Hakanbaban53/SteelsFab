using SteelsCAM.CadCam.Shared.Core;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading;
using SteelsCAM.CadCam.Shared.DXFLibrary;
using netDxf.Units;
using Xunit;

namespace SteelsCAM.Tests
{
    /// <summary>Dxf read cancellation tests.</summary>
    public sealed class DxfReadCancellationTests
    {
        /// <summary>Stops reading after cancellation.</summary>
        [Theory]
        [InlineData(false, 8192)]
        [InlineData(false, 120_000)]
        [InlineData(true, 120_000)]
        public void StopsReadingAfterCancellation(bool binary, int cancelAtByte)
        {
            using CancellationTokenSource cancellation = CancellationTokenSource.CreateLinkedTokenSource(TestContext.Current.CancellationToken);
            using CancellingStream input = new(CreateDrawing(binary), cancellation, cancelAtByte);

            OperationCanceledException error = Assert.Throws<OperationCanceledException>(() => Reader.Read(input, cancellation.Token));

            Assert.Equal(cancellation.Token, error.CancellationToken);
            Assert.True(input.CanRead);
            Assert.InRange(input.BytesReadAfterCancel, 0, 128);
        }

        /// <summary>Reads entities and layer across the chunk boundary.</summary>
        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void ReadsEntitiesAndLayerAcrossTheChunkBoundary(bool binary)
        {
            using MemoryStream input = new(CreateDrawing(binary));
            ArrayList entities = Reader.Read(input, TestContext.Current.CancellationToken).Entities.GetChildren();

            Assert.Equal(20_000, entities.Count);
            Line line = Assert.IsType<Line>(entities[8_332]);
            Assert.Equal("Plates", line.DisplayAttributes?.Layer);
            Assert.Equal(100_000, line.SourceLine);
        }

        /// <summary>Disposing reader releases an owned file with unread groups.</summary>
        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void DisposingReaderReleasesAnOwnedFileWithUnreadGroups(bool binary)
        {
            DirectoryInfo temporary = Directory.CreateTempSubdirectory("steelscam-dxf-dispose-");
            try
            {
                string path = Path.Combine(temporary.FullName, "drawing.dxf");
                File.WriteAllBytes(path, CreateDrawing(binary));
                using (Reader reader = new())
                {
                    reader.Initialize(path, TestContext.Current.CancellationToken);
                    Assert.True(reader.IsStartElement());
                }
                using FileStream exclusive = File.Open(path, FileMode.Open, FileAccess.ReadWrite, FileShare.None);
                Assert.True(exclusive.CanRead);
            }
            finally
            {
                temporary.Delete(recursive: true);
            }
        }

        /// <summary>Truncated drawing leaves caller stream open.</summary>
        [Fact]
        public void TruncatedDrawingLeavesCallerStreamOpen()
        {
            using MemoryStream input = new("0\nSECTION\n2\nENTITIES\n0\nLINE\n8\n"u8.ToArray());

            _ = Assert.Throws<InvalidDataException>(() => Reader.Read(input, TestContext.Current.CancellationToken));
            Assert.True(input.CanRead);
        }

        /// <summary>Cancellation during unit selection discards the parsed drawing.</summary>
        [Fact]
        public void CancellationDuringUnitSelectionDiscardsTheParsedDrawing()
        {
            using CancellationTokenSource cancellation = CancellationTokenSource.CreateLinkedTokenSource(TestContext.Current.CancellationToken);
            DirectoryInfo temporary = Directory.CreateTempSubdirectory("steelscam-dxf-cancel-");
            try
            {
                string path = Path.Combine(temporary.FullName, "unitless.dxf");
                File.WriteAllText(path, "0\nSECTION\n2\nENTITIES\n0\nLINE\n8\nPlates\n10\n0\n20\n0\n11\n5\n21\n5\n0\nENDSEC\n0\nEOF\n");
                DXFImportExportExtended importer = new(CommonEnums.EMeasurementUnit.MM) { CancellationToken_0 = cancellation.Token };

                List<IDrawObject> result = importer.Open(path, reportInvalidFormat: false, (bounds, units) =>
                {
                    cancellation.Cancel();
                    return DrawingUnits.Millimeters;
                });

                Assert.True(cancellation.IsCancellationRequested);
                Assert.Empty(result);
            }
            finally
            {
                temporary.Delete(recursive: true);
            }
        }

        private static byte[] CreateDrawing(bool binary)
        {
            using MemoryStream output = new();
            using BinaryWriter writer = new(output, Encoding.ASCII, leaveOpen: true);
            if (binary)
            {
                writer.Write("AutoCAD Binary DXF\r\n\u001a\0"u8);
            }

            Text(0, "SECTION");
            Text(2, "HEADER");
            Text(9, "$ACADVER");
            Text(1, "AC1009");
            Text(0, "ENDSEC");
            Text(0, "SECTION");
            Text(2, "ENTITIES");
            for (int i = 0; i < 20_000; i++)
            {
                Text(0, "LINE");
                Text(8, "Plates");
                Coordinate(10, 0);
                Coordinate(20, 0);
                Coordinate(11, 5);
                Coordinate(21, 5);
            }
            Text(0, "ENDSEC");
            Text(0, "EOF");
            return output.ToArray();

            void Text(byte code, string value)
            {
                if (binary)
                {
                    writer.Write(code);
                    writer.Write(Encoding.ASCII.GetBytes(value));
                    writer.Write((byte)0);
                }
                else
                {
                    writer.Write(Encoding.ASCII.GetBytes(FormattableString.Invariant($"{code}\n{value}\n")));
                }
            }

            void Coordinate(byte code, int value)
            {
                if (binary)
                {
                    writer.Write(code);
                    writer.Write((double)value);
                }
                else
                {
                    Text(code, value.ToString(CultureInfo.InvariantCulture));
                }
            }
        }

        private sealed class CancellingStream(byte[] data, CancellationTokenSource cancellation, int cancelAtByte) : Stream
        {
            private readonly MemoryStream stream = new(data);

            public override bool CanRead => stream.CanRead;
            public override bool CanSeek => stream.CanSeek;
            public override bool CanWrite => false;
            public override long Length => stream.Length;
            public override long Position { get => stream.Position; set => stream.Position = value; }
            public override long Seek(long offset, SeekOrigin origin)
            {
                return stream.Seek(offset, origin);
            }

            public override void Flush() { }
            public override void SetLength(long value)
            {
                throw new NotSupportedException();
            }

            public override void Write(byte[] buffer, int offset, int count)
            {
                throw new NotSupportedException();
            }

            public long BytesReadAfterCancel { get; private set; }

            public override int Read(byte[] buffer, int offset, int count)
            {
                return Read(buffer.AsSpan(offset, count));
            }

            public override int Read(Span<byte> buffer)
            {
                int count = stream.Read(buffer[..Math.Min(buffer.Length, 4096)]);
                RecordRead(count);
                return count;
            }

            public override int ReadByte()
            {
                int value = stream.ReadByte();
                if (value >= 0)
                {
                    RecordRead(1);
                }

                return value;
            }

            protected override void Dispose(bool disposing)
            {
                if (disposing)
                {
                    stream.Dispose();
                }

                base.Dispose(disposing);
            }

            private void RecordRead(int count)
            {
                if (cancellation.IsCancellationRequested)
                {
                    BytesReadAfterCancel += count;
                }
                else if (Position >= cancelAtByte)
                {
                    cancellation.Cancel();
                }
            }
        }
    }
}
