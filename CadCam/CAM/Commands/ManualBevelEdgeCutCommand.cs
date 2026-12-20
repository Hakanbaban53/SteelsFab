using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.Canvases;
using SteelsCAM.CadCam.DrawingDialogs;
using MessageBoxIcon = SteelsCAM.CadCam.CommonEnums.MessageBoxIcon;

namespace SteelsCAM.CadCam.Command
{
    public class ManualBevelEdgeCutCommand : BaseCommand
    {
        [CompilerGenerated]
        private sealed class Class1046
        {
            private sealed class Class1047
            {

                public BevelLeadPoint bevelLeadPoint_0;

                public bool method_0(BevelLeadPoint bevelLeadPoint_1)
                {
                    return bevelLeadPoint_1 == bevelLeadPoint_0;
                }
            }

            public List<BevelLeadPoint> list_0;

            public bool method_0(BevelLeadPoint bevelLeadPoint_0)
            {
                return !list_0.Any((BevelLeadPoint bevelLeadPoint) => bevelLeadPoint == bevelLeadPoint_0);
            }
        }

        private bool bool_3;

        [CompilerGenerated]
        private CommonEnums.ApplyOperationMode applyOperationMode_0;

        [CompilerGenerated]
        private ShapeFinder.Class2133 class2133_0;

        private CommonEnums.ApplyOperationMode ApplyOperationMode
        {
            [CompilerGenerated]
            get
            {
                return applyOperationMode_0;
            }
            [CompilerGenerated]
            set
            {
                applyOperationMode_0 = value;
            }
        }

        private ShapeFinder.Class2133 ReferenceCamShapeDetail
        {
            [CompilerGenerated]
            get
            {
                return class2133_0;
            }
            [CompilerGenerated]
            set
            {
                class2133_0 = value;
            }
        }

        public ManualBevelEdgeCutCommand()
        {
            CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
        }

        public override async void Execute(UnitPoint mousePoint, CommandEnums.CommandSenderType commandSenderType)
        {
            if (!CanExecute())
            {
                return;
            }
            ShowCommandStatus();
            if (commandSenderType != CommandEnums.CommandSenderType.MouseDown)
            {
                return;
            }
            CamCanvas wPFCamCanvas = CurrentCanvas as CamCanvas;
            if (!method_11(mousePoint))
            {
                return;
            }
            ApplyOperationMode = await wPFCamCanvas.SelectPartScope(CommonEnums.ApplyOperationMode.Cancel, BevelScopePreview.Operation.SingleEdge);
            if (ApplyOperationMode == CommonEnums.ApplyOperationMode.Cancel)
            {
                return;
            }

            wPFCamCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            bool_3 = true;
            switch (ApplyOperationMode)
            {
                case CommonEnums.ApplyOperationMode.OnlyCurrentPart:
                    method_0(mousePoint);
                    bool_3 = false;
                    break;
                case CommonEnums.ApplyOperationMode.SamePositionParts:
                    if (method_0(mousePoint))
                    {
                        bool_3 = false;
                        method_10(ReferenceCamShapeDetail.CAMShapeTool_0, ReferenceCamShapeDetail.IDrawObject_0 as CloseShapeTool, ReferenceCamShapeDetail.BevelCuttingType_0);
                        List<CAMShapeTool> list_2 = (from camshapeTool_0 in CurrentCanvas.DataModel.ActiveDrawingObjects.OfType<CAMShapeTool>()
                                                     where camshapeTool_0.UniqueID != ReferenceCamShapeDetail.CAMShapeTool_0.UniqueID
                                                     select camshapeTool_0).ToList();
                        method_8(list_2, ReferenceCamShapeDetail.CAMShapeTool_0, bool_4: true);
                    }
                    break;
                case CommonEnums.ApplyOperationMode.AllIdenticalParts:
                    if (method_0(mousePoint))
                    {
                        bool_3 = false;
                        method_10(ReferenceCamShapeDetail.CAMShapeTool_0, ReferenceCamShapeDetail.IDrawObject_0 as CloseShapeTool, ReferenceCamShapeDetail.BevelCuttingType_0);
                        List<CAMShapeTool> list_ = (from camshapeTool_0 in CurrentCanvas.DataModel.ActiveDrawingObjects.OfType<CAMShapeTool>()
                                                    where camshapeTool_0.UniqueID != ReferenceCamShapeDetail.CAMShapeTool_0.UniqueID
                                                    select camshapeTool_0).ToList();
                        method_8(list_, ReferenceCamShapeDetail.CAMShapeTool_0, bool_4: false);
                    }
                    break;
            }
            wPFCamCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
        }

