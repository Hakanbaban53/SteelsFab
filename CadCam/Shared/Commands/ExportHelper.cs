using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.Canvases;
using MessageBoxButtons = SteelsCAM.CadCam.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsCAM.CadCam.CommonEnums.MessageBoxIcon;
using MessageBoxResult = SteelsCAM.CadCam.CommonEnums.MessageBoxResult;

namespace SteelsCAM.CadCam.Command
{
    public class ExportHelper
    {
        [CompilerGenerated]
        private sealed class Class2056
        {
            private sealed class Class2057
            {

                public string string_0;

                public bool method_0(LeadPoint leadPoint_0)
                {
                    return leadPoint_0.OriginalDrawObject.Id.Equals(string_0, StringComparison.InvariantCultureIgnoreCase);
                }
            }

            public CAMShapeTool shape;

            public List<LeadPoint> list_0;

            public bool method_0(LeadPoint leadPoint_0)
            {
                if (leadPoint_0.CamShape != null)
                {
                    return leadPoint_0.CamShape.UniqueID.Equals(shape.UniqueID, StringComparison.InvariantCultureIgnoreCase);
                }
                return false;
            }

            public bool method_1(string string_0)
            {
                return Enumerable.Count(list_0, (LeadPoint leadPoint_0) => leadPoint_0.OriginalDrawObject.Id.Equals(string_0, StringComparison.InvariantCultureIgnoreCase)) == 0;
            }
        }

        [CompilerGenerated]
        private sealed class Class2058
        {
            public CAMShapeTool camshapeTool_0;

            public bool method_0(LeadPoint leadPoint_0)
            {
                if (leadPoint_0.CamShape != null)
                {
                    return leadPoint_0.CamShape.UniqueID.Equals(camshapeTool_0.UniqueID, StringComparison.InvariantCultureIgnoreCase);
                }
                return false;
            }
        }

        [CompilerGenerated]
        private sealed class Class2059
        {
            private sealed class Class2060
            {

                public Class2058 class2058_0;

                public string string_0;

                public bool method_0(LeadPoint leadPoint_0)
                {
                    if (leadPoint_0 is LastCutCloseShapeLeadPoint)
                    {
                        LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint = leadPoint_0 as LastCutCloseShapeLeadPoint;
                        return lastCutCloseShapeLeadPoint.LastCutEdgeLeadPoints.Any((LastCutEdgeLeadPoint lastCutEdgeLeadPoint_0) => lastCutEdgeLeadPoint_0.OriginalDrawObject.Id.Equals(string_0, StringComparison.InvariantCultureIgnoreCase));
                    }
                    return leadPoint_0.OriginalDrawObject.Id.Equals(string_0, StringComparison.InvariantCultureIgnoreCase);
                }

                public bool method_1(LastCutEdgeLeadPoint lastCutEdgeLeadPoint_0)
                {
                    return lastCutEdgeLeadPoint_0.OriginalDrawObject.Id.Equals(string_0, StringComparison.InvariantCultureIgnoreCase);
                }
            }

            public Class2058 class2058_0;

            public List<LeadPoint> list_0;

            public int int_0;

            public List<string> list_1;

            public void method_0(CloseShapeTool closeShapeTool_0)
            {
                int_0++;
                list_1.Add(closeShapeTool_0.Id);
            }

            public void method_1(CloseShapeTool closeShapeTool_0)
            {
                int_0++;
                list_1.Add(closeShapeTool_0.Id);
            }
        }

        [CompilerGenerated]
        private sealed class Class2061
        {
            public CAMShapeTool camshapeTool_0;

            public bool method_0(LeadPoint leadPoint_0)
            {
                if (leadPoint_0.CamShape != null)
                {
                    return leadPoint_0.CamShape.UniqueID.Equals(camshapeTool_0.UniqueID, StringComparison.InvariantCultureIgnoreCase);
                }
                return false;
            }
        }

        [CompilerGenerated]
        private sealed class Class2062
        {
            private sealed class Class2063
            {

                public Class2061 class2061_0;

                public string string_0;

                public bool method_0(LeadPoint leadPoint_0)
                {
                    if (leadPoint_0 is LastCutCloseShapeLeadPoint)
                    {
                        LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint = leadPoint_0 as LastCutCloseShapeLeadPoint;
                        return lastCutCloseShapeLeadPoint.LastCutEdgeLeadPoints.Any((LastCutEdgeLeadPoint lastCutEdgeLeadPoint_0) => lastCutEdgeLeadPoint_0.OriginalDrawObject.Id.Equals(string_0, StringComparison.InvariantCultureIgnoreCase));
                    }
                    return leadPoint_0.OriginalDrawObject.Id.Equals(string_0, StringComparison.InvariantCultureIgnoreCase);
                }

