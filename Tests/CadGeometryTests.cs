using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.CAM.Bevel;
using SteelsCAM.CadCam.CAM.CommonCut;
using SteelsCAM.CadCam.CAM.Connections;
using SteelsCAM.CadCam.CAM.ImportExport;
using SteelsCAM.CadCam.CAM.Remnants;
using SteelsCAM.CadCam.CAM.Toolpaths;
using SteelsCAM.CadCam.Shared.Core;
using SteelsCAM.CadCam.Shared.Graphics.Geometry;
using SteelsCAM.CadCam.Shared.ImportExport;
using SteelsCAM.CadCam.Shared.Rendering;
using SteelsCAM.CadCam.Shared.RotatingCalipers;
using SteelsCAM.CadCam.Shared.ShapeHelpers;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Headless;
using ProtoBuf;
using SkiaSharp;
using SteelsCAM.CadCam.CAD.Input.InputParamClasses;
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.CAM.Commands;
using SteelsCAM.CadCam.CAM.Nesting;
using SteelsCAM.CadCam.CAM.Parts;
using ConnectPartsAutomaticallyCommand = SteelsCAM.CadCam.CAM.Commands.ConnectPartsAutomaticallyCommand;
using ConnectPartsManuallyCommand = SteelsCAM.CadCam.CAM.Commands.ConnectPartsManuallyCommand;
using ConnectingResult = SteelsCAM.CadCam.CAM.Commands.ConnectingResult;
using ConnectionStrategyInput = SteelsCAM.CadCam.CAM.Commands.ConnectionStrategyInput;
using CornerToCornerConnectionStrategyInput = SteelsCAM.CadCam.CAM.Commands.CornerToCornerConnectionStrategyInput;
using IConnectionStrategy = SteelsCAM.CadCam.CAM.Commands.IConnectionStrategy;
using LinearDimensionCommand = SteelsCAM.CadCam.CAD.Commands.LinearDimensionCommand;
using ModifyLeadOnCanvasCommand = SteelsCAM.CadCam.CAM.Commands.ModifyLeadOnCanvasCommand;
using VectorTextCommand = SteelsCAM.CadCam.CAD.Commands.VectorTextCommand;
using VectorTextParam = SteelsCAM.CadCam.CAD.Commands.VectorTextParam;
using SplineEntity = netDxf.Entities.Spline;
using Xunit;
using NetTopologySuite.Geometries.Prepared;
using SteelsCAM.CadCam.CAM.Rendering;
using DXFLibrary = SteelsCAM.CadCam.Shared.DXFLibrary;

namespace SteelsCAM.Tests
{
    /// <summary>Cad geometry tests.</summary>
    [Collection(nameof(DialogInteractionTests))]
    public sealed class CadGeometryTests
    {
        /// <summary>Verifies free-standing dimension points survive cloning and protobuf serialization.</summary>
        [Fact]
        public void OwnerlessDimensionDetailsKeepTheirPoints()
        {
            UnitPoint first = new(10, 20);
            UnitPoint second = new(40, 20);
            DimensionOwnerDetail detail = new(null, [first, second]);

            DimensionOwnerDetail cloned = detail.Clone(bool0: true);
            Assert.Null(cloned.OwnerObject);
            Assert.NotSame(detail.Points, cloned.Points);
            Assert.Equal(new[] { first, second }, cloned.Points);

            using MemoryStream stream = new();
            Serializer.Serialize(stream, cloned);
            stream.Position = 0;
            DimensionOwnerDetail reopened = Serializer.Deserialize<DimensionOwnerDetail>(stream);
            Assert.Null(reopened.OwnerObject);
            Assert.Equal(new[] { first, second }, reopened.Points);
        }

        /// <summary>Checks that DXF intersection dispatch preserves the caller's point on a miss.</summary>
        [Fact]
        public void DxfIntersectionsReturnTheCrossingAndPreserveThePointOnAMiss()
        {
            LineTool first = LineTool.GetLine(new LineParameter(new UnitPoint(0, 0), new UnitPoint(10, 0)));
            LineTool second = LineTool.GetLine(new LineParameter(new UnitPoint(5, -5), new UnitPoint(5, 5)));
            UnitPoint intersection = UnitPoint.Empty;

            Assert.True(ImportDxfHelper.IsObjectsIntersecting(first, second, ref intersection));
            Assert.Equal(new UnitPoint(5, 0), intersection);

            LineTool disjoint = LineTool.GetLine(new LineParameter(new UnitPoint(20, -5), new UnitPoint(20, 5)));
            Assert.False(ImportDxfHelper.IsObjectsIntersecting(first, disjoint, ref intersection));
            PointTool point = PointTool.GetPoint(new PointParameter(intersection));
            Assert.False(ImportDxfHelper.IsObjectsIntersecting(first, point, ref intersection));
            Assert.Equal(new UnitPoint(5, 0), intersection);
        }

        /// <summary>Checks that unsupported shapes do not affect intersection resolution between contour segments.</summary>
        [Fact]
        public void OffsetLoopResolutionSkipsUnsupportedShapesAndTrimsCrossingLines()
        {
            PointTool point = PointTool.GetPoint(new PointParameter(1, 2));
            LineTool first = LineTool.GetLine(new LineParameter(new UnitPoint(0, 0), new UnitPoint(10, 0)));
            LineTool second = LineTool.GetLine(new LineParameter(new UnitPoint(5, -5), new UnitPoint(5, 5)));
            List<IDrawObject> contour = [point, first, second];

            ShapeHelperExtended.ResolveLoops(contour);

            Assert.Same(point, contour[0]);
            Assert.Equal(new UnitPoint(5, 0), first.LineParam.EndPoint);
            Assert.Equal(first.LineParam.EndPoint, second.LineParam.StartPoint);
        }

        /// <summary>Checks that dimension input copies geometry and rejects a missing parameter.</summary>
        [Fact]
        public void DimensionInputReadsTypedPointsAndRejectsMissingParameters()
        {
            UnitPoint start = new(2, 3);
            UnitPoint end = new(12, 3);
            UnitPoint location = new(10, 15);
            HorizontalDimensionParameter geometry = new(location, start, end, [])
            {
                Step1point = start,
                Step2point = end,
                Step3point = location
            };

            DimensionInputParameter input = new(geometry);

            Assert.Equal(CommonEnums.DimensionType.Horizontal, input.DimensionType);
            Assert.Equal((2.0, 3.0), (input.Xs, input.Ys));
            Assert.Equal((12.0, 3.0), (input.Xe, input.Ye));
            Assert.Equal((10.0, 15.0), (input.XLocationPoint, input.YLocationPoint));
            _ = Assert.Throws<ArgumentNullException>(() => new DimensionInputParameter((HorizontalDimensionParameter)null!));
        }

        /// <summary>Checks that a dimension command can be refreshed before a property editor is available.</summary>
        [Fact]
        public void RefreshingADimensionWithoutAPropertyEditorDoesNothing()
        {
            LinearDimensionCommand command = new();

            Assert.Null(Record.Exception(command.UpdateRuntimeDimensionTool));
        }

        /// <summary>Checks that point editing accepts read-only selections and ignores other shapes.</summary>
        [Fact]
        public void PointInputUpdatesOnlyPointsInAReadOnlySelection()
        {
            PointTool point = PointTool.GetPoint(new PointParameter(1, 2));
            UnitPoint lineStart = new(0, 0);
            LineTool line = LineTool.GetLine(new LineParameter(lineStart, new UnitPoint(3, 4)));
            PointInputParameter input = new(new PointParameter(5, 6));

            input.UpdateOriginalObjects(Array.AsReadOnly<IDrawObject>([line, point]));

            Assert.Equal(new UnitPoint(5, 6), point.PointParam.Point);
            Assert.Equal(lineStart, line.LineParam.StartPoint);
        }

        /// <summary>Connection boundary splits at the guide endpoint without changing the source line.</summary>
        [Fact]
        public void ConnectionBoundarySplitsAtTheGuideEndpointWithoutChangingTheSourceLine()
        {
            UnitPoint start = new(0, 0);
            UnitPoint join = new(4, 0);
            UnitPoint end = new(10, 0);
            LineTool boundary = LineTool.GetLine(new LineParameter(start, end));
            LineTool guide = LineTool.GetLine(new LineParameter(join, new UnitPoint(4, 5)));
            LineTool separate = LineTool.GetLine(new LineParameter(new UnitPoint(12, 0), new UnitPoint(12, 5)));

            List<IDrawObject> pieces = ConnectPartCommandHelper.SplitBoundaryAtConnection(boundary, guide, separate, 0.01, out UnitPoint oppositeEnd);

            Assert.Collection(pieces,
                first => Assert.Equal((start, join), (ShapeHelper.GetStartPoint(first), ShapeHelper.GetEndPoint(first))),
                second => Assert.Equal((join, end), (ShapeHelper.GetStartPoint(second), ShapeHelper.GetEndPoint(second))));
            Assert.Equal(end, oppositeEnd);
            Assert.Equal(start, boundary.LineParam.StartPoint);
            Assert.Equal(end, boundary.LineParam.EndPoint);
        }

        /// <summary>Connection boundary with no meeting point or an unsupported line type produces no split.</summary>
        [Fact]
        public void ConnectionBoundaryWithNoMeetingPointOrAnUnsupportedLineTypeProducesNoSplit()
        {
            UnitPoint start = new(0, 0);
            UnitPoint end = new(10, 0);
            LineTool boundary = LineTool.GetLine(new LineParameter(start, end));
            LineTool first = LineTool.GetLine(new LineParameter(new UnitPoint(2, 1), new UnitPoint(2, 5)));
            LineTool second = LineTool.GetLine(new LineParameter(new UnitPoint(6, 1), new UnitPoint(6, 5)));
            LineToolExtended extended = LineToolExtended.GetLine(new LineExtendedParameter(start, end));

            Assert.Empty(ConnectPartCommandHelper.SplitBoundaryAtConnection(boundary, first, second, 0.01, out UnitPoint noMeetingPoint));
            Assert.True(noMeetingPoint.IsNull);
            Assert.Empty(ConnectPartCommandHelper.SplitBoundaryAtConnection(extended, first, second, 0.01, out UnitPoint unsupportedMeetingPoint));
            Assert.True(unsupportedMeetingPoint.IsNull);
        }

        /// <summary>Arc connection boundary uses the second guide and rejects guides outside the arc.</summary>
        [Fact]
        public void ArcConnectionBoundaryUsesTheSecondGuideAndRejectsGuidesOutsideTheArc()
        {
            UnitPoint center = new(0, 0);
            ArcTool boundary = ArcTool.GetArc(new ArcParameter(center, 10, 0, 180));
            UnitPoint firstJoint = new(6, 8);
            UnitPoint secondJoint = new(-6, 8);
            LineTool first = LineTool.GetLine(new LineParameter(firstJoint, new UnitPoint(6, 20)));
            LineTool second = LineTool.GetLine(new LineParameter(secondJoint, new UnitPoint(-6, 20)));
            LineTool separate = LineTool.GetLine(new LineParameter(new UnitPoint(11, 0), new UnitPoint(11, 5)));

            List<IDrawObject> pieces = ConnectPartCommandHelper.SplitBoundaryAtConnection(boundary, first, second, 0.01, out UnitPoint oppositeEnd);

            Assert.Equal(2, pieces.Count);
            Assert.All(pieces, piece => Assert.True(ArcHelper.IsPointOnArc(Assert.IsType<ArcTool>(piece).ArcParam, secondJoint, 0.01)));
            Assert.Equal(boundary.ArcParam.EndPoint, oppositeEnd);
            Assert.Empty(ConnectPartCommandHelper.SplitBoundaryAtConnection(boundary, separate, separate, 0.01, out UnitPoint noMeetingPoint));
            Assert.True(noMeetingPoint.IsNull);
        }

        /// <summary>Connection without revert geometry leaves the joined part intact.</summary>
        [Fact]
        public void ConnectionWithoutRevertGeometryLeavesTheJoinedPartIntact()
        {
            CircleTool outline = CircleTool.GetCircle(new CircleParameter(new UnitPoint(8, 8), 5));
            CloseShapeTool? boundary = CloseShapeTool.CreateCloseShapeFromShapes([outline]);
            CAMShapeTool part = CAMShapeTool.CreateDirectCAMShape(boundary!);
            IDrawObject originalEdge = Assert.Single(part.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects);
            ConnectionData connection = new()
            {
                ConnectionLine1 = LineTool.GetLine(new LineParameter(new UnitPoint(1, 0), new UnitPoint(1, 4))),
                ConnectionLine2 = LineTool.GetLine(new LineParameter(new UnitPoint(2, 0), new UnitPoint(2, 4)))
            };
            part.CAMShapeParam.ConnectionDataContainer = new ConnectionDataContainer([connection]);

            Assert.Null(ConnectPartCommandHelper.DeletePartConnectionV2(part, connection));

            Assert.Same(connection, Assert.Single(part.CAMShapeParam.ConnectionDataContainer.ConnectionsList));
            Assert.Same(originalEdge, Assert.Single(part.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects));
        }

        /// <summary>Verifies that missing parts sort before defined parts.</summary>
        [Fact]
        public void CamShapeAreaComparerOrdersMissingParts()
        {
            CAMShapeComparerAreaWise comparer = new();
            CAMShapeTool shape = new();

            Assert.Equal(0, comparer.Compare(null, null));
            Assert.Equal(-1, comparer.Compare(null, shape));
            Assert.Equal(1, comparer.Compare(shape, null));
        }

        /// <summary>Unit point equality works in hash collections.</summary>
        [Fact]
        public void UnitPointEqualityWorksInHashCollections()
        {
            UnitPoint point = new(10.0000001, 20.0000001);
            HashSet<UnitPoint> points = [new UnitPoint(10, 20), UnitPoint.Empty];

            Assert.Contains(point, points);
            Assert.Contains(new UnitPoint(double.NaN, double.NaN), points);
            Assert.DoesNotContain(new UnitPoint(10.000001, 20), points);
        }

        /// <summary>Read only drawing batches are indexed and recorded for undo.</summary>
        [Fact]
        public void ReadOnlyDrawingBatchesAreIndexedAndRecordedForUndo()
        {
            DataModel drawing = new();
            ICanvasLayer layer = drawing.ActiveLayer;
            drawing.UndoRedoBuffer.EnableCapture();
            drawing.AddObjects(layer, null);
            drawing.AddObjects(layer, []);
            Assert.Empty(layer.Objects);
            Assert.False(drawing.CanUndo());

            LineTool first = LineTool.GetLine(new LineParameter(new UnitPoint(0, 0), new UnitPoint(10, 0)));
            LineTool second = LineTool.GetLine(new LineParameter(new UnitPoint(0, 20), new UnitPoint(10, 20)));
            IReadOnlyList<IDrawObject> batch = Array.AsReadOnly<IDrawObject>([first, second]);
            drawing.AddObjects(layer, batch);

            Assert.Equal(batch, layer.Objects);
            Assert.Same(layer, first.ShapeParam.Layer);
            Assert.Same(first, Assert.Single(layer.RTree.Search(5, 0, 0.1)).Data);
            Assert.True(drawing.CanUndo());
        }

        /// <summary>Rectangle intersection returns line and curve indices and skips other shapes.</summary>
        [Fact]
        public void RectangleIntersectionReturnsLineAndCurveIndicesAndSkipsOtherShapes()
        {
            RectangleF rectangle = new(0, 0, 6, 4);
            GuideTool guide = GuideTool.GetGuide(new GuideParameter());
            LineTool crossing = LineTool.GetLine(new LineParameter(new UnitPoint(-1, 1), new UnitPoint(8, 1)));
            CurveTool curve = CurveTool.GetCurve(new CurveParameter(new UnitPoint(5, 0), 2, 0, 90));
            LineTool outside = LineTool.GetLine(new LineParameter(new UnitPoint(-1, 7), new UnitPoint(8, 7)));
            IReadOnlyList<IDrawObject> drawing = [guide, crossing, curve, outside];

            Assert.Equal([1, 2], ShapeHelper.GetIndicesRectangleLineCurveIntersectionOnly(rectangle, drawing));
            Assert.Equal(1, Assert.Single(ShapeHelper.GetIndicesRectangleLineCurveIntersectionOnly(rectangle, drawing, bool0: true)));
            Assert.Empty(ShapeHelper.GetIndicesRectangleLineCurveIntersectionOnly(rectangle, [guide, outside]));
        }

        /// <summary>Empty contours do not create geometry.</summary>
        [Fact]
        public void EmptyContoursDoNotCreateGeometry()
        {
            Assert.Null(CanvasContour.CreateGeometry([], retainFigures: true));

            LineTool line = LineTool.GetLine(new LineParameter(new UnitPoint(0, 0), new UnitPoint(10, 5)));
            Assert.NotNull(CanvasContour.CreateGeometry(line, retainFigures: true));
        }

        /// <summary>Contour endpoints follow clockwise arc direction.</summary>
        [Fact]
        public void ContourEndpointsFollowClockwiseArcDirection()
        {
            UnitPoint start = new(5, 0);
            UnitPoint end = new(0, 5);
            ArcTool arc = ArcTool.GetArc(new ArcParameter(new UnitPoint(0, 0), 5, start, end, CommonEnums.EArc3PDirection.kCW));

            Assert.Equal(start, ShapeHelper.GetStartPoint(arc));
            Assert.Equal(end, ShapeHelper.GetEndPoint(arc));
            StartPointEndPointPair endpoints = Assert.IsType<StartPointEndPointPair>(ShapeHelper.GetStartPointEndPointPair(arc));
            Assert.Equal(start, endpoints.StartPoint);
            Assert.Equal(end, endpoints.EndPoint);
        }

