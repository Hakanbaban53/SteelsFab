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
                Method0();
            }
        }

        public override bool CanExecute()
        {
            return CurrentCanvas != null && CurrentCanvas.DataModel.SelectedCount > 0;
        }

        private void Method0()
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

        private List<List<PointF>> Method_1(List<IDrawObject> list_0)
        {
            List<List<PointF>> list = [];
            List<PointF> pointFs = [];
            List<IDrawObject> all = list_0.FindAll(idrawObject_0 => idrawObject_0.ObjectType == CommonEnums.EShape.Line);
            CurrentCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            CurrentCanvas.DataModel.DeleteObjects(all);
            List<IDrawObject> list4 = [];
            IDrawObject[] array = new IDrawObject[all.Count];
            all.CopyTo(array);
            List<IDrawObject> list5 = [.. array];
            if (all.Count > 0)
            {
                while (list5.Count != 0)
                {
                    list4.Clear();
                    list4.Add(list5[0]);
                    UnitPoint unitPoint = list5[0].ShapeParam.Points[0];
                    UnitPoint unitPoint2 = list5[0].ShapeParam.Points[1];
                    list5.RemoveAt(0);
                    for (int num = 0; num <= all.Count; num++)
                    {
                        foreach (IDrawObject item in list5)
                        {
                            LineParameter lineParameter = (LineParameter)item.ShapeParam;
                            if (!(lineParameter.StartPoint == unitPoint2))
                            {
                                if (lineParameter.EndPoint == unitPoint)
                                {
                                    list4.Insert(0, item);
                                    unitPoint = lineParameter.StartPoint;
                                    _ = list5.Remove(item);
                                    break;
                                }
                                continue;
                            }
                            list4.Add(item);
                            unitPoint2 = lineParameter.EndPoint;
                            _ = list5.Remove(item);
                            break;
                        }
                    }
                    foreach (IDrawObject item2 in list4)
                    {
                        pointFs.Add(new PointF(item2.ShapeParam.Points[0].X, item2.ShapeParam.Points[0].Y));
                        pointFs.Add(new PointF(item2.ShapeParam.Points[1].X, item2.ShapeParam.Points[1].Y));
                    }
                    list.Add([.. pointFs]);
                    pointFs.Clear();
                }
            }
            return list;
        }

        public void DrawArcFromLines(double accuracy)
        {
            List<IDrawObject> list = [.. CurrentCanvas.DataModel.SelectedObjects.Where(idrawObject_0 => idrawObject_0.ObjectType == CommonEnums.EShape.Line)];
            IEnumerable<IDrawObject> source = CurrentCanvas.DataModel.SelectedObjects.Where(idrawObject_0 => idrawObject_0.ObjectType == CommonEnums.EShape.PolyLine);
            foreach (List<IDrawObject> item in from idrawObject_0 in source
                                               select PolyLineTool.GetLines(idrawObject_0.ShapeParam.Points) into list_0
                                               where list_0.Count > 0
                                               select list_0)
            {
                list.AddRange(item);
            }
            CurrentCanvas.DataModel.RemoveSelectedObjects();
            IEnumerable<List<PointF>> enumerable = Method_1(list);
            foreach (List<PointF> item2 in enumerable)
            {
                List<PointF> points = item2;
                IReadOnlyList<PointF> list3 = LineToArcHelper.DouglasPeuckerReduction(points, accuracy);
                List<IDrawObject> drawObjects = [];
                int num = list3.Count - 1;
                for (int num2 = 0; num2 < num; num2++)
                {
                    UnitPoint p = new(list3[num2].X, list3[num2].Y);
                    UnitPoint p2 = new(list3[num2 + 1].X, list3[num2 + 1].Y);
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
                        if (!list3[num6 + 1].Equals(points[num8]))
                        {
                            double perpendicularDistance = LineToArcHelper.PerpendicularDistance(list3[num6], list3[num6 + 1], points[num8]);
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
                            IDrawObject shape = ShapeFactory.CreateShape(CommonEnums.EShape.Arc, new ArcParameter(new UnitPoint(list3[num6].X, list3[num6].Y), new UnitPoint(pointF2.X, pointF2.Y), new UnitPoint(list3[num6 + 1].X, list3[num6 + 1].Y)));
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