                public bool method_1(LastCutEdgeLeadPoint lastCutEdgeLeadPoint_0)
                {
                    return lastCutEdgeLeadPoint_0.OriginalDrawObject.Id.Equals(string_0, StringComparison.InvariantCultureIgnoreCase);
                }
            }

            public Class2061 class2061_0;

            public List<LeadPoint> list_0;

            public int int_0;

            public List<string> list_1;

            public void method_0(CloseShapeTool closeShapeTool_0)
            {
                int_0++;
                list_1.Add(closeShapeTool_0.Id);
            }

            public void method_1(CloseShapeTool closeShapeTool_0)
            {
                int_0++;
                list_1.Add(closeShapeTool_0.Id);
            }
        }

        public static bool IsValidToExport(CamCanvas canvas)
        {
            if (!canvas.IsToolPathCurrent)
            {
                Common.ShowMessage(CommonFunction.GetUIMessage("GENERATE_TOOLPATH_BEFORE_EXPORT_FILE"),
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
            List<LeadPoint> list = toolPath.Where((LeadPoint leadPoint_0) => !(leadPoint_0 is OriginLeadPoint) && !(leadPoint_0 is AutoOrderedCommonCutCloseShapeLeadPoint)).ToList();
            List<CAMShapeTool> source = geometry.OfType<CAMShapeTool>().ToList();
            if (source.Count > 0 && list.Count == 0)
            {
                return true;
            }

            List<CAMShapeTool> list2 = source.Where((CAMShapeTool cAMShapeTool) => cAMShapeTool.CommoncutGroupId == CommonConstants.DefaultCommonCutGroupId).ToList();
            List<CAMShapeTool> list3 = source.Where((CAMShapeTool cAMShapeTool) => cAMShapeTool.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId).ToList();
            if (list != null && list.Count > 0)
            {
                using List<CAMShapeTool>.Enumerator enumerator = list2.GetEnumerator();
                while (enumerator.MoveNext())
                {
                    Predicate<LeadPoint> predicate = null;
                    CAMShapeTool camshapeTool_0 = enumerator.Current;
                    predicate = (LeadPoint leadPoint_0) => leadPoint_0.CamShape != null && leadPoint_0.CamShape.UniqueID.Equals(camshapeTool_0.UniqueID, StringComparison.InvariantCultureIgnoreCase);
                    List<LeadPoint> list_0 = list.FindAll(predicate);
                    int int_0 = 0;
                    List<string> list_1 = new();
                    CloseShapeTool closedShapeOuterLayer = camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer;
                    bool flag2 = LeadHelper.smethod_43(closedShapeOuterLayer);
                    bool flag3 = LeadPoint.smethod_3(closedShapeOuterLayer);
                    if (flag2)
                    {
                        bool flag4 = true;
                        if (closedShapeOuterLayer.CloseShapeParam.DrawingObjects.Any((IDrawObject idrawObject_0) => idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.CommonCutConsider || idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.CommoncutIgnore))
                        {
                            flag4 = closedShapeOuterLayer.CloseShapeParam.DrawingObjects.Any((IDrawObject idrawObject_0) => idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.CommonCutConsider);
                        }
                        if (flag4)
                        {
                            int_0++;
                            list_1.Add(closedShapeOuterLayer.Id);
                        }
                    }
                    bool flag5 = true;
                    bool flag6 = true;
                    if (flag3 && BevelShapeHelper.IsBevelAppliedOnEdges(closedShapeOuterLayer))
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
                        if (flag2 = LeadHelper.smethod_43(item))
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
                    camshapeTool_0.CAMShapeParam.MarkingShapes.ForEach((CloseShapeTool closeShapeTool_0) =>
                    {
                        int_0++;
                        list_1.Add(closeShapeTool_0.Id);
                    });
                    camshapeTool_0.CAMShapeParam.OpenShapes.ForEach((CloseShapeTool closeShapeTool_0) =>
                    {
                        int_0++;
                        list_1.Add(closeShapeTool_0.Id);
                    });
                    if (list_1.Any((string string_0) => Enumerable.Count(list_0, (LeadPoint leadPoint_0) =>
                    {
                        if (leadPoint_0 is LastCutCloseShapeLeadPoint)
                        {
                            LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint = leadPoint_0 as LastCutCloseShapeLeadPoint;
                            return lastCutCloseShapeLeadPoint.LastCutEdgeLeadPoints.Any((LastCutEdgeLeadPoint lastCutEdgeLeadPoint_0) => lastCutEdgeLeadPoint_0.OriginalDrawObject.Id.Equals(string_0, StringComparison.InvariantCultureIgnoreCase));
                        }
                        return leadPoint_0.OriginalDrawObject.Id.Equals(string_0, StringComparison.InvariantCultureIgnoreCase);
                    }) == 0))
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
                        Predicate<LeadPoint> predicate2 = null;
                        CAMShapeTool camshapeTool_1 = enumerator5.Current;
                        predicate2 = (LeadPoint leadPoint_0) => leadPoint_0.CamShape != null && leadPoint_0.CamShape.UniqueID.Equals(camshapeTool_1.UniqueID, StringComparison.InvariantCultureIgnoreCase);
                        List<LeadPoint> list_2 = list.FindAll(predicate2);
                        int int_1 = 0;
                        List<string> list_3 = new();
                        List<CloseShapeTool> closedShapeInnerObjects2 = camshapeTool_1.CAMShapeParam.ClosedShapeInnerObjects;
                        foreach (CloseShapeTool item2 in closedShapeInnerObjects2)
                        {
                            if (LeadHelper.smethod_43(item2))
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
                        camshapeTool_1.CAMShapeParam.MarkingShapes.ForEach((CloseShapeTool closeShapeTool_0) =>
                        {
                            int_1++;
                            list_3.Add(closeShapeTool_0.Id);
                        });
                        camshapeTool_1.CAMShapeParam.OpenShapes.ForEach((CloseShapeTool closeShapeTool_0) =>
                        {
                            int_1++;
                            list_3.Add(closeShapeTool_0.Id);
                        });
                        if (list_3.Any((string string_0) => Enumerable.Count(list_2, (LeadPoint leadPoint_0) =>
                        {
                            if (leadPoint_0 is LastCutCloseShapeLeadPoint)
                            {
                                LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint = leadPoint_0 as LastCutCloseShapeLeadPoint;
                                return lastCutCloseShapeLeadPoint.LastCutEdgeLeadPoints.Any((LastCutEdgeLeadPoint lastCutEdgeLeadPoint_0) => lastCutEdgeLeadPoint_0.OriginalDrawObject.Id.Equals(string_0, StringComparison.InvariantCultureIgnoreCase));
                            }
                            return leadPoint_0.OriginalDrawObject.Id.Equals(string_0, StringComparison.InvariantCultureIgnoreCase);
                        }) == 0))
                        {
                            flag = true;
                            break;
                        }
                    }
                }
                if (!flag)
                {
                    List<LeadPoint> list4 = toolPath.Where((LeadPoint leadPoint_0) => leadPoint_0 is AutoOrderedCommonCutCloseShapeLeadPoint).ToList();
                    if (list4 != null && list4.Count > 0)
                    {
                        List<LeadPoint> list5 = list4.Where((LeadPoint leadPoint_0) => (leadPoint_0 as AutoOrderedCommonCutCloseShapeLeadPoint).IsSliceCut).ToList();
                        List<LeadPoint> list6 = list4.Where((LeadPoint leadPoint_0) => !(leadPoint_0 as AutoOrderedCommonCutCloseShapeLeadPoint).IsSliceCut).ToList();
                        if (list6 != null && list6.Count > 0)
                        {
                            using List<CAMShapeTool>.Enumerator enumerator7 = list3.ToList().GetEnumerator();
                            while (enumerator7.MoveNext())
                            {
                                Func<LeadPoint, bool> func = null;
                                CAMShapeTool camshapeTool_2 = enumerator7.Current;
                                func = (LeadPoint leadPoint_0) => leadPoint_0.CamShape != null && leadPoint_0.CamShape.UniqueID.Equals(camshapeTool_2.UniqueID, StringComparison.InvariantCultureIgnoreCase);
                                LeadPoint leadPoint = list6.FirstOrDefault(func);
                                if (leadPoint != null)
                                {
                                    CloseShapeTool closedShapeOuterLayer2 = camshapeTool_2.CAMShapeParam.ClosedShapeOuterLayer;
                                    if (!leadPoint.OriginalDrawObject.Id.Equals(closedShapeOuterLayer2.Id, StringComparison.InvariantCultureIgnoreCase))
                                    {
                                        flag = true;
                                        break;
                                    }
                                    list3.Remove(camshapeTool_2);
                                }
                            }
                        }
                        if (!flag && list5 != null && list5.Count > 0)
                        {
                            foreach (LeadPoint item3 in list5)
                            {
                                CAMShapeTool camshapeTool_3 = item3.CamShape;
                                if (camshapeTool_3 != null)
                                {
                                    list3.RemoveAll((CAMShapeTool cAMShapeTool) => cAMShapeTool.CommoncutGroupId == camshapeTool_3.CommoncutGroupId);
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
