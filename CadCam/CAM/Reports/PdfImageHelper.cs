using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.Shared.Core;
using SteelsCAM.CadCam.Shared.Graphics.Geometry;
using SteelsCAM.CadCam.Shared.ShapeHelpers;
using System.Collections.Generic;
using System.Linq;

namespace SteelsCAM.CadCam.CAM.Reports
{
    internal static class PdfImageHelper
    {
        public static UnitPoint GetInnerPointToDrawText(CAMShapeTool camshapeTool0, out double double0, out double double1)
        {
            double0 = 0.0;
            double1 = 0.0;
            System.ArgumentNullException.ThrowIfNull(camshapeTool0);
            RectangleF boundingBox = camshapeTool0.BoundingBox;
            bool flag;
            UnitPoint unitPoint_;
            UnitPoint unitPoint_2;
            if (flag = boundingBox.Width < boundingBox.Height)
            {
                unitPoint_ = new UnitPoint(boundingBox.X - 10.0, boundingBox.Y + (boundingBox.Height / 2.0));
                unitPoint_2 = new UnitPoint(boundingBox.X + boundingBox.Width + 10.0, boundingBox.Y + (boundingBox.Height / 2.0));
                double1 = boundingBox.Height;
            }
            else
            {
                unitPoint_ = new UnitPoint(boundingBox.X + (boundingBox.Width / 2.0), boundingBox.Y - 10.0);
                unitPoint_2 = new UnitPoint(boundingBox.X + (boundingBox.Width / 2.0), boundingBox.Y + boundingBox.Height + 10.0);
                double0 = boundingBox.Width;
            }
            LineTool? lineTool = Smethod0(camshapeTool0, unitPoint_, unitPoint_2);
            if (lineTool == null)
            {
                return UnitPoint.Empty;
            }
            if (flag)
            {
                double0 = lineTool.LineParam.Length;
            }
            else
            {
                double1 = lineTool.LineParam.Length;
            }
            return LineHelper.LineMidpointWhole(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint);
        }

        private static LineTool? Smethod0(CAMShapeTool camshapeTool_0, UnitPoint unitPoint_0, UnitPoint unitPoint_1)
        {
            double tolerance = CommonConstants.LineIntersectionTolerance;
            LightLineParameter lightLineParameter = new(unitPoint_0, unitPoint_1);
            List<UnitPoint> list = [];
            UnitPoint iP = default;
            UnitPoint iP2 = default;
            List<CloseShapeTool> list2 = [.. camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects.Union([camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer()])];
            for (int i = 0; i < list2.Count; i++)
            {
                CloseShapeTool closeShapeTool = list2[i];
                if (closeShapeTool.IsCircle)
                {
                    list2[i] = CloseShapeTool.CreateCloseShapeFromDrawObject(closeShapeTool.CloseShapeParam.DrawingObjects.First().GetPolyLine());
                }
            }
            IEnumerable<IShapeParameter> enumerable = list2.SelectMany(closeShapeTool_0 => closeShapeTool_0.LineCurvesLight);
            foreach (IShapeParameter item in enumerable)
            {
                if (item is LightCurveParameter curve)
                {
                    int num = ShapeIntersectionHelperExtended.CurveLineIntersectionExtended(curve, lightLineParameter, tolerance, ref iP, ref iP2);
                    if (num is not 0 and not 2 and 1)
                    {
                        list.Add(iP);
                    }
                }
                else if (item is LightLineParameter lightLineParameter2)
                {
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
            list = [.. list.Distinct(new UnitPointComparer(0.0001))];
            list = (!unitPoint_0.XWhole.EqualsInPrecision4(unitPoint_1.XWhole)) ? [.. list.OrderBy((UnitPoint unitPoint) => unitPoint.XWhole)] : [.. list.OrderBy((UnitPoint unitPoint) => unitPoint.YWhole)];
            if (list.Count % 2 != 0)
            {
                return null;
            }
            List<LineTool> list3 = [];
            for (int num2 = 0; num2 < list.Count; num2 += 2)
            {
                list3.Add(LineTool.GetLine(new LineParameter(list[num2], list[num2 + 1])));
            }
            return list3.OrderByDescending(lineTool_0 => lineTool_0.LineParam.Length).FirstOrDefault();
        }

    }
}
