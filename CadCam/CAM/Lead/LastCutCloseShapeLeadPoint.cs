using System;
using System.Collections.Generic;
using System.Linq;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.Canvases;
using ProtoBuf;

namespace SteelsCAM.CadCam.CAM.Lead
{
    [Serializable]
    [ProtoContract]
    public class LastCutCloseShapeLeadPoint : LeadPoint
    {
        [ProtoMember(5, AsReference = true)]
        private List<NestedList<IDrawObject>> Proto_TopLeadPointsObjectsCollection;

        [ProtoMember(6, AsReference = true)]
        private List<NestedList<IDrawObject>> Proto_SideLeadPointsObjectsCollection;

        [ProtoMember(7, AsReference = true)]
        private List<NestedList<IDrawObject>> Proto_BottomLeadPointsObjectsCollection;

        private static LastCutCloseShapeLeadPoint mOldLeadPoint { get; set; }

        private static bool mIsSideCloseShapeEligible { get; set; }

        private static bool mIsTopCloseShapeEligible { get; set; }

        private static bool mIsBottomCloseShapeEligible { get; set; }

        private static MultipleLastCutEdgeClickOrder mMultipleLastCutEdgeClickOrder { get; set; }

        [ProtoMember(1, AsReference = true)]
        public CloseShapeTool OriginalTopCloseShape { get; set; }

        [ProtoMember(2, AsReference = true)]
        public CloseShapeTool OriginalSideCloseShape { get; set; }

        [ProtoMember(3, AsReference = true)]
        public CloseShapeTool OriginalBottomCloseShape { get; set; }

        [ProtoMember(4, AsReference = true)]
        public List<LastCutEdgeLeadPoint> LastCutEdgeLeadPoints { get; private set; }

        public List<List<IDrawObject>> TopLeadPointsObjectsCollection { get; private set; }

        public List<List<IDrawObject>> SideLeadPointsObjectsCollection { get; private set; }

        public List<List<IDrawObject>> BottomLeadPointsObjectsCollection { get; private set; }

        public LastCutCloseShapeLeadPoint()
        {
            LastCutEdgeLeadPoints = new List<LastCutEdgeLeadPoint>();
            TopLeadPointsObjectsCollection = new List<List<IDrawObject>>();
            SideLeadPointsObjectsCollection = new List<List<IDrawObject>>();
            BottomLeadPointsObjectsCollection = new List<List<IDrawObject>>();
        }

        public LastCutCloseShapeLeadPoint(LeadPoint leadPoint_0)
            : base(leadPoint_0)
        {
            LastCutEdgeLeadPoints = new List<LastCutEdgeLeadPoint>();
            TopLeadPointsObjectsCollection = new List<List<IDrawObject>>();
            SideLeadPointsObjectsCollection = new List<List<IDrawObject>>();
            BottomLeadPointsObjectsCollection = new List<List<IDrawObject>>();
        }

        public LastCutCloseShapeLeadPoint(LeadSettings leadSettings_0, bool bool_0)
            : base(leadSettings_0, bool_0)
        {
            LastCutEdgeLeadPoints = new List<LastCutEdgeLeadPoint>();
            TopLeadPointsObjectsCollection = new List<List<IDrawObject>>();
            SideLeadPointsObjectsCollection = new List<List<IDrawObject>>();
            BottomLeadPointsObjectsCollection = new List<List<IDrawObject>>();
            IsLiloPointOnShapeDifferent = false;
            IsOuterLead = !bool_0;
            OperationMode = CommonEnums.eOperationMode.Cutting;
            if (bool_0)
            {
                CuttingDirection = CommonEnums.eRotationDirection.CCW;
            }
            else
            {
                CuttingDirection = CommonEnums.eRotationDirection.CW;
            }
        }

        public LastCutCloseShapeLeadPoint(NewLeadPointInput newLeadPointInput_0, bool bool_0)
            : this(newLeadPointInput_0.GetLeadSettings(), bool_0)
        {
            OriginalSideCloseShape = newLeadPointInput_0.OriginalSideCloseShape;
            OriginalTopCloseShape = newLeadPointInput_0.OriginalSideCloseShape.TopBevelCloseShape;
            OriginalBottomCloseShape = newLeadPointInput_0.OriginalSideCloseShape.BottomBevelCloseShape;
            CAMShapeTool targetCamShape = newLeadPointInput_0.TargetCamShape;
            CloseShapeTool closeShapeTool = newLeadPointInput_0.TargetShape as CloseShapeTool;
            bool isAllowedToValidate = newLeadPointInput_0.IsAllowedToValidate;
            IsOuterLead = !bool_0;
            Type = newLeadPointInput_0.BevelType;
            CamShape = targetCamShape;
            DrawObjects = closeShapeTool.CloseShapeParam.DrawingObjects.CloneWithSameId();
            OriginalDrawObject = closeShapeTool;
            newLeadPointInput_0.IsValid = method_14(this, newLeadPointInput_0, bool_0);
            newLeadPointInput_0.IsAllowedToValidate = isAllowedToValidate;
            if (!newLeadPointInput_0.IsValid.Value)
            {
                throw new LeadPointFailedException();
            }
        }

        [ProtoBeforeSerialization]
        private void method_5()
        {
            if (TopLeadPointsObjectsCollection != null)
            {
                Proto_TopLeadPointsObjectsCollection = new List<NestedList<IDrawObject>>();
                foreach (List<IDrawObject> item in TopLeadPointsObjectsCollection)
                {
                    Proto_TopLeadPointsObjectsCollection.Add(new NestedList<IDrawObject>
                    {
                        List = item
                    });
                }
            }
            if (SideLeadPointsObjectsCollection != null)
            {
                Proto_SideLeadPointsObjectsCollection = new List<NestedList<IDrawObject>>();
                foreach (List<IDrawObject> item2 in SideLeadPointsObjectsCollection)
                {
                    Proto_SideLeadPointsObjectsCollection.Add(new NestedList<IDrawObject>
                    {
                        List = item2
                    });
                }
            }
            if (BottomLeadPointsObjectsCollection == null)
            {
                return;
            }
            Proto_BottomLeadPointsObjectsCollection = new List<NestedList<IDrawObject>>();
            foreach (List<IDrawObject> item3 in BottomLeadPointsObjectsCollection)
            {
                Proto_BottomLeadPointsObjectsCollection.Add(new NestedList<IDrawObject>
                {
                    List = item3
                });
            }
        }

        [ProtoAfterDeserialization]
        private void method_6()
        {
            if (Proto_TopLeadPointsObjectsCollection != null)
            {
                TopLeadPointsObjectsCollection = new List<List<IDrawObject>>();
                foreach (NestedList<IDrawObject> item in Proto_TopLeadPointsObjectsCollection)
                {
                    TopLeadPointsObjectsCollection.Add(item.List);
                }
            }
            if (Proto_SideLeadPointsObjectsCollection != null)
            {
                SideLeadPointsObjectsCollection = new List<List<IDrawObject>>();
                foreach (NestedList<IDrawObject> item2 in Proto_SideLeadPointsObjectsCollection)
                {
                    SideLeadPointsObjectsCollection.Add(item2.List);
                }
            }
            if (Proto_BottomLeadPointsObjectsCollection == null)
            {
                return;
            }
            BottomLeadPointsObjectsCollection = new List<List<IDrawObject>>();
            foreach (NestedList<IDrawObject> item3 in Proto_BottomLeadPointsObjectsCollection)
            {
                BottomLeadPointsObjectsCollection.Add(item3.List);
            }
        }

        private LastCutEdgeLeadPoint method_8(BevelCuttingType bevelCuttingType_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, NewLeadPointInput newLeadPointInput_0, bool bool_0 = false)
        {
            if (bevelCuttingType_0 != BevelCuttingType.Side)
            {
                bool bool_1 = false;
                List<IDrawObject> collection = CAxisHelper.CalculateCAxis(closeShapeTool_1.CloseShapeParam.DrawingObjects.CloneWithSameId(), bevelCuttingType_0, closeShapeTool_0.IsOuterShape, CuttingDirection, ref bool_1, bool_4: true);
                if (bool_1)
                {
                    CAxisHelper.SetCAxisStatus(bool_2: false);
                    CAxisHelper.SetInvalidCAxisWarningMessageStatus();
                    CAxisHelper.SetInvalidShape(CamShape);
                    return null;
                }
                closeShapeTool_1.CloseShapeParam.DrawingObjects.Clear();
                closeShapeTool_1.CloseShapeParam.DrawingObjects.AddRange(collection);
            }
            method_31(bevelCuttingType_0, closeShapeTool_1);
            NewLeadPointInput newLeadPointInput = new(closeShapeTool_1, newLeadPointInput_0.TargetCamShape, newLeadPointInput_0.NestedShapes, newLeadPointInput_0.Validity, newLeadPointInput_0.WarnIntersectionAction, newLeadPointInput_0.Configuration);
            newLeadPointInput.OriginalSideCloseShape = newLeadPointInput_0.OriginalSideCloseShape;
            newLeadPointInput.BevelType = bevelCuttingType_0;
            NewLeadPointInput newLeadPointInput_1 = newLeadPointInput;
            return LeadPointFactory.smethod_35(newLeadPointInput_1, closeShapeTool_0, bool_0) as LastCutEdgeLeadPoint;
        }

        private List<LastCutEdgeLeadPoint> method_9(BevelCuttingType bevelCuttingType_0, CloseShapeTool closeShapeTool_0, List<CloseShapeTool> list_0, NewLeadPointInput newLeadPointInput_0, bool bool_0 = false)
        {
            bool isOuterShape = list_0.First().IsOuterShape;
            List<IDrawObject> list = new();
            foreach (CloseShapeTool item2 in list_0)
            {
                list.AddRange(item2.CloseShapeParam.DrawingObjects.CloneWithSameId());
            }
            IDrawObject drawObject = list.FirstOrDefault((IDrawObject idrawObject_0) => idrawObject_0.ShapeParam.IsLastCut);
            if (drawObject != null)
            {
                drawObject.OperationMode.Mode = CommonEnums.eOperationMode.OpenShape;
            }
            List<CloseShapeTool> list2 = method_23(list, bevelCuttingType_0, !isOuterShape, CuttingDirection);
            if (list2 == null)
            {
                return null;
            }
            CloseShapeTool closeShapeTool = list_0.FirstOrDefault((CloseShapeTool closeShapeTool_1) => LastCutEdgeHelper.IsLastCutApplied(closeShapeTool_1));
            if (closeShapeTool != null)
            {
                for (int num = 0; num < list2.Count; num++)
                {
                    if (LastCutEdgeHelper.IsLastCutApplied(list2[num]))
                    {
                        list2[num] = closeShapeTool;
                        break;
                    }
                }
            }
            LastCutEdgeLeadPoint.smethod_24(list2.ToList());
            list2.RemoveAll((CloseShapeTool closeShapeTool_1) => LastCutEdgeHelper.IsLastCutApplied(closeShapeTool_1));
            List<LastCutEdgeLeadPoint> list3 = new();
            foreach (CloseShapeTool item3 in list2)
            {
                method_31(bevelCuttingType_0, item3);
                NewLeadPointInput newLeadPointInput = new(item3, newLeadPointInput_0.TargetCamShape, newLeadPointInput_0.NestedShapes, newLeadPointInput_0.Validity, newLeadPointInput_0.WarnIntersectionAction, newLeadPointInput_0.Configuration);
                newLeadPointInput.OriginalSideCloseShape = newLeadPointInput_0.OriginalSideCloseShape;
                newLeadPointInput.BevelType = bevelCuttingType_0;
                NewLeadPointInput newLeadPointInput_1 = newLeadPointInput;
                if (LeadPointFactory.smethod_35(newLeadPointInput_1, closeShapeTool_0, bool_0) is LastCutEdgeLeadPoint item)
                {
                    list3.Add(item);
                    continue;
                }
                return null;
            }
            return list3;
        }

        private List<LastCutEdgeLeadPoint> method_10(BevelCuttingType bevelCuttingType_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, NewLeadPointInput newLeadPointInput_0, bool bool_0)
        {
            bool isOuterShape = closeShapeTool_1.IsOuterShape;
            List<CloseShapeTool> splittedCloseShapesAccordingToCAxis = CAxisHelper.GetSplittedCloseShapesAccordingToCAxis(closeShapeTool_1.CloseShapeParam.DrawingObjects.CloneWithSameId(), OriginalSideCloseShape, bevelCuttingType_0, !isOuterShape, CuttingDirection);
            if (splittedCloseShapesAccordingToCAxis == null)
            {
                return null;
            }
            LastCutEdgeLeadPoint.smethod_24(splittedCloseShapesAccordingToCAxis.ToList());
            splittedCloseShapesAccordingToCAxis.RemoveAll((CloseShapeTool closeShapeTool_2) => LastCutEdgeHelper.IsLastCutApplied(closeShapeTool_2));
            List<LastCutEdgeLeadPoint> list = new();
            foreach (CloseShapeTool item2 in splittedCloseShapesAccordingToCAxis)
            {
                method_31(bevelCuttingType_0, item2);
                NewLeadPointInput newLeadPointInput = new(item2, newLeadPointInput_0.TargetCamShape, newLeadPointInput_0.NestedShapes, newLeadPointInput_0.Validity, newLeadPointInput_0.WarnIntersectionAction, newLeadPointInput_0.Configuration);
                newLeadPointInput.OriginalSideCloseShape = newLeadPointInput_0.OriginalSideCloseShape;
                newLeadPointInput.BevelType = bevelCuttingType_0;
                NewLeadPointInput newLeadPointInput_1 = newLeadPointInput;
                if (LeadPointFactory.smethod_35(newLeadPointInput_1, closeShapeTool_0, bool_0) is LastCutEdgeLeadPoint item)
                {
                    list.Add(item);
                    continue;
                }
                return null;
            }
            return list;
        }

