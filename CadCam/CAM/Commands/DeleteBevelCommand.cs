using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.UndoRedo;
using SteelsCAM.CadCam.Canvases;
using SteelsCAM.CadCam.DrawingDialogs;
using MessageBoxIcon = SteelsCAM.CadCam.CommonEnums.MessageBoxIcon;

namespace SteelsCAM.CadCam.Command
{
    public class DeleteBevelCommand : BaseCommand
    {
        [CompilerGenerated]
        private static class Class1045
        {
            public static CallSite<Action<CallSite, Dictionary<CloseShapeTool, Dictionary<int, IDrawObject>>, CloseShapeTool, object>> callSite_0;

            public static CallSite<Action<CallSite, Dictionary<CloseShapeTool, Dictionary<IDrawObject, UnitPoint>>, CloseShapeTool, object>> callSite_1;
        }

        private int int_0;

        private int int_1 = -1;

        private string string_0 = string.Empty;

        [CompilerGenerated]
        private Dictionary<CloseShapeTool, Dictionary<int, IDrawObject>> dictionary_0;

        [CompilerGenerated]
        private Dictionary<CloseShapeTool, Dictionary<IDrawObject, UnitPoint>> dictionary_1;

        public Dictionary<CloseShapeTool, Dictionary<int, IDrawObject>> CloseShapeBevelShapeIndexMapping
        {
            [CompilerGenerated]
            get
            {
                return dictionary_0;
            }
            [CompilerGenerated]
            set
            {
                dictionary_0 = value;
            }
        }

        public Dictionary<CloseShapeTool, Dictionary<IDrawObject, UnitPoint>> InnerCloseShapeBevelShapeIndexMapping
        {
            [CompilerGenerated]
            get
            {
                return dictionary_1;
            }
            [CompilerGenerated]
            set
            {
                dictionary_1 = value;
            }
        }

        public DeleteBevelCommand()
        {
            CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
        }

        public override async void Execute()
        {
            if (!CanExecute())
            {
                return;
            }
            CamCanvas camCanvas = CurrentCanvas as CamCanvas;
            bool flag = false;
            CAMShapeTool camshapeTool_0 = null;
            List<string> list_0 = new();
            switch (CurrentCommandStatusExtended)
            {
                case CommandEnums.CommandStatusExtended.Step1:
                    if (CurrentCanvas.DataModel.SelectedCount == 0)
                    {
                        method_10(camCanvas, bool_3: true);
                        camCanvas.IsBevelEdgeSelectionModeOn = true;
                        return;
                    }
                    if (camCanvas.DataModel.SelectedCount > 1)
                    {
                        camCanvas.IsBevelEdgeSelectionModeOn = false;
                        method_10(camCanvas, bool_3: false);
                        return;
                    }
                    if (camCanvas.DataModel.SelectedObjects.First() is CAMShapeTool)
                    {
                        flag = false;
                    }
                    break;
                case CommandEnums.CommandStatusExtended.Step2:
                    {
                        CAMShapeTool cAMShapeTool = camCanvas.DataModel.SelectedObjects.OfType<CAMShapeTool>().FirstOrDefault();
                        if (cAMShapeTool == null && camCanvas.DataModel.SelectedObjects.Count() > 0)
                        {
                            flag = true;
                            break;
                        }
                        flag = false;
                        camshapeTool_0 = cAMShapeTool;
                        break;
                    }
            }
            bool isBevelEdgeSelectionModeOn = camCanvas.IsBevelEdgeSelectionModeOn;
            if (flag)
            {
                if (!method_26(camCanvas.DataModel.SelectedObjects.ToList()))
                {
                    method_29();
                    await CurrentCanvas.ShowCommandMessage(CurrentCanvas.GetUIMessage("BEVEL_IS_REQUIRE_TO_PERFORM_DELETE_BEVEL"), CurrentCanvas.GetUIMessage("BEVEL"), MessageBoxIcon.Information);
                    return;
                }
                camshapeTool_0 = (from cAMShapeTool2 in camCanvas.DataModel.ActiveDrawingObjects.OfType<CAMShapeTool>()
                                  where cAMShapeTool2.UniqueID == camCanvas.CurrentBevelCamShapeId
                                  select cAMShapeTool2).FirstOrDefault();
                camCanvas.DataModel.SelectedObjects.ToList().ForEach((IDrawObject idrawObject_0) =>
                {
                    list_0.Add(idrawObject_0.Id);
                });
                int_0 = 0;
            }
            else
            {
                camshapeTool_0 = camCanvas.DataModel.SelectedObjects.First() as CAMShapeTool;
                if (!BevelShapeHelper.HasAnyBevelCloseShape(camshapeTool_0))
                {
                    method_29();
                    await CurrentCanvas.ShowCommandMessage(CurrentCanvas.GetUIMessage("BEVEL_IS_REQUIRE_TO_PERFORM_DELETE_BEVEL"), CurrentCanvas.GetUIMessage("BEVEL"), MessageBoxIcon.Information);
                    return;
                }
                int_0 = 2;
            }
            if (camshapeTool_0 == null)
            {
                method_10(camCanvas, isBevelEdgeSelectionModeOn);
                return;
            }
            string_0 = camshapeTool_0.UniqueID;
            DeleteBevelInput form = new(int_1);
            await camCanvas.EditBevelRemoval(form);
            if (form.Result == CommonEnums.ApplyOperationMode.Cancel)
            {
                method_10(camCanvas, isBevelEdgeSelectionModeOn);
                camCanvas.IsBevelEdgeSelectionModeOn = isBevelEdgeSelectionModeOn;
                return;
            }
            int_1 = form.RemovalType;
            CurrentCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            switch (int_0)
            {
                case 0:
                    method_14(form.Result, camshapeTool_0, list_0, int_1, camCanvas);
                    break;
                case 2:
                    switch (form.Result)
                    {
                        case CommonEnums.ApplyOperationMode.OnlyCurrentPart:
                            if (method_11(camCanvas, camshapeTool_0, int_1))
                            {
                                method_13(camshapeTool_0);
                            }
                            break;
                        case CommonEnums.ApplyOperationMode.SamePositionParts:
                            if (method_11(camCanvas, camshapeTool_0, int_1))
                            {
                                method_13(camshapeTool_0);
                                List<CAMShapeTool> list_2 = (from cAMShapeTool2 in CurrentCanvas.DataModel.ActiveDrawingObjects.OfType<CAMShapeTool>()
                                                             where cAMShapeTool2.UniqueID != camshapeTool_0.UniqueID
                                                             select cAMShapeTool2).ToList();
                                method_12(list_2, camshapeTool_0, bool_3: true, int_1, camCanvas);
                            }
                            break;
                        case CommonEnums.ApplyOperationMode.AllIdenticalParts:
                            if (method_11(camCanvas, camshapeTool_0, int_1))
                            {
                                method_13(camshapeTool_0);
                                List<CAMShapeTool> list_1 = (from cAMShapeTool2 in CurrentCanvas.DataModel.ActiveDrawingObjects.OfType<CAMShapeTool>()
                                                             where cAMShapeTool2.UniqueID != camshapeTool_0.UniqueID
                                                             select cAMShapeTool2).ToList();
                                method_12(list_1, camshapeTool_0, bool_3: false, int_1, camCanvas);
                            }
                            break;
                    }
                    break;
            }
            CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
            CurrentCanvas.DataModel.RemoveSelectedObjects();
            method_10(camCanvas, bool_3: false);
            CurrentCanvas.DoInvalidate();
        }

