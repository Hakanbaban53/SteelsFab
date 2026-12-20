using System;
using System.Collections.Generic;
using System.Linq;
using SkiaSharp;
using SteelsCAM.CadCam.Canvases;
using SteelsCAM.CadCam.Controls.RulerControl;

namespace SteelsCAM.CadCam.ShapeHelpers
{
    public class CommonDimensionHelper
    {
        private static double double_0 = 2.5;

        public static double ArrowAngle = 30.0;

        private static double double_1 = 10.0;

        private static double double_2 = 10.0;

        private static double double_3 = 5.0;

        public static bool GetMousePointDirection(LineTool lineTool_0, UnitPoint unitPoint_0)
        {
            double degree = (lineTool_0.LineParam.Angle > 90.0) ? (0.0 - (lineTool_0.LineParam.Angle - 90.0)) : (90.0 - lineTool_0.LineParam.Angle);
            UnitPoint startPoint = lineTool_0.LineParam.StartPoint;
            lineTool_0.RotateShape(degree, startPoint);
            unitPoint_0 = PointHelper.GetRotatedPoint(unitPoint_0, startPoint, degree);
            if (!(unitPoint_0.XWhole > startPoint.XWhole))
            {
                return false;
            }
            return true;
        }

        public static UnitPoint GetDimensionLineEP(UnitPoint unitPoint_0, UnitPoint unitPoint_1, double double_4, double double_5, CommonEnums.DimensionType dimensionType_0)
        {
            UnitPoint result = UnitPoint.Null;
            switch (dimensionType_0)
            {
                case CommonEnums.DimensionType.Horizontal:
                    result = new UnitPoint(unitPoint_0.X, unitPoint_1.Y);
                    break;
                case CommonEnums.DimensionType.Vertical:
                    result = new UnitPoint(unitPoint_1.X, unitPoint_0.Y);
                    break;
                case CommonEnums.DimensionType.Align:
                    result = HitUtil.LineEndpoint(unitPoint_0, double_4, double_5, bool_0: false);
                    break;
            }
            return result;
        }

        public static string GetDimensionValue(UnitPoint unitPoint_0, UnitPoint unitPoint_1, CommonEnums.DimensionType dimensionType_0)
        {
            double num = 0.0;
            switch (dimensionType_0)
            {
                case CommonEnums.DimensionType.Horizontal:
                    num = Math.Round(Math.Abs(unitPoint_0.XWhole - unitPoint_1.XWhole), 4);
                    break;
                case CommonEnums.DimensionType.Vertical:
                    num = Math.Round(Math.Abs(unitPoint_0.YWhole - unitPoint_1.YWhole), 4);
                    break;
                case CommonEnums.DimensionType.Align:
                    num = Math.Round(Math.Abs(PointHelper.Distance(unitPoint_0, unitPoint_1)), 4);
                    break;
            }
            return num.ToString();
        }

        internal static Avalonia.Size GetTextSize(string text, double height)
        {
            using SKPath outline = TextHelper.GetOutline(text, CadFont.DefaultFamily, DipHelper.PtToDip(1.0), CadFontStyle.Regular);
            SKRect bounds = outline.TightBounds;
            if (bounds.Height <= 0 || !double.IsFinite(height) || height <= 0)
            {
                return default;
            }

            return new Avalonia.Size(bounds.Width * (height / bounds.Height), height);
        }

        public static TextParameter GetTextParameter(UnitPoint StartPoint, string Text, double FontSize)
        {
            TextParameter textParameter = new(StartPoint, Text);
            textParameter.FillText = true;
            textParameter.FontSize = FontSize;
            textParameter.TextWidth = 0.0;
            return textParameter;
        }

        public static LineTool GetArrowLine(UnitPoint unitPoint_0, double double_4, double double_5, double double_6)
        {
            UnitPoint p = HitUtil.LineEndpoint(unitPoint_0, ConversionHelper.DegressToRadians(double_4 + double_5), double_6, bool_0: false);
            LineParameter lineParameter_ = new(unitPoint_0, p);
            return LineTool.GetLine(lineParameter_);
        }

        public static LineTool GetDimensionLine(UnitPoint unitPoint_0, UnitPoint unitPoint_1, double double_4, double double_5, CommonEnums.DimensionType dimensionType_0)
        {
            UnitPoint dimensionLineEP = GetDimensionLineEP(unitPoint_0, unitPoint_1, double_4, double_5, dimensionType_0);
            LineParameter lineParameter_ = new(unitPoint_0, dimensionLineEP);
            return LineTool.GetLine(lineParameter_);
        }

        public static ConnectingLineDetails GetConnectingLine(UnitPoint unitPoint_0, UnitPoint unitPoint_1)
        {
            ConnectingLineDetails connectingLineDetails = new();
            LineParameter lineParameter_ = new(unitPoint_0, unitPoint_1);
            connectingLineDetails.Line = LineTool.GetLine(lineParameter_);
            connectingLineDetails.MidPoint = connectingLineDetails.Line.GetCenterPoint();
            return connectingLineDetails;
        }

        public static LineTool GetBrokenConnectingLine(UnitPoint unitPoint_0, UnitPoint unitPoint_1, double double_4)
        {
            double num = LineHelper.LineAngle(unitPoint_0, unitPoint_1);
            UnitPoint p = HitUtil.LineEndpoint(unitPoint_0, ConversionHelper.DegressToRadians(num), double_4, bool_0: false);
            return LineTool.GetLine(new LineParameter(unitPoint_1, p));
        }

        public static void DecideLineStartPointEndPoint(ref UnitPoint unitPoint_0, ref UnitPoint unitPoint_1)
        {
            if (unitPoint_0.YWhole > unitPoint_1.YWhole)
            {
                UnitPoint unitPoint = unitPoint_0;
                unitPoint_0 = unitPoint_1;
                unitPoint_1 = unitPoint;
            }
        }

        public static List<IDrawObject> GetAssociatedDimensions(CommonCanvas wpfcommonCanvas_0, List<IDrawObject> list_0 = null)
        {
            List<IDrawObject> list = new();
            if (wpfcommonCanvas_0.DataModel.InactiveLayer.Objects != null && wpfcommonCanvas_0.DataModel.InactiveLayer.Objects.Count() != 0)
            {
                List<IDrawObject> list2 = (list_0 == null) ? wpfcommonCanvas_0.DataModel.SelectedObjects.Where((IDrawObject idrawObject_0) => idrawObject_0.ObjectType != CommonEnums.eShape.Dimension).ToList() : list_0.Where((IDrawObject idrawObject_0) => idrawObject_0.ObjectType != CommonEnums.eShape.Dimension).ToList();
                {
                    foreach (DimensionTool dimensionTool_0 in wpfcommonCanvas_0.DataModel.InactiveLayer.Objects.ToList())
                    {
                        bool flag = true;
                        if (dimensionTool_0.DimensionParam.AssociatedIDrawObjects.Count > 1)
                        {
                            using List<string>.Enumerator enumerator2 = dimensionTool_0.DimensionParam.AssociatedIDrawObjects.GetEnumerator();
                            while (enumerator2.MoveNext())
                            {
                                Predicate<IDrawObject> predicate = null;
                                string string_0 = enumerator2.Current;
                                predicate = (IDrawObject idrawObject_0) => idrawObject_0.Id == string_0;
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
                            if (!list2.Exists((IDrawObject idrawObject_0) => idrawObject_0.Id == dimensionTool_0.DimensionParam.AssociatedIDrawObjects.FirstOrDefault()))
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
