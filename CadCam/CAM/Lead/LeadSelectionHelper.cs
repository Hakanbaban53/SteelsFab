using System.Collections.Generic;
using System.Linq;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.Canvases;

namespace SteelsCAM.CadCam.CAM.Lead
{
    public class LeadSelectionHelper
    {
        public static SelectedLeadPoint GetLeadPoint(CamCanvas wpfcamCanvas_0, UnitPoint unitPoint_0)
        {
            if (wpfcamCanvas_0 == null)
            {
                return null;
            }
            SelectedLeadPoint leadPoint = GetLeadPoint(wpfcamCanvas_0, wpfcamCanvas_0.ToolPath, unitPoint_0);
            if (leadPoint != null)
            {
                return leadPoint;
            }
            return null;
        }

        public static SelectedLeadPoint GetLeadPoint(CamCanvas wpfcamCanvas_0, ToolPath toolPath_0, UnitPoint unitPoint_0)
        {
            if (wpfcamCanvas_0 == null)
            {
                return null;
            }
            if (!smethod_1(toolPath_0))
            {
                return null;
            }
            return smethod_2(wpfcamCanvas_0, toolPath_0, unitPoint_0);
        }

        public static SelectedLeadPoint GetLeadPointBasedOnLeadDrawingObjects(CamCanvas wpfcamCanvas_0, UnitPoint unitPoint_0)
        {
            if (wpfcamCanvas_0 == null)
            {
                return null;
            }
            SelectedLeadPoint leadPointBasedOnLeadDrawingObjects = GetLeadPointBasedOnLeadDrawingObjects(wpfcamCanvas_0, wpfcamCanvas_0.ToolPath, unitPoint_0);
            if (leadPointBasedOnLeadDrawingObjects != null)
            {
                return leadPointBasedOnLeadDrawingObjects;
            }
            return null;
        }

        public static SelectedLeadPoint GetLeadPointBasedOnLeadDrawingObjects(CamCanvas wpfcamCanvas_0, ToolPath toolPath_0, UnitPoint unitPoint_0)
        {
            if (wpfcamCanvas_0 == null)
            {
                return null;
            }
            if (!smethod_1(toolPath_0))
            {
                return null;
            }
            return smethod_3(wpfcamCanvas_0, toolPath_0, unitPoint_0);
        }

        public static SelectedLeadPoint GetLeadPointBasedOnPiercingHole(CamCanvas wpfcamCanvas_0, UnitPoint unitPoint_0)
        {
            if (wpfcamCanvas_0 == null)
            {
                return null;
            }
            SelectedLeadPoint leadPointBasedOnPiercingHole = GetLeadPointBasedOnPiercingHole(wpfcamCanvas_0, wpfcamCanvas_0.ToolPath, unitPoint_0);
            if (leadPointBasedOnPiercingHole != null)
            {
                return leadPointBasedOnPiercingHole;
            }
            return null;
        }

        public static SelectedLeadPoint GetLeadPointBasedOnPiercingHole(CamCanvas wpfcamCanvas_0, ToolPath toolPath_0, UnitPoint unitPoint_0)
        {
            if (wpfcamCanvas_0 == null)
            {
                return null;
            }
            if (!smethod_1(toolPath_0))
            {
                return null;
            }
            return smethod_4(wpfcamCanvas_0, toolPath_0, unitPoint_0);
        }

        internal static ShapeFinder.Class2133 smethod_0(SelectedLeadPoint selectedLeadPoint_0, UnitPoint unitPoint_0)
        {
            if (selectedLeadPoint_0 == null)
            {
                return null;
            }
            double double_ = 0.0;
            IDrawObject idrawObject_ = null;
            CAMShapeTool camShape = selectedLeadPoint_0.LeadPoint.CamShape;
            BevelCuttingType bevelCuttingType_ = BevelCuttingType.Side;
            IDrawObject drawObject;
            if (selectedLeadPoint_0.LeadPoint is BevelCloseShapeLeadPoint)
            {
                bevelCuttingType_ = selectedLeadPoint_0.Type;
                drawObject = selectedLeadPoint_0.LeadPoint.OriginalDrawObject;
                idrawObject_ = (selectedLeadPoint_0.LeadPoint as BevelCloseShapeLeadPoint).OriginalSideCloseShape;
            }
            else if (selectedLeadPoint_0.LeadPoint is LastCutCloseShapeLeadPoint)
            {
                bevelCuttingType_ = selectedLeadPoint_0.ChildLeadPoint.Type;
                CloseShapeTool closeShapeTool = selectedLeadPoint_0.LeadPoint.OriginalDrawObject as CloseShapeTool;
                if (selectedLeadPoint_0.ChildLeadPoint.Type == BevelCuttingType.Top)
                {
                    drawObject = closeShapeTool.TopBevelCloseShape;
                    if (drawObject == null)
                    {
                        drawObject = closeShapeTool;
                    }
                }
                else if (selectedLeadPoint_0.ChildLeadPoint.Type == BevelCuttingType.Bottom)
                {
                    drawObject = closeShapeTool.BottomBevelCloseShape;
                    if (drawObject == null)
                    {
                        drawObject = closeShapeTool;
                    }
                }
                else
                {
                    drawObject = closeShapeTool;
                }
                idrawObject_ = (selectedLeadPoint_0.LeadPoint as LastCutCloseShapeLeadPoint).OriginalSideCloseShape;
            }
            else
            {
                drawObject = selectedLeadPoint_0.LeadPoint.OriginalDrawObject;
            }
            bool bool_ = !(selectedLeadPoint_0.LeadPoint.OriginalDrawObject as CloseShapeTool).IsOuterShape;
            return new ShapeFinder.Class2133(drawObject, unitPoint_0, camShape, double_, bool_, bevelCuttingType_, idrawObject_);
        }