        private LastCutEdgeLeadPoint method_11(BevelCuttingType bevelCuttingType_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, NewLeadPointInput newLeadPointInput_0)
        {
            BevelCuttingType transitType = GetTransitType(closeShapeTool_1.CloseShapeParam.DrawingObjects.First());
            if (transitType != BevelCuttingType.Side)
            {
                bool bool_ = false;
                List<IDrawObject> collection = CAxisHelper.CalculateCAxis(closeShapeTool_1.CloseShapeParam.DrawingObjects.CloneWithSameId(), transitType, closeShapeTool_0.IsOuterShape, CuttingDirection, ref bool_, bool_4: true);
                if (bool_)
                {
                    CAxisHelper.SetCAxisStatus(bool_2: false);
                    CAxisHelper.SetInvalidCAxisWarningMessageStatus();
                    CAxisHelper.SetInvalidShape(CamShape);
                    return null;
                }
                closeShapeTool_1.CloseShapeParam.DrawingObjects.Clear();
                closeShapeTool_1.CloseShapeParam.DrawingObjects.AddRange(collection);
            }
            method_31(bevelCuttingType_0, closeShapeTool_1);
            NewLeadPointInput newLeadPointInput = new(closeShapeTool_1, newLeadPointInput_0.TargetCamShape, newLeadPointInput_0.NestedShapes, newLeadPointInput_0.Validity, newLeadPointInput_0.WarnIntersectionAction, newLeadPointInput_0.Configuration);
            newLeadPointInput.OriginalSideCloseShape = newLeadPointInput_0.OriginalSideCloseShape;
            newLeadPointInput.BevelType = bevelCuttingType_0;
            NewLeadPointInput newLeadPointInput_1 = newLeadPointInput;
            return LeadPointFactory.smethod_35(newLeadPointInput_1, closeShapeTool_0) as LastCutEdgeLeadPoint;
        }

        private List<LastCutEdgeLeadPoint> method_12(BevelCuttingType bevelCuttingType_0, CloseShapeTool closeShapeTool_0, List<CloseShapeTool> list_0, NewLeadPointInput newLeadPointInput_0, bool bool_0)
        {
            bool bool_1 = list_0.First().IsOuterShape;
            List<IDrawObject> list = new();
            foreach (CloseShapeTool item2 in list_0)
            {
                list.AddRange(item2.CloseShapeParam.DrawingObjects.CloneWithSameId());
            }
            IDrawObject drawObject = list.FirstOrDefault((IDrawObject idrawObject_0) => idrawObject_0.ShapeParam.IsLastCut);
            if (drawObject != null)
            {
                drawObject.OperationMode.Mode = CommonEnums.eOperationMode.OpenShape;
            }
            List<IDrawObject> list2 = CAxisHelper.CalculateCAxisForTranistLeadPointObjects(list, CuttingDirection, bool_1);
            if (list2 == null)
            {
                if (!CAxisHelper.GetCAxisStatus())
                {
                    CAxisHelper.SetInvalidCAxisWarningMessageStatus();
                    CAxisHelper.SetInvalidShape(CamShape);
                }
                return null;
            }
            List<CloseShapeTool> list3 = method_24(list2);
            if (list3 == null)
            {
                return null;
            }
            list3.ForEach((CloseShapeTool closeShapeTool2) =>
            {
                closeShapeTool2.IsOuterShape = bool_1;
            });
            CloseShapeTool closeShapeTool = list_0.FirstOrDefault((CloseShapeTool closeShapeTool_1) => LastCutEdgeHelper.IsLastCutApplied(closeShapeTool_1));
            if (closeShapeTool != null)
            {
                for (int num = 0; num < list3.Count; num++)
                {
                    if (LastCutEdgeHelper.IsLastCutApplied(list3[num]))
                    {
                        list3[num] = closeShapeTool;
                        break;
                    }
                }
            }
            if (bool_0)
            {
                list3 = method_26(list3);
            }
            LastCutEdgeLeadPoint.smethod_24(list3.ToList());
            list3.RemoveAll((CloseShapeTool closeShapeTool_1) => LastCutEdgeHelper.IsLastCutApplied(closeShapeTool_1));
            List<LastCutEdgeLeadPoint> list4 = new();
            foreach (CloseShapeTool item3 in list3)
            {
                method_31(bevelCuttingType_0, item3);
                if (item3.OperationMode.Mode != CommonEnums.eOperationMode.MicroJoint)
                {
                    NewLeadPointInput newLeadPointInput = new(item3, newLeadPointInput_0.TargetCamShape, newLeadPointInput_0.NestedShapes, newLeadPointInput_0.Validity, newLeadPointInput_0.WarnIntersectionAction, newLeadPointInput_0.Configuration);
                    newLeadPointInput.OriginalSideCloseShape = newLeadPointInput_0.OriginalSideCloseShape;
                    newLeadPointInput.BevelType = bevelCuttingType_0;
                    NewLeadPointInput newLeadPointInput_1 = newLeadPointInput;
                    if (!(LeadPointFactory.smethod_35(newLeadPointInput_1, closeShapeTool_0) is LastCutEdgeLeadPoint item))
                    {
                        return null;
                    }
                    list4.Add(item);
                }
            }
            return list4;
        }

        private List<LastCutEdgeLeadPoint> method_13(BevelCuttingType bevelCuttingType_0, CloseShapeTool closeShapeTool_0, List<CloseShapeTool> list_0, NewLeadPointInput newLeadPointInput_0, bool bool_0, bool bool_1 = false)
        {
            if (bool_0)
            {
                list_0 = method_26(list_0);
            }
            LastCutEdgeLeadPoint.smethod_24(list_0.ToList());
            list_0.RemoveAll((CloseShapeTool closeShapeTool_1) => LastCutEdgeHelper.IsLastCutApplied(closeShapeTool_1));
            List<LastCutEdgeLeadPoint> list = new();
            foreach (CloseShapeTool item2 in list_0)
            {
                method_31(bevelCuttingType_0, item2);
                if (item2.OperationMode.Mode != CommonEnums.eOperationMode.MicroJoint)
                {
                    NewLeadPointInput newLeadPointInput = new(item2, newLeadPointInput_0.TargetCamShape, newLeadPointInput_0.NestedShapes, newLeadPointInput_0.Validity, newLeadPointInput_0.WarnIntersectionAction, newLeadPointInput_0.Configuration);
                    newLeadPointInput.OriginalSideCloseShape = newLeadPointInput_0.OriginalSideCloseShape;
                    newLeadPointInput.BevelType = bevelCuttingType_0;
                    NewLeadPointInput newLeadPointInput_1 = newLeadPointInput;
                    if (!(LeadPointFactory.smethod_35(newLeadPointInput_1, closeShapeTool_0, bool_1) is LastCutEdgeLeadPoint item))
                    {
                        return null;
                    }
                    list.Add(item);
                }
            }
            return list;
        }

