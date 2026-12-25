using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.CAM.DrawingDialogs;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Canvases;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Diagnostics;
using System;
using System.Collections.Generic;
using System.Linq;
using SteelsFab.CadCam.CAM.Lead;

namespace SteelsFab.CadCam.CAM.Toolpaths
{
    internal static class CAxisHelper
    {
        private static bool bool_0 = true;

        private static bool bool_1;

        private static CAMShapeTool? camshapeTool_0;

        public static List<IDrawObject> CalculateCAxis(List<IDrawObject> list0, BevelCuttingType bevelCuttingType0, bool bool2, CommonEnums.ERotationDirection eRotationDirection0, ref bool bool3, bool bool4 = false, bool bool5 = true)
        {
            ArgumentNullException.ThrowIfNull(list0);
            bool flag = false;
            if (bool2 && eRotationDirection0 == CommonEnums.ERotationDirection.CCW)
            {
                flag = true;
            }
            else if (!bool2 && eRotationDirection0 == CommonEnums.ERotationDirection.CW)
            {
                flag = true;
            }
            bool2 = eRotationDirection0 == CommonEnums.ERotationDirection.CW;
            if (bool4)
            {
                return CalculateCAxisForEdges(list0, bevelCuttingType0, bool2, ref bool3, bool5);
            }
            double num = 0.0;
            double num2 = 0.0;
            double num3 = 0.0;
            double num4 = 0.0;
            double num5 = 0.0;
            bool flag2 = true;
            bool flag3 = true;
            bool flag4 = false;
            int num6 = (bevelCuttingType0 != BevelCuttingType.Top) ? 1 : 0;
            if (flag)
            {
                num6 = (bevelCuttingType0 == BevelCuttingType.Top) ? 1 : 0;
            }
            int num7 = bool2 ? 2 : 3;
            num = (num7 != 2) ? 0.0 : 360.0;
            CommonEnums.EArc3PDirection eArc3PDirection = CommonEnums.EArc3PDirection.kCW;
            list0 = Smethod25(bool2, list0);
            list0 = Smethod26(list0);
            List<IDrawObject> list = [];
            bool flag5 = true;
            list = Smethod6(list0);
            List<IDrawObject> list2 = [];
            IDrawObject drawObject = list0[0];
            int num8 = 0;
            while (true)
            {
                if (num8 < list0.Count)
                {
                    IDrawObject edge = list0[num8];
                    if (!flag5 || list.IsNullOrEmpty() || !list.Exists(idrawObject_0 => idrawObject_0 == edge))
                    {
                        switch (edge.ObjectType)
                        {
                            case CommonEnums.EShape.Curve:
                                {
                                    flag4 = false;
                                    CurveTool curveTool = (CurveTool)edge;
                                    num4 = curveTool.CurveParam.StartAngle;
                                    num5 = curveTool.CurveParam.EndAngle;
                                    eArc3PDirection = curveTool.CurveParam.Direction;
                                    break;
                                }
                            case CommonEnums.EShape.Line:
                                {
                                    flag4 = true;
                                    double angle = ((LineTool)edge).LineParam.Angle;
                                    num4 = angle;
                                    num5 = angle;
                                    num4 += 180 - (num6 * 180);
                                    num5 += 180 - (num6 * 180);
                                    if (num4 >= 359.9)
                                    {
                                        num4 -= 360.0;
                                    }
                                    num5 = num4;
                                    break;
                                }
                            case CommonEnums.EShape.Circle:
                                flag4 = false;
                                num4 = 0.0;
                                num5 = 360.0;
                                eArc3PDirection = (eRotationDirection0 != CommonEnums.ERotationDirection.CW) ? CommonEnums.EArc3PDirection.kCCW : CommonEnums.EArc3PDirection.kCW;
                                break;
                            case CommonEnums.EShape.Arc:
                                {
                                    flag4 = false;
                                    ArcTool arcTool = (ArcTool)edge;
                                    num4 = arcTool.ArcParam.StartAngle;
                                    num5 = arcTool.ArcParam.EndAngle;
                                    eArc3PDirection = arcTool.ArcParam.Direction;
                                    break;
                                }
                            case CommonEnums.EShape.Rectangle or CommonEnums.EShape.Ellipse or
                                CommonEnums.EShape.PolyLine or CommonEnums.EShape.Polygon or
                                CommonEnums.EShape.Text or CommonEnums.EShape.ClosedShape or
                                CommonEnums.EShape.LeadInLeadOut or CommonEnums.EShape.CAMShape or
                                CommonEnums.EShape.CuttingTool or CommonEnums.EShape.Arc2 or
                                CommonEnums.EShape.Arc3 or CommonEnums.EShape.BezierCurve or
                                CommonEnums.EShape.PolyBezierCurve or CommonEnums.EShape.Remnant or
                                CommonEnums.EShape.Dimension or CommonEnums.EShape.Insert or
                                CommonEnums.EShape.Spline or CommonEnums.EShape.MText or
                                CommonEnums.EShape.RectangleUsingHeightWidth or
                                CommonEnums.EShape.RectangleUsingStartPointEndPoint or
                                CommonEnums.EShape.LineUsingInputDialog or
                                CommonEnums.EShape.CircleUsingInputDialog or
                                CommonEnums.EShape.PolygonUsingInputDialog or
                                CommonEnums.EShape.EllipseUsingInputDialog or CommonEnums.EShape.ErrorTool or
                                CommonEnums.EShape.Point or CommonEnums.EShape.Oval or
                                CommonEnums.EShape.RadiusSlot or CommonEnums.EShape.CommonCutGuide or
                                CommonEnums.EShape.CommonCutLeadGuide or
                                CommonEnums.EShape.CommonCutLeadDirectionGuide or CommonEnums.EShape.JoinTool or
                                CommonEnums.EShape.Square or CommonEnums.EShape.EquilateralTriangle or
                                CommonEnums.EShape.Triangle or CommonEnums.EShape.IrregularShape or
                                CommonEnums.EShape.Image or CommonEnums.EShape.TextMark:
                            default:
                                break;
                        }
                        if (!flag4)
                        {
                            if (eRotationDirection0 == CommonEnums.ERotationDirection.CCW)
                            {
                                switch (eArc3PDirection)
                                {
                                    case CommonEnums.EArc3PDirection.kCW:
                                        if (num5 > num4)
                                        {
                                            num4 = ((num4 * Math.PI / 180.0) + (Math.PI * 2.0)) * 180.0 / Math.PI;
                                        }
                                        num4 += 90 - (num6 * 180);
                                        num5 += 90 - (num6 * 180);
                                        break;
                                    case CommonEnums.EArc3PDirection.kCCW:
                                        if (num5 < num4)
                                        {
                                            num5 = ((num5 * Math.PI / 180.0) + (Math.PI * 2.0)) * 180.0 / Math.PI;
                                        }
                                        num4 += 270 - (num6 * 180);
                                        num5 += 270 - (num6 * 180);
                                        break;
                                    default:
                                        break;
                                }
                            }
                            else
                            {
                                switch (eArc3PDirection)
                                {
                                    case CommonEnums.EArc3PDirection.kCW:
                                        if (num5 > num4)
                                        {
                                            num4 = ((num4 * Math.PI / 180.0) + (Math.PI * 2.0)) * 180.0 / Math.PI;
                                        }
                                        num4 += 90 - (num6 * 180);
                                        num5 += 90 - (num6 * 180);
                                        break;
                                    case CommonEnums.EArc3PDirection.kCCW:
                                        if (num5 < num4)
                                        {
                                            num5 = ((num5 * Math.PI / 180.0) + (Math.PI * 2.0)) * 180.0 / Math.PI;
                                        }
                                        num4 -= 90 - (num6 * 180);
                                        num5 -= 90 - (num6 * 180);
                                        break;
                                    default:
                                        break;
                                }
                            }
                            if (num4 < 0.0 && num5 < 0.0)
                            {
                                num4 += 360.0;
                                num5 += 360.0;
                            }
                            if ((num4 >= 360.0 && num5 >= 360.0) || (num4 >= 267.0 && num5 >= 450.0) || (num4 >= 450.0 && num5 >= 267.0))
                            {
                                num4 -= 360.0;
                                num5 -= 360.0;
                            }
                        }
                        num2 = num4.Round(1);
                        num3 = num5.Round(1);
                        num5 -= num4;
                        double value = num4 - num;
                        double value2 = num4 + 360.0 - num;
                        double value3 = num4 - 360.0 - num;
                        if (Math.Abs(value) <= Math.Abs(value2) && Math.Abs(value) <= Math.Abs(value3))
                        {
                            num = num4;
                        }
                        else if (Math.Abs(value2) <= Math.Abs(value) && Math.Abs(value2) <= Math.Abs(value3))
                        {
                            num = num4 + 360.0;
                        }
                        else if (Math.Abs(value3) <= Math.Abs(value) && Math.Abs(value3) <= Math.Abs(value2))
                        {
                            num = num4 - 360.0;
                        }
                        num4 = num;
                        if (list0.Count == 1)
                        {
                            if (num4 >= -90.0 && num4 <= 450.0 && num5 >= -90.0 && num5 <= 450.0)
                            {
                                num2 = num4;
                            }
                        }
                        else
                        {
                            num2 = num4;
                        }
                        num = num4 + num5;
                        num5 = num;
                        if (list0.Count == 1)
                        {
                            if (num4 >= -90.0 && num4 <= 450.0 && num5 >= -90.0 && num5 <= 450.0)
                            {
                                num3 = num5;
                                num2 = num4;
                            }
                        }
                        else
                        {
                            num3 = num5;
                        }
                        bool flag6;
                        if ((flag6 = Smethod2(num2, num3)) && !flag4 && !list2.Exists(idrawObject_0 => idrawObject_0 == edge) && edge.OperationMode.Mode == CommonEnums.EOperationMode.Cutting)
                        {
                            switch (edge.ObjectType)
                            {
                                case CommonEnums.EShape.Curve:
                                    {
                                        CurveTool curveTool2 = (CurveTool)edge;
                                        List<CurveTool>? list4 = ArcHelper.BreakCurveAtBisectionalAngle(curveTool2);
                                        if (list4 != null)
                                        {
                                            list0.InsertRange(num8, list4);
                                            _ = list0.Remove(curveTool2);
                                            list2.AddRange(list4);
                                            num8 = -1;
                                            num = (num7 != 2) ? 0.0 : 360.0;
                                            if (drawObject == edge)
                                            {
                                                drawObject = list4.First();
                                            }
                                            goto IL_07f8;
                                        }
                                        break;
                                    }
                                case CommonEnums.EShape.Arc:
                                    {
                                        ArcTool arcTool2 = (ArcTool)edge;
                                        IReadOnlyList<ArcTool>? list3 = ArcHelper.BreakArcAtBisectionalAngle(arcTool2);
                                        if (list3 != null)
                                        {
                                            list0.InsertRange(num8, list3);
                                            _ = list0.Remove(arcTool2);
                                            list2.AddRange(list3);
                                            num8 = -1;
                                            num = (num7 != 2) ? 0.0 : 360.0;
                                            if (drawObject == edge)
                                            {
                                                drawObject = list3[0];
                                            }
                                            goto IL_07f8;
                                        }
                                        break;
                                    }
                                case CommonEnums.EShape.Line or CommonEnums.EShape.Circle or
                                    CommonEnums.EShape.Rectangle or CommonEnums.EShape.Ellipse or
                                    CommonEnums.EShape.PolyLine or CommonEnums.EShape.Polygon or
                                    CommonEnums.EShape.Text or CommonEnums.EShape.ClosedShape or
                                    CommonEnums.EShape.LeadInLeadOut or CommonEnums.EShape.CAMShape or
                                    CommonEnums.EShape.CuttingTool or CommonEnums.EShape.Arc2 or
                                    CommonEnums.EShape.Arc3 or CommonEnums.EShape.BezierCurve or
                                    CommonEnums.EShape.PolyBezierCurve or CommonEnums.EShape.Remnant or
                                    CommonEnums.EShape.Dimension or CommonEnums.EShape.Insert or
                                    CommonEnums.EShape.Spline or CommonEnums.EShape.MText or
                                    CommonEnums.EShape.RectangleUsingHeightWidth or
                                    CommonEnums.EShape.RectangleUsingStartPointEndPoint or
                                    CommonEnums.EShape.LineUsingInputDialog or
                                    CommonEnums.EShape.CircleUsingInputDialog or
                                    CommonEnums.EShape.PolygonUsingInputDialog or
                                    CommonEnums.EShape.EllipseUsingInputDialog or CommonEnums.EShape.ErrorTool or
                                    CommonEnums.EShape.Point or CommonEnums.EShape.Oval or
                                    CommonEnums.EShape.RadiusSlot or CommonEnums.EShape.CommonCutGuide or
                                    CommonEnums.EShape.CommonCutLeadGuide or
                                    CommonEnums.EShape.CommonCutLeadDirectionGuide or CommonEnums.EShape.JoinTool or
                                    CommonEnums.EShape.Square or CommonEnums.EShape.EquilateralTriangle or
                                    CommonEnums.EShape.Triangle or CommonEnums.EShape.IrregularShape or
                                    CommonEnums.EShape.Image or CommonEnums.EShape.TextMark:
                                default:
                                    break;
                            }
                        }
                        if (!bool5 && flag6)
                        {
                            (edge.ShapeParam.Bevel ?? throw new UnreachableException("Bevel has no value.")).CAxisStartAngle = num2.Round(1);
                            edge.ShapeParam.Bevel.CAxisEndAngle = num3.Round(1);
                            bool3 = true;
                            return list0;
                        }
                        if (bool5 && flag6)
                        {
                            if (flag2)
                            {
                                flag2 = false;
                            }
                            else if (list0[0] == drawObject)
                            {
                                break;
                            }
                            if (flag3)
                            {
                                num = (num7 != 2) ? 0.0 : 360.0;
                                List<IDrawObject> list5 = Smethod4(list0);
                                list0 = list5;
                                num8 = -1;
                                goto IL_07f8;
                            }
                        }
                        (edge.ShapeParam.Bevel ?? throw new UnreachableException("Bevel has no value.")).CAxisStartAngle = num2.Round(1);
                        edge.ShapeParam.Bevel.CAxisEndAngle = num3.Round(1);
                    }
                    goto IL_07f8;
                }
                if (flag5)
                {
                    SetCAxisForIngoredObjects(list0, list);
                }
                return list0;
            IL_07f8:
                num8++;
            }
            flag3 = false;
            bool3 = true;
            return list0;
        }

