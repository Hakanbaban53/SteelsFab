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
            CAMShapeTool? camShape = null;
            List<string> edgeIds = [];
            switch (CurrentCommandStatusExtended)
            {
                case CommandEnums.CommandStatusExtended.Step1:
                    if (CurrentCanvas.DataModel.SelectedCount == 0)
                    {
                        Method10(camCanvas ?? throw new UnreachableException("camCanvas has no value."), isBevelEdgeSelectionModeOn: true);
                        camCanvas.IsBevelEdgeSelectionModeOn = true;
                        return;
                    }
                    if ((camCanvas ?? throw new UnreachableException("camCanvas has no value.")).DataModel.SelectedCount > 1)
                    {
                        camCanvas.IsBevelEdgeSelectionModeOn = false;
                        Method10(camCanvas, isBevelEdgeSelectionModeOn: false);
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
                        camShape = cAMShapeTool;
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
                camShape = (from cAMShapeTool2 in camCanvas.DataModel.ActiveDrawingObjects.OfType<CAMShapeTool>()
                            where cAMShapeTool2.UniqueID == camCanvas.CurrentBevelCamShapeId
                            select cAMShapeTool2).FirstOrDefault();
                camCanvas.DataModel.SelectedObjects.ToList().ForEach(drawObject =>
                {
                    edgeIds.Add(drawObject.Id);
                });
                int_0 = 0;
            }
            else
            {
                camShape = camCanvas.DataModel.SelectedObjects.First() as CAMShapeTool;
                if (!BevelShapeHelper.HasAnyBevelCloseShape(camShape))
                {
                    Method29();
                    await CurrentCanvas.ShowCommandMessage(CurrentCanvas.GetUIMessage("BEVEL_IS_REQUIRE_TO_PERFORM_DELETE_BEVEL"), CurrentCanvas.GetUIMessage("BEVEL"), MessageBoxIcon.Information).ConfigureAwait(true);
                    return;
                }
                int_0 = 2;
            }
            if (camShape == null)
            {
                Method10(camCanvas, isBevelEdgeSelectionModeOn);
                return;
            }
            string_0 = camShape.UniqueID;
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
                    Method14(form.Result, camShape, edgeIds, int_1, camCanvas);
                    break;
                case 2:
                    switch (form.Result)
                    {
                        case CommonEnums.ApplyOperationMode.OnlyCurrentPart:
                            if (Method11(camCanvas, camShape, int_1))
                            {
                                Method13(camShape);
                            }
                            break;
                        case CommonEnums.ApplyOperationMode.SamePositionParts:
                            if (Method11(camCanvas, camShape, int_1))
                            {
                                Method13(camShape);
                                List<CAMShapeTool> camShapes = [.. from cAMShapeTool2 in CurrentCanvas.DataModel.ActiveDrawingObjects.OfType<CAMShapeTool>()
                                                             where cAMShapeTool2.UniqueID != camShape.UniqueID
                                                             select cAMShapeTool2];
                                _ = Method_12(camShapes, camShape, bool_3: true, int_1, camCanvas);
                            }
                            break;
                        case CommonEnums.ApplyOperationMode.AllIdenticalParts:
                            if (Method11(camCanvas, camShape, int_1))
                            {
                                Method13(camShape);
                                List<CAMShapeTool> otherCamShapes = [.. from cAMShapeTool2 in CurrentCanvas.DataModel.ActiveDrawingObjects.OfType<CAMShapeTool>()
                                                             where cAMShapeTool2.UniqueID != camShape.UniqueID
                                                             select cAMShapeTool2];
                                _ = Method_12(otherCamShapes, camShape, bool_3: false, int_1, camCanvas);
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
            Method10(camCanvas, isBevelEdgeSelectionModeOn: false);
            CurrentCanvas.DoInvalidate();
        }

        private void Method0(CAMShapeTool? camShape, bool bool_3 = true)
        {
            if (camShape == null)
            {
                return;
            }
            if (BevelShapeHelper.HasBevelCloseShape(camShape.CAMShapeParam.ClosedShapeOuterLayer, BevelCuttingType.Top))
            {
                Method3(camShape.CAMShapeParam.RequireClosedShapeOuterLayer(), int_1, camShape.UniqueID, bool_3);
                BevelOffset.CurrentCanvas = CurrentCanvas;
                _ = BevelOffset.Smethod_0(camShape.CAMShapeParam.ClosedShapeOuterLayer, bool_3: false, camShape.UniqueID, bool_4: true);
                camShape.CAMShapeParam.RequireClosedShapeOuterLayer().SetTopBevelCloseShape();
            }
            foreach (CloseShapeTool closedShapeInnerObject in camShape.CAMShapeParam.ClosedShapeInnerObjects)
            {
                if (BevelShapeHelper.HasBevelCloseShape(closedShapeInnerObject, BevelCuttingType.Top))
                {
                    Method3(closedShapeInnerObject, int_1, camShape.UniqueID, bool_3);
                    BevelOffset.CurrentCanvas = CurrentCanvas;
                    _ = BevelOffset.Smethod_0(closedShapeInnerObject, bool_3: false, camShape.UniqueID, bool_4: true);
                    closedShapeInnerObject.SetTopBevelCloseShape();
                }
            }
        }

        private void Method_1(CAMShapeTool? camShape)
        {
            if (camShape == null)
            {
                return;
            }
            if (BevelShapeHelper.HasBevelCloseShape(camShape.CAMShapeParam.ClosedShapeOuterLayer, BevelCuttingType.Bottom))
            {
                Method3(camShape.CAMShapeParam.RequireClosedShapeOuterLayer(), int_1, camShape.UniqueID);
                BevelOffset.CurrentCanvas = CurrentCanvas;
                _ = BevelOffset.Smethod_0(camShape.CAMShapeParam.ClosedShapeOuterLayer, bool_3: false, camShape.UniqueID, bool_4: true);
                camShape.CAMShapeParam.RequireClosedShapeOuterLayer().SetBottomBevelCloseShape();
            }
            foreach (CloseShapeTool closedShapeInnerObject in camShape.CAMShapeParam.ClosedShapeInnerObjects)
            {
                if (BevelShapeHelper.HasBevelCloseShape(closedShapeInnerObject, BevelCuttingType.Bottom))
                {
                    Method3(closedShapeInnerObject, int_1, camShape.UniqueID);
                    BevelOffset.CurrentCanvas = CurrentCanvas;
                    _ = BevelOffset.Smethod_0(closedShapeInnerObject, bool_3: false, camShape.UniqueID, bool_4: true);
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

        private static bool Method2(CloseShapeTool closeShape, int int_2)
        {
            switch (int_2)
            {
                case 0:
                    return BevelShapeHelper.HasBevelCloseShape(closeShape, BevelCuttingType.Top);
                default:
                    return false;
                case 2:
                    return BevelShapeHelper.HasBevelCloseShape(closeShape, BevelCuttingType.Bottom);
                case 3:
                    if (BevelShapeHelper.HasBevelCloseShape(closeShape, BevelCuttingType.Top))
                    {
                        return true;
                    }
                    return BevelShapeHelper.HasBevelCloseShape(closeShape, BevelCuttingType.Bottom);
            }
        }

        private void Method3(CloseShapeTool closeShape, int int_2, string uniqueID, bool bool_3 = true)
        {
            if (bool_3)
            {
                CloseShapeTool closeShapeTool = ShapeHelper.CloneCloseShapeWithSameId(closeShape, bool0: true);
                List<IDrawObject> drawingObjects = closeShapeTool.CloseShapeParam.DrawingObjects;
                CloseShapeTool? topBevelCloseShape = closeShapeTool.TopBevelCloseShape;
                CloseShapeTool? bottomBevelCloseShape = closeShapeTool.BottomBevelCloseShape;
                CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoBevelContourOffset(uniqueID, closeShape.Id, topBevelCloseShape, bottomBevelCloseShape, drawingObjects));
            }
            foreach (IDrawObject drawingObject in closeShape.CloseShapeParam.DrawingObjects)
            {
                Method4(drawingObject, closeShape, int_2, uniqueID);
            }
        }

        private void Method4(IDrawObject drawObject, CloseShapeTool closeShape, int int_2, string uniqueID, bool bool_3 = false)
        {
            if (bool_3)
            {
                CloseShapeTool closeShapeTool = ShapeHelper.CloneCloseShapeWithSameId(closeShape, bool0: true);
                List<IDrawObject> drawingObjects = closeShapeTool.CloseShapeParam.DrawingObjects;
                CloseShapeTool? topBevelCloseShape = closeShapeTool.TopBevelCloseShape;
                CloseShapeTool? bottomBevelCloseShape = closeShapeTool.BottomBevelCloseShape;
                CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoBevelContourOffset(uniqueID, closeShape.Id, topBevelCloseShape, bottomBevelCloseShape, drawingObjects));
            }
            if (drawObject.ShapeParam.Bevel == null)
            {
                return;
            }
            switch (int_2)
            {
                case 0:
                    {
                        drawObject.ShapeParam.Bevel.SideHeight += drawObject.ShapeParam.Bevel.TopHeight;
                        bool flag2 = drawObject.ShapeParam.Bevel.TopAngle > 0.0 && drawObject.ShapeParam.Bevel.TopHeight > 0.0;
                        drawObject.ShapeParam.Bevel.OffsetTopBevel = true;
                        drawObject.ShapeParam.Bevel.TopAngle = 0.0;
                        drawObject.ShapeParam.Bevel.TopHeight = 0.0;
                        drawObject.BevelObjects.TopBevelObject = null;
                        drawObject.BevelObjects.TopBevelAttachedObjects = [];
                        if (drawObject.ShapeParam.Bevel.BottomAngle != 0.0 && drawObject.ShapeParam.Bevel.BottomHeight != 0.0)
                        {
                            if (flag2)
                            {
                                drawObject.ShapeParam.Bevel.OffsetBottomBevel = true;
                            }
                        }
                        else
                        {
                            drawObject.BevelObjects.BottomBevelObject = null;
                            drawObject.BevelObjects.BottomBevelAttachedObjects = [];
                            drawObject.BevelOperationMode = CommonEnums.BevelOperationMode.Normal;
                        }
                        break;
                    }
                case 1:
                    drawObject.ShapeParam.Bevel.SideHeight = 0.0;
                    break;
                case 2:
                    {
                        drawObject.ShapeParam.Bevel.SideHeight += drawObject.ShapeParam.Bevel.BottomHeight;
                        bool flag = drawObject.ShapeParam.Bevel.BottomAngle > 0.0 && drawObject.ShapeParam.Bevel.BottomHeight > 0.0;
                        drawObject.ShapeParam.Bevel.OffsetBottomBevel = true;
                        drawObject.ShapeParam.Bevel.BottomAngle = 0.0;
                        drawObject.ShapeParam.Bevel.BottomHeight = 0.0;
                        drawObject.BevelObjects.BottomBevelObject = null;
                        drawObject.BevelObjects.BottomBevelAttachedObjects = [];
                        if (drawObject.ShapeParam.Bevel.TopAngle != 0.0 && drawObject.ShapeParam.Bevel.TopHeight != 0.0)
                        {
                            if (flag)
                            {
                                drawObject.ShapeParam.Bevel.OffsetTopBevel = true;
                            }
                        }
                        else
                        {
                            drawObject.BevelObjects.TopBevelObject = null;
                            drawObject.BevelObjects.TopBevelAttachedObjects = [];
                            drawObject.BevelOperationMode = CommonEnums.BevelOperationMode.Normal;
                        }
                        break;
                    }
                case 3:
                    drawObject.ShapeParam.Bevel.SideHeight += drawObject.ShapeParam.Bevel.TopHeight;
                    drawObject.ShapeParam.Bevel.SideHeight += drawObject.ShapeParam.Bevel.BottomHeight;
                    drawObject.ShapeParam.Bevel.TopAngle = 0.0;
                    drawObject.ShapeParam.Bevel.TopHeight = 0.0;
                    drawObject.ShapeParam.Bevel.BottomAngle = 0.0;
                    drawObject.ShapeParam.Bevel.BottomHeight = 0.0;
                    drawObject.BevelObjects.TopBevelObject = null;
                    drawObject.BevelObjects.TopBevelAttachedObjects = [];
                    drawObject.BevelObjects.BottomBevelObject = null;
                    drawObject.BevelObjects.BottomBevelAttachedObjects = [];
                    drawObject.BevelOperationMode = CommonEnums.BevelOperationMode.Normal;
                    break;
                default:
                    break;
            }
            if (int_0 == 0)
            {
                drawObject.ShapeParam.Bevel.AppliedOn = 0;
            }
            Method5(drawObject, closeShape, int_2);
        }

        private static void Method5(IDrawObject idrawObject_0, CloseShapeTool closeShape, int int_2)
        {
            if (idrawObject_0.ShapeParam.IsGenerated)
            {
                return;
            }
            List<IDrawObject> list = [.. closeShape.CloseShapeParam.DrawingObjects.Where(drawObject => drawObject.ShapeParam.IsGeneratedObject())];
            if (list.IsNullOrEmpty())
            {
                list = [.. closeShape.CloseShapeParam.DrawingObjects.Where(drawObject => drawObject.ShapeParam.IsReplacementObject)];
                if (list.IsNullOrEmpty())
                {
                    return;
                }
            }
            UnitPoint startPoint = ShapeHelper.GetStartPoint(idrawObject_0);
            UnitPoint endPoint = ShapeHelper.GetEndPoint(idrawObject_0);
            List<IDrawObject> firstDrawObjects = [];
            List<IDrawObject> secondDrawObjects = [];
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
                            firstDrawObjects.Add(ShapeHelper.CloneDrawingObjectWithSameId(item.BevelObjects.TopBevelObject));
                        }
                        if (idrawObject_0.BevelObjects.TopBevelAttachedObjects == null && item.BevelObjects.TopBevelAttachedObjects != null)
                        {
                            firstDrawObjects.AddRange(item.BevelObjects.TopBevelAttachedObjects.CloneWithSameId());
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
                            secondDrawObjects.Add(ShapeHelper.CloneDrawingObjectWithSameId(item.BevelObjects.BottomBevelObject));
                        }
                        if (idrawObject_0.BevelObjects.BottomBevelAttachedObjects == null && item.BevelObjects.BottomBevelAttachedObjects != null)
                        {
                            secondDrawObjects.AddRange(item.BevelObjects.BottomBevelAttachedObjects.CloneWithSameId());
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
                            firstDrawObjects.Add(ShapeHelper.CloneDrawingObjectWithSameId(item.BevelObjects.TopBevelObject));
                        }
                        if (idrawObject_0.BevelObjects.TopBevelAttachedObjects == null && item.BevelObjects.TopBevelAttachedObjects != null)
                        {
                            firstDrawObjects.AddRange(item.BevelObjects.TopBevelAttachedObjects.CloneWithSameId());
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
                            secondDrawObjects.Add(ShapeHelper.CloneDrawingObjectWithSameId(item.BevelObjects.BottomBevelObject));
                        }
                        if (idrawObject_0.BevelObjects.BottomBevelAttachedObjects == null && item.BevelObjects.BottomBevelAttachedObjects != null)
                        {
                            secondDrawObjects.AddRange(item.BevelObjects.BottomBevelAttachedObjects.CloneWithSameId());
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
            Method6(closeShape, firstDrawObjects, secondDrawObjects);
        }

        private static void Method6(CloseShapeTool closeShape, List<IDrawObject> firstDrawObjects, List<IDrawObject> secondDrawObjects)
        {
            if (firstDrawObjects != null && firstDrawObjects.Count > 0)
            {
                foreach (IDrawObject item in firstDrawObjects)
                {
                    foreach (IDrawObject drawingObject in closeShape.CloseShapeParam.DrawingObjects)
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
            if (secondDrawObjects == null || secondDrawObjects.Count <= 0)
            {
                return;
            }
            foreach (IDrawObject otherDrawObject in secondDrawObjects)
            {
                foreach (IDrawObject drawingObject2 in closeShape.CloseShapeParam.DrawingObjects)
                {
                    if (drawingObject2.BevelObjects == null)
                    {
                        continue;
                    }
                    if (drawingObject2.BevelObjects.BottomBevelObject == null || !(drawingObject2.BevelObjects.BottomBevelObject.Id == otherDrawObject.Id))
                    {
                        bool flag2 = false;
                        if (drawingObject2.BevelObjects.BottomBevelAttachedObjects == null)
                        {
                            continue;
                        }
                        for (int j = 0; j < drawingObject2.BevelObjects.BottomBevelAttachedObjects.ToList().Count; j++)
                        {
                            IDrawObject thirdDrawObject = drawingObject2.BevelObjects.BottomBevelAttachedObjects[j];
                            if (!(otherDrawObject.Id != thirdDrawObject.Id))
                            {
                                _ = drawingObject2.BevelObjects.BottomBevelAttachedObjects.Remove(thirdDrawObject);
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

        private static void Method7(CamCanvas camCanvas, CloseShapeTool closeShape, int int_2)
        {
            if (camCanvas.ToolPath.Count == 0)
            {
                return;
            }
            switch (int_2)
            {
                case 0:
                    Method8(camCanvas, closeShape, BevelCuttingType.Top);
                    break;
                case 2:
                    Method8(camCanvas, closeShape, BevelCuttingType.Bottom);
                    break;
                case 3:
                    Method8(camCanvas, closeShape, BevelCuttingType.Top);
                    Method8(camCanvas, closeShape, BevelCuttingType.Bottom);
                    break;
                default:
                    break;
            }
            if (Method9(closeShape))
            {
                LeadPoint? leadPoint = camCanvas.ToolPath.FindLeadPoint(closeShape);
                if (leadPoint != null)
                {
                    _ = camCanvas.ToolPath.Remove(leadPoint);
                }
            }
        }

        private static void Method8(CamCanvas camCanvas, CloseShapeTool closeShape, BevelCuttingType bevelCuttingType)
        {
            CloseShapeTool? bevelCloseShape = BevelShapeHelper.GetBevelCloseShape(closeShape, bevelCuttingType);
            if (bevelCloseShape == null)
            {
                return;
            }
            LeadPoint? leadPoint = null;
            if (bevelCuttingType != BevelCuttingType.Side)
            {
                List<IDrawObject> drawingObjects = bevelCloseShape.CloseShapeParam.DrawingObjects;
                foreach (IDrawObject item in drawingObjects)
                {
                    if (LeadPoint.IsSideAndBevelTransitionApplicable(item))
                    {
                        leadPoint = camCanvas.ToolPath.FindLeadPointByCloseShapeID(closeShape.Id, BevelCuttingType.Side);
                        if (leadPoint != null)
                        {
                            _ = camCanvas.ToolPath.Remove(leadPoint);
                            break;
                        }
                    }
                }
            }
            leadPoint = camCanvas.ToolPath.FindLeadPointByCloseShapeID(closeShape, BevelCuttingType.Side);
            if (leadPoint is not null and LastCutCloseShapeLeadPoint)
            {
                LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint = (LastCutCloseShapeLeadPoint)leadPoint.Clone();
                _ = lastCutCloseShapeLeadPoint.LastCutEdgeLeadPoints.RemoveAll(lastCutEdgeLeadPoint_0 => lastCutEdgeLeadPoint_0.Type == bevelCuttingType);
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
                    _ = camCanvas.ToolPath.Remove(leadPoint);
                }
                else
                {
                    _ = camCanvas.ToolPath.Remove(leadPoint);
                    camCanvas.ToolPath.Add(lastCutCloseShapeLeadPoint);
                }
            }
            leadPoint = camCanvas.ToolPath.FindLeadPointByCloseShapeID(bevelCloseShape.Id, bevelCuttingType);
            if (leadPoint != null)
            {
                _ = camCanvas.ToolPath.Remove(leadPoint);
            }
        }

        private static bool Method9(CloseShapeTool? closeShape)
        {
            if (closeShape == null)
            {
                return false;
            }
            if (!MicroJointHelper.HasMicroJoint(closeShape))
            {
                return false;
            }
            List<IDrawObject> source = [.. closeShape.CloseShapeParam.DrawingObjects.Where(drawObject => drawObject.OperationMode.Mode == CommonEnums.EOperationMode.MicroJoint)];
            return source.Any(MicroJointHelper.IsMicroJointUsedForBevel);
        }

        public override bool CanExecute()
        {
            return CurrentCanvas != null;
        }

        private void Method10(CamCanvas camCanvas, bool isBevelEdgeSelectionModeOn)
        {
            if (isBevelEdgeSelectionModeOn)
            {
                camCanvas.SetCommand(new SelectCommand
                {
                    ParentCommand = this
                });
            }
            else
            {
                camCanvas.SetCommand(new SelectCommand());
            }
        }

        private bool Method11(CamCanvas camCanvas, CAMShapeTool camShape, int int_2)
        {
            try
            {
                Method7(camCanvas, camShape.CAMShapeParam.RequireClosedShapeOuterLayer(), int_1);
                foreach (CloseShapeTool closedShapeInnerObject in camShape.CAMShapeParam.ClosedShapeInnerObjects)
                {
                    Method7(camCanvas, closedShapeInnerObject, int_1);
                }
                switch (int_2)
                {
                    case 0:
                        Method0(camShape);
                        break;
                    case 2:
                        Method_1(camShape);
                        break;
                    case 3:
                        Method0(camShape);
                        Method_1(camShape);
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

        private List<string> Method_12(List<CAMShapeTool> camShapes, CAMShapeTool camShape, bool bool_3, int int_2, CamCanvas camCanvas)
        {
            List<string> list = [];
            for (int i = 0; i < camShapes.Count; i++)
            {
                CAMShapeTool cAMShapeTool = camShapes[i];
                try
                {
                    if (BevelShapeHelper.IsValidPart(cAMShapeTool, camShape, bool_3) && Method11(camCanvas, cAMShapeTool, int_2))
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

        private void Method13(CAMShapeTool camShape)
        {
            BevelShapeHelper.EnableSideCutting(camShape);
            if (BevelShapeHelper.HasBevelParameters(camShape.CAMShapeParam.ClosedShapeOuterLayer))
            {
                if (LoopHelper.HasLoops(camShape.CAMShapeParam.RequireClosedShapeOuterLayer()))
                {
                    LoopHelper.CreateLoopsAutomaticOnBevelOperation(CurrentCanvas, camShape);
                }
            }
            else
            {
                bool flag;
                if (flag = LoopHelper.HasLoops(camShape.CAMShapeParam.RequireClosedShapeOuterLayer()))
                {
                    ShapeHelper.ConvertArcToCurve(camShape.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects, bool0: true);
                    _ = LoopHelper.DeleteLoopsAutomatic(camShape.CAMShapeParam.ClosedShapeOuterLayer);
                }
                GeneratedCurveAddRemoveHelper.AddGeneratedCurvesExtended(camShape.CAMShapeParam.RequireClosedShapeOuterLayer(), CurrentCanvas.ConfigurationSettings.CuttingOffset);
                BevelShapeHelper.Smethod21(camShape.CAMShapeParam.ClosedShapeOuterLayer);
                if (flag)
                {
                    LoopSetting loopSetting = Configuration.GetConfiguration().LoopSetting;
                    List<CAMShapeTool> list_ = [.. from cAMShapeTool in ((CamCanvas)CurrentCanvas).GetCamShapes()
                                                where cAMShapeTool.UniqueID != camShape.UniqueID
                                                select cAMShapeTool];
                    CloseShapeTool closedShapeOuterLayer = camShape.CAMShapeParam.RequireClosedShapeOuterLayer();
                    List<IDrawObject> collection = ShapeHelper.ArrangeShapesInContinuousOrder(closedShapeOuterLayer.CloseShapeParam.DrawingObjects, CommonEnums.EArc3PDirection.kCW, bool0: true);
                    closedShapeOuterLayer.CloseShapeParam.DrawingObjects.Clear();
                    closedShapeOuterLayer.CloseShapeParam.DrawingObjects.AddRange(collection);
                    _ = LoopHelper.CreateLoopsAutomatic(closedShapeOuterLayer, loopSetting, list_);
                    ShapeHelper.ConvertCurveToArc(closedShapeOuterLayer.CloseShapeParam.DrawingObjects, bool0: true);
                }
            }
            camShape.UpdateMeasurementsAndLocation();
            camShape.SetDirtyFlagOn();
        }

        private void Method14(CommonEnums.ApplyOperationMode applyOperationMode, CAMShapeTool camShape, List<string> edgeIds, int int_2, CamCanvas camCanvas)
        {
            CloseShapeBevelShapeIndexMapping = [];
            InnerCloseShapeBevelShapeIndexMapping = [];
            Dictionary<CloseShapeTool, List<IDrawObject>> dictionary_ = BevelOffset.Smethod15(camShape, edgeIds);
            Method21(dictionary_);
            switch (applyOperationMode)
            {
                case CommonEnums.ApplyOperationMode.OnlyCurrentPart:
                    if (Method15(camShape, int_2, camCanvas))
                    {
                        Method13(camShape);
                    }
                    break;
                case CommonEnums.ApplyOperationMode.SamePositionParts:
                    if (Method15(camShape, int_2, camCanvas))
                    {
                        _ = Method16(camShape, int_2, camCanvas);
                        Method13(camShape);
                        List<CAMShapeTool> camShapes = [.. from cAMShapeTool in CurrentCanvas.DataModel.ActiveDrawingObjects.OfType<CAMShapeTool>()
                                                     where cAMShapeTool.UniqueID != camShape.UniqueID
                                                     select cAMShapeTool];
                        _ = Method18(camShapes, camShape, bool_3: true, int_2, camCanvas);
                    }
                    break;
                case CommonEnums.ApplyOperationMode.AllIdenticalParts:
                    if (Method15(camShape, int_2, camCanvas))
                    {
                        _ = Method16(camShape, int_2, camCanvas);
                        Method13(camShape);
                        List<CAMShapeTool> otherCamShapes = [.. from cAMShapeTool in CurrentCanvas.DataModel.ActiveDrawingObjects.OfType<CAMShapeTool>()
                                                     where cAMShapeTool.UniqueID != camShape.UniqueID
                                                     select cAMShapeTool];
                        _ = Method18(otherCamShapes, camShape, bool_3: false, int_2, camCanvas);
                    }
                    break;
                case CommonEnums.ApplyOperationMode.Cancel:
                    break;
                default:
                    break;
            }
        }

        private bool Method15(CAMShapeTool camShape, int int_2, CamCanvas camCanvas)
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
                    Method7(camCanvas, closeShapeTool, int_2);
                    foreach (IDrawObject drawObject in list)
                    {
                        Method4(drawObject, closeShapeTool, int_2, camShape.UniqueID, bool_3: true);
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
                    _ = BevelOffset.Smethod_0(closeShapeTool, bool_3: false, camShape.UniqueID, bool_4: true);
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

        private bool Method16(CAMShapeTool camShape, int int_2, CamCanvas camCanvas)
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
                    List<UnitPoint> list = BevelCommand.MapPointsBetweenParts(value, camShape, camShape);
                    List<string> list2 = Method28(closeShapeTool, list, closeShapeTool);
                    if (!list2.IsNullOrEmpty() && !dictionary.ContainsKey(closeShapeTool))
                    {
                        dictionary[closeShapeTool] = list2;
                    }
                    List<CloseShapeTool>? list_ = ShapeHelper.GetOtherInnerContours(camShape, closeShapeTool, BevelCuttingType.Side);
                    List<CloseShapeTool>? closeShapes = ShapeHelper.ApplyRotationToInnerContours(camShape, list_, BevelCuttingType.Side);
                    if (!closeShapes.IsNullOrEmpty())
                    {
                        Dictionary<CloseShapeTool, List<string>>? dictionary2 = Method24(closeShapes, list, closeShapeTool);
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
                    return Method19(camShape.UniqueID, dictionary, int_2, camCanvas);
                }
            }
            catch (Exception caught) when (ErrorPolicy.IsRecoverable(caught))
            {
                return false;
            }
            return true;
        }

        private List<string> Method18(List<CAMShapeTool> camShapes, CAMShapeTool camShape, bool bool_3, int int_2, CamCanvas camCanvas)
        {
            List<string> list = [];
            for (int i = 0; i < camShapes.Count; i++)
            {
                CAMShapeTool cAMShapeTool = camShapes[i];
                try
                {
                    if (!BevelShapeHelper.IsValidPart(cAMShapeTool, camShape, bool_3))
                    {
                        continue;
                    }
                    CloseShapeTool? closeShape = null;
                    foreach (KeyValuePair<CloseShapeTool, Dictionary<int, IDrawObject>> item in CloseShapeBevelShapeIndexMapping)
                    {
                        closeShape = item.Key;
                        Dictionary<int, IDrawObject> value = item.Value;
                        _ = new List<IDrawObject>();
                        Dictionary<CloseShapeTool, List<string>>? dictionary = [];
                        _ = value.Select(keyValuePair_0 => keyValuePair_0.Value).ToList();
                        List<CloseShapeTool> closeShapes = [cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer()];
                        List<CloseShapeTool> otherCloseShapes = closeShapes;
                        dictionary = Method23(otherCloseShapes, value);
                        if ((dictionary ?? throw new UnreachableException("dictionary has no value.")).Count > 0 && Method19(cAMShapeTool.UniqueID, dictionary, int_2, camCanvas))
                        {
                            Method13(cAMShapeTool);
                        }
                    }
                    foreach (KeyValuePair<CloseShapeTool, Dictionary<IDrawObject, UnitPoint>> item2 in InnerCloseShapeBevelShapeIndexMapping)
                    {
                        closeShape = item2.Key;
                        Dictionary<IDrawObject, UnitPoint> value2 = item2.Value;
                        Dictionary<CloseShapeTool, List<string>> otherDictionary = [];
                        _ = value2.Select(keyValuePair_0 => keyValuePair_0.Key.Id).ToList();
                        if (!closeShape.IsOuterShape)
                        {
                            CloseShapeTool? closeShapeTool = cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects.FirstOrDefault(closeShapeTool2 => closeShapeTool2.FamilyId == closeShape.FamilyId);
                            List<UnitPoint> unitPoints = BevelCommand.MapPointsBetweenParts(value2, camShape, cAMShapeTool);
                            List<string> list3 = Method28(closeShapeTool ?? throw new UnreachableException("closeShapeTool has no value."), unitPoints, closeShapeTool);
                            if (!list3.IsNullOrEmpty() && !otherDictionary.ContainsKey(closeShapeTool))
                            {
                                otherDictionary[closeShapeTool] = list3;
                            }
                            List<CloseShapeTool>? otherInnerContours = ShapeHelper.GetOtherInnerContours(camShape, closeShape, BevelCuttingType.Side);
                            List<CloseShapeTool>? thirdCloseShapes = ShapeHelper.ApplyRotationToInnerContours(cAMShapeTool, otherInnerContours, BevelCuttingType.Side);
                            if (!thirdCloseShapes.IsNullOrEmpty())
                            {
                                unitPoints = BevelCommand.MapPointsBetweenParts(value2, camShape, cAMShapeTool);
                                Dictionary<CloseShapeTool, List<string>>? dictionary3 = Method24(thirdCloseShapes, unitPoints, closeShapeTool);
                                if (!dictionary3.IsNullOrEmpty())
                                {
                                    foreach (KeyValuePair<CloseShapeTool, List<string>> item3 in dictionary3)
                                    {
                                        CloseShapeTool key = item3.Key;
                                        if (!otherDictionary.TryGetValue(key, out List<string>? list5))
                                        {
                                            list5 = item3.Value;
                                            otherDictionary[key] = list5;
                                            continue;
                                        }

                                        list5.AddRange(item3.Value);
                                        otherDictionary[key] = list5;
                                    }
                                }
                            }
                            ShapeHelper.ResetRotationAngles(otherInnerContours);
                            ShapeHelper.ResetRotationAngles(thirdCloseShapes);
                        }
                        if (otherDictionary.Count > 0 && Method19(cAMShapeTool.UniqueID, otherDictionary, int_2, camCanvas))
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

        private bool Method19(string uniqueID, Dictionary<CloseShapeTool, List<string>> dictionary, int int_2, CamCanvas camCanvas)
        {
            try
            {
                foreach (KeyValuePair<CloseShapeTool, List<string>> item in dictionary)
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
                    Method7(camCanvas, key, int_2);
                    foreach (IDrawObject drawObject in enumerable)
                    {
                        Method4(drawObject, key, int_2, uniqueID, bool_3: true);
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
                    _ = BevelOffset.Smethod_0(key, bool_3: false, uniqueID, bool_4: true);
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

        private static Dictionary<int, IDrawObject> Method20(CloseShapeTool closeShape, List<string> list_0)
        {
            Dictionary<int, IDrawObject> dictionary = [];
            for (int i = 0; i < closeShape.CloseShapeParam.DrawingObjects.Count; i++)
            {
                IDrawObject drawObject = closeShape.CloseShapeParam.DrawingObjects[i];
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
                List<string> list_ = [.. item.Value.Select(drawObject => drawObject.Id)];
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

        private static Dictionary<IDrawObject, UnitPoint> Method22(CloseShapeTool closeShape, List<string> list_0)
        {
            Dictionary<IDrawObject, UnitPoint> dictionary = [];
            for (int i = 0; i < closeShape.CloseShapeParam.DrawingObjects.Count; i++)
            {
                IDrawObject drawObject = closeShape.CloseShapeParam.DrawingObjects[i];
                if (list_0.Contains(drawObject.Id))
                {
                    UnitPoint midPoint = ShapeHelper.GetMidPoint(drawObject);
                    dictionary.Add(drawObject, midPoint);
                }
            }
            return dictionary;
        }

        private static Dictionary<CloseShapeTool, List<string>>? Method23(List<CloseShapeTool> closeShapes, Dictionary<int, IDrawObject> dictionary_2)
        {
            if (closeShapes.IsNullOrEmpty())
            {
                return null;
            }
            Dictionary<CloseShapeTool, List<string>> dictionary = [];
            List<string> list = [];
            for (int i = 0; i < closeShapes.Count; i++)
            {
                List<string> list2 = [];
                CloseShapeTool closeShapeTool = closeShapes[i];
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

        private Dictionary<CloseShapeTool, List<string>>? Method24(List<CloseShapeTool> closeShapes, List<UnitPoint> unitPoints, CloseShapeTool closeShape)
        {
            if (closeShapes.IsNullOrEmpty())
            {
                return null;
            }
            Dictionary<CloseShapeTool, List<string>> dictionary = [];
            List<string> list = [];
            for (int i = 0; i < closeShapes.Count; i++)
            {
                List<string> list2 = [];
                CloseShapeTool closeShapeTool = closeShapes[i];
                List<string> list3 = Method28(closeShapeTool, unitPoints, closeShape);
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

        private static List<string> Method25(CloseShapeTool closeShape, Dictionary<int, IDrawObject> dictionary_2)
        {
            List<IDrawObject> drawingObjects = closeShape.CloseShapeParam.DrawingObjects;
            List<string> list = [];
            for (int i = 0; i < drawingObjects.Count; i++)
            {
                IDrawObject drawObject = drawingObjects[i];
                if (dictionary_2.TryGetValue(i, out IDrawObject? otherDrawObject))
                {
                    if (otherDrawObject != null && otherDrawObject.ObjectType == drawObject.ObjectType)
                    {
                        list.Add(drawObject.Id);
                    }
                }
            }
            return list;
        }

        private static bool Method26(List<IDrawObject> drawObjects)
        {
            return !drawObjects.IsNullOrEmpty() && drawObjects.Any(drawObject => drawObject.ShapeParam.HasBevel());
        }

        private List<string> Method28(CloseShapeTool firstCloseShape, List<UnitPoint> unitPoints, CloseShapeTool secondCloseShape)
        {
            List<IDrawObject> drawingObjects = firstCloseShape.CloseShapeParam.DrawingObjects;
            _ = ((CamCanvas)CurrentCanvas).CoOrdinateSys.GetHitWidth();
            double hitWidth = 0.1;
            List<string> list = [];
            if (!secondCloseShape.IsOuterShape && !firstCloseShape.IsOuterShape)
            {
                foreach (UnitPoint otherUnitPoint in unitPoints)
                {
                    UnitPoint unitPoint = otherUnitPoint;
                    UnitPoint thirdUnitPoint = firstCloseShape.CenterOfGravityPoint - secondCloseShape.CenterOfGravityPoint;
                    UnitPoint firstUnitPoint = unitPoint;
                    if (!ReferenceEquals(secondCloseShape, firstCloseShape) && !firstCloseShape.RotationAngle.EqualsInPrecision4(0.0))
                    {
                        firstUnitPoint = PointHelper.GetRotatedPoint(firstUnitPoint, secondCloseShape.CenterOfGravityPoint, 0.0 - firstCloseShape.RotationAngle);
                    }
                    UnitPoint liloPointOnShape = firstUnitPoint + thirdUnitPoint;
                    Tuple<int, IDrawObject>? tuple = ShapeHelper.FindNearestShapeSegment(drawingObjects, liloPointOnShape, hitWidth);
                    if (tuple != null)
                    {
                        int item = tuple.Item1;
                        if (item != -1)
                        {
                            IDrawObject drawObject = tuple.Item2;
                            list.Add(drawObject.Id);
                        }
                    }
                }
            }
            return list;
        }

        private void Method29()
        {
            CamCanvas wPFCamCanvas = CurrentCanvas as CamCanvas ?? throw new UnreachableException("wPFCamCanvas has no value.");
            Method10(wPFCamCanvas, isBevelEdgeSelectionModeOn: true);
            wPFCamCanvas.IsBevelEdgeSelectionModeOn = false;
            wPFCamCanvas.CurrentBevelCamShapeId = string.Empty;
            wPFCamCanvas.IsBevelEdgeSelectionModeOn = true;
        }

    }
}
