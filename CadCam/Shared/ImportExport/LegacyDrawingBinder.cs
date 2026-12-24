using SteelsCAM.CadCam.Shared.Core;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.Serialization;
using System.Text.RegularExpressions;

namespace SteelsCAM.CadCam.Shared.ImportExport
{
    internal sealed partial class LegacyDrawingBinder : SerializationBinder
    {
        internal static readonly LegacyDrawingBinder Instance = new();

        // Binary drawings contain CLR type names, so every name written before a type moved
        // or was renamed has to stay here. Protobuf retains the original field numbers.
        private static readonly Dictionary<string, Type> RenamedTypes = new(StringComparer.Ordinal)
        {
            ["SteelsCAM.CadCam.AlignDimensionParameter"] = typeof(Shared.Core.AlignDimensionParameter),
            ["SteelsCAM.CadCam.AlignDimensionTool"] = typeof(Shared.Core.AlignDimensionTool),
            ["SteelsCAM.CadCam.AngularDimensionParameter"] = typeof(Shared.Core.AngularDimensionParameter),
            ["SteelsCAM.CadCam.AngularDimensionTool"] = typeof(Shared.Core.AngularDimensionTool),
            ["SteelsCAM.CadCam.Arc3Parameter"] = typeof(Shared.Core.Arc3Parameter),
            ["SteelsCAM.CadCam.Arc3Tool"] = typeof(Shared.Core.Arc3Tool),
            ["SteelsCAM.CadCam.ArcParameter"] = typeof(Shared.Core.ArcParameter),
            ["SteelsCAM.CadCam.ArcTool"] = typeof(Shared.Core.ArcTool),
            ["SteelsCAM.CadCam.BevelCutProcessType"] = typeof(CAM.Bevel.BevelCutProcessType),
            ["SteelsCAM.CadCam.BevelCuttingType"] = typeof(CAM.Bevel.BevelCuttingType),
            ["SteelsCAM.CadCam.BevelObjects"] = typeof(CAM.Bevel.BevelObjects),
            ["SteelsCAM.CadCam.BevelSetting"] = typeof(CAM.Bevel.BevelSetting),
            ["SteelsCAM.CadCam.BevelType"] = typeof(CAM.Bevel.BevelType),
            ["SteelsCAM.CadCam.BevelVGroove"] = typeof(CAM.Bevel.BevelVGroove),
            ["SteelsCAM.CadCam.CAMHelper.ContourRelation"] = typeof(Shared.Graphics.Geometry.ContourRelation),
            ["SteelsCAM.CadCam.CAMHelper.eFPSimplifyTools"] = typeof(Shared.Graphics.Geometry.FPSimplifyTools),
            ["SteelsCAM.CadCam.CAMShapeParameter"] = typeof(CAM.Parts.CAMShapeParameter),
            ["SteelsCAM.CadCam.CAMShapeTool"] = typeof(CAM.Parts.CAMShapeTool),
            ["SteelsCAM.CadCam.CadFont"] = typeof(Shared.Core.CadFont),
            ["SteelsCAM.CadCam.CadFontStyle"] = typeof(Shared.Core.CadFontStyle),
            ["SteelsCAM.CadCam.Canvases.CamCanvas"] = typeof(CAM.Canvases.CamCanvas),
            ["SteelsCAM.CadCam.ChamferInputValues"] = typeof(Shared.Core.ChamferInputValues),
            ["SteelsCAM.CadCam.CircleParameter"] = typeof(Shared.Core.CircleParameter),
            ["SteelsCAM.CadCam.CircleTool"] = typeof(Shared.Core.CircleTool),
            ["SteelsCAM.CadCam.CloseShapeCuttingSequence"] = typeof(CAM.Lead.CloseShapeCuttingSequence),
            ["SteelsCAM.CadCam.CloseShapeParameter"] = typeof(Shared.Core.CloseShapeParameter),
            ["SteelsCAM.CadCam.CloseShapeTool"] = typeof(Shared.Core.CloseShapeTool),
            ["SteelsCAM.CadCam.CollisionStatus"] = typeof(Shared.Core.CollisionStatus),
            ["SteelsCAM.CadCam.Command.PdfExportSettings"] = typeof(CAM.Commands.PdfExportSettings),
            ["SteelsCAM.CadCam.CommonCutLeadGuideArrowDirections"] = typeof(CAM.CommonCut.CommonCutLeadGuideArrowDirections),
            ["SteelsCAM.CadCam.CommonEnums"] = typeof(Shared.Core.CommonEnums),
            ["SteelsCAM.CadCam.Compat.ExtractExistingFileAction"] = typeof(Shared.Compat.ExtractExistingFileAction),
            ["SteelsCAM.CadCam.CompositeDimensionParameter"] = typeof(Shared.Core.CompositeDimensionParameter),
            ["SteelsCAM.CadCam.CompositeDimensionTool"] = typeof(Shared.Core.CompositeDimensionTool),
            ["SteelsCAM.CadCam.ConfigMeasurementUnitConverter"] = typeof(Shared.Core.ConfigMeasurementUnitConverter),
            ["SteelsCAM.CadCam.Configuration"] = typeof(Shared.Core.Configuration),
            ["SteelsCAM.CadCam.ConnectionHelper"] = typeof(CAM.Connections.ConnectionHelper),
            ["SteelsCAM.CadCam.ContourChainBuilder"] = typeof(Shared.Core.ContourChainBuilder),
            ["SteelsCAM.CadCam.Controls.NumericTextBox.NumericTextBoxType"] = typeof(Shared.Controls.NumericTextBox.NumericTextBoxType),
            ["SteelsCAM.CadCam.Controls.RulerControl.RulerAlignment"] = typeof(Shared.Controls.RulerControl.RulerAlignment),
            ["SteelsCAM.CadCam.Controls.RulerControl.RulerOrientation"] = typeof(Shared.Controls.RulerControl.RulerOrientation),
            ["SteelsCAM.CadCam.CrossSheetCommands"] = typeof(CAM.Sheets.CrossSheetCommands),
            ["SteelsCAM.CadCam.CurveParameter"] = typeof(Shared.Core.CurveParameter),
            ["SteelsCAM.CadCam.CurveTool"] = typeof(Shared.Core.CurveTool),
            ["SteelsCAM.CadCam.CutEdgeNotCutEdgeHelper"] = typeof(CAM.Toolpaths.CutEdgeNotCutEdgeHelper),
            ["SteelsCAM.CadCam.CutEdgeNotCutEdgeInfo"] = typeof(CAM.Toolpaths.CutEdgeNotCutEdgeInfo),
            ["SteelsCAM.CadCam.CuttingTool"] = typeof(CAM.Lead.CuttingTool),
            ["SteelsCAM.CadCam.CuttingToolParameter"] = typeof(CAM.Lead.CuttingToolParameter),
            ["SteelsCAM.CadCam.DiameterDimensionParameter"] = typeof(Shared.Core.DiameterDimensionParameter),
            ["SteelsCAM.CadCam.DiameterDimensionTool"] = typeof(Shared.Core.DiameterDimensionTool),
            ["SteelsCAM.CadCam.DimensionOwnerDetail"] = typeof(Shared.Core.DimensionOwnerDetail),
            ["SteelsCAM.CadCam.DimensionParameter"] = typeof(Shared.Core.DimensionParameter),
            ["SteelsCAM.CadCam.DimensionParameterV7"] = typeof(Shared.Core.CompositeDimensionParameter),
            ["SteelsCAM.CadCam.DimensionTool"] = typeof(Shared.Core.DimensionTool),
            ["SteelsCAM.CadCam.DimensionToolV7"] = typeof(Shared.Core.CompositeDimensionTool),
            ["SteelsCAM.CadCam.DistanceInputParam"] = typeof(Shared.Core.DistanceInputParam),
            ["SteelsCAM.CadCam.DrawingDialogs.Base.PropertyInputRule"] = typeof(Shared.DrawingDialogs.Base.PropertyInputRule),
            ["SteelsCAM.CadCam.DrawingDialogs.BevelScopePreview"] = typeof(CAM.DrawingDialogs.BevelScopePreview),
            ["SteelsCAM.CadCam.DrawingDialogs.OperationType"] = typeof(Shared.DrawingDialogs.OperationType),
            ["SteelsCAM.CadCam.DrawingDialogs.PropertyInputGrid"] = typeof(Shared.DrawingDialogs.PropertyInputGrid),
            ["SteelsCAM.CadCam.DrawingLayer"] = typeof(Shared.Core.DrawingLayer),
            ["SteelsCAM.CadCam.DxfColor"] = typeof(Shared.ImportExport.DxfColor),
            ["SteelsCAM.CadCam.DxfLinePattern"] = typeof(Shared.ImportExport.DxfLinePattern),
            ["SteelsCAM.CadCam.Edge"] = typeof(Shared.Core.Edge),
            ["SteelsCAM.CadCam.EllipseParameter"] = typeof(Shared.Core.EllipseParameter),
            ["SteelsCAM.CadCam.EllipseTool"] = typeof(Shared.Core.EllipseTool),
            ["SteelsCAM.CadCam.ErrorParameterV7"] = typeof(Shared.Core.ContourErrorParameter),
            ["SteelsCAM.CadCam.ErrorToolType"] = typeof(Shared.Core.ErrorToolType),
            ["SteelsCAM.CadCam.ErrorToolV7"] = typeof(Shared.Core.ContourErrorTool),
            ["SteelsCAM.CadCam.GuideParameter"] = typeof(Shared.Core.GuideParameter),
            ["SteelsCAM.CadCam.GuideTool"] = typeof(Shared.Core.GuideTool),
            ["SteelsCAM.CadCam.HitUtil"] = typeof(Shared.Core.HitUtil),
            ["SteelsCAM.CadCam.HorizontalDimensionParameter"] = typeof(Shared.Core.HorizontalDimensionParameter),
            ["SteelsCAM.CadCam.HorizontalDimensionTool"] = typeof(Shared.Core.HorizontalDimensionTool),
            ["SteelsCAM.CadCam.IBevel"] = typeof(CAM.Bevel.IBevel),
            ["SteelsCAM.CadCam.ICanvas"] = typeof(Shared.Core.ICanvas),
            ["SteelsCAM.CadCam.ICanvasLayer"] = typeof(Shared.Core.ICanvasLayer),
            ["SteelsCAM.CadCam.ICanvasOwner"] = typeof(Shared.Core.ICanvasOwner),
            ["SteelsCAM.CadCam.IDrawObject"] = typeof(Shared.Core.IDrawObject),
            ["SteelsCAM.CadCam.ILayerFactory"] = typeof(Shared.Core.ILayerFactory),
            ["SteelsCAM.CadCam.IShapeParameter"] = typeof(Shared.Core.IShapeParameter),
            ["SteelsCAM.CadCam.ISnapPoint"] = typeof(Shared.Core.ISnapPoint),
            ["SteelsCAM.CadCam.IStaticObject"] = typeof(Shared.Core.IStaticObject),
            ["SteelsCAM.CadCam.ITempCamLayerGeometry"] = typeof(CAM.Rendering.ITempCamLayerGeometry),
            ["SteelsCAM.CadCam.ImageParameter"] = typeof(Shared.Core.ImageParameter),
            ["SteelsCAM.CadCam.ImageTool"] = typeof(Shared.Core.ImageTool),
            ["SteelsCAM.CadCam.InsertParameter"] = typeof(Shared.Core.InsertParameter),
            ["SteelsCAM.CadCam.Interfaces.IRevertConnectionType"] = typeof(Shared.Interfaces.IRevertConnectionType),
            ["SteelsCAM.CadCam.Interfaces.IShapeMovement"] = typeof(Shared.Interfaces.IShapeMovement),
            ["SteelsCAM.CadCam.Interfaces.RevertConnectionTypes"] = typeof(Shared.Interfaces.RevertConnectionTypes),
            ["SteelsCAM.CadCam.IntersectionDetectionHelper"] = typeof(Shared.Core.IntersectionDetectionHelper),
            ["SteelsCAM.CadCam.IntersectionHelper"] = typeof(Shared.Core.IntersectionHelper),
            ["SteelsCAM.CadCam.JoinTool"] = typeof(Shared.Core.JoinTool),
            ["SteelsCAM.CadCam.JointToolParameter"] = typeof(Shared.Core.JointToolParameter),
            ["SteelsCAM.CadCam.LWBoundingBox"] = typeof(Shared.Core.LWBoundingBox),
            ["SteelsCAM.CadCam.LeadSettings"] = typeof(CAM.Lead.LeadSettings),
            ["SteelsCAM.CadCam.LegacyDrawingFont"] = typeof(Shared.ImportExport.LegacyDrawingFont),
            ["SteelsCAM.CadCam.LightCurveParameter"] = typeof(Shared.Core.LightCurveParameter),
            ["SteelsCAM.CadCam.LightLineParameter"] = typeof(Shared.Core.LightLineParameter),
            ["SteelsCAM.CadCam.LineParameter"] = typeof(Shared.Core.LineParameter),
            ["SteelsCAM.CadCam.LineTool"] = typeof(Shared.Core.LineTool),
            ["SteelsCAM.CadCam.Location"] = typeof(Shared.Core.Location),
            ["SteelsCAM.CadCam.LoopSetting"] = typeof(CAM.Lead.LoopSetting),
            ["SteelsCAM.CadCam.MTextParameter"] = typeof(Shared.Core.MTextParameter),
            ["SteelsCAM.CadCam.MTextTool"] = typeof(Shared.Core.MTextTool),
            ["SteelsCAM.CadCam.MarkigOptionSettingValue"] = typeof(Shared.Core.MarkigOptionSettingValue),
            ["SteelsCAM.CadCam.MarkingOptions"] = typeof(Shared.Core.MarkingOptions),
            ["SteelsCAM.CadCam.Mode"] = typeof(Shared.Core.Mode),
            ["SteelsCAM.CadCam.NestedList`1"] = typeof(CAM.Nesting.NestedList<>),
            ["SteelsCAM.CadCam.NestingShape"] = typeof(CAM.Nesting.NestingShape),
            ["SteelsCAM.CadCam.OffsetShapeCadParam"] = typeof(Shared.Core.OffsetShapeCadParam),
            ["SteelsCAM.CadCam.OperationInfo"] = typeof(Shared.Core.OperationInfo),
            ["SteelsCAM.CadCam.OvalParameter"] = typeof(Shared.Core.OvalParameter),
            ["SteelsCAM.CadCam.OvalTool"] = typeof(Shared.Core.OvalTool),
            ["SteelsCAM.CadCam.PointParameter"] = typeof(Shared.Core.PointParameter),
            ["SteelsCAM.CadCam.PointTool"] = typeof(Shared.Core.PointTool),
            ["SteelsCAM.CadCam.PolyLineParameter"] = typeof(Shared.Core.PolyLineParameter),
            ["SteelsCAM.CadCam.PolyLineTool"] = typeof(Shared.Core.PolyLineTool),
            ["SteelsCAM.CadCam.PolygonParameter"] = typeof(Shared.Core.PolygonParameter),
            ["SteelsCAM.CadCam.PolygonTool"] = typeof(Shared.Core.PolygonTool),
            ["SteelsCAM.CadCam.ProductionRole"] = typeof(Shared.Core.ProductionRole),
            ["SteelsCAM.CadCam.ProgramMotionKind"] = typeof(CAM.ImportExport.ProgramMotionKind),
            ["SteelsCAM.CadCam.RadiusDimensionParameter"] = typeof(Shared.Core.RadiusDimensionParameter),
            ["SteelsCAM.CadCam.RadiusDimensionTool"] = typeof(Shared.Core.RadiusDimensionTool),
            ["SteelsCAM.CadCam.RadiusSlotParameter"] = typeof(Shared.Core.RadiusSlotParameter),
            ["SteelsCAM.CadCam.RectangleParameter"] = typeof(Shared.Core.RectangleParameter),
            ["SteelsCAM.CadCam.RectangleTool"] = typeof(Shared.Core.RectangleTool),
            ["SteelsCAM.CadCam.RemnantHelper"] = typeof(CAM.Remnants.RemnantHelper),
            ["SteelsCAM.CadCam.RemnantParameter"] = typeof(CAM.Remnants.RemnantParameter),
            ["SteelsCAM.CadCam.RemnantTextInputParam"] = typeof(CAM.Remnants.RemnantTextInputParam),
            ["SteelsCAM.CadCam.RemnantTextMarkInfo"] = typeof(CAM.Remnants.RemnantTextMarkInfo),
            ["SteelsCAM.CadCam.RemnantTool"] = typeof(CAM.Remnants.RemnantTool),
            ["SteelsCAM.CadCam.Rendering.IBusyIndicator"] = typeof(Shared.Rendering.IBusyIndicator),
            ["SteelsCAM.CadCam.RoundCornerLinesInputValues"] = typeof(Shared.Core.RoundCornerLinesInputValues),
            ["SteelsCAM.CadCam.ScaleInputParam"] = typeof(Shared.Core.ScaleInputParam),
            ["SteelsCAM.CadCam.ShapeHelpers.OffsetCAD"] = typeof(Shared.ShapeHelpers.OffsetCAD),
            ["SteelsCAM.CadCam.ShapeHelpers.OffsetHelper"] = typeof(Shared.ShapeHelpers.OffsetHelper),
            ["SteelsCAM.CadCam.ShapeHelpers.ShapeHelper"] = typeof(Shared.ShapeHelpers.ShapeHelper),
            ["SteelsCAM.CadCam.ShapeHelpers.ShapeHelperEnums"] = typeof(Shared.ShapeHelpers.ShapeHelperEnums),
            ["SteelsCAM.CadCam.ShapeHelpers.ShapeHelperExtended"] = typeof(Shared.ShapeHelpers.ShapeHelperExtended),
            ["SteelsCAM.CadCam.ShapeIntersectionHelperExtended"] = typeof(Shared.Core.ShapeIntersectionHelperExtended),
            ["SteelsCAM.CadCam.ShapeIntersectionRemovalHelper"] = typeof(Shared.Core.ShapeIntersectionRemovalHelper),
            ["SteelsCAM.CadCam.Shapes.DataClasses.ConnectPartData.ConnectionData"] = typeof(CAM.Connections.ConnectionData),
            ["SteelsCAM.CadCam.Shapes.DataClasses.ConnectPartData.ConnectionDataContainer"] = typeof(CAM.Connections.ConnectionDataContainer),
            ["SteelsCAM.CadCam.Shapes.DataClasses.ConnectPartData.Meet"] = typeof(CAM.Connections.Meet),
            ["SteelsCAM.CadCam.Shapes.DataClasses.ConnectPartData.Merge"] = typeof(CAM.Connections.Merge),
            ["SteelsCAM.CadCam.Shapes.DataClasses.ConnectPartData.ShapeData"] = typeof(CAM.Connections.ShapeData),
            ["SteelsCAM.CadCam.Shared.Commands.OpenFileCommand+eFileType"] = typeof(Shared.Commands.OpenFileCommand.EFileType),
            ["SteelsCAM.CadCam.SheetMargins"] = typeof(CAM.Sheets.SheetMargins),
            ["SteelsCAM.CadCam.SheetStockDetails"] = typeof(CAM.Sheets.SheetStockDetails),
            ["SteelsCAM.CadCam.SnapPointSettings"] = typeof(Shared.Core.SnapPointSettings),
            ["SteelsCAM.CadCam.SplineParameter"] = typeof(Shared.Core.SplineParameter),
            ["SteelsCAM.CadCam.SplineTool"] = typeof(Shared.Core.SplineTool),
            ["SteelsCAM.CadCam.StandardPartLibHelper"] = typeof(Shared.Core.StandardPartLibHelper),
            ["SteelsCAM.CadCam.StepLinesInputValues"] = typeof(Shared.Core.StepLinesInputValues),
            ["SteelsCAM.CadCam.TextMarkParameters"] = typeof(Shared.Core.TextMarkParameters),
            ["SteelsCAM.CadCam.TextMarkTool"] = typeof(Shared.Core.TextMarkTool),
            ["SteelsCAM.CadCam.TextParameter"] = typeof(Shared.Core.TextParameter),
            ["SteelsCAM.CadCam.TextTool"] = typeof(Shared.Core.TextTool),
            ["SteelsCAM.CadCam.TrackArcTool"] = typeof(Shared.Core.TrackArcTool),
            ["SteelsCAM.CadCam.TrackLineTool"] = typeof(Shared.Core.TrackLineTool),
            ["SteelsCAM.CadCam.UndoRedo.IUndoRedoBase"] = typeof(Shared.UndoRedo.IUndoRedoBase),
            ["SteelsCAM.CadCam.UndoRedo.IUndoRedoLeadBase"] = typeof(Shared.UndoRedo.IUndoRedoLeadBase),
            ["SteelsCAM.CadCam.UndoRedo.ParameterePair"] = typeof(Shared.UndoRedo.ParameterePair),
            ["SteelsCAM.CadCam.UndoRedo.UnDoRedoTextMarkAdd"] = typeof(Shared.UndoRedo.UnDoRedoTextMarkAdd),
            ["SteelsCAM.CadCam.UndoRedo.UnDoRedoTextMarkRemove"] = typeof(Shared.UndoRedo.UnDoRedoTextMarkRemove),
            ["SteelsCAM.CadCam.UndoRedo.UndoRedoAdd"] = typeof(Shared.UndoRedo.UndoRedoAdd),
            ["SteelsCAM.CadCam.UndoRedo.UndoRedoAddDimension"] = typeof(Shared.UndoRedo.UndoRedoAddDimension),
            ["SteelsCAM.CadCam.UndoRedo.UndoRedoAddErrorTool"] = typeof(Shared.UndoRedo.UndoRedoAddErrorTool),
            ["SteelsCAM.CadCam.UndoRedo.UndoRedoAddImage"] = typeof(Shared.UndoRedo.UndoRedoAddImage),
            ["SteelsCAM.CadCam.UndoRedo.UndoRedoAddMarkingOption"] = typeof(Shared.UndoRedo.UndoRedoAddMarkingOption),
            ["SteelsCAM.CadCam.UndoRedo.UndoRedoAddParts"] = typeof(Shared.UndoRedo.UndoRedoAddParts),
            ["SteelsCAM.CadCam.UndoRedo.UndoRedoBevelOffset"] = typeof(Shared.UndoRedo.UndoRedoBevelOffset),
            ["SteelsCAM.CadCam.UndoRedo.UndoRedoBevelOffsetExtended"] = typeof(Shared.UndoRedo.UndoRedoBevelOffsetExtended),
            ["SteelsCAM.CadCam.UndoRedo.UndoRedoBuffer"] = typeof(Shared.UndoRedo.UndoRedoBuffer),
            ["SteelsCAM.CadCam.UndoRedo.UndoRedoBunch"] = typeof(Shared.UndoRedo.UndoRedoBunch),
            ["SteelsCAM.CadCam.UndoRedo.UndoRedoCommonCut"] = typeof(Shared.UndoRedo.UndoRedoCommonCut),
            ["SteelsCAM.CadCam.UndoRedo.UndoRedoCutEdgeNotCutEdge"] = typeof(Shared.UndoRedo.UndoRedoCutEdgeNotCutEdge),
            ["SteelsCAM.CadCam.UndoRedo.UndoRedoDrawingPropertyEdit"] = typeof(Shared.UndoRedo.UndoRedoDrawingPropertyEdit),
            ["SteelsCAM.CadCam.UndoRedo.UndoRedoLeadAdd"] = typeof(Shared.UndoRedo.UndoRedoLeadAdd),
            ["SteelsCAM.CadCam.UndoRedo.UndoRedoLeadPoint"] = typeof(Shared.UndoRedo.UndoRedoLeadPoint),
            ["SteelsCAM.CadCam.UndoRedo.UndoRedoLeadRemove"] = typeof(Shared.UndoRedo.UndoRedoLeadRemove),
            ["SteelsCAM.CadCam.UndoRedo.UndoRedoLeadUpdate"] = typeof(Shared.UndoRedo.UndoRedoLeadUpdate),
            ["SteelsCAM.CadCam.UndoRedo.UndoRedoMicroJoint"] = typeof(Shared.UndoRedo.UndoRedoMicroJoint),
            ["SteelsCAM.CadCam.UndoRedo.UndoRedoMirror"] = typeof(Shared.UndoRedo.UndoRedoMirror),
            ["SteelsCAM.CadCam.UndoRedo.UndoRedoMove"] = typeof(Shared.UndoRedo.UndoRedoMove),
            ["SteelsCAM.CadCam.UndoRedo.UndoRedoMoveCompositeDimension"] = typeof(Shared.UndoRedo.UndoRedoMoveCompositeDimension),
            ["SteelsCAM.CadCam.UndoRedo.UndoRedoMoveDimensionSingle"] = typeof(Shared.UndoRedo.UndoRedoMoveDimensionSingle),
            ["SteelsCAM.CadCam.UndoRedo.UndoRedoMoveDimensionV7"] = typeof(Shared.UndoRedo.UndoRedoMoveCompositeDimension),
            ["SteelsCAM.CadCam.UndoRedo.UndoRedoMoveSingle"] = typeof(Shared.UndoRedo.UndoRedoMoveSingle),
            ["SteelsCAM.CadCam.UndoRedo.UndoRedoNodeMove"] = typeof(Shared.UndoRedo.UndoRedoNodeMove),
            ["SteelsCAM.CadCam.UndoRedo.UndoRedoNodeMoveMultiple"] = typeof(Shared.UndoRedo.UndoRedoNodeMoveMultiple),
            ["SteelsCAM.CadCam.UndoRedo.UndoRedoOperationMode"] = typeof(Shared.UndoRedo.UndoRedoOperationMode),
            ["SteelsCAM.CadCam.UndoRedo.UndoRedoPartConnection"] = typeof(Shared.UndoRedo.UndoRedoPartConnection),
            ["SteelsCAM.CadCam.UndoRedo.UndoRedoPartConnectionAutomatically"] = typeof(Shared.UndoRedo.UndoRedoPartConnectionAutomatically),
            ["SteelsCAM.CadCam.UndoRedo.UndoRedoPartConnectionData"] = typeof(Shared.UndoRedo.UndoRedoPartConnectionData),
            ["SteelsCAM.CadCam.UndoRedo.UndoRedoPropertyEdit"] = typeof(Shared.UndoRedo.UndoRedoPropertyEdit),
            ["SteelsCAM.CadCam.UndoRedo.UndoRedoPropertyEditV2"] = typeof(Shared.UndoRedo.UndoRedoDrawingPropertyEdit),
            ["SteelsCAM.CadCam.UndoRedo.UndoRedoRemnantAdd"] = typeof(Shared.UndoRedo.UndoRedoRemnantAdd),
            ["SteelsCAM.CadCam.UndoRedo.UndoRedoRemnantRemove"] = typeof(Shared.UndoRedo.UndoRedoRemnantRemove),
            ["SteelsCAM.CadCam.UndoRedo.UndoRedoRemove"] = typeof(Shared.UndoRedo.UndoRedoRemove),
            ["SteelsCAM.CadCam.UndoRedo.UndoRedoRemoveDimension"] = typeof(Shared.UndoRedo.UndoRedoRemoveDimension),
            ["SteelsCAM.CadCam.UndoRedo.UndoRedoRemoveErrorTool"] = typeof(Shared.UndoRedo.UndoRedoRemoveErrorTool),
            ["SteelsCAM.CadCam.UndoRedo.UndoRedoRemoveImage"] = typeof(Shared.UndoRedo.UndoRedoRemoveImage),
            ["SteelsCAM.CadCam.UndoRedo.UndoRedoRemoveMarkingOption"] = typeof(Shared.UndoRedo.UndoRedoRemoveMarkingOption),
            ["SteelsCAM.CadCam.UndoRedo.UndoRedoRotate"] = typeof(Shared.UndoRedo.UndoRedoRotate),
            ["SteelsCAM.CadCam.UndoRedo.UndoRedoRotateCAD"] = typeof(Shared.UndoRedo.UndoRedoRotateCAD),
            ["SteelsCAM.CadCam.UndoRedo.UndoRedoRotateCompositeDimension"] = typeof(Shared.UndoRedo.UndoRedoRotateCompositeDimension),
            ["SteelsCAM.CadCam.UndoRedo.UndoRedoRotateDimensionSingle"] = typeof(Shared.UndoRedo.UndoRedoRotateDimensionSingle),
            ["SteelsCAM.CadCam.UndoRedo.UndoRedoRotateDimensionV7"] = typeof(Shared.UndoRedo.UndoRedoRotateCompositeDimension),
            ["SteelsCAM.CadCam.UndoRedo.UndoRedoRotateImageSingle"] = typeof(Shared.UndoRedo.UndoRedoRotateImageSingle),
            ["SteelsCAM.CadCam.UndoRedo.UndoRedoRotateSingle"] = typeof(Shared.UndoRedo.UndoRedoRotateSingle),
            ["SteelsCAM.CadCam.UndoRedo.UndoRedoShapeModify"] = typeof(Shared.UndoRedo.UndoRedoShapeModify),
            ["SteelsCAM.CadCam.UndoRedo.UndoRedoSheetMargin"] = typeof(Shared.UndoRedo.UndoRedoSheetMargin),
            ["SteelsCAM.CadCam.UndoRedo.UndoRedoWholeSheet"] = typeof(Shared.UndoRedo.UndoRedoWholeSheet),
            ["SteelsCAM.CadCam.UnitPoint"] = typeof(Shared.Core.UnitPoint),
            ["SteelsCAM.CadCam.UsedPortionTool"] = typeof(CAM.Sheets.UsedPortionTool),
            ["SteelsCAM.CadCam.VerticalDimensionParameter"] = typeof(Shared.Core.VerticalDimensionParameter),
            ["SteelsCAM.CadCam.VerticalDimensionTool"] = typeof(Shared.Core.VerticalDimensionTool),
            ["SteelsCAM.DrawingGeometry.PointF"] = typeof(Shared.Graphics.Geometry.PointF),
            ["SteelsCAM.DrawingGeometry.RectangleF"] = typeof(Shared.Graphics.Geometry.RectangleF),
            ["SteelsCAM.DrawingGeometry.RectangleLight"] = typeof(Shared.Graphics.Geometry.RectangleLight),
            ["SteelsCAM.DrawingGeometry.SizeF"] = typeof(Shared.Graphics.Geometry.SizeF)
        };

