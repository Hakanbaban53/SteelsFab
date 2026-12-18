using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Avalonia.Headless;
using SteelsCAM.Pipe;
using Xunit;

namespace SteelsCAM.Tests;

public sealed class PipeDraftTests
{
    [Fact]
    public void PipeDraftRoundTripsDimensionsAndBranches()
    {
        var draft = new PipeDraft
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
            var reopened = PipeDraftFile.Load(path);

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

    [Fact]
    public void PipeDraftRejectsNonFiniteDimensions()
    {
        string directory = Directory.CreateTempSubdirectory("steelscam-pipe-draft-invalid-").FullName;
        string path = Path.Combine(directory, "invalid.pipe");
        try
        {
            File.WriteAllText(path, "{\"Version\":1,\"Editor\":2,\"Values\":[0,\"NaN\"]}");
            Assert.Throws<InvalidDataException>(() => PipeDraftFile.Load(path));
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }

    [Fact]
    public async Task WorkspaceOpensADraftAsAnEditableDrawingPage()
    {
        await using var session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
        await session.Dispatch(() =>
        {
            string directory = Directory.CreateTempSubdirectory("steelscam-pipe-workspace-").FullName;
            string path = Path.Combine(directory, "cylinder.pipejob");
            try
            {
                PipeDraftFile.Save(path, new PipeDraft
                {
                    Editor = 2,
                    Values = PipeDrawingDefaults.Dimensions(2).Select(value => (double)value).ToArray()
                });
                using var workspace = new PipeWorkspace("Catalog");

                Assert.True(workspace.OpenDraft(path));
                Assert.Single(workspace.Drawings);
                Assert.IsType<cizimFrm>(workspace.SelectedDrawing.Editor);
                Assert.True(workspace.CanSaveSelectedDraft);
            }
            finally
            {
                Directory.Delete(directory, recursive: true);
            }
            return true;
        }, TestContext.Current.CancellationToken);
    }
}
