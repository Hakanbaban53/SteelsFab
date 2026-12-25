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
            List<IDrawObject> list_ = [.. selectedCamshapeToDisconnect.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects];
            ShapeHelper.ConvertArcToCurve(list_, bool0: true);
            list_ = ShapeHelper.ArrangeShapesInContinuousOrder(list_, CommonEnums.EArc3PDirection.kCW);
            ArgumentNullException.ThrowIfNull(connectionLine1);
            UnitPoint unitPoint_ = LineHelper.LineMidpoint(connectionLine1.LineParam.StartPoint, connectionLine1.LineParam.EndPoint);
            ArgumentNullException.ThrowIfNull(connectionLine2);
            UnitPoint unitPoint_2 = LineHelper.LineMidpoint(connectionLine2.LineParam.StartPoint, connectionLine2.LineParam.EndPoint);
            List<IDrawObject> list = [];
            int num = -1;
            int num2 = -1;
            for (int i = 0; i < list_.Count; i++)
            {
                IDrawObject drawObject = list_[i];
                if (num.Equals(-1) && ShapeHelper.IsPointOnGeometry(drawObject, unitPoint_, CommonConstants.MeetTolerance))
                {
                    num = i;
                    list.Add(drawObject);
                }
                else if (num2.Equals(-1) && ShapeHelper.IsPointOnGeometry(drawObject, unitPoint_2, CommonConstants.MeetTolerance))
                {
                    num2 = i;
                    list.Add(drawObject);
                }
                if (!num.Equals(-1) && !num2.Equals(-1))
                {
                    break;
                }
            }
            if (!list.IsNullOrEmpty() && list.Count >= 2)
            {
                if (!num.Equals(-1) && !num2.Equals(-1))
                {
                    List<IDrawObject> objectsBetweenIndexes = ShapeHelper.GetObjectsBetweenIndexes(list_, num, num2) ?? [];
                    List<IDrawObject> objectsBetweenIndexes2 = ShapeHelper.GetObjectsBetweenIndexes(list_, num2, num) ?? [];
                    if (!objectsBetweenIndexes.IsNullOrEmpty() && !objectsBetweenIndexes2.IsNullOrEmpty())
                    {
                        ArgumentNullException.ThrowIfNull(shapeData);
                        if (shapeData.EffectiveObject1 != null && shapeData.EffectiveObject2 == null)
                        {
                            UnitPoint unitPoint_3 = shapeData.EffectiveObject1.GetPolylinePoints(isAllPoints: true).First();
                            UnitPoint unitPoint_4 = shapeData.EffectiveObject1.GetPolylinePoints(isAllPoints: true).Last();
                            bool flag = false;
                            foreach (IDrawObject item in objectsBetweenIndexes)
                            {
                                if (ShapeHelper.IsPointOnGeometry(item, unitPoint_3, CommonConstants.MeetTolerance) || ShapeHelper.IsPointOnGeometry(item, unitPoint_4, CommonConstants.MeetTolerance))
                                {
                                    flag = true;
                                    break;
                                }
                            }
                            if (!flag)
                            {
                                foreach (IDrawObject shape in objectsBetweenIndexes2)
                                {
                                    if (ShapeHelper.IsPointOnGeometry(shape, unitPoint_3, CommonConstants.MeetTolerance) || ShapeHelper.IsPointOnGeometry(shape, unitPoint_4, CommonConstants.MeetTolerance))
                                    {
                                        flag = false;
                                        break;
                                    }
                                }
                            }
                            if (flag)
                            {
                                List<IDrawObject>? list2 = Method0(objectsBetweenIndexes, connectionLine1, connectionLine2);
                                if (list2 != null)
                                {
                                    return CloseShapeTool.CreateCloseShapeFromShapes(list2, bool0: false)
                                        ?? throw new InvalidOperationException("A merged contour must contain drawing objects.");
                                }
                            }
                            else
                            {
                                List<IDrawObject>? list3 = Method0(objectsBetweenIndexes2, connectionLine1, connectionLine2);
                                if (list3 != null)
                                {
                                    return CloseShapeTool.CreateCloseShapeFromShapes(list3, bool0: false)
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

        private static List<IDrawObject>? Method0(List<IDrawObject> drawObjects, LineTool firstLine, LineTool secondLine)
        {
            IDrawObject drawObject = drawObjects.First();
            IDrawObject secondDrawObject = (drawObjects.Count == 1) ? drawObject : drawObjects.Last();
            bool flag;
            if (!(flag = ShapeHelper.IsObjectsConnected(firstLine, drawObject)))
            {
                flag = ShapeHelper.IsObjectsConnected(firstLine, secondDrawObject);
            }

            bool flag2;
            if (!(flag2 = ShapeHelper.IsObjectsConnected(secondLine, drawObject)))
            {
                flag2 = ShapeHelper.IsObjectsConnected(secondLine, secondDrawObject);
            }
            if (flag && flag2)
            {
                List<IDrawObject>? list = Method_1(drawObject, secondDrawObject);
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

        private static List<IDrawObject>? Method_1(IDrawObject firstDrawObject, IDrawObject secondDrawObject)
        {
            if (firstDrawObject is CurveTool curveTool4 && secondDrawObject is CurveTool curveTool5)
            {
                CurveTool? curveTool = curveTool4;
                CurveTool? curveTool2 = curveTool5;
                double radius = curveTool.CurveParam.Radius;
                UnitPoint centerPoint = curveTool.CurveParam.CenterPoint;
                if (firstDrawObject == secondDrawObject)
                {
                    CircleTool circle = CircleTool.GetCircle(new CircleParameter(centerPoint, radius));
                    List<IDrawObject> list = [circle];
                    return list;
                }
                CurveParameter curveParameter_ = new(centerPoint, radius, curveTool2.CurveParam.StartPoint, curveTool.CurveParam.EndPoint, curveTool.CurveParam.Direction);
                CurveTool curve = CurveTool.GetCurve(curveParameter_);
                List<IDrawObject> list2 = [curve];
                return list2;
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
                    List<IDrawObject> list3 = [circle2];
                    return list3;
                }
                ArcParameter arcParameter_ = new(centerPoint2, radius2, arcTool2.ArcParam.StartPoint, arcTool.ArcParam.EndPoint, arcTool.ArcParam.Direction);
                ArcTool arc = ArcTool.GetArc(arcParameter_);
                List<IDrawObject> list4 = [arc];
                return list4;
            }
            if (firstDrawObject is LineTool lineTool4 && secondDrawObject is LineTool lineTool5)
            {
                LineTool? lineTool = lineTool4;
                LineTool? lineTool2 = lineTool5;
                _ = ShapeHelper.GetStartPoint(firstDrawObject);
                _ = ShapeHelper.GetEndPoint(secondDrawObject);
                UnitPoint startPoint;
                UnitPoint endPoint;
                if (LineHelper.LineAngle(lineTool.LineParam.StartPoint, lineTool2.LineParam.StartPoint).RoundToThreePrecision() == lineTool.LineParam.Angle.RoundToThreePrecision())
                {
                    startPoint = lineTool.LineParam.StartPoint;
                    endPoint = lineTool2.LineParam.EndPoint;
                }
                else
                {
                    startPoint = lineTool2.LineParam.StartPoint;
                    endPoint = lineTool.LineParam.EndPoint;
                }
                LineParameter lineParameter_ = new(startPoint, endPoint);
                LineTool line = LineTool.GetLine(lineParameter_);
                List<IDrawObject> list5 = [line];
                return list5;
            }
            if ((firstDrawObject is LineTool && secondDrawObject is CurveTool) || (secondDrawObject is LineTool && firstDrawObject is CurveTool))
            {
                LineTool? lineTool3 = firstDrawObject as LineTool;
                CurveTool? curveTool3 = secondDrawObject as CurveTool;
                lineTool3 ??= secondDrawObject as LineTool;
                curveTool3 ??= firstDrawObject as CurveTool;
                double double_ = 0.0;
                double firstY = 0.0;
                double secondX = 0.0;
                double secondY = 0.0;
                CurveParameter curveParam = (curveTool3 ?? throw new UnreachableException("curveTool3 has no value.")).CurveParam;
                LineParameter lineParam = (lineTool3 ?? throw new UnreachableException("lineTool3 has no value.")).LineParam;
                if (CircleHelper.FindLineCircleIntersections(curveParam.CenterPoint.XWhole, curveParam.CenterPoint.YWhole, curveParam.Radius, lineParam.StartPoint.XWhole, lineParam.StartPoint.YWhole, lineParam.EndPoint.XWhole, lineParam.EndPoint.YWhole, ref double_, ref firstY, ref secondX, ref secondY) == 0)
                {
                    return null;
                }
                UnitPoint unitPoint = new(double_, firstY);
                UnitPoint secondUnitPoint = new(secondX, secondY);
                UnitPoint startPoint2 = ShapeHelper.GetStartPoint(secondDrawObject);
                UnitPoint unitPoint3 = (PointHelper.Distance(startPoint2, unitPoint) < PointHelper.Distance(startPoint2, secondUnitPoint)) ? unitPoint : secondUnitPoint;
                if (firstDrawObject is LineTool && secondDrawObject is CurveTool)
                {
                    lineTool3.LineParam.EndPoint = unitPoint3;
                    curveTool3.CurveParam.StartPoint = unitPoint3;
                }
                else
                {
                    curveTool3.CurveParam.EndPoint = unitPoint3;
                    lineTool3.LineParam.StartPoint = unitPoint3;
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
