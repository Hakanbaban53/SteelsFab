using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.CAM.Toolpaths;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Diagnostics;
using System;
using System.Collections.Generic;
using System.Linq;
using SteelsFab.CadCam.CAM.Lead;

namespace SteelsFab.CadCam.CAM.Commands
{
    internal static class MicroJointHelper
    {

        private const double tolerance = 0.01;

        public static bool IsValidObjectToGenerateMicroJoint(IDrawObject drawObject)
        {
            ArgumentNullException.ThrowIfNull(drawObject);
            return drawObject.OperationMode.Mode is CommonEnums.EOperationMode.Cutting or CommonEnums.EOperationMode.CommonCutConsider or CommonEnums.EOperationMode.CommoncutIgnore;
        }

        public static bool IsPointsConnected(UnitPoint firstUnitPoint, UnitPoint secondUnitPoint)
        {
            return IsPointsConnected(firstUnitPoint, secondUnitPoint, tolerance);
        }

        public static bool IsPointsConnected(UnitPoint firstUnitPoint, UnitPoint secondUnitPoint, double tolerance)
        {
            return firstUnitPoint.IsConnected(secondUnitPoint, tolerance);
        }

        public static bool IsParallelLines(LineTool firstLine, LineTool secondLine, double tolerance)
        {
            ArgumentNullException.ThrowIfNull(firstLine);
            double double_2 = LineHelper.LineAngle(firstLine.LineParam.StartPoint, firstLine.LineParam.EndPoint);
            ArgumentNullException.ThrowIfNull(secondLine);
            double double_3 = LineHelper.LineAngle(secondLine.LineParam.StartPoint, secondLine.LineParam.EndPoint);
            if (firstLine.LineParam.StartPoint.IsConnected(secondLine.LineParam.StartPoint, tolerance) || firstLine.LineParam.EndPoint.IsConnected(secondLine.LineParam.EndPoint, tolerance))
            {
                double_3 = LineHelper.LineAngle(secondLine.LineParam.EndPoint, secondLine.LineParam.StartPoint);
            }
            return double_2.EqualsInPrecision(double_3, tolerance);
        }

        public static bool IsSimilarArcs(ArcTool first, ArcTool second, double tolerance)
        {
            ArgumentNullException.ThrowIfNull(first);
            ArgumentNullException.ThrowIfNull(second);
            return first.ArcParam.CenterPoint.IsConnected(second.ArcParam.CenterPoint, tolerance) && first.ArcParam.Radius.EqualsInPrecision(second.ArcParam.Radius, tolerance);
        }

        public static List<IDrawObject> DeleteMicroJoints(List<IDrawObject> drawObjects, bool isOuterShape, int index = -1)
        {
            ArgumentNullException.ThrowIfNull(drawObjects);
            int startIndex = (index != -1) ? index : drawObjects.FindIndex(LeadHelper.HasMicroJoint);
            index = startIndex;
            int previousIndex = -1;
            FindFirstMicroJointIndex(ref startIndex, ref previousIndex, drawObjects, isOuterShape);
            if (startIndex != -1 && previousIndex != -1)
            {
                IDrawObject joint = drawObjects[startIndex];
                IDrawObject previous = drawObjects[previousIndex];
                bool sameType = previous.ObjectType == joint.ObjectType;
                List<IDrawObject> merged = [];
                switch (sameType)
                {
                    case false:
                        joint.OperationMode.Mode = CommonEnums.EOperationMode.Cutting;
                        break;
                    case true:
                        if (previous.ObjectType == CommonEnums.EShape.Line)
                        {
                            LineTool previousLine = previous as LineTool ?? throw new UnreachableException("drawObject2 has no value.");
                            LineTool line = joint as LineTool ?? throw new UnreachableException("joint has no value.");
                            merged = MergeSplitLines(previousLine, line);
                        }
                        else if (previous.ObjectType == CommonEnums.EShape.Arc)
                        {
                            ArcTool previousArc = (ArcTool)previous;
                            ArcTool arc = joint as ArcTool ?? throw new UnreachableException("joint has no value.");
                            merged = MergeSplitArcs(previousArc, arc);
                            if (previousArc.ArcParam.StartAngle.EqualsInPrecision(previousArc.ArcParam.EndAngle, 0.1))
                            {
                                IDrawObject shape = ShapeFactory.CreateShape(CommonEnums.EShape.Circle, new CircleParameter(previousArc.ArcParam.CenterPoint, previousArc.ArcParam.Radius));
                                shape.ShapeParam.CutEdgeNotCutEdgeInfo = previousArc.ShapeParam.CutEdgeNotCutEdgeInfo.Clone();
                                drawObjects[previousIndex] = shape;
                            }
                        }
                        break;
                }
                {
                    foreach (IDrawObject item in merged)
                    {
                        _ = drawObjects.Remove(item);
                    }
                    return drawObjects;
                }
            }
            return drawObjects;
        }