        private bool method_14(LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint_0, NewLeadPointInput newLeadPointInput_0, bool bool_0)
        {
            List<BevelCuttingType> bevelCuttingSequence = newLeadPointInput_0.Configuration.BevelSetting.BevelCuttingSequence;
            CloseShapeTool closeShapeTool = ShapeHelper.CloneCloseShapeWithSameId(newLeadPointInput_0.TargetShape as CloseShapeTool, bool_0: true);
            CloseShapeTool topBevelCloseShape = closeShapeTool.TopBevelCloseShape;
            CloseShapeTool bottomBevelCloseShape = closeShapeTool.BottomBevelCloseShape;
            CloseShapeTool closeShapeTool2 = null;
            CloseShapeTool closeShapeTool3 = null;
            List<CloseShapeTool> list = null;
            List<LastCutEdgeLeadPoint> list2 = new();
            List<LastCutEdgeLeadPoint> list3 = new();
            bool flag = false;
            bool flag2 = false;
            bool flag3 = MicroJointHelper.HasMicroJoint(closeShapeTool);
            bool flag4;
            if (!(flag4 = BevelShapeHelper.IsBevelAppliedOnEdges(newLeadPointInput_0.OriginalSideCloseShape)))
            {
                flag4 = BevelShapeHelper.IsBevelExistOnEdgesOnly(newLeadPointInput_0.OriginalSideCloseShape, BevelCuttingType.Top);
            }
            if (flag4 && !bool_0)
            {
                flag = smethod_3(newLeadPointInput_0.OriginalSideCloseShape);
            }
            if (flag4 && !flag)
            {
                flag2 = true;
            }
            CommonEnums.eArc3PDirection eArc3PDirection_ = bool_0 ? CommonEnums.eArc3PDirection.kCCW : CommonEnums.eArc3PDirection.kCW;
            method_29(BevelCuttingType.Side, closeShapeTool, eArc3PDirection_);
            method_29(BevelCuttingType.Top, topBevelCloseShape, eArc3PDirection_, flag2);
            method_29(BevelCuttingType.Bottom, bottomBevelCloseShape, eArc3PDirection_, flag2);
            bool flag5 = false;
            if (!flag4 && !bool_0 && flag5 && !BevelShapeHelper.HasBevelCloseShape(newLeadPointInput_0.OriginalSideCloseShape, BevelCuttingType.Bottom) && !LeadHelper.smethod_43(newLeadPointInput_0.OriginalSideCloseShape))
            {
                closeShapeTool3 = ShapeHelper.CloneCloseShapeWithSameId(topBevelCloseShape, bool_0: true);
                if (!LoopHelper.CreateLoopsAutomatic(closeShapeTool3, newLeadPointInput_0.Configuration.LoopSetting, newLeadPointInput_0.NestedShapes))
                {
                    closeShapeTool3 = null;
                }
            }
            if (flag)
            {
                closeShapeTool2 = ShapeHelper.CloneCloseShapeWithSameId(closeShapeTool, bool_0: true);
                List<IDrawObject> list4 = MergeBevelToSideWhileSideIsZero(closeShapeTool2);
                if (list4 != null && list4.Count > 0)
                {
                    if (list4.Any((IDrawObject idrawObject_0) => idrawObject_0.ObjectType == CommonEnums.eShape.Arc))
                    {
                        list4 = ShapeHelper.ConvertShapesToLinesAndCurves(list4);
                    }
                    closeShapeTool2.CloseShapeParam.DrawingObjects.Clear();
                    closeShapeTool2.CloseShapeParam.DrawingObjects.AddRange(list4);
                }
                else
                {
                    closeShapeTool2 = null;
                }
            }
            if (mOldLeadPoint != null && mOldLeadPoint.LastCutEdgeLeadPoints != null)
            {
                mIsTopCloseShapeEligible = false;
                mIsSideCloseShapeEligible = false;
                mIsBottomCloseShapeEligible = false;
                mMultipleLastCutEdgeClickOrder = LastCutEdgeHelper.GetExistingMultipleLastCutEdgeClickOrder(mOldLeadPoint);
                List<LastCutEdgeLeadPoint> list5 = mOldLeadPoint.LastCutEdgeLeadPoints.Where((LastCutEdgeLeadPoint lastCutEdgeLeadPoint_0) => lastCutEdgeLeadPoint_0.HasLastCut).ToList();
                if (list5 != null && list5.Count > 0)
                {
                    foreach (LastCutEdgeLeadPoint item in list5)
                    {
                        switch (item.Type)
                        {
                            case BevelCuttingType.Side:
                                if (closeShapeTool != null)
                                {
                                    mIsSideCloseShapeEligible = true;
                                    if (closeShapeTool2 != null)
                                    {
                                        LastCutEdgeHelper.CopyMultipleLastCutParameter(item.DrawObjects, closeShapeTool2.CloseShapeParam.DrawingObjects);
                                    }
                                    else
                                    {
                                        LastCutEdgeHelper.CopyMultipleLastCutParameter(item.DrawObjects, closeShapeTool.CloseShapeParam.DrawingObjects);
                                    }
                                }
                                break;
                            case BevelCuttingType.Top:
                                if (topBevelCloseShape != null)
                                {
                                    mIsTopCloseShapeEligible = true;
                                    if (closeShapeTool3 != null)
                                    {
                                        LastCutEdgeHelper.CopyMultipleLastCutParameter(item.DrawObjects, closeShapeTool3.CloseShapeParam.DrawingObjects);
                                    }
                                    else
                                    {
                                        LastCutEdgeHelper.CopyMultipleLastCutParameter(item.DrawObjects, topBevelCloseShape.CloseShapeParam.DrawingObjects);
                                    }
                                }
                                break;
                            case BevelCuttingType.Bottom:
                                if (bottomBevelCloseShape != null)
                                {
                                    mIsBottomCloseShapeEligible = true;
                                    LastCutEdgeHelper.CopyMultipleLastCutParameter(item.DrawObjects, bottomBevelCloseShape.CloseShapeParam.DrawingObjects);
                                }
                                break;
                        }
                    }
                }
                if (flag2)
                {
                    if (!mIsTopCloseShapeEligible)
                    {
                        mIsTopCloseShapeEligible = closeShapeTool3 != null;
                    }
                    if (!mIsTopCloseShapeEligible)
                    {
                        mIsTopCloseShapeEligible = topBevelCloseShape != null;
                    }
                    if (!mIsBottomCloseShapeEligible)
                    {
                        mIsBottomCloseShapeEligible = bottomBevelCloseShape != null;
                    }
                }
            }
            IsAnyNonTransitBevelFound((closeShapeTool3 == null) ? topBevelCloseShape : closeShapeTool3, out bool bool_1, out bool bool_2);
            foreach (BevelCuttingType item2 in bevelCuttingSequence)
            {
                switch (item2)
                {
                    case BevelCuttingType.Side:
                        {
                            if (!mIsSideCloseShapeEligible)
                            {
                                break;
                            }
                            CloseShapeTool closeShapeTool12 = (closeShapeTool2 == null) ? closeShapeTool : closeShapeTool2;
                            bool flag6;
                            if (flag6 = LastCutEdgeHelper.HasMultipleLastCutEdges(closeShapeTool12))
                            {
                                list = (closeShapeTool2 != null) ? method_21(BevelCuttingType.Side, closeShapeTool2) : method_21(BevelCuttingType.Side, closeShapeTool);
                                if (list == null)
                                {
                                    break;
                                }
                                bool flag11 = false;
                                if (closeShapeTool12.IsOuterShape)
                                {
                                    flag11 = smethod_3(closeShapeTool12);
                                }
                                LastCutEdgeLeadPoint.smethod_25(list);
                                for (int num9 = 0; num9 < list.Count; num9++)
                                {
                                    CloseShapeTool closeShapeTool13 = list[num9];
                                    bool bool_3;
                                    if (flag11)
                                    {
                                        bool flag12 = LastCutEdgeHelper.IsLastCutApplied(closeShapeTool13);
                                        List<LastCutEdgeLeadPoint> list14 = method_17(BevelCuttingType.Side, closeShapeTool, closeShapeTool13, newLeadPointInput_0, bool_0: false, flag12);
                                        if (list14 == null)
                                        {
                                            return false;
                                        }
                                        list14.ForEach((LastCutEdgeLeadPoint lastCutEdgeLeadPoint_0) =>
                                        {
                                            lastCutEdgeLeadPoint_0.SetLeadObject();
                                        });
                                        if (flag12)
                                        {
                                            list3.AddRange(list14);
                                        }
                                        else
                                        {
                                            list2.AddRange(list14);
                                        }
                                    }
                                    else if (bool_3 = LastCutEdgeHelper.IsLastCutApplied(closeShapeTool13))
                                    {
                                        if (MicroJointHelper.HasMicroJoint(closeShapeTool13) && closeShapeTool13.CloseShapeParam.DrawingObjects.Count == 1)
                                        {
                                            method_31(BevelCuttingType.Side, closeShapeTool13);
                                            continue;
                                        }
                                        List<LastCutEdgeLeadPoint> list15 = method_16(BevelCuttingType.Side, closeShapeTool, closeShapeTool13, newLeadPointInput_0, bool_0: false, bool_3);
                                        if (list15 == null)
                                        {
                                            return false;
                                        }
                                        list15.ForEach((LastCutEdgeLeadPoint lastCutEdgeLeadPoint_0) =>
                                        {
                                            lastCutEdgeLeadPoint_0.SetLeadObject();
                                        });
                                        list3.AddRange(list15);
                                    }
                                    else if (flag3)
                                    {
                                        List<LastCutEdgeLeadPoint> list16 = method_18(BevelCuttingType.Side, closeShapeTool, closeShapeTool13, newLeadPointInput_0, flag3);
                                        if (list16 == null)
                                        {
                                            return false;
                                        }
                                        list16.ForEach((LastCutEdgeLeadPoint lastCutEdgeLeadPoint_0) =>
                                        {
                                            lastCutEdgeLeadPoint_0.SetLeadObject();
                                        });
                                        list2.AddRange(list16);
                                    }
                                    else
                                    {
                                        List<LastCutEdgeLeadPoint> list17 = method_16(BevelCuttingType.Side, closeShapeTool, closeShapeTool13, newLeadPointInput_0, bool_0: false, bool_3);
                                        if (list17 == null)
                                        {
                                            return false;
                                        }
                                        list17.ForEach((LastCutEdgeLeadPoint lastCutEdgeLeadPoint_0) =>
                                        {
                                            lastCutEdgeLeadPoint_0.SetLeadObject();
                                        });
                                        list2.AddRange(list17);
                                    }
                                }
                                break;
                            }
                            list = (closeShapeTool2 != null) ? method_19(BevelCuttingType.Side, closeShapeTool2) : method_19(BevelCuttingType.Side, closeShapeTool);
                            if (list == null)
                            {
                                break;
                            }
                            bool flag13 = false;
                            if (closeShapeTool12.IsOuterShape)
                            {
                                flag13 = smethod_3(closeShapeTool12);
                            }
                            LastCutEdgeLeadPoint.smethod_24(list);
                            for (int num10 = 0; num10 < list.Count; num10++)
                            {
                                CloseShapeTool closeShapeTool14 = list[num10];
                                if (flag13)
                                {
                                    if (LastCutEdgeHelper.IsLastCutApplied(closeShapeTool14))
                                    {
                                        LastCutEdgeLeadPoint lastCutEdgeLeadPoint5 = method_11(BevelCuttingType.Side, closeShapeTool, closeShapeTool14, newLeadPointInput_0);
                                        if (lastCutEdgeLeadPoint5 != null)
                                        {
                                            lastCutEdgeLeadPoint5.SetLeadObject();
                                            list3.Add(lastCutEdgeLeadPoint5);
                                            continue;
                                        }
                                        return false;
                                    }
                                    List<LastCutEdgeLeadPoint> list18 = method_12(BevelCuttingType.Side, closeShapeTool, list.ToList(), newLeadPointInput_0, flag3);
                                    if (list18 == null)
                                    {
                                        return false;
                                    }
                                    list18.ForEach((LastCutEdgeLeadPoint lastCutEdgeLeadPoint_0) =>
                                    {
                                        lastCutEdgeLeadPoint_0.SetLeadObject();
                                    });
                                    list2.AddRange(list18);
                                }
                                else if (LastCutEdgeHelper.IsLastCutApplied(closeShapeTool14))
                                {
                                    if (MicroJointHelper.HasMicroJoint(closeShapeTool14) && closeShapeTool14.CloseShapeParam.DrawingObjects.Count == 1)
                                    {
                                        method_31(BevelCuttingType.Side, closeShapeTool14);
                                        continue;
                                    }
                                    LastCutEdgeLeadPoint lastCutEdgeLeadPoint6 = method_8(BevelCuttingType.Side, closeShapeTool, closeShapeTool14, newLeadPointInput_0);
                                    if (lastCutEdgeLeadPoint6 == null)
                                    {
                                        return false;
                                    }
                                    lastCutEdgeLeadPoint6.SetLeadObject();
                                    list3.Add(lastCutEdgeLeadPoint6);
                                }
                                else if (flag3)
                                {
                                    List<LastCutEdgeLeadPoint> list19 = method_13(BevelCuttingType.Side, closeShapeTool, list.ToList(), newLeadPointInput_0, flag3);
                                    if (list19 == null)
                                    {
                                        return false;
                                    }
                                    list19.ForEach((LastCutEdgeLeadPoint lastCutEdgeLeadPoint_0) =>
                                    {
                                        lastCutEdgeLeadPoint_0.SetLeadObject();
                                    });
                                    list2.AddRange(list19);
                                }
                                else
                                {
                                    LastCutEdgeLeadPoint lastCutEdgeLeadPoint7 = method_8(BevelCuttingType.Side, closeShapeTool, closeShapeTool14, newLeadPointInput_0);
                                    if (lastCutEdgeLeadPoint7 == null)
                                    {
                                        return false;
                                    }
                                    lastCutEdgeLeadPoint7.SetLeadObject();
                                    list2.Add(lastCutEdgeLeadPoint7);
                                }
                            }
                            break;
                        }
                    case BevelCuttingType.Top:
                        {
                            if (!mIsTopCloseShapeEligible)
                            {
                                mIsTopCloseShapeEligible = bool_1;
                            }
                            if (!mIsTopCloseShapeEligible || topBevelCloseShape == null)
                            {
                                break;
                            }
                            bool flag6 = LastCutEdgeHelper.HasMultipleLastCutEdges((closeShapeTool3 == null) ? topBevelCloseShape : closeShapeTool3);
                            if (flag2)
                            {
                                if (flag6)
                                {
                                    list = (closeShapeTool3 != null) ? method_21(BevelCuttingType.Top, closeShapeTool3) : method_21(BevelCuttingType.Top, topBevelCloseShape);
                                    if ((list == null || list.Count == 0) && !method_15((closeShapeTool3 == null) ? topBevelCloseShape : closeShapeTool3, ref list, bool_0: true))
                                    {
                                        break;
                                    }
                                    LastCutEdgeLeadPoint.smethod_25(list);
                                    for (int num5 = 0; num5 < list.Count; num5++)
                                    {
                                        CloseShapeTool closeShapeTool8 = list[num5];
                                        bool flag9 = LastCutEdgeHelper.IsLastCutApplied(closeShapeTool8);
                                        List<LastCutEdgeLeadPoint> list10 = method_16(BevelCuttingType.Top, topBevelCloseShape, closeShapeTool8, newLeadPointInput_0, flag2, flag9);
                                        if (list10 != null && list10.Count != 0)
                                        {
                                            list10.ForEach((LastCutEdgeLeadPoint lastCutEdgeLeadPoint_0) =>
                                            {
                                                lastCutEdgeLeadPoint_0.SetLeadObject();
                                            });
                                            if (flag9)
                                            {
                                                list3.AddRange(list10);
                                            }
                                            else
                                            {
                                                list2.AddRange(list10);
                                            }
                                            continue;
                                        }
                                        return false;
                                    }
                                    break;
                                }
                                list = (closeShapeTool3 != null) ? method_20(BevelCuttingType.Top, closeShapeTool3) : method_20(BevelCuttingType.Top, topBevelCloseShape);
                                if ((list == null || list.Count == 0) && !method_15((closeShapeTool3 == null) ? topBevelCloseShape : closeShapeTool3, ref list, bool_0: true))
                                {
                                    break;
                                }
                                LastCutEdgeLeadPoint.smethod_24(list);
                                for (int num6 = 0; num6 < list.Count; num6++)
                                {
                                    CloseShapeTool closeShapeTool9 = list[num6];
                                    if (LastCutEdgeHelper.IsLastCutApplied(closeShapeTool9))
                                    {
                                        LastCutEdgeLeadPoint lastCutEdgeLeadPoint3 = method_8(BevelCuttingType.Top, topBevelCloseShape, closeShapeTool9, newLeadPointInput_0, flag2);
                                        if (lastCutEdgeLeadPoint3 != null)
                                        {
                                            lastCutEdgeLeadPoint3.SetLeadObject();
                                            list3.Add(lastCutEdgeLeadPoint3);
                                            continue;
                                        }
                                        return false;
                                    }
                                    List<LastCutEdgeLeadPoint> list11 = method_10(BevelCuttingType.Top, topBevelCloseShape, closeShapeTool9, newLeadPointInput_0, flag2);
                                    if (list11 != null)
                                    {
                                        list11.ForEach((LastCutEdgeLeadPoint lastCutEdgeLeadPoint_0) =>
                                        {
                                            lastCutEdgeLeadPoint_0.SetLeadObject();
                                        });
                                        list2.AddRange(list11);
                                        continue;
                                    }
                                    return false;
                                }
                                break;
                            }
                            if (flag6)
                            {
                                list = (closeShapeTool3 != null) ? method_21(BevelCuttingType.Top, closeShapeTool3) : method_21(BevelCuttingType.Top, topBevelCloseShape);
                                if ((list == null || list.Count == 0) && !method_15((closeShapeTool3 == null) ? topBevelCloseShape : closeShapeTool3, ref list, bool_0: true))
                                {
                                    break;
                                }
                                LastCutEdgeLeadPoint.smethod_25(list);
                                for (int num7 = 0; num7 < list.Count; num7++)
                                {
                                    CloseShapeTool closeShapeTool10 = list[num7];
                                    bool flag10 = LastCutEdgeHelper.IsLastCutApplied(closeShapeTool10);
                                    List<LastCutEdgeLeadPoint> list12 = method_16(BevelCuttingType.Top, topBevelCloseShape, closeShapeTool10, newLeadPointInput_0, flag2, flag10);
                                    if (list12 != null && list12.Count != 0)
                                    {
                                        list12.ForEach((LastCutEdgeLeadPoint lastCutEdgeLeadPoint_0) =>
                                        {
                                            lastCutEdgeLeadPoint_0.SetLeadObject();
                                        });
                                        if (flag10)
                                        {
                                            list3.AddRange(list12);
                                        }
                                        else
                                        {
                                            list2.AddRange(list12);
                                        }
                                        continue;
                                    }
                                    return false;
                                }
                                break;
                            }
                            list = (closeShapeTool3 != null) ? method_19(BevelCuttingType.Top, closeShapeTool3) : method_19(BevelCuttingType.Top, topBevelCloseShape);
                            if ((list == null || list.Count == 0) && !method_15((closeShapeTool3 == null) ? topBevelCloseShape : closeShapeTool3, ref list, bool_0: true))
                            {
                                break;
                            }
                            LastCutEdgeLeadPoint.smethod_24(list);
                            for (int num8 = 0; num8 < list.Count; num8++)
                            {
                                CloseShapeTool closeShapeTool11 = list[num8];
                                if (LastCutEdgeHelper.IsLastCutApplied(closeShapeTool11))
                                {
                                    LastCutEdgeLeadPoint lastCutEdgeLeadPoint4 = method_8(BevelCuttingType.Top, topBevelCloseShape, closeShapeTool11, newLeadPointInput_0);
                                    if (lastCutEdgeLeadPoint4 != null)
                                    {
                                        lastCutEdgeLeadPoint4.SetLeadObject();
                                        list3.Add(lastCutEdgeLeadPoint4);
                                        continue;
                                    }
                                    return false;
                                }
                                List<LastCutEdgeLeadPoint> list13 = method_9(BevelCuttingType.Top, topBevelCloseShape, list.ToList(), newLeadPointInput_0);
                                if (list13 != null)
                                {
                                    list13.ForEach((LastCutEdgeLeadPoint lastCutEdgeLeadPoint_0) =>
                                    {
                                        lastCutEdgeLeadPoint_0.SetLeadObject();
                                    });
                                    list2.AddRange(list13);
                                    continue;
                                }
                                return false;
                            }
                            break;
                        }
                    case BevelCuttingType.Bottom:
                        {
                            if (!mIsBottomCloseShapeEligible)
                            {
                                mIsBottomCloseShapeEligible = bool_2;
                            }
                            if (!mIsBottomCloseShapeEligible || bottomBevelCloseShape == null)
                            {
                                break;
                            }
                            bool flag6 = LastCutEdgeHelper.HasMultipleLastCutEdges(bottomBevelCloseShape);
                            if (flag2)
                            {
                                if (flag6)
                                {
                                    list = method_21(BevelCuttingType.Bottom, bottomBevelCloseShape);
                                    if ((list == null || list.Count == 0) && !method_15(bottomBevelCloseShape, ref list, bool_0: false))
                                    {
                                        break;
                                    }
                                    LastCutEdgeLeadPoint.smethod_25(list);
                                    for (int num = 0; num < list.Count; num++)
                                    {
                                        CloseShapeTool closeShapeTool4 = list[num];
                                        bool flag7 = LastCutEdgeHelper.IsLastCutApplied(closeShapeTool4);
                                        List<LastCutEdgeLeadPoint> list6 = method_16(BevelCuttingType.Bottom, bottomBevelCloseShape, closeShapeTool4, newLeadPointInput_0, flag2, flag7);
                                        if (list6 != null && list6.Count != 0)
                                        {
                                            list6.ForEach((LastCutEdgeLeadPoint lastCutEdgeLeadPoint_0) =>
                                            {
                                                lastCutEdgeLeadPoint_0.SetLeadObject();
                                            });
                                            if (flag7)
                                            {
                                                list3.AddRange(list6);
                                            }
                                            else
                                            {
                                                list2.AddRange(list6);
                                            }
                                            continue;
                                        }
                                        return false;
                                    }
                                    break;
                                }
                                list = method_20(BevelCuttingType.Bottom, bottomBevelCloseShape);
                                if ((list == null || list.Count == 0) && !method_15(bottomBevelCloseShape, ref list, bool_0: false))
                                {
                                    break;
                                }
                                LastCutEdgeLeadPoint.smethod_24(list);
                                for (int num2 = 0; num2 < list.Count; num2++)
                                {
                                    CloseShapeTool closeShapeTool5 = list[num2];
                                    if (LastCutEdgeHelper.IsLastCutApplied(closeShapeTool5))
                                    {
                                        LastCutEdgeLeadPoint lastCutEdgeLeadPoint = method_8(BevelCuttingType.Bottom, bottomBevelCloseShape, closeShapeTool5, newLeadPointInput_0, flag2);
                                        if (lastCutEdgeLeadPoint != null)
                                        {
                                            lastCutEdgeLeadPoint.SetLeadObject();
                                            list3.Add(lastCutEdgeLeadPoint);
                                            continue;
                                        }
                                        return false;
                                    }
                                    List<LastCutEdgeLeadPoint> list7 = method_10(BevelCuttingType.Bottom, bottomBevelCloseShape, closeShapeTool5, newLeadPointInput_0, flag2);
                                    if (list7 != null)
                                    {
                                        list7.ForEach((LastCutEdgeLeadPoint lastCutEdgeLeadPoint_0) =>
                                        {
                                            lastCutEdgeLeadPoint_0.SetLeadObject();
                                        });
                                        list2.AddRange(list7);
                                        continue;
                                    }
                                    return false;
                                }
                                break;
                            }
                            if (flag6)
                            {
                                list = method_21(BevelCuttingType.Bottom, bottomBevelCloseShape);
                                if ((list == null || list.Count == 0) && !method_15(bottomBevelCloseShape, ref list, bool_0: false))
                                {
                                    break;
                                }
                                LastCutEdgeLeadPoint.smethod_25(list);
                                for (int num3 = 0; num3 < list.Count; num3++)
                                {
                                    CloseShapeTool closeShapeTool6 = list[num3];
                                    bool flag8 = LastCutEdgeHelper.IsLastCutApplied(closeShapeTool6);
                                    List<LastCutEdgeLeadPoint> list8 = method_16(BevelCuttingType.Bottom, bottomBevelCloseShape, closeShapeTool6, newLeadPointInput_0, flag2, flag8);
                                    if (list8 != null && list8.Count != 0)
                                    {
                                        list8.ForEach((LastCutEdgeLeadPoint lastCutEdgeLeadPoint_0) =>
                                        {
                                            lastCutEdgeLeadPoint_0.SetLeadObject();
                                        });
                                        if (flag8)
                                        {
                                            list3.AddRange(list8);
                                        }
                                        else
                                        {
                                            list2.AddRange(list8);
                                        }
                                        continue;
                                    }
                                    return false;
                                }
                                break;
                            }
                            list = method_19(BevelCuttingType.Bottom, bottomBevelCloseShape);
                            if ((list == null || list.Count == 0) && !method_15(bottomBevelCloseShape, ref list, bool_0: false))
                            {
                                break;
                            }
                            LastCutEdgeLeadPoint.smethod_24(list);
                            for (int num4 = 0; num4 < list.Count; num4++)
                            {
                                CloseShapeTool closeShapeTool7 = list[num4];
                                if (LastCutEdgeHelper.IsLastCutApplied(closeShapeTool7))
                                {
                                    LastCutEdgeLeadPoint lastCutEdgeLeadPoint2 = method_8(BevelCuttingType.Bottom, bottomBevelCloseShape, closeShapeTool7, newLeadPointInput_0);
                                    if (lastCutEdgeLeadPoint2 != null)
                                    {
                                        lastCutEdgeLeadPoint2.SetLeadObject();
                                        list3.Add(lastCutEdgeLeadPoint2);
                                        continue;
                                    }
                                    return false;
                                }
                                List<LastCutEdgeLeadPoint> list9 = method_9(BevelCuttingType.Bottom, bottomBevelCloseShape, list.ToList(), newLeadPointInput_0);
                                if (list9 != null)
                                {
                                    list9.ForEach((LastCutEdgeLeadPoint lastCutEdgeLeadPoint_0) =>
                                    {
                                        lastCutEdgeLeadPoint_0.SetLeadObject();
                                    });
                                    list2.AddRange(list9);
                                    continue;
                                }
                                return false;
                            }
                            break;
                        }
                }
            }
            method_30();
            if (list2 != null && list2.Count > 0)
            {
                lastCutCloseShapeLeadPoint_0.LastCutEdgeLeadPoints.AddRange(list2);
            }
            if (list3 != null && list3.Count > 0)
            {
                list3.ForEach((LastCutEdgeLeadPoint lastCutEdgeLeadPoint_0) =>
                {
                    lastCutEdgeLeadPoint_0.HasLastCut = true;
                });
                lastCutCloseShapeLeadPoint_0.LastCutEdgeLeadPoints.AddRange(list3);
            }
            method_27(lastCutCloseShapeLeadPoint_0, newLeadPointInput_0, flag2);
            lastCutCloseShapeLeadPoint_0.LeadInPoint = lastCutCloseShapeLeadPoint_0.LastCutEdgeLeadPoints.First().LeadInPoint;
            lastCutCloseShapeLeadPoint_0.LiPointOnShape = lastCutCloseShapeLeadPoint_0.LastCutEdgeLeadPoints.First().LiPointOnShape;
            lastCutCloseShapeLeadPoint_0.LeadOutPoint = lastCutCloseShapeLeadPoint_0.LastCutEdgeLeadPoints.Last().LeadOutPoint;
            lastCutCloseShapeLeadPoint_0.LoPointOnShape = lastCutCloseShapeLeadPoint_0.LastCutEdgeLeadPoints.Last().LoPointOnShape;
            lastCutCloseShapeLeadPoint_0.LiloPointOnShape = lastCutCloseShapeLeadPoint_0.LastCutEdgeLeadPoints.Last().LiloPointOnShape;
            return true;
        }

