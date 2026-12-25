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
            List<PointF> list2 = [];
            List<IDrawObject> list3 = list_0.FindAll(idrawObject_0 => idrawObject_0.ObjectType == CommonEnums.EShape.Line);
            CurrentCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            CurrentCanvas.DataModel.DeleteObjects(list3);
            List<IDrawObject> list4 = [];
            IDrawObject[] array = new IDrawObject[list3.Count];
            list3.CopyTo(array);
            List<IDrawObject> list5 = [.. array];
            if (list3.Count > 0)
            {
                while (list5.Count != 0)
                {
                    list4.Clear();
                    list4.Add(list5[0]);
                    UnitPoint unitPoint = list5[0].ShapeParam.Points[0];
                    UnitPoint unitPoint2 = list5[0].ShapeParam.Points[1];
                    list5.RemoveAt(0);
                    for (int num = 0; num <= list3.Count; num++)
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
                        list2.Add(new PointF(item2.ShapeParam.Points[0].X, item2.ShapeParam.Points[0].Y));
                        list2.Add(new PointF(item2.ShapeParam.Points[1].X, item2.ShapeParam.Points[1].Y));
                    }
                    list.Add([.. list2]);
                    list2.Clear();
                }
            }
            return list;
        }

        public void DrawArcFromLines(double double0)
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
                List<PointF> list2 = item2;
                IReadOnlyList<PointF> list3 = LineToArcHelper.DouglasPeuckerReduction(list2, double0);
                List<IDrawObject> list4 = [];
                int num = list3.Count - 1;
                for (int num2 = 0; num2 < num; num2++)
                {
                    UnitPoint p = new(list3[num2].X, list3[num2].Y);
                    UnitPoint p2 = new(list3[num2 + 1].X, list3[num2 + 1].Y);
                    short num3 = 0;
                    for (int num4 = 0; num4 < list2.Count; num4++)
                    {
                        PointF pointF = list2[num4];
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
                        list4.Add(drawObject);
                    }
                }
                int num5 = 0;
                PointF pointF2 = default;
                List<IDrawObject> list5 = [];
                for (int num6 = 0; num6 < num; num6++)
                {
                    double num7 = 0.0;
                    for (int num8 = num5; num8 < list2.Count; num8++)
                    {
                        if (!list3[num6 + 1].Equals(list2[num8]))
                        {
                            double num9 = LineToArcHelper.PerpendicularDistance(list3[num6], list3[num6 + 1], list2[num8]);
                            if (num9 > num7)
                            {
                                num7 = num9;
                                pointF2 = list2[num8];
                            }
                            continue;
                        }
                        num5 = num8++;
                        if (num7 != 0.0)
                        {
                            IDrawObject drawObject2 = ShapeFactory.CreateShape(CommonEnums.EShape.Arc, new ArcParameter(new UnitPoint(list3[num6].X, list3[num6].Y), new UnitPoint(pointF2.X, pointF2.Y), new UnitPoint(list3[num6 + 1].X, list3[num6 + 1].Y)));
                            drawObject2.IsSelected = false;
                            list5.Add(drawObject2);
                        }
                        break;
                    }
                }
                list5.AddRange(list4);
                CurrentCanvas.DataModel.AddObjects(CurrentCanvas.DataModel.ActiveLayer, list5);
                list5.ForEach(CurrentCanvas.DataModel.AddObjectToSelectedList);
                CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
            }
        }

    }
}
