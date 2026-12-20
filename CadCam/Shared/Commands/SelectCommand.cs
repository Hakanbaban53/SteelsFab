using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Avalonia.Input;
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.Canvases;
using SteelsCAM.DrawingGeometry;

namespace SteelsCAM.CadCam.Command
{
    public class SelectCommand : BaseCommand
    {
        private CommonCanvas wpfcommonCanvas_1;

        [CompilerGenerated]
        private List<IDrawObject> list_0;

        [CompilerGenerated]
        private ICommand icommand_0;

        public override CommonCanvas CurrentCanvas
        {
            get
            {
                return wpfcommonCanvas_1;
            }
            set
            {
                wpfcommonCanvas_1 = value;
                method_0();
            }
        }

        private List<IDrawObject> HitList
        {
            [CompilerGenerated]
            get
            {
                return list_0;
            }
            [CompilerGenerated]
            set
            {
                list_0 = value;
            }
        }

        public ICommand ParentCommand
        {
            [CompilerGenerated]
            get
            {
                return icommand_0;
            }
            [CompilerGenerated]
            set
            {
                icommand_0 = value;
            }
        }

        public SelectCommand()
        {
            CurrentOperationStatus = CommandEnums.CommandStatus.Select;
            CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Select;
            ParentCommand = null;
        }

        public SelectCommand(CommonCanvas wpfcommonCanvas_2)
        {
            CurrentOperationStatus = CommandEnums.CommandStatus.Select;
            CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Select;
        }

        public override void Execute()
        {
            if (CanExecute())
            {
                switch (CurrentOperationStatus)
                {
                    case CommandEnums.CommandStatus.SelectStart:
                        method_1();
                        break;
                    case CommandEnums.CommandStatus.SelectMove:
                        method_2();
                        break;
                    case CommandEnums.CommandStatus.SelectEnd:
                        method_3();
                        break;
                }
                ShowCommandStatus();
            }
        }

        public override void Execute(UnitPoint mousePoint)
        {
            if (CanExecute())
            {
                MousePoint = mousePoint;
                switch (CurrentOperationStatus)
                {
                    case CommandEnums.CommandStatus.SelectStart:
                        method_1();
                        break;
                    case CommandEnums.CommandStatus.SelectMove:
                        method_2();
                        break;
                    case CommandEnums.CommandStatus.SelectEnd:
                        method_3();
                        break;
                }
                ShowCommandStatus();
                CurrentCanvas.DoInvalidate();
            }
        }

        public override void Execute(UnitPoint mousePoint, CommandEnums.CommandSenderType commandSenderType)
        {
            if (CanExecute())
            {
                MousePoint = mousePoint;
                switch (commandSenderType)
                {
                    case CommandEnums.CommandSenderType.MouseDown:
                        method_1();
                        break;
                    case CommandEnums.CommandSenderType.MouseMove:
                        method_2();
                        break;
                    case CommandEnums.CommandSenderType.MouseUp:
                        method_3();
                        break;
                }
                ShowCommandStatus();
                CurrentCanvas.DoInvalidate();
            }
        }

        public override void Execute(UnitPoint mousePoint, List<IDrawObject> hitList, CommandEnums.CommandSenderType commandSenderType)
        {
            if (CanExecute())
            {
                MousePoint = mousePoint;
                HitList = hitList;
                switch (commandSenderType)
                {
                    case CommandEnums.CommandSenderType.MouseDown:
                        method_1();
                        break;
                    case CommandEnums.CommandSenderType.MouseMove:
                        method_2();
                        break;
                    case CommandEnums.CommandSenderType.MouseUp:
                        method_3();
                        break;
                }
                ShowCommandStatus();
                CurrentCanvas.DoInvalidate();
            }
        }

        public override void Cancel()
        {
            CurrentCanvas.DataModel.DeselectedAllShapes();
            CurrentCanvas.DoInvalidate();
        }

