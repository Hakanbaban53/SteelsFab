using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.ShapeHelpers
{
    public static class ShapeHelperExtended
    {
        public class VertexConnection
        {
            public enum ConnectionType
            {
                StartStart,
                StartEnd,
                EndStart,
                EndEnd
            }

            [field: CompilerGenerated]
            public ConnectionType Type
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            public double Distance
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }
        }

        public class VertexConnection2
        {
            [field: CompilerGenerated]
            public int Index
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            public double Distance
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }
        }

        public static CAMShapeTool? OffsetCamShape(double double0, CAMShapeTool camshapeTool0, bool bool0 = false, bool bool1 = false)
        {
            if (double0 == 0.0)
            {
                return camshapeTool0;
            }
            CAMShapeTool? cAMShapeTool = bool0 ? ((CAMShapeTool)camshapeTool0.Clone()) : camshapeTool0;
            CAMShapeTool? cAMShapeTool2 = cAMShapeTool.Offset(double0, bool0: false);
            if (cAMShapeTool2 != null && (bool1 || camshapeTool0.CAMShapeParam.ClosedShapeInnerObjects.Count == cAMShapeTool2.CAMShapeParam.ClosedShapeInnerObjects.Count))
            {
                cAMShapeTool2.Data = camshapeTool0.Data;
                cAMShapeTool2.DrawingFillColor = camshapeTool0.DrawingFillColor;
                return cAMShapeTool2;
            }
            return null;
        }

        public static CAMShapeTool OffsetCamShape(CAMShapeTool camshapeTool0, double double0, out bool bool0, bool bool1 = false)
        {
            if (double0 == 0.0)
            {
                bool0 = true;
                return camshapeTool0;
            }
            ArgumentNullException.ThrowIfNull(camshapeTool0);
            CloseShapeTool closeShape = (CloseShapeTool)camshapeTool0.CAMShapeParam.ClosedShapeOuterLayer.Clone();
            CAMShapeTool cAMShapeTool = (CAMShapeTool)camshapeTool0.Offset(double0, isInsideOffset: false, closeShape, canResolveLoops: false);
            if (cAMShapeTool != null && (bool1 || camshapeTool0.CAMShapeParam.ClosedShapeInnerObjects.Count == cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects.Count))
            {
                cAMShapeTool.Data = camshapeTool0.Data;
                cAMShapeTool.DrawingFillColor = camshapeTool0.DrawingFillColor;
                bool0 = true;
                return cAMShapeTool;
            }
            bool0 = false;
            return camshapeTool0;
        }

        public static CAMShapeTool OffsetCamShapeSharpCorner(CAMShapeTool camshapeTool0, double double0, bool bool0, out bool bool1)
        {
            if (double0 == 0.0)
            {
                bool1 = true;
                return camshapeTool0;
            }
            ArgumentNullException.ThrowIfNull(camshapeTool0);
            CloseShapeTool closeShapeTool_ = (CloseShapeTool)camshapeTool0.CAMShapeParam.ClosedShapeOuterLayer.Clone();
            CAMShapeTool cAMShapeTool = (CAMShapeTool)CAMShapeToolOffsetTestAlgo(camshapeTool0, double0, bool0, closeShapeTool_, bool1: true);
            if (cAMShapeTool == null)
            {
                bool1 = false;
                return camshapeTool0;
            }
            cAMShapeTool.Data = camshapeTool0.Data;
            bool1 = true;
            return cAMShapeTool;
        }

        public static CAMShapeTool OffsetCamShapeTest(CAMShapeTool camshapeTool0, double double0, out bool bool0)
        {
            if (double0 == 0.0)
            {
                bool0 = true;
                return camshapeTool0;
            }
            ArgumentNullException.ThrowIfNull(camshapeTool0);
            CloseShapeTool closeShapeTool_ = (CloseShapeTool)camshapeTool0.CAMShapeParam.ClosedShapeOuterLayer.Clone();
            CAMShapeTool cAMShapeTool = (CAMShapeTool)CAMShapeToolOffsetTestAlgo(camshapeTool0, double0, bool0: false, closeShapeTool_, bool1: false);
            if (cAMShapeTool == null)
            {
                bool0 = false;
                return camshapeTool0;
            }
            cAMShapeTool.Data = camshapeTool0.Data;
            bool0 = true;
            return cAMShapeTool;
        }

        public static IDrawObject CAMShapeToolOffsetTestAlgo(CAMShapeTool camshapeTool0, double double0, bool bool0, CloseShapeTool closeShapeTool0, bool bool1)
        {
            CloseShapeTool closeShapeTool = (CloseShapeTool)CloseShapeOffsetTestAlgo(double0, bool0, closeShapeTool0, bool1);
            if (closeShapeTool == null)
            {
                return null;
            }
            List<CloseShapeTool> list = [];
            bool bool_2 = !bool0;
            ArgumentNullException.ThrowIfNull(camshapeTool0);
            for (int i = 0; i < camshapeTool0.CAMShapeParam.ClosedShapeInnerObjects.Count; i++)
            {
                CloseShapeTool closeShapeTool2 = camshapeTool0.CAMShapeParam.ClosedShapeInnerObjects[i];
                closeShapeTool2.IsOuterShape = camshapeTool0.CAMShapeParam.ClosedShapeInnerObjects.Count > 1 && camshapeTool0.CAMShapeParam.ClosedShapeInnerObjects[i].IsOuterShape;
                CloseShapeTool closeShapeTool_1 = (CloseShapeTool)closeShapeTool2.Clone();
                IDrawObject drawObject = CloseShapeOffsetTestAlgo(double0, bool_2, closeShapeTool_1, bool1);
                if (drawObject != null)
                {
                    CAMShapeTool cAMShapeTool = new((drawObject as CloseShapeTool).CloseShapeParam.DrawingObjects);
                    if (cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer != null)
                    {
                        list.Add((CloseShapeTool)drawObject);
                    }
                }
            }
            CAMShapeTool cAMShapeTool2 = CAMShapeTool.New(camshapeTool0.Id, closeShapeTool, list, camshapeTool0.CAMShapeParam.MarkingShapes, camshapeTool0.CAMShapeParam.OpenShapes);
            cAMShapeTool2.Id = camshapeTool0.Id;
            cAMShapeTool2.UniqueID = camshapeTool0.UniqueID;
            CAMShapeTool cAMShapeTool3 = (CAMShapeTool)cAMShapeTool2.Clone();
            List<CloseShapeTool> list2 = [cAMShapeTool3.CAMShapeParam.ClosedShapeOuterLayer];
            List<CloseShapeTool> list3 = list2;
            list3.AddRange([.. cAMShapeTool3.CAMShapeParam.ClosedShapeInnerObjects]);
            CAMShapeTool? cAMShapeTool4 = Smethod0(list3, cAMShapeTool3.CAMShapeParam.MarkingShapes, cAMShapeTool3.CAMShapeParam.OpenShapes);
            return cAMShapeTool4 != null ? cAMShapeTool2 : (IDrawObject?)null;
        }

        private static CAMShapeTool? Smethod0(List<CloseShapeTool> list_0, IEnumerable<CloseShapeTool> ienumerable_0, IEnumerable<CloseShapeTool> ienumerable_1)
        {
            CAMShapeTool? result = null;
            if (list_0 != null && list_0.Count > 0)
            {
                try
                {
                    CAMShapeTool cAMShapeTool = new(list_0, ienumerable_0, ienumerable_1);
                    if (cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer != null)
                    {
                        return cAMShapeTool;
                    }
                }
                catch
                {
                }
                return result;
            }
            return result;
        }

        public static IDrawObject CloseShapeOffsetTestAlgo(double double0, bool bool0, CloseShapeTool closeShapeTool0, bool bool1)
        {
            if (!Smethod1(double0, bool0, closeShapeTool0, bool1))
            {
                CAMShapeTool? cAMShapeTool = CAMShapeTool.CreateCAMShape(closeShapeTool0);
                if (cAMShapeTool == null)
                {
                    return null;
                }
            }
            return closeShapeTool0;
        }

        private static bool Smethod1(double double_0, bool bool_0, CloseShapeTool closeShapeTool_0, bool bool_2)
        {
            OffsetShape offsetShape = new()
            {
                OffsetBy = double_0,
                OffsetInside = bool_0,
                CanResolveLoop = bool_2
            };
            OffsetShape offsetShape_ = offsetShape;
            CloseShapeTool closeShapeTool_1 = (CloseShapeTool)closeShapeTool_0.Clone();
            OffsetCloseShape(ref closeShapeTool_1, offsetShape_);
            if (closeShapeTool_1 != null)
            {
                List<IDrawObject> drawingObjects = closeShapeTool_1.CloseShapeParam.DrawingObjects;
                for (int i = 0; i < drawingObjects.Count; i++)
                {
                    IDrawObject drawObject = drawingObjects[i];
                    if (drawObject.ObjectType == CommonEnums.eShape.Curve)
                    {
                        CurveParameter curveParameter = (CurveParameter)drawObject.ShapeParam;
                        if (curveParameter.Direction == CommonEnums.eArc3PDirection.kCW)
                        {
                            curveParameter.ChangeParameterOrder();
                        }
                        drawingObjects[i] = ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(curveParameter.CenterPoint, curveParameter.Radius, curveParameter.StartAngle, curveParameter.EndAngle));
                    }
                }
                closeShapeTool_0.CloseShapeParam.DrawingObjects.Clear();
                closeShapeTool_0.CloseShapeParam.DrawingObjects.AddRange(drawingObjects);
                return true;
            }
            return false;
        }

        public static void ArrangeShapesInStartEndFormat(ref List<IDrawObject> list0)
        {
            for (int i = 0; i < list0.Count - 1; i++)
            {
                IDrawObject drawObject = list0[i];
                IDrawObject drawObject2 = list0[i + 1];
                if (drawObject.ObjectType == CommonEnums.eShape.Circle || drawObject2.ObjectType == CommonEnums.eShape.Circle)
                {
                    continue;
                }
                if (drawObject.ObjectType == CommonEnums.eShape.Line)
                {
                    if (drawObject2.ObjectType == CommonEnums.eShape.Line)
                    {
                        Smethod3((LineTool)drawObject, (LineTool)drawObject2);
                    }
                    else
                    {
                        Smethod4((LineTool)drawObject, (CurveTool)drawObject2, bool_0: true);
                    }
                }
                else if (drawObject2.ObjectType == CommonEnums.eShape.Line)
                {
                    Smethod4((LineTool)drawObject2, (CurveTool)drawObject, bool_0: false);
                }
                else
                {
                    Smethod5((CurveTool)drawObject, (CurveTool)drawObject2);
                }
            }
        }

        private static void Smethod3(LineTool lineTool_0, LineTool lineTool_1)
        {
            if (lineTool_0.LineParam.EndPoint.IsConnected(lineTool_1.LineParam.EndPoint))
            {
                lineTool_1.LineParam.ChangeParameterOrder();
            }
            else
            {
                if (lineTool_0.LineParam.EndPoint.IsConnected(lineTool_1.LineParam.StartPoint))
                {
                    return;
                }
                if (lineTool_0.LineParam.StartPoint.IsConnected(lineTool_1.LineParam.StartPoint))
                {
                    lineTool_0.LineParam.ChangeParameterOrder();
                    return;
                }
                if (lineTool_0.LineParam.StartPoint.IsConnected(lineTool_1.LineParam.EndPoint))
                {
                    lineTool_0.ShapeParam.ChangeParameterOrder();
                    lineTool_1.ShapeParam.ChangeParameterOrder();
                    return;
                }
                List<VertexConnection> list_0 = [];
                double double_ = double.NaN;
                if (lineTool_0.LineParam.StartPoint.IsConnected(lineTool_1.LineParam.EndPoint, CommonConstants.ArrangeTolerance, ref double_))
                {
                    list_0.Add(new VertexConnection
                    {
                        Type = VertexConnection.ConnectionType.StartEnd,
                        Distance = double_
                    });
                }
                if (lineTool_0.LineParam.StartPoint.IsConnected(lineTool_1.LineParam.StartPoint, CommonConstants.ArrangeTolerance, ref double_))
                {
                    list_0.Add(new VertexConnection
                    {
                        Type = VertexConnection.ConnectionType.StartStart,
                        Distance = double_
                    });
                }
                if (lineTool_0.LineParam.EndPoint.IsConnected(lineTool_1.LineParam.EndPoint, CommonConstants.ArrangeTolerance, ref double_))
                {
                    list_0.Add(new VertexConnection
                    {
                        Type = VertexConnection.ConnectionType.EndEnd,
                        Distance = double_
                    });
                }
                if (lineTool_0.LineParam.EndPoint.IsConnected(lineTool_1.LineParam.StartPoint, CommonConstants.ArrangeTolerance, ref double_))
                {
                    list_0.Add(new VertexConnection
                    {
                        Type = VertexConnection.ConnectionType.EndStart,
                        Distance = double_
                    });
                }
                if (list_0.Count == 0)
                {
                    return;
                }
                VertexConnection? vertexConnection = list_0.FirstOrDefault(vertexConnection_0 => vertexConnection_0.Distance == list_0.Min(vertexConnection2 => vertexConnection2.Distance));
                if (vertexConnection != null)
                {
                    switch (vertexConnection.Type)
                    {
                        case VertexConnection.ConnectionType.StartStart:
                            lineTool_0.LineParam.ChangeParameterOrder();
                            break;
                        case VertexConnection.ConnectionType.StartEnd:
                            lineTool_0.ShapeParam.ChangeParameterOrder();
                            lineTool_1.ShapeParam.ChangeParameterOrder();
                            break;
                        case VertexConnection.ConnectionType.EndEnd:
                            lineTool_1.LineParam.ChangeParameterOrder();
                            break;
                        case VertexConnection.ConnectionType.EndStart:
                            break;
                        default:
                            break;
                    }
                }
            }
        }

        private static void Smethod4(LineTool lineTool_0, CurveTool curveTool_0, bool bool_0)
        {
            if (bool_0)
            {
                if (lineTool_0.LineParam.EndPoint.IsConnected(curveTool_0.CurveParam.StartPoint))
                {
                    return;
                }
                if (lineTool_0.LineParam.StartPoint.IsConnected(curveTool_0.CurveParam.EndPoint))
                {
                    lineTool_0.LineParam.ChangeParameterOrder();
                    curveTool_0.CurveParam.ChangeParameterOrder();
                    return;
                }
                if (lineTool_0.LineParam.StartPoint.IsConnected(curveTool_0.CurveParam.StartPoint))
                {
                    lineTool_0.LineParam.ChangeParameterOrder();
                    return;
                }
                if (lineTool_0.LineParam.EndPoint.IsConnected(curveTool_0.CurveParam.EndPoint))
                {
                    curveTool_0.CurveParam.ChangeParameterOrder();
                    return;
                }
                List<VertexConnection> list_0 = [];
                double double_ = double.NaN;
                if (lineTool_0.LineParam.StartPoint.IsConnected(curveTool_0.CurveParam.EndPoint, CommonConstants.ArrangeTolerance, ref double_))
                {
                    list_0.Add(new VertexConnection
                    {
                        Type = VertexConnection.ConnectionType.StartEnd,
                        Distance = double_
                    });
                }
                if (lineTool_0.LineParam.StartPoint.IsConnected(curveTool_0.CurveParam.StartPoint, CommonConstants.ArrangeTolerance, ref double_))
                {
                    list_0.Add(new VertexConnection
                    {
                        Type = VertexConnection.ConnectionType.StartStart,
                        Distance = double_
                    });
                }
                if (lineTool_0.LineParam.EndPoint.IsConnected(curveTool_0.CurveParam.EndPoint, CommonConstants.ArrangeTolerance, ref double_))
                {
                    list_0.Add(new VertexConnection
                    {
                        Type = VertexConnection.ConnectionType.EndEnd,
                        Distance = double_
                    });
                }
                if (lineTool_0.LineParam.EndPoint.IsConnected(curveTool_0.CurveParam.StartPoint, CommonConstants.ArrangeTolerance, ref double_))
                {
                    list_0.Add(new VertexConnection
                    {
                        Type = VertexConnection.ConnectionType.EndStart,
                        Distance = double_
                    });
                }
                if (list_0.Count == 0)
                {
                    return;
                }
                VertexConnection? vertexConnection = list_0.FirstOrDefault(vertexConnection_0 => vertexConnection_0.Distance == list_0.Min(vertexConnection3 => vertexConnection3.Distance));
                if (vertexConnection == null)
                {
                    return;
                }
                switch (vertexConnection.Type)
                {
                    case VertexConnection.ConnectionType.StartStart:
                        {
                            CurveParameter curveParam = curveTool_0.CurveParam;
                            if (!ArcHelper.IsPointInCurve(curveParam.CenterPoint, curveParam.Radius, curveParam.StartAngle, curveParam.EndAngle, lineTool_0.LineParam.EndPoint, CommonConstants.ArrangeTolerance, curveParam.Direction))
                            {
                                lineTool_0.LineParam.ChangeParameterOrder();
                            }
                            break;
                        }
                    case VertexConnection.ConnectionType.StartEnd:
                        lineTool_0.LineParam.ChangeParameterOrder();
                        curveTool_0.CurveParam.ChangeParameterOrder();
                        break;
                    case VertexConnection.ConnectionType.EndEnd:
                        curveTool_0.CurveParam.ChangeParameterOrder();
                        break;
                    case VertexConnection.ConnectionType.EndStart:
                        break;
                    default:
                        break;
                }
            }
            else if (curveTool_0.CurveParam.StartPoint.IsConnected(lineTool_0.LineParam.EndPoint))
            {
                lineTool_0.LineParam.ChangeParameterOrder();
                curveTool_0.CurveParam.ChangeParameterOrder();
            }
            else if (curveTool_0.CurveParam.StartPoint.IsConnected(lineTool_0.LineParam.StartPoint))
            {
                curveTool_0.CurveParam.ChangeParameterOrder();
            }
            else if (curveTool_0.CurveParam.EndPoint.IsConnected(lineTool_0.LineParam.EndPoint))
            {
                lineTool_0.LineParam.ChangeParameterOrder();
            }
            else
            {
                if (curveTool_0.CurveParam.EndPoint.IsConnected(lineTool_0.LineParam.StartPoint))
                {
                    return;
                }
                List<VertexConnection> list_1 = [];
                double double_2 = double.NaN;
                if (curveTool_0.CurveParam.StartPoint.IsConnected(lineTool_0.LineParam.EndPoint, CommonConstants.ArrangeTolerance, ref double_2))
                {
                    list_1.Add(new VertexConnection
                    {
                        Type = VertexConnection.ConnectionType.StartEnd,
                        Distance = double_2
                    });
                }
                if (curveTool_0.CurveParam.StartPoint.IsConnected(lineTool_0.LineParam.StartPoint, CommonConstants.ArrangeTolerance, ref double_2))
                {
                    list_1.Add(new VertexConnection
                    {
                        Type = VertexConnection.ConnectionType.StartStart,
                        Distance = double_2
                    });
                }
                if (curveTool_0.CurveParam.EndPoint.IsConnected(lineTool_0.LineParam.EndPoint, CommonConstants.ArrangeTolerance, ref double_2))
                {
                    list_1.Add(new VertexConnection
                    {
                        Type = VertexConnection.ConnectionType.EndEnd,
                        Distance = double_2
                    });
                }
                if (curveTool_0.CurveParam.EndPoint.IsConnected(lineTool_0.LineParam.StartPoint, CommonConstants.ArrangeTolerance, ref double_2))
                {
                    list_1.Add(new VertexConnection
                    {
                        Type = VertexConnection.ConnectionType.EndStart,
                        Distance = double_2
                    });
                }
                if (list_1.Count == 0)
                {
                    return;
                }
                VertexConnection? vertexConnection2 = list_1.FirstOrDefault(vertexConnection_0 => vertexConnection_0.Distance == list_1.Min(vertexConnection3 => vertexConnection3.Distance));
                if (vertexConnection2 == null)
                {
                    return;
                }
                switch (vertexConnection2.Type)
                {
                    case VertexConnection.ConnectionType.StartStart:
                        curveTool_0.CurveParam.ChangeParameterOrder();
                        break;
                    case VertexConnection.ConnectionType.StartEnd:
                        lineTool_0.LineParam.ChangeParameterOrder();
                        curveTool_0.CurveParam.ChangeParameterOrder();
                        break;
                    case VertexConnection.ConnectionType.EndStart:
                        if (!curveTool_0.CurveParam.StartPoint.IsConnected(lineTool_0.LineParam.EndPoint, CommonConstants.ArrangeTolerance, ref double_2))
                        {
                            CurveParameter curveParam2 = curveTool_0.CurveParam;
                            if (ArcHelper.IsPointInCurve(curveParam2.CenterPoint, curveParam2.Radius, curveParam2.StartAngle, curveParam2.EndAngle, lineTool_0.LineParam.EndPoint, CommonConstants.ArrangeTolerance, curveParam2.Direction))
                            {
                                lineTool_0.LineParam.ChangeParameterOrder();
                            }
                        }
                        break;
                    case VertexConnection.ConnectionType.EndEnd:
                        lineTool_0.LineParam.ChangeParameterOrder();
                        break;
                    default:
                        break;
                }
            }
        }

        private static void Smethod5(CurveTool curveTool_0, CurveTool curveTool_1)
        {
            if (curveTool_0.CurveParam.StartPoint.IsConnected(curveTool_1.CurveParam.EndPoint))
            {
                curveTool_0.CurveParam.ChangeParameterOrder();
                curveTool_1.CurveParam.ChangeParameterOrder();
            }
            else if (curveTool_0.CurveParam.StartPoint.IsConnected(curveTool_1.CurveParam.StartPoint))
            {
                curveTool_0.CurveParam.ChangeParameterOrder();
            }
            else if (curveTool_0.CurveParam.EndPoint.IsConnected(curveTool_1.CurveParam.EndPoint))
            {
                curveTool_1.CurveParam.ChangeParameterOrder();
            }
            else
            {
                if (curveTool_0.CurveParam.EndPoint.IsConnected(curveTool_1.CurveParam.StartPoint))
                {
                    return;
                }
                List<VertexConnection> list_0 = [];
                double double_ = double.NaN;
                if (curveTool_0.CurveParam.StartPoint.IsConnected(curveTool_1.CurveParam.EndPoint, CommonConstants.ArrangeTolerance, ref double_))
                {
                    list_0.Add(new VertexConnection
                    {
                        Type = VertexConnection.ConnectionType.StartEnd,
                        Distance = double_
                    });
                }
                if (curveTool_0.CurveParam.StartPoint.IsConnected(curveTool_1.CurveParam.StartPoint, CommonConstants.ArrangeTolerance, ref double_))
                {
                    list_0.Add(new VertexConnection
                    {
                        Type = VertexConnection.ConnectionType.StartStart,
                        Distance = double_
                    });
                }
                if (curveTool_0.CurveParam.EndPoint.IsConnected(curveTool_1.CurveParam.EndPoint, CommonConstants.ArrangeTolerance, ref double_))
                {
                    list_0.Add(new VertexConnection
                    {
                        Type = VertexConnection.ConnectionType.EndEnd,
                        Distance = double_
                    });
                }
                if (curveTool_0.CurveParam.EndPoint.IsConnected(curveTool_1.CurveParam.StartPoint, CommonConstants.ArrangeTolerance, ref double_))
                {
                    list_0.Add(new VertexConnection
                    {
                        Type = VertexConnection.ConnectionType.EndStart,
                        Distance = double_
                    });
                }
                if (list_0.Count == 0)
                {
                    return;
                }
                VertexConnection? vertexConnection = list_0.FirstOrDefault(vertexConnection_0 => vertexConnection_0.Distance == list_0.Min(vertexConnection2 => vertexConnection2.Distance));
                if (vertexConnection != null)
                {
                    switch (vertexConnection.Type)
                    {
                        case VertexConnection.ConnectionType.StartStart:
                            curveTool_0.CurveParam.ChangeParameterOrder();
                            break;
                        case VertexConnection.ConnectionType.StartEnd:
                            curveTool_0.CurveParam.ChangeParameterOrder();
                            curveTool_1.CurveParam.ChangeParameterOrder();
                            break;
                        case VertexConnection.ConnectionType.EndEnd:
                            curveTool_1.CurveParam.ChangeParameterOrder();
                            break;
                        case VertexConnection.ConnectionType.EndStart:
                            break;
                        default:
                            break;
                    }
                }
            }
        }

        public static List<IDrawObject> MeetLines(LineTool lineTool0, LineTool lineTool1, double double0, bool bool0, UnitPoint unitPoint0, CommonEnums.eArc3PDirection eArc3PDirection0)
        {
            List<IDrawObject> list = [];
            ArgumentNullException.ThrowIfNull(lineTool0);
            ArgumentNullException.ThrowIfNull(lineTool1);
            if (lineTool0.LineParam.EndPoint.IsConnected(lineTool1.LineParam.StartPoint, CommonConstants.MeetTolerance))
            {
                lineTool0.LineParam.EndPoint = lineTool1.LineParam.StartPoint;
                list.Add(lineTool0);
                list.Add(lineTool1);
                return list;
            }
            UnitPoint unitPoint_1 = UnitPoint.Empty;
            if (LineHelper.LinesIntersect(lineTool0.LineParam.StartPoint, lineTool0.LineParam.EndPoint, lineTool1.LineParam.StartPoint, lineTool1.LineParam.EndPoint, ref unitPoint_1, bool0: true, bool1: true))
            {
                bool flag = LineHelper.IsPointInLine(lineTool0.LineParam.StartPoint, lineTool0.LineParam.EndPoint, unitPoint_1, CommonConstants.PointTolerance);
                bool flag2 = LineHelper.IsPointInLine(lineTool1.LineParam.StartPoint, lineTool1.LineParam.EndPoint, unitPoint_1, CommonConstants.PointTolerance);
                if (flag && flag2)
                {
                    lineTool0.LineParam.EndPoint = unitPoint_1;
                    lineTool1.LineParam.StartPoint = unitPoint_1;
                    list.Add(lineTool0);
                    list.Add(lineTool1);
                }
                else if (flag)
                {
                    IDrawObject item = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(lineTool0.LineParam.EndPoint, lineTool1.LineParam.StartPoint));
                    list.Add(lineTool0);
                    list.Add(item);
                    list.Add(lineTool1);
                }
                else if (flag2)
                {
                    IDrawObject item2 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(lineTool0.LineParam.EndPoint, lineTool1.LineParam.StartPoint));
                    list.Add(lineTool0);
                    list.Add(item2);
                    list.Add(lineTool1);
                }
                else
                {
                    lineTool0.LineParam.EndPoint = unitPoint_1;
                    lineTool1.LineParam.StartPoint = unitPoint_1;
                    list.Add(lineTool0);
                    list.Add(lineTool1);
                }
            }
            else
            {
                UnitPoint p = FindOffsetCenterPoint(lineTool0, lineTool1, double0, bool0, unitPoint0, eArc3PDirection0);
                CurveParameter curveParameter = new(lineTool0.LineParam.EndPoint, p, lineTool1.LineParam.StartPoint);
                if (!curveParameter.CenterPoint.IsNaN)
                {
                    IDrawObject item3 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter);
                    list.Add(lineTool0);
                    list.Add(item3);
                    list.Add(lineTool1);
                }
                else
                {
                    IDrawObject item4 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(lineTool0.LineParam.EndPoint, lineTool1.LineParam.StartPoint));
                    list.Add(lineTool0);
                    list.Add(item4);
                    list.Add(lineTool1);
                }
            }
            return list;
        }

        public static List<IDrawObject> MeetLineCurve(LineTool lineTool0, CurveTool curveTool0, double double0, bool bool0, UnitPoint unitPoint0, CommonEnums.eArc3PDirection eArc3PDirection0)
        {
            List<IDrawObject> list = [];
            ArgumentNullException.ThrowIfNull(lineTool0);
            ArgumentNullException.ThrowIfNull(curveTool0);
            if (lineTool0.LineParam.EndPoint.IsConnected(curveTool0.CurveParam.StartPoint, CommonConstants.MeetTolerance))
            {
                lineTool0.LineParam.EndPoint = curveTool0.CurveParam.StartPoint;
                list.Add(lineTool0);
                list.Add(curveTool0);
                return list;
            }
            double double_1 = 0.0;
            double double_2 = 0.0;
            double double_3 = 0.0;
            double double_4 = 0.0;
            int num = CircleHelper.FindLineCircleIntersections(curveTool0.CurveParam.CenterPoint.X, curveTool0.CurveParam.CenterPoint.Y, curveTool0.CurveParam.Radius, lineTool0.LineParam.StartPoint.X, lineTool0.LineParam.StartPoint.Y, lineTool0.LineParam.EndPoint.X, lineTool0.LineParam.EndPoint.Y, ref double_1, ref double_2, ref double_3, ref double_4);
            if (num == 0)
            {
                LineTool lineSegmentFragmentFromCurve = GetLineSegmentFragmentFromCurve(curveTool0, bool0: true);
                UnitPoint p = FindOffsetCenterPoint(lineTool0, lineSegmentFragmentFromCurve, double0, bool0, unitPoint0, eArc3PDirection0);
                CurveParameter curveParameter = new(lineTool0.LineParam.EndPoint, p, curveTool0.CurveParam.StartPoint);
                if (!curveParameter.CenterPoint.IsNaN)
                {
                    IDrawObject item = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter);
                    list.Add(lineTool0);
                    list.Add(item);
                    list.Add(curveTool0);
                }
                else
                {
                    IDrawObject item2 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(lineTool0.LineParam.EndPoint, lineSegmentFragmentFromCurve.LineParam.StartPoint));
                    list.Add(lineTool0);
                    list.Add(item2);
                    list.Add(curveTool0);
                }
            }
            else
            {
                UnitPoint unitPoint = new(double_1, double_2);
                UnitPoint unitPoint_1 = new(double_3, double_4);
                if (num == 2)
                {
                    unitPoint = SelectLineAndArcIntersectionPointExtended(lineTool0, curveTool0, unitPoint, unitPoint_1, bool0: true);
                }
                bool flag = LineHelper.IsPointInLine(lineTool0.LineParam.StartPoint, lineTool0.LineParam.EndPoint, unitPoint, CommonConstants.PointTolerance);
                bool flag2;
                if ((flag2 = ArcHelper.IsPointOnCurve(curveTool0.CurveParam, unitPoint, CommonConstants.PointTolerance)) && flag)
                {
                    lineTool0.LineParam.EndPoint = unitPoint;
                    curveTool0.CurveParam.StartPoint = unitPoint;
                    list.Add(lineTool0);
                    list.Add(curveTool0);
                }
                else if (flag2)
                {
                    IDrawObject item3 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(lineTool0.LineParam.EndPoint, curveTool0.CurveParam.StartPoint));
                    list.Add(lineTool0);
                    list.Add(item3);
                    list.Add(curveTool0);
                }
                else if (flag)
                {
                    IDrawObject item4 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(lineTool0.LineParam.EndPoint, curveTool0.CurveParam.StartPoint));
                    list.Add(lineTool0);
                    list.Add(item4);
                    list.Add(curveTool0);
                }
                else
                {
                    LineTool lineSegmentFragmentFromCurve2 = GetLineSegmentFragmentFromCurve(curveTool0, bool0: true);
                    UnitPoint p2 = FindOffsetCenterPoint(lineTool0, lineSegmentFragmentFromCurve2, double0, bool0, unitPoint0, eArc3PDirection0);
                    _ = new CurveParameter(lineTool0.LineParam.EndPoint, p2, curveTool0.CurveParam.StartPoint);
                    IDrawObject item5 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(lineTool0.LineParam.EndPoint, lineSegmentFragmentFromCurve2.LineParam.StartPoint));
                    list.Add(lineTool0);
                    list.Add(item5);
                    list.Add(curveTool0);
                }
            }
            return list;
        }

        public static List<IDrawObject> MeetCurveLine(CurveTool curveTool0, LineTool lineTool0, double double0, bool bool0, UnitPoint unitPoint0, CommonEnums.eArc3PDirection eArc3PDirection0)
        {
            List<IDrawObject> list = [];
            ArgumentNullException.ThrowIfNull(curveTool0);
            ArgumentNullException.ThrowIfNull(lineTool0);
            if (curveTool0.CurveParam.EndPoint.IsConnected(lineTool0.LineParam.StartPoint, CommonConstants.MeetTolerance))
            {
                curveTool0.CurveParam.EndPoint = lineTool0.LineParam.StartPoint;
                list.Add(curveTool0);
                list.Add(lineTool0);
                return list;
            }
            double double_1 = 0.0;
            double double_2 = 0.0;
            double double_3 = 0.0;
            double double_4 = 0.0;
            int num = CircleHelper.FindLineCircleIntersections(curveTool0.CurveParam.CenterPoint.X, curveTool0.CurveParam.CenterPoint.Y, curveTool0.CurveParam.Radius, lineTool0.LineParam.StartPoint.X, lineTool0.LineParam.StartPoint.Y, lineTool0.LineParam.EndPoint.X, lineTool0.LineParam.EndPoint.Y, ref double_1, ref double_2, ref double_3, ref double_4);
            if (num == 0)
            {
                LineTool lineSegmentFragmentFromCurve = GetLineSegmentFragmentFromCurve(curveTool0, bool0: false);
                UnitPoint p = FindOffsetCenterPoint(lineSegmentFragmentFromCurve, lineTool0, double0, bool0, unitPoint0, eArc3PDirection0);
                CurveParameter curveParameter = new(curveTool0.CurveParam.EndPoint, p, lineTool0.LineParam.StartPoint);
                if (!curveParameter.CenterPoint.IsNaN)
                {
                    IDrawObject item = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter);
                    list.Add(curveTool0);
                    list.Add(item);
                    list.Add(lineTool0);
                }
                else
                {
                    IDrawObject item2 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(lineSegmentFragmentFromCurve.LineParam.EndPoint, lineTool0.LineParam.StartPoint));
                    list.Add(curveTool0);
                    list.Add(item2);
                    list.Add(lineTool0);
                }
            }
            else
            {
                UnitPoint unitPoint = new(double_1, double_2);
                UnitPoint unitPoint_1 = new(double_3, double_4);
                if (num == 2)
                {
                    unitPoint = SelectLineAndArcIntersectionPointExtended(lineTool0, curveTool0, unitPoint, unitPoint_1, bool0: false);
                }
                bool flag = LineHelper.IsPointInLine(lineTool0.LineParam.StartPoint, lineTool0.LineParam.EndPoint, unitPoint, CommonConstants.PointTolerance);
                bool flag2;
                if ((flag2 = ArcHelper.IsPointOnCurve(curveTool0.CurveParam, unitPoint, CommonConstants.PointTolerance)) && flag)
                {
                    lineTool0.LineParam.StartPoint = unitPoint;
                    curveTool0.CurveParam.EndPoint = unitPoint;
                    list.Add(curveTool0);
                    list.Add(lineTool0);
                }
                else if (flag2)
                {
                    IDrawObject item3 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(curveTool0.CurveParam.EndPoint, lineTool0.LineParam.StartPoint));
                    list.Add(curveTool0);
                    list.Add(item3);
                    list.Add(lineTool0);
                }
                else if (flag)
                {
                    IDrawObject item4 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(curveTool0.CurveParam.EndPoint, lineTool0.LineParam.StartPoint));
                    list.Add(curveTool0);
                    list.Add(item4);
                    list.Add(lineTool0);
                }
                else
                {
                    LineTool lineSegmentFragmentFromCurve2 = GetLineSegmentFragmentFromCurve(curveTool0, bool0: false);
                    UnitPoint p2 = FindOffsetCenterPoint(lineSegmentFragmentFromCurve2, lineTool0, double0, bool0, unitPoint0, eArc3PDirection0);
                    _ = new CurveParameter(curveTool0.CurveParam.EndPoint, p2, lineTool0.LineParam.StartPoint);
                    IDrawObject item5 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(lineSegmentFragmentFromCurve2.LineParam.EndPoint, lineTool0.LineParam.StartPoint));
                    list.Add(curveTool0);
                    list.Add(item5);
                    list.Add(lineTool0);
                }
            }
            return list;
        }

        public static List<IDrawObject> MeetCurveCurve(CurveTool curveTool0, CurveTool curveTool1, double double0, bool bool0, UnitPoint unitPoint0, CommonEnums.eArc3PDirection eArc3PDirection0)
        {
            List<IDrawObject> list = [];
            ArgumentNullException.ThrowIfNull(curveTool0);
            ArgumentNullException.ThrowIfNull(curveTool1);
            if (curveTool0.CurveParam.EndPoint.IsConnected(curveTool1.CurveParam.StartPoint, CommonConstants.MeetTolerance))
            {
                curveTool0.CurveParam.EndPoint = curveTool1.CurveParam.StartPoint;
                list.Add(curveTool0);
                list.Add(curveTool1);
                return list;
            }
            double double_1 = 0.0;
            double double_2 = 0.0;
            double double_3 = 0.0;
            double double_4 = 0.0;
            if (CircleHelper.CircleCirlceIntersection(curveTool0.CurveParam.CenterPoint.X, curveTool0.CurveParam.CenterPoint.Y, curveTool0.CurveParam.Radius, curveTool1.CurveParam.CenterPoint.X, curveTool1.CurveParam.CenterPoint.Y, curveTool1.CurveParam.Radius, ref double_1, ref double_2, ref double_3, ref double_4) == 0)
            {
                LineTool lineSegmentFragmentFromCurve = GetLineSegmentFragmentFromCurve(curveTool0, bool0: false);
                LineTool lineSegmentFragmentFromCurve2 = GetLineSegmentFragmentFromCurve(curveTool1, bool0: true);
                UnitPoint p = FindOffsetCenterPoint(lineSegmentFragmentFromCurve, lineSegmentFragmentFromCurve2, double0, bool0, unitPoint0, eArc3PDirection0);
                CurveParameter curveParameter = new(curveTool0.CurveParam.EndPoint, p, curveTool1.CurveParam.StartPoint);
                if (!curveParameter.CenterPoint.IsNaN)
                {
                    IDrawObject item = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter);
                    list.Add(curveTool0);
                    list.Add(item);
                    list.Add(curveTool1);
                }
                else
                {
                    IDrawObject item2 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(lineSegmentFragmentFromCurve.LineParam.EndPoint, lineSegmentFragmentFromCurve2.LineParam.StartPoint));
                    list.Add(curveTool0);
                    list.Add(item2);
                    list.Add(curveTool1);
                }
            }
            else
            {
                UnitPoint unitPoint_1 = new(double_1, double_2);
                UnitPoint unitPoint_2 = new(double_3, double_4);
                unitPoint_1 = SelectArcAndArcIntersectionPoint(curveTool0, curveTool1, unitPoint_1, unitPoint_2);
                bool flag = ArcHelper.IsPointOnCurve(curveTool0.CurveParam, unitPoint_1, CommonConstants.PointTolerance);
                bool flag2 = ArcHelper.IsPointOnCurve(curveTool1.CurveParam, unitPoint_1, CommonConstants.PointTolerance);
                if (flag && flag2)
                {
                    curveTool0.CurveParam.EndPoint = unitPoint_1;
                    curveTool1.CurveParam.StartPoint = unitPoint_1;
                    list.Add(curveTool0);
                    list.Add(curveTool1);
                }
                else if (!flag && !flag2)
                {
                    LineTool lineSegmentFragmentFromCurve3 = GetLineSegmentFragmentFromCurve(curveTool0, bool0: false);
                    LineTool lineSegmentFragmentFromCurve4 = GetLineSegmentFragmentFromCurve(curveTool1, bool0: true);
                    UnitPoint p2 = FindOffsetCenterPoint(lineSegmentFragmentFromCurve3, lineSegmentFragmentFromCurve4, double0, bool0, unitPoint0, eArc3PDirection0);
                    _ = new CurveParameter(curveTool0.CurveParam.EndPoint, p2, curveTool1.CurveParam.StartPoint);
                    IDrawObject item3 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(lineSegmentFragmentFromCurve3.LineParam.EndPoint, lineSegmentFragmentFromCurve4.LineParam.StartPoint));
                    list.Add(curveTool0);
                    list.Add(item3);
                    list.Add(curveTool1);
                }
                else
                {
                    IDrawObject item4 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(curveTool0.CurveParam.EndPoint, curveTool1.CurveParam.StartPoint));
                    list.Add(curveTool0);
                    list.Add(item4);
                    list.Add(curveTool1);
                }
            }
            return list;
        }

        public static UnitPoint SelectArcAndArcIntersectionPoint(CurveTool curveTool0, CurveTool curveTool1, UnitPoint unitPoint0, UnitPoint unitPoint1)
        {
            ArgumentNullException.ThrowIfNull(curveTool0);
            bool flag = ArcHelper.IsPointOnCurve(curveTool0.CurveParam, unitPoint0, CommonConstants.PointTolerance);
            ArgumentNullException.ThrowIfNull(curveTool1);
            bool flag2 = ArcHelper.IsPointOnCurve(curveTool1.CurveParam, unitPoint0, CommonConstants.PointTolerance);
            bool flag3 = flag && flag2;
            bool flag4 = ArcHelper.IsPointOnCurve(curveTool0.CurveParam, unitPoint1, CommonConstants.PointTolerance);
            bool flag5 = ArcHelper.IsPointOnCurve(curveTool1.CurveParam, unitPoint1, CommonConstants.PointTolerance);
            bool flag6 = flag4 && flag5;
            return flag3 && flag6
                ? (PointHelper.Distance(curveTool0.CurveParam.EndPoint, unitPoint0) < PointHelper.Distance(curveTool0.CurveParam.EndPoint, unitPoint1)) ? unitPoint0 : unitPoint1
                : flag3 ? unitPoint0 : flag6 ? unitPoint1 : !flag && !flag2 ? !flag4 && !flag5 ? unitPoint0 : unitPoint1 : unitPoint0;
        }

        public static UnitPoint FindOffsetCenterPoint(LineTool lineTool0, LineTool lineTool1, double double0, bool bool0, UnitPoint unitPoint0, CommonEnums.eArc3PDirection eArc3PDirection0)
        {
            bool flag = false;
            double num;
            double num2;
            if (eArc3PDirection0 == CommonEnums.eArc3PDirection.kCW && !bool0)
            {
                ArgumentNullException.ThrowIfNull(lineTool0);
                num = LineHelper.LineAngle(lineTool0.LineParam.EndPoint, lineTool0.LineParam.StartPoint);
                ArgumentNullException.ThrowIfNull(lineTool1);
                num2 = LineHelper.LineAngle(lineTool1.LineParam.StartPoint, lineTool1.LineParam.EndPoint);
                flag = true;
            }
            else
            {
                ArgumentNullException.ThrowIfNull(lineTool1);
                num = LineHelper.LineAngle(lineTool1.LineParam.StartPoint, lineTool1.LineParam.EndPoint);
                ArgumentNullException.ThrowIfNull(lineTool0);
                num2 = LineHelper.LineAngle(lineTool0.LineParam.EndPoint, lineTool0.LineParam.StartPoint);
            }
            if (num2 < num)
            {
                num2 += 360.0;
            }
            double num3 = ((num2 - num) / 2.0) + num;
            if (num == num2)
            {
                num3 = num + 90.0;
            }
            if (flag)
            {
                num3 += 180.0;
            }
            if (num3 > 360.0)
            {
                num3 -= 360.0;
            }
            return HitUtil.LineEndpointFloating(unitPoint0, ConversionHelper.DegressToRadians(num3), double0, bool0: false);
        }

        public static LineTool GetLineSegmentFragmentFromCurve(CurveTool curveTool0, bool bool0)
        {
            ArgumentNullException.ThrowIfNull(curveTool0);
            UnitPoint[] polylinePoints = curveTool0.GetPolylinePoints(isAllPoints: true);
            List<UnitPoint> list = bool0 ? [.. polylinePoints.Take(2)] : [.. polylinePoints.Skip(polylinePoints.Length - 2)];
            return (LineTool)ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(list[0], list[1]));
        }

        public static UnitPoint SelectLineAndArcIntersectionPointExtended(LineTool lineTool0, CurveTool curveTool0, UnitPoint unitPoint0, UnitPoint unitPoint1, bool bool0)
        {
            ArgumentNullException.ThrowIfNull(lineTool0);
            bool flag = LineHelper.IsPointInLine(lineTool0.LineParam.StartPoint, lineTool0.LineParam.EndPoint, unitPoint0, 0.0);
            bool flag3;
            ArgumentNullException.ThrowIfNull(curveTool0);
            bool flag2 = (flag3 = ArcHelper.IsPointOnCurve(curveTool0.CurveParam, unitPoint0, CommonConstants.PointTolerance)) && flag;
            bool flag4 = LineHelper.IsPointInLine(lineTool0.LineParam.StartPoint, lineTool0.LineParam.EndPoint, unitPoint1, 0.0);
            bool flag6;
            bool flag5 = (flag6 = ArcHelper.IsPointOnCurve(curveTool0.CurveParam, unitPoint1, CommonConstants.PointTolerance)) && flag4;
            if (flag2 && flag5)
            {
                UnitPoint result = (!bool0) ? ((PointHelper.Distance(lineTool0.LineParam.StartPoint, unitPoint0) > PointHelper.Distance(lineTool0.LineParam.StartPoint, unitPoint1)) ? unitPoint1 : unitPoint0) : ((PointHelper.Distance(lineTool0.LineParam.EndPoint, unitPoint0) > PointHelper.Distance(lineTool0.LineParam.EndPoint, unitPoint1)) ? unitPoint1 : unitPoint0);
                return result;
            }
            if (flag2)
            {
                return unitPoint0;
            }
            if (flag5)
            {
                return unitPoint1;
            }
            if (flag3 && flag6)
            {
                UnitPoint result2 = (!bool0) ? ((PointHelper.Distance(lineTool0.LineParam.StartPoint, unitPoint0) > PointHelper.Distance(lineTool0.LineParam.StartPoint, unitPoint1)) ? unitPoint1 : unitPoint0) : ((PointHelper.Distance(lineTool0.LineParam.EndPoint, unitPoint0) > PointHelper.Distance(lineTool0.LineParam.EndPoint, unitPoint1)) ? unitPoint1 : unitPoint0);
                return result2;
            }
            if (flag3)
            {
                return unitPoint0;
            }
            if (flag6)
            {
                return unitPoint1;
            }
            if (flag && flag4)
            {
                UnitPoint result3 = (!bool0) ? ((PointHelper.Distance(lineTool0.LineParam.StartPoint, unitPoint0) > PointHelper.Distance(lineTool0.LineParam.StartPoint, unitPoint1)) ? unitPoint1 : unitPoint0) : ((PointHelper.Distance(lineTool0.LineParam.EndPoint, unitPoint0) > PointHelper.Distance(lineTool0.LineParam.EndPoint, unitPoint1)) ? unitPoint1 : unitPoint0);
                return result3;
            }
            return flag
                ? unitPoint0
                : flag4
                ? unitPoint1
                : bool0
                ? (PointHelper.Distance(lineTool0.LineParam.StartPoint, unitPoint0) > PointHelper.Distance(lineTool0.LineParam.EndPoint, unitPoint0)) ? unitPoint0 : unitPoint1
                : (PointHelper.Distance(lineTool0.LineParam.StartPoint, unitPoint0) < PointHelper.Distance(lineTool0.LineParam.EndPoint, unitPoint0)) ? unitPoint0 : unitPoint1;
        }

        public static void ResolveLoops(ref List<IDrawObject> list0)
        {
            List<UnitPoint> list = [];
            UnitPoint unitPoint_ = UnitPoint.Empty;
            UnitPoint unitPoint_2 = UnitPoint.Empty;
            LineTool? lineTool = null;
            CurveTool? curveTool = null;
            LineTool? lineTool2 = null;
            CurveTool? curveTool2 = null;
            ArgumentNullException.ThrowIfNull(list0);
            _ = list0.Count;
            CommonEnums.eShape eShape = CommonEnums.eShape.Line;
            HitUtil.ResolveIntersectionStatus resolveIntersectionStatus = HitUtil.ResolveIntersectionStatus.NonIntersecting;
            bool flag = false;
            for (int i = 0; i < list0.Count - 1; i++)
            {
                int num = (i + 1) % list0.Count;
                IDrawObject drawObject = list0[i];
                switch (drawObject)
                {
                    case CurveTool curve when curve.ObjectType == CommonEnums.eShape.Curve:
                        curveTool = curve;
                        eShape = CommonEnums.eShape.Curve;
                        break;
                    case { ObjectType: CommonEnums.eShape.Line }:
                        lineTool = (LineTool)drawObject;
                        eShape = CommonEnums.eShape.Line;
                        break;
                    default:
                        break;
                }
                for (int j = num; j < list0.Count; j++)
                {
                    flag = false;
                    IDrawObject drawObject2 = list0[j];
                    switch (eShape)
                    {
                        case CommonEnums.eShape.Line:
                            resolveIntersectionStatus = HitUtil.IsIntersectsWithLine(lineTool, drawObject2, ref unitPoint_, ref unitPoint_2, CommonConstants.ResolveTolerance);
                            break;
                        case CommonEnums.eShape.Curve:
                            resolveIntersectionStatus = HitUtil.IsIntersectsWithCurve(curveTool, drawObject2, ref unitPoint_, ref unitPoint_2, CommonConstants.ResolveTolerance);
                            break;
                        case CommonEnums.eShape.Circle or CommonEnums.eShape.Arc or CommonEnums.eShape.Rectangle or
                            CommonEnums.eShape.Ellipse or CommonEnums.eShape.PolyLine or CommonEnums.eShape.Polygon or
                            CommonEnums.eShape.Text or CommonEnums.eShape.ClosedShape or
                            CommonEnums.eShape.LeadInLeadOut or CommonEnums.eShape.CAMShape or
                            CommonEnums.eShape.CuttingTool or CommonEnums.eShape.Arc2 or CommonEnums.eShape.Arc3 or
                            CommonEnums.eShape.BezierCurve or CommonEnums.eShape.PolyBezierCurve or
                            CommonEnums.eShape.Remnant or CommonEnums.eShape.Dimension or CommonEnums.eShape.Insert or
                            CommonEnums.eShape.Spline or CommonEnums.eShape.MText or
                            CommonEnums.eShape.RectangleUsingHeightWidth or
                            CommonEnums.eShape.RectangleUsingStartPointEndPoint or
                            CommonEnums.eShape.LineUsingInputDialog or CommonEnums.eShape.CircleUsingInputDialog or
                            CommonEnums.eShape.PolygonUsingInputDialog or
                            CommonEnums.eShape.EllipseUsingInputDialog or CommonEnums.eShape.ErrorTool or
                            CommonEnums.eShape.Point or CommonEnums.eShape.Oval or CommonEnums.eShape.RadiusSlot or
                            CommonEnums.eShape.CommonCutGuide or CommonEnums.eShape.CommonCutLeadGuide or
                            CommonEnums.eShape.CommonCutLeadDirectionGuide or CommonEnums.eShape.JoinTool or
                            CommonEnums.eShape.Square or CommonEnums.eShape.EquilateralTriangle or
                            CommonEnums.eShape.Triangle or CommonEnums.eShape.IrregularShape or
                            CommonEnums.eShape.Image or CommonEnums.eShape.TextMark:
                        default:
                            break;
                    }
                    if (drawObject2.ObjectType == CommonEnums.eShape.Line)
                    {
                        lineTool2 = (LineTool)drawObject2;
                    }
                    else if (drawObject2.ObjectType == CommonEnums.eShape.Curve)
                    {
                        curveTool2 = (CurveTool)drawObject2;
                    }
                    switch (resolveIntersectionStatus)
                    {
                        case HitUtil.ResolveIntersectionStatus.ShapeClosed:
                            return;
                        case HitUtil.ResolveIntersectionStatus.NonIntersecting:
                        default:
                            continue;
                        case HitUtil.ResolveIntersectionStatus.Shape1InsideShape2:
                            list0.RemoveAt(i);
                            flag = true;
                            break;
                        case HitUtil.ResolveIntersectionStatus.Parallel:
                        case HitUtil.ResolveIntersectionStatus.Shape2InsideShape1:
                            list0.RemoveAt(j);
                            flag = true;
                            break;
                        case HitUtil.ResolveIntersectionStatus.IsIntersecting:
                        case HitUtil.ResolveIntersectionStatus.Overlaps:
                            if (Smethod7(list0, i, j))
                            {
                                if (drawObject.ObjectType == CommonEnums.eShape.Line)
                                {
                                    lineTool.LineParam.EndPoint = unitPoint_;
                                }
                                else if (drawObject.ObjectType == CommonEnums.eShape.Curve)
                                {
                                    curveTool.CurveParam.EndPoint = unitPoint_;
                                }
                                if (drawObject2.ObjectType == CommonEnums.eShape.Line)
                                {
                                    lineTool2.LineParam.StartPoint = unitPoint_;
                                }
                                else if (drawObject2.ObjectType == CommonEnums.eShape.Curve)
                                {
                                    curveTool2.CurveParam.StartPoint = unitPoint_;
                                }
                                for (int k = i + 1; k < j; k++)
                                {
                                    list0.RemoveAt(i + 1);
                                }
                            }
                            else
                            {
                                if (drawObject.ObjectType == CommonEnums.eShape.Line)
                                {
                                    lineTool.LineParam.StartPoint = unitPoint_;
                                }
                                else if (drawObject.ObjectType == CommonEnums.eShape.Curve)
                                {
                                    curveTool.CurveParam.StartPoint = unitPoint_;
                                }
                                if (drawObject2.ObjectType == CommonEnums.eShape.Line)
                                {
                                    lineTool2.LineParam.EndPoint = unitPoint_;
                                }
                                else if (drawObject2.ObjectType == CommonEnums.eShape.Curve)
                                {
                                    curveTool2.CurveParam.EndPoint = unitPoint_;
                                }
                                Smethod6(list0, i, j);
                            }
                            list.Add(unitPoint_);
                            flag = true;
                            break;
                    }
                    break;
                }
                if (flag)
                {
                    i = -1;
                }
            }
        }

        private static void Smethod6(List<IDrawObject> list_0, int int_0, int int_1)
        {
            int count = list_0.Count;
            for (int i = int_1 + 1; i < count; i++)
            {
                list_0.RemoveAt(int_1 + 1);
            }
            for (int j = 0; j < int_0; j++)
            {
                list_0.RemoveAt(0);
            }
        }

        private static bool Smethod7(List<IDrawObject> list_0, int int_0, int int_1)
        {
            if (int_0 + 1 == int_1)
            {
                return true;
            }
            double num = 0.0;
            double num2 = 0.0;
            for (int i = int_0 + 1; i < int_1; i++)
            {
                IDrawObject drawObject = list_0[i];
                switch (drawObject)
                {
                    case CurveTool curve when curve.ObjectType == CommonEnums.eShape.Curve:
                        {
                            CurveTool curveTool = curve;
                            num += Math.Abs(Math.PI * 2.0 * curveTool.CurveParam.Radius * curveTool.CurveParam.SweepAngle / 360.0);
                            break;
                        }
                    case { ObjectType: CommonEnums.eShape.Line }:
                        {
                            LineTool lineTool = (LineTool)drawObject;
                            num += PointHelper.Distance(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint);
                            break;
                        }
                    default:
                        break;
                }
            }
            for (int j = int_1 + 1; j < list_0.Count; j++)
            {
                IDrawObject drawObject = list_0[j];
                switch (drawObject)
                {
                    case CurveTool curve2 when curve2.ObjectType == CommonEnums.eShape.Curve:
                        {
                            CurveTool curveTool2 = curve2;
                            num2 += Math.Abs(Math.PI * 2.0 * curveTool2.CurveParam.Radius * curveTool2.CurveParam.SweepAngle / 360.0);
                            break;
                        }
                    case { ObjectType: CommonEnums.eShape.Line }:
                        {
                            LineTool lineTool2 = (LineTool)drawObject;
                            num2 += PointHelper.Distance(lineTool2.LineParam.StartPoint, lineTool2.LineParam.EndPoint);
                            break;
                        }
                    default:
                        break;
                }
            }
            if (int_0 > 0)
            {
                for (int k = 0; k < int_0; k++)
                {
                    IDrawObject drawObject = list_0[k];
                    switch (drawObject)
                    {
                        case CurveTool curve3 when curve3.ObjectType == CommonEnums.eShape.Curve:
                            {
                                CurveTool curveTool3 = curve3;
                                num2 += Math.Abs(Math.PI * 2.0 * curveTool3.CurveParam.Radius * curveTool3.CurveParam.SweepAngle / 360.0);
                                break;
                            }
                        case { ObjectType: CommonEnums.eShape.Line }:
                            {
                                LineTool lineTool3 = (LineTool)drawObject;
                                num2 += PointHelper.Distance(lineTool3.LineParam.StartPoint, lineTool3.LineParam.EndPoint);
                                break;
                            }
                        default:
                            break;
                    }
                }
            }
            return num < num2;
        }

        public static void OffsetCloseShape(ref CloseShapeTool closeShapeTool0, OffsetShape offsetShape0)
        {
            ArgumentNullException.ThrowIfNull(offsetShape0);
            double offsetBy = offsetShape0.OffsetBy;
            bool offsetInside = offsetShape0.OffsetInside;
            ArgumentNullException.ThrowIfNull(closeShapeTool0);
            _ = closeShapeTool0.BoundingBox;
            if (closeShapeTool0.CloseShapeParam.DrawingObjects.Count == 1 && closeShapeTool0.CloseShapeParam.DrawingObjects[0].IsCloseShape && closeShapeTool0.CloseShapeParam.DrawingObjects[0].ObjectType != CommonEnums.eShape.Rectangle)
            {
                IDrawObject drawObject = closeShapeTool0.CloseShapeParam.DrawingObjects[0].Offset(offsetBy, offsetInside, closeShapeTool0);
                if (drawObject == null)
                {
                    closeShapeTool0 = null;
                }
                else
                {
                    closeShapeTool0.CloseShapeParam.DrawingObjects[0] = drawObject;
                }
                return;
            }
            List<IDrawObject>? list = Offset(offsetShape0, closeShapeTool0);
            if (list == null)
            {
                closeShapeTool0 = null;
                return;
            }
            _ = RectangleHelper.GetBoundingRectangle(list);
            closeShapeTool0.CloseShapeParam.DrawingObjects = list;
        }

        public static List<IDrawObject>? Offset(OffsetShape offsetShape0, List<IDrawObject> list0)
        {
            List<CloseShapeTool> closedShapes = CloseShapeTool.GetClosedShapes(list0);
            return closedShapes.Count == 0 ? null : Offset(offsetShape0, closedShapes.First());
        }

        public static List<IDrawObject>? Offset(OffsetShape offsetShape0, CloseShapeTool closeShapeTool0)
        {
            ArgumentNullException.ThrowIfNull(closeShapeTool0);
            List<IDrawObject> drawingObjects = closeShapeTool0.CloseShapeParam.DrawingObjects;
            List<IDrawObject> list_ = [];
            for (int i = 0; i < drawingObjects.Count; i++)
            {
                IDrawObject drawObject = drawingObjects[i];
                switch (drawObject.ObjectType)
                {
                    case CommonEnums.eShape.Spline:
                        {
                            UnitPoint[] polylinePoints2 = drawObject.GetPolylinePoints(isAllPoints: true);
                            if (polylinePoints2[0] == polylinePoints2[^1])
                            {
                                List<UnitPoint> list2 = [.. polylinePoints2.Take(polylinePoints2.Length - 1).Distinct()];
                                list2.Add(polylinePoints2[0]);
                                polylinePoints2 = [.. list2];
                            }
                            else
                            {
                                polylinePoints2 = [.. polylinePoints2.Distinct()];
                            }
                            list_.AddRange(SplineTool.GetLines(polylinePoints2));
                            break;
                        }
                    case CommonEnums.eShape.Arc:
                        {
                            ArcTool arcTool = (ArcTool)drawObject;
                            if (arcTool.ArcParam.SweepAngle < 0.001)
                            {
                                break;
                            }
                            drawObject = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, new CurveParameter(arcTool.ArcParam.CenterPoint, arcTool.ArcParam.Radius, arcTool.ArcParam.StartPoint, arcTool.ArcParam.EndPoint, arcTool.ArcParam.Direction));
                            goto default;
                        }
                    case CommonEnums.eShape.Line or CommonEnums.eShape.Circle or CommonEnums.eShape.Ellipse or
                        CommonEnums.eShape.Polygon or CommonEnums.eShape.Text or CommonEnums.eShape.ClosedShape or
                        CommonEnums.eShape.LeadInLeadOut or CommonEnums.eShape.CAMShape or
                        CommonEnums.eShape.CuttingTool or CommonEnums.eShape.Arc2 or CommonEnums.eShape.Arc3 or
                        CommonEnums.eShape.BezierCurve or CommonEnums.eShape.PolyBezierCurve or
                        CommonEnums.eShape.Remnant or CommonEnums.eShape.Curve or CommonEnums.eShape.Dimension or
                        CommonEnums.eShape.Insert or CommonEnums.eShape.MText or
                        CommonEnums.eShape.RectangleUsingHeightWidth or
                        CommonEnums.eShape.RectangleUsingStartPointEndPoint or
                        CommonEnums.eShape.LineUsingInputDialog or CommonEnums.eShape.CircleUsingInputDialog or
                        CommonEnums.eShape.PolygonUsingInputDialog or CommonEnums.eShape.EllipseUsingInputDialog or
                        CommonEnums.eShape.ErrorTool or CommonEnums.eShape.Point or CommonEnums.eShape.Oval or
                        CommonEnums.eShape.RadiusSlot or CommonEnums.eShape.CommonCutGuide or
                        CommonEnums.eShape.CommonCutLeadGuide or CommonEnums.eShape.CommonCutLeadDirectionGuide or
                        CommonEnums.eShape.JoinTool or CommonEnums.eShape.Square or
                        CommonEnums.eShape.EquilateralTriangle or CommonEnums.eShape.Triangle or
                        CommonEnums.eShape.IrregularShape or CommonEnums.eShape.Image or
                        CommonEnums.eShape.TextMark:
                    default:
                        list_.Add(drawObject);
                        break;
                    case CommonEnums.eShape.Rectangle:
                    case CommonEnums.eShape.PolyLine:
                        {
                            UnitPoint[] polylinePoints = drawObject.GetPolylinePoints(isAllPoints: true);
                            if (polylinePoints[0] == polylinePoints[^1])
                            {
                                List<UnitPoint> list = [.. polylinePoints.Take(polylinePoints.Length - 1).Distinct()];
                                list.Add(polylinePoints[0]);
                                polylinePoints = [.. list];
                            }
                            else
                            {
                                polylinePoints = [.. polylinePoints.Distinct()];
                            }
                            list_.AddRange(PolyLineTool.GetLines(polylinePoints));
                            break;
                        }
                }
            }
            ArrangeShapesInStartEndFormat(ref list_);
            CommonEnums.eArc3PDirection eArc3PDirection = ShapeHelper.GetDirection(list_);
            ArgumentNullException.ThrowIfNull(offsetShape0);
            if (offsetShape0.OffsetInside)
            {
                if (eArc3PDirection == CommonEnums.eArc3PDirection.kCW)
                {
                    eArc3PDirection = CommonEnums.eArc3PDirection.kCCW;
                    ReverseShapes(ref list_);
                }
            }
            else if (eArc3PDirection == CommonEnums.eArc3PDirection.kCCW)
            {
                eArc3PDirection = CommonEnums.eArc3PDirection.kCW;
                ReverseShapes(ref list_);
            }
            List<IDrawObject> list3 = [];
            for (int j = 0; j < list_.Count; j++)
            {
                list3.Add(list_[j].Clone());
            }
            closeShapeTool0 = CloseShapeTool.CreateCloseShapeFromShapes([.. list_]);
            for (int k = 0; k < list_.Count; k++)
            {
                switch (list_[k].ObjectType)
                {
                    case CommonEnums.eShape.Curve:
                        {
                            CurveParameter curveParameter_ = (CurveParameter)list_[k].ShapeParam;
                            curveParameter_ = OffsetHelper.OffsetCurve(curveParameter_, offsetShape0.OffsetBy, offsetShape0.OffsetInside, eArc3PDirection);
                            if (curveParameter_.Radius > 0.0)
                            {
                                list_[k].ShapeParam = curveParameter_;
                                break;
                            }
                            LineTool lineTool = (LineTool)(list_[k] = ArcHelper.GetTangentLineAtBisectorAngle(list3[k] as CurveTool));
                            list3[k] = lineTool.Clone();
                            k--;
                            break;
                        }
                    case CommonEnums.eShape.Line:
                        list_[k].ShapeParam = OffsetHelper.OffsetLine((LineParameter)list_[k].ShapeParam, offsetShape0.OffsetBy, offsetShape0.OffsetInside, closeShapeTool0);
                        break;
                    case CommonEnums.eShape.Circle or CommonEnums.eShape.Arc or CommonEnums.eShape.Rectangle or
                        CommonEnums.eShape.Ellipse or CommonEnums.eShape.PolyLine or CommonEnums.eShape.Polygon or
                        CommonEnums.eShape.Text or CommonEnums.eShape.ClosedShape or
                        CommonEnums.eShape.LeadInLeadOut or CommonEnums.eShape.CAMShape or
                        CommonEnums.eShape.CuttingTool or CommonEnums.eShape.Arc2 or CommonEnums.eShape.Arc3 or
                        CommonEnums.eShape.BezierCurve or CommonEnums.eShape.PolyBezierCurve or
                        CommonEnums.eShape.Remnant or CommonEnums.eShape.Dimension or CommonEnums.eShape.Insert or
                        CommonEnums.eShape.Spline or CommonEnums.eShape.MText or
                        CommonEnums.eShape.RectangleUsingHeightWidth or
                        CommonEnums.eShape.RectangleUsingStartPointEndPoint or
                        CommonEnums.eShape.LineUsingInputDialog or CommonEnums.eShape.CircleUsingInputDialog or
                        CommonEnums.eShape.PolygonUsingInputDialog or CommonEnums.eShape.EllipseUsingInputDialog or
                        CommonEnums.eShape.ErrorTool or CommonEnums.eShape.Point or CommonEnums.eShape.Oval or
                        CommonEnums.eShape.RadiusSlot or CommonEnums.eShape.CommonCutGuide or
                        CommonEnums.eShape.CommonCutLeadGuide or CommonEnums.eShape.CommonCutLeadDirectionGuide or
                        CommonEnums.eShape.JoinTool or CommonEnums.eShape.Square or
                        CommonEnums.eShape.EquilateralTriangle or CommonEnums.eShape.Triangle or
                        CommonEnums.eShape.IrregularShape or CommonEnums.eShape.Image or
                        CommonEnums.eShape.TextMark:
                    default:
                        break;
                }
            }
            if (list_.Count < 2)
            {
                return null;
            }
            if (list_.Count == 2)
            {
                IDrawObject drawObject2 = list_[0];
                IDrawObject drawObject3 = list_[1];
                if (drawObject2.ObjectType == CommonEnums.eShape.Line && drawObject3.ObjectType == CommonEnums.eShape.Line)
                {
                    return null;
                }
            }
            IDrawObject? drawObject4 = null;
            List<IDrawObject> list_2 = [];
            List<IDrawObject>? list4 = null;
            int num = 0;
            while (true)
            {
                if (num < list_.Count)
                {
                    int num2 = (num + 1) % list_.Count;
                    IDrawObject drawObject5 = list_[num];
                    IDrawObject drawObject6 = list_[num2];
                    if (drawObject5.ObjectType == CommonEnums.eShape.Line && drawObject6.ObjectType == CommonEnums.eShape.Line)
                    {
                        LineTool lineTool_ = (LineTool)ShapeFactory.CreateShape(CommonEnums.eShape.Line, drawObject5.ShapeParam);
                        LineTool lineTool_2 = (LineTool)ShapeFactory.CreateShape(CommonEnums.eShape.Line, drawObject6.ShapeParam);
                        LineParameter lineParameter = (LineParameter)list3[num].ShapeParam;
                        list4 = MeetLines(lineTool_, lineTool_2, offsetShape0.OffsetBy, offsetShape0.OffsetInside, lineParameter.EndPoint, eArc3PDirection);
                    }
                    else if (drawObject5.ObjectType == CommonEnums.eShape.Line && drawObject6.ObjectType == CommonEnums.eShape.Curve)
                    {
                        LineTool lineTool_3 = (LineTool)ShapeFactory.CreateShape(CommonEnums.eShape.Line, drawObject5.ShapeParam);
                        CurveTool curveTool_ = (CurveTool)ShapeFactory.CreateShape(CommonEnums.eShape.Curve, drawObject6.ShapeParam);
                        LineParameter lineParameter2 = (LineParameter)list3[num].ShapeParam;
                        list4 = MeetLineCurve(lineTool_3, curveTool_, offsetShape0.OffsetBy, offsetShape0.OffsetInside, lineParameter2.EndPoint, eArc3PDirection);
                    }
                    else if (drawObject5.ObjectType == CommonEnums.eShape.Curve && drawObject6.ObjectType == CommonEnums.eShape.Line)
                    {
                        CurveTool curveTool_2 = (CurveTool)ShapeFactory.CreateShape(CommonEnums.eShape.Curve, drawObject5.ShapeParam);
                        LineTool lineTool_4 = (LineTool)ShapeFactory.CreateShape(CommonEnums.eShape.Line, drawObject6.ShapeParam);
                        CurveParameter curveParameter = (CurveParameter)list3[num].ShapeParam;
                        list4 = (drawObject4 == null) ? MeetCurveLine(curveTool_2, lineTool_4, offsetShape0.OffsetBy, offsetShape0.OffsetInside, curveParameter.EndPoint, eArc3PDirection) : MeetCurveLine(drawObject4 as CurveTool, lineTool_4, offsetShape0.OffsetBy, offsetShape0.OffsetInside, curveParameter.EndPoint, eArc3PDirection);
                    }
                    else if (drawObject5.ObjectType == CommonEnums.eShape.Curve && drawObject6.ObjectType == CommonEnums.eShape.Curve)
                    {
                        CurveTool curveTool_3 = (CurveTool)ShapeFactory.CreateShape(CommonEnums.eShape.Curve, drawObject5.ShapeParam);
                        CurveTool curveTool_4 = (CurveTool)ShapeFactory.CreateShape(CommonEnums.eShape.Curve, drawObject6.ShapeParam);
                        CurveParameter curveParameter2 = (CurveParameter)list3[num].ShapeParam;
                        list4 = MeetCurveCurve(curveTool_3, curveTool_4, offsetShape0.OffsetBy, offsetShape0.OffsetInside, curveParameter2.EndPoint, eArc3PDirection);
                    }
                    else if (drawObject5.ObjectType == CommonEnums.eShape.Circle && drawObject6.ObjectType == CommonEnums.eShape.Circle)
                    {
                        list4 ??= [];
                        list4.Add(drawObject5);
                        list4.Add(drawObject6);
                    }
                    if (list4 == null || list4.Count <= 0)
                    {
                        break;
                    }
                    if (num > 0)
                    {
                        UnitPoint[] array = list4[0].ShapeParam.Points;
                        if (drawObject5.ObjectType == CommonEnums.eShape.Curve && ((CurveParameter)drawObject5.ShapeParam).Direction == CommonEnums.eArc3PDirection.kCW)
                        {
                            array =
                            [
                                drawObject4.ShapeParam.Points[2],
                                array[1],
                                array[0]
                            ];
                        }
                        else
                        {
                            ref UnitPoint reference = ref array[0];
                            reference = drawObject4.ShapeParam.Points[0];
                        }
                        list4[0].ShapeParam.Points = array;
                    }
                    if (list4.Count == 2)
                    {
                        list_2.Add(list4[0]);
                    }
                    else if (list4.Count > 2)
                    {
                        for (int l = 0; l < list4.Count - 1; l++)
                        {
                            list_2.Add(list4[l]);
                        }
                    }
                    drawObject4 = list4.Last();
                    if (num2 == 0)
                    {
                        IDrawObject drawObject7 = list_2.First();
                        UnitPoint[] array2 = drawObject7.ShapeParam.Points;
                        if (drawObject7.ObjectType == CommonEnums.eShape.Curve && ((CurveParameter)drawObject7.ShapeParam).Direction == CommonEnums.eArc3PDirection.kCW)
                        {
                            array2 =
                            [
                                drawObject4.ShapeParam.Points[2],
                                array2[1],
                                array2[0]
                            ];
                        }
                        else
                        {
                            ref UnitPoint reference2 = ref array2[0];
                            reference2 = drawObject4.ShapeParam.Points[0];
                        }
                        drawObject7.ShapeParam.Points = array2;
                    }
                    num++;
                    continue;
                }
                if (offsetShape0.CanResolveLoop)
                {
                    ResolveLoops(ref list_2);
                }
                for (int m = 0; m < list_2.Count; m++)
                {
                    IDrawObject drawObject8 = list_2[m];
                    if (drawObject8.ObjectType == CommonEnums.eShape.Curve)
                    {
                        CurveParameter curveParameter3 = (CurveParameter)drawObject8.ShapeParam;
                        if (curveParameter3.Direction == CommonEnums.eArc3PDirection.kCW)
                        {
                            curveParameter3.ChangeParameterOrder();
                        }
                        list_2[m] = ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(curveParameter3.CenterPoint, curveParameter3.Radius, curveParameter3.StartAngle, curveParameter3.EndAngle));
                    }
                }
                return list_2;
            }
            return null;
        }

        public static List<IDrawObject> ArrangeShapesInContinuousOrder(IReadOnlyList<IDrawObject> list0, CommonEnums.eArc3PDirection eArc3PDirection0)
        {
            List<IDrawObject> list_1 = [];
            ArgumentNullException.ThrowIfNull(list0);
            for (int i = 0; i < list0.Count; i++)
            {
                IDrawObject drawObject = list0[i];
                switch (drawObject.ObjectType)
                {
                    case CommonEnums.eShape.Arc:
                        {
                            ArcTool arcTool_ = (ArcTool)drawObject;
                            drawObject = ArcHelper.ConvertArcToCurve(arcTool_);
                            goto default;
                        }
                    case CommonEnums.eShape.Line or CommonEnums.eShape.Circle or CommonEnums.eShape.Ellipse or
                        CommonEnums.eShape.Polygon or CommonEnums.eShape.Text or CommonEnums.eShape.ClosedShape or
                        CommonEnums.eShape.LeadInLeadOut or CommonEnums.eShape.CAMShape or
                        CommonEnums.eShape.CuttingTool or CommonEnums.eShape.Arc2 or CommonEnums.eShape.Arc3 or
                        CommonEnums.eShape.BezierCurve or CommonEnums.eShape.PolyBezierCurve or
                        CommonEnums.eShape.Remnant or CommonEnums.eShape.Curve or CommonEnums.eShape.Dimension or
                        CommonEnums.eShape.Insert or CommonEnums.eShape.Spline or CommonEnums.eShape.MText or
                        CommonEnums.eShape.RectangleUsingHeightWidth or
                        CommonEnums.eShape.RectangleUsingStartPointEndPoint or
                        CommonEnums.eShape.LineUsingInputDialog or CommonEnums.eShape.CircleUsingInputDialog or
                        CommonEnums.eShape.PolygonUsingInputDialog or CommonEnums.eShape.EllipseUsingInputDialog or
                        CommonEnums.eShape.ErrorTool or CommonEnums.eShape.Point or CommonEnums.eShape.Oval or
                        CommonEnums.eShape.RadiusSlot or CommonEnums.eShape.CommonCutGuide or
                        CommonEnums.eShape.CommonCutLeadGuide or CommonEnums.eShape.CommonCutLeadDirectionGuide or
                        CommonEnums.eShape.JoinTool or CommonEnums.eShape.Square or
                        CommonEnums.eShape.EquilateralTriangle or CommonEnums.eShape.Triangle or
                        CommonEnums.eShape.IrregularShape or CommonEnums.eShape.Image or
                        CommonEnums.eShape.TextMark:
                    default:
                        list_1.Add(drawObject);
                        break;
                    case CommonEnums.eShape.Rectangle:
                    case CommonEnums.eShape.PolyLine:
                        {
                            UnitPoint[] polylinePoints = drawObject.GetPolylinePoints(isAllPoints: true);
                            if (polylinePoints[0] == polylinePoints[^1])
                            {
                                List<UnitPoint> list = [.. polylinePoints.Take(polylinePoints.Length - 1).Distinct()];
                                list.Add(polylinePoints[0]);
                                polylinePoints = [.. list];
                            }
                            else
                            {
                                polylinePoints = [.. polylinePoints.Distinct()];
                            }
                            list_1.AddRange(PolyLineTool.GetLines(polylinePoints));
                            break;
                        }
                }
            }
            ArrangeShapesInStartEndFormat(ref list_1);
            CommonEnums.eArc3PDirection direction = ShapeHelper.GetDirection(list_1);
            if (eArc3PDirection0 != direction)
            {
                ReverseShapes(ref list_1);
            }
            return list_1;
        }

        public static void ReverseShapes(ref List<IDrawObject> list0)
        {
            ArgumentNullException.ThrowIfNull(list0);
            list0.Reverse();
            for (int i = 0; i < list0.Count; i++)
            {
                list0[i].ShapeParam.ChangeParameterOrder();
            }
        }

    }
}