        /// <summary>Spline pairs use sampled endpoints.</summary>
        [Fact]
        public void SplinePairsUseSampledEndpoints()
        {
            UnitPoint firstControlPoint = new(1, 2);
            UnitPoint lastControlPoint = new(9, 8);
            UnitPoint firstSample = new(2, 4);
            UnitPoint lastSample = new(8, 6);
            SplineParameter parameter = new([firstControlPoint, lastControlPoint], [], 1, 0, 0, [1f, 1f], [firstSample, lastSample]);
            SplineTool spline = SplineTool.GetSpline(parameter);

            Assert.Equal(firstControlPoint, ShapeHelper.GetStartPoint(spline));
            Assert.Equal(lastControlPoint, ShapeHelper.GetEndPoint(spline));
            StartPointEndPointPair endpoints = Assert.IsType<StartPointEndPointPair>(ShapeHelper.GetStartPointEndPointPair(spline));
            Assert.Equal(firstSample, endpoints.StartPoint);
            Assert.Equal(lastSample, endpoints.EndPoint);
            spline.SplineParam.SplinePoints.Clear();
            Assert.Null(ShapeHelper.GetStartPointEndPointPair(spline));
        }

        /// <summary>Shapes without endpoints do not break connections between lines.</summary>
        [Fact]
        public void ShapesWithoutEndpointsDoNotBreakConnectionsBetweenLines()
        {
            GuideTool guide = GuideTool.GetGuide(new GuideParameter());
            LineTool first = LineTool.GetLine(new LineParameter(new UnitPoint(0, 0), new UnitPoint(5, 0)));
            LineTool second = LineTool.GetLine(new LineParameter(new UnitPoint(5, 0), new UnitPoint(10, 0)));

            Assert.True(ShapeHelper.GetStartPoint(guide).IsEmpty);
            Assert.True(ShapeHelper.GetEndPoint(guide).IsEmpty);
            Assert.Null(ShapeHelper.GetStartPointEndPointPair(guide));
            Assert.Null(ShapeHelper.GetStartPointEndPointPair(null));

            IReadOnlyList<List<IDrawObject>> groups = ConnectionHelper.GetConnectedObjectsCollection(0.001, [first, guide, second]);

            Assert.Collection(groups,
                chain => Assert.Equal(new IDrawObject[] { first, second }, chain),
                chain => Assert.Same(guide, Assert.Single(chain)));
        }

        /// <summary>Shape measurements use the typed geometry.</summary>
        [Fact]
        public void ShapeMeasurementsUseTheTypedGeometry()
        {
            UnitPoint center = new(2, 3);
            ArcTool arc = ArcTool.GetArc(new ArcParameter(center, 5, 0, 90));
            LineTool line = LineTool.GetLine(new LineParameter(new UnitPoint(0, 0), new UnitPoint(10, 0)));

            Assert.Equal(5, ShapeHelper.Smethod87(arc));
            Assert.Equal(center, ShapeHelper.Smethod88(arc));
            Assert.Equal(5 * Math.PI / 2, ShapeHelper.Smethod86(arc), 4);
            Assert.Equal(10, ShapeHelper.Smethod86(line));
            Assert.Equal(-1, ShapeHelper.Smethod86(null));
            Assert.Equal(-1, ShapeHelper.Smethod87(line));
        }

        /// <summary>Shape projection and hit test keep their own tolerances.</summary>
        [Fact]
        public void ShapeProjectionAndHitTestKeepTheirOwnTolerances()
        {
            LineTool line = LineTool.GetLine(new LineParameter(new UnitPoint(0, 0), new UnitPoint(10, 0)));
            UnitPoint nearby = new(5, 0.04);

            Assert.Equal(new UnitPoint(5, 0), ShapeHelper.ProjectPointOntoShape(line, nearby));
            Assert.True(ShapeHelper.IsPointOnGeometry(line, nearby, 0.05));
            Assert.False(ShapeHelper.IsPointOnGeometry(line, nearby, 0.02));
            Assert.True(ShapeHelper.ProjectPointOntoShape(null, nearby).IsEmpty);
            Assert.False(ShapeHelper.IsPointOnGeometry(null, nearby, 0.05));
        }

        /// <summary>Ordering opposing lines keeps the first line and reverses the second.</summary>
        [Fact]
        public void OrderingOpposingLinesKeepsTheFirstLineAndReversesTheSecond()
        {
            LineTool first = LineTool.GetLine(new LineParameter(new UnitPoint(0, 0), new UnitPoint(10, 0)));
            LineTool second = LineTool.GetLine(new LineParameter(new UnitPoint(10, 3), new UnitPoint(0, 3)));

            ShapeHelper.OrderShape(first, second);

            Assert.Equal(new UnitPoint(0, 0), first.LineParam.StartPoint);
            Assert.Equal(new UnitPoint(10, 0), first.LineParam.EndPoint);
            Assert.Equal(new UnitPoint(0, 3), second.LineParam.StartPoint);
            Assert.Equal(new UnitPoint(10, 3), second.LineParam.EndPoint);
        }

        /// <summary>Lightweight contour geometry keeps the original drawing.</summary>
        [Fact]
        public void LightweightContourGeometryKeepsTheOriginalDrawing()
        {
            UnitPoint first = new(0, 0);
            UnitPoint second = new(5, 0);
            UnitPoint third = new(5, 5);
            PolyLineTool polyline = PolyLineTool.GetPolyLine([first, second, third]);
            CurveTool curve = CurveTool.GetCurve(new CurveParameter(new UnitPoint(0, 0), 5, 0, 90));
            curve.CurveParam.OriginalDrawing = polyline;

            List<QuadrantDrawingObject>? shapes = QuadrantDrawingObjectHelper.ConvertDrawingObjectsToQuadrantDrawingObjects(
                CommonEnums.QuadrantWiseOperationType.CreateCloseShape, [curve, polyline]);

            Assert.NotNull(shapes);
            Assert.Collection(shapes,
                item =>
                {
                    LightCurveParameter parameter = Assert.IsType<LightCurveParameter>(Assert.Single(item.CloseShapeData.LightWeightShapeParameters));
                    Assert.Equal(5, parameter.Radius);
                    Assert.Same(polyline, parameter.OriginalDrawing);
                },
                item =>
                {
                    IReadOnlyList<IShapeParameter> parameters = item.CloseShapeData.LightWeightShapeParameters;
                    Assert.Equal(2, parameters.Count);
                    Assert.All(parameters, parameter => Assert.Same(polyline, Assert.IsType<LightLineParameter>(parameter).OriginalDrawing));
                });
            Assert.Empty(new CloseShapeData().LightWeightShapeParameters);
        }

        /// <summary>Ellipse lead angle finds the first intersecting segment.</summary>
        [Fact]
        public void EllipseLeadAngleFindsTheFirstIntersectingSegment()
        {
            UnitPoint center = new(0, 0);
            LineTool first = LineTool.GetLine(new LineParameter(new UnitPoint(7, -2), new UnitPoint(7, 2)));
            LineTool second = LineTool.GetLine(new LineParameter(new UnitPoint(5, -2), new UnitPoint(5, 2)));
            GuideTool guide = GuideTool.GetGuide(new GuideParameter());

            Assert.Same(first, EllipseHelper.GetEllipsePolyLineAtAngle([guide, first, second], 10, center, 0));
            Assert.Null(EllipseHelper.GetEllipsePolyLineAtAngle([first, second], 3, center, 0));
            Assert.Null(EllipseHelper.GetEllipsePolyLineAtAngle([], 10, center, 0));
        }

        [Theory]
        [InlineData(false, CommonEnums.EArc3PDirection.kCCW)]
        [InlineData(true, CommonEnums.EArc3PDirection.kCW)]
        internal void ContourDirectionSkipsEmptySegments(bool clockwise, CommonEnums.EArc3PDirection direction)
        {
            UnitPoint first = new(0, 0);
            UnitPoint second = clockwise ? new UnitPoint(0, 10) : new UnitPoint(15, 0);
            UnitPoint third = clockwise ? new UnitPoint(15, 0) : new UnitPoint(0, 10);
            GuideTool guide = GuideTool.GetGuide(new GuideParameter());
            List<IDrawObject> contour =
            [
                LineTool.GetLine(new LineParameter(first, second)),
                guide,
                LineTool.GetLine(new LineParameter(second, third)),
                LineTool.GetLine(new LineParameter(third, first))
            ];

            Assert.Empty(guide.GetPolylinePoints(isAllPoints: true));
            Assert.Equal([first, second, third, first], ShapeHelper.GetShapePoints(contour));
            Assert.Equal(direction, ShapeHelper.GetDirection(contour));
            Assert.Equal(CommonEnums.EArc3PDirection.kCCW, ShapeHelper.GetDirection([guide]));
            Assert.Equal(0.0, CloseShapeTool.GetClosedShape(new CloseShapeParameter()).GetNetArea());
        }

        /// <summary>Safe drawing numbers try us format before the localized fallback.</summary>
        [Fact]
        public void SafeDrawingNumbersTryUsFormatBeforeTheLocalizedFallback()
        {
            CultureInfo original = CultureInfo.CurrentUICulture;
            try
            {
                CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("fr-FR");
                Assert.Equal(1234.5, "1,234.5".ConvertToDoubleSafe());
                Assert.Equal(1234.5, "1\u202f234,5".ConvertToDoubleSafe());
                Assert.Equal(0, "unavailable".ConvertToInt32Safe());
                Assert.Equal(0, 100_000.ConvertToInt16Safe());
                Assert.Equal(0f, DateTime.UnixEpoch.ConvertToSingleSafe());
            }
            finally
            {
                CultureInfo.CurrentUICulture = original;
            }
        }

        /// <summary>Rebuilding cam geometry clears removed micro joint arrows.</summary>
        [Fact]
        public async Task RebuildingCamGeometryClearsRemovedMicroJointArrows()
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(() =>
            {
                VerifyMicroJointArrowsReset();
                return true;
            }, CancellationToken.None).ConfigureAwait(true);
        }

        private static void VerifyMicroJointArrowsReset()
        {
            UnitPoint lowerLeft = new(0, 0);
            UnitPoint upperLeft = new(0, 25);
            UnitPoint upperRight = new(50, 25);
            UnitPoint lowerRight = new(50, 0);
            CloseShapeTool? outline = CloseShapeTool.CreateCloseShapeFromShapes([
                LineTool.GetLine(new LineParameter(lowerLeft, upperLeft)),
                LineTool.GetLine(new LineParameter(upperLeft, upperRight)),
                LineTool.GetLine(new LineParameter(upperRight, lowerRight)),
                LineTool.GetLine(new LineParameter(lowerRight, lowerLeft))
            ]);
            CAMShapeTool part = new()
            {
                ShapeParam = new CAMShapeParameter { ClosedShapeOuterLayer = outline }
            };
            IDrawObject edge = part.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects[1];
            CommonEnums.EOperationMode originalMode = edge.OperationMode.Mode;
            edge.OperationMode.Mode = CommonEnums.EOperationMode.MicroJoint;

            CamGeometry geometry = new(part, retainFigures: true);
            geometry.CreateCamGeometry();
            int withMicroJoint = CountDrawnPaths(geometry);

            edge.OperationMode.Mode = originalMode;
            geometry.CreateCamGeometry();
            int withoutMicroJoint = CountDrawnPaths(geometry);

            Assert.True(withoutMicroJoint > 0);
            Assert.Equal(withoutMicroJoint + 2, withMicroJoint);

            static int CountDrawnPaths(CamGeometry geometry)
            {
                int count = 0;
                DisplayColors colors = new(Configuration.GetConfiguration());
                geometry.DrawPrint((_, _, _) => count++, colors, 1, fillShape: false);
                return count;
            }
        }

        /// <summary>Generated kerf curve connects trimmed edges.</summary>
        [Theory]
        [InlineData(false, 0)]
        [InlineData(false, 1)]
        [InlineData(true, 0)]
        [InlineData(true, 1)]
        public void GeneratedKerfCurveConnectsTrimmedEdges(bool extended, int distance)
        {
            UnitPoint lowerLeft = new(0, 0);
            UnitPoint upperLeft = new(0, 25);
            UnitPoint upperRight = new(50, 25);
            UnitPoint lowerRight = new(50, 0);
            LineParameter incoming = new(lowerLeft, upperLeft) { EpExtendedDistance = distance };
            LineParameter outgoing = new(upperLeft, upperRight) { SpExtendedDistance = distance };
            CloseShapeTool? contour = CloseShapeTool.CreateCloseShapeFromShapes([
                LineTool.GetLine(incoming),
                LineTool.GetLine(outgoing),
                LineTool.GetLine(new LineParameter(upperRight, lowerRight)),
                LineTool.GetLine(new LineParameter(lowerRight, lowerLeft))
            ]);

            if (extended)
            {
                GeneratedCurveAddRemoveHelper.AddGeneratedCurvesExtended(contour!, 2);
            }
            else
            {
                GeneratedCurveAddRemoveHelper.AddGeneratedCurves(contour!, 2);
            }

            List<IDrawObject> objects = contour!.CloseShapeParam.DrawingObjects;
            Assert.Equal(4 + distance, objects.Count);
            if (distance == 0)
            {
                Assert.DoesNotContain(objects, shape => shape.ShapeParam.IsGeneratedObject());
                return;
            }

            ArcTool generated = Assert.IsType<ArcTool>(Assert.Single(objects, shape => shape.ShapeParam.IsGeneratedObject()));
            Assert.Equal(1, generated.ArcParam.Radius, 6);
            UnitPoint[] endpoints = [generated.ArcParam.StartPoint, generated.ArcParam.EndPoint];
            Assert.Contains(endpoints, point => point.IsEqual(new UnitPoint(0, 24)));
            Assert.Contains(endpoints, point => point.IsEqual(new UnitPoint(1, 25)));
            Assert.Contains(objects.OfType<LineTool>(), line => line.LineParam.EndPoint.IsEqual(new UnitPoint(0, 24)));
            Assert.Contains(objects.OfType<LineTool>(), line => line.LineParam.StartPoint.IsEqual(new UnitPoint(1, 25)));
        }

        /// <summary>Removing generated transition restores both corner edges.</summary>
        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void RemovingGeneratedTransitionRestoresBothCornerEdges(bool useArc)
        {
            CloseShapeTool contour = RoundedTransitionContour(splitTransition: false, wrapTransition: false, disconnectNext: false, useArc);

            GeneratedCurveAddRemoveHelper.RemoveGeneratedCurves(contour);

            List<IDrawObject> edges = contour.CloseShapeParam.DrawingObjects;
            Assert.Equal(4, edges.Count);
            Assert.DoesNotContain(edges, edge => edge.ShapeParam.IsGeneratedObject());
            LineParameter previous = Assert.IsType<LineTool>(edges[0]).LineParam;
            LineParameter next = Assert.IsType<LineTool>(edges[1]).LineParam;
            Assert.True(previous.EndPoint.IsEqual(new UnitPoint(0, 10)));
            Assert.True(previous.EndPoint.IsEqual(next.StartPoint));
            Assert.Equal(1, previous.EpExtendedDistance, 6);
            Assert.Equal(1, next.SpExtendedDistance, 6);
        }

        /// <summary>Removing generated transition preserves the adjacent arc.</summary>
        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void RemovingGeneratedTransitionPreservesTheAdjacentArc(bool reverse)
        {
            UnitPoint arcCenter = new(-4, 9);
            UnitPoint arcStart = new(-4, 5);
            UnitPoint join = new(0, 9);
            UnitPoint transitionEnd = new(-1, 10);
            List<IDrawObject> edges =
            [
                ArcTool.GetArc(new ArcParameter(arcCenter, 4, arcStart, join, CommonEnums.EArc3PDirection.kCCW)),
                ArcTool.GetArc(new ArcParameter(new UnitPoint(-1, 9), 1, join, transitionEnd, CommonEnums.EArc3PDirection.kCCW, isGenerated: true)),
                LineTool.GetLine(new LineParameter(transitionEnd, new UnitPoint(10, 10))),
                LineTool.GetLine(new LineParameter(new UnitPoint(10, 10), new UnitPoint(10, 0))),
                LineTool.GetLine(new LineParameter(new UnitPoint(10, 0), arcStart))
            ];
            if (reverse)
            {
                edges.Reverse();
                for (int i = 0; i < edges.Count; i++)
                {
                    if (edges[i] is ArcTool original)
                    {
                        ArcParameter parameter = original.ArcParam;
                        edges[i] = ArcTool.GetArc(new ArcParameter(parameter.CenterPoint, parameter.Radius, parameter.EndPoint,
                            parameter.StartPoint, CommonEnums.EArc3PDirection.kCW, parameter.IsGenerated));
                    }
                    else
                    {
                        edges[i].ShapeParam.ChangeParameterOrder();
                    }
                }
            }
            CloseShapeTool? contour = CloseShapeTool.CreateCloseShapeFromShapes(edges);

            GeneratedCurveAddRemoveHelper.RemoveGeneratedCurves(contour);

            List<IDrawObject> restored = contour!.CloseShapeParam.DrawingObjects;
            Assert.Equal(4, restored.Count);
            ArcParameter arc = Assert.Single(restored.OfType<ArcTool>()).ArcParam;
            UnitPoint intersection = new(-4 + Math.Sqrt(15), 10);
            Assert.Equal(4, arc.Radius, 6);
            Assert.Equal(arcCenter, arc.CenterPoint);
            Assert.True(intersection.EqualsInPrecision(reverse ? arc.StartPoint : arc.EndPoint, 0.0001));
            LineParameter line = Assert.Single(restored.OfType<LineTool>(),
                item => (reverse ? item.LineParam.StartPoint : item.LineParam.EndPoint).IsEqual(new UnitPoint(10, 10))).LineParam;
            Assert.True(intersection.EqualsInPrecision(reverse ? line.EndPoint : line.StartPoint, 0.0001));
        }

