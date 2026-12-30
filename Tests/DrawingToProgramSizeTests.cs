using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Avalonia.Headless;
using netDxf.Units;
using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Commands;
using SteelsFab.CadCam.CAM.ImportExport;
using SteelsFab.CadCam.CAM.Lead;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Core;
using Xunit;

namespace SteelsFab.Tests
{
    /// <summary>Measures a part in the exported cutting program and compares it with the size that was drawn.</summary>
    [Collection(nameof(DialogInteractionTests))]
    public sealed class DrawingToProgramSizeTests
    {
        private const double Inch = 25.4;

        /// <summary>Largest error that three written decimals leave on a size measured between two points.</summary>
        private const double WrittenPrecision = 0.0011;

        [Theory]
        [InlineData(false, false)]
        [InlineData(true, false)]
        [InlineData(false, true)]
        [InlineData(true, true)]
        public async Task PlateAndHolesKeepTheirDrawnSizeInTheProgram(bool inches, bool preview)
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(() =>
            {
                // The drawn numbers are in the working unit. AJAN programs and the simulator are always in millimetres.
                double scale = inches ? 1 / Inch : 1;
                (double plateX, double plateY, double width, double height) = (20.125, 30.25, 200, 120.5);
                (double X, double Y, double Diameter)[] holes = [(60.125, 60.25, 14), (180.125, 60.25, 22.5), (120.125, 110.75, 50)];
                List<IDrawObject> drawn = [.. Rectangle(plateX * scale, plateY * scale, width * scale, height * scale)];
                drawn.AddRange(holes.Select(hole =>
                    CircleTool.GetCircle(new CircleParameter(new UnitPoint(hole.X * scale, hole.Y * scale), hole.Diameter * scale / 2))));

                List<IDrawObject> opened = SaveAndOpen(drawn, inches);
                EssiSimulationMove[] moves = CutMoves(ExportGCodeCommand.BuildProgram(ToolPathOf(opened), preview, inches), preview);

                // The lead lines are shorter than any side of the plate.
                EssiSimulationMove[] outline = [.. moves.Where(move => !move.Center.HasValue && move.Length > height / 2)];
                Assert.Equal(4, outline.Length);
                Assert.Equal(plateX, outline.Min(move => move.End.XWhole), WrittenPrecision);
                Assert.Equal(plateY, outline.Min(move => move.End.YWhole), WrittenPrecision);
                Assert.Equal(width, outline.Max(move => move.End.XWhole) - outline.Min(move => move.End.XWhole), WrittenPrecision);
                Assert.Equal(height, outline.Max(move => move.End.YWhole) - outline.Min(move => move.End.YWhole), WrittenPrecision);

                foreach ((double x, double y, double diameter) in holes)
                {
                    EssiSimulationMove[] circle = [.. moves.Where(move => move.Center is { } center &&
                        Math.Abs(center.XWhole - x) <= WrittenPrecision && Math.Abs(center.YWhole - y) <= WrittenPrecision)];
                    Assert.All(circle, move => Assert.Equal(diameter, move.Radius * 2, 2 * WrittenPrecision));
                    Assert.Equal(2 * Math.PI, circle.Sum(move => Math.Abs(move.Sweep)), 0.001);
                }
                return Task.FromResult(true);
            }, TestContext.Current.CancellationToken).ConfigureAwait(true);
        }

        private static List<IDrawObject> SaveAndOpen(List<IDrawObject> shapes, bool inches)
        {
            string path = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N", CultureInfo.InvariantCulture) + ".dxf");
            try
            {
                DxfImportExport format = new(inches ? CommonEnums.EMeasurementUnit.INCH : CommonEnums.EMeasurementUnit.MM)
                {
                    CancellationToken = TestContext.Current.CancellationToken
                };
                Assert.True(format.Save([.. shapes], path));
                return [.. format.Open(path, reportInvalidFormat: false, (_, _) =>
                {
                    Assert.Fail("A drawing saved here must not ask for its units again.");
                    return DrawingUnits.Unitless;
                })];
            }
            finally
            {
                File.Delete(path);
            }
        }

        private static ToolPath ToolPathOf(List<IDrawObject> shapes)
        {
            CamCanvas canvas = new();
            canvas.Initialize();
            canvas.DirectXCanvas = new CamCanvasControl { CurrentCanvas = canvas };
            canvas.DataModel.AddObject(canvas.DataModel.ActiveLayer, new CAMShapeTool([.. shapes]));
            LeadHelper.InitializeLeadValidationParameters(canvas);
            LeadHelper.SetLeadValidationParameters();
            canvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            canvas.ToolPath.GenerateToolPathAsPerSequence();
            canvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
            return canvas.ToolPath;
        }

        /// <summary>Reads the moves of the program in millimetres, without the rapid moves between contours.</summary>
        private static EssiSimulationMove[] CutMoves(string program, bool preview)
        {
            return [.. GCodeProgram.Read(program, ajan: !preview).Contours
                .Where(contour => contour.ProgramMotion != ProgramMotionKind.Rapid).SelectMany(contour => contour.Moves)];
        }

        private static IEnumerable<IDrawObject> Rectangle(double x, double y, double width, double height)
        {
            UnitPoint[] corners = [new(x, y), new(x + width, y), new(x + width, y + height), new(x, y + height)];
            return corners.Select((start, index) =>
                (IDrawObject)LineTool.GetLine(new LineParameter(start, corners[(index + 1) % corners.Length])));
        }
    }
}
