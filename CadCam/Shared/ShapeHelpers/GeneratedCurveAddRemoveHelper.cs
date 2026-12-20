using System;
using System.Collections.Generic;
using System.Linq;
using SteelsCAM.CadCam.Command;

namespace SteelsCAM.CadCam.ShapeHelpers
{
    public class GeneratedCurveAddRemoveHelper
    {
        public static void AddGeneratedCurves(CAMShapeTool camshapeTool_0, double double_1)
        {
            AddGeneratedCurves(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer, double_1);
            camshapeTool_0.InvalidateOverlayGeometry();
        }

        public static void AddGeneratedCurves(CloseShapeTool closeShapeTool_0, double double_1)
        {
            if (closeShapeTool_0.CloseShapeParam.DrawingObjects.All((IDrawObject drawObject9) => drawObject9.ShapeParam.SpExtendedDistance == 0.0 && drawObject9.ShapeParam.EpExtendedDistance == 0.0))
            {
                return;
            }
            UnitPoint empty = UnitPoint.Empty;
            UnitPoint empty2 = UnitPoint.Empty;
            closeShapeTool_0.CloseShapeParam.DrawingObjects = ShapeHelper.ConvertShapesToLinesAndCurves(closeShapeTool_0.CloseShapeParam.DrawingObjects);
            closeShapeTool_0.CloseShapeParam.DrawingObjects = ShapeHelper.ArrangeShapesInContinuousOrder(closeShapeTool_0.CloseShapeParam.DrawingObjects, CommonEnums.eArc3PDirection.kCW);
            List<IDrawObject> list_ = closeShapeTool_0.CloseShapeParam.DrawingObjects;
            IEnumerable<UnitPoint> shapePoints = ShapeHelper.GetShapePoints(list_);
            IEnumerable<UnitPoint> ienumerable_ = shapePoints.First().IsEqual(shapePoints.Last()) ? shapePoints.Take(shapePoints.Count() - 1) : shapePoints;
            CommonEnums.eArc3PDirection eArc3PDirection = ShapeHelper.GetDirection(ienumerable_);
            if (eArc3PDirection == CommonEnums.eArc3PDirection.kCCW)
            {
                eArc3PDirection = CommonEnums.eArc3PDirection.kCW;
                ShapeHelper.ReverseShapes(ref list_);
            }
            List<IDrawObject> list_2 = list_.CloneWithSameId();
            CloseShapeTool closeShapeTool_1 = CloseShapeTool.CreateCloseShapeFromShapes(list_2);
            List<IDrawObject> list = list_.CloneWithSameId();
            IDrawObject idrawObject_0;
            IDrawObject idrawObject_1;
            for (int num = 0; num < list_.Count; num++)
            {
                int nextIndex = ShapeHelper.GetNextIndex(num, list_.Count);
                idrawObject_0 = list_[num];
                idrawObject_1 = list_[nextIndex];
                if (idrawObject_0.ShapeParam.EpExtendedDistance == 0.0 && idrawObject_1.ShapeParam.SpExtendedDistance == 0.0)
                {
                    continue;
                }
                if (idrawObject_0.ObjectType == CommonEnums.eShape.Line && idrawObject_1.ObjectType == CommonEnums.eShape.Line)
                {
                    UnitPoint iP = UnitPoint.Empty;
                    LineTool lineTool = (LineTool)ShapeFactory.CreateShape(CommonEnums.eShape.Line, idrawObject_0.ShapeParam);
                    LineTool lineTool2 = (LineTool)ShapeFactory.CreateShape(CommonEnums.eShape.Line, idrawObject_1.ShapeParam);
                    LineTool lineTool3 = smethod_26(lineTool.Clone() as LineTool, double_1, closeShapeTool_1);
                    LineTool lineTool4 = smethod_26(lineTool2.Clone() as LineTool, double_1, closeShapeTool_1);
                    if (lineTool3 == null || lineTool2 == null || IntersectionHelper.LineLineIntersection(lineTool3.LineParam, lineTool4.LineParam, CommonConstants.IntersectionTestTolerance, ref iP) == 0 || iP == UnitPoint.Empty)
                    {
                        continue;
                    }
                    UnitPoint unitPoint = smethod_22(LineHelper.LineAngle(lineTool.LineParam.EndPoint, lineTool.LineParam.StartPoint), lineTool.LineParam.EpExtendedDistance, lineTool.LineParam.EndPoint);
                    UnitPoint unitPoint2 = smethod_22(LineHelper.LineAngle(lineTool2.LineParam.StartPoint, lineTool2.LineParam.EndPoint), lineTool2.LineParam.SpExtendedDistance, lineTool2.LineParam.StartPoint);
                    CurveTool item = smethod_25(eArc3PDirection, iP, unitPoint, unitPoint2, double_1);
                    IDrawObject drawObject = list.Where((IDrawObject drawObject9) => drawObject9.Id == idrawObject_0.Id).FirstOrDefault();
                    IDrawObject drawObject2 = list.Where((IDrawObject drawObject9) => drawObject9.Id == idrawObject_1.Id).FirstOrDefault();
                    (drawObject as LineTool).LineParam.EndPoint = unitPoint;
                    (drawObject2 as LineTool).LineParam.StartPoint = unitPoint2;
                    drawObject.ShapeParam.EpExtendedDistance = 0.0;
                    drawObject2.ShapeParam.SpExtendedDistance = 0.0;
                    idrawObject_0.ShapeParam.EpExtendedDistance = 0.0;
                    idrawObject_1.ShapeParam.SpExtendedDistance = 0.0;
                    int index = list.IndexOf(drawObject2);
                    list.Insert(index, item);
                }
                if (idrawObject_0.ObjectType == CommonEnums.eShape.Line && idrawObject_1.ObjectType == CommonEnums.eShape.Curve)
                {
                    LineTool lineTool5 = (LineTool)ShapeFactory.CreateShape(CommonEnums.eShape.Line, idrawObject_0.ShapeParam);
                    CurveTool curveTool = (CurveTool)ShapeFactory.CreateShape(CommonEnums.eShape.Curve, idrawObject_1.ShapeParam);
                    LineTool lineTool6 = smethod_26(lineTool5.Clone() as LineTool, double_1, closeShapeTool_1);
                    CurveTool curveTool2 = smethod_27(curveTool.Clone() as CurveTool, double_1, eArc3PDirection);
                    if (lineTool6 == null || curveTool2 == null)
                    {
                        continue;
                    }
                    empty = UnitPoint.Empty;
                    empty2 = UnitPoint.Empty;
                    if (IntersectionHelper.CurveLineIntersection(curveTool2.CurveParam, lineTool6.LineParam, CommonConstants.IntersectionTestTolerance, ref empty, ref empty2) == 0)
                    {
                        continue;
                    }
                    UnitPoint unitPoint_ = empty;
                    UnitPoint unitPoint3 = smethod_22(LineHelper.LineAngle(lineTool5.LineParam.EndPoint, lineTool5.LineParam.StartPoint), lineTool5.LineParam.EpExtendedDistance, lineTool5.LineParam.EndPoint);
                    UnitPoint unitPoint4 = smethod_23(curveTool, CommonEnums.eArc3PDirection.kCW);
                    CurveTool item2 = smethod_24(eArc3PDirection, unitPoint_, unitPoint3, unitPoint4, double_1);
                    IDrawObject drawObject3 = list.Where((IDrawObject drawObject9) => drawObject9.Id == idrawObject_0.Id).FirstOrDefault();
                    IDrawObject drawObject4 = list.Where((IDrawObject drawObject9) => drawObject9.Id == idrawObject_1.Id).FirstOrDefault();
                    (drawObject3 as LineTool).LineParam.EndPoint = unitPoint3;
                    (drawObject4 as CurveTool).CurveParam.StartPoint = unitPoint4;
                    drawObject3.ShapeParam.EpExtendedDistance = 0.0;
                    drawObject4.ShapeParam.SpExtendedDistance = 0.0;
                    idrawObject_0.ShapeParam.EpExtendedDistance = 0.0;
                    idrawObject_1.ShapeParam.SpExtendedDistance = 0.0;
                    int index2 = list.IndexOf(drawObject4);
                    list.Insert(index2, item2);
                }
                if (idrawObject_0.ObjectType == CommonEnums.eShape.Curve && idrawObject_1.ObjectType == CommonEnums.eShape.Line)
                {
                    CurveTool curveTool3 = (CurveTool)ShapeFactory.CreateShape(CommonEnums.eShape.Curve, idrawObject_0.ShapeParam);
                    LineTool lineTool7 = (LineTool)ShapeFactory.CreateShape(CommonEnums.eShape.Line, idrawObject_1.ShapeParam);
                    CurveTool curveTool4 = smethod_27(curveTool3.Clone() as CurveTool, double_1, eArc3PDirection);
                    LineTool lineTool8 = smethod_26(lineTool7.Clone() as LineTool, double_1, closeShapeTool_1);
                    if (curveTool4 == null || lineTool8 == null)
                    {
                        continue;
                    }
                    empty = UnitPoint.Empty;
                    empty2 = UnitPoint.Empty;
                    if (IntersectionHelper.CurveLineIntersection(curveTool4.CurveParam, lineTool8.LineParam, CommonConstants.IntersectionTestTolerance, ref empty, ref empty2) == 0)
                    {
                        continue;
                    }
                    UnitPoint unitPoint_2 = empty;
                    UnitPoint unitPoint5 = smethod_23(curveTool3, CommonEnums.eArc3PDirection.kCCW);
                    UnitPoint unitPoint6 = smethod_22(LineHelper.LineAngle(lineTool7.LineParam.StartPoint, lineTool7.LineParam.EndPoint), lineTool7.LineParam.SpExtendedDistance, lineTool7.LineParam.StartPoint);
                    CurveTool item3 = smethod_24(eArc3PDirection, unitPoint_2, unitPoint5, unitPoint6, double_1);
                    IDrawObject drawObject5 = list.Where((IDrawObject drawObject9) => drawObject9.Id == idrawObject_0.Id).FirstOrDefault();
                    IDrawObject drawObject6 = list.Where((IDrawObject drawObject9) => drawObject9.Id == idrawObject_1.Id).FirstOrDefault();
                    (drawObject5 as CurveTool).CurveParam.EndPoint = unitPoint5;
                    (drawObject6 as LineTool).LineParam.StartPoint = unitPoint6;
                    drawObject5.ShapeParam.EpExtendedDistance = 0.0;
                    drawObject6.ShapeParam.SpExtendedDistance = 0.0;
                    idrawObject_0.ShapeParam.EpExtendedDistance = 0.0;
                    idrawObject_1.ShapeParam.SpExtendedDistance = 0.0;
                    int index3 = list.IndexOf(drawObject6);
                    list.Insert(index3, item3);
                }
                if (idrawObject_0.ObjectType != CommonEnums.eShape.Curve || idrawObject_1.ObjectType != CommonEnums.eShape.Curve)
                {
                    continue;
                }
                CurveTool curveTool5 = (CurveTool)ShapeFactory.CreateShape(CommonEnums.eShape.Curve, idrawObject_0.ShapeParam);
                CurveTool curveTool6 = (CurveTool)ShapeFactory.CreateShape(CommonEnums.eShape.Curve, idrawObject_1.ShapeParam);
                CurveTool curveTool7 = smethod_27(curveTool5.Clone() as CurveTool, double_1, eArc3PDirection);
                CurveTool curveTool8 = smethod_27(curveTool6.Clone() as CurveTool, double_1, eArc3PDirection);
                if (curveTool7 == null || curveTool8 == null)
                {
                    continue;
                }
                empty = UnitPoint.Empty;
                empty2 = UnitPoint.Empty;
                if (IntersectionHelper.CurveCurveIntersection(curveTool7.CurveParam, curveTool8.CurveParam, CommonConstants.IntersectionTestTolerance, ref empty, ref empty2) != 0)
                {
                    UnitPoint unitPoint_3 = empty;
                    UnitPoint unitPoint7 = smethod_23(curveTool5, CommonEnums.eArc3PDirection.kCCW);
                    UnitPoint unitPoint8 = smethod_23(curveTool6, CommonEnums.eArc3PDirection.kCW);
                    CurveTool item4 = smethod_24(eArc3PDirection, unitPoint_3, unitPoint7, unitPoint8, double_1);
                    IDrawObject drawObject7 = list.Where((IDrawObject drawObject9) => drawObject9.Id == idrawObject_0.Id).FirstOrDefault();
                    IDrawObject drawObject8 = list.Where((IDrawObject drawObject9) => drawObject9.Id == idrawObject_1.Id).FirstOrDefault();
                    (drawObject7 as CurveTool).CurveParam.EndPoint = unitPoint7;
                    (drawObject8 as CurveTool).CurveParam.StartPoint = unitPoint8;
                    drawObject7.ShapeParam.EpExtendedDistance = 0.0;
                    drawObject8.ShapeParam.SpExtendedDistance = 0.0;
                    idrawObject_0.ShapeParam.EpExtendedDistance = 0.0;
                    idrawObject_1.ShapeParam.SpExtendedDistance = 0.0;
                    int index4 = list.IndexOf(drawObject8);
                    list.Insert(index4, item4);
                }
            }
            if (list == null || list.Count <= 0)
            {
                return;
            }
            List<IDrawObject> list2 = new();
            list = ShapeHelper.ArrangeShapesInContinuousOrder(list, eArc3PDirection);
            foreach (IDrawObject item6 in list)
            {
                if (item6.ObjectType == CommonEnums.eShape.Curve)
                {
                    ArcTool item5 = ArcHelper.ConvertCurveToArc(item6 as CurveTool);
                    list2.Add(item5);
                }
                else
                {
                    list2.Add(item6);
                }
            }
            closeShapeTool_0.CloseShapeParam.DrawingObjects.Clear();
            closeShapeTool_0.CloseShapeParam.DrawingObjects.AddRange(list2);
            CutEdgeNotCutEdgeHelper.smethod_15(closeShapeTool_0);
        }

