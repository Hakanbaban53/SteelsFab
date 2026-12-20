using System;
using System.Collections.Generic;
using System.Linq;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.Shapes.DataClasses.ConnectPartData;
using ProtoBuf;

namespace SteelsCAM.CadCam
{
    [Serializable]
    public partial class CAMShapeParameter : IShapeParameter
    {
        public override UnitPoint[] Points
        {
            get
            {
                List<UnitPoint> lstPoints = new();
                lstPoints.AddRange(ClosedShapeOuterLayer.ShapeParam.Points);
                ClosedShapeInnerObjects.ForEach((CloseShapeTool closeShapeTool_0) =>
                {
                    lstPoints.AddRange(closeShapeTool_0.ShapeParam.Points);
                });
                return lstPoints.ToArray();
            }
            set
            {
            }
        }

        [ProtoMember(6, AsReference = true)]
        public ConnectionDataContainer ConnectionDataContainer { get; set; }

        public override void ChangeParameterOrder()
        {
            ClosedShapeOuterLayer.CloseShapeParam.ChangeParameterOrder();
            for (int i = 0; i < ClosedShapeInnerObjects.Count; i++)
            {
                ClosedShapeInnerObjects[i].CloseShapeParam.ChangeParameterOrder();
            }
        }

        public override void SetPoint(int pointToChange, UnitPoint point)
        {
        }

        public override void AddOffset(UnitPoint offset)
        {
            ClosedShapeOuterLayer.CloseShapeParam.AddOffset(offset);
            ClosedShapeInnerObjects.ForEach((CloseShapeTool closeShapeTool_0) =>
            {
                closeShapeTool_0.CloseShapeParam.AddOffset(offset);
            });
            MarkingShapes.ForEach((CloseShapeTool closeShapeTool_0) =>
            {
                closeShapeTool_0.CloseShapeParam.AddOffset(offset);
            });
            OpenShapes.ForEach((CloseShapeTool closeShapeTool_0) =>
            {
                closeShapeTool_0.CloseShapeParam.AddOffset(offset);
            });
        }

        public override IShapeParameter CloneParameter()
        {
            CAMShapeParameter cloneParameter = new();
            cloneParameter.ClosedShapeOuterLayer = ClosedShapeOuterLayer.Clone() as CloseShapeTool;
            if (ConnectionDataContainer.IsNullOrEmpty())
            {
                cloneParameter.ClosedShapeInnerObjects.AddRange(GetClonedCloseShapes(ClosedShapeInnerObjects));
                cloneParameter.MarkingShapes.AddRange(GetClonedCloseShapes(MarkingShapes));
                cloneParameter.OpenShapes.AddRange(GetClonedCloseShapes(OpenShapes));
                CommonCutObjects.ForEach((IDrawObject shape) =>
                {
                    cloneParameter.CommonCutObjects.Add(shape.Clone());
                });
            }
            else
            {
                ConnectionDataContainer connectionDataContainer = ConnectionDataContainer.Clone();
                cloneParameter.ConnectionDataContainer = connectionDataContainer;
                foreach (CAMShapeTool participantCamShape in connectionDataContainer.ParticipantCamShapes)
                {
                    cloneParameter.ClosedShapeInnerObjects.AddRange(participantCamShape.CAMShapeParam.mClosedShapeInnerObjects);
                    cloneParameter.MarkingShapes.AddRange(participantCamShape.CAMShapeParam.MarkingShapes);
                    cloneParameter.OpenShapes.AddRange(participantCamShape.CAMShapeParam.OpenShapes);
                    cloneParameter.CommonCutObjects.AddRange(participantCamShape.CAMShapeParam.CommonCutObjects);
                }
            }
            for (int num = 0; num < ClosedShapeInnerObjects.Count; num++)
            {
                CloseShapeTool closeShapeTool = ClosedShapeInnerObjects[num];
                if (closeShapeTool.CloseShapeParam.MarkingMappingShapes.IsNullOrEmpty())
                {
                    continue;
                }
                CloseShapeTool closeShapeTool2 = cloneParameter.ClosedShapeInnerObjects[num];
                List<CloseShapeTool> list = new();
                for (int num2 = 0; num2 < closeShapeTool.CloseShapeParam.MarkingMappingShapes.Count; num2++)
                {
                    CloseShapeTool closeShapeTool_0 = closeShapeTool.CloseShapeParam.MarkingMappingShapes[num2];
                    if (closeShapeTool_0.OperationMode.Mode == CommonEnums.eOperationMode.OpenShape)
                    {
                        list.AddRange(cloneParameter.OpenShapes.Where((CloseShapeTool closeShapeTool4) => closeShapeTool4.FamilyId.Equals(closeShapeTool_0.FamilyId, StringComparison.InvariantCulture)).ToList());
                    }
                    else if (closeShapeTool_0.OperationMode.Mode == CommonEnums.eOperationMode.Marking)
                    {
                        list.AddRange(cloneParameter.MarkingShapes.Where((CloseShapeTool closeShapeTool4) => closeShapeTool4.FamilyId.Equals(closeShapeTool_0.FamilyId, StringComparison.InvariantCulture)).ToList());
                    }
                }
                closeShapeTool2.CloseShapeParam.MarkingMappingShapes = list;
            }
            if (ClosedShapeOuterLayer.TopBevelCloseShape != null)
            {
                method_0(BevelCuttingType.Top, cloneParameter.ClosedShapeOuterLayer, ClosedShapeOuterLayer.TopBevelCloseShape);
            }
            if (ClosedShapeOuterLayer.BottomBevelCloseShape != null)
            {
                method_0(BevelCuttingType.Bottom, cloneParameter.ClosedShapeOuterLayer, ClosedShapeOuterLayer.BottomBevelCloseShape);
            }
            for (int num3 = 0; num3 < ClosedShapeInnerObjects.Count; num3++)
            {
                CloseShapeTool closeShapeTool3 = ClosedShapeInnerObjects[num3];
                CloseShapeTool closeShapeTool_1 = cloneParameter.ClosedShapeInnerObjects[num3];
                if (closeShapeTool3.TopBevelCloseShape != null)
                {
                    method_0(BevelCuttingType.Top, closeShapeTool_1, closeShapeTool3.TopBevelCloseShape);
                }
                if (closeShapeTool3.BottomBevelCloseShape != null)
                {
                    method_0(BevelCuttingType.Bottom, closeShapeTool_1, closeShapeTool3.BottomBevelCloseShape);
                }
            }
            return cloneParameter;
        }