        private bool method_15(CloseShapeTool closeShapeTool_0, ref List<CloseShapeTool> list_0, bool bool_0)
        {
            if (closeShapeTool_0 == null)
            {
                return false;
            }
            if (list_0 == null)
            {
                list_0 = new List<CloseShapeTool>();
            }
            List<IDrawObject> list = new();
            bool result = false;
            foreach (IDrawObject drawingObject in closeShapeTool_0.CloseShapeParam.DrawingObjects)
            {
                if (!IsSideAndBevelTransitionApplicable(drawingObject, bool_0))
                {
                    list.Add(drawingObject);
                }
                else if (list.Count > 0)
                {
                    CloseShapeTool item = CloseShapeTool.CreateCloseShapeFromShapes(list);
                    list_0.Add(item);
                    list = new List<IDrawObject>();
                    result = true;
                }
            }
            if (list.Count > 0)
            {
                CloseShapeTool item2 = CloseShapeTool.CreateCloseShapeFromShapes(list);
                list_0.Add(item2);
                result = true;
            }
            return result;
        }

        private List<LastCutEdgeLeadPoint> method_16(BevelCuttingType bevelCuttingType_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, NewLeadPointInput newLeadPointInput_0, bool bool_0, bool bool_1)
        {
            bool isOuterShape = closeShapeTool_1.IsOuterShape;
            List<CloseShapeTool> list = null;
            if (bevelCuttingType_0 != BevelCuttingType.Side)
            {
                list = CAxisHelper.GetSplittedCloseShapesAccordingToCAxis(closeShapeTool_1.CloseShapeParam.DrawingObjects.CloneWithSameId(), OriginalSideCloseShape, bevelCuttingType_0, !isOuterShape, CuttingDirection, bool_3: true);
                if (list == null)
                {
                    return null;
                }
            }
            else
            {
                List<CloseShapeTool> list2 = new();
                list2.Add(closeShapeTool_1);
                list = list2;
            }
            LastCutEdgeLeadPoint.smethod_25(list.ToList());
            if (!bool_1)
            {
                list.RemoveAll((CloseShapeTool closeShapeTool_2) => LastCutEdgeHelper.IsLastCutApplied(closeShapeTool_2));
            }
            List<LastCutEdgeLeadPoint> list3 = new();
            foreach (CloseShapeTool item2 in list)
            {
                method_31(bevelCuttingType_0, item2);
                NewLeadPointInput newLeadPointInput = new(item2, newLeadPointInput_0.TargetCamShape, newLeadPointInput_0.NestedShapes, newLeadPointInput_0.Validity, newLeadPointInput_0.WarnIntersectionAction, newLeadPointInput_0.Configuration);
                newLeadPointInput.OriginalSideCloseShape = newLeadPointInput_0.OriginalSideCloseShape;
                newLeadPointInput.BevelType = bevelCuttingType_0;
                NewLeadPointInput newLeadPointInput_1 = newLeadPointInput;
                if (LeadPointFactory.smethod_35(newLeadPointInput_1, closeShapeTool_0, bool_0) is LastCutEdgeLeadPoint item)
                {
                    list3.Add(item);
                    continue;
                }
                return null;
            }
            return list3;
        }

