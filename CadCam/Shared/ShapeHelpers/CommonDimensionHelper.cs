using System;
using System.Collections.Generic;
using System.Linq;
using SkiaSharp;
using SteelsCAM.CadCam.Canvases;
using SteelsCAM.CadCam.Controls.RulerControl;

namespace SteelsCAM.CadCam.ShapeHelpers
{
    public static class CommonDimensionHelper
    {
        private const double double_0 = 2.5;

        public static readonly double ArrowAngle = 30.0;

        private const double double_1 = 10.0;

        private const double double_2 = 10.0;

        private const double double_3 = 5.0;

        public static bool GetMousePointDirection(LineTool lineTool0, UnitPoint unitPoint0)
        {
            ArgumentNullException.ThrowIfNull(lineTool0);
            double degree = (lineTool0.LineParam.Angle > 90.0) ? (0.0 - (lineTool0.LineParam.Angle - 90.0)) : (90.0 - lineTool0.LineParam.Angle);
            UnitPoint startPoint = lineTool0.LineParam.StartPoint;
            lineTool0.RotateShape(degree, startPoint);
            unitPoint0 = PointHelper.GetRotatedPoint(unitPoint0, startPoint, degree);
            return unitPoint0.XWhole > startPoint.XWhole;
        }

        public static UnitPoint GetDimensionLineEP(UnitPoint unitPoint0, UnitPoint unitPoint1, double double4, double double5, CommonEnums.DimensionType dimensionType0)
        {
            UnitPoint result = UnitPoint.Null;
            switch (dimensionType0)
            {
                case CommonEnums.DimensionType.Horizontal:
                    result = new UnitPoint(unitPoint0.X, unitPoint1.Y);
                    break;
                case CommonEnums.DimensionType.Vertical:
                    result = new UnitPoint(unitPoint1.X, unitPoint0.Y);
                    break;
                case CommonEnums.DimensionType.Align:
                    result = HitUtil.LineEndpoint(unitPoint0, double4, double5, bool0: false);
                    break;
                case CommonEnums.DimensionType.Diagonal:
                case CommonEnums.DimensionType.Angular:
                case CommonEnums.DimensionType.Diameter:
                case CommonEnums.DimensionType.Radius:
                default:
                    break;
            }
            return result;
        }

        public static string GetDimensionValue(UnitPoint unitPoint0, UnitPoint unitPoint1, CommonEnums.DimensionType dimensionType0)
        {
            double num = 0.0;
            switch (dimensionType0)
            {
                case CommonEnums.DimensionType.Horizontal:
                    num = Math.Round(Math.Abs(unitPoint0.XWhole - unitPoint1.XWhole), 4);
                    break;
                case CommonEnums.DimensionType.Vertical:
                    num = Math.Round(Math.Abs(unitPoint0.YWhole - unitPoint1.YWhole), 4);
                    break;
                case CommonEnums.DimensionType.Align:
                    num = Math.Round(Math.Abs(PointHelper.Distance(unitPoint0, unitPoint1)), 4);
                    break;
                case CommonEnums.DimensionType.Diagonal:
                case CommonEnums.DimensionType.Angular:
                case CommonEnums.DimensionType.Diameter:
                case CommonEnums.DimensionType.Radius:
                default:
                    break;
            }
            return num.ToString(System.Globalization.CultureInfo.CurrentCulture);
        }

        internal static Avalonia.Size GetTextSize(string text, double height)
        {
            using SKPath outline = TextHelper.GetOutline(text, CadFont.DefaultFamily, DipHelper.PtToDip(1.0), CadFontStyle.Regular);
            SKRect bounds = outline.TightBounds;
            return bounds.Height <= 0 || !double.IsFinite(height) || height <= 0
                ? default
                : new Avalonia.Size(bounds.Width * (height / bounds.Height), height);
        }

        public static TextParameter GetTextParameter(UnitPoint StartPoint, string Text, double FontSize)
        {
            TextParameter textParameter = new(StartPoint, Text)
            {
                FillText = true,
                FontSize = FontSize,
                TextWidth = 0.0
            };
            return textParameter;
        }

        public static LineTool GetArrowLine(UnitPoint unitPoint0, double double4, double double5, double double6)
        {
            UnitPoint p = HitUtil.LineEndpoint(unitPoint0, ConversionHelper.DegressToRadians(double4 + double5), double6, bool0: false);
            LineParameter lineParameter_ = new(unitPoint0, p);
            return LineTool.GetLine(lineParameter_);
        }