        /// <summary>Replacing consecutive transitions joins tangents across the contour.</summary>
        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void ReplacingConsecutiveTransitionsJoinsTangentsAcrossTheContour(bool wrapTransition)
        {
            CloseShapeTool contour = RoundedTransitionContour(splitTransition: true, wrapTransition, disconnectNext: false, useArc: false);
            List<IDrawObject> edges = contour.CloseShapeParam.DrawingObjects;
            string[] retainedIds = [.. edges.Where(edge => !edge.ShapeParam.IsGeneratedObject()).Select(edge => edge.Id)];

            GeneratedCurveAddRemoveHelper.RemoveReplaceGeneratedCurvesWithFunc(contour, _ => false);

            Assert.Equal(8, edges.Count);
            Assert.Equal(4, edges.Count(edge => edge.ShapeParam.IsReplacementObject));
            Assert.DoesNotContain(edges, edge => edge.ShapeParam.IsGeneratedObject());
            Assert.Equal(retainedIds, edges.Where(edge => !edge.ShapeParam.IsReplacementObject).Select(edge => edge.Id));
            for (int i = 0; i < edges.Count; i++)
            {
                IDrawObject next = edges[(i + 1) % edges.Count];
                Assert.True(ShapeHelper.GetEndPoint(edges[i]).EqualsInPrecision(ShapeHelper.GetStartPoint(next), 0.001));
            }
        }

        /// <summary>Missing transition connection leaves both original edges unchanged.</summary>
        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void MissingTransitionConnectionLeavesBothOriginalEdgesUnchanged(bool replace)
        {
            CloseShapeTool contour = RoundedTransitionContour(splitTransition: replace, wrapTransition: false, disconnectNext: true, useArc: false);
            List<IDrawObject> edges = contour.CloseShapeParam.DrawingObjects;
            UnitPoint[] endpoints = [.. edges.SelectMany(edge => new[] { ShapeHelper.GetStartPoint(edge), ShapeHelper.GetEndPoint(edge) })];

            if (replace)
            {
                GeneratedCurveAddRemoveHelper.RemoveReplaceGeneratedCurvesWithFunc(contour, _ => false);
            }
            else
            {
                GeneratedCurveAddRemoveHelper.RemoveGeneratedCurves(contour);
            }

            Assert.Equal(replace ? 6 : 5, edges.Count);
            Assert.Equal(endpoints, edges.SelectMany(edge => new[] { ShapeHelper.GetStartPoint(edge), ShapeHelper.GetEndPoint(edge) }));
            Assert.All(edges, edge =>
            {
                Assert.Equal(0, edge.ShapeParam.SpExtendedDistance);
                Assert.Equal(0, edge.ShapeParam.EpExtendedDistance);
            });
        }

        /// <summary>All generated contour has no replacement neighbors.</summary>
        [Fact]
        public void AllGeneratedContourHasNoReplacementNeighbors()
        {
            CloseShapeTool rounded = RoundedTransitionContour(splitTransition: true, wrapTransition: false, disconnectNext: false, useArc: false);
            CloseShapeTool? contour = CloseShapeTool.CreateCloseShapeFromShapes(
                [.. rounded.CloseShapeParam.DrawingObjects.Where(edge => edge.ShapeParam.IsGeneratedObject())]);
            List<IDrawObject> edges = contour!.CloseShapeParam.DrawingObjects;
            IDrawObject[] original = [.. edges];

            GeneratedCurveAddRemoveHelper.RemoveReplaceGeneratedCurvesWithFunc(contour, _ => false);

            Assert.Equal(original, edges);
        }

        private static CloseShapeTool RoundedTransitionContour(bool splitTransition, bool wrapTransition, bool disconnectNext, bool useArc)
        {
            UnitPoint start = new(0, 9);
            UnitPoint end = new(1, 10);
            UnitPoint center = new(1, 9);
            UnitPoint middle = new(1 - Math.Sqrt(0.5), 9 + Math.Sqrt(0.5));
            List<IDrawObject> edges = [LineTool.GetLine(new LineParameter(new UnitPoint(0, 0), start))];
            edges.Add(Transition(start, splitTransition ? middle : end));
            if (splitTransition)
            {
                edges.Add(Transition(middle, end));
            }
            edges.Add(LineTool.GetLine(new LineParameter(disconnectNext ? new UnitPoint(3, 10) : end, new UnitPoint(10, 10))));
            edges.Add(LineTool.GetLine(new LineParameter(new UnitPoint(10, 10), new UnitPoint(10, 0))));
            edges.Add(LineTool.GetLine(new LineParameter(new UnitPoint(10, 0), new UnitPoint(0, 0))));

            if (wrapTransition)
            {
                edges = [.. edges.Skip(2), .. edges.Take(2)];
            }
            return CloseShapeTool.CreateCloseShapeFromShapes(edges)!;

            IDrawObject Transition(UnitPoint first, UnitPoint last)
            {
                return useArc
                    ? ArcTool.GetArc(new ArcParameter(center, 1, first, last, CommonEnums.EArc3PDirection.kCW, isGenerated: true))
                    : CurveTool.GetCurve(new CurveParameter(center, 1, first, last, CommonEnums.EArc3PDirection.kCW) { IsGenerated = true });
            }
        }

        /// <summary>Lead intersection enumerates nested parts once.</summary>
        [Theory]
        [InlineData(false, false)]
        [InlineData(false, true)]
        [InlineData(true, false)]
        [InlineData(true, true)]
        public void LeadIntersectionEnumeratesNestedPartsOnce(bool useManualDirection, bool intersects)
        {
            CAMShapeTool target = Rectangle(0, 0, 10, 10);
            CAMShapeTool nestedPart = Rectangle(intersects ? 2 : 100, 12, 3, 5);
            OuterCloseShapeLeadPoint lead = new()
            {
                CamShape = target,
                LeadInPoint = new UnitPoint(4, 20),
                LiloPointOnShape = new UnitPoint(4, 10),
                LeadOutPoint = new UnitPoint(7, 20)
            };
            int enumerations = 0;

            bool actual = useManualDirection
                ? LeadValidationHelper.CheckLeadPointCamShapeIntersectionV2(lead, NestedParts())
                : LeadValidationHelper.CheckLeadPointCamShapeIntersection(lead, NestedParts());

            Assert.Equal(intersects, actual);
            Assert.Equal(1, enumerations);

            IEnumerable<CAMShapeTool> NestedParts()
            {
                enumerations++;
                yield return nestedPart;
            }

            static CAMShapeTool Rectangle(double x, double y, double width, double height)
            {
                UnitPoint lowerLeft = new(x, y);
                UnitPoint lowerRight = new(x + width, y);
                UnitPoint upperRight = new(x + width, y + height);
                UnitPoint upperLeft = new(x, y + height);
                CAMShapeTool? shape = CAMShapeTool.CreateCAMShape([
                    LineTool.GetLine(new LineParameter(lowerLeft, lowerRight)),
                    LineTool.GetLine(new LineParameter(lowerRight, upperRight)),
                    LineTool.GetLine(new LineParameter(upperRight, upperLeft)),
                    LineTool.GetLine(new LineParameter(upperLeft, lowerLeft))]);
                Assert.NotNull(shape);
                return shape;
            }
        }

        /// <summary>Checks that the readout matches the geometry and uses the numeric culture.</summary>
        [Fact]
        public void LineMeasurementsUseTheSameLengthAndAngleSource()
        {
            LineTool line = LineTool.GetLine(new LineParameter(new UnitPoint(341, 655), new UnitPoint(1416, 710)));

            Assert.Equal(1076.406, line.LineParam.Length, 3);
            Assert.Equal(2.929, line.LineParam.Angle, 3);
            CultureInfo original = CultureInfo.CurrentCulture;
            CultureInfo originalUi = CultureInfo.CurrentUICulture;
            try
            {
                CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("de-DE");
                CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("en-US");
                string info = line.GetInfoAsString();
                Assert.Contains("1076,406", info, StringComparison.Ordinal);
                Assert.Contains("2,929", info, StringComparison.Ordinal);
            }
            finally
            {
                CultureInfo.CurrentCulture = original;
                CultureInfo.CurrentUICulture = originalUi;
            }
        }

        /// <summary>Error tool geometry queries return safe values.</summary>
        [Fact]
        public void ErrorToolGeometryQueriesReturnSafeValues()
        {
            LineTool line = LineTool.GetLine(new LineParameter(new UnitPoint(0, 0), new UnitPoint(20, 10)));
            ErrorTool error = new(new ErrorParameter([line], [line]), ErrorToolType.Intersection);

            Assert.Equal(0, error.MaxDrawingPoints);
            Assert.Empty(error.GetEndPointsInfo());
            Assert.Equal(new UnitPoint(0, 0), error.Minimum());
            Assert.Equal(new UnitPoint(20, 10), error.Maximum());
            Assert.Equal(new UnitPoint(10, 5), error.GetCenterPoint());
            Assert.Equal(new UnitPoint(0, 0), error.GetNearestPointOnShape(new UnitPoint(-1, -1), CommonEnums.ENearestPointType.NearestMidPoint));
            Assert.Equal(string.Empty, error.GetInfoAsString());
        }

        /// <summary>Checks rectangle containment and validation of a missing candidate.</summary>
        [Fact]
        public void RectangleContainmentRequiresACandidate()
        {
            RectangleLight bounds = new(0, 0, 20, 20);
            RectangleLight candidate = new(2, 3, 4, 5);

            Assert.True(bounds.Contains(candidate));
            _ = Assert.Throws<ArgumentNullException>("rectangleLight0", () => bounds.Contains(null!));
        }

        /// <summary>Bezier envelope falls back to its bounding rectangle.</summary>
        [Fact]
        public void BezierEnvelopeFallsBackToItsBoundingRectangle()
        {
            BezierCurve curve = BezierCurve.GetBezierCurve(new BezierCurveParameter(
                new UnitPoint(10, 20),
                new UnitPoint(40, 5),
                new UnitPoint(70, 60),
                new UnitPoint(100, 30)));

            Envelope envelope = curve.GetEnvelope();

            Assert.Equal(10, envelope.X1);
            Assert.Equal(5, envelope.Y1);
            Assert.Equal(100, envelope.X2);
            Assert.Equal(60, envelope.Y2);
        }

        /// <summary>Open or degenerate polyline has a finite center of gravity.</summary>
        [Fact]
        public void OpenOrDegeneratePolylineHasAFiniteCenterOfGravity()
        {
            PolyLineTool polyline = PolyLineTool.GetPolyLine(
            [
                new UnitPoint(10, 20),
                new UnitPoint(40, 20)
            ]);

            UnitPoint center = polyline.CenterOfGravity();

            Assert.Equal(new UnitPoint(25, 20), center);
            Assert.True(double.IsFinite(center.XWhole));
            Assert.True(double.IsFinite(center.YWhole));
        }

        /// <summary>Empty polyline and spline return safe bounds.</summary>
        [Fact]
        public void EmptyPolylineAndSplineReturnSafeBounds()
        {
            PolyLineTool polyline = PolyLineTool.GetPolyLine([]);
            SplineParameter splineParameter = new([], [], 3, 1e-10, 1e-10, []);
            SplineTool spline = SplineTool.GetSpline(splineParameter);

            Assert.Equal(UnitPoint.Empty, polyline.GetCenterPoint());
            Assert.Equal(UnitPoint.Empty, polyline.Minimum());
            Assert.Equal(UnitPoint.Empty, polyline.Maximum());
            Assert.Equal(UnitPoint.Empty, spline.GetCenterPoint());
            Assert.Equal(UnitPoint.Empty, spline.Minimum());
            Assert.Equal(UnitPoint.Empty, spline.Maximum());
            Assert.False(string.IsNullOrWhiteSpace(spline.GetInfoAsString()));
        }

        /// <summary>Spline and extended line expose safe interaction geometry.</summary>
        [Fact]
        public void SplineAndExtendedLineExposeSafeInteractionGeometry()
        {
            SplineTool spline = SplineTool.GetSpline(new SplineParameter([],
                [], 3, 1e-10, 1e-10, []));
            Assert.Equal(UnitPoint.Empty, spline.GetNearestPointOnShape(new UnitPoint(10, 10), CommonEnums.ENearestPointType.NearestMidPoint));

            LineToolExtended line = LineToolExtended.GetLine(new LineExtendedParameter(new UnitPoint(4, 9), new UnitPoint(-2, 3)));
            Assert.Equal(new UnitPoint(-2, 3), line.Minimum());
            Assert.Equal(new UnitPoint(4, 9), line.Maximum());
            _ = Assert.Single(line.GetEndPointsInfo());
        }

        /// <summary>Zero sweep arcs produce finite preview points.</summary>
        [Fact]
        public void ZeroSweepArcsProduceFinitePreviewPoints()
        {
            ArcTool arc = ArcTool.GetArc(new ArcParameter(new UnitPoint(0, 0), 10, 0, 0));
            UnitPoint[] points = arc.GetPolylinePoints(isAllPoints: true);

            Assert.NotEmpty(points);
            Assert.All(points, point =>
            {
                Assert.True(double.IsFinite(point.XWhole));
                Assert.True(double.IsFinite(point.YWhole));
            });
        }

        /// <summary>Bezier curves expose safe sampled geometry for selection and export.</summary>
        [Fact]
        public void BezierCurvesExposeSafeSampledGeometryForSelectionAndExport()
        {
            BezierCurve curve = BezierCurve.GetBezierCurve(new BezierCurveParameter(
                new UnitPoint(0, 0), new UnitPoint(0, 10), new UnitPoint(10, 10), new UnitPoint(10, 0)));

            UnitPoint[] sampled = curve.GetPolylinePoints(isAllPoints: false);
            Assert.Equal(65, sampled.Length);
            Assert.Equal(new UnitPoint(0, 0), sampled[0]);
            Assert.Equal(new UnitPoint(10, 0), sampled[^1]);
            Assert.Equal(new UnitPoint(5, 7.5), curve.GetCenterPoint());
            Assert.Equal(new UnitPoint(0, 0), curve.Minimum());
            Assert.Equal(new UnitPoint(10, 7.5), curve.Maximum());
            _ = Assert.IsType<SplineEntity>(curve.GetNetDXFEntity());
            DXFLibrary.SpLine legacy = Assert.IsType<DXFLibrary.SpLine>(curve.GetDXFEntity());
            Assert.Equal(4, legacy.ControlPoints.Count);
            SplineTool reopened = Assert.IsType<SplineTool>(DXFImportExportExtended.DrawSPLineDXF(legacy));
            Assert.Equal(curve.BezierCurveParam.Points, reopened.SplineParam.ControlPoints.ToArray());
            Assert.Equal(curve.GetInfoAsString(), curve.Clone().GetInfoAsString());
        }

        /// <summary>Empty poly bezier has safe bounds and endpoints.</summary>
        [Fact]
        public void EmptyPolyBezierHasSafeBoundsAndEndpoints()
        {
            PolyBezierCurve curve = PolyBezierCurve.GetPolyBezierCurve([]);

            Assert.Empty(curve.GetEndPointsInfo());
            Assert.Empty(curve.GetPolylinePoints(isAllPoints: false));
            Assert.Equal(UnitPoint.Empty, curve.GetCenterPoint());
            Assert.Equal(UnitPoint.Empty, curve.Minimum());
            Assert.Equal(UnitPoint.Empty, curve.Maximum());
        }

        /// <summary>High degree poly bezier falls back to a valid polyline export.</summary>
        [Fact]
        public void HighDegreePolyBezierFallsBackToAValidPolylineExport()
        {
            UnitPoint[] controls = [.. Enumerable.Range(0, 12).Select(index => new UnitPoint(index, index % 3))];
            PolyBezierCurve curve = PolyBezierCurve.GetPolyBezierCurve(controls);

            _ = Assert.IsType<DXFLibrary.PolyLine>(curve.GetDXFEntity());
            _ = Assert.IsType<netDxf.Entities.Polyline3D>(curve.GetNetDXFEntity());
        }

        /// <summary>Dimension tools have safe completion and clone behavior.</summary>
        [Fact]
        public void DimensionToolsHaveSafeCompletionAndCloneBehavior()
        {
            DimensionTool dimension = new();
            Assert.Equal(3, dimension.MaxDrawingPoints);
            Assert.Equal(CommonEnums.EDrawObjectMouseDown.Done, dimension.GetMouseDownDrawingStatus());

            CompositeDimensionTool composite = new();
            Assert.Equal(1, composite.MaxDrawingPoints);
            Assert.Equal(CommonEnums.EDrawObjectMouseDown.Done, composite.GetMouseDownDrawingStatus());
        }

        /// <summary>Composite shape parameters clone their children without sharing state.</summary>
        [Fact]
        public void CompositeShapeParametersCloneTheirChildrenWithoutSharingState()
        {
            LineTool line = LineTool.GetLine(new LineParameter(new UnitPoint(0, 0), new UnitPoint(10, 0)));
            JointToolParameter joined = new() { DrawingObjects = [line] };
            JointToolParameter joinedClone = Assert.IsType<JointToolParameter>(joined.CloneParameter());
            _ = Assert.Single(joinedClone.DrawingObjects);
            Assert.NotSame(line, joinedClone.DrawingObjects[0]);

            CloseShapeParameter closed = new(line);
            CloseShapeParameter closedClone = Assert.IsType<CloseShapeParameter>(closed.CloneParameter());
            _ = Assert.Single(closedClone.DrawingObjects);
            Assert.NotSame(line, closedClone.DrawingObjects[0]);
        }

        /// <summary>Composite shapes expose child endpoints and nearest point.</summary>
        [Fact]
        public void CompositeShapesExposeChildEndpointsAndNearestPoint()
        {
            LineTool line = LineTool.GetLine(new LineParameter(new UnitPoint(0, 0), new UnitPoint(10, 0)));
            JoinTool joined = JoinTool.GetJoinTool(new JointToolParameter { DrawingObjects = [line] });
            _ = Assert.Single(joined.GetEndPointsInfo());
            Assert.Equal(new UnitPoint(5, 0), joined.GetNearestPointOnShape(new UnitPoint(5, 4), CommonEnums.ENearestPointType.NearestMidPoint));

            CloseShapeTool closed = CloseShapeTool.GetClosedShape(new CloseShapeParameter(line));
            _ = Assert.Single(closed.GetEndPointsInfo());
        }

