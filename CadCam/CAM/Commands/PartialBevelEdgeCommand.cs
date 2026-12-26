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
        private int offsetType;

        private int bevelMode;

        private double topAngle;

        private double topHeight;

        private double sideHeight;

        private double bottomAngle;

        private double bottomHeight;

        private bool needsContourUndo;

        public bool IsCanceled { get; private set; }

        public List<IDrawObject>? SelectedEdges { get; set; }

        public PartialBevelEdgeCommand()
        {
            CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
        }

        public override async void Execute()
        {
            IsCanceled = true;
            if (!CanExecute())
            {
                return;
            }
            CamCanvas? wPFCamCanvas = CurrentCanvas as CamCanvas;
            bool isBevelEdgeSelectionModeOn;
            if (!(isBevelEdgeSelectionModeOn = (wPFCamCanvas ?? throw new UnreachableException("wPFCamCanvas has no value.")).IsBevelEdgeSelectionModeOn) && wPFCamCanvas.DataModel.SelectedCount > 1)
            {
                ReturnToSelection(wPFCamCanvas, isBevelEdgeSelectionModeOn);
                return;
            }
            CAMShapeTool? bevelShape = null;
            List<string> edgeIds = [];
            BevelCuttingSequence? cuttingSequence = null;
            CloseShapeCuttingSequence? closeShapeCuttingSequence = null;
            if (CurrentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step1)
            {
                if (wPFCamCanvas.DataModel.SelectedObjects.First() is CAMShapeTool selectedShape)
                {
                    _ = selectedShape.CAMShapeParam.RequireClosedShapeOuterLayer();
                    CurrentCanvas.CurrentBevelCamShape = selectedShape;
                }
                else
                {
                    ClearEdgeSelection(wPFCamCanvas);
                    ReturnToSelection(wPFCamCanvas, isBevelEdgeSelectionModeOn);
                }
                return;
            }
            if (CurrentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step2)
            {
                if (!isBevelEdgeSelectionModeOn || SelectedEdges.IsNullOrEmpty())
                {
                    ClearEdgeSelection(wPFCamCanvas);
                    ReturnToSelection(wPFCamCanvas, isBevelEdgeSelectionModeOn: false);
                    return;
                }
                bevelShape = wPFCamCanvas.DataModel.SelectedObjects.OfType<CAMShapeTool>().FirstOrDefault();
                SelectedEdges.ToList().ForEach(edge =>
                {
                    edgeIds.Add(edge.Id);
                });
                bevelMode = 0;
                IDrawObject lastEdge = SelectedEdges.Last();
                CloseShapeTool? closeShapeTool = null;
                closeShapeTool = (!(bevelShape ?? throw new UnreachableException("bevelShape has no value.")).CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.Any(edge => edge.Id == lastEdge.Id)) ? bevelShape.CAMShapeParam.ClosedShapeInnerObjects.FirstOrDefault(closeShape => closeShape.CloseShapeParam.DrawingObjects.Any(edge => edge.Id == lastEdge.Id)) : bevelShape.CAMShapeParam.ClosedShapeOuterLayer;
                if (closeShapeTool != null)
                {
                    closeShapeCuttingSequence = closeShapeTool.CloseShapeCuttingSequence;
                }
            }
            if (!CloseShapeCuttingSequence.IsNullOrEmpty(closeShapeCuttingSequence) && closeShapeCuttingSequence.BevelCuttingSequence.Count() == 3)
            {
                List<BevelCuttingType> list = [.. closeShapeCuttingSequence.BevelCuttingSequence];
                cuttingSequence = new BevelCuttingSequence(new KeyValuePair<BevelCuttingType, string>(list[0], list[0].ToString()), new KeyValuePair<BevelCuttingType, string>(list[1], list[1].ToString()), new KeyValuePair<BevelCuttingType, string>(list[2], list[2].ToString()));
            }
            List<CAMShapeTool> camShapes = [bevelShape ?? throw new UnreachableException("bevelShape has no value.")];
            Dictionary<IPartInfo, int> partInfosFromCamShapes = PartPanelHelper.GetPartInfosFromCamShapes(camShapes, wPFCamCanvas);
            if (partInfosFromCamShapes != null && partInfosFromCamShapes.Count > 0 && partInfosFromCamShapes.Any(part => part.Key is ConnectedPartInfo))
            {
                await CurrentCanvas.ShowCommandMessage(CommonFunction.GetUIMessage("BEVEL_CAN_NOT_PERFORM_ON_CONNECTED_PARTS"), CommonFunction.GetUIMessage("OPERATION_FAILED"), MessageBoxIcon.Information).ConfigureAwait(true);
                ReturnToSelection(wPFCamCanvas, isBevelEdgeSelectionModeOn);
                return;
            }
            string text = MaterialThickness.FetchThicknessByMaterialThicknessID(CurrentCanvas.ConfigurationSettings.MaterialThicknessId);
            sideHeight = text.ConvertToDoubleSafe();
            BevelOffsetInput initialInput = new()
            {
                TopAngle = topAngle,
                TopHeight = topHeight,
                SideHeight = sideHeight,
                BottomAngle = bottomAngle,
                BottomHeight = bottomHeight,
                Type = offsetType,
                Mode = bevelMode
            };
            IDrawObject? drawObject = null;
            if (!isBevelEdgeSelectionModeOn)
            {
                drawObject = bevelShape.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.FirstOrDefault(edge => edge.ShapeParam.Bevel != null);
            }
            else if (IsSameBevelParameters([.. wPFCamCanvas.DataModel.SelectedObjects]))
            {
                drawObject = wPFCamCanvas.DataModel.SelectedObjects.FirstOrDefault();
            }
            if (drawObject != null && drawObject.ShapeParam.Bevel != null)
            {
                initialInput = new()
                {
                    TopAngle = drawObject.ShapeParam.Bevel.TopAngle,
                    TopHeight = drawObject.ShapeParam.Bevel.TopHeight,
                    SideHeight = drawObject.ShapeParam.Bevel.SideHeight,
                    BottomAngle = drawObject.ShapeParam.Bevel.BottomAngle,
                    BottomHeight = drawObject.ShapeParam.Bevel.BottomHeight,
                    Type = offsetType,
                    Mode = bevelMode
                };
            }
            BevelOffset.CurrentCanvas ??= CurrentCanvas;
            BevelOffset.FetchMaterialThicknessDetails();
            BevelInputWithPreview form = new(wPFCamCanvas, initialInput, bevelShape, text.ConvertToDoubleSafe(), edgeIds, cuttingSequence);
            await wPFCamCanvas.EditBevel(form).ConfigureAwait(true);
            if (form.ApplyOperationMode == CommonEnums.ApplyOperationMode.Cancel)
            {
                ClearEdgeSelection(wPFCamCanvas);
                ReturnToSelection(wPFCamCanvas, isBevelEdgeSelectionModeOn: false);
                return;
            }
            BevelVGroove newBevel = new()
            {
                TopAngle = form.BevelOffsetInput.TopAngle % 360.0,
                TopHeight = form.BevelOffsetInput.TopHeight,
                SideHeight = form.BevelOffsetInput.SideHeight,
                BottomAngle = form.BevelOffsetInput.BottomAngle % 360.0,
                BottomHeight = form.BevelOffsetInput.BottomHeight,
                AppliedOn = form.BevelOffsetInput.Mode
            };
            bevelShape.NeedToPreviewBevel = true;
            offsetType = form.BevelOffsetInput.Type;
            bevelMode = form.BevelOffsetInput.Mode;
            topAngle = form.BevelOffsetInput.TopAngle % 360.0;
            topHeight = form.BevelOffsetInput.TopHeight;
            sideHeight = form.BevelOffsetInput.SideHeight;
            bottomAngle = form.BevelOffsetInput.BottomAngle % 360.0;
            bottomHeight = form.BevelOffsetInput.BottomHeight;
            CurrentCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            switch (bevelMode)
            {
                case 0:
                    {
                        Dictionary<CloseShapeTool, List<IDrawObject>> dictionary = BevelOffset.GetEdgesByContour(bevelShape, edgeIds);
                        foreach (KeyValuePair<CloseShapeTool, List<IDrawObject>> item in dictionary)
                        {
                            CloseShapeTool key = item.Key;
                            List<IDrawObject> drawObjects = key.CloseShapeParam.DrawingObjects.CloneWithSameId();
                            CloseShapeTool? topContour = ShapeHelper.CloneCloseShapeWithSameId(key.TopBevelCloseShape);
                            CloseShapeTool? bottomContour = ShapeHelper.CloneCloseShapeWithSameId(key.BottomBevelCloseShape);
                            foreach (IDrawObject edge in item.Value)
                            {
                                AssignBevel(edge, newBevel);
                            }
                            AssignBevelToGeneratedEdges(newBevel, item.Value, key.CloseShapeParam.DrawingObjects);
                            if (needsContourUndo)
                            {
                                CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoBevelContourOffset(bevelShape.UniqueID, key.Id, topContour, bottomContour, drawObjects));
                            }
                            if (offsetType is 0 or 2)
                            {
                                BevelCuttingType bevelCuttingType = offsetType == 2 ? BevelCuttingType.Bottom : BevelCuttingType.Top;
                                BevelShapeHelper.UpdateOffsetBevelProperty(item.Key, bevelCuttingType, isOffset: true);
                                bool otherSideOffset = item.Key.CloseShapeParam.DrawingObjects.Any(edge => edge.ShapeParam.Bevel != null
                                    && (bevelCuttingType == BevelCuttingType.Top ? edge.ShapeParam.Bevel.OffsetBottomBevel : edge.ShapeParam.Bevel.OffsetTopBevel));
                                if (otherSideOffset)
                                {
                                    BevelShapeHelper.UpdateOffsetBevelProperty(item.Key, bevelCuttingType == BevelCuttingType.Top ? BevelCuttingType.Bottom : BevelCuttingType.Top, isOffset: true);
                                }
                            }
                            CloseShapeCuttingSequence.SetCloseShapeCuttingSequence(key, CurrentCanvas.ConfigurationSettings.BevelSetting.BevelCuttingSequence);
                        }
                        break;
                    }
                case 2:
                    BevelAssignment.AssignToShape(CurrentCanvas, bevelShape, newBevel, ref needsContourUndo);
                    CloseShapeCuttingSequence.SetCloseShapeCuttingSequence(bevelShape, CurrentCanvas.ConfigurationSettings.BevelSetting.BevelCuttingSequence);
                    break;
                default:
                    break;
            }
            BevelOffset.CurrentCanvas ??= CurrentCanvas;
            _ = BevelOffset.ApplyBevelOffset(bevelShape, recordUndo: true, resolveLoops: true);
            BevelShapeHelper.AssignBevelOnRemainingObjects(bevelShape, bevelMode);
            LoopHelper.CreateLoopsAutomaticOnBevelOperation(CurrentCanvas, bevelShape);
            BevelShapeHelper.DisableSideCutting(bevelShape);
            RegenerateLeads(wPFCamCanvas, bevelShape);
            CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
            ClearEdgeSelection(wPFCamCanvas);
            ReturnToSelection(wPFCamCanvas, isBevelEdgeSelectionModeOn: false);
            bevelShape.SetDirtyFlagOn();
            BevelShapeHelper.AdjustCamShapeInsideSheet(wPFCamCanvas, bevelShape);
            IsCanceled = false;
            CurrentCanvas.DoInvalidate();
        }

        private void ClearEdgeSelection(CamCanvas camCanvas)
        {
            if (camCanvas.CurrentCommand is PartialBevelEdgeCommand && bevelMode == 0)
            {
                SelectedEdges = null;
                CurrentCanvas.CurrentBevelCamShape = null;
                camCanvas.CurrentBevelCamShapeId = string.Empty;
                camCanvas.IsBevelEdgeSelectionModeOn = false;
                camCanvas.DataModel.RemoveSelectedObjects();
            }
        }

        private static void ReturnToSelection(CamCanvas camCanvas, bool isBevelEdgeSelectionModeOn)
        {
            camCanvas.SetCommand(new SelectCommand());
            camCanvas.IsBevelEdgeSelectionModeOn = isBevelEdgeSelectionModeOn;
        }

        private void AssignBevel(IDrawObject drawObject, IBevel bevel)
        {
            BevelAssignment.Assign(drawObject, bevel, ref needsContourUndo);
        }

        private void AssignBevelToGeneratedEdges(IBevel bevel, List<IDrawObject> firstDrawObjects, List<IDrawObject> secondDrawObjects)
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
                AssignBevelToBridgingEdges(BevelCuttingType.Top, bevel, enumerable, secondDrawObjects);
            }
            if (bevel.BottomHeight > 0.0)
            {
                AssignBevelToBridgingEdges(BevelCuttingType.Bottom, bevel, enumerable, secondDrawObjects);
            }
        }

        private void AssignBevelToBridgingEdges(BevelCuttingType bevelCuttingType, IBevel bevel, IEnumerable<IDrawObject> firstDrawObjects, IEnumerable<IDrawObject> secondDrawObjects)
        {
            List<IDrawObject> list = [];
            if (bevelCuttingType == BevelCuttingType.Top)
            {
                list = BevelShapeHelper.FindEdgesWithBevel(BevelCuttingType.Top, bevel.TopAngle, bevel.TopHeight, secondDrawObjects);
            }
            else if (bevelCuttingType == BevelCuttingType.Bottom)
            {
                list = BevelShapeHelper.FindEdgesWithBevel(BevelCuttingType.Bottom, bevel.BottomAngle, bevel.BottomHeight, secondDrawObjects);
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
            foreach (KeyValuePair<IDrawObject, int> corner in dictionary)
            {
                if (corner.Value >= 2)
                {
                    BevelAssignment.Assign(corner.Key, bevel, ref needsContourUndo);
                }
            }
        }

        private static bool IsSameBevelParameters(List<IDrawObject> drawingObjects)
        {
            return drawingObjects.Count != 0 && Enumerable.Range(0, drawingObjects.Count).All(i =>
                drawingObjects[i].ShapeParam.Bevel is { } bevel
                && drawingObjects[(i + 1) % drawingObjects.Count].ShapeParam.Bevel is { } next
                && bevel.AppliedOn == next.AppliedOn && bevel.BottomAngle == next.BottomAngle && bevel.BottomHeight == next.BottomHeight
                && bevel.SideHeight == next.SideHeight && bevel.TopAngle == next.TopAngle && bevel.TopHeight == next.TopHeight);
        }

        private static void RegenerateLeads(CamCanvas camCanvas, CAMShapeTool? camShape)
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
                ReturnToSelection(wPFCamCanvas ?? throw new UnreachableException("wPFCamCanvas has no value."), wPFCamCanvas.IsBevelEdgeSelectionModeOn);
                return false;
            }
            return true;
        }

    }
}