        private static List<IDrawObject> MergeSplitLines(LineTool firstLine, LineTool secondLine)
        {
            List<IDrawObject> removed = [];
            if (IsParallelLines(firstLine, secondLine, tolerance))
            {
                if (IsPointsConnected(firstLine.LineParam.EndPoint, secondLine.LineParam.StartPoint))
                {
                    if (CanMerge(firstLine) && CutEdgeNotCutEdgeHelper.HaveSameMode(firstLine, secondLine))
                    {
                        firstLine.LineParam.EndPoint = secondLine.LineParam.EndPoint;
                        removed.Add(secondLine);
                    }
                    else
                    {
                        secondLine.OperationMode.Mode = secondLine.OperationMode.PreviousMode;
                    }
                }
                else if (IsPointsConnected(firstLine.LineParam.StartPoint, secondLine.LineParam.EndPoint))
                {
                    if (CanMerge(firstLine) && CutEdgeNotCutEdgeHelper.HaveSameMode(firstLine, secondLine))
                    {
                        firstLine.LineParam.StartPoint = secondLine.LineParam.StartPoint;
                        removed.Add(secondLine);
                    }
                    else
                    {
                        secondLine.OperationMode.Mode = secondLine.OperationMode.PreviousMode;
                    }
                }
                else if (IsPointsConnected(firstLine.LineParam.StartPoint, secondLine.LineParam.StartPoint))
                {
                    if (CanMerge(firstLine) && CutEdgeNotCutEdgeHelper.HaveSameMode(firstLine, secondLine))
                    {
                        LineTool line = LineTool.GetLine(new LineParameter(secondLine.LineParam.EndPoint, secondLine.LineParam.StartPoint));
                        firstLine.LineParam.StartPoint = line.LineParam.StartPoint;
                        removed.Add(secondLine);
                    }
                    else
                    {
                        secondLine.OperationMode.Mode = secondLine.OperationMode.PreviousMode;
                    }
                }
                else if (IsPointsConnected(firstLine.LineParam.EndPoint, secondLine.LineParam.EndPoint))
                {
                    if (CanMerge(firstLine) && CutEdgeNotCutEdgeHelper.HaveSameMode(firstLine, secondLine))
                    {
                        LineTool line2 = LineTool.GetLine(new LineParameter(secondLine.LineParam.EndPoint, secondLine.LineParam.StartPoint));
                        firstLine.LineParam.EndPoint = line2.LineParam.EndPoint;
                        removed.Add(secondLine);
                    }
                    else
                    {
                        secondLine.OperationMode.Mode = secondLine.OperationMode.PreviousMode;
                    }
                }
            }
            else
            {
                secondLine.OperationMode.Mode = secondLine.OperationMode.PreviousMode;
            }
            return removed;
        }

