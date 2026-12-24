using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.Shared.Core;
using SteelsCAM.CadCam.Shared.ShapeHelpers;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using SteelsCAM.CadCam.CAM.Bevel;
using Xunit;
using SteelsCAM.CadCam.Shared.Commands;

namespace SteelsCAM.Tests
{
    /// <summary>Bevel offset limit tests.</summary>
    [Collection(nameof(DialogInteractionTests))]
    public sealed class BevelOffsetLimitTests
    {
        /// <summary>Verifies comparison of absent faces and corresponding faces on different bevels.</summary>
        [Fact]
        public void BevelComparisonHandlesMissingAndMatchingFaces()
        {
            BevelVGroove inactive = new();
            BevelVGroove top = new() { TopAngle = 35, TopHeight = 4, SideHeight = 2 };
            BevelVGroove topAndBottom = new() { TopAngle = 35, TopHeight = 4, BottomAngle = 45, BottomHeight = 3, SideHeight = 2 };

            Assert.True(BevelShapeHelper.IsSameBevelData(null, inactive));
            Assert.False(BevelShapeHelper.IsSameBevelData(top, null));
            Assert.True(BevelShapeHelper.IsSameBevelData(top, topAndBottom));

            topAndBottom.SideHeight = 3;
            Assert.False(BevelShapeHelper.IsSameBevelData(top, topAndBottom));
        }

        /// <summary>Bevel faces sample a circular contour and reject generated only contours.</summary>
        [Fact]
        public void BevelFacesSampleACircularContourAndRejectGeneratedOnlyContours()
        {
            CircleParameter parameter = new(new UnitPoint(10, 10), 8);
            CloseShapeTool? contour = CloseShapeTool.CreateCloseShapeFromShapes([CircleTool.GetCircle(parameter)]);
            CAMShapeTool part = new([contour!], null, null);

            try
            {
                Preview3DBevelHelper.BevelFaces? result = Preview3DBevelHelper.GetBevelFaces(part);
                Assert.NotNull(result);
                Assert.Empty(result.Inner);
                Preview3DBevelHelper.PointsData side = Assert.Single(result.Outer.Side);
                Preview3DBevelHelper.PointsData top = Assert.Single(result.Outer.Top);
                Assert.Equal(CommonEnums.EShape.Circle, side.ObjectType);
                Assert.Equal(side.Points, top.Points);

                part.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects =
                [
                    LineTool.GetLine(new LineParameter(new UnitPoint(2, 2), new UnitPoint(8, 2), isGenerated: true))
                ];
                Assert.Null(Preview3DBevelHelper.GetBevelFaces(part));
            }
            finally
            {
                Preview3DBevelHelper.Dispose();
            }
        }

        /// <summary>Bevel faces use line endpoints and keep the hole separate.</summary>
        [Fact]
        public void BevelFacesUseLineEndpointsAndKeepTheHoleSeparate()
        {
            UnitPoint start = new(0, 0);
            UnitPoint right = new(18, 0);
            UnitPoint upperRight = new(18, 14);
            UnitPoint upperLeft = new(0, 14);
            CloseShapeTool? outer = CloseShapeTool.CreateCloseShapeFromShapes([
                LineTool.GetLine(new LineParameter(start, right)),
                LineTool.GetLine(new LineParameter(right, upperRight)),
                LineTool.GetLine(new LineParameter(upperRight, upperLeft)),
                LineTool.GetLine(new LineParameter(upperLeft, start))
            ]);
            CloseShapeTool? hole = CloseShapeTool.CreateCloseShapeFromShapes([
                CircleTool.GetCircle(new CircleParameter(new UnitPoint(8, 6), 2))
            ]);
            CAMShapeTool part = new([outer!, hole!], null, null);

            try
            {
                Preview3DBevelHelper.BevelFaces? result = Preview3DBevelHelper.GetBevelFaces(part);
                Assert.NotNull(result);
                Assert.Equal(4, result.Outer.Side.Count);
                Assert.Equal(4, result.Outer.Top.Count);
                Assert.All(result.Outer.Side, edge =>
                {
                    Assert.Equal(CommonEnums.EShape.Line, edge.ObjectType);
                    Assert.Equal(2, edge.Points.Count);
                });
                Preview3DBevelHelper.BevelFaceContours inner = Assert.Single(result.Inner);
                Assert.Equal(CommonEnums.EShape.Circle, Assert.Single(inner.Side).ObjectType);
            }
            finally
            {
                Preview3DBevelHelper.Dispose();
            }
        }

