using System;
using SteelsCAM.CadCam;
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.ShapeHelpers;

internal class Class208
{
    internal const double double_2 = 90.0;

    internal const double double_3 = 45.0;

    internal const double double_4 = 25.0;

    internal const double double_5 = 20.0;

    internal static double smethod_0(Configuration configuration_0)
    {
        double num = smethod_1(configuration_0, bool_0: false);
        double piercingHoleRadius = LeadHelper.GetPiercingHoleRadius(num);
        return piercingHoleRadius * 2.0 * 2.0;
    }

    internal static double smethod_1(Configuration configuration_0, bool bool_0)
    {
        double result = configuration_0.LeadCuttingOffset;
        if (configuration_0.IsLaserMachine)
        {
            result = Smethod2(bool_0);
        }
        return result;
    }

    internal static double Smethod2(bool bool_0)
    {
        return bool_0 ? 0.3 * CommonConstants.MMScan : 0.1 * CommonConstants.MMScan;
    }

    internal static LeadFormulaOutput? smethod_3(Class209 class209_0)
    {
        return class209_0 == null ? null : class209_0.Boolean_0 ? Smethod8(class209_0) : Smethod11(class209_0);
    }

    internal static LeadFormulaOutput? smethod_4(Class209 class209_0)
    {
        return class209_0 == null ? null : class209_0.Boolean_0 ? smethod_9(class209_0) : Smethod12(class209_0);
    }

    internal static LeadFormulaOutput? smethod_5(Class209 class209_0)
    {
        return class209_0 == null ? null : class209_0.Boolean_0 ? Smethod10(class209_0) : Smethod13(class209_0);
    }

    internal static double smethod_6(Configuration configuration_0, bool bool_0)
    {
        return smethod_1(configuration_0, bool_0) * 1.5 / 2.0;
    }

    private static LeadFormulaOutput Smethod8(Class209 class209_0)
    {
        double num = 0.0;
        double num2 = 0.0;
        switch (class209_0.LeadFormulaType_0)
        {
            case CommonEnums.LeadFormulaType.Circle:
                num2 = 2.0 * class209_0.Double_0;
                num = (num2 * 2.0 * 3.14 / 2.0) + class209_0.Double_1;
                break;
            case CommonEnums.LeadFormulaType.OnlyLine:
                num = (2.0 * class209_0.Double_0) + class209_0.Double_1;
                break;
            case CommonEnums.LeadFormulaType.OnlyArc:
                num2 = 3.0 * class209_0.Double_0;
                num = (num2 * 2.0 * 3.14 / 5.0) + class209_0.Double_1;
                break;
            case CommonEnums.LeadFormulaType.LineLine:
            case CommonEnums.LeadFormulaType.LineArc:
            case CommonEnums.LeadFormulaType.ArcLine:
            case CommonEnums.LeadFormulaType.ArcArc:
            case CommonEnums.LeadFormulaType.Ellipse:
            default:
                break;
        }
        LeadFormulaOutput leadFormulaOutput = new()
        {
            LeadIn = new LeadMeasurement(num, num2)
        };
        return leadFormulaOutput;
    }

    private static LeadFormulaOutput smethod_9(Class209 class209_0)
    {
        double num = 0.0;
        double num2 = 0.0;
        switch (class209_0.LeadFormulaType_0)
        {
            case CommonEnums.LeadFormulaType.Circle:
                num2 = 2.0 * class209_0.Double_0;
                num = (num2 * 2.0 * 3.14 / 4.0) + class209_0.Double_1;
                break;
            case CommonEnums.LeadFormulaType.OnlyLine:
                num = class209_0.Double_0 + class209_0.Double_1;
                break;
            case CommonEnums.LeadFormulaType.OnlyArc:
                num2 = 3.0 * class209_0.Double_0;
                num = (1.5 * class209_0.Double_0) + class209_0.Double_1;
                break;
            case CommonEnums.LeadFormulaType.LineLine:
            case CommonEnums.LeadFormulaType.LineArc:
            case CommonEnums.LeadFormulaType.ArcLine:
            case CommonEnums.LeadFormulaType.ArcArc:
            case CommonEnums.LeadFormulaType.Ellipse:
            default:
                break;
        }
        if (class209_0.Boolean_1)
        {
            num2 = 0.0;
            num = 0.0;
        }
        LeadFormulaOutput leadFormulaOutput = new()
        {
            LeadOut = new LeadMeasurement(num, num2)
        };
        return leadFormulaOutput;
    }

