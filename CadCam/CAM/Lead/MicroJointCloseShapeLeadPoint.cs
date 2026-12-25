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

        public MicroJointCloseShapeLeadPoint(LeadSettings leadSettings0, bool bool0)
            : base(leadSettings0, bool0)
        {
            MicroJointLeadPoints = [];
            IsLiloPointOnShapeDifferent = true;
            OperationMode = CommonEnums.EOperationMode.Cutting;
            CuttingDirection = bool0 ? CommonEnums.ERotationDirection.CCW : CommonEnums.ERotationDirection.CW;
            LeadCuttingDirection.SetDirection(CuttingDirection);
        }

        public MicroJointCloseShapeLeadPoint(NewLeadPointInput newLeadPointInput0, bool bool0)
            : this((newLeadPointInput0 ?? throw new ArgumentNullException(nameof(newLeadPointInput0))).GetLeadSettings(), bool0)
        {
            CloseShapeTool closeShapeTool = newLeadPointInput0.RequireTargetCloseShape();
            CAMShapeTool targetCamShape = newLeadPointInput0.RequireTargetCamShape();
            _ = newLeadPointInput0.NestedShapesOrEmpty;
            bool isAllowedToValidate = newLeadPointInput0.IsAllowedToValidate;
            CamShape = targetCamShape;
            DrawObjects = closeShapeTool.CloseShapeParam.DrawingObjects.CloneWithSameId();
            OriginalDrawObject = closeShapeTool;
            IsOuterLead = !bool0;
            DrawObjects = ShapeHelper.ArrangeShapesInContinuousOrder(DrawObjects, bool0 ? CommonEnums.EArc3PDirection.kCCW : CommonEnums.EArc3PDirection.kCW, bool0: true);
            if (closeShapeTool.IsOuterShape)
            {
                CloseShapeTool closeShapeTool2 = CreateCuttingContour(DrawObjects, closeShapeTool.CloseShapeCuttingSequence, bool_0: true);
                closeShapeTool2.IsOuterShape = closeShapeTool.IsOuterShape;
                BevelShapeHelper.Smethod8(closeShapeTool2, closeShapeTool);
                DrawObjects = MergeBevelToSideWhileSideIsZero(closeShapeTool2);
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
                List<IDrawObject> list = CAxisHelper.CalculateCAxisForTranistLeadPointObjects(DrawObjects, CuttingDirection, closeShapeTool.IsOuterShape, bool3: true) ?? throw new LeadPointFailedException();
                DrawObjects = list;
            }
            List<List<IDrawObject>> list_ = MicroJointHelper.Smethod13(DrawObjects);
            newLeadPointInput0.IsValid = TryBuildNew(this, list_, newLeadPointInput0, (!flag) ? ShapeHelper.CloneCloseShapeWithSameId(closeShapeTool) : GetWholeContour(list_, bool0), flag);
            newLeadPointInput0.IsAllowedToValidate = isAllowedToValidate;
            if (!newLeadPointInput0.IsValid.Value)
            {
                throw new LeadPointFailedException();
            }
        }

        public MicroJointCloseShapeLeadPoint(NewLeadPointManuallyInput newLeadPointManuallyInput0, bool bool0, double double0)
            : this((newLeadPointManuallyInput0 ?? throw new ArgumentNullException(nameof(newLeadPointManuallyInput0))).GetLeadSettings(), bool0)
        {
            CAMShapeTool targetCamShape = newLeadPointManuallyInput0.RequireTargetCamShape();
            CloseShapeTool closeShapeTool = newLeadPointManuallyInput0.RequireTargetCloseShape();
            UnitPoint mousePoint = newLeadPointManuallyInput0.MousePoint;
            _ = newLeadPointManuallyInput0.NestedShapesOrEmpty;
            bool isAllowedToValidate = newLeadPointManuallyInput0.IsAllowedToValidate;
            CamShape = targetCamShape;
            DrawObjects = closeShapeTool.CloseShapeParam.DrawingObjects.CloneWithSameId();
            OriginalDrawObject = closeShapeTool;
            IsOuterLead = !bool0;
            closeShapeTool.LeadPoint = this;
            DrawObjects = ShapeHelper.ArrangeShapesInContinuousOrder(DrawObjects, bool0 ? CommonEnums.EArc3PDirection.kCCW : CommonEnums.EArc3PDirection.kCW, bool0: true);
            if (closeShapeTool.IsOuterShape)
            {
                CloseShapeTool closeShapeTool2 = CreateCuttingContour(DrawObjects, closeShapeTool.CloseShapeCuttingSequence, bool_0: true);
                closeShapeTool2.IsOuterShape = closeShapeTool.IsOuterShape;
                BevelShapeHelper.Smethod8(closeShapeTool2, closeShapeTool);
                DrawObjects = MergeBevelToSideWhileSideIsZero(closeShapeTool2);
            }
            StartAtPoint(DrawObjects, mousePoint, double0);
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
                List<IDrawObject> list = CAxisHelper.CalculateCAxisForTranistLeadPointObjects(DrawObjects, CuttingDirection, closeShapeTool.IsOuterShape, bool3: true) ?? throw new LeadPointFailedException();
                DrawObjects = list;
            }
            List<List<IDrawObject>> list_ = MicroJointHelper.Smethod13(DrawObjects);
            newLeadPointManuallyInput0.IsValid = TryBuildNew(this, list_, newLeadPointManuallyInput0, (!flag) ? ShapeHelper.CloneCloseShapeWithSameId(closeShapeTool) : GetWholeContour(list_, bool0), flag);
            newLeadPointManuallyInput0.IsAllowedToValidate = isAllowedToValidate;
            if (!newLeadPointManuallyInput0.IsValid.Value)
            {
                throw new LeadPointFailedException();
            }
        }

        public MicroJointCloseShapeLeadPoint(UpdateLeadPointInput updateLeadPointInput0, bool bool0)
            : this((updateLeadPointInput0 ?? throw new ArgumentNullException(nameof(updateLeadPointInput0))).Configuration.DefaultLeadSettings, bool0)
        {
            CloseShapeTool closeShapeTool = updateLeadPointInput0.RequireTargetCloseShape();
            CAMShapeTool targetCamShape = updateLeadPointInput0.RequireTargetCamShape();
            _ = updateLeadPointInput0.NestedShapesOrEmpty;
            bool isAllowedToValidate = updateLeadPointInput0.IsAllowedToValidate;
            CamShape = targetCamShape;
            DrawObjects = closeShapeTool.CloseShapeParam.DrawingObjects.CloneWithSameId();
            OriginalDrawObject = closeShapeTool;
            IsOuterLead = !bool0;
            DrawObjects = ShapeHelper.ArrangeShapesInContinuousOrder(DrawObjects, bool0 ? CommonEnums.EArc3PDirection.kCCW : CommonEnums.EArc3PDirection.kCW, bool0: true);
            _ = MicroJointHelper.Smethod13(DrawObjects);
            CloseShapeTool closeShapeTool2 = ShapeHelper.CloneCloseShapeWithSameId(closeShapeTool);
            updateLeadPointInput0.IsValid = TryBuildUpdated(this, updateLeadPointInput0, closeShapeTool2, bool_1: false);
            updateLeadPointInput0.IsAllowedToValidate = isAllowedToValidate;
            if (!updateLeadPointInput0.IsValid.Value)
            {
                throw new LeadPointFailedException();
            }
        }

        protected override LeadPoint CloneMember()
        {
            MicroJointCloseShapeLeadPoint microJointCloseShapeLeadPoint_0 = new(this);
            MicroJointLeadPoints.ForEach(microJointLeadPoint_0 =>
            {
                if (microJointLeadPoint_0 != null)
                {
                    if (microJointLeadPoint_0.Clone() is MicroJointLeadPoint microJointLeadPoint)
                    {
                        microJointCloseShapeLeadPoint_0.MicroJointLeadPoints.Add(microJointLeadPoint);
                    }
                }
            });
            return microJointCloseShapeLeadPoint_0;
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

        private static bool TryBuildNew(MicroJointCloseShapeLeadPoint microJointCloseShapeLeadPoint_0, List<List<IDrawObject>> list_0, NewLeadPointInput newLeadPointInput_0, CloseShapeTool closeShapeTool_0, bool bool_1)
        {
            foreach (List<IDrawObject> item in list_0)
            {
                if (!item.IsNullOrEmpty())
                {
                    CloseShapeTool closeShapeTool = newLeadPointInput_0.RequireTargetCloseShape();
                    CloseShapeTool closeShapeTool2 = CreateCuttingContour(item, closeShapeTool.CloseShapeCuttingSequence, bool_0: true);
                    closeShapeTool2.IsOuterShape = closeShapeTool.IsOuterShape;
                    NewLeadPointInput newLeadPointInput_1 = new(closeShapeTool2, newLeadPointInput_0.TargetCamShape, newLeadPointInput_0.NestedShapesOrEmpty, newLeadPointInput_0.Validity, newLeadPointInput_0.WarnIntersectionAction, newLeadPointInput_0.Configuration);
                    if (LeadPointFactory.CreateMicroJointLead(newLeadPointInput_1, closeShapeTool_0, bool_1) is not MicroJointLeadPoint microJointLeadPoint)
                    {
                        return false;
                    }
                    microJointLeadPoint.SetLeadObject();
                    microJointCloseShapeLeadPoint_0.MicroJointLeadPoints.Add(microJointLeadPoint);
                }
            }
            LoopHelper.RebuildChildLeadLoops(microJointCloseShapeLeadPoint_0);
            microJointCloseShapeLeadPoint_0.LeadInPoint = microJointCloseShapeLeadPoint_0.MicroJointLeadPoints.First().LeadInPoint;
            microJointCloseShapeLeadPoint_0.LiPointOnShape = microJointCloseShapeLeadPoint_0.MicroJointLeadPoints.First().LiPointOnShape;
            microJointCloseShapeLeadPoint_0.LeadOutPoint = microJointCloseShapeLeadPoint_0.MicroJointLeadPoints.Last().LeadOutPoint;
            microJointCloseShapeLeadPoint_0.LoPointOnShape = microJointCloseShapeLeadPoint_0.MicroJointLeadPoints.Last().LoPointOnShape;
            return true;
        }

        private static bool TryBuildUpdated(MicroJointCloseShapeLeadPoint microJointCloseShapeLeadPoint_0, UpdateLeadPointInput updateLeadPointInput_0, CloseShapeTool closeShapeTool_0, bool bool_1)
        {
            if (updateLeadPointInput_0.OldLeadPoint is not MicroJointCloseShapeLeadPoint oldLeadPoint)
            {
                throw new LeadPointFailedException();
            }
            List<MicroJointLeadPoint> microJointLeadPoints = oldLeadPoint.MicroJointLeadPoints;
            foreach (MicroJointLeadPoint item in microJointLeadPoints)
            {
                List<IDrawObject> drawObjects = item.DrawObjects;
                CloseShapeTool closeShapeTool = updateLeadPointInput_0.RequireTargetCloseShape();
                CloseShapeTool closeShapeTool2 = CreateCuttingContour(drawObjects, closeShapeTool.CloseShapeCuttingSequence, bool_0: true);
                closeShapeTool2.IsOuterShape = closeShapeTool.IsOuterShape;
                updateLeadPointInput_0.TargetShape = closeShapeTool2;
                updateLeadPointInput_0.OldLeadPoint = item;
                if (LeadPointFactory.RecreateMicroJointLead(updateLeadPointInput_0, closeShapeTool_0, bool_1) is MicroJointLeadPoint microJointLeadPoint)
                {
                    microJointLeadPoint.SetLeadObject();
                    microJointCloseShapeLeadPoint_0.MicroJointLeadPoints.Add(microJointLeadPoint);
                    continue;
                }
                return false;
            }
            LoopHelper.RebuildChildLeadLoops(microJointCloseShapeLeadPoint_0);
            microJointCloseShapeLeadPoint_0.LeadInPoint = microJointCloseShapeLeadPoint_0.MicroJointLeadPoints.First().LeadInPoint;
            microJointCloseShapeLeadPoint_0.LiPointOnShape = microJointCloseShapeLeadPoint_0.MicroJointLeadPoints.First().LiPointOnShape;
            microJointCloseShapeLeadPoint_0.LeadOutPoint = microJointCloseShapeLeadPoint_0.MicroJointLeadPoints.Last().LeadOutPoint;
            microJointCloseShapeLeadPoint_0.LoPointOnShape = microJointCloseShapeLeadPoint_0.MicroJointLeadPoints.Last().LoPointOnShape;
            return true;
        }

        private static void StartAtPoint(List<IDrawObject> list_0, UnitPoint unitPoint_0, double double_0)
        {
            IDrawObject? drawObject = null;
            for (int i = 0; i < list_0.Count; i++)
            {
                bool flag = false;
                IDrawObject drawObject2 = list_0[i];
                if (drawObject2.OperationMode.Mode == CommonEnums.EOperationMode.Loop)
                {
                    continue;
                }
                UnitPoint[] polylinePoints = drawObject2.GetPolylinePoints(isAllPoints: true);
                for (int j = 0; j < polylinePoints.Length - 1; j++)
                {
                    if (LineHelper.IsFloatingPointInLine(polylinePoints[j], polylinePoints[j + 1], unitPoint_0, double_0))
                    {
                        drawObject = drawObject2;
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
                RotateToStartWith(list_0, drawObject);
            }
        }

        private static void StartAtBottomRight(CloseShapeTool closeShapeTool_0, List<IDrawObject> list_0)
        {
            List<IDrawObject> bottomRightObjects = CuttingOrderHelper.GetBottomRightObjects(closeShapeTool_0, list_0);
            bottomRightObjects = [.. bottomRightObjects.Where(idrawObject_0 => !LeadHelper.HasMicroJoint(idrawObject_0))];
            RotateToStartWith(list_0, bottomRightObjects.First());
        }

        private static void RotateToStartWith(List<IDrawObject> list_0, IDrawObject idrawObject_0)
        {
            if (list_0.First() != idrawObject_0)
            {
                List<IDrawObject> list = [];
                int count = list_0.IndexOf(idrawObject_0);
                list.AddRange(list_0.Take(count));
                list_0.RemoveRange(0, count);
                list_0.AddRange(list);
            }
        }

        public static LeadPoint? MirrorMicrojointLeadPoints(CAMShapeTool camshapeTool0, CloseShapeTool closeShapeTool0, Configuration configuration0, bool bool0, List<CAMShapeTool> list0)
        {
            LeadPointValidityInput leadPointValidityInput_ = LeadPointValidityInput.EnableValidationConditions();
            NewLeadPointInput newLeadPointInput = new(closeShapeTool0, camshapeTool0, list0, leadPointValidityInput_, LeadHelper.WarnLeadIntersectsWithNestedShapes, configuration0)
            {
                IsAllowedToValidate = true
            };
            newLeadPointInput.Validity.IsCheckIntersectionWithOtherShapes = !bool0;
            try
            {
                return new MicroJointCloseShapeLeadPoint(newLeadPointInput, bool0);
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

        public static LeadPoint? RotateMicrojointLeadPoints(CAMShapeTool camshapeTool0, CloseShapeTool closeShapeTool0, Configuration configuration0, bool bool0, List<CAMShapeTool> list0)
        {
            LeadPointValidityInput leadPointValidityInput_ = LeadPointValidityInput.EnableValidationConditions();
            NewLeadPointInput newLeadPointInput = new(closeShapeTool0, camshapeTool0, list0, leadPointValidityInput_, LeadHelper.WarnLeadIntersectsWithNestedShapes, configuration0)
            {
                IsAllowedToValidate = true
            };
            newLeadPointInput.Validity.IsCheckIntersectionWithOtherShapes = !bool0;
            try
            {
                return new MicroJointCloseShapeLeadPoint(newLeadPointInput, bool0);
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

        private CloseShapeTool GetWholeContour(List<List<IDrawObject>> list_0, bool bool_0)
        {
            CloseShapeTool closeShapeTool = OriginalDrawObject as CloseShapeTool ?? throw new LeadPointFailedException();
            if (bool_0)
            {
                return closeShapeTool;
            }
            List<IDrawObject> list_1 = [];
            list_0.ForEach(list_2 =>
            {
                list_1.AddRange(list_2.CloneWithSameId());
            });
            return CreateCuttingContour(list_1, closeShapeTool.CloseShapeCuttingSequence, bool_0: true);
        }

        private static CloseShapeTool CreateCuttingContour(List<IDrawObject> list_0, CloseShapeCuttingSequence? closeShapeCuttingSequence_0, bool bool_0)
        {
            CloseShapeTool closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(list_0)
                ?? throw new InvalidOperationException("A lead-point shape list must not be empty.");
            closeShapeTool.CloseShapeCuttingSequence = bool_0 && closeShapeCuttingSequence_0 != null ? closeShapeCuttingSequence_0.Clone() : closeShapeCuttingSequence_0;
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
            int int_ = toolPath.IndexOf(this);
            if (Clone() is not MicroJointCloseShapeLeadPoint microJointCloseShapeLeadPoint)
            {
                throw new LeadPointFailedException();
            }
            MicroJointLeadPoint leadPoint_ = microJointCloseShapeLeadPoint.MicroJointLeadPoints[childLeadPointIndex];
            if (deleteLeadIn)
            {
                if (MicroJointLeadPoints.Count > 1)
                {
                    List<LeadPoint> list = [.. microJointCloseShapeLeadPoint.MicroJointLeadPoints.Cast<LeadPoint>()];
                    if (DeleteLeadInLeadOutHelper.DeleteLeadIn(list, leadPoint_))
                    {
                        microJointCloseShapeLeadPoint.MicroJointLeadPoints = [.. list.Cast<MicroJointLeadPoint>()];
                        LeadHelper.ReplaceLeadPointWithUndo(camCanvas, toolPath, this, microJointCloseShapeLeadPoint, int_);
                    }
                }
                else
                {
                    _ = DeleteLeadInLeadOutHelper.DeleteLeadIn(toolPath, this);
                }
            }
            else if (DeleteLeadInLeadOutHelper.DeleteLeadOut(leadPoint_))
            {
                LeadHelper.ReplaceLeadPointWithUndo(camCanvas, toolPath, this, microJointCloseShapeLeadPoint, int_);
            }
        }

        public override List<LeadPoint> Export()
        {
            return [.. MicroJointLeadPoints.Cast<LeadPoint>()];
        }

    }
}
