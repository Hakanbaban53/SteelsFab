using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Interfaces;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Diagnostics;
using System;
using System.Collections.Generic;
using System.Linq;
using ProtoBuf;

namespace SteelsFab.CadCam.CAM.Connections
{
    [ProtoContract]
    internal class Merge : IShapeMovement, IRevertConnectionType
    {
        [ProtoMember(1)]
        public UnitPoint ConnectionPoint1 { get; set; }

        [ProtoMember(2)]
        public UnitPoint ConnectionPoint2 { get; set; }

        [ProtoMember(3)]
        public RevertConnectionTypes RevertConnectionType { get; set; }

        public Merge()
        {
            RevertConnectionType = RevertConnectionTypes.Merge;
        }

        public IDrawObject? PerformRevert(CAMShapeTool selectedCamshapeToDisconnect, ShapeData shapeData, List<CAMShapeTool> participantCamShapes, LineTool connectionLine, LineTool otherConnectionLine)
        {
            ArgumentNullException.ThrowIfNull(selectedCamshapeToDisconnect);
            List<IDrawObject> secondDrawObjects = [.. selectedCamshapeToDisconnect.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects];
            ShapeHelper.ConvertArcToCurve(secondDrawObjects, keepIds: true);
            secondDrawObjects = ShapeHelper.ArrangeShapesInContinuousOrder(secondDrawObjects, CommonEnums.EArc3PDirection.kCW);
            ArgumentNullException.ThrowIfNull(connectionLine);
            UnitPoint midpoint = LineHelper.LineMidpoint(connectionLine.LineParam.StartPoint, connectionLine.LineParam.EndPoint);
            ArgumentNullException.ThrowIfNull(otherConnectionLine);
            UnitPoint point = LineHelper.LineMidpoint(otherConnectionLine.LineParam.StartPoint, otherConnectionLine.LineParam.EndPoint);
            List<IDrawObject> list = [];
            int num = -1;
            int secondIndex = -1;
            for (int i = 0; i < secondDrawObjects.Count; i++)
            {
                IDrawObject drawObject = secondDrawObjects[i];
                if (num.Equals(-1) && ShapeHelper.IsPointOnGeometry(drawObject, midpoint, CommonConstants.MeetTolerance))
                {
                    num = i;
                    list.Add(drawObject);
                }
                else if (secondIndex.Equals(-1) && ShapeHelper.IsPointOnGeometry(drawObject, point, CommonConstants.MeetTolerance))
                {
                    secondIndex = i;
                    list.Add(drawObject);
                }
                if (!num.Equals(-1) && !secondIndex.Equals(-1))
                {
                    break;
                }
            }
            if (!list.IsNullOrEmpty() && list.Count >= 2)
            {
                if (!num.Equals(-1) && !secondIndex.Equals(-1))
                {
                    List<IDrawObject> objectsBetweenIndexes = ShapeHelper.GetObjectsBetweenIndexes(secondDrawObjects, num, secondIndex) ?? [];
                    List<IDrawObject> otherObjectsBetweenIndexes = ShapeHelper.GetObjectsBetweenIndexes(secondDrawObjects, secondIndex, num) ?? [];
                    if (!objectsBetweenIndexes.IsNullOrEmpty() && !otherObjectsBetweenIndexes.IsNullOrEmpty())
                    {
                        ArgumentNullException.ThrowIfNull(shapeData);
                        if (shapeData.EffectiveObject1 != null && shapeData.EffectiveObject2 == null)
                        {
                            UnitPoint unitPoint = shapeData.EffectiveObject1.GetPolylinePoints(isAllPoints: true).First();
                            UnitPoint otherPoint = shapeData.EffectiveObject1.GetPolylinePoints(isAllPoints: true).Last();
                            bool flag = false;
                            foreach (IDrawObject item in objectsBetweenIndexes)
                            {
                                if (ShapeHelper.IsPointOnGeometry(item, unitPoint, CommonConstants.MeetTolerance) || ShapeHelper.IsPointOnGeometry(item, otherPoint, CommonConstants.MeetTolerance))
                                {
                                    flag = true;
                                    break;
                                }
                            }
                            if (!flag)
                            {
                                foreach (IDrawObject shape in otherObjectsBetweenIndexes)
                                {
                                    if (ShapeHelper.IsPointOnGeometry(shape, unitPoint, CommonConstants.MeetTolerance) || ShapeHelper.IsPointOnGeometry(shape, otherPoint, CommonConstants.MeetTolerance))
                                    {
                                        flag = false;
                                        break;
                                    }
                                }
                            }
                            if (flag)
                            {
                                List<IDrawObject>? drawObjects = MergeLines(objectsBetweenIndexes, connectionLine, otherConnectionLine);
                                if (drawObjects != null)
                                {
                                    return CloseShapeTool.CreateCloseShapeFromShapes(drawObjects, isSilent: false)
                                        ?? throw new InvalidOperationException("A merged contour must contain drawing objects.");
                                }
                            }
                            else
                            {
                                List<IDrawObject>? otherDrawObjects = MergeLines(otherObjectsBetweenIndexes, connectionLine, otherConnectionLine);
                                if (otherDrawObjects != null)
                                {
                                    return CloseShapeTool.CreateCloseShapeFromShapes(otherDrawObjects, isSilent: false)
                                        ?? throw new InvalidOperationException("A merged contour must contain drawing objects.");
                                }
                            }
                        }
                        return null;
                    }
                    return null;
                }
                return null;
            }
            return null;
        }

