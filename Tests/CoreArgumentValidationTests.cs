using SteelsCAM.CadCam.CAM.Bevel;
using SteelsCAM.CadCam.CAM.Canvases;
using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.CAM.Remnants;
using SteelsCAM.CadCam.CAM.Toolpaths;
using SteelsCAM.CadCam.Shared.Converters;
using SteelsCAM.CadCam.Shared.Core;
using System;
using System.Globalization;
using SteelsCAM.CadCam.CAM.Commands;
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.CAM.Nesting;
using SteelsCAM.CadCam.CAM.Sheets;
using SteelsCAM.CadCam.CAD.Commands;
using Xunit;

namespace SteelsCAM.Tests
{
    /// <summary>Validates arguments for core application helpers.</summary>
    public sealed class CoreArgumentValidationTests
    {
        /// <summary>Rejects missing input when logging an error.</summary>
        [Fact]
        public void LogErrorRejectsNullException()
        {
            _ = Assert.Throws<ArgumentNullException>(() => ExceptionHelper.LogError(null!));
        }

        /// <summary>Preserves unsupported-extension behavior and validates supported exports.</summary>
        [Fact]
        public void FileNameSuggestionValidatesConfigurationOnlyForSupportedExtensions()
        {
            Assert.Equal(string.Empty, FileManager.GetFileNameSuggestion(null!, CommonEnums.FileExtension.CCA));
            _ = Assert.Throws<ArgumentNullException>(() =>
                FileManager.GetFileNameSuggestion(null!, CommonEnums.FileExtension.PDF));
        }

        /// <summary>Rejects a missing dimension parameter in the drawing-object factory.</summary>
        [Fact]
        public void GetDimensionRejectsNullParameter()
        {
            _ = Assert.Throws<ArgumentNullException>(() => DimensionTool.GetDimesion(null!));
        }

        /// <summary>Rejects missing canvas and render arguments in drawing-object entry points.</summary>
        [Fact]
        public void DrawObjectRenderAndMouseHandlersRejectNullArguments()
        {
            IDrawObject drawingObject = ArcTool.GetArc(new ArcParameter(default, 1, 0, 90));

            _ = Assert.Throws<ArgumentNullException>(() => drawingObject.DrawDx(null!, null!));
            _ = Assert.Throws<ArgumentNullException>(() => drawingObject.OnMouseMove(null!, default));
            _ = Assert.Throws<ArgumentNullException>(() => drawingObject.OnMouseDown(null!, default));
        }

        /// <summary>Preserves the no-op behavior of tracking arcs without a CAD canvas.</summary>
        [Fact]
        public void TrackArcDrawDxIgnoresMissingCanvas()
        {
            TrackArcTool drawingObject = TrackArcTool.GetExtensionTrackArc(new ArcParameter(default, 1, 0, 90));

            drawingObject.DrawDx(null!, null!);
        }

        /// <summary>Preserves the empty-input result when creating a close shape.</summary>
        [Fact]
        public void CreateCloseShapeFromEmptyShapesReturnsNull()
        {
            Assert.Null(CloseShapeTool.CreateCloseShapeFromShapes([]));
            Assert.Null(CloseShapeTool.CreateCloseShapeFromShapes(false, []));
            Assert.Null(CloseShapeTool.CreateCloseShapeFromShapes([], true));
        }

        /// <summary>Rejects a missing predicate before removing toolpath points.</summary>
        [Fact]
        public void ToolPathRemoveAllRejectsNullPredicate()
        {
            ToolPath toolPath = new();

            _ = Assert.Throws<ArgumentNullException>(() => toolPath.RemoveAll(null!));
        }

        /// <summary>Rejects a missing lead point before performing dictionary lookup.</summary>
        [Fact]
        public void GetLeadPointFromDictionaryRejectsNullPoint()
        {
            ToolPath toolPath = new();

            _ = Assert.Throws<ArgumentNullException>(() => toolPath.GetleadPointFromDictionary(null!));
        }

        /// <summary>Rejects a missing shape before calculating its best rotation.</summary>
        [Fact]
        public void GetBestRotationRejectsNullShape()
        {
            _ = Assert.Throws<ArgumentNullException>(() => NestingHelper.GetBestRotation(null!));
        }

