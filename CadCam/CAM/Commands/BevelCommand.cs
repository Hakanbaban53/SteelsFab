using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.DrawingDialogs;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using SteelsFab.CadCam.Shared.UndoRedo;
using System.Diagnostics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SteelsFab.CadCam.CAM.Lead;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.Data;
using MessageBoxIcon = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAM.Commands
{
    internal class BevelCommand : BaseCommand
    {
        private int typeItem;

        private int mode;

        private double topAngle;

        private double topHeight;

        private double sideHeight;

        private double bottomAngle;

        private double bottomHeight;
        private bool changed;

        private bool MIsCanceled { get; set; }

        public bool IsCanceled => MIsCanceled;

        private CommonEnums.ApplyOperationMode ApplyOperationMode { get; set; }

        private readonly Dictionary<CloseShapeTool, Dictionary<int, IDrawObject>> closeShapeBevelShapeIndexMapping = [];
        private readonly Dictionary<CloseShapeTool, Dictionary<IDrawObject, UnitPoint>> innerCloseShapeBevelShapeIndexMapping = [];

        public BevelCommand()
        {
            CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
        }

        public override async void Execute()
        {
            await ApplyBevel().ConfigureAwait(true);
        }

        internal async Task ApplyBevel()
        {
            MIsCanceled = true;
            if (CurrentCanvas is not CamCanvas camCanvas || !CanExecute())
            {
                return;
            }
            bool isBevelEdgeSelectionModeOn;
            if (!(isBevelEdgeSelectionModeOn = camCanvas.IsBevelEdgeSelectionModeOn) && camCanvas.DataModel.SelectedCount > 1)
            {
                SetEdgeSelectionMode(camCanvas, isBevelEdgeSelectionModeOn);
                return;
            }
            CAMShapeTool? cAMShapeTool = null;
            List<string> edgeIds = [];
            BevelCuttingSequence? bevelCuttingSequence = null;
            CloseShapeCuttingSequence? closeShapeCuttingSequence = null;
            if (isBevelEdgeSelectionModeOn)
            {
                cAMShapeTool = (from camShape in camCanvas.DataModel.ActiveDrawingObjects.OfType<CAMShapeTool>()
                                where camShape.UniqueID == camCanvas.CurrentBevelCamShapeId
                                select camShape).FirstOrDefault();
                if (cAMShapeTool == null)
                {
                    SetEdgeSelectionMode(camCanvas, isBevelEdgeSelectionModeOn);
                    return;
                }
                camCanvas.DataModel.SelectedObjects.ToList().ForEach(secondDrawObject =>
                {
                    edgeIds.Add(secondDrawObject.Id);
                });
                mode = 0;
                IDrawObject otherDrawObject = camCanvas.DataModel.SelectedObjects.Last();
                CloseShapeTool? closeShapeTool = null;
                closeShapeTool = (!cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.Contains(otherDrawObject)) ? cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects.FirstOrDefault(closeShape => closeShape.CloseShapeParam.DrawingObjects.Contains(otherDrawObject)) : cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer;
                if (closeShapeTool != null)
                {
                    closeShapeCuttingSequence = closeShapeTool.CloseShapeCuttingSequence;
                }
            }
            else
            {
                cAMShapeTool = camCanvas.DataModel.SelectedObjects.First() as CAMShapeTool;
                mode = 2;
                if (cAMShapeTool != null)
                {
                    closeShapeCuttingSequence = cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeCuttingSequence;
                }
            }
            if (cAMShapeTool == null)
            {
                SetEdgeSelectionMode(camCanvas, isBevelEdgeSelectionModeOn);
                return;
            }
            if (!CloseShapeCuttingSequence.IsNullOrEmpty(closeShapeCuttingSequence) && closeShapeCuttingSequence.BevelCuttingSequence.Count() == 3)
            {
                List<BevelCuttingType> list = [.. closeShapeCuttingSequence.BevelCuttingSequence];
                bevelCuttingSequence = new BevelCuttingSequence(new KeyValuePair<BevelCuttingType, string>(list[0], list[0].ToString()), new KeyValuePair<BevelCuttingType, string>(list[1], list[1].ToString()), new KeyValuePair<BevelCuttingType, string>(list[2], list[2].ToString()));
            }
            List<CAMShapeTool> camShapes = [cAMShapeTool];
            Dictionary<IPartInfo, int> partInfosFromCamShapes = PartPanelHelper.GetPartInfosFromCamShapes(camShapes, camCanvas);
            if (partInfosFromCamShapes != null && partInfosFromCamShapes.Count > 0 && partInfosFromCamShapes.Any(entry => entry.Key is ConnectedPartInfo))
            {
                await camCanvas.ShowCommandMessage(CommonFunction.GetUIMessage("BEVEL_CAN_NOT_PERFORM_ON_CONNECTED_PARTS"), CommonFunction.GetUIMessage("OPERATION_FAILED"), MessageBoxIcon.Information).ConfigureAwait(true);
                SetEdgeSelectionMode(camCanvas, isBevelEdgeSelectionModeOn);
                return;
            }
            string text = MaterialThickness.FetchThicknessByMaterialThicknessID(CurrentCanvas.ConfigurationSettings.MaterialThicknessId);
            sideHeight = text.ConvertToDoubleSafe();
            BevelOffsetInput bevelOffsetInput = new()
            {
                TopAngle = topAngle,
                TopHeight = topHeight,
                SideHeight = sideHeight,
                BottomAngle = bottomAngle,
                BottomHeight = bottomHeight,
                Type = typeItem,
                Mode = mode
            };
            BevelOffsetInput otherBevelOffsetInput = bevelOffsetInput;
            IDrawObject? drawObject = null;
            if (!isBevelEdgeSelectionModeOn)
            {
                drawObject = cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.FirstOrDefault(secondDrawObject => secondDrawObject.ShapeParam.Bevel != null);
            }
            else if (IsSameBevelParameters([.. camCanvas.DataModel.SelectedObjects]))
            {
                drawObject = camCanvas.DataModel.SelectedObjects.FirstOrDefault();
            }
            if (drawObject != null && drawObject.ShapeParam.Bevel != null)
            {
                BevelOffsetInput secondBevelOffsetInput = new()
                {
                    TopAngle = drawObject.ShapeParam.Bevel.TopAngle,
                    TopHeight = drawObject.ShapeParam.Bevel.TopHeight,
                    SideHeight = drawObject.ShapeParam.Bevel.SideHeight,
                    BottomAngle = drawObject.ShapeParam.Bevel.BottomAngle,
                    BottomHeight = drawObject.ShapeParam.Bevel.BottomHeight,
                    Type = typeItem,
                    Mode = mode
                };
                otherBevelOffsetInput = secondBevelOffsetInput;
            }
            BevelOffset.CurrentCanvas ??= CurrentCanvas;
            BevelOffset.FetchMaterialThicknessDetails();
            BevelInputWithPreview form = new(camCanvas, otherBevelOffsetInput, cAMShapeTool, text.ConvertToDoubleSafe(), edgeIds, bevelCuttingSequence);
            await camCanvas.EditBevel(form).ConfigureAwait(true);
            if (form.ApplyOperationMode == CommonEnums.ApplyOperationMode.Cancel)
            {
                SetEdgeSelectionMode(camCanvas, isBevelEdgeSelectionModeOn);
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
            BevelVGroove otherBevelVGroove = bevelVGroove;
            cAMShapeTool.NeedToPreviewBevel = true;
            typeItem = form.BevelOffsetInput.Type;
            mode = form.BevelOffsetInput.Mode;
            topAngle = form.BevelOffsetInput.TopAngle % 360.0;
            topHeight = form.BevelOffsetInput.TopHeight;
            sideHeight = form.BevelOffsetInput.SideHeight;
            bottomAngle = form.BevelOffsetInput.BottomAngle % 360.0;
            bottomHeight = form.BevelOffsetInput.BottomHeight;
            ApplyOperationMode = form.ApplyOperationMode;
            CurrentCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            switch (mode)
            {
                case 0:
                    {
                        closeShapeBevelShapeIndexMapping.Clear();
                        innerCloseShapeBevelShapeIndexMapping.Clear();
                        Dictionary<CloseShapeTool, List<IDrawObject>> dictionary = BevelOffset.GetEdgesByContour(cAMShapeTool, edgeIds);
                        foreach (KeyValuePair<CloseShapeTool, List<IDrawObject>> item in dictionary)
                        {
                            CloseShapeTool key = item.Key;
                            List<IDrawObject> drawObjects = key.CloseShapeParam.DrawingObjects.CloneWithSameId();
                            CloseShapeTool? contour = ShapeHelper.CloneCloseShapeWithSameId(key.TopBevelCloseShape);
                            CloseShapeTool? otherCloseShape = ShapeHelper.CloneCloseShapeWithSameId(key.BottomBevelCloseShape);
                            foreach (IDrawObject thirdDrawObject in item.Value)
                            {
                                AssignBevel(thirdDrawObject, otherBevelVGroove);
                            }
                            List<string> texts = [.. item.Value.Select(secondDrawObject => secondDrawObject.Id)];
                            dynamic val;
                            if (key.IsOuterShape)
                            {
                                val = new Dictionary<int, IDrawObject>();
                                val = IndexSelectedEdges(key, texts);
                            }
                            else
                            {
                                val = new Dictionary<IDrawObject, UnitPoint>();
                                val = FindInnerBevelEdgeMidpoints(key, texts);
                            }
                            if (key.IsOuterShape)
                            {
                                if (!closeShapeBevelShapeIndexMapping.ContainsKey(key))
                                {
                                    closeShapeBevelShapeIndexMapping.Add(key, val);
                                }
                            }
                            else if (!innerCloseShapeBevelShapeIndexMapping.ContainsKey(key))
                            {
                                innerCloseShapeBevelShapeIndexMapping.Add(key, val);
                            }
                            AssignBevelToGeneratedEdges(otherBevelVGroove, item.Value, key.CloseShapeParam.DrawingObjects);
                            if (changed)
                            {
                                CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoBevelContourOffset(cAMShapeTool.UniqueID, key.Id, contour, otherCloseShape, drawObjects));
                            }
                            if (typeItem is 0 or 2)
                            {
                                BevelCuttingType bevelCuttingType = BevelCuttingType.Top;
                                if (typeItem == 2)
                                {
                                    bevelCuttingType = BevelCuttingType.Bottom;
                                }
                                BevelShapeHelper.UpdateOffsetBevelProperty(item.Key, bevelCuttingType, isOffset: true);
                                switch (bevelCuttingType)
                                {
                                    case BevelCuttingType.Top:
                                        if (item.Key.CloseShapeParam.DrawingObjects.Any(secondDrawObject => secondDrawObject.ShapeParam.Bevel != null && secondDrawObject.ShapeParam.Bevel.OffsetBottomBevel))
                                        {
                                            BevelShapeHelper.UpdateOffsetBevelProperty(item.Key, BevelCuttingType.Bottom, isOffset: true);
                                        }
                                        break;
                                    case BevelCuttingType.Bottom:
                                        if (item.Key.CloseShapeParam.DrawingObjects.Any(secondDrawObject => secondDrawObject.ShapeParam.Bevel != null && secondDrawObject.ShapeParam.Bevel.OffsetTopBevel))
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
                    ApplyBevelToContour(cAMShapeTool, otherBevelVGroove);
                    CloseShapeCuttingSequence.SetCloseShapeCuttingSequence(cAMShapeTool, CurrentCanvas.ConfigurationSettings.BevelSetting.BevelCuttingSequence);
                    break;
                default:
                    break;
            }
            BevelOffset.CurrentCanvas ??= CurrentCanvas;
            if (camCanvas.IsBevelEdgeSelectionModeOn)
            {
                ApplyBevelToSelectedPart(camCanvas, cAMShapeTool, otherBevelVGroove);
            }
            else
            {
                ApplyBevelToPart(camCanvas, cAMShapeTool, otherBevelVGroove);
            }
            CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
            SetEdgeSelectionMode(camCanvas, isBevelEdgeSelectionModeOn);
            MIsCanceled = false;
            CurrentCanvas.DoInvalidate();
        }

        public override bool CanExecute()
        {
            if (CurrentCanvas is not CamCanvas camCanvas)
            {
                return false;
            }
            if (camCanvas.DataModel.SelectedCount == 0)
            {
                _ = camCanvas.ShowCommandMessage(CommonFunction.GetUIMessage("SELECTION_ERROR_SELECTSHAPE"), CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxIcon.Error);
                SetEdgeSelectionMode(camCanvas, camCanvas.IsBevelEdgeSelectionModeOn);
                return false;
            }
            return true;
        }

        private static Dictionary<int, IDrawObject> IndexSelectedEdges(CloseShapeTool closeShape, List<string> texts)
        {
            Dictionary<int, IDrawObject> dictionary = [];
            for (int i = 0; i < closeShape.CloseShapeParam.DrawingObjects.Count; i++)
            {
                IDrawObject drawObject = closeShape.CloseShapeParam.DrawingObjects[i];
                if (texts.Contains(drawObject.Id))
                {
                    dictionary.Add(i, drawObject);
                }
            }
            return dictionary;
        }

        private static Dictionary<IDrawObject, UnitPoint> FindInnerBevelEdgeMidpoints(CloseShapeTool closeShape, List<string> texts)
        {
            Dictionary<IDrawObject, UnitPoint> dictionary = [];
            for (int i = 0; i < closeShape.CloseShapeParam.DrawingObjects.Count; i++)
            {
                IDrawObject drawObject = closeShape.CloseShapeParam.DrawingObjects[i];
                if (texts.Contains(drawObject.Id))
                {
                    UnitPoint midPoint = ShapeHelper.GetMidPoint(drawObject);
                    dictionary.Add(drawObject, midPoint);
                }
            }
            return dictionary;
        }

        private static void SetEdgeSelectionMode(CamCanvas camCanvas, bool isBevelEdgeSelectionModeOn)
        {
            camCanvas.SetCommand(new SelectCommand());
            camCanvas.IsBevelEdgeSelectionModeOn = isBevelEdgeSelectionModeOn;
        }

        private void ApplyBevelToContour(CAMShapeTool camShape, IBevel bevel)
        {
            _ = Configuration.GetConfiguration();
            CloseShapeTool closeShapeTool = ShapeHelper.CloneCloseShapeWithSameId(camShape.CAMShapeParam.RequireClosedShapeOuterLayer(), includeBevels: true);
            List<IDrawObject> drawingObjects = closeShapeTool.CloseShapeParam.DrawingObjects;
            CloseShapeTool? topBevelCloseShape = closeShapeTool.TopBevelCloseShape;
            CloseShapeTool? bottomBevelCloseShape = closeShapeTool.BottomBevelCloseShape;
            if (BevelShapeHelper.HasAnyBevelCloseShape(camShape.CAMShapeParam.ClosedShapeOuterLayer))
            {
                changed = true;
            }
            if (changed)
            {
                CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoBevelContourOffset(camShape.UniqueID, camShape.CAMShapeParam.RequireClosedShapeOuterLayer().Id, topBevelCloseShape, bottomBevelCloseShape, drawingObjects));
            }
            changed = false;
            foreach (CloseShapeTool closedShapeInnerObject in camShape.CAMShapeParam.ClosedShapeInnerObjects)
            {
                closeShapeTool = ShapeHelper.CloneCloseShapeWithSameId(closedShapeInnerObject, includeBevels: true);
                drawingObjects = closeShapeTool.CloseShapeParam.DrawingObjects;
                topBevelCloseShape = closeShapeTool.TopBevelCloseShape;
                bottomBevelCloseShape = closeShapeTool.BottomBevelCloseShape;
                if (BevelShapeHelper.HasAnyBevelCloseShape(closedShapeInnerObject))
                {
                    changed = true;
                }
                if (changed)
                {
                    CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoBevelContourOffset(camShape.UniqueID, closedShapeInnerObject.Id, topBevelCloseShape, bottomBevelCloseShape, drawingObjects));
                }
                changed = false;
            }
            DeleteBevelCommand deleteBevelCommand = new()
            {
                CurrentCanvas = CurrentCanvas
            };
            DeleteBevelCommand otherDeleteBevelCommand = deleteBevelCommand;
            otherDeleteBevelCommand.DeleteBothBevelForBevelCommand(camShape);
            foreach (IDrawObject drawingObject in camShape.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects)
            {
                BevelAssignment.Assign(drawingObject, bevel, ref changed);
            }
            foreach (CloseShapeTool otherClosedShapeInnerObject in camShape.CAMShapeParam.ClosedShapeInnerObjects)
            {
                closeShapeTool = ShapeHelper.CloneCloseShapeWithSameId(otherClosedShapeInnerObject, includeBevels: true);
                drawingObjects = closeShapeTool.CloseShapeParam.DrawingObjects;
                topBevelCloseShape = closeShapeTool.TopBevelCloseShape;
                bottomBevelCloseShape = closeShapeTool.BottomBevelCloseShape;
                foreach (IDrawObject otherDrawingObject in otherClosedShapeInnerObject.CloseShapeParam.DrawingObjects)
                {
                    BevelAssignment.Assign(otherDrawingObject, bevel, ref changed);
                }
                changed = false;
            }
        }

        private void AssignBevel(IDrawObject drawObject, IBevel bevel)
        {
            BevelAssignment.Assign(drawObject, bevel, ref changed);
        }

        private void AssignBevelToGeneratedEdges(IBevel bevel, List<IDrawObject> firstDrawObjects, List<IDrawObject> secondDrawObjects)
        {
            List<IDrawObject> generatedEdges = [.. secondDrawObjects.Where(edge => edge.ShapeParam.IsGeneratedObject() &&
                firstDrawObjects.Any(beveledEdge => ShapeHelper.IsObjectsConnected(beveledEdge, edge)))];
            if (generatedEdges.Count == 0)
            {
                return;
            }
            if (bevel.TopHeight > 0.0)
            {
                AssignBevelToCorners(BevelCuttingType.Top, bevel, generatedEdges, secondDrawObjects);
            }
            if (bevel.BottomHeight > 0.0)
            {
                AssignBevelToCorners(BevelCuttingType.Bottom, bevel, generatedEdges, secondDrawObjects);
            }
        }

        private void AssignBevelToCorners(BevelCuttingType bevelCuttingType, IBevel bevel, IReadOnlyList<IDrawObject> firstDrawObjects, IEnumerable<IDrawObject> secondDrawObjects)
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
            Dictionary<IDrawObject, int> dictionary = [];
            foreach (IDrawObject item in list)
            {
                if (item.ShapeParam.IsGeneratedObject())
                {
                    continue;
                }
                foreach (IDrawObject drawObject in firstDrawObjects)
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
            foreach (KeyValuePair<IDrawObject, int> cornerCount in dictionary)
            {
                if (cornerCount.Value >= 2)
                {
                    BevelAssignment.Assign(cornerCount.Key, bevel, ref changed);
                }
            }
        }

        private static bool IsSameBevelParameters(IReadOnlyList<IDrawObject> drawingObjects)
        {
            return drawingObjects.Count > 0 && drawingObjects[0].ShapeParam.Bevel is { } first &&
                drawingObjects.All(edge => edge.ShapeParam.Bevel is { } bevel &&
                    bevel.AppliedOn == first.AppliedOn && bevel.BottomAngle == first.BottomAngle &&
                    bevel.BottomHeight == first.BottomHeight && bevel.SideHeight == first.SideHeight &&
                    bevel.TopAngle == first.TopAngle && bevel.TopHeight == first.TopHeight);
        }

        private static void RegenerateLeads(CamCanvas camCanvas, List<CAMShapeTool> camShapes)
        {
            if (camShapes.IsNullOrEmpty())
            {
                return;
            }
            ToolPath toolPath = camCanvas.ToolPath;
            Dictionary<string, int> lookup = [];
            using (List<CAMShapeTool>.Enumerator enumerator = camShapes.GetEnumerator())
            {
                while (enumerator.MoveNext())
                {
                    Func<LeadPoint, bool>? func = null;
                    CAMShapeTool camShape = enumerator.Current;
                    func = leadPoint => leadPoint.CamShape != null && leadPoint.RequireCamShape().UniqueID == camShape.UniqueID;
                    List<LeadPoint> list = [.. toolPath.Where(func)];
                    if (!list.IsNullOrEmpty())
                    {
                        int num = toolPath.IndexOf(list.First());
                        if (num >= 0)
                        {
                            lookup.Add(camShape.UniqueID, num);
                        }
                    }
                }
            }
            if (lookup.Count == 0)
            {
                return;
            }
            List<CAMShapeTool> otherCamShapes = [.. camShapes.Where(cAMShapeTool => lookup.ContainsKey(cAMShapeTool.UniqueID))];
            List<LeadPoint>? leadPoints = LeadHelper.GenerateToolPathForParts(camCanvas, otherCamShapes);
            if (leadPoints.IsNullOrEmpty())
            {
                return;
            }
            IEnumerable<IGrouping<string, LeadPoint>> leadsByPart = leadPoints.GroupBy(lead => lead.RequireCamShape().UniqueID, StringComparer.Ordinal);
            foreach (CAMShapeTool item in otherCamShapes)
            {
                toolPath.DeleteAllLeadsOfCamShape(item);
            }
            foreach (IGrouping<string, LeadPoint> partLeads in leadsByPart)
            {
                int leadIndex = lookup[partLeads.Key];
                List<LeadPoint> otherLeadPoints = [.. partLeads];
                for (int index = 0; index < otherLeadPoints.Count; index++)
                {
                    if (leadIndex >= toolPath.Count)
                    {
                        toolPath.Add(otherLeadPoints[index]);
                    }
                    else
                    {
                        toolPath.Insert(leadIndex, otherLeadPoints[index]);
                    }
                    leadIndex++;
                }
            }
            toolPath.UpdateToolPathDrawing();
        }

        private void ApplyBevelToPart(CamCanvas canvas, CAMShapeTool camShape, IBevel bevel)
        {
            switch (ApplyOperationMode)
            {
                case CommonEnums.ApplyOperationMode.OnlyCurrentPart:
                    _ = ApplyOffset(camShape, canvas);
                    break;
                case CommonEnums.ApplyOperationMode.SamePositionParts:
                    {
                        _ = ApplyOffset(camShape, canvas);
                        List<CAMShapeTool> camShapes = [.. from cAMShapeTool in CurrentCanvas.DataModel.ActiveDrawingObjects.OfType<CAMShapeTool>()
                                                    where cAMShapeTool.UniqueID != camShape.UniqueID
                                                    select cAMShapeTool];
                        List<string> texts = ApplyBevelToMatchingParts(canvas, camShapes, camShape, bevel, sameRotationOnly: true);
                        if (!texts.IsNullOrEmpty())
                        {
                            List<CAMShapeTool> otherCamShapes = [.. camShapes.Where(cAMShapeTool => texts.Contains(cAMShapeTool.UniqueID))];
                            RegenerateLeads(canvas, otherCamShapes);
                        }
                        break;
                    }
                case CommonEnums.ApplyOperationMode.AllIdenticalParts:
                    {
                        _ = ApplyOffset(camShape, canvas);
                        List<CAMShapeTool> list = [.. from cAMShapeTool in CurrentCanvas.DataModel.ActiveDrawingObjects.OfType<CAMShapeTool>()
                                                   where cAMShapeTool.UniqueID != camShape.UniqueID
                                                   select cAMShapeTool];
                        List<string> otherTexts = ApplyBevelToMatchingParts(canvas, list, camShape, bevel, sameRotationOnly: false);
                        if (!otherTexts.IsNullOrEmpty())
                        {
                            List<CAMShapeTool> thirdCamShapes = [.. list.Where(cAMShapeTool => otherTexts.Contains(cAMShapeTool.UniqueID))];
                            RegenerateLeads(canvas, thirdCamShapes);
                        }
                        break;
                    }
                case CommonEnums.ApplyOperationMode.Cancel:
                default:
                    break;
            }
        }

        private List<string> ApplyBevelToMatchingParts(CamCanvas canvas, List<CAMShapeTool> camShapes, CAMShapeTool camShape, IBevel bevel, bool sameRotationOnly)
        {
            List<string> list = [];
            for (int i = 0; i < camShapes.Count; i++)
            {
                CAMShapeTool cAMShapeTool = camShapes[i];
                try
                {
                    if (BevelShapeHelper.IsValidPart(cAMShapeTool, camShape, sameRotationOnly))
                    {
                        BevelAssignment.AssignToShape(CurrentCanvas, cAMShapeTool, bevel, ref changed);
                        CloseShapeCuttingSequence.SetCloseShapeCuttingSequence(cAMShapeTool, CurrentCanvas.ConfigurationSettings.BevelSetting.BevelCuttingSequence);
                        _ = ApplyOffset(cAMShapeTool, canvas);
                        if (!list.Contains(cAMShapeTool.UniqueID))
                        {
                            list.Add(cAMShapeTool.UniqueID);
                        }
                    }
                }
                catch (Exception exception) when (ErrorPolicy.IsRecoverable(exception))
                {
                    ExceptionHelper.LogError(exception);
                }
            }
            return list;
        }

        private void ApplyBevelToSelectedPart(CamCanvas canvas, CAMShapeTool camShape, IBevel bevel)
        {
            switch (ApplyOperationMode)
            {
                case CommonEnums.ApplyOperationMode.OnlyCurrentPart:
                    {
                        _ = ApplyOffset(camShape, canvas);
                        List<CAMShapeTool> camShapes = [camShape];
                        List<CAMShapeTool> otherCamShapes = camShapes;
                        RegenerateLeads(canvas, otherCamShapes);
                        break;
                    }
                case CommonEnums.ApplyOperationMode.SamePositionParts:
                    {
                        if (!ApplyToOuterEdges(canvas, camShape, bevel))
                        {
                            break;
                        }
                        List<CAMShapeTool> thirdCamShapes = [.. from cAMShapeTool in CurrentCanvas.DataModel.ActiveDrawingObjects.OfType<CAMShapeTool>()
                                                    where cAMShapeTool.UniqueID != camShape.UniqueID
                                                    select cAMShapeTool];
                        List<string> texts = ApplyToSimilarParts(canvas, thirdCamShapes, camShape, bevel, sameRotationOnly: true);
                        if (!texts.IsNullOrEmpty())
                        {
                            List<CAMShapeTool> fourthCamShapes = [.. thirdCamShapes.Where(cAMShapeTool => texts.Contains(cAMShapeTool.UniqueID))];
                            RegenerateLeads(canvas, fourthCamShapes);
                        }
                        break;
                    }
                case CommonEnums.ApplyOperationMode.AllIdenticalParts:
                    {
                        if (!ApplyToOuterEdges(canvas, camShape, bevel))
                        {
                            break;
                        }
                        List<CAMShapeTool> list = [.. from cAMShapeTool in CurrentCanvas.DataModel.ActiveDrawingObjects.OfType<CAMShapeTool>()
                                                   where cAMShapeTool.UniqueID != camShape.UniqueID
                                                   select cAMShapeTool];
                        List<string> otherTexts = ApplyToSimilarParts(canvas, list, camShape, bevel, sameRotationOnly: false);
                        if (!otherTexts.IsNullOrEmpty())
                        {
                            List<CAMShapeTool> secondCamShapes = [.. list.Where(cAMShapeTool => otherTexts.Contains(cAMShapeTool.UniqueID))];
                            RegenerateLeads(canvas, secondCamShapes);
                        }
                        break;
                    }
                case CommonEnums.ApplyOperationMode.Cancel:
                    break;
                default:
                    break;
            }
        }

        private bool ApplyToOuterEdges(CamCanvas canvas, CAMShapeTool camShape, IBevel bevel)
        {
            List<string> edgeIds = [];
            CloseShapeTool? closeShapeTool = null;
            foreach (KeyValuePair<CloseShapeTool, Dictionary<int, IDrawObject>> item in closeShapeBevelShapeIndexMapping)
            {
                closeShapeTool = item.Key;
                Dictionary<int, IDrawObject> value = item.Value;
                List<string> collection = [.. value.Select(entry => entry.Value.Id)];
                edgeIds.AddRange(collection);
            }
            foreach (KeyValuePair<CloseShapeTool, Dictionary<IDrawObject, UnitPoint>> innerEdges in innerCloseShapeBevelShapeIndexMapping)
            {
                closeShapeTool = innerEdges.Key;
                Dictionary<IDrawObject, UnitPoint> edgePoints = innerEdges.Value;
                _ = edgePoints.Select(otherEntry => otherEntry.Key.Id).ToList();
                if (closeShapeTool.IsOuterShape)
                {
                    continue;
                }
                List<UnitPoint> unitPoints = MapPointsBetweenParts(edgePoints, camShape, camShape);
                List<string> list = EdgeIdsAtPoints(closeShapeTool, unitPoints, closeShapeTool);
                if (!list.IsNullOrEmpty())
                {
                    edgeIds.AddRange(list);
                }
                List<CloseShapeTool>? otherInnerContours = ShapeHelper.GetOtherInnerContours(camShape, closeShapeTool, BevelCuttingType.Side);
                List<CloseShapeTool>? closeShapes = otherInnerContours == null ? null : ShapeHelper.ApplyRotationToInnerContours(camShape, otherInnerContours, BevelCuttingType.Side);
                if (!closeShapes.IsNullOrEmpty())
                {
                    unitPoints = MapPointsBetweenParts(edgePoints, camShape, camShape);
                    List<string>? midpointMatches = MatchEdgesByMidpoint(closeShapes, unitPoints, closeShapeTool);
                    if (!midpointMatches.IsNullOrEmpty())
                    {
                        List<string> otherCollection = [.. midpointMatches.Where(id => !edgeIds.Contains(id))];
                        edgeIds.AddRange(otherCollection);
                    }
                }
                ShapeHelper.ResetRotationAngles(otherInnerContours);
            }
            return !edgeIds.IsNullOrEmpty() && ApplyToEdges(camShape, edgeIds, bevel) && ReapplyBevel(canvas, camShape, edgeIds, bevel);
        }

        private static List<string>? MatchEdgesByIndex(List<CloseShapeTool> closeShapes, Dictionary<int, IDrawObject> lookup, CloseShapeTool secondCloseShape)
        {
            if (closeShapes.IsNullOrEmpty())
            {
                return null;
            }
            List<string> list = [];
            for (int i = 0; i < closeShapes.Count; i++)
            {
                List<string> matchedIds = [];
                CloseShapeTool firstCloseShape = closeShapes[i];
                List<string> indexMatches = EdgeIdsAtIndexes(firstCloseShape, lookup, secondCloseShape);
                if (!indexMatches.IsNullOrEmpty())
                {
                    matchedIds.AddRange(indexMatches);
                }
                if (!matchedIds.IsNullOrEmpty())
                {
                    List<string> result = matchedIds;
                    if (!result.IsNullOrEmpty())
                    {
                        list.AddRange(result);
                    }
                }
            }
            return list;
        }

        private static List<string>? MatchEdgesByMidpoint(List<CloseShapeTool> closeShapes, List<UnitPoint> unitPoints, CloseShapeTool closeShapeTool)
        {
            if (closeShapes.IsNullOrEmpty())
            {
                return null;
            }
            List<string> list = [];
            for (int i = 0; i < closeShapes.Count; i++)
            {
                List<string> matchedIds = [];
                CloseShapeTool firstCloseShape = closeShapes[i];
                List<string> pointMatches = EdgeIdsAtPoints(firstCloseShape, unitPoints, closeShapeTool);
                if (!pointMatches.IsNullOrEmpty())
                {
                    matchedIds.AddRange(pointMatches);
                }
                if (!matchedIds.IsNullOrEmpty())
                {
                    List<string> result = matchedIds;
                    if (!result.IsNullOrEmpty())
                    {
                        list.AddRange(result);
                    }
                }
            }
            return list;
        }

        private static List<string> EdgeIdsAtIndexes(CloseShapeTool firstCloseShape, Dictionary<int, IDrawObject> lookup, CloseShapeTool secondCloseShape)
        {
            List<IDrawObject> drawingObjects = firstCloseShape.CloseShapeParam.DrawingObjects;
            List<string> list = [];
            if (secondCloseShape.CloseShapeParam.DrawingObjects.Count == drawingObjects.Count)
            {
                for (int i = 0; i < drawingObjects.Count; i++)
                {
                    IDrawObject drawObject = drawingObjects[i];
                    if (lookup.TryGetValue(i, out IDrawObject? otherDrawObject))
                    {
                        if (otherDrawObject != null && otherDrawObject.ObjectType == drawObject.ObjectType)
                        {
                            list.Add(drawObject.Id);
                        }
                    }
                }
            }
            else
            {
                Dictionary<int, IDrawObject>.ValueCollection values = lookup.Values;
                List<int> edgeIndexes = [];
                using (Dictionary<int, string>.Enumerator enumerator = (secondCloseShape.CloseShapeParam.OriginalDrawingObjectMapping ?? throw new UnreachableException("OriginalDrawingObjectMapping has no value.")).GetEnumerator())
                {
                    while (enumerator.MoveNext())
                    {
                        Func<IDrawObject, bool>? func = null;
                        KeyValuePair<int, string> current = enumerator.Current;
                        func = secondDrawObject =>
                        {
                            string id = secondDrawObject.Id;
                            KeyValuePair<int, string> otherKeyValuePair = current;
                            return id == otherKeyValuePair.Value;
                        };
                        if (values.Any(func))
                        {
                            KeyValuePair<int, string> keyValuePair = current;
                            edgeIndexes.Add(keyValuePair.Key);
                        }
                    }
                }
                for (int num = 0; num < drawingObjects.Count; num++)
                {
                    IDrawObject thirdDrawObject = drawingObjects[num];
                    if (edgeIndexes.Contains(num))
                    {
                        list.Add(thirdDrawObject.Id);
                    }
                }
            }
            return list;
        }

        private static List<string> EdgeIdsAtPoints(CloseShapeTool firstCloseShape, List<UnitPoint> unitPoints, CloseShapeTool secondCloseShape)
        {
            List<IDrawObject> drawingObjects = firstCloseShape.CloseShapeParam.DrawingObjects;
            List<string> list = [];
            double hitWidth = 0.1;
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

        private List<string> ApplyToSimilarParts(CamCanvas canvas, List<CAMShapeTool> camShapes, CAMShapeTool camShape, IBevel bevel, bool sameRotationOnly)
        {
            List<string> list = [];
            for (int i = 0; i < camShapes.Count; i++)
            {
                CAMShapeTool cAMShapeTool = camShapes[i];
                try
                {
                    List<string> edgeIds = [];
                    if (!BevelShapeHelper.IsValidPart(cAMShapeTool, camShape, sameRotationOnly))
                    {
                        continue;
                    }
                    CloseShapeTool? closeShape = null;
                    foreach (KeyValuePair<CloseShapeTool, Dictionary<int, IDrawObject>> item in closeShapeBevelShapeIndexMapping)
                    {
                        closeShape = item.Key;
                        Dictionary<int, IDrawObject> value = item.Value;
                        List<CloseShapeTool> closeShapes = [cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer()];
                        List<CloseShapeTool> otherCloseShapes = closeShapes;
                        List<string>? indexMatches = MatchEdgesByIndex(otherCloseShapes, value, closeShape);
                        if (!indexMatches.IsNullOrEmpty())
                        {
                            edgeIds.AddRange(indexMatches);
                        }
                    }
                    foreach (KeyValuePair<CloseShapeTool, Dictionary<IDrawObject, UnitPoint>> innerEdges in innerCloseShapeBevelShapeIndexMapping)
                    {
                        closeShape = innerEdges.Key;
                        Dictionary<IDrawObject, UnitPoint> edgePoints = innerEdges.Value;
                        _ = edgePoints.Select(entry => entry.Key.Id).ToList();
                        if (closeShape.IsOuterShape)
                        {
                            continue;
                        }
                        CloseShapeTool? closeShapeTool = cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects.FirstOrDefault(otherCloseShapeTool => otherCloseShapeTool.FamilyId == closeShape.FamilyId);
                        if (closeShapeTool == null)
                        {
                            continue;
                        }
                        List<UnitPoint> unitPoints = MapPointsBetweenParts(edgePoints, camShape, cAMShapeTool);
                        List<string> pointMatches = EdgeIdsAtPoints(closeShapeTool, unitPoints, closeShapeTool);
                        if (!pointMatches.IsNullOrEmpty())
                        {
                            edgeIds.AddRange(pointMatches);
                        }
                        List<CloseShapeTool>? otherInnerContours = ShapeHelper.GetOtherInnerContours(camShape, closeShape, BevelCuttingType.Side);
                        List<CloseShapeTool>? thirdCloseShapes = otherInnerContours == null ? null : ShapeHelper.ApplyRotationToInnerContours(cAMShapeTool, otherInnerContours, BevelCuttingType.Side);
                        if (!thirdCloseShapes.IsNullOrEmpty())
                        {
                            unitPoints = MapPointsBetweenParts(edgePoints, camShape, cAMShapeTool);
                            List<string>? midpointMatches = MatchEdgesByMidpoint(thirdCloseShapes, unitPoints, closeShapeTool);
                            if (!midpointMatches.IsNullOrEmpty())
                            {
                                List<string> collection = [.. midpointMatches.Where(id => !edgeIds.Contains(id))];
                                edgeIds.AddRange(collection);
                            }
                        }
                        ShapeHelper.ResetRotationAngles(otherInnerContours);
                        ShapeHelper.ResetRotationAngles(thirdCloseShapes);
                    }
                    _ = ReapplyBevel(canvas, cAMShapeTool, edgeIds, bevel);
                    if (!list.Contains(cAMShapeTool.UniqueID))
                    {
                        list.Add(cAMShapeTool.UniqueID);
                    }
                }
                catch (Exception exception) when (ErrorPolicy.IsRecoverable(exception))
                {
                    ExceptionHelper.LogError(exception);
                }
            }
            return list;
        }

        internal static List<UnitPoint> MapPointsBetweenParts(Dictionary<IDrawObject, UnitPoint> lookup, CAMShapeTool firstCamShape, CAMShapeTool secondCamShape)
        {
            Configuration configuration = Configuration.GetConfiguration();
            List<UnitPoint> list = [];
            UnitPoint centerOfGravityPoint = firstCamShape.CenterOfGravityPoint;
            UnitPoint unitPoint = UnitPoint.Empty;
            UnitPoint secondUnitPoint = UnitPoint.Empty;
            UnitPoint thirdUnitPoint = UnitPoint.Empty;
            UnitPoint fourthUnitPoint = UnitPoint.Empty;
            double num = 0.0;
            foreach (KeyValuePair<IDrawObject, UnitPoint> edgePoint in lookup)
            {
                UnitPoint value = edgePoint.Value;
                if (firstCamShape.RotationAngle != 0.0)
                {
                    num = firstCamShape.RotationAngle;
                    unitPoint = PointHelper.GetRotatedPoint(value, centerOfGravityPoint, (double)configuration.FirstRotation - num);
                    secondUnitPoint = PointHelper.GetRotatedPoint(value, centerOfGravityPoint, (double)configuration.SecondRotation - num);
                    thirdUnitPoint = PointHelper.GetRotatedPoint(value, centerOfGravityPoint, (double)configuration.ThirdRotation - num);
                    fourthUnitPoint = PointHelper.GetRotatedPoint(value, centerOfGravityPoint, (double)configuration.FourthRotation - num);
                }
                else
                {
                    switch (firstCamShape.Rotation)
                    {
                        case 0:
                        case 1:
                            num = configuration.FirstRotation;
                            unitPoint = value;
                            secondUnitPoint = PointHelper.GetRotatedPoint(value, centerOfGravityPoint, configuration.SecondRotation - configuration.FirstRotation);
                            thirdUnitPoint = PointHelper.GetRotatedPoint(value, centerOfGravityPoint, configuration.ThirdRotation - configuration.FirstRotation);
                            fourthUnitPoint = PointHelper.GetRotatedPoint(value, centerOfGravityPoint, configuration.FourthRotation - configuration.FirstRotation);
                            break;
                        case 2:
                            num = configuration.SecondRotation;
                            unitPoint = PointHelper.GetRotatedPoint(value, centerOfGravityPoint, configuration.FirstRotation - configuration.SecondRotation);
                            secondUnitPoint = value;
                            thirdUnitPoint = PointHelper.GetRotatedPoint(value, centerOfGravityPoint, configuration.ThirdRotation - configuration.SecondRotation);
                            fourthUnitPoint = PointHelper.GetRotatedPoint(value, centerOfGravityPoint, configuration.FourthRotation - configuration.SecondRotation);
                            break;
                        case 3:
                            num = configuration.ThirdRotation;
                            unitPoint = PointHelper.GetRotatedPoint(value, centerOfGravityPoint, configuration.FirstRotation - configuration.ThirdRotation);
                            secondUnitPoint = PointHelper.GetRotatedPoint(value, centerOfGravityPoint, configuration.SecondRotation - configuration.ThirdRotation);
                            thirdUnitPoint = value;
                            fourthUnitPoint = PointHelper.GetRotatedPoint(value, centerOfGravityPoint, configuration.FourthRotation - configuration.ThirdRotation);
                            break;
                        case 4:
                            num = configuration.FourthRotation;
                            unitPoint = PointHelper.GetRotatedPoint(value, centerOfGravityPoint, configuration.FirstRotation - configuration.FourthRotation);
                            secondUnitPoint = PointHelper.GetRotatedPoint(value, centerOfGravityPoint, configuration.SecondRotation - configuration.FourthRotation);
                            thirdUnitPoint = PointHelper.GetRotatedPoint(value, centerOfGravityPoint, configuration.ThirdRotation - configuration.FourthRotation);
                            fourthUnitPoint = value;
                            break;
                        default:
                            break;
                    }
                }
                UnitPoint item = LeadHelper.MapPointBetweenParts(firstCamShape, secondCamShape, centerOfGravityPoint, value, unitPoint, secondUnitPoint, thirdUnitPoint, fourthUnitPoint, num);
                list.Add(item);
            }
            return list;
        }

        public static void DeleteBevelData(IDrawObject drawObject)
        {
            ArgumentNullException.ThrowIfNull(drawObject);
            if (drawObject.ShapeParam.HasBevel())
            {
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
            }
        }

        public static void DeletCloseShapeBevelData(CloseShapeTool? closeShape)
        {
            if (closeShape == null)
            {
                return;
            }
            for (int i = 0; i < closeShape.CloseShapeParam.DrawingObjects.Count; i++)
            {
                IDrawObject drawObject = closeShape.CloseShapeParam.DrawingObjects[i];
                if (drawObject.ShapeParam.HasBevel())
                {
                    DeleteBevelData(drawObject);
                }
            }
            closeShape.IsTopBevelDirty = true;
            closeShape.IsBottomBevelDirty = true;
        }

        private void DeleteAndApplyBevel(CAMShapeTool camShapeTool, List<string> edgeIds, IBevel bevel)
        {
            Dictionary<CloseShapeTool, List<IDrawObject>> dictionary = BevelOffset.GetEdgesByContour(camShapeTool, edgeIds);
            foreach (KeyValuePair<CloseShapeTool, List<IDrawObject>> item in dictionary)
            {
                CloseShapeTool key = item.Key;
                List<IDrawObject> drawObjects = key.CloseShapeParam.DrawingObjects.CloneWithSameId();
                CloseShapeTool? contour = ShapeHelper.CloneCloseShapeWithSameId(key.TopBevelCloseShape);
                CloseShapeTool? closeShape = ShapeHelper.CloneCloseShapeWithSameId(key.BottomBevelCloseShape);
                DeletCloseShapeBevelData(key);
                if (BevelShapeHelper.HasAnyBevelCloseShape(key))
                {
                    key.IsTopBevelDirty = true;
                    key.IsBottomBevelDirty = true;
                }
                foreach (IDrawObject drawObject in item.Value)
                {
                    AssignBevel(drawObject, bevel);
                }
                AssignBevelToGeneratedEdges(bevel, item.Value, key.CloseShapeParam.DrawingObjects);
                CloseShapeCuttingSequence.SetCloseShapeCuttingSequence(key, CurrentCanvas.ConfigurationSettings.BevelSetting.BevelCuttingSequence);
                if (changed)
                {
                    CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoBevelContourOffset(camShapeTool.UniqueID, key.Id, contour, closeShape, drawObjects));
                }
            }
        }

        private bool ApplyToEdges(CAMShapeTool camShape, List<string> edgeIds, IBevel bevel)
        {
            if (edgeIds.IsNullOrEmpty())
            {
                return false;
            }
            try
            {
                if (PreviewBevel(camShape, bevel, edgeIds))
                {
                    return true;
                }
                string message = BevelOffsetLimit.GetTooSmallOffsetMessage(BevelCuttingType.Top, bevel.TopHeight, bevel.TopAngle)
                    ?? BevelOffsetLimit.GetTooSmallOffsetMessage(BevelCuttingType.Bottom, bevel.BottomHeight, bevel.BottomAngle)
                    ?? CommonFunction.GetUIMessage("TOP_BEVEL_IS_NOT_POSSIBLE_FOR_GIVEN_PARAMETERS");
                _ = CurrentCanvas.ShowCommandMessage(message, CommonFunction.GetUIMessage("BEVEL"), MessageBoxIcon.Warning);
                return false;
            }
            catch (Exception exception) when (ErrorPolicy.IsRecoverable(exception))
            {
                ExceptionHelper.LogError(exception);
            }
            return false;
        }

        private bool ReapplyBevel(CamCanvas canvas, CAMShapeTool camShape, List<string> edgeIds, IBevel bevel)
        {
            DeleteAndApplyBevel(camShape, edgeIds, bevel);
            return ApplyOffset(camShape, canvas);
        }

        private bool ApplyOffset(CAMShapeTool camShape, CamCanvas camCanvas)
        {
            bool result;
            if (result = BevelOffset.ApplyBevelOffset(camShape, recordUndo: false, resolveLoops: true))
            {
                BevelShapeHelper.AssignBevelOnRemainingObjects(camShape, mode);
                LoopHelper.CreateLoopsAutomaticOnBevelOperation(CurrentCanvas, camShape);
                BevelShapeHelper.DisableSideCutting(camShape);
                BevelShapeHelper.AdjustCamShapeInsideSheet(camCanvas, camShape);
                camShape.SetDirtyFlagOn();
            }
            return result;
        }

        private bool PreviewBevel(CAMShapeTool camShape, IBevel bevel, List<string> edgeIds)
        {
            string text = MaterialThickness.FetchThicknessByMaterialThicknessID(CurrentCanvas.ConfigurationSettings.MaterialThicknessId);
            Preview3DBevelHelper.Initialize3DPreview(CurrentCanvas, camShape, bevel.AppliedOn, text.ConvertToDoubleSafe(), edgeIds);
            Preview3DBevelHelper.GeneratePreviewDataOnDemand(bevel);
            Preview3DBevelHelper.Dispose();
            return IsPreviewProper();
        }

        private static bool IsPreviewProper()
        {
            return Preview3DBevelHelper.IsTopBevelProper && Preview3DBevelHelper.IsBottomBevelProper;
        }

    }
}
