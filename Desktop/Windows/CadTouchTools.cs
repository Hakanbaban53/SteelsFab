using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using Avalonia;
using Avalonia.Threading;
using SteelsFab.CadCam.CAD.Commands;
using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Commands;
using SteelsFab.CadCam.Shared.Canvases;
using SteelsFab.CadCam.Shared.Commands;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.Rendering;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using SteelsFab.Localization;
using DrawingKey = Avalonia.Input.Key;
using DrawingModifiers = Avalonia.Input.KeyModifiers;

namespace SteelsFab.Desktop.Windows
{
    /// <summary>Keeps the phone's floating CAD tools and drawer in step with the drawing.</summary>
    internal sealed partial class MainWorkspace
    {
        private CanvasTouchTools? cadTouchTools;
        private CommandToolButton? toolAwaitingSelection;
        private ICommand? hintedCommand;

        private void InitializeCadTouchTools()
        {
            CanvasTouchTools tools = cadTouchTools = drawingSurface.CadTouchTools;
            CadDrawer drawer = drawingSurface.CadDrawer;
            tools.UseForCad();
            ConnectSelecting(tools, () => cadCanvas, cadCanvasDx);
            tools.RepeatRequested += () => drawingStatusBar?.Repeat();
            tools.FitRequested += () => FitCadAboveCard(cadCanvas.GetObjectsForFitToWindow());
            cadCanvasDx.SizeChanged += (_, args) => Dispatcher.UIThread.Post(
                () => KeepCadInView(args.PreviousSize, args.NewSize), DispatcherPriority.Background);
            tools.SnapToggleRequested += () => ToggleSnapPoints(this, null!);
            tools.OrthogonalToggleRequested += ToggleOrthogonalMode;
            tools.TrackingToggleRequested += ToggleTrackingMode;
            tools.ContinueRequested += () =>
            {
                CommandToolButton? tool = toolAwaitingSelection;
                toolAwaitingSelection = null;
                cadCanvas.StopMultiSelect();
                tool?.InvokeClick();
            };
            tools.ValuesRequested += drawer.Open;
            tools.MoveRequested += sideTools.qabtnMoveShape.InvokeClick;
            tools.RotateRequested += sideTools.qabtnRotateWithAngleCAD.InvokeClick;
            tools.CopyRequested += sideTools.qabtnCopyShape.InvokeClick;
            tools.MirrorRequested += sideTools.qabtnVMirrorCad.InvokeClick;
            tools.DeleteRequested += sideTools.qabtnDeleteShape.InvokeClick;
            drawer.Send.Click += (_, _) => sideTools.SendDrawingToCam.InvokeClick();
            drawer.ApplyCorrection.Click += (_, _) => sideTools.ApplyCadCorrection.InvokeClick();
            drawer.CancelCorrection.Click += (_, _) => sideTools.CancelCadCorrection.InvokeClick();
        }

        /// <summary>Selecting works the same in CAD and CAM: several at once, all, the menu and giving up.</summary>
        private void ConnectSelecting(CanvasTouchTools tools, Func<CommonCanvas> canvas, DrawingCanvasControl surface)
        {
            tools.MultiSelectRequested += () =>
            {
                canvas().StartMultiSelect();
                ScheduleCamState();
            };
            tools.SelectAllRequested += () => canvas().SelectAllShapes();
            tools.FinishRequested += () =>
            {
                _ = canvas().HandleDrawingKeyDown(DrawingKey.Enter, DrawingModifiers.None);
                ScheduleCamState();
            };
            tools.MoreRequested += surface.OpenContextMenuAtPointer;
            tools.CancelRequested += () =>
            {
                toolAwaitingSelection = null;
                CancelCommand(this, null!);
                canvas().StopMultiSelect();
                ScheduleCamState();
            };
        }

        private static int Unselected(CommonCanvas canvas)
        {
            return canvas.DataModel is { } drawing ? drawing.ActiveDrawingObjects.Count - drawing.SelectedCount : 0;
        }

        private static void SetSelectingTexts(CanvasTouchTools tools)
        {
            foreach (string key in new[] { "TouchSelect.Several", "TouchSelect.More" })
            {
                tools.Resources[key] = LocalizedText.GetRequired(key);
            }
        }

