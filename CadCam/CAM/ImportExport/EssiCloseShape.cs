using SteelsCAM.CadCam.Shared.Core;
using SteelsCAM.CadCam.Shared.ShapeHelpers;
using System.Collections.Generic;
using System.Linq;
using SteelsCAM.CadCam.CAM.Lead;

namespace SteelsCAM.CadCam.CAM.ImportExport
{
    internal sealed class EssiCloseShape
    {
        internal List<IDrawObject> DrawingShapes { get; } = [];
        internal List<IDrawObject> LeadDrawingShapes { get; } = [];
        internal required LeadPoint LeadInOutPoint { get; set; }
        internal CommonEnums.EOperationMode OperationMode { get; set; } = CommonEnums.EOperationMode.Cutting;
        internal bool IsLeadInPresent { get; set; }
        internal bool IsLeadOutPresent { get; set; }
        internal required string CamShapeId { get; init; }

        internal List<IDrawObject> GetAllDrawingObjects()
        {
            return [.. DrawingShapes.Union(LeadDrawingShapes)];
        }

        internal List<CloseShapeTool> GetMarkingShapes()
        {
            if (OperationMode == CommonEnums.EOperationMode.Marking)
            {
                List<CloseShapeTool> markingShapes = MarkingHelper.GetMarkingShapes(DrawingShapes);
                if (markingShapes.Count == 0)
                {
                    return markingShapes;
                }
                CloseShapeTool originalDrawObject = markingShapes.Count > 1
                    ? markingShapes.OrderByDescending(closeShapeTool_0 => closeShapeTool_0.GetNetArea()).First()
                    : markingShapes[0];
                LeadInOutPoint.OriginalDrawObject = originalDrawObject;
                return markingShapes;
            }
            return [];
        }

        internal List<CloseShapeTool> GetOpenShapes()
        {
            if (OperationMode == CommonEnums.EOperationMode.OpenShape)
            {
                List<CloseShapeTool> openShapes = OpenShapeHelper.GetOpenShapes(DrawingShapes);
                if (openShapes.Count == 0)
                {
                    return openShapes;
                }
                CloseShapeTool originalDrawObject = openShapes.Count > 1
                    ? openShapes.OrderByDescending(closeShapeTool_0 => closeShapeTool_0.GetNetArea()).First()
                    : openShapes[0];
                LeadInOutPoint.OriginalDrawObject = originalDrawObject;
                return openShapes;
            }
            return [];
        }

        internal CloseShapeTool? GetCloseShape()
        {
            if (OperationMode == CommonEnums.EOperationMode.Marking)
            {
                return MarkingHelper.GetConnectedShapes(DrawingShapes, CommonConstants.CheckCloseShapeTolerance).Last();
            }
            List<CloseShapeTool> closedShape = CloseShapeTool.GetClosedShape(DrawingShapes, CommonConstants.CheckCloseShapeTolerance, bool0: false, bool1: false);
            CloseShapeTool? closeShapeTool = closedShape.Count > 1
                ? closedShape.OrderByDescending(closeShapeTool_0 => closeShapeTool_0.GetNetArea()).First()
                : (closedShape.Count != 1) ? CloseShapeTool.CreateCloseShapeFromShapes(DrawingShapes) : closedShape.First();
            if (closeShapeTool is not null)
            {
                LeadInOutPoint.OriginalDrawObject = closeShapeTool;
            }
            return closeShapeTool;
        }

        internal void CheckForCloseShape()
        {
            if (OperationMode == CommonEnums.EOperationMode.Marking)
            {
                return;
            }
            List<CloseShapeTool> closedShape = CloseShapeTool.GetClosedShape(DrawingShapes, 0.1, bool0: false, bool1: false);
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
                if (idrawObject_0.OperationMode.Mode != CommonEnums.EOperationMode.CommoncutIgnore)
                {
                    idrawObject_0.OperationMode.Mode = CommonEnums.EOperationMode.OpenShape;
                }
            });
            OperationMode = CommonEnums.EOperationMode.OpenShape;
            LeadDrawingShapes.Clear();
        }

        internal bool IsInnerShape()
        {
            return LeadInOutPoint is InnerCloseShapeLeadPoint || LeadInOutPoint.CuttingDirection == CommonEnums.ERotationDirection.CCW;
        }

    }
}