        private List<LastCutEdgeLeadPoint> method_17(BevelCuttingType bevelCuttingType_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, NewLeadPointInput newLeadPointInput_0, bool bool_0, bool bool_1)
        {
            bool isOuterShape = closeShapeTool_1.IsOuterShape;
            bool flag = BevelShapeHelper.HasBevelParameters(closeShapeTool_1);
            List<CloseShapeTool> list = null;
            if (flag)
            {
                list = CAxisHelper.GetSplittedTransitCloseShapesAccordingToCAxis(closeShapeTool_1.CloseShapeParam.DrawingObjects.CloneWithSameId(), OriginalSideCloseShape, CuttingDirection, !isOuterShape, bool_1);
                if (list == null)
                {
                    return null;
                }
            }
            else
            {
                List<CloseShapeTool> list2 = new();
                list2.Add(closeShapeTool_1);
                list = list2;
            }
            LastCutEdgeLeadPoint.smethod_25(list.ToList());
            if (!bool_1)
            {
                list.RemoveAll((CloseShapeTool closeShapeTool_2) => LastCutEdgeHelper.IsLastCutApplied(closeShapeTool_2));
            }
            List<LastCutEdgeLeadPoint> list3 = new();
            foreach (CloseShapeTool item2 in list)
            {
                method_31(bevelCuttingType_0, item2);
                NewLeadPointInput newLeadPointInput = new(item2, newLeadPointInput_0.TargetCamShape, newLeadPointInput_0.NestedShapes, newLeadPointInput_0.Validity, newLeadPointInput_0.WarnIntersectionAction, newLeadPointInput_0.Configuration);
                newLeadPointInput.OriginalSideCloseShape = newLeadPointInput_0.OriginalSideCloseShape;
                newLeadPointInput.BevelType = bevelCuttingType_0;
                NewLeadPointInput newLeadPointInput_1 = newLeadPointInput;
                if (LeadPointFactory.smethod_35(newLeadPointInput_1, closeShapeTool_0, bool_0) is LastCutEdgeLeadPoint item)
                {
                    list3.Add(item);
                    continue;
                }
                return null;
            }
            return list3;
        }

        private List<LastCutEdgeLeadPoint> method_18(BevelCuttingType bevelCuttingType_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, NewLeadPointInput newLeadPointInput_0, bool bool_0, bool bool_1 = false)
        {
            List<CloseShapeTool> list = new();
            list.Add(closeShapeTool_1);
            List<CloseShapeTool> list2 = list;
            if (bool_0)
            {
                list2 = method_26(list2);
            }
            LastCutEdgeLeadPoint.smethod_25(list2.ToList());
            List<LastCutEdgeLeadPoint> list3 = new();
            foreach (CloseShapeTool item2 in list2)
            {
                method_31(bevelCuttingType_0, item2);
                if (item2.OperationMode.Mode != CommonEnums.eOperationMode.MicroJoint)
                {
                    NewLeadPointInput newLeadPointInput = new(item2, newLeadPointInput_0.TargetCamShape, newLeadPointInput_0.NestedShapes, newLeadPointInput_0.Validity, newLeadPointInput_0.WarnIntersectionAction, newLeadPointInput_0.Configuration);
                    newLeadPointInput.OriginalSideCloseShape = newLeadPointInput_0.OriginalSideCloseShape;
                    newLeadPointInput.BevelType = bevelCuttingType_0;
                    NewLeadPointInput newLeadPointInput_1 = newLeadPointInput;
                    if (!(LeadPointFactory.smethod_35(newLeadPointInput_1, closeShapeTool_0, bool_1) is LastCutEdgeLeadPoint item))
                    {
                        return null;
                    }
                    list3.Add(item);
                }
            }
            return list3;
        }

        private List<CloseShapeTool> method_19(BevelCuttingType bevelCuttingType_0, CloseShapeTool closeShapeTool_0)
        {
            if (closeShapeTool_0 == null)
            {
                return null;
            }
            List<IDrawObject> list = LastCutEdgeHelper.ArrangeShapesAsPerLastCut(closeShapeTool_0.CloseShapeParam.DrawingObjects, bool_0: false);
            if (list != null && list.Count != 0)
            {
                if (LoopHelper.HasLoops(closeShapeTool_0))
                {
                    CloseShapeTool closeShapeTool = ShapeHelper.CloneCloseShapeWithSameId(closeShapeTool_0);
                    closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
                    closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(list);
                    IDrawObject idrawObject_ = list.Last();
                    List<List<IDrawObject>> loops = LoopHelper.GetLoops(closeShapeTool);
                    if (loops != null)
                    {
                        foreach (List<IDrawObject> item in loops)
                        {
                            IDrawObject idrawObject_2 = item.First();
                            IDrawObject idrawObject_3 = item.Last();
                            bool flag;
                            if (!(flag = ShapeHelper.IsObjectsConnected(idrawObject_, idrawObject_2)))
                            {
                                flag = ShapeHelper.IsObjectsConnected(idrawObject_, idrawObject_3);
                            }
                            if (flag)
                            {
                                bool flag2;
                                if (!(flag2 = LoopHelper.DeleteLoopsManually(bevelCuttingType_0, closeShapeTool, item)))
                                {
                                    return null;
                                }
                                if (flag2 && BevelShapeHelper.HasBevelParameters(closeShapeTool))
                                {
                                    GeneratedCurveAddRemoveHelper.RemoveReplaceGeneratedCurves(closeShapeTool);
                                }
                            }
                        }
                        list = closeShapeTool.CloseShapeParam.DrawingObjects;
                    }
                }
                CloseShapeTool closeShapeTool2 = CloseShapeTool.CreateCloseShapeFromShapes(list.Take(list.Count - 1).ToList());
                if (closeShapeTool2 == null)
                {
                    return null;
                }
                List<IDrawObject> list2 = new();
                list2.Add(list.Last());
                CloseShapeTool closeShapeTool3 = CloseShapeTool.CreateCloseShapeFromShapes(list2);
                if (closeShapeTool3 == null)
                {
                    return null;
                }
                IDrawObject idrawObject_4 = closeShapeTool3.CloseShapeParam.DrawingObjects.First();
                List<IDrawObject> drawingObjects = closeShapeTool2.CloseShapeParam.DrawingObjects;
                smethod_24(idrawObject_4, drawingObjects, bool_0: false);
                smethod_24(idrawObject_4, drawingObjects, bool_0: true);
                List<CloseShapeTool> list3 = new();
                list3.Add(closeShapeTool2);
                list3.Add(closeShapeTool3);
                List<CloseShapeTool> list4 = list3;
                list4.ForEach((CloseShapeTool closeShapeTool4) =>
                {
                    closeShapeTool4.IsOuterShape = closeShapeTool_0.IsOuterShape;
                    closeShapeTool4.OperationMode = new OperationInfo(closeShapeTool_0.OperationMode.Mode);
                });
                return list4;
            }
            return null;
        }

        private static void smethod_24(IDrawObject idrawObject_0, List<IDrawObject> list_0, bool bool_0)
        {
            if (list_0.Count < 2)
            {
                return;
            }
            double connectionTolerance = CommonConstants.ConnectionTolerance;
            IDrawObject drawObject;
            IDrawObject drawObject2;
            if (bool_0)
            {
                drawObject = list_0.Last();
                drawObject2 = list_0[list_0.Count - 2];
            }
            else
            {
                drawObject = list_0.First();
                drawObject2 = list_0[1];
            }
            if (!drawObject.ShapeParam.IsGeneratedObject())
            {
                return;
            }
            StartPointEndPointPair startPointEndPointPair = ShapeHelper.GetStartPointEndPointPair(drawObject);
            StartPointEndPointPair startPointEndPointPair2 = ShapeHelper.GetStartPointEndPointPair(idrawObject_0);
            if (startPointEndPointPair.StartPoint.IsConnected(startPointEndPointPair2.StartPoint, connectionTolerance) || startPointEndPointPair.EndPoint.IsConnected(startPointEndPointPair2.StartPoint, connectionTolerance) || startPointEndPointPair.StartPoint.IsConnected(startPointEndPointPair2.EndPoint, connectionTolerance) || startPointEndPointPair.EndPoint.IsConnected(startPointEndPointPair2.EndPoint, connectionTolerance))
            {
                IDrawObject drawObject3 = drawObject2;
                if (bool_0 ? ManualLeadStrategyHelper.ExtendObjects(idrawObject_0, drawObject3) : ManualLeadStrategyHelper.ExtendObjects(drawObject3, idrawObject_0))
                {
                    list_0.Remove(drawObject);
                }
            }
        }

        private static void smethod_25(List<CloseShapeTool> list_0, List<IDrawObject> list_1)
        {
            double connectionTolerance = CommonConstants.ConnectionTolerance;
            IDrawObject idrawObject_ = list_1.First();
            IDrawObject idrawObject_2 = list_1.Last();
            StartPointEndPointPair startPointEndPointPair = ShapeHelper.GetStartPointEndPointPair(idrawObject_);
            StartPointEndPointPair startPointEndPointPair2 = ShapeHelper.GetStartPointEndPointPair(idrawObject_2);
            IDrawObject drawObject = null;
            IDrawObject drawObject2 = null;
            for (int i = 0; i < list_0.Count; i++)
            {
                CloseShapeTool closeShapeTool = list_0[i];
                List<IDrawObject> drawingObjects = closeShapeTool.CloseShapeParam.DrawingObjects;
                IDrawObject drawObject3 = drawingObjects.First();
                IDrawObject drawObject4 = drawingObjects.Last();
                StartPointEndPointPair startPointEndPointPair3 = ShapeHelper.GetStartPointEndPointPair(drawObject3);
                StartPointEndPointPair startPointEndPointPair4 = ShapeHelper.GetStartPointEndPointPair(drawObject4);
                if (startPointEndPointPair.StartPoint.IsConnected(startPointEndPointPair3.EndPoint, connectionTolerance))
                {
                    drawObject = drawObject3;
                }
                else if (startPointEndPointPair.StartPoint.IsConnected(startPointEndPointPair4.EndPoint, connectionTolerance))
                {
                    drawObject = drawObject4;
                }
                else if (startPointEndPointPair2.EndPoint.IsConnected(startPointEndPointPair3.StartPoint, connectionTolerance))
                {
                    drawObject2 = drawObject4;
                }
                else if (startPointEndPointPair2.EndPoint.IsConnected(startPointEndPointPair4.StartPoint, connectionTolerance))
                {
                    drawObject2 = drawObject4;
                }
                if (drawObject != null && drawObject2 != null)
                {
                    break;
                }
            }
            if (drawObject != null && drawObject2 != null)
            {
                ManualLeadStrategyHelper.ExtendObjects(drawObject2, drawObject);
            }
        }

        private static bool smethod_26(List<IDrawObject> list_0, List<List<IDrawObject>> list_1)
        {
            if (list_0.Count != 0 && !list_0.Any((IDrawObject drawObject2) => !drawObject2.ShapeParam.IsGeneratedObject()))
            {
                double connectionTolerance = CommonConstants.ConnectionTolerance;
                IDrawObject idrawObject_ = list_0.First();
                StartPointEndPointPair startPointEndPointPair = ShapeHelper.GetStartPointEndPointPair(idrawObject_);
                IDrawObject idrawObject_2 = list_0.Last();
                StartPointEndPointPair startPointEndPointPair2 = ShapeHelper.GetStartPointEndPointPair(idrawObject_2);
                bool flag = list_0.Count > 1;
                List<IDrawObject> list = new();
                IDrawObject idrawObject_3 = null;
                IDrawObject idrawObject_4 = null;
                foreach (List<IDrawObject> item in list_1)
                {
                    IDrawObject drawObject = item[0];
                    StartPointEndPointPair startPointEndPointPair3 = ShapeHelper.GetStartPointEndPointPair(drawObject);
                    if (startPointEndPointPair.IsConnectedAtAnyEnd(startPointEndPointPair3, connectionTolerance))
                    {
                        list.Add(drawObject);
                        if (list.Count == 1)
                        {
                            idrawObject_3 = drawObject;
                        }
                        else
                        {
                            idrawObject_4 = drawObject;
                        }
                    }
                    else if (flag && startPointEndPointPair2.IsConnectedAtAnyEnd(startPointEndPointPair3, connectionTolerance))
                    {
                        list.Add(drawObject);
                        if (list.Count == 1)
                        {
                            idrawObject_3 = drawObject;
                        }
                        else
                        {
                            idrawObject_4 = drawObject;
                        }
                        flag = false;
                    }
                    else
                    {
                        if (item.Count <= 1)
                        {
                            continue;
                        }
                        drawObject = item.Last();
                        StartPointEndPointPair startPointEndPointPair4 = ShapeHelper.GetStartPointEndPointPair(drawObject);
                        if (startPointEndPointPair.IsConnectedAtAnyEnd(startPointEndPointPair4, connectionTolerance))
                        {
                            list.Add(drawObject);
                            if (list.Count == 1)
                            {
                                idrawObject_3 = drawObject;
                            }
                            else
                            {
                                idrawObject_4 = drawObject;
                            }
                        }
                        else if (flag && startPointEndPointPair2.IsConnectedAtAnyEnd(startPointEndPointPair4, connectionTolerance))
                        {
                            list.Add(drawObject);
                            if (list.Count == 1)
                            {
                                idrawObject_3 = drawObject;
                            }
                            else
                            {
                                idrawObject_4 = drawObject;
                            }
                            flag = false;
                        }
                    }
                }
                if (list.Count != 2)
                {
                    return false;
                }
                return !smethod_27(idrawObject_4, idrawObject_3).IsNullOrEmpty();
            }
            return false;
        }

