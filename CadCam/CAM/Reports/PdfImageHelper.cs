using System.Collections.Generic;
using System.Linq;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.DrawingGeometry;

namespace SteelsCAM.CadCam
{
    public class PdfImageHelper
    {
        public static UnitPoint GetInnerPointToDrawText(CAMShapeTool camshapeTool_0, out double double_0, out double double_1)
        {
            double_0 = 0.0;
            double_1 = 0.0;
            RectangleF boundingBox = camshapeTool_0.BoundingBox;
            bool flag;
            UnitPoint unitPoint_;
            UnitPoint unitPoint_2;
            if (flag = boundingBox.Width < boundingBox.Height)
            {
                unitPoint_ = new UnitPoint(boundingBox.X - 10.0, boundingBox.Y + boundingBox.Height / 2.0);
                unitPoint_2 = new UnitPoint(boundingBox.X + boundingBox.Width + 10.0, boundingBox.Y + boundingBox.Height / 2.0);
                double_1 = boundingBox.Height;
            }
            else
            {
                unitPoint_ = new UnitPoint(boundingBox.X + boundingBox.Width / 2.0, boundingBox.Y - 10.0);
                unitPoint_2 = new UnitPoint(boundingBox.X + boundingBox.Width / 2.0, boundingBox.Y + boundingBox.Height + 10.0);
                double_0 = boundingBox.Width;
            }
            LineTool lineTool = smethod_0(camshapeTool_0, unitPoint_, unitPoint_2);
            if (lineTool == null)
            {
                return UnitPoint.Empty;
            }
            if (flag)
            {
                double_0 = lineTool.LineParam.Length;
            }
            else
            {
                double_1 = lineTool.LineParam.Length;
            }
            return LineHelper.LineMidpointWhole(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint);
        }

        private static LineTool smethod_0(CAMShapeTool camshapeTool_0, UnitPoint unitPoint_0, UnitPoint unitPoint_1)
        {
            double tolerance = CommonConstants.LineIntersectionTolerance;
            LightLineParameter lightLineParameter = new(unitPoint_0, unitPoint_1);
            List<UnitPoint> list = new();
            UnitPoint iP = default;
            UnitPoint iP2 = default;
            List<CloseShapeTool> list2 = camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects.Union(new List<CloseShapeTool> { camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer }).ToList();
            for (int i = 0; i < list2.Count; i++)
            {
                CloseShapeTool closeShapeTool = list2[i];
                if (closeShapeTool.IsCircle)
                {
                    list2[i] = CloseShapeTool.CreateCloseShapeFromDrawObject(closeShapeTool.CloseShapeParam.DrawingObjects.First().GetPolyLine());
                }
            }
            IEnumerable<IShapeParameter> enumerable = list2.SelectMany((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.LineCurvesLight);
            foreach (IShapeParameter item in enumerable)
            {
                if (item is LightCurveParameter)
                {
                    LightCurveParameter curve = item as LightCurveParameter;
                    int num = ShapeIntersectionHelperExtended.CurveLineIntersectionExtended(curve, lightLineParameter, tolerance, ref iP, ref iP2);
                    if (num != 0 && num != 2 && num == 1)
                    {
                        list.Add(iP);
                    }
                }
                else if (item is LightLineParameter)
                {
                    LightLineParameter lightLineParameter2 = item as LightLineParameter;
                    switch (ShapeIntersectionHelperExtended.LineLineIntersectionExtended(lightLineParameter2, lightLineParameter, tolerance, ref iP))
                    {
                        case 1:
                            list.Add(iP);
                            break;
                        default:
                            list.Add((lightLineParameter2.Y1 > lightLineParameter2.Y2) ? new UnitPoint(lightLineParameter2.X1, lightLineParameter2.Y1) : new UnitPoint(lightLineParameter2.X2, lightLineParameter2.Y2));
                            break;
                        case 0:
                            break;
                    }
                }
            }
            list = list.Distinct(new UnitPointComparer(0.0001)).ToList();
            list = (!unitPoint_0.XWhole.EqualsInPrecision4(unitPoint_1.XWhole)) ? list.OrderBy((UnitPoint unitPoint) => unitPoint.XWhole).ToList() : list.OrderBy((UnitPoint unitPoint) => unitPoint.YWhole).ToList();
            if (list.Count % 2 != 0)
            {
                return null;
            }
            List<LineTool> list3 = new();
            for (int num2 = 0; num2 < list.Count; num2 += 2)
            {
                list3.Add(LineTool.GetLine(new LineParameter(list[num2], list[num2 + 1])));
            }
            return list3.OrderByDescending((LineTool lineTool_0) => lineTool_0.LineParam.Length).FirstOrDefault();
        }

    }
}
