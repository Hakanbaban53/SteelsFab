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
            List<LeadPoint> list = [.. toolPath.Where(secondLeadPoint => secondLeadPoint is not OriginLeadPoint and not AutoOrderedCommonCutCloseShapeLeadPoint)];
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
                    predicate = thirdLeadPoint => thirdLeadPoint.CamShape != null && thirdLeadPoint.RequireCamShape().UniqueID.Equals(camShape.UniqueID, StringComparison.OrdinalIgnoreCase);
                    List<LeadPoint> all = list.FindAll(predicate);
                    int missingCount = 0;
                    List<string> texts = [];
                    CloseShapeTool closedShapeOuterLayer = camShape.CAMShapeParam.RequireClosedShapeOuterLayer();
                    bool hasVaryingBevelSideHeight = LeadHelper.HasVaryingBevelSideHeight(closedShapeOuterLayer);
                    bool hasSideAndBevelTransition = LeadPoint.HasSideAndBevelTransition(closedShapeOuterLayer);
                    if (hasVaryingBevelSideHeight)
                    {
                        bool hasOuterEdges = true;
                        if (closedShapeOuterLayer.CloseShapeParam.DrawingObjects.Any(drawObject => drawObject.OperationMode.Mode is CommonEnums.EOperationMode.CommonCutConsider or CommonEnums.EOperationMode.CommoncutIgnore))
                        {
                            hasOuterEdges = closedShapeOuterLayer.CloseShapeParam.DrawingObjects.Any(otherDrawObject => otherDrawObject.OperationMode.Mode == CommonEnums.EOperationMode.CommonCutConsider);
                        }
                        if (hasOuterEdges)
                        {
                            missingCount++;
                            texts.Add(closedShapeOuterLayer.Id);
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
                            foreach (IDrawObject otherDrawingObject in closedShapeOuterLayer.CloseShapeParam.DrawingObjects)
                            {
                                if (otherDrawingObject.ShapeParam.Bevel != null && !LeadPoint.IsSideAndBevelTransitionApplicable(otherDrawingObject, BevelCuttingType.Bottom))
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
                        texts.Add(closedShapeOuterLayer.TopBevelCloseShape.Id);
                    }
                    if (closedShapeOuterLayer.BottomBevelCloseShape != null && needsBottomCheck)
                    {
                        missingCount++;
                        texts.Add(closedShapeOuterLayer.BottomBevelCloseShape.Id);
                    }
                    List<CloseShapeTool> closedShapeInnerObjects = camShape.CAMShapeParam.ClosedShapeInnerObjects;
                    foreach (CloseShapeTool item in closedShapeInnerObjects)
                    {
                        if (hasVaryingBevelSideHeight = LeadHelper.HasVaryingBevelSideHeight(item))
                        {
                            missingCount++;
                            texts.Add(item.Id);
                        }
                        if (item.TopBevelCloseShape != null)
                        {
                            missingCount++;
                            texts.Add(item.TopBevelCloseShape.Id);
                        }
                        if (item.BottomBevelCloseShape != null)
                        {
                            missingCount++;
                            texts.Add(item.BottomBevelCloseShape.Id);
                        }
                    }
                    camShape.CAMShapeParam.MarkingShapes.ForEach(contour =>
                    {
                        missingCount++;
                        texts.Add(contour.Id);
                    });
                    camShape.CAMShapeParam.OpenShapes.ForEach(otherContour =>
                    {
                        missingCount++;
                        texts.Add(otherContour.Id);
                    });
                    if (texts.Any(shapeId => !Enumerable.Any(all, fourthLeadPoint =>
                    {
                        return fourthLeadPoint is LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint
                            ? lastCutCloseShapeLeadPoint.LastCutEdgeLeadPoints.Any(lastCutEdgeLeadPoint => lastCutEdgeLeadPoint.RequireOriginalDrawObject().Id.Equals(shapeId, StringComparison.OrdinalIgnoreCase))
                            : fourthLeadPoint.RequireOriginalDrawObject().Id.Equals(shapeId, StringComparison.OrdinalIgnoreCase);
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
                        Predicate<LeadPoint>? otherPredicate = null;
                        CAMShapeTool otherCamShape = otherEnumerator.Current;
                        otherPredicate = fifthLeadPoint => fifthLeadPoint.CamShape != null && fifthLeadPoint.RequireCamShape().UniqueID.Equals(otherCamShape.UniqueID, StringComparison.OrdinalIgnoreCase);
                        List<LeadPoint> otherAll = list.FindAll(otherPredicate);
                        int secondMissingCount = 0;
                        List<string> otherTexts = [];
                        List<CloseShapeTool> otherClosedShapeInnerObjects = otherCamShape.CAMShapeParam.ClosedShapeInnerObjects;
                        foreach (CloseShapeTool closeShape in otherClosedShapeInnerObjects)
                        {
                            if (LeadHelper.HasVaryingBevelSideHeight(closeShape))
                            {
                                secondMissingCount++;
                                otherTexts.Add(closeShape.Id);
                            }
                            if (closeShape.TopBevelCloseShape != null)
                            {
                                secondMissingCount++;
                                otherTexts.Add(closeShape.TopBevelCloseShape.Id);
                            }
                            if (closeShape.BottomBevelCloseShape != null)
                            {
                                secondMissingCount++;
                                otherTexts.Add(closeShape.BottomBevelCloseShape.Id);
                            }
                        }
                        otherCamShape.CAMShapeParam.MarkingShapes.ForEach(secondContour =>
                        {
                            secondMissingCount++;
                            otherTexts.Add(secondContour.Id);
                        });
                        otherCamShape.CAMShapeParam.OpenShapes.ForEach(thirdContour =>
                        {
                            secondMissingCount++;
                            otherTexts.Add(thirdContour.Id);
                        });
                        if (otherTexts.Any(secondShapeId => !Enumerable.Any(otherAll, sixthLeadPoint =>
                        {
                            return sixthLeadPoint is LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint
                                ? lastCutCloseShapeLeadPoint.LastCutEdgeLeadPoints.Any(otherLastCutEdgeLeadPoint => otherLastCutEdgeLeadPoint.RequireOriginalDrawObject().Id.Equals(secondShapeId, StringComparison.OrdinalIgnoreCase))
                                : sixthLeadPoint.RequireOriginalDrawObject().Id.Equals(secondShapeId, StringComparison.OrdinalIgnoreCase);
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
                        List<LeadPoint> otherLeadPoints = [.. autoOrderedCommonCutCloseShapeLeadPoints.Where(otherAutoOrderedCommonCutCloseShapeLeadPoint => !otherAutoOrderedCommonCutCloseShapeLeadPoint.IsSliceCut)];
                        if (otherLeadPoints != null && otherLeadPoints.Count > 0)
                        {
                            using List<CAMShapeTool>.Enumerator thirdEnumerator = otherCamShapes.ToList().GetEnumerator();
                            while (thirdEnumerator.MoveNext())
                            {
                                Func<LeadPoint, bool>? func = null;
                                CAMShapeTool thirdCamShape = thirdEnumerator.Current;
                                func = seventhLeadPoint => seventhLeadPoint.CamShape != null && seventhLeadPoint.RequireCamShape().UniqueID.Equals(thirdCamShape.UniqueID, StringComparison.OrdinalIgnoreCase);
                                LeadPoint? leadPoint = otherLeadPoints.FirstOrDefault(func);
                                if (leadPoint != null)
                                {
                                    CloseShapeTool otherClosedShapeOuterLayer = thirdCamShape.CAMShapeParam.RequireClosedShapeOuterLayer();
                                    if (!leadPoint.RequireOriginalDrawObject().Id.Equals(otherClosedShapeOuterLayer.Id, StringComparison.OrdinalIgnoreCase))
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