        public override void Execute(UnitPoint mousePoint, List<IDrawObject> hitList, CommandEnums.CommandSenderType commandSenderType)
        {
            if (CanExecute() && commandSenderType == CommandEnums.CommandSenderType.MouseDown)
            {
                method_0(mousePoint);
            }
        }

        public override void ShowCommandStatus()
        {
            string string_ = string.Empty;
            string empty = string.Empty;
            CommandEnums.CommandStatusExtended currentCommandStatusExtended = CurrentCommandStatusExtended;
            if (currentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step1)
            {
                string_ = CurrentCanvas.GetStatusBarMessage("CLICK_ON_EDGE_TO_GENERATE_LEAD_POINT");
            }
            CurrentCanvas.SetStatusBarMessage(empty, string_);
        }

        private bool method_0(UnitPoint unitPoint_1)
        {
            CamCanvas wPFCamCanvas = CurrentCanvas as CamCanvas;
            ShapeFinder.Class2133 @class = ShapeFinder.smethod_9(wPFCamCanvas, unitPoint_1);
            if (@class == null)
            {
                return false;
            }
            if (@class.BevelCuttingType_0 == BevelCuttingType.Side)
            {
                return false;
            }
            if (!(@class.IDrawObject_1 is CloseShapeTool closeShapeTool))
            {
                return false;
            }
            double num = wPFCamCanvas.CoOrdinateSys.GetHitWidth();
            if (num > 3.0)
            {
                num = 3.0;
            }
            ShapeFinder.Class2134 class2 = ShapeFinder.smethod_7(@class, unitPoint_1, wPFCamCanvas, null, num);
            if (class2 == null)
            {
                return false;
            }
            if (class2.Int32_0 < 0)
            {
                return false;
            }
            ReferenceCamShapeDetail = @class;
            bool flag;
            if (!(flag = BevelShapeHelper.IsBevelAppliedOnEdges(closeShapeTool)))
            {
                flag = BevelShapeHelper.IsBevelExistOnEdgesOnly(closeShapeTool, @class.BevelCuttingType_0);
            }
            if (flag)
            {
                method_2(wPFCamCanvas, @class.CAMShapeTool_0, class2.CloseShapeTool_0, closeShapeTool, class2.Int32_0, @class.BevelCuttingType_0);
            }
            else
            {
                method_1(wPFCamCanvas, @class.CAMShapeTool_0, class2.CloseShapeTool_0, closeShapeTool, @class.BevelCuttingType_0);
            }
            CAxisHelper.ShowInvalidCAxisWarningMessage(wPFCamCanvas);
            wPFCamCanvas.DoInvalidate();
            return true;
        }

        private void method_1(CamCanvas wpfcamCanvas_0, CAMShapeTool camshapeTool_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, BevelCuttingType bevelCuttingType_0)
        {
            if (closeShapeTool_0 == null)
            {
                return;
            }
            ToolPath toolPath = wpfcamCanvas_0.ToolPath;
            LeadPoint leadPoint = toolPath.FindLeadPointByCloseShapeID(closeShapeTool_0, bevelCuttingType_0);
            if (leadPoint != null && bool_3)
            {
                method_6();
                wpfcamCanvas_0.DoInvalidate();
                return;
            }
            NewLeadPointInput newLeadPointInput = method_4(wpfcamCanvas_0, camshapeTool_0);
            if (newLeadPointInput == null)
            {
                return;
            }
            newLeadPointInput.BevelType = bevelCuttingType_0;
            newLeadPointInput.TargetShape = closeShapeTool_0;
            newLeadPointInput.OriginalSideCloseShape = closeShapeTool_1;
            bool flag = !closeShapeTool_1.IsOuterShape;
            try
            {
                BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint = new(newLeadPointInput, flag);
                if (bevelCloseShapeLeadPoint != null && (flag || LeadHelper.smethod_1(bevelCloseShapeLeadPoint)))
                {
                    bevelCloseShapeLeadPoint.SetLeadObject();
                    toolPath.Add(bevelCloseShapeLeadPoint);
                }
            }
            catch (LeadPointFailedException)
            {
            }
        }