        private void method_0(CAMShapeTool camshapeTool_0, bool bool_3 = true)
        {
            if (camshapeTool_0 == null)
            {
                return;
            }
            if (BevelShapeHelper.HasBevelCloseShape(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer, BevelCuttingType.Top))
            {
                method_3(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer, int_1, camshapeTool_0.UniqueID, bool_3);
                BevelOffset.CurrentCanvas = CurrentCanvas;
                BevelOffset.smethod_0(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer, bool_3: false, camshapeTool_0.UniqueID, bool_4: true);
                camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.SetTopBevelCloseShape();
            }
            foreach (CloseShapeTool closedShapeInnerObject in camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects)
            {
                if (BevelShapeHelper.HasBevelCloseShape(closedShapeInnerObject, BevelCuttingType.Top))
                {
                    method_3(closedShapeInnerObject, int_1, camshapeTool_0.UniqueID, bool_3);
                    BevelOffset.CurrentCanvas = CurrentCanvas;
                    BevelOffset.smethod_0(closedShapeInnerObject, bool_3: false, camshapeTool_0.UniqueID, bool_4: true);
                    closedShapeInnerObject.SetTopBevelCloseShape();
                }
            }
        }

        private void method_1(CAMShapeTool camshapeTool_0)
        {
            if (camshapeTool_0 == null)
            {
                return;
            }
            if (BevelShapeHelper.HasBevelCloseShape(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer, BevelCuttingType.Bottom))
            {
                method_3(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer, int_1, camshapeTool_0.UniqueID);
                BevelOffset.CurrentCanvas = CurrentCanvas;
                BevelOffset.smethod_0(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer, bool_3: false, camshapeTool_0.UniqueID, bool_4: true);
                camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.SetBottomBevelCloseShape();
            }
            foreach (CloseShapeTool closedShapeInnerObject in camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects)
            {
                if (BevelShapeHelper.HasBevelCloseShape(closedShapeInnerObject, BevelCuttingType.Bottom))
                {
                    method_3(closedShapeInnerObject, int_1, camshapeTool_0.UniqueID);
                    BevelOffset.CurrentCanvas = CurrentCanvas;
                    BevelOffset.smethod_0(closedShapeInnerObject, bool_3: false, camshapeTool_0.UniqueID, bool_4: true);
                    closedShapeInnerObject.SetBottomBevelCloseShape();
                }
            }
        }

        public void DeleteBothBevelForBevelCommand(CAMShapeTool camshapeTool_0)
        {
            int_1 = 3;
            int_0 = 2;
            method_0(camshapeTool_0, bool_3: false);
            method_1(camshapeTool_0);
            method_13(camshapeTool_0);
        }

        private bool method_2(CloseShapeTool closeShapeTool_0, int int_2)
        {
            switch (int_2)
            {
                case 0:
                    return BevelShapeHelper.HasBevelCloseShape(closeShapeTool_0, BevelCuttingType.Top);
                default:
                    return false;
                case 2:
                    return BevelShapeHelper.HasBevelCloseShape(closeShapeTool_0, BevelCuttingType.Bottom);
                case 3:
                    if (BevelShapeHelper.HasBevelCloseShape(closeShapeTool_0, BevelCuttingType.Top))
                    {
                        return true;
                    }
                    return BevelShapeHelper.HasBevelCloseShape(closeShapeTool_0, BevelCuttingType.Bottom);
            }
        }

        private void method_3(CloseShapeTool closeShapeTool_0, int int_2, string string_1, bool bool_3 = true)
        {
            if (bool_3)
            {
                CloseShapeTool closeShapeTool = ShapeHelper.CloneCloseShapeWithSameId(closeShapeTool_0, bool_0: true);
                List<IDrawObject> drawingObjects = closeShapeTool.CloseShapeParam.DrawingObjects;
                CloseShapeTool topBevelCloseShape = closeShapeTool.TopBevelCloseShape;
                CloseShapeTool bottomBevelCloseShape = closeShapeTool.BottomBevelCloseShape;
                CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoBevelOffsetExtended(string_1, closeShapeTool_0.Id, topBevelCloseShape, bottomBevelCloseShape, drawingObjects));
            }
            foreach (IDrawObject drawingObject in closeShapeTool_0.CloseShapeParam.DrawingObjects)
            {
                method_4(drawingObject, closeShapeTool_0, int_2, string_1);
            }
        }

