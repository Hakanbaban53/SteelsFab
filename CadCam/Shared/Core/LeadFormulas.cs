using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System;
using SteelsFab.CadCam.CAM.Lead;

internal class LeadFormulas
{
    internal const double double_2 = 90.0;

    internal const double double_3 = 45.0;

    internal const double double_4 = 25.0;

    internal const double double_5 = 20.0;

    internal static double Smethod_0(Configuration configuration)
    {
        double num = GetCuttingOffset(configuration, isOuterLead: false);
        double piercingHoleRadius = LeadHelper.GetPiercingHoleRadius(num);
        return piercingHoleRadius * 2.0 * 2.0;
    }

    internal static double GetCuttingOffset(Configuration configuration, bool isOuterLead)
    {
        double result = configuration.LeadCuttingOffset;
        if (configuration.IsLaserMachine)
        {
            result = GetLaserCuttingOffset(isOuterLead);
        }
        return result;
    }

    internal static double GetLaserCuttingOffset(bool isOuterLead)
    {
        return isOuterLead ? 0.3 * CommonConstants.MMScan : 0.1 * CommonConstants.MMScan;
    }

    internal static LeadFormulaOutput? CreateLeadIn(LeadFormulaInput input)
    {
        return input == null ? null : input.IsOuter ? CreateOuterLeadIn(input) : CreateInnerLeadIn(input);
    }

    internal static LeadFormulaOutput? CreateLeadOut(LeadFormulaInput input)
    {
        return input == null ? null : input.IsOuter ? CreateOuterLeadOut(input) : CreateInnerLeadOut(input);
    }

    internal static LeadFormulaOutput? CreateLeadInAndOut(LeadFormulaInput input)
    {
        return input == null ? null : input.IsOuter ? CreateOuterLeadInAndOut(input) : CreateInnerLeadInAndOut(input);
    }

    internal static double Smethod_6(Configuration configuration, bool isOuterLead)
    {
        return GetCuttingOffset(configuration, isOuterLead) * 1.5 / 2.0;
    }

    private static LeadFormulaOutput CreateOuterLeadIn(LeadFormulaInput input)
    {
        double length = 0.0;
        double radius = 0.0;
        switch (input.FormulaType)
        {
            case CommonEnums.LeadFormulaType.Circle:
                radius = 2.0 * input.LeadSize;
                length = (radius * 2.0 * 3.14 / 2.0) + input.ExtraOffset;
                break;
            case CommonEnums.LeadFormulaType.OnlyLine:
                length = (2.0 * input.LeadSize) + input.ExtraOffset;
                break;
            case CommonEnums.LeadFormulaType.OnlyArc:
                radius = 3.0 * input.LeadSize;
                length = (radius * 2.0 * 3.14 / 5.0) + input.ExtraOffset;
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
            LeadIn = new LeadMeasurement(length, radius)
        };
        return leadFormulaOutput;
    }

    private static LeadFormulaOutput CreateOuterLeadOut(LeadFormulaInput input)
    {
        double length = 0.0;
        double radius = 0.0;
        switch (input.FormulaType)
        {
            case CommonEnums.LeadFormulaType.Circle:
                radius = 2.0 * input.LeadSize;
                length = (radius * 2.0 * 3.14 / 4.0) + input.ExtraOffset;
                break;
            case CommonEnums.LeadFormulaType.OnlyLine:
                length = input.LeadSize + input.ExtraOffset;
                break;
            case CommonEnums.LeadFormulaType.OnlyArc:
                radius = 3.0 * input.LeadSize;
                length = (1.5 * input.LeadSize) + input.ExtraOffset;
                break;
            case CommonEnums.LeadFormulaType.LineLine:
            case CommonEnums.LeadFormulaType.LineArc:
            case CommonEnums.LeadFormulaType.ArcLine:
            case CommonEnums.LeadFormulaType.ArcArc:
            case CommonEnums.LeadFormulaType.Ellipse:
            default:
                break;
        }
        if (input.IsLaser)
        {
            radius = 0.0;
            length = 0.0;
        }
        LeadFormulaOutput leadFormulaOutput = new()
        {
            LeadOut = new LeadMeasurement(length, radius)
        };
        return leadFormulaOutput;
    }

