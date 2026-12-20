using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.Canvases;
using ProtoBuf;

namespace SteelsCAM.CadCam.CAM.Lead
{
    [Serializable]
    [ProtoContract]
    public class CutEdgeNotCutEdgeCloseShapeLeadPoint : LeadPoint
    {
        [CompilerGenerated]
        private sealed class Class232
        {
            private sealed class Class233
            {
                public Class232 class232_0;

                public IDrawObject idrawObject_0;

                public bool method_0(IDrawObject idrawObject_1)
                {
                    return idrawObject_1.Id == idrawObject_0.Id;
                }
            }

            public List<IDrawObject> list_0;

            public bool method_0(IDrawObject idrawObject_0)
            {
                return list_0.Any((IDrawObject drawObject) => drawObject.Id == idrawObject_0.Id);
            }
        }

        [ProtoMember(1, AsReference = true)]
        public CloseShapeTool OriginalSideCloseShape { get; set; }

        [ProtoMember(2, AsReference = true)]
        public List<CutEdgeNotCutEdgeLeadPoint> CutEdgeNotCutEdgeLeadPoints { get; private set; }

        [ProtoMember(3)]
        public bool UpdateLeadPointDrawingObjectsCollection { get; set; }

        public CutEdgeNotCutEdgeCloseShapeLeadPoint()
        {
            CutEdgeNotCutEdgeLeadPoints = new List<CutEdgeNotCutEdgeLeadPoint>();
        }

        public CutEdgeNotCutEdgeCloseShapeLeadPoint(LeadPoint leadPoint_0)
            : base(leadPoint_0)
        {
            CutEdgeNotCutEdgeLeadPoints = new List<CutEdgeNotCutEdgeLeadPoint>();
        }