        public static void AddGeneratedCurvesExtended(CloseShapeTool closeShapeTool_0, double double_1)
        {
            if (closeShapeTool_0.CloseShapeParam.DrawingObjects.All((IDrawObject drawObject9) => drawObject9.ShapeParam.SpExtendedDistance == 0.0 && drawObject9.ShapeParam.EpExtendedDistance == 0.0))
            {
                return;
            }
            UnitPoint empty = UnitPoint.Empty;
            UnitPoint empty2 = UnitPoint.Empty;
            closeShapeTool_0.CloseShapeParam.DrawingObjects = ShapeHelper.ArrangeShapesInContinuousOrder(closeShapeTool_0.CloseShapeParam.DrawingObjects, CommonEnums.eArc3PDirection.kCW, bool_0: true);
            List<IDrawObject> list_ = closeShapeTool_0.CloseShapeParam.DrawingObjects;
            IEnumerable<UnitPoint> shapePoints = ShapeHelper.GetShapePoints(list_);
            IEnumerable<UnitPoint> ienumerable_ = shapePoints.First().IsEqual(shapePoints.Last()) ? shapePoints.Take(shapePoints.Count() - 1) : shapePoints;
            CommonEnums.eArc3PDirection eArc3PDirection = ShapeHelper.GetDirection(ienumerable_);
            if (eArc3PDirection == CommonEnums.eArc3PDirection.kCCW)
            {
                eArc3PDirection = CommonEnums.eArc3PDirection.kCW;
                ShapeHelper.ReverseShapes(ref list_);
            }
            List<IDrawObject> list_2 = list_.CloneWithSameId();
            CloseShapeTool closeShapeTool_1 = CloseShapeTool.CreateCloseShapeFromShapes(list_2);
            List<IDrawObject> list = list_.CloneWithSameId();
            List<IDrawObject> collection = list_.CloneWithSameId();
            list_.RemoveAll((IDrawObject drawObject9) => drawObject9.ShapeParam.IsReplacementObject);
            list.RemoveAll((IDrawObject drawObject9) => drawObject9.ShapeParam.IsReplacementObject);
            IDrawObject idrawObject_0;
            IDrawObject idrawObject_1;
            for (int num = 0; num < list_.Count; num++)
            {
                int nextIndex = ShapeHelper.GetNextIndex(num, list_.Count);
                idrawObject_0 = list_[num];
                idrawObject_1 = list_[nextIndex];
                if (idrawObject_0.ShapeParam.EpExtendedDistance == 0.0 && idrawObject_1.ShapeParam.SpExtendedDistance == 0.0)
                {
                    continue;
                }
                if (idrawObject_0.ObjectType == CommonEnums.eShape.Line && idrawObject_1.ObjectType == CommonEnums.eShape.Line)
                {
                    UnitPoint iP = UnitPoint.Empty;
                    LineTool lineTool = (LineTool)ShapeFactory.CreateShape(CommonEnums.eShape.Line, idrawObject_0.ShapeParam);
                    LineTool lineTool2 = (LineTool)ShapeFactory.CreateShape(CommonEnums.eShape.Line, idrawObject_1.ShapeParam);
                    LineTool lineTool3 = smethod_26(lineTool.Clone() as LineTool, double_1, closeShapeTool_1);
                    LineTool lineTool4 = smethod_26(lineTool2.Clone() as LineTool, double_1, closeShapeTool_1);
                    if (lineTool3 == null || lineTool2 == null || IntersectionHelper.LineLineIntersection(lineTool3.LineParam, lineTool4.LineParam, CommonConstants.IntersectionTestTolerance, ref iP) == 0 || iP == UnitPoint.Empty)
                    {
                        continue;
                    }
                    UnitPoint unitPoint = smethod_22(LineHelper.LineAngle(lineTool.LineParam.EndPoint, lineTool.LineParam.StartPoint), lineTool.LineParam.EpExtendedDistance, lineTool.LineParam.EndPoint);
                    UnitPoint unitPoint2 = smethod_22(LineHelper.LineAngle(lineTool2.LineParam.StartPoint, lineTool2.LineParam.EndPoint), lineTool2.LineParam.SpExtendedDistance, lineTool2.LineParam.StartPoint);
                    CurveTool item = smethod_25(eArc3PDirection, iP, unitPoint, unitPoint2, double_1);
                    IDrawObject drawObject = list.Where((IDrawObject drawObject9) => drawObject9.Id == idrawObject_0.Id).FirstOrDefault();
                    IDrawObject drawObject2 = list.Where((IDrawObject drawObject9) => drawObject9.Id == idrawObject_1.Id).FirstOrDefault();
                    (drawObject as LineTool).LineParam.EndPoint = unitPoint;
                    (drawObject2 as LineTool).LineParam.StartPoint = unitPoint2;
                    drawObject.ShapeParam.EpExtendedDistance = 0.0;
                    drawObject2.ShapeParam.SpExtendedDistance = 0.0;
                    idrawObject_0.ShapeParam.EpExtendedDistance = 0.0;
                    idrawObject_1.ShapeParam.SpExtendedDistance = 0.0;
                    int index = list.IndexOf(drawObject2);
                    list.Insert(index, item);
                }
                if (idrawObject_0.ObjectType == CommonEnums.eShape.Line && idrawObject_1.ObjectType == CommonEnums.eShape.Curve)
                {
                    LineTool lineTool5 = (LineTool)ShapeFactory.CreateShape(CommonEnums.eShape.Line, idrawObject_0.ShapeParam);
                    CurveTool curveTool = (CurveTool)ShapeFactory.CreateShape(CommonEnums.eShape.Curve, idrawObject_1.ShapeParam);
                    LineTool lineTool6 = smethod_26(lineTool5.Clone() as LineTool, double_1, closeShapeTool_1);
                    CurveTool curveTool2 = smethod_27(curveTool.Clone() as CurveTool, double_1, eArc3PDirection);
                    if (lineTool6 == null || curveTool2 == null)
                    {
                        continue;
                    }
                    empty = UnitPoint.Empty;
                    empty2 = UnitPoint.Empty;
                    if (IntersectionHelper.CurveLineIntersection(curveTool2.CurveParam, lineTool6.LineParam, CommonConstants.IntersectionTestTolerance, ref empty, ref empty2) == 0)
                    {
                        continue;
                    }
                    UnitPoint unitPoint_ = empty;
                    UnitPoint unitPoint3 = smethod_22(LineHelper.LineAngle(lineTool5.LineParam.EndPoint, lineTool5.LineParam.StartPoint), lineTool5.LineParam.EpExtendedDistance, lineTool5.LineParam.EndPoint);
                    UnitPoint unitPoint4 = smethod_23(curveTool, CommonEnums.eArc3PDirection.kCW);
                    CurveTool item2 = smethod_24(eArc3PDirection, unitPoint_, unitPoint3, unitPoint4, double_1);
                    IDrawObject drawObject3 = list.Where((IDrawObject drawObject9) => drawObject9.Id == idrawObject_0.Id).FirstOrDefault();
                    IDrawObject drawObject4 = list.Where((IDrawObject drawObject9) => drawObject9.Id == idrawObject_1.Id).FirstOrDefault();
                    (drawObject3 as LineTool).LineParam.EndPoint = unitPoint3;
                    (drawObject4 as CurveTool).CurveParam.StartPoint = unitPoint4;
                    drawObject3.ShapeParam.EpExtendedDistance = 0.0;
                    drawObject4.ShapeParam.SpExtendedDistance = 0.0;
                    idrawObject_0.ShapeParam.EpExtendedDistance = 0.0;
                    idrawObject_1.ShapeParam.SpExtendedDistance = 0.0;
                    int index2 = list.IndexOf(drawObject4);
                    list.Insert(index2, item2);
                }
                if (idrawObject_0.ObjectType == CommonEnums.eShape.Curve && idrawObject_1.ObjectType == CommonEnums.eShape.Line)
                {
                    CurveTool curveTool3 = (CurveTool)ShapeFactory.CreateShape(CommonEnums.eShape.Curve, idrawObject_0.ShapeParam);
                    LineTool lineTool7 = (LineTool)ShapeFactory.CreateShape(CommonEnums.eShape.Line, idrawObject_1.ShapeParam);
                    CurveTool curveTool4 = smethod_27(curveTool3.Clone() as CurveTool, double_1, eArc3PDirection);
                    LineTool lineTool8 = smethod_26(lineTool7.Clone() as LineTool, double_1, closeShapeTool_1);
                    if (curveTool4 == null || lineTool8 == null)
                    {
                        continue;
                    }
                    empty = UnitPoint.Empty;
                    empty2 = UnitPoint.Empty;
                    if (IntersectionHelper.CurveLineIntersection(curveTool4.CurveParam, lineTool8.LineParam, CommonConstants.IntersectionTestTolerance, ref empty, ref empty2) == 0)
                    {
                        continue;
                    }
                    UnitPoint unitPoint_2 = empty;
                    UnitPoint unitPoint5 = smethod_23(curveTool3, CommonEnums.eArc3PDirection.kCCW);
                    UnitPoint unitPoint6 = smethod_22(LineHelper.LineAngle(lineTool7.LineParam.StartPoint, lineTool7.LineParam.EndPoint), lineTool7.LineParam.SpExtendedDistance, lineTool7.LineParam.StartPoint);
                    CurveTool item3 = smethod_24(eArc3PDirection, unitPoint_2, unitPoint5, unitPoint6, double_1);
                    IDrawObject drawObject5 = list.Where((IDrawObject drawObject9) => drawObject9.Id == idrawObject_0.Id).FirstOrDefault();
                    IDrawObject drawObject6 = list.Where((IDrawObject drawObject9) => drawObject9.Id == idrawObject_1.Id).FirstOrDefault();
                    (drawObject5 as CurveTool).CurveParam.EndPoint = unitPoint5;
                    (drawObject6 as LineTool).LineParam.StartPoint = unitPoint6;
                    drawObject5.ShapeParam.EpExtendedDistance = 0.0;
                    drawObject6.ShapeParam.SpExtendedDistance = 0.0;
                    idrawObject_0.ShapeParam.EpExtendedDistance = 0.0;
                    idrawObject_1.ShapeParam.SpExtendedDistance = 0.0;
                    int index3 = list.IndexOf(drawObject6);
                    list.Insert(index3, item3);
                }
                if (idrawObject_0.ObjectType != CommonEnums.eShape.Curve || idrawObject_1.ObjectType != CommonEnums.eShape.Curve)
                {
                    continue;
                }
                CurveTool curveTool5 = (CurveTool)ShapeFactory.CreateShape(CommonEnums.eShape.Curve, idrawObject_0.ShapeParam);
                CurveTool curveTool6 = (CurveTool)ShapeFactory.CreateShape(CommonEnums.eShape.Curve, idrawObject_1.ShapeParam);
                CurveTool curveTool7 = smethod_27(curveTool5.Clone() as CurveTool, double_1, eArc3PDirection);
                CurveTool curveTool8 = smethod_27(curveTool6.Clone() as CurveTool, double_1, eArc3PDirection);
                if (curveTool7 == null || curveTool8 == null)
                {
                    continue;
                }
                empty = UnitPoint.Empty;
                empty2 = UnitPoint.Empty;
                if (IntersectionHelper.CurveCurveIntersection(curveTool7.CurveParam, curveTool8.CurveParam, CommonConstants.IntersectionTestTolerance, ref empty, ref empty2) != 0)
                {
                    UnitPoint unitPoint_3 = empty;
                    UnitPoint unitPoint7 = smethod_23(curveTool5, CommonEnums.eArc3PDirection.kCCW);
                    UnitPoint unitPoint8 = smethod_23(curveTool6, CommonEnums.eArc3PDirection.kCW);
                    CurveTool item4 = smethod_24(eArc3PDirection, unitPoint_3, unitPoint7, unitPoint8, double_1);
                    IDrawObject drawObject7 = list.Where((IDrawObject drawObject9) => drawObject9.Id == idrawObject_0.Id).FirstOrDefault();
                    IDrawObject drawObject8 = list.Where((IDrawObject drawObject9) => drawObject9.Id == idrawObject_1.Id).FirstOrDefault();
                    (drawObject7 as CurveTool).CurveParam.EndPoint = unitPoint7;
                    (drawObject8 as CurveTool).CurveParam.StartPoint = unitPoint8;
                    drawObject7.ShapeParam.EpExtendedDistance = 0.0;
                    drawObject8.ShapeParam.SpExtendedDistance = 0.0;
                    idrawObject_0.ShapeParam.EpExtendedDistance = 0.0;
                    idrawObject_1.ShapeParam.SpExtendedDistance = 0.0;
                    int index4 = list.IndexOf(drawObject8);
                    list.Insert(index4, item4);
                }
            }
            if (list != null && list.Count > 0)
            {
                List<IDrawObject> list2 = new();
                list = ShapeHelper.ArrangeShapesInContinuousOrder(list, eArc3PDirection);
                foreach (IDrawObject item6 in list)
                {
                    if (item6.ObjectType == CommonEnums.eShape.Curve)
                    {
                        ArcTool item5 = ArcHelper.ConvertCurveToArc(item6 as CurveTool);
                        list2.Add(item5);
                    }
                    else
                    {
                        list2.Add(item6);
                    }
                }
                closeShapeTool_0.CloseShapeParam.DrawingObjects.Clear();
                closeShapeTool_0.CloseShapeParam.DrawingObjects.AddRange(list2);
            }
            else
            {
                closeShapeTool_0.CloseShapeParam.DrawingObjects.Clear();
                closeShapeTool_0.CloseShapeParam.DrawingObjects.AddRange(collection);
            }
        }

        public static void RemoveGeneratedCurves(CAMShapeTool camshapeTool_0)
        {
            RemoveGeneratedCurves(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer);
            camshapeTool_0.InvalidateOverlayGeometry();
        }

        public static void RemoveGeneratedCurves(CloseShapeTool closeShapeTool_0)
        {
            if (closeShapeTool_0 != null && smethod_0(closeShapeTool_0.CloseShapeParam.DrawingObjects))
            {
                closeShapeTool_0.InvalidateContourRegion();
            }
        }

        public static void RemoveGeneratedObjects(List<IDrawObject> list_0)
        {
            if (list_0.IsNullOrEmpty())
            {
                return;
            }
            for (int i = 0; i < list_0.Count; i++)
            {
                if (list_0[i].ShapeParam.IsGeneratedObject())
                {
                    list_0.RemoveAt(i);
                    i--;
                }
            }
        }

