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

        public IDrawObject? PerformRevert(CAMShapeTool selectedCamshapeToDisconnect, ShapeData shapeData, List<CAMShapeTool> participantCamShapes, LineTool connectionLine1, LineTool connectionLine2)
        {
            ArgumentNullException.ThrowIfNull(selectedCamshapeToDisconnect);
            List<IDrawObject> drawObjects7 = [.. selectedCamshapeToDisconnect.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects];
            ShapeHelper.ConvertArcToCurve(drawObjects7, keepIds: true);
            drawObjects7 = ShapeHelper.ArrangeShapesInContinuousOrder(drawObjects7, CommonEnums.EArc3PDirection.kCW);
            ArgumentNullException.ThrowIfNull(connectionLine1);
            UnitPoint midpoint = LineHelper.LineMidpoint(connectionLine1.LineParam.StartPoint, connectionLine1.LineParam.EndPoint);
            ArgumentNullException.ThrowIfNull(connectionLine2);
            UnitPoint point = LineHelper.LineMidpoint(connectionLine2.LineParam.StartPoint, connectionLine2.LineParam.EndPoint);
            List<IDrawObject> list = [];
            int num = -1;
            int secondIndex = -1;
            for (int i = 0; i < drawObjects7.Count; i++)
            {
                IDrawObject drawObject = drawObjects7[i];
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
                    List<IDrawObject> objectsBetweenIndexes = ShapeHelper.GetObjectsBetweenIndexes(drawObjects7, num, secondIndex) ?? [];
                    List<IDrawObject> objectsBetweenIndexes2 = ShapeHelper.GetObjectsBetweenIndexes(drawObjects7, secondIndex, num) ?? [];
                    if (!objectsBetweenIndexes.IsNullOrEmpty() && !objectsBetweenIndexes2.IsNullOrEmpty())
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
                                foreach (IDrawObject shape in objectsBetweenIndexes2)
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
                                List<IDrawObject>? drawObjects = MergeLines(objectsBetweenIndexes, connectionLine1, connectionLine2);
                                if (drawObjects != null)
                                {
                                    return CloseShapeTool.CreateCloseShapeFromShapes(drawObjects, isSilent: false)
                                        ?? throw new InvalidOperationException("A merged contour must contain drawing objects.");
                                }
                            }
                            else
                            {
                                List<IDrawObject>? otherDrawObjects = MergeLines(objectsBetweenIndexes2, connectionLine1, connectionLine2);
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
            if (firstDrawObject is ArcTool arcTool3 && secondDrawObject is ArcTool arcTool4)
            {
                ArcTool? arcTool = arcTool3;
                ArcTool? arcTool2 = arcTool4;
                double radius2 = arcTool.ArcParam.Radius;
                UnitPoint centerPoint2 = arcTool.ArcParam.CenterPoint;
                if (firstDrawObject == secondDrawObject)
                {
                    CircleTool circle2 = CircleTool.GetCircle(new CircleParameter(centerPoint2, radius2));
                    List<IDrawObject> otherDrawObjects = [circle2];
                    return otherDrawObjects;
                }
                ArcParameter arcParameter = new(centerPoint2, radius2, arcTool2.ArcParam.StartPoint, arcTool.ArcParam.EndPoint, arcTool.ArcParam.Direction);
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
                LineTool? lineTool3 = firstDrawObject as LineTool;
                CurveTool? curveTool3 = secondDrawObject as CurveTool;
                lineTool3 ??= secondDrawObject as LineTool;
                curveTool3 ??= firstDrawObject as CurveTool;
                double firstX = 0.0;
                double firstY = 0.0;
                double secondX = 0.0;
                double secondY = 0.0;
                CurveParameter curveParam = (curveTool3 ?? throw new UnreachableException("curveTool3 has no value.")).CurveParam;
                LineParameter lineParam = (lineTool3 ?? throw new UnreachableException("lineTool3 has no value.")).LineParam;
                if (CircleHelper.FindLineCircleIntersections(curveParam.CenterPoint.XWhole, curveParam.CenterPoint.YWhole, curveParam.Radius, lineParam.StartPoint.XWhole, lineParam.StartPoint.YWhole, lineParam.EndPoint.XWhole, lineParam.EndPoint.YWhole, ref firstX, ref firstY, ref secondX, ref secondY) == 0)
                {
                    return null;
                }
                UnitPoint unitPoint = new(firstX, firstY);
                UnitPoint secondUnitPoint = new(secondX, secondY);
                UnitPoint startPoint2 = ShapeHelper.GetStartPoint(secondDrawObject);
                UnitPoint otherUnitPoint = (PointHelper.Distance(startPoint2, unitPoint) < PointHelper.Distance(startPoint2, secondUnitPoint)) ? unitPoint : secondUnitPoint;
                if (firstDrawObject is LineTool && secondDrawObject is CurveTool)
                {
                    lineTool3.LineParam.EndPoint = otherUnitPoint;
                    curveTool3.CurveParam.StartPoint = otherUnitPoint;
                }
                else
                {
                    curveTool3.CurveParam.EndPoint = otherUnitPoint;
                    lineTool3.LineParam.StartPoint = otherUnitPoint;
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
