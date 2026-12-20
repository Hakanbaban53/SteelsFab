using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Avalonia;
using SteelsCAM.CadCam;
using SteelsCAM.CadCam.CAMHelper;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.DrawingGeometry;
using MessageBoxButtons = SteelsCAM.CadCam.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsCAM.CadCam.CommonEnums.MessageBoxIcon;

namespace SteelsCAM.CadCam.Command
{
    public class TextToVectorCommand : BaseCommand
    {
        [CompilerGenerated]
        private double double_0;

        [CompilerGenerated]
        private Size? nullable_0;

        public double SkewAngle
        {
            [CompilerGenerated]
            get
            {
                return double_0;
            }
            [CompilerGenerated]
            set
            {
                double_0 = value;
            }
        }

        public Size? TextSize
        {
            [CompilerGenerated]
            get
            {
                return nullable_0;
            }
            [CompilerGenerated]
            set
            {
                nullable_0 = value;
            }
        }

        public override void Execute()
        {
            if (CanExecute())
            {
                TextToVector();
                CurrentCanvas.SetCommand(new NoneCommand());
            }
        }

        private void TextToVector()
        {
            if (CurrentCanvas.DataModel.SelectedObjects.Count() == 0)
            {
                _ = CurrentCanvas.ShowCommandDialog(CommonFunction.GetUIMessage("SELECT_TEXT_SHAPE"), CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
                return;
            }
            if (CurrentCanvas.DataModel.SelectedObjects.Count() > 1)
            {
                _ = CurrentCanvas.ShowCommandDialog(CommonFunction.GetUIMessage("VALID_TEXT_SHAPE"), CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
                return;
            }
            if (CurrentCanvas.DataModel.SelectedObjects.ToList()[0].ObjectType != CommonEnums.eShape.Text)
            {
                _ = CurrentCanvas.ShowCommandDialog(CommonFunction.GetUIMessage("VALID_TEXT_SHAPE"), CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
                return;
            }
            TextTool textTool = (TextTool)CurrentCanvas.DataModel.SelectedObjects.ToList()[0];
            textTool.TextParam.lstShapePolyLines.ForEach((IDrawObject idrawObject_0) =>
            {
                idrawObject_0.IsSelected = true;
            });
            CurrentCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            CurrentCanvas.DataModel.DeleteObject(textTool);
            CurrentCanvas.DataModel.RemoveSelectedObjects();
            List<IDrawObject> drawobjects = smethod_0(textTool, SkewAngle, TextSize);
            CurrentCanvas.DataModel.AddObjects(CurrentCanvas.DataModel.ActiveLayer, drawobjects);
            CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
        }

        internal static List<IDrawObject> smethod_0(TextTool textTool_0, double double_1 = 0.0, Size? nullable_1 = null)
        {
            List<IDrawObject> list = textTool_0.TextParam.lstShapePolyLines;
            float float_ = 0.01f;
            for (int i = 0; i < list.Count; i++)
            {
                list[i] = DouglasPeucker.DouglasPeuckerSimplify(new List<IDrawObject> { list[i] }, float_)[0];
            }
            if (nullable_1.HasValue)
            {
                bool flag = nullable_1.Value.Width.RoundToSmallPrecision() > 0.0;
                RectangleF boundingRect = textTool_0.GetBoundingRect();
                double num = flag ? GeometryMath.SafeRatio(nullable_1.Value.Width, boundingRect.Width) : 1.0;
                double double_2 = GeometryMath.SafeRatio(nullable_1.Value.Height, boundingRect.Height);
                list = ScaleCommand.ScaleShapes(list, new UnitPoint(boundingRect.Location), num, double_2);
            }
            RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(list);
            smethod_1(list, double_1);
            UnitPoint unitPoint_0 = new UnitPoint(boundingRectangle.Location) - new UnitPoint(RectangleHelper.GetBoundingRectangle(list).Location);
            list.ForEach((IDrawObject idrawObject_0) =>
            {
                idrawObject_0.Move(unitPoint_0);
            });
            List<IDrawObject> list2 = Class202.smethod_0(list);
            list2?.ForEach((IDrawObject idrawObject_0) =>
            {
                idrawObject_0.IsSelected = false;
            });
            VectorTextCommand.AssignMarkGroupToText(list2);
            return list2;
        }

        private static void smethod_1(List<IDrawObject> list_0, double double_1)
        {
            IEnumerable<PolyLineTool> enumerable = list_0.OfType<PolyLineTool>();
            foreach (PolyLineTool item in enumerable)
            {
                item.PolyLineParam.PolylinePoints = item.PolyLineParam.PolylinePoints.Select((UnitPoint unitPoint_0) => PointHelper.GetSkewPoint(unitPoint_0, double_1)).ToList();
            }
        }

    }
}
