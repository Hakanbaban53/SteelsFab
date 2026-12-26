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
        private class MicroJointDeletion(CAMShapeTool camShape, CloseShapeTool contour, List<IDrawObject> drawObjects, List<IDrawObject> drawObjects7)
        {
            public CAMShapeTool camshapeTool_0 = camShape;

            public CloseShapeTool closeShapeTool_0 = contour;

            public List<IDrawObject> list_0 = drawObjects;

            public List<IDrawObject> list_1 = drawObjects7;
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
                    Method_1();
                }
            }
        }

        public override bool CanExecute()
        {
            return CurrentCanvas is CamCanvas;
        }

        private void Method_1()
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
                list = [.. from CAMShapeTool camshapeTool_0 in camCanvas.DataModel.DrawingObjects
                        where camshapeTool_0.CommoncutGroupId == segmentHit.CamShape.CommoncutGroupId
                        select camshapeTool_0];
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
                List<IDrawObject> drawObjects7 = closeShape.CloseShapeParam.DrawingObjects.CloneWithSameId();
                List<IDrawObject> drawObjects = closeShape.CloseShapeParam.DrawingObjects;
                if (!MicroJointHelper.HasMicroJoint(drawObjects))
                {
                    continue;
                }
                List<IDrawObject> otherDrawObjects = [];
                int num2 = num;
                IDrawObject drawObject = drawObjects[num];
                if (MicroJointHelper.IsMicroJointUsedForBevel(drawObject))
                {
                    return;
                }
                otherDrawObjects.Add(drawObject);
                int num3 = -1;
                bool flag = true;
                while (flag)
                {
                    if (num3 != -1)
                    {
                        num = num3;
                        otherDrawObjects.Insert(0, drawObjects[num3]);
                    }
                    num3 = ShapeHelper.GetPreviousIndex(num, drawObjects.Count);
                    if (drawObjects[num3].OperationMode.Mode != CommonEnums.EOperationMode.MicroJoint)
                    {
                        flag = false;
                    }
                }
                num3 = -1;
                num = num2;
                flag = true;
                while (flag)
                {
                    if (num3 != -1)
                    {
                        num = num3;
                        otherDrawObjects.Add(drawObjects[num3]);
                    }
                    num3 = ShapeHelper.GetNextIndex(num, drawObjects.Count);
                    if (drawObjects[num3].OperationMode.Mode != CommonEnums.EOperationMode.MicroJoint)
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
                    int index3 = drawObjects.IndexOf(thirdDrawObject);
                    drawObjects = MicroJointHelper.DeleteMicroJoints(drawObjects, closeShape.IsOuterShape, index3);
                }
                microJointDeletions.Add(new MicroJointDeletion(item, closeShape, drawObjects, drawObjects7));
                if (otherDrawObjects.Count != 0)
                {
                    item.InvalidateOverlayGeometry();
                    item.SetDirtyFlagOn();
                }
            }
            CurrentCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            microJointDeletions.ForEach(microJointDeletion =>
            {
                MicroJointHelper.RemoveLeadPoints(microJointDeletion.closeShapeTool_0, camCanvas.ToolPath);
                UndoRedoMicroJoint undoRedoMicroJoint = new(microJointDeletion.camshapeTool_0.UniqueID, microJointDeletion.closeShapeTool_0.Id, microJointDeletion.list_0, microJointDeletion.list_1);
                CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(undoRedoMicroJoint);
            });
            CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
            camCanvas.DoInvalidate();
        }

    }
}
