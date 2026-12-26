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
    internal class Meet : IShapeMovement, IRevertConnectionType
    {
        [ProtoMember(1)]
        public UnitPoint MeetingPoint1 { get; set; }

        [ProtoMember(2)]
        public UnitPoint MeetingPoint2 { get; set; }

        [ProtoMember(3)]
        public RevertConnectionTypes RevertConnectionType { get; set; }

        public Meet()
        {
            RevertConnectionType = RevertConnectionTypes.Meet;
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
            if (list.IsNullOrEmpty())
            {
                return null;
            }
            if (!num.Equals(-1) && !secondIndex.Equals(-1))
            {
                List<IDrawObject> drawObjects = [.. ShapeHelper.GetObjectsBetweenIndexes(drawObjects7, num, secondIndex) ?? []];
                List<IDrawObject> otherDrawObjects = [.. ShapeHelper.GetObjectsBetweenIndexes(drawObjects7, secondIndex, num) ?? []];
                if (!drawObjects.IsNullOrEmpty() && !otherDrawObjects.IsNullOrEmpty())
                {
                    ArgumentNullException.ThrowIfNull(shapeData);
                    if (shapeData.EffectiveObject1 != null && shapeData.EffectiveObject2 != null)
                    {
                        bool flag = false;
                        UnitPoint unitPoint = shapeData.EffectiveObject1.GetPolylinePoints(isAllPoints: true).Last();
                        UnitPoint otherPoint = shapeData.EffectiveObject1.GetPolylinePoints(isAllPoints: true).First();
                        UnitPoint thirdPoint = shapeData.EffectiveObject2.GetPolylinePoints(isAllPoints: true).Last();
                        UnitPoint fourthPoint = shapeData.EffectiveObject2.GetPolylinePoints(isAllPoints: true).First();
                        foreach (IDrawObject item in drawObjects)
                        {
                            if (ShapeHelper.IsPointOnGeometry(item, otherPoint, CommonConstants.MeetTolerance) || ShapeHelper.IsPointOnGeometry(item, unitPoint, CommonConstants.MeetTolerance))
                            {
                                flag = true;
                                break;
                            }
                        }
                        if (!flag)
                        {
                            foreach (IDrawObject shape in drawObjects)
                            {
                                if (ShapeHelper.IsPointOnGeometry(shape, fourthPoint, CommonConstants.MeetTolerance) || ShapeHelper.IsPointOnGeometry(shape, thirdPoint, CommonConstants.MeetTolerance))
                                {
                                    flag = true;
                                    break;
                                }
                            }
                        }
                        if (!flag)
                        {
                            foreach (IDrawObject otherShape in otherDrawObjects)
                            {
                                if (ShapeHelper.IsPointOnGeometry(otherShape, otherPoint, CommonConstants.MeetTolerance) || ShapeHelper.IsPointOnGeometry(otherShape, unitPoint, CommonConstants.MeetTolerance))
                                {
                                    flag = false;
                                    break;
                                }
                            }
                        }
                        foreach (IDrawObject thirdShape in otherDrawObjects)
                        {
                            if (ShapeHelper.IsPointOnGeometry(thirdShape, fourthPoint, CommonConstants.MeetTolerance) || ShapeHelper.IsPointOnGeometry(thirdShape, thirdPoint, CommonConstants.MeetTolerance))
                            {
                                flag = false;
                                break;
                            }
                        }
                        if (flag)
                        {
                            List<IDrawObject>? thirdDrawObjects = MeetLines(drawObjects, connectionLine1, connectionLine2, shapeData);
                            if (thirdDrawObjects != null)
                            {
                                ShapeHelper.ConvertCurveToArc(thirdDrawObjects, keepIds: true);
                                return CloseShapeTool.CreateCloseShapeFromShapes(thirdDrawObjects, isSilent: false)
                                    ?? throw new InvalidOperationException("A met contour must contain drawing objects.");
                            }
                        }
                        else
                        {
                            List<IDrawObject>? fourthDrawObjects = MeetLines(otherDrawObjects, connectionLine1, connectionLine2, shapeData);
                            if (fourthDrawObjects != null)
                            {
                                ShapeHelper.ConvertCurveToArc(fourthDrawObjects, keepIds: true);
                                return CloseShapeTool.CreateCloseShapeFromShapes(fourthDrawObjects, isSilent: false)
                                    ?? throw new InvalidOperationException("A met contour must contain drawing objects.");
                            }
                        }
                    }
                    return null;
                }
                return null;
            }
            return null;
        }

        private List<IDrawObject>? MeetLines(List<IDrawObject> drawObjects, LineTool firstLine, LineTool secondLine, ShapeData shapeData)
        {
            IDrawObject drawObject = drawObjects.First().Clone();
            IDrawObject otherDrawObject = drawObjects.Last().Clone();
            IDrawObject thirdDrawObject = drawObjects.First();
            IDrawObject drawObject2 = (drawObjects.Count == 1) ? thirdDrawObject : drawObjects.Last();
            UnitPoint thirdUnitPoint = UnitPoint.Null;
            UnitPoint unitPoint = UnitPoint.Null;
            bool flag;
            if (!(flag = ShapeHelper.IsObjectsConnected(firstLine, thirdDrawObject)))
            {
                flag = ShapeHelper.IsObjectsConnected(firstLine, drawObject2);
                unitPoint = ShapeHelper.GetConnectionPoint(firstLine, drawObject2);
            }
            else
            {
                thirdUnitPoint = ShapeHelper.GetConnectionPoint(firstLine, thirdDrawObject);
            }

            bool isObjectsConnected;
            if (!(isObjectsConnected = ShapeHelper.IsObjectsConnected(secondLine, thirdDrawObject)))
            {
                isObjectsConnected = ShapeHelper.IsObjectsConnected(secondLine, drawObject2);
                unitPoint = ShapeHelper.GetConnectionPoint(secondLine, drawObject2);
            }
            else
            {
                thirdUnitPoint = ShapeHelper.GetConnectionPoint(secondLine, thirdDrawObject);
            }
            if (flag && isObjectsConnected)
            {
                if (!shapeData.ListOfRemovedObjects.IsNullOrEmpty())
                {
                    drawObjects.AddRange(shapeData.ListOfRemovedObjects);
                }
                if (!ShapeHelper.IsPointOnGeometry(shapeData.EffectiveObject1, drawObject.ShapeParam.Points.First(), CommonConstants.MeetTolerance) && !ShapeHelper.IsPointOnGeometry(shapeData.EffectiveObject1, drawObject.ShapeParam.Points.Last(), CommonConstants.MeetTolerance))
                {
                    if (ShapeHelper.IsPointOnGeometry(shapeData.EffectiveObject1, otherDrawObject.ShapeParam.Points.First(), CommonConstants.MeetTolerance) || ShapeHelper.IsPointOnGeometry(shapeData.EffectiveObject1, otherDrawObject.ShapeParam.Points.Last(), CommonConstants.MeetTolerance))
                    {
                        MoveEndsToMeetPoint(thirdDrawObject, drawObject2, MeetingPoint2, MeetingPoint1, thirdUnitPoint, unitPoint);
                    }
                }
                else
                {
                    MoveEndsToMeetPoint(thirdDrawObject, drawObject2, MeetingPoint1, MeetingPoint2, thirdUnitPoint, unitPoint);
                }
                if (!ShapeHelper.IsPointOnGeometry(shapeData.EffectiveObject2, drawObject.ShapeParam.Points.First(), CommonConstants.CheckCloseShapeTolerance) && !ShapeHelper.IsPointOnGeometry(shapeData.EffectiveObject2, drawObject.ShapeParam.Points.Last(), CommonConstants.CheckCloseShapeTolerance))
                {
                    if (ShapeHelper.IsPointOnGeometry(shapeData.EffectiveObject2, otherDrawObject.ShapeParam.Points.First(), CommonConstants.MeetTolerance) || ShapeHelper.IsPointOnGeometry(shapeData.EffectiveObject2, otherDrawObject.ShapeParam.Points.Last(), CommonConstants.MeetTolerance))
                    {
                        MoveEndsToMeetPoint(thirdDrawObject, drawObject2, MeetingPoint2, MeetingPoint1, thirdUnitPoint, unitPoint);
                    }
                }
                else
                {
                    MoveEndsToMeetPoint(thirdDrawObject, drawObject2, MeetingPoint2, MeetingPoint1, thirdUnitPoint, unitPoint);
                }
                return drawObjects;
            }
            return null;
        }

        public IRevertConnectionType Clone()
        {
            Meet meet = new()
            {
                MeetingPoint1 = MeetingPoint1.Clone(),
                MeetingPoint2 = MeetingPoint2.Clone(),
                RevertConnectionType = RevertConnectionType
            };
            return meet;
        }

        public void Rotate(double degree, UnitPoint referencePoint)
        {
            MeetingPoint1 = PointHelper.GetRotatedPoint(MeetingPoint1, referencePoint, degree);
            MeetingPoint2 = PointHelper.GetRotatedPoint(MeetingPoint2, referencePoint, degree);
        }

        public void AddOffset(UnitPoint referencePoint)
        {
            MeetingPoint1 += referencePoint;
            MeetingPoint2 += referencePoint;
        }

        public void Mirror(double axisForFlip, CommonEnums.EFlipType flipType)
        {
            MeetingPoint1 = MirrorHelper.MirrorPoint(MeetingPoint1, flipType, axisForFlip);
            MeetingPoint2 = MirrorHelper.MirrorPoint(MeetingPoint2, flipType, axisForFlip);
        }

        private static void MoveEndsToMeetPoint(IDrawObject firstDrawObject, IDrawObject secondDrawObject, UnitPoint firstUnitPoint, UnitPoint secondUnitPoint, UnitPoint thirdUnitPoint, UnitPoint fourthUnitPoint)
        {
            SetMeetEndpoints(firstDrawObject, secondDrawObject, firstUnitPoint, secondUnitPoint, thirdUnitPoint, fourthUnitPoint);
        }

        private static void SetMeetEndpoints(IDrawObject firstDrawObject, IDrawObject secondDrawObject, UnitPoint firstUnitPoint, UnitPoint secondUnitPoint, UnitPoint firstSecondUnitPoint, UnitPoint secondSecondUnitPoint)
        {
            if (firstDrawObject is LineTool lineTool && secondDrawObject is LineTool line)
            {
                LineParameter lineParam = lineTool.LineParam;
                LineParameter lineParam2 = line.LineParam;
                if (lineParam.StartPoint.EqualsInPrecision4(firstSecondUnitPoint))
                {
                    lineParam.StartPoint = firstUnitPoint;
                }
                else if (lineParam.EndPoint.EqualsInPrecision4(firstSecondUnitPoint))
                {
                    lineParam.EndPoint = firstUnitPoint;
                }
                if (lineParam2.StartPoint.EqualsInPrecision4(secondSecondUnitPoint))
                {
                    lineParam2.StartPoint = secondUnitPoint;
                }
                else if (lineParam2.EndPoint.EqualsInPrecision4(secondSecondUnitPoint))
                {
                    lineParam2.EndPoint = secondUnitPoint;
                }
            }
            if ((firstDrawObject is LineTool && secondDrawObject is CurveTool) || (secondDrawObject is LineTool && firstDrawObject is CurveTool))
            {
                LineTool? otherLine = firstDrawObject as LineTool;
                CurveTool? curveTool = secondDrawObject as CurveTool;
                otherLine ??= secondDrawObject as LineTool;
                curveTool ??= firstDrawObject as CurveTool;
                CurveParameter curveParam = (curveTool ?? throw new UnreachableException("curveTool has no value.")).CurveParam;
                LineParameter lineParam3 = (otherLine ?? throw new UnreachableException("lineTool3 has no value.")).LineParam;
                if (firstDrawObject is LineTool && secondDrawObject is CurveTool)
                {
                    if (lineParam3.StartPoint.EqualsInPrecision4(firstSecondUnitPoint))
                    {
                        lineParam3.StartPoint = firstUnitPoint;
                    }
                    else if (lineParam3.EndPoint.EqualsInPrecision4(firstSecondUnitPoint))
                    {
                        lineParam3.EndPoint = firstUnitPoint;
                    }
                    if (curveParam.StartPoint.EqualsInPrecision4(secondSecondUnitPoint))
                    {
                        curveParam.StartPoint = secondUnitPoint;
                    }
                    else if (curveParam.EndPoint.EqualsInPrecision4(secondSecondUnitPoint))
                    {
                        curveParam.EndPoint = secondUnitPoint;
                    }
                }
                if (firstDrawObject is CurveTool && secondDrawObject is LineTool)
                {
                    if (curveParam.StartPoint.EqualsInPrecision4(firstSecondUnitPoint))
                    {
                        curveParam.StartPoint = firstUnitPoint;
                    }
                    else if (curveParam.EndPoint.EqualsInPrecision4(firstSecondUnitPoint))
                    {
                        curveParam.EndPoint = firstUnitPoint;
                    }
                    if (lineParam3.StartPoint.EqualsInPrecision4(secondSecondUnitPoint))
                    {
                        lineParam3.StartPoint = secondUnitPoint;
                    }
                    else if (lineParam3.EndPoint.EqualsInPrecision4(secondSecondUnitPoint))
                    {
                        lineParam3.EndPoint = secondUnitPoint;
                    }
                }
            }
            if (firstDrawObject is CurveTool curve && secondDrawObject is CurveTool otherCurve)
            {
                CurveParameter curveParam2 = curve.CurveParam;
                CurveParameter curveParam3 = otherCurve.CurveParam;
                if (curveParam2.StartPoint.EqualsInPrecision4(firstSecondUnitPoint))
                {
                    curveParam2.StartPoint = firstUnitPoint;
                }
                else if (curveParam2.EndPoint.EqualsInPrecision4(firstSecondUnitPoint))
                {
                    curveParam2.EndPoint = firstUnitPoint;
                }
                if (curveParam2.StartPoint.EqualsInPrecision4(secondSecondUnitPoint))
                {
                    curveParam2.StartPoint = firstUnitPoint;
                }
                else if (curveParam2.EndPoint.EqualsInPrecision4(secondSecondUnitPoint))
                {
                    curveParam2.EndPoint = firstUnitPoint;
                }
                if (curveParam3.StartPoint.EqualsInPrecision4(firstSecondUnitPoint))
                {
                    curveParam3.StartPoint = secondUnitPoint;
                }
                else if (curveParam3.EndPoint.EqualsInPrecision4(firstSecondUnitPoint))
                {
                    curveParam3.EndPoint = secondUnitPoint;
                }
                if (curveParam3.StartPoint.EqualsInPrecision4(secondSecondUnitPoint))
                {
                    curveParam3.StartPoint = secondUnitPoint;
                }
                else if (curveParam3.EndPoint.EqualsInPrecision4(secondSecondUnitPoint))
                {
                    curveParam3.EndPoint = secondUnitPoint;
                }
            }
        }
    }
}