        private static List<IDrawObject> MergeSplitArcs(ArcTool firstArc, ArcTool secondArc)
        {
            List<IDrawObject> removed = [];
            if (IsSimilarArcs(firstArc, secondArc, tolerance))
            {
                if (IsPointsConnected(firstArc.ArcParam.EndPoint, secondArc.ArcParam.StartPoint))
                {
                    if (CanMerge(firstArc) && CutEdgeNotCutEdgeHelper.HaveSameMode(firstArc, secondArc))
                    {
                        firstArc.ArcParam.EndPoint = secondArc.ArcParam.EndPoint;
                        removed.Add(secondArc);
                    }
                    else
                    {
                        secondArc.OperationMode.Mode = CommonEnums.EOperationMode.Cutting;
                    }
                }
                else if (IsPointsConnected(firstArc.ArcParam.StartPoint, secondArc.ArcParam.EndPoint))
                {
                    if (CanMerge(firstArc) && CutEdgeNotCutEdgeHelper.HaveSameMode(firstArc, secondArc))
                    {
                        firstArc.ArcParam.StartPoint = secondArc.ArcParam.StartPoint;
                        removed.Add(secondArc);
                    }
                    else
                    {
                        secondArc.OperationMode.Mode = CommonEnums.EOperationMode.Cutting;
                    }
                }
                else if (IsPointsConnected(firstArc.ArcParam.StartPoint, secondArc.ArcParam.StartPoint))
                {
                    if (CanMerge(firstArc) && CutEdgeNotCutEdgeHelper.HaveSameMode(firstArc, secondArc))
                    {
                        UnitPoint centerPoint = secondArc.ArcParam.CenterPoint;
                        double radius = secondArc.ArcParam.Radius;
                        UnitPoint startPoint = secondArc.ArcParam.StartPoint;
                        UnitPoint endPoint = secondArc.ArcParam.EndPoint;
                        CommonEnums.EArc3PDirection dir = secondArc.ArcParam.Direction = firstArc.ArcParam.Direction;
                        ArcParameter arcParameter = new(centerPoint, radius, startPoint, endPoint, dir, secondArc.ArcParam.IsGenerated)
                        {
                            IsLastCut = secondArc.ArcParam.IsLastCut,
                            CutEdgeNotCutEdgeInfo = secondArc.ArcParam.CutEdgeNotCutEdgeInfo.Clone()
                        };
                        ArcTool arc = ArcTool.GetArc(arcParameter);
                        firstArc.ArcParam.EndPoint = arc.ArcParam.EndPoint;
                        removed.Add(secondArc);
                    }
                    else
                    {
                        secondArc.OperationMode.Mode = CommonEnums.EOperationMode.Cutting;
                    }
                }
                else if (IsPointsConnected(firstArc.ArcParam.EndPoint, secondArc.ArcParam.EndPoint))
                {
                    if (CanMerge(firstArc) && CutEdgeNotCutEdgeHelper.HaveSameMode(firstArc, secondArc))
                    {
                        UnitPoint centerPoint2 = secondArc.ArcParam.CenterPoint;
                        double radius2 = secondArc.ArcParam.Radius;
                        UnitPoint startPoint2 = secondArc.ArcParam.StartPoint;
                        UnitPoint endPoint2 = secondArc.ArcParam.EndPoint;
                        CommonEnums.EArc3PDirection dir2 = secondArc.ArcParam.Direction = firstArc.ArcParam.Direction;
                        ArcParameter arcParameter2 = new(centerPoint2, radius2, startPoint2, endPoint2, dir2, secondArc.ArcParam.IsGenerated)
                        {
                            IsLastCut = secondArc.ArcParam.IsLastCut,
                            CutEdgeNotCutEdgeInfo = secondArc.ArcParam.CutEdgeNotCutEdgeInfo.Clone()
                        };
                        ArcTool arc2 = ArcTool.GetArc(arcParameter2);
                        firstArc.ArcParam.EndPoint = arc2.ArcParam.EndPoint;
                        removed.Add(secondArc);
                    }
                    else
                    {
                        secondArc.OperationMode.Mode = CommonEnums.EOperationMode.Cutting;
                    }
                }
            }
            else
            {
                secondArc.OperationMode.Mode = CommonEnums.EOperationMode.Cutting;
            }
            return removed;
        }

        public static void FindFirstMicroJointIndex(ref int index, ref int previousIndex, IReadOnlyList<IDrawObject> drawObjects, bool isOuterShape)
        {
            if (index != -1)
            {
                ArgumentNullException.ThrowIfNull(drawObjects);
                previousIndex = ShapeHelper.GetPreviousIndex(index, drawObjects.Count);
                if (LeadHelper.HasMicroJoint(drawObjects[previousIndex]) && !IsMicroJointUsedForBevel(drawObjects[previousIndex]))
                {
                    index = previousIndex;
                    FindFirstMicroJointIndex(ref index, ref previousIndex, drawObjects, isOuterShape);
                }
            }
        }

        public static bool HasMicroJoint(CloseShapeTool closeShape)
        {
            ArgumentNullException.ThrowIfNull(closeShape);
            return HasMicroJoint(closeShape.CloseShapeParam.DrawingObjects);
        }

        public static bool HasMicroJoint(IReadOnlyList<IDrawObject> drawObjects)
        {
            return drawObjects.Any(LeadHelper.HasMicroJoint);
        }