        /// <summary>Rejects a missing drawing-object collection before microjoint removal.</summary>
        [Fact]
        public void DeleteMicroJointsRejectsNullList()
        {
            _ = Assert.Throws<ArgumentNullException>(() => MicroJointHelper.DeleteMicroJoints(null!, false));
        }

        /// <summary>Rejects a missing shape collection before processing common-cut lead lengths.</summary>
        [Fact]
        public void ProcessCommoncutLinesByLengthForMoveLeadRejectsNullList()
        {
            _ = Assert.Throws<ArgumentNullException>(() =>
                CommonCutBySelectionCommand.ProcessCommoncutLinesByLengthForMoveLead(null!));
        }

        /// <summary>Rejects a missing lead input before constructing a marking lead point.</summary>
        [Fact]
        public void MarkingShapeLeadPointRejectsNullLeadInput()
        {
            _ = Assert.Throws<ArgumentNullException>(() => new MarkingShapeLeadPoint((LeadPointInput)null!));
        }

        /// <summary>Copies the required original-side shape when duplicating a bevel lead point.</summary>
        [Fact]
        public void BevelLeadPointCopiesOriginalSideCloseShape()
        {
            CloseShapeTool originalSideShape = CloseShapeTool.GetClosedShape(new CloseShapeParameter());
            BevelLeadPoint source = new() { OriginalSideCloseShape = originalSideShape };

            Assert.Same(originalSideShape, new BevelLeadPoint(source).OriginalSideCloseShape);
            Assert.Same(originalSideShape, new BevelLeadPoint(source, bool0: true).OriginalSideCloseShape);
        }

        /// <summary>Rejects missing drawing objects when checking for microjoints.</summary>
        [Fact]
        public void HasMicroJointRejectsNullInputs()
        {
            _ = Assert.Throws<ArgumentNullException>(() => LeadHelper.HasMicroJoint(null!));
            _ = Assert.Throws<ArgumentNullException>(() => LeadHelper.HasMicroJoint((IDrawObject)null!));
        }

        /// <summary>Rejects a missing shape collection before applying CAM contour correction.</summary>
        [Fact]
        public void CorrectShapesForCamRejectsNullCollection()
        {
            _ = Assert.Throws<ArgumentNullException>(() => CorrectContourCommand.CorrectShapesForCam(null!));
        }

        /// <summary>Rejects a missing canvas before modifying the parts collection.</summary>
        [Fact]
        public void MergePartsCollectionRejectsNullCanvas()
        {
            _ = Assert.Throws<ArgumentNullException>(() => PartPanelHelper.MergePartsCollection([], null!, 0));
        }

        /// <summary>Requires both the source object and target shape before manual lead placement.</summary>
        [Fact]
        public void SetLeadPointManuallyAsPerSequenceRejectsNullShapeInputs()
        {
            IDrawObject drawingObject = ArcTool.GetArc(new ArcParameter(default, 1, 0, 90));

            _ = Assert.Throws<ArgumentNullException>(() =>
                LeadHelper.SetLeadPointManuallyAsPerSequence(null!, null!, default, null!, false));
            _ = Assert.Throws<ArgumentNullException>(() =>
                LeadHelper.SetLeadPointManuallyAsPerSequence(drawingObject, null!, default, null!, false));
        }

        /// <summary>Rejects missing lead inputs before manual movement or mirroring starts.</summary>
        [Fact]
        public void MoveAndMirrorLeadPointRejectNullShapeInputs()
        {
            bool allowValidation = false;

            _ = Assert.Throws<ArgumentNullException>(() =>
                LeadHelper.MoveLeadPointManually(null!, null!, default, null!, false, ref allowValidation));
            _ = Assert.Throws<ArgumentNullException>(() =>
                LeadHelper.MirrorLeadPoint(null!, null!, default, null!, false, ref allowValidation));
        }

        /// <summary>Rejects a missing move-shape collection before accessing canvas state.</summary>
        [Fact]
        public void HandleMouseDownForMoveCAMShapesExtendedRejectsNullList()
        {
            CanvasCommandHelper helper = new(null!);
            UnitPoint point = default;

            _ = Assert.Throws<ArgumentNullException>(() =>
                helper.HandleMouseDownForMoveCAMShapesExtended(null!, ref point, CommonEnums.eCommandType.Move));
        }

