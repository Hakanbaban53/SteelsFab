using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia;
using MessageBoxButtons = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAD.Commands
{
    internal class TextToVectorCommand : BaseCommand
    {
        public double SkewAngle { get; set; }

        public Size? TextSize { get; set; }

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
            if (!CurrentCanvas.DataModel.SelectedObjects.Any())
            {
                _ = CurrentCanvas.ShowCommandDialog(CommonFunction.GetUIMessage("SELECT_TEXT_SHAPE"), CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
                return;
            }
            if (CurrentCanvas.DataModel.SelectedObjects.Count() > 1)
            {
                _ = CurrentCanvas.ShowCommandDialog(CommonFunction.GetUIMessage("VALID_TEXT_SHAPE"), CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
                return;
            }
            if (CurrentCanvas.DataModel.SelectedObjects.ToList()[0].ObjectType != CommonEnums.EShape.Text)
            {
                _ = CurrentCanvas.ShowCommandDialog(CommonFunction.GetUIMessage("VALID_TEXT_SHAPE"), CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
                return;
            }
            TextTool textTool = (TextTool)CurrentCanvas.DataModel.SelectedObjects.ToList()[0];
            textTool.TextParam.lstShapePolyLines.ForEach(drawObject =>
            {
                drawObject.IsSelected = true;
            });
            CurrentCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            CurrentCanvas.DataModel.DeleteObject(textTool);
            CurrentCanvas.DataModel.RemoveSelectedObjects();
            List<IDrawObject> drawobjects = ConvertTextToPolylines(textTool, SkewAngle, TextSize);
            CurrentCanvas.DataModel.AddObjects(CurrentCanvas.DataModel.ActiveLayer, drawobjects);
            CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
        }

        internal static List<IDrawObject> ConvertTextToPolylines(TextTool text, double skewAngle = 0.0, Size? size = null)
        {
            List<IDrawObject> list = text.TextParam.lstShapePolyLines;
            float simplifyTolerance = 0.01f;
            for (int i = 0; i < list.Count; i++)
            {
                list[i] = DouglasPeucker.DouglasPeuckerSimplify([list[i]], simplifyTolerance)[0];
            }
            if (size.HasValue)
            {
                bool flag = size.Value.Width.RoundToSmallPrecision() > 0.0;
                RectangleF boundingRect = text.GetBoundingRect();
                double num = flag ? GeometryMath.SafeRatio(size.Value.Width, boundingRect.Width) : 1.0;
                double scaleY = GeometryMath.SafeRatio(size.Value.Height, boundingRect.Height);
                list = ScaleCommand.ScaleShapes(list, new UnitPoint(boundingRect.Location), num, scaleY);
            }
            RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(list);
            ApplySkew(list, skewAngle);
            UnitPoint unitPoint = new UnitPoint(boundingRectangle.Location) - new UnitPoint(RectangleHelper.GetBoundingRectangle(list).Location);
            list.ForEach(drawObject =>
            {
                drawObject.Move(unitPoint);
            });
            List<IDrawObject> drawObjects = ArcFitter.FitShapes(list);
            foreach (IDrawObject item in drawObjects)
            {
                item.IsSelected = false;
            }
            VectorTextCommand.AssignMarkGroupToText(drawObjects);
            return drawObjects;
        }

        private static void ApplySkew(List<IDrawObject> drawObjects, double skewAngle)
        {
            IEnumerable<PolyLineTool> enumerable = drawObjects.OfType<PolyLineTool>();
            foreach (PolyLineTool item in enumerable)
            {
                item.PolyLineParam.PolylinePoints = [.. item.PolyLineParam.PolylinePoints.Select(unitPoint => PointHelper.GetSkewPoint(unitPoint, skewAngle))];
            }
        }

    }
}