        private static bool CanMerge(IDrawObject drawObject)
        {
            return IsValidObjectToGenerateMicroJoint(drawObject);
        }

        internal static void RemoveLeadPoints(CloseShapeTool closeShape, ToolPath toolPath)
        {
            LeadPoint? leadPoint = toolPath.FindLeadPoint(closeShape);
            if (leadPoint != null)
            {
                _ = toolPath.Remove(leadPoint);
            }
            if (closeShape.TopBevelCloseShape != null)
            {
                LeadPoint? topLeadPoint = toolPath.FindLeadPointByCloseShapeID(closeShape.TopBevelCloseShape, BevelCuttingType.Top);
                if (topLeadPoint != null)
                {
                    _ = toolPath.Remove(topLeadPoint);
                }
            }
            if (closeShape.BottomBevelCloseShape != null)
            {
                LeadPoint? bottomLeadPoint = toolPath.FindLeadPointByCloseShapeID(closeShape.BottomBevelCloseShape, BevelCuttingType.Bottom);
                if (bottomLeadPoint != null)
                {
                    _ = toolPath.Remove(bottomLeadPoint);
                }
            }
        }

        internal static CloseShapeTool? JoinLeadPointObjects(MicroJointCloseShapeLeadPoint? microJointCloseShapeLeadPoint)
        {
            if (microJointCloseShapeLeadPoint == null)
            {
                return null;
            }
            if (microJointCloseShapeLeadPoint.MicroJointLeadPoints != null && microJointCloseShapeLeadPoint.MicroJointLeadPoints.Count != 0)
            {
                List<IDrawObject> drawObjects = [];
                microJointCloseShapeLeadPoint.MicroJointLeadPoints.ForEach(microJointLeadPoint =>
                {
                    drawObjects.AddRange(microJointLeadPoint.DrawObjects.CloneWithSameId());
                });
                CloseShapeTool? closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(drawObjects);
                if (closeShapeTool is null)
                {
                    return null;
                }
                closeShapeTool.IsOuterShape = ((CloseShapeTool)(microJointCloseShapeLeadPoint.OriginalDrawObject ?? throw new UnreachableException("OriginalDrawObject has no value."))).IsOuterShape;
                return closeShapeTool;
            }
            return null;
        }

        internal static CloseShapeTool? CreateCloseShapeFromLeadPoints(MicroJointCloseShapeLeadPoint? microJointCloseShapeLeadPoint, bool keepMicroJoints)
        {
            if (!keepMicroJoints)
            {
                return JoinLeadPointObjects(microJointCloseShapeLeadPoint);
            }
            if (microJointCloseShapeLeadPoint == null)
            {
                return null;
            }
            if (microJointCloseShapeLeadPoint.MicroJointLeadPoints != null && microJointCloseShapeLeadPoint.MicroJointLeadPoints.Count != 0)
            {
                CloseShapeTool? original = microJointCloseShapeLeadPoint.OriginalDrawObject as CloseShapeTool;
                CloseShapeTool? copy = ShapeHelper.CloneCloseShapeWithSameId(original, bool0: true);
                List<List<IDrawObject>>? segments = SplitByLeadPoints(microJointCloseShapeLeadPoint, copy, keepMicroJoints);
                if (segments != null && segments.Count != 0)
                {
                    List<IDrawObject> drawObjects = [];
                    segments.ForEach(drawObjects.AddRange);
                    CloseShapeTool? closeShapeFromShapes = CloseShapeTool.CreateCloseShapeFromShapes(drawObjects);
                    if (closeShapeFromShapes is null || original is null)
                    {
                        return null;
                    }
                    closeShapeFromShapes.IsOuterShape = original.IsOuterShape;
                    return closeShapeFromShapes;
                }
                return null;
            }
            return null;
        }

        internal static List<IDrawObject>? GetLeadPointDrawObjects(MicroJointCloseShapeLeadPoint? microJointCloseShapeLeadPoint)
        {
            if (microJointCloseShapeLeadPoint == null)
            {
                return null;
            }
            if (microJointCloseShapeLeadPoint.MicroJointLeadPoints != null && microJointCloseShapeLeadPoint.MicroJointLeadPoints.Count != 0)
            {
                List<IDrawObject> list = [];
                {
                    foreach (MicroJointLeadPoint microJointLeadPoint in microJointCloseShapeLeadPoint.MicroJointLeadPoints)
                    {
                        list.AddRange(microJointLeadPoint.DrawObjects);
                    }
                    return list;
                }
            }
            return null;
        }