        public static List<IDrawObject> CalculateCAxisForEdges(List<IDrawObject> list0, BevelCuttingType bevelCuttingType0, bool bool2, ref bool bool3, bool bool4 = true, double double0 = -1.0)
        {
            ArgumentNullException.ThrowIfNull(list0);
            list0 = Smethod25(bool2, list0);
            list0 = Smethod26(list0);
            bool flag = true;
            List<IDrawObject> list = [];
            list = Smethod6(list0);
            IDrawObject drawObject = list0[0];
            bool flag2 = false;
            bool flag3 = false;
            CommonEnums.EArc3PDirection eArc3PDirection_ = (!bool2) ? CommonEnums.EArc3PDirection.kCCW : CommonEnums.EArc3PDirection.kCW;
            double double_1 = bool2 ? 360.0 : 0.0;
            List<IDrawObject> list2 = [];
            int num = 0;
            while (true)
            {
                if (num < list0.Count)
                {
                    bool bool_5 = false;
                    bool bool_6 = false;
                    IDrawObject edge = list0[num];
                    if (!flag || list.IsNullOrEmpty() || !list.Exists(idrawObject_0 => idrawObject_0 == edge))
                    {
                        CommonEnums.EArc3PDirection eArc3PDirection_2 = CommonEnums.EArc3PDirection.kCW;
                        switch (edge.ObjectType)
                        {
                            case CommonEnums.EShape.Curve:
                                eArc3PDirection_2 = ((CurveTool)edge).CurveParam.Direction;
                                break;
                            case CommonEnums.EShape.Line:
                                eArc3PDirection_2 = (!bool2) ? CommonEnums.EArc3PDirection.kCCW : CommonEnums.EArc3PDirection.kCW;
                                break;
                            case CommonEnums.EShape.Arc:
                                eArc3PDirection_2 = ((ArcTool)edge).ArcParam.Direction;
                                break;
                            case CommonEnums.EShape.Circle or CommonEnums.EShape.Rectangle or
                                CommonEnums.EShape.Ellipse or CommonEnums.EShape.PolyLine or
                                CommonEnums.EShape.Polygon or CommonEnums.EShape.Text or
                                CommonEnums.EShape.ClosedShape or CommonEnums.EShape.LeadInLeadOut or
                                CommonEnums.EShape.CAMShape or CommonEnums.EShape.CuttingTool or
                                CommonEnums.EShape.Arc2 or CommonEnums.EShape.Arc3 or
                                CommonEnums.EShape.BezierCurve or CommonEnums.EShape.PolyBezierCurve or
                                CommonEnums.EShape.Remnant or CommonEnums.EShape.Dimension or
                                CommonEnums.EShape.Insert or CommonEnums.EShape.Spline or CommonEnums.EShape.MText or
                                CommonEnums.EShape.RectangleUsingHeightWidth or
                                CommonEnums.EShape.RectangleUsingStartPointEndPoint or
                                CommonEnums.EShape.LineUsingInputDialog or
                                CommonEnums.EShape.CircleUsingInputDialog or
                                CommonEnums.EShape.PolygonUsingInputDialog or
                                CommonEnums.EShape.EllipseUsingInputDialog or CommonEnums.EShape.ErrorTool or
                                CommonEnums.EShape.Point or CommonEnums.EShape.Oval or
                                CommonEnums.EShape.RadiusSlot or CommonEnums.EShape.CommonCutGuide or
                                CommonEnums.EShape.CommonCutLeadGuide or
                                CommonEnums.EShape.CommonCutLeadDirectionGuide or CommonEnums.EShape.JoinTool or
                                CommonEnums.EShape.Square or CommonEnums.EShape.EquilateralTriangle or
                                CommonEnums.EShape.Triangle or CommonEnums.EShape.IrregularShape or
                                CommonEnums.EShape.Image or CommonEnums.EShape.TextMark:
                            default:
                                break;
                        }
                        if (!Smethod0(edge, bevelCuttingType0, eArc3PDirection_, eArc3PDirection_2, bool4, list2, ref double_1, ref bool_5, ref bool_6, double0))
                        {
                            if (bool_6)
                            {
                                switch (edge.ObjectType)
                                {
                                    case CommonEnums.EShape.Curve:
                                        {
                                            CurveTool curveTool = (CurveTool)edge;
                                            List<CurveTool>? list4 = ArcHelper.BreakCurveAtBisectionalAngle(curveTool);
                                            if (list4 != null)
                                            {
                                                list0.InsertRange(num, list4);
                                                _ = list0.Remove(curveTool);
                                                list2.AddRange(list4);
                                            }
                                            break;
                                        }
                                    case CommonEnums.EShape.Arc:
                                        {
                                            ArcTool arcTool = (ArcTool)edge;
                                            IReadOnlyList<ArcTool>? list3 = ArcHelper.BreakArcAtBisectionalAngle(arcTool);
                                            if (list3 != null)
                                            {
                                                list0.InsertRange(num, list3);
                                                _ = list0.Remove(arcTool);
                                                list2.AddRange(list3);
                                            }
                                            break;
                                        }
                                    case CommonEnums.EShape.Line or CommonEnums.EShape.Circle or
                                        CommonEnums.EShape.Rectangle or CommonEnums.EShape.Ellipse or
                                        CommonEnums.EShape.PolyLine or CommonEnums.EShape.Polygon or
                                        CommonEnums.EShape.Text or CommonEnums.EShape.ClosedShape or
                                        CommonEnums.EShape.LeadInLeadOut or CommonEnums.EShape.CAMShape or
                                        CommonEnums.EShape.CuttingTool or CommonEnums.EShape.Arc2 or
                                        CommonEnums.EShape.Arc3 or CommonEnums.EShape.BezierCurve or
                                        CommonEnums.EShape.PolyBezierCurve or CommonEnums.EShape.Remnant or
                                        CommonEnums.EShape.Dimension or CommonEnums.EShape.Insert or
                                        CommonEnums.EShape.Spline or CommonEnums.EShape.MText or
                                        CommonEnums.EShape.RectangleUsingHeightWidth or
                                        CommonEnums.EShape.RectangleUsingStartPointEndPoint or
                                        CommonEnums.EShape.LineUsingInputDialog or
                                        CommonEnums.EShape.CircleUsingInputDialog or
                                        CommonEnums.EShape.PolygonUsingInputDialog or
                                        CommonEnums.EShape.EllipseUsingInputDialog or CommonEnums.EShape.ErrorTool or
                                        CommonEnums.EShape.Point or CommonEnums.EShape.Oval or
                                        CommonEnums.EShape.RadiusSlot or CommonEnums.EShape.CommonCutGuide or
                                        CommonEnums.EShape.CommonCutLeadGuide or
                                        CommonEnums.EShape.CommonCutLeadDirectionGuide or
                                        CommonEnums.EShape.JoinTool or CommonEnums.EShape.Square or
                                        CommonEnums.EShape.EquilateralTriangle or CommonEnums.EShape.Triangle or
                                        CommonEnums.EShape.IrregularShape or CommonEnums.EShape.Image or
                                        CommonEnums.EShape.TextMark:
                                    default:
                                        break;
                                }
                                if (!bool_5)
                                {
                                    num = -1;
                                    goto IL_0211;
                                }
                            }
                            if (!bool4 && bool_5)
                            {
                                bool3 = true;
                                return list0;
                            }
                            if (bool_5)
                            {
                                if (flag3)
                                {
                                    flag3 = false;
                                }
                                else
                                {
                                    if (list0[0] == drawObject)
                                    {
                                        break;
                                    }
                                    if (bool_6 && !flag2)
                                    {
                                        flag2 = true;
                                    }
                                }
                                if (flag2)
                                {
                                    List<IDrawObject> list5 = Smethod4(list0);
                                    list0 = list5;
                                    num = -1;
                                }
                            }
                        }
                    }
                    goto IL_0211;
                }
                if (flag)
                {
                    SetCAxisForIngoredObjects(list0, list);
                }
                return list0;
            IL_0211:
                num++;
            }
            flag2 = false;
            bool3 = true;
            return list0;
        }

