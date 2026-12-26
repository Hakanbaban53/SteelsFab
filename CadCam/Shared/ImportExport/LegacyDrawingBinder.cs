using SteelsFab.CadCam.Shared.Core;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text.RegularExpressions;

namespace SteelsFab.CadCam.Shared.ImportExport
{
    internal static partial class LegacyDrawingBinder
    {
        // Binary drawings contain CLR type names, so every name written before a type moved
        // or was renamed has to stay here. Protobuf retains the original field numbers.
        private static readonly Dictionary<string, Type> RenamedTypes = new(StringComparer.Ordinal)
        {
            ["SteelsCAM.CadCam.AlignDimensionParameter"] = typeof(AlignDimensionParameter),
            ["SteelsCAM.CadCam.AlignDimensionTool"] = typeof(AlignDimensionTool),
            ["SteelsCAM.CadCam.AngularDimensionParameter"] = typeof(AngularDimensionParameter),
            ["SteelsCAM.CadCam.AngularDimensionTool"] = typeof(AngularDimensionTool),
            ["SteelsCAM.CadCam.Arc3Parameter"] = typeof(Arc3Parameter),
            ["SteelsCAM.CadCam.Arc3Tool"] = typeof(Arc3Tool),
            ["SteelsCAM.CadCam.ArcParameter"] = typeof(ArcParameter),
            ["SteelsCAM.CadCam.ArcTool"] = typeof(ArcTool),
            ["SteelsCAM.CadCam.BevelCutProcessType"] = typeof(CAM.Bevel.BevelCutProcessType),
            ["SteelsCAM.CadCam.BevelCuttingType"] = typeof(CAM.Bevel.BevelCuttingType),
            ["SteelsCAM.CadCam.BevelObjects"] = typeof(CAM.Bevel.BevelObjects),
            ["SteelsCAM.CadCam.BevelSetting"] = typeof(CAM.Bevel.BevelSetting),
            ["SteelsCAM.CadCam.BevelType"] = typeof(CAM.Bevel.BevelType),
            ["SteelsCAM.CadCam.BevelVGroove"] = typeof(CAM.Bevel.BevelVGroove),
            ["SteelsCAM.CadCam.CAMHelper.ContourRelation"] = typeof(Graphics.Geometry.ContourRelation),
            ["SteelsCAM.CadCam.CAMHelper.eFPSimplifyTools"] = typeof(Graphics.Geometry.FPSimplifyTools),
            ["SteelsCAM.CadCam.CAMShapeParameter"] = typeof(CAM.Parts.CAMShapeParameter),
            ["SteelsCAM.CadCam.CAMShapeTool"] = typeof(CAM.Parts.CAMShapeTool),
            ["SteelsCAM.CadCam.CadFont"] = typeof(CadFont),
            ["SteelsCAM.CadCam.CadFontStyle"] = typeof(CadFontStyle),
            ["SteelsCAM.CadCam.Canvases.CamCanvas"] = typeof(CAM.Canvases.CamCanvas),
            ["SteelsCAM.CadCam.ChamferInputValues"] = typeof(ChamferInputValues),
            ["SteelsCAM.CadCam.CircleParameter"] = typeof(CircleParameter),
            ["SteelsCAM.CadCam.CircleTool"] = typeof(CircleTool),
            ["SteelsCAM.CadCam.CloseShapeCuttingSequence"] = typeof(CAM.Lead.CloseShapeCuttingSequence),
            ["SteelsCAM.CadCam.CloseShapeParameter"] = typeof(CloseShapeParameter),
            ["SteelsCAM.CadCam.CloseShapeTool"] = typeof(CloseShapeTool),
            ["SteelsCAM.CadCam.CollisionStatus"] = typeof(CollisionStatus),
            ["SteelsCAM.CadCam.Command.PdfExportSettings"] = typeof(CAM.Commands.PdfExportSettings),
            ["SteelsCAM.CadCam.CommonCutLeadGuideArrowDirections"] = typeof(CAM.CommonCut.CommonCutLeadGuideArrowDirections),
            ["SteelsCAM.CadCam.CommonEnums"] = typeof(CommonEnums),
            ["SteelsCAM.CadCam.Compat.ExtractExistingFileAction"] = typeof(Compat.ExtractExistingFileAction),
            ["SteelsCAM.CadCam.CompositeDimensionParameter"] = typeof(CompositeDimensionParameter),
            ["SteelsCAM.CadCam.CompositeDimensionTool"] = typeof(CompositeDimensionTool),
            ["SteelsCAM.CadCam.ConfigMeasurementUnitConverter"] = typeof(ConfigMeasurementUnitConverter),
            ["SteelsCAM.CadCam.Configuration"] = typeof(Configuration),
            ["SteelsCAM.CadCam.ConnectionHelper"] = typeof(CAM.Connections.ConnectionHelper),
            ["SteelsCAM.CadCam.ContourChainBuilder"] = typeof(ContourChainBuilder),
            ["SteelsCAM.CadCam.Controls.NumericTextBox.NumericTextBoxType"] = typeof(Controls.NumericTextBox.NumericTextBoxType),
            ["SteelsCAM.CadCam.Controls.RulerControl.RulerAlignment"] = typeof(Controls.RulerControl.RulerAlignment),
            ["SteelsCAM.CadCam.Controls.RulerControl.RulerOrientation"] = typeof(Controls.RulerControl.RulerOrientation),
            ["SteelsCAM.CadCam.CrossSheetCommands"] = typeof(CAM.Sheets.CrossSheetCommands),
            ["SteelsCAM.CadCam.CurveParameter"] = typeof(CurveParameter),
            ["SteelsCAM.CadCam.CurveTool"] = typeof(CurveTool),
            ["SteelsCAM.CadCam.CutEdgeNotCutEdgeHelper"] = typeof(CAM.Toolpaths.CutEdgeNotCutEdgeHelper),
            ["SteelsCAM.CadCam.CutEdgeNotCutEdgeInfo"] = typeof(CAM.Toolpaths.CutEdgeNotCutEdgeInfo),
            ["SteelsCAM.CadCam.CuttingTool"] = typeof(CAM.Lead.CuttingTool),
            ["SteelsCAM.CadCam.CuttingToolParameter"] = typeof(CAM.Lead.CuttingToolParameter),
            ["SteelsCAM.CadCam.DiameterDimensionParameter"] = typeof(DiameterDimensionParameter),
            ["SteelsCAM.CadCam.DiameterDimensionTool"] = typeof(DiameterDimensionTool),
            ["SteelsCAM.CadCam.DimensionOwnerDetail"] = typeof(DimensionOwnerDetail),
            ["SteelsCAM.CadCam.DimensionParameter"] = typeof(DimensionParameter),
            ["SteelsCAM.CadCam.DimensionParameterV7"] = typeof(CompositeDimensionParameter),
            ["SteelsCAM.CadCam.DimensionTool"] = typeof(DimensionTool),
            ["SteelsCAM.CadCam.DimensionToolV7"] = typeof(CompositeDimensionTool),
            ["SteelsCAM.CadCam.DistanceInputParam"] = typeof(DistanceInputParam),
            ["SteelsCAM.CadCam.DrawingDialogs.Base.PropertyInputRule"] = typeof(DrawingDialogs.Base.PropertyInputRule),
            ["SteelsCAM.CadCam.DrawingDialogs.BevelScopePreview"] = typeof(CAM.DrawingDialogs.BevelScopePreview),
            ["SteelsCAM.CadCam.DrawingDialogs.OperationType"] = typeof(DrawingDialogs.OperationType),
            ["SteelsCAM.CadCam.DrawingDialogs.PropertyInputGrid"] = typeof(DrawingDialogs.PropertyInputGrid),
            ["SteelsCAM.CadCam.DrawingLayer"] = typeof(DrawingLayer),
            ["SteelsCAM.CadCam.DxfColor"] = typeof(DxfColor),
            ["SteelsCAM.CadCam.DxfLinePattern"] = typeof(DxfLinePattern),
            ["SteelsCAM.CadCam.Edge"] = typeof(Edge),
            ["SteelsCAM.CadCam.EllipseParameter"] = typeof(EllipseParameter),
            ["SteelsCAM.CadCam.EllipseTool"] = typeof(EllipseTool),
            ["SteelsCAM.CadCam.ErrorParameterV7"] = typeof(ContourErrorParameter),
            ["SteelsCAM.CadCam.ErrorToolType"] = typeof(ErrorToolType),
            ["SteelsCAM.CadCam.ErrorToolV7"] = typeof(ContourErrorTool),
            ["SteelsCAM.CadCam.GuideParameter"] = typeof(GuideParameter),
            ["SteelsCAM.CadCam.GuideTool"] = typeof(GuideTool),
            ["SteelsCAM.CadCam.HitUtil"] = typeof(HitUtil),
            ["SteelsCAM.CadCam.HorizontalDimensionParameter"] = typeof(HorizontalDimensionParameter),
            ["SteelsCAM.CadCam.HorizontalDimensionTool"] = typeof(HorizontalDimensionTool),
            ["SteelsCAM.CadCam.IBevel"] = typeof(CAM.Bevel.IBevel),
            ["SteelsCAM.CadCam.ICanvas"] = typeof(ICanvas),
            ["SteelsCAM.CadCam.ICanvasLayer"] = typeof(ICanvasLayer),
            ["SteelsCAM.CadCam.ICanvasOwner"] = typeof(ICanvasOwner),
            ["SteelsCAM.CadCam.IDrawObject"] = typeof(IDrawObject),
            ["SteelsCAM.CadCam.ILayerFactory"] = typeof(ILayerFactory),
            ["SteelsCAM.CadCam.IShapeParameter"] = typeof(IShapeParameter),
            ["SteelsCAM.CadCam.ISnapPoint"] = typeof(ISnapPoint),
            ["SteelsCAM.CadCam.IStaticObject"] = typeof(IStaticObject),
            ["SteelsCAM.CadCam.ITempCamLayerGeometry"] = typeof(CAM.Rendering.ITempCamLayerGeometry),
            ["SteelsCAM.CadCam.ImageParameter"] = typeof(ImageParameter),
            ["SteelsCAM.CadCam.ImageTool"] = typeof(ImageTool),
            ["SteelsCAM.CadCam.InsertParameter"] = typeof(InsertParameter),
            ["SteelsCAM.CadCam.Interfaces.IRevertConnectionType"] = typeof(Interfaces.IRevertConnectionType),
            ["SteelsCAM.CadCam.Interfaces.IShapeMovement"] = typeof(Interfaces.IShapeMovement),
            ["SteelsCAM.CadCam.Interfaces.RevertConnectionTypes"] = typeof(Interfaces.RevertConnectionTypes),
            ["SteelsCAM.CadCam.IntersectionDetectionHelper"] = typeof(IntersectionDetectionHelper),
            ["SteelsCAM.CadCam.IntersectionHelper"] = typeof(IntersectionHelper),
            ["SteelsCAM.CadCam.JoinTool"] = typeof(JoinTool),
            ["SteelsCAM.CadCam.JointToolParameter"] = typeof(JointToolParameter),
            ["SteelsCAM.CadCam.LWBoundingBox"] = typeof(LWBoundingBox),
            ["SteelsCAM.CadCam.LeadSettings"] = typeof(CAM.Lead.LeadSettings),
            ["SteelsCAM.CadCam.LegacyDrawingFont"] = typeof(LegacyDrawingFont),
            ["SteelsCAM.CadCam.LightCurveParameter"] = typeof(LightCurveParameter),
            ["SteelsCAM.CadCam.LightLineParameter"] = typeof(LightLineParameter),
            ["SteelsCAM.CadCam.LineParameter"] = typeof(LineParameter),
            ["SteelsCAM.CadCam.LineTool"] = typeof(LineTool),
            ["SteelsCAM.CadCam.Location"] = typeof(Location),
            ["SteelsCAM.CadCam.LoopSetting"] = typeof(CAM.Lead.LoopSetting),
            ["SteelsCAM.CadCam.MTextParameter"] = typeof(MTextParameter),
            ["SteelsCAM.CadCam.MTextTool"] = typeof(MTextTool),
            ["SteelsCAM.CadCam.MarkigOptionSettingValue"] = typeof(MarkingOptionSettingValue),
            ["SteelsCAM.CadCam.MarkingOptions"] = typeof(MarkingOptions),
            ["SteelsCAM.CadCam.Mode"] = typeof(Mode),
            ["SteelsCAM.CadCam.NestedList`1"] = typeof(CAM.Nesting.NestedList<>),
            ["SteelsCAM.CadCam.NestingShape"] = typeof(CAM.Nesting.NestingShape),
            ["SteelsCAM.CadCam.OffsetShapeCadParam"] = typeof(OffsetShapeCadParam),
            ["SteelsCAM.CadCam.OperationInfo"] = typeof(OperationInfo),
            ["SteelsCAM.CadCam.OvalParameter"] = typeof(OvalParameter),
            ["SteelsCAM.CadCam.OvalTool"] = typeof(OvalTool),
            ["SteelsCAM.CadCam.PointParameter"] = typeof(PointParameter),
            ["SteelsCAM.CadCam.PointTool"] = typeof(PointTool),
            ["SteelsCAM.CadCam.PolyLineParameter"] = typeof(PolyLineParameter),
            ["SteelsCAM.CadCam.PolyLineTool"] = typeof(PolyLineTool),
            ["SteelsCAM.CadCam.PolygonParameter"] = typeof(PolygonParameter),
            ["SteelsCAM.CadCam.PolygonTool"] = typeof(PolygonTool),
            ["SteelsCAM.CadCam.ProductionRole"] = typeof(ProductionRole),
            ["SteelsCAM.CadCam.ProgramMotionKind"] = typeof(CAM.ImportExport.ProgramMotionKind),
            ["SteelsCAM.CadCam.RadiusDimensionParameter"] = typeof(RadiusDimensionParameter),
            ["SteelsCAM.CadCam.RadiusDimensionTool"] = typeof(RadiusDimensionTool),
            ["SteelsCAM.CadCam.RadiusSlotParameter"] = typeof(RadiusSlotParameter),
            ["SteelsCAM.CadCam.RectangleParameter"] = typeof(RectangleParameter),
            ["SteelsCAM.CadCam.RectangleTool"] = typeof(RectangleTool),
            ["SteelsCAM.CadCam.RemnantHelper"] = typeof(CAM.Remnants.RemnantHelper),
            ["SteelsCAM.CadCam.RemnantParameter"] = typeof(CAM.Remnants.RemnantParameter),
            ["SteelsCAM.CadCam.RemnantTextInputParam"] = typeof(CAM.Remnants.RemnantTextInputParam),
            ["SteelsCAM.CadCam.RemnantTextMarkInfo"] = typeof(CAM.Remnants.RemnantTextMarkInfo),
            ["SteelsCAM.CadCam.RemnantTool"] = typeof(CAM.Remnants.RemnantTool),
            ["SteelsCAM.CadCam.Rendering.IBusyIndicator"] = typeof(Rendering.IBusyIndicator),
            ["SteelsCAM.CadCam.RoundCornerLinesInputValues"] = typeof(RoundCornerLinesInputValues),
            ["SteelsCAM.CadCam.ScaleInputParam"] = typeof(ScaleInputParam),
            ["SteelsCAM.CadCam.ShapeHelpers.OffsetCAD"] = typeof(ShapeHelpers.OffsetCAD),
            ["SteelsCAM.CadCam.ShapeHelpers.OffsetHelper"] = typeof(ShapeHelpers.OffsetHelper),
            ["SteelsCAM.CadCam.ShapeHelpers.ShapeHelper"] = typeof(ShapeHelpers.ShapeHelper),
            ["SteelsCAM.CadCam.ShapeHelpers.ShapeHelperEnums"] = typeof(ShapeHelpers.ShapeHelperEnums),
            ["SteelsCAM.CadCam.ShapeHelpers.ShapeHelperExtended"] = typeof(ShapeHelpers.ShapeOffsetHelper),
            ["SteelsCAM.CadCam.ShapeIntersectionHelperExtended"] = typeof(ShapeIntersectionHelper),
            ["SteelsCAM.CadCam.ShapeIntersectionRemovalHelper"] = typeof(ShapeIntersectionRemovalHelper),
            ["SteelsCAM.CadCam.Shapes.DataClasses.ConnectPartData.ConnectionData"] = typeof(CAM.Connections.ConnectionData),
            ["SteelsCAM.CadCam.Shapes.DataClasses.ConnectPartData.ConnectionDataContainer"] = typeof(CAM.Connections.ConnectionDataContainer),
            ["SteelsCAM.CadCam.Shapes.DataClasses.ConnectPartData.Meet"] = typeof(CAM.Connections.Meet),
            ["SteelsCAM.CadCam.Shapes.DataClasses.ConnectPartData.Merge"] = typeof(CAM.Connections.Merge),
            ["SteelsCAM.CadCam.Shapes.DataClasses.ConnectPartData.ShapeData"] = typeof(CAM.Connections.ShapeData),
            ["SteelsCAM.CadCam.Shared.Commands.MarkingFailtype"] = typeof(Commands.MarkingFailType),
            ["SteelsCAM.CadCam.Shared.Commands.OpenFileCommand+eFileType"] = typeof(Commands.OpenFileCommand.EFileType),
            ["SteelsCAM.CadCam.SheetMargins"] = typeof(CAM.Sheets.SheetMargins),
            ["SteelsCAM.CadCam.SheetStockDetails"] = typeof(CAM.Sheets.SheetStockDetails),
            ["SteelsCAM.CadCam.SnapPointSettings"] = typeof(SnapPointSettings),
            ["SteelsCAM.CadCam.SplineParameter"] = typeof(SplineParameter),
            ["SteelsCAM.CadCam.SplineTool"] = typeof(SplineTool),
            ["SteelsCAM.CadCam.StandardPartLibHelper"] = typeof(StandardPartLibHelper),
            ["SteelsCAM.CadCam.StepLinesInputValues"] = typeof(StepLinesInputValues),
            ["SteelsCAM.CadCam.TextMarkParameters"] = typeof(TextMarkParameters),
            ["SteelsCAM.CadCam.TextMarkTool"] = typeof(TextMarkTool),
            ["SteelsCAM.CadCam.TextParameter"] = typeof(TextParameter),
            ["SteelsCAM.CadCam.TextTool"] = typeof(TextTool),
            ["SteelsCAM.CadCam.TrackArcTool"] = typeof(TrackArcTool),
            ["SteelsCAM.CadCam.TrackLineTool"] = typeof(TrackLineTool),
            ["SteelsCAM.CadCam.UndoRedo.IUndoRedoBase"] = typeof(UndoRedo.IUndoRedoBase),
            ["SteelsCAM.CadCam.UndoRedo.IUndoRedoLeadBase"] = typeof(UndoRedo.IUndoRedoLeadBase),
            ["SteelsCAM.CadCam.UndoRedo.ParameterePair"] = typeof(UndoRedo.ParameterPair),
            ["SteelsCAM.CadCam.UndoRedo.UnDoRedoTextMarkAdd"] = typeof(UndoRedo.UndoRedoTextMarkAdd),
            ["SteelsCAM.CadCam.UndoRedo.UnDoRedoTextMarkRemove"] = typeof(UndoRedo.UndoRedoTextMarkRemove),
            ["SteelsCAM.CadCam.UndoRedo.UndoRedoAdd"] = typeof(UndoRedo.UndoRedoAdd),
            ["SteelsCAM.CadCam.UndoRedo.UndoRedoAddDimension"] = typeof(UndoRedo.UndoRedoAddDimension),
            ["SteelsCAM.CadCam.UndoRedo.UndoRedoAddErrorTool"] = typeof(UndoRedo.UndoRedoAddErrorTool),
            ["SteelsCAM.CadCam.UndoRedo.UndoRedoAddImage"] = typeof(UndoRedo.UndoRedoAddImage),
            ["SteelsCAM.CadCam.UndoRedo.UndoRedoAddMarkingOption"] = typeof(UndoRedo.UndoRedoAddMarkingOption),
            ["SteelsCAM.CadCam.UndoRedo.UndoRedoAddParts"] = typeof(UndoRedo.UndoRedoAddParts),
            ["SteelsCAM.CadCam.UndoRedo.UndoRedoBevelOffset"] = typeof(UndoRedo.UndoRedoBevelOffset),
            ["SteelsCAM.CadCam.UndoRedo.UndoRedoBevelOffsetExtended"] = typeof(UndoRedo.UndoRedoBevelContourOffset),
            ["SteelsCAM.CadCam.UndoRedo.UndoRedoBuffer"] = typeof(UndoRedo.UndoRedoBuffer),
            ["SteelsCAM.CadCam.UndoRedo.UndoRedoBunch"] = typeof(UndoRedo.UndoRedoBunch),
            ["SteelsCAM.CadCam.UndoRedo.UndoRedoCommonCut"] = typeof(UndoRedo.UndoRedoCommonCut),
            ["SteelsCAM.CadCam.UndoRedo.UndoRedoCutEdgeNotCutEdge"] = typeof(UndoRedo.UndoRedoCutEdgeNotCutEdge),
            ["SteelsCAM.CadCam.UndoRedo.UndoRedoDrawingPropertyEdit"] = typeof(UndoRedo.UndoRedoDrawingPropertyEdit),
            ["SteelsCAM.CadCam.UndoRedo.UndoRedoLeadAdd"] = typeof(UndoRedo.UndoRedoLeadAdd),
            ["SteelsCAM.CadCam.UndoRedo.UndoRedoLeadPoint"] = typeof(UndoRedo.UndoRedoLeadPoint),
            ["SteelsCAM.CadCam.UndoRedo.UndoRedoLeadRemove"] = typeof(UndoRedo.UndoRedoLeadRemove),
            ["SteelsCAM.CadCam.UndoRedo.UndoRedoLeadUpdate"] = typeof(UndoRedo.UndoRedoLeadUpdate),
            ["SteelsCAM.CadCam.UndoRedo.UndoRedoMicroJoint"] = typeof(UndoRedo.UndoRedoMicroJoint),
            ["SteelsCAM.CadCam.UndoRedo.UndoRedoMirror"] = typeof(UndoRedo.UndoRedoMirror),
            ["SteelsCAM.CadCam.UndoRedo.UndoRedoMove"] = typeof(UndoRedo.UndoRedoMove),
            ["SteelsCAM.CadCam.UndoRedo.UndoRedoMoveCompositeDimension"] = typeof(UndoRedo.UndoRedoMoveCompositeDimension),
            ["SteelsCAM.CadCam.UndoRedo.UndoRedoMoveDimensionSingle"] = typeof(UndoRedo.UndoRedoMoveDimensionSingle),
            ["SteelsCAM.CadCam.UndoRedo.UndoRedoMoveDimensionV7"] = typeof(UndoRedo.UndoRedoMoveCompositeDimension),
            ["SteelsCAM.CadCam.UndoRedo.UndoRedoMoveSingle"] = typeof(UndoRedo.UndoRedoMoveSingle),
            ["SteelsCAM.CadCam.UndoRedo.UndoRedoNodeMove"] = typeof(UndoRedo.UndoRedoNodeMove),
            ["SteelsCAM.CadCam.UndoRedo.UndoRedoNodeMoveMultiple"] = typeof(UndoRedo.UndoRedoNodeMoveMultiple),
            ["SteelsCAM.CadCam.UndoRedo.UndoRedoOperationMode"] = typeof(UndoRedo.UndoRedoOperationMode),
            ["SteelsCAM.CadCam.UndoRedo.UndoRedoPartConnection"] = typeof(UndoRedo.UndoRedoPartConnection),
            ["SteelsCAM.CadCam.UndoRedo.UndoRedoPartConnectionAutomatically"] = typeof(UndoRedo.UndoRedoPartConnectionAutomatically),
            ["SteelsCAM.CadCam.UndoRedo.UndoRedoPartConnectionData"] = typeof(UndoRedo.UndoRedoPartConnectionData),
            ["SteelsCAM.CadCam.UndoRedo.UndoRedoPropertyEdit"] = typeof(UndoRedo.UndoRedoPropertyEdit),
            ["SteelsCAM.CadCam.UndoRedo.UndoRedoPropertyEditV2"] = typeof(UndoRedo.UndoRedoDrawingPropertyEdit),
            ["SteelsCAM.CadCam.UndoRedo.UndoRedoRemnantAdd"] = typeof(UndoRedo.UndoRedoRemnantAdd),
            ["SteelsCAM.CadCam.UndoRedo.UndoRedoRemnantRemove"] = typeof(UndoRedo.UndoRedoRemnantRemove),
            ["SteelsCAM.CadCam.UndoRedo.UndoRedoRemove"] = typeof(UndoRedo.UndoRedoRemove),
            ["SteelsCAM.CadCam.UndoRedo.UndoRedoRemoveDimension"] = typeof(UndoRedo.UndoRedoRemoveDimension),
            ["SteelsCAM.CadCam.UndoRedo.UndoRedoRemoveErrorTool"] = typeof(UndoRedo.UndoRedoRemoveErrorTool),
            ["SteelsCAM.CadCam.UndoRedo.UndoRedoRemoveImage"] = typeof(UndoRedo.UndoRedoRemoveImage),
            ["SteelsCAM.CadCam.UndoRedo.UndoRedoRemoveMarkingOption"] = typeof(UndoRedo.UndoRedoRemoveMarkingOption),
            ["SteelsCAM.CadCam.UndoRedo.UndoRedoRotate"] = typeof(UndoRedo.UndoRedoRotate),
            ["SteelsCAM.CadCam.UndoRedo.UndoRedoRotateCAD"] = typeof(UndoRedo.UndoRedoRotateCAD),
            ["SteelsCAM.CadCam.UndoRedo.UndoRedoRotateCompositeDimension"] = typeof(UndoRedo.UndoRedoRotateCompositeDimension),
            ["SteelsCAM.CadCam.UndoRedo.UndoRedoRotateDimensionSingle"] = typeof(UndoRedo.UndoRedoRotateDimensionSingle),
            ["SteelsCAM.CadCam.UndoRedo.UndoRedoRotateDimensionV7"] = typeof(UndoRedo.UndoRedoRotateCompositeDimension),
            ["SteelsCAM.CadCam.UndoRedo.UndoRedoRotateImageSingle"] = typeof(UndoRedo.UndoRedoRotateImageSingle),
            ["SteelsCAM.CadCam.UndoRedo.UndoRedoRotateSingle"] = typeof(UndoRedo.UndoRedoRotateSingle),
            ["SteelsCAM.CadCam.UndoRedo.UndoRedoShapeModify"] = typeof(UndoRedo.UndoRedoShapeModify),
            ["SteelsCAM.CadCam.UndoRedo.UndoRedoSheetMargin"] = typeof(UndoRedo.UndoRedoSheetMargin),
            ["SteelsCAM.CadCam.UndoRedo.UndoRedoWholeSheet"] = typeof(UndoRedo.UndoRedoWholeSheet),
            ["SteelsCAM.CadCam.UnitPoint"] = typeof(UnitPoint),
            ["SteelsCAM.CadCam.UsedPortionTool"] = typeof(CAM.Sheets.UsedPortionTool),
            ["SteelsCAM.CadCam.VerticalDimensionParameter"] = typeof(VerticalDimensionParameter),
            ["SteelsCAM.CadCam.VerticalDimensionTool"] = typeof(VerticalDimensionTool),
            ["SteelsCAM.DrawingGeometry.PointF"] = typeof(Graphics.Geometry.PointF),
            ["SteelsCAM.DrawingGeometry.RectangleF"] = typeof(Graphics.Geometry.RectangleF),
            ["SteelsCAM.DrawingGeometry.RectangleLight"] = typeof(Graphics.Geometry.RectangleLight),
            ["SteelsCAM.DrawingGeometry.SizeF"] = typeof(Graphics.Geometry.SizeF)
        };

