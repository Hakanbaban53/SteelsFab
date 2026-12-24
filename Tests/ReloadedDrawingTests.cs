using System;
using System.IO;
using System.Linq;
using SteelsCAM.CadCam;
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.DrawingGeometry;
using ProtoBuf;
using Xunit;

namespace SteelsCAM.Tests
{
    /// <summary>Protobuf stores no empty lists and skips field initializers when it loads.</summary>
    public sealed class ReloadedDrawingTests
    {
        [Fact]
        public void ReloadedContoursCanStillBeOrderedForCutting()
        {
            ProtoBufInitializer.Init();
            CloseShapeTool contour = Reload(CloseShapeTool.CreateCloseShapeFromDrawObject(CircleTool.GetCircle(new CircleParameter(new UnitPoint(0, 0), 5))));

            Assert.NotNull(contour.Children);
            Assert.Empty(contour.Children);
        }

        [Fact]
        public void ReloadedBevelLeadsKeepTheirContours()
        {
            ProtoBufInitializer.Init();
            BevelCloseShapeLeadPoint bevel = new();
            bevel.LeadPointsObjectsCollection.Add([Line()]);
            Assert.Single(Assert.Single(Reload(bevel).LeadPointsObjectsCollection));

            LastCutCloseShapeLeadPoint lastCut = new();
            Set(lastCut, nameof(lastCut.TopLeadPointsObjectsCollection), 1);
            Set(lastCut, nameof(lastCut.SideLeadPointsObjectsCollection), 2);
            Set(lastCut, nameof(lastCut.BottomLeadPointsObjectsCollection), 3);
            LastCutCloseShapeLeadPoint loaded = Reload(lastCut);

            Assert.Single(loaded.TopLeadPointsObjectsCollection);
            Assert.Equal(2, loaded.SideLeadPointsObjectsCollection.Count);
            Assert.Equal(3, loaded.BottomLeadPointsObjectsCollection.Count);
        }

        private static void Set(LastCutCloseShapeLeadPoint lead, string name, int contours)
        {
            typeof(LastCutCloseShapeLeadPoint).GetProperty(name)!.SetValue(lead,
                Enumerable.Range(0, contours).Select(_ => new System.Collections.Generic.List<IDrawObject> { Line() }).ToList());
        }

        private static LineTool Line()
        {
            return LineTool.GetLine(new LineParameter(new UnitPoint(0, 0), new UnitPoint(10, 0)));
        }

        private static T Reload<T>(T value)
        {
            using MemoryStream stream = new();
            Serializer.Serialize(stream, value);
            stream.Position = 0;
            return Serializer.Deserialize<T>(stream);
        }
    }
}