        public static SelectedLeadPoint ConvertLeadPointToSelectedLeadPoint(SelectedLeadPoint selectedLeadPoint_0, LeadPoint leadPoint_0, ToolPath toolPath_0, CamCanvas wpfcamCanvas_0)
        {
            if (selectedLeadPoint_0 == null)
            {
                return null;
            }
            if (selectedLeadPoint_0.OriginalLeadPoint is BevelCloseShapeLeadPoint && leadPoint_0 is BevelCloseShapeLeadPoint)
            {
                BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint = leadPoint_0 as BevelCloseShapeLeadPoint;
                bool flag = smethod_30(bevelCloseShapeLeadPoint);
                bool flag2 = smethod_30(selectedLeadPoint_0.LeadPoint as BevelCloseShapeLeadPoint);
                if (flag && !flag2)
                {
                    return null;
                }
                if (!flag && flag2)
                {
                    return null;
                }
                if (flag && flag2)
                {
                    flag = true;
                }
                for (int i = 0; i < bevelCloseShapeLeadPoint.BevelLeadPoints.Count; i++)
                {
                    BevelLeadPoint bevelLeadPoint = bevelCloseShapeLeadPoint.BevelLeadPoints[i];
                    if (!flag || LeadHelper.smethod_84(selectedLeadPoint_0.ChildLeadPoint, bevelLeadPoint))
                    {
                        if (!selectedLeadPoint_0.IsLeadOutSelected)
                        {
                            return smethod_12(toolPath_0, bevelCloseShapeLeadPoint, bevelLeadPoint, i);
                        }
                        return smethod_13(toolPath_0, bevelCloseShapeLeadPoint, bevelLeadPoint, i);
                    }
                }
            }
            else if (selectedLeadPoint_0.OriginalLeadPoint is LastCutCloseShapeLeadPoint && leadPoint_0 is LastCutCloseShapeLeadPoint)
            {
                LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint = leadPoint_0 as LastCutCloseShapeLeadPoint;
                for (int j = 0; j < lastCutCloseShapeLeadPoint.LastCutEdgeLeadPoints.Count; j++)
                {
                    LastCutEdgeLeadPoint lastCutEdgeLeadPoint = lastCutCloseShapeLeadPoint.LastCutEdgeLeadPoints[j];
                    if (selectedLeadPoint_0.ChildLeadPoint.Type == lastCutEdgeLeadPoint.Type && (selectedLeadPoint_0.ChildLeadPoint as LastCutEdgeLeadPoint).HasLastCut == lastCutEdgeLeadPoint.HasLastCut)
                    {
                        if (!selectedLeadPoint_0.IsLeadOutSelected)
                        {
                            return smethod_16(toolPath_0, lastCutCloseShapeLeadPoint, lastCutEdgeLeadPoint, j);
                        }
                        return smethod_17(toolPath_0, lastCutCloseShapeLeadPoint, lastCutEdgeLeadPoint, j);
                    }
                }
            }
            else if (selectedLeadPoint_0.OriginalLeadPoint is MicroJointCloseShapeLeadPoint && leadPoint_0 is MicroJointCloseShapeLeadPoint)
            {
                MicroJointCloseShapeLeadPoint microJointCloseShapeLeadPoint = leadPoint_0 as MicroJointCloseShapeLeadPoint;
                for (int k = 0; k < microJointCloseShapeLeadPoint.MicroJointLeadPoints.Count; k++)
                {
                    MicroJointLeadPoint microJointLeadPoint = microJointCloseShapeLeadPoint.MicroJointLeadPoints[k];
                    if ((selectedLeadPoint_0.ChildLeadPoint.OriginalDrawObject as CloseShapeTool).IsOuterShape)
                    {
                        if (!LeadHelper.smethod_85(selectedLeadPoint_0.ChildLeadPoint, microJointLeadPoint, selectedLeadPoint_0.OriginalChildLeadPoint.LeadInPoint, wpfcamCanvas_0))
                        {
                            continue;
                        }
                    }
                    else
                    {
                        CloseShapeTool closeShapeTool_ = selectedLeadPoint_0.OriginalLeadPoint.OriginalDrawObject as CloseShapeTool;
                        CloseShapeTool closeShapeTool_2 = microJointCloseShapeLeadPoint.OriginalDrawObject as CloseShapeTool;
                        if (!LeadHelper.smethod_86(microJointLeadPoint, closeShapeTool_, closeShapeTool_2, selectedLeadPoint_0.OriginalChildLeadPoint.LeadInPoint, wpfcamCanvas_0))
                        {
                            continue;
                        }
                    }
                    if (!selectedLeadPoint_0.IsLeadOutSelected)
                    {
                        return smethod_20(toolPath_0, microJointCloseShapeLeadPoint, microJointLeadPoint, k);
                    }
                    return smethod_21(toolPath_0, microJointCloseShapeLeadPoint, microJointLeadPoint, k);
                }
            }
            else if (selectedLeadPoint_0.OriginalLeadPoint is CutEdgeNotCutEdgeCloseShapeLeadPoint && leadPoint_0 is CutEdgeNotCutEdgeCloseShapeLeadPoint)
            {
                CutEdgeNotCutEdgeCloseShapeLeadPoint cutEdgeNotCutEdgeCloseShapeLeadPoint = leadPoint_0 as CutEdgeNotCutEdgeCloseShapeLeadPoint;
                for (int l = 0; l < cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints.Count; l++)
                {
                    CutEdgeNotCutEdgeLeadPoint cutEdgeNotCutEdgeLeadPoint = cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints[l];
                    if ((selectedLeadPoint_0.ChildLeadPoint.OriginalDrawObject as CloseShapeTool).IsOuterShape)
                    {
                        if (!LeadHelper.smethod_85(selectedLeadPoint_0.ChildLeadPoint, cutEdgeNotCutEdgeLeadPoint, selectedLeadPoint_0.OriginalChildLeadPoint.LeadInPoint, wpfcamCanvas_0))
                        {
                            continue;
                        }
                    }
                    else
                    {
                        CloseShapeTool closeShapeTool_3 = selectedLeadPoint_0.OriginalLeadPoint.OriginalDrawObject as CloseShapeTool;
                        CloseShapeTool closeShapeTool_4 = cutEdgeNotCutEdgeCloseShapeLeadPoint.OriginalDrawObject as CloseShapeTool;
                        if (!LeadHelper.smethod_86(cutEdgeNotCutEdgeLeadPoint, closeShapeTool_3, closeShapeTool_4, selectedLeadPoint_0.OriginalChildLeadPoint.LeadInPoint, wpfcamCanvas_0))
                        {
                            continue;
                        }
                    }
                    if (!selectedLeadPoint_0.IsLeadOutSelected)
                    {
                        return smethod_28(toolPath_0, cutEdgeNotCutEdgeCloseShapeLeadPoint, cutEdgeNotCutEdgeLeadPoint, l);
                    }
                    return smethod_29(toolPath_0, cutEdgeNotCutEdgeCloseShapeLeadPoint, cutEdgeNotCutEdgeLeadPoint, l);
                }
            }
            else
            {
                if (!(selectedLeadPoint_0.OriginalLeadPoint is AutoOrderedCommonCutCloseShapeLeadPoint) || !(leadPoint_0 is AutoOrderedCommonCutCloseShapeLeadPoint))
                {
                    if (!selectedLeadPoint_0.IsLeadOutSelected)
                    {
                        return smethod_8(toolPath_0, leadPoint_0);
                    }
                    return smethod_9(toolPath_0, leadPoint_0);
                }
                AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint = leadPoint_0 as AutoOrderedCommonCutCloseShapeLeadPoint;
                for (int m = 0; m < autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints.Count; m++)
                {
                    AutoOrderedCommonCutLeadPoint autoOrderedCommonCutLeadPoint = autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints[m];
                    if (!autoOrderedCommonCutCloseShapeLeadPoint.IsSliceCut)
                    {
                        if (!LeadHelper.smethod_84(selectedLeadPoint_0.ChildLeadPoint, autoOrderedCommonCutLeadPoint))
                        {
                            continue;
                        }
                    }
                    else if (!ShapeHelper.smethod_95(selectedLeadPoint_0.ChildLeadPoint.OriginalDrawObject as CloseShapeTool, autoOrderedCommonCutLeadPoint.OriginalDrawObject as CloseShapeTool))
                    {
                        continue;
                    }
                    if (!selectedLeadPoint_0.IsLeadOutSelected)
                    {
                        return smethod_24(toolPath_0, autoOrderedCommonCutCloseShapeLeadPoint, autoOrderedCommonCutLeadPoint, m);
                    }
                    return smethod_25(toolPath_0, autoOrderedCommonCutCloseShapeLeadPoint, autoOrderedCommonCutLeadPoint, m);
                }
            }
            return null;
        }

        private static bool smethod_1(ToolPath toolPath_0)
        {
            if (toolPath_0.Count < 2)
            {
                return false;
            }
            return true;
        }

        private static SelectedLeadPoint smethod_2(CamCanvas wpfcamCanvas_0, ToolPath toolPath_0, UnitPoint unitPoint_0)
        {
            int num = 0;
            SelectedLeadPoint selectedLeadPoint7;
            while (true)
            {
                if (num < toolPath_0.Count)
                {
                    LeadPoint leadPoint = toolPath_0[num];
                    if (leadPoint.LeadInObject != null && leadPoint.LeadOutObject != null)
                    {
                        if (leadPoint is BevelCloseShapeLeadPoint)
                        {
                            SelectedLeadPoint selectedLeadPoint = smethod_10(wpfcamCanvas_0, toolPath_0, leadPoint as BevelCloseShapeLeadPoint, unitPoint_0);
                            if (selectedLeadPoint != null)
                            {
                                return selectedLeadPoint;
                            }
                        }
                        else if (leadPoint is LastCutCloseShapeLeadPoint)
                        {
                            SelectedLeadPoint selectedLeadPoint2 = smethod_14(wpfcamCanvas_0, toolPath_0, leadPoint as LastCutCloseShapeLeadPoint, unitPoint_0);
                            if (selectedLeadPoint2 != null)
                            {
                                return selectedLeadPoint2;
                            }
                        }
                        else if (leadPoint is MicroJointCloseShapeLeadPoint)
                        {
                            SelectedLeadPoint selectedLeadPoint3 = smethod_18(wpfcamCanvas_0, toolPath_0, leadPoint as MicroJointCloseShapeLeadPoint, unitPoint_0);
                            if (selectedLeadPoint3 != null)
                            {
                                return selectedLeadPoint3;
                            }
                        }
                        else if (leadPoint is CutEdgeNotCutEdgeCloseShapeLeadPoint)
                        {
                            SelectedLeadPoint selectedLeadPoint4 = smethod_26(wpfcamCanvas_0, toolPath_0, leadPoint as CutEdgeNotCutEdgeCloseShapeLeadPoint, unitPoint_0);
                            if (selectedLeadPoint4 != null)
                            {
                                return selectedLeadPoint4;
                            }
                        }
                        else if (leadPoint is AutoOrderedCommonCutCloseShapeLeadPoint)
                        {
                            SelectedLeadPoint selectedLeadPoint5 = smethod_22(wpfcamCanvas_0, toolPath_0, leadPoint as AutoOrderedCommonCutCloseShapeLeadPoint, unitPoint_0);
                            if (selectedLeadPoint5 != null)
                            {
                                return selectedLeadPoint5;
                            }
                        }
                        else if (!(leadPoint is OpenShapeLeadPoint) && leadPoint is MarkingShapeLeadPoint)
                        {
                            SelectedLeadPoint selectedLeadPoint6 = smethod_7(wpfcamCanvas_0, toolPath_0, leadPoint, unitPoint_0);
                            if (selectedLeadPoint6 != null)
                            {
                                return selectedLeadPoint6;
                            }
                        }
                        else
                        {
                            selectedLeadPoint7 = smethod_6(wpfcamCanvas_0, toolPath_0, leadPoint, unitPoint_0);
                            if (selectedLeadPoint7 != null)
                            {
                                break;
                            }
                        }
                    }
                    num++;
                    continue;
                }
                return null;
            }
            return selectedLeadPoint7;
        }

