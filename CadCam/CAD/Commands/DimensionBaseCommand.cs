using SteelsFab.Data;
using SteelsFab.CadCam.CAD.Canvases;
using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Canvases;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.DrawingDialogs;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsFab.CadCam.CAD.Input.InputParamClasses;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAD.Commands
{
    internal abstract class DimensionBaseCommand : BaseCommand
    {
        protected DrawingProperties? PropertyDialog { get; set; }

        protected CompositeDimensionTool? NewDimensionTool { get; set; }

        [field: CompilerGenerated]
        public CompositeDimensionTool? ExistingObject
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        protected DimensionInputParameter? LocalDimensionInputParameter { get; set; }

        [field: CompilerGenerated]
        protected bool IsEditMode
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        protected virtual void CompleteDimensionTool(CommonCanvas wpfcommonCanvas1)
        {
            if (wpfcommonCanvas1 != null && wpfcommonCanvas1.NewDrawingObject != null)
            {
                wpfcommonCanvas1.NewDrawingObject.CompleteDrawingOperation();
                wpfcommonCanvas1.DataModel.AddObject(wpfcommonCanvas1.DataModel.DimensionLayer, wpfcommonCanvas1.NewDrawingObject);
                wpfcommonCanvas1.NewDrawingObject = null;
                wpfcommonCanvas1.DoInvalidate();
            }
        }

        protected void CancelDimensionCommand(CommandEnums.CommandStatusExtended placementStep)
        {
            if (IsEditMode)
            {
                CloseHiddenPropertyDialog();
                return;
            }

            if (CurrentCommandStatusExtended != placementStep ||
                CurrentCanvas?.NewDrawingObject is not { ObjectType: CommonEnums.EShape.Dimension } dimension)
            {
                return;
            }

            ICanvasLayer layer = CurrentCanvas.DataModel.DimensionLayer;
            IDrawObject? provisionalObject = layer.Objects.FirstOrDefault(item => item.Id == dimension.Id);
            if (provisionalObject != null)
            {
                layer.DeleteObject(provisionalObject);
            }
        }

        internal void CloseHiddenPropertyDialog()
        {
            if (PropertyDialog is not { IsHidden: true } dialog)
            {
                return;
            }

            PropertyDialog = null;
            dialog.Close();
        }

        protected virtual IDrawObject? GetDrawingObjectToMeasure(UnitPoint unitPoint1, CommonCanvas wpfcommonCanvas1)
        {
            if (!unitPoint1.IsEmpty && wpfcommonCanvas1 != null)
            {
                if (wpfcommonCanvas1 is CadCanvas)
                {
                    foreach (IDrawObject activeDrawingObject in wpfcommonCanvas1.DataModel.ActiveDrawingObjects)
                    {
                        if (activeDrawingObject.PointInObject(wpfcommonCanvas1, unitPoint1))
                        {
                            return activeDrawingObject;
                        }
                    }
                }
                else if (wpfcommonCanvas1 is CamCanvas camCanvas)
                {
                    return ShapeFinder.FindBorderHit(camCanvas, unitPoint1)?.CAMShapeTool_0;
                }
            }
            return null;
        }

        protected static IDrawObject? GetChildDrawingObject(UnitPoint unitPoint1, IDrawObject? idrawObject0, CommonCanvas wpfcommonCanvas1)
        {
            if (idrawObject0 == null || wpfcommonCanvas1 == null)
            {
                return null;
            }

            switch (idrawObject0)
            {
                case JoinTool join when join.ObjectType == CommonEnums.EShape.JoinTool:
                    IDrawObject? joined = FindHit(unitPoint1, wpfcommonCanvas1, join.JointToolParameter.DrawingObjects);
                    return joined?.ObjectType is CommonEnums.EShape.Rectangle or CommonEnums.EShape.PolyLine or CommonEnums.EShape.Polygon or CommonEnums.EShape.CAMShape or CommonEnums.EShape.JoinTool
                        ? GetChildDrawingObject(unitPoint1, joined, wpfcommonCanvas1)
                        : joined;
                case CAMShapeTool camShape when camShape.ObjectType == CommonEnums.EShape.CAMShape:
                    CloseShapeTool?[] contours = [camShape.CAMShapeParam.ClosedShapeOuterLayer, .. camShape.CAMShapeParam.ClosedShapeInnerObjects];
                    return contours.Select(contour => FindEdgeHit(unitPoint1, contour, wpfcommonCanvas1)).FirstOrDefault(hit => hit != null);
                case { ObjectType: CommonEnums.EShape.Rectangle or CommonEnums.EShape.PolyLine or CommonEnums.EShape.Polygon }:
                    return FindHit(unitPoint1, wpfcommonCanvas1, PolyLineTool.GetLines(idrawObject0.GetPolylinePoints(isAllPoints: true)));
                default:
                    return null;
            }
        }

        private static IDrawObject? FindHit(UnitPoint point, CommonCanvas canvas, List<IDrawObject>? candidates)
        {
            return candidates?.FirstOrDefault(candidate => candidate.PointInObject(canvas, point));
        }

        private static IDrawObject? FindEdgeHit(UnitPoint point, CloseShapeTool? contour, CommonCanvas canvas)
        {
            return contour == null
                ? null
                : FindHit(point, canvas, contour.CloseShapeParam.DrawingObjects)
                    ?? FindHit(point, canvas, contour.TopBevelCloseShape?.CloseShapeParam.DrawingObjects)
                    ?? FindHit(point, canvas, contour.BottomBevelCloseShape?.CloseShapeParam.DrawingObjects);
        }

        public override void Execute(UnitPoint mousePoint, CommandEnums.CommandSenderType commandSenderType)
        {
            HandleMouse(mousePoint, commandSenderType);
        }

        public override void Execute(UnitPoint mousePoint, List<IDrawObject> hitList, CommandEnums.CommandSenderType commandSenderType)
        {
            HandleMouse(mousePoint, commandSenderType);
        }

        private void HandleMouse(UnitPoint mousePoint, CommandEnums.CommandSenderType sender)
        {
            if (!CanExecute())
            {
                return;
            }

            switch (sender)
            {
                case CommandEnums.CommandSenderType.MouseMove:
                    OnMouseMove(mousePoint);
                    break;
                case CommandEnums.CommandSenderType.MouseUp:
                    if (IsEditMode)
                    {
                        OnEditClick(mousePoint);
                    }
                    else
                    {
                        OnPlaceClick(mousePoint);
                    }
                    break;
                case CommandEnums.CommandSenderType.None:
                case CommandEnums.CommandSenderType.MouseDown:
                case CommandEnums.CommandSenderType.MouseDownRight:
                default:
                    break;
            }
            ShowCommandStatus();
            CurrentCanvas.DoInvalidate();
        }

        protected abstract void OnMouseMove(UnitPoint mousePoint);

        /// <summary>A click while a new dimension is being placed.</summary>
        protected abstract void OnPlaceClick(UnitPoint mousePoint);

        /// <summary>A click while an existing dimension is being edited: step by step, one point is picked again.</summary>
        protected virtual void OnEditClick(UnitPoint mousePoint)
        {
            switch (CurrentCommandStatusExtended)
            {
                case CommandEnums.CommandStatusExtended.Step1:
                    EditDimension(() => EditStartPoint(mousePoint));
                    break;
                case CommandEnums.CommandStatusExtended.Step2:
                    EditDimension(() => EditEndPoint(mousePoint));
                    break;
                case CommandEnums.CommandStatusExtended.Step3:
                    EditDimension(() => EditTextPoint(mousePoint));
                    break;
                case CommandEnums.CommandStatusExtended.None:
                case CommandEnums.CommandStatusExtended.Select:
                case CommandEnums.CommandStatusExtended.OperationFailed:
                case CommandEnums.CommandStatusExtended.EditProperty:
                case CommandEnums.CommandStatusExtended.Step4:
                default:
                    break;
            }
        }

        protected virtual void EditStartPoint(UnitPoint mousePoint)
        {
        }

        protected virtual void EditEndPoint(UnitPoint mousePoint)
        {
        }

        protected void EditTextPoint(UnitPoint mousePoint)
        {
            if (LocalDimensionInputParameter is not { } input)
            {
                return;
            }

            input.XLocationPoint = mousePoint.XWhole;
            input.YLocationPoint = mousePoint.YWhole;
            ReadPoints(input, mousePoint);
            ShowDialogAndFinish();
        }

        /// <summary>Takes the measured points from the dialog; the text goes where it was clicked.</summary>
        protected abstract void ReadPoints(DimensionInputParameter input, UnitPoint textPoint);

        /// <summary>Runs one step of editing with the values of the dialog; a failure ends the command.</summary>
        protected void EditDimension(Action step)
        {
            try
            {
                if (TryReadDimensionInput())
                {
                    step();
                }
            }
            catch (Exception exception) when (ErrorPolicy.IsRecoverable(exception))
            {
                ExceptionHelper.LogError(exception);
                ResetCommandAndData();
            }
        }

        protected void ShowDialogAndFinish()
        {
            if (ShowPropertyDialog())
            {
                PropertyDialog?.UpdateAllSelectedItems();
                ResetCommandAndData();
            }
        }

        /// <summary>Moves the dimension that is being placed with the mouse; without one, placing starts again.</summary>
        protected void DragNewDimension(UnitPoint mousePoint)
        {
            if (CurrentCanvas.NewDrawingObject is CompositeDimensionTool dimension)
            {
                dimension.UpdateDimensionTool(mousePoint);
                return;
            }

            ClearPicks();
            CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
        }

        /// <summary>Forgets what was picked on the drawing.</summary>
        protected abstract void ClearPicks();

        protected void ResetCommandAndData()
        {
            ClearPicks();
            ResetData();
        }

        /// <summary>Redraws the dimension that is being edited after the dialog's values changed.</summary>
        public virtual void UpdateRuntimeDimensionTool()
        {
            if (!TryReadDimensionInput() || !TryRefreshPicks(LocalDimensionInputParameter))
            {
                return;
            }

            NewDimensionTool = CreateDimension();
            if (NewDimensionTool != null)
            {
                CurrentCanvas.NewDrawingObject = NewDimensionTool;
            }
        }

        /// <returns>Whether the dialog's points differ from the picked ones and a dimension can be made of them.</returns>
        protected virtual bool TryRefreshPicks(DimensionInputParameter input)
        {
            return false;
        }

        protected virtual CompositeDimensionTool? CreateDimension()
        {
            return null;
        }

        protected static bool IsBetween(double value, double first, double second)
        {
            return (value.GreaterThanInP4(first) && value.LessThanInP4(second)) || (value.GreaterThanInP4(second) && value.LessThanInP4(first));
        }

        /// <returns>The only axis two points can be measured along when they are level or plumb, otherwise null.</returns>
        protected static CommonEnums.DimensionType? OnlyAxis(UnitPoint first, UnitPoint second)
        {
            return first.X.EqualsInPrecision4(second.X) ? CommonEnums.DimensionType.Vertical
                : first.Y.EqualsInPrecision4(second.Y) ? CommonEnums.DimensionType.Horizontal
                : null;
        }

        public bool ShowPropertyDialog()
        {
            if (PropertyDialog == null)
            {
                return false;
            }
            bool value;
            if (!(value = PropertyDialog.ShowModal()))
            {
                if (!PropertyDialog.IsHidden && PropertyDialog.ResumeEmbedded == null)
                {
                    ResetCommandAndData();
                }
                return value;
            }
            return value;
        }

        protected void SetUpdatedParameter(CompositeDimensionTool dimensionToolV71)
        {
            ArgumentNullException.ThrowIfNull(dimensionToolV71);
            if (LocalDimensionInputParameter is { } input)
            {
                input.UpdatedDimensionParameter = dimensionToolV71.ShapeParam;
            }
        }

        [MemberNotNullWhen(true, nameof(LocalDimensionInputParameter))]
        protected bool TryReadDimensionInput()
        {
            if (PropertyDialog?.CurrentControl?.InputParameter is not DimensionInputParameter input)
            {
                return false;
            }
            LocalDimensionInputParameter = input;
            return true;
        }

        protected static bool IsPointChanged(UnitPoint unitPoint1, UnitPoint unitPoint2)
        {
            return !unitPoint1.EqualsInPrecision(unitPoint2, 0.1);
        }

        public void ResetData()
        {
            CloseHiddenPropertyDialog();
            ExistingObject = null;
            PropertyDialog = null;
            LocalDimensionInputParameter = null;
            NewDimensionTool = null;
            CurrentCanvas.SetCommand(new SelectCommand());
        }
    }
}
