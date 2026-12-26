using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using SteelsFab.CadCam.Shared.UndoRedo;
using System.Diagnostics;
using System.Collections.Generic;
using System.Linq;
using SteelsFab.CadCam.CAM.Lead;
using MessageBoxIcon = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAM.Commands
{
    internal class DeleteMicroJointAllCommand : BaseCommand
    {
        public override void Execute()
        {
            if (!CanExecute())
            {
                CurrentCanvas.SetCommand(new NoneCommand());
            }
            if (CurrentCanvas.DataModel.SelectedCount == 0)
            {
                _ = CurrentCanvas.ShowCommandMessage(CommonFunction.GetUIMessage("SELECTION_ERROR_SELECTSHAPE"), CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxIcon.Error);
                CurrentCanvas.SetCommand(new NoneCommand());
            }
            else
            {
                DeleteSelectedMicroJoints();
            }
        }

        public override bool CanExecute()
        {
            return CurrentCanvas is CamCanvas;
        }

        private void DeleteSelectedMicroJoints()
        {
            CamCanvas wPFCamCanvas = (CamCanvas)CurrentCanvas;
            wPFCamCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            List<IDrawObject> list = [.. wPFCamCanvas.DataModel.SelectedObjects.Where(drawObject => drawObject.ObjectType != CommonEnums.EShape.Dimension)];
            foreach (CAMShapeTool item in list.Cast<CAMShapeTool>())
            {
                bool flag = TryDeleteMicroJoint(wPFCamCanvas, item, item.CAMShapeParam.RequireClosedShapeOuterLayer());
                List<CloseShapeTool> closedShapeInnerObjects = item.CAMShapeParam.ClosedShapeInnerObjects;
                foreach (CloseShapeTool closeShape in closedShapeInnerObjects)
                {
                    bool flag2 = TryDeleteMicroJoint(wPFCamCanvas, item, closeShape);
                    if (!flag)
                    {
                        flag = flag2;
                    }
                }
                if (flag)
                {
                    item.InvalidateOverlayGeometry();
                    item.SetDirtyFlagOn();
                }
            }
            wPFCamCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
            wPFCamCanvas.DoInvalidate();
        }

        private bool TryDeleteMicroJoint(CamCanvas camCanvas, CAMShapeTool camShape, CloseShapeTool closeShape)
        {
            bool flag;
            if (!(flag = MicroJointHelper.HasMicroJoint(closeShape)))
            {
                return false;
            }
            List<IDrawObject> list = closeShape.CloseShapeParam.DrawingObjects;
            List<IDrawObject> drawObjects7 = closeShape.CloseShapeParam.DrawingObjects.CloneWithSameId();
            int num = list.IndexOf(list.First(LeadHelper.HasMicroJoint));
            int num2 = num;
            bool flag2 = false;
            while (flag)
            {
                IDrawObject drawObject = list[num];
                while (MicroJointHelper.IsMicroJointUsedForBevel(drawObject))
                {
                    int nextIndex = ShapeHelper.GetNextIndex(num, list.Count);
                    if (nextIndex == num2)
                    {
                        break;
                    }
                    drawObject = list[nextIndex];
                    while (drawObject.OperationMode.Mode != CommonEnums.EOperationMode.MicroJoint)
                    {
                        nextIndex = ShapeHelper.GetNextIndex(nextIndex, list.Count);
                        if (nextIndex == num2)
                        {
                            break;
                        }
                        drawObject = list[nextIndex];
                    }
                    num = nextIndex;
                }
                int num3 = num;
                List<IDrawObject> drawObjects = [drawObject];
                int num4 = -1;
                bool flag3 = true;
                while (flag3)
                {
                    if (num4 != -1)
                    {
                        num = num4;
                        drawObjects.Insert(0, list[num4]);
                    }
                    num4 = ShapeHelper.GetPreviousIndex(num, list.Count);
                    flag3 = !MicroJointHelper.IsValidObjectToGenerateMicroJoint(list[num4]);
                }
                num4 = -1;
                num = num3;
                flag3 = true;
                while (flag3)
                {
                    if (num4 != -1)
                    {
                        num = num4;
                        drawObjects.Add(list[num4]);
                    }
                    num4 = ShapeHelper.GetNextIndex(num, list.Count);
                    flag3 = !MicroJointHelper.IsValidObjectToGenerateMicroJoint(list[num4]);
                }
                if (drawObjects != null && drawObjects.Count > 0)
                {
                    int nextIndex2 = ShapeHelper.GetNextIndex(list.IndexOf(drawObjects.Last()), list.Count);
                    if (nextIndex2 != -1)
                    {
                        IDrawObject otherDrawObject = list[nextIndex2];
                        if (MicroJointHelper.IsValidObjectToGenerateMicroJoint(otherDrawObject))
                        {
                            drawObjects.Add(otherDrawObject);
                        }
                    }
                }
                _ = (drawObjects ?? throw new UnreachableException("list2 has no value.")).RemoveAll(MicroJointHelper.IsMicroJointUsedForBevel);
                if (drawObjects.Count > 0 && !MicroJointHelper.HasMicroJoint(drawObjects))
                {
                    drawObjects.Clear();
                }
                foreach (IDrawObject item in drawObjects)
                {
                    int index3 = list.IndexOf(item);
                    if (list.Count >= 3 || !list.All(drawObject2 => drawObject2.ObjectType == CommonEnums.EShape.Arc) || LeadHelper.HasMicroJoint(item))
                    {
                        list = MicroJointHelper.DeleteMicroJoints(list, closeShape.IsOuterShape, index3);
                        flag2 = true;
                        continue;
                    }
                    break;
                }
                if (list.Count == 1 && list.First().ObjectType == CommonEnums.EShape.Arc)
                {
                    CircleTool? circleTool = ArcHelper.ConvertArcToCircle(list.First() as ArcTool);
                    if (circleTool != null)
                    {
                        circleTool.Id = list.First().Id;
                        list.Clear();
                        list.Add(circleTool);
                    }
                }
                if (flag = MicroJointHelper.HasMicroJoint(list))
                {
                    List<IDrawObject> source = [.. list.Where(drawObject3 => drawObject3.OperationMode.Mode == CommonEnums.EOperationMode.MicroJoint)];
                    if (!source.Any(drawObject4 => !MicroJointHelper.IsMicroJointUsedForBevel(drawObject4)))
                    {
                        flag = false;
                    }
                }
                if (flag)
                {
                    num = list.IndexOf(list.First(LeadHelper.HasMicroJoint));
                }
            }
            if (!flag2)
            {
                return flag2;
            }
            MicroJointHelper.RemoveLeadPoints(closeShape, camCanvas.ToolPath);
            UndoRedoMicroJoint undoRedoMicroJoint = new(camShape.UniqueID, closeShape.Id, list, drawObjects7);
            CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(undoRedoMicroJoint);
            return flag2;
        }

    }
}
