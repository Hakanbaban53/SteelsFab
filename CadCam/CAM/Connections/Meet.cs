using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.Shared.Core;
using SteelsCAM.CadCam.Shared.Interfaces;
using SteelsCAM.CadCam.Shared.ShapeHelpers;
using System.Diagnostics;
using System;
using System.Collections.Generic;
using System.Linq;
using ProtoBuf;

namespace SteelsCAM.CadCam.CAM.Connections
{
    [Serializable]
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
            List<IDrawObject> list_ = [.. selectedCamshapeToDisconnect.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects];
            ShapeHelper.ConvertArcToCurve(list_, bool0: true);
            list_ = ShapeHelper.ArrangeShapesInContinuousOrder(list_, CommonEnums.eArc3PDirection.kCW);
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
            if (list.IsNullOrEmpty())
            {
                return null;
            }
            if (!num.Equals(-1) && !num2.Equals(-1))
            {
                List<IDrawObject> list2 = [.. ShapeHelper.GetObjectsBetweenIndexes(list_, num, num2) ?? []];
                List<IDrawObject> list3 = [.. ShapeHelper.GetObjectsBetweenIndexes(list_, num2, num) ?? []];
                if (!list2.IsNullOrEmpty() && !list3.IsNullOrEmpty())
                {
                    ArgumentNullException.ThrowIfNull(shapeData);
                    if (shapeData.EffectiveObject1 != null && shapeData.EffectiveObject2 != null)
                    {
                        bool flag = false;
                        UnitPoint unitPoint_3 = shapeData.EffectiveObject1.GetPolylinePoints(isAllPoints: true).Last();
                        UnitPoint unitPoint_4 = shapeData.EffectiveObject1.GetPolylinePoints(isAllPoints: true).First();
                        UnitPoint unitPoint_5 = shapeData.EffectiveObject2.GetPolylinePoints(isAllPoints: true).Last();
                        UnitPoint unitPoint_6 = shapeData.EffectiveObject2.GetPolylinePoints(isAllPoints: true).First();
                        foreach (IDrawObject item in list2)
                        {
                            if (ShapeHelper.IsPointOnGeometry(item, unitPoint_4, CommonConstants.MeetTolerance) || ShapeHelper.IsPointOnGeometry(item, unitPoint_3, CommonConstants.MeetTolerance))
                            {
                                flag = true;
                                break;
                            }
                        }
                        if (!flag)
                        {
                            foreach (IDrawObject item2 in list2)
                            {
                                if (ShapeHelper.IsPointOnGeometry(item2, unitPoint_6, CommonConstants.MeetTolerance) || ShapeHelper.IsPointOnGeometry(item2, unitPoint_5, CommonConstants.MeetTolerance))
                                {
                                    flag = true;
                                    break;
                                }
                            }
                        }
                        if (!flag)
                        {
                            foreach (IDrawObject item3 in list3)
                            {
                                if (ShapeHelper.IsPointOnGeometry(item3, unitPoint_4, CommonConstants.MeetTolerance) || ShapeHelper.IsPointOnGeometry(item3, unitPoint_3, CommonConstants.MeetTolerance))
                                {
                                    flag = false;
                                    break;
                                }
                            }
                        }
                        foreach (IDrawObject item4 in list3)
                        {
                            if (ShapeHelper.IsPointOnGeometry(item4, unitPoint_6, CommonConstants.MeetTolerance) || ShapeHelper.IsPointOnGeometry(item4, unitPoint_5, CommonConstants.MeetTolerance))
                            {
                                flag = false;
                                break;
                            }
                        }
                        if (flag)
                        {
                            List<IDrawObject>? list4 = Method_1(list2, connectionLine1, connectionLine2, shapeData);
                            if (list4 != null)
                            {
                                ShapeHelper.ConvertCurveToArc(list4, bool0: true);
                                return CloseShapeTool.CreateCloseShapeFromShapes(list4, bool0: false)
                                    ?? throw new InvalidOperationException("A met contour must contain drawing objects.");
                            }
                        }
                        else
                        {
                            List<IDrawObject>? list5 = Method_1(list3, connectionLine1, connectionLine2, shapeData);
                            if (list5 != null)
                            {
                                ShapeHelper.ConvertCurveToArc(list5, bool0: true);
                                return CloseShapeTool.CreateCloseShapeFromShapes(list5, bool0: false)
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

        private List<IDrawObject>? Method_1(List<IDrawObject> list_0, LineTool lineTool_0, LineTool lineTool_1, ShapeData shapeData_0)
        {
            IDrawObject drawObject = list_0.First().Clone();
            IDrawObject drawObject2 = list_0.Last().Clone();
            IDrawObject drawObject3 = list_0.First();
            IDrawObject idrawObject_ = (list_0.Count == 1) ? drawObject3 : list_0.Last();
            UnitPoint unitPoint_ = UnitPoint.Null;
            UnitPoint unitPoint_2 = UnitPoint.Null;
            bool flag;
            if (!(flag = ShapeHelper.IsObjectsConnected(lineTool_0, drawObject3)))
            {
                flag = ShapeHelper.IsObjectsConnected(lineTool_0, idrawObject_);
                unitPoint_2 = ShapeHelper.GetConnectionPoint(lineTool_0, idrawObject_);
            }
            else
            {
                unitPoint_ = ShapeHelper.GetConnectionPoint(lineTool_0, drawObject3);
            }

            bool flag2;
            if (!(flag2 = ShapeHelper.IsObjectsConnected(lineTool_1, drawObject3)))
            {
                flag2 = ShapeHelper.IsObjectsConnected(lineTool_1, idrawObject_);
                unitPoint_2 = ShapeHelper.GetConnectionPoint(lineTool_1, idrawObject_);
            }
            else
            {
                unitPoint_ = ShapeHelper.GetConnectionPoint(lineTool_1, drawObject3);
            }
            if (flag && flag2)
            {
                if (!shapeData_0.ListOfRemovedObjects.IsNullOrEmpty())
                {
                    list_0.AddRange(shapeData_0.ListOfRemovedObjects);
                }
                if (!ShapeHelper.IsPointOnGeometry(shapeData_0.EffectiveObject1, drawObject.ShapeParam.Points.First(), CommonConstants.MeetTolerance) && !ShapeHelper.IsPointOnGeometry(shapeData_0.EffectiveObject1, drawObject.ShapeParam.Points.Last(), CommonConstants.MeetTolerance))
                {
                    if (ShapeHelper.IsPointOnGeometry(shapeData_0.EffectiveObject1, drawObject2.ShapeParam.Points.First(), CommonConstants.MeetTolerance) || ShapeHelper.IsPointOnGeometry(shapeData_0.EffectiveObject1, drawObject2.ShapeParam.Points.Last(), CommonConstants.MeetTolerance))
                    {
                        Method4(drawObject3, idrawObject_, MeetingPoint2, MeetingPoint1, unitPoint_, unitPoint_2);
                    }
                }
                else
                {
                    Method4(drawObject3, idrawObject_, MeetingPoint1, MeetingPoint2, unitPoint_, unitPoint_2);
                }
                if (!ShapeHelper.IsPointOnGeometry(shapeData_0.EffectiveObject2, drawObject.ShapeParam.Points.First(), CommonConstants.CheckCloseShapeTolerance) && !ShapeHelper.IsPointOnGeometry(shapeData_0.EffectiveObject2, drawObject.ShapeParam.Points.Last(), CommonConstants.CheckCloseShapeTolerance))
                {
                    if (ShapeHelper.IsPointOnGeometry(shapeData_0.EffectiveObject2, drawObject2.ShapeParam.Points.First(), CommonConstants.MeetTolerance) || ShapeHelper.IsPointOnGeometry(shapeData_0.EffectiveObject2, drawObject2.ShapeParam.Points.Last(), CommonConstants.MeetTolerance))
                    {
                        Method4(drawObject3, idrawObject_, MeetingPoint2, MeetingPoint1, unitPoint_, unitPoint_2);
                    }
                }
                else
                {
                    Method4(drawObject3, idrawObject_, MeetingPoint2, MeetingPoint1, unitPoint_, unitPoint_2);
                }
                return list_0;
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

        public void Mirror(double axisForFlip, CommonEnums.eFlipType flipType)
        {
            MeetingPoint1 = MirrorHelper.MirrorPoint(MeetingPoint1, flipType, axisForFlip);
            MeetingPoint2 = MirrorHelper.MirrorPoint(MeetingPoint2, flipType, axisForFlip);
        }

        private static void Method4(IDrawObject idrawObject_0, IDrawObject idrawObject_1, UnitPoint unitPoint_0, UnitPoint unitPoint_1, UnitPoint unitPoint_2, UnitPoint unitPoint_3)
        {
            Method6(idrawObject_0, idrawObject_1, unitPoint_0, unitPoint_1, unitPoint_2, unitPoint_3);
        }

        private static void Method6(IDrawObject idrawObject_0, IDrawObject idrawObject_1, UnitPoint unitPoint_0, UnitPoint unitPoint_1, UnitPoint unitPoint_2, UnitPoint unitPoint_3)
        {
            if (idrawObject_0 is LineTool lineTool && idrawObject_1 is LineTool lineTool2)
            {
                LineParameter lineParam = lineTool.LineParam;
                LineParameter lineParam2 = lineTool2.LineParam;
                if (lineParam.StartPoint.EqualsInPrecision4(unitPoint_2))
                {
                    lineParam.StartPoint = unitPoint_0;
                }
                else if (lineParam.EndPoint.EqualsInPrecision4(unitPoint_2))
                {
                    lineParam.EndPoint = unitPoint_0;
                }
                if (lineParam2.StartPoint.EqualsInPrecision4(unitPoint_3))
                {
                    lineParam2.StartPoint = unitPoint_1;
                }
                else if (lineParam2.EndPoint.EqualsInPrecision4(unitPoint_3))
                {
                    lineParam2.EndPoint = unitPoint_1;
                }
            }
            if ((idrawObject_0 is LineTool && idrawObject_1 is CurveTool) || (idrawObject_1 is LineTool && idrawObject_0 is CurveTool))
            {
                LineTool? lineTool3 = idrawObject_0 as LineTool;
                CurveTool? curveTool = idrawObject_1 as CurveTool;
                lineTool3 ??= idrawObject_1 as LineTool;
                curveTool ??= idrawObject_0 as CurveTool;
                CurveParameter curveParam = (curveTool ?? throw new UnreachableException("curveTool has no value.")).CurveParam;
                LineParameter lineParam3 = (lineTool3 ?? throw new UnreachableException("lineTool3 has no value.")).LineParam;
                if (idrawObject_0 is LineTool && idrawObject_1 is CurveTool)
                {
                    if (lineParam3.StartPoint.EqualsInPrecision4(unitPoint_2))
                    {
                        lineParam3.StartPoint = unitPoint_0;
                    }
                    else if (lineParam3.EndPoint.EqualsInPrecision4(unitPoint_2))
                    {
                        lineParam3.EndPoint = unitPoint_0;
                    }
                    if (curveParam.StartPoint.EqualsInPrecision4(unitPoint_3))
                    {
                        curveParam.StartPoint = unitPoint_1;
                    }
                    else if (curveParam.EndPoint.EqualsInPrecision4(unitPoint_3))
                    {
                        curveParam.EndPoint = unitPoint_1;
                    }
                }
                if (idrawObject_0 is CurveTool && idrawObject_1 is LineTool)
                {
                    if (curveParam.StartPoint.EqualsInPrecision4(unitPoint_2))
                    {
                        curveParam.StartPoint = unitPoint_0;
                    }
                    else if (curveParam.EndPoint.EqualsInPrecision4(unitPoint_2))
                    {
                        curveParam.EndPoint = unitPoint_0;
                    }
                    if (lineParam3.StartPoint.EqualsInPrecision4(unitPoint_3))
                    {
                        lineParam3.StartPoint = unitPoint_1;
                    }
                    else if (lineParam3.EndPoint.EqualsInPrecision4(unitPoint_3))
                    {
                        lineParam3.EndPoint = unitPoint_1;
                    }
                }
            }
            if (idrawObject_0 is CurveTool curveTool2 && idrawObject_1 is CurveTool curveTool3)
            {
                CurveParameter curveParam2 = curveTool2.CurveParam;
                CurveParameter curveParam3 = curveTool3.CurveParam;
                if (curveParam2.StartPoint.EqualsInPrecision4(unitPoint_2))
                {
                    curveParam2.StartPoint = unitPoint_0;
                }
                else if (curveParam2.EndPoint.EqualsInPrecision4(unitPoint_2))
                {
                    curveParam2.EndPoint = unitPoint_0;
                }
                if (curveParam2.StartPoint.EqualsInPrecision4(unitPoint_3))
                {
                    curveParam2.StartPoint = unitPoint_0;
                }
                else if (curveParam2.EndPoint.EqualsInPrecision4(unitPoint_3))
                {
                    curveParam2.EndPoint = unitPoint_0;
                }
                if (curveParam3.StartPoint.EqualsInPrecision4(unitPoint_2))
                {
                    curveParam3.StartPoint = unitPoint_1;
                }
                else if (curveParam3.EndPoint.EqualsInPrecision4(unitPoint_2))
                {
                    curveParam3.EndPoint = unitPoint_1;
                }
                if (curveParam3.StartPoint.EqualsInPrecision4(unitPoint_3))
                {
                    curveParam3.StartPoint = unitPoint_1;
                }
                else if (curveParam3.EndPoint.EqualsInPrecision4(unitPoint_3))
                {
                    curveParam3.EndPoint = unitPoint_1;
                }
            }
        }
    }
}