        public CutEdgeNotCutEdgeCloseShapeLeadPoint(LeadSettings leadSettings_0, bool bool_0)
            : base(leadSettings_0, bool_0)
        {
            CutEdgeNotCutEdgeLeadPoints = new List<CutEdgeNotCutEdgeLeadPoint>();
            IsOuterLead = !bool_0;
            IsLiloPointOnShapeDifferent = false;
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

        public CutEdgeNotCutEdgeCloseShapeLeadPoint(NewLeadPointInput newLeadPointInput_0, bool bool_0)
            : this(newLeadPointInput_0.GetLeadSettings(), bool_0)
        {
            OriginalSideCloseShape = newLeadPointInput_0.OriginalSideCloseShape;
            CAMShapeTool targetCamShape = newLeadPointInput_0.TargetCamShape;
            CloseShapeTool closeShapeTool = newLeadPointInput_0.TargetShape as CloseShapeTool;
            bool isAllowedToValidate = newLeadPointInput_0.IsAllowedToValidate;
            Type = newLeadPointInput_0.BevelType;
            CamShape = targetCamShape;
            DrawObjects = closeShapeTool.CloseShapeParam.DrawingObjects.CloneWithSameId();
            OriginalDrawObject = closeShapeTool;
            IsOuterLead = !bool_0;
            newLeadPointInput_0.IsValid = method_5(this, newLeadPointInput_0, bool_0);
            newLeadPointInput_0.IsAllowedToValidate = isAllowedToValidate;
            if (!newLeadPointInput_0.IsValid.Value)
            {
                throw new LeadPointFailedException();
            }
        }

        private bool method_5(CutEdgeNotCutEdgeCloseShapeLeadPoint cutEdgeNotCutEdgeCloseShapeLeadPoint_0, NewLeadPointInput newLeadPointInput_0, bool bool_0)
        {
            new List<CutEdgeNotCutEdgeLeadPoint>();
            CloseShapeTool closeShapeTool = ShapeHelper.CloneCloseShapeWithSameId(newLeadPointInput_0.TargetShape as CloseShapeTool, bool_0: true);
            bool bool_1 = MicroJointHelper.HasMicroJoint(closeShapeTool);
            bool flag = CommonCutHelper.HasCommonCut(closeShapeTool);
            CommonEnums.eArc3PDirection eArc3PDirection_ = bool_0 ? CommonEnums.eArc3PDirection.kCCW : CommonEnums.eArc3PDirection.kCW;
            method_9(closeShapeTool, eArc3PDirection_);
            DrawObjects = ShapeHelper.ArrangeShapesInContinuousOrder(DrawObjects, bool_0 ? CommonEnums.eArc3PDirection.kCCW : CommonEnums.eArc3PDirection.kCW, bool_0: true);
            CloseShapeTool closeShapeTool2 = newLeadPointInput_0.TargetShape as CloseShapeTool;
            if (closeShapeTool2.IsOuterShape)
            {
                CloseShapeTool closeShapeTool3 = method_11(DrawObjects, closeShapeTool2.CloseShapeCuttingSequence, bool_0: true);
                closeShapeTool3.IsOuterShape = closeShapeTool2.IsOuterShape;
                BevelShapeHelper.smethod_8(closeShapeTool3, closeShapeTool2);
                DrawObjects = MergeBevelToSideWhileSideIsZero(closeShapeTool3);
            }
            if (smethod_3(closeShapeTool2))
            {
                List<IDrawObject> list = CAxisHelper.CalculateCAxisForTranistLeadPointObjects(DrawObjects, CuttingDirection, closeShapeTool2.IsOuterShape, bool_3: true);
                if (list == null)
                {
                    throw new LeadPointFailedException();
                }
                DrawObjects = list;
            }
            closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
            closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(DrawObjects);
            List<CloseShapeTool> list2 = method_8(closeShapeTool, bool_1);
            if (list2 != null && list2.Count != 0)
            {
                int num = 0;
                while (true)
                {
                    if (num < list2.Count)
                    {
                        CloseShapeTool closeShapeTool4 = list2[num];
                        if (closeShapeTool4 != null && method_6(closeShapeTool4, newLeadPointInput_0))
                        {
                            List<CutEdgeNotCutEdgeLeadPoint> list3;
                            if (ApplicationInfo.ApplicationMode != CommonEnums.eApplicationMode.PipeCam)
                            {
                                list3 = method_7(BevelCuttingType.Side, closeShapeTool4, newLeadPointInput_0, bool_1, flag);
                            }
                            else
                            {
                                list3 = (!BevelShapeHelper.HasBevelParameters(closeShapeTool4)) ? method_7(BevelCuttingType.Side, closeShapeTool4, newLeadPointInput_0, bool_1, flag) : method_7(BevelCuttingType.Top, closeShapeTool4, newLeadPointInput_0, bool_1, flag);
                            }
                            if (list3 == null)
                            {
                                break;
                            }
                            cutEdgeNotCutEdgeCloseShapeLeadPoint_0.CutEdgeNotCutEdgeLeadPoints.AddRange(list3);
                        }
                        num++;
                        continue;
                    }
                    if (!flag && !IsValidLeadPoint(cutEdgeNotCutEdgeCloseShapeLeadPoint_0, newLeadPointInput_0))
                    {
                        LeadHelper.smethod_4(bool_2: true);
                    }
                    cutEdgeNotCutEdgeCloseShapeLeadPoint_0.LeadInPoint = cutEdgeNotCutEdgeCloseShapeLeadPoint_0.CutEdgeNotCutEdgeLeadPoints.First().LeadInPoint;
                    cutEdgeNotCutEdgeCloseShapeLeadPoint_0.LiPointOnShape = cutEdgeNotCutEdgeCloseShapeLeadPoint_0.CutEdgeNotCutEdgeLeadPoints.First().LiPointOnShape;
                    cutEdgeNotCutEdgeCloseShapeLeadPoint_0.LeadOutPoint = cutEdgeNotCutEdgeCloseShapeLeadPoint_0.CutEdgeNotCutEdgeLeadPoints.Last().LeadOutPoint;
                    cutEdgeNotCutEdgeCloseShapeLeadPoint_0.LoPointOnShape = cutEdgeNotCutEdgeCloseShapeLeadPoint_0.CutEdgeNotCutEdgeLeadPoints.Last().LoPointOnShape;
                    cutEdgeNotCutEdgeCloseShapeLeadPoint_0.LiloPointOnShape = cutEdgeNotCutEdgeCloseShapeLeadPoint_0.CutEdgeNotCutEdgeLeadPoints.Last().LiloPointOnShape;
                    return true;
                }
                return false;
            }
            return false;
        }

        private bool method_6(CloseShapeTool closeShapeTool_0, LeadPointInput leadPointInput_0)
        {
            if (leadPointInput_0 is NewLeadPointManuallyInput)
            {
                return closeShapeTool_0.IsPointOn((leadPointInput_0 as NewLeadPointManuallyInput).MousePoint, bool_0: false);
            }
            return true;
        }

        private List<CutEdgeNotCutEdgeLeadPoint> method_7(BevelCuttingType bevelCuttingType_0, CloseShapeTool closeShapeTool_1, NewLeadPointInput newLeadPointInput_0, bool bool_0, bool bool_1)
        {
            bool isOuterShape = closeShapeTool_1.IsOuterShape;
            List<CloseShapeTool> list;
            if (bevelCuttingType_0 != BevelCuttingType.Side && ApplicationInfo.ApplicationMode == CommonEnums.eApplicationMode.CAM)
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
            List<CutEdgeNotCutEdgeLeadPoint> list3 = new();
            foreach (CloseShapeTool item2 in list)
            {
                NewLeadPointInput newLeadPointInput = new(item2, newLeadPointInput_0.TargetCamShape, newLeadPointInput_0.NestedShapes, newLeadPointInput_0.Validity, newLeadPointInput_0.WarnIntersectionAction, newLeadPointInput_0.Configuration);
                newLeadPointInput.OriginalSideCloseShape = newLeadPointInput_0.OriginalSideCloseShape;
                newLeadPointInput.BevelType = bevelCuttingType_0;
                NewLeadPointInput newLeadPointInput_1 = newLeadPointInput;
                if (LeadPointFactory.smethod_38(newLeadPointInput_1, bool_0, bool_1) is CutEdgeNotCutEdgeLeadPoint item)
                {
                    list3.Add(item);
                    continue;
                }
                return null;
            }
            return list3;
        }

        private List<CloseShapeTool> method_8(CloseShapeTool closeShapeTool_0, bool bool_0)
        {
            if (closeShapeTool_0 != null && closeShapeTool_0.CloseShapeParam.DrawingObjects != null)
            {
                List<IDrawObject> list_ = CutEdgeNotCutEdgeHelper.smethod_18(closeShapeTool_0.CloseShapeParam.DrawingObjects.ToList());
                Tuple<List<List<IDrawObject>>, List<List<IDrawObject>>> tuple = CutEdgeNotCutEdgeHelper.smethod_19(list_, bool_0);
                if (tuple == null)
                {
                    return null;
                }
                List<List<IDrawObject>> item = tuple.Item1;
                if (item != null && item.Count != 0)
                {
                    List<CloseShapeTool> list = new();
                    int num = 0;
                    while (true)
                    {
                        if (num < item.Count)
                        {
                            List<IDrawObject> list2 = item[num];
                            if (list2 != null && list2.Count != 0)
                            {
                                CloseShapeTool closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(list2.ToList());
                                if (closeShapeTool == null)
                                {
                                    break;
                                }
                                closeShapeTool.IsOuterShape = closeShapeTool_0.IsOuterShape;
                                closeShapeTool.OperationMode = new OperationInfo(closeShapeTool_0.OperationMode.Mode);
                                list.Add(closeShapeTool);
                            }
                            num++;
                            continue;
                        }
                        return list;
                    }
                    return null;
                }
                return null;
            }
            return null;
        }

        public bool IsValidLeadPoint(CutEdgeNotCutEdgeCloseShapeLeadPoint cutEdgeNotCutEdgeCloseShapeLeadPoint_0, NewLeadPointInput newLeadPointInput_0)
        {
            if (cutEdgeNotCutEdgeCloseShapeLeadPoint_0 == null)
            {
                return false;
            }
            if (cutEdgeNotCutEdgeCloseShapeLeadPoint_0.CutEdgeNotCutEdgeLeadPoints != null && cutEdgeNotCutEdgeCloseShapeLeadPoint_0.CutEdgeNotCutEdgeLeadPoints.Count != 0)
            {
                using (List<CutEdgeNotCutEdgeLeadPoint>.Enumerator enumerator = cutEdgeNotCutEdgeCloseShapeLeadPoint_0.CutEdgeNotCutEdgeLeadPoints.GetEnumerator())
                {
                    if (enumerator.MoveNext())
                    {
                        CutEdgeNotCutEdgeLeadPoint current = enumerator.Current;
                        bool flag = !cutEdgeNotCutEdgeCloseShapeLeadPoint_0.OriginalSideCloseShape.IsOuterShape;
                        CloseShapeTool closeShapeTool = CutEdgeNotCutEdgeHelper.smethod_20(cutEdgeNotCutEdgeCloseShapeLeadPoint_0);
                        closeShapeTool.IsOuterShape = !flag;
                        LeadPoint leadPoint_ = current;
                        if (!IsValidLeadPoints(closeShapeTool, ref leadPoint_, flag))
                        {
                            return false;
                        }
                        if (LeadValidationHelper.CheckLeadPointCamShapeIntersectionV2(current, newLeadPointInput_0.NestedShapes))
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

        public bool IsValidLeadPoints(CloseShapeTool closeShapeTool_0, ref LeadPoint leadPoint_0, bool bool_0)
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

        private void method_9(CloseShapeTool closeShapeTool_0, CommonEnums.eArc3PDirection eArc3PDirection_0)
        {
            if (closeShapeTool_0 != null)
            {
                List<IDrawObject> list = ShapeHelper.ArrangeShapesInContinuousOrder(closeShapeTool_0.CloseShapeParam.DrawingObjects, eArc3PDirection_0, bool_0: true);
                if (list != null && list.Count != 0)
                {
                    closeShapeTool_0.CloseShapeParam.DrawingObjects.Clear();
                    closeShapeTool_0.CloseShapeParam.DrawingObjects.AddRange(list);
                }
            }
        }

        protected override LeadPoint CloneMember()
        {
            CutEdgeNotCutEdgeCloseShapeLeadPoint cutEdgeNotCutEdgeCloseShapeLeadPoint_0 = new(this);
            cutEdgeNotCutEdgeCloseShapeLeadPoint_0.OriginalSideCloseShape = OriginalSideCloseShape;
            CutEdgeNotCutEdgeLeadPoints.ForEach((CutEdgeNotCutEdgeLeadPoint cutEdgeNotCutEdgeLeadPoint_0) =>
            {
                if (cutEdgeNotCutEdgeLeadPoint_0 != null)
                {
                    cutEdgeNotCutEdgeCloseShapeLeadPoint_0.CutEdgeNotCutEdgeLeadPoints.Add(cutEdgeNotCutEdgeLeadPoint_0.Clone() as CutEdgeNotCutEdgeLeadPoint);
                }
            });
            return cutEdgeNotCutEdgeCloseShapeLeadPoint_0;
        }

        public override IEnumerable<Tuple<IDrawObject, CommonEnums.eDrawingColorType>> GetLeadPointIDrawObjs()
        {
            LeadPoint leadPoint = null;
            foreach (CutEdgeNotCutEdgeLeadPoint cutEdgeNotCutEdgeLeadPoint in CutEdgeNotCutEdgeLeadPoints)
            {
                if (leadPoint != null)
                {
                    LineTool line = LineTool.GetLine(new LineParameter(leadPoint.LeadOutPoint, cutEdgeNotCutEdgeLeadPoint.LeadInPoint));
                    yield return new Tuple<IDrawObject, CommonEnums.eDrawingColorType>(line, CommonEnums.eDrawingColorType.ToolPathColor);
                }
                foreach (Tuple<IDrawObject, CommonEnums.eDrawingColorType> leadPointIDrawObj in cutEdgeNotCutEdgeLeadPoint.GetLeadPointIDrawObjs())
                {
                    yield return leadPointIDrawObj;
                }
                leadPoint = cutEdgeNotCutEdgeLeadPoint;
            }
        }

        public override void SetLeadObject()
        {
            base.SetLeadObject();
            foreach (CutEdgeNotCutEdgeLeadPoint cutEdgeNotCutEdgeLeadPoint in CutEdgeNotCutEdgeLeadPoints)
            {
                cutEdgeNotCutEdgeLeadPoint.SetLeadObject();
            }
        }

        public override bool Move(UnitPoint offset)
        {
            LiPointOnShape += offset;
            LoPointOnShape += offset;
            foreach (CutEdgeNotCutEdgeLeadPoint cutEdgeNotCutEdgeLeadPoint in CutEdgeNotCutEdgeLeadPoints)
            {
                if (!cutEdgeNotCutEdgeLeadPoint.Move(offset))
                {
                    return false;
                }
            }
            return base.Move(offset);
        }

        public override bool Rotate(double degree, UnitPoint refPoint)
        {
            foreach (CutEdgeNotCutEdgeLeadPoint cutEdgeNotCutEdgeLeadPoint in CutEdgeNotCutEdgeLeadPoints)
            {
                if (!cutEdgeNotCutEdgeLeadPoint.Rotate(degree, refPoint))
                {
                    return false;
                }
            }
            return base.Rotate(degree, refPoint);
        }

        public static LeadPoint MirrorCutEdgeNotCutEdgeCloseShapeLeadPoints(CAMShapeTool camshapeTool_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, Configuration configuration_0, bool bool_0, List<CAMShapeTool> list_0, CutEdgeNotCutEdgeCloseShapeLeadPoint cutEdgeNotCutEdgeCloseShapeLeadPoint_0 = null)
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
                CutEdgeNotCutEdgeCloseShapeLeadPoint cutEdgeNotCutEdgeCloseShapeLeadPoint = new(newLeadPointInput, bool_0);
                if (cutEdgeNotCutEdgeCloseShapeLeadPoint != null)
                {
                    cutEdgeNotCutEdgeCloseShapeLeadPoint.OriginalDrawObject = closeShapeTool_0;
                }
                if (cutEdgeNotCutEdgeCloseShapeLeadPoint_0 != null)
                {
                    for (int i = 0; i < cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints.Count; i++)
                    {
                        CutEdgeNotCutEdgeLeadPoint cutEdgeNotCutEdgeLeadPoint_ = cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints[i];
                        bool flag = false;
                        foreach (CutEdgeNotCutEdgeLeadPoint cutEdgeNotCutEdgeLeadPoint in cutEdgeNotCutEdgeCloseShapeLeadPoint_0.CutEdgeNotCutEdgeLeadPoints)
                        {
                            if (flag = cutEdgeNotCutEdgeLeadPoint.IsLeadOnSameObject(cutEdgeNotCutEdgeLeadPoint_))
                            {
                                break;
                            }
                        }
                        if (!flag)
                        {
                            cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints.RemoveAt(i);
                            i--;
                        }
                    }
                }
                return cutEdgeNotCutEdgeCloseShapeLeadPoint;
            }
            catch (LeadPointFailedException)
            {
                if (!CAxisHelper.GetCAxisStatus())
                {
                    CAxisHelper.SetInvalidCAxisWarningMessageStatus();
                    CAxisHelper.SetInvalidShape(camshapeTool_0);
                }
                return null;
            }
        }

        public override bool IsPointOnLeadPointDrawingObjects(UnitPoint point, double halfLineWidth = 0.1)
        {
            return CutEdgeNotCutEdgeLeadPoints.Any((CutEdgeNotCutEdgeLeadPoint cutEdgeNotCutEdgeLeadPoint_0) => cutEdgeNotCutEdgeLeadPoint_0.IsPointOnLeadPointDrawingObjects(point, halfLineWidth));
        }

        public override void DeleteLead(CamCanvas camCanvas, bool deleteLeadIn, int childLeadPointIndex)
        {
            if (childLeadPointIndex < 0)
            {
                return;
            }
            ToolPath toolPath = camCanvas.ToolPath;
            int int_ = toolPath.IndexOf(this);
            CutEdgeNotCutEdgeCloseShapeLeadPoint cutEdgeNotCutEdgeCloseShapeLeadPoint = Clone() as LeadPoint as CutEdgeNotCutEdgeCloseShapeLeadPoint;
            CutEdgeNotCutEdgeLeadPoint leadPoint_ = cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints[childLeadPointIndex];
            if (deleteLeadIn)
            {
                if (CutEdgeNotCutEdgeLeadPoints.Count > 1)
                {
                    List<LeadPoint> list = cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints.Cast<LeadPoint>().ToList();
                    if (DeleteLeadInLeadOutHelper.DeleteLeadIn(list, leadPoint_))
                    {
                        cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints = list.Cast<CutEdgeNotCutEdgeLeadPoint>().ToList();
                        LeadHelper.smethod_91(camCanvas, toolPath, this, cutEdgeNotCutEdgeCloseShapeLeadPoint, int_);
                    }
                }
                else
                {
                    DeleteLeadInLeadOutHelper.DeleteLeadIn(toolPath, this);
                }
            }
            else if (DeleteLeadInLeadOutHelper.DeleteLeadOut(leadPoint_))
            {
                LeadHelper.smethod_91(camCanvas, toolPath, this, cutEdgeNotCutEdgeCloseShapeLeadPoint, int_);
            }
        }

        public override List<LeadPoint> Export()
        {
            return CutEdgeNotCutEdgeLeadPoints.Cast<LeadPoint>().ToList();
        }

        public override List<IDrawObject> GetLeadPointDrawingObjectsToDraw(BevelCuttingType bevelType)
        {
            return method_10();
        }

        private List<IDrawObject> method_10()
        {
            if (OriginalSideCloseShape == null)
            {
                return null;
            }
            List<IDrawObject> list = OriginalSideCloseShape.CloseShapeParam.DrawingObjects.CloneWithSameId();
            if (list != null && list.Count != 0)
            {
                CommonEnums.eArc3PDirection eArc3PDirection_ = (!OriginalSideCloseShape.IsOuterShape) ? CommonEnums.eArc3PDirection.kCCW : CommonEnums.eArc3PDirection.kCW;
                list = ShapeHelper.ArrangeShapesInContinuousOrder(list, eArc3PDirection_, bool_0: true);
                list = CutEdgeNotCutEdgeHelper.smethod_18(list.ToList());
                Tuple<List<List<IDrawObject>>, List<List<IDrawObject>>> tuple = CutEdgeNotCutEdgeHelper.smethod_19(list, MicroJointHelper.HasMicroJoint(list));
                if (tuple == null)
                {
                    return null;
                }
                List<List<IDrawObject>> item = tuple.Item1;
                List<List<IDrawObject>> item2 = tuple.Item2;
                List<CutEdgeNotCutEdgeLeadPoint> list_ = CutEdgeNotCutEdgeLeadPoints.ToList();
                List<LeadPoint> list2 = new();
                List<List<IDrawObject>> list3 = new();
                if (item != null && item.Count > 0)
                {
                    for (int i = 0; i < item.Count; i++)
                    {
                        List<IDrawObject> list4 = item[i];
                        if (list4 == null || list4.Count == 0)
                        {
                            continue;
                        }
                        List<LeadPoint> list5 = smethod_24(list4, list_, list2);
                        if (list5 != null && list5.Count != 0)
                        {
                            for (int j = 0; j < list5.Count; j++)
                            {
                                LeadPoint leadPoint = list5[j];
                                if (leadPoint != null)
                                {
                                    list3.Add(leadPoint.DrawObjects.ToList());
                                    list2.Add(leadPoint);
                                }
                            }
                        }
                        else
                        {
                            list3.Add(list4);
                        }
                        item.RemoveAt(i);
                        i--;
                    }
                }
                if (list3 != null && list3.Count > 0 && item2 != null && item2.Count > 0)
                {
                    list3.AddRange(item2);
                }
                list3 = ShapeHelper.MergeShapesAccordingToConnection(list3, bool_0: false, bool_1: true, CommonConstants.MeetTolerance);
                if (list3 != null && list3.Count != 0)
                {
                    List<IDrawObject> list_2 = new();
                    list3.ForEach((List<IDrawObject> collection) =>
                    {
                        list_2.AddRange(collection);
                    });
                    return list_2;
                }
                return null;
            }
            return null;
        }

        private static List<LeadPoint> smethod_24(List<IDrawObject> list_0, List<CutEdgeNotCutEdgeLeadPoint> list_1, List<LeadPoint> list_2)
        {
            List<LeadPoint> list = new();
            using List<CutEdgeNotCutEdgeLeadPoint>.Enumerator enumerator = list_1.GetEnumerator();
            while (enumerator.MoveNext())
            {
                Predicate<LeadPoint> predicate = null;
                CutEdgeNotCutEdgeLeadPoint cutEdgeNotCutEdgeLeadPoint_0 = enumerator.Current;
                predicate = (LeadPoint leadPoint_0) => leadPoint_0 == cutEdgeNotCutEdgeLeadPoint_0;
                if (!list_2.Exists(predicate) && cutEdgeNotCutEdgeLeadPoint_0.DrawObjects.Any((IDrawObject idrawObject_0) => list_0.Any((IDrawObject drawObject) => drawObject.Id == idrawObject_0.Id)))
                {
                    list.Add(cutEdgeNotCutEdgeLeadPoint_0);
                }
            }
            return list;
        }

        protected override CloseShapeTool GetSideCloseShape()
        {
            return OriginalSideCloseShape;
        }

        private CloseShapeTool method_11(List<IDrawObject> list_0, CloseShapeCuttingSequence closeShapeCuttingSequence_0, bool bool_0)
        {
            CloseShapeTool closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(list_0);
            if (bool_0 && closeShapeCuttingSequence_0 != null)
            {
                closeShapeTool.CloseShapeCuttingSequence = closeShapeCuttingSequence_0.Clone();
            }
            else
            {
                closeShapeTool.CloseShapeCuttingSequence = closeShapeCuttingSequence_0;
            }
            return closeShapeTool;
        }
    }
}