        private void method_0(BevelCuttingType bevelCuttingType_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1)
        {
            CloseShapeTool closeShapeTool = ShapeHelper.CloneCloseShapeWithSameId(closeShapeTool_1);
            closeShapeTool.Id = IDrawObject.GenerateNewID(closeShapeTool.ObjectType.ToString());
            switch (bevelCuttingType_0)
            {
                case BevelCuttingType.Top:
                    closeShapeTool_0.SetTopBevelCloseShape(closeShapeTool);
                    break;
                case BevelCuttingType.Bottom:
                    closeShapeTool_0.SetBottomBevelCloseShape(closeShapeTool);
                    break;
            }
            method_1(closeShapeTool_0, closeShapeTool, bevelCuttingType_0);
        }

        private List<CloseShapeTool> GetClonedCloseShapes(List<CloseShapeTool> closeShapes)
        {
            List<CloseShapeTool> list = new();
            if (closeShapes.IsNullOrEmpty())
            {
                return list;
            }
            foreach (CloseShapeTool closeShape in closeShapes)
            {
                list.Add(closeShape.Clone() as CloseShapeTool);
            }
            return list;
        }

        private void method_1(CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, BevelCuttingType bevelCuttingType_0)
        {
            if (closeShapeTool_0 != null && closeShapeTool_1 != null)
            {
                SyncObjectIds(closeShapeTool_0.CloseShapeParam.DrawingObjects, closeShapeTool_1.CloseShapeParam.DrawingObjects, bevelCuttingType_0);
            }
        }

        private void SyncObjectIds(List<IDrawObject> sideDrawingObjects, List<IDrawObject> clonedBevelDrawingObjects, BevelCuttingType bevelType)
        {
            List<IDrawObject> distinctBevelDrawingObjects = BevelShapeHelper.GetDistinctBevelDrawingObjects(sideDrawingObjects, bevelType);
            for (int i = 0; i < distinctBevelDrawingObjects.Count; i++)
            {
                for (int j = 0; j < clonedBevelDrawingObjects.Count; j++)
                {
                    if (!(distinctBevelDrawingObjects[i].FamilyId != clonedBevelDrawingObjects[j].FamilyId))
                    {
                        clonedBevelDrawingObjects[j].Id = distinctBevelDrawingObjects[i].Id;
                        break;
                    }
                }
            }
        }
    }
}
