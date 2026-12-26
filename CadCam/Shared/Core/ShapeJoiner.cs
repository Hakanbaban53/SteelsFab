using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Collections.Generic;
using System.Linq;

internal class ShapeJoiner
{
    internal static List<JoinTool>? Join(List<IDrawObject> drawObjects)
    {
        return CreateJoins(GroupConnectedShapes(drawObjects));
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
            if (IsJoinable(drawObject))
            {
                list.Add(drawObject);
            }
        }
        return list;
    }

    private static bool IsJoinable(IDrawObject drawObject)
    {
        return drawObject != null && !drawObject.IsDxfHatch && drawObject.ObjectType is CommonEnums.EShape.Line or CommonEnums.EShape.Arc or CommonEnums.EShape.PolyLine
            or CommonEnums.EShape.Arc2 or CommonEnums.EShape.Arc3 or CommonEnums.EShape.Curve or CommonEnums.EShape.Spline or CommonEnums.EShape.JoinTool;
    }

    private static List<List<IDrawObject>>? GroupConnectedShapes(List<IDrawObject> drawObjects)
    {
        if (drawObjects.IsNullOrEmpty())
        {
            return null;
        }
        drawObjects = ExplodeJoins(drawObjects);
        double tolerance = 0.1;
        List<List<IDrawObject>> groups = GroupNeighbours(tolerance, drawObjects);
        if (groups.IsNullOrEmpty())
        {
            return groups;
        }
        groups = MergeTouchingGroups(tolerance, groups);
        if (groups.IsNullOrEmpty())
        {
            return null;
        }
        for (int i = 0; i < groups.Count; i++)
        {
            if (groups[i].IsNullOrEmpty())
            {
                continue;
            }
            List<List<IDrawObject>> ordered = ShapeHelper.ArrangeShapesInContinuousOrder([.. groups[i]], tolerance, bool0: true);
            if (ordered.IsNullOrEmpty())
            {
                continue;
            }
            _ = ordered.RemoveAll(group => group.IsNullOrEmpty());
            if (!ordered.IsNullOrEmpty())
            {
                groups.RemoveAt(i);
                if (i < groups.Count)
                {
                    groups.InsertRange(i, ordered);
                }
                else
                {
                    groups.AddRange(ordered);
                }
            }
        }
        return groups;
    }

    private static List<List<IDrawObject>> GroupNeighbours(double tolerance, List<IDrawObject> drawObjects)
    {
        List<List<IDrawObject>> groups = [];
        for (int i = 0; i < drawObjects.Count; i++)
        {
            IDrawObject seed = drawObjects[i];
            if (seed == null)
            {
                continue;
            }
            List<IDrawObject> group = [seed];
            drawObjects.RemoveAt(i);
            for (int j = 0; j < drawObjects.Count; j++)
            {
                IDrawObject candidate = drawObjects[j];
                if (candidate != null && ShapeHelper.IsObjectsConnected(seed, candidate, tolerance))
                {
                    group.Add(candidate);
                    drawObjects.RemoveAt(j);
                    j--;
                }
            }
            i -= group.Count;
            if (i < 0)
            {
                i = -1;
            }
            groups.Add(group);
        }
        return groups;
    }

    private static List<List<IDrawObject>> MergeTouchingGroups(double tolerance, List<List<IDrawObject>> groups)
    {
        bool connected;
        for (int i = 0; i < groups.Count; i++)
        {
            int nextIndex = ShapeHelper.GetNextIndex(i, groups.Count);
            if (i != nextIndex)
            {
                List<IDrawObject> current = groups[i];
                List<IDrawObject> next = groups[nextIndex];
                IDrawObject? end = current.LastOrDefault();
                IDrawObject? other = next.FirstOrDefault();
                if (!(connected = ShapeHelper.IsObjectsConnected(end, other, tolerance)))
                {
                    end = current.LastOrDefault();
                    other = next.LastOrDefault();
                    connected = ShapeHelper.IsObjectsConnected(end, other, tolerance);
                }
                if (!connected)
                {
                    end = current.FirstOrDefault();
                    other = next.LastOrDefault();
                    connected = ShapeHelper.IsObjectsConnected(end, other, tolerance);
                }
                if (!connected)
                {
                    end = current.FirstOrDefault();
                    other = next.FirstOrDefault();
                    connected = ShapeHelper.IsObjectsConnected(end, other, tolerance);
                }
                if (connected)
                {
                    i = -1;
                    current.AddRange(next);
                    _ = groups.Remove(next);
                }
            }
        }
        if (groups.Count > 1)
        {
            connected = false;
            for (int j = 0; j < groups.Count; j++)
            {
                int nextIndex = ShapeHelper.GetNextIndex(j, groups.Count);
                if (j == nextIndex)
                {
                    continue;
                }
                List<IDrawObject> current = groups[j];
                List<IDrawObject> next = groups[nextIndex];
                for (int k = 0; k < current.Count; k++)
                {
                    for (int l = 0; l < next.Count; l++)
                    {
                        if (connected = ShapeHelper.IsObjectsConnected(current[k], next[l], tolerance))
                        {
                            break;
                        }
                    }
                    if (connected)
                    {
                        break;
                    }
                }
                if (connected)
                {
                    j = -1;
                    connected = false;
                    current.AddRange(next);
                    _ = groups.Remove(next);
                }
            }
        }
        return groups;
    }

    private static List<IDrawObject> ExplodeJoins(List<IDrawObject> drawObjects)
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

    private static List<JoinTool>? CreateJoins(List<List<IDrawObject>>? groups)
    {
        if (groups.IsNullOrEmpty())
        {
            return null;
        }
        List<JoinTool> joins = [];
        for (int i = 0; i < groups.Count; i++)
        {
            List<IDrawObject> group = groups[i];
            if (!group.IsNullOrEmpty())
            {
                JoinTool? joinTool = JoinTool.CreateJoinToolFromShapes(group);
                if (joinTool != null)
                {
                    joins.Add(joinTool);
                }
            }
        }
        return joins;
    }

}
