using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.CommonCut;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.CAM.Toolpaths;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Diagnostics;
using System;
using System.Collections.Generic;
using System.Linq;
using ProtoBuf;
using SteelsFab.CadCam.CAM.Commands;

namespace SteelsFab.CadCam.CAM.Lead
{
    [ProtoContract]
    internal class CutEdgeNotCutEdgeCloseShapeLeadPoint : LeadPoint
    {

        [ProtoMember(1, AsReference = true)]
        public CloseShapeTool? OriginalSideCloseShape { get; set; }

        internal CloseShapeTool RequireOriginalSideCloseShape()
        {
            return OriginalSideCloseShape
                ?? throw new InvalidOperationException("The lead point has no original side shape.");
        }

        [ProtoMember(2, AsReference = true)]
        public List<CutEdgeNotCutEdgeLeadPoint> CutEdgeNotCutEdgeLeadPoints { get; private set; }

        [ProtoMember(3)]
        public bool UpdateLeadPointDrawingObjectsCollection { get; set; }

        public CutEdgeNotCutEdgeCloseShapeLeadPoint()
        {
            CutEdgeNotCutEdgeLeadPoints = [];
        }

        public CutEdgeNotCutEdgeCloseShapeLeadPoint(LeadPoint leadPoint0)
            : base(leadPoint0)
        {
            CutEdgeNotCutEdgeLeadPoints = [];
        }

        public CutEdgeNotCutEdgeCloseShapeLeadPoint(LeadSettings leadSettings0, bool bool0)
            : base(leadSettings0, bool0)
        {
            CutEdgeNotCutEdgeLeadPoints = [];
            IsOuterLead = !bool0;
            IsLiloPointOnShapeDifferent = false;
            OperationMode = CommonEnums.EOperationMode.Cutting;
            CuttingDirection = bool0 ? CommonEnums.ERotationDirection.CCW : CommonEnums.ERotationDirection.CW;
        }

        public CutEdgeNotCutEdgeCloseShapeLeadPoint(NewLeadPointInput newLeadPointInput0, bool bool0)
            : this((newLeadPointInput0 ?? throw new ArgumentNullException(nameof(newLeadPointInput0))).GetLeadSettings(), bool0)
        {
            OriginalSideCloseShape = newLeadPointInput0.OriginalSideCloseShape;
            CAMShapeTool targetCamShape = newLeadPointInput0.RequireTargetCamShape();
            CloseShapeTool closeShapeTool = newLeadPointInput0.RequireTargetCloseShape();
            bool isAllowedToValidate = newLeadPointInput0.IsAllowedToValidate;
            Type = newLeadPointInput0.BevelType;
            CamShape = targetCamShape;
            DrawObjects = closeShapeTool.CloseShapeParam.DrawingObjects.CloneWithSameId();
            OriginalDrawObject = closeShapeTool;
            IsOuterLead = !bool0;
            newLeadPointInput0.IsValid = TryBuildNew(this, newLeadPointInput0, bool0);
            newLeadPointInput0.IsAllowedToValidate = isAllowedToValidate;
            if (!newLeadPointInput0.IsValid.Value)
            {
                throw new LeadPointFailedException();
            }
        }