        /// <summary>Verifies that joining preserves child geometry and returns no shape for empty input.</summary>
        [Fact]
        public void JoinFactoryCopiesShapesAndHandlesEmptyInput()
        {
            UnitPoint start = new(0, 0);
            UnitPoint end = new(10, 0);
            LineTool line = LineTool.GetLine(new LineParameter(start, end));
            IReadOnlyList<IDrawObject> shapes = Array.AsReadOnly<IDrawObject>([line]);

            JoinTool joined = Assert.IsType<JoinTool>(JoinTool.CreateJoinToolFromShapes(shapes));
            LineTool child = Assert.IsType<LineTool>(Assert.Single(joined.JointToolParameter.DrawingObjects));
            Assert.NotSame(line, child);
            Assert.Equal(line.Id, child.Id);
            Assert.Equal(start, child.LineParam.StartPoint);
            Assert.Equal(end, child.LineParam.EndPoint);
            Assert.Null(JoinTool.CreateJoinToolFromShapes([]));
        }

        /// <summary>Guide shapes expose generated geometry safely.</summary>
        [Fact]
        public void GuideShapesExposeGeneratedGeometrySafely()
        {
            LineTool line = LineTool.GetLine(new LineParameter(new UnitPoint(0, 0), new UnitPoint(100, 0)));
            GuideTool guide = GuideTool.GetGuide(new GuideParameter(
                line,
                CommonEnums.GuideType.CommonCutLeadGuide,
                CommonCutLeadGuideArrowDirections.MidPointToEndPoint));

            Assert.Equal(-1, guide.MaxDrawingPoints);
            Assert.Equal(CommonEnums.EDrawObjectMouseDown.Done, guide.GetMouseDownDrawingStatus());
            Assert.NotEmpty(guide.GetPolylinePoints(isAllPoints: false));
            Assert.NotEmpty(guide.GetEndPointsInfo());
            Assert.Equal(guide.GetInfoAsString(), guide.Clone().GetInfoAsString());
            Assert.False(guide.GetNearestPointOnShape(new UnitPoint(50, 5), CommonEnums.ENearestPointType.NearestMidPoint).IsEmpty);
            Assert.NotNull(guide.GetEnvelope());
        }

        /// <summary>Part creation distinguishes nested and separate outlines.</summary>
        [Fact]
        public void PartCreationDistinguishesNestedAndSeparateOutlines()
        {
            UnitPoint center = new(60, 60);
            CloseShapeTool outer = CloseShapeTool.CreateCloseShapeFromDrawObject(
                CircleTool.GetCircle(new CircleParameter(center, 25)));
            CloseShapeTool hole = CloseShapeTool.CreateCloseShapeFromDrawObject(
                CircleTool.GetCircle(new CircleParameter(center, 4)));
            CloseShapeTool separate = CloseShapeTool.CreateCloseShapeFromDrawObject(
                CircleTool.GetCircle(new CircleParameter(new UnitPoint(140, 60), 12)));

            CAMShapeTool? part = CAMShapeTool.CreateCAMShape([outer, hole], null, null);

            Assert.NotNull(part);
            Assert.Equal(outer.Id, part.CAMShapeParam.RequireClosedShapeOuterLayer().Id);
            Assert.Equal(hole.Id, Assert.Single(part.CAMShapeParam.ClosedShapeInnerObjects).Id);
            Assert.Null(CAMShapeTool.CreateCAMShape([], null, null));
            Assert.Null(CAMShapeTool.CreateCAMShape([outer, separate], null, null));
        }

        /// <summary>Part offset keeps the outer contour when the hole is too small.</summary>
        [Fact]
        public void PartOffsetKeepsTheOuterContourWhenTheHoleIsTooSmall()
        {
            UnitPoint center = new(40, 40);
            CloseShapeTool outer = CloseShapeTool.CreateCloseShapeFromDrawObject(
                CircleTool.GetCircle(new CircleParameter(center, 20)));
            CloseShapeTool hole = CloseShapeTool.CreateCloseShapeFromDrawObject(
                CircleTool.GetCircle(new CircleParameter(center, 0.4)));
            CAMShapeTool? part = CAMShapeTool.CreateCAMShape([outer, hole], null, null);
            Assert.NotNull(part);

            CAMShapeTool? offset = part.Offset(1, bool0: false, bool1: true);

            Assert.NotNull(offset);
            Assert.Empty(offset.CAMShapeParam.ClosedShapeInnerObjects);
            CircleTool enlarged = Assert.IsType<CircleTool>(Assert.Single(offset.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects));
            Assert.Equal(21, enlarged.CircleParam.Radius, precision: 7);
            _ = Assert.Single(part.CAMShapeParam.ClosedShapeInnerObjects);
        }

        /// <summary>Connection intersections keep every polyline crossing in edge order.</summary>
        [Fact]
        public void ConnectionIntersectionsKeepEveryPolylineCrossingInEdgeOrder()
        {
            UnitPoint[] vertices = [.. Enumerable.Range(0, 129)
                .Select(index => new UnitPoint(index, index % 2 == 0 ? -2 : 2))];
            PolyLineTool polyline = PolyLineTool.GetPolyLine(new PolyLineParameter(vertices));
            LineParameter crossing = new(new UnitPoint(-1, 0), new UnitPoint(130, 0));
            LineParameter separate = new(new UnitPoint(-1, 5), new UnitPoint(130, 5));
            ConnectionIntersectionProbe probe = new(polyline);

            IReadOnlyList<UnitPoint> intersections = probe.Read(crossing);

            Assert.Equal(Enumerable.Range(0, 128).Select(index => new UnitPoint(index + 0.5, 0)), intersections);
            Assert.Empty(probe.Read(separate));

            UnitPoint nearest = UnitPoint.Empty;
            Assert.True(ConnectPartCommandHelper.GetIntersectingPoint(polyline, crossing, new UnitPoint(83.6, 0), ref nearest));
            Assert.Equal(new UnitPoint(83.5, 0), nearest);
            Assert.False(ConnectPartCommandHelper.GetIntersectingPoint(polyline, separate, new UnitPoint(83.6, 0), ref nearest));
            Assert.Equal(new UnitPoint(83.5, 0), nearest);
        }

        private sealed class ConnectionIntersectionProbe(PolyLineTool polyline) : IConnectionStrategy(new ConnectionStrategyInput())
        {
            internal IReadOnlyList<UnitPoint> Read(LineParameter line)
            {
                return GetIntersectingPoint(polyline, line);
            }

            protected override bool PerfromConnection(out CAMShapeTool? resultCamshape)
            {
                resultCamshape = null;
                return false;
            }
        }

        /// <summary>Missing or unsupported guide geometry cannot be hit.</summary>
        [Fact]
        public void MissingOrUnsupportedGuideGeometryCannotBeHit()
        {
            GuideTool empty = GuideTool.GetGuide(new GuideParameter
            {
                GuideType = CommonEnums.GuideType.CommonCutGuide
            });
            CircleTool unsupported = CircleTool.GetCircle(new CircleParameter(new UnitPoint(10, 10), 5));
            GuideTool unsupportedDirection = GuideTool.GetGuide(new GuideParameter(
                unsupported, CommonEnums.GuideType.CommonCutLeadDirectionGuide,
                CommonCutLeadGuideArrowDirections.MidPointToEndPoint));

            Assert.Empty(empty.GetPolylinePoints(isAllPoints: false));
            Assert.Empty(unsupportedDirection.GetPolylinePoints(isAllPoints: false));
            Assert.False(CommonCutGuideHelper.IsMousePointInArrowRange(empty, new UnitPoint(0, 0)));
            Assert.False(CommonCutGuideHelper.IsMousePointInArrowRange(unsupportedDirection, new UnitPoint(10, 10)));
        }

        /// <summary>Native guide round trip preserves the shape and its selected edge.</summary>
        [Fact]
        public void NativeGuideRoundTripPreservesTheShapeAndItsSelectedEdge()
        {
            ProtoBufInitializer.Init();
            LineTool line = LineTool.GetLine(new LineParameter(new UnitPoint(10, 20), new UnitPoint(110, 20)));
            GuideTool guide = GuideTool.GetGuide(new GuideParameter(
                line, CommonEnums.GuideType.CommonCutLeadGuide, CommonCutLeadGuideArrowDirections.MidPointToStartPoint));
            using MemoryStream stream = new();

            Serializer.Serialize<IDrawObject>(stream, guide);
            stream.Position = 0;
            GuideTool reopened = Assert.IsType<GuideTool>(Serializer.Deserialize<IDrawObject>(stream));

            Assert.Equal(guide.ObjectType, reopened.ObjectType);
            Assert.Equal(guide.GuideParam.ArrowDirection, reopened.GuideParam.ArrowDirection);
            LineTool selected = Assert.IsType<LineTool>(reopened.GuideParam.SelectedObject);
            Assert.Equal(line.LineParam.StartPoint, selected.LineParam.StartPoint);
            Assert.Equal(line.LineParam.EndPoint, selected.LineParam.EndPoint);
            Assert.Equal(guide.GetRectangle(), reopened.GetRectangle());
            Assert.NotEmpty(reopened.GetPolylinePoints(isAllPoints: false));
        }

        /// <summary>Composite parameters can reverse their geometry order.</summary>
        [Fact]
        public void CompositeParametersCanReverseTheirGeometryOrder()
        {
            LineTool first = LineTool.GetLine(new LineParameter(new UnitPoint(0, 0), new UnitPoint(10, 0)));
            LineTool second = LineTool.GetLine(new LineParameter(new UnitPoint(10, 0), new UnitPoint(20, 0)));
            InsertParameter insert = new(0, 0, [first, second], moveObjects: false);
            insert.ChangeParameterOrder();
            Assert.Equal(new UnitPoint(20, 0), insert.InsertObjects[0].ShapeParam.Points[0]);

            DimensionParameter dimension = new()
            {
                DimensionReferencePoint1 = new UnitPoint(0, 0),
                DimensionReferencePoint2 = new UnitPoint(10, 0),
                DimensionObjects = [first]
            };
            dimension.ChangeParameterOrder();
            Assert.Equal(new UnitPoint(10, 0), dimension.DimensionReferencePoint1);
            Assert.Equal(new UnitPoint(0, 0), dimension.DimensionReferencePoint2);
        }

        /// <summary>Text marks expose safe selection geometry and clone input.</summary>
        [Fact]
        public void TextMarksExposeSafeSelectionGeometryAndCloneInput()
        {
            LineTool line = LineTool.GetLine(new LineParameter(new UnitPoint(0, 0), new UnitPoint(10, 0)));
            CloseShapeTool closeShape = CloseShapeTool.GetClosedShape(new CloseShapeParameter(line));
            RemnantTextInputParam input = new() { Text = "MARK", TextWidth = 12.5 };
            TextMarkTool mark = TextMarkTool.GetTextmarkShape(new TextMarkParameters([closeShape], input, new UnitPoint(0, 0)));

            Assert.Equal(CommonEnums.EDrawObjectMouseDown.Done, mark.GetMouseDownDrawingStatus());
            _ = Assert.Single(mark.GetEndPointsInfo());
            Assert.NotEmpty(mark.GetPolylinePoints(isAllPoints: false));
            Assert.Equal("MARK", mark.GetInfoAsString());
            Assert.False(mark.GetNearestPointOnShape(new UnitPoint(5, 2), CommonEnums.ENearestPointType.NearestMidPoint).IsEmpty);
            Assert.NotNull(mark.GetEnvelope());

            TextMarkTool clone = Assert.IsType<TextMarkTool>(mark.Clone());
            Assert.NotSame(mark.TextMarkToolParam.TextInputParameter, clone.TextMarkToolParam.TextInputParameter);
            Assert.Equal(12.5, clone.TextMarkToolParam.TextInputParameter!.TextWidth);
        }

        /// <summary>Cam shape center and image interaction contracts are safe.</summary>
        [Fact]
        public void CamShapeCenterAndImageInteractionContractsAreSafe()
        {
            LineTool line = LineTool.GetLine(new LineParameter(new UnitPoint(0, 0), new UnitPoint(10, 0)));
            CloseShapeTool closeShape = CloseShapeTool.GetClosedShape(new CloseShapeParameter(line));
            CAMShapeTool camShape = CAMShapeTool.CreateDirectCAMShape(closeShape);
            Assert.False(camShape.GetCenterPoint().IsEmpty);
            Assert.Equal(CommonEnums.EDrawObjectMouseDown.Done, camShape.GetMouseDownDrawingStatus());
        }

        /// <summary>Nesting keeps degenerate cam shape when oriented bounds are unavailable.</summary>
        [Fact]
        public void NestingKeepsDegenerateCamShapeWhenOrientedBoundsAreUnavailable()
        {
            PointTool point = PointTool.GetPoint(new PointParameter(new UnitPoint(0, 0)));
            CloseShapeTool closeShape = CloseShapeTool.GetClosedShape(new CloseShapeParameter(point));
            CAMShapeTool camShape = CAMShapeTool.CreateDirectCAMShape(closeShape);

            CAMShapeTool result = NestingHelper.GetBestRotation(camShape);

            Assert.NotNull(result);
            Assert.Equal(camShape.BoundingBox, result.BoundingBox);
        }

        /// <summary>Closed shapes export as closed polylines.</summary>
        [Fact]
        public void ClosedShapesExportAsClosedPolylines()
        {
            RectangleTool rectangle = RectangleTool.GetRectangle(new RectangleParameter(new UnitPoint(0, 0), 40, 20));
            CloseShapeTool closeShape = CloseShapeTool.GetClosedShape(new CloseShapeParameter(rectangle));

            _ = Assert.IsType<DXFLibrary.PolyLine>(closeShape.GetDXFEntity());
            _ = Assert.IsType<netDxf.Entities.Polyline2D>(closeShape.GetNetDXFEntity());
        }

        /// <summary>Closed shapes expose safe endpoint segments.</summary>
        [Fact]
        public void ClosedShapesExposeSafeEndpointSegments()
        {
            RectangleTool rectangle = RectangleTool.GetRectangle(new RectangleParameter(new UnitPoint(0, 0), 40, 20));
            UnitPoint[] polygonPoints =
            [
                new UnitPoint(10, 0),
                new UnitPoint(0, 10),
                new UnitPoint(-10, 0),
                new UnitPoint(0, -10),
                new UnitPoint(0, 0)
            ];
            PolygonTool polygon = PolygonTool.GetPolygon(new PolygonParameter(polygonPoints, new UnitPoint(0, 0), 10, 4, 0));

            Assert.Equal(4, rectangle.GetEndPointsInfo().Count);
            Assert.Equal(4, polygon.GetEndPointsInfo().Count);
            Assert.Empty(CircleTool.GetCircle(new CircleParameter(new UnitPoint(0, 0), 10)).GetEndPointsInfo());
            Assert.Empty(PointTool.GetPoint(new PointParameter(new UnitPoint(0, 0))).GetEndPointsInfo());
        }

        /// <summary>Open ellipse and composite slots expose their endpoints.</summary>
        [Fact]
        public void OpenEllipseAndCompositeSlotsExposeTheirEndpoints()
        {
            EllipseTool ellipse = EllipseTool.GetEllipse(new EllipseParameter(new UnitPoint(0, 0), 20, 10, 0, 0, Math.PI / 2));
            RadiusSlotTool radiusSlot = RadiusSlotTool.GetRadiusSlot(new RadiusSlotParameter(new UnitPoint(0, 0), 20, 10, 0, 90));
            OvalTool oval = OvalTool.GetOval(new OvalParameter(new UnitPoint(0, 0), 40, 10, 0));

            _ = Assert.Single(ellipse.GetEndPointsInfo());
            Assert.Equal(4, radiusSlot.GetEndPointsInfo().Count);
            Assert.Equal(4, oval.GetEndPointsInfo().Count);
            Assert.NotNull(oval.GetNetDXFEntity());
            Assert.NotNull(radiusSlot.GetNetDXFEntity());
        }

        /// <summary>Insert bounds use maximum coordinates and bounding center.</summary>
        [Fact]
        public void InsertBoundsUseMaximumCoordinatesAndBoundingCenter()
        {
            List<IDrawObject> objects =
            [
                LineTool.GetLine(new LineParameter(new UnitPoint(10, 20), new UnitPoint(30, 40))),
                LineTool.GetLine(new LineParameter(new UnitPoint(-5, 15), new UnitPoint(5, 25)))
            ];
            InsertTool insert = InsertTool.GetInsert(new InsertParameter(0, 0, objects, moveObjects: false));

            Assert.Equal(new UnitPoint(-5, 15), insert.Minimum());
            Assert.Equal(new UnitPoint(30, 40), insert.Maximum());
            Assert.Equal(new UnitPoint(12.5, 27.5), insert.GetCenterPoint());
            Assert.Equal(2, insert.GetEndPointsInfo().Count);
            Assert.Equal(new UnitPoint(20, 30), insert.GetNearestPointOnShape(new UnitPoint(29, 41), CommonEnums.ENearestPointType.NearestMidPoint));
            Assert.NotEmpty(insert.GetPolylinePoints(isAllPoints: true));
        }

        /// <summary>Cam report label checks the part and its holes without a canvas.</summary>
        [Fact]
        public void CamReportLabelChecksThePartAndItsHolesWithoutACanvas()
        {
            UnitPoint center = new(0, 0);
            CAMShapeTool part = new()
            {
                ShapeParam = new CAMShapeParameter
                {
                    ClosedShapeOuterLayer = CloseShapeTool.CreateCloseShapeFromDrawObject(CircleTool.GetCircle(new CircleParameter(center, 20))),
                    ClosedShapeInnerObjects = [CloseShapeTool.CreateCloseShapeFromDrawObject(CircleTool.GetCircle(new CircleParameter(center, 5)))]
                }
            };

            Assert.True(part.ContainsMaterialPoint(new UnitPoint(10, 0)));
            Assert.False(part.ContainsMaterialPoint(center));
            Assert.False(part.ContainsMaterialPoint(new UnitPoint(25, 0)));
        }

