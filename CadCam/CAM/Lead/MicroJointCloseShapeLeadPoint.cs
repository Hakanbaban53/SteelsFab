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
    public class MicroJointCloseShapeLeadPoint : LeadPoint
    {
        [ProtoMember(1, AsReference = true)]
        public List<MicroJointLeadPoint> MicroJointLeadPoints { get; private set; }

        [ProtoMember(2, AsReference = true)]
        public List<IDrawObject> ConnectingMicroJointObjects { get; set; }

        public MicroJointCloseShapeLeadPoint()
        {
            MicroJointLeadPoints = new List<MicroJointLeadPoint>();
        }

        public MicroJointCloseShapeLeadPoint(LeadPoint leadPoint_0)
            : base(leadPoint_0)
        {
            MicroJointLeadPoints = new List<MicroJointLeadPoint>();
        }

        public MicroJointCloseShapeLeadPoint(LeadSettings leadSettings_0, bool bool_0)
            : base(leadSettings_0, bool_0)
        {
            MicroJointLeadPoints = new List<MicroJointLeadPoint>();
            IsLiloPointOnShapeDifferent = true;
            OperationMode = CommonEnums.eOperationMode.Cutting;
            if (bool_0)
            {
                CuttingDirection = CommonEnums.eRotationDirection.CCW;
            }
            else
            {
                CuttingDirection = CommonEnums.eRotationDirection.CW;
            }
            LeadCuttingDirection.SetDirection(CuttingDirection);
        }

        public MicroJointCloseShapeLeadPoint(NewLeadPointInput newLeadPointInput_0, bool bool_0)
            : this(newLeadPointInput_0.GetLeadSettings(), bool_0)
        {
            CloseShapeTool closeShapeTool = newLeadPointInput_0.TargetShape as CloseShapeTool;
            CAMShapeTool targetCamShape = newLeadPointInput_0.TargetCamShape;
            _ = newLeadPointInput_0.NestedShapes;
            bool isAllowedToValidate = newLeadPointInput_0.IsAllowedToValidate;
            CamShape = targetCamShape;
            DrawObjects = closeShapeTool.CloseShapeParam.DrawingObjects.CloneWithSameId();
            OriginalDrawObject = closeShapeTool;
            IsOuterLead = !bool_0;
            DrawObjects = ShapeHelper.ArrangeShapesInContinuousOrder(DrawObjects, bool_0 ? CommonEnums.eArc3PDirection.kCCW : CommonEnums.eArc3PDirection.kCW, bool_0: true);
            if (closeShapeTool.IsOuterShape)
            {
                CloseShapeTool closeShapeTool2 = method_9(DrawObjects, closeShapeTool.CloseShapeCuttingSequence, bool_0: true);
                closeShapeTool2.IsOuterShape = closeShapeTool.IsOuterShape;
                BevelShapeHelper.smethod_8(closeShapeTool2, closeShapeTool);
                DrawObjects = MergeBevelToSideWhileSideIsZero(closeShapeTool2);
            }
            smethod_25(closeShapeTool, DrawObjects);
            if (LoopHelper.HasLoops(DrawObjects))
            {
                while (DrawObjects.First().OperationMode.Mode == CommonEnums.eOperationMode.Loop)
                {
                    IDrawObject item = DrawObjects.First();
                    DrawObjects.Remove(item);
                    DrawObjects.Add(item);
                }
            }
            bool flag;
            if (flag = smethod_3(closeShapeTool))
            {
                List<IDrawObject> list = CAxisHelper.CalculateCAxisForTranistLeadPointObjects(DrawObjects, CuttingDirection, closeShapeTool.IsOuterShape, bool_3: true);
                if (list == null)
                {
                    throw new LeadPointFailedException();
                }
                DrawObjects = list;
            }
            List<List<IDrawObject>> list_ = MicroJointHelper.smethod_13(DrawObjects);
            newLeadPointInput_0.IsValid = method_5(this, list_, newLeadPointInput_0, (!flag) ? ShapeHelper.CloneCloseShapeWithSameId(closeShapeTool) : method_7(list_, bool_0), flag);
            newLeadPointInput_0.IsAllowedToValidate = isAllowedToValidate;
            if (!newLeadPointInput_0.IsValid.Value)
            {
                throw new LeadPointFailedException();
            }
        }

        public MicroJointCloseShapeLeadPoint(NewLeadPointManuallyInput newLeadPointManuallyInput_0, bool bool_0, double double_0)
            : this(newLeadPointManuallyInput_0.GetLeadSettings(), bool_0)
        {
            CAMShapeTool targetCamShape = newLeadPointManuallyInput_0.TargetCamShape;
            CloseShapeTool closeShapeTool = newLeadPointManuallyInput_0.TargetShape as CloseShapeTool;
            UnitPoint mousePoint = newLeadPointManuallyInput_0.MousePoint;
            _ = newLeadPointManuallyInput_0.NestedShapes;
            bool isAllowedToValidate = newLeadPointManuallyInput_0.IsAllowedToValidate;
            CamShape = targetCamShape;
            DrawObjects = closeShapeTool.CloseShapeParam.DrawingObjects.CloneWithSameId();
            OriginalDrawObject = closeShapeTool;
            IsOuterLead = !bool_0;
            closeShapeTool.LeadPoint = this;
            DrawObjects = ShapeHelper.ArrangeShapesInContinuousOrder(DrawObjects, bool_0 ? CommonEnums.eArc3PDirection.kCCW : CommonEnums.eArc3PDirection.kCW, bool_0: true);
            if (closeShapeTool.IsOuterShape)
            {
                CloseShapeTool closeShapeTool2 = method_9(DrawObjects, closeShapeTool.CloseShapeCuttingSequence, bool_0: true);
                closeShapeTool2.IsOuterShape = closeShapeTool.IsOuterShape;
                BevelShapeHelper.smethod_8(closeShapeTool2, closeShapeTool);
                DrawObjects = MergeBevelToSideWhileSideIsZero(closeShapeTool2);
            }
            smethod_24(DrawObjects, mousePoint, double_0);
            if (LoopHelper.HasLoops(DrawObjects))
            {
                while (DrawObjects.First().OperationMode.Mode == CommonEnums.eOperationMode.Loop)
                {
                    IDrawObject item = DrawObjects.First();
                    DrawObjects.Remove(item);
                    DrawObjects.Add(item);
                }
            }
            bool flag;
            if (flag = smethod_3(closeShapeTool))
            {
                List<IDrawObject> list = CAxisHelper.CalculateCAxisForTranistLeadPointObjects(DrawObjects, CuttingDirection, closeShapeTool.IsOuterShape, bool_3: true);
                if (list == null)
                {
                    throw new LeadPointFailedException();
                }
                DrawObjects = list;
            }
            List<List<IDrawObject>> list_ = MicroJointHelper.smethod_13(DrawObjects);
            newLeadPointManuallyInput_0.IsValid = method_5(this, list_, newLeadPointManuallyInput_0, (!flag) ? ShapeHelper.CloneCloseShapeWithSameId(closeShapeTool) : method_7(list_, bool_0), flag);
            newLeadPointManuallyInput_0.IsAllowedToValidate = isAllowedToValidate;
            if (!newLeadPointManuallyInput_0.IsValid.Value)
            {
                throw new LeadPointFailedException();
            }
        }

        public MicroJointCloseShapeLeadPoint(UpdateLeadPointInput updateLeadPointInput_0, bool bool_0)
            : this(updateLeadPointInput_0.Configuration.DefaultLeadSettings, bool_0)
        {
            CloseShapeTool closeShapeTool = updateLeadPointInput_0.TargetShape as CloseShapeTool;
            CAMShapeTool targetCamShape = updateLeadPointInput_0.TargetCamShape;
            _ = updateLeadPointInput_0.NestedShapes;
            bool isAllowedToValidate = updateLeadPointInput_0.IsAllowedToValidate;
            CamShape = targetCamShape;
            DrawObjects = closeShapeTool.CloseShapeParam.DrawingObjects.CloneWithSameId();
            OriginalDrawObject = closeShapeTool;
            IsOuterLead = !bool_0;
            DrawObjects = ShapeHelper.ArrangeShapesInContinuousOrder(DrawObjects, bool_0 ? CommonEnums.eArc3PDirection.kCCW : CommonEnums.eArc3PDirection.kCW, bool_0: true);
            List<List<IDrawObject>> list_ = MicroJointHelper.smethod_13(DrawObjects);
            CloseShapeTool closeShapeTool2 = ShapeHelper.CloneCloseShapeWithSameId(closeShapeTool);
            updateLeadPointInput_0.IsValid = method_6(this, updateLeadPointInput_0, closeShapeTool2, bool_1: false);
            updateLeadPointInput_0.IsAllowedToValidate = isAllowedToValidate;
            if (!updateLeadPointInput_0.IsValid.Value)
            {
                throw new LeadPointFailedException();
            }
        }

        protected override LeadPoint CloneMember()
        {
            MicroJointCloseShapeLeadPoint microJointCloseShapeLeadPoint_0 = new(this);
            MicroJointLeadPoints.ForEach((MicroJointLeadPoint microJointLeadPoint_0) =>
            {
                if (microJointLeadPoint_0 != null)
                {
                    microJointCloseShapeLeadPoint_0.MicroJointLeadPoints.Add(microJointLeadPoint_0.Clone() as MicroJointLeadPoint);
                }
            });
            return microJointCloseShapeLeadPoint_0;
        }

        public override IEnumerable<Tuple<IDrawObject, CommonEnums.eDrawingColorType>> GetLeadPointIDrawObjs()
        {
            LeadPoint leadPoint = null;
            foreach (MicroJointLeadPoint microJointLeadPoint in MicroJointLeadPoints)
            {
                if (leadPoint != null)
                {
                    LineTool line = LineTool.GetLine(new LineParameter(leadPoint.LeadOutPoint, microJointLeadPoint.LeadInPoint));
                    yield return new Tuple<IDrawObject, CommonEnums.eDrawingColorType>(line, CommonEnums.eDrawingColorType.ToolPathColor);
                }
                foreach (Tuple<IDrawObject, CommonEnums.eDrawingColorType> leadPointIDrawObj in microJointLeadPoint.GetLeadPointIDrawObjs())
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

        public override bool Mirror(double axisForFlip, CommonEnums.eFlipType flipType)
        {
            LiPointOnShape = GetMirroredPoint(LiPointOnShape, axisForFlip, flipType);
            LoPointOnShape = GetMirroredPoint(LoPointOnShape, axisForFlip, flipType);
            UnitPoint liPointOnShape = LiPointOnShape;
            LiPointOnShape = LoPointOnShape;
            LoPointOnShape = liPointOnShape;
            foreach (MicroJointLeadPoint microJointLeadPoint in MicroJointLeadPoints)
            {
                if (!microJointLeadPoint.Mirror(axisForFlip, flipType))
                {
                    return false;
                }
            }
            return base.Mirror(axisForFlip, flipType);
        }

        private bool method_5(MicroJointCloseShapeLeadPoint microJointCloseShapeLeadPoint_0, List<List<IDrawObject>> list_0, NewLeadPointInput newLeadPointInput_0, CloseShapeTool closeShapeTool_0, bool bool_1)
        {
            foreach (List<IDrawObject> item in list_0)
            {
                if (!item.IsNullOrEmpty())
                {
                    CloseShapeTool closeShapeTool = newLeadPointInput_0.TargetShape as CloseShapeTool;
                    CloseShapeTool closeShapeTool2 = method_9(item, closeShapeTool.CloseShapeCuttingSequence, bool_0: true);
                    closeShapeTool2.IsOuterShape = closeShapeTool.IsOuterShape;
                    NewLeadPointInput newLeadPointInput_1 = new(closeShapeTool2, newLeadPointInput_0.TargetCamShape, newLeadPointInput_0.NestedShapes, newLeadPointInput_0.Validity, newLeadPointInput_0.WarnIntersectionAction, newLeadPointInput_0.Configuration);
                    if (!(LeadPointFactory.smethod_45(newLeadPointInput_1, closeShapeTool_0, bool_1) is MicroJointLeadPoint microJointLeadPoint))
                    {
                        return false;
                    }
                    microJointLeadPoint.SetLeadObject();
                    microJointCloseShapeLeadPoint_0.MicroJointLeadPoints.Add(microJointLeadPoint);
                }
            }
            LoopHelper.smethod_43(microJointCloseShapeLeadPoint_0);
            microJointCloseShapeLeadPoint_0.LeadInPoint = microJointCloseShapeLeadPoint_0.MicroJointLeadPoints.First().LeadInPoint;
            microJointCloseShapeLeadPoint_0.LiPointOnShape = microJointCloseShapeLeadPoint_0.MicroJointLeadPoints.First().LiPointOnShape;
            microJointCloseShapeLeadPoint_0.LeadOutPoint = microJointCloseShapeLeadPoint_0.MicroJointLeadPoints.Last().LeadOutPoint;
            microJointCloseShapeLeadPoint_0.LoPointOnShape = microJointCloseShapeLeadPoint_0.MicroJointLeadPoints.Last().LoPointOnShape;
            return true;
        }

        private bool method_6(MicroJointCloseShapeLeadPoint microJointCloseShapeLeadPoint_0, UpdateLeadPointInput updateLeadPointInput_0, CloseShapeTool closeShapeTool_0, bool bool_1)
        {
            List<MicroJointLeadPoint> microJointLeadPoints = (updateLeadPointInput_0.OldLeadPoint as MicroJointCloseShapeLeadPoint).MicroJointLeadPoints;
            foreach (MicroJointLeadPoint item in microJointLeadPoints)
            {
                List<IDrawObject> drawObjects = item.DrawObjects;
                CloseShapeTool closeShapeTool = updateLeadPointInput_0.TargetShape as CloseShapeTool;
                CloseShapeTool closeShapeTool2 = method_9(drawObjects, closeShapeTool.CloseShapeCuttingSequence, bool_0: true);
                closeShapeTool2.IsOuterShape = closeShapeTool.IsOuterShape;
                updateLeadPointInput_0.TargetShape = closeShapeTool2;
                updateLeadPointInput_0.OldLeadPoint = item;
                if (LeadPointFactory.smethod_46(updateLeadPointInput_0, closeShapeTool_0, bool_1) is MicroJointLeadPoint microJointLeadPoint)
                {
                    microJointLeadPoint.SetLeadObject();
                    microJointCloseShapeLeadPoint_0.MicroJointLeadPoints.Add(microJointLeadPoint);
                    continue;
                }
                return false;
            }
            LoopHelper.smethod_43(microJointCloseShapeLeadPoint_0);
            microJointCloseShapeLeadPoint_0.LeadInPoint = microJointCloseShapeLeadPoint_0.MicroJointLeadPoints.First().LeadInPoint;
            microJointCloseShapeLeadPoint_0.LiPointOnShape = microJointCloseShapeLeadPoint_0.MicroJointLeadPoints.First().LiPointOnShape;
            microJointCloseShapeLeadPoint_0.LeadOutPoint = microJointCloseShapeLeadPoint_0.MicroJointLeadPoints.Last().LeadOutPoint;
            microJointCloseShapeLeadPoint_0.LoPointOnShape = microJointCloseShapeLeadPoint_0.MicroJointLeadPoints.Last().LoPointOnShape;
            return true;
        }

        private static void smethod_24(List<IDrawObject> list_0, UnitPoint unitPoint_0, double double_0)
        {
            IDrawObject drawObject = null;
            for (int i = 0; i < list_0.Count; i++)
            {
                bool flag = false;
                IDrawObject drawObject2 = list_0[i];
                if (drawObject2.OperationMode.Mode == CommonEnums.eOperationMode.Loop)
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
                smethod_26(list_0, drawObject);
            }
        }

        private static void smethod_25(CloseShapeTool closeShapeTool_0, List<IDrawObject> list_0)
        {
            List<IDrawObject> bottomRightObjects = CuttingOrderHelper.GetBottomRightObjects(closeShapeTool_0, list_0);
            bottomRightObjects = bottomRightObjects.Where((IDrawObject idrawObject_0) => !LeadHelper.HasMicroJoint(idrawObject_0)).ToList();
            smethod_26(list_0, bottomRightObjects.First());
        }

        private static void smethod_26(List<IDrawObject> list_0, IDrawObject idrawObject_0)
        {
            if (list_0.First() != idrawObject_0)
            {
                List<IDrawObject> list = new();
                int count = list_0.IndexOf(idrawObject_0);
                list.AddRange(list_0.Take(count));
                list_0.RemoveRange(0, count);
                list_0.AddRange(list);
            }
        }

        public static LeadPoint MirrorMicrojointLeadPoints(CAMShapeTool camshapeTool_0, CloseShapeTool closeShapeTool_0, Configuration configuration_0, bool bool_0, List<CAMShapeTool> list_0)
        {
            LeadPointValidityInput leadPointValidityInput_ = LeadPointValidityInput.EnableValidationConditions();
            NewLeadPointInput newLeadPointInput = new(null, camshapeTool_0, null, leadPointValidityInput_, null, configuration_0);
            newLeadPointInput.IsAllowedToValidate = true;
            newLeadPointInput.TargetCamShape = camshapeTool_0;
            newLeadPointInput.TargetShape = closeShapeTool_0;
            newLeadPointInput.Validity.IsCheckIntersectionWithOtherShapes = !bool_0;
            newLeadPointInput.NestedShapes = list_0;
            newLeadPointInput.WarnIntersectionAction = LeadHelper.WarnLeadIntersectsWithNestedShapes;
            try
            {
                return new MicroJointCloseShapeLeadPoint(newLeadPointInput, bool_0);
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

        public static LeadPoint RotateMicrojointLeadPoints(CAMShapeTool camshapeTool_0, CloseShapeTool closeShapeTool_0, Configuration configuration_0, bool bool_0, List<CAMShapeTool> list_0)
        {
            LeadPointValidityInput leadPointValidityInput_ = LeadPointValidityInput.EnableValidationConditions();
            NewLeadPointInput newLeadPointInput = new(null, camshapeTool_0, null, leadPointValidityInput_, null, configuration_0);
            newLeadPointInput.IsAllowedToValidate = true;
            newLeadPointInput.TargetCamShape = camshapeTool_0;
            newLeadPointInput.TargetShape = closeShapeTool_0;
            newLeadPointInput.Validity.IsCheckIntersectionWithOtherShapes = !bool_0;
            newLeadPointInput.NestedShapes = list_0;
            newLeadPointInput.WarnIntersectionAction = LeadHelper.WarnLeadIntersectsWithNestedShapes;
            try
            {
                return new MicroJointCloseShapeLeadPoint(newLeadPointInput, bool_0);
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

        private CloseShapeTool method_7(List<List<IDrawObject>> list_0, bool bool_0)
        {
            CloseShapeTool closeShapeTool = OriginalDrawObject as CloseShapeTool;
            if (bool_0)
            {
                return closeShapeTool;
            }
            List<IDrawObject> list_1 = new();
            list_0.ForEach((List<IDrawObject> list_2) =>
            {
                list_1.AddRange(list_2.CloneWithSameId());
            });
            return method_9(list_1, closeShapeTool.CloseShapeCuttingSequence, bool_0: true);
        }

        private CloseShapeTool method_9(List<IDrawObject> list_0, CloseShapeCuttingSequence closeShapeCuttingSequence_0, bool bool_0)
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

        public override void DeleteLead(CamCanvas camCanvas, bool deleteLeadIn, int childLeadPointIndex)
        {
            if (childLeadPointIndex < 0)
            {
                return;
            }
            ToolPath toolPath = camCanvas.ToolPath;
            int int_ = toolPath.IndexOf(this);
            MicroJointCloseShapeLeadPoint microJointCloseShapeLeadPoint = Clone() as LeadPoint as MicroJointCloseShapeLeadPoint;
            MicroJointLeadPoint leadPoint_ = microJointCloseShapeLeadPoint.MicroJointLeadPoints[childLeadPointIndex];
            if (deleteLeadIn)
            {
                if (MicroJointLeadPoints.Count > 1)
                {
                    List<LeadPoint> list = microJointCloseShapeLeadPoint.MicroJointLeadPoints.Cast<LeadPoint>().ToList();
                    if (DeleteLeadInLeadOutHelper.DeleteLeadIn(list, leadPoint_))
                    {
                        microJointCloseShapeLeadPoint.MicroJointLeadPoints = list.Cast<MicroJointLeadPoint>().ToList();
                        LeadHelper.smethod_91(camCanvas, toolPath, this, microJointCloseShapeLeadPoint, int_);
                    }
                }
                else
                {
                    DeleteLeadInLeadOutHelper.DeleteLeadIn(toolPath, this);
                }
            }
            else if (DeleteLeadInLeadOutHelper.DeleteLeadOut(leadPoint_))
            {
                LeadHelper.smethod_91(camCanvas, toolPath, this, microJointCloseShapeLeadPoint, int_);
            }
        }

        public override List<LeadPoint> Export()
        {
            return MicroJointLeadPoints.Cast<LeadPoint>().ToList();
        }

    }
}