        private bool TryBuildNew(CutEdgeNotCutEdgeCloseShapeLeadPoint cutEdgeNotCutEdgeCloseShapeLeadPoint_0, NewLeadPointInput newLeadPointInput_0, bool bool_0)
        {
            _ = new List<CutEdgeNotCutEdgeLeadPoint>();
            CloseShapeTool? closeShapeTool = ShapeHelper.CloneCloseShapeWithSameId(newLeadPointInput_0.RequireTargetCloseShape(), bool0: true);
            bool bool_1 = MicroJointHelper.HasMicroJoint(closeShapeTool);
            bool flag = CommonCutHelper.HasCommonCut(closeShapeTool);
            CommonEnums.EArc3PDirection eArc3PDirection_ = bool_0 ? CommonEnums.EArc3PDirection.kCCW : CommonEnums.EArc3PDirection.kCW;
            ArrangeInDirection(closeShapeTool, eArc3PDirection_);
            DrawObjects = ShapeHelper.ArrangeShapesInContinuousOrder(DrawObjects, bool_0 ? CommonEnums.EArc3PDirection.kCCW : CommonEnums.EArc3PDirection.kCW, bool0: true);
            CloseShapeTool closeShapeTool2 = newLeadPointInput_0.RequireTargetCloseShape();
            if (closeShapeTool2.IsOuterShape)
            {
                CloseShapeTool closeShapeTool3 = CreateCuttingContour(DrawObjects, closeShapeTool2.CloseShapeCuttingSequence, bool_0: true);
                closeShapeTool3.IsOuterShape = closeShapeTool2.IsOuterShape;
                BevelShapeHelper.Smethod8(closeShapeTool3, closeShapeTool2);
                DrawObjects = MergeBevelToSideWhileSideIsZero(closeShapeTool3);
            }
            if (HasSideAndBevelTransition(closeShapeTool2))
            {
                List<IDrawObject> list = CAxisHelper.CalculateCAxisForTranistLeadPointObjects(DrawObjects, CuttingDirection, closeShapeTool2.IsOuterShape, bool3: true) ?? throw new LeadPointFailedException();
                DrawObjects = list;
            }
            closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
            closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(DrawObjects);
            List<CloseShapeTool>? list2 = SplitIntoEdgeContours(closeShapeTool, bool_1);
            if (list2 != null && list2.Count != 0)
            {
                int num = 0;
                while (true)
                {
                    if (num < list2.Count)
                    {
                        CloseShapeTool closeShapeTool4 = list2[num];
                        if (closeShapeTool4 != null && IsStartPointOnContour(closeShapeTool4, newLeadPointInput_0))
                        {
                            List<CutEdgeNotCutEdgeLeadPoint>? list3 = ApplicationInfo.ApplicationMode != CommonEnums.EApplicationMode.PipeCam
                                ? CreateEdgeLeadPoints(BevelCuttingType.Side, closeShapeTool4, newLeadPointInput_0, bool_1, flag)
                                : (!BevelShapeHelper.HasBevelParameters(closeShapeTool4)) ? CreateEdgeLeadPoints(BevelCuttingType.Side, closeShapeTool4, newLeadPointInput_0, bool_1, flag) : CreateEdgeLeadPoints(BevelCuttingType.Top, closeShapeTool4, newLeadPointInput_0, bool_1, flag);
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
                        LeadHelper.SetLeadDistortionWarning(bool_2: true);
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

        private static bool IsStartPointOnContour(CloseShapeTool closeShapeTool_0, LeadPointInput leadPointInput_0)
        {
            return leadPointInput_0 is not NewLeadPointManuallyInput || closeShapeTool_0.IsPointOn(((NewLeadPointManuallyInput)leadPointInput_0).MousePoint, bool0: false);
        }

        private List<CutEdgeNotCutEdgeLeadPoint>? CreateEdgeLeadPoints(BevelCuttingType bevelCuttingType_0, CloseShapeTool closeShapeTool_1, NewLeadPointInput newLeadPointInput_0, bool bool_0, bool bool_1)
        {
            bool isOuterShape = closeShapeTool_1.IsOuterShape;
            List<CloseShapeTool>? list;
            if (bevelCuttingType_0 != BevelCuttingType.Side && ApplicationInfo.ApplicationMode == CommonEnums.EApplicationMode.CAM)
            {
                list = CAxisHelper.GetSplittedCloseShapesAccordingToCAxis(closeShapeTool_1.CloseShapeParam.DrawingObjects.CloneWithSameId(), OriginalSideCloseShape, bevelCuttingType_0, !isOuterShape, CuttingDirection, bool3: true);
                if (list == null)
                {
                    return null;
                }
            }
            else
            {
                List<CloseShapeTool> list2 = [closeShapeTool_1];
                list = list2;
            }
            List<CutEdgeNotCutEdgeLeadPoint> list3 = [];
            foreach (CloseShapeTool item2 in list)
            {
                NewLeadPointInput newLeadPointInput = new(item2, newLeadPointInput_0.TargetCamShape, newLeadPointInput_0.NestedShapesOrEmpty, newLeadPointInput_0.Validity, newLeadPointInput_0.WarnIntersectionAction, newLeadPointInput_0.Configuration)
                {
                    OriginalSideCloseShape = newLeadPointInput_0.OriginalSideCloseShape,
                    BevelType = bevelCuttingType_0
                };
                NewLeadPointInput newLeadPointInput_1 = newLeadPointInput;
                if (LeadPointFactory.CreateCutEdgeNotCutEdgeLead(newLeadPointInput_1, bool_0, bool_1) is CutEdgeNotCutEdgeLeadPoint item)
                {
                    list3.Add(item);
                    continue;
                }
                return null;
            }
            return list3;
        }

        private static List<CloseShapeTool>? SplitIntoEdgeContours(CloseShapeTool closeShapeTool_0, bool bool_0)
        {
            if (closeShapeTool_0 != null && closeShapeTool_0.CloseShapeParam.DrawingObjects != null)
            {
                List<IDrawObject> list_ = CutEdgeNotCutEdgeHelper.Smethod18([.. closeShapeTool_0.CloseShapeParam.DrawingObjects]);
                Tuple<List<List<IDrawObject>>, List<List<IDrawObject>>>? tuple = CutEdgeNotCutEdgeHelper.Smethod19(list_, bool_0);
                if (tuple == null)
                {
                    return null;
                }
                List<List<IDrawObject>> item = tuple.Item1;
                if (item != null && item.Count != 0)
                {
                    List<CloseShapeTool> list = [];
                    int num = 0;
                    while (true)
                    {
                        if (num < item.Count)
                        {
                            List<IDrawObject> list2 = item[num];
                            if (list2 != null && list2.Count != 0)
                            {
                                CloseShapeTool? closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes([.. list2]);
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

        public static bool IsValidLeadPoint(CutEdgeNotCutEdgeCloseShapeLeadPoint? cutEdgeNotCutEdgeCloseShapeLeadPoint0, NewLeadPointInput newLeadPointInput0)
        {
            if (cutEdgeNotCutEdgeCloseShapeLeadPoint0 == null)
            {
                return false;
            }
            if (cutEdgeNotCutEdgeCloseShapeLeadPoint0.CutEdgeNotCutEdgeLeadPoints != null && cutEdgeNotCutEdgeCloseShapeLeadPoint0.CutEdgeNotCutEdgeLeadPoints.Count != 0)
            {
                using List<CutEdgeNotCutEdgeLeadPoint>.Enumerator enumerator = cutEdgeNotCutEdgeCloseShapeLeadPoint0.CutEdgeNotCutEdgeLeadPoints.GetEnumerator();
                if (enumerator.MoveNext())
                {
                    ArgumentNullException.ThrowIfNull(newLeadPointInput0);
                    CutEdgeNotCutEdgeLeadPoint current = enumerator.Current;
                    bool flag = !cutEdgeNotCutEdgeCloseShapeLeadPoint0.RequireOriginalSideCloseShape().IsOuterShape;
                    CloseShapeTool? closeShapeTool = CutEdgeNotCutEdgeHelper.Smethod20(cutEdgeNotCutEdgeCloseShapeLeadPoint0);
                    (closeShapeTool ?? throw new UnreachableException("closeShapeTool has no value.")).IsOuterShape = !flag;
                    LeadPoint leadPoint_ = current;
                    return IsValidLeadPoints(closeShapeTool, ref leadPoint_, flag) && !LeadValidationHelper.CheckLeadPointCamShapeIntersectionV2(current, newLeadPointInput0.NestedShapesOrEmpty);
                }
                return true;
            }
            return false;
        }

        public static bool IsValidLeadPoints(CloseShapeTool? closeShapeTool0, ref LeadPoint leadPoint0, bool bool0)
        {
            _ = Configuration.GetConfiguration().DefaultLeadSettings;
            ArgumentNullException.ThrowIfNull(closeShapeTool0);
            ArgumentNullException.ThrowIfNull(leadPoint0);
            bool flag = leadPoint0.LeadOutLength > 0.0;
            bool flag2 = leadPoint0.LeadInLength > 0.0;
            bool flag3 = leadPoint0.LeadOutLength > 0.0;
            bool flag4 = leadPoint0.LeadInLength > 0.0;
            bool flag5;
            if (bool0)
            {
                if (flag2)
                {
                    ArgumentNullException.ThrowIfNull(closeShapeTool0);
                    if (!(flag5 = closeShapeTool0.IsLeadPointValid(leadPoint0.LeadInPoint, leadPoint0.IsOuterLead)))
                    {
                        return false;
                    }
                }
                else
                {
                    flag5 = true;
                }
                if (flag5 && flag && !(flag5 = closeShapeTool0.IsLeadPointValid(leadPoint0.LeadOutPoint, leadPoint0.IsOuterLead)))
                {
                    return false;
                }
            }
            else
            {
                if (flag4)
                {
                    if (!(flag5 = closeShapeTool0.IsLeadPointValid(leadPoint0.LeadInPoint, leadPoint0.IsOuterLead)))
                    {
                        return false;
                    }
                }
                else
                {
                    flag5 = true;
                }
                if (flag5 && flag3 && !(flag5 = closeShapeTool0.IsLeadPointValid(leadPoint0.LeadOutPoint, leadPoint0.IsOuterLead)))
                {
                    return false;
                }
            }
            return flag5 && !LeadValidationHelper.CheckLeadPointCloseShapeIntersection(leadPoint0, (CloseShapeTool)closeShapeTool0.Clone());
        }

        private static void ArrangeInDirection(CloseShapeTool? closeShapeTool_0, CommonEnums.EArc3PDirection eArc3PDirection_0)
        {
            if (closeShapeTool_0 != null)
            {
                List<IDrawObject> list = ShapeHelper.ArrangeShapesInContinuousOrder(closeShapeTool_0.CloseShapeParam.DrawingObjects, eArc3PDirection_0, bool0: true);
                if (list != null && list.Count != 0)
                {
                    closeShapeTool_0.CloseShapeParam.DrawingObjects.Clear();
                    closeShapeTool_0.CloseShapeParam.DrawingObjects.AddRange(list);
                }
            }
        }

        protected override LeadPoint CloneMember()
        {
            CutEdgeNotCutEdgeCloseShapeLeadPoint cutEdgeNotCutEdgeCloseShapeLeadPoint_0 = new(this)
            {
                OriginalSideCloseShape = OriginalSideCloseShape
            };
            CutEdgeNotCutEdgeLeadPoints.ForEach(cutEdgeNotCutEdgeLeadPoint_0 =>
            {
                if (cutEdgeNotCutEdgeLeadPoint_0 != null)
                {
                    cutEdgeNotCutEdgeCloseShapeLeadPoint_0.CutEdgeNotCutEdgeLeadPoints.Add((CutEdgeNotCutEdgeLeadPoint)cutEdgeNotCutEdgeLeadPoint_0.Clone());
                }
            });
            return cutEdgeNotCutEdgeCloseShapeLeadPoint_0;
        }

        public override IEnumerable<Tuple<IDrawObject, CommonEnums.EDrawingColorType>> GetLeadPointIDrawObjs()
        {
            LeadPoint? leadPoint = null;
            foreach (CutEdgeNotCutEdgeLeadPoint cutEdgeNotCutEdgeLeadPoint in CutEdgeNotCutEdgeLeadPoints)
            {
                if (leadPoint != null)
                {
                    LineTool line = LineTool.GetLine(new LineParameter(leadPoint.LeadOutPoint, cutEdgeNotCutEdgeLeadPoint.LeadInPoint));
                    yield return new Tuple<IDrawObject, CommonEnums.EDrawingColorType>(line, CommonEnums.EDrawingColorType.ToolPathColor);
                }
                foreach (Tuple<IDrawObject, CommonEnums.EDrawingColorType> leadPointIDrawObj in cutEdgeNotCutEdgeLeadPoint.GetLeadPointIDrawObjs())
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

        public static LeadPoint? MirrorCutEdgeNotCutEdgeCloseShapeLeadPoints(CAMShapeTool camshapeTool0, CloseShapeTool closeShapeTool0, CloseShapeTool closeShapeTool1, Configuration configuration0, bool bool0, List<CAMShapeTool> list0, CutEdgeNotCutEdgeCloseShapeLeadPoint? cutEdgeNotCutEdgeCloseShapeLeadPoint0 = null)
        {
            LeadPointValidityInput leadPointValidityInput_ = LeadPointValidityInput.EnableValidationConditions();
            NewLeadPointInput newLeadPointInput = new(closeShapeTool1, camshapeTool0, list0, leadPointValidityInput_, null, configuration0)
            {
                BevelType = BevelCuttingType.Side,
                OriginalSideCloseShape = closeShapeTool0,
                IsAllowedToValidate = true
            };
            newLeadPointInput.Validity.IsCheckIntersectionWithOtherShapes = !bool0;
            try
            {
                CutEdgeNotCutEdgeCloseShapeLeadPoint cutEdgeNotCutEdgeCloseShapeLeadPoint = new(newLeadPointInput, bool0)
                {
                    OriginalDrawObject = closeShapeTool0
                };
                if (cutEdgeNotCutEdgeCloseShapeLeadPoint0 != null)
                {
                    for (int i = 0; i < cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints.Count; i++)
                    {
                        CutEdgeNotCutEdgeLeadPoint cutEdgeNotCutEdgeLeadPoint_ = cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints[i];
                        bool flag = false;
                        foreach (CutEdgeNotCutEdgeLeadPoint cutEdgeNotCutEdgeLeadPoint in cutEdgeNotCutEdgeCloseShapeLeadPoint0.CutEdgeNotCutEdgeLeadPoints)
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
                    CAxisHelper.SetInvalidShape(camshapeTool0);
                }
                return null;
            }
        }

        public override bool IsPointOnLeadPointDrawingObjects(UnitPoint point, double halfLineWidth = 0.1)
        {
            return CutEdgeNotCutEdgeLeadPoints.Any(cutEdgeNotCutEdgeLeadPoint_0 => cutEdgeNotCutEdgeLeadPoint_0.IsPointOnLeadPointDrawingObjects(point, halfLineWidth));
        }

        public override void DeleteLead(CamCanvas camCanvas, bool deleteLeadIn, int childLeadPointIndex)
        {
            if (childLeadPointIndex < 0)
            {
                return;
            }
            ArgumentNullException.ThrowIfNull(camCanvas);
            ToolPath toolPath = camCanvas.ToolPath;
            int int_ = toolPath.IndexOf(this);
            CutEdgeNotCutEdgeCloseShapeLeadPoint? cutEdgeNotCutEdgeCloseShapeLeadPoint = Clone() as LeadPoint as CutEdgeNotCutEdgeCloseShapeLeadPoint;
            CutEdgeNotCutEdgeLeadPoint leadPoint_ = (cutEdgeNotCutEdgeCloseShapeLeadPoint ?? throw new UnreachableException("cutEdgeNotCutEdgeCloseShapeLeadPoint has no value.")).CutEdgeNotCutEdgeLeadPoints[childLeadPointIndex];
            if (deleteLeadIn)
            {
                if (CutEdgeNotCutEdgeLeadPoints.Count > 1)
                {
                    List<LeadPoint> list = [.. cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints.Cast<LeadPoint>()];
                    if (DeleteLeadInLeadOutHelper.DeleteLeadIn(list, leadPoint_))
                    {
                        cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints = [.. list.Cast<CutEdgeNotCutEdgeLeadPoint>()];
                        LeadHelper.ReplaceLeadPointWithUndo(camCanvas, toolPath, this, cutEdgeNotCutEdgeCloseShapeLeadPoint, int_);
                    }
                }
                else
                {
                    _ = DeleteLeadInLeadOutHelper.DeleteLeadIn(toolPath, this);
                }
            }
            else if (DeleteLeadInLeadOutHelper.DeleteLeadOut(leadPoint_))
            {
                LeadHelper.ReplaceLeadPointWithUndo(camCanvas, toolPath, this, cutEdgeNotCutEdgeCloseShapeLeadPoint, int_);
            }
        }

        public override List<LeadPoint> Export()
        {
            return [.. CutEdgeNotCutEdgeLeadPoints.Cast<LeadPoint>()];
        }

        public override List<IDrawObject>? GetLeadPointDrawingObjectsToDraw(BevelCuttingType bevelType)
        {
            return GetDrawingObjectsWithoutCutEdges();
        }

        private List<IDrawObject>? GetDrawingObjectsWithoutCutEdges()
        {
            if (OriginalSideCloseShape == null)
            {
                return null;
            }
            List<IDrawObject> list = OriginalSideCloseShape.CloseShapeParam.DrawingObjects.CloneWithSameId();
            if (list != null && list.Count != 0)
            {
                CommonEnums.EArc3PDirection eArc3PDirection_ = (!OriginalSideCloseShape.IsOuterShape) ? CommonEnums.EArc3PDirection.kCCW : CommonEnums.EArc3PDirection.kCW;
                list = ShapeHelper.ArrangeShapesInContinuousOrder(list, eArc3PDirection_, bool0: true);
                list = CutEdgeNotCutEdgeHelper.Smethod18([.. list]);
                Tuple<List<List<IDrawObject>>, List<List<IDrawObject>>>? tuple = CutEdgeNotCutEdgeHelper.Smethod19(list, MicroJointHelper.HasMicroJoint(list));
                if (tuple == null)
                {
                    return null;
                }
                List<List<IDrawObject>> item = tuple.Item1;
                List<List<IDrawObject>> item2 = tuple.Item2;
                List<CutEdgeNotCutEdgeLeadPoint> list_ = [.. CutEdgeNotCutEdgeLeadPoints];
                List<LeadPoint> list2 = [];
                List<List<IDrawObject>>? list3 = [];
                if (item != null && item.Count > 0)
                {
                    for (int i = 0; i < item.Count; i++)
                    {
                        List<IDrawObject> list4 = item[i];
                        if (list4 == null || list4.Count == 0)
                        {
                            continue;
                        }
                        List<LeadPoint> list5 = FindLeadPointsUsingShapes(list4, list_, list2);
                        if (list5 != null && list5.Count != 0)
                        {
                            for (int j = 0; j < list5.Count; j++)
                            {
                                LeadPoint leadPoint = list5[j];
                                if (leadPoint != null)
                                {
                                    list3.Add([.. leadPoint.DrawObjects]);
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
                list3 = ShapeHelper.MergeShapesAccordingToConnection(list3, bool0: false, bool1: true, CommonConstants.MeetTolerance);
                if (list3 != null && list3.Count != 0)
                {
                    List<IDrawObject> list_2 = [];
                    list3.ForEach(list_2.AddRange);
                    return list_2;
                }
                return null;
            }
            return null;
        }

        private static List<LeadPoint> FindLeadPointsUsingShapes(List<IDrawObject> list_0, List<CutEdgeNotCutEdgeLeadPoint> list_1, List<LeadPoint> list_2)
        {
            List<LeadPoint> list = [];
            using List<CutEdgeNotCutEdgeLeadPoint>.Enumerator enumerator = list_1.GetEnumerator();
            while (enumerator.MoveNext())
            {
                Predicate<LeadPoint>? predicate = null;
                CutEdgeNotCutEdgeLeadPoint cutEdgeNotCutEdgeLeadPoint_0 = enumerator.Current;
                predicate = leadPoint_0 => leadPoint_0 == cutEdgeNotCutEdgeLeadPoint_0;
                if (!list_2.Exists(predicate) && cutEdgeNotCutEdgeLeadPoint_0.DrawObjects.Any(idrawObject_0 => list_0.Any(drawObject => drawObject.Id == idrawObject_0.Id)))
                {
                    list.Add(cutEdgeNotCutEdgeLeadPoint_0);
                }
            }
            return list;
        }

        protected override CloseShapeTool? GetSideCloseShape()
        {
            return OriginalSideCloseShape;
        }

        private static CloseShapeTool CreateCuttingContour(List<IDrawObject> list_0, CloseShapeCuttingSequence? closeShapeCuttingSequence_0, bool bool_0)
        {
            CloseShapeTool closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(list_0)
                ?? throw new LeadPointFailedException();
            closeShapeTool.CloseShapeCuttingSequence = bool_0 && closeShapeCuttingSequence_0 != null ? closeShapeCuttingSequence_0.Clone() : closeShapeCuttingSequence_0;
            return closeShapeTool;
        }
    }
}
