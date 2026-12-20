using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.CAM.Parts;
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

        [ProtoBeforeSerialization]
        private void method_0()
        {
            if (ToolPath == null)
            {
                return;
            }
            Proto_ToolPath = new Collection<LeadPoint>();
            foreach (LeadPoint item in ToolPath)
            {
                Proto_ToolPath.Add(item);
            }
        }

        [ProtoAfterDeserialization]
        private void method_1()
        {
            if (ToolPath == null)
            {
                ToolPath = new ToolPath();
            }
            if (PartsColletion == null)
            {
                PartsColletion = new List<IPartInfo>();
            }
            if (Proto_ToolPath != null && Proto_ToolPath.Count > 0)
            {
                ToolPath.AddRange(Proto_ToolPath);
                ToolPath.SetGeometryNull();
            }
        }

        public List<CAMShapeTool> GetAllCamShapes()
        {
            if (ActiveLayer != null && InformerLayer != null)
            {
                return ActiveLayer.Objects.Union(InformerLayer.Objects).OfType<CAMShapeTool>().ToList();
            }
            if (ActiveLayer != null)
            {
                return ActiveLayer.Objects.OfType<CAMShapeTool>().ToList();
            }
            return null;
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
            if (DimensionLayer != null)
            {
                return DimensionLayer.Objects.OfType<CompositeDimensionTool>().ToList();
            }
            return null;
        }

        public void AddRemnants(List<RemnantTool> list_0)
        {
            if (list_0 != null)
            {
                if (RemnantTools == null)
                {
                    RemnantTools = new List<RemnantTool>();
                }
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