        public override void ShowCommandStatus()
        {
            string string_ = CurrentCanvas.GetStatusBarMessage("SELECTSHAPE");
            string empty;
            if (CurrentCanvas is CamCanvas)
            {
                empty = (!(CurrentCanvas as CamCanvas).IsBevelEdgeSelectionModeOn) ? CurrentCanvas.GetStatusBarMessage("SELECT_OBJECT_PRESS_CTRL_FOR_MULTI_SELECTION_OR_RIGHT_CLICK_FOR_EDGE_SELECTION_MODE") : CurrentCanvas.GetStatusBarMessage("SELECT_EDGE_PRESS_CTRL_FOR_MULTI_SELECTION_OR_RIGHT_CLICK_FOR_OBJECT_SELECTION_MODE");
            }
            else
            {
                empty = CurrentCanvas.GetStatusBarMessage("SELECT_OBJECT_PRESS_CTRL_FOR_MULTI_SELECTION");
                if (CurrentCanvas.DataModel.SelectedCount == 1)
                {
                    IDrawObject drawObject = CurrentCanvas.DataModel.SelectedObjects.First();
                    string_ = string.Empty;
                    empty = (drawObject.ObjectType != CommonEnums.eShape.PolyLine) ? drawObject.GetInfoAsString() : (drawObject as PolyLineTool).GetInfoAsString(bool_0: false);
                }
            }
            CurrentCanvas.SetStatusBarMessage(string_, empty);
        }

        private void method_0()
        {
            if (CurrentCanvas is CadCanvas)
            {
                CaptureSnapPoint = true;
            }
        }

        private void method_1()
        {
            bool flag = false;
            bool flag2 = false;
            if (CurrentCanvas is CamCanvas wPFCamCanvas)
            {
                flag2 = wPFCamCanvas.IsBevelEdgeSelectionModeOn;
            }
            if (!flag2)
            {
                if (CurrentCanvas is CadCanvas && CurrentCanvas.MCommandHelper.HandleMouseDown(MousePoint, ref flag) && CurrentCanvas.InputModifiers != KeyModifiers.Control)
                {
                    if (method_22(CurrentCanvas.DataModel.ObjectToEdit))
                    {
                        if (CurrentCanvas.SetDrawingInputControl != null && CurrentCanvas.GetDrawingInputControl != null)
                        {
                            CurrentCanvas.SetCommand(new EditDrawingNodesCommand());
                            CurrentCanvas.NewDrawingObject = CurrentCanvas.DataModel.ObjectToEdit;
                            CurrentCanvas.CurrentCommand.Execute();
                        }
                        else
                        {
                            CurrentCanvas.SetCommand(new EditNodeCommand());
                            CurrentCanvas.NewDrawingObject = CurrentCanvas.DataModel.ObjectToEdit;
                        }
                    }
                }
                else if (CurrentCanvas.SelectionRectangle == null)
                {
                    CurrentCanvas.SelectionRectangle = new SelectionRectangle(MousePoint);
                }
            }
            else if (CurrentCanvas.SelectionRectangle == null)
            {
                CurrentCanvas.SelectionRectangle = new SelectionRectangle(MousePoint);
            }
            CurrentOperationStatus = CommandEnums.CommandStatus.SelectMove;
        }

        private void method_2()
        {
            if (CurrentCanvas.SelectionRectangle != null)
            {
                CurrentCanvas.SelectionRectangle.SetMousePoint(new UnitPoint(MousePoint));
            }
        }