        private static SelectedLeadPoint smethod_3(CamCanvas wpfcamCanvas_0, ToolPath toolPath_0, UnitPoint unitPoint_0)
        {
            int num = 0;
            SelectedLeadPoint selectedLeadPoint6;
            while (true)
            {
                if (num < toolPath_0.Count)
                {
                    LeadPoint leadPoint = toolPath_0[num];
                    if (!(leadPoint is OriginLeadPoint))
                    {
                        if (leadPoint is BevelCloseShapeLeadPoint)
                        {
                            SelectedLeadPoint selectedLeadPoint = smethod_11(wpfcamCanvas_0, toolPath_0, leadPoint as BevelCloseShapeLeadPoint, unitPoint_0);
                            if (selectedLeadPoint != null)
                            {
                                return selectedLeadPoint;
                            }
                        }
                        else if (leadPoint is LastCutCloseShapeLeadPoint)
                        {
                            SelectedLeadPoint selectedLeadPoint2 = smethod_15(wpfcamCanvas_0, toolPath_0, leadPoint as LastCutCloseShapeLeadPoint, unitPoint_0);
                            if (selectedLeadPoint2 != null)
                            {
                                return selectedLeadPoint2;
                            }
                        }
                        else if (leadPoint is MicroJointCloseShapeLeadPoint)
                        {
                            SelectedLeadPoint selectedLeadPoint3 = smethod_19(wpfcamCanvas_0, toolPath_0, leadPoint as MicroJointCloseShapeLeadPoint, unitPoint_0);
                            if (selectedLeadPoint3 != null)
                            {
                                return selectedLeadPoint3;
                            }
                        }
                        else if (leadPoint is CutEdgeNotCutEdgeCloseShapeLeadPoint)
                        {
                            SelectedLeadPoint selectedLeadPoint4 = smethod_27(wpfcamCanvas_0, toolPath_0, leadPoint as CutEdgeNotCutEdgeCloseShapeLeadPoint, unitPoint_0);
                            if (selectedLeadPoint4 != null)
                            {
                                return selectedLeadPoint4;
                            }
                        }
                        else if (leadPoint is AutoOrderedCommonCutCloseShapeLeadPoint)
                        {
                            SelectedLeadPoint selectedLeadPoint5 = smethod_23(wpfcamCanvas_0, toolPath_0, leadPoint as AutoOrderedCommonCutCloseShapeLeadPoint, unitPoint_0);
                            if (selectedLeadPoint5 != null)
                            {
                                return selectedLeadPoint5;
                            }
                        }
                        else if (leadPoint.DrawObjects != null && leadPoint.DrawObjects.Count != 0)
                        {
                            selectedLeadPoint6 = smethod_7(wpfcamCanvas_0, toolPath_0, leadPoint, unitPoint_0);
                            if (selectedLeadPoint6 != null)
                            {
                                break;
                            }
                        }
                    }
                    num++;
                    continue;
                }
                return null;
            }
            return selectedLeadPoint6;
        }

        public static SelectedLeadPoint FindLeadPointBasedOnLeadPointOnly(CamCanvas wpfcamCanvas_0, ToolPath toolPath_0, UnitPoint unitPoint_0)
        {
            int num = 0;
            SelectedLeadPoint selectedLeadPoint6;
            while (true)
            {
                if (num < toolPath_0.Count)
                {
                    LeadPoint leadPoint = toolPath_0[num];
                    if (leadPoint is BevelCloseShapeLeadPoint)
                    {
                        SelectedLeadPoint selectedLeadPoint = smethod_11(wpfcamCanvas_0, toolPath_0, leadPoint as BevelCloseShapeLeadPoint, unitPoint_0);
                        if (selectedLeadPoint != null)
                        {
                            return selectedLeadPoint;
                        }
                    }
                    else if (leadPoint is LastCutCloseShapeLeadPoint)
                    {
                        SelectedLeadPoint selectedLeadPoint2 = smethod_15(wpfcamCanvas_0, toolPath_0, leadPoint as LastCutCloseShapeLeadPoint, unitPoint_0);
                        if (selectedLeadPoint2 != null)
                        {
                            return selectedLeadPoint2;
                        }
                    }
                    else if (leadPoint is MicroJointCloseShapeLeadPoint)
                    {
                        SelectedLeadPoint selectedLeadPoint3 = smethod_19(wpfcamCanvas_0, toolPath_0, leadPoint as MicroJointCloseShapeLeadPoint, unitPoint_0);
                        if (selectedLeadPoint3 != null)
                        {
                            return selectedLeadPoint3;
                        }
                    }
                    else if (leadPoint is CutEdgeNotCutEdgeCloseShapeLeadPoint)
                    {
                        SelectedLeadPoint selectedLeadPoint4 = smethod_27(wpfcamCanvas_0, toolPath_0, leadPoint as CutEdgeNotCutEdgeCloseShapeLeadPoint, unitPoint_0);
                        if (selectedLeadPoint4 != null)
                        {
                            return selectedLeadPoint4;
                        }
                    }
                    else if (leadPoint is AutoOrderedCommonCutCloseShapeLeadPoint)
                    {
                        SelectedLeadPoint selectedLeadPoint5 = smethod_23(wpfcamCanvas_0, toolPath_0, leadPoint as AutoOrderedCommonCutCloseShapeLeadPoint, unitPoint_0);
                        if (selectedLeadPoint5 != null)
                        {
                            return selectedLeadPoint5;
                        }
                    }
                    else
                    {
                        selectedLeadPoint6 = smethod_7(wpfcamCanvas_0, toolPath_0, leadPoint, unitPoint_0);
                        if (selectedLeadPoint6 != null)
                        {
                            break;
                        }
                    }
                    num++;
                    continue;
                }
                return null;
            }
            return selectedLeadPoint6;
        }

        public static LeadPoint FindBevelCloseShapeLeadpointBasedOnMousepoint(CamCanvas wpfcamCanvas_0, BevelCuttingType bevelCuttingType_0, UnitPoint unitPoint_0)
        {
            ToolPath toolPath = wpfcamCanvas_0.ToolPath;
            for (int i = 0; i < toolPath.Count; i++)
            {
                LeadPoint leadPoint = toolPath[i];
                if (leadPoint == null || leadPoint is OriginLeadPoint || !(leadPoint is BevelCloseShapeLeadPoint))
                {
                    continue;
                }
                BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint = leadPoint as BevelCloseShapeLeadPoint;
                if (bevelCuttingType_0 != bevelCloseShapeLeadPoint.Type || !(bevelCloseShapeLeadPoint.OriginalDrawObject is CloseShapeTool closeShapeTool))
                {
                    continue;
                }
                foreach (IDrawObject drawingObject in closeShapeTool.CloseShapeParam.DrawingObjects)
                {
                    if (drawingObject.PointInObject(wpfcamCanvas_0, unitPoint_0))
                    {
                        return leadPoint;
                    }
                }
            }
            return null;
        }

