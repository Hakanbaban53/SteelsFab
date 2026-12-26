using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.CAM.Canvases;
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
    internal class MicroJointCloseShapeLeadPoint : LeadPoint
    {
        [ProtoMember(1, AsReference = true)]
        public List<MicroJointLeadPoint> MicroJointLeadPoints { get; private set; }

        [ProtoMember(2, AsReference = true)]
        public List<IDrawObject> ConnectingMicroJointObjects { get; set; } = [];

        public MicroJointCloseShapeLeadPoint()
        {
            MicroJointLeadPoints = [];
        }

        public MicroJointCloseShapeLeadPoint(LeadPoint leadPoint0)
            : base(leadPoint0)
        {
            MicroJointLeadPoints = [];
        }

        public MicroJointCloseShapeLeadPoint(LeadSettings leadSettings0, bool isInner)
            : base(leadSettings0, isInner)
        {
            MicroJointLeadPoints = [];
            IsLiloPointOnShapeDifferent = true;
            OperationMode = CommonEnums.EOperationMode.Cutting;
            CuttingDirection = isInner ? CommonEnums.ERotationDirection.CCW : CommonEnums.ERotationDirection.CW;
            LeadCuttingDirection.SetDirection(CuttingDirection);
        }

        public MicroJointCloseShapeLeadPoint(NewLeadPointInput newLeadPointInput0, bool isInner)
            : this((newLeadPointInput0 ?? throw new ArgumentNullException(nameof(newLeadPointInput0))).GetLeadSettings(), isInner)
        {
            CloseShapeTool closeShapeTool = newLeadPointInput0.RequireTargetCloseShape();
            CAMShapeTool targetCamShape = newLeadPointInput0.RequireTargetCamShape();
            _ = newLeadPointInput0.NestedShapesOrEmpty;
            bool isAllowedToValidate = newLeadPointInput0.IsAllowedToValidate;
            CamShape = targetCamShape;
            DrawObjects = closeShapeTool.CloseShapeParam.DrawingObjects.CloneWithSameId();
            OriginalDrawObject = closeShapeTool;
            IsOuterLead = !isInner;
            DrawObjects = ShapeHelper.ArrangeShapesInContinuousOrder(DrawObjects, isInner ? CommonEnums.EArc3PDirection.kCCW : CommonEnums.EArc3PDirection.kCW, keepIds: true);
            if (closeShapeTool.IsOuterShape)
            {
                CloseShapeTool cuttingContour = CreateCuttingContour(DrawObjects, closeShapeTool.CloseShapeCuttingSequence, keepSequence: true);
                cuttingContour.IsOuterShape = closeShapeTool.IsOuterShape;
                BevelShapeHelper.CopyBevelCloseShapes(cuttingContour, closeShapeTool);
                DrawObjects = MergeBevelToSideWhileSideIsZero(cuttingContour);
            }
            StartAtBottomRight(closeShapeTool, DrawObjects);
            if (LoopHelper.HasLoops(DrawObjects))
            {
                while (DrawObjects.First().OperationMode.Mode == CommonEnums.EOperationMode.Loop)
                {
                    IDrawObject item = DrawObjects.First();
                    _ = DrawObjects.Remove(item);
                    DrawObjects.Add(item);
                }
            }
            bool flag;
            if (flag = HasSideAndBevelTransition(closeShapeTool))
            {
                List<IDrawObject> list = CAxisHelper.CalculateCAxisForTranistLeadPointObjects(DrawObjects, CuttingDirection, closeShapeTool.IsOuterShape, isPreview: true) ?? throw new LeadPointFailedException();
                DrawObjects = list;
            }
            List<List<IDrawObject>> drawObjects = MicroJointHelper.SplitAtMicroJoints(DrawObjects);
            newLeadPointInput0.IsValid = TryBuildNew(this, drawObjects, newLeadPointInput0, (!flag) ? ShapeHelper.CloneCloseShapeWithSameId(closeShapeTool) : GetWholeContour(drawObjects, isInner), flag);
            newLeadPointInput0.IsAllowedToValidate = isAllowedToValidate;
            if (!newLeadPointInput0.IsValid.Value)
            {
                throw new LeadPointFailedException();
            }
        }

        public MicroJointCloseShapeLeadPoint(NewLeadPointManuallyInput newLeadPointManuallyInput0, bool isInner, double pointTolerance)
            : this((newLeadPointManuallyInput0 ?? throw new ArgumentNullException(nameof(newLeadPointManuallyInput0))).GetLeadSettings(), isInner)
        {
            CAMShapeTool targetCamShape = newLeadPointManuallyInput0.RequireTargetCamShape();
            CloseShapeTool closeShapeTool = newLeadPointManuallyInput0.RequireTargetCloseShape();
            UnitPoint mousePoint = newLeadPointManuallyInput0.MousePoint;
            _ = newLeadPointManuallyInput0.NestedShapesOrEmpty;
            bool isAllowedToValidate = newLeadPointManuallyInput0.IsAllowedToValidate;
            CamShape = targetCamShape;
            DrawObjects = closeShapeTool.CloseShapeParam.DrawingObjects.CloneWithSameId();
            OriginalDrawObject = closeShapeTool;
            IsOuterLead = !isInner;
            closeShapeTool.LeadPoint = this;
            DrawObjects = ShapeHelper.ArrangeShapesInContinuousOrder(DrawObjects, isInner ? CommonEnums.EArc3PDirection.kCCW : CommonEnums.EArc3PDirection.kCW, keepIds: true);
            if (closeShapeTool.IsOuterShape)
            {
                CloseShapeTool cuttingContour = CreateCuttingContour(DrawObjects, closeShapeTool.CloseShapeCuttingSequence, keepSequence: true);
                cuttingContour.IsOuterShape = closeShapeTool.IsOuterShape;
                BevelShapeHelper.CopyBevelCloseShapes(cuttingContour, closeShapeTool);
                DrawObjects = MergeBevelToSideWhileSideIsZero(cuttingContour);
            }
            StartAtPoint(DrawObjects, mousePoint, pointTolerance);
            if (LoopHelper.HasLoops(DrawObjects))
            {
                while (DrawObjects.First().OperationMode.Mode == CommonEnums.EOperationMode.Loop)
                {
                    IDrawObject item = DrawObjects.First();
                    _ = DrawObjects.Remove(item);
                    DrawObjects.Add(item);
                }
            }
            bool flag;
            if (flag = HasSideAndBevelTransition(closeShapeTool))
            {
                List<IDrawObject> list = CAxisHelper.CalculateCAxisForTranistLeadPointObjects(DrawObjects, CuttingDirection, closeShapeTool.IsOuterShape, isPreview: true) ?? throw new LeadPointFailedException();
                DrawObjects = list;
            }
            List<List<IDrawObject>> drawObjects = MicroJointHelper.SplitAtMicroJoints(DrawObjects);
            newLeadPointManuallyInput0.IsValid = TryBuildNew(this, drawObjects, newLeadPointManuallyInput0, (!flag) ? ShapeHelper.CloneCloseShapeWithSameId(closeShapeTool) : GetWholeContour(drawObjects, isInner), flag);
            newLeadPointManuallyInput0.IsAllowedToValidate = isAllowedToValidate;
            if (!newLeadPointManuallyInput0.IsValid.Value)
            {
                throw new LeadPointFailedException();
            }
        }

        public MicroJointCloseShapeLeadPoint(UpdateLeadPointInput updateLeadPointInput0, bool isInner)
            : this((updateLeadPointInput0 ?? throw new ArgumentNullException(nameof(updateLeadPointInput0))).Configuration.DefaultLeadSettings, isInner)
        {
            CloseShapeTool closeShapeTool = updateLeadPointInput0.RequireTargetCloseShape();
            CAMShapeTool targetCamShape = updateLeadPointInput0.RequireTargetCamShape();
            _ = updateLeadPointInput0.NestedShapesOrEmpty;
            bool isAllowedToValidate = updateLeadPointInput0.IsAllowedToValidate;
            CamShape = targetCamShape;
            DrawObjects = closeShapeTool.CloseShapeParam.DrawingObjects.CloneWithSameId();
            OriginalDrawObject = closeShapeTool;
            IsOuterLead = !isInner;
            DrawObjects = ShapeHelper.ArrangeShapesInContinuousOrder(DrawObjects, isInner ? CommonEnums.EArc3PDirection.kCCW : CommonEnums.EArc3PDirection.kCW, keepIds: true);
            _ = MicroJointHelper.SplitAtMicroJoints(DrawObjects);
            CloseShapeTool closeShape = ShapeHelper.CloneCloseShapeWithSameId(closeShapeTool);
            updateLeadPointInput0.IsValid = TryBuildUpdated(this, updateLeadPointInput0, closeShape, isInner: false);
            updateLeadPointInput0.IsAllowedToValidate = isAllowedToValidate;
            if (!updateLeadPointInput0.IsValid.Value)
            {
                throw new LeadPointFailedException();
            }
        }

        protected override LeadPoint CloneMember()
        {
            MicroJointCloseShapeLeadPoint microJointCloseShapeLeadPoint = new(this);
            MicroJointLeadPoints.ForEach(microJointLeadPoint2 =>
            {
                if (microJointLeadPoint2 != null)
                {
                    if (microJointLeadPoint2.Clone() is MicroJointLeadPoint microJointLeadPoint)
                    {
                        microJointCloseShapeLeadPoint.MicroJointLeadPoints.Add(microJointLeadPoint);
                    }
                }
            });
            return microJointCloseShapeLeadPoint;
        }

        public override IEnumerable<Tuple<IDrawObject, CommonEnums.EDrawingColorType>> GetLeadPointIDrawObjs()
        {
            LeadPoint? leadPoint = null;
            foreach (MicroJointLeadPoint microJointLeadPoint in MicroJointLeadPoints)
            {
                if (leadPoint != null)
                {
                    LineTool line = LineTool.GetLine(new LineParameter(leadPoint.LeadOutPoint, microJointLeadPoint.LeadInPoint));
                    yield return new Tuple<IDrawObject, CommonEnums.EDrawingColorType>(line, CommonEnums.EDrawingColorType.ToolPathColor);
                }
                foreach (Tuple<IDrawObject, CommonEnums.EDrawingColorType> leadPointIDrawObj in microJointLeadPoint.GetLeadPointIDrawObjs())
                {
                    yield return leadPointIDrawObj;
                }
                leadPoint = microJointLeadPoint;
            }
        }

        public override void SetLeadObject()
        {
            base.SetLeadObject();
            foreach (MicroJointLeadPoint microJointLeadPoint in MicroJointLeadPoints)
            {
                microJointLeadPoint.SetLeadObject();
            }
        }

        public override bool Move(UnitPoint offset)
        {
            LiPointOnShape += offset;
            LoPointOnShape += offset;
            foreach (MicroJointLeadPoint microJointLeadPoint in MicroJointLeadPoints)
            {
                if (!microJointLeadPoint.Move(offset))
                {
                    return false;
                }
            }
            return base.Move(offset);
        }

        public override bool Rotate(double degree, UnitPoint refPoint)
        {
            foreach (MicroJointLeadPoint microJointLeadPoint in MicroJointLeadPoints)
            {
                if (!microJointLeadPoint.Rotate(degree, refPoint))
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
            foreach (MicroJointLeadPoint microJointLeadPoint in MicroJointLeadPoints)
            {
                if (!microJointLeadPoint.Mirror(axisForFlip, flipType))
                {
                    return false;
                }
            }
            return base.Mirror(axisForFlip, flipType);
        }

        private static bool TryBuildNew(MicroJointCloseShapeLeadPoint microJointCloseShapeLeadPoint, List<List<IDrawObject>> drawObjects, NewLeadPointInput newLeadPointInput, CloseShapeTool closeShape, bool isInner)
        {
            foreach (List<IDrawObject> item in drawObjects)
            {
                if (!item.IsNullOrEmpty())
                {
                    CloseShapeTool closeShapeTool = newLeadPointInput.RequireTargetCloseShape();
                    CloseShapeTool cuttingContour = CreateCuttingContour(item, closeShapeTool.CloseShapeCuttingSequence, keepSequence: true);
                    cuttingContour.IsOuterShape = closeShapeTool.IsOuterShape;
                    NewLeadPointInput newLeadPointManuallyInput = new(cuttingContour, newLeadPointInput.TargetCamShape, newLeadPointInput.NestedShapesOrEmpty, newLeadPointInput.Validity, newLeadPointInput.WarnIntersectionAction, newLeadPointInput.Configuration);
                    if (LeadPointFactory.CreateMicroJointLead(newLeadPointManuallyInput, closeShape, isInner) is not MicroJointLeadPoint microJointLeadPoint)
                    {
                        return false;
                    }
                    microJointLeadPoint.SetLeadObject();
                    microJointCloseShapeLeadPoint.MicroJointLeadPoints.Add(microJointLeadPoint);
                }
            }
            LoopHelper.RebuildChildLeadLoops(microJointCloseShapeLeadPoint);
            microJointCloseShapeLeadPoint.LeadInPoint = microJointCloseShapeLeadPoint.MicroJointLeadPoints.First().LeadInPoint;
            microJointCloseShapeLeadPoint.LiPointOnShape = microJointCloseShapeLeadPoint.MicroJointLeadPoints.First().LiPointOnShape;
            microJointCloseShapeLeadPoint.LeadOutPoint = microJointCloseShapeLeadPoint.MicroJointLeadPoints.Last().LeadOutPoint;
            microJointCloseShapeLeadPoint.LoPointOnShape = microJointCloseShapeLeadPoint.MicroJointLeadPoints.Last().LoPointOnShape;
            return true;
        }

        private static bool TryBuildUpdated(MicroJointCloseShapeLeadPoint microJointCloseShapeLeadPoint, UpdateLeadPointInput updateLeadPointInput, CloseShapeTool closeShape, bool isInner)
        {
            if (updateLeadPointInput.OldLeadPoint is not MicroJointCloseShapeLeadPoint oldLeadPoint)
            {
                throw new LeadPointFailedException();
            }
            List<MicroJointLeadPoint> microJointLeadPoints = oldLeadPoint.MicroJointLeadPoints;
            foreach (MicroJointLeadPoint item in microJointLeadPoints)
            {
                List<IDrawObject> drawObjects = item.DrawObjects;
                CloseShapeTool closeShapeTool = updateLeadPointInput.RequireTargetCloseShape();
                CloseShapeTool targetShape = CreateCuttingContour(drawObjects, closeShapeTool.CloseShapeCuttingSequence, keepSequence: true);
                targetShape.IsOuterShape = closeShapeTool.IsOuterShape;
                updateLeadPointInput.TargetShape = targetShape;
                updateLeadPointInput.OldLeadPoint = item;
                if (LeadPointFactory.RecreateMicroJointLead(updateLeadPointInput, closeShape, isInner) is MicroJointLeadPoint microJointLeadPoint)
                {
                    microJointLeadPoint.SetLeadObject();
                    microJointCloseShapeLeadPoint.MicroJointLeadPoints.Add(microJointLeadPoint);
                    continue;
                }
                return false;
            }
            LoopHelper.RebuildChildLeadLoops(microJointCloseShapeLeadPoint);
            microJointCloseShapeLeadPoint.LeadInPoint = microJointCloseShapeLeadPoint.MicroJointLeadPoints.First().LeadInPoint;
            microJointCloseShapeLeadPoint.LiPointOnShape = microJointCloseShapeLeadPoint.MicroJointLeadPoints.First().LiPointOnShape;
            microJointCloseShapeLeadPoint.LeadOutPoint = microJointCloseShapeLeadPoint.MicroJointLeadPoints.Last().LeadOutPoint;
            microJointCloseShapeLeadPoint.LoPointOnShape = microJointCloseShapeLeadPoint.MicroJointLeadPoints.Last().LoPointOnShape;
            return true;
        }

        private static void StartAtPoint(List<IDrawObject> drawObjects, UnitPoint unitPoint, double pointTolerance)
        {
            IDrawObject? drawObject = null;
            for (int i = 0; i < drawObjects.Count; i++)
            {
                bool flag = false;
                IDrawObject otherDrawObject = drawObjects[i];
                if (otherDrawObject.OperationMode.Mode == CommonEnums.EOperationMode.Loop)
                {
                    continue;
                }
                UnitPoint[] polylinePoints = otherDrawObject.GetPolylinePoints(isAllPoints: true);
                for (int j = 0; j < polylinePoints.Length - 1; j++)
                {
                    if (LineHelper.IsFloatingPointInLine(polylinePoints[j], polylinePoints[j + 1], unitPoint, pointTolerance))
                    {
                        drawObject = otherDrawObject;
                        flag = true;
                        break;
                    }
                }
                if (flag)
                {
                    break;
                }
            }
            if (drawObject != null)
            {
                RotateToStartWith(drawObjects, drawObject);
            }
        }

        private static void StartAtBottomRight(CloseShapeTool closeShape, List<IDrawObject> drawObjects)
        {
            List<IDrawObject> bottomRightObjects = CuttingOrderHelper.GetBottomRightObjects(closeShape, drawObjects);
            bottomRightObjects = [.. bottomRightObjects.Where(drawObject => !LeadHelper.HasMicroJoint(drawObject))];
            RotateToStartWith(drawObjects, bottomRightObjects.First());
        }

        private static void RotateToStartWith(List<IDrawObject> drawObjects, IDrawObject drawObject)
        {
            if (drawObjects.First() != drawObject)
            {
                List<IDrawObject> list = [];
                int count = drawObjects.IndexOf(drawObject);
                list.AddRange(drawObjects.Take(count));
                drawObjects.RemoveRange(0, count);
                drawObjects.AddRange(list);
            }
        }

        /// <summary>Creates the lead of a mirrored or rotated contour.</summary>
        public static LeadPoint? CreateTransformedMicroJointLead(CAMShapeTool camshapeTool0, CloseShapeTool closeShape, Configuration configuration0, bool isCopy, List<CAMShapeTool> camShapes)
        {
            LeadPointValidityInput leadPointValidityInput = LeadPointValidityInput.EnableValidationConditions();
            NewLeadPointInput newLeadPointInput = new(closeShape, camshapeTool0, camShapes, leadPointValidityInput, LeadHelper.WarnLeadIntersectsWithNestedShapes, configuration0)
            {
                IsAllowedToValidate = true
            };
            newLeadPointInput.Validity.IsCheckIntersectionWithOtherShapes = !isCopy;
            try
            {
                return new MicroJointCloseShapeLeadPoint(newLeadPointInput, isCopy);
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

        private CloseShapeTool GetWholeContour(List<List<IDrawObject>> drawObjectsList, bool keepOrder)
        {
            CloseShapeTool closeShapeTool = OriginalDrawObject as CloseShapeTool ?? throw new LeadPointFailedException();
            if (keepOrder)
            {
                return closeShapeTool;
            }
            List<IDrawObject> drawObjects = [];
            drawObjectsList.ForEach(drawObjects7 =>
            {
                drawObjects.AddRange(drawObjects7.CloneWithSameId());
            });
            return CreateCuttingContour(drawObjects, closeShapeTool.CloseShapeCuttingSequence, keepSequence: true);
        }

        private static CloseShapeTool CreateCuttingContour(List<IDrawObject> drawObjects, CloseShapeCuttingSequence? closeShapeCuttingSequence, bool keepSequence)
        {
            CloseShapeTool closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(drawObjects)
                ?? throw new InvalidOperationException("A lead-point shape list must not be empty.");
            closeShapeTool.CloseShapeCuttingSequence = keepSequence && closeShapeCuttingSequence != null ? closeShapeCuttingSequence.Clone() : closeShapeCuttingSequence;
            return closeShapeTool;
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
            if (Clone() is not MicroJointCloseShapeLeadPoint microJointCloseShapeLeadPoint)
            {
                throw new LeadPointFailedException();
            }
            MicroJointLeadPoint microJointLeadPoint = microJointCloseShapeLeadPoint.MicroJointLeadPoints[childLeadPointIndex];
            if (deleteLeadIn)
            {
                if (MicroJointLeadPoints.Count > 1)
                {
                    List<LeadPoint> list = [.. microJointCloseShapeLeadPoint.MicroJointLeadPoints.Cast<LeadPoint>()];
                    if (DeleteLeadInLeadOutHelper.DeleteLeadIn(list, microJointLeadPoint))
                    {
                        microJointCloseShapeLeadPoint.MicroJointLeadPoints = [.. list.Cast<MicroJointLeadPoint>()];
                        LeadHelper.ReplaceLeadPointWithUndo(camCanvas, toolPath, this, microJointCloseShapeLeadPoint, leadIndex);
                    }
                }
                else
                {
                    _ = DeleteLeadInLeadOutHelper.DeleteLeadIn(toolPath, this);
                }
            }
            else if (DeleteLeadInLeadOutHelper.DeleteLeadOut(microJointLeadPoint))
            {
                LeadHelper.ReplaceLeadPointWithUndo(camCanvas, toolPath, this, microJointCloseShapeLeadPoint, leadIndex);
            }
        }

        public override List<LeadPoint> Export()
        {
            return [.. MicroJointLeadPoints.Cast<LeadPoint>()];
        }

    }
}
