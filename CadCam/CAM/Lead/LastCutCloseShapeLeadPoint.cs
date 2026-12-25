using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Nesting;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.CAM.Toolpaths;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System;
using System.Collections.Generic;
using System.Linq;
using ProtoBuf;
using SteelsFab.CadCam.CAM.Commands;

namespace SteelsFab.CadCam.CAM.Lead
{
    [ProtoContract]
    internal class LastCutCloseShapeLeadPoint : LeadPoint
    {
        private static LastCutCloseShapeLeadPoint? MOldLeadPoint { get; set; }

        private static bool MIsSideCloseShapeEligible { get; set; }

        private static bool MIsTopCloseShapeEligible { get; set; }

        private static bool MIsBottomCloseShapeEligible { get; set; }

        private static MultipleLastCutEdgeClickOrder MMultipleLastCutEdgeClickOrder { get; set; } = new();

        [ProtoMember(1, AsReference = true)]
        public CloseShapeTool? OriginalTopCloseShape { get; set; }

        [ProtoMember(2, AsReference = true)]
        public CloseShapeTool? OriginalSideCloseShape { get; set; }

        internal CloseShapeTool RequireOriginalSideCloseShape()
        {
            return OriginalSideCloseShape
                ?? throw new InvalidOperationException("The lead point has no original side shape.");
        }

        [ProtoMember(3, AsReference = true)]
        public CloseShapeTool? OriginalBottomCloseShape { get; set; }

        [ProtoMember(4, AsReference = true)]
        public List<LastCutEdgeLeadPoint> LastCutEdgeLeadPoints { get; private set; }

        public List<List<IDrawObject>> TopLeadPointsObjectsCollection { get; private set; }

        public List<List<IDrawObject>> SideLeadPointsObjectsCollection { get; private set; }

        public List<List<IDrawObject>> BottomLeadPointsObjectsCollection { get; private set; }

        [NonSerialized]
        [ProtoMember(5, AsReference = true)]
        private List<NestedList<IDrawObject>>? storedTopContours;

        [NonSerialized]
        [ProtoMember(6, AsReference = true)]
        private List<NestedList<IDrawObject>>? storedSideContours;

        [NonSerialized]
        [ProtoMember(7, AsReference = true)]
        private List<NestedList<IDrawObject>>? storedBottomContours;

        [ProtoBeforeSerialization]
        internal void CaptureContours()
        {
            storedTopContours = TopLeadPointsObjectsCollection?.Select(contour => new NestedList<IDrawObject>(contour)).ToList();
            storedSideContours = SideLeadPointsObjectsCollection?.Select(contour => new NestedList<IDrawObject>(contour)).ToList();
            storedBottomContours = BottomLeadPointsObjectsCollection?.Select(contour => new NestedList<IDrawObject>(contour)).ToList();
        }

        [ProtoAfterDeserialization]
        internal void RestoreContours()
        {
            TopLeadPointsObjectsCollection = storedTopContours?.ConvertAll(contour => contour.List ?? []) ?? [];
            storedTopContours = null;
            SideLeadPointsObjectsCollection = storedSideContours?.ConvertAll(contour => contour.List ?? []) ?? [];
            storedSideContours = null;
            BottomLeadPointsObjectsCollection = storedBottomContours?.ConvertAll(contour => contour.List ?? []) ?? [];
            storedBottomContours = null;
        }

        public LastCutCloseShapeLeadPoint()
        {
            LastCutEdgeLeadPoints = [];
            TopLeadPointsObjectsCollection = [];
            SideLeadPointsObjectsCollection = [];
            BottomLeadPointsObjectsCollection = [];
        }

        public LastCutCloseShapeLeadPoint(LeadPoint leadPoint0)
            : base(leadPoint0)
        {
            LastCutEdgeLeadPoints = [];
            TopLeadPointsObjectsCollection = [];
            SideLeadPointsObjectsCollection = [];
            BottomLeadPointsObjectsCollection = [];
        }

        public LastCutCloseShapeLeadPoint(LeadSettings leadSettings0, bool bool0)
            : base(leadSettings0, bool0)
        {
            LastCutEdgeLeadPoints = [];
            TopLeadPointsObjectsCollection = [];
            SideLeadPointsObjectsCollection = [];
            BottomLeadPointsObjectsCollection = [];
            IsLiloPointOnShapeDifferent = false;
            IsOuterLead = !bool0;
            OperationMode = CommonEnums.EOperationMode.Cutting;
            CuttingDirection = bool0 ? CommonEnums.ERotationDirection.CCW : CommonEnums.ERotationDirection.CW;
        }

        public LastCutCloseShapeLeadPoint(NewLeadPointInput newLeadPointInput0, bool bool0)
            : this((newLeadPointInput0 ?? throw new ArgumentNullException(nameof(newLeadPointInput0))).GetLeadSettings(), bool0)
        {
            CloseShapeTool originalSideCloseShape = newLeadPointInput0.RequireOriginalSideCloseShape();
            OriginalSideCloseShape = originalSideCloseShape;
            OriginalTopCloseShape = originalSideCloseShape.TopBevelCloseShape;
            OriginalBottomCloseShape = originalSideCloseShape.BottomBevelCloseShape;
            CAMShapeTool targetCamShape = newLeadPointInput0.RequireTargetCamShape();
            CloseShapeTool closeShapeTool = newLeadPointInput0.RequireTargetCloseShape();
            bool isAllowedToValidate = newLeadPointInput0.IsAllowedToValidate;
            IsOuterLead = !bool0;
            Type = newLeadPointInput0.BevelType;
            CamShape = targetCamShape;
            DrawObjects = closeShapeTool.CloseShapeParam.DrawingObjects.CloneWithSameId();
            OriginalDrawObject = closeShapeTool;
            newLeadPointInput0.IsValid = TryBuildLastCutLeads(this, newLeadPointInput0, bool0);
            newLeadPointInput0.IsAllowedToValidate = isAllowedToValidate;
            if (!newLeadPointInput0.IsValid.Value)
            {
                throw new LeadPointFailedException();
            }
        }

        private LastCutEdgeLeadPoint? CreateTransitionLead(BevelCuttingType bevelType, CloseShapeTool firstCloseShape, CloseShapeTool secondCloseShape, NewLeadPointInput newLeadPointInput_0, bool bool_0 = false)
        {
            if (bevelType != BevelCuttingType.Side)
            {
                bool isReversed = false;
                List<IDrawObject> collection = CAxisHelper.CalculateCAxis(secondCloseShape.CloseShapeParam.DrawingObjects.CloneWithSameId(), bevelType, firstCloseShape.IsOuterShape, CuttingDirection, ref isReversed, hasPartialBevel: true);
                if (isReversed)
                {
                    CAxisHelper.SetCAxisStatus(bool2: false);
                    CAxisHelper.SetInvalidCAxisWarningMessageStatus();
                    CAxisHelper.SetInvalidShape(RequireCamShape());
                    return null;
                }
                secondCloseShape.CloseShapeParam.DrawingObjects.Clear();
                secondCloseShape.CloseShapeParam.DrawingObjects.AddRange(collection);
            }
            AddLeadShapes(bevelType, secondCloseShape);
            NewLeadPointInput newLeadPointInput = new(secondCloseShape, newLeadPointInput_0.TargetCamShape, newLeadPointInput_0.NestedShapesOrEmpty, newLeadPointInput_0.Validity, newLeadPointInput_0.WarnIntersectionAction, newLeadPointInput_0.Configuration)
            {
                OriginalSideCloseShape = newLeadPointInput_0.OriginalSideCloseShape,
                BevelType = bevelType
            };
            NewLeadPointInput newLeadPointInput_1 = newLeadPointInput;
            return LeadPointFactory.CreateLastCutEdgeLead(newLeadPointInput_1, firstCloseShape, bool_0) as LastCutEdgeLeadPoint;
        }

        private List<LastCutEdgeLeadPoint>? CreateTransitionLeads(BevelCuttingType bevelType, CloseShapeTool closeShapeTool_0, List<CloseShapeTool> list_0, NewLeadPointInput newLeadPointInput_0, bool bool_0 = false)
        {
            bool isOuterShape = list_0.First().IsOuterShape;
            List<IDrawObject> list = [];
            foreach (CloseShapeTool item2 in list_0)
            {
                list.AddRange(item2.CloseShapeParam.DrawingObjects.CloneWithSameId());
            }
            IDrawObject? drawObject = list.FirstOrDefault(idrawObject_0 => idrawObject_0.ShapeParam.IsLastCut);
            if (drawObject != null)
            {
                drawObject.OperationMode.Mode = CommonEnums.EOperationMode.OpenShape;
            }
            List<CloseShapeTool>? list2 = SplitByCAxis(list, bevelType, !isOuterShape, CuttingDirection);
            if (list2 == null)
            {
                return null;
            }
            CloseShapeTool? closeShapeTool = list_0.FirstOrDefault(LastCutEdgeHelper.IsLastCutApplied);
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
            LastCutEdgeLeadPoint.SetLastCutCloseShapes([.. list2]);
            _ = list2.RemoveAll(LastCutEdgeHelper.IsLastCutApplied);
            List<LastCutEdgeLeadPoint> lastCutEdgeLeadPoints = [];
            foreach (CloseShapeTool item3 in list2)
            {
                AddLeadShapes(bevelType, item3);
                NewLeadPointInput newLeadPointInput = new(item3, newLeadPointInput_0.TargetCamShape, newLeadPointInput_0.NestedShapesOrEmpty, newLeadPointInput_0.Validity, newLeadPointInput_0.WarnIntersectionAction, newLeadPointInput_0.Configuration)
                {
                    OriginalSideCloseShape = newLeadPointInput_0.OriginalSideCloseShape,
                    BevelType = bevelType
                };
                NewLeadPointInput newLeadPointInput_1 = newLeadPointInput;
                if (LeadPointFactory.CreateLastCutEdgeLead(newLeadPointInput_1, closeShapeTool_0, bool_0) is LastCutEdgeLeadPoint item)
                {
                    lastCutEdgeLeadPoints.Add(item);
                    continue;
                }
                return null;
            }
            return lastCutEdgeLeadPoints;
        }

        private List<LastCutEdgeLeadPoint>? CreateSplitLeads(BevelCuttingType bevelType, CloseShapeTool drawObject, CloseShapeTool closeShapeTool_1, NewLeadPointInput newLeadPointInput_0, bool bool_0)
        {
            bool isOuterShape = closeShapeTool_1.IsOuterShape;
            List<CloseShapeTool>? splittedCloseShapesAccordingToCAxis = CAxisHelper.GetSplittedCloseShapesAccordingToCAxis(closeShapeTool_1.CloseShapeParam.DrawingObjects.CloneWithSameId(), OriginalSideCloseShape, bevelType, !isOuterShape, CuttingDirection);
            if (splittedCloseShapesAccordingToCAxis == null)
            {
                return null;
            }
            LastCutEdgeLeadPoint.SetLastCutCloseShapes([.. splittedCloseShapesAccordingToCAxis]);
            _ = splittedCloseShapesAccordingToCAxis.RemoveAll(LastCutEdgeHelper.IsLastCutApplied);
            List<LastCutEdgeLeadPoint> list = [];
            foreach (CloseShapeTool item2 in splittedCloseShapesAccordingToCAxis)
            {
                AddLeadShapes(bevelType, item2);
                NewLeadPointInput newLeadPointInput = new(item2, newLeadPointInput_0.TargetCamShape, newLeadPointInput_0.NestedShapesOrEmpty, newLeadPointInput_0.Validity, newLeadPointInput_0.WarnIntersectionAction, newLeadPointInput_0.Configuration)
                {
                    OriginalSideCloseShape = newLeadPointInput_0.OriginalSideCloseShape,
                    BevelType = bevelType
                };
                NewLeadPointInput newLeadPointInput_1 = newLeadPointInput;
                if (LeadPointFactory.CreateLastCutEdgeLead(newLeadPointInput_1, drawObject, bool_0) is LastCutEdgeLeadPoint item)
                {
                    list.Add(item);
                    continue;
                }
                return null;
            }
            return list;
        }