        private static bool smethod_0(List<IDrawObject> list_0)
        {
            new List<IDrawObject>();
            List<IDrawObject> list = new();
            for (int i = 0; i < list_0.Count; i++)
            {
                if (!list_0[i].ShapeParam.IsGeneratedObject() || (list_0[i].ObjectType != CommonEnums.eShape.Curve && list_0[i].ObjectType != CommonEnums.eShape.Arc))
                {
                    continue;
                }
                int num = i;
                int index = (num + 1 != list_0.Count) ? (num + 1) : 0;
                int index2 = (num - 1 < 0) ? (list_0.Count - 1) : (num - 1);
                CurveTool idrawObject_ = (list_0[i].ObjectType == CommonEnums.eShape.Curve) ? (list_0[num].Clone() as CurveTool) : ArcHelper.ConvertArcToCurve(list_0[num].Clone() as ArcTool);
                IDrawObject drawObject = list_0[index].Clone();
                IDrawObject drawObject2 = list_0[index2].Clone();
                if (drawObject2.ObjectType == CommonEnums.eShape.Line && drawObject.ObjectType == CommonEnums.eShape.Line)
                {
                    LineTool lineTool = drawObject2 as LineTool;
                    LineTool lineTool2 = drawObject as LineTool;
                    if (CommonCutGuideHelper.CheckLinesAreParallelBasedOnGapDifference(lineTool, lineTool2))
                    {
                        continue;
                    }
                    smethod_28(lineTool, idrawObject_, lineTool2);
                    UnitPoint unitPoint = LineHelper.LinesIntersectPoint(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint, lineTool2.LineParam.StartPoint, lineTool2.LineParam.EndPoint, bool_0: true, bool_1: true);
                    if (unitPoint != UnitPoint.Empty)
                    {
                        UnitPoint unitPoint_ = (PointHelper.Distance(lineTool.LineParam.StartPoint, unitPoint) < PointHelper.Distance(lineTool.LineParam.EndPoint, unitPoint)) ? lineTool.LineParam.StartPoint : lineTool.LineParam.EndPoint;
                        UnitPoint unitPoint_2 = (PointHelper.Distance(lineTool2.LineParam.StartPoint, unitPoint) < PointHelper.Distance(lineTool2.LineParam.EndPoint, unitPoint)) ? lineTool2.LineParam.StartPoint : lineTool2.LineParam.EndPoint;
                        if (PointHelper.Distance(unitPoint_, unitPoint) > lineTool.LineParam.Length || PointHelper.Distance(unitPoint_2, unitPoint) > lineTool2.LineParam.Length)
                        {
                            continue;
                        }
                        UnitPoint unitPoint2 = unitPoint;
                        UnitPoint connectionPoint = ShapeHelper.GetConnectionPoint(lineTool, idrawObject_, CommonConstants.CamCorrectCountourTolerance);
                        if (connectionPoint != UnitPoint.Empty)
                        {
                            bool flag;
                            UnitPoint unitPoint_3 = (flag = ShapeHelper.smethod_66(lineTool, connectionPoint)) ? unitPoint2 : connectionPoint;
                            UnitPoint unitPoint_4 = flag ? connectionPoint : unitPoint2;
                            LineTool lineTool3 = list_0[index2] as LineTool;
                            if (flag)
                            {
                                lineTool3.LineParam.SpExtendedDistance = PointHelper.Distance(unitPoint_3, unitPoint_4);
                                lineTool3.LineParam.StartPoint = unitPoint2;
                            }
                            else
                            {
                                lineTool3.LineParam.EpExtendedDistance = PointHelper.Distance(unitPoint_3, unitPoint_4);
                                lineTool3.LineParam.EndPoint = unitPoint2;
                            }
                        }
                        connectionPoint = ShapeHelper.GetConnectionPoint(lineTool2, idrawObject_, CommonConstants.CamCorrectCountourTolerance);
                        if (connectionPoint != UnitPoint.Empty)
                        {
                            bool flag2;
                            UnitPoint unitPoint_5 = (flag2 = ShapeHelper.smethod_66(lineTool2, connectionPoint)) ? unitPoint2 : connectionPoint;
                            UnitPoint unitPoint_6 = flag2 ? connectionPoint : unitPoint2;
                            LineTool lineTool4 = list_0[index] as LineTool;
                            if (flag2)
                            {
                                lineTool4.LineParam.SpExtendedDistance = PointHelper.Distance(unitPoint_5, unitPoint_6);
                                lineTool4.LineParam.StartPoint = unitPoint2;
                            }
                            else
                            {
                                lineTool4.LineParam.EpExtendedDistance = PointHelper.Distance(unitPoint_5, unitPoint_6);
                                lineTool4.LineParam.EndPoint = unitPoint2;
                            }
                        }
                    }
                    list.Add(list_0[num]);
                }
                if ((drawObject2.ObjectType == CommonEnums.eShape.Arc || drawObject2.ObjectType == CommonEnums.eShape.Curve) && drawObject.ObjectType == CommonEnums.eShape.Line)
                {
                    UnitPoint unitPoint_7 = UnitPoint.Empty;
                    UnitPoint unitPoint_8 = UnitPoint.Empty;
                    CurveTool curveTool = (drawObject2.ObjectType == CommonEnums.eShape.Arc) ? ArcHelper.ConvertArcToCurve(drawObject2 as ArcTool) : (drawObject2 as CurveTool);
                    LineTool lineTool5 = drawObject as LineTool;
                    smethod_28(curveTool, idrawObject_, lineTool5);
                    if (IntersectionHelper.CurveLineIntersection(curveTool, lineTool5, ref unitPoint_7, ref unitPoint_8, bool_0: false) != 0 && unitPoint_7 != UnitPoint.Empty)
                    {
                        UnitPoint unitPoint3 = IntersectionHelper.smethod_3(lineTool5, curveTool, unitPoint_7, unitPoint_8, bool_0: false);
                        if (!smethod_29(lineTool5, curveTool, unitPoint3))
                        {
                            unitPoint3 = UnitPoint.Empty;
                        }
                        if (unitPoint3 == UnitPoint.Empty)
                        {
                            continue;
                        }
                        UnitPoint connectionPoint2 = ShapeHelper.GetConnectionPoint(curveTool, idrawObject_, CommonConstants.CamCorrectCountourTolerance);
                        if (connectionPoint2 != UnitPoint.Empty)
                        {
                            if (drawObject2.ObjectType == CommonEnums.eShape.Arc)
                            {
                                ArcTool idrawObject_2 = drawObject2 as ArcTool;
                                bool flag3;
                                UnitPoint unitPoint_9 = (flag3 = ShapeHelper.smethod_66(idrawObject_2, connectionPoint2)) ? unitPoint3 : connectionPoint2;
                                UnitPoint unitPoint_10 = flag3 ? connectionPoint2 : unitPoint3;
                                ArcTool arcTool = list_0[index2] as ArcTool;
                                if (flag3)
                                {
                                    arcTool.ArcParam.SpExtendedDistance = smethod_21(unitPoint_9, unitPoint_10, arcTool.ArcParam.CenterPoint, arcTool.ArcParam.Radius, arcTool.ArcParam.Direction, arcTool.ObjectType);
                                    arcTool.ArcParam.StartPoint = unitPoint3;
                                }
                                else
                                {
                                    arcTool.ArcParam.EpExtendedDistance = smethod_21(unitPoint_9, unitPoint_10, arcTool.ArcParam.CenterPoint, arcTool.ArcParam.Radius, arcTool.ArcParam.Direction, arcTool.ObjectType);
                                    arcTool.ArcParam.EndPoint = unitPoint3;
                                }
                            }
                            else
                            {
                                bool flag4;
                                UnitPoint unitPoint_11 = (flag4 = ShapeHelper.smethod_66(curveTool, connectionPoint2)) ? unitPoint3 : connectionPoint2;
                                UnitPoint unitPoint_12 = flag4 ? connectionPoint2 : unitPoint3;
                                CurveTool curveTool2 = list_0[index2] as CurveTool;
                                if (flag4)
                                {
                                    curveTool2.CurveParam.SpExtendedDistance = smethod_21(unitPoint_11, unitPoint_12, curveTool2.CurveParam.CenterPoint, curveTool2.CurveParam.Radius, curveTool2.CurveParam.Direction, curveTool2.ObjectType);
                                    curveTool2.CurveParam.StartPoint = unitPoint3;
                                }
                                else
                                {
                                    curveTool2.CurveParam.EpExtendedDistance = smethod_21(unitPoint_11, unitPoint_12, curveTool2.CurveParam.CenterPoint, curveTool2.CurveParam.Radius, curveTool2.CurveParam.Direction, curveTool2.ObjectType);
                                    curveTool2.CurveParam.EndPoint = unitPoint3;
                                }
                            }
                        }
                        connectionPoint2 = ShapeHelper.GetConnectionPoint(lineTool5, idrawObject_, CommonConstants.CamCorrectCountourTolerance);
                        if (connectionPoint2 != UnitPoint.Empty)
                        {
                            bool flag5;
                            UnitPoint unitPoint_13 = (flag5 = ShapeHelper.smethod_66(lineTool5, connectionPoint2)) ? unitPoint3 : connectionPoint2;
                            UnitPoint unitPoint_14 = flag5 ? connectionPoint2 : unitPoint3;
                            LineTool lineTool6 = list_0[index] as LineTool;
                            if (flag5)
                            {
                                lineTool6.LineParam.SpExtendedDistance = PointHelper.Distance(unitPoint_13, unitPoint_14);
                                lineTool6.LineParam.StartPoint = unitPoint3;
                            }
                            else
                            {
                                lineTool6.LineParam.EpExtendedDistance = PointHelper.Distance(unitPoint_13, unitPoint_14);
                                lineTool6.LineParam.EndPoint = unitPoint3;
                            }
                        }
                        list.Add(list_0[num]);
                    }
                }
                if ((drawObject.ObjectType == CommonEnums.eShape.Arc || drawObject.ObjectType == CommonEnums.eShape.Curve) && drawObject2.ObjectType == CommonEnums.eShape.Line)
                {
                    UnitPoint unitPoint_15 = UnitPoint.Empty;
                    UnitPoint unitPoint_16 = UnitPoint.Empty;
                    CurveTool curveTool3 = (drawObject.ObjectType == CommonEnums.eShape.Arc) ? ArcHelper.ConvertArcToCurve(drawObject as ArcTool) : (drawObject as CurveTool);
                    LineTool lineTool7 = drawObject2 as LineTool;
                    smethod_28(lineTool7, idrawObject_, curveTool3);
                    if (IntersectionHelper.CurveLineIntersection(curveTool3, lineTool7, ref unitPoint_15, ref unitPoint_16, bool_0: true) != 0 && unitPoint_15 != UnitPoint.Empty)
                    {
                        UnitPoint unitPoint4 = IntersectionHelper.smethod_3(lineTool7, curveTool3, unitPoint_15, unitPoint_16, bool_0: true);
                        if (!smethod_29(lineTool7, curveTool3, unitPoint4))
                        {
                            unitPoint4 = UnitPoint.Empty;
                        }
                        if (unitPoint4 == UnitPoint.Empty)
                        {
                            continue;
                        }
                        UnitPoint connectionPoint3 = ShapeHelper.GetConnectionPoint(lineTool7, idrawObject_, CommonConstants.CamCorrectCountourTolerance);
                        if (connectionPoint3 != UnitPoint.Empty)
                        {
                            bool flag6;
                            UnitPoint unitPoint_17 = (flag6 = ShapeHelper.smethod_66(lineTool7, connectionPoint3)) ? unitPoint4 : connectionPoint3;
                            UnitPoint unitPoint_18 = flag6 ? connectionPoint3 : unitPoint4;
                            LineTool lineTool8 = list_0[index2] as LineTool;
                            if (flag6)
                            {
                                lineTool8.LineParam.SpExtendedDistance = PointHelper.Distance(unitPoint_17, unitPoint_18);
                                lineTool8.LineParam.StartPoint = unitPoint4;
                            }
                            else
                            {
                                lineTool8.LineParam.EpExtendedDistance = PointHelper.Distance(unitPoint_17, unitPoint_18);
                                lineTool8.LineParam.EndPoint = unitPoint4;
                            }
                        }
                        connectionPoint3 = ShapeHelper.GetConnectionPoint(curveTool3, idrawObject_, CommonConstants.CamCorrectCountourTolerance);
                        if (connectionPoint3 != UnitPoint.Empty)
                        {
                            if (drawObject.ObjectType == CommonEnums.eShape.Arc)
                            {
                                ArcTool idrawObject_3 = drawObject as ArcTool;
                                bool flag7;
                                UnitPoint unitPoint_19 = (flag7 = ShapeHelper.smethod_66(idrawObject_3, connectionPoint3)) ? unitPoint4 : connectionPoint3;
                                UnitPoint unitPoint_20 = flag7 ? connectionPoint3 : unitPoint4;
                                ArcTool arcTool2 = list_0[index] as ArcTool;
                                if (flag7)
                                {
                                    arcTool2.ArcParam.SpExtendedDistance = smethod_21(unitPoint_19, unitPoint_20, arcTool2.ArcParam.CenterPoint, arcTool2.ArcParam.Radius, arcTool2.ArcParam.Direction, arcTool2.ObjectType);
                                    arcTool2.ArcParam.StartPoint = unitPoint4;
                                }
                                else
                                {
                                    arcTool2.ArcParam.EpExtendedDistance = smethod_21(unitPoint_19, unitPoint_20, arcTool2.ArcParam.CenterPoint, arcTool2.ArcParam.Radius, arcTool2.ArcParam.Direction, arcTool2.ObjectType);
                                    arcTool2.ArcParam.EndPoint = unitPoint4;
                                }
                            }
                            else
                            {
                                bool flag8;
                                UnitPoint unitPoint_21 = (flag8 = ShapeHelper.smethod_66(curveTool3, connectionPoint3)) ? unitPoint4 : connectionPoint3;
                                UnitPoint unitPoint_22 = flag8 ? connectionPoint3 : unitPoint4;
                                CurveTool curveTool4 = list_0[index] as CurveTool;
                                if (flag8)
                                {
                                    curveTool4.CurveParam.SpExtendedDistance = smethod_21(unitPoint_21, unitPoint_22, curveTool4.CurveParam.CenterPoint, curveTool4.CurveParam.Radius, curveTool4.CurveParam.Direction, curveTool4.ObjectType);
                                    curveTool4.CurveParam.StartPoint = unitPoint4;
                                }
                                else
                                {
                                    curveTool4.CurveParam.EpExtendedDistance = smethod_21(unitPoint_21, unitPoint_22, curveTool4.CurveParam.CenterPoint, curveTool4.CurveParam.Radius, curveTool4.CurveParam.Direction, curveTool4.ObjectType);
                                    curveTool4.CurveParam.EndPoint = unitPoint4;
                                }
                            }
                        }
                        list.Add(list_0[num]);
                    }
                }
                if ((drawObject2.ObjectType != CommonEnums.eShape.Arc && drawObject2.ObjectType != CommonEnums.eShape.Curve) || (drawObject.ObjectType != CommonEnums.eShape.Arc && drawObject.ObjectType != CommonEnums.eShape.Curve))
                {
                    continue;
                }
                UnitPoint unitPoint_23 = UnitPoint.Empty;
                UnitPoint unitPoint_24 = UnitPoint.Empty;
                CurveTool curveTool5 = (drawObject2.ObjectType == CommonEnums.eShape.Arc) ? ArcHelper.ConvertArcToCurve(drawObject2 as ArcTool) : (drawObject2 as CurveTool);
                CurveTool curveTool6 = (drawObject.ObjectType == CommonEnums.eShape.Arc) ? ArcHelper.ConvertArcToCurve(drawObject as ArcTool) : (drawObject as CurveTool);
                smethod_28(curveTool5, idrawObject_, curveTool6);
                if (IntersectionHelper.CurveCurveIntersectionByConsideringCircles(curveTool5, curveTool6, ref unitPoint_23, ref unitPoint_24) == 0 || !(unitPoint_23 != UnitPoint.Empty))
                {
                    continue;
                }
                UnitPoint unitPoint5 = unitPoint_23;
                if (ShapeHelper.IsObjectsConnected(curveTool5, curveTool6))
                {
                    double double_ = 0.01;
                    UnitPoint connectionPoint4 = ShapeHelper.GetConnectionPoint(curveTool5, curveTool6, CommonConstants.CamCorrectCountourTolerance);
                    if (connectionPoint4 != UnitPoint.Empty)
                    {
                        if (unitPoint_23.EqualsInPrecision(connectionPoint4, double_) && !unitPoint_24.EqualsInPrecision(connectionPoint4, double_))
                        {
                            unitPoint5 = unitPoint_24;
                        }
                        else if (unitPoint_24.EqualsInPrecision(connectionPoint4, double_) && !unitPoint_24.EqualsInPrecision(connectionPoint4, double_))
                        {
                            unitPoint5 = unitPoint_23;
                        }
                    }
                    else
                    {
                        unitPoint5 = IntersectionHelper.smethod_4(curveTool5, curveTool6, unitPoint_23, unitPoint_24);
                    }
                }
                else
                {
                    unitPoint5 = IntersectionHelper.smethod_4(curveTool5, curveTool6, unitPoint_23, unitPoint_24);
                }
                if (!smethod_29(curveTool5, curveTool6, unitPoint5))
                {
                    unitPoint5 = UnitPoint.Empty;
                }
                if (unitPoint5 == UnitPoint.Empty)
                {
                    continue;
                }
                UnitPoint connectionPoint5 = ShapeHelper.GetConnectionPoint(curveTool5, idrawObject_, CommonConstants.CamCorrectCountourTolerance);
                if (connectionPoint5 != UnitPoint.Empty)
                {
                    if (drawObject2.ObjectType == CommonEnums.eShape.Arc)
                    {
                        ArcTool idrawObject_4 = drawObject2 as ArcTool;
                        bool flag9;
                        UnitPoint unitPoint_25 = (flag9 = ShapeHelper.smethod_66(idrawObject_4, connectionPoint5)) ? unitPoint5 : connectionPoint5;
                        UnitPoint unitPoint_26 = flag9 ? connectionPoint5 : unitPoint5;
                        ArcTool arcTool3 = list_0[index2] as ArcTool;
                        if (flag9)
                        {
                            arcTool3.ArcParam.SpExtendedDistance = smethod_21(unitPoint_25, unitPoint_26, arcTool3.ArcParam.CenterPoint, arcTool3.ArcParam.Radius, arcTool3.ArcParam.Direction, arcTool3.ObjectType);
                            arcTool3.ArcParam.StartPoint = unitPoint5;
                        }
                        else
                        {
                            arcTool3.ArcParam.EpExtendedDistance = smethod_21(unitPoint_25, unitPoint_26, arcTool3.ArcParam.CenterPoint, arcTool3.ArcParam.Radius, arcTool3.ArcParam.Direction, arcTool3.ObjectType);
                            arcTool3.ArcParam.EndPoint = unitPoint5;
                        }
                    }
                    else
                    {
                        bool flag10;
                        UnitPoint unitPoint_27 = (flag10 = ShapeHelper.smethod_66(curveTool5, connectionPoint5)) ? unitPoint5 : connectionPoint5;
                        UnitPoint unitPoint_28 = flag10 ? connectionPoint5 : unitPoint5;
                        CurveTool curveTool7 = list_0[index2] as CurveTool;
                        if (flag10)
                        {
                            curveTool7.CurveParam.SpExtendedDistance = smethod_21(unitPoint_27, unitPoint_28, curveTool7.CurveParam.CenterPoint, curveTool7.CurveParam.Radius, curveTool7.CurveParam.Direction, curveTool7.ObjectType);
                            curveTool7.CurveParam.StartPoint = unitPoint5;
                        }
                        else
                        {
                            curveTool7.CurveParam.EpExtendedDistance = smethod_21(unitPoint_27, unitPoint_28, curveTool7.CurveParam.CenterPoint, curveTool7.CurveParam.Radius, curveTool7.CurveParam.Direction, curveTool7.ObjectType);
                            curveTool7.CurveParam.EndPoint = unitPoint5;
                        }
                    }
                }
                connectionPoint5 = ShapeHelper.GetConnectionPoint(curveTool6, idrawObject_, CommonConstants.CamCorrectCountourTolerance);
                if (connectionPoint5 != UnitPoint.Empty)
                {
                    if (drawObject.ObjectType == CommonEnums.eShape.Arc)
                    {
                        ArcTool idrawObject_5 = drawObject as ArcTool;
                        bool flag11;
                        UnitPoint unitPoint_29 = (flag11 = ShapeHelper.smethod_66(idrawObject_5, connectionPoint5)) ? unitPoint5 : connectionPoint5;
                        UnitPoint unitPoint_30 = flag11 ? connectionPoint5 : unitPoint5;
                        ArcTool arcTool4 = list_0[index] as ArcTool;
                        if (flag11)
                        {
                            arcTool4.ArcParam.SpExtendedDistance = smethod_21(unitPoint_29, unitPoint_30, arcTool4.ArcParam.CenterPoint, arcTool4.ArcParam.Radius, arcTool4.ArcParam.Direction, arcTool4.ObjectType);
                            arcTool4.ArcParam.StartPoint = unitPoint5;
                        }
                        else
                        {
                            arcTool4.ArcParam.EpExtendedDistance = smethod_21(unitPoint_29, unitPoint_30, arcTool4.ArcParam.CenterPoint, arcTool4.ArcParam.Radius, arcTool4.ArcParam.Direction, arcTool4.ObjectType);
                            arcTool4.ArcParam.EndPoint = unitPoint5;
                        }
                    }
                    else
                    {
                        bool flag12;
                        UnitPoint unitPoint_31 = (flag12 = ShapeHelper.smethod_66(curveTool6, connectionPoint5)) ? unitPoint5 : connectionPoint5;
                        UnitPoint unitPoint_32 = flag12 ? connectionPoint5 : unitPoint5;
                        CurveTool curveTool8 = list_0[index] as CurveTool;
                        if (flag12)
                        {
                            curveTool8.CurveParam.SpExtendedDistance = smethod_21(unitPoint_31, unitPoint_32, curveTool8.CurveParam.CenterPoint, curveTool8.CurveParam.Radius, curveTool8.CurveParam.Direction, curveTool8.ObjectType);
                            curveTool8.CurveParam.StartPoint = unitPoint5;
                        }
                        else
                        {
                            curveTool8.CurveParam.EpExtendedDistance = smethod_21(unitPoint_31, unitPoint_32, curveTool8.CurveParam.CenterPoint, curveTool8.CurveParam.Radius, curveTool8.CurveParam.Direction, curveTool8.ObjectType);
                            curveTool8.CurveParam.EndPoint = unitPoint5;
                        }
                    }
                }
                list.Add(list_0[num]);
            }
            if (list.Count > 0)
            {
                list.ForEach((IDrawObject item) =>
                {
                    list_0.Remove(item);
                });
                list_0 = ShapeHelper.RemoveVerySmallObjects(list_0);
                return true;
            }
            return false;
        }

