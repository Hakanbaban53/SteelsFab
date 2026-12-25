using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ImportExport;
using System;
using System.IO;
using SteelsFab.CadCam.CAM.Lead;
using SteelsFab.CadCam.CAM.Sheets;
using Xunit;

namespace SteelsFab.Tests
{
    [Collection(nameof(DialogInteractionTests))]
    public sealed class LeadPointRoundTripTests
    {
        /// <summary>Saves and reopens lead points whose original side shape was never set.</summary>
        [Theory]
        [InlineData(typeof(BevelLeadPoint))]
        [InlineData(typeof(BevelCloseShapeLeadPoint))]
        [InlineData(typeof(AutoOrderedCommonCutLeadPoint))]
        [InlineData(typeof(CutEdgeNotCutEdgeLeadPoint))]
        [InlineData(typeof(CutEdgeNotCutEdgeCloseShapeLeadPoint))]
        [InlineData(typeof(LastCutEdgeLeadPoint))]
        [InlineData(typeof(LastCutCloseShapeLeadPoint))]
        public void NestRoundTripKeepsALeadPointWithoutAnOriginalSideShape(Type leadType)
        {
            DirectoryInfo directory = Directory.CreateTempSubdirectory("steelsfab-nest-lead-");
            try
            {
                SheetInfo sheet = new() { SheetSize = new System.Drawing.SizeF(500, 300) };
                LeadPoint lead = (LeadPoint)Activator.CreateInstance(leadType)!;
                CircleTool outline = CircleTool.GetCircle(new CircleParameter(new UnitPoint(80, 80), 30));
                lead.OriginalDrawObject = CloseShapeTool.CreateCloseShapeFromShapes([outline]);
                sheet.ToolPath.Add(lead);
                string path = Path.Combine(directory.FullName, "lead.NEST");
                NativeDrawingFile.SaveSheet(path, sheet);

                using FileStream input = File.OpenRead(path);
                SheetInfo reopened = NativeDrawingFile.ReadSheet(input, TestContext.Current.CancellationToken);

                Assert.IsType(leadType, reopened.ToolPath[^1]);
            }
            finally
            {
                directory.Delete(recursive: true);
            }
        }
    }
}
