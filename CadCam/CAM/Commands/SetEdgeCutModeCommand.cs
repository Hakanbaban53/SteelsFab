using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.CAM.Toolpaths;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using SteelsFab.CadCam.Shared.UndoRedo;
using System.Diagnostics;
using SteelsFab.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using SteelsFab.CadCam.CAM.Lead;
using MessageBoxButtons = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAM.Commands
{
    /// <summary>Marks the clicked or selected edges of parts as cut edges or as not cut edges.</summary>
    internal class SetEdgeCutModeCommand : BaseCommand
    {
        private readonly bool marksCutEdge;

        // Each warning is shown once for the edges picked together.
        private bool warnedAboutLead;

        private bool warnedAboutBevel;

        public List<IDrawObject>? SelectedEdges { get; set; }

        public SetEdgeCutModeCommand(bool marksCutEdge)
        {
            this.marksCutEdge = marksCutEdge;
            CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
        }

        public override bool CanExecute()
        {
            return true;
        }

        public override void Execute()
        {
            try
            {
                if (CurrentCommandStatusExtended is not (CommandEnums.CommandStatusExtended.Step1 or CommandEnums.CommandStatusExtended.Step2))
                {
                    return;
                }
                CamCanvas canvas = CurrentCanvas as CamCanvas ?? throw new UnreachableException("The command needs a CAM canvas.");
                if (CurrentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step2)
                {
                    MarkSelectedEdges();
                    ClearSelection(canvas);
                }
                else if (canvas.DataModel.SelectedCount > 0)
                {
                    canvas.DataModel.RemoveSelectedObjects();
                }
                canvas.SetCommand(new SelectCommand
                {
                    ParentCommand = this
                });
            }
            catch (Exception exception) when (ErrorPolicy.IsRecoverable(exception))
            {
                ExceptionHelper.LogError(exception);
            }
        }

        public override void Execute(UnitPoint mousePoint, CommandEnums.CommandSenderType commandSenderType)
        {
            ShowCommandStatus();
            MousePoint = mousePoint;
            if (commandSenderType == CommandEnums.CommandSenderType.MouseDown)
            {
                MarkEdgeAtMouse();
            }
            ShowCommandStatus(CurrentCommandStatusExtended);
        }

        public override void ShowCommandStatus()
        {
            string prompt = string.Empty;
            if (CurrentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step1)
            {
                string action = CurrentCanvas.GetStatusBarMessage(marksCutEdge ? "SELECT_AN_EDGE_TO_CUT" : "SELECT_AN_EDGE_NOT_TO_CUT");
                prompt = $"{action} | {CurrentCanvas.GetStatusBarMessage("SELECTION_MODE")}: {CurrentCanvas.GetStatusBarMessage("SELECTION_MODE_EDGE")}";
            }
            CurrentCanvas.SetStatusBarMessage(string.Empty, prompt);
        }

        private void MarkSelectedEdges()
        {
            if (SelectedEdges.IsNullOrEmpty())
            {
                return;
            }
            warnedAboutLead = false;
            warnedAboutBevel = false;
            CurrentCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            foreach (IDrawObject edge in SelectedEdges.ToArray())
            {
                Execute(ShapeHelper.GetMidPoint(edge), CommandEnums.CommandSenderType.MouseDown);
            }
            CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
        }

        private void ClearSelection(CamCanvas canvas)
        {
            if (canvas.CurrentCommand is SetEdgeCutModeCommand)
            {
                SelectedEdges = null;
                canvas.CurrentBevelCamShape = null;
                canvas.CurrentBevelCamShapeId = string.Empty;
                canvas.DataModel.RemoveSelectedObjects();
            }
        }

        private void Warn(string message)
        {
            _ = CurrentCanvas.ShowCommandDialog(CommonFunction.GetUIMessage(message), CommonFunction.GetUIMessage(marksCutEdge ? "CUT_EDGE" : "NOT_CUT_EDGE"), MessageBoxButtons.Ok, MessageBoxIcon.Information);
        }

        private void MarkEdgeAtMouse()
        {
            if (CurrentCanvas is not CamCanvas canvas || ShapeFinder.FindBorderHit(canvas, MousePoint) is not { } border)
            {
                return;
            }
            if (LoopHelper.IsToolPathExist([border.CAMShapeTool_0], canvas.ToolPath))
            {
                if (!warnedAboutLead)
                {
                    Warn("DELETE_LEAD_TO_PERFORM_THIS_OPERATION");
                }
                warnedAboutLead = true;
                canvas.DoInvalidate();
                return;
            }
            if (border.BevelCuttingType_0 != BevelCuttingType.Side)
            {
                Warn("THIS_COMMAND_IS_FOR_STRAIGHT_CUT_ONLY");
                canvas.DoInvalidate();
                return;
            }
            double hitWidth = Math.Min(canvas.CoOrdinateSys.GetHitWidth(), 3.0);
            ShapeFinder.CloseShapeHit? hit = ShapeFinder.GetSegmentHit(border, MousePoint, canvas, null, hitWidth, bool_0: false);
            if (hit == null || hit.Int32_0 < 0 || hit.CloseShapeTool_0 is not { } contour)
            {
                return;
            }
            if (LeadPoint.HasSideAndBevelTransition(contour))
            {
                if (!warnedAboutBevel)
                {
                    Warn("THIS_COMMAND_IS_FOR_STRAIGHT_CUT_ONLY");
                }
                warnedAboutBevel = true;
                canvas.DoInvalidate();
                return;
            }
            IDrawObject edge = contour.CloseShapeParam.DrawingObjects[hit.Int32_0];
            if (CutEdgeNotCutEdgeHelper.CanSetMode(edge))
            {
                Mark(canvas, hit.CAMShapeTool_0, border.CAMShapeTool_0, contour, edge);
            }
        }

        /// <summary>Marks the edge and, on a common cut outline, the matching edges of the other parts of the group.</summary>
        private void Mark(CamCanvas canvas, CAMShapeTool shape, CAMShapeTool borderShape, CloseShapeTool contour, IDrawObject edge)
        {
            List<IDrawObject> original = contour.CloseShapeParam.DrawingObjects.CloneWithSameId(bool0: true);
            if (!(marksCutEdge ? CutEdgeNotCutEdgeHelper.SetCutEdge(edge, contour) : CutEdgeNotCutEdgeHelper.SetNotCutEdge(edge, contour)))
            {
                Restore(contour, original);
                return;
            }
            borderShape.ShapeParam.SetDirty(isDirty: true);
            List<IUndoRedoBase> undo = [new UndoRedoCutEdgeNotCutEdge(shape.UniqueID, contour.Id, original)];
            List<CAMShapeTool> neighbours = contour.IsOuterShape && shape.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId
                ? [.. canvas.DataModel.ActiveDrawingObjects.OfType<CAMShapeTool>().Where(other => other.CommoncutGroupId == shape.CommoncutGroupId && other != shape)]
                : [];
            foreach (CAMShapeTool neighbour in neighbours)
            {
                CloseShapeTool outer = neighbour.CAMShapeParam.RequireClosedShapeOuterLayer();
                List<IDrawObject> neighbourOriginal = outer.CloseShapeParam.DrawingObjects.CloneWithSameId(bool0: true);
                MarkSharedLines(outer, edge);
                if (!CutEdgeNotCutEdgeHelper.SetContourMode(isAutomatic: true, marksCutEdge ? CommonEnums.CutEdgeNotCutEdgeMode.NotCutEdge : CommonEnums.CutEdgeNotCutEdgeMode.CutEdge, outer))
                {
                    Restore(contour, original);
                    Restore(outer, neighbourOriginal);
                    return;
                }
                neighbour.ShapeParam.SetDirty(isDirty: true);
                undo.Add(new UndoRedoCutEdgeNotCutEdge(neighbour.UniqueID, outer.Id, neighbourOriginal));
            }
            UndoRedoBuffer buffer = canvas.DataModel.UndoRedoBuffer;
            if (undo.Count > 1)
            {
                buffer.StartNewCommandBunch();
            }
            undo.ForEach(buffer.AddCommand);
            if (undo.Count > 1)
            {
                buffer.CompleteCommandBunch();
            }
            shape.InvalidateOverlayGeometry();
            neighbours.ForEach(neighbour => neighbour.InvalidateOverlayGeometry());
            canvas.DoInvalidate();
        }

        /// <summary>A common cut line has the same mode on both parts that share it.</summary>
        private void MarkSharedLines(CloseShapeTool outline, IDrawObject edge)
        {
            static bool IsCommonCut(IDrawObject line)
            {
                return line.OperationMode.Mode is CommonEnums.EOperationMode.CommoncutIgnore or CommonEnums.EOperationMode.CommonCutConsider;
            }

            if (edge.ObjectType != CommonEnums.EShape.Line || !IsCommonCut(edge))
            {
                return;
            }
            LineParameter shared = edge.ShapeParam as LineParameter ?? throw new UnreachableException("A line has no line parameters.");
            foreach (LineTool line in outline.CloseShapeParam.DrawingObjects.OfType<LineTool>().Where(IsCommonCut))
            {
                if (LineHelper.IsLinesOverlapping(shared, line.LineParam) != CommonEnums.LineOverLapType.NoOverlap)
                {
                    line.ShapeParam.CutEdgeNotCutEdgeInfo.SetInfo(isAppliedAutomatically: false, marksCutEdge ? CommonEnums.CutEdgeNotCutEdgeMode.CutEdge : CommonEnums.CutEdgeNotCutEdgeMode.NotCutEdge);
                }
            }
        }

        private static void Restore(CloseShapeTool contour, List<IDrawObject> edges)
        {
            contour.CloseShapeParam.DrawingObjects.Clear();
            contour.CloseShapeParam.DrawingObjects.AddRange(edges);
            contour.InvalidateContourRegion();
        }
    }
}
