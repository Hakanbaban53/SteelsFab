using SteelsCAM.Pipe.Editors;
using SteelsCAM.Pipe.Geometry;
using System.IO;
using Xunit;

namespace SteelsCAM.Tests
{
    /// <summary>Pipe draft tests.</summary>
    public sealed class PipeDraftTests
    {
        /// <summary>Pipe draft round trips dimensions and branches.</summary>
        [Fact]
        public void PipeDraftRoundTripsDimensionsAndBranches()
        {
            PipeDraft draft = new()
            {
                Editor = 9,
                Values = [0, 200, 6, 1000, 0, 350, 0, 37, 120, 4, 80, 4, 0, 350, 4, 50, 3],
                Branches = [new VesselRadialPipes(80, 120, 350, 0, 37), new VesselRadialPipes(50, 90, 700, 120, 90)]
            };
            string directory = Directory.CreateTempSubdirectory("steelscam-pipe-draft-").FullName;
            string path = Path.Combine(directory, "multi-branch.pipe");
            try
            {
                PipeDraftFile.Save(path, draft);
                PipeDraft reopened = PipeDraftFile.Load(path);

                Assert.Equal(draft.Editor, reopened.Editor);
                Assert.Equal(draft.Values, reopened.Values);
                Assert.Collection(reopened.Branches,
                    first => Assert.Equal((80, 120, 350, 0, 37),
                        (first.B, first.C, first.D, first.Vz, first.Ang)),
                    second => Assert.Equal((50, 90, 700, 120, 90),
                        (second.B, second.C, second.D, second.Vz, second.Ang)));
            }
            finally
            {
                Directory.Delete(directory, recursive: true);
            }
        }

        /// <summary>Pipe draft rejects an unknown editor.</summary>
        [Fact]
        public void PipeDraftRejectsAnUnknownEditor()
        {
            string directory = Directory.CreateTempSubdirectory("steelscam-pipe-draft-editor-").FullName;
            string path = Path.Combine(directory, "invalid.pipejob");
            try
            {
                File.WriteAllText(path, /*lang=json,strict*/ "{\"Version\":1,\"Editor\":99,\"Values\":[]}");
                _ = Assert.Throws<InvalidDataException>(() => PipeDraftFile.Load(path));
            }
            finally
            {
                Directory.Delete(directory, recursive: true);
            }
        }

        /// <summary>Pipe draft rejects non finite dimensions.</summary>
        [Fact]
        public void PipeDraftRejectsNonFiniteDimensions()
        {
            string directory = Directory.CreateTempSubdirectory("steelscam-pipe-draft-invalid-").FullName;
            string path = Path.Combine(directory, "invalid.pipe");
            try
            {
                File.WriteAllText(path, /*lang=json,strict*/ "{\"Version\":1,\"Editor\":2,\"Values\":[0,\"NaN\"]}");
                _ = Assert.Throws<InvalidDataException>(() => PipeDraftFile.Load(path));
            }
            finally
            {
                Directory.Delete(directory, recursive: true);
            }
        }
    }
}