        private void ShowTouchCommands(CanvasTouchTools tools, CommonCanvas canvas)
        {
            // These steps are finished with Enter, which a screen without a keyboard replaces with a button.
            (string? hint, bool canFinish) = canvas.CurrentCommand switch
            {
                ExtendCommand { CurrentCommandStatusExtended: CommandEnums.CommandStatusExtended.Step1 } =>
                    (LocalizedText.GetRequired("TouchSelect.ExtendTo"), canvas.DataModel.SelectedCount > 0),
                DrawCommand { CurrentCommandStatusExtended: CommandEnums.CommandStatusExtended.Step2 } when canvas.NewDrawingObject is SplineTool spline =>
                    (canvas.GetStatusBarMessage("SELECT_NEXT_POINT"), spline.SplineParam.ControlPoints.Count >= 4),
                DrawCommand { CurrentCommandStatusExtended: CommandEnums.CommandStatusExtended.Step1 } when canvas.CurrentShape == CommonEnums.EShape.Polygon =>
                    (null, true),
                RemnantCommand when canvas is CamCanvas { RemnantShape: not null } =>
                    (LocalizedText.GetRequired("TouchSelect.RemnantPath"), true),
                // A move readied by the selection has no step to tell: the actions for the selection say more.
                MoveCommand { IsOnlyReadied: true } => (string.Empty, false),
                _ => (null, false)
            };
            tools.ShowCommands(drawingStatusBar!.RepeatLabel, drawingStatusBar.CanCancel,
                hint ?? drawingStatusBar.OperationStatus?.Split(" | ")[0], canFinish);
        }

        /// <summary>
        /// A tool that works on a selection says so only in the status bar, which touch screens do not have. There it asks
        /// for the shapes first and goes on with them.
        /// </summary>
        private bool AskForSelection(CommandToolButton tool)
        {
            if (cadTouchTools?.IsVisible != true || CurrentAppMode != CommonEnums.EApplicationMode.CAD)
            {
                return false;
            }

            toolAwaitingSelection = null;
            CommandToolButton[] selectionTools =
            [
                topTools.btnScale, topTools.btnExplode, topTools.btnJoin, topTools.btnMarking, topTools.btnCorrectContour, topTools.btnConvertToArcs,
                sideTools.qabtnMoveShape, sideTools.qabtnCopyShape, sideTools.qabtnDeleteShape, sideTools.qabtnRotateWithAngleCAD,
                sideTools.qabtnVMirrorCad, sideTools.qabtnCopyAsArray
            ];
            if (!selectionTools.Contains(tool) || cadCanvas.DataModel.SelectedCount > 0 || Unselected(cadCanvas) == 0)
            {
                return false;
            }

            topTools.CloseMenus();
            sideTools.CloseMenus();
            cadCanvas.StartMultiSelect();
            toolAwaitingSelection = tool;
            ScheduleCamState();
            return true;
        }

        private void RefreshCadTouchResources()
        {
            if (cadTouchTools == null)
            {
                return;
            }

            DialogHelper.ApplyThemeResources(cadTouchTools);
            DialogHelper.ApplyThemeResources(drawingSurface.CadDrawer);
            DialogHelper.ApplyLocalizedResources(cadTouchTools, "ucoptiondialog");
            foreach (string key in new[] { "FitToWindow", "LPB_MoveShape", "LPB_RotateShape", "LPB_CopyShape", "LPB_Mirror", "LPB_DeleteShape" })
            {
                if (TryFindText(key) is string text)
                {
                    cadTouchTools.Resources[key] = text;
                }
            }

            SetSelectingTexts(cadTouchTools);
            cadTouchTools.Resources["CadPanel.Size"] = LocalizedText.GetRequired("CadPanel.Size");
            drawingSurface.CadDrawer.RefreshResources();
            cadTouchTools.FlowDirection = drawingSurface.CadDrawer.FlowDirection = drawingStatusBar!.FlowDirection;
        }

