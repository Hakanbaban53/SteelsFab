using System;
using System.Collections.Generic;
using System.Linq;
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.Canvases;
using SteelsCAM.CadCam.DrawingDialogs;

namespace SteelsCAM.CadCam.ShapeHelpers
{
    public class CAxisHelper
    {
        private static bool bool_0 = true;

        private static bool bool_1 = false;

        private static CAMShapeTool camshapeTool_0 = null;

        public static List<IDrawObject> CalculateCAxis(List<IDrawObject> list_0, BevelCuttingType bevelCuttingType_0, bool bool_2, CommonEnums.eRotationDirection eRotationDirection_0, ref bool bool_3, bool bool_4 = false, bool bool_5 = true)
        {
            bool flag = false;
            if (bool_2 && eRotationDirection_0 == CommonEnums.eRotationDirection.CCW)
            {
                flag = true;
            }
            else if (!bool_2 && eRotationDirection_0 == CommonEnums.eRotationDirection.CW)
            {
                flag = true;
            }
            bool_2 = eRotationDirection_0 == CommonEnums.eRotationDirection.CW;
            if (bool_4)
            {
                return CalculateCAxisForEdges(list_0, bevelCuttingType_0, bool_2, ref bool_3, bool_5);
            }
            double num = 0.0;
            double num2 = 0.0;
            double num3 = 0.0;
            double num4 = 0.0;
            double num5 = 0.0;
            bool flag2 = true;
            bool flag3 = true;
            bool flag4 = false;
            int num6 = (bevelCuttingType_0 != BevelCuttingType.Top) ? 1 : 0;
            if (flag)
            {
                num6 = (bevelCuttingType_0 == BevelCuttingType.Top) ? 1 : 0;
            }
            int num7 = bool_2 ? 2 : 3;
            num = (num7 != 2) ? 0.0 : 360.0;
            CommonEnums.eArc3PDirection eArc3PDirection = CommonEnums.eArc3PDirection.kCW;
            list_0 = smethod_25(bool_2, list_0);
            list_0 = smethod_26(list_0);
            List<IDrawObject> list = new();
            bool flag5 = true;
            list = smethod_6(list_0);
            List<IDrawObject> list2 = new();
            IDrawObject drawObject = list_0[0];
            int num8 = 0;
            while (true)
            {
                if (num8 < list_0.Count)
                {
                    IDrawObject edge = list_0[num8];
                    if (!flag5 || list.IsNullOrEmpty() || !list.Exists((IDrawObject idrawObject_0) => idrawObject_0 == edge))
                    {
                        switch (edge.ObjectType)
                        {
                            case CommonEnums.eShape.Curve:
                                {
                                    flag4 = false;
                                    CurveTool curveTool = edge as CurveTool;
                                    num4 = curveTool.CurveParam.StartAngle;
                                    num5 = curveTool.CurveParam.EndAngle;
                                    eArc3PDirection = curveTool.CurveParam.Direction;
                                    break;
                                }
                            case CommonEnums.eShape.Line:
                                {
                                    flag4 = true;
                                    double angle = (edge as LineTool).LineParam.Angle;
                                    num4 = angle;
                                    num5 = angle;
                                    num4 += 180 - num6 * 180;
                                    num5 += 180 - num6 * 180;
                                    if (num4 >= 359.9)
                                    {
                                        num4 -= 360.0;
                                    }
                                    num5 = num4;
                                    break;
                                }
                            case CommonEnums.eShape.Circle:
                                flag4 = false;
                                num4 = 0.0;
                                num5 = 360.0;
                                eArc3PDirection = (eRotationDirection_0 != CommonEnums.eRotationDirection.CW) ? CommonEnums.eArc3PDirection.kCCW : CommonEnums.eArc3PDirection.kCW;
                                break;
                            case CommonEnums.eShape.Arc:
                                {
                                    flag4 = false;
                                    ArcTool arcTool = edge as ArcTool;
                                    num4 = arcTool.ArcParam.StartAngle;
                                    num5 = arcTool.ArcParam.EndAngle;
                                    eArc3PDirection = arcTool.ArcParam.Direction;
                                    break;
                                }
                        }
                        if (!flag4)
                        {
                            if (eRotationDirection_0 == CommonEnums.eRotationDirection.CCW)
                            {
                                switch (eArc3PDirection)
                                {
                                    case CommonEnums.eArc3PDirection.kCW:
                                        if (num5 > num4)
                                        {
                                            num4 = (num4 * Math.PI / 180.0 + Math.PI * 2.0) * 180.0 / Math.PI;
                                        }
                                        num4 += 90 - num6 * 180;
                                        num5 += 90 - num6 * 180;
                                        break;
                                    case CommonEnums.eArc3PDirection.kCCW:
                                        if (num5 < num4)
                                        {
                                            num5 = (num5 * Math.PI / 180.0 + Math.PI * 2.0) * 180.0 / Math.PI;
                                        }
                                        num4 += 270 - num6 * 180;
                                        num5 += 270 - num6 * 180;
                                        break;
                                }
                            }
                            else
                            {
                                switch (eArc3PDirection)
                                {
                                    case CommonEnums.eArc3PDirection.kCW:
                                        if (num5 > num4)
                                        {
                                            num4 = (num4 * Math.PI / 180.0 + Math.PI * 2.0) * 180.0 / Math.PI;
                                        }
                                        num4 += 90 - num6 * 180;
                                        num5 += 90 - num6 * 180;
                                        break;
                                    case CommonEnums.eArc3PDirection.kCCW:
                                        if (num5 < num4)
                                        {
                                            num5 = (num5 * Math.PI / 180.0 + Math.PI * 2.0) * 180.0 / Math.PI;
                                        }
                                        num4 -= 90 - num6 * 180;
                                        num5 -= 90 - num6 * 180;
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
                        if (list_0.Count == 1)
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
                        if (list_0.Count == 1)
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
                        if ((flag6 = smethod_2(num2, num3)) && !flag4 && !list2.Exists((IDrawObject idrawObject_0) => idrawObject_0 == edge) && edge.OperationMode.Mode == CommonEnums.eOperationMode.Cutting)
                        {
                            switch (edge.ObjectType)
                            {
                                case CommonEnums.eShape.Curve:
                                    {
                                        CurveTool curveTool2 = edge as CurveTool;
                                        List<CurveTool> list4 = ArcHelper.BreakCurveAtBisectionalAngle(curveTool2);
                                        if (list4 != null)
                                        {
                                            list_0.InsertRange(num8, list4);
                                            list_0.Remove(curveTool2);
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
                                case CommonEnums.eShape.Arc:
                                    {
                                        ArcTool arcTool2 = edge as ArcTool;
                                        List<ArcTool> list3 = ArcHelper.BreakArcAtBisectionalAngle(arcTool2);
                                        if (list3 != null)
                                        {
                                            list_0.InsertRange(num8, list3);
                                            list_0.Remove(arcTool2);
                                            list2.AddRange(list3);
                                            num8 = -1;
                                            num = (num7 != 2) ? 0.0 : 360.0;
                                            if (drawObject == edge)
                                            {
                                                drawObject = list3.First();
                                            }
                                            goto IL_07f8;
                                        }
                                        break;
                                    }
                            }
                        }
                        if (!bool_5 && flag6)
                        {
                            edge.ShapeParam.Bevel.CAxisStartAngle = num2.Round(1);
                            edge.ShapeParam.Bevel.CAxisEndAngle = num3.Round(1);
                            bool_3 = true;
                            return list_0;
                        }
                        if (bool_5 && flag6)
                        {
                            if (flag2)
                            {
                                flag2 = false;
                            }
                            else if (list_0[0] == drawObject)
                            {
                                break;
                            }
                            if (flag3)
                            {
                                num = (num7 != 2) ? 0.0 : 360.0;
                                List<IDrawObject> list5 = smethod_4(list_0);
                                list_0 = list5;
                                num8 = -1;
                                goto IL_07f8;
                            }
                        }
                        edge.ShapeParam.Bevel.CAxisStartAngle = num2.Round(1);
                        edge.ShapeParam.Bevel.CAxisEndAngle = num3.Round(1);
                    }
                    goto IL_07f8;
                }
                if (flag5)
                {
                    SetCAxisForIngoredObjects(list_0, list);
                }
                return list_0;
            IL_07f8:
                num8++;
            }
            flag3 = false;
            bool_3 = true;
            return list_0;
        }

        public static List<IDrawObject> CalculateCAxisForEdges(List<IDrawObject> list_0, BevelCuttingType bevelCuttingType_0, bool bool_2, ref bool bool_3, bool bool_4 = true, double double_0 = -1.0)
        {
            list_0 = smethod_25(bool_2, list_0);
            list_0 = smethod_26(list_0);
            bool flag = true;
            List<IDrawObject> list = new();
            list = smethod_6(list_0);
            IDrawObject drawObject = list_0[0];
            bool flag2 = false;
            bool flag3 = false;
            CommonEnums.eArc3PDirection eArc3PDirection_ = (!bool_2) ? CommonEnums.eArc3PDirection.kCCW : CommonEnums.eArc3PDirection.kCW;
            double double_1 = bool_2 ? 360.0 : 0.0;
            List<IDrawObject> list2 = new();
            int num = 0;
            while (true)
            {
                if (num < list_0.Count)
                {
                    bool bool_5 = false;
                    bool bool_6 = false;
                    IDrawObject edge = list_0[num];
                    if (!flag || list.IsNullOrEmpty() || !list.Exists((IDrawObject idrawObject_0) => idrawObject_0 == edge))
                    {
                        CommonEnums.eArc3PDirection eArc3PDirection_2 = CommonEnums.eArc3PDirection.kCW;
                        switch (edge.ObjectType)
                        {
                            case CommonEnums.eShape.Curve:
                                eArc3PDirection_2 = (edge as CurveTool).CurveParam.Direction;
                                break;
                            case CommonEnums.eShape.Line:
                                eArc3PDirection_2 = (!bool_2) ? CommonEnums.eArc3PDirection.kCCW : CommonEnums.eArc3PDirection.kCW;
                                break;
                            case CommonEnums.eShape.Arc:
                                eArc3PDirection_2 = (edge as ArcTool).ArcParam.Direction;
                                break;
                        }
                        if (!smethod_0(edge, bevelCuttingType_0, eArc3PDirection_, eArc3PDirection_2, bool_4, list2, ref double_1, ref bool_5, ref bool_6, double_0))
                        {
                            if (bool_6)
                            {
                                switch (edge.ObjectType)
                                {
                                    case CommonEnums.eShape.Curve:
                                        {
                                            CurveTool curveTool = edge as CurveTool;
                                            List<CurveTool> list4 = ArcHelper.BreakCurveAtBisectionalAngle(curveTool);
                                            if (list4 != null)
                                            {
                                                list_0.InsertRange(num, list4);
                                                list_0.Remove(curveTool);
                                                list2.AddRange(list4);
                                            }
                                            break;
                                        }
                                    case CommonEnums.eShape.Arc:
                                        {
                                            ArcTool arcTool = edge as ArcTool;
                                            List<ArcTool> list3 = ArcHelper.BreakArcAtBisectionalAngle(arcTool);
                                            if (list3 != null)
                                            {
                                                list_0.InsertRange(num, list3);
                                                list_0.Remove(arcTool);
                                                list2.AddRange(list3);
                                            }
                                            break;
                                        }
                                }
                                if (!bool_5)
                                {
                                    num = -1;
                                    goto IL_0211;
                                }
                            }
                            if (!bool_4 && bool_5)
                            {
                                bool_3 = true;
                                return list_0;
                            }
                            if (bool_5)
                            {
                                if (flag3)
                                {
                                    flag3 = false;
                                }
                                else
                                {
                                    if (list_0[0] == drawObject)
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
                                    List<IDrawObject> list5 = smethod_4(list_0);
                                    list_0 = list5;
                                    num = -1;
                                }
                            }
                        }
                    }
                    goto IL_0211;
                }
                if (flag)
                {
                    SetCAxisForIngoredObjects(list_0, list);
                }
                return list_0;
            IL_0211:
                num++;
            }
            flag2 = false;
            bool_3 = true;
            return list_0;
        }

        private static bool smethod_0(IDrawObject idrawObject_0, BevelCuttingType bevelCuttingType_0, CommonEnums.eArc3PDirection eArc3PDirection_0, CommonEnums.eArc3PDirection eArc3PDirection_1, bool bool_2, List<IDrawObject> list_0, ref double double_0, ref bool bool_3, ref bool bool_4, double double_1 = -1.0)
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
                case CommonEnums.eShape.Curve:
                    {
                        flag = false;
                        CurveTool curveTool = idrawObject_0 as CurveTool;
                        num3 = curveTool.CurveParam.StartAngle;
                        num4 = curveTool.CurveParam.EndAngle;
                        eArc3PDirection_1 = curveTool.CurveParam.Direction;
                        break;
                    }
                case CommonEnums.eShape.Line:
                    {
                        flag = true;
                        double angle = (idrawObject_0 as LineTool).LineParam.Angle;
                        num3 = angle;
                        num4 = angle;
                        num3 += 180 - num5 * 180;
                        num4 += 180 - num5 * 180;
                        if (num3 >= 359.9)
                        {
                            num3 -= 360.0;
                        }
                        num4 = num3;
                        break;
                    }
                case CommonEnums.eShape.Arc:
                    {
                        flag = false;
                        ArcTool arcTool = idrawObject_0 as ArcTool;
                        num3 = arcTool.ArcParam.StartAngle;
                        num4 = arcTool.ArcParam.EndAngle;
                        eArc3PDirection_1 = arcTool.ArcParam.Direction;
                        break;
                    }
            }
            if (!flag)
            {
                if (eArc3PDirection_0 == CommonEnums.eArc3PDirection.kCCW)
                {
                    switch (eArc3PDirection_1)
                    {
                        case CommonEnums.eArc3PDirection.kCW:
                            if (num4 > num3)
                            {
                                num3 = (num3 * Math.PI / 180.0 + Math.PI * 2.0) * 180.0 / Math.PI;
                            }
                            num3 += 90 - num5 * 180;
                            num4 += 90 - num5 * 180;
                            break;
                        case CommonEnums.eArc3PDirection.kCCW:
                            if (num4 < num3)
                            {
                                num4 = (num4 * Math.PI / 180.0 + Math.PI * 2.0) * 180.0 / Math.PI;
                            }
                            num3 += 270 - num5 * 180;
                            num4 += 270 - num5 * 180;
                            break;
                    }
                }
                else
                {
                    switch (eArc3PDirection_1)
                    {
                        case CommonEnums.eArc3PDirection.kCW:
                            if (num4 > num3)
                            {
                                num3 = (num3 * Math.PI / 180.0 + Math.PI * 2.0) * 180.0 / Math.PI;
                            }
                            num3 += 90 - num5 * 180;
                            num4 += 90 - num5 * 180;
                            break;
                        case CommonEnums.eArc3PDirection.kCCW:
                            if (num4 < num3)
                            {
                                num4 = (num4 * Math.PI / 180.0 + Math.PI * 2.0) * 180.0 / Math.PI;
                            }
                            num3 -= 90 - num5 * 180;
                            num4 -= 90 - num5 * 180;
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
            bool flag2 = smethod_2(num, num2);
            if (bool_2 && flag2)
            {
                bool_4 = false;
                bool_3 = true;
                if (!flag && !list_0.Exists((IDrawObject drawObject) => drawObject == idrawObject_0))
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

        public static void SetCAxisForIngoredObjects(List<IDrawObject> list_0, List<IDrawObject> list_1)
        {
            if (list_1.IsNullOrEmpty())
            {
                return;
            }
            foreach (IDrawObject item in list_1)
            {
                if (item.ShapeParam.Bevel == null)
                {
                    continue;
                }
                IDrawObject drawObject = ShapeHelper.smethod_64(item, list_0, bool_0: false);
                IDrawObject drawObject2 = ShapeHelper.smethod_65(item, list_0, bool_0: false);
                if (drawObject != null && drawObject2 != null && drawObject.ShapeParam.Bevel != null && drawObject2.ShapeParam.Bevel != null)
                {
                    if (item.ObjectType == CommonEnums.eShape.Line)
                    {
                        item.ShapeParam.Bevel.CAxisStartAngle = drawObject.ShapeParam.Bevel.CAxisEndAngle;
                        item.ShapeParam.Bevel.CAxisEndAngle = drawObject2.ShapeParam.Bevel.CAxisStartAngle;
                    }
                    else if (item.ObjectType == CommonEnums.eShape.Curve)
                    {
                        item.ShapeParam.Bevel.CAxisStartAngle = drawObject.ShapeParam.Bevel.CAxisEndAngle;
                        item.ShapeParam.Bevel.CAxisEndAngle = drawObject2.ShapeParam.Bevel.CAxisStartAngle;
                    }
                    else if (item.ObjectType == CommonEnums.eShape.Arc)
                    {
                        item.ShapeParam.Bevel.CAxisStartAngle = drawObject.ShapeParam.Bevel.CAxisEndAngle;
                        item.ShapeParam.Bevel.CAxisEndAngle = drawObject2.ShapeParam.Bevel.CAxisStartAngle;
                    }
                }
            }
        }

        private static bool smethod_2(double double_0, double double_1, int int_0 = 1)
        {
            if (Configuration.GetConfiguration().IsNewTorch)
            {
                return false;
            }
            bool result;
            if (!(result = smethod_3(double_0, int_0)))
            {
                result = smethod_3(double_1, int_0);
            }
            return result;
        }

        internal static bool smethod_3(double double_0, int int_0 = 1)
        {
            if (!double_0.GreaterThanInPrecision(450.0, int_0))
            {
                return double_0.LessThanInPrecision(-90.0, int_0);
            }
            return true;
        }

        private static List<IDrawObject> smethod_4(List<IDrawObject> list_0)
        {
            List<IDrawObject> list = new();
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

        public static void SetCAxisStatus(bool bool_2)
        {
            bool_0 = bool_2;
        }

        public static void SetInvalidCAxisWarningMessageStatus()
        {
            bool_1 = true;
        }

        public static void SetInvalidShape(CAMShapeTool camshapeTool_1)
        {
            if (camshapeTool_0 == null)
            {
                camshapeTool_0 = camshapeTool_1;
            }
        }

        public static void ShowInvalidCAxisWarningMessage(CommonCanvas canvas)
        {
            if (!bool_1)
            {
                return;
            }

            bool_1 = false;
            CAMShapeTool shape = camshapeTool_0;
            camshapeTool_0 = null;
            bool fillShape = canvas.ConfigurationSettings.IsFillPartsWithColor;
            if (canvas.PresentInvalidCAxisWarning is { } present)
            {
                void DisplayWarning() => _ = present(new InvalidCAxisWarning(fillShape, shape));
                if (canvas.Dispatcher.CheckAccess())
                {
                    DisplayWarning();
                }
                else
                {
                    canvas.Dispatcher.Post(DisplayWarning);
                }

                return;
            }

            using OverrideCursor cursor = new(canvas, Avalonia.Input.StandardCursorType.Arrow);
            DialogHelper.ShowAvaloniaDialog(canvas.GetOwnerWindow(), new FrmInvalidCAxisMessageBox(fillShape, shape));
        }

        public static void ReCalculateCAxis(BevelLeadPoint bevelLeadPoint_0)
        {
            if (bevelLeadPoint_0.DrawObjects != null && bevelLeadPoint_0.DrawObjects.Count != 0 && bevelLeadPoint_0.Type != BevelCuttingType.Side)
            {
                smethod_5(bevelLeadPoint_0, bevelLeadPoint_0.Type, bevelLeadPoint_0.CuttingDirection, bevelLeadPoint_0.OriginalSideCloseShape.IsOuterShape);
            }
        }

        public static void ReCalculateCAxis(LastCutEdgeLeadPoint lastCutEdgeLeadPoint_0)
        {
            if (lastCutEdgeLeadPoint_0.DrawObjects != null && lastCutEdgeLeadPoint_0.DrawObjects.Count != 0 && lastCutEdgeLeadPoint_0.Type != BevelCuttingType.Side)
            {
                smethod_5(lastCutEdgeLeadPoint_0, lastCutEdgeLeadPoint_0.Type, lastCutEdgeLeadPoint_0.CuttingDirection, lastCutEdgeLeadPoint_0.OriginalSideCloseShape.IsOuterShape);
            }
        }

        private static void smethod_5(LeadPoint leadPoint_0, BevelCuttingType bevelCuttingType_0, CommonEnums.eRotationDirection eRotationDirection_0, bool bool_2)
        {
            List<IDrawObject> list = leadPoint_0.DrawObjects.CloneWithSameId();
            bool bool_3 = false;
            List<IDrawObject> list2 = CalculateCAxis(list, bevelCuttingType_0, bool_2, eRotationDirection_0, ref bool_3, bool_4: true);
            if (list2 != null)
            {
                leadPoint_0.DrawObjects = list2;
                leadPoint_0.method_1();
            }
        }

        private static List<IDrawObject> smethod_6(List<IDrawObject> list_0)
        {
            List<IDrawObject> list = new();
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

        public static void UpdateCAxisAngles(LeadPoint leadPoint_0)
        {
            if (leadPoint_0 != null)
            {
                if (leadPoint_0.LeadInObject != null && leadPoint_0.LeadInObject.ShapeParam.Bevel != null)
                {
                    leadPoint_0.LeadInObject.ShapeParam.Bevel.CAxisStartAngle = leadPoint_0.LeadInCAxisStartAngle;
                    leadPoint_0.LeadInObject.ShapeParam.Bevel.CAxisEndAngle = leadPoint_0.LeadInCAxisEndAngle;
                }
                if (leadPoint_0.LeadOutObject != null && leadPoint_0.LeadOutObject.ShapeParam.Bevel != null)
                {
                    leadPoint_0.LeadOutObject.ShapeParam.Bevel.CAxisStartAngle = leadPoint_0.LeadOutCAxisStartAngle;
                    leadPoint_0.LeadOutObject.ShapeParam.Bevel.CAxisEndAngle = leadPoint_0.LeadOutCAxisEndAngle;
                }
            }
        }

        public static bool CalculateCAxisForLeadPoint(LeadPoint leadPoint_0, BevelCuttingType bevelCuttingType_0, bool bool_2, bool bool_3, bool bool_4)
        {
            List<IDrawObject> drawObjects = leadPoint_0.DrawObjects;
            bool result = false;
            bool bool_5 = false;
            List<IDrawObject> collection = CalculateCAxis(drawObjects.CloneWithSameId(), bevelCuttingType_0, bool_2, leadPoint_0.CuttingDirection, ref bool_5, bool_3, bool_4);
            SetCAxisStatus(bool_2: false);
            if (!bool_5)
            {
                leadPoint_0.DrawObjects.Clear();
                leadPoint_0.DrawObjects.AddRange(collection);
                if (result = LeadStrategyHelper.smethod_69(leadPoint_0))
                {
                    SetCAxisStatus(bool_2: true);
                }
            }
            return result;
        }

        public static bool CalculateCAxisForLeadPointV2(LeadPoint leadPoint_0, BevelCuttingType bevelCuttingType_0, bool bool_2, bool bool_3, bool bool_4, bool bool_5 = false)
        {
            List<IDrawObject> list_ = leadPoint_0.DrawObjects.CloneWithSameId();
            ShapeHelper.ReverseShapes(ref list_);
            bool result = false;
            bool bool_6 = false;
            List<IDrawObject> collection = CalculateCAxis(list_, bevelCuttingType_0, bool_2, leadPoint_0.LeadCuttingDirection.ManualCuttingDirection, ref bool_6, bool_3, bool_4);
            SetCAxisStatus(bool_2: false);
            if (!bool_6)
            {
                if (bool_5)
                {
                    if (leadPoint_0.CuttingDrawingObjects == null)
                    {
                        leadPoint_0.CuttingDrawingObjects = new List<IDrawObject>();
                    }
                    leadPoint_0.CuttingDrawingObjects.Clear();
                    leadPoint_0.CuttingDrawingObjects.AddRange(collection);
                }
                if (result = LeadStrategyHelper.smethod_69(leadPoint_0))
                {
                    SetCAxisStatus(bool_2: true);
                }
            }
            return result;
        }

        public static List<IDrawObject> CalculateCAxisForTranistLeadPointObjects(List<IDrawObject> list_0, CommonEnums.eRotationDirection eRotationDirection_0, bool bool_2)
        {
            if (list_0 == null)
            {
                return null;
            }
            bool flag = list_0.Any((IDrawObject idrawObject_0) => idrawObject_0.ShapeParam.Bevel != null && LeadPoint.GetTransitType(idrawObject_0) == BevelCuttingType.Top);
            bool flag2 = list_0.Any((IDrawObject idrawObject_0) => idrawObject_0.ShapeParam.Bevel != null && LeadPoint.GetTransitType(idrawObject_0) == BevelCuttingType.Bottom);
            if (!flag && !flag2)
            {
                return null;
            }
            bool bool_3 = (!flag || !flag2) ? true : false;
            return smethod_7(list_0, eRotationDirection_0, bool_2, flag, flag2, bool_3);
        }

        public static List<IDrawObject> CalculateCAxisForTranistLeadPointObjects(List<IDrawObject> list_0, CommonEnums.eRotationDirection eRotationDirection_0, bool bool_2, bool bool_3)
        {
            if (list_0 == null)
            {
                return null;
            }
            bool flag = list_0.Any((IDrawObject idrawObject_0) => idrawObject_0.ShapeParam.Bevel != null && LeadPoint.GetTransitType(idrawObject_0) == BevelCuttingType.Top);
            bool flag2 = list_0.Any((IDrawObject idrawObject_0) => idrawObject_0.ShapeParam.Bevel != null && LeadPoint.GetTransitType(idrawObject_0) == BevelCuttingType.Bottom);
            if (!flag && !flag2)
            {
                return null;
            }
            return smethod_7(list_0, eRotationDirection_0, bool_2, flag, flag2, bool_3);
        }

        public static List<IDrawObject> CalculateCAxisForTranistLeadPointObjectsV2(List<IDrawObject> list_0, CommonEnums.eRotationDirection eRotationDirection_0, bool bool_2, bool bool_3)
        {
            if (list_0 == null)
            {
                return null;
            }
            bool flag = list_0.Any((IDrawObject idrawObject_0) => idrawObject_0.ShapeParam.Bevel != null && LeadPoint.GetTransitType(idrawObject_0) == BevelCuttingType.Top);
            bool flag2 = list_0.Any((IDrawObject idrawObject_0) => idrawObject_0.ShapeParam.Bevel != null && LeadPoint.GetTransitType(idrawObject_0) == BevelCuttingType.Bottom);
            if (!flag && !flag2)
            {
                return null;
            }
            return smethod_8(list_0, eRotationDirection_0, bool_2, flag, flag2, bool_3);
        }

        private static List<IDrawObject> smethod_7(List<IDrawObject> list_0, CommonEnums.eRotationDirection eRotationDirection_0, bool bool_2, bool bool_3, bool bool_4, bool bool_5)
        {
            bool flag = bool_3 && bool_4;
            List<IDrawObject> list = null;
            List<IDrawObject> list2 = null;
            if (bool_3)
            {
                list = smethod_9(BevelCuttingType.Top, list_0, eRotationDirection_0, bool_2, bool_5);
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
                list2 = smethod_9(BevelCuttingType.Bottom, list_0, eRotationDirection_0, bool_2, bool_5);
                if (!flag)
                {
                    return list2;
                }
                if (flag && list2 == null)
                {
                    return null;
                }
            }
            if (list != null && list2 != null)
            {
                return smethod_12(list_0, list, list2);
            }
            return null;
        }

        private static List<IDrawObject> smethod_8(List<IDrawObject> list_0, CommonEnums.eRotationDirection eRotationDirection_0, bool bool_2, bool bool_3, bool bool_4, bool bool_5)
        {
            bool flag = bool_3 && bool_4;
            List<IDrawObject> list = null;
            List<IDrawObject> list2 = null;
            if (bool_3)
            {
                list = smethod_10(BevelCuttingType.Top, list_0, eRotationDirection_0, bool_2, bool_5);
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
                list2 = smethod_10(BevelCuttingType.Bottom, list_0, eRotationDirection_0, bool_2, bool_5);
                if (!flag)
                {
                    return list2;
                }
                if (flag && list2 == null)
                {
                    return null;
                }
            }
            if (list != null && list2 != null)
            {
                return smethod_13(list_0, list, list2);
            }
            return null;
        }

        private static List<IDrawObject> smethod_9(BevelCuttingType bevelCuttingType_0, List<IDrawObject> list_0, CommonEnums.eRotationDirection eRotationDirection_0, bool bool_2, bool bool_3)
        {
            List<IDrawObject> list = list_0.CloneWithSameId();
            BevelVGroove bevelVGroove = new();
            bevelVGroove.IsTemp = true;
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
            List<IDrawObject> result = CalculateCAxis(list, bevelCuttingType_0, bool_2, eRotationDirection_0, ref bool_4, bool_4: false, bool_3);
            SetCAxisStatus(bool_2: false);
            if (bool_4)
            {
                return null;
            }
            SetCAxisStatus(bool_2: true);
            return result;
        }

        private static List<IDrawObject> smethod_10(BevelCuttingType bevelCuttingType_0, List<IDrawObject> list_0, CommonEnums.eRotationDirection eRotationDirection_0, bool bool_2, bool bool_3)
        {
            List<IDrawObject> list_1 = list_0.CloneWithSameId();
            ShapeHelper.ReverseShapes(ref list_1);
            BevelVGroove bevelVGroove = new();
            bevelVGroove.IsTemp = true;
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
            List<IDrawObject> result = CalculateCAxis(list_1, bevelCuttingType_0, bool_2, eRotationDirection_0, ref bool_4, bool_4: false, bool_3);
            SetCAxisStatus(bool_2: false);
            if (bool_4)
            {
                return null;
            }
            SetCAxisStatus(bool_2: true);
            return result;
        }

        private static List<IDrawObject> smethod_12(List<IDrawObject> list_0, List<IDrawObject> list_1, List<IDrawObject> list_2)
        {
            List<List<IDrawObject>> list = smethod_14(list_1, smethod_15);
            List<List<IDrawObject>> list2 = smethod_14(list_2, smethod_15);
            List<IDrawObject> list_3 = list_0.CloneWithSameId();
            BevelVGroove bevelVGroove = new();
            bevelVGroove.IsTemp = true;
            BevelVGroove currentBevel = bevelVGroove;
            for (int i = 0; i < list_3.Count; i++)
            {
                IDrawObject drawObject = list_3[i];
                if (drawObject != null && drawObject.ShapeParam.Bevel == null)
                {
                    drawObject.ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(currentBevel);
                }
            }
            List<List<IDrawObject>> list3 = smethod_14(list_3, smethod_16);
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
                    IDrawObject idrawObject_0 = source.FirstOrDefault();
                    int num2 = list_3.IndexOf(idrawObject_0);
                    if (num2 < 0)
                    {
                        break;
                    }
                    List<IDrawObject> list4 = null;
                    for (int j = 0; j < list.Count; j++)
                    {
                        List<IDrawObject> list5 = list[j];
                        if (list5 != null && list5.Exists((IDrawObject drawObject6) => drawObject6.FamilyId == idrawObject_0.FamilyId))
                        {
                            list4 = list5;
                            break;
                        }
                    }
                    if (list4 != null)
                    {
                        List<IDrawObject> list6 = new();
                        if (list4 != null)
                        {
                            for (int num3 = 0; num3 < list4.Count; num3++)
                            {
                                IDrawObject idrawObject_1 = list4[num3];
                                if (idrawObject_1 != null)
                                {
                                    IDrawObject drawObject2 = list_3.FirstOrDefault((IDrawObject drawObject6) => drawObject6.FamilyId == idrawObject_1.FamilyId);
                                    if (drawObject2 != null)
                                    {
                                        list6.Add(drawObject2);
                                    }
                                }
                            }
                        }
                        list_3.InsertRange(num2, list4);
                        list6.ForEach((IDrawObject item) =>
                        {
                            list_3.Remove(item);
                        });
                        list.Remove(list4);
                    }
                    num++;
                    continue;
                }
                List<List<IDrawObject>> list7 = smethod_14(list_3, smethod_17);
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
                        IDrawObject idrawObject_2 = source2.FirstOrDefault();
                        int num5 = list_3.IndexOf(idrawObject_2);
                        if (num5 < 0)
                        {
                            break;
                        }
                        List<IDrawObject> list8 = null;
                        for (int num6 = 0; num6 < list2.Count; num6++)
                        {
                            List<IDrawObject> list9 = list2[num6];
                            if (list9 != null && list9.Exists((IDrawObject drawObject6) => drawObject6.FamilyId == idrawObject_2.FamilyId))
                            {
                                list8 = list9;
                                break;
                            }
                        }
                        if (list8 != null)
                        {
                            List<IDrawObject> list10 = new();
                            if (list8 != null)
                            {
                                for (int num7 = 0; num7 < list8.Count; num7++)
                                {
                                    IDrawObject idrawObject_3 = list8[num7];
                                    if (idrawObject_3 != null)
                                    {
                                        IDrawObject drawObject3 = list_3.FirstOrDefault((IDrawObject drawObject6) => drawObject6.FamilyId == idrawObject_3.FamilyId);
                                        if (drawObject3 != null)
                                        {
                                            list10.Add(drawObject3);
                                        }
                                    }
                                }
                            }
                            list_3.InsertRange(num5, list8);
                            list10.ForEach((IDrawObject item) =>
                            {
                                list_3.Remove(item);
                            });
                            list2.Remove(list8);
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
                        IDrawObject drawObject4 = list_1.FirstOrDefault((IDrawObject drawObject6) => drawObject6.Id == idrawObject_4.Id || drawObject6.FamilyId == idrawObject_4.FamilyId);
                        if (drawObject4 == null)
                        {
                            drawObject4 = list_2.FirstOrDefault((IDrawObject drawObject6) => drawObject6.Id == idrawObject_4.Id || drawObject6.FamilyId == idrawObject_4.FamilyId);
                        }
                        if (drawObject4 == null)
                        {
                            IDrawObject drawObject5 = ShapeHelper.smethod_64(idrawObject_4, list_3);
                            if (drawObject5 == null)
                            {
                                continue;
                            }
                            drawObject4 = drawObject5;
                        }
                        IBevel bevel = BevelShapeHelper.CloneBevelParameters(drawObject4.ShapeParam.Bevel);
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

        private static List<IDrawObject> smethod_13(List<IDrawObject> list_0, List<IDrawObject> list_1, List<IDrawObject> list_2)
        {
            List<IDrawObject> list_3 = list_1.CloneWithSameId();
            ShapeHelper.ReverseShapes(ref list_3);
            List<List<IDrawObject>> list = smethod_14(list_3, smethod_15);
            List<IDrawObject> list_4 = list_2.CloneWithSameId();
            ShapeHelper.ReverseShapes(ref list_4);
            List<List<IDrawObject>> list2 = smethod_14(list_4, smethod_15);
            List<IDrawObject> list_5 = list_0.CloneWithSameId();
            ShapeHelper.ReverseShapes(ref list_5);
            BevelVGroove bevelVGroove = new();
            bevelVGroove.IsTemp = true;
            BevelVGroove currentBevel = bevelVGroove;
            for (int i = 0; i < list_5.Count; i++)
            {
                IDrawObject drawObject = list_5[i];
                if (drawObject != null && drawObject.ShapeParam.Bevel == null)
                {
                    drawObject.ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(currentBevel);
                }
            }
            List<List<IDrawObject>> list3 = smethod_14(list_5, smethod_16);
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
                    IDrawObject idrawObject_0 = source.FirstOrDefault();
                    int num2 = list_5.IndexOf(idrawObject_0);
                    if (num2 < 0)
                    {
                        break;
                    }
                    List<IDrawObject> list4 = null;
                    for (int j = 0; j < list.Count; j++)
                    {
                        List<IDrawObject> list5 = list[j];
                        if (list5 != null && list5.Exists((IDrawObject drawObject6) => drawObject6.FamilyId == idrawObject_0.FamilyId))
                        {
                            list4 = list5;
                            break;
                        }
                    }
                    if (list4 != null)
                    {
                        List<IDrawObject> list6 = new();
                        if (list4 != null)
                        {
                            for (int num3 = 0; num3 < list4.Count; num3++)
                            {
                                IDrawObject idrawObject_1 = list4[num3];
                                if (idrawObject_1 != null)
                                {
                                    IDrawObject drawObject2 = list_5.FirstOrDefault((IDrawObject drawObject6) => drawObject6.FamilyId == idrawObject_1.FamilyId);
                                    if (drawObject2 != null)
                                    {
                                        list6.Add(drawObject2);
                                    }
                                }
                            }
                        }
                        list_5.InsertRange(num2, list4);
                        list6.ForEach((IDrawObject item) =>
                        {
                            list_5.Remove(item);
                        });
                        list.Remove(list4);
                    }
                    num++;
                    continue;
                }
                List<List<IDrawObject>> list7 = smethod_14(list_5, smethod_17);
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
                        IDrawObject idrawObject_2 = source2.FirstOrDefault();
                        int num5 = list_5.IndexOf(idrawObject_2);
                        if (num5 < 0)
                        {
                            break;
                        }
                        List<IDrawObject> list8 = null;
                        for (int num6 = 0; num6 < list2.Count; num6++)
                        {
                            List<IDrawObject> list9 = list2[num6];
                            if (list9 != null && list9.Exists((IDrawObject drawObject6) => drawObject6.FamilyId == idrawObject_2.FamilyId))
                            {
                                list8 = list9;
                                break;
                            }
                        }
                        if (list8 != null)
                        {
                            List<IDrawObject> list10 = new();
                            if (list8 != null)
                            {
                                for (int num7 = 0; num7 < list8.Count; num7++)
                                {
                                    IDrawObject idrawObject_3 = list8[num7];
                                    if (idrawObject_3 != null)
                                    {
                                        IDrawObject drawObject3 = list_5.FirstOrDefault((IDrawObject drawObject6) => drawObject6.FamilyId == idrawObject_3.FamilyId);
                                        if (drawObject3 != null)
                                        {
                                            list10.Add(drawObject3);
                                        }
                                    }
                                }
                            }
                            list_5.InsertRange(num5, list8);
                            list10.ForEach((IDrawObject item) =>
                            {
                                list_5.Remove(item);
                            });
                            list2.Remove(list8);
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
                        IDrawObject drawObject4 = list_1.FirstOrDefault((IDrawObject drawObject6) => drawObject6.Id == idrawObject_4.Id || drawObject6.FamilyId == idrawObject_4.FamilyId);
                        if (drawObject4 == null)
                        {
                            drawObject4 = list_2.FirstOrDefault((IDrawObject drawObject6) => drawObject6.Id == idrawObject_4.Id || drawObject6.FamilyId == idrawObject_4.FamilyId);
                        }
                        if (drawObject4 == null)
                        {
                            IDrawObject drawObject5 = ShapeHelper.smethod_64(idrawObject_4, list_5);
                            if (drawObject5 == null)
                            {
                                continue;
                            }
                            drawObject4 = drawObject5;
                        }
                        IBevel bevel = BevelShapeHelper.CloneBevelParameters(drawObject4.ShapeParam.Bevel);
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

        private static List<List<IDrawObject>> smethod_14(List<IDrawObject> list_0, Func<IDrawObject, bool> func_21)
        {
            if (list_0.IsNullOrEmpty())
            {
                return null;
            }
            if (list_0.Count == 1)
            {
                List<List<IDrawObject>> list = new();
                list.Add(list_0.ToList());
                return list;
            }
            new List<CloseShapeTool>();
            List<List<IDrawObject>> list2 = new();
            List<IDrawObject> list3 = new();
            foreach (IDrawObject item in list_0)
            {
                if (func_21(item))
                {
                    list3.Add(item);
                }
                else if (list3.Count > 0)
                {
                    list2.Add(list3.ToList());
                    list3.Clear();
                }
            }
            if (list3.Count > 0)
            {
                list2.Add(list3.ToList());
                list3.Clear();
            }
            return list2;
        }

        private static bool smethod_15(IDrawObject idrawObject_0)
        {
            if (!idrawObject_0.ShapeParam.Bevel.IsTemp)
            {
                return idrawObject_0.OperationMode.Mode != CommonEnums.eOperationMode.MicroJoint;
            }
            return false;
        }

        private static bool smethod_16(IDrawObject idrawObject_0)
        {
            if (idrawObject_0.ShapeParam.Bevel != null && !idrawObject_0.ShapeParam.Bevel.IsTemp && idrawObject_0.OperationMode.Mode != CommonEnums.eOperationMode.MicroJoint)
            {
                return LeadPoint.GetTransitType(idrawObject_0) == BevelCuttingType.Top;
            }
            return false;
        }

        private static bool smethod_17(IDrawObject idrawObject_0)
        {
            if (idrawObject_0.ShapeParam.Bevel != null && !idrawObject_0.ShapeParam.Bevel.IsTemp && idrawObject_0.OperationMode.Mode != CommonEnums.eOperationMode.MicroJoint)
            {
                return LeadPoint.GetTransitType(idrawObject_0) == BevelCuttingType.Bottom;
            }
            return false;
        }

        public static List<CloseShapeTool> GetSplittedCloseShapesAccordingToCAxis(List<IDrawObject> list_0, CloseShapeTool closeShapeTool_0, BevelCuttingType bevelCuttingType_0, bool bool_2, CommonEnums.eRotationDirection eRotationDirection_0, bool bool_3 = false)
        {
            List<IDrawObject> list = smethod_19(list_0, closeShapeTool_0, bevelCuttingType_0, bool_3);
            if (list == null)
            {
                return null;
            }
            bool bool_4 = false;
            bool bool_5 = BevelShapeHelper.IsBevelAppliedOnEdges(closeShapeTool_0);
            List<CloseShapeTool> list2 = smethod_23(list);
            if (list2 != null)
            {
                list2.ForEach((CloseShapeTool closeShapeTool) =>
                {
                    closeShapeTool.IsOuterShape = !bool_2;
                });
                foreach (CloseShapeTool item in list2)
                {
                    item.IsOuterShape = !bool_2;
                    List<IDrawObject> drawingObjects = item.CloseShapeParam.DrawingObjects;
                    List<IDrawObject> collection = CalculateCAxis(drawingObjects.CloneWithSameId(), bevelCuttingType_0, !bool_2, eRotationDirection_0, ref bool_4, bool_5);
                    if (!bool_4)
                    {
                        item.CloseShapeParam.DrawingObjects.Clear();
                        item.CloseShapeParam.DrawingObjects.AddRange(collection);
                        continue;
                    }
                    SetCAxisStatus(bool_2: false);
                    return null;
                }
            }
            return list2;
        }

        public static List<CloseShapeTool> GetSplittedTransitCloseShapesAccordingToCAxis(List<IDrawObject> list_0, CloseShapeTool closeShapeTool_0, CommonEnums.eRotationDirection eRotationDirection_0, bool bool_2, bool bool_3)
        {
            if (list_0 == null)
            {
                return null;
            }
            bool flag = list_0.Any((IDrawObject idrawObject_0) => idrawObject_0.ShapeParam.Bevel != null && LeadPoint.GetTransitType(idrawObject_0) == BevelCuttingType.Top);
            bool flag2 = list_0.Any((IDrawObject idrawObject_0) => idrawObject_0.ShapeParam.Bevel != null && LeadPoint.GetTransitType(idrawObject_0) == BevelCuttingType.Bottom);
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
            if (!flag3 && list_0.Count > 1 && bool_3)
            {
                bool_4 = false;
            }
            List<IDrawObject> list = null;
            List<IDrawObject> list2 = null;
            List<IDrawObject> list3 = null;
            List<IDrawObject> list4 = null;
            if (flag)
            {
                list = smethod_22(list_0, closeShapeTool_0, BevelCuttingType.Top, bool_2: true);
                if (list == null)
                {
                    return null;
                }
                list3 = smethod_18(BevelCuttingType.Top, list, eRotationDirection_0, bool_2, bool_4);
                if (list3 == null)
                {
                    return null;
                }
                if (!flag3)
                {
                    List<CloseShapeTool> list5 = smethod_24(list3, list_0);
                    list5?.ForEach((CloseShapeTool closeShapeTool) =>
                    {
                        closeShapeTool.IsOuterShape = !bool_2;
                    });
                    return list5;
                }
            }
            if (flag2)
            {
                list2 = smethod_22(list_0, closeShapeTool_0, BevelCuttingType.Bottom, bool_2: true);
                if (list2 == null)
                {
                    return null;
                }
                list4 = smethod_18(BevelCuttingType.Bottom, list2, eRotationDirection_0, bool_2, bool_4);
                if (list4 == null)
                {
                    return null;
                }
                if (!flag3)
                {
                    List<CloseShapeTool> list6 = smethod_24(list4, list_0);
                    list6?.ForEach((CloseShapeTool closeShapeTool) =>
                    {
                        closeShapeTool.IsOuterShape = !bool_2;
                    });
                    return list6;
                }
            }
            if (list3 != null && list4 != null)
            {
                List<IDrawObject> list7 = smethod_12(list_0, list3, list4);
                if (list7 == null)
                {
                    return null;
                }
                List<CloseShapeTool> list8 = smethod_24(list7, list_0);
                list8?.ForEach((CloseShapeTool closeShapeTool) =>
                {
                    closeShapeTool.IsOuterShape = !bool_2;
                });
                return list8;
            }
            return null;
        }

        private static List<IDrawObject> smethod_18(BevelCuttingType bevelCuttingType_0, List<IDrawObject> list_0, CommonEnums.eRotationDirection eRotationDirection_0, bool bool_2, bool bool_3)
        {
            return smethod_9(bevelCuttingType_0, list_0, eRotationDirection_0, !bool_2, bool_3);
        }

        private static List<IDrawObject> smethod_19(List<IDrawObject> list_0, CloseShapeTool closeShapeTool_0, BevelCuttingType bevelCuttingType_0, bool bool_2 = false)
        {
            if (list_0.IsNullOrEmpty())
            {
                return null;
            }
            List<IDrawObject> list_1 = closeShapeTool_0.CloseShapeParam.DrawingObjects.CloneWithSameId();
            list_1 = ShapeHelper.ArrangeShapesInContinuousOrder(list_1, (!closeShapeTool_0.IsOuterShape) ? CommonEnums.eArc3PDirection.kCCW : CommonEnums.eArc3PDirection.kCW, bool_0: true);
            if (bool_2)
            {
                int num = list_1.IndexOf(list_1.FirstOrDefault((IDrawObject drawObject3) => drawObject3.FamilyId == list_0.First().FamilyId));
                if (num >= 0)
                {
                    List<IDrawObject> list = list_1.Skip(num).ToList();
                    list.AddRange(list_1.Take(num));
                    list_1 = list;
                }
            }
            BevelVGroove bevelVGroove = new();
            bevelVGroove.IsTemp = true;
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
                }
            }
            List<List<IDrawObject>> loops = LoopHelper.GetLoops(list_0);
            if (!loops.IsNullOrEmpty())
            {
                list_0.RemoveAll((IDrawObject drawObject3) => drawObject3.OperationMode.Mode == CommonEnums.eOperationMode.Loop);
            }
            List<List<IDrawObject>> loops2 = LoopHelper.GetLoops(list_1);
            if (!loops2.IsNullOrEmpty())
            {
                list_1.RemoveAll((IDrawObject drawObject3) => drawObject3.OperationMode.Mode == CommonEnums.eOperationMode.Loop);
            }
            for (int num2 = 0; num2 < list_1.Count; num2++)
            {
                IDrawObject gparam_ = list_1[num2];
                Tuple<int, IDrawObject> tuple = ShapeHelper.smethod_106(gparam_, list_0, smethod_21);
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
            IEnumerable<IDrawObject> enumerable = list_0.Where((IDrawObject drawObject3) => drawObject3.ShapeParam.IsGeneratedObject());
            if (!enumerable.IsNullOrEmpty())
            {
                foreach (IDrawObject item2 in enumerable)
                {
                    if (item2.OperationMode.Mode == CommonEnums.eOperationMode.Loop)
                    {
                        continue;
                    }
                    List<int> list2 = ShapeHelper.smethod_51(item2, list_1);
                    if (list2.IsNullOrEmpty())
                    {
                        continue;
                    }
                    int num4 = list2.First();
                    IDrawObject drawObject2 = list_1[num4];
                    if (drawObject2 != null)
                    {
                        int num5 = -1;
                        num5 = (!ShapeHelper.IsObjectsConnected(drawObject2, item2, bool_0: true)) ? ShapeHelper.GetNextIndex(num4, list_1.Count) : num4;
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
                    List<int> list3 = ShapeHelper.smethod_51(idrawObject_, list_1);
                    if (list3.IsNullOrEmpty())
                    {
                        list3 = ShapeHelper.smethod_51(idrawObject_2, list_1);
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

        private static bool smethod_21(IDrawObject idrawObject_0, IDrawObject idrawObject_1)
        {
            if (!(idrawObject_0.Id == idrawObject_1.Id))
            {
                return idrawObject_0.FamilyId == idrawObject_1.FamilyId;
            }
            return true;
        }

        private static List<IDrawObject> smethod_22(List<IDrawObject> list_0, CloseShapeTool closeShapeTool_0, BevelCuttingType bevelCuttingType_0, bool bool_2 = false)
        {
            if (list_0.IsNullOrEmpty())
            {
                return null;
            }
            List<IDrawObject> list_1 = closeShapeTool_0.CloseShapeParam.DrawingObjects.CloneWithSameId();
            list_1 = ShapeHelper.ArrangeShapesInContinuousOrder(list_1, (!closeShapeTool_0.IsOuterShape) ? CommonEnums.eArc3PDirection.kCCW : CommonEnums.eArc3PDirection.kCW, bool_0: true);
            if (bool_2)
            {
                IDrawObject idrawObject_0 = null;
                List<IDrawObject> list = new();
                for (int i = 0; i < list_0.Count; i++)
                {
                    IDrawObject idrawObject_1 = list_0[i];
                    if (idrawObject_1 == null)
                    {
                        continue;
                    }
                    int num = list_1.IndexOf(list_1.FirstOrDefault((IDrawObject drawObject2) => drawObject2.FamilyId == idrawObject_1.FamilyId));
                    if (num < 0)
                    {
                        list.Add(ShapeHelper.CloneDrawingObjectWithSameId(idrawObject_1));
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
                    int num2 = list_1.IndexOf(list_1.FirstOrDefault((IDrawObject drawObject2) => drawObject2.FamilyId == idrawObject_0.FamilyId));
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
                    int num3 = list_1.IndexOf(list_1.FirstOrDefault((IDrawObject drawObject2) => drawObject2.FamilyId == idrawObject_0.FamilyId));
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
                int num4 = list_1.IndexOf(list_1.FirstOrDefault((IDrawObject drawObject2) => drawObject2.FamilyId == list_0.First().FamilyId));
                if (num4 != -1)
                {
                    List<IDrawObject> list2 = list_1.Skip(num4).ToList();
                    list2.AddRange(list_1.Take(num4));
                    list_1 = list2;
                }
            }
            bool flag = LoopHelper.HasLoops(list_1);
            List<List<IDrawObject>> list3 = null;
            if (flag)
            {
                list3 = LoopHelper.GetLoops(list_1);
            }
            BevelVGroove bevelVGroove = new();
            bevelVGroove.IsTemp = true;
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
                }
            }
            using (List<IDrawObject>.Enumerator enumerator2 = list_1.ToList().GetEnumerator())
            {
                while (enumerator2.MoveNext())
                {
                    Func<IDrawObject, bool> func = null;
                    IDrawObject idrawObject_2 = enumerator2.Current;
                    List<IDrawObject> source = list_0;
                    func = (IDrawObject drawObject2) => drawObject2.Id == idrawObject_2.Id || drawObject2.FamilyId == idrawObject_2.FamilyId;
                    IDrawObject drawObject = source.FirstOrDefault(func);
                    if (drawObject == null)
                    {
                        continue;
                    }
                    List<List<IDrawObject>> list4 = null;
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
                        item2.ForEach((IDrawObject item) =>
                        {
                            list_1.Remove(item);
                        });
                        list3.Remove(item2);
                    }
                }
            }
            return list_1;
        }

        private static List<CloseShapeTool> smethod_23(List<IDrawObject> list_0)
        {
            if (list_0.IsNullOrEmpty())
            {
                return new List<CloseShapeTool>();
            }
            if (list_0.Count == 1)
            {
                CloseShapeTool item = CloseShapeTool.CreateCloseShapeFromShapes(list_0.ToList());
                List<CloseShapeTool> list = new();
                list.Add(item);
                return list;
            }
            ShapeHelper.ConvertArcToCurve(list_0, bool_0: true);
            ShapeHelper.ArrangeShapesInStartEndFormat(ref list_0);
            List<CloseShapeTool> list2 = new();
            List<List<IDrawObject>> list3 = new();
            List<IDrawObject> list4 = new();
            foreach (IDrawObject item3 in list_0)
            {
                if (item3.ShapeParam.Bevel != null && !item3.ShapeParam.Bevel.IsTemp)
                {
                    list4.Add(item3);
                }
                else if (list4.Count > 0)
                {
                    list3.Add(list4.ToList());
                    list4.Clear();
                }
            }
            if (list4.Count > 0)
            {
                list3.Add(list4.ToList());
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
                    if (!ShapeHelper.IsObjectsConnected(idrawObject_, idrawObject_2, bool_0: false, bool_1: true))
                    {
                        List<IDrawObject> list5 = list_1.Skip(nextIndex).ToList();
                        list5.ForEach((IDrawObject item3) =>
                        {
                            list_1.Remove(item3);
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
                CloseShapeTool item2 = CloseShapeTool.CreateCloseShapeFromShapes(item4.ToList());
                list2.Add(item2);
            }
            return list2;
        }

        private static List<CloseShapeTool> smethod_24(List<IDrawObject> list_0, List<IDrawObject> list_1)
        {
            if (list_0.IsNullOrEmpty())
            {
                return new List<CloseShapeTool>();
            }
            if (list_0.Count == 1)
            {
                CloseShapeTool item = CloseShapeTool.CreateCloseShapeFromShapes(list_0.ToList());
                List<CloseShapeTool> list = new();
                list.Add(item);
                return list;
            }
            List<CloseShapeTool> list2 = new();
            List<List<IDrawObject>> list3 = new();
            List<IDrawObject> list4 = new();
            foreach (IDrawObject idrawObject_0 in list_0)
            {
                bool flag;
                if (!(flag = !idrawObject_0.ShapeParam.Bevel.IsTemp) && idrawObject_0.ShapeParam.Bevel.IsTemp && list_1.Exists((IDrawObject drawObject) => drawObject.FamilyId == idrawObject_0.FamilyId))
                {
                    flag = true;
                }
                if (flag)
                {
                    list4.Add(idrawObject_0);
                }
                else if (list4.Count > 0)
                {
                    list3.Add(list4.ToList());
                    list4.Clear();
                }
            }
            if (list4.Count > 0)
            {
                list3.Add(list4.ToList());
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
                    if (!ShapeHelper.IsObjectsConnected(idrawObject_1, idrawObject_2, bool_0: false, bool_1: true))
                    {
                        List<IDrawObject> list5 = list_2.Skip(nextIndex).ToList();
                        list5.ForEach((IDrawObject item3) =>
                        {
                            list_2.Remove(item3);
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
                CloseShapeTool item2 = CloseShapeTool.CreateCloseShapeFromShapes(item3.ToList());
                list2.Add(item2);
            }
            return list2;
        }

        private static List<IDrawObject> smethod_25(bool bool_2, List<IDrawObject> list_0)
        {
            List<IDrawObject> list = new();
            if (list_0.Any((IDrawObject idrawObject_0) => idrawObject_0.ObjectType == CommonEnums.eShape.Arc))
            {
                for (int num = 0; num < list_0.Count; num++)
                {
                    IDrawObject drawObject = list_0[num];
                    if (drawObject.ObjectType != CommonEnums.eShape.Circle)
                    {
                        list.Add(drawObject);
                        continue;
                    }
                    List<IDrawObject> list2 = CircleHelper.ConvertCircleToArcs(drawObject as CircleTool, bool_2, 2);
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
                    if (drawObject2.ObjectType != CommonEnums.eShape.Circle)
                    {
                        list.Add(drawObject2);
                        continue;
                    }
                    List<IDrawObject> list3 = CircleHelper.ConvertCircleToCurves(drawObject2 as CircleTool, bool_2, 2);
                    if (list3 != null && list3.Count == 2)
                    {
                        list.AddRange(list3);
                    }
                }
            }
            return list;
        }

        private static List<IDrawObject> smethod_26(List<IDrawObject> list_0)
        {
            List<IDrawObject> list = new();
            for (int i = 0; i < list_0.Count; i++)
            {
                IDrawObject drawObject = list_0[i];
                if (drawObject.ObjectType != CommonEnums.eShape.Ellipse)
                {
                    list.Add(drawObject);
                    continue;
                }
                List<IDrawObject> collection = EllipseHelper.ConvertEllipseToPolyLines(drawObject as EllipseTool);
                list.AddRange(collection);
            }
            return list;
        }

    }
}
