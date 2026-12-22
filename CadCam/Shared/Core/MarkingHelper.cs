using System;
using System.Collections.Generic;
using System.Linq;
using SteelsCAM.CadCam.ShapeHelpers;

namespace SteelsCAM.CadCam
{
    public static class MarkingHelper
    {
        public static List<CloseShapeTool> GetMarkingShapes(List<IDrawObject> list0)
        {
            list0 = [.. list0.Where(idrawObject_0 => idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.Marking)];
            return GetMarkingCloseShapes(list0);
        }

        public static List<CloseShapeTool> GetMarkingCloseShapes(List<IDrawObject> list0)
        {
            List<CloseShapeTool> list = Smethod0(list0, CommonConstants.CheckCloseShapeTolerance);
            if (!list.IsNullOrEmpty())
            {
                list.ForEach(closeShapeTool_0 =>
                {
                    closeShapeTool_0.OperationMode.Mode = CommonEnums.eOperationMode.Marking;
                });
            }
            return list;
        }

        private static List<CloseShapeTool> Smethod0(List<IDrawObject> list_0, double double_0)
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
                    CloseShapeTool closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(list4);
                    if (closeShapeTool != null)
                    {
                        list.Add(closeShapeTool);
                    }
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
                    case CommonEnums.eShape.Arc:
                        {
                            ArcParameter? arcParameter = drawObject.ShapeParam as ArcParameter;
                            IDrawObject drawObject2 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, new CurveParameter(arcParameter.CenterPoint, arcParameter.Radius, arcParameter.StartPoint, arcParameter.EndPoint, arcParameter.Direction));
                            drawObject2.Id = drawObject.Id;
                            drawObject2.OperationMode = drawObject.OperationMode;
                            list3.Add(drawObject2);
                            break;
                        }
                    default:
                        list3.Add(drawObject);
                        break;
                    case CommonEnums.eShape.Rectangle:
                    case CommonEnums.eShape.PolyLine:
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
                    if (drawObject3.ObjectType == CommonEnums.eShape.Curve)
                    {
                        CurveParameter? curveParameter = drawObject3.ShapeParam as CurveParameter;
                        if (curveParameter.Direction == CommonEnums.eArc3PDirection.kCW)
                        {
                            curveParameter.ChangeParameterOrder();
                        }
                        IDrawObject drawObject4 = ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(curveParameter.CenterPoint, curveParameter.Radius, curveParameter.StartAngle, curveParameter.EndAngle));
                        drawObject4.Id = drawObject3.Id;
                        drawObject4.OperationMode = drawObject3.OperationMode;
                        drawObject4.MarkingGroupId = drawObject3.MarkingGroupId;
                        item2[num2] = drawObject4;
                    }
                }
                CloseShapeTool closeShapeTool2 = CloseShapeTool.CreateCloseShapeFromShapes(item2);
                closeShapeTool2.IsOuterShape = false;
                closeShapeTool2.MarkingGroupId = closeShapeTool2.CloseShapeParam.DrawingObjects.FirstOrDefault().MarkingGroupId;
                list.Add(closeShapeTool2);
            }
            return list;
        }

        public static List<CloseShapeTool> GetConnectedShapes(List<IDrawObject> list0, double double0)
        {
            return Smethod0(list0, double0);
        }

    }
}