        private static SelectedLeadPoint smethod_4(CamCanvas wpfcamCanvas_0, ToolPath toolPath_0, UnitPoint unitPoint_0)
        {
            double hitWidth = wpfcamCanvas_0.CoOrdinateSys.GetHitWidth();
            int num = 0;
            SelectedLeadPoint selectedLeadPoint6;
            while (true)
            {
                if (num < toolPath_0.Count)
                {
                    LeadPoint leadPoint = toolPath_0[num];
                    if (leadPoint != null && !(leadPoint is OriginLeadPoint))
                    {
                        if (leadPoint is BevelCloseShapeLeadPoint)
                        {
                            if (leadPoint is BevelCloseShapeLeadPoint { BevelLeadPoints: { Count: not 0 } bevelLeadPoints } bevelCloseShapeLeadPoint)
                            {
                                for (int i = 0; i < bevelLeadPoints.Count; i++)
                                {
                                    BevelLeadPoint bevelLeadPoint = bevelLeadPoints[i];
                                    if (smethod_5(bevelLeadPoint, unitPoint_0))
                                    {
                                        SelectedLeadPoint selectedLeadPoint = smethod_12(toolPath_0, bevelCloseShapeLeadPoint, bevelLeadPoint, i);
                                        if (selectedLeadPoint != null)
                                        {
                                            return selectedLeadPoint;
                                        }
                                    }
                                }
                            }
                        }
                        else if (leadPoint is LastCutCloseShapeLeadPoint)
                        {
                            if (leadPoint is LastCutCloseShapeLeadPoint { LastCutEdgeLeadPoints: { Count: not 0 } lastCutEdgeLeadPoints } lastCutCloseShapeLeadPoint)
                            {
                                for (int j = 0; j < lastCutEdgeLeadPoints.Count; j++)
                                {
                                    LastCutEdgeLeadPoint lastCutEdgeLeadPoint = lastCutEdgeLeadPoints[j];
                                    if (smethod_5(lastCutEdgeLeadPoint, unitPoint_0))
                                    {
                                        SelectedLeadPoint selectedLeadPoint2 = smethod_16(toolPath_0, lastCutCloseShapeLeadPoint, lastCutEdgeLeadPoint, j);
                                        if (selectedLeadPoint2 != null)
                                        {
                                            return selectedLeadPoint2;
                                        }
                                    }
                                }
                            }
                        }
                        else if (leadPoint is MicroJointCloseShapeLeadPoint)
                        {
                            if (leadPoint is MicroJointCloseShapeLeadPoint { MicroJointLeadPoints: { Count: not 0 } microJointLeadPoints } microJointCloseShapeLeadPoint)
                            {
                                for (int k = 0; k < microJointLeadPoints.Count; k++)
                                {
                                    MicroJointLeadPoint microJointLeadPoint = microJointLeadPoints[k];
                                    if (smethod_5(microJointLeadPoint, unitPoint_0))
                                    {
                                        SelectedLeadPoint selectedLeadPoint3 = smethod_20(toolPath_0, microJointCloseShapeLeadPoint, microJointLeadPoint, k);
                                        if (selectedLeadPoint3 != null)
                                        {
                                            return selectedLeadPoint3;
                                        }
                                    }
                                }
                            }
                        }
                        else if (leadPoint is CutEdgeNotCutEdgeCloseShapeLeadPoint)
                        {
                            if (leadPoint is CutEdgeNotCutEdgeCloseShapeLeadPoint { CutEdgeNotCutEdgeLeadPoints: { Count: not 0 } cutEdgeNotCutEdgeLeadPoints } cutEdgeNotCutEdgeCloseShapeLeadPoint)
                            {
                                for (int l = 0; l < cutEdgeNotCutEdgeLeadPoints.Count; l++)
                                {
                                    CutEdgeNotCutEdgeLeadPoint cutEdgeNotCutEdgeLeadPoint = cutEdgeNotCutEdgeLeadPoints[l];
                                    if (smethod_5(cutEdgeNotCutEdgeLeadPoint, unitPoint_0))
                                    {
                                        SelectedLeadPoint selectedLeadPoint4 = smethod_28(toolPath_0, cutEdgeNotCutEdgeCloseShapeLeadPoint, cutEdgeNotCutEdgeLeadPoint, l);
                                        if (selectedLeadPoint4 != null)
                                        {
                                            return selectedLeadPoint4;
                                        }
                                    }
                                }
                            }
                        }
                        else if (leadPoint is AutoOrderedCommonCutCloseShapeLeadPoint)
                        {
                            if (leadPoint is AutoOrderedCommonCutCloseShapeLeadPoint { AutoOrderedCommonCutLeadPoints: { Count: not 0 } autoOrderedCommonCutLeadPoints } autoOrderedCommonCutCloseShapeLeadPoint)
                            {
                                for (int m = 0; m < autoOrderedCommonCutLeadPoints.Count; m++)
                                {
                                    AutoOrderedCommonCutLeadPoint autoOrderedCommonCutLeadPoint = autoOrderedCommonCutLeadPoints[m];
                                    if (smethod_5(autoOrderedCommonCutLeadPoint, unitPoint_0))
                                    {
                                        SelectedLeadPoint selectedLeadPoint5 = smethod_24(toolPath_0, autoOrderedCommonCutCloseShapeLeadPoint, autoOrderedCommonCutLeadPoint, m);
                                        if (selectedLeadPoint5 != null)
                                        {
                                            return selectedLeadPoint5;
                                        }
                                    }
                                }
                            }
                        }
                        else if (smethod_5(leadPoint, unitPoint_0))
                        {
                            selectedLeadPoint6 = smethod_8(toolPath_0, leadPoint);
                            if (selectedLeadPoint6 != null)
                            {
                                break;
                            }
                        }
                    }
                    num++;
                    continue;
                }
                return null;
            }
            return selectedLeadPoint6;
        }

        private static bool smethod_5(LeadPoint leadPoint_0, UnitPoint unitPoint_0)
        {
            if (leadPoint_0 == null)
            {
                return false;
            }
            return CircleHelper.IsPointInsideCircle(leadPoint_0.PiercingHoleCenterPoint, leadPoint_0.PiercingHoleRadius, unitPoint_0);
        }

        private static SelectedLeadPoint smethod_6(CamCanvas wpfcamCanvas_0, ToolPath toolPath_0, LeadPoint leadPoint_0, UnitPoint unitPoint_0)
        {
            double hitWidth = wpfcamCanvas_0.CoOrdinateSys.GetHitWidth();
            if (!smethod_5(leadPoint_0, unitPoint_0) && !leadPoint_0.LeadInObject.PointInObject(wpfcamCanvas_0, unitPoint_0))
            {
                if (leadPoint_0.LeadOutObject.PointInObject(wpfcamCanvas_0, unitPoint_0))
                {
                    return smethod_9(toolPath_0, leadPoint_0);
                }
                return null;
            }
            return smethod_8(toolPath_0, leadPoint_0);
        }

        private static SelectedLeadPoint smethod_7(CamCanvas wpfcamCanvas_0, ToolPath toolPath_0, LeadPoint leadPoint_0, UnitPoint unitPoint_0)
        {
            if (leadPoint_0.DrawObjects != null && leadPoint_0.DrawObjects.Count != 0)
            {
                foreach (IDrawObject drawObject in leadPoint_0.DrawObjects)
                {
                    if (drawObject.PointInObject(wpfcamCanvas_0, unitPoint_0))
                    {
                        return smethod_8(toolPath_0, leadPoint_0);
                    }
                }
                return null;
            }
            return null;
        }