        /// <summary>Rejects missing configuration before preparing an inner lead.</summary>
        [Fact]
        public void GetInnerCloseShapeLeadPointRejectsNullConfiguration()
        {
            LeadPoint leadPoint = new MarkingShapeLeadPoint();

            _ = Assert.Throws<ArgumentNullException>(() =>
                LeadStrategyHelper.GetInnerCloseShapeLeadPoint(
                    BevelCuttingType.Top, leadPoint, Array.Empty<CAMShapeTool>(), null!, null!, false, false));
        }

        /// <summary>Rejects missing input geometry before bevel lead processing starts.</summary>
        [Fact]
        public void GetBevelOuterCloseShapeLeadPointRejectsNullGeometry()
        {
            LeadPoint leadPoint = new MarkingShapeLeadPoint();
            bool firstFlag = false;
            bool secondFlag = false;

            _ = Assert.Throws<ArgumentNullException>(() =>
                LeadStrategyHelper.GetBevelOuterCloseShapeLeadPoint(
                    BevelCuttingType.Top, null!, 0, null!, null!, null!,
                    ref leadPoint, ref firstFlag, ref secondFlag, false, false));
        }

        /// <summary>Rejects missing lead state before accessing the selected geometry.</summary>
        [Fact]
        public void GetManualOuterCloseShapeLeadPointRejectsNullLeadPoint()
        {
            LeadPoint leadPoint = null!;
            bool firstFlag = false;
            bool secondFlag = false;

            ArgumentNullException error = Assert.Throws<ArgumentNullException>(() =>
                ManualLeadStrategyHelper.GetOuterCloseShapeLeadPoint(
                    null!, 0, null!, null!, null!, ref leadPoint,
                    ref firstFlag, ref secondFlag, default, default));

            Assert.Equal("leadPoint1", error.ParamName);
        }

        /// <summary>Preserves the false result when validating a missing cut-edge lead shape.</summary>
        [Fact]
        public void IsValidCutEdgeLeadPointPreservesNullShapeResult()
        {
            Assert.False(CutEdgeNotCutEdgeCloseShapeLeadPoint.IsValidLeadPoint(null, null!));
        }

        /// <summary>Rejects missing lead state and configuration before microjoint lead processing.</summary>
        [Fact]
        public void GetMicroJointLeadForCutEdgeNotCutEdgeRejectsNullInputs()
        {
            bool allowValidation = false;
            _ = Assert.Throws<ArgumentNullException>(() =>
                MicroJointLeadPoint.GetMicroJointLeadForCutEdgeNotCutEdge(
                    null!, null!, ref allowValidation, false, null!, null!, false, null!));

            LeadPoint leadPoint = new MarkingShapeLeadPoint();
            _ = Assert.Throws<ArgumentNullException>(() =>
                MicroJointLeadPoint.GetMicroJointLeadForCutEdgeNotCutEdge(
                    leadPoint, null!, ref allowValidation, false, null!, null!, false, null!));
        }

        /// <summary>Rejects missing bevel shapes before changing command state.</summary>
        [Fact]
        public void DeleteBothBevelForBevelCommandRejectsNullShape()
        {
            DeleteBevelCommand command = new();

            _ = Assert.Throws<ArgumentNullException>(() => command.DeleteBothBevelForBevelCommand(null!));
        }

        /// <summary>Validates fly-cut lookup data only when there are shapes to process.</summary>
        [Fact]
        public void PerformManualCutPreservesEmptyListNoOpAndRejectsMissingLookup()
        {
            FlyCutCommand command = new(default);
            command.PerformManualCutOnEachElligibleShapes([], null!);

            CloseShapeTool shape = CloseShapeTool.GetClosedShape(new CloseShapeParameter());
            _ = Assert.Throws<ArgumentNullException>(() =>
                command.PerformManualCutOnEachElligibleShapes([shape], null!));
        }

        /// <summary>Preserves the null-list no-op path without requiring a close shape.</summary>
        [Fact]
        public void GetSplittedTransitCloseShapesPreservesNullListBehavior()
        {
            Assert.Null(CAxisHelper.GetSplittedTransitCloseShapesAccordingToCAxis(
                null, null!, CommonEnums.eRotationDirection.CW, false, false));
        }

