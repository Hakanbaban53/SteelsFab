using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Avalonia.Headless;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Commands;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.CAM.Reports;
using SteelsFab.CadCam.Shared.Commands;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.CAM.Lead;
using System.Globalization;
using SteelsFab.CadCam.CAD.Commands;
using SteelsFab.CadCam.Shared.UndoRedo;
using SteelsFab.CadCam.Shared.DrawingDialogs;
using Xunit;

namespace SteelsFab.Tests
{
    [Collection(nameof(DialogInteractionTests))]
    public sealed class FeatureRegressionTests
    {
        [Fact]
        public void ACubicWithOneRealRootMeetsTheLine()
        {
            List<UnitPoint> curve = [new(0, 0), new(1, 0), new(2, 0), new(3, 1)];
            List<UnitPoint> hits = Invoke<List<UnitPoint>>(typeof(IntersectionHelper), null, "CubicSegmentLineIntersections",
                curve, new UnitPoint(-1, 0.4), new UnitPoint(4, 0.4));

            UnitPoint hit = Assert.Single(hits, point => point.XWhole >= 0);
            Assert.Equal(0.4, hit.YWhole, 6);
        }

        [Fact]
        public void ASquareSplitAroundAnotherChainIsStillOneJoin()
        {
            List<IDrawObject> lines =
            [
                Line(0, 0, 10, 0), Line(10, 0, 10, 10), Line(100, 0, 110, 0), Line(0, 10, 0, 0),
                Line(10, 10, 0, 10), Line(200, 0, 210, 0),
            ];

            List<JoinTool>? joins = ShapeJoiner.Join(lines);

            Assert.Equal("4,1,1", string.Join(',', joins!.Select(join => join.JointToolParameter.DrawingObjects.Count).OrderDescending()));
        }

