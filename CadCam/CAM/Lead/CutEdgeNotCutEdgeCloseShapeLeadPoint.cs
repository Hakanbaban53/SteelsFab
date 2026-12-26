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

        public CutEdgeNotCutEdgeCloseShapeLeadPoint(LeadPoint leadPoint)
            : base(leadPoint)
        {
            CutEdgeNotCutEdgeLeadPoints = [];
        }

        public CutEdgeNotCutEdgeCloseShapeLeadPoint(LeadSettings leadSettings, bool isInner)
            : base(leadSettings, isInner)
        {
            CutEdgeNotCutEdgeLeadPoints = [];
            IsOuterLead = !isInner;
            IsLiloPointOnShapeDifferent = false;
            OperationMode = CommonEnums.EOperationMode.Cutting;
            CuttingDirection = isInner ? CommonEnums.ERotationDirection.CCW : CommonEnums.ERotationDirection.CW;
        }

        public CutEdgeNotCutEdgeCloseShapeLeadPoint(NewLeadPointInput newLeadPointInput, bool isInner)
            : this((newLeadPointInput ?? throw new ArgumentNullException(nameof(newLeadPointInput))).GetLeadSettings(), isInner)
        {
            OriginalSideCloseShape = newLeadPointInput.OriginalSideCloseShape;
            CAMShapeTool targetCamShape = newLeadPointInput.RequireTargetCamShape();
            CloseShapeTool closeShapeTool = newLeadPointInput.RequireTargetCloseShape();
            bool isAllowedToValidate = newLeadPointInput.IsAllowedToValidate;
            Type = newLeadPointInput.BevelType;
            CamShape = targetCamShape;
            DrawObjects = closeShapeTool.CloseShapeParam.DrawingObjects.CloneWithSameId();
            OriginalDrawObject = closeShapeTool;
            IsOuterLead = !isInner;
            newLeadPointInput.IsValid = TryBuildNew(this, newLeadPointInput, isInner);
            newLeadPointInput.IsAllowedToValidate = isAllowedToValidate;
            if (!newLeadPointInput.IsValid.Value)
            {
                throw new LeadPointFailedException();
            }
        }

        private bool TryBuildNew(CutEdgeNotCutEdgeCloseShapeLeadPoint cutEdgeNotCutEdgeCloseShapeLeadPoint, NewLeadPointInput newLeadPointInput, bool isInner)
        {
            _ = new List<CutEdgeNotCutEdgeLeadPoint>();
            CloseShapeTool? closeShapeTool = ShapeHelper.CloneCloseShapeWithSameId(newLeadPointInput.RequireTargetCloseShape(), includeBevels: true);
            bool hasMicroJoint = MicroJointHelper.HasMicroJoint(closeShapeTool);
            bool flag = CommonCutHelper.HasCommonCut(closeShapeTool);
            CommonEnums.EArc3PDirection eArc3PDirection = isInner ? CommonEnums.EArc3PDirection.kCCW : CommonEnums.EArc3PDirection.kCW;
            ArrangeInDirection(closeShapeTool, eArc3PDirection);
            DrawObjects = ShapeHelper.ArrangeShapesInContinuousOrder(DrawObjects, isInner ? CommonEnums.EArc3PDirection.kCCW : CommonEnums.EArc3PDirection.kCW, keepIds: true);
            CloseShapeTool closeShape = newLeadPointInput.RequireTargetCloseShape();
            if (closeShape.IsOuterShape)
            {
                CloseShapeTool cuttingContour = CreateCuttingContour(DrawObjects, closeShape.CloseShapeCuttingSequence, keepSequence: true);
                cuttingContour.IsOuterShape = closeShape.IsOuterShape;
                BevelShapeHelper.CopyBevelCloseShapes(cuttingContour, closeShape);
                DrawObjects = MergeBevelToSideWhileSideIsZero(cuttingContour);
            }
            if (HasSideAndBevelTransition(closeShape))
            {
                List<IDrawObject> list = CAxisHelper.CalculateCAxisForTranistLeadPointObjects(DrawObjects, CuttingDirection, closeShape.IsOuterShape, isPreview: true) ?? throw new LeadPointFailedException();
                DrawObjects = list;
            }
            closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
            closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(DrawObjects);
            List<CloseShapeTool>? closeShapes = SplitIntoEdgeContours(closeShapeTool, hasMicroJoint);
            if (closeShapes != null && closeShapes.Count != 0)
            {
                int num = 0;
                while (true)
                {
                    if (num < closeShapes.Count)
                    {
                        CloseShapeTool otherCloseShape = closeShapes[num];
                        if (otherCloseShape != null && IsStartPointOnContour(otherCloseShape, newLeadPointInput))
                        {
                            List<CutEdgeNotCutEdgeLeadPoint>? cutEdgeNotCutEdgeLeadPoints = ApplicationInfo.ApplicationMode != CommonEnums.EApplicationMode.PipeCam
                                ? CreateEdgeLeadPoints(BevelCuttingType.Side, otherCloseShape, newLeadPointInput, hasMicroJoint, flag)
                                : (!BevelShapeHelper.HasBevelParameters(otherCloseShape)) ? CreateEdgeLeadPoints(BevelCuttingType.Side, otherCloseShape, newLeadPointInput, hasMicroJoint, flag) : CreateEdgeLeadPoints(BevelCuttingType.Top, otherCloseShape, newLeadPointInput, hasMicroJoint, flag);
                            if (cutEdgeNotCutEdgeLeadPoints == null)
                            {
                                break;
                            }
                            cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints.AddRange(cutEdgeNotCutEdgeLeadPoints);
                        }
                        num++;
                        continue;
                    }
                    if (!flag && !IsValidLeadPoint(cutEdgeNotCutEdgeCloseShapeLeadPoint, newLeadPointInput))
                    {
                        LeadHelper.SetLeadDistortionWarning(mLeadWillDistortShapes: true);
                    }
                    cutEdgeNotCutEdgeCloseShapeLeadPoint.LeadInPoint = cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints.First().LeadInPoint;
                    cutEdgeNotCutEdgeCloseShapeLeadPoint.LiPointOnShape = cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints.First().LiPointOnShape;
                    cutEdgeNotCutEdgeCloseShapeLeadPoint.LeadOutPoint = cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints.Last().LeadOutPoint;
                    cutEdgeNotCutEdgeCloseShapeLeadPoint.LoPointOnShape = cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints.Last().LoPointOnShape;
                    cutEdgeNotCutEdgeCloseShapeLeadPoint.LiloPointOnShape = cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints.Last().LiloPointOnShape;
                    return true;
                }
                return false;
            }
            return false;
        }

        private static bool IsStartPointOnContour(CloseShapeTool closeShape, LeadPointInput leadPointInput)
        {
            return leadPointInput is not NewLeadPointManuallyInput || closeShape.IsPointOn(((NewLeadPointManuallyInput)leadPointInput).MousePoint, isAllPoints: false);
        }

        private List<CutEdgeNotCutEdgeLeadPoint>? CreateEdgeLeadPoints(BevelCuttingType bevelType, CloseShapeTool closeShape, NewLeadPointInput secondNewLeadPointInput, bool hasMicroJoint, bool isInner)
        {
            bool isOuterShape = closeShape.IsOuterShape;
            List<CloseShapeTool>? list;
            if (bevelType != BevelCuttingType.Side && ApplicationInfo.ApplicationMode == CommonEnums.EApplicationMode.CAM)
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
            List<CutEdgeNotCutEdgeLeadPoint> cutEdgeNotCutEdgeLeadPoints = [];
            foreach (CloseShapeTool otherCloseShape in list)
            {
                NewLeadPointInput newLeadPointInput = new(otherCloseShape, secondNewLeadPointInput.TargetCamShape, secondNewLeadPointInput.NestedShapesOrEmpty, secondNewLeadPointInput.Validity, secondNewLeadPointInput.WarnIntersectionAction, secondNewLeadPointInput.Configuration)
                {
                    OriginalSideCloseShape = secondNewLeadPointInput.OriginalSideCloseShape,
                    BevelType = bevelType
                };
                NewLeadPointInput otherNewLeadPointInput = newLeadPointInput;
                if (LeadPointFactory.CreateCutEdgeNotCutEdgeLead(otherNewLeadPointInput, hasMicroJoint, isInner) is CutEdgeNotCutEdgeLeadPoint item)
                {
                    cutEdgeNotCutEdgeLeadPoints.Add(item);
                    continue;
                }
                return null;
            }
            return cutEdgeNotCutEdgeLeadPoints;
        }

        private static List<CloseShapeTool>? SplitIntoEdgeContours(CloseShapeTool closeShape, bool hasMicroJoints)
        {
            if (closeShape != null && closeShape.CloseShapeParam.DrawingObjects != null)
            {
                List<IDrawObject> edges = CutEdgeNotCutEdgeHelper.FillMissingModes([.. closeShape.CloseShapeParam.DrawingObjects]);
                if (CutEdgeNotCutEdgeHelper.SplitByMode(edges, hasMicroJoints) is not { } split)
                {
                    return null;
                }
                List<List<IDrawObject>> item = split.CutEdges;
                if (item != null && item.Count != 0)
                {
                    List<CloseShapeTool> list = [];
                    int num = 0;
                    while (true)
                    {
                        if (num < item.Count)
                        {
                            List<IDrawObject> drawObjects = item[num];
                            if (drawObjects != null && drawObjects.Count != 0)
                            {
                                CloseShapeTool? closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes([.. drawObjects]);
                                if (closeShapeTool == null)
                                {
                                    break;
                                }
                                closeShapeTool.IsOuterShape = closeShape.IsOuterShape;
                                closeShapeTool.OperationMode = new OperationInfo(closeShape.OperationMode.Mode);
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

        public static bool IsValidLeadPoint(CutEdgeNotCutEdgeCloseShapeLeadPoint? cutEdgeNotCutEdgeCloseShapeLeadPoint, NewLeadPointInput newLeadPointInput)
        {
            if (cutEdgeNotCutEdgeCloseShapeLeadPoint == null)
            {
                return false;
            }
            if (cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints != null && cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints.Count != 0)
            {
                using List<CutEdgeNotCutEdgeLeadPoint>.Enumerator enumerator = cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints.GetEnumerator();
                if (enumerator.MoveNext())
                {
                    ArgumentNullException.ThrowIfNull(newLeadPointInput);
                    CutEdgeNotCutEdgeLeadPoint current = enumerator.Current;
                    bool flag = !cutEdgeNotCutEdgeCloseShapeLeadPoint.RequireOriginalSideCloseShape().IsOuterShape;
                    CloseShapeTool? closeShapeTool = CutEdgeNotCutEdgeHelper.ToCloseShape(cutEdgeNotCutEdgeCloseShapeLeadPoint);
                    (closeShapeTool ?? throw new UnreachableException("closeShapeTool has no value.")).IsOuterShape = !flag;
                    LeadPoint leadPoint = current;
                    return IsValidLeadPoints(closeShapeTool, ref leadPoint, flag) && !LeadValidationHelper.CheckLeadPointCamShapeIntersectionV2(current, newLeadPointInput.NestedShapesOrEmpty);
                }
                return true;
            }
            return false;
        }

        public static bool IsValidLeadPoints(CloseShapeTool? closeShape, ref LeadPoint leadPoint, bool allowIntersection)
        {
            _ = Configuration.GetConfiguration().DefaultLeadSettings;
            ArgumentNullException.ThrowIfNull(closeShape);
            ArgumentNullException.ThrowIfNull(leadPoint);
            bool flag = leadPoint.LeadOutLength > 0.0;
            bool hasLeadIn = leadPoint.LeadInLength > 0.0;
            bool hasLeadOut = leadPoint.LeadOutLength > 0.0;
            bool hasSecondLeadIn = leadPoint.LeadInLength > 0.0;
            bool isLeadPointValid;
            if (allowIntersection)
            {
                if (hasLeadIn)
                {
                    ArgumentNullException.ThrowIfNull(closeShape);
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

        private static void ArrangeInDirection(CloseShapeTool? closeShape, CommonEnums.EArc3PDirection eArc3PDirection)
        {
            if (closeShape != null)
            {
                List<IDrawObject> list = ShapeHelper.ArrangeShapesInContinuousOrder(closeShape.CloseShapeParam.DrawingObjects, eArc3PDirection, keepIds: true);
                if (list != null && list.Count != 0)
                {
                    closeShape.CloseShapeParam.DrawingObjects.Clear();
                    closeShape.CloseShapeParam.DrawingObjects.AddRange(list);
                }
            }
        }

        protected override LeadPoint CloneMember()
        {
            CutEdgeNotCutEdgeCloseShapeLeadPoint cutEdgeNotCutEdgeCloseShapeLeadPoint = new(this)
            {
                OriginalSideCloseShape = OriginalSideCloseShape
            };
            CutEdgeNotCutEdgeLeadPoints.ForEach(cutEdgeNotCutEdgeLeadPoint =>
            {
                if (cutEdgeNotCutEdgeLeadPoint != null)
                {
                    cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints.Add((CutEdgeNotCutEdgeLeadPoint)cutEdgeNotCutEdgeLeadPoint.Clone());
                }
            });
            return cutEdgeNotCutEdgeCloseShapeLeadPoint;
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

        public static LeadPoint? MirrorCutEdgeNotCutEdgeCloseShapeLeadPoints(CAMShapeTool camShapeTool, CloseShapeTool firstCloseShape, CloseShapeTool secondCloseShape, Configuration configuration, bool ignoreIntersection, List<CAMShapeTool> camShapes, CutEdgeNotCutEdgeCloseShapeLeadPoint? otherCutEdgeNotCutEdgeCloseShapeLeadPoint = null)
        {
            LeadPointValidityInput leadPointValidityInput = LeadPointValidityInput.EnableValidationConditions();
            NewLeadPointInput newLeadPointInput = new(secondCloseShape, camShapeTool, camShapes, leadPointValidityInput, null, configuration)
            {
                BevelType = BevelCuttingType.Side,
                OriginalSideCloseShape = firstCloseShape,
                IsAllowedToValidate = true
            };
            newLeadPointInput.Validity.IsCheckIntersectionWithOtherShapes = !ignoreIntersection;
            try
            {
                CutEdgeNotCutEdgeCloseShapeLeadPoint cutEdgeNotCutEdgeCloseShapeLeadPoint = new(newLeadPointInput, ignoreIntersection)
                {
                    OriginalDrawObject = firstCloseShape
                };
                if (otherCutEdgeNotCutEdgeCloseShapeLeadPoint != null)
                {
                    for (int i = 0; i < cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints.Count; i++)
                    {
                        CutEdgeNotCutEdgeLeadPoint otherCutEdgeNotCutEdgeLeadPoint = cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints[i];
                        bool flag = false;
                        foreach (CutEdgeNotCutEdgeLeadPoint cutEdgeNotCutEdgeLeadPoint in otherCutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints)
                        {
                            if (flag = cutEdgeNotCutEdgeLeadPoint.IsLeadOnSameObject(otherCutEdgeNotCutEdgeLeadPoint))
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
                    CAxisHelper.SetInvalidShape(camShapeTool);
                }
                return null;
            }
        }

        public override bool IsPointOnLeadPointDrawingObjects(UnitPoint point, double halfLineWidth = 0.1)
        {
            return CutEdgeNotCutEdgeLeadPoints.Any(cutEdgeNotCutEdgeLeadPoint => cutEdgeNotCutEdgeLeadPoint.IsPointOnLeadPointDrawingObjects(point, halfLineWidth));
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
            CutEdgeNotCutEdgeCloseShapeLeadPoint? cutEdgeNotCutEdgeCloseShapeLeadPoint = Clone() as LeadPoint as CutEdgeNotCutEdgeCloseShapeLeadPoint;
            CutEdgeNotCutEdgeLeadPoint cutEdgeNotCutEdgeLeadPoint = (cutEdgeNotCutEdgeCloseShapeLeadPoint ?? throw new UnreachableException("cutEdgeNotCutEdgeCloseShapeLeadPoint has no value.")).CutEdgeNotCutEdgeLeadPoints[childLeadPointIndex];
            if (deleteLeadIn)
            {
                if (CutEdgeNotCutEdgeLeadPoints.Count > 1)
                {
                    List<LeadPoint> list = [.. cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints.Cast<LeadPoint>()];
                    if (DeleteLeadInLeadOutHelper.DeleteLeadIn(list, cutEdgeNotCutEdgeLeadPoint))
                    {
                        cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints = [.. list.Cast<CutEdgeNotCutEdgeLeadPoint>()];
                        LeadHelper.ReplaceLeadPointWithUndo(camCanvas, toolPath, this, cutEdgeNotCutEdgeCloseShapeLeadPoint, leadIndex);
                    }
                }
                else
                {
                    _ = DeleteLeadInLeadOutHelper.DeleteLeadIn(toolPath, this);
                }
            }
            else if (DeleteLeadInLeadOutHelper.DeleteLeadOut(cutEdgeNotCutEdgeLeadPoint))
            {
                LeadHelper.ReplaceLeadPointWithUndo(camCanvas, toolPath, this, cutEdgeNotCutEdgeCloseShapeLeadPoint, leadIndex);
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
                CommonEnums.EArc3PDirection eArc3PDirection = (!OriginalSideCloseShape.IsOuterShape) ? CommonEnums.EArc3PDirection.kCCW : CommonEnums.EArc3PDirection.kCW;
                list = ShapeHelper.ArrangeShapesInContinuousOrder(list, eArc3PDirection, keepIds: true);
                list = CutEdgeNotCutEdgeHelper.FillMissingModes([.. list]);
                if (CutEdgeNotCutEdgeHelper.SplitByMode(list, MicroJointHelper.HasMicroJoint(list)) is not { } split)
                {
                    return null;
                }
                List<List<IDrawObject>> item = split.CutEdges;
                List<List<IDrawObject>> drawObjects = split.Others;
                List<CutEdgeNotCutEdgeLeadPoint> cutEdgeNotCutEdgeLeadPoints = [.. CutEdgeNotCutEdgeLeadPoints];
                List<LeadPoint> leadPoints = [];
                List<List<IDrawObject>>? chains = [];
                if (item != null && item.Count > 0)
                {
                    for (int i = 0; i < item.Count; i++)
                    {
                        List<IDrawObject> otherDrawObjects = item[i];
                        if (otherDrawObjects == null || otherDrawObjects.Count == 0)
                        {
                            continue;
                        }
                        List<LeadPoint> leadPointsUsingShapes = FindLeadPointsUsingShapes(otherDrawObjects, cutEdgeNotCutEdgeLeadPoints, leadPoints);
                        if (leadPointsUsingShapes != null && leadPointsUsingShapes.Count != 0)
                        {
                            for (int j = 0; j < leadPointsUsingShapes.Count; j++)
                            {
                                LeadPoint leadPoint = leadPointsUsingShapes[j];
                                if (leadPoint != null)
                                {
                                    chains.Add([.. leadPoint.DrawObjects]);
                                    leadPoints.Add(leadPoint);
                                }
                            }
                        }
                        else
                        {
                            chains.Add(otherDrawObjects);
                        }
                        item.RemoveAt(i);
                        i--;
                    }
                }
                if (chains != null && chains.Count > 0 && drawObjects != null && drawObjects.Count > 0)
                {
                    chains.AddRange(drawObjects);
                }
                chains = ShapeHelper.MergeShapesAccordingToConnection(chains, useFirstStart: false, useSecondStart: true, CommonConstants.MeetTolerance);
                if (chains != null && chains.Count != 0)
                {
                    List<IDrawObject> thirdDrawObjects = [];
                    chains.ForEach(thirdDrawObjects.AddRange);
                    return thirdDrawObjects;
                }
                return null;
            }
            return null;
        }

        private static List<LeadPoint> FindLeadPointsUsingShapes(List<IDrawObject> drawObjects, List<CutEdgeNotCutEdgeLeadPoint> cutEdgeNotCutEdgeLeadPoints, List<LeadPoint> leadPoints)
        {
            List<LeadPoint> list = [];
            using List<CutEdgeNotCutEdgeLeadPoint>.Enumerator enumerator = cutEdgeNotCutEdgeLeadPoints.GetEnumerator();
            while (enumerator.MoveNext())
            {
                Predicate<LeadPoint>? predicate = null;
                CutEdgeNotCutEdgeLeadPoint cutEdgeNotCutEdgeLeadPoint = enumerator.Current;
                predicate = leadPoint => leadPoint == cutEdgeNotCutEdgeLeadPoint;
                if (!leadPoints.Exists(predicate) && cutEdgeNotCutEdgeLeadPoint.DrawObjects.Any(otherDrawObject => drawObjects.Any(drawObject => drawObject.Id == otherDrawObject.Id)))
                {
                    list.Add(cutEdgeNotCutEdgeLeadPoint);
                }
            }
            return list;
        }

        protected override CloseShapeTool? GetSideCloseShape()
        {
            return OriginalSideCloseShape;
        }

        private static CloseShapeTool CreateCuttingContour(List<IDrawObject> drawObjects, CloseShapeCuttingSequence? closeShapeCuttingSequence, bool keepSequence)
        {
            CloseShapeTool closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(drawObjects)
                ?? throw new LeadPointFailedException();
            closeShapeTool.CloseShapeCuttingSequence = keepSequence && closeShapeCuttingSequence != null ? closeShapeCuttingSequence.Clone() : closeShapeCuttingSequence;
            return closeShapeTool;
        }
    }
}
