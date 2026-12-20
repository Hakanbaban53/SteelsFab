using System;
using System.Collections.Generic;
using System.Linq;
using SteelsCAM.CadCam.CAMHelper;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.Canvases;
using SteelsCAM.DrawingGeometry;

namespace SteelsCAM.CadCam.CAM.Lead
{
    public class LeadValidationHelper
    {
        public static bool IsValidLeadInOutPoints(CloseShapeTool closeShapeTool_0, ref LeadPoint leadPoint_0, bool bool_0)
        {
            bool flag = leadPoint_0.LeadOutLength > 0.0;
            bool flag2 = leadPoint_0.LeadInLength > 0.0;
            bool flag3 = leadPoint_0.LeadOutLength > 0.0;
            bool flag4 = leadPoint_0.LeadInLength > 0.0;
            if (leadPoint_0.IsLeadInAsArcSelected)
            {
                if (bool_0)
                {
                    flag2 = HasLeadInOutLength(leadPoint_0.LeadInRadius);
                }
                else
                {
                    flag4 = HasLeadInOutLength(leadPoint_0.LeadInRadius);
                }
            }
            if (leadPoint_0.IsLeadOutAsArcSelected)
            {
                if (bool_0)
                {
                    flag = HasLeadInOutLength(leadPoint_0.LeadOutRadius);
                }
                else
                {
                    flag3 = HasLeadInOutLength(leadPoint_0.LeadOutRadius);
                }
            }
            bool flag5;
            if (bool_0)
            {
                flag5 = !flag2 || closeShapeTool_0.IsLeadPointValid(leadPoint_0.LeadInPoint, leadPoint_0.IsOuterLead, bool_1: true);
                if (flag5 && flag)
                {
                    flag5 = closeShapeTool_0.IsLeadPointValid(leadPoint_0.LeadOutPoint, leadPoint_0.IsOuterLead, bool_1: true);
                }
            }
            else
            {
                bool flag7;
                bool flag6 = !(flag7 = leadPoint_0 is BevelCloseShapeLeadPoint || leadPoint_0 is BevelLeadPoint) && leadPoint_0.DrawObjects.First().BevelOperationMode == CommonEnums.BevelOperationMode.Bevel;
                flag5 = !flag4 || flag6 || closeShapeTool_0.IsLeadPointValid(leadPoint_0.LeadInPoint, leadPoint_0.IsOuterLead, bool_1: true);
                if (flag5 && flag3 && !flag7 && leadPoint_0.DrawObjects.Last().BevelOperationMode != CommonEnums.BevelOperationMode.Bevel)
                {
                    flag5 = closeShapeTool_0.IsLeadPointValid(leadPoint_0.LeadOutPoint, leadPoint_0.IsOuterLead, bool_1: true);
                }
            }
            if (!(flag5 = (!flag5) ? smethod_0(leadPoint_0) : flag5))
            {
                return false;
            }
            return !CheckLeadPointCloseShapeIntersection(leadPoint_0, (CloseShapeTool)closeShapeTool_0.Clone());
        }

        public static bool HasLeadInOutLength(double double_0)
        {
            if (double_0 >= 0.0 && double_0 <= 0.0001)
            {
                return false;
            }
            return true;
        }

        public static bool IsValidLeadInOutPointsForOuterCloseShape(CloseShapeTool closeShapeTool_0, double double_0, double double_1, double double_2, double double_4, ref LeadPoint leadPoint_0, double double_6 = -1.0)
        {
            bool flag = leadPoint_0.LeadOutLength > 0.0;
            bool flag2 = leadPoint_0.LeadInLength > 0.0;
            if (leadPoint_0.IsLeadInAsArcSelected)
            {
                flag2 = double_2 > 0.0;
                if (double_6 != -1.0 || double_6 == 0.0)
                {
                    flag2 = false;
                }
            }
            else
            {
                flag2 = double_0 > 0.0;
            }
            if (leadPoint_0.IsLeadOutAsArcSelected)
            {
                flag = double_4 > 0.0;
                if (double_6 != -1.0 || double_6 == 0.0)
                {
                    flag = false;
                }
            }
            else
            {
                flag = double_1 > 0.0;
            }
            bool flag3 = !flag2 || closeShapeTool_0.IsLeadPointValid(leadPoint_0.LeadInPoint, leadPoint_0.IsOuterLead, bool_1: true);
            if (flag3 && flag)
            {
                flag3 = closeShapeTool_0.IsLeadPointValid(leadPoint_0.LeadOutPoint, leadPoint_0.IsOuterLead, bool_1: true);
            }
            if (!(flag3 = (!flag3) ? smethod_0(leadPoint_0) : flag3))
            {
                return false;
            }
            return !CheckLeadPointCloseShapeIntersection(leadPoint_0, (CloseShapeTool)closeShapeTool_0.Clone());
        }

        private static bool smethod_0(LeadPoint leadPoint_0)
        {
            bool flag = false;
            if (!(leadPoint_0 is ManualCommonCutLeadPoint) && !(leadPoint_0 is AutoCommonCutLeadPoint))
            {
                return flag;
            }
            foreach (CloseShapeTool closedShapeInnerObject in leadPoint_0.CamShape.CAMShapeParam.ClosedShapeInnerObjects)
            {
                bool flag2 = closedShapeInnerObject.IsPointInsideContour(leadPoint_0.LeadInPoint);
                bool flag3 = closedShapeInnerObject.IsPointInsideContour(leadPoint_0.LeadOutPoint);
                if ((flag2 || flag3) && (closedShapeInnerObject.IsPointOn(leadPoint_0.LiPointOnShape, bool_0: false) || closedShapeInnerObject.IsPointOn(leadPoint_0.LoPointOnShape, bool_0: false)))
                {
                    flag = true;
                }
                if (flag)
                {
                    break;
                }
            }
            return flag;
        }

        public static bool CheckLeadPointInsideCanvas(LeadPoint leadPoint_0, CamCanvas wpfcamCanvas_0, CommonEnums.CheckLeadPointValidation checkLeadPointValidation_0 = CommonEnums.CheckLeadPointValidation.Both)
        {
            bool result = true;
            switch (checkLeadPointValidation_0)
            {
                case CommonEnums.CheckLeadPointValidation.LeadInOnly:
                    {
                        IDrawObject idrawObject_ = LeadHelper.smethod_97(leadPoint_0, bool_2: true);
                        result = smethod_2(idrawObject_, wpfcamCanvas_0);
                        break;
                    }
                case CommonEnums.CheckLeadPointValidation.LeadOutOnly:
                    {
                        IDrawObject idrawObject_ = LeadHelper.smethod_97(leadPoint_0, bool_2: false);
                        result = smethod_2(idrawObject_, wpfcamCanvas_0);
                        break;
                    }
                case CommonEnums.CheckLeadPointValidation.Both:
                    {
                        IDrawObject idrawObject_ = LeadHelper.smethod_97(leadPoint_0, bool_2: true);
                        if (result = smethod_2(idrawObject_, wpfcamCanvas_0))
                        {
                            idrawObject_ = LeadHelper.smethod_97(leadPoint_0, bool_2: false);
                            result = smethod_2(idrawObject_, wpfcamCanvas_0);
                        }
                        break;
                    }
            }
            return result;
        }

        private static bool smethod_2(IDrawObject idrawObject_0, CamCanvas wpfcamCanvas_0)
        {
            if (idrawObject_0 == null)
            {
                return true;
            }

            CanvasContour contour;
            if (idrawObject_0.ObjectType == CommonEnums.eShape.Line && idrawObject_0 is LineTool line)
            {
                if (line.LineParam.Length.EqualsInPrecision4(0.0) || double.IsNaN(line.LineParam.Length))
                {
                    return true;
                }

                UnitPoint start = line.LineParam.StartPoint;
                UnitPoint end = line.LineParam.EndPoint;
                contour = new CanvasContour(new Avalonia.Point(start.XWhole, -start.YWhole),
                    [new(new Avalonia.Point(end.XWhole, -end.YWhole))]);
            }
            else
            {
                CurveTool curve = idrawObject_0.ObjectType switch
                {
                    CommonEnums.eShape.Arc => ArcHelper.ConvertArcToCurve((ArcTool)idrawObject_0),
                    CommonEnums.eShape.Curve => (CurveTool)idrawObject_0,
                    _ => null
                };
                if (curve == null)
                {
                    return false;
                }

                double length = ArcHelper.GetCurveLenght(curve.CurveParam);
                if (length.EqualsInPrecision4(0.0) || double.IsNaN(length))
                {
                    return true;
                }

                contour = CanvasContour.DescribeCadContours(curve).SingleOrDefault();
            }
            return contour != null && ShapeClippingHelper.ContainsLead(wpfcamCanvas_0.LeadValidationRegion, contour);
        }

        public static bool CheckLeadPointCloseShapeIntersection(LeadPoint leadPoint_0, CloseShapeTool closeShapeTool_0)
        {
            return CheckLeadPointCloseShapeIntersectionV2(leadPoint_0, closeShapeTool_0, bool_0: true, bool_1: true);
        }