    private static LeadFormulaOutput Smethod10(Class209 class209_0)
    {
        double num = 0.0;
        double num2 = 0.0;
        double num3 = 0.0;
        double num4 = 0.0;
        switch (class209_0.LeadFormulaType_0)
        {
            case CommonEnums.LeadFormulaType.LineLine:
                num = (2.0 * class209_0.Double_0) + class209_0.Double_1;
                num3 = class209_0.Double_0 + class209_0.Double_1;
                break;
            case CommonEnums.LeadFormulaType.LineArc:
                num = (2.0 * class209_0.Double_0) + class209_0.Double_1;
                if (class209_0.IDrawObject_1 != null)
                {
                    num4 = Smethod14(class209_0.IDrawObject_1);
                }
                num3 = (1.5 * class209_0.Double_0) + class209_0.Double_1;
                break;
            case CommonEnums.LeadFormulaType.ArcLine:
                if (class209_0.IDrawObject_0 != null)
                {
                    num2 = Smethod14(class209_0.IDrawObject_0);
                }
                num = (2.0 * class209_0.Double_0) + class209_0.Double_1;
                num3 = (1.5 * class209_0.Double_0) + class209_0.Double_1;
                break;
            case CommonEnums.LeadFormulaType.ArcArc:
                num2 = 3.0 * class209_0.Double_0;
                num = (num2 * 2.0 * 3.14 / 5.0) + class209_0.Double_1;
                num4 = 3.0 * class209_0.Double_0;
                num3 = (1.5 * class209_0.Double_0) + class209_0.Double_1;
                break;
            case CommonEnums.LeadFormulaType.Circle:
                num2 = 2.0 * class209_0.Double_0;
                num = (num2 * 2.0 * 3.14 / 2.0) + class209_0.Double_1;
                num4 = 2.0 * class209_0.Double_0;
                num3 = (num4 * 2.0 * 3.14 / 4.0) + class209_0.Double_1;
                break;
            case CommonEnums.LeadFormulaType.Ellipse:
            case CommonEnums.LeadFormulaType.OnlyLine:
            case CommonEnums.LeadFormulaType.OnlyArc:
            default:
                break;
        }
        if (class209_0.Boolean_1)
        {
            num4 = 0.0;
            num3 = 0.0;
        }
        LeadFormulaOutput leadFormulaOutput = new()
        {
            LeadIn = new LeadMeasurement(num, num2),
            LeadOut = new LeadMeasurement(num3, num4)
        };
        return leadFormulaOutput;
    }

    private static LeadFormulaOutput Smethod11(Class209 class209_0)
    {
        double num = 0.0;
        double num2 = 0.0;
        double mMScan = CommonConstants.MMScan;
        switch (class209_0.LeadFormulaType_0)
        {
            case CommonEnums.LeadFormulaType.OnlyLine:
                num = (2.0 * class209_0.Double_0) + class209_0.Double_1;
                break;
            case CommonEnums.LeadFormulaType.Circle:
            case CommonEnums.LeadFormulaType.OnlyArc:
                num2 = 3.0 * class209_0.Double_0;
                num = (num2 * 2.0 * 3.14 / 5.0) + class209_0.Double_1;
                if (class209_0.IDrawObject_0 == null)
                {
                    break;
                }
                if (class209_0.Boolean_1)
                {
                    double num3 = Smethod14(class209_0.IDrawObject_0);
                    double num4 = num3 * 2.0;
                    if (num4 <= 3.0 * CommonConstants.MMScan)
                    {
                        num2 = num3 / 2.0;
                        num = Math.PI * 2.0 * num2 / 2.0;
                    }
                }
                else
                {
                    double num5 = Smethod14(class209_0.IDrawObject_0) * 2.0;
                    if (num5.LessOrEqualsInPrecision4(25.0 * mMScan))
                    {
                        num2 = num5 / 4.0;
                        num = 0.79 * num5;
                    }
                }
                break;
            case CommonEnums.LeadFormulaType.LineLine:
            case CommonEnums.LeadFormulaType.LineArc:
            case CommonEnums.LeadFormulaType.ArcLine:
            case CommonEnums.LeadFormulaType.ArcArc:
            case CommonEnums.LeadFormulaType.Ellipse:
            default:
                break;
        }
        LeadFormulaOutput leadFormulaOutput = new()
        {
            LeadIn = new LeadMeasurement(num, num2)
        };
        return leadFormulaOutput;
    }

