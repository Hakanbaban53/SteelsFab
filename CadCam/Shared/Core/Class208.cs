using SteelsCAM.CadCam.Shared.Core;
using SteelsCAM.CadCam.Shared.ShapeHelpers;
using System;
using SteelsCAM.CadCam.CAM.Lead;

internal class Class208
{
    internal const double double_2 = 90.0;

    internal const double double_3 = 45.0;

    internal const double double_4 = 25.0;

    internal const double double_5 = 20.0;

    internal static double Smethod_0(Configuration configuration_0)
    {
        double num = Smethod1(configuration_0, bool_0: false);
        double piercingHoleRadius = LeadHelper.GetPiercingHoleRadius(num);
        return piercingHoleRadius * 2.0 * 2.0;
    }

    internal static double Smethod1(Configuration configuration_0, bool bool_0)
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

    internal static LeadFormulaOutput? Smethod_3(Class209 class209_0)
    {
        return class209_0 == null ? null : class209_0.Boolean_0 ? Smethod8(class209_0) : Smethod11(class209_0);
    }

    internal static LeadFormulaOutput? Smethod_4(Class209 class209_0)
    {
        return class209_0 == null ? null : class209_0.Boolean_0 ? Smethod9(class209_0) : Smethod12(class209_0);
    }

    internal static LeadFormulaOutput? Smethod5(Class209 class209_0)
    {
        return class209_0 == null ? null : class209_0.Boolean_0 ? Smethod10(class209_0) : Smethod13(class209_0);
    }

    internal static double Smethod_6(Configuration configuration_0, bool bool_0)
    {
        return Smethod1(configuration_0, bool_0) * 1.5 / 2.0;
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

    private static LeadFormulaOutput Smethod9(Class209 class209_0)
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
                CommonEnums.eShape.Curve => ((CurveParameter)idrawObject_0.ShapeParam).Radius,
                CommonEnums.eShape.Arc3 => ((Arc3Parameter)idrawObject_0.ShapeParam).Radius,
                CommonEnums.eShape.Circle => ((CircleParameter)idrawObject_0.ShapeParam).Radius,
                CommonEnums.eShape.Arc or CommonEnums.eShape.Arc2 => ((ArcParameter)idrawObject_0.ShapeParam).Radius,
                CommonEnums.eShape.Line
                    or CommonEnums.eShape.Rectangle
                    or CommonEnums.eShape.Ellipse
                    or CommonEnums.eShape.PolyLine
                    or CommonEnums.eShape.Polygon
                    or CommonEnums.eShape.Text
                    or CommonEnums.eShape.ClosedShape
                    or CommonEnums.eShape.LeadInLeadOut
                    or CommonEnums.eShape.CAMShape
                    or CommonEnums.eShape.CuttingTool
                    or CommonEnums.eShape.BezierCurve
                    or CommonEnums.eShape.PolyBezierCurve
                    or CommonEnums.eShape.Remnant
                    or CommonEnums.eShape.Dimension
                    or CommonEnums.eShape.Insert
                    or CommonEnums.eShape.Spline
                    or CommonEnums.eShape.MText
                    or CommonEnums.eShape.RectangleUsingHeightWidth
                    or CommonEnums.eShape.RectangleUsingStartPointEndPoint
                    or CommonEnums.eShape.LineUsingInputDialog
                    or CommonEnums.eShape.CircleUsingInputDialog
                    or CommonEnums.eShape.PolygonUsingInputDialog
                    or CommonEnums.eShape.EllipseUsingInputDialog
                    or CommonEnums.eShape.ErrorTool
                    or CommonEnums.eShape.Point
                    or CommonEnums.eShape.Oval
                    or CommonEnums.eShape.RadiusSlot
                    or CommonEnums.eShape.CommonCutGuide
                    or CommonEnums.eShape.CommonCutLeadGuide
                    or CommonEnums.eShape.CommonCutLeadDirectionGuide
                    or CommonEnums.eShape.JoinTool
                    or CommonEnums.eShape.Square
                    or CommonEnums.eShape.EquilateralTriangle
                    or CommonEnums.eShape.Triangle
                    or CommonEnums.eShape.IrregularShape
                    or CommonEnums.eShape.Image
                    or CommonEnums.eShape.TextMark => 0.0,
                _ => 0.0,
            };
    }
}
