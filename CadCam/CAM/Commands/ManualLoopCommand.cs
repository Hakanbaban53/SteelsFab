using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using SteelsFab.CadCam.Shared.UndoRedo;
using System.Diagnostics;
using System.Collections.Generic;
using System.Linq;
using SteelsFab.CadCam.CAM.Lead;
using MessageBoxButtons = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAM.Commands
{
    internal class ManualLoopCommand : BaseCommand
    {
        private readonly bool isManualPlacement = true;

        public ManualLoopCommand()
        {
            CaptureSnapPoint = true;
        }

        public override async void Execute()
        {
            if (CurrentCanvas is not CamCanvas canvas)
            {
                CurrentCanvas.SetCommand(new NoneCommand());
                return;
            }
            Configuration configuration = Configuration.GetConfiguration();
            bool accepted = await canvas.EditLoopSettings(configuration.LoopSetting).ConfigureAwait(true);
            if (canvas.CurrentCommand != this)
            {
                return;
            }

            if (accepted)
            {
                CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
                Configuration.Save(configuration);
                Configuration.ReadAndUpdateLastJobConfig();
            }
            else
            {
                CurrentCanvas.SetCommand(new NoneCommand());
                CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.None;
            }
            ShowCommandStatus(CurrentCommandStatusExtended);
        }

        public override void Execute(UnitPoint mousePoint, CommandEnums.CommandSenderType commandSenderType)
        {
            if (!CanExecute())
            {
                return;
            }
            MousePoint = mousePoint;
            if (commandSenderType == CommandEnums.CommandSenderType.MouseDown)
            {
                if (isManualPlacement)
                {
                    LoopAtClick();
                }
                else
                {
                    LoopContourCorner();
                }
            }
            if (CaptureSnapPoint)
            {
                CurrentCanvas.DoInvalidate();
            }
        }

        public override void ShowCommandStatus()
        {
            ShowStepStatus(null,
                (CommandEnums.CommandStatusExtended.Step1, "CLICK_THE_WANTED_CORNER"));
        }

        public override bool CanExecute()
        {
            return CurrentCanvas is CamCanvas;
        }

        private void LoopContourCorner()
        {
            if (CurrentCanvas is not CamCanvas camCanvas)
            {
                return;
            }

            LoopSetting loopSetting = Configuration.GetConfiguration().LoopSetting;
            ShapeFinder.ShapeHit? contourHit = ShapeFinder.FindBorderHit(camCanvas, MousePoint);
            if (contourHit == null || contourHit.Boolean_0)
            {
                return;
            }
            if (!isManualPlacement)
            {
                List<CAMShapeTool> clickedShapes = [contourHit.CAMShapeTool_0];
                if (LoopHelper.IsToolPathExist(clickedShapes, camCanvas.ToolPath))
                {
                    _ = CurrentCanvas.ShowCommandDialog(CurrentCanvas.GetUIMessage("DELETE_LEAD_TO_PERFORM_THIS_OPERATION"), CurrentCanvas.GetUIMessage("INVALID_OPERATION"), MessageBoxButtons.Ok, MessageBoxIcon.Information);
                    camCanvas.DataModel.RemoveSelectedObjects();
                    camCanvas.DoInvalidate();
                    return;
                }
            }
            double hitWidth = camCanvas.CoOrdinateSys.GetHitWidth();
            if (hitWidth > 3.0)
            {
                hitWidth = 3.0;
            }
            ShapeFinder.CloseShapeHit? segmentHit = ShapeFinder.GetSegmentHit(contourHit, MousePoint, camCanvas, null, hitWidth);
            if (segmentHit == null || segmentHit.Boolean_0)
            {
                return;
            }
            CloseShapeTool contour = segmentHit.CloseShapeTool_0;
            CloseShapeTool? original = null;
            original = (contourHit.BevelCuttingType_0 != BevelCuttingType.Side) ? ShapeHelper.CloneCloseShapeWithSameId(contourHit.IDrawObject_1 as CloseShapeTool, bool0: true) : ShapeHelper.CloneCloseShapeWithSameId(contour, bool0: true);
            List<IDrawObject> drawingObjects = (original ?? throw new UnreachableException("original has no value.")).CloseShapeParam.DrawingObjects;
            CloseShapeTool? topBevelCloseShape = original.TopBevelCloseShape;
            CloseShapeTool? bottomBevelCloseShape = original.BottomBevelCloseShape;
            List<IDrawObject> arranged = ShapeHelper.ArrangeShapesInContinuousOrder(contour.CloseShapeParam.DrawingObjects, CommonEnums.EArc3PDirection.kCW, bool0: true);
            contour.CloseShapeParam.DrawingObjects.Clear();
            contour.CloseShapeParam.DrawingObjects.AddRange(arranged);
            int segment = segmentHit.Int32_0;
            CAMShapeTool camShape = segmentHit.CAMShapeTool_0;
            List<CAMShapeTool> otherShapes = [.. from cAMShapeTool in camCanvas.GetCamShapes()
                                        where cAMShapeTool.UniqueID != camShape.UniqueID
                                        select cAMShapeTool];
            segment = SnapToGeneratedSegment(contour, segment, MousePoint);
            bool isLooped = LoopHelper.CreateLoopsManually(contourHit.BevelCuttingType_0, contour, loopSetting, segment, otherShapes);
            ShapeHelper.ConvertCurveToArc(contour.CloseShapeParam.DrawingObjects, bool0: true);
            camCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            if (isLooped)
            {
                if (contourHit.BevelCuttingType_0 == BevelCuttingType.Side)
                {
                    camCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoShapeModify(camShape.UniqueID, contour.Id, drawingObjects));
                }
                else
                {
                    camCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoBevelContourOffset(camShape.UniqueID, camShape.CAMShapeParam.RequireClosedShapeOuterLayer().Id, topBevelCloseShape, bottomBevelCloseShape, drawingObjects));
                }
                camShape.InvalidateOverlayGeometry();
            }
            camShape.ShapeParam.SetDirty(isDirty: true);
            camCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
            camCanvas.DoInvalidate();
        }

        private void LoopAtClick()
        {
            CamCanvas camCanvas = (CamCanvas)CurrentCanvas;
            ToolPath toolPath = camCanvas.ToolPath;
            LoopSetting loopSetting = Configuration.GetConfiguration().LoopSetting;
            double hitWidth = camCanvas.CoOrdinateSys.GetHitWidth();
            if (hitWidth > 3.0)
            {
                hitWidth = 3.0;
            }
            SelectedLeadPoint? leadPoint = LeadSelectionHelper.GetLeadPointBasedOnLeadDrawingObjects(camCanvas, MousePoint);
            if (leadPoint == null)
            {
                LoopContourCorner();
            }
            else
            {
                if (leadPoint.LeadPoint is LastCutCloseShapeLeadPoint && ((LastCutEdgeLeadPoint)(leadPoint.ChildLeadPoint ?? throw new UnreachableException("ChildLeadPoint has no value."))).HasLastCut)
                {
                    return;
                }
                CAMShapeTool? camShape = leadPoint.LeadPoint.CamShape;
                ShapeFinder.ShapeHit? contourHit = LeadSelectionHelper.GetSelectedContour(leadPoint, MousePoint);
                if (contourHit == null || contourHit.Boolean_0)
                {
                    return;
                }
                bool isEnabled = true;
                bool isSegmentHit = false;
                CloseShapeTool? contour = null;
                ShapeFinder.CloseShapeHit? segmentHit = ShapeFinder.GetSegmentHit(contourHit, MousePoint, camCanvas, null, hitWidth);
                if (segmentHit == null)
                {
                    if (leadPoint.LeadPoint is OuterCloseShapeLeadPoint)
                    {
                        CloseShapeTool? outerContour = leadPoint.LeadPoint.OriginalDrawObject as CloseShapeTool;
                        if (LeadPoint.HasSideAndBevelTransition(outerContour))
                        {
                            return;
                        }
                    }
                }
                else
                {
                    if (segmentHit.Boolean_0)
                    {
                        return;
                    }
                    contour = segmentHit.CloseShapeTool_0;
                    isSegmentHit = true;
                }
                List<CAMShapeTool> otherShapes = [.. from cAMShapeTool in camCanvas.GetCamShapes()
                                            where cAMShapeTool.UniqueID != (camShape ?? throw new UnreachableException("camShape has no value.")).UniqueID
                                            select cAMShapeTool];
                if (isEnabled && isSegmentHit)
                {
                    bool isLeadLooped;
                    if (!(isLeadLooped = TryLoopLead(camCanvas, leadPoint, MousePoint, hitWidth, otherShapes)))
                    {
                        return;
                    }
                    CloseShapeTool? original = null;
                    original = (contourHit.BevelCuttingType_0 != BevelCuttingType.Side) ? ShapeHelper.CloneCloseShapeWithSameId(contourHit.IDrawObject_1 as CloseShapeTool, bool0: true) : ShapeHelper.CloneCloseShapeWithSameId(contour, bool0: true);
                    List<IDrawObject> drawingObjects = (original ?? throw new UnreachableException("original has no value.")).CloseShapeParam.DrawingObjects;
                    CloseShapeTool? topBevelCloseShape = original.TopBevelCloseShape;
                    CloseShapeTool? bottomBevelCloseShape = original.BottomBevelCloseShape;
                    List<IDrawObject> arranged = ShapeHelper.ArrangeShapesInContinuousOrder((contour ?? throw new UnreachableException("contour has no value.")).CloseShapeParam.DrawingObjects, CommonEnums.EArc3PDirection.kCW, bool0: true);
                    contour.CloseShapeParam.DrawingObjects.Clear();
                    contour.CloseShapeParam.DrawingObjects.AddRange(arranged);
                    int segment = (segmentHit ?? throw new UnreachableException("segmentHit has no value.")).Int32_0;
                    segment = SnapToGeneratedSegment(contour, segment, MousePoint);
                    bool isContourLooped = LoopHelper.CreateLoopsManually(contourHit.BevelCuttingType_0, contour, loopSetting, segment, otherShapes);
                    ShapeHelper.ConvertCurveToArc(contour.CloseShapeParam.DrawingObjects, bool0: true);
                    camCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
                    if (isLeadLooped)
                    {
                        LeadHelper.ReplaceSelectedLeadPoint(camCanvas, toolPath, leadPoint);
                    }
                    if (isContourLooped)
                    {
                        if (contourHit.BevelCuttingType_0 == BevelCuttingType.Side)
                        {
                            camCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoShapeModify((camShape ?? throw new UnreachableException("camShape has no value.")).UniqueID, contour.Id, drawingObjects));
                        }
                        else
                        {
                            camCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoBevelContourOffset((camShape ?? throw new UnreachableException("camShape has no value.")).UniqueID, camShape.CAMShapeParam.RequireClosedShapeOuterLayer().Id, topBevelCloseShape, bottomBevelCloseShape, drawingObjects));
                        }
                        camShape.InvalidateOverlayGeometry();
                    }
                    camCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
                }
                else if (isEnabled)
                {
                    bool isLeadLooped;
                    if (!(isLeadLooped = TryLoopLead(camCanvas, leadPoint, MousePoint, hitWidth, otherShapes)))
                    {
                        return;
                    }
                    camCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
                    if (isLeadLooped)
                    {
                        LeadHelper.ReplaceSelectedLeadPoint(camCanvas, toolPath, leadPoint);
                    }
                    camCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
                }
                camCanvas.DoInvalidate();
            }
        }

        private static bool TryLoopLead(CamCanvas camCanvas, SelectedLeadPoint? selectedLeadPoint, UnitPoint unitPoint, double hitWidth, List<CAMShapeTool> camShapes)
        {
            if (selectedLeadPoint == null)
            {
                return false;
            }
            CloseShapeTool? contour = ShapeHelper.CloneCloseShapeWithSameId(selectedLeadPoint.LeadPoint.OriginalDrawObject as CloseShapeTool);
            if (contour == null)
            {
                return false;
            }

            bool isChildLead = false;
            BevelCuttingType bevelCuttingType;
            if (selectedLeadPoint.LeadPoint is not BevelCloseShapeLeadPoint and not LastCutCloseShapeLeadPoint and not MicroJointCloseShapeLeadPoint and not CutEdgeNotCutEdgeCloseShapeLeadPoint and not AutoOrderedCommonCutCloseShapeLeadPoint)
            {
                bevelCuttingType = selectedLeadPoint.LeadPoint.Type;
                contour.CloseShapeParam.DrawingObjects.Clear();
                if (selectedLeadPoint.LeadPoint.LeadPointType == CommonEnums.LeadPointType.TransitBevelLeadpoint)
                {
                    contour = ShapeHelper.CloneCloseShapeWithSameId(((CloseShapeTool)(selectedLeadPoint.LeadPoint.OriginalDrawObject ?? throw new UnreachableException("OriginalDrawObject has no value."))).TopBevelCloseShape);
                }
                (contour ?? throw new UnreachableException("contour has no value.")).CloseShapeParam.DrawingObjects.AddRange(selectedLeadPoint.LeadPoint.DrawObjects);
            }
            else
            {
                isChildLead = true;
                bevelCuttingType = (selectedLeadPoint.ChildLeadPoint ?? throw new UnreachableException("ChildLeadPoint has no value.")).Type;
                contour.CloseShapeParam.DrawingObjects.Clear();
                contour.CloseShapeParam.DrawingObjects.AddRange(selectedLeadPoint.ChildLeadPoint.DrawObjects);
            }
            int segment = ShapeFinder.FindSegmentIndex(contour, unitPoint, hitWidth);
            if (segment < 0)
            {
                return false;
            }
            segment = SnapToGeneratedSegment(contour, segment, unitPoint);
            if (isChildLead && !CanLoopAt(contour, segment))
            {
                return false;
            }
            bool isLooped;
            if (isLooped = LoopHelper.CreateLoopsManually(bevelCuttingType, contour, camCanvas.ConfigurationSettings.LoopSetting, segment, camShapes))
            {
                if (!LoopHelper.AreSelectedLeadLoopsAtLeadPoint(selectedLeadPoint, contour))
                {
                    return false;
                }
                ShapeHelper.ConvertArcToCurve(contour.CloseShapeParam.DrawingObjects, bool0: true);
                LoopHelper.UpdateSelectedLeadDrawing(selectedLeadPoint, contour);
                LoopHelper.RebuildChildLeadLoops(selectedLeadPoint.LeadPoint);
            }
            return isLooped;
        }

        private static int SnapToGeneratedSegment(CloseShapeTool closeShape, int segment, UnitPoint unitPoint)
        {
            List<IDrawObject> drawingObjects = closeShape.CloseShapeParam.DrawingObjects;
            IDrawObject current = drawingObjects[segment];
            if (IsGeneratedCurve(current))
            {
                return segment;
            }
            int previousIndex = (segment == 0) ? (drawingObjects.Count - 1) : (segment - 1);
            UnitPoint startPoint = ShapeHelper.GetStartPoint(current);
            UnitPoint endPoint = ShapeHelper.GetEndPoint(current);
            double startDistance = PointHelper.Distance(startPoint, unitPoint);
            double endDistance = PointHelper.Distance(endPoint, unitPoint);
            if (startDistance < endDistance)
            {
                IDrawObject previous = drawingObjects[previousIndex];
                _ = IsGeneratedCurve(previous);
                return previousIndex;
            }
            int nextIndex = ShapeHelper.GetNextIndex(segment, drawingObjects.Count);
            IDrawObject next = drawingObjects[nextIndex];
            return IsGeneratedCurve(next) ? nextIndex : segment;
        }

        private static bool IsGeneratedCurve(IDrawObject drawObject)
        {
            return drawObject.ShapeParam.IsGeneratedObject() && (drawObject is CurveTool || drawObject is ArcTool);
        }

        private static bool CanLoopAt(CloseShapeTool closeShape, int segment)
        {
            if (closeShape != null && segment >= 0)
            {
                IDrawObject drawObject = closeShape.CloseShapeParam.DrawingObjects[segment];
                if (!drawObject.ShapeParam.IsGenerated)
                {
                    int nextIndex = ShapeHelper.GetNextIndex(segment, closeShape.CloseShapeParam.DrawingObjects.Count);
                    if (nextIndex < 0)
                    {
                        return false;
                    }
                    if (nextIndex == 0 && segment == closeShape.CloseShapeParam.DrawingObjects.Count - 1)
                    {
                        return false;
                    }
                }
                return true;
            }
            return false;
        }
    }
}
