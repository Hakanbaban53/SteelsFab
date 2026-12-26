using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.CAM.Connections;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System;
using System.Collections.Generic;
using System.Linq;
using ProtoBuf;

namespace SteelsFab.CadCam.CAM.Parts
{
    internal partial class CAMShapeParameter : IShapeParameter
    {
        public override UnitPoint[] Points
        {
            get
            {
                List<UnitPoint> lstPoints = [.. RequireClosedShapeOuterLayer().ShapeParam.Points];
                ClosedShapeInnerObjects.ForEach(closeShape =>
                {
                    lstPoints.AddRange(closeShape.ShapeParam.Points);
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
            ClosedShapeInnerObjects.ForEach(contour =>
            {
                contour.CloseShapeParam.AddOffset(offset);
            });
            MarkingShapes.ForEach(otherContour =>
            {
                otherContour.CloseShapeParam.AddOffset(offset);
            });
            OpenShapes.ForEach(secondContour =>
            {
                secondContour.CloseShapeParam.AddOffset(offset);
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
                    cloneParameter.ClosedShapeInnerObjects.AddRange(participantCamShape.CAMShapeParam.ClosedShapeInnerObjects);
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
                CloseShapeTool closeShape = cloneParameter.ClosedShapeInnerObjects[num];
                List<CloseShapeTool> list = [];
                for (int index = 0; index < closeShapeTool.CloseShapeParam.MarkingMappingShapes.Count; index++)
                {
                    CloseShapeTool otherCloseShape = closeShapeTool.CloseShapeParam.MarkingMappingShapes[index];
                    if (otherCloseShape.OperationMode.Mode == CommonEnums.EOperationMode.OpenShape)
                    {
                        list.AddRange([.. cloneParameter.OpenShapes.Where(otherCloseShapeTool => otherCloseShapeTool.FamilyId.Equals(otherCloseShape.FamilyId, StringComparison.Ordinal))]);
                    }
                    else if (otherCloseShape.OperationMode.Mode == CommonEnums.EOperationMode.Marking)
                    {
                        list.AddRange([.. cloneParameter.MarkingShapes.Where(otherCloseShapeTool => otherCloseShapeTool.FamilyId.Equals(otherCloseShape.FamilyId, StringComparison.Ordinal))]);
                    }
                }
                closeShape.CloseShapeParam.MarkingMappingShapes = list;
            }
            CloseShapeTool outerLayer = RequireClosedShapeOuterLayer();
            if (outerLayer.TopBevelCloseShape is { } topBevel)
            {
                AttachBevelContour(BevelCuttingType.Top, cloneParameter.ClosedShapeOuterLayer, topBevel);
            }
            if (outerLayer.BottomBevelCloseShape is { } bottomBevel)
            {
                AttachBevelContour(BevelCuttingType.Bottom, cloneParameter.ClosedShapeOuterLayer, bottomBevel);
            }
            for (int innerIndex = 0; innerIndex < ClosedShapeInnerObjects.Count; innerIndex++)
            {
                CloseShapeTool thirdCloseShape = ClosedShapeInnerObjects[innerIndex];
                CloseShapeTool firstCloseShape = cloneParameter.ClosedShapeInnerObjects[innerIndex];
                if (thirdCloseShape.TopBevelCloseShape != null)
                {
                    AttachBevelContour(BevelCuttingType.Top, firstCloseShape, thirdCloseShape.TopBevelCloseShape);
                }
                if (thirdCloseShape.BottomBevelCloseShape != null)
                {
                    AttachBevelContour(BevelCuttingType.Bottom, firstCloseShape, thirdCloseShape.BottomBevelCloseShape);
                }
            }
            return cloneParameter;
        }

        private static void AttachBevelContour(BevelCuttingType bevelCuttingType, CloseShapeTool firstCloseShape, CloseShapeTool secondCloseShape)
        {
            CloseShapeTool closeShapeTool = ShapeHelper.CloneCloseShapeWithSameId(secondCloseShape);
            closeShapeTool.Id = IDrawObject.GenerateNewID(closeShapeTool.ObjectType.ToString());
            switch (bevelCuttingType)
            {
                case BevelCuttingType.Top:
                    firstCloseShape.SetTopBevelCloseShape(closeShapeTool);
                    break;
                case BevelCuttingType.Bottom:
                    firstCloseShape.SetBottomBevelCloseShape(closeShapeTool);
                    break;
                case BevelCuttingType.Side:
                default:
                    break;
            }
            SetBevelContour(firstCloseShape, closeShapeTool, bevelCuttingType);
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

        private static void SetBevelContour(CloseShapeTool firstCloseShape, CloseShapeTool secondCloseShape, BevelCuttingType bevelCuttingType)
        {
            if (firstCloseShape != null && secondCloseShape != null)
            {
                SyncObjectIds(firstCloseShape.CloseShapeParam.DrawingObjects, secondCloseShape.CloseShapeParam.DrawingObjects, bevelCuttingType);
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