        private static SelectedLeadPoint smethod_8(ToolPath toolPath_0, LeadPoint leadPoint_0)
        {
            LeadPoint leadPoint = leadPoint_0.Clone() as LeadPoint;
            SelectedLeadPoint selectedLeadPoint = new();
            selectedLeadPoint.OriginalLeadPoint = leadPoint_0;
            selectedLeadPoint.LeadPoint = leadPoint;
            selectedLeadPoint.LeadObject = leadPoint.LeadInObject;
            selectedLeadPoint.IsLeadOutSelected = false;
            selectedLeadPoint.LeadPointIndex = toolPath_0.IndexOf(leadPoint_0);
            selectedLeadPoint.Type = leadPoint.Type;
            selectedLeadPoint.IsOuterCloseShapeLead = leadPoint_0.OriginalDrawObject != null && leadPoint_0.OriginalDrawObject is CloseShapeTool && (leadPoint_0.OriginalDrawObject as CloseShapeTool).IsOuterShape;
            return selectedLeadPoint;
        }

        private static SelectedLeadPoint smethod_9(ToolPath toolPath_0, LeadPoint leadPoint_0)
        {
            _ = leadPoint_0.OriginalDrawObject;
            LeadPoint leadPoint = leadPoint_0.Clone() as LeadPoint;
            SelectedLeadPoint selectedLeadPoint = new();
            selectedLeadPoint.OriginalLeadPoint = leadPoint_0;
            selectedLeadPoint.LeadPoint = leadPoint;
            selectedLeadPoint.LeadObject = leadPoint.LeadOutObject;
            selectedLeadPoint.IsLeadOutSelected = true;
            selectedLeadPoint.LeadPointIndex = toolPath_0.IndexOf(leadPoint_0);
            selectedLeadPoint.Type = leadPoint.Type;
            selectedLeadPoint.IsOuterCloseShapeLead = leadPoint_0.OriginalDrawObject != null && (leadPoint_0.OriginalDrawObject as CloseShapeTool).IsOuterShape;
            return selectedLeadPoint;
        }

        private static SelectedLeadPoint smethod_10(CamCanvas wpfcamCanvas_0, ToolPath toolPath_0, BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint_0, UnitPoint unitPoint_0)
        {
            double hitWidth = wpfcamCanvas_0.CoOrdinateSys.GetHitWidth();
            int num = 0;
            BevelLeadPoint bevelLeadPoint;
            while (true)
            {
                if (num < bevelCloseShapeLeadPoint_0.BevelLeadPoints.Count)
                {
                    bevelLeadPoint = bevelCloseShapeLeadPoint_0.BevelLeadPoints[num];
                    if (smethod_5(bevelLeadPoint, unitPoint_0) || bevelLeadPoint.LeadInObject.PointInObject(wpfcamCanvas_0, unitPoint_0))
                    {
                        break;
                    }
                    if (!bevelLeadPoint.LeadOutObject.PointInObject(wpfcamCanvas_0, unitPoint_0))
                    {
                        num++;
                        continue;
                    }
                    return smethod_13(toolPath_0, bevelCloseShapeLeadPoint_0, bevelLeadPoint, num);
                }
                return null;
            }
            return smethod_12(toolPath_0, bevelCloseShapeLeadPoint_0, bevelLeadPoint, num);
        }

        private static SelectedLeadPoint smethod_11(CamCanvas wpfcamCanvas_0, ToolPath toolPath_0, BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint_0, UnitPoint unitPoint_0)
        {
            for (int i = 0; i < bevelCloseShapeLeadPoint_0.BevelLeadPoints.Count; i++)
            {
                BevelLeadPoint bevelLeadPoint = bevelCloseShapeLeadPoint_0.BevelLeadPoints[i];
                if (bevelLeadPoint.DrawObjects == null || bevelLeadPoint.DrawObjects.Count == 0)
                {
                    continue;
                }
                foreach (IDrawObject drawObject in bevelLeadPoint.DrawObjects)
                {
                    if (drawObject.PointInObject(wpfcamCanvas_0, unitPoint_0))
                    {
                        return smethod_12(toolPath_0, bevelCloseShapeLeadPoint_0, bevelLeadPoint, i);
                    }
                }
            }
            return null;
        }

        private static SelectedLeadPoint smethod_12(ToolPath toolPath_0, BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint_0, BevelLeadPoint bevelLeadPoint_0, int int_0)
        {
            BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint = bevelCloseShapeLeadPoint_0.Clone() as LeadPoint as BevelCloseShapeLeadPoint;
            SelectedLeadPoint selectedLeadPoint = new();
            selectedLeadPoint.OriginalLeadPoint = bevelCloseShapeLeadPoint_0;
            selectedLeadPoint.OriginalChildLeadPoint = bevelLeadPoint_0;
            selectedLeadPoint.LeadPoint = bevelCloseShapeLeadPoint;
            selectedLeadPoint.ChildLeadPoint = bevelCloseShapeLeadPoint.BevelLeadPoints[int_0];
            selectedLeadPoint.LeadObject = bevelCloseShapeLeadPoint.BevelLeadPoints[int_0].LeadInObject;
            selectedLeadPoint.IsLeadOutSelected = false;
            selectedLeadPoint.LeadPointIndex = toolPath_0.IndexOf(bevelCloseShapeLeadPoint_0);
            selectedLeadPoint.ChildLeadPointIndex = int_0;
            selectedLeadPoint.Type = bevelCloseShapeLeadPoint.Type;
            selectedLeadPoint.IsOuterCloseShapeLead = bevelCloseShapeLeadPoint_0.OriginalDrawObject != null && (bevelCloseShapeLeadPoint_0.OriginalDrawObject as CloseShapeTool).IsOuterShape;
            return selectedLeadPoint;
        }

        private static SelectedLeadPoint smethod_13(ToolPath toolPath_0, BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint_0, BevelLeadPoint bevelLeadPoint_0, int int_0)
        {
            BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint = bevelCloseShapeLeadPoint_0.Clone() as LeadPoint as BevelCloseShapeLeadPoint;
            _ = bevelLeadPoint_0.OriginalDrawObject;
            SelectedLeadPoint selectedLeadPoint = new();
            selectedLeadPoint.OriginalLeadPoint = bevelCloseShapeLeadPoint_0;
            selectedLeadPoint.OriginalChildLeadPoint = bevelLeadPoint_0;
            selectedLeadPoint.LeadPoint = bevelCloseShapeLeadPoint;
            selectedLeadPoint.ChildLeadPoint = bevelCloseShapeLeadPoint.BevelLeadPoints[int_0];
            selectedLeadPoint.LeadObject = bevelCloseShapeLeadPoint.BevelLeadPoints[int_0].LeadOutObject;
            selectedLeadPoint.IsLeadOutSelected = true;
            selectedLeadPoint.LeadPointIndex = toolPath_0.IndexOf(bevelCloseShapeLeadPoint_0);
            selectedLeadPoint.ChildLeadPointIndex = int_0;
            selectedLeadPoint.Type = bevelCloseShapeLeadPoint.Type;
            selectedLeadPoint.IsOuterCloseShapeLead = bevelCloseShapeLeadPoint_0.OriginalDrawObject != null && (bevelCloseShapeLeadPoint_0.OriginalDrawObject as CloseShapeTool).IsOuterShape;
            return selectedLeadPoint;
        }

        private static SelectedLeadPoint smethod_14(CamCanvas wpfcamCanvas_0, ToolPath toolPath_0, LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint_0, UnitPoint unitPoint_0)
        {
            double hitWidth = wpfcamCanvas_0.CoOrdinateSys.GetHitWidth();
            int num = 0;
            LastCutEdgeLeadPoint lastCutEdgeLeadPoint;
            while (true)
            {
                if (num < lastCutCloseShapeLeadPoint_0.LastCutEdgeLeadPoints.Count)
                {
                    lastCutEdgeLeadPoint = lastCutCloseShapeLeadPoint_0.LastCutEdgeLeadPoints[num];
                    if (smethod_5(lastCutEdgeLeadPoint, unitPoint_0) || lastCutEdgeLeadPoint.LeadInObject.PointInObject(wpfcamCanvas_0, unitPoint_0))
                    {
                        break;
                    }
                    if (!lastCutEdgeLeadPoint.LeadOutObject.PointInObject(wpfcamCanvas_0, unitPoint_0))
                    {
                        num++;
                        continue;
                    }
                    return smethod_17(toolPath_0, lastCutCloseShapeLeadPoint_0, lastCutEdgeLeadPoint, num);
                }
                return null;
            }
            return smethod_16(toolPath_0, lastCutCloseShapeLeadPoint_0, lastCutEdgeLeadPoint, num);
        }

