using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Threading;
using Avalonia.VisualTree;
using SteelsFab.CadCam.CAD.Canvases;
using SteelsFab.CadCam.Shared.Commands;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using Xunit;

namespace SteelsFab.Tests
{
    [Collection(nameof(DialogInteractionTests))]
    public sealed class CadHoleRelationTests
    {
        private static readonly string[] InvalidPitchInputs = ["-3", "NaN", "Infinity", "bad", "0", "500", "8"];

        [Fact]
        public void SelectingAllHolesInA4500ContourDrawingDoesNotRescanPolygonCoordinatesForEveryPair()
        {
            IDrawObject[] holes = [.. Enumerable.Range(0, 4499)
                .Select(index => Hole(20 + (20 * (index % 60)), 20 + (20 * (index / 60)), 3))];
            Stopwatch elapsed = Stopwatch.StartNew();
            CadHoleRelations relations = Assert.IsType<CadHoleRelations>(
                CadHoleRelations.Read([Plate(0, 0, 1220, 1520), .. holes], holes));
            Assert.Equal(4, relations.Values.Count);
            Assert.All(relations.Values, entry => Assert.Equal(20, entry.Value, 4));
            // A broad regression guard, not a device benchmark. The uncached all-pairs area
            // calculation froze the real app for minutes; normal CI has ample headroom here.
            Assert.True(elapsed.Elapsed < TimeSpan.FromSeconds(20), $"Bulk relation read took {elapsed.Elapsed}.");
        }

        [Fact]
        public void EdgeValuesMeasureFromTheHoleCentreAndCadTopIsPositiveY()
        {
            IDrawObject plate = Plate(0, 0, 100, 100);
            IDrawObject hole = Hole(20, 30);
            CadHoleRelations relation = Assert.IsType<CadHoleRelations>(CadHoleRelations.Read([plate, hole], [hole]));
            foreach ((CadRelation edge, double expected) in new[] { (CadRelation.Left, 20d), (CadRelation.Right, 80d), (CadRelation.Top, 70d), (CadRelation.Bottom, 30d) })
            {
                Assert.Equal(expected, relation.Values.Single(entry => entry.Relation == edge).Value, 4);
            }
        }

        [Fact]
        public void EveryEdgeMovesInTheNamedDirectionUntilTheHoleTouchesTheEdge()
        {
            IDrawObject hole = Hole(20, 30);
            CadHoleRelations relation = Assert.IsType<CadHoleRelations>(CadHoleRelations.Read([Plate(0, 0, 100, 100), hole], [hole]));
            foreach ((CadRelation edge, UnitPoint expected) in new[]
            {
                (CadRelation.Left, new UnitPoint(5, 30)), (CadRelation.Right, new UnitPoint(95, 30)),
                (CadRelation.Top, new UnitPoint(20, 95)), (CadRelation.Bottom, new UnitPoint(20, 5))
            })
            {
                Assert.False(relation.TryEdit(edge, 4, out _));
                Assert.True(relation.TryEdit(edge, 5, out List<IShapeParameter> after));
                Assert.Equal(expected, ((CircleParameter)after[0]).CenterPoint);
            }
        }

        [Fact]
        public void UnrelatedCirclesAndObjectsDoNotSupplyRelations()
        {
            IDrawObject a = Hole(10, 10);
            IDrawObject b = Hole(40, 10);
            Assert.Null(CadHoleRelations.Read([a, b, Plate(200, 200, 100, 100)], [a, b]));
        }

        [Fact]
        public void SeparatePlatesDoNotBecomeOneHoleGroup()
        {
            IDrawObject a = Hole(20, 20);
            IDrawObject b = Hole(220, 20);
            Assert.Null(CadHoleRelations.Read([Plate(0, 0, 100, 100), Plate(200, 0, 100, 100), a, b], [a, b]));
        }

        [Fact]
        public void NearestPlateInsideACutoutWinsOverTheOuterOutline()
        {
            IDrawObject hole = Hole(40, 40);
            IDrawObject[] drawing = [Plate(0, 0, 200, 200), Plate(10, 10, 150, 150), Plate(20, 20, 100, 100), hole];
            CadHoleRelations relation = Assert.IsType<CadHoleRelations>(CadHoleRelations.Read(drawing, [hole]));
            Assert.Equal(20, relation.Values.Single(entry => entry.Relation == CadRelation.Left).Value, 4);
        }

        [Fact]
        public void AContourInsideACutoutIsNotMistakenForAPlateHole()
        {
            IDrawObject hole = Hole(40, 40);
            Assert.Null(CadHoleRelations.Read([Plate(0, 0, 200, 200), Plate(10, 10, 150, 150), hole], [hole]));
        }

