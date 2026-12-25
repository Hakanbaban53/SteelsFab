using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.DrawingDialogs;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using SteelsFab.CadCam.Shared.UndoRedo;
using System.Diagnostics;
using System;
using System.Collections.Generic;
using System.Linq;
using SteelsFab.CadCam.CAM.Lead;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.Data;
using MessageBoxIcon = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAM.Commands
{
    internal class PartialBevelEdgeCommand : BaseCommand
    {
        private int int_0;

        private int int_1;

        private double double_0;

        private double double_1;

        private double double_2;

        private double double_3;

        private double double_4;

        private bool bool_3;

        private bool MIsCanceled { get; set; }

        public bool IsCanceled => MIsCanceled;

        public List<IDrawObject>? SelectedEdges { get; set; }

        public PartialBevelEdgeCommand()
        {
            CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
        }

        public override async void Execute()
        {
            MIsCanceled = true;
            if (!CanExecute())
            {
                return;
            }
            CamCanvas? wPFCamCanvas = CurrentCanvas as CamCanvas;
            bool isBevelEdgeSelectionModeOn;
            if (!(isBevelEdgeSelectionModeOn = (wPFCamCanvas ?? throw new UnreachableException("wPFCamCanvas has no value.")).IsBevelEdgeSelectionModeOn) && wPFCamCanvas.DataModel.SelectedCount > 1)
            {
                Method_1(wPFCamCanvas, isBevelEdgeSelectionModeOn);
                return;
            }
            CAMShapeTool? cAMShapeTool = null;
            List<string> edgeIds = [];
            BevelCuttingSequence? bevelCuttingSequence_ = null;
            CloseShapeCuttingSequence? closeShapeCuttingSequence = null;
            switch (CurrentCommandStatusExtended)
            {
                case CommandEnums.CommandStatusExtended.Step1:
                    if (wPFCamCanvas.DataModel.SelectedObjects.First() is not CAMShapeTool cAMShapeTool2)
                    {
                        Method0(wPFCamCanvas);
                        Method_1(wPFCamCanvas, isBevelEdgeSelectionModeOn);
                    }
                    else
                    {
                        closeShapeCuttingSequence = cAMShapeTool2.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeCuttingSequence;
                        CurrentCanvas.CurrentBevelCamShape = cAMShapeTool2;
                    }
                    return;
                case CommandEnums.CommandStatusExtended.Step2:
                    {
                        if (!isBevelEdgeSelectionModeOn || SelectedEdges.IsNullOrEmpty())
                        {
                            Method0(wPFCamCanvas);
                            Method_1(wPFCamCanvas, isBevelEdgeSelectionModeOn: false);
                            return;
                        }
                        cAMShapeTool = wPFCamCanvas.DataModel.SelectedObjects.OfType<CAMShapeTool>().FirstOrDefault();
                        SelectedEdges.ToList().ForEach(drawObject2 =>
                        {
                            edgeIds.Add(drawObject2.Id);
                        });
                        int_1 = 0;
                        IDrawObject otherDrawObject = SelectedEdges.Last();
                        CloseShapeTool? closeShapeTool = null;
                        closeShapeTool = (!(cAMShapeTool ?? throw new UnreachableException("cAMShapeTool has no value.")).CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.Any(drawObject2 => drawObject2.Id == otherDrawObject.Id)) ? cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects.FirstOrDefault(closeShape => closeShape.CloseShapeParam.DrawingObjects.Any(drawObject2 => drawObject2.Id == otherDrawObject.Id)) : cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer;
                        if (closeShapeTool != null)
                        {
                            closeShapeCuttingSequence = closeShapeTool.CloseShapeCuttingSequence;
                        }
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
            if (!CloseShapeCuttingSequence.IsNullOrEmpty(closeShapeCuttingSequence) && closeShapeCuttingSequence.BevelCuttingSequence.Count() == 3)
            {
                List<BevelCuttingType> list = [.. closeShapeCuttingSequence.BevelCuttingSequence];
                bevelCuttingSequence_ = new BevelCuttingSequence(new KeyValuePair<BevelCuttingType, string>(list[0], list[0].ToString()), new KeyValuePair<BevelCuttingType, string>(list[1], list[1].ToString()), new KeyValuePair<BevelCuttingType, string>(list[2], list[2].ToString()));
            }
            List<CAMShapeTool> camShapes = [cAMShapeTool ?? throw new UnreachableException("cAMShapeTool has no value.")];
            Dictionary<IPartInfo, int> partInfosFromCamShapes = PartPanelHelper.GetPartInfosFromCamShapes(camShapes, wPFCamCanvas);
            if (partInfosFromCamShapes != null && partInfosFromCamShapes.Count > 0 && partInfosFromCamShapes.Any(keyValuePair_0 => keyValuePair_0.Key is ConnectedPartInfo))
            {
                await CurrentCanvas.ShowCommandMessage(CommonFunction.GetUIMessage("BEVEL_CAN_NOT_PERFORM_ON_CONNECTED_PARTS"), CommonFunction.GetUIMessage("OPERATION_FAILED"), MessageBoxIcon.Information).ConfigureAwait(true);
                Method_1(wPFCamCanvas, isBevelEdgeSelectionModeOn);
                return;
            }
            string text = MaterialThickness.FetchThicknessByMaterialThicknessID(CurrentCanvas.ConfigurationSettings.MaterialThicknessId);
            double_2 = text.ConvertToDoubleSafe();
            BevelOffsetInput bevelOffsetInput = new()
            {
                TopAngle = double_0,
                TopHeight = double_1,
                SideHeight = double_2,
                BottomAngle = double_3,
                BottomHeight = double_4,
                Type = int_0,
                Mode = int_1
            };
            BevelOffsetInput bevelOffsetInput_ = bevelOffsetInput;
            IDrawObject? drawObject = null;
            if (!isBevelEdgeSelectionModeOn)
            {
                drawObject = cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.FirstOrDefault(drawObject2 => drawObject2.ShapeParam.Bevel != null);
            }
            else if (IsSameBevelParameters([.. wPFCamCanvas.DataModel.SelectedObjects]))
            {
                drawObject = wPFCamCanvas.DataModel.SelectedObjects.FirstOrDefault();
            }
            if (drawObject != null && drawObject.ShapeParam.Bevel != null)
            {
                BevelOffsetInput bevelOffsetInput2 = new()
                {
                    TopAngle = drawObject.ShapeParam.Bevel.TopAngle,
                    TopHeight = drawObject.ShapeParam.Bevel.TopHeight,
                    SideHeight = drawObject.ShapeParam.Bevel.SideHeight,
                    BottomAngle = drawObject.ShapeParam.Bevel.BottomAngle,
                    BottomHeight = drawObject.ShapeParam.Bevel.BottomHeight,
                    Type = int_0,
                    Mode = int_1
                };
                bevelOffsetInput_ = bevelOffsetInput2;
            }
            BevelOffset.CurrentCanvas ??= CurrentCanvas;
            BevelOffset.FetchMaterialThicknessDetails();
            BevelInputWithPreview form = new(wPFCamCanvas, bevelOffsetInput_, cAMShapeTool, text.ConvertToDoubleSafe(), edgeIds, bevelCuttingSequence_);
            await wPFCamCanvas.EditBevel(form).ConfigureAwait(true);
            if (form.ApplyOperationMode == CommonEnums.ApplyOperationMode.Cancel)
            {
                Method0(wPFCamCanvas);
                Method_1(wPFCamCanvas, isBevelEdgeSelectionModeOn: false);
                return;
            }
            BevelVGroove bevelVGroove = new()
            {
                TopAngle = form.BevelOffsetInput.TopAngle % 360.0,
                TopHeight = form.BevelOffsetInput.TopHeight,
                SideHeight = form.BevelOffsetInput.SideHeight,
                BottomAngle = form.BevelOffsetInput.BottomAngle % 360.0,
                BottomHeight = form.BevelOffsetInput.BottomHeight,
                AppliedOn = form.BevelOffsetInput.Mode
            };
            BevelVGroove ibevel_ = bevelVGroove;
            cAMShapeTool.NeedToPreviewBevel = true;
            int_0 = form.BevelOffsetInput.Type;
            int_1 = form.BevelOffsetInput.Mode;
            double_0 = form.BevelOffsetInput.TopAngle % 360.0;
            double_1 = form.BevelOffsetInput.TopHeight;
            double_2 = form.BevelOffsetInput.SideHeight;
            double_3 = form.BevelOffsetInput.BottomAngle % 360.0;
            double_4 = form.BevelOffsetInput.BottomHeight;
            CurrentCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            switch (int_1)
            {
                case 0:
                    {
                        Dictionary<CloseShapeTool, List<IDrawObject>> dictionary = BevelOffset.GetEdgesByContour(cAMShapeTool, edgeIds);
                        foreach (KeyValuePair<CloseShapeTool, List<IDrawObject>> item in dictionary)
                        {
                            CloseShapeTool key = item.Key;
                            List<IDrawObject> drawObjects = key.CloseShapeParam.DrawingObjects.CloneWithSameId();
                            CloseShapeTool? closeShapeTool_ = ShapeHelper.CloneCloseShapeWithSameId(key.TopBevelCloseShape);
                            CloseShapeTool? otherCloseShape = ShapeHelper.CloneCloseShapeWithSameId(key.BottomBevelCloseShape);
                            foreach (IDrawObject thirdDrawObject in item.Value)
                            {
                                Method4(thirdDrawObject, ibevel_);
                            }
                            Method5(ibevel_, item.Value, key.CloseShapeParam.DrawingObjects);
                            if (bool_3)
                            {
                                CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoBevelContourOffset(cAMShapeTool.UniqueID, key.Id, closeShapeTool_, otherCloseShape, drawObjects));
                            }
                            if (int_0 is 0 or 2)
                            {
                                BevelCuttingType bevelCuttingType = BevelCuttingType.Top;
                                if (int_0 == 2)
                                {
                                    bevelCuttingType = BevelCuttingType.Bottom;
                                }
                                BevelShapeHelper.UpdateOffsetBevelProperty(item.Key, bevelCuttingType, isOffset: true);
                                switch (bevelCuttingType)
                                {
                                    case BevelCuttingType.Top:
                                        if (item.Key.CloseShapeParam.DrawingObjects.Any(drawObject2 => drawObject2.ShapeParam.Bevel != null && drawObject2.ShapeParam.Bevel.OffsetBottomBevel))
                                        {
                                            BevelShapeHelper.UpdateOffsetBevelProperty(item.Key, BevelCuttingType.Bottom, isOffset: true);
                                        }
                                        break;
                                    case BevelCuttingType.Bottom:
                                        if (item.Key.CloseShapeParam.DrawingObjects.Any(drawObject2 => drawObject2.ShapeParam.Bevel != null && drawObject2.ShapeParam.Bevel.OffsetTopBevel))
                                        {
                                            BevelShapeHelper.UpdateOffsetBevelProperty(item.Key, BevelCuttingType.Top, isOffset: true);
                                        }
                                        break;
                                    case BevelCuttingType.Side:
                                    default:
                                        break;
                                }
                            }
                            CloseShapeCuttingSequence.SetCloseShapeCuttingSequence(key, CurrentCanvas.ConfigurationSettings.BevelSetting.BevelCuttingSequence);
                        }
                        break;
                    }
                case 2:
                    BevelAssignment.AssignToShape(CurrentCanvas, cAMShapeTool, ibevel_, ref bool_3);
                    CloseShapeCuttingSequence.SetCloseShapeCuttingSequence(cAMShapeTool, CurrentCanvas.ConfigurationSettings.BevelSetting.BevelCuttingSequence);
                    break;
                default:
                    break;
            }
            BevelOffset.CurrentCanvas ??= CurrentCanvas;
            _ = BevelOffset.ApplyBevelOffset(cAMShapeTool, recordUndo: true, resolveLoops: true);
            BevelShapeHelper.AssignBevelOnRemainingObjects(cAMShapeTool, int_1);
            LoopHelper.CreateLoopsAutomaticOnBevelOperation(CurrentCanvas, cAMShapeTool);
            BevelShapeHelper.DisableSideCutting(cAMShapeTool);
            Method7(wPFCamCanvas, cAMShapeTool);
            CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
            Method0(wPFCamCanvas);
            Method_1(wPFCamCanvas, isBevelEdgeSelectionModeOn: false);
            cAMShapeTool.SetDirtyFlagOn();
            BevelShapeHelper.AdjustCamShapeInsideSheet(wPFCamCanvas, cAMShapeTool);
            MIsCanceled = false;
            CurrentCanvas.DoInvalidate();
        }

        private void Method0(CamCanvas camCanvas)
        {
            if (camCanvas.CurrentCommand is PartialBevelEdgeCommand)
            {
                switch (int_1)
                {
                    case 0:
                        SelectedEdges = null;
                        CurrentCanvas.CurrentBevelCamShape = null;
                        camCanvas.CurrentBevelCamShapeId = string.Empty;
                        camCanvas.IsBevelEdgeSelectionModeOn = false;
                        camCanvas.DataModel.RemoveSelectedObjects();
                        break;
                    case 1:
                        break;
                    default:
                        break;
                }
            }
        }

        private static void Method_1(CamCanvas camCanvas, bool isBevelEdgeSelectionModeOn)
        {
            camCanvas.SetCommand(new SelectCommand());
            camCanvas.IsBevelEdgeSelectionModeOn = isBevelEdgeSelectionModeOn;
        }

        private void Method4(IDrawObject drawObject, IBevel bevel)
        {
            BevelAssignment.Assign(drawObject, bevel, ref bool_3);
        }

        private void Method5(IBevel bevel, List<IDrawObject> firstDrawObjects, List<IDrawObject> secondDrawObjects)
        {
            if (secondDrawObjects.IsNullOrEmpty())
            {
                return;
            }
            IEnumerable<IDrawObject> enumerable = secondDrawObjects.Where(drawObject => drawObject.ShapeParam.IsGeneratedObject());
            if (enumerable.IsNullOrEmpty())
            {
                return;
            }
            enumerable = enumerable.Where(secondDrawObject => firstDrawObjects.Any(firstDrawObject => ShapeHelper.IsObjectsConnected(firstDrawObject, secondDrawObject)));
            if (bevel.TopHeight > 0.0)
            {
                Method6(BevelCuttingType.Top, bevel, enumerable, secondDrawObjects);
            }
            if (bevel.BottomHeight > 0.0)
            {
                Method6(BevelCuttingType.Bottom, bevel, enumerable, secondDrawObjects);
            }
        }

        private void Method6(BevelCuttingType bevelCuttingType, IBevel bevel, IEnumerable<IDrawObject> firstDrawObjects, IEnumerable<IDrawObject> secondDrawObjects)
        {
            List<IDrawObject> list = [];
            switch (bevelCuttingType)
            {
                case BevelCuttingType.Top:
                    list = BevelShapeHelper.FindEdgesWithBevel(BevelCuttingType.Top, bevel.TopAngle, bevel.TopHeight, secondDrawObjects);
                    break;
                case BevelCuttingType.Bottom:
                    list = BevelShapeHelper.FindEdgesWithBevel(BevelCuttingType.Bottom, bevel.BottomAngle, bevel.BottomHeight, secondDrawObjects);
                    break;
                case BevelCuttingType.Side:
                default:
                    break;
            }
            if (list.IsNullOrEmpty())
            {
                return;
            }
            List<IDrawObject> edges = [.. firstDrawObjects];

            Dictionary<IDrawObject, int> dictionary = [];
            foreach (IDrawObject item in list)
            {
                if (item.ShapeParam.IsGeneratedObject())
                {
                    continue;
                }
                foreach (IDrawObject drawObject in edges)
                {
                    if (ShapeHelper.IsObjectsConnected(item, drawObject))
                    {
                        if (dictionary.TryGetValue(drawObject, out int value))
                        {
                            dictionary[drawObject] = value + 1;
                        }
                        else
                        {
                            dictionary.Add(drawObject, 1);
                        }
                    }
                }
            }
            if (dictionary.IsNullOrEmpty())
            {
                return;
            }
            foreach (KeyValuePair<IDrawObject, int> item3 in dictionary)
            {
                if (item3.Value >= 2)
                {
                    BevelAssignment.Assign(item3.Key, bevel, ref bool_3);
                }
            }
        }

        private static bool IsSameBevelParameters(List<IDrawObject> drawingObjects)
        {
            if (drawingObjects != null && drawingObjects.Count != 0)
            {
                int num = 0;
                while (true)
                {
                    if (num < drawingObjects.Count)
                    {
                        IBevel? bevel = drawingObjects[num].ShapeParam.Bevel;
                        if (bevel != null)
                        {
                            int index = (num + 1) % drawingObjects.Count;
                            IBevel? bevel2 = drawingObjects[index].ShapeParam.Bevel;
                            if (bevel2 != null)
                            {
                                if (bevel.AppliedOn == bevel2.AppliedOn)
                                {
                                    if (bevel.BottomAngle == bevel2.BottomAngle)
                                    {
                                        if (bevel.BottomHeight == bevel2.BottomHeight)
                                        {
                                            if (bevel.SideHeight == bevel2.SideHeight)
                                            {
                                                if (bevel.TopAngle == bevel2.TopAngle)
                                                {
                                                    if (bevel.TopHeight != bevel2.TopHeight)
                                                    {
                                                        break;
                                                    }
                                                    num++;
                                                    continue;
                                                }
                                                return false;
                                            }
                                            return false;
                                        }
                                        return false;
                                    }
                                    return false;
                                }
                                return false;
                            }
                            return false;
                        }
                        return false;
                    }
                    return true;
                }
                return false;
            }
            return false;
        }

        private static void Method7(CamCanvas camCanvas, CAMShapeTool? camShape)
        {
            if (camShape == null)
            {
                return;
            }
            ToolPath toolPath = camCanvas.ToolPath;
            List<LeadPoint> list = [.. toolPath.Where(leadPoint => leadPoint.CamShape != null && leadPoint.RequireCamShape().UniqueID == camShape.UniqueID)];
            if (list.IsNullOrEmpty())
            {
                return;
            }
            int num = toolPath.IndexOf(list.First());
            if (num < 0)
            {
                return;
            }
            List<LeadPoint>? leadPoints = LeadHelper.GenerateToolPathForPart(camCanvas, camShape);
            if (leadPoints.IsNullOrEmpty())
            {
                return;
            }
            toolPath.DeleteAllLeadsOfCamShape(camShape);
            for (int index = 0; index < leadPoints.Count; index++)
            {
                if (num >= toolPath.Count)
                {
                    toolPath.Add(leadPoints[index]);
                }
                else
                {
                    toolPath.Insert(num, leadPoints[index]);
                }
                num++;
            }
            toolPath.UpdateToolPathDrawing();
        }

        public override bool CanExecute()
        {
            if (CurrentCanvas == null)
            {
                return false;
            }
            if (CurrentCanvas.DataModel.SelectedCount == 0)
            {
                _ = CurrentCanvas.ShowCommandMessage(CommonFunction.GetUIMessage("SELECTION_ERROR_SELECTSHAPE"), CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxIcon.Error);
                CamCanvas? wPFCamCanvas = CurrentCanvas as CamCanvas;
                Method_1(wPFCamCanvas ?? throw new UnreachableException("wPFCamCanvas has no value."), wPFCamCanvas.IsBevelEdgeSelectionModeOn);
                return false;
            }
            return true;
        }

    }
}