        private LastCutEdgeLeadPoint? CreateSingleBevelLead(BevelCuttingType bevelType, CloseShapeTool firstCloseShape, CloseShapeTool secondCloseShape, NewLeadPointInput newLeadPointInput_0)
        {
            BevelCuttingType transitType = GetTransitType(secondCloseShape.CloseShapeParam.DrawingObjects.First());
            if (transitType != BevelCuttingType.Side)
            {
                bool bool_ = false;
                List<IDrawObject> collection = CAxisHelper.CalculateCAxis(secondCloseShape.CloseShapeParam.DrawingObjects.CloneWithSameId(), transitType, firstCloseShape.IsOuterShape, CuttingDirection, ref bool_, hasPartialBevel: true);
                if (bool_)
                {
                    CAxisHelper.SetCAxisStatus(bool2: false);
                    CAxisHelper.SetInvalidCAxisWarningMessageStatus();
                    CAxisHelper.SetInvalidShape(RequireCamShape());
                    return null;
                }
                secondCloseShape.CloseShapeParam.DrawingObjects.Clear();
                secondCloseShape.CloseShapeParam.DrawingObjects.AddRange(collection);
            }
            AddLeadShapes(bevelType, secondCloseShape);
            NewLeadPointInput newLeadPointInput = new(secondCloseShape, newLeadPointInput_0.TargetCamShape, newLeadPointInput_0.NestedShapesOrEmpty, newLeadPointInput_0.Validity, newLeadPointInput_0.WarnIntersectionAction, newLeadPointInput_0.Configuration)
            {
                OriginalSideCloseShape = newLeadPointInput_0.OriginalSideCloseShape,
                BevelType = bevelType
            };
            NewLeadPointInput newLeadPointInput_1 = newLeadPointInput;
            return LeadPointFactory.CreateLastCutEdgeLead(newLeadPointInput_1, firstCloseShape) as LastCutEdgeLeadPoint;
        }

        private List<LastCutEdgeLeadPoint>? CreateMultiLastCutLeads(BevelCuttingType bevelType, CloseShapeTool sideCloseShape, List<CloseShapeTool> list_0, NewLeadPointInput newLeadPointInput_0, bool hasMicroJoint)
        {
            bool isOuterShape = list_0.First().IsOuterShape;
            List<IDrawObject> list = [];
            foreach (CloseShapeTool item2 in list_0)
            {
                list.AddRange(item2.CloseShapeParam.DrawingObjects.CloneWithSameId());
            }
            IDrawObject? drawObject = list.FirstOrDefault(idrawObject_0 => idrawObject_0.ShapeParam.IsLastCut);
            if (drawObject != null)
            {
                drawObject.OperationMode.Mode = CommonEnums.EOperationMode.OpenShape;
            }
            List<IDrawObject>? drawObjects = CAxisHelper.CalculateCAxisForTranistLeadPointObjects(list, CuttingDirection, isOuterShape);
            if (drawObjects == null)
            {
                if (!CAxisHelper.GetCAxisStatus())
                {
                    CAxisHelper.SetInvalidCAxisWarningMessageStatus();
                    CAxisHelper.SetInvalidShape(RequireCamShape());
                }
                return null;
            }
            List<CloseShapeTool> list3 = GroupConnectedShapes(drawObjects);
            if (list3 == null)
            {
                return null;
            }
            list3.ForEach(closeShapeTool2 =>
            {
                closeShapeTool2.IsOuterShape = isOuterShape;
            });
            CloseShapeTool? closeShapeTool = list_0.FirstOrDefault(LastCutEdgeHelper.IsLastCutApplied);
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
            if (hasMicroJoint)
            {
                list3 = AdjustForMicroJoints(list3);
            }
            LastCutEdgeLeadPoint.SetLastCutCloseShapes([.. list3]);
            _ = list3.RemoveAll(LastCutEdgeHelper.IsLastCutApplied);
            List<LastCutEdgeLeadPoint> lastCutEdgeLeadPoints = [];
            foreach (CloseShapeTool item3 in list3)
            {
                AddLeadShapes(bevelType, item3);
                if (item3.OperationMode.Mode != CommonEnums.EOperationMode.MicroJoint)
                {
                    NewLeadPointInput newLeadPointInput = new(item3, newLeadPointInput_0.TargetCamShape, newLeadPointInput_0.NestedShapesOrEmpty, newLeadPointInput_0.Validity, newLeadPointInput_0.WarnIntersectionAction, newLeadPointInput_0.Configuration)
                    {
                        OriginalSideCloseShape = newLeadPointInput_0.OriginalSideCloseShape,
                        BevelType = bevelType
                    };
                    NewLeadPointInput newLeadPointInput_1 = newLeadPointInput;
                    if (LeadPointFactory.CreateLastCutEdgeLead(newLeadPointInput_1, sideCloseShape) is not LastCutEdgeLeadPoint item)
                    {
                        return null;
                    }
                    lastCutEdgeLeadPoints.Add(item);
                }
            }
            return lastCutEdgeLeadPoints;
        }

        private List<LastCutEdgeLeadPoint>? CreateSplitLastCutLeads(BevelCuttingType bevelType, CloseShapeTool sideCloseShape, List<CloseShapeTool> closeShapes, NewLeadPointInput newLeadPointInput_0, bool hasMicroJoint, bool bool_1 = false)
        {
            if (hasMicroJoint)
            {
                closeShapes = AdjustForMicroJoints(closeShapes);
            }
            LastCutEdgeLeadPoint.SetLastCutCloseShapes([.. closeShapes]);
            _ = closeShapes.RemoveAll(LastCutEdgeHelper.IsLastCutApplied);
            List<LastCutEdgeLeadPoint> list = [];
            foreach (CloseShapeTool closeShape in closeShapes)
            {
                AddLeadShapes(bevelType, closeShape);
                if (closeShape.OperationMode.Mode != CommonEnums.EOperationMode.MicroJoint)
                {
                    NewLeadPointInput newLeadPointInput = new(closeShape, newLeadPointInput_0.TargetCamShape, newLeadPointInput_0.NestedShapesOrEmpty, newLeadPointInput_0.Validity, newLeadPointInput_0.WarnIntersectionAction, newLeadPointInput_0.Configuration)
                    {
                        OriginalSideCloseShape = newLeadPointInput_0.OriginalSideCloseShape,
                        BevelType = bevelType
                    };
                    NewLeadPointInput newLeadPointInput_1 = newLeadPointInput;
                    if (LeadPointFactory.CreateLastCutEdgeLead(newLeadPointInput_1, sideCloseShape, bool_1) is not LastCutEdgeLeadPoint item)
                    {
                        return null;
                    }
                    list.Add(item);
                }
            }
            return list;
        }