        private static List<IDrawObject>? MergeLines(List<IDrawObject> drawObjects, LineTool firstLine, LineTool secondLine)
        {
            IDrawObject drawObject = drawObjects.First();
            IDrawObject secondDrawObject = (drawObjects.Count == 1) ? drawObject : drawObjects.Last();
            bool flag;
            if (!(flag = ShapeHelper.IsObjectsConnected(firstLine, drawObject)))
            {
                flag = ShapeHelper.IsObjectsConnected(firstLine, secondDrawObject);
            }

            bool isObjectsConnected;
            if (!(isObjectsConnected = ShapeHelper.IsObjectsConnected(secondLine, drawObject)))
            {
                isObjectsConnected = ShapeHelper.IsObjectsConnected(secondLine, secondDrawObject);
            }
            if (flag && isObjectsConnected)
            {
                List<IDrawObject>? list = MergeObjects(drawObject, secondDrawObject);
                if (list.IsNullOrEmpty())
                {
                    return null;
                }
                int index = drawObjects.IndexOf(drawObject);
                drawObjects.RemoveAt(index);
                drawObjects.InsertRange(index, list);
                _ = drawObjects.Remove(secondDrawObject);
                return drawObjects;
            }
            return null;
        }

        private static List<IDrawObject>? MergeObjects(IDrawObject firstDrawObject, IDrawObject secondDrawObject)
        {
            if (firstDrawObject is CurveTool otherCurve && secondDrawObject is CurveTool thirdCurve)
            {
                CurveTool? curveTool = otherCurve;
                CurveTool? fourthCurve = thirdCurve;
                double radius = curveTool.CurveParam.Radius;
                UnitPoint centerPoint = curveTool.CurveParam.CenterPoint;
                if (firstDrawObject == secondDrawObject)
                {
                    CircleTool circle = CircleTool.GetCircle(new CircleParameter(centerPoint, radius));
                    List<IDrawObject> list = [circle];
                    return list;
                }
                CurveParameter curveParameter = new(centerPoint, radius, fourthCurve.CurveParam.StartPoint, curveTool.CurveParam.EndPoint, curveTool.CurveParam.Direction);
                CurveTool curve = CurveTool.GetCurve(curveParameter);
                List<IDrawObject> drawObjects = [curve];
                return drawObjects;
            }
            if (firstDrawObject is ArcTool otherArcTool && secondDrawObject is ArcTool secondArcTool)
            {
                ArcTool? arcTool = otherArcTool;
                ArcTool? thirdArcTool = secondArcTool;
                double otherRadius = arcTool.ArcParam.Radius;
                UnitPoint otherCenterPoint = arcTool.ArcParam.CenterPoint;
                if (firstDrawObject == secondDrawObject)
                {
                    CircleTool otherCircle = CircleTool.GetCircle(new CircleParameter(otherCenterPoint, otherRadius));
                    List<IDrawObject> otherDrawObjects = [otherCircle];
                    return otherDrawObjects;
                }
                ArcParameter arcParameter = new(otherCenterPoint, otherRadius, thirdArcTool.ArcParam.StartPoint, arcTool.ArcParam.EndPoint, arcTool.ArcParam.Direction);
                ArcTool arc = ArcTool.GetArc(arcParameter);
                List<IDrawObject> thirdDrawObjects = [arc];
                return thirdDrawObjects;
            }
            if (firstDrawObject is LineTool otherLine && secondDrawObject is LineTool thirdLine)
            {
                LineTool? lineTool = otherLine;
                LineTool? fourthLine = thirdLine;
                _ = ShapeHelper.GetStartPoint(firstDrawObject);
                _ = ShapeHelper.GetEndPoint(secondDrawObject);
                UnitPoint startPoint;
                UnitPoint endPoint;
                if (LineHelper.LineAngle(lineTool.LineParam.StartPoint, fourthLine.LineParam.StartPoint).RoundToThreePrecision() == lineTool.LineParam.Angle.RoundToThreePrecision())
                {
                    startPoint = lineTool.LineParam.StartPoint;
                    endPoint = fourthLine.LineParam.EndPoint;
                }
                else
                {
                    startPoint = fourthLine.LineParam.StartPoint;
                    endPoint = lineTool.LineParam.EndPoint;
                }
                LineParameter lineParameter = new(startPoint, endPoint);
                LineTool line = LineTool.GetLine(lineParameter);
                List<IDrawObject> fourthDrawObjects = [line];
                return fourthDrawObjects;
            }
            if ((firstDrawObject is LineTool && secondDrawObject is CurveTool) || (secondDrawObject is LineTool && firstDrawObject is CurveTool))
            {
                LineTool? otherLineTool = firstDrawObject as LineTool;
                CurveTool? otherCurveTool = secondDrawObject as CurveTool;
                otherLineTool ??= secondDrawObject as LineTool;
                otherCurveTool ??= firstDrawObject as CurveTool;
                double firstX = 0.0;
                double firstY = 0.0;
                double secondX = 0.0;
                double secondY = 0.0;
                CurveParameter curveParam = (otherCurveTool ?? throw new UnreachableException("curveTool3 has no value.")).CurveParam;
                LineParameter lineParam = (otherLineTool ?? throw new UnreachableException("lineTool3 has no value.")).LineParam;
                if (CircleHelper.FindLineCircleIntersections(curveParam.CenterPoint.XWhole, curveParam.CenterPoint.YWhole, curveParam.Radius, lineParam.StartPoint.XWhole, lineParam.StartPoint.YWhole, lineParam.EndPoint.XWhole, lineParam.EndPoint.YWhole, ref firstX, ref firstY, ref secondX, ref secondY) == 0)
                {
                    return null;
                }
                UnitPoint unitPoint = new(firstX, firstY);
                UnitPoint secondUnitPoint = new(secondX, secondY);
                UnitPoint otherStartPoint = ShapeHelper.GetStartPoint(secondDrawObject);
                UnitPoint otherUnitPoint = (PointHelper.Distance(otherStartPoint, unitPoint) < PointHelper.Distance(otherStartPoint, secondUnitPoint)) ? unitPoint : secondUnitPoint;
                if (firstDrawObject is LineTool && secondDrawObject is CurveTool)
                {
                    otherLineTool.LineParam.EndPoint = otherUnitPoint;
                    otherCurveTool.CurveParam.StartPoint = otherUnitPoint;
                }
                else
                {
                    otherCurveTool.CurveParam.EndPoint = otherUnitPoint;
                    otherLineTool.LineParam.StartPoint = otherUnitPoint;
                }
            }
            return null;
        }

        public IRevertConnectionType Clone()
        {
            Merge merge = new()
            {
                ConnectionPoint1 = ConnectionPoint1.Clone(),
                ConnectionPoint2 = ConnectionPoint2.Clone(),
                RevertConnectionType = RevertConnectionType
            };
            return merge;
        }

        public void Rotate(double degree, UnitPoint referencePoint)
        {
            ConnectionPoint1 = PointHelper.GetRotatedPoint(ConnectionPoint1, referencePoint, degree);
            ConnectionPoint2 = PointHelper.GetRotatedPoint(ConnectionPoint2, referencePoint, degree);
        }

        public void AddOffset(UnitPoint referencePoint)
        {
            ConnectionPoint1 += referencePoint;
            ConnectionPoint2 += referencePoint;
        }

        public void Mirror(double axisForFlip, CommonEnums.EFlipType flipType)
        {
            ConnectionPoint1 = MirrorHelper.MirrorPoint(ConnectionPoint1, flipType, axisForFlip);
            ConnectionPoint2 = MirrorHelper.MirrorPoint(ConnectionPoint2, flipType, axisForFlip);
        }
    }
}
