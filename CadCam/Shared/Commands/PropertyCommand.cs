using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SteelsCAM.CadCam.Canvases;
using SteelsCAM.CadCam.DrawingDialogs;

namespace SteelsCAM.CadCam.Command
{
    public class PropertyCommand : BaseCommand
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
                await UpdateProperties(wPFCadCanvas, wPFCadCanvas.DataModel.SelectedObjects).ConfigureAwait(false);
                if (CurrentCanvas.CurrentCommand is not DimensionBaseCommand)
                {
                    method_2();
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
                CoOrdinateHelper coOrdinateHelper = new();
                List<IDrawObject> hitObjects = CurrentCanvas.DataModel.GetHitObjects(CurrentCanvas, CoOrdinateHelper.ToUnit(CurrentCanvas.MouseDownPoint));
                IDrawObject drawObject = (hitObjects == null || hitObjects.Count <= 0) ? CurrentCanvas.DataModel.SelectedObjects.FirstOrDefault() : hitObjects.FirstOrDefault();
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
                    DrawingProperties form = new(wpfcadCanvas_0, enumerable.ToList());
                    await present(form).ConfigureAwait(false);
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
            method_2();
            wpfcadCanvas_0.DoInvalidate();
            wpfcadCanvas_0.Focus();
        }

        public bool ShowPropertyDialog(PropertyGridWindow frmPropertyDialogV20)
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
                    method_2();
                }
                return value;
            }
            return value;
        }

        private void method_2()
        {
            CurrentCanvas.CurrentCommand = null;
            CurrentCanvas.SetCommand(new SelectCommand());
            ShowCommandStatus(CommandEnums.CommandStatusExtended.Select);
        }

    }
}
