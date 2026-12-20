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
        List<IDrawObject> list = new();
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
        if (idrawObject_0 == null || idrawObject_0.IsDxfHatch)
        {
            return false;
        }
        switch (idrawObject_0.ObjectType)
        {
            default:
                return false;
            case CommonEnums.eShape.Line:
            case CommonEnums.eShape.Arc:
            case CommonEnums.eShape.PolyLine:
            case CommonEnums.eShape.Arc2:
            case CommonEnums.eShape.Arc3:
            case CommonEnums.eShape.Curve:
            case CommonEnums.eShape.Spline:
            case CommonEnums.eShape.JoinTool:
                return true;
        }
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
            List<List<IDrawObject>> list2 = ShapeHelper.ArrangeShapesInContinuousOrder(list[i].ToList(), num, bool_0: true);
            if (list2.IsNullOrEmpty())
            {
                continue;
            }
            list2.RemoveAll((List<IDrawObject> ienumerable_) => ienumerable_.IsNullOrEmpty());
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
        List<List<IDrawObject>> list = new();
        for (int i = 0; i < list_0.Count; i++)
        {
            IDrawObject drawObject = list_0[i];
            if (drawObject == null)
            {
                continue;
            }
            List<IDrawObject> list2 = new();
            list2.Add(drawObject);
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
                    list_0.Remove(list2);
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
                    list_0.Remove(list4);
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
        List<IDrawObject> list = new();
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
        List<JoinTool> list = new();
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