        private void method_2(CamCanvas wpfcamCanvas_0, CAMShapeTool camshapeTool_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, int int_0, BevelCuttingType bevelCuttingType_0)
        {
            if (closeShapeTool_0 == null || int_0 < 0)
            {
                return;
            }
            IDrawObject drawObject = closeShapeTool_0.CloseShapeParam.DrawingObjects[int_0];
            if (drawObject == null || method_5(wpfcamCanvas_0, closeShapeTool_1, closeShapeTool_0, drawObject, bevelCuttingType_0))
            {
                return;
            }
            ToolPath toolPath = wpfcamCanvas_0.ToolPath;
            LeadPoint leadPoint = toolPath.FindLeadPointByCloseShapeID(closeShapeTool_0, bevelCuttingType_0);
            NewLeadPointInput newLeadPointInput = method_4(wpfcamCanvas_0, camshapeTool_0);
            if (newLeadPointInput == null)
            {
                return;
            }
            newLeadPointInput.BevelType = bevelCuttingType_0;
            newLeadPointInput.TargetShape = closeShapeTool_0;
            newLeadPointInput.OriginalSideCloseShape = closeShapeTool_1;
            bool flag = !closeShapeTool_1.IsOuterShape;
            try
            {
                BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint = new(newLeadPointInput, flag, bool_1: false);
                if (bevelCloseShapeLeadPoint == null)
                {
                    return;
                }
                if (leadPoint != null && leadPoint is BevelCloseShapeLeadPoint)
                {
                    toolPath.Remove(leadPoint);
                }
                BevelLeadPoint bevelLeadPoint = method_3(bevelCloseShapeLeadPoint, drawObject);
                if (bevelLeadPoint == null)
                {
                    return;
                }
                List<BevelLeadPoint> list_0 = null;
                if (leadPoint != null && leadPoint is BevelCloseShapeLeadPoint)
                {
                    if (!(leadPoint.Clone() is BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint2))
                    {
                        return;
                    }
                    list_0 = method_7(bevelLeadPoint, bevelCloseShapeLeadPoint.BevelLeadPoints);
                    foreach (BevelLeadPoint bevelLeadPoint2 in bevelCloseShapeLeadPoint2.BevelLeadPoints)
                    {
                        IDrawObject drawObject2 = bevelLeadPoint2.DrawObjects.First();
                        foreach (BevelLeadPoint item in list_0.ToList())
                        {
                            IDrawObject drawObject3 = item.DrawObjects.First();
                            if (drawObject2.Id == drawObject3.Id || drawObject2.FamilyId == drawObject3.FamilyId)
                            {
                                list_0.Remove(item);
                                break;
                            }
                        }
                    }
                    bevelCloseShapeLeadPoint2.BevelLeadPoints.AddRange(list_0);
                    bevelCloseShapeLeadPoint2.SetLeadObject();
                    if (flag || LeadHelper.smethod_1(bevelCloseShapeLeadPoint2))
                    {
                        toolPath.Remove(leadPoint);
                        toolPath.Add(bevelCloseShapeLeadPoint2);
                    }
                    return;
                }
                list_0 = method_7(bevelLeadPoint, bevelCloseShapeLeadPoint.BevelLeadPoints);
                bevelCloseShapeLeadPoint.BevelLeadPoints.RemoveAll((BevelLeadPoint bevelLeadPoint_0) => !list_0.Any((BevelLeadPoint bevelLeadPoint2) => bevelLeadPoint2 == bevelLeadPoint_0));
                if (flag || LeadHelper.smethod_1(bevelCloseShapeLeadPoint))
                {
                    bevelCloseShapeLeadPoint.SetLeadObject();
                    toolPath.Add(bevelCloseShapeLeadPoint);
                }
            }
            catch (LeadPointFailedException)
            {
            }
        }

        private BevelLeadPoint method_3(BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint_0, IDrawObject idrawObject_0)
        {
            if (bevelCloseShapeLeadPoint_0 != null && !bevelCloseShapeLeadPoint_0.BevelLeadPoints.IsNullOrEmpty())
            {
                foreach (BevelLeadPoint item in bevelCloseShapeLeadPoint_0.BevelLeadPoints.ToList())
                {
                    if (item.DrawObjects != null && item.DrawObjects.Any((IDrawObject drawObject) => drawObject.Id == idrawObject_0.Id || drawObject.FamilyId == idrawObject_0.FamilyId))
                    {
                        return item;
                    }
                }
                return null;
            }
            return null;
        }

        private NewLeadPointInput method_4(CamCanvas wpfcamCanvas_0, CAMShapeTool camshapeTool_0)
        {
            LeadPointValidityInput leadPointValidityInput_ = LeadPointValidityInput.EnableValidationConditions();
            List<CAMShapeTool> currentCamShapes = wpfcamCanvas_0.GetCurrentCamShapes();
            NewLeadPointInput newLeadPointInput = new(null, camshapeTool_0, null, leadPointValidityInput_, LeadHelper.WarnLeadIntersectsWithNestedShapes, wpfcamCanvas_0.ConfigurationSettings);
            newLeadPointInput.NestedShapes = currentCamShapes.Where((CAMShapeTool cAMShapeTool) => cAMShapeTool.UniqueID != camshapeTool_0.UniqueID).ToList();
            return newLeadPointInput;
        }