        private static bool Smethod0(IDrawObject idrawObject_0, BevelCuttingType bevelCuttingType_0, CommonEnums.EArc3PDirection eArc3PDirection_0, CommonEnums.EArc3PDirection eArc3PDirection_1, bool bool_2, List<IDrawObject> list_0, ref double double_0, ref bool bool_3, ref bool bool_4, double double_1 = -1.0)
        {
            bool_2 = true;
            double num = 0.0;
            double num2 = 0.0;
            double num3 = 0.0;
            double num4 = 0.0;
            bool flag = false;
            int num5 = (bevelCuttingType_0 != BevelCuttingType.Top) ? 1 : 0;
            if (double_1 != -1.0)
            {
                double_0 = double_1;
            }
            switch (idrawObject_0.ObjectType)
            {
                case CommonEnums.EShape.Curve:
                    {
                        flag = false;
                        CurveTool curveTool = (CurveTool)idrawObject_0;
                        num3 = curveTool.CurveParam.StartAngle;
                        num4 = curveTool.CurveParam.EndAngle;
                        eArc3PDirection_1 = curveTool.CurveParam.Direction;
                        break;
                    }
                case CommonEnums.EShape.Line:
                    {
                        flag = true;
                        double angle = ((LineTool)idrawObject_0).LineParam.Angle;
                        num3 = angle;
                        num4 = angle;
                        num3 += 180 - (num5 * 180);
                        num4 += 180 - (num5 * 180);
                        if (num3 >= 359.9)
                        {
                            num3 -= 360.0;
                        }
                        num4 = num3;
                        break;
                    }
                case CommonEnums.EShape.Arc:
                    {
                        flag = false;
                        ArcTool arcTool = (ArcTool)idrawObject_0;
                        num3 = arcTool.ArcParam.StartAngle;
                        num4 = arcTool.ArcParam.EndAngle;
                        eArc3PDirection_1 = arcTool.ArcParam.Direction;
                        break;
                    }
                case CommonEnums.EShape.Circle or CommonEnums.EShape.Rectangle or CommonEnums.EShape.Ellipse or
                    CommonEnums.EShape.PolyLine or CommonEnums.EShape.Polygon or CommonEnums.EShape.Text or
                    CommonEnums.EShape.ClosedShape or CommonEnums.EShape.LeadInLeadOut or
                    CommonEnums.EShape.CAMShape or CommonEnums.EShape.CuttingTool or CommonEnums.EShape.Arc2 or
                    CommonEnums.EShape.Arc3 or CommonEnums.EShape.BezierCurve or CommonEnums.EShape.PolyBezierCurve or
                    CommonEnums.EShape.Remnant or CommonEnums.EShape.Dimension or CommonEnums.EShape.Insert or
                    CommonEnums.EShape.Spline or CommonEnums.EShape.MText or
                    CommonEnums.EShape.RectangleUsingHeightWidth or
                    CommonEnums.EShape.RectangleUsingStartPointEndPoint or CommonEnums.EShape.LineUsingInputDialog or
                    CommonEnums.EShape.CircleUsingInputDialog or CommonEnums.EShape.PolygonUsingInputDialog or
                    CommonEnums.EShape.EllipseUsingInputDialog or CommonEnums.EShape.ErrorTool or
                    CommonEnums.EShape.Point or CommonEnums.EShape.Oval or CommonEnums.EShape.RadiusSlot or
                    CommonEnums.EShape.CommonCutGuide or CommonEnums.EShape.CommonCutLeadGuide or
                    CommonEnums.EShape.CommonCutLeadDirectionGuide or CommonEnums.EShape.JoinTool or
                    CommonEnums.EShape.Square or CommonEnums.EShape.EquilateralTriangle or
                    CommonEnums.EShape.Triangle or CommonEnums.EShape.IrregularShape or CommonEnums.EShape.Image or
                    CommonEnums.EShape.TextMark:
                default:
                    break;
            }
            if (!flag)
            {
                if (eArc3PDirection_0 == CommonEnums.EArc3PDirection.kCCW)
                {
                    switch (eArc3PDirection_1)
                    {
                        case CommonEnums.EArc3PDirection.kCW:
                            if (num4 > num3)
                            {
                                num3 = ((num3 * Math.PI / 180.0) + (Math.PI * 2.0)) * 180.0 / Math.PI;
                            }
                            num3 += 90 - (num5 * 180);
                            num4 += 90 - (num5 * 180);
                            break;
                        case CommonEnums.EArc3PDirection.kCCW:
                            if (num4 < num3)
                            {
                                num4 = ((num4 * Math.PI / 180.0) + (Math.PI * 2.0)) * 180.0 / Math.PI;
                            }
                            num3 += 270 - (num5 * 180);
                            num4 += 270 - (num5 * 180);
                            break;
                        default:
                            break;
                    }
                }
                else
                {
                    switch (eArc3PDirection_1)
                    {
                        case CommonEnums.EArc3PDirection.kCW:
                            if (num4 > num3)
                            {
                                num3 = ((num3 * Math.PI / 180.0) + (Math.PI * 2.0)) * 180.0 / Math.PI;
                            }
                            num3 += 90 - (num5 * 180);
                            num4 += 90 - (num5 * 180);
                            break;
                        case CommonEnums.EArc3PDirection.kCCW:
                            if (num4 < num3)
                            {
                                num4 = ((num4 * Math.PI / 180.0) + (Math.PI * 2.0)) * 180.0 / Math.PI;
                            }
                            num3 -= 90 - (num5 * 180);
                            num4 -= 90 - (num5 * 180);
                            break;
                        default:
                            break;
                    }
                }
                if (num3 < 0.0 && num4 < 0.0)
                {
                    num3 += 360.0;
                    num4 += 360.0;
                }
                if ((num3 >= 360.0 && num4 >= 360.0) || (num3 >= 267.0 && num4 >= 450.0) || (num3 >= 450.0 && num4 >= 267.0))
                {
                    num3 -= 360.0;
                    num4 -= 360.0;
                }
            }
            num = num3.Round(1);
            num2 = num4.Round(1);
            num4 -= num3;
            double value = num3 - double_0;
            double value2 = num3 + 360.0 - double_0;
            double value3 = num3 - 360.0 - double_0;
            if (Math.Abs(value) <= Math.Abs(value2) && Math.Abs(value) <= Math.Abs(value3))
            {
                double_0 = num3;
            }
            else if (Math.Abs(value2) <= Math.Abs(value) && Math.Abs(value2) <= Math.Abs(value3))
            {
                double_0 = num3 + 360.0;
            }
            else if (Math.Abs(value3) <= Math.Abs(value) && Math.Abs(value3) <= Math.Abs(value2))
            {
                double_0 = num3 - 360.0;
            }
            num3 = double_0;
            if (num3 >= -90.0 && num3 <= 450.0 && num3 + num4 >= -90.0 && num3 + num4 <= 450.0)
            {
                num = num3;
            }
            double_0 = num3 + num4;
            num4 = double_0;
            if (num3 >= -90.0 && num3 <= 450.0 && num4 >= -90.0 && num4 <= 450.0)
            {
                num2 = num4;
                num = num3;
            }
            bool flag2 = Smethod2(num, num2);
            if (bool_2 && flag2)
            {
                bool_4 = false;
                bool_3 = true;
                if (!flag && !list_0.Exists(drawObject => drawObject == idrawObject_0))
                {
                    bool_4 = true;
                    bool_3 = false;
                }
                return false;
            }
            if (idrawObject_0.ShapeParam.Bevel != null)
            {
                idrawObject_0.ShapeParam.Bevel.CAxisStartAngle = num.Round(1);
                idrawObject_0.ShapeParam.Bevel.CAxisEndAngle = num2.Round(1);
            }
            return true;
        }

        public static void SetCAxisForIngoredObjects(IList<IDrawObject> list0, IReadOnlyList<IDrawObject> list1)
        {
            if (list1.IsNullOrEmpty())
            {
                return;
            }
            ArgumentNullException.ThrowIfNull(list0);
            foreach (IDrawObject item in list1)
            {
                if (item.ShapeParam.Bevel == null)
                {
                    continue;
                }
                IDrawObject? drawObject = ShapeHelper.GetPreviousNonLoopShape(item, list0, bool_0: false);
                IDrawObject? drawObject2 = ShapeHelper.GetNextNonLoopShape(item, list0, bool_0: false);
                if (drawObject != null && drawObject2 != null && drawObject.ShapeParam.Bevel != null && drawObject2.ShapeParam.Bevel != null)
                {
                    if (item.ObjectType == CommonEnums.EShape.Line)
                    {
                        item.ShapeParam.Bevel.CAxisStartAngle = drawObject.ShapeParam.Bevel.CAxisEndAngle;
                        item.ShapeParam.Bevel.CAxisEndAngle = drawObject2.ShapeParam.Bevel.CAxisStartAngle;
                    }
                    else if (item.ObjectType == CommonEnums.EShape.Curve)
                    {
                        item.ShapeParam.Bevel.CAxisStartAngle = drawObject.ShapeParam.Bevel.CAxisEndAngle;
                        item.ShapeParam.Bevel.CAxisEndAngle = drawObject2.ShapeParam.Bevel.CAxisStartAngle;
                    }
                    else if (item.ObjectType == CommonEnums.EShape.Arc)
                    {
                        item.ShapeParam.Bevel.CAxisStartAngle = drawObject.ShapeParam.Bevel.CAxisEndAngle;
                        item.ShapeParam.Bevel.CAxisEndAngle = drawObject2.ShapeParam.Bevel.CAxisStartAngle;
                    }
                }
            }
        }

