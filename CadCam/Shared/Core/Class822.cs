using System.Collections.Generic;
using System.Linq;
using SteelsCAM.CadCam;
using SteelsCAM.CadCam.ShapeHelpers;

internal class Class822
{
    internal static List<JoinTool> Join(List<IDrawObject> list_0)
    {
        return smethod_6(smethod_2(list_0));
    }

    internal static List<IDrawObject> smethod_0(List<IDrawObject> list_0)
    {
        if (list_0.IsNullOrEmpty())
        {
            return list_0;
        }
        List<IDrawObject> list = [];
        for (int i = 0; i < list_0.Count; i++)
        {
            IDrawObject drawObject = list_0[i];
            if (smethod_1(drawObject))
            {
                list.Add(drawObject);
            }
        }
        return list;
    }

    private static bool smethod_1(IDrawObject idrawObject_0)
    {
        return idrawObject_0 != null && !idrawObject_0.IsDxfHatch && idrawObject_0.ObjectType switch
            {
                CommonEnums.eShape.Line or CommonEnums.eShape.Arc or CommonEnums.eShape.PolyLine or CommonEnums.eShape.Arc2 or CommonEnums.eShape.Arc3 or CommonEnums.eShape.Curve or CommonEnums.eShape.Spline or CommonEnums.eShape.JoinTool => true,
                CommonEnums.eShape.Circle => throw new System.NotImplementedException(),
                CommonEnums.eShape.Rectangle => throw new System.NotImplementedException(),
                CommonEnums.eShape.Ellipse => throw new System.NotImplementedException(),
                CommonEnums.eShape.Polygon => throw new System.NotImplementedException(),
                CommonEnums.eShape.Text => throw new System.NotImplementedException(),
                CommonEnums.eShape.ClosedShape => throw new System.NotImplementedException(),
                CommonEnums.eShape.LeadInLeadOut => throw new System.NotImplementedException(),
                CommonEnums.eShape.CAMShape => throw new System.NotImplementedException(),
                CommonEnums.eShape.CuttingTool => throw new System.NotImplementedException(),
                CommonEnums.eShape.BezierCurve => throw new System.NotImplementedException(),
                CommonEnums.eShape.PolyBezierCurve => throw new System.NotImplementedException(),
                CommonEnums.eShape.Remnant => throw new System.NotImplementedException(),
                CommonEnums.eShape.Dimension => throw new System.NotImplementedException(),
                CommonEnums.eShape.Insert => throw new System.NotImplementedException(),
                CommonEnums.eShape.MText => throw new System.NotImplementedException(),
                CommonEnums.eShape.RectangleUsingHeightWidth => throw new System.NotImplementedException(),
                CommonEnums.eShape.RectangleUsingStartPointEndPoint => throw new System.NotImplementedException(),
                CommonEnums.eShape.LineUsingInputDialog => throw new System.NotImplementedException(),
                CommonEnums.eShape.CircleUsingInputDialog => throw new System.NotImplementedException(),
                CommonEnums.eShape.PolygonUsingInputDialog => throw new System.NotImplementedException(),
                CommonEnums.eShape.EllipseUsingInputDialog => throw new System.NotImplementedException(),
                CommonEnums.eShape.ErrorTool => throw new System.NotImplementedException(),
                CommonEnums.eShape.Point => throw new System.NotImplementedException(),
                CommonEnums.eShape.Oval => throw new System.NotImplementedException(),
                CommonEnums.eShape.RadiusSlot => throw new System.NotImplementedException(),
                CommonEnums.eShape.CommonCutGuide => throw new System.NotImplementedException(),
                CommonEnums.eShape.CommonCutLeadGuide => throw new System.NotImplementedException(),
                CommonEnums.eShape.CommonCutLeadDirectionGuide => throw new System.NotImplementedException(),
                CommonEnums.eShape.Square => throw new System.NotImplementedException(),
                CommonEnums.eShape.EquilateralTriangle => throw new System.NotImplementedException(),
                CommonEnums.eShape.Triangle => throw new System.NotImplementedException(),
                CommonEnums.eShape.IrregularShape => throw new System.NotImplementedException(),
                CommonEnums.eShape.Image => throw new System.NotImplementedException(),
                CommonEnums.eShape.TextMark => throw new System.NotImplementedException(),
                _ => false,
            };
    }

    private static List<List<IDrawObject>> smethod_2(List<IDrawObject> list_0)
    {
        if (list_0.IsNullOrEmpty())
        {
            return null;
        }
        list_0 = smethod_5(list_0);
        double num = 0.1;
        List<List<IDrawObject>> list = smethod_3(num, list_0);
        if (list.IsNullOrEmpty())
        {
            return list;
        }
        list = smethod_4(num, list);
        if (list.IsNullOrEmpty())
        {
            return null;
        }
        for (int i = 0; i < list.Count; i++)
        {
            if (list[i].IsNullOrEmpty())
            {
                continue;
            }
            List<List<IDrawObject>> list2 = ShapeHelper.ArrangeShapesInContinuousOrder([.. list[i]], num, bool0: true);
            if (list2.IsNullOrEmpty())
            {
                continue;
            }
            _ = list2.RemoveAll(ienumerable_ => ienumerable_.IsNullOrEmpty());
            if (!list2.IsNullOrEmpty())
            {
                list.RemoveAt(i);
                if (i < list.Count)
                {
                    list.InsertRange(i, list2);
                }
                else
                {
                    list.AddRange(list2);
                }
            }
        }
        return list;
    }