        /// <summary>Cam transfer checks closure position and operation roles.</summary>
        [Fact]
        public void CamTransferChecksClosurePositionAndOperationRoles()
        {
            static LineTool Line(double x1, double y1, double x2, double y2)
            {
                return LineTool.GetLine(new LineParameter(new UnitPoint(x1, y1), new UnitPoint(x2, y2)));
            }

            LineTool mark = Line(31, 31, 52, 31);
            mark.OperationMode.Mode = CommonEnums.EOperationMode.Marking;
            CircleTool hole = CircleTool.GetCircle(new CircleParameter(new UnitPoint(15, 15), 5));
            List<IDrawObject> source =
            [
                Line(0, 0, 200, 0), Line(200, 0, 200, 100), Line(200, 100, 0, 100), Line(0, 100, 0, 0),
                hole, mark
            ];
            PartTransferGeometry? validated = PartTransferGeometry.Check(source);
            Assert.NotNull(validated);

            CAMShapeTool part = new(source.CloneWithSameId());
            Assert.NotNull(part.CAMShapeParam.RequireClosedShapeOuterLayer());
            _ = Assert.Single(part.CAMShapeParam.ClosedShapeInnerObjects);
            _ = Assert.Single(part.CAMShapeParam.MarkingShapes);
            Assert.True(validated.Matches([part], 0.1));

            IDrawObject markInPart = Assert.Single(Assert.Single(part.CAMShapeParam.MarkingShapes).CloseShapeParam.DrawingObjects);
            part.CAMShapeParam.OpenShapes.Add(Assert.Single(part.CAMShapeParam.MarkingShapes));
            part.CAMShapeParam.MarkingShapes.Clear();
            Assert.False(validated.Matches([part], 0.1));
            part.CAMShapeParam.MarkingShapes.Add(Assert.Single(part.CAMShapeParam.OpenShapes));
            part.CAMShapeParam.OpenShapes.Clear();
            Assert.Same(markInPart, Assert.Single(Assert.Single(part.CAMShapeParam.MarkingShapes).CloseShapeParam.DrawingObjects));
            Assert.True(validated.Matches([part], 0.1));

            IDrawObject holeInPart = Assert.Single(Assert.Single(part.CAMShapeParam.ClosedShapeInnerObjects).CloseShapeParam.DrawingObjects);
            holeInPart.Move(new UnitPoint(3, 0));
            Assert.False(validated.Matches([part], 0.1));
            Assert.Null(PartTransferGeometry.Check([Line(0.09, 0, 200, 0), .. source.Skip(1)]));
            Assert.Null(PartTransferGeometry.Check(
                [Line(0, 0, 200, 100), Line(200, 100, 200, 0), Line(200, 0, 0, 100), Line(0, 100, 0, 0)]));
        }

        /// <summary>Cam transfer retains marking inside nested inserts.</summary>
        [Fact]
        public void CamTransferRetainsMarkingInsideNestedInserts()
        {
            LineTool mark = LineTool.GetLine(new LineParameter(new UnitPoint(10, 10), new UnitPoint(20, 10)));
            mark.OperationMode.Mode = CommonEnums.EOperationMode.Marking;
            InsertTool inner = InsertTool.GetInsert(new InsertParameter(0, 0, [mark], moveObjects: false));
            InsertTool outer = InsertTool.GetInsert(new InsertParameter(0, 0, [inner], moveObjects: false));
            List<IDrawObject> shapes = [outer];

            LineTool expanded = Assert.IsType<LineTool>(Assert.Single(shapes.ExpandInsertsForTransfer()));
            Assert.Equal(CommonEnums.EOperationMode.Marking, expanded.OperationMode.Mode);
            Assert.Equal(mark.LineParam.StartPoint, expanded.LineParam.StartPoint);
            Assert.Equal(mark.LineParam.EndPoint, expanded.LineParam.EndPoint);
        }

        /// <summary>Cam transfer rejects cut contours that touch or cross.</summary>
        [Theory]
        [InlineData(15, true)]
        [InlineData(5, false)]
        [InlineData(3, false)]
        public void CamTransferRejectsCutContoursThatTouchOrCross(double distanceFromEdge, bool expected)
        {
            CircleTool outer = CircleTool.GetCircle(new CircleParameter(new UnitPoint(50, 50), 50));
            CircleTool inner = CircleTool.GetCircle(new CircleParameter(new UnitPoint(distanceFromEdge, 50), 5));
            List<IDrawObject> source = [outer, inner];
            PartTransferGeometry? validated = PartTransferGeometry.Check(source);
            Assert.NotNull(validated);

            CAMShapeTool part = new([outer.Clone()]);
            part.CAMShapeParam.ClosedShapeInnerObjects.Add(new CAMShapeTool([inner.Clone()]).CAMShapeParam.RequireClosedShapeOuterLayer());
            Assert.Equal(expected, validated.Matches([part], 0.1));
        }

        /// <summary>Pre rename binary drawing keeps its dimension geometry.</summary>
        [Fact]
        public void PreRenameBinaryDrawingKeepsItsDimensionGeometry()
        {
            string path = Path.Combine(AppContext.BaseDirectory, "Fixtures", "Cad", "legacy-dimension.bin");
            CompositeDimensionParameter? dimension = SerializationHelper.ProtoDeserialize<CompositeDimensionParameter>(path);

            Assert.NotNull(dimension);
            Assert.Equal("Old drawing measurement", dimension.DimensionText);
            Assert.Equal(23.75, dimension.MousePoint.XWhole);
            Assert.Equal(-2.5, dimension.MousePoint.YWhole);
        }

        /// <summary>Legacy drawing font keeps its name size and style without gdi.</summary>
        [Fact]
        public void LegacyDrawingFontKeepsItsNameSizeAndStyleWithoutGdi()
        {
            // A .NET Framework System.Drawing.Font serialized by the former drawing format.
            byte[] legacy = Convert.FromBase64String(
                "AAEAAAD/////AQAAAAAAAAAMAgAAAFFTeXN0ZW0uRHJhd2luZywgVmVyc2lvbj00LjAuMC4wLCBDdWx0dXJlPW5ldXRyYWwsIFB1YmxpY0tleVRva2VuPWIwM2Y1ZjdmMTFkNTBhM2EFAQAAABNTeXN0ZW0uRHJhd2luZy5Gb250BAAAAAROYW1lBFNpemUFU3R5bGUEVW5pdAEABAQLGFN5c3RlbS5EcmF3aW5nLkZvbnRTdHlsZQIAAAAbU3lzdGVtLkRyYXdpbmcuR3JhcGhpY3NVbml0AgAAAAIAAAAGAwAAAAVBcmlhbAAASEEF/P///xhTeXN0ZW0uRHJhd2luZy5Gb250U3R5bGUBAAAAB3ZhbHVlX18ACAIAAAADAAAABfv///8bU3lzdGVtLkRyYXdpbmcuR3JhcGhpY3NVbml0AQAAAAd2YWx1ZV9fAAgCAAAAAwAAAAs=");

            using MemoryStream stream = new(legacy);
            LegacyDrawingFont imported = Assert.IsType<LegacyDrawingFont>(LegacyDrawingReader.Read(stream));
            Assert.Equal("Arial", imported.Font.FamilyName);
            Assert.Equal(12.5f, imported.Font.Size);
            Assert.Equal(CadFontStyle.Bold | CadFontStyle.Italic, imported.Font.Style);
        }

        /// <summary>Lxd coordinate rotation preserves the arc bulge.</summary>
        [Theory]
        [InlineData(4, 3, -3, 4)]
        [InlineData(0, 0, 0, 0)]
        public void LxdCoordinateRotationPreservesTheArcBulge(double x, double y, double expectedX, double expectedY)
        {
            LXDCordinates coordinate = new(new UnitPoint(x, y), -0.5);
            coordinate.Rotate(Matrix.CreateRotation(Math.PI / 2));

            Assert.Equal(expectedX, coordinate.X, 10);
            Assert.Equal(expectedY, coordinate.Y, 10);
            Assert.Equal(-0.5, coordinate.Bulge);
        }

        /// <summary>Checks common-cut and last-cut flags with read-only contours.</summary>
        [Fact]
        public void CuttingFlagsAreReadFromReadOnlyContours()
        {
            IReadOnlyList<IDrawObject> emptyContour = [];
            Assert.False(CommonCutHelper.HasCommonCut(emptyContour));
            Assert.False(LastCutEdgeHelper.IsLastCutApplied(emptyContour));

            LineTool edge = LineTool.GetLine(new LineParameter(new UnitPoint(0, 0), new UnitPoint(10, 0)));
            IReadOnlyList<IDrawObject> contour = Array.AsReadOnly<IDrawObject>([edge]);
            Assert.False(CommonCutHelper.HasCommonCut(contour));
            Assert.False(LastCutEdgeHelper.IsLastCutApplied(contour));

            edge.OperationMode.Mode = CommonEnums.EOperationMode.CommonCutConsider;
            edge.ShapeParam.IsLastCut = true;
            Assert.True(CommonCutHelper.HasCommonCut(contour));
            Assert.True(LastCutEdgeHelper.IsLastCutApplied(contour));
        }

