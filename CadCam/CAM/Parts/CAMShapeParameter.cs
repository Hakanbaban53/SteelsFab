using SteelsCAM.CadCam.CAM.Bevel;
using SteelsCAM.CadCam.CAM.Connections;
using SteelsCAM.CadCam.Shared.Core;
using SteelsCAM.CadCam.Shared.ShapeHelpers;
using System;
using System.Collections.Generic;
using System.Linq;
using ProtoBuf;

namespace SteelsCAM.CadCam.CAM.Parts
{
    [Serializable]
    internal partial class CAMShapeParameter : IShapeParameter
    {
        public override UnitPoint[] Points
        {
            get
            {
                List<UnitPoint> lstPoints = [.. RequireClosedShapeOuterLayer().ShapeParam.Points];
                ClosedShapeInnerObjects.ForEach(closeShapeTool_0 =>
                {
                    lstPoints.AddRange(closeShapeTool_0.ShapeParam.Points);
                });
                return [.. lstPoints];
            }
            set
            {
            }
        }

        [ProtoMember(6, AsReference = true)]
        public ConnectionDataContainer? ConnectionDataContainer { get; set; }

        public override void ChangeParameterOrder()
        {
            RequireClosedShapeOuterLayer().CloseShapeParam.ChangeParameterOrder();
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
            RequireClosedShapeOuterLayer().CloseShapeParam.AddOffset(offset);
            ClosedShapeInnerObjects.ForEach(closeShapeTool_0 =>
            {
                closeShapeTool_0.CloseShapeParam.AddOffset(offset);
            });
            MarkingShapes.ForEach(closeShapeTool_0 =>
            {
                closeShapeTool_0.CloseShapeParam.AddOffset(offset);
            });
            OpenShapes.ForEach(closeShapeTool_0 =>
            {
                closeShapeTool_0.CloseShapeParam.AddOffset(offset);
            });
        }

        public override IShapeParameter CloneParameter()
        {
            ConnectionDataContainer? currentConnectionDataContainer = ConnectionDataContainer;
            CAMShapeParameter cloneParameter = new()
            {
                ClosedShapeOuterLayer = (CloseShapeTool)RequireClosedShapeOuterLayer().Clone()
            };
            if (currentConnectionDataContainer.IsNullOrEmpty())
            {
                cloneParameter.ClosedShapeInnerObjects.AddRange(GetClonedCloseShapes(ClosedShapeInnerObjects));
                cloneParameter.MarkingShapes.AddRange(GetClonedCloseShapes(MarkingShapes));
                cloneParameter.OpenShapes.AddRange(GetClonedCloseShapes(OpenShapes));
                CommonCutObjects.ForEach(shape =>
                {
                    cloneParameter.CommonCutObjects.Add(shape.Clone());
                });
            }
            else
            {
                ConnectionDataContainer connectionDataContainerClone = currentConnectionDataContainer.Clone();
                cloneParameter.ConnectionDataContainer = connectionDataContainerClone;
                foreach (CAMShapeTool participantCamShape in connectionDataContainerClone.RequireParticipantCamShapes())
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
                List<CloseShapeTool> list = [];
                for (int num2 = 0; num2 < closeShapeTool.CloseShapeParam.MarkingMappingShapes.Count; num2++)
                {
                    CloseShapeTool closeShapeTool_0 = closeShapeTool.CloseShapeParam.MarkingMappingShapes[num2];
                    if (closeShapeTool_0.OperationMode.Mode == CommonEnums.eOperationMode.OpenShape)
                    {
                        list.AddRange([.. cloneParameter.OpenShapes.Where(closeShapeTool4 => closeShapeTool4.FamilyId.Equals(closeShapeTool_0.FamilyId, StringComparison.Ordinal))]);
                    }
                    else if (closeShapeTool_0.OperationMode.Mode == CommonEnums.eOperationMode.Marking)
                    {
                        list.AddRange([.. cloneParameter.MarkingShapes.Where(closeShapeTool4 => closeShapeTool4.FamilyId.Equals(closeShapeTool_0.FamilyId, StringComparison.Ordinal))]);
                    }
                }
                closeShapeTool2.CloseShapeParam.MarkingMappingShapes = list;
            }
            CloseShapeTool outerLayer = RequireClosedShapeOuterLayer();
            if (outerLayer.TopBevelCloseShape is { } topBevel)
            {
                Method0(BevelCuttingType.Top, cloneParameter.ClosedShapeOuterLayer, topBevel);
            }
            if (outerLayer.BottomBevelCloseShape is { } bottomBevel)
            {
                Method0(BevelCuttingType.Bottom, cloneParameter.ClosedShapeOuterLayer, bottomBevel);
            }
            for (int num3 = 0; num3 < ClosedShapeInnerObjects.Count; num3++)
            {
                CloseShapeTool closeShapeTool3 = ClosedShapeInnerObjects[num3];
                CloseShapeTool closeShapeTool_1 = cloneParameter.ClosedShapeInnerObjects[num3];
                if (closeShapeTool3.TopBevelCloseShape != null)
                {
                    Method0(BevelCuttingType.Top, closeShapeTool_1, closeShapeTool3.TopBevelCloseShape);
                }
                if (closeShapeTool3.BottomBevelCloseShape != null)
                {
                    Method0(BevelCuttingType.Bottom, closeShapeTool_1, closeShapeTool3.BottomBevelCloseShape);
                }
            }
            return cloneParameter;
        }

        private static void Method0(BevelCuttingType bevelCuttingType_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1)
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
                case BevelCuttingType.Side:
                default:
                    break;
            }
            Method_1(closeShapeTool_0, closeShapeTool, bevelCuttingType_0);
        }

        private static List<CloseShapeTool> GetClonedCloseShapes(List<CloseShapeTool> closeShapes)
        {
            List<CloseShapeTool> list = [];
            if (closeShapes.IsNullOrEmpty())
            {
                return list;
            }
            foreach (CloseShapeTool closeShape in closeShapes)
            {
                list.Add((CloseShapeTool)closeShape.Clone());
            }
            return list;
        }

        private static void Method_1(CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, BevelCuttingType bevelCuttingType_0)
        {
            if (closeShapeTool_0 != null && closeShapeTool_1 != null)
            {
                SyncObjectIds(closeShapeTool_0.CloseShapeParam.DrawingObjects, closeShapeTool_1.CloseShapeParam.DrawingObjects, bevelCuttingType_0);
            }
        }

        private static void SyncObjectIds(List<IDrawObject> sideDrawingObjects, List<IDrawObject> clonedBevelDrawingObjects, BevelCuttingType bevelType)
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
