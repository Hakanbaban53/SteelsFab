using SteelsCAM.CadCam.CAM.Bevel;
using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.Shared.Core;
using SteelsCAM.CadCam.Shared.Graphics.Geometry;
using SteelsCAM.CadCam.Shared.ShapeHelpers;
using System;
using System.Collections.Generic;
using Xunit;

namespace SteelsCAM.Tests
{
    /// <summary>Validates arguments for geometry helper methods.</summary>
    public sealed class GeometryHelperArgumentValidationTests
    {
        /// <summary>Rejects a missing collection before selecting bevel objects.</summary>
        [Fact]
        public void GetDistinctBevelDrawingObjectsRejectsNullList()
        {
            _ = Assert.Throws<ArgumentNullException>(() =>
                BevelShapeHelper.GetDistinctBevelDrawingObjects(null!, BevelCuttingType.Top));
        }

        /// <summary>Validates nonzero offsets while preserving the zero-offset identity operation.</summary>
        [Fact]
        public void OffsetCamShapeRejectsNullOnlyWhenAnOffsetIsRequested()
        {
            Assert.Null(ShapeHelperExtended.OffsetCamShape(0, null!));
            _ = Assert.Throws<ArgumentNullException>(() => ShapeHelperExtended.OffsetCamShape(1, null!));
        }

        /// <summary>Rejects a missing close shape before evaluating its offset.</summary>
        [Fact]
        public void CloseShapeOffsetTestRejectsNullCloseShape()
        {
            _ = Assert.Throws<ArgumentNullException>(() =>
                ShapeHelperExtended.CloseShapeOffsetTestAlgo(1, false, null!, false));
        }

        /// <summary>Rejects missing configuration before calculating a V-groove kerf.</summary>
        [Fact]
        public void VGrooveKerfRejectsNullConfiguration()
        {
            BevelVGroove bevel = new();

            _ = Assert.Throws<ArgumentNullException>(() =>
                bevel.GetKerf(BevelCuttingType.Top, 0, 0, 0, null!, out _, out _));
        }

        /// <summary>Rejects null rectangles in reference-based containment checks.</summary>
        [Fact]
        public void RectangleContainmentMethodsRejectNullReferences()
        {
            RectangleLight bounds = RectangleLight.FromLTRB(0, 0, 10, 10);
            RectangleLight rectangle = null!;

            _ = Assert.Throws<ArgumentNullException>(() => bounds.Contains(ref rectangle));
            _ = Assert.Throws<ArgumentNullException>(() => bounds.ContainsIn4Precision(ref rectangle));
        }

        /// <summary>Rejects missing input shapes before computing ellipse intersections.</summary>
        [Fact]
        public void EllipseIntersectionRejectsNullShapes()
        {
            EllipseTool ellipse = EllipseTool.GetEllipse(new EllipseParameter(new UnitPoint(0, 0)));
            LineTool line = LineTool.GetLine(new LineParameter(new UnitPoint(0, 0), new UnitPoint(1, 0)));

            _ = Assert.Throws<ArgumentNullException>(() => EllipseHelper.GetIntersectionPoint(null!, line, false, false));
            _ = Assert.Throws<ArgumentNullException>(() => EllipseHelper.GetIntersectionPoint(ellipse, null!, false, false));
        }

        /// <summary>Rejects a missing shape list before rearranging its members.</summary>
        [Fact]
        public void ArrangeShapesInStartEndFormatRejectsNullList()
        {
            List<IDrawObject> shapes = null!;
            List<IDrawObject> coreShapes = null!;

            _ = Assert.Throws<ArgumentNullException>(() => ShapeHelperExtended.ArrangeShapesInStartEndFormat(ref shapes));
            _ = Assert.Throws<ArgumentNullException>(() => ShapeHelper.ArrangeShapesInStartEndFormat(ref coreShapes));
        }

        /// <summary>Rejects missing lead-point data before reading its endpoints.</summary>
        [Fact]
        public void LeadPointHelpersRejectNullLeadPoint()
        {
            _ = Assert.Throws<ArgumentNullException>(() => ShapeHelper.GetLeadOutPoint(null!));
            _ = Assert.Throws<ArgumentNullException>(() =>
                ShapeHelper.GetLeadInOutPointPair(null!, out _, out _));
        }

        /// <summary>Preserves circle short-circuiting while validating other connection points.</summary>
        [Fact]
        public void GetConnectionPointPreservesCircleNoOpAndRejectsMissingOtherShape()
        {
            CircleTool circle = CircleTool.GetCircle(new CircleParameter(new UnitPoint(0, 0), 1));
            LineTool line = LineTool.GetLine(new LineParameter(new UnitPoint(0, 0), new UnitPoint(1, 0)));

            Assert.Equal(UnitPoint.Empty, ShapeHelper.GetConnectionPoint(circle, null!));
            _ = Assert.Throws<ArgumentNullException>(() => ShapeHelper.GetConnectionPoint(line, null!));
        }

