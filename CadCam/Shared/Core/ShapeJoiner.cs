using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Collections.Generic;
using System.Linq;

internal class ShapeJoiner
{
    internal static List<JoinTool>? Join(List<IDrawObject> drawObjects)
    {
        return Smethod6(Smethod2(drawObjects));
    }

    internal static List<IDrawObject> FilterJoinableShapes(List<IDrawObject> drawObjects)
    {
        if (drawObjects.IsNullOrEmpty())
        {
            return drawObjects;
        }
        List<IDrawObject> list = [];
        for (int i = 0; i < drawObjects.Count; i++)
        {
            IDrawObject drawObject = drawObjects[i];
            if (Smethod1(drawObject))
            {
                list.Add(drawObject);
            }
        }
        return list;
    }

    private static bool Smethod1(IDrawObject drawObject)
    {
        return drawObject != null && !drawObject.IsDxfHatch && drawObject.ObjectType switch
        {
            CommonEnums.EShape.Line or CommonEnums.EShape.Arc or CommonEnums.EShape.PolyLine or CommonEnums.EShape.Arc2 or CommonEnums.EShape.Arc3 or CommonEnums.EShape.Curve or CommonEnums.EShape.Spline or CommonEnums.EShape.JoinTool => true,
            CommonEnums.EShape.Circle => throw new System.NotImplementedException(),
            CommonEnums.EShape.Rectangle => throw new System.NotImplementedException(),
            CommonEnums.EShape.Ellipse => throw new System.NotImplementedException(),
            CommonEnums.EShape.Polygon => throw new System.NotImplementedException(),
            CommonEnums.EShape.Text => throw new System.NotImplementedException(),
            CommonEnums.EShape.ClosedShape => throw new System.NotImplementedException(),
            CommonEnums.EShape.LeadInLeadOut => throw new System.NotImplementedException(),
            CommonEnums.EShape.CAMShape => throw new System.NotImplementedException(),
            CommonEnums.EShape.CuttingTool => throw new System.NotImplementedException(),
            CommonEnums.EShape.BezierCurve => throw new System.NotImplementedException(),
            CommonEnums.EShape.PolyBezierCurve => throw new System.NotImplementedException(),
            CommonEnums.EShape.Remnant => throw new System.NotImplementedException(),
            CommonEnums.EShape.Dimension => throw new System.NotImplementedException(),
            CommonEnums.EShape.Insert => throw new System.NotImplementedException(),
            CommonEnums.EShape.MText => throw new System.NotImplementedException(),
            CommonEnums.EShape.RectangleUsingHeightWidth => throw new System.NotImplementedException(),
            CommonEnums.EShape.RectangleUsingStartPointEndPoint => throw new System.NotImplementedException(),
            CommonEnums.EShape.LineUsingInputDialog => throw new System.NotImplementedException(),
            CommonEnums.EShape.CircleUsingInputDialog => throw new System.NotImplementedException(),
            CommonEnums.EShape.PolygonUsingInputDialog => throw new System.NotImplementedException(),
            CommonEnums.EShape.EllipseUsingInputDialog => throw new System.NotImplementedException(),
            CommonEnums.EShape.ErrorTool => throw new System.NotImplementedException(),
            CommonEnums.EShape.Point => throw new System.NotImplementedException(),
            CommonEnums.EShape.Oval => throw new System.NotImplementedException(),
            CommonEnums.EShape.RadiusSlot => throw new System.NotImplementedException(),
            CommonEnums.EShape.CommonCutGuide => throw new System.NotImplementedException(),
            CommonEnums.EShape.CommonCutLeadGuide => throw new System.NotImplementedException(),
            CommonEnums.EShape.CommonCutLeadDirectionGuide => throw new System.NotImplementedException(),
            CommonEnums.EShape.Square => throw new System.NotImplementedException(),
            CommonEnums.EShape.EquilateralTriangle => throw new System.NotImplementedException(),
            CommonEnums.EShape.Triangle => throw new System.NotImplementedException(),
            CommonEnums.EShape.IrregularShape => throw new System.NotImplementedException(),
            CommonEnums.EShape.Image => throw new System.NotImplementedException(),
            CommonEnums.EShape.TextMark => throw new System.NotImplementedException(),
            _ => false,
        };
    }

    private static List<List<IDrawObject>>? Smethod2(List<IDrawObject> list_0)
    {
        if (list_0.IsNullOrEmpty())
        {
            return null;
        }
        list_0 = Smethod5(list_0);
        double num = 0.1;
        List<List<IDrawObject>> list = Smethod3(num, list_0);
        if (list.IsNullOrEmpty())
        {
            return list;
        }
        list = Smethod4(num, list);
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

    private static List<List<IDrawObject>> Smethod3(double double_0, List<IDrawObject> list_0)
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

    private static List<List<IDrawObject>> Smethod4(double double_0, List<List<IDrawObject>> list_0)
    {
        bool flag;
        for (int i = 0; i < list_0.Count; i++)
        {
            int nextIndex = ShapeHelper.GetNextIndex(i, list_0.Count);
            if (i != nextIndex)
            {
                List<IDrawObject> list = list_0[i];
                List<IDrawObject> list2 = list_0[nextIndex];
                IDrawObject? idrawObject_ = list.LastOrDefault();
                IDrawObject? drawObject = list2.FirstOrDefault();
                if (!(flag = ShapeHelper.IsObjectsConnected(idrawObject_, drawObject, double_0)))
                {
                    idrawObject_ = list.LastOrDefault();
                    drawObject = list2.LastOrDefault();
                    flag = ShapeHelper.IsObjectsConnected(idrawObject_, drawObject, double_0);
                }
                if (!flag)
                {
                    idrawObject_ = list.FirstOrDefault();
                    drawObject = list2.LastOrDefault();
                    flag = ShapeHelper.IsObjectsConnected(idrawObject_, drawObject, double_0);
                }
                if (!flag)
                {
                    idrawObject_ = list.FirstOrDefault();
                    drawObject = list2.FirstOrDefault();
                    flag = ShapeHelper.IsObjectsConnected(idrawObject_, drawObject, double_0);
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

    private static List<IDrawObject> Smethod5(List<IDrawObject> drawObjects)
    {
        if (drawObjects.IsNullOrEmpty())
        {
            return drawObjects;
        }
        List<IDrawObject> list = [];
        for (int i = 0; i < drawObjects.Count; i++)
        {
            IDrawObject drawObject = drawObjects[i];
            if (drawObject != null)
            {
                if (drawObject is JoinTool joinTool)
                {
                    list.AddRange(joinTool.JointToolParameter.DrawingObjects);
                }
                else
                {
                    list.Add(drawObject);
                }
            }
        }
        return list;
    }

    private static List<JoinTool>? Smethod6(List<List<IDrawObject>>? list_0)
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
                JoinTool? joinTool = JoinTool.CreateJoinToolFromShapes(list2);
                if (joinTool != null)
                {
                    list.Add(joinTool);
                }
            }
        }
        return list;
    }

}