        private void method_3()
        {
            method_5();
            if (CurrentCanvas.DataModel.SelectedCount == 1)
            {
                ShowCommandStatus(CommandEnums.CommandStatusExtended.Select);
            }
            if (CurrentCanvas.DataModel.SelectedCount > 0 && CurrentCanvas is CamCanvas)
            {
                if (CurrentCanvas.InputModifiers != KeyModifiers.Control)
                {
                    if (method_14() && ParentCommand == null)
                    {
                        RectangleF rectangleF = CurrentCanvas.SelectionRectangle.ScreenRect();
                        if (rectangleF != RectangleF.Empty)
                        {
                            CurrentCanvas.DataModel.RemoveSelectedObjects();
                        }
                        else if (rectangleF == RectangleF.Empty && CurrentCanvas.InputModifiers != KeyModifiers.Control)
                        {
                            CurrentCanvas.SetCommand(new BevelCommand());
                            ShowCommandStatus(CommandEnums.CommandStatusExtended.Step1);
                            CurrentCanvas.CurrentCommand.Execute();
                        }
                    }
                    else if (ParentCommand != null && ParentCommand is DeleteBevelCommand)
                    {
                        CurrentCanvas.DoInvalidate();
                        ParentCommand.CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step2;
                        ParentCommand.Execute();
                    }
                    else
                    {
                        CurrentCanvas.SetCommand(new MoveCommand(CommonEnums.eCommandType.Move));
                    }
                }
                CurrentCanvas.SelectionRectangle = null;
            }
            else if (ParentCommand != null && ParentCommand is SetEdgeCutModeCommand && !(ParentCommand as SetEdgeCutModeCommand).SelectedEdges.IsNullOrEmpty())
            {
                ParentCommand.CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step2;
                ParentCommand.Execute();
            }
        }

        private void method_4()
        {
            _ = HitList;
            if (CurrentCanvas.SelectionRectangle != null)
            {
                CurrentCanvas.SelectionRectangle.ScreenRect();
                method_6();
            }
        }

        private void method_5()
        {
            if (method_14() && ParentCommand == null)
            {
                method_6();
            }
            else if (ParentCommand != null && ParentCommand is SetEdgeCutModeCommand)
            {
                if (CurrentCanvas.SelectionRectangle != null)
                {
                    RectangleF rectangleF = CurrentCanvas.SelectionRectangle.ScreenRect();
                    if (rectangleF != RectangleF.Empty)
                    {
                        List<IDrawObject> list = method_9();
                        if (!list.IsNullOrEmpty())
                        {
                            (ParentCommand as SetEdgeCutModeCommand).SelectedEdges = list;
                        }
                    }
                    else
                    {
                        (ParentCommand as SetEdgeCutModeCommand).Execute(MousePoint, CommandEnums.CommandSenderType.MouseDown);
                    }
                    CurrentCanvas.SelectionRectangle = null;
                }
            }
            else if (method_14() && ParentCommand is DeleteBevelCommand && CurrentCanvas.SelectionRectangle != null && CurrentCanvas.SelectionRectangle.ScreenRect() != RectangleF.Empty)
            {
                method_4();
            }
            else
            {
                if (HitList == null)
                {
                    return;
                }
                method_18();
                method_19();
                method_12(HitList.Distinct().ToList());
            }
            HitList = null;
        }

