using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Avalonia.Headless;
using SteelsFab.CadCam.CAD.Canvases;
using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Commands;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.DrawingDialogs;
using SteelsFab.CadCam.Shared.UndoRedo;
using Xunit;

namespace SteelsFab.Tests
{
    /// <summary>Adding marks and removing them are each other's undo, in a drawing and on a nested part.</summary>
    [Collection(nameof(DialogInteractionTests))]
    public sealed class MarkingStepTests
    {
        [Theory]
        [InlineData((int)MarkingOptions.MarkDrillingPoint)]
        [InlineData((int)MarkingOptions.PierceDrillingPoint)]
        [InlineData((int)MarkingOptions.MarkCirclePoint)]
        [InlineData((int)MarkingOptions.MarkCenterCross)]
        public async Task DrawingMarksComeAndGo(int value)
        {
            MarkingOptions option = (MarkingOptions)value;
            await CadToolTests.Run(() =>
            {
                CadCanvas canvas = new();
                canvas.Initialize();
                IDrawObject plate = CircleTool.GetCircle(new CircleParameter(new UnitPoint(0, 0), 50));
                IDrawObject mark = CircleTool.GetCircle(new CircleParameter(new UnitPoint(0, 0), 2));
                canvas.DataModel.AddObject(canvas.DataModel.ActiveLayer, plate);
                Dictionary<string, List<IDrawObject>> shapes = new() { [plate.Id] = [option == MarkingOptions.MarkCirclePoint ? plate : mark] };

                bool IsMarked()
                {
                    return option == MarkingOptions.MarkCirclePoint
                        ? plate.OperationMode.Mode == CommonEnums.EOperationMode.Marking
                        : canvas.DataModel.ActiveDrawingObjects.Any(shape => shape.Id == mark.Id);
                }

                ComeAndGo(canvas, new UndoRedoAddMarkingOption(option, shapes), new UndoRedoRemoveMarkingOption(option, shapes), IsMarked);
                _ = Assert.Single(canvas.DataModel.ActiveDrawingObjects);
            });
        }

        [Theory]
        [InlineData((int)MarkingOptions.MarkDrillingPoint)]
        [InlineData((int)MarkingOptions.PierceDrillingPoint)]
        [InlineData((int)MarkingOptions.MarkCirclePoint)]
        [InlineData((int)MarkingOptions.MarkCenterCross)]
        public async Task PartMarksComeAndGo(int value)
        {
            MarkingOptions option = (MarkingOptions)value;
            await CadToolTests.Run(() =>
            {
                CamCanvas canvas = new() { CurrentApplicationMode = CommonEnums.EApplicationMode.CAM };
                canvas.Initialize();
                CAMShapeTool part = CAMShapeTool.CreateCAMShape([
                    RectangleTool.GetRectangle(new RectangleParameter(new UnitPoint(-50, -50), new UnitPoint(50, 50))),
                    CircleTool.GetCircle(new CircleParameter(new UnitPoint(0, 0), 20))
                ])!;
                canvas.DataModel.AddObject(canvas.DataModel.ActiveLayer, part);
                CloseShapeTool hole = Assert.Single(part.CAMShapeParam.ClosedShapeInnerObjects);
                hole.CloseShapeParam.MarkingMappingShapes ??= [];
                CloseShapeTool mark = CloseShapeTool.CreateCloseShapeFromShapes([CircleTool.GetCircle(new CircleParameter(new UnitPoint(0, 0), 2))])!;
                MappedData data = new() { ParentCloseShapeId = hole.Id, MarkedCloseShape = mark, CrossMarkedCloseShape = [mark] };
                Dictionary<string, List<MappedData>> marks = new() { [part.UniqueID] = [data] };

                bool IsMarked()
                {
                    bool moved = option == MarkingOptions.MarkCirclePoint;
                    List<CloseShapeTool> layer = option == MarkingOptions.PierceDrillingPoint ? part.CAMShapeParam.OpenShapes : part.CAMShapeParam.MarkingShapes;
                    bool marked = layer.Exists(shape => shape.Id == (moved ? hole : mark).Id);
                    Assert.Equal(moved && marked ? 0 : 1, part.CAMShapeParam.ClosedShapeInnerObjects.Count);
                    Assert.Equal(!moved && marked ? 1 : 0, hole.CloseShapeParam.MarkingMappingShapes!.Count);
                    Assert.Equal(moved && marked, hole.IsMarkingCommandApplied);
                    return marked;
                }

                ComeAndGo(canvas, new UndoRedoAddMarkingOption(option, marks), new UndoRedoRemoveMarkingOption(option, marks), IsMarked);
            });
        }