        /// <summary>Bevel preview joins line and curve edges without changing the source.</summary>
        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void BevelPreviewJoinsLineAndCurveEdgesWithoutChangingTheSource(bool useInternalJoin)
        {
            UnitPoint start = new(0, 0);
            UnitPoint curveStart = new(8, 0);
            UnitPoint curveEnd = new(10, 2);
            UnitPoint upperRight = new(10, 10);
            UnitPoint upperLeft = new(0, 10);
            IDrawObject[] edges =
            [
                LineTool.GetLine(new LineParameter(start, curveStart)),
                CurveTool.GetCurve(new CurveParameter(new UnitPoint(8, 2), 2, curveStart, curveEnd, CommonEnums.EArc3PDirection.kCCW)),
                LineTool.GetLine(new LineParameter(curveEnd, upperRight)),
                LineTool.GetLine(new LineParameter(upperRight, upperLeft)),
                LineTool.GetLine(new LineParameter(upperLeft, start))
            ];
            UnitPoint[] expectedStarts = [start, curveStart, curveEnd, upperRight, upperLeft];

            List<IDrawObject>? joined = Preview3DBevelHelper.JoinOffsetEdges(edges, edges,
                useInternalJoin, CommonEnums.EArc3PDirection.kCCW);

            Assert.NotNull(joined);
            Assert.Equal(edges.Length, joined.Count);
            for (int index = 0; index < edges.Length; index++)
            {
                int next = (index + 1) % edges.Length;
                Assert.Equal(expectedStarts[index], ShapeHelper.GetStartPoint(joined[index]));
                Assert.Equal(expectedStarts[next], ShapeHelper.GetEndPoint(joined[index]));
                Assert.Equal(expectedStarts[index], ShapeHelper.GetStartPoint(edges[index]));
                Assert.Equal(expectedStarts[next], ShapeHelper.GetEndPoint(edges[index]));
                Assert.Equal(edges[index].Id, joined[index].Id);
                Assert.NotSame(edges[index], joined[index]);
            }
        }

        /// <summary>Bevel preview rejects an incomplete or unsupported offset contour.</summary>
        [Fact]
        public void BevelPreviewRejectsAnIncompleteOrUnsupportedOffsetContour()
        {
            UnitPoint start = new(0, 0);
            UnitPoint joint = new(10, 0);
            LineTool first = LineTool.GetLine(new LineParameter(start, joint));
            LineTool second = LineTool.GetLine(new LineParameter(joint, start));
            GuideTool guide = GuideTool.GetGuide(new GuideParameter());

            Assert.Null(Preview3DBevelHelper.JoinOffsetEdges([first, second], [first],
                useInternalJoin: false, CommonEnums.EArc3PDirection.kCCW));
            Assert.Null(Preview3DBevelHelper.JoinOffsetEdges([first, second, guide], [first, second, guide],
                useInternalJoin: false, CommonEnums.EArc3PDirection.kCCW));
            Assert.Equal(joint, first.LineParam.EndPoint);
            Assert.Equal(joint, second.LineParam.StartPoint);
        }

        /// <summary>Bevel preview trims crossing edges without editing the guide.</summary>
        [Fact]
        public void BevelPreviewTrimsCrossingEdgesWithoutEditingTheGuide()
        {
            GuideTool guide = GuideTool.GetGuide(new GuideParameter());
            LineTool first = LineTool.GetLine(new LineParameter(new UnitPoint(-5, 0), new UnitPoint(5, 0)));
            LineTool second = LineTool.GetLine(new LineParameter(new UnitPoint(0, -5), new UnitPoint(0, 5)));
            List<IDrawObject> edges = [guide, first, second];

            Preview3DBevelHelper.TrimOffsetIntersections(edges);

            Assert.Collection(edges, edge => Assert.Same(guide, edge), edge => Assert.Same(first, edge), edge => Assert.Same(second, edge));
            Assert.Equal(new UnitPoint(0, 0), first.LineParam.EndPoint);
            Assert.Equal(new UnitPoint(0, 0), second.LineParam.StartPoint);
        }

        /// <summary>Clearing bevel returns the edge to an unbeveled state.</summary>
        [Fact]
        public void ClearingBevelReturnsTheEdgeToAnUnbeveledState()
        {
            LineParameter edge = new(new UnitPoint(0, 0), new UnitPoint(50, 0));
            Assert.False(edge.HasBevel());
            Assert.Null(BevelShapeHelper.CloneBevelParameters(edge.Bevel));

            edge.Bevel = new BevelVGroove { TopAngle = 30, TopHeight = 2, TopOffsetValue = 1.5 };
            Assert.True(edge.HasBevel(BevelCuttingType.Top));
            Assert.False(edge.HasBevel(BevelCuttingType.Bottom));
            IBevel copy = Assert.IsType<BevelVGroove>(BevelShapeHelper.CloneBevelParameters(edge.Bevel));
            Assert.NotSame(edge.Bevel, copy);
            Assert.Equal(1.5, copy.TopOffsetValue);

            edge.Bevel = null;
            Assert.False(edge.HasBevel(BevelCuttingType.Top));
            Assert.Null(edge.Bevel);
        }