    private static LeadFormulaOutput Smethod12(Class209 class209_0)
    {
        double num = 0.0;
        double num2 = 0.0;
        double mMScan = CommonConstants.MMScan;
        switch (class209_0.LeadFormulaType_0)
        {
            case CommonEnums.LeadFormulaType.OnlyLine:
                num = mMScan;
                break;
            case CommonEnums.LeadFormulaType.Circle:
            case CommonEnums.LeadFormulaType.OnlyArc:
                num2 = mMScan;
                num = mMScan;
                break;
            case CommonEnums.LeadFormulaType.LineLine:
            case CommonEnums.LeadFormulaType.LineArc:
            case CommonEnums.LeadFormulaType.ArcLine:
            case CommonEnums.LeadFormulaType.ArcArc:
            case CommonEnums.LeadFormulaType.Ellipse:
            default:
                break;
        }
        if (class209_0.Boolean_1)
        {
            num2 = 0.0;
            num = 0.0;
        }
        LeadFormulaOutput leadFormulaOutput = new()
        {
            LeadOut = new LeadMeasurement(num, num2)
        };
        return leadFormulaOutput;
    }

    private static LeadFormulaOutput Smethod13(Class209 class209_0)
    {
        double num = 0.0;
        double num2 = 0.0;
        double num3 = 0.0;
        double num4 = 0.0;
        double mMScan = CommonConstants.MMScan;
        switch (class209_0.LeadFormulaType_0)
        {
            case CommonEnums.LeadFormulaType.LineLine:
                num = (2.0 * class209_0.Double_0) + class209_0.Double_1;
                num3 = mMScan;
                break;
            case CommonEnums.LeadFormulaType.LineArc:
                num = (2.0 * class209_0.Double_0) + class209_0.Double_1;
                num4 = mMScan;
                num3 = mMScan;
                break;
            case CommonEnums.LeadFormulaType.ArcLine:
                num2 = 3.0 * class209_0.Double_0;
                num = (num2 * 2.0 * 3.14 / 5.0) + class209_0.Double_1;
                if (class209_0.IDrawObject_0 != null)
                {
                    if (class209_0.Boolean_1)
                    {
                        double num8 = Smethod14(class209_0.IDrawObject_0);
                        double num9 = num8 * 2.0;
                        if (num9 <= 3.0 * CommonConstants.MMScan)
                        {
                            num2 = num8 / 2.0;
                            num = Math.PI * 2.0 * num2 / 2.0;
                        }
                    }
                    else
                    {
                        double num10 = Smethod14(class209_0.IDrawObject_0) * 2.0;
                        if (num10.LessOrEqualsInPrecision4(25.0 * mMScan))
                        {
                            num2 = num10 / 4.0;
                            num = 0.79 * num10;
                        }
                    }
                }
                num3 = mMScan;
                break;
            case CommonEnums.LeadFormulaType.ArcArc:
            case CommonEnums.LeadFormulaType.Circle:
                num2 = 3.0 * class209_0.Double_0;
                num = (num2 * 2.0 * 3.14 / 5.0) + class209_0.Double_1;
                if (class209_0.IDrawObject_0 != null)
                {
                    if (class209_0.Boolean_1)
                    {
                        double num5 = Smethod14(class209_0.IDrawObject_0);
                        double num6 = num5 * 2.0;
                        if (num6 <= 3.0 * CommonConstants.MMScan)
                        {
                            num2 = num5 / 2.0;
                            num = Math.PI * 2.0 * num2 / 2.0;
                        }
                    }
                    else
                    {
                        double num7 = Smethod14(class209_0.IDrawObject_0) * 2.0;
                        if (num7.LessOrEqualsInPrecision4(25.0 * mMScan))
                        {
                            num2 = num7 / 4.0;
                            num = 0.79 * num7;
                        }
                    }
                }
                num4 = mMScan;
                num3 = mMScan;
                break;
            case CommonEnums.LeadFormulaType.Ellipse:
            case CommonEnums.LeadFormulaType.OnlyLine:
            case CommonEnums.LeadFormulaType.OnlyArc:
            default:
                break;
        }
        if (class209_0.Boolean_1)
        {
            num4 = 0.0;
            num3 = 0.0;
        }
        if (ApplicationInfo.IsPipeCAM() && Configuration.GetConfiguration().PipeZeroLeadInOut)
        {
            num = 0.0;
            num2 = 0.0;
            num4 = 0.0;
            num3 = 0.0;
        }
        LeadFormulaOutput leadFormulaOutput = new()
        {
            LeadIn = new LeadMeasurement(num, num2),
            LeadOut = new LeadMeasurement(num3, num4)
        };
        return leadFormulaOutput;
    }

