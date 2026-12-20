using System.Drawing;
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.Interfaces;
using SteelsCAM.CadCam.Shapes.DataClasses.ConnectPartData;
using SteelsCAM.CadCam.UndoRedo;
using ProtoBuf.Meta;

namespace SteelsCAM.CadCam
{
    public static class ProtoBufInitializer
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
            MetaType metaType2 = runtimeTypeModel.Add<IDrawObject>();
            _ = runtimeTypeModel.Add<CAMShapeTool>().AddSubType(201, runtimeTypeModel.Add<UsedPortionTool>().Type);
            MetaType metaType7 = runtimeTypeModel.Add<CompositeDimensionTool>().AddSubType(201, runtimeTypeModel.Add<AlignDimensionTool>().Type).AddSubType(202, runtimeTypeModel.Add<AngularDimensionTool>().Type)
                .AddSubType(203, runtimeTypeModel.Add<DiameterDimensionTool>().Type)
                .AddSubType(204, runtimeTypeModel.Add<HorizontalDimensionTool>().Type)
                .AddSubType(205, runtimeTypeModel.Add<RadiusDimensionTool>().Type)
                .AddSubType(206, runtimeTypeModel.Add<VerticalDimensionTool>().Type);
            _ = metaType2.AddSubType(205, runtimeTypeModel.Add<CurveTool>().Type)
                .AddSubType(206, runtimeTypeModel.Add<CuttingTool>().Type)
                .AddSubType(207, runtimeTypeModel.Add<DimensionTool>().Type)
                .AddSubType(209, runtimeTypeModel.Add<GuideTool>().Type)
                .AddSubType(211, runtimeTypeModel.Add<LineToolExtended>().Type)
                .AddSubType(212, runtimeTypeModel.Add<MTextTool>().Type)
                .AddSubType(213, runtimeTypeModel.Add<PolygonTool>().Type)
                .AddSubType(216, runtimeTypeModel.Add<RemnantTool>().Type)
                .AddSubType(217, runtimeTypeModel.Add<SplineTool>().Type)
                .AddSubType(218, runtimeTypeModel.Add<TextTool>().Type)
                .AddSubType(219, metaType7.Type)
                .AddSubType(221, runtimeTypeModel.Add<ImageTool>().Type)
                .AddSubType(222, runtimeTypeModel.Add<OvalTool>().Type);
            NativeDrawingModel.RegisterParts(runtimeTypeModel);
            NativeDrawingModel.RegisterSheetHistory(runtimeTypeModel);
            MetaType metaType10 = runtimeTypeModel.Add<LeadPoint>();
            MetaType metaType11 = runtimeTypeModel.Add<CloseShapeLeadPoint>().AddSubType(201, runtimeTypeModel.Add<InnerCloseShapeLeadPoint>().Type).AddSubType(202, runtimeTypeModel.Add<OuterCloseShapeLeadPoint>().Type);
            MetaType metaType12 = runtimeTypeModel.Add<CommonCutLeadPoint>().AddSubType(201, runtimeTypeModel.Add<AutoCommonCutLeadPoint>().Type).AddSubType(202, runtimeTypeModel.Add<ManualCommonCutLeadPoint>().Type);
            MetaType metaType13 = runtimeTypeModel.Add<OpenShapeLeadPoint>().AddSubType(201, runtimeTypeModel.Add<GroupedCommonCutLeadPoint>().Type);
            MetaType metaType14 = runtimeTypeModel.Add<MarkingShapeLeadPoint>().AddSubType(201, metaType13.Type);
            _ = metaType10.AddSubType(201, runtimeTypeModel.Add<BevelLeadPoint>().Type).AddSubType(202, runtimeTypeModel.Add<BevelCloseShapeLeadPoint>().Type).AddSubType(203, metaType11.Type)
                .AddSubType(204, metaType12.Type)
                .AddSubType(205, runtimeTypeModel.Add<AutoOrderedCommonCutCloseShapeLeadPoint>().Type)
                .AddSubType(206, runtimeTypeModel.Add<AutoOrderedCommonCutLeadPoint>().Type)
                .AddSubType(207, metaType14.Type)
                .AddSubType(208, runtimeTypeModel.Add<CutEdgeNotCutEdgeCloseShapeLeadPoint>().Type)
                .AddSubType(209, runtimeTypeModel.Add<CutEdgeNotCutEdgeLeadPoint>().Type)
                .AddSubType(210, runtimeTypeModel.Add<LastCutCloseShapeLeadPoint>().Type)
                .AddSubType(211, runtimeTypeModel.Add<LastCutEdgeLeadPoint>().Type)
                .AddSubType(212, runtimeTypeModel.Add<MicroJointCloseShapeLeadPoint>().Type)
                .AddSubType(213, runtimeTypeModel.Add<MicroJointLeadPoint>().Type)
                .AddSubType(214, runtimeTypeModel.Add<OriginLeadPoint>().Type)
                .AddSubType(215, runtimeTypeModel.Add<RemnantLeadPoint>().Type);
            MetaType metaType15 = runtimeTypeModel.Add<IUndoRedoLeadBase>().AddSubType(201, runtimeTypeModel.Add<UndoRedoLeadAdd>().Type).AddSubType(202, runtimeTypeModel.Add<UndoRedoLeadRemove>().Type)
                .AddSubType(203, runtimeTypeModel.Add<UndoRedoLeadUpdate>().Type)
                .AddSubType(204, runtimeTypeModel.Add<UndoRedoRemnantAdd>().Type)
                .AddSubType(205, runtimeTypeModel.Add<UndoRedoRemnantRemove>().Type);
            _ = runtimeTypeModel.Add<IUndoRedoBase>().AddSubType(201, metaType15.Type)
                .AddSubType(203, runtimeTypeModel.Add<UndoRedoBevelOffset>().Type)
                .AddSubType(204, runtimeTypeModel.Add<UndoRedoBevelOffsetExtended>().Type)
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
                .AddSubType(238, runtimeTypeModel.Add<UnDoRedoTextMarkAdd>().Type)
                .AddSubType(239, runtimeTypeModel.Add<UndoRedoTextMark>().Type)
                .AddSubType(240, runtimeTypeModel.Add<UnDoRedoTextMarkRemove>().Type);
            _ = runtimeTypeModel.Add<IRevertConnectionType>().AddSubType(238, runtimeTypeModel.Add<Meet>().Type).AddSubType(239, runtimeTypeModel.Add<Merge>().Type);
        }
    }
}