        private static UnitPoint smethod_27(IDrawObject idrawObject_0, IDrawObject idrawObject_1)
        {
            if (idrawObject_0 != null && idrawObject_1 != null)
            {
                UnitPoint result = UnitPoint.Empty;
                if (idrawObject_0.ObjectType == CommonEnums.eShape.Line && idrawObject_1.ObjectType == CommonEnums.eShape.Line)
                {
                    LineTool lineTool_ = idrawObject_0 as LineTool;
                    LineTool lineTool_2 = idrawObject_1 as LineTool;
                    UnitPoint unitPoint = LineHelper.FindApparentIntersectPoint(lineTool_2, lineTool_, bool_0: true, bool_1: true);
                    if (unitPoint == UnitPoint.Empty)
                    {
                        return result;
                    }
                    result = unitPoint;
                }
                else if (idrawObject_0.ObjectType == CommonEnums.eShape.Line && idrawObject_1.ObjectType == CommonEnums.eShape.Curve)
                {
                    LineTool lineTool_3 = idrawObject_0 as LineTool;
                    CurveTool curveTool_ = idrawObject_1 as CurveTool;
                    UnitPoint unitPoint_ = UnitPoint.Empty;
                    UnitPoint unitPoint_2 = UnitPoint.Empty;
                    if (IntersectionHelper.CurveLineIntersection(curveTool_, lineTool_3, ref unitPoint_, ref unitPoint_2, bool_0: false) == 0)
                    {
                        return result;
                    }
                    result = unitPoint_;
                }
                else if (idrawObject_0.ObjectType == CommonEnums.eShape.Curve && idrawObject_1.ObjectType == CommonEnums.eShape.Line)
                {
                    CurveTool curveTool_2 = idrawObject_0 as CurveTool;
                    LineTool lineTool_4 = idrawObject_1 as LineTool;
                    UnitPoint unitPoint_3 = UnitPoint.Empty;
                    UnitPoint unitPoint_4 = UnitPoint.Empty;
                    if (IntersectionHelper.CurveLineIntersection(curveTool_2, lineTool_4, ref unitPoint_3, ref unitPoint_4, bool_0: true) == 0)
                    {
                        return result;
                    }
                    result = unitPoint_3;
                }
                else if (idrawObject_0.ObjectType == CommonEnums.eShape.Curve && idrawObject_1.ObjectType == CommonEnums.eShape.Curve)
                {
                    CurveTool curveTool = idrawObject_0 as CurveTool;
                    CurveTool curveTool2 = idrawObject_1 as CurveTool;
                    UnitPoint unitPoint_5 = UnitPoint.Empty;
                    UnitPoint unitPoint_6 = UnitPoint.Empty;
                    if (IntersectionHelper.CurveCurveIntersectionByConsideringCircles(curveTool2, curveTool, ref unitPoint_5, ref unitPoint_6) == 0 || unitPoint_5 == UnitPoint.Empty)
                    {
                        return result;
                    }
                    UnitPoint unitPoint2 = unitPoint_5;
                    if (ShapeHelper.IsObjectsConnected(curveTool2, curveTool))
                    {
                        double double_ = 0.01;
                        UnitPoint connectionPoint = ShapeHelper.GetConnectionPoint(curveTool2, curveTool, CommonConstants.CamCorrectCountourTolerance);
                        if (connectionPoint != UnitPoint.Empty)
                        {
                            if (unitPoint_5.EqualsInPrecision(connectionPoint, double_) && !unitPoint_6.EqualsInPrecision(connectionPoint, double_))
                            {
                                unitPoint2 = unitPoint_6;
                            }
                            else if (unitPoint_6.EqualsInPrecision(connectionPoint, double_) && !unitPoint_6.EqualsInPrecision(connectionPoint, double_))
                            {
                                unitPoint2 = unitPoint_5;
                            }
                        }
                        else
                        {
                            unitPoint2 = IntersectionHelper.smethod_4(curveTool2, curveTool, unitPoint_5, unitPoint_6);
                        }
                    }
                    else
                    {
                        unitPoint2 = IntersectionHelper.smethod_4(curveTool2, curveTool, unitPoint_5, unitPoint_6);
                    }
                    if (unitPoint2 == UnitPoint.Empty)
                    {
                        return result;
                    }
                    result = unitPoint2;
                }
                return result;
            }
            return UnitPoint.Empty;
        }

        private List<CloseShapeTool> method_20(BevelCuttingType bevelCuttingType_0, CloseShapeTool closeShapeTool_0)
        {
            if (closeShapeTool_0 == null)
            {
                return null;
            }
            bool flag = LastCutEdgeHelper.IsLastCutApplied(closeShapeTool_0);
            List<IDrawObject> list = new();
            list = (!flag) ? closeShapeTool_0.CloseShapeParam.DrawingObjects.ToList() : LastCutEdgeHelper.ArrangeShapesAsPerLastCut(closeShapeTool_0.CloseShapeParam.DrawingObjects, bool_0: false);
            if (list != null && list.Count != 0)
            {
                if (flag)
                {
                    if (LoopHelper.HasLoops(closeShapeTool_0))
                    {
                        CloseShapeTool closeShapeTool = ShapeHelper.CloneCloseShapeWithSameId(closeShapeTool_0);
                        closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
                        closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(list);
                        IDrawObject idrawObject_ = list.Last();
                        List<List<IDrawObject>> loops = LoopHelper.GetLoops(closeShapeTool);
                        if (loops != null)
                        {
                            foreach (List<IDrawObject> item in loops)
                            {
                                IDrawObject idrawObject_2 = item.First();
                                IDrawObject idrawObject_3 = item.Last();
                                bool flag2;
                                if (!(flag2 = ShapeHelper.IsObjectsConnected(idrawObject_, idrawObject_2)))
                                {
                                    flag2 = ShapeHelper.IsObjectsConnected(idrawObject_, idrawObject_3);
                                }
                                if (flag2)
                                {
                                    bool flag3;
                                    if (!(flag3 = LoopHelper.DeleteLoopsManually(bevelCuttingType_0, closeShapeTool, item)))
                                    {
                                        return null;
                                    }
                                    if (flag3 && BevelShapeHelper.HasBevelParameters(closeShapeTool))
                                    {
                                        GeneratedCurveAddRemoveHelper.RemoveReplaceGeneratedCurves(closeShapeTool);
                                    }
                                }
                            }
                            list = closeShapeTool.CloseShapeParam.DrawingObjects;
                        }
                    }
                    CloseShapeTool closeShapeTool2 = CloseShapeTool.CreateCloseShapeFromShapes(list.Take(list.Count - 1).ToList());
                    List<IDrawObject> list2 = new();
                    list2.Add(list.Last());
                    CloseShapeTool closeShapeTool3 = CloseShapeTool.CreateCloseShapeFromShapes(list2);
                    if (closeShapeTool2 == null && closeShapeTool3 == null)
                    {
                        return null;
                    }
                    List<CloseShapeTool> list3 = new();
                    if (closeShapeTool2 != null)
                    {
                        list3 = BevelShapeHelper.smethod_14(closeShapeTool2.CloseShapeParam.DrawingObjects);
                        if (list3 == null)
                        {
                            return null;
                        }
                    }
                    List<CloseShapeTool> list4 = new();
                    list4.AddRange(list3);
                    list4.Add(closeShapeTool3);
                    list4.ForEach((CloseShapeTool closeShapeTool5) =>
                    {
                        closeShapeTool5.IsOuterShape = closeShapeTool_0.IsOuterShape;
                    });
                    return list4;
                }
                CloseShapeTool closeShapeTool4 = CloseShapeTool.CreateCloseShapeFromShapes(list.ToList());
                if (closeShapeTool4 == null)
                {
                    return null;
                }
                List<CloseShapeTool> list5 = BevelShapeHelper.smethod_14(closeShapeTool4.CloseShapeParam.DrawingObjects);
                if (list5 == null)
                {
                    return null;
                }
                List<CloseShapeTool> list6 = new();
                list6.AddRange(list5);
                list6.ForEach((CloseShapeTool closeShapeTool5) =>
                {
                    closeShapeTool5.IsOuterShape = closeShapeTool_0.IsOuterShape;
                    closeShapeTool5.OperationMode = new OperationInfo(closeShapeTool_0.OperationMode.Mode);
                });
                return list6;
            }
            return null;
        }

        private List<CloseShapeTool> method_21(BevelCuttingType bevelCuttingType_0, CloseShapeTool closeShapeTool_0)
        {
            if (closeShapeTool_0 == null)
            {
                return null;
            }
            bool flag = LoopHelper.HasLoops(closeShapeTool_0);
            List<IDrawObject> multipleLastCutEdgeClickOrder = LastCutEdgeHelper.GetMultipleLastCutEdgeClickOrder(bevelCuttingType_0, mMultipleLastCutEdgeClickOrder);
            List<IDrawObject> list_ = closeShapeTool_0.CloseShapeParam.DrawingObjects.ToList();
            if (flag)
            {
                List<IDrawObject> list = method_22(bevelCuttingType_0, closeShapeTool_0);
                if (list != null)
                {
                    list_ = list;
                }
            }
            List<List<List<IDrawObject>>> list2 = LastCutEdgeHelper.ArrangeShapesAsPerMultipleLastCut(list_, multipleLastCutEdgeClickOrder);
            if (list2 != null && list2.Count != 0)
            {
                List<List<IDrawObject>> list3 = list2[0];
                List<List<IDrawObject>> list4 = list2[1];
                List<CloseShapeTool> list5 = new();
                List<CloseShapeTool> list6 = new();
                List<CloseShapeTool> list7 = new();
                List<CloseShapeTool> list8 = new();
                int num = 0;
                while (true)
                {
                    if (num < list3.Count)
                    {
                        CloseShapeTool closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(list3[num].ToList());
                        if (closeShapeTool == null)
                        {
                            break;
                        }
                        closeShapeTool.IsOuterShape = closeShapeTool_0.IsOuterShape;
                        closeShapeTool.OperationMode = new OperationInfo(closeShapeTool_0.OperationMode.Mode);
                        if (smethod_26(list3[num], list4))
                        {
                            list8.Add(closeShapeTool);
                        }
                        else
                        {
                            list5.Add(closeShapeTool);
                            list6.Add(closeShapeTool);
                        }
                        num++;
                        continue;
                    }
                    int num2 = 0;
                    while (true)
                    {
                        if (num2 < list4.Count)
                        {
                            CloseShapeTool closeShapeTool2 = CloseShapeTool.CreateCloseShapeFromShapes(list4[num2].ToList());
                            if (closeShapeTool2 == null)
                            {
                                break;
                            }
                            closeShapeTool2.IsOuterShape = closeShapeTool_0.IsOuterShape;
                            closeShapeTool2.OperationMode = new OperationInfo(closeShapeTool_0.OperationMode.Mode);
                            list5.Add(closeShapeTool2);
                            list7.Add(closeShapeTool2);
                            num2++;
                            continue;
                        }
                        for (int i = 0; i < list6.Count; i++)
                        {
                            CloseShapeTool closeShapeTool3 = list6[i];
                            List<IDrawObject> drawingObjects = closeShapeTool3.CloseShapeParam.DrawingObjects;
                            foreach (CloseShapeTool item in list7)
                            {
                                List<IDrawObject> drawingObjects2 = item.CloseShapeParam.DrawingObjects;
                                IDrawObject idrawObject_ = drawingObjects2.First();
                                smethod_24(idrawObject_, drawingObjects, bool_0: false);
                                smethod_24(idrawObject_, drawingObjects, bool_0: true);
                                if (drawingObjects2.Count > 1)
                                {
                                    idrawObject_ = drawingObjects2.Last();
                                    smethod_24(idrawObject_, drawingObjects, bool_0: false);
                                    smethod_24(idrawObject_, drawingObjects, bool_0: true);
                                }
                            }
                        }
                        for (int j = 0; j < list8.Count; j++)
                        {
                            CloseShapeTool closeShapeTool4 = list8[j];
                            List<IDrawObject> drawingObjects3 = closeShapeTool4.CloseShapeParam.DrawingObjects;
                            smethod_25(list7, drawingObjects3);
                        }
                        return list5;
                    }
                    return null;
                }
                return null;
            }
            return null;
        }

        private List<IDrawObject> method_22(BevelCuttingType bevelCuttingType_0, CloseShapeTool closeShapeTool_0)
        {
            CloseShapeTool closeShapeTool = ShapeHelper.CloneCloseShapeWithSameId(closeShapeTool_0, bool_0: true);
            if (closeShapeTool == null)
            {
                return null;
            }
            List<IDrawObject> list = closeShapeTool.CloseShapeParam.DrawingObjects.Where((IDrawObject drawObject) => drawObject.ShapeParam.IsLastCut).ToList();
            if (list != null && list.Count != 0)
            {
                List<List<IDrawObject>> loops = LoopHelper.GetLoops(closeShapeTool);
                if (loops != null && loops.Count != 0)
                {
                    foreach (List<IDrawObject> item in loops)
                    {
                        IDrawObject idrawObject_ = item.First();
                        IDrawObject idrawObject_2 = item.Last();
                        foreach (IDrawObject item2 in list)
                        {
                            bool flag;
                            if (!(flag = ShapeHelper.IsObjectsConnected(item2, idrawObject_)))
                            {
                                flag = ShapeHelper.IsObjectsConnected(item2, idrawObject_2);
                            }
                            if (!flag)
                            {
                                continue;
                            }
                            if (!LoopHelper.DeleteLoopsManually(bevelCuttingType_0, closeShapeTool, item))
                            {
                                return null;
                            }
                            if (BevelShapeHelper.HasBevelParameters(closeShapeTool))
                            {
                                GeneratedCurveAddRemoveHelper.RemoveReplaceGeneratedCurves(closeShapeTool);
                            }
                            break;
                        }
                    }
                    return closeShapeTool.CloseShapeParam.DrawingObjects;
                }
                return null;
            }
            return null;
        }