        /// <summary>Rejects a missing canvas before applying sheet margin positioning.</summary>
        [Fact]
        public void MoveShapesBySheetLeftBottomMarginsRejectsNullCanvas()
        {
            _ = Assert.Throws<ArgumentNullException>(() =>
                NestingHelper.MoveShapesBySheetLeftBottomMargins(null!, default, false));
        }

        /// <summary>Rejects missing source or destination configuration in copy operations.</summary>
        [Fact]
        public void ConfigurationCopyMethodsRejectNullInputs()
        {
            Configuration configuration = Configuration.GetConfiguration();

            _ = Assert.Throws<ArgumentNullException>(() => Configuration.CopyPipeConfig(null!, configuration));
            _ = Assert.Throws<ArgumentNullException>(() => Configuration.CopyPipeConfig(configuration, null!));
            _ = Assert.Throws<ArgumentNullException>(() => Configuration.CopyCAMConfig(null!, configuration));
            _ = Assert.Throws<ArgumentNullException>(() => Configuration.CopyCAMConfig(configuration, null!));
        }

        /// <summary>Rejects missing input shapes before modifying or reversing offsets.</summary>
        [Fact]
        public void CloseShapeOffsetMethodsRejectNullTarget()
        {
            CloseShapeTool closeShape = CloseShapeTool.GetClosedShape(new CloseShapeParameter());

            _ = Assert.Throws<ArgumentNullException>(() => closeShape.Offset(1, false, null!));
            _ = Assert.Throws<ArgumentNullException>(() => closeShape.ReverseOffset(1, false, null!));
            _ = Assert.Throws<ArgumentNullException>(() => closeShape.ReverseOffset(1, false, null!, true));
        }

        /// <summary>Rejects a missing comparison shape before testing contour relations.</summary>
        [Fact]
        public void IsIntersectWithAndSetParentRejectsNullShape()
        {
            CloseShapeTool closeShape = CloseShapeTool.GetClosedShape(new CloseShapeParameter());

            _ = Assert.Throws<ArgumentNullException>(() => closeShape.IsIntersectWithAndSetParent(null!));
        }

        /// <summary>Rejects missing input shapes before remnant optimization.</summary>
        [Fact]
        public void CreateAutoRemnantOptimizedRejectsNullShapeList()
        {
            _ = Assert.Throws<ArgumentNullException>(() =>
                RemnantHelper.CreateAutoRemnantOptimized(null!, [], default));
        }

        /// <summary>Rejects missing drawing objects before adding them to the selection.</summary>
        [Fact]
        public void AddObjectToSelectedListRejectsNullObject()
        {
            DataModel dataModel = new();

            _ = Assert.Throws<ArgumentNullException>(() => dataModel.AddObjectToSelectedList(null!));
        }

        /// <summary>Rejects missing input before deleting a selection from a layer.</summary>
        [Fact]
        public void DeleteSelectedObjectRejectsNullLayer()
        {
            DataModel dataModel = new();

            _ = Assert.Throws<ArgumentNullException>(() => dataModel.DeleteSelectedObject(null!));
        }

        /// <summary>Rejects missing canvases before hit testing.</summary>
        [Fact]
        public void HitTestingMethodsRejectNullCanvas()
        {
            DataModel dataModel = new();

            _ = Assert.Throws<ArgumentNullException>(() => dataModel.GetHitObjects(null!, default));
            _ = Assert.Throws<ArgumentNullException>(() => dataModel.GetHitObjectsQuick(null!, null!, default));
        }

        /// <summary>Rejects a missing canvas before applying CAM hit-test behavior.</summary>
        [Fact]
        public void GetHitObjectRejectsNullCanvas()
        {
            DataModel dataModel = new();

            _ = Assert.Throws<ArgumentNullException>(() => dataModel.GetHitObject(null!, null!, default));
        }

        /// <summary>Preserves null-margin behavior while validating non-null sheet bounds.</summary>
        [Fact]
        public void FitsWithMarginsReturnsFalseForNullMargins()
        {
            CamSheetDocument document = CamSheetDocument.Create("Sheet", 100, 100);

            Assert.False(document.FitsWithMargins(null!));
        }

        /// <summary>Preserves null-value conversion and validates the target type when needed.</summary>
        [Fact]
        public void EnumToStringConverterValidatesTargetTypeOnlyForNonNullValue()
        {
            EnumToStringConverter converter = new();

            Assert.Null(converter.Convert(null, null!, null, CultureInfo.InvariantCulture));
            _ = Assert.Throws<ArgumentNullException>(() =>
                converter.Convert("value", null!, null, CultureInfo.InvariantCulture));
        }