        private static bool Smethod2(double double_0, double double_1, int int_0 = 1)
        {
            if (Configuration.GetConfiguration().IsNewTorch)
            {
                return false;
            }
            bool result;
            if (!(result = Smethod_3(double_0, int_0)))
            {
                result = Smethod_3(double_1, int_0);
            }
            return result;
        }

        internal static bool Smethod_3(double double_0, int int_0 = 1)
        {
            return double_0.GreaterThanInPrecision(450.0, int_0) || double_0.LessThanInPrecision(-90.0, int_0);
        }

        private static List<IDrawObject> Smethod4(List<IDrawObject> list_0)
        {
            List<IDrawObject> list = [];
            if (list_0.Count == 0)
            {
                return list_0;
            }
            list.Add(list_0.Last());
            if (list_0.Count == 1)
            {
                return list;
            }
            for (int i = 0; i < list_0.Count - 1; i++)
            {
                list.Add(list_0[i]);
            }
            return list;
        }

        public static bool GetCAxisStatus()
        {
            return bool_0;
        }

        public static void SetCAxisStatus(bool bool2)
        {
            bool_0 = bool2;
        }

        public static void SetInvalidCAxisWarningMessageStatus()
        {
            bool_1 = true;
        }

        public static void SetInvalidShape(CAMShapeTool? camshapeTool1)
        {
            camshapeTool_0 ??= camshapeTool1;
        }

        public static void ShowInvalidCAxisWarningMessage(CommonCanvas canvas)
        {
            if (!bool_1)
            {
                return;
            }

            bool_1 = false;
            CAMShapeTool? shape = camshapeTool_0;
            camshapeTool_0 = null;
            ArgumentNullException.ThrowIfNull(canvas);
            bool fillShape = canvas.ConfigurationSettings.IsFillPartsWithColor;
            if (canvas.PresentInvalidCAxisWarning is { } present)
            {
                void DisplayWarning()
                {
                    _ = present(new InvalidCAxisWarning(fillShape, shape));
                }

                if (CommonCanvas.Dispatcher.CheckAccess())
                {
                    DisplayWarning();
                }
                else
                {
                    CommonCanvas.Dispatcher.Post(DisplayWarning);
                }

                return;
            }

            using OverrideCursor cursor = new(canvas, Avalonia.Input.StandardCursorType.Arrow);
            DialogHelper.ShowAvaloniaDialog(canvas.GetOwnerWindow(), new FrmInvalidCAxisMessageBox(fillShape, shape));
        }

        public static void ReCalculateCAxis(BevelLeadPoint bevelLeadPoint0)
        {
            ArgumentNullException.ThrowIfNull(bevelLeadPoint0);
            if (bevelLeadPoint0.DrawObjects != null && bevelLeadPoint0.DrawObjects.Count != 0 && bevelLeadPoint0.Type != BevelCuttingType.Side)
            {
                Smethod5(bevelLeadPoint0, bevelLeadPoint0.Type, bevelLeadPoint0.CuttingDirection, bevelLeadPoint0.RequireOriginalSideCloseShape().IsOuterShape);
            }
        }

        public static void ReCalculateCAxis(LastCutEdgeLeadPoint lastCutEdgeLeadPoint0)
        {
            ArgumentNullException.ThrowIfNull(lastCutEdgeLeadPoint0);
            if (lastCutEdgeLeadPoint0.DrawObjects != null && lastCutEdgeLeadPoint0.DrawObjects.Count != 0 && lastCutEdgeLeadPoint0.Type != BevelCuttingType.Side)
            {
                Smethod5(lastCutEdgeLeadPoint0, lastCutEdgeLeadPoint0.Type, lastCutEdgeLeadPoint0.CuttingDirection, lastCutEdgeLeadPoint0.RequireOriginalSideCloseShape().IsOuterShape);
            }
        }

        private static void Smethod5(LeadPoint leadPoint_0, BevelCuttingType bevelCuttingType_0, CommonEnums.ERotationDirection eRotationDirection_0, bool bool_2)
        {
            List<IDrawObject> list = leadPoint_0.DrawObjects.CloneWithSameId();
            bool bool_3 = false;
            List<IDrawObject> list2 = CalculateCAxis(list, bevelCuttingType_0, bool_2, eRotationDirection_0, ref bool_3, bool4: true);
            if (list2 != null)
            {
                leadPoint_0.DrawObjects = list2;
                leadPoint_0.ApplySideTransitionBevels();
            }
        }

        private static List<IDrawObject> Smethod6(List<IDrawObject> list_0)
        {
            List<IDrawObject> list = [];
            if (!LoopHelper.HasLoops(list_0))
            {
                return list;
            }
            List<List<IDrawObject>> loops = LoopHelper.GetLoops(list_0);
            foreach (List<IDrawObject> item in loops)
            {
                if (item.Count == 3)
                {
                    list.Add(item[1]);
                }
                else if (item.Count == 5)
                {
                    list.Add(item[2]);
                }
            }
            return list;
        }

        public static void UpdateCAxisAngles(LeadPoint? leadPoint0)
        {
            if (leadPoint0 != null)
            {
                if (leadPoint0.LeadInObject != null && leadPoint0.RequireLeadInObject().ShapeParam.Bevel != null)
                {
                    (leadPoint0.RequireLeadInObject().ShapeParam.Bevel ?? throw new UnreachableException("Bevel has no value.")).CAxisStartAngle = leadPoint0.LeadInCAxisStartAngle;
                    (leadPoint0.RequireLeadInObject().ShapeParam.Bevel ?? throw new UnreachableException("Bevel has no value.")).CAxisEndAngle = leadPoint0.LeadInCAxisEndAngle;
                }
                if (leadPoint0.LeadOutObject != null && leadPoint0.RequireLeadOutObject().ShapeParam.Bevel != null)
                {
                    (leadPoint0.RequireLeadOutObject().ShapeParam.Bevel ?? throw new UnreachableException("Bevel has no value.")).CAxisStartAngle = leadPoint0.LeadOutCAxisStartAngle;
                    (leadPoint0.RequireLeadOutObject().ShapeParam.Bevel ?? throw new UnreachableException("Bevel has no value.")).CAxisEndAngle = leadPoint0.LeadOutCAxisEndAngle;
                }
            }
        }

        public static bool CalculateCAxisForLeadPoint(LeadPoint leadPoint0, BevelCuttingType bevelCuttingType0, bool bool2, bool bool3, bool bool4)
        {
            ArgumentNullException.ThrowIfNull(leadPoint0);
            List<IDrawObject> drawObjects = leadPoint0.DrawObjects;
            bool result = false;
            bool bool_5 = false;
            List<IDrawObject> collection = CalculateCAxis(drawObjects.CloneWithSameId(), bevelCuttingType0, bool2, leadPoint0.CuttingDirection, ref bool_5, bool3, bool4);
            SetCAxisStatus(bool2: false);
            if (!bool_5)
            {
                leadPoint0.DrawObjects.Clear();
                leadPoint0.DrawObjects.AddRange(collection);
                if (result = LeadStrategyHelper.TryApplyLeadBevels(leadPoint0))
                {
                    SetCAxisStatus(bool2: true);
                }
            }
            return result;
        }

        public static bool CalculateCAxisForLeadPointV2(LeadPoint leadPoint0, BevelCuttingType bevelCuttingType0, bool bool2, bool bool3, bool bool4, bool bool5 = false)
        {
            ArgumentNullException.ThrowIfNull(leadPoint0);
            List<IDrawObject> list_ = leadPoint0.DrawObjects.CloneWithSameId();
            ShapeHelper.ReverseShapes(ref list_);
            bool result = false;
            bool bool_6 = false;
            List<IDrawObject> collection = CalculateCAxis(list_, bevelCuttingType0, bool2, leadPoint0.LeadCuttingDirection.ManualCuttingDirection, ref bool_6, bool3, bool4);
            SetCAxisStatus(bool2: false);
            if (!bool_6)
            {
                if (bool5)
                {
                    leadPoint0.CuttingDrawingObjects ??= [];
                    leadPoint0.CuttingDrawingObjects.Clear();
                    leadPoint0.CuttingDrawingObjects.AddRange(collection);
                }
                if (result = LeadStrategyHelper.TryApplyLeadBevels(leadPoint0))
                {
                    SetCAxisStatus(bool2: true);
                }
            }
            return result;
        }

        public static List<IDrawObject>? CalculateCAxisForTranistLeadPointObjects(IReadOnlyList<IDrawObject>? list0, CommonEnums.ERotationDirection eRotationDirection0, bool bool2)
        {
            if (list0 == null)
            {
                return null;
            }
            bool flag = list0.Any(idrawObject_0 => idrawObject_0.ShapeParam.Bevel != null && LeadPoint.GetTransitType(idrawObject_0) == BevelCuttingType.Top);
            bool flag2 = list0.Any(idrawObject_0 => idrawObject_0.ShapeParam.Bevel != null && LeadPoint.GetTransitType(idrawObject_0) == BevelCuttingType.Bottom);
            if (!flag && !flag2)
            {
                return null;
            }
            bool bool_3 = !flag || !flag2;
            return Smethod7(list0, eRotationDirection0, bool2, flag, flag2, bool_3);
        }

        public static List<IDrawObject>? CalculateCAxisForTranistLeadPointObjects(IReadOnlyList<IDrawObject>? list0, CommonEnums.ERotationDirection eRotationDirection0, bool bool2, bool bool3)
        {
            if (list0 == null)
            {
                return null;
            }
            bool flag = list0.Any(idrawObject_0 => idrawObject_0.ShapeParam.Bevel != null && LeadPoint.GetTransitType(idrawObject_0) == BevelCuttingType.Top);
            bool flag2 = list0.Any(idrawObject_0 => idrawObject_0.ShapeParam.Bevel != null && LeadPoint.GetTransitType(idrawObject_0) == BevelCuttingType.Bottom);
            return !flag && !flag2 ? null : Smethod7(list0, eRotationDirection0, bool2, flag, flag2, bool3);
        }

        public static List<IDrawObject>? CalculateCAxisForTranistLeadPointObjectsV2(IReadOnlyList<IDrawObject>? list0, CommonEnums.ERotationDirection eRotationDirection0, bool bool2, bool bool3)
        {
            if (list0 == null)
            {
                return null;
            }
            bool flag = list0.Any(idrawObject_0 => idrawObject_0.ShapeParam.Bevel != null && LeadPoint.GetTransitType(idrawObject_0) == BevelCuttingType.Top);
            bool flag2 = list0.Any(idrawObject_0 => idrawObject_0.ShapeParam.Bevel != null && LeadPoint.GetTransitType(idrawObject_0) == BevelCuttingType.Bottom);
            return !flag && !flag2 ? null : Smethod8(list0, eRotationDirection0, bool2, flag, flag2, bool3);
        }