        private static SelectedLeadPoint smethod_15(CamCanvas wpfcamCanvas_0, ToolPath toolPath_0, LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint_0, UnitPoint unitPoint_0)
        {
            for (int i = 0; i < lastCutCloseShapeLeadPoint_0.LastCutEdgeLeadPoints.Count; i++)
            {
                LastCutEdgeLeadPoint lastCutEdgeLeadPoint = lastCutCloseShapeLeadPoint_0.LastCutEdgeLeadPoints[i];
                if (lastCutEdgeLeadPoint.DrawObjects == null || lastCutEdgeLeadPoint.DrawObjects.Count == 0)
                {
                    continue;
                }
                foreach (IDrawObject drawObject in lastCutEdgeLeadPoint.DrawObjects)
                {
                    if (drawObject.PointInObject(wpfcamCanvas_0, unitPoint_0))
                    {
                        return smethod_16(toolPath_0, lastCutCloseShapeLeadPoint_0, lastCutEdgeLeadPoint, i);
                    }
                }
            }
            return null;
        }

        private static SelectedLeadPoint smethod_16(ToolPath toolPath_0, LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint_0, LastCutEdgeLeadPoint lastCutEdgeLeadPoint_0, int int_0)
        {
            LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint = lastCutCloseShapeLeadPoint_0.Clone() as LeadPoint as LastCutCloseShapeLeadPoint;
            SelectedLeadPoint selectedLeadPoint = new();
            selectedLeadPoint.OriginalLeadPoint = lastCutCloseShapeLeadPoint_0;
            selectedLeadPoint.OriginalChildLeadPoint = lastCutEdgeLeadPoint_0;
            selectedLeadPoint.LeadPoint = lastCutCloseShapeLeadPoint;
            selectedLeadPoint.ChildLeadPoint = lastCutCloseShapeLeadPoint.LastCutEdgeLeadPoints[int_0];
            selectedLeadPoint.LeadObject = lastCutCloseShapeLeadPoint.LastCutEdgeLeadPoints[int_0].LeadInObject;
            selectedLeadPoint.IsLeadOutSelected = false;
            selectedLeadPoint.LeadPointIndex = toolPath_0.IndexOf(lastCutCloseShapeLeadPoint_0);
            selectedLeadPoint.ChildLeadPointIndex = int_0;
            selectedLeadPoint.Type = lastCutCloseShapeLeadPoint.Type;
            selectedLeadPoint.IsOuterCloseShapeLead = lastCutCloseShapeLeadPoint_0.OriginalDrawObject != null && (lastCutCloseShapeLeadPoint_0.OriginalDrawObject as CloseShapeTool).IsOuterShape;
            return selectedLeadPoint;
        }

        private static SelectedLeadPoint smethod_17(ToolPath toolPath_0, LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint_0, LastCutEdgeLeadPoint lastCutEdgeLeadPoint_0, int int_0)
        {
            LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint = lastCutCloseShapeLeadPoint_0.Clone() as LeadPoint as LastCutCloseShapeLeadPoint;
            _ = lastCutEdgeLeadPoint_0.OriginalDrawObject;
            SelectedLeadPoint selectedLeadPoint = new();
            selectedLeadPoint.OriginalLeadPoint = lastCutCloseShapeLeadPoint_0;
            selectedLeadPoint.OriginalChildLeadPoint = lastCutEdgeLeadPoint_0;
            selectedLeadPoint.LeadPoint = lastCutCloseShapeLeadPoint;
            selectedLeadPoint.ChildLeadPoint = lastCutCloseShapeLeadPoint.LastCutEdgeLeadPoints[int_0];
            selectedLeadPoint.LeadObject = lastCutCloseShapeLeadPoint.LastCutEdgeLeadPoints[int_0].LeadOutObject;
            selectedLeadPoint.IsLeadOutSelected = true;
            selectedLeadPoint.LeadPointIndex = toolPath_0.IndexOf(lastCutCloseShapeLeadPoint_0);
            selectedLeadPoint.ChildLeadPointIndex = int_0;
            selectedLeadPoint.Type = lastCutCloseShapeLeadPoint.Type;
            selectedLeadPoint.IsOuterCloseShapeLead = lastCutCloseShapeLeadPoint_0.OriginalDrawObject != null && (lastCutCloseShapeLeadPoint_0.OriginalDrawObject as CloseShapeTool).IsOuterShape;
            return selectedLeadPoint;
        }

        private static SelectedLeadPoint smethod_18(CamCanvas wpfcamCanvas_0, ToolPath toolPath_0, MicroJointCloseShapeLeadPoint microJointCloseShapeLeadPoint_0, UnitPoint unitPoint_0)
        {
            double hitWidth = wpfcamCanvas_0.CoOrdinateSys.GetHitWidth();
            int num = 0;
            MicroJointLeadPoint microJointLeadPoint;
            while (true)
            {
                if (num < microJointCloseShapeLeadPoint_0.MicroJointLeadPoints.Count)
                {
                    microJointLeadPoint = microJointCloseShapeLeadPoint_0.MicroJointLeadPoints[num];
                    if (smethod_5(microJointLeadPoint, unitPoint_0) || microJointLeadPoint.LeadInObject.PointInObject(wpfcamCanvas_0, unitPoint_0))
                    {
                        break;
                    }
                    if (!microJointLeadPoint.LeadOutObject.PointInObject(wpfcamCanvas_0, unitPoint_0))
                    {
                        num++;
                        continue;
                    }
                    if (!wpfcamCanvas_0.ConfigurationSettings.UseManualLeadInLeadOutSettings)
                    {
                        return null;
                    }
                    return smethod_21(toolPath_0, microJointCloseShapeLeadPoint_0, microJointLeadPoint, num);
                }
                return null;
            }
            return smethod_20(toolPath_0, microJointCloseShapeLeadPoint_0, microJointLeadPoint, num);
        }

        private static SelectedLeadPoint smethod_19(CamCanvas wpfcamCanvas_0, ToolPath toolPath_0, MicroJointCloseShapeLeadPoint microJointCloseShapeLeadPoint_0, UnitPoint unitPoint_0)
        {
            for (int i = 0; i < microJointCloseShapeLeadPoint_0.MicroJointLeadPoints.Count; i++)
            {
                MicroJointLeadPoint microJointLeadPoint = microJointCloseShapeLeadPoint_0.MicroJointLeadPoints[i];
                if (microJointLeadPoint.DrawObjects == null || microJointLeadPoint.DrawObjects.Count == 0)
                {
                    continue;
                }
                foreach (IDrawObject drawObject in microJointLeadPoint.DrawObjects)
                {
                    if (drawObject.PointInObject(wpfcamCanvas_0, unitPoint_0))
                    {
                        return smethod_20(toolPath_0, microJointCloseShapeLeadPoint_0, microJointLeadPoint, i);
                    }
                }
            }
            return null;
        }

        private static SelectedLeadPoint smethod_20(ToolPath toolPath_0, MicroJointCloseShapeLeadPoint microJointCloseShapeLeadPoint_0, MicroJointLeadPoint microJointLeadPoint_0, int int_0)
        {
            MicroJointCloseShapeLeadPoint microJointCloseShapeLeadPoint = microJointCloseShapeLeadPoint_0.Clone() as LeadPoint as MicroJointCloseShapeLeadPoint;
            SelectedLeadPoint selectedLeadPoint = new();
            selectedLeadPoint.OriginalLeadPoint = microJointCloseShapeLeadPoint_0;
            selectedLeadPoint.OriginalChildLeadPoint = microJointLeadPoint_0;
            selectedLeadPoint.LeadPoint = microJointCloseShapeLeadPoint;
            selectedLeadPoint.ChildLeadPoint = microJointCloseShapeLeadPoint.MicroJointLeadPoints[int_0];
            selectedLeadPoint.LeadObject = microJointCloseShapeLeadPoint.MicroJointLeadPoints[int_0].LeadInObject;
            selectedLeadPoint.IsLeadOutSelected = false;
            selectedLeadPoint.LeadPointIndex = toolPath_0.IndexOf(microJointCloseShapeLeadPoint_0);
            selectedLeadPoint.ChildLeadPointIndex = int_0;
            selectedLeadPoint.Type = microJointCloseShapeLeadPoint.Type;
            selectedLeadPoint.IsOuterCloseShapeLead = microJointCloseShapeLeadPoint_0.OriginalDrawObject != null && (microJointCloseShapeLeadPoint_0.OriginalDrawObject as CloseShapeTool).IsOuterShape;
            return selectedLeadPoint;
        }

