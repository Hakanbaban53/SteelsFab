using SteelsCAM.CadCam.CAD.Canvases;
using SteelsCAM.CadCam.Shared.Canvases;
using SteelsCAM.CadCam.Shared.Core;
using SteelsCAM.CadCam.Shared.DrawingDialogs;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SteelsCAM.CadCam.CAD.Commands;

namespace SteelsCAM.CadCam.Shared.Commands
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
                    Method2();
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
            string string_ = string.Empty;
            string string_2 = string.Empty;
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
                        string_2 = CurrentCanvas.GetStatusBarMessage("LINE");
                        string_ = CurrentCanvas.GetStatusBarMessage("INPUT_LENGTH_AND_ANGLE");
                        break;
                    case CommonEnums.EShape.Circle:
                        string_2 = CurrentCanvas.GetStatusBarMessage("CIRCLE");
                        string_ = CurrentCanvas.GetStatusBarMessage("INPUT_RADIUS");
                        break;
                    case CommonEnums.EShape.Arc:
                        string_2 = CurrentCanvas.GetStatusBarMessage("ARC");
                        string_ = CurrentCanvas.GetStatusBarMessage("INPUT_RADIUS");
                        break;
                    case CommonEnums.EShape.Rectangle:
                        string_2 = CurrentCanvas.GetStatusBarMessage("RECTANGLE");
                        string_ = CurrentCanvas.GetStatusBarMessage("INPUT_LENGTH_WIDTH_AND_ANGLE");
                        break;
                    case CommonEnums.EShape.Ellipse:
                        string_2 = CurrentCanvas.GetStatusBarMessage("ELLIPSE");
                        string_ = CurrentCanvas.GetStatusBarMessage("INPUT_LENGTH_WIDTH");
                        break;
                    case CommonEnums.EShape.Polygon:
                        string_2 = CurrentCanvas.GetStatusBarMessage("POLYGON");
                        string_ = CurrentCanvas.GetStatusBarMessage("INPUT_SIDES_RADIUS");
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
            CurrentCanvas.SetStatusBarMessage(string_2, string_);
        }

        internal async Task UpdateProperties(CadCanvas wpfcadCanvas_0, IEnumerable<IDrawObject> ienumerable_0)
        {
            IEnumerable<IDrawObject> enumerable = ienumerable_0.Where(shape => shape.CanEditInCad);
            if (!enumerable.Any())
            {
                return;
            }
            List<IDrawObject> list = [.. enumerable.Where(idrawObject_0 => idrawObject_0 is CompositeDimensionTool)];
            List<IDrawObject> ienumerable_1 = [.. enumerable.Except(list)];
            bool flag = ienumerable_1.IsNullOrEmpty() && !list.IsNullOrEmpty();
            bool flag2 = !ienumerable_1.IsNullOrEmpty() && list.IsNullOrEmpty();
            if (!enumerable.IsNullOrEmpty())
            {
                if (!flag && !flag2)
                {
                    enumerable = enumerable.Except(list);
                }
                if (wpfcadCanvas_0.PresentProperties is { } present)
                {
                    DrawingProperties form = new(wpfcadCanvas_0, [.. enumerable]);
                    await present(form).ConfigureAwait(true);
                    if (form.Accepted)
                    {
                        form.UpdateAllSelectedItems();
                    }

                    if (wpfcadCanvas_0.CurrentCommand is DimensionBaseCommand)
                    {
                        wpfcadCanvas_0.NewDrawingObject = null;
                    }
                }
                else
                {
                    PropertyGridWindow dialog = new(wpfcadCanvas_0, enumerable);
                    if (!ShowPropertyDialog(dialog))
                    {
                        return;
                    }

                    dialog.UpdateAllSelectedItems();
                }
            }
            Method2();
            wpfcadCanvas_0.DoInvalidate();
            wpfcadCanvas_0.Focus();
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
                    Method2();
                }
                return value;
            }
            return value;
        }

        private void Method2()
        {
            CurrentCanvas.ClearCurrentCommand();
            CurrentCanvas.SetCommand(new SelectCommand());
            ShowCommandStatus(CommandEnums.CommandStatusExtended.Select);
        }

    }
}