        private static List<IDrawObject>? Smethod7(IReadOnlyList<IDrawObject> list_0, CommonEnums.ERotationDirection eRotationDirection_0, bool bool_2, bool bool_3, bool bool_4, bool bool_5)
        {
            bool flag = bool_3 && bool_4;
            List<IDrawObject>? list = null;
            List<IDrawObject>? list2 = null;
            if (bool_3)
            {
                list = Smethod9(BevelCuttingType.Top, list_0, eRotationDirection_0, bool_2, bool_5);
                if (!flag)
                {
                    return list;
                }
                if (flag && list == null)
                {
                    return null;
                }
            }
            if (bool_4)
            {
                list2 = Smethod9(BevelCuttingType.Bottom, list_0, eRotationDirection_0, bool_2, bool_5);
                if (!flag)
                {
                    return list2;
                }
                if (flag && list2 == null)
                {
                    return null;
                }
            }
            return list != null && list2 != null ? Smethod12(list_0, list, list2) : null;
        }

        private static List<IDrawObject>? Smethod8(IReadOnlyList<IDrawObject> list_0, CommonEnums.ERotationDirection eRotationDirection_0, bool bool_2, bool bool_3, bool bool_4, bool bool_5)
        {
            bool flag = bool_3 && bool_4;
            List<IDrawObject>? list = null;
            List<IDrawObject>? list2 = null;
            if (bool_3)
            {
                list = Smethod10(BevelCuttingType.Top, list_0, eRotationDirection_0, bool_2, bool_5);
                if (!flag)
                {
                    return list;
                }
                if (flag && list == null)
                {
                    return null;
                }
            }
            if (bool_4)
            {
                list2 = Smethod10(BevelCuttingType.Bottom, list_0, eRotationDirection_0, bool_2, bool_5);
                if (!flag)
                {
                    return list2;
                }
                if (flag && list2 == null)
                {
                    return null;
                }
            }
            return list != null && list2 != null ? Smethod13(list_0, list, list2) : null;
        }

        private static List<IDrawObject>? Smethod9(BevelCuttingType bevelCuttingType_0, IReadOnlyList<IDrawObject> list_0, CommonEnums.ERotationDirection eRotationDirection_0, bool bool_2, bool bool_3)
        {
            List<IDrawObject> list = list_0.CloneWithSameId();
            BevelVGroove bevelVGroove = new()
            {
                IsTemp = true
            };
            BevelVGroove currentBevel = bevelVGroove;
            foreach (IDrawObject item in list)
            {
                if (item.ShapeParam.Bevel != null)
                {
                    BevelCuttingType transitType = LeadPoint.GetTransitType(item);
                    if (transitType != bevelCuttingType_0 && transitType != BevelCuttingType.Side)
                    {
                        switch (bevelCuttingType_0)
                        {
                            case BevelCuttingType.Top:
                                item.ShapeParam.Bevel.BottomAngle = 0.0;
                                item.ShapeParam.Bevel.BottomHeight = 0.0;
                                break;
                            case BevelCuttingType.Bottom:
                                item.ShapeParam.Bevel.TopAngle = 0.0;
                                item.ShapeParam.Bevel.TopHeight = 0.0;
                                break;
                            case BevelCuttingType.Side:
                            default:
                                break;
                        }
                        item.ShapeParam.Bevel.IsTemp = true;
                    }
                }
                else
                {
                    item.ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(currentBevel);
                }
            }
            bool bool_4 = false;
            List<IDrawObject> result = CalculateCAxis(list, bevelCuttingType_0, bool_2, eRotationDirection_0, ref bool_4, bool4: false, bool_3);
            SetCAxisStatus(bool2: false);
            if (bool_4)
            {
                return null;
            }
            SetCAxisStatus(bool2: true);
            return result;
        }

        private static List<IDrawObject>? Smethod10(BevelCuttingType bevelCuttingType_0, IReadOnlyList<IDrawObject> list_0, CommonEnums.ERotationDirection eRotationDirection_0, bool bool_2, bool bool_3)
        {
            List<IDrawObject> list_1 = list_0.CloneWithSameId();
            ShapeHelper.ReverseShapes(ref list_1);
            BevelVGroove bevelVGroove = new()
            {
                IsTemp = true
            };
            BevelVGroove currentBevel = bevelVGroove;
            foreach (IDrawObject item in list_1)
            {
                if (item.ShapeParam.Bevel != null)
                {
                    BevelCuttingType transitType = LeadPoint.GetTransitType(item);
                    if (transitType != bevelCuttingType_0 && transitType != BevelCuttingType.Side)
                    {
                        switch (bevelCuttingType_0)
                        {
                            case BevelCuttingType.Top:
                                item.ShapeParam.Bevel.BottomAngle = 0.0;
                                item.ShapeParam.Bevel.BottomHeight = 0.0;
                                break;
                            case BevelCuttingType.Bottom:
                                item.ShapeParam.Bevel.TopAngle = 0.0;
                                item.ShapeParam.Bevel.TopHeight = 0.0;
                                break;
                            case BevelCuttingType.Side:
                            default:
                                break;
                        }
                        item.ShapeParam.Bevel.IsTemp = true;
                    }
                }
                else
                {
                    item.ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(currentBevel);
                }
            }
            bool bool_4 = false;
            List<IDrawObject> result = CalculateCAxis(list_1, bevelCuttingType_0, bool_2, eRotationDirection_0, ref bool_4, bool4: false, bool_3);
            SetCAxisStatus(bool2: false);
            if (bool_4)
            {
                return null;
            }
            SetCAxisStatus(bool2: true);
            return result;
        }

        private static List<IDrawObject>? Smethod12(IReadOnlyList<IDrawObject> list_0, List<IDrawObject> list_1, List<IDrawObject> list_2)
        {
            List<List<IDrawObject>>? list = Smethod14(list_1, Smethod15);
            List<List<IDrawObject>>? list2 = Smethod14(list_2, Smethod15);
            List<IDrawObject> list_3 = list_0.CloneWithSameId();
            BevelVGroove bevelVGroove = new()
            {
                IsTemp = true
            };
            BevelVGroove currentBevel = bevelVGroove;
            for (int i = 0; i < list_3.Count; i++)
            {
                IDrawObject drawObject = list_3[i];
                if (drawObject != null && drawObject.ShapeParam.Bevel == null)
                {
                    drawObject.ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(currentBevel);
                }
            }
            List<List<IDrawObject>>? list3 = Smethod14(list_3, Smethod16);
            if (list3 == null)
            {
                return null;
            }
            int num = 0;
            while (true)
            {
                if (num < list3.Count)
                {
                    List<IDrawObject> source = list3[num];
                    IDrawObject? idrawObject_0 = source.FirstOrDefault();
                    int num2 = idrawObject_0 == null ? -1 : list_3.IndexOf(idrawObject_0);
                    if (idrawObject_0 == null || num2 < 0)
                    {
                        break;
                    }
                    List<IDrawObject>? list4 = null;
                    for (int j = 0; j < (list ?? throw new UnreachableException("list has no value.")).Count; j++)
                    {
                        List<IDrawObject> list5 = list[j];
                        if (list5 != null && list5.Exists(drawObject6 => drawObject6.FamilyId == idrawObject_0.FamilyId))
                        {
                            list4 = list5;
                            break;
                        }
                    }
                    if (list4 != null)
                    {
                        List<IDrawObject> list6 = [];
                        for (int num3 = 0; num3 < list4.Count; num3++)
                        {
                            IDrawObject idrawObject_1 = list4[num3];
                            if (idrawObject_1 != null)
                            {
                                IDrawObject? drawObject2 = list_3.FirstOrDefault(drawObject6 => drawObject6.FamilyId == idrawObject_1.FamilyId);
                                if (drawObject2 != null)
                                {
                                    list6.Add(drawObject2);
                                }
                            }
                        }
                        list_3.InsertRange(num2, list4);
                        list6.ForEach(item =>
                        {
                            _ = list_3.Remove(item);
                        });
                        _ = list.Remove(list4);
                    }
                    num++;
                    continue;
                }
                List<List<IDrawObject>>? list7 = Smethod14(list_3, Smethod17);
                if (list7 == null)
                {
                    return null;
                }
                int num4 = 0;
                while (true)
                {
                    if (num4 < list7.Count)
                    {
                        List<IDrawObject> source2 = list7[num4];
                        IDrawObject? idrawObject_2 = source2.FirstOrDefault();
                        int num5 = idrawObject_2 == null ? -1 : list_3.IndexOf(idrawObject_2);
                        if (idrawObject_2 == null || num5 < 0)
                        {
                            break;
                        }
                        List<IDrawObject>? list8 = null;
                        for (int num6 = 0; num6 < (list2 ?? throw new UnreachableException("list2 has no value.")).Count; num6++)
                        {
                            List<IDrawObject> list9 = list2[num6];
                            if (list9 != null && list9.Exists(drawObject6 => drawObject6.FamilyId == idrawObject_2.FamilyId))
                            {
                                list8 = list9;
                                break;
                            }
                        }
                        if (list8 != null)
                        {
                            List<IDrawObject> list10 = [];
                            for (int num7 = 0; num7 < list8.Count; num7++)
                            {
                                IDrawObject idrawObject_3 = list8[num7];
                                if (idrawObject_3 != null)
                                {
                                    IDrawObject? drawObject3 = list_3.FirstOrDefault(drawObject6 => drawObject6.FamilyId == idrawObject_3.FamilyId);
                                    if (drawObject3 != null)
                                    {
                                        list10.Add(drawObject3);
                                    }
                                }
                            }
                            list_3.InsertRange(num5, list8);
                            list10.ForEach(item =>
                            {
                                _ = list_3.Remove(item);
                            });
                            _ = list2.Remove(list8);
                        }
                        num4++;
                        continue;
                    }
                    foreach (IDrawObject idrawObject_4 in list_3)
                    {
                        if (idrawObject_4.ShapeParam.Bevel != null && !idrawObject_4.ShapeParam.Bevel.IsTemp)
                        {
                            continue;
                        }
                        IDrawObject? drawObject4 = list_1.FirstOrDefault(drawObject6 => drawObject6.Id == idrawObject_4.Id || drawObject6.FamilyId == idrawObject_4.FamilyId);
                        drawObject4 ??= list_2.FirstOrDefault(drawObject6 => drawObject6.Id == idrawObject_4.Id || drawObject6.FamilyId == idrawObject_4.FamilyId);
                        if (drawObject4 == null)
                        {
                            IDrawObject? drawObject5 = ShapeHelper.GetPreviousNonLoopShape(idrawObject_4, list_3);
                            if (drawObject5 == null)
                            {
                                continue;
                            }
                            drawObject4 = drawObject5;
                        }
                        IBevel? bevel = BevelShapeHelper.CloneBevelParameters(drawObject4.ShapeParam.Bevel);
                        if (bevel != null)
                        {
                            bevel.IsTemp = true;
                            bevel.TopAngle = 0.0;
                            bevel.TopHeight = 0.0;
                            bevel.BottomAngle = 0.0;
                            bevel.BottomHeight = 0.0;
                        }
                        idrawObject_4.ShapeParam.Bevel = bevel;
                    }
                    return list_3;
                }
                return null;
            }
            return null;
        }