        private static SelectedLeadPoint smethod_21(ToolPath toolPath_0, MicroJointCloseShapeLeadPoint microJointCloseShapeLeadPoint_0, MicroJointLeadPoint microJointLeadPoint_0, int int_0)
        {
            MicroJointCloseShapeLeadPoint microJointCloseShapeLeadPoint = microJointCloseShapeLeadPoint_0.Clone() as LeadPoint as MicroJointCloseShapeLeadPoint;
            _ = microJointLeadPoint_0.OriginalDrawObject;
            SelectedLeadPoint selectedLeadPoint = new();
            selectedLeadPoint.OriginalLeadPoint = microJointCloseShapeLeadPoint_0;
            selectedLeadPoint.OriginalChildLeadPoint = microJointLeadPoint_0;
            selectedLeadPoint.LeadPoint = microJointCloseShapeLeadPoint;
            selectedLeadPoint.ChildLeadPoint = microJointCloseShapeLeadPoint.MicroJointLeadPoints[int_0];
            selectedLeadPoint.LeadObject = microJointCloseShapeLeadPoint.MicroJointLeadPoints[int_0].LeadOutObject;
            selectedLeadPoint.IsLeadOutSelected = true;
            selectedLeadPoint.LeadPointIndex = toolPath_0.IndexOf(microJointCloseShapeLeadPoint_0);
            selectedLeadPoint.ChildLeadPointIndex = int_0;
            selectedLeadPoint.Type = microJointCloseShapeLeadPoint.Type;
            selectedLeadPoint.IsOuterCloseShapeLead = microJointCloseShapeLeadPoint_0.OriginalDrawObject != null && (microJointCloseShapeLeadPoint_0.OriginalDrawObject as CloseShapeTool).IsOuterShape;
            return selectedLeadPoint;
        }

        private static SelectedLeadPoint smethod_22(CamCanvas wpfcamCanvas_0, ToolPath toolPath_0, AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint_0, UnitPoint unitPoint_0)
        {
            double hitWidth = wpfcamCanvas_0.CoOrdinateSys.GetHitWidth();
            int num = 0;
            AutoOrderedCommonCutLeadPoint autoOrderedCommonCutLeadPoint;
            while (true)
            {
                if (num < autoOrderedCommonCutCloseShapeLeadPoint_0.AutoOrderedCommonCutLeadPoints.Count)
                {
                    autoOrderedCommonCutLeadPoint = autoOrderedCommonCutCloseShapeLeadPoint_0.AutoOrderedCommonCutLeadPoints[num];
                    List<CloseShapeTool> list = new();
                    list.Add(autoOrderedCommonCutLeadPoint.OriginalDrawObject as CloseShapeTool);
                    if (!autoOrderedCommonCutCloseShapeLeadPoint_0.DrawObjects.Any((IDrawObject idrawObject_0) => idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.MicroJoint))
                    {
                        if (smethod_5(autoOrderedCommonCutLeadPoint, unitPoint_0) || autoOrderedCommonCutLeadPoint.LeadInObject.PointInObject(wpfcamCanvas_0, unitPoint_0))
                        {
                            break;
                        }
                        if (!autoOrderedCommonCutLeadPoint.LeadOutObject.PointInObject(wpfcamCanvas_0, unitPoint_0))
                        {
                            num++;
                            continue;
                        }
                        return smethod_25(toolPath_0, autoOrderedCommonCutCloseShapeLeadPoint_0, autoOrderedCommonCutLeadPoint, num);
                    }
                    return null;
                }
                return null;
            }
            return smethod_24(toolPath_0, autoOrderedCommonCutCloseShapeLeadPoint_0, autoOrderedCommonCutLeadPoint, num);
        }

        private static SelectedLeadPoint smethod_23(CamCanvas wpfcamCanvas_0, ToolPath toolPath_0, AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint_0, UnitPoint unitPoint_0)
        {
            for (int i = 0; i < autoOrderedCommonCutCloseShapeLeadPoint_0.AutoOrderedCommonCutLeadPoints.Count; i++)
            {
                AutoOrderedCommonCutLeadPoint autoOrderedCommonCutLeadPoint = autoOrderedCommonCutCloseShapeLeadPoint_0.AutoOrderedCommonCutLeadPoints[i];
                if (autoOrderedCommonCutLeadPoint.DrawObjects == null || autoOrderedCommonCutLeadPoint.DrawObjects.Count == 0)
                {
                    continue;
                }
                foreach (IDrawObject drawObject in autoOrderedCommonCutLeadPoint.DrawObjects)
                {
                    if (drawObject.PointInObject(wpfcamCanvas_0, unitPoint_0))
                    {
                        return smethod_24(toolPath_0, autoOrderedCommonCutCloseShapeLeadPoint_0, autoOrderedCommonCutLeadPoint, i);
                    }
                }
            }
            return null;
        }

        private static SelectedLeadPoint smethod_24(ToolPath toolPath_0, AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint_0, AutoOrderedCommonCutLeadPoint autoOrderedCommonCutLeadPoint_0, int int_0)
        {
            AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint = autoOrderedCommonCutCloseShapeLeadPoint_0.Clone() as LeadPoint as AutoOrderedCommonCutCloseShapeLeadPoint;
            SelectedLeadPoint selectedLeadPoint = new();
            selectedLeadPoint.OriginalLeadPoint = autoOrderedCommonCutCloseShapeLeadPoint_0;
            selectedLeadPoint.OriginalChildLeadPoint = autoOrderedCommonCutLeadPoint_0;
            selectedLeadPoint.LeadPoint = autoOrderedCommonCutCloseShapeLeadPoint;
            selectedLeadPoint.ChildLeadPoint = autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints[int_0];
            selectedLeadPoint.LeadObject = autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints[int_0].LeadInObject;
            selectedLeadPoint.IsLeadOutSelected = false;
            selectedLeadPoint.LeadPointIndex = toolPath_0.IndexOf(autoOrderedCommonCutCloseShapeLeadPoint_0);
            selectedLeadPoint.ChildLeadPointIndex = int_0;
            selectedLeadPoint.Type = autoOrderedCommonCutCloseShapeLeadPoint.Type;
            selectedLeadPoint.IsOuterCloseShapeLead = true;
            return selectedLeadPoint;
        }

        private static SelectedLeadPoint smethod_25(ToolPath toolPath_0, AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint_0, AutoOrderedCommonCutLeadPoint autoOrderedCommonCutLeadPoint_0, int int_0)
        {
            AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint = autoOrderedCommonCutCloseShapeLeadPoint_0.Clone() as LeadPoint as AutoOrderedCommonCutCloseShapeLeadPoint;
            _ = autoOrderedCommonCutLeadPoint_0.OriginalDrawObject;
            SelectedLeadPoint selectedLeadPoint = new();
            selectedLeadPoint.OriginalLeadPoint = autoOrderedCommonCutCloseShapeLeadPoint_0;
            selectedLeadPoint.OriginalChildLeadPoint = autoOrderedCommonCutLeadPoint_0;
            selectedLeadPoint.LeadPoint = autoOrderedCommonCutCloseShapeLeadPoint;
            selectedLeadPoint.ChildLeadPoint = autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints[int_0];
            selectedLeadPoint.LeadObject = autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints[int_0].LeadOutObject;
            selectedLeadPoint.IsLeadOutSelected = true;
            selectedLeadPoint.LeadPointIndex = toolPath_0.IndexOf(autoOrderedCommonCutCloseShapeLeadPoint_0);
            selectedLeadPoint.ChildLeadPointIndex = int_0;
            selectedLeadPoint.Type = autoOrderedCommonCutCloseShapeLeadPoint.Type;
            selectedLeadPoint.IsOuterCloseShapeLead = true;
            return selectedLeadPoint;
        }