        public static bool CheckLeadPointCloseShapeIntersection(LeadPoint leadPoint_0, CloseShapeTool closeShapeTool_0, bool bool_0, bool bool_1)
        {
            bool isLeadInAsArcSelected = leadPoint_0.IsLeadInAsArcSelected;
            bool isLeadOutAsArcSelected = leadPoint_0.IsLeadOutAsArcSelected;
            bool isLeadInAsArcSelected2 = leadPoint_0.IsLeadInAsArcSelected;
            bool isLeadOutAsArcSelected2 = leadPoint_0.IsLeadOutAsArcSelected;
            if (leadPoint_0 is OuterCloseShapeLeadPoint)
            {
                if (isLeadInAsArcSelected2 && isLeadOutAsArcSelected2)
                {
                    double radius = PointHelper.Distance(leadPoint_0.LeadInArcCenterPoint, leadPoint_0.LeadInPoint);
                    CurveParameter curveParameter = new(leadPoint_0.LeadInArcCenterPoint, radius, leadPoint_0.LeadInPoint, leadPoint_0.LiloPointOnShape, CommonEnums.eArc3PDirection.kCCW);
                    double radius2 = PointHelper.Distance(leadPoint_0.LeadOutArcCenterPoint, leadPoint_0.LeadOutPoint);
                    CurveParameter curveParameter2 = new(leadPoint_0.LeadOutArcCenterPoint, radius2, leadPoint_0.LiloPointOnShape, leadPoint_0.LeadOutPoint, CommonEnums.eArc3PDirection.kCCW);
                    IDrawObject item = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter);
                    IDrawObject item2 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter2);
                    List<IDrawObject> list = new();
                    list.Add(item);
                    list.Add(item2);
                    RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(list);
                    if (closeShapeTool_0.BoundingBox.IntersectsWith(boundingRectangle))
                    {
                        return smethod_5(closeShapeTool_0, curveParameter, curveParameter2, leadPoint_0.LiloPointOnShape, bool_0, bool_1);
                    }
                }
                else if (isLeadInAsArcSelected2 && !isLeadOutAsArcSelected2)
                {
                    double radius3 = PointHelper.Distance(leadPoint_0.LeadInArcCenterPoint, leadPoint_0.LeadInPoint);
                    CurveParameter curveParameter3 = new(leadPoint_0.LeadInArcCenterPoint, radius3, leadPoint_0.LeadInPoint, leadPoint_0.LiloPointOnShape, CommonEnums.eArc3PDirection.kCCW);
                    LineParameter lineParameter = new(leadPoint_0.LiloPointOnShape, leadPoint_0.LeadOutPoint);
                    IDrawObject item3 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter3);
                    IDrawObject item4 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter);
                    List<IDrawObject> list2 = new();
                    list2.Add(item3);
                    list2.Add(item4);
                    RectangleF boundingRectangle2 = RectangleHelper.GetBoundingRectangle(list2);
                    if (closeShapeTool_0.BoundingBox.IntersectsWith(boundingRectangle2))
                    {
                        return smethod_5(closeShapeTool_0, curveParameter3, lineParameter, leadPoint_0.LiloPointOnShape, bool_0, bool_1);
                    }
                }
                else if (!isLeadInAsArcSelected2 && isLeadOutAsArcSelected2)
                {
                    LineParameter lineParameter2 = new(leadPoint_0.LeadInPoint, leadPoint_0.LiloPointOnShape);
                    double radius4 = PointHelper.Distance(leadPoint_0.LeadOutArcCenterPoint, leadPoint_0.LeadOutPoint);
                    CurveParameter curveParameter4 = new(leadPoint_0.LeadOutArcCenterPoint, radius4, leadPoint_0.LiloPointOnShape, leadPoint_0.LeadOutPoint, CommonEnums.eArc3PDirection.kCCW);
                    IDrawObject item5 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter2);
                    IDrawObject item6 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter4);
                    List<IDrawObject> list3 = new();
                    list3.Add(item5);
                    list3.Add(item6);
                    RectangleF boundingRectangle3 = RectangleHelper.GetBoundingRectangle(list3);
                    if (closeShapeTool_0.BoundingBox.IntersectsWith(boundingRectangle3))
                    {
                        return smethod_5(closeShapeTool_0, lineParameter2, curveParameter4, leadPoint_0.LiloPointOnShape, bool_0, bool_1);
                    }
                }
                else
                {
                    LineParameter lineParameter3 = new(leadPoint_0.LeadInPoint, leadPoint_0.LiloPointOnShape);
                    LineParameter lineParameter4 = new(leadPoint_0.LiloPointOnShape, leadPoint_0.LeadOutPoint);
                    IDrawObject item7 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter3);
                    IDrawObject item8 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter4);
                    List<IDrawObject> list4 = new();
                    list4.Add(item7);
                    list4.Add(item8);
                    RectangleF boundingRectangle4 = RectangleHelper.GetBoundingRectangle(list4);
                    if (closeShapeTool_0.BoundingBox.IntersectsWith(boundingRectangle4))
                    {
                        return smethod_5(closeShapeTool_0, lineParameter3, lineParameter4, leadPoint_0.LiloPointOnShape, bool_0, bool_1);
                    }
                }
                return false;
            }
            if (leadPoint_0 is AutoOrderedCommonCutLeadPoint)
            {
                UnitPoint unitPoint = leadPoint_0.IsLiloPointOnShapeDifferent ? leadPoint_0.LiPointOnShape : leadPoint_0.LiloPointOnShape;
                UnitPoint unitPoint2 = leadPoint_0.IsLiloPointOnShapeDifferent ? leadPoint_0.LoPointOnShape : leadPoint_0.LiloPointOnShape;
                if (leadPoint_0.IsOuterLead && leadPoint_0 is AutoOrderedCommonCutLeadPoint autoOrderedCommonCutLeadPoint)
                {
                    if (bool_0 && !autoOrderedCommonCutLeadPoint.OriginalLiPointOnShape.IsEmpty)
                    {
                        unitPoint = autoOrderedCommonCutLeadPoint.OriginalLiPointOnShape;
                    }
                    if (bool_1 && !autoOrderedCommonCutLeadPoint.OriginalLoPointOnShape.IsEmpty)
                    {
                        unitPoint2 = autoOrderedCommonCutLeadPoint.OriginalLoPointOnShape;
                    }
                }
                if (closeShapeTool_0.IsOuterShape)
                {
                    if (isLeadInAsArcSelected2 && isLeadOutAsArcSelected2)
                    {
                        double radius5 = PointHelper.Distance(leadPoint_0.LeadInArcCenterPoint, leadPoint_0.LeadInPoint);
                        CurveParameter curveParameter5 = new(leadPoint_0.LeadInArcCenterPoint, radius5, leadPoint_0.LeadInPoint, unitPoint, CommonEnums.eArc3PDirection.kCCW);
                        double radius6 = PointHelper.Distance(leadPoint_0.LeadOutArcCenterPoint, leadPoint_0.LeadOutPoint);
                        CurveParameter curveParameter6 = new(leadPoint_0.LeadOutArcCenterPoint, radius6, unitPoint2, leadPoint_0.LeadOutPoint, CommonEnums.eArc3PDirection.kCCW);
                        IDrawObject item9 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter5);
                        IDrawObject item10 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter6);
                        List<IDrawObject> list5 = new();
                        list5.Add(item9);
                        list5.Add(item10);
                        RectangleF boundingRectangle5 = RectangleHelper.GetBoundingRectangle(list5);
                        if (closeShapeTool_0.BoundingBox.IntersectsWith(boundingRectangle5))
                        {
                            return smethod_6(closeShapeTool_0, curveParameter5, curveParameter6, unitPoint, unitPoint2, bool_0, bool_1);
                        }
                    }
                    else if (isLeadInAsArcSelected2 && !isLeadOutAsArcSelected2)
                    {
                        double radius7 = PointHelper.Distance(leadPoint_0.LeadInArcCenterPoint, leadPoint_0.LeadInPoint);
                        CurveParameter curveParameter7 = new(leadPoint_0.LeadInArcCenterPoint, radius7, leadPoint_0.LeadInPoint, unitPoint, CommonEnums.eArc3PDirection.kCCW);
                        LineParameter lineParameter5 = new(unitPoint2, leadPoint_0.LeadOutPoint);
                        IDrawObject item11 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter7);
                        IDrawObject item12 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter5);
                        List<IDrawObject> list6 = new();
                        list6.Add(item11);
                        list6.Add(item12);
                        RectangleF boundingRectangle6 = RectangleHelper.GetBoundingRectangle(list6);
                        if (closeShapeTool_0.BoundingBox.IntersectsWith(boundingRectangle6))
                        {
                            return smethod_6(closeShapeTool_0, curveParameter7, lineParameter5, unitPoint, unitPoint2, bool_0, bool_1);
                        }
                    }
                    else if (!isLeadInAsArcSelected2 && isLeadOutAsArcSelected2)
                    {
                        LineParameter lineParameter6 = new(leadPoint_0.LeadInPoint, unitPoint);
                        double radius8 = PointHelper.Distance(leadPoint_0.LeadOutArcCenterPoint, leadPoint_0.LeadOutPoint);
                        CurveParameter curveParameter8 = new(leadPoint_0.LeadOutArcCenterPoint, radius8, unitPoint2, leadPoint_0.LeadOutPoint, CommonEnums.eArc3PDirection.kCCW);
                        IDrawObject item13 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter6);
                        IDrawObject item14 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter8);
                        List<IDrawObject> list7 = new();
                        list7.Add(item13);
                        list7.Add(item14);
                        RectangleF boundingRectangle7 = RectangleHelper.GetBoundingRectangle(list7);
                        if (closeShapeTool_0.BoundingBox.IntersectsWith(boundingRectangle7))
                        {
                            return smethod_6(closeShapeTool_0, lineParameter6, curveParameter8, unitPoint, unitPoint2, bool_0, bool_1);
                        }
                    }
                    else
                    {
                        LineParameter lineParameter7 = new(leadPoint_0.LeadInPoint, unitPoint);
                        LineParameter lineParameter8 = new(unitPoint2, leadPoint_0.LeadOutPoint);
                        IDrawObject item15 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter7);
                        IDrawObject item16 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter8);
                        List<IDrawObject> list8 = new();
                        list8.Add(item15);
                        list8.Add(item16);
                        RectangleF boundingRectangle8 = RectangleHelper.GetBoundingRectangle(list8);
                        if (closeShapeTool_0.BoundingBox.IntersectsWith(boundingRectangle8))
                        {
                            return smethod_6(closeShapeTool_0, lineParameter7, lineParameter8, unitPoint, unitPoint2, bool_0, bool_1);
                        }
                    }
                    return false;
                }
                if (isLeadInAsArcSelected && isLeadOutAsArcSelected)
                {
                    double radius9 = PointHelper.Distance(leadPoint_0.LeadInArcCenterPoint, leadPoint_0.LeadInPoint);
                    CurveParameter curveParameter9 = new(leadPoint_0.LeadInArcCenterPoint, radius9, leadPoint_0.LeadInPoint, unitPoint, CommonEnums.eArc3PDirection.kCCW);
                    double radius10 = PointHelper.Distance(leadPoint_0.LeadOutArcCenterPoint, leadPoint_0.LeadOutPoint);
                    CurveParameter curveParameter10 = new(leadPoint_0.LeadOutArcCenterPoint, radius10, unitPoint2, leadPoint_0.LeadOutPoint, CommonEnums.eArc3PDirection.kCCW);
                    IDrawObject item17 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter9);
                    IDrawObject item18 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter10);
                    List<IDrawObject> list9 = new();
                    list9.Add(item17);
                    list9.Add(item18);
                    RectangleF boundingRectangle9 = RectangleHelper.GetBoundingRectangle(list9);
                    if (closeShapeTool_0.BoundingBox.IntersectsWith(boundingRectangle9))
                    {
                        return smethod_6(closeShapeTool_0, curveParameter9, curveParameter10, unitPoint, unitPoint2, bool_0, bool_1);
                    }
                }
                else if (isLeadInAsArcSelected && !isLeadOutAsArcSelected)
                {
                    double radius11 = PointHelper.Distance(leadPoint_0.LeadInArcCenterPoint, leadPoint_0.LeadInPoint);
                    CurveParameter curveParameter11 = new(leadPoint_0.LeadInArcCenterPoint, radius11, leadPoint_0.LeadInPoint, unitPoint, CommonEnums.eArc3PDirection.kCCW);
                    LineParameter lineParameter9 = new(unitPoint2, leadPoint_0.LeadOutPoint);
                    IDrawObject item19 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter11);
                    IDrawObject item20 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter9);
                    List<IDrawObject> list10 = new();
                    list10.Add(item19);
                    list10.Add(item20);
                    RectangleF boundingRectangle10 = RectangleHelper.GetBoundingRectangle(list10);
                    if (closeShapeTool_0.BoundingBox.IntersectsWith(boundingRectangle10))
                    {
                        return smethod_6(closeShapeTool_0, curveParameter11, lineParameter9, unitPoint, unitPoint2, bool_0, bool_1);
                    }
                }
                else if (!isLeadInAsArcSelected && isLeadOutAsArcSelected)
                {
                    LineParameter lineParameter10 = new(leadPoint_0.LeadInPoint, unitPoint);
                    double radius12 = PointHelper.Distance(leadPoint_0.LeadOutArcCenterPoint, leadPoint_0.LeadOutPoint);
                    CurveParameter curveParameter12 = new(leadPoint_0.LeadOutArcCenterPoint, radius12, unitPoint2, leadPoint_0.LeadOutPoint, CommonEnums.eArc3PDirection.kCCW);
                    IDrawObject item21 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter10);
                    IDrawObject item22 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter12);
                    List<IDrawObject> list11 = new();
                    list11.Add(item21);
                    list11.Add(item22);
                    RectangleF boundingRectangle11 = RectangleHelper.GetBoundingRectangle(list11);
                    if (closeShapeTool_0.BoundingBox.IntersectsWith(boundingRectangle11))
                    {
                        return smethod_6(closeShapeTool_0, lineParameter10, curveParameter12, unitPoint, unitPoint2, bool_0, bool_1);
                    }
                }
                else
                {
                    LineParameter lineParameter11 = new(leadPoint_0.LeadInPoint, unitPoint);
                    LineParameter lineParameter12 = new(unitPoint2, leadPoint_0.LeadOutPoint);
                    IDrawObject item23 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter11);
                    IDrawObject item24 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter12);
                    List<IDrawObject> list12 = new();
                    list12.Add(item23);
                    list12.Add(item24);
                    RectangleF boundingRectangle12 = RectangleHelper.GetBoundingRectangle(list12);
                    if (closeShapeTool_0.BoundingBox.IntersectsWith(boundingRectangle12))
                    {
                        return smethod_6(closeShapeTool_0, lineParameter11, lineParameter12, unitPoint, unitPoint2, bool_0, bool_1);
                    }
                }
            }
            if (leadPoint_0 is LastCutEdgeLeadPoint)
            {
                UnitPoint unitPoint3 = leadPoint_0.IsLiloPointOnShapeDifferent ? leadPoint_0.LiPointOnShape : leadPoint_0.LiloPointOnShape;
                UnitPoint unitPoint4 = leadPoint_0.IsLiloPointOnShapeDifferent ? leadPoint_0.LoPointOnShape : leadPoint_0.LiloPointOnShape;
                if (closeShapeTool_0.IsOuterShape)
                {
                    if (isLeadInAsArcSelected2 && isLeadOutAsArcSelected2)
                    {
                        double radius13 = PointHelper.Distance(leadPoint_0.LeadInArcCenterPoint, leadPoint_0.LeadInPoint);
                        CurveParameter curveParameter13 = new(leadPoint_0.LeadInArcCenterPoint, radius13, leadPoint_0.LeadInPoint, unitPoint3, CommonEnums.eArc3PDirection.kCCW);
                        double radius14 = PointHelper.Distance(leadPoint_0.LeadOutArcCenterPoint, leadPoint_0.LeadOutPoint);
                        CurveParameter curveParameter14 = new(leadPoint_0.LeadOutArcCenterPoint, radius14, unitPoint4, leadPoint_0.LeadOutPoint, CommonEnums.eArc3PDirection.kCCW);
                        IDrawObject item25 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter13);
                        IDrawObject item26 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter14);
                        List<IDrawObject> list13 = new();
                        list13.Add(item25);
                        list13.Add(item26);
                        RectangleF boundingRectangle13 = RectangleHelper.GetBoundingRectangle(list13);
                        if (closeShapeTool_0.BoundingBox.IntersectsWith(boundingRectangle13))
                        {
                            return smethod_6(closeShapeTool_0, curveParameter13, curveParameter14, unitPoint3, unitPoint4, bool_0, bool_1);
                        }
                    }
                    else if (isLeadInAsArcSelected2 && !isLeadOutAsArcSelected2)
                    {
                        double radius15 = PointHelper.Distance(leadPoint_0.LeadInArcCenterPoint, leadPoint_0.LeadInPoint);
                        CurveParameter curveParameter15 = new(leadPoint_0.LeadInArcCenterPoint, radius15, leadPoint_0.LeadInPoint, unitPoint3, CommonEnums.eArc3PDirection.kCCW);
                        LineParameter lineParameter13 = new(unitPoint4, leadPoint_0.LeadOutPoint);
                        IDrawObject item27 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter15);
                        IDrawObject item28 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter13);
                        List<IDrawObject> list14 = new();
                        list14.Add(item27);
                        list14.Add(item28);
                        RectangleF boundingRectangle14 = RectangleHelper.GetBoundingRectangle(list14);
                        if (closeShapeTool_0.BoundingBox.IntersectsWith(boundingRectangle14))
                        {
                            return smethod_6(closeShapeTool_0, curveParameter15, lineParameter13, unitPoint3, unitPoint4, bool_0, bool_1);
                        }
                    }
                    else if (!isLeadInAsArcSelected2 && isLeadOutAsArcSelected2)
                    {
                        LineParameter lineParameter14 = new(leadPoint_0.LeadInPoint, unitPoint3);
                        double radius16 = PointHelper.Distance(leadPoint_0.LeadOutArcCenterPoint, leadPoint_0.LeadOutPoint);
                        CurveParameter curveParameter16 = new(leadPoint_0.LeadOutArcCenterPoint, radius16, unitPoint4, leadPoint_0.LeadOutPoint, CommonEnums.eArc3PDirection.kCCW);
                        IDrawObject item29 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter14);
                        IDrawObject item30 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter16);
                        List<IDrawObject> list15 = new();
                        list15.Add(item29);
                        list15.Add(item30);
                        RectangleF boundingRectangle15 = RectangleHelper.GetBoundingRectangle(list15);
                        if (closeShapeTool_0.BoundingBox.IntersectsWith(boundingRectangle15))
                        {
                            return smethod_6(closeShapeTool_0, lineParameter14, curveParameter16, unitPoint3, unitPoint4, bool_0, bool_1);
                        }
                    }
                    else
                    {
                        LineParameter lineParameter15 = new(leadPoint_0.LeadInPoint, unitPoint3);
                        LineParameter lineParameter16 = new(unitPoint4, leadPoint_0.LeadOutPoint);
                        IDrawObject item31 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter15);
                        IDrawObject item32 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter16);
                        List<IDrawObject> list16 = new();
                        list16.Add(item31);
                        list16.Add(item32);
                        RectangleF boundingRectangle16 = RectangleHelper.GetBoundingRectangle(list16);
                        if (closeShapeTool_0.BoundingBox.IntersectsWith(boundingRectangle16))
                        {
                            return smethod_6(closeShapeTool_0, lineParameter15, lineParameter16, unitPoint3, unitPoint4, bool_0, bool_1);
                        }
                    }
                    return false;
                }
                if (isLeadInAsArcSelected && isLeadOutAsArcSelected)
                {
                    double radius17 = PointHelper.Distance(leadPoint_0.LeadInArcCenterPoint, leadPoint_0.LeadInPoint);
                    CurveParameter curveParameter17 = new(leadPoint_0.LeadInArcCenterPoint, radius17, leadPoint_0.LeadInPoint, unitPoint3, CommonEnums.eArc3PDirection.kCCW);
                    double radius18 = PointHelper.Distance(leadPoint_0.LeadOutArcCenterPoint, leadPoint_0.LeadOutPoint);
                    CurveParameter curveParameter18 = new(leadPoint_0.LeadOutArcCenterPoint, radius18, unitPoint4, leadPoint_0.LeadOutPoint, CommonEnums.eArc3PDirection.kCCW);
                    IDrawObject item33 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter17);
                    IDrawObject item34 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter18);
                    List<IDrawObject> list17 = new();
                    list17.Add(item33);
                    list17.Add(item34);
                    RectangleF boundingRectangle17 = RectangleHelper.GetBoundingRectangle(list17);
                    if (closeShapeTool_0.BoundingBox.IntersectsWith(boundingRectangle17))
                    {
                        return smethod_6(closeShapeTool_0, curveParameter17, curveParameter18, unitPoint3, unitPoint4, bool_0, bool_1);
                    }
                }
                else if (isLeadInAsArcSelected && !isLeadOutAsArcSelected)
                {
                    double radius19 = PointHelper.Distance(leadPoint_0.LeadInArcCenterPoint, leadPoint_0.LeadInPoint);
                    CurveParameter curveParameter19 = new(leadPoint_0.LeadInArcCenterPoint, radius19, leadPoint_0.LeadInPoint, unitPoint3, CommonEnums.eArc3PDirection.kCCW);
                    LineParameter lineParameter17 = new(unitPoint4, leadPoint_0.LeadOutPoint);
                    IDrawObject item35 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter19);
                    IDrawObject item36 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter17);
                    List<IDrawObject> list18 = new();
                    list18.Add(item35);
                    list18.Add(item36);
                    RectangleF boundingRectangle18 = RectangleHelper.GetBoundingRectangle(list18);
                    if (closeShapeTool_0.BoundingBox.IntersectsWith(boundingRectangle18))
                    {
                        return smethod_6(closeShapeTool_0, curveParameter19, lineParameter17, unitPoint3, unitPoint4, bool_0, bool_1);
                    }
                }
                else if (!isLeadInAsArcSelected && isLeadOutAsArcSelected)
                {
                    LineParameter lineParameter18 = new(leadPoint_0.LeadInPoint, unitPoint3);
                    double radius20 = PointHelper.Distance(leadPoint_0.LeadOutArcCenterPoint, leadPoint_0.LeadOutPoint);
                    CurveParameter curveParameter20 = new(leadPoint_0.LeadOutArcCenterPoint, radius20, unitPoint4, leadPoint_0.LeadOutPoint, CommonEnums.eArc3PDirection.kCCW);
                    IDrawObject item37 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter18);
                    IDrawObject item38 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter20);
                    List<IDrawObject> list19 = new();
                    list19.Add(item37);
                    list19.Add(item38);
                    RectangleF boundingRectangle19 = RectangleHelper.GetBoundingRectangle(list19);
                    if (closeShapeTool_0.BoundingBox.IntersectsWith(boundingRectangle19))
                    {
                        return smethod_6(closeShapeTool_0, lineParameter18, curveParameter20, unitPoint3, unitPoint4, bool_0, bool_1);
                    }
                }
                else
                {
                    LineParameter lineParameter19 = new(leadPoint_0.LeadInPoint, unitPoint3);
                    LineParameter lineParameter20 = new(unitPoint4, leadPoint_0.LeadOutPoint);
                    IDrawObject item39 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter19);
                    IDrawObject item40 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter20);
                    List<IDrawObject> list20 = new();
                    list20.Add(item39);
                    list20.Add(item40);
                    RectangleF boundingRectangle20 = RectangleHelper.GetBoundingRectangle(list20);
                    if (closeShapeTool_0.BoundingBox.IntersectsWith(boundingRectangle20))
                    {
                        return smethod_6(closeShapeTool_0, lineParameter19, lineParameter20, unitPoint3, unitPoint4, bool_0, bool_1);
                    }
                }
            }
            if (leadPoint_0 is BevelLeadPoint)
            {
                UnitPoint unitPoint5 = leadPoint_0.IsLiloPointOnShapeDifferent ? leadPoint_0.LiPointOnShape : leadPoint_0.LiloPointOnShape;
                UnitPoint unitPoint6 = leadPoint_0.IsLiloPointOnShapeDifferent ? leadPoint_0.LoPointOnShape : leadPoint_0.LiloPointOnShape;
                if (closeShapeTool_0.IsOuterShape)
                {
                    if (isLeadInAsArcSelected2 && isLeadOutAsArcSelected2)
                    {
                        double radius21 = PointHelper.Distance(leadPoint_0.LeadInArcCenterPoint, leadPoint_0.LeadInPoint);
                        CurveParameter curveParameter21 = new(leadPoint_0.LeadInArcCenterPoint, radius21, leadPoint_0.LeadInPoint, unitPoint5, CommonEnums.eArc3PDirection.kCCW);
                        double radius22 = PointHelper.Distance(leadPoint_0.LeadOutArcCenterPoint, leadPoint_0.LeadOutPoint);
                        CurveParameter curveParameter22 = new(leadPoint_0.LeadOutArcCenterPoint, radius22, unitPoint6, leadPoint_0.LeadOutPoint, CommonEnums.eArc3PDirection.kCCW);
                        IDrawObject item41 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter21);
                        IDrawObject item42 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter22);
                        List<IDrawObject> list21 = new();
                        list21.Add(item41);
                        list21.Add(item42);
                        RectangleF boundingRectangle21 = RectangleHelper.GetBoundingRectangle(list21);
                        if (closeShapeTool_0.BoundingBox.IntersectsWith(boundingRectangle21))
                        {
                            return smethod_6(closeShapeTool_0, curveParameter21, curveParameter22, unitPoint5, unitPoint6, bool_0, bool_1);
                        }
                    }
                    else if (isLeadInAsArcSelected2 && !isLeadOutAsArcSelected2)
                    {
                        double radius23 = PointHelper.Distance(leadPoint_0.LeadInArcCenterPoint, leadPoint_0.LeadInPoint);
                        CurveParameter curveParameter23 = new(leadPoint_0.LeadInArcCenterPoint, radius23, leadPoint_0.LeadInPoint, unitPoint5, CommonEnums.eArc3PDirection.kCCW);
                        LineParameter lineParameter21 = new(unitPoint6, leadPoint_0.LeadOutPoint);
                        IDrawObject item43 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter23);
                        IDrawObject item44 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter21);
                        List<IDrawObject> list22 = new();
                        list22.Add(item43);
                        list22.Add(item44);
                        RectangleF boundingRectangle22 = RectangleHelper.GetBoundingRectangle(list22);
                        if (closeShapeTool_0.BoundingBox.IntersectsWith(boundingRectangle22))
                        {
                            return smethod_6(closeShapeTool_0, curveParameter23, lineParameter21, unitPoint5, unitPoint6, bool_0, bool_1);
                        }
                    }
                    else if (!isLeadInAsArcSelected2 && isLeadOutAsArcSelected2)
                    {
                        LineParameter lineParameter22 = new(leadPoint_0.LeadInPoint, unitPoint5);
                        double radius24 = PointHelper.Distance(leadPoint_0.LeadOutArcCenterPoint, leadPoint_0.LeadOutPoint);
                        CurveParameter curveParameter24 = new(leadPoint_0.LeadOutArcCenterPoint, radius24, unitPoint6, leadPoint_0.LeadOutPoint, CommonEnums.eArc3PDirection.kCCW);
                        IDrawObject item45 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter22);
                        IDrawObject item46 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter24);
                        List<IDrawObject> list23 = new();
                        list23.Add(item45);
                        list23.Add(item46);
                        RectangleF boundingRectangle23 = RectangleHelper.GetBoundingRectangle(list23);
                        if (closeShapeTool_0.BoundingBox.IntersectsWith(boundingRectangle23))
                        {
                            return smethod_6(closeShapeTool_0, lineParameter22, curveParameter24, unitPoint5, unitPoint6, bool_0, bool_1);
                        }
                    }
                    else
                    {
                        LineParameter lineParameter23 = new(leadPoint_0.LeadInPoint, unitPoint5);
                        LineParameter lineParameter24 = new(unitPoint6, leadPoint_0.LeadOutPoint);
                        IDrawObject item47 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter23);
                        IDrawObject item48 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter24);
                        List<IDrawObject> list24 = new();
                        list24.Add(item47);
                        list24.Add(item48);
                        RectangleF boundingRectangle24 = RectangleHelper.GetBoundingRectangle(list24);
                        if (closeShapeTool_0.BoundingBox.IntersectsWith(boundingRectangle24))
                        {
                            return smethod_6(closeShapeTool_0, lineParameter23, lineParameter24, unitPoint5, unitPoint6, bool_0, bool_1);
                        }
                    }
                    return false;
                }
                if (isLeadInAsArcSelected && isLeadOutAsArcSelected)
                {
                    double radius25 = PointHelper.Distance(leadPoint_0.LeadInArcCenterPoint, leadPoint_0.LeadInPoint);
                    CurveParameter curveParameter25 = new(leadPoint_0.LeadInArcCenterPoint, radius25, leadPoint_0.LeadInPoint, unitPoint5, CommonEnums.eArc3PDirection.kCCW);
                    double radius26 = PointHelper.Distance(leadPoint_0.LeadOutArcCenterPoint, leadPoint_0.LeadOutPoint);
                    CurveParameter curveParameter26 = new(leadPoint_0.LeadOutArcCenterPoint, radius26, unitPoint6, leadPoint_0.LeadOutPoint, CommonEnums.eArc3PDirection.kCCW);
                    IDrawObject item49 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter25);
                    IDrawObject item50 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter26);
                    List<IDrawObject> list25 = new();
                    list25.Add(item49);
                    list25.Add(item50);
                    RectangleF boundingRectangle25 = RectangleHelper.GetBoundingRectangle(list25);
                    if (closeShapeTool_0.BoundingBox.IntersectsWith(boundingRectangle25))
                    {
                        return smethod_6(closeShapeTool_0, curveParameter25, curveParameter26, unitPoint5, unitPoint6, bool_0, bool_1);
                    }
                }
                else if (isLeadInAsArcSelected && !isLeadOutAsArcSelected)
                {
                    double radius27 = PointHelper.Distance(leadPoint_0.LeadInArcCenterPoint, leadPoint_0.LeadInPoint);
                    CurveParameter curveParameter27 = new(leadPoint_0.LeadInArcCenterPoint, radius27, leadPoint_0.LeadInPoint, unitPoint5, CommonEnums.eArc3PDirection.kCCW);
                    LineParameter lineParameter25 = new(unitPoint6, leadPoint_0.LeadOutPoint);
                    IDrawObject item51 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter27);
                    IDrawObject item52 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter25);
                    List<IDrawObject> list26 = new();
                    list26.Add(item51);
                    list26.Add(item52);
                    RectangleF boundingRectangle26 = RectangleHelper.GetBoundingRectangle(list26);
                    if (closeShapeTool_0.BoundingBox.IntersectsWith(boundingRectangle26))
                    {
                        return smethod_6(closeShapeTool_0, curveParameter27, lineParameter25, unitPoint5, unitPoint6, bool_0, bool_1);
                    }
                }
                else if (!isLeadInAsArcSelected && isLeadOutAsArcSelected)
                {
                    LineParameter lineParameter26 = new(leadPoint_0.LeadInPoint, unitPoint5);
                    double radius28 = PointHelper.Distance(leadPoint_0.LeadOutArcCenterPoint, leadPoint_0.LeadOutPoint);
                    CurveParameter curveParameter28 = new(leadPoint_0.LeadOutArcCenterPoint, radius28, unitPoint6, leadPoint_0.LeadOutPoint, CommonEnums.eArc3PDirection.kCCW);
                    IDrawObject item53 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter26);
                    IDrawObject item54 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter28);
                    List<IDrawObject> list27 = new();
                    list27.Add(item53);
                    list27.Add(item54);
                    RectangleF boundingRectangle27 = RectangleHelper.GetBoundingRectangle(list27);
                    if (closeShapeTool_0.BoundingBox.IntersectsWith(boundingRectangle27))
                    {
                        return smethod_6(closeShapeTool_0, lineParameter26, curveParameter28, unitPoint5, unitPoint6, bool_0, bool_1);
                    }
                }
                else
                {
                    LineParameter lineParameter27 = new(leadPoint_0.LeadInPoint, unitPoint5);
                    LineParameter lineParameter28 = new(unitPoint6, leadPoint_0.LeadOutPoint);
                    IDrawObject item55 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter27);
                    IDrawObject item56 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter28);
                    List<IDrawObject> list28 = new();
                    list28.Add(item55);
                    list28.Add(item56);
                    RectangleF boundingRectangle28 = RectangleHelper.GetBoundingRectangle(list28);
                    if (closeShapeTool_0.BoundingBox.IntersectsWith(boundingRectangle28))
                    {
                        return smethod_6(closeShapeTool_0, lineParameter27, lineParameter28, unitPoint5, unitPoint6, bool_0, bool_1);
                    }
                }
            }
            if (leadPoint_0 is MicroJointLeadPoint)
            {
                UnitPoint unitPoint7 = leadPoint_0.IsLiloPointOnShapeDifferent ? leadPoint_0.LiPointOnShape : leadPoint_0.LiloPointOnShape;
                UnitPoint unitPoint8 = leadPoint_0.IsLiloPointOnShapeDifferent ? leadPoint_0.LoPointOnShape : leadPoint_0.LiloPointOnShape;
                if (closeShapeTool_0.IsOuterShape)
                {
                    if (isLeadInAsArcSelected2 && isLeadOutAsArcSelected2)
                    {
                        double radius29 = PointHelper.Distance(leadPoint_0.LeadInArcCenterPoint, leadPoint_0.LeadInPoint);
                        CurveParameter curveParameter29 = new(leadPoint_0.LeadInArcCenterPoint, radius29, leadPoint_0.LeadInPoint, unitPoint7, CommonEnums.eArc3PDirection.kCCW);
                        double radius30 = PointHelper.Distance(leadPoint_0.LeadOutArcCenterPoint, leadPoint_0.LeadOutPoint);
                        CurveParameter curveParameter30 = new(leadPoint_0.LeadOutArcCenterPoint, radius30, unitPoint8, leadPoint_0.LeadOutPoint, CommonEnums.eArc3PDirection.kCCW);
                        IDrawObject item57 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter29);
                        IDrawObject item58 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter30);
                        List<IDrawObject> list29 = new();
                        list29.Add(item57);
                        list29.Add(item58);
                        RectangleF boundingRectangle29 = RectangleHelper.GetBoundingRectangle(list29);
                        if (closeShapeTool_0.BoundingBox.IntersectsWith(boundingRectangle29))
                        {
                            return smethod_6(closeShapeTool_0, curveParameter29, curveParameter30, unitPoint7, unitPoint8, bool_0, bool_1);
                        }
                    }
                    else if (isLeadInAsArcSelected2 && !isLeadOutAsArcSelected2)
                    {
                        double radius31 = PointHelper.Distance(leadPoint_0.LeadInArcCenterPoint, leadPoint_0.LeadInPoint);
                        CurveParameter curveParameter31 = new(leadPoint_0.LeadInArcCenterPoint, radius31, leadPoint_0.LeadInPoint, unitPoint7, CommonEnums.eArc3PDirection.kCCW);
                        LineParameter lineParameter29 = new(unitPoint8, leadPoint_0.LeadOutPoint);
                        IDrawObject item59 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter31);
                        IDrawObject item60 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter29);
                        List<IDrawObject> list30 = new();
                        list30.Add(item59);
                        list30.Add(item60);
                        RectangleF boundingRectangle30 = RectangleHelper.GetBoundingRectangle(list30);
                        if (closeShapeTool_0.BoundingBox.IntersectsWith(boundingRectangle30))
                        {
                            return smethod_6(closeShapeTool_0, curveParameter31, lineParameter29, unitPoint7, unitPoint8, bool_0, bool_1);
                        }
                    }
                    else if (!isLeadInAsArcSelected2 && isLeadOutAsArcSelected2)
                    {
                        LineParameter lineParameter30 = new(leadPoint_0.LeadInPoint, unitPoint7);
                        double radius32 = PointHelper.Distance(leadPoint_0.LeadOutArcCenterPoint, leadPoint_0.LeadOutPoint);
                        CurveParameter curveParameter32 = new(leadPoint_0.LeadOutArcCenterPoint, radius32, unitPoint8, leadPoint_0.LeadOutPoint, CommonEnums.eArc3PDirection.kCCW);
                        IDrawObject item61 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter30);
                        IDrawObject item62 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter32);
                        List<IDrawObject> list31 = new();
                        list31.Add(item61);
                        list31.Add(item62);
                        RectangleF boundingRectangle31 = RectangleHelper.GetBoundingRectangle(list31);
                        if (closeShapeTool_0.BoundingBox.IntersectsWith(boundingRectangle31))
                        {
                            return smethod_6(closeShapeTool_0, lineParameter30, curveParameter32, unitPoint7, unitPoint8, bool_0, bool_1);
                        }
                    }
                    else
                    {
                        LineParameter lineParameter31 = new(leadPoint_0.LeadInPoint, unitPoint7);
                        LineParameter lineParameter32 = new(unitPoint8, leadPoint_0.LeadOutPoint);
                        IDrawObject item63 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter31);
                        IDrawObject item64 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter32);
                        List<IDrawObject> list32 = new();
                        list32.Add(item63);
                        list32.Add(item64);
                        RectangleF boundingRectangle32 = RectangleHelper.GetBoundingRectangle(list32);
                        if (closeShapeTool_0.BoundingBox.IntersectsWith(boundingRectangle32))
                        {
                            return smethod_6(closeShapeTool_0, lineParameter31, lineParameter32, unitPoint7, unitPoint8, bool_0, bool_1);
                        }
                    }
                    return false;
                }
                if (isLeadInAsArcSelected && isLeadOutAsArcSelected)
                {
                    double radius33 = PointHelper.Distance(leadPoint_0.LeadInArcCenterPoint, leadPoint_0.LeadInPoint);
                    CurveParameter curveParameter33 = new(leadPoint_0.LeadInArcCenterPoint, radius33, leadPoint_0.LeadInPoint, unitPoint7, CommonEnums.eArc3PDirection.kCCW);
                    double radius34 = PointHelper.Distance(leadPoint_0.LeadOutArcCenterPoint, leadPoint_0.LeadOutPoint);
                    CurveParameter curveParameter34 = new(leadPoint_0.LeadOutArcCenterPoint, radius34, unitPoint8, leadPoint_0.LeadOutPoint, CommonEnums.eArc3PDirection.kCCW);
                    IDrawObject item65 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter33);
                    IDrawObject item66 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter34);
                    List<IDrawObject> list33 = new();
                    list33.Add(item65);
                    list33.Add(item66);
                    RectangleF boundingRectangle33 = RectangleHelper.GetBoundingRectangle(list33);
                    if (closeShapeTool_0.BoundingBox.IntersectsWith(boundingRectangle33))
                    {
                        return smethod_6(closeShapeTool_0, curveParameter33, curveParameter34, unitPoint7, unitPoint8, bool_0, bool_1);
                    }
                }
                else if (isLeadInAsArcSelected && !isLeadOutAsArcSelected)
                {
                    double radius35 = PointHelper.Distance(leadPoint_0.LeadInArcCenterPoint, leadPoint_0.LeadInPoint);
                    CurveParameter curveParameter35 = new(leadPoint_0.LeadInArcCenterPoint, radius35, leadPoint_0.LeadInPoint, unitPoint7, CommonEnums.eArc3PDirection.kCCW);
                    LineParameter lineParameter33 = new(unitPoint8, leadPoint_0.LeadOutPoint);
                    IDrawObject item67 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter35);
                    IDrawObject item68 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter33);
                    List<IDrawObject> list34 = new();
                    list34.Add(item67);
                    list34.Add(item68);
                    RectangleF boundingRectangle34 = RectangleHelper.GetBoundingRectangle(list34);
                    if (closeShapeTool_0.BoundingBox.IntersectsWith(boundingRectangle34))
                    {
                        return smethod_6(closeShapeTool_0, curveParameter35, lineParameter33, unitPoint7, unitPoint8, bool_0, bool_1);
                    }
                }
                else if (!isLeadInAsArcSelected && isLeadOutAsArcSelected)
                {
                    LineParameter lineParameter34 = new(leadPoint_0.LeadInPoint, unitPoint7);
                    double radius36 = PointHelper.Distance(leadPoint_0.LeadOutArcCenterPoint, leadPoint_0.LeadOutPoint);
                    CurveParameter curveParameter36 = new(leadPoint_0.LeadOutArcCenterPoint, radius36, unitPoint8, leadPoint_0.LeadOutPoint, CommonEnums.eArc3PDirection.kCCW);
                    IDrawObject item69 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter34);
                    IDrawObject item70 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter36);
                    List<IDrawObject> list35 = new();
                    list35.Add(item69);
                    list35.Add(item70);
                    RectangleF boundingRectangle35 = RectangleHelper.GetBoundingRectangle(list35);
                    if (closeShapeTool_0.BoundingBox.IntersectsWith(boundingRectangle35))
                    {
                        return smethod_6(closeShapeTool_0, lineParameter34, curveParameter36, unitPoint7, unitPoint8, bool_0, bool_1);
                    }
                }
                else
                {
                    LineParameter lineParameter35 = new(leadPoint_0.LeadInPoint, unitPoint7);
                    LineParameter lineParameter36 = new(unitPoint8, leadPoint_0.LeadOutPoint);
                    IDrawObject item71 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter35);
                    IDrawObject item72 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter36);
                    List<IDrawObject> list36 = new();
                    list36.Add(item71);
                    list36.Add(item72);
                    RectangleF boundingRectangle36 = RectangleHelper.GetBoundingRectangle(list36);
                    if (closeShapeTool_0.BoundingBox.IntersectsWith(boundingRectangle36))
                    {
                        return smethod_6(closeShapeTool_0, lineParameter35, lineParameter36, unitPoint7, unitPoint8, bool_0, bool_1);
                    }
                }
            }
            if (leadPoint_0 is CutEdgeNotCutEdgeLeadPoint)
            {
                UnitPoint unitPoint9 = leadPoint_0.IsLiloPointOnShapeDifferent ? leadPoint_0.LiPointOnShape : leadPoint_0.LiloPointOnShape;
                UnitPoint unitPoint10 = leadPoint_0.IsLiloPointOnShapeDifferent ? leadPoint_0.LoPointOnShape : leadPoint_0.LiloPointOnShape;
                if (closeShapeTool_0.IsOuterShape)
                {
                    if (isLeadInAsArcSelected2 && isLeadOutAsArcSelected2)
                    {
                        double radius37 = PointHelper.Distance(leadPoint_0.LeadInArcCenterPoint, leadPoint_0.LeadInPoint);
                        CurveParameter curveParameter37 = new(leadPoint_0.LeadInArcCenterPoint, radius37, leadPoint_0.LeadInPoint, unitPoint9, CommonEnums.eArc3PDirection.kCCW);
                        double radius38 = PointHelper.Distance(leadPoint_0.LeadOutArcCenterPoint, leadPoint_0.LeadOutPoint);
                        CurveParameter curveParameter38 = new(leadPoint_0.LeadOutArcCenterPoint, radius38, unitPoint10, leadPoint_0.LeadOutPoint, CommonEnums.eArc3PDirection.kCCW);
                        IDrawObject item73 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter37);
                        IDrawObject item74 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter38);
                        List<IDrawObject> list37 = new();
                        list37.Add(item73);
                        list37.Add(item74);
                        RectangleF boundingRectangle37 = RectangleHelper.GetBoundingRectangle(list37);
                        if (closeShapeTool_0.BoundingBox.IntersectsWith(boundingRectangle37))
                        {
                            return smethod_6(closeShapeTool_0, curveParameter37, curveParameter38, unitPoint9, unitPoint10, bool_0, bool_1);
                        }
                    }
                    else if (isLeadInAsArcSelected2 && !isLeadOutAsArcSelected2)
                    {
                        double radius39 = PointHelper.Distance(leadPoint_0.LeadInArcCenterPoint, leadPoint_0.LeadInPoint);
                        CurveParameter curveParameter39 = new(leadPoint_0.LeadInArcCenterPoint, radius39, leadPoint_0.LeadInPoint, unitPoint9, CommonEnums.eArc3PDirection.kCCW);
                        LineParameter lineParameter37 = new(unitPoint10, leadPoint_0.LeadOutPoint);
                        IDrawObject item75 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter39);
                        IDrawObject item76 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter37);
                        List<IDrawObject> list38 = new();
                        list38.Add(item75);
                        list38.Add(item76);
                        RectangleF boundingRectangle38 = RectangleHelper.GetBoundingRectangle(list38);
                        if (closeShapeTool_0.BoundingBox.IntersectsWith(boundingRectangle38))
                        {
                            return smethod_6(closeShapeTool_0, curveParameter39, lineParameter37, unitPoint9, unitPoint10, bool_0, bool_1);
                        }
                    }
                    else if (!isLeadInAsArcSelected2 && isLeadOutAsArcSelected2)
                    {
                        LineParameter lineParameter38 = new(leadPoint_0.LeadInPoint, unitPoint9);
                        double radius40 = PointHelper.Distance(leadPoint_0.LeadOutArcCenterPoint, leadPoint_0.LeadOutPoint);
                        CurveParameter curveParameter40 = new(leadPoint_0.LeadOutArcCenterPoint, radius40, unitPoint10, leadPoint_0.LeadOutPoint, CommonEnums.eArc3PDirection.kCCW);
                        IDrawObject item77 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter38);
                        IDrawObject item78 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter40);
                        List<IDrawObject> list39 = new();
                        list39.Add(item77);
                        list39.Add(item78);
                        RectangleF boundingRectangle39 = RectangleHelper.GetBoundingRectangle(list39);
                        if (closeShapeTool_0.BoundingBox.IntersectsWith(boundingRectangle39))
                        {
                            return smethod_6(closeShapeTool_0, lineParameter38, curveParameter40, unitPoint9, unitPoint10, bool_0, bool_1);
                        }
                    }
                    else
                    {
                        LineParameter lineParameter39 = new(leadPoint_0.LeadInPoint, unitPoint9);
                        LineParameter lineParameter40 = new(unitPoint10, leadPoint_0.LeadOutPoint);
                        IDrawObject item79 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter39);
                        IDrawObject item80 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter40);
                        List<IDrawObject> list40 = new();
                        list40.Add(item79);
                        list40.Add(item80);
                        RectangleF boundingRectangle40 = RectangleHelper.GetBoundingRectangle(list40);
                        if (closeShapeTool_0.BoundingBox.IntersectsWith(boundingRectangle40))
                        {
                            return smethod_6(closeShapeTool_0, lineParameter39, lineParameter40, unitPoint9, unitPoint10, bool_0, bool_1);
                        }
                    }
                    return false;
                }
                if (isLeadInAsArcSelected && isLeadOutAsArcSelected)
                {
                    double radius41 = PointHelper.Distance(leadPoint_0.LeadInArcCenterPoint, leadPoint_0.LeadInPoint);
                    CurveParameter curveParameter41 = new(leadPoint_0.LeadInArcCenterPoint, radius41, leadPoint_0.LeadInPoint, unitPoint9, CommonEnums.eArc3PDirection.kCCW);
                    double radius42 = PointHelper.Distance(leadPoint_0.LeadOutArcCenterPoint, leadPoint_0.LeadOutPoint);
                    CurveParameter curveParameter42 = new(leadPoint_0.LeadOutArcCenterPoint, radius42, unitPoint10, leadPoint_0.LeadOutPoint, CommonEnums.eArc3PDirection.kCCW);
                    IDrawObject item81 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter41);
                    IDrawObject item82 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter42);
                    List<IDrawObject> list41 = new();
                    list41.Add(item81);
                    list41.Add(item82);
                    RectangleF boundingRectangle41 = RectangleHelper.GetBoundingRectangle(list41);
                    if (closeShapeTool_0.BoundingBox.IntersectsWith(boundingRectangle41))
                    {
                        return smethod_6(closeShapeTool_0, curveParameter41, curveParameter42, unitPoint9, unitPoint10, bool_0, bool_1);
                    }
                }
                else if (isLeadInAsArcSelected && !isLeadOutAsArcSelected)
                {
                    double radius43 = PointHelper.Distance(leadPoint_0.LeadInArcCenterPoint, leadPoint_0.LeadInPoint);
                    CurveParameter curveParameter43 = new(leadPoint_0.LeadInArcCenterPoint, radius43, leadPoint_0.LeadInPoint, unitPoint9, CommonEnums.eArc3PDirection.kCCW);
                    LineParameter lineParameter41 = new(unitPoint10, leadPoint_0.LeadOutPoint);
                    IDrawObject item83 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter43);
                    IDrawObject item84 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter41);
                    List<IDrawObject> list42 = new();
                    list42.Add(item83);
                    list42.Add(item84);
                    RectangleF boundingRectangle42 = RectangleHelper.GetBoundingRectangle(list42);
                    if (closeShapeTool_0.BoundingBox.IntersectsWith(boundingRectangle42))
                    {
                        return smethod_6(closeShapeTool_0, curveParameter43, lineParameter41, unitPoint9, unitPoint10, bool_0, bool_1);
                    }
                }
                else if (!isLeadInAsArcSelected && isLeadOutAsArcSelected)
                {
                    LineParameter lineParameter42 = new(leadPoint_0.LeadInPoint, unitPoint9);
                    double radius44 = PointHelper.Distance(leadPoint_0.LeadOutArcCenterPoint, leadPoint_0.LeadOutPoint);
                    CurveParameter curveParameter44 = new(leadPoint_0.LeadOutArcCenterPoint, radius44, unitPoint10, leadPoint_0.LeadOutPoint, CommonEnums.eArc3PDirection.kCCW);
                    IDrawObject item85 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter42);
                    IDrawObject item86 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter44);
                    List<IDrawObject> list43 = new();
                    list43.Add(item85);
                    list43.Add(item86);
                    RectangleF boundingRectangle43 = RectangleHelper.GetBoundingRectangle(list43);
                    if (closeShapeTool_0.BoundingBox.IntersectsWith(boundingRectangle43))
                    {
                        return smethod_6(closeShapeTool_0, lineParameter42, curveParameter44, unitPoint9, unitPoint10, bool_0, bool_1);
                    }
                }
                else
                {
                    LineParameter lineParameter43 = new(leadPoint_0.LeadInPoint, unitPoint9);
                    LineParameter lineParameter44 = new(unitPoint10, leadPoint_0.LeadOutPoint);
                    IDrawObject item87 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter43);
                    IDrawObject item88 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter44);
                    List<IDrawObject> list44 = new();
                    list44.Add(item87);
                    list44.Add(item88);
                    RectangleF boundingRectangle44 = RectangleHelper.GetBoundingRectangle(list44);
                    if (closeShapeTool_0.BoundingBox.IntersectsWith(boundingRectangle44))
                    {
                        return smethod_6(closeShapeTool_0, lineParameter43, lineParameter44, unitPoint9, unitPoint10, bool_0, bool_1);
                    }
                }
            }
            if (isLeadInAsArcSelected && isLeadOutAsArcSelected)
            {
                double radius45 = PointHelper.Distance(leadPoint_0.LeadInArcCenterPoint, leadPoint_0.LeadInPoint);
                CurveParameter curveParameter45 = new(leadPoint_0.LeadInArcCenterPoint, radius45, leadPoint_0.LeadInPoint, leadPoint_0.LiloPointOnShape, CommonEnums.eArc3PDirection.kCCW);
                double radius46 = PointHelper.Distance(leadPoint_0.LeadOutArcCenterPoint, leadPoint_0.LeadOutPoint);
                CurveParameter curveParameter46 = new(leadPoint_0.LeadOutArcCenterPoint, radius46, leadPoint_0.LiloPointOnShape, leadPoint_0.LeadOutPoint, CommonEnums.eArc3PDirection.kCCW);
                IDrawObject item89 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter45);
                IDrawObject item90 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter46);
                List<IDrawObject> list45 = new();
                list45.Add(item89);
                list45.Add(item90);
                RectangleF boundingRectangle45 = RectangleHelper.GetBoundingRectangle(list45);
                if (closeShapeTool_0.BoundingBox.IntersectsWith(boundingRectangle45))
                {
                    return smethod_5(closeShapeTool_0, curveParameter45, curveParameter46, leadPoint_0.LiloPointOnShape, bool_0, bool_1);
                }
            }
            else if (isLeadInAsArcSelected && !isLeadOutAsArcSelected)
            {
                double radius47 = PointHelper.Distance(leadPoint_0.LeadInArcCenterPoint, leadPoint_0.LeadInPoint);
                CurveParameter curveParameter47 = new(leadPoint_0.LeadInArcCenterPoint, radius47, leadPoint_0.LeadInPoint, leadPoint_0.LiloPointOnShape, CommonEnums.eArc3PDirection.kCCW);
                LineParameter lineParameter45 = new(leadPoint_0.LiloPointOnShape, leadPoint_0.LeadOutPoint);
                IDrawObject item91 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter47);
                IDrawObject item92 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter45);
                List<IDrawObject> list46 = new();
                list46.Add(item91);
                list46.Add(item92);
                RectangleF boundingRectangle46 = RectangleHelper.GetBoundingRectangle(list46);
                if (closeShapeTool_0.BoundingBox.IntersectsWith(boundingRectangle46))
                {
                    return smethod_5(closeShapeTool_0, curveParameter47, lineParameter45, leadPoint_0.LiloPointOnShape, bool_0, bool_1);
                }
            }
            else if (!isLeadInAsArcSelected && isLeadOutAsArcSelected)
            {
                LineParameter lineParameter46 = new(leadPoint_0.LeadInPoint, leadPoint_0.LiloPointOnShape);
                double radius48 = PointHelper.Distance(leadPoint_0.LeadOutArcCenterPoint, leadPoint_0.LeadOutPoint);
                CurveParameter curveParameter48 = new(leadPoint_0.LeadOutArcCenterPoint, radius48, leadPoint_0.LiloPointOnShape, leadPoint_0.LeadOutPoint, CommonEnums.eArc3PDirection.kCCW);
                IDrawObject item93 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter46);
                IDrawObject item94 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter48);
                List<IDrawObject> list47 = new();
                list47.Add(item93);
                list47.Add(item94);
                RectangleF boundingRectangle47 = RectangleHelper.GetBoundingRectangle(list47);
                if (closeShapeTool_0.BoundingBox.IntersectsWith(boundingRectangle47))
                {
                    return smethod_5(closeShapeTool_0, lineParameter46, curveParameter48, leadPoint_0.LiloPointOnShape, bool_0, bool_1);
                }
            }
            else
            {
                LineParameter lineParameter47 = new(leadPoint_0.LeadInPoint, leadPoint_0.LiloPointOnShape);
                LineParameter lineParameter48 = new(leadPoint_0.LiloPointOnShape, leadPoint_0.LeadOutPoint);
                IDrawObject item95 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter47);
                IDrawObject item96 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter48);
                List<IDrawObject> list48 = new();
                list48.Add(item95);
                list48.Add(item96);
                RectangleF boundingRectangle48 = RectangleHelper.GetBoundingRectangle(list48);
                if (closeShapeTool_0.BoundingBox.IntersectsWith(boundingRectangle48))
                {
                    return smethod_5(closeShapeTool_0, lineParameter47, lineParameter48, leadPoint_0.LiloPointOnShape, bool_0, bool_1);
                }
            }
            return false;
        }

        public static bool CheckLeadPointCloseShapeIntersectionV2(LeadPoint leadPoint_0, CloseShapeTool closeShapeTool_0, bool bool_0, bool bool_1)
        {
            bool isLeadInAsArcSelected = leadPoint_0.IsLeadInAsArcSelected;
            bool isLeadOutAsArcSelected = leadPoint_0.IsLeadOutAsArcSelected;
            bool isLeadInAsArcSelected2 = leadPoint_0.IsLeadInAsArcSelected;
            bool isLeadOutAsArcSelected2 = leadPoint_0.IsLeadOutAsArcSelected;
            CommonEnums.eRotationDirection manualCuttingDirection = leadPoint_0.LeadCuttingDirection.ManualCuttingDirection;
            if (leadPoint_0 is OuterCloseShapeLeadPoint)
            {
                if (isLeadInAsArcSelected2 && isLeadOutAsArcSelected2)
                {
                    double radius = PointHelper.Distance(leadPoint_0.LeadInArcCenterPoint, leadPoint_0.LeadInPoint);
                    CurveParameter curveParameter = new(leadPoint_0.LeadInArcCenterPoint, radius, leadPoint_0.LeadInPoint, leadPoint_0.LiloPointOnShape, (manualCuttingDirection == CommonEnums.eRotationDirection.CW) ? CommonEnums.eArc3PDirection.kCCW : CommonEnums.eArc3PDirection.kCW);
                    double radius2 = PointHelper.Distance(leadPoint_0.LeadOutArcCenterPoint, leadPoint_0.LeadOutPoint);
                    CurveParameter curveParameter2 = new(leadPoint_0.LeadOutArcCenterPoint, radius2, leadPoint_0.LiloPointOnShape, leadPoint_0.LeadOutPoint, (manualCuttingDirection == CommonEnums.eRotationDirection.CW) ? CommonEnums.eArc3PDirection.kCCW : CommonEnums.eArc3PDirection.kCW);
                    IDrawObject item = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter);
                    IDrawObject item2 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter2);
                    List<IDrawObject> list = new();
                    list.Add(item);
                    list.Add(item2);
                    RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(list);
                    if (closeShapeTool_0.BoundingBox.IntersectsWith(boundingRectangle))
                    {
                        return smethod_5(closeShapeTool_0, curveParameter, curveParameter2, leadPoint_0.LiloPointOnShape, bool_0, bool_1);
                    }
                }
                else if (isLeadInAsArcSelected2 && !isLeadOutAsArcSelected2)
                {
                    double radius3 = PointHelper.Distance(leadPoint_0.LeadInArcCenterPoint, leadPoint_0.LeadInPoint);
                    CurveParameter curveParameter3 = new(leadPoint_0.LeadInArcCenterPoint, radius3, leadPoint_0.LeadInPoint, leadPoint_0.LiloPointOnShape, (manualCuttingDirection == CommonEnums.eRotationDirection.CW) ? CommonEnums.eArc3PDirection.kCCW : CommonEnums.eArc3PDirection.kCW);
                    LineParameter lineParameter = new(leadPoint_0.LiloPointOnShape, leadPoint_0.LeadOutPoint);
                    IDrawObject item3 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter3);
                    IDrawObject item4 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter);
                    List<IDrawObject> list2 = new();
                    list2.Add(item3);
                    list2.Add(item4);
                    RectangleF boundingRectangle2 = RectangleHelper.GetBoundingRectangle(list2);
                    if (closeShapeTool_0.BoundingBox.IntersectsWith(boundingRectangle2))
                    {
                        return smethod_5(closeShapeTool_0, curveParameter3, lineParameter, leadPoint_0.LiloPointOnShape, bool_0, bool_1);
                    }
                }
                else if (!isLeadInAsArcSelected2 && isLeadOutAsArcSelected2)
                {
                    LineParameter lineParameter2 = new(leadPoint_0.LeadInPoint, leadPoint_0.LiloPointOnShape);
                    double radius4 = PointHelper.Distance(leadPoint_0.LeadOutArcCenterPoint, leadPoint_0.LeadOutPoint);
                    CurveParameter curveParameter4 = new(leadPoint_0.LeadOutArcCenterPoint, radius4, leadPoint_0.LiloPointOnShape, leadPoint_0.LeadOutPoint, (manualCuttingDirection == CommonEnums.eRotationDirection.CW) ? CommonEnums.eArc3PDirection.kCCW : CommonEnums.eArc3PDirection.kCW);
                    IDrawObject item5 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter2);
                    IDrawObject item6 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter4);
                    List<IDrawObject> list3 = new();
                    list3.Add(item5);
                    list3.Add(item6);
                    RectangleF boundingRectangle3 = RectangleHelper.GetBoundingRectangle(list3);
                    if (closeShapeTool_0.BoundingBox.IntersectsWith(boundingRectangle3))
                    {
                        return smethod_5(closeShapeTool_0, lineParameter2, curveParameter4, leadPoint_0.LiloPointOnShape, bool_0, bool_1);
                    }
                }
                else
                {
                    LineParameter lineParameter3 = new(leadPoint_0.LeadInPoint, leadPoint_0.LiloPointOnShape);
                    LineParameter lineParameter4 = new(leadPoint_0.LiloPointOnShape, leadPoint_0.LeadOutPoint);
                    IDrawObject item7 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter3);
                    IDrawObject item8 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter4);
                    List<IDrawObject> list4 = new();
                    list4.Add(item7);
                    list4.Add(item8);
                    RectangleF boundingRectangle4 = RectangleHelper.GetBoundingRectangle(list4);
                    if (closeShapeTool_0.BoundingBox.IntersectsWith(boundingRectangle4))
                    {
                        return smethod_5(closeShapeTool_0, lineParameter3, lineParameter4, leadPoint_0.LiloPointOnShape, bool_0, bool_1);
                    }
                }
                return false;
            }
            if (leadPoint_0 is AutoOrderedCommonCutLeadPoint)
            {
                UnitPoint unitPoint = leadPoint_0.IsLiloPointOnShapeDifferent ? leadPoint_0.LiPointOnShape : leadPoint_0.LiloPointOnShape;
                UnitPoint unitPoint2 = leadPoint_0.IsLiloPointOnShapeDifferent ? leadPoint_0.LoPointOnShape : leadPoint_0.LiloPointOnShape;
                if (leadPoint_0.IsOuterLead && leadPoint_0 is AutoOrderedCommonCutLeadPoint autoOrderedCommonCutLeadPoint)
                {
                    if (bool_0 && !autoOrderedCommonCutLeadPoint.OriginalLiPointOnShape.IsEmpty)
                    {
                        unitPoint = autoOrderedCommonCutLeadPoint.OriginalLiPointOnShape;
                    }
                    if (bool_1 && !autoOrderedCommonCutLeadPoint.OriginalLoPointOnShape.IsEmpty)
                    {
                        unitPoint2 = autoOrderedCommonCutLeadPoint.OriginalLoPointOnShape;
                    }
                }
                if (closeShapeTool_0.IsOuterShape)
                {
                    if (isLeadInAsArcSelected2 && isLeadOutAsArcSelected2)
                    {
                        double radius5 = PointHelper.Distance(leadPoint_0.LeadInArcCenterPoint, leadPoint_0.LeadInPoint);
                        CurveParameter curveParameter5 = new(leadPoint_0.LeadInArcCenterPoint, radius5, leadPoint_0.LeadInPoint, unitPoint, CommonEnums.eArc3PDirection.kCCW);
                        double radius6 = PointHelper.Distance(leadPoint_0.LeadOutArcCenterPoint, leadPoint_0.LeadOutPoint);
                        CurveParameter curveParameter6 = new(leadPoint_0.LeadOutArcCenterPoint, radius6, unitPoint2, leadPoint_0.LeadOutPoint, CommonEnums.eArc3PDirection.kCCW);
                        IDrawObject item9 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter5);
                        IDrawObject item10 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter6);
                        List<IDrawObject> list5 = new();
                        list5.Add(item9);
                        list5.Add(item10);
                        RectangleF boundingRectangle5 = RectangleHelper.GetBoundingRectangle(list5);
                        if (closeShapeTool_0.BoundingBox.IntersectsWith(boundingRectangle5))
                        {
                            return smethod_6(closeShapeTool_0, curveParameter5, curveParameter6, unitPoint, unitPoint2, bool_0, bool_1);
                        }
                    }
                    else if (isLeadInAsArcSelected2 && !isLeadOutAsArcSelected2)
                    {
                        double radius7 = PointHelper.Distance(leadPoint_0.LeadInArcCenterPoint, leadPoint_0.LeadInPoint);
                        CurveParameter curveParameter7 = new(leadPoint_0.LeadInArcCenterPoint, radius7, leadPoint_0.LeadInPoint, unitPoint, CommonEnums.eArc3PDirection.kCCW);
                        LineParameter lineParameter5 = new(unitPoint2, leadPoint_0.LeadOutPoint);
                        IDrawObject item11 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter7);
                        IDrawObject item12 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter5);
                        List<IDrawObject> list6 = new();
                        list6.Add(item11);
                        list6.Add(item12);
                        RectangleF boundingRectangle6 = RectangleHelper.GetBoundingRectangle(list6);
                        if (closeShapeTool_0.BoundingBox.IntersectsWith(boundingRectangle6))
                        {
                            return smethod_6(closeShapeTool_0, curveParameter7, lineParameter5, unitPoint, unitPoint2, bool_0, bool_1);
                        }
                    }
                    else if (!isLeadInAsArcSelected2 && isLeadOutAsArcSelected2)
                    {
                        LineParameter lineParameter6 = new(leadPoint_0.LeadInPoint, unitPoint);
                        double radius8 = PointHelper.Distance(leadPoint_0.LeadOutArcCenterPoint, leadPoint_0.LeadOutPoint);
                        CurveParameter curveParameter8 = new(leadPoint_0.LeadOutArcCenterPoint, radius8, unitPoint2, leadPoint_0.LeadOutPoint, CommonEnums.eArc3PDirection.kCCW);
                        IDrawObject item13 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter6);
                        IDrawObject item14 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter8);
                        List<IDrawObject> list7 = new();
                        list7.Add(item13);
                        list7.Add(item14);
                        RectangleF boundingRectangle7 = RectangleHelper.GetBoundingRectangle(list7);
                        if (closeShapeTool_0.BoundingBox.IntersectsWith(boundingRectangle7))
                        {
                            return smethod_6(closeShapeTool_0, lineParameter6, curveParameter8, unitPoint, unitPoint2, bool_0, bool_1);
                        }
                    }
                    else
                    {
                        LineParameter lineParameter7 = new(leadPoint_0.LeadInPoint, unitPoint);
                        LineParameter lineParameter8 = new(unitPoint2, leadPoint_0.LeadOutPoint);
                        IDrawObject item15 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter7);
                        IDrawObject item16 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter8);
                        List<IDrawObject> list8 = new();
                        list8.Add(item15);
                        list8.Add(item16);
                        RectangleF boundingRectangle8 = RectangleHelper.GetBoundingRectangle(list8);
                        if (closeShapeTool_0.BoundingBox.IntersectsWith(boundingRectangle8))
                        {
                            return smethod_6(closeShapeTool_0, lineParameter7, lineParameter8, unitPoint, unitPoint2, bool_0, bool_1);
                        }
                    }
                    return false;
                }
                if (isLeadInAsArcSelected && isLeadOutAsArcSelected)
                {
                    double radius9 = PointHelper.Distance(leadPoint_0.LeadInArcCenterPoint, leadPoint_0.LeadInPoint);
                    CurveParameter curveParameter9 = new(leadPoint_0.LeadInArcCenterPoint, radius9, leadPoint_0.LeadInPoint, unitPoint, CommonEnums.eArc3PDirection.kCCW);
                    double radius10 = PointHelper.Distance(leadPoint_0.LeadOutArcCenterPoint, leadPoint_0.LeadOutPoint);
                    CurveParameter curveParameter10 = new(leadPoint_0.LeadOutArcCenterPoint, radius10, unitPoint2, leadPoint_0.LeadOutPoint, CommonEnums.eArc3PDirection.kCCW);
                    IDrawObject item17 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter9);
                    IDrawObject item18 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter10);
                    List<IDrawObject> list9 = new();
                    list9.Add(item17);
                    list9.Add(item18);
                    RectangleF boundingRectangle9 = RectangleHelper.GetBoundingRectangle(list9);
                    if (closeShapeTool_0.BoundingBox.IntersectsWith(boundingRectangle9))
                    {
                        return smethod_6(closeShapeTool_0, curveParameter9, curveParameter10, unitPoint, unitPoint2, bool_0, bool_1);
                    }
                }
                else if (isLeadInAsArcSelected && !isLeadOutAsArcSelected)
                {
                    double radius11 = PointHelper.Distance(leadPoint_0.LeadInArcCenterPoint, leadPoint_0.LeadInPoint);
                    CurveParameter curveParameter11 = new(leadPoint_0.LeadInArcCenterPoint, radius11, leadPoint_0.LeadInPoint, unitPoint, CommonEnums.eArc3PDirection.kCCW);
                    LineParameter lineParameter9 = new(unitPoint2, leadPoint_0.LeadOutPoint);
                    IDrawObject item19 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter11);
                    IDrawObject item20 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter9);
                    List<IDrawObject> list10 = new();
                    list10.Add(item19);
                    list10.Add(item20);
                    RectangleF boundingRectangle10 = RectangleHelper.GetBoundingRectangle(list10);
                    if (closeShapeTool_0.BoundingBox.IntersectsWith(boundingRectangle10))
                    {
                        return smethod_6(closeShapeTool_0, curveParameter11, lineParameter9, unitPoint, unitPoint2, bool_0, bool_1);
                    }
                }
                else if (!isLeadInAsArcSelected && isLeadOutAsArcSelected)
                {
                    LineParameter lineParameter10 = new(leadPoint_0.LeadInPoint, unitPoint);
                    double radius12 = PointHelper.Distance(leadPoint_0.LeadOutArcCenterPoint, leadPoint_0.LeadOutPoint);
                    CurveParameter curveParameter12 = new(leadPoint_0.LeadOutArcCenterPoint, radius12, unitPoint2, leadPoint_0.LeadOutPoint, CommonEnums.eArc3PDirection.kCCW);
                    IDrawObject item21 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter10);
                    IDrawObject item22 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter12);
                    List<IDrawObject> list11 = new();
                    list11.Add(item21);
                    list11.Add(item22);
                    RectangleF boundingRectangle11 = RectangleHelper.GetBoundingRectangle(list11);
                    if (closeShapeTool_0.BoundingBox.IntersectsWith(boundingRectangle11))
                    {
                        return smethod_6(closeShapeTool_0, lineParameter10, curveParameter12, unitPoint, unitPoint2, bool_0, bool_1);
                    }
                }
                else
                {
                    LineParameter lineParameter11 = new(leadPoint_0.LeadInPoint, unitPoint);
                    LineParameter lineParameter12 = new(unitPoint2, leadPoint_0.LeadOutPoint);
                    IDrawObject item23 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter11);
                    IDrawObject item24 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter12);
                    List<IDrawObject> list12 = new();
                    list12.Add(item23);
                    list12.Add(item24);
                    RectangleF boundingRectangle12 = RectangleHelper.GetBoundingRectangle(list12);
                    if (closeShapeTool_0.BoundingBox.IntersectsWith(boundingRectangle12))
                    {
                        return smethod_6(closeShapeTool_0, lineParameter11, lineParameter12, unitPoint, unitPoint2, bool_0, bool_1);
                    }
                }
            }
            if (leadPoint_0 is LastCutEdgeLeadPoint)
            {
                UnitPoint unitPoint3 = leadPoint_0.IsLiloPointOnShapeDifferent ? leadPoint_0.LiPointOnShape : leadPoint_0.LiloPointOnShape;
                UnitPoint unitPoint4 = leadPoint_0.IsLiloPointOnShapeDifferent ? leadPoint_0.LoPointOnShape : leadPoint_0.LiloPointOnShape;
                if (closeShapeTool_0.IsOuterShape)
                {
                    if (isLeadInAsArcSelected2 && isLeadOutAsArcSelected2)
                    {
                        double radius13 = PointHelper.Distance(leadPoint_0.LeadInArcCenterPoint, leadPoint_0.LeadInPoint);
                        CurveParameter curveParameter13 = new(leadPoint_0.LeadInArcCenterPoint, radius13, leadPoint_0.LeadInPoint, unitPoint3, CommonEnums.eArc3PDirection.kCCW);
                        double radius14 = PointHelper.Distance(leadPoint_0.LeadOutArcCenterPoint, leadPoint_0.LeadOutPoint);
                        CurveParameter curveParameter14 = new(leadPoint_0.LeadOutArcCenterPoint, radius14, unitPoint4, leadPoint_0.LeadOutPoint, CommonEnums.eArc3PDirection.kCCW);
                        IDrawObject item25 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter13);
                        IDrawObject item26 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter14);
                        List<IDrawObject> list13 = new();
                        list13.Add(item25);
                        list13.Add(item26);
                        RectangleF boundingRectangle13 = RectangleHelper.GetBoundingRectangle(list13);
                        if (closeShapeTool_0.BoundingBox.IntersectsWith(boundingRectangle13))
                        {
                            return smethod_6(closeShapeTool_0, curveParameter13, curveParameter14, unitPoint3, unitPoint4, bool_0, bool_1);
                        }
                    }
                    else if (isLeadInAsArcSelected2 && !isLeadOutAsArcSelected2)
                    {
                        double radius15 = PointHelper.Distance(leadPoint_0.LeadInArcCenterPoint, leadPoint_0.LeadInPoint);
                        CurveParameter curveParameter15 = new(leadPoint_0.LeadInArcCenterPoint, radius15, leadPoint_0.LeadInPoint, unitPoint3, CommonEnums.eArc3PDirection.kCCW);
                        LineParameter lineParameter13 = new(unitPoint4, leadPoint_0.LeadOutPoint);
                        IDrawObject item27 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter15);
                        IDrawObject item28 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter13);
                        List<IDrawObject> list14 = new();
                        list14.Add(item27);
                        list14.Add(item28);
                        RectangleF boundingRectangle14 = RectangleHelper.GetBoundingRectangle(list14);
                        if (closeShapeTool_0.BoundingBox.IntersectsWith(boundingRectangle14))
                        {
                            return smethod_6(closeShapeTool_0, curveParameter15, lineParameter13, unitPoint3, unitPoint4, bool_0, bool_1);
                        }
                    }
                    else if (!isLeadInAsArcSelected2 && isLeadOutAsArcSelected2)
                    {
                        LineParameter lineParameter14 = new(leadPoint_0.LeadInPoint, unitPoint3);
                        double radius16 = PointHelper.Distance(leadPoint_0.LeadOutArcCenterPoint, leadPoint_0.LeadOutPoint);
                        CurveParameter curveParameter16 = new(leadPoint_0.LeadOutArcCenterPoint, radius16, unitPoint4, leadPoint_0.LeadOutPoint, CommonEnums.eArc3PDirection.kCCW);
                        IDrawObject item29 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter14);
                        IDrawObject item30 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter16);
                        List<IDrawObject> list15 = new();
                        list15.Add(item29);
                        list15.Add(item30);
                        RectangleF boundingRectangle15 = RectangleHelper.GetBoundingRectangle(list15);
                        if (closeShapeTool_0.BoundingBox.IntersectsWith(boundingRectangle15))
                        {
                            return smethod_6(closeShapeTool_0, lineParameter14, curveParameter16, unitPoint3, unitPoint4, bool_0, bool_1);
                        }
                    }
                    else
                    {
                        LineParameter lineParameter15 = new(leadPoint_0.LeadInPoint, unitPoint3);
                        LineParameter lineParameter16 = new(unitPoint4, leadPoint_0.LeadOutPoint);
                        IDrawObject item31 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter15);
                        IDrawObject item32 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter16);
                        List<IDrawObject> list16 = new();
                        list16.Add(item31);
                        list16.Add(item32);
                        RectangleF boundingRectangle16 = RectangleHelper.GetBoundingRectangle(list16);
                        if (closeShapeTool_0.BoundingBox.IntersectsWith(boundingRectangle16))
                        {
                            return smethod_6(closeShapeTool_0, lineParameter15, lineParameter16, unitPoint3, unitPoint4, bool_0, bool_1);
                        }
                    }
                    return false;
                }
                if (isLeadInAsArcSelected && isLeadOutAsArcSelected)
                {
                    double radius17 = PointHelper.Distance(leadPoint_0.LeadInArcCenterPoint, leadPoint_0.LeadInPoint);
                    CurveParameter curveParameter17 = new(leadPoint_0.LeadInArcCenterPoint, radius17, leadPoint_0.LeadInPoint, unitPoint3, CommonEnums.eArc3PDirection.kCCW);
                    double radius18 = PointHelper.Distance(leadPoint_0.LeadOutArcCenterPoint, leadPoint_0.LeadOutPoint);
                    CurveParameter curveParameter18 = new(leadPoint_0.LeadOutArcCenterPoint, radius18, unitPoint4, leadPoint_0.LeadOutPoint, CommonEnums.eArc3PDirection.kCCW);
                    IDrawObject item33 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter17);
                    IDrawObject item34 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter18);
                    List<IDrawObject> list17 = new();
                    list17.Add(item33);
                    list17.Add(item34);
                    RectangleF boundingRectangle17 = RectangleHelper.GetBoundingRectangle(list17);
                    if (closeShapeTool_0.BoundingBox.IntersectsWith(boundingRectangle17))
                    {
                        return smethod_6(closeShapeTool_0, curveParameter17, curveParameter18, unitPoint3, unitPoint4, bool_0, bool_1);
                    }
                }
                else if (isLeadInAsArcSelected && !isLeadOutAsArcSelected)
                {
                    double radius19 = PointHelper.Distance(leadPoint_0.LeadInArcCenterPoint, leadPoint_0.LeadInPoint);
                    CurveParameter curveParameter19 = new(leadPoint_0.LeadInArcCenterPoint, radius19, leadPoint_0.LeadInPoint, unitPoint3, CommonEnums.eArc3PDirection.kCCW);
                    LineParameter lineParameter17 = new(unitPoint4, leadPoint_0.LeadOutPoint);
                    IDrawObject item35 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter19);
                    IDrawObject item36 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter17);
                    List<IDrawObject> list18 = new();
                    list18.Add(item35);
                    list18.Add(item36);
                    RectangleF boundingRectangle18 = RectangleHelper.GetBoundingRectangle(list18);
                    if (closeShapeTool_0.BoundingBox.IntersectsWith(boundingRectangle18))
                    {
                        return smethod_6(closeShapeTool_0, curveParameter19, lineParameter17, unitPoint3, unitPoint4, bool_0, bool_1);
                    }
                }
                else if (!isLeadInAsArcSelected && isLeadOutAsArcSelected)
                {
                    LineParameter lineParameter18 = new(leadPoint_0.LeadInPoint, unitPoint3);
                    double radius20 = PointHelper.Distance(leadPoint_0.LeadOutArcCenterPoint, leadPoint_0.LeadOutPoint);
                    CurveParameter curveParameter20 = new(leadPoint_0.LeadOutArcCenterPoint, radius20, unitPoint4, leadPoint_0.LeadOutPoint, CommonEnums.eArc3PDirection.kCCW);
                    IDrawObject item37 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter18);
                    IDrawObject item38 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter20);
                    List<IDrawObject> list19 = new();
                    list19.Add(item37);
                    list19.Add(item38);
                    RectangleF boundingRectangle19 = RectangleHelper.GetBoundingRectangle(list19);
                    if (closeShapeTool_0.BoundingBox.IntersectsWith(boundingRectangle19))
                    {
                        return smethod_6(closeShapeTool_0, lineParameter18, curveParameter20, unitPoint3, unitPoint4, bool_0, bool_1);
                    }
                }
                else
                {
                    LineParameter lineParameter19 = new(leadPoint_0.LeadInPoint, unitPoint3);
                    LineParameter lineParameter20 = new(unitPoint4, leadPoint_0.LeadOutPoint);
                    IDrawObject item39 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter19);
                    IDrawObject item40 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter20);
                    List<IDrawObject> list20 = new();
                    list20.Add(item39);
                    list20.Add(item40);
                    RectangleF boundingRectangle20 = RectangleHelper.GetBoundingRectangle(list20);
                    if (closeShapeTool_0.BoundingBox.IntersectsWith(boundingRectangle20))
                    {
                        return smethod_6(closeShapeTool_0, lineParameter19, lineParameter20, unitPoint3, unitPoint4, bool_0, bool_1);
                    }
                }
            }
            if (leadPoint_0 is BevelLeadPoint)
            {
                UnitPoint unitPoint5 = leadPoint_0.IsLiloPointOnShapeDifferent ? leadPoint_0.LiPointOnShape : leadPoint_0.LiloPointOnShape;
                UnitPoint unitPoint6 = leadPoint_0.IsLiloPointOnShapeDifferent ? leadPoint_0.LoPointOnShape : leadPoint_0.LiloPointOnShape;
                if (closeShapeTool_0.IsOuterShape)
                {
                    if (isLeadInAsArcSelected2 && isLeadOutAsArcSelected2)
                    {
                        double radius21 = PointHelper.Distance(leadPoint_0.LeadInArcCenterPoint, leadPoint_0.LeadInPoint);
                        CurveParameter curveParameter21 = new(leadPoint_0.LeadInArcCenterPoint, radius21, leadPoint_0.LeadInPoint, unitPoint5, CommonEnums.eArc3PDirection.kCCW);
                        double radius22 = PointHelper.Distance(leadPoint_0.LeadOutArcCenterPoint, leadPoint_0.LeadOutPoint);
                        CurveParameter curveParameter22 = new(leadPoint_0.LeadOutArcCenterPoint, radius22, unitPoint6, leadPoint_0.LeadOutPoint, CommonEnums.eArc3PDirection.kCCW);
                        IDrawObject item41 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter21);
                        IDrawObject item42 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter22);
                        List<IDrawObject> list21 = new();
                        list21.Add(item41);
                        list21.Add(item42);
                        RectangleF boundingRectangle21 = RectangleHelper.GetBoundingRectangle(list21);
                        if (closeShapeTool_0.BoundingBox.IntersectsWith(boundingRectangle21))
                        {
                            return smethod_6(closeShapeTool_0, curveParameter21, curveParameter22, unitPoint5, unitPoint6, bool_0, bool_1);
                        }
                    }
                    else if (isLeadInAsArcSelected2 && !isLeadOutAsArcSelected2)
                    {
                        double radius23 = PointHelper.Distance(leadPoint_0.LeadInArcCenterPoint, leadPoint_0.LeadInPoint);
                        CurveParameter curveParameter23 = new(leadPoint_0.LeadInArcCenterPoint, radius23, leadPoint_0.LeadInPoint, unitPoint5, CommonEnums.eArc3PDirection.kCCW);
                        LineParameter lineParameter21 = new(unitPoint6, leadPoint_0.LeadOutPoint);
                        IDrawObject item43 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter23);
                        IDrawObject item44 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter21);
                        List<IDrawObject> list22 = new();
                        list22.Add(item43);
                        list22.Add(item44);
                        RectangleF boundingRectangle22 = RectangleHelper.GetBoundingRectangle(list22);
                        if (closeShapeTool_0.BoundingBox.IntersectsWith(boundingRectangle22))
                        {
                            return smethod_6(closeShapeTool_0, curveParameter23, lineParameter21, unitPoint5, unitPoint6, bool_0, bool_1);
                        }
                    }
                    else if (!isLeadInAsArcSelected2 && isLeadOutAsArcSelected2)
                    {
                        LineParameter lineParameter22 = new(leadPoint_0.LeadInPoint, unitPoint5);
                        double radius24 = PointHelper.Distance(leadPoint_0.LeadOutArcCenterPoint, leadPoint_0.LeadOutPoint);
                        CurveParameter curveParameter24 = new(leadPoint_0.LeadOutArcCenterPoint, radius24, unitPoint6, leadPoint_0.LeadOutPoint, CommonEnums.eArc3PDirection.kCCW);
                        IDrawObject item45 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter22);
                        IDrawObject item46 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter24);
                        List<IDrawObject> list23 = new();
                        list23.Add(item45);
                        list23.Add(item46);
                        RectangleF boundingRectangle23 = RectangleHelper.GetBoundingRectangle(list23);
                        if (closeShapeTool_0.BoundingBox.IntersectsWith(boundingRectangle23))
                        {
                            return smethod_6(closeShapeTool_0, lineParameter22, curveParameter24, unitPoint5, unitPoint6, bool_0, bool_1);
                        }
                    }
                    else
                    {
                        LineParameter lineParameter23 = new(leadPoint_0.LeadInPoint, unitPoint5);
                        LineParameter lineParameter24 = new(unitPoint6, leadPoint_0.LeadOutPoint);
                        IDrawObject item47 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter23);
                        IDrawObject item48 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter24);
                        List<IDrawObject> list24 = new();
                        list24.Add(item47);
                        list24.Add(item48);
                        RectangleF boundingRectangle24 = RectangleHelper.GetBoundingRectangle(list24);
                        if (closeShapeTool_0.BoundingBox.IntersectsWith(boundingRectangle24))
                        {
                            return smethod_6(closeShapeTool_0, lineParameter23, lineParameter24, unitPoint5, unitPoint6, bool_0, bool_1);
                        }
                    }
                    return false;
                }
                if (isLeadInAsArcSelected && isLeadOutAsArcSelected)
                {
                    double radius25 = PointHelper.Distance(leadPoint_0.LeadInArcCenterPoint, leadPoint_0.LeadInPoint);
                    CurveParameter curveParameter25 = new(leadPoint_0.LeadInArcCenterPoint, radius25, leadPoint_0.LeadInPoint, unitPoint5, CommonEnums.eArc3PDirection.kCCW);
                    double radius26 = PointHelper.Distance(leadPoint_0.LeadOutArcCenterPoint, leadPoint_0.LeadOutPoint);
                    CurveParameter curveParameter26 = new(leadPoint_0.LeadOutArcCenterPoint, radius26, unitPoint6, leadPoint_0.LeadOutPoint, CommonEnums.eArc3PDirection.kCCW);
                    IDrawObject item49 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter25);
                    IDrawObject item50 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter26);
                    List<IDrawObject> list25 = new();
                    list25.Add(item49);
                    list25.Add(item50);
                    RectangleF boundingRectangle25 = RectangleHelper.GetBoundingRectangle(list25);
                    if (closeShapeTool_0.BoundingBox.IntersectsWith(boundingRectangle25))
                    {
                        return smethod_6(closeShapeTool_0, curveParameter25, curveParameter26, unitPoint5, unitPoint6, bool_0, bool_1);
                    }
                }
                else if (isLeadInAsArcSelected && !isLeadOutAsArcSelected)
                {
                    double radius27 = PointHelper.Distance(leadPoint_0.LeadInArcCenterPoint, leadPoint_0.LeadInPoint);
                    CurveParameter curveParameter27 = new(leadPoint_0.LeadInArcCenterPoint, radius27, leadPoint_0.LeadInPoint, unitPoint5, CommonEnums.eArc3PDirection.kCCW);
                    LineParameter lineParameter25 = new(unitPoint6, leadPoint_0.LeadOutPoint);
                    IDrawObject item51 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter27);
                    IDrawObject item52 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter25);
                    List<IDrawObject> list26 = new();
                    list26.Add(item51);
                    list26.Add(item52);
                    RectangleF boundingRectangle26 = RectangleHelper.GetBoundingRectangle(list26);
                    if (closeShapeTool_0.BoundingBox.IntersectsWith(boundingRectangle26))
                    {
                        return smethod_6(closeShapeTool_0, curveParameter27, lineParameter25, unitPoint5, unitPoint6, bool_0, bool_1);
                    }
                }
                else if (!isLeadInAsArcSelected && isLeadOutAsArcSelected)
                {
                    LineParameter lineParameter26 = new(leadPoint_0.LeadInPoint, unitPoint5);
                    double radius28 = PointHelper.Distance(leadPoint_0.LeadOutArcCenterPoint, leadPoint_0.LeadOutPoint);
                    CurveParameter curveParameter28 = new(leadPoint_0.LeadOutArcCenterPoint, radius28, unitPoint6, leadPoint_0.LeadOutPoint, CommonEnums.eArc3PDirection.kCCW);
                    IDrawObject item53 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter26);
                    IDrawObject item54 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter28);
                    List<IDrawObject> list27 = new();
                    list27.Add(item53);
                    list27.Add(item54);
                    RectangleF boundingRectangle27 = RectangleHelper.GetBoundingRectangle(list27);
                    if (closeShapeTool_0.BoundingBox.IntersectsWith(boundingRectangle27))
                    {
                        return smethod_6(closeShapeTool_0, lineParameter26, curveParameter28, unitPoint5, unitPoint6, bool_0, bool_1);
                    }
                }
                else
                {
                    LineParameter lineParameter27 = new(leadPoint_0.LeadInPoint, unitPoint5);
                    LineParameter lineParameter28 = new(unitPoint6, leadPoint_0.LeadOutPoint);
                    IDrawObject item55 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter27);
                    IDrawObject item56 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter28);
                    List<IDrawObject> list28 = new();
                    list28.Add(item55);
                    list28.Add(item56);
                    RectangleF boundingRectangle28 = RectangleHelper.GetBoundingRectangle(list28);
                    if (closeShapeTool_0.BoundingBox.IntersectsWith(boundingRectangle28))
                    {
                        return smethod_6(closeShapeTool_0, lineParameter27, lineParameter28, unitPoint5, unitPoint6, bool_0, bool_1);
                    }
                }
            }
            if (leadPoint_0 is MicroJointLeadPoint)
            {
                UnitPoint unitPoint7 = leadPoint_0.IsLiloPointOnShapeDifferent ? leadPoint_0.LiPointOnShape : leadPoint_0.LiloPointOnShape;
                UnitPoint unitPoint8 = leadPoint_0.IsLiloPointOnShapeDifferent ? leadPoint_0.LoPointOnShape : leadPoint_0.LiloPointOnShape;
                if (closeShapeTool_0.IsOuterShape)
                {
                    if (isLeadInAsArcSelected2 && isLeadOutAsArcSelected2)
                    {
                        double radius29 = PointHelper.Distance(leadPoint_0.LeadInArcCenterPoint, leadPoint_0.LeadInPoint);
                        CurveParameter curveParameter29 = new(leadPoint_0.LeadInArcCenterPoint, radius29, leadPoint_0.LeadInPoint, unitPoint7, CommonEnums.eArc3PDirection.kCCW);
                        double radius30 = PointHelper.Distance(leadPoint_0.LeadOutArcCenterPoint, leadPoint_0.LeadOutPoint);
                        CurveParameter curveParameter30 = new(leadPoint_0.LeadOutArcCenterPoint, radius30, unitPoint8, leadPoint_0.LeadOutPoint, CommonEnums.eArc3PDirection.kCCW);
                        IDrawObject item57 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter29);
                        IDrawObject item58 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter30);
                        List<IDrawObject> list29 = new();
                        list29.Add(item57);
                        list29.Add(item58);
                        RectangleF boundingRectangle29 = RectangleHelper.GetBoundingRectangle(list29);
                        if (closeShapeTool_0.BoundingBox.IntersectsWith(boundingRectangle29))
                        {
                            return smethod_6(closeShapeTool_0, curveParameter29, curveParameter30, unitPoint7, unitPoint8, bool_0, bool_1);
                        }
                    }
                    else if (isLeadInAsArcSelected2 && !isLeadOutAsArcSelected2)
                    {
                        double radius31 = PointHelper.Distance(leadPoint_0.LeadInArcCenterPoint, leadPoint_0.LeadInPoint);
                        CurveParameter curveParameter31 = new(leadPoint_0.LeadInArcCenterPoint, radius31, leadPoint_0.LeadInPoint, unitPoint7, CommonEnums.eArc3PDirection.kCCW);
                        LineParameter lineParameter29 = new(unitPoint8, leadPoint_0.LeadOutPoint);
                        IDrawObject item59 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter31);
                        IDrawObject item60 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter29);
                        List<IDrawObject> list30 = new();
                        list30.Add(item59);
                        list30.Add(item60);
                        RectangleF boundingRectangle30 = RectangleHelper.GetBoundingRectangle(list30);
                        if (closeShapeTool_0.BoundingBox.IntersectsWith(boundingRectangle30))
                        {
                            return smethod_6(closeShapeTool_0, curveParameter31, lineParameter29, unitPoint7, unitPoint8, bool_0, bool_1);
                        }
                    }
                    else if (!isLeadInAsArcSelected2 && isLeadOutAsArcSelected2)
                    {
                        LineParameter lineParameter30 = new(leadPoint_0.LeadInPoint, unitPoint7);
                        double radius32 = PointHelper.Distance(leadPoint_0.LeadOutArcCenterPoint, leadPoint_0.LeadOutPoint);
                        CurveParameter curveParameter32 = new(leadPoint_0.LeadOutArcCenterPoint, radius32, unitPoint8, leadPoint_0.LeadOutPoint, CommonEnums.eArc3PDirection.kCCW);
                        IDrawObject item61 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter30);
                        IDrawObject item62 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter32);
                        List<IDrawObject> list31 = new();
                        list31.Add(item61);
                        list31.Add(item62);
                        RectangleF boundingRectangle31 = RectangleHelper.GetBoundingRectangle(list31);
                        if (closeShapeTool_0.BoundingBox.IntersectsWith(boundingRectangle31))
                        {
                            return smethod_6(closeShapeTool_0, lineParameter30, curveParameter32, unitPoint7, unitPoint8, bool_0, bool_1);
                        }
                    }
                    else
                    {
                        LineParameter lineParameter31 = new(leadPoint_0.LeadInPoint, unitPoint7);
                        LineParameter lineParameter32 = new(unitPoint8, leadPoint_0.LeadOutPoint);
                        IDrawObject item63 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter31);
                        IDrawObject item64 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter32);
                        List<IDrawObject> list32 = new();
                        list32.Add(item63);
                        list32.Add(item64);
                        RectangleF boundingRectangle32 = RectangleHelper.GetBoundingRectangle(list32);
                        if (closeShapeTool_0.BoundingBox.IntersectsWith(boundingRectangle32))
                        {
                            return smethod_6(closeShapeTool_0, lineParameter31, lineParameter32, unitPoint7, unitPoint8, bool_0, bool_1);
                        }
                    }
                    return false;
                }
                if (isLeadInAsArcSelected && isLeadOutAsArcSelected)
                {
                    double radius33 = PointHelper.Distance(leadPoint_0.LeadInArcCenterPoint, leadPoint_0.LeadInPoint);
                    CurveParameter curveParameter33 = new(leadPoint_0.LeadInArcCenterPoint, radius33, leadPoint_0.LeadInPoint, unitPoint7, CommonEnums.eArc3PDirection.kCCW);
                    double radius34 = PointHelper.Distance(leadPoint_0.LeadOutArcCenterPoint, leadPoint_0.LeadOutPoint);
                    CurveParameter curveParameter34 = new(leadPoint_0.LeadOutArcCenterPoint, radius34, unitPoint8, leadPoint_0.LeadOutPoint, CommonEnums.eArc3PDirection.kCCW);
                    IDrawObject item65 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter33);
                    IDrawObject item66 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter34);
                    List<IDrawObject> list33 = new();
                    list33.Add(item65);
                    list33.Add(item66);
                    RectangleF boundingRectangle33 = RectangleHelper.GetBoundingRectangle(list33);
                    if (closeShapeTool_0.BoundingBox.IntersectsWith(boundingRectangle33))
                    {
                        return smethod_6(closeShapeTool_0, curveParameter33, curveParameter34, unitPoint7, unitPoint8, bool_0, bool_1);
                    }
                }
                else if (isLeadInAsArcSelected && !isLeadOutAsArcSelected)
                {
                    double radius35 = PointHelper.Distance(leadPoint_0.LeadInArcCenterPoint, leadPoint_0.LeadInPoint);
                    CurveParameter curveParameter35 = new(leadPoint_0.LeadInArcCenterPoint, radius35, leadPoint_0.LeadInPoint, unitPoint7, CommonEnums.eArc3PDirection.kCCW);
                    LineParameter lineParameter33 = new(unitPoint8, leadPoint_0.LeadOutPoint);
                    IDrawObject item67 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter35);
                    IDrawObject item68 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter33);
                    List<IDrawObject> list34 = new();
                    list34.Add(item67);
                    list34.Add(item68);
                    RectangleF boundingRectangle34 = RectangleHelper.GetBoundingRectangle(list34);
                    if (closeShapeTool_0.BoundingBox.IntersectsWith(boundingRectangle34))
                    {
                        return smethod_6(closeShapeTool_0, curveParameter35, lineParameter33, unitPoint7, unitPoint8, bool_0, bool_1);
                    }
                }
                else if (!isLeadInAsArcSelected && isLeadOutAsArcSelected)
                {
                    LineParameter lineParameter34 = new(leadPoint_0.LeadInPoint, unitPoint7);
                    double radius36 = PointHelper.Distance(leadPoint_0.LeadOutArcCenterPoint, leadPoint_0.LeadOutPoint);
                    CurveParameter curveParameter36 = new(leadPoint_0.LeadOutArcCenterPoint, radius36, unitPoint8, leadPoint_0.LeadOutPoint, CommonEnums.eArc3PDirection.kCCW);
                    IDrawObject item69 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter34);
                    IDrawObject item70 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter36);
                    List<IDrawObject> list35 = new();
                    list35.Add(item69);
                    list35.Add(item70);
                    RectangleF boundingRectangle35 = RectangleHelper.GetBoundingRectangle(list35);
                    if (closeShapeTool_0.BoundingBox.IntersectsWith(boundingRectangle35))
                    {
                        return smethod_6(closeShapeTool_0, lineParameter34, curveParameter36, unitPoint7, unitPoint8, bool_0, bool_1);
                    }
                }
                else
                {
                    LineParameter lineParameter35 = new(leadPoint_0.LeadInPoint, unitPoint7);
                    LineParameter lineParameter36 = new(unitPoint8, leadPoint_0.LeadOutPoint);
                    IDrawObject item71 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter35);
                    IDrawObject item72 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter36);
                    List<IDrawObject> list36 = new();
                    list36.Add(item71);
                    list36.Add(item72);
                    RectangleF boundingRectangle36 = RectangleHelper.GetBoundingRectangle(list36);
                    if (closeShapeTool_0.BoundingBox.IntersectsWith(boundingRectangle36))
                    {
                        return smethod_6(closeShapeTool_0, lineParameter35, lineParameter36, unitPoint7, unitPoint8, bool_0, bool_1);
                    }
                }
            }
            if (leadPoint_0 is CutEdgeNotCutEdgeLeadPoint)
            {
                UnitPoint unitPoint9 = leadPoint_0.IsLiloPointOnShapeDifferent ? leadPoint_0.LiPointOnShape : leadPoint_0.LiloPointOnShape;
                UnitPoint unitPoint10 = leadPoint_0.IsLiloPointOnShapeDifferent ? leadPoint_0.LoPointOnShape : leadPoint_0.LiloPointOnShape;
                if (closeShapeTool_0.IsOuterShape)
                {
                    if (isLeadInAsArcSelected2 && isLeadOutAsArcSelected2)
                    {
                        double radius37 = PointHelper.Distance(leadPoint_0.LeadInArcCenterPoint, leadPoint_0.LeadInPoint);
                        CurveParameter curveParameter37 = new(leadPoint_0.LeadInArcCenterPoint, radius37, leadPoint_0.LeadInPoint, unitPoint9, CommonEnums.eArc3PDirection.kCCW);
                        double radius38 = PointHelper.Distance(leadPoint_0.LeadOutArcCenterPoint, leadPoint_0.LeadOutPoint);
                        CurveParameter curveParameter38 = new(leadPoint_0.LeadOutArcCenterPoint, radius38, unitPoint10, leadPoint_0.LeadOutPoint, CommonEnums.eArc3PDirection.kCCW);
                        IDrawObject item73 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter37);
                        IDrawObject item74 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter38);
                        List<IDrawObject> list37 = new();
                        list37.Add(item73);
                        list37.Add(item74);
                        RectangleF boundingRectangle37 = RectangleHelper.GetBoundingRectangle(list37);
                        if (closeShapeTool_0.BoundingBox.IntersectsWith(boundingRectangle37))
                        {
                            return smethod_6(closeShapeTool_0, curveParameter37, curveParameter38, unitPoint9, unitPoint10, bool_0, bool_1);
                        }
                    }
                    else if (isLeadInAsArcSelected2 && !isLeadOutAsArcSelected2)
                    {
                        double radius39 = PointHelper.Distance(leadPoint_0.LeadInArcCenterPoint, leadPoint_0.LeadInPoint);
                        CurveParameter curveParameter39 = new(leadPoint_0.LeadInArcCenterPoint, radius39, leadPoint_0.LeadInPoint, unitPoint9, CommonEnums.eArc3PDirection.kCCW);
                        LineParameter lineParameter37 = new(unitPoint10, leadPoint_0.LeadOutPoint);
                        IDrawObject item75 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter39);
                        IDrawObject item76 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter37);
                        List<IDrawObject> list38 = new();
                        list38.Add(item75);
                        list38.Add(item76);
                        RectangleF boundingRectangle38 = RectangleHelper.GetBoundingRectangle(list38);
                        if (closeShapeTool_0.BoundingBox.IntersectsWith(boundingRectangle38))
                        {
                            return smethod_6(closeShapeTool_0, curveParameter39, lineParameter37, unitPoint9, unitPoint10, bool_0, bool_1);
                        }
                    }
                    else if (!isLeadInAsArcSelected2 && isLeadOutAsArcSelected2)
                    {
                        LineParameter lineParameter38 = new(leadPoint_0.LeadInPoint, unitPoint9);
                        double radius40 = PointHelper.Distance(leadPoint_0.LeadOutArcCenterPoint, leadPoint_0.LeadOutPoint);
                        CurveParameter curveParameter40 = new(leadPoint_0.LeadOutArcCenterPoint, radius40, unitPoint10, leadPoint_0.LeadOutPoint, CommonEnums.eArc3PDirection.kCCW);
                        IDrawObject item77 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter38);
                        IDrawObject item78 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter40);
                        List<IDrawObject> list39 = new();
                        list39.Add(item77);
                        list39.Add(item78);
                        RectangleF boundingRectangle39 = RectangleHelper.GetBoundingRectangle(list39);
                        if (closeShapeTool_0.BoundingBox.IntersectsWith(boundingRectangle39))
                        {
                            return smethod_6(closeShapeTool_0, lineParameter38, curveParameter40, unitPoint9, unitPoint10, bool_0, bool_1);
                        }
                    }
                    else
                    {
                        LineParameter lineParameter39 = new(leadPoint_0.LeadInPoint, unitPoint9);
                        LineParameter lineParameter40 = new(unitPoint10, leadPoint_0.LeadOutPoint);
                        IDrawObject item79 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter39);
                        IDrawObject item80 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter40);
                        List<IDrawObject> list40 = new();
                        list40.Add(item79);
                        list40.Add(item80);
                        RectangleF boundingRectangle40 = RectangleHelper.GetBoundingRectangle(list40);
                        if (closeShapeTool_0.BoundingBox.IntersectsWith(boundingRectangle40))
                        {
                            return smethod_6(closeShapeTool_0, lineParameter39, lineParameter40, unitPoint9, unitPoint10, bool_0, bool_1);
                        }
                    }
                    return false;
                }
                if (isLeadInAsArcSelected && isLeadOutAsArcSelected)
                {
                    double radius41 = PointHelper.Distance(leadPoint_0.LeadInArcCenterPoint, leadPoint_0.LeadInPoint);
                    CurveParameter curveParameter41 = new(leadPoint_0.LeadInArcCenterPoint, radius41, leadPoint_0.LeadInPoint, unitPoint9, CommonEnums.eArc3PDirection.kCCW);
                    double radius42 = PointHelper.Distance(leadPoint_0.LeadOutArcCenterPoint, leadPoint_0.LeadOutPoint);
                    CurveParameter curveParameter42 = new(leadPoint_0.LeadOutArcCenterPoint, radius42, unitPoint10, leadPoint_0.LeadOutPoint, CommonEnums.eArc3PDirection.kCCW);
                    IDrawObject item81 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter41);
                    IDrawObject item82 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter42);
                    List<IDrawObject> list41 = new();
                    list41.Add(item81);
                    list41.Add(item82);
                    RectangleF boundingRectangle41 = RectangleHelper.GetBoundingRectangle(list41);
                    if (closeShapeTool_0.BoundingBox.IntersectsWith(boundingRectangle41))
                    {
                        return smethod_6(closeShapeTool_0, curveParameter41, curveParameter42, unitPoint9, unitPoint10, bool_0, bool_1);
                    }
                }
                else if (isLeadInAsArcSelected && !isLeadOutAsArcSelected)
                {
                    double radius43 = PointHelper.Distance(leadPoint_0.LeadInArcCenterPoint, leadPoint_0.LeadInPoint);
                    CurveParameter curveParameter43 = new(leadPoint_0.LeadInArcCenterPoint, radius43, leadPoint_0.LeadInPoint, unitPoint9, CommonEnums.eArc3PDirection.kCCW);
                    LineParameter lineParameter41 = new(unitPoint10, leadPoint_0.LeadOutPoint);
                    IDrawObject item83 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter43);
                    IDrawObject item84 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter41);
                    List<IDrawObject> list42 = new();
                    list42.Add(item83);
                    list42.Add(item84);
                    RectangleF boundingRectangle42 = RectangleHelper.GetBoundingRectangle(list42);
                    if (closeShapeTool_0.BoundingBox.IntersectsWith(boundingRectangle42))
                    {
                        return smethod_6(closeShapeTool_0, curveParameter43, lineParameter41, unitPoint9, unitPoint10, bool_0, bool_1);
                    }
                }
                else if (!isLeadInAsArcSelected && isLeadOutAsArcSelected)
                {
                    LineParameter lineParameter42 = new(leadPoint_0.LeadInPoint, unitPoint9);
                    double radius44 = PointHelper.Distance(leadPoint_0.LeadOutArcCenterPoint, leadPoint_0.LeadOutPoint);
                    CurveParameter curveParameter44 = new(leadPoint_0.LeadOutArcCenterPoint, radius44, unitPoint10, leadPoint_0.LeadOutPoint, CommonEnums.eArc3PDirection.kCCW);
                    IDrawObject item85 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter42);
                    IDrawObject item86 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter44);
                    List<IDrawObject> list43 = new();
                    list43.Add(item85);
                    list43.Add(item86);
                    RectangleF boundingRectangle43 = RectangleHelper.GetBoundingRectangle(list43);
                    if (closeShapeTool_0.BoundingBox.IntersectsWith(boundingRectangle43))
                    {
                        return smethod_6(closeShapeTool_0, lineParameter42, curveParameter44, unitPoint9, unitPoint10, bool_0, bool_1);
                    }
                }
                else
                {
                    LineParameter lineParameter43 = new(leadPoint_0.LeadInPoint, unitPoint9);
                    LineParameter lineParameter44 = new(unitPoint10, leadPoint_0.LeadOutPoint);
                    IDrawObject item87 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter43);
                    IDrawObject item88 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter44);
                    List<IDrawObject> list44 = new();
                    list44.Add(item87);
                    list44.Add(item88);
                    RectangleF boundingRectangle44 = RectangleHelper.GetBoundingRectangle(list44);
                    if (closeShapeTool_0.BoundingBox.IntersectsWith(boundingRectangle44))
                    {
                        return smethod_6(closeShapeTool_0, lineParameter43, lineParameter44, unitPoint9, unitPoint10, bool_0, bool_1);
                    }
                }
            }
            if (isLeadInAsArcSelected && isLeadOutAsArcSelected)
            {
                double radius45 = PointHelper.Distance(leadPoint_0.LeadInArcCenterPoint, leadPoint_0.LeadInPoint);
                CurveParameter curveParameter45 = new(leadPoint_0.LeadInArcCenterPoint, radius45, leadPoint_0.LeadInPoint, leadPoint_0.LiloPointOnShape, CommonEnums.eArc3PDirection.kCCW);
                double radius46 = PointHelper.Distance(leadPoint_0.LeadOutArcCenterPoint, leadPoint_0.LeadOutPoint);
                CurveParameter curveParameter46 = new(leadPoint_0.LeadOutArcCenterPoint, radius46, leadPoint_0.LiloPointOnShape, leadPoint_0.LeadOutPoint, CommonEnums.eArc3PDirection.kCCW);
                IDrawObject item89 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter45);
                IDrawObject item90 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter46);
                List<IDrawObject> list45 = new();
                list45.Add(item89);
                list45.Add(item90);
                RectangleF boundingRectangle45 = RectangleHelper.GetBoundingRectangle(list45);
                if (closeShapeTool_0.BoundingBox.IntersectsWith(boundingRectangle45))
                {
                    return smethod_5(closeShapeTool_0, curveParameter45, curveParameter46, leadPoint_0.LiloPointOnShape, bool_0, bool_1);
                }
            }
            else if (isLeadInAsArcSelected && !isLeadOutAsArcSelected)
            {
                double radius47 = PointHelper.Distance(leadPoint_0.LeadInArcCenterPoint, leadPoint_0.LeadInPoint);
                CurveParameter curveParameter47 = new(leadPoint_0.LeadInArcCenterPoint, radius47, leadPoint_0.LeadInPoint, leadPoint_0.LiloPointOnShape, (leadPoint_0.LeadCuttingDirection.ManualCuttingDirection != CommonEnums.eRotationDirection.CW) ? CommonEnums.eArc3PDirection.kCCW : CommonEnums.eArc3PDirection.kCW);
                LineParameter lineParameter45 = new(leadPoint_0.LiloPointOnShape, leadPoint_0.LeadOutPoint);
                IDrawObject item91 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter47);
                IDrawObject item92 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter45);
                List<IDrawObject> list46 = new();
                list46.Add(item91);
                list46.Add(item92);
                RectangleF boundingRectangle46 = RectangleHelper.GetBoundingRectangle(list46);
                if (closeShapeTool_0.BoundingBox.IntersectsWith(boundingRectangle46))
                {
                    return smethod_5(closeShapeTool_0, curveParameter47, lineParameter45, leadPoint_0.LiloPointOnShape, bool_0, bool_1);
                }
            }
            else if (!isLeadInAsArcSelected && isLeadOutAsArcSelected)
            {
                LineParameter lineParameter46 = new(leadPoint_0.LeadInPoint, leadPoint_0.LiloPointOnShape);
                double radius48 = PointHelper.Distance(leadPoint_0.LeadOutArcCenterPoint, leadPoint_0.LeadOutPoint);
                CurveParameter curveParameter48 = new(leadPoint_0.LeadOutArcCenterPoint, radius48, leadPoint_0.LiloPointOnShape, leadPoint_0.LeadOutPoint, (leadPoint_0.LeadCuttingDirection.ManualCuttingDirection != CommonEnums.eRotationDirection.CW) ? CommonEnums.eArc3PDirection.kCCW : CommonEnums.eArc3PDirection.kCW);
                IDrawObject item93 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter46);
                IDrawObject item94 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter48);
                List<IDrawObject> list47 = new();
                list47.Add(item93);
                list47.Add(item94);
                RectangleF boundingRectangle47 = RectangleHelper.GetBoundingRectangle(list47);
                if (closeShapeTool_0.BoundingBox.IntersectsWith(boundingRectangle47))
                {
                    return smethod_5(closeShapeTool_0, lineParameter46, curveParameter48, leadPoint_0.LiloPointOnShape, bool_0, bool_1);
                }
            }
            else
            {
                LineParameter lineParameter47 = new(leadPoint_0.LeadInPoint, leadPoint_0.LiloPointOnShape);
                LineParameter lineParameter48 = new(leadPoint_0.LiloPointOnShape, leadPoint_0.LeadOutPoint);
                IDrawObject item95 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter47);
                IDrawObject item96 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter48);
                List<IDrawObject> list48 = new();
                list48.Add(item95);
                list48.Add(item96);
                RectangleF boundingRectangle48 = RectangleHelper.GetBoundingRectangle(list48);
                if (closeShapeTool_0.BoundingBox.IntersectsWith(boundingRectangle48))
                {
                    return smethod_5(closeShapeTool_0, lineParameter47, lineParameter48, leadPoint_0.LiloPointOnShape, bool_0, bool_1);
                }
            }
            return false;
        }

        public static bool CheckLeadPointCamShapeIntersection(LeadPoint leadPoint_0, IEnumerable<CAMShapeTool> ienumerable_0)
        {
            bool isLeadInAsArcSelected = leadPoint_0.IsLeadInAsArcSelected;
            bool isLeadOutAsArcSelected = leadPoint_0.IsLeadOutAsArcSelected;
            bool isLeadInAsArcSelected2 = leadPoint_0.IsLeadInAsArcSelected;
            bool isLeadOutAsArcSelected2 = leadPoint_0.IsLeadOutAsArcSelected;
            if (leadPoint_0 is OuterCloseShapeLeadPoint)
            {
                if (isLeadInAsArcSelected && isLeadOutAsArcSelected)
                {
                    double radius = PointHelper.Distance(leadPoint_0.LeadInArcCenterPoint, leadPoint_0.LeadInPoint);
                    CurveParameter curveParameter = new(leadPoint_0.LeadInArcCenterPoint, radius, leadPoint_0.LeadInPoint, leadPoint_0.LiloPointOnShape, CommonEnums.eArc3PDirection.kCCW);
                    double radius2 = PointHelper.Distance(leadPoint_0.LeadOutArcCenterPoint, leadPoint_0.LeadOutPoint);
                    CurveParameter curveParameter2 = new(leadPoint_0.LeadOutArcCenterPoint, radius2, leadPoint_0.LiloPointOnShape, leadPoint_0.LeadOutPoint, CommonEnums.eArc3PDirection.kCCW);
                    IDrawObject idrawObject_ = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter);
                    IDrawObject idrawObject_2 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter2);
                    RectangleF rectangleF_ = smethod_3(idrawObject_, idrawObject_2);
                    foreach (CAMShapeTool item in ienumerable_0)
                    {
                        if (!smethod_10(item.CAMShapeParam.ClosedShapeOuterLayer, rectangleF_, curveParameter, curveParameter2))
                        {
                            foreach (CloseShapeTool closedShapeInnerObject in item.CAMShapeParam.ClosedShapeInnerObjects)
                            {
                                if (smethod_10(closedShapeInnerObject, rectangleF_, curveParameter, curveParameter2))
                                {
                                    return true;
                                }
                            }
                            if (!item.CAMShapeParam.ClosedShapeOuterLayer.BoundingBox.IntersectsWith(rectangleF_))
                            {
                                continue;
                            }
                            if (!ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(item.CAMShapeParam.ClosedShapeOuterLayer, curveParameter, curveParameter2, rectangleF_))
                            {
                                foreach (CloseShapeTool closedShapeInnerObject2 in item.CAMShapeParam.ClosedShapeInnerObjects)
                                {
                                    if (ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(closedShapeInnerObject2, curveParameter, curveParameter2, rectangleF_))
                                    {
                                        return true;
                                    }
                                }
                                continue;
                            }
                            return true;
                        }
                        return true;
                    }
                }
                else if (isLeadInAsArcSelected && !isLeadOutAsArcSelected)
                {
                    double radius3 = PointHelper.Distance(leadPoint_0.LeadInArcCenterPoint, leadPoint_0.LeadInPoint);
                    CurveParameter curveParameter3 = new(leadPoint_0.LeadInArcCenterPoint, radius3, leadPoint_0.LeadInPoint, leadPoint_0.LiloPointOnShape, CommonEnums.eArc3PDirection.kCCW);
                    LineParameter lineParameter = new(leadPoint_0.LiloPointOnShape, leadPoint_0.LeadOutPoint);
                    IDrawObject idrawObject_3 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter3);
                    IDrawObject idrawObject_4 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter);
                    RectangleF rectangleF_2 = smethod_3(idrawObject_3, idrawObject_4);
                    foreach (CAMShapeTool item2 in ienumerable_0)
                    {
                        if (!smethod_11(item2.CAMShapeParam.ClosedShapeOuterLayer, rectangleF_2, curveParameter3, lineParameter))
                        {
                            foreach (CloseShapeTool closedShapeInnerObject3 in item2.CAMShapeParam.ClosedShapeInnerObjects)
                            {
                                if (smethod_11(closedShapeInnerObject3, rectangleF_2, curveParameter3, lineParameter))
                                {
                                    return true;
                                }
                            }
                            if (!item2.CAMShapeParam.ClosedShapeOuterLayer.BoundingBox.IntersectsWith(rectangleF_2))
                            {
                                continue;
                            }
                            if (!ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(item2.CAMShapeParam.ClosedShapeOuterLayer, curveParameter3, lineParameter, rectangleF_2))
                            {
                                foreach (CloseShapeTool closedShapeInnerObject4 in item2.CAMShapeParam.ClosedShapeInnerObjects)
                                {
                                    if (ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(closedShapeInnerObject4, curveParameter3, lineParameter, rectangleF_2))
                                    {
                                        return true;
                                    }
                                }
                                continue;
                            }
                            return true;
                        }
                        return true;
                    }
                }
                else if (!isLeadInAsArcSelected && isLeadOutAsArcSelected)
                {
                    LineParameter lineParameter2 = new(leadPoint_0.LeadInPoint, leadPoint_0.LiloPointOnShape);
                    double radius4 = PointHelper.Distance(leadPoint_0.LeadOutArcCenterPoint, leadPoint_0.LeadOutPoint);
                    CurveParameter curveParameter4 = new(leadPoint_0.LeadOutArcCenterPoint, radius4, leadPoint_0.LiloPointOnShape, leadPoint_0.LeadOutPoint, CommonEnums.eArc3PDirection.kCCW);
                    IDrawObject idrawObject_5 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter2);
                    IDrawObject idrawObject_6 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter4);
                    RectangleF rectangleF_3 = smethod_3(idrawObject_5, idrawObject_6);
                    foreach (CAMShapeTool item3 in ienumerable_0)
                    {
                        if (!smethod_12(item3.CAMShapeParam.ClosedShapeOuterLayer, rectangleF_3, lineParameter2, curveParameter4))
                        {
                            foreach (CloseShapeTool closedShapeInnerObject5 in item3.CAMShapeParam.ClosedShapeInnerObjects)
                            {
                                if (smethod_12(closedShapeInnerObject5, rectangleF_3, lineParameter2, curveParameter4))
                                {
                                    return true;
                                }
                            }
                            if (!item3.CAMShapeParam.ClosedShapeOuterLayer.BoundingBox.IntersectsWith(rectangleF_3))
                            {
                                continue;
                            }
                            if (!ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(item3.CAMShapeParam.ClosedShapeOuterLayer, lineParameter2, curveParameter4, rectangleF_3))
                            {
                                foreach (CloseShapeTool closedShapeInnerObject6 in item3.CAMShapeParam.ClosedShapeInnerObjects)
                                {
                                    if (ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(closedShapeInnerObject6, lineParameter2, curveParameter4, rectangleF_3))
                                    {
                                        return true;
                                    }
                                }
                                continue;
                            }
                            return true;
                        }
                        return true;
                    }
                }
                else
                {
                    LineParameter lineParameter3 = new(leadPoint_0.LeadInPoint, leadPoint_0.LiloPointOnShape);
                    LineParameter lineParameter4 = new(leadPoint_0.LiloPointOnShape, leadPoint_0.LeadOutPoint);
                    IDrawObject idrawObject_7 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter3);
                    IDrawObject idrawObject_8 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter4);
                    RectangleF rectangleF_4 = smethod_3(idrawObject_7, idrawObject_8);
                    foreach (CAMShapeTool item4 in ienumerable_0)
                    {
                        if (!smethod_13(item4.CAMShapeParam.ClosedShapeOuterLayer, rectangleF_4, lineParameter3, lineParameter4))
                        {
                            foreach (CloseShapeTool closedShapeInnerObject7 in item4.CAMShapeParam.ClosedShapeInnerObjects)
                            {
                                if (smethod_13(closedShapeInnerObject7, rectangleF_4, lineParameter3, lineParameter4))
                                {
                                    return true;
                                }
                            }
                            if (!item4.CAMShapeParam.ClosedShapeOuterLayer.BoundingBox.IntersectsWith(rectangleF_4))
                            {
                                continue;
                            }
                            if (!ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(item4.CAMShapeParam.ClosedShapeOuterLayer, lineParameter3, lineParameter4, rectangleF_4))
                            {
                                foreach (CloseShapeTool closedShapeInnerObject8 in item4.CAMShapeParam.ClosedShapeInnerObjects)
                                {
                                    if (ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(closedShapeInnerObject8, lineParameter3, lineParameter4, rectangleF_4))
                                    {
                                        return true;
                                    }
                                }
                                continue;
                            }
                            return true;
                        }
                        return true;
                    }
                }
                IEnumerable<CAMShapeTool> source = ienumerable_0.Where((CAMShapeTool camshapeTool_0) => camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.IsPointInsideExtended(leadPoint_0.CamShape.CenterOfGravityPoint));
                if (source.Count() > 0)
                {
                    foreach (CAMShapeTool item5 in source.OrderBy((CAMShapeTool camshapeTool_0) => camshapeTool_0.Area()))
                    {
                        if (item5.CAMShapeParam.ClosedShapeInnerObjects.Count <= 0)
                        {
                            continue;
                        }
                        List<CloseShapeTool> list = item5.CAMShapeParam.ClosedShapeInnerObjects.Where((CloseShapeTool closeShapeTool2) => closeShapeTool2.IsPointInsideExtended(leadPoint_0.CamShape.CenterOfGravityPoint)).ToList();
                        if (list.Count <= 0)
                        {
                            continue;
                        }
                        CloseShapeTool closeShapeTool_ = list[0];
                        if (isLeadInAsArcSelected && isLeadOutAsArcSelected)
                        {
                            double radius5 = PointHelper.Distance(leadPoint_0.LeadInArcCenterPoint, leadPoint_0.LeadInPoint);
                            CurveParameter ishapeParameter_ = new(leadPoint_0.LeadInArcCenterPoint, radius5, leadPoint_0.LeadInPoint, leadPoint_0.LiloPointOnShape, CommonEnums.eArc3PDirection.kCCW);
                            double radius6 = PointHelper.Distance(leadPoint_0.LeadOutArcCenterPoint, leadPoint_0.LeadOutPoint);
                            CurveParameter ishapeParameter_2 = new(leadPoint_0.LeadOutArcCenterPoint, radius6, leadPoint_0.LiloPointOnShape, leadPoint_0.LeadOutPoint, CommonEnums.eArc3PDirection.kCCW);
                            if (ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(closeShapeTool_, ishapeParameter_, ishapeParameter_2))
                            {
                                return true;
                            }
                        }
                        else if (isLeadInAsArcSelected && !isLeadOutAsArcSelected)
                        {
                            double radius7 = PointHelper.Distance(leadPoint_0.LeadInArcCenterPoint, leadPoint_0.LeadInPoint);
                            CurveParameter ishapeParameter_3 = new(leadPoint_0.LeadInArcCenterPoint, radius7, leadPoint_0.LeadInPoint, leadPoint_0.LiloPointOnShape, CommonEnums.eArc3PDirection.kCCW);
                            LineParameter ishapeParameter_4 = new(leadPoint_0.LiloPointOnShape, leadPoint_0.LeadOutPoint);
                            if (ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(closeShapeTool_, ishapeParameter_3, ishapeParameter_4))
                            {
                                return true;
                            }
                        }
                        else if (!isLeadInAsArcSelected && isLeadOutAsArcSelected)
                        {
                            LineParameter ishapeParameter_5 = new(leadPoint_0.LeadInPoint, leadPoint_0.LiloPointOnShape);
                            double radius8 = PointHelper.Distance(leadPoint_0.LeadOutArcCenterPoint, leadPoint_0.LeadOutPoint);
                            CurveParameter ishapeParameter_6 = new(leadPoint_0.LeadOutArcCenterPoint, radius8, leadPoint_0.LiloPointOnShape, leadPoint_0.LeadOutPoint, CommonEnums.eArc3PDirection.kCCW);
                            if (ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(closeShapeTool_, ishapeParameter_5, ishapeParameter_6))
                            {
                                return true;
                            }
                        }
                        else
                        {
                            LineParameter ishapeParameter_7 = new(leadPoint_0.LeadInPoint, leadPoint_0.LiloPointOnShape);
                            LineParameter ishapeParameter_8 = new(leadPoint_0.LiloPointOnShape, leadPoint_0.LeadOutPoint);
                            if (ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(closeShapeTool_, ishapeParameter_7, ishapeParameter_8))
                            {
                                return true;
                            }
                        }
                    }
                }
                return false;
            }
            if (leadPoint_0 is BevelLeadPoint)
            {
                UnitPoint unitPoint = leadPoint_0.IsLiloPointOnShapeDifferent ? leadPoint_0.LiPointOnShape : leadPoint_0.LiloPointOnShape;
                UnitPoint unitPoint2 = leadPoint_0.IsLiloPointOnShapeDifferent ? leadPoint_0.LoPointOnShape : leadPoint_0.LiloPointOnShape;
                if (isLeadInAsArcSelected && isLeadOutAsArcSelected)
                {
                    double radius9 = PointHelper.Distance(leadPoint_0.LeadInArcCenterPoint, leadPoint_0.LeadInPoint);
                    CurveParameter curveParameter5 = new(leadPoint_0.LeadInArcCenterPoint, radius9, leadPoint_0.LeadInPoint, unitPoint, CommonEnums.eArc3PDirection.kCCW);
                    double radius10 = PointHelper.Distance(leadPoint_0.LeadOutArcCenterPoint, leadPoint_0.LeadOutPoint);
                    CurveParameter curveParameter6 = new(leadPoint_0.LeadOutArcCenterPoint, radius10, unitPoint2, leadPoint_0.LeadOutPoint, CommonEnums.eArc3PDirection.kCCW);
                    IDrawObject idrawObject_9 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter5);
                    IDrawObject idrawObject_10 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter6);
                    RectangleF rectangleF_5 = smethod_3(idrawObject_9, idrawObject_10);
                    foreach (CAMShapeTool item6 in ienumerable_0)
                    {
                        if (!smethod_10(item6.CAMShapeParam.ClosedShapeOuterLayer, rectangleF_5, curveParameter5, curveParameter6))
                        {
                            foreach (CloseShapeTool closedShapeInnerObject9 in item6.CAMShapeParam.ClosedShapeInnerObjects)
                            {
                                if (smethod_10(closedShapeInnerObject9, rectangleF_5, curveParameter5, curveParameter6))
                                {
                                    return true;
                                }
                            }
                            if (!item6.CAMShapeParam.ClosedShapeOuterLayer.BoundingBox.IntersectsWith(rectangleF_5))
                            {
                                continue;
                            }
                            if (!ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(item6.CAMShapeParam.ClosedShapeOuterLayer, curveParameter5, curveParameter6, rectangleF_5))
                            {
                                foreach (CloseShapeTool closedShapeInnerObject10 in item6.CAMShapeParam.ClosedShapeInnerObjects)
                                {
                                    if (ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(closedShapeInnerObject10, curveParameter5, curveParameter6, rectangleF_5))
                                    {
                                        return true;
                                    }
                                }
                                continue;
                            }
                            return true;
                        }
                        return true;
                    }
                }
                else if (isLeadInAsArcSelected && !isLeadOutAsArcSelected)
                {
                    double radius11 = PointHelper.Distance(leadPoint_0.LeadInArcCenterPoint, leadPoint_0.LeadInPoint);
                    CurveParameter curveParameter7 = new(leadPoint_0.LeadInArcCenterPoint, radius11, leadPoint_0.LeadInPoint, unitPoint, CommonEnums.eArc3PDirection.kCCW);
                    LineParameter lineParameter5 = new(unitPoint2, leadPoint_0.LeadOutPoint);
                    IDrawObject idrawObject_11 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter7);
                    IDrawObject idrawObject_12 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter5);
                    RectangleF rectangleF_6 = smethod_3(idrawObject_11, idrawObject_12);
                    foreach (CAMShapeTool item7 in ienumerable_0)
                    {
                        if (!smethod_11(item7.CAMShapeParam.ClosedShapeOuterLayer, rectangleF_6, curveParameter7, lineParameter5))
                        {
                            foreach (CloseShapeTool closedShapeInnerObject11 in item7.CAMShapeParam.ClosedShapeInnerObjects)
                            {
                                if (smethod_11(closedShapeInnerObject11, rectangleF_6, curveParameter7, lineParameter5))
                                {
                                    return true;
                                }
                            }
                            if (!item7.CAMShapeParam.ClosedShapeOuterLayer.BoundingBox.IntersectsWith(rectangleF_6))
                            {
                                continue;
                            }
                            if (!ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(item7.CAMShapeParam.ClosedShapeOuterLayer, curveParameter7, lineParameter5, rectangleF_6))
                            {
                                foreach (CloseShapeTool closedShapeInnerObject12 in item7.CAMShapeParam.ClosedShapeInnerObjects)
                                {
                                    if (ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(closedShapeInnerObject12, curveParameter7, lineParameter5, rectangleF_6))
                                    {
                                        return true;
                                    }
                                }
                                continue;
                            }
                            return true;
                        }
                        return true;
                    }
                }
                else if (!isLeadInAsArcSelected && isLeadOutAsArcSelected)
                {
                    LineParameter lineParameter6 = new(leadPoint_0.LeadInPoint, unitPoint);
                    double radius12 = PointHelper.Distance(leadPoint_0.LeadOutArcCenterPoint, leadPoint_0.LeadOutPoint);
                    CurveParameter curveParameter8 = new(leadPoint_0.LeadOutArcCenterPoint, radius12, unitPoint2, leadPoint_0.LeadOutPoint, CommonEnums.eArc3PDirection.kCCW);
                    IDrawObject idrawObject_13 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter6);
                    IDrawObject idrawObject_14 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter8);
                    RectangleF rectangleF_7 = smethod_3(idrawObject_13, idrawObject_14);
                    foreach (CAMShapeTool item8 in ienumerable_0)
                    {
                        if (!smethod_12(item8.CAMShapeParam.ClosedShapeOuterLayer, rectangleF_7, lineParameter6, curveParameter8))
                        {
                            foreach (CloseShapeTool closedShapeInnerObject13 in item8.CAMShapeParam.ClosedShapeInnerObjects)
                            {
                                if (smethod_12(closedShapeInnerObject13, rectangleF_7, lineParameter6, curveParameter8))
                                {
                                    return true;
                                }
                            }
                            if (!item8.CAMShapeParam.ClosedShapeOuterLayer.BoundingBox.IntersectsWith(rectangleF_7))
                            {
                                continue;
                            }
                            if (!ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(item8.CAMShapeParam.ClosedShapeOuterLayer, lineParameter6, curveParameter8, rectangleF_7))
                            {
                                foreach (CloseShapeTool closedShapeInnerObject14 in item8.CAMShapeParam.ClosedShapeInnerObjects)
                                {
                                    if (ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(closedShapeInnerObject14, lineParameter6, curveParameter8, rectangleF_7))
                                    {
                                        return true;
                                    }
                                }
                                continue;
                            }
                            return true;
                        }
                        return true;
                    }
                }
                else
                {
                    LineParameter lineParameter7 = new(leadPoint_0.LeadInPoint, unitPoint);
                    LineParameter lineParameter8 = new(unitPoint2, leadPoint_0.LeadOutPoint);
                    IDrawObject idrawObject_15 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter7);
                    IDrawObject idrawObject_16 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter8);
                    RectangleF rectangleF_8 = smethod_3(idrawObject_15, idrawObject_16);
                    foreach (CAMShapeTool item9 in ienumerable_0)
                    {
                        if (!smethod_13(item9.CAMShapeParam.ClosedShapeOuterLayer, rectangleF_8, lineParameter7, lineParameter8))
                        {
                            foreach (CloseShapeTool closedShapeInnerObject15 in item9.CAMShapeParam.ClosedShapeInnerObjects)
                            {
                                if (smethod_13(closedShapeInnerObject15, rectangleF_8, lineParameter7, lineParameter8))
                                {
                                    return true;
                                }
                            }
                            if (!item9.CAMShapeParam.ClosedShapeOuterLayer.BoundingBox.IntersectsWith(rectangleF_8))
                            {
                                continue;
                            }
                            if (!ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(item9.CAMShapeParam.ClosedShapeOuterLayer, lineParameter7, lineParameter8, rectangleF_8))
                            {
                                foreach (CloseShapeTool closedShapeInnerObject16 in item9.CAMShapeParam.ClosedShapeInnerObjects)
                                {
                                    if (ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(closedShapeInnerObject16, lineParameter7, lineParameter8, rectangleF_8))
                                    {
                                        return true;
                                    }
                                }
                                continue;
                            }
                            return true;
                        }
                        return true;
                    }
                }
                IEnumerable<CAMShapeTool> source2 = ienumerable_0.Where((CAMShapeTool camshapeTool_0) => camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.IsPointInsideExtended(leadPoint_0.CamShape.CenterOfGravityPoint));
                if (source2.Count() > 0)
                {
                    foreach (CAMShapeTool item10 in source2.OrderBy((CAMShapeTool camshapeTool_0) => camshapeTool_0.Area()))
                    {
                        if (item10.CAMShapeParam.ClosedShapeInnerObjects.Count <= 0)
                        {
                            continue;
                        }
                        List<CloseShapeTool> list2 = item10.CAMShapeParam.ClosedShapeInnerObjects.Where((CloseShapeTool closeShapeTool2) => closeShapeTool2.IsPointInsideExtended(leadPoint_0.CamShape.CenterOfGravityPoint)).ToList();
                        if (list2.Count <= 0)
                        {
                            continue;
                        }
                        CloseShapeTool closeShapeTool_2 = list2[0];
                        if (isLeadInAsArcSelected && isLeadOutAsArcSelected)
                        {
                            double radius13 = PointHelper.Distance(leadPoint_0.LeadInArcCenterPoint, leadPoint_0.LeadInPoint);
                            CurveParameter ishapeParameter_9 = new(leadPoint_0.LeadInArcCenterPoint, radius13, leadPoint_0.LeadInPoint, unitPoint, CommonEnums.eArc3PDirection.kCCW);
                            double radius14 = PointHelper.Distance(leadPoint_0.LeadOutArcCenterPoint, leadPoint_0.LeadOutPoint);
                            CurveParameter ishapeParameter_10 = new(leadPoint_0.LeadOutArcCenterPoint, radius14, unitPoint2, leadPoint_0.LeadOutPoint, CommonEnums.eArc3PDirection.kCCW);
                            if (ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(closeShapeTool_2, ishapeParameter_9, ishapeParameter_10))
                            {
                                return true;
                            }
                        }
                        else if (isLeadInAsArcSelected && !isLeadOutAsArcSelected)
                        {
                            double radius15 = PointHelper.Distance(leadPoint_0.LeadInArcCenterPoint, leadPoint_0.LeadInPoint);
                            CurveParameter ishapeParameter_11 = new(leadPoint_0.LeadInArcCenterPoint, radius15, leadPoint_0.LeadInPoint, unitPoint, CommonEnums.eArc3PDirection.kCCW);
                            LineParameter ishapeParameter_12 = new(unitPoint2, leadPoint_0.LeadOutPoint);
                            if (ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(closeShapeTool_2, ishapeParameter_11, ishapeParameter_12))
                            {
                                return true;
                            }
                        }
                        else if (!isLeadInAsArcSelected && isLeadOutAsArcSelected)
                        {
                            LineParameter ishapeParameter_13 = new(leadPoint_0.LeadInPoint, unitPoint);
                            double radius16 = PointHelper.Distance(leadPoint_0.LeadOutArcCenterPoint, leadPoint_0.LeadOutPoint);
                            CurveParameter ishapeParameter_14 = new(leadPoint_0.LeadOutArcCenterPoint, radius16, unitPoint2, leadPoint_0.LeadOutPoint, CommonEnums.eArc3PDirection.kCCW);
                            if (ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(closeShapeTool_2, ishapeParameter_13, ishapeParameter_14))
                            {
                                return true;
                            }
                        }
                        else
                        {
                            LineParameter ishapeParameter_15 = new(leadPoint_0.LeadInPoint, unitPoint);
                            LineParameter ishapeParameter_16 = new(unitPoint2, leadPoint_0.LeadOutPoint);
                            if (ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(closeShapeTool_2, ishapeParameter_15, ishapeParameter_16))
                            {
                                return true;
                            }
                        }
                    }
                }
                return false;
            }
            if (leadPoint_0 is CutEdgeNotCutEdgeLeadPoint)
            {
                UnitPoint unitPoint3 = leadPoint_0.IsLiloPointOnShapeDifferent ? leadPoint_0.LiPointOnShape : leadPoint_0.LiloPointOnShape;
                UnitPoint unitPoint4 = leadPoint_0.IsLiloPointOnShapeDifferent ? leadPoint_0.LoPointOnShape : leadPoint_0.LiloPointOnShape;
                if (isLeadInAsArcSelected && isLeadOutAsArcSelected)
                {
                    double radius17 = PointHelper.Distance(leadPoint_0.LeadInArcCenterPoint, leadPoint_0.LeadInPoint);
                    CurveParameter curveParameter9 = new(leadPoint_0.LeadInArcCenterPoint, radius17, leadPoint_0.LeadInPoint, unitPoint3, CommonEnums.eArc3PDirection.kCCW);
                    double radius18 = PointHelper.Distance(leadPoint_0.LeadOutArcCenterPoint, leadPoint_0.LeadOutPoint);
                    CurveParameter curveParameter10 = new(leadPoint_0.LeadOutArcCenterPoint, radius18, unitPoint4, leadPoint_0.LeadOutPoint, CommonEnums.eArc3PDirection.kCCW);
                    IDrawObject idrawObject_17 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter9);
                    IDrawObject idrawObject_18 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter10);
                    RectangleF rectangleF_9 = smethod_3(idrawObject_17, idrawObject_18);
                    foreach (CAMShapeTool item11 in ienumerable_0)
                    {
                        if (!smethod_10(item11.CAMShapeParam.ClosedShapeOuterLayer, rectangleF_9, curveParameter9, curveParameter10))
                        {
                            foreach (CloseShapeTool closedShapeInnerObject17 in item11.CAMShapeParam.ClosedShapeInnerObjects)
                            {
                                if (smethod_10(closedShapeInnerObject17, rectangleF_9, curveParameter9, curveParameter10))
                                {
                                    return true;
                                }
                            }
                            if (!item11.CAMShapeParam.ClosedShapeOuterLayer.BoundingBox.IntersectsWith(rectangleF_9))
                            {
                                continue;
                            }
                            if (!ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(item11.CAMShapeParam.ClosedShapeOuterLayer, curveParameter9, curveParameter10, rectangleF_9))
                            {
                                foreach (CloseShapeTool closedShapeInnerObject18 in item11.CAMShapeParam.ClosedShapeInnerObjects)
                                {
                                    if (ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(closedShapeInnerObject18, curveParameter9, curveParameter10, rectangleF_9))
                                    {
                                        return true;
                                    }
                                }
                                continue;
                            }
                            return true;
                        }
                        return true;
                    }
                }
                else if (isLeadInAsArcSelected && !isLeadOutAsArcSelected)
                {
                    double radius19 = PointHelper.Distance(leadPoint_0.LeadInArcCenterPoint, leadPoint_0.LeadInPoint);
                    CurveParameter curveParameter11 = new(leadPoint_0.LeadInArcCenterPoint, radius19, leadPoint_0.LeadInPoint, unitPoint3, CommonEnums.eArc3PDirection.kCCW);
                    LineParameter lineParameter9 = new(unitPoint4, leadPoint_0.LeadOutPoint);
                    IDrawObject idrawObject_19 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter11);
                    IDrawObject idrawObject_20 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter9);
                    RectangleF rectangleF_10 = smethod_3(idrawObject_19, idrawObject_20);
                    foreach (CAMShapeTool item12 in ienumerable_0)
                    {
                        if (!smethod_11(item12.CAMShapeParam.ClosedShapeOuterLayer, rectangleF_10, curveParameter11, lineParameter9))
                        {
                            foreach (CloseShapeTool closedShapeInnerObject19 in item12.CAMShapeParam.ClosedShapeInnerObjects)
                            {
                                if (smethod_11(closedShapeInnerObject19, rectangleF_10, curveParameter11, lineParameter9))
                                {
                                    return true;
                                }
                            }
                            if (!item12.CAMShapeParam.ClosedShapeOuterLayer.BoundingBox.IntersectsWith(rectangleF_10))
                            {
                                continue;
                            }
                            if (!ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(item12.CAMShapeParam.ClosedShapeOuterLayer, curveParameter11, lineParameter9, rectangleF_10))
                            {
                                foreach (CloseShapeTool closedShapeInnerObject20 in item12.CAMShapeParam.ClosedShapeInnerObjects)
                                {
                                    if (ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(closedShapeInnerObject20, curveParameter11, lineParameter9, rectangleF_10))
                                    {
                                        return true;
                                    }
                                }
                                continue;
                            }
                            return true;
                        }
                        return true;
                    }
                }
                else if (!isLeadInAsArcSelected && isLeadOutAsArcSelected)
                {
                    LineParameter lineParameter10 = new(leadPoint_0.LeadInPoint, unitPoint3);
                    double radius20 = PointHelper.Distance(leadPoint_0.LeadOutArcCenterPoint, leadPoint_0.LeadOutPoint);
                    CurveParameter curveParameter12 = new(leadPoint_0.LeadOutArcCenterPoint, radius20, unitPoint4, leadPoint_0.LeadOutPoint, CommonEnums.eArc3PDirection.kCCW);
                    IDrawObject idrawObject_21 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter10);
                    IDrawObject idrawObject_22 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter12);
                    RectangleF rectangleF_11 = smethod_3(idrawObject_21, idrawObject_22);
                    foreach (CAMShapeTool item13 in ienumerable_0)
                    {
                        if (!smethod_12(item13.CAMShapeParam.ClosedShapeOuterLayer, rectangleF_11, lineParameter10, curveParameter12))
                        {
                            foreach (CloseShapeTool closedShapeInnerObject21 in item13.CAMShapeParam.ClosedShapeInnerObjects)
                            {
                                if (smethod_12(closedShapeInnerObject21, rectangleF_11, lineParameter10, curveParameter12))
                                {
                                    return true;
                                }
                            }
                            if (!item13.CAMShapeParam.ClosedShapeOuterLayer.BoundingBox.IntersectsWith(rectangleF_11))
                            {
                                continue;
                            }
                            if (!ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(item13.CAMShapeParam.ClosedShapeOuterLayer, lineParameter10, curveParameter12, rectangleF_11))
                            {
                                foreach (CloseShapeTool closedShapeInnerObject22 in item13.CAMShapeParam.ClosedShapeInnerObjects)
                                {
                                    if (ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(closedShapeInnerObject22, lineParameter10, curveParameter12, rectangleF_11))
                                    {
                                        return true;
                                    }
                                }
                                continue;
                            }
                            return true;
                        }
                        return true;
                    }
                }
                else
                {
                    LineParameter lineParameter11 = new(leadPoint_0.LeadInPoint, unitPoint3);
                    LineParameter lineParameter12 = new(unitPoint4, leadPoint_0.LeadOutPoint);
                    IDrawObject idrawObject_23 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter11);
                    IDrawObject idrawObject_24 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter12);
                    RectangleF rectangleF_12 = smethod_3(idrawObject_23, idrawObject_24);
                    foreach (CAMShapeTool item14 in ienumerable_0)
                    {
                        if (!smethod_13(item14.CAMShapeParam.ClosedShapeOuterLayer, rectangleF_12, lineParameter11, lineParameter12))
                        {
                            foreach (CloseShapeTool closedShapeInnerObject23 in item14.CAMShapeParam.ClosedShapeInnerObjects)
                            {
                                if (smethod_13(closedShapeInnerObject23, rectangleF_12, lineParameter11, lineParameter12))
                                {
                                    return true;
                                }
                            }
                            if (!item14.CAMShapeParam.ClosedShapeOuterLayer.BoundingBox.IntersectsWith(rectangleF_12))
                            {
                                continue;
                            }
                            if (!ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(item14.CAMShapeParam.ClosedShapeOuterLayer, lineParameter11, lineParameter12, rectangleF_12))
                            {
                                foreach (CloseShapeTool closedShapeInnerObject24 in item14.CAMShapeParam.ClosedShapeInnerObjects)
                                {
                                    if (ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(closedShapeInnerObject24, lineParameter11, lineParameter12, rectangleF_12))
                                    {
                                        return true;
                                    }
                                }
                                continue;
                            }
                            return true;
                        }
                        return true;
                    }
                }
                IEnumerable<CAMShapeTool> source3 = ienumerable_0.Where((CAMShapeTool camshapeTool_0) => camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.IsPointInsideExtended(leadPoint_0.CamShape.CenterOfGravityPoint));
                if (source3.Count() > 0)
                {
                    foreach (CAMShapeTool item15 in source3.OrderBy((CAMShapeTool camshapeTool_0) => camshapeTool_0.Area()))
                    {
                        if (item15.CAMShapeParam.ClosedShapeInnerObjects.Count <= 0)
                        {
                            continue;
                        }
                        List<CloseShapeTool> list3 = item15.CAMShapeParam.ClosedShapeInnerObjects.Where((CloseShapeTool closeShapeTool2) => closeShapeTool2.IsPointInsideExtended(leadPoint_0.CamShape.CenterOfGravityPoint)).ToList();
                        if (list3.Count <= 0)
                        {
                            continue;
                        }
                        CloseShapeTool closeShapeTool_3 = list3[0];
                        if (isLeadInAsArcSelected && isLeadOutAsArcSelected)
                        {
                            double radius21 = PointHelper.Distance(leadPoint_0.LeadInArcCenterPoint, leadPoint_0.LeadInPoint);
                            CurveParameter ishapeParameter_17 = new(leadPoint_0.LeadInArcCenterPoint, radius21, leadPoint_0.LeadInPoint, unitPoint3, CommonEnums.eArc3PDirection.kCCW);
                            double radius22 = PointHelper.Distance(leadPoint_0.LeadOutArcCenterPoint, leadPoint_0.LeadOutPoint);
                            CurveParameter ishapeParameter_18 = new(leadPoint_0.LeadOutArcCenterPoint, radius22, unitPoint4, leadPoint_0.LeadOutPoint, CommonEnums.eArc3PDirection.kCCW);
                            if (ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(closeShapeTool_3, ishapeParameter_17, ishapeParameter_18))
                            {
                                return true;
                            }
                        }
                        else if (isLeadInAsArcSelected && !isLeadOutAsArcSelected)
                        {
                            double radius23 = PointHelper.Distance(leadPoint_0.LeadInArcCenterPoint, leadPoint_0.LeadInPoint);
                            CurveParameter ishapeParameter_19 = new(leadPoint_0.LeadInArcCenterPoint, radius23, leadPoint_0.LeadInPoint, unitPoint3, CommonEnums.eArc3PDirection.kCCW);
                            LineParameter ishapeParameter_20 = new(unitPoint4, leadPoint_0.LeadOutPoint);
                            if (ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(closeShapeTool_3, ishapeParameter_19, ishapeParameter_20))
                            {
                                return true;
                            }
                        }
                        else if (!isLeadInAsArcSelected && isLeadOutAsArcSelected)
                        {
                            LineParameter ishapeParameter_21 = new(leadPoint_0.LeadInPoint, unitPoint3);
                            double radius24 = PointHelper.Distance(leadPoint_0.LeadOutArcCenterPoint, leadPoint_0.LeadOutPoint);
                            CurveParameter ishapeParameter_22 = new(leadPoint_0.LeadOutArcCenterPoint, radius24, unitPoint4, leadPoint_0.LeadOutPoint, CommonEnums.eArc3PDirection.kCCW);
                            if (ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(closeShapeTool_3, ishapeParameter_21, ishapeParameter_22))
                            {
                                return true;
                            }
                        }
                        else
                        {
                            LineParameter ishapeParameter_23 = new(leadPoint_0.LeadInPoint, unitPoint3);
                            LineParameter ishapeParameter_24 = new(unitPoint4, leadPoint_0.LeadOutPoint);
                            if (ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(closeShapeTool_3, ishapeParameter_23, ishapeParameter_24))
                            {
                                return true;
                            }
                        }
                    }
                }
                return false;
            }
            if (leadPoint_0 is LastCutEdgeLeadPoint)
            {
                _ = (leadPoint_0.OriginalDrawObject as CloseShapeTool).IsOuterShape;
                UnitPoint unitPoint5 = leadPoint_0.IsLiloPointOnShapeDifferent ? leadPoint_0.LiPointOnShape : leadPoint_0.LiloPointOnShape;
                UnitPoint unitPoint6 = leadPoint_0.IsLiloPointOnShapeDifferent ? leadPoint_0.LoPointOnShape : leadPoint_0.LiloPointOnShape;
                if (isLeadInAsArcSelected && isLeadOutAsArcSelected)
                {
                    double radius25 = PointHelper.Distance(leadPoint_0.LeadInArcCenterPoint, leadPoint_0.LeadInPoint);
                    CurveParameter curveParameter13 = new(leadPoint_0.LeadInArcCenterPoint, radius25, leadPoint_0.LeadInPoint, unitPoint5, CommonEnums.eArc3PDirection.kCCW);
                    double radius26 = PointHelper.Distance(leadPoint_0.LeadOutArcCenterPoint, leadPoint_0.LeadOutPoint);
                    CurveParameter curveParameter14 = new(leadPoint_0.LeadOutArcCenterPoint, radius26, unitPoint6, leadPoint_0.LeadOutPoint, CommonEnums.eArc3PDirection.kCCW);
                    IDrawObject idrawObject_25 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter13);
                    IDrawObject idrawObject_26 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter14);
                    RectangleF rectangleF_13 = smethod_3(idrawObject_25, idrawObject_26);
                    foreach (CAMShapeTool item16 in ienumerable_0)
                    {
                        if (!smethod_10(item16.CAMShapeParam.ClosedShapeOuterLayer, rectangleF_13, curveParameter13, curveParameter14))
                        {
                            foreach (CloseShapeTool closedShapeInnerObject25 in item16.CAMShapeParam.ClosedShapeInnerObjects)
                            {
                                if (smethod_10(closedShapeInnerObject25, rectangleF_13, curveParameter13, curveParameter14))
                                {
                                    return true;
                                }
                            }
                            if (!item16.CAMShapeParam.ClosedShapeOuterLayer.BoundingBox.IntersectsWith(rectangleF_13))
                            {
                                continue;
                            }
                            if (!ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(item16.CAMShapeParam.ClosedShapeOuterLayer, curveParameter13, curveParameter14, rectangleF_13))
                            {
                                foreach (CloseShapeTool closedShapeInnerObject26 in item16.CAMShapeParam.ClosedShapeInnerObjects)
                                {
                                    if (ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(closedShapeInnerObject26, curveParameter13, curveParameter14, rectangleF_13))
                                    {
                                        return true;
                                    }
                                }
                                continue;
                            }
                            return true;
                        }
                        return true;
                    }
                }
                else if (isLeadInAsArcSelected && !isLeadOutAsArcSelected)
                {
                    double radius27 = PointHelper.Distance(leadPoint_0.LeadInArcCenterPoint, leadPoint_0.LeadInPoint);
                    CurveParameter curveParameter15 = new(leadPoint_0.LeadInArcCenterPoint, radius27, leadPoint_0.LeadInPoint, unitPoint5, CommonEnums.eArc3PDirection.kCCW);
                    LineParameter lineParameter13 = new(unitPoint6, leadPoint_0.LeadOutPoint);
                    IDrawObject idrawObject_27 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter15);
                    IDrawObject idrawObject_28 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter13);
                    RectangleF rectangleF_14 = smethod_3(idrawObject_27, idrawObject_28);
                    foreach (CAMShapeTool item17 in ienumerable_0)
                    {
                        if (!smethod_11(item17.CAMShapeParam.ClosedShapeOuterLayer, rectangleF_14, curveParameter15, lineParameter13))
                        {
                            foreach (CloseShapeTool closedShapeInnerObject27 in item17.CAMShapeParam.ClosedShapeInnerObjects)
                            {
                                if (smethod_11(closedShapeInnerObject27, rectangleF_14, curveParameter15, lineParameter13))
                                {
                                    return true;
                                }
                            }
                            if (!item17.CAMShapeParam.ClosedShapeOuterLayer.BoundingBox.IntersectsWith(rectangleF_14))
                            {
                                continue;
                            }
                            if (!ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(item17.CAMShapeParam.ClosedShapeOuterLayer, curveParameter15, lineParameter13, rectangleF_14))
                            {
                                foreach (CloseShapeTool closedShapeInnerObject28 in item17.CAMShapeParam.ClosedShapeInnerObjects)
                                {
                                    if (ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(closedShapeInnerObject28, curveParameter15, lineParameter13, rectangleF_14))
                                    {
                                        return true;
                                    }
                                }
                                continue;
                            }
                            return true;
                        }
                        return true;
                    }
                }
                else if (!isLeadInAsArcSelected && isLeadOutAsArcSelected)
                {
                    LineParameter lineParameter14 = new(leadPoint_0.LeadInPoint, unitPoint5);
                    double radius28 = PointHelper.Distance(leadPoint_0.LeadOutArcCenterPoint, leadPoint_0.LeadOutPoint);
                    CurveParameter curveParameter16 = new(leadPoint_0.LeadOutArcCenterPoint, radius28, unitPoint6, leadPoint_0.LeadOutPoint, CommonEnums.eArc3PDirection.kCCW);
                    IDrawObject idrawObject_29 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter14);
                    IDrawObject idrawObject_30 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter16);
                    RectangleF rectangleF_15 = smethod_3(idrawObject_29, idrawObject_30);
                    foreach (CAMShapeTool item18 in ienumerable_0)
                    {
                        if (!smethod_12(item18.CAMShapeParam.ClosedShapeOuterLayer, rectangleF_15, lineParameter14, curveParameter16))
                        {
                            foreach (CloseShapeTool closedShapeInnerObject29 in item18.CAMShapeParam.ClosedShapeInnerObjects)
                            {
                                if (smethod_12(closedShapeInnerObject29, rectangleF_15, lineParameter14, curveParameter16))
                                {
                                    return true;
                                }
                            }
                            if (!item18.CAMShapeParam.ClosedShapeOuterLayer.BoundingBox.IntersectsWith(rectangleF_15))
                            {
                                continue;
                            }
                            if (!ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(item18.CAMShapeParam.ClosedShapeOuterLayer, lineParameter14, curveParameter16, rectangleF_15))
                            {
                                foreach (CloseShapeTool closedShapeInnerObject30 in item18.CAMShapeParam.ClosedShapeInnerObjects)
                                {
                                    if (ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(closedShapeInnerObject30, lineParameter14, curveParameter16, rectangleF_15))
                                    {
                                        return true;
                                    }
                                }
                                continue;
                            }
                            return true;
                        }
                        return true;
                    }
                }
                else
                {
                    LineParameter lineParameter15 = new(leadPoint_0.LeadInPoint, unitPoint5);
                    LineParameter lineParameter16 = new(unitPoint6, leadPoint_0.LeadOutPoint);
                    IDrawObject idrawObject_31 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter15);
                    IDrawObject idrawObject_32 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter16);
                    RectangleF rectangleF_16 = smethod_3(idrawObject_31, idrawObject_32);
                    foreach (CAMShapeTool item19 in ienumerable_0)
                    {
                        if (!smethod_13(item19.CAMShapeParam.ClosedShapeOuterLayer, rectangleF_16, lineParameter15, lineParameter16))
                        {
                            foreach (CloseShapeTool closedShapeInnerObject31 in item19.CAMShapeParam.ClosedShapeInnerObjects)
                            {
                                if (smethod_13(closedShapeInnerObject31, rectangleF_16, lineParameter15, lineParameter16))
                                {
                                    return true;
                                }
                            }
                            if (!item19.CAMShapeParam.ClosedShapeOuterLayer.BoundingBox.IntersectsWith(rectangleF_16))
                            {
                                continue;
                            }
                            if (!ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(item19.CAMShapeParam.ClosedShapeOuterLayer, lineParameter15, lineParameter16, rectangleF_16))
                            {
                                foreach (CloseShapeTool closedShapeInnerObject32 in item19.CAMShapeParam.ClosedShapeInnerObjects)
                                {
                                    if (ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(closedShapeInnerObject32, lineParameter15, lineParameter16, rectangleF_16))
                                    {
                                        return true;
                                    }
                                }
                                continue;
                            }
                            return true;
                        }
                        return true;
                    }
                }
                IEnumerable<CAMShapeTool> source4 = ienumerable_0.Where((CAMShapeTool camshapeTool_0) => camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.IsPointInsideExtended(leadPoint_0.CamShape.CenterOfGravityPoint));
                if (source4.Count() > 0)
                {
                    foreach (CAMShapeTool item20 in source4.OrderBy((CAMShapeTool camshapeTool_0) => camshapeTool_0.Area()))
                    {
                        if (item20.CAMShapeParam.ClosedShapeInnerObjects.Count <= 0)
                        {
                            continue;
                        }
                        List<CloseShapeTool> list4 = item20.CAMShapeParam.ClosedShapeInnerObjects.Where((CloseShapeTool closeShapeTool2) => closeShapeTool2.IsPointInsideExtended(leadPoint_0.CamShape.CenterOfGravityPoint)).ToList();
                        if (list4.Count <= 0)
                        {
                            continue;
                        }
                        CloseShapeTool closeShapeTool_4 = list4[0];
                        if (isLeadInAsArcSelected && isLeadOutAsArcSelected)
                        {
                            double radius29 = PointHelper.Distance(leadPoint_0.LeadInArcCenterPoint, leadPoint_0.LeadInPoint);
                            CurveParameter ishapeParameter_25 = new(leadPoint_0.LeadInArcCenterPoint, radius29, leadPoint_0.LeadInPoint, unitPoint5, CommonEnums.eArc3PDirection.kCCW);
                            double radius30 = PointHelper.Distance(leadPoint_0.LeadOutArcCenterPoint, leadPoint_0.LeadOutPoint);
                            CurveParameter ishapeParameter_26 = new(leadPoint_0.LeadOutArcCenterPoint, radius30, unitPoint6, leadPoint_0.LeadOutPoint, CommonEnums.eArc3PDirection.kCCW);
                            if (ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(closeShapeTool_4, ishapeParameter_25, ishapeParameter_26))
                            {
                                return true;
                            }
                        }
                        else if (isLeadInAsArcSelected && !isLeadOutAsArcSelected)
                        {
                            double radius31 = PointHelper.Distance(leadPoint_0.LeadInArcCenterPoint, leadPoint_0.LeadInPoint);
                            CurveParameter ishapeParameter_27 = new(leadPoint_0.LeadInArcCenterPoint, radius31, leadPoint_0.LeadInPoint, unitPoint5, CommonEnums.eArc3PDirection.kCCW);
                            LineParameter ishapeParameter_28 = new(unitPoint6, leadPoint_0.LeadOutPoint);
                            if (ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(closeShapeTool_4, ishapeParameter_27, ishapeParameter_28))
                            {
                                return true;
                            }
                        }
                        else if (!isLeadInAsArcSelected && isLeadOutAsArcSelected)
                        {
                            LineParameter ishapeParameter_29 = new(leadPoint_0.LeadInPoint, unitPoint5);
                            double radius32 = PointHelper.Distance(leadPoint_0.LeadOutArcCenterPoint, leadPoint_0.LeadOutPoint);
                            CurveParameter ishapeParameter_30 = new(leadPoint_0.LeadOutArcCenterPoint, radius32, unitPoint6, leadPoint_0.LeadOutPoint, CommonEnums.eArc3PDirection.kCCW);
                            if (ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(closeShapeTool_4, ishapeParameter_29, ishapeParameter_30))
                            {
                                return true;
                            }
                        }
                        else
                        {
                            LineParameter ishapeParameter_31 = new(leadPoint_0.LeadInPoint, unitPoint5);
                            LineParameter ishapeParameter_32 = new(unitPoint6, leadPoint_0.LeadOutPoint);
                            if (ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(closeShapeTool_4, ishapeParameter_31, ishapeParameter_32))
                            {
                                return true;
                            }
                        }
                    }
                }
                return false;
            }
            if (leadPoint_0 is AutoOrderedCommonCutLeadPoint)
            {
                bool isOuterLead = leadPoint_0.IsOuterLead;
                UnitPoint unitPoint7 = leadPoint_0.IsLiloPointOnShapeDifferent ? leadPoint_0.LiPointOnShape : leadPoint_0.LiloPointOnShape;
                UnitPoint unitPoint8 = leadPoint_0.IsLiloPointOnShapeDifferent ? leadPoint_0.LoPointOnShape : leadPoint_0.LiloPointOnShape;
                if (isOuterLead)
                {
                    if (isLeadInAsArcSelected && isLeadOutAsArcSelected)
                    {
                        double radius33 = PointHelper.Distance(leadPoint_0.LeadInArcCenterPoint, leadPoint_0.LeadInPoint);
                        CurveParameter curveParameter17 = new(leadPoint_0.LeadInArcCenterPoint, radius33, leadPoint_0.LeadInPoint, unitPoint7, CommonEnums.eArc3PDirection.kCCW);
                        double radius34 = PointHelper.Distance(leadPoint_0.LeadOutArcCenterPoint, leadPoint_0.LeadOutPoint);
                        CurveParameter curveParameter18 = new(leadPoint_0.LeadOutArcCenterPoint, radius34, unitPoint8, leadPoint_0.LeadOutPoint, CommonEnums.eArc3PDirection.kCCW);
                        IDrawObject idrawObject_33 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter17);
                        IDrawObject idrawObject_34 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter18);
                        RectangleF rectangleF_17 = smethod_3(idrawObject_33, idrawObject_34);
                        foreach (CAMShapeTool item21 in ienumerable_0)
                        {
                            if (!smethod_10(item21.CAMShapeParam.ClosedShapeOuterLayer, rectangleF_17, curveParameter17, curveParameter18))
                            {
                                foreach (CloseShapeTool closedShapeInnerObject33 in item21.CAMShapeParam.ClosedShapeInnerObjects)
                                {
                                    if (smethod_10(closedShapeInnerObject33, rectangleF_17, curveParameter17, curveParameter18))
                                    {
                                        return true;
                                    }
                                }
                                if (!item21.CAMShapeParam.ClosedShapeOuterLayer.BoundingBox.IntersectsWith(rectangleF_17))
                                {
                                    continue;
                                }
                                if (!ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(item21.CAMShapeParam.ClosedShapeOuterLayer, curveParameter17, curveParameter18, rectangleF_17))
                                {
                                    foreach (CloseShapeTool closedShapeInnerObject34 in item21.CAMShapeParam.ClosedShapeInnerObjects)
                                    {
                                        if (ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(closedShapeInnerObject34, curveParameter17, curveParameter18, rectangleF_17))
                                        {
                                            return true;
                                        }
                                    }
                                    continue;
                                }
                                return true;
                            }
                            return true;
                        }
                    }
                    else if (isLeadInAsArcSelected && !isLeadOutAsArcSelected)
                    {
                        double radius35 = PointHelper.Distance(leadPoint_0.LeadInArcCenterPoint, leadPoint_0.LeadInPoint);
                        CurveParameter curveParameter19 = new(leadPoint_0.LeadInArcCenterPoint, radius35, leadPoint_0.LeadInPoint, unitPoint7, CommonEnums.eArc3PDirection.kCCW);
                        LineParameter lineParameter17 = new(unitPoint8, leadPoint_0.LeadOutPoint);
                        IDrawObject idrawObject_35 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter19);
                        IDrawObject idrawObject_36 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter17);
                        RectangleF rectangleF_18 = smethod_3(idrawObject_35, idrawObject_36);
                        foreach (CAMShapeTool item22 in ienumerable_0)
                        {
                            if (!smethod_11(item22.CAMShapeParam.ClosedShapeOuterLayer, rectangleF_18, curveParameter19, lineParameter17))
                            {
                                foreach (CloseShapeTool closedShapeInnerObject35 in item22.CAMShapeParam.ClosedShapeInnerObjects)
                                {
                                    if (smethod_11(closedShapeInnerObject35, rectangleF_18, curveParameter19, lineParameter17))
                                    {
                                        return true;
                                    }
                                }
                                if (!item22.CAMShapeParam.ClosedShapeOuterLayer.BoundingBox.IntersectsWith(rectangleF_18))
                                {
                                    continue;
                                }
                                if (!ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(item22.CAMShapeParam.ClosedShapeOuterLayer, curveParameter19, lineParameter17, rectangleF_18))
                                {
                                    foreach (CloseShapeTool closedShapeInnerObject36 in item22.CAMShapeParam.ClosedShapeInnerObjects)
                                    {
                                        if (ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(closedShapeInnerObject36, curveParameter19, lineParameter17, rectangleF_18))
                                        {
                                            return true;
                                        }
                                    }
                                    continue;
                                }
                                return true;
                            }
                            return true;
                        }
                    }
                    else if (!isLeadInAsArcSelected && isLeadOutAsArcSelected)
                    {
                        LineParameter lineParameter18 = new(leadPoint_0.LeadInPoint, unitPoint7);
                        double radius36 = PointHelper.Distance(leadPoint_0.LeadOutArcCenterPoint, leadPoint_0.LeadOutPoint);
                        CurveParameter curveParameter20 = new(leadPoint_0.LeadOutArcCenterPoint, radius36, unitPoint8, leadPoint_0.LeadOutPoint, CommonEnums.eArc3PDirection.kCCW);
                        IDrawObject idrawObject_37 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter18);
                        IDrawObject idrawObject_38 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter20);
                        RectangleF rectangleF_19 = smethod_3(idrawObject_37, idrawObject_38);
                        foreach (CAMShapeTool item23 in ienumerable_0)
                        {
                            if (!smethod_12(item23.CAMShapeParam.ClosedShapeOuterLayer, rectangleF_19, lineParameter18, curveParameter20))
                            {
                                foreach (CloseShapeTool closedShapeInnerObject37 in item23.CAMShapeParam.ClosedShapeInnerObjects)
                                {
                                    if (smethod_12(closedShapeInnerObject37, rectangleF_19, lineParameter18, curveParameter20))
                                    {
                                        return true;
                                    }
                                }
                                if (!item23.CAMShapeParam.ClosedShapeOuterLayer.BoundingBox.IntersectsWith(rectangleF_19))
                                {
                                    continue;
                                }
                                if (!ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(item23.CAMShapeParam.ClosedShapeOuterLayer, lineParameter18, curveParameter20, rectangleF_19))
                                {
                                    foreach (CloseShapeTool closedShapeInnerObject38 in item23.CAMShapeParam.ClosedShapeInnerObjects)
                                    {
                                        if (ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(closedShapeInnerObject38, lineParameter18, curveParameter20, rectangleF_19))
                                        {
                                            return true;
                                        }
                                    }
                                    continue;
                                }
                                return true;
                            }
                            return true;
                        }
                    }
                    else
                    {
                        LineParameter lineParameter19 = new(leadPoint_0.LeadInPoint, unitPoint7);
                        LineParameter lineParameter20 = new(unitPoint8, leadPoint_0.LeadOutPoint);
                        IDrawObject idrawObject_39 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter19);
                        IDrawObject idrawObject_40 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter20);
                        RectangleF rectangleF_20 = smethod_3(idrawObject_39, idrawObject_40);
                        foreach (CAMShapeTool item24 in ienumerable_0)
                        {
                            if (!smethod_13(item24.CAMShapeParam.ClosedShapeOuterLayer, rectangleF_20, lineParameter19, lineParameter20))
                            {
                                foreach (CloseShapeTool closedShapeInnerObject39 in item24.CAMShapeParam.ClosedShapeInnerObjects)
                                {
                                    if (smethod_13(closedShapeInnerObject39, rectangleF_20, lineParameter19, lineParameter20))
                                    {
                                        return true;
                                    }
                                }
                                if (!item24.CAMShapeParam.ClosedShapeOuterLayer.BoundingBox.IntersectsWith(rectangleF_20))
                                {
                                    continue;
                                }
                                if (!ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(item24.CAMShapeParam.ClosedShapeOuterLayer, lineParameter19, lineParameter20, rectangleF_20))
                                {
                                    foreach (CloseShapeTool closedShapeInnerObject40 in item24.CAMShapeParam.ClosedShapeInnerObjects)
                                    {
                                        if (ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(closedShapeInnerObject40, lineParameter19, lineParameter20, rectangleF_20))
                                        {
                                            return true;
                                        }
                                    }
                                    continue;
                                }
                                return true;
                            }
                            return true;
                        }
                    }
                    IEnumerable<CAMShapeTool> source5 = ienumerable_0.Where((CAMShapeTool camshapeTool_0) => camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.IsPointInsideExtended(leadPoint_0.CamShape.CenterOfGravityPoint));
                    if (source5.Count() > 0)
                    {
                        foreach (CAMShapeTool item25 in source5.OrderBy((CAMShapeTool camshapeTool_0) => camshapeTool_0.Area()))
                        {
                            if (item25.CAMShapeParam.ClosedShapeInnerObjects.Count <= 0)
                            {
                                continue;
                            }
                            List<CloseShapeTool> list5 = item25.CAMShapeParam.ClosedShapeInnerObjects.Where((CloseShapeTool closeShapeTool2) => closeShapeTool2.IsPointInsideExtended(leadPoint_0.CamShape.CenterOfGravityPoint)).ToList();
                            if (list5.Count <= 0)
                            {
                                continue;
                            }
                            CloseShapeTool closeShapeTool_5 = list5[0];
                            if (isLeadInAsArcSelected && isLeadOutAsArcSelected)
                            {
                                double radius37 = PointHelper.Distance(leadPoint_0.LeadInArcCenterPoint, leadPoint_0.LeadInPoint);
                                CurveParameter ishapeParameter_33 = new(leadPoint_0.LeadInArcCenterPoint, radius37, leadPoint_0.LeadInPoint, unitPoint7, CommonEnums.eArc3PDirection.kCCW);
                                double radius38 = PointHelper.Distance(leadPoint_0.LeadOutArcCenterPoint, leadPoint_0.LeadOutPoint);
                                CurveParameter ishapeParameter_34 = new(leadPoint_0.LeadOutArcCenterPoint, radius38, unitPoint8, leadPoint_0.LeadOutPoint, CommonEnums.eArc3PDirection.kCCW);
                                if (ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(closeShapeTool_5, ishapeParameter_33, ishapeParameter_34))
                                {
                                    return true;
                                }
                            }
                            else if (isLeadInAsArcSelected && !isLeadOutAsArcSelected)
                            {
                                double radius39 = PointHelper.Distance(leadPoint_0.LeadInArcCenterPoint, leadPoint_0.LeadInPoint);
                                CurveParameter ishapeParameter_35 = new(leadPoint_0.LeadInArcCenterPoint, radius39, leadPoint_0.LeadInPoint, unitPoint7, CommonEnums.eArc3PDirection.kCCW);
                                LineParameter ishapeParameter_36 = new(unitPoint8, leadPoint_0.LeadOutPoint);
                                if (ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(closeShapeTool_5, ishapeParameter_35, ishapeParameter_36))
                                {
                                    return true;
                                }
                            }
                            else if (!isLeadInAsArcSelected && isLeadOutAsArcSelected)
                            {
                                LineParameter ishapeParameter_37 = new(leadPoint_0.LeadInPoint, unitPoint7);
                                double radius40 = PointHelper.Distance(leadPoint_0.LeadOutArcCenterPoint, leadPoint_0.LeadOutPoint);
                                CurveParameter ishapeParameter_38 = new(leadPoint_0.LeadOutArcCenterPoint, radius40, unitPoint8, leadPoint_0.LeadOutPoint, CommonEnums.eArc3PDirection.kCCW);
                                if (ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(closeShapeTool_5, ishapeParameter_37, ishapeParameter_38))
                                {
                                    return true;
                                }
                            }
                            else
                            {
                                LineParameter ishapeParameter_39 = new(leadPoint_0.LeadInPoint, unitPoint7);
                                LineParameter ishapeParameter_40 = new(unitPoint8, leadPoint_0.LeadOutPoint);
                                if (ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(closeShapeTool_5, ishapeParameter_39, ishapeParameter_40))
                                {
                                    return true;
                                }
                            }
                        }
                    }
                    return false;
                }
            }
            else if (leadPoint_0 is MicroJointLeadPoint)
            {
                bool isOuterShape = (leadPoint_0.OriginalDrawObject as CloseShapeTool).IsOuterShape;
                UnitPoint unitPoint9 = leadPoint_0.IsLiloPointOnShapeDifferent ? leadPoint_0.LiPointOnShape : leadPoint_0.LiloPointOnShape;
                UnitPoint unitPoint10 = leadPoint_0.IsLiloPointOnShapeDifferent ? leadPoint_0.LoPointOnShape : leadPoint_0.LiloPointOnShape;
                if (isOuterShape)
                {
                    if (isLeadInAsArcSelected && isLeadOutAsArcSelected)
                    {
                        double radius41 = PointHelper.Distance(leadPoint_0.LeadInArcCenterPoint, leadPoint_0.LeadInPoint);
                        CurveParameter curveParameter21 = new(leadPoint_0.LeadInArcCenterPoint, radius41, leadPoint_0.LeadInPoint, unitPoint9, CommonEnums.eArc3PDirection.kCCW);
                        double radius42 = PointHelper.Distance(leadPoint_0.LeadOutArcCenterPoint, leadPoint_0.LeadOutPoint);
                        CurveParameter curveParameter22 = new(leadPoint_0.LeadOutArcCenterPoint, radius42, unitPoint10, leadPoint_0.LeadOutPoint, CommonEnums.eArc3PDirection.kCCW);
                        IDrawObject idrawObject_41 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter21);
                        IDrawObject idrawObject_42 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter22);
                        RectangleF rectangleF_21 = smethod_3(idrawObject_41, idrawObject_42);
                        foreach (CAMShapeTool item26 in ienumerable_0)
                        {
                            if (!smethod_10(item26.CAMShapeParam.ClosedShapeOuterLayer, rectangleF_21, curveParameter21, curveParameter22))
                            {
                                foreach (CloseShapeTool closedShapeInnerObject41 in item26.CAMShapeParam.ClosedShapeInnerObjects)
                                {
                                    if (smethod_10(closedShapeInnerObject41, rectangleF_21, curveParameter21, curveParameter22))
                                    {
                                        return true;
                                    }
                                }
                                if (!item26.CAMShapeParam.ClosedShapeOuterLayer.BoundingBox.IntersectsWith(rectangleF_21))
                                {
                                    continue;
                                }
                                if (!ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(item26.CAMShapeParam.ClosedShapeOuterLayer, curveParameter21, curveParameter22, rectangleF_21))
                                {
                                    foreach (CloseShapeTool closedShapeInnerObject42 in item26.CAMShapeParam.ClosedShapeInnerObjects)
                                    {
                                        if (ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(closedShapeInnerObject42, curveParameter21, curveParameter22, rectangleF_21))
                                        {
                                            return true;
                                        }
                                    }
                                    continue;
                                }
                                return true;
                            }
                            return true;
                        }
                    }
                    else if (isLeadInAsArcSelected && !isLeadOutAsArcSelected)
                    {
                        double radius43 = PointHelper.Distance(leadPoint_0.LeadInArcCenterPoint, leadPoint_0.LeadInPoint);
                        CurveParameter curveParameter23 = new(leadPoint_0.LeadInArcCenterPoint, radius43, leadPoint_0.LeadInPoint, unitPoint9, CommonEnums.eArc3PDirection.kCCW);
                        LineParameter lineParameter21 = new(unitPoint10, leadPoint_0.LeadOutPoint);
                        IDrawObject idrawObject_43 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter23);
                        IDrawObject idrawObject_44 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter21);
                        RectangleF rectangleF_22 = smethod_3(idrawObject_43, idrawObject_44);
                        foreach (CAMShapeTool item27 in ienumerable_0)
                        {
                            if (!smethod_11(item27.CAMShapeParam.ClosedShapeOuterLayer, rectangleF_22, curveParameter23, lineParameter21))
                            {
                                foreach (CloseShapeTool closedShapeInnerObject43 in item27.CAMShapeParam.ClosedShapeInnerObjects)
                                {
                                    if (smethod_11(closedShapeInnerObject43, rectangleF_22, curveParameter23, lineParameter21))
                                    {
                                        return true;
                                    }
                                }
                                if (!item27.CAMShapeParam.ClosedShapeOuterLayer.BoundingBox.IntersectsWith(rectangleF_22))
                                {
                                    continue;
                                }
                                if (!ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(item27.CAMShapeParam.ClosedShapeOuterLayer, curveParameter23, lineParameter21, rectangleF_22))
                                {
                                    foreach (CloseShapeTool closedShapeInnerObject44 in item27.CAMShapeParam.ClosedShapeInnerObjects)
                                    {
                                        if (ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(closedShapeInnerObject44, curveParameter23, lineParameter21, rectangleF_22))
                                        {
                                            return true;
                                        }
                                    }
                                    continue;
                                }
                                return true;
                            }
                            return true;
                        }
                    }
                    else if (!isLeadInAsArcSelected && isLeadOutAsArcSelected)
                    {
                        LineParameter lineParameter22 = new(leadPoint_0.LeadInPoint, unitPoint9);
                        double radius44 = PointHelper.Distance(leadPoint_0.LeadOutArcCenterPoint, leadPoint_0.LeadOutPoint);
                        CurveParameter curveParameter24 = new(leadPoint_0.LeadOutArcCenterPoint, radius44, unitPoint10, leadPoint_0.LeadOutPoint, CommonEnums.eArc3PDirection.kCCW);
                        IDrawObject idrawObject_45 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter22);
                        IDrawObject idrawObject_46 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter24);
                        RectangleF rectangleF_23 = smethod_3(idrawObject_45, idrawObject_46);
                        foreach (CAMShapeTool item28 in ienumerable_0)
                        {
                            if (!smethod_12(item28.CAMShapeParam.ClosedShapeOuterLayer, rectangleF_23, lineParameter22, curveParameter24))
                            {
                                foreach (CloseShapeTool closedShapeInnerObject45 in item28.CAMShapeParam.ClosedShapeInnerObjects)
                                {
                                    if (smethod_12(closedShapeInnerObject45, rectangleF_23, lineParameter22, curveParameter24))
                                    {
                                        return true;
                                    }
                                }
                                if (!item28.CAMShapeParam.ClosedShapeOuterLayer.BoundingBox.IntersectsWith(rectangleF_23))
                                {
                                    continue;
                                }
                                if (!ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(item28.CAMShapeParam.ClosedShapeOuterLayer, lineParameter22, curveParameter24, rectangleF_23))
                                {
                                    foreach (CloseShapeTool closedShapeInnerObject46 in item28.CAMShapeParam.ClosedShapeInnerObjects)
                                    {
                                        if (ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(closedShapeInnerObject46, lineParameter22, curveParameter24, rectangleF_23))
                                        {
                                            return true;
                                        }
                                    }
                                    continue;
                                }
                                return true;
                            }
                            return true;
                        }
                    }
                    else
                    {
                        LineParameter lineParameter23 = new(leadPoint_0.LeadInPoint, unitPoint9);
                        LineParameter lineParameter24 = new(unitPoint10, leadPoint_0.LeadOutPoint);
                        IDrawObject idrawObject_47 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter23);
                        IDrawObject idrawObject_48 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter24);
                        RectangleF rectangleF_24 = smethod_3(idrawObject_47, idrawObject_48);
                        foreach (CAMShapeTool item29 in ienumerable_0)
                        {
                            if (!smethod_13(item29.CAMShapeParam.ClosedShapeOuterLayer, rectangleF_24, lineParameter23, lineParameter24))
                            {
                                foreach (CloseShapeTool closedShapeInnerObject47 in item29.CAMShapeParam.ClosedShapeInnerObjects)
                                {
                                    if (smethod_13(closedShapeInnerObject47, rectangleF_24, lineParameter23, lineParameter24))
                                    {
                                        return true;
                                    }
                                }
                                if (!item29.CAMShapeParam.ClosedShapeOuterLayer.BoundingBox.IntersectsWith(rectangleF_24))
                                {
                                    continue;
                                }
                                if (!ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(item29.CAMShapeParam.ClosedShapeOuterLayer, lineParameter23, lineParameter24, rectangleF_24))
                                {
                                    foreach (CloseShapeTool closedShapeInnerObject48 in item29.CAMShapeParam.ClosedShapeInnerObjects)
                                    {
                                        if (ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(closedShapeInnerObject48, lineParameter23, lineParameter24, rectangleF_24))
                                        {
                                            return true;
                                        }
                                    }
                                    continue;
                                }
                                return true;
                            }
                            return true;
                        }
                    }
                    IEnumerable<CAMShapeTool> source6 = ienumerable_0.Where((CAMShapeTool camshapeTool_0) => camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.IsPointInsideExtended(leadPoint_0.CamShape.CenterOfGravityPoint));
                    if (source6.Count() > 0)
                    {
                        foreach (CAMShapeTool item30 in source6.OrderBy((CAMShapeTool camshapeTool_0) => camshapeTool_0.Area()))
                        {
                            if (item30.CAMShapeParam.ClosedShapeInnerObjects.Count <= 0)
                            {
                                continue;
                            }
                            List<CloseShapeTool> list6 = item30.CAMShapeParam.ClosedShapeInnerObjects.Where((CloseShapeTool closeShapeTool2) => closeShapeTool2.IsPointInsideExtended(leadPoint_0.CamShape.CenterOfGravityPoint)).ToList();
                            if (list6.Count <= 0)
                            {
                                continue;
                            }
                            CloseShapeTool closeShapeTool_6 = list6[0];
                            if (isLeadInAsArcSelected && isLeadOutAsArcSelected)
                            {
                                double radius45 = PointHelper.Distance(leadPoint_0.LeadInArcCenterPoint, leadPoint_0.LeadInPoint);
                                CurveParameter ishapeParameter_41 = new(leadPoint_0.LeadInArcCenterPoint, radius45, leadPoint_0.LeadInPoint, unitPoint9, CommonEnums.eArc3PDirection.kCCW);
                                double radius46 = PointHelper.Distance(leadPoint_0.LeadOutArcCenterPoint, leadPoint_0.LeadOutPoint);
                                CurveParameter ishapeParameter_42 = new(leadPoint_0.LeadOutArcCenterPoint, radius46, unitPoint10, leadPoint_0.LeadOutPoint, CommonEnums.eArc3PDirection.kCCW);
                                if (ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(closeShapeTool_6, ishapeParameter_41, ishapeParameter_42))
                                {
                                    return true;
                                }
                            }
                            else if (isLeadInAsArcSelected && !isLeadOutAsArcSelected)
                            {
                                double radius47 = PointHelper.Distance(leadPoint_0.LeadInArcCenterPoint, leadPoint_0.LeadInPoint);
                                CurveParameter ishapeParameter_43 = new(leadPoint_0.LeadInArcCenterPoint, radius47, leadPoint_0.LeadInPoint, unitPoint9, CommonEnums.eArc3PDirection.kCCW);
                                LineParameter ishapeParameter_44 = new(unitPoint10, leadPoint_0.LeadOutPoint);
                                if (ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(closeShapeTool_6, ishapeParameter_43, ishapeParameter_44))
                                {
                                    return true;
                                }
                            }
                            else if (!isLeadInAsArcSelected && isLeadOutAsArcSelected)
                            {
                                LineParameter ishapeParameter_45 = new(leadPoint_0.LeadInPoint, unitPoint9);
                                double radius48 = PointHelper.Distance(leadPoint_0.LeadOutArcCenterPoint, leadPoint_0.LeadOutPoint);
                                CurveParameter ishapeParameter_46 = new(leadPoint_0.LeadOutArcCenterPoint, radius48, unitPoint10, leadPoint_0.LeadOutPoint, CommonEnums.eArc3PDirection.kCCW);
                                if (ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(closeShapeTool_6, ishapeParameter_45, ishapeParameter_46))
                                {
                                    return true;
                                }
                            }
                            else
                            {
                                LineParameter ishapeParameter_47 = new(leadPoint_0.LeadInPoint, unitPoint9);
                                LineParameter ishapeParameter_48 = new(unitPoint10, leadPoint_0.LeadOutPoint);
                                if (ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(closeShapeTool_6, ishapeParameter_47, ishapeParameter_48))
                                {
                                    return true;
                                }
                            }
                        }
                    }
                    return false;
                }
            }
            RectangleF rectangleF_25 = RectangleF.Empty;
            if (leadPoint_0.OriginalDrawObject is CloseShapeTool closeShapeTool)
            {
                rectangleF_25 = closeShapeTool.CurrentLocation;
            }
            List<CAMShapeTool> list7 = ienumerable_0.Where((CAMShapeTool camshapeTool_0) => rectangleF_25.Contains(camshapeTool_0.BoundingBox)).ToList();
            if (list7.Count > 0)
            {
                if (isLeadInAsArcSelected2 && isLeadOutAsArcSelected2)
                {
                    double radius49 = PointHelper.Distance(leadPoint_0.LeadInArcCenterPoint, leadPoint_0.LeadInPoint);
                    CurveParameter ishapeParameter_49 = new(leadPoint_0.LeadInArcCenterPoint, radius49, leadPoint_0.LeadInPoint, leadPoint_0.LiloPointOnShape, CommonEnums.eArc3PDirection.kCCW);
                    double radius50 = PointHelper.Distance(leadPoint_0.LeadOutArcCenterPoint, leadPoint_0.LeadOutPoint);
                    CurveParameter ishapeParameter_50 = new(leadPoint_0.LeadOutArcCenterPoint, radius50, leadPoint_0.LiloPointOnShape, leadPoint_0.LeadOutPoint, CommonEnums.eArc3PDirection.kCCW);
                    foreach (CAMShapeTool item31 in list7)
                    {
                        if (ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(item31.CAMShapeParam.ClosedShapeOuterLayer, ishapeParameter_49, ishapeParameter_50))
                        {
                            return true;
                        }
                    }
                }
                else if (isLeadInAsArcSelected2 && !isLeadOutAsArcSelected2)
                {
                    double radius51 = PointHelper.Distance(leadPoint_0.LeadInArcCenterPoint, leadPoint_0.LeadInPoint);
                    CurveParameter ishapeParameter_51 = new(leadPoint_0.LeadInArcCenterPoint, radius51, leadPoint_0.LeadInPoint, leadPoint_0.LiloPointOnShape, CommonEnums.eArc3PDirection.kCCW);
                    LineParameter ishapeParameter_52 = new(leadPoint_0.LiloPointOnShape, leadPoint_0.LeadOutPoint);
                    foreach (CAMShapeTool item32 in list7)
                    {
                        if (ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(item32.CAMShapeParam.ClosedShapeOuterLayer, ishapeParameter_51, ishapeParameter_52))
                        {
                            return true;
                        }
                    }
                }
                else if (!isLeadInAsArcSelected2 && isLeadOutAsArcSelected2)
                {
                    LineParameter ishapeParameter_53 = new(leadPoint_0.LeadInPoint, leadPoint_0.LiloPointOnShape);
                    double radius52 = PointHelper.Distance(leadPoint_0.LeadOutArcCenterPoint, leadPoint_0.LeadOutPoint);
                    CurveParameter ishapeParameter_54 = new(leadPoint_0.LeadOutArcCenterPoint, radius52, leadPoint_0.LiloPointOnShape, leadPoint_0.LeadOutPoint, CommonEnums.eArc3PDirection.kCCW);
                    foreach (CAMShapeTool item33 in list7)
                    {
                        if (ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(item33.CAMShapeParam.ClosedShapeOuterLayer, ishapeParameter_53, ishapeParameter_54))
                        {
                            return true;
                        }
                    }
                }
                else
                {
                    LineParameter ishapeParameter_55 = new(leadPoint_0.LeadInPoint, leadPoint_0.LiloPointOnShape);
                    LineParameter ishapeParameter_56 = new(leadPoint_0.LiloPointOnShape, leadPoint_0.LeadOutPoint);
                    foreach (CAMShapeTool item34 in list7)
                    {
                        if (ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(item34.CAMShapeParam.ClosedShapeOuterLayer, ishapeParameter_55, ishapeParameter_56))
                        {
                            return true;
                        }
                    }
                }
            }
            return false;
        }

        public static bool CheckLeadPointCamShapeIntersectionV2(LeadPoint leadPoint_0, IEnumerable<CAMShapeTool> ienumerable_0)
        {
            bool isLeadInAsArcSelected = leadPoint_0.IsLeadInAsArcSelected;
            bool isLeadOutAsArcSelected = leadPoint_0.IsLeadOutAsArcSelected;
            bool isLeadInAsArcSelected2 = leadPoint_0.IsLeadInAsArcSelected;
            bool isLeadOutAsArcSelected2 = leadPoint_0.IsLeadOutAsArcSelected;
            CommonEnums.eRotationDirection manualCuttingDirection = leadPoint_0.LeadCuttingDirection.ManualCuttingDirection;
            if (leadPoint_0 is OuterCloseShapeLeadPoint)
            {
                if (isLeadInAsArcSelected && isLeadOutAsArcSelected)
                {
                    double radius = PointHelper.Distance(leadPoint_0.LeadInArcCenterPoint, leadPoint_0.LeadInPoint);
                    CurveParameter curveParameter = new(leadPoint_0.LeadInArcCenterPoint, radius, leadPoint_0.LeadInPoint, leadPoint_0.LiloPointOnShape, (manualCuttingDirection == CommonEnums.eRotationDirection.CW) ? CommonEnums.eArc3PDirection.kCCW : CommonEnums.eArc3PDirection.kCW);
                    double radius2 = PointHelper.Distance(leadPoint_0.LeadOutArcCenterPoint, leadPoint_0.LeadOutPoint);
                    CurveParameter curveParameter2 = new(leadPoint_0.LeadOutArcCenterPoint, radius2, leadPoint_0.LiloPointOnShape, leadPoint_0.LeadOutPoint, (manualCuttingDirection == CommonEnums.eRotationDirection.CW) ? CommonEnums.eArc3PDirection.kCCW : CommonEnums.eArc3PDirection.kCW);
                    IDrawObject idrawObject_ = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter);
                    IDrawObject idrawObject_2 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter2);
                    RectangleF rectangleF_ = smethod_3(idrawObject_, idrawObject_2);
                    foreach (CAMShapeTool item in ienumerable_0)
                    {
                        if (!smethod_10(item.CAMShapeParam.ClosedShapeOuterLayer, rectangleF_, curveParameter, curveParameter2))
                        {
                            foreach (CloseShapeTool closedShapeInnerObject in item.CAMShapeParam.ClosedShapeInnerObjects)
                            {
                                if (smethod_10(closedShapeInnerObject, rectangleF_, curveParameter, curveParameter2))
                                {
                                    return true;
                                }
                            }
                            if (!item.CAMShapeParam.ClosedShapeOuterLayer.BoundingBox.IntersectsWith(rectangleF_))
                            {
                                continue;
                            }
                            if (!ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(item.CAMShapeParam.ClosedShapeOuterLayer, curveParameter, curveParameter2, rectangleF_))
                            {
                                foreach (CloseShapeTool closedShapeInnerObject2 in item.CAMShapeParam.ClosedShapeInnerObjects)
                                {
                                    if (ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(closedShapeInnerObject2, curveParameter, curveParameter2, rectangleF_))
                                    {
                                        return true;
                                    }
                                }
                                continue;
                            }
                            return true;
                        }
                        return true;
                    }
                }
                else if (isLeadInAsArcSelected && !isLeadOutAsArcSelected)
                {
                    double radius3 = PointHelper.Distance(leadPoint_0.LeadInArcCenterPoint, leadPoint_0.LeadInPoint);
                    CurveParameter curveParameter3 = new(leadPoint_0.LeadInArcCenterPoint, radius3, leadPoint_0.LeadInPoint, leadPoint_0.LiloPointOnShape, (manualCuttingDirection == CommonEnums.eRotationDirection.CW) ? CommonEnums.eArc3PDirection.kCCW : CommonEnums.eArc3PDirection.kCW);
                    LineParameter lineParameter = new(leadPoint_0.LiloPointOnShape, leadPoint_0.LeadOutPoint);
                    IDrawObject idrawObject_3 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter3);
                    IDrawObject idrawObject_4 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter);
                    RectangleF rectangleF_2 = smethod_3(idrawObject_3, idrawObject_4);
                    foreach (CAMShapeTool item2 in ienumerable_0)
                    {
                        if (!smethod_11(item2.CAMShapeParam.ClosedShapeOuterLayer, rectangleF_2, curveParameter3, lineParameter))
                        {
                            foreach (CloseShapeTool closedShapeInnerObject3 in item2.CAMShapeParam.ClosedShapeInnerObjects)
                            {
                                if (smethod_11(closedShapeInnerObject3, rectangleF_2, curveParameter3, lineParameter))
                                {
                                    return true;
                                }
                            }
                            if (!item2.CAMShapeParam.ClosedShapeOuterLayer.BoundingBox.IntersectsWith(rectangleF_2))
                            {
                                continue;
                            }
                            if (!ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(item2.CAMShapeParam.ClosedShapeOuterLayer, curveParameter3, lineParameter, rectangleF_2))
                            {
                                foreach (CloseShapeTool closedShapeInnerObject4 in item2.CAMShapeParam.ClosedShapeInnerObjects)
                                {
                                    if (ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(closedShapeInnerObject4, curveParameter3, lineParameter, rectangleF_2))
                                    {
                                        return true;
                                    }
                                }
                                continue;
                            }
                            return true;
                        }
                        return true;
                    }
                }
                else if (!isLeadInAsArcSelected && isLeadOutAsArcSelected)
                {
                    LineParameter lineParameter2 = new(leadPoint_0.LeadInPoint, leadPoint_0.LiloPointOnShape);
                    double radius4 = PointHelper.Distance(leadPoint_0.LeadOutArcCenterPoint, leadPoint_0.LeadOutPoint);
                    CurveParameter curveParameter4 = new(leadPoint_0.LeadOutArcCenterPoint, radius4, leadPoint_0.LiloPointOnShape, leadPoint_0.LeadOutPoint, (manualCuttingDirection == CommonEnums.eRotationDirection.CW) ? CommonEnums.eArc3PDirection.kCCW : CommonEnums.eArc3PDirection.kCW);
                    IDrawObject idrawObject_5 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter2);
                    IDrawObject idrawObject_6 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter4);
                    RectangleF rectangleF_3 = smethod_3(idrawObject_5, idrawObject_6);
                    foreach (CAMShapeTool item3 in ienumerable_0)
                    {
                        if (!smethod_12(item3.CAMShapeParam.ClosedShapeOuterLayer, rectangleF_3, lineParameter2, curveParameter4))
                        {
                            foreach (CloseShapeTool closedShapeInnerObject5 in item3.CAMShapeParam.ClosedShapeInnerObjects)
                            {
                                if (smethod_12(closedShapeInnerObject5, rectangleF_3, lineParameter2, curveParameter4))
                                {
                                    return true;
                                }
                            }
                            if (!item3.CAMShapeParam.ClosedShapeOuterLayer.BoundingBox.IntersectsWith(rectangleF_3))
                            {
                                continue;
                            }
                            if (!ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(item3.CAMShapeParam.ClosedShapeOuterLayer, lineParameter2, curveParameter4, rectangleF_3))
                            {
                                foreach (CloseShapeTool closedShapeInnerObject6 in item3.CAMShapeParam.ClosedShapeInnerObjects)
                                {
                                    if (ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(closedShapeInnerObject6, lineParameter2, curveParameter4, rectangleF_3))
                                    {
                                        return true;
                                    }
                                }
                                continue;
                            }
                            return true;
                        }
                        return true;
                    }
                }
                else
                {
                    LineParameter lineParameter3 = new(leadPoint_0.LeadInPoint, leadPoint_0.LiloPointOnShape);
                    LineParameter lineParameter4 = new(leadPoint_0.LiloPointOnShape, leadPoint_0.LeadOutPoint);
                    IDrawObject idrawObject_7 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter3);
                    IDrawObject idrawObject_8 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter4);
                    RectangleF rectangleF_4 = smethod_3(idrawObject_7, idrawObject_8);
                    foreach (CAMShapeTool item4 in ienumerable_0)
                    {
                        if (!smethod_13(item4.CAMShapeParam.ClosedShapeOuterLayer, rectangleF_4, lineParameter3, lineParameter4))
                        {
                            foreach (CloseShapeTool closedShapeInnerObject7 in item4.CAMShapeParam.ClosedShapeInnerObjects)
                            {
                                if (smethod_13(closedShapeInnerObject7, rectangleF_4, lineParameter3, lineParameter4))
                                {
                                    return true;
                                }
                            }
                            if (!item4.CAMShapeParam.ClosedShapeOuterLayer.BoundingBox.IntersectsWith(rectangleF_4))
                            {
                                continue;
                            }
                            if (!ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(item4.CAMShapeParam.ClosedShapeOuterLayer, lineParameter3, lineParameter4, rectangleF_4))
                            {
                                foreach (CloseShapeTool closedShapeInnerObject8 in item4.CAMShapeParam.ClosedShapeInnerObjects)
                                {
                                    if (ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(closedShapeInnerObject8, lineParameter3, lineParameter4, rectangleF_4))
                                    {
                                        return true;
                                    }
                                }
                                continue;
                            }
                            return true;
                        }
                        return true;
                    }
                }
                IEnumerable<CAMShapeTool> source = ienumerable_0.Where((CAMShapeTool camshapeTool_0) => camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.IsPointInsideExtended(leadPoint_0.CamShape.CenterOfGravityPoint));
                if (source.Count() > 0)
                {
                    foreach (CAMShapeTool item5 in source.OrderBy((CAMShapeTool camshapeTool_0) => camshapeTool_0.Area()))
                    {
                        if (item5.CAMShapeParam.ClosedShapeInnerObjects.Count <= 0)
                        {
                            continue;
                        }
                        List<CloseShapeTool> list = item5.CAMShapeParam.ClosedShapeInnerObjects.Where((CloseShapeTool closeShapeTool2) => closeShapeTool2.IsPointInsideExtended(leadPoint_0.CamShape.CenterOfGravityPoint)).ToList();
                        if (list.Count <= 0)
                        {
                            continue;
                        }
                        CloseShapeTool closeShapeTool_ = list[0];
                        if (isLeadInAsArcSelected && isLeadOutAsArcSelected)
                        {
                            double radius5 = PointHelper.Distance(leadPoint_0.LeadInArcCenterPoint, leadPoint_0.LeadInPoint);
                            CurveParameter ishapeParameter_ = new(leadPoint_0.LeadInArcCenterPoint, radius5, leadPoint_0.LeadInPoint, leadPoint_0.LiloPointOnShape, CommonEnums.eArc3PDirection.kCCW);
                            double radius6 = PointHelper.Distance(leadPoint_0.LeadOutArcCenterPoint, leadPoint_0.LeadOutPoint);
                            CurveParameter ishapeParameter_2 = new(leadPoint_0.LeadOutArcCenterPoint, radius6, leadPoint_0.LiloPointOnShape, leadPoint_0.LeadOutPoint, CommonEnums.eArc3PDirection.kCCW);
                            if (ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(closeShapeTool_, ishapeParameter_, ishapeParameter_2))
                            {
                                return true;
                            }
                        }
                        else if (isLeadInAsArcSelected && !isLeadOutAsArcSelected)
                        {
                            double radius7 = PointHelper.Distance(leadPoint_0.LeadInArcCenterPoint, leadPoint_0.LeadInPoint);
                            CurveParameter ishapeParameter_3 = new(leadPoint_0.LeadInArcCenterPoint, radius7, leadPoint_0.LeadInPoint, leadPoint_0.LiloPointOnShape, CommonEnums.eArc3PDirection.kCCW);
                            LineParameter ishapeParameter_4 = new(leadPoint_0.LiloPointOnShape, leadPoint_0.LeadOutPoint);
                            if (ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(closeShapeTool_, ishapeParameter_3, ishapeParameter_4))
                            {
                                return true;
                            }
                        }
                        else if (!isLeadInAsArcSelected && isLeadOutAsArcSelected)
                        {
                            LineParameter ishapeParameter_5 = new(leadPoint_0.LeadInPoint, leadPoint_0.LiloPointOnShape);
                            double radius8 = PointHelper.Distance(leadPoint_0.LeadOutArcCenterPoint, leadPoint_0.LeadOutPoint);
                            CurveParameter ishapeParameter_6 = new(leadPoint_0.LeadOutArcCenterPoint, radius8, leadPoint_0.LiloPointOnShape, leadPoint_0.LeadOutPoint, CommonEnums.eArc3PDirection.kCCW);
                            if (ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(closeShapeTool_, ishapeParameter_5, ishapeParameter_6))
                            {
                                return true;
                            }
                        }
                        else
                        {
                            LineParameter ishapeParameter_7 = new(leadPoint_0.LeadInPoint, leadPoint_0.LiloPointOnShape);
                            LineParameter ishapeParameter_8 = new(leadPoint_0.LiloPointOnShape, leadPoint_0.LeadOutPoint);
                            if (ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(closeShapeTool_, ishapeParameter_7, ishapeParameter_8))
                            {
                                return true;
                            }
                        }
                    }
                }
                return false;
            }
            if (leadPoint_0 is BevelLeadPoint)
            {
                UnitPoint unitPoint = leadPoint_0.IsLiloPointOnShapeDifferent ? leadPoint_0.LiPointOnShape : leadPoint_0.LiloPointOnShape;
                UnitPoint unitPoint2 = leadPoint_0.IsLiloPointOnShapeDifferent ? leadPoint_0.LoPointOnShape : leadPoint_0.LiloPointOnShape;
                if (isLeadInAsArcSelected && isLeadOutAsArcSelected)
                {
                    double radius9 = PointHelper.Distance(leadPoint_0.LeadInArcCenterPoint, leadPoint_0.LeadInPoint);
                    CurveParameter curveParameter5 = new(leadPoint_0.LeadInArcCenterPoint, radius9, leadPoint_0.LeadInPoint, unitPoint, (manualCuttingDirection == CommonEnums.eRotationDirection.CW) ? CommonEnums.eArc3PDirection.kCCW : CommonEnums.eArc3PDirection.kCW);
                    double radius10 = PointHelper.Distance(leadPoint_0.LeadOutArcCenterPoint, leadPoint_0.LeadOutPoint);
                    CurveParameter curveParameter6 = new(leadPoint_0.LeadOutArcCenterPoint, radius10, unitPoint2, leadPoint_0.LeadOutPoint, (manualCuttingDirection == CommonEnums.eRotationDirection.CW) ? CommonEnums.eArc3PDirection.kCCW : CommonEnums.eArc3PDirection.kCW);
                    IDrawObject idrawObject_9 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter5);
                    IDrawObject idrawObject_10 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter6);
                    RectangleF rectangleF_5 = smethod_3(idrawObject_9, idrawObject_10);
                    foreach (CAMShapeTool item6 in ienumerable_0)
                    {
                        if (!smethod_10(item6.CAMShapeParam.ClosedShapeOuterLayer, rectangleF_5, curveParameter5, curveParameter6))
                        {
                            foreach (CloseShapeTool closedShapeInnerObject9 in item6.CAMShapeParam.ClosedShapeInnerObjects)
                            {
                                if (smethod_10(closedShapeInnerObject9, rectangleF_5, curveParameter5, curveParameter6))
                                {
                                    return true;
                                }
                            }
                            if (!item6.CAMShapeParam.ClosedShapeOuterLayer.BoundingBox.IntersectsWith(rectangleF_5))
                            {
                                continue;
                            }
                            if (!ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(item6.CAMShapeParam.ClosedShapeOuterLayer, curveParameter5, curveParameter6, rectangleF_5))
                            {
                                foreach (CloseShapeTool closedShapeInnerObject10 in item6.CAMShapeParam.ClosedShapeInnerObjects)
                                {
                                    if (ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(closedShapeInnerObject10, curveParameter5, curveParameter6, rectangleF_5))
                                    {
                                        return true;
                                    }
                                }
                                continue;
                            }
                            return true;
                        }
                        return true;
                    }
                }
                else if (isLeadInAsArcSelected && !isLeadOutAsArcSelected)
                {
                    double radius11 = PointHelper.Distance(leadPoint_0.LeadInArcCenterPoint, leadPoint_0.LeadInPoint);
                    CurveParameter curveParameter7 = new(leadPoint_0.LeadInArcCenterPoint, radius11, leadPoint_0.LeadInPoint, unitPoint, (manualCuttingDirection == CommonEnums.eRotationDirection.CW) ? CommonEnums.eArc3PDirection.kCCW : CommonEnums.eArc3PDirection.kCW);
                    LineParameter lineParameter5 = new(unitPoint2, leadPoint_0.LeadOutPoint);
                    IDrawObject idrawObject_11 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter7);
                    IDrawObject idrawObject_12 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter5);
                    RectangleF rectangleF_6 = smethod_3(idrawObject_11, idrawObject_12);
                    foreach (CAMShapeTool item7 in ienumerable_0)
                    {
                        if (!smethod_11(item7.CAMShapeParam.ClosedShapeOuterLayer, rectangleF_6, curveParameter7, lineParameter5))
                        {
                            foreach (CloseShapeTool closedShapeInnerObject11 in item7.CAMShapeParam.ClosedShapeInnerObjects)
                            {
                                if (smethod_11(closedShapeInnerObject11, rectangleF_6, curveParameter7, lineParameter5))
                                {
                                    return true;
                                }
                            }
                            if (!item7.CAMShapeParam.ClosedShapeOuterLayer.BoundingBox.IntersectsWith(rectangleF_6))
                            {
                                continue;
                            }
                            if (!ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(item7.CAMShapeParam.ClosedShapeOuterLayer, curveParameter7, lineParameter5, rectangleF_6))
                            {
                                foreach (CloseShapeTool closedShapeInnerObject12 in item7.CAMShapeParam.ClosedShapeInnerObjects)
                                {
                                    if (ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(closedShapeInnerObject12, curveParameter7, lineParameter5, rectangleF_6))
                                    {
                                        return true;
                                    }
                                }
                                continue;
                            }
                            return true;
                        }
                        return true;
                    }
                }
                else if (!isLeadInAsArcSelected && isLeadOutAsArcSelected)
                {
                    LineParameter lineParameter6 = new(leadPoint_0.LeadInPoint, unitPoint);
                    double radius12 = PointHelper.Distance(leadPoint_0.LeadOutArcCenterPoint, leadPoint_0.LeadOutPoint);
                    CurveParameter curveParameter8 = new(leadPoint_0.LeadOutArcCenterPoint, radius12, unitPoint2, leadPoint_0.LeadOutPoint, (manualCuttingDirection == CommonEnums.eRotationDirection.CW) ? CommonEnums.eArc3PDirection.kCCW : CommonEnums.eArc3PDirection.kCW);
                    IDrawObject idrawObject_13 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter6);
                    IDrawObject idrawObject_14 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter8);
                    RectangleF rectangleF_7 = smethod_3(idrawObject_13, idrawObject_14);
                    foreach (CAMShapeTool item8 in ienumerable_0)
                    {
                        if (!smethod_12(item8.CAMShapeParam.ClosedShapeOuterLayer, rectangleF_7, lineParameter6, curveParameter8))
                        {
                            foreach (CloseShapeTool closedShapeInnerObject13 in item8.CAMShapeParam.ClosedShapeInnerObjects)
                            {
                                if (smethod_12(closedShapeInnerObject13, rectangleF_7, lineParameter6, curveParameter8))
                                {
                                    return true;
                                }
                            }
                            if (!item8.CAMShapeParam.ClosedShapeOuterLayer.BoundingBox.IntersectsWith(rectangleF_7))
                            {
                                continue;
                            }
                            if (!ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(item8.CAMShapeParam.ClosedShapeOuterLayer, lineParameter6, curveParameter8, rectangleF_7))
                            {
                                foreach (CloseShapeTool closedShapeInnerObject14 in item8.CAMShapeParam.ClosedShapeInnerObjects)
                                {
                                    if (ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(closedShapeInnerObject14, lineParameter6, curveParameter8, rectangleF_7))
                                    {
                                        return true;
                                    }
                                }
                                continue;
                            }
                            return true;
                        }
                        return true;
                    }
                }
                else
                {
                    LineParameter lineParameter7 = new(leadPoint_0.LeadInPoint, unitPoint);
                    LineParameter lineParameter8 = new(unitPoint2, leadPoint_0.LeadOutPoint);
                    IDrawObject idrawObject_15 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter7);
                    IDrawObject idrawObject_16 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter8);
                    RectangleF rectangleF_8 = smethod_3(idrawObject_15, idrawObject_16);
                    foreach (CAMShapeTool item9 in ienumerable_0)
                    {
                        if (!smethod_13(item9.CAMShapeParam.ClosedShapeOuterLayer, rectangleF_8, lineParameter7, lineParameter8))
                        {
                            foreach (CloseShapeTool closedShapeInnerObject15 in item9.CAMShapeParam.ClosedShapeInnerObjects)
                            {
                                if (smethod_13(closedShapeInnerObject15, rectangleF_8, lineParameter7, lineParameter8))
                                {
                                    return true;
                                }
                            }
                            if (!item9.CAMShapeParam.ClosedShapeOuterLayer.BoundingBox.IntersectsWith(rectangleF_8))
                            {
                                continue;
                            }
                            if (!ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(item9.CAMShapeParam.ClosedShapeOuterLayer, lineParameter7, lineParameter8, rectangleF_8))
                            {
                                foreach (CloseShapeTool closedShapeInnerObject16 in item9.CAMShapeParam.ClosedShapeInnerObjects)
                                {
                                    if (ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(closedShapeInnerObject16, lineParameter7, lineParameter8, rectangleF_8))
                                    {
                                        return true;
                                    }
                                }
                                continue;
                            }
                            return true;
                        }
                        return true;
                    }
                }
                IEnumerable<CAMShapeTool> source2 = ienumerable_0.Where((CAMShapeTool camshapeTool_0) => camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.IsPointInsideExtended(leadPoint_0.CamShape.CenterOfGravityPoint));
                if (source2.Count() > 0)
                {
                    foreach (CAMShapeTool item10 in source2.OrderBy((CAMShapeTool camshapeTool_0) => camshapeTool_0.Area()))
                    {
                        if (item10.CAMShapeParam.ClosedShapeInnerObjects.Count <= 0)
                        {
                            continue;
                        }
                        List<CloseShapeTool> list2 = item10.CAMShapeParam.ClosedShapeInnerObjects.Where((CloseShapeTool closeShapeTool2) => closeShapeTool2.IsPointInsideExtended(leadPoint_0.CamShape.CenterOfGravityPoint)).ToList();
                        if (list2.Count <= 0)
                        {
                            continue;
                        }
                        CloseShapeTool closeShapeTool_2 = list2[0];
                        if (isLeadInAsArcSelected && isLeadOutAsArcSelected)
                        {
                            double radius13 = PointHelper.Distance(leadPoint_0.LeadInArcCenterPoint, leadPoint_0.LeadInPoint);
                            CurveParameter ishapeParameter_9 = new(leadPoint_0.LeadInArcCenterPoint, radius13, leadPoint_0.LeadInPoint, unitPoint, CommonEnums.eArc3PDirection.kCCW);
                            double radius14 = PointHelper.Distance(leadPoint_0.LeadOutArcCenterPoint, leadPoint_0.LeadOutPoint);
                            CurveParameter ishapeParameter_10 = new(leadPoint_0.LeadOutArcCenterPoint, radius14, unitPoint2, leadPoint_0.LeadOutPoint, CommonEnums.eArc3PDirection.kCCW);
                            if (ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(closeShapeTool_2, ishapeParameter_9, ishapeParameter_10))
                            {
                                return true;
                            }
                        }
                        else if (isLeadInAsArcSelected && !isLeadOutAsArcSelected)
                        {
                            double radius15 = PointHelper.Distance(leadPoint_0.LeadInArcCenterPoint, leadPoint_0.LeadInPoint);
                            CurveParameter ishapeParameter_11 = new(leadPoint_0.LeadInArcCenterPoint, radius15, leadPoint_0.LeadInPoint, unitPoint, CommonEnums.eArc3PDirection.kCCW);
                            LineParameter ishapeParameter_12 = new(unitPoint2, leadPoint_0.LeadOutPoint);
                            if (ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(closeShapeTool_2, ishapeParameter_11, ishapeParameter_12))
                            {
                                return true;
                            }
                        }
                        else if (!isLeadInAsArcSelected && isLeadOutAsArcSelected)
                        {
                            LineParameter ishapeParameter_13 = new(leadPoint_0.LeadInPoint, unitPoint);
                            double radius16 = PointHelper.Distance(leadPoint_0.LeadOutArcCenterPoint, leadPoint_0.LeadOutPoint);
                            CurveParameter ishapeParameter_14 = new(leadPoint_0.LeadOutArcCenterPoint, radius16, unitPoint2, leadPoint_0.LeadOutPoint, CommonEnums.eArc3PDirection.kCCW);
                            if (ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(closeShapeTool_2, ishapeParameter_13, ishapeParameter_14))
                            {
                                return true;
                            }
                        }
                        else
                        {
                            LineParameter ishapeParameter_15 = new(leadPoint_0.LeadInPoint, unitPoint);
                            LineParameter ishapeParameter_16 = new(unitPoint2, leadPoint_0.LeadOutPoint);
                            if (ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(closeShapeTool_2, ishapeParameter_15, ishapeParameter_16))
                            {
                                return true;
                            }
                        }
                    }
                }
                return false;
            }
            if (leadPoint_0 is CutEdgeNotCutEdgeLeadPoint)
            {
                UnitPoint unitPoint3 = leadPoint_0.IsLiloPointOnShapeDifferent ? leadPoint_0.LiPointOnShape : leadPoint_0.LiloPointOnShape;
                UnitPoint unitPoint4 = leadPoint_0.IsLiloPointOnShapeDifferent ? leadPoint_0.LoPointOnShape : leadPoint_0.LiloPointOnShape;
                if (isLeadInAsArcSelected && isLeadOutAsArcSelected)
                {
                    double radius17 = PointHelper.Distance(leadPoint_0.LeadInArcCenterPoint, leadPoint_0.LeadInPoint);
                    CurveParameter curveParameter9 = new(leadPoint_0.LeadInArcCenterPoint, radius17, leadPoint_0.LeadInPoint, unitPoint3, (manualCuttingDirection == CommonEnums.eRotationDirection.CW) ? CommonEnums.eArc3PDirection.kCCW : CommonEnums.eArc3PDirection.kCW);
                    double radius18 = PointHelper.Distance(leadPoint_0.LeadOutArcCenterPoint, leadPoint_0.LeadOutPoint);
                    CurveParameter curveParameter10 = new(leadPoint_0.LeadOutArcCenterPoint, radius18, unitPoint4, leadPoint_0.LeadOutPoint, (manualCuttingDirection == CommonEnums.eRotationDirection.CW) ? CommonEnums.eArc3PDirection.kCCW : CommonEnums.eArc3PDirection.kCW);
                    IDrawObject idrawObject_17 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter9);
                    IDrawObject idrawObject_18 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter10);
                    RectangleF rectangleF_9 = smethod_3(idrawObject_17, idrawObject_18);
                    foreach (CAMShapeTool item11 in ienumerable_0)
                    {
                        if (!smethod_10(item11.CAMShapeParam.ClosedShapeOuterLayer, rectangleF_9, curveParameter9, curveParameter10))
                        {
                            foreach (CloseShapeTool closedShapeInnerObject17 in item11.CAMShapeParam.ClosedShapeInnerObjects)
                            {
                                if (smethod_10(closedShapeInnerObject17, rectangleF_9, curveParameter9, curveParameter10))
                                {
                                    return true;
                                }
                            }
                            if (!item11.CAMShapeParam.ClosedShapeOuterLayer.BoundingBox.IntersectsWith(rectangleF_9))
                            {
                                continue;
                            }
                            if (!ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(item11.CAMShapeParam.ClosedShapeOuterLayer, curveParameter9, curveParameter10, rectangleF_9))
                            {
                                foreach (CloseShapeTool closedShapeInnerObject18 in item11.CAMShapeParam.ClosedShapeInnerObjects)
                                {
                                    if (ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(closedShapeInnerObject18, curveParameter9, curveParameter10, rectangleF_9))
                                    {
                                        return true;
                                    }
                                }
                                continue;
                            }
                            return true;
                        }
                        return true;
                    }
                }
                else if (isLeadInAsArcSelected && !isLeadOutAsArcSelected)
                {
                    double radius19 = PointHelper.Distance(leadPoint_0.LeadInArcCenterPoint, leadPoint_0.LeadInPoint);
                    CurveParameter curveParameter11 = new(leadPoint_0.LeadInArcCenterPoint, radius19, leadPoint_0.LeadInPoint, unitPoint3, (manualCuttingDirection == CommonEnums.eRotationDirection.CW) ? CommonEnums.eArc3PDirection.kCCW : CommonEnums.eArc3PDirection.kCW);
                    LineParameter lineParameter9 = new(unitPoint4, leadPoint_0.LeadOutPoint);
                    IDrawObject idrawObject_19 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter11);
                    IDrawObject idrawObject_20 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter9);
                    RectangleF rectangleF_10 = smethod_3(idrawObject_19, idrawObject_20);
                    foreach (CAMShapeTool item12 in ienumerable_0)
                    {
                        if (!smethod_11(item12.CAMShapeParam.ClosedShapeOuterLayer, rectangleF_10, curveParameter11, lineParameter9))
                        {
                            foreach (CloseShapeTool closedShapeInnerObject19 in item12.CAMShapeParam.ClosedShapeInnerObjects)
                            {
                                if (smethod_11(closedShapeInnerObject19, rectangleF_10, curveParameter11, lineParameter9))
                                {
                                    return true;
                                }
                            }
                            if (!item12.CAMShapeParam.ClosedShapeOuterLayer.BoundingBox.IntersectsWith(rectangleF_10))
                            {
                                continue;
                            }
                            if (!ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(item12.CAMShapeParam.ClosedShapeOuterLayer, curveParameter11, lineParameter9, rectangleF_10))
                            {
                                foreach (CloseShapeTool closedShapeInnerObject20 in item12.CAMShapeParam.ClosedShapeInnerObjects)
                                {
                                    if (ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(closedShapeInnerObject20, curveParameter11, lineParameter9, rectangleF_10))
                                    {
                                        return true;
                                    }
                                }
                                continue;
                            }
                            return true;
                        }
                        return true;
                    }
                }
                else if (!isLeadInAsArcSelected && isLeadOutAsArcSelected)
                {
                    LineParameter lineParameter10 = new(leadPoint_0.LeadInPoint, unitPoint3);
                    double radius20 = PointHelper.Distance(leadPoint_0.LeadOutArcCenterPoint, leadPoint_0.LeadOutPoint);
                    CurveParameter curveParameter12 = new(leadPoint_0.LeadOutArcCenterPoint, radius20, unitPoint4, leadPoint_0.LeadOutPoint, (manualCuttingDirection == CommonEnums.eRotationDirection.CW) ? CommonEnums.eArc3PDirection.kCCW : CommonEnums.eArc3PDirection.kCW);
                    IDrawObject idrawObject_21 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter10);
                    IDrawObject idrawObject_22 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter12);
                    RectangleF rectangleF_11 = smethod_3(idrawObject_21, idrawObject_22);
                    foreach (CAMShapeTool item13 in ienumerable_0)
                    {
                        if (!smethod_12(item13.CAMShapeParam.ClosedShapeOuterLayer, rectangleF_11, lineParameter10, curveParameter12))
                        {
                            foreach (CloseShapeTool closedShapeInnerObject21 in item13.CAMShapeParam.ClosedShapeInnerObjects)
                            {
                                if (smethod_12(closedShapeInnerObject21, rectangleF_11, lineParameter10, curveParameter12))
                                {
                                    return true;
                                }
                            }
                            if (!item13.CAMShapeParam.ClosedShapeOuterLayer.BoundingBox.IntersectsWith(rectangleF_11))
                            {
                                continue;
                            }
                            if (!ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(item13.CAMShapeParam.ClosedShapeOuterLayer, lineParameter10, curveParameter12, rectangleF_11))
                            {
                                foreach (CloseShapeTool closedShapeInnerObject22 in item13.CAMShapeParam.ClosedShapeInnerObjects)
                                {
                                    if (ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(closedShapeInnerObject22, lineParameter10, curveParameter12, rectangleF_11))
                                    {
                                        return true;
                                    }
                                }
                                continue;
                            }
                            return true;
                        }
                        return true;
                    }
                }
                else
                {
                    LineParameter lineParameter11 = new(leadPoint_0.LeadInPoint, unitPoint3);
                    LineParameter lineParameter12 = new(unitPoint4, leadPoint_0.LeadOutPoint);
                    IDrawObject idrawObject_23 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter11);
                    IDrawObject idrawObject_24 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter12);
                    RectangleF rectangleF_12 = smethod_3(idrawObject_23, idrawObject_24);
                    foreach (CAMShapeTool item14 in ienumerable_0)
                    {
                        if (!smethod_13(item14.CAMShapeParam.ClosedShapeOuterLayer, rectangleF_12, lineParameter11, lineParameter12))
                        {
                            foreach (CloseShapeTool closedShapeInnerObject23 in item14.CAMShapeParam.ClosedShapeInnerObjects)
                            {
                                if (smethod_13(closedShapeInnerObject23, rectangleF_12, lineParameter11, lineParameter12))
                                {
                                    return true;
                                }
                            }
                            if (!item14.CAMShapeParam.ClosedShapeOuterLayer.BoundingBox.IntersectsWith(rectangleF_12))
                            {
                                continue;
                            }
                            if (!ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(item14.CAMShapeParam.ClosedShapeOuterLayer, lineParameter11, lineParameter12, rectangleF_12))
                            {
                                foreach (CloseShapeTool closedShapeInnerObject24 in item14.CAMShapeParam.ClosedShapeInnerObjects)
                                {
                                    if (ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(closedShapeInnerObject24, lineParameter11, lineParameter12, rectangleF_12))
                                    {
                                        return true;
                                    }
                                }
                                continue;
                            }
                            return true;
                        }
                        return true;
                    }
                }
                IEnumerable<CAMShapeTool> source3 = ienumerable_0.Where((CAMShapeTool camshapeTool_0) => camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.IsPointInsideExtended(leadPoint_0.CamShape.CenterOfGravityPoint));
                if (source3.Count() > 0)
                {
                    foreach (CAMShapeTool item15 in source3.OrderBy((CAMShapeTool camshapeTool_0) => camshapeTool_0.Area()))
                    {
                        if (item15.CAMShapeParam.ClosedShapeInnerObjects.Count <= 0)
                        {
                            continue;
                        }
                        List<CloseShapeTool> list3 = item15.CAMShapeParam.ClosedShapeInnerObjects.Where((CloseShapeTool closeShapeTool2) => closeShapeTool2.IsPointInsideExtended(leadPoint_0.CamShape.CenterOfGravityPoint)).ToList();
                        if (list3.Count <= 0)
                        {
                            continue;
                        }
                        CloseShapeTool closeShapeTool_3 = list3[0];
                        if (isLeadInAsArcSelected && isLeadOutAsArcSelected)
                        {
                            double radius21 = PointHelper.Distance(leadPoint_0.LeadInArcCenterPoint, leadPoint_0.LeadInPoint);
                            CurveParameter ishapeParameter_17 = new(leadPoint_0.LeadInArcCenterPoint, radius21, leadPoint_0.LeadInPoint, unitPoint3, CommonEnums.eArc3PDirection.kCCW);
                            double radius22 = PointHelper.Distance(leadPoint_0.LeadOutArcCenterPoint, leadPoint_0.LeadOutPoint);
                            CurveParameter ishapeParameter_18 = new(leadPoint_0.LeadOutArcCenterPoint, radius22, unitPoint4, leadPoint_0.LeadOutPoint, CommonEnums.eArc3PDirection.kCCW);
                            if (ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(closeShapeTool_3, ishapeParameter_17, ishapeParameter_18))
                            {
                                return true;
                            }
                        }
                        else if (isLeadInAsArcSelected && !isLeadOutAsArcSelected)
                        {
                            double radius23 = PointHelper.Distance(leadPoint_0.LeadInArcCenterPoint, leadPoint_0.LeadInPoint);
                            CurveParameter ishapeParameter_19 = new(leadPoint_0.LeadInArcCenterPoint, radius23, leadPoint_0.LeadInPoint, unitPoint3, CommonEnums.eArc3PDirection.kCCW);
                            LineParameter ishapeParameter_20 = new(unitPoint4, leadPoint_0.LeadOutPoint);
                            if (ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(closeShapeTool_3, ishapeParameter_19, ishapeParameter_20))
                            {
                                return true;
                            }
                        }
                        else if (!isLeadInAsArcSelected && isLeadOutAsArcSelected)
                        {
                            LineParameter ishapeParameter_21 = new(leadPoint_0.LeadInPoint, unitPoint3);
                            double radius24 = PointHelper.Distance(leadPoint_0.LeadOutArcCenterPoint, leadPoint_0.LeadOutPoint);
                            CurveParameter ishapeParameter_22 = new(leadPoint_0.LeadOutArcCenterPoint, radius24, unitPoint4, leadPoint_0.LeadOutPoint, CommonEnums.eArc3PDirection.kCCW);
                            if (ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(closeShapeTool_3, ishapeParameter_21, ishapeParameter_22))
                            {
                                return true;
                            }
                        }
                        else
                        {
                            LineParameter ishapeParameter_23 = new(leadPoint_0.LeadInPoint, unitPoint3);
                            LineParameter ishapeParameter_24 = new(unitPoint4, leadPoint_0.LeadOutPoint);
                            if (ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(closeShapeTool_3, ishapeParameter_23, ishapeParameter_24))
                            {
                                return true;
                            }
                        }
                    }
                }
                return false;
            }
            if (leadPoint_0 is LastCutEdgeLeadPoint)
            {
                _ = (leadPoint_0.OriginalDrawObject as CloseShapeTool).IsOuterShape;
                UnitPoint unitPoint5 = leadPoint_0.IsLiloPointOnShapeDifferent ? leadPoint_0.LiPointOnShape : leadPoint_0.LiloPointOnShape;
                UnitPoint unitPoint6 = leadPoint_0.IsLiloPointOnShapeDifferent ? leadPoint_0.LoPointOnShape : leadPoint_0.LiloPointOnShape;
                if (isLeadInAsArcSelected && isLeadOutAsArcSelected)
                {
                    double radius25 = PointHelper.Distance(leadPoint_0.LeadInArcCenterPoint, leadPoint_0.LeadInPoint);
                    CurveParameter curveParameter13 = new(leadPoint_0.LeadInArcCenterPoint, radius25, leadPoint_0.LeadInPoint, unitPoint5, CommonEnums.eArc3PDirection.kCCW);
                    double radius26 = PointHelper.Distance(leadPoint_0.LeadOutArcCenterPoint, leadPoint_0.LeadOutPoint);
                    CurveParameter curveParameter14 = new(leadPoint_0.LeadOutArcCenterPoint, radius26, unitPoint6, leadPoint_0.LeadOutPoint, (manualCuttingDirection == CommonEnums.eRotationDirection.CW) ? CommonEnums.eArc3PDirection.kCCW : CommonEnums.eArc3PDirection.kCW);
                    IDrawObject idrawObject_25 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter13);
                    IDrawObject idrawObject_26 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter14);
                    RectangleF rectangleF_13 = smethod_3(idrawObject_25, idrawObject_26);
                    foreach (CAMShapeTool item16 in ienumerable_0)
                    {
                        if (!smethod_10(item16.CAMShapeParam.ClosedShapeOuterLayer, rectangleF_13, curveParameter13, curveParameter14))
                        {
                            foreach (CloseShapeTool closedShapeInnerObject25 in item16.CAMShapeParam.ClosedShapeInnerObjects)
                            {
                                if (smethod_10(closedShapeInnerObject25, rectangleF_13, curveParameter13, curveParameter14))
                                {
                                    return true;
                                }
                            }
                            if (!item16.CAMShapeParam.ClosedShapeOuterLayer.BoundingBox.IntersectsWith(rectangleF_13))
                            {
                                continue;
                            }
                            if (!ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(item16.CAMShapeParam.ClosedShapeOuterLayer, curveParameter13, curveParameter14, rectangleF_13))
                            {
                                foreach (CloseShapeTool closedShapeInnerObject26 in item16.CAMShapeParam.ClosedShapeInnerObjects)
                                {
                                    if (ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(closedShapeInnerObject26, curveParameter13, curveParameter14, rectangleF_13))
                                    {
                                        return true;
                                    }
                                }
                                continue;
                            }
                            return true;
                        }
                        return true;
                    }
                }
                else if (isLeadInAsArcSelected && !isLeadOutAsArcSelected)
                {
                    double radius27 = PointHelper.Distance(leadPoint_0.LeadInArcCenterPoint, leadPoint_0.LeadInPoint);
                    CurveParameter curveParameter15 = new(leadPoint_0.LeadInArcCenterPoint, radius27, leadPoint_0.LeadInPoint, unitPoint5, (manualCuttingDirection == CommonEnums.eRotationDirection.CW) ? CommonEnums.eArc3PDirection.kCCW : CommonEnums.eArc3PDirection.kCW);
                    LineParameter lineParameter13 = new(unitPoint6, leadPoint_0.LeadOutPoint);
                    IDrawObject idrawObject_27 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter15);
                    IDrawObject idrawObject_28 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter13);
                    RectangleF rectangleF_14 = smethod_3(idrawObject_27, idrawObject_28);
                    foreach (CAMShapeTool item17 in ienumerable_0)
                    {
                        if (!smethod_11(item17.CAMShapeParam.ClosedShapeOuterLayer, rectangleF_14, curveParameter15, lineParameter13))
                        {
                            foreach (CloseShapeTool closedShapeInnerObject27 in item17.CAMShapeParam.ClosedShapeInnerObjects)
                            {
                                if (smethod_11(closedShapeInnerObject27, rectangleF_14, curveParameter15, lineParameter13))
                                {
                                    return true;
                                }
                            }
                            if (!item17.CAMShapeParam.ClosedShapeOuterLayer.BoundingBox.IntersectsWith(rectangleF_14))
                            {
                                continue;
                            }
                            if (!ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(item17.CAMShapeParam.ClosedShapeOuterLayer, curveParameter15, lineParameter13, rectangleF_14))
                            {
                                foreach (CloseShapeTool closedShapeInnerObject28 in item17.CAMShapeParam.ClosedShapeInnerObjects)
                                {
                                    if (ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(closedShapeInnerObject28, curveParameter15, lineParameter13, rectangleF_14))
                                    {
                                        return true;
                                    }
                                }
                                continue;
                            }
                            return true;
                        }
                        return true;
                    }
                }
                else if (!isLeadInAsArcSelected && isLeadOutAsArcSelected)
                {
                    LineParameter lineParameter14 = new(leadPoint_0.LeadInPoint, unitPoint5);
                    double radius28 = PointHelper.Distance(leadPoint_0.LeadOutArcCenterPoint, leadPoint_0.LeadOutPoint);
                    CurveParameter curveParameter16 = new(leadPoint_0.LeadOutArcCenterPoint, radius28, unitPoint6, leadPoint_0.LeadOutPoint, (manualCuttingDirection == CommonEnums.eRotationDirection.CW) ? CommonEnums.eArc3PDirection.kCCW : CommonEnums.eArc3PDirection.kCW);
                    IDrawObject idrawObject_29 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter14);
                    IDrawObject idrawObject_30 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter16);
                    RectangleF rectangleF_15 = smethod_3(idrawObject_29, idrawObject_30);
                    foreach (CAMShapeTool item18 in ienumerable_0)
                    {
                        if (!smethod_12(item18.CAMShapeParam.ClosedShapeOuterLayer, rectangleF_15, lineParameter14, curveParameter16))
                        {
                            foreach (CloseShapeTool closedShapeInnerObject29 in item18.CAMShapeParam.ClosedShapeInnerObjects)
                            {
                                if (smethod_12(closedShapeInnerObject29, rectangleF_15, lineParameter14, curveParameter16))
                                {
                                    return true;
                                }
                            }
                            if (!item18.CAMShapeParam.ClosedShapeOuterLayer.BoundingBox.IntersectsWith(rectangleF_15))
                            {
                                continue;
                            }
                            if (!ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(item18.CAMShapeParam.ClosedShapeOuterLayer, lineParameter14, curveParameter16, rectangleF_15))
                            {
                                foreach (CloseShapeTool closedShapeInnerObject30 in item18.CAMShapeParam.ClosedShapeInnerObjects)
                                {
                                    if (ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(closedShapeInnerObject30, lineParameter14, curveParameter16, rectangleF_15))
                                    {
                                        return true;
                                    }
                                }
                                continue;
                            }
                            return true;
                        }
                        return true;
                    }
                }
                else
                {
                    LineParameter lineParameter15 = new(leadPoint_0.LeadInPoint, unitPoint5);
                    LineParameter lineParameter16 = new(unitPoint6, leadPoint_0.LeadOutPoint);
                    IDrawObject idrawObject_31 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter15);
                    IDrawObject idrawObject_32 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter16);
                    RectangleF rectangleF_16 = smethod_3(idrawObject_31, idrawObject_32);
                    foreach (CAMShapeTool item19 in ienumerable_0)
                    {
                        if (!smethod_13(item19.CAMShapeParam.ClosedShapeOuterLayer, rectangleF_16, lineParameter15, lineParameter16))
                        {
                            foreach (CloseShapeTool closedShapeInnerObject31 in item19.CAMShapeParam.ClosedShapeInnerObjects)
                            {
                                if (smethod_13(closedShapeInnerObject31, rectangleF_16, lineParameter15, lineParameter16))
                                {
                                    return true;
                                }
                            }
                            if (!item19.CAMShapeParam.ClosedShapeOuterLayer.BoundingBox.IntersectsWith(rectangleF_16))
                            {
                                continue;
                            }
                            if (!ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(item19.CAMShapeParam.ClosedShapeOuterLayer, lineParameter15, lineParameter16, rectangleF_16))
                            {
                                foreach (CloseShapeTool closedShapeInnerObject32 in item19.CAMShapeParam.ClosedShapeInnerObjects)
                                {
                                    if (ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(closedShapeInnerObject32, lineParameter15, lineParameter16, rectangleF_16))
                                    {
                                        return true;
                                    }
                                }
                                continue;
                            }
                            return true;
                        }
                        return true;
                    }
                }
                IEnumerable<CAMShapeTool> source4 = ienumerable_0.Where((CAMShapeTool camshapeTool_0) => camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.IsPointInsideExtended(leadPoint_0.CamShape.CenterOfGravityPoint));
                if (source4.Count() > 0)
                {
                    foreach (CAMShapeTool item20 in source4.OrderBy((CAMShapeTool camshapeTool_0) => camshapeTool_0.Area()))
                    {
                        if (item20.CAMShapeParam.ClosedShapeInnerObjects.Count <= 0)
                        {
                            continue;
                        }
                        List<CloseShapeTool> list4 = item20.CAMShapeParam.ClosedShapeInnerObjects.Where((CloseShapeTool closeShapeTool2) => closeShapeTool2.IsPointInsideExtended(leadPoint_0.CamShape.CenterOfGravityPoint)).ToList();
                        if (list4.Count <= 0)
                        {
                            continue;
                        }
                        CloseShapeTool closeShapeTool_4 = list4[0];
                        if (isLeadInAsArcSelected && isLeadOutAsArcSelected)
                        {
                            double radius29 = PointHelper.Distance(leadPoint_0.LeadInArcCenterPoint, leadPoint_0.LeadInPoint);
                            CurveParameter ishapeParameter_25 = new(leadPoint_0.LeadInArcCenterPoint, radius29, leadPoint_0.LeadInPoint, unitPoint5, CommonEnums.eArc3PDirection.kCCW);
                            double radius30 = PointHelper.Distance(leadPoint_0.LeadOutArcCenterPoint, leadPoint_0.LeadOutPoint);
                            CurveParameter ishapeParameter_26 = new(leadPoint_0.LeadOutArcCenterPoint, radius30, unitPoint6, leadPoint_0.LeadOutPoint, CommonEnums.eArc3PDirection.kCCW);
                            if (ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(closeShapeTool_4, ishapeParameter_25, ishapeParameter_26))
                            {
                                return true;
                            }
                        }
                        else if (isLeadInAsArcSelected && !isLeadOutAsArcSelected)
                        {
                            double radius31 = PointHelper.Distance(leadPoint_0.LeadInArcCenterPoint, leadPoint_0.LeadInPoint);
                            CurveParameter ishapeParameter_27 = new(leadPoint_0.LeadInArcCenterPoint, radius31, leadPoint_0.LeadInPoint, unitPoint5, CommonEnums.eArc3PDirection.kCCW);
                            LineParameter ishapeParameter_28 = new(unitPoint6, leadPoint_0.LeadOutPoint);
                            if (ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(closeShapeTool_4, ishapeParameter_27, ishapeParameter_28))
                            {
                                return true;
                            }
                        }
                        else if (!isLeadInAsArcSelected && isLeadOutAsArcSelected)
                        {
                            LineParameter ishapeParameter_29 = new(leadPoint_0.LeadInPoint, unitPoint5);
                            double radius32 = PointHelper.Distance(leadPoint_0.LeadOutArcCenterPoint, leadPoint_0.LeadOutPoint);
                            CurveParameter ishapeParameter_30 = new(leadPoint_0.LeadOutArcCenterPoint, radius32, unitPoint6, leadPoint_0.LeadOutPoint, CommonEnums.eArc3PDirection.kCCW);
                            if (ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(closeShapeTool_4, ishapeParameter_29, ishapeParameter_30))
                            {
                                return true;
                            }
                        }
                        else
                        {
                            LineParameter ishapeParameter_31 = new(leadPoint_0.LeadInPoint, unitPoint5);
                            LineParameter ishapeParameter_32 = new(unitPoint6, leadPoint_0.LeadOutPoint);
                            if (ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(closeShapeTool_4, ishapeParameter_31, ishapeParameter_32))
                            {
                                return true;
                            }
                        }
                    }
                }
                return false;
            }
            if (leadPoint_0 is AutoOrderedCommonCutLeadPoint)
            {
                bool isOuterLead = leadPoint_0.IsOuterLead;
                UnitPoint unitPoint7 = leadPoint_0.IsLiloPointOnShapeDifferent ? leadPoint_0.LiPointOnShape : leadPoint_0.LiloPointOnShape;
                UnitPoint unitPoint8 = leadPoint_0.IsLiloPointOnShapeDifferent ? leadPoint_0.LoPointOnShape : leadPoint_0.LiloPointOnShape;
                if (isOuterLead)
                {
                    if (isLeadInAsArcSelected && isLeadOutAsArcSelected)
                    {
                        double radius33 = PointHelper.Distance(leadPoint_0.LeadInArcCenterPoint, leadPoint_0.LeadInPoint);
                        CurveParameter curveParameter17 = new(leadPoint_0.LeadInArcCenterPoint, radius33, leadPoint_0.LeadInPoint, unitPoint7, (manualCuttingDirection == CommonEnums.eRotationDirection.CW) ? CommonEnums.eArc3PDirection.kCCW : CommonEnums.eArc3PDirection.kCW);
                        double radius34 = PointHelper.Distance(leadPoint_0.LeadOutArcCenterPoint, leadPoint_0.LeadOutPoint);
                        CurveParameter curveParameter18 = new(leadPoint_0.LeadOutArcCenterPoint, radius34, unitPoint8, leadPoint_0.LeadOutPoint, (manualCuttingDirection == CommonEnums.eRotationDirection.CW) ? CommonEnums.eArc3PDirection.kCCW : CommonEnums.eArc3PDirection.kCW);
                        IDrawObject idrawObject_33 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter17);
                        IDrawObject idrawObject_34 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter18);
                        RectangleF rectangleF_17 = smethod_3(idrawObject_33, idrawObject_34);
                        foreach (CAMShapeTool item21 in ienumerable_0)
                        {
                            if (!smethod_10(item21.CAMShapeParam.ClosedShapeOuterLayer, rectangleF_17, curveParameter17, curveParameter18))
                            {
                                foreach (CloseShapeTool closedShapeInnerObject33 in item21.CAMShapeParam.ClosedShapeInnerObjects)
                                {
                                    if (smethod_10(closedShapeInnerObject33, rectangleF_17, curveParameter17, curveParameter18))
                                    {
                                        return true;
                                    }
                                }
                                if (!item21.CAMShapeParam.ClosedShapeOuterLayer.BoundingBox.IntersectsWith(rectangleF_17))
                                {
                                    continue;
                                }
                                if (!ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(item21.CAMShapeParam.ClosedShapeOuterLayer, curveParameter17, curveParameter18, rectangleF_17))
                                {
                                    foreach (CloseShapeTool closedShapeInnerObject34 in item21.CAMShapeParam.ClosedShapeInnerObjects)
                                    {
                                        if (ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(closedShapeInnerObject34, curveParameter17, curveParameter18, rectangleF_17))
                                        {
                                            return true;
                                        }
                                    }
                                    continue;
                                }
                                return true;
                            }
                            return true;
                        }
                    }
                    else if (isLeadInAsArcSelected && !isLeadOutAsArcSelected)
                    {
                        double radius35 = PointHelper.Distance(leadPoint_0.LeadInArcCenterPoint, leadPoint_0.LeadInPoint);
                        CurveParameter curveParameter19 = new(leadPoint_0.LeadInArcCenterPoint, radius35, leadPoint_0.LeadInPoint, unitPoint7, (manualCuttingDirection == CommonEnums.eRotationDirection.CW) ? CommonEnums.eArc3PDirection.kCCW : CommonEnums.eArc3PDirection.kCW);
                        LineParameter lineParameter17 = new(unitPoint8, leadPoint_0.LeadOutPoint);
                        IDrawObject idrawObject_35 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter19);
                        IDrawObject idrawObject_36 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter17);
                        RectangleF rectangleF_18 = smethod_3(idrawObject_35, idrawObject_36);
                        foreach (CAMShapeTool item22 in ienumerable_0)
                        {
                            if (!smethod_11(item22.CAMShapeParam.ClosedShapeOuterLayer, rectangleF_18, curveParameter19, lineParameter17))
                            {
                                foreach (CloseShapeTool closedShapeInnerObject35 in item22.CAMShapeParam.ClosedShapeInnerObjects)
                                {
                                    if (smethod_11(closedShapeInnerObject35, rectangleF_18, curveParameter19, lineParameter17))
                                    {
                                        return true;
                                    }
                                }
                                if (!item22.CAMShapeParam.ClosedShapeOuterLayer.BoundingBox.IntersectsWith(rectangleF_18))
                                {
                                    continue;
                                }
                                if (!ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(item22.CAMShapeParam.ClosedShapeOuterLayer, curveParameter19, lineParameter17, rectangleF_18))
                                {
                                    foreach (CloseShapeTool closedShapeInnerObject36 in item22.CAMShapeParam.ClosedShapeInnerObjects)
                                    {
                                        if (ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(closedShapeInnerObject36, curveParameter19, lineParameter17, rectangleF_18))
                                        {
                                            return true;
                                        }
                                    }
                                    continue;
                                }
                                return true;
                            }
                            return true;
                        }
                    }
                    else if (!isLeadInAsArcSelected && isLeadOutAsArcSelected)
                    {
                        LineParameter lineParameter18 = new(leadPoint_0.LeadInPoint, unitPoint7);
                        double radius36 = PointHelper.Distance(leadPoint_0.LeadOutArcCenterPoint, leadPoint_0.LeadOutPoint);
                        CurveParameter curveParameter20 = new(leadPoint_0.LeadOutArcCenterPoint, radius36, unitPoint8, leadPoint_0.LeadOutPoint, (manualCuttingDirection == CommonEnums.eRotationDirection.CW) ? CommonEnums.eArc3PDirection.kCCW : CommonEnums.eArc3PDirection.kCW);
                        IDrawObject idrawObject_37 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter18);
                        IDrawObject idrawObject_38 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter20);
                        RectangleF rectangleF_19 = smethod_3(idrawObject_37, idrawObject_38);
                        foreach (CAMShapeTool item23 in ienumerable_0)
                        {
                            if (!smethod_12(item23.CAMShapeParam.ClosedShapeOuterLayer, rectangleF_19, lineParameter18, curveParameter20))
                            {
                                foreach (CloseShapeTool closedShapeInnerObject37 in item23.CAMShapeParam.ClosedShapeInnerObjects)
                                {
                                    if (smethod_12(closedShapeInnerObject37, rectangleF_19, lineParameter18, curveParameter20))
                                    {
                                        return true;
                                    }
                                }
                                if (!item23.CAMShapeParam.ClosedShapeOuterLayer.BoundingBox.IntersectsWith(rectangleF_19))
                                {
                                    continue;
                                }
                                if (!ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(item23.CAMShapeParam.ClosedShapeOuterLayer, lineParameter18, curveParameter20, rectangleF_19))
                                {
                                    foreach (CloseShapeTool closedShapeInnerObject38 in item23.CAMShapeParam.ClosedShapeInnerObjects)
                                    {
                                        if (ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(closedShapeInnerObject38, lineParameter18, curveParameter20, rectangleF_19))
                                        {
                                            return true;
                                        }
                                    }
                                    continue;
                                }
                                return true;
                            }
                            return true;
                        }
                    }
                    else
                    {
                        LineParameter lineParameter19 = new(leadPoint_0.LeadInPoint, unitPoint7);
                        LineParameter lineParameter20 = new(unitPoint8, leadPoint_0.LeadOutPoint);
                        IDrawObject idrawObject_39 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter19);
                        IDrawObject idrawObject_40 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter20);
                        RectangleF rectangleF_20 = smethod_3(idrawObject_39, idrawObject_40);
                        foreach (CAMShapeTool item24 in ienumerable_0)
                        {
                            if (!smethod_13(item24.CAMShapeParam.ClosedShapeOuterLayer, rectangleF_20, lineParameter19, lineParameter20))
                            {
                                foreach (CloseShapeTool closedShapeInnerObject39 in item24.CAMShapeParam.ClosedShapeInnerObjects)
                                {
                                    if (smethod_13(closedShapeInnerObject39, rectangleF_20, lineParameter19, lineParameter20))
                                    {
                                        return true;
                                    }
                                }
                                if (!item24.CAMShapeParam.ClosedShapeOuterLayer.BoundingBox.IntersectsWith(rectangleF_20))
                                {
                                    continue;
                                }
                                if (!ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(item24.CAMShapeParam.ClosedShapeOuterLayer, lineParameter19, lineParameter20, rectangleF_20))
                                {
                                    foreach (CloseShapeTool closedShapeInnerObject40 in item24.CAMShapeParam.ClosedShapeInnerObjects)
                                    {
                                        if (ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(closedShapeInnerObject40, lineParameter19, lineParameter20, rectangleF_20))
                                        {
                                            return true;
                                        }
                                    }
                                    continue;
                                }
                                return true;
                            }
                            return true;
                        }
                    }
                    IEnumerable<CAMShapeTool> source5 = ienumerable_0.Where((CAMShapeTool camshapeTool_0) => camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.IsPointInsideExtended(leadPoint_0.CamShape.CenterOfGravityPoint));
                    if (source5.Count() > 0)
                    {
                        foreach (CAMShapeTool item25 in source5.OrderBy((CAMShapeTool camshapeTool_0) => camshapeTool_0.Area()))
                        {
                            if (item25.CAMShapeParam.ClosedShapeInnerObjects.Count <= 0)
                            {
                                continue;
                            }
                            List<CloseShapeTool> list5 = item25.CAMShapeParam.ClosedShapeInnerObjects.Where((CloseShapeTool closeShapeTool2) => closeShapeTool2.IsPointInsideExtended(leadPoint_0.CamShape.CenterOfGravityPoint)).ToList();
                            if (list5.Count <= 0)
                            {
                                continue;
                            }
                            CloseShapeTool closeShapeTool_5 = list5[0];
                            if (isLeadInAsArcSelected && isLeadOutAsArcSelected)
                            {
                                double radius37 = PointHelper.Distance(leadPoint_0.LeadInArcCenterPoint, leadPoint_0.LeadInPoint);
                                CurveParameter ishapeParameter_33 = new(leadPoint_0.LeadInArcCenterPoint, radius37, leadPoint_0.LeadInPoint, unitPoint7, CommonEnums.eArc3PDirection.kCCW);
                                double radius38 = PointHelper.Distance(leadPoint_0.LeadOutArcCenterPoint, leadPoint_0.LeadOutPoint);
                                CurveParameter ishapeParameter_34 = new(leadPoint_0.LeadOutArcCenterPoint, radius38, unitPoint8, leadPoint_0.LeadOutPoint, CommonEnums.eArc3PDirection.kCCW);
                                if (ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(closeShapeTool_5, ishapeParameter_33, ishapeParameter_34))
                                {
                                    return true;
                                }
                            }
                            else if (isLeadInAsArcSelected && !isLeadOutAsArcSelected)
                            {
                                double radius39 = PointHelper.Distance(leadPoint_0.LeadInArcCenterPoint, leadPoint_0.LeadInPoint);
                                CurveParameter ishapeParameter_35 = new(leadPoint_0.LeadInArcCenterPoint, radius39, leadPoint_0.LeadInPoint, unitPoint7, CommonEnums.eArc3PDirection.kCCW);
                                LineParameter ishapeParameter_36 = new(unitPoint8, leadPoint_0.LeadOutPoint);
                                if (ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(closeShapeTool_5, ishapeParameter_35, ishapeParameter_36))
                                {
                                    return true;
                                }
                            }
                            else if (!isLeadInAsArcSelected && isLeadOutAsArcSelected)
                            {
                                LineParameter ishapeParameter_37 = new(leadPoint_0.LeadInPoint, unitPoint7);
                                double radius40 = PointHelper.Distance(leadPoint_0.LeadOutArcCenterPoint, leadPoint_0.LeadOutPoint);
                                CurveParameter ishapeParameter_38 = new(leadPoint_0.LeadOutArcCenterPoint, radius40, unitPoint8, leadPoint_0.LeadOutPoint, CommonEnums.eArc3PDirection.kCCW);
                                if (ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(closeShapeTool_5, ishapeParameter_37, ishapeParameter_38))
                                {
                                    return true;
                                }
                            }
                            else
                            {
                                LineParameter ishapeParameter_39 = new(leadPoint_0.LeadInPoint, unitPoint7);
                                LineParameter ishapeParameter_40 = new(unitPoint8, leadPoint_0.LeadOutPoint);
                                if (ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(closeShapeTool_5, ishapeParameter_39, ishapeParameter_40))
                                {
                                    return true;
                                }
                            }
                        }
                    }
                    return false;
                }
            }
            else if (leadPoint_0 is MicroJointLeadPoint)
            {
                bool isOuterShape = (leadPoint_0.OriginalDrawObject as CloseShapeTool).IsOuterShape;
                UnitPoint unitPoint9 = leadPoint_0.IsLiloPointOnShapeDifferent ? leadPoint_0.LiPointOnShape : leadPoint_0.LiloPointOnShape;
                UnitPoint unitPoint10 = leadPoint_0.IsLiloPointOnShapeDifferent ? leadPoint_0.LoPointOnShape : leadPoint_0.LiloPointOnShape;
                if (isOuterShape)
                {
                    if (isLeadInAsArcSelected && isLeadOutAsArcSelected)
                    {
                        double radius41 = PointHelper.Distance(leadPoint_0.LeadInArcCenterPoint, leadPoint_0.LeadInPoint);
                        CurveParameter curveParameter21 = new(leadPoint_0.LeadInArcCenterPoint, radius41, leadPoint_0.LeadInPoint, unitPoint9, (manualCuttingDirection == CommonEnums.eRotationDirection.CW) ? CommonEnums.eArc3PDirection.kCCW : CommonEnums.eArc3PDirection.kCW);
                        double radius42 = PointHelper.Distance(leadPoint_0.LeadOutArcCenterPoint, leadPoint_0.LeadOutPoint);
                        CurveParameter curveParameter22 = new(leadPoint_0.LeadOutArcCenterPoint, radius42, unitPoint10, leadPoint_0.LeadOutPoint, (manualCuttingDirection == CommonEnums.eRotationDirection.CW) ? CommonEnums.eArc3PDirection.kCCW : CommonEnums.eArc3PDirection.kCW);
                        IDrawObject idrawObject_41 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter21);
                        IDrawObject idrawObject_42 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter22);
                        RectangleF rectangleF_21 = smethod_3(idrawObject_41, idrawObject_42);
                        foreach (CAMShapeTool item26 in ienumerable_0)
                        {
                            if (!smethod_10(item26.CAMShapeParam.ClosedShapeOuterLayer, rectangleF_21, curveParameter21, curveParameter22))
                            {
                                foreach (CloseShapeTool closedShapeInnerObject41 in item26.CAMShapeParam.ClosedShapeInnerObjects)
                                {
                                    if (smethod_10(closedShapeInnerObject41, rectangleF_21, curveParameter21, curveParameter22))
                                    {
                                        return true;
                                    }
                                }
                                if (!item26.CAMShapeParam.ClosedShapeOuterLayer.BoundingBox.IntersectsWith(rectangleF_21))
                                {
                                    continue;
                                }
                                if (!ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(item26.CAMShapeParam.ClosedShapeOuterLayer, curveParameter21, curveParameter22, rectangleF_21))
                                {
                                    foreach (CloseShapeTool closedShapeInnerObject42 in item26.CAMShapeParam.ClosedShapeInnerObjects)
                                    {
                                        if (ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(closedShapeInnerObject42, curveParameter21, curveParameter22, rectangleF_21))
                                        {
                                            return true;
                                        }
                                    }
                                    continue;
                                }
                                return true;
                            }
                            return true;
                        }
                    }
                    else if (isLeadInAsArcSelected && !isLeadOutAsArcSelected)
                    {
                        double radius43 = PointHelper.Distance(leadPoint_0.LeadInArcCenterPoint, leadPoint_0.LeadInPoint);
                        CurveParameter curveParameter23 = new(leadPoint_0.LeadInArcCenterPoint, radius43, leadPoint_0.LeadInPoint, unitPoint9, (manualCuttingDirection == CommonEnums.eRotationDirection.CW) ? CommonEnums.eArc3PDirection.kCCW : CommonEnums.eArc3PDirection.kCW);
                        LineParameter lineParameter21 = new(unitPoint10, leadPoint_0.LeadOutPoint);
                        IDrawObject idrawObject_43 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter23);
                        IDrawObject idrawObject_44 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter21);
                        RectangleF rectangleF_22 = smethod_3(idrawObject_43, idrawObject_44);
                        foreach (CAMShapeTool item27 in ienumerable_0)
                        {
                            if (!smethod_11(item27.CAMShapeParam.ClosedShapeOuterLayer, rectangleF_22, curveParameter23, lineParameter21))
                            {
                                foreach (CloseShapeTool closedShapeInnerObject43 in item27.CAMShapeParam.ClosedShapeInnerObjects)
                                {
                                    if (smethod_11(closedShapeInnerObject43, rectangleF_22, curveParameter23, lineParameter21))
                                    {
                                        return true;
                                    }
                                }
                                if (!item27.CAMShapeParam.ClosedShapeOuterLayer.BoundingBox.IntersectsWith(rectangleF_22))
                                {
                                    continue;
                                }
                                if (!ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(item27.CAMShapeParam.ClosedShapeOuterLayer, curveParameter23, lineParameter21, rectangleF_22))
                                {
                                    foreach (CloseShapeTool closedShapeInnerObject44 in item27.CAMShapeParam.ClosedShapeInnerObjects)
                                    {
                                        if (ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(closedShapeInnerObject44, curveParameter23, lineParameter21, rectangleF_22))
                                        {
                                            return true;
                                        }
                                    }
                                    continue;
                                }
                                return true;
                            }
                            return true;
                        }
                    }
                    else if (!isLeadInAsArcSelected && isLeadOutAsArcSelected)
                    {
                        LineParameter lineParameter22 = new(leadPoint_0.LeadInPoint, unitPoint9);
                        double radius44 = PointHelper.Distance(leadPoint_0.LeadOutArcCenterPoint, leadPoint_0.LeadOutPoint);
                        CurveParameter curveParameter24 = new(leadPoint_0.LeadOutArcCenterPoint, radius44, unitPoint10, leadPoint_0.LeadOutPoint, (manualCuttingDirection == CommonEnums.eRotationDirection.CW) ? CommonEnums.eArc3PDirection.kCCW : CommonEnums.eArc3PDirection.kCW);
                        IDrawObject idrawObject_45 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter22);
                        IDrawObject idrawObject_46 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter24);
                        RectangleF rectangleF_23 = smethod_3(idrawObject_45, idrawObject_46);
                        foreach (CAMShapeTool item28 in ienumerable_0)
                        {
                            if (!smethod_12(item28.CAMShapeParam.ClosedShapeOuterLayer, rectangleF_23, lineParameter22, curveParameter24))
                            {
                                foreach (CloseShapeTool closedShapeInnerObject45 in item28.CAMShapeParam.ClosedShapeInnerObjects)
                                {
                                    if (smethod_12(closedShapeInnerObject45, rectangleF_23, lineParameter22, curveParameter24))
                                    {
                                        return true;
                                    }
                                }
                                if (!item28.CAMShapeParam.ClosedShapeOuterLayer.BoundingBox.IntersectsWith(rectangleF_23))
                                {
                                    continue;
                                }
                                if (!ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(item28.CAMShapeParam.ClosedShapeOuterLayer, lineParameter22, curveParameter24, rectangleF_23))
                                {
                                    foreach (CloseShapeTool closedShapeInnerObject46 in item28.CAMShapeParam.ClosedShapeInnerObjects)
                                    {
                                        if (ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(closedShapeInnerObject46, lineParameter22, curveParameter24, rectangleF_23))
                                        {
                                            return true;
                                        }
                                    }
                                    continue;
                                }
                                return true;
                            }
                            return true;
                        }
                    }
                    else
                    {
                        LineParameter lineParameter23 = new(leadPoint_0.LeadInPoint, unitPoint9);
                        LineParameter lineParameter24 = new(unitPoint10, leadPoint_0.LeadOutPoint);
                        IDrawObject idrawObject_47 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter23);
                        IDrawObject idrawObject_48 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter24);
                        RectangleF rectangleF_24 = smethod_3(idrawObject_47, idrawObject_48);
                        foreach (CAMShapeTool item29 in ienumerable_0)
                        {
                            if (!smethod_13(item29.CAMShapeParam.ClosedShapeOuterLayer, rectangleF_24, lineParameter23, lineParameter24))
                            {
                                foreach (CloseShapeTool closedShapeInnerObject47 in item29.CAMShapeParam.ClosedShapeInnerObjects)
                                {
                                    if (smethod_13(closedShapeInnerObject47, rectangleF_24, lineParameter23, lineParameter24))
                                    {
                                        return true;
                                    }
                                }
                                if (!item29.CAMShapeParam.ClosedShapeOuterLayer.BoundingBox.IntersectsWith(rectangleF_24))
                                {
                                    continue;
                                }
                                if (!ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(item29.CAMShapeParam.ClosedShapeOuterLayer, lineParameter23, lineParameter24, rectangleF_24))
                                {
                                    foreach (CloseShapeTool closedShapeInnerObject48 in item29.CAMShapeParam.ClosedShapeInnerObjects)
                                    {
                                        if (ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(closedShapeInnerObject48, lineParameter23, lineParameter24, rectangleF_24))
                                        {
                                            return true;
                                        }
                                    }
                                    continue;
                                }
                                return true;
                            }
                            return true;
                        }
                    }
                    IEnumerable<CAMShapeTool> source6 = ienumerable_0.Where((CAMShapeTool camshapeTool_0) => camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.IsPointInsideExtended(leadPoint_0.CamShape.CenterOfGravityPoint));
                    if (source6.Count() > 0)
                    {
                        foreach (CAMShapeTool item30 in source6.OrderBy((CAMShapeTool camshapeTool_0) => camshapeTool_0.Area()))
                        {
                            if (item30.CAMShapeParam.ClosedShapeInnerObjects.Count <= 0)
                            {
                                continue;
                            }
                            List<CloseShapeTool> list6 = item30.CAMShapeParam.ClosedShapeInnerObjects.Where((CloseShapeTool closeShapeTool2) => closeShapeTool2.IsPointInsideExtended(leadPoint_0.CamShape.CenterOfGravityPoint)).ToList();
                            if (list6.Count <= 0)
                            {
                                continue;
                            }
                            CloseShapeTool closeShapeTool_6 = list6[0];
                            if (isLeadInAsArcSelected && isLeadOutAsArcSelected)
                            {
                                double radius45 = PointHelper.Distance(leadPoint_0.LeadInArcCenterPoint, leadPoint_0.LeadInPoint);
                                CurveParameter ishapeParameter_41 = new(leadPoint_0.LeadInArcCenterPoint, radius45, leadPoint_0.LeadInPoint, unitPoint9, CommonEnums.eArc3PDirection.kCCW);
                                double radius46 = PointHelper.Distance(leadPoint_0.LeadOutArcCenterPoint, leadPoint_0.LeadOutPoint);
                                CurveParameter ishapeParameter_42 = new(leadPoint_0.LeadOutArcCenterPoint, radius46, unitPoint10, leadPoint_0.LeadOutPoint, CommonEnums.eArc3PDirection.kCCW);
                                if (ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(closeShapeTool_6, ishapeParameter_41, ishapeParameter_42))
                                {
                                    return true;
                                }
                            }
                            else if (isLeadInAsArcSelected && !isLeadOutAsArcSelected)
                            {
                                double radius47 = PointHelper.Distance(leadPoint_0.LeadInArcCenterPoint, leadPoint_0.LeadInPoint);
                                CurveParameter ishapeParameter_43 = new(leadPoint_0.LeadInArcCenterPoint, radius47, leadPoint_0.LeadInPoint, unitPoint9, CommonEnums.eArc3PDirection.kCCW);
                                LineParameter ishapeParameter_44 = new(unitPoint10, leadPoint_0.LeadOutPoint);
                                if (ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(closeShapeTool_6, ishapeParameter_43, ishapeParameter_44))
                                {
                                    return true;
                                }
                            }
                            else if (!isLeadInAsArcSelected && isLeadOutAsArcSelected)
                            {
                                LineParameter ishapeParameter_45 = new(leadPoint_0.LeadInPoint, unitPoint9);
                                double radius48 = PointHelper.Distance(leadPoint_0.LeadOutArcCenterPoint, leadPoint_0.LeadOutPoint);
                                CurveParameter ishapeParameter_46 = new(leadPoint_0.LeadOutArcCenterPoint, radius48, unitPoint10, leadPoint_0.LeadOutPoint, CommonEnums.eArc3PDirection.kCCW);
                                if (ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(closeShapeTool_6, ishapeParameter_45, ishapeParameter_46))
                                {
                                    return true;
                                }
                            }
                            else
                            {
                                LineParameter ishapeParameter_47 = new(leadPoint_0.LeadInPoint, unitPoint9);
                                LineParameter ishapeParameter_48 = new(unitPoint10, leadPoint_0.LeadOutPoint);
                                if (ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(closeShapeTool_6, ishapeParameter_47, ishapeParameter_48))
                                {
                                    return true;
                                }
                            }
                        }
                    }
                    return false;
                }
            }
            RectangleF rectangleF_25 = RectangleF.Empty;
            if (leadPoint_0.OriginalDrawObject is CloseShapeTool closeShapeTool)
            {
                rectangleF_25 = closeShapeTool.CurrentLocation;
            }
            List<CAMShapeTool> list7 = ienumerable_0.Where((CAMShapeTool camshapeTool_0) => rectangleF_25.Contains(camshapeTool_0.BoundingBox)).ToList();
            if (list7.Count > 0)
            {
                if (isLeadInAsArcSelected2 && isLeadOutAsArcSelected2)
                {
                    double radius49 = PointHelper.Distance(leadPoint_0.LeadInArcCenterPoint, leadPoint_0.LeadInPoint);
                    CurveParameter ishapeParameter_49 = new(leadPoint_0.LeadInArcCenterPoint, radius49, leadPoint_0.LeadInPoint, leadPoint_0.LiloPointOnShape, (manualCuttingDirection != CommonEnums.eRotationDirection.CW) ? CommonEnums.eArc3PDirection.kCCW : CommonEnums.eArc3PDirection.kCW);
                    double radius50 = PointHelper.Distance(leadPoint_0.LeadOutArcCenterPoint, leadPoint_0.LeadOutPoint);
                    CurveParameter ishapeParameter_50 = new(leadPoint_0.LeadOutArcCenterPoint, radius50, leadPoint_0.LiloPointOnShape, leadPoint_0.LeadOutPoint, (manualCuttingDirection != CommonEnums.eRotationDirection.CW) ? CommonEnums.eArc3PDirection.kCCW : CommonEnums.eArc3PDirection.kCW);
                    foreach (CAMShapeTool item31 in list7)
                    {
                        if (ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(item31.CAMShapeParam.ClosedShapeOuterLayer, ishapeParameter_49, ishapeParameter_50))
                        {
                            return true;
                        }
                    }
                }
                else if (isLeadInAsArcSelected2 && !isLeadOutAsArcSelected2)
                {
                    double radius51 = PointHelper.Distance(leadPoint_0.LeadInArcCenterPoint, leadPoint_0.LeadInPoint);
                    CurveParameter ishapeParameter_51 = new(leadPoint_0.LeadInArcCenterPoint, radius51, leadPoint_0.LeadInPoint, leadPoint_0.LiloPointOnShape, (manualCuttingDirection != CommonEnums.eRotationDirection.CW) ? CommonEnums.eArc3PDirection.kCCW : CommonEnums.eArc3PDirection.kCW);
                    LineParameter ishapeParameter_52 = new(leadPoint_0.LiloPointOnShape, leadPoint_0.LeadOutPoint);
                    foreach (CAMShapeTool item32 in list7)
                    {
                        if (ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(item32.CAMShapeParam.ClosedShapeOuterLayer, ishapeParameter_51, ishapeParameter_52))
                        {
                            return true;
                        }
                    }
                }
                else if (!isLeadInAsArcSelected2 && isLeadOutAsArcSelected2)
                {
                    LineParameter ishapeParameter_53 = new(leadPoint_0.LeadInPoint, leadPoint_0.LiloPointOnShape);
                    double radius52 = PointHelper.Distance(leadPoint_0.LeadOutArcCenterPoint, leadPoint_0.LeadOutPoint);
                    CurveParameter ishapeParameter_54 = new(leadPoint_0.LeadOutArcCenterPoint, radius52, leadPoint_0.LiloPointOnShape, leadPoint_0.LeadOutPoint, (manualCuttingDirection != CommonEnums.eRotationDirection.CW) ? CommonEnums.eArc3PDirection.kCCW : CommonEnums.eArc3PDirection.kCW);
                    foreach (CAMShapeTool item33 in list7)
                    {
                        if (ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(item33.CAMShapeParam.ClosedShapeOuterLayer, ishapeParameter_53, ishapeParameter_54))
                        {
                            return true;
                        }
                    }
                }
                else
                {
                    LineParameter ishapeParameter_55 = new(leadPoint_0.LeadInPoint, leadPoint_0.LiloPointOnShape);
                    LineParameter ishapeParameter_56 = new(leadPoint_0.LiloPointOnShape, leadPoint_0.LeadOutPoint);
                    foreach (CAMShapeTool item34 in list7)
                    {
                        if (ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(item34.CAMShapeParam.ClosedShapeOuterLayer, ishapeParameter_55, ishapeParameter_56))
                        {
                            return true;
                        }
                    }
                }
            }
            return false;
        }

        private static RectangleF smethod_3(IDrawObject idrawObject_0, IDrawObject idrawObject_1)
        {
            double num = 0.001;
            List<IDrawObject> list = new();
            list.Add(idrawObject_0);
            list.Add(idrawObject_1);
            RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(list);
            bool flag = boundingRectangle.Width.EqualsInPrecision4(0.0);
            bool flag2 = boundingRectangle.Height.EqualsInPrecision4(0.0);
            if ((flag && flag2) || (!flag && !flag2))
            {
                return boundingRectangle;
            }
            if (flag)
            {
                boundingRectangle.Width = num;
            }
            if (flag2)
            {
                boundingRectangle.Height = num;
            }
            return boundingRectangle;
        }

        private static bool IsLeadIntersectWithShape(IShapeParameter leadShapeParameter, List<IShapeParameter> lstShapeParameters, UnitPoint leadInOutPoint)
        {
            double tolerance = 0.01;
            if (leadShapeParameter is CurveParameter)
            {
                foreach (IShapeParameter lstShapeParameter in lstShapeParameters)
                {
                    if (lstShapeParameter is LightLineParameter)
                    {
                        LightLineParameter line = (LightLineParameter)lstShapeParameter;
                        CurveParameter curveParameter = (CurveParameter)leadShapeParameter;
                        LightCurveParameter curve = new(curveParameter.CenterPoint.XWhole, curveParameter.CenterPoint.YWhole, curveParameter.Radius, curveParameter.StartPoint.XWhole, curveParameter.StartPoint.YWhole, curveParameter.EndPoint.XWhole, curveParameter.EndPoint.YWhole, curveParameter.StartAngle, curveParameter.EndAngle, curveParameter.Direction);
                        UnitPoint iP = UnitPoint.Null;
                        UnitPoint iP2 = UnitPoint.Null;
                        switch (ShapeIntersectionHelperExtended.CurveLineIntersectionExtended(curve, line, tolerance, ref iP, ref iP2))
                        {
                            case 1:
                                if (!smethod_4(iP, leadInOutPoint))
                                {
                                    return true;
                                }
                                break;
                            case 2:
                                if (!smethod_4(iP, leadInOutPoint) || !smethod_4(iP2, leadInOutPoint))
                                {
                                    return true;
                                }
                                break;
                        }
                    }
                    else
                    {
                        if (!(lstShapeParameter is LightCurveParameter))
                        {
                            continue;
                        }
                        LightCurveParameter first = (LightCurveParameter)lstShapeParameter;
                        CurveParameter curveParameter2 = (CurveParameter)leadShapeParameter;
                        LightCurveParameter second = new(curveParameter2.CenterPoint.XWhole, curveParameter2.CenterPoint.YWhole, curveParameter2.Radius, curveParameter2.StartPoint.XWhole, curveParameter2.StartPoint.YWhole, curveParameter2.EndPoint.XWhole, curveParameter2.EndPoint.YWhole, curveParameter2.StartAngle, curveParameter2.EndAngle, curveParameter2.Direction);
                        UnitPoint iP3 = UnitPoint.Null;
                        UnitPoint iP4 = UnitPoint.Null;
                        UnitPoint ciP = UnitPoint.Null;
                        UnitPoint ciP2 = UnitPoint.Null;
                        switch (ShapeIntersectionHelperExtended.CurveCurveIntersectionExtended(first, second, tolerance, ref iP3, ref iP4, ref ciP, ref ciP2))
                        {
                            case 1:
                                if (!smethod_4(iP3, leadInOutPoint))
                                {
                                    return true;
                                }
                                break;
                            case 2:
                                if (!smethod_4(iP3, leadInOutPoint) || !smethod_4(iP4, leadInOutPoint))
                                {
                                    return true;
                                }
                                break;
                        }
                    }
                }
            }
            if (leadShapeParameter is LineParameter)
            {
                foreach (IShapeParameter lstShapeParameter2 in lstShapeParameters)
                {
                    if (lstShapeParameter2 is LightLineParameter)
                    {
                        LineParameter lineParameter = (LineParameter)leadShapeParameter;
                        LightLineParameter lightLineParameter = (LightLineParameter)lstShapeParameter2;
                        UnitPoint unitPoint_ = LineHelper.LinesIntersectPoint(lineParameter.StartPoint, lineParameter.EndPoint, new UnitPoint(lightLineParameter.X1, lightLineParameter.Y1), new UnitPoint(lightLineParameter.X2, lightLineParameter.Y2));
                        if (!unitPoint_.IsEmpty && !smethod_4(unitPoint_, leadInOutPoint))
                        {
                            return true;
                        }
                    }
                    else
                    {
                        if (!(lstShapeParameter2 is LightCurveParameter))
                        {
                            continue;
                        }
                        LineParameter lineParameter2 = (LineParameter)leadShapeParameter;
                        LightLineParameter line2 = new(lineParameter2.StartPoint.XWhole, lineParameter2.StartPoint.YWhole, lineParameter2.EndPoint.XWhole, lineParameter2.EndPoint.YWhole);
                        LightCurveParameter curve2 = (LightCurveParameter)lstShapeParameter2;
                        UnitPoint iP5 = UnitPoint.Null;
                        UnitPoint iP6 = UnitPoint.Null;
                        switch (ShapeIntersectionHelperExtended.CurveLineIntersectionExtended(curve2, line2, tolerance, ref iP5, ref iP6))
                        {
                            case 1:
                                if (!smethod_4(iP5, leadInOutPoint))
                                {
                                    return true;
                                }
                                break;
                            case 2:
                                if (!smethod_4(iP5, leadInOutPoint) || !smethod_4(iP6, leadInOutPoint))
                                {
                                    return true;
                                }
                                break;
                        }
                    }
                }
            }
            return false;
        }

        private static bool smethod_4(UnitPoint unitPoint_0, UnitPoint unitPoint_1)
        {
            if (unitPoint_0.IsEmpty)
            {
                return true;
            }
            double double_ = 0.01;
            double double_2 = 0.1;
            bool result;
            if (!(result = CircleHelper.PointInPoint(unitPoint_0, unitPoint_1, double_)))
            {
                result = CircleHelper.PointInPoint(unitPoint_0, unitPoint_1, double_2);
            }
            return result;
        }

        private static bool smethod_5(CloseShapeTool closeShapeTool_0, IShapeParameter ishapeParameter_0, IShapeParameter ishapeParameter_1, UnitPoint unitPoint_0, bool bool_0, bool bool_1)
        {
            List<IShapeParameter> list = new();
            if (closeShapeTool_0.IsCircle)
            {
                list.Add(closeShapeTool_0.CloseShapeParam.DrawingObjects[0].ShapeParam);
            }
            else
            {
                list = closeShapeTool_0.LineCurvesLight;
            }
            if (bool_0 && bool_1)
            {
                if (!IsLeadIntersectWithShape(ishapeParameter_0, list, unitPoint_0))
                {
                    return IsLeadIntersectWithShape(ishapeParameter_1, list, unitPoint_0);
                }
                return true;
            }
            if (bool_0 && !bool_1)
            {
                return IsLeadIntersectWithShape(ishapeParameter_0, list, unitPoint_0);
            }
            if (!bool_0 && bool_1)
            {
                return IsLeadIntersectWithShape(ishapeParameter_1, list, unitPoint_0);
            }
            return false;
        }

        private static bool smethod_6(CloseShapeTool closeShapeTool_0, IShapeParameter ishapeParameter_0, IShapeParameter ishapeParameter_1, UnitPoint unitPoint_0, UnitPoint unitPoint_1, bool bool_0, bool bool_1)
        {
            List<IShapeParameter> list = new();
            if (closeShapeTool_0.IsCircle)
            {
                list.Add(closeShapeTool_0.CloseShapeParam.DrawingObjects[0].ShapeParam);
            }
            else
            {
                list = closeShapeTool_0.LineCurvesLight;
            }
            if (bool_0 && bool_1)
            {
                if (!IsLeadIntersectWithShape(ishapeParameter_0, list, unitPoint_0))
                {
                    return IsLeadIntersectWithShape(ishapeParameter_1, list, unitPoint_1);
                }
                return true;
            }
            if (bool_0 && !bool_1)
            {
                return IsLeadIntersectWithShape(ishapeParameter_0, list, unitPoint_0);
            }
            if (!bool_0 && bool_1)
            {
                return IsLeadIntersectWithShape(ishapeParameter_1, list, unitPoint_1);
            }
            return false;
        }

        public static bool IsValidForSharpCornerLeadGeneration(CloseShapeTool closeShapeTool_0, int int_0, int int_1)
        {
            int num = (int_0 - 1) % int_1;
            int index = (int_0 + 1) % int_1;
            if (num < 0)
            {
                num += int_1;
            }
            if (closeShapeTool_0.CloseShapeParam.DrawingObjects[num] is LineTool && closeShapeTool_0.CloseShapeParam.DrawingObjects[index] is LineTool)
            {
                LineTool lineTool = closeShapeTool_0.CloseShapeParam.DrawingObjects[num] as LineTool;
                LineTool lineTool2 = closeShapeTool_0.CloseShapeParam.DrawingObjects[index] as LineTool;
                if (Math.Abs(lineTool.LineParam.Angle % 180.0 - lineTool2.LineParam.Angle % 180.0) < 1.0)
                {
                    return false;
                }
                UnitPoint unitPoint = LineHelper.FindApparentIntersectPoint(lineTool, lineTool2, bool_0: true, bool_1: true);
                if (!unitPoint.IsNaN)
                {
                    return !unitPoint.IsNull;
                }
                return false;
            }
            return false;
        }

        private static bool smethod_10(CloseShapeTool closeShapeTool_0, RectangleF rectangleF_0, CurveParameter curveParameter_0, CurveParameter curveParameter_1)
        {
            if (!smethod_14(closeShapeTool_0))
            {
                return false;
            }
            CloseShapeTool bottomBevelCloseShape = closeShapeTool_0.BottomBevelCloseShape;
            if (!bottomBevelCloseShape.BoundingBox.IntersectsWith(rectangleF_0))
            {
                return false;
            }
            if (ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(bottomBevelCloseShape, curveParameter_0, curveParameter_1, rectangleF_0))
            {
                return true;
            }
            return false;
        }

        private static bool smethod_11(CloseShapeTool closeShapeTool_0, RectangleF rectangleF_0, CurveParameter curveParameter_0, LineParameter lineParameter_0)
        {
            if (!smethod_14(closeShapeTool_0))
            {
                return false;
            }
            CloseShapeTool bottomBevelCloseShape = closeShapeTool_0.BottomBevelCloseShape;
            if (!bottomBevelCloseShape.BoundingBox.IntersectsWith(rectangleF_0))
            {
                return false;
            }
            if (ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(bottomBevelCloseShape, curveParameter_0, lineParameter_0, rectangleF_0))
            {
                return true;
            }
            return false;
        }

        private static bool smethod_12(CloseShapeTool closeShapeTool_0, RectangleF rectangleF_0, LineParameter lineParameter_0, CurveParameter curveParameter_0)
        {
            if (!smethod_14(closeShapeTool_0))
            {
                return false;
            }
            CloseShapeTool bottomBevelCloseShape = closeShapeTool_0.BottomBevelCloseShape;
            if (!bottomBevelCloseShape.BoundingBox.IntersectsWith(rectangleF_0))
            {
                return false;
            }
            if (ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(bottomBevelCloseShape, lineParameter_0, curveParameter_0, rectangleF_0))
            {
                return true;
            }
            return false;
        }

        private static bool smethod_13(CloseShapeTool closeShapeTool_0, RectangleF rectangleF_0, LineParameter lineParameter_0, LineParameter lineParameter_1)
        {
            if (!smethod_14(closeShapeTool_0))
            {
                return false;
            }
            CloseShapeTool bottomBevelCloseShape = closeShapeTool_0.BottomBevelCloseShape;
            if (!bottomBevelCloseShape.BoundingBox.IntersectsWith(rectangleF_0))
            {
                return false;
            }
            if (ShapeIntersectionRemovalHelper.LeadPointCloseShapeIntersectsOnly(bottomBevelCloseShape, lineParameter_0, lineParameter_1, rectangleF_0))
            {
                return true;
            }
            return false;
        }

        private static bool smethod_14(CloseShapeTool closeShapeTool_0)
        {
            if (!BevelShapeHelper.HasBevelCloseShape(closeShapeTool_0, BevelCuttingType.Bottom))
            {
                return false;
            }
            if (ShapeIntersectionRemovalHelper.CheckIntersectionForBothCloseShapes(closeShapeTool_0))
            {
                return false;
            }
            return true;
        }

    }
}