        private void RefreshCadTouchTools()
        {
            if (cadTouchTools == null || drawingStatusBar == null || CurrentAppMode != CommonEnums.EApplicationMode.CAD)
            {
                return;
            }

            if (!cadCanvas.IsMultiSelecting)
            {
                toolAwaitingSelection = null;
            }

            // A mouse shows the first step of a tool as soon as it moves over the drawing; a finger does not get there before it taps.
            if (hintedCommand != cadCanvas.CurrentCommand)
            {
                hintedCommand = cadCanvas.CurrentCommand;
                if (drawingStatusBar.CanCancel && hintedCommand is BaseCommand tool)
                {
                    tool.ShowCommandStatus();
                }
            }

            // The tracking part of the status line has its own button here.
            ShowTouchCommands(cadTouchTools, cadCanvas);
            bool selecting = cadCanvas.CurrentCommand is SelectCommand or NoneCommand;
            cadTouchTools.ShowSelection(selecting && cadCanvasDx.SidePanel.Selection is { } selected
                ? new TouchSelection(selected.Name, selected.Size, CanCopy: true) : null);
            cadTouchTools.ShowMultiSelect(cadCanvas.IsMultiSelecting, selecting, Unselected(cadCanvas),
                toolAwaitingSelection?.Header);
            cadTouchTools.ShowModes(cadCanvas.ConfigurationSettings?.SnapPointSettings?.SnapPointEnable == true, cadCanvas.CanDrawStraight,
                tracking: cadCanvas.ConfigurationSettings?.SnapPointSettings?.TemporaryTrackSnapPointEnable == true);
            drawingSurface.CadDrawer.ShowContents(cadCanvas.DataModel?.ActiveDrawingObjects.Count > 0, cadCanvas.DataModel?.SelectedCount > 0);
        }

        /// <summary>
        /// The drawer and the keyboard take height from the drawing. A drawing that was all in view stays so, a closer view
        /// keeps its middle, and what is selected stays above the task card.
        /// </summary>
        private void KeepCadInView(Avalonia.Size before, Avalonia.Size after)
        {
            if (commandLayout == CommandLayout.Desktop || CurrentAppMode != CommonEnums.EApplicationMode.CAD || before.Height <= 0 || before.Width <= 0 || after.Height <= 0 ||
                cadCanvasDx.CanvasD2D.CanvasRenderTarget is not { IsReady: true })
            {
                return;
            }

            double free = FreeCadHeight(after.Height);
            bool whole = ScreenBounds(cadCanvas.DataModel.ActiveDrawingObjects) is { } all &&
                new Rect(before).Inflate(1).Contains(all);
            if (whole)
            {
                FitCadAboveCard(cadCanvas.DataModel.ActiveDrawingObjects);
            }
            else
            {
                cadCanvasDx.MoveView(new Vector2((float)((after.Width - before.Width) / 2), (float)((after.Height - before.Height) / 2)));
            }

            if (ScreenBounds([.. cadCanvas.DataModel.SelectedObjects]) is { } selected && (selected.Top < 0 || selected.Bottom > free))
            {
                cadCanvasDx.MoveView(new Vector2(0, (float)((free / 2) - selected.Center.Y)));
            }
        }

        private void FitCadAboveCard(List<IDrawObject> drawing)
        {
            double height = cadCanvasDx.Bounds.Height;
            double free = FreeCadHeight(height);
            if (drawing.Count == 0 || free >= height || free < 80)
            {
                FitCanvasToWindow();
                return;
            }

            // Fit a taller frame, so that the drawing gets the scale it has room for, and then lift it above the card.
            RectangleF bounds = RectangleHelper.GetFullBoundingRectangle(drawing);
            cadCanvasDx.FitToWindow(new RectangleF(bounds.X, bounds.Y, bounds.Width, bounds.Height * height / free));
            if (ScreenBounds(drawing) is { } shown)
            {
                cadCanvasDx.MoveView(new Vector2(0, (float)((free / 2) - shown.Center.Y)));
            }
        }

        private double FreeCadHeight(double height)
        {
            return cadTouchTools is { IsVisible: true, Bounds.Height: > 0 } tools ? height - tools.Bounds.Height - tools.Margin.Bottom : height;
        }

        private Rect? ScreenBounds(List<IDrawObject> shapes)
        {
            if (shapes.Count == 0)
            {
                return null;
            }

            RectangleF bounds = RectangleHelper.GetFullBoundingRectangle(shapes);
            return new Rect(cadCanvasDx.PointToScreen(new Point(bounds.X, bounds.Y)),
                cadCanvasDx.PointToScreen(new Point(bounds.X + bounds.Width, bounds.Y + bounds.Height))).Normalize();
        }
    }
}
