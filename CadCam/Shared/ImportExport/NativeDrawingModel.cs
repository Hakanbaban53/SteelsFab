using SteelsCAM.CadCam.CAM.Bevel;
using SteelsCAM.CadCam.Shared.Core;
using SteelsCAM.CadCam.Shared.UndoRedo;
using System.Drawing;
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.CAM.Parts;
using ProtoBuf.Meta;

namespace SteelsCAM.CadCam.Shared.ImportExport
{
    internal static class NativeDrawingModel
    {
        internal static void RegisterGeometry(RuntimeTypeModel model)
        {
            _ = model.Add<IBevel>().AddSubType(201, model.Add<BevelVGroove>().Type);
            _ = model.Add<ICanvasLayer>().AddSubType(201, model.Add<DrawingLayer>().Type);
            _ = model.Add<IShapeParameter>()
                .AddSubType(201, model.Add<Arc3Parameter>().Type)
                .AddSubType(202, model.Add<ArcParameter>().Type)
                .AddSubType(203, model.Add<CAMShapeParameter>().Type)
                .AddSubType(204, model.Add<CircleParameter>().Type)
                .AddSubType(205, model.Add<CloseShapeParameter>().Type)
                .AddSubType(209, model.Add<EllipseParameter>().Type)
                .AddSubType(211, model.Add<InsertParameter>().Type)
                .AddSubType(214, model.Add<JointToolParameter>().Type)
                .AddSubType(215, model.Add<LineParameter>().Type)
                .AddSubType(219, model.Add<PolyLineParameter>().Type)
                .AddSubType(220, model.Add<RectangleParameter>().Type);

            MetaType arc = model.Add<ArcTool>().AddSubType(201, model.Add<TrackArcTool>().Type);
            MetaType line = model.Add<LineTool>().AddSubType(201, model.Add<TrackLineTool>().Type);
            _ = model.Add<IDrawObject>()
                .AddSubType(201, arc.Type)
                .AddSubType(202, model.Add<CAMShapeTool>().Type)
                .AddSubType(203, model.Add<CircleTool>().Type)
                .AddSubType(204, model.Add<CloseShapeTool>().Type)
                .AddSubType(208, model.Add<EllipseTool>().Type)
                .AddSubType(210, line.Type)
                .AddSubType(214, model.Add<PolyLineTool>().Type)
                .AddSubType(215, model.Add<RectangleTool>().Type)
                .AddSubType(220, model.Add<JoinTool>().Type)
                .AddSubType(224, model.Add<Arc3Tool>().Type)
                .AddSubType(225, model.Add<InsertTool>().Type);
        }

        internal static void RegisterSheetSize(RuntimeTypeModel model)
        {
            _ = model.Add<SizeSurrogate>();
            model.Add<SizeF>().SetSurrogate(typeof(SizeSurrogate));
        }

        internal static void RegisterParts(RuntimeTypeModel model)
        {
            MetaType common = model.Add<CommonCutPartInfo>().AddSubType(201, model.Add<ConnectedPartInfo>().Type);
            MetaType part = model.Add<BasePartInfo>().AddSubType(201, common.Type)
                .AddSubType(202, model.Add<GroupedPartInfo>().Type)
                .AddSubType(203, model.Add<SinglePartInfo>().Type);
            _ = model.Add<IPartInfo>().AddSubType(201, part.Type);
            _ = model.Add<CommonCutType>()
                .AddSubType(201, model.Add<NormalCommonCut>().Type)
                .AddSubType(202, model.Add<MirroredCommonCut>().Type)
                .AddSubType(203, model.Add<RotatedCommonCut>().Type);
            _ = model.Add<ExtraInfo>();
        }

        internal static void RegisterToolpaths(RuntimeTypeModel model)
        {
            MetaType leadPoint = model.Add<LeadPoint>();
            MetaType closedContour = model.Add<CloseShapeLeadPoint>().AddSubType(201, model.Add<InnerCloseShapeLeadPoint>().Type).AddSubType(202, model.Add<OuterCloseShapeLeadPoint>().Type);
            MetaType commonCut = model.Add<CommonCutLeadPoint>().AddSubType(201, model.Add<AutoCommonCutLeadPoint>().Type).AddSubType(202, model.Add<ManualCommonCutLeadPoint>().Type);
            MetaType openContour = model.Add<OpenShapeLeadPoint>().AddSubType(201, model.Add<GroupedCommonCutLeadPoint>().Type);
            MetaType marking = model.Add<MarkingShapeLeadPoint>().AddSubType(201, openContour.Type);
            _ = leadPoint.AddSubType(201, model.Add<BevelLeadPoint>().Type).AddSubType(202, model.Add<BevelCloseShapeLeadPoint>().Type).AddSubType(203, closedContour.Type)
                .AddSubType(204, commonCut.Type)
                .AddSubType(205, model.Add<AutoOrderedCommonCutCloseShapeLeadPoint>().Type)
                .AddSubType(206, model.Add<AutoOrderedCommonCutLeadPoint>().Type)
                .AddSubType(207, marking.Type)
                .AddSubType(208, model.Add<CutEdgeNotCutEdgeCloseShapeLeadPoint>().Type)
                .AddSubType(209, model.Add<CutEdgeNotCutEdgeLeadPoint>().Type)
                .AddSubType(210, model.Add<LastCutCloseShapeLeadPoint>().Type)
                .AddSubType(211, model.Add<LastCutEdgeLeadPoint>().Type)
                .AddSubType(212, model.Add<MicroJointCloseShapeLeadPoint>().Type)
                .AddSubType(213, model.Add<MicroJointLeadPoint>().Type)
                .AddSubType(214, model.Add<OriginLeadPoint>().Type)
                .AddSubType(215, model.Add<RemnantLeadPoint>().Type);
        }

        internal static void RegisterSheetHistory(RuntimeTypeModel model)
        {
            _ = model.Add<IUndoRedoBase>()
                .AddSubType(202, model.Add<UndoRedoAdd>().Type)
                .AddSubType(205, model.Add<UndoRedoBunch>().Type)
                .AddSubType(211, model.Add<UndoRedoMove>().Type)
                .AddSubType(212, model.Add<UndoRedoMoveSingle>().Type)
                .AddSubType(222, model.Add<UndoRedoSheetMargin>().Type)
                .AddSubType(241, model.Add<UndoRedoAddParts>().Type);
        }
    }
}