        /// <summary>Rejects missing inputs before changing stock-sheet data.</summary>
        [Fact]
        public void StockSheetOperationsRejectNullInputs()
        {
            CamCanvas canvas = new();
            SaveRemnantInput saveInput = new();

            _ = Assert.Throws<ArgumentNullException>(() => StockHelper.SaveStockUsedSheet(null!, saveInput));
            _ = Assert.Throws<ArgumentNullException>(() => StockHelper.SaveStockUsedSheet(canvas, null!));
            _ = Assert.Throws<ArgumentNullException>(() => StockHelper.SaveStockUsedSheet(canvas, saveInput));
            _ = Assert.Throws<ArgumentNullException>(() =>
                StockHelper.SaveStockUsedSheet(null!, saveInput, new StockSheetInfo()));
            _ = Assert.Throws<ArgumentNullException>(() =>
                StockHelper.SaveStockUsedSheet(canvas, null!, new StockSheetInfo()));
            _ = Assert.Throws<ArgumentNullException>(() =>
                StockHelper.SaveStockUsedSheet(canvas, saveInput, new StockSheetInfo()));
            _ = Assert.Throws<ArgumentNullException>(() =>
                StockHelper.SaveStockUsedSheet(canvas, saveInput, null!));
            _ = Assert.Throws<ArgumentNullException>(() => StockHelper.UpdateSheetStock(null!, false));
        }

        /// <summary>Rejects missing callbacks before processing sheet sequences.</summary>
        [Fact]
        public void SheetSequenceOperationsRejectNullCallbacks()
        {
            CamCanvas canvas = new();
            Action<CamCanvas, SheetInfo, int, bool> action1 = static (_, _, _, _) => { };
            Action<CamCanvas, SheetInfo, int> action2 = static (_, _, _) => { };

            _ = Assert.Throws<ArgumentNullException>(() => SheetHelper.ExecuteOnSheets(canvas, null!, action2));
            _ = Assert.Throws<ArgumentNullException>(() => SheetHelper.ExecuteOnSheets(canvas, action1, null!));
            _ = Assert.Throws<ArgumentNullException>(() => SheetHelper.ExecuteOnSheetsInSquence(canvas, null!, action2));
            _ = Assert.Throws<ArgumentNullException>(() => SheetHelper.ExecuteOnSheetsInSquence(canvas, action1, null!));
        }

        /// <summary>Validates C-axis inputs without changing the empty ignored-list behavior.</summary>
        [Fact]
        public void CAxisHelpersValidateListsWhenTheyAreUsed()
        {
            bool isReversed = false;

            _ = Assert.Throws<ArgumentNullException>(() =>
                CAxisHelper.CalculateCAxis(null!, BevelCuttingType.Side, false, CommonEnums.eRotationDirection.CW, ref isReversed));
            _ = Assert.Throws<ArgumentNullException>(() =>
                CAxisHelper.CalculateCAxisForEdges(null!, BevelCuttingType.Side, false, ref isReversed));

            CAxisHelper.SetCAxisForIngoredObjects(null!, []);
            _ = Assert.Throws<ArgumentNullException>(() => CAxisHelper.SetCAxisForIngoredObjects(null!, [null!]));
        }

        /// <summary>Rejects missing explode input while keeping the empty-input path canvas-free.</summary>
        [Fact]
        public void ExplodeComplexToSimpleRejectsNullListAndAllowsEmptyList()
        {
            _ = Assert.Throws<ArgumentNullException>(() => ExplodeHelper.ExplodeComplexToSimple(null!, null!));
            Assert.Empty(ExplodeHelper.ExplodeComplexToSimple(null!, []));
        }

        /// <summary>Preserves empty C-axis split results while requiring a shape when processing edges.</summary>
        [Fact]
        public void CAxisSplitValidatesShapeOnlyWhenProcessingEdges()
        {
            Assert.Null(CAxisHelper.GetSplittedCloseShapesAccordingToCAxis(
                [], null!, BevelCuttingType.Side, false, CommonEnums.eRotationDirection.CW));
            _ = Assert.Throws<ArgumentNullException>(() => CAxisHelper.GetSplittedCloseShapesAccordingToCAxis(
                [null!], null!, BevelCuttingType.Side, false, CommonEnums.eRotationDirection.CW));
        }