        internal static List<List<IDrawObject>>? SplitByLeadPoints(MicroJointCloseShapeLeadPoint microJointCloseShapeLeadPoint, CloseShapeTool? closeShape, bool keepMicroJoints)
        {
            if (microJointCloseShapeLeadPoint != null && closeShape != null)
            {
                List<List<IDrawObject>> segments = [];
                List<IDrawObject> ordered = closeShape.CloseShapeParam.DrawingObjects.CloneWithSameId();
                CommonEnums.EArc3PDirection direction = (!closeShape.IsOuterShape) ? CommonEnums.EArc3PDirection.kCCW : CommonEnums.EArc3PDirection.kCW;
                ordered = ShapeHelper.ArrangeShapesInContinuousOrder(ordered, direction, bool0: true);
                List<List<IDrawObject>> pieces = SplitAtMicroJoints(ordered, keepMicroJoints);
                if (pieces != null && pieces.Count != 0)
                {
                    List<CloseShapeTool> closeShapes = [];
                    foreach (List<IDrawObject> piece in pieces)
                    {
                        CloseShapeTool? closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(piece);
                        if (closeShapeTool != null)
                        {
                            closeShapeTool.OperationMode.Mode = piece.First().OperationMode.Mode;
                            closeShapes.Add(closeShapeTool);
                            continue;
                        }
                        return null;
                    }
                    if (closeShapes != null && closeShapes.Count != 0)
                    {
                        List<LeadPoint> leadPoints = [];
                        foreach (CloseShapeTool contour in closeShapes.ToList())
                        {
                            if (contour.OperationMode.Mode == CommonEnums.EOperationMode.MicroJoint)
                            {
                                segments.Add([.. contour.CloseShapeParam.DrawingObjects]);
                                continue;
                            }
                            LeadPoint? leadPoint = FindLeadPointFor(contour, microJointCloseShapeLeadPoint.MicroJointLeadPoints, leadPoints);
                            if (leadPoint != null && leadPoint.DrawObjects.Count < contour.CloseShapeParam.DrawingObjects.Count)
                            {
                                List<IDrawObject> drawingObjects = contour.CloseShapeParam.DrawingObjects;
                                int from = drawingObjects.FindIndex(drawObject2 => drawObject2.FamilyId == leadPoint.DrawObjects.First().FamilyId);
                                int to = drawingObjects.FindIndex(drawObject2 => drawObject2.FamilyId == leadPoint.DrawObjects.Last().FamilyId);
                                List<IDrawObject> spliced = [.. drawingObjects.Take(from)];
                                spliced.AddRange([.. leadPoint.DrawObjects]);
                                spliced.AddRange([.. drawingObjects.Skip(to + 1)]);
                                segments.Add(spliced);
                            }
                            else if (leadPoint != null)
                            {
                                segments.Add(leadPoint.DrawObjects);
                                leadPoints.Add(leadPoint);
                            }
                            else
                            {
                                segments.Add([.. contour.CloseShapeParam.DrawingObjects]);
                            }
                            _ = closeShapes.Remove(contour);
                        }
                        List<IDrawObject> bridges = [];
                        for (int index = 0; index < segments.Count; index++)
                        {
                            List<IDrawObject> joint = segments[index];
                            if (!LeadHelper.HasMicroJoint(joint.First()))
                            {
                                continue;
                            }
                            int previousIndex = ShapeHelper.GetPreviousIndex(index, segments.Count);
                            List<IDrawObject> previous = segments[previousIndex];
                            int nextIndex = ShapeHelper.GetNextIndex(index, segments.Count);
                            List<IDrawObject> next = segments[nextIndex];
                            if (previous != null && next != null)
                            {
                                IDrawObject beforeJoint = previous.Last();
                                IDrawObject afterJoint = next.First();
                                IDrawObject jointStart = joint.First();
                                IDrawObject jointEnd = joint.Last();
                                IDrawObject? bridge = CreateMicroJointBridge(beforeJoint, jointStart);
                                if (bridge != null)
                                {
                                    bridges.Add(bridge);
                                    joint.Insert(0, bridge);
                                }
                                bridge = CreateMicroJointBridge(jointEnd, afterJoint);
                                if (bridge != null)
                                {
                                    bridges.Add(bridge);
                                    joint.Add(bridge);
                                }
                            }
                        }
                        microJointCloseShapeLeadPoint.ConnectingMicroJointObjects = bridges;
                        return segments;
                    }
                    microJointCloseShapeLeadPoint.MicroJointLeadPoints.ForEach(microJointLeadPoint =>
                    {
                        segments.Add(microJointLeadPoint.DrawObjects);
                    });
                    return segments;
                }
                return null;
            }
            return null;
        }