        /// <summary>Checks that an unregistered common-cut part leaves the toolpath unchanged.</summary>
        [Fact]
        public async Task MissingCommonCutPartKeepsTheExistingToolPath()
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(() =>
            {
                CadCam.CAM.Canvases.CamCanvas canvas = new();
                CAMShapeTool part = new() { Data = "unregistered" };
                CloseShapeTool contour = CollisionRectangle(0, 0, 10, 10);
                ToolPath path = canvas.ToolPath;
                int count = path.Count;

                Assert.Same(path, Class1542.Smethod15(part, canvas, contour, new UnitPoint(1, 0), path));
                Assert.Equal(count, path.Count);
                return true;
            }, CancellationToken.None).ConfigureAwait(true);
        }

        /// <summary>Checks that default text produces no geometry and a glyph produces drawing objects.</summary>
        [Fact]
        public void VectorTextCreatesGeometryOnlyForEnteredText()
        {
            VectorTextParam input = new();
            UnitPoint location = new(0, 0);

            Assert.Empty(VectorTextCommand.GetVectorTextDrawObjs(location, input));

            input.Text = "A";
            Assert.NotEmpty(VectorTextCommand.GetVectorTextDrawObjs(location, input));
        }

        /// <summary>Checks that vector markings share a group and empty inputs are accepted.</summary>
        [Fact]
        public void VectorTextGroupingAcceptsEmptyAndReadOnlyInputs()
        {
            VectorTextCommand.AssignMarkGroupToText(null);
            VectorTextCommand.AssignMarkGroupToText([]);
            IDrawObject first = LineTool.GetLine(new LineParameter(new UnitPoint(1, 1), new UnitPoint(3, 1)));
            IDrawObject second = LineTool.GetLine(new LineParameter(new UnitPoint(3, 1), new UnitPoint(3, 4)));

            VectorTextCommand.AssignMarkGroupToText(Array.AsReadOnly([first, second]));

            Assert.False(string.IsNullOrEmpty(first.MarkingGroupId));
            Assert.Equal(first.MarkingGroupId, second.MarkingGroupId);
        }

        /// <summary>Checks that wrapping an object uses its existing drawing and cutting mode.</summary>
        [Fact]
        public void WrappingASingleDrawingObjectPreservesItsIdentityAndMode()
        {
            IDrawObject edge = LineTool.GetLine(new LineParameter(new UnitPoint(1, 1), new UnitPoint(3, 1)));
            edge.OperationMode.Mode = CommonEnums.EOperationMode.Marking;

            CloseShapeTool contour = CloseShapeTool.CreateCloseShapeFromDrawObject(edge);

            Assert.Same(edge, Assert.Single(contour.CloseShapeParam.DrawingObjects));
            Assert.Equal(CommonEnums.EOperationMode.Marking, contour.OperationMode.Mode);
            _ = Assert.Throws<ArgumentNullException>(() => CloseShapeTool.CreateCloseShapeFromDrawObject(null!));
        }

        /// <summary>Checks that unmapped bevel modes can still be displayed as text.</summary>
        [Fact]
        public void BevelModeConverterHandlesUnnamedValues()
        {
            Class775 converter = new(typeof(BevelMode));
            Assert.Equal("99", converter.ConvertTo(null, CultureInfo.InvariantCulture, (BevelMode)99, typeof(string)));
            Assert.Equal(string.Empty, converter.ConvertTo(null, CultureInfo.InvariantCulture, null, typeof(string)));
        }

        /// <summary>Checks that a loop lookup returns no match for points outside the loop.</summary>
        [Fact]
        public void LoopLookupDistinguishesMatchingAndMissingPoints()
        {
            UnitPoint start = new(0, 0);
            LineTool edge = LineTool.GetLine(new LineParameter(start, new UnitPoint(10, 0)));
            edge.OperationMode.Mode = CommonEnums.EOperationMode.Loop;
            LoopDetails loop = new() { MeetPoint = start, Loop = [edge] };

            Assert.Same(loop, LeadHelper.FindLoopBasedOnLoopObject(edge, [loop]));
            Assert.Same(loop, LeadHelper.FindLoopBasedOnLoopObjectMeetPoint(start, [loop]));
            Assert.Same(loop, LeadHelper.FindLoopBasedOnPoint(new UnitPoint(5, 0), [loop], 0.1));
            Assert.Null(LeadHelper.FindLoopBasedOnPoint(new UnitPoint(5, 20), [loop], 0.1));
            Assert.Null(LeadHelper.FindLoopBasedOnLoopObject(edge, []));
        }

        /// <summary>Bevel surface hole point lies inside a concave contour in either winding.</summary>
        [Fact]
        public void BevelSurfaceHolePointLiesInsideAConcaveContourInEitherWinding()
        {
            List<Point> contour = [ new Point(0, 0), new Point(5, 0), new Point(5, 1),
                new Point(1, 1), new Point(1, 5), new Point(0, 5) ];

            Assert.Equal(new Point(2.5, 0.004), GeometryHelper.GetAnyPointInside(contour));

            contour.Reverse();
            Assert.Equal(new Point(0.5, 4.996), GeometryHelper.GetAnyPointInside(contour));
        }

        /// <summary>Bevel surface hole point requires a contour.</summary>
        [Fact]
        public void BevelSurfaceHolePointRequiresAContour()
        {
            _ = Assert.Throws<ArgumentNullException>(() => GeometryHelper.GetAnyPointInside(null!));
        }

        /// <summary>Unit point retains full precision and protobuf field numbers.</summary>
        [Fact]
        public void UnitPointRetainsFullPrecisionAndProtobufFieldNumbers()
        {
            byte[] legacyPoint = [0x09, 0, 0, 0, 0, 0, 0, 0xF4, 0x3F, 0x11, 0, 0, 0, 0, 0, 0, 0x04, 0xC0];
            using MemoryStream fixture = new(legacyPoint);
            UnitPoint origin = Serializer.Deserialize<UnitPoint>(fixture);
            Assert.Equal(1.25, origin.XWhole);
            Assert.Equal(-2.5, origin.YWhole);
            Assert.True(origin.IsConnected(new UnitPoint(1.2500005, -2.5), .000001));
            Assert.False(origin.IsConnected(new UnitPoint(1.25001, -2.5), .000001));

            using MemoryStream saved = new();
            Serializer.Serialize(saved, origin);
            Assert.Equal(legacyPoint, saved.ToArray());
        }

        /// <summary>Tangent point rejects impossible circle geometry.</summary>
        [Fact]
        public void TangentPointRejectsImpossibleCircleGeometry()
        {
            UnitPoint point = HitUtil.TangentPointOnCircle(new UnitPoint(0, 0), 11, new UnitPoint(10, 0), false);

            Assert.True(point.IsEmpty);
        }

        /// <summary>Degenerate unit point calculations remain finite.</summary>
        [Fact]
        public void DegenerateUnitPointCalculationsRemainFinite()
        {
            UnitPoint zero = new UnitPoint(0, 0).Normalize();
            Assert.Equal(0, zero.XWhole);
            Assert.Equal(0, zero.YWhole);
            Assert.Equal(Math.Sqrt(65), new UnitPoint(3, 4).DistanceToLine(new UnitPoint(10, 0), new UnitPoint(10, 0)));

            UnitPoint nonFinite = new UnitPoint(double.NaN, double.PositiveInfinity).Normalize();
            Assert.Equal(0, nonFinite.XWhole);
            Assert.Equal(0, nonFinite.YWhole);
        }

        /// <summary>Oriented bounds preserve the area of a rotated rectangle.</summary>
        [Fact]
        public void OrientedBoundsPreserveTheAreaOfARotatedRectangle()
        {
            List<UnitPoint> points = [.. new[] { (0, 0), (8, 0), (8, 3), (0, 3), (4, 1) }.Select(point =>
            {
                (int x, int y) = point;
                return new UnitPoint((x - y) / Math.Sqrt(2), (x + y) / Math.Sqrt(2));
            })];
            OBBData? result = CCOMBBGenerator.CreateOrientedBoundingBox(points);
            Assert.NotNull(result);
            Assert.Equal(4, result.OBB.Count);
            double twiceArea = result.OBB.Select((p, i) =>
            {
                UnitPoint next = result.OBB[(i + 1) % result.OBB.Count];
                return (p.XWhole * next.YWhole) - (p.YWhole * next.XWhole);
            }).Sum();
            Assert.Equal(24, Math.Abs(twiceArea) / 2, 7);
        }

        /// <summary>Intersection includes touching edges at legacy precision.</summary>
        [Fact]
        public void IntersectionIncludesTouchingEdgesAtLegacyPrecision()
        {
            RectangleF origin = new(0, 0, 10, 10);
            Assert.True(origin.IntersectsWith(new RectangleF(10, 2, 5, 1)));
            Assert.False(origin.IntersectsWith(new RectangleF(10.001, 2, 5, 1)));
        }

        [Theory]
        [InlineData(0, CollisionStatus.IntersectionStatus.Intersection)]
        [InlineData(6, CollisionStatus.IntersectionStatus.NoIntersection)]
        internal void IntersectionDispatchPreservesLineAndCircleResults(double height, CollisionStatus.IntersectionStatus expected)
        {
            LineTool line = LineTool.GetLine(new LineParameter(new UnitPoint(-10, height), new UnitPoint(10, height)));
            CircleTool circle = CircleTool.GetCircle(new CircleParameter(new UnitPoint(0, 0), 5));

            Assert.Equal(expected, IntersectionHelper.CheckIntersection(line, circle)?.Intersection);
            Assert.Equal(expected, IntersectionHelper.CheckIntersection(circle, line)?.Intersection);
            Assert.Equal(expected, IntersectionHelper.QuickCheckIntersectionOnly(line, circle, 0.01)?.Intersection);
            Assert.Equal(expected, IntersectionHelper.QuickCheckIntersectionOnly(circle, line, 0.01)?.Intersection);
        }

        [Theory]
        [InlineData(6, CommonEnums.EIntersectionResult.IsInSide)]
        [InlineData(28, CommonEnums.EIntersectionResult.IsIntersect)]
        [InlineData(34, CommonEnums.EIntersectionResult.NotIntersect)]
        internal void QuickContourChecksDistinguishContainmentAndCrossing(double x, CommonEnums.EIntersectionResult expected)
        {
            CloseShapeTool fixedContour = CollisionRectangle(0, 0, 30, 20);
            CloseShapeTool movingContour = CollisionRectangle(x, 5, 4, 4);
            ShapeIntersectionResult clearance = ShapeIntersectionRemovalHelper.CheckAndRemoveCollisionQuicklyExtended(fixedContour, movingContour);
            ShapeIntersectionResult hole = ShapeIntersectionRemovalHelper.CheckAndRemoveCollisionInHolesQuicklyExtended(fixedContour, movingContour);

            Assert.Equal(expected, clearance.IntersectionResult);
            Assert.Equal(expected, hole.IntersectionResult);
            Assert.True(double.IsFinite(clearance.VerticalDistance));
        }

        /// <summary>Circle nesting uses the placed center without changing circle geometry.</summary>
        [Fact]
        public void CircleNestingUsesThePlacedCenterWithoutChangingCircleGeometry()
        {
            CloseShapeTool fixedContour = CollisionRectangle(15, -5, 10, 10);
            CloseShapeTool movingContour = CollisionCircle(0, 0, 3);
            movingContour.MoveShape(new UnitPoint(20, 0));
            CircleParameter source = Assert.IsType<CircleParameter>(movingContour.CloseShapeParam.DrawingObjects[0].ShapeParam);

            for (int i = 0; i < 2; i++)
            {
                Assert.Equal(IntersectionDetectionHelper.IntersectionResult.IsInside,
                    ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersectsForCopyAsArray(fixedContour, movingContour).IntersectionResult);
                Assert.Equal(IntersectionDetectionHelper.IntersectionResult.IsInside,
                    ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersects(fixedContour, movingContour).IntersectionResult);
                Assert.Equal(IntersectionDetectionHelper.IntersectionResult.IsInside,
                    ShapeIntersectionRemovalHelper.ManualNestingInsideCloseShapeIntersects(fixedContour, movingContour).IntersectionResult);
                Assert.Equal(IntersectionDetectionHelper.IntersectionResult.IsInside,
                    ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersectsIncludingBevel(fixedContour, movingContour, false, false).IntersectionResult);
            }
            Assert.Equal(new UnitPoint(0, 0), source.CenterPoint);
            Assert.Equal(new UnitPoint(20, 0), movingContour.CenterOfGravityPoint);
        }

        /// <summary>Circle clearance and hole checks use their own offsets.</summary>
        [Fact]
        public void CircleClearanceAndHoleChecksUseTheirOwnOffsets()
        {
            CloseShapeTool fixedContour = CollisionCircle(0, 0, 10);
            CloseShapeTool movingContour = CollisionCircle(20, 0, 2);
            movingContour.MoveShape(new UnitPoint(-16, 0));
            movingContour.DistanceOffset = new UnitPoint(10, 0);

            Assert.Equal(CommonEnums.EIntersectionResult.NotIntersect,
                ShapeIntersectionRemovalHelper.CheckAndRemoveCollisionQuicklyExtended(fixedContour, movingContour).IntersectionResult);
            Assert.Equal(CommonEnums.EIntersectionResult.IsInSide,
                ShapeIntersectionRemovalHelper.CheckAndRemoveCollisionInHolesQuicklyExtended(fixedContour, movingContour).IntersectionResult);
            Assert.Equal(new UnitPoint(20, 0), Assert.IsType<CircleParameter>(movingContour.CloseShapeParam.DrawingObjects[0].ShapeParam).CenterPoint);
        }

        /// <summary>Lead boundary intersection accepts arc parameters.</summary>
        [Theory]
        [InlineData(10, true)]
        [InlineData(15, false)]
        public void LeadBoundaryIntersectionAcceptsArcParameters(double centerX, bool intersects)
        {
            CloseShapeTool contour = CollisionRectangle(0, 0, 10, 10);
            ArcParameter leadArc = new(new UnitPoint(centerX, 4), 3, 180, 360);
            LineParameter outsideLead = new(new UnitPoint(14, 6), new UnitPoint(14, 8));

            Assert.Equal(intersects, ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(contour, leadArc, outsideLead));
            Assert.Equal(intersects, ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(contour, outsideLead, leadArc));
        }

        /// <summary>Boundary clipping skips elements outside its line and curve domain.</summary>
        [Fact]
        public void BoundaryClippingSkipsElementsOutsideItsLineAndCurveDomain()
        {
            RectangleF clip = new(0, 0, 5, 5);
            LightLineParameter crossing = new(-1, 2, 6, 2);
            LightLineParameter outside = new(-1, 8, 6, 8);
            CircleParameter circle = new(new UnitPoint(2, 2), 1);

            IReadOnlyList<IShapeParameter> hits = ShapeIntersectionHelperExtended.RectangleLineCurveIntersectionExtended(ref clip, [crossing, circle, outside]);

            Assert.Same(crossing, Assert.Single(hits));
            Assert.Equal(0, ShapeIntersectionHelperExtended.LineCurveInsideRemovalVerticalDistanceExtended([], circle));
            Assert.Equal(0, ShapeIntersectionHelperExtended.CircleInsideRemovalVerticalDistanceExtended(circle, []));
            Assert.Equal(0, ShapeIntersectionHelperExtended.LineCurveLineCurveInsideRemovalVerticalDistanceExtended([crossing], [], 5, 0.03));
        }

        /// <summary>Copy nesting checks both contours when bevel applies to an edge.</summary>
        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void CopyNestingChecksBothContoursWhenBevelAppliesToAnEdge(bool edgeBevel)
        {
            CloseShapeTool beveled = CollisionRectangle(0, 0, 10, 10);
            if (edgeBevel)
            {
                beveled.CloseShapeParam.DrawingObjects[0].ShapeParam.Bevel = new BevelVGroove { AppliedOn = 0, BottomHeight = 2 };
            }
            beveled.SetBottomBevelCloseShape(CollisionRectangle(30, 0, 10, 10));
            CloseShapeTool moving = CollisionRectangle(7, 2, 6, 3);

            Assert.Equal(edgeBevel, ShapeIntersectionRemovalHelper.IsShapeIntersectionForCopyAsArray([moving], [beveled]));
            Assert.Equal(edgeBevel, ShapeIntersectionRemovalHelper.IsShapeIntersectionForCopyAsArray([beveled], [moving]));
        }

        /// <summary>Bevel contour containment checks the moving contour.</summary>
        [Fact]
        public void BevelContourContainmentChecksTheMovingContour()
        {
            CloseShapeTool outer = CollisionRectangle(0, 0, 10, 10);
            CloseShapeTool inner = CollisionRectangle(4, 4, 2, 2);

            Assert.Equal(IntersectionDetectionHelper.IntersectionResult.IsInside,
                ShapeIntersectionRemovalHelper.CheckBevelContourContainment(outer, inner).IntersectionResult);
            Assert.Equal(IntersectionDetectionHelper.IntersectionResult.NoIntersection,
                ShapeIntersectionRemovalHelper.CheckBevelContourContainment(inner, outer).IntersectionResult);
        }

        /// <summary>Quick contour collision finds line arc crossings in either order.</summary>
        [Fact]
        public void QuickContourCollisionFindsLineArcCrossingsInEitherOrder()
        {
            CloseShapeTool? cap = CloseShapeTool.CreateCloseShapeFromShapes([
                ArcTool.GetArc(new ArcParameter(new UnitPoint(0, 0), 5, 0, 180)),
                LineTool.GetLine(new LineParameter(new UnitPoint(-5, 0), new UnitPoint(5, 0)))]);
            CloseShapeTool rectangle = CollisionRectangle(-1, 4, 2, 3);

            Assert.Equal(CommonEnums.EIntersectionResult.IsIntersect,
                ShapeIntersectionRemovalHelper.CheckAndRemoveCollisionQuicklyExtended(cap!, rectangle).IntersectionResult);
            Assert.Equal(CommonEnums.EIntersectionResult.IsIntersect,
                ShapeIntersectionRemovalHelper.CheckAndRemoveCollisionQuicklyExtended(rectangle, cap!).IntersectionResult);
        }

        /// <summary>Corner validation finds line and curve contacts without moving endpoints.</summary>
        [Fact]
        public void CornerValidationFindsLineAndCurveContactsWithoutMovingEndpoints()
        {
            LineTool first = ConnectionTestLine(-2, 0, 0, 0);
            LineTool second = ConnectionTestLine(0, 0, 0, 3);
            LineTool parallel = ConnectionTestLine(-2, 1, 0, 1);
            CurveTool curve = CurveTool.GetCurve(new CurveParameter(new UnitPoint(0, 0), 5, 0, 90));
            LineTool crossing = ConnectionTestLine(3, 0, 3, 6);
            LineTool separate = ConnectionTestLine(7, 0, 7, 6);
            UnitPoint curveStart = curve.CurveParam.StartPoint;
            UnitPoint curveEnd = curve.CurveParam.EndPoint;

            Assert.True(ConnectPartsManuallyCommand.IsPossibleValidCornerConnectionBetween([first, second]));
            Assert.False(ConnectPartsManuallyCommand.IsPossibleValidCornerConnectionBetween([first, parallel]));
            Assert.True(ConnectPartsManuallyCommand.IsPossibleValidCornerConnectionBetween([curve, crossing]));
            Assert.True(ConnectPartsManuallyCommand.IsPossibleValidCornerConnectionBetween([crossing, curve]));
            Assert.False(ConnectPartsManuallyCommand.IsPossibleValidCornerConnectionBetween([curve, separate]));
            Assert.False(ConnectPartsManuallyCommand.IsPossibleValidCornerConnectionBetween([]));
            Assert.Equal(curveStart, curve.CurveParam.StartPoint);
            Assert.Equal(curveEnd, curve.CurveParam.EndPoint);
            Assert.Equal(new UnitPoint(3, 0), crossing.LineParam.StartPoint);
            Assert.Equal(new UnitPoint(3, 6), crossing.LineParam.EndPoint);
        }

        /// <summary>Manual connection builds the same guides from either edge of a corner.</summary>
        [Theory]
        [InlineData(0)]
        [InlineData(1)]
        public void ManualConnectionBuildsTheSameGuidesFromEitherEdgeOfACorner(int edgeAtCorner)
        {
            UnitPoint from = new(10, 10);
            UnitPoint to = new(30, 10);
            LineTool firstPrevious = ConnectionTestLine(10, 20, 10, 10);
            LineTool firstNext = ConnectionTestLine(10, 10, 0, 10);
            LineTool secondPrevious = ConnectionTestLine(40, 10, 30, 10);
            LineTool secondNext = ConnectionTestLine(30, 10, 30, 20);
            List<IDrawObject> firstCorner = [firstPrevious, firstNext];
            List<IDrawObject> secondCorner = [secondPrevious, secondNext];
            ConnectPartsManuallyCommand command = new();
            command.InitializeProjectionLinesV2(from, 0.1, 2, new ConnectingResult
            {
                ObjectIndex = edgeAtCorner,
                OuterCloseShapeDrawObjects = [firstPrevious, firstNext, ConnectionTestLine(0, 10, 0, 20), ConnectionTestLine(0, 20, 10, 20)]
            });

            IReadOnlyList<LineTool>? noContact = command.GetConnectingLinesFromPointsV3(from, to, 2,
                firstNext.LineParam.StartPoint, firstNext.LineParam.EndPoint, firstPrevious.LineParam.EndPoint, firstPrevious.LineParam.StartPoint,
                firstNext.LineParam.Angle, firstPrevious.LineParam.Angle, firstCorner, secondCorner, [firstPrevious], [], out _);
            Assert.Null(noContact);
            Assert.Same(firstPrevious, firstCorner[0]);
            Assert.Same(secondNext, secondCorner[1]);

            IReadOnlyList<LineTool>? lines = command.GetConnectingLinesFromPointsV3(from, to, 2,
                firstNext.LineParam.StartPoint, firstNext.LineParam.EndPoint, firstPrevious.LineParam.EndPoint, firstPrevious.LineParam.StartPoint,
                firstNext.LineParam.Angle, firstPrevious.LineParam.Angle, firstCorner, secondCorner, [firstPrevious], [secondNext], out bool keepFirstEdge);

            Assert.NotNull(lines);
            Assert.Equal(2, lines.Count);
            Assert.False(keepFirstEdge);
            Assert.Equal(from, lines[0].LineParam.StartPoint);
            Assert.Equal(to, lines[0].LineParam.EndPoint);
            Assert.Equal(new UnitPoint(30, 12), lines[1].LineParam.StartPoint);
            Assert.Equal(new UnitPoint(10, 12), lines[1].LineParam.EndPoint);
        }

        /// <summary>Automatic corner connection updates corners only after finding two distinct guides.</summary>
        [Fact]
        public async Task AutomaticCornerConnectionUpdatesCornersOnlyAfterFindingTwoDistinctGuides()
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(() =>
            {
                UnitPoint from = new(10, 10);
                UnitPoint to = new(30, 10);
                LineTool firstPrevious = ConnectionTestLine(10, 20, 10, 10);
                LineTool firstNext = ConnectionTestLine(10, 10, 0, 10);
                LineTool secondPrevious = ConnectionTestLine(40, 10, 30, 10);
                LineTool secondNext = ConnectionTestLine(30, 10, 30, 20);
                LineTool firstContact = ConnectionTestLine(10, 20, 10, 10);
                LineTool secondContact = ConnectionTestLine(30, 10, 30, 20);
                List<IDrawObject> firstCorner = [firstPrevious, firstNext];
                List<IDrawObject> secondCorner = [secondPrevious, secondNext];
                CornerToCornerConnection strategy = new(new CornerToCornerConnectionStrategyInput
                {
                    CamCanvas = new CadCam.CAM.Canvases.CamCanvas()
                });

                Assert.Null(strategy.GetConnectingLinesFromPointsV3(from, to, 0,
                    firstNext.LineParam.StartPoint, firstNext.LineParam.EndPoint, firstPrevious.LineParam.EndPoint, firstPrevious.LineParam.StartPoint,
                    firstNext.LineParam.Angle, firstPrevious.LineParam.Angle, firstCorner, secondCorner, [firstContact], [secondContact], out _));
                Assert.Same(firstPrevious, firstCorner[0]);
                Assert.Same(secondNext, secondCorner[1]);

                IReadOnlyList<LineTool>? lines = strategy.GetConnectingLinesFromPointsV3(from, to, 2,
                    firstNext.LineParam.StartPoint, firstNext.LineParam.EndPoint, firstPrevious.LineParam.EndPoint, firstPrevious.LineParam.StartPoint,
                    firstNext.LineParam.Angle, firstPrevious.LineParam.Angle, firstCorner, secondCorner, [firstContact], [secondContact], out bool keepFirstEdge);

                Assert.NotNull(lines);
                Assert.Equal(2, lines.Count);
                Assert.False(keepFirstEdge);
                Assert.Same(firstContact, firstCorner[0]);
                Assert.Same(secondContact, secondCorner[1]);
                Assert.Equal(from, lines[0].LineParam.StartPoint);
                Assert.Equal(to, lines[0].LineParam.EndPoint);
                Assert.Equal(new UnitPoint(30, 12), lines[1].LineParam.StartPoint);
                Assert.Equal(new UnitPoint(10, 12), lines[1].LineParam.EndPoint);
                return true;
            }, CancellationToken.None).ConfigureAwait(true);
        }

        /// <summary>Automatic connection uses boundary points for lines and radial edges.</summary>
        [Fact]
        public void AutomaticConnectionUsesBoundaryPointsForLinesAndRadialEdges()
        {
            LineTool first = ConnectionTestLine(0, 0, 0, 10);
            LineTool second = ConnectionTestLine(10, 0, 10, 10);
            CircleTool circle = CircleTool.GetCircle(new CircleParameter(new UnitPoint(20, 0), 4));
            ArcTool arc = ArcTool.GetArc(new ArcParameter(new UnitPoint(0, 0), 5, 0, 90));

            Assert.Equal((new UnitPoint(0, 0), new UnitPoint(10, 0)),
                ConnectPartsAutomaticallyCommand.FindConnectionPoints(first, second, 100));
            Assert.Equal((new UnitPoint(5, 0), new UnitPoint(16, 0)),
                ConnectPartsAutomaticallyCommand.FindConnectionPoints(arc, circle, 100));
            Assert.Equal((new UnitPoint(16, 0), new UnitPoint(5, 0)),
                ConnectPartsAutomaticallyCommand.FindConnectionPoints(circle, arc, 100));
        }

        /// <summary>Automatic connection skips empty and unsupported edges.</summary>
        [Fact]
        public void AutomaticConnectionSkipsEmptyAndUnsupportedEdges()
        {
            LineTool line = ConnectionTestLine(0, 0, 0, 10);
            PolyLineTool empty = PolyLineTool.GetPolyLine([]);
            PolyLineTool polyline = PolyLineTool.GetPolyLine([new UnitPoint(4, 4), new UnitPoint(6, 8)]);
            RectangleTool rectangle = RectangleTool.GetRectangle(new RectangleParameter(new UnitPoint(2, 2), new UnitPoint(6, 6)));

            Assert.Null(ConnectPartsAutomaticallyCommand.FindConnectionPoints(line, empty, 100));
            Assert.Null(ConnectPartsAutomaticallyCommand.FindConnectionPoints(empty, line, 100));
            Assert.Null(ConnectPartsAutomaticallyCommand.FindConnectionPoints(line, rectangle, 100));
            Assert.Equal((new UnitPoint(0, 5), new UnitPoint(4, 4)),
                ConnectPartsAutomaticallyCommand.FindConnectionPoints(line, polyline, 100));
        }

        /// <summary>Sharp bevel lead checks the edges on both sides of the closing seam.</summary>
        [Fact]
        public void SharpBevelLeadChecksTheEdgesOnBothSidesOfTheClosingSeam()
        {
            CurveTool transition = CurveTool.GetCurve(new CurveParameter(new UnitPoint(1, 1), 1, 180, 270)
            {
                IsGenerated = true
            });
            LineTool following = ConnectionTestLine(1, 0, 10, 0);
            LineTool closing = ConnectionTestLine(0, 10, 0, 1);
            CloseShapeTool? contour = CloseShapeTool.CreateCloseShapeFromShapes(
                [transition, following, ConnectionTestLine(10, 0, 0, 10), closing]);

            Assert.True(LeadValidationHelper.IsValidForSharpCornerLeadGeneration(contour!, 0, 4));
            Assert.False(LeadValidationHelper.IsValidForSharpCornerLeadGeneration(contour!, -1, 4));
            Assert.False(LeadValidationHelper.IsValidForSharpCornerLeadGeneration(contour!, 4, 4));
            Assert.False(LeadValidationHelper.IsValidForSharpCornerLeadGeneration(contour!, 0, 0));
            Assert.False(LeadValidationHelper.IsValidForSharpCornerLeadGeneration(contour!, 0, 2));
            Assert.False(LeadValidationHelper.IsValidForSharpCornerLeadGeneration(contour!, 0, 5));
            Assert.Equal(new UnitPoint(1, 0), following.LineParam.StartPoint);
            Assert.Equal(new UnitPoint(0, 1), closing.LineParam.EndPoint);
        }

        /// <summary>Bevel lead formula leaves the contour alone when selection is stale.</summary>
        [Fact]
        public void BevelLeadFormulaLeavesTheContourAloneWhenSelectionIsStale()
        {
            CloseShapeTool original = CollisionRectangle(0, 0, 10, 10);
            CloseShapeTool? working = original.CloneWithSameId();
            Assert.NotNull(working);
            List<IDrawObject> edges = working.CloseShapeParam.DrawingObjects;
            IDrawObject[] originalOrder = [.. edges];
            LeadPoint lead = new OuterCloseShapeLeadPoint { LiloPointOnShape = new UnitPoint(0, 5) };
            bool checkIntersections = true;
            bool failedIntersection = false;

            Assert.False(LeadStrategyHelper.GetBevelInnerCloseShapeLeadPointUsingFormulas(BevelCuttingType.Side,
                edges, edges.Count, original, working, [], Configuration.GetConfiguration(), ref lead,
                ref checkIntersections, ref failedIntersection));

            Assert.Equal<IDrawObject>(originalOrder, edges);
            Assert.Equal(new UnitPoint(0, 5), lead.LiloPointOnShape);
            Assert.True(checkIntersections);
            Assert.False(failedIntersection);
        }

        /// <summary>Bottom bevel lead check requires a separate bottom contour.</summary>
        [Fact]
        public void BottomBevelLeadCheckRequiresASeparateBottomContour()
        {
            CloseShapeTool contour = CollisionRectangle(0, 0, 10, 10);
            LineParameter crossing = new(new UnitPoint(28, 4), new UnitPoint(33, 4));
            LineParameter clear = new(new UnitPoint(25, 7), new UnitPoint(27, 7));
            RectangleF bounds = new(25, 3, 9, 5);

            Assert.False(LeadValidationHelper.IntersectsBottomBevel(contour, bounds, crossing, clear));
            contour.SetBottomBevelCloseShape(CollisionRectangle(30, 0, 10, 10));
            Assert.True(LeadValidationHelper.IntersectsBottomBevel(contour, bounds, crossing, clear));
            Assert.False(LeadValidationHelper.IntersectsBottomBevel(contour, bounds, clear, clear));

            contour.CloseShapeParam.DrawingObjects[0].ShapeParam.Bevel = new BevelVGroove { AppliedOn = 0, BottomHeight = 2 };
            Assert.False(LeadValidationHelper.IntersectsBottomBevel(contour, bounds, crossing, clear));
        }

        private static LineTool ConnectionTestLine(double x1, double y1, double x2, double y2)
        {
            return LineTool.GetLine(new LineParameter(new UnitPoint(x1, y1), new UnitPoint(x2, y2)));
        }

        private static CloseShapeTool CollisionCircle(double x, double y, double radius)
        {
            return CloseShapeTool.CreateCloseShapeFromShapes([CircleTool.GetCircle(new CircleParameter(new UnitPoint(x, y), radius))])!;
        }

        private static CloseShapeTool CollisionRectangle(double x, double y, double width, double height)
        {
            UnitPoint first = new(x, y);
            UnitPoint second = new(x + width, y);
            UnitPoint third = new(x + width, y + height);
            UnitPoint fourth = new(x, y + height);
            return CloseShapeTool.CreateCloseShapeFromShapes([
                LineTool.GetLine(new LineParameter(first, second)),
                LineTool.GetLine(new LineParameter(second, third)),
                LineTool.GetLine(new LineParameter(third, fourth)),
                LineTool.GetLine(new LineParameter(fourth, first))])!;
        }

        /// <summary>Nesting intersection uses only the contours selected by the bevel mode.</summary>
        [Fact]
        public void NestingIntersectionUsesOnlyTheContoursSelectedByTheBevelMode()
        {
            CloseShapeTool first = CollisionRectangle(0, 0, 10, 10);
            CloseShapeTool second = CollisionRectangle(25, 0, 10, 10);

            Assert.Equal(IntersectionDetectionHelper.IntersectionResult.NoIntersection,
                CanvasCommandHelper.CheckIntersection(first, null, second, null, bool1: false, bool2: false, bool3: false, bool4: false));
            _ = Assert.Throws<ArgumentNullException>(() =>
                CanvasCommandHelper.CheckIntersection(first, null, second, null, bool1: false, bool2: true, bool3: false, bool4: false));
        }

        /// <summary>Cam hit test returns no shape without a canvas.</summary>
        [Fact]
        public void CamHitTestReturnsNoShapeWithoutACanvas()
        {
            Assert.Null(ShapeFinder.Smethod_9(null, new UnitPoint(2, 3)));
        }

        /// <summary>Tool path lookup distinguishes an absent contour from an indexed lead.</summary>
        [Fact]
        public void ToolPathLookupDistinguishesAnAbsentContourFromAnIndexedLead()
        {
            ToolPath path = [];
            CloseShapeTool contour = CollisionRectangle(0, 0, 10, 10);
            Assert.Null(path.FindLeadPointByCloseShapeID(contour, BevelCuttingType.Side));
            Assert.Null(path.FindLeadPointByCloseShapeID((CloseShapeTool?)null, BevelCuttingType.Side));

            OuterCloseShapeLeadPoint lead = new() { OriginalDrawObject = contour, Type = BevelCuttingType.Side };
            path.Add(lead);

            Assert.Same(lead, path.FindLeadPointByCloseShapeID(contour, BevelCuttingType.Side));
            Assert.Null(path.FindLeadPointByCloseShapeID(contour, BevelCuttingType.Top));
        }

        /// <summary>Full intersection converts arcs and preserves unsupported pairs.</summary>
        [Fact]
        public void FullIntersectionConvertsArcsAndPreservesUnsupportedPairs()
        {
            ArcTool arc = ArcTool.GetArc(new ArcParameter(new UnitPoint(0, 0), 5, 0, 90));
            LineTool line = LineTool.GetLine(new LineParameter(new UnitPoint(3, -8), new UnitPoint(3, 8)));
            RectangleTool rectangle = RectangleTool.GetRectangle(new RectangleParameter(new UnitPoint(0, 0), new UnitPoint(4, 4)));

            Assert.Equal(CollisionStatus.IntersectionStatus.Intersection, IntersectionHelper.CheckIntersection(arc, line)?.Intersection);
            Assert.Null(IntersectionHelper.QuickCheckIntersectionOnly(arc, line, 0.01));
            Assert.Null(IntersectionHelper.CheckIntersection(rectangle, rectangle));
            Assert.Equal(CollisionStatus.IntersectionStatus.NoIntersection, IntersectionHelper.CheckIntersection([rectangle], [rectangle]).Intersection);
        }

        /// <summary>Circle parameter copy requires a source and preserves its geometry.</summary>
        [Fact]
        public void CircleParameterCopyRequiresASourceAndPreservesItsGeometry()
        {
            CircleParameter source = new(new UnitPoint(5, 7), 3);
            CircleParameter clone = new(source);

            Assert.Equal(source.CenterPoint, clone.CenterPoint);
            Assert.Equal(source.Radius, clone.Radius);
            _ = Assert.Throws<ArgumentNullException>("P", () => new CircleParameter(null!));
        }

        [Theory]
        [InlineData(CommonEnums.ERotationDirection.CW, CommonEnums.ERotationDirection.CW, CommonEnums.EArc3PDirection.kCCW)]
        [InlineData(CommonEnums.ERotationDirection.CW, CommonEnums.ERotationDirection.CCW, CommonEnums.EArc3PDirection.kCW)]
        [InlineData(CommonEnums.ERotationDirection.CCW, CommonEnums.ERotationDirection.CW, CommonEnums.EArc3PDirection.kCW)]
        [InlineData(CommonEnums.ERotationDirection.CCW, CommonEnums.ERotationDirection.CCW, CommonEnums.EArc3PDirection.kCCW)]
        internal void LeadPreviewUsesStoredEndpointsUntilGeometryIsGenerated(CommonEnums.ERotationDirection cutting,
            CommonEnums.ERotationDirection manual, CommonEnums.EArc3PDirection direction)
        {
            OuterCloseShapeLeadPoint lead = new()
            {
                CuttingDirection = cutting,
                IsLiloPointOnShapeDifferent = true,
                LiPointOnShape = new UnitPoint(0, 5),
                LoPointOnShape = new UnitPoint(15, 0),
                LeadInPoint = new UnitPoint(5, 0),
                LeadOutPoint = new UnitPoint(10, 5),
                LeadInArcCenterPoint = new UnitPoint(0, 0),
                LeadOutArcCenterPoint = new UnitPoint(10, 0),
                LeadInLength = 4,
                LeadOutLength = 6,
                LeadInRadius = 2,
                LeadOutRadius = 3,
                IsLeadInAsArcSelected = true,
                IsLeadOutAsArcSelected = true
            };
            lead.LeadCuttingDirection.SetDirection(manual);

            Assert.Equal(4, lead.MeasureLeadLength(leadOut: false));
            Assert.Equal(3, lead.MeasureLeadArcRadius(leadOut: true));
            Tuple<IDrawObject, CommonEnums.EDrawingColorType>[] draft = [.. lead.GetLeadPointIDrawObjs()];
            Assert.Collection(draft,
                edge => Assert.Equal(lead.LiPointOnShape, Assert.IsType<LineTool>(edge.Item1).LineParam.EndPoint),
                edge => Assert.Equal(lead.LoPointOnShape, Assert.IsType<LineTool>(edge.Item1).LineParam.StartPoint));

            lead.SetLeadObject();

            Tuple<IDrawObject, CommonEnums.EDrawingColorType>[] preview = [.. lead.GetBevelLeadPointIDrawObjs()];
            Assert.Collection(preview,
                edge => Assert.Equal(direction, Assert.IsType<ArcTool>(edge.Item1).ArcParam.Direction),
                edge => Assert.Equal(direction, Assert.IsType<ArcTool>(edge.Item1).ArcParam.Direction));
            Assert.Equal(5, lead.MeasureLeadArcRadius(leadOut: true));
            Assert.Equal(Math.PI * 5 * (direction == CommonEnums.EArc3PDirection.kCCW ? 0.5 : 1.5),
                lead.MeasureLeadLength(leadOut: false), precision: 8);
            lead.LeadOutLength = 0;
            _ = Assert.Single(lead.GetLastCutEdgeLeadPointIDrawObjs());
        }

        /// <summary>Checks loop geometry at a valid line corner and rejection of unsupported edges.</summary>
        [Fact]
        public void CornerLoopUsesTheExistingLineJunction()
        {
            UnitPoint junction = new(10, 10);
            LineTool incoming = LineTool.GetLine(new LineParameter(new UnitPoint(1, 10), junction));
            LineTool outgoing = LineTool.GetLine(new LineParameter(junction, new UnitPoint(10, 20)));
            CircleTool unsupported = CircleTool.GetCircle(new CircleParameter(junction, 3));
            LoopSetting settings = new() { Radius = 2 };

            List<IDrawObject>? loop = LoopHelper.CreateCornerLoop(incoming, outgoing, settings);

            Assert.NotNull(loop);
            Assert.Equal(3, loop.Count);
            Assert.All(loop, edge => Assert.Equal(CommonEnums.EOperationMode.Loop, edge.OperationMode.Mode));
            Assert.Equal(junction, ShapeHelper.GetStartPoint(loop[0]));
            Assert.Equal(junction, ShapeHelper.GetEndPoint(loop[^1]));
            Assert.Equal(CommonEnums.EOperationMode.Cutting, incoming.OperationMode.Mode);
            Assert.Null(LoopHelper.CreateCornerLoop(incoming, unsupported, settings));
        }

        /// <summary>Checks that stale edge indices leave the contour unchanged.</summary>
        [Theory]
        [InlineData(-1)]
        [InlineData(3)]
        public void ManualLoopRejectsStaleEdgeIndices(int edgeIndex)
        {
            UnitPoint first = new(5, 5);
            UnitPoint second = new(20, 5);
            UnitPoint third = new(20, 20);
            CloseShapeTool? contour = CloseShapeTool.CreateCloseShapeFromShapes(
            [
                LineTool.GetLine(new LineParameter(first, second)),
                LineTool.GetLine(new LineParameter(second, third)),
                LineTool.GetLine(new LineParameter(third, first))
            ]);
            IDrawObject[] before = [.. contour!.CloseShapeParam.DrawingObjects];

            Assert.False(LoopHelper.CreateLoopsManually(BevelCuttingType.Side, contour, new LoopSetting(), edgeIndex, null));
            Assert.Equal(before, contour.CloseShapeParam.DrawingObjects);
        }

        /// <summary>Checks that an absent bevel reference leaves the current lead drawing intact.</summary>
        [Fact]
        public void LoopUpdateRequiresTheOriginalBevelContour()
        {
            LineTool previous = LineTool.GetLine(new LineParameter(new UnitPoint(5, 5), new UnitPoint(20, 5)));
            LineTool replacement = LineTool.GetLine(new LineParameter(new UnitPoint(10, 10), new UnitPoint(10, 20)));
            CloseShapeTool? contour = CloseShapeTool.CreateCloseShapeFromShapes([replacement]);
            BevelLeadPoint child = new() { Type = BevelCuttingType.Top, DrawObjects = [previous] };
            BevelCloseShapeLeadPoint parent = new();
            parent.BevelLeadPoints.Add(child);
            SelectedLeadPoint selection = new() { OriginalLeadPoint = parent, LeadPoint = parent, ChildLeadPoint = child };

            LoopHelper.Smethod38(selection, contour);
            LoopHelper.Smethod39(child, contour!, BevelCuttingType.Top);

            Assert.Same(previous, Assert.Single(child.DrawObjects));
            Assert.False(LoopHelper.CanModifyLoopsOfLeadPoint(selection));

            child.Type = BevelCuttingType.Side;
            LoopHelper.Smethod38(selection, contour);

            Assert.Same(contour!.CloseShapeParam.DrawingObjects[0], Assert.Single(child.DrawObjects));
        }

        /// <summary>Checks that loop measurement and resizing require the expected neighboring geometry.</summary>
        [Fact]
        public void LoopMeasurementRejectsAnUnexpectedNeighbor()
        {
            UnitPoint origin = new(5, 5);
            UnitPoint firstCorner = new(8, 8);
            UnitPoint secondCorner = new(8, 2);
            LineTool first = LineTool.GetLine(new LineParameter(origin, firstCorner));
            LineTool middle = LineTool.GetLine(new LineParameter(firstCorner, secondCorner));
            LineTool last = LineTool.GetLine(new LineParameter(secondCorner, origin));
            List<IDrawObject> loop = [first, middle, last];

            LoopSetting? settings = LoopHelper.GetLoopSetting(loop);
            Assert.NotNull(settings);
            Assert.False(settings.IsArc);
            Assert.Equal(first.LineParam.Length, settings.Radius);

            loop[0] = CircleTool.GetCircle(new CircleParameter(origin, 2));
            Assert.Null(LoopHelper.GetLoopSetting(loop));
            Assert.False(LoopHelper.ModifyLoopSize(loop, new UnitPoint(10, 5)));
            Assert.Equal(firstCorner, middle.LineParam.StartPoint);
            Assert.Equal(secondCorner, middle.LineParam.EndPoint);
        }

        /// <summary>Checks loop collision for either order of a straight edge and a curved edge.</summary>
        [Theory]
        [InlineData(7, true)]
        [InlineData(11, false)]
        public void LoopCollisionChecksBothLineAndCurveOrders(double height, bool intersects)
        {
            LineTool line = LineTool.GetLine(new LineParameter(new UnitPoint(7, height), new UnitPoint(11, height)));
            ArcTool arc = ArcTool.GetArc(new ArcParameter(new UnitPoint(5, 5), 4, 0, 90));
            CurveTool curve = ArcHelper.ConvertArcToCurve(arc);
            CloseShapeTool? straight = CloseShapeTool.CreateCloseShapeFromShapes([line]);
            CloseShapeTool? curved = CloseShapeTool.CreateCloseShapeFromShapes([curve]);

            Assert.Equal(intersects, LoopHelper.Smethod22([straight!], curved!));
            Assert.Equal(intersects, LoopHelper.Smethod22([curved!], straight!));
        }

        /// <summary>Checks that removing a bottom bevel loop requires its corresponding side contour.</summary>
        [Fact]
        public void MissingBevelReferenceLeavesLoopGeometryInPlace()
        {
            UnitPoint first = new(5, 5);
            UnitPoint second = new(20, 5);
            UnitPoint third = new(20, 20);
            LineTool segment = LineTool.GetLine(new LineParameter(first, second));
            CloseShapeTool? contour = CloseShapeTool.CreateCloseShapeFromShapes(
            [
                segment,
                LineTool.GetLine(new LineParameter(second, third)),
                LineTool.GetLine(new LineParameter(third, first))
            ]);
            IDrawObject[] before = [.. contour!.CloseShapeParam.DrawingObjects];

            Assert.False(LoopHelper.DeleteLoopsManually(BevelCuttingType.Bottom, contour, [segment]));
            Assert.False(LoopHelper.DeleteLoopsManually(BevelCuttingType.Side, contour, []));
            Assert.Equal(before, contour.CloseShapeParam.DrawingObjects);
        }

        /// <summary>Checks that modified lead dimensions use the first matching contour edge and the arc length.</summary>
        [Fact]
        public void CopyingLeadDimensionsKeepsTheContourTangentAtASharedEndpoint()
        {
            UnitPoint attachment = new(10, 10);
            LineTool first = LineTool.GetLine(new LineParameter(new UnitPoint(1, 10), attachment));
            LineTool second = LineTool.GetLine(new LineParameter(attachment, new UnitPoint(10, 20)));
            LineTool leadIn = LineTool.GetLine(new LineParameter(new UnitPoint(10, 4), attachment));
            ArcTool leadOut = ArcTool.GetArc(new ArcParameter(new UnitPoint(5, 10), 5, 0, 90));
            LeadPoint source = new OuterCloseShapeLeadPoint
            {
                IsModified = true,
                IsLeadOutAsArcSelected = true,
                LeadInObject = leadIn,
                LeadOutObject = leadOut
            };
            LeadPoint target = new OuterCloseShapeLeadPoint();

            LeadHelper.CopyModifiedLeadDimensions(target, source, [first, second], 0.01);

            Assert.Equal(6, target.LeadInLength);
            Assert.Equal(first.LineParam.Angle - leadIn.LineParam.Angle, target.LeadInAngle, precision: 8);
            Assert.True(target.IsLeadOutAsArcSelected);
            Assert.Equal(5, target.LeadOutRadius);
            Assert.Equal(ArcHelper.GetArcLenght(leadOut.ArcParam), target.LeadOutLength, precision: 8);
        }

        /// <summary>Checks that arc conversion measures the endpoint chord and accepts absent geometry.</summary>
        [Fact]
        public void LeadConversionMeasuresTheChordOfAnArc()
        {
            ArcTool arc = ArcTool.GetArc(new ArcParameter(new UnitPoint(0, 0), 5, 0, 90));

            Assert.Equal(Math.Sqrt(50), LeadConvertionHelper.MeasureLeadChord(arc), precision: 4);
            Assert.Equal(0, LeadConvertionHelper.MeasureLeadChord(null));
        }

        /// <summary>Checks the fixed endpoint and edited length of a copied lead on a different contour.</summary>
        [Theory]
        [InlineData(true, CommonEnums.EShape.Line)]
        [InlineData(false, CommonEnums.EShape.Line)]
        [InlineData(true, CommonEnums.EShape.Arc)]
        [InlineData(false, CommonEnums.EShape.Arc)]
        internal async Task CopyingALeadPreservesTheTargetConnectionAndShapeId(bool leadIn, CommonEnums.EShape shape)
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(() =>
            {
                UnitPoint originalLocation = new(3, 4);
                UnitPoint targetLocation = new(20, 10);
                IDrawObject originalGeometry;
                IDrawObject editedGeometry;
                IDrawObject targetGeometry;
                if (shape == CommonEnums.EShape.Line)
                {
                    originalGeometry = LineTool.GetLine(new LineParameter(new UnitPoint(0, 4), originalLocation));
                    editedGeometry = LineTool.GetLine(new LineParameter(new UnitPoint(3, 0), originalLocation));
                    targetGeometry = LineTool.GetLine(new LineParameter(targetLocation, new UnitPoint(25, 10)));
                }
                else
                {
                    originalGeometry = ArcTool.GetArc(new ArcParameter(originalLocation, 2, 0, 90));
                    editedGeometry = ArcTool.GetArc(new ArcParameter(originalLocation, 4, 0, 60));
                    targetGeometry = ArcTool.GetArc(new ArcParameter(targetLocation, 5, 90, 180));
                }

                LeadPoint original = new OuterCloseShapeLeadPoint { LeadInObject = originalGeometry, LeadOutObject = originalGeometry };
                LeadPoint edited = new OuterCloseShapeLeadPoint { LeadInObject = editedGeometry, LeadOutObject = editedGeometry };
                LeadPoint target = new OuterCloseShapeLeadPoint { LeadInObject = targetGeometry, LeadOutObject = targetGeometry };
                ModifyLeadOnCanvasCommand command = new() { CurrentCanvas = new CadCam.CAM.Canvases.CamCanvas() };
                bool modified = command.TransferLeadGeometry(leadIn, original, edited, target);

                Assert.True(modified);
                Assert.True(target.IsModified);
                IDrawObject result = leadIn ? target.LeadInObject : target.LeadOutObject;
                Assert.NotSame(targetGeometry, result);
                Assert.Same(targetGeometry, leadIn ? target.LeadOutObject : target.LeadInObject);
                Assert.Equal(targetGeometry.Id, result.Id);
                Assert.Equal(ShapeHelper.Smethod86(editedGeometry), ShapeHelper.Smethod86(result), precision: 6);
                Assert.Equal(leadIn ? ShapeHelper.GetEndPoint(targetGeometry) : ShapeHelper.GetStartPoint(targetGeometry),
                    leadIn ? ShapeHelper.GetEndPoint(result) : ShapeHelper.GetStartPoint(result));
                return true;
            }, CancellationToken.None).ConfigureAwait(true);
        }

        /// <summary>Checks that mismatched lead shapes leave existing geometry untouched.</summary>
        [Fact]
        public void CopyingALeadRejectsDifferentSourceAndTargetShapes()
        {
            LineTool line = LineTool.GetLine(new LineParameter(new UnitPoint(0, 0), new UnitPoint(5, 0)));
            ArcTool arc = ArcTool.GetArc(new ArcParameter(new UnitPoint(0, 0), 4, 0, 90));
            LeadPoint edited = new OuterCloseShapeLeadPoint { LeadOutObject = line };
            LeadPoint target = new OuterCloseShapeLeadPoint { LeadOutObject = arc };
            ModifyLeadOnCanvasCommand command = new();
            bool modified = command.TransferLeadGeometry(leadIn: false, edited, edited, target);

            Assert.False(modified);
            Assert.False(target.IsModified);
            Assert.Same(arc, target.LeadOutObject);
        }

        /// <summary>Lead neighbour search handles ordinary and empty contours.</summary>
        [Fact]
        public void LeadNeighbourSearchHandlesOrdinaryAndEmptyContours()
        {
            LineTool first = LineTool.GetLine(new LineParameter(new UnitPoint(0, 0), new UnitPoint(5, 0)));
            LineTool second = LineTool.GetLine(new LineParameter(new UnitPoint(5, 0), new UnitPoint(5, 5)));

            LeadPoint.GetValidPrevAndNextObjectsIndex([first, second], 0, false, out int previous, out int next,
                out IDrawObject? previousEdge, out IDrawObject? nextEdge);
            Assert.Equal(-1, previous);
            Assert.Null(previousEdge);
            Assert.Equal(1, next);
            Assert.Same(second, nextEdge);

            LeadPoint.GetValidPrevAndNextObjectsIndex([], 0, true, out previous, out next, out previousEdge, out nextEdge);
            Assert.Equal(-1, previous);
            Assert.Equal(-1, next);
            Assert.Null(previousEdge);
            Assert.Null(nextEdge);

            first.ShapeParam.IsGenerated = true;
            second.ShapeParam.IsGenerated = true;
            LeadPoint.GetValidPrevAndNextObjectsIndex([first, second], 0, true, out previous, out next, out previousEdge, out nextEdge);
            Assert.Equal(-1, previous);
            Assert.Equal(-1, next);
            Assert.Null(previousEdge);
            Assert.Null(nextEdge);
        }

        [Theory]
        [InlineData(0, 2, 0, BevelCuttingType.Top)]
        [InlineData(0, 0, 2, BevelCuttingType.Bottom)]
        [InlineData(1, 2, 0, BevelCuttingType.Side)]
        [InlineData(0, 2, 2, BevelCuttingType.Side)]
        internal void BevelTransitClassificationUsesTheActualEdgeHeights(double side, double top, double bottom, BevelCuttingType expected)
        {
            IBevel bevel = new BevelVGroove { SideHeight = side, TopHeight = top, BottomHeight = bottom };

            Assert.Equal(expected, LeadPoint.GetTransitType(bevel));
            Assert.Equal(BevelCuttingType.Side, LeadPoint.GetTransitType((IBevel?)null));
        }

        /// <summary>Bevel lead filtering removes only the matching family.</summary>
        [Fact]
        public void BevelLeadFilteringRemovesOnlyTheMatchingFamily()
        {
            LineTool edge = LineTool.GetLine(new LineParameter(new UnitPoint(0, 0), new UnitPoint(5, 0)));
            LineTool bevelEdge = (LineTool)edge.Clone();
            bevelEdge.FamilyId = "bevel";
            LineTool other = (LineTool)edge.Clone();
            other.FamilyId = "other";
            edge.ShapeParam.Bevel = new BevelVGroove { TopHeight = 2 };
            edge.BevelObjects.TopBevelObject = bevelEdge;
            List<IDrawObject> candidates = [other, bevelEdge];

            LeadPoint.FilterBevelEdgesForLeadGeneration([edge], candidates);

            Assert.Same(other, Assert.Single(candidates));
        }

        /// <summary>Stock contour union keeps each closed region.</summary>
        [Theory]
        [InlineData(0, 5, 1, 150)]
        [InlineData(0, 15, 2, 200)]
        [InlineData(100_000_000, 5, 1, 150)]
        public void StockContourUnionKeepsEachClosedRegion(int originX, int secondX, int regionCount, double expectedArea)
        {
            List<List<UnitPoint>> contours = ShapeClippingHelper.Union(Rectangle(originX), Rectangle(originX + secondX));

            Assert.Equal(regionCount, contours.Count);
            Assert.All(contours, contour => Assert.Equal(contour[0], contour[^1]));
            Assert.Equal(expectedArea, contours.Sum(contour => Math.Abs(contour.Zip(contour.Skip(1),
                (start, end) => ((start.XWhole - originX) * end.YWhole) - ((end.XWhole - originX) * start.YWhole)).Sum()) / 2));
            Assert.All(contours.SelectMany(contour => contour), point => Assert.InRange(point.YWhole, -20, -10));

            static UnitPoint[] Rectangle(double x)
            {
                return [new(x, -20), new(x + 10, -20), new(x + 10, -10), new(x, -10), new(x, -20)];
            }
        }

        /// <summary>Stock sheet clipping keeps a circular opening and uses cad coordinates for labels.</summary>
        [Fact]
        public void StockSheetClippingKeepsACircularOpeningAndUsesCadCoordinatesForLabels()
        {
            using SKPath sheet = ShapeClippingHelper.Rectangle(new Rect(0, -50, 100, 50));
            CanvasContour opening = new(new Point(50, -25), [], new Size(10, 8));
            using SKPath cut = ShapeClippingHelper.CreatePath([opening]);
            Assert.True(ShapeClippingHelper.IsInside(cut, sheet));
            Assert.False(ShapeClippingHelper.IsInside(sheet, sheet));
            ShapeClippingHelper.Exclude(sheet, cut);

            Assert.True(sheet.Contains(2, -2));
            Assert.False(sheet.Contains(50, -25));
            Assert.False(ShapeClippingHelper.IsInside(cut, sheet));
            List<List<UnitPoint>> contours = ShapeClippingHelper.GetStockContours(sheet, scale: 2);
            Assert.Equal(2, contours.Count);
            Assert.All(contours, contour => Assert.Equal(contour[0], contour[^1]));
            Assert.Equal(100, contours.SelectMany(contour => contour).Max(point => point.YWhole));
        }

        /// <summary>Stock sheet clipping can remove the entire sheet.</summary>
        [Fact]
        public void StockSheetClippingCanRemoveTheEntireSheet()
        {
            using SKPath sheet = ShapeClippingHelper.Rectangle(new Rect(0, -30, 90, 30));
            using SKPath cut = ShapeClippingHelper.Rectangle(new Rect(-10, -40, 110, 50));
            ShapeClippingHelper.Exclude(sheet, cut);

            Assert.True(sheet.IsEmpty);
            Assert.Empty(ShapeClippingHelper.GetStockContours(sheet));
        }

        /// <summary>Widened remnant cut splits the sheet at the specified width.</summary>
        [Fact]
        public void WidenedRemnantCutSplitsTheSheetAtTheSpecifiedWidth()
        {
            using SKPath sheet = ShapeClippingHelper.Rectangle(new Rect(0, -10, 10, 10));
            using SKPath centerLine = new();
            centerLine.MoveTo(4, -11);
            centerLine.LineTo(4, 1);

            using SKPath kerf = ShapeClippingHelper.Widen(centerLine, width: 0.5);
            Assert.Equal(new SKRect(3.75f, -11, 4.25f, 1), kerf.TightBounds);
            ShapeClippingHelper.Exclude(sheet, kerf);

            List<UnitPoint>[] pieces = [.. ShapeClippingHelper.GetStockContours(sheet).OrderBy(contour => contour.Min(point => point.XWhole))];
            Assert.Equal(2, pieces.Length);
            Assert.Equal(3.75, pieces[0].Max(point => point.XWhole));
            Assert.Equal(4.25, pieces[1].Min(point => point.XWhole));
            Assert.Equal(95, ShapeClippingHelper.GetArea(sheet));
        }

        /// <summary>Lead validation rejects the sheet edge and previously cut material.</summary>
        [Fact]
        public void LeadValidationRejectsTheSheetEdgeAndPreviouslyCutMaterial()
        {
            using SKPath sheet = ShapeClippingHelper.Rectangle(new Rect(0, 0, 100, 100));
            using SKPath hole = ShapeClippingHelper.Rectangle(new Rect(40, 40, 20, 20));
            ShapeClippingHelper.Exclude(sheet, hole);
            IPreparedGeometry stock = ShapeClippingHelper.PrepareRegion(sheet);

            Assert.True(ShapeClippingHelper.ContainsLead(stock, Line(0, 20, 100, 20)));
            Assert.False(ShapeClippingHelper.ContainsLead(stock, Line(0, 0, 100, 0)));
            Assert.False(ShapeClippingHelper.ContainsLead(stock, Line(-5, 20, 20, 20)));
            Assert.False(ShapeClippingHelper.ContainsLead(stock, Line(30, 50, 70, 50)));
            Assert.False(ShapeClippingHelper.ContainsLead(stock, Line(42, 50, 58, 50)));

            static CanvasContour Line(double x1, double y1, double x2, double y2)
            {
                return new(new Point(x1, y1), [new(new Point(x2, y2))]);
            }
        }

        /// <summary>Arc lead validation uses the whole arc.</summary>
        [Fact]
        public void ArcLeadValidationUsesTheWholeArc()
        {
            using SKPath sheet = ShapeClippingHelper.Rectangle(new Rect(0, 0, 100, 100));
            IPreparedGeometry stock = ShapeClippingHelper.PrepareRegion(sheet);

            CanvasContour inside = new(new Point(20, 30), [new(new Point(60, 30), 20, Clockwise: true)]);
            CanvasContour crossing = new(new Point(20, 5), [new(new Point(60, 5), 20, Clockwise: true)]);

            Assert.True(ShapeClippingHelper.ContainsLead(stock, inside));
            Assert.False(ShapeClippingHelper.ContainsLead(stock, crossing));
        }

        /// <summary>Stock area subtracts a hole with the same direction as the outer contour.</summary>
        [Fact]
        public void StockAreaSubtractsAHoleWithTheSameDirectionAsTheOuterContour()
        {
            using SKPath sheet = new() { FillType = SKPathFillType.EvenOdd };
            sheet.AddRect(new SKRect(0, 0, 100, 50));
            sheet.AddRect(new SKRect(30, 10, 40, 20));

            Assert.Equal(4900, ShapeClippingHelper.GetArea(sheet));
        }
    }
}
