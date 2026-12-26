using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Collections.Generic;
using System.Linq;

namespace SteelsFab.CadCam.CAM.Reports
{
    internal static class PdfImageHelper
    {
        public static UnitPoint GetInnerPointToDrawText(CAMShapeTool camShapeTool, out double width, out double height)
        {
            width = 0.0;
            height = 0.0;
            System.ArgumentNullException.ThrowIfNull(camShapeTool);
            RectangleF boundingBox = camShapeTool.BoundingBox;
            bool flag;
            UnitPoint firstUnitPoint;
            UnitPoint unitPoint;
            if (flag = boundingBox.Width < boundingBox.Height)
            {
                firstUnitPoint = new UnitPoint(boundingBox.X - 10.0, boundingBox.Y + (boundingBox.Height / 2.0));
                unitPoint = new UnitPoint(boundingBox.X + boundingBox.Width + 10.0, boundingBox.Y + (boundingBox.Height / 2.0));
                height = boundingBox.Height;
            }
            else
            {
                firstUnitPoint = new UnitPoint(boundingBox.X + (boundingBox.Width / 2.0), boundingBox.Y - 10.0);
                unitPoint = new UnitPoint(boundingBox.X + (boundingBox.Width / 2.0), boundingBox.Y + boundingBox.Height + 10.0);
                width = boundingBox.Width;
            }
            LineTool? lineTool = ClipLineToPart(camShapeTool, firstUnitPoint, unitPoint);
            if (lineTool == null)
            {
                return UnitPoint.Empty;
            }
            if (flag)
            {
                width = lineTool.LineParam.Length;
            }
            else
            {
                height = lineTool.LineParam.Length;
            }
            return LineHelper.LineMidpointWhole(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint);
        }

        private static LineTool? ClipLineToPart(CAMShapeTool camShape, UnitPoint firstUnitPoint, UnitPoint secondUnitPoint)
        {
            double tolerance = CommonConstants.LineIntersectionTolerance;
            LightLineParameter lightLineParameter = new(firstUnitPoint, secondUnitPoint);
            List<UnitPoint> list = [];
            UnitPoint iP = default;
            UnitPoint iP2 = default;
            List<CloseShapeTool> closeShapes = [.. camShape.CAMShapeParam.ClosedShapeInnerObjects.Union([camShape.CAMShapeParam.RequireClosedShapeOuterLayer()])];
            for (int i = 0; i < closeShapes.Count; i++)
            {
                CloseShapeTool closeShapeTool = closeShapes[i];
                if (closeShapeTool.IsCircle)
                {
                    closeShapes[i] = CloseShapeTool.CreateCloseShapeFromDrawObject(closeShapeTool.CloseShapeParam.DrawingObjects.First().GetPolyLine());
                }
            }
            IEnumerable<IShapeParameter> enumerable = closeShapes.SelectMany(closeShape => closeShape.LineCurvesLight);
            foreach (IShapeParameter item in enumerable)
            {
                if (item is LightCurveParameter curve)
                {
                    int num = ShapeIntersectionHelper.CurveLineIntersectionExtended(curve, lightLineParameter, tolerance, ref iP, ref iP2);
                    if (num is not 0 and not 2 and 1)
                    {
                        list.Add(iP);
                    }
                }
                else if (item is LightLineParameter otherLightLineParameter)
                {
                    switch (ShapeIntersectionHelper.LineLineIntersectionExtended(otherLightLineParameter, lightLineParameter, tolerance, ref iP))
                    {
                        case 1:
                            list.Add(iP);
                            break;
                        default:
                            list.Add((otherLightLineParameter.Y1 > otherLightLineParameter.Y2) ? new UnitPoint(otherLightLineParameter.X1, otherLightLineParameter.Y1) : new UnitPoint(otherLightLineParameter.X2, otherLightLineParameter.Y2));
                            break;
                        case 0:
                            break;
                    }
                }
            }
            list = [.. list.Distinct(new UnitPointComparer(0.0001))];
            list = (!firstUnitPoint.XWhole.EqualsInPrecision4(secondUnitPoint.XWhole)) ? [.. list.OrderBy((UnitPoint unitPoint) => unitPoint.XWhole)] : [.. list.OrderBy((UnitPoint unitPoint) => unitPoint.YWhole)];
            if (list.Count % 2 != 0)
            {
                return null;
            }
            List<LineTool> lines = [];
            for (int index = 0; index < list.Count; index += 2)
            {
                lines.Add(LineTool.GetLine(new LineParameter(list[index], list[index + 1])));
            }
            return lines.OrderByDescending(line => line.LineParam.Length).FirstOrDefault();
        }

    }
}