        private bool method_5(CamCanvas wpfcamCanvas_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, IDrawObject idrawObject_0, BevelCuttingType bevelCuttingType_0)
        {
            ToolPath toolPath = wpfcamCanvas_0.ToolPath;
            LeadPoint leadPoint = toolPath.FindLeadPointByCloseShapeID(closeShapeTool_1, bevelCuttingType_0);
            if (leadPoint != null)
            {
                bool flag = false;
                if (leadPoint is BevelCloseShapeLeadPoint)
                {
                    BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint = leadPoint as BevelCloseShapeLeadPoint;
                    foreach (BevelLeadPoint bevelLeadPoint in bevelCloseShapeLeadPoint.BevelLeadPoints)
                    {
                        if (bevelLeadPoint.DrawObjects != null && (flag = bevelLeadPoint.DrawObjects.Any((IDrawObject drawObject) => drawObject.Id == idrawObject_0.Id || drawObject.FamilyId == idrawObject_0.FamilyId)))
                        {
                            break;
                        }
                    }
                }
                if (flag && bool_3)
                {
                    method_6();
                    wpfcamCanvas_0.DoInvalidate();
                    return true;
                }
            }
            leadPoint = toolPath.FindLeadPointByCloseShapeID(closeShapeTool_0, BevelCuttingType.Side);
            if (leadPoint != null)
            {
                bool flag2 = false;
                if (leadPoint is OuterCloseShapeLeadPoint)
                {
                    flag2 = leadPoint.DrawObjects.Any((IDrawObject drawObject) => drawObject.BevelOperationMode == CommonEnums.BevelOperationMode.Bevel && drawObject.FamilyId == idrawObject_0.FamilyId);
                }
                else if (leadPoint is MicroJointCloseShapeLeadPoint)
                {
                    MicroJointCloseShapeLeadPoint microJointCloseShapeLeadPoint = leadPoint as MicroJointCloseShapeLeadPoint;
                    foreach (MicroJointLeadPoint microJointLeadPoint in microJointCloseShapeLeadPoint.MicroJointLeadPoints)
                    {
                        if (microJointLeadPoint.DrawObjects != null && (flag2 = microJointLeadPoint.DrawObjects.Any((IDrawObject drawObject) => drawObject.BevelOperationMode == CommonEnums.BevelOperationMode.Bevel && drawObject.FamilyId == idrawObject_0.FamilyId)))
                        {
                            break;
                        }
                    }
                }
                if (flag2 && bool_3)
                {
                    method_6();
                    wpfcamCanvas_0.DoInvalidate();
                    return true;
                }
            }
            return false;
        }

        private void method_6()
        {
            _ = CurrentCanvas.ShowCommandMessage(CurrentCanvas.GetUIMessage("LEAD_IS_ALREADY_EXIST_FOR_SELECTED_EDGE"), CurrentCanvas.GetUIMessage("ONLY_EDGE_BEVEL"), MessageBoxIcon.Information);
        }

        private List<BevelLeadPoint> method_7(BevelLeadPoint bevelLeadPoint_0, List<BevelLeadPoint> list_0)
        {
            List<BevelLeadPoint> list = new();
            if (bevelLeadPoint_0 != null && list_0 != null)
            {
                Dictionary<int, BevelLeadPoint> dictionary = new();
                dictionary.Add(list_0.IndexOf(bevelLeadPoint_0), bevelLeadPoint_0);
                IDrawObject idrawObject_ = bevelLeadPoint_0.DrawObjects.First();
                IDrawObject idrawObject_2 = bevelLeadPoint_0.DrawObjects.Last();
                for (int i = 0; i < list_0.Count; i++)
                {
                    BevelLeadPoint bevelLeadPoint = list_0[i];
                    if (bevelLeadPoint_0 != bevelLeadPoint)
                    {
                        IDrawObject idrawObject_3 = bevelLeadPoint.DrawObjects.First();
                        IDrawObject idrawObject_4 = bevelLeadPoint.DrawObjects.Last();
                        bool flag;
                        if (!(flag = ShapeHelper.IsObjectsConnected(idrawObject_, idrawObject_3, CommonConstants.MeetTolerance)))
                        {
                            flag = ShapeHelper.IsObjectsConnected(idrawObject_, idrawObject_4, CommonConstants.MeetTolerance);
                        }
                        if (!flag)
                        {
                            flag = ShapeHelper.IsObjectsConnected(idrawObject_2, idrawObject_3, CommonConstants.MeetTolerance);
                        }
                        if (!flag)
                        {
                            flag = ShapeHelper.IsObjectsConnected(idrawObject_2, idrawObject_4, CommonConstants.MeetTolerance);
                        }
                        if (flag)
                        {
                            dictionary.Add(i, bevelLeadPoint);
                        }
                    }
                }
                dictionary = dictionary.OrderBy((KeyValuePair<int, BevelLeadPoint> keyValuePair_0) => keyValuePair_0.Key).ToDictionary((KeyValuePair<int, BevelLeadPoint> keyValuePair_0) => keyValuePair_0.Key, (KeyValuePair<int, BevelLeadPoint> keyValuePair_0) => keyValuePair_0.Value);
                {
                    foreach (KeyValuePair<int, BevelLeadPoint> item in dictionary)
                    {
                        list.Add(item.Value);
                    }
                    return list;
                }
            }
            return list;
        }