        public static LineTool GetDimensionLine(UnitPoint unitPoint0, UnitPoint unitPoint1, double double4, double double5, CommonEnums.DimensionType dimensionType0)
        {
            UnitPoint dimensionLineEP = GetDimensionLineEP(unitPoint0, unitPoint1, double4, double5, dimensionType0);
            LineParameter lineParameter_ = new(unitPoint0, dimensionLineEP);
            return LineTool.GetLine(lineParameter_);
        }

        public static ConnectingLineDetails GetConnectingLine(UnitPoint unitPoint0, UnitPoint unitPoint1)
        {
            ConnectingLineDetails connectingLineDetails = new();
            LineParameter lineParameter_ = new(unitPoint0, unitPoint1);
            connectingLineDetails.Line = LineTool.GetLine(lineParameter_);
            connectingLineDetails.MidPoint = connectingLineDetails.Line.GetCenterPoint();
            return connectingLineDetails;
        }

        public static LineTool GetBrokenConnectingLine(UnitPoint unitPoint0, UnitPoint unitPoint1, double double4)
        {
            double num = LineHelper.LineAngle(unitPoint0, unitPoint1);
            UnitPoint p = HitUtil.LineEndpoint(unitPoint0, ConversionHelper.DegressToRadians(num), double4, bool0: false);
            return LineTool.GetLine(new LineParameter(unitPoint1, p));
        }

        public static void DecideLineStartPointEndPoint(ref UnitPoint unitPoint0, ref UnitPoint unitPoint1)
        {
            if (unitPoint0.YWhole > unitPoint1.YWhole)
            {
                (unitPoint1, unitPoint0) = (unitPoint0, unitPoint1);
            }
        }

        public static IReadOnlyList<IDrawObject> GetAssociatedDimensions(CommonCanvas wpfcommonCanvas0, IReadOnlyList<IDrawObject>? list0 = null)
        {
            List<IDrawObject> list = [];
            ArgumentNullException.ThrowIfNull(wpfcommonCanvas0);
            if (wpfcommonCanvas0.DataModel.InactiveLayer.Objects != null && wpfcommonCanvas0.DataModel.InactiveLayer.Objects.Any())
            {
                List<IDrawObject> list2 = (list0 == null) ? [.. wpfcommonCanvas0.DataModel.SelectedObjects.Where((IDrawObject idrawObject_0) => idrawObject_0.ObjectType != CommonEnums.eShape.Dimension)] : [.. list0.Where((IDrawObject idrawObject_0) => idrawObject_0.ObjectType != CommonEnums.eShape.Dimension)];
                {
                    foreach (DimensionTool dimensionTool_0 in wpfcommonCanvas0.DataModel.InactiveLayer.Objects.ToList().Cast<DimensionTool>())
                    {
                        bool flag = true;
                        if (dimensionTool_0.DimensionParam.AssociatedIDrawObjects.Count > 1)
                        {
                            using List<string>.Enumerator enumerator2 = dimensionTool_0.DimensionParam.AssociatedIDrawObjects.GetEnumerator();
                            while (enumerator2.MoveNext())
                            {
                                Predicate<IDrawObject>? predicate = null;
                                string string_0 = enumerator2.Current;
                                predicate = idrawObject_0 => idrawObject_0.Id == string_0;
                                if (!list2.Exists(predicate))
                                {
                                    flag = false;
                                    break;
                                }
                            }
                        }
                        else
                        {
                            if (dimensionTool_0.DimensionParam.AssociatedIDrawObjects.Count != 1)
                            {
                                flag = false;
                                continue;
                            }
                            if (!list2.Exists(idrawObject_0 => idrawObject_0.Id == dimensionTool_0.DimensionParam.AssociatedIDrawObjects.FirstOrDefault()))
                            {
                                flag = false;
                                continue;
                            }
                        }
                        if (flag)
                        {
                            list.Add(dimensionTool_0);
                        }
                    }
                    return list;
                }
            }
            return list;
        }

        public static double GetDimensionTextSize()
        {
            double num = double_1 * CommonConstants.MMScan;
            return DipHelper.PtToDip(num);
        }

        public static double GetDimensionArrowLength()
        {
            return double_0 * CommonConstants.MMScan;
        }

        public static double GetConnectingLineMinLength()
        {
            return double_2 * CommonConstants.MMScan;
        }

        public static double GetDimensionTextGuideLineLength()
        {
            return double_3 * CommonConstants.MMScan;
        }

    }
}
