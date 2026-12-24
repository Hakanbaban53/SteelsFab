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
                    case CommonEnums.eShape.Line:
                        string_2 = CurrentCanvas.GetStatusBarMessage("LINE");
                        string_ = CurrentCanvas.GetStatusBarMessage("INPUT_LENGTH_AND_ANGLE");
                        break;
                    case CommonEnums.eShape.Circle:
                        string_2 = CurrentCanvas.GetStatusBarMessage("CIRCLE");
                        string_ = CurrentCanvas.GetStatusBarMessage("INPUT_RADIUS");
                        break;
                    case CommonEnums.eShape.Arc:
                        string_2 = CurrentCanvas.GetStatusBarMessage("ARC");
                        string_ = CurrentCanvas.GetStatusBarMessage("INPUT_RADIUS");
                        break;
                    case CommonEnums.eShape.Rectangle:
                        string_2 = CurrentCanvas.GetStatusBarMessage("RECTANGLE");
                        string_ = CurrentCanvas.GetStatusBarMessage("INPUT_LENGTH_WIDTH_AND_ANGLE");
                        break;
                    case CommonEnums.eShape.Ellipse:
                        string_2 = CurrentCanvas.GetStatusBarMessage("ELLIPSE");
                        string_ = CurrentCanvas.GetStatusBarMessage("INPUT_LENGTH_WIDTH");
                        break;
                    case CommonEnums.eShape.Polygon:
                        string_2 = CurrentCanvas.GetStatusBarMessage("POLYGON");
                        string_ = CurrentCanvas.GetStatusBarMessage("INPUT_SIDES_RADIUS");
                        break;
                    case CommonEnums.eShape.PolyLine or CommonEnums.eShape.Text or CommonEnums.eShape.ClosedShape or
                        CommonEnums.eShape.LeadInLeadOut or CommonEnums.eShape.CAMShape or
                        CommonEnums.eShape.CuttingTool or CommonEnums.eShape.Arc2 or CommonEnums.eShape.Arc3 or
                        CommonEnums.eShape.BezierCurve or CommonEnums.eShape.PolyBezierCurve or
                        CommonEnums.eShape.Remnant or CommonEnums.eShape.Curve or CommonEnums.eShape.Dimension or
                        CommonEnums.eShape.Insert or CommonEnums.eShape.Spline or CommonEnums.eShape.MText or
                        CommonEnums.eShape.RectangleUsingHeightWidth or
                        CommonEnums.eShape.RectangleUsingStartPointEndPoint or
                        CommonEnums.eShape.LineUsingInputDialog or CommonEnums.eShape.CircleUsingInputDialog or
                        CommonEnums.eShape.PolygonUsingInputDialog or CommonEnums.eShape.EllipseUsingInputDialog or
                        CommonEnums.eShape.ErrorTool or CommonEnums.eShape.Point or CommonEnums.eShape.Oval or
                        CommonEnums.eShape.RadiusSlot or CommonEnums.eShape.CommonCutGuide or
                        CommonEnums.eShape.CommonCutLeadGuide or CommonEnums.eShape.CommonCutLeadDirectionGuide or
                        CommonEnums.eShape.JoinTool or CommonEnums.eShape.Square or
                        CommonEnums.eShape.EquilateralTriangle or CommonEnums.eShape.Triangle or
                        CommonEnums.eShape.IrregularShape or CommonEnums.eShape.Image or
                        CommonEnums.eShape.TextMark:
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