        private static List<IDrawObject>? Smethod13(IReadOnlyList<IDrawObject> list_0, List<IDrawObject> list_1, List<IDrawObject> list_2)
        {
            List<IDrawObject> list_3 = list_1.CloneWithSameId();
            ShapeHelper.ReverseShapes(ref list_3);
            List<List<IDrawObject>>? list = Smethod14(list_3, Smethod15);
            List<IDrawObject> list_4 = list_2.CloneWithSameId();
            ShapeHelper.ReverseShapes(ref list_4);
            List<List<IDrawObject>>? list2 = Smethod14(list_4, Smethod15);
            List<IDrawObject> list_5 = list_0.CloneWithSameId();
            ShapeHelper.ReverseShapes(ref list_5);
            BevelVGroove bevelVGroove = new()
            {
                IsTemp = true
            };
            BevelVGroove currentBevel = bevelVGroove;
            for (int i = 0; i < list_5.Count; i++)
            {
                IDrawObject drawObject = list_5[i];
                if (drawObject != null && drawObject.ShapeParam.Bevel == null)
                {
                    drawObject.ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(currentBevel);
                }
            }
            List<List<IDrawObject>>? list3 = Smethod14(list_5, Smethod16);
            if (list3 == null)
            {
                return null;
            }
            int num = 0;
            while (true)
            {
                if (num < list3.Count)
                {
                    List<IDrawObject> source = list3[num];
                    IDrawObject? idrawObject_0 = source.FirstOrDefault();
                    int num2 = idrawObject_0 == null ? -1 : list_5.IndexOf(idrawObject_0);
                    if (idrawObject_0 == null || num2 < 0)
                    {
                        break;
                    }
                    List<IDrawObject>? list4 = null;
                    for (int j = 0; j < (list ?? throw new UnreachableException("list has no value.")).Count; j++)
                    {
                        List<IDrawObject> list5 = list[j];
                        if (list5 != null && list5.Exists(drawObject6 => drawObject6.FamilyId == idrawObject_0.FamilyId))
                        {
                            list4 = list5;
                            break;
                        }
                    }
                    if (list4 != null)
                    {
                        List<IDrawObject> list6 = [];
                        for (int num3 = 0; num3 < list4.Count; num3++)
                        {
                            IDrawObject idrawObject_1 = list4[num3];
                            if (idrawObject_1 != null)
                            {
                                IDrawObject? drawObject2 = list_5.FirstOrDefault(drawObject6 => drawObject6.FamilyId == idrawObject_1.FamilyId);
                                if (drawObject2 != null)
                                {
                                    list6.Add(drawObject2);
                                }
                            }
                        }
                        list_5.InsertRange(num2, list4);
                        list6.ForEach(item =>
                        {
                            _ = list_5.Remove(item);
                        });
                        _ = list.Remove(list4);
                    }
                    num++;
                    continue;
                }
                List<List<IDrawObject>>? list7 = Smethod14(list_5, Smethod17);
                if (list7 == null)
                {
                    return null;
                }
                int num4 = 0;
                while (true)
                {
                    if (num4 < list7.Count)
                    {
                        List<IDrawObject> source2 = list7[num4];
                        IDrawObject? idrawObject_2 = source2.FirstOrDefault();
                        int num5 = idrawObject_2 == null ? -1 : list_5.IndexOf(idrawObject_2);
                        if (idrawObject_2 == null || num5 < 0)
                        {
                            break;
                        }
                        List<IDrawObject>? list8 = null;
                        for (int num6 = 0; num6 < (list2 ?? throw new UnreachableException("list2 has no value.")).Count; num6++)
                        {
                            List<IDrawObject> list9 = list2[num6];
                            if (list9 != null && list9.Exists(drawObject6 => drawObject6.FamilyId == idrawObject_2.FamilyId))
                            {
                                list8 = list9;
                                break;
                            }
                        }
                        if (list8 != null)
                        {
                            List<IDrawObject> list10 = [];
                            for (int num7 = 0; num7 < list8.Count; num7++)
                            {
                                IDrawObject idrawObject_3 = list8[num7];
                                if (idrawObject_3 != null)
                                {
                                    IDrawObject? drawObject3 = list_5.FirstOrDefault(drawObject6 => drawObject6.FamilyId == idrawObject_3.FamilyId);
                                    if (drawObject3 != null)
                                    {
                                        list10.Add(drawObject3);
                                    }
                                }
                            }
                            list_5.InsertRange(num5, list8);
                            list10.ForEach(item =>
                            {
                                _ = list_5.Remove(item);
                            });
                            _ = list2.Remove(list8);
                        }
                        num4++;
                        continue;
                    }
                    foreach (IDrawObject idrawObject_4 in list_5)
                    {
                        if (idrawObject_4.ShapeParam.Bevel != null && !idrawObject_4.ShapeParam.Bevel.IsTemp)
                        {
                            continue;
                        }
                        IDrawObject? drawObject4 = list_1.FirstOrDefault(drawObject6 => drawObject6.Id == idrawObject_4.Id || drawObject6.FamilyId == idrawObject_4.FamilyId);
                        drawObject4 ??= list_2.FirstOrDefault(drawObject6 => drawObject6.Id == idrawObject_4.Id || drawObject6.FamilyId == idrawObject_4.FamilyId);
                        if (drawObject4 == null)
                        {
                            IDrawObject? drawObject5 = ShapeHelper.GetPreviousNonLoopShape(idrawObject_4, list_5);
                            if (drawObject5 == null)
                            {
                                continue;
                            }
                            drawObject4 = drawObject5;
                        }
                        IBevel? bevel = BevelShapeHelper.CloneBevelParameters(drawObject4.ShapeParam.Bevel);
                        if (bevel != null)
                        {
                            bevel.IsTemp = true;
                            bevel.TopAngle = 0.0;
                            bevel.TopHeight = 0.0;
                            bevel.BottomAngle = 0.0;
                            bevel.BottomHeight = 0.0;
                        }
                        idrawObject_4.ShapeParam.Bevel = bevel;
                    }
                    return list_5;
                }
                return null;
            }
            return null;
        }

        private static List<List<IDrawObject>>? Smethod14(List<IDrawObject> list_0, Func<IDrawObject, bool> func_21)
        {
            if (list_0.IsNullOrEmpty())
            {
                return null;
            }
            if (list_0.Count == 1)
            {
                List<List<IDrawObject>> list = [[.. list_0]];
                return list;
            }
            _ = new List<CloseShapeTool>();
            List<List<IDrawObject>> list2 = [];
            List<IDrawObject> list3 = [];
            foreach (IDrawObject item in list_0)
            {
                if (func_21(item))
                {
                    list3.Add(item);
                }
                else if (list3.Count > 0)
                {
                    list2.Add([.. list3]);
                    list3.Clear();
                }
            }
            if (list3.Count > 0)
            {
                list2.Add([.. list3]);
                list3.Clear();
            }
            return list2;
        }

        private static bool Smethod15(IDrawObject idrawObject_0)
        {
            return !(idrawObject_0.ShapeParam.Bevel ?? throw new UnreachableException("Bevel has no value.")).IsTemp && idrawObject_0.OperationMode.Mode != CommonEnums.EOperationMode.MicroJoint;
        }

        private static bool Smethod16(IDrawObject idrawObject_0)
        {
            return idrawObject_0.ShapeParam.Bevel != null && !idrawObject_0.ShapeParam.Bevel.IsTemp && idrawObject_0.OperationMode.Mode != CommonEnums.EOperationMode.MicroJoint && LeadPoint.GetTransitType(idrawObject_0) == BevelCuttingType.Top;
        }

        private static bool Smethod17(IDrawObject idrawObject_0)
        {
            return idrawObject_0.ShapeParam.Bevel != null && !idrawObject_0.ShapeParam.Bevel.IsTemp && idrawObject_0.OperationMode.Mode != CommonEnums.EOperationMode.MicroJoint && LeadPoint.GetTransitType(idrawObject_0) == BevelCuttingType.Bottom;
        }

        public static List<CloseShapeTool>? GetSplittedCloseShapesAccordingToCAxis(List<IDrawObject> list0, CloseShapeTool? closeShapeTool0, BevelCuttingType bevelCuttingType0, bool bool2, CommonEnums.ERotationDirection eRotationDirection0, bool bool3 = false)
        {
            if (list0.IsNullOrEmpty())
            {
                return null;
            }
            ArgumentNullException.ThrowIfNull(closeShapeTool0);
            List<IDrawObject>? list = Smethod19(list0, closeShapeTool0, bevelCuttingType0, bool3);
            if (list == null)
            {
                return null;
            }
            bool bool_4 = false;
            bool bool_5 = BevelShapeHelper.IsBevelAppliedOnEdges(closeShapeTool0);
            List<CloseShapeTool> list2 = Smethod23(list);
            if (list2 != null)
            {
                list2.ForEach(closeShapeTool =>
                {
                    closeShapeTool.IsOuterShape = !bool2;
                });
                foreach (CloseShapeTool item in list2)
                {
                    item.IsOuterShape = !bool2;
                    List<IDrawObject> drawingObjects = item.CloseShapeParam.DrawingObjects;
                    List<IDrawObject> collection = CalculateCAxis(drawingObjects.CloneWithSameId(), bevelCuttingType0, !bool2, eRotationDirection0, ref bool_4, bool_5);
                    if (!bool_4)
                    {
                        item.CloseShapeParam.DrawingObjects.Clear();
                        item.CloseShapeParam.DrawingObjects.AddRange(collection);
                        continue;
                    }
                    SetCAxisStatus(bool2: false);
                    return null;
                }
            }
            return list2;
        }