        private List<CloseShapeTool> method_23(List<IDrawObject> list_0, BevelCuttingType bevelCuttingType_0, bool bool_0, CommonEnums.eRotationDirection eRotationDirection_0)
        {
            bool bool_1 = false;
            List<IDrawObject> list_1 = CAxisHelper.CalculateCAxis(list_0.CloneWithSameId(), bevelCuttingType_0, !bool_0, eRotationDirection_0, ref bool_1);
            if (bool_1)
            {
                CAxisHelper.SetCAxisStatus(bool_2: false);
                CAxisHelper.SetInvalidCAxisWarningMessageStatus();
                CAxisHelper.SetInvalidShape(CamShape);
                return null;
            }
            List<CloseShapeTool> list = method_24(list_1);
            list?.ForEach((CloseShapeTool closeShapeTool_0) =>
            {
                closeShapeTool_0.IsOuterShape = !bool_0;
            });
            return list;
        }

        private List<CloseShapeTool> method_24(List<IDrawObject> list_0)
        {
            if (list_0 != null && list_0.Count != 0)
            {
                if (list_0.Count == 1)
                {
                    CloseShapeTool item = CloseShapeTool.CreateCloseShapeFromShapes(list_0.ToList());
                    List<CloseShapeTool> list = new();
                    list.Add(item);
                    return list;
                }
                List<CloseShapeTool> list2 = new();
                List<List<IDrawObject>> list3 = new();
                List<IDrawObject> list4 = new();
                foreach (IDrawObject item4 in list_0)
                {
                    if (item4.OperationMode.Mode != CommonEnums.eOperationMode.OpenShape)
                    {
                        list4.Add(item4);
                    }
                    else if (list4.Count > 0)
                    {
                        list3.Add(list4.ToList());
                        list4.Clear();
                    }
                }
                if (list4.Count > 0)
                {
                    list3.Add(list4.ToList());
                    list4.Clear();
                }
                IDrawObject drawObject = list_0.FirstOrDefault((IDrawObject drawObject2) => drawObject2.OperationMode.Mode == CommonEnums.eOperationMode.OpenShape);
                IDrawObject idrawObject_0 = ShapeHelper.smethod_64(drawObject, list_0);
                if (idrawObject_0 != null)
                {
                    int num = list3.IndexOf(list3.FirstOrDefault((List<IDrawObject> source) => source.Any((IDrawObject drawObject2) => drawObject2.Id == idrawObject_0.Id || drawObject2.FamilyId == idrawObject_0.FamilyId)));
                    if (num != -1)
                    {
                        drawObject.ShapeParam.IsLastCut = true;
                        num++;
                        if (num >= list3.Count)
                        {
                            list3.Add(new List<IDrawObject> { drawObject });
                        }
                        else
                        {
                            list3.Insert(num, new List<IDrawObject> { drawObject });
                        }
                    }
                }
                List<IDrawObject> item2 = list3.First();
                list3.Remove(item2);
                list3.Add(item2);
                {
                    foreach (List<IDrawObject> item5 in list3)
                    {
                        CloseShapeTool item3 = CloseShapeTool.CreateCloseShapeFromShapes(item5.ToList());
                        list2.Add(item3);
                    }
                    return list2;
                }
            }
            return new List<CloseShapeTool>();
        }

        private List<CloseShapeTool> method_26(List<CloseShapeTool> list_0)
        {
            if (list_0 != null && list_0.Count != 0)
            {
                for (int i = 0; i < list_0.Count; i++)
                {
                    CloseShapeTool closeShapeTool = list_0[i];
                    if (closeShapeTool.OperationMode.Mode == CommonEnums.eOperationMode.MicroJoint || !MicroJointHelper.HasMicroJoint(closeShapeTool))
                    {
                        continue;
                    }
                    List<IDrawObject> list_1 = closeShapeTool.CloseShapeParam.DrawingObjects.Where((IDrawObject idrawObject_0) => idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.MicroJoint).ToList();
                    List<CloseShapeTool> list = MicroJointHelper.smethod_12(closeShapeTool);
                    if (list != null && list.Count != 0)
                    {
                        bool bool_ = false;
                        bool bool_2 = true;
                        bool flag = true;
                        for (int num = 0; num < 2; num++)
                        {
                            if (num > 0)
                            {
                                bool_ = true;
                                bool_2 = false;
                            }
                            for (int num2 = 0; num2 < 2; num2++)
                            {
                                if (num2 > 0)
                                {
                                    flag = false;
                                }
                                for (int num3 = 0; num3 < list.Count; num3++)
                                {
                                    CloseShapeTool closeShapeTool2 = list[num3];
                                    if (closeShapeTool2.OperationMode.Mode == CommonEnums.eOperationMode.MicroJoint)
                                    {
                                        continue;
                                    }
                                    IDrawObject drawObject = null;
                                    drawObject = (!flag) ? closeShapeTool2.CloseShapeParam.DrawingObjects.FirstOrDefault() : closeShapeTool2.CloseShapeParam.DrawingObjects.LastOrDefault();
                                    if (drawObject == null)
                                    {
                                        continue;
                                    }
                                    List<IDrawObject> list2 = ShapeHelper.smethod_53(drawObject, bool_, bool_2, list_1, CommonConstants.MeetTolerance);
                                    if (list2 != null && list2.Count != 0)
                                    {
                                        CloseShapeTool closeShapeTool3 = CloseShapeTool.CreateCloseShapeFromShapes(list2);
                                        closeShapeTool3.IsOuterShape = closeShapeTool.IsOuterShape;
                                        closeShapeTool3.OperationMode.Mode = CommonEnums.eOperationMode.MicroJoint;
                                        int num4 = num3 + 1;
                                        if (num4 >= list.Count)
                                        {
                                            list.Add(closeShapeTool3);
                                        }
                                        else
                                        {
                                            list.Insert(num4, closeShapeTool3);
                                        }
                                        list2.ForEach((IDrawObject idrawObject_0) =>
                                        {
                                            list_1.Remove(idrawObject_0);
                                        });
                                        if (list_1 == null || list_1.Count == 0)
                                        {
                                            break;
                                        }
                                    }
                                }
                                if (list_1 == null || list_1.Count == 0)
                                {
                                    break;
                                }
                            }
                            if (list_1 == null || list_1.Count == 0)
                            {
                                break;
                            }
                        }
                        list_0.Remove(closeShapeTool);
                        list_0.InsertRange(i, list);
                    }
                    else if (list_1.Count == closeShapeTool.CloseShapeParam.DrawingObjects.Count)
                    {
                        closeShapeTool.OperationMode.Mode = CommonEnums.eOperationMode.MicroJoint;
                    }
                }
                return list_0;
            }
            return list_0;
        }

        private bool method_27(LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint_0, NewLeadPointInput newLeadPointInput_0, bool bool_0)
        {
            if (lastCutCloseShapeLeadPoint_0 == null)
            {
                return false;
            }
            if (lastCutCloseShapeLeadPoint_0.LastCutEdgeLeadPoints != null && lastCutCloseShapeLeadPoint_0.LastCutEdgeLeadPoints.Count != 0)
            {
                foreach (LastCutEdgeLeadPoint lastCutEdgeLeadPoint in lastCutCloseShapeLeadPoint_0.LastCutEdgeLeadPoints)
                {
                    bool flag = !lastCutCloseShapeLeadPoint_0.OriginalSideCloseShape.IsOuterShape;
                    if (lastCutEdgeLeadPoint.Type == BevelCuttingType.Side || !bool_0)
                    {
                        CloseShapeTool closeShapeTool = LastCutEdgeHelper.smethod_0(lastCutCloseShapeLeadPoint_0, lastCutEdgeLeadPoint.Type);
                        closeShapeTool.IsOuterShape = !flag;
                        LeadPoint leadPoint_ = lastCutEdgeLeadPoint;
                        if (!method_28(closeShapeTool, ref leadPoint_, flag))
                        {
                            return false;
                        }
                        if (LeadValidationHelper.CheckLeadPointCamShapeIntersection(lastCutEdgeLeadPoint, newLeadPointInput_0.NestedShapes))
                        {
                            return false;
                        }
                        return true;
                    }
                }
                return true;
            }
            return false;
        }

        private bool method_28(CloseShapeTool closeShapeTool_0, ref LeadPoint leadPoint_0, bool bool_0)
        {
            _ = Configuration.GetConfiguration().DefaultLeadSettings;
            bool flag = leadPoint_0.LeadOutLength > 0.0;
            bool flag2 = leadPoint_0.LeadInLength > 0.0;
            bool flag3 = leadPoint_0.LeadOutLength > 0.0;
            bool flag4 = leadPoint_0.LeadInLength > 0.0;
            bool flag5;
            if (bool_0)
            {
                if (flag2)
                {
                    if (!(flag5 = closeShapeTool_0.IsLeadPointValid(leadPoint_0.LeadInPoint, leadPoint_0.IsOuterLead, bool_1: true)))
                    {
                        return false;
                    }
                }
                else
                {
                    flag5 = true;
                }
                if (flag5 && flag && !(flag5 = closeShapeTool_0.IsLeadPointValid(leadPoint_0.LeadOutPoint, leadPoint_0.IsOuterLead, bool_1: true)))
                {
                    return false;
                }
            }
            else
            {
                if (flag4)
                {
                    if (!(flag5 = closeShapeTool_0.IsLeadPointValid(leadPoint_0.LeadInPoint, leadPoint_0.IsOuterLead, bool_1: true)))
                    {
                        return false;
                    }
                }
                else
                {
                    flag5 = true;
                }
                if (flag5 && flag3 && !(flag5 = closeShapeTool_0.IsLeadPointValid(leadPoint_0.LeadOutPoint, leadPoint_0.IsOuterLead, bool_1: true)))
                {
                    return false;
                }
            }
            if (!flag5)
            {
                return false;
            }
            return !LeadValidationHelper.CheckLeadPointCloseShapeIntersection(leadPoint_0, (CloseShapeTool)closeShapeTool_0.Clone());
        }

        public static void SetCloseShapeEligibility(bool bool_0, bool bool_1, bool bool_2)
        {
            mIsSideCloseShapeEligible = bool_0;
            mIsTopCloseShapeEligible = bool_1;
            mIsBottomCloseShapeEligible = bool_2;
        }

        public static void SetMultipleLastCutEdgeClickOrder(MultipleLastCutEdgeClickOrder multipleLastCutEdgeClickOrder_0)
        {
            mMultipleLastCutEdgeClickOrder = multipleLastCutEdgeClickOrder_0;
        }

        private void method_29(BevelCuttingType bevelCuttingType_0, CloseShapeTool closeShapeTool_0, CommonEnums.eArc3PDirection eArc3PDirection_0, bool bool_0 = false)
        {
            if (closeShapeTool_0 != null)
            {
                if (bool_0 && bevelCuttingType_0 != BevelCuttingType.Side)
                {
                    bool_0 = !BevelShapeHelper.CanBevelEdgesMakeCloseShapeBasedOnObjectsConnection(OriginalSideCloseShape, bevelCuttingType_0);
                }
                List<IDrawObject> list = bool_0 ? ShapeHelper.ArrangeShapesInOrderAsPerReference(OriginalSideCloseShape, closeShapeTool_0.CloseShapeParam.DrawingObjects) : ShapeHelper.ArrangeShapesInContinuousOrder(closeShapeTool_0.CloseShapeParam.DrawingObjects, eArc3PDirection_0, bool_0: true);
                closeShapeTool_0.CloseShapeParam.DrawingObjects.Clear();
                closeShapeTool_0.CloseShapeParam.DrawingObjects.AddRange(list);
            }
        }

        private void method_30()
        {
            TopLeadPointsObjectsCollection = LeadHelper.smethod_107(TopLeadPointsObjectsCollection);
            SideLeadPointsObjectsCollection = LeadHelper.smethod_107(SideLeadPointsObjectsCollection);
            BottomLeadPointsObjectsCollection = LeadHelper.smethod_107(BottomLeadPointsObjectsCollection);
        }

        private void method_31(BevelCuttingType bevelCuttingType_0, CloseShapeTool closeShapeTool_0)
        {
            List<IDrawObject> list_ = closeShapeTool_0.CloseShapeParam.DrawingObjects.ToList();
            switch (bevelCuttingType_0)
            {
                case BevelCuttingType.Side:
                    method_33(SideLeadPointsObjectsCollection, list_);
                    break;
                case BevelCuttingType.Top:
                    method_33(TopLeadPointsObjectsCollection, list_);
                    break;
                case BevelCuttingType.Bottom:
                    method_33(BottomLeadPointsObjectsCollection, list_);
                    break;
            }
        }

        private void method_33(List<List<IDrawObject>> list_0, List<IDrawObject> list_1)
        {
            list_0.Add(list_1);
        }