        public static void RemoveReplaceGeneratedCurvesWithFunc(CloseShapeTool closeShapeTool_0, Func<IDrawObject, bool> func_2 = null, bool bool_0 = false)
        {
            if (closeShapeTool_0 == null)
            {
                return;
            }
            new List<IDrawObject>();
            new List<IDrawObject>();
            if (bool_0)
            {
                CommonEnums.eArc3PDirection eArc3PDirection_ = (!closeShapeTool_0.IsOuterShape) ? CommonEnums.eArc3PDirection.kCCW : CommonEnums.eArc3PDirection.kCW;
                List<IDrawObject> list = ShapeHelper.ArrangeShapesInContinuousOrder(closeShapeTool_0.CloseShapeParam.DrawingObjects, eArc3PDirection_, bool_0: true);
                if (list != null)
                {
                    closeShapeTool_0.CloseShapeParam.DrawingObjects.Clear();
                    closeShapeTool_0.CloseShapeParam.DrawingObjects.AddRange(list);
                }
            }
            if (smethod_1(closeShapeTool_0.CloseShapeParam.DrawingObjects, func_2))
            {
                closeShapeTool_0.InvalidateContourRegion();
            }
            if (bool_0)
            {
                ShapeHelper.ConvertCurveToArc(closeShapeTool_0.CloseShapeParam.DrawingObjects, bool_0: true);
            }
        }

        public static void RemoveReplaceGeneratedCurves(CloseShapeTool closeShapeTool_0, bool bool_0 = false)
        {
            if (closeShapeTool_0 == null)
            {
                return;
            }
            new List<IDrawObject>();
            new List<IDrawObject>();
            if (bool_0)
            {
                CommonEnums.eArc3PDirection eArc3PDirection_ = (!closeShapeTool_0.IsOuterShape) ? CommonEnums.eArc3PDirection.kCCW : CommonEnums.eArc3PDirection.kCW;
                List<IDrawObject> list = ShapeHelper.ArrangeShapesInContinuousOrder(closeShapeTool_0.CloseShapeParam.DrawingObjects, eArc3PDirection_, bool_0: true);
                if (list != null)
                {
                    closeShapeTool_0.CloseShapeParam.DrawingObjects.Clear();
                    closeShapeTool_0.CloseShapeParam.DrawingObjects.AddRange(list);
                }
            }
            if (smethod_1(closeShapeTool_0.CloseShapeParam.DrawingObjects))
            {
                closeShapeTool_0.InvalidateContourRegion();
            }
            if (bool_0)
            {
                ShapeHelper.ConvertCurveToArc(closeShapeTool_0.CloseShapeParam.DrawingObjects, bool_0: true);
            }
        }

        private static bool smethod_1(List<IDrawObject> list_0, Func<IDrawObject, bool> func_2 = null)
        {
            bool result = false;
            foreach (IDrawObject item in list_0.ToList())
            {
                if (!item.ShapeParam.IsGeneratedObject() || (item.ObjectType != CommonEnums.eShape.Curve && item.ObjectType != CommonEnums.eShape.Arc))
                {
                    continue;
                }
                IDrawObject idrawObject_ = null;
                IDrawObject idrawObject_2 = null;
                List<IDrawObject> list_1 = new();
                if (!smethod_20(item, list_0, ref idrawObject_, ref list_1, ref idrawObject_2) || list_1 == null || list_1.Count == 0 || (func_2 != null && func_2(idrawObject_) && func_2(idrawObject_2)) || (func_2 == null && !smethod_2(idrawObject_, idrawObject_2)))
                {
                    continue;
                }
                if (list_1.Count == 1)
                {
                    if (smethod_4(item, idrawObject_, idrawObject_2, list_0))
                    {
                        result = true;
                    }
                }
                else if (list_1.Count > 1 && smethod_6(idrawObject_, idrawObject_2, list_1, list_0))
                {
                    result = true;
                }
            }
            return result;
        }

        private static bool smethod_2(IDrawObject idrawObject_0, IDrawObject idrawObject_1)
        {
            if (idrawObject_0 != null && smethod_3(idrawObject_0))
            {
                return true;
            }
            if (idrawObject_1 != null)
            {
                return smethod_3(idrawObject_1);
            }
            return false;
        }

        private static bool smethod_3(IDrawObject idrawObject_0)
        {
            if (!idrawObject_0.ShapeParam.HasBevel())
            {
                return false;
            }
            if (idrawObject_0.ShapeParam.Bevel.SideHeight == 0.0)
            {
                if (idrawObject_0.ShapeParam.Bevel.AppliedOn == 2)
                {
                    return false;
                }
                if (idrawObject_0.ShapeParam.Bevel.TopHeight == 0.0)
                {
                    return idrawObject_0.ShapeParam.Bevel.BottomHeight != 0.0;
                }
                return idrawObject_0.ShapeParam.Bevel.BottomHeight == 0.0;
            }
            return false;
        }

        public static void RemoveReplaceGeneratedCurves(BevelCuttingType bevelCuttingType_0, CloseShapeTool closeShapeTool_0, bool bool_0, bool bool_1 = false)
        {
            bool flag = smethod_30(bevelCuttingType_0, closeShapeTool_0.IsOuterShape);
            if (!bool_0)
            {
                if (flag)
                {
                    RemoveReplaceGeneratedCurves(closeShapeTool_0, bool_1);
                }
            }
            else
            {
                if (closeShapeTool_0 == null || !flag)
                {
                    return;
                }
                List<IDrawObject> list = new();
                List<IDrawObject> list_0 = closeShapeTool_0.CloseShapeParam.DrawingObjects;
                foreach (IDrawObject item in list_0)
                {
                    if (item.ShapeParam.IsGeneratedObject() && (item.ObjectType == CommonEnums.eShape.Curve || item.ObjectType == CommonEnums.eShape.Arc))
                    {
                        list.Add(item);
                    }
                }
                if (list.Count > 0)
                {
                    list.ForEach((IDrawObject idrawObject_0) =>
                    {
                        list_0.Remove(idrawObject_0);
                    });
                    closeShapeTool_0.InvalidateContourRegion();
                }
            }
        }

