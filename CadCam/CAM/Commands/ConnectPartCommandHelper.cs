using SteelsCAM.CadCam.CAM.Canvases;
using SteelsCAM.CadCam.CAM.Connections;
using SteelsCAM.CadCam.Shared.Canvases;
using SteelsCAM.CadCam.Shared.Core;
using SteelsCAM.CadCam.Shared.Graphics.Geometry;
using SteelsCAM.CadCam.Shared.ShapeHelpers;
using System.Diagnostics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.Shared.Commands;

namespace SteelsCAM.CadCam.CAM.Commands
{
    internal class ConnectPartCommandHelper
    {

        private double double_0 = Configuration.GetConfiguration().ConnectPartOffset;

        [LocalizedDisplayName("CONNECT_WIDTH")]
        [LocalizedDescription("CONNECTION_LINE_WIDTH")]
        public double ConnectWidth
        {
            get => double_0; set => double_0 = (value <= 0.0) ? Configuration.GetConfiguration().ConnectPartOffset : value;
        }

        internal static async Task<double> GetLineOffset(CommonCanvas canvas)
        {
            ConnectPartCommandHelper settings = new();
            if (!await canvas.EditProperties(CommonEnums.PropertyGridUserControlType.ConnectPartManually, settings).ConfigureAwait(true))
            {
                return -1.0;
            }

            double connectWidth = settings.ConnectWidth;
            canvas.ConfigurationSettings.ConnectPartOffset = connectWidth;
            Configuration.Save(canvas.ConfigurationSettings);
            Configuration.ReadAndUpdateLastJobConfig();
            return connectWidth;
        }

        public static void ConnectPartManuallyOnPartConnected(CamCanvas wpfcamCanvas0, PartConnectionEventArgs partConnectionEventArgs0)
        {
            if (partConnectionEventArgs0 == null || partConnectionEventArgs0.ConnectedShape == null || partConnectionEventArgs0.PartData == null || partConnectionEventArgs0.PartData.Count == 0)
            {
                return;
            }
            if (partConnectionEventArgs0.IsNewPart)
            {
                CAMShapeTool camshapeTool_ = (CAMShapeTool)partConnectionEventArgs0.ConnectedShape.Clone();
                ConnectedPartInfo connectedPartInfo_0 = PartPanelHelper.CreateConnectedPart(camshapeTool_, partConnectionEventArgs0.RealShapesToConnect, partConnectionEventArgs0.ConnectingLines, wpfcamCanvas0);
                connectedPartInfo_0.NestedParts = 1;
                CommonCanvas.Dispatcher.EnsureUIThread(() =>
                {
                    wpfcamCanvas0.PartsCollection.Add(connectedPartInfo_0);
                });
            }
            else
            {
                ArgumentNullException.ThrowIfNull(wpfcamCanvas0);
                int num = wpfcamCanvas0.PartsCollection.Count - 1;
                while (num >= 0)
                {
                    if (wpfcamCanvas0.PartsCollection[num] is not ConnectedPartInfo connectedPartInfo)
                    {
                        num--;
                        continue;
                    }
                    ConnectedPartInfo connectedPartInfo2 = connectedPartInfo;
                    connectedPartInfo2.UpdateTotalPartsQuantity();
                    break;
                }
            }
            ArgumentNullException.ThrowIfNull(wpfcamCanvas0);
            double connectPartOffset = wpfcamCanvas0.ConfigurationSettings.ConnectPartOffset;
            ConnectPartsManuallyCommand connectPartsManuallyCommand = new()
            {
                LineOffset = connectPartOffset,
                CurrentCanvas = wpfcamCanvas0,
                CurrentOperationStatus = CommandEnums.CommandStatus.CutManyPartsWithSingleLeadInManuallySelectShape1
            };
            ConnectPartsManuallyCommand connectPartsManuallyCommand2 = connectPartsManuallyCommand;
            wpfcamCanvas0.SetCommand(connectPartsManuallyCommand2);
            connectPartsManuallyCommand2.Execute();
        }

        public static LineParameter GetLineToConnect(IDrawObject drawObject1, IDrawObject drawObject2, LineParameter lineParameter, UnitPoint pointOnShape1, UnitPoint pointOnShape2)
        {
            UnitPoint intersectionPoint = UnitPoint.Empty;
            UnitPoint intersectionPoint2 = UnitPoint.Empty;
            if (!GetIntersectingPoint(drawObject1, lineParameter, pointOnShape1, ref intersectionPoint) || !GetIntersectingPoint(drawObject2, lineParameter, pointOnShape2, ref intersectionPoint2))
            {
                intersectionPoint = pointOnShape1;
                intersectionPoint2 = pointOnShape2;
            }
            return new LineParameter(intersectionPoint, intersectionPoint2);
        }

        public static bool GetIntersectingPoint(IDrawObject drawObject, LineParameter lineParam, UnitPoint clickedPoint, ref UnitPoint intersectionPoint)
        {
            IReadOnlyList<UnitPoint> intersections = FindBoundaryIntersections(drawObject, lineParam);
            if (intersections.Count == 0)
            {
                return false;
            }

            intersectionPoint = intersections.Count == 1
                ? intersections[0]
                : intersections.MinBy(point => PointHelper.Distance(clickedPoint, point));
            return true;
        }

        internal static IReadOnlyList<UnitPoint> FindBoundaryIntersections(IDrawObject drawObject, LineParameter lineParam)
        {
            List<UnitPoint> intersections = [];
            ArgumentNullException.ThrowIfNull(lineParam);
            LightLineParameter lightLineParameter = new(lineParam);
            ArgumentNullException.ThrowIfNull(drawObject);
            switch (drawObject)
            {
                case { ObjectType: CommonEnums.eShape.Line, ShapeParam: LineParameter lineParameter }:
                    {
                        UnitPoint unitPoint3 = LineHelper.FindApparentIntersectPoint(lineParameter.StartPoint, lineParameter.EndPoint, lineParam.StartPoint, lineParam.EndPoint, bool0: false, bool1: true);
                        if (!(unitPoint3 == UnitPoint.Empty))
                        {
                            intersections.Add(unitPoint3);
                        }
                        break;
                    }
                case { ObjectType: CommonEnums.eShape.Circle, ShapeParam: CircleParameter circleParameter }:
                    {
                        double double_ = 0.0;
                        double double_2 = 0.0;
                        double double_3 = 0.0;
                        double double_4 = 0.0;
                        int num3 = CircleHelper.CircleLineIntersects(circleParameter.CenterPoint.XWhole, circleParameter.CenterPoint.YWhole, circleParameter.Radius, lightLineParameter.X1, lightLineParameter.Y1, lightLineParameter.X2, lightLineParameter.Y2, ref double_, ref double_2, ref double_3, ref double_4);
                        if (num3 > 0)
                        {
                            intersections.Add(new UnitPoint(double_, double_2));
                            intersections.Add(new UnitPoint(double_3, double_4));
                        }
                        break;
                    }
                case { ObjectType: CommonEnums.eShape.Arc, ShapeParam: ArcParameter arc }:
                    AddCurveIntersections(arc.GetLightCurveParameter());
                    break;
                case { ObjectType: CommonEnums.eShape.Curve, ShapeParam: CurveParameter curve }:
                    AddCurveIntersections(new LightCurveParameter(curve.CenterPoint.XWhole, curve.CenterPoint.YWhole,
                        curve.Radius, curve.StartPoint.XWhole, curve.StartPoint.YWhole, curve.EndPoint.XWhole,
                        curve.EndPoint.YWhole, curve.StartAngle, curve.EndAngle, curve.Direction));
                    break;
                case EllipseTool ellipse when ellipse.ObjectType == CommonEnums.eShape.Ellipse:
                    {
                        EllipseTool ellipseTool_ = ellipse;
                        List<UnitPoint> intersectionPoint2 = EllipseHelper.GetIntersectionPoint(ellipseTool_, LineTool.GetLine(lineParam), bool0: true, bool1: true);
                        if (intersectionPoint2.Count > 0)
                        {
                            UnitPoint item = intersectionPoint2.OrderBy(unitPoint_1 => PointHelper.Distance(lineParam.StartPoint, unitPoint_1)).First();
                            intersections.Add(item);
                        }
                        break;
                    }
                case PolyLineTool polyLine when polyLine.ObjectType == CommonEnums.eShape.PolyLine:
                    {
                        List<UnitPoint> points = polyLine.PolyLineParam.PolylinePoints;
                        for (int i = 1; i < points.Count; i++)
                        {
                            UnitPoint intersection = UnitPoint.Empty;
                            _ = LineHelper.LinesIntersect(points[i - 1], points[i], lineParam.StartPoint,
                                lineParam.EndPoint, ref intersection, bool0: false, bool1: true);
                            if (!intersection.IsEmpty)
                            {
                                intersections.Add(intersection);
                            }
                        }
                        break;
                    }
                default:
                    break;
            }
            return intersections;

            void AddCurveIntersections(LightCurveParameter boundary)
            {
                UnitPoint iP = UnitPoint.Empty;
                UnitPoint iP2 = UnitPoint.Empty;
                double num = LineHelper.LineAngleR(lightLineParameter.X1, lightLineParameter.Y1, lightLineParameter.X2, lightLineParameter.Y2, 0.0);
                UnitPoint unitPoint = HitUtil.LineEndpointFloating(lineParam.StartPoint, num, 10000.0, bool0: false);
                UnitPoint unitPoint2 = HitUtil.LineEndpointFloating(lineParam.StartPoint, num + Math.PI, 10000.0, bool0: false);
                LightLineParameter line = new(unitPoint.XWhole, unitPoint.YWhole, unitPoint2.XWhole, unitPoint2.YWhole);
                int num2 = ShapeIntersectionHelperExtended.CurveLineIntersectionExtended(boundary, line, CommonConstants.IntersectionTestTolerance, ref iP, ref iP2);
                if (num2 > 0)
                {
                    intersections.Add(iP);
                    intersections.Add(iP2);
                }
            }
        }

        internal static List<IDrawObject> UpdateShape(CloseShapeTool closeShapeTool0, IDrawObject idrawObject0, LineTool lineTool0, LineTool lineTool1)
        {
            return Smethod0(closeShapeTool0, idrawObject0, lineTool0, lineTool1, 0.01);
        }

        private static List<IDrawObject> Smethod0(CloseShapeTool closeShapeTool_0, IDrawObject idrawObject_0, LineTool lineTool_0, LineTool lineTool_1, double double_1)
        {
            List<IDrawObject> collection = [];
            switch (idrawObject_0)
            {
                case CurveTool curve when curve.ObjectType == CommonEnums.eShape.Curve:
                    collection = Smethod5(curve, lineTool_0, lineTool_1, double_1);
                    break;
                case LineTool { ObjectType: CommonEnums.eShape.Line } line:
                    collection = Smethod11(line, lineTool_0, lineTool_1, double_1);
                    break;
                case CircleTool circle when circle.ObjectType == CommonEnums.eShape.Circle:
                    collection = Smethod4(circle, lineTool_0, lineTool_1, double_1);
                    break;
                case ArcTool arc when arc.ObjectType == CommonEnums.eShape.Arc:
                    collection = Smethod8(arc, lineTool_0, lineTool_1, double_1);
                    break;
                case EllipseTool ellipse when ellipse.ObjectType == CommonEnums.eShape.Ellipse:
                    collection = Smethod3(ellipse, lineTool_0, lineTool_1);
                    break;
                case PolyLineTool polyLine when polyLine.ObjectType == CommonEnums.eShape.PolyLine:
                    collection = Smethod2(polyLine, lineTool_0, lineTool_1);
                    break;
                default:
                    break;
            }
            List<IDrawObject> list = [.. closeShapeTool_0.CloseShapeParam.DrawingObjects];
            int index = list.IndexOf(idrawObject_0);
            list.RemoveAt(index);
            list.AddRange(collection);
            return list;
        }