    internal static double Smethod14(IDrawObject idrawObject_0)
    {
        return idrawObject_0 == null
            ? 0.0
            : idrawObject_0.ObjectType switch
            {
                CommonEnums.eShape.Curve => (idrawObject_0.ShapeParam as CurveParameter).Radius,
                CommonEnums.eShape.Arc3 => (idrawObject_0.ShapeParam as Arc3Parameter).Radius,
                CommonEnums.eShape.Circle => (idrawObject_0.ShapeParam as CircleParameter).Radius,
                CommonEnums.eShape.Arc or CommonEnums.eShape.Arc2 => (idrawObject_0.ShapeParam as ArcParameter).Radius,
                CommonEnums.eShape.Line => throw new NotImplementedException(),
                CommonEnums.eShape.Rectangle => throw new NotImplementedException(),
                CommonEnums.eShape.Ellipse => throw new NotImplementedException(),
                CommonEnums.eShape.PolyLine => throw new NotImplementedException(),
                CommonEnums.eShape.Polygon => throw new NotImplementedException(),
                CommonEnums.eShape.Text => throw new NotImplementedException(),
                CommonEnums.eShape.ClosedShape => throw new NotImplementedException(),
                CommonEnums.eShape.LeadInLeadOut => throw new NotImplementedException(),
                CommonEnums.eShape.CAMShape => throw new NotImplementedException(),
                CommonEnums.eShape.CuttingTool => throw new NotImplementedException(),
                CommonEnums.eShape.BezierCurve => throw new NotImplementedException(),
                CommonEnums.eShape.PolyBezierCurve => throw new NotImplementedException(),
                CommonEnums.eShape.Remnant => throw new NotImplementedException(),
                CommonEnums.eShape.Dimension => throw new NotImplementedException(),
                CommonEnums.eShape.Insert => throw new NotImplementedException(),
                CommonEnums.eShape.Spline => throw new NotImplementedException(),
                CommonEnums.eShape.MText => throw new NotImplementedException(),
                CommonEnums.eShape.RectangleUsingHeightWidth => throw new NotImplementedException(),
                CommonEnums.eShape.RectangleUsingStartPointEndPoint => throw new NotImplementedException(),
                CommonEnums.eShape.LineUsingInputDialog => throw new NotImplementedException(),
                CommonEnums.eShape.CircleUsingInputDialog => throw new NotImplementedException(),
                CommonEnums.eShape.PolygonUsingInputDialog => throw new NotImplementedException(),
                CommonEnums.eShape.EllipseUsingInputDialog => throw new NotImplementedException(),
                CommonEnums.eShape.ErrorTool => throw new NotImplementedException(),
                CommonEnums.eShape.Point => throw new NotImplementedException(),
                CommonEnums.eShape.Oval => throw new NotImplementedException(),
                CommonEnums.eShape.RadiusSlot => throw new NotImplementedException(),
                CommonEnums.eShape.CommonCutGuide => throw new NotImplementedException(),
                CommonEnums.eShape.CommonCutLeadGuide => throw new NotImplementedException(),
                CommonEnums.eShape.CommonCutLeadDirectionGuide => throw new NotImplementedException(),
                CommonEnums.eShape.JoinTool => throw new NotImplementedException(),
                CommonEnums.eShape.Square => throw new NotImplementedException(),
                CommonEnums.eShape.EquilateralTriangle => throw new NotImplementedException(),
                CommonEnums.eShape.Triangle => throw new NotImplementedException(),
                CommonEnums.eShape.IrregularShape => throw new NotImplementedException(),
                CommonEnums.eShape.Image => throw new NotImplementedException(),
                CommonEnums.eShape.TextMark => throw new NotImplementedException(),
                _ => 0.0,
            };
    }
}
