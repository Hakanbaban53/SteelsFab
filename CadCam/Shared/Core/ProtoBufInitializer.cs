using SteelsFab.CadCam.CAM.Connections;
using SteelsFab.CadCam.CAM.Lead;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.CAM.Remnants;
using SteelsFab.CadCam.CAM.Sheets;
using SteelsFab.CadCam.Shared.ImportExport;
using SteelsFab.CadCam.Shared.Interfaces;
using SteelsFab.CadCam.Shared.UndoRedo;
using System.Drawing;
using SteelsFab.CadCam.CAM.UndoRedo;
using ProtoBuf.Meta;

namespace SteelsFab.CadCam.Shared.Core
{
    internal static class ProtoBufInitializer
    {
        private static readonly object Sync = new();
        private static bool initialized;

        public static void Init()
        {
            lock (Sync)
            {
                if (initialized)
                {
                    return;
                }

                InitializeCore();
                initialized = true;
            }
        }

        private static void InitializeCore()
        {
            RuntimeTypeModel runtimeTypeModel = RuntimeTypeModel.Default;
            NativeDrawingModel.RegisterSheetSize(runtimeTypeModel);
            _ = runtimeTypeModel.Add(typeof(ColorSurrogate), applyDefaultBehaviour: true);
            runtimeTypeModel.Add(typeof(Color), applyDefaultBehaviour: true).SetSurrogate(typeof(ColorSurrogate));
            NativeDrawingModel.RegisterGeometry(runtimeTypeModel);
            MetaType metaType = runtimeTypeModel.Add<CompositeDimensionParameter>().AddSubType(201, runtimeTypeModel.Add<AlignDimensionParameter>().Type).AddSubType(202, runtimeTypeModel.Add<AngularDimensionParameter>().Type)
                .AddSubType(203, runtimeTypeModel.Add<DiameterDimensionParameter>().Type)
                .AddSubType(204, runtimeTypeModel.Add<HorizontalDimensionParameter>().Type)
                .AddSubType(205, runtimeTypeModel.Add<RadiusDimensionParameter>().Type)
                .AddSubType(206, runtimeTypeModel.Add<VerticalDimensionParameter>().Type);
            _ = runtimeTypeModel.Add<IShapeParameter>().AddSubType(206, runtimeTypeModel.Add<CurveParameter>().Type)
                .AddSubType(207, runtimeTypeModel.Add<CuttingToolParameter>().Type)
                .AddSubType(208, runtimeTypeModel.Add<DimensionParameter>().Type)
                .AddSubType(210, runtimeTypeModel.Add<GuideParameter>().Type)
                .AddSubType(212, runtimeTypeModel.Add<LightCurveParameter>().Type)
                .AddSubType(213, runtimeTypeModel.Add<LightLineParameter>().Type)
                .AddSubType(216, runtimeTypeModel.Add<MTextParameter>().Type)
                .AddSubType(217, runtimeTypeModel.Add<OvalParameter>().Type)
                .AddSubType(218, runtimeTypeModel.Add<PolygonParameter>().Type)
                .AddSubType(221, runtimeTypeModel.Add<RemnantParameter>().Type)
                .AddSubType(222, runtimeTypeModel.Add<SplineParameter>().Type)
                .AddSubType(223, runtimeTypeModel.Add<TextParameter>().Type)
                .AddSubType(224, metaType.Type)
                .AddSubType(225, runtimeTypeModel.Add<RadiusSlotParameter>().Type)
                .AddSubType(226, runtimeTypeModel.Add<ImageParameter>().Type);
            MetaType otherMetaType = runtimeTypeModel.Add<IDrawObject>();
            _ = runtimeTypeModel.Add<CAMShapeTool>().AddSubType(201, runtimeTypeModel.Add<UsedPortionTool>().Type);
            MetaType secondMetaType = runtimeTypeModel.Add<CompositeDimensionTool>().AddSubType(201, runtimeTypeModel.Add<AlignDimensionTool>().Type).AddSubType(202, runtimeTypeModel.Add<AngularDimensionTool>().Type)
                .AddSubType(203, runtimeTypeModel.Add<DiameterDimensionTool>().Type)
                .AddSubType(204, runtimeTypeModel.Add<HorizontalDimensionTool>().Type)
                .AddSubType(205, runtimeTypeModel.Add<RadiusDimensionTool>().Type)
                .AddSubType(206, runtimeTypeModel.Add<VerticalDimensionTool>().Type);
            _ = otherMetaType.AddSubType(205, runtimeTypeModel.Add<CurveTool>().Type)
                .AddSubType(206, runtimeTypeModel.Add<CuttingTool>().Type)
                .AddSubType(207, runtimeTypeModel.Add<DimensionTool>().Type)
                .AddSubType(209, runtimeTypeModel.Add<GuideTool>().Type)
                .AddSubType(211, runtimeTypeModel.Add<LineToolExtended>().Type)
                .AddSubType(212, runtimeTypeModel.Add<MTextTool>().Type)
                .AddSubType(213, runtimeTypeModel.Add<PolygonTool>().Type)
                .AddSubType(216, runtimeTypeModel.Add<RemnantTool>().Type)
                .AddSubType(217, runtimeTypeModel.Add<SplineTool>().Type)
                .AddSubType(218, runtimeTypeModel.Add<TextTool>().Type)
                .AddSubType(219, secondMetaType.Type)
                .AddSubType(221, runtimeTypeModel.Add<ImageTool>().Type)
                .AddSubType(222, runtimeTypeModel.Add<OvalTool>().Type);
            NativeDrawingModel.RegisterParts(runtimeTypeModel);
            NativeDrawingModel.RegisterSheetHistory(runtimeTypeModel);
            NativeDrawingModel.RegisterToolpaths(runtimeTypeModel);
            MetaType thirdMetaType = runtimeTypeModel.Add<IUndoRedoLeadBase>().AddSubType(201, runtimeTypeModel.Add<UndoRedoLeadAdd>().Type).AddSubType(202, runtimeTypeModel.Add<UndoRedoLeadRemove>().Type)
                .AddSubType(203, runtimeTypeModel.Add<UndoRedoLeadUpdate>().Type)
                .AddSubType(204, runtimeTypeModel.Add<UndoRedoRemnantAdd>().Type)
                .AddSubType(205, runtimeTypeModel.Add<UndoRedoRemnantRemove>().Type);
            _ = runtimeTypeModel.Add<IUndoRedoBase>().AddSubType(201, thirdMetaType.Type)
                .AddSubType(203, runtimeTypeModel.Add<UndoRedoBevelOffset>().Type)
                .AddSubType(204, runtimeTypeModel.Add<UndoRedoBevelContourOffset>().Type)
                .AddSubType(207, runtimeTypeModel.Add<UndoRedoCommonCut>().Type)
                .AddSubType(208, runtimeTypeModel.Add<UndoRedoCutEdgeNotCutEdge>().Type)
                .AddSubType(209, runtimeTypeModel.Add<UndoRedoMicroJoint>().Type)
                .AddSubType(210, runtimeTypeModel.Add<UndoRedoMirror>().Type)
                .AddSubType(213, runtimeTypeModel.Add<UndoRedoNodeMove>().Type)
                .AddSubType(214, runtimeTypeModel.Add<UndoRedoOperationMode>().Type)
                .AddSubType(215, runtimeTypeModel.Add<UndoRedoPartConnection>().Type)
                .AddSubType(216, runtimeTypeModel.Add<UndoRedoPartConnectionAutomatically>().Type)
                .AddSubType(217, runtimeTypeModel.Add<UndoRedoPropertyEdit>().Type)
                .AddSubType(218, runtimeTypeModel.Add<UndoRedoRemove>().Type)
                .AddSubType(219, runtimeTypeModel.Add<UndoRedoRotate>().Type)
                .AddSubType(220, runtimeTypeModel.Add<UndoRedoRotateSingle>().Type)
                .AddSubType(221, runtimeTypeModel.Add<UndoRedoShapeModify>().Type)
                .AddSubType(223, runtimeTypeModel.Add<UndoRedoAddErrorTool>().Type)
                .AddSubType(224, runtimeTypeModel.Add<UndoRedoAddDimension>().Type)
                .AddSubType(225, runtimeTypeModel.Add<UndoRedoAddImage>().Type)
                .AddSubType(226, runtimeTypeModel.Add<UndoRedoMoveDimensionSingle>().Type)
                .AddSubType(227, runtimeTypeModel.Add<UndoRedoMoveCompositeDimension>().Type)
                .AddSubType(228, runtimeTypeModel.Add<UndoRedoRemoveDimension>().Type)
                .AddSubType(229, runtimeTypeModel.Add<UndoRedoRemoveErrorTool>().Type)
                .AddSubType(230, runtimeTypeModel.Add<UndoRedoRemoveImage>().Type)
                .AddSubType(231, runtimeTypeModel.Add<UndoRedoRotateCAD>().Type)
                .AddSubType(232, runtimeTypeModel.Add<UndoRedoRotateDimensionSingle>().Type)
                .AddSubType(233, runtimeTypeModel.Add<UndoRedoRotateCompositeDimension>().Type)
                .AddSubType(234, runtimeTypeModel.Add<UndoRedoRotateImageSingle>().Type)
                .AddSubType(235, runtimeTypeModel.Add<UndoRedoWholeSheet>().Type)
                .AddSubType(236, runtimeTypeModel.Add<UndoRedoAddMarkingOption>().Type)
                .AddSubType(237, runtimeTypeModel.Add<UndoRedoRemoveMarkingOption>().Type)
                .AddSubType(238, runtimeTypeModel.Add<UndoRedoTextMarkAdd>().Type)
                .AddSubType(239, runtimeTypeModel.Add<UndoRedoTextMark>().Type)
                .AddSubType(240, runtimeTypeModel.Add<UndoRedoTextMarkRemove>().Type);
            _ = runtimeTypeModel.Add<IRevertConnectionType>().AddSubType(238, runtimeTypeModel.Add<Meet>().Type).AddSubType(239, runtimeTypeModel.Add<Merge>().Type);
        }
    }
}