        private static List<IDrawObject> ReplaceConnectionBoundary(IReadOnlyList<IDrawObject> list0, IDrawObject idrawObject0, LineTool lineTool0, LineTool lineTool1, double double1)
        {
            List<IDrawObject> collection = idrawObject0 switch
            {
                CurveTool { ObjectType: CommonEnums.eShape.Curve } curve => Smethod5(curve, lineTool0, lineTool1, double1),
                LineTool { ObjectType: CommonEnums.eShape.Line } line => Smethod12(line, lineTool0, lineTool1, double1),
                CircleTool { ObjectType: CommonEnums.eShape.Circle } circle => Smethod4(circle, lineTool0, lineTool1, double1),
                ArcTool { ObjectType: CommonEnums.eShape.Arc } arc => Smethod8(arc, lineTool0, lineTool1, double1),
                EllipseTool { ObjectType: CommonEnums.eShape.Ellipse } ellipse => Smethod3(ellipse, lineTool0, lineTool1),
                PolyLineTool { ObjectType: CommonEnums.eShape.PolyLine } polyline => Smethod2(polyline, lineTool0, lineTool1),
                _ => []
            };
            List<IDrawObject> list = [.. list0];
            int index = list.FindIndex(drawObject => drawObject.Id.Equals(idrawObject0.Id, StringComparison.Ordinal));
            list.RemoveAt(index);
            list.AddRange(collection);
            return list;
        }

        internal static List<IDrawObject> UpdateCloseShape(List<IDrawObject> list0, IDrawObject idrawObject0, IDrawObject? idrawObject1, LineTool lineTool0, LineTool lineTool1, double double1, UnitPoint unitPoint0, bool bool0, ref ConnectionData connectionData0)
        {
            List<IDrawObject> list = [];
            if (idrawObject1 != null)
            {
                ArgumentNullException.ThrowIfNull(list0);
                int num = list0.FindIndex(drawObject => drawObject.Id.Equals(idrawObject0.Id, StringComparison.Ordinal));
                int num2 = list0.FindIndex(drawObject => drawObject.Id.Equals(idrawObject1.Id, StringComparison.Ordinal));
                List<IDrawObject>? objectsBetweenIndexes = ShapeHelper.GetObjectsBetweenIndexes(list0, num, num2);
                List<IDrawObject>? objectsBetweenIndexes2 = ShapeHelper.GetObjectsBetweenIndexes(list0, num2, num);
                if (objectsBetweenIndexes is null || objectsBetweenIndexes2 is null)
                {
                    return list;
                }
                Tuple<List<IDrawObject>, List<IDrawObject>> tuple = UpdateEffectiveObjects(idrawObject0, idrawObject1, lineTool0, lineTool1, double1, objectsBetweenIndexes, objectsBetweenIndexes2, out UnitPoint unitPoint_1, out UnitPoint unitPoint_2);
                List<IDrawObject> list2 = [.. tuple.Item1];
                List<IDrawObject> list3 = [.. tuple.Item2];
                if (list2.Count != 0 && list3.Count != 0)
                {
                    bool flag = false;
                    bool flag2 = false;
                    foreach (IDrawObject item in list2)
                    {
                        if (ShapeHelper.IsPointOnGeometry(item, unitPoint0, CommonConstants.MeetTolerance))
                        {
                            flag = true;
                            break;
                        }
                    }
                    foreach (IDrawObject item2 in list3)
                    {
                        if (ShapeHelper.IsPointOnGeometry(item2, unitPoint0, CommonConstants.MeetTolerance))
                        {
                            flag2 = true;
                            break;
                        }
                    }
                    if (flag)
                    {
                        if (bool0)
                        {
                            connectionData0.ShapeData1.RequireRemovedObjects().AddRange(objectsBetweenIndexes.CloneWithSameId());
                        }
                        else
                        {
                            connectionData0.ShapeData2.RequireRemovedObjects().AddRange(objectsBetweenIndexes.CloneWithSameId());
                        }
                        list = list3;
                    }
                    else if (flag2)
                    {
                        if (bool0)
                        {
                            connectionData0.ShapeData1.RequireRemovedObjects().AddRange(objectsBetweenIndexes2.CloneWithSameId());
                        }
                        else
                        {
                            connectionData0.ShapeData2.RequireRemovedObjects().AddRange(objectsBetweenIndexes2.CloneWithSameId());
                        }
                        list = list2;
                    }
                    if (!flag && !flag2)
                    {
                        list = list3.Count != 0 ? list3 : list2;
                    }
                }
                else
                {
                    list = list3.Count != 0 ? list3 : list2;
                }
                if (!ShapeHelper.IsObjectsConnected(idrawObject0, idrawObject1))
                {
                    ResolveMeetPoint(list, ref unitPoint_1, ref unitPoint_2, idrawObject0, idrawObject1);
                }
                Meet meet = new()
                {
                    MeetingPoint1 = unitPoint_1,
                    MeetingPoint2 = unitPoint_2
                };
                Meet revertConnectionType = meet;
                if (!string.IsNullOrEmpty(connectionData0.ShapeData1.CamShapeId) && connectionData0.ShapeData1.RevertConnectionType == null)
                {
                    connectionData0.ShapeData1.RevertConnectionType = revertConnectionType;
                }
                else if (!string.IsNullOrEmpty(connectionData0.ShapeData2.CamShapeId) && connectionData0.ShapeData2.RevertConnectionType == null)
                {
                    connectionData0.ShapeData2.RevertConnectionType = revertConnectionType;
                }
            }
            else
            {
                list = ReplaceConnectionBoundary(list0, idrawObject0, lineTool0, lineTool1, double1);
            }
            return list;
        }

        private static void ResolveMeetPoint(IReadOnlyList<IDrawObject> list0, ref UnitPoint unitPoint0, ref UnitPoint unitPoint1, IDrawObject idrawObject0, IDrawObject idrawObject1)
        {
            bool flag = false;
            bool flag2 = false;
            foreach (IDrawObject item in list0)
            {
                if (!flag && ShapeHelper.IsPointOnGeometry(item, unitPoint0, CommonConstants.MeetTolerance))
                {
                    UnitPoint endPoint = ShapeHelper.GetEndPoint(idrawObject0);
                    UnitPoint startPoint = ShapeHelper.GetStartPoint(idrawObject0);
                    if (endPoint.EqualsInPrecision4(unitPoint0))
                    {
                        unitPoint0 = startPoint;
                        flag = true;
                    }
                    else if (startPoint.EqualsInPrecision4(unitPoint0))
                    {
                        unitPoint0 = endPoint;
                        flag = true;
                    }
                }
                if (!flag2 && ShapeHelper.IsPointOnGeometry(item, unitPoint1, CommonConstants.MeetTolerance))
                {
                    UnitPoint endPoint2 = ShapeHelper.GetEndPoint(idrawObject1);
                    UnitPoint startPoint2 = ShapeHelper.GetStartPoint(idrawObject1);
                    if (endPoint2.EqualsInPrecision4(unitPoint1))
                    {
                        unitPoint1 = startPoint2;
                        flag2 = true;
                    }
                    else if (startPoint2.EqualsInPrecision4(unitPoint1))
                    {
                        unitPoint1 = endPoint2;
                        flag2 = true;
                    }
                }
            }
        }

        private static Tuple<List<IDrawObject>, List<IDrawObject>> UpdateEffectiveObjects(IDrawObject idrawObject0, IDrawObject idrawObject1, LineTool lineTool0, LineTool lineTool1, double double1, IReadOnlyList<IDrawObject>? list1, IReadOnlyList<IDrawObject>? list2, out UnitPoint unitPoint0, out UnitPoint unitPoint1)
        {
            List<IDrawObject> list_3 = SplitBoundaryAtConnection(idrawObject0, lineTool0, lineTool1, double1, out unitPoint0);
            Tuple<List<IDrawObject>, List<IDrawObject>> updatedShape = GetUpdatedShape(list_3, list1, list2);
            List<IDrawObject> firstConnectionSide = updatedShape.Item1;
            List<IDrawObject> secondConnectionSide = updatedShape.Item2;
            list_3 = SplitBoundaryAtConnection(idrawObject1, lineTool0, lineTool1, double1, out unitPoint1);
            Tuple<List<IDrawObject>, List<IDrawObject>> updatedShape2 = GetUpdatedShape(list_3, list1, list2);
            List<IDrawObject> item = updatedShape2.Item1;
            List<IDrawObject> item2 = updatedShape2.Item2;
            List<IDrawObject> collection = [.. firstConnectionSide.Except(updatedShape2.Item1)];
            item.AddRange(collection);
            List<IDrawObject> collection2 = [.. secondConnectionSide.Except(updatedShape2.Item2)];
            item2.AddRange(collection2);
            return new Tuple<List<IDrawObject>, List<IDrawObject>>(item, item2);
        }

        private static Tuple<List<IDrawObject>, List<IDrawObject>> GetUpdatedShape(List<IDrawObject> list0, IReadOnlyList<IDrawObject>? list1, IReadOnlyList<IDrawObject>? list2)
        {
            List<IDrawObject> list = [];
            List<IDrawObject> updatedSecondSide = [];
            ArgumentNullException.ThrowIfNull(list0);
            if (list0.Count != 0)
            {
                IDrawObject drawObject = list0[0];
                IDrawObject drawObject2 = list0[^1];
                if (list1 != null && list1.Count != 0)
                {
                    list.AddRange(list1);
                    IDrawObject drawObject3 = list1[0];
                    IDrawObject idrawObject_1 = list1[^1];
                    bool flag2 = false;
                    bool flag;
                    if (!(flag = ShapeHelper.IsObjectsConnected(drawObject, drawObject3)))
                    {
                        flag = ShapeHelper.IsObjectsConnected(drawObject, idrawObject_1);
                    }
                    if (!flag && !(flag2 = ShapeHelper.IsObjectsConnected(drawObject2, drawObject3)))
                    {
                        flag2 = ShapeHelper.IsObjectsConnected(drawObject2, idrawObject_1);
                    }
                    if (flag)
                    {
                        list.Add(drawObject);
                    }
                    if (flag2)
                    {
                        list.Add(drawObject2);
                    }
                }
                if (list2 != null && list2.Count != 0)
                {
                    updatedSecondSide.AddRange(list2);
                    IDrawObject drawObject3 = list2[0];
                    IDrawObject idrawObject_1 = list2[^1];
                    bool flag4 = false;
                    bool flag3;
                    if (!(flag3 = ShapeHelper.IsObjectsConnected(drawObject, drawObject3)))
                    {
                        flag3 = ShapeHelper.IsObjectsConnected(drawObject, idrawObject_1);
                    }
                    if (!flag3 && !(flag4 = ShapeHelper.IsObjectsConnected(drawObject2, drawObject3)))
                    {
                        flag4 = ShapeHelper.IsObjectsConnected(drawObject2, idrawObject_1);
                    }
                    if (flag3)
                    {
                        updatedSecondSide.Add(drawObject);
                    }
                    if (flag4)
                    {
                        updatedSecondSide.Add(drawObject2);
                    }
                }
            }
            return new Tuple<List<IDrawObject>, List<IDrawObject>>(list, updatedSecondSide);
        }