    private static LeadFormulaOutput CreateOuterLeadInAndOut(LeadFormulaInput input)
    {
        double inLength = 0.0;
        double inRadius = 0.0;
        double outLength = 0.0;
        double outRadius = 0.0;
        switch (input.FormulaType)
        {
            case CommonEnums.LeadFormulaType.LineLine:
                inLength = (2.0 * input.LeadSize) + input.ExtraOffset;
                outLength = input.LeadSize + input.ExtraOffset;
                break;
            case CommonEnums.LeadFormulaType.LineArc:
                inLength = (2.0 * input.LeadSize) + input.ExtraOffset;
                if (input.SecondObject != null)
                {
                    outRadius = GetRadius(input.SecondObject);
                }
                outLength = (1.5 * input.LeadSize) + input.ExtraOffset;
                break;
            case CommonEnums.LeadFormulaType.ArcLine:
                if (input.FirstObject != null)
                {
                    inRadius = GetRadius(input.FirstObject);
                }
                inLength = (2.0 * input.LeadSize) + input.ExtraOffset;
                outLength = (1.5 * input.LeadSize) + input.ExtraOffset;
                break;
            case CommonEnums.LeadFormulaType.ArcArc:
                inRadius = 3.0 * input.LeadSize;
                inLength = (inRadius * 2.0 * 3.14 / 5.0) + input.ExtraOffset;
                outRadius = 3.0 * input.LeadSize;
                outLength = (1.5 * input.LeadSize) + input.ExtraOffset;
                break;
            case CommonEnums.LeadFormulaType.Circle:
                inRadius = 2.0 * input.LeadSize;
                inLength = (inRadius * 2.0 * 3.14 / 2.0) + input.ExtraOffset;
                outRadius = 2.0 * input.LeadSize;
                outLength = (outRadius * 2.0 * 3.14 / 4.0) + input.ExtraOffset;
                break;
            case CommonEnums.LeadFormulaType.Ellipse:
            case CommonEnums.LeadFormulaType.OnlyLine:
            case CommonEnums.LeadFormulaType.OnlyArc:
            default:
                break;
        }
        if (input.IsLaser)
        {
            outRadius = 0.0;
            outLength = 0.0;
        }
        LeadFormulaOutput leadFormulaOutput = new()
        {
            LeadIn = new LeadMeasurement(inLength, inRadius),
            LeadOut = new LeadMeasurement(outLength, outRadius)
        };
        return leadFormulaOutput;
    }