        // The product was called SteelsCAM, and its drawings carry that prefix in type and assembly names.
        private const string OriginalPrefix = "SteelsCAM.";
        private const string CurrentPrefix = "SteelsFab.";

        [GeneratedRegex(@"SteelsCAM(\.\w+)+(`\d+)?")]
        private static partial Regex TypeName();

        [GeneratedRegex(@"CommonEnums\+e(?=[A-Z])")]
        private static partial Regex LegacyEnumName();

        public static Type? BindToType(string assemblyName, string typeName)
        {
            if (new AssemblyName(assemblyName).Name is "System.Drawing" or "System.Drawing.Common")
            {
                return typeName switch
                {
                    "System.Drawing.Font" => typeof(LegacyDrawingFont),
                    "System.Drawing.FontStyle" => typeof(CadFontStyle),
                    // Null leaves the name to the default lookup.
                    _ => null
                };
            }
            if (RenamedTypes.TryGetValue(typeName, out Type? replacement))
            {
                return replacement;
            }

            // Generic arguments and arrays carry further type names inside this one.
            string updated = TypeName().Replace(typeName, match =>
                RenamedTypes.TryGetValue(match.Value, out Type? current) ? current.FullName! : CurrentName(match.Value));
            // Enumerations nested in CommonEnums used to start with a lower case "e".
            updated = LegacyEnumName().Replace(updated, "CommonEnums+E");

            return updated == typeName ? null : Type.GetType($"{updated}, {CurrentAssembly(assemblyName)}", throwOnError: false);
        }

        private static string CurrentName(string name)
        {
            return name.StartsWith(OriginalPrefix, StringComparison.Ordinal) ? CurrentPrefix + name[OriginalPrefix.Length..] : name;
        }

        private static string CurrentAssembly(string assemblyName)
        {
            string name = new AssemblyName(assemblyName).Name!;
            return name.StartsWith(OriginalPrefix, StringComparison.Ordinal) ? CurrentName(name) : assemblyName;
        }
    }

    /// <summary>A System.Drawing.Font as binary drawings stored it. Its size unit is not used.</summary>
    internal sealed class LegacyDrawingFont(CadFont font)
    {
        internal CadFont Font { get; } = font;
    }
}