        internal static List<IDrawObject> UpdateCloseShapeForCorner(IReadOnlyList<IDrawObject> list0, IDrawObject idrawObject0, IDrawObject? idrawObject1, LineTool lineTool0, LineTool lineTool1, double double1, bool bool0, bool bool1, List<IDrawObject>? list1, List<IDrawObject>? list2, UnitPoint unitPoint0, ref ConnectionData connectionData0)
        {
            List<IDrawObject> list = [];
            List<IDrawObject> list_3 = [.. list0];
            if (idrawObject1 != null)
            {
                list = ReplaceCornerBoundary(list_3, idrawObject0, lineTool0, lineTool1, double1, out UnitPoint unitPoint_1, bool0);
                if (bool1)
                {
                    List<IDrawObject>? removedObjects = Smethod1(list1, list2, unitPoint0);
                    if (removedObjects != null)
                    {
                        using List<IDrawObject>.Enumerator enumerator = removedObjects.GetEnumerator();
                        while (enumerator.MoveNext())
                        {
                            Func<IDrawObject, bool>? func = null;
                            IDrawObject idrawObject_2 = enumerator.Current;
                            List<IDrawObject> listOfRemovedObjects = connectionData0.ShapeData1.RequireRemovedObjects();
                            func = drawObject => drawObject.Id.Equals(idrawObject_2.Id, StringComparison.Ordinal);
                            if (!listOfRemovedObjects.Any(func))
                            {
                                connectionData0.ShapeData1.RequireRemovedObjects().Add(idrawObject_2.CloneDrawingObjectWithSameId());
                            }
                        }
                    }
                }
                else
                {
                    List<IDrawObject>? list3 = Smethod1(list1, list2, unitPoint0);
                    if (list3 != null)
                    {
                        using List<IDrawObject>.Enumerator enumerator2 = list3.GetEnumerator();
                        while (enumerator2.MoveNext())
                        {
                            Func<IDrawObject, bool>? func2 = null;
                            IDrawObject idrawObject_3 = enumerator2.Current;
                            List<IDrawObject> listOfRemovedObjects2 = connectionData0.ShapeData2.RequireRemovedObjects();
                            func2 = drawObject => drawObject.Id.Equals(idrawObject_3.Id, StringComparison.Ordinal);
                            if (!listOfRemovedObjects2.Any(func2))
                            {
                                connectionData0.ShapeData2.RequireRemovedObjects().Add(idrawObject_3.CloneDrawingObjectWithSameId());
                            }
                        }
                    }
                }
                Meet meet = new()
                {
                    MeetingPoint1 = unitPoint_1
                };
                Meet revertConnectionType = meet;
                if (!string.IsNullOrEmpty(connectionData0.ShapeData1.CamShapeId) && connectionData0.ShapeData1.RevertConnectionType == null)
                {
                    connectionData0.ShapeData1.RevertConnectionType = revertConnectionType;
                }
                else if (!string.IsNullOrEmpty(connectionData0.ShapeData2.CamShapeId) && connectionData0.ShapeData2.RevertConnectionType == null)
                {
                    connectionData0.ShapeData2.RevertConnectionType = revertConnectionType;
                }
                ConnectionData connectionData_1 = connectionData0;
                _ = list.RemoveAll(drawObject => connectionData_1.ShapeData1.RequireRemovedObjects().Any(drawObject2 => drawObject2.Id.Equals(drawObject.Id, StringComparison.Ordinal)));
                _ = list.RemoveAll(drawObject => connectionData_1.ShapeData2.RequireRemovedObjects().Any(drawObject2 => drawObject2.Id.Equals(drawObject.Id, StringComparison.Ordinal)));
            }
            else
            {
                list = ReplaceConnectionBoundary(list_3, idrawObject0, lineTool0, lineTool1, double1);
            }
            return list;
        }

        private static List<IDrawObject>? Smethod1(List<IDrawObject>? list_0, List<IDrawObject>? list_1, UnitPoint unitPoint_0)
        {
            if (!list_0.IsNullOrEmpty() && !list_1.IsNullOrEmpty())
            {
                bool flag = list_0.Any(idrawObject_0 => ShapeHelper.IsPointOnGeometry(idrawObject_0, unitPoint_0, CommonConstants.MeetTolerance));
                bool flag2 = list_1.Any(idrawObject_0 => ShapeHelper.IsPointOnGeometry(idrawObject_0, unitPoint_0, CommonConstants.MeetTolerance));
                if (flag)
                {
                    return list_0;
                }
                if (flag2)
                {
                    return list_1;
                }
            }
            return null;
        }

        internal static List<IDrawObject> SplitBoundaryAtConnection(IDrawObject idrawObject0, LineTool lineTool0, LineTool lineTool1, double double1, out UnitPoint unitPoint0)
        {
            unitPoint0 = UnitPoint.Null;
            return idrawObject0 switch
            {
                CurveTool { ObjectType: CommonEnums.eShape.Curve } curve => Smethod6(curve, lineTool0, lineTool1, double1, out unitPoint0),
                LineTool { ObjectType: CommonEnums.eShape.Line } line => Smethod15(line, lineTool0, lineTool1, double1, out unitPoint0),
                CircleTool { ObjectType: CommonEnums.eShape.Circle } circle => Smethod4(circle, lineTool0, lineTool1, double1),
                ArcTool { ObjectType: CommonEnums.eShape.Arc } arc => SplitArcAtConnection(arc, lineTool0, lineTool1, double1, out unitPoint0),
                EllipseTool { ObjectType: CommonEnums.eShape.Ellipse } ellipse => Smethod3(ellipse, lineTool0, lineTool1),
                PolyLineTool { ObjectType: CommonEnums.eShape.PolyLine } polyline => Smethod2(polyline, lineTool0, lineTool1),
                _ => []
            };
        }

        private static List<IDrawObject> ReplaceCornerBoundary(IReadOnlyList<IDrawObject> list0, IDrawObject idrawObject0, LineTool lineTool0, LineTool lineTool1, double double1, out UnitPoint unitPoint0, bool bool0)
        {
            unitPoint0 = UnitPoint.Null;
            List<IDrawObject> list = idrawObject0 switch
            {
                CurveTool { ObjectType: CommonEnums.eShape.Curve } curve => Smethod7(curve, lineTool1, double1, out unitPoint0, bool0),
                LineTool { ObjectType: CommonEnums.eShape.Line } line => Smethod16(line, lineTool1, double1, out unitPoint0, bool0),
                CircleTool { ObjectType: CommonEnums.eShape.Circle } circle => Smethod4(circle, lineTool0, lineTool1, double1),
                ArcTool { ObjectType: CommonEnums.eShape.Arc } arc => Smethod10(arc, lineTool1, double1, out unitPoint0, bool0),
                EllipseTool { ObjectType: CommonEnums.eShape.Ellipse } ellipse => Smethod3(ellipse, lineTool0, lineTool1),
                PolyLineTool { ObjectType: CommonEnums.eShape.PolyLine } polyline => Smethod2(polyline, lineTool0, lineTool1),
                _ => []
            };
            List<IDrawObject> list2 = [.. list0];
            if (list.IsNullOrEmpty())
            {
                return list2;
            }
            int index = list2.FindIndex(drawObject => drawObject.Id.Equals(idrawObject0.Id, StringComparison.Ordinal));
            list2.RemoveAt(index);
            list2.AddRange(list);
            return list2;
        }

        private static List<IDrawObject> Smethod2(PolyLineTool polyLineTool_0, LineTool lineTool_0, LineTool lineTool_1)
        {
            List<UnitPoint> polylinePoints = polyLineTool_0.PolyLineParam.PolylinePoints;
            bool flag = false;
            bool flag2 = false;
            int num = -1;
            for (int i = 0; i < polylinePoints.Count - 1; i++)
            {
                if (!LineHelper.IsFloatingPointInLine(polylinePoints[i], polylinePoints[i + 1], lineTool_0.LineParam.StartPoint, 0.001))
                {
                    if (LineHelper.IsFloatingPointInLine(polylinePoints[i], polylinePoints[i + 1], lineTool_0.LineParam.EndPoint, 0.001))
                    {
                        flag2 = true;
                        num = i;
                        break;
                    }
                    continue;
                }
                flag = true;
                num = i;
                break;
            }
            bool flag3 = false;
            bool flag4 = false;
            int num2 = -1;
            for (int j = 0; j < polylinePoints.Count - 1; j++)
            {
                if (!LineHelper.IsFloatingPointInLine(polylinePoints[j], polylinePoints[j + 1], lineTool_1.LineParam.StartPoint, 0.001))
                {
                    if (LineHelper.IsFloatingPointInLine(polylinePoints[j], polylinePoints[j + 1], lineTool_1.LineParam.EndPoint, 0.001))
                    {
                        flag4 = true;
                        num2 = j;
                        break;
                    }
                    continue;
                }
                flag3 = true;
                num2 = j;
                break;
            }
            List<IDrawObject> list = [];
            if ((flag || flag2) && (flag3 || flag4))
            {
                List<UnitPoint> list2 = [];
                List<UnitPoint> list3 = [];
                if (num < num2)
                {
                    list2.AddRange(polylinePoints.Take(num));
                    list3.AddRange(polylinePoints.Skip(num2 + 1));
                    if (list2.Count > 0)
                    {
                        list2.Add(flag ? lineTool_0.LineParam.StartPoint : lineTool_0.LineParam.EndPoint);
                        IDrawObject item = ShapeFactory.CreateShape(CommonEnums.eShape.PolyLine, new PolyLineParameter(list2));
                        list.Add(item);
                    }
                    if (list3.Count > 0)
                    {
                        list3.Insert(0, flag3 ? lineTool_1.LineParam.StartPoint : lineTool_1.LineParam.EndPoint);
                        IDrawObject item2 = ShapeFactory.CreateShape(CommonEnums.eShape.PolyLine, new PolyLineParameter(list3));
                        list.Add(item2);
                    }
                    return list;
                }
                list2.AddRange(polylinePoints.Take(num2));
                list3.AddRange(polylinePoints.Skip(num + 1));
                if (list2.Count > 0)
                {
                    list2.Add(flag3 ? lineTool_1.LineParam.StartPoint : lineTool_1.LineParam.EndPoint);
                    IDrawObject item3 = ShapeFactory.CreateShape(CommonEnums.eShape.PolyLine, new PolyLineParameter(list2));
                    list.Add(item3);
                }
                if (list3.Count > 0)
                {
                    list3.Insert(0, flag ? lineTool_0.LineParam.StartPoint : lineTool_0.LineParam.EndPoint);
                    IDrawObject item4 = ShapeFactory.CreateShape(CommonEnums.eShape.PolyLine, new PolyLineParameter(list3));
                    list.Add(item4);
                }
            }
            return list;
        }

        private static List<IDrawObject> Smethod3(EllipseTool ellipseTool_0, LineTool lineTool_0, LineTool lineTool_1)
        {
            double num = LineHelper.LineAngle(ellipseTool_0.EllipseParam.CenterPoint, lineTool_0.LineParam.StartPoint);
            double num2 = LineHelper.LineAngle(ellipseTool_0.EllipseParam.CenterPoint, lineTool_1.LineParam.EndPoint);
            UnitPoint startPoint = lineTool_0.LineParam.StartPoint;
            UnitPoint endPoint = lineTool_1.LineParam.EndPoint;
            List<UnitPoint> list = [];
            List<UnitPoint> list2 = [];
            if (num > num2)
            {
                if (num - num2 > 90.0)
                {
                    for (double num3 = 5.0 - (num2 % 5.0) + num2; num3 < num; num3 += 5.0)
                    {
                        UnitPoint pointOnEllipse = EllipseHelper.GetPointOnEllipse(ellipseTool_0, num3);
                        list.Add(pointOnEllipse);
                    }
                    list2.AddRange(list);
                    list.Insert(0, endPoint);
                    list.Add(startPoint);
                }
                else
                {
                    double num4 = num2 + 360.0;
                    for (double num5 = 5.0 - (num % 5.0) + num; num5 < num4; num5 += 5.0)
                    {
                        UnitPoint pointOnEllipse2 = EllipseHelper.GetPointOnEllipse(ellipseTool_0, num5);
                        list.Add(pointOnEllipse2);
                    }
                    list2.AddRange(list);
                    list.Insert(0, startPoint);
                    list.Add(endPoint);
                }
            }
            else if (num2 - num > 90.0)
            {
                for (double num6 = 5.0 - (num % 5.0) + num; num6 < num2; num6 += 5.0)
                {
                    UnitPoint pointOnEllipse3 = EllipseHelper.GetPointOnEllipse(ellipseTool_0, num6);
                    list.Add(pointOnEllipse3);
                }
                list2.AddRange(list);
                list.Insert(0, startPoint);
                list.Add(endPoint);
            }
            else
            {
                double num7 = num + 360.0;
                for (double num8 = 5.0 - (num2 % 5.0) + num2; num8 < num7; num8 += 5.0)
                {
                    UnitPoint pointOnEllipse4 = EllipseHelper.GetPointOnEllipse(ellipseTool_0, num8);
                    list.Add(pointOnEllipse4);
                }
                list2.AddRange(list);
                list.Insert(0, endPoint);
                list.Add(startPoint);
            }
            IDrawObject item = ShapeFactory.CreateShape(CommonEnums.eShape.PolyLine, new PolyLineParameter(list));
            List<IDrawObject> list3 = [item];
            return list3;
        }