        [Fact]
        public void CrossingEnclosingPlatesAreAmbiguous()
        {
            IDrawObject hole = Hole(50, 50);
            Assert.Null(CadHoleRelations.Read([Plate(0, 0, 100, 100), Plate(10, 10, 100, 100), hole], [hole]));
        }

        [Fact]
        public void APlateMadeOfFourIndependentLinesAlsoContainsItsHole()
        {
            IDrawObject hole = Hole(20, 30);
            IDrawObject[] drawing =
            [
                LineTool.GetLine(new LineParameter(new UnitPoint(0, 0), new UnitPoint(100, 0))),
                LineTool.GetLine(new LineParameter(new UnitPoint(100, 0), new UnitPoint(100, 100))),
                LineTool.GetLine(new LineParameter(new UnitPoint(100, 100), new UnitPoint(0, 100))),
                LineTool.GetLine(new LineParameter(new UnitPoint(0, 100), new UnitPoint(0, 0))),
                hole
            ];
            CadHoleRelations relation = Assert.IsType<CadHoleRelations>(CadHoleRelations.Read(drawing, [hole]));
            Assert.Equal(20, relation.Values.Single(entry => entry.Relation == CadRelation.Left).Value, 4);
        }

        [Fact]
        public void IrregularAndIncompleteLayoutsNeverAcquireAPitch()
        {
            IDrawObject[][] layouts =
            [
                [Hole(20, 20), Hole(40, 20), Hole(70, 20)],
                [Hole(20, 20), Hole(40, 20), Hole(20, 40)],
                [Hole(20, 20), Hole(40, 40)],
                [Hole(20, 20), Hole(40, 20, 6)]
            ];
            foreach (IDrawObject[] holes in layouts)
            {
                CadHoleRelations relation = Assert.IsType<CadHoleRelations>(CadHoleRelations.Read([Plate(0, 0, 150, 150), .. holes], holes));
                Assert.DoesNotContain(relation.Values, entry => entry.Relation is CadRelation.Across or CadRelation.Down);
                Assert.False(relation.TryEdit(CadRelation.Across, 25, out _));
            }
        }

        [Fact]
        public void ARegularGridChangesPitchInSelectionIndependentOrderAndKeepsTheUpperLeftCentre()
        {
            IDrawObject[] holes = [Hole(50, 30), Hole(20, 60), Hole(50, 60), Hole(20, 30)];
            CadHoleRelations relation = Assert.IsType<CadHoleRelations>(CadHoleRelations.Read([Plate(0, 0, 150, 150), .. holes], holes));
            Assert.True(relation.TryEdit(CadRelation.Across, 40, out List<IShapeParameter> across));
            Assert.Equal<double>([60, 20, 60, 20], across.Cast<CircleParameter>().Select(circle => circle.CenterPoint.X));
            Assert.True(relation.TryEdit(CadRelation.Down, 40, out List<IShapeParameter> down));
            Assert.Equal<double>([20, 60, 60, 20], down.Cast<CircleParameter>().Select(circle => circle.CenterPoint.Y));
            Assert.Equal(50, ((CircleParameter)holes[0].ShapeParam).CenterPoint.X);
        }

        [Fact]
        public void NonRectangularOutlinesUseTheirBoundaryNotTheirBoundingBox()
        {
            IDrawObject diamond = PolyLineTool.GetPolyLine(
                [new UnitPoint(0, 50), new UnitPoint(50, 100), new UnitPoint(100, 50), new UnitPoint(50, 0), new UnitPoint(0, 50)]);
            IDrawObject hole = Hole(50, 50);
            CadHoleRelations relation = Assert.IsType<CadHoleRelations>(CadHoleRelations.Read([diamond, hole], [hole]));
            double distance = relation.Values.Single(entry => entry.Relation == CadRelation.Left).Value;
            Assert.Equal(50, distance, 3);
            Assert.True(relation.TryEdit(CadRelation.Left, 10, out List<IShapeParameter> after));
            Assert.Equal(10, ((CircleParameter)after[0]).CenterPoint.X, 3);
        }