        private void method_6()
        {
            if (!(CurrentCanvas is CamCanvas wPFCamCanvas) || CurrentCanvas.SelectionRectangle == null || !wPFCamCanvas.IsBevelEdgeSelectionModeOn)
            {
                return;
            }
            List<IDrawObject> list_ = null;
            if (CurrentCanvas.SelectionRectangle == null)
            {
                return;
            }
            RectangleF empty = CurrentCanvas.SelectionRectangle.ScreenRect();
            if (empty != RectangleF.Empty)
            {
                if (!HitList.IsNullOrEmpty())
                {
                    CommonEnums.SelectionRectangleType type = CurrentCanvas.SelectionRectangle.Type;
                    List<CAMShapeTool> list = HitList.OfType<CAMShapeTool>().ToList();
                    list_ = (type != CommonEnums.SelectionRectangleType.LeftToRight) ? CuttingOrderHelper.smethod_2(CommonEnums.CuttingStrategy.Strategy2, CommonEnums.AxisDirection.Negetive, CommonEnums.AxisDirection.Positive, list).OfType<IDrawObject>().ToList() : CuttingOrderHelper.smethod_2(CommonEnums.CuttingStrategy.Strategy2, CommonEnums.AxisDirection.Positive, CommonEnums.AxisDirection.Positive, list).OfType<IDrawObject>().ToList();
                    empty = CurrentCanvas.SelectionRectangle.ScreenRect();
                }
                else
                {
                    method_8(ref list_, ref empty);
                }
                if (!list_.IsNullOrEmpty())
                {
                    foreach (IDrawObject item in list_)
                    {
                        CAMShapeTool cAMShapeTool = item as CAMShapeTool;
                        if (!string.IsNullOrEmpty(wPFCamCanvas.CurrentBevelCamShapeId) && wPFCamCanvas.CurrentBevelCamShapeId != cAMShapeTool.UniqueID)
                        {
                            continue;
                        }
                        method_7(cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.ToList(), empty);
                        foreach (CloseShapeTool closedShapeInnerObject in cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects)
                        {
                            List<IDrawObject> list_2 = closedShapeInnerObject.CloseShapeParam.DrawingObjects.ToList();
                            method_7(list_2, empty);
                        }
                        if (CurrentCanvas.DataModel.SelectedCount > 0 && wPFCamCanvas.CurrentBevelCamShapeId != cAMShapeTool.UniqueID)
                        {
                            IDrawObject idrawObject_ = CurrentCanvas.DataModel.SelectedObjects.First();
                            UnitPoint midPoint = ShapeHelper.GetMidPoint(idrawObject_);
                            ShapeFinder.Class2133 @class = ShapeFinder.smethod_9(CurrentCanvas as CamCanvas, midPoint, bool_0: false);
                            if (@class != null)
                            {
                                wPFCamCanvas.CurrentBevelCamShapeId = @class.CAMShapeTool_0.UniqueID;
                            }
                        }
                    }
                    if (CurrentCanvas.DataModel.SelectedCount == 0)
                    {
                        wPFCamCanvas.CurrentBevelCamShapeId = string.Empty;
                    }
                }
                else if (empty != RectangleF.Empty)
                {
                    CurrentCanvas.DataModel.RemoveSelectedObjects();
                    wPFCamCanvas.CurrentBevelCamShapeId = string.Empty;
                }
            }
            if (empty == RectangleF.Empty)
            {
                if (HitList.IsNullOrEmpty())
                {
                    ShapeFinder.Class2133 class2 = ShapeFinder.smethod_9(CurrentCanvas as CamCanvas, MousePoint, bool_0: false);
                    if (class2 == null)
                    {
                        return;
                    }
                    HitList = new List<IDrawObject> { class2.CAMShapeTool_0 };
                }
                CAMShapeTool camshapeTool_ = HitList.First() as CAMShapeTool;
                method_15(camshapeTool_);
            }
            if (CurrentCanvas.DataModel.SelectedCount == 0)
            {
                CurrentCanvas.SelectionRectangle = null;
            }
            HitList = null;
        }

        private void method_7(List<IDrawObject> list_1, RectangleF rectangleF_0)
        {
            for (int i = 0; i < list_1.Count; i++)
            {
                IDrawObject drawObject = list_1[i];
                if (!method_17(drawObject) || !drawObject.GetBoundingRect().IntersectsWith(rectangleF_0))
                {
                    continue;
                }
                Envelope envelope = new(rectangleF_0.X, rectangleF_0.Y, rectangleF_0.Right, rectangleF_0.Bottom);
                Envelope envelope2 = drawObject.GetEnvelope();
                if (RTreeExternalSearchMethods.IsDrawObjectIntersectsWithEnvelopeForSelection(drawObject, envelope, bool_0: true) || envelope.method_1(envelope2))
                {
                    if (!((DataModel)CurrentCanvas.DataModel).IsObjectSelected(drawObject))
                    {
                        CurrentCanvas.DataModel.AddObjectToSelectedList(drawObject);
                    }
                    else
                    {
                        CurrentCanvas.DataModel.RemoveFromSelectedObjectList(drawObject);
                    }
                    CurrentCanvas.DoInvalidate();
                }
            }
        }