        private static List<IDrawObject> Smethod4(CircleTool circleTool_0, LineTool lineTool_0, LineTool lineTool_1, double double_1)
        {
            CircleTool circleTool = (CircleTool)circleTool_0.Clone();
            UnitPoint centerPoint = circleTool.CircleParam.CenterPoint;
            double radius = circleTool.CircleParam.Radius;
            UnitPoint empty = !CircleHelper.IsPointInCircle(centerPoint, radius, lineTool_0.LineParam.StartPoint, double_1) ? lineTool_0.LineParam.EndPoint : lineTool_0.LineParam.StartPoint;
            UnitPoint empty2 = !CircleHelper.IsPointInCircle(centerPoint, radius, lineTool_1.LineParam.StartPoint, double_1) ? lineTool_1.LineParam.EndPoint : lineTool_1.LineParam.StartPoint;
            CurveParameter curveParameter = new(centerPoint, radius, empty, empty2, CommonEnums.eArc3PDirection.kCCW);
            CurveParameter curveParameter2 = new(centerPoint, radius, empty, empty2, CommonEnums.eArc3PDirection.kCW);
            double curveLenght = ArcHelper.GetCurveLenght(curveParameter);
            double curveLenght2 = ArcHelper.GetCurveLenght(curveParameter2);
            if (Math.Abs(curveLenght2) < Math.Abs(curveLenght))
            {
                curveParameter2 = curveParameter;
            }
            List<IDrawObject> list = [ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter2)];
            return list;
        }