        [Theory]
        [InlineData(-1)]
        [InlineData(double.NaN)]
        [InlineData(double.PositiveInfinity)]
        [InlineData(1000)]
        public void InvalidEdgeEditsLeaveAllParametersUntouched(double value)
        {
            IDrawObject hole = Hole(20, 20);
            IShapeParameter before = hole.ShapeParam;
            CadHoleRelations relation = Assert.IsType<CadHoleRelations>(CadHoleRelations.Read([Plate(0, 0, 100, 100), hole], [hole]));
            Assert.False(relation.TryEdit(CadRelation.Left, value, out _));
            Assert.Same(before, hole.ShapeParam);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(8)]
        [InlineData(150)]
        public void PitchCannotOverlapHolesOrLeaveThePlate(double value)
        {
            IDrawObject[] holes = [Hole(20, 20), Hole(40, 20)];
            CadHoleRelations relation = Assert.IsType<CadHoleRelations>(CadHoleRelations.Read([Plate(0, 0, 100, 100), .. holes], holes));
            Assert.False(relation.TryEdit(CadRelation.Across, value, out _));
            Assert.Equal(40, ((CircleParameter)holes[1].ShapeParam).CenterPoint.X);
        }

        [Fact]
        public void UnselectedCutoutsPreventCollisions()
        {
            IDrawObject selected = Hole(20, 20);
            CadHoleRelations relation = Assert.IsType<CadHoleRelations>(CadHoleRelations.Read(
                [Plate(0, 0, 100, 100), selected, Hole(40, 20)], [selected]));
            Assert.False(relation.TryEdit(CadRelation.Left, 35, out _));
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void CutoutsOfLooseOrJoinedEdgesPreventCollisionsToo(bool joined)
        {
            IDrawObject selected = Hole(20, 20);
            IDrawObject[] cutout = joined
                ? [RoundedRectangle.Create(new RectangleF(40, 10, 20, 20), 5, Plate(0, 0, 1, 1))]
                : [Edge(40, 10, 60, 10), Edge(60, 10, 60, 30), Edge(60, 30, 40, 30), Edge(40, 30, 40, 10)];
            CadHoleRelations relation = Assert.IsType<CadHoleRelations>(CadHoleRelations.Read(
                [RoundedRectangle.Create(new RectangleF(0, 0, 100, 100), 10, Plate(0, 0, 1, 1)), selected, .. cutout, Plate(200, 0, 50, 50)], [selected]));

            Assert.Equal(20, relation.Values.Single(entry => entry.Relation == CadRelation.Left).Value, 4);
            Assert.True(relation.TryEdit(CadRelation.Left, 34, out _));
            Assert.False(relation.TryEdit(CadRelation.Left, 36, out _));

            static LineTool Edge(double fromX, double fromY, double toX, double toY)
            {
                return LineTool.GetLine(new LineParameter(new UnitPoint(fromX, fromY), new UnitPoint(toX, toY)));
            }
        }

        [Fact]
        public Task InspectorEdgeEditsMoveTheWholeGroupInOneUndoRedoStep()
        {
            return WithInspector([Hole(20, 30), Hole(50, 30)], (canvas, inspector, window, holes) =>
            {
                CadInspectorTests.Enter(window, CadInspectorTests.Box(window, "inspectorLeft"), "30");
                Assert.Equal<double>([30, 60], holes.Select(hole => ((CircleParameter)hole.ShapeParam).CenterPoint.X));
                _ = canvas.DataModel.DoUndo(canvas);
                inspector.Follow(canvas);
                Assert.Equal<double>([20, 50], holes.Select(hole => ((CircleParameter)hole.ShapeParam).CenterPoint.X));
                _ = canvas.DataModel.DoRedo(canvas);
                inspector.Follow(canvas);
                Assert.Equal<double>([30, 60], holes.Select(hole => ((CircleParameter)hole.ShapeParam).CenterPoint.X));
                Assert.Equal("30", CadInspectorTests.Box(window, "inspectorLeft").Text);
            });
        }

        [Fact]
        public Task InspectorPitchEditsAndInvalidTextSupportUndoRedo()
        {
            return WithInspector([Hole(20, 30), Hole(50, 30)], (canvas, inspector, window, holes) =>
            {
                CadInspectorTests.Enter(window, CadInspectorTests.Box(window, "inspectorAcross"), "40,5");
                Assert.Equal(60.5, ((CircleParameter)holes[1].ShapeParam).CenterPoint.X);
                foreach (string invalid in InvalidPitchInputs)
                {
                    CadInspectorTests.Enter(window, CadInspectorTests.Box(window, "inspectorAcross"), invalid);
                    Assert.Equal(60.5, ((CircleParameter)holes[1].ShapeParam).CenterPoint.X);
                    Assert.Equal("40.5", CadInspectorTests.Box(window, "inspectorAcross").Text);
                }
                _ = canvas.DataModel.DoUndo(canvas);
                inspector.Follow(canvas);
                Assert.Equal(50, ((CircleParameter)holes[1].ShapeParam).CenterPoint.X);
                _ = canvas.DataModel.DoRedo(canvas);
                inspector.Follow(canvas);
                Assert.Equal(60.5, ((CircleParameter)holes[1].ShapeParam).CenterPoint.X);
            });
        }

        [Fact]
        public Task ChangingTheSelectionCannotCommitAStaleRelationField()
        {
            return WithInspector([Hole(20, 30), Hole(50, 30)], (canvas, inspector, window, holes) =>
            {
                TextBox old = CadInspectorTests.Box(window, "inspectorLeft");
                _ = old.Focus();
                old.Text = "60";
                canvas.DataModel.RemoveSelectedObjects();
                canvas.DataModel.AddObjectToSelectedList(holes[1]);
                inspector.Follow(canvas);
                Dispatcher.UIThread.RunJobs();
                Assert.Equal(20, ((CircleParameter)holes[0].ShapeParam).CenterPoint.X);
                Assert.Equal(50, ((CircleParameter)holes[1].ShapeParam).CenterPoint.X);
                _ = Assert.Single(window.GetVisualDescendants().OfType<TextBox>(), box => box.Name == "inspectorLeft");
            });
        }

        [Fact]
        public Task UnequalSelectedHolesStillHaveGroupEdgesButNotAnArbitraryPitch()
        {
            return WithInspector([Hole(20, 30), Hole(50, 30, 6)], (canvas, inspector, window, holes) =>
            {
                Assert.DoesNotContain(window.GetVisualDescendants().OfType<TextBox>(), box => box.Name is "inspectorAcross" or "inspectorDiameter");
                CadInspectorTests.Enter(window, CadInspectorTests.Box(window, "inspectorLeft"), "30");
                Assert.Equal<double>([30, 60], holes.Select(hole => ((CircleParameter)hole.ShapeParam).CenterPoint.X));
                Assert.Equal<double>([5, 6], holes.Select(hole => ((CircleParameter)hole.ShapeParam).Radius));
                _ = canvas.DataModel.DoUndo(canvas);
                inspector.Follow(canvas);
                Assert.Equal<double>([20, 50], holes.Select(hole => ((CircleParameter)hole.ShapeParam).CenterPoint.X));
            });
        }

        [Fact]
        public Task MovingThePlateInvalidatesCachedRelationsAndUndoRestoresThem()
        {
            return WithInspector([Hole(20, 30)], (canvas, inspector, window, holes) =>
            {
                Assert.Equal("20", CadInspectorTests.Box(window, "inspectorLeft").Text);
                // Pointer refreshes must reuse the containment result, but a geometry revision
                // for an unselected outline must invalidate it just like a selected-hole edit.
                for (int i = 0; i < 100; i++)
                {
                    inspector.Follow(canvas);
                }
                IDrawObject plate = canvas.DataModel.ActiveDrawingObjects.Single(shape => shape.ShapeParam is RectangleParameter);
                canvas.DataModel.MoveObjects(new UnitPoint(10, 0), [plate]);
                inspector.Follow(canvas);
                Assert.Equal("10", CadInspectorTests.Box(window, "inspectorLeft").Text);
                _ = canvas.DataModel.DoUndo(canvas);
                inspector.Follow(canvas);
                Assert.Equal("20", CadInspectorTests.Box(window, "inspectorLeft").Text);
                Assert.Equal(20, ((CircleParameter)holes[0].ShapeParam).CenterPoint.X);
            });
        }

        private static CircleTool Hole(double x, double y, double radius = 5)
        {
            return CircleTool.GetCircle(new CircleParameter(new UnitPoint(x, y), radius));
        }

        private static RectangleTool Plate(double x, double y, double width, double height)
        {
            return RectangleTool.GetRectangle(new RectangleParameter(new UnitPoint(x, y), width, height));
        }

        private static async Task WithInspector(IDrawObject[] holes, Action<CadCanvas, CadInspector, Window, IDrawObject[]> test)
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(() =>
            {
                CadCanvas canvas = new();
                canvas.Initialize();
                canvas.DataModel.AddObject(canvas.DataModel.ActiveLayer, Plate(0, 0, 150, 150));
                foreach (IDrawObject hole in holes)
                {
                    canvas.DataModel.AddObject(canvas.DataModel.ActiveLayer, hole);
                    canvas.DataModel.AddObjectToSelectedList(hole);
                }
                canvas.SetCommand(new SelectCommand());
                CadInspector inspector = new() { IsDocked = true };
                inspector.Follow(canvas);
                Window window = new() { Content = inspector, Width = 300, Height = 600 };
                window.Show();
                Dispatcher.UIThread.RunJobs();
                _ = window.CaptureRenderedFrame();
                test(canvas, inspector, window, holes);
                window.Close();
                return true;
            }, CancellationToken.None).ConfigureAwait(true);
        }
    }
}