        private static bool smethod_4(IDrawObject idrawObject_0, IDrawObject idrawObject_1, IDrawObject idrawObject_2, List<IDrawObject> list_0)
        {
            int num = list_0.IndexOf(idrawObject_0);
            if (num < 0)
            {
                return false;
            }
            int num2 = list_0.IndexOf(idrawObject_1);
            if (num2 < 0)
            {
                return false;
            }
            int num3 = list_0.IndexOf(idrawObject_2);
            if (num3 < 0)
            {
                return false;
            }
            CurveTool curveTool = (idrawObject_0.ObjectType == CommonEnums.eShape.Curve) ? (idrawObject_0.Clone() as CurveTool) : ArcHelper.ConvertArcToCurve(idrawObject_0.Clone() as ArcTool);
            if (curveTool == null)
            {
                return false;
            }
            IDrawObject drawObject = idrawObject_1.Clone();
            if (drawObject == null)
            {
                return false;
            }
            IDrawObject drawObject2 = idrawObject_2.Clone();
            if (drawObject2 == null)
            {
                return false;
            }
            List<IDrawObject> list = new();
            list.Add(drawObject);
            list.Add(curveTool);
            list.Add(drawObject2);
            if (drawObject.ObjectType == CommonEnums.eShape.Line && drawObject2.ObjectType == CommonEnums.eShape.Line)
            {
                LineTool lineTool = drawObject as LineTool;
                LineTool lineTool2 = drawObject2 as LineTool;
                if (CommonCutGuideHelper.CheckLinesAreParallelBasedOnGapDifference(lineTool, lineTool2))
                {
                    return false;
                }
                smethod_28(lineTool, curveTool, lineTool2);
                if (!smethod_8(lineTool, lineTool2))
                {
                    List<IDrawObject> list_1 = smethod_13(curveTool, num2, lineTool, num3, lineTool2, list_0);
                    if (smethod_7(list_1, list_0, idrawObject_0, num))
                    {
                        return true;
                    }
                }
                UnitPoint unitPoint = LineHelper.LinesIntersectPoint(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint, lineTool2.LineParam.StartPoint, lineTool2.LineParam.EndPoint, bool_0: true, bool_1: true);
                if (unitPoint != UnitPoint.Empty)
                {
                    UnitPoint unitPoint2 = unitPoint;
                    UnitPoint connectionPoint = ShapeHelper.GetConnectionPoint(lineTool, curveTool, CommonConstants.CamCorrectCountourTolerance);
                    if (connectionPoint != UnitPoint.Empty)
                    {
                        bool flag;
                        UnitPoint unitPoint_ = (flag = ShapeHelper.smethod_66(lineTool, connectionPoint)) ? unitPoint2 : connectionPoint;
                        UnitPoint unitPoint_2 = flag ? connectionPoint : unitPoint2;
                        LineTool lineTool3 = list_0[num2] as LineTool;
                        if (flag)
                        {
                            lineTool3.LineParam.SpExtendedDistance = PointHelper.Distance(unitPoint_, unitPoint_2);
                            lineTool3.LineParam.StartPoint = unitPoint2;
                        }
                        else
                        {
                            lineTool3.LineParam.EpExtendedDistance = PointHelper.Distance(unitPoint_, unitPoint_2);
                            lineTool3.LineParam.EndPoint = unitPoint2;
                        }
                    }
                    connectionPoint = ShapeHelper.GetConnectionPoint(lineTool2, curveTool, CommonConstants.CamCorrectCountourTolerance);
                    if (connectionPoint != UnitPoint.Empty)
                    {
                        bool flag2;
                        UnitPoint unitPoint_3 = (flag2 = ShapeHelper.smethod_66(lineTool2, connectionPoint)) ? unitPoint2 : connectionPoint;
                        UnitPoint unitPoint_4 = flag2 ? connectionPoint : unitPoint2;
                        LineTool lineTool4 = list_0[num3] as LineTool;
                        if (flag2)
                        {
                            lineTool4.LineParam.SpExtendedDistance = PointHelper.Distance(unitPoint_3, unitPoint_4);
                            lineTool4.LineParam.StartPoint = unitPoint2;
                        }
                        else
                        {
                            lineTool4.LineParam.EpExtendedDistance = PointHelper.Distance(unitPoint_3, unitPoint_4);
                            lineTool4.LineParam.EndPoint = unitPoint2;
                        }
                    }
                    list_0.Remove(idrawObject_0);
                    return true;
                }
                List<IDrawObject> list_2 = smethod_13(curveTool, num2, lineTool, num3, lineTool2, list_0);
                if (smethod_7(list_2, list_0, idrawObject_0, num))
                {
                    return true;
                }
            }
            if ((drawObject.ObjectType == CommonEnums.eShape.Arc || drawObject.ObjectType == CommonEnums.eShape.Curve) && drawObject2.ObjectType == CommonEnums.eShape.Line)
            {
                UnitPoint unitPoint_5 = UnitPoint.Empty;
                UnitPoint unitPoint_6 = UnitPoint.Empty;
                CurveTool curveTool2 = (drawObject.ObjectType == CommonEnums.eShape.Arc) ? ArcHelper.ConvertArcToCurve(drawObject as ArcTool) : (drawObject as CurveTool);
                LineTool lineTool5 = drawObject2 as LineTool;
                smethod_28(curveTool2, curveTool, lineTool5);
                if (!smethod_10(curveTool2, lineTool5))
                {
                    List<IDrawObject> list_3 = smethod_15(curveTool, num2, curveTool2, num3, lineTool5, list_0);
                    if (smethod_7(list_3, list_0, idrawObject_0, num))
                    {
                        return true;
                    }
                }
                if (IntersectionHelper.CurveLineIntersection(curveTool2, lineTool5, ref unitPoint_5, ref unitPoint_6, bool_0: false) != 0 && unitPoint_5 != UnitPoint.Empty)
                {
                    UnitPoint unitPoint3 = IntersectionHelper.smethod_3(lineTool5, curveTool2, unitPoint_5, unitPoint_6, bool_0: false);
                    if (unitPoint3 == UnitPoint.Empty)
                    {
                        return false;
                    }
                    UnitPoint connectionPoint2 = ShapeHelper.GetConnectionPoint(curveTool2, curveTool, CommonConstants.CamCorrectCountourTolerance);
                    if (connectionPoint2 != UnitPoint.Empty)
                    {
                        if (drawObject.ObjectType == CommonEnums.eShape.Arc)
                        {
                            ArcTool idrawObject_3 = drawObject as ArcTool;
                            bool flag3;
                            UnitPoint unitPoint_7 = (flag3 = ShapeHelper.smethod_66(idrawObject_3, connectionPoint2)) ? unitPoint3 : connectionPoint2;
                            UnitPoint unitPoint_8 = flag3 ? connectionPoint2 : unitPoint3;
                            ArcTool arcTool = list_0[num2] as ArcTool;
                            if (flag3)
                            {
                                arcTool.ArcParam.SpExtendedDistance = smethod_21(unitPoint_7, unitPoint_8, arcTool.ArcParam.CenterPoint, arcTool.ArcParam.Radius, arcTool.ArcParam.Direction, arcTool.ObjectType);
                                arcTool.ArcParam.StartPoint = unitPoint3;
                            }
                            else
                            {
                                arcTool.ArcParam.EpExtendedDistance = smethod_21(unitPoint_7, unitPoint_8, arcTool.ArcParam.CenterPoint, arcTool.ArcParam.Radius, arcTool.ArcParam.Direction, arcTool.ObjectType);
                                arcTool.ArcParam.EndPoint = unitPoint3;
                            }
                        }
                        else
                        {
                            bool flag4;
                            UnitPoint unitPoint_9 = (flag4 = ShapeHelper.smethod_66(curveTool2, connectionPoint2)) ? unitPoint3 : connectionPoint2;
                            UnitPoint unitPoint_10 = flag4 ? connectionPoint2 : unitPoint3;
                            CurveTool curveTool3 = list_0[num2] as CurveTool;
                            if (flag4)
                            {
                                curveTool3.CurveParam.SpExtendedDistance = smethod_21(unitPoint_9, unitPoint_10, curveTool3.CurveParam.CenterPoint, curveTool3.CurveParam.Radius, curveTool3.CurveParam.Direction, curveTool3.ObjectType);
                                curveTool3.CurveParam.StartPoint = unitPoint3;
                            }
                            else
                            {
                                curveTool3.CurveParam.EpExtendedDistance = smethod_21(unitPoint_9, unitPoint_10, curveTool3.CurveParam.CenterPoint, curveTool3.CurveParam.Radius, curveTool3.CurveParam.Direction, curveTool3.ObjectType);
                                curveTool3.CurveParam.EndPoint = unitPoint3;
                            }
                        }
                    }
                    connectionPoint2 = ShapeHelper.GetConnectionPoint(lineTool5, curveTool, CommonConstants.CamCorrectCountourTolerance);
                    if (connectionPoint2 != UnitPoint.Empty)
                    {
                        bool flag5;
                        UnitPoint unitPoint_11 = (flag5 = ShapeHelper.smethod_66(lineTool5, connectionPoint2)) ? unitPoint3 : connectionPoint2;
                        UnitPoint unitPoint_12 = flag5 ? connectionPoint2 : unitPoint3;
                        LineTool lineTool6 = list_0[num3] as LineTool;
                        if (flag5)
                        {
                            lineTool6.LineParam.SpExtendedDistance = PointHelper.Distance(unitPoint_11, unitPoint_12);
                            lineTool6.LineParam.StartPoint = unitPoint3;
                        }
                        else
                        {
                            lineTool6.LineParam.EpExtendedDistance = PointHelper.Distance(unitPoint_11, unitPoint_12);
                            lineTool6.LineParam.EndPoint = unitPoint3;
                        }
                    }
                    list_0.Remove(idrawObject_0);
                    return true;
                }
                List<IDrawObject> list_4 = smethod_15(curveTool, num2, curveTool2, num3, lineTool5, list_0);
                if (smethod_7(list_4, list_0, idrawObject_0, num))
                {
                    return true;
                }
            }
            if ((drawObject2.ObjectType == CommonEnums.eShape.Arc || drawObject2.ObjectType == CommonEnums.eShape.Curve) && drawObject.ObjectType == CommonEnums.eShape.Line)
            {
                UnitPoint unitPoint_13 = UnitPoint.Empty;
                UnitPoint unitPoint_14 = UnitPoint.Empty;
                CurveTool curveTool4 = (drawObject2.ObjectType == CommonEnums.eShape.Arc) ? ArcHelper.ConvertArcToCurve(drawObject2 as ArcTool) : (drawObject2 as CurveTool);
                LineTool lineTool7 = drawObject as LineTool;
                smethod_28(lineTool7, curveTool, curveTool4);
                if (!smethod_9(lineTool7, curveTool4))
                {
                    List<IDrawObject> list_5 = smethod_14(curveTool, num2, lineTool7, num3, curveTool4, list_0);
                    if (smethod_7(list_5, list_0, idrawObject_0, num))
                    {
                        return true;
                    }
                }
                if (IntersectionHelper.CurveLineIntersection(curveTool4, lineTool7, ref unitPoint_13, ref unitPoint_14, bool_0: true) != 0 && unitPoint_13 != UnitPoint.Empty)
                {
                    UnitPoint unitPoint4 = IntersectionHelper.smethod_3(lineTool7, curveTool4, unitPoint_13, unitPoint_14, bool_0: true);
                    if (unitPoint4 == UnitPoint.Empty)
                    {
                        return false;
                    }
                    UnitPoint connectionPoint3 = ShapeHelper.GetConnectionPoint(lineTool7, curveTool, CommonConstants.CamCorrectCountourTolerance);
                    if (connectionPoint3 != UnitPoint.Empty)
                    {
                        bool flag6;
                        UnitPoint unitPoint_15 = (flag6 = ShapeHelper.smethod_66(lineTool7, connectionPoint3)) ? unitPoint4 : connectionPoint3;
                        UnitPoint unitPoint_16 = flag6 ? connectionPoint3 : unitPoint4;
                        LineTool lineTool8 = list_0[num2] as LineTool;
                        if (flag6)
                        {
                            lineTool8.LineParam.SpExtendedDistance = PointHelper.Distance(unitPoint_15, unitPoint_16);
                            lineTool8.LineParam.StartPoint = unitPoint4;
                        }
                        else
                        {
                            lineTool8.LineParam.EpExtendedDistance = PointHelper.Distance(unitPoint_15, unitPoint_16);
                            lineTool8.LineParam.EndPoint = unitPoint4;
                        }
                    }
                    connectionPoint3 = ShapeHelper.GetConnectionPoint(curveTool4, curveTool, CommonConstants.CamCorrectCountourTolerance);
                    if (connectionPoint3 != UnitPoint.Empty)
                    {
                        if (drawObject2.ObjectType == CommonEnums.eShape.Arc)
                        {
                            ArcTool idrawObject_4 = drawObject2 as ArcTool;
                            bool flag7;
                            UnitPoint unitPoint_17 = (flag7 = ShapeHelper.smethod_66(idrawObject_4, connectionPoint3)) ? unitPoint4 : connectionPoint3;
                            UnitPoint unitPoint_18 = flag7 ? connectionPoint3 : unitPoint4;
                            ArcTool arcTool2 = list_0[num3] as ArcTool;
                            if (flag7)
                            {
                                arcTool2.ArcParam.SpExtendedDistance = smethod_21(unitPoint_17, unitPoint_18, arcTool2.ArcParam.CenterPoint, arcTool2.ArcParam.Radius, arcTool2.ArcParam.Direction, arcTool2.ObjectType);
                                arcTool2.ArcParam.StartPoint = unitPoint4;
                            }
                            else
                            {
                                arcTool2.ArcParam.EpExtendedDistance = smethod_21(unitPoint_17, unitPoint_18, arcTool2.ArcParam.CenterPoint, arcTool2.ArcParam.Radius, arcTool2.ArcParam.Direction, arcTool2.ObjectType);
                                arcTool2.ArcParam.EndPoint = unitPoint4;
                            }
                        }
                        else
                        {
                            bool flag8;
                            UnitPoint unitPoint_19 = (flag8 = ShapeHelper.smethod_66(curveTool4, connectionPoint3)) ? unitPoint4 : connectionPoint3;
                            UnitPoint unitPoint_20 = flag8 ? connectionPoint3 : unitPoint4;
                            CurveTool curveTool5 = list_0[num3] as CurveTool;
                            if (flag8)
                            {
                                curveTool5.CurveParam.SpExtendedDistance = smethod_21(unitPoint_19, unitPoint_20, curveTool5.CurveParam.CenterPoint, curveTool5.CurveParam.Radius, curveTool5.CurveParam.Direction, curveTool5.ObjectType);
                                curveTool5.CurveParam.StartPoint = unitPoint4;
                            }
                            else
                            {
                                curveTool5.CurveParam.EpExtendedDistance = smethod_21(unitPoint_19, unitPoint_20, curveTool5.CurveParam.CenterPoint, curveTool5.CurveParam.Radius, curveTool5.CurveParam.Direction, curveTool5.ObjectType);
                                curveTool5.CurveParam.EndPoint = unitPoint4;
                            }
                        }
                    }
                    list_0.Remove(idrawObject_0);
                    return true;
                }
                List<IDrawObject> list_6 = smethod_14(curveTool, num2, lineTool7, num3, curveTool4, list_0);
                if (smethod_7(list_6, list_0, idrawObject_0, num))
                {
                    return true;
                }
            }
            if ((drawObject.ObjectType == CommonEnums.eShape.Arc || drawObject.ObjectType == CommonEnums.eShape.Curve) && (drawObject2.ObjectType == CommonEnums.eShape.Arc || drawObject2.ObjectType == CommonEnums.eShape.Curve))
            {
                UnitPoint unitPoint_21 = UnitPoint.Empty;
                UnitPoint unitPoint_22 = UnitPoint.Empty;
                CurveTool curveTool6 = (drawObject.ObjectType == CommonEnums.eShape.Arc) ? ArcHelper.ConvertArcToCurve(drawObject as ArcTool) : (drawObject as CurveTool);
                CurveTool curveTool7 = (drawObject2.ObjectType == CommonEnums.eShape.Arc) ? ArcHelper.ConvertArcToCurve(drawObject2 as ArcTool) : (drawObject2 as CurveTool);
                smethod_28(curveTool6, curveTool, curveTool7);
                if (!smethod_11(curveTool6, curveTool7))
                {
                    List<IDrawObject> list_7 = smethod_16(curveTool, num2, curveTool6, num3, curveTool7, list_0);
                    if (smethod_7(list_7, list_0, idrawObject_0, num))
                    {
                        return true;
                    }
                }
                if (IntersectionHelper.CurveCurveIntersectionByConsideringCircles(curveTool6, curveTool7, ref unitPoint_21, ref unitPoint_22) != 0 && unitPoint_21 != UnitPoint.Empty)
                {
                    UnitPoint unitPoint5 = unitPoint_21;
                    if (ShapeHelper.IsObjectsConnected(curveTool6, curveTool7))
                    {
                        double double_ = 0.01;
                        UnitPoint connectionPoint4 = ShapeHelper.GetConnectionPoint(curveTool6, curveTool7, CommonConstants.CamCorrectCountourTolerance);
                        if (connectionPoint4 != UnitPoint.Empty)
                        {
                            if (unitPoint_21.EqualsInPrecision(connectionPoint4, double_) && !unitPoint_22.EqualsInPrecision(connectionPoint4, double_))
                            {
                                unitPoint5 = unitPoint_22;
                            }
                            else if (unitPoint_22.EqualsInPrecision(connectionPoint4, double_) && !unitPoint_22.EqualsInPrecision(connectionPoint4, double_))
                            {
                                unitPoint5 = unitPoint_21;
                            }
                        }
                        else
                        {
                            unitPoint5 = IntersectionHelper.smethod_4(curveTool6, curveTool7, unitPoint_21, unitPoint_22);
                        }
                    }
                    else
                    {
                        unitPoint5 = IntersectionHelper.smethod_4(curveTool6, curveTool7, unitPoint_21, unitPoint_22);
                    }
                    if (unitPoint5 == UnitPoint.Empty)
                    {
                        return false;
                    }
                    UnitPoint connectionPoint5 = ShapeHelper.GetConnectionPoint(curveTool6, curveTool, CommonConstants.CamCorrectCountourTolerance);
                    if (connectionPoint5 != UnitPoint.Empty)
                    {
                        if (drawObject.ObjectType == CommonEnums.eShape.Arc)
                        {
                            ArcTool idrawObject_5 = drawObject as ArcTool;
                            bool flag9;
                            UnitPoint unitPoint_23 = (flag9 = ShapeHelper.smethod_66(idrawObject_5, connectionPoint5)) ? unitPoint5 : connectionPoint5;
                            UnitPoint unitPoint_24 = flag9 ? connectionPoint5 : unitPoint5;
                            ArcTool arcTool3 = list_0[num2] as ArcTool;
                            if (flag9)
                            {
                                arcTool3.ArcParam.SpExtendedDistance = smethod_21(unitPoint_23, unitPoint_24, arcTool3.ArcParam.CenterPoint, arcTool3.ArcParam.Radius, arcTool3.ArcParam.Direction, arcTool3.ObjectType);
                                arcTool3.ArcParam.StartPoint = unitPoint5;
                            }
                            else
                            {
                                arcTool3.ArcParam.EpExtendedDistance = smethod_21(unitPoint_23, unitPoint_24, arcTool3.ArcParam.CenterPoint, arcTool3.ArcParam.Radius, arcTool3.ArcParam.Direction, arcTool3.ObjectType);
                                arcTool3.ArcParam.EndPoint = unitPoint5;
                            }
                        }
                        else
                        {
                            bool flag10;
                            UnitPoint unitPoint_25 = (flag10 = ShapeHelper.smethod_66(curveTool6, connectionPoint5)) ? unitPoint5 : connectionPoint5;
                            UnitPoint unitPoint_26 = flag10 ? connectionPoint5 : unitPoint5;
                            CurveTool curveTool8 = list_0[num2] as CurveTool;
                            if (flag10)
                            {
                                curveTool8.CurveParam.SpExtendedDistance = smethod_21(unitPoint_25, unitPoint_26, curveTool8.CurveParam.CenterPoint, curveTool8.CurveParam.Radius, curveTool8.CurveParam.Direction, curveTool8.ObjectType);
                                curveTool8.CurveParam.StartPoint = unitPoint5;
                            }
                            else
                            {
                                curveTool8.CurveParam.EpExtendedDistance = smethod_21(unitPoint_25, unitPoint_26, curveTool8.CurveParam.CenterPoint, curveTool8.CurveParam.Radius, curveTool8.CurveParam.Direction, curveTool8.ObjectType);
                                curveTool8.CurveParam.EndPoint = unitPoint5;
                            }
                        }
                    }
                    connectionPoint5 = ShapeHelper.GetConnectionPoint(curveTool7, curveTool, CommonConstants.CamCorrectCountourTolerance);
                    if (connectionPoint5 != UnitPoint.Empty)
                    {
                        if (drawObject2.ObjectType == CommonEnums.eShape.Arc)
                        {
                            ArcTool idrawObject_6 = drawObject2 as ArcTool;
                            bool flag11;
                            UnitPoint unitPoint_27 = (flag11 = ShapeHelper.smethod_66(idrawObject_6, connectionPoint5)) ? unitPoint5 : connectionPoint5;
                            UnitPoint unitPoint_28 = flag11 ? connectionPoint5 : unitPoint5;
                            ArcTool arcTool4 = list_0[num3] as ArcTool;
                            if (flag11)
                            {
                                arcTool4.ArcParam.SpExtendedDistance = smethod_21(unitPoint_27, unitPoint_28, arcTool4.ArcParam.CenterPoint, arcTool4.ArcParam.Radius, arcTool4.ArcParam.Direction, arcTool4.ObjectType);
                                arcTool4.ArcParam.StartPoint = unitPoint5;
                            }
                            else
                            {
                                arcTool4.ArcParam.EpExtendedDistance = smethod_21(unitPoint_27, unitPoint_28, arcTool4.ArcParam.CenterPoint, arcTool4.ArcParam.Radius, arcTool4.ArcParam.Direction, arcTool4.ObjectType);
                                arcTool4.ArcParam.EndPoint = unitPoint5;
                            }
                        }
                        else
                        {
                            bool flag12;
                            UnitPoint unitPoint_29 = (flag12 = ShapeHelper.smethod_66(curveTool7, connectionPoint5)) ? unitPoint5 : connectionPoint5;
                            UnitPoint unitPoint_30 = flag12 ? connectionPoint5 : unitPoint5;
                            CurveTool curveTool9 = list_0[num3] as CurveTool;
                            if (flag12)
                            {
                                curveTool9.CurveParam.SpExtendedDistance = smethod_21(unitPoint_29, unitPoint_30, curveTool9.CurveParam.CenterPoint, curveTool9.CurveParam.Radius, curveTool9.CurveParam.Direction, curveTool9.ObjectType);
                                curveTool9.CurveParam.StartPoint = unitPoint5;
                            }
                            else
                            {
                                curveTool9.CurveParam.EpExtendedDistance = smethod_21(unitPoint_29, unitPoint_30, curveTool9.CurveParam.CenterPoint, curveTool9.CurveParam.Radius, curveTool9.CurveParam.Direction, curveTool9.ObjectType);
                                curveTool9.CurveParam.EndPoint = unitPoint5;
                            }
                        }
                    }
                    list_0.Remove(idrawObject_0);
                    return true;
                }
                List<IDrawObject> list_8 = smethod_16(curveTool, num2, curveTool6, num3, curveTool7, list_0);
                if (smethod_7(list_8, list_0, idrawObject_0, num))
                {
                    return true;
                }
            }
            return false;
        }