        [Fact]
        public void LoopEdgesAreEachCountedInTheExtraPerimeter()
        {
            LineTool[] loop = [Line(0, 0, 3, 0), Line(3, 0, 3, 4), Line(3, 4, 0, 0)];
            foreach (LineTool edge in loop)
            {
                edge.OperationMode.Mode = CommonEnums.EOperationMode.Loop;
            }

            Assert.Equal(12, Utils.CalculateExtraPerimeter(loop), 6);
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public void ArcsRunningOppositeWaysMergeIntoTheirFarEnds(bool sharedStart)
        {
            UnitPoint shared = new(10, 0), up = new(0, 10), down = new(0, -10), center = new(0, 0);
            ArcTool first = ArcTool.GetArc(new ArcParameter(center, 10, sharedStart ? shared : down, sharedStart ? up : shared,
                CommonEnums.EArc3PDirection.kCCW));
            ArcTool second = ArcTool.GetArc(new ArcParameter(center, 10, sharedStart ? shared : up, sharedStart ? down : shared,
                CommonEnums.EArc3PDirection.kCW));

            _ = Assert.Single(Invoke<List<IDrawObject>>(typeof(MicroJointHelper), null, "MergeSplitArcs", first, second));

            Assert.True(first.ArcParam.StartPoint.IsConnected(down, 1e-6));
            Assert.True(first.ArcParam.EndPoint.IsConnected(up, 1e-6));
        }

        [Fact]
        public void TheStockSheetReportDescribesEachColumnOnce()
        {
            DirectoryInfo directory = Directory.CreateTempSubdirectory("steelsfab-stock-columns-");
            try
            {
                string path = Path.Combine(directory.FullName, "stock.xlsx");
                Dictionary<string, string> headers = "Code,Machine,Material,Thickness,Length,Width,Quantity,TotalWeight,UnitPrice,TotalPrice,Date,UserNote,Block"
                    .Split(',').ToDictionary(key => key, key => key);
                Assert.True(ExcelStockSheetReportHelper.CreateSheetPlan(path, [], headers));

                using SpreadsheetDocument document = SpreadsheetDocument.Open(path, false);
                uint[] columns = [.. document.WorkbookPart!.WorksheetParts.Single().Worksheet!.Descendants<Column>().Select(column => column.Min!.Value)];

                Assert.Equal(columns.Distinct(), columns);
            }
            finally
            {
                directory.Delete(recursive: true);
            }
        }

        [Fact]
        public Task MirroringOnePartOfACommonCutKeepsTheSharedEdge()
        {
            return OnCamCanvas(canvas =>
            {
                CAMShapeTool left = AddPart(canvas, Rectangle(40, 40, 60, 60));
                CAMShapeTool right = AddPart(canvas, Rectangle(125, 40, 60, 60));
                left.UniqueID = IDrawObject.GenerateNewID("UID");
                right.UniqueID = IDrawObject.GenerateNewID("UID");
                CommonCutBySelectionCommand common = new();
                canvas.SetCommand(common);
                try
                {
                    common.Execute(new UnitPoint(99.999, 70), CommandEnums.CommandSenderType.MouseMove);
                    RectangleF arrow = canvas.DataModel.TemporaryLayer.GuideObjects.OfType<GuideTool>().First().GetRectangle();
                    common.Execute(new UnitPoint(arrow.X + (arrow.Width / 2f), arrow.Y + (arrow.Height / 2f)), [], CommandEnums.CommandSenderType.MouseUp);
                }
                finally
                {
                    common.Cancel();
                    CommonCutGuideHelper.Reset();
                }
                CAMShapeTool[] parts = [.. canvas.DataModel.ActiveLayer.Objects.OfType<CAMShapeTool>().OrderBy(part => part.BoundingBoxCenter.X)];
                Assert.True(parts[0].CommoncutGroupId > 0);
                Assert.Equal(parts[0].CommoncutGroupId, parts[1].CommoncutGroupId);
                double spacing = parts[1].BoundingBoxCenter.X - parts[0].BoundingBoxCenter.X;
                canvas.DataModel.RemoveSelectedObjects();
                canvas.DataModel.AddObjectToSelectedList(parts[0]);
                double leftCenter = parts[0].BoundingBoxCenter.X;

                // The command also refreshes the drawn layer, which only a shown window has, so mirror the selection directly.
                _ = Invoke<object>(typeof(MirrorCommand), new MirrorCommand(CommonEnums.EFlipType.XFlip) { CurrentCanvas = canvas },
                    "MirrorSelection", CommonEnums.EFlipType.XFlip);

                Assert.Equal(spacing, parts[0].BoundingBoxCenter.X - parts[1].BoundingBoxCenter.X, 3);
                Assert.Equal(leftCenter + spacing, parts[0].BoundingBoxCenter.X, 3);
            });
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public Task OnlyAClickKeepsAPartTurnedWithTheMouse(bool click)
        {
            return OnCamCanvas(canvas =>
            {
                CAMShapeTool part = AddPart(canvas, Rectangle(100, 100, 100, 50));
                part.UniqueID = IDrawObject.GenerateNewID("UID");
                canvas.DataModel.AddObjectToSelectedList(part);
                canvas.SetCommand(new RotateCommand(isRotateWithMouse: true));
                ICommand command = canvas.CurrentCommand;
                UnitPoint above = new(part.BoundingBoxCenter.X, part.BoundingBoxCenter.Y + 200);
                command.Execute(above, CommandEnums.CommandSenderType.MouseMove);

                if (click)
                {
                    command.Execute(above, CommandEnums.CommandSenderType.MouseDown);
                }
                else
                {
                    command.Cancel();
                }

                part.UpdateMeasurementsAndLocation();
                Assert.Equal(click ? 50 : 100, Math.Abs(part.CurrentLocation.Width), 1);
            });
        }

        [Fact]
        public Task AutoToolPathOrdersAnewAfterAPartMoves()
        {
            return OnCamCanvas(canvas =>
            {
                // Room for the moved part, or generating stops to ask about leads outside the sheet.
                canvas.Width = 1000;
                canvas.Height = 500;
                CAMShapeTool[] parts =
                [
                    AddPart(canvas, Rectangle(20, 20, 100, 70)),
                    AddPart(canvas, Rectangle(220, 20, 100, 70)),
                    AddPart(canvas, Rectangle(420, 20, 100, 70)),
                ];
                AutoToolPathCommand command = new(CommonEnums.SheetOperationMode.Selected) { CurrentCanvas = canvas };
                CAMShapeTool[] Order()
                {
                    return [.. canvas.ToolPath.OfType<OuterCloseShapeLeadPoint>().Select(lead => lead.RequireCamShape())];
                }

                command.GenerateToolPathForSelectedSheet(canvas);
                Assert.Equal(parts, Order());

                UnitPoint offset = new(600, 0);
                canvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
                parts[0].Move(offset);
                parts[0].UpdateMeasurementsAndLocation();
                canvas.ToolPath.MoveLeadPoint(parts[0], offset);
                canvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoMoveSingle(offset, parts[0].UniqueID));
                canvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
                command.GenerateToolPathForSelectedSheet(canvas);
                Assert.Equal([parts[1], parts[2], parts[0]], Order());

                Assert.True(canvas.DataModel.UndoRedoBuffer.DoUndo(canvas));
                Assert.Equal(parts, Order());
            });
        }

        [Fact]
        public Task TheFirstClickOfRepeatLeadPlacesLeadsOnIdenticalParts()
        {
            return OnCamCanvas(canvas =>
            {
                _ = AddPart(canvas, Rectangle(20, 20, 100, 70));
                canvas.CurrentShape = CommonEnums.EShape.LeadInLeadOut;
                RepeatLeadOnIdenticalPartsCommand command = new();
                canvas.SetCommand(command);
                LeadHelper.InitializeLeadValidationParameters(canvas);
                LeadHelper.SetLeadValidationParameters();

                canvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
                canvas.ToolPath.GenerateToolPathAsPerSequence();
                canvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
                string Leads()
                {
                    return string.Join('|', canvas.ToolPath.Select(lead => lead.LiloPointOnShape.ToString()));
                }

                string before = Leads();

                command.Execute(new UnitPoint(70, 20), CommandEnums.CommandSenderType.MouseDown);

                Assert.NotEqual(before, Leads());
            });
        }

        [Fact]
        public void TheOldDxfFormatKeepsArcsAndTheLastPointOfAJoinedChain()
        {
            DirectoryInfo directory = Directory.CreateTempSubdirectory("steelsfab-old-dxf-");
            try
            {
                ArcTool arc = ArcTool.GetArc(new ArcParameter(new UnitPoint(10, 10), 10, new UnitPoint(10, 0), new UnitPoint(20, 10),
                    CommonEnums.EArc3PDirection.kCCW));
                JoinTool join = JoinTool.CreateJoinToolFromShapes([Line(0, 0, 10, 0), arc])!;
                Assert.True(DxfImportExport.SaveInOldFormat([join], Path.Combine(directory.FullName, "chain")));

                string[] lines = [.. File.ReadAllLines(Directory.GetFiles(directory.FullName).Single()).Select(line => line.Trim())];
                int start = Array.IndexOf(lines, "LWPOLYLINE");
                List<(string Code, string Value)> pairs = [];
                for (int i = start + 1; i + 1 < lines.Length && !(lines[i] == "0" && lines[i + 1] != "VERTEX"); i += 2)
                {
                    pairs.Add((lines[i], lines[i + 1]));
                }

                Assert.Equal(3, pairs.Count(pair => pair.Code == "10"));
                Assert.Contains(pairs, pair => pair.Code == "42" && Math.Abs(double.Parse(pair.Value, CultureInfo.InvariantCulture) - Math.Tan(Math.PI / 8)) < 1e-3);
            }
            finally
            {
                directory.Delete(recursive: true);
            }
        }

        [Theory]
        // The arc ends just below the 0/360 seam and the boundary lies just above it, and the other way round.
        [InlineData(200, 350, 340, 20, 200, 20)]
        [InlineData(10, 160, 20, 340, 340, 160)]
        public Task ExtendingAnEllipticArcCrossesTheZeroAngle(double start, double end, double mouse, double boundary, double newStart, double newEnd)
        {
            return OnCamCanvas(_ =>
            {
                EllipseTool ellipse = EllipseTool.GetEllipse(new EllipseParameter(new UnitPoint(0, 0), 10, 10, 0,
                    start * Math.PI / 180, end * Math.PI / 180));
                static UnitPoint At(double degrees, double radius)
                {
                    return new UnitPoint(radius * Math.Cos(degrees * Math.PI / 180), radius * Math.Sin(degrees * Math.PI / 180));
                }
                UnitPoint ray = At(boundary, 20);
                // A second boundary half way round must lose against the one next to the end being extended.
                UnitPoint other = At(((start + end) / 2) + 180, 20);
                ExtendCommand command = new() { MousePoint = At(mouse, 10) };
                typeof(ExtendCommand).GetProperty("CuttingObjects", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(command,
                    new List<IDrawObject> { Line(0, 0, ray.X, ray.Y), Line(0, 0, other.X, other.Y) });

                Assert.True(Invoke<bool>(typeof(ExtendCommand), command, "ExtendEllipse", ellipse));

                Assert.Equal(newStart, ellipse.EllipseParam.StartAngleR * 180 / Math.PI, 2);
                Assert.Equal(newEnd, ellipse.EllipseParam.EndAngleR * 180 / Math.PI, 2);
            });
        }

        [Fact]
        public Task ALockedSlotWidthShowsTheHeightFromTheStartPointToTheMouse()
        {
            return OnCamCanvas(_ =>
            {
                UcDrawSlotInputControl control = new(CommandEnums.CommandStatusExtended.Step2);
                control.StartPoint.SetPoint(100, 50);
                control.SlotWidth.SetValue(30);
                control.SlotWidth.SetStatus(CommandEnums.InputPropertyStatus.Locked);
                OvalTool slot = OvalTool.GetOval(new OvalParameter(new UnitPoint(100, 50), 30, 10, 0));

                UnitPoint shown = control.GetMousePoint(CommandEnums.CommandStatusExtended.Step2, new UnitPoint(140, 70), slot);

                Assert.Equal(130, shown.X, 6);
                Assert.Equal(20, control.SlotHeight.Value, 6);
            });
        }

        [Fact]
        public Task ALockedArcLengthFollowsTheCurrentMouseDirection()
        {
            return OnCamCanvas(_ =>
            {
                UcDrawArc2InputControl control = new(CommandEnums.CommandStatusExtended.Step2);
                control.StartPoint.SetPoint(0, 0);
                control.Length.SetValue(10);
                control.Length.SetStatus(CommandEnums.InputPropertyStatus.Locked);
                Arc3Tool arc = Arc3Tool.GetArc(new Arc3Parameter(CommonEnums.EArc3Type.kArc3P132, new UnitPoint(0, 0), new UnitPoint(5, 5), new UnitPoint(10, 0)));

                UnitPoint point = control.GetMousePoint(CommandEnums.CommandStatusExtended.Step2, new UnitPoint(0, 40), arc);

                Assert.True(point.IsConnected(new UnitPoint(0, 10), 1e-6));
            });
        }

        [Fact]
        public Task TheToolPathStaysCurrentAfterAutoRemnant()
        {
            return OnCamCanvas(canvas =>
            {
                canvas.Width = 1000;
                canvas.Height = 500;
                CAMShapeTool part = AddPart(canvas, Rectangle(10, 10, 100, 80));
                part.UniqueID = IDrawObject.GenerateNewID("UID");
                canvas.ToolPath.GenerateToolPathAsPerSequence();
                RemnantCommand remnant = new(CommandEnums.CommandType.RemnantAuto);
                canvas.SetCommand(remnant);

                remnant.Execute();

                Assert.NotEmpty(canvas.RemnantShapes!);
                Assert.True(canvas.ToolPath.Count > 1);
                Assert.True(canvas.IsToolPathCurrent);
            });
        }

        private static async Task OnCamCanvas(Action<CamCanvas> verify)
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            await session.Dispatch(() =>
            {
                CamCanvas canvas = new();
                canvas.Initialize();
                canvas.DirectXCanvas = new CamCanvasControl { CurrentCanvas = canvas };
                verify(canvas);
            }, TestContext.Current.CancellationToken).ConfigureAwait(true);
        }

        private static T Invoke<T>(Type type, object? target, string name, params object[] arguments)
        {
            MethodInfo method = type.GetMethod(name, BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic)!;
            return (T)method.Invoke(target, arguments)!;
        }

        private static CAMShapeTool AddPart(CamCanvas canvas, IDrawObject[] shapes)
        {
            CAMShapeTool part = new([.. shapes]);
            canvas.DataModel.AddObject(canvas.DataModel.ActiveLayer, part);
            return part;
        }

        private static IDrawObject[] Rectangle(double x, double y, double width, double height)
        {
            return [Line(x, y, x + width, y), Line(x + width, y, x + width, y + height), Line(x + width, y + height, x, y + height), Line(x, y + height, x, y)];
        }

        private static LineTool Line(double x1, double y1, double x2, double y2)
        {
            return LineTool.GetLine(new LineParameter(new UnitPoint(x1, y1), new UnitPoint(x2, y2)));
        }
    }
}
