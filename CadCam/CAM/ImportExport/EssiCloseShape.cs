using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.ShapeHelpers;

namespace SteelsCAM.CadCam
{
    public class EssiCloseShape
    {
        [CompilerGenerated]
        private List<IDrawObject> list_0;

        [CompilerGenerated]
        private List<IDrawObject> list_1;

        [CompilerGenerated]
        private LeadPoint leadPoint_0;

        [CompilerGenerated]
        private CommonEnums.eOperationMode eOperationMode_0;

        [CompilerGenerated]
        private List<int> list_2;

        [CompilerGenerated]
        private bool bool_0;

        [CompilerGenerated]
        private bool bool_1;

        [CompilerGenerated]
        private string string_0;

        [CompilerGenerated]
        private double double_0;

        public List<IDrawObject> DrawingShapes
        {
            [CompilerGenerated]
            get
            {
                return list_0;
            }
            [CompilerGenerated]
            set
            {
                list_0 = value;
            }
        }

        public List<IDrawObject> LeadDrawingShapes
        {
            [CompilerGenerated]
            get
            {
                return list_1;
            }
            [CompilerGenerated]
            set
            {
                list_1 = value;
            }
        }

        public LeadPoint LeadInOutPoint
        {
            [CompilerGenerated]
            get
            {
                return leadPoint_0;
            }
            [CompilerGenerated]
            set
            {
                leadPoint_0 = value;
            }
        }

        public CommonEnums.eOperationMode OperationMode
        {
            [CompilerGenerated]
            get
            {
                return eOperationMode_0;
            }
            [CompilerGenerated]
            set
            {
                eOperationMode_0 = value;
            }
        }

        public List<int> EssiCommandLineNos
        {
            [CompilerGenerated]
            get
            {
                return list_2;
            }
            [CompilerGenerated]
            set
            {
                list_2 = value;
            }
        }

        public bool IsLeadInPresent
        {
            [CompilerGenerated]
            get
            {
                return bool_0;
            }
            [CompilerGenerated]
            set
            {
                bool_0 = value;
            }
        }

        public bool IsLeadOutPresent
        {
            [CompilerGenerated]
            get
            {
                return bool_1;
            }
            [CompilerGenerated]
            set
            {
                bool_1 = value;
            }
        }

        public string CamShapeId
        {
            [CompilerGenerated]
            get
            {
                return string_0;
            }
            [CompilerGenerated]
            set
            {
                string_0 = value;
            }
        }

        public double FeedRate
        {
            [CompilerGenerated]
            get
            {
                return double_0;
            }
            [CompilerGenerated]
            set
            {
                double_0 = value;
            }
        }

        public EssiCloseShape()
        {
            DrawingShapes = new List<IDrawObject>();
            LeadDrawingShapes = new List<IDrawObject>();
            LeadInOutPoint = null;
            OperationMode = CommonEnums.eOperationMode.Cutting;
            EssiCommandLineNos = new List<int>();
            IsLeadInPresent = false;
            IsLeadOutPresent = false;
        }

        public List<IDrawObject> GetAllDrawingObjects()
        {
            return DrawingShapes.Union(LeadDrawingShapes).ToList();
        }

        public List<CloseShapeTool> GetMarkingShapes()
        {
            if (OperationMode == CommonEnums.eOperationMode.Marking)
            {
                List<CloseShapeTool> markingShapes = MarkingHelper.GetMarkingShapes(DrawingShapes);
                CloseShapeTool originalDrawObject;
                if (markingShapes.Count > 1)
                {
                    originalDrawObject = markingShapes.OrderByDescending((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.GetNetArea()).First();
                }
                else
                {
                    originalDrawObject = (markingShapes.Count != 1) ? CloseShapeTool.CreateCloseShapeFromShapes(DrawingShapes) : markingShapes.First();
                }
                LeadInOutPoint.OriginalDrawObject = originalDrawObject;
                return markingShapes;
            }
            return null;
        }

        public List<CloseShapeTool> GetOpenShapes()
        {
            if (OperationMode == CommonEnums.eOperationMode.OpenShape)
            {
                List<CloseShapeTool> openShapes = OpenShapeHelper.GetOpenShapes(DrawingShapes);
                CloseShapeTool originalDrawObject;
                if (openShapes.Count > 1)
                {
                    originalDrawObject = openShapes.OrderByDescending((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.GetNetArea()).First();
                }
                else
                {
                    originalDrawObject = (openShapes.Count != 1) ? CloseShapeTool.CreateCloseShapeFromShapes(DrawingShapes) : openShapes.First();
                }
                LeadInOutPoint.OriginalDrawObject = originalDrawObject;
                return openShapes;
            }
            return null;
        }

        public CloseShapeTool GetCloseShape()
        {
            if (OperationMode == CommonEnums.eOperationMode.Marking)
            {
                return MarkingHelper.GetConnectedShapes(DrawingShapes, CommonConstants.CheckCloseShapeTolerance).Last();
            }
            List<CloseShapeTool> closedShape = CloseShapeTool.GetClosedShape(DrawingShapes, CommonConstants.CheckCloseShapeTolerance, bool_0: false, bool_1: false);
            CloseShapeTool closeShapeTool;
            if (closedShape.Count > 1)
            {
                closeShapeTool = closedShape.OrderByDescending((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.GetNetArea()).First();
            }
            else
            {
                closeShapeTool = (closedShape.Count != 1) ? CloseShapeTool.CreateCloseShapeFromShapes(DrawingShapes) : closedShape.First();
            }
            LeadInOutPoint.OriginalDrawObject = closeShapeTool;
            return closeShapeTool;
        }

        public void CheckForCloseShape()
        {
            if (OperationMode == CommonEnums.eOperationMode.Marking)
            {
                return;
            }
            List<CloseShapeTool> closedShape = CloseShapeTool.GetClosedShape(DrawingShapes, 0.1, bool_0: false, bool_1: false);
            if (closedShape != null && closedShape.Count != 0)
            {
                return;
            }
            if (IsLeadInPresent && IsLeadOutPresent)
            {
                DrawingShapes.Insert(0, LeadDrawingShapes.First());
                IsLeadInPresent = false;
                DrawingShapes.Add(LeadDrawingShapes.Last());
                IsLeadOutPresent = false;
            }
            else if (IsLeadInPresent)
            {
                DrawingShapes.Insert(0, LeadDrawingShapes.First());
                IsLeadInPresent = false;
            }
            else if (IsLeadOutPresent)
            {
                DrawingShapes.Add(LeadDrawingShapes.Last());
                IsLeadOutPresent = false;
            }
            DrawingShapes.ForEach((IDrawObject idrawObject_0) =>
            {
                if (idrawObject_0.OperationMode.Mode != CommonEnums.eOperationMode.CommoncutIgnore)
                {
                    idrawObject_0.OperationMode.Mode = CommonEnums.eOperationMode.OpenShape;
                }
            });
            OperationMode = CommonEnums.eOperationMode.OpenShape;
            LeadDrawingShapes.Clear();
        }

        public bool IsInnerShape()
        {
            if (!(LeadInOutPoint is InnerCloseShapeLeadPoint))
            {
                return LeadInOutPoint.CuttingDirection == CommonEnums.eRotationDirection.CCW;
            }
            return true;
        }

    }
}