        private static bool smethod_6(IDrawObject idrawObject_0, IDrawObject idrawObject_1, List<IDrawObject> list_0, List<IDrawObject> list_1)
        {
            int num = list_1.IndexOf(idrawObject_0);
            if (num < 0)
            {
                return false;
            }
            int num2 = list_1.IndexOf(idrawObject_1);
            if (num2 < 0)
            {
                return false;
            }
            List<IDrawObject> list = new();
            foreach (IDrawObject item in list_0)
            {
                CurveTool curveTool = (item.ObjectType == CommonEnums.eShape.Curve) ? (item.Clone() as CurveTool) : ArcHelper.ConvertArcToCurve(item.Clone() as ArcTool);
                if (curveTool != null)
                {
                    list.Add(curveTool);
                }
            }
            IDrawObject drawObject = idrawObject_0.Clone();
            if (drawObject == null)
            {
                return false;
            }
            IDrawObject drawObject2 = idrawObject_1.Clone();
            if (drawObject2 == null)
            {
                return false;
            }
            List<List<IDrawObject>> list2 = new();
            foreach (IDrawObject item2 in list)
            {
                List<LineTool> list3 = smethod_12(item2 as CurveTool);
                if (list3 != null)
                {
                    list2.Add(list3.OfType<IDrawObject>().ToList());
                }
            }
            list2 = smethod_18(list2);
            if (list2 == null)
            {
                return false;
            }
            IDrawObject idrawObject_2 = list.First();
            IDrawObject idrawObject_3 = list.Last();
            List<IDrawObject> list4 = list2.FirstOrDefault();
            if (list4 != null && list4.Count != 0)
            {
                List<IDrawObject> list5 = list2.LastOrDefault();
                if (list5 != null && list5.Count != 0)
                {
                    IDrawObject drawObject3 = list4.FirstOrDefault();
                    if (drawObject3 == null)
                    {
                        return false;
                    }
                    IDrawObject drawObject4 = list5.LastOrDefault();
                    if (drawObject4 == null)
                    {
                        return false;
                    }
                    if (idrawObject_0.ObjectType == CommonEnums.eShape.Line)
                    {
                        LineTool lineTool = drawObject as LineTool;
                        LineTool lineTool2 = drawObject3.Clone() as LineTool;
                        UnitPoint unitPoint = LineHelper.LinesIntersectPoint(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint, lineTool2.LineParam.StartPoint, lineTool2.LineParam.EndPoint, bool_0: true, bool_1: true);
                        if (unitPoint == UnitPoint.Empty)
                        {
                            return false;
                        }
                        LineTool lineTool3 = idrawObject_0 as LineTool;
                        UnitPoint connectionPoint = ShapeHelper.GetConnectionPoint(lineTool3, idrawObject_2, CommonConstants.CamCorrectCountourTolerance);
                        bool flag;
                        UnitPoint unitPoint_ = (flag = ShapeHelper.smethod_66(lineTool3, connectionPoint)) ? unitPoint : connectionPoint;
                        UnitPoint unitPoint_2 = flag ? connectionPoint : unitPoint;
                        if (flag)
                        {
                            lineTool3.LineParam.SpExtendedDistance = PointHelper.Distance(unitPoint_, unitPoint_2);
                            lineTool3.LineParam.StartPoint = unitPoint;
                        }
                        else
                        {
                            lineTool3.LineParam.EpExtendedDistance = PointHelper.Distance(unitPoint_, unitPoint_2);
                            lineTool3.LineParam.EndPoint = unitPoint;
                        }
                        (drawObject3 as LineTool).LineParam.StartPoint = unitPoint;
                    }
                    else if (idrawObject_0.ObjectType == CommonEnums.eShape.Arc || idrawObject_0.ObjectType == CommonEnums.eShape.Curve)
                    {
                        UnitPoint unitPoint_3 = UnitPoint.Empty;
                        UnitPoint unitPoint_4 = UnitPoint.Empty;
                        CurveTool curveTool_ = (drawObject.ObjectType == CommonEnums.eShape.Arc) ? ArcHelper.ConvertArcToCurve(drawObject as ArcTool) : (drawObject as CurveTool);
                        LineTool lineTool_ = drawObject3.Clone() as LineTool;
                        int num3 = IntersectionHelper.CurveLineIntersection(curveTool_, lineTool_, ref unitPoint_3, ref unitPoint_4, bool_0: false);
                        UnitPoint unitPoint2 = unitPoint_3;
                        if (num3 == 0 || unitPoint2 == UnitPoint.Empty)
                        {
                            return false;
                        }
                        if (idrawObject_0.ObjectType == CommonEnums.eShape.Arc)
                        {
                            ArcTool arcTool = idrawObject_0 as ArcTool;
                            UnitPoint connectionPoint2 = ShapeHelper.GetConnectionPoint(arcTool, idrawObject_2, CommonConstants.CamCorrectCountourTolerance);
                            bool flag2;
                            UnitPoint unitPoint_5 = (flag2 = ShapeHelper.smethod_66(arcTool, connectionPoint2)) ? unitPoint2 : connectionPoint2;
                            UnitPoint unitPoint_6 = flag2 ? connectionPoint2 : unitPoint2;
                            if (flag2)
                            {
                                arcTool.ArcParam.SpExtendedDistance = PointHelper.Distance(unitPoint_5, unitPoint_6);
                                arcTool.ArcParam.StartPoint = unitPoint2;
                            }
                            else
                            {
                                arcTool.ArcParam.EpExtendedDistance = PointHelper.Distance(unitPoint_5, unitPoint_6);
                                arcTool.ArcParam.EndPoint = unitPoint2;
                            }
                        }
                        else if (idrawObject_0.ObjectType == CommonEnums.eShape.Curve)
                        {
                            CurveTool curveTool2 = idrawObject_0 as CurveTool;
                            UnitPoint connectionPoint3 = ShapeHelper.GetConnectionPoint(curveTool2, idrawObject_2, CommonConstants.CamCorrectCountourTolerance);
                            bool flag3;
                            UnitPoint unitPoint_7 = (flag3 = ShapeHelper.smethod_66(curveTool2, connectionPoint3)) ? unitPoint2 : connectionPoint3;
                            UnitPoint unitPoint_8 = flag3 ? connectionPoint3 : unitPoint2;
                            if (flag3)
                            {
                                curveTool2.CurveParam.SpExtendedDistance = PointHelper.Distance(unitPoint_7, unitPoint_8);
                                curveTool2.CurveParam.StartPoint = unitPoint2;
                            }
                            else
                            {
                                curveTool2.CurveParam.EpExtendedDistance = PointHelper.Distance(unitPoint_7, unitPoint_8);
                                curveTool2.CurveParam.EndPoint = unitPoint2;
                            }
                        }
                        (drawObject3 as LineTool).LineParam.StartPoint = unitPoint2;
                    }
                    if (idrawObject_1.ObjectType == CommonEnums.eShape.Line)
                    {
                        LineTool lineTool4 = drawObject2 as LineTool;
                        LineTool lineTool5 = drawObject4.Clone() as LineTool;
                        UnitPoint unitPoint3 = LineHelper.LinesIntersectPoint(lineTool5.LineParam.StartPoint, lineTool5.LineParam.EndPoint, lineTool4.LineParam.StartPoint, lineTool4.LineParam.EndPoint, bool_0: true, bool_1: true);
                        if (unitPoint3 == UnitPoint.Empty)
                        {
                            return false;
                        }
                        LineTool lineTool6 = idrawObject_1 as LineTool;
                        UnitPoint connectionPoint4 = ShapeHelper.GetConnectionPoint(lineTool6, idrawObject_3, CommonConstants.CamCorrectCountourTolerance);
                        bool flag4;
                        UnitPoint unitPoint_9 = (flag4 = ShapeHelper.smethod_66(lineTool6, connectionPoint4)) ? unitPoint3 : connectionPoint4;
                        UnitPoint unitPoint_10 = flag4 ? connectionPoint4 : unitPoint3;
                        if (flag4)
                        {
                            lineTool6.LineParam.SpExtendedDistance = PointHelper.Distance(unitPoint_9, unitPoint_10);
                            lineTool6.LineParam.StartPoint = unitPoint3;
                        }
                        else
                        {
                            lineTool6.LineParam.EpExtendedDistance = PointHelper.Distance(unitPoint_9, unitPoint_10);
                            lineTool6.LineParam.EndPoint = unitPoint3;
                        }
                        (drawObject4 as LineTool).LineParam.EndPoint = unitPoint3;
                    }
                    else if (idrawObject_1.ObjectType == CommonEnums.eShape.Arc || idrawObject_1.ObjectType == CommonEnums.eShape.Curve)
                    {
                        UnitPoint unitPoint_11 = UnitPoint.Empty;
                        UnitPoint unitPoint_12 = UnitPoint.Empty;
                        CurveTool curveTool_2 = (drawObject2.ObjectType == CommonEnums.eShape.Arc) ? ArcHelper.ConvertArcToCurve(drawObject2 as ArcTool) : (drawObject2 as CurveTool);
                        LineTool lineTool_2 = drawObject4.Clone() as LineTool;
                        int num4 = IntersectionHelper.CurveLineIntersection(curveTool_2, lineTool_2, ref unitPoint_11, ref unitPoint_12, bool_0: true);
                        UnitPoint unitPoint4 = unitPoint_11;
                        if (num4 == 0 || unitPoint4 == UnitPoint.Empty)
                        {
                            return false;
                        }
                        if (idrawObject_1.ObjectType == CommonEnums.eShape.Arc)
                        {
                            ArcTool arcTool2 = idrawObject_1 as ArcTool;
                            UnitPoint connectionPoint5 = ShapeHelper.GetConnectionPoint(arcTool2, idrawObject_3, CommonConstants.CamCorrectCountourTolerance);
                            bool flag5;
                            UnitPoint unitPoint_13 = (flag5 = ShapeHelper.smethod_66(arcTool2, connectionPoint5)) ? unitPoint4 : connectionPoint5;
                            UnitPoint unitPoint_14 = flag5 ? connectionPoint5 : unitPoint4;
                            if (flag5)
                            {
                                arcTool2.ArcParam.SpExtendedDistance = PointHelper.Distance(unitPoint_13, unitPoint_14);
                                arcTool2.ArcParam.StartPoint = unitPoint4;
                            }
                            else
                            {
                                arcTool2.ArcParam.EpExtendedDistance = PointHelper.Distance(unitPoint_13, unitPoint_14);
                                arcTool2.ArcParam.EndPoint = unitPoint4;
                            }
                        }
                        else if (idrawObject_1.ObjectType == CommonEnums.eShape.Curve)
                        {
                            CurveTool curveTool3 = idrawObject_1 as CurveTool;
                            UnitPoint connectionPoint6 = ShapeHelper.GetConnectionPoint(curveTool3, idrawObject_3, CommonConstants.CamCorrectCountourTolerance);
                            bool flag6;
                            UnitPoint unitPoint_15 = (flag6 = ShapeHelper.smethod_66(curveTool3, connectionPoint6)) ? unitPoint4 : connectionPoint6;
                            UnitPoint unitPoint_16 = flag6 ? connectionPoint6 : unitPoint4;
                            if (flag6)
                            {
                                curveTool3.CurveParam.SpExtendedDistance = PointHelper.Distance(unitPoint_15, unitPoint_16);
                                curveTool3.CurveParam.StartPoint = unitPoint4;
                            }
                            else
                            {
                                curveTool3.CurveParam.EpExtendedDistance = PointHelper.Distance(unitPoint_15, unitPoint_16);
                                curveTool3.CurveParam.EndPoint = unitPoint4;
                            }
                        }
                        (drawObject4 as LineTool).LineParam.EndPoint = unitPoint4;
                    }
                    int num5 = list_1.IndexOf(list_0.First());
                    if (num5 < 0)
                    {
                        return false;
                    }
                    List<IDrawObject> list6 = new();
                    foreach (List<IDrawObject> item3 in list2)
                    {
                        list6.AddRange(item3);
                    }
                    list_1.InsertRange(num5, list6);
                    list_0.ForEach((IDrawObject item) =>
                    {
                        list_1.Remove(item);
                    });
                    return false;
                }
                return false;
            }
            return false;
        }

        private static bool smethod_7(List<IDrawObject> list_0, List<IDrawObject> list_1, IDrawObject idrawObject_0, int int_0)
        {
            if (list_0 != null && list_0.Count != 0)
            {
                list_1.InsertRange(int_0, list_0);
                list_1.Remove(idrawObject_0);
                return true;
            }
            return false;
        }

        private static bool smethod_8(LineTool lineTool_0, LineTool lineTool_1)
        {
            LineTool lineTool_2 = lineTool_0.Clone() as LineTool;
            LineTool lineTool_3 = lineTool_1.Clone() as LineTool;
            double angleBetweenLines = LineHelper.GetAngleBetweenLines(lineTool_2, lineTool_3);
            return angleBetweenLines >= 45.0;
        }

        private static bool smethod_9(LineTool lineTool_0, CurveTool curveTool_0)
        {
            LineTool lineSegmentFragmentFromCurve = ShapeHelper.GetLineSegmentFragmentFromCurve(curveTool_0, bool_0: true);
            return smethod_8(lineTool_0, lineSegmentFragmentFromCurve);
        }

        private static bool smethod_10(CurveTool curveTool_0, LineTool lineTool_0)
        {
            LineTool lineSegmentFragmentFromCurve = ShapeHelper.GetLineSegmentFragmentFromCurve(curveTool_0, bool_0: false);
            return smethod_8(lineSegmentFragmentFromCurve, lineTool_0);
        }

        private static bool smethod_11(CurveTool curveTool_0, CurveTool curveTool_1)
        {
            LineTool lineSegmentFragmentFromCurve = ShapeHelper.GetLineSegmentFragmentFromCurve(curveTool_0, bool_0: false);
            LineTool lineSegmentFragmentFromCurve2 = ShapeHelper.GetLineSegmentFragmentFromCurve(curveTool_1, bool_0: true);
            return smethod_8(lineSegmentFragmentFromCurve, lineSegmentFragmentFromCurve2);
        }

