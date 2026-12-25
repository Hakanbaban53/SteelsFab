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

    private static List<List<IDrawObject>>? Smethod2(List<IDrawObject> drawObjects)
    {
        if (drawObjects.IsNullOrEmpty())
        {
            return null;
        }
        drawObjects = Smethod5(drawObjects);
        double num = 0.1;
        List<List<IDrawObject>> list = Smethod3(num, drawObjects);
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
            List<List<IDrawObject>> otherDrawObjects = ShapeHelper.ArrangeShapesInContinuousOrder([.. list[i]], num, bool0: true);
            if (otherDrawObjects.IsNullOrEmpty())
            {
                continue;
            }
            _ = otherDrawObjects.RemoveAll(ienumerable_ => ienumerable_.IsNullOrEmpty());
            if (!otherDrawObjects.IsNullOrEmpty())
            {
                list.RemoveAt(i);
                if (i < list.Count)
                {
                    list.InsertRange(i, otherDrawObjects);
                }
                else
                {
                    list.AddRange(otherDrawObjects);
                }
            }
        }
        return list;
    }

    private static List<List<IDrawObject>> Smethod3(double num, List<IDrawObject> drawObjects)
    {
        List<List<IDrawObject>> list = [];
        for (int i = 0; i < drawObjects.Count; i++)
        {
            IDrawObject drawObject = drawObjects[i];
            if (drawObject == null)
            {
                continue;
            }
            List<IDrawObject> otherDrawObjects = [drawObject];
            drawObjects.RemoveAt(i);
            for (int j = 0; j < drawObjects.Count; j++)
            {
                IDrawObject secondDrawObject = drawObjects[j];
                if (secondDrawObject != null && ShapeHelper.IsObjectsConnected(drawObject, secondDrawObject, num))
                {
                    otherDrawObjects.Add(secondDrawObject);
                    drawObjects.RemoveAt(j);
                    j--;
                }
            }
            i -= otherDrawObjects.Count;
            if (i < 0)
            {
                i = -1;
            }
            list.Add(otherDrawObjects);
        }
        return list;
    }

    private static List<List<IDrawObject>> Smethod4(double num, List<List<IDrawObject>> drawObjects)
    {
        bool flag;
        for (int i = 0; i < drawObjects.Count; i++)
        {
            int nextIndex = ShapeHelper.GetNextIndex(i, drawObjects.Count);
            if (i != nextIndex)
            {
                List<IDrawObject> list = drawObjects[i];
                List<IDrawObject> otherDrawObjects = drawObjects[nextIndex];
                IDrawObject? idrawObject_ = list.LastOrDefault();
                IDrawObject? drawObject = otherDrawObjects.FirstOrDefault();
                if (!(flag = ShapeHelper.IsObjectsConnected(idrawObject_, drawObject, num)))
                {
                    idrawObject_ = list.LastOrDefault();
                    drawObject = otherDrawObjects.LastOrDefault();
                    flag = ShapeHelper.IsObjectsConnected(idrawObject_, drawObject, num);
                }
                if (!flag)
                {
                    idrawObject_ = list.FirstOrDefault();
                    drawObject = otherDrawObjects.LastOrDefault();
                    flag = ShapeHelper.IsObjectsConnected(idrawObject_, drawObject, num);
                }
                if (!flag)
                {
                    idrawObject_ = list.FirstOrDefault();
                    drawObject = otherDrawObjects.FirstOrDefault();
                    flag = ShapeHelper.IsObjectsConnected(idrawObject_, drawObject, num);
                }
                if (flag)
                {
                    i = -1;
                    list.AddRange(otherDrawObjects);
                    _ = drawObjects.Remove(otherDrawObjects);
                }
            }
        }
        if (drawObjects.Count > 1)
        {
            flag = false;
            for (int j = 0; j < drawObjects.Count; j++)
            {
                int nextIndex2 = ShapeHelper.GetNextIndex(j, drawObjects.Count);
                if (j == nextIndex2)
                {
                    continue;
                }
                List<IDrawObject> thirdDrawObjects = drawObjects[j];
                List<IDrawObject> fourthDrawObjects = drawObjects[nextIndex2];
                for (int k = 0; k < thirdDrawObjects.Count; k++)
                {
                    for (int l = 0; l < fourthDrawObjects.Count; l++)
                    {
                        if (flag = ShapeHelper.IsObjectsConnected(thirdDrawObjects[k], fourthDrawObjects[l], num))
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
                    thirdDrawObjects.AddRange(fourthDrawObjects);
                    _ = drawObjects.Remove(fourthDrawObjects);
                }
            }
        }
        return drawObjects;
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

    private static List<JoinTool>? Smethod6(List<List<IDrawObject>>? drawObjects)
    {
        if (drawObjects.IsNullOrEmpty())
        {
            return null;
        }
        List<JoinTool> list = [];
        for (int i = 0; i < drawObjects.Count; i++)
        {
            List<IDrawObject> otherDrawObjects = drawObjects[i];
            if (!otherDrawObjects.IsNullOrEmpty())
            {
                JoinTool? joinTool = JoinTool.CreateJoinToolFromShapes(otherDrawObjects);
                if (joinTool != null)
                {
                    list.Add(joinTool);
                }
            }
        }
        return list;
    }

}
