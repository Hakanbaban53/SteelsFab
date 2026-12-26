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

        public LastCutCloseShapeLeadPoint(LeadPoint leadPoint)
            : base(leadPoint)
        {
            LastCutEdgeLeadPoints = [];
            TopLeadPointsObjectsCollection = [];
            SideLeadPointsObjectsCollection = [];
            BottomLeadPointsObjectsCollection = [];
        }

        public LastCutCloseShapeLeadPoint(LeadSettings leadSettings, bool isInner)
            : base(leadSettings, isInner)
        {
            LastCutEdgeLeadPoints = [];
            TopLeadPointsObjectsCollection = [];
            SideLeadPointsObjectsCollection = [];
            BottomLeadPointsObjectsCollection = [];
            IsLiloPointOnShapeDifferent = false;
            IsOuterLead = !isInner;
            OperationMode = CommonEnums.EOperationMode.Cutting;
            CuttingDirection = isInner ? CommonEnums.ERotationDirection.CCW : CommonEnums.ERotationDirection.CW;
        }

        public LastCutCloseShapeLeadPoint(NewLeadPointInput newLeadPointInput, bool isInner)
            : this((newLeadPointInput ?? throw new ArgumentNullException(nameof(newLeadPointInput))).GetLeadSettings(), isInner)
        {
            CloseShapeTool originalSideCloseShape = newLeadPointInput.RequireOriginalSideCloseShape();
            OriginalSideCloseShape = originalSideCloseShape;
            OriginalTopCloseShape = originalSideCloseShape.TopBevelCloseShape;
            OriginalBottomCloseShape = originalSideCloseShape.BottomBevelCloseShape;
            CAMShapeTool targetCamShape = newLeadPointInput.RequireTargetCamShape();
            CloseShapeTool closeShapeTool = newLeadPointInput.RequireTargetCloseShape();
            bool isAllowedToValidate = newLeadPointInput.IsAllowedToValidate;
            IsOuterLead = !isInner;
            Type = newLeadPointInput.BevelType;
            CamShape = targetCamShape;
            DrawObjects = closeShapeTool.CloseShapeParam.DrawingObjects.CloneWithSameId();
            OriginalDrawObject = closeShapeTool;
            newLeadPointInput.IsValid = TryBuildLastCutLeads(this, newLeadPointInput, isInner);
            newLeadPointInput.IsAllowedToValidate = isAllowedToValidate;
            if (!newLeadPointInput.IsValid.Value)
            {
                throw new LeadPointFailedException();
            }
        }

        private LastCutEdgeLeadPoint? CreateTransitionLead(BevelCuttingType bevelType, CloseShapeTool firstCloseShape, CloseShapeTool secondCloseShape, NewLeadPointInput secondNewLeadPointInput, bool isNonTransitBevelEdgesCase = false)
        {
            if (bevelType != BevelCuttingType.Side)
            {
                bool isReversed = false;
                List<IDrawObject> collection = CAxisHelper.CalculateCAxis(secondCloseShape.CloseShapeParam.DrawingObjects.CloneWithSameId(), bevelType, firstCloseShape.IsOuterShape, CuttingDirection, ref isReversed, hasPartialBevel: true);
                if (isReversed)
                {
                    CAxisHelper.SetCAxisStatus(isEnabled: false);
                    CAxisHelper.SetInvalidCAxisWarningMessageStatus();
                    CAxisHelper.SetInvalidShape(RequireCamShape());
                    return null;
                }
                secondCloseShape.CloseShapeParam.DrawingObjects.Clear();
                secondCloseShape.CloseShapeParam.DrawingObjects.AddRange(collection);
            }
            AddLeadShapes(bevelType, secondCloseShape);
            NewLeadPointInput newLeadPointInput = new(secondCloseShape, secondNewLeadPointInput.TargetCamShape, secondNewLeadPointInput.NestedShapesOrEmpty, secondNewLeadPointInput.Validity, secondNewLeadPointInput.WarnIntersectionAction, secondNewLeadPointInput.Configuration)
            {
                OriginalSideCloseShape = secondNewLeadPointInput.OriginalSideCloseShape,
                BevelType = bevelType
            };
            NewLeadPointInput otherNewLeadPointInput = newLeadPointInput;
            return LeadPointFactory.CreateLastCutEdgeLead(otherNewLeadPointInput, firstCloseShape, isNonTransitBevelEdgesCase) as LastCutEdgeLeadPoint;
        }

        private List<LastCutEdgeLeadPoint>? CreateTransitionLeads(BevelCuttingType bevelType, CloseShapeTool contour, List<CloseShapeTool> closeShapes, NewLeadPointInput secondNewLeadPointInput, bool isNonTransitBevelEdgesCase = false)
        {
            bool isOuterShape = closeShapes.First().IsOuterShape;
            List<IDrawObject> list = [];
            foreach (CloseShapeTool closeShape in closeShapes)
            {
                list.AddRange(closeShape.CloseShapeParam.DrawingObjects.CloneWithSameId());
            }
            IDrawObject? drawObject = list.FirstOrDefault(otherDrawObject => otherDrawObject.ShapeParam.IsLastCut);
            if (drawObject != null)
            {
                drawObject.OperationMode.Mode = CommonEnums.EOperationMode.OpenShape;
            }
            List<CloseShapeTool>? otherCloseShapes = SplitByCAxis(list, bevelType, !isOuterShape, CuttingDirection);
            if (otherCloseShapes == null)
            {
                return null;
            }
            CloseShapeTool? closeShapeTool = closeShapes.FirstOrDefault(LastCutEdgeHelper.IsLastCutApplied);
            if (closeShapeTool != null)
            {
                for (int num = 0; num < otherCloseShapes.Count; num++)
                {
                    if (LastCutEdgeHelper.IsLastCutApplied(otherCloseShapes[num]))
                    {
                        otherCloseShapes[num] = closeShapeTool;
                        break;
                    }
                }
            }
            LastCutEdgeLeadPoint.SetLastCutCloseShapes([.. otherCloseShapes]);
            _ = otherCloseShapes.RemoveAll(LastCutEdgeHelper.IsLastCutApplied);
            List<LastCutEdgeLeadPoint> lastCutEdgeLeadPoints = [];
            foreach (CloseShapeTool otherCloseShape in otherCloseShapes)
            {
                AddLeadShapes(bevelType, otherCloseShape);
                NewLeadPointInput newLeadPointInput = new(otherCloseShape, secondNewLeadPointInput.TargetCamShape, secondNewLeadPointInput.NestedShapesOrEmpty, secondNewLeadPointInput.Validity, secondNewLeadPointInput.WarnIntersectionAction, secondNewLeadPointInput.Configuration)
                {
                    OriginalSideCloseShape = secondNewLeadPointInput.OriginalSideCloseShape,
                    BevelType = bevelType
                };
                NewLeadPointInput otherNewLeadPointInput = newLeadPointInput;
                if (LeadPointFactory.CreateLastCutEdgeLead(otherNewLeadPointInput, contour, isNonTransitBevelEdgesCase) is LastCutEdgeLeadPoint item)
                {
                    lastCutEdgeLeadPoints.Add(item);
                    continue;
                }
                return null;
            }
            return lastCutEdgeLeadPoints;
        }

        private List<LastCutEdgeLeadPoint>? CreateSplitLeads(BevelCuttingType bevelType, CloseShapeTool drawObject, CloseShapeTool closeShape, NewLeadPointInput secondNewLeadPointInput, bool isNonTransitBevelEdgesCase)
        {
            bool isOuterShape = closeShape.IsOuterShape;
            List<CloseShapeTool>? splittedCloseShapesAccordingToCAxis = CAxisHelper.GetSplittedCloseShapesAccordingToCAxis(closeShape.CloseShapeParam.DrawingObjects.CloneWithSameId(), OriginalSideCloseShape, bevelType, !isOuterShape, CuttingDirection);
            if (splittedCloseShapesAccordingToCAxis == null)
            {
                return null;
            }
            LastCutEdgeLeadPoint.SetLastCutCloseShapes([.. splittedCloseShapesAccordingToCAxis]);
            _ = splittedCloseShapesAccordingToCAxis.RemoveAll(LastCutEdgeHelper.IsLastCutApplied);
            List<LastCutEdgeLeadPoint> list = [];
            foreach (CloseShapeTool otherCloseShape in splittedCloseShapesAccordingToCAxis)
            {
                AddLeadShapes(bevelType, otherCloseShape);
                NewLeadPointInput newLeadPointInput = new(otherCloseShape, secondNewLeadPointInput.TargetCamShape, secondNewLeadPointInput.NestedShapesOrEmpty, secondNewLeadPointInput.Validity, secondNewLeadPointInput.WarnIntersectionAction, secondNewLeadPointInput.Configuration)
                {
                    OriginalSideCloseShape = secondNewLeadPointInput.OriginalSideCloseShape,
                    BevelType = bevelType
                };
                NewLeadPointInput otherNewLeadPointInput = newLeadPointInput;
                if (LeadPointFactory.CreateLastCutEdgeLead(otherNewLeadPointInput, drawObject, isNonTransitBevelEdgesCase) is LastCutEdgeLeadPoint item)
                {
                    list.Add(item);
                    continue;
                }
                return null;
            }
            return list;
        }

        private LastCutEdgeLeadPoint? CreateSingleBevelLead(BevelCuttingType bevelType, CloseShapeTool firstCloseShape, CloseShapeTool secondCloseShape, NewLeadPointInput secondNewLeadPointInput)
        {
            BevelCuttingType transitType = GetTransitType(secondCloseShape.CloseShapeParam.DrawingObjects.First());
            if (transitType != BevelCuttingType.Side)
            {
                bool isReversed = false;
                List<IDrawObject> collection = CAxisHelper.CalculateCAxis(secondCloseShape.CloseShapeParam.DrawingObjects.CloneWithSameId(), transitType, firstCloseShape.IsOuterShape, CuttingDirection, ref isReversed, hasPartialBevel: true);
                if (isReversed)
                {
                    CAxisHelper.SetCAxisStatus(isEnabled: false);
                    CAxisHelper.SetInvalidCAxisWarningMessageStatus();
                    CAxisHelper.SetInvalidShape(RequireCamShape());
                    return null;
                }
                secondCloseShape.CloseShapeParam.DrawingObjects.Clear();
                secondCloseShape.CloseShapeParam.DrawingObjects.AddRange(collection);
            }
            AddLeadShapes(bevelType, secondCloseShape);
            NewLeadPointInput newLeadPointInput = new(secondCloseShape, secondNewLeadPointInput.TargetCamShape, secondNewLeadPointInput.NestedShapesOrEmpty, secondNewLeadPointInput.Validity, secondNewLeadPointInput.WarnIntersectionAction, secondNewLeadPointInput.Configuration)
            {
                OriginalSideCloseShape = secondNewLeadPointInput.OriginalSideCloseShape,
                BevelType = bevelType
            };
            NewLeadPointInput otherNewLeadPointInput = newLeadPointInput;
            return LeadPointFactory.CreateLastCutEdgeLead(otherNewLeadPointInput, firstCloseShape) as LastCutEdgeLeadPoint;
        }

        private List<LastCutEdgeLeadPoint>? CreateMultiLastCutLeads(BevelCuttingType bevelType, CloseShapeTool sideCloseShape, List<CloseShapeTool> closeShapes, NewLeadPointInput secondNewLeadPointInput, bool hasMicroJoint)
        {
            bool isOuterShape = closeShapes.First().IsOuterShape;
            List<IDrawObject> list = [];
            foreach (CloseShapeTool closeShape in closeShapes)
            {
                list.AddRange(closeShape.CloseShapeParam.DrawingObjects.CloneWithSameId());
            }
            IDrawObject? drawObject = list.FirstOrDefault(otherDrawObject => otherDrawObject.ShapeParam.IsLastCut);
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
            List<CloseShapeTool> otherCloseShapes = GroupConnectedShapes(drawObjects);
            if (otherCloseShapes == null)
            {
                return null;
            }
            otherCloseShapes.ForEach(otherCloseShapeTool =>
            {
                otherCloseShapeTool.IsOuterShape = isOuterShape;
            });
            CloseShapeTool? closeShapeTool = closeShapes.FirstOrDefault(LastCutEdgeHelper.IsLastCutApplied);
            if (closeShapeTool != null)
            {
                for (int num = 0; num < otherCloseShapes.Count; num++)
                {
                    if (LastCutEdgeHelper.IsLastCutApplied(otherCloseShapes[num]))
                    {
                        otherCloseShapes[num] = closeShapeTool;
                        break;
                    }
                }
            }
            if (hasMicroJoint)
            {
                otherCloseShapes = AdjustForMicroJoints(otherCloseShapes);
            }
            LastCutEdgeLeadPoint.SetLastCutCloseShapes([.. otherCloseShapes]);
            _ = otherCloseShapes.RemoveAll(LastCutEdgeHelper.IsLastCutApplied);
            List<LastCutEdgeLeadPoint> lastCutEdgeLeadPoints = [];
            foreach (CloseShapeTool otherCloseShape in otherCloseShapes)
            {
                AddLeadShapes(bevelType, otherCloseShape);
                if (otherCloseShape.OperationMode.Mode != CommonEnums.EOperationMode.MicroJoint)
                {
                    NewLeadPointInput newLeadPointInput = new(otherCloseShape, secondNewLeadPointInput.TargetCamShape, secondNewLeadPointInput.NestedShapesOrEmpty, secondNewLeadPointInput.Validity, secondNewLeadPointInput.WarnIntersectionAction, secondNewLeadPointInput.Configuration)
                    {
                        OriginalSideCloseShape = secondNewLeadPointInput.OriginalSideCloseShape,
                        BevelType = bevelType
                    };
                    NewLeadPointInput otherNewLeadPointInput = newLeadPointInput;
                    if (LeadPointFactory.CreateLastCutEdgeLead(otherNewLeadPointInput, sideCloseShape) is not LastCutEdgeLeadPoint item)
                    {
                        return null;
                    }
                    lastCutEdgeLeadPoints.Add(item);
                }
            }
            return lastCutEdgeLeadPoints;
        }

        private List<LastCutEdgeLeadPoint>? CreateSplitLastCutLeads(BevelCuttingType bevelType, CloseShapeTool sideCloseShape, List<CloseShapeTool> closeShapes, NewLeadPointInput secondNewLeadPointInput, bool hasMicroJoint, bool isNonTransitBevelEdgesCase = false)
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
                    NewLeadPointInput newLeadPointInput = new(closeShape, secondNewLeadPointInput.TargetCamShape, secondNewLeadPointInput.NestedShapesOrEmpty, secondNewLeadPointInput.Validity, secondNewLeadPointInput.WarnIntersectionAction, secondNewLeadPointInput.Configuration)
                    {
                        OriginalSideCloseShape = secondNewLeadPointInput.OriginalSideCloseShape,
                        BevelType = bevelType
                    };
                    NewLeadPointInput otherNewLeadPointInput = newLeadPointInput;
                    if (LeadPointFactory.CreateLastCutEdgeLead(otherNewLeadPointInput, sideCloseShape, isNonTransitBevelEdgesCase) is not LastCutEdgeLeadPoint item)
                    {
                        return null;
                    }
                    list.Add(item);
                }
            }
            return list;
        }

        private bool TryBuildLastCutLeads(LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint, NewLeadPointInput newLeadPointInput, bool isInner)
        {
            List<BevelCuttingType> bevelCuttingSequence = newLeadPointInput.Configuration.BevelSetting.BevelCuttingSequence;
            CloseShapeTool closeShapeTool = ShapeHelper.CloneCloseShapeWithSameId(newLeadPointInput.RequireTargetCloseShape(), includeBevels: true)
                ?? throw new LeadPointFailedException();
            CloseShapeTool? topBevelCloseShape = closeShapeTool.TopBevelCloseShape;
            CloseShapeTool? bottomBevelCloseShape = closeShapeTool.BottomBevelCloseShape;
            CloseShapeTool? closeShape = null;
            CloseShapeTool? otherCloseShape = null;
            List<CloseShapeTool>? list = null;
            List<LastCutEdgeLeadPoint> lastCutEdgeLeadPoints = [];
            List<LastCutEdgeLeadPoint> otherLastCutEdgeLeadPoints = [];
            bool flag = false;
            bool needsReorder = false;
            bool hasMicroJoint = MicroJointHelper.HasMicroJoint(closeShapeTool);
            bool isBevelAppliedOnEdges;
            if (!(isBevelAppliedOnEdges = BevelShapeHelper.IsBevelAppliedOnEdges(newLeadPointInput.OriginalSideCloseShape)))
            {
                isBevelAppliedOnEdges = BevelShapeHelper.IsBevelExistOnEdgesOnly(newLeadPointInput.OriginalSideCloseShape, BevelCuttingType.Top);
            }
            if (isBevelAppliedOnEdges && !isInner)
            {
                flag = HasSideAndBevelTransition(newLeadPointInput.OriginalSideCloseShape);
            }
            if (isBevelAppliedOnEdges && !flag)
            {
                needsReorder = true;
            }
            CommonEnums.EArc3PDirection eArc3PDirection = isInner ? CommonEnums.EArc3PDirection.kCCW : CommonEnums.EArc3PDirection.kCW;
            ArrangeForBevel(BevelCuttingType.Side, closeShapeTool, eArc3PDirection);
            ArrangeForBevel(BevelCuttingType.Top, topBevelCloseShape, eArc3PDirection, needsReorder);
            ArrangeForBevel(BevelCuttingType.Bottom, bottomBevelCloseShape, eArc3PDirection, needsReorder);
            bool hasMissingBevel = false;
            if (!isBevelAppliedOnEdges && !isInner && hasMissingBevel && !BevelShapeHelper.HasBevelCloseShape(newLeadPointInput.OriginalSideCloseShape, BevelCuttingType.Bottom) && !LeadHelper.HasVaryingBevelSideHeight(newLeadPointInput.OriginalSideCloseShape))
            {
                otherCloseShape = ShapeHelper.CloneCloseShapeWithSameId(topBevelCloseShape, includeBevels: true);
                if (!LoopHelper.CreateLoopsAutomatic(otherCloseShape, newLeadPointInput.Configuration.LoopSetting, newLeadPointInput.NestedShapesOrEmpty))
                {
                    otherCloseShape = null;
                }
            }
            if (flag)
            {
                closeShape = ShapeHelper.CloneCloseShapeWithSameId(closeShapeTool, includeBevels: true);
                List<IDrawObject> drawObjects = MergeBevelToSideWhileSideIsZero(closeShape);
                if (drawObjects != null && drawObjects.Count > 0)
                {
                    if (drawObjects.Any(drawObject => drawObject.ObjectType == CommonEnums.EShape.Arc))
                    {
                        drawObjects = ShapeHelper.ConvertShapesToLinesAndCurves(drawObjects);
                    }
                    closeShape.CloseShapeParam.DrawingObjects.Clear();
                    closeShape.CloseShapeParam.DrawingObjects.AddRange(drawObjects);
                }
                else
                {
                    closeShape = null;
                }
            }
            if (MOldLeadPoint != null && MOldLeadPoint.LastCutEdgeLeadPoints != null)
            {
                MIsTopCloseShapeEligible = false;
                MIsSideCloseShapeEligible = false;
                MIsBottomCloseShapeEligible = false;
                MMultipleLastCutEdgeClickOrder = LastCutEdgeHelper.GetExistingMultipleLastCutEdgeClickOrder(MOldLeadPoint);
                List<LastCutEdgeLeadPoint> thirdLastCutEdgeLeadPoints = [.. MOldLeadPoint.LastCutEdgeLeadPoints.Where(otherLastCutEdgeLeadPoint => otherLastCutEdgeLeadPoint.HasLastCut)];
                if (thirdLastCutEdgeLeadPoints != null && thirdLastCutEdgeLeadPoints.Count > 0)
                {
                    foreach (LastCutEdgeLeadPoint item in thirdLastCutEdgeLeadPoints)
                    {
                        switch (item.Type)
                        {
                            case BevelCuttingType.Side:
                                if (closeShapeTool != null)
                                {
                                    MIsSideCloseShapeEligible = true;
                                    _ = closeShape != null
                                        ? LastCutEdgeHelper.CopyMultipleLastCutParameter(item.DrawObjects, closeShape.CloseShapeParam.DrawingObjects)
                                        : LastCutEdgeHelper.CopyMultipleLastCutParameter(item.DrawObjects, closeShapeTool.CloseShapeParam.DrawingObjects);
                                }
                                break;
                            case BevelCuttingType.Top:
                                if (topBevelCloseShape != null)
                                {
                                    MIsTopCloseShapeEligible = true;
                                    _ = otherCloseShape != null
                                        ? LastCutEdgeHelper.CopyMultipleLastCutParameter(item.DrawObjects, otherCloseShape.CloseShapeParam.DrawingObjects)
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
                if (needsReorder)
                {
                    if (!MIsTopCloseShapeEligible)
                    {
                        MIsTopCloseShapeEligible = otherCloseShape != null;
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
            IsAnyNonTransitBevelFound(otherCloseShape ?? topBevelCloseShape, out bool mIsTopCloseShapeEligible, out bool mIsBottomCloseShapeEligible);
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
                            CloseShapeTool thirdCloseShape = closeShape ?? sideCloseShape;
                            bool hasMultipleEdges;
                            if (hasMultipleEdges = LastCutEdgeHelper.HasMultipleLastCutEdges(thirdCloseShape))
                            {
                                list = (closeShape != null) ? ArrangeMultipleLastCutShapes(BevelCuttingType.Side, closeShape) : ArrangeMultipleLastCutShapes(BevelCuttingType.Side, sideCloseShape);
                                if (list == null)
                                {
                                    break;
                                }
                                bool hasTransition = false;
                                if (thirdCloseShape.IsOuterShape)
                                {
                                    hasTransition = HasSideAndBevelTransition(thirdCloseShape);
                                }
                                LastCutEdgeLeadPoint.SetLastCutCloseShapes(list);
                                for (int index = 0; index < list.Count; index++)
                                {
                                    CloseShapeTool fourthCloseShape = list[index];
                                    bool isCutAlreadyApplied;
                                    if (hasTransition)
                                    {
                                        bool isLastCutApplied = LastCutEdgeHelper.IsLastCutApplied(fourthCloseShape);
                                        List<LastCutEdgeLeadPoint>? bevelTransitSplitLeads = CreateBevelTransitSplitLeads(BevelCuttingType.Side, sideCloseShape, fourthCloseShape, newLeadPointInput, isNonTransitBevelEdgesCase: false, isLastCutApplied);
                                        if (bevelTransitSplitLeads == null)
                                        {
                                            return false;
                                        }
                                        bevelTransitSplitLeads.ForEach(secondLastCutEdgeLeadPoint =>
                                        {
                                            secondLastCutEdgeLeadPoint.SetLeadObject();
                                        });
                                        if (isLastCutApplied)
                                        {
                                            otherLastCutEdgeLeadPoints.AddRange(bevelTransitSplitLeads);
                                        }
                                        else
                                        {
                                            lastCutEdgeLeadPoints.AddRange(bevelTransitSplitLeads);
                                        }
                                    }
                                    else if (isCutAlreadyApplied = LastCutEdgeHelper.IsLastCutApplied(fourthCloseShape))
                                    {
                                        if (MicroJointHelper.HasMicroJoint(fourthCloseShape) && fourthCloseShape.CloseShapeParam.DrawingObjects.Count == 1)
                                        {
                                            AddLeadShapes(BevelCuttingType.Side, fourthCloseShape);
                                            continue;
                                        }
                                        List<LastCutEdgeLeadPoint>? bevelSplitLeads = CreateBevelSplitLeads(BevelCuttingType.Side, sideCloseShape, fourthCloseShape, newLeadPointInput, isNonTransitBevelEdgesCase: false, isCutAlreadyApplied);
                                        if (bevelSplitLeads == null)
                                        {
                                            return false;
                                        }
                                        bevelSplitLeads.ForEach(thirdLastCutEdgeLeadPoint =>
                                        {
                                            thirdLastCutEdgeLeadPoint.SetLeadObject();
                                        });
                                        otherLastCutEdgeLeadPoints.AddRange(bevelSplitLeads);
                                    }
                                    else if (hasMicroJoint)
                                    {
                                        List<LastCutEdgeLeadPoint>? bevelMultiLastCutLeads = CreateBevelMultiLastCutLeads(BevelCuttingType.Side, sideCloseShape, fourthCloseShape, newLeadPointInput, hasMicroJoint);
                                        if (bevelMultiLastCutLeads == null)
                                        {
                                            return false;
                                        }
                                        bevelMultiLastCutLeads.ForEach(fourthLastCutEdgeLeadPoint =>
                                        {
                                            fourthLastCutEdgeLeadPoint.SetLeadObject();
                                        });
                                        lastCutEdgeLeadPoints.AddRange(bevelMultiLastCutLeads);
                                    }
                                    else
                                    {
                                        List<LastCutEdgeLeadPoint>? otherBevelSplitLeads = CreateBevelSplitLeads(BevelCuttingType.Side, sideCloseShape, fourthCloseShape, newLeadPointInput, isNonTransitBevelEdgesCase: false, isCutAlreadyApplied);
                                        if (otherBevelSplitLeads == null)
                                        {
                                            return false;
                                        }
                                        otherBevelSplitLeads.ForEach(fifthLastCutEdgeLeadPoint =>
                                        {
                                            fifthLastCutEdgeLeadPoint.SetLeadObject();
                                        });
                                        lastCutEdgeLeadPoints.AddRange(otherBevelSplitLeads);
                                    }
                                }
                                break;
                            }
                            list = (closeShape != null) ? ArrangeLastCutShapes(BevelCuttingType.Side, closeShape) : ArrangeLastCutShapes(BevelCuttingType.Side, sideCloseShape);
                            if (list == null)
                            {
                                break;
                            }
                            bool secondHasTransition = false;
                            if (thirdCloseShape.IsOuterShape)
                            {
                                secondHasTransition = HasSideAndBevelTransition(thirdCloseShape);
                            }
                            LastCutEdgeLeadPoint.SetLastCutCloseShapes(list);
                            for (int contourIndex = 0; contourIndex < list.Count; contourIndex++)
                            {
                                CloseShapeTool otherCloseShapeTool = list[contourIndex];
                                if (secondHasTransition)
                                {
                                    if (LastCutEdgeHelper.IsLastCutApplied(otherCloseShapeTool))
                                    {
                                        LastCutEdgeLeadPoint? sixthLastCutEdgeLeadPoint = CreateSingleBevelLead(BevelCuttingType.Side, sideCloseShape, otherCloseShapeTool, newLeadPointInput);
                                        if (sixthLastCutEdgeLeadPoint != null)
                                        {
                                            sixthLastCutEdgeLeadPoint.SetLeadObject();
                                            otherLastCutEdgeLeadPoints.Add(sixthLastCutEdgeLeadPoint);
                                            continue;
                                        }
                                        return false;
                                    }
                                    List<LastCutEdgeLeadPoint>? multiLastCutLeads = CreateMultiLastCutLeads(BevelCuttingType.Side, sideCloseShape, [.. list], newLeadPointInput, hasMicroJoint);
                                    if (multiLastCutLeads == null)
                                    {
                                        return false;
                                    }
                                    multiLastCutLeads.ForEach(seventhLastCutEdgeLeadPoint =>
                                    {
                                        seventhLastCutEdgeLeadPoint.SetLeadObject();
                                    });
                                    lastCutEdgeLeadPoints.AddRange(multiLastCutLeads);
                                }
                                else if (LastCutEdgeHelper.IsLastCutApplied(otherCloseShapeTool))
                                {
                                    if (MicroJointHelper.HasMicroJoint(otherCloseShapeTool) && otherCloseShapeTool.CloseShapeParam.DrawingObjects.Count == 1)
                                    {
                                        AddLeadShapes(BevelCuttingType.Side, otherCloseShapeTool);
                                        continue;
                                    }
                                    LastCutEdgeLeadPoint? eighthLastCutEdgeLeadPoint = CreateTransitionLead(BevelCuttingType.Side, sideCloseShape, otherCloseShapeTool, newLeadPointInput);
                                    if (eighthLastCutEdgeLeadPoint == null)
                                    {
                                        return false;
                                    }
                                    eighthLastCutEdgeLeadPoint.SetLeadObject();
                                    otherLastCutEdgeLeadPoints.Add(eighthLastCutEdgeLeadPoint);
                                }
                                else if (hasMicroJoint)
                                {
                                    List<LastCutEdgeLeadPoint>? splitLastCutLeads = CreateSplitLastCutLeads(BevelCuttingType.Side, sideCloseShape, [.. list], newLeadPointInput, hasMicroJoint);
                                    if (splitLastCutLeads == null)
                                    {
                                        return false;
                                    }
                                    splitLastCutLeads.ForEach(ninthLastCutEdgeLeadPoint =>
                                    {
                                        ninthLastCutEdgeLeadPoint.SetLeadObject();
                                    });
                                    lastCutEdgeLeadPoints.AddRange(splitLastCutLeads);
                                }
                                else
                                {
                                    LastCutEdgeLeadPoint? tenthLastCutEdgeLeadPoint = CreateTransitionLead(BevelCuttingType.Side, sideCloseShape, otherCloseShapeTool, newLeadPointInput);
                                    if (tenthLastCutEdgeLeadPoint == null)
                                    {
                                        return false;
                                    }
                                    tenthLastCutEdgeLeadPoint.SetLeadObject();
                                    lastCutEdgeLeadPoints.Add(tenthLastCutEdgeLeadPoint);
                                }
                            }
                            break;
                        }
                    case BevelCuttingType.Top:
                        {
                            if (!MIsTopCloseShapeEligible)
                            {
                                MIsTopCloseShapeEligible = mIsTopCloseShapeEligible;
                            }
                            if (!MIsTopCloseShapeEligible || topBevelCloseShape == null)
                            {
                                break;
                            }
                            bool hasMultipleLastCutEdges = LastCutEdgeHelper.HasMultipleLastCutEdges(otherCloseShape ?? topBevelCloseShape);
                            if (needsReorder)
                            {
                                if (hasMultipleLastCutEdges)
                                {
                                    list = (otherCloseShape != null) ? ArrangeMultipleLastCutShapes(BevelCuttingType.Top, otherCloseShape) : ArrangeMultipleLastCutShapes(BevelCuttingType.Top, topBevelCloseShape);
                                    if ((list == null || list.Count == 0) && !TrySplitAtTransitions(otherCloseShape ?? topBevelCloseShape, ref list, isInner: true))
                                    {
                                        break;
                                    }
                                    if (list is null)
                                    {
                                        break;
                                    }
                                    LastCutEdgeLeadPoint.SetLastCutCloseShapes(list);
                                    for (int secondPassIndex = 0; secondPassIndex < list.Count; secondPassIndex++)
                                    {
                                        CloseShapeTool secondCloseShapeTool = list[secondPassIndex];
                                        bool isCutApplied = LastCutEdgeHelper.IsLastCutApplied(secondCloseShapeTool);
                                        List<LastCutEdgeLeadPoint>? thirdBevelSplitLeads = CreateBevelSplitLeads(BevelCuttingType.Top, topBevelCloseShape, secondCloseShapeTool, newLeadPointInput, needsReorder, isCutApplied);
                                        if (thirdBevelSplitLeads != null && thirdBevelSplitLeads.Count != 0)
                                        {
                                            thirdBevelSplitLeads.ForEach(eleventhLastCutEdgeLeadPoint =>
                                            {
                                                eleventhLastCutEdgeLeadPoint.SetLeadObject();
                                            });
                                            if (isCutApplied)
                                            {
                                                otherLastCutEdgeLeadPoints.AddRange(thirdBevelSplitLeads);
                                            }
                                            else
                                            {
                                                lastCutEdgeLeadPoints.AddRange(thirdBevelSplitLeads);
                                            }
                                            continue;
                                        }
                                        return false;
                                    }
                                    break;
                                }
                                list = (otherCloseShape != null) ? ArrangeSplitLastCutShapes(BevelCuttingType.Top, otherCloseShape) : ArrangeSplitLastCutShapes(BevelCuttingType.Top, topBevelCloseShape);
                                if ((list == null || list.Count == 0) && !TrySplitAtTransitions(otherCloseShape ?? topBevelCloseShape, ref list, isInner: true))
                                {
                                    break;
                                }
                                if (list is null)
                                {
                                    break;
                                }
                                LastCutEdgeLeadPoint.SetLastCutCloseShapes(list);
                                for (int thirdPassIndex = 0; thirdPassIndex < list.Count; thirdPassIndex++)
                                {
                                    CloseShapeTool thirdCloseShapeTool = list[thirdPassIndex];
                                    if (LastCutEdgeHelper.IsLastCutApplied(thirdCloseShapeTool))
                                    {
                                        LastCutEdgeLeadPoint? twelfthLastCutEdgeLeadPoint = CreateTransitionLead(BevelCuttingType.Top, topBevelCloseShape, thirdCloseShapeTool, newLeadPointInput, needsReorder);
                                        if (twelfthLastCutEdgeLeadPoint != null)
                                        {
                                            twelfthLastCutEdgeLeadPoint.SetLeadObject();
                                            otherLastCutEdgeLeadPoints.Add(twelfthLastCutEdgeLeadPoint);
                                            continue;
                                        }
                                        return false;
                                    }
                                    List<LastCutEdgeLeadPoint>? splitLeads = CreateSplitLeads(BevelCuttingType.Top, topBevelCloseShape, thirdCloseShapeTool, newLeadPointInput, needsReorder);
                                    if (splitLeads != null)
                                    {
                                        splitLeads.ForEach(lastCutEdgeLeadPoint16 =>
                                        {
                                            lastCutEdgeLeadPoint16.SetLeadObject();
                                        });
                                        lastCutEdgeLeadPoints.AddRange(splitLeads);
                                        continue;
                                    }
                                    return false;
                                }
                                break;
                            }
                            if (hasMultipleLastCutEdges)
                            {
                                list = (otherCloseShape != null) ? ArrangeMultipleLastCutShapes(BevelCuttingType.Top, otherCloseShape) : ArrangeMultipleLastCutShapes(BevelCuttingType.Top, topBevelCloseShape);
                                if ((list == null || list.Count == 0) && !TrySplitAtTransitions(otherCloseShape ?? topBevelCloseShape, ref list, isInner: true))
                                {
                                    break;
                                }
                                if (list is null)
                                {
                                    break;
                                }
                                LastCutEdgeLeadPoint.SetLastCutCloseShapes(list);
                                for (int fourthPassIndex = 0; fourthPassIndex < list.Count; fourthPassIndex++)
                                {
                                    CloseShapeTool fourthCloseShapeTool = list[fourthPassIndex];
                                    bool isCutAppliedBottom = LastCutEdgeHelper.IsLastCutApplied(fourthCloseShapeTool);
                                    List<LastCutEdgeLeadPoint>? fourthBevelSplitLeads = CreateBevelSplitLeads(BevelCuttingType.Top, topBevelCloseShape, fourthCloseShapeTool, newLeadPointInput, needsReorder, isCutAppliedBottom);
                                    if (fourthBevelSplitLeads != null && fourthBevelSplitLeads.Count != 0)
                                    {
                                        fourthBevelSplitLeads.ForEach(lastCutEdgeLeadPoint17 =>
                                        {
                                            lastCutEdgeLeadPoint17.SetLeadObject();
                                        });
                                        if (isCutAppliedBottom)
                                        {
                                            otherLastCutEdgeLeadPoints.AddRange(fourthBevelSplitLeads);
                                        }
                                        else
                                        {
                                            lastCutEdgeLeadPoints.AddRange(fourthBevelSplitLeads);
                                        }
                                        continue;
                                    }
                                    return false;
                                }
                                break;
                            }
                            list = (otherCloseShape != null) ? ArrangeLastCutShapes(BevelCuttingType.Top, otherCloseShape) : ArrangeLastCutShapes(BevelCuttingType.Top, topBevelCloseShape);
                            if ((list == null || list.Count == 0) && !TrySplitAtTransitions(otherCloseShape ?? topBevelCloseShape, ref list, isInner: true))
                            {
                                break;
                            }
                            if (list is null)
                            {
                                break;
                            }
                            LastCutEdgeLeadPoint.SetLastCutCloseShapes(list);
                            for (int fifthPassIndex = 0; fifthPassIndex < list.Count; fifthPassIndex++)
                            {
                                CloseShapeTool fifthCloseShapeTool = list[fifthPassIndex];
                                if (LastCutEdgeHelper.IsLastCutApplied(fifthCloseShapeTool))
                                {
                                    LastCutEdgeLeadPoint? lastCutEdgeLeadPoint4 = CreateTransitionLead(BevelCuttingType.Top, topBevelCloseShape, fifthCloseShapeTool, newLeadPointInput);
                                    if (lastCutEdgeLeadPoint4 != null)
                                    {
                                        lastCutEdgeLeadPoint4.SetLeadObject();
                                        otherLastCutEdgeLeadPoints.Add(lastCutEdgeLeadPoint4);
                                        continue;
                                    }
                                    return false;
                                }
                                List<LastCutEdgeLeadPoint>? transitionLeads = CreateTransitionLeads(BevelCuttingType.Top, topBevelCloseShape, [.. list], newLeadPointInput);
                                if (transitionLeads != null)
                                {
                                    transitionLeads.ForEach(lastCutEdgeLeadPoint18 =>
                                    {
                                        lastCutEdgeLeadPoint18.SetLeadObject();
                                    });
                                    lastCutEdgeLeadPoints.AddRange(transitionLeads);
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
                                MIsBottomCloseShapeEligible = mIsBottomCloseShapeEligible;
                            }
                            if (!MIsBottomCloseShapeEligible || bottomBevelCloseShape == null)
                            {
                                break;
                            }
                            bool hasMultipleEdges = LastCutEdgeHelper.HasMultipleLastCutEdges(bottomBevelCloseShape);
                            if (needsReorder)
                            {
                                if (hasMultipleEdges)
                                {
                                    list = ArrangeMultipleLastCutShapes(BevelCuttingType.Bottom, bottomBevelCloseShape);
                                    if ((list == null || list.Count == 0) && !TrySplitAtTransitions(bottomBevelCloseShape, ref list, isInner: false))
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
                                        CloseShapeTool sixthCloseShapeTool = list[num];
                                        bool isBottomCutApplied = LastCutEdgeHelper.IsLastCutApplied(sixthCloseShapeTool);
                                        List<LastCutEdgeLeadPoint>? bottomSplitLeads = CreateBevelSplitLeads(BevelCuttingType.Bottom, bottomBevelCloseShape, sixthCloseShapeTool, newLeadPointInput, needsReorder, isBottomCutApplied);
                                        if (bottomSplitLeads != null && bottomSplitLeads.Count != 0)
                                        {
                                            bottomSplitLeads.ForEach(lastCutEdgeLeadPoint19 =>
                                            {
                                                lastCutEdgeLeadPoint19.SetLeadObject();
                                            });
                                            if (isBottomCutApplied)
                                            {
                                                otherLastCutEdgeLeadPoints.AddRange(bottomSplitLeads);
                                            }
                                            else
                                            {
                                                lastCutEdgeLeadPoints.AddRange(bottomSplitLeads);
                                            }
                                            continue;
                                        }
                                        return false;
                                    }
                                    break;
                                }
                                list = ArrangeSplitLastCutShapes(BevelCuttingType.Bottom, bottomBevelCloseShape);
                                if ((list == null || list.Count == 0) && !TrySplitAtTransitions(bottomBevelCloseShape, ref list, isInner: false))
                                {
                                    break;
                                }
                                if (list is null)
                                {
                                    break;
                                }
                                LastCutEdgeLeadPoint.SetLastCutCloseShapes(list);
                                for (int sixthPassIndex = 0; sixthPassIndex < list.Count; sixthPassIndex++)
                                {
                                    CloseShapeTool seventhCloseShapeTool = list[sixthPassIndex];
                                    if (LastCutEdgeHelper.IsLastCutApplied(seventhCloseShapeTool))
                                    {
                                        LastCutEdgeLeadPoint? lastCutEdgeLeadPoint = CreateTransitionLead(BevelCuttingType.Bottom, bottomBevelCloseShape, seventhCloseShapeTool, newLeadPointInput, needsReorder);
                                        if (lastCutEdgeLeadPoint != null)
                                        {
                                            lastCutEdgeLeadPoint.SetLeadObject();
                                            otherLastCutEdgeLeadPoints.Add(lastCutEdgeLeadPoint);
                                            continue;
                                        }
                                        return false;
                                    }
                                    List<LastCutEdgeLeadPoint>? otherSplitLeads = CreateSplitLeads(BevelCuttingType.Bottom, bottomBevelCloseShape, seventhCloseShapeTool, newLeadPointInput, needsReorder);
                                    if (otherSplitLeads != null)
                                    {
                                        otherSplitLeads.ForEach(lastCutEdgeLeadPoint20 =>
                                        {
                                            lastCutEdgeLeadPoint20.SetLeadObject();
                                        });
                                        lastCutEdgeLeadPoints.AddRange(otherSplitLeads);
                                        continue;
                                    }
                                    return false;
                                }
                                break;
                            }
                            if (hasMultipleEdges)
                            {
                                list = ArrangeMultipleLastCutShapes(BevelCuttingType.Bottom, bottomBevelCloseShape);
                                if ((list == null || list.Count == 0) && !TrySplitAtTransitions(bottomBevelCloseShape, ref list, isInner: false))
                                {
                                    break;
                                }
                                if (list is null)
                                {
                                    break;
                                }
                                LastCutEdgeLeadPoint.SetLastCutCloseShapes(list);
                                for (int seventhPassIndex = 0; seventhPassIndex < list.Count; seventhPassIndex++)
                                {
                                    CloseShapeTool eighthCloseShapeTool = list[seventhPassIndex];
                                    bool isLastBottomCutApplied = LastCutEdgeHelper.IsLastCutApplied(eighthCloseShapeTool);
                                    List<LastCutEdgeLeadPoint>? lastBottomSplitLeads = CreateBevelSplitLeads(BevelCuttingType.Bottom, bottomBevelCloseShape, eighthCloseShapeTool, newLeadPointInput, needsReorder, isLastBottomCutApplied);
                                    if (lastBottomSplitLeads != null && lastBottomSplitLeads.Count != 0)
                                    {
                                        lastBottomSplitLeads.ForEach(lastCutEdgeLeadPoint21 =>
                                        {
                                            lastCutEdgeLeadPoint21.SetLeadObject();
                                        });
                                        if (isLastBottomCutApplied)
                                        {
                                            otherLastCutEdgeLeadPoints.AddRange(lastBottomSplitLeads);
                                        }
                                        else
                                        {
                                            lastCutEdgeLeadPoints.AddRange(lastBottomSplitLeads);
                                        }
                                        continue;
                                    }
                                    return false;
                                }
                                break;
                            }
                            list = ArrangeLastCutShapes(BevelCuttingType.Bottom, bottomBevelCloseShape);
                            if ((list == null || list.Count == 0) && !TrySplitAtTransitions(bottomBevelCloseShape, ref list, isInner: false))
                            {
                                break;
                            }
                            if (list is null)
                            {
                                break;
                            }
                            LastCutEdgeLeadPoint.SetLastCutCloseShapes(list);
                            for (int eighthPassIndex = 0; eighthPassIndex < list.Count; eighthPassIndex++)
                            {
                                CloseShapeTool ninthCloseShapeTool = list[eighthPassIndex];
                                if (LastCutEdgeHelper.IsLastCutApplied(ninthCloseShapeTool))
                                {
                                    LastCutEdgeLeadPoint? lastCutEdgeLeadPoint2 = CreateTransitionLead(BevelCuttingType.Bottom, bottomBevelCloseShape, ninthCloseShapeTool, newLeadPointInput);
                                    if (lastCutEdgeLeadPoint2 != null)
                                    {
                                        lastCutEdgeLeadPoint2.SetLeadObject();
                                        otherLastCutEdgeLeadPoints.Add(lastCutEdgeLeadPoint2);
                                        continue;
                                    }
                                    return false;
                                }
                                List<LastCutEdgeLeadPoint>? otherTransitionLeads = CreateTransitionLeads(BevelCuttingType.Bottom, bottomBevelCloseShape, [.. list], newLeadPointInput);
                                if (otherTransitionLeads != null)
                                {
                                    otherTransitionLeads.ForEach(lastCutEdgeLeadPoint22 =>
                                    {
                                        lastCutEdgeLeadPoint22.SetLeadObject();
                                    });
                                    lastCutEdgeLeadPoints.AddRange(otherTransitionLeads);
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
            if (lastCutEdgeLeadPoints != null && lastCutEdgeLeadPoints.Count > 0)
            {
                lastCutCloseShapeLeadPoint.LastCutEdgeLeadPoints.AddRange(lastCutEdgeLeadPoints);
            }
            if (otherLastCutEdgeLeadPoints != null && otherLastCutEdgeLeadPoints.Count > 0)
            {
                otherLastCutEdgeLeadPoints.ForEach(lastCutEdgeLeadPoint23 =>
                {
                    lastCutEdgeLeadPoint23.HasLastCut = true;
                });
                lastCutCloseShapeLeadPoint.LastCutEdgeLeadPoints.AddRange(otherLastCutEdgeLeadPoints);
            }
            _ = TryValidateLeads(lastCutCloseShapeLeadPoint, newLeadPointInput, needsReorder);
            lastCutCloseShapeLeadPoint.LeadInPoint = lastCutCloseShapeLeadPoint.LastCutEdgeLeadPoints.First().LeadInPoint;
            lastCutCloseShapeLeadPoint.LiPointOnShape = lastCutCloseShapeLeadPoint.LastCutEdgeLeadPoints.First().LiPointOnShape;
            lastCutCloseShapeLeadPoint.LeadOutPoint = lastCutCloseShapeLeadPoint.LastCutEdgeLeadPoints.Last().LeadOutPoint;
            lastCutCloseShapeLeadPoint.LoPointOnShape = lastCutCloseShapeLeadPoint.LastCutEdgeLeadPoints.Last().LoPointOnShape;
            lastCutCloseShapeLeadPoint.LiloPointOnShape = lastCutCloseShapeLeadPoint.LastCutEdgeLeadPoints.Last().LiloPointOnShape;
            return true;
        }

        private static bool TrySplitAtTransitions(CloseShapeTool? bottomBevelCloseShape, ref List<CloseShapeTool>? closeShapes, bool isInner)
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
                if (!IsSideAndBevelTransitionApplicable(drawingObject, isInner))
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

        private List<LastCutEdgeLeadPoint>? CreateBevelSplitLeads(BevelCuttingType bevelType, CloseShapeTool drawObject, CloseShapeTool closeShape, NewLeadPointInput secondNewLeadPointInput, bool isNonTransitBevelEdgesCase, bool isInner)
        {
            bool isOuterShape = closeShape.IsOuterShape;
            List<CloseShapeTool>? list = null;
            if (bevelType != BevelCuttingType.Side)
            {
                list = CAxisHelper.GetSplittedCloseShapesAccordingToCAxis(closeShape.CloseShapeParam.DrawingObjects.CloneWithSameId(), OriginalSideCloseShape, bevelType, !isOuterShape, CuttingDirection, isPreview: true);
                if (list == null)
                {
                    return null;
                }
            }
            else
            {
                List<CloseShapeTool> closeShapes = [closeShape];
                list = closeShapes;
            }
            LastCutEdgeLeadPoint.SetLastCutCloseShapes([.. list]);
            if (!isInner)
            {
                _ = list.RemoveAll(LastCutEdgeHelper.IsLastCutApplied);
            }
            List<LastCutEdgeLeadPoint> lastCutEdgeLeadPoints = [];
            foreach (CloseShapeTool otherCloseShape in list)
            {
                AddLeadShapes(bevelType, otherCloseShape);
                NewLeadPointInput newLeadPointInput = new(otherCloseShape, secondNewLeadPointInput.TargetCamShape, secondNewLeadPointInput.NestedShapesOrEmpty, secondNewLeadPointInput.Validity, secondNewLeadPointInput.WarnIntersectionAction, secondNewLeadPointInput.Configuration)
                {
                    OriginalSideCloseShape = secondNewLeadPointInput.OriginalSideCloseShape,
                    BevelType = bevelType
                };
                NewLeadPointInput otherNewLeadPointInput = newLeadPointInput;
                if (LeadPointFactory.CreateLastCutEdgeLead(otherNewLeadPointInput, drawObject, isNonTransitBevelEdgesCase) is LastCutEdgeLeadPoint item)
                {
                    lastCutEdgeLeadPoints.Add(item);
                    continue;
                }
                return null;
            }
            return lastCutEdgeLeadPoints;
        }

        private List<LastCutEdgeLeadPoint>? CreateBevelTransitSplitLeads(BevelCuttingType bevelType, CloseShapeTool sideCloseShape, CloseShapeTool closeShape, NewLeadPointInput secondNewLeadPointInput, bool isNonTransitBevelEdgesCase, bool isLastCutApplied)
        {
            bool isOuterShape = closeShape.IsOuterShape;
            bool flag = BevelShapeHelper.HasBevelParameters(closeShape);
            List<CloseShapeTool>? list = null;
            if (flag)
            {
                list = CAxisHelper.GetSplittedTransitCloseShapesAccordingToCAxis(closeShape.CloseShapeParam.DrawingObjects.CloneWithSameId(), OriginalSideCloseShape, CuttingDirection, !isOuterShape, isLastCutApplied);
                if (list == null)
                {
                    return null;
                }
            }
            else
            {
                List<CloseShapeTool> closeShapes = [closeShape];
                list = closeShapes;
            }
            LastCutEdgeLeadPoint.SetLastCutCloseShapes([.. list]);
            if (!isLastCutApplied)
            {
                _ = list.RemoveAll(LastCutEdgeHelper.IsLastCutApplied);
            }
            List<LastCutEdgeLeadPoint> lastCutEdgeLeadPoints = [];
            foreach (CloseShapeTool otherCloseShape in list)
            {
                AddLeadShapes(bevelType, otherCloseShape);
                NewLeadPointInput newLeadPointInput = new(otherCloseShape, secondNewLeadPointInput.TargetCamShape, secondNewLeadPointInput.NestedShapesOrEmpty, secondNewLeadPointInput.Validity, secondNewLeadPointInput.WarnIntersectionAction, secondNewLeadPointInput.Configuration)
                {
                    OriginalSideCloseShape = secondNewLeadPointInput.OriginalSideCloseShape,
                    BevelType = bevelType
                };
                NewLeadPointInput otherNewLeadPointInput = newLeadPointInput;
                if (LeadPointFactory.CreateLastCutEdgeLead(otherNewLeadPointInput, sideCloseShape, isNonTransitBevelEdgesCase) is LastCutEdgeLeadPoint item)
                {
                    lastCutEdgeLeadPoints.Add(item);
                    continue;
                }
                return null;
            }
            return lastCutEdgeLeadPoints;
        }

        private List<LastCutEdgeLeadPoint>? CreateBevelMultiLastCutLeads(BevelCuttingType bevelType, CloseShapeTool sideCloseShape, CloseShapeTool closeShape, NewLeadPointInput secondNewLeadPointInput, bool hasMicroJoint, bool isNonTransitBevelEdgesCase = false)
        {
            List<CloseShapeTool> list = [closeShape];
            List<CloseShapeTool> closeShapes = list;
            if (hasMicroJoint)
            {
                closeShapes = AdjustForMicroJoints(closeShapes);
            }
            LastCutEdgeLeadPoint.SetLastCutCloseShapes([.. closeShapes]);
            List<LastCutEdgeLeadPoint> lastCutEdgeLeadPoints = [];
            foreach (CloseShapeTool otherCloseShape in closeShapes)
            {
                AddLeadShapes(bevelType, otherCloseShape);
                if (otherCloseShape.OperationMode.Mode != CommonEnums.EOperationMode.MicroJoint)
                {
                    NewLeadPointInput newLeadPointInput = new(otherCloseShape, secondNewLeadPointInput.TargetCamShape, secondNewLeadPointInput.NestedShapesOrEmpty, secondNewLeadPointInput.Validity, secondNewLeadPointInput.WarnIntersectionAction, secondNewLeadPointInput.Configuration)
                    {
                        OriginalSideCloseShape = secondNewLeadPointInput.OriginalSideCloseShape,
                        BevelType = bevelType
                    };
                    NewLeadPointInput otherNewLeadPointInput = newLeadPointInput;
                    if (LeadPointFactory.CreateLastCutEdgeLead(otherNewLeadPointInput, sideCloseShape, isNonTransitBevelEdgesCase) is not LastCutEdgeLeadPoint item)
                    {
                        return null;
                    }
                    lastCutEdgeLeadPoints.Add(item);
                }
            }
            return lastCutEdgeLeadPoints;
        }

        private static List<CloseShapeTool>? ArrangeLastCutShapes(BevelCuttingType bevelCuttingType, CloseShapeTool? contour)
        {
            if (contour == null)
            {
                return null;
            }
            List<IDrawObject>? list = LastCutEdgeHelper.ArrangeShapesAsPerLastCut(contour.CloseShapeParam.DrawingObjects, isPreview: false);
            if (list != null && list.Count != 0)
            {
                if (LoopHelper.HasLoops(contour))
                {
                    CloseShapeTool closeShapeTool = ShapeHelper.CloneCloseShapeWithSameId(contour);
                    closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
                    closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(list);
                    IDrawObject otherDrawObject = list.Last();
                    List<List<IDrawObject>> loops = LoopHelper.GetLoops(closeShapeTool);
                    if (loops != null)
                    {
                        foreach (List<IDrawObject> item in loops)
                        {
                            IDrawObject secondDrawObject = item.First();
                            IDrawObject otherSecondDrawObject = item.Last();
                            bool flag;
                            if (!(flag = ShapeHelper.IsObjectsConnected(otherDrawObject, secondDrawObject)))
                            {
                                flag = ShapeHelper.IsObjectsConnected(otherDrawObject, otherSecondDrawObject);
                            }
                            if (flag)
                            {
                                bool loopsDeleted;
                                if (!(loopsDeleted = LoopHelper.DeleteLoopsManually(bevelCuttingType, closeShapeTool, item)))
                                {
                                    return null;
                                }
                                if (loopsDeleted && BevelShapeHelper.HasBevelParameters(closeShapeTool))
                                {
                                    GeneratedCurveAddRemoveHelper.RemoveReplaceGeneratedCurves(closeShapeTool);
                                }
                            }
                        }
                        list = closeShapeTool.CloseShapeParam.DrawingObjects;
                    }
                }
                CloseShapeTool? closeShapeFromShapes = CloseShapeTool.CreateCloseShapeFromShapes([.. list.Take(list.Count - 1)]);
                if (closeShapeFromShapes == null)
                {
                    return null;
                }
                List<IDrawObject> drawObjects = [list.Last()];
                CloseShapeTool? otherCloseShapeFromShapes = CloseShapeTool.CreateCloseShapeFromShapes(drawObjects);
                if (otherCloseShapeFromShapes == null)
                {
                    return null;
                }
                IDrawObject drawObject = otherCloseShapeFromShapes.CloseShapeParam.DrawingObjects.First();
                List<IDrawObject> drawingObjects = closeShapeFromShapes.CloseShapeParam.DrawingObjects;
                TrimGeneratedEnd(drawObject, drawingObjects, fromEnd: false);
                TrimGeneratedEnd(drawObject, drawingObjects, fromEnd: true);
                List<CloseShapeTool> closeShapes = [closeShapeFromShapes, otherCloseShapeFromShapes];
                List<CloseShapeTool> otherCloseShapes = closeShapes;
                otherCloseShapes.ForEach(otherCloseShapeTool =>
                {
                    otherCloseShapeTool.IsOuterShape = contour.IsOuterShape;
                    otherCloseShapeTool.OperationMode = new OperationInfo(contour.OperationMode.Mode);
                });
                return otherCloseShapes;
            }
            return null;
        }

        private static void TrimGeneratedEnd(IDrawObject secondDrawObject, List<IDrawObject> drawObjects, bool fromEnd)
        {
            if (drawObjects.Count < 2)
            {
                return;
            }
            double connectionTolerance = CommonConstants.ConnectionTolerance;
            IDrawObject drawObject;
            IDrawObject otherDrawObject;
            if (fromEnd)
            {
                drawObject = drawObjects.Last();
                otherDrawObject = drawObjects[^2];
            }
            else
            {
                drawObject = drawObjects.First();
                otherDrawObject = drawObjects[1];
            }
            if (!drawObject.ShapeParam.IsGeneratedObject())
            {
                return;
            }
            StartPointEndPointPair? endpoints = ShapeHelper.GetStartPointEndPointPair(drawObject);
            if (endpoints?.IsConnectedAtAnyEnd(ShapeHelper.GetStartPointEndPointPair(secondDrawObject), connectionTolerance) == true)
            {
                IDrawObject thirdDrawObject = otherDrawObject;
                if (fromEnd ? ManualLeadStrategyHelper.ExtendObjects(secondDrawObject, thirdDrawObject) : ManualLeadStrategyHelper.ExtendObjects(thirdDrawObject, secondDrawObject))
                {
                    _ = drawObjects.Remove(drawObject);
                }
            }
        }

        private static void ExtendNeighbourShapes(List<CloseShapeTool> closeShapes, List<IDrawObject> drawObjects)
        {
            if (drawObjects.Count == 0 ||
                ShapeHelper.GetStartPointEndPointPair(drawObjects[0]) is not { } startPointEndPointPair ||
                ShapeHelper.GetStartPointEndPointPair(drawObjects[^1]) is not { } otherStartPointEndPointPair)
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
                    ShapeHelper.GetStartPointEndPointPair(drawingObjects[0]) is not { } secondStartPointEndPointPair ||
                    ShapeHelper.GetStartPointEndPointPair(drawingObjects[^1]) is not { } thirdStartPointEndPointPair)
                {
                    continue;
                }
                IDrawObject otherDrawObject = drawingObjects.First();
                IDrawObject thirdDrawObject = drawingObjects.Last();
                if (startPointEndPointPair.StartPoint.IsConnected(secondStartPointEndPointPair.EndPoint, connectionTolerance))
                {
                    drawObject = otherDrawObject;
                }
                else if (startPointEndPointPair.StartPoint.IsConnected(thirdStartPointEndPointPair.EndPoint, connectionTolerance))
                {
                    drawObject = thirdDrawObject;
                }
                else if (otherStartPointEndPointPair.EndPoint.IsConnected(secondStartPointEndPointPair.StartPoint, connectionTolerance))
                {
                    firstDrawObject = thirdDrawObject;
                }
                else if (otherStartPointEndPointPair.EndPoint.IsConnected(thirdStartPointEndPointPair.StartPoint, connectionTolerance))
                {
                    firstDrawObject = thirdDrawObject;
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
            if (firstDrawObjects.Count != 0 && !firstDrawObjects.Any(otherDrawObject => !otherDrawObject.ShapeParam.IsGeneratedObject()))
            {
                double connectionTolerance = CommonConstants.ConnectionTolerance;
                if (ShapeHelper.GetStartPointEndPointPair(firstDrawObjects[0]) is not { } startPointEndPointPair ||
                    ShapeHelper.GetStartPointEndPointPair(firstDrawObjects[^1]) is not { } otherStartPointEndPointPair)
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
                    StartPointEndPointPair? secondStartPointEndPointPair = ShapeHelper.GetStartPointEndPointPair(drawObject);
                    if (startPointEndPointPair.IsConnectedAtAnyEnd(secondStartPointEndPointPair, connectionTolerance))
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
                    else if (flag && otherStartPointEndPointPair.IsConnectedAtAnyEnd(secondStartPointEndPointPair, connectionTolerance))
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
                        StartPointEndPointPair? thirdStartPointEndPointPair = ShapeHelper.GetStartPointEndPointPair(drawObject);
                        if (startPointEndPointPair.IsConnectedAtAnyEnd(thirdStartPointEndPointPair, connectionTolerance))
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
                        else if (flag && otherStartPointEndPointPair.IsConnectedAtAnyEnd(thirdStartPointEndPointPair, connectionTolerance))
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
                    if (firstDrawObject is not LineTool lineTool || secondDrawObject is not LineTool firstLine)
                    {
                        return result;
                    }
                    UnitPoint unitPoint = LineHelper.FindApparentIntersectPoint(firstLine, lineTool, requireOnFirst: true, requireOnSecond: true);
                    if (unitPoint == UnitPoint.Empty)
                    {
                        return result;
                    }
                    result = unitPoint;
                }
                else if (firstDrawObject.ObjectType == CommonEnums.EShape.Line && secondDrawObject.ObjectType == CommonEnums.EShape.Curve)
                {
                    if (firstDrawObject is not LineTool line)
                    {
                        return result;
                    }
                    CurveTool otherCurveTool = (CurveTool)secondDrawObject;
                    UnitPoint secondFirstUnitPoint = UnitPoint.Empty;
                    UnitPoint secondUnitPoint = UnitPoint.Empty;
                    if (IntersectionHelper.CurveLineIntersection(otherCurveTool, line, ref secondFirstUnitPoint, ref secondUnitPoint, nearLineEnd: false) == 0)
                    {
                        return result;
                    }
                    result = secondFirstUnitPoint;
                }
                else if (firstDrawObject.ObjectType == CommonEnums.EShape.Curve && secondDrawObject.ObjectType == CommonEnums.EShape.Line)
                {
                    CurveTool curve = (CurveTool)firstDrawObject;
                    if (secondDrawObject is not LineTool otherLine)
                    {
                        return result;
                    }
                    UnitPoint firstUnitPoint = UnitPoint.Empty;
                    UnitPoint otherSecondUnitPoint = UnitPoint.Empty;
                    if (IntersectionHelper.CurveLineIntersection(curve, otherLine, ref firstUnitPoint, ref otherSecondUnitPoint, nearLineEnd: true) == 0)
                    {
                        return result;
                    }
                    result = firstUnitPoint;
                }
                else if (firstDrawObject.ObjectType == CommonEnums.EShape.Curve && secondDrawObject.ObjectType == CommonEnums.EShape.Curve)
                {
                    CurveTool curveTool = (CurveTool)firstDrawObject;
                    CurveTool otherCurve = (CurveTool)secondDrawObject;
                    UnitPoint otherFirstUnitPoint = UnitPoint.Empty;
                    UnitPoint thirdSecondUnitPoint = UnitPoint.Empty;
                    if (IntersectionHelper.CurveCurveIntersectionByConsideringCircles(otherCurve, curveTool, ref otherFirstUnitPoint, ref thirdSecondUnitPoint) == 0 || otherFirstUnitPoint == UnitPoint.Empty)
                    {
                        return result;
                    }
                    UnitPoint otherUnitPoint = otherFirstUnitPoint;
                    if (ShapeHelper.IsObjectsConnected(otherCurve, curveTool))
                    {
                        double pointTolerance = 0.01;
                        UnitPoint connectionPoint = ShapeHelper.GetConnectionPoint(otherCurve, curveTool, CommonConstants.CamCorrectCountourTolerance);
                        if (connectionPoint != UnitPoint.Empty)
                        {
                            if (otherFirstUnitPoint.EqualsInPrecision(connectionPoint, pointTolerance) && !thirdSecondUnitPoint.EqualsInPrecision(connectionPoint, pointTolerance))
                            {
                                otherUnitPoint = thirdSecondUnitPoint;
                            }
                            else if (thirdSecondUnitPoint.EqualsInPrecision(connectionPoint, pointTolerance) && !thirdSecondUnitPoint.EqualsInPrecision(connectionPoint, pointTolerance))
                            {
                                otherUnitPoint = otherFirstUnitPoint;
                            }
                        }
                        else
                        {
                            otherUnitPoint = IntersectionHelper.ChooseCurveCurveIntersection(otherCurve, curveTool, otherFirstUnitPoint, thirdSecondUnitPoint);
                        }
                    }
                    else
                    {
                        otherUnitPoint = IntersectionHelper.ChooseCurveCurveIntersection(otherCurve, curveTool, otherFirstUnitPoint, thirdSecondUnitPoint);
                    }
                    if (otherUnitPoint == UnitPoint.Empty)
                    {
                        return result;
                    }
                    result = otherUnitPoint;
                }
                return result;
            }
            return UnitPoint.Empty;
        }

        private static List<CloseShapeTool>? ArrangeSplitLastCutShapes(BevelCuttingType bevelCuttingType, CloseShapeTool? contour)
        {
            if (contour == null)
            {
                return null;
            }
            bool flag = LastCutEdgeHelper.IsLastCutApplied(contour);
            List<IDrawObject>? list = [];
            list = (!flag) ? [.. contour.CloseShapeParam.DrawingObjects] : LastCutEdgeHelper.ArrangeShapesAsPerLastCut(contour.CloseShapeParam.DrawingObjects, isPreview: false);
            if (list != null && list.Count != 0)
            {
                if (flag)
                {
                    if (LoopHelper.HasLoops(contour))
                    {
                        CloseShapeTool closeShapeTool = ShapeHelper.CloneCloseShapeWithSameId(contour);
                        closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
                        closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(list);
                        IDrawObject otherDrawObject = list.Last();
                        List<List<IDrawObject>> loops = LoopHelper.GetLoops(closeShapeTool);
                        if (loops != null)
                        {
                            foreach (List<IDrawObject> item in loops)
                            {
                                IDrawObject secondDrawObject = item.First();
                                IDrawObject drawObject = item.Last();
                                bool isObjectsConnected;
                                if (!(isObjectsConnected = ShapeHelper.IsObjectsConnected(otherDrawObject, secondDrawObject)))
                                {
                                    isObjectsConnected = ShapeHelper.IsObjectsConnected(otherDrawObject, drawObject);
                                }
                                if (isObjectsConnected)
                                {
                                    bool loopsDeleted;
                                    if (!(loopsDeleted = LoopHelper.DeleteLoopsManually(bevelCuttingType, closeShapeTool, item)))
                                    {
                                        return null;
                                    }
                                    if (loopsDeleted && BevelShapeHelper.HasBevelParameters(closeShapeTool))
                                    {
                                        GeneratedCurveAddRemoveHelper.RemoveReplaceGeneratedCurves(closeShapeTool);
                                    }
                                }
                            }
                            list = closeShapeTool.CloseShapeParam.DrawingObjects;
                        }
                    }
                    CloseShapeTool? closeShapeFromShapes = CloseShapeTool.CreateCloseShapeFromShapes([.. list.Take(list.Count - 1)]);
                    List<IDrawObject> drawObjects = [list.Last()];
                    CloseShapeTool? otherCloseShapeFromShapes = CloseShapeTool.CreateCloseShapeFromShapes(drawObjects);
                    if (closeShapeFromShapes is null || otherCloseShapeFromShapes is null)
                    {
                        return null;
                    }
                    List<CloseShapeTool> closeShapes = [];
                    closeShapes = BevelShapeHelper.GroupIntoCloseShapes(closeShapeFromShapes.CloseShapeParam.DrawingObjects);
                    if (closeShapes == null)
                    {
                        return null;
                    }
                    List<CloseShapeTool> otherCloseShapes = [.. closeShapes, otherCloseShapeFromShapes];
                    otherCloseShapes.ForEach(otherCloseShapeTool =>
                    {
                        otherCloseShapeTool.IsOuterShape = contour.IsOuterShape;
                    });
                    return otherCloseShapes;
                }
                CloseShapeTool? thirdCloseShapeFromShapes = CloseShapeTool.CreateCloseShapeFromShapes([.. list]);
                if (thirdCloseShapeFromShapes == null)
                {
                    return null;
                }
                List<CloseShapeTool> thirdCloseShapes = BevelShapeHelper.GroupIntoCloseShapes(thirdCloseShapeFromShapes.CloseShapeParam.DrawingObjects);
                if (thirdCloseShapes == null)
                {
                    return null;
                }
                List<CloseShapeTool> fourthCloseShapes = [.. thirdCloseShapes];
                fourthCloseShapes.ForEach(otherCloseShapeTool =>
                {
                    otherCloseShapeTool.IsOuterShape = contour.IsOuterShape;
                    otherCloseShapeTool.OperationMode = new OperationInfo(contour.OperationMode.Mode);
                });
                return fourthCloseShapes;
            }
            return null;
        }

        private static List<CloseShapeTool>? ArrangeMultipleLastCutShapes(BevelCuttingType bevelCuttingType, CloseShapeTool? closeShape)
        {
            if (closeShape == null)
            {
                return null;
            }
            bool flag = LoopHelper.HasLoops(closeShape);
            IReadOnlyList<IDrawObject>? multipleLastCutEdgeClickOrder = LastCutEdgeHelper.GetMultipleLastCutEdgeClickOrder(bevelCuttingType, MMultipleLastCutEdgeClickOrder);
            List<IDrawObject> thirdDrawObjects = [.. closeShape.CloseShapeParam.DrawingObjects];
            if (flag)
            {
                List<IDrawObject>? list = GetLastCutObjectsWithLoops(bevelCuttingType, closeShape);
                if (list != null)
                {
                    thirdDrawObjects = list;
                }
            }
            IReadOnlyList<List<List<IDrawObject>>>? drawObjects = LastCutEdgeHelper.ArrangeShapesAsPerMultipleLastCut(thirdDrawObjects, multipleLastCutEdgeClickOrder);
            if (drawObjects != null && drawObjects.Count != 0)
            {
                List<List<IDrawObject>> otherDrawObjects = drawObjects[0];
                List<List<IDrawObject>> secondDrawObjects = drawObjects[1];
                List<CloseShapeTool> closeShapes = [];
                List<CloseShapeTool> otherCloseShapes = [];
                List<CloseShapeTool> thirdCloseShapes = [];
                List<CloseShapeTool> fourthCloseShapes = [];
                int num = 0;
                while (true)
                {
                    if (num < otherDrawObjects.Count)
                    {
                        CloseShapeTool? closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes([.. otherDrawObjects[num]]);
                        if (closeShapeTool == null)
                        {
                            break;
                        }
                        closeShapeTool.IsOuterShape = closeShape.IsOuterShape;
                        closeShapeTool.OperationMode = new OperationInfo(closeShape.OperationMode.Mode);
                        if (IsGeneratedConnectionBetweenGroups(otherDrawObjects[num], secondDrawObjects))
                        {
                            fourthCloseShapes.Add(closeShapeTool);
                        }
                        else
                        {
                            closeShapes.Add(closeShapeTool);
                            otherCloseShapes.Add(closeShapeTool);
                        }
                        num++;
                        continue;
                    }
                    int objectIndex = 0;
                    while (true)
                    {
                        if (objectIndex < secondDrawObjects.Count)
                        {
                            CloseShapeTool? closeShapeFromShapes = CloseShapeTool.CreateCloseShapeFromShapes([.. secondDrawObjects[objectIndex]]);
                            if (closeShapeFromShapes == null)
                            {
                                break;
                            }
                            closeShapeFromShapes.IsOuterShape = closeShape.IsOuterShape;
                            closeShapeFromShapes.OperationMode = new OperationInfo(closeShape.OperationMode.Mode);
                            closeShapes.Add(closeShapeFromShapes);
                            thirdCloseShapes.Add(closeShapeFromShapes);
                            objectIndex++;
                            continue;
                        }
                        for (int i = 0; i < otherCloseShapes.Count; i++)
                        {
                            CloseShapeTool otherCloseShape = otherCloseShapes[i];
                            List<IDrawObject> drawingObjects = otherCloseShape.CloseShapeParam.DrawingObjects;
                            foreach (CloseShapeTool item in thirdCloseShapes)
                            {
                                List<IDrawObject> otherDrawingObjects = item.CloseShapeParam.DrawingObjects;
                                IDrawObject drawObject = otherDrawingObjects.First();
                                TrimGeneratedEnd(drawObject, drawingObjects, fromEnd: false);
                                TrimGeneratedEnd(drawObject, drawingObjects, fromEnd: true);
                                if (otherDrawingObjects.Count > 1)
                                {
                                    drawObject = otherDrawingObjects.Last();
                                    TrimGeneratedEnd(drawObject, drawingObjects, fromEnd: false);
                                    TrimGeneratedEnd(drawObject, drawingObjects, fromEnd: true);
                                }
                            }
                        }
                        for (int j = 0; j < fourthCloseShapes.Count; j++)
                        {
                            CloseShapeTool thirdCloseShape = fourthCloseShapes[j];
                            List<IDrawObject> secondDrawingObjects = thirdCloseShape.CloseShapeParam.DrawingObjects;
                            ExtendNeighbourShapes(thirdCloseShapes, secondDrawingObjects);
                        }
                        return closeShapes;
                    }
                    return null;
                }
                return null;
            }
            return null;
        }

        private static List<IDrawObject>? GetLastCutObjectsWithLoops(BevelCuttingType bevelCuttingType, CloseShapeTool closeShape)
        {
            CloseShapeTool closeShapeTool = ShapeHelper.CloneCloseShapeWithSameId(closeShape, includeBevels: true);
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
                        IDrawObject otherDrawObject = item.First();
                        IDrawObject secondDrawObject = item.Last();
                        foreach (IDrawObject firstDrawObject in list)
                        {
                            bool flag;
                            if (!(flag = ShapeHelper.IsObjectsConnected(firstDrawObject, otherDrawObject)))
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

        private List<CloseShapeTool>? SplitByCAxis(List<IDrawObject> drawObjects, BevelCuttingType bevelCuttingType, bool isInner, CommonEnums.ERotationDirection eRotationDirection)
        {
            bool isReversed = false;
            List<IDrawObject> cAxis = CAxisHelper.CalculateCAxis(drawObjects.CloneWithSameId(), bevelCuttingType, !isInner, eRotationDirection, ref isReversed);
            if (isReversed)
            {
                CAxisHelper.SetCAxisStatus(isEnabled: false);
                CAxisHelper.SetInvalidCAxisWarningMessageStatus();
                CAxisHelper.SetInvalidShape(RequireCamShape());
                return null;
            }
            List<CloseShapeTool> list = GroupConnectedShapes(cAxis);
            list?.ForEach(closeShape =>
            {
                closeShape.IsOuterShape = !isInner;
            });
            return list;
        }

        private static List<CloseShapeTool> GroupConnectedShapes(List<IDrawObject> drawObjects)
        {
            ArgumentNullException.ThrowIfNull(drawObjects);
            if (drawObjects.Count != 0)
            {
                if (drawObjects.Count == 1)
                {
                    CloseShapeTool item = CloseShapeTool.CreateCloseShapeFromShapes([.. drawObjects])
                        ?? throw new InvalidOperationException("A non-empty shape list must produce a close shape.");
                    List<CloseShapeTool> list = [item];
                    return list;
                }
                List<CloseShapeTool> closeShapes = [];
                List<List<IDrawObject>> otherDrawObjects = [];
                List<IDrawObject> thirdDrawObjects = [];
                foreach (IDrawObject drawObject in drawObjects)
                {
                    if (drawObject.OperationMode.Mode != CommonEnums.EOperationMode.OpenShape)
                    {
                        thirdDrawObjects.Add(drawObject);
                    }
                    else if (thirdDrawObjects.Count > 0)
                    {
                        otherDrawObjects.Add([.. thirdDrawObjects]);
                        thirdDrawObjects.Clear();
                    }
                }
                if (thirdDrawObjects.Count > 0)
                {
                    otherDrawObjects.Add([.. thirdDrawObjects]);
                    thirdDrawObjects.Clear();
                }
                IDrawObject? openShape = drawObjects.FirstOrDefault(secondDrawObject => secondDrawObject.OperationMode.Mode == CommonEnums.EOperationMode.OpenShape);
                IDrawObject? otherDrawObject = openShape is null ? null : ShapeHelper.GetPreviousNonLoopShape(openShape, drawObjects);
                if (openShape is not null && otherDrawObject != null)
                {
                    List<IDrawObject>? matchingGroup = otherDrawObjects.FirstOrDefault(source => source.Any(secondDrawObject => secondDrawObject.Id == otherDrawObject.Id || secondDrawObject.FamilyId == otherDrawObject.FamilyId));
                    int num = matchingGroup is null ? -1 : otherDrawObjects.IndexOf(matchingGroup);
                    if (num != -1)
                    {
                        openShape.ShapeParam.IsLastCut = true;
                        num++;
                        if (num >= otherDrawObjects.Count)
                        {
                            otherDrawObjects.Add([openShape]);
                        }
                        else
                        {
                            otherDrawObjects.Insert(num, [openShape]);
                        }
                    }
                }
                List<IDrawObject> fourthDrawObjects = otherDrawObjects.First();
                _ = otherDrawObjects.Remove(fourthDrawObjects);
                otherDrawObjects.Add(fourthDrawObjects);
                {
                    foreach (List<IDrawObject> group in otherDrawObjects)
                    {
                        CloseShapeTool closeShape = CloseShapeTool.CreateCloseShapeFromShapes([.. group])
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
                    List<IDrawObject> drawObjects = [.. closeShapeTool.CloseShapeParam.DrawingObjects.Where(otherDrawObject => otherDrawObject.OperationMode.Mode == CommonEnums.EOperationMode.MicroJoint)];
                    List<CloseShapeTool>? list = MicroJointHelper.SplitIntoCutContours(closeShapeTool);
                    if (list != null && list.Count != 0)
                    {
                        bool startMoved = false;
                        bool endUnchanged = true;
                        bool flag = true;
                        for (int num = 0; num < 2; num++)
                        {
                            if (num > 0)
                            {
                                startMoved = true;
                                endUnchanged = false;
                            }
                            for (int index = 0; index < 2; index++)
                            {
                                if (index > 0)
                                {
                                    flag = false;
                                }
                                for (int contourIndex = 0; contourIndex < list.Count; contourIndex++)
                                {
                                    CloseShapeTool closeShape = list[contourIndex];
                                    if (closeShape.OperationMode.Mode == CommonEnums.EOperationMode.MicroJoint)
                                    {
                                        continue;
                                    }
                                    IDrawObject? drawObject = null;
                                    drawObject = (!flag) ? closeShape.CloseShapeParam.DrawingObjects.FirstOrDefault() : closeShape.CloseShapeParam.DrawingObjects.LastOrDefault();
                                    if (drawObject == null)
                                    {
                                        continue;
                                    }
                                    List<IDrawObject> connectedChain = ShapeHelper.GetConnectedChain(drawObject, startMoved, endUnchanged, drawObjects, CommonConstants.MeetTolerance);
                                    if (connectedChain != null && connectedChain.Count != 0)
                                    {
                                        CloseShapeTool otherCloseShape = CloseShapeTool.CreateCloseShapeFromShapes(connectedChain)
                                            ?? throw new LeadPointFailedException();
                                        otherCloseShape.IsOuterShape = closeShapeTool.IsOuterShape;
                                        otherCloseShape.OperationMode.Mode = CommonEnums.EOperationMode.MicroJoint;
                                        int nextIndex = contourIndex + 1;
                                        if (nextIndex >= list.Count)
                                        {
                                            list.Add(otherCloseShape);
                                        }
                                        else
                                        {
                                            list.Insert(nextIndex, otherCloseShape);
                                        }
                                        connectedChain.ForEach(secondDrawObject =>
                                        {
                                            _ = drawObjects.Remove(secondDrawObject);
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

        private static bool TryValidateLeads(LastCutCloseShapeLeadPoint? lastCutCloseShapeLeadPoint, NewLeadPointInput newLeadPointInput, bool includeAllTypes)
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
                    if (lastCutEdgeLeadPoint.Type == BevelCuttingType.Side || !includeAllTypes)
                    {
                        CloseShapeTool? closeShapeTool = LastCutEdgeHelper.BuildLastCutContour(lastCutCloseShapeLeadPoint, lastCutEdgeLeadPoint.Type);
                        if (closeShapeTool is null)
                        {
                            return false;
                        }
                        closeShapeTool.IsOuterShape = !flag;
                        LeadPoint leadPoint = lastCutEdgeLeadPoint;
                        return TryFitLead(closeShapeTool, ref leadPoint, flag) && !LeadValidationHelper.CheckLeadPointCamShapeIntersection(lastCutEdgeLeadPoint, newLeadPointInput.NestedShapesOrEmpty);
                    }
                }
                return true;
            }
            return false;
        }

        private static bool TryFitLead(CloseShapeTool closeShape, ref LeadPoint leadPoint, bool checkIntersection)
        {
            _ = Configuration.GetConfiguration().DefaultLeadSettings;
            bool flag = leadPoint.LeadOutLength > 0.0;
            bool hasLeadIn = leadPoint.LeadInLength > 0.0;
            bool hasLeadOut = leadPoint.LeadOutLength > 0.0;
            bool hasSecondLeadIn = leadPoint.LeadInLength > 0.0;
            bool isLeadPointValid;
            if (checkIntersection)
            {
                if (hasLeadIn)
                {
                    if (!(isLeadPointValid = closeShape.IsLeadPointValid(leadPoint.LeadInPoint, leadPoint.IsOuterLead)))
                    {
                        return false;
                    }
                }
                else
                {
                    isLeadPointValid = true;
                }
                if (isLeadPointValid && flag && !(isLeadPointValid = closeShape.IsLeadPointValid(leadPoint.LeadOutPoint, leadPoint.IsOuterLead)))
                {
                    return false;
                }
            }
            else
            {
                if (hasSecondLeadIn)
                {
                    if (!(isLeadPointValid = closeShape.IsLeadPointValid(leadPoint.LeadInPoint, leadPoint.IsOuterLead)))
                    {
                        return false;
                    }
                }
                else
                {
                    isLeadPointValid = true;
                }
                if (isLeadPointValid && hasLeadOut && !(isLeadPointValid = closeShape.IsLeadPointValid(leadPoint.LeadOutPoint, leadPoint.IsOuterLead)))
                {
                    return false;
                }
            }
            return isLeadPointValid && !LeadValidationHelper.CheckLeadPointCloseShapeIntersection(leadPoint, (CloseShapeTool)closeShape.Clone());
        }

        public static void SetCloseShapeEligibility(bool mIsSideCloseShapeEligible, bool mIsTopCloseShapeEligible, bool mIsBottomCloseShapeEligible)
        {
            MIsSideCloseShapeEligible = mIsSideCloseShapeEligible;
            MIsTopCloseShapeEligible = mIsTopCloseShapeEligible;
            MIsBottomCloseShapeEligible = mIsBottomCloseShapeEligible;
        }

        public static void SetMultipleLastCutEdgeClickOrder(MultipleLastCutEdgeClickOrder multipleLastCutEdgeClickOrder)
        {
            MMultipleLastCutEdgeClickOrder = multipleLastCutEdgeClickOrder;
        }

        private void ArrangeForBevel(BevelCuttingType bevelCuttingType, CloseShapeTool? closeShape, CommonEnums.EArc3PDirection eArc3PDirection, bool reverseForBevel = false)
        {
            if (closeShape != null)
            {
                if (reverseForBevel && bevelCuttingType != BevelCuttingType.Side)
                {
                    reverseForBevel = !BevelShapeHelper.CanBevelEdgesMakeCloseShapeBasedOnObjectsConnection(OriginalSideCloseShape, bevelCuttingType);
                }
                List<IDrawObject> list = reverseForBevel ? ShapeHelper.ArrangeShapesInOrderAsPerReference(OriginalSideCloseShape, closeShape.CloseShapeParam.DrawingObjects) : ShapeHelper.ArrangeShapesInContinuousOrder(closeShape.CloseShapeParam.DrawingObjects, eArc3PDirection, keepIds: true);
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
            List<IDrawObject> secondDrawObjects = [.. closeShape.CloseShapeParam.DrawingObjects];
            switch (bevelCuttingType)
            {
                case BevelCuttingType.Side:
                    AddShapeGroup(SideLeadPointsObjectsCollection, secondDrawObjects);
                    break;
                case BevelCuttingType.Top:
                    AddShapeGroup(TopLeadPointsObjectsCollection, secondDrawObjects);
                    break;
                case BevelCuttingType.Bottom:
                    AddShapeGroup(BottomLeadPointsObjectsCollection, secondDrawObjects);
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
                TopLeadPointsObjectsCollection.ForEach(drawObjects =>
                {
                    lastCutCloseShapeLeadPoint.TopLeadPointsObjectsCollection.Add(drawObjects.CloneWithSameId());
                });
            }
            if (lastCutCloseShapeLeadPoint.SideLeadPointsObjectsCollection != null)
            {
                SideLeadPointsObjectsCollection.ForEach(otherDrawObjects =>
                {
                    lastCutCloseShapeLeadPoint.SideLeadPointsObjectsCollection.Add(otherDrawObjects.CloneWithSameId());
                });
            }
            if (lastCutCloseShapeLeadPoint.BottomLeadPointsObjectsCollection != null)
            {
                BottomLeadPointsObjectsCollection.ForEach(secondDrawObjects =>
                {
                    lastCutCloseShapeLeadPoint.BottomLeadPointsObjectsCollection.Add(secondDrawObjects.CloneWithSameId());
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
        public static LeadPoint? CreateTransformedLastCutLead(CAMShapeTool camShapeTool, CloseShapeTool firstCloseShape, CloseShapeTool secondCloseShape, Configuration configuration, bool allowIntersection, List<CAMShapeTool> camShapes, LastCutCloseShapeLeadPoint? otherLastCutCloseShapeLeadPoint = null)
        {
            LeadPointValidityInput leadPointValidityInput = LeadPointValidityInput.EnableValidationConditions();
            NewLeadPointInput newLeadPointInput = new(secondCloseShape, camShapeTool, camShapes, leadPointValidityInput, null, configuration)
            {
                BevelType = BevelCuttingType.Side,
                OriginalSideCloseShape = firstCloseShape,
                IsAllowedToValidate = true
            };
            newLeadPointInput.Validity.IsCheckIntersectionWithOtherShapes = !allowIntersection;
            try
            {
                MOldLeadPoint = otherLastCutCloseShapeLeadPoint;
                LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint = new(newLeadPointInput, allowIntersection);
                MOldLeadPoint = null;
                lastCutCloseShapeLeadPoint.OriginalDrawObject = firstCloseShape;
                return lastCutCloseShapeLeadPoint;
            }
            catch (LeadPointFailedException)
            {
                if (!CAxisHelper.GetCAxisStatus())
                {
                    CAxisHelper.SetInvalidCAxisWarningMessageStatus();
                    CAxisHelper.SetInvalidShape(camShapeTool);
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
            int leadIndex = toolPath.IndexOf(this);
            if (Clone() is not LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint)
            {
                throw new LeadPointFailedException();
            }
            LastCutEdgeLeadPoint lastCutEdgeLeadPoint = lastCutCloseShapeLeadPoint.LastCutEdgeLeadPoints[childLeadPointIndex];
            if (deleteLeadIn)
            {
                if (LastCutEdgeLeadPoints.Count > 1)
                {
                    List<LeadPoint> list = [.. lastCutCloseShapeLeadPoint.LastCutEdgeLeadPoints.Cast<LeadPoint>()];
                    if (DeleteLeadInLeadOutHelper.DeleteLeadIn(list, lastCutEdgeLeadPoint))
                    {
                        lastCutCloseShapeLeadPoint.LastCutEdgeLeadPoints = [.. list.Cast<LastCutEdgeLeadPoint>()];
                        LeadHelper.ReplaceLeadPointWithUndo(camCanvas, toolPath, this, lastCutCloseShapeLeadPoint, leadIndex);
                    }
                }
                else
                {
                    _ = DeleteLeadInLeadOutHelper.DeleteLeadIn(toolPath, this);
                }
            }
            else if (DeleteLeadInLeadOutHelper.DeleteLeadOut(lastCutEdgeLeadPoint))
            {
                LeadHelper.ReplaceLeadPointWithUndo(camCanvas, toolPath, this, lastCutCloseShapeLeadPoint, leadIndex);
            }
        }

        public override List<LeadPoint> Export()
        {
            return [.. LastCutEdgeLeadPoints.Cast<LeadPoint>()];
        }

        public override List<IDrawObject> GetLeadPointDrawingObjectsToDraw(BevelCuttingType bevelType)
        {
            List<List<IDrawObject>> secondDrawObjects = [.. SideLeadPointsObjectsCollection];
            if (bevelType == BevelCuttingType.Top)
            {
                secondDrawObjects = [.. TopLeadPointsObjectsCollection];
            }
            else if (bevelType == BevelCuttingType.Bottom)
            {
                secondDrawObjects = [.. BottomLeadPointsObjectsCollection];
            }
            List<LeadPoint> leadPoints = [.. LastCutEdgeLeadPoints.Where(lastCutEdgeLeadPoint => lastCutEdgeLeadPoint.Type == bevelType).OfType<LeadPoint>()];
            return CollectLeadObjects(secondDrawObjects, leadPoints);
        }

        private static List<IDrawObject> CollectLeadObjects(List<List<IDrawObject>>? secondDrawObjects, List<LeadPoint> leadPoints)
        {
            List<IDrawObject> drawObjects = [];
            if (secondDrawObjects != null && secondDrawObjects.Count != 0)
            {
                if (secondDrawObjects.Count == leadPoints.Count)
                {
                    int num = leadPoints.Sum(otherLeadPoint => otherLeadPoint.DrawObjects.Count);
                    int totalCount = secondDrawObjects.Sum(group => group.Count);
                    if (num != totalCount)
                    {
                        List<List<IDrawObject>> firstDrawObjects = [];
                        leadPoints.ForEach(secondLeadPoint =>
                        {
                            firstDrawObjects.Add([.. secondLeadPoint.DrawObjects]);
                        });
                        secondDrawObjects = LeadHelper.SimplifyShapeGroups(firstDrawObjects, secondDrawObjects);
                        if (secondDrawObjects == null || secondDrawObjects.Count == 0)
                        {
                            return drawObjects;
                        }
                    }
                    secondDrawObjects.ForEach(source =>
                    {
                        drawObjects.AddRange([.. source]);
                    });
                    return drawObjects;
                }
                List<List<IDrawObject>> list = [.. secondDrawObjects];
                for (int index = 0; index < list.Count; index++)
                {
                    List<IDrawObject> otherDrawObjects = list[index];
                    if (otherDrawObjects != null && otherDrawObjects.Count != 0)
                    {
                        IDrawObject? drawObject = otherDrawObjects.FirstOrDefault(otherDrawObject => otherDrawObject.OperationMode.Mode == CommonEnums.EOperationMode.Cutting);
                        drawObject ??= otherDrawObjects.FirstOrDefault();
                        LeadPoint? leadPoint = LeadHelper.FindLeadPointOfShape(drawObject, leadPoints);
                        if (leadPoint != null)
                        {
                            drawObjects.AddRange([.. leadPoint.DrawObjects]);
                            _ = leadPoints.Remove(leadPoint);
                        }
                        else
                        {
                            drawObjects.AddRange(otherDrawObjects);
                        }
                        list.RemoveAt(index);
                        index--;
                    }
                }
                return drawObjects;
            }
            leadPoints.ForEach(thirdLeadPoint =>
            {
                drawObjects.AddRange([.. thirdLeadPoint.DrawObjects]);
            });
            return drawObjects;
        }

        protected override CloseShapeTool? GetSideCloseShape()
        {
            return OriginalSideCloseShape;
        }

    }
}