        private static List<LineTool> smethod_12(CurveTool curveTool_0)
        {
            List<CurveTool> list = ArcHelper.BreakCurveAtBisectionalAngle(curveTool_0);
            if (list != null && list.Count > 1)
            {
                LineTool tangentLineAtBisectorAngle = ArcHelper.GetTangentLineAtBisectorAngle(list.First());
                if (tangentLineAtBisectorAngle != null)
                {
                    tangentLineAtBisectorAngle.ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(curveTool_0.CurveParam.Bevel);
                    tangentLineAtBisectorAngle.LineParam.IsReplacementObject = true;
                }
                LineTool tangentLineAtBisectorAngle2 = ArcHelper.GetTangentLineAtBisectorAngle(list.Last());
                if (tangentLineAtBisectorAngle2 != null)
                {
                    tangentLineAtBisectorAngle2.ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(curveTool_0.CurveParam.Bevel);
                    tangentLineAtBisectorAngle2.LineParam.IsReplacementObject = true;
                }
                UnitPoint unitPoint = LineHelper.LinesIntersectPoint(tangentLineAtBisectorAngle.LineParam.StartPoint, tangentLineAtBisectorAngle.LineParam.EndPoint, tangentLineAtBisectorAngle2.LineParam.StartPoint, tangentLineAtBisectorAngle2.LineParam.EndPoint, bool_0: true, bool_1: true);
                if (unitPoint != UnitPoint.Empty)
                {
                    tangentLineAtBisectorAngle.LineParam.EndPoint = unitPoint;
                    tangentLineAtBisectorAngle2.LineParam.StartPoint = unitPoint;
                    List<LineTool> list2 = new();
                    list2.Add(tangentLineAtBisectorAngle);
                    list2.Add(tangentLineAtBisectorAngle2);
                    return list2;
                }

                return null;
            }
            return null;
        }

        private static List<IDrawObject> smethod_13(CurveTool curveTool_0, int int_1, LineTool lineTool_0, int int_2, LineTool lineTool_1, List<IDrawObject> list_0)
        {
            List<IDrawObject> result = null;
            List<LineTool> list = smethod_12(curveTool_0);
            if (list != null && list.Count > 1)
            {
                LineTool lineTool = list.First();
                LineTool lineTool2 = list.Last();
                if (lineTool != null && lineTool2 != null)
                {
                    UnitPoint unitPoint = LineHelper.LinesIntersectPoint(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint, lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint, bool_0: true, bool_1: true);
                    if (unitPoint != UnitPoint.Empty)
                    {
                        LineTool lineTool3 = list_0[int_1] as LineTool;
                        UnitPoint connectionPoint = ShapeHelper.GetConnectionPoint(lineTool3, curveTool_0, CommonConstants.CamCorrectCountourTolerance);
                        bool flag;
                        UnitPoint unitPoint_ = (flag = ShapeHelper.smethod_66(lineTool3, connectionPoint)) ? unitPoint : connectionPoint;
                        UnitPoint unitPoint_2 = flag ? connectionPoint : unitPoint;
                        if (flag)
                        {
                            lineTool3.LineParam.SpExtendedDistance = PointHelper.Distance(unitPoint_, unitPoint_2);
                            lineTool3.LineParam.StartPoint = unitPoint;
                        }
                        else
                        {
                            lineTool3.LineParam.EpExtendedDistance = PointHelper.Distance(unitPoint_, unitPoint_2);
                            lineTool3.LineParam.EndPoint = unitPoint;
                        }
                        lineTool.LineParam.StartPoint = unitPoint;
                    }
                    unitPoint = LineHelper.LinesIntersectPoint(lineTool2.LineParam.StartPoint, lineTool2.LineParam.EndPoint, lineTool_1.LineParam.StartPoint, lineTool_1.LineParam.EndPoint, bool_0: true, bool_1: true);
                    if (unitPoint != UnitPoint.Empty)
                    {
                        LineTool lineTool4 = list_0[int_2] as LineTool;
                        UnitPoint connectionPoint2 = ShapeHelper.GetConnectionPoint(lineTool4, curveTool_0, CommonConstants.CamCorrectCountourTolerance);
                        bool flag2;
                        UnitPoint unitPoint_3 = (flag2 = ShapeHelper.smethod_66(lineTool4, connectionPoint2)) ? unitPoint : connectionPoint2;
                        UnitPoint unitPoint_4 = flag2 ? connectionPoint2 : unitPoint;
                        if (flag2)
                        {
                            lineTool4.LineParam.SpExtendedDistance = PointHelper.Distance(unitPoint_3, unitPoint_4);
                            lineTool4.LineParam.StartPoint = unitPoint;
                        }
                        else
                        {
                            lineTool4.LineParam.EpExtendedDistance = PointHelper.Distance(unitPoint_3, unitPoint_4);
                            lineTool4.LineParam.EndPoint = unitPoint;
                        }
                        lineTool2.LineParam.EndPoint = unitPoint;
                    }
                    List<IDrawObject> list2 = new();
                    list2.Add(lineTool);
                    list2.Add(lineTool2);
                    result = list2;
                }
            }
            return result;
        }

        private static List<IDrawObject> smethod_14(CurveTool curveTool_0, int int_1, LineTool lineTool_0, int int_2, CurveTool curveTool_1, List<IDrawObject> list_0)
        {
            List<IDrawObject> result = null;
            List<LineTool> list = smethod_12(curveTool_0);
            if (list != null && list.Count > 1)
            {
                LineTool lineTool = list.First();
                LineTool lineTool2 = list.Last();
                if (lineTool != null && lineTool2 != null)
                {
                    UnitPoint unitPoint = LineHelper.LinesIntersectPoint(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint, lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint, bool_0: true, bool_1: true);
                    if (unitPoint != UnitPoint.Empty)
                    {
                        LineTool lineTool3 = list_0[int_1] as LineTool;
                        UnitPoint connectionPoint = ShapeHelper.GetConnectionPoint(lineTool3, curveTool_0, CommonConstants.CamCorrectCountourTolerance);
                        bool flag;
                        UnitPoint unitPoint_ = (flag = ShapeHelper.smethod_66(lineTool3, connectionPoint)) ? unitPoint : connectionPoint;
                        UnitPoint unitPoint_2 = flag ? connectionPoint : unitPoint;
                        if (flag)
                        {
                            lineTool3.LineParam.SpExtendedDistance = PointHelper.Distance(unitPoint_, unitPoint_2);
                            lineTool3.LineParam.StartPoint = unitPoint;
                        }
                        else
                        {
                            lineTool3.LineParam.EpExtendedDistance = PointHelper.Distance(unitPoint_, unitPoint_2);
                            lineTool3.LineParam.EndPoint = unitPoint;
                        }
                        lineTool.LineParam.StartPoint = unitPoint;
                    }
                    UnitPoint unitPoint_3 = UnitPoint.Empty;
                    UnitPoint unitPoint_4 = UnitPoint.Empty;
                    int num = IntersectionHelper.CurveLineIntersection(curveTool_1, lineTool2, ref unitPoint_3, ref unitPoint_4, bool_0: true);
                    unitPoint = unitPoint_3;
                    if (num > 0 && unitPoint != UnitPoint.Empty)
                    {
                        if (list_0[int_2].ObjectType == CommonEnums.eShape.Arc)
                        {
                            ArcTool arcTool = list_0[int_2] as ArcTool;
                            UnitPoint connectionPoint2 = ShapeHelper.GetConnectionPoint(arcTool, curveTool_0, CommonConstants.CamCorrectCountourTolerance);
                            bool flag2;
                            UnitPoint unitPoint_5 = (flag2 = ShapeHelper.smethod_66(arcTool, connectionPoint2)) ? unitPoint : connectionPoint2;
                            UnitPoint unitPoint_6 = flag2 ? connectionPoint2 : unitPoint;
                            if (flag2)
                            {
                                arcTool.ArcParam.SpExtendedDistance = PointHelper.Distance(unitPoint_5, unitPoint_6);
                                arcTool.ArcParam.StartPoint = unitPoint;
                            }
                            else
                            {
                                arcTool.ArcParam.EpExtendedDistance = PointHelper.Distance(unitPoint_5, unitPoint_6);
                                arcTool.ArcParam.EndPoint = unitPoint;
                            }
                        }
                        else if (list_0[int_2].ObjectType == CommonEnums.eShape.Curve)
                        {
                            CurveTool curveTool = list_0[int_2] as CurveTool;
                            UnitPoint connectionPoint3 = ShapeHelper.GetConnectionPoint(curveTool, curveTool_0, CommonConstants.CamCorrectCountourTolerance);
                            bool flag3;
                            UnitPoint unitPoint_7 = (flag3 = ShapeHelper.smethod_66(curveTool, connectionPoint3)) ? unitPoint : connectionPoint3;
                            UnitPoint unitPoint_8 = flag3 ? connectionPoint3 : unitPoint;
                            if (flag3)
                            {
                                curveTool.CurveParam.SpExtendedDistance = PointHelper.Distance(unitPoint_7, unitPoint_8);
                                curveTool.CurveParam.StartPoint = unitPoint;
                            }
                            else
                            {
                                curveTool.CurveParam.EpExtendedDistance = PointHelper.Distance(unitPoint_7, unitPoint_8);
                                curveTool.CurveParam.EndPoint = unitPoint;
                            }
                        }
                        lineTool2.LineParam.EndPoint = unitPoint;
                    }
                    List<IDrawObject> list2 = new();
                    list2.Add(lineTool);
                    list2.Add(lineTool2);
                    result = list2;
                }
            }
            return result;
        }

        private static List<IDrawObject> smethod_15(CurveTool curveTool_0, int int_1, CurveTool curveTool_1, int int_2, LineTool lineTool_0, List<IDrawObject> list_0)
        {
            List<IDrawObject> result = null;
            List<LineTool> list = smethod_12(curveTool_0);
            if (list != null && list.Count > 1)
            {
                LineTool lineTool = list.First();
                LineTool lineTool2 = list.Last();
                if (lineTool != null && lineTool2 != null)
                {
                    UnitPoint unitPoint_ = UnitPoint.Empty;
                    UnitPoint unitPoint_2 = UnitPoint.Empty;
                    int num = IntersectionHelper.CurveLineIntersection(curveTool_1, lineTool, ref unitPoint_, ref unitPoint_2, bool_0: false);
                    UnitPoint unitPoint = unitPoint_;
                    if (num > 0 && unitPoint != UnitPoint.Empty)
                    {
                        if (list_0[int_1].ObjectType == CommonEnums.eShape.Arc)
                        {
                            ArcTool arcTool = list_0[int_1] as ArcTool;
                            UnitPoint connectionPoint = ShapeHelper.GetConnectionPoint(arcTool, curveTool_0, CommonConstants.CamCorrectCountourTolerance);
                            bool flag;
                            UnitPoint unitPoint_3 = (flag = ShapeHelper.smethod_66(arcTool, connectionPoint)) ? unitPoint : connectionPoint;
                            UnitPoint unitPoint_4 = flag ? connectionPoint : unitPoint;
                            if (flag)
                            {
                                arcTool.ArcParam.SpExtendedDistance = PointHelper.Distance(unitPoint_3, unitPoint_4);
                                arcTool.ArcParam.StartPoint = unitPoint;
                            }
                            else
                            {
                                arcTool.ArcParam.EpExtendedDistance = PointHelper.Distance(unitPoint_3, unitPoint_4);
                                arcTool.ArcParam.EndPoint = unitPoint;
                            }
                        }
                        else if (list_0[int_1].ObjectType == CommonEnums.eShape.Curve)
                        {
                            CurveTool curveTool = list_0[int_1] as CurveTool;
                            UnitPoint connectionPoint2 = ShapeHelper.GetConnectionPoint(curveTool, curveTool_0, CommonConstants.CamCorrectCountourTolerance);
                            bool flag2;
                            UnitPoint unitPoint_5 = (flag2 = ShapeHelper.smethod_66(curveTool, connectionPoint2)) ? unitPoint : connectionPoint2;
                            UnitPoint unitPoint_6 = flag2 ? connectionPoint2 : unitPoint;
                            if (flag2)
                            {
                                curveTool.CurveParam.SpExtendedDistance = PointHelper.Distance(unitPoint_5, unitPoint_6);
                                curveTool.CurveParam.StartPoint = unitPoint;
                            }
                            else
                            {
                                curveTool.CurveParam.EpExtendedDistance = PointHelper.Distance(unitPoint_5, unitPoint_6);
                                curveTool.CurveParam.EndPoint = unitPoint;
                            }
                        }
                        lineTool.LineParam.StartPoint = unitPoint;
                    }
                    unitPoint = LineHelper.LinesIntersectPoint(lineTool2.LineParam.StartPoint, lineTool2.LineParam.EndPoint, lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint, bool_0: true, bool_1: true);
                    if (unitPoint != UnitPoint.Empty)
                    {
                        LineTool lineTool3 = list_0[int_2] as LineTool;
                        UnitPoint connectionPoint3 = ShapeHelper.GetConnectionPoint(list_0[int_2], curveTool_0, CommonConstants.CamCorrectCountourTolerance);
                        bool flag3;
                        UnitPoint unitPoint_7 = (flag3 = ShapeHelper.smethod_66(lineTool3, connectionPoint3)) ? unitPoint : connectionPoint3;
                        UnitPoint unitPoint_8 = flag3 ? connectionPoint3 : unitPoint;
                        if (flag3)
                        {
                            lineTool3.LineParam.SpExtendedDistance = PointHelper.Distance(unitPoint_7, unitPoint_8);
                            lineTool3.LineParam.StartPoint = unitPoint;
                        }
                        else
                        {
                            lineTool3.LineParam.EpExtendedDistance = PointHelper.Distance(unitPoint_7, unitPoint_8);
                            lineTool3.LineParam.EndPoint = unitPoint;
                        }
                        lineTool2.LineParam.EndPoint = unitPoint;
                    }
                    List<IDrawObject> list2 = new();
                    list2.Add(lineTool);
                    list2.Add(lineTool2);
                    result = list2;
                }
            }
            return result;
        }