        public static List<CloseShapeTool>? GetSplittedTransitCloseShapesAccordingToCAxis(List<IDrawObject>? list0, CloseShapeTool? closeShapeTool0, CommonEnums.ERotationDirection eRotationDirection0, bool bool2, bool bool3)
        {
            if (list0 == null)
            {
                return null;
            }
            bool flag = list0.Any(idrawObject_0 => idrawObject_0.ShapeParam.Bevel != null && LeadPoint.GetTransitType(idrawObject_0) == BevelCuttingType.Top);
            bool flag2 = list0.Any(idrawObject_0 => idrawObject_0.ShapeParam.Bevel != null && LeadPoint.GetTransitType(idrawObject_0) == BevelCuttingType.Bottom);
            if (!flag && !flag2)
            {
                return null;
            }
            bool flag3 = flag && flag2;
            bool bool_4 = true;
            if (flag3)
            {
                bool_4 = false;
            }
            if (!flag3 && list0.Count > 1 && bool3)
            {
                bool_4 = false;
            }
            List<IDrawObject>? list = null;
            List<IDrawObject>? list2 = null;
            List<IDrawObject>? list3 = null;
            List<IDrawObject>? list4 = null;
            if (flag)
            {
                ArgumentNullException.ThrowIfNull(closeShapeTool0);
                list = Smethod22(list0, closeShapeTool0, BevelCuttingType.Top, bool_2: true);
                if (list == null)
                {
                    return null;
                }
                list3 = Smethod18(BevelCuttingType.Top, list, eRotationDirection0, bool2, bool_4);
                if (list3 == null)
                {
                    return null;
                }
                if (!flag3)
                {
                    List<CloseShapeTool> list5 = Smethod24(list3, list0);
                    list5?.ForEach(closeShapeTool =>
                    {
                        closeShapeTool.IsOuterShape = !bool2;
                    });
                    return list5;
                }
            }
            if (flag2)
            {
                ArgumentNullException.ThrowIfNull(closeShapeTool0);
                list2 = Smethod22(list0, closeShapeTool0, BevelCuttingType.Bottom, bool_2: true);
                if (list2 == null)
                {
                    return null;
                }
                list4 = Smethod18(BevelCuttingType.Bottom, list2, eRotationDirection0, bool2, bool_4);
                if (list4 == null)
                {
                    return null;
                }
                if (!flag3)
                {
                    List<CloseShapeTool> list6 = Smethod24(list4, list0);
                    list6?.ForEach(closeShapeTool =>
                    {
                        closeShapeTool.IsOuterShape = !bool2;
                    });
                    return list6;
                }
            }
            if (list3 != null && list4 != null)
            {
                List<IDrawObject>? list7 = Smethod12(list0, list3, list4);
                if (list7 == null)
                {
                    return null;
                }
                List<CloseShapeTool> list8 = Smethod24(list7, list0);
                list8?.ForEach(closeShapeTool =>
                {
                    closeShapeTool.IsOuterShape = !bool2;
                });
                return list8;
            }
            return null;
        }

        private static List<IDrawObject>? Smethod18(BevelCuttingType bevelCuttingType_0, List<IDrawObject> list_0, CommonEnums.ERotationDirection eRotationDirection_0, bool bool_2, bool bool_3)
        {
            return Smethod9(bevelCuttingType_0, list_0, eRotationDirection_0, !bool_2, bool_3);
        }

        private static List<IDrawObject>? Smethod19(List<IDrawObject> list_0, CloseShapeTool closeShapeTool_0, BevelCuttingType bevelCuttingType_0, bool bool_2 = false)
        {
            if (list_0.IsNullOrEmpty())
            {
                return null;
            }
            List<IDrawObject> list_1 = closeShapeTool_0.CloseShapeParam.DrawingObjects.CloneWithSameId();
            list_1 = ShapeHelper.ArrangeShapesInContinuousOrder(list_1, (!closeShapeTool_0.IsOuterShape) ? CommonEnums.EArc3PDirection.kCCW : CommonEnums.EArc3PDirection.kCW, bool0: true);
            if (bool_2)
            {
                int num = list_1.FindIndex(drawObject3 => drawObject3.FamilyId == list_0.First().FamilyId);
                if (num >= 0)
                {
                    List<IDrawObject> list = [.. list_1.Skip(num)];
                    list.AddRange(list_1.Take(num));
                    list_1 = list;
                }
            }
            BevelVGroove bevelVGroove = new()
            {
                IsTemp = true
            };
            BevelVGroove currentBevel = bevelVGroove;
            foreach (IDrawObject item in list_1)
            {
                if (item.ShapeParam.Bevel == null)
                {
                    item.ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(currentBevel);
                    continue;
                }
                item.ShapeParam.Bevel.IsTemp = true;
                switch (bevelCuttingType_0)
                {
                    case BevelCuttingType.Top:
                        item.ShapeParam.Bevel.TopAngle = 0.0;
                        item.ShapeParam.Bevel.TopHeight = 0.0;
                        break;
                    case BevelCuttingType.Bottom:
                        item.ShapeParam.Bevel.BottomAngle = 0.0;
                        item.ShapeParam.Bevel.BottomHeight = 0.0;
                        break;
                    case BevelCuttingType.Side:
                    default:
                        break;
                }
            }
            List<List<IDrawObject>> loops = LoopHelper.GetLoops(list_0);
            if (!loops.IsNullOrEmpty())
            {
                _ = list_0.RemoveAll(drawObject3 => drawObject3.OperationMode.Mode == CommonEnums.EOperationMode.Loop);
            }
            List<List<IDrawObject>> loops2 = LoopHelper.GetLoops(list_1);
            if (!loops2.IsNullOrEmpty())
            {
                _ = list_1.RemoveAll(drawObject3 => drawObject3.OperationMode.Mode == CommonEnums.EOperationMode.Loop);
            }
            for (int num2 = 0; num2 < list_1.Count; num2++)
            {
                IDrawObject gparam_ = list_1[num2];
                Tuple<int, IDrawObject>? tuple = ShapeHelper.FindWithIndex(gparam_, list_0, Smethod21);
                if (tuple != null)
                {
                    list_1[num2] = tuple.Item2;
                    list_0.RemoveAt(tuple.Item1);
                }
            }
            for (int num3 = 0; num3 < list_1.Count; num3++)
            {
                IDrawObject drawObject = list_1[num3];
                if (drawObject != null && drawObject.ShapeParam.Bevel != null && drawObject.ShapeParam.Bevel.IsTemp && drawObject.ShapeParam.IsGeneratedObject())
                {
                    list_1.RemoveAt(num3);
                    num3--;
                }
            }
            IEnumerable<IDrawObject> enumerable = list_0.Where(drawObject3 => drawObject3.ShapeParam.IsGeneratedObject());
            if (!enumerable.IsNullOrEmpty())
            {
                foreach (IDrawObject item2 in enumerable)
                {
                    if (item2.OperationMode.Mode == CommonEnums.EOperationMode.Loop)
                    {
                        continue;
                    }
                    List<int> list2 = ShapeHelper.GetConnectedShapeIndices(item2, list_1);
                    if (list2.IsNullOrEmpty())
                    {
                        continue;
                    }
                    int num4 = list2.First();
                    IDrawObject drawObject2 = list_1[num4];
                    if (drawObject2 != null)
                    {
                        int num5 = -1;
                        num5 = (!ShapeHelper.IsObjectsConnected(drawObject2, item2, bool0: true)) ? ShapeHelper.GetNextIndex(num4, list_1.Count) : num4;
                        if (num5 >= 0)
                        {
                            list_1.Insert(num5, item2);
                        }
                    }
                }
            }
            if (!loops.IsNullOrEmpty())
            {
                foreach (List<IDrawObject> item3 in loops)
                {
                    IDrawObject idrawObject_ = item3.First();
                    IDrawObject idrawObject_2 = item3.Last();
                    List<int> list3 = ShapeHelper.GetConnectedShapeIndices(idrawObject_, list_1);
                    if (list3.IsNullOrEmpty())
                    {
                        list3 = ShapeHelper.GetConnectedShapeIndices(idrawObject_2, list_1);
                        if (!list3.IsNullOrEmpty())
                        {
                            list_1.InsertRange(list3.First(), item3);
                        }
                        continue;
                    }
                    int num6 = list3.First();
                    if (num6 == 0)
                    {
                        num6 = list_1.Count - 1;
                    }
                    int nextIndex = ShapeHelper.GetNextIndex(num6, list_1.Count);
                    if (nextIndex >= 0)
                    {
                        list_1.InsertRange(nextIndex, item3);
                    }
                }
            }
            return list_1;
        }

        private static bool Smethod21(IDrawObject idrawObject_0, IDrawObject idrawObject_1)
        {
            return idrawObject_0.Id == idrawObject_1.Id || idrawObject_0.FamilyId == idrawObject_1.FamilyId;
        }

        private static List<IDrawObject>? Smethod22(List<IDrawObject> list_0, CloseShapeTool closeShapeTool_0, BevelCuttingType bevelCuttingType_0, bool bool_2 = false)
        {
            if (list_0.IsNullOrEmpty())
            {
                return null;
            }
            List<IDrawObject> list_1 = closeShapeTool_0.CloseShapeParam.DrawingObjects.CloneWithSameId();
            list_1 = ShapeHelper.ArrangeShapesInContinuousOrder(list_1, (!closeShapeTool_0.IsOuterShape) ? CommonEnums.EArc3PDirection.kCCW : CommonEnums.EArc3PDirection.kCW, bool0: true);
            if (bool_2)
            {
                IDrawObject? idrawObject_0 = null;
                List<IDrawObject> list = [];
                for (int i = 0; i < list_0.Count; i++)
                {
                    IDrawObject idrawObject_1 = list_0[i];
                    if (idrawObject_1 == null)
                    {
                        continue;
                    }
                    int num = list_1.FindIndex(drawObject2 => drawObject2.FamilyId == idrawObject_1.FamilyId);
                    if (num < 0)
                    {
                        (list ?? throw new UnreachableException("list has no value.")).Add(ShapeHelper.CloneDrawingObjectWithSameId(idrawObject_1));
                        continue;
                    }
                    idrawObject_0 = idrawObject_1;
                    if (list != null && list.Count > 0)
                    {
                        list_1.InsertRange(num, list);
                        list.Clear();
                    }
                }
                if (idrawObject_0 == null)
                {
                    if (list != null && list.Count > 0)
                    {
                        list_1.InsertRange(0, list);
                        list.Clear();
                    }
                }
                else if (list != null && list.Count > 0)
                {
                    int num2 = list_1.FindIndex(drawObject2 => drawObject2.FamilyId == idrawObject_0.FamilyId);
                    if (num2 != -1)
                    {
                        int nextIndex = ShapeHelper.GetNextIndex(num2, list_1.Count);
                        if (nextIndex != -1)
                        {
                            list_1.InsertRange(nextIndex, list);
                            list.Clear();
                        }
                    }
                }
                if (idrawObject_0 != null && list != null && list.Count > 0)
                {
                    int num3 = list_1.FindIndex(drawObject2 => drawObject2.FamilyId == idrawObject_0.FamilyId);
                    if (num3 != -1)
                    {
                        int nextIndex2 = ShapeHelper.GetNextIndex(num3, list_1.Count);
                        if (nextIndex2 != -1)
                        {
                            list_1.InsertRange(nextIndex2, list);
                            list.Clear();
                        }
                    }
                }
                int num4 = list_1.FindIndex(drawObject2 => drawObject2.FamilyId == list_0.First().FamilyId);
                if (num4 != -1)
                {
                    List<IDrawObject> list2 = [.. list_1.Skip(num4)];
                    list2.AddRange(list_1.Take(num4));
                    list_1 = list2;
                }
            }
            bool flag = LoopHelper.HasLoops(list_1);
            List<List<IDrawObject>>? list3 = null;
            if (flag)
            {
                list3 = LoopHelper.GetLoops(list_1);
            }
            BevelVGroove bevelVGroove = new()
            {
                IsTemp = true
            };
            BevelVGroove currentBevel = bevelVGroove;
            foreach (IDrawObject item in list_1)
            {
                if (item.ShapeParam.Bevel == null)
                {
                    item.ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(currentBevel);
                    continue;
                }
                item.ShapeParam.Bevel.IsTemp = true;
                switch (bevelCuttingType_0)
                {
                    case BevelCuttingType.Top:
                        item.ShapeParam.Bevel.TopAngle = 0.0;
                        item.ShapeParam.Bevel.TopHeight = 0.0;
                        break;
                    case BevelCuttingType.Bottom:
                        item.ShapeParam.Bevel.BottomAngle = 0.0;
                        item.ShapeParam.Bevel.BottomHeight = 0.0;
                        break;
                    case BevelCuttingType.Side:
                    default:
                        break;
                }
            }
            using (List<IDrawObject>.Enumerator enumerator2 = list_1.ToList().GetEnumerator())
            {
                while (enumerator2.MoveNext())
                {
                    Func<IDrawObject, bool>? func = null;
                    IDrawObject idrawObject_2 = enumerator2.Current;
                    List<IDrawObject> source = list_0;
                    func = drawObject2 => drawObject2.Id == idrawObject_2.Id || drawObject2.FamilyId == idrawObject_2.FamilyId;
                    IDrawObject? drawObject = source.FirstOrDefault(func);
                    if (drawObject == null)
                    {
                        continue;
                    }
                    List<List<IDrawObject>>? list4 = null;
                    if (flag)
                    {
                        list4 = LoopHelper.GetConnectedLoops(list3, idrawObject_2);
                    }
                    int num5 = list_1.IndexOf(idrawObject_2);
                    if (num5 != -1)
                    {
                        list_1[num5] = drawObject;
                    }
                    if (list4 == null)
                    {
                        continue;
                    }
                    foreach (List<IDrawObject> item2 in list4)
                    {
                        item2.ForEach(item =>
                        {
                            _ = list_1.Remove(item);
                        });
                        _ = (list3 ?? throw new UnreachableException("list3 has no value.")).Remove(item2);
                    }
                }
            }
            return list_1;
        }