        private void method_8(ref List<IDrawObject> list_1, ref RectangleF rectangleF_0)
        {
            if (CurrentCanvas.SelectionRectangle != null)
            {
                rectangleF_0 = CurrentCanvas.SelectionRectangle.ScreenRect();
                CommonEnums.SelectionRectangleType type = CurrentCanvas.SelectionRectangle.Type;
                list_1 = CurrentCanvas.DataModel.GetHitObjects(rectangleF_0, CommonEnums.SelectionRectangleType.RightToLeft, isSearchInnerEdgeInRange: true).ToList();
                List<CAMShapeTool> list = list_1.OfType<CAMShapeTool>().ToList();
                if (type == CommonEnums.SelectionRectangleType.LeftToRight)
                {
                    list_1 = CuttingOrderHelper.smethod_2(CommonEnums.CuttingStrategy.Strategy2, CommonEnums.AxisDirection.Positive, CommonEnums.AxisDirection.Positive, list).OfType<IDrawObject>().ToList();
                }
                else
                {
                    list_1 = CuttingOrderHelper.smethod_2(CommonEnums.CuttingStrategy.Strategy2, CommonEnums.AxisDirection.Negetive, CommonEnums.AxisDirection.Positive, list).OfType<IDrawObject>().ToList();
                }
            }
        }

        private List<IDrawObject> method_9()
        {
            if (CurrentCanvas is CamCanvas wPFCamCanvas && CurrentCanvas.SelectionRectangle != null)
            {
                List<IDrawObject> list_ = null;
                RectangleF rectangleF_ = RectangleF.Empty;
                List<IDrawObject> list_2 = new();
                if (!HitList.IsNullOrEmpty())
                {
                    if (CurrentCanvas.SelectionRectangle == null)
                    {
                        return null;
                    }
                    _ = CurrentCanvas.SelectionRectangle.Type;
                    rectangleF_ = CurrentCanvas.SelectionRectangle.ScreenRect();
                    list_ = HitList;
                }
                else
                {
                    method_10(ref list_, ref rectangleF_);
                }
                if (!list_.IsNullOrEmpty())
                {
                    foreach (IDrawObject item in list_)
                    {
                        CAMShapeTool cAMShapeTool = item as CAMShapeTool;
                        PartSelectionHelper.HandleRectangleSelectionWithEdges(cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.ToList(), rectangleF_, ref list_2);
                        foreach (CloseShapeTool closedShapeInnerObject in cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects)
                        {
                            List<IDrawObject> list = closedShapeInnerObject.CloseShapeParam.DrawingObjects.ToList();
                            PartSelectionHelper.HandleRectangleSelectionWithEdges(list, rectangleF_, ref list_2);
                        }
                        if (CurrentCanvas.DataModel.SelectedCount > 0 && wPFCamCanvas.CurrentBevelCamShapeId != cAMShapeTool.UniqueID)
                        {
                            IDrawObject idrawObject_ = CurrentCanvas.DataModel.SelectedObjects.First();
                            UnitPoint midPoint = ShapeHelper.GetMidPoint(idrawObject_);
                            ShapeFinder.Class2133 @class = ShapeFinder.smethod_9(CurrentCanvas as CamCanvas, midPoint, bool_0: false);
                            if (@class != null)
                            {
                                wPFCamCanvas.CurrentBevelCamShapeId = @class.CAMShapeTool_0.UniqueID;
                            }
                        }
                    }
                    if (CurrentCanvas.DataModel.SelectedCount == 0)
                    {
                        wPFCamCanvas.CurrentBevelCamShapeId = string.Empty;
                    }
                }
                HitList = null;
                return list_2;
            }
            return null;
        }

        private void method_10(ref List<IDrawObject> list_1, ref RectangleF rectangleF_0)
        {
            if (CurrentCanvas.SelectionRectangle != null)
            {
                rectangleF_0 = CurrentCanvas.SelectionRectangle.ScreenRect();
                _ = CurrentCanvas.SelectionRectangle.Type;
                CurrentCanvas.SelectionRectangle = null;
                list_1 = CurrentCanvas.DataModel.GetHitObjects(rectangleF_0, CommonEnums.SelectionRectangleType.RightToLeft, isSearchInnerEdgeInRange: true).ToList();
            }
        }