        private static LineTool? CreateMicroJointBridge(IDrawObject firstDrawObject, IDrawObject secondDrawObject)
        {
            if (ShapeHelper.IsObjectsConnected(firstDrawObject, secondDrawObject))
            {
                return null;
            }
            LineTool line = LineTool.GetLine(new LineParameter(ShapeHelper.GetEndPoint(firstDrawObject), ShapeHelper.GetStartPoint(secondDrawObject)));
            line.OperationMode.Mode = CommonEnums.EOperationMode.MicroJoint;
            return line;
        }

        private static LeadPoint? FindLeadPointFor(CloseShapeTool closeShape, List<MicroJointLeadPoint> microJointLeadPoints, List<LeadPoint> leadPoints)
        {
            List<IDrawObject> edges = closeShape.CloseShapeParam.DrawingObjects;
            List<Tuple<LeadPoint, List<IDrawObject>>> matches = [];
            for (int i = 0; i < microJointLeadPoints.Count; i++)
            {
                MicroJointLeadPoint microJointLeadPoint = microJointLeadPoints[i];
                if (microJointLeadPoint != null && !leadPoints.Exists(leadPoint => leadPoint == microJointLeadPoint) && microJointLeadPoint.OriginalDrawObject is CloseShapeTool closeShapeTool)
                {
                    List<IDrawObject> leadEdges = closeShapeTool.CloseShapeParam.DrawingObjects;
                    if (leadEdges.Any(leadEdge => edges.Any(edge => edge.FamilyId == leadEdge.FamilyId)))
                    {
                        matches.Add(Tuple.Create((LeadPoint)microJointLeadPoint, leadEdges));
                    }
                }
            }
            if (matches != null && matches.Count != 0)
            {
                if (matches.Count == 1)
                {
                    return matches.First().Item1;
                }
                int i = 0;
                Tuple<LeadPoint, List<IDrawObject>> match;
                while (true)
                {
                    if (i < matches.Count)
                    {
                        match = matches[i];
                        if (match.Item2 != null && match.Item2.Any(leadEdge => edges.Any(edge => edge.Id == leadEdge.Id)))
                        {
                            break;
                        }
                        i++;
                        continue;
                    }
                    return matches.First().Item1;
                }
                return match.Item1;
            }
            return null;
        }

        public static bool IsMicroJointUsedForBevel(IDrawObject drawObject)
        {
            if (drawObject != null && drawObject.OperationMode.Mode == CommonEnums.EOperationMode.MicroJoint)
            {
                if (drawObject.ShapeParam.Bevel == null)
                {
                    return false;
                }
                IBevel bevel = drawObject.ShapeParam.Bevel;
                return (bevel.TopAngle > 0.0 && bevel.TopHeight > 0.0 && bevel.SideHeight == 0.0 && bevel.BottomAngle > 0.0 && bevel.BottomHeight > 0.0) || (bevel.SideHeight == 0.0 && (bevel.TopHeight > 0.0 || bevel.BottomHeight > 0.0));
            }
            return false;
        }

        internal static List<CloseShapeTool>? SplitIntoCutContours(CloseShapeTool? closeShape)
        {
            if (closeShape == null)
            {
                return null;
            }
            List<IDrawObject> edges = closeShape.CloseShapeParam.DrawingObjects.CloneWithSameId();
            List<List<IDrawObject>> pieces = SplitAtMicroJoints(edges);
            if (pieces != null && pieces.Count != 0)
            {
                List<CloseShapeTool> closeShapes = [];
                {
                    foreach (List<IDrawObject> item in pieces)
                    {
                        if (item != null && item.Count != 0)
                        {
                            CloseShapeTool? closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(item, bool0: true);
                            if (closeShapeTool != null)
                            {
                                closeShapeTool.IsOuterShape = closeShape.IsOuterShape;
                                closeShapes.Add(closeShapeTool);
                            }
                        }
                    }
                    return closeShapes;
                }
            }
            return null;
        }

