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
            BevelCuttingSequence? bevelCuttingSequence_ = null;
            CloseShapeCuttingSequence? closeShapeCuttingSequence = null;
            if (isBevelEdgeSelectionModeOn)
            {
                cAMShapeTool = (from camshapeTool_0 in camCanvas.DataModel.ActiveDrawingObjects.OfType<CAMShapeTool>()
                                where camshapeTool_0.UniqueID == camCanvas.CurrentBevelCamShapeId
                                select camshapeTool_0).FirstOrDefault();
                if (cAMShapeTool == null)
                {
                    SetEdgeSelectionMode(camCanvas, isBevelEdgeSelectionModeOn);
                    return;
                }
                camCanvas.DataModel.SelectedObjects.ToList().ForEach(drawObject2 =>
                {
                    edgeIds.Add(drawObject2.Id);
                });
                int_1 = 0;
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
                int_1 = 2;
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
                bevelCuttingSequence_ = new BevelCuttingSequence(new KeyValuePair<BevelCuttingType, string>(list[0], list[0].ToString()), new KeyValuePair<BevelCuttingType, string>(list[1], list[1].ToString()), new KeyValuePair<BevelCuttingType, string>(list[2], list[2].ToString()));
            }
            List<CAMShapeTool> camShapes = [cAMShapeTool];
            Dictionary<IPartInfo, int> partInfosFromCamShapes = PartPanelHelper.GetPartInfosFromCamShapes(camShapes, camCanvas);
            if (partInfosFromCamShapes != null && partInfosFromCamShapes.Count > 0 && partInfosFromCamShapes.Any(keyValuePair_0 => keyValuePair_0.Key is ConnectedPartInfo))
            {
                await camCanvas.ShowCommandMessage(CommonFunction.GetUIMessage("BEVEL_CAN_NOT_PERFORM_ON_CONNECTED_PARTS"), CommonFunction.GetUIMessage("OPERATION_FAILED"), MessageBoxIcon.Information).ConfigureAwait(true);
                SetEdgeSelectionMode(camCanvas, isBevelEdgeSelectionModeOn);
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
            else if (IsSameBevelParameters([.. camCanvas.DataModel.SelectedObjects]))
            {
                drawObject = camCanvas.DataModel.SelectedObjects.FirstOrDefault();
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
            BevelInputWithPreview form = new(camCanvas, bevelOffsetInput_, cAMShapeTool, text.ConvertToDoubleSafe(), edgeIds, bevelCuttingSequence_);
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
            BevelVGroove ibevel_ = bevelVGroove;
            cAMShapeTool.NeedToPreviewBevel = true;
            int_0 = form.BevelOffsetInput.Type;
            int_1 = form.BevelOffsetInput.Mode;
            double_0 = form.BevelOffsetInput.TopAngle % 360.0;
            double_1 = form.BevelOffsetInput.TopHeight;
            double_2 = form.BevelOffsetInput.SideHeight;
            double_3 = form.BevelOffsetInput.BottomAngle % 360.0;
            double_4 = form.BevelOffsetInput.BottomHeight;
            ApplyOperationMode = form.ApplyOperationMode;
            CurrentCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            switch (int_1)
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
                            CloseShapeTool? closeShapeTool_ = ShapeHelper.CloneCloseShapeWithSameId(key.TopBevelCloseShape);
                            CloseShapeTool? otherCloseShape = ShapeHelper.CloneCloseShapeWithSameId(key.BottomBevelCloseShape);
                            foreach (IDrawObject thirdDrawObject in item.Value)
                            {
                                AssignBevel(thirdDrawObject, ibevel_);
                            }
                            List<string> list_2 = [.. item.Value.Select(drawObject2 => drawObject2.Id)];
                            dynamic val;
                            if (key.IsOuterShape)
                            {
                                val = new Dictionary<int, IDrawObject>();
                                val = IndexSelectedEdges(key, list_2);
                            }
                            else
                            {
                                val = new Dictionary<IDrawObject, UnitPoint>();
                                val = FindInnerBevelEdgeMidpoints(key, list_2);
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
                            AssignBevelToGeneratedEdges(ibevel_, item.Value, key.CloseShapeParam.DrawingObjects);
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
                                BevelShapeHelper.UpdateOffsetBevelProperty(item.Key, bevelCuttingType, bool1: true);
                                switch (bevelCuttingType)
                                {
                                    case BevelCuttingType.Top:
                                        if (item.Key.CloseShapeParam.DrawingObjects.Any(drawObject2 => drawObject2.ShapeParam.Bevel != null && drawObject2.ShapeParam.Bevel.OffsetBottomBevel))
                                        {
                                            BevelShapeHelper.UpdateOffsetBevelProperty(item.Key, BevelCuttingType.Bottom, bool1: true);
                                        }
                                        break;
                                    case BevelCuttingType.Bottom:
                                        if (item.Key.CloseShapeParam.DrawingObjects.Any(drawObject2 => drawObject2.ShapeParam.Bevel != null && drawObject2.ShapeParam.Bevel.OffsetTopBevel))
                                        {
                                            BevelShapeHelper.UpdateOffsetBevelProperty(item.Key, BevelCuttingType.Top, bool1: true);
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
                    ApplyBevelToContour(cAMShapeTool, ibevel_);
                    CloseShapeCuttingSequence.SetCloseShapeCuttingSequence(cAMShapeTool, CurrentCanvas.ConfigurationSettings.BevelSetting.BevelCuttingSequence);
                    break;
                default:
                    break;
            }
            BevelOffset.CurrentCanvas ??= CurrentCanvas;
            if (camCanvas.IsBevelEdgeSelectionModeOn)
            {
                ApplyBevelToSelectedPart(camCanvas, cAMShapeTool, ibevel_);
            }
            else
            {
                ApplyBevelToPart(camCanvas, cAMShapeTool, ibevel_);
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

        private static Dictionary<int, IDrawObject> IndexSelectedEdges(CloseShapeTool closeShape, List<string> list_0)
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

        private static Dictionary<IDrawObject, UnitPoint> FindInnerBevelEdgeMidpoints(CloseShapeTool closeShape, List<string> list_0)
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

        private static void SetEdgeSelectionMode(CamCanvas camCanvas, bool isBevelEdgeSelectionModeOn)
        {
            camCanvas.SetCommand(new SelectCommand());
            camCanvas.IsBevelEdgeSelectionModeOn = isBevelEdgeSelectionModeOn;
        }

        private void ApplyBevelToContour(CAMShapeTool camShape, IBevel bevel)
        {
            _ = Configuration.GetConfiguration();
            CloseShapeTool closeShapeTool = ShapeHelper.CloneCloseShapeWithSameId(camShape.CAMShapeParam.RequireClosedShapeOuterLayer(), bool0: true);
            List<IDrawObject> drawingObjects = closeShapeTool.CloseShapeParam.DrawingObjects;
            CloseShapeTool? topBevelCloseShape = closeShapeTool.TopBevelCloseShape;
            CloseShapeTool? bottomBevelCloseShape = closeShapeTool.BottomBevelCloseShape;
            if (BevelShapeHelper.HasAnyBevelCloseShape(camShape.CAMShapeParam.ClosedShapeOuterLayer))
            {
                bool_3 = true;
            }
            if (bool_3)
            {
                CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoBevelContourOffset(camShape.UniqueID, camShape.CAMShapeParam.RequireClosedShapeOuterLayer().Id, topBevelCloseShape, bottomBevelCloseShape, drawingObjects));
            }
            bool_3 = false;
            foreach (CloseShapeTool closedShapeInnerObject in camShape.CAMShapeParam.ClosedShapeInnerObjects)
            {
                closeShapeTool = ShapeHelper.CloneCloseShapeWithSameId(closedShapeInnerObject, bool0: true);
                drawingObjects = closeShapeTool.CloseShapeParam.DrawingObjects;
                topBevelCloseShape = closeShapeTool.TopBevelCloseShape;
                bottomBevelCloseShape = closeShapeTool.BottomBevelCloseShape;
                if (BevelShapeHelper.HasAnyBevelCloseShape(closedShapeInnerObject))
                {
                    bool_3 = true;
                }
                if (bool_3)
                {
                    CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoBevelContourOffset(camShape.UniqueID, closedShapeInnerObject.Id, topBevelCloseShape, bottomBevelCloseShape, drawingObjects));
                }
                bool_3 = false;
            }
            DeleteBevelCommand deleteBevelCommand = new()
            {
                CurrentCanvas = CurrentCanvas
            };
            DeleteBevelCommand deleteBevelCommand2 = deleteBevelCommand;
            deleteBevelCommand2.DeleteBothBevelForBevelCommand(camShape);
            foreach (IDrawObject drawingObject in camShape.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects)
            {
                BevelAssignment.Assign(drawingObject, bevel, ref bool_3);
            }
            foreach (CloseShapeTool closedShapeInnerObject2 in camShape.CAMShapeParam.ClosedShapeInnerObjects)
            {
                closeShapeTool = ShapeHelper.CloneCloseShapeWithSameId(closedShapeInnerObject2, bool0: true);
                drawingObjects = closeShapeTool.CloseShapeParam.DrawingObjects;
                topBevelCloseShape = closeShapeTool.TopBevelCloseShape;
                bottomBevelCloseShape = closeShapeTool.BottomBevelCloseShape;
                foreach (IDrawObject drawingObject2 in closedShapeInnerObject2.CloseShapeParam.DrawingObjects)
                {
                    BevelAssignment.Assign(drawingObject2, bevel, ref bool_3);
                }
                bool_3 = false;
            }
        }

        private void AssignBevel(IDrawObject drawObject, IBevel bevel)
        {
            BevelAssignment.Assign(drawObject, bevel, ref bool_3);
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
                    list = BevelShapeHelper.Smethod17(BevelCuttingType.Top, bevel.TopAngle, bevel.TopHeight, secondDrawObjects);
                    break;
                case BevelCuttingType.Bottom:
                    list = BevelShapeHelper.Smethod17(BevelCuttingType.Bottom, bevel.BottomAngle, bevel.BottomHeight, secondDrawObjects);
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
            foreach (KeyValuePair<IDrawObject, int> item3 in dictionary)
            {
                if (item3.Value >= 2)
                {
                    BevelAssignment.Assign(item3.Key, bevel, ref bool_3);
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
            Dictionary<string, int> dictionary_0 = [];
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
                            dictionary_0.Add(camShape.UniqueID, num);
                        }
                    }
                }
            }
            if (dictionary_0.Count == 0)
            {
                return;
            }
            List<CAMShapeTool> otherCamShapes = [.. camShapes.Where(cAMShapeTool => dictionary_0.ContainsKey(cAMShapeTool.UniqueID))];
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
                int num2 = dictionary_0[partLeads.Key];
                List<LeadPoint> otherLeadPoints = [.. partLeads];
                for (int index = 0; index < otherLeadPoints.Count; index++)
                {
                    if (num2 >= toolPath.Count)
                    {
                        toolPath.Add(otherLeadPoints[index]);
                    }
                    else
                    {
                        toolPath.Insert(num2, otherLeadPoints[index]);
                    }
                    num2++;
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
                        List<string> list_2 = ApplyBevelToMatchingParts(canvas, camShapes, camShape, bevel, bool_5: true);
                        if (!list_2.IsNullOrEmpty())
                        {
                            List<CAMShapeTool> otherCamShapes = [.. camShapes.Where(cAMShapeTool => list_2.Contains(cAMShapeTool.UniqueID))];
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
                        List<string> list_0 = ApplyBevelToMatchingParts(canvas, list, camShape, bevel, bool_5: false);
                        if (!list_0.IsNullOrEmpty())
                        {
                            List<CAMShapeTool> thirdCamShapes = [.. list.Where(cAMShapeTool => list_0.Contains(cAMShapeTool.UniqueID))];
                            RegenerateLeads(canvas, thirdCamShapes);
                        }
                        break;
                    }
                case CommonEnums.ApplyOperationMode.Cancel:
                default:
                    break;
            }
        }

        private List<string> ApplyBevelToMatchingParts(CamCanvas canvas, List<CAMShapeTool> camShapes, CAMShapeTool camShape, IBevel bevel, bool bool_5)
        {
            List<string> list = [];
            for (int i = 0; i < camShapes.Count; i++)
            {
                CAMShapeTool cAMShapeTool = camShapes[i];
                try
                {
                    if (BevelShapeHelper.IsValidPart(cAMShapeTool, camShape, bool_5))
                    {
                        BevelAssignment.AssignToShape(CurrentCanvas, cAMShapeTool, bevel, ref bool_3);
                        CloseShapeCuttingSequence.SetCloseShapeCuttingSequence(cAMShapeTool, CurrentCanvas.ConfigurationSettings.BevelSetting.BevelCuttingSequence);
                        _ = ApplyOffset(cAMShapeTool, canvas);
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
                        List<string> list_3 = ApplyToSimilarParts(canvas, thirdCamShapes, camShape, bevel, bool_5: true);
                        if (!list_3.IsNullOrEmpty())
                        {
                            List<CAMShapeTool> fourthCamShapes = [.. thirdCamShapes.Where(cAMShapeTool => list_3.Contains(cAMShapeTool.UniqueID))];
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
                        List<string> list_1 = ApplyToSimilarParts(canvas, list, camShape, bevel, bool_5: false);
                        if (!list_1.IsNullOrEmpty())
                        {
                            List<CAMShapeTool> list_2 = [.. list.Where(cAMShapeTool => list_1.Contains(cAMShapeTool.UniqueID))];
                            RegenerateLeads(canvas, list_2);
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
                List<string> collection = [.. value.Select(keyValuePair_0 => keyValuePair_0.Value.Id)];
                edgeIds.AddRange(collection);
            }
            foreach (KeyValuePair<CloseShapeTool, Dictionary<IDrawObject, UnitPoint>> item2 in innerCloseShapeBevelShapeIndexMapping)
            {
                closeShapeTool = item2.Key;
                Dictionary<IDrawObject, UnitPoint> value2 = item2.Value;
                _ = value2.Select(keyValuePair_0 => keyValuePair_0.Key.Id).ToList();
                if (closeShapeTool.IsOuterShape)
                {
                    continue;
                }
                List<UnitPoint> unitPoints = MapPointsBetweenParts(value2, camShape, camShape);
                List<string> list = EdgeIdsAtPoints(closeShapeTool, unitPoints, closeShapeTool);
                if (!list.IsNullOrEmpty())
                {
                    edgeIds.AddRange(list);
                }
                List<CloseShapeTool>? otherInnerContours = ShapeHelper.GetOtherInnerContours(camShape, closeShapeTool, BevelCuttingType.Side);
                List<CloseShapeTool>? closeShapes = otherInnerContours == null ? null : ShapeHelper.ApplyRotationToInnerContours(camShape, otherInnerContours, BevelCuttingType.Side);
                if (!closeShapes.IsNullOrEmpty())
                {
                    unitPoints = MapPointsBetweenParts(value2, camShape, camShape);
                    List<string>? list3 = MatchEdgesByMidpoint(closeShapes, unitPoints, closeShapeTool);
                    if (!list3.IsNullOrEmpty())
                    {
                        List<string> collection2 = [.. list3.Where(string_0 => !edgeIds.Contains(string_0))];
                        edgeIds.AddRange(collection2);
                    }
                }
                ShapeHelper.ResetRotationAngles(otherInnerContours);
            }
            return !edgeIds.IsNullOrEmpty() && ApplyToEdges(camShape, edgeIds, bevel) && ReapplyBevel(canvas, camShape, edgeIds, bevel);
        }

        private static List<string>? MatchEdgesByIndex(List<CloseShapeTool> closeShapes, Dictionary<int, IDrawObject> dictionary_2, CloseShapeTool secondCloseShape)
        {
            if (closeShapes.IsNullOrEmpty())
            {
                return null;
            }
            List<string> list = [];
            for (int i = 0; i < closeShapes.Count; i++)
            {
                List<string> list2 = [];
                CloseShapeTool firstCloseShape = closeShapes[i];
                List<string> list3 = EdgeIdsAtIndexes(firstCloseShape, dictionary_2, secondCloseShape);
                if (!list3.IsNullOrEmpty())
                {
                    list2.AddRange(list3);
                }
                if (!list2.IsNullOrEmpty())
                {
                    List<string> list4 = list2;
                    if (!list4.IsNullOrEmpty())
                    {
                        list.AddRange(list4);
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
                List<string> list2 = [];
                CloseShapeTool firstCloseShape = closeShapes[i];
                List<string> list3 = EdgeIdsAtPoints(firstCloseShape, unitPoints, closeShapeTool);
                if (!list3.IsNullOrEmpty())
                {
                    list2.AddRange(list3);
                }
                if (!list2.IsNullOrEmpty())
                {
                    List<string> list4 = list2;
                    if (!list4.IsNullOrEmpty())
                    {
                        list.AddRange(list4);
                    }
                }
            }
            return list;
        }

        private static List<string> EdgeIdsAtIndexes(CloseShapeTool firstCloseShape, Dictionary<int, IDrawObject> dictionary_2, CloseShapeTool secondCloseShape)
        {
            List<IDrawObject> drawingObjects = firstCloseShape.CloseShapeParam.DrawingObjects;
            List<string> list = [];
            if (secondCloseShape.CloseShapeParam.DrawingObjects.Count == drawingObjects.Count)
            {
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
            }
            else
            {
                Dictionary<int, IDrawObject>.ValueCollection values = dictionary_2.Values;
                List<int> list2 = [];
                using (Dictionary<int, string>.Enumerator enumerator = (secondCloseShape.CloseShapeParam.OriginalDrawingObjectMapping ?? throw new UnreachableException("OriginalDrawingObjectMapping has no value.")).GetEnumerator())
                {
                    while (enumerator.MoveNext())
                    {
                        Func<IDrawObject, bool>? func = null;
                        KeyValuePair<int, string> current = enumerator.Current;
                        func = idrawObject_0 =>
                        {
                            string id = idrawObject_0.Id;
                            KeyValuePair<int, string> keyValuePair2 = current;
                            return id == keyValuePair2.Value;
                        };
                        if (values.Any(func))
                        {
                            KeyValuePair<int, string> keyValuePair = current;
                            list2.Add(keyValuePair.Key);
                        }
                    }
                }
                for (int num = 0; num < drawingObjects.Count; num++)
                {
                    IDrawObject thirdDrawObject = drawingObjects[num];
                    if (list2.Contains(num))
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

        private List<string> ApplyToSimilarParts(CamCanvas canvas, List<CAMShapeTool> camShapes, CAMShapeTool camShape, IBevel bevel, bool bool_5)
        {
            List<string> list = [];
            for (int i = 0; i < camShapes.Count; i++)
            {
                CAMShapeTool cAMShapeTool = camShapes[i];
                try
                {
                    List<string> edgeIds = [];
                    if (!BevelShapeHelper.IsValidPart(cAMShapeTool, camShape, bool_5))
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
                        List<string>? list3 = MatchEdgesByIndex(otherCloseShapes, value, closeShape);
                        if (!list3.IsNullOrEmpty())
                        {
                            edgeIds.AddRange(list3);
                        }
                    }
                    foreach (KeyValuePair<CloseShapeTool, Dictionary<IDrawObject, UnitPoint>> item2 in innerCloseShapeBevelShapeIndexMapping)
                    {
                        closeShape = item2.Key;
                        Dictionary<IDrawObject, UnitPoint> value2 = item2.Value;
                        _ = value2.Select(keyValuePair_0 => keyValuePair_0.Key.Id).ToList();
                        if (closeShape.IsOuterShape)
                        {
                            continue;
                        }
                        CloseShapeTool? closeShapeTool = cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects.FirstOrDefault(closeShapeTool2 => closeShapeTool2.FamilyId == closeShape.FamilyId);
                        if (closeShapeTool == null)
                        {
                            continue;
                        }
                        List<UnitPoint> unitPoints = MapPointsBetweenParts(value2, camShape, cAMShapeTool);
                        List<string> list4 = EdgeIdsAtPoints(closeShapeTool, unitPoints, closeShapeTool);
                        if (!list4.IsNullOrEmpty())
                        {
                            edgeIds.AddRange(list4);
                        }
                        List<CloseShapeTool>? otherInnerContours = ShapeHelper.GetOtherInnerContours(camShape, closeShape, BevelCuttingType.Side);
                        List<CloseShapeTool>? thirdCloseShapes = otherInnerContours == null ? null : ShapeHelper.ApplyRotationToInnerContours(cAMShapeTool, otherInnerContours, BevelCuttingType.Side);
                        if (!thirdCloseShapes.IsNullOrEmpty())
                        {
                            unitPoints = MapPointsBetweenParts(value2, camShape, cAMShapeTool);
                            List<string>? list6 = MatchEdgesByMidpoint(thirdCloseShapes, unitPoints, closeShapeTool);
                            if (!list6.IsNullOrEmpty())
                            {
                                List<string> collection = [.. list6.Where(string_0 => !edgeIds.Contains(string_0))];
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
                catch (Exception exception_) when (ErrorPolicy.IsRecoverable(exception_))
                {
                    ExceptionHelper.LogError(exception_);
                }
            }
            return list;
        }

        internal static List<UnitPoint> MapPointsBetweenParts(Dictionary<IDrawObject, UnitPoint> dictionary_2, CAMShapeTool firstCamShape, CAMShapeTool secondCamShape)
        {
            Configuration configuration = Configuration.GetConfiguration();
            List<UnitPoint> list = [];
            UnitPoint centerOfGravityPoint = firstCamShape.CenterOfGravityPoint;
            UnitPoint unitPoint_ = UnitPoint.Empty;
            UnitPoint secondUnitPoint = UnitPoint.Empty;
            UnitPoint thirdUnitPoint = UnitPoint.Empty;
            UnitPoint fourthUnitPoint = UnitPoint.Empty;
            double num = 0.0;
            foreach (KeyValuePair<IDrawObject, UnitPoint> item2 in dictionary_2)
            {
                UnitPoint value = item2.Value;
                if (firstCamShape.RotationAngle != 0.0)
                {
                    num = firstCamShape.RotationAngle;
                    unitPoint_ = PointHelper.GetRotatedPoint(value, centerOfGravityPoint, (double)configuration.FirstRotation - num);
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
                            unitPoint_ = value;
                            secondUnitPoint = PointHelper.GetRotatedPoint(value, centerOfGravityPoint, configuration.SecondRotation - configuration.FirstRotation);
                            thirdUnitPoint = PointHelper.GetRotatedPoint(value, centerOfGravityPoint, configuration.ThirdRotation - configuration.FirstRotation);
                            fourthUnitPoint = PointHelper.GetRotatedPoint(value, centerOfGravityPoint, configuration.FourthRotation - configuration.FirstRotation);
                            break;
                        case 2:
                            num = configuration.SecondRotation;
                            unitPoint_ = PointHelper.GetRotatedPoint(value, centerOfGravityPoint, configuration.FirstRotation - configuration.SecondRotation);
                            secondUnitPoint = value;
                            thirdUnitPoint = PointHelper.GetRotatedPoint(value, centerOfGravityPoint, configuration.ThirdRotation - configuration.SecondRotation);
                            fourthUnitPoint = PointHelper.GetRotatedPoint(value, centerOfGravityPoint, configuration.FourthRotation - configuration.SecondRotation);
                            break;
                        case 3:
                            num = configuration.ThirdRotation;
                            unitPoint_ = PointHelper.GetRotatedPoint(value, centerOfGravityPoint, configuration.FirstRotation - configuration.ThirdRotation);
                            secondUnitPoint = PointHelper.GetRotatedPoint(value, centerOfGravityPoint, configuration.SecondRotation - configuration.ThirdRotation);
                            thirdUnitPoint = value;
                            fourthUnitPoint = PointHelper.GetRotatedPoint(value, centerOfGravityPoint, configuration.FourthRotation - configuration.ThirdRotation);
                            break;
                        case 4:
                            num = configuration.FourthRotation;
                            unitPoint_ = PointHelper.GetRotatedPoint(value, centerOfGravityPoint, configuration.FirstRotation - configuration.FourthRotation);
                            secondUnitPoint = PointHelper.GetRotatedPoint(value, centerOfGravityPoint, configuration.SecondRotation - configuration.FourthRotation);
                            thirdUnitPoint = PointHelper.GetRotatedPoint(value, centerOfGravityPoint, configuration.ThirdRotation - configuration.FourthRotation);
                            fourthUnitPoint = value;
                            break;
                        default:
                            break;
                    }
                }
                UnitPoint item = LeadHelper.MapPointBetweenParts(firstCamShape, secondCamShape, centerOfGravityPoint, value, unitPoint_, secondUnitPoint, thirdUnitPoint, fourthUnitPoint, num);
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

        private void DeleteAndApplyBevel(CAMShapeTool camshapeTool0, List<string> edgeIds, IBevel ibevel0)
        {
            Dictionary<CloseShapeTool, List<IDrawObject>> dictionary = BevelOffset.GetEdgesByContour(camshapeTool0, edgeIds);
            foreach (KeyValuePair<CloseShapeTool, List<IDrawObject>> item in dictionary)
            {
                CloseShapeTool key = item.Key;
                List<IDrawObject> drawObjects = key.CloseShapeParam.DrawingObjects.CloneWithSameId();
                CloseShapeTool? closeShapeTool_ = ShapeHelper.CloneCloseShapeWithSameId(key.TopBevelCloseShape);
                CloseShapeTool? closeShape = ShapeHelper.CloneCloseShapeWithSameId(key.BottomBevelCloseShape);
                DeletCloseShapeBevelData(key);
                if (BevelShapeHelper.HasAnyBevelCloseShape(key))
                {
                    key.IsTopBevelDirty = true;
                    key.IsBottomBevelDirty = true;
                }
                foreach (IDrawObject drawObject in item.Value)
                {
                    AssignBevel(drawObject, ibevel0);
                }
                AssignBevelToGeneratedEdges(ibevel0, item.Value, key.CloseShapeParam.DrawingObjects);
                CloseShapeCuttingSequence.SetCloseShapeCuttingSequence(key, CurrentCanvas.ConfigurationSettings.BevelSetting.BevelCuttingSequence);
                if (bool_3)
                {
                    CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoBevelContourOffset(camshapeTool0.UniqueID, key.Id, closeShapeTool_, closeShape, drawObjects));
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
                if (PreviewBevel(camShape, bevel, edgeIds, CurrentCanvas.ConfigurationSettings.CuttingOffset))
                {
                    return true;
                }
                string message = BevelOffsetLimit.GetTooSmallOffsetMessage(BevelCuttingType.Top, bevel.TopHeight, bevel.TopAngle)
                    ?? BevelOffsetLimit.GetTooSmallOffsetMessage(BevelCuttingType.Bottom, bevel.BottomHeight, bevel.BottomAngle)
                    ?? CommonFunction.GetUIMessage("TOP_BEVEL_IS_NOT_POSSIBLE_FOR_GIVEN_PARAMETERS");
                _ = CurrentCanvas.ShowCommandMessage(message, CommonFunction.GetUIMessage("BEVEL"), MessageBoxIcon.Warning);
                return false;
            }
            catch (Exception exception_) when (ErrorPolicy.IsRecoverable(exception_))
            {
                ExceptionHelper.LogError(exception_);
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
            if (result = BevelOffset.ApplyBevelOffset(camShape, bool3: false, bool4: true))
            {
                BevelShapeHelper.AssignBevelOnRemainingObjects(camShape, int_1);
                LoopHelper.CreateLoopsAutomaticOnBevelOperation(CurrentCanvas, camShape);
                BevelShapeHelper.DisableSideCutting(camShape);
                BevelShapeHelper.AdjustCamShapeInsideSheet(camCanvas, camShape);
                camShape.SetDirtyFlagOn();
            }
            return result;
        }

        private bool PreviewBevel(CAMShapeTool camShape, IBevel bevel, List<string> edgeIds, double cuttingOffset)
        {
            string text = MaterialThickness.FetchThicknessByMaterialThicknessID(CurrentCanvas.ConfigurationSettings.MaterialThicknessId);
            Preview3DBevelHelper.Initialize3DPreview(CurrentCanvas, camShape, bevel.AppliedOn, text.ConvertToDoubleSafe(), edgeIds, cuttingOffset);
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
