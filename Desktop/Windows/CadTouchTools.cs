using System;
using System.Collections.Generic;
using System.Numerics;
using Avalonia;
using Avalonia.Threading;
using SteelsFab.CadCam.Shared.Canvases;
using SteelsFab.CadCam.Shared.Commands;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.Rendering;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using SteelsFab.Localization;

namespace SteelsFab.Desktop.Windows
{
    /// <summary>Keeps the phone's floating CAD tools and drawer in step with the drawing.</summary>
    internal sealed partial class MainWorkspace
    {
        private CanvasTouchTools? cadTouchTools;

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
            tools.MultiSelectRequested += start =>
            {
                if (start)
                {
                    canvas().StartMultiSelect();
                }
                else
                {
                    canvas().StopMultiSelect();
                }

                ScheduleCamState();
            };
            tools.SelectAllRequested += () => canvas().SelectAllShapes();
            tools.MoreRequested += surface.OpenContextMenuAtPointer;
            tools.CancelRequested += () =>
            {
                CancelCommand(this, null!);
                canvas().StopMultiSelect();
                ScheduleCamState();
            };
        }

        private static void SetSelectingTexts(CanvasTouchTools tools)
        {
            foreach (string key in new[] { "TouchSelect.Several", "TouchSelect.More" })
            {
                tools.Resources[key] = LocalizedText.GetRequired(key);
            }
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

            // The tracking part of the status line has its own button here.
            cadTouchTools.ShowCommands(drawingStatusBar.RepeatLabel, drawingStatusBar.CanCancel,
                drawingStatusBar.OperationStatus?.Split(" | ")[0]);
            bool selecting = cadCanvas.CurrentCommand is SelectCommand or NoneCommand;
            cadTouchTools.ShowSelection(selecting && cadCanvasDx.SidePanel.Selection is { } selected
                ? new TouchSelection(selected.Name, selected.Size, CanCopy: true) : null);
            cadTouchTools.ShowMultiSelect(cadCanvas.IsMultiSelecting, selecting);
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
