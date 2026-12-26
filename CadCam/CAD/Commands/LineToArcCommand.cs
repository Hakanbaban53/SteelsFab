using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using System.Collections.Generic;
using System.Linq;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAD.Commands
{
    internal class LineToArcCommand : BaseCommand
    {
        public override void Execute()
        {
            if (CanExecute())
            {
                AskAccuracyAndConvert();
            }
        }

        public override bool CanExecute()
        {
            return CurrentCanvas != null && CurrentCanvas.DataModel.SelectedCount > 0;
        }

        private void AskAccuracyAndConvert()
        {
            LineToArcAccuracyData lineToArcAccuracyData = new()
            {
                Accuracy = 30.0
            };
            LineToArcAccuracyData? dialogInput = DialogHelper.GetDialogInput(lineToArcAccuracyData);
            if (dialogInput != null)
            {
                DrawArcFromLines(dialogInput.Accuracy);
            }
            CurrentCanvas.SetCommand(new NoneCommand());
        }

        private List<List<PointF>> CollectLineChains(List<IDrawObject> drawObjects)
        {
            List<List<PointF>> list = [];
            List<PointF> pointFs = [];
            List<IDrawObject> all = drawObjects.FindAll(drawObject => drawObject.ObjectType == CommonEnums.EShape.Line);
            CurrentCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            CurrentCanvas.DataModel.DeleteObjects(all);
            List<IDrawObject> otherDrawObjects = [];
            IDrawObject[] array = new IDrawObject[all.Count];
            all.CopyTo(array);
            List<IDrawObject> thirdDrawObjects = [.. array];
            if (all.Count > 0)
            {
                while (thirdDrawObjects.Count != 0)
                {
                    otherDrawObjects.Clear();
                    otherDrawObjects.Add(thirdDrawObjects[0]);
                    UnitPoint unitPoint = thirdDrawObjects[0].ShapeParam.Points[0];
                    UnitPoint otherUnitPoint = thirdDrawObjects[0].ShapeParam.Points[1];
                    thirdDrawObjects.RemoveAt(0);
                    for (int num = 0; num <= all.Count; num++)
                    {
                        foreach (IDrawObject item in thirdDrawObjects)
                        {
                            LineParameter lineParameter = (LineParameter)item.ShapeParam;
                            if (!(lineParameter.StartPoint == otherUnitPoint))
                            {
                                if (lineParameter.EndPoint == unitPoint)
                                {
                                    otherDrawObjects.Insert(0, item);
                                    unitPoint = lineParameter.StartPoint;
                                    _ = thirdDrawObjects.Remove(item);
                                    break;
                                }
                                continue;
                            }
                            otherDrawObjects.Add(item);
                            otherUnitPoint = lineParameter.EndPoint;
                            _ = thirdDrawObjects.Remove(item);
                            break;
                        }
                    }
                    foreach (IDrawObject otherDrawObject in otherDrawObjects)
                    {
                        pointFs.Add(new PointF(otherDrawObject.ShapeParam.Points[0].X, otherDrawObject.ShapeParam.Points[0].Y));
                        pointFs.Add(new PointF(otherDrawObject.ShapeParam.Points[1].X, otherDrawObject.ShapeParam.Points[1].Y));
                    }
                    list.Add([.. pointFs]);
                    pointFs.Clear();
                }
            }
            return list;
        }

        public void DrawArcFromLines(double accuracy)
        {
            List<IDrawObject> list = [.. CurrentCanvas.DataModel.SelectedObjects.Where(drawObject2 => drawObject2.ObjectType == CommonEnums.EShape.Line)];
            IEnumerable<IDrawObject> source = CurrentCanvas.DataModel.SelectedObjects.Where(drawObject3 => drawObject3.ObjectType == CommonEnums.EShape.PolyLine);
            foreach (List<IDrawObject> item in from drawObject4 in source
                                               select PolyLineTool.GetLines(drawObject4.ShapeParam.Points) into item2
                                               where item2.Count > 0
                                               select item2)
            {
                list.AddRange(item);
            }
            CurrentCanvas.DataModel.RemoveSelectedObjects();
            IEnumerable<List<PointF>> enumerable = CollectLineChains(list);
            foreach (List<PointF> pointFs in enumerable)
            {
                List<PointF> points = pointFs;
                IReadOnlyList<PointF> otherPointFs = LineToArcHelper.DouglasPeuckerReduction(points, accuracy);
                List<IDrawObject> drawObjects = [];
                int num = otherPointFs.Count - 1;
                for (int index = 0; index < num; index++)
                {
                    UnitPoint p = new(otherPointFs[index].X, otherPointFs[index].Y);
                    UnitPoint p2 = new(otherPointFs[index + 1].X, otherPointFs[index + 1].Y);
                    short num3 = 0;
                    for (int num4 = 0; num4 < points.Count; num4++)
                    {
                        PointF pointF = points[num4];
                        if (p.X == pointF.X && p.Y == pointF.Y)
                        {
                            num3 = 0;
                        }
                        num3++;
                        if (p2.X == pointF.X && p2.Y == pointF.Y)
                        {
                            break;
                        }
                    }
                    if (num3 == 2)
                    {
                        IDrawObject drawObject = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(p, p2));
                        drawObject.IsSelected = false;
                        drawObjects.Add(drawObject);
                    }
                }
                int num5 = 0;
                PointF pointF2 = default;
                List<IDrawObject> drawobjects = [];
                for (int num6 = 0; num6 < num; num6++)
                {
                    double num7 = 0.0;
                    for (int num8 = num5; num8 < points.Count; num8++)
                    {
                        if (!otherPointFs[num6 + 1].Equals(points[num8]))
                        {
                            double perpendicularDistance = LineToArcHelper.PerpendicularDistance(otherPointFs[num6], otherPointFs[num6 + 1], points[num8]);
                            if (perpendicularDistance > num7)
                            {
                                num7 = perpendicularDistance;
                                pointF2 = points[num8];
                            }
                            continue;
                        }
                        num5 = num8++;
                        if (num7 != 0.0)
                        {
                            IDrawObject shape = ShapeFactory.CreateShape(CommonEnums.EShape.Arc, new ArcParameter(new UnitPoint(otherPointFs[num6].X, otherPointFs[num6].Y), new UnitPoint(pointF2.X, pointF2.Y), new UnitPoint(otherPointFs[num6 + 1].X, otherPointFs[num6 + 1].Y)));
                            shape.IsSelected = false;
                            drawobjects.Add(shape);
                        }
                        break;
                    }
                }
                drawobjects.AddRange(drawObjects);
                CurrentCanvas.DataModel.AddObjects(CurrentCanvas.DataModel.ActiveLayer, drawobjects);
                drawobjects.ForEach(CurrentCanvas.DataModel.AddObjectToSelectedList);
                CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
            }
        }

    }
}
