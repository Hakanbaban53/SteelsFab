using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using SteelsCAM.CadCam.CAM.Lead;
using ProtoBuf;

namespace SteelsCAM.CadCam.CAM.Sheets
{
    [Serializable]
    public partial class SheetInfo
    {
        [ProtoMember(18, AsReference = true)]
        private Collection<LeadPoint> Proto_ToolPath;

        [ProtoMember(12, AsReference = true)]
        public RemnantTool RemnantTool { get; set; }

        [ProtoMember(13, AsReference = true)]
        public List<RemnantTool> RemnantTools { get; set; }

        [ProtoMember(19, AsReference = true)]
        public List<TextMarkTool> RemnantTextMarkTools { get; set; }

        public ToolPath ToolPath { get; set; }

        public List<CAMShapeTool> GetAllCamShapes()
        {
            if (ActiveLayer != null && InformerLayer != null)
            {
                return [.. ActiveLayer.Objects.Union(InformerLayer.Objects).OfType<CAMShapeTool>()];
            }
            return ActiveLayer != null ? [.. ActiveLayer.Objects.OfType<CAMShapeTool>()] : null;
        }

        internal void ApplyStoredContourOffsets()
        {
            foreach (CAMShapeTool part in GetAllCamShapes() ?? [])
            {
                CAMShapeParameter contours = part.CAMShapeParam;
                foreach (CloseShapeTool contour in contours.ClosedShapeInnerObjects.Concat(contours.MarkingShapes)
                    .Concat(contours.OpenShapes).Prepend(contours.ClosedShapeOuterLayer))
                {
                    contour?.ApplyStoredOffsets();
                }
            }
        }

        public List<CompositeDimensionTool> GetAllDimensionShapes()
        {
            return DimensionLayer != null ? [.. DimensionLayer.Objects.OfType<CompositeDimensionTool>()] : null;
        }

        public void AddRemnants(List<RemnantTool> list_0)
        {
            if (list_0 != null)
            {
                RemnantTools ??= [];
                RemnantTools.AddRange(list_0);
            }
        }

        public void DeleteAllRemnant()
        {
            RemnantTool = null;
            RemnantTools = null;
        }
    }
}
