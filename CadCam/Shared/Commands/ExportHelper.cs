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
            List<LeadPoint> list = [.. toolPath.Where(leadPoint_0 => leadPoint_0 is not OriginLeadPoint and not AutoOrderedCommonCutCloseShapeLeadPoint)];
            List<CAMShapeTool> source = [.. geometry.OfType<CAMShapeTool>()];
            if (source.Count > 0 && list.Count == 0)
            {
                return true;
            }

            List<CAMShapeTool> list2 = [.. source.Where(cAMShapeTool => cAMShapeTool.CommoncutGroupId == CommonConstants.DefaultCommonCutGroupId)];
            List<CAMShapeTool> list3 = [.. source.Where(cAMShapeTool => cAMShapeTool.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId)];
            if (list != null && list.Count > 0)
            {
                using List<CAMShapeTool>.Enumerator enumerator = list2.GetEnumerator();
                while (enumerator.MoveNext())
                {
                    Predicate<LeadPoint>? predicate = null;
                    CAMShapeTool camshapeTool_0 = enumerator.Current;
                    predicate = leadPoint_0 => leadPoint_0.CamShape != null && leadPoint_0.RequireCamShape().UniqueID.Equals(camshapeTool_0.UniqueID, StringComparison.OrdinalIgnoreCase);
                    List<LeadPoint> list_0 = list.FindAll(predicate);
                    int int_0 = 0;
                    List<string> list_1 = [];
                    CloseShapeTool closedShapeOuterLayer = camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer();
                    bool hasVaryingBevelSideHeight = LeadHelper.HasVaryingBevelSideHeight(closedShapeOuterLayer);
                    bool hasSideAndBevelTransition = LeadPoint.HasSideAndBevelTransition(closedShapeOuterLayer);
                    if (hasVaryingBevelSideHeight)
                    {
                        bool flag4 = true;
                        if (closedShapeOuterLayer.CloseShapeParam.DrawingObjects.Any(idrawObject_0 => idrawObject_0.OperationMode.Mode is CommonEnums.EOperationMode.CommonCutConsider or CommonEnums.EOperationMode.CommoncutIgnore))
                        {
                            flag4 = closedShapeOuterLayer.CloseShapeParam.DrawingObjects.Any(idrawObject_0 => idrawObject_0.OperationMode.Mode == CommonEnums.EOperationMode.CommonCutConsider);
                        }
                        if (flag4)
                        {
                            int_0++;
                            list_1.Add(closedShapeOuterLayer.Id);
                        }
                    }
                    bool flag5 = true;
                    bool flag6 = true;
                    if (hasSideAndBevelTransition && BevelShapeHelper.IsBevelAppliedOnEdges(closedShapeOuterLayer))
                    {
                        if (closedShapeOuterLayer.TopBevelCloseShape != null)
                        {
                            bool flag7 = false;
                            foreach (IDrawObject drawingObject in closedShapeOuterLayer.CloseShapeParam.DrawingObjects)
                            {
                                if (drawingObject.ShapeParam.Bevel != null && !LeadPoint.IsSideAndBevelTransitionApplicable(drawingObject, BevelCuttingType.Top))
                                {
                                    flag7 = true;
                                    break;
                                }
                            }
                            if (!flag7)
                            {
                                flag5 = false;
                            }
                        }
                        if (closedShapeOuterLayer.BottomBevelCloseShape != null)
                        {
                            bool flag8 = false;
                            foreach (IDrawObject drawingObject2 in closedShapeOuterLayer.CloseShapeParam.DrawingObjects)
                            {
                                if (drawingObject2.ShapeParam.Bevel != null && !LeadPoint.IsSideAndBevelTransitionApplicable(drawingObject2, BevelCuttingType.Bottom))
                                {
                                    flag8 = true;
                                    break;
                                }
                            }
                            if (!flag8)
                            {
                                flag6 = false;
                            }
                        }
                    }
                    if (closedShapeOuterLayer.TopBevelCloseShape != null && flag5)
                    {
                        int_0++;
                        list_1.Add(closedShapeOuterLayer.TopBevelCloseShape.Id);
                    }
                    if (closedShapeOuterLayer.BottomBevelCloseShape != null && flag6)
                    {
                        int_0++;
                        list_1.Add(closedShapeOuterLayer.BottomBevelCloseShape.Id);
                    }
                    List<CloseShapeTool> closedShapeInnerObjects = camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects;
                    foreach (CloseShapeTool item in closedShapeInnerObjects)
                    {
                        if (hasVaryingBevelSideHeight = LeadHelper.HasVaryingBevelSideHeight(item))
                        {
                            int_0++;
                            list_1.Add(item.Id);
                        }
                        if (item.TopBevelCloseShape != null)
                        {
                            int_0++;
                            list_1.Add(item.TopBevelCloseShape.Id);
                        }
                        if (item.BottomBevelCloseShape != null)
                        {
                            int_0++;
                            list_1.Add(item.BottomBevelCloseShape.Id);
                        }
                    }
                    camshapeTool_0.CAMShapeParam.MarkingShapes.ForEach(closeShapeTool_0 =>
                    {
                        int_0++;
                        list_1.Add(closeShapeTool_0.Id);
                    });
                    camshapeTool_0.CAMShapeParam.OpenShapes.ForEach(closeShapeTool_0 =>
                    {
                        int_0++;
                        list_1.Add(closeShapeTool_0.Id);
                    });
                    if (list_1.Any(string_0 => !Enumerable.Any(list_0, leadPoint_0 =>
                    {
                        return leadPoint_0 is LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint
                            ? lastCutCloseShapeLeadPoint.LastCutEdgeLeadPoints.Any(lastCutEdgeLeadPoint_0 => lastCutEdgeLeadPoint_0.RequireOriginalDrawObject().Id.Equals(string_0, StringComparison.OrdinalIgnoreCase))
                            : leadPoint_0.RequireOriginalDrawObject().Id.Equals(string_0, StringComparison.OrdinalIgnoreCase);
                    })))
                    {
                        flag = true;
                        break;
                    }
                }
            }
            if (!flag && list3 != null && list3.Count > 0)
            {
                if (list != null && list.Count > 0)
                {
                    using List<CAMShapeTool>.Enumerator enumerator5 = list3.GetEnumerator();
                    while (enumerator5.MoveNext())
                    {
                        Predicate<LeadPoint>? predicate2 = null;
                        CAMShapeTool camshapeTool_1 = enumerator5.Current;
                        predicate2 = leadPoint_0 => leadPoint_0.CamShape != null && leadPoint_0.RequireCamShape().UniqueID.Equals(camshapeTool_1.UniqueID, StringComparison.OrdinalIgnoreCase);
                        List<LeadPoint> list_2 = list.FindAll(predicate2);
                        int int_1 = 0;
                        List<string> list_3 = [];
                        List<CloseShapeTool> closedShapeInnerObjects2 = camshapeTool_1.CAMShapeParam.ClosedShapeInnerObjects;
                        foreach (CloseShapeTool item2 in closedShapeInnerObjects2)
                        {
                            if (LeadHelper.HasVaryingBevelSideHeight(item2))
                            {
                                int_1++;
                                list_3.Add(item2.Id);
                            }
                            if (item2.TopBevelCloseShape != null)
                            {
                                int_1++;
                                list_3.Add(item2.TopBevelCloseShape.Id);
                            }
                            if (item2.BottomBevelCloseShape != null)
                            {
                                int_1++;
                                list_3.Add(item2.BottomBevelCloseShape.Id);
                            }
                        }
                        camshapeTool_1.CAMShapeParam.MarkingShapes.ForEach(closeShapeTool_0 =>
                        {
                            int_1++;
                            list_3.Add(closeShapeTool_0.Id);
                        });
                        camshapeTool_1.CAMShapeParam.OpenShapes.ForEach(closeShapeTool_0 =>
                        {
                            int_1++;
                            list_3.Add(closeShapeTool_0.Id);
                        });
                        if (list_3.Any(string_0 => !Enumerable.Any(list_2, leadPoint_0 =>
                        {
                            return leadPoint_0 is LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint
                                ? lastCutCloseShapeLeadPoint.LastCutEdgeLeadPoints.Any(lastCutEdgeLeadPoint_0 => lastCutEdgeLeadPoint_0.RequireOriginalDrawObject().Id.Equals(string_0, StringComparison.OrdinalIgnoreCase))
                                : leadPoint_0.RequireOriginalDrawObject().Id.Equals(string_0, StringComparison.OrdinalIgnoreCase);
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
                        List<LeadPoint> list5 = [.. autoOrderedCommonCutCloseShapeLeadPoints.Where(leadPoint_0 => leadPoint_0.IsSliceCut)];
                        List<LeadPoint> list6 = [.. autoOrderedCommonCutCloseShapeLeadPoints.Where(leadPoint_0 => !leadPoint_0.IsSliceCut)];
                        if (list6 != null && list6.Count > 0)
                        {
                            using List<CAMShapeTool>.Enumerator enumerator7 = list3.ToList().GetEnumerator();
                            while (enumerator7.MoveNext())
                            {
                                Func<LeadPoint, bool>? func = null;
                                CAMShapeTool camshapeTool_2 = enumerator7.Current;
                                func = leadPoint_0 => leadPoint_0.CamShape != null && leadPoint_0.RequireCamShape().UniqueID.Equals(camshapeTool_2.UniqueID, StringComparison.OrdinalIgnoreCase);
                                LeadPoint? leadPoint = list6.FirstOrDefault(func);
                                if (leadPoint != null)
                                {
                                    CloseShapeTool closedShapeOuterLayer2 = camshapeTool_2.CAMShapeParam.RequireClosedShapeOuterLayer();
                                    if (!leadPoint.RequireOriginalDrawObject().Id.Equals(closedShapeOuterLayer2.Id, StringComparison.OrdinalIgnoreCase))
                                    {
                                        flag = true;
                                        break;
                                    }
                                    _ = list3.Remove(camshapeTool_2);
                                }
                            }
                        }
                        if (!flag && list5 != null && list5.Count > 0)
                        {
                            foreach (LeadPoint item3 in list5)
                            {
                                CAMShapeTool? camshapeTool_3 = item3.CamShape;
                                if (camshapeTool_3 != null)
                                {
                                    _ = list3.RemoveAll(cAMShapeTool => cAMShapeTool.CommoncutGroupId == camshapeTool_3.CommoncutGroupId);
                                }
                            }
                            if (list3.Count > 0)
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