        [Fact]
        public async Task RemovingACrossThatIsNoLongerDrawnLeavesTheRest()
        {
            await CadToolTests.Run(() =>
            {
                CadCanvas canvas = new();
                canvas.Initialize();
                IDrawObject plate = CircleTool.GetCircle(new CircleParameter(new UnitPoint(0, 0), 50));
                IDrawObject gone = CircleTool.GetCircle(new CircleParameter(new UnitPoint(0, 0), 2));
                canvas.DataModel.AddObject(canvas.DataModel.ActiveLayer, plate);

                UndoRedoRemoveMarkingOption step = new(MarkingOptions.MarkCenterCross, new Dictionary<string, List<IDrawObject>> { [plate.Id] = [gone] });

                Assert.True(step.DoRedo(canvas));
                Assert.Same(plate, Assert.Single(canvas.DataModel.ActiveDrawingObjects));
            });
        }

        private static void ComeAndGo(ICanvas canvas, UndoRedoAddMarkingOption add, UndoRedoRemoveMarkingOption remove, Func<bool> isMarked)
        {
            canvas.DataModel.UndoRedoBuffer.CanCapture = false;
            Assert.False(isMarked());
            Assert.True(add.DoRedo(canvas));
            Assert.True(isMarked());
            Assert.True(add.DoUndo(canvas));
            Assert.False(isMarked());
            Assert.True(remove.DoUndo(canvas));
            Assert.True(isMarked());
            Assert.True(remove.DoRedo(canvas));
            Assert.False(isMarked());
        }

        [Theory]
        [InlineData((int)MarkingOptions.MarkDrillingPoint, 2, 1, 0)]
        [InlineData((int)MarkingOptions.PierceDrillingPoint, 2, 0, 1)]
        [InlineData((int)MarkingOptions.MarkCirclePoint, 1, 1, 0)]
        [InlineData((int)MarkingOptions.MarkCenterCross, 2, 2, 0)]
        public async Task MarkingAPartChangesOnlyTheSmallHoleAndCanBeTakenBack(int optionValue, int holes, int marks, int pierces)
        {
            MarkingOptions option = (MarkingOptions)optionValue;
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(() =>
            {
                CamCanvas canvas = new() { CurrentApplicationMode = CommonEnums.EApplicationMode.CAM };
                canvas.Initialize();
                CAMShapeTool part = new([
                    CircleTool.GetCircle(new CircleParameter(new UnitPoint(100, 100), 90)),
                    CircleTool.GetCircle(new CircleParameter(new UnitPoint(70, 100), 5)),
                    CircleTool.GetCircle(new CircleParameter(new UnitPoint(130, 100), 20))])
                {
                    UniqueID = IDrawObject.GenerateNewID("UID")
                };
                canvas.DataModel.AddObject(canvas.DataModel.ActiveLayer, part);
                (int, int, int) Layers()
                {
                    CAMShapeParameter layers = part.CAMShapeParam;
                    return (layers.ClosedShapeInnerObjects.Count, layers.MarkingShapes.Count, layers.OpenShapes.Count);
                }
                void Run(OperationType operation)
                {
                    MarkingCommand command = MarkingCommand.CreateInstance(option, new MarkingCommandArgs
                    {
                        CurrentOperationType = operation,
                        SelectedMarkingOption = option,
                        SelectedMarkingValue = 20,
                        ShapesToPerformMarking = [part]
                    })!;
                    command.CurrentCanvas = canvas;
                    command.Execute();
                }

                Run(OperationType.Apply);
                Assert.Equal((holes, marks, pierces), Layers());
                _ = canvas.DataModel.DoUndo(canvas);
                Assert.Equal((2, 0, 0), Layers());
                _ = canvas.DataModel.DoRedo(canvas);
                Assert.Equal((holes, marks, pierces), Layers());
                Run(OperationType.Revert);
                Assert.Equal((2, 0, 0), Layers());
                return Task.FromResult(true);
            }, TestContext.Current.CancellationToken).ConfigureAwait(true);
        }
    }
}