        private static SelectedLeadPoint smethod_26(CamCanvas wpfcamCanvas_0, ToolPath toolPath_0, CutEdgeNotCutEdgeCloseShapeLeadPoint cutEdgeNotCutEdgeCloseShapeLeadPoint_0, UnitPoint unitPoint_0)
        {
            double hitWidth = wpfcamCanvas_0.CoOrdinateSys.GetHitWidth();
            int num = 0;
            CutEdgeNotCutEdgeLeadPoint cutEdgeNotCutEdgeLeadPoint;
            while (true)
            {
                if (num < cutEdgeNotCutEdgeCloseShapeLeadPoint_0.CutEdgeNotCutEdgeLeadPoints.Count)
                {
                    cutEdgeNotCutEdgeLeadPoint = cutEdgeNotCutEdgeCloseShapeLeadPoint_0.CutEdgeNotCutEdgeLeadPoints[num];
                    if (smethod_5(cutEdgeNotCutEdgeLeadPoint, unitPoint_0) || cutEdgeNotCutEdgeLeadPoint.LeadInObject.PointInObject(wpfcamCanvas_0, unitPoint_0))
                    {
                        break;
                    }
                    if (!cutEdgeNotCutEdgeLeadPoint.LeadOutObject.PointInObject(wpfcamCanvas_0, unitPoint_0))
                    {
                        num++;
                        continue;
                    }
                    double num2 = ShapeHelper.smethod_86(cutEdgeNotCutEdgeLeadPoint.LeadOutObject);
                    if (num2 != -1.0 && !num2.EqualsInPrecision4(0.0))
                    {
                        return smethod_29(toolPath_0, cutEdgeNotCutEdgeCloseShapeLeadPoint_0, cutEdgeNotCutEdgeLeadPoint, num);
                    }
                    return null;
                }
                return null;
            }
            return smethod_28(toolPath_0, cutEdgeNotCutEdgeCloseShapeLeadPoint_0, cutEdgeNotCutEdgeLeadPoint, num);
        }

        private static SelectedLeadPoint smethod_27(CamCanvas wpfcamCanvas_0, ToolPath toolPath_0, CutEdgeNotCutEdgeCloseShapeLeadPoint cutEdgeNotCutEdgeCloseShapeLeadPoint_0, UnitPoint unitPoint_0)
        {
            for (int i = 0; i < cutEdgeNotCutEdgeCloseShapeLeadPoint_0.CutEdgeNotCutEdgeLeadPoints.Count; i++)
            {
                CutEdgeNotCutEdgeLeadPoint cutEdgeNotCutEdgeLeadPoint = cutEdgeNotCutEdgeCloseShapeLeadPoint_0.CutEdgeNotCutEdgeLeadPoints[i];
                if (cutEdgeNotCutEdgeLeadPoint.DrawObjects == null || cutEdgeNotCutEdgeLeadPoint.DrawObjects.Count == 0)
                {
                    continue;
                }
                foreach (IDrawObject drawObject in cutEdgeNotCutEdgeLeadPoint.DrawObjects)
                {
                    if (drawObject.PointInObject(wpfcamCanvas_0, unitPoint_0))
                    {
                        return smethod_28(toolPath_0, cutEdgeNotCutEdgeCloseShapeLeadPoint_0, cutEdgeNotCutEdgeLeadPoint, i);
                    }
                }
            }
            return null;
        }

        private static SelectedLeadPoint smethod_28(ToolPath toolPath_0, CutEdgeNotCutEdgeCloseShapeLeadPoint cutEdgeNotCutEdgeCloseShapeLeadPoint_0, CutEdgeNotCutEdgeLeadPoint cutEdgeNotCutEdgeLeadPoint_0, int int_0)
        {
            CutEdgeNotCutEdgeCloseShapeLeadPoint cutEdgeNotCutEdgeCloseShapeLeadPoint = cutEdgeNotCutEdgeCloseShapeLeadPoint_0.Clone() as LeadPoint as CutEdgeNotCutEdgeCloseShapeLeadPoint;
            SelectedLeadPoint selectedLeadPoint = new();
            selectedLeadPoint.OriginalLeadPoint = cutEdgeNotCutEdgeCloseShapeLeadPoint_0;
            selectedLeadPoint.OriginalChildLeadPoint = cutEdgeNotCutEdgeLeadPoint_0;
            selectedLeadPoint.LeadPoint = cutEdgeNotCutEdgeCloseShapeLeadPoint;
            selectedLeadPoint.ChildLeadPoint = cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints[int_0];
            selectedLeadPoint.LeadObject = cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints[int_0].LeadInObject;
            selectedLeadPoint.IsLeadOutSelected = false;
            selectedLeadPoint.LeadPointIndex = toolPath_0.IndexOf(cutEdgeNotCutEdgeCloseShapeLeadPoint_0);
            selectedLeadPoint.ChildLeadPointIndex = int_0;
            selectedLeadPoint.Type = cutEdgeNotCutEdgeCloseShapeLeadPoint.Type;
            selectedLeadPoint.IsOuterCloseShapeLead = cutEdgeNotCutEdgeCloseShapeLeadPoint_0.OriginalDrawObject != null && (cutEdgeNotCutEdgeCloseShapeLeadPoint_0.OriginalDrawObject as CloseShapeTool).IsOuterShape;
            return selectedLeadPoint;
        }

        private static SelectedLeadPoint smethod_29(ToolPath toolPath_0, CutEdgeNotCutEdgeCloseShapeLeadPoint cutEdgeNotCutEdgeCloseShapeLeadPoint_0, CutEdgeNotCutEdgeLeadPoint cutEdgeNotCutEdgeLeadPoint_0, int int_0)
        {
            CutEdgeNotCutEdgeCloseShapeLeadPoint cutEdgeNotCutEdgeCloseShapeLeadPoint = cutEdgeNotCutEdgeCloseShapeLeadPoint_0.Clone() as LeadPoint as CutEdgeNotCutEdgeCloseShapeLeadPoint;
            _ = cutEdgeNotCutEdgeLeadPoint_0.OriginalDrawObject;
            SelectedLeadPoint selectedLeadPoint = new();
            selectedLeadPoint.OriginalLeadPoint = cutEdgeNotCutEdgeCloseShapeLeadPoint_0;
            selectedLeadPoint.OriginalChildLeadPoint = cutEdgeNotCutEdgeLeadPoint_0;
            selectedLeadPoint.LeadPoint = cutEdgeNotCutEdgeCloseShapeLeadPoint;
            selectedLeadPoint.ChildLeadPoint = cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints[int_0];
            selectedLeadPoint.LeadObject = cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints[int_0].LeadOutObject;
            selectedLeadPoint.IsLeadOutSelected = true;
            selectedLeadPoint.LeadPointIndex = toolPath_0.IndexOf(cutEdgeNotCutEdgeCloseShapeLeadPoint_0);
            selectedLeadPoint.ChildLeadPointIndex = int_0;
            selectedLeadPoint.Type = cutEdgeNotCutEdgeCloseShapeLeadPoint.Type;
            selectedLeadPoint.IsOuterCloseShapeLead = cutEdgeNotCutEdgeCloseShapeLeadPoint_0.OriginalDrawObject != null && (cutEdgeNotCutEdgeCloseShapeLeadPoint_0.OriginalDrawObject as CloseShapeTool).IsOuterShape;
            return selectedLeadPoint;
        }

        private static bool smethod_30(BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint_0)
        {
            bool flag;
            if (!(flag = BevelShapeHelper.IsBevelAppliedOnEdges(bevelCloseShapeLeadPoint_0.OriginalSideCloseShape)))
            {
                flag = BevelShapeHelper.IsBevelExistOnEdgesOnly(bevelCloseShapeLeadPoint_0.OriginalSideCloseShape, bevelCloseShapeLeadPoint_0.Type);
            }
            if (!flag)
            {
                flag = bevelCloseShapeLeadPoint_0.BevelLeadPoints.Count > 1;
            }
            return flag;
        }

    }
}
