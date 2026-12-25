using SteelsFab.CadCam.CAM.Connections;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Diagnostics;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SteelsFab.CadCam.Shared.Core
{
    internal static class MarkingHelper
    {
        public static List<CloseShapeTool> GetMarkingShapes(List<IDrawObject> list0)
        {
            list0 = [.. list0.Where(idrawObject_0 => idrawObject_0.OperationMode.Mode == CommonEnums.EOperationMode.Marking)];
            return GetMarkingCloseShapes(list0);
        }

        public static List<CloseShapeTool> GetMarkingCloseShapes(IReadOnlyList<IDrawObject> list0)
        {
            List<CloseShapeTool> list = Smethod0(list0, CommonConstants.CheckCloseShapeTolerance);
            if (!list.IsNullOrEmpty())
            {
                list.ForEach(closeShapeTool_0 =>
                {
                    closeShapeTool_0.OperationMode.Mode = CommonEnums.EOperationMode.Marking;
                });
            }
            return list;
        }

        private static List<CloseShapeTool> Smethod0(IReadOnlyList<IDrawObject> list_0, double double_0)
        {
            List<CloseShapeTool> list = [];
            List<IDrawObject> list2 = [];
            List<IDrawObject> list3 = [];
            if (list_0.IsNullOrEmpty())
            {
                return list;
            }
            foreach (IDrawObject item in list_0)
            {
                if (item.IsCloseShape)
                {
                    List<IDrawObject> list4 = [item];
                    CloseShapeTool closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(list4)
                        ?? throw new InvalidOperationException("A single drawing object must produce a close shape.");
                    list.Add(closeShapeTool);
                }
                else
                {
                    list2.Add(item);
                }
            }
            for (int i = 0; i < list2.Count; i++)
            {
                IDrawObject drawObject = list2[i];
                switch (drawObject.ObjectType)
                {
                    case CommonEnums.EShape.Arc:
                        {
                            ArcParameter arcParameter = (ArcParameter)drawObject.ShapeParam;
                            IDrawObject drawObject2 = ShapeFactory.CreateShape(CommonEnums.EShape.Curve, new CurveParameter(arcParameter.CenterPoint, arcParameter.Radius, arcParameter.StartPoint, arcParameter.EndPoint, arcParameter.Direction));
                            drawObject2.Id = drawObject.Id;
                            drawObject2.OperationMode = drawObject.OperationMode;
                            list3.Add(drawObject2);
                            break;
                        }
                    case CommonEnums.EShape.Line or CommonEnums.EShape.Circle or CommonEnums.EShape.Ellipse or
                        CommonEnums.EShape.Polygon or CommonEnums.EShape.Text or CommonEnums.EShape.ClosedShape or
                        CommonEnums.EShape.LeadInLeadOut or CommonEnums.EShape.CAMShape or
                        CommonEnums.EShape.CuttingTool or CommonEnums.EShape.Arc2 or CommonEnums.EShape.Arc3 or
                        CommonEnums.EShape.BezierCurve or CommonEnums.EShape.PolyBezierCurve or
                        CommonEnums.EShape.Remnant or CommonEnums.EShape.Curve or CommonEnums.EShape.Dimension or
                        CommonEnums.EShape.Insert or CommonEnums.EShape.Spline or CommonEnums.EShape.MText or
                        CommonEnums.EShape.RectangleUsingHeightWidth or
                        CommonEnums.EShape.RectangleUsingStartPointEndPoint or
                        CommonEnums.EShape.LineUsingInputDialog or CommonEnums.EShape.CircleUsingInputDialog or
                        CommonEnums.EShape.PolygonUsingInputDialog or CommonEnums.EShape.EllipseUsingInputDialog or
                        CommonEnums.EShape.ErrorTool or CommonEnums.EShape.Point or CommonEnums.EShape.Oval or
                        CommonEnums.EShape.RadiusSlot or CommonEnums.EShape.CommonCutGuide or
                        CommonEnums.EShape.CommonCutLeadGuide or CommonEnums.EShape.CommonCutLeadDirectionGuide or
                        CommonEnums.EShape.JoinTool or CommonEnums.EShape.Square or
                        CommonEnums.EShape.EquilateralTriangle or CommonEnums.EShape.Triangle or
                        CommonEnums.EShape.IrregularShape or CommonEnums.EShape.Image or
                        CommonEnums.EShape.TextMark:
                    default:
                        list3.Add(drawObject);
                        break;
                    case CommonEnums.EShape.Rectangle:
                    case CommonEnums.EShape.PolyLine:
                        {
                            UnitPoint[] polylinePoints = drawObject.GetPolylinePoints(isAllPoints: true);
                            if (polylinePoints[0] == polylinePoints[^1])
                            {
                                List<UnitPoint> list5 = [.. polylinePoints.Take(polylinePoints.Length - 1).Distinct()];
                                list5.Add(polylinePoints[0]);
                                polylinePoints = [.. list5];
                            }
                            else
                            {
                                polylinePoints = [.. polylinePoints.Distinct()];
                            }
                            list3.Add(PolyLineTool.GetPolyLine(polylinePoints));
                            break;
                        }
                }
            }
            double num = list_0.Min(Utils.CalculatePerimeter);
            if (num < double_0)
            {
                double_0 = num / 2.0;
            }
            IReadOnlyList<List<IDrawObject>> connectedObjectsCollection = ConnectionHelper.GetConnectedObjectsCollection(double_0, list3);
            if (connectedObjectsCollection.IsNullOrEmpty())
            {
                return list;
            }
            foreach (List<IDrawObject> item2 in connectedObjectsCollection)
            {
                for (int num2 = 0; num2 < item2.Count; num2++)
                {
                    IDrawObject drawObject3 = item2[num2];
                    if (drawObject3.ObjectType == CommonEnums.EShape.Curve)
                    {
                        CurveParameter curveParameter = (CurveParameter)drawObject3.ShapeParam;
                        if (curveParameter.Direction == CommonEnums.EArc3PDirection.kCW)
                        {
                            curveParameter.ChangeParameterOrder();
                        }
                        IDrawObject drawObject4 = ShapeFactory.CreateShape(CommonEnums.EShape.Arc, new ArcParameter(curveParameter.CenterPoint, curveParameter.Radius, curveParameter.StartAngle, curveParameter.EndAngle));
                        drawObject4.Id = drawObject3.Id;
                        drawObject4.OperationMode = drawObject3.OperationMode;
                        drawObject4.MarkingGroupId = drawObject3.MarkingGroupId;
                        item2[num2] = drawObject4;
                    }
                }
                CloseShapeTool closeShapeTool2 = CloseShapeTool.CreateCloseShapeFromShapes(item2)
                    ?? throw new InvalidOperationException("A connected marking group must not be empty.");
                closeShapeTool2.IsOuterShape = false;
                closeShapeTool2.MarkingGroupId = (closeShapeTool2.CloseShapeParam.DrawingObjects.FirstOrDefault() ?? throw new UnreachableException("FirstOrDefault has no value.")).MarkingGroupId;
                list.Add(closeShapeTool2);
            }
            return list;
        }

        public static List<CloseShapeTool> GetConnectedShapes(IReadOnlyList<IDrawObject> list0, double double0)
        {
            return Smethod0(list0, double0);
        }

    }
}