    private static List<List<IDrawObject>> smethod_3(double double_0, List<IDrawObject> list_0)
    {
        List<List<IDrawObject>> list = [];
        for (int i = 0; i < list_0.Count; i++)
        {
            IDrawObject drawObject = list_0[i];
            if (drawObject == null)
            {
                continue;
            }
            List<IDrawObject> list2 = [drawObject];
            list_0.RemoveAt(i);
            for (int j = 0; j < list_0.Count; j++)
            {
                IDrawObject drawObject2 = list_0[j];
                if (drawObject2 != null && ShapeHelper.IsObjectsConnected(drawObject, drawObject2, double_0))
                {
                    list2.Add(drawObject2);
                    list_0.RemoveAt(j);
                    j--;
                }
            }
            i -= list2.Count;
            if (i < 0)
            {
                i = -1;
            }
            list.Add(list2);
        }
        return list;
    }

    private static List<List<IDrawObject>> smethod_4(double double_0, List<List<IDrawObject>> list_0)
    {
        bool flag;
        for (int i = 0; i < list_0.Count; i++)
        {
            int nextIndex = ShapeHelper.GetNextIndex(i, list_0.Count);
            if (i != nextIndex)
            {
                List<IDrawObject> list = list_0[i];
                List<IDrawObject> list2 = list_0[nextIndex];
                IDrawObject idrawObject_ = list.LastOrDefault();
                IDrawObject idrawObject_2 = list2.FirstOrDefault();
                if (!(flag = ShapeHelper.IsObjectsConnected(idrawObject_, idrawObject_2, double_0)))
                {
                    idrawObject_ = list.LastOrDefault();
                    idrawObject_2 = list2.LastOrDefault();
                    flag = ShapeHelper.IsObjectsConnected(idrawObject_, idrawObject_2, double_0);
                }
                if (!flag)
                {
                    idrawObject_ = list.FirstOrDefault();
                    idrawObject_2 = list2.LastOrDefault();
                    flag = ShapeHelper.IsObjectsConnected(idrawObject_, idrawObject_2, double_0);
                }
                if (!flag)
                {
                    idrawObject_ = list.FirstOrDefault();
                    idrawObject_2 = list2.FirstOrDefault();
                    flag = ShapeHelper.IsObjectsConnected(idrawObject_, idrawObject_2, double_0);
                }
                if (flag)
                {
                    i = -1;
                    list.AddRange(list2);
                    _ = list_0.Remove(list2);
                }
            }
        }
        if (list_0.Count > 1)
        {
            flag = false;
            for (int j = 0; j < list_0.Count; j++)
            {
                int nextIndex2 = ShapeHelper.GetNextIndex(j, list_0.Count);
                if (j == nextIndex2)
                {
                    continue;
                }
                List<IDrawObject> list3 = list_0[j];
                List<IDrawObject> list4 = list_0[nextIndex2];
                for (int k = 0; k < list3.Count; k++)
                {
                    for (int l = 0; l < list4.Count; l++)
                    {
                        if (flag = ShapeHelper.IsObjectsConnected(list3[k], list4[l], double_0))
                        {
                            break;
                        }
                    }
                    if (flag)
                    {
                        break;
                    }
                }
                if (flag)
                {
                    j = -1;
                    flag = false;
                    list3.AddRange(list4);
                    _ = list_0.Remove(list4);
                }
            }
        }
        return list_0;
    }

    private static List<IDrawObject> smethod_5(List<IDrawObject> list_0)
    {
        if (list_0.IsNullOrEmpty())
        {
            return list_0;
        }
        List<IDrawObject> list = [];
        for (int i = 0; i < list_0.Count; i++)
        {
            IDrawObject drawObject = list_0[i];
            if (drawObject != null)
            {
                if (drawObject is JoinTool)
                {
                    JointToolParameter jointToolParameter = drawObject.ShapeParam as JointToolParameter;
                    list.AddRange(jointToolParameter.DrawingObjects);
                }
                else
                {
                    list.Add(drawObject);
                }
            }
        }
        return list;
    }

    private static List<JoinTool> smethod_6(List<List<IDrawObject>> list_0)
    {
        if (list_0.IsNullOrEmpty())
        {
            return null;
        }
        List<JoinTool> list = [];
        for (int i = 0; i < list_0.Count; i++)
        {
            List<IDrawObject> list2 = list_0[i];
            if (!list2.IsNullOrEmpty())
            {
                JoinTool joinTool = JoinTool.CreateJoinToolFromShapes(list2);
                if (joinTool != null)
                {
                    list.Add(joinTool);
                }
            }
        }
        return list;
    }

}