    private static LeadFormulaOutput CreateInnerLeadIn(LeadFormulaInput input)
    {
        double length = 0.0;
        double radius = 0.0;
        double millimeter = CommonConstants.MMScan;
        switch (input.FormulaType)
        {
            case CommonEnums.LeadFormulaType.OnlyLine:
                length = (2.0 * input.LeadSize) + input.ExtraOffset;
                break;
            case CommonEnums.LeadFormulaType.Circle:
            case CommonEnums.LeadFormulaType.OnlyArc:
                radius = 3.0 * input.LeadSize;
                length = (radius * 2.0 * 3.14 / 5.0) + input.ExtraOffset;
                if (input.FirstObject == null)
                {
                    break;
                }
                if (input.IsLaser)
                {
                    double holeRadius = GetRadius(input.FirstObject);
                    double holeDiameter = holeRadius * 2.0;
                    if (holeDiameter <= 3.0 * CommonConstants.MMScan)
                    {
                        radius = holeRadius / 2.0;
                        length = Math.PI * 2.0 * radius / 2.0;
                    }
                }
                else
                {
                    double diameter = GetRadius(input.FirstObject) * 2.0;
                    if (diameter.LessOrEqualsInPrecision4(25.0 * millimeter))
                    {
                        radius = diameter / 4.0;
                        length = 0.79 * diameter;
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
            LeadIn = new LeadMeasurement(length, radius)
        };
        return leadFormulaOutput;
    }

    private static LeadFormulaOutput CreateInnerLeadOut(LeadFormulaInput input)
    {
        double length = 0.0;
        double radius = 0.0;
        double millimeter = CommonConstants.MMScan;
        switch (input.FormulaType)
        {
            case CommonEnums.LeadFormulaType.OnlyLine:
                length = millimeter;
                break;
            case CommonEnums.LeadFormulaType.Circle:
            case CommonEnums.LeadFormulaType.OnlyArc:
                radius = millimeter;
                length = millimeter;
                break;
            case CommonEnums.LeadFormulaType.LineLine:
            case CommonEnums.LeadFormulaType.LineArc:
            case CommonEnums.LeadFormulaType.ArcLine:
            case CommonEnums.LeadFormulaType.ArcArc:
            case CommonEnums.LeadFormulaType.Ellipse:
            default:
                break;
        }
        if (input.IsLaser)
        {
            radius = 0.0;
            length = 0.0;
        }
        LeadFormulaOutput leadFormulaOutput = new()
        {
            LeadOut = new LeadMeasurement(length, radius)
        };
        return leadFormulaOutput;
    }

    private static LeadFormulaOutput CreateInnerLeadInAndOut(LeadFormulaInput input)
    {
        double inLength = 0.0;
        double inRadius = 0.0;
        double outLength = 0.0;
        double outRadius = 0.0;
        double millimeter = CommonConstants.MMScan;
        switch (input.FormulaType)
        {
            case CommonEnums.LeadFormulaType.LineLine:
                inLength = (2.0 * input.LeadSize) + input.ExtraOffset;
                outLength = millimeter;
                break;
            case CommonEnums.LeadFormulaType.LineArc:
                inLength = (2.0 * input.LeadSize) + input.ExtraOffset;
                outRadius = millimeter;
                outLength = millimeter;
                break;
            case CommonEnums.LeadFormulaType.ArcLine:
                inRadius = 3.0 * input.LeadSize;
                inLength = (inRadius * 2.0 * 3.14 / 5.0) + input.ExtraOffset;
                if (input.FirstObject != null)
                {
                    if (input.IsLaser)
                    {
                        double arcRadius = GetRadius(input.FirstObject);
                        double arcDiameter = arcRadius * 2.0;
                        if (arcDiameter <= 3.0 * CommonConstants.MMScan)
                        {
                            inRadius = arcRadius / 2.0;
                            inLength = Math.PI * 2.0 * inRadius / 2.0;
                        }
                    }
                    else
                    {
                        double arcSpan = GetRadius(input.FirstObject) * 2.0;
                        if (arcSpan.LessOrEqualsInPrecision4(25.0 * millimeter))
                        {
                            inRadius = arcSpan / 4.0;
                            inLength = 0.79 * arcSpan;
                        }
                    }
                }
                outLength = millimeter;
                break;
            case CommonEnums.LeadFormulaType.ArcArc:
            case CommonEnums.LeadFormulaType.Circle:
                inRadius = 3.0 * input.LeadSize;
                inLength = (inRadius * 2.0 * 3.14 / 5.0) + input.ExtraOffset;
                if (input.FirstObject != null)
                {
                    if (input.IsLaser)
                    {
                        double holeRadius = GetRadius(input.FirstObject);
                        double holeDiameter = holeRadius * 2.0;
                        if (holeDiameter <= 3.0 * CommonConstants.MMScan)
                        {
                            inRadius = holeRadius / 2.0;
                            inLength = Math.PI * 2.0 * inRadius / 2.0;
                        }
                    }
                    else
                    {
                        double diameter = GetRadius(input.FirstObject) * 2.0;
                        if (diameter.LessOrEqualsInPrecision4(25.0 * millimeter))
                        {
                            inRadius = diameter / 4.0;
                            inLength = 0.79 * diameter;
                        }
                    }
                }
                outRadius = millimeter;
                outLength = millimeter;
                break;
            case CommonEnums.LeadFormulaType.Ellipse:
            case CommonEnums.LeadFormulaType.OnlyLine:
            case CommonEnums.LeadFormulaType.OnlyArc:
            default:
                break;
        }
        if (input.IsLaser)
        {
            outRadius = 0.0;
            outLength = 0.0;
        }
        if (ApplicationInfo.IsPipeCAM() && Configuration.GetConfiguration().PipeZeroLeadInOut)
        {
            inLength = 0.0;
            inRadius = 0.0;
            outRadius = 0.0;
            outLength = 0.0;
        }
        LeadFormulaOutput leadFormulaOutput = new()
        {
            LeadIn = new LeadMeasurement(inLength, inRadius),
            LeadOut = new LeadMeasurement(outLength, outRadius)
        };
        return leadFormulaOutput;
    }

    internal static double GetRadius(IDrawObject drawObject)
    {
        return drawObject == null
            ? 0.0
            : drawObject.ObjectType switch
            {
                CommonEnums.EShape.Curve => ((CurveParameter)drawObject.ShapeParam).Radius,
                CommonEnums.EShape.Arc3 => ((Arc3Parameter)drawObject.ShapeParam).Radius,
                CommonEnums.EShape.Circle => ((CircleParameter)drawObject.ShapeParam).Radius,
                CommonEnums.EShape.Arc or CommonEnums.EShape.Arc2 => ((ArcParameter)drawObject.ShapeParam).Radius,
                CommonEnums.EShape.Line
                    or CommonEnums.EShape.Rectangle
                    or CommonEnums.EShape.Ellipse
                    or CommonEnums.EShape.PolyLine
                    or CommonEnums.EShape.Polygon
                    or CommonEnums.EShape.Text
                    or CommonEnums.EShape.ClosedShape
                    or CommonEnums.EShape.LeadInLeadOut
                    or CommonEnums.EShape.CAMShape
                    or CommonEnums.EShape.CuttingTool
                    or CommonEnums.EShape.BezierCurve
                    or CommonEnums.EShape.PolyBezierCurve
                    or CommonEnums.EShape.Remnant
                    or CommonEnums.EShape.Dimension
                    or CommonEnums.EShape.Insert
                    or CommonEnums.EShape.Spline
                    or CommonEnums.EShape.MText
                    or CommonEnums.EShape.RectangleUsingHeightWidth
                    or CommonEnums.EShape.RectangleUsingStartPointEndPoint
                    or CommonEnums.EShape.LineUsingInputDialog
                    or CommonEnums.EShape.CircleUsingInputDialog
                    or CommonEnums.EShape.PolygonUsingInputDialog
                    or CommonEnums.EShape.EllipseUsingInputDialog
                    or CommonEnums.EShape.ErrorTool
                    or CommonEnums.EShape.Point
                    or CommonEnums.EShape.Oval
                    or CommonEnums.EShape.RadiusSlot
                    or CommonEnums.EShape.CommonCutGuide
                    or CommonEnums.EShape.CommonCutLeadGuide
                    or CommonEnums.EShape.CommonCutLeadDirectionGuide
                    or CommonEnums.EShape.JoinTool
                    or CommonEnums.EShape.Square
                    or CommonEnums.EShape.EquilateralTriangle
                    or CommonEnums.EShape.Triangle
                    or CommonEnums.EShape.IrregularShape
                    or CommonEnums.EShape.Image
                    or CommonEnums.EShape.TextMark => 0.0,
                _ => 0.0,
            };
    }
}
