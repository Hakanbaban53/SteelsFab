using System.Collections.Generic;
using System.Reflection;
using SteelsCAM.CadCam;
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.DrawingGeometry;
using Xunit;

namespace SteelsCAM.Tests
{
    public class LastCutEdgeLeadPointTests
    {
        [Theory]
        [InlineData("Method38")]
        [InlineData("Method39")]
        public void ACopyWithoutATargetShapeHasNoNeighbouringSide(string neighbourLookup)
        {
            var copy = (LastCutEdgeLeadPoint)new LastCutEdgeLeadPoint().Clone();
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