        internal static List<List<IDrawObject>> SplitAtMicroJoints(List<IDrawObject> edges)
        {
            List<List<IDrawObject>> pieces = [];
            List<IDrawObject> piece = [];
            foreach (IDrawObject edge in edges)
            {
                if (IsSplitPoint(edge))
                {
                    if (piece.Count > 0)
                    {
                        pieces.Add([.. piece]);
                    }
                    piece.Clear();
                }
                else
                {
                    piece.Add(edge);
                }
            }
            if (piece.Count > 0)
            {
                pieces.Add([.. piece]);
            }
            _ = (pieces?.RemoveAll(piece => piece == null || piece.Count == 0));
            if (pieces != null && pieces.Count > 1)
            {
                List<IDrawObject>? firstPiece = pieces.FirstOrDefault();
                List<IDrawObject>? lastPiece = pieces.LastOrDefault();
                if (firstPiece != null && lastPiece != null)
                {
                    IDrawObject? firstEdge = firstPiece.FirstOrDefault();
                    IDrawObject? lastEdge = lastPiece.LastOrDefault();
                    if (firstEdge != null && lastEdge != null && ShapeHelper.IsObjectsConnected(firstEdge, lastEdge, bool0: true, bool1: false))
                    {
                        lastPiece.AddRange([.. firstPiece]);
                        _ = pieces.Remove(firstPiece);
                    }
                }
            }
            (pieces ?? throw new UnreachableException("pieces has no value.")).ForEach(piece =>
            {
                TrimLoopEnds(ref piece);
            });
            _ = pieces.RemoveAll(piece => piece.IsNullOrEmpty());
            return pieces;
        }

        private static bool IsSplitPoint(IDrawObject drawObject)
        {
            return LeadHelper.HasMicroJoint(drawObject);
        }

        internal static List<List<IDrawObject>> SplitAtMicroJoints(List<IDrawObject> edges, bool keepMicroJoints)
        {
            if (!keepMicroJoints)
            {
                return SplitAtMicroJoints(edges);
            }
            List<List<IDrawObject>> pieces = [];
            List<IDrawObject> current = [];
            List<IDrawObject> leading = [];
            List<IDrawObject> joint = [];
            bool jointSeen = false;
            foreach (IDrawObject edge in edges)
            {
                if (LeadHelper.HasMicroJoint(edge))
                {
                    jointSeen = true;
                    if (joint.Count > 0 && current.Count > 0)
                    {
                        pieces.Add([.. joint]);
                        pieces.Add([.. current]);
                        joint.Clear();
                    }
                    else if (current.Count > 0)
                    {
                        pieces.Add([.. current]);
                    }
                    joint.Add(edge);
                    current.Clear();
                }
                else if (!jointSeen)
                {
                    leading.Add(edge);
                }
                else
                {
                    current.Add(edge);
                }
            }
            if (current.Count > 0)
            {
                if (leading.Count > 0)
                {
                    current.AddRange(leading);
                    pieces.Insert(0, current);
                    if (joint.Count > 0)
                    {
                        pieces.Insert(0, [.. joint]);
                    }
                }
                else
                {
                    if (joint.Count > 0)
                    {
                        pieces.Add([.. joint]);
                    }
                    pieces.Add([.. current]);
                }
            }
            else if (leading.Count > 0)
            {
                pieces.Insert(0, [.. leading]);
                if (joint.Count > 0)
                {
                    pieces.Insert(0, joint);
                }
            }
            if (current.Count == 0 && leading.Count == 0 && joint.Count > 0)
            {
                pieces.Add([.. joint]);
            }
            return [.. pieces.Where(piece => piece.Count > 0)];
        }

        private static void TrimLoopEnds(ref List<IDrawObject> drawObjects)
        {
            if (drawObjects.Count != 0)
            {
                while (drawObjects.Count > 0 && drawObjects[0].OperationMode.Mode == CommonEnums.EOperationMode.Loop)
                {
                    drawObjects.RemoveAt(0);
                }
                while (drawObjects.Count > 0 && drawObjects.Last().OperationMode.Mode == CommonEnums.EOperationMode.Loop)
                {
                    drawObjects.RemoveAt(drawObjects.Count - 1);
                }
            }
        }

    }
}
