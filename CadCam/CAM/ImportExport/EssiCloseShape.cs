using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.ShapeHelpers;

namespace SteelsCAM.CadCam
{
    public class EssiCloseShape
    {
        [field: CompilerGenerated]
        public List<IDrawObject> DrawingShapes
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public List<IDrawObject> LeadDrawingShapes
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public LeadPoint LeadInOutPoint
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public CommonEnums.eOperationMode OperationMode
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public List<int> EssiCommandLineNos
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public bool IsLeadInPresent
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public bool IsLeadOutPresent
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public string CamShapeId
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public double FeedRate
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public EssiCloseShape()
        {
            DrawingShapes = [];
            LeadDrawingShapes = [];
            LeadInOutPoint = null;
            OperationMode = CommonEnums.eOperationMode.Cutting;
            EssiCommandLineNos = [];
            IsLeadInPresent = false;
            IsLeadOutPresent = false;
        }

        public List<IDrawObject> GetAllDrawingObjects()
        {
            return [.. DrawingShapes.Union(LeadDrawingShapes)];
        }

        public List<CloseShapeTool> GetMarkingShapes()
        {
            if (OperationMode == CommonEnums.eOperationMode.Marking)
            {
                List<CloseShapeTool> markingShapes = MarkingHelper.GetMarkingShapes(DrawingShapes);
                CloseShapeTool originalDrawObject = markingShapes.Count > 1
                    ? markingShapes.OrderByDescending(closeShapeTool_0 => closeShapeTool_0.GetNetArea()).First()
                    : (markingShapes.Count != 1) ? CloseShapeTool.CreateCloseShapeFromShapes(DrawingShapes) : markingShapes.First();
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
                CloseShapeTool originalDrawObject = openShapes.Count > 1
                    ? openShapes.OrderByDescending(closeShapeTool_0 => closeShapeTool_0.GetNetArea()).First()
                    : (openShapes.Count != 1) ? CloseShapeTool.CreateCloseShapeFromShapes(DrawingShapes) : openShapes.First();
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
            CloseShapeTool closeShapeTool = closedShape.Count > 1
                ? closedShape.OrderByDescending(closeShapeTool_0 => closeShapeTool_0.GetNetArea()).First()
                : (closedShape.Count != 1) ? CloseShapeTool.CreateCloseShapeFromShapes(DrawingShapes) : closedShape.First();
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
            DrawingShapes.ForEach(idrawObject_0 =>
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
            return LeadInOutPoint is InnerCloseShapeLeadPoint || LeadInOutPoint.CuttingDirection == CommonEnums.eRotationDirection.CCW;
        }

    }
}
