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
        public static List<CloseShapeTool> GetMarkingShapes(List<IDrawObject> drawObjects)
        {
            drawObjects = [.. drawObjects.Where(drawObject => drawObject.OperationMode.Mode == CommonEnums.EOperationMode.Marking)];
            return GetMarkingCloseShapes(drawObjects);
        }

        public static List<CloseShapeTool> GetMarkingCloseShapes(IReadOnlyList<IDrawObject> drawObjects)
        {
            List<CloseShapeTool> shapes = BuildShapes(drawObjects, CommonConstants.CheckCloseShapeTolerance);
            if (!shapes.IsNullOrEmpty())
            {
                shapes.ForEach(shape =>
                {
                    shape.OperationMode.Mode = CommonEnums.EOperationMode.Marking;
                });
            }
            return shapes;
        }

        private static List<CloseShapeTool> BuildShapes(IReadOnlyList<IDrawObject> drawObjects, double tolerance)
        {
            List<CloseShapeTool> shapes = [];
            List<IDrawObject> openObjects = [];
            List<IDrawObject> segments = [];
            if (drawObjects.IsNullOrEmpty())
            {
                return shapes;
            }
            foreach (IDrawObject item in drawObjects)
            {
                if (item.IsCloseShape)
                {
                    List<IDrawObject> single = [item];
                    CloseShapeTool closedShape = CloseShapeTool.CreateCloseShapeFromShapes(single)
                        ?? throw new InvalidOperationException("A single drawing object must produce a close shape.");
                    shapes.Add(closedShape);
                }
                else
                {
                    openObjects.Add(item);
                }
            }
            for (int i = 0; i < openObjects.Count; i++)
            {
                IDrawObject drawObject = openObjects[i];
                switch (drawObject.ObjectType)
                {
                    case CommonEnums.EShape.Arc:
                        {
                            ArcParameter arcParameter = (ArcParameter)drawObject.ShapeParam;
                            IDrawObject curve = ShapeFactory.CreateShape(CommonEnums.EShape.Curve, new CurveParameter(arcParameter.CenterPoint, arcParameter.Radius, arcParameter.StartPoint, arcParameter.EndPoint, arcParameter.Direction));
                            curve.Id = drawObject.Id;
                            curve.OperationMode = drawObject.OperationMode;
                            segments.Add(curve);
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
                        segments.Add(drawObject);
                        break;
                    case CommonEnums.EShape.Rectangle:
                    case CommonEnums.EShape.PolyLine:
                        {
                            UnitPoint[] polylinePoints = drawObject.GetPolylinePoints(isAllPoints: true);
                            if (polylinePoints[0] == polylinePoints[^1])
                            {
                                List<UnitPoint> distinctPoints = [.. polylinePoints.Take(polylinePoints.Length - 1).Distinct()];
                                distinctPoints.Add(polylinePoints[0]);
                                polylinePoints = [.. distinctPoints];
                            }
                            else
                            {
                                polylinePoints = [.. polylinePoints.Distinct()];
                            }
                            segments.Add(PolyLineTool.GetPolyLine(polylinePoints));
                            break;
                        }
                }
            }
            double shortestPerimeter = drawObjects.Min(Utils.CalculatePerimeter);
            if (shortestPerimeter < tolerance)
            {
                tolerance = shortestPerimeter / 2.0;
            }
            IReadOnlyList<List<IDrawObject>> connectedObjectsCollection = ConnectionHelper.GetConnectedObjectsCollection(tolerance, segments);
            if (connectedObjectsCollection.IsNullOrEmpty())
            {
                return shapes;
            }
            foreach (List<IDrawObject> group in connectedObjectsCollection)
            {
                for (int index = 0; index < group.Count; index++)
                {
                    IDrawObject connected = group[index];
                    if (connected.ObjectType == CommonEnums.EShape.Curve)
                    {
                        CurveParameter curveParameter = (CurveParameter)connected.ShapeParam;
                        if (curveParameter.Direction == CommonEnums.EArc3PDirection.kCW)
                        {
                            curveParameter.ChangeParameterOrder();
                        }
                        IDrawObject arc = ShapeFactory.CreateShape(CommonEnums.EShape.Arc, new ArcParameter(curveParameter.CenterPoint, curveParameter.Radius, curveParameter.StartAngle, curveParameter.EndAngle));
                        arc.Id = connected.Id;
                        arc.OperationMode = connected.OperationMode;
                        arc.MarkingGroupId = connected.MarkingGroupId;
                        group[index] = arc;
                    }
                }
                CloseShapeTool groupShape = CloseShapeTool.CreateCloseShapeFromShapes(group)
                    ?? throw new InvalidOperationException("A connected marking group must not be empty.");
                groupShape.IsOuterShape = false;
                groupShape.MarkingGroupId = (groupShape.CloseShapeParam.DrawingObjects.FirstOrDefault() ?? throw new UnreachableException("FirstOrDefault has no value.")).MarkingGroupId;
                shapes.Add(groupShape);
            }
            return shapes;
        }

        public static List<CloseShapeTool> GetConnectedShapes(IReadOnlyList<IDrawObject> drawObjects, double tolerance)
        {
            return BuildShapes(drawObjects, tolerance);
        }

    }
}
