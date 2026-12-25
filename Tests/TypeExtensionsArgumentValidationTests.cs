using SteelsFab.CadCam.Shared.Core;
using System;
using Xunit;

namespace SteelsFab.Tests
{
    /// <summary>Validates arguments for drawing-object collection helpers.</summary>
    public sealed class TypeExtensionsArgumentValidationTests
    {
        /// <summary>Rejects a missing list before filtering close-shape drawing objects.</summary>
        [Fact]
        public void FilterCloseShapeDrawingObjectsRejectsNullList()
        {
            _ = Assert.Throws<ArgumentNullException>(() => TypeExtensions.FilterCloseShapeIDrawObjects(null!));
        }
    }
}