        private void method_12(ICollection<IDrawObject> icollection_0)
        {
            bool flag = CurrentCanvas.InputModifiers == KeyModifiers.Shift;
            bool flag2 = CurrentCanvas.InputModifiers == KeyModifiers.Control;
            int num = 0;
            if (icollection_0 != null)
            {
                num = icollection_0.Count;
            }
            bool flag3 = CurrentCanvas.DataModel.SelectedObjects.Any();
            if (flag2 && num > 0)
            {
                DataModel dataModel = CurrentCanvas.DataModel as DataModel;
                foreach (IDrawObject item in icollection_0)
                {
                    if (dataModel.IsObjectSelected(item))
                    {
                        dataModel.RemoveFromSelectedObjectList(item);
                    }
                    else
                    {
                        dataModel.AddObjectToSelectedList(item);
                    }
                }
            }
            if (flag && num > 0)
            {
                foreach (IDrawObject item2 in icollection_0)
                {
                    CurrentCanvas.DataModel.AddObjectToSelectedList(item2);
                }
            }
            if (!flag && !flag2 && num == 1 && CurrentCanvas.DataModel.SelectedCount == 1 &&
                icollection_0.First() == CurrentCanvas.DataModel.SelectedObjects.First())
            {
                CurrentCanvas.DataModel.RemoveSelectedObjects();
                return;
            }
            if (!flag && !flag2 && num > 0)
            {
                CurrentCanvas.DataModel.RemoveSelectedObjects();
                foreach (IDrawObject item3 in icollection_0)
                {
                    CurrentCanvas.DataModel.AddObjectToSelectedList(item3);
                }
            }
            if (!flag && !flag2 && num == 0 && flag3)
            {
                CurrentCanvas.DataModel.RemoveSelectedObjects();
            }
        }

        private bool method_14()
        {
            if (!(CurrentCanvas is CamCanvas wPFCamCanvas))
            {
                return false;
            }
            if (!wPFCamCanvas.IsBevelEdgeSelectionModeOn)
            {
                return false;
            }
            return true;
        }

        private void method_15(CAMShapeTool camshapeTool_0)
        {
            IDrawObject drawObject = method_16(camshapeTool_0, MousePoint);
            if (drawObject != null)
            {
                if (((DataModel)CurrentCanvas.DataModel).IsObjectSelected(drawObject))
                {
                    CurrentCanvas.DataModel.RemoveFromSelectedObjectList(drawObject);
                }
                else
                {
                    CurrentCanvas.DataModel.AddObjectToSelectedList(drawObject);
                }
                CurrentCanvas.DoInvalidate();
            }
        }

        private IDrawObject method_16(CAMShapeTool camshapeTool_0, UnitPoint unitPoint_1)
        {
            CamCanvas wPFCamCanvas = CurrentCanvas as CamCanvas;
            if (!wPFCamCanvas.IsBevelEdgeSelectionModeOn)
            {
                return camshapeTool_0;
            }
            if (!string.IsNullOrEmpty(wPFCamCanvas.CurrentBevelCamShapeId) && CurrentCanvas.DataModel.SelectedCount > 0 && camshapeTool_0.UniqueID != wPFCamCanvas.CurrentBevelCamShapeId)
            {
                return null;
            }
            wPFCamCanvas.CurrentBevelCamShapeId = camshapeTool_0.UniqueID;
            foreach (IDrawObject drawingObject in camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects)
            {
                if (method_17(drawingObject) && drawingObject.PointInObject(wPFCamCanvas, unitPoint_1))
                {
                    return drawingObject;
                }
            }
            foreach (CloseShapeTool closedShapeInnerObject in camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects)
            {
                foreach (IDrawObject drawingObject2 in closedShapeInnerObject.CloseShapeParam.DrawingObjects)
                {
                    if (method_17(drawingObject2) && drawingObject2.PointInObject(wPFCamCanvas, unitPoint_1))
                    {
                        return drawingObject2;
                    }
                }
            }
            return null;
        }

