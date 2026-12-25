using SteelsFab.CadCam.Shared.Core;
using System;
using Xunit;

namespace SteelsFab.Tests
{
    /// <summary>Validates arguments for spatial index operations.</summary>
    public sealed class RTreeArgumentValidationTests
    {
        /// <summary>Rejects a missing node before inserting it into the spatial index.</summary>
        [Fact]
        public void InsertRejectsNullNode()
        {
            RTree tree = new();

            _ = Assert.Throws<ArgumentNullException>(() => tree.Insert(null!));
        }
    }
}
