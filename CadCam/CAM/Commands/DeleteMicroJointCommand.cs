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
        private class MicroJointDeletion(CAMShapeTool camshapeTool_1, CloseShapeTool closeShapeTool_1, List<IDrawObject> list_2, List<IDrawObject> list_3)
        {
            public CAMShapeTool camshapeTool_0 = camshapeTool_1;

            public CloseShapeTool closeShapeTool_0 = closeShapeTool_1;

            public List<IDrawObject> list_0 = list_2;

            public List<IDrawObject> list_1 = list_3;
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
            ShapeFinder.CloseShapeHit? class2134_0 = ShapeFinder.FindSegmentHit(MousePoint, camCanvas, null, LeadHelper.HasMicroJoint);
            if (class2134_0 == null)
            {
                return;
            }
            List<CAMShapeTool>? list = null;
            if (class2134_0.CAMShapeTool_0.CommoncutGroupId > 0)
            {
                list = [.. from CAMShapeTool camshapeTool_0 in camCanvas.DataModel.DrawingObjects
                        where camshapeTool_0.CommoncutGroupId == class2134_0.CAMShapeTool_0.CommoncutGroupId
                        select camshapeTool_0];
            }
            else
            {
                List<CAMShapeTool> camShapes = [class2134_0.CAMShapeTool_0];
                list = camShapes;
            }
            List<MicroJointDeletion> microJointDeletions = [];
            foreach (CAMShapeTool item in list)
            {
                class2134_0 = ShapeFinder.HitSegment(MousePoint, item, camCanvas, null, LeadHelper.HasMicroJoint);
                if (class2134_0 == null)
                {
                    continue;
                }
                CloseShapeTool closeShape = class2134_0.CloseShapeTool_0;
                int num = class2134_0.Int32_0;
                List<IDrawObject> list_ = closeShape.CloseShapeParam.DrawingObjects.CloneWithSameId();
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
                    int int_ = drawObjects.IndexOf(thirdDrawObject);
                    drawObjects = MicroJointHelper.DeleteMicroJoints(drawObjects, closeShape.IsOuterShape, int_);
                }
                microJointDeletions.Add(new MicroJointDeletion(item, closeShape, drawObjects, list_));
                if (otherDrawObjects.Count != 0)
                {
                    item.InvalidateOverlayGeometry();
                    item.SetDirtyFlagOn();
                }
            }
            CurrentCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            microJointDeletions.ForEach(class1132_0 =>
            {
                MicroJointHelper.RemoveLeadPoints(class1132_0.closeShapeTool_0, camCanvas.ToolPath);
                UndoRedoMicroJoint iundoRedoBase_ = new(class1132_0.camshapeTool_0.UniqueID, class1132_0.closeShapeTool_0.Id, class1132_0.list_0, class1132_0.list_1);
                CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(iundoRedoBase_);
            });
            CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
            camCanvas.DoInvalidate();
        }

    }
}
