using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.DrawingDialogs;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using SteelsFab.CadCam.Shared.UndoRedo;
using System.Diagnostics;
using SteelsFab.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using SteelsFab.CadCam.CAM.Lead;
using MessageBoxIcon = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAM.Commands
{
    internal class DeleteBevelCommand : BaseCommand
    {

        private int int_0;

        private int int_1 = -1;

        private string string_0 = string.Empty;

        private Dictionary<CloseShapeTool, Dictionary<int, IDrawObject>>? closeShapeBevelShapeIndexMapping;

        private Dictionary<CloseShapeTool, Dictionary<IDrawObject, UnitPoint>>? innerCloseShapeBevelShapeIndexMapping;

        public Dictionary<CloseShapeTool, Dictionary<int, IDrawObject>> CloseShapeBevelShapeIndexMapping
        {
            get => closeShapeBevelShapeIndexMapping ?? throw new UnreachableException("CloseShapeBevelShapeIndexMapping has no value."); set => closeShapeBevelShapeIndexMapping = value;
        }

        public Dictionary<CloseShapeTool, Dictionary<IDrawObject, UnitPoint>> InnerCloseShapeBevelShapeIndexMapping
        {
            get => innerCloseShapeBevelShapeIndexMapping ?? throw new UnreachableException("InnerCloseShapeBevelShapeIndexMapping has no value."); set => innerCloseShapeBevelShapeIndexMapping = value;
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
            CamCanvas? camCanvas = CurrentCanvas as CamCanvas;
            bool flag = false;
            CAMShapeTool? camshapeTool_0 = null;
            List<string> list_0 = [];
            switch (CurrentCommandStatusExtended)
            {
                case CommandEnums.CommandStatusExtended.Step1:
                    if (CurrentCanvas.DataModel.SelectedCount == 0)
                    {
                        Method10(camCanvas ?? throw new UnreachableException("camCanvas has no value."), bool_3: true);
                        camCanvas.IsBevelEdgeSelectionModeOn = true;
                        return;
                    }
                    if ((camCanvas ?? throw new UnreachableException("camCanvas has no value.")).DataModel.SelectedCount > 1)
                    {
                        camCanvas.IsBevelEdgeSelectionModeOn = false;
                        Method10(camCanvas, bool_3: false);
                        return;
                    }
                    if (camCanvas.DataModel.SelectedObjects.First() is CAMShapeTool)
                    {
                        flag = false;
                    }
                    break;
                case CommandEnums.CommandStatusExtended.Step2:
                    {
                        CAMShapeTool? cAMShapeTool = (camCanvas ?? throw new UnreachableException("camCanvas has no value.")).DataModel.SelectedObjects.OfType<CAMShapeTool>().FirstOrDefault();
                        if (cAMShapeTool == null && camCanvas.DataModel.SelectedObjects.Any())
                        {
                            flag = true;
                            break;
                        }
                        flag = false;
                        camshapeTool_0 = cAMShapeTool;
                        break;
                    }
                case CommandEnums.CommandStatusExtended.None:
                case CommandEnums.CommandStatusExtended.Select:
                case CommandEnums.CommandStatusExtended.OperationFailed:
                case CommandEnums.CommandStatusExtended.EditProperty:
                case CommandEnums.CommandStatusExtended.Step3:
                case CommandEnums.CommandStatusExtended.Step4:
                default:
                    break;
            }
            bool isBevelEdgeSelectionModeOn = (camCanvas ?? throw new UnreachableException("camCanvas has no value.")).IsBevelEdgeSelectionModeOn;
            if (flag)
            {
                if (!Method26([.. camCanvas.DataModel.SelectedObjects]))
                {
                    Method29();
                    await CurrentCanvas.ShowCommandMessage(CurrentCanvas.GetUIMessage("BEVEL_IS_REQUIRE_TO_PERFORM_DELETE_BEVEL"), CurrentCanvas.GetUIMessage("BEVEL"), MessageBoxIcon.Information).ConfigureAwait(true);
                    return;
                }
                camshapeTool_0 = (from cAMShapeTool2 in camCanvas.DataModel.ActiveDrawingObjects.OfType<CAMShapeTool>()
                                  where cAMShapeTool2.UniqueID == camCanvas.CurrentBevelCamShapeId
                                  select cAMShapeTool2).FirstOrDefault();
                camCanvas.DataModel.SelectedObjects.ToList().ForEach(idrawObject_0 =>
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
                    Method29();
                    await CurrentCanvas.ShowCommandMessage(CurrentCanvas.GetUIMessage("BEVEL_IS_REQUIRE_TO_PERFORM_DELETE_BEVEL"), CurrentCanvas.GetUIMessage("BEVEL"), MessageBoxIcon.Information).ConfigureAwait(true);
                    return;
                }
                int_0 = 2;
            }
            if (camshapeTool_0 == null)
            {
                Method10(camCanvas, isBevelEdgeSelectionModeOn);
                return;
            }
            string_0 = camshapeTool_0.UniqueID;
            DeleteBevelInput form = new(int_1);
            await camCanvas.EditBevelRemoval(form).ConfigureAwait(true);
            if (form.Result == CommonEnums.ApplyOperationMode.Cancel)
            {
                Method10(camCanvas, isBevelEdgeSelectionModeOn);
                camCanvas.IsBevelEdgeSelectionModeOn = isBevelEdgeSelectionModeOn;
                return;
            }
            int_1 = form.RemovalType;
            CurrentCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            switch (int_0)
            {
                case 0:
                    Method14(form.Result, camshapeTool_0, list_0, int_1, camCanvas);
                    break;
                case 2:
                    switch (form.Result)
                    {
                        case CommonEnums.ApplyOperationMode.OnlyCurrentPart:
                            if (Method11(camCanvas, camshapeTool_0, int_1))
                            {
                                Method13(camshapeTool_0);
                            }
                            break;
                        case CommonEnums.ApplyOperationMode.SamePositionParts:
                            if (Method11(camCanvas, camshapeTool_0, int_1))
                            {
                                Method13(camshapeTool_0);
                                List<CAMShapeTool> list_2 = [.. from cAMShapeTool2 in CurrentCanvas.DataModel.ActiveDrawingObjects.OfType<CAMShapeTool>()
                                                             where cAMShapeTool2.UniqueID != camshapeTool_0.UniqueID
                                                             select cAMShapeTool2];
                                _ = Method_12(list_2, camshapeTool_0, bool_3: true, int_1, camCanvas);
                            }
                            break;
                        case CommonEnums.ApplyOperationMode.AllIdenticalParts:
                            if (Method11(camCanvas, camshapeTool_0, int_1))
                            {
                                Method13(camshapeTool_0);
                                List<CAMShapeTool> list_1 = [.. from cAMShapeTool2 in CurrentCanvas.DataModel.ActiveDrawingObjects.OfType<CAMShapeTool>()
                                                             where cAMShapeTool2.UniqueID != camshapeTool_0.UniqueID
                                                             select cAMShapeTool2];
                                _ = Method_12(list_1, camshapeTool_0, bool_3: false, int_1, camCanvas);
                            }
                            break;
                        case CommonEnums.ApplyOperationMode.Cancel:
                        default:
                            break;
                    }
                    break;
                default:
                    break;
            }
            CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
            CurrentCanvas.DataModel.RemoveSelectedObjects();
            Method10(camCanvas, bool_3: false);
            CurrentCanvas.DoInvalidate();
        }

        private void Method0(CAMShapeTool? camshapeTool_0, bool bool_3 = true)
        {
            if (camshapeTool_0 == null)
            {
                return;
            }
            if (BevelShapeHelper.HasBevelCloseShape(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer, BevelCuttingType.Top))
            {
                Method3(camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer(), int_1, camshapeTool_0.UniqueID, bool_3);
                BevelOffset.CurrentCanvas = CurrentCanvas;
                _ = BevelOffset.Smethod_0(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer, bool_3: false, camshapeTool_0.UniqueID, bool_4: true);
                camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer().SetTopBevelCloseShape();
            }
            foreach (CloseShapeTool closedShapeInnerObject in camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects)
            {
                if (BevelShapeHelper.HasBevelCloseShape(closedShapeInnerObject, BevelCuttingType.Top))
                {
                    Method3(closedShapeInnerObject, int_1, camshapeTool_0.UniqueID, bool_3);
                    BevelOffset.CurrentCanvas = CurrentCanvas;
                    _ = BevelOffset.Smethod_0(closedShapeInnerObject, bool_3: false, camshapeTool_0.UniqueID, bool_4: true);
                    closedShapeInnerObject.SetTopBevelCloseShape();
                }
            }
        }

        private void Method_1(CAMShapeTool? camshapeTool_0)
        {
            if (camshapeTool_0 == null)
            {
                return;
            }
            if (BevelShapeHelper.HasBevelCloseShape(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer, BevelCuttingType.Bottom))
            {
                Method3(camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer(), int_1, camshapeTool_0.UniqueID);
                BevelOffset.CurrentCanvas = CurrentCanvas;
                _ = BevelOffset.Smethod_0(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer, bool_3: false, camshapeTool_0.UniqueID, bool_4: true);
                camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer().SetBottomBevelCloseShape();
            }
            foreach (CloseShapeTool closedShapeInnerObject in camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects)
            {
                if (BevelShapeHelper.HasBevelCloseShape(closedShapeInnerObject, BevelCuttingType.Bottom))
                {
                    Method3(closedShapeInnerObject, int_1, camshapeTool_0.UniqueID);
                    BevelOffset.CurrentCanvas = CurrentCanvas;
                    _ = BevelOffset.Smethod_0(closedShapeInnerObject, bool_3: false, camshapeTool_0.UniqueID, bool_4: true);
                    closedShapeInnerObject.SetBottomBevelCloseShape();
                }
            }
        }

        public void DeleteBothBevelForBevelCommand(CAMShapeTool camshapeTool0)
        {
            ArgumentNullException.ThrowIfNull(camshapeTool0);
            int_1 = 3;
            int_0 = 2;
            Method0(camshapeTool0, bool_3: false);
            Method_1(camshapeTool0);
            Method13(camshapeTool0);
        }

        private static bool Method2(CloseShapeTool closeShapeTool_0, int int_2)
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

        private void Method3(CloseShapeTool closeShapeTool_0, int int_2, string string_1, bool bool_3 = true)
        {
            if (bool_3)
            {
                CloseShapeTool closeShapeTool = ShapeHelper.CloneCloseShapeWithSameId(closeShapeTool_0, bool0: true);
                List<IDrawObject> drawingObjects = closeShapeTool.CloseShapeParam.DrawingObjects;
                CloseShapeTool? topBevelCloseShape = closeShapeTool.TopBevelCloseShape;
                CloseShapeTool? bottomBevelCloseShape = closeShapeTool.BottomBevelCloseShape;
                CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoBevelContourOffset(string_1, closeShapeTool_0.Id, topBevelCloseShape, bottomBevelCloseShape, drawingObjects));
            }
            foreach (IDrawObject drawingObject in closeShapeTool_0.CloseShapeParam.DrawingObjects)
            {
                Method4(drawingObject, closeShapeTool_0, int_2, string_1);
            }
        }

        private void Method4(IDrawObject idrawObject_0, CloseShapeTool closeShapeTool_0, int int_2, string string_1, bool bool_3 = false)
        {
            if (bool_3)
            {
                CloseShapeTool closeShapeTool = ShapeHelper.CloneCloseShapeWithSameId(closeShapeTool_0, bool0: true);
                List<IDrawObject> drawingObjects = closeShapeTool.CloseShapeParam.DrawingObjects;
                CloseShapeTool? topBevelCloseShape = closeShapeTool.TopBevelCloseShape;
                CloseShapeTool? bottomBevelCloseShape = closeShapeTool.BottomBevelCloseShape;
                CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoBevelContourOffset(string_1, closeShapeTool_0.Id, topBevelCloseShape, bottomBevelCloseShape, drawingObjects));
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
                        idrawObject_0.BevelObjects.TopBevelAttachedObjects = [];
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
                            idrawObject_0.BevelObjects.BottomBevelAttachedObjects = [];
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
                        idrawObject_0.BevelObjects.BottomBevelAttachedObjects = [];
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
                            idrawObject_0.BevelObjects.TopBevelAttachedObjects = [];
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
                    idrawObject_0.BevelObjects.TopBevelAttachedObjects = [];
                    idrawObject_0.BevelObjects.BottomBevelObject = null;
                    idrawObject_0.BevelObjects.BottomBevelAttachedObjects = [];
                    idrawObject_0.BevelOperationMode = CommonEnums.BevelOperationMode.Normal;
                    break;
                default:
                    break;
            }
            if (int_0 == 0)
            {
                idrawObject_0.ShapeParam.Bevel.AppliedOn = 0;
            }
            Method5(idrawObject_0, closeShapeTool_0, int_2);
        }

        private static void Method5(IDrawObject idrawObject_0, CloseShapeTool closeShapeTool_0, int int_2)
        {
            if (idrawObject_0.ShapeParam.IsGenerated)
            {
                return;
            }
            List<IDrawObject> list = [.. closeShapeTool_0.CloseShapeParam.DrawingObjects.Where(drawObject => drawObject.ShapeParam.IsGeneratedObject())];
            if (list.IsNullOrEmpty())
            {
                list = [.. closeShapeTool_0.CloseShapeParam.DrawingObjects.Where(drawObject => drawObject.ShapeParam.IsReplacementObject)];
                if (list.IsNullOrEmpty())
                {
                    return;
                }
            }
            UnitPoint startPoint = ShapeHelper.GetStartPoint(idrawObject_0);
            UnitPoint endPoint = ShapeHelper.GetEndPoint(idrawObject_0);
            List<IDrawObject> list2 = [];
            List<IDrawObject> list3 = [];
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
                            item.BevelObjects.TopBevelAttachedObjects = [];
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
                            item.BevelObjects.BottomBevelAttachedObjects = [];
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
                            item.BevelObjects.TopBevelAttachedObjects = [];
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
                            item.BevelObjects.BottomBevelAttachedObjects = [];
                        }
                        break;
                    default:
                        break;
                }
            }
            Method6(closeShapeTool_0, list2, list3);
        }

        private static void Method6(CloseShapeTool closeShapeTool_0, List<IDrawObject> list_0, List<IDrawObject> list_1)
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
                                    _ = drawingObject.BevelObjects.TopBevelAttachedObjects.Remove(drawObject);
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
                                _ = drawingObject2.BevelObjects.BottomBevelAttachedObjects.Remove(drawObject2);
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

        private static void Method7(CamCanvas wpfcamCanvas_0, CloseShapeTool closeShapeTool_0, int int_2)
        {
            if (wpfcamCanvas_0.ToolPath.Count == 0)
            {
                return;
            }
            switch (int_2)
            {
                case 0:
                    Method8(wpfcamCanvas_0, closeShapeTool_0, BevelCuttingType.Top);
                    break;
                case 2:
                    Method8(wpfcamCanvas_0, closeShapeTool_0, BevelCuttingType.Bottom);
                    break;
                case 3:
                    Method8(wpfcamCanvas_0, closeShapeTool_0, BevelCuttingType.Top);
                    Method8(wpfcamCanvas_0, closeShapeTool_0, BevelCuttingType.Bottom);
                    break;
                default:
                    break;
            }
            if (Method9(closeShapeTool_0))
            {
                LeadPoint? leadPoint = wpfcamCanvas_0.ToolPath.FindLeadPoint(closeShapeTool_0);
                if (leadPoint != null)
                {
                    _ = wpfcamCanvas_0.ToolPath.Remove(leadPoint);
                }
            }
        }

        private static void Method8(CamCanvas wpfcamCanvas_0, CloseShapeTool closeShapeTool_0, BevelCuttingType bevelCuttingType_0)
        {
            CloseShapeTool? bevelCloseShape = BevelShapeHelper.GetBevelCloseShape(closeShapeTool_0, bevelCuttingType_0);
            if (bevelCloseShape == null)
            {
                return;
            }
            LeadPoint? leadPoint = null;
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
                            _ = wpfcamCanvas_0.ToolPath.Remove(leadPoint);
                            break;
                        }
                    }
                }
            }
            leadPoint = wpfcamCanvas_0.ToolPath.FindLeadPointByCloseShapeID(closeShapeTool_0, BevelCuttingType.Side);
            if (leadPoint is not null and LastCutCloseShapeLeadPoint)
            {
                LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint = (LastCutCloseShapeLeadPoint)leadPoint.Clone();
                _ = lastCutCloseShapeLeadPoint.LastCutEdgeLeadPoints.RemoveAll(lastCutEdgeLeadPoint_0 => lastCutEdgeLeadPoint_0.Type == bevelCuttingType_0);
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
                    _ = wpfcamCanvas_0.ToolPath.Remove(leadPoint);
                }
                else
                {
                    _ = wpfcamCanvas_0.ToolPath.Remove(leadPoint);
                    wpfcamCanvas_0.ToolPath.Add(lastCutCloseShapeLeadPoint);
                }
            }
            leadPoint = wpfcamCanvas_0.ToolPath.FindLeadPointByCloseShapeID(bevelCloseShape.Id, bevelCuttingType_0);
            if (leadPoint != null)
            {
                _ = wpfcamCanvas_0.ToolPath.Remove(leadPoint);
            }
        }

        private static bool Method9(CloseShapeTool? closeShapeTool_0)
        {
            if (closeShapeTool_0 == null)
            {
                return false;
            }
            if (!MicroJointHelper.HasMicroJoint(closeShapeTool_0))
            {
                return false;
            }
            List<IDrawObject> source = [.. closeShapeTool_0.CloseShapeParam.DrawingObjects.Where(idrawObject_0 => idrawObject_0.OperationMode.Mode == CommonEnums.EOperationMode.MicroJoint)];
            return source.Any(MicroJointHelper.IsMicroJointUsedForBevel);
        }

        public override bool CanExecute()
        {
            return CurrentCanvas != null;
        }

        private void Method10(CamCanvas wpfcamCanvas_0, bool bool_3)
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

        private bool Method11(CamCanvas wpfcamCanvas_0, CAMShapeTool camshapeTool_0, int int_2)
        {
            try
            {
                Method7(wpfcamCanvas_0, camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer(), int_1);
                foreach (CloseShapeTool closedShapeInnerObject in camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects)
                {
                    Method7(wpfcamCanvas_0, closedShapeInnerObject, int_1);
                }
                switch (int_2)
                {
                    case 0:
                        Method0(camshapeTool_0);
                        break;
                    case 2:
                        Method_1(camshapeTool_0);
                        break;
                    case 3:
                        Method0(camshapeTool_0);
                        Method_1(camshapeTool_0);
                        break;
                    case 1:
                        break;
                    default:
                        break;
                }
            }
            catch (Exception exception_) when (ErrorPolicy.IsRecoverable(exception_))
            {
                ExceptionHelper.LogError(exception_);
                return false;
            }
            return true;
        }

        private List<string> Method_12(List<CAMShapeTool> list_0, CAMShapeTool camshapeTool_0, bool bool_3, int int_2, CamCanvas wpfcamCanvas_0)
        {
            List<string> list = [];
            for (int i = 0; i < list_0.Count; i++)
            {
                CAMShapeTool cAMShapeTool = list_0[i];
                try
                {
                    if (BevelShapeHelper.IsValidPart(cAMShapeTool, camshapeTool_0, bool_3) && Method11(wpfcamCanvas_0, cAMShapeTool, int_2))
                    {
                        Method13(cAMShapeTool);
                        if (!list.Contains(cAMShapeTool.UniqueID))
                        {
                            list.Add(cAMShapeTool.UniqueID);
                        }
                    }
                }
                catch (Exception exception_) when (ErrorPolicy.IsRecoverable(exception_))
                {
                    ExceptionHelper.LogError(exception_);
                }
            }
            return list;
        }

        private void Method13(CAMShapeTool camshapeTool_0)
        {
            BevelShapeHelper.EnableSideCutting(camshapeTool_0);
            if (BevelShapeHelper.HasBevelParameters(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer))
            {
                if (LoopHelper.HasLoops(camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer()))
                {
                    LoopHelper.CreateLoopsAutomaticOnBevelOperation(CurrentCanvas, camshapeTool_0);
                }
            }
            else
            {
                bool flag;
                if (flag = LoopHelper.HasLoops(camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer()))
                {
                    ShapeHelper.ConvertArcToCurve(camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects, bool0: true);
                    _ = LoopHelper.DeleteLoopsAutomatic(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer);
                }
                GeneratedCurveAddRemoveHelper.AddGeneratedCurvesExtended(camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer(), CurrentCanvas.ConfigurationSettings.CuttingOffset);
                BevelShapeHelper.Smethod21(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer);
                if (flag)
                {
                    LoopSetting loopSetting = Configuration.GetConfiguration().LoopSetting;
                    List<CAMShapeTool> list_ = [.. from cAMShapeTool in ((CamCanvas)CurrentCanvas).GetCamShapes()
                                                where cAMShapeTool.UniqueID != camshapeTool_0.UniqueID
                                                select cAMShapeTool];
                    CloseShapeTool closedShapeOuterLayer = camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer();
                    List<IDrawObject> collection = ShapeHelper.ArrangeShapesInContinuousOrder(closedShapeOuterLayer.CloseShapeParam.DrawingObjects, CommonEnums.EArc3PDirection.kCW, bool0: true);
                    closedShapeOuterLayer.CloseShapeParam.DrawingObjects.Clear();
                    closedShapeOuterLayer.CloseShapeParam.DrawingObjects.AddRange(collection);
                    _ = LoopHelper.CreateLoopsAutomatic(closedShapeOuterLayer, loopSetting, list_);
                    ShapeHelper.ConvertCurveToArc(closedShapeOuterLayer.CloseShapeParam.DrawingObjects, bool0: true);
                }
            }
            camshapeTool_0.UpdateMeasurementsAndLocation();
            camshapeTool_0.SetDirtyFlagOn();
        }

        private void Method14(CommonEnums.ApplyOperationMode applyOperationMode_0, CAMShapeTool camshapeTool_0, List<string> list_0, int int_2, CamCanvas wpfcamCanvas_0)
        {
            CloseShapeBevelShapeIndexMapping = [];
            InnerCloseShapeBevelShapeIndexMapping = [];
            Dictionary<CloseShapeTool, List<IDrawObject>> dictionary_ = BevelOffset.Smethod15(camshapeTool_0, list_0);
            Method21(dictionary_);
            switch (applyOperationMode_0)
            {
                case CommonEnums.ApplyOperationMode.OnlyCurrentPart:
                    if (Method15(camshapeTool_0, int_2, wpfcamCanvas_0))
                    {
                        Method13(camshapeTool_0);
                    }
                    break;
                case CommonEnums.ApplyOperationMode.SamePositionParts:
                    if (Method15(camshapeTool_0, int_2, wpfcamCanvas_0))
                    {
                        _ = Method16(camshapeTool_0, int_2, wpfcamCanvas_0);
                        Method13(camshapeTool_0);
                        List<CAMShapeTool> list_2 = [.. from cAMShapeTool in CurrentCanvas.DataModel.ActiveDrawingObjects.OfType<CAMShapeTool>()
                                                     where cAMShapeTool.UniqueID != camshapeTool_0.UniqueID
                                                     select cAMShapeTool];
                        _ = Method18(list_2, camshapeTool_0, bool_3: true, int_2, wpfcamCanvas_0);
                    }
                    break;
                case CommonEnums.ApplyOperationMode.AllIdenticalParts:
                    if (Method15(camshapeTool_0, int_2, wpfcamCanvas_0))
                    {
                        _ = Method16(camshapeTool_0, int_2, wpfcamCanvas_0);
                        Method13(camshapeTool_0);
                        List<CAMShapeTool> list_1 = [.. from cAMShapeTool in CurrentCanvas.DataModel.ActiveDrawingObjects.OfType<CAMShapeTool>()
                                                     where cAMShapeTool.UniqueID != camshapeTool_0.UniqueID
                                                     select cAMShapeTool];
                        _ = Method18(list_1, camshapeTool_0, bool_3: false, int_2, wpfcamCanvas_0);
                    }
                    break;
                case CommonEnums.ApplyOperationMode.Cancel:
                    break;
                default:
                    break;
            }
        }

        private bool Method15(CAMShapeTool camshapeTool_0, int int_2, CamCanvas wpfcamCanvas_0)
        {
            CloseShapeTool? closeShapeTool = null;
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
                    _ = value.Select(keyValuePair_0 => keyValuePair_0.Value.Id).ToList();
                    List<IDrawObject> list = [.. value.Select(keyValuePair_0 => keyValuePair_0.Value)];
                    if (!Method2(closeShapeTool, int_2))
                    {
                        continue;
                    }
                    Method7(wpfcamCanvas_0, closeShapeTool, int_2);
                    foreach (IDrawObject item2 in list)
                    {
                        Method4(item2, closeShapeTool, int_2, camshapeTool_0.UniqueID, bool_3: true);
                    }
                    bool flag = true;
                    bool flag2 = true;
                    if (int_2 is 0 or 2)
                    {
                        BevelCuttingType bevelCuttingType = BevelCuttingType.Top;
                        if (int_2 == 2)
                        {
                            bevelCuttingType = BevelCuttingType.Bottom;
                        }
                        BevelShapeHelper.UpdateOffsetBevelProperty(closeShapeTool, bevelCuttingType, bool1: true);
                        switch (bevelCuttingType)
                        {
                            case BevelCuttingType.Top:
                                if (closeShapeTool.CloseShapeParam.DrawingObjects.Any(idrawObject_0 => idrawObject_0.ShapeParam.Bevel != null && idrawObject_0.ShapeParam.Bevel.OffsetBottomBevel))
                                {
                                    BevelShapeHelper.UpdateOffsetBevelProperty(closeShapeTool, BevelCuttingType.Bottom, bool1: true);
                                }
                                else
                                {
                                    flag2 = false;
                                }
                                break;
                            case BevelCuttingType.Bottom:
                                if (closeShapeTool.CloseShapeParam.DrawingObjects.Any(idrawObject_0 => idrawObject_0.ShapeParam.Bevel != null && idrawObject_0.ShapeParam.Bevel.OffsetTopBevel))
                                {
                                    BevelShapeHelper.UpdateOffsetBevelProperty(closeShapeTool, BevelCuttingType.Top, bool1: true);
                                }
                                else
                                {
                                    flag = false;
                                }
                                break;
                            case BevelCuttingType.Side:
                            default:
                                break;
                        }
                    }
                    if (int_2 == 3)
                    {
                        BevelShapeHelper.UpdateOffsetBevelProperty(closeShapeTool, BevelCuttingType.Top, bool1: true);
                        BevelShapeHelper.UpdateOffsetBevelProperty(closeShapeTool, BevelCuttingType.Bottom, bool1: true);
                    }
                    BevelOffset.CurrentCanvas = CurrentCanvas;
                    _ = BevelOffset.Smethod_0(closeShapeTool, bool_3: false, camshapeTool_0.UniqueID, bool_4: true);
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
            catch (Exception exception_) when (ErrorPolicy.IsRecoverable(exception_))
            {
                ExceptionHelper.LogError(exception_);
                return false;
            }
            return true;
        }

        private bool Method16(CAMShapeTool camshapeTool_0, int int_2, CamCanvas wpfcamCanvas_0)
        {
            CloseShapeTool closeShapeTool;
            try
            {
                Dictionary<CloseShapeTool, List<string>> dictionary = [];
                foreach (KeyValuePair<CloseShapeTool, Dictionary<IDrawObject, UnitPoint>> item in InnerCloseShapeBevelShapeIndexMapping)
                {
                    closeShapeTool = item.Key;
                    Dictionary<IDrawObject, UnitPoint> value = item.Value;
                    _ = new List<IDrawObject>();
                    if (closeShapeTool.IsOuterShape)
                    {
                        continue;
                    }
                    List<UnitPoint> list = Method27(value, camshapeTool_0, camshapeTool_0);
                    List<string> list2 = Method28(closeShapeTool, list, closeShapeTool);
                    if (!list2.IsNullOrEmpty() && !dictionary.ContainsKey(closeShapeTool))
                    {
                        dictionary[closeShapeTool] = list2;
                    }
                    List<CloseShapeTool>? list_ = ShapeHelper.GetOtherInnerContours(camshapeTool_0, closeShapeTool, BevelCuttingType.Side);
                    List<CloseShapeTool>? list3 = ShapeHelper.ApplyRotationToInnerContours(camshapeTool_0, list_, BevelCuttingType.Side);
                    if (!list3.IsNullOrEmpty())
                    {
                        Dictionary<CloseShapeTool, List<string>>? dictionary2 = Method24(list3, list, closeShapeTool);
                        if (!dictionary2.IsNullOrEmpty())
                        {
                            foreach (KeyValuePair<CloseShapeTool, List<string>> item2 in dictionary2)
                            {
                                CloseShapeTool key = item2.Key;
                                if (!dictionary.TryGetValue(key, out List<string>? list4))
                                {
                                    list4 = item2.Value;
                                    dictionary[key] = list4;
                                    continue;
                                }

                                list4.AddRange(item2.Value);
                                dictionary[key] = list4;
                            }
                        }
                    }
                    ShapeHelper.ResetRotationAngles(list_);
                }
                if (dictionary.Count > 0)
                {
                    return Method19(camshapeTool_0.UniqueID, dictionary, int_2, wpfcamCanvas_0);
                }
            }
            catch (Exception caught) when (ErrorPolicy.IsRecoverable(caught))
            {
                return false;
            }
            return true;
        }

        private List<string> Method18(List<CAMShapeTool> list_0, CAMShapeTool camshapeTool_0, bool bool_3, int int_2, CamCanvas wpfcamCanvas_0)
        {
            List<string> list = [];
            for (int i = 0; i < list_0.Count; i++)
            {
                CAMShapeTool cAMShapeTool = list_0[i];
                try
                {
                    if (!BevelShapeHelper.IsValidPart(cAMShapeTool, camshapeTool_0, bool_3))
                    {
                        continue;
                    }
                    CloseShapeTool? closeShapeTool_0 = null;
                    foreach (KeyValuePair<CloseShapeTool, Dictionary<int, IDrawObject>> item in CloseShapeBevelShapeIndexMapping)
                    {
                        closeShapeTool_0 = item.Key;
                        Dictionary<int, IDrawObject> value = item.Value;
                        _ = new List<IDrawObject>();
                        Dictionary<CloseShapeTool, List<string>>? dictionary = [];
                        _ = value.Select(keyValuePair_0 => keyValuePair_0.Value).ToList();
                        List<CloseShapeTool> list2 = [cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer()];
                        List<CloseShapeTool> list_1 = list2;
                        dictionary = Method23(list_1, value);
                        if ((dictionary ?? throw new UnreachableException("dictionary has no value.")).Count > 0 && Method19(cAMShapeTool.UniqueID, dictionary, int_2, wpfcamCanvas_0))
                        {
                            Method13(cAMShapeTool);
                        }
                    }
                    foreach (KeyValuePair<CloseShapeTool, Dictionary<IDrawObject, UnitPoint>> item2 in InnerCloseShapeBevelShapeIndexMapping)
                    {
                        closeShapeTool_0 = item2.Key;
                        Dictionary<IDrawObject, UnitPoint> value2 = item2.Value;
                        Dictionary<CloseShapeTool, List<string>> dictionary2 = [];
                        _ = value2.Select(keyValuePair_0 => keyValuePair_0.Key.Id).ToList();
                        if (!closeShapeTool_0.IsOuterShape)
                        {
                            CloseShapeTool? closeShapeTool = cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects.FirstOrDefault(closeShapeTool2 => closeShapeTool2.FamilyId == closeShapeTool_0.FamilyId);
                            List<UnitPoint> list_2 = Method27(value2, camshapeTool_0, cAMShapeTool);
                            List<string> list3 = Method28(closeShapeTool ?? throw new UnreachableException("closeShapeTool has no value."), list_2, closeShapeTool);
                            if (!list3.IsNullOrEmpty() && !dictionary2.ContainsKey(closeShapeTool))
                            {
                                dictionary2[closeShapeTool] = list3;
                            }
                            List<CloseShapeTool>? list_3 = ShapeHelper.GetOtherInnerContours(camshapeTool_0, closeShapeTool_0, BevelCuttingType.Side);
                            List<CloseShapeTool>? list4 = ShapeHelper.ApplyRotationToInnerContours(cAMShapeTool, list_3, BevelCuttingType.Side);
                            if (!list4.IsNullOrEmpty())
                            {
                                list_2 = Method27(value2, camshapeTool_0, cAMShapeTool);
                                Dictionary<CloseShapeTool, List<string>>? dictionary3 = Method24(list4, list_2, closeShapeTool);
                                if (!dictionary3.IsNullOrEmpty())
                                {
                                    foreach (KeyValuePair<CloseShapeTool, List<string>> item3 in dictionary3)
                                    {
                                        CloseShapeTool key = item3.Key;
                                        if (!dictionary2.TryGetValue(key, out List<string>? list5))
                                        {
                                            list5 = item3.Value;
                                            dictionary2[key] = list5;
                                            continue;
                                        }

                                        list5.AddRange(item3.Value);
                                        dictionary2[key] = list5;
                                    }
                                }
                            }
                            ShapeHelper.ResetRotationAngles(list_3);
                            ShapeHelper.ResetRotationAngles(list4);
                        }
                        if (dictionary2.Count > 0 && Method19(cAMShapeTool.UniqueID, dictionary2, int_2, wpfcamCanvas_0))
                        {
                            Method13(cAMShapeTool);
                        }
                    }
                    if (!list.Contains(cAMShapeTool.UniqueID))
                    {
                        list.Add(cAMShapeTool.UniqueID);
                    }
                }
                catch (Exception exception_) when (ErrorPolicy.IsRecoverable(exception_))
                {
                    ExceptionHelper.LogError(exception_);
                }
            }
            return list;
        }

        private bool Method19(string string_1, Dictionary<CloseShapeTool, List<string>> dictionary_2, int int_2, CamCanvas wpfcamCanvas_0)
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
                    IEnumerable<IDrawObject> enumerable = key.CloseShapeParam.DrawingObjects.Where(idrawObject_0 => list_0.Contains(idrawObject_0.Id));
                    if (!Method2(key, int_2))
                    {
                        continue;
                    }
                    Method7(wpfcamCanvas_0, key, int_2);
                    foreach (IDrawObject item2 in enumerable)
                    {
                        Method4(item2, key, int_2, string_1, bool_3: true);
                    }
                    bool flag = true;
                    bool flag2 = true;
                    if (int_2 is 0 or 2)
                    {
                        BevelCuttingType bevelCuttingType = BevelCuttingType.Top;
                        if (int_2 == 2)
                        {
                            bevelCuttingType = BevelCuttingType.Bottom;
                        }
                        BevelShapeHelper.UpdateOffsetBevelProperty(key, bevelCuttingType, bool1: true);
                        switch (bevelCuttingType)
                        {
                            case BevelCuttingType.Top:
                                if (key.CloseShapeParam.DrawingObjects.Any(idrawObject_0 => idrawObject_0.ShapeParam.Bevel != null && idrawObject_0.ShapeParam.Bevel.OffsetBottomBevel))
                                {
                                    BevelShapeHelper.UpdateOffsetBevelProperty(key, BevelCuttingType.Bottom, bool1: true);
                                }
                                else
                                {
                                    flag2 = false;
                                }
                                break;
                            case BevelCuttingType.Bottom:
                                if (key.CloseShapeParam.DrawingObjects.Any(idrawObject_0 => idrawObject_0.ShapeParam.Bevel != null && idrawObject_0.ShapeParam.Bevel.OffsetTopBevel))
                                {
                                    BevelShapeHelper.UpdateOffsetBevelProperty(key, BevelCuttingType.Top, bool1: true);
                                }
                                else
                                {
                                    flag = false;
                                }
                                break;
                            case BevelCuttingType.Side:
                            default:
                                break;
                        }
                    }
                    if (int_2 == 3)
                    {
                        BevelShapeHelper.UpdateOffsetBevelProperty(key, BevelCuttingType.Top, bool1: true);
                        BevelShapeHelper.UpdateOffsetBevelProperty(key, BevelCuttingType.Bottom, bool1: true);
                    }
                    BevelOffset.CurrentCanvas = CurrentCanvas;
                    _ = BevelOffset.Smethod_0(key, bool_3: false, string_1, bool_4: true);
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
            catch (Exception exception_) when (ErrorPolicy.IsRecoverable(exception_))
            {
                ExceptionHelper.LogError(exception_);
                return false;
            }
            return true;
        }

        private static Dictionary<int, IDrawObject> Method20(CloseShapeTool closeShapeTool_0, List<string> list_0)
        {
            Dictionary<int, IDrawObject> dictionary = [];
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

        private void Method21(Dictionary<CloseShapeTool, List<IDrawObject>> dictionary_2)
        {
            _ = new Dictionary<CloseShapeTool, Dictionary<int, IDrawObject>>();
            foreach (KeyValuePair<CloseShapeTool, List<IDrawObject>> item in dictionary_2)
            {
                CloseShapeTool key = item.Key;
                List<string> list_ = [.. item.Value.Select(idrawObject_0 => idrawObject_0.Id)];
                dynamic val;
                if (key.IsOuterShape)
                {
                    val = new Dictionary<int, IDrawObject>();
                    val = Method20(key, list_);
                }
                else
                {
                    val = new Dictionary<IDrawObject, UnitPoint>();
                    val = Method22(key, list_);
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

        private static Dictionary<IDrawObject, UnitPoint> Method22(CloseShapeTool closeShapeTool_0, List<string> list_0)
        {
            Dictionary<IDrawObject, UnitPoint> dictionary = [];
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

        private static Dictionary<CloseShapeTool, List<string>>? Method23(List<CloseShapeTool> list_0, Dictionary<int, IDrawObject> dictionary_2)
        {
            if (list_0.IsNullOrEmpty())
            {
                return null;
            }
            Dictionary<CloseShapeTool, List<string>> dictionary = [];
            List<string> list = [];
            for (int i = 0; i < list_0.Count; i++)
            {
                List<string> list2 = [];
                CloseShapeTool closeShapeTool = list_0[i];
                List<string> list3 = Method25(closeShapeTool, dictionary_2);
                if (!list3.IsNullOrEmpty())
                {
                    list2.AddRange(list3);
                }
                if (!list2.IsNullOrEmpty())
                {
                    List<string> list4 = [.. list2.Except(list)];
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

        private Dictionary<CloseShapeTool, List<string>>? Method24(List<CloseShapeTool> list_0, List<UnitPoint> list_1, CloseShapeTool closeShapeTool_0)
        {
            if (list_0.IsNullOrEmpty())
            {
                return null;
            }
            Dictionary<CloseShapeTool, List<string>> dictionary = [];
            List<string> list = [];
            for (int i = 0; i < list_0.Count; i++)
            {
                List<string> list2 = [];
                CloseShapeTool closeShapeTool = list_0[i];
                List<string> list3 = Method28(closeShapeTool, list_1, closeShapeTool_0);
                if (!list3.IsNullOrEmpty())
                {
                    list2.AddRange(list3);
                }
                if (!list2.IsNullOrEmpty())
                {
                    List<string> list4 = [.. list2.Except(list)];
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

        private static List<string> Method25(CloseShapeTool closeShapeTool_0, Dictionary<int, IDrawObject> dictionary_2)
        {
            List<IDrawObject> drawingObjects = closeShapeTool_0.CloseShapeParam.DrawingObjects;
            List<string> list = [];
            for (int i = 0; i < drawingObjects.Count; i++)
            {
                IDrawObject drawObject = drawingObjects[i];
                if (dictionary_2.TryGetValue(i, out IDrawObject? drawObject2))
                {
                    if (drawObject2 != null && drawObject2.ObjectType == drawObject.ObjectType)
                    {
                        list.Add(drawObject.Id);
                    }
                }
            }
            return list;
        }

        private static bool Method26(List<IDrawObject> list_0)
        {
            return !list_0.IsNullOrEmpty() && list_0.Any(idrawObject_0 => idrawObject_0.ShapeParam.HasBevel());
        }

        private static List<UnitPoint> Method27(Dictionary<IDrawObject, UnitPoint> dictionary_2, CAMShapeTool camshapeTool_0, CAMShapeTool camshapeTool_1)
        {
            Configuration configuration = Configuration.GetConfiguration();
            List<UnitPoint> list = [];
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
                        default:
                            break;
                    }
                }
                UnitPoint item = LeadHelper.MapPointBetweenParts(camshapeTool_0, camshapeTool_1, centerOfGravityPoint, value, unitPoint_, unitPoint_2, unitPoint_3, unitPoint_4, num);
                list.Add(item);
            }
            return list;
        }

        private List<string> Method28(CloseShapeTool closeShapeTool_0, List<UnitPoint> list_0, CloseShapeTool closeShapeTool_1)
        {
            List<IDrawObject> drawingObjects = closeShapeTool_0.CloseShapeParam.DrawingObjects;
            _ = ((CamCanvas)CurrentCanvas).CoOrdinateSys.GetHitWidth();
            double hitWidth = 0.1;
            List<string> list = [];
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
                    Tuple<int, IDrawObject>? tuple = ShapeHelper.FindNearestShapeSegment(drawingObjects, unitPoint4, hitWidth);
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

        private void Method29()
        {
            CamCanvas wPFCamCanvas = CurrentCanvas as CamCanvas ?? throw new UnreachableException("wPFCamCanvas has no value.");
            Method10(wPFCamCanvas, bool_3: true);
            wPFCamCanvas.IsBevelEdgeSelectionModeOn = false;
            wPFCamCanvas.CurrentBevelCamShapeId = string.Empty;
            wPFCamCanvas.IsBevelEdgeSelectionModeOn = true;
        }

    }
}
