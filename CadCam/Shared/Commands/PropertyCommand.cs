using SteelsFab.CadCam.CAD.Canvases;
using SteelsFab.CadCam.Shared.Canvases;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.DrawingDialogs;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SteelsFab.CadCam.CAD.Commands;

namespace SteelsFab.CadCam.Shared.Commands
{
    internal class PropertyCommand : BaseCommand
    {
        public override CommandEnums.CommandStatus CurrentOperationStatus
        {
            get => CommandEnums.CommandStatus.SelectShapeToEditProperty;
            set
            {
            }
        }

        public PropertyCommand(CommonCanvas wpfcommonCanvas1)
        {
            CurrentCanvas = wpfcommonCanvas1;
            CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.EditProperty;
        }

        public override async void Execute()
        {
            if (!CanExecute())
            {
                return;
            }
            if (CurrentCanvas is CadCanvas wPFCadCanvas && wPFCadCanvas.DataModel.SelectedCount > 0)
            {
                await UpdateProperties(wPFCadCanvas, wPFCadCanvas.DataModel.SelectedObjects).ConfigureAwait(true);
                if (CurrentCanvas.CurrentCommand is not DimensionBaseCommand)
                {
                    ReturnToSelect();
                }
            }
            else
            {
                SelectCommand selectCommand = new();
                CurrentCanvas.SetCommand(selectCommand);
                selectCommand.Execute();
            }
        }

        public override void ShowCommandStatus()
        {
            string secondEmpty = string.Empty;
            string empty = string.Empty;
            CommandEnums.CommandStatusExtended currentCommandStatusExtended = CurrentCommandStatusExtended;
            if (currentCommandStatusExtended == CommandEnums.CommandStatusExtended.EditProperty)
            {
                _ = new CoOrdinateHelper();
                List<IDrawObject> hitObjects = CurrentCanvas.DataModel.GetHitObjects(CurrentCanvas, CoOrdinateHelper.ToUnit(CurrentCanvas.MouseDownPoint));
                IDrawObject? drawObject = (hitObjects == null || hitObjects.Count <= 0) ? CurrentCanvas.DataModel.SelectedObjects.FirstOrDefault() : hitObjects.FirstOrDefault();
                if (drawObject == null)
                {
                    return;
                }
                switch (drawObject.ObjectType)
                {
                    case CommonEnums.EShape.Line:
                        empty = CurrentCanvas.GetStatusBarMessage("LINE");
                        secondEmpty = CurrentCanvas.GetStatusBarMessage("INPUT_LENGTH_AND_ANGLE");
                        break;
                    case CommonEnums.EShape.Circle:
                        empty = CurrentCanvas.GetStatusBarMessage("CIRCLE");
                        secondEmpty = CurrentCanvas.GetStatusBarMessage("INPUT_RADIUS");
                        break;
                    case CommonEnums.EShape.Arc:
                        empty = CurrentCanvas.GetStatusBarMessage("ARC");
                        secondEmpty = CurrentCanvas.GetStatusBarMessage("INPUT_RADIUS");
                        break;
                    case CommonEnums.EShape.Rectangle:
                        empty = CurrentCanvas.GetStatusBarMessage("RECTANGLE");
                        secondEmpty = CurrentCanvas.GetStatusBarMessage("INPUT_LENGTH_WIDTH_AND_ANGLE");
                        break;
                    case CommonEnums.EShape.Ellipse:
                        empty = CurrentCanvas.GetStatusBarMessage("ELLIPSE");
                        secondEmpty = CurrentCanvas.GetStatusBarMessage("INPUT_LENGTH_WIDTH");
                        break;
                    case CommonEnums.EShape.Polygon:
                        empty = CurrentCanvas.GetStatusBarMessage("POLYGON");
                        secondEmpty = CurrentCanvas.GetStatusBarMessage("INPUT_SIDES_RADIUS");
                        break;
                    case CommonEnums.EShape.PolyLine or CommonEnums.EShape.Text or CommonEnums.EShape.ClosedShape or
                        CommonEnums.EShape.LeadInLeadOut or CommonEnums.EShape.CAMShape or
                        CommonEnums.EShape.CuttingTool or CommonEnums.EShape.Arc2 or CommonEnums.EShape.Arc3 or
                        CommonEnums.EShape.BezierCurve or CommonEnums.EShape.PolyBezierCurve or
                        CommonEnums.EShape.Remnant or CommonEnums.EShape.Curve or CommonEnums.EShape.Dimension or
                        CommonEnums.EShape.Insert or CommonEnums.EShape.Spline or CommonEnums.EShape.MText or
                        CommonEnums.EShape.RectangleUsingHeightWidth or
                        CommonEnums.EShape.RectangleUsingStartPointEndPoint or
                        CommonEnums.EShape.LineUsingInputDialog or CommonEnums.EShape.CircleUsingInputDialog or
                        CommonEnums.EShape.PolygonUsingInputDialog or CommonEnums.EShape.EllipseUsingInputDialog or
                        CommonEnums.EShape.ErrorTool or CommonEnums.EShape.Point or CommonEnums.EShape.Oval or
                        CommonEnums.EShape.RadiusSlot or CommonEnums.EShape.CommonCutGuide or
                        CommonEnums.EShape.CommonCutLeadGuide or CommonEnums.EShape.CommonCutLeadDirectionGuide or
                        CommonEnums.EShape.JoinTool or CommonEnums.EShape.Square or
                        CommonEnums.EShape.EquilateralTriangle or CommonEnums.EShape.Triangle or
                        CommonEnums.EShape.IrregularShape or CommonEnums.EShape.Image or
                        CommonEnums.EShape.TextMark:
                    default:
                        break;
                }
            }
            CurrentCanvas.SetStatusBarMessage(empty, secondEmpty);
        }