        /// <summary>Preserves missing-object no-op behavior and validates active dimension generation.</summary>
        [Fact]
        public void AngularDimensionHelperValidatesDimensionParameterOnlyWhenNeeded()
        {
            Assert.Empty(AngularDimensionHelper.GetDimensionObjects(null!, null!, default, null!));

            LineTool line = LineTool.GetLine(new LineParameter(new UnitPoint(0, 0), new UnitPoint(1, 0)));
            _ = Assert.Throws<ArgumentNullException>(() =>
                AngularDimensionHelper.GetDimensionObjects(line, line, default, null!));
        }

        /// <summary>Rejects missing close shapes in arc and curve offset calculations.</summary>
        [Fact]
        public void OffsetArcAndCurveRejectNullCloseShape()
        {
            ArcParameter arc = new(new UnitPoint(0, 0), 1, 0, 90);
            CurveParameter curve = new(new UnitPoint(0, 0), 1);

            _ = Assert.Throws<ArgumentNullException>(() => OffsetHelper.OffsetArc(arc, 1, false, null!));
            _ = Assert.Throws<ArgumentNullException>(() => OffsetHelper.OffsetCurve(curve, 1, false, null!));
        }

        /// <summary>Preserves the empty-quadrant no-op while validating lookup state when needed.</summary>
        [Fact]
        public void SharedQuadrantObjectsValidatesLookupDictionaryAfterEmptyCheck()
        {
            QuadrantDrawingObject drawingObject = new()
            {
                Id = "shape",
                DrawingObject = LineTool.GetLine(new LineParameter(new UnitPoint(0, 0), new UnitPoint(1, 0)))
            };
            drawingObject.Quadrants.Add(new Quadrant(default, default));
            drawingObject.Quadrants.Add(new Quadrant(default, default));

            _ = Assert.Throws<ArgumentNullException>(() =>
                QuadrantMatrixHelper.GetSharedQuadrantDrawingObjects(drawingObject.Quadrants[0], drawingObject, null!));
        }

        /// <summary>Rejects missing result collections before checking intersection results.</summary>
        [Fact]
        public void SelfIntersectionHelpersRejectNullResultLists()
        {
            List<IDrawObject> drawingObjects = [];
            List<IDrawObject> intersections = null!;
            List<IShapeParameter> shapeParameters = [];
            List<IShapeParameter> extendedIntersections = null!;

            _ = Assert.Throws<ArgumentNullException>(() =>
                HitUtil.IsShapeSelfIntersectsForAll(drawingObjects, 0, ref intersections));
            _ = Assert.Throws<ArgumentNullException>(() =>
                HitUtil.IsShapeSelfIntersectsForAllExtended(shapeParameters, ref extendedIntersections, 0));
        }

        /// <summary>Validates selection results only when a shape actually intersects the selection.</summary>
        [Fact]
        public void RectangleSelectionValidatesResultListForIntersectingObjects()
        {
            List<IDrawObject> drawingObjects =
            [
                LineTool.GetLine(new LineParameter(new UnitPoint(0, 0), new UnitPoint(10, 0)))
            ];
            List<IDrawObject> selected = null!;

            _ = Assert.Throws<ArgumentNullException>(() =>
                PartSelectionHelper.HandleRectangleSelectionWithEdges(
                    drawingObjects,
                    new RectangleF(4, -1, 2, 2),
                    ref selected));
        }

        /// <summary>Rejects missing close shapes or offset settings before offset calculations.</summary>
        [Fact]
        public void CloseShapeOffsetHelpersRejectNullInputs()
        {
            CloseShapeTool closeShape = null!;
            OffsetShape offsetShape = new();
            CloseShapeTool validCloseShape = CloseShapeTool.GetClosedShape(new CloseShapeParameter());

            _ = Assert.Throws<ArgumentNullException>(() => ShapeHelper.OffsetCloseShapeQuick(null!, offsetShape));
            _ = Assert.Throws<ArgumentNullException>(() => ShapeHelper.OffsetCloseShapeQuick(validCloseShape, null!));
            _ = Assert.Throws<ArgumentNullException>(() => ShapeHelper.OffsetCloseShape(ref closeShape!, offsetShape));
            _ = Assert.Throws<ArgumentNullException>(() => ShapeHelper.ReverseOffsetCloseShape(ref closeShape!, offsetShape));
        }
    }
}