        private void method_8(List<CAMShapeTool> list_0, CAMShapeTool camshapeTool_0, bool bool_4)
        {
            for (int i = 0; i < list_0.Count; i++)
            {
                CAMShapeTool cAMShapeTool = list_0[i];
                try
                {
                    if (!BevelShapeHelper.IsValidPart(cAMShapeTool, camshapeTool_0, bool_4) || !ReportHelper.CompareShapesForBevel(camshapeTool_0, cAMShapeTool) || ReferenceCamShapeDetail == null)
                    {
                        continue;
                    }
                    CloseShapeTool closeShapeTool = ReferenceCamShapeDetail.IDrawObject_0 as CloseShapeTool;
                    if (!closeShapeTool.IsOuterShape)
                    {
                        method_10(cAMShapeTool, closeShapeTool, ReferenceCamShapeDetail.BevelCuttingType_0);
                        continue;
                    }
                    CloseShapeTool closeShapeTool2 = null;
                    if (ReferenceCamShapeDetail.BevelCuttingType_0 == BevelCuttingType.Bottom)
                    {
                        closeShapeTool2 = cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.BottomBevelCloseShape;
                    }
                    if (ReferenceCamShapeDetail.BevelCuttingType_0 == BevelCuttingType.Top)
                    {
                        closeShapeTool2 = cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.TopBevelCloseShape;
                    }
                    if (closeShapeTool2 != null)
                    {
                        List<CloseShapeTool> list = new();
                        list.Add(closeShapeTool2);
                        List<CloseShapeTool> list_1 = list;
                        method_9(list_1);
                    }
                }
                catch (Exception exception_)
                {
                    ExceptionHelper.LogError(exception_);
                }
            }
        }

        private void method_9(List<CloseShapeTool> list_0)
        {
            for (int i = 0; i < list_0.Count; i++)
            {
                CloseShapeTool closeShapeTool = list_0[i];
                IDrawObject idrawObject_ = closeShapeTool.CloseShapeParam.DrawingObjects.FirstOrDefault();
                UnitPoint midPoint = ShapeHelper.GetMidPoint(idrawObject_);
                method_0(midPoint);
            }
        }

        private bool method_10(CAMShapeTool camshapeTool_0, CloseShapeTool closeShapeTool_0, BevelCuttingType bevelCuttingType_0)
        {
            if (!closeShapeTool_0.IsOuterShape)
            {
                List<CloseShapeTool> list_ = ShapeHelper.smethod_72(camshapeTool_0, closeShapeTool_0, bevelCuttingType_0);
                List<CloseShapeTool> list = ShapeHelper.smethod_75(camshapeTool_0, list_, bevelCuttingType_0);
                if (!list.IsNullOrEmpty())
                {
                    method_9(list);
                }
                ShapeHelper.smethod_79(list_);
            }
            return true;
        }

        private bool method_11(UnitPoint unitPoint_1)
        {
            CamCanvas wpfcamCanvas_ = CurrentCanvas as CamCanvas;
            ShapeFinder.Class2133 @class = ShapeFinder.smethod_9(wpfcamCanvas_, unitPoint_1);
            if (@class == null)
            {
                return false;
            }
            if (@class.BevelCuttingType_0 == BevelCuttingType.Side)
            {
                return false;
            }
            if (!(@class.IDrawObject_1 is CloseShapeTool))
            {
                return false;
            }
            return true;
        }
    }
}