        /// <summary>Preserves the empty click-order no-op while validating objects for active orders.</summary>
        [Fact]
        public void UpdateMultipleLastCutEdgeClickOrderValidatesObjectAfterNoOp()
        {
            Assert.Null(LastCutEdgeHelper.UpdateMultipleLastCutEdgeClickOrder(null!, null!, BevelCuttingType.Side));
            _ = Assert.Throws<ArgumentNullException>(() =>
                LastCutEdgeHelper.UpdateMultipleLastCutEdgeClickOrder(new MultipleLastCutEdgeClickOrder(), null!, BevelCuttingType.Side));
        }

        /// <summary>Rejects missing inputs before calculating CAM shape metrics.</summary>
        [Fact]
        public void CamShapeMetricHelpersRejectNullCanvasAndShape()
        {
            CamCanvas canvas = new();

            _ = Assert.Throws<ArgumentNullException>(() => Utils.CalculatePerimeterRealParts(null!, null!));
            _ = Assert.Throws<ArgumentNullException>(() => Utils.CalculatePerimeterRealParts(canvas, null!));
            _ = Assert.Throws<ArgumentNullException>(() => Utils.CalculateQuantity(null!, null!));
            _ = Assert.Throws<ArgumentNullException>(() => Utils.CalculateQuantity(canvas, null!));
        }

        /// <summary>Requires click-order state only when the matching bevel branch is active.</summary>
        [Fact]
        public void ApplyMultipleLastCutValidatesClickOrderForActiveBevels()
        {
            LastCutCloseShapeLeadPoint leadPoint = new();
            leadPoint.LastCutEdgeLeadPoints.Add(new LastCutEdgeLeadPoint
            {
                Type = BevelCuttingType.Top,
                HasLastCut = true
            });
            LineTool line = LineTool.GetLine(new LineParameter(default, new UnitPoint(1, 1)));
            CloseShapeTool closeShape = CloseShapeTool.GetClosedShape(new CloseShapeParameter());
            bool changed = false;
            MultipleLastCutEdgeClickOrder clickOrder = null!;

            _ = Assert.Throws<ArgumentNullException>(() => LastCutEdgeHelper.ApplyMultipleLastCut(
                leadPoint, line, closeShape, false, true, false, ref changed, ref clickOrder));
        }

        /// <summary>Preserves no-op input paths and validates selected lead data when needed.</summary>
        [Fact]
        public void ModifyInnerLeadPointsValidatesSelectionAfterEmptyInputPaths()
        {
            CamCanvas canvas = new();

            Assert.True(ToggleCuttingDirectionCommand.ModifyInnerLeadPoints(canvas, null, null!, null!, false));
            Assert.False(ToggleCuttingDirectionCommand.ModifyInnerLeadPoints(canvas, [], null!, null!, false));
            _ = Assert.Throws<ArgumentNullException>(() =>
                ToggleCuttingDirectionCommand.ModifyInnerLeadPoints(canvas, [null!], null!, null!, false));
        }

        /// <summary>Preserves empty toolpath rotation and rejects missing canvases before CAM transforms.</summary>
        [Fact]
        public void ToolPathLeadTransformsValidateCanvasWhenWorkExists()
        {
            ToolPath toolPath = new();

            Assert.True(toolPath.RotateLeadPoints(null!, null!, 0, default, false));
            CAMShapeTool part = CAMShapeTool.CreateCAMShape([
                CircleTool.GetCircle(new CircleParameter(new UnitPoint(80, 80), 30))
            ])!;
            CloseShapeTool contour = part.CAMShapeParam.RequireClosedShapeOuterLayer();
            toolPath.Add(new OuterCloseShapeLeadPoint { OriginalDrawObject = contour, CamShape = part });
            ArgumentNullException rotateError = Assert.Throws<ArgumentNullException>(() =>
                toolPath.RotateLeadPoints(null!, null!, 0, default, false));
            Assert.Equal("wpfcamCanvas0", rotateError.ParamName);
            _ = Assert.Throws<ArgumentNullException>(() =>
                toolPath.MirrorLeadPoints(null!, CommonEnums.eFlipType.XFlip, null!));
        }
    }
}
