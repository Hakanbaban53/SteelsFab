using System.Collections.Generic;
using System.Linq;
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.UndoRedo;
using SteelsCAM.CadCam.Canvases;
using MessageBoxIcon = SteelsCAM.CadCam.CommonEnums.MessageBoxIcon;

namespace SteelsCAM.CadCam.Command
{
    public class DeleteMicroJointAllCommand : BaseCommand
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
                method_0();
            }
        }

        public override bool CanExecute()
        {
            return CurrentCanvas is CamCanvas;
        }

        private void method_0()
        {
            CamCanvas wPFCamCanvas = CurrentCanvas as CamCanvas;
            wPFCamCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            List<IDrawObject> list = wPFCamCanvas.DataModel.SelectedObjects.Where((IDrawObject idrawObject_0) => idrawObject_0.ObjectType != CommonEnums.eShape.Dimension).ToList();
            foreach (CAMShapeTool item in list)
            {
                bool flag = method_1(wPFCamCanvas, item, item.CAMShapeParam.ClosedShapeOuterLayer);
                List<CloseShapeTool> closedShapeInnerObjects = item.CAMShapeParam.ClosedShapeInnerObjects;
                foreach (CloseShapeTool item2 in closedShapeInnerObjects)
                {
                    bool flag2 = method_1(wPFCamCanvas, item, item2);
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

        private bool method_1(CamCanvas wpfcamCanvas_0, CAMShapeTool camshapeTool_0, CloseShapeTool closeShapeTool_0)
        {
            bool flag;
            if (!(flag = MicroJointHelper.HasMicroJoint(closeShapeTool_0)))
            {
                return false;
            }
            List<IDrawObject> list = closeShapeTool_0.CloseShapeParam.DrawingObjects;
            List<IDrawObject> list_ = closeShapeTool_0.CloseShapeParam.DrawingObjects.CloneWithSameId();
            int num = list.IndexOf(list.Where((IDrawObject idrawObject_0) => LeadHelper.HasMicroJoint(idrawObject_0)).First());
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
                    while (drawObject.OperationMode.Mode != CommonEnums.eOperationMode.MicroJoint)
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
                List<IDrawObject> list2 = new();
                list2.Add(drawObject);
                int num4 = -1;
                bool flag3 = true;
                while (flag3)
                {
                    if (num4 != -1)
                    {
                        num = num4;
                        list2.Insert(0, list[num4]);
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
                        list2.Add(list[num4]);
                    }
                    num4 = ShapeHelper.GetNextIndex(num, list.Count);
                    flag3 = !MicroJointHelper.IsValidObjectToGenerateMicroJoint(list[num4]);
                }
                if (list2 != null && list2.Count > 0)
                {
                    int nextIndex2 = ShapeHelper.GetNextIndex(list.IndexOf(list2.Last()), list.Count);
                    if (nextIndex2 != -1)
                    {
                        IDrawObject drawObject2 = list[nextIndex2];
                        if (MicroJointHelper.IsValidObjectToGenerateMicroJoint(drawObject2))
                        {
                            list2.Add(drawObject2);
                        }
                    }
                }
                list2.RemoveAll((IDrawObject idrawObject_0) => MicroJointHelper.IsMicroJointUsedForBevel(idrawObject_0));
                if (list2.Count > 0 && !MicroJointHelper.HasMicroJoint(list2))
                {
                    list2.Clear();
                }
                foreach (IDrawObject item in list2)
                {
                    int int_ = list.IndexOf(item);
                    if (list.Count >= 3 || !list.All((IDrawObject idrawObject_0) => idrawObject_0.ObjectType == CommonEnums.eShape.Arc) || LeadHelper.HasMicroJoint(item))
                    {
                        list = MicroJointHelper.DeleteMicroJoints(list, closeShapeTool_0.IsOuterShape, int_);
                        flag2 = true;
                        continue;
                    }
                    break;
                }
                if (list.Count == 1 && list.First().ObjectType == CommonEnums.eShape.Arc)
                {
                    CircleTool circleTool = ArcHelper.ConvertArcToCircle(list.First() as ArcTool);
                    if (circleTool != null)
                    {
                        circleTool.Id = list.First().Id;
                        list.Clear();
                        list.Add(circleTool);
                    }
                }
                if (flag = MicroJointHelper.HasMicroJoint(list))
                {
                    List<IDrawObject> source = list.Where((IDrawObject idrawObject_0) => idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.MicroJoint).ToList();
                    if (!source.Any((IDrawObject idrawObject_0) => !MicroJointHelper.IsMicroJointUsedForBevel(idrawObject_0)))
                    {
                        flag = false;
                    }
                }
                if (flag)
                {
                    num = list.IndexOf(list.Where((IDrawObject idrawObject_0) => LeadHelper.HasMicroJoint(idrawObject_0)).First());
                }
            }
            if (!flag2)
            {
                return flag2;
            }
            MicroJointHelper.smethod_3(closeShapeTool_0, wpfcamCanvas_0.ToolPath);
            UndoRedoMicroJoint iundoRedoBase_ = new(camshapeTool_0.UniqueID, closeShapeTool_0.Id, list, list_);
            CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(iundoRedoBase_);
            return flag2;
        }

    }
}