        private bool method_17(IDrawObject idrawObject_0)
        {
            if (idrawObject_0.OperationMode.Mode != CommonEnums.eOperationMode.Loop && (!LeadHelper.HasMicroJoint(idrawObject_0) || LeadHelper.IsBevelMicroJoint(idrawObject_0)))
            {
                return true;
            }
            return false;
        }

        private void method_18()
        {
            if (CurrentCanvas == null || !(CurrentCanvas is CadCanvas))
            {
                return;
            }
            CAMShapeTool cAMShapeTool = method_21();
            if (cAMShapeTool != null)
            {
                ZoomWindowCommand zoomWindowCommand = new();
                zoomWindowCommand.CurrentCanvas = CurrentCanvas;
                ZoomWindowCommand zoomWindowCommand2 = zoomWindowCommand;
                if (zoomWindowCommand2 != null)
                {
                    RectangleF boundingBox = cAMShapeTool.BoundingBox;
                    boundingBox.Inflate(boundingBox.Width * 2.0, boundingBox.Height * 2.0);
                    zoomWindowCommand2.ZoomParticularBoundingArea(boundingBox);
                }
            }
        }

        private void method_19()
        {
            if (CurrentCanvas == null || !(CurrentCanvas is CadCanvas))
            {
                return;
            }
            ContourErrorTool errorToolV = method_20();
            if (errorToolV != null)
            {
                ZoomWindowCommand zoomWindowCommand = new();
                zoomWindowCommand.CurrentCanvas = CurrentCanvas;
                ZoomWindowCommand zoomWindowCommand2 = zoomWindowCommand;
                if (zoomWindowCommand2 != null)
                {
                    RectangleF boundingRect = errorToolV.GetBoundingRect();
                    boundingRect.Inflate(boundingRect.Width * 2.0, boundingRect.Height * 2.0);
                    zoomWindowCommand2.ZoomParticularBoundingArea(boundingRect);
                }
            }
        }

        private ContourErrorTool method_20()
        {
            List<ContourErrorTool> list = CurrentCanvas.DataModel.BackgroundLayer.Objects.OfType<ContourErrorTool>().ToList();
            if (list.IsNullOrEmpty())
            {
                return null;
            }
            int num = 0;
            ContourErrorTool errorToolV;
            while (true)
            {
                if (num < list.Count)
                {
                    errorToolV = list[num];
                    if (errorToolV?.ErrorParameter.OverlayGeometry?.FillContains(CanvasContour.ToContourPoint(MousePoint)) == true)
                    {
                        break;
                    }
                    num++;
                    continue;
                }
                return null;
            }
            return errorToolV;
        }

        private CAMShapeTool method_21()
        {
            List<ErrorTool> list = CurrentCanvas.DataModel.BackgroundLayer.Objects.OfType<ErrorTool>().ToList();
            if (list.IsNullOrEmpty())
            {
                return null;
            }
            for (int i = 0; i < list.Count; i++)
            {
                ErrorTool errorTool = list[i];
                if (errorTool == null || errorTool.ErrorParam.ShapesToDrawError.IsNullOrEmpty())
                {
                    continue;
                }
                List<CAMShapeTool> list2 = errorTool.ErrorParam.ShapesToDrawError.OfType<CAMShapeTool>().ToList();
                if (list2.IsNullOrEmpty())
                {
                    continue;
                }
                for (int j = 0; j < list2.Count; j++)
                {
                    CAMShapeTool cAMShapeTool = list2[j];
                    if (cAMShapeTool != null && cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.IsPointInsideContour(MousePoint))
                    {
                        return cAMShapeTool;
                    }
                }
            }
            return null;
        }

        private bool method_22(IDrawObject idrawObject_0)
        {
            if (idrawObject_0 == null)
            {
                return false;
            }
            if (idrawObject_0.ObjectType == CommonEnums.eShape.Dimension)
            {
                return false;
            }
            return true;
        }
    }
}