        internal async Task UpdateProperties(CadCanvas cadCanvas, IEnumerable<IDrawObject> drawObjects)
        {
            IEnumerable<IDrawObject> enumerable = drawObjects.Where(shape => shape.CanEditInCad);
            if (!enumerable.Any())
            {
                return;
            }
            List<IDrawObject> list = [.. enumerable.Where(drawObject => drawObject is CompositeDimensionTool)];
            List<IDrawObject> otherDrawObjects = [.. enumerable.Except(list)];
            bool flag = otherDrawObjects.IsNullOrEmpty() && !list.IsNullOrEmpty();
            bool hasOnlyOtherObjects = !otherDrawObjects.IsNullOrEmpty() && list.IsNullOrEmpty();
            if (!enumerable.IsNullOrEmpty())
            {
                if (!flag && !hasOnlyOtherObjects)
                {
                    enumerable = enumerable.Except(list);
                }
                if (cadCanvas.PresentProperties is { } present)
                {
                    DrawingProperties form = new(cadCanvas, [.. enumerable]);
                    await present(form).ConfigureAwait(true);
                    if (form.Accepted)
                    {
                        form.UpdateAllSelectedItems();
                    }

                    if (cadCanvas.CurrentCommand is DimensionBaseCommand)
                    {
                        cadCanvas.NewDrawingObject = null;
                    }
                }
                else
                {
                    PropertyGridWindow dialog = new(cadCanvas, enumerable);
                    if (!ShowPropertyDialog(dialog))
                    {
                        return;
                    }

                    dialog.UpdateAllSelectedItems();
                }
            }
            ReturnToSelect();
            cadCanvas.DoInvalidate();
            cadCanvas.Focus();
        }

        public bool ShowPropertyDialog(PropertyGridWindow? frmPropertyDialogV20)
        {
            if (frmPropertyDialogV20 == null)
            {
                return false;
            }
            bool value;
            if (!(value = frmPropertyDialogV20.ShowModal()))
            {
                if (!frmPropertyDialogV20.IsHidden)
                {
                    ReturnToSelect();
                }
                return value;
            }
            return value;
        }

        private void ReturnToSelect()
        {
            CurrentCanvas.ClearCurrentCommand();
            CurrentCanvas.SetCommand(new SelectCommand());
            ShowCommandStatus(CommandEnums.CommandStatusExtended.Select);
        }

    }
}