        private static List<IDrawObject> Smethod5(CurveTool curveTool_0, LineTool lineTool_0, LineTool lineTool_1, double double_1)
        {
            CurveTool curveTool = (CurveTool)curveTool_0.Clone();
            UnitPoint empty = !ArcHelper.IsPointOnCurve(curveTool.CurveParam, lineTool_0.LineParam.StartPoint, double_1) ? lineTool_0.LineParam.EndPoint : lineTool_0.LineParam.StartPoint;
            UnitPoint empty2 = !ArcHelper.IsPointOnCurve(curveTool.CurveParam, lineTool_1.LineParam.StartPoint, double_1) ? lineTool_1.LineParam.EndPoint : lineTool_1.LineParam.StartPoint;
            UnitPoint centerPoint = curveTool.CurveParam.CenterPoint;
            double radius = curveTool.CurveParam.Radius;
            CurveParameter curveParameter = new(centerPoint, radius, curveTool.CurveParam.StartPoint, empty, curveTool.CurveParam.Direction);
            CurveParameter curveParameter2 = new(centerPoint, radius, empty2, curveTool.CurveParam.EndPoint, curveTool.CurveParam.Direction);
            if (ArcHelper.IsPointOnCurve(curveParameter, empty2, double_1))
            {
                curveParameter.EndPoint = empty2;
                curveParameter2.StartPoint = empty;
            }
            List<IDrawObject> list = [];
            IDrawObject item = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter);
            IDrawObject item2 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter2);
            list.Add(item);
            list.Add(item2);
            return list;
        }

        private static List<IDrawObject> Smethod6(CurveTool curveTool_0, LineTool lineTool_0, LineTool lineTool_1, double double_1, out UnitPoint unitPoint_0)
        {
            CurveTool curveTool = (CurveTool)curveTool_0.Clone();
            UnitPoint empty = UnitPoint.Empty;
            unitPoint_0 = UnitPoint.Null;
            CurveParameter? curveParameter = null;
            CurveParameter? curveParameter2 = null;
            UnitPoint centerPoint = curveTool.CurveParam.CenterPoint;
            double radius = curveTool.CurveParam.Radius;
            _ = LineHelper.LineAngle(centerPoint, empty);
            double startAngle = curveTool.CurveParam.StartAngle;
            double endAngle = curveTool.CurveParam.EndAngle;
            double num;
            if (ArcHelper.IsPointOnCurve(curveTool.CurveParam, lineTool_0.LineParam.StartPoint, double_1))
            {
                empty = lineTool_0.LineParam.StartPoint;
                num = LineHelper.LineAngle(centerPoint, empty);
                curveParameter = new CurveParameter(centerPoint, radius, startAngle % 360.0, num);
                unitPoint_0 = curveTool.CurveParam.EndPoint;
                _ = LineHelper.LineAngle(centerPoint, unitPoint_0);
                curveParameter2 = new CurveParameter(centerPoint, radius, num, endAngle % 360.0);
            }
            else if (ArcHelper.IsPointOnCurve(curveTool.CurveParam, lineTool_0.LineParam.EndPoint, double_1))
            {
                empty = lineTool_0.LineParam.EndPoint;
                num = LineHelper.LineAngle(centerPoint, empty);
                curveParameter = new CurveParameter(centerPoint, radius, startAngle % 360.0, num);
                unitPoint_0 = curveTool.CurveParam.StartPoint;
                _ = LineHelper.LineAngle(centerPoint, unitPoint_0);
                curveParameter2 = new CurveParameter(centerPoint, radius, num, endAngle % 360.0);
            }
            if (ArcHelper.IsPointOnCurve(curveTool.CurveParam, lineTool_1.LineParam.StartPoint, double_1))
            {
                empty = lineTool_1.LineParam.StartPoint;
                num = LineHelper.LineAngle(centerPoint, empty);
                curveParameter = new CurveParameter(centerPoint, radius, startAngle % 360.0, num);
                unitPoint_0 = curveTool.CurveParam.EndPoint;
                _ = LineHelper.LineAngle(centerPoint, unitPoint_0);
                curveParameter2 = new CurveParameter(centerPoint, radius, num, endAngle % 360.0);
            }
            else if (ArcHelper.IsPointOnCurve(curveTool.CurveParam, lineTool_1.LineParam.EndPoint, double_1))
            {
                empty = lineTool_1.LineParam.EndPoint;
                num = LineHelper.LineAngle(centerPoint, empty);
                curveParameter = new CurveParameter(centerPoint, radius, startAngle % 360.0, num);
                unitPoint_0 = curveTool.CurveParam.StartPoint;
                _ = LineHelper.LineAngle(centerPoint, unitPoint_0);
                curveParameter2 = new CurveParameter(centerPoint, radius, num, endAngle % 360.0);
            }
            curveParameter ??= curveTool.CurveParam;
            if (curveParameter.Direction != curveTool.CurveParam.Direction)
            {
                curveParameter.SwapDirection();
            }
            List<IDrawObject> list = [];
            IDrawObject item = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter);
            if (curveParameter2 != null)
            {
                if (curveParameter2.Direction != curveParameter.Direction)
                {
                    curveParameter2.SwapDirection();
                }
                IDrawObject item2 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter2);
                list.Add(item2);
            }
            list.Add(item);
            return list;
        }

        private static List<IDrawObject> Smethod7(CurveTool curveTool_0, LineTool lineTool_1, double double_1, out UnitPoint unitPoint_0, bool bool_0)
        {
            unitPoint_0 = UnitPoint.Empty;
            CurveTool curveTool = (CurveTool)curveTool_0.Clone();
            UnitPoint unitPoint_1 = UnitPoint.Empty;
            if (ArcHelper.IsPointOnCurve(curveTool.CurveParam, lineTool_1.LineParam.StartPoint, double_1))
            {
                unitPoint_1 = lineTool_1.LineParam.StartPoint;
                unitPoint_0 = bool_0 ? curveTool.CurveParam.StartPoint : curveTool.CurveParam.EndPoint;
            }
            else if (ArcHelper.IsPointOnCurve(curveTool.CurveParam, lineTool_1.LineParam.EndPoint, double_1))
            {
                unitPoint_1 = lineTool_1.LineParam.EndPoint;
                unitPoint_0 = bool_0 ? curveTool.CurveParam.StartPoint : curveTool.CurveParam.EndPoint;
            }
            UnitPoint centerPoint = curveTool.CurveParam.CenterPoint;
            double radius = curveTool.CurveParam.Radius;
            double num = LineHelper.LineAngle(centerPoint, unitPoint_1);
            double startAngle = curveTool.CurveParam.StartAngle;
            double endAngle = curveTool.CurveParam.EndAngle;
            _ = new CurveParameter(centerPoint, radius, startAngle % 360.0, num);
            CurveParameter curveParameter = !bool_0 ? new CurveParameter(centerPoint, radius, startAngle % 360.0, num) : new CurveParameter(centerPoint, radius, num, endAngle % 360.0);
            if (curveParameter.Direction != curveTool.CurveParam.Direction)
            {
                curveParameter.SwapDirection();
            }
            List<IDrawObject> list = [];
            IDrawObject item = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter);
            list.Add(item);
            return list;
        }

        private static List<IDrawObject> Smethod8(ArcTool arcTool_0, LineTool lineTool_0, LineTool lineTool_1, double double_1)
        {
            ArcTool arcTool = (ArcTool)arcTool_0.Clone();
            UnitPoint empty = !ArcHelper.IsPointOnArc(arcTool.ArcParam, lineTool_0.LineParam.StartPoint, double_1) ? lineTool_0.LineParam.EndPoint : lineTool_0.LineParam.StartPoint;
            UnitPoint empty2 = !ArcHelper.IsPointOnArc(arcTool.ArcParam, lineTool_1.LineParam.StartPoint, double_1) ? lineTool_1.LineParam.EndPoint : lineTool_1.LineParam.StartPoint;
            UnitPoint centerPoint = arcTool.ArcParam.CenterPoint;
            double radius = arcTool.ArcParam.Radius;
            double num = LineHelper.LineAngle(centerPoint, empty);
            double num2 = LineHelper.LineAngle(centerPoint, empty2);
            double startAngle = arcTool.ArcParam.StartAngle;
            double endAngle = arcTool.ArcParam.EndAngle;
            if (num < startAngle % 360.0)
            {
                num += 360.0;
            }
            if (num2 > endAngle)
            {
            }
            else if (startAngle > endAngle && arcTool.ArcParam.Direction == CommonEnums.eArc3PDirection.kCCW)
            {
            }
            if (num2 < startAngle)
            {
                num2 += 360.0;
            }
            ArcParameter arcParameter = new(centerPoint, radius, startAngle % 360.0, num);
            ArcParameter arcParameter2 = new(centerPoint, radius, num2, arcTool.ArcParam.EndAngle % 360.0);
            if (arcParameter.Direction != arcTool.ArcParam.Direction)
            {
                arcParameter.SwapDirection();
            }
            if (arcParameter2.Direction != arcTool.ArcParam.Direction)
            {
                arcParameter2.SwapDirection();
            }
            if (ArcHelper.IsPointOnArc(arcParameter, empty2, double_1))
            {
                arcParameter.EndAngle = num2;
                arcParameter2.StartAngle = num;
                if (arcParameter.Direction != arcTool.ArcParam.Direction)
                {
                    arcParameter.SwapDirection();
                }
                if (arcParameter2.Direction != arcTool.ArcParam.Direction)
                {
                    arcParameter2.SwapDirection();
                }
            }
            List<IDrawObject> list = [];
            IDrawObject item = ShapeFactory.CreateShape(CommonEnums.eShape.Arc, arcParameter);
            IDrawObject item2 = ShapeFactory.CreateShape(CommonEnums.eShape.Arc, arcParameter2);
            list.Add(item);
            list.Add(item2);
            return list;
        }

        private static List<IDrawObject> SplitArcAtConnection(ArcTool arc, LineTool firstGuide,
            LineTool secondGuide, double tolerance, out UnitPoint oppositeEnd)
        {
            ArcParameter boundary = arc.ArcParam;
            oppositeEnd = UnitPoint.Null;
            foreach (LineTool guide in new[] { secondGuide, firstGuide })
            {
                UnitPoint start = guide.LineParam.StartPoint;
                UnitPoint end = guide.LineParam.EndPoint;
                UnitPoint joint;
                if (ArcHelper.IsPointOnArc(boundary, start, tolerance))
                {
                    joint = start;
                    oppositeEnd = boundary.EndPoint;
                }
                else if (ArcHelper.IsPointOnArc(boundary, end, tolerance))
                {
                    joint = end;
                    oppositeEnd = boundary.StartPoint;
                }
                else
                {
                    continue;
                }

                UnitPoint center = boundary.CenterPoint;
                double angle = LineHelper.LineAngle(center, joint);
                ArcParameter first = new(center, boundary.Radius, boundary.StartAngle % 360.0, angle);
                if (first.Direction != boundary.Direction)
                {
                    first.SwapDirection();
                }
                ArcParameter second = new(center, boundary.Radius, angle, boundary.EndAngle % 360.0);
                return [ArcTool.GetArc(first), ArcTool.GetArc(second)];
            }
            return [];
        }

        private static List<IDrawObject> Smethod10(ArcTool arcTool_0, LineTool lineTool_1, double double_1, out UnitPoint unitPoint_0, bool bool_0)
        {
            ArcTool arcTool = (ArcTool)arcTool_0.Clone();
            UnitPoint unitPoint_1 = UnitPoint.Empty;
            UnitPoint empty = UnitPoint.Empty;
            unitPoint_0 = UnitPoint.Null;
            UnitPoint centerPoint = arcTool.ArcParam.CenterPoint;
            double radius = arcTool.ArcParam.Radius;
            if (ArcHelper.IsPointOnArc(arcTool.ArcParam, lineTool_1.LineParam.StartPoint, double_1))
            {
                unitPoint_1 = lineTool_1.LineParam.StartPoint;
                unitPoint_0 = bool_0 ? arcTool.ArcParam.StartPoint : arcTool.ArcParam.EndPoint;
            }
            else if (ArcHelper.IsPointOnArc(arcTool.ArcParam, lineTool_1.LineParam.EndPoint, double_1))
            {
                unitPoint_1 = lineTool_1.LineParam.EndPoint;
                unitPoint_0 = bool_0 ? arcTool.ArcParam.StartPoint : arcTool.ArcParam.EndPoint;
            }
            double num = LineHelper.LineAngle(centerPoint, unitPoint_1);
            double num2 = LineHelper.LineAngle(centerPoint, empty);
            double startAngle = arcTool.ArcParam.StartAngle;
            double endAngle = arcTool.ArcParam.EndAngle;
            if (num < startAngle % 360.0)
            {
                num += 360.0;
            }
            if (num2 < startAngle)
            {
            }
            ArcParameter arcParameter = new(centerPoint, radius, startAngle % 360.0, num);
            if (arcParameter.Direction != arcTool.ArcParam.Direction)
            {
                arcParameter.SwapDirection();
            }
            arcParameter = (!bool_0) ? new ArcParameter(centerPoint, radius, startAngle % 360.0, num) : new ArcParameter(centerPoint, radius, num, endAngle % 360.0);
            List<IDrawObject> list = [];
            IDrawObject item = ShapeFactory.CreateShape(CommonEnums.eShape.Arc, arcParameter);
            list.Add(item);
            return list;
        }

        private static List<IDrawObject> Smethod11(LineTool lineTool_0, LineTool lineTool_1, LineTool lineTool_2, double double_1)
        {
            LineTool lineTool = (LineTool)lineTool_0.Clone();
            UnitPoint empty = !LineHelper.IsFloatingPointInLine(lineTool.LineParam, lineTool_1.LineParam.StartPoint, double_1) ? lineTool_1.LineParam.EndPoint : lineTool_1.LineParam.StartPoint;
            UnitPoint empty2 = !LineHelper.IsFloatingPointInLine(lineTool.LineParam, lineTool_2.LineParam.StartPoint, double_1) ? lineTool_2.LineParam.EndPoint : lineTool_2.LineParam.StartPoint;
            LineParameter lineParameter = new(lineTool.LineParam.StartPoint, empty);
            LineParameter lineParameter2 = new(empty2, lineTool.LineParam.EndPoint);
            if (LineHelper.IsFloatingPointInLine(lineParameter, empty2, double_1))
            {
                lineParameter.EndPoint = empty2;
                lineParameter2.StartPoint = empty;
            }
            List<IDrawObject> list = [];
            IDrawObject item = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter);
            IDrawObject item2 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter2);
            list.Add(item);
            list.Add(item2);
            return list;
        }

        private static List<IDrawObject> Smethod12(LineTool lineTool_0, LineTool lineTool_1, LineTool lineTool_2, double double_1)
        {
            LineTool lineTool = (LineTool)lineTool_0.Clone();
            UnitPoint empty = !LineHelper.IsFloatingPointInLine(lineTool.LineParam, lineTool_1.LineParam.StartPoint, double_1) ? lineTool_1.LineParam.EndPoint : lineTool_1.LineParam.StartPoint;
            UnitPoint empty2 = !LineHelper.IsFloatingPointInLine(lineTool.LineParam, lineTool_2.LineParam.StartPoint, double_1) ? lineTool_2.LineParam.EndPoint : lineTool_2.LineParam.StartPoint;
            LineParameter lineParameter = new(lineTool.LineParam.StartPoint, empty);
            LineParameter lineParameter2 = new(empty2, lineTool.LineParam.EndPoint);
            if (LineHelper.IsFloatingPointInLine(lineParameter, empty2, double_1))
            {
                lineParameter.EndPoint = empty2;
                lineParameter2.StartPoint = empty;
            }
            List<IDrawObject> list = [];
            IDrawObject item = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter);
            IDrawObject item2 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter2);
            list.Add(item);
            list.Add(item2);
            return list;
        }

        private static List<IDrawObject> Smethod15(LineTool lineTool_0, LineTool lineTool_1, LineTool lineTool_2, double double_1, out UnitPoint unitPoint_0)
        {
            LineTool lineTool = (LineTool)lineTool_0.Clone();
            unitPoint_0 = UnitPoint.Null;
            LineParameter? shapeParam = null;
            LineParameter? lineParameter = null;
            UnitPoint empty;
            if (LineHelper.IsFloatingPointInLine(lineTool.LineParam, lineTool_1.LineParam.StartPoint, double_1))
            {
                empty = lineTool_1.LineParam.StartPoint;
                shapeParam = new LineParameter(lineTool.LineParam.StartPoint, empty);
                unitPoint_0 = lineTool.LineParam.EndPoint;
                lineParameter = new LineParameter(empty, unitPoint_0);
            }
            else if (LineHelper.IsFloatingPointInLine(lineTool.LineParam, lineTool_1.LineParam.EndPoint, double_1))
            {
                empty = lineTool_1.LineParam.EndPoint;
                shapeParam = new LineParameter(empty, lineTool.LineParam.EndPoint);
                unitPoint_0 = lineTool.LineParam.StartPoint;
                lineParameter = new LineParameter(empty, unitPoint_0);
            }
            if (LineHelper.IsFloatingPointInLine(lineTool.LineParam, lineTool_2.LineParam.StartPoint, double_1))
            {
                empty = lineTool_2.LineParam.StartPoint;
                shapeParam = new LineParameter(lineTool.LineParam.StartPoint, empty);
                unitPoint_0 = lineTool.LineParam.EndPoint;
                lineParameter = new LineParameter(empty, unitPoint_0);
            }
            else if (LineHelper.IsFloatingPointInLine(lineTool.LineParam, lineTool_2.LineParam.EndPoint, double_1))
            {
                empty = lineTool_2.LineParam.EndPoint;
                shapeParam = new LineParameter(empty, lineTool.LineParam.EndPoint);
                unitPoint_0 = lineTool.LineParam.StartPoint;
                lineParameter = new LineParameter(empty, unitPoint_0);
            }
            if (shapeParam == null)
            {
                return [];
            }
            List<IDrawObject> list = [LineTool.GetLine(shapeParam)];
            if (lineParameter != null)
            {
                IDrawObject item2 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter);
                list.Add(item2);
            }
            return list;
        }

        private static List<IDrawObject> Smethod16(LineTool lineTool_0, LineTool lineTool_2, double double_1, out UnitPoint unitPoint_0, bool bool_0)
        {
            LineTool lineTool = (LineTool)lineTool_0.Clone();
            unitPoint_0 = UnitPoint.Null;
            LineParameter? lineParameter = null;
            UnitPoint empty;
            if (LineHelper.IsFloatingPointInLine(lineTool.LineParam, lineTool_2.LineParam.StartPoint, double_1))
            {
                empty = lineTool_2.LineParam.StartPoint;
                if (bool_0)
                {
                    lineParameter = new LineParameter(empty, lineTool.LineParam.EndPoint);
                    unitPoint_0 = lineTool.LineParam.EndPoint;
                }
                else
                {
                    lineParameter = new LineParameter(empty, lineTool.LineParam.StartPoint);
                    unitPoint_0 = lineTool.LineParam.StartPoint;
                }
            }
            else if (LineHelper.IsFloatingPointInLine(lineTool.LineParam, lineTool_2.LineParam.EndPoint, double_1))
            {
                empty = lineTool_2.LineParam.EndPoint;
                if (bool_0)
                {
                    lineParameter = new LineParameter(empty, lineTool.LineParam.EndPoint);
                    unitPoint_0 = lineTool.LineParam.StartPoint;
                }
                else
                {
                    lineParameter = new LineParameter(empty, lineTool.LineParam.StartPoint);
                    unitPoint_0 = lineTool.LineParam.EndPoint;
                }
            }
            List<IDrawObject> list = [];
            if (lineParameter != null)
            {
                IDrawObject item = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter);
                list.Add(item);
            }
            return list;
        }

        public static void AddToCanavs(ICanvas icanvas0, IDrawObject idrawObject0)
        {
            ArgumentNullException.ThrowIfNull(icanvas0);
            icanvas0.DataModel.UndoRedoBuffer.CanCapture = false;
            icanvas0.DataModel.AddObject(idrawObject0);
            icanvas0.DataModel.UndoRedoBuffer.CanCapture = true;
        }

        public static void DeleteFromCanvas(ICanvas icanvas0, IDrawObject idrawObject0)
        {
            ArgumentNullException.ThrowIfNull(icanvas0);
            icanvas0.DataModel.UndoRedoBuffer.CanCapture = false;
            icanvas0.DataModel.DeleteObject(idrawObject0);
            icanvas0.DataModel.UndoRedoBuffer.CanCapture = true;
        }

        public static bool IsValidConnection(LineTool lineTool0, LineTool lineTool1, CAMShapeTool camshapeTool0, CAMShapeTool camshapeTool1, CamCanvas wpfcamCanvas0)
        {
            if (IsSameCommonCutGroupId(camshapeTool0, camshapeTool1))
            {
                return false;
            }
            ArgumentNullException.ThrowIfNull(wpfcamCanvas0);
            IEnumerable<CAMShapeTool> enumerable = wpfcamCanvas0.DataModel.DrawingObjects.Cast<CAMShapeTool>();
            foreach (CAMShapeTool item in enumerable)
            {
                ArgumentNullException.ThrowIfNull(camshapeTool0);
                if (!string.Equals(item.UniqueID, camshapeTool0.UniqueID, StringComparison.Ordinal) && !string.Equals(item.UniqueID, camshapeTool1.UniqueID, StringComparison.Ordinal) && (IsLineIntersectingWithShape(lineTool0, item) || IsLineIntersectingWithShape(lineTool1, item)))
                {
                    return false;
                }
            }
            return true;
        }

        public static bool IsLineIntersectingWithShape(LineTool lineTool0, CAMShapeTool camshapeTool0)
        {
            ArgumentNullException.ThrowIfNull(lineTool0);
            LightLineParameter movingLine = new(lineTool0.LineParam);
            CollisionStatus collisionStatus = new();
            List<IShapeParameter> shapeParameters = [];
            ArgumentNullException.ThrowIfNull(camshapeTool0);
            camshapeTool0.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.ForEach(idrawObject_0 =>
            {
                shapeParameters.Add(idrawObject_0.ShapeParam);
            });
            foreach (IShapeParameter item in shapeParameters)
            {
                if (item is CircleParameter circleParameter)
                {
                    collisionStatus = ShapeIntersectionHelperExtended.CircleLineIntersectionOnly(circleParameter, movingLine);
                }
                else if (item is LineParameter lineParameter)
                {
                    LightLineParameter fixedLine = new(lineParameter);
                    collisionStatus = ShapeIntersectionHelperExtended.LineLineIntersectionOnly(fixedLine, movingLine);
                }
                else if (item is CurveParameter or ArcParameter)
                {
                    CurveParameter? curveParameter = null;
                    if (item is CurveParameter)
                    {
                        curveParameter = item as CurveParameter;
                    }
                    else if (item is ArcParameter arcParameter)
                    {
                        curveParameter = arcParameter.GetCurveParameter();
                    }
                    if (curveParameter == null)
                    {
                        continue;
                    }
                    LightCurveParameter fixedCurve = new(curveParameter.CenterPoint.XWhole, curveParameter.CenterPoint.YWhole, curveParameter.Radius, curveParameter.StartPoint.XWhole, curveParameter.StartPoint.YWhole, curveParameter.EndPoint.XWhole, curveParameter.EndPoint.YWhole, curveParameter.StartAngle, curveParameter.EndAngle, curveParameter.Direction);
                    collisionStatus = ShapeIntersectionHelperExtended.CurveLineIntersectionOnly(fixedCurve, movingLine);
                }
                if (collisionStatus.Intersection == CollisionStatus.IntersectionStatus.Intersection)
                {
                    return true;
                }
            }
            return false;
        }

        internal static List<CAMShapeTool> GetRealParts(ICanvas icanvas0, CAMShapeTool camshapeTool0, ref List<LineTool> list0)
        {
            if (icanvas0 is not CamCanvas canvas)
            {
                return [];
            }
            IPartInfo? partInfo = canvas.PartsCollection.FirstOrDefault(ipartInfo_0 => Equals(ipartInfo_0.Data, camshapeTool0.Data));
            if (partInfo == null)
            {
                return [];
            }
            List<CAMShapeTool> list = [];
            if (partInfo is ConnectedPartInfo connectedPartInfo_)
            {
                List<CAMShapeTool> list2 = Smethod17(camshapeTool0, connectedPartInfo_, out List<LineTool> list_1);
                list0.AddRange(list_1);
                foreach (CAMShapeTool item in list2)
                {
                    list.AddRange(GetRealParts(canvas, item, ref list0));
                }
            }
            else
            {
                list.Add((CAMShapeTool)camshapeTool0.Clone());
            }
            return list;
        }

        private static List<CAMShapeTool> Smethod17(CAMShapeTool camshapeTool_0, ConnectedPartInfo connectedPartInfo_0, out List<LineTool> list_0)
        {
            double double_0 = camshapeTool_0.RotationAngle;
            _ = camshapeTool_0.BoundingBox;
            List<CAMShapeTool> parts = [];
            connectedPartInfo_0.RealCamShapes.ForEach(cAMShapeTool =>
            {
                parts.Add((CAMShapeTool)cAMShapeTool.Clone());
            });
            RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(parts);
            UnitPoint unitPoint_0 = default;
            ref UnitPoint reference = ref unitPoint_0;
            reference = new UnitPoint(boundingRectangle.Left + (boundingRectangle.Width / 2.0), boundingRectangle.Top + (boundingRectangle.Height / 2.0));
            parts.ForEach(cAMShapeTool =>
            {
                cAMShapeTool.RotateShape(double_0, unitPoint_0);
            });
            parts.ForEach(cAMShapeTool =>
            {
                cAMShapeTool.UpdateMeasurementsAndLocation();
            });
            boundingRectangle = RectangleHelper.GetBoundingRectangle(parts);
            UnitPoint unitPoint_1 = default;
            ref UnitPoint reference2 = ref unitPoint_1;
            reference2 = new UnitPoint(camshapeTool_0.BoundingBox.Left - boundingRectangle.Left, camshapeTool_0.BoundingBox.Top - boundingRectangle.Top);
            parts.ForEach(cAMShapeTool =>
            {
                cAMShapeTool.MoveShape(unitPoint_1);
            });
            parts.ForEach(cAMShapeTool =>
            {
                cAMShapeTool.UpdateMeasurementsAndLocation();
            });
            List<LineTool> lines = connectedPartInfo_0.Lines;
            List<LineTool> list_1 = [];
            lines.ForEach(lineTool_0 =>
            {
                list_1.Add((LineTool)lineTool_0.Clone());
            });
            list_1.ForEach(lineTool_0 =>
            {
                lineTool_0.RotateShape(double_0, unitPoint_0);
            });
            list_1.ForEach(lineTool_0 =>
            {
                lineTool_0.Move(unitPoint_1);
            });
            list_0 = list_1;
            return parts;
        }

        internal static List<CloseShapeTool> GetCloseShapes(List<IDrawObject> list0)
        {
            return CloseShapeTool.GetClosedShape(list0, 0.1, bool0: true, bool1: true);
        }

        public static void SetOuterCloseShapeDirection(ref CAMShapeTool camshapeTool0)
        {
            ArgumentNullException.ThrowIfNull(camshapeTool0);
            List<IDrawObject> list_ = [.. camshapeTool0.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects];
            CommonEnums.eArc3PDirection direction = ShapeHelper.GetDirection(list_);
            if (direction != CommonEnums.eArc3PDirection.kCCW)
            {
                return;
            }
            list_ = ShapeHelperExtended.ArrangeShapesInContinuousOrder(list_, CommonEnums.eArc3PDirection.kCW);
            for (int i = 0; i < list_.Count; i++)
            {
                IDrawObject drawObject = list_[i];
                if (drawObject.ObjectType == CommonEnums.eShape.Curve)
                {
                    CurveTool curveTool_ = (CurveTool)drawObject;
                    drawObject = ArcHelper.ConvertCurveToArc(curveTool_);
                }
                list_[i] = drawObject;
            }
            camshapeTool0.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.Clear();
            camshapeTool0.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.AddRange(list_);
            camshapeTool0.InvalidateOverlayGeometry();
        }

        internal static List<CAMShapeTool> DeletePartConnection(CAMShapeTool camshapeTool0, ConnectedPartInfo connectedPartInfo0)
        {
            List<IDrawObject> list_ = Smethod18(camshapeTool0, connectedPartInfo0);
            List<CAMShapeTool> list = Smethod20(list_);
            if (list.Count < 2)
            {
                return [];
            }
            double double_0 = camshapeTool0.RotationAngle;
            List<CAMShapeTool> list_2 = [];
            connectedPartInfo0.RealCamShapes.ForEach(cAMShapeTool3 =>
            {
                list_2.Add((CAMShapeTool)cAMShapeTool3.Clone());
            });
            List<IDrawObject> list_3 = [];
            list_2.ForEach(cAMShapeTool3 =>
            {
                list_3.AddRange(cAMShapeTool3.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.Where(idrawObject_0 => idrawObject_0.OperationMode.Mode != CommonEnums.eOperationMode.Loop));
            });
            RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(list_3);
            UnitPoint unitPoint_0 = default;
            ref UnitPoint reference = ref unitPoint_0;
            reference = new UnitPoint(boundingRectangle.Left + (boundingRectangle.Width / 2.0), boundingRectangle.Top + (boundingRectangle.Height / 2.0));
            list_2.ForEach(cAMShapeTool3 =>
            {
                cAMShapeTool3.RotateShape(double_0, unitPoint_0);
            });
            list_2.ForEach(cAMShapeTool3 =>
            {
                cAMShapeTool3.UpdateMeasurementsAndLocation();
            });
            boundingRectangle = RectangleHelper.GetBoundingRectangle(list_3);
            RectangleF boundingRectangle2 = RectangleHelper.GetBoundingRectangle(camshapeTool0.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.Where(idrawObject_0 => idrawObject_0.OperationMode.Mode != CommonEnums.eOperationMode.Loop).ToList());
            UnitPoint unitPoint_1 = default;
            ref UnitPoint reference2 = ref unitPoint_1;
            reference2 = new UnitPoint(boundingRectangle2.Left - boundingRectangle.Left, boundingRectangle2.Top - boundingRectangle.Top);
            list_2.ForEach(cAMShapeTool3 =>
            {
                cAMShapeTool3.MoveShape(unitPoint_1);
            });
            list_2.ForEach(cAMShapeTool3 =>
            {
                cAMShapeTool3.UpdateMeasurementsAndLocation();
            });
            List<CloseShapeTool> list2 = [.. camshapeTool0.CAMShapeParam.ClosedShapeInnerObjects];
            for (int num = 0; num < list.Count; num++)
            {
                CAMShapeTool cAMShapeTool = list[num];
                for (int num2 = 0; num2 < list2.Count; num2++)
                {
                    CloseShapeTool closeShapeTool = list2[num2];
                    UnitPoint unitPoint_2 = closeShapeTool.PolylinePoints.First();
                    if (cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().IsPointInsideExtended(unitPoint_2))
                    {
                        cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects.Add(closeShapeTool);
                        list2.RemoveAt(num2);
                        num2--;
                    }
                }
                for (int num3 = 0; num3 < list_2.Count; num3++)
                {
                    CAMShapeTool cAMShapeTool2 = list_2[num3];
                    bool flag = false;
                    UnitPoint unitPoint_3 = cAMShapeTool2.GetPolylinePoints(isAllPoints: false).First();
                    if (cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().IsPointOnOrInside(unitPoint_3))
                    {
                        flag = true;
                    }
                    if (flag)
                    {
                        cAMShapeTool.Data = cAMShapeTool2.Data;
                        cAMShapeTool.DrawingFillColor = cAMShapeTool2.DrawingFillColor;
                        cAMShapeTool.FamilyId = cAMShapeTool2.FamilyId;
                        cAMShapeTool.Id = cAMShapeTool2.Id;
                        cAMShapeTool.CommoncutGroupId = cAMShapeTool2.CommoncutGroupId;
                        cAMShapeTool.CAMShapeParam.MarkingShapes.AddRange([.. cAMShapeTool2.CAMShapeParam.MarkingShapes]);
                        cAMShapeTool.CAMShapeParam.OpenShapes.AddRange([.. cAMShapeTool2.CAMShapeParam.OpenShapes]);
                        cAMShapeTool.CAMShapeParam.CommonCutObjects.AddRange([.. cAMShapeTool2.CAMShapeParam.CommonCutObjects]);
                        list_2.RemoveAt(num3);
                        break;
                    }
                }
                cAMShapeTool.InvalidateOverlayGeometry();
                cAMShapeTool.UpdateMeasurementsAndLocation();
            }
            return list;
        }

        private static List<IDrawObject> Smethod18(CAMShapeTool camshapeTool_0, ConnectedPartInfo connectedPartInfo_0)
        {
            List<LineTool> list = [.. connectedPartInfo_0.Lines.Select(line => (LineTool)line.Clone())];
            CAMShapeTool cAMShapeTool = (CAMShapeTool)connectedPartInfo_0.RequirePart().Clone();
            List<IDrawObject> list_ = [.. camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.Where(idrawObject_0 => idrawObject_0.OperationMode.Mode != CommonEnums.eOperationMode.Loop)];
            RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(list_);
            UnitPoint unitPoint = RectangleHelper.RectangleCenterPoint(boundingRectangle);
            List<IDrawObject> list_2 = [.. cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.Where(idrawObject_0 => idrawObject_0.OperationMode.Mode != CommonEnums.eOperationMode.Loop)];
            RectangleF boundingRectangle2 = RectangleHelper.GetBoundingRectangle(list_2);
            UnitPoint unitPoint_0 = RectangleHelper.RectangleCenterPoint(boundingRectangle2);
            cAMShapeTool.RotateShape(camshapeTool_0.RotationAngle, unitPoint_0);
            list.ForEach(idrawObject_0 =>
            {
                idrawObject_0.RotateShape(camshapeTool_0.RotationAngle, unitPoint_0);
            });
            UnitPoint unitPoint_1 = unitPoint - unitPoint_0;
            list.ForEach(idrawObject_0 =>
            {
                idrawObject_0.Move(unitPoint_1);
            });
            cAMShapeTool.Move(unitPoint_1);
            cAMShapeTool.UpdateMeasurementsAndLocation();
            List<IDrawObject> list_3 = camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.CloneWithSameId();
            list_3 = ShapeHelper.ConvertShapesToLinesAndCurves(list_3);
            list_3 = ShapeHelper.ArrangeShapesInContinuousOrder(list_3, CommonEnums.eArc3PDirection.kCW);
            double halfLineWidth = 0.001;
            List<LineTool> list_4 = [];
            for (int num = 0; num < list.Count - 1; num += 2)
            {
                LineTool lineTool = list[num];
                LineTool lineTool2 = list[num + 1];
                for (int num2 = 0; num2 < list.Count - 1; num2 += 2)
                {
                    if (num != num2)
                    {
                        LineTool drawObject = list[num2];
                        LineTool drawObject2 = list[num2 + 1];
                        UnitPoint startPoint = ShapeHelper.GetStartPoint(drawObject);
                        UnitPoint endPoint = ShapeHelper.GetEndPoint(drawObject);
                        UnitPoint startPoint2 = ShapeHelper.GetStartPoint(drawObject2);
                        UnitPoint endPoint2 = ShapeHelper.GetEndPoint(drawObject2);
                        bool flag;
                        if (!(flag = (LineHelper.IsFloatingPointInLine(lineTool.LineParam, startPoint, halfLineWidth) || LineHelper.IsFloatingPointInLine(lineTool.LineParam, endPoint, halfLineWidth)) && (LineHelper.IsFloatingPointInLine(lineTool.LineParam, startPoint2, halfLineWidth) || LineHelper.IsFloatingPointInLine(lineTool.LineParam, endPoint2, halfLineWidth))))
                        {
                            flag = (LineHelper.IsFloatingPointInLine(lineTool2.LineParam, startPoint, halfLineWidth) || LineHelper.IsFloatingPointInLine(lineTool2.LineParam, endPoint, halfLineWidth)) && (LineHelper.IsFloatingPointInLine(lineTool2.LineParam, startPoint2, halfLineWidth) || LineHelper.IsFloatingPointInLine(lineTool2.LineParam, endPoint2, halfLineWidth));
                        }
                        if (flag)
                        {
                            list_4.Add(drawObject2);
                            list_4.Add(drawObject);
                        }
                    }
                }
            }
            _ = list.RemoveAll(idrawObject_0 => list_4.Any(drawObject6 => drawObject6 == idrawObject_0));
            list_4.Reverse();
            list_4.AddRange(list);
            for (int index = 0; index + 1 < list_4.Count; index += 2)
            {
                Smethod21(list_4[index], list_4[index + 1], ref list_3);
            }
            return ShapeHelper.ConvertShapesToLinesAndCurves(list_3);
        }

        private static List<CAMShapeTool> Smethod20(List<IDrawObject> list_0)
        {
            List<CloseShapeTool> closedShape = CloseShapeTool.GetClosedShape(list_0, Configuration.GetConfiguration().ToleranceValue, bool0: false, bool1: false);
            if (closedShape.Count == 0)
            {
                return [];
            }
            List<CAMShapeTool> list = [];
            for (int i = 0; i < closedShape.Count; i++)
            {
                CAMShapeTool? item = CAMShapeTool.CreateCAMShape(closedShape[i]);
                if (item == null)
                {
                    return [];
                }
                list.Add(item);
            }
            return list;
        }

        private static void Smethod21(LineTool lineTool_0, LineTool lineTool_1, ref List<IDrawObject> list_0)
        {
            double connectionTolerance = CommonConstants.ConnectionTolerance;
            UnitPoint startPoint = ShapeHelper.GetStartPoint(lineTool_0);
            UnitPoint endPoint = ShapeHelper.GetEndPoint(lineTool_0);
            UnitPoint startPoint2 = ShapeHelper.GetStartPoint(lineTool_1);
            UnitPoint endPoint2 = ShapeHelper.GetEndPoint(lineTool_1);
            IDrawObject? drawObject = null;
            IDrawObject? drawObject2 = null;
            IDrawObject? drawObject3 = null;
            IDrawObject? drawObject4 = null;
            for (int i = 0; i < list_0.Count; i++)
            {
                IDrawObject drawObject5 = list_0[i];
                UnitPoint startPoint3 = ShapeHelper.GetStartPoint(drawObject5);
                UnitPoint endPoint3 = ShapeHelper.GetEndPoint(drawObject5);
                if (startPoint.IsConnected(startPoint3, connectionTolerance) || startPoint.IsConnected(endPoint3, connectionTolerance))
                {
                    if (endPoint.IsConnected(startPoint3, connectionTolerance) || endPoint.IsConnected(endPoint3, connectionTolerance))
                    {
                        list_0.RemoveAt(i);
                        i--;
                        continue;
                    }
                    drawObject = drawObject5;
                }
                if (endPoint.IsConnected(startPoint3, connectionTolerance) || endPoint.IsConnected(endPoint3, connectionTolerance))
                {
                    if (startPoint.IsConnected(startPoint3, connectionTolerance) || startPoint.IsConnected(endPoint3, connectionTolerance))
                    {
                        list_0.RemoveAt(i);
                        i--;
                        continue;
                    }
                    drawObject2 = drawObject5;
                }
                if (startPoint2.IsConnected(startPoint3, connectionTolerance) || startPoint2.IsConnected(endPoint3, connectionTolerance))
                {
                    if (endPoint2.IsConnected(startPoint3, connectionTolerance) || endPoint2.IsConnected(endPoint3, connectionTolerance))
                    {
                        list_0.RemoveAt(i);
                        i--;
                        continue;
                    }
                    drawObject3 = drawObject5;
                }
                if (endPoint2.IsConnected(startPoint3, connectionTolerance) || endPoint2.IsConnected(endPoint3, connectionTolerance))
                {
                    if (!startPoint2.IsConnected(startPoint3, connectionTolerance) && !startPoint2.IsConnected(endPoint3, connectionTolerance))
                    {
                        drawObject4 = drawObject5;
                        continue;
                    }
                    list_0.RemoveAt(i);
                    i--;
                }
            }
            if (drawObject != null && drawObject2 != null && drawObject3 != null && drawObject4 != null)
            {
                _ = Smethod23(ref list_0, drawObject, drawObject4);
                _ = Smethod23(ref list_0, drawObject3, drawObject2);
            }
        }

        private static bool Smethod23(ref List<IDrawObject> list_0, IDrawObject idrawObject_0, IDrawObject idrawObject_1)
        {
            if (idrawObject_0 is LineTool lineTool && idrawObject_1 is LineTool lineTool2)
            {
                _ = ShapeHelper.GetStartPoint(idrawObject_0);
                _ = ShapeHelper.GetEndPoint(idrawObject_1);
                UnitPoint startPoint;
                UnitPoint endPoint;
                if (LineHelper.LineAngle(lineTool.LineParam.StartPoint, lineTool2.LineParam.StartPoint).Round() == lineTool.LineParam.Angle.Round())
                {
                    startPoint = lineTool.LineParam.StartPoint;
                    endPoint = lineTool2.LineParam.EndPoint;
                }
                else
                {
                    startPoint = lineTool2.LineParam.StartPoint;
                    endPoint = lineTool.LineParam.EndPoint;
                }
                LineParameter lineParameter_ = new(startPoint, endPoint);
                LineTool line = LineTool.GetLine(lineParameter_);
                int index = list_0.IndexOf(idrawObject_0);
                list_0.RemoveAt(index);
                list_0.Insert(index, line);
                _ = list_0.Remove(idrawObject_1);
                return true;
            }
            if (idrawObject_0 is CurveTool curveTool && idrawObject_1 is CurveTool curveTool2)
            {
                double radius = curveTool.CurveParam.Radius;
                UnitPoint centerPoint = curveTool.CurveParam.CenterPoint;
                int num;
                if (idrawObject_0 == idrawObject_1)
                {
                    CircleTool circle = CircleTool.GetCircle(new CircleParameter(centerPoint, radius));
                    num = list_0.IndexOf(idrawObject_0);
                    list_0.RemoveAt(num);
                    list_0.Insert(num, circle);
                    _ = list_0.Remove(idrawObject_1);
                    return true;
                }
                CurveParameter curveParameter_ = new(centerPoint, radius, curveTool.CurveParam.StartPoint, curveTool2.CurveParam.EndPoint, curveTool.CurveParam.Direction);
                CurveTool curve = CurveTool.GetCurve(curveParameter_);
                num = list_0.IndexOf(idrawObject_0);
                list_0.RemoveAt(num);
                list_0.Insert(num, curve);
                _ = list_0.Remove(idrawObject_1);
                return true;
            }
            (LineTool? lineTool3, CurveTool? curveTool3) = (idrawObject_0, idrawObject_1) switch
            {
                (LineTool line, CurveTool curve) => (line, curve),
                (CurveTool curve, LineTool line) => (line, curve),
                _ => (null, null)
            };
            if (lineTool3 != null && curveTool3 != null)
            {
                double double_ = 0.0;
                double double_2 = 0.0;
                double double_3 = 0.0;
                double double_4 = 0.0;
                CurveParameter curveParam = curveTool3.CurveParam;
                LineParameter lineParam = lineTool3.LineParam;
                if (CircleHelper.FindLineCircleIntersections(curveParam.CenterPoint.XWhole, curveParam.CenterPoint.YWhole, curveParam.Radius, lineParam.StartPoint.XWhole, lineParam.StartPoint.YWhole, lineParam.EndPoint.XWhole, lineParam.EndPoint.YWhole, ref double_, ref double_2, ref double_3, ref double_4) == 0)
                {
                    return false;
                }
                UnitPoint unitPoint = new(double_, double_2);
                UnitPoint unitPoint2 = new(double_3, double_4);
                UnitPoint startPoint2 = ShapeHelper.GetStartPoint(idrawObject_1);
                UnitPoint unitPoint3 = (PointHelper.Distance(startPoint2, unitPoint) < PointHelper.Distance(startPoint2, unitPoint2)) ? unitPoint : unitPoint2;
                if (ReferenceEquals(idrawObject_0, lineTool3))
                {
                    lineTool3.LineParam.EndPoint = unitPoint3;
                    curveTool3.CurveParam.StartPoint = unitPoint3;
                }
                else
                {
                    curveTool3.CurveParam.EndPoint = unitPoint3;
                    lineTool3.LineParam.StartPoint = unitPoint3;
                }
                return true;
            }
            return false;
        }

        public static double GetHitWidth(CommonCanvas wpfcommonCanvas0)
        {
            double double_0 = 1.0;
            CommonCanvas.Dispatcher.EnsureUIThreadSync(() =>
            {
                double_0 = wpfcommonCanvas0.CoOrdinateSys.GetHitWidth();
            });
            if (double_0 > 3.0)
            {
                double_0 = 3.0;
            }
            return double_0;
        }

        public static bool IsConnectionOnAnotherConnectionOnCorner(CamCanvas wpfcamCanvas0, UnitPoint unitPoint0, ConnectionDataContainer connectionDataContainer0)
        {
            if (connectionDataContainer0 != null && !connectionDataContainer0.ConnectionsList.IsNullOrEmpty())
            {
                ConnectionData? connectionData = null;
                foreach (ConnectionData connections in connectionDataContainer0.ConnectionsList)
                {
                    if (connections.RequireConnectionLine1().PointInObject(wpfcamCanvas0, unitPoint0) || connections.RequireConnectionLine2().PointInObject(wpfcamCanvas0, unitPoint0))
                    {
                        connectionData = connections;
                        break;
                    }
                }
                if (connectionData == null)
                {
                    return false;
                }
                double hitWidth = GetHitWidth(wpfcamCanvas0);
                return unitPoint0.IsConnected(connectionData.RequireConnectionLine1().LineParam.StartPoint, hitWidth) || unitPoint0.IsConnected(connectionData.RequireConnectionLine1().LineParam.EndPoint, hitWidth) || unitPoint0.IsConnected(connectionData.RequireConnectionLine2().LineParam.StartPoint, hitWidth) || unitPoint0.IsConnected(connectionData.RequireConnectionLine2().LineParam.EndPoint, hitWidth);
            }
            return false;
        }

        public static bool IsvalidConnectionToConnection(CamCanvas wpfcamCanvas0, CAMShapeTool camshapeTool0, CAMShapeTool camshapeTool1, LineTool lineTool0, LineTool lineTool1)
        {
            ArgumentNullException.ThrowIfNull(camshapeTool0);
            ArgumentNullException.ThrowIfNull(camshapeTool1);
            return AllowMultiCornerConnectingConnection(wpfcamCanvas0, camshapeTool0.CAMShapeParam.ConnectionDataContainer, lineTool0, lineTool1) && AllowMultiCornerConnectingConnection(wpfcamCanvas0, camshapeTool1.CAMShapeParam.ConnectionDataContainer, lineTool0, lineTool1);
        }

        public static bool AllowMultiCornerConnectingConnection(CamCanvas wpfcamCanvas0, ConnectionDataContainer? connectionDataContainer0, LineTool lineTool0, LineTool lineTool1)
        {
            if (connectionDataContainer0 != null && !connectionDataContainer0.ConnectionsList.IsNullOrEmpty())
            {
                ConnectionData? connectionData = null;
                ArgumentNullException.ThrowIfNull(lineTool0);
                UnitPoint startPoint = lineTool0.LineParam.StartPoint;
                UnitPoint endPoint = lineTool0.LineParam.EndPoint;
                ArgumentNullException.ThrowIfNull(lineTool1);
                UnitPoint startPoint2 = lineTool1.LineParam.StartPoint;
                UnitPoint endPoint2 = lineTool1.LineParam.EndPoint;
                bool flag = false;
                bool flag2 = false;
                bool flag3 = false;
                bool flag4 = false;
                double hitWidth = GetHitWidth(wpfcamCanvas0);
                foreach (ConnectionData connections in connectionDataContainer0.ConnectionsList)
                {
                    if ((connections.ConnectionLine1 ?? throw new UnreachableException("ConnectionLine1 has no value.")).PointInObject(wpfcamCanvas0, startPoint))
                    {
                        connectionData = connections;
                        flag = true;
                        if (startPoint.IsConnected(connections.ConnectionLine1.LineParam.StartPoint, hitWidth) || startPoint.IsConnected(connections.ConnectionLine1.LineParam.EndPoint, hitWidth))
                        {
                            return false;
                        }
                    }
                    if (connections.ConnectionLine1.PointInObject(wpfcamCanvas0, endPoint))
                    {
                        connectionData = connections;
                        flag = true;
                        if (endPoint.IsConnected(connections.ConnectionLine1.LineParam.StartPoint, hitWidth) || endPoint.IsConnected(connections.ConnectionLine1.LineParam.EndPoint, hitWidth))
                        {
                            return false;
                        }
                    }
                    if ((connections.ConnectionLine2 ?? throw new UnreachableException("ConnectionLine2 has no value.")).PointInObject(wpfcamCanvas0, startPoint))
                    {
                        connectionData = connections;
                        flag3 = true;
                        if (startPoint.IsConnected(connections.ConnectionLine2.LineParam.StartPoint, hitWidth) || startPoint.IsConnected(connections.ConnectionLine2.LineParam.EndPoint, hitWidth))
                        {
                            return false;
                        }
                    }
                    if (connections.ConnectionLine2.PointInObject(wpfcamCanvas0, endPoint))
                    {
                        connectionData = connections;
                        flag3 = true;
                        if (endPoint.IsConnected(connections.ConnectionLine2.LineParam.StartPoint, hitWidth) || endPoint.IsConnected(connections.ConnectionLine2.LineParam.EndPoint, hitWidth))
                        {
                            return false;
                        }
                    }
                    if (connections.ConnectionLine1.PointInObject(wpfcamCanvas0, startPoint2))
                    {
                        connectionData = connections;
                        flag2 = true;
                        if (startPoint2.IsConnected(connections.ConnectionLine1.LineParam.StartPoint, hitWidth) || startPoint2.IsConnected(connections.ConnectionLine1.LineParam.EndPoint, hitWidth))
                        {
                            return false;
                        }
                    }
                    if (connections.ConnectionLine1.PointInObject(wpfcamCanvas0, endPoint2))
                    {
                        connectionData = connections;
                        flag2 = true;
                        if (endPoint2.IsConnected(connections.ConnectionLine1.LineParam.StartPoint, hitWidth) || endPoint2.IsConnected(connections.ConnectionLine1.LineParam.EndPoint, hitWidth))
                        {
                            return false;
                        }
                    }
                    if (connections.ConnectionLine2.PointInObject(wpfcamCanvas0, startPoint2))
                    {
                        connectionData = connections;
                        flag4 = true;
                        if (startPoint2.IsConnected(connections.ConnectionLine2.LineParam.StartPoint, hitWidth) || startPoint2.IsConnected(connections.ConnectionLine2.LineParam.EndPoint, hitWidth))
                        {
                            return false;
                        }
                    }
                    if (connections.ConnectionLine2.PointInObject(wpfcamCanvas0, endPoint2))
                    {
                        connectionData = connections;
                        flag4 = true;
                        if (endPoint2.IsConnected(connections.ConnectionLine2.LineParam.StartPoint, hitWidth) || endPoint2.IsConnected(connections.ConnectionLine2.LineParam.EndPoint, hitWidth))
                        {
                            return false;
                        }
                    }
                }
                return connectionData == null || (flag && flag2 && (!flag3 || !flag4));
            }
            return true;
        }

        public static void UpdateCommonCutGroupId(CamCanvas wpfcamCanvas0, CAMShapeTool camshapeTool0, CAMShapeTool camshapeTool1, CAMShapeTool camshapeTool2)
        {
            ArgumentNullException.ThrowIfNull(camshapeTool0);
            ArgumentNullException.ThrowIfNull(camshapeTool1);
            ArgumentNullException.ThrowIfNull(camshapeTool2);
            camshapeTool0.CommoncutGroupId = (camshapeTool1.CommoncutGroupId > CommonConstants.DefaultCommonCutGroupId) ? camshapeTool1.CommoncutGroupId : camshapeTool2.CommoncutGroupId;
            if (camshapeTool2.CommoncutGroupId > CommonConstants.DefaultCommonCutGroupId)
            {
                ArgumentNullException.ThrowIfNull(wpfcamCanvas0);
                (from CAMShapeTool cAMShapeTool in wpfcamCanvas0.DataModel.ActiveDrawingObjects
                 where cAMShapeTool.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId && (cAMShapeTool.CommoncutGroupId == camshapeTool1.CommoncutGroupId || cAMShapeTool.CommoncutGroupId == camshapeTool2.CommoncutGroupId)
                 select cAMShapeTool).ToList().ForEach(cAMShapeTool =>
                 {
                     cAMShapeTool.CommoncutGroupId = camshapeTool0.CommoncutGroupId;
                 });
            }
        }

        public static bool IsSameCommonCutGroupId(CAMShapeTool camshapeTool0, CAMShapeTool camshapeTool1)
        {
            ArgumentNullException.ThrowIfNull(camshapeTool0);
            ArgumentNullException.ThrowIfNull(camshapeTool1);
            return camshapeTool0.CommoncutGroupId == camshapeTool1.CommoncutGroupId && camshapeTool0.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId;
        }

        internal static List<CAMShapeTool>? DeletePartConnectionV2(CAMShapeTool part, ConnectionData connection)
        {
            IReadOnlyList<CloseShapeTool>? contours = connection.RemoveConnection(part);
            if (contours is not { Count: >= 2 } || contours[0] is not { } first || contours[1] is not { } second)
            {
                return null;
            }

            CAMShapeTool firstPart = CAMShapeTool.CreateDirectCAMShape(first);
            CAMShapeTool secondPart = CAMShapeTool.CreateDirectCAMShape(second);
            List<ConnectionData> otherConnections = [.. (part.CAMShapeParam.ConnectionDataContainer ?? throw new UnreachableException("ConnectionDataContainer has no value.")).ConnectionsList];
            _ = otherConnections.Remove(connection);
            Smethod27(firstPart, secondPart, otherConnections);
            List<CAMShapeTool> originalParts = Smethod29(part);
            if (!Smethod25(originalParts, ref firstPart, ref secondPart))
            {
                return null;
            }
            firstPart.InvalidateOverlayGeometry();
            firstPart.UpdateMeasurementsAndLocation();
            secondPart.InvalidateOverlayGeometry();
            secondPart.UpdateMeasurementsAndLocation();
            Smethod26(firstPart);
            Smethod26(secondPart);
            return [firstPart, secondPart];
        }

        private static bool Smethod25(List<CAMShapeTool> list_0, ref CAMShapeTool camshapeTool_0, ref CAMShapeTool camshapeTool_1)
        {
            if (list_0.Count == 0)
            {
                return false;
            }
            List<CAMShapeTool> list = [];
            List<CAMShapeTool> list2 = [];
            foreach (CAMShapeTool item in list_0)
            {
                UnitPoint unitPoint_ = item.CAMShapeParam.RequireClosedShapeOuterLayer().PolylinePoints.First();
                UnitPoint unitPoint_2 = RectangleHelper.RectangleCenterPoint(item.CurrentLocation);
                double num = LineHelper.LineAngleR(unitPoint_, unitPoint_2, 0.0);
                double mMScan = CommonConstants.MMScan;
                UnitPoint unitPoint_3 = HitUtil.LineEndpointFloating(unitPoint_, num, mMScan, bool0: false);
                if (!item.CAMShapeParam.RequireClosedShapeOuterLayer().IsPointInside(unitPoint_3))
                {
                    unitPoint_3 = HitUtil.LineEndpointFloating(unitPoint_, num + Math.PI, mMScan, bool0: false);
                }
                if (camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer().IsPointInside(unitPoint_3))
                {
                    Smethod28(camshapeTool_0, item);
                    list.Add(item);
                }
                else
                {
                    Smethod28(camshapeTool_1, item);
                    list2.Add(item);
                }
            }
            if (!list.IsNullOrEmpty() && !list2.IsNullOrEmpty())
            {
                if (camshapeTool_0.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
                {
                    CloseShapeTool closedShapeOuterLayer = list[0].CAMShapeParam.RequireClosedShapeOuterLayer();
                    CloseShapeTool closedShapeOuterLayer2 = camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer();
                    closedShapeOuterLayer.CloseShapeParam.DrawingObjects.Clear();
                    closedShapeOuterLayer.CloseShapeParam.DrawingObjects.AddRange([.. closedShapeOuterLayer2.CloseShapeParam.DrawingObjects]);
                    camshapeTool_0 = list[0];
                }
                else
                {
                    camshapeTool_0.CAMShapeParam.ConnectionDataContainer.ConnectionsList.Last().ParticipantCamShapes = list;
                }
                if (camshapeTool_1.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
                {
                    CloseShapeTool closedShapeOuterLayer3 = list2[0].CAMShapeParam.RequireClosedShapeOuterLayer();
                    CloseShapeTool closedShapeOuterLayer4 = camshapeTool_1.CAMShapeParam.RequireClosedShapeOuterLayer();
                    closedShapeOuterLayer3.CloseShapeParam.DrawingObjects.Clear();
                    closedShapeOuterLayer3.CloseShapeParam.DrawingObjects.AddRange([.. closedShapeOuterLayer4.CloseShapeParam.DrawingObjects]);
                    camshapeTool_1 = list2[0];
                }
                else
                {
                    camshapeTool_1.CAMShapeParam.ConnectionDataContainer.ConnectionsList.Last().ParticipantCamShapes = list2;
                }
                return true;
            }
            return false;
        }

        private static void Smethod26(CAMShapeTool camshapeTool_0)
        {
            if (camshapeTool_0.Data == null)
            {
                string fileName = ApplicationExtensions.GetUniqueGroupPartFileName();
                camshapeTool_0.Data = fileName;
                _ = new CCAImportExport().Save([camshapeTool_0], fileName);
            }
        }

        private static void Smethod27(CAMShapeTool camshapeTool_0, CAMShapeTool camshapeTool_1, List<ConnectionData> list_0)
        {
            foreach (ConnectionData item in list_0)
            {
                UnitPoint unitPoint_ = LineHelper.LineMidpointWhole(item.RequireConnectionLine1().LineParam.StartPoint, item.RequireConnectionLine1().LineParam.EndPoint);
                if (camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer().IsPointOn(unitPoint_, bool0: true))
                {
                    if (camshapeTool_0.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
                    {
                        camshapeTool_0.CAMShapeParam.ConnectionDataContainer = new ConnectionDataContainer();
                    }
                    camshapeTool_0.CAMShapeParam.ConnectionDataContainer.ConnectionsList.Add(item);
                }
                else
                {
                    if (camshapeTool_1.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
                    {
                        camshapeTool_1.CAMShapeParam.ConnectionDataContainer = new ConnectionDataContainer();
                    }
                    camshapeTool_1.CAMShapeParam.ConnectionDataContainer.ConnectionsList.Add(item);
                }
            }
        }

        private static void Smethod28(CAMShapeTool camshapeTool_0, CAMShapeTool camshapeTool_1)
        {
            camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects.AddRange(camshapeTool_1.CAMShapeParam.ClosedShapeInnerObjects);
            camshapeTool_0.CAMShapeParam.MarkingShapes.AddRange(camshapeTool_1.CAMShapeParam.MarkingShapes);
            camshapeTool_0.CAMShapeParam.OpenShapes.AddRange(camshapeTool_1.CAMShapeParam.OpenShapes);
            camshapeTool_0.CAMShapeParam.CommonCutObjects.AddRange(camshapeTool_1.CAMShapeParam.CommonCutObjects);
            camshapeTool_0.DrawingFillColor = camshapeTool_1.DrawingFillColor;
        }

        private static List<CAMShapeTool> Smethod29(CAMShapeTool camshapeTool_0)
        {
            return (camshapeTool_0.CAMShapeParam.ConnectionDataContainer ?? throw new UnreachableException("ConnectionDataContainer has no value.")).RequireParticipantCamShapes();
        }

    }
}
