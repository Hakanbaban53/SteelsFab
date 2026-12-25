using SteelsFab.CadCam.Shared.Core;
using System.Collections.Generic;
using System.Reflection;
using SteelsFab.CadCam.CAM.Lead;
using Xunit;

namespace SteelsFab.Tests
{
    public class LastCutEdgeLeadPointTests
    {
        [Theory]
        [InlineData("GetPreviousCloseShapeLastObject")]
        [InlineData("GetNextCloseShapeFirstObject")]
        public void ACopyWithoutATargetShapeHasNoNeighbouringSide(string neighbourLookup)
        {
            LastCutEdgeLeadPoint copy = (LastCutEdgeLeadPoint)new LastCutEdgeLeadPoint().Clone();
            PropertyInfo lastCutShapes = typeof(LastCutEdgeLeadPoint).GetProperty("MLastCutCloseShapes", BindingFlags.NonPublic | BindingFlags.Static)!;
            object? previous = lastCutShapes.GetValue(null);
            try
            {
                lastCutShapes.SetValue(null, new List<CloseShapeTool> { CloseShapeTool.GetClosedShape(new CloseShapeParameter()) });

                Assert.Null(copy.OriginalTargetCloseShape);
                Assert.Null(typeof(LastCutEdgeLeadPoint).GetMethod(neighbourLookup, BindingFlags.NonPublic | BindingFlags.Instance)!.Invoke(copy, null));
            }
            finally
            {
                lastCutShapes.SetValue(null, previous);
            }
        }
    }
}