        private void method_4(IDrawObject idrawObject_0, CloseShapeTool closeShapeTool_0, int int_2, string string_1, bool bool_3 = false)
        {
            if (bool_3)
            {
                CloseShapeTool closeShapeTool = ShapeHelper.CloneCloseShapeWithSameId(closeShapeTool_0, bool_0: true);
                List<IDrawObject> drawingObjects = closeShapeTool.CloseShapeParam.DrawingObjects;
                CloseShapeTool topBevelCloseShape = closeShapeTool.TopBevelCloseShape;
                CloseShapeTool bottomBevelCloseShape = closeShapeTool.BottomBevelCloseShape;
                CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoBevelOffsetExtended(string_1, closeShapeTool_0.Id, topBevelCloseShape, bottomBevelCloseShape, drawingObjects));
            }
            if (idrawObject_0.ShapeParam.Bevel == null)
            {
                return;
            }
            switch (int_2)
            {
                case 0:
                    {
                        idrawObject_0.ShapeParam.Bevel.SideHeight += idrawObject_0.ShapeParam.Bevel.TopHeight;
                        bool flag2 = idrawObject_0.ShapeParam.Bevel.TopAngle > 0.0 && idrawObject_0.ShapeParam.Bevel.TopHeight > 0.0;
                        idrawObject_0.ShapeParam.Bevel.OffsetTopBevel = true;
                        idrawObject_0.ShapeParam.Bevel.TopAngle = 0.0;
                        idrawObject_0.ShapeParam.Bevel.TopHeight = 0.0;
                        idrawObject_0.BevelObjects.TopBevelObject = null;
                        idrawObject_0.BevelObjects.TopBevelAttachedObjects = null;
                        if (idrawObject_0.ShapeParam.Bevel.BottomAngle != 0.0 && idrawObject_0.ShapeParam.Bevel.BottomHeight != 0.0)
                        {
                            if (flag2)
                            {
                                idrawObject_0.ShapeParam.Bevel.OffsetBottomBevel = true;
                            }
                        }
                        else
                        {
                            idrawObject_0.BevelObjects.BottomBevelObject = null;
                            idrawObject_0.BevelObjects.BottomBevelAttachedObjects = null;
                            idrawObject_0.BevelOperationMode = CommonEnums.BevelOperationMode.Normal;
                        }
                        break;
                    }
                case 1:
                    idrawObject_0.ShapeParam.Bevel.SideHeight = 0.0;
                    break;
                case 2:
                    {
                        idrawObject_0.ShapeParam.Bevel.SideHeight += idrawObject_0.ShapeParam.Bevel.BottomHeight;
                        bool flag = idrawObject_0.ShapeParam.Bevel.BottomAngle > 0.0 && idrawObject_0.ShapeParam.Bevel.BottomHeight > 0.0;
                        idrawObject_0.ShapeParam.Bevel.OffsetBottomBevel = true;
                        idrawObject_0.ShapeParam.Bevel.BottomAngle = 0.0;
                        idrawObject_0.ShapeParam.Bevel.BottomHeight = 0.0;
                        idrawObject_0.BevelObjects.BottomBevelObject = null;
                        idrawObject_0.BevelObjects.BottomBevelAttachedObjects = null;
                        if (idrawObject_0.ShapeParam.Bevel.TopAngle != 0.0 && idrawObject_0.ShapeParam.Bevel.TopHeight != 0.0)
                        {
                            if (flag)
                            {
                                idrawObject_0.ShapeParam.Bevel.OffsetTopBevel = true;
                            }
                        }
                        else
                        {
                            idrawObject_0.BevelObjects.TopBevelObject = null;
                            idrawObject_0.BevelObjects.TopBevelAttachedObjects = null;
                            idrawObject_0.BevelOperationMode = CommonEnums.BevelOperationMode.Normal;
                        }
                        break;
                    }
                case 3:
                    idrawObject_0.ShapeParam.Bevel.SideHeight += idrawObject_0.ShapeParam.Bevel.TopHeight;
                    idrawObject_0.ShapeParam.Bevel.SideHeight += idrawObject_0.ShapeParam.Bevel.BottomHeight;
                    idrawObject_0.ShapeParam.Bevel.TopAngle = 0.0;
                    idrawObject_0.ShapeParam.Bevel.TopHeight = 0.0;
                    idrawObject_0.ShapeParam.Bevel.BottomAngle = 0.0;
                    idrawObject_0.ShapeParam.Bevel.BottomHeight = 0.0;
                    idrawObject_0.BevelObjects.TopBevelObject = null;
                    idrawObject_0.BevelObjects.TopBevelAttachedObjects = null;
                    idrawObject_0.BevelObjects.BottomBevelObject = null;
                    idrawObject_0.BevelObjects.BottomBevelAttachedObjects = null;
                    idrawObject_0.BevelOperationMode = CommonEnums.BevelOperationMode.Normal;
                    break;
            }
            if (int_0 == 0)
            {
                idrawObject_0.ShapeParam.Bevel.AppliedOn = 0;
            }
            method_5(idrawObject_0, closeShapeTool_0, int_2);
        }

        private void method_5(IDrawObject idrawObject_0, CloseShapeTool closeShapeTool_0, int int_2)
        {
            if (idrawObject_0.ShapeParam.IsGenerated)
            {
                return;
            }
            List<IDrawObject> list = closeShapeTool_0.CloseShapeParam.DrawingObjects.Where((IDrawObject drawObject) => drawObject.ShapeParam.IsGeneratedObject()).ToList();
            if (list.IsNullOrEmpty())
            {
                list = closeShapeTool_0.CloseShapeParam.DrawingObjects.Where((IDrawObject drawObject) => drawObject.ShapeParam.IsReplacementObject).ToList();
                if (list.IsNullOrEmpty())
                {
                    return;
                }
            }
            UnitPoint startPoint = ShapeHelper.GetStartPoint(idrawObject_0);
            UnitPoint endPoint = ShapeHelper.GetEndPoint(idrawObject_0);
            List<IDrawObject> list2 = new();
            List<IDrawObject> list3 = new();
            foreach (IDrawObject item in list)
            {
                if (item.ShapeParam.Bevel == null)
                {
                    continue;
                }
                UnitPoint startPoint2 = ShapeHelper.GetStartPoint(item);
                UnitPoint endPoint2 = ShapeHelper.GetEndPoint(item);
                if (!startPoint.IsConnected(startPoint2, CommonConstants.ConnectionTolerance) && !startPoint.IsConnected(endPoint2, CommonConstants.ConnectionTolerance) && !endPoint.IsConnected(startPoint2, CommonConstants.ConnectionTolerance) && !endPoint.IsConnected(endPoint2, CommonConstants.ConnectionTolerance))
                {
                    continue;
                }
                item.ShapeParam.Bevel = idrawObject_0.ShapeParam.Bevel;
                if (idrawObject_0.BevelObjects == null)
                {
                    continue;
                }
                switch (int_2)
                {
                    case 0:
                        if (idrawObject_0.BevelObjects.TopBevelObject == null && item.BevelObjects.TopBevelObject != null)
                        {
                            list2.Add(ShapeHelper.CloneDrawingObjectWithSameId(item.BevelObjects.TopBevelObject));
                        }
                        if (idrawObject_0.BevelObjects.TopBevelAttachedObjects == null && item.BevelObjects.TopBevelAttachedObjects != null)
                        {
                            list2.AddRange(item.BevelObjects.TopBevelAttachedObjects.CloneWithSameId());
                        }
                        if (idrawObject_0.BevelObjects.TopBevelObject == null)
                        {
                            item.BevelObjects.TopBevelObject = null;
                        }
                        if (idrawObject_0.BevelObjects.TopBevelAttachedObjects == null)
                        {
                            item.BevelObjects.TopBevelAttachedObjects = null;
                        }
                        break;
                    case 2:
                        if (idrawObject_0.BevelObjects.BottomBevelObject == null && item.BevelObjects.BottomBevelObject != null)
                        {
                            list3.Add(ShapeHelper.CloneDrawingObjectWithSameId(item.BevelObjects.BottomBevelObject));
                        }
                        if (idrawObject_0.BevelObjects.BottomBevelAttachedObjects == null && item.BevelObjects.BottomBevelAttachedObjects != null)
                        {
                            list3.AddRange(item.BevelObjects.BottomBevelAttachedObjects.CloneWithSameId());
                        }
                        if (idrawObject_0.BevelObjects.BottomBevelObject == null)
                        {
                            item.BevelObjects.BottomBevelObject = null;
                        }
                        if (idrawObject_0.BevelObjects.BottomBevelAttachedObjects == null)
                        {
                            item.BevelObjects.BottomBevelAttachedObjects = null;
                        }
                        break;
                    case 3:
                        if (idrawObject_0.BevelObjects.TopBevelObject == null && item.BevelObjects.TopBevelObject != null)
                        {
                            list2.Add(ShapeHelper.CloneDrawingObjectWithSameId(item.BevelObjects.TopBevelObject));
                        }
                        if (idrawObject_0.BevelObjects.TopBevelAttachedObjects == null && item.BevelObjects.TopBevelAttachedObjects != null)
                        {
                            list2.AddRange(item.BevelObjects.TopBevelAttachedObjects.CloneWithSameId());
                        }
                        if (idrawObject_0.BevelObjects.TopBevelObject == null)
                        {
                            item.BevelObjects.TopBevelObject = null;
                        }
                        if (idrawObject_0.BevelObjects.TopBevelAttachedObjects == null)
                        {
                            item.BevelObjects.TopBevelAttachedObjects = null;
                        }
                        if (idrawObject_0.BevelObjects.BottomBevelObject == null && item.BevelObjects.BottomBevelObject != null)
                        {
                            list3.Add(ShapeHelper.CloneDrawingObjectWithSameId(item.BevelObjects.BottomBevelObject));
                        }
                        if (idrawObject_0.BevelObjects.BottomBevelAttachedObjects == null && item.BevelObjects.BottomBevelAttachedObjects != null)
                        {
                            list3.AddRange(item.BevelObjects.BottomBevelAttachedObjects.CloneWithSameId());
                        }
                        if (idrawObject_0.BevelObjects.BottomBevelObject == null)
                        {
                            item.BevelObjects.BottomBevelObject = null;
                        }
                        if (idrawObject_0.BevelObjects.BottomBevelAttachedObjects == null)
                        {
                            item.BevelObjects.BottomBevelAttachedObjects = null;
                        }
                        break;
                }
            }
            method_6(closeShapeTool_0, list2, list3);
        }

        private void method_6(CloseShapeTool closeShapeTool_0, List<IDrawObject> list_0, List<IDrawObject> list_1)
        {
            if (list_0 != null && list_0.Count > 0)
            {
                foreach (IDrawObject item in list_0)
                {
                    foreach (IDrawObject drawingObject in closeShapeTool_0.CloseShapeParam.DrawingObjects)
                    {
                        if (drawingObject.BevelObjects == null)
                        {
                            continue;
                        }
                        if (drawingObject.BevelObjects.TopBevelObject == null || !(drawingObject.BevelObjects.TopBevelObject.Id == item.Id))
                        {
                            bool flag = false;
                            if (drawingObject.BevelObjects.TopBevelAttachedObjects == null)
                            {
                                continue;
                            }
                            for (int i = 0; i < drawingObject.BevelObjects.TopBevelAttachedObjects.ToList().Count; i++)
                            {
                                IDrawObject drawObject = drawingObject.BevelObjects.TopBevelAttachedObjects[i];
                                if (!(item.Id != drawObject.Id))
                                {
                                    drawingObject.BevelObjects.TopBevelAttachedObjects.Remove(drawObject);
                                    flag = true;
                                    break;
                                }
                            }
                            if (flag)
                            {
                                break;
                            }
                            continue;
                        }
                        drawingObject.BevelObjects.TopBevelObject = null;
                        break;
                    }
                }
            }
            if (list_1 == null || list_1.Count <= 0)
            {
                return;
            }
            foreach (IDrawObject item2 in list_1)
            {
                foreach (IDrawObject drawingObject2 in closeShapeTool_0.CloseShapeParam.DrawingObjects)
                {
                    if (drawingObject2.BevelObjects == null)
                    {
                        continue;
                    }
                    if (drawingObject2.BevelObjects.BottomBevelObject == null || !(drawingObject2.BevelObjects.BottomBevelObject.Id == item2.Id))
                    {
                        bool flag2 = false;
                        if (drawingObject2.BevelObjects.BottomBevelAttachedObjects == null)
                        {
                            continue;
                        }
                        for (int j = 0; j < drawingObject2.BevelObjects.BottomBevelAttachedObjects.ToList().Count; j++)
                        {
                            IDrawObject drawObject2 = drawingObject2.BevelObjects.BottomBevelAttachedObjects[j];
                            if (!(item2.Id != drawObject2.Id))
                            {
                                drawingObject2.BevelObjects.BottomBevelAttachedObjects.Remove(drawObject2);
                                flag2 = true;
                                break;
                            }
                        }
                        if (flag2)
                        {
                            break;
                        }
                        continue;
                    }
                    drawingObject2.BevelObjects.BottomBevelObject = null;
                    break;
                }
            }
        }

        private void method_7(CamCanvas wpfcamCanvas_0, CloseShapeTool closeShapeTool_0, int int_2)
        {
            if (wpfcamCanvas_0.ToolPath.Count == 0)
            {
                return;
            }
            switch (int_2)
            {
                case 0:
                    method_8(wpfcamCanvas_0, closeShapeTool_0, BevelCuttingType.Top);
                    break;
                case 2:
                    method_8(wpfcamCanvas_0, closeShapeTool_0, BevelCuttingType.Bottom);
                    break;
                case 3:
                    method_8(wpfcamCanvas_0, closeShapeTool_0, BevelCuttingType.Top);
                    method_8(wpfcamCanvas_0, closeShapeTool_0, BevelCuttingType.Bottom);
                    break;
            }
            if (method_9(closeShapeTool_0))
            {
                LeadPoint leadPoint = wpfcamCanvas_0.ToolPath.FindLeadPoint(closeShapeTool_0);
                if (leadPoint != null)
                {
                    wpfcamCanvas_0.ToolPath.Remove(leadPoint);
                }
            }
        }

        private void method_8(CamCanvas wpfcamCanvas_0, CloseShapeTool closeShapeTool_0, BevelCuttingType bevelCuttingType_0)
        {
            CloseShapeTool bevelCloseShape = BevelShapeHelper.GetBevelCloseShape(closeShapeTool_0, bevelCuttingType_0);
            if (bevelCloseShape == null)
            {
                return;
            }
            LeadPoint leadPoint = null;
            if (bevelCuttingType_0 != BevelCuttingType.Side)
            {
                List<IDrawObject> drawingObjects = bevelCloseShape.CloseShapeParam.DrawingObjects;
                foreach (IDrawObject item in drawingObjects)
                {
                    if (LeadPoint.IsSideAndBevelTransitionApplicable(item))
                    {
                        leadPoint = wpfcamCanvas_0.ToolPath.FindLeadPointByCloseShapeID(closeShapeTool_0.Id, BevelCuttingType.Side);
                        if (leadPoint != null)
                        {
                            wpfcamCanvas_0.ToolPath.Remove(leadPoint);
                            break;
                        }
                    }
                }
            }
            leadPoint = wpfcamCanvas_0.ToolPath.FindLeadPointByCloseShapeID(closeShapeTool_0, BevelCuttingType.Side);
            if (leadPoint != null && leadPoint is LastCutCloseShapeLeadPoint)
            {
                LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint = leadPoint.Clone() as LastCutCloseShapeLeadPoint;
                lastCutCloseShapeLeadPoint.LastCutEdgeLeadPoints.RemoveAll((LastCutEdgeLeadPoint lastCutEdgeLeadPoint_0) => lastCutEdgeLeadPoint_0.Type == bevelCuttingType_0);
                bool flag = true;
                foreach (LastCutEdgeLeadPoint lastCutEdgeLeadPoint in lastCutCloseShapeLeadPoint.LastCutEdgeLeadPoints)
                {
                    if (lastCutEdgeLeadPoint.Type != BevelCuttingType.Side)
                    {
                        flag = false;
                        break;
                    }
                }
                if (flag)
                {
                    wpfcamCanvas_0.ToolPath.Remove(leadPoint);
                }
                else
                {
                    wpfcamCanvas_0.ToolPath.Remove(leadPoint);
                    wpfcamCanvas_0.ToolPath.Add(lastCutCloseShapeLeadPoint);
                }
            }
            leadPoint = wpfcamCanvas_0.ToolPath.FindLeadPointByCloseShapeID(bevelCloseShape.Id, bevelCuttingType_0);
            if (leadPoint != null)
            {
                wpfcamCanvas_0.ToolPath.Remove(leadPoint);
            }
        }

        private bool method_9(CloseShapeTool closeShapeTool_0)
        {
            if (closeShapeTool_0 == null)
            {
                return false;
            }
            if (!MicroJointHelper.HasMicroJoint(closeShapeTool_0))
            {
                return false;
            }
            List<IDrawObject> source = closeShapeTool_0.CloseShapeParam.DrawingObjects.Where((IDrawObject idrawObject_0) => idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.MicroJoint).ToList();
            return source.Any((IDrawObject idrawObject_0) => MicroJointHelper.IsMicroJointUsedForBevel(idrawObject_0));
        }

        public override bool CanExecute()
        {
            if (CurrentCanvas == null)
            {
                return false;
            }
            return true;
        }

        private void method_10(CamCanvas wpfcamCanvas_0, bool bool_3)
        {
            if (bool_3)
            {
                wpfcamCanvas_0.SetCommand(new SelectCommand
                {
                    ParentCommand = this
                });
            }
            else
            {
                wpfcamCanvas_0.SetCommand(new SelectCommand());
            }
        }

        private bool method_11(CamCanvas wpfcamCanvas_0, CAMShapeTool camshapeTool_0, int int_2)
        {
            try
            {
                method_7(wpfcamCanvas_0, camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer, int_1);
                foreach (CloseShapeTool closedShapeInnerObject in camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects)
                {
                    method_7(wpfcamCanvas_0, closedShapeInnerObject, int_1);
                }
                switch (int_2)
                {
                    case 0:
                        method_0(camshapeTool_0);
                        break;
                    case 2:
                        method_1(camshapeTool_0);
                        break;
                    case 3:
                        method_0(camshapeTool_0);
                        method_1(camshapeTool_0);
                        break;
                    case 1:
                        break;
                }
            }
            catch (Exception exception_)
            {
                ExceptionHelper.LogError(exception_);
                return false;
            }
            return true;
        }

        private List<string> method_12(List<CAMShapeTool> list_0, CAMShapeTool camshapeTool_0, bool bool_3, int int_2, CamCanvas wpfcamCanvas_0)
        {
            List<string> list = new();
            for (int i = 0; i < list_0.Count; i++)
            {
                CAMShapeTool cAMShapeTool = list_0[i];
                try
                {
                    if (BevelShapeHelper.IsValidPart(cAMShapeTool, camshapeTool_0, bool_3) && method_11(wpfcamCanvas_0, cAMShapeTool, int_2))
                    {
                        method_13(cAMShapeTool);
                        if (!list.Contains(cAMShapeTool.UniqueID))
                        {
                            list.Add(cAMShapeTool.UniqueID);
                        }
                    }
                }
                catch (Exception exception_)
                {
                    ExceptionHelper.LogError(exception_);
                }
            }
            return list;
        }

        private void method_13(CAMShapeTool camshapeTool_0)
        {
            BevelShapeHelper.EnableSideCutting(camshapeTool_0);
            if (BevelShapeHelper.HasBevelParameters(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer))
            {
                if (LoopHelper.HasLoops(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer))
                {
                    LoopHelper.CreateLoopsAutomaticOnBevelOperation(CurrentCanvas, camshapeTool_0);
                }
            }
            else
            {
                bool flag;
                if (flag = LoopHelper.HasLoops(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer))
                {
                    ShapeHelper.ConvertArcToCurve(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects, bool_0: true);
                    LoopHelper.DeleteLoopsAutomatic(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer);
                }
                GeneratedCurveAddRemoveHelper.AddGeneratedCurvesExtended(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer, CurrentCanvas.ConfigurationSettings.CuttingOffset);
                BevelShapeHelper.smethod_21(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer);
                if (flag)
                {
                    LoopSetting loopSetting = Configuration.GetConfiguration().LoopSetting;
                    List<CAMShapeTool> list_ = (from cAMShapeTool in (CurrentCanvas as CamCanvas).GetCamShapes()
                                                where cAMShapeTool.UniqueID != camshapeTool_0.UniqueID
                                                select cAMShapeTool).ToList();
                    CloseShapeTool closedShapeOuterLayer = camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer;
                    List<IDrawObject> collection = ShapeHelper.ArrangeShapesInContinuousOrder(closedShapeOuterLayer.CloseShapeParam.DrawingObjects, CommonEnums.eArc3PDirection.kCW, bool_0: true);
                    closedShapeOuterLayer.CloseShapeParam.DrawingObjects.Clear();
                    closedShapeOuterLayer.CloseShapeParam.DrawingObjects.AddRange(collection);
                    LoopHelper.CreateLoopsAutomatic(closedShapeOuterLayer, loopSetting, list_);
                    ShapeHelper.ConvertCurveToArc(closedShapeOuterLayer.CloseShapeParam.DrawingObjects, bool_0: true);
                }
            }
            camshapeTool_0.UpdateMeasurementsAndLocation();
            camshapeTool_0.SetDirtyFlagOn();
        }

        private void method_14(CommonEnums.ApplyOperationMode applyOperationMode_0, CAMShapeTool camshapeTool_0, List<string> list_0, int int_2, CamCanvas wpfcamCanvas_0)
        {
            CloseShapeBevelShapeIndexMapping = new Dictionary<CloseShapeTool, Dictionary<int, IDrawObject>>();
            InnerCloseShapeBevelShapeIndexMapping = new Dictionary<CloseShapeTool, Dictionary<IDrawObject, UnitPoint>>();
            Dictionary<CloseShapeTool, List<IDrawObject>> dictionary_ = BevelOffset.smethod_15(camshapeTool_0, list_0);
            method_21(dictionary_);
            switch (applyOperationMode_0)
            {
                case CommonEnums.ApplyOperationMode.OnlyCurrentPart:
                    if (method_15(camshapeTool_0, int_2, wpfcamCanvas_0))
                    {
                        method_13(camshapeTool_0);
                    }
                    break;
                case CommonEnums.ApplyOperationMode.SamePositionParts:
                    if (method_15(camshapeTool_0, int_2, wpfcamCanvas_0))
                    {
                        method_16(camshapeTool_0, int_2, wpfcamCanvas_0);
                        method_13(camshapeTool_0);
                        List<CAMShapeTool> list_2 = (from cAMShapeTool in CurrentCanvas.DataModel.ActiveDrawingObjects.OfType<CAMShapeTool>()
                                                     where cAMShapeTool.UniqueID != camshapeTool_0.UniqueID
                                                     select cAMShapeTool).ToList();
                        method_18(list_2, camshapeTool_0, bool_3: true, int_2, wpfcamCanvas_0);
                    }
                    break;
                case CommonEnums.ApplyOperationMode.AllIdenticalParts:
                    if (method_15(camshapeTool_0, int_2, wpfcamCanvas_0))
                    {
                        method_16(camshapeTool_0, int_2, wpfcamCanvas_0);
                        method_13(camshapeTool_0);
                        List<CAMShapeTool> list_1 = (from cAMShapeTool in CurrentCanvas.DataModel.ActiveDrawingObjects.OfType<CAMShapeTool>()
                                                     where cAMShapeTool.UniqueID != camshapeTool_0.UniqueID
                                                     select cAMShapeTool).ToList();
                        method_18(list_1, camshapeTool_0, bool_3: false, int_2, wpfcamCanvas_0);
                    }
                    break;
                case CommonEnums.ApplyOperationMode.Cancel:
                    break;
            }
        }

        private bool method_15(CAMShapeTool camshapeTool_0, int int_2, CamCanvas wpfcamCanvas_0)
        {
            CloseShapeTool closeShapeTool = null;
            try
            {
                foreach (KeyValuePair<CloseShapeTool, Dictionary<int, IDrawObject>> item in CloseShapeBevelShapeIndexMapping)
                {
                    closeShapeTool = item.Key;
                    Dictionary<int, IDrawObject> value = item.Value;
                    if (!BevelShapeHelper.HasBevelParameters(closeShapeTool))
                    {
                        continue;
                    }
                    value.Select((KeyValuePair<int, IDrawObject> keyValuePair_0) => keyValuePair_0.Value.Id).ToList();
                    List<IDrawObject> list = value.Select((KeyValuePair<int, IDrawObject> keyValuePair_0) => keyValuePair_0.Value).ToList();
                    if (!method_2(closeShapeTool, int_2))
                    {
                        continue;
                    }
                    method_7(wpfcamCanvas_0, closeShapeTool, int_2);
                    foreach (IDrawObject item2 in list)
                    {
                        method_4(item2, closeShapeTool, int_2, camshapeTool_0.UniqueID, bool_3: true);
                    }
                    bool flag = true;
                    bool flag2 = true;
                    if (int_2 == 0 || int_2 == 2)
                    {
                        BevelCuttingType bevelCuttingType = BevelCuttingType.Top;
                        if (int_2 == 2)
                        {
                            bevelCuttingType = BevelCuttingType.Bottom;
                        }
                        BevelShapeHelper.UpdateOffsetBevelProperty(closeShapeTool, bevelCuttingType, bool_1: true);
                        switch (bevelCuttingType)
                        {
                            case BevelCuttingType.Top:
                                if (closeShapeTool.CloseShapeParam.DrawingObjects.Any((IDrawObject idrawObject_0) => idrawObject_0.ShapeParam.Bevel != null && idrawObject_0.ShapeParam.Bevel.OffsetBottomBevel))
                                {
                                    BevelShapeHelper.UpdateOffsetBevelProperty(closeShapeTool, BevelCuttingType.Bottom, bool_1: true);
                                }
                                else
                                {
                                    flag2 = false;
                                }
                                break;
                            case BevelCuttingType.Bottom:
                                if (closeShapeTool.CloseShapeParam.DrawingObjects.Any((IDrawObject idrawObject_0) => idrawObject_0.ShapeParam.Bevel != null && idrawObject_0.ShapeParam.Bevel.OffsetTopBevel))
                                {
                                    BevelShapeHelper.UpdateOffsetBevelProperty(closeShapeTool, BevelCuttingType.Top, bool_1: true);
                                }
                                else
                                {
                                    flag = false;
                                }
                                break;
                        }
                    }
                    if (int_2 == 3)
                    {
                        BevelShapeHelper.UpdateOffsetBevelProperty(closeShapeTool, BevelCuttingType.Top, bool_1: true);
                        BevelShapeHelper.UpdateOffsetBevelProperty(closeShapeTool, BevelCuttingType.Bottom, bool_1: true);
                    }
                    BevelOffset.CurrentCanvas = CurrentCanvas;
                    BevelOffset.smethod_0(closeShapeTool, bool_3: false, camshapeTool_0.UniqueID, bool_4: true);
                    closeShapeTool.IsTopBevelDirty = false;
                    if (flag)
                    {
                        closeShapeTool.SetTopBevelCloseShape();
                    }
                    closeShapeTool.IsBottomBevelDirty = false;
                    if (flag2)
                    {
                        closeShapeTool.SetBottomBevelCloseShape();
                    }
                }
            }
            catch (Exception exception_)
            {
                ExceptionHelper.LogError(exception_);
                return false;
            }
            return true;
        }

        private bool method_16(CAMShapeTool camshapeTool_0, int int_2, CamCanvas wpfcamCanvas_0)
        {
            CloseShapeTool closeShapeTool;
            try
            {
                Dictionary<CloseShapeTool, List<string>> dictionary = new();
                foreach (KeyValuePair<CloseShapeTool, Dictionary<IDrawObject, UnitPoint>> item in InnerCloseShapeBevelShapeIndexMapping)
                {
                    closeShapeTool = item.Key;
                    Dictionary<IDrawObject, UnitPoint> value = item.Value;
                    new List<IDrawObject>();
                    if (closeShapeTool.IsOuterShape)
                    {
                        continue;
                    }
                    List<UnitPoint> list = method_27(value, camshapeTool_0, camshapeTool_0);
                    List<string> list2 = method_28(closeShapeTool, list, closeShapeTool);
                    if (!list2.IsNullOrEmpty() && !dictionary.ContainsKey(closeShapeTool))
                    {
                        dictionary[closeShapeTool] = list2;
                    }
                    List<CloseShapeTool> list_ = ShapeHelper.smethod_72(camshapeTool_0, closeShapeTool, BevelCuttingType.Side);
                    List<CloseShapeTool> list3 = ShapeHelper.smethod_75(camshapeTool_0, list_, BevelCuttingType.Side);
                    if (!list3.IsNullOrEmpty())
                    {
                        Dictionary<CloseShapeTool, List<string>> dictionary2 = method_24(list3, list, closeShapeTool);
                        if (!dictionary2.IsNullOrEmpty())
                        {
                            foreach (KeyValuePair<CloseShapeTool, List<string>> item2 in dictionary2)
                            {
                                CloseShapeTool key = item2.Key;
                                if (!dictionary.ContainsKey(key))
                                {
                                    dictionary[key] = item2.Value;
                                    continue;
                                }
                                List<string> list4 = dictionary[key];
                                list4.AddRange(item2.Value);
                                dictionary[key] = list4;
                            }
                        }
                    }
                    ShapeHelper.smethod_79(list_);
                }
                if (dictionary.Count > 0)
                {
                    return method_19(camshapeTool_0.UniqueID, dictionary, int_2, wpfcamCanvas_0);
                }
            }
            catch (Exception)
            {
                return false;
            }
            return true;
        }

        private List<string> method_18(List<CAMShapeTool> list_0, CAMShapeTool camshapeTool_0, bool bool_3, int int_2, CamCanvas wpfcamCanvas_0)
        {
            List<string> list = new();
            for (int i = 0; i < list_0.Count; i++)
            {
                CAMShapeTool cAMShapeTool = list_0[i];
                try
                {
                    if (!BevelShapeHelper.IsValidPart(cAMShapeTool, camshapeTool_0, bool_3))
                    {
                        continue;
                    }
                    CloseShapeTool closeShapeTool_0 = null;
                    foreach (KeyValuePair<CloseShapeTool, Dictionary<int, IDrawObject>> item in CloseShapeBevelShapeIndexMapping)
                    {
                        closeShapeTool_0 = item.Key;
                        Dictionary<int, IDrawObject> value = item.Value;
                        new List<IDrawObject>();
                        Dictionary<CloseShapeTool, List<string>> dictionary = new();
                        value.Select((KeyValuePair<int, IDrawObject> keyValuePair_0) => keyValuePair_0.Value).ToList();
                        List<CloseShapeTool> list2 = new();
                        list2.Add(cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer);
                        List<CloseShapeTool> list_1 = list2;
                        dictionary = method_23(list_1, value);
                        if (dictionary.Count > 0 && method_19(cAMShapeTool.UniqueID, dictionary, int_2, wpfcamCanvas_0))
                        {
                            method_13(cAMShapeTool);
                        }
                    }
                    foreach (KeyValuePair<CloseShapeTool, Dictionary<IDrawObject, UnitPoint>> item2 in InnerCloseShapeBevelShapeIndexMapping)
                    {
                        closeShapeTool_0 = item2.Key;
                        Dictionary<IDrawObject, UnitPoint> value2 = item2.Value;
                        Dictionary<CloseShapeTool, List<string>> dictionary2 = new();
                        value2.Select((KeyValuePair<IDrawObject, UnitPoint> keyValuePair_0) => keyValuePair_0.Key.Id).ToList();
                        if (!closeShapeTool_0.IsOuterShape)
                        {
                            CloseShapeTool closeShapeTool = cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects.FirstOrDefault((CloseShapeTool closeShapeTool2) => closeShapeTool2.FamilyId == closeShapeTool_0.FamilyId);
                            List<UnitPoint> list_2 = method_27(value2, camshapeTool_0, cAMShapeTool);
                            List<string> list3 = method_28(closeShapeTool, list_2, closeShapeTool);
                            if (!list3.IsNullOrEmpty() && !dictionary2.ContainsKey(closeShapeTool))
                            {
                                dictionary2[closeShapeTool] = list3;
                            }
                            List<CloseShapeTool> list_3 = ShapeHelper.smethod_72(camshapeTool_0, closeShapeTool_0, BevelCuttingType.Side);
                            List<CloseShapeTool> list4 = ShapeHelper.smethod_75(cAMShapeTool, list_3, BevelCuttingType.Side);
                            if (!list4.IsNullOrEmpty())
                            {
                                list_2 = method_27(value2, camshapeTool_0, cAMShapeTool);
                                Dictionary<CloseShapeTool, List<string>> dictionary3 = method_24(list4, list_2, closeShapeTool);
                                if (!dictionary3.IsNullOrEmpty())
                                {
                                    foreach (KeyValuePair<CloseShapeTool, List<string>> item3 in dictionary3)
                                    {
                                        CloseShapeTool key = item3.Key;
                                        if (!dictionary2.ContainsKey(key))
                                        {
                                            dictionary2[key] = item3.Value;
                                            continue;
                                        }
                                        List<string> list5 = dictionary2[key];
                                        list5.AddRange(item3.Value);
                                        dictionary2[key] = list5;
                                    }
                                }
                            }
                            ShapeHelper.smethod_79(list_3);
                            ShapeHelper.smethod_79(list4);
                        }
                        if (dictionary2.Count > 0 && method_19(cAMShapeTool.UniqueID, dictionary2, int_2, wpfcamCanvas_0))
                        {
                            method_13(cAMShapeTool);
                        }
                    }
                    if (!list.Contains(cAMShapeTool.UniqueID))
                    {
                        list.Add(cAMShapeTool.UniqueID);
                    }
                }
                catch (Exception exception_)
                {
                    ExceptionHelper.LogError(exception_);
                }
            }
            return list;
        }

        private bool method_19(string string_1, Dictionary<CloseShapeTool, List<string>> dictionary_2, int int_2, CamCanvas wpfcamCanvas_0)
        {
            try
            {
                foreach (KeyValuePair<CloseShapeTool, List<string>> item in dictionary_2)
                {
                    CloseShapeTool key = item.Key;
                    List<string> list_0 = item.Value;
                    if (!BevelShapeHelper.HasBevelParameters(key))
                    {
                        continue;
                    }
                    IEnumerable<IDrawObject> enumerable = key.CloseShapeParam.DrawingObjects.Where((IDrawObject idrawObject_0) => list_0.Contains(idrawObject_0.Id));
                    if (!method_2(key, int_2))
                    {
                        continue;
                    }
                    method_7(wpfcamCanvas_0, key, int_2);
                    foreach (IDrawObject item2 in enumerable)
                    {
                        method_4(item2, key, int_2, string_1, bool_3: true);
                    }
                    bool flag = true;
                    bool flag2 = true;
                    if (int_2 == 0 || int_2 == 2)
                    {
                        BevelCuttingType bevelCuttingType = BevelCuttingType.Top;
                        if (int_2 == 2)
                        {
                            bevelCuttingType = BevelCuttingType.Bottom;
                        }
                        BevelShapeHelper.UpdateOffsetBevelProperty(key, bevelCuttingType, bool_1: true);
                        switch (bevelCuttingType)
                        {
                            case BevelCuttingType.Top:
                                if (key.CloseShapeParam.DrawingObjects.Any((IDrawObject idrawObject_0) => idrawObject_0.ShapeParam.Bevel != null && idrawObject_0.ShapeParam.Bevel.OffsetBottomBevel))
                                {
                                    BevelShapeHelper.UpdateOffsetBevelProperty(key, BevelCuttingType.Bottom, bool_1: true);
                                }
                                else
                                {
                                    flag2 = false;
                                }
                                break;
                            case BevelCuttingType.Bottom:
                                if (key.CloseShapeParam.DrawingObjects.Any((IDrawObject idrawObject_0) => idrawObject_0.ShapeParam.Bevel != null && idrawObject_0.ShapeParam.Bevel.OffsetTopBevel))
                                {
                                    BevelShapeHelper.UpdateOffsetBevelProperty(key, BevelCuttingType.Top, bool_1: true);
                                }
                                else
                                {
                                    flag = false;
                                }
                                break;
                        }
                    }
                    if (int_2 == 3)
                    {
                        BevelShapeHelper.UpdateOffsetBevelProperty(key, BevelCuttingType.Top, bool_1: true);
                        BevelShapeHelper.UpdateOffsetBevelProperty(key, BevelCuttingType.Bottom, bool_1: true);
                    }
                    BevelOffset.CurrentCanvas = CurrentCanvas;
                    BevelOffset.smethod_0(key, bool_3: false, string_1, bool_4: true);
                    key.IsTopBevelDirty = false;
                    if (flag)
                    {
                        key.SetTopBevelCloseShape();
                    }
                    key.IsBottomBevelDirty = false;
                    if (flag2)
                    {
                        key.SetBottomBevelCloseShape();
                    }
                }
            }
            catch (Exception exception_)
            {
                ExceptionHelper.LogError(exception_);
                return false;
            }
            return true;
        }

        private Dictionary<int, IDrawObject> method_20(CloseShapeTool closeShapeTool_0, List<string> list_0)
        {
            Dictionary<int, IDrawObject> dictionary = new();
            for (int i = 0; i < closeShapeTool_0.CloseShapeParam.DrawingObjects.Count; i++)
            {
                IDrawObject drawObject = closeShapeTool_0.CloseShapeParam.DrawingObjects[i];
                if (list_0.Contains(drawObject.Id))
                {
                    dictionary.Add(i, drawObject);
                }
            }
            return dictionary;
        }

        private void method_21(Dictionary<CloseShapeTool, List<IDrawObject>> dictionary_2)
        {
            new Dictionary<CloseShapeTool, Dictionary<int, IDrawObject>>();
            foreach (KeyValuePair<CloseShapeTool, List<IDrawObject>> item in dictionary_2)
            {
                CloseShapeTool key = item.Key;
                List<string> list_ = item.Value.Select((IDrawObject idrawObject_0) => idrawObject_0.Id).ToList();
                dynamic val;
                if (key.IsOuterShape)
                {
                    val = new Dictionary<int, IDrawObject>();
                    val = method_20(key, list_);
                }
                else
                {
                    val = new Dictionary<IDrawObject, UnitPoint>();
                    val = method_22(key, list_);
                }
                if (key.IsOuterShape)
                {
                    if (!CloseShapeBevelShapeIndexMapping.ContainsKey(key))
                    {
                        CloseShapeBevelShapeIndexMapping.Add(key, val);
                    }
                }
                else if (!InnerCloseShapeBevelShapeIndexMapping.ContainsKey(key))
                {
                    InnerCloseShapeBevelShapeIndexMapping.Add(key, val);
                }
            }
        }

        private Dictionary<IDrawObject, UnitPoint> method_22(CloseShapeTool closeShapeTool_0, List<string> list_0)
        {
            Dictionary<IDrawObject, UnitPoint> dictionary = new();
            for (int i = 0; i < closeShapeTool_0.CloseShapeParam.DrawingObjects.Count; i++)
            {
                IDrawObject drawObject = closeShapeTool_0.CloseShapeParam.DrawingObjects[i];
                if (list_0.Contains(drawObject.Id))
                {
                    UnitPoint midPoint = ShapeHelper.GetMidPoint(drawObject);
                    dictionary.Add(drawObject, midPoint);
                }
            }
            return dictionary;
        }

        private Dictionary<CloseShapeTool, List<string>> method_23(List<CloseShapeTool> list_0, Dictionary<int, IDrawObject> dictionary_2)
        {
            if (list_0.IsNullOrEmpty())
            {
                return null;
            }
            Dictionary<CloseShapeTool, List<string>> dictionary = new();
            List<string> list = new();
            for (int i = 0; i < list_0.Count; i++)
            {
                List<string> list2 = new();
                CloseShapeTool closeShapeTool = list_0[i];
                List<string> list3 = method_25(closeShapeTool, dictionary_2);
                if (!list3.IsNullOrEmpty())
                {
                    list2.AddRange(list3);
                }
                if (!list2.IsNullOrEmpty())
                {
                    List<string> list4 = list2.Except(list).ToList();
                    if (!list4.IsNullOrEmpty())
                    {
                        list.AddRange(list4);
                    }
                    if (!dictionary.ContainsKey(closeShapeTool))
                    {
                        dictionary[closeShapeTool] = list;
                    }
                }
            }
            return dictionary;
        }

        private Dictionary<CloseShapeTool, List<string>> method_24(List<CloseShapeTool> list_0, List<UnitPoint> list_1, CloseShapeTool closeShapeTool_0)
        {
            if (list_0.IsNullOrEmpty())
            {
                return null;
            }
            Dictionary<CloseShapeTool, List<string>> dictionary = new();
            List<string> list = new();
            for (int i = 0; i < list_0.Count; i++)
            {
                List<string> list2 = new();
                CloseShapeTool closeShapeTool = list_0[i];
                List<string> list3 = method_28(closeShapeTool, list_1, closeShapeTool_0);
                if (!list3.IsNullOrEmpty())
                {
                    list2.AddRange(list3);
                }
                if (!list2.IsNullOrEmpty())
                {
                    List<string> list4 = list2.Except(list).ToList();
                    if (!list4.IsNullOrEmpty())
                    {
                        list.AddRange(list4);
                    }
                    if (!dictionary.ContainsKey(closeShapeTool))
                    {
                        dictionary[closeShapeTool] = list;
                    }
                }
            }
            return dictionary;
        }

        private List<string> method_25(CloseShapeTool closeShapeTool_0, Dictionary<int, IDrawObject> dictionary_2)
        {
            List<IDrawObject> drawingObjects = closeShapeTool_0.CloseShapeParam.DrawingObjects;
            List<string> list = new();
            for (int i = 0; i < drawingObjects.Count; i++)
            {
                IDrawObject drawObject = drawingObjects[i];
                if (dictionary_2.ContainsKey(i))
                {
                    IDrawObject drawObject2 = dictionary_2[i];
                    if (drawObject2 != null && drawObject2.ObjectType == drawObject.ObjectType)
                    {
                        list.Add(drawObject.Id);
                    }
                }
            }
            return list;
        }

        private bool method_26(List<IDrawObject> list_0)
        {
            if (list_0.IsNullOrEmpty())
            {
                return false;
            }
            return list_0.Any((IDrawObject idrawObject_0) => idrawObject_0.ShapeParam.HasBevel());
        }

        private List<UnitPoint> method_27(Dictionary<IDrawObject, UnitPoint> dictionary_2, CAMShapeTool camshapeTool_0, CAMShapeTool camshapeTool_1)
        {
            Configuration configuration = Configuration.GetConfiguration();
            List<UnitPoint> list = new();
            UnitPoint centerOfGravityPoint = camshapeTool_0.CenterOfGravityPoint;
            UnitPoint unitPoint_ = UnitPoint.Empty;
            UnitPoint unitPoint_2 = UnitPoint.Empty;
            UnitPoint unitPoint_3 = UnitPoint.Empty;
            UnitPoint unitPoint_4 = UnitPoint.Empty;
            double num = 0.0;
            foreach (KeyValuePair<IDrawObject, UnitPoint> item2 in dictionary_2)
            {
                UnitPoint value = item2.Value;
                if (camshapeTool_0.RotationAngle != 0.0)
                {
                    num = camshapeTool_0.RotationAngle;
                    unitPoint_ = PointHelper.GetRotatedPoint(value, centerOfGravityPoint, (double)configuration.FirstRotation - num);
                    unitPoint_2 = PointHelper.GetRotatedPoint(value, centerOfGravityPoint, (double)configuration.SecondRotation - num);
                    unitPoint_3 = PointHelper.GetRotatedPoint(value, centerOfGravityPoint, (double)configuration.ThirdRotation - num);
                    unitPoint_4 = PointHelper.GetRotatedPoint(value, centerOfGravityPoint, (double)configuration.FourthRotation - num);
                }
                else
                {
                    switch (camshapeTool_0.Rotation)
                    {
                        case 0:
                        case 1:
                            num = configuration.FirstRotation;
                            unitPoint_ = value;
                            unitPoint_2 = PointHelper.GetRotatedPoint(value, centerOfGravityPoint, configuration.SecondRotation - configuration.FirstRotation);
                            unitPoint_3 = PointHelper.GetRotatedPoint(value, centerOfGravityPoint, configuration.ThirdRotation - configuration.FirstRotation);
                            unitPoint_4 = PointHelper.GetRotatedPoint(value, centerOfGravityPoint, configuration.FourthRotation - configuration.FirstRotation);
                            break;
                        case 2:
                            num = configuration.SecondRotation;
                            unitPoint_ = PointHelper.GetRotatedPoint(value, centerOfGravityPoint, configuration.FirstRotation - configuration.SecondRotation);
                            unitPoint_2 = value;
                            unitPoint_3 = PointHelper.GetRotatedPoint(value, centerOfGravityPoint, configuration.ThirdRotation - configuration.SecondRotation);
                            unitPoint_4 = PointHelper.GetRotatedPoint(value, centerOfGravityPoint, configuration.FourthRotation - configuration.SecondRotation);
                            break;
                        case 3:
                            num = configuration.ThirdRotation;
                            unitPoint_ = PointHelper.GetRotatedPoint(value, centerOfGravityPoint, configuration.FirstRotation - configuration.ThirdRotation);
                            unitPoint_2 = PointHelper.GetRotatedPoint(value, centerOfGravityPoint, configuration.SecondRotation - configuration.ThirdRotation);
                            unitPoint_3 = value;
                            unitPoint_4 = PointHelper.GetRotatedPoint(value, centerOfGravityPoint, configuration.FourthRotation - configuration.ThirdRotation);
                            break;
                        case 4:
                            num = configuration.FourthRotation;
                            unitPoint_ = PointHelper.GetRotatedPoint(value, centerOfGravityPoint, configuration.FirstRotation - configuration.FourthRotation);
                            unitPoint_2 = PointHelper.GetRotatedPoint(value, centerOfGravityPoint, configuration.SecondRotation - configuration.FourthRotation);
                            unitPoint_3 = PointHelper.GetRotatedPoint(value, centerOfGravityPoint, configuration.ThirdRotation - configuration.FourthRotation);
                            unitPoint_4 = value;
                            break;
                    }
                }
                UnitPoint item = LeadHelper.smethod_124(camshapeTool_0, camshapeTool_1, centerOfGravityPoint, value, unitPoint_, unitPoint_2, unitPoint_3, unitPoint_4, num);
                list.Add(item);
            }
            return list;
        }

        private List<string> method_28(CloseShapeTool closeShapeTool_0, List<UnitPoint> list_0, CloseShapeTool closeShapeTool_1)
        {
            List<IDrawObject> drawingObjects = closeShapeTool_0.CloseShapeParam.DrawingObjects;
            double hitWidth = (CurrentCanvas as CamCanvas).CoOrdinateSys.GetHitWidth();
            hitWidth = 0.1;
            List<string> list = new();
            if (!closeShapeTool_1.IsOuterShape && !closeShapeTool_0.IsOuterShape)
            {
                foreach (UnitPoint item3 in list_0)
                {
                    UnitPoint unitPoint = item3;
                    UnitPoint unitPoint2 = closeShapeTool_0.CenterOfGravityPoint - closeShapeTool_1.CenterOfGravityPoint;
                    UnitPoint unitPoint3 = unitPoint;
                    if (!ReferenceEquals(closeShapeTool_1, closeShapeTool_0) && !closeShapeTool_0.RotationAngle.EqualsInPrecision4(0.0))
                    {
                        unitPoint3 = PointHelper.GetRotatedPoint(unitPoint3, closeShapeTool_1.CenterOfGravityPoint, 0.0 - closeShapeTool_0.RotationAngle);
                    }
                    UnitPoint unitPoint4 = unitPoint3 + unitPoint2;
                    Tuple<int, IDrawObject> tuple = ShapeHelper.smethod_91(drawingObjects, unitPoint4, hitWidth);
                    if (tuple != null)
                    {
                        int item = tuple.Item1;
                        if (item != -1)
                        {
                            IDrawObject item2 = tuple.Item2;
                            list.Add(item2.Id);
                        }
                    }
                }
            }
            return list;
        }

        private void method_29()
        {
            CamCanvas wPFCamCanvas = CurrentCanvas as CamCanvas;
            method_10(wPFCamCanvas, bool_3: true);
            wPFCamCanvas.IsBevelEdgeSelectionModeOn = false;
            wPFCamCanvas.CurrentBevelCamShapeId = string.Empty;
            wPFCamCanvas.IsBevelEdgeSelectionModeOn = true;
        }

    }
}