        private static List<IDrawObject> smethod_16(CurveTool curveTool_0, int int_1, CurveTool curveTool_1, int int_2, CurveTool curveTool_2, List<IDrawObject> list_0)
        {
            List<IDrawObject> result = null;
            List<LineTool> list = smethod_12(curveTool_0);
            if (list != null && list.Count > 1)
            {
                LineTool lineTool = list.First();
                LineTool lineTool2 = list.Last();
                if (lineTool != null && lineTool2 != null)
                {
                    UnitPoint unitPoint_ = UnitPoint.Empty;
                    UnitPoint unitPoint_2 = UnitPoint.Empty;
                    int num = IntersectionHelper.CurveLineIntersection(curveTool_1, lineTool, ref unitPoint_, ref unitPoint_2, bool_0: false);
                    UnitPoint unitPoint = unitPoint_;
                    if (num > 0 && unitPoint != UnitPoint.Empty)
                    {
                        if (list_0[int_1].ObjectType == CommonEnums.eShape.Arc)
                        {
                            ArcTool arcTool = list_0[int_1] as ArcTool;
                            UnitPoint connectionPoint = ShapeHelper.GetConnectionPoint(arcTool, curveTool_0, CommonConstants.CamCorrectCountourTolerance);
                            bool flag;
                            UnitPoint unitPoint_3 = (flag = ShapeHelper.smethod_66(arcTool, connectionPoint)) ? unitPoint : connectionPoint;
                            UnitPoint unitPoint_4 = flag ? connectionPoint : unitPoint;
                            if (flag)
                            {
                                arcTool.ArcParam.SpExtendedDistance = PointHelper.Distance(unitPoint_3, unitPoint_4);
                                arcTool.ArcParam.StartPoint = unitPoint;
                            }
                            else
                            {
                                arcTool.ArcParam.EpExtendedDistance = PointHelper.Distance(unitPoint_3, unitPoint_4);
                                arcTool.ArcParam.EndPoint = unitPoint;
                            }
                        }
                        else if (list_0[int_1].ObjectType == CommonEnums.eShape.Curve)
                        {
                            CurveTool curveTool = list_0[int_1] as CurveTool;
                            UnitPoint connectionPoint2 = ShapeHelper.GetConnectionPoint(curveTool, curveTool_0, CommonConstants.CamCorrectCountourTolerance);
                            bool flag2;
                            UnitPoint unitPoint_5 = (flag2 = ShapeHelper.smethod_66(curveTool, connectionPoint2)) ? unitPoint : connectionPoint2;
                            UnitPoint unitPoint_6 = flag2 ? connectionPoint2 : unitPoint;
                            if (flag2)
                            {
                                curveTool.CurveParam.SpExtendedDistance = PointHelper.Distance(unitPoint_5, unitPoint_6);
                                curveTool.CurveParam.StartPoint = unitPoint;
                            }
                            else
                            {
                                curveTool.CurveParam.EpExtendedDistance = PointHelper.Distance(unitPoint_5, unitPoint_6);
                                curveTool.CurveParam.EndPoint = unitPoint;
                            }
                        }
                        lineTool.LineParam.StartPoint = unitPoint;
                    }
                    unitPoint_ = UnitPoint.Empty;
                    unitPoint_2 = UnitPoint.Empty;
                    num = IntersectionHelper.CurveLineIntersection(curveTool_2, lineTool2, ref unitPoint_, ref unitPoint_2, bool_0: true);
                    unitPoint = unitPoint_;
                    if (num > 0 && unitPoint != UnitPoint.Empty)
                    {
                        if (list_0[int_2].ObjectType == CommonEnums.eShape.Arc)
                        {
                            ArcTool arcTool2 = list_0[int_2] as ArcTool;
                            UnitPoint connectionPoint3 = ShapeHelper.GetConnectionPoint(arcTool2, curveTool_0, CommonConstants.CamCorrectCountourTolerance);
                            bool flag3;
                            UnitPoint unitPoint_7 = (flag3 = ShapeHelper.smethod_66(arcTool2, connectionPoint3)) ? unitPoint : connectionPoint3;
                            UnitPoint unitPoint_8 = flag3 ? connectionPoint3 : unitPoint;
                            if (flag3)
                            {
                                arcTool2.ArcParam.SpExtendedDistance = PointHelper.Distance(unitPoint_7, unitPoint_8);
                                arcTool2.ArcParam.StartPoint = unitPoint;
                            }
                            else
                            {
                                arcTool2.ArcParam.EpExtendedDistance = PointHelper.Distance(unitPoint_7, unitPoint_8);
                                arcTool2.ArcParam.EndPoint = unitPoint;
                            }
                        }
                        else if (list_0[int_2].ObjectType == CommonEnums.eShape.Curve)
                        {
                            CurveTool curveTool2 = list_0[int_2] as CurveTool;
                            UnitPoint connectionPoint4 = ShapeHelper.GetConnectionPoint(curveTool2, curveTool_0, CommonConstants.CamCorrectCountourTolerance);
                            bool flag4;
                            UnitPoint unitPoint_9 = (flag4 = ShapeHelper.smethod_66(curveTool2, connectionPoint4)) ? unitPoint : connectionPoint4;
                            UnitPoint unitPoint_10 = flag4 ? connectionPoint4 : unitPoint;
                            if (flag4)
                            {
                                curveTool2.CurveParam.SpExtendedDistance = PointHelper.Distance(unitPoint_9, unitPoint_10);
                                curveTool2.CurveParam.StartPoint = unitPoint;
                            }
                            else
                            {
                                curveTool2.CurveParam.EpExtendedDistance = PointHelper.Distance(unitPoint_9, unitPoint_10);
                                curveTool2.CurveParam.EndPoint = unitPoint;
                            }
                        }
                        lineTool2.LineParam.EndPoint = unitPoint;
                    }
                    List<IDrawObject> list2 = new();
                    list2.Add(lineTool);
                    list2.Add(lineTool2);
                    result = list2;
                }
            }
            return result;
        }

        private static List<List<IDrawObject>> smethod_18(List<List<IDrawObject>> list_0)
        {
            for (int i = 0; i < list_0.Count && i != list_0.Count - 1; i++)
            {
                int index = i;
                int nextIndex = ShapeHelper.GetNextIndex(i, list_0.Count);
                List<IDrawObject> list = list_0[index];
                if (list == null || list.Count == 0)
                {
                    continue;
                }
                List<IDrawObject> list2 = list_0[nextIndex];
                if (list2 == null || list2.Count == 0)
                {
                    continue;
                }
                IDrawObject drawObject = list.LastOrDefault();
                if (drawObject != null)
                {
                    IDrawObject drawObject2 = list2.FirstOrDefault();
                    if (drawObject2 != null)
                    {
                        smethod_19(drawObject, drawObject2, bool_0: true);
                    }
                }
            }
            return list_0;
        }

        private static void smethod_19(IDrawObject idrawObject_0, IDrawObject idrawObject_1, bool bool_0 = false)
        {
            if (idrawObject_0.ObjectType == CommonEnums.eShape.Line && idrawObject_1.ObjectType == CommonEnums.eShape.Line && !ShapeHelper.IsObjectsConnected(idrawObject_0, idrawObject_1, CommonConstants.ConnectionTolerance))
            {
                LineTool lineTool = idrawObject_0 as LineTool;
                LineTool lineTool2 = idrawObject_1 as LineTool;
                UnitPoint unitPoint = LineHelper.LinesIntersectPoint(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint, lineTool2.LineParam.StartPoint, lineTool2.LineParam.EndPoint, bool_0, bool_0);
                if (!(unitPoint == UnitPoint.Empty))
                {
                    lineTool.LineParam.EndPoint = unitPoint;
                    lineTool2.LineParam.StartPoint = unitPoint;
                }
            }
        }

        private static bool smethod_20(IDrawObject idrawObject_0, List<IDrawObject> list_0, ref IDrawObject idrawObject_1, ref List<IDrawObject> list_1, ref IDrawObject idrawObject_2)
        {
            int num = list_0.IndexOf(idrawObject_0);
            if (num < 0)
            {
                return false;
            }
            int previousIndex = ShapeHelper.GetPreviousIndex(num, list_0.Count);
            if (previousIndex < 0)
            {
                return false;
            }
            int nextIndex = ShapeHelper.GetNextIndex(num, list_0.Count);
            if (nextIndex < 0)
            {
                return false;
            }
            IDrawObject drawObject = list_0[previousIndex];
            if (drawObject == null)
            {
                return false;
            }
            IDrawObject drawObject2 = list_0[nextIndex];
            if (drawObject2 == null)
            {
                return false;
            }
            list_1 = new List<IDrawObject> { idrawObject_0 };
            bool flag = false;
            while (drawObject2.ShapeParam.IsGeneratedObject())
            {
                list_1.Add(drawObject2);
                nextIndex = ShapeHelper.GetNextIndex(nextIndex, list_0.Count);
                if (nextIndex >= 0)
                {
                    drawObject2 = list_0[nextIndex];
                    if (drawObject2 == null)
                    {
                        flag = true;
                        break;
                    }
                    continue;
                }
                flag = true;
                break;
            }
            if (flag)
            {
                return false;
            }
            idrawObject_1 = drawObject;
            idrawObject_2 = drawObject2;
            return true;
        }

        private static double smethod_21(UnitPoint unitPoint_0, UnitPoint unitPoint_1, UnitPoint unitPoint_2, double double_1, CommonEnums.eArc3PDirection eArc3PDirection_0, CommonEnums.eShape eShape_0)
        {
            if (eShape_0 == CommonEnums.eShape.Curve)
            {
                CurveTool curve = CurveTool.GetCurve(new CurveParameter(unitPoint_2, double_1, unitPoint_0, unitPoint_1, eArc3PDirection_0));
                return ArcHelper.GetCurveLenght(curve.CurveParam);
            }
            ArcTool arc = ArcTool.GetArc(new ArcParameter(unitPoint_2, double_1, unitPoint_0, unitPoint_1, eArc3PDirection_0));
            return ArcHelper.GetArcLenght(arc.ArcParam);
        }

        private static UnitPoint smethod_22(double double_1, double double_2, UnitPoint unitPoint_0)
        {
            return HitUtil.LineEndpointFloating(unitPoint_0, ConversionHelper.DegressToRadians(double_1), double_2, bool_0: false);
        }

        private static UnitPoint smethod_23(CurveTool curveTool_0, CommonEnums.eArc3PDirection eArc3PDirection_0)
        {
            if (eArc3PDirection_0 == CommonEnums.eArc3PDirection.kCW)
            {
                double arcSweepAngle = ArcHelper.GetArcSweepAngle(curveTool_0.CurveParam.Radius, curveTool_0.ShapeParam.SpExtendedDistance);
                double num = curveTool_0.CurveParam.StartAngle - arcSweepAngle;
                UnitPoint unitPoint = CircleHelper.PointOnCircle(curveTool_0.CurveParam.CenterPoint, curveTool_0.CurveParam.Radius, ConversionHelper.DegressToRadians(num));
                if (!ArcHelper.IsPointOnCurve(curveTool_0.CurveParam, unitPoint))
                {
                    num = curveTool_0.CurveParam.StartAngle + arcSweepAngle;
                    unitPoint = CircleHelper.PointOnCircle(curveTool_0.CurveParam.CenterPoint, curveTool_0.CurveParam.Radius, ConversionHelper.DegressToRadians(num));
                }
                return unitPoint;
            }
            double arcSweepAngle2 = ArcHelper.GetArcSweepAngle(curveTool_0.CurveParam.Radius, curveTool_0.ShapeParam.EpExtendedDistance);
            double num2 = curveTool_0.CurveParam.EndAngle - arcSweepAngle2;
            UnitPoint unitPoint2 = CircleHelper.PointOnCircle(curveTool_0.CurveParam.CenterPoint, curveTool_0.CurveParam.Radius, ConversionHelper.DegressToRadians(num2));
            if (!ArcHelper.IsPointOnCurve(curveTool_0.CurveParam, unitPoint2))
            {
                num2 = curveTool_0.CurveParam.EndAngle + arcSweepAngle2;
                unitPoint2 = CircleHelper.PointOnCircle(curveTool_0.CurveParam.CenterPoint, curveTool_0.CurveParam.Radius, ConversionHelper.DegressToRadians(num2));
            }
            return unitPoint2;
        }

        private static CurveTool smethod_24(CommonEnums.eArc3PDirection eArc3PDirection_0, UnitPoint unitPoint_0, UnitPoint unitPoint_1, UnitPoint unitPoint_2, double double_1)
        {
            CurveParameter curveParameter = new(unitPoint_0, double_1 / 2.0, unitPoint_1, unitPoint_2, eArc3PDirection_0);
            curveParameter.IsGenerated = true;
            CurveParameter curveParameter_ = curveParameter;
            return CurveTool.GetCurve(curveParameter_);
        }

        private static CurveTool smethod_25(CommonEnums.eArc3PDirection eArc3PDirection_0, UnitPoint unitPoint_0, UnitPoint unitPoint_1, UnitPoint unitPoint_2, double double_1)
        {
            CurveParameter curveParameter = new(unitPoint_0, double_1 / 2.0, unitPoint_1, unitPoint_2, eArc3PDirection_0);
            curveParameter.IsGenerated = true;
            CurveParameter curveParameter_ = curveParameter;
            return CurveTool.GetCurve(curveParameter_);
        }

        private static LineTool smethod_26(LineTool lineTool_0, double double_1, CloseShapeTool closeShapeTool_0)
        {
            LineParameter lineParameter_ = OffsetHelper.OffsetLine(lineTool_0.LineParam, double_1 / 2.0, bool_0: true, closeShapeTool_0);
            return LineTool.GetLine(lineParameter_);
        }

        private static CurveTool smethod_27(CurveTool curveTool_0, double double_1, CommonEnums.eArc3PDirection eArc3PDirection_0, bool bool_0 = true)
        {
            CurveParameter curveParameter_ = OffsetHelper.OffsetCurve(curveTool_0.CurveParam, double_1 / 2.0, bool_0, eArc3PDirection_0);
            return CurveTool.GetCurve(curveParameter_);
        }

        private static void smethod_28(IDrawObject idrawObject_0, IDrawObject idrawObject_1, IDrawObject idrawObject_2)
        {
            List<IDrawObject> list = new();
            list.Add(idrawObject_0);
            list.Add(idrawObject_1);
            list.Add(idrawObject_2);
            List<IDrawObject> list_ = list;
            ShapeHelper.ArrangeShapesInStartEndFormat(ref list_);
        }

        private static bool smethod_29(IDrawObject idrawObject_0, IDrawObject idrawObject_1, UnitPoint unitPoint_0, double double_1 = 0.0)
        {
            bool flag = false;
            bool flag2 = false;
            if (idrawObject_0.ObjectType == CommonEnums.eShape.Line && idrawObject_1.ObjectType == CommonEnums.eShape.Line)
            {
                LineTool lineTool = idrawObject_0 as LineTool;
                LineTool lineTool2 = idrawObject_1 as LineTool;
                flag = LineHelper.IsPointInLine(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint, unitPoint_0, double_1);
                flag2 = LineHelper.IsPointInLine(lineTool2.LineParam.StartPoint, lineTool2.LineParam.EndPoint, unitPoint_0, double_1);
            }
            else if (idrawObject_0.ObjectType == CommonEnums.eShape.Line && idrawObject_1.ObjectType == CommonEnums.eShape.Curve)
            {
                LineTool lineTool3 = idrawObject_0 as LineTool;
                CurveTool curveTool = idrawObject_1 as CurveTool;
                flag = LineHelper.IsPointInLine(lineTool3.LineParam.StartPoint, lineTool3.LineParam.EndPoint, unitPoint_0, double_1);
                flag2 = ArcHelper.IsPointOnCurve(curveTool.CurveParam, unitPoint_0, CommonConstants.LineIntersectionTolerance);
            }
            else if (idrawObject_0.ObjectType == CommonEnums.eShape.Curve && idrawObject_1.ObjectType == CommonEnums.eShape.Line)
            {
                CurveTool curveTool2 = idrawObject_0 as CurveTool;
                LineTool lineTool4 = idrawObject_1 as LineTool;
                flag = ArcHelper.IsPointOnCurve(curveTool2.CurveParam, unitPoint_0, CommonConstants.LineIntersectionTolerance);
                flag2 = LineHelper.IsPointInLine(lineTool4.LineParam.StartPoint, lineTool4.LineParam.EndPoint, unitPoint_0, double_1);
            }
            else if (idrawObject_0.ObjectType == CommonEnums.eShape.Curve && idrawObject_1.ObjectType == CommonEnums.eShape.Curve)
            {
                CurveTool curveTool3 = idrawObject_0 as CurveTool;
                CurveTool curveTool4 = idrawObject_1 as CurveTool;
                flag = ArcHelper.IsPointOnCurve(curveTool3.CurveParam, unitPoint_0, CommonConstants.LineIntersectionTolerance);
                flag2 = ArcHelper.IsPointOnCurve(curveTool4.CurveParam, unitPoint_0, CommonConstants.LineIntersectionTolerance);
            }
            if (!flag && !flag2)
            {
                return false;
            }
            return true;
        }

        internal static bool smethod_30(BevelCuttingType bevelCuttingType_0, bool bool_0)
        {
            switch (bevelCuttingType_0)
            {
                case BevelCuttingType.Top:
                    if (!bool_0)
                    {
                        return false;
                    }
                    break;
                case BevelCuttingType.Bottom:
                    if (bool_0)
                    {
                        return false;
                    }
                    break;
            }
            return true;
        }

    }
}