        private static List<CloseShapeTool> Smethod23(List<IDrawObject> list_0)
        {
            if (list_0.IsNullOrEmpty())
            {
                return [];
            }
            if (list_0.Count == 1)
            {
                CloseShapeTool item = CloseShapeTool.CreateCloseShapeFromShapes([.. list_0])
                    ?? throw new InvalidOperationException("A non-empty cutting shape list must produce a close shape.");
                List<CloseShapeTool> list = [item];
                return list;
            }
            ShapeHelper.ConvertArcToCurve(list_0, bool0: true);
            ShapeHelper.ArrangeShapesInStartEndFormat(ref list_0);
            List<CloseShapeTool> list2 = [];
            List<List<IDrawObject>> list3 = [];
            List<IDrawObject> list4 = [];
            foreach (IDrawObject item3 in list_0)
            {
                if (item3.ShapeParam.Bevel != null && !item3.ShapeParam.Bevel.IsTemp)
                {
                    list4.Add(item3);
                }
                else if (list4.Count > 0)
                {
                    list3.Add([.. list4]);
                    list4.Clear();
                }
            }
            if (list4.Count > 0)
            {
                list3.Add([.. list4]);
                list4.Clear();
            }
            for (int i = 0; i < list3.Count; i++)
            {
                List<IDrawObject> list_1 = list3[i];
                for (int j = 0; j < list_1.Count; j++)
                {
                    int nextIndex = ShapeHelper.GetNextIndex(j, list_1.Count);
                    if (nextIndex == 0)
                    {
                        break;
                    }
                    IDrawObject idrawObject_ = list_1[j];
                    IDrawObject idrawObject_2 = list_1[nextIndex];
                    if (!ShapeHelper.IsObjectsConnected(idrawObject_, idrawObject_2, bool0: false, bool1: true))
                    {
                        List<IDrawObject> list5 = [.. list_1.Skip(nextIndex)];
                        list5.ForEach(item3 =>
                        {
                            _ = list_1.Remove(item3);
                        });
                        int num = list3.IndexOf(list_1);
                        int num2 = num + 1;
                        if (num2 >= list3.Count)
                        {
                            list3.Add(list5);
                        }
                        else
                        {
                            list3.Insert(num2, list5);
                        }
                        break;
                    }
                }
            }
            for (int num3 = 0; num3 < list3.Count; num3++)
            {
                List<IDrawObject> list6 = list3[num3];
                UnitPoint startPoint = ShapeHelper.GetStartPoint(list6.First());
                UnitPoint endPoint = ShapeHelper.GetEndPoint(list6.Last());
                for (int num4 = num3 + 1; num4 < list3.Count; num4++)
                {
                    List<IDrawObject> list7 = list3[num4];
                    UnitPoint startPoint2 = ShapeHelper.GetStartPoint(list7.First());
                    UnitPoint endPoint2 = ShapeHelper.GetEndPoint(list7.Last());
                    if (!endPoint.IsConnected(startPoint2, CommonConstants.MeetTolerance))
                    {
                        if (startPoint.IsConnected(endPoint2, CommonConstants.MeetTolerance))
                        {
                            list6.InsertRange(0, list7);
                            list3.RemoveAt(num4);
                            num3--;
                            break;
                        }
                        continue;
                    }
                    list6.AddRange(list7);
                    list3.RemoveAt(num4);
                    num3--;
                    break;
                }
            }
            foreach (List<IDrawObject> item4 in list3)
            {
                CloseShapeTool item2 = CloseShapeTool.CreateCloseShapeFromShapes([.. item4])
                    ?? throw new InvalidOperationException("A connected cutting shape group must not be empty.");
                list2.Add(item2);
            }
            return list2;
        }

        private static List<CloseShapeTool> Smethod24(List<IDrawObject> list_0, List<IDrawObject> list_1)
        {
            if (list_0.IsNullOrEmpty())
            {
                return [];
            }
            if (list_0.Count == 1)
            {
                CloseShapeTool item = CloseShapeTool.CreateCloseShapeFromShapes([.. list_0])
                    ?? throw new InvalidOperationException("A non-empty cutting shape list must produce a close shape.");
                List<CloseShapeTool> list = [item];
                return list;
            }
            List<CloseShapeTool> list2 = [];
            List<List<IDrawObject>> list3 = [];
            List<IDrawObject> list4 = [];
            foreach (IDrawObject idrawObject_0 in list_0)
            {
                bool flag;
                if (!(flag = !(idrawObject_0.ShapeParam.Bevel ?? throw new UnreachableException("Bevel has no value.")).IsTemp) && idrawObject_0.ShapeParam.Bevel.IsTemp && list_1.Exists(drawObject => drawObject.FamilyId == idrawObject_0.FamilyId))
                {
                    flag = true;
                }
                if (flag)
                {
                    list4.Add(idrawObject_0);
                }
                else if (list4.Count > 0)
                {
                    list3.Add([.. list4]);
                    list4.Clear();
                }
            }
            if (list4.Count > 0)
            {
                list3.Add([.. list4]);
                list4.Clear();
            }
            for (int num = 0; num < list3.Count; num++)
            {
                List<IDrawObject> list_2 = list3[num];
                for (int num2 = 0; num2 < list_2.Count; num2++)
                {
                    int nextIndex = ShapeHelper.GetNextIndex(num2, list_2.Count);
                    if (nextIndex == 0)
                    {
                        break;
                    }
                    IDrawObject idrawObject_1 = list_2[num2];
                    IDrawObject idrawObject_2 = list_2[nextIndex];
                    if (!ShapeHelper.IsObjectsConnected(idrawObject_1, idrawObject_2, bool0: false, bool1: true))
                    {
                        List<IDrawObject> list5 = [.. list_2.Skip(nextIndex)];
                        list5.ForEach(item3 =>
                        {
                            _ = list_2.Remove(item3);
                        });
                        int num3 = list3.IndexOf(list_2);
                        int num4 = num3 + 1;
                        if (num4 >= list3.Count)
                        {
                            list3.Add(list5);
                        }
                        else
                        {
                            list3.Insert(num4, list5);
                        }
                        break;
                    }
                }
            }
            foreach (List<IDrawObject> item3 in list3)
            {
                CloseShapeTool item2 = CloseShapeTool.CreateCloseShapeFromShapes([.. item3])
                    ?? throw new InvalidOperationException("A connected cutting shape group must not be empty.");
                list2.Add(item2);
            }
            return list2;
        }

        private static List<IDrawObject> Smethod25(bool bool_2, List<IDrawObject> list_0)
        {
            List<IDrawObject> list = [];
            if (list_0.Any(idrawObject_0 => idrawObject_0.ObjectType == CommonEnums.EShape.Arc))
            {
                for (int num = 0; num < list_0.Count; num++)
                {
                    IDrawObject drawObject = list_0[num];
                    if (drawObject.ObjectType != CommonEnums.EShape.Circle)
                    {
                        list.Add(drawObject);
                        continue;
                    }
                    IReadOnlyList<IDrawObject>? list2 = CircleHelper.ConvertCircleToArcs(drawObject as CircleTool, bool_2, 2);
                    if (list2 != null && list2.Count == 2)
                    {
                        list.AddRange(list2);
                    }
                }
            }
            else
            {
                for (int num2 = 0; num2 < list_0.Count; num2++)
                {
                    IDrawObject drawObject2 = list_0[num2];
                    if (drawObject2.ObjectType != CommonEnums.EShape.Circle)
                    {
                        list.Add(drawObject2);
                        continue;
                    }
                    List<IDrawObject>? list3 = CircleHelper.ConvertCircleToCurves(drawObject2 as CircleTool, bool_2, 2);
                    if (list3 != null && list3.Count == 2)
                    {
                        list.AddRange(list3);
                    }
                }
            }
            return list;
        }

        private static List<IDrawObject> Smethod26(List<IDrawObject> list_0)
        {
            List<IDrawObject> list = [];
            for (int i = 0; i < list_0.Count; i++)
            {
                IDrawObject drawObject = list_0[i];
                if (drawObject.ObjectType != CommonEnums.EShape.Ellipse)
                {
                    list.Add(drawObject);
                    continue;
                }
                List<IDrawObject> collection = EllipseHelper.ConvertEllipseToPolyLines((EllipseTool)drawObject);
                list.AddRange(collection);
            }
            return list;
        }

    }
}
