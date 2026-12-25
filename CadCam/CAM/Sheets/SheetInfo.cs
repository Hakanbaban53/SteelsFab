using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.CAM.Remnants;
using SteelsFab.CadCam.Shared.Core;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using SteelsFab.CadCam.CAM.Lead;
using ProtoBuf;

namespace SteelsFab.CadCam.CAM.Sheets
{
    internal partial class SheetInfo
    {
        [ProtoMember(12, AsReference = true)]
        public RemnantTool? RemnantTool { get; set; }

        [ProtoMember(13, AsReference = true)]
        public List<RemnantTool>? RemnantTools { get; set; }

        [ProtoMember(19, AsReference = true)]
        public List<TextMarkTool>? RemnantTextMarkTools { get; set; }

        public ToolPath ToolPath { get; set; } = [];

        [ProtoMember(18, AsReference = true)]
        private Collection<LeadPoint>? SerializedToolPath { get; set; }

        [ProtoBeforeSerialization]
        internal void CaptureToolPath()
        {
            SerializedToolPath = ToolPath is { Count: > 0 }
                ? new Collection<LeadPoint>([.. ToolPath])
                : null;
        }

        [ProtoAfterDeserialization]
        internal void RestoreToolPath()
        {
            PartsColletion ??= [];
            if (SerializedToolPath is { Count: > 0 } leadPoints)
            {
                ToolPath.AddRange(leadPoints);
                ToolPath.SetGeometryNull();
                SerializedToolPath = null;
            }
        }

        public List<CAMShapeTool>? GetAllCamShapes()
        {
            return ActiveLayer != null && InformerLayer != null
                ? [.. ActiveLayer.Objects.Union(InformerLayer.Objects).OfType<CAMShapeTool>()]
                : ActiveLayer != null ? [.. ActiveLayer.Objects.OfType<CAMShapeTool>()] : null;
        }

        internal void ApplyStoredContourOffsets()
        {
            foreach (CAMShapeTool part in GetAllCamShapes() ?? [])
            {
                CAMShapeParameter contours = part.CAMShapeParam;
                foreach (CloseShapeTool? contour in contours.ClosedShapeInnerObjects.Concat(contours.MarkingShapes)
                    .Concat(contours.OpenShapes).Prepend(contours.ClosedShapeOuterLayer))
                {
                    contour?.ApplyStoredOffsets();
                }
            }
        }

        public List<CompositeDimensionTool>? GetAllDimensionShapes()
        {
            return DimensionLayer != null ? [.. DimensionLayer.Objects.OfType<CompositeDimensionTool>()] : null;
        }

        public void AddRemnants(IReadOnlyList<RemnantTool>? remnants)
        {
            if (remnants != null)
            {
                RemnantTools ??= [];
                RemnantTools.AddRange(remnants);
            }
        }

        public void DeleteAllRemnant()
        {
            RemnantTool = null;
            RemnantTools = null;
        }
    }
}