        [Theory]
        [InlineData(BevelCuttingType.Top)]
        [InlineData(BevelCuttingType.Bottom)]
        internal void UniformBevelRequiresMatchingParametersOnEveryOriginalEdge(BevelCuttingType type)
        {
            UnitPoint start = new(0, 0);
            UnitPoint corner = new(50, 0);
            UnitPoint end = new(50, 50);
            CloseShapeTool? contour = CloseShapeTool.CreateCloseShapeFromShapes([
                LineTool.GetLine(new LineParameter(start, corner)),
                LineTool.GetLine(new LineParameter(corner, end)),
                LineTool.GetLine(new LineParameter(end, start))
            ]);
            foreach (IDrawObject edge in contour!.CloseShapeParam.DrawingObjects)
            {
                edge.ShapeParam.Bevel = new BevelVGroove
                {
                    TopAngle = 30,
                    TopHeight = 2,
                    BottomAngle = 30,
                    BottomHeight = 2
                };
            }

            Assert.True(BevelOffset.HasUniformBevelParameters(type, contour));
            Assert.False(BevelOffset.HasUniformBevelParameters(BevelCuttingType.Side, contour));

            IShapeParameter first = contour.CloseShapeParam.DrawingObjects[0].ShapeParam;
            first.Bevel = new BevelVGroove
            {
                TopAngle = 40,
                TopHeight = 2,
                BottomAngle = 40,
                BottomHeight = 2
            };
            Assert.False(BevelOffset.HasUniformBevelParameters(type, contour));

            first.Bevel = null;
            Assert.False(BevelOffset.HasUniformBevelParameters(type, contour));
        }

        /// <summary>Offsets below the intersection tolerance are explained.</summary>
        [Theory]
        [InlineData(30, 0.1)]
        [InlineData(10, 0.5)]
        [InlineData(45, 0.099)]
        public void OffsetsBelowTheIntersectionToleranceAreExplained(double angle, double height)
        {
            string? top = BevelOffsetLimit.GetTooSmallOffsetMessage(BevelCuttingType.Top, height, angle);
            string? bottom = BevelOffsetLimit.GetTooSmallOffsetMessage(BevelCuttingType.Bottom, height, angle);

            Assert.NotNull(top);
            Assert.NotNull(bottom);
            Assert.NotEqual(top, bottom);
            Assert.Contains(CommonConstants.LineIntersectionTestTolerance.ToString("0.######", CultureInfo.CurrentCulture), top, StringComparison.Ordinal);
            Assert.DoesNotContain("{0}", top, StringComparison.Ordinal);
        }

        /// <summary>Offsets at or above the tolerance or without bevel are not reported.</summary>
        [Theory]
        [InlineData(20, 0.4)]
        [InlineData(45, 0.4)]
        [InlineData(45, 0.11)]
        [InlineData(30, 10)]
        [InlineData(0, 5)]
        [InlineData(30, 0)]
        public void OffsetsAtOrAboveTheToleranceOrWithoutBevelAreNotReported(double angle, double height)
        {
            Assert.Null(BevelOffsetLimit.GetTooSmallOffsetMessage(BevelCuttingType.Top, height, angle));
            Assert.Null(BevelOffsetLimit.GetTooSmallOffsetMessage(BevelCuttingType.Bottom, height, angle));
        }

        /// <summary>Too small offset messages exist in every language with the minimum placeholder.</summary>
        [Theory]
        [InlineData("en-US")]
        [InlineData("tr-TR")]
        [InlineData("de-DE")]
        [InlineData("es-ES")]
        [InlineData("hu-HU")]
        [InlineData("pl-PL")]
        [InlineData("pt-PT")]
        [InlineData("ru-RU")]
        [InlineData("ar-AE")]
        public void TooSmallOffsetMessagesExistInEveryLanguageWithTheMinimumPlaceholder(string culture)
        {
            CultureInfo previous = Thread.CurrentThread.CurrentUICulture;
            try
            {
                Thread.CurrentThread.CurrentUICulture = new CultureInfo(culture);
                foreach (string key in new[] { "TOP_BEVEL_OFFSET_TOO_SMALL", "BOTTOM_BEVEL_OFFSET_TOO_SMALL" })
                {
                    string text = CommonFunction.GetUIMessage(key);
                    Assert.False(string.IsNullOrWhiteSpace(text), $"{key} missing for {culture}");
                    Assert.Contains("{0}", text, StringComparison.Ordinal);
                }
            }
            finally
            {
                Thread.CurrentThread.CurrentUICulture = previous;
            }
        }
    }
}