        [GeneratedRegex(@"SteelsCAM(\.\w+)+(`\d+)?")]
        private static partial Regex TypeName();

        [GeneratedRegex(@"CommonEnums\+e(?=[A-Z])")]
        private static partial Regex LegacyEnumName();

        public override Type BindToType(string assemblyName, string typeName)
        {
            if (new AssemblyName(assemblyName).Name is "System.Drawing" or "System.Drawing.Common")
            {
                return typeName switch
                {
                    "System.Drawing.Font" => typeof(LegacyDrawingFont),
                    "System.Drawing.FontStyle" => typeof(CadFontStyle),
                    "System.Drawing.GraphicsUnit" => typeof(LegacyDrawingFont.Unit),
                    // Null asks the formatter to use its default binding. The base
                    // signature is annotated as non-null, so it has to be forced.
                    _ => null!
                };
            }
            if (RenamedTypes.TryGetValue(typeName, out Type? replacement))
            {
                return replacement;
            }

            // Generic arguments and arrays carry further type names inside this one.
            string updated = TypeName().Replace(typeName, match =>
                RenamedTypes.TryGetValue(match.Value, out Type? current) ? current.FullName! : match.Value);
            // Enumerations nested in CommonEnums used to start with a lower case "e".
            updated = LegacyEnumName().Replace(updated, "CommonEnums+E");

            return updated == typeName ? null! : Type.GetType($"{updated}, {assemblyName}", throwOnError: false)!;
        }
    }

    [Serializable]
    internal sealed class LegacyDrawingFont : ISerializable
    {
        internal enum Unit { World, Display, Pixel, Point, Inch, Document, Millimeter }

        internal CadFont Font { get; }
        private readonly Unit unit;

        private LegacyDrawingFont(SerializationInfo info, StreamingContext context)
        {
            object? styleValue = info.GetValue("Style", typeof(CadFontStyle));
            if (styleValue is not CadFontStyle style || info.GetValue("Unit", typeof(Unit)) is not Unit fontUnit)
            {
                throw new SerializationException();
            }

            Font = new CadFont(info.GetString("Name"), info.GetSingle("Size"), style);
            unit = fontUnit;
        }

        public void GetObjectData(SerializationInfo info, StreamingContext context)
        {
            info.AddValue("Name", Font.FamilyName);
            info.AddValue("Size", Font.Size);
            info.AddValue("Style", Font.Style);
            info.AddValue("Unit", unit);
        }
    }
}