        protected override LeadPoint CloneMember()
        {
            LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint_0 = new(this);
            lastCutCloseShapeLeadPoint_0.OriginalSideCloseShape = OriginalSideCloseShape;
            if (OriginalTopCloseShape != null)
            {
                lastCutCloseShapeLeadPoint_0.OriginalTopCloseShape = lastCutCloseShapeLeadPoint_0.OriginalSideCloseShape.TopBevelCloseShape;
            }
            if (OriginalBottomCloseShape != null)
            {
                lastCutCloseShapeLeadPoint_0.OriginalBottomCloseShape = lastCutCloseShapeLeadPoint_0.OriginalSideCloseShape.BottomBevelCloseShape;
            }
            LastCutEdgeLeadPoints.ForEach((LastCutEdgeLeadPoint lastCutEdgeLeadPoint_0) =>
            {
                if (lastCutEdgeLeadPoint_0 != null)
                {
                    lastCutCloseShapeLeadPoint_0.LastCutEdgeLeadPoints.Add(lastCutEdgeLeadPoint_0.Clone() as LastCutEdgeLeadPoint);
                }
            });
            if (lastCutCloseShapeLeadPoint_0.TopLeadPointsObjectsCollection != null)
            {
                TopLeadPointsObjectsCollection.ForEach((List<IDrawObject> list_0) =>
                {
                    lastCutCloseShapeLeadPoint_0.TopLeadPointsObjectsCollection.Add(list_0.CloneWithSameId());
                });
            }
            if (lastCutCloseShapeLeadPoint_0.SideLeadPointsObjectsCollection != null)
            {
                SideLeadPointsObjectsCollection.ForEach((List<IDrawObject> list_0) =>
                {
                    lastCutCloseShapeLeadPoint_0.SideLeadPointsObjectsCollection.Add(list_0.CloneWithSameId());
                });
            }
            if (lastCutCloseShapeLeadPoint_0.BottomLeadPointsObjectsCollection != null)
            {
                BottomLeadPointsObjectsCollection.ForEach((List<IDrawObject> list_0) =>
                {
                    lastCutCloseShapeLeadPoint_0.BottomLeadPointsObjectsCollection.Add(list_0.CloneWithSameId());
                });
            }
            return lastCutCloseShapeLeadPoint_0;
        }

        public override IEnumerable<Tuple<IDrawObject, CommonEnums.eDrawingColorType>> GetLeadPointIDrawObjs()
        {
            LeadPoint leadPoint = null;
            foreach (LastCutEdgeLeadPoint lastCutEdgeLeadPoint in LastCutEdgeLeadPoints)
            {
                if (leadPoint != null)
                {
                    LineTool line = LineTool.GetLine(new LineParameter(leadPoint.LeadOutPoint, lastCutEdgeLeadPoint.LeadInPoint));
                    yield return new Tuple<IDrawObject, CommonEnums.eDrawingColorType>(line, CommonEnums.eDrawingColorType.ToolPathColor);
                }
                foreach (Tuple<IDrawObject, CommonEnums.eDrawingColorType> leadPointIDrawObj in lastCutEdgeLeadPoint.GetLeadPointIDrawObjs())
                {
                    yield return leadPointIDrawObj;
                }
                leadPoint = lastCutEdgeLeadPoint;
            }
        }

        public override void SetLeadObject()
        {
            base.SetLeadObject();
            foreach (LastCutEdgeLeadPoint lastCutEdgeLeadPoint in LastCutEdgeLeadPoints)
            {
                lastCutEdgeLeadPoint.SetLeadObject();
            }
        }

        public override bool Move(UnitPoint offset)
        {
            LiPointOnShape += offset;
            LoPointOnShape += offset;
            foreach (LastCutEdgeLeadPoint lastCutEdgeLeadPoint in LastCutEdgeLeadPoints)
            {
                if (!lastCutEdgeLeadPoint.Move(offset))
                {
                    return false;
                }
            }
            MoveLeadPointsObjectsCollection(TopLeadPointsObjectsCollection, offset);
            MoveLeadPointsObjectsCollection(SideLeadPointsObjectsCollection, offset);
            MoveLeadPointsObjectsCollection(BottomLeadPointsObjectsCollection, offset);
            return base.Move(offset);
        }

        public override bool Rotate(double degree, UnitPoint refPoint)
        {
            LiPointOnShape = PointHelper.GetRotatedPoint(LiPointOnShape, refPoint, degree);
            LoPointOnShape = PointHelper.GetRotatedPoint(LoPointOnShape, refPoint, degree);
            foreach (LastCutEdgeLeadPoint lastCutEdgeLeadPoint in LastCutEdgeLeadPoints)
            {
                if (!lastCutEdgeLeadPoint.Rotate(degree, refPoint))
                {
                    return false;
                }
            }
            return base.Rotate(degree, refPoint);
        }

        public override bool Mirror(double axisForFlip, CommonEnums.eFlipType flipType)
        {
            LiPointOnShape = GetMirroredPoint(LiPointOnShape, axisForFlip, flipType);
            LoPointOnShape = GetMirroredPoint(LoPointOnShape, axisForFlip, flipType);
            UnitPoint liPointOnShape = LiPointOnShape;
            LiPointOnShape = LoPointOnShape;
            LoPointOnShape = liPointOnShape;
            foreach (LastCutEdgeLeadPoint lastCutEdgeLeadPoint in LastCutEdgeLeadPoints)
            {
                if (!lastCutEdgeLeadPoint.Mirror(axisForFlip, flipType))
                {
                    return false;
                }
            }
            return base.Mirror(axisForFlip, flipType);
        }

        public static LeadPoint MirrorLastCutCloseShapeLeadPoints(CAMShapeTool camshapeTool_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, Configuration configuration_0, bool bool_0, List<CAMShapeTool> list_0, LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint_0 = null)
        {
            LeadPointValidityInput leadPointValidityInput_ = LeadPointValidityInput.EnableValidationConditions();
            NewLeadPointInput newLeadPointInput = new(null, camshapeTool_0, null, leadPointValidityInput_, null, configuration_0);
            newLeadPointInput.BevelType = BevelCuttingType.Side;
            newLeadPointInput.OriginalSideCloseShape = closeShapeTool_0;
            newLeadPointInput.IsAllowedToValidate = true;
            newLeadPointInput.TargetCamShape = camshapeTool_0;
            newLeadPointInput.TargetShape = closeShapeTool_1;
            newLeadPointInput.Validity.IsCheckIntersectionWithOtherShapes = !bool_0;
            newLeadPointInput.NestedShapes = list_0;
            try
            {
                mOldLeadPoint = lastCutCloseShapeLeadPoint_0;
                LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint = new(newLeadPointInput, bool_0);
                mOldLeadPoint = null;
                if (lastCutCloseShapeLeadPoint != null)
                {
                    lastCutCloseShapeLeadPoint.OriginalDrawObject = closeShapeTool_0;
                }
                return lastCutCloseShapeLeadPoint;
            }
            catch (LeadPointFailedException)
            {
                if (!CAxisHelper.GetCAxisStatus())
                {
                    CAxisHelper.SetInvalidCAxisWarningMessageStatus();
                    CAxisHelper.SetInvalidShape(camshapeTool_0);
                }
                mOldLeadPoint = null;
                return null;
            }
        }

        public static LeadPoint RotateLastCutCloseShapeLeadPoints(CAMShapeTool camshapeTool_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, Configuration configuration_0, bool bool_0, List<CAMShapeTool> list_0, LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint_0 = null)
        {
            LeadPointValidityInput leadPointValidityInput_ = LeadPointValidityInput.EnableValidationConditions();
            NewLeadPointInput newLeadPointInput = new(null, camshapeTool_0, null, leadPointValidityInput_, null, configuration_0);
            newLeadPointInput.BevelType = BevelCuttingType.Side;
            newLeadPointInput.OriginalSideCloseShape = closeShapeTool_0;
            newLeadPointInput.IsAllowedToValidate = true;
            newLeadPointInput.TargetCamShape = camshapeTool_0;
            newLeadPointInput.TargetShape = closeShapeTool_1;
            newLeadPointInput.Validity.IsCheckIntersectionWithOtherShapes = !bool_0;
            newLeadPointInput.NestedShapes = list_0;
            try
            {
                mOldLeadPoint = lastCutCloseShapeLeadPoint_0;
                LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint = new(newLeadPointInput, bool_0);
                mOldLeadPoint = null;
                if (lastCutCloseShapeLeadPoint != null)
                {
                    lastCutCloseShapeLeadPoint.OriginalDrawObject = closeShapeTool_0;
                }
                return lastCutCloseShapeLeadPoint;
            }
            catch (LeadPointFailedException)
            {
                if (!CAxisHelper.GetCAxisStatus())
                {
                    CAxisHelper.SetInvalidCAxisWarningMessageStatus();
                    CAxisHelper.SetInvalidShape(camshapeTool_0);
                }
                mOldLeadPoint = null;
                return null;
            }
        }

        public override void DeleteLead(CamCanvas camCanvas, bool deleteLeadIn, int childLeadPointIndex)
        {
            if (childLeadPointIndex < 0)
            {
                return;
            }
            ToolPath toolPath = camCanvas.ToolPath;
            int int_ = toolPath.IndexOf(this);
            LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint = Clone() as LeadPoint as LastCutCloseShapeLeadPoint;
            LastCutEdgeLeadPoint leadPoint_ = lastCutCloseShapeLeadPoint.LastCutEdgeLeadPoints[childLeadPointIndex];
            if (deleteLeadIn)
            {
                if (LastCutEdgeLeadPoints.Count > 1)
                {
                    List<LeadPoint> list = lastCutCloseShapeLeadPoint.LastCutEdgeLeadPoints.Cast<LeadPoint>().ToList();
                    if (DeleteLeadInLeadOutHelper.DeleteLeadIn(list, leadPoint_))
                    {
                        lastCutCloseShapeLeadPoint.LastCutEdgeLeadPoints = list.Cast<LastCutEdgeLeadPoint>().ToList();
                        LeadHelper.smethod_91(camCanvas, toolPath, this, lastCutCloseShapeLeadPoint, int_);
                    }
                }
                else
                {
                    DeleteLeadInLeadOutHelper.DeleteLeadIn(toolPath, this);
                }
            }
            else if (DeleteLeadInLeadOutHelper.DeleteLeadOut(leadPoint_))
            {
                LeadHelper.smethod_91(camCanvas, toolPath, this, lastCutCloseShapeLeadPoint, int_);
            }
        }

        public override List<LeadPoint> Export()
        {
            return LastCutEdgeLeadPoints.Cast<LeadPoint>().ToList();
        }

        public override List<IDrawObject> GetLeadPointDrawingObjectsToDraw(BevelCuttingType bevelType)
        {
            List<List<IDrawObject>> list_ = SideLeadPointsObjectsCollection.ToList();
            if (bevelType == BevelCuttingType.Top)
            {
                list_ = TopLeadPointsObjectsCollection.ToList();
            }
            else if (bevelType == BevelCuttingType.Bottom)
            {
                list_ = BottomLeadPointsObjectsCollection.ToList();
            }
            List<LeadPoint> list_2 = LastCutEdgeLeadPoints.Where((LastCutEdgeLeadPoint lastCutEdgeLeadPoint_0) => lastCutEdgeLeadPoint_0.Type == bevelType).OfType<LeadPoint>().ToList();
            return method_34(list_, list_2);
        }

        private List<IDrawObject> method_34(List<List<IDrawObject>> list_0, List<LeadPoint> list_1)
        {
            List<IDrawObject> list_2 = new();
            if (list_0 != null && list_0.Count != 0)
            {
                if (list_0.Count == list_1.Count)
                {
                    int num = list_1.Sum((LeadPoint leadPoint_0) => leadPoint_0.DrawObjects.Count);
                    int num2 = list_0.Sum((List<IDrawObject> list3) => list3.Count);
                    if (num != num2)
                    {
                        List<List<IDrawObject>> list_3 = new();
                        list_1.ForEach((LeadPoint leadPoint_0) =>
                        {
                            list_3.Add(leadPoint_0.DrawObjects.ToList());
                        });
                        list_0 = LeadHelper.smethod_103(list_3, list_0);
                        if (list_0 == null || list_0.Count == 0)
                        {
                            return list_2;
                        }
                    }
                    list_0.ForEach((List<IDrawObject> source) =>
                    {
                        list_2.AddRange(source.ToList());
                    });
                    return list_2;
                }
                List<List<IDrawObject>> list = list_0.ToList();
                for (int num3 = 0; num3 < list.Count; num3++)
                {
                    List<IDrawObject> list2 = list[num3];
                    if (list2 != null && list2.Count != 0)
                    {
                        IDrawObject drawObject = list2.FirstOrDefault((IDrawObject idrawObject_0) => idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.Cutting);
                        if (drawObject == null)
                        {
                            drawObject = list2.FirstOrDefault();
                        }
                        LeadPoint leadPoint = LeadHelper.smethod_102(drawObject, list_1);
                        if (leadPoint != null)
                        {
                            list_2.AddRange(leadPoint.DrawObjects.ToList());
                            list_1.Remove(leadPoint);
                        }
                        else
                        {
                            list_2.AddRange(list2);
                        }
                        list.RemoveAt(num3);
                        num3--;
                    }
                }
                return list_2;
            }
            list_1.ForEach((LeadPoint leadPoint_0) =>
            {
                list_2.AddRange(leadPoint_0.DrawObjects.ToList());
            });
            return list_2;
        }

        protected override CloseShapeTool GetSideCloseShape()
        {
            return OriginalSideCloseShape;
        }

    }
}
