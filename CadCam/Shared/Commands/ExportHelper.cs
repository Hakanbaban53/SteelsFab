using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System;
using System.Collections.Generic;
using System.Linq;
using SteelsFab.CadCam.CAM.Lead;
using MessageBoxButtons = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;
using MessageBoxResult = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxResult;

namespace SteelsFab.CadCam.Shared.Commands
{
    internal static class ExportHelper
    {

        public static bool IsValidToExport(CamCanvas canvas)
        {
            ArgumentNullException.ThrowIfNull(canvas);
            if (!canvas.IsToolPathCurrent)
            {
                _ = Common.ShowMessage(CommonFunction.GetUIMessage("GENERATE_TOOLPATH_BEFORE_EXPORT_FILE"),
                    CommonFunction.GetUIMessage("EXPORT_ERROR"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
                return false;
            }
            return
            !HasMissingToolPaths(canvas.ToolPath, canvas.DataModel.ActiveDrawingObjects) ||
            Common.ShowMessage(CommonFunction.GetUIMessage("SOME_CONTOURS_HAVE_NOT_BEEN_CUT"),
                CommonFunction.GetUIMessage("Warning"), MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == MessageBoxResult.Yes;
        }

        internal static bool HasMissingToolPaths(ToolPath toolPath, IEnumerable<IDrawObject> geometry)
        {
            bool flag = false;
            List<LeadPoint> list = [.. toolPath.Where(leadPoint4 => leadPoint4 is not OriginLeadPoint and not AutoOrderedCommonCutCloseShapeLeadPoint)];
            List<CAMShapeTool> source = [.. geometry.OfType<CAMShapeTool>()];
            if (source.Count > 0 && list.Count == 0)
            {
                return true;
            }

            List<CAMShapeTool> camShapes = [.. source.Where(cAMShapeTool => cAMShapeTool.CommoncutGroupId == CommonConstants.DefaultCommonCutGroupId)];
            List<CAMShapeTool> otherCamShapes = [.. source.Where(cAMShapeTool => cAMShapeTool.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId)];
            if (list != null && list.Count > 0)
            {
                using List<CAMShapeTool>.Enumerator enumerator = camShapes.GetEnumerator();
                while (enumerator.MoveNext())
                {
                    Predicate<LeadPoint>? predicate = null;
                    CAMShapeTool camShape = enumerator.Current;
                    predicate = leadPoint5 => leadPoint5.CamShape != null && leadPoint5.RequireCamShape().UniqueID.Equals(camShape.UniqueID, StringComparison.OrdinalIgnoreCase);
                    List<LeadPoint> all = list.FindAll(predicate);
                    int missingCount = 0;
                    List<string> texts2 = [];
                    CloseShapeTool closedShapeOuterLayer = camShape.CAMShapeParam.RequireClosedShapeOuterLayer();
                    bool hasVaryingBevelSideHeight = LeadHelper.HasVaryingBevelSideHeight(closedShapeOuterLayer);
                    bool hasSideAndBevelTransition = LeadPoint.HasSideAndBevelTransition(closedShapeOuterLayer);
                    if (hasVaryingBevelSideHeight)
                    {
                        bool hasOuterEdges = true;
                        if (closedShapeOuterLayer.CloseShapeParam.DrawingObjects.Any(drawObject => drawObject.OperationMode.Mode is CommonEnums.EOperationMode.CommonCutConsider or CommonEnums.EOperationMode.CommoncutIgnore))
                        {
                            hasOuterEdges = closedShapeOuterLayer.CloseShapeParam.DrawingObjects.Any(drawObject2 => drawObject2.OperationMode.Mode == CommonEnums.EOperationMode.CommonCutConsider);
                        }
                        if (hasOuterEdges)
                        {
                            missingCount++;
                            texts2.Add(closedShapeOuterLayer.Id);
                        }
                    }
                    bool needsTopCheck = true;
                    bool needsBottomCheck = true;
                    if (hasSideAndBevelTransition && BevelShapeHelper.IsBevelAppliedOnEdges(closedShapeOuterLayer))
                    {
                        if (closedShapeOuterLayer.TopBevelCloseShape != null)
                        {
                            bool hasOuterLead = false;
                            foreach (IDrawObject drawingObject in closedShapeOuterLayer.CloseShapeParam.DrawingObjects)
                            {
                                if (drawingObject.ShapeParam.Bevel != null && !LeadPoint.IsSideAndBevelTransitionApplicable(drawingObject, BevelCuttingType.Top))
                                {
                                    hasOuterLead = true;
                                    break;
                                }
                            }
                            if (!hasOuterLead)
                            {
                                needsTopCheck = false;
                            }
                        }
                        if (closedShapeOuterLayer.BottomBevelCloseShape != null)
                        {
                            bool hasInnerLead = false;
                            foreach (IDrawObject drawingObject2 in closedShapeOuterLayer.CloseShapeParam.DrawingObjects)
                            {
                                if (drawingObject2.ShapeParam.Bevel != null && !LeadPoint.IsSideAndBevelTransitionApplicable(drawingObject2, BevelCuttingType.Bottom))
                                {
                                    hasInnerLead = true;
                                    break;
                                }
                            }
                            if (!hasInnerLead)
                            {
                                needsBottomCheck = false;
                            }
                        }
                    }
                    if (closedShapeOuterLayer.TopBevelCloseShape != null && needsTopCheck)
                    {
                        missingCount++;
                        texts2.Add(closedShapeOuterLayer.TopBevelCloseShape.Id);
                    }
                    if (closedShapeOuterLayer.BottomBevelCloseShape != null && needsBottomCheck)
                    {
                        missingCount++;
                        texts2.Add(closedShapeOuterLayer.BottomBevelCloseShape.Id);
                    }
                    List<CloseShapeTool> closedShapeInnerObjects = camShape.CAMShapeParam.ClosedShapeInnerObjects;
                    foreach (CloseShapeTool item in closedShapeInnerObjects)
                    {
                        if (hasVaryingBevelSideHeight = LeadHelper.HasVaryingBevelSideHeight(item))
                        {
                            missingCount++;
                            texts2.Add(item.Id);
                        }
                        if (item.TopBevelCloseShape != null)
                        {
                            missingCount++;
                            texts2.Add(item.TopBevelCloseShape.Id);
                        }
                        if (item.BottomBevelCloseShape != null)
                        {
                            missingCount++;
                            texts2.Add(item.BottomBevelCloseShape.Id);
                        }
                    }
                    camShape.CAMShapeParam.MarkingShapes.ForEach(contour =>
                    {
                        missingCount++;
                        texts2.Add(contour.Id);
                    });
                    camShape.CAMShapeParam.OpenShapes.ForEach(contour2 =>
                    {
                        missingCount++;
                        texts2.Add(contour2.Id);
                    });
                    if (texts2.Any(shapeId => !Enumerable.Any(all, leadPoint6 =>
                    {
                        return leadPoint6 is LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint
                            ? lastCutCloseShapeLeadPoint.LastCutEdgeLeadPoints.Any(lastCutEdgeLeadPoint => lastCutEdgeLeadPoint.RequireOriginalDrawObject().Id.Equals(shapeId, StringComparison.OrdinalIgnoreCase))
                            : leadPoint6.RequireOriginalDrawObject().Id.Equals(shapeId, StringComparison.OrdinalIgnoreCase);
                    })))
                    {
                        flag = true;
                        break;
                    }
                }
            }
            if (!flag && otherCamShapes != null && otherCamShapes.Count > 0)
            {
                if (list != null && list.Count > 0)
                {
                    using List<CAMShapeTool>.Enumerator otherEnumerator = otherCamShapes.GetEnumerator();
                    while (otherEnumerator.MoveNext())
                    {
                        Predicate<LeadPoint>? predicate2 = null;
                        CAMShapeTool otherCamShape = otherEnumerator.Current;
                        predicate2 = leadPoint7 => leadPoint7.CamShape != null && leadPoint7.RequireCamShape().UniqueID.Equals(otherCamShape.UniqueID, StringComparison.OrdinalIgnoreCase);
                        List<LeadPoint> otherAll = list.FindAll(predicate2);
                        int secondMissingCount = 0;
                        List<string> texts3 = [];
                        List<CloseShapeTool> closedShapeInnerObjects2 = otherCamShape.CAMShapeParam.ClosedShapeInnerObjects;
                        foreach (CloseShapeTool closeShape in closedShapeInnerObjects2)
                        {
                            if (LeadHelper.HasVaryingBevelSideHeight(closeShape))
                            {
                                secondMissingCount++;
                                texts3.Add(closeShape.Id);
                            }
                            if (closeShape.TopBevelCloseShape != null)
                            {
                                secondMissingCount++;
                                texts3.Add(closeShape.TopBevelCloseShape.Id);
                            }
                            if (closeShape.BottomBevelCloseShape != null)
                            {
                                secondMissingCount++;
                                texts3.Add(closeShape.BottomBevelCloseShape.Id);
                            }
                        }
                        otherCamShape.CAMShapeParam.MarkingShapes.ForEach(contour3 =>
                        {
                            secondMissingCount++;
                            texts3.Add(contour3.Id);
                        });
                        otherCamShape.CAMShapeParam.OpenShapes.ForEach(contour4 =>
                        {
                            secondMissingCount++;
                            texts3.Add(contour4.Id);
                        });
                        if (texts3.Any(secondShapeId => !Enumerable.Any(otherAll, leadPoint8 =>
                        {
                            return leadPoint8 is LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint
                                ? lastCutCloseShapeLeadPoint.LastCutEdgeLeadPoints.Any(lastCutEdgeLeadPoint2 => lastCutEdgeLeadPoint2.RequireOriginalDrawObject().Id.Equals(secondShapeId, StringComparison.OrdinalIgnoreCase))
                                : leadPoint8.RequireOriginalDrawObject().Id.Equals(secondShapeId, StringComparison.OrdinalIgnoreCase);
                        })))
                        {
                            flag = true;
                            break;
                        }
                    }
                }
                if (!flag)
                {
                    List<AutoOrderedCommonCutCloseShapeLeadPoint> autoOrderedCommonCutCloseShapeLeadPoints = [.. toolPath.OfType<AutoOrderedCommonCutCloseShapeLeadPoint>()];
                    if (autoOrderedCommonCutCloseShapeLeadPoints.Count > 0)
                    {
                        List<LeadPoint> leadPoints = [.. autoOrderedCommonCutCloseShapeLeadPoints.Where(autoOrderedCommonCutCloseShapeLeadPoint => autoOrderedCommonCutCloseShapeLeadPoint.IsSliceCut)];
                        List<LeadPoint> otherLeadPoints = [.. autoOrderedCommonCutCloseShapeLeadPoints.Where(autoOrderedCommonCutCloseShapeLeadPoint2 => !autoOrderedCommonCutCloseShapeLeadPoint2.IsSliceCut)];
                        if (otherLeadPoints != null && otherLeadPoints.Count > 0)
                        {
                            using List<CAMShapeTool>.Enumerator thirdEnumerator = otherCamShapes.ToList().GetEnumerator();
                            while (thirdEnumerator.MoveNext())
                            {
                                Func<LeadPoint, bool>? func = null;
                                CAMShapeTool thirdCamShape = thirdEnumerator.Current;
                                func = leadPoint9 => leadPoint9.CamShape != null && leadPoint9.RequireCamShape().UniqueID.Equals(thirdCamShape.UniqueID, StringComparison.OrdinalIgnoreCase);
                                LeadPoint? leadPoint = otherLeadPoints.FirstOrDefault(func);
                                if (leadPoint != null)
                                {
                                    CloseShapeTool closedShapeOuterLayer2 = thirdCamShape.CAMShapeParam.RequireClosedShapeOuterLayer();
                                    if (!leadPoint.RequireOriginalDrawObject().Id.Equals(closedShapeOuterLayer2.Id, StringComparison.OrdinalIgnoreCase))
                                    {
                                        flag = true;
                                        break;
                                    }
                                    _ = otherCamShapes.Remove(thirdCamShape);
                                }
                            }
                        }
                        if (!flag && leadPoints != null && leadPoints.Count > 0)
                        {
                            foreach (LeadPoint otherLeadPoint in leadPoints)
                            {
                                CAMShapeTool? fourthCamShape = otherLeadPoint.CamShape;
                                if (fourthCamShape != null)
                                {
                                    _ = otherCamShapes.RemoveAll(cAMShapeTool => cAMShapeTool.CommoncutGroupId == fourthCamShape.CommoncutGroupId);
                                }
                            }
                            if (otherCamShapes.Count > 0)
                            {
                                flag = true;
                            }
                        }
                    }
                }
            }
            return flag;
        }

    }
}
