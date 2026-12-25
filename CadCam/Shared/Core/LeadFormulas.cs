using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System;
using SteelsFab.CadCam.CAM.Lead;

internal class LeadFormulas
{
    internal static double GetMovedLeadInLength(Configuration configuration)
    {
        double cuttingOffset = GetCuttingOffset(configuration, isOuterLead: false);
        return LeadHelper.GetPiercingHoleRadius(cuttingOffset) * 2.0 * 2.0;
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

    internal static double GetCommonCutLeadLength(Configuration configuration, bool isOuterLead)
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
        switch (input.FormulaType)
        {
            case CommonEnums.LeadFormulaType.OnlyLine:
                length = (2.0 * input.LeadSize) + input.ExtraOffset;
                break;
            case CommonEnums.LeadFormulaType.Circle:
            case CommonEnums.LeadFormulaType.OnlyArc:
                radius = 3.0 * input.LeadSize;
                length = (radius * 2.0 * 3.14 / 5.0) + input.ExtraOffset;
                FitLeadInToHole(input, ref radius, ref length);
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
                FitLeadInToHole(input, ref inRadius, ref inLength);
                outLength = millimeter;
                break;
            case CommonEnums.LeadFormulaType.ArcArc:
            case CommonEnums.LeadFormulaType.Circle:
                inRadius = 3.0 * input.LeadSize;
                inLength = (inRadius * 2.0 * 3.14 / 5.0) + input.ExtraOffset;
                FitLeadInToHole(input, ref inRadius, ref inLength);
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

    // A small hole has no room for the normal lead-in arc, so the arc is sized from the hole.
    private static void FitLeadInToHole(LeadFormulaInput input, ref double radius, ref double length)
    {
        if (input.FirstObject == null)
        {
            return;
        }
        double holeRadius = GetRadius(input.FirstObject);
        double holeDiameter = holeRadius * 2.0;
        if (input.IsLaser)
        {
            if (holeDiameter <= 3.0 * CommonConstants.MMScan)
            {
                radius = holeRadius / 2.0;
                length = Math.PI * 2.0 * radius / 2.0;
            }
        }
        else if (holeDiameter.LessOrEqualsInPrecision4(25.0 * CommonConstants.MMScan))
        {
            radius = holeDiameter / 4.0;
            length = 0.79 * holeDiameter;
        }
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
