using SteelsCAM.CadCam.Shared.Core;
using System;
using System.IO;
using Xunit;

namespace SteelsCAM.Tests
{
    /// <summary>Jpeg density tests.</summary>
    public sealed class JpegDensityTests
    {
        /// <summary>Jpeg start marker requires two bytes in order.</summary>
        [Theory]
        [InlineData("FFD8", true)]
        [InlineData("FFFF", false)]
        [InlineData("FF", false)]
        [InlineData("D8FF", false)]
        public void JpegStartMarkerRequiresTwoBytesInOrder(string header, bool expected)
        {
            using MemoryStream stream = new(Convert.FromHexString(header));

            Assert.Equal(expected, JpegDensity.ReadStartMarker(stream));
            if (expected)
            {
                Assert.Equal(2, stream.Position);
            }
        }

        /// <summary>Reads explicit jfif density.</summary>
        [Theory]
        [InlineData(1, 72, 96, 72.0, 96.0)]
        [InlineData(2, 100, 80, 254.0, 203.2)]
        public void ReadsExplicitJfifDensity(byte units, byte horizontal, byte vertical, double x, double y)
        {
            byte[] header = [0xff, 0xd8, 0xff, 0xe0, 0, 16, 74, 70, 73, 70, 0, 1, 1, units, 0, horizontal, 0, vertical, 0, 0];
            using MemoryStream stream = new(header);

            (double X, double Y)? density = JpegDensity.Read(stream);

            _ = Assert.NotNull(density);
            Assert.Equal(x, density.Value.X, 4);
            Assert.Equal(y, density.Value.Y, 4);
        }

        /// <summary>Reads exif density ahead of jfif density.</summary>
        [Fact]
        public void ReadsExifDensityAheadOfJfifDensity()
        {
            const string jfif = "FFD8FFE000104A46494600010101004800480000";
            const string littleEndianExif = "FFE1004A45786966000049492A000800000003001A01050001000000320000001B010500010000003A00000028010300010000000200000000000000F000000001000000C000000001000000";
            using MemoryStream stream = new(Convert.FromHexString(jfif + littleEndianExif));

            Assert.Equal((240.0, 192.0), JpegDensity.Read(stream));
        }

        /// <summary>Leaves density unset when it is unspecified or truncated.</summary>
        [Theory]
        [InlineData("FFD8FFE000104A46494600010100000100010000")]
        [InlineData("FFD8FFE10048457869660000")]
        [InlineData("FFFF")]
        public void LeavesDensityUnsetWhenItIsUnspecifiedOrTruncated(string header)
        {
            using MemoryStream stream = new(Convert.FromHexString(header));

            Assert.Null(JpegDensity.Read(stream));
        }
    }
}
