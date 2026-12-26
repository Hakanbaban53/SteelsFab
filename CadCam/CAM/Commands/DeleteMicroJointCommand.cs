using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using SteelsFab.CadCam.Shared.UndoRedo;
using System.Diagnostics;
using System.Collections.Generic;
using System.Linq;
using SteelsFab.CadCam.CAM.Lead;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAM.Commands
{
    internal class DeleteMicroJointCommand : BaseCommand
    {
        private class MicroJointDeletion(CAMShapeTool camShape, CloseShapeTool contour, List<IDrawObject> drawObjects, List<IDrawObject> otherDrawObjects)
        {
            public CAMShapeTool CamShape = camShape;

            public CloseShapeTool Contour = contour;

            public List<IDrawObject> DrawObjects = drawObjects;

            public List<IDrawObject> DrawObjects2 = otherDrawObjects;
        }

        public override void Execute()
        {
            if (!CanExecute())
            {
                CurrentCanvas.SetCommand(new NoneCommand());
            }
        }

        public override void Execute(UnitPoint mousePoint, List<IDrawObject> hitList, CommandEnums.CommandSenderType commandSenderType)
        {
            if (CanExecute())
            {
                MousePoint = mousePoint;
                if (commandSenderType == CommandEnums.CommandSenderType.MouseUp)
                {
                    DeleteMicroJointAtClick();
                }
            }
        }

        public override bool CanExecute()
        {
            return CurrentCanvas is CamCanvas;
        }

        private void DeleteMicroJointAtClick()
        {
            CamCanvas camCanvas = (CamCanvas)CurrentCanvas;
            ShapeFinder.CloseShapeHit? segmentHit = ShapeFinder.FindSegmentHit(MousePoint, camCanvas, null, LeadHelper.HasMicroJoint);
            if (segmentHit == null)
            {
                return;
            }
            List<CAMShapeTool>? list = null;
            if (segmentHit.CamShape.CommoncutGroupId > 0)
            {
                list = [.. from CAMShapeTool camShape in camCanvas.DataModel.DrawingObjects
                        where camShape.CommoncutGroupId == segmentHit.CamShape.CommoncutGroupId
                        select camShape];
            }
            else
            {
                List<CAMShapeTool> camShapes = [segmentHit.CamShape];
                list = camShapes;
            }
            List<MicroJointDeletion> microJointDeletions = [];
            foreach (CAMShapeTool item in list)
            {
                segmentHit = ShapeFinder.HitSegment(MousePoint, item, camCanvas, null, LeadHelper.HasMicroJoint);
                if (segmentHit == null)
                {
                    continue;
                }
                CloseShapeTool closeShape = segmentHit.Contour;
                int num = segmentHit.SegmentIndex;
                List<IDrawObject> secondDrawObjects = closeShape.CloseShapeParam.DrawingObjects.CloneWithSameId();
                List<IDrawObject> drawObjects = closeShape.CloseShapeParam.DrawingObjects;
                if (!MicroJointHelper.HasMicroJoint(drawObjects))
                {
                    continue;
                }
                List<IDrawObject> otherDrawObjects = [];
                int previousIndex = num;
                IDrawObject drawObject = drawObjects[num];
                if (MicroJointHelper.IsMicroJointUsedForBevel(drawObject))
                {
                    return;
                }
                otherDrawObjects.Add(drawObject);
                int candidateIndex = -1;
                bool flag = true;
                while (flag)
                {
                    if (candidateIndex != -1)
                    {
                        num = candidateIndex;
                        otherDrawObjects.Insert(0, drawObjects[candidateIndex]);
                    }
                    candidateIndex = ShapeHelper.GetPreviousIndex(num, drawObjects.Count);
                    if (drawObjects[candidateIndex].OperationMode.Mode != CommonEnums.EOperationMode.MicroJoint)
                    {
                        flag = false;
                    }
                }
                candidateIndex = -1;
                num = previousIndex;
                flag = true;
                while (flag)
                {
                    if (candidateIndex != -1)
                    {
                        num = candidateIndex;
                        otherDrawObjects.Add(drawObjects[candidateIndex]);
                    }
                    candidateIndex = ShapeHelper.GetNextIndex(num, drawObjects.Count);
                    if (drawObjects[candidateIndex].OperationMode.Mode != CommonEnums.EOperationMode.MicroJoint)
                    {
                        flag = false;
                    }
                }
                if (otherDrawObjects != null && otherDrawObjects.Count > 0)
                {
                    int nextIndex = ShapeHelper.GetNextIndex(drawObjects.IndexOf(otherDrawObjects.Last()), drawObjects.Count);
                    if (nextIndex != -1)
                    {
                        IDrawObject otherDrawObject = drawObjects[nextIndex];
                        if (otherDrawObject.OperationMode.Mode != CommonEnums.EOperationMode.MicroJoint)
                        {
                            otherDrawObjects.Add(otherDrawObject);
                        }
                    }
                }
                _ = (otherDrawObjects ?? throw new UnreachableException("list5 has no value.")).RemoveAll(MicroJointHelper.IsMicroJointUsedForBevel);
                if (otherDrawObjects.Count > 0 && !MicroJointHelper.HasMicroJoint(otherDrawObjects))
                {
                    otherDrawObjects.Clear();
                }
                foreach (IDrawObject thirdDrawObject in otherDrawObjects)
                {
                    int index = drawObjects.IndexOf(thirdDrawObject);
                    drawObjects = MicroJointHelper.DeleteMicroJoints(drawObjects, closeShape.IsOuterShape, index);
                }
                microJointDeletions.Add(new MicroJointDeletion(item, closeShape, drawObjects, secondDrawObjects));
                if (otherDrawObjects.Count != 0)
                {
                    item.InvalidateOverlayGeometry();
                    item.SetDirtyFlagOn();
                }
            }
            CurrentCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            microJointDeletions.ForEach(microJointDeletion =>
            {
                MicroJointHelper.RemoveLeadPoints(microJointDeletion.Contour, camCanvas.ToolPath);
                UndoRedoMicroJoint undoRedoMicroJoint = new(microJointDeletion.CamShape.UniqueID, microJointDeletion.Contour.Id, microJointDeletion.DrawObjects, microJointDeletion.DrawObjects2);
                CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(undoRedoMicroJoint);
            });
            CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
            camCanvas.DoInvalidate();
        }

    }
}