        private bool TryBuildLastCutLeads(LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint, NewLeadPointInput newLeadPointInput, bool bool_0)
        {
            List<BevelCuttingType> bevelCuttingSequence = newLeadPointInput.Configuration.BevelSetting.BevelCuttingSequence;
            CloseShapeTool closeShapeTool = ShapeHelper.CloneCloseShapeWithSameId(newLeadPointInput.RequireTargetCloseShape(), bool0: true)
                ?? throw new LeadPointFailedException();
            CloseShapeTool? topBevelCloseShape = closeShapeTool.TopBevelCloseShape;
            CloseShapeTool? bottomBevelCloseShape = closeShapeTool.BottomBevelCloseShape;
            CloseShapeTool? closeShapeTool2 = null;
            CloseShapeTool? closeShapeTool3 = null;
            List<CloseShapeTool>? list = null;
            List<LastCutEdgeLeadPoint> list2 = [];
            List<LastCutEdgeLeadPoint> list3 = [];
            bool flag = false;
            bool flag2 = false;
            bool hasMicroJoint = MicroJointHelper.HasMicroJoint(closeShapeTool);
            bool flag4;
            if (!(flag4 = BevelShapeHelper.IsBevelAppliedOnEdges(newLeadPointInput.OriginalSideCloseShape)))
            {
                flag4 = BevelShapeHelper.IsBevelExistOnEdgesOnly(newLeadPointInput.OriginalSideCloseShape, BevelCuttingType.Top);
            }
            if (flag4 && !bool_0)
            {
                flag = HasSideAndBevelTransition(newLeadPointInput.OriginalSideCloseShape);
            }
            if (flag4 && !flag)
            {
                flag2 = true;
            }
            CommonEnums.EArc3PDirection eArc3PDirection_ = bool_0 ? CommonEnums.EArc3PDirection.kCCW : CommonEnums.EArc3PDirection.kCW;
            ArrangeForBevel(BevelCuttingType.Side, closeShapeTool, eArc3PDirection_);
            ArrangeForBevel(BevelCuttingType.Top, topBevelCloseShape, eArc3PDirection_, flag2);
            ArrangeForBevel(BevelCuttingType.Bottom, bottomBevelCloseShape, eArc3PDirection_, flag2);
            bool flag5 = false;
            if (!flag4 && !bool_0 && flag5 && !BevelShapeHelper.HasBevelCloseShape(newLeadPointInput.OriginalSideCloseShape, BevelCuttingType.Bottom) && !LeadHelper.HasVaryingBevelSideHeight(newLeadPointInput.OriginalSideCloseShape))
            {
                closeShapeTool3 = ShapeHelper.CloneCloseShapeWithSameId(topBevelCloseShape, bool0: true);
                if (!LoopHelper.CreateLoopsAutomatic(closeShapeTool3, newLeadPointInput.Configuration.LoopSetting, newLeadPointInput.NestedShapesOrEmpty))
                {
                    closeShapeTool3 = null;
                }
            }
            if (flag)
            {
                closeShapeTool2 = ShapeHelper.CloneCloseShapeWithSameId(closeShapeTool, bool0: true);
                List<IDrawObject> drawObjects = MergeBevelToSideWhileSideIsZero(closeShapeTool2);
                if (drawObjects != null && drawObjects.Count > 0)
                {
                    if (drawObjects.Any(drawObject => drawObject.ObjectType == CommonEnums.EShape.Arc))
                    {
                        drawObjects = ShapeHelper.ConvertShapesToLinesAndCurves(drawObjects);
                    }
                    closeShapeTool2.CloseShapeParam.DrawingObjects.Clear();
                    closeShapeTool2.CloseShapeParam.DrawingObjects.AddRange(drawObjects);
                }
                else
                {
                    closeShapeTool2 = null;
                }
            }
            if (MOldLeadPoint != null && MOldLeadPoint.LastCutEdgeLeadPoints != null)
            {
                MIsTopCloseShapeEligible = false;
                MIsSideCloseShapeEligible = false;
                MIsBottomCloseShapeEligible = false;
                MMultipleLastCutEdgeClickOrder = LastCutEdgeHelper.GetExistingMultipleLastCutEdgeClickOrder(MOldLeadPoint);
                List<LastCutEdgeLeadPoint> list5 = [.. MOldLeadPoint.LastCutEdgeLeadPoints.Where(lastCutEdgeLeadPoint_0 => lastCutEdgeLeadPoint_0.HasLastCut)];
                if (list5 != null && list5.Count > 0)
                {
                    foreach (LastCutEdgeLeadPoint item in list5)
                    {
                        switch (item.Type)
                        {
                            case BevelCuttingType.Side:
                                if (closeShapeTool != null)
                                {
                                    MIsSideCloseShapeEligible = true;
                                    _ = closeShapeTool2 != null
                                        ? LastCutEdgeHelper.CopyMultipleLastCutParameter(item.DrawObjects, closeShapeTool2.CloseShapeParam.DrawingObjects)
                                        : LastCutEdgeHelper.CopyMultipleLastCutParameter(item.DrawObjects, closeShapeTool.CloseShapeParam.DrawingObjects);
                                }
                                break;
                            case BevelCuttingType.Top:
                                if (topBevelCloseShape != null)
                                {
                                    MIsTopCloseShapeEligible = true;
                                    _ = closeShapeTool3 != null
                                        ? LastCutEdgeHelper.CopyMultipleLastCutParameter(item.DrawObjects, closeShapeTool3.CloseShapeParam.DrawingObjects)
                                        : LastCutEdgeHelper.CopyMultipleLastCutParameter(item.DrawObjects, topBevelCloseShape.CloseShapeParam.DrawingObjects);
                                }
                                break;
                            case BevelCuttingType.Bottom:
                                if (bottomBevelCloseShape != null)
                                {
                                    MIsBottomCloseShapeEligible = true;
                                    _ = LastCutEdgeHelper.CopyMultipleLastCutParameter(item.DrawObjects, bottomBevelCloseShape.CloseShapeParam.DrawingObjects);
                                }
                                break;
                            default:
                                break;
                        }
                    }
                }
                if (flag2)
                {
                    if (!MIsTopCloseShapeEligible)
                    {
                        MIsTopCloseShapeEligible = closeShapeTool3 != null;
                    }
                    if (!MIsTopCloseShapeEligible)
                    {
                        MIsTopCloseShapeEligible = topBevelCloseShape != null;
                    }
                    if (!MIsBottomCloseShapeEligible)
                    {
                        MIsBottomCloseShapeEligible = bottomBevelCloseShape != null;
                    }
                }
            }
            IsAnyNonTransitBevelFound(closeShapeTool3 ?? topBevelCloseShape, out bool bool_1, out bool bool_2);
            foreach (BevelCuttingType bevelCuttingType in bevelCuttingSequence)
            {
                switch (bevelCuttingType)
                {
                    case BevelCuttingType.Side:
                        {
                            if (!MIsSideCloseShapeEligible)
                            {
                                break;
                            }
                            CloseShapeTool sideCloseShape = closeShapeTool ?? throw new LeadPointFailedException();
                            CloseShapeTool closeShapeTool12 = closeShapeTool2 ?? sideCloseShape;
                            bool flag6;
                            if (flag6 = LastCutEdgeHelper.HasMultipleLastCutEdges(closeShapeTool12))
                            {
                                list = (closeShapeTool2 != null) ? ArrangeMultipleLastCutShapes(BevelCuttingType.Side, closeShapeTool2) : ArrangeMultipleLastCutShapes(BevelCuttingType.Side, sideCloseShape);
                                if (list == null)
                                {
                                    break;
                                }
                                bool flag11 = false;
                                if (closeShapeTool12.IsOuterShape)
                                {
                                    flag11 = HasSideAndBevelTransition(closeShapeTool12);
                                }
                                LastCutEdgeLeadPoint.SetLastCutCloseShapes(list);
                                for (int num9 = 0; num9 < list.Count; num9++)
                                {
                                    CloseShapeTool closeShapeTool13 = list[num9];
                                    bool bool_3;
                                    if (flag11)
                                    {
                                        bool flag12 = LastCutEdgeHelper.IsLastCutApplied(closeShapeTool13);
                                        List<LastCutEdgeLeadPoint>? bevelTransitSplitLeads = CreateBevelTransitSplitLeads(BevelCuttingType.Side, sideCloseShape, closeShapeTool13, newLeadPointInput, bool_0: false, flag12);
                                        if (bevelTransitSplitLeads == null)
                                        {
                                            return false;
                                        }
                                        bevelTransitSplitLeads.ForEach(lastCutEdgeLeadPoint_0 =>
                                        {
                                            lastCutEdgeLeadPoint_0.SetLeadObject();
                                        });
                                        if (flag12)
                                        {
                                            list3.AddRange(bevelTransitSplitLeads);
                                        }
                                        else
                                        {
                                            list2.AddRange(bevelTransitSplitLeads);
                                        }
                                    }
                                    else if (bool_3 = LastCutEdgeHelper.IsLastCutApplied(closeShapeTool13))
                                    {
                                        if (MicroJointHelper.HasMicroJoint(closeShapeTool13) && closeShapeTool13.CloseShapeParam.DrawingObjects.Count == 1)
                                        {
                                            AddLeadShapes(BevelCuttingType.Side, closeShapeTool13);
                                            continue;
                                        }
                                        List<LastCutEdgeLeadPoint>? list15 = CreateBevelSplitLeads(BevelCuttingType.Side, sideCloseShape, closeShapeTool13, newLeadPointInput, bool_0: false, bool_3);
                                        if (list15 == null)
                                        {
                                            return false;
                                        }
                                        list15.ForEach(lastCutEdgeLeadPoint_0 =>
                                        {
                                            lastCutEdgeLeadPoint_0.SetLeadObject();
                                        });
                                        list3.AddRange(list15);
                                    }
                                    else if (hasMicroJoint)
                                    {
                                        List<LastCutEdgeLeadPoint>? bevelMultiLastCutLeads = CreateBevelMultiLastCutLeads(BevelCuttingType.Side, sideCloseShape, closeShapeTool13, newLeadPointInput, hasMicroJoint);
                                        if (bevelMultiLastCutLeads == null)
                                        {
                                            return false;
                                        }
                                        bevelMultiLastCutLeads.ForEach(lastCutEdgeLeadPoint_0 =>
                                        {
                                            lastCutEdgeLeadPoint_0.SetLeadObject();
                                        });
                                        list2.AddRange(bevelMultiLastCutLeads);
                                    }
                                    else
                                    {
                                        List<LastCutEdgeLeadPoint>? list17 = CreateBevelSplitLeads(BevelCuttingType.Side, sideCloseShape, closeShapeTool13, newLeadPointInput, bool_0: false, bool_3);
                                        if (list17 == null)
                                        {
                                            return false;
                                        }
                                        list17.ForEach(lastCutEdgeLeadPoint_0 =>
                                        {
                                            lastCutEdgeLeadPoint_0.SetLeadObject();
                                        });
                                        list2.AddRange(list17);
                                    }
                                }
                                break;
                            }
                            list = (closeShapeTool2 != null) ? ArrangeLastCutShapes(BevelCuttingType.Side, closeShapeTool2) : ArrangeLastCutShapes(BevelCuttingType.Side, sideCloseShape);
                            if (list == null)
                            {
                                break;
                            }
                            bool flag13 = false;
                            if (closeShapeTool12.IsOuterShape)
                            {
                                flag13 = HasSideAndBevelTransition(closeShapeTool12);
                            }
                            LastCutEdgeLeadPoint.SetLastCutCloseShapes(list);
                            for (int num10 = 0; num10 < list.Count; num10++)
                            {
                                CloseShapeTool closeShapeTool14 = list[num10];
                                if (flag13)
                                {
                                    if (LastCutEdgeHelper.IsLastCutApplied(closeShapeTool14))
                                    {
                                        LastCutEdgeLeadPoint? lastCutEdgeLeadPoint5 = CreateSingleBevelLead(BevelCuttingType.Side, sideCloseShape, closeShapeTool14, newLeadPointInput);
                                        if (lastCutEdgeLeadPoint5 != null)
                                        {
                                            lastCutEdgeLeadPoint5.SetLeadObject();
                                            list3.Add(lastCutEdgeLeadPoint5);
                                            continue;
                                        }
                                        return false;
                                    }
                                    List<LastCutEdgeLeadPoint>? multiLastCutLeads = CreateMultiLastCutLeads(BevelCuttingType.Side, sideCloseShape, [.. list], newLeadPointInput, hasMicroJoint);
                                    if (multiLastCutLeads == null)
                                    {
                                        return false;
                                    }
                                    multiLastCutLeads.ForEach(lastCutEdgeLeadPoint_0 =>
                                    {
                                        lastCutEdgeLeadPoint_0.SetLeadObject();
                                    });
                                    list2.AddRange(multiLastCutLeads);
                                }
                                else if (LastCutEdgeHelper.IsLastCutApplied(closeShapeTool14))
                                {
                                    if (MicroJointHelper.HasMicroJoint(closeShapeTool14) && closeShapeTool14.CloseShapeParam.DrawingObjects.Count == 1)
                                    {
                                        AddLeadShapes(BevelCuttingType.Side, closeShapeTool14);
                                        continue;
                                    }
                                    LastCutEdgeLeadPoint? lastCutEdgeLeadPoint6 = CreateTransitionLead(BevelCuttingType.Side, sideCloseShape, closeShapeTool14, newLeadPointInput);
                                    if (lastCutEdgeLeadPoint6 == null)
                                    {
                                        return false;
                                    }
                                    lastCutEdgeLeadPoint6.SetLeadObject();
                                    list3.Add(lastCutEdgeLeadPoint6);
                                }
                                else if (hasMicroJoint)
                                {
                                    List<LastCutEdgeLeadPoint>? splitLastCutLeads = CreateSplitLastCutLeads(BevelCuttingType.Side, sideCloseShape, [.. list], newLeadPointInput, hasMicroJoint);
                                    if (splitLastCutLeads == null)
                                    {
                                        return false;
                                    }
                                    splitLastCutLeads.ForEach(lastCutEdgeLeadPoint_0 =>
                                    {
                                        lastCutEdgeLeadPoint_0.SetLeadObject();
                                    });
                                    list2.AddRange(splitLastCutLeads);
                                }
                                else
                                {
                                    LastCutEdgeLeadPoint? lastCutEdgeLeadPoint7 = CreateTransitionLead(BevelCuttingType.Side, sideCloseShape, closeShapeTool14, newLeadPointInput);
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
                            if (!MIsTopCloseShapeEligible)
                            {
                                MIsTopCloseShapeEligible = bool_1;
                            }
                            if (!MIsTopCloseShapeEligible || topBevelCloseShape == null)
                            {
                                break;
                            }
                            bool flag6 = LastCutEdgeHelper.HasMultipleLastCutEdges(closeShapeTool3 ?? topBevelCloseShape);
                            if (flag2)
                            {
                                if (flag6)
                                {
                                    list = (closeShapeTool3 != null) ? ArrangeMultipleLastCutShapes(BevelCuttingType.Top, closeShapeTool3) : ArrangeMultipleLastCutShapes(BevelCuttingType.Top, topBevelCloseShape);
                                    if ((list == null || list.Count == 0) && !TrySplitAtTransitions(closeShapeTool3 ?? topBevelCloseShape, ref list, bool_0: true))
                                    {
                                        break;
                                    }
                                    if (list is null)
                                    {
                                        break;
                                    }
                                    LastCutEdgeLeadPoint.SetLastCutCloseShapes(list);
                                    for (int num5 = 0; num5 < list.Count; num5++)
                                    {
                                        CloseShapeTool closeShapeTool8 = list[num5];
                                        bool flag9 = LastCutEdgeHelper.IsLastCutApplied(closeShapeTool8);
                                        List<LastCutEdgeLeadPoint>? list10 = CreateBevelSplitLeads(BevelCuttingType.Top, topBevelCloseShape, closeShapeTool8, newLeadPointInput, flag2, flag9);
                                        if (list10 != null && list10.Count != 0)
                                        {
                                            list10.ForEach(lastCutEdgeLeadPoint_0 =>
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
                                list = (closeShapeTool3 != null) ? ArrangeSplitLastCutShapes(BevelCuttingType.Top, closeShapeTool3) : ArrangeSplitLastCutShapes(BevelCuttingType.Top, topBevelCloseShape);
                                if ((list == null || list.Count == 0) && !TrySplitAtTransitions(closeShapeTool3 ?? topBevelCloseShape, ref list, bool_0: true))
                                {
                                    break;
                                }
                                if (list is null)
                                {
                                    break;
                                }
                                LastCutEdgeLeadPoint.SetLastCutCloseShapes(list);
                                for (int num6 = 0; num6 < list.Count; num6++)
                                {
                                    CloseShapeTool closeShapeTool9 = list[num6];
                                    if (LastCutEdgeHelper.IsLastCutApplied(closeShapeTool9))
                                    {
                                        LastCutEdgeLeadPoint? lastCutEdgeLeadPoint3 = CreateTransitionLead(BevelCuttingType.Top, topBevelCloseShape, closeShapeTool9, newLeadPointInput, flag2);
                                        if (lastCutEdgeLeadPoint3 != null)
                                        {
                                            lastCutEdgeLeadPoint3.SetLeadObject();
                                            list3.Add(lastCutEdgeLeadPoint3);
                                            continue;
                                        }
                                        return false;
                                    }
                                    List<LastCutEdgeLeadPoint>? list11 = CreateSplitLeads(BevelCuttingType.Top, topBevelCloseShape, closeShapeTool9, newLeadPointInput, flag2);
                                    if (list11 != null)
                                    {
                                        list11.ForEach(lastCutEdgeLeadPoint_0 =>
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
                                list = (closeShapeTool3 != null) ? ArrangeMultipleLastCutShapes(BevelCuttingType.Top, closeShapeTool3) : ArrangeMultipleLastCutShapes(BevelCuttingType.Top, topBevelCloseShape);
                                if ((list == null || list.Count == 0) && !TrySplitAtTransitions(closeShapeTool3 ?? topBevelCloseShape, ref list, bool_0: true))
                                {
                                    break;
                                }
                                if (list is null)
                                {
                                    break;
                                }
                                LastCutEdgeLeadPoint.SetLastCutCloseShapes(list);
                                for (int num7 = 0; num7 < list.Count; num7++)
                                {
                                    CloseShapeTool closeShapeTool10 = list[num7];
                                    bool flag10 = LastCutEdgeHelper.IsLastCutApplied(closeShapeTool10);
                                    List<LastCutEdgeLeadPoint>? list12 = CreateBevelSplitLeads(BevelCuttingType.Top, topBevelCloseShape, closeShapeTool10, newLeadPointInput, flag2, flag10);
                                    if (list12 != null && list12.Count != 0)
                                    {
                                        list12.ForEach(lastCutEdgeLeadPoint_0 =>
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
                            list = (closeShapeTool3 != null) ? ArrangeLastCutShapes(BevelCuttingType.Top, closeShapeTool3) : ArrangeLastCutShapes(BevelCuttingType.Top, topBevelCloseShape);
                            if ((list == null || list.Count == 0) && !TrySplitAtTransitions(closeShapeTool3 ?? topBevelCloseShape, ref list, bool_0: true))
                            {
                                break;
                            }
                            if (list is null)
                            {
                                break;
                            }
                            LastCutEdgeLeadPoint.SetLastCutCloseShapes(list);
                            for (int num8 = 0; num8 < list.Count; num8++)
                            {
                                CloseShapeTool closeShapeTool11 = list[num8];
                                if (LastCutEdgeHelper.IsLastCutApplied(closeShapeTool11))
                                {
                                    LastCutEdgeLeadPoint? lastCutEdgeLeadPoint4 = CreateTransitionLead(BevelCuttingType.Top, topBevelCloseShape, closeShapeTool11, newLeadPointInput);
                                    if (lastCutEdgeLeadPoint4 != null)
                                    {
                                        lastCutEdgeLeadPoint4.SetLeadObject();
                                        list3.Add(lastCutEdgeLeadPoint4);
                                        continue;
                                    }
                                    return false;
                                }
                                List<LastCutEdgeLeadPoint>? list13 = CreateTransitionLeads(BevelCuttingType.Top, topBevelCloseShape, [.. list], newLeadPointInput);
                                if (list13 != null)
                                {
                                    list13.ForEach(lastCutEdgeLeadPoint_0 =>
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
                            if (!MIsBottomCloseShapeEligible)
                            {
                                MIsBottomCloseShapeEligible = bool_2;
                            }
                            if (!MIsBottomCloseShapeEligible || bottomBevelCloseShape == null)
                            {
                                break;
                            }
                            bool flag6 = LastCutEdgeHelper.HasMultipleLastCutEdges(bottomBevelCloseShape);
                            if (flag2)
                            {
                                if (flag6)
                                {
                                    list = ArrangeMultipleLastCutShapes(BevelCuttingType.Bottom, bottomBevelCloseShape);
                                    if ((list == null || list.Count == 0) && !TrySplitAtTransitions(bottomBevelCloseShape, ref list, bool_0: false))
                                    {
                                        break;
                                    }
                                    if (list is null)
                                    {
                                        break;
                                    }
                                    LastCutEdgeLeadPoint.SetLastCutCloseShapes(list);
                                    for (int num = 0; num < list.Count; num++)
                                    {
                                        CloseShapeTool closeShapeTool4 = list[num];
                                        bool flag7 = LastCutEdgeHelper.IsLastCutApplied(closeShapeTool4);
                                        List<LastCutEdgeLeadPoint>? list6 = CreateBevelSplitLeads(BevelCuttingType.Bottom, bottomBevelCloseShape, closeShapeTool4, newLeadPointInput, flag2, flag7);
                                        if (list6 != null && list6.Count != 0)
                                        {
                                            list6.ForEach(lastCutEdgeLeadPoint_0 =>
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
                                list = ArrangeSplitLastCutShapes(BevelCuttingType.Bottom, bottomBevelCloseShape);
                                if ((list == null || list.Count == 0) && !TrySplitAtTransitions(bottomBevelCloseShape, ref list, bool_0: false))
                                {
                                    break;
                                }
                                if (list is null)
                                {
                                    break;
                                }
                                LastCutEdgeLeadPoint.SetLastCutCloseShapes(list);
                                for (int num2 = 0; num2 < list.Count; num2++)
                                {
                                    CloseShapeTool closeShapeTool5 = list[num2];
                                    if (LastCutEdgeHelper.IsLastCutApplied(closeShapeTool5))
                                    {
                                        LastCutEdgeLeadPoint? lastCutEdgeLeadPoint = CreateTransitionLead(BevelCuttingType.Bottom, bottomBevelCloseShape, closeShapeTool5, newLeadPointInput, flag2);
                                        if (lastCutEdgeLeadPoint != null)
                                        {
                                            lastCutEdgeLeadPoint.SetLeadObject();
                                            list3.Add(lastCutEdgeLeadPoint);
                                            continue;
                                        }
                                        return false;
                                    }
                                    List<LastCutEdgeLeadPoint>? list7 = CreateSplitLeads(BevelCuttingType.Bottom, bottomBevelCloseShape, closeShapeTool5, newLeadPointInput, flag2);
                                    if (list7 != null)
                                    {
                                        list7.ForEach(lastCutEdgeLeadPoint_0 =>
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
                                list = ArrangeMultipleLastCutShapes(BevelCuttingType.Bottom, bottomBevelCloseShape);
                                if ((list == null || list.Count == 0) && !TrySplitAtTransitions(bottomBevelCloseShape, ref list, bool_0: false))
                                {
                                    break;
                                }
                                if (list is null)
                                {
                                    break;
                                }
                                LastCutEdgeLeadPoint.SetLastCutCloseShapes(list);
                                for (int num3 = 0; num3 < list.Count; num3++)
                                {
                                    CloseShapeTool closeShapeTool6 = list[num3];
                                    bool flag8 = LastCutEdgeHelper.IsLastCutApplied(closeShapeTool6);
                                    List<LastCutEdgeLeadPoint>? list8 = CreateBevelSplitLeads(BevelCuttingType.Bottom, bottomBevelCloseShape, closeShapeTool6, newLeadPointInput, flag2, flag8);
                                    if (list8 != null && list8.Count != 0)
                                    {
                                        list8.ForEach(lastCutEdgeLeadPoint_0 =>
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
                            list = ArrangeLastCutShapes(BevelCuttingType.Bottom, bottomBevelCloseShape);
                            if ((list == null || list.Count == 0) && !TrySplitAtTransitions(bottomBevelCloseShape, ref list, bool_0: false))
                            {
                                break;
                            }
                            if (list is null)
                            {
                                break;
                            }
                            LastCutEdgeLeadPoint.SetLastCutCloseShapes(list);
                            for (int num4 = 0; num4 < list.Count; num4++)
                            {
                                CloseShapeTool closeShapeTool7 = list[num4];
                                if (LastCutEdgeHelper.IsLastCutApplied(closeShapeTool7))
                                {
                                    LastCutEdgeLeadPoint? lastCutEdgeLeadPoint2 = CreateTransitionLead(BevelCuttingType.Bottom, bottomBevelCloseShape, closeShapeTool7, newLeadPointInput);
                                    if (lastCutEdgeLeadPoint2 != null)
                                    {
                                        lastCutEdgeLeadPoint2.SetLeadObject();
                                        list3.Add(lastCutEdgeLeadPoint2);
                                        continue;
                                    }
                                    return false;
                                }
                                List<LastCutEdgeLeadPoint>? list9 = CreateTransitionLeads(BevelCuttingType.Bottom, bottomBevelCloseShape, [.. list], newLeadPointInput);
                                if (list9 != null)
                                {
                                    list9.ForEach(lastCutEdgeLeadPoint_0 =>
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
                    default:
                        break;
                }
            }
            MergeLeadShapeGroups();
            if (list2 != null && list2.Count > 0)
            {
                lastCutCloseShapeLeadPoint.LastCutEdgeLeadPoints.AddRange(list2);
            }
            if (list3 != null && list3.Count > 0)
            {
                list3.ForEach(lastCutEdgeLeadPoint_0 =>
                {
                    lastCutEdgeLeadPoint_0.HasLastCut = true;
                });
                lastCutCloseShapeLeadPoint.LastCutEdgeLeadPoints.AddRange(list3);
            }
            _ = TryValidateLeads(lastCutCloseShapeLeadPoint, newLeadPointInput, flag2);
            lastCutCloseShapeLeadPoint.LeadInPoint = lastCutCloseShapeLeadPoint.LastCutEdgeLeadPoints.First().LeadInPoint;
            lastCutCloseShapeLeadPoint.LiPointOnShape = lastCutCloseShapeLeadPoint.LastCutEdgeLeadPoints.First().LiPointOnShape;
            lastCutCloseShapeLeadPoint.LeadOutPoint = lastCutCloseShapeLeadPoint.LastCutEdgeLeadPoints.Last().LeadOutPoint;
            lastCutCloseShapeLeadPoint.LoPointOnShape = lastCutCloseShapeLeadPoint.LastCutEdgeLeadPoints.Last().LoPointOnShape;
            lastCutCloseShapeLeadPoint.LiloPointOnShape = lastCutCloseShapeLeadPoint.LastCutEdgeLeadPoints.Last().LiloPointOnShape;
            return true;
        }

        private static bool TrySplitAtTransitions(CloseShapeTool? bottomBevelCloseShape, ref List<CloseShapeTool>? closeShapes, bool bool_0)
        {
            if (bottomBevelCloseShape == null)
            {
                return false;
            }
            closeShapes ??= [];
            List<IDrawObject> list = [];
            bool result = false;
            foreach (IDrawObject drawingObject in bottomBevelCloseShape.CloseShapeParam.DrawingObjects)
            {
                if (!IsSideAndBevelTransitionApplicable(drawingObject, bool_0))
                {
                    list.Add(drawingObject);
                }
                else if (list.Count > 0)
                {
                    CloseShapeTool item = CloseShapeTool.CreateCloseShapeFromShapes(list)
                        ?? throw new InvalidOperationException("A non-empty transition segment must produce a close shape.");
                    closeShapes.Add(item);
                    list = [];
                    result = true;
                }
            }
            if (list.Count > 0)
            {
                CloseShapeTool closeShape = CloseShapeTool.CreateCloseShapeFromShapes(list)
                    ?? throw new InvalidOperationException("A non-empty transition segment must produce a close shape.");
                closeShapes.Add(closeShape);
                result = true;
            }
            return result;
        }

        private List<LastCutEdgeLeadPoint>? CreateBevelSplitLeads(BevelCuttingType bevelType, CloseShapeTool drawObject, CloseShapeTool closeShapeTool_1, NewLeadPointInput newLeadPointInput_0, bool bool_0, bool bool_1)
        {
            bool isOuterShape = closeShapeTool_1.IsOuterShape;
            List<CloseShapeTool>? list = null;
            if (bevelType != BevelCuttingType.Side)
            {
                list = CAxisHelper.GetSplittedCloseShapesAccordingToCAxis(closeShapeTool_1.CloseShapeParam.DrawingObjects.CloneWithSameId(), OriginalSideCloseShape, bevelType, !isOuterShape, CuttingDirection, bool3: true);
                if (list == null)
                {
                    return null;
                }
            }
            else
            {
                List<CloseShapeTool> closeShapes = [closeShapeTool_1];
                list = closeShapes;
            }
            LastCutEdgeLeadPoint.SetLastCutCloseShapes([.. list]);
            if (!bool_1)
            {
                _ = list.RemoveAll(LastCutEdgeHelper.IsLastCutApplied);
            }
            List<LastCutEdgeLeadPoint> lastCutEdgeLeadPoints = [];
            foreach (CloseShapeTool item2 in list)
            {
                AddLeadShapes(bevelType, item2);
                NewLeadPointInput newLeadPointInput = new(item2, newLeadPointInput_0.TargetCamShape, newLeadPointInput_0.NestedShapesOrEmpty, newLeadPointInput_0.Validity, newLeadPointInput_0.WarnIntersectionAction, newLeadPointInput_0.Configuration)
                {
                    OriginalSideCloseShape = newLeadPointInput_0.OriginalSideCloseShape,
                    BevelType = bevelType
                };
                NewLeadPointInput newLeadPointInput_1 = newLeadPointInput;
                if (LeadPointFactory.CreateLastCutEdgeLead(newLeadPointInput_1, drawObject, bool_0) is LastCutEdgeLeadPoint item)
                {
                    lastCutEdgeLeadPoints.Add(item);
                    continue;
                }
                return null;
            }
            return lastCutEdgeLeadPoints;
        }

        private List<LastCutEdgeLeadPoint>? CreateBevelTransitSplitLeads(BevelCuttingType bevelType, CloseShapeTool sideCloseShape, CloseShapeTool closeShapeTool_1, NewLeadPointInput newLeadPointInput_0, bool bool_0, bool bool_1)
        {
            bool isOuterShape = closeShapeTool_1.IsOuterShape;
            bool flag = BevelShapeHelper.HasBevelParameters(closeShapeTool_1);
            List<CloseShapeTool>? list = null;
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
                List<CloseShapeTool> closeShapes = [closeShapeTool_1];
                list = closeShapes;
            }
            LastCutEdgeLeadPoint.SetLastCutCloseShapes([.. list]);
            if (!bool_1)
            {
                _ = list.RemoveAll(LastCutEdgeHelper.IsLastCutApplied);
            }
            List<LastCutEdgeLeadPoint> lastCutEdgeLeadPoints = [];
            foreach (CloseShapeTool item2 in list)
            {
                AddLeadShapes(bevelType, item2);
                NewLeadPointInput newLeadPointInput = new(item2, newLeadPointInput_0.TargetCamShape, newLeadPointInput_0.NestedShapesOrEmpty, newLeadPointInput_0.Validity, newLeadPointInput_0.WarnIntersectionAction, newLeadPointInput_0.Configuration)
                {
                    OriginalSideCloseShape = newLeadPointInput_0.OriginalSideCloseShape,
                    BevelType = bevelType
                };
                NewLeadPointInput newLeadPointInput_1 = newLeadPointInput;
                if (LeadPointFactory.CreateLastCutEdgeLead(newLeadPointInput_1, sideCloseShape, bool_0) is LastCutEdgeLeadPoint item)
                {
                    lastCutEdgeLeadPoints.Add(item);
                    continue;
                }
                return null;
            }
            return lastCutEdgeLeadPoints;
        }

        private List<LastCutEdgeLeadPoint>? CreateBevelMultiLastCutLeads(BevelCuttingType bevelType, CloseShapeTool sideCloseShape, CloseShapeTool closeShapeTool_1, NewLeadPointInput newLeadPointInput_0, bool hasMicroJoint, bool bool_1 = false)
        {
            List<CloseShapeTool> list = [closeShapeTool_1];
            List<CloseShapeTool> closeShapes = list;
            if (hasMicroJoint)
            {
                closeShapes = AdjustForMicroJoints(closeShapes);
            }
            LastCutEdgeLeadPoint.SetLastCutCloseShapes([.. closeShapes]);
            List<LastCutEdgeLeadPoint> lastCutEdgeLeadPoints = [];
            foreach (CloseShapeTool item2 in closeShapes)
            {
                AddLeadShapes(bevelType, item2);
                if (item2.OperationMode.Mode != CommonEnums.EOperationMode.MicroJoint)
                {
                    NewLeadPointInput newLeadPointInput = new(item2, newLeadPointInput_0.TargetCamShape, newLeadPointInput_0.NestedShapesOrEmpty, newLeadPointInput_0.Validity, newLeadPointInput_0.WarnIntersectionAction, newLeadPointInput_0.Configuration)
                    {
                        OriginalSideCloseShape = newLeadPointInput_0.OriginalSideCloseShape,
                        BevelType = bevelType
                    };
                    NewLeadPointInput newLeadPointInput_1 = newLeadPointInput;
                    if (LeadPointFactory.CreateLastCutEdgeLead(newLeadPointInput_1, sideCloseShape, bool_1) is not LastCutEdgeLeadPoint item)
                    {
                        return null;
                    }
                    lastCutEdgeLeadPoints.Add(item);
                }
            }
            return lastCutEdgeLeadPoints;
        }

        private static List<CloseShapeTool>? ArrangeLastCutShapes(BevelCuttingType bevelCuttingType, CloseShapeTool? closeShapeTool_0)
        {
            if (closeShapeTool_0 == null)
            {
                return null;
            }
            List<IDrawObject>? list = LastCutEdgeHelper.ArrangeShapesAsPerLastCut(closeShapeTool_0.CloseShapeParam.DrawingObjects, bool0: false);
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
                                if (!(flag2 = LoopHelper.DeleteLoopsManually(bevelCuttingType, closeShapeTool, item)))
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
                CloseShapeTool? closeShapeTool2 = CloseShapeTool.CreateCloseShapeFromShapes([.. list.Take(list.Count - 1)]);
                if (closeShapeTool2 == null)
                {
                    return null;
                }
                List<IDrawObject> drawObjects = [list.Last()];
                CloseShapeTool? closeShapeTool3 = CloseShapeTool.CreateCloseShapeFromShapes(drawObjects);
                if (closeShapeTool3 == null)
                {
                    return null;
                }
                IDrawObject drawObject = closeShapeTool3.CloseShapeParam.DrawingObjects.First();
                List<IDrawObject> drawingObjects = closeShapeTool2.CloseShapeParam.DrawingObjects;
                TrimGeneratedEnd(drawObject, drawingObjects, bool_0: false);
                TrimGeneratedEnd(drawObject, drawingObjects, bool_0: true);
                List<CloseShapeTool> list3 = [closeShapeTool2, closeShapeTool3];
                List<CloseShapeTool> list4 = list3;
                list4.ForEach(closeShapeTool4 =>
                {
                    closeShapeTool4.IsOuterShape = closeShapeTool_0.IsOuterShape;
                    closeShapeTool4.OperationMode = new OperationInfo(closeShapeTool_0.OperationMode.Mode);
                });
                return list4;
            }
            return null;
        }

        private static void TrimGeneratedEnd(IDrawObject idrawObject_0, List<IDrawObject> drawObjects, bool bool_0)
        {
            if (drawObjects.Count < 2)
            {
                return;
            }
            double connectionTolerance = CommonConstants.ConnectionTolerance;
            IDrawObject drawObject;
            IDrawObject drawObject2;
            if (bool_0)
            {
                drawObject = drawObjects.Last();
                drawObject2 = drawObjects[^2];
            }
            else
            {
                drawObject = drawObjects.First();
                drawObject2 = drawObjects[1];
            }
            if (!drawObject.ShapeParam.IsGeneratedObject())
            {
                return;
            }
            StartPointEndPointPair? endpoints = ShapeHelper.GetStartPointEndPointPair(drawObject);
            if (endpoints?.IsConnectedAtAnyEnd(ShapeHelper.GetStartPointEndPointPair(idrawObject_0), connectionTolerance) == true)
            {
                IDrawObject drawObject3 = drawObject2;
                if (bool_0 ? ManualLeadStrategyHelper.ExtendObjects(idrawObject_0, drawObject3) : ManualLeadStrategyHelper.ExtendObjects(drawObject3, idrawObject_0))
                {
                    _ = drawObjects.Remove(drawObject);
                }
            }
        }

        private static void ExtendNeighbourShapes(List<CloseShapeTool> closeShapes, List<IDrawObject> drawObjects)
        {
            if (drawObjects.Count == 0 ||
                ShapeHelper.GetStartPointEndPointPair(drawObjects[0]) is not { } startPointEndPointPair ||
                ShapeHelper.GetStartPointEndPointPair(drawObjects[^1]) is not { } startPointEndPointPair2)
            {
                return;
            }
            double connectionTolerance = CommonConstants.ConnectionTolerance;
            IDrawObject? drawObject = null;
            IDrawObject? firstDrawObject = null;
            for (int i = 0; i < closeShapes.Count; i++)
            {
                CloseShapeTool closeShapeTool = closeShapes[i];
                List<IDrawObject> drawingObjects = closeShapeTool.CloseShapeParam.DrawingObjects;
                if (drawingObjects.Count == 0 ||
                    ShapeHelper.GetStartPointEndPointPair(drawingObjects[0]) is not { } startPointEndPointPair3 ||
                    ShapeHelper.GetStartPointEndPointPair(drawingObjects[^1]) is not { } startPointEndPointPair4)
                {
                    continue;
                }
                IDrawObject drawObject3 = drawingObjects.First();
                IDrawObject drawObject4 = drawingObjects.Last();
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
                    firstDrawObject = drawObject4;
                }
                else if (startPointEndPointPair2.EndPoint.IsConnected(startPointEndPointPair4.StartPoint, connectionTolerance))
                {
                    firstDrawObject = drawObject4;
                }
                if (drawObject != null && firstDrawObject != null)
                {
                    break;
                }
            }
            if (drawObject != null && firstDrawObject != null)
            {
                _ = ManualLeadStrategyHelper.ExtendObjects(firstDrawObject, drawObject);
            }
        }

        private static bool IsGeneratedConnectionBetweenGroups(List<IDrawObject> firstDrawObjects, List<List<IDrawObject>> secondDrawObjects)
        {
            if (firstDrawObjects.Count != 0 && !firstDrawObjects.Any(drawObject2 => !drawObject2.ShapeParam.IsGeneratedObject()))
            {
                double connectionTolerance = CommonConstants.ConnectionTolerance;
                if (ShapeHelper.GetStartPointEndPointPair(firstDrawObjects[0]) is not { } startPointEndPointPair ||
                    ShapeHelper.GetStartPointEndPointPair(firstDrawObjects[^1]) is not { } startPointEndPointPair2)
                {
                    return false;
                }
                bool flag = firstDrawObjects.Count > 1;
                List<IDrawObject> list = [];
                IDrawObject? secondDrawObject = null;
                IDrawObject? firstDrawObject = null;
                foreach (List<IDrawObject> item in secondDrawObjects)
                {
                    if (item.Count == 0)
                    {
                        continue;
                    }
                    IDrawObject drawObject = item[0];
                    StartPointEndPointPair? startPointEndPointPair3 = ShapeHelper.GetStartPointEndPointPair(drawObject);
                    if (startPointEndPointPair.IsConnectedAtAnyEnd(startPointEndPointPair3, connectionTolerance))
                    {
                        list.Add(drawObject);
                        if (list.Count == 1)
                        {
                            secondDrawObject = drawObject;
                        }
                        else
                        {
                            firstDrawObject = drawObject;
                        }
                    }
                    else if (flag && startPointEndPointPair2.IsConnectedAtAnyEnd(startPointEndPointPair3, connectionTolerance))
                    {
                        list.Add(drawObject);
                        if (list.Count == 1)
                        {
                            secondDrawObject = drawObject;
                        }
                        else
                        {
                            firstDrawObject = drawObject;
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
                        StartPointEndPointPair? startPointEndPointPair4 = ShapeHelper.GetStartPointEndPointPair(drawObject);
                        if (startPointEndPointPair.IsConnectedAtAnyEnd(startPointEndPointPair4, connectionTolerance))
                        {
                            list.Add(drawObject);
                            if (list.Count == 1)
                            {
                                secondDrawObject = drawObject;
                            }
                            else
                            {
                                firstDrawObject = drawObject;
                            }
                        }
                        else if (flag && startPointEndPointPair2.IsConnectedAtAnyEnd(startPointEndPointPair4, connectionTolerance))
                        {
                            list.Add(drawObject);
                            if (list.Count == 1)
                            {
                                secondDrawObject = drawObject;
                            }
                            else
                            {
                                firstDrawObject = drawObject;
                            }
                            flag = false;
                        }
                    }
                }
                return list.Count == 2 && firstDrawObject is not null && secondDrawObject is not null
                    && !GetIntersectionPoint(firstDrawObject, secondDrawObject).IsNullOrEmpty();
            }
            return false;
        }

        private static UnitPoint GetIntersectionPoint(IDrawObject firstDrawObject, IDrawObject secondDrawObject)
        {
            if (firstDrawObject != null && secondDrawObject != null)
            {
                UnitPoint result = UnitPoint.Empty;
                if (firstDrawObject.ObjectType == CommonEnums.EShape.Line && secondDrawObject.ObjectType == CommonEnums.EShape.Line)
                {
                    if (firstDrawObject is not LineTool lineTool_ || secondDrawObject is not LineTool firstLine)
                    {
                        return result;
                    }
                    UnitPoint unitPoint = LineHelper.FindApparentIntersectPoint(firstLine, lineTool_, bool0: true, bool1: true);
                    if (unitPoint == UnitPoint.Empty)
                    {
                        return result;
                    }
                    result = unitPoint;
                }
                else if (firstDrawObject.ObjectType == CommonEnums.EShape.Line && secondDrawObject.ObjectType == CommonEnums.EShape.Curve)
                {
                    if (firstDrawObject is not LineTool lineTool_3)
                    {
                        return result;
                    }
                    CurveTool curveTool_ = (CurveTool)secondDrawObject;
                    UnitPoint unitPoint_ = UnitPoint.Empty;
                    UnitPoint unitPoint_2 = UnitPoint.Empty;
                    if (IntersectionHelper.CurveLineIntersection(curveTool_, lineTool_3, ref unitPoint_, ref unitPoint_2, bool0: false) == 0)
                    {
                        return result;
                    }
                    result = unitPoint_;
                }
                else if (firstDrawObject.ObjectType == CommonEnums.EShape.Curve && secondDrawObject.ObjectType == CommonEnums.EShape.Line)
                {
                    CurveTool curveTool_2 = (CurveTool)firstDrawObject;
                    if (secondDrawObject is not LineTool lineTool_4)
                    {
                        return result;
                    }
                    UnitPoint unitPoint_3 = UnitPoint.Empty;
                    UnitPoint unitPoint_4 = UnitPoint.Empty;
                    if (IntersectionHelper.CurveLineIntersection(curveTool_2, lineTool_4, ref unitPoint_3, ref unitPoint_4, bool0: true) == 0)
                    {
                        return result;
                    }
                    result = unitPoint_3;
                }
                else if (firstDrawObject.ObjectType == CommonEnums.EShape.Curve && secondDrawObject.ObjectType == CommonEnums.EShape.Curve)
                {
                    CurveTool curveTool = (CurveTool)firstDrawObject;
                    CurveTool curveTool2 = (CurveTool)secondDrawObject;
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
                            unitPoint2 = IntersectionHelper.ChooseCurveCurveIntersection(curveTool2, curveTool, unitPoint_5, unitPoint_6);
                        }
                    }
                    else
                    {
                        unitPoint2 = IntersectionHelper.ChooseCurveCurveIntersection(curveTool2, curveTool, unitPoint_5, unitPoint_6);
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

        private static List<CloseShapeTool>? ArrangeSplitLastCutShapes(BevelCuttingType bevelCuttingType, CloseShapeTool? closeShapeTool_0)
        {
            if (closeShapeTool_0 == null)
            {
                return null;
            }
            bool flag = LastCutEdgeHelper.IsLastCutApplied(closeShapeTool_0);
            List<IDrawObject>? list = [];
            list = (!flag) ? [.. closeShapeTool_0.CloseShapeParam.DrawingObjects] : LastCutEdgeHelper.ArrangeShapesAsPerLastCut(closeShapeTool_0.CloseShapeParam.DrawingObjects, bool0: false);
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
                                    if (!(flag3 = LoopHelper.DeleteLoopsManually(bevelCuttingType, closeShapeTool, item)))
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
                    CloseShapeTool? closeShapeTool2 = CloseShapeTool.CreateCloseShapeFromShapes([.. list.Take(list.Count - 1)]);
                    List<IDrawObject> drawObjects = [list.Last()];
                    CloseShapeTool? closeShapeTool3 = CloseShapeTool.CreateCloseShapeFromShapes(drawObjects);
                    if (closeShapeTool2 is null || closeShapeTool3 is null)
                    {
                        return null;
                    }
                    List<CloseShapeTool> list3 = [];
                    list3 = BevelShapeHelper.Smethod14(closeShapeTool2.CloseShapeParam.DrawingObjects);
                    if (list3 == null)
                    {
                        return null;
                    }
                    List<CloseShapeTool> list4 = [.. list3, closeShapeTool3];
                    list4.ForEach(closeShapeTool5 =>
                    {
                        closeShapeTool5.IsOuterShape = closeShapeTool_0.IsOuterShape;
                    });
                    return list4;
                }
                CloseShapeTool? closeShapeTool4 = CloseShapeTool.CreateCloseShapeFromShapes([.. list]);
                if (closeShapeTool4 == null)
                {
                    return null;
                }
                List<CloseShapeTool> list5 = BevelShapeHelper.Smethod14(closeShapeTool4.CloseShapeParam.DrawingObjects);
                if (list5 == null)
                {
                    return null;
                }
                List<CloseShapeTool> list6 = [.. list5];
                list6.ForEach(closeShapeTool5 =>
                {
                    closeShapeTool5.IsOuterShape = closeShapeTool_0.IsOuterShape;
                    closeShapeTool5.OperationMode = new OperationInfo(closeShapeTool_0.OperationMode.Mode);
                });
                return list6;
            }
            return null;
        }

        private static List<CloseShapeTool>? ArrangeMultipleLastCutShapes(BevelCuttingType bevelCuttingType, CloseShapeTool? closeShapeTool_0)
        {
            if (closeShapeTool_0 == null)
            {
                return null;
            }
            bool flag = LoopHelper.HasLoops(closeShapeTool_0);
            IReadOnlyList<IDrawObject>? multipleLastCutEdgeClickOrder = LastCutEdgeHelper.GetMultipleLastCutEdgeClickOrder(bevelCuttingType, MMultipleLastCutEdgeClickOrder);
            List<IDrawObject> list_ = [.. closeShapeTool_0.CloseShapeParam.DrawingObjects];
            if (flag)
            {
                List<IDrawObject>? list = GetLastCutObjectsWithLoops(bevelCuttingType, closeShapeTool_0);
                if (list != null)
                {
                    list_ = list;
                }
            }
            IReadOnlyList<List<List<IDrawObject>>>? list2 = LastCutEdgeHelper.ArrangeShapesAsPerMultipleLastCut(list_, multipleLastCutEdgeClickOrder);
            if (list2 != null && list2.Count != 0)
            {
                List<List<IDrawObject>> list3 = list2[0];
                List<List<IDrawObject>> secondDrawObjects = list2[1];
                List<CloseShapeTool> list5 = [];
                List<CloseShapeTool> list6 = [];
                List<CloseShapeTool> list7 = [];
                List<CloseShapeTool> list8 = [];
                int num = 0;
                while (true)
                {
                    if (num < list3.Count)
                    {
                        CloseShapeTool? closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes([.. list3[num]]);
                        if (closeShapeTool == null)
                        {
                            break;
                        }
                        closeShapeTool.IsOuterShape = closeShapeTool_0.IsOuterShape;
                        closeShapeTool.OperationMode = new OperationInfo(closeShapeTool_0.OperationMode.Mode);
                        if (IsGeneratedConnectionBetweenGroups(list3[num], secondDrawObjects))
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
                        if (num2 < secondDrawObjects.Count)
                        {
                            CloseShapeTool? closeShapeFromShapes = CloseShapeTool.CreateCloseShapeFromShapes([.. secondDrawObjects[num2]]);
                            if (closeShapeFromShapes == null)
                            {
                                break;
                            }
                            closeShapeFromShapes.IsOuterShape = closeShapeTool_0.IsOuterShape;
                            closeShapeFromShapes.OperationMode = new OperationInfo(closeShapeTool_0.OperationMode.Mode);
                            list5.Add(closeShapeFromShapes);
                            list7.Add(closeShapeFromShapes);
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
                                TrimGeneratedEnd(idrawObject_, drawingObjects, bool_0: false);
                                TrimGeneratedEnd(idrawObject_, drawingObjects, bool_0: true);
                                if (drawingObjects2.Count > 1)
                                {
                                    idrawObject_ = drawingObjects2.Last();
                                    TrimGeneratedEnd(idrawObject_, drawingObjects, bool_0: false);
                                    TrimGeneratedEnd(idrawObject_, drawingObjects, bool_0: true);
                                }
                            }
                        }
                        for (int j = 0; j < list8.Count; j++)
                        {
                            CloseShapeTool closeShapeTool4 = list8[j];
                            List<IDrawObject> drawingObjects3 = closeShapeTool4.CloseShapeParam.DrawingObjects;
                            ExtendNeighbourShapes(list7, drawingObjects3);
                        }
                        return list5;
                    }
                    return null;
                }
                return null;
            }
            return null;
        }

        private static List<IDrawObject>? GetLastCutObjectsWithLoops(BevelCuttingType bevelCuttingType, CloseShapeTool closeShape)
        {
            CloseShapeTool closeShapeTool = ShapeHelper.CloneCloseShapeWithSameId(closeShape, bool0: true);
            if (closeShapeTool == null)
            {
                return null;
            }
            List<IDrawObject> list = [.. closeShapeTool.CloseShapeParam.DrawingObjects.Where(drawObject => drawObject.ShapeParam.IsLastCut)];
            if (list != null && list.Count != 0)
            {
                List<List<IDrawObject>> loops = LoopHelper.GetLoops(closeShapeTool);
                if (loops != null && loops.Count != 0)
                {
                    foreach (List<IDrawObject> item in loops)
                    {
                        IDrawObject idrawObject_ = item.First();
                        IDrawObject secondDrawObject = item.Last();
                        foreach (IDrawObject firstDrawObject in list)
                        {
                            bool flag;
                            if (!(flag = ShapeHelper.IsObjectsConnected(firstDrawObject, idrawObject_)))
                            {
                                flag = ShapeHelper.IsObjectsConnected(firstDrawObject, secondDrawObject);
                            }
                            if (!flag)
                            {
                                continue;
                            }
                            if (!LoopHelper.DeleteLoopsManually(bevelCuttingType, closeShapeTool, item))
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

        private List<CloseShapeTool>? SplitByCAxis(List<IDrawObject> drawObjects, BevelCuttingType bevelCuttingType, bool bool_0, CommonEnums.ERotationDirection eRotationDirection)
        {
            bool isReversed = false;
            List<IDrawObject> cAxis = CAxisHelper.CalculateCAxis(drawObjects.CloneWithSameId(), bevelCuttingType, !bool_0, eRotationDirection, ref isReversed);
            if (isReversed)
            {
                CAxisHelper.SetCAxisStatus(bool2: false);
                CAxisHelper.SetInvalidCAxisWarningMessageStatus();
                CAxisHelper.SetInvalidShape(RequireCamShape());
                return null;
            }
            List<CloseShapeTool> list = GroupConnectedShapes(cAxis);
            list?.ForEach(closeShape =>
            {
                closeShape.IsOuterShape = !bool_0;
            });
            return list;
        }

        private static List<CloseShapeTool> GroupConnectedShapes(List<IDrawObject> list_0)
        {
            ArgumentNullException.ThrowIfNull(list_0);
            if (list_0.Count != 0)
            {
                if (list_0.Count == 1)
                {
                    CloseShapeTool item = CloseShapeTool.CreateCloseShapeFromShapes([.. list_0])
                        ?? throw new InvalidOperationException("A non-empty shape list must produce a close shape.");
                    List<CloseShapeTool> list = [item];
                    return list;
                }
                List<CloseShapeTool> closeShapes = [];
                List<List<IDrawObject>> list3 = [];
                List<IDrawObject> list4 = [];
                foreach (IDrawObject item4 in list_0)
                {
                    if (item4.OperationMode.Mode != CommonEnums.EOperationMode.OpenShape)
                    {
                        list4.Add(item4);
                    }
                    else if (list4.Count > 0)
                    {
                        list3.Add([.. list4]);
                        list4.Clear();
                    }
                }
                if (list4.Count > 0)
                {
                    list3.Add([.. list4]);
                    list4.Clear();
                }
                IDrawObject? openShape = list_0.FirstOrDefault(drawObject2 => drawObject2.OperationMode.Mode == CommonEnums.EOperationMode.OpenShape);
                IDrawObject? idrawObject_0 = openShape is null ? null : ShapeHelper.GetPreviousNonLoopShape(openShape, list_0);
                if (openShape is not null && idrawObject_0 != null)
                {
                    List<IDrawObject>? matchingGroup = list3.FirstOrDefault(source => source.Any(drawObject2 => drawObject2.Id == idrawObject_0.Id || drawObject2.FamilyId == idrawObject_0.FamilyId));
                    int num = matchingGroup is null ? -1 : list3.IndexOf(matchingGroup);
                    if (num != -1)
                    {
                        openShape.ShapeParam.IsLastCut = true;
                        num++;
                        if (num >= list3.Count)
                        {
                            list3.Add([openShape]);
                        }
                        else
                        {
                            list3.Insert(num, [openShape]);
                        }
                    }
                }
                List<IDrawObject> item2 = list3.First();
                _ = list3.Remove(item2);
                list3.Add(item2);
                {
                    foreach (List<IDrawObject> item5 in list3)
                    {
                        CloseShapeTool closeShape = CloseShapeTool.CreateCloseShapeFromShapes([.. item5])
                            ?? throw new InvalidOperationException("A connected shape group must not be empty.");
                        closeShapes.Add(closeShape);
                    }
                    return closeShapes;
                }
            }
            return [];
        }

        private static List<CloseShapeTool> AdjustForMicroJoints(List<CloseShapeTool> closeShapes)
        {
            ArgumentNullException.ThrowIfNull(closeShapes);
            if (closeShapes.Count != 0)
            {
                for (int i = 0; i < closeShapes.Count; i++)
                {
                    CloseShapeTool closeShapeTool = closeShapes[i];
                    if (closeShapeTool.OperationMode.Mode == CommonEnums.EOperationMode.MicroJoint || !MicroJointHelper.HasMicroJoint(closeShapeTool))
                    {
                        continue;
                    }
                    List<IDrawObject> drawObjects = [.. closeShapeTool.CloseShapeParam.DrawingObjects.Where(idrawObject_0 => idrawObject_0.OperationMode.Mode == CommonEnums.EOperationMode.MicroJoint)];
                    List<CloseShapeTool>? list = MicroJointHelper.Smethod12(closeShapeTool);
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
                                    if (closeShapeTool2.OperationMode.Mode == CommonEnums.EOperationMode.MicroJoint)
                                    {
                                        continue;
                                    }
                                    IDrawObject? drawObject = null;
                                    drawObject = (!flag) ? closeShapeTool2.CloseShapeParam.DrawingObjects.FirstOrDefault() : closeShapeTool2.CloseShapeParam.DrawingObjects.LastOrDefault();
                                    if (drawObject == null)
                                    {
                                        continue;
                                    }
                                    List<IDrawObject> connectedChain = ShapeHelper.GetConnectedChain(drawObject, bool_, bool_2, drawObjects, CommonConstants.MeetTolerance);
                                    if (connectedChain != null && connectedChain.Count != 0)
                                    {
                                        CloseShapeTool closeShapeTool3 = CloseShapeTool.CreateCloseShapeFromShapes(connectedChain)
                                            ?? throw new LeadPointFailedException();
                                        closeShapeTool3.IsOuterShape = closeShapeTool.IsOuterShape;
                                        closeShapeTool3.OperationMode.Mode = CommonEnums.EOperationMode.MicroJoint;
                                        int num4 = num3 + 1;
                                        if (num4 >= list.Count)
                                        {
                                            list.Add(closeShapeTool3);
                                        }
                                        else
                                        {
                                            list.Insert(num4, closeShapeTool3);
                                        }
                                        connectedChain.ForEach(idrawObject_0 =>
                                        {
                                            _ = drawObjects.Remove(idrawObject_0);
                                        });
                                        if (drawObjects == null || drawObjects.Count == 0)
                                        {
                                            break;
                                        }
                                    }
                                }
                                if (drawObjects == null || drawObjects.Count == 0)
                                {
                                    break;
                                }
                            }
                            if (drawObjects == null || drawObjects.Count == 0)
                            {
                                break;
                            }
                        }
                        _ = closeShapes.Remove(closeShapeTool);
                        closeShapes.InsertRange(i, list);
                    }
                    else if (drawObjects.Count == closeShapeTool.CloseShapeParam.DrawingObjects.Count)
                    {
                        closeShapeTool.OperationMode.Mode = CommonEnums.EOperationMode.MicroJoint;
                    }
                }
                return closeShapes;
            }
            return closeShapes;
        }

        private static bool TryValidateLeads(LastCutCloseShapeLeadPoint? lastCutCloseShapeLeadPoint, NewLeadPointInput newLeadPointInput, bool bool_0)
        {
            if (lastCutCloseShapeLeadPoint == null)
            {
                return false;
            }
            if (lastCutCloseShapeLeadPoint.LastCutEdgeLeadPoints != null && lastCutCloseShapeLeadPoint.LastCutEdgeLeadPoints.Count != 0)
            {
                foreach (LastCutEdgeLeadPoint lastCutEdgeLeadPoint in lastCutCloseShapeLeadPoint.LastCutEdgeLeadPoints)
                {
                    bool flag = !lastCutCloseShapeLeadPoint.RequireOriginalSideCloseShape().IsOuterShape;
                    if (lastCutEdgeLeadPoint.Type == BevelCuttingType.Side || !bool_0)
                    {
                        CloseShapeTool? closeShapeTool = LastCutEdgeHelper.Smethod_0(lastCutCloseShapeLeadPoint, lastCutEdgeLeadPoint.Type);
                        if (closeShapeTool is null)
                        {
                            return false;
                        }
                        closeShapeTool.IsOuterShape = !flag;
                        LeadPoint leadPoint_ = lastCutEdgeLeadPoint;
                        return TryFitLead(closeShapeTool, ref leadPoint_, flag) && !LeadValidationHelper.CheckLeadPointCamShapeIntersection(lastCutEdgeLeadPoint, newLeadPointInput.NestedShapesOrEmpty);
                    }
                }
                return true;
            }
            return false;
        }

        private static bool TryFitLead(CloseShapeTool closeShape, ref LeadPoint leadPoint, bool bool_0)
        {
            _ = Configuration.GetConfiguration().DefaultLeadSettings;
            bool flag = leadPoint.LeadOutLength > 0.0;
            bool flag2 = leadPoint.LeadInLength > 0.0;
            bool flag3 = leadPoint.LeadOutLength > 0.0;
            bool flag4 = leadPoint.LeadInLength > 0.0;
            bool flag5;
            if (bool_0)
            {
                if (flag2)
                {
                    if (!(flag5 = closeShape.IsLeadPointValid(leadPoint.LeadInPoint, leadPoint.IsOuterLead)))
                    {
                        return false;
                    }
                }
                else
                {
                    flag5 = true;
                }
                if (flag5 && flag && !(flag5 = closeShape.IsLeadPointValid(leadPoint.LeadOutPoint, leadPoint.IsOuterLead)))
                {
                    return false;
                }
            }
            else
            {
                if (flag4)
                {
                    if (!(flag5 = closeShape.IsLeadPointValid(leadPoint.LeadInPoint, leadPoint.IsOuterLead)))
                    {
                        return false;
                    }
                }
                else
                {
                    flag5 = true;
                }
                if (flag5 && flag3 && !(flag5 = closeShape.IsLeadPointValid(leadPoint.LeadOutPoint, leadPoint.IsOuterLead)))
                {
                    return false;
                }
            }
            return flag5 && !LeadValidationHelper.CheckLeadPointCloseShapeIntersection(leadPoint, (CloseShapeTool)closeShape.Clone());
        }

        public static void SetCloseShapeEligibility(bool mIsSideCloseShapeEligible, bool mIsTopCloseShapeEligible, bool mIsBottomCloseShapeEligible)
        {
            MIsSideCloseShapeEligible = mIsSideCloseShapeEligible;
            MIsTopCloseShapeEligible = mIsTopCloseShapeEligible;
            MIsBottomCloseShapeEligible = mIsBottomCloseShapeEligible;
        }

        public static void SetMultipleLastCutEdgeClickOrder(MultipleLastCutEdgeClickOrder multipleLastCutEdgeClickOrder0)
        {
            MMultipleLastCutEdgeClickOrder = multipleLastCutEdgeClickOrder0;
        }

        private void ArrangeForBevel(BevelCuttingType bevelCuttingType, CloseShapeTool? closeShape, CommonEnums.EArc3PDirection eArc3PDirection_0, bool bool_0 = false)
        {
            if (closeShape != null)
            {
                if (bool_0 && bevelCuttingType != BevelCuttingType.Side)
                {
                    bool_0 = !BevelShapeHelper.CanBevelEdgesMakeCloseShapeBasedOnObjectsConnection(OriginalSideCloseShape, bevelCuttingType);
                }
                List<IDrawObject> list = bool_0 ? ShapeHelper.ArrangeShapesInOrderAsPerReference(OriginalSideCloseShape, closeShape.CloseShapeParam.DrawingObjects) : ShapeHelper.ArrangeShapesInContinuousOrder(closeShape.CloseShapeParam.DrawingObjects, eArc3PDirection_0, bool0: true);
                closeShape.CloseShapeParam.DrawingObjects.Clear();
                closeShape.CloseShapeParam.DrawingObjects.AddRange(list);
            }
        }

        private void MergeLeadShapeGroups()
        {
            TopLeadPointsObjectsCollection = LeadHelper.MergeShapeGroups(TopLeadPointsObjectsCollection);
            SideLeadPointsObjectsCollection = LeadHelper.MergeShapeGroups(SideLeadPointsObjectsCollection);
            BottomLeadPointsObjectsCollection = LeadHelper.MergeShapeGroups(BottomLeadPointsObjectsCollection);
        }

        private void AddLeadShapes(BevelCuttingType bevelCuttingType, CloseShapeTool closeShape)
        {
            List<IDrawObject> list_ = [.. closeShape.CloseShapeParam.DrawingObjects];
            switch (bevelCuttingType)
            {
                case BevelCuttingType.Side:
                    AddShapeGroup(SideLeadPointsObjectsCollection, list_);
                    break;
                case BevelCuttingType.Top:
                    AddShapeGroup(TopLeadPointsObjectsCollection, list_);
                    break;
                case BevelCuttingType.Bottom:
                    AddShapeGroup(BottomLeadPointsObjectsCollection, list_);
                    break;
                default:
                    break;
            }
        }

        private static void AddShapeGroup(List<List<IDrawObject>> firstDrawObjects, List<IDrawObject> secondDrawObjects)
        {
            firstDrawObjects.Add(secondDrawObjects);
        }

        protected override LeadPoint CloneMember()
        {
            LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint = new(this)
            {
                OriginalSideCloseShape = OriginalSideCloseShape
            };
            if (OriginalTopCloseShape != null)
            {
                lastCutCloseShapeLeadPoint.OriginalTopCloseShape = lastCutCloseShapeLeadPoint.RequireOriginalSideCloseShape().TopBevelCloseShape;
            }
            if (OriginalBottomCloseShape != null)
            {
                lastCutCloseShapeLeadPoint.OriginalBottomCloseShape = lastCutCloseShapeLeadPoint.RequireOriginalSideCloseShape().BottomBevelCloseShape;
            }
            LastCutEdgeLeadPoints.ForEach(lastCutEdgeLeadPoint =>
            {
                if (lastCutEdgeLeadPoint != null)
                {
                    if (lastCutEdgeLeadPoint.Clone() is LastCutEdgeLeadPoint clonedLeadPoint)
                    {
                        lastCutCloseShapeLeadPoint.LastCutEdgeLeadPoints.Add(clonedLeadPoint);
                    }
                }
            });
            if (lastCutCloseShapeLeadPoint.TopLeadPointsObjectsCollection != null)
            {
                TopLeadPointsObjectsCollection.ForEach(list_0 =>
                {
                    lastCutCloseShapeLeadPoint.TopLeadPointsObjectsCollection.Add(list_0.CloneWithSameId());
                });
            }
            if (lastCutCloseShapeLeadPoint.SideLeadPointsObjectsCollection != null)
            {
                SideLeadPointsObjectsCollection.ForEach(list_0 =>
                {
                    lastCutCloseShapeLeadPoint.SideLeadPointsObjectsCollection.Add(list_0.CloneWithSameId());
                });
            }
            if (lastCutCloseShapeLeadPoint.BottomLeadPointsObjectsCollection != null)
            {
                BottomLeadPointsObjectsCollection.ForEach(list_0 =>
                {
                    lastCutCloseShapeLeadPoint.BottomLeadPointsObjectsCollection.Add(list_0.CloneWithSameId());
                });
            }
            return lastCutCloseShapeLeadPoint;
        }

        public override IEnumerable<Tuple<IDrawObject, CommonEnums.EDrawingColorType>> GetLeadPointIDrawObjs()
        {
            LeadPoint? leadPoint = null;
            foreach (LastCutEdgeLeadPoint lastCutEdgeLeadPoint in LastCutEdgeLeadPoints)
            {
                if (leadPoint != null)
                {
                    LineTool line = LineTool.GetLine(new LineParameter(leadPoint.LeadOutPoint, lastCutEdgeLeadPoint.LeadInPoint));
                    yield return new Tuple<IDrawObject, CommonEnums.EDrawingColorType>(line, CommonEnums.EDrawingColorType.ToolPathColor);
                }
                foreach (Tuple<IDrawObject, CommonEnums.EDrawingColorType> leadPointIDrawObj in lastCutEdgeLeadPoint.GetLeadPointIDrawObjs())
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

        public override bool Mirror(double axisForFlip, CommonEnums.EFlipType flipType)
        {
            LiPointOnShape = GetMirroredPoint(LiPointOnShape, axisForFlip, flipType);
            LoPointOnShape = GetMirroredPoint(LoPointOnShape, axisForFlip, flipType);
            (LoPointOnShape, LiPointOnShape) = (LiPointOnShape, LoPointOnShape);
            foreach (LastCutEdgeLeadPoint lastCutEdgeLeadPoint in LastCutEdgeLeadPoints)
            {
                if (!lastCutEdgeLeadPoint.Mirror(axisForFlip, flipType))
                {
                    return false;
                }
            }
            return base.Mirror(axisForFlip, flipType);
        }

        /// <summary>Creates the lead of a mirrored or rotated contour.</summary>
        public static LeadPoint? CreateTransformedLastCutLead(CAMShapeTool camshapeTool0, CloseShapeTool firstCloseShape, CloseShapeTool secondCloseShape, Configuration configuration0, bool bool0, List<CAMShapeTool> camShapes, LastCutCloseShapeLeadPoint? lastCutCloseShapeLeadPoint0 = null)
        {
            LeadPointValidityInput leadPointValidityInput_ = LeadPointValidityInput.EnableValidationConditions();
            NewLeadPointInput newLeadPointInput = new(secondCloseShape, camshapeTool0, camShapes, leadPointValidityInput_, null, configuration0)
            {
                BevelType = BevelCuttingType.Side,
                OriginalSideCloseShape = firstCloseShape,
                IsAllowedToValidate = true
            };
            newLeadPointInput.Validity.IsCheckIntersectionWithOtherShapes = !bool0;
            try
            {
                MOldLeadPoint = lastCutCloseShapeLeadPoint0;
                LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint = new(newLeadPointInput, bool0);
                MOldLeadPoint = null;
                lastCutCloseShapeLeadPoint.OriginalDrawObject = firstCloseShape;
                return lastCutCloseShapeLeadPoint;
            }
            catch (LeadPointFailedException)
            {
                if (!CAxisHelper.GetCAxisStatus())
                {
                    CAxisHelper.SetInvalidCAxisWarningMessageStatus();
                    CAxisHelper.SetInvalidShape(camshapeTool0);
                }
                MOldLeadPoint = null;
                return null;
            }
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
            if (Clone() is not LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint)
            {
                throw new LeadPointFailedException();
            }
            LastCutEdgeLeadPoint leadPoint_ = lastCutCloseShapeLeadPoint.LastCutEdgeLeadPoints[childLeadPointIndex];
            if (deleteLeadIn)
            {
                if (LastCutEdgeLeadPoints.Count > 1)
                {
                    List<LeadPoint> list = [.. lastCutCloseShapeLeadPoint.LastCutEdgeLeadPoints.Cast<LeadPoint>()];
                    if (DeleteLeadInLeadOutHelper.DeleteLeadIn(list, leadPoint_))
                    {
                        lastCutCloseShapeLeadPoint.LastCutEdgeLeadPoints = [.. list.Cast<LastCutEdgeLeadPoint>()];
                        LeadHelper.ReplaceLeadPointWithUndo(camCanvas, toolPath, this, lastCutCloseShapeLeadPoint, int_);
                    }
                }
                else
                {
                    _ = DeleteLeadInLeadOutHelper.DeleteLeadIn(toolPath, this);
                }
            }
            else if (DeleteLeadInLeadOutHelper.DeleteLeadOut(leadPoint_))
            {
                LeadHelper.ReplaceLeadPointWithUndo(camCanvas, toolPath, this, lastCutCloseShapeLeadPoint, int_);
            }
        }

        public override List<LeadPoint> Export()
        {
            return [.. LastCutEdgeLeadPoints.Cast<LeadPoint>()];
        }

        public override List<IDrawObject> GetLeadPointDrawingObjectsToDraw(BevelCuttingType bevelType)
        {
            List<List<IDrawObject>> list_ = [.. SideLeadPointsObjectsCollection];
            if (bevelType == BevelCuttingType.Top)
            {
                list_ = [.. TopLeadPointsObjectsCollection];
            }
            else if (bevelType == BevelCuttingType.Bottom)
            {
                list_ = [.. BottomLeadPointsObjectsCollection];
            }
            List<LeadPoint> leadPoints = [.. LastCutEdgeLeadPoints.Where(lastCutEdgeLeadPoint => lastCutEdgeLeadPoint.Type == bevelType).OfType<LeadPoint>()];
            return CollectLeadObjects(list_, leadPoints);
        }

        private static List<IDrawObject> CollectLeadObjects(List<List<IDrawObject>>? secondDrawObjects, List<LeadPoint> leadPoints)
        {
            List<IDrawObject> list_2 = [];
            if (secondDrawObjects != null && secondDrawObjects.Count != 0)
            {
                if (secondDrawObjects.Count == leadPoints.Count)
                {
                    int num = leadPoints.Sum(leadPoint_0 => leadPoint_0.DrawObjects.Count);
                    int num2 = secondDrawObjects.Sum(list3 => list3.Count);
                    if (num != num2)
                    {
                        List<List<IDrawObject>> firstDrawObjects = [];
                        leadPoints.ForEach(leadPoint_0 =>
                        {
                            firstDrawObjects.Add([.. leadPoint_0.DrawObjects]);
                        });
                        secondDrawObjects = LeadHelper.SimplifyShapeGroups(firstDrawObjects, secondDrawObjects);
                        if (secondDrawObjects == null || secondDrawObjects.Count == 0)
                        {
                            return list_2;
                        }
                    }
                    secondDrawObjects.ForEach(source =>
                    {
                        list_2.AddRange([.. source]);
                    });
                    return list_2;
                }
                List<List<IDrawObject>> list = [.. secondDrawObjects];
                for (int index = 0; index < list.Count; index++)
                {
                    List<IDrawObject> list2 = list[index];
                    if (list2 != null && list2.Count != 0)
                    {
                        IDrawObject? drawObject = list2.FirstOrDefault(idrawObject_0 => idrawObject_0.OperationMode.Mode == CommonEnums.EOperationMode.Cutting);
                        drawObject ??= list2.FirstOrDefault();
                        LeadPoint? leadPoint = LeadHelper.FindLeadPointOfShape(drawObject, leadPoints);
                        if (leadPoint != null)
                        {
                            list_2.AddRange([.. leadPoint.DrawObjects]);
                            _ = leadPoints.Remove(leadPoint);
                        }
                        else
                        {
                            list_2.AddRange(list2);
                        }
                        list.RemoveAt(index);
                        index--;
                    }
                }
                return list_2;
            }
            leadPoints.ForEach(leadPoint_0 =>
            {
                list_2.AddRange([.. leadPoint_0.DrawObjects]);
            });
            return list_2;
        }

        protected override CloseShapeTool? GetSideCloseShape()
        {
            return OriginalSideCloseShape;
        }

    }
}
