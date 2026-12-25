using SteelsFab.CadCam.Errors;
using SteelsFab.CadCam.CAD.Canvases;
using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.CAM.Rendering;
using SteelsFab.CadCam.CAM.Toolpaths;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.Rendering;
using SteelsFab.Data;
using System;
using System.Security.Cryptography;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using netDxf.Units;
using SteelsFab.CadCam.CAM.Lead;
using SteelsFab.Localization;
using MessageBoxButtons = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;
using Avalonia.Media;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.Shared.ShapeHelpers
{
    internal partial class ShapeHelper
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

        public const string TransparentColor = CAMShapeTool.TransparentFill;


        public static void CheckForCloseShape(ref CadCanvas? wpfcadCanvas0, double double1)
        {
            List<IShapeParameter> list_ = [];
            ArgumentNullException.ThrowIfNull(wpfcadCanvas0);
            List<IDrawObject> list = [.. wpfcadCanvas0.DataModel.SelectedObjects];
            foreach (IDrawObject @object in wpfcadCanvas0.DataModel.BackgroundLayer.Objects)
            {
                wpfcadCanvas0.DataModel.RemoveFromSelectedObjectList(@object);
            }
            if (TryCloseSelectedShapes(double1, ref wpfcadCanvas0, ref list_))
            {
                return;
            }
            if (list_.Count > 0)
            {
                foreach (IShapeParameter item in list_)
                {
                    UnitPoint[] array = item switch
                    {
                        LightCurveParameter curve => [new UnitPoint(curve.X1, curve.Y1), new UnitPoint(curve.X2, curve.Y2)],
                        LightLineParameter line => [new UnitPoint(line.X1, line.Y1), new UnitPoint(line.X2, line.Y2)],
                        _ => item.Points
                    };
                    foreach (IDrawObject item2 in list)
                    {
                        UnitPoint[] points = item2.ShapeParam.Points;
                        int num = points.Length;
                        _ = array.Length;
                        if (points.Except(array).Count() < num)
                        {
                            wpfcadCanvas0.DataModel.AddObjectToSelectedList(item2);
                            break;
                        }
                    }
                }
                return;
            }
            List<IDrawObject> list_2 = [];
            if (!HitUtil.IsShapeSelfIntersectsForAll(wpfcadCanvas0.DataModel.DrawingObjects, double1, ref list_2))
            {
                return;
            }
            foreach (IDrawObject item3 in list_2)
            {
                wpfcadCanvas0.DataModel.AddObjectToSelectedList(item3);
            }
        }

        private static bool TryCloseSelectedShapes(double double_1, ref CadCanvas wpfcadCanvas_0, ref List<IShapeParameter> list_0)
        {
            if (wpfcadCanvas_0.DataModel.SelectedCount == 0)
            {
                _ = Common.ShowMessage(CommonFunction.GetUIMessage("SELECTION_ERROR_SELECTSHAPE"), CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
                return false;
            }
            List<IDrawObject> list = [.. wpfcadCanvas_0.DataModel.SelectedObjects];
            _ = list.RemoveAll(idrawObject_0 => idrawObject_0.ObjectType is CommonEnums.EShape.MText or CommonEnums.EShape.Text or CommonEnums.EShape.Insert or CommonEnums.EShape.Dimension or CommonEnums.EShape.ErrorTool);
            List<CloseShapeTool> closedShapes = CloseShapeTool.GetClosedShapes(list, double_1, ref list_0);
            wpfcadCanvas_0.DataModel.RemoveSelectedObjects();
            wpfcadCanvas_0.DataModel.DeselectedAllShapes();
            if (closedShapes.Count > 0 && list_0.Count <= 0)
            {
                try
                {
                    CAMShapeTool cAMShapeTool = new(closedShapes, MarkingHelper.GetMarkingShapes([.. wpfcadCanvas_0.DataModel.SelectedObjects]), OpenShapeHelper.GetOpenShapes([.. wpfcadCanvas_0.DataModel.SelectedObjects]), null, bool0: true);
                    if (cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer != null)
                    {
                        _ = Common.ShowMessage(CommonFunction.GetUIMessage("SHAPE_IS_CLOSED"), CommonFunction.GetUIMessage("CHECK_CLOSED_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Information);
                        return true;
                    }
                    _ = Common.ShowMessage(CommonFunction.GetUIMessage("CAM_SHAPE_CHECK_EEROR"), CommonFunction.GetUIMessage("CHECK_CLOSED_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
                    return false;
                }
                catch (CustomException ex)
                {
                    _ = ex.Shapes;
                    _ = Common.ShowMessage(ex.Message, CommonFunction.GetUIMessage("CHECK_CLOSED_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
                    return false;
                }
                catch (Exception caught) when (ErrorPolicy.IsRecoverable(caught))
                {
                    _ = Common.ShowMessage(CommonFunction.GetUIMessage("CAM_SHAPE_CHECK_EEROR"), CommonFunction.GetUIMessage("CHECK_CLOSED_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
                    return false;
                }
            }
            _ = Common.ShowMessage(CommonFunction.GetUIMessage("CAM_SHAPE_CHECK_EEROR"), CommonFunction.GetUIMessage("CHECK_CLOSED_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
            return false;
        }

        private static void ConnectLineToLine(LineTool lineTool_0, LineTool lineTool_1)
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

        private static void ConnectLineToCurve(LineTool lineTool_0, CurveTool curveTool_0, bool bool_0)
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

        private static void ConnectCurveToCurve(CurveTool curveTool_0, CurveTool curveTool_1)
        {
            if (curveTool_0.CurveParam.StartPoint.IsConnected(curveTool_1.CurveParam.EndPoint) && curveTool_0.CurveParam.EndPoint.IsConnected(curveTool_1.CurveParam.StartPoint))
            {
                return;
            }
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

        public static List<IDrawObject> MeetLines(LineTool lineTool0, LineTool lineTool1, double double1, bool bool0, UnitPoint unitPoint0, CommonEnums.EArc3PDirection eArc3PDirection0)
        {
            List<IDrawObject> list = [];
            ArgumentNullException.ThrowIfNull(lineTool0);
            ArgumentNullException.ThrowIfNull(lineTool1);
            if (lineTool0.LineParam.EndPoint.IsConnected(lineTool1.LineParam.StartPoint, CommonConstants.MeetTolerance))
            {
                UnitPoint unitPoint_1 = UnitPoint.Empty;
                if (LineHelper.LinesIntersect(lineTool0.LineParam.StartPoint, lineTool0.LineParam.EndPoint, lineTool1.LineParam.StartPoint, lineTool1.LineParam.EndPoint, ref unitPoint_1, bool0: true, bool1: true))
                {
                    if (PointHelper.Distance(lineTool0.LineParam.EndPoint, unitPoint_1) > double1 * 2.0)
                    {
                        unitPoint_1 = lineTool1.LineParam.StartPoint;
                    }
                    lineTool0.LineParam.EndPoint = unitPoint_1;
                    lineTool1.LineParam.StartPoint = unitPoint_1;
                    list.Add(lineTool0);
                    list.Add(lineTool1);
                }
                else
                {
                    lineTool0.LineParam.EndPoint = lineTool1.LineParam.StartPoint;
                    list.Add(lineTool0);
                    list.Add(lineTool1);
                }
                return list;
            }
            UnitPoint unitPoint_2 = UnitPoint.Empty;
            if (LineHelper.LinesIntersect(lineTool0.LineParam.StartPoint, lineTool0.LineParam.EndPoint, lineTool1.LineParam.StartPoint, lineTool1.LineParam.EndPoint, ref unitPoint_2, bool0: true, bool1: true))
            {
                bool flag = LineHelper.IsPointInLine(lineTool0.LineParam.StartPoint, lineTool0.LineParam.EndPoint, unitPoint_2, CommonConstants.PointTolerance);
                bool flag2 = LineHelper.IsPointInLine(lineTool1.LineParam.StartPoint, lineTool1.LineParam.EndPoint, unitPoint_2, CommonConstants.PointTolerance);
                if (flag && flag2)
                {
                    lineTool0.LineParam.EndPoint = unitPoint_2;
                    lineTool1.LineParam.StartPoint = unitPoint_2;
                    list.Add(lineTool0);
                    list.Add(lineTool1);
                }
                else if (flag)
                {
                    IDrawObject item = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(lineTool0.LineParam.EndPoint, lineTool1.LineParam.StartPoint));
                    list.Add(lineTool0);
                    list.Add(item);
                    list.Add(lineTool1);
                }
                else if (flag2)
                {
                    IDrawObject item2 = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(lineTool0.LineParam.EndPoint, lineTool1.LineParam.StartPoint));
                    list.Add(lineTool0);
                    list.Add(item2);
                    list.Add(lineTool1);
                }
                else
                {
                    UnitPoint p = FindOffsetCenterPoint(lineTool0, lineTool1, double1, bool0, unitPoint0, eArc3PDirection0);
                    CurveParameter curveParameter = new(lineTool0.LineParam.EndPoint, p, lineTool1.LineParam.StartPoint)
                    {
                        IsGenerated = true
                    };
                    CurveParameter curveParameter2 = curveParameter;
                    if (!curveParameter2.CenterPoint.IsNaN)
                    {
                        IDrawObject item3 = ShapeFactory.CreateShape(CommonEnums.EShape.Curve, curveParameter2);
                        list.Add(lineTool0);
                        list.Add(item3);
                        list.Add(lineTool1);
                    }
                    else
                    {
                        IDrawObject item4 = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(lineTool0.LineParam.EndPoint, lineTool1.LineParam.StartPoint));
                        list.Add(lineTool0);
                        list.Add(item4);
                        list.Add(lineTool1);
                    }
                }
            }
            else
            {
                UnitPoint p2 = FindOffsetCenterPoint(lineTool0, lineTool1, double1, bool0, unitPoint0, eArc3PDirection0);
                CurveParameter curveParameter3 = new(lineTool0.LineParam.EndPoint, p2, lineTool1.LineParam.StartPoint)
                {
                    IsGenerated = true
                };
                CurveParameter curveParameter4 = curveParameter3;
                if (!curveParameter4.CenterPoint.IsNaN)
                {
                    IDrawObject item5 = ShapeFactory.CreateShape(CommonEnums.EShape.Curve, curveParameter4);
                    list.Add(lineTool0);
                    list.Add(item5);
                    list.Add(lineTool1);
                }
                else
                {
                    IDrawObject item6 = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(lineTool0.LineParam.EndPoint, lineTool1.LineParam.StartPoint));
                    list.Add(lineTool0);
                    list.Add(item6);
                    list.Add(lineTool1);
                }
            }
            return list;
        }

        public static List<IDrawObject> MeetLineCurve(LineTool lineTool0, CurveTool curveTool0, double double1, bool bool0, UnitPoint unitPoint0, CommonEnums.EArc3PDirection eArc3PDirection0)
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
            double double_2 = 0.0;
            double double_3 = 0.0;
            double double_4 = 0.0;
            double double_5 = 0.0;
            int num = CircleHelper.FindLineCircleIntersections(curveTool0.CurveParam.CenterPoint.X, curveTool0.CurveParam.CenterPoint.Y, curveTool0.CurveParam.Radius, lineTool0.LineParam.StartPoint.X, lineTool0.LineParam.StartPoint.Y, lineTool0.LineParam.EndPoint.X, lineTool0.LineParam.EndPoint.Y, ref double_2, ref double_3, ref double_4, ref double_5);
            if (num == 0)
            {
                LineTool lineSegmentFragmentFromCurve = GetLineSegmentFragmentFromCurve(curveTool0, bool0: true);
                UnitPoint p = FindOffsetCenterPoint(lineTool0, lineSegmentFragmentFromCurve, double1, bool0, unitPoint0, eArc3PDirection0);
                CurveParameter curveParameter = new(lineTool0.LineParam.EndPoint, p, curveTool0.CurveParam.StartPoint)
                {
                    IsGenerated = true
                };
                CurveParameter curveParameter2 = curveParameter;
                if (!curveParameter2.CenterPoint.IsNaN)
                {
                    IDrawObject item = ShapeFactory.CreateShape(CommonEnums.EShape.Curve, curveParameter2);
                    list.Add(lineTool0);
                    list.Add(item);
                    list.Add(curveTool0);
                }
                else
                {
                    IDrawObject item2 = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(lineTool0.LineParam.EndPoint, lineSegmentFragmentFromCurve.LineParam.StartPoint));
                    list.Add(lineTool0);
                    list.Add(item2);
                    list.Add(curveTool0);
                }
            }
            else
            {
                UnitPoint unitPoint = new(double_2, double_3);
                UnitPoint unitPoint_1 = new(double_4, double_5);
                if (num == 2)
                {
                    unitPoint = SelectLineAndArcIntersectionPointExtended(lineTool0, curveTool0, unitPoint, unitPoint_1, bool0: true);
                }
                bool flag = LineHelper.IsPointInLine(lineTool0.LineParam.StartPoint, lineTool0.LineParam.EndPoint, unitPoint, CommonConstants.PointTolerance);
                bool flag2;
                if ((flag2 = ArcHelper.IsPointOnCurve(curveTool0.CurveParam, unitPoint, CommonConstants.LineIntersectionTolerance)) && flag)
                {
                    lineTool0.LineParam.EndPoint = unitPoint;
                    curveTool0.CurveParam.StartPoint = unitPoint;
                    list.Add(lineTool0);
                    list.Add(curveTool0);
                }
                else if (flag2)
                {
                    IDrawObject item3 = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(lineTool0.LineParam.EndPoint, curveTool0.CurveParam.StartPoint));
                    list.Add(lineTool0);
                    list.Add(item3);
                    list.Add(curveTool0);
                }
                else if (flag)
                {
                    IDrawObject item4 = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(lineTool0.LineParam.EndPoint, curveTool0.CurveParam.StartPoint));
                    list.Add(lineTool0);
                    list.Add(item4);
                    list.Add(curveTool0);
                }
                else
                {
                    LineTool lineSegmentFragmentFromCurve2 = GetLineSegmentFragmentFromCurve(curveTool0, bool0: true);
                    UnitPoint unitPoint2 = FindOffsetCenterPoint(lineTool0, lineSegmentFragmentFromCurve2, double1, bool0, unitPoint0, eArc3PDirection0);
                    CurveParameter curveParameter3 = new(lineTool0.LineParam.EndPoint, unitPoint2, curveTool0.CurveParam.StartPoint)
                    {
                        IsGenerated = true
                    };
                    CurveParameter curveParameter4 = curveParameter3;
                    if (!curveParameter4.CenterPoint.IsNaN && curveParameter4.ArcCenter.EqualsInPrecision(unitPoint2, CommonConstants.ArrangeTolerance))
                    {
                        IDrawObject item5 = ShapeFactory.CreateShape(CommonEnums.EShape.Curve, curveParameter4);
                        list.Add(lineTool0);
                        list.Add(item5);
                        list.Add(curveTool0);
                    }
                    else
                    {
                        IDrawObject item6 = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(lineTool0.LineParam.EndPoint, curveTool0.CurveParam.StartPoint));
                        list.Add(lineTool0);
                        list.Add(item6);
                        list.Add(curveTool0);
                    }
                }
            }
            return list;
        }

        public static List<IDrawObject> MeetCurveLine(CurveTool curveTool0, LineTool lineTool0, double double1, bool bool0, UnitPoint unitPoint0, CommonEnums.EArc3PDirection eArc3PDirection0)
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
            double double_2 = 0.0;
            double double_3 = 0.0;
            double double_4 = 0.0;
            double double_5 = 0.0;
            int num = CircleHelper.FindLineCircleIntersections(curveTool0.CurveParam.CenterPoint.X, curveTool0.CurveParam.CenterPoint.Y, curveTool0.CurveParam.Radius, lineTool0.LineParam.StartPoint.X, lineTool0.LineParam.StartPoint.Y, lineTool0.LineParam.EndPoint.X, lineTool0.LineParam.EndPoint.Y, ref double_2, ref double_3, ref double_4, ref double_5);
            if (num == 0)
            {
                LineTool lineSegmentFragmentFromCurve = GetLineSegmentFragmentFromCurve(curveTool0, bool0: false);
                UnitPoint p = FindOffsetCenterPoint(lineSegmentFragmentFromCurve, lineTool0, double1, bool0, unitPoint0, eArc3PDirection0);
                CurveParameter curveParameter = new(curveTool0.CurveParam.EndPoint, p, lineTool0.LineParam.StartPoint)
                {
                    IsGenerated = true
                };
                CurveParameter curveParameter2 = curveParameter;
                if (!curveParameter2.CenterPoint.IsNaN)
                {
                    IDrawObject item = ShapeFactory.CreateShape(CommonEnums.EShape.Curve, curveParameter2);
                    list.Add(curveTool0);
                    list.Add(item);
                    list.Add(lineTool0);
                }
                else
                {
                    IDrawObject item2 = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(lineSegmentFragmentFromCurve.LineParam.EndPoint, lineTool0.LineParam.StartPoint));
                    list.Add(curveTool0);
                    list.Add(item2);
                    list.Add(lineTool0);
                }
            }
            else
            {
                UnitPoint unitPoint = new(double_2, double_3);
                UnitPoint unitPoint_1 = new(double_4, double_5);
                if (num == 2)
                {
                    unitPoint = SelectLineAndArcIntersectionPointExtended(lineTool0, curveTool0, unitPoint, unitPoint_1, bool0: false);
                }
                bool flag = LineHelper.IsPointInLine(lineTool0.LineParam.StartPoint, lineTool0.LineParam.EndPoint, unitPoint, CommonConstants.PointTolerance);
                bool flag2;
                if ((flag2 = ArcHelper.IsPointOnCurve(curveTool0.CurveParam, unitPoint, CommonConstants.LineIntersectionTolerance)) && flag)
                {
                    lineTool0.LineParam.StartPoint = unitPoint;
                    curveTool0.CurveParam.EndPoint = unitPoint;
                    list.Add(curveTool0);
                    list.Add(lineTool0);
                }
                else if (flag2)
                {
                    IDrawObject item3 = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(curveTool0.CurveParam.EndPoint, lineTool0.LineParam.StartPoint));
                    list.Add(curveTool0);
                    list.Add(item3);
                    list.Add(lineTool0);
                }
                else if (flag)
                {
                    IDrawObject item4 = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(curveTool0.CurveParam.EndPoint, lineTool0.LineParam.StartPoint));
                    list.Add(curveTool0);
                    list.Add(item4);
                    list.Add(lineTool0);
                }
                else
                {
                    LineTool lineSegmentFragmentFromCurve2 = GetLineSegmentFragmentFromCurve(curveTool0, bool0: false);
                    UnitPoint unitPoint2 = FindOffsetCenterPoint(lineSegmentFragmentFromCurve2, lineTool0, double1, bool0, unitPoint0, eArc3PDirection0);
                    CurveParameter curveParameter3 = new(curveTool0.CurveParam.EndPoint, unitPoint2, lineTool0.LineParam.StartPoint)
                    {
                        IsGenerated = true
                    };
                    CurveParameter curveParameter4 = curveParameter3;
                    if (!curveParameter4.CenterPoint.IsNaN && curveParameter4.ArcCenter.EqualsInPrecision(unitPoint2, CommonConstants.ArrangeTolerance))
                    {
                        IDrawObject item5 = ShapeFactory.CreateShape(CommonEnums.EShape.Curve, curveParameter4);
                        list.Add(curveTool0);
                        list.Add(item5);
                        list.Add(lineTool0);
                    }
                    else
                    {
                        IDrawObject item6 = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(curveTool0.CurveParam.EndPoint, lineTool0.LineParam.StartPoint));
                        list.Add(curveTool0);
                        list.Add(item6);
                        list.Add(lineTool0);
                    }
                }
            }
            return list;
        }

        public static List<IDrawObject> MeetCurveCurve(CurveTool curveTool0, CurveTool curveTool1, double double1, bool bool0, UnitPoint unitPoint0, CommonEnums.EArc3PDirection eArc3PDirection0)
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
            double double_2 = 0.0;
            double double_3 = 0.0;
            double double_4 = 0.0;
            double double_5 = 0.0;
            if (CircleHelper.CircleCirlceIntersection(curveTool0.CurveParam.CenterPoint.X, curveTool0.CurveParam.CenterPoint.Y, curveTool0.CurveParam.Radius, curveTool1.CurveParam.CenterPoint.X, curveTool1.CurveParam.CenterPoint.Y, curveTool1.CurveParam.Radius, ref double_2, ref double_3, ref double_4, ref double_5) == 0)
            {
                LineTool lineSegmentFragmentFromCurve = GetLineSegmentFragmentFromCurve(curveTool0, bool0: false);
                LineTool lineSegmentFragmentFromCurve2 = GetLineSegmentFragmentFromCurve(curveTool1, bool0: true);
                UnitPoint p = FindOffsetCenterPoint(lineSegmentFragmentFromCurve, lineSegmentFragmentFromCurve2, double1, bool0, unitPoint0, eArc3PDirection0);
                CurveParameter curveParameter = new(curveTool0.CurveParam.EndPoint, p, curveTool1.CurveParam.StartPoint)
                {
                    IsGenerated = true
                };
                CurveParameter curveParameter2 = curveParameter;
                if (!curveParameter2.CenterPoint.IsNaN)
                {
                    IDrawObject item = ShapeFactory.CreateShape(CommonEnums.EShape.Curve, curveParameter2);
                    list.Add(curveTool0);
                    list.Add(item);
                    list.Add(curveTool1);
                }
                else
                {
                    IDrawObject item2 = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(lineSegmentFragmentFromCurve.LineParam.EndPoint, lineSegmentFragmentFromCurve2.LineParam.StartPoint));
                    list.Add(curveTool0);
                    list.Add(item2);
                    list.Add(curveTool1);
                }
            }
            else
            {
                UnitPoint unitPoint_1 = new(double_2, double_3);
                UnitPoint unitPoint_2 = new(double_4, double_5);
                unitPoint_1 = SelectArcAndArcIntersectionPoint(curveTool0, curveTool1, unitPoint_1, unitPoint_2);
                if (curveTool0.CurveParam.EndPoint.IsConnected(unitPoint_1, CommonConstants.MeetTolerance))
                {
                    curveTool0.CurveParam.EndPoint = unitPoint_1;
                }
                if (curveTool1.CurveParam.StartPoint.IsConnected(unitPoint_1, CommonConstants.MeetTolerance))
                {
                    curveTool1.CurveParam.StartPoint = unitPoint_1;
                }
                bool flag = ArcHelper.IsPointOnCurve(curveTool0.CurveParam, unitPoint_1, CommonConstants.PointTolerance);
                bool flag2 = ArcHelper.IsPointOnCurve(curveTool1.CurveParam, unitPoint_1, CommonConstants.PointTolerance);
                if (flag && flag2)
                {
                    ArcHelper.ConnectCurvesToIntersectPoint(curveTool0.CurveParam, curveTool1.CurveParam, unitPoint_1);
                    list.Add(curveTool0);
                    list.Add(curveTool1);
                }
                else if (!flag && !flag2)
                {
                    LineTool lineSegmentFragmentFromCurve3 = GetLineSegmentFragmentFromCurve(curveTool0, bool0: false);
                    LineTool lineSegmentFragmentFromCurve4 = GetLineSegmentFragmentFromCurve(curveTool1, bool0: true);
                    UnitPoint p2 = FindOffsetCenterPoint(lineSegmentFragmentFromCurve3, lineSegmentFragmentFromCurve4, double1, bool0, unitPoint0, eArc3PDirection0);
                    CurveParameter curveParameter3 = new(curveTool0.CurveParam.EndPoint, p2, curveTool1.CurveParam.StartPoint)
                    {
                        IsGenerated = true
                    };
                    CurveParameter curveParameter4 = curveParameter3;
                    if (!curveParameter4.CenterPoint.IsNaN)
                    {
                        IDrawObject item3 = ShapeFactory.CreateShape(CommonEnums.EShape.Curve, curveParameter4);
                        list.Add(curveTool0);
                        list.Add(item3);
                        list.Add(curveTool1);
                    }
                    else
                    {
                        IDrawObject item4 = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(lineSegmentFragmentFromCurve3.LineParam.EndPoint, lineSegmentFragmentFromCurve4.LineParam.StartPoint));
                        list.Add(curveTool0);
                        list.Add(item4);
                        list.Add(curveTool1);
                    }
                }
                else
                {
                    IDrawObject item5 = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(curveTool0.CurveParam.EndPoint, curveTool1.CurveParam.StartPoint));
                    list.Add(curveTool0);
                    list.Add(item5);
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

        public static UnitPoint FindOffsetCenterPoint(LineTool lineTool0, LineTool lineTool1, double double1, bool bool0, UnitPoint unitPoint0, CommonEnums.EArc3PDirection eArc3PDirection0)
        {
            bool flag = false;
            double num;
            double num2;
            if (eArc3PDirection0 == CommonEnums.EArc3PDirection.kCW && !bool0)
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
            return HitUtil.LineEndpointFloating(unitPoint0, ConversionHelper.DegressToRadians(num3), double1, bool0: false);
        }

        public static LineTool GetLineSegmentFragmentFromCurve(CurveTool curveTool0, bool bool0)
        {
            ArgumentNullException.ThrowIfNull(curveTool0);
            UnitPoint[] polylinePoints = curveTool0.GetPolylinePoints(isAllPoints: true);
            List<UnitPoint> list = bool0 ? [.. polylinePoints.Take(2)] : [.. polylinePoints.Skip(polylinePoints.Length - 3)];
            return (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(list[0], list.Last()));
        }

        public static UnitPoint SelectLineAndArcIntersectionPointExtended(LineTool lineTool0, CurveTool curveTool0, UnitPoint unitPoint0, UnitPoint unitPoint1, bool bool0)
        {
            ArgumentNullException.ThrowIfNull(lineTool0);
            bool flag = LineHelper.IsPointInLine(lineTool0.LineParam.StartPoint, lineTool0.LineParam.EndPoint, unitPoint0, 0.0);
            bool flag3;
            ArgumentNullException.ThrowIfNull(curveTool0);
            bool flag2 = (flag3 = ArcHelper.IsPointOnCurve(curveTool0.CurveParam, unitPoint0, CommonConstants.LineIntersectionTolerance)) && flag;
            bool flag4 = LineHelper.IsPointInLine(lineTool0.LineParam.StartPoint, lineTool0.LineParam.EndPoint, unitPoint1, 0.0);
            bool flag6;
            bool flag5 = (flag6 = ArcHelper.IsPointOnCurve(curveTool0.CurveParam, unitPoint1, CommonConstants.LineIntersectionTolerance)) && flag4;
            if (flag2 && flag5)
            {
                UnitPoint result = (!bool0) ? ((PointHelper.Distance(lineTool0.LineParam.StartPoint, unitPoint0) > PointHelper.Distance(lineTool0.LineParam.StartPoint, unitPoint1)) ? unitPoint1 : unitPoint0) : ((PointHelper.Distance(lineTool0.LineParam.EndPoint, unitPoint0) > PointHelper.Distance(lineTool0.LineParam.EndPoint, unitPoint1)) ? unitPoint1 : unitPoint0);
                return result;
            }
            if (!flag3 && !flag6)
            {
                if (!flag && !flag4)
                {
                    return bool0
                        ? (PointHelper.Distance(lineTool0.LineParam.EndPoint, unitPoint0) > PointHelper.Distance(lineTool0.LineParam.EndPoint, unitPoint1)) ? unitPoint1 : unitPoint0
                        : (PointHelper.Distance(lineTool0.LineParam.StartPoint, unitPoint0) > PointHelper.Distance(lineTool0.LineParam.StartPoint, unitPoint1)) ? unitPoint1 : unitPoint0;
                }
                UnitPoint result2 = bool0
                    ? (PointHelper.Distance(lineTool0.LineParam.EndPoint, unitPoint0) > PointHelper.Distance(lineTool0.LineParam.EndPoint, unitPoint1)) ? unitPoint1 : unitPoint0
                    : (PointHelper.Distance(lineTool0.LineParam.StartPoint, unitPoint0) > PointHelper.Distance(lineTool0.LineParam.StartPoint, unitPoint1)) ? unitPoint1 : unitPoint0;
                return result2;
            }
            UnitPoint result3 = bool0
                ? (PointHelper.Distance(lineTool0.LineParam.EndPoint, unitPoint0) > PointHelper.Distance(lineTool0.LineParam.EndPoint, unitPoint1)) ? unitPoint1 : unitPoint0
                : (PointHelper.Distance(lineTool0.LineParam.StartPoint, unitPoint0) > PointHelper.Distance(lineTool0.LineParam.StartPoint, unitPoint1)) ? unitPoint1 : unitPoint0;
            return result3;
        }

        private static void ResolveLoops(ref List<IDrawObject> list0)
        {
            List<IDrawObject> list = [];
            ArgumentNullException.ThrowIfNull(list0);
            foreach (IDrawObject item in list0)
            {
                if (item is { ObjectType: CommonEnums.EShape.Curve, ShapeParam: CurveParameter curveParameter })
                {
                    double num = Math.Abs(curveParameter.SweepAngle % 360.0);
                    if (num is 0.0 or > 359.5)
                    {
                        continue;
                    }
                }
                list.Add(item);
            }
            list0 = list;
            bool flag = false;
            UnitPoint unitPoint_ = UnitPoint.Empty;
            UnitPoint unitPoint_2 = UnitPoint.Empty;
            for (int i = 0; i < list0.Count - 1; i++)
            {
                IDrawObject first = list0[i];
                for (int j = i + 1; j < list0.Count; j++)
                {
                    flag = false;
                    IDrawObject second = list0[j];
                    HitUtil.ResolveIntersectionStatus resolveIntersectionStatus =
                        HitUtil.GetContourIntersection(first, second, ref unitPoint_, ref unitPoint_2);
                    if (resolveIntersectionStatus != HitUtil.ResolveIntersectionStatus.NonIntersecting && MoveEndsToNearestPoints(list0, unitPoint_, unitPoint_2))
                    {
                        return;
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
                            if (IsInnerPathShorter(list0, i, j))
                            {
                                SetContourEndpoint(first, unitPoint_, atStart: false);
                                SetContourEndpoint(second, unitPoint_, atStart: true);
                                for (int k = i + 1; k < j; k++)
                                {
                                    list0.RemoveAt(i + 1);
                                }
                            }
                            else
                            {
                                SetContourEndpoint(first, unitPoint_, atStart: true);
                                SetContourEndpoint(second, unitPoint_, atStart: false);
                                if (i == 0 && j == list0.Count - 1)
                                {
                                    break;
                                }
                                KeepShapesBetween(list0, i, j);
                            }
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

        private static IDrawObject OrientExistingBevelSegment(IDrawObject bevelSegment, IDrawObject sideSegment,
            List<IDrawObject> referenceSegments, int index)
        {
            if (bevelSegment is ArcTool { ObjectType: CommonEnums.EShape.Arc } arc)
            {
                CurveTool bevelCurve = ArcHelper.ConvertArcToCurve(arc);
                if (sideSegment is CurveTool { ObjectType: CommonEnums.EShape.Curve } sideCurve &&
                    bevelCurve.CurveParam.Direction != sideCurve.CurveParam.Direction)
                {
                    bevelCurve.CurveParam.ChangeParameterOrder();
                }
                return bevelCurve;
            }

            if (bevelSegment is LineTool { ObjectType: CommonEnums.EShape.Line } bevelLine)
            {
                LineParameter? sideLine = null;
                if (sideSegment is LineTool { ObjectType: CommonEnums.EShape.Line } line)
                {
                    sideLine = line.LineParam;
                }
                else if (sideSegment is CurveTool { ObjectType: CommonEnums.EShape.Curve } sideCurve)
                {
                    sideLine = new LineParameter(sideCurve.CurveParam.StartPoint, sideCurve.CurveParam.EndPoint);
                    if (referenceSegments[index] is CurveTool reference)
                    {
                        LineTool replacement = LineTool.GetLine(new LineParameter(reference.CurveParam.StartPoint, reference.CurveParam.EndPoint));
                        AssignExistingObjectId(reference, replacement);
                        referenceSegments[index] = replacement;
                    }
                }
                if (sideLine != null && !bevelLine.LineParam.Angle.Round().Equals(sideLine.Angle.Round()))
                {
                    bevelLine.LineParam.ChangeParameterOrder();
                }
            }

            return bevelSegment;
        }

        internal static void SetContourEndpoint(IDrawObject shape, UnitPoint point, bool atStart)
        {
            switch (shape)
            {
                case LineTool { ObjectType: CommonEnums.EShape.Line } line:
                    if (atStart)
                    {
                        line.LineParam.StartPoint = point;
                    }
                    else
                    {
                        line.LineParam.EndPoint = point;
                    }
                    break;
                case CurveTool { ObjectType: CommonEnums.EShape.Curve } curve:
                    if (atStart)
                    {
                        curve.CurveParam.StartPoint = point;
                    }
                    else
                    {
                        curve.CurveParam.EndPoint = point;
                    }
                    break;
                default:
                    break;
            }
        }

        private static UnitPoint GetNearerPoint(UnitPoint unitPoint_0, UnitPoint unitPoint_1, UnitPoint unitPoint_2)
        {
            double num = PointHelper.Distance(unitPoint_0, unitPoint_1);
            double num2 = PointHelper.Distance(unitPoint_0, unitPoint_2);
            return !(num < num2) ? unitPoint_2 : unitPoint_1;
        }

        private static bool MoveEndsToNearestPoints(List<IDrawObject> list_0, UnitPoint unitPoint_0, UnitPoint unitPoint_1)
        {
            if (list_0.Count != 2)
            {
                return false;
            }
            if (unitPoint_0.IsEmpty && unitPoint_1.IsEmpty)
            {
                return true;
            }
            if (unitPoint_0.EqualsInPrecision4(unitPoint_1))
            {
                return false;
            }
            if (!unitPoint_0.IsNaN && !unitPoint_1.IsNaN)
            {
                IDrawObject drawObject = list_0[0];
                IDrawObject drawObject2 = list_0[1];
                switch (drawObject)
                {
                    case CurveTool curve when curve.ObjectType == CommonEnums.EShape.Curve:
                        {
                            CurveTool curveTool = curve;
                            curveTool.CurveParam.StartPoint = GetNearerPoint(curveTool.CurveParam.StartPoint, unitPoint_0, unitPoint_1);
                            curveTool.CurveParam.EndPoint = GetNearerPoint(curveTool.CurveParam.EndPoint, unitPoint_0, unitPoint_1);
                            break;
                        }
                    case { ObjectType: CommonEnums.EShape.Line }:
                        {
                            if (drawObject is not LineTool lineTool)
                            {
                                return false;
                            }
                            lineTool.LineParam.StartPoint = GetNearerPoint(lineTool.LineParam.StartPoint, unitPoint_0, unitPoint_1);
                            lineTool.LineParam.EndPoint = GetNearerPoint(lineTool.LineParam.StartPoint, unitPoint_0, unitPoint_1);
                            break;
                        }
                    default:
                        break;
                }
                switch (drawObject2)
                {
                    case CurveTool curve2 when curve2.ObjectType == CommonEnums.EShape.Curve:
                        {
                            CurveTool curveTool2 = curve2;
                            curveTool2.CurveParam.StartPoint = GetNearerPoint(curveTool2.CurveParam.StartPoint, unitPoint_0, unitPoint_1);
                            curveTool2.CurveParam.EndPoint = GetNearerPoint(curveTool2.CurveParam.EndPoint, unitPoint_0, unitPoint_1);
                            break;
                        }
                    case { ObjectType: CommonEnums.EShape.Line }:
                        {
                            if (drawObject2 is not LineTool lineTool2)
                            {
                                return false;
                            }
                            lineTool2.LineParam.StartPoint = GetNearerPoint(lineTool2.LineParam.StartPoint, unitPoint_0, unitPoint_1);
                            lineTool2.LineParam.EndPoint = GetNearerPoint(lineTool2.LineParam.EndPoint, unitPoint_0, unitPoint_1);
                            break;
                        }
                    default:
                        break;
                }
                return true;
            }
            return false;
        }

        internal static void KeepShapesBetween(List<IDrawObject> list_0, int int_0, int int_1)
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

        internal static bool IsInnerPathShorter(List<IDrawObject> list_0, int int_0, int int_1)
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
                    case CurveTool curve when curve.ObjectType == CommonEnums.EShape.Curve:
                        {
                            CurveTool curveTool = curve;
                            num += Math.Abs(Math.PI * 2.0 * curveTool.CurveParam.Radius * curveTool.CurveParam.SweepAngle / 360.0);
                            break;
                        }
                    case { ObjectType: CommonEnums.EShape.Line }:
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
                    case CurveTool curve2 when curve2.ObjectType == CommonEnums.EShape.Curve:
                        {
                            CurveTool curveTool2 = curve2;
                            num2 += Math.Abs(Math.PI * 2.0 * curveTool2.CurveParam.Radius * curveTool2.CurveParam.SweepAngle / 360.0);
                            break;
                        }
                    case { ObjectType: CommonEnums.EShape.Line }:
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
                        case CurveTool curve3 when curve3.ObjectType == CommonEnums.EShape.Curve:
                            {
                                CurveTool curveTool3 = curve3;
                                num2 += Math.Abs(Math.PI * 2.0 * curveTool3.CurveParam.Radius * curveTool3.CurveParam.SweepAngle / 360.0);
                                break;
                            }
                        case { ObjectType: CommonEnums.EShape.Line }:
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
            return num.LessOrEqualsInPrecision4(num2);
        }

        public static CloseShapeTool? OffsetCloseShapeQuick(CloseShapeTool closeShapeTool0, OffsetShape offsetShape0)
        {
            ArgumentNullException.ThrowIfNull(closeShapeTool0);
            ArgumentNullException.ThrowIfNull(offsetShape0);
            if (closeShapeTool0.CloseShapeParam.DrawingObjects.Count == 1 && closeShapeTool0.CloseShapeParam.DrawingObjects[0].IsCloseShape && closeShapeTool0.CloseShapeParam.DrawingObjects[0].ObjectType != CommonEnums.EShape.Rectangle)
            {
                IDrawObject? drawObject = closeShapeTool0.CloseShapeParam.DrawingObjects[0].Offset(offsetShape0.OffsetBy, offsetShape0.OffsetInside, closeShapeTool0);
                if (drawObject == null)
                {
                    return null;
                }
                closeShapeTool0.CloseShapeParam.DrawingObjects[0] = drawObject;
                return closeShapeTool0;
            }
            List<IDrawObject>? list = OffsetContourResolvingLoops(offsetShape0, closeShapeTool0);
            if (list.IsNullOrEmpty())
            {
                return null;
            }
            closeShapeTool0.CloseShapeParam.DrawingObjects = list;
            return closeShapeTool0;
        }

        public static void OffsetCloseShape(ref CloseShapeTool? closeShapeTool0, OffsetShape offsetShape0)
        {
            ArgumentNullException.ThrowIfNull(closeShapeTool0);
            ArgumentNullException.ThrowIfNull(offsetShape0);
            double offsetBy = offsetShape0.OffsetBy;
            bool offsetInside = offsetShape0.OffsetInside;
            if (closeShapeTool0.CloseShapeParam.DrawingObjects.Count == 1 && closeShapeTool0.CloseShapeParam.DrawingObjects[0].IsCloseShape && closeShapeTool0.CloseShapeParam.DrawingObjects[0].ObjectType != CommonEnums.EShape.Rectangle)
            {
                IDrawObject? drawObject = closeShapeTool0.CloseShapeParam.DrawingObjects[0].Offset(offsetBy, offsetInside, closeShapeTool0);
                if (drawObject == null)
                {
                    closeShapeTool0 = null;
                }
                else
                {
                    closeShapeTool0.CloseShapeParam.DrawingObjects[0] = drawObject;
                }
            }
            else
            {
                List<IDrawObject>? list = Offset(offsetShape0, closeShapeTool0);
                if (list == null)
                {
                    closeShapeTool0 = null;
                }
                else
                {
                    closeShapeTool0.CloseShapeParam.DrawingObjects = list;
                }
            }
        }

        public static IReadOnlyList<int> GetIndicesRectangleLineCurveIntersectionOnly(SteelsFab.CadCam.Shared.Graphics.Geometry.RectangleF rectangleF0, IReadOnlyList<IDrawObject> list0, bool bool0 = false)
        {
            ArgumentNullException.ThrowIfNull(list0);
            List<int> intersections = [];
            for (int index = 0; index < list0.Count; index++)
            {
                bool intersects = list0[index].ShapeParam switch
                {
                    LineParameter line => RectangleLineIntersectionOnly(rectangleF0, line),
                    CurveParameter curve => RectangleCurveIntersectionOnly(rectangleF0, curve),
                    _ => false
                };
                if (!intersects)
                {
                    continue;
                }

                intersections.Add(index);
                if (bool0)
                {
                    break;
                }
            }
            return intersections;
        }

        private static bool RectangleCurveIntersectionOnly(SteelsFab.CadCam.Shared.Graphics.Geometry.RectangleF rectanglePara, CurveParameter curve)
        {
            LineParameter line = new(new UnitPoint(rectanglePara.Left, rectanglePara.Top), new UnitPoint(rectanglePara.Left, rectanglePara.Bottom));
            UnitPoint iP = UnitPoint.Empty;
            UnitPoint iP2 = UnitPoint.Empty;
            UnitPoint ciP = UnitPoint.Empty;
            UnitPoint ciP2 = UnitPoint.Empty;
            if (ShapeIntersectionHelper.CurveLineIntersection(curve, line, CommonConstants.IntersectionTestTolerance, ref iP, ref iP2, ref ciP, ref ciP2) > 0)
            {
                return true;
            }
            line = new LineParameter(new UnitPoint(rectanglePara.Right, rectanglePara.Top), new UnitPoint(rectanglePara.Right, rectanglePara.Bottom));
            if (ShapeIntersectionHelper.CurveLineIntersection(curve, line, CommonConstants.IntersectionTestTolerance, ref iP, ref iP2, ref ciP, ref ciP2) > 0)
            {
                return true;
            }
            line = new LineParameter(new UnitPoint(rectanglePara.Left, rectanglePara.Top), new UnitPoint(rectanglePara.Right, rectanglePara.Top));
            if (ShapeIntersectionHelper.CurveLineIntersection(curve, line, CommonConstants.IntersectionTestTolerance, ref iP, ref iP2, ref ciP, ref ciP2) > 0)
            {
                return true;
            }
            line = new LineParameter(new UnitPoint(rectanglePara.Left, rectanglePara.Bottom), new UnitPoint(rectanglePara.Right, rectanglePara.Bottom));
            return ShapeIntersectionHelper.CurveLineIntersection(curve, line, CommonConstants.IntersectionTestTolerance, ref iP, ref iP2, ref ciP, ref ciP2) > 0;
        }

        public static bool RectangleLineIntersectionOnly(SteelsFab.CadCam.Shared.Graphics.Geometry.RectangleF rectangle, LineParameter line)
        {
            ArgumentNullException.ThrowIfNull(line);
            return RectangleLineIntersectionOnly(rectangle.Left, rectangle.Top, rectangle.Right, rectangle.Bottom, line.StartPoint.XWhole, line.StartPoint.YWhole, line.EndPoint.XWhole, line.EndPoint.YWhole);
        }

        public static bool RectangleLineIntersectionOnly(double double1, double double2, double double3, double double4, double double5, double double6, double double7, double double8)
        {
            double num = double5;
            double num2 = double7;
            if (double5 > double7)
            {
                num = double7;
                num2 = double5;
            }
            if (num2 > double3)
            {
                num2 = double3;
            }
            if (num < double1)
            {
                num = double1;
            }
            if (num > num2)
            {
                return false;
            }
            double num3 = double6;
            double num4 = double8;
            double num5 = double7 - double5;
            if (Math.Abs(num5) > 1E-07)
            {
                double num6 = (double8 - double6) / num5;
                double num7 = double6 - (num6 * double5);
                num3 = (num6 * num) + num7;
                num4 = (num6 * num2) + num7;
            }
            if (num3 > num4)
            {
                (num3, num4) = (num4, num3);
            }
            if (num4 > double4)
            {
                num4 = double4;
            }
            if (num3 < double2)
            {
                num3 = double2;
            }
            return num3.EqualsInPrecision4(num4);
        }

        private static List<IDrawObject>? OffsetContourResolvingLoops(OffsetShape offsetShape_0, CloseShapeTool closeShapeTool_0)
        {
            List<IDrawObject> drawingObjects = closeShapeTool_0.CloseShapeParam.DrawingObjects;
            bool flag = drawingObjects.Any(idrawObject_0 => idrawObject_0.OperationMode.Mode == CommonEnums.EOperationMode.Loop);
            offsetShape_0.CanResolveLoop = true;
            if (flag)
            {
                return OffsetContourKeepingLoops(offsetShape_0, closeShapeTool_0);
            }
            List<IDrawObject> list_ = SplitIntoOpenSegments(drawingObjects);
            List<CloseShapeTool>? closeShapes = new ContourChainBuilder().GetCloseShapes(list_);
            if (closeShapes.IsNullOrEmpty())
            {
                return null;
            }
            list_ = closeShapes.First().CloseShapeParam.DrawingObjects;
            ArrangeShapesInStartEndFormat(ref list_);
            CommonEnums.EArc3PDirection eArc3PDirection = GetDirection(list_);
            if (offsetShape_0.OffsetInside)
            {
                if (eArc3PDirection == CommonEnums.EArc3PDirection.kCW)
                {
                    eArc3PDirection = CommonEnums.EArc3PDirection.kCCW;
                    ReverseShapes(ref list_);
                }
            }
            else if (eArc3PDirection == CommonEnums.EArc3PDirection.kCCW)
            {
                eArc3PDirection = CommonEnums.EArc3PDirection.kCW;
                ReverseShapes(ref list_);
            }
            list_ = RotateToStartOutsideIntersections(list_);
            List<IDrawObject> list = [];
            foreach (IDrawObject item in list_)
            {
                list.Add(item.Clone());
            }
            closeShapeTool_0 = CloseShapeTool.CreateCloseShapeFromShapes(bool0: false, list)
                ?? throw new InvalidOperationException("The offset contour must contain drawing objects.");
            for (int num = 0; num < list_.Count; num++)
            {
                switch (list_[num].ObjectType)
                {
                    case CommonEnums.EShape.Curve:
                        {
                            CurveParameter curveParameter_ = list_[num].ShapeParam as CurveParameter
                                ?? throw new InvalidOperationException("A curve object must have a curve parameter.");
                            curveParameter_ = OffsetHelper.OffsetCurve(curveParameter_, offsetShape_0.OffsetBy, offsetShape_0.OffsetInside, eArc3PDirection);
                            if (curveParameter_.Radius > 0.0)
                            {
                                list_[num].ShapeParam = curveParameter_;
                                break;
                            }
                            LineTool lineTool = (LineTool)(list_[num] = ArcHelper.GetTangentLineAtBisectorAngle((CurveTool)list[num]));
                            list[num] = lineTool.Clone();
                            num--;
                            break;
                        }
                    case CommonEnums.EShape.Line:
                        list_[num].ShapeParam = OffsetHelper.OffsetLine((LineParameter)list_[num].ShapeParam, offsetShape_0.OffsetBy, offsetShape_0.OffsetInside, closeShapeTool_0);
                        break;
                    case CommonEnums.EShape.Circle or CommonEnums.EShape.Arc or CommonEnums.EShape.Rectangle or
                        CommonEnums.EShape.Ellipse or CommonEnums.EShape.PolyLine or CommonEnums.EShape.Polygon or
                        CommonEnums.EShape.Text or CommonEnums.EShape.ClosedShape or
                        CommonEnums.EShape.LeadInLeadOut or CommonEnums.EShape.CAMShape or
                        CommonEnums.EShape.CuttingTool or CommonEnums.EShape.Arc2 or CommonEnums.EShape.Arc3 or
                        CommonEnums.EShape.BezierCurve or CommonEnums.EShape.PolyBezierCurve or
                        CommonEnums.EShape.Remnant or CommonEnums.EShape.Dimension or CommonEnums.EShape.Insert or
                        CommonEnums.EShape.Spline or CommonEnums.EShape.MText or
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
                        break;
                }
            }
            if (list_.Count < 2)
            {
                return null;
            }
            if (list_.Count == 2 && list_[0].ObjectType == CommonEnums.EShape.Line && list_[1].ObjectType == CommonEnums.EShape.Line)
            {
                return null;
            }
            List<IDrawObject>? list_2 = ResolveOffsetCorners(eArc3PDirection, offsetShape_0, list_, list);
            if (list_2.IsNullOrEmpty())
            {
                return null;
            }
            ResolveLoops(ref list_2);
            for (int num2 = 0; num2 < list_2.Count; num2++)
            {
                IDrawObject drawObject = list_2[num2];
                if (drawObject.ObjectType == CommonEnums.EShape.Curve)
                {
                    CurveParameter curveParameter = drawObject.ShapeParam as CurveParameter
                        ?? throw new InvalidOperationException("A curve object must have a curve parameter.");
                    if (curveParameter.Direction == CommonEnums.EArc3PDirection.kCW)
                    {
                        curveParameter.ChangeParameterOrder();
                    }
                    list_2[num2] = ShapeFactory.CreateShape(CommonEnums.EShape.Arc, new ArcParameter(curveParameter.CenterPoint, curveParameter.Radius, curveParameter.StartAngle, curveParameter.EndAngle)
                    {
                        IsGenerated = curveParameter.IsGenerated,
                        IsLastCut = curveParameter.IsLastCut,
                        CutEdgeNotCutEdgeInfo = curveParameter.CutEdgeNotCutEdgeInfo.Clone()
                    });
                }
            }
            return list_2;
        }

        private static List<IDrawObject> SplitIntoOpenSegments(List<IDrawObject> list_0)
        {
            List<IDrawObject> list = [];
            for (int i = 0; i < list_0.Count; i++)
            {
                IDrawObject drawObject = list_0[i];
                switch (drawObject.ObjectType)
                {
                    case CommonEnums.EShape.Line or CommonEnums.EShape.Circle or CommonEnums.EShape.Polygon or
                        CommonEnums.EShape.Text or CommonEnums.EShape.ClosedShape or
                        CommonEnums.EShape.LeadInLeadOut or CommonEnums.EShape.CAMShape or
                        CommonEnums.EShape.CuttingTool or CommonEnums.EShape.Arc2 or CommonEnums.EShape.Arc3 or
                        CommonEnums.EShape.BezierCurve or CommonEnums.EShape.PolyBezierCurve or
                        CommonEnums.EShape.Remnant or CommonEnums.EShape.Curve or CommonEnums.EShape.Dimension or
                        CommonEnums.EShape.Insert or CommonEnums.EShape.MText or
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
                        list.Add(drawObject);
                        break;
                    case CommonEnums.EShape.Spline:
                        {
                            UnitPoint[] polylinePoints = drawObject.GetPolylinePoints(isAllPoints: true);
                            UnitPoint unitPoint = polylinePoints[0];
                            UnitPoint unitPoint2 = polylinePoints[^1];
                            if (unitPoint == unitPoint2)
                            {
                                List<UnitPoint> list3 = [.. polylinePoints.Take(polylinePoints.Length - 1).Distinct()];
                                list3.Add(unitPoint);
                                polylinePoints = [.. list3];
                            }
                            else
                            {
                                polylinePoints = [.. polylinePoints.Distinct()];
                            }
                            polylinePoints = [.. DouglasPeucker.DouglasPeuckerReduction([.. polylinePoints], 0.001)];
                            list.AddRange(SplineTool.GetLines(polylinePoints));
                            break;
                        }
                    case CommonEnums.EShape.Arc:
                        {
                            ArcParameter arcParameter = drawObject.ShapeParam as ArcParameter
                                ?? throw new InvalidOperationException("An arc object must have an arc parameter.");
                            if (!(ArcHelper.GetArcLenght(arcParameter) < 0.01))
                            {
                                IDrawObject drawObject2 = ShapeFactory.CreateShape(CommonEnums.EShape.Curve, new CurveParameter(arcParameter.CenterPoint, arcParameter.Radius, arcParameter.StartPoint, arcParameter.EndPoint, arcParameter.Direction));
                                drawObject2.OperationMode = new OperationInfo(drawObject.OperationMode.Mode);
                                list.Add(drawObject2);
                            }
                            break;
                        }
                    case CommonEnums.EShape.Rectangle:
                    case CommonEnums.EShape.Ellipse:
                    case CommonEnums.EShape.PolyLine:
                        {
                            UnitPoint[] polylinePoints = drawObject.GetPolylinePoints(isAllPoints: true);
                            UnitPoint unitPoint = polylinePoints[0];
                            UnitPoint unitPoint2 = polylinePoints[^1];
                            if (unitPoint == unitPoint2)
                            {
                                List<UnitPoint> list2 = [.. polylinePoints.Take(polylinePoints.Length - 1).Distinct()];
                                list2.Add(unitPoint);
                                polylinePoints = [.. list2];
                            }
                            else
                            {
                                polylinePoints = [.. polylinePoints.Distinct()];
                            }
                            list.AddRange(PolyLineTool.GetLines(polylinePoints));
                            break;
                        }
                }
            }
            return list;
        }

        private static List<IDrawObject> RotateToStartOutsideIntersections(List<IDrawObject> list_0)
        {
            SteelsFab.CadCam.Shared.Graphics.Geometry.RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(list_0);
            IReadOnlyList<int> indicesRectangleLineCurveIntersectionOnly = GetIndicesRectangleLineCurveIntersectionOnly(boundingRectangle, list_0, bool0: true);
            if (indicesRectangleLineCurveIntersectionOnly.IsNullOrEmpty())
            {
                return list_0;
            }
            int num = indicesRectangleLineCurveIntersectionOnly[0];
            if (num == 0)
            {
                return list_0;
            }
            List<IDrawObject> list = [];
            for (int i = 0; i < num; i++)
            {
                list.Add(list_0[0]);
                list_0.RemoveAt(0);
            }
            list_0.AddRange(list);
            return list_0;
        }

        private static List<IDrawObject>? ResolveOffsetCorners(CommonEnums.EArc3PDirection eArc3PDirection_0, OffsetShape offsetShape_0, List<IDrawObject> list_0, List<IDrawObject> list_1)
        {
            IDrawObject? drawObject = null;
            List<IDrawObject> list = [];
            List<IDrawObject>? list2 = null;
            int num = 0;
            while (true)
            {
                if (num < list_0.Count)
                {
                    int num2 = (num + 1) % list_0.Count;
                    IDrawObject drawObject2 = list_0[num];
                    IDrawObject drawObject3 = list_0[num2];
                    if (drawObject2.ObjectType == CommonEnums.EShape.Line && drawObject3.ObjectType == CommonEnums.EShape.Line)
                    {
                        LineTool lineTool_ = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, drawObject2.ShapeParam);
                        LineTool lineTool_2 = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, drawObject3.ShapeParam);
                        LineParameter lineParameter = (LineParameter)list_1[num].ShapeParam;
                        list2 = MeetLines(lineTool_, lineTool_2, offsetShape_0.OffsetBy, offsetShape_0.OffsetInside, lineParameter.EndPoint, eArc3PDirection_0);
                    }
                    else if (drawObject2.ObjectType == CommonEnums.EShape.Line && drawObject3.ObjectType == CommonEnums.EShape.Curve)
                    {
                        LineTool lineTool_3 = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, drawObject2.ShapeParam);
                        CurveTool curveTool_ = (CurveTool)ShapeFactory.CreateShape(CommonEnums.EShape.Curve, drawObject3.ShapeParam);
                        LineParameter lineParameter2 = (LineParameter)list_1[num].ShapeParam;
                        list2 = MeetLineCurve(lineTool_3, curveTool_, offsetShape_0.OffsetBy, offsetShape_0.OffsetInside, lineParameter2.EndPoint, eArc3PDirection_0);
                    }
                    else if (drawObject2.ObjectType == CommonEnums.EShape.Curve && drawObject3.ObjectType == CommonEnums.EShape.Line)
                    {
                        CurveTool curveTool_2 = (CurveTool)ShapeFactory.CreateShape(CommonEnums.EShape.Curve, drawObject2.ShapeParam);
                        LineTool lineTool_4 = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, drawObject3.ShapeParam);
                        CurveParameter curveParameter = (CurveParameter)list_1[num].ShapeParam;
                        list2 = MeetCurveLine(drawObject as CurveTool ?? curveTool_2, lineTool_4, offsetShape_0.OffsetBy, offsetShape_0.OffsetInside, curveParameter.EndPoint, eArc3PDirection_0);
                    }
                    else if (drawObject2.ObjectType == CommonEnums.EShape.Curve && drawObject3.ObjectType == CommonEnums.EShape.Curve)
                    {
                        CurveTool curveTool_3 = (CurveTool)ShapeFactory.CreateShape(CommonEnums.EShape.Curve, drawObject2.ShapeParam);
                        CurveTool curveTool_4 = (CurveTool)ShapeFactory.CreateShape(CommonEnums.EShape.Curve, drawObject3.ShapeParam);
                        CurveParameter curveParameter2 = (CurveParameter)list_1[num].ShapeParam;
                        list2 = MeetCurveCurve(curveTool_3, curveTool_4, offsetShape_0.OffsetBy, offsetShape_0.OffsetInside, curveParameter2.EndPoint, eArc3PDirection_0);
                    }
                    else if (drawObject2.ObjectType == CommonEnums.EShape.Circle && drawObject3.ObjectType == CommonEnums.EShape.Circle)
                    {
                        list2 ??= [];
                        list2.Add(drawObject2);
                        list2.Add(drawObject3);
                    }
                    if (list2.IsNullOrEmpty())
                    {
                        break;
                    }
                    if (num > 0)
                    {
                        IDrawObject previousDrawObject = drawObject
                            ?? throw new InvalidOperationException("The previous offset segment must exist.");
                        UnitPoint[] array = list2[0].ShapeParam.Points;
                        if (drawObject2 is { ObjectType: CommonEnums.EShape.Curve, ShapeParam: CurveParameter { Direction: CommonEnums.EArc3PDirection.kCW } })
                        {
                            array =
                            [
                                previousDrawObject.ShapeParam.Points[2],
                                array[1],
                                array[0]
                            ];
                        }
                        else
                        {
                            ref UnitPoint reference = ref array[0];
                            reference = previousDrawObject.ShapeParam.Points[0];
                        }
                        list2[0].ShapeParam.Points = array;
                    }
                    if (list2.Count == 2)
                    {
                        list.Add(list2[0]);
                    }
                    else if (list2.Count > 2)
                    {
                        for (int i = 0; i < list2.Count - 1; i++)
                        {
                            list.Add(list2[i]);
                        }
                    }
                    drawObject = list2.Last();
                    if (num2 == 0)
                    {
                        IDrawObject drawObject4 = list.First();
                        UnitPoint[] array2 = drawObject4.ShapeParam.Points;
                        if (drawObject4 is { ObjectType: CommonEnums.EShape.Curve, ShapeParam: CurveParameter { Direction: CommonEnums.EArc3PDirection.kCW } })
                        {
                            array2 =
                            [
                                drawObject.ShapeParam.Points[2],
                                array2[1],
                                array2[0]
                            ];
                        }
                        else
                        {
                            ref UnitPoint reference2 = ref array2[0];
                            reference2 = drawObject.ShapeParam.Points[0];
                        }
                        drawObject4.ShapeParam.Points = array2;
                    }
                    num++;
                    continue;
                }
                return list;
            }
            return null;
        }

        private static List<IDrawObject>? Offset(OffsetShape offsetShape_0, CloseShapeTool? closeShapeTool_0)
        {
            if (closeShapeTool_0 == null)
            {
                return null;
            }
            List<IDrawObject> drawingObjects = closeShapeTool_0.CloseShapeParam.DrawingObjects;
            if (drawingObjects.Any(idrawObject_0 => idrawObject_0.OperationMode.Mode == CommonEnums.EOperationMode.Loop))
            {
                return OffsetContourKeepingLoops(offsetShape_0, closeShapeTool_0);
            }
            if (drawingObjects.Any(idrawObject_0 => idrawObject_0.OperationMode.Mode == CommonEnums.EOperationMode.Loop))
            {
                List<IDrawObject> list = [];
                for (int num = 0; num < drawingObjects.Count; num++)
                {
                    if (drawingObjects[num].OperationMode.Mode == CommonEnums.EOperationMode.Loop)
                    {
                        IDrawObject drawObject = drawingObjects[num].Clone();
                        OperationInfo operationMode = new(drawObject.OperationMode.Mode);
                        switch (drawObject.ObjectType)
                        {
                            case CommonEnums.EShape.Curve:
                                {
                                    CurveParameter curveParameter = drawObject.ShapeParam as CurveParameter
                                        ?? throw new InvalidOperationException("A curve object must have a curve parameter.");
                                    CurveParameter curveParameter_ = new(curveParameter.CenterPoint, curveParameter.Radius, curveParameter.EndAngle, curveParameter.StartAngle);
                                    drawObject = CurveTool.GetCurve(curveParameter_);
                                    break;
                                }
                            case CommonEnums.EShape.Line:
                                drawObject.ShapeParam.ChangeParameterOrder();
                                break;
                            case CommonEnums.EShape.Arc:
                                {
                                    ArcParameter arcParameter = drawObject.ShapeParam as ArcParameter
                                        ?? throw new InvalidOperationException("An arc object must have an arc parameter.");
                                    CurveParameter curveParameter_ = new(arcParameter.CenterPoint, arcParameter.Radius, arcParameter.EndAngle, arcParameter.StartAngle);
                                    drawObject = CurveTool.GetCurve(curveParameter_);
                                    break;
                                }
                            case CommonEnums.EShape.Circle or CommonEnums.EShape.Rectangle or
                                CommonEnums.EShape.Ellipse or CommonEnums.EShape.PolyLine or
                                CommonEnums.EShape.Polygon or CommonEnums.EShape.Text or
                                CommonEnums.EShape.ClosedShape or CommonEnums.EShape.LeadInLeadOut or
                                CommonEnums.EShape.CAMShape or CommonEnums.EShape.CuttingTool or
                                CommonEnums.EShape.Arc2 or CommonEnums.EShape.Arc3 or
                                CommonEnums.EShape.BezierCurve or CommonEnums.EShape.PolyBezierCurve or
                                CommonEnums.EShape.Remnant or CommonEnums.EShape.Dimension or
                                CommonEnums.EShape.Insert or CommonEnums.EShape.Spline or CommonEnums.EShape.MText or
                                CommonEnums.EShape.RectangleUsingHeightWidth or
                                CommonEnums.EShape.RectangleUsingStartPointEndPoint or
                                CommonEnums.EShape.LineUsingInputDialog or
                                CommonEnums.EShape.CircleUsingInputDialog or
                                CommonEnums.EShape.PolygonUsingInputDialog or
                                CommonEnums.EShape.EllipseUsingInputDialog or CommonEnums.EShape.ErrorTool or
                                CommonEnums.EShape.Point or CommonEnums.EShape.Oval or
                                CommonEnums.EShape.RadiusSlot or CommonEnums.EShape.CommonCutGuide or
                                CommonEnums.EShape.CommonCutLeadGuide or
                                CommonEnums.EShape.CommonCutLeadDirectionGuide or CommonEnums.EShape.JoinTool or
                                CommonEnums.EShape.Square or CommonEnums.EShape.EquilateralTriangle or
                                CommonEnums.EShape.Triangle or CommonEnums.EShape.IrregularShape or
                                CommonEnums.EShape.Image or CommonEnums.EShape.TextMark:
                            default:
                                break;
                        }
                        drawObject.OperationMode = operationMode;
                        list.Add(drawObject);
                    }
                    else
                    {
                        if (list.Count <= 0)
                        {
                            continue;
                        }
                        int num2 = num - 1;
                        int num3 = num2 - list.Count + 1;
                        list.Reverse();
                        foreach (IDrawObject item in list)
                        {
                            drawingObjects[num3] = item;
                            num3++;
                        }
                        list.Clear();
                    }
                }
            }
            List<IDrawObject> list2 = [];
            for (int num4 = 0; num4 < drawingObjects.Count; num4++)
            {
                IDrawObject drawObject2 = drawingObjects[num4];
                switch (drawObject2.ObjectType)
                {
                    case CommonEnums.EShape.Spline:
                        {
                            UnitPoint[] polylinePoints2 = drawObject2.GetPolylinePoints(isAllPoints: true);
                            if (polylinePoints2[0] == polylinePoints2[^1])
                            {
                                List<UnitPoint> list4 = [.. polylinePoints2.Take(polylinePoints2.Length - 1).Distinct()];
                                list4.Add(polylinePoints2[0]);
                                polylinePoints2 = [.. list4];
                            }
                            else
                            {
                                polylinePoints2 = [.. polylinePoints2.Distinct()];
                            }
                            List<UnitPoint> list5 = DouglasPeucker.DouglasPeuckerReduction([.. polylinePoints2], 0.001);
                            polylinePoints2 = [.. list5];
                            list2.AddRange(SplineTool.GetLines(polylinePoints2));
                            break;
                        }
                    case CommonEnums.EShape.Arc:
                        {
                            ArcTool arcTool = (ArcTool)drawObject2;
                            if (arcTool.ArcParam.SweepAngle < 0.001)
                            {
                                break;
                            }
                            drawObject2 = ShapeFactory.CreateShape(CommonEnums.EShape.Curve, new CurveParameter(arcTool.ArcParam.CenterPoint, arcTool.ArcParam.Radius, arcTool.ArcParam.StartPoint, arcTool.ArcParam.EndPoint, arcTool.ArcParam.Direction));
                            goto default;
                        }
                    case CommonEnums.EShape.Line or CommonEnums.EShape.Circle or CommonEnums.EShape.Polygon or
                        CommonEnums.EShape.Text or CommonEnums.EShape.ClosedShape or
                        CommonEnums.EShape.LeadInLeadOut or CommonEnums.EShape.CAMShape or
                        CommonEnums.EShape.CuttingTool or CommonEnums.EShape.Arc2 or CommonEnums.EShape.Arc3 or
                        CommonEnums.EShape.BezierCurve or CommonEnums.EShape.PolyBezierCurve or
                        CommonEnums.EShape.Remnant or CommonEnums.EShape.Curve or CommonEnums.EShape.Dimension or
                        CommonEnums.EShape.Insert or CommonEnums.EShape.MText or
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
                        list2.Add(drawObject2);
                        break;
                    case CommonEnums.EShape.Rectangle:
                    case CommonEnums.EShape.Ellipse:
                    case CommonEnums.EShape.PolyLine:
                        {
                            UnitPoint[] polylinePoints = drawObject2.GetPolylinePoints(isAllPoints: true);
                            if (polylinePoints[0] == polylinePoints[^1])
                            {
                                List<UnitPoint> list3 = [.. polylinePoints.Take(polylinePoints.Length - 1).Distinct()];
                                list3.Add(polylinePoints[0]);
                                polylinePoints = [.. list3];
                            }
                            else
                            {
                                polylinePoints = [.. polylinePoints.Distinct()];
                            }
                            list2.AddRange(PolyLineTool.GetLines(polylinePoints));
                            break;
                        }
                }
            }
            List<CloseShapeTool> closedShapes = CloseShapeTool.GetClosedShapes(list2);
            if (closedShapes.Count == 0)
            {
                return null;
            }
            CloseShapeTool closeShapeTool = closedShapes.First();
            list2 = closeShapeTool.CloseShapeParam.DrawingObjects;
            for (int num5 = 0; num5 < list2.Count; num5++)
            {
                IDrawObject drawObject2 = list2[num5];
                if (drawObject2.ObjectType == CommonEnums.EShape.Arc)
                {
                    ArcTool arcTool2 = (ArcTool)drawObject2;
                    if (!(arcTool2.ArcParam.SweepAngle < 0.001))
                    {
                        drawObject2 = ShapeFactory.CreateShape(CommonEnums.EShape.Curve, new CurveParameter(arcTool2.ArcParam.CenterPoint, arcTool2.ArcParam.Radius, arcTool2.ArcParam.StartPoint, arcTool2.ArcParam.EndPoint, arcTool2.ArcParam.Direction));
                        list2[num5] = drawObject2;
                    }
                }
            }
            ArrangeShapesInStartEndFormat(ref list2);
            CommonEnums.EArc3PDirection eArc3PDirection = GetDirection(list2);
            if (offsetShape_0.OffsetInside)
            {
                if (eArc3PDirection == CommonEnums.EArc3PDirection.kCW)
                {
                    eArc3PDirection = CommonEnums.EArc3PDirection.kCCW;
                    ReverseShapes(ref list2);
                }
            }
            else if (eArc3PDirection == CommonEnums.EArc3PDirection.kCCW)
            {
                eArc3PDirection = CommonEnums.EArc3PDirection.kCW;
                ReverseShapes(ref list2);
            }
            SteelsFab.CadCam.Shared.Graphics.Geometry.RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(list2);
            IReadOnlyList<int> indicesRectangleLineCurveIntersectionOnly = GetIndicesRectangleLineCurveIntersectionOnly(boundingRectangle, list2, bool0: true);
            if (indicesRectangleLineCurveIntersectionOnly.Count > 0 && indicesRectangleLineCurveIntersectionOnly[0] != 0)
            {
                int num6 = indicesRectangleLineCurveIntersectionOnly[0];
                List<IDrawObject> list6 = [];
                for (int num7 = 0; num7 < num6; num7++)
                {
                    list6.Add(list2[0].Clone());
                    list2.RemoveAt(0);
                }
                list2.AddRange(list6);
            }
            List<IDrawObject> list7 = [];
            for (int num8 = 0; num8 < list2.Count; num8++)
            {
                list7.Add(list2[num8].Clone());
            }
            closeShapeTool_0 = CloseShapeTool.CreateCloseShapeFromShapes([.. list2]);
            for (int num9 = 0; num9 < list2.Count; num9++)
            {
                switch (list2[num9].ObjectType)
                {
                    case CommonEnums.EShape.Curve:
                        {
                            CurveParameter curveParameter_2 = (CurveParameter)list2[num9].ShapeParam;
                            curveParameter_2 = OffsetHelper.OffsetCurve(curveParameter_2, offsetShape_0.OffsetBy, offsetShape_0.OffsetInside, eArc3PDirection);
                            if (curveParameter_2.Radius > 0.0)
                            {
                                list2[num9].ShapeParam = curveParameter_2;
                                break;
                            }
                            LineTool lineTool = (LineTool)(list2[num9] = ArcHelper.GetTangentLineAtBisectorAngle((CurveTool)list7[num9]));
                            list7[num9] = lineTool.Clone();
                            num9--;
                            break;
                        }
                    case CommonEnums.EShape.Line:
                        if (closeShapeTool_0 == null)
                        {
                            return null;
                        }
                        list2[num9].ShapeParam = OffsetHelper.OffsetLine((LineParameter)list2[num9].ShapeParam, offsetShape_0.OffsetBy, offsetShape_0.OffsetInside, closeShapeTool_0);
                        break;
                    case CommonEnums.EShape.Circle or CommonEnums.EShape.Arc or CommonEnums.EShape.Rectangle or
                        CommonEnums.EShape.Ellipse or CommonEnums.EShape.PolyLine or CommonEnums.EShape.Polygon or
                        CommonEnums.EShape.Text or CommonEnums.EShape.ClosedShape or
                        CommonEnums.EShape.LeadInLeadOut or CommonEnums.EShape.CAMShape or
                        CommonEnums.EShape.CuttingTool or CommonEnums.EShape.Arc2 or CommonEnums.EShape.Arc3 or
                        CommonEnums.EShape.BezierCurve or CommonEnums.EShape.PolyBezierCurve or
                        CommonEnums.EShape.Remnant or CommonEnums.EShape.Dimension or CommonEnums.EShape.Insert or
                        CommonEnums.EShape.Spline or CommonEnums.EShape.MText or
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
                        break;
                }
            }
            if (list2.Count < 2)
            {
                return null;
            }
            if (list2.Count == 2)
            {
                IDrawObject drawObject3 = list2[0];
                IDrawObject drawObject4 = list2[1];
                if (drawObject3.ObjectType == CommonEnums.EShape.Line && drawObject4.ObjectType == CommonEnums.EShape.Line)
                {
                    return null;
                }
            }
            IDrawObject? drawObject5 = null;
            List<IDrawObject> list_ = [];
            List<IDrawObject>? list8 = null;
            int num10 = 0;
            while (true)
            {
                if (num10 < list2.Count)
                {
                    int num11 = (num10 + 1) % list2.Count;
                    IDrawObject drawObject6 = list2[num10];
                    IDrawObject drawObject7 = list2[num11];
                    if (drawObject6.ObjectType == CommonEnums.EShape.Line && drawObject7.ObjectType == CommonEnums.EShape.Line)
                    {
                        LineTool lineTool_ = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, drawObject6.ShapeParam);
                        LineTool lineTool_2 = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, drawObject7.ShapeParam);
                        LineParameter lineParameter = (LineParameter)list7[num10].ShapeParam;
                        list8 = MeetLines(lineTool_, lineTool_2, offsetShape_0.OffsetBy, offsetShape_0.OffsetInside, lineParameter.EndPoint, eArc3PDirection);
                    }
                    else if (drawObject6.ObjectType == CommonEnums.EShape.Line && drawObject7.ObjectType == CommonEnums.EShape.Curve)
                    {
                        LineTool lineTool_3 = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, drawObject6.ShapeParam);
                        CurveTool curveTool_ = (CurveTool)ShapeFactory.CreateShape(CommonEnums.EShape.Curve, drawObject7.ShapeParam);
                        LineParameter lineParameter2 = (LineParameter)list7[num10].ShapeParam;
                        list8 = MeetLineCurve(lineTool_3, curveTool_, offsetShape_0.OffsetBy, offsetShape_0.OffsetInside, lineParameter2.EndPoint, eArc3PDirection);
                    }
                    else if (drawObject6.ObjectType == CommonEnums.EShape.Curve && drawObject7.ObjectType == CommonEnums.EShape.Line)
                    {
                        CurveTool curveTool_2 = (CurveTool)ShapeFactory.CreateShape(CommonEnums.EShape.Curve, drawObject6.ShapeParam);
                        LineTool lineTool_4 = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, drawObject7.ShapeParam);
                        CurveParameter curveParameter2 = (CurveParameter)list7[num10].ShapeParam;
                        list8 = MeetCurveLine(drawObject5 as CurveTool ?? curveTool_2, lineTool_4, offsetShape_0.OffsetBy, offsetShape_0.OffsetInside, curveParameter2.EndPoint, eArc3PDirection);
                    }
                    else if (drawObject6.ObjectType == CommonEnums.EShape.Curve && drawObject7.ObjectType == CommonEnums.EShape.Curve)
                    {
                        CurveTool curveTool_3 = (CurveTool)ShapeFactory.CreateShape(CommonEnums.EShape.Curve, drawObject6.ShapeParam);
                        CurveTool curveTool_4 = (CurveTool)ShapeFactory.CreateShape(CommonEnums.EShape.Curve, drawObject7.ShapeParam);
                        CurveParameter curveParameter3 = (CurveParameter)list7[num10].ShapeParam;
                        list8 = MeetCurveCurve(curveTool_3, curveTool_4, offsetShape_0.OffsetBy, offsetShape_0.OffsetInside, curveParameter3.EndPoint, eArc3PDirection);
                    }
                    else if (drawObject6.ObjectType == CommonEnums.EShape.Circle && drawObject7.ObjectType == CommonEnums.EShape.Circle)
                    {
                        list8 ??= [];
                        list8.Add(drawObject6);
                        list8.Add(drawObject7);
                    }
                    if (list8 == null || list8.Count <= 0)
                    {
                        break;
                    }
                    if (num10 > 0)
                    {
                        IDrawObject previousDrawObject = drawObject5
                            ?? throw new InvalidOperationException("The previous offset segment must exist.");
                        UnitPoint[] array = list8[0].ShapeParam.Points;
                        if (drawObject6.ObjectType == CommonEnums.EShape.Curve && ((CurveParameter)drawObject6.ShapeParam).Direction == CommonEnums.EArc3PDirection.kCW)
                        {
                            array =
                            [
                                previousDrawObject.ShapeParam.Points[2],
                                array[1],
                                array[0]
                            ];
                        }
                        else
                        {
                            ref UnitPoint reference = ref array[0];
                            reference = previousDrawObject.ShapeParam.Points[0];
                        }
                        list8[0].ShapeParam.Points = array;
                    }
                    if (list8.Count == 2)
                    {
                        list_.Add(list8[0]);
                    }
                    else if (list8.Count > 2)
                    {
                        for (int num12 = 0; num12 < list8.Count - 1; num12++)
                        {
                            list_.Add(list8[num12]);
                        }
                    }
                    drawObject5 = list8.Last();
                    if (num11 == 0)
                    {
                        IDrawObject drawObject8 = list_.First();
                        UnitPoint[] array2 = drawObject8.ShapeParam.Points;
                        if (drawObject8.ObjectType == CommonEnums.EShape.Curve && ((CurveParameter)drawObject8.ShapeParam).Direction == CommonEnums.EArc3PDirection.kCW)
                        {
                            array2 =
                            [
                                drawObject5.ShapeParam.Points[2],
                                array2[1],
                                array2[0]
                            ];
                        }
                        else
                        {
                            ref UnitPoint reference2 = ref array2[0];
                            reference2 = drawObject5.ShapeParam.Points[0];
                        }
                        drawObject8.ShapeParam.Points = array2;
                    }
                    num10++;
                    continue;
                }
                if (offsetShape_0.CanResolveLoop)
                {
                    ResolveLoops(ref list_);
                }
                for (int num13 = 0; num13 < list_.Count; num13++)
                {
                    IDrawObject drawObject9 = list_[num13];
                    if (drawObject9.ObjectType == CommonEnums.EShape.Curve)
                    {
                        CurveParameter curveParameter4 = (CurveParameter)drawObject9.ShapeParam;
                        if (curveParameter4.Direction == CommonEnums.EArc3PDirection.kCW)
                        {
                            curveParameter4.ChangeParameterOrder();
                        }
                        IDrawObject drawObject10 = ShapeFactory.CreateShape(CommonEnums.EShape.Arc, new ArcParameter(curveParameter4.CenterPoint, curveParameter4.Radius, curveParameter4.StartAngle, curveParameter4.EndAngle)
                        {
                            IsGenerated = curveParameter4.IsGenerated,
                            IsConvertedToNormal = curveParameter4.IsConvertedToNormal,
                            IsLastCut = curveParameter4.IsLastCut,
                            CutEdgeNotCutEdgeInfo = curveParameter4.CutEdgeNotCutEdgeInfo.Clone()
                        });
                        drawObject10.OperationMode = new OperationInfo(drawObject9.OperationMode.Mode);
                        list_[num13] = drawObject10;
                    }
                }
                return list_;
            }
            return null;
        }

        private static List<IDrawObject>? OffsetContourKeepingLoops(OffsetShape offsetShape_0, CloseShapeTool closeShapeTool_0)
        {
            List<IDrawObject> list_0 = closeShapeTool_0.CloseShapeParam.DrawingObjects;
            List<List<IDrawObject>> list = [];
            if (list_0.Any(idrawObject_0 => idrawObject_0.OperationMode.Mode == CommonEnums.EOperationMode.Loop))
            {
                List<IDrawObject> list2 = [];
                for (int num = 0; num < list_0.Count; num++)
                {
                    if (list_0[num].OperationMode.Mode == CommonEnums.EOperationMode.Loop)
                    {
                        IDrawObject drawObject = list_0[num].Clone();
                        OperationInfo operationMode = new(drawObject.OperationMode.Mode);
                        switch (drawObject.ObjectType)
                        {
                            case CommonEnums.EShape.Line:
                                drawObject.ShapeParam.ChangeParameterOrder();
                                break;
                            case CommonEnums.EShape.Arc:
                                {
                                    ArcParameter arcParameter = drawObject.ShapeParam as ArcParameter
                                        ?? throw new InvalidOperationException("An arc object must have an arc parameter.");
                                    CurveParameter curveParameter_ = new(arcParameter.CenterPoint, arcParameter.Radius, arcParameter.EndAngle, arcParameter.StartAngle);
                                    drawObject = CurveTool.GetCurve(curveParameter_);
                                    break;
                                }
                            case CommonEnums.EShape.Circle or CommonEnums.EShape.Rectangle or
                                CommonEnums.EShape.Ellipse or CommonEnums.EShape.PolyLine or
                                CommonEnums.EShape.Polygon or CommonEnums.EShape.Text or
                                CommonEnums.EShape.ClosedShape or CommonEnums.EShape.LeadInLeadOut or
                                CommonEnums.EShape.CAMShape or CommonEnums.EShape.CuttingTool or
                                CommonEnums.EShape.Arc2 or CommonEnums.EShape.Arc3 or
                                CommonEnums.EShape.BezierCurve or CommonEnums.EShape.PolyBezierCurve or
                                CommonEnums.EShape.Remnant or CommonEnums.EShape.Curve or
                                CommonEnums.EShape.Dimension or CommonEnums.EShape.Insert or
                                CommonEnums.EShape.Spline or CommonEnums.EShape.MText or
                                CommonEnums.EShape.RectangleUsingHeightWidth or
                                CommonEnums.EShape.RectangleUsingStartPointEndPoint or
                                CommonEnums.EShape.LineUsingInputDialog or
                                CommonEnums.EShape.CircleUsingInputDialog or
                                CommonEnums.EShape.PolygonUsingInputDialog or
                                CommonEnums.EShape.EllipseUsingInputDialog or CommonEnums.EShape.ErrorTool or
                                CommonEnums.EShape.Point or CommonEnums.EShape.Oval or
                                CommonEnums.EShape.RadiusSlot or CommonEnums.EShape.CommonCutGuide or
                                CommonEnums.EShape.CommonCutLeadGuide or
                                CommonEnums.EShape.CommonCutLeadDirectionGuide or CommonEnums.EShape.JoinTool or
                                CommonEnums.EShape.Square or CommonEnums.EShape.EquilateralTriangle or
                                CommonEnums.EShape.Triangle or CommonEnums.EShape.IrregularShape or
                                CommonEnums.EShape.Image or CommonEnums.EShape.TextMark:
                            default:
                                break;
                        }
                        drawObject.OperationMode = operationMode;
                        list2.Add(drawObject);
                        if (num != list_0.Count - 1)
                        {
                            continue;
                        }
                        int num2 = num;
                        int num3 = num2 - list2.Count + 1;
                        list2.Reverse();
                        foreach (IDrawObject item in list2)
                        {
                            list_0[num3] = item;
                            num3++;
                        }
                        if (list2.Count == 3)
                        {
                            list2.ForEach(idrawObject_0 =>
                            {
                                _ = list_0.Remove(idrawObject_0);
                            });
                            list.Add([.. list2]);
                        }
                        else
                        {
                            List<IDrawObject> list3 = [.. list2.Skip(1).Take(3)];
                            list3.ForEach(idrawObject_0 =>
                            {
                                _ = list_0.Remove(idrawObject_0);
                            });
                            list.Add(list3);
                        }
                        list2.Clear();
                    }
                    else
                    {
                        if (list2.Count <= 0)
                        {
                            continue;
                        }
                        int num4 = num - 1;
                        int num5 = num4 - list2.Count + 1;
                        list2.Reverse();
                        foreach (IDrawObject item2 in list2)
                        {
                            list_0[num5] = item2;
                            num5++;
                        }
                        if (list2.Count == 3)
                        {
                            list2.ForEach(idrawObject_0 =>
                            {
                                _ = list_0.Remove(idrawObject_0);
                            });
                            num -= list2.Count + 1;
                            list.Add([.. list2]);
                        }
                        else
                        {
                            List<IDrawObject> list4 = [.. list2.Skip(1).Take(3)];
                            list4.ForEach(idrawObject_0 =>
                            {
                                _ = list_0.Remove(idrawObject_0);
                            });
                            num -= list4.Count + 1;
                            list.Add(list4);
                        }
                        list2.Clear();
                    }
                }
            }
            List<List<IDrawObject>> list5 = [];
            for (int num6 = 0; num6 < list.Count; num6++)
            {
                List<IDrawObject> list6 = list[num6];
                list6.ForEach(idrawObject_0 =>
                {
                    idrawObject_0.OperationMode.Mode = CommonEnums.EOperationMode.Cutting;
                });
                CloseShapeTool closeShapeTool_1 = CloseShapeTool.CreateCloseShapeFromShapes(list6)
                    ?? throw new InvalidOperationException("The offset contour must contain drawing objects.");
                List<IDrawObject>? list7 = Offset(offsetShape_0, closeShapeTool_1);
                if (list7 == null)
                {
                    continue;
                }
                List<IDrawObject> list8 = list7;
                for (int num7 = 0; num7 < list8.Count; num7++)
                {
                    IDrawObject drawObject2 = list8[num7];
                    if (drawObject2.ObjectType == CommonEnums.EShape.Arc)
                    {
                        ArcTool arcTool = (ArcTool)drawObject2;
                        drawObject2 = ShapeFactory.CreateShape(CommonEnums.EShape.Curve, new CurveParameter(arcTool.ArcParam.CenterPoint, arcTool.ArcParam.Radius, arcTool.ArcParam.StartPoint, arcTool.ArcParam.EndPoint, arcTool.ArcParam.Direction));
                    }
                    drawObject2.OperationMode.Mode = CommonEnums.EOperationMode.Loop;
                    list8[num7] = drawObject2;
                }
                list5.Add(list8);
            }
            List<IDrawObject> list9 = [];
            for (int num8 = 0; num8 < list_0.Count; num8++)
            {
                IDrawObject drawObject3 = list_0[num8];
                switch (drawObject3.ObjectType)
                {
                    case CommonEnums.EShape.Spline:
                        {
                            UnitPoint[] polylinePoints2 = drawObject3.GetPolylinePoints(isAllPoints: true);
                            if (polylinePoints2[0] == polylinePoints2[^1])
                            {
                                List<UnitPoint> list11 = [.. polylinePoints2.Take(polylinePoints2.Length - 1).Distinct()];
                                list11.Add(polylinePoints2[0]);
                                polylinePoints2 = [.. list11];
                            }
                            else
                            {
                                polylinePoints2 = [.. polylinePoints2.Distinct()];
                            }
                            List<UnitPoint> list12 = DouglasPeucker.DouglasPeuckerReduction([.. polylinePoints2], 0.001);
                            polylinePoints2 = [.. list12];
                            list9.AddRange(SplineTool.GetLines(polylinePoints2));
                            break;
                        }
                    case CommonEnums.EShape.Arc:
                        {
                            ArcTool arcTool2 = (ArcTool)drawObject3;
                            if (arcTool2.ArcParam.SweepAngle < 0.001)
                            {
                                break;
                            }
                            drawObject3 = ShapeFactory.CreateShape(CommonEnums.EShape.Curve, new CurveParameter(arcTool2.ArcParam.CenterPoint, arcTool2.ArcParam.Radius, arcTool2.ArcParam.StartPoint, arcTool2.ArcParam.EndPoint, arcTool2.ArcParam.Direction));
                            goto default;
                        }
                    case CommonEnums.EShape.Line or CommonEnums.EShape.Circle or CommonEnums.EShape.Ellipse or
                        CommonEnums.EShape.Polygon or CommonEnums.EShape.Text or CommonEnums.EShape.ClosedShape or
                        CommonEnums.EShape.LeadInLeadOut or CommonEnums.EShape.CAMShape or
                        CommonEnums.EShape.CuttingTool or CommonEnums.EShape.Arc2 or CommonEnums.EShape.Arc3 or
                        CommonEnums.EShape.BezierCurve or CommonEnums.EShape.PolyBezierCurve or
                        CommonEnums.EShape.Remnant or CommonEnums.EShape.Curve or CommonEnums.EShape.Dimension or
                        CommonEnums.EShape.Insert or CommonEnums.EShape.MText or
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
                        list9.Add(drawObject3);
                        break;
                    case CommonEnums.EShape.Rectangle:
                    case CommonEnums.EShape.PolyLine:
                        {
                            UnitPoint[] polylinePoints = drawObject3.GetPolylinePoints(isAllPoints: true);
                            if (polylinePoints[0] == polylinePoints[^1])
                            {
                                List<UnitPoint> list10 = [.. polylinePoints.Take(polylinePoints.Length - 1).Distinct()];
                                list10.Add(polylinePoints[0]);
                                polylinePoints = [.. list10];
                            }
                            else
                            {
                                polylinePoints = [.. polylinePoints.Distinct()];
                            }
                            list9.AddRange(PolyLineTool.GetLines(polylinePoints));
                            break;
                        }
                }
            }
            List<CloseShapeTool> closedShapes = CloseShapeTool.GetClosedShapes(list9);
            if (closedShapes.Count == 0)
            {
                return null;
            }
            CloseShapeTool closeShapeTool = closedShapes.First();
            list9 = closeShapeTool.CloseShapeParam.DrawingObjects;
            for (int num9 = 0; num9 < list9.Count; num9++)
            {
                IDrawObject drawObject3 = list9[num9];
                if (drawObject3.ObjectType == CommonEnums.EShape.Arc)
                {
                    ArcTool arcTool3 = (ArcTool)drawObject3;
                    if (!(arcTool3.ArcParam.SweepAngle < 0.001))
                    {
                        drawObject3 = ShapeFactory.CreateShape(CommonEnums.EShape.Curve, new CurveParameter(arcTool3.ArcParam.CenterPoint, arcTool3.ArcParam.Radius, arcTool3.ArcParam.StartPoint, arcTool3.ArcParam.EndPoint, arcTool3.ArcParam.Direction));
                        list9[num9] = drawObject3;
                    }
                }
            }
            ArrangeShapesInStartEndFormat(ref list9);
            CommonEnums.EArc3PDirection eArc3PDirection = GetDirection(list9);
            if (offsetShape_0.OffsetInside)
            {
                if (eArc3PDirection == CommonEnums.EArc3PDirection.kCW)
                {
                    eArc3PDirection = CommonEnums.EArc3PDirection.kCCW;
                    ReverseShapes(ref list9);
                }
            }
            else if (eArc3PDirection == CommonEnums.EArc3PDirection.kCCW)
            {
                eArc3PDirection = CommonEnums.EArc3PDirection.kCW;
                ReverseShapes(ref list9);
            }
            SteelsFab.CadCam.Shared.Graphics.Geometry.RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(list9);
            IReadOnlyList<int> indicesRectangleLineCurveIntersectionOnly = GetIndicesRectangleLineCurveIntersectionOnly(boundingRectangle, list9, bool0: true);
            if (indicesRectangleLineCurveIntersectionOnly.Count > 0 && indicesRectangleLineCurveIntersectionOnly[0] != 0)
            {
                int num10 = indicesRectangleLineCurveIntersectionOnly[0];
                List<IDrawObject> list13 = [];
                for (int num11 = 0; num11 < num10; num11++)
                {
                    list13.Add(list9[0].Clone());
                    list9.RemoveAt(0);
                }
                list9.AddRange(list13);
            }
            List<IDrawObject> list14 = [];
            for (int num12 = 0; num12 < list9.Count; num12++)
            {
                list14.Add(list9[num12].Clone());
            }
            closeShapeTool_0 = CloseShapeTool.CreateCloseShapeFromShapes([.. list9])
                ?? throw new InvalidOperationException("The offset contour must contain drawing objects.");
            for (int num13 = 0; num13 < list9.Count; num13++)
            {
                switch (list9[num13].ObjectType)
                {
                    case CommonEnums.EShape.Curve:
                        {
                            CurveParameter curveParameter_2 = (CurveParameter)list9[num13].ShapeParam;
                            curveParameter_2 = OffsetHelper.OffsetCurve(curveParameter_2, offsetShape_0.OffsetBy, offsetShape_0.OffsetInside, eArc3PDirection);
                            if (curveParameter_2.Radius > 0.0)
                            {
                                list9[num13].ShapeParam = curveParameter_2;
                                break;
                            }
                            CurveParameter curveParameter = list14[num13].ShapeParam as CurveParameter
                                ?? throw new InvalidOperationException("A curve object must have a curve parameter.");
                            LineTool lineTool = (LineTool)(list9[num13] = LineTool.GetLine(new LineParameter(curveParameter.StartPoint, curveParameter.EndPoint)));
                            list14[num13] = lineTool.Clone();
                            num13--;
                            break;
                        }
                    case CommonEnums.EShape.Line:
                        list9[num13].ShapeParam = OffsetHelper.OffsetLine((LineParameter)list9[num13].ShapeParam, offsetShape_0.OffsetBy, offsetShape_0.OffsetInside, closeShapeTool_0);
                        break;
                    case CommonEnums.EShape.Circle or CommonEnums.EShape.Arc or CommonEnums.EShape.Rectangle or
                        CommonEnums.EShape.Ellipse or CommonEnums.EShape.PolyLine or CommonEnums.EShape.Polygon or
                        CommonEnums.EShape.Text or CommonEnums.EShape.ClosedShape or
                        CommonEnums.EShape.LeadInLeadOut or CommonEnums.EShape.CAMShape or
                        CommonEnums.EShape.CuttingTool or CommonEnums.EShape.Arc2 or CommonEnums.EShape.Arc3 or
                        CommonEnums.EShape.BezierCurve or CommonEnums.EShape.PolyBezierCurve or
                        CommonEnums.EShape.Remnant or CommonEnums.EShape.Dimension or CommonEnums.EShape.Insert or
                        CommonEnums.EShape.Spline or CommonEnums.EShape.MText or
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
                        break;
                }
            }
            if (list9.Count < 2)
            {
                return null;
            }
            if (list9.Count == 2)
            {
                IDrawObject drawObject4 = list9[0];
                IDrawObject drawObject5 = list9[1];
                if (drawObject4.ObjectType == CommonEnums.EShape.Line && drawObject5.ObjectType == CommonEnums.EShape.Line)
                {
                    return null;
                }
            }
            IDrawObject? drawObject6 = null;
            List<IDrawObject> list_1 = [];
            List<IDrawObject>? list15 = null;
            int num14 = 0;
            while (true)
            {
                if (num14 < list9.Count)
                {
                    int num15 = (num14 + 1) % list9.Count;
                    IDrawObject drawObject7 = list9[num14];
                    IDrawObject drawObject8 = list9[num15];
                    if (drawObject7.ObjectType == CommonEnums.EShape.Line && drawObject8.ObjectType == CommonEnums.EShape.Line)
                    {
                        LineTool lineTool_ = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, drawObject7.ShapeParam);
                        LineTool lineTool_2 = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, drawObject8.ShapeParam);
                        LineParameter lineParameter = (LineParameter)list14[num14].ShapeParam;
                        list15 = MeetLines(lineTool_, lineTool_2, offsetShape_0.OffsetBy, offsetShape_0.OffsetInside, lineParameter.EndPoint, eArc3PDirection);
                    }
                    else if (drawObject7.ObjectType == CommonEnums.EShape.Line && drawObject8.ObjectType == CommonEnums.EShape.Curve)
                    {
                        LineTool lineTool_3 = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, drawObject7.ShapeParam);
                        CurveTool curveTool_ = (CurveTool)ShapeFactory.CreateShape(CommonEnums.EShape.Curve, drawObject8.ShapeParam);
                        LineParameter lineParameter2 = (LineParameter)list14[num14].ShapeParam;
                        list15 = MeetLineCurve(lineTool_3, curveTool_, offsetShape_0.OffsetBy, offsetShape_0.OffsetInside, lineParameter2.EndPoint, eArc3PDirection);
                    }
                    else if (drawObject7.ObjectType == CommonEnums.EShape.Curve && drawObject8.ObjectType == CommonEnums.EShape.Line)
                    {
                        CurveTool curveTool_2 = (CurveTool)ShapeFactory.CreateShape(CommonEnums.EShape.Curve, drawObject7.ShapeParam);
                        LineTool lineTool_4 = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, drawObject8.ShapeParam);
                        CurveParameter curveParameter2 = (CurveParameter)list14[num14].ShapeParam;
                        list15 = MeetCurveLine(drawObject6 as CurveTool ?? curveTool_2, lineTool_4, offsetShape_0.OffsetBy, offsetShape_0.OffsetInside, curveParameter2.EndPoint, eArc3PDirection);
                    }
                    else if (drawObject7.ObjectType == CommonEnums.EShape.Curve && drawObject8.ObjectType == CommonEnums.EShape.Curve)
                    {
                        CurveTool curveTool_3 = (CurveTool)ShapeFactory.CreateShape(CommonEnums.EShape.Curve, drawObject7.ShapeParam);
                        CurveTool curveTool_4 = (CurveTool)ShapeFactory.CreateShape(CommonEnums.EShape.Curve, drawObject8.ShapeParam);
                        CurveParameter curveParameter3 = (CurveParameter)list14[num14].ShapeParam;
                        list15 = MeetCurveCurve(curveTool_3, curveTool_4, offsetShape_0.OffsetBy, offsetShape_0.OffsetInside, curveParameter3.EndPoint, eArc3PDirection);
                    }
                    else if (drawObject7.ObjectType == CommonEnums.EShape.Circle && drawObject8.ObjectType == CommonEnums.EShape.Circle)
                    {
                        list15 ??= [];
                        list15.Add(drawObject7);
                        list15.Add(drawObject8);
                    }
                    if (list15 == null || list15.Count <= 0)
                    {
                        break;
                    }
                    if (num14 > 0)
                    {
                        IDrawObject previousDrawObject = drawObject6
                            ?? throw new InvalidOperationException("The previous offset segment must exist.");
                        UnitPoint[] array = list15[0].ShapeParam.Points;
                        if (drawObject7.ObjectType == CommonEnums.EShape.Curve && ((CurveParameter)drawObject7.ShapeParam).Direction == CommonEnums.EArc3PDirection.kCW)
                        {
                            array =
                            [
                                previousDrawObject.ShapeParam.Points[2],
                                array[1],
                                array[0]
                            ];
                        }
                        else
                        {
                            ref UnitPoint reference = ref array[0];
                            reference = previousDrawObject.ShapeParam.Points[0];
                        }
                        list15[0].ShapeParam.Points = array;
                    }
                    if (list15.Count == 2)
                    {
                        list_1.Add(list15[0]);
                    }
                    else if (list15.Count > 2)
                    {
                        for (int num16 = 0; num16 < list15.Count - 1; num16++)
                        {
                            list_1.Add(list15[num16]);
                        }
                    }
                    drawObject6 = list15.Last();
                    if (num15 == 0)
                    {
                        IDrawObject drawObject9 = list_1.First();
                        UnitPoint[] array2 = drawObject9.ShapeParam.Points;
                        if (drawObject9.ObjectType == CommonEnums.EShape.Curve && ((CurveParameter)drawObject9.ShapeParam).Direction == CommonEnums.EArc3PDirection.kCW)
                        {
                            array2 =
                            [
                                drawObject6.ShapeParam.Points[2],
                                array2[1],
                                array2[0]
                            ];
                        }
                        else
                        {
                            ref UnitPoint reference2 = ref array2[0];
                            reference2 = drawObject6.ShapeParam.Points[0];
                        }
                        drawObject9.ShapeParam.Points = array2;
                    }
                    num14++;
                    continue;
                }
                ResolveLoops(ref list_1);
                for (int num17 = 0; num17 < list_1.Count; num17++)
                {
                    IDrawObject drawObject10 = list_1[num17];
                    if (drawObject10.ObjectType == CommonEnums.EShape.Curve)
                    {
                        CurveParameter curveParameter4 = (CurveParameter)drawObject10.ShapeParam;
                        if (curveParameter4.Direction == CommonEnums.EArc3PDirection.kCW)
                        {
                            curveParameter4.ChangeParameterOrder();
                        }
                        list_1[num17] = ShapeFactory.CreateShape(CommonEnums.EShape.Arc, new ArcParameter(curveParameter4.CenterPoint, curveParameter4.Radius, curveParameter4.StartAngle, curveParameter4.EndAngle)
                        {
                            IsGenerated = curveParameter4.IsGenerated,
                            IsConvertedToNormal = curveParameter4.IsConvertedToNormal,
                            IsLastCut = curveParameter4.IsLastCut,
                            CutEdgeNotCutEdgeInfo = curveParameter4.CutEdgeNotCutEdgeInfo.Clone()
                        });
                    }
                }
                list5.ForEach(collection =>
                {
                    list_1.AddRange(collection);
                });
                return list_1;
            }
            return null;
        }

        private static CloseShapeTool? OffsetContourAsCloseShape(OffsetShape offsetShape_0, CloseShapeTool closeShapeTool_0)
        {
            List<IDrawObject> list_0 = closeShapeTool_0.CloseShapeParam.DrawingObjects;
            List<List<IDrawObject>> list = [];
            if (list_0.Any(drawObject11 => drawObject11.OperationMode.Mode == CommonEnums.EOperationMode.Loop))
            {
                List<IDrawObject> list2 = [];
                for (int num = 0; num < list_0.Count; num++)
                {
                    if (list_0[num].OperationMode.Mode == CommonEnums.EOperationMode.Loop)
                    {
                        IDrawObject drawObject = list_0[num].Clone();
                        OperationInfo operationMode = new(drawObject.OperationMode.Mode);
                        switch (drawObject.ObjectType)
                        {
                            case CommonEnums.EShape.Line:
                                drawObject.ShapeParam.ChangeParameterOrder();
                                break;
                            case CommonEnums.EShape.Arc:
                                {
                                    ArcParameter arcParameter = drawObject.ShapeParam as ArcParameter
                                        ?? throw new InvalidOperationException("An arc object must have an arc parameter.");
                                    CurveParameter curveParameter_ = new(arcParameter.CenterPoint, arcParameter.Radius, arcParameter.EndAngle, arcParameter.StartAngle);
                                    drawObject = CurveTool.GetCurve(curveParameter_);
                                    break;
                                }
                            case CommonEnums.EShape.Circle or CommonEnums.EShape.Rectangle or
                                CommonEnums.EShape.Ellipse or CommonEnums.EShape.PolyLine or
                                CommonEnums.EShape.Polygon or CommonEnums.EShape.Text or
                                CommonEnums.EShape.ClosedShape or CommonEnums.EShape.LeadInLeadOut or
                                CommonEnums.EShape.CAMShape or CommonEnums.EShape.CuttingTool or
                                CommonEnums.EShape.Arc2 or CommonEnums.EShape.Arc3 or
                                CommonEnums.EShape.BezierCurve or CommonEnums.EShape.PolyBezierCurve or
                                CommonEnums.EShape.Remnant or CommonEnums.EShape.Curve or
                                CommonEnums.EShape.Dimension or CommonEnums.EShape.Insert or
                                CommonEnums.EShape.Spline or CommonEnums.EShape.MText or
                                CommonEnums.EShape.RectangleUsingHeightWidth or
                                CommonEnums.EShape.RectangleUsingStartPointEndPoint or
                                CommonEnums.EShape.LineUsingInputDialog or
                                CommonEnums.EShape.CircleUsingInputDialog or
                                CommonEnums.EShape.PolygonUsingInputDialog or
                                CommonEnums.EShape.EllipseUsingInputDialog or CommonEnums.EShape.ErrorTool or
                                CommonEnums.EShape.Point or CommonEnums.EShape.Oval or
                                CommonEnums.EShape.RadiusSlot or CommonEnums.EShape.CommonCutGuide or
                                CommonEnums.EShape.CommonCutLeadGuide or
                                CommonEnums.EShape.CommonCutLeadDirectionGuide or CommonEnums.EShape.JoinTool or
                                CommonEnums.EShape.Square or CommonEnums.EShape.EquilateralTriangle or
                                CommonEnums.EShape.Triangle or CommonEnums.EShape.IrregularShape or
                                CommonEnums.EShape.Image or CommonEnums.EShape.TextMark:
                            default:
                                break;
                        }
                        drawObject.OperationMode = operationMode;
                        list2.Add(drawObject);
                        if (num != list_0.Count - 1)
                        {
                            continue;
                        }
                        int num2 = num;
                        int num3 = num2 - list2.Count + 1;
                        list2.Reverse();
                        foreach (IDrawObject item in list2)
                        {
                            list_0[num3] = item;
                            num3++;
                        }
                        if (list2.Count == 3)
                        {
                            list2.ForEach(item =>
                            {
                                _ = list_0.Remove(item);
                            });
                            list.Add([.. list2]);
                        }
                        else
                        {
                            List<IDrawObject> list3 = [.. list2.Skip(1).Take(3)];
                            list3.ForEach(item =>
                            {
                                _ = list_0.Remove(item);
                            });
                            list.Add(list3);
                        }
                        list2.Clear();
                    }
                    else
                    {
                        if (list2.Count <= 0)
                        {
                            continue;
                        }
                        int num4 = num - 1;
                        int num5 = num4 - list2.Count + 1;
                        list2.Reverse();
                        foreach (IDrawObject item2 in list2)
                        {
                            list_0[num5] = item2;
                            num5++;
                        }
                        if (list2.Count == 3)
                        {
                            list2.ForEach(item =>
                            {
                                _ = list_0.Remove(item);
                            });
                            num -= list2.Count + 1;
                            list.Add([.. list2]);
                        }
                        else
                        {
                            List<IDrawObject> list4 = [.. list2.Skip(1).Take(3)];
                            list4.ForEach(item =>
                            {
                                _ = list_0.Remove(item);
                            });
                            num -= list4.Count + 1;
                            list.Add(list4);
                        }
                        list2.Clear();
                    }
                }
            }
            List<List<IDrawObject>> list5 = [];
            for (int num6 = 0; num6 < list.Count; num6++)
            {
                List<IDrawObject> list6 = list[num6];
                list6.ForEach(drawObject11 =>
                {
                    drawObject11.OperationMode.Mode = CommonEnums.EOperationMode.Cutting;
                });
                CloseShapeTool closeShapeTool_1 = CloseShapeTool.CreateCloseShapeFromShapes(list6)
                    ?? throw new InvalidOperationException("The offset contour must contain drawing objects.");
                List<IDrawObject>? list7 = Offset(offsetShape_0, closeShapeTool_1);
                if (list7 == null)
                {
                    continue;
                }
                List<IDrawObject> list8 = list7;
                for (int num7 = 0; num7 < list8.Count; num7++)
                {
                    IDrawObject drawObject2 = list8[num7];
                    if (drawObject2.ObjectType == CommonEnums.EShape.Arc)
                    {
                        ArcTool arcTool = (ArcTool)drawObject2;
                        drawObject2 = ShapeFactory.CreateShape(CommonEnums.EShape.Curve, new CurveParameter(arcTool.ArcParam.CenterPoint, arcTool.ArcParam.Radius, arcTool.ArcParam.StartPoint, arcTool.ArcParam.EndPoint, arcTool.ArcParam.Direction));
                    }
                    drawObject2.OperationMode.Mode = CommonEnums.EOperationMode.Loop;
                    list8[num7] = drawObject2;
                }
                list5.Add(list8);
            }
            List<IDrawObject> list_1 = [];
            for (int num8 = 0; num8 < list_0.Count; num8++)
            {
                IDrawObject drawObject3 = list_0[num8];
                switch (drawObject3.ObjectType)
                {
                    case CommonEnums.EShape.Spline:
                        {
                            UnitPoint[] polylinePoints2 = drawObject3.GetPolylinePoints(isAllPoints: true);
                            if (polylinePoints2[0] == polylinePoints2[^1])
                            {
                                List<UnitPoint> list10 = [.. polylinePoints2.Take(polylinePoints2.Length - 1).Distinct()];
                                list10.Add(polylinePoints2[0]);
                                polylinePoints2 = [.. list10];
                            }
                            else
                            {
                                polylinePoints2 = [.. polylinePoints2.Distinct()];
                            }
                            List<UnitPoint> list11 = DouglasPeucker.DouglasPeuckerReduction([.. polylinePoints2], 0.001);
                            polylinePoints2 = [.. list11];
                            list_1.AddRange(SplineTool.GetLines(polylinePoints2));
                            break;
                        }
                    case CommonEnums.EShape.Arc:
                        {
                            ArcTool arcTool2 = (ArcTool)drawObject3;
                            if (arcTool2.ArcParam.SweepAngle < 0.001)
                            {
                                break;
                            }
                            drawObject3 = ShapeFactory.CreateShape(CommonEnums.EShape.Curve, new CurveParameter(arcTool2.ArcParam.CenterPoint, arcTool2.ArcParam.Radius, arcTool2.ArcParam.StartPoint, arcTool2.ArcParam.EndPoint, arcTool2.ArcParam.Direction));
                            goto default;
                        }
                    case CommonEnums.EShape.Line or CommonEnums.EShape.Circle or CommonEnums.EShape.Ellipse or
                        CommonEnums.EShape.Polygon or CommonEnums.EShape.Text or CommonEnums.EShape.ClosedShape or
                        CommonEnums.EShape.LeadInLeadOut or CommonEnums.EShape.CAMShape or
                        CommonEnums.EShape.CuttingTool or CommonEnums.EShape.Arc2 or CommonEnums.EShape.Arc3 or
                        CommonEnums.EShape.BezierCurve or CommonEnums.EShape.PolyBezierCurve or
                        CommonEnums.EShape.Remnant or CommonEnums.EShape.Curve or CommonEnums.EShape.Dimension or
                        CommonEnums.EShape.Insert or CommonEnums.EShape.MText or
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
                        list_1.Add(drawObject3);
                        break;
                    case CommonEnums.EShape.Rectangle:
                    case CommonEnums.EShape.PolyLine:
                        {
                            UnitPoint[] polylinePoints = drawObject3.GetPolylinePoints(isAllPoints: true);
                            if (polylinePoints[0] == polylinePoints[^1])
                            {
                                List<UnitPoint> list9 = [.. polylinePoints.Take(polylinePoints.Length - 1).Distinct()];
                                list9.Add(polylinePoints[0]);
                                polylinePoints = [.. list9];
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
            for (int num9 = 0; num9 < list_1.Count; num9++)
            {
                IDrawObject drawObject3 = list_1[num9];
                if (drawObject3.ObjectType == CommonEnums.EShape.Arc)
                {
                    ArcTool arcTool3 = (ArcTool)drawObject3;
                    if (!(arcTool3.ArcParam.SweepAngle < 0.001))
                    {
                        drawObject3 = ShapeFactory.CreateShape(CommonEnums.EShape.Curve, new CurveParameter(arcTool3.ArcParam.CenterPoint, arcTool3.ArcParam.Radius, arcTool3.ArcParam.StartPoint, arcTool3.ArcParam.EndPoint, arcTool3.ArcParam.Direction));
                        list_1[num9] = drawObject3;
                    }
                }
            }
            ArrangeShapesInStartEndFormat(ref list_1);
            CommonEnums.EArc3PDirection eArc3PDirection = GetDirection(list_1);
            if (offsetShape_0.OffsetInside)
            {
                if (eArc3PDirection == CommonEnums.EArc3PDirection.kCW)
                {
                    eArc3PDirection = CommonEnums.EArc3PDirection.kCCW;
                    ReverseShapes(ref list_1);
                }
            }
            else if (eArc3PDirection == CommonEnums.EArc3PDirection.kCCW)
            {
                eArc3PDirection = CommonEnums.EArc3PDirection.kCW;
                ReverseShapes(ref list_1);
            }
            SteelsFab.CadCam.Shared.Graphics.Geometry.RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(list_1);
            IReadOnlyList<int> indicesRectangleLineCurveIntersectionOnly = GetIndicesRectangleLineCurveIntersectionOnly(boundingRectangle, list_1, bool0: true);
            if (indicesRectangleLineCurveIntersectionOnly.Count > 0 && indicesRectangleLineCurveIntersectionOnly[0] != 0)
            {
                int num10 = indicesRectangleLineCurveIntersectionOnly[0];
                List<IDrawObject> list12 = [];
                for (int num11 = 0; num11 < num10; num11++)
                {
                    list12.Add(list_1[0].Clone());
                    list_1.RemoveAt(0);
                }
                list_1.AddRange(list12);
            }
            List<IDrawObject> list13 = [];
            for (int num12 = 0; num12 < list_1.Count; num12++)
            {
                list13.Add(list_1[num12].Clone());
            }
            for (int num13 = 0; num13 < list_1.Count; num13++)
            {
                switch (list_1[num13].ObjectType)
                {
                    case CommonEnums.EShape.Curve:
                        {
                            CurveParameter curveParameter_2 = (CurveParameter)list_1[num13].ShapeParam;
                            curveParameter_2 = OffsetHelper.OffsetCurve(curveParameter_2, offsetShape_0.OffsetBy, offsetShape_0.OffsetInside, eArc3PDirection);
                            if (curveParameter_2.Radius > 0.0)
                            {
                                list_1[num13].ShapeParam = curveParameter_2;
                                break;
                            }
                            CurveParameter curveParameter = list13[num13].ShapeParam as CurveParameter
                                ?? throw new InvalidOperationException("A curve object must have a curve parameter.");
                            LineTool lineTool = (LineTool)(list_1[num13] = LineTool.GetLine(new LineParameter(curveParameter.StartPoint, curveParameter.EndPoint)));
                            list13[num13] = lineTool.Clone();
                            num13--;
                            break;
                        }
                    case CommonEnums.EShape.Line:
                        list_1[num13].ShapeParam = OffsetHelper.OffsetLine((LineParameter)list_1[num13].ShapeParam, offsetShape_0.OffsetBy, offsetShape_0.OffsetInside, closeShapeTool_0);
                        break;
                    case CommonEnums.EShape.Circle or CommonEnums.EShape.Arc or CommonEnums.EShape.Rectangle or
                        CommonEnums.EShape.Ellipse or CommonEnums.EShape.PolyLine or CommonEnums.EShape.Polygon or
                        CommonEnums.EShape.Text or CommonEnums.EShape.ClosedShape or
                        CommonEnums.EShape.LeadInLeadOut or CommonEnums.EShape.CAMShape or
                        CommonEnums.EShape.CuttingTool or CommonEnums.EShape.Arc2 or CommonEnums.EShape.Arc3 or
                        CommonEnums.EShape.BezierCurve or CommonEnums.EShape.PolyBezierCurve or
                        CommonEnums.EShape.Remnant or CommonEnums.EShape.Dimension or CommonEnums.EShape.Insert or
                        CommonEnums.EShape.Spline or CommonEnums.EShape.MText or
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
                        break;
                }
            }
            if (list_1.Count < 2)
            {
                return null;
            }
            if (list_1.Count == 2)
            {
                IDrawObject drawObject4 = list_1[0];
                IDrawObject drawObject5 = list_1[1];
                if (drawObject4.ObjectType == CommonEnums.EShape.Line && drawObject5.ObjectType == CommonEnums.EShape.Line)
                {
                    return null;
                }
            }
            IDrawObject? drawObject6 = null;
            List<IDrawObject> list_2 = [];
            List<IDrawObject>? list14 = null;
            int num14 = 0;
            CloseShapeTool closeShapeTool_2;
            while (true)
            {
                if (num14 < list_1.Count)
                {
                    int num15 = (num14 + 1) % list_1.Count;
                    IDrawObject drawObject7 = list_1[num14];
                    IDrawObject drawObject8 = list_1[num15];
                    if (drawObject7.ObjectType == CommonEnums.EShape.Line && drawObject8.ObjectType == CommonEnums.EShape.Line)
                    {
                        LineTool lineTool_ = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, drawObject7.ShapeParam);
                        LineTool lineTool_2 = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, drawObject8.ShapeParam);
                        LineParameter lineParameter = (LineParameter)list13[num14].ShapeParam;
                        list14 = MeetLines(lineTool_, lineTool_2, offsetShape_0.OffsetBy, offsetShape_0.OffsetInside, lineParameter.EndPoint, eArc3PDirection);
                    }
                    else if (drawObject7.ObjectType == CommonEnums.EShape.Line && drawObject8.ObjectType == CommonEnums.EShape.Curve)
                    {
                        LineTool lineTool_3 = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, drawObject7.ShapeParam);
                        CurveTool curveTool_ = (CurveTool)ShapeFactory.CreateShape(CommonEnums.EShape.Curve, drawObject8.ShapeParam);
                        LineParameter lineParameter2 = (LineParameter)list13[num14].ShapeParam;
                        list14 = MeetLineCurve(lineTool_3, curveTool_, offsetShape_0.OffsetBy, offsetShape_0.OffsetInside, lineParameter2.EndPoint, eArc3PDirection);
                    }
                    else if (drawObject7.ObjectType == CommonEnums.EShape.Curve && drawObject8.ObjectType == CommonEnums.EShape.Line)
                    {
                        CurveTool curveTool_2 = (CurveTool)ShapeFactory.CreateShape(CommonEnums.EShape.Curve, drawObject7.ShapeParam);
                        LineTool lineTool_4 = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, drawObject8.ShapeParam);
                        CurveParameter curveParameter2 = (CurveParameter)list13[num14].ShapeParam;
                        list14 = MeetCurveLine(drawObject6 as CurveTool ?? curveTool_2, lineTool_4, offsetShape_0.OffsetBy, offsetShape_0.OffsetInside, curveParameter2.EndPoint, eArc3PDirection);
                    }
                    else if (drawObject7.ObjectType == CommonEnums.EShape.Curve && drawObject8.ObjectType == CommonEnums.EShape.Curve)
                    {
                        CurveTool curveTool_3 = (CurveTool)ShapeFactory.CreateShape(CommonEnums.EShape.Curve, drawObject7.ShapeParam);
                        CurveTool curveTool_4 = (CurveTool)ShapeFactory.CreateShape(CommonEnums.EShape.Curve, drawObject8.ShapeParam);
                        CurveParameter curveParameter3 = (CurveParameter)list13[num14].ShapeParam;
                        list14 = MeetCurveCurve(curveTool_3, curveTool_4, offsetShape_0.OffsetBy, offsetShape_0.OffsetInside, curveParameter3.EndPoint, eArc3PDirection);
                    }
                    else if (drawObject7.ObjectType == CommonEnums.EShape.Circle && drawObject8.ObjectType == CommonEnums.EShape.Circle)
                    {
                        list14 ??= [];
                        list14.Add(drawObject7);
                        list14.Add(drawObject8);
                    }
                    if (list14 == null || list14.Count <= 0)
                    {
                        break;
                    }
                    if (num14 > 0)
                    {
                        IDrawObject previousDrawObject = drawObject6
                            ?? throw new InvalidOperationException("The previous offset segment must exist.");
                        UnitPoint[] array = list14[0].ShapeParam.Points;
                        if (drawObject7.ObjectType == CommonEnums.EShape.Curve && ((CurveParameter)drawObject7.ShapeParam).Direction == CommonEnums.EArc3PDirection.kCW)
                        {
                            array =
                            [
                                previousDrawObject.ShapeParam.Points[2],
                                array[1],
                                array[0]
                            ];
                        }
                        else
                        {
                            ref UnitPoint reference = ref array[0];
                            reference = previousDrawObject.ShapeParam.Points[0];
                        }
                        list14[0].ShapeParam.Points = array;
                    }
                    if (list14.Count == 2)
                    {
                        list_2.Add(list14[0]);
                    }
                    else if (list14.Count > 2)
                    {
                        for (int num16 = 0; num16 < list14.Count - 1; num16++)
                        {
                            list_2.Add(list14[num16]);
                        }
                    }
                    drawObject6 = list14.Last();
                    if (num15 == 0)
                    {
                        IDrawObject drawObject9 = list_2.First();
                        UnitPoint[] array2 = drawObject9.ShapeParam.Points;
                        if (drawObject9.ObjectType == CommonEnums.EShape.Curve && ((CurveParameter)drawObject9.ShapeParam).Direction == CommonEnums.EArc3PDirection.kCW)
                        {
                            array2 =
                            [
                                drawObject6.ShapeParam.Points[2],
                                array2[1],
                                array2[0]
                            ];
                        }
                        else
                        {
                            ref UnitPoint reference2 = ref array2[0];
                            reference2 = drawObject6.ShapeParam.Points[0];
                        }
                        drawObject9.ShapeParam.Points = array2;
                    }
                    num14++;
                    continue;
                }
                ResolveLoops(ref list_2);
                for (int num17 = 0; num17 < list_2.Count; num17++)
                {
                    IDrawObject drawObject10 = list_2[num17];
                    if (drawObject10.ObjectType == CommonEnums.EShape.Curve)
                    {
                        CurveParameter curveParameter4 = (CurveParameter)drawObject10.ShapeParam;
                        if (curveParameter4.Direction == CommonEnums.EArc3PDirection.kCW)
                        {
                            curveParameter4.ChangeParameterOrder();
                        }
                        list_2[num17] = ShapeFactory.CreateShape(CommonEnums.EShape.Arc, new ArcParameter(curveParameter4.CenterPoint, curveParameter4.Radius, curveParameter4.StartAngle, curveParameter4.EndAngle)
                        {
                            IsGenerated = curveParameter4.IsGenerated,
                            IsConvertedToNormal = curveParameter4.IsConvertedToNormal,
                            IsLastCut = curveParameter4.IsLastCut,
                            CutEdgeNotCutEdgeInfo = curveParameter4.CutEdgeNotCutEdgeInfo.Clone()
                        });
                    }
                }
                IDrawObject idrawObject_ = ShapeFactory.CreateShape(CommonEnums.EShape.Circle, new CircleParameter(new UnitPoint(0.0, 0.0), 1.0));
                closeShapeTool_2 = CloseShapeTool.CreateCloseShapeFromDrawObject(idrawObject_);
                closeShapeTool_2.CloseShapeParam.DrawingObjects.Clear();
                list5.ForEach(closeShapeTool_2.CloseShapeParam.DrawingObjects.AddRange);
                closeShapeTool_2.CloseShapeParam.DrawingObjects.AddRange(list_2);
                return closeShapeTool_2;
            }
            return null;
        }

        public static CloseShapeTool? OffsetCloseShapeForMovingPartOnly(double double1, CloseShapeTool closeShapeTool0)
        {
            ArgumentNullException.ThrowIfNull(closeShapeTool0);
            OffsetShape offsetShape = new()
            {
                OffsetBy = double1,
                OffsetInside = !closeShapeTool0.IsOuterShape,
                CanResolveLoop = false
            };
            OffsetShape offsetShape_ = offsetShape;
            CloseShapeTool closeShapeTool_1 = (CloseShapeTool)closeShapeTool0.Clone();
            return OffsetContourAsCloseShape(offsetShape_, closeShapeTool_1);
        }

        public static List<IDrawObject> ConvertShapesToLinesAndCurvesCAD(IReadOnlyList<IDrawObject> list0)
        {
            List<IDrawObject> list = [];
            ArgumentNullException.ThrowIfNull(list0);
            foreach (IDrawObject idrawObject_0 in list0)
            {
                switch (idrawObject_0.ObjectType)
                {
                    case CommonEnums.EShape.Curve:
                        {
                            IDrawObject item = idrawObject_0;
                            list.Add(item);
                            continue;
                        }
                    case CommonEnums.EShape.Line:
                        {
                            IDrawObject item = idrawObject_0;
                            list.Add(item);
                            continue;
                        }
                    case CommonEnums.EShape.Circle:
                        {
                            IDrawObject item = idrawObject_0;
                            list.Add(item);
                            continue;
                        }
                    case CommonEnums.EShape.Arc:
                        {
                            ArcTool arcTool_ = (ArcTool)idrawObject_0;
                            IDrawObject item = ArcHelper.ConvertArcToCurve(arcTool_);
                            list.Add(item);
                            continue;
                        }
                    case CommonEnums.EShape.Rectangle:
                        {
                            UnitPoint[] polylinePoints = idrawObject_0.GetPolylinePoints(isAllPoints: true);
                            List<IDrawObject> lines = PolyLineTool.GetLines(polylinePoints, bool0: true);
                            lines.ForEach(drawObject =>
                            {
                                drawObject.ShapeParam.IsGenerated = idrawObject_0.ShapeParam.IsGenerated;
                                drawObject.ShapeParam.IsConvertedToNormal = idrawObject_0.ShapeParam.IsConvertedToNormal;
                                drawObject.ShapeParam.IsLastCut = idrawObject_0.ShapeParam.IsLastCut;
                                drawObject.OperationMode = idrawObject_0.OperationMode;
                                drawObject.ShapeParam.CutEdgeNotCutEdgeInfo = idrawObject_0.ShapeParam.CutEdgeNotCutEdgeInfo.Clone();
                            });
                            list.AddRange(lines);
                            continue;
                        }
                    case CommonEnums.EShape.Ellipse:
                        {
                            IDrawObject item = idrawObject_0;
                            list.Add(item);
                            continue;
                        }
                    case CommonEnums.EShape.PolyLine:
                        {
                            UnitPoint[] points = ((PolyLineTool)idrawObject_0).PolyLineParam.Points;
                            for (int i = 0; i < points.Length - 1; i++)
                            {
                                IDrawObject item = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(points[i], points[i + 1]));
                                item.OperationMode = idrawObject_0.OperationMode;
                                item.ShapeParam.IsGenerated = idrawObject_0.ShapeParam.IsGenerated;
                                item.ShapeParam.IsConvertedToNormal = idrawObject_0.ShapeParam.IsConvertedToNormal;
                                item.ShapeParam.IsLastCut = idrawObject_0.ShapeParam.IsLastCut;
                                item.ShapeParam.CutEdgeNotCutEdgeInfo = idrawObject_0.ShapeParam.CutEdgeNotCutEdgeInfo.Clone();
                                list.Add(item);
                            }
                            continue;
                        }
                    case CommonEnums.EShape.Polygon:
                        {
                            List<UnitPoint> list2 = [.. idrawObject_0.GetPolylinePoints(isAllPoints: true)];
                            list2.Add(new UnitPoint(list2[0]));
                            List<IDrawObject> lines2 = PolyLineTool.GetLines(list2);
                            lines2.ForEach(drawObject =>
                            {
                                drawObject.ShapeParam.IsGenerated = idrawObject_0.ShapeParam.IsGenerated;
                                drawObject.ShapeParam.IsConvertedToNormal = idrawObject_0.ShapeParam.IsConvertedToNormal;
                                drawObject.ShapeParam.IsLastCut = idrawObject_0.ShapeParam.IsLastCut;
                                drawObject.OperationMode = idrawObject_0.OperationMode;
                                drawObject.ShapeParam.CutEdgeNotCutEdgeInfo = idrawObject_0.ShapeParam.CutEdgeNotCutEdgeInfo.Clone();
                            });
                            list.AddRange(lines2);
                            continue;
                        }
                    case CommonEnums.EShape.Arc3:
                        {
                            Arc3Tool arc3Tool = (Arc3Tool)idrawObject_0;
                            ArcTool arc = ArcTool.GetArc(arc3Tool.Arc3Param.GetArcParameter());
                            IDrawObject item = ArcHelper.ConvertArcToCurve(arc);
                            list.Add(item);
                            continue;
                        }
                    case CommonEnums.EShape.Text or CommonEnums.EShape.ClosedShape or
                        CommonEnums.EShape.LeadInLeadOut or CommonEnums.EShape.CAMShape or
                        CommonEnums.EShape.CuttingTool or CommonEnums.EShape.Arc2 or CommonEnums.EShape.BezierCurve or
                        CommonEnums.EShape.PolyBezierCurve or CommonEnums.EShape.Remnant or
                        CommonEnums.EShape.Dimension or CommonEnums.EShape.Insert or CommonEnums.EShape.Spline or
                        CommonEnums.EShape.MText or CommonEnums.EShape.RectangleUsingHeightWidth or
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
                        break;
                }
                UnitPoint[] polylinePoints2 = idrawObject_0.GetPolylinePoints(isAllPoints: true);
                if (polylinePoints2.Length > 0)
                {
                    if (polylinePoints2[0] == polylinePoints2[^1])
                    {
                        List<UnitPoint> list3 = [.. polylinePoints2.Take(polylinePoints2.Length - 1).Distinct()];
                        list3.Add(polylinePoints2[0]);
                        polylinePoints2 = [.. list3];
                    }
                    else
                    {
                        polylinePoints2 = [.. polylinePoints2.Distinct()];
                    }
                    List<IDrawObject> lines3 = PolyLineTool.GetLines(polylinePoints2);
                    lines3.ForEach(drawObject =>
                    {
                        drawObject.ShapeParam.IsGenerated = idrawObject_0.ShapeParam.IsGenerated;
                        drawObject.ShapeParam.IsConvertedToNormal = idrawObject_0.ShapeParam.IsConvertedToNormal;
                        drawObject.ShapeParam.IsLastCut = idrawObject_0.ShapeParam.IsLastCut;
                        drawObject.OperationMode = idrawObject_0.OperationMode;
                        drawObject.ShapeParam.CutEdgeNotCutEdgeInfo = idrawObject_0.ShapeParam.CutEdgeNotCutEdgeInfo.Clone();
                    });
                    list.AddRange(lines3);
                }
            }
            return list;
        }

        public static List<IDrawObject> ConvertShapesToLinesAndCurves(IReadOnlyList<IDrawObject> list0)
        {
            return ConvertShapesToLineCurveCirclEllipseOnly(list0);
        }

        public static List<IDrawObject> ConvertShapesToLineCurveCirclEllipseOnly(IReadOnlyList<IDrawObject> list0, bool bool0 = true, bool bool1 = false)
        {
            List<IDrawObject> list = [];
            ArgumentNullException.ThrowIfNull(list0);
            foreach (IDrawObject idrawObject_0 in list0)
            {
                switch (idrawObject_0.ObjectType)
                {
                    case CommonEnums.EShape.Arc3:
                        {
                            Arc3Parameter arcParameter = idrawObject_0.ShapeParam as Arc3Parameter
                                ?? throw new InvalidOperationException("An arc3 object must have an arc3 parameter.");
                            ArcTool arc = ArcTool.GetArc(arcParameter.GetArcParameter());
                            IDrawObject iDrawForCAM = bool1 ? ArcHelper.ConvertArcToCurve(arc, bool0: true) : ArcHelper.ConvertArcToCurve(arc);
                            list.Add(iDrawForCAM);
                            continue;
                        }
                    case CommonEnums.EShape.Arc:
                        {
                            ArcTool arcTool_ = (ArcTool)idrawObject_0;
                            IDrawObject iDrawForCAM = bool1 ? ArcHelper.ConvertArcToCurve(arcTool_, bool0: true) : ArcHelper.ConvertArcToCurve(arcTool_);
                            list.Add(iDrawForCAM);
                            continue;
                        }
                    case CommonEnums.EShape.Rectangle:
                        {
                            UnitPoint[] polylinePoints = idrawObject_0.GetPolylinePoints(isAllPoints: true);
                            List<IDrawObject> lines = PolyLineTool.GetLines(polylinePoints, bool0: true);
                            lines.ForEach(drawObject =>
                            {
                                drawObject.SetProperties(idrawObject_0);
                            });
                            list.AddRange(lines);
                            continue;
                        }
                    case CommonEnums.EShape.PolyLine:
                        {
                            UnitPoint[] points = ((PolyLineTool)idrawObject_0).PolyLineParam.Points;
                            for (int num = 0; num < points.Length - 1; num++)
                            {
                                IDrawObject iDrawForCAM = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(points[num], points[num + 1]));
                                iDrawForCAM.SetProperties(idrawObject_0);
                                list.Add(iDrawForCAM);
                            }
                            continue;
                        }
                    case CommonEnums.EShape.Polygon:
                        {
                            List<UnitPoint> list2 = [.. idrawObject_0.GetPolylinePoints(isAllPoints: true)];
                            list2.Add(new UnitPoint(list2[0]));
                            List<IDrawObject> lines2 = PolyLineTool.GetLines(list2);
                            lines2.ForEach(drawObject =>
                            {
                                drawObject.SetProperties(idrawObject_0);
                            });
                            list.AddRange(lines2);
                            continue;
                        }
                    case CommonEnums.EShape.JoinTool:
                        {
                            JoinTool joinTool = idrawObject_0 as JoinTool
                                ?? throw new InvalidOperationException("A join-tool object must have a join-tool implementation.");
                            List<IDrawObject> drawingObjects = joinTool.JointToolParameter.DrawingObjects;
                            list.AddRange(ConvertShapesToLineCurveCirclEllipseOnly(drawingObjects, bool0, bool1));
                            continue;
                        }
                    case CommonEnums.EShape.Point:
                        {
                            PointTool pointTool = idrawObject_0 as PointTool
                                ?? throw new InvalidOperationException("A point object must have a point-tool implementation.");
                            IDrawObject iDrawForCAM = pointTool.GetIDrawForCAM();
                            list.Add(iDrawForCAM);
                            continue;
                        }
                    case CommonEnums.EShape.Line:
                    case CommonEnums.EShape.Circle:
                    case CommonEnums.EShape.Curve:
                        list.Add(idrawObject_0);
                        continue;
                    case CommonEnums.EShape.Ellipse or CommonEnums.EShape.Text or CommonEnums.EShape.ClosedShape or
                        CommonEnums.EShape.LeadInLeadOut or CommonEnums.EShape.CAMShape or
                        CommonEnums.EShape.CuttingTool or CommonEnums.EShape.Arc2 or CommonEnums.EShape.BezierCurve or
                        CommonEnums.EShape.PolyBezierCurve or CommonEnums.EShape.Remnant or
                        CommonEnums.EShape.Dimension or CommonEnums.EShape.Insert or CommonEnums.EShape.Spline or
                        CommonEnums.EShape.MText or CommonEnums.EShape.RectangleUsingHeightWidth or
                        CommonEnums.EShape.RectangleUsingStartPointEndPoint or
                        CommonEnums.EShape.LineUsingInputDialog or CommonEnums.EShape.CircleUsingInputDialog or
                        CommonEnums.EShape.PolygonUsingInputDialog or CommonEnums.EShape.EllipseUsingInputDialog or
                        CommonEnums.EShape.ErrorTool or CommonEnums.EShape.Oval or CommonEnums.EShape.RadiusSlot or
                        CommonEnums.EShape.CommonCutGuide or CommonEnums.EShape.CommonCutLeadGuide or
                        CommonEnums.EShape.CommonCutLeadDirectionGuide or CommonEnums.EShape.Square or
                        CommonEnums.EShape.EquilateralTriangle or CommonEnums.EShape.Triangle or
                        CommonEnums.EShape.IrregularShape or CommonEnums.EShape.Image or
                        CommonEnums.EShape.TextMark:
                    default:
                        break;
                }
                if (idrawObject_0 is EllipseTool ellipseTool)
                {
                    if (ellipseTool.EllipseParam.IsFullEllipse && !bool0)
                    {
                        IDrawObject iDrawForCAM = idrawObject_0;
                        list.Add(iDrawForCAM);
                        continue;
                    }
                }
                UnitPoint[] polylinePoints2 = idrawObject_0.GetPolylinePoints(isAllPoints: true);
                if (polylinePoints2.Length > 0)
                {
                    if (polylinePoints2[0] == polylinePoints2[^1])
                    {
                        List<UnitPoint> list3 = [.. polylinePoints2.Take(polylinePoints2.Length - 1).Distinct()];
                        list3.Add(polylinePoints2[0]);
                        polylinePoints2 = [.. list3];
                    }
                    else
                    {
                        polylinePoints2 = [.. polylinePoints2.Distinct()];
                    }
                    List<IDrawObject> lines3 = PolyLineTool.GetLines(polylinePoints2);
                    lines3.ForEach(drawObject =>
                    {
                        drawObject.SetProperties(idrawObject_0);
                    });
                    list.AddRange(lines3);
                }
            }
            return list;
        }

        public static List<IDrawObject> ConvertShapesToLinesAndCurves(IReadOnlyList<IDrawObject> list0, bool bool0)
        {
            return !bool0 ? ConvertShapesToLinesAndCurves(list0) : ConvertShapesToLineCurveCirclEllipseOnly(list0, bool0: true, bool0);
        }

        public static CommonEnums.EArc3PDirection GetDirection(IReadOnlyList<IDrawObject>? list0)
        {
            return list0 is not { Count: > 0 } ? CommonEnums.EArc3PDirection.kCCW : GetDirection(GetPolygonPoints(list0));
        }

        internal static List<UnitPoint> GetPolygonPoints(IReadOnlyList<IDrawObject> shapes)
        {
            List<UnitPoint> points = JoinPolylinePoints(shapes.Select(shape => shape.GetPolylinePoints(isAllPoints: true)));
            if (points.Count > 0 && points[0].IsEqual(points[^1]))
            {
                points.RemoveAt(points.Count - 1);
            }
            return points;
        }

        public static CommonEnums.EArc3PDirection GetDirection(List<IDrawObject> list0, IReadOnlyList<CommonEnums.EOperationMode> list1)
        {
            List<IDrawObject> list = [];
            list = (list1 == null || list1.Count <= 0) ? list0 : [.. list0.Where(idrawObject_0 => list1.Any(eOperationMode_0 => idrawObject_0.OperationMode.Mode != eOperationMode_0))];
            UnitPoint[] unitPoint_ = [.. GetShapePoints(list)];
            CommonEnums.ERotationDirection direction = HitUtil.GetDirection(unitPoint_);
            return direction != CommonEnums.ERotationDirection.CW ? CommonEnums.EArc3PDirection.kCCW : CommonEnums.EArc3PDirection.kCW;
        }

        public static CommonEnums.EArc3PDirection GetShapeDirection(List<IDrawObject> list0, IReadOnlyList<CommonEnums.EOperationMode> list1)
        {
            List<IDrawObject> list = [];
            list = (list1 == null || list1.Count <= 0) ? list0 : [.. list0.Where(idrawObject_0 => list1.Any(eOperationMode_0 => idrawObject_0.OperationMode.Mode != eOperationMode_0))];
            UnitPoint[] unitPoint_ = [.. GetShapePointsForDirection(list)];
            CommonEnums.ERotationDirection direction = HitUtil.GetDirection(unitPoint_);
            return direction != CommonEnums.ERotationDirection.CW ? CommonEnums.EArc3PDirection.kCCW : CommonEnums.EArc3PDirection.kCW;
        }

        public static IEnumerable<UnitPoint> GetShapePointsForDirection(IEnumerable<IDrawObject> list0)
        {
            ArgumentNullException.ThrowIfNull(list0);
            return JoinPolylinePoints(list0.Select(shape => shape.GetPolyLinePointsForDirection()));
        }

        public static CommonEnums.EArc3PDirection GetDirection(IEnumerable<UnitPoint> ienumerable0)
        {
            CommonEnums.ERotationDirection direction = HitUtil.GetDirection([.. ienumerable0]);
            return direction != CommonEnums.ERotationDirection.CW ? CommonEnums.EArc3PDirection.kCCW : CommonEnums.EArc3PDirection.kCW;
        }

        public static IEnumerable<UnitPoint> GetShapePoints(IEnumerable<IDrawObject> list0)
        {
            return GetShapePoints(list0, bool0: true);
        }

        public static IEnumerable<UnitPoint> GetShapePoints(IEnumerable<IDrawObject> list0, bool bool0 = false)
        {
            ArgumentNullException.ThrowIfNull(list0);
            return JoinPolylinePoints(list0.Select(shape => shape.GetPolylinePoints(bool0)));
        }

        private static List<UnitPoint> JoinPolylinePoints(IEnumerable<UnitPoint[]?> segments)
        {
            List<UnitPoint> points = [];
            foreach (UnitPoint[]? segment in segments)
            {
                if (segment is not { Length: > 0 })
                {
                    continue;
                }

                int start = points.Count > 0 && points[^1].IsEqual(segment[0]) ? 1 : 0;
                for (int i = start; i < segment.Length; i++)
                {
                    points.Add(segment[i]);
                }
            }
            return points;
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

        public static double GetShapeAngle(IDrawObject idrawObject0)
        {
            double num = 0.0;
            ArgumentNullException.ThrowIfNull(idrawObject0);
            switch (idrawObject0.ObjectType)
            {
                case CommonEnums.EShape.Line or CommonEnums.EShape.Rectangle or CommonEnums.EShape.Ellipse or
                    CommonEnums.EShape.PolyLine or CommonEnums.EShape.Polygon or CommonEnums.EShape.Text or
                    CommonEnums.EShape.ClosedShape or CommonEnums.EShape.LeadInLeadOut or
                    CommonEnums.EShape.CAMShape or CommonEnums.EShape.CuttingTool or CommonEnums.EShape.Arc2 or
                    CommonEnums.EShape.Arc3 or CommonEnums.EShape.BezierCurve or CommonEnums.EShape.PolyBezierCurve or
                    CommonEnums.EShape.Remnant or CommonEnums.EShape.Dimension or CommonEnums.EShape.Insert or
                    CommonEnums.EShape.Spline or CommonEnums.EShape.MText or
                    CommonEnums.EShape.RectangleUsingHeightWidth or
                    CommonEnums.EShape.RectangleUsingStartPointEndPoint or CommonEnums.EShape.LineUsingInputDialog or
                    CommonEnums.EShape.CircleUsingInputDialog or CommonEnums.EShape.PolygonUsingInputDialog or
                    CommonEnums.EShape.EllipseUsingInputDialog or CommonEnums.EShape.ErrorTool or
                    CommonEnums.EShape.Point or CommonEnums.EShape.Oval or CommonEnums.EShape.RadiusSlot or
                    CommonEnums.EShape.CommonCutGuide or CommonEnums.EShape.CommonCutLeadGuide or
                    CommonEnums.EShape.CommonCutLeadDirectionGuide or CommonEnums.EShape.JoinTool or
                    CommonEnums.EShape.Square or CommonEnums.EShape.EquilateralTriangle or
                    CommonEnums.EShape.Triangle or CommonEnums.EShape.IrregularShape or CommonEnums.EShape.Image or
                    CommonEnums.EShape.TextMark:
                default:
                    {
                        LineParameter lineParameter = (LineParameter)idrawObject0.ShapeParam;
                        num = LineHelper.LineAngleR(lineParameter.StartPoint, lineParameter.EndPoint, 0.0);
                        goto case CommonEnums.EShape.Circle;
                    }
                case CommonEnums.EShape.Circle:
                    return ConversionHelper.RadiansToDegrees(num);
                case CommonEnums.EShape.Arc:
                case CommonEnums.EShape.Curve:
                    {
                        CurveParameter curveParameter = (CurveParameter)idrawObject0.ShapeParam;
                        return curveParameter.EndAngle - 90.0;
                    }
            }
        }

        public static void ConnectShapes(ref List<IDrawObject> list0)
        {
            ArrangeShapesInStartEndFormat(ref list0);
        }

        public static List<IDrawObject> ConvertCurveToArc(List<IDrawObject> list0)
        {
            ArgumentNullException.ThrowIfNull(list0);
            for (int i = 0; i < list0.Count; i++)
            {
                IDrawObject drawObject = list0[i];
                if (drawObject.ObjectType == CommonEnums.EShape.Curve)
                {
                    list0[i] = ArcHelper.ConvertCurveToArc((CurveTool)drawObject);
                }
            }
            return list0;
        }

        public static void ConvertCurveToArc(List<IDrawObject> list0, bool bool0)
        {
            if (!bool0)
            {
                _ = ConvertCurveToArc(list0);
                return;
            }
            ArgumentNullException.ThrowIfNull(list0);
            for (int i = 0; i < list0.Count; i++)
            {
                IDrawObject drawObject = list0[i];
                if (drawObject.ObjectType == CommonEnums.EShape.Curve)
                {
                    string id = drawObject.Id;
                    list0[i] = ArcHelper.ConvertCurveToArc((CurveTool)drawObject);
                    list0[i].Id = id;
                }
            }
        }

        public static List<IDrawObject> ConvertArcToCurve(List<IDrawObject> list0)
        {
            ArgumentNullException.ThrowIfNull(list0);
            for (int i = 0; i < list0.Count; i++)
            {
                IDrawObject drawObject = list0[i];
                if (drawObject.ObjectType == CommonEnums.EShape.Arc)
                {
                    list0[i] = ArcHelper.ConvertArcToCurve((ArcTool)drawObject);
                }
            }
            return list0;
        }

        public static void ConvertArcToCurve(List<IDrawObject> list0, bool bool0)
        {
            if (!bool0)
            {
                _ = ConvertArcToCurve(list0);
                return;
            }
            ArgumentNullException.ThrowIfNull(list0);
            for (int i = 0; i < list0.Count; i++)
            {
                IDrawObject drawObject = list0[i];
                if (drawObject.ObjectType == CommonEnums.EShape.Arc)
                {
                    string id = drawObject.Id;
                    list0[i] = ArcHelper.ConvertArcToCurve((ArcTool)drawObject);
                    list0[i].Id = id;
                }
            }
        }

        public static string CreateRandomColor()
        {
            DisplayColors palette = new(Configuration.GetConfiguration());
            HashSet<Color> reservedColors = [.. Enum.GetValues<CommonEnums.EDrawingColorType>().Select(palette.ColorFromEnum)];
            int rgb;
            Color color;
            do
            {
                rgb = RandomNumberGenerator.GetInt32(16777216);
                color = Color.FromUInt32(0xff000000u | (uint)rgb);
            }
            while (color != palette.BackgroundColor && reservedColors.Contains(color));
            return $"#FF{rgb:X6}";
        }

        public static string ConvertColotToHexString(System.Drawing.Color color0)
        {
            return "#" + color0.A.ToString("X2", CultureInfo.CurrentCulture) + color0.R.ToString("X2", CultureInfo.CurrentCulture) + color0.G.ToString("X2", CultureInfo.CurrentCulture) + color0.B.ToString("X2", CultureInfo.CurrentCulture);
        }

        public static List<IDrawObject> ConvertShapesToLinesAndCurvesToDraw(IReadOnlyList<IDrawObject> list0)
        {
            List<IDrawObject> list = [];
            ArgumentNullException.ThrowIfNull(list0);
            foreach (IDrawObject item in list0)
            {
                switch (item)
                {
                    case { ObjectType: CommonEnums.EShape.Curve }:
                        list.Add(item);
                        continue;
                    case { ObjectType: CommonEnums.EShape.Line }:
                        list.Add(item);
                        continue;
                    case { ObjectType: CommonEnums.EShape.Circle }:
                        list.Add(item);
                        continue;
                    case ArcTool arc when arc.ObjectType == CommonEnums.EShape.Arc:
                        {
                            ArcTool arcTool = arc;
                            list.Add(ShapeFactory.CreateShape(CommonEnums.EShape.Curve, new CurveParameter(arcTool.ArcParam.CenterPoint, arcTool.ArcParam.Radius, arcTool.ArcParam.StartPoint, arcTool.ArcParam.EndPoint, arcTool.ArcParam.Direction)
                            {
                                IsGenerated = arcTool.ArcParam.IsGenerated,
                                IsConvertedToNormal = arcTool.ArcParam.IsConvertedToNormal,
                                IsLastCut = arcTool.ArcParam.IsLastCut,
                                CutEdgeNotCutEdgeInfo = arcTool.ArcParam.CutEdgeNotCutEdgeInfo.Clone()
                            }));
                            continue;
                        }
                    case { ObjectType: CommonEnums.EShape.Rectangle }:
                        {
                            UnitPoint[] polylinePoints = item.GetPolylinePoints(isAllPoints: true);
                            list.AddRange(PolyLineTool.GetLines(polylinePoints, bool0: true));
                            continue;
                        }
                    case PolyLineTool polyLine when polyLine.ObjectType == CommonEnums.EShape.PolyLine:
                        {
                            UnitPoint[] array = polyLine.PolyLineParam.Points;
                            if (array.Length != 0)
                            {
                                if (array[0] == array[^1])
                                {
                                    List<UnitPoint> list3 = [.. array.Take(array.Length - 1).Distinct()];
                                    list3.Add(array[0]);
                                    array = [.. list3];
                                }
                                list.AddRange(PolyLineTool.GetLines(array));
                            }
                            continue;
                        }
                    case { ObjectType: CommonEnums.EShape.Polygon }:
                        {
                            List<UnitPoint> list2 = [.. item.GetPolylinePoints(isAllPoints: true)];
                            list2.Add(new UnitPoint(list2[0]));
                            list.AddRange(PolyLineTool.GetLines(list2));
                            continue;
                        }
                    default:
                        break;
                }
                UnitPoint[] polylinePoints2 = item.GetPolylinePoints(isAllPoints: true);
                if (polylinePoints2.Length != 0)
                {
                    if (polylinePoints2[0] == polylinePoints2[^1])
                    {
                        List<UnitPoint> list4 = [.. polylinePoints2.Take(polylinePoints2.Length - 1).Distinct()];
                        list4.Add(polylinePoints2[0]);
                        polylinePoints2 = [.. list4];
                    }
                    else
                    {
                        polylinePoints2 = [.. polylinePoints2.Distinct()];
                    }
                    list.AddRange(PolyLineTool.GetLines(polylinePoints2));
                }
            }
            return list;
        }

        public static ToolPathGeometryDrawingObjects GetToolPathGeometryDrawingObjects(IReadOnlyList<LeadPoint> list0, bool bool0, bool bool1, bool bool2)
        {
            ToolPathGeometryDrawingObjects toolPathGeometryDrawingObjects = new();
            try
            {
                ArgumentNullException.ThrowIfNull(list0);
                if (list0.Count <= 1)
                {
                    return toolPathGeometryDrawingObjects;
                }
                List<IDrawObject> list = [];
                List<IDrawObject> list2 = [];
                List<IDrawObject> list3 = [];
                List<IDrawObject> list4 = [];
                List<IDrawObject> list5 = [];
                List<IDrawObject> list6 = [];
                List<LeadPoint> list7 = FilterLeadPointsBySide(list0, bool0, bool1, bool2);
                for (int i = 1; i < list7.Count; i++)
                {
                    LeadPoint leadPoint = list7[i];
                    LeadPoint leadPoint2 = list7[i - 1];
                    UnitPoint empty = UnitPoint.Empty;
                    UnitPoint empty2 = UnitPoint.Empty;
                    empty = leadPoint2 is LastCutCloseShapeLeadPoint
                        ? GetLastCutLeadOutPoint(leadPoint2 as LastCutCloseShapeLeadPoint, bool0, bool1, bool2)
                        : leadPoint2 is CutEdgeNotCutEdgeCloseShapeLeadPoint
                            ? GetCutEdgeLeadOutPoint(leadPoint2 as CutEdgeNotCutEdgeCloseShapeLeadPoint, bool0, bool1, bool2)
                            : (leadPoint2 is not AutoOrderedCommonCutCloseShapeLeadPoint) ? GetLeadOutPoint(leadPoint2) : GetCommonCutLeadOutPoint(leadPoint2 as AutoOrderedCommonCutCloseShapeLeadPoint, bool0);
                    empty2 = leadPoint is LastCutCloseShapeLeadPoint
                        ? GetLastCutLeadInPoint(leadPoint as LastCutCloseShapeLeadPoint, bool0, bool1, bool2)
                        : leadPoint is CutEdgeNotCutEdgeCloseShapeLeadPoint
                            ? GetCutEdgeLeadInPoint(leadPoint as CutEdgeNotCutEdgeCloseShapeLeadPoint, bool0, bool1, bool2)
                            : (leadPoint is not AutoOrderedCommonCutCloseShapeLeadPoint) ? GetFirstLeadInPoint(leadPoint) : GetCommonCutLeadInPoint(leadPoint as AutoOrderedCommonCutCloseShapeLeadPoint, bool0);
                    if (leadPoint is BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint)
                    {
                        for (int j = 0; j < bevelCloseShapeLeadPoint.BevelLeadPoints.Count; j++)
                        {
                            if (j > 0)
                            {
                                empty2 = bevelCloseShapeLeadPoint.BevelLeadPoints[j].LeadInPoint;
                            }
                            list.Add(LineTool.GetLine(new LineParameter(empty, empty2)));
                            BevelLeadPoint bevelLeadPoint = bevelCloseShapeLeadPoint.BevelLeadPoints[j];
                            List<Tuple<IDrawObject, CommonEnums.EDrawingColorType>> source = [.. bevelLeadPoint.GetBevelLeadPointIDrawObjs()];
                            List<Tuple<IDrawObject, CommonEnums.EDrawingColorType>> list8 = [.. bevelLeadPoint.GetBevelLeadPointPiercingIDrawObjs()];
                            list.AddRange(from tuple_0 in source
                                          where tuple_0.Item2 == CommonEnums.EDrawingColorType.ToolPathColor
                                          select tuple_0.Item1);
                            list2.AddRange(from tuple_0 in source
                                           where tuple_0.Item2 == CommonEnums.EDrawingColorType.LeadInColor
                                           select tuple_0.Item1);
                            list3.AddRange(from tuple_0 in source
                                           where tuple_0.Item2 == CommonEnums.EDrawingColorType.LeadOutColor
                                           select tuple_0.Item1);
                            if (list8 != null && list8.Count > 0)
                            {
                                if (!bevelLeadPoint.IsBevelPiercing)
                                {
                                    list4.AddRange(from tuple_0 in list8
                                                   where tuple_0.Item2 == CommonEnums.EDrawingColorType.PiercingHoleColor
                                                   select tuple_0.Item1);
                                }
                                else
                                {
                                    list5.AddRange(from tuple_0 in list8
                                                   where tuple_0.Item2 == CommonEnums.EDrawingColorType.PiercingHoleColor
                                                   select tuple_0.Item1);
                                }
                                list6.AddRange(from tuple_0 in list8
                                               where tuple_0.Item2 == CommonEnums.EDrawingColorType.ZeroPiercingHoleColor
                                               select tuple_0.Item1);
                            }
                            empty = bevelCloseShapeLeadPoint.BevelLeadPoints[j].LeadOutPoint;
                        }
                        continue;
                    }
                    if (leadPoint is LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint)
                    {
                        for (int num = 0; num < lastCutCloseShapeLeadPoint.LastCutEdgeLeadPoints.Count; num++)
                        {
                            LastCutEdgeLeadPoint lastCutEdgeLeadPoint = lastCutCloseShapeLeadPoint.LastCutEdgeLeadPoints[num];
                            if ((lastCutEdgeLeadPoint.Type == BevelCuttingType.Side && !bool0) || (lastCutEdgeLeadPoint.Type == BevelCuttingType.Top && !bool1) || (lastCutEdgeLeadPoint.Type == BevelCuttingType.Bottom && !bool2))
                            {
                                continue;
                            }
                            if (num > 0)
                            {
                                empty2 = lastCutCloseShapeLeadPoint.LastCutEdgeLeadPoints[num].LeadInPoint;
                            }
                            list.Add(LineTool.GetLine(new LineParameter(empty, empty2)));
                            List<Tuple<IDrawObject, CommonEnums.EDrawingColorType>> source2 = [.. lastCutEdgeLeadPoint.GetLastCutEdgeLeadPointIDrawObjs()];
                            List<Tuple<IDrawObject, CommonEnums.EDrawingColorType>> list9 = [.. lastCutEdgeLeadPoint.GetLastcutEdgeLeadPointPiercingIDrawObjs()];
                            list.AddRange(from tuple_0 in source2
                                          where tuple_0.Item2 == CommonEnums.EDrawingColorType.ToolPathColor
                                          select tuple_0.Item1);
                            list2.AddRange(from tuple_0 in source2
                                           where tuple_0.Item2 == CommonEnums.EDrawingColorType.LeadInColor
                                           select tuple_0.Item1);
                            list3.AddRange(from tuple_0 in source2
                                           where tuple_0.Item2 == CommonEnums.EDrawingColorType.LeadOutColor
                                           select tuple_0.Item1);
                            if (list9 != null && list9.Count > 0)
                            {
                                if (!lastCutEdgeLeadPoint.IsBevelPiercing)
                                {
                                    list4.AddRange(from tuple_0 in list9
                                                   where tuple_0.Item2 == CommonEnums.EDrawingColorType.PiercingHoleColor
                                                   select tuple_0.Item1);
                                }
                                else
                                {
                                    list5.AddRange(from tuple_0 in list9
                                                   where tuple_0.Item2 == CommonEnums.EDrawingColorType.PiercingHoleColor
                                                   select tuple_0.Item1);
                                }
                                list6.AddRange(from tuple_0 in list9
                                               where tuple_0.Item2 == CommonEnums.EDrawingColorType.ZeroPiercingHoleColor
                                               select tuple_0.Item1);
                            }
                            empty = lastCutCloseShapeLeadPoint.LastCutEdgeLeadPoints[num].LeadOutPoint;
                        }
                        continue;
                    }
                    if (leadPoint is CutEdgeNotCutEdgeCloseShapeLeadPoint cutEdgeNotCutEdgeCloseShapeLeadPoint)
                    {
                        for (int num2 = 0; num2 < cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints.Count; num2++)
                        {
                            CutEdgeNotCutEdgeLeadPoint cutEdgeNotCutEdgeLeadPoint = cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints[num2];
                            if ((cutEdgeNotCutEdgeLeadPoint.Type == BevelCuttingType.Side && !bool0) || (cutEdgeNotCutEdgeLeadPoint.Type == BevelCuttingType.Top && !bool1) || (cutEdgeNotCutEdgeLeadPoint.Type == BevelCuttingType.Bottom && !bool2))
                            {
                                continue;
                            }
                            if (num2 > 0)
                            {
                                empty2 = cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints[num2].LeadInPoint;
                            }
                            list.Add(LineTool.GetLine(new LineParameter(empty, empty2)));
                            List<Tuple<IDrawObject, CommonEnums.EDrawingColorType>> source3 = [.. cutEdgeNotCutEdgeLeadPoint.GetCutEdgeNotCutEdgeLeadPointIDrawObjs()];
                            List<Tuple<IDrawObject, CommonEnums.EDrawingColorType>> list10 = [.. cutEdgeNotCutEdgeLeadPoint.GetCutEdgeNotCutEdgeLeadPointPiercingIDrawObjs()];
                            list.AddRange(from tuple_0 in source3
                                          where tuple_0.Item2 == CommonEnums.EDrawingColorType.ToolPathColor
                                          select tuple_0.Item1);
                            list2.AddRange(from tuple_0 in source3
                                           where tuple_0.Item2 == CommonEnums.EDrawingColorType.LeadInColor
                                           select tuple_0.Item1);
                            list3.AddRange(from tuple_0 in source3
                                           where tuple_0.Item2 == CommonEnums.EDrawingColorType.LeadOutColor
                                           select tuple_0.Item1);
                            if (list10 != null && list10.Count > 0)
                            {
                                if (!cutEdgeNotCutEdgeLeadPoint.IsBevelPiercing)
                                {
                                    list4.AddRange(from tuple_0 in list10
                                                   where tuple_0.Item2 == CommonEnums.EDrawingColorType.PiercingHoleColor
                                                   select tuple_0.Item1);
                                }
                                else
                                {
                                    list5.AddRange(from tuple_0 in list10
                                                   where tuple_0.Item2 == CommonEnums.EDrawingColorType.PiercingHoleColor
                                                   select tuple_0.Item1);
                                }
                                list6.AddRange(from tuple_0 in list10
                                               where tuple_0.Item2 == CommonEnums.EDrawingColorType.ZeroPiercingHoleColor
                                               select tuple_0.Item1);
                            }
                            empty = cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints[num2].LeadOutPoint;
                        }
                        continue;
                    }
                    if (leadPoint is AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint)
                    {
                        for (int num3 = 0; num3 < autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints.Count; num3++)
                        {
                            AutoOrderedCommonCutLeadPoint autoOrderedCommonCutLeadPoint = autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints[num3];
                            if (autoOrderedCommonCutLeadPoint.Type == BevelCuttingType.Side && !bool0)
                            {
                                continue;
                            }
                            if (num3 > 0)
                            {
                                empty2 = autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints[num3].LeadInPoint;
                            }
                            list.Add(LineTool.GetLine(new LineParameter(empty, empty2)));
                            List<Tuple<IDrawObject, CommonEnums.EDrawingColorType>> source4 = [.. autoOrderedCommonCutLeadPoint.GetCutEdgeNotCutEdgeLeadPointIDrawObjs()];
                            List<Tuple<IDrawObject, CommonEnums.EDrawingColorType>> list11 = [.. autoOrderedCommonCutLeadPoint.GetCutEdgeNotCutEdgeLeadPointPiercingIDrawObjs()];
                            list.AddRange(from tuple_0 in source4
                                          where tuple_0.Item2 == CommonEnums.EDrawingColorType.ToolPathColor
                                          select tuple_0.Item1);
                            list2.AddRange(from tuple_0 in source4
                                           where tuple_0.Item2 == CommonEnums.EDrawingColorType.LeadInColor
                                           select tuple_0.Item1);
                            list3.AddRange(from tuple_0 in source4
                                           where tuple_0.Item2 == CommonEnums.EDrawingColorType.LeadOutColor
                                           select tuple_0.Item1);
                            if (list11 != null && list11.Count > 0)
                            {
                                if (!autoOrderedCommonCutLeadPoint.IsBevelPiercing)
                                {
                                    list4.AddRange(from tuple_0 in list11
                                                   where tuple_0.Item2 == CommonEnums.EDrawingColorType.PiercingHoleColor
                                                   select tuple_0.Item1);
                                }
                                else
                                {
                                    list5.AddRange(from tuple_0 in list11
                                                   where tuple_0.Item2 == CommonEnums.EDrawingColorType.PiercingHoleColor
                                                   select tuple_0.Item1);
                                }
                                list6.AddRange(from tuple_0 in list11
                                               where tuple_0.Item2 == CommonEnums.EDrawingColorType.ZeroPiercingHoleColor
                                               select tuple_0.Item1);
                            }
                            empty = autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints[num3].LeadOutPoint;
                        }
                        continue;
                    }
                    list.Add(LineTool.GetLine(new LineParameter(empty, empty2)));
                    List<Tuple<IDrawObject, CommonEnums.EDrawingColorType>> source5 = [.. leadPoint.GetLeadPointIDrawObjs()];
                    List<Tuple<IDrawObject, CommonEnums.EDrawingColorType>> list12 = [.. leadPoint.GetLeadPointPiercingIDrawObjs()];
                    list.AddRange(from tuple_0 in source5
                                  where tuple_0.Item2 == CommonEnums.EDrawingColorType.ToolPathColor
                                  select tuple_0.Item1);
                    list2.AddRange(from tuple_0 in source5
                                   where tuple_0.Item2 == CommonEnums.EDrawingColorType.LeadInColor
                                   select tuple_0.Item1);
                    list3.AddRange(from tuple_0 in source5
                                   where tuple_0.Item2 == CommonEnums.EDrawingColorType.LeadOutColor
                                   select tuple_0.Item1);
                    if (list12 == null || list12.Count <= 0)
                    {
                        continue;
                    }
                    if (!leadPoint.IsBevelPiercing)
                    {
                        list4.AddRange(from tuple_0 in list12
                                       where tuple_0.Item2 == CommonEnums.EDrawingColorType.PiercingHoleColor
                                       select tuple_0.Item1);
                    }
                    else
                    {
                        list5.AddRange(from tuple_0 in list12
                                       where tuple_0.Item2 == CommonEnums.EDrawingColorType.PiercingHoleColor
                                       select tuple_0.Item1);
                    }
                    list6.AddRange(from tuple_0 in list12
                                   where tuple_0.Item2 == CommonEnums.EDrawingColorType.ZeroPiercingHoleColor
                                   select tuple_0.Item1);
                }
                toolPathGeometryDrawingObjects.ToolPathGeometry = list;
                toolPathGeometryDrawingObjects.LeadInDrawObjects = list2;
                toolPathGeometryDrawingObjects.LeadOutDrawObjects = list3;
                toolPathGeometryDrawingObjects.PiercingHoleDrawObjects = list4;
                toolPathGeometryDrawingObjects.BevelPiercingHoleDrawObjects = list5;
                toolPathGeometryDrawingObjects.ZeroLeadInPiercingHoleDrawObjects = list6;
            }
            catch (Exception exception_) when (ErrorPolicy.IsRecoverable(exception_))
            {
                ExceptionHelper.LogError(exception_);
            }
            return toolPathGeometryDrawingObjects;
        }

        public static void GetLeadInOutPointPair(LeadPoint leadPoint0, out UnitPoint unitPoint0, out UnitPoint unitPoint1)
        {
            ArgumentNullException.ThrowIfNull(leadPoint0);
            UnitPoint empty = leadPoint0 is LastCutCloseShapeLeadPoint
                ? GetLastCutLeadOutPoint(leadPoint0 as LastCutCloseShapeLeadPoint, bool_0: true, bool_1: true, bool_2: true)
                : leadPoint0 is CutEdgeNotCutEdgeCloseShapeLeadPoint
                    ? GetCutEdgeLeadOutPoint(leadPoint0 as CutEdgeNotCutEdgeCloseShapeLeadPoint, bool_0: true, bool_1: true, bool_2: true)
                    : (leadPoint0 is not AutoOrderedCommonCutCloseShapeLeadPoint) ? GetLeadOutPoint(leadPoint0) : GetCommonCutLeadOutPoint(leadPoint0 as AutoOrderedCommonCutCloseShapeLeadPoint, bool_0: true);

            UnitPoint empty2 = leadPoint0 is LastCutCloseShapeLeadPoint
                ? GetLastCutLeadInPoint(leadPoint0 as LastCutCloseShapeLeadPoint, bool_0: true, bool_1: true, bool_2: true)
                : leadPoint0 is CutEdgeNotCutEdgeCloseShapeLeadPoint
                    ? GetCutEdgeLeadInPoint(leadPoint0 as CutEdgeNotCutEdgeCloseShapeLeadPoint, bool_0: true, bool_1: true, bool_2: true)
                    : (leadPoint0 is not AutoOrderedCommonCutCloseShapeLeadPoint) ? GetFirstLeadInPoint(leadPoint0) : GetCommonCutLeadInPoint(leadPoint0 as AutoOrderedCommonCutCloseShapeLeadPoint, bool_0: true);
            unitPoint0 = empty;
            unitPoint1 = empty2;
        }

        private static List<LeadPoint> FilterLeadPointsBySide(IReadOnlyList<LeadPoint>? list_0, bool bool_0, bool bool_1, bool bool_2)
        {
            List<LeadPoint> list = [];
            if (list_0 != null && list_0.Count != 0)
            {
                list.Add(list_0[0]);
                for (int i = 1; i < list_0.Count; i++)
                {
                    LeadPoint leadPoint = list_0[i];
                    if (leadPoint is LastCutCloseShapeLeadPoint)
                    {
                        list.Add(leadPoint);
                    }
                    else if ((leadPoint.Type != BevelCuttingType.Side || bool_0) && (leadPoint.Type != BevelCuttingType.Top || bool_1) && (leadPoint.Type != BevelCuttingType.Bottom || bool_2))
                    {
                        list.Add(leadPoint);
                    }
                }
                return list;
            }
            return list;
        }

        private static UnitPoint GetFirstLeadInPoint(LeadPoint leadPoint_0)
        {
            UnitPoint empty = UnitPoint.Empty;
            return leadPoint_0 is BevelCloseShapeLeadPoint
                ? leadPoint_0 is not BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint
                    ? empty
                    : bevelCloseShapeLeadPoint.BevelLeadPoints != null && bevelCloseShapeLeadPoint.BevelLeadPoints.Count != 0
                    ? bevelCloseShapeLeadPoint.BevelLeadPoints.First().LeadInPoint
                    : empty
                : leadPoint_0 is MicroJointCloseShapeLeadPoint
                ? leadPoint_0 is not MicroJointCloseShapeLeadPoint microJointCloseShapeLeadPoint
                    ? empty
                    : microJointCloseShapeLeadPoint.MicroJointLeadPoints != null && microJointCloseShapeLeadPoint.MicroJointLeadPoints.Count != 0
                    ? microJointCloseShapeLeadPoint.MicroJointLeadPoints.First().LeadInPoint
                    : empty
                : leadPoint_0.LeadInPoint;
        }

        public static UnitPoint GetLeadOutPoint(LeadPoint leadPoint0)
        {
            ArgumentNullException.ThrowIfNull(leadPoint0);
            UnitPoint empty = UnitPoint.Empty;
            return leadPoint0 is BevelCloseShapeLeadPoint
                ? leadPoint0 is not BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint
                    ? empty
                    : bevelCloseShapeLeadPoint.BevelLeadPoints != null && bevelCloseShapeLeadPoint.BevelLeadPoints.Count != 0
                    ? bevelCloseShapeLeadPoint.BevelLeadPoints.Last().LeadOutPoint
                    : empty
                : leadPoint0 is MicroJointCloseShapeLeadPoint
                ? leadPoint0 is not MicroJointCloseShapeLeadPoint microJointCloseShapeLeadPoint
                    ? empty
                    : microJointCloseShapeLeadPoint.MicroJointLeadPoints != null && microJointCloseShapeLeadPoint.MicroJointLeadPoints.Count != 0
                    ? microJointCloseShapeLeadPoint.MicroJointLeadPoints.Last().LeadOutPoint
                    : empty
                : leadPoint0.LeadOutPoint;
        }

        private static UnitPoint GetLastCutLeadInPoint(LastCutCloseShapeLeadPoint? lastCutCloseShapeLeadPoint_0, bool bool_0, bool bool_1, bool bool_2)
        {
            UnitPoint empty = UnitPoint.Empty;
            if (lastCutCloseShapeLeadPoint_0 == null)
            {
                return empty;
            }
            if (lastCutCloseShapeLeadPoint_0.LastCutEdgeLeadPoints != null && lastCutCloseShapeLeadPoint_0.LastCutEdgeLeadPoints.Count != 0)
            {
                List<LeadPoint> list = [];
                foreach (LastCutEdgeLeadPoint lastCutEdgeLeadPoint in lastCutCloseShapeLeadPoint_0.LastCutEdgeLeadPoints)
                {
                    if ((lastCutEdgeLeadPoint.Type != BevelCuttingType.Side || bool_0) && (lastCutEdgeLeadPoint.Type != BevelCuttingType.Top || bool_1) && (lastCutEdgeLeadPoint.Type != BevelCuttingType.Bottom || bool_2))
                    {
                        list.Add(lastCutEdgeLeadPoint);
                    }
                }
                return list != null && list.Count != 0
                    ? list.First().LeadInPoint
                    : lastCutCloseShapeLeadPoint_0.LastCutEdgeLeadPoints.First().LeadInPoint;
            }
            return empty;
        }

        private static UnitPoint GetLastCutLeadOutPoint(LastCutCloseShapeLeadPoint? lastCutCloseShapeLeadPoint_0, bool bool_0, bool bool_1, bool bool_2)
        {
            UnitPoint empty = UnitPoint.Empty;
            if (lastCutCloseShapeLeadPoint_0 == null)
            {
                return empty;
            }
            if (lastCutCloseShapeLeadPoint_0.LastCutEdgeLeadPoints != null && lastCutCloseShapeLeadPoint_0.LastCutEdgeLeadPoints.Count != 0)
            {
                List<LeadPoint> list = [];
                foreach (LastCutEdgeLeadPoint lastCutEdgeLeadPoint in lastCutCloseShapeLeadPoint_0.LastCutEdgeLeadPoints)
                {
                    if ((lastCutEdgeLeadPoint.Type != BevelCuttingType.Side || bool_0) && (lastCutEdgeLeadPoint.Type != BevelCuttingType.Top || bool_1) && (lastCutEdgeLeadPoint.Type != BevelCuttingType.Bottom || bool_2))
                    {
                        list.Add(lastCutEdgeLeadPoint);
                    }
                }
                return list != null && list.Count != 0
                    ? list.Last().LeadOutPoint
                    : lastCutCloseShapeLeadPoint_0.LastCutEdgeLeadPoints.Last().LeadOutPoint;
            }
            return empty;
        }

        private static UnitPoint GetCutEdgeLeadInPoint(CutEdgeNotCutEdgeCloseShapeLeadPoint? cutEdgeNotCutEdgeCloseShapeLeadPoint_0, bool bool_0, bool bool_1, bool bool_2)
        {
            UnitPoint empty = UnitPoint.Empty;
            if (cutEdgeNotCutEdgeCloseShapeLeadPoint_0 == null)
            {
                return empty;
            }
            if (cutEdgeNotCutEdgeCloseShapeLeadPoint_0.CutEdgeNotCutEdgeLeadPoints != null && cutEdgeNotCutEdgeCloseShapeLeadPoint_0.CutEdgeNotCutEdgeLeadPoints.Count != 0)
            {
                List<LeadPoint> list = [];
                foreach (CutEdgeNotCutEdgeLeadPoint cutEdgeNotCutEdgeLeadPoint in cutEdgeNotCutEdgeCloseShapeLeadPoint_0.CutEdgeNotCutEdgeLeadPoints)
                {
                    if ((cutEdgeNotCutEdgeLeadPoint.Type != BevelCuttingType.Side || bool_0) && (cutEdgeNotCutEdgeLeadPoint.Type != BevelCuttingType.Top || bool_1) && (cutEdgeNotCutEdgeLeadPoint.Type != BevelCuttingType.Bottom || bool_2))
                    {
                        list.Add(cutEdgeNotCutEdgeLeadPoint);
                    }
                }
                return list != null && list.Count != 0
                    ? list.First().LeadInPoint
                    : cutEdgeNotCutEdgeCloseShapeLeadPoint_0.CutEdgeNotCutEdgeLeadPoints.First().LeadInPoint;
            }
            return empty;
        }

        private static UnitPoint GetCutEdgeLeadOutPoint(CutEdgeNotCutEdgeCloseShapeLeadPoint? cutEdgeNotCutEdgeCloseShapeLeadPoint_0, bool bool_0, bool bool_1, bool bool_2)
        {
            UnitPoint empty = UnitPoint.Empty;
            if (cutEdgeNotCutEdgeCloseShapeLeadPoint_0 == null)
            {
                return empty;
            }
            if (cutEdgeNotCutEdgeCloseShapeLeadPoint_0.CutEdgeNotCutEdgeLeadPoints != null && cutEdgeNotCutEdgeCloseShapeLeadPoint_0.CutEdgeNotCutEdgeLeadPoints.Count != 0)
            {
                List<LeadPoint> list = [];
                foreach (CutEdgeNotCutEdgeLeadPoint cutEdgeNotCutEdgeLeadPoint in cutEdgeNotCutEdgeCloseShapeLeadPoint_0.CutEdgeNotCutEdgeLeadPoints)
                {
                    if ((cutEdgeNotCutEdgeLeadPoint.Type != BevelCuttingType.Side || bool_0) && (cutEdgeNotCutEdgeLeadPoint.Type != BevelCuttingType.Top || bool_1) && (cutEdgeNotCutEdgeLeadPoint.Type != BevelCuttingType.Bottom || bool_2))
                    {
                        list.Add(cutEdgeNotCutEdgeLeadPoint);
                    }
                }
                return list != null && list.Count != 0
                    ? list.Last().LeadOutPoint
                    : cutEdgeNotCutEdgeCloseShapeLeadPoint_0.CutEdgeNotCutEdgeLeadPoints.Last().LeadOutPoint;
            }
            return empty;
        }

        private static UnitPoint GetCommonCutLeadInPoint(AutoOrderedCommonCutCloseShapeLeadPoint? autoOrderedCommonCutCloseShapeLeadPoint_0, bool bool_0)
        {
            UnitPoint empty = UnitPoint.Empty;
            if (autoOrderedCommonCutCloseShapeLeadPoint_0 == null)
            {
                return empty;
            }
            if (autoOrderedCommonCutCloseShapeLeadPoint_0.AutoOrderedCommonCutLeadPoints != null && autoOrderedCommonCutCloseShapeLeadPoint_0.AutoOrderedCommonCutLeadPoints.Count != 0)
            {
                List<LeadPoint> list = [];
                foreach (AutoOrderedCommonCutLeadPoint autoOrderedCommonCutLeadPoint in autoOrderedCommonCutCloseShapeLeadPoint_0.AutoOrderedCommonCutLeadPoints)
                {
                    if (autoOrderedCommonCutLeadPoint.Type != BevelCuttingType.Side || bool_0)
                    {
                        list.Add(autoOrderedCommonCutLeadPoint);
                    }
                }
                return list != null && list.Count != 0
                    ? list.First().LeadInPoint
                    : autoOrderedCommonCutCloseShapeLeadPoint_0.AutoOrderedCommonCutLeadPoints.First().LeadInPoint;
            }
            return empty;
        }

        private static UnitPoint GetCommonCutLeadOutPoint(AutoOrderedCommonCutCloseShapeLeadPoint? autoOrderedCommonCutCloseShapeLeadPoint_0, bool bool_0)
        {
            UnitPoint empty = UnitPoint.Empty;
            if (autoOrderedCommonCutCloseShapeLeadPoint_0 == null)
            {
                return empty;
            }
            if (autoOrderedCommonCutCloseShapeLeadPoint_0.AutoOrderedCommonCutLeadPoints != null && autoOrderedCommonCutCloseShapeLeadPoint_0.AutoOrderedCommonCutLeadPoints.Count != 0)
            {
                List<LeadPoint> list = [];
                foreach (AutoOrderedCommonCutLeadPoint autoOrderedCommonCutLeadPoint in autoOrderedCommonCutCloseShapeLeadPoint_0.AutoOrderedCommonCutLeadPoints)
                {
                    if (autoOrderedCommonCutLeadPoint.Type != BevelCuttingType.Side || bool_0)
                    {
                        list.Add(autoOrderedCommonCutLeadPoint);
                    }
                }
                return list != null && list.Count != 0
                    ? list.Last().LeadOutPoint
                    : autoOrderedCommonCutCloseShapeLeadPoint_0.AutoOrderedCommonCutLeadPoints.Last().LeadOutPoint;
            }
            return empty;
        }

        public static void BevelOffsetCloseShape(BevelCuttingType bevelCuttingType0, ref CloseShapeTool? closeShapeTool0, OffsetShape offsetShape0, bool bool0, bool bool1)
        {
            ArgumentNullException.ThrowIfNull(offsetShape0);
            _ = offsetShape0.OffsetBy;
            bool offsetInside = offsetShape0.OffsetInside;
            ArgumentNullException.ThrowIfNull(closeShapeTool0);
            _ = closeShapeTool0.IsOuterShape;
            if (closeShapeTool0.CloseShapeParam.DrawingObjects.Count == 1 && closeShapeTool0.CloseShapeParam.DrawingObjects[0].IsCloseShape && closeShapeTool0.CloseShapeParam.DrawingObjects[0].ObjectType != CommonEnums.EShape.Rectangle)
            {
                IBevel? bevel = closeShapeTool0.CloseShapeParam.DrawingObjects[0].ShapeParam.Bevel;
                if (bevel == null)
                {
                    closeShapeTool0 = null;
                    return;
                }
                switch (bevelCuttingType0)
                {
                    case BevelCuttingType.Top:
                        if (!bevel.OffsetTopBevel)
                        {
                            if (closeShapeTool0.CloseShapeParam.DrawingObjects[0].BevelObjects.TopBevelObject is { } topBevelObject)
                            {
                                topBevelObject.BevelOperationMode = CommonEnums.BevelOperationMode.Bevel;
                                topBevelObject.ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(bevel);
                            }
                            return;
                        }
                        break;
                    case BevelCuttingType.Bottom:
                        if (!bevel.OffsetBottomBevel)
                        {
                            if (closeShapeTool0.CloseShapeParam.DrawingObjects[0].BevelObjects.BottomBevelObject is { } bottomBevelObject)
                            {
                                bottomBevelObject.BevelOperationMode = CommonEnums.BevelOperationMode.Bevel;
                                bottomBevelObject.ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(bevel);
                            }
                            return;
                        }
                        break;
                    case BevelCuttingType.Side:
                    default:
                        break;
                }
                Configuration configuration = Configuration.GetConfiguration();
                double kerf = bevel.GetKerf(bevelCuttingType0, configuration.CuttingOffset, configuration.BevelSetting.CuttingAmperage, configuration.BevelSetting.WorkDistance, configuration, out double cuttingSpeed);
                IDrawObject? drawObject = closeShapeTool0.CloseShapeParam.DrawingObjects[0].Offset(kerf, offsetInside, closeShapeTool0);
                if (drawObject == null)
                {
                    closeShapeTool0 = null;
                    return;
                }
                bevel.FeedRate = cuttingSpeed;
                switch (bevelCuttingType0)
                {
                    case BevelCuttingType.Top:
                        bevel.TopOffsetValue = kerf;
                        closeShapeTool0.CloseShapeParam.DrawingObjects[0].BevelObjects.TopBevelObject = drawObject;
                        drawObject.BevelOperationMode = CommonEnums.BevelOperationMode.Bevel;
                        drawObject.ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(bevel);
                        bevel.OffsetTopBevel = false;
                        closeShapeTool0.IsTopBevelDirty = true;
                        break;
                    case BevelCuttingType.Bottom:
                        bevel.BottomOffsetValue = kerf;
                        closeShapeTool0.CloseShapeParam.DrawingObjects[0].BevelObjects.BottomBevelObject = drawObject;
                        drawObject.BevelOperationMode = CommonEnums.BevelOperationMode.Bevel;
                        drawObject.ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(bevel);
                        bevel.OffsetBottomBevel = false;
                        closeShapeTool0.IsBottomBevelDirty = true;
                        break;
                    case BevelCuttingType.Side:
                    default:
                        break;
                }
                return;
            }
            if (closeShapeTool0.CloseShapeParam.DrawingObjects.Count == 1 && (closeShapeTool0.CloseShapeParam.DrawingObjects[0].ObjectType == CommonEnums.EShape.Arc || closeShapeTool0.CloseShapeParam.DrawingObjects[0].ObjectType == CommonEnums.EShape.Curve))
            {
                IDrawObject drawObject2 = closeShapeTool0.CloseShapeParam.DrawingObjects[0];
                bool flag = false;
                if (drawObject2.ObjectType == CommonEnums.EShape.Arc)
                {
                    flag = ArcHelper.IsArcBecomeCircle((ArcTool)drawObject2);
                }
                else if (drawObject2.ObjectType == CommonEnums.EShape.Curve)
                {
                    flag = ArcHelper.IsCurveBecomeCircle((CurveTool)drawObject2);
                }
                if (flag)
                {
                    IBevel? bevel2 = closeShapeTool0.CloseShapeParam.DrawingObjects[0].ShapeParam.Bevel;
                    if (bevel2 == null)
                    {
                        closeShapeTool0 = null;
                        return;
                    }
                    switch (bevelCuttingType0)
                    {
                        case BevelCuttingType.Top:
                            if (!bevel2.OffsetTopBevel)
                            {
                                if (closeShapeTool0.CloseShapeParam.DrawingObjects[0].BevelObjects.TopBevelObject is { } topBevelObject)
                                {
                                    topBevelObject.BevelOperationMode = CommonEnums.BevelOperationMode.Bevel;
                                    topBevelObject.ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(bevel2);
                                }
                                return;
                            }
                            break;
                        case BevelCuttingType.Bottom:
                            if (!bevel2.OffsetBottomBevel)
                            {
                                if (closeShapeTool0.CloseShapeParam.DrawingObjects[0].BevelObjects.BottomBevelObject is { } bottomBevelObject)
                                {
                                    bottomBevelObject.BevelOperationMode = CommonEnums.BevelOperationMode.Bevel;
                                    bottomBevelObject.ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(bevel2);
                                }
                                return;
                            }
                            break;
                        case BevelCuttingType.Side:
                        default:
                            break;
                    }
                    Configuration configuration2 = Configuration.GetConfiguration();
                    double kerf2 = bevel2.GetKerf(bevelCuttingType0, configuration2.CuttingOffset, configuration2.BevelSetting.CuttingAmperage, configuration2.BevelSetting.WorkDistance, configuration2, out double cuttingSpeed2);
                    IDrawObject? drawObject3 = closeShapeTool0.CloseShapeParam.DrawingObjects[0].Offset(kerf2, offsetInside, closeShapeTool0);
                    if (drawObject3 == null)
                    {
                        closeShapeTool0 = null;
                        return;
                    }
                    bevel2.FeedRate = cuttingSpeed2;
                    switch (bevelCuttingType0)
                    {
                        case BevelCuttingType.Top:
                            bevel2.TopOffsetValue = kerf2;
                            closeShapeTool0.CloseShapeParam.DrawingObjects[0].BevelObjects.TopBevelObject = drawObject3;
                            drawObject3.BevelOperationMode = CommonEnums.BevelOperationMode.Bevel;
                            drawObject3.ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(bevel2);
                            bevel2.OffsetTopBevel = false;
                            closeShapeTool0.IsTopBevelDirty = true;
                            break;
                        case BevelCuttingType.Bottom:
                            bevel2.BottomOffsetValue = kerf2;
                            closeShapeTool0.CloseShapeParam.DrawingObjects[0].BevelObjects.BottomBevelObject = drawObject3;
                            drawObject3.BevelOperationMode = CommonEnums.BevelOperationMode.Bevel;
                            drawObject3.ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(bevel2);
                            bevel2.OffsetBottomBevel = false;
                            closeShapeTool0.IsBottomBevelDirty = true;
                            break;
                        case BevelCuttingType.Side:
                        default:
                            break;
                    }
                    return;
                }
            }
            bool bool_2 = false;
            bool bool_3 = false;
            if (bool0)
            {
                bool1 = false;
            }
            if (bool1)
            {
                bool1 = !GeneratedCurveAddRemoveHelper.ShouldRemoveTransitionsForBevel(bevelCuttingType0, closeShapeTool0.IsOuterShape);
            }
            List<IDrawObject>? list = OffsetBevelContour(bevelCuttingType0, offsetShape0, closeShapeTool0, bool0, ref bool_2, ref bool_3, bool1);
            if (list == null)
            {
                closeShapeTool0 = null;
                return;
            }
            closeShapeTool0.CloseShapeParam.DrawingObjects = list;
            closeShapeTool0.IsTopBevelDirty = bool_2;
            closeShapeTool0.IsBottomBevelDirty = bool_3;
        }

        private static List<IDrawObject>? OffsetBevelContour(BevelCuttingType bevelCuttingType_0, OffsetShape offsetShape_0, CloseShapeTool closeShapeTool_0, bool bool_0, ref bool bool_1, ref bool bool_2, bool bool_3)
        {
            bool flag = false;
            Dictionary<string, string> dictionary = [];
            _ = new Dictionary<IDrawObject, List<IDrawObject>>();
            IDrawObject? drawObject = null;
            IDrawObject? drawObject2 = null;
            List<IDrawObject> list = [];
            List<IDrawObject> list_ = closeShapeTool_0.CloseShapeParam.DrawingObjects.CloneWithSameId();
            list_ = RemoveVerySmallObjects(list_);
            List<IDrawObject> list_2 = [];
            for (int i = 0; i < list_.Count; i++)
            {
                string id = list_[i].Id;
                string id2 = list_[i].Id;
                IDrawObject drawObject3 = list_[i];
                switch (drawObject3.ObjectType)
                {
                    case CommonEnums.EShape.Spline:
                        {
                            UnitPoint[] polylinePoints2 = drawObject3.GetPolylinePoints(isAllPoints: true);
                            if (polylinePoints2[0] == polylinePoints2[^1])
                            {
                                List<UnitPoint> list3 = [.. polylinePoints2.Take(polylinePoints2.Length - 1).Distinct()];
                                list3.Add(polylinePoints2[0]);
                                polylinePoints2 = [.. list3];
                            }
                            else
                            {
                                polylinePoints2 = [.. polylinePoints2.Distinct()];
                            }
                            List<UnitPoint> list4 = DouglasPeucker.DouglasPeuckerReduction([.. polylinePoints2], 0.001);
                            polylinePoints2 = [.. list4];
                            list_2.AddRange(SplineTool.GetLines(polylinePoints2));
                            break;
                        }
                    case CommonEnums.EShape.Arc:
                        {
                            ArcTool arcTool = (ArcTool)drawObject3;
                            if (arcTool.ArcParam.SweepAngle < 0.001)
                            {
                                break;
                            }
                            CurveTool curveTool = ArcHelper.ConvertArcToCurve(arcTool);
                            AssignExistingObjectId(drawObject3, curveTool);
                            drawObject3 = curveTool;
                            id2 = drawObject3.Id;
                            goto default;
                        }
                    case CommonEnums.EShape.Line or CommonEnums.EShape.Circle or CommonEnums.EShape.Ellipse or
                        CommonEnums.EShape.Polygon or CommonEnums.EShape.Text or CommonEnums.EShape.ClosedShape or
                        CommonEnums.EShape.LeadInLeadOut or CommonEnums.EShape.CAMShape or
                        CommonEnums.EShape.CuttingTool or CommonEnums.EShape.Arc2 or CommonEnums.EShape.Arc3 or
                        CommonEnums.EShape.BezierCurve or CommonEnums.EShape.PolyBezierCurve or
                        CommonEnums.EShape.Remnant or CommonEnums.EShape.Curve or CommonEnums.EShape.Dimension or
                        CommonEnums.EShape.Insert or CommonEnums.EShape.MText or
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
                        list_2.Add(drawObject3);
                        dictionary.Add(id, id2);
                        break;
                    case CommonEnums.EShape.Rectangle:
                    case CommonEnums.EShape.PolyLine:
                        {
                            UnitPoint[] polylinePoints = drawObject3.GetPolylinePoints(isAllPoints: true);
                            if (polylinePoints[0] == polylinePoints[^1])
                            {
                                List<UnitPoint> list2 = [.. polylinePoints.Take(polylinePoints.Length - 1).Distinct()];
                                list2.Add(polylinePoints[0]);
                                polylinePoints = [.. list2];
                            }
                            else
                            {
                                polylinePoints = [.. polylinePoints.Distinct()];
                            }
                            list_2.AddRange(PolyLineTool.GetLines(polylinePoints));
                            break;
                        }
                }
            }
            ArrangeShapesInStartEndFormat(ref list_2);
            CommonEnums.EArc3PDirection direction = GetDirection(list_2);
            bool flag2 = !closeShapeTool_0.IsOuterShape;
            if (bevelCuttingType_0 == BevelCuttingType.Top)
            {
                flag2 = closeShapeTool_0.IsOuterShape;
            }
            if (flag2)
            {
                direction = CommonEnums.EArc3PDirection.kCCW;
                list_2 = ArrangeShapesInContinuousOrder(list_2, CommonEnums.EArc3PDirection.kCCW);
            }
            else
            {
                direction = CommonEnums.EArc3PDirection.kCW;
                list_2 = ArrangeShapesInContinuousOrder(list_2, CommonEnums.EArc3PDirection.kCW);
            }
            SteelsFab.CadCam.Shared.Graphics.Geometry.RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(list_2);
            IReadOnlyList<int> indicesRectangleLineCurveIntersectionOnly = GetIndicesRectangleLineCurveIntersectionOnly(boundingRectangle, list_2, bool0: true);
            if (indicesRectangleLineCurveIntersectionOnly.Count > 0 && indicesRectangleLineCurveIntersectionOnly[0] != 0)
            {
                int num = indicesRectangleLineCurveIntersectionOnly[0];
                List<IDrawObject> list5 = [];
                for (int j = 0; j < num; j++)
                {
                    IDrawObject drawObject4 = list_2[0].Clone();
                    AssignExistingObjectId(list_2[0], drawObject4);
                    list5.Add(drawObject4);
                    list_2.RemoveAt(0);
                }
                list_2.AddRange(list5);
            }
            List<IDrawObject> list6 = [.. list_2.CloneWithSameId()];
            bool isOuterShape = closeShapeTool_0.IsOuterShape;
            CloseShapeTool closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes([.. list_2])
                ?? throw new LeadPointFailedException();
            closeShapeTool.IsOuterShape = isOuterShape;
            Configuration configuration = Configuration.GetConfiguration();
            double cuttingAmperage = configuration.BevelSetting.CuttingAmperage;
            double workDistance = configuration.BevelSetting.WorkDistance;
            double cuttingSpeed = 0.0;
            List<int> list7 = [];
            bool flag3 = false;
            int num2 = 0;
            List<IDrawObject> list_3;
            while (true)
            {
                if (num2 < list_2.Count)
                {
                    if (list_2[num2].ShapeParam.IsGeneratedOrReplacementObjectOrConvertedToNormal())
                    {
                        list7.Add(num2);
                    }
                    double num3 = 0.0;
                    IBevel? bevel = list_2[num2].ShapeParam.Bevel;
                    if (bevel != null)
                    {
                        switch (bevelCuttingType_0)
                        {
                            case BevelCuttingType.Top:
                                if (!bevel.OffsetTopBevel)
                                {
                                    if (list_2[num2].BevelObjects.TopBevelObject is { } bevelSegment)
                                    {
                                        IDrawObject drawObject6 = OrientExistingBevelSegment(bevelSegment, list_2[num2], list6, num2);
                                        drawObject6.ShapeParam.IsConvertedToNormal = list_2[num2].ShapeParam.IsConvertedToNormal;
                                        drawObject6.ShapeParam.IsGenerated = list_2[num2].ShapeParam.IsGenerated;
                                        drawObject6.ShapeParam.IsLastCut = list_2[num2].ShapeParam.IsLastCut;
                                        AssignExistingObjectId(list_2[num2], drawObject6);
                                        list_2[num2] = drawObject6;
                                        list_2[num2].BevelOperationMode = CommonEnums.BevelOperationMode.Bevel;
                                    }
                                    goto IL_0d63;
                                }
                                if (bevel.TopAngle == 0.0 || bevel.TopHeight == 0.0)
                                {
                                    list_2[num2].BevelOperationMode = CommonEnums.BevelOperationMode.Normal;
                                    if (list_2[num2].BevelObjects != null && list_2[num2].BevelObjects.TopBevelObject != null)
                                    {
                                        list_2[num2].BevelObjects.TopBevelObject = null;
                                        list_2[num2].BevelObjects.TopBevelAttachedObjects = [];
                                        flag = true;
                                    }
                                    goto IL_0d63;
                                }
                                break;
                            case BevelCuttingType.Bottom:
                                if (!bevel.OffsetBottomBevel)
                                {
                                    if (list_2[num2].BevelObjects.BottomBevelObject is { } bevelSegment)
                                    {
                                        IDrawObject drawObject5 = OrientExistingBevelSegment(bevelSegment, list_2[num2], list6, num2);
                                        drawObject5.ShapeParam.IsConvertedToNormal = list_2[num2].ShapeParam.IsConvertedToNormal;
                                        drawObject5.ShapeParam.IsGenerated = list_2[num2].ShapeParam.IsGenerated;
                                        drawObject5.ShapeParam.IsLastCut = list_2[num2].ShapeParam.IsLastCut;
                                        drawObject5.ShapeParam.CutEdgeNotCutEdgeInfo = list_2[num2].ShapeParam.CutEdgeNotCutEdgeInfo.Clone();
                                        AssignExistingObjectId(list_2[num2], drawObject5);
                                        list_2[num2] = drawObject5;
                                        list_2[num2].BevelOperationMode = CommonEnums.BevelOperationMode.Bevel;
                                    }
                                    goto IL_0d63;
                                }
                                if (bevel.BottomAngle == 0.0 || bevel.BottomHeight == 0.0)
                                {
                                    list_2[num2].BevelOperationMode = CommonEnums.BevelOperationMode.Normal;
                                    if (list_2[num2].BevelObjects != null && list_2[num2].BevelObjects.BottomBevelObject != null)
                                    {
                                        list_2[num2].BevelObjects.BottomBevelObject = null;
                                        list_2[num2].BevelObjects.BottomBevelAttachedObjects = [];
                                        flag = true;
                                    }
                                    goto IL_0d63;
                                }
                                break;
                            case BevelCuttingType.Side:
                            default:
                                break;
                        }
                        num3 = bevel.GetKerf(bevelCuttingType_0, configuration.CuttingOffset, cuttingAmperage, workDistance, configuration, out cuttingSpeed, out double calculatedOffset);
                        bevel.FeedRate = cuttingSpeed;
                        switch (bevelCuttingType_0)
                        {
                            case BevelCuttingType.Top:
                                bevel.TopOffsetValue = num3;
                                break;
                            case BevelCuttingType.Bottom:
                                bevel.BottomOffsetValue = num3;
                                break;
                            case BevelCuttingType.Side:
                            default:
                                break;
                        }
                        if (!(calculatedOffset > 0.0))
                        {
                            break;
                        }
                        flag = true;
                        bool isConvertedToNormal = list_2[num2].ShapeParam.IsConvertedToNormal;
                        bool isReplacementObject = list_2[num2].ShapeParam.IsReplacementObject;
                        bool isLastCut = list_2[num2].ShapeParam.IsLastCut;
                        bool offsetInside = offsetShape_0.OffsetInside;
                        if (num3 < 0.0)
                        {
                            num3 = 0.0 - num3;
                            if (!flag3)
                            {
                                flag3 = true;
                                offsetShape_0.OffsetInside = !offsetInside;
                            }
                        }
                        switch (list_2[num2].ObjectType)
                        {
                            case CommonEnums.EShape.Curve:
                                {
                                    CurveParameter curveParameter_ = (CurveParameter)list_2[num2].ShapeParam;
                                    curveParameter_ = OffsetHelper.OffsetCurve(curveParameter_, num3, offsetShape_0.OffsetInside, direction);
                                    curveParameter_.IsGenerated = list_2[num2].ShapeParam.IsGenerated;
                                    if (curveParameter_.Radius > 0.0)
                                    {
                                        list_2[num2].ShapeParam = curveParameter_;
                                        list_2[num2].BevelOperationMode = CommonEnums.BevelOperationMode.Bevel;
                                        list_2[num2].ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(bevel);
                                        list_2[num2].ShapeParam.IsConvertedToNormal = isConvertedToNormal;
                                        list_2[num2].ShapeParam.IsReplacementObject = isReplacementObject;
                                        list_2[num2].ShapeParam.IsLastCut = isLastCut;
                                        break;
                                    }
                                    _ = list6[num2].ShapeParam;
                                    LineTool tangentLineAtBisectorAngle = ArcHelper.GetTangentLineAtBisectorAngle((CurveTool)list6[num2]);
                                    tangentLineAtBisectorAngle.FamilyId = list6[num2].FamilyId;
                                    AssignExistingObjectId(list6[num2], tangentLineAtBisectorAngle);
                                    list_2[num2] = tangentLineAtBisectorAngle;
                                    IDrawObject drawObject7 = tangentLineAtBisectorAngle.Clone();
                                    AssignExistingObjectId(tangentLineAtBisectorAngle, drawObject7);
                                    list6[num2] = drawObject7;
                                    list_2[num2].ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(bevel);
                                    list_2[num2].BevelOperationMode = CommonEnums.BevelOperationMode.Bevel;
                                    list_2[num2].ShapeParam.IsConvertedToNormal = isConvertedToNormal;
                                    list_2[num2].ShapeParam.IsReplacementObject = isReplacementObject;
                                    list_2[num2].ShapeParam.IsLastCut = isLastCut;
                                    if (list7.Contains(num2))
                                    {
                                        _ = list7.Remove(num2);
                                    }
                                    num2--;
                                    break;
                                }
                            case CommonEnums.EShape.Line:
                                list_2[num2].ShapeParam = OffsetHelper.OffsetLine((LineParameter)list_2[num2].ShapeParam, num3, offsetShape_0.OffsetInside, closeShapeTool);
                                list_2[num2].BevelOperationMode = CommonEnums.BevelOperationMode.Bevel;
                                list_2[num2].ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(bevel);
                                list_2[num2].ShapeParam.IsConvertedToNormal = isConvertedToNormal;
                                list_2[num2].ShapeParam.IsReplacementObject = isReplacementObject;
                                list_2[num2].ShapeParam.IsLastCut = isLastCut;
                                list_2[num2] = OneBlastingHelper.Smethod15(list_2[num2], list6);
                                break;
                            case CommonEnums.EShape.Circle or CommonEnums.EShape.Arc or
                                CommonEnums.EShape.Rectangle or CommonEnums.EShape.Ellipse or
                                CommonEnums.EShape.PolyLine or CommonEnums.EShape.Polygon or
                                CommonEnums.EShape.Text or CommonEnums.EShape.ClosedShape or
                                CommonEnums.EShape.LeadInLeadOut or CommonEnums.EShape.CAMShape or
                                CommonEnums.EShape.CuttingTool or CommonEnums.EShape.Arc2 or
                                CommonEnums.EShape.Arc3 or CommonEnums.EShape.BezierCurve or
                                CommonEnums.EShape.PolyBezierCurve or CommonEnums.EShape.Remnant or
                                CommonEnums.EShape.Dimension or CommonEnums.EShape.Insert or
                                CommonEnums.EShape.Spline or CommonEnums.EShape.MText or
                                CommonEnums.EShape.RectangleUsingHeightWidth or
                                CommonEnums.EShape.RectangleUsingStartPointEndPoint or
                                CommonEnums.EShape.LineUsingInputDialog or
                                CommonEnums.EShape.CircleUsingInputDialog or
                                CommonEnums.EShape.PolygonUsingInputDialog or
                                CommonEnums.EShape.EllipseUsingInputDialog or CommonEnums.EShape.ErrorTool or
                                CommonEnums.EShape.Point or CommonEnums.EShape.Oval or
                                CommonEnums.EShape.RadiusSlot or CommonEnums.EShape.CommonCutGuide or
                                CommonEnums.EShape.CommonCutLeadGuide or
                                CommonEnums.EShape.CommonCutLeadDirectionGuide or CommonEnums.EShape.JoinTool or
                                CommonEnums.EShape.Square or CommonEnums.EShape.EquilateralTriangle or
                                CommonEnums.EShape.Triangle or CommonEnums.EShape.IrregularShape or
                                CommonEnums.EShape.Image or CommonEnums.EShape.TextMark:
                            default:
                                break;
                        }
                    }
                    goto IL_0d63;
                }
                if ((bevelCuttingType_0 == BevelCuttingType.Top && closeShapeTool_0.IsOuterShape) || (bevelCuttingType_0 == BevelCuttingType.Bottom && !closeShapeTool_0.IsOuterShape))
                {
                    list7.Reverse();
                    foreach (int item in list7)
                    {
                        list_2.RemoveAt(item);
                        list6.RemoveAt(item);
                    }
                }
                if (list_2.Count < 2)
                {
                    return null;
                }
                if (list_2.Count == 2)
                {
                    IDrawObject drawObject8 = list_2[0];
                    IDrawObject drawObject9 = list_2[1];
                    if (drawObject8.ObjectType == CommonEnums.EShape.Line && drawObject9.ObjectType == CommonEnums.EShape.Line)
                    {
                        return null;
                    }
                }
                _ = list_2.RemoveAll(drawObject26 => drawObject26 == null);
                list_3 = [];
                if (list_2.Count == 1)
                {
                    list_3.AddRange(list_2);
                    if (list_3 != null && list_3.Count != 0)
                    {
                        IDrawObject? drawObject10 = closeShapeTool_0.CloseShapeParam.DrawingObjects.FirstOrDefault(drawObject26 => drawObject26.Id == list_3.First().Id);
                        if (drawObject10 != null)
                        {
                            OrderShape(drawObject10, list_3.First());
                        }
                        for (int num4 = 0; num4 < list_3.Count; num4++)
                        {
                            IDrawObject drawObject11 = list_3[num4];
                            if (drawObject11.ObjectType == CommonEnums.EShape.Curve)
                            {
                                CurveParameter curveParameter = (CurveParameter)drawObject11.ShapeParam;
                                if (curveParameter.Direction == CommonEnums.EArc3PDirection.kCW)
                                {
                                    curveParameter.ChangeParameterOrder();
                                }
                                ArcTool arcTool2 = ArcHelper.ConvertCurveToArc((CurveTool)drawObject11);
                                AssignExistingObjectId(drawObject11, arcTool2);
                                list_3[num4] = arcTool2;
                            }
                        }
                        if (flag)
                        {
                            switch (bevelCuttingType_0)
                            {
                                case BevelCuttingType.Top:
                                    closeShapeTool_0.IsTopBevelDirty = true;
                                    bool_1 = true;
                                    break;
                                case BevelCuttingType.Bottom:
                                    closeShapeTool_0.IsBottomBevelDirty = true;
                                    bool_2 = true;
                                    break;
                                case BevelCuttingType.Side:
                                default:
                                    break;
                            }
                        }
                        using (List<IDrawObject>.Enumerator enumerator2 = list_3.GetEnumerator())
                        {
                            while (enumerator2.MoveNext())
                            {
                                Func<KeyValuePair<string, string>, bool>? func = null;
                                IDrawObject idrawObject_0 = enumerator2.Current;
                                func = keyValuePair => keyValuePair.Value == idrawObject_0.Id;
                                KeyValuePair<string, string> keyValuePair_0 = dictionary.FirstOrDefault(func);
                                if (keyValuePair_0.Key == null)
                                {
                                    continue;
                                }
                                IDrawObject? drawObject12 = closeShapeTool_0.CloseShapeParam.DrawingObjects.FirstOrDefault(drawObject26 => drawObject26.Id == keyValuePair_0.Key);
                                if (drawObject12 == null)
                                {
                                    continue;
                                }
                                switch (bevelCuttingType_0)
                                {
                                    case BevelCuttingType.Top:
                                        if (flag && drawObject12.ShapeParam.Bevel != null)
                                        {
                                            drawObject12.ShapeParam.Bevel.OffsetTopBevel = false;
                                        }
                                        drawObject12.BevelObjects.TopBevelObject = idrawObject_0;
                                        break;
                                    case BevelCuttingType.Bottom:
                                        if (flag && drawObject12.ShapeParam.Bevel != null)
                                        {
                                            drawObject12.ShapeParam.Bevel.OffsetBottomBevel = false;
                                        }
                                        drawObject12.BevelObjects.BottomBevelObject = idrawObject_0;
                                        break;
                                    case BevelCuttingType.Side:
                                    default:
                                        break;
                                }
                            }
                        }
                        return closeShapeTool_0.CloseShapeParam.DrawingObjects;
                    }
                    return null;
                }
                if (bool_0 && flag)
                {
                    IDrawObject? drawObject13 = null;
                    List<IDrawObject>? list8 = null;
                    bool bool_4 = !closeShapeTool_0.IsOuterShape;
                    IDrawObject? drawObject14 = list6.FirstOrDefault(drawObject26 => drawObject26.ShapeParam.Bevel != null);
                    if (drawObject14 == null)
                    {
                        return null;
                    }
                    IBevel? bevel2 = drawObject14.ShapeParam.Bevel
                        ?? throw new InvalidOperationException("A bevel shape must keep its bevel parameters.");
                    double kerf = bevel2.GetKerf(bevelCuttingType_0, configuration.CuttingOffset, cuttingAmperage, workDistance, configuration, out cuttingSpeed, out double calculatedOffset2);
                    for (int num5 = 0; num5 < list_2.Count; num5++)
                    {
                        int num6 = (num5 + 1) % list_2.Count;
                        IDrawObject drawObject15 = list_2[num5];
                        IDrawObject drawObject16 = list_2[num6];
                        if (calculatedOffset2 <= 0.0)
                        {
                            continue;
                        }
                        if (drawObject15.ObjectType == CommonEnums.EShape.Line && drawObject16.ObjectType == CommonEnums.EShape.Line)
                        {
                            LineTool lineTool5 = drawObject15.Clone() as LineTool
                                ?? throw new InvalidOperationException("A line object must clone as a line.");
                            AssignExistingObjectId(drawObject15, lineTool5);
                            LineTool lineTool6 = drawObject16.Clone() as LineTool
                                ?? throw new InvalidOperationException("A line object must clone as a line.");
                            AssignExistingObjectId(drawObject16, lineTool6);
                            LineParameter lineParameter = (LineParameter)list6[num5].ShapeParam;
                            list8 = MeetBevelLines(lineTool5, lineTool6, kerf, bool_4, lineParameter.EndPoint, direction);
                        }
                        else if (drawObject15.ObjectType == CommonEnums.EShape.Line && drawObject16.ObjectType == CommonEnums.EShape.Curve)
                        {
                            LineTool lineTool7 = drawObject15.Clone() as LineTool
                                ?? throw new InvalidOperationException("A line object must clone as a line.");
                            AssignExistingObjectId(drawObject15, lineTool7);
                            CurveTool curveTool10 = drawObject16.Clone() as CurveTool
                                ?? throw new InvalidOperationException("A curve object must clone as a curve.");
                            AssignExistingObjectId(drawObject16, curveTool10);
                            LineParameter lineParameter2 = (LineParameter)list6[num5].ShapeParam;
                            list8 = MeetBevelLineCurve(lineTool7, curveTool10, kerf, bool_4, lineParameter2.EndPoint, direction);
                        }
                        else if (drawObject15.ObjectType == CommonEnums.EShape.Curve && drawObject16.ObjectType == CommonEnums.EShape.Line)
                        {
                            CurveTool curveTool11 = drawObject15.Clone() as CurveTool
                                ?? throw new InvalidOperationException("A curve object must clone as a curve.");
                            AssignExistingObjectId(drawObject15, curveTool11);
                            LineTool lineTool8 = drawObject16.Clone() as LineTool
                                ?? throw new InvalidOperationException("A line object must clone as a line.");
                            AssignExistingObjectId(drawObject16, lineTool8);
                            CurveParameter curveParameter2 = (CurveParameter)list6[num5].ShapeParam;
                            list8 = MeetBevelCurveLine(drawObject13 as CurveTool ?? curveTool11, lineTool8, kerf, bool_4, curveParameter2.EndPoint, direction);
                        }
                        else if (drawObject15.ObjectType == CommonEnums.EShape.Curve && drawObject16.ObjectType == CommonEnums.EShape.Curve)
                        {
                            CurveTool curveTool12 = drawObject15.Clone() as CurveTool
                                ?? throw new InvalidOperationException("A curve object must clone as a curve.");
                            AssignExistingObjectId(drawObject15, curveTool12);
                            CurveTool curveTool13 = drawObject16.Clone() as CurveTool
                                ?? throw new InvalidOperationException("A curve object must clone as a curve.");
                            AssignExistingObjectId(drawObject16, curveTool13);
                            CurveParameter curveParameter3 = (CurveParameter)list6[num5].ShapeParam;
                            list8 = MeetBevelCurveCurve(curveTool12, curveTool13, kerf, bool_4, curveParameter3.EndPoint, direction);
                        }
                        else if (drawObject15.ObjectType == CommonEnums.EShape.Circle && drawObject16.ObjectType == CommonEnums.EShape.Circle)
                        {
                            list8 ??= [];
                            list8.Add(drawObject15);
                            list8.Add(drawObject16);
                        }
                        if (!list8.IsNullOrEmpty())
                        {
                            for (int num7 = 0; num7 < list8.Count; num7++)
                            {
                                IDrawObject drawObject17 = list8[num7];
                                if (drawObject17.ShapeParam.Bevel == null)
                                {
                                    drawObject17.ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(bevel2);
                                }
                            }
                            if (num5 > 0)
                            {
                                IDrawObject previousDrawObject = drawObject13
                                    ?? throw new InvalidOperationException("The previous offset segment must exist.");
                                UnitPoint[] array = list8[0].ShapeParam.Points;
                                if (drawObject15 is { ObjectType: CommonEnums.EShape.Curve, ShapeParam: CurveParameter { Direction: CommonEnums.EArc3PDirection.kCW } })
                                {
                                    array =
                                    [
                                        previousDrawObject.ShapeParam.Points[2],
                                        array[1],
                                        array[0]
                                    ];
                                }
                                else
                                {
                                    ref UnitPoint reference = ref array[0];
                                    reference = previousDrawObject.ShapeParam.Points[0];
                                }
                                list8[0].ShapeParam.Points = array;
                            }
                            if (list8.Count == 2)
                            {
                                list_3.Add(list8[0]);
                            }
                            else if (list8.Count > 2)
                            {
                                for (int num8 = 0; num8 < list8.Count - 1; num8++)
                                {
                                    list_3.Add(list8[num8]);
                                }
                            }
                            drawObject13 = list8.Last();
                            if (num6 == 0)
                            {
                                IDrawObject drawObject18 = list_3.First();
                                UnitPoint[] array2 = drawObject18.ShapeParam.Points;
                                if (drawObject18 is { ObjectType: CommonEnums.EShape.Curve, ShapeParam: CurveParameter { Direction: CommonEnums.EArc3PDirection.kCW } })
                                {
                                    array2 =
                                    [
                                        drawObject13.ShapeParam.Points[2],
                                        array2[1],
                                        array2[0]
                                    ];
                                }
                                else
                                {
                                    ref UnitPoint reference2 = ref array2[0];
                                    reference2 = drawObject13.ShapeParam.Points[0];
                                }
                                drawObject18.ShapeParam.Points = array2;
                            }
                            continue;
                        }
                        return null;
                    }
                    ResolveLoops(ref list_3);
                    if (list_3 != null && list_3.Count > 0)
                    {
                        bevel2 = null;
                        drawObject14 = list_3.FirstOrDefault(drawObject26 => drawObject26.ShapeParam.Bevel != null);
                        if (drawObject14 != null)
                        {
                            bevel2 = drawObject14.ShapeParam.Bevel;
                        }
                        foreach (IDrawObject item2 in list_3)
                        {
                            if (item2.ShapeParam.Bevel == null)
                            {
                                item2.ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(bevel2);
                            }
                        }
                    }
                }
                else
                {
                    bool flag4 = false;
                    if (bool_3)
                    {
                        IDrawObject? drawObject19 = null;
                        List<IDrawObject>? list9 = null;
                        bool bool_5 = !closeShapeTool_0.IsOuterShape;
                        for (int num9 = 0; num9 < list_2.Count; num9++)
                        {
                            int num10 = (num9 + 1) % list_2.Count;
                            IDrawObject drawObject20 = list_2[num9];
                            IDrawObject drawObject21 = list_2[num10];
                            if (drawObject20.ShapeParam.HasBevel(bevelCuttingType_0) && drawObject21.ShapeParam.HasBevel(bevelCuttingType_0))
                            {
                                if (!BevelShapeHelper.Smethod12(bevelCuttingType_0, drawObject20, drawObject21))
                                {
                                    drawObject19 = null;
                                    list_3.Add(drawObject20);
                                    continue;
                                }
                                IBevel bevel3 = drawObject20.ShapeParam.Bevel;
                                double kerf2 = bevel3.GetKerf(bevelCuttingType_0, configuration.CuttingOffset, cuttingAmperage, workDistance, configuration, out cuttingSpeed, out double calculatedOffset3);
                                if (calculatedOffset3 <= 0.0)
                                {
                                    drawObject19 = null;
                                    list_3.Add(drawObject20);
                                    continue;
                                }
                                if (drawObject20.ObjectType == CommonEnums.EShape.Line && drawObject21.ObjectType == CommonEnums.EShape.Line)
                                {
                                    LineTool lineTool9 = drawObject20.Clone() as LineTool
                                        ?? throw new InvalidOperationException("A line object must clone as a line.");
                                    AssignExistingObjectId(drawObject20, lineTool9);
                                    LineTool lineTool10 = drawObject21.Clone() as LineTool
                                        ?? throw new InvalidOperationException("A line object must clone as a line.");
                                    AssignExistingObjectId(drawObject21, lineTool10);
                                    LineParameter lineParameter3 = (LineParameter)list6[num9].ShapeParam;
                                    list9 = MeetBevelLines(lineTool9, lineTool10, kerf2, bool_5, lineParameter3.EndPoint, direction);
                                }
                                else if (drawObject20.ObjectType == CommonEnums.EShape.Line && drawObject21.ObjectType == CommonEnums.EShape.Curve)
                                {
                                    LineTool lineTool11 = drawObject20.Clone() as LineTool
                                        ?? throw new InvalidOperationException("A line object must clone as a line.");
                                    AssignExistingObjectId(drawObject20, lineTool11);
                                    CurveTool curveTool14 = drawObject21.Clone() as CurveTool
                                        ?? throw new InvalidOperationException("A curve object must clone as a curve.");
                                    AssignExistingObjectId(drawObject21, curveTool14);
                                    LineParameter lineParameter4 = (LineParameter)list6[num9].ShapeParam;
                                    list9 = MeetBevelLineCurve(lineTool11, curveTool14, kerf2, bool_5, lineParameter4.EndPoint, direction);
                                }
                                else if (drawObject20.ObjectType == CommonEnums.EShape.Curve && drawObject21.ObjectType == CommonEnums.EShape.Line)
                                {
                                    CurveTool curveTool15 = drawObject20.Clone() as CurveTool
                                        ?? throw new InvalidOperationException("A curve object must clone as a curve.");
                                    AssignExistingObjectId(drawObject20, curveTool15);
                                    LineTool lineTool12 = drawObject21.Clone() as LineTool
                                        ?? throw new InvalidOperationException("A line object must clone as a line.");
                                    AssignExistingObjectId(drawObject21, lineTool12);
                                    CurveParameter curveParameter4 = (CurveParameter)list6[num9].ShapeParam;
                                    list9 = MeetBevelCurveLine(drawObject19 as CurveTool ?? curveTool15, lineTool12, kerf2, bool_5, curveParameter4.EndPoint, direction);
                                }
                                else if (drawObject20.ObjectType == CommonEnums.EShape.Curve && drawObject21.ObjectType == CommonEnums.EShape.Curve)
                                {
                                    CurveTool curveTool16 = drawObject20.Clone() as CurveTool
                                        ?? throw new InvalidOperationException("A curve object must clone as a curve.");
                                    AssignExistingObjectId(drawObject20, curveTool16);
                                    CurveTool curveTool17 = drawObject21.Clone() as CurveTool
                                        ?? throw new InvalidOperationException("A curve object must clone as a curve.");
                                    AssignExistingObjectId(drawObject21, curveTool17);
                                    CurveParameter curveParameter5 = (CurveParameter)list6[num9].ShapeParam;
                                    list9 = MeetBevelCurveCurve(curveTool16, curveTool17, kerf2, bool_5, curveParameter5.EndPoint, direction);
                                }
                                else if (drawObject20.ObjectType == CommonEnums.EShape.Circle && drawObject21.ObjectType == CommonEnums.EShape.Circle)
                                {
                                    list9 ??= [];
                                    list9.Add(drawObject20);
                                    list9.Add(drawObject21);
                                }
                                if (list9.IsNullOrEmpty())
                                {
                                    drawObject19 = null;
                                    list_3.Add(drawObject20);
                                    continue;
                                }
                                flag4 = true;
                                _ = list_3.Remove(drawObject20);
                                for (int num11 = 0; num11 < list9.Count; num11++)
                                {
                                    IDrawObject drawObject22 = list9[num11];
                                    if (drawObject22.ShapeParam.Bevel == null)
                                    {
                                        drawObject22.ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(bevel3);
                                    }
                                }
                                if (num9 > 0 && drawObject19 != null)
                                {
                                    UnitPoint[] array3 = list9[0].ShapeParam.Points;
                                    if (drawObject20 is { ObjectType: CommonEnums.EShape.Curve, ShapeParam: CurveParameter { Direction: CommonEnums.EArc3PDirection.kCW } })
                                    {
                                        array3 =
                                        [
                                            drawObject19.ShapeParam.Points[2],
                                            array3[1],
                                            array3[0]
                                        ];
                                    }
                                    else
                                    {
                                        ref UnitPoint reference3 = ref array3[0];
                                        reference3 = drawObject19.ShapeParam.Points[0];
                                    }
                                    list9[0].ShapeParam.Points = array3;
                                }
                                if (list9.Count == 2)
                                {
                                    list_3.Add(list9[0]);
                                }
                                else if (list9.Count > 2)
                                {
                                    for (int num12 = 0; num12 < list9.Count - 1; num12++)
                                    {
                                        list_3.Add(list9[num12]);
                                    }
                                }
                                drawObject19 = list9.Last();
                                if (num10 == 0)
                                {
                                    IDrawObject drawObject23 = list_3.First();
                                    UnitPoint[] array4 = drawObject23.ShapeParam.Points;
                                    if (drawObject23 is { ObjectType: CommonEnums.EShape.Curve, ShapeParam: CurveParameter { Direction: CommonEnums.EArc3PDirection.kCW } })
                                    {
                                        array4 =
                                        [
                                            drawObject19.ShapeParam.Points[2],
                                            array4[1],
                                            array4[0]
                                        ];
                                    }
                                    else
                                    {
                                        ref UnitPoint reference4 = ref array4[0];
                                        reference4 = drawObject19.ShapeParam.Points[0];
                                    }
                                    drawObject23.ShapeParam.Points = array4;
                                }
                            }
                            else
                            {
                                drawObject19 = null;
                                list_3.Add(drawObject20);
                            }
                        }
                    }
                    else
                    {
                        list_3.AddRange(list_2);
                    }
                    _ = list_3.RemoveAll(drawObject26 => drawObject26.BevelOperationMode == CommonEnums.BevelOperationMode.Normal);
                    if (flag4)
                    {
                        ResolveLoops(ref list_3);
                    }
                }
                if (list_3.IsNullOrEmpty())
                {
                    return null;
                }
                direction = GetDirection(list_3);
                list_3 = !closeShapeTool_0.IsOuterShape
                    ? ArrangeShapesInContinuousOrder(list_3, CommonEnums.EArc3PDirection.kCCW, bool0: true)
                    : ArrangeShapesInContinuousOrder(list_3, CommonEnums.EArc3PDirection.kCW, bool0: true);
                for (int num13 = 0; num13 < list_3.Count; num13++)
                {
                    IDrawObject drawObject24 = list_3[num13];
                    if (drawObject24.ObjectType == CommonEnums.EShape.Curve)
                    {
                        ArcTool arcTool3 = ArcHelper.ConvertCurveToArc((CurveTool)drawObject24);
                        AssignExistingObjectId(drawObject24, arcTool3);
                        list_3[num13] = arcTool3;
                    }
                }
                if (flag)
                {
                    switch (bevelCuttingType_0)
                    {
                        case BevelCuttingType.Top:
                            closeShapeTool_0.IsTopBevelDirty = true;
                            bool_1 = true;
                            break;
                        case BevelCuttingType.Bottom:
                            closeShapeTool_0.IsBottomBevelDirty = true;
                            bool_2 = true;
                            break;
                        case BevelCuttingType.Side:
                        default:
                            break;
                    }
                }
                foreach (IDrawObject drawingObject in closeShapeTool_0.CloseShapeParam.DrawingObjects)
                {
                    if (drawingObject.BevelObjects != null)
                    {
                        switch (bevelCuttingType_0)
                        {
                            case BevelCuttingType.Top:
                                drawingObject.BevelObjects.TopBevelObject = null;
                                drawingObject.BevelObjects.TopBevelAttachedObjects = [];
                                break;
                            case BevelCuttingType.Bottom:
                                drawingObject.BevelObjects.BottomBevelObject = null;
                                drawingObject.BevelObjects.BottomBevelAttachedObjects = [];
                                break;
                            case BevelCuttingType.Side:
                            default:
                                break;
                        }
                    }
                }
                drawObject = null;
                drawObject2 = null;
                list = [];
                for (int num14 = 0; num14 < list_3.Count; num14++)
                {
                    IDrawObject idrawObject_1 = list_3[num14];
                    if (idrawObject_1 == null)
                    {
                        continue;
                    }
                    if (idrawObject_1.ShapeParam.IsGeneratedObject())
                    {
                        list.Add(idrawObject_1);
                    }
                    KeyValuePair<string, string> keyValuePair_1 = dictionary.FirstOrDefault(keyValuePair => keyValuePair.Value == idrawObject_1.Id);
                    if (keyValuePair_1.Key == null)
                    {
                        if (!list.Exists(drawObject26 => drawObject26 == idrawObject_1))
                        {
                            list.Add(idrawObject_1);
                        }
                        continue;
                    }
                    IDrawObject? drawObject25 = closeShapeTool_0.CloseShapeParam.DrawingObjects.FirstOrDefault(drawObject26 => drawObject26.Id == keyValuePair_1.Key);
                    if (drawObject25 == null)
                    {
                        continue;
                    }
                    drawObject ??= drawObject25;
                    if (drawObject2 == null && drawObject != drawObject25)
                    {
                        drawObject2 = drawObject25;
                        if (list.Count > 0)
                        {
                            switch (bevelCuttingType_0)
                            {
                                case BevelCuttingType.Top:
                                    if (drawObject.BevelObjects.TopBevelAttachedObjects == null)
                                    {
                                        drawObject.BevelObjects.TopBevelAttachedObjects = [];
                                    }
                                    drawObject.BevelObjects.TopBevelAttachedObjects.AddRange([.. list]);
                                    if (drawObject2.BevelObjects.TopBevelAttachedObjects == null)
                                    {
                                        drawObject2.BevelObjects.TopBevelAttachedObjects = [];
                                    }
                                    drawObject2.BevelObjects.TopBevelAttachedObjects.AddRange([.. list]);
                                    break;
                                case BevelCuttingType.Bottom:
                                    if (drawObject.BevelObjects.BottomBevelAttachedObjects == null)
                                    {
                                        drawObject.BevelObjects.BottomBevelAttachedObjects = [];
                                    }
                                    drawObject.BevelObjects.BottomBevelAttachedObjects.AddRange([.. list]);
                                    if (drawObject2.BevelObjects.BottomBevelAttachedObjects == null)
                                    {
                                        drawObject2.BevelObjects.BottomBevelAttachedObjects = [];
                                    }
                                    drawObject2.BevelObjects.BottomBevelAttachedObjects.AddRange([.. list]);
                                    break;
                                case BevelCuttingType.Side:
                                default:
                                    break;
                            }
                        }
                        drawObject = drawObject2;
                        drawObject2 = null;
                        list.Clear();
                    }
                    switch (bevelCuttingType_0)
                    {
                        case BevelCuttingType.Top:
                            if (flag && drawObject25.ShapeParam.Bevel != null)
                            {
                                drawObject25.ShapeParam.Bevel.OffsetTopBevel = false;
                            }
                            drawObject25.BevelObjects.TopBevelObject = idrawObject_1;
                            break;
                        case BevelCuttingType.Bottom:
                            if (flag && drawObject25.ShapeParam.Bevel != null)
                            {
                                drawObject25.ShapeParam.Bevel.OffsetBottomBevel = false;
                            }
                            drawObject25.BevelObjects.BottomBevelObject = idrawObject_1;
                            break;
                        case BevelCuttingType.Side:
                        default:
                            break;
                    }
                }
                if (list.Count > 0)
                {
                    switch (bevelCuttingType_0)
                    {
                        case BevelCuttingType.Top:
                            if (drawObject != null)
                            {
                                if (drawObject.BevelObjects.TopBevelAttachedObjects == null)
                                {
                                    drawObject.BevelObjects.TopBevelAttachedObjects = [];
                                }
                                drawObject.BevelObjects.TopBevelAttachedObjects.AddRange([.. list]);
                            }
                            if (drawObject2 != null)
                            {
                                if (drawObject2.BevelObjects.TopBevelAttachedObjects == null)
                                {
                                    drawObject2.BevelObjects.TopBevelAttachedObjects = [];
                                }
                                drawObject2.BevelObjects.TopBevelAttachedObjects.AddRange([.. list]);
                            }
                            break;
                        case BevelCuttingType.Bottom:
                            if (drawObject != null)
                            {
                                if (drawObject.BevelObjects.BottomBevelAttachedObjects == null)
                                {
                                    drawObject.BevelObjects.BottomBevelAttachedObjects = [];
                                }
                                drawObject.BevelObjects.BottomBevelAttachedObjects.AddRange([.. list]);
                            }
                            if (drawObject2 != null)
                            {
                                if (drawObject2.BevelObjects.BottomBevelAttachedObjects == null)
                                {
                                    drawObject2.BevelObjects.BottomBevelAttachedObjects = [];
                                }
                                drawObject2.BevelObjects.BottomBevelAttachedObjects.AddRange([.. list]);
                            }
                            break;
                        case BevelCuttingType.Side:
                        default:
                            break;
                    }
                }
                return closeShapeTool_0.CloseShapeParam.DrawingObjects;
            IL_0d63:
                num2++;
            }
            return null;
        }

        public static List<IDrawObject> MeetBevelLines(LineTool lineTool0, LineTool lineTool1, double double1, bool bool0, UnitPoint unitPoint0, CommonEnums.EArc3PDirection eArc3PDirection0)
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
                    _ = lineTool0.BevelOperationMode;
                    if (lineTool0.BevelOperationMode == CommonEnums.BevelOperationMode.Normal)
                    {
                        lineTool0.LineParam.Bevel = null;
                        lineTool0.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    }
                    _ = lineTool1.BevelOperationMode;
                    if (lineTool1.BevelOperationMode == CommonEnums.BevelOperationMode.Normal)
                    {
                        lineTool1.LineParam.Bevel = null;
                        lineTool1.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    }
                    list.Add(lineTool0);
                    list.Add(lineTool1);
                }
                else if (flag)
                {
                    IDrawObject drawObject = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(lineTool0.LineParam.EndPoint, lineTool1.LineParam.StartPoint));
                    drawObject.ShapeParam.Bevel = null;
                    drawObject.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    list.Add(lineTool0);
                    list.Add(drawObject);
                    list.Add(lineTool1);
                }
                else if (flag2)
                {
                    IDrawObject drawObject2 = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(lineTool0.LineParam.EndPoint, lineTool1.LineParam.StartPoint));
                    drawObject2.ShapeParam.Bevel = null;
                    drawObject2.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    list.Add(lineTool0);
                    list.Add(drawObject2);
                    list.Add(lineTool1);
                }
                else
                {
                    UnitPoint unitPoint = FindOffsetCenterPoint(lineTool0, lineTool1, double1, bool0, unitPoint0, eArc3PDirection0);
                    CurveParameter curveParameter = new(lineTool0.LineParam.EndPoint, unitPoint, lineTool1.LineParam.StartPoint)
                    {
                        IsGenerated = true
                    };
                    CurveParameter curveParameter2 = curveParameter;
                    if (!curveParameter2.CenterPoint.IsNaN && curveParameter2.ArcCenter.EqualsInPrecision(unitPoint, CommonConstants.ArrangeTolerance))
                    {
                        IDrawObject drawObject3 = ShapeFactory.CreateShape(CommonEnums.EShape.Curve, curveParameter2);
                        drawObject3.ShapeParam.Bevel = null;
                        drawObject3.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                        list.Add(lineTool0);
                        list.Add(drawObject3);
                        list.Add(lineTool1);
                    }
                    else
                    {
                        IDrawObject drawObject4 = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(lineTool0.LineParam.EndPoint, lineTool1.LineParam.StartPoint));
                        drawObject4.ShapeParam.IsGenerated = true;
                        drawObject4.ShapeParam.Bevel = null;
                        drawObject4.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                        list.Add(lineTool0);
                        list.Add(drawObject4);
                        list.Add(lineTool1);
                    }
                }
            }
            else
            {
                UnitPoint unitPoint2 = FindOffsetCenterPoint(lineTool0, lineTool1, double1, bool0, unitPoint0, eArc3PDirection0);
                CurveParameter curveParameter3 = new(lineTool0.LineParam.EndPoint, unitPoint2, lineTool1.LineParam.StartPoint)
                {
                    IsGenerated = true
                };
                CurveParameter curveParameter4 = curveParameter3;
                if (!curveParameter4.CenterPoint.IsNaN && curveParameter4.ArcCenter.EqualsInPrecision(unitPoint2, CommonConstants.ArrangeTolerance))
                {
                    IDrawObject drawObject5 = ShapeFactory.CreateShape(CommonEnums.EShape.Curve, curveParameter4);
                    drawObject5.ShapeParam.Bevel = null;
                    drawObject5.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    list.Add(lineTool0);
                    list.Add(drawObject5);
                    list.Add(lineTool1);
                }
                else
                {
                    IDrawObject drawObject6 = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(lineTool0.LineParam.EndPoint, lineTool1.LineParam.StartPoint));
                    drawObject6.ShapeParam.IsGenerated = true;
                    drawObject6.ShapeParam.Bevel = null;
                    drawObject6.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    list.Add(lineTool0);
                    list.Add(drawObject6);
                    list.Add(lineTool1);
                }
            }
            return list;
        }

        public static List<IDrawObject> MeetBevelLineCurve(LineTool lineTool0, CurveTool curveTool0, double double1, bool bool0, UnitPoint unitPoint0, CommonEnums.EArc3PDirection eArc3PDirection0)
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
            double double_2 = 0.0;
            double double_3 = 0.0;
            double double_4 = 0.0;
            double double_5 = 0.0;
            int num = CircleHelper.FindLineCircleIntersections(curveTool0.CurveParam.CenterPoint.X, curveTool0.CurveParam.CenterPoint.Y, curveTool0.CurveParam.Radius, lineTool0.LineParam.StartPoint.X, lineTool0.LineParam.StartPoint.Y, lineTool0.LineParam.EndPoint.X, lineTool0.LineParam.EndPoint.Y, ref double_2, ref double_3, ref double_4, ref double_5);
            if (num == 0)
            {
                LineTool lineSegmentFragmentFromCurve = GetLineSegmentFragmentFromCurve(curveTool0, bool0: true);
                UnitPoint unitPoint = FindOffsetCenterPoint(lineTool0, lineSegmentFragmentFromCurve, double1, bool0, unitPoint0, eArc3PDirection0);
                CurveParameter curveParameter = new(lineTool0.LineParam.EndPoint, unitPoint, curveTool0.CurveParam.StartPoint)
                {
                    IsGenerated = true
                };
                CurveParameter curveParameter2 = curveParameter;
                if (!curveParameter2.CenterPoint.IsNaN && curveParameter2.ArcCenter.EqualsInPrecision(unitPoint, CommonConstants.ArrangeTolerance))
                {
                    IDrawObject drawObject = ShapeFactory.CreateShape(CommonEnums.EShape.Curve, curveParameter2);
                    drawObject.ShapeParam.Bevel = null;
                    drawObject.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    list.Add(lineTool0);
                    list.Add(drawObject);
                    list.Add(curveTool0);
                }
                else
                {
                    IDrawObject drawObject2 = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(lineTool0.LineParam.EndPoint, lineSegmentFragmentFromCurve.LineParam.StartPoint));
                    drawObject2.ShapeParam.Bevel = null;
                    drawObject2.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    drawObject2.ShapeParam.IsGenerated = true;
                    list.Add(lineTool0);
                    list.Add(drawObject2);
                    list.Add(curveTool0);
                }
            }
            else
            {
                UnitPoint unitPoint2 = new(double_2, double_3);
                UnitPoint unitPoint_1 = new(double_4, double_5);
                if (num == 2)
                {
                    unitPoint2 = SelectLineAndArcIntersectionPointExtended(lineTool0, curveTool0, unitPoint2, unitPoint_1, bool0: true);
                }
                bool flag = LineHelper.IsPointInLine(lineTool0.LineParam.StartPoint, lineTool0.LineParam.EndPoint, unitPoint2, CommonConstants.PointTolerance);
                bool flag2;
                if ((flag2 = ArcHelper.IsPointOnCurve(curveTool0.CurveParam, unitPoint2, CommonConstants.LineIntersectionTolerance)) && flag)
                {
                    lineTool0.LineParam.EndPoint = unitPoint2;
                    curveTool0.CurveParam.StartPoint = unitPoint2;
                    if (lineTool0.BevelOperationMode == CommonEnums.BevelOperationMode.Normal)
                    {
                        lineTool0.ShapeParam.Bevel = null;
                        lineTool0.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    }
                    if (curveTool0.BevelOperationMode == CommonEnums.BevelOperationMode.Normal)
                    {
                        curveTool0.ShapeParam.Bevel = null;
                        curveTool0.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    }
                    list.Add(lineTool0);
                    list.Add(curveTool0);
                }
                else if (flag2)
                {
                    IDrawObject drawObject3 = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(lineTool0.LineParam.EndPoint, curveTool0.CurveParam.StartPoint));
                    drawObject3.ShapeParam.Bevel = null;
                    drawObject3.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    drawObject3.ShapeParam.IsGenerated = true;
                    list.Add(lineTool0);
                    list.Add(drawObject3);
                    list.Add(curveTool0);
                }
                else if (flag)
                {
                    IDrawObject drawObject4 = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(lineTool0.LineParam.EndPoint, curveTool0.CurveParam.StartPoint));
                    drawObject4.ShapeParam.IsGenerated = true;
                    drawObject4.ShapeParam.Bevel = null;
                    drawObject4.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    list.Add(lineTool0);
                    list.Add(drawObject4);
                    list.Add(curveTool0);
                }
                else
                {
                    LineTool lineSegmentFragmentFromCurve2 = GetLineSegmentFragmentFromCurve(curveTool0, bool0: true);
                    UnitPoint unitPoint3 = FindOffsetCenterPoint(lineTool0, lineSegmentFragmentFromCurve2, double1, bool0, unitPoint0, eArc3PDirection0);
                    CurveParameter curveParameter3 = new(lineTool0.LineParam.EndPoint, unitPoint3, curveTool0.CurveParam.StartPoint)
                    {
                        IsGenerated = true
                    };
                    CurveParameter curveParameter4 = curveParameter3;
                    if (!curveParameter4.CenterPoint.IsNaN && curveParameter4.ArcCenter.EqualsInPrecision(unitPoint3, CommonConstants.ArrangeTolerance))
                    {
                        IDrawObject drawObject5 = ShapeFactory.CreateShape(CommonEnums.EShape.Curve, curveParameter4);
                        drawObject5.ShapeParam.Bevel = null;
                        drawObject5.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                        list.Add(lineTool0);
                        list.Add(drawObject5);
                        list.Add(curveTool0);
                    }
                    else
                    {
                        IDrawObject drawObject6 = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(lineTool0.LineParam.EndPoint, curveTool0.CurveParam.StartPoint));
                        drawObject6.ShapeParam.Bevel = null;
                        drawObject6.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                        drawObject6.ShapeParam.IsGenerated = true;
                        list.Add(lineTool0);
                        list.Add(drawObject6);
                        list.Add(curveTool0);
                    }
                }
            }
            return list;
        }

        public static List<IDrawObject> MeetBevelCurveLine(CurveTool curveTool0, LineTool lineTool0, double double1, bool bool0, UnitPoint unitPoint0, CommonEnums.EArc3PDirection eArc3PDirection0)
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
            double double_2 = 0.0;
            double double_3 = 0.0;
            double double_4 = 0.0;
            double double_5 = 0.0;
            int num = CircleHelper.FindLineCircleIntersections(curveTool0.CurveParam.CenterPoint.X, curveTool0.CurveParam.CenterPoint.Y, curveTool0.CurveParam.Radius, lineTool0.LineParam.StartPoint.X, lineTool0.LineParam.StartPoint.Y, lineTool0.LineParam.EndPoint.X, lineTool0.LineParam.EndPoint.Y, ref double_2, ref double_3, ref double_4, ref double_5);
            if (num == 0)
            {
                LineTool lineSegmentFragmentFromCurve = GetLineSegmentFragmentFromCurve(curveTool0, bool0: false);
                UnitPoint unitPoint = FindOffsetCenterPoint(lineSegmentFragmentFromCurve, lineTool0, double1, bool0, unitPoint0, eArc3PDirection0);
                CurveParameter curveParameter = new(curveTool0.CurveParam.EndPoint, unitPoint, lineTool0.LineParam.StartPoint)
                {
                    IsGenerated = true
                };
                CurveParameter curveParameter2 = curveParameter;
                if (!curveParameter2.CenterPoint.IsNaN && curveParameter2.ArcCenter.EqualsInPrecision(unitPoint, CommonConstants.ArrangeTolerance))
                {
                    IDrawObject drawObject = ShapeFactory.CreateShape(CommonEnums.EShape.Curve, curveParameter2);
                    drawObject.ShapeParam.Bevel = null;
                    drawObject.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    list.Add(curveTool0);
                    list.Add(drawObject);
                    list.Add(lineTool0);
                }
                else
                {
                    IDrawObject drawObject2 = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(lineSegmentFragmentFromCurve.LineParam.EndPoint, lineTool0.LineParam.StartPoint));
                    drawObject2.ShapeParam.Bevel = null;
                    drawObject2.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    list.Add(curveTool0);
                    list.Add(drawObject2);
                    list.Add(lineTool0);
                }
            }
            else
            {
                UnitPoint unitPoint2 = new(double_2, double_3);
                UnitPoint unitPoint_1 = new(double_4, double_5);
                if (num == 2)
                {
                    unitPoint2 = SelectLineAndArcIntersectionPointExtended(lineTool0, curveTool0, unitPoint2, unitPoint_1, bool0: false);
                }
                bool flag = LineHelper.IsPointInLine(lineTool0.LineParam.StartPoint, lineTool0.LineParam.EndPoint, unitPoint2, CommonConstants.PointTolerance);
                bool flag2;
                if ((flag2 = ArcHelper.IsPointOnCurve(curveTool0.CurveParam, unitPoint2, CommonConstants.LineIntersectionTolerance)) && flag)
                {
                    lineTool0.LineParam.StartPoint = unitPoint2;
                    curveTool0.CurveParam.EndPoint = unitPoint2;
                    if (lineTool0.BevelOperationMode == CommonEnums.BevelOperationMode.Normal)
                    {
                        lineTool0.ShapeParam.Bevel = null;
                        lineTool0.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    }
                    if (curveTool0.BevelOperationMode == CommonEnums.BevelOperationMode.Normal)
                    {
                        curveTool0.ShapeParam.Bevel = null;
                        curveTool0.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    }
                    list.Add(curveTool0);
                    list.Add(lineTool0);
                }
                else if (flag2)
                {
                    IDrawObject drawObject3 = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(curveTool0.CurveParam.EndPoint, lineTool0.LineParam.StartPoint));
                    drawObject3.ShapeParam.Bevel = null;
                    drawObject3.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    list.Add(curveTool0);
                    list.Add(drawObject3);
                    list.Add(lineTool0);
                }
                else if (flag)
                {
                    IDrawObject drawObject4 = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(curveTool0.CurveParam.EndPoint, lineTool0.LineParam.StartPoint));
                    drawObject4.ShapeParam.Bevel = null;
                    drawObject4.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    list.Add(curveTool0);
                    list.Add(drawObject4);
                    list.Add(lineTool0);
                }
                else
                {
                    LineTool lineSegmentFragmentFromCurve2 = GetLineSegmentFragmentFromCurve(curveTool0, bool0: false);
                    UnitPoint unitPoint3 = FindOffsetCenterPoint(lineSegmentFragmentFromCurve2, lineTool0, double1, bool0, unitPoint0, eArc3PDirection0);
                    CurveParameter curveParameter3 = new(curveTool0.CurveParam.EndPoint, unitPoint3, lineTool0.LineParam.StartPoint)
                    {
                        IsGenerated = true
                    };
                    CurveParameter curveParameter4 = curveParameter3;
                    if (!curveParameter4.CenterPoint.IsNaN && curveParameter4.ArcCenter.EqualsInPrecision(unitPoint3, CommonConstants.ArrangeTolerance))
                    {
                        IDrawObject drawObject5 = ShapeFactory.CreateShape(CommonEnums.EShape.Curve, curveParameter4);
                        drawObject5.ShapeParam.Bevel = null;
                        drawObject5.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                        list.Add(curveTool0);
                        list.Add(drawObject5);
                        list.Add(lineTool0);
                    }
                    else
                    {
                        IDrawObject drawObject6 = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(curveTool0.CurveParam.EndPoint, lineTool0.LineParam.StartPoint));
                        drawObject6.ShapeParam.Bevel = null;
                        drawObject6.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                        list.Add(curveTool0);
                        list.Add(drawObject6);
                        list.Add(lineTool0);
                    }
                }
            }
            return list;
        }

        public static List<IDrawObject> MeetBevelCurveCurve(CurveTool curveTool0, CurveTool curveTool1, double double1, bool bool0, UnitPoint unitPoint0, CommonEnums.EArc3PDirection eArc3PDirection0)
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
            double double_2 = 0.0;
            double double_3 = 0.0;
            double double_4 = 0.0;
            double double_5 = 0.0;
            if (CircleHelper.CircleCirlceIntersection(curveTool0.CurveParam.CenterPoint.X, curveTool0.CurveParam.CenterPoint.Y, curveTool0.CurveParam.Radius, curveTool1.CurveParam.CenterPoint.X, curveTool1.CurveParam.CenterPoint.Y, curveTool1.CurveParam.Radius, ref double_2, ref double_3, ref double_4, ref double_5) == 0)
            {
                LineTool lineSegmentFragmentFromCurve = GetLineSegmentFragmentFromCurve(curveTool0, bool0: false);
                LineTool lineSegmentFragmentFromCurve2 = GetLineSegmentFragmentFromCurve(curveTool1, bool0: true);
                UnitPoint unitPoint = FindOffsetCenterPoint(lineSegmentFragmentFromCurve, lineSegmentFragmentFromCurve2, double1, bool0, unitPoint0, eArc3PDirection0);
                CurveParameter curveParameter = new(curveTool0.CurveParam.EndPoint, unitPoint, curveTool1.CurveParam.StartPoint)
                {
                    IsGenerated = true
                };
                CurveParameter curveParameter2 = curveParameter;
                if (!curveParameter2.CenterPoint.IsNaN && curveParameter2.ArcCenter.EqualsInPrecision(unitPoint, CommonConstants.ArrangeTolerance))
                {
                    IDrawObject drawObject = ShapeFactory.CreateShape(CommonEnums.EShape.Curve, curveParameter2);
                    drawObject.ShapeParam.Bevel = null;
                    drawObject.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    list.Add(curveTool0);
                    list.Add(drawObject);
                    list.Add(curveTool1);
                }
                else
                {
                    IDrawObject drawObject2 = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(lineSegmentFragmentFromCurve.LineParam.EndPoint, lineSegmentFragmentFromCurve2.LineParam.StartPoint));
                    drawObject2.ShapeParam.Bevel = null;
                    drawObject2.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    list.Add(curveTool0);
                    list.Add(drawObject2);
                    list.Add(curveTool1);
                }
            }
            else
            {
                UnitPoint unitPoint_1 = new(double_2, double_3);
                UnitPoint unitPoint_2 = new(double_4, double_5);
                unitPoint_1 = SelectArcAndArcIntersectionPoint(curveTool0, curveTool1, unitPoint_1, unitPoint_2);
                if (curveTool0.CurveParam.EndPoint.IsConnected(unitPoint_1, CommonConstants.MeetTolerance))
                {
                    curveTool0.CurveParam.EndPoint = unitPoint_1;
                }
                if (curveTool1.CurveParam.StartPoint.IsConnected(unitPoint_1, CommonConstants.MeetTolerance))
                {
                    curveTool1.CurveParam.StartPoint = unitPoint_1;
                }
                bool flag = ArcHelper.IsPointOnCurve(curveTool0.CurveParam, unitPoint_1, CommonConstants.PointTolerance);
                bool flag2 = ArcHelper.IsPointOnCurve(curveTool1.CurveParam, unitPoint_1, CommonConstants.PointTolerance);
                if (flag && flag2)
                {
                    ArcHelper.ConnectCurvesToIntersectPoint(curveTool0.CurveParam, curveTool1.CurveParam, unitPoint_1);
                    list.Add(curveTool0);
                    list.Add(curveTool1);
                }
                else if (!flag && !flag2)
                {
                    LineTool lineSegmentFragmentFromCurve3 = GetLineSegmentFragmentFromCurve(curveTool0, bool0: false);
                    LineTool lineSegmentFragmentFromCurve4 = GetLineSegmentFragmentFromCurve(curveTool1, bool0: true);
                    UnitPoint unitPoint2 = FindOffsetCenterPoint(lineSegmentFragmentFromCurve3, lineSegmentFragmentFromCurve4, double1, bool0, unitPoint0, eArc3PDirection0);
                    CurveParameter curveParameter3 = new(curveTool0.CurveParam.EndPoint, unitPoint2, curveTool1.CurveParam.StartPoint)
                    {
                        IsGenerated = true
                    };
                    CurveParameter curveParameter4 = curveParameter3;
                    if (!curveParameter4.CenterPoint.IsNaN && curveParameter4.ArcCenter.EqualsInPrecision(unitPoint2, CommonConstants.ArrangeTolerance))
                    {
                        IDrawObject drawObject3 = ShapeFactory.CreateShape(CommonEnums.EShape.Curve, curveParameter4);
                        drawObject3.ShapeParam.Bevel = null;
                        drawObject3.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                        list.Add(curveTool0);
                        list.Add(drawObject3);
                        list.Add(curveTool1);
                    }
                    else
                    {
                        IDrawObject drawObject4 = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(lineSegmentFragmentFromCurve3.LineParam.EndPoint, lineSegmentFragmentFromCurve4.LineParam.StartPoint));
                        drawObject4.ShapeParam.Bevel = null;
                        drawObject4.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                        list.Add(curveTool0);
                        list.Add(drawObject4);
                        list.Add(curveTool1);
                    }
                }
                else
                {
                    IDrawObject drawObject5 = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(curveTool0.CurveParam.EndPoint, curveTool1.CurveParam.StartPoint));
                    drawObject5.ShapeParam.Bevel = null;
                    drawObject5.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    list.Add(curveTool0);
                    list.Add(drawObject5);
                    list.Add(curveTool1);
                }
            }
            return list;
        }

        public static void ReverseOffsetCloseShape(ref CloseShapeTool? closeShapeTool0, OffsetShape offsetShape0, bool bool0 = false)
        {
            ArgumentNullException.ThrowIfNull(closeShapeTool0);
            ArgumentNullException.ThrowIfNull(offsetShape0);
            double offsetBy = offsetShape0.OffsetBy;
            bool offsetInside = offsetShape0.OffsetInside;
            if (closeShapeTool0.CloseShapeParam.DrawingObjects.Count == 1 && closeShapeTool0.CloseShapeParam.DrawingObjects[0].IsCloseShape && closeShapeTool0.CloseShapeParam.DrawingObjects[0].ObjectType != CommonEnums.EShape.Rectangle)
            {
                IBevel? bevel = closeShapeTool0.CloseShapeParam.DrawingObjects[0].ShapeParam.Bevel;
                IDrawObject? drawObject = closeShapeTool0.CloseShapeParam.DrawingObjects[0].Offset(offsetBy, offsetInside, closeShapeTool0);
                if (drawObject == null)
                {
                    closeShapeTool0 = null;
                    return;
                }
                AssignExistingObjectId(closeShapeTool0.CloseShapeParam.DrawingObjects[0], drawObject);
                AssignExistingBevelObjects(closeShapeTool0.CloseShapeParam.DrawingObjects[0], drawObject);
                closeShapeTool0.CloseShapeParam.DrawingObjects[0] = drawObject;
                closeShapeTool0.CloseShapeParam.DrawingObjects[0].ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(bevel);
                return;
            }
            if (closeShapeTool0.CloseShapeParam.DrawingObjects.Count == 1 && (closeShapeTool0.CloseShapeParam.DrawingObjects[0].ObjectType == CommonEnums.EShape.Arc || closeShapeTool0.CloseShapeParam.DrawingObjects[0].ObjectType == CommonEnums.EShape.Curve))
            {
                IDrawObject drawObject2 = closeShapeTool0.CloseShapeParam.DrawingObjects[0];
                bool flag = false;
                if (drawObject2.ObjectType == CommonEnums.EShape.Arc)
                {
                    flag = ArcHelper.IsArcBecomeCircle((ArcTool)drawObject2);
                }
                else if (drawObject2.ObjectType == CommonEnums.EShape.Curve)
                {
                    flag = ArcHelper.IsCurveBecomeCircle((CurveTool)drawObject2);
                }
                if (flag)
                {
                    IBevel? bevel2 = closeShapeTool0.CloseShapeParam.DrawingObjects[0].ShapeParam.Bevel;
                    IDrawObject? drawObject3 = closeShapeTool0.CloseShapeParam.DrawingObjects[0].Offset(offsetBy, offsetInside, closeShapeTool0);
                    if (drawObject3 == null)
                    {
                        closeShapeTool0 = null;
                        return;
                    }
                    AssignExistingObjectId(closeShapeTool0.CloseShapeParam.DrawingObjects[0], drawObject3);
                    AssignExistingBevelObjects(closeShapeTool0.CloseShapeParam.DrawingObjects[0], drawObject3);
                    closeShapeTool0.CloseShapeParam.DrawingObjects[0] = drawObject3;
                    closeShapeTool0.CloseShapeParam.DrawingObjects[0].ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(bevel2);
                    return;
                }
            }
            List<IDrawObject>? list = bool0 ? OffsetContour(offsetShape0, closeShapeTool0) : OffsetSimpleContour(offsetShape0, closeShapeTool0);
            if (list == null)
            {
                closeShapeTool0 = null;
            }
            else
            {
                closeShapeTool0.CloseShapeParam.DrawingObjects = list;
            }
        }

        private static List<IDrawObject>? OffsetSimpleContour(OffsetShape offsetShape_0, CloseShapeTool closeShapeTool_0)
        {
            List<IDrawObject> list_ = closeShapeTool_0.CloseShapeParam.DrawingObjects.CloneWithSameId();
            list_ = RemoveVerySmallObjects(list_);
            List<IDrawObject> list_2 = [];
            for (int i = 0; i < list_.Count; i++)
            {
                IDrawObject drawObject = list_[i];
                switch (drawObject.ObjectType)
                {
                    case CommonEnums.EShape.Spline:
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
                            List<UnitPoint> list3 = DouglasPeucker.DouglasPeuckerReduction([.. polylinePoints2], 0.001);
                            polylinePoints2 = [.. list3];
                            list_2.AddRange(SplineTool.GetLines(polylinePoints2));
                            break;
                        }
                    case CommonEnums.EShape.Arc:
                        {
                            ArcTool arcTool = (ArcTool)drawObject;
                            if (arcTool.ArcParam.SweepAngle < 0.001)
                            {
                                break;
                            }
                            CurveTool curveTool = ArcHelper.ConvertArcToCurve(arcTool);
                            AssignExistingObjectId(drawObject, curveTool);
                            drawObject = curveTool;
                            goto default;
                        }
                    case CommonEnums.EShape.Line or CommonEnums.EShape.Circle or CommonEnums.EShape.Ellipse or
                        CommonEnums.EShape.Polygon or CommonEnums.EShape.Text or CommonEnums.EShape.ClosedShape or
                        CommonEnums.EShape.LeadInLeadOut or CommonEnums.EShape.CAMShape or
                        CommonEnums.EShape.CuttingTool or CommonEnums.EShape.Arc2 or CommonEnums.EShape.Arc3 or
                        CommonEnums.EShape.BezierCurve or CommonEnums.EShape.PolyBezierCurve or
                        CommonEnums.EShape.Remnant or CommonEnums.EShape.Curve or CommonEnums.EShape.Dimension or
                        CommonEnums.EShape.Insert or CommonEnums.EShape.MText or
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
                        list_2.Add(drawObject);
                        break;
                    case CommonEnums.EShape.Rectangle:
                    case CommonEnums.EShape.PolyLine:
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
                            list_2.AddRange(PolyLineTool.GetLines(polylinePoints));
                            break;
                        }
                }
            }
            ArrangeShapesInStartEndFormat(ref list_2);
            CommonEnums.EArc3PDirection eArc3PDirection = GetDirection(list_2);
            if (offsetShape_0.OffsetInside)
            {
                if (eArc3PDirection == CommonEnums.EArc3PDirection.kCW)
                {
                    eArc3PDirection = CommonEnums.EArc3PDirection.kCCW;
                    ReverseShapes(ref list_2);
                }
            }
            else if (eArc3PDirection == CommonEnums.EArc3PDirection.kCCW)
            {
                eArc3PDirection = CommonEnums.EArc3PDirection.kCW;
                ReverseShapes(ref list_2);
            }
            SteelsFab.CadCam.Shared.Graphics.Geometry.RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(list_2);
            IReadOnlyList<int> indicesRectangleLineCurveIntersectionOnly = GetIndicesRectangleLineCurveIntersectionOnly(boundingRectangle, list_2, bool0: true);
            if (indicesRectangleLineCurveIntersectionOnly.Count > 0 && indicesRectangleLineCurveIntersectionOnly[0] != 0)
            {
                int num = indicesRectangleLineCurveIntersectionOnly[0];
                List<IDrawObject> list4 = [];
                for (int j = 0; j < num; j++)
                {
                    IDrawObject drawObject2 = list_2[0].Clone();
                    AssignExistingObjectId(list_2[0], drawObject2);
                    list4.Add(drawObject2);
                    list_2.RemoveAt(0);
                }
                list_2.AddRange(list4);
            }
            List<IDrawObject> list5 = [.. list_2.CloneWithSameId()];
            closeShapeTool_0 = CloseShapeTool.CreateCloseShapeFromShapes([.. list_2])
                ?? throw new InvalidOperationException("The bevel contour must contain drawing objects.");
            for (int k = 0; k < list_2.Count; k++)
            {
                IBevel? bevel = list_2[k].ShapeParam.Bevel;
                switch (list_2[k].ObjectType)
                {
                    case CommonEnums.EShape.Curve:
                        {
                            CurveParameter curveParameter_ = (CurveParameter)list_2[k].ShapeParam;
                            curveParameter_ = OffsetHelper.OffsetCurve(curveParameter_, offsetShape_0.OffsetBy, offsetShape_0.OffsetInside, eArc3PDirection);
                            if (curveParameter_.Radius > 0.0)
                            {
                                list_2[k].ShapeParam = curveParameter_;
                                list_2[k].ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(bevel);
                                break;
                            }
                            _ = list5[k].ShapeParam;
                            LineTool tangentLineAtBisectorAngle = ArcHelper.GetTangentLineAtBisectorAngle((CurveTool)list5[k]);
                            AssignExistingObjectId(list_2[k], tangentLineAtBisectorAngle);
                            list_2[k] = tangentLineAtBisectorAngle;
                            IDrawObject drawObject3 = tangentLineAtBisectorAngle.Clone();
                            AssignExistingObjectId(tangentLineAtBisectorAngle, drawObject3);
                            drawObject3.ShapeParam.IsGenerated = true;
                            list5[k] = drawObject3;
                            list_2[k].ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(bevel);
                            k--;
                            break;
                        }
                    case CommonEnums.EShape.Line:
                        list_2[k].ShapeParam = OffsetHelper.OffsetLine((LineParameter)list_2[k].ShapeParam, offsetShape_0.OffsetBy, offsetShape_0.OffsetInside, closeShapeTool_0);
                        list_2[k].ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(bevel);
                        break;
                    case CommonEnums.EShape.Circle or CommonEnums.EShape.Arc or CommonEnums.EShape.Rectangle or
                        CommonEnums.EShape.Ellipse or CommonEnums.EShape.PolyLine or CommonEnums.EShape.Polygon or
                        CommonEnums.EShape.Text or CommonEnums.EShape.ClosedShape or
                        CommonEnums.EShape.LeadInLeadOut or CommonEnums.EShape.CAMShape or
                        CommonEnums.EShape.CuttingTool or CommonEnums.EShape.Arc2 or CommonEnums.EShape.Arc3 or
                        CommonEnums.EShape.BezierCurve or CommonEnums.EShape.PolyBezierCurve or
                        CommonEnums.EShape.Remnant or CommonEnums.EShape.Dimension or CommonEnums.EShape.Insert or
                        CommonEnums.EShape.Spline or CommonEnums.EShape.MText or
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
                        break;
                }
            }
            if (list_2.Count < 2)
            {
                return null;
            }
            if (list_2.Count == 2)
            {
                IDrawObject drawObject4 = list_2[0];
                IDrawObject drawObject5 = list_2[1];
                if (drawObject4.ObjectType == CommonEnums.EShape.Line && drawObject5.ObjectType == CommonEnums.EShape.Line)
                {
                    return null;
                }
            }
            IDrawObject? drawObject6 = null;
            List<IDrawObject> list_3 = [];
            List<IDrawObject>? list6 = null;
            int num2 = 0;
            while (true)
            {
                if (num2 < list_2.Count)
                {
                    int num3 = (num2 + 1) % list_2.Count;
                    IDrawObject drawObject7 = list_2[num2];
                    IDrawObject drawObject8 = list_2[num3];
                    if (drawObject7.ObjectType == CommonEnums.EShape.Line && drawObject8.ObjectType == CommonEnums.EShape.Line)
                    {
                        LineTool lineTool = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, drawObject7.ShapeParam);
                        AssignExistingObjectId(drawObject7, lineTool);
                        AssignExistingBevelObjects(drawObject7, lineTool);
                        LineTool lineTool2 = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, drawObject8.ShapeParam);
                        AssignExistingObjectId(drawObject8, lineTool2);
                        AssignExistingBevelObjects(drawObject8, lineTool2);
                        LineParameter lineParameter = (LineParameter)list5[num2].ShapeParam;
                        list6 = MeetLines(lineTool, lineTool2, offsetShape_0.OffsetBy, offsetShape_0.OffsetInside, lineParameter.EndPoint, eArc3PDirection);
                    }
                    else if (drawObject7.ObjectType == CommonEnums.EShape.Line && drawObject8.ObjectType == CommonEnums.EShape.Curve)
                    {
                        LineTool lineTool3 = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, drawObject7.ShapeParam);
                        AssignExistingObjectId(drawObject7, lineTool3);
                        AssignExistingBevelObjects(drawObject7, lineTool3);
                        CurveTool curveTool2 = (CurveTool)ShapeFactory.CreateShape(CommonEnums.EShape.Curve, drawObject8.ShapeParam);
                        AssignExistingObjectId(drawObject8, curveTool2);
                        AssignExistingBevelObjects(drawObject8, curveTool2);
                        LineParameter lineParameter2 = (LineParameter)list5[num2].ShapeParam;
                        list6 = MeetLineCurve(lineTool3, curveTool2, offsetShape_0.OffsetBy, offsetShape_0.OffsetInside, lineParameter2.EndPoint, eArc3PDirection);
                    }
                    else if (drawObject7.ObjectType == CommonEnums.EShape.Curve && drawObject8.ObjectType == CommonEnums.EShape.Line)
                    {
                        CurveTool curveTool3 = (CurveTool)ShapeFactory.CreateShape(CommonEnums.EShape.Curve, drawObject7.ShapeParam);
                        AssignExistingObjectId(drawObject7, curveTool3);
                        AssignExistingBevelObjects(drawObject7, curveTool3);
                        LineTool lineTool4 = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, drawObject8.ShapeParam);
                        AssignExistingObjectId(drawObject8, lineTool4);
                        AssignExistingBevelObjects(drawObject8, lineTool4);
                        CurveParameter curveParameter = (CurveParameter)list5[num2].ShapeParam;
                        list6 = MeetCurveLine(drawObject6 as CurveTool ?? curveTool3, lineTool4, offsetShape_0.OffsetBy, offsetShape_0.OffsetInside, curveParameter.EndPoint, eArc3PDirection);
                    }
                    else if (drawObject7.ObjectType == CommonEnums.EShape.Curve && drawObject8.ObjectType == CommonEnums.EShape.Curve)
                    {
                        CurveTool curveTool4 = (CurveTool)ShapeFactory.CreateShape(CommonEnums.EShape.Curve, drawObject7.ShapeParam);
                        AssignExistingObjectId(drawObject7, curveTool4);
                        AssignExistingBevelObjects(drawObject7, curveTool4);
                        CurveTool curveTool5 = (CurveTool)ShapeFactory.CreateShape(CommonEnums.EShape.Curve, drawObject8.ShapeParam);
                        AssignExistingObjectId(drawObject8, curveTool5);
                        AssignExistingBevelObjects(drawObject8, curveTool5);
                        CurveParameter curveParameter2 = (CurveParameter)list5[num2].ShapeParam;
                        list6 = MeetCurveCurve(curveTool4, curveTool5, offsetShape_0.OffsetBy, offsetShape_0.OffsetInside, curveParameter2.EndPoint, eArc3PDirection);
                    }
                    else if (drawObject7.ObjectType == CommonEnums.EShape.Circle && drawObject8.ObjectType == CommonEnums.EShape.Circle)
                    {
                        list6 ??= [];
                        list6.Add(drawObject7);
                        list6.Add(drawObject8);
                    }
                    if (list6 == null || list6.Count <= 0)
                    {
                        break;
                    }
                    if (num2 > 0)
                    {
                        IDrawObject previousDrawObject = drawObject6
                            ?? throw new InvalidOperationException("The previous offset segment must exist.");
                        UnitPoint[] array = list6[0].ShapeParam.Points;
                        if (drawObject7.ObjectType == CommonEnums.EShape.Curve && ((CurveParameter)drawObject7.ShapeParam).Direction == CommonEnums.EArc3PDirection.kCW)
                        {
                            array =
                            [
                                previousDrawObject.ShapeParam.Points[2],
                                array[1],
                                array[0]
                            ];
                        }
                        else
                        {
                            ref UnitPoint reference = ref array[0];
                            reference = previousDrawObject.ShapeParam.Points[0];
                        }
                        list6[0].ShapeParam.Points = array;
                    }
                    if (list6.Count == 2)
                    {
                        list_3.Add(list6[0]);
                    }
                    else if (list6.Count > 2)
                    {
                        for (int l = 0; l < list6.Count - 1; l++)
                        {
                            list_3.Add(list6[l]);
                        }
                    }
                    drawObject6 = list6.Last();
                    if (num3 == 0)
                    {
                        IDrawObject drawObject9 = list_3.First();
                        UnitPoint[] array2 = drawObject9.ShapeParam.Points;
                        if (drawObject9.ObjectType == CommonEnums.EShape.Curve && ((CurveParameter)drawObject9.ShapeParam).Direction == CommonEnums.EArc3PDirection.kCW)
                        {
                            array2 =
                            [
                                drawObject6.ShapeParam.Points[2],
                                array2[1],
                                array2[0]
                            ];
                        }
                        else
                        {
                            ref UnitPoint reference2 = ref array2[0];
                            reference2 = drawObject6.ShapeParam.Points[0];
                        }
                        drawObject9.ShapeParam.Points = array2;
                    }
                    num2++;
                    continue;
                }
                ResolveLoops(ref list_3);
                if (offsetShape_0.CanResolveLoop)
                {
                    ReverseShapes(ref list_3);
                }
                for (int m = 0; m < list_3.Count; m++)
                {
                    IDrawObject drawObject10 = list_3[m];
                    if (drawObject10.ObjectType == CommonEnums.EShape.Curve)
                    {
                        ArcTool arcTool2 = ArcHelper.ConvertCurveToArc((CurveTool)drawObject10);
                        AssignExistingObjectId(drawObject10, arcTool2);
                        list_3[m] = arcTool2;
                    }
                }
                return list_3;
            }
            return null;
        }

        private static List<IDrawObject>? OffsetContour(OffsetShape offsetShape_0, CloseShapeTool closeShapeTool_0)
        {
            bool flag = LoopHelper.HasLoops(closeShapeTool_0);
            List<IDrawObject> list = closeShapeTool_0.CloseShapeParam.DrawingObjects.CloneWithSameId();
            if (flag)
            {
                return OffsetLoopContour(offsetShape_0, closeShapeTool_0);
            }
            if (flag)
            {
                List<IDrawObject> list2 = [];
                for (int i = 0; i < list.Count; i++)
                {
                    if (list[i].OperationMode.Mode == CommonEnums.EOperationMode.Loop)
                    {
                        IDrawObject drawObject = list[i].Clone();
                        OperationInfo operationMode = new(drawObject.OperationMode.Mode);
                        switch (drawObject.ObjectType)
                        {
                            case CommonEnums.EShape.Curve:
                                drawObject = drawObject.CloneDrawingObjectWithSameId();
                                break;
                            case CommonEnums.EShape.Line:
                                drawObject.ShapeParam.ChangeParameterOrder();
                                break;
                            case CommonEnums.EShape.Arc:
                                drawObject = ArcHelper.ConvertArcToCurve((ArcTool)drawObject, bool0: true);
                                break;
                            case CommonEnums.EShape.Circle or CommonEnums.EShape.Rectangle or
                                CommonEnums.EShape.Ellipse or CommonEnums.EShape.PolyLine or
                                CommonEnums.EShape.Polygon or CommonEnums.EShape.Text or
                                CommonEnums.EShape.ClosedShape or CommonEnums.EShape.LeadInLeadOut or
                                CommonEnums.EShape.CAMShape or CommonEnums.EShape.CuttingTool or
                                CommonEnums.EShape.Arc2 or CommonEnums.EShape.Arc3 or
                                CommonEnums.EShape.BezierCurve or CommonEnums.EShape.PolyBezierCurve or
                                CommonEnums.EShape.Remnant or CommonEnums.EShape.Dimension or
                                CommonEnums.EShape.Insert or CommonEnums.EShape.Spline or CommonEnums.EShape.MText or
                                CommonEnums.EShape.RectangleUsingHeightWidth or
                                CommonEnums.EShape.RectangleUsingStartPointEndPoint or
                                CommonEnums.EShape.LineUsingInputDialog or
                                CommonEnums.EShape.CircleUsingInputDialog or
                                CommonEnums.EShape.PolygonUsingInputDialog or
                                CommonEnums.EShape.EllipseUsingInputDialog or CommonEnums.EShape.ErrorTool or
                                CommonEnums.EShape.Point or CommonEnums.EShape.Oval or
                                CommonEnums.EShape.RadiusSlot or CommonEnums.EShape.CommonCutGuide or
                                CommonEnums.EShape.CommonCutLeadGuide or
                                CommonEnums.EShape.CommonCutLeadDirectionGuide or CommonEnums.EShape.JoinTool or
                                CommonEnums.EShape.Square or CommonEnums.EShape.EquilateralTriangle or
                                CommonEnums.EShape.Triangle or CommonEnums.EShape.IrregularShape or
                                CommonEnums.EShape.Image or CommonEnums.EShape.TextMark:
                            default:
                                break;
                        }
                        drawObject.OperationMode = operationMode;
                        list2.Add(drawObject);
                    }
                    else
                    {
                        if (list2.Count <= 0)
                        {
                            continue;
                        }
                        int num = i - 1;
                        int num2 = num - list2.Count + 1;
                        list2.Reverse();
                        foreach (IDrawObject item in list2)
                        {
                            list[num2] = item;
                            num2++;
                        }
                        list2.Clear();
                    }
                }
            }
            List<IDrawObject> list_ = [];
            for (int j = 0; j < list.Count; j++)
            {
                IDrawObject drawObject2 = list[j];
                switch (drawObject2.ObjectType)
                {
                    case CommonEnums.EShape.Spline:
                        {
                            UnitPoint[] polylinePoints2 = drawObject2.GetPolylinePoints(isAllPoints: true);
                            if (polylinePoints2[0] == polylinePoints2[^1])
                            {
                                List<UnitPoint> list4 = [.. polylinePoints2.Take(polylinePoints2.Length - 1).Distinct()];
                                list4.Add(polylinePoints2[0]);
                                polylinePoints2 = [.. list4];
                            }
                            else
                            {
                                polylinePoints2 = [.. polylinePoints2.Distinct()];
                            }
                            List<UnitPoint> list5 = DouglasPeucker.DouglasPeuckerReduction([.. polylinePoints2], 0.001);
                            polylinePoints2 = [.. list5];
                            list_.AddRange(SplineTool.GetLines(polylinePoints2));
                            break;
                        }
                    case CommonEnums.EShape.Arc:
                        {
                            ArcTool arcTool = (ArcTool)drawObject2;
                            if (arcTool.ArcParam.SweepAngle < 0.001)
                            {
                                break;
                            }
                            CurveTool curveTool = ArcHelper.ConvertArcToCurve(arcTool);
                            AssignExistingObjectId(drawObject2, curveTool);
                            drawObject2 = curveTool;
                            goto default;
                        }
                    case CommonEnums.EShape.Line or CommonEnums.EShape.Circle or CommonEnums.EShape.Ellipse or
                        CommonEnums.EShape.Polygon or CommonEnums.EShape.Text or CommonEnums.EShape.ClosedShape or
                        CommonEnums.EShape.LeadInLeadOut or CommonEnums.EShape.CAMShape or
                        CommonEnums.EShape.CuttingTool or CommonEnums.EShape.Arc2 or CommonEnums.EShape.Arc3 or
                        CommonEnums.EShape.BezierCurve or CommonEnums.EShape.PolyBezierCurve or
                        CommonEnums.EShape.Remnant or CommonEnums.EShape.Curve or CommonEnums.EShape.Dimension or
                        CommonEnums.EShape.Insert or CommonEnums.EShape.MText or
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
                        list_.Add(drawObject2);
                        break;
                    case CommonEnums.EShape.Rectangle:
                    case CommonEnums.EShape.PolyLine:
                        {
                            UnitPoint[] polylinePoints = drawObject2.GetPolylinePoints(isAllPoints: true);
                            if (polylinePoints[0] == polylinePoints[^1])
                            {
                                List<UnitPoint> list3 = [.. polylinePoints.Take(polylinePoints.Length - 1).Distinct()];
                                list3.Add(polylinePoints[0]);
                                polylinePoints = [.. list3];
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
            CommonEnums.EArc3PDirection eArc3PDirection = GetDirection(list_);
            if (offsetShape_0.OffsetInside)
            {
                if (eArc3PDirection == CommonEnums.EArc3PDirection.kCW)
                {
                    eArc3PDirection = CommonEnums.EArc3PDirection.kCCW;
                    ReverseShapes(ref list_);
                }
            }
            else if (eArc3PDirection == CommonEnums.EArc3PDirection.kCCW)
            {
                eArc3PDirection = CommonEnums.EArc3PDirection.kCW;
                ReverseShapes(ref list_);
            }
            SteelsFab.CadCam.Shared.Graphics.Geometry.RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(list_);
            IReadOnlyList<int> indicesRectangleLineCurveIntersectionOnly = GetIndicesRectangleLineCurveIntersectionOnly(boundingRectangle, list_, bool0: true);
            if (indicesRectangleLineCurveIntersectionOnly.Count > 0 && indicesRectangleLineCurveIntersectionOnly[0] != 0)
            {
                int num3 = indicesRectangleLineCurveIntersectionOnly[0];
                List<IDrawObject> list6 = [];
                for (int k = 0; k < num3; k++)
                {
                    IDrawObject drawObject3 = list_[0].Clone();
                    AssignExistingObjectId(list_[0], drawObject3);
                    list6.Add(drawObject3);
                    list_.RemoveAt(0);
                }
                list_.AddRange(list6);
            }
            List<IDrawObject> list7 = [.. list_.CloneWithSameId()];
            closeShapeTool_0 = CloseShapeTool.CreateCloseShapeFromShapes([.. list_])
                ?? throw new InvalidOperationException("The bevel contour must contain drawing objects.");
            for (int l = 0; l < list_.Count; l++)
            {
                IBevel? bevel = list_[l].ShapeParam.Bevel;
                switch (list_[l].ObjectType)
                {
                    case CommonEnums.EShape.Curve:
                        {
                            CurveParameter curveParameter_ = (CurveParameter)list_[l].ShapeParam;
                            curveParameter_ = OffsetHelper.OffsetCurve(curveParameter_, offsetShape_0.OffsetBy, offsetShape_0.OffsetInside, eArc3PDirection);
                            if (curveParameter_.Radius > 0.0)
                            {
                                list_[l].ShapeParam = curveParameter_;
                                list_[l].ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(bevel);
                                break;
                            }
                            _ = list7[l].ShapeParam;
                            LineTool tangentLineAtBisectorAngle = ArcHelper.GetTangentLineAtBisectorAngle((CurveTool)list7[l]);
                            AssignExistingObjectId(list_[l], tangentLineAtBisectorAngle);
                            list_[l] = tangentLineAtBisectorAngle;
                            IDrawObject drawObject4 = tangentLineAtBisectorAngle.Clone();
                            AssignExistingObjectId(tangentLineAtBisectorAngle, drawObject4);
                            drawObject4.ShapeParam.IsGenerated = true;
                            list7[l] = drawObject4;
                            list_[l].ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(bevel);
                            l--;
                            break;
                        }
                    case CommonEnums.EShape.Line:
                        list_[l].ShapeParam = OffsetHelper.OffsetLine((LineParameter)list_[l].ShapeParam, offsetShape_0.OffsetBy, offsetShape_0.OffsetInside, closeShapeTool_0);
                        list_[l].ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(bevel);
                        break;
                    case CommonEnums.EShape.Circle or CommonEnums.EShape.Arc or CommonEnums.EShape.Rectangle or
                        CommonEnums.EShape.Ellipse or CommonEnums.EShape.PolyLine or CommonEnums.EShape.Polygon or
                        CommonEnums.EShape.Text or CommonEnums.EShape.ClosedShape or
                        CommonEnums.EShape.LeadInLeadOut or CommonEnums.EShape.CAMShape or
                        CommonEnums.EShape.CuttingTool or CommonEnums.EShape.Arc2 or CommonEnums.EShape.Arc3 or
                        CommonEnums.EShape.BezierCurve or CommonEnums.EShape.PolyBezierCurve or
                        CommonEnums.EShape.Remnant or CommonEnums.EShape.Dimension or CommonEnums.EShape.Insert or
                        CommonEnums.EShape.Spline or CommonEnums.EShape.MText or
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
                        break;
                }
            }
            if (list_.Count < 2)
            {
                return null;
            }
            if (list_.Count == 2)
            {
                IDrawObject drawObject5 = list_[0];
                IDrawObject drawObject6 = list_[1];
                if (drawObject5.ObjectType == CommonEnums.EShape.Line && drawObject6.ObjectType == CommonEnums.EShape.Line)
                {
                    return null;
                }
            }
            IDrawObject? drawObject7 = null;
            List<IDrawObject> list_2 = [];
            List<IDrawObject>? list8 = null;
            int num4 = 0;
            while (true)
            {
                if (num4 < list_.Count)
                {
                    int num5 = (num4 + 1) % list_.Count;
                    IDrawObject drawObject8 = list_[num4];
                    IDrawObject drawObject9 = list_[num5];
                    if (drawObject8.ObjectType == CommonEnums.EShape.Line && drawObject9.ObjectType == CommonEnums.EShape.Line)
                    {
                        LineTool lineTool = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, drawObject8.ShapeParam);
                        AssignExistingObjectId(drawObject8, lineTool);
                        AssignExistingBevelObjects(drawObject8, lineTool);
                        LineTool lineTool2 = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, drawObject9.ShapeParam);
                        AssignExistingObjectId(drawObject9, lineTool2);
                        AssignExistingBevelObjects(drawObject9, lineTool2);
                        LineParameter lineParameter = (LineParameter)list7[num4].ShapeParam;
                        list8 = MeetLines(lineTool, lineTool2, offsetShape_0.OffsetBy, offsetShape_0.OffsetInside, lineParameter.EndPoint, eArc3PDirection);
                    }
                    else if (drawObject8.ObjectType == CommonEnums.EShape.Line && drawObject9.ObjectType == CommonEnums.EShape.Curve)
                    {
                        LineTool lineTool3 = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, drawObject8.ShapeParam);
                        AssignExistingObjectId(drawObject8, lineTool3);
                        AssignExistingBevelObjects(drawObject8, lineTool3);
                        CurveTool curveTool2 = (CurveTool)ShapeFactory.CreateShape(CommonEnums.EShape.Curve, drawObject9.ShapeParam);
                        AssignExistingObjectId(drawObject9, curveTool2);
                        AssignExistingBevelObjects(drawObject9, curveTool2);
                        LineParameter lineParameter2 = (LineParameter)list7[num4].ShapeParam;
                        list8 = MeetLineCurve(lineTool3, curveTool2, offsetShape_0.OffsetBy, offsetShape_0.OffsetInside, lineParameter2.EndPoint, eArc3PDirection);
                    }
                    else if (drawObject8.ObjectType == CommonEnums.EShape.Curve && drawObject9.ObjectType == CommonEnums.EShape.Line)
                    {
                        CurveTool curveTool3 = (CurveTool)ShapeFactory.CreateShape(CommonEnums.EShape.Curve, drawObject8.ShapeParam);
                        AssignExistingObjectId(drawObject8, curveTool3);
                        AssignExistingBevelObjects(drawObject8, curveTool3);
                        LineTool lineTool4 = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, drawObject9.ShapeParam);
                        AssignExistingObjectId(drawObject9, lineTool4);
                        AssignExistingBevelObjects(drawObject9, lineTool4);
                        CurveParameter curveParameter = (CurveParameter)list7[num4].ShapeParam;
                        list8 = MeetCurveLine(drawObject7 as CurveTool ?? curveTool3, lineTool4, offsetShape_0.OffsetBy, offsetShape_0.OffsetInside, curveParameter.EndPoint, eArc3PDirection);
                    }
                    else if (drawObject8.ObjectType == CommonEnums.EShape.Curve && drawObject9.ObjectType == CommonEnums.EShape.Curve)
                    {
                        CurveTool curveTool4 = (CurveTool)ShapeFactory.CreateShape(CommonEnums.EShape.Curve, drawObject8.ShapeParam);
                        AssignExistingObjectId(drawObject8, curveTool4);
                        AssignExistingBevelObjects(drawObject8, curveTool4);
                        CurveTool curveTool5 = (CurveTool)ShapeFactory.CreateShape(CommonEnums.EShape.Curve, drawObject9.ShapeParam);
                        AssignExistingObjectId(drawObject9, curveTool5);
                        AssignExistingBevelObjects(drawObject9, curveTool5);
                        CurveParameter curveParameter2 = (CurveParameter)list7[num4].ShapeParam;
                        list8 = MeetCurveCurve(curveTool4, curveTool5, offsetShape_0.OffsetBy, offsetShape_0.OffsetInside, curveParameter2.EndPoint, eArc3PDirection);
                    }
                    else if (drawObject8.ObjectType == CommonEnums.EShape.Circle && drawObject9.ObjectType == CommonEnums.EShape.Circle)
                    {
                        list8 ??= [];
                        list8.Add(drawObject8);
                        list8.Add(drawObject9);
                    }
                    if (list8 == null || list8.Count <= 0)
                    {
                        break;
                    }
                    if (num4 > 0)
                    {
                        IDrawObject previousDrawObject = drawObject7
                            ?? throw new InvalidOperationException("The previous offset segment must exist.");
                        UnitPoint[] array = list8[0].ShapeParam.Points;
                        if (drawObject8.ObjectType == CommonEnums.EShape.Curve && ((CurveParameter)drawObject8.ShapeParam).Direction == CommonEnums.EArc3PDirection.kCW)
                        {
                            array =
                            [
                                previousDrawObject.ShapeParam.Points[2],
                                array[1],
                                array[0]
                            ];
                        }
                        else
                        {
                            ref UnitPoint reference = ref array[0];
                            reference = previousDrawObject.ShapeParam.Points[0];
                        }
                        list8[0].ShapeParam.Points = array;
                    }
                    if (list8.Count == 2)
                    {
                        list_2.Add(list8[0]);
                    }
                    else if (list8.Count > 2)
                    {
                        for (int m = 0; m < list8.Count - 1; m++)
                        {
                            list_2.Add(list8[m]);
                        }
                    }
                    drawObject7 = list8.Last();
                    if (num5 == 0)
                    {
                        IDrawObject drawObject10 = list_2.First();
                        UnitPoint[] array2 = drawObject10.ShapeParam.Points;
                        if (drawObject10.ObjectType == CommonEnums.EShape.Curve && ((CurveParameter)drawObject10.ShapeParam).Direction == CommonEnums.EArc3PDirection.kCW)
                        {
                            array2 =
                            [
                                drawObject7.ShapeParam.Points[2],
                                array2[1],
                                array2[0]
                            ];
                        }
                        else
                        {
                            ref UnitPoint reference2 = ref array2[0];
                            reference2 = drawObject7.ShapeParam.Points[0];
                        }
                        drawObject10.ShapeParam.Points = array2;
                    }
                    num4++;
                    continue;
                }
                if (offsetShape_0.CanResolveLoop)
                {
                    ResolveLoops(ref list_2);
                }
                ReverseShapes(ref list_2);
                for (int n = 0; n < list_2.Count; n++)
                {
                    IDrawObject drawObject11 = list_2[n];
                    if (drawObject11.ObjectType == CommonEnums.EShape.Curve)
                    {
                        ArcTool arcTool2 = ArcHelper.ConvertCurveToArc((CurveTool)drawObject11);
                        AssignExistingObjectId(drawObject11, arcTool2);
                        list_2[n] = arcTool2;
                    }
                }
                return list_2;
            }
            return null;
        }

        private static List<IDrawObject>? OffsetLoopContour(OffsetShape offsetShape_0, CloseShapeTool closeShapeTool_0)
        {
            List<IDrawObject> list_0 = closeShapeTool_0.CloseShapeParam.DrawingObjects;
            bool flag = LoopHelper.HasLoops(list_0);
            List<List<IDrawObject>> list = [];
            if (flag)
            {
                List<IDrawObject> list2 = [];
                for (int i = 0; i < list_0.Count; i++)
                {
                    if (list_0[i].OperationMode.Mode == CommonEnums.EOperationMode.Loop)
                    {
                        IDrawObject drawObject = list_0[i].CloneDrawingObjectWithSameId();
                        OperationInfo operationMode = new(drawObject.OperationMode.Mode);
                        switch (drawObject.ObjectType)
                        {
                            case CommonEnums.EShape.Line:
                                drawObject.ShapeParam.ChangeParameterOrder();
                                break;
                            case CommonEnums.EShape.Arc:
                                drawObject = ArcHelper.ConvertArcToCurve((ArcTool)drawObject, bool0: true);
                                break;
                            case CommonEnums.EShape.Circle or CommonEnums.EShape.Rectangle or
                                CommonEnums.EShape.Ellipse or CommonEnums.EShape.PolyLine or
                                CommonEnums.EShape.Polygon or CommonEnums.EShape.Text or
                                CommonEnums.EShape.ClosedShape or CommonEnums.EShape.LeadInLeadOut or
                                CommonEnums.EShape.CAMShape or CommonEnums.EShape.CuttingTool or
                                CommonEnums.EShape.Arc2 or CommonEnums.EShape.Arc3 or
                                CommonEnums.EShape.BezierCurve or CommonEnums.EShape.PolyBezierCurve or
                                CommonEnums.EShape.Remnant or CommonEnums.EShape.Curve or
                                CommonEnums.EShape.Dimension or CommonEnums.EShape.Insert or
                                CommonEnums.EShape.Spline or CommonEnums.EShape.MText or
                                CommonEnums.EShape.RectangleUsingHeightWidth or
                                CommonEnums.EShape.RectangleUsingStartPointEndPoint or
                                CommonEnums.EShape.LineUsingInputDialog or
                                CommonEnums.EShape.CircleUsingInputDialog or
                                CommonEnums.EShape.PolygonUsingInputDialog or
                                CommonEnums.EShape.EllipseUsingInputDialog or CommonEnums.EShape.ErrorTool or
                                CommonEnums.EShape.Point or CommonEnums.EShape.Oval or
                                CommonEnums.EShape.RadiusSlot or CommonEnums.EShape.CommonCutGuide or
                                CommonEnums.EShape.CommonCutLeadGuide or
                                CommonEnums.EShape.CommonCutLeadDirectionGuide or CommonEnums.EShape.JoinTool or
                                CommonEnums.EShape.Square or CommonEnums.EShape.EquilateralTriangle or
                                CommonEnums.EShape.Triangle or CommonEnums.EShape.IrregularShape or
                                CommonEnums.EShape.Image or CommonEnums.EShape.TextMark:
                            default:
                                break;
                        }
                        drawObject.OperationMode = operationMode;
                        list2.Add(drawObject);
                        if (i != list_0.Count - 1)
                        {
                            continue;
                        }
                        int num = i;
                        int num2 = num - list2.Count + 1;
                        list2.Reverse();
                        foreach (IDrawObject item in list2)
                        {
                            list_0[num2] = item;
                            num2++;
                        }
                        if (list2.Count == 3)
                        {
                            list2.ForEach(idrawObject_0 =>
                            {
                                _ = list_0.Remove(idrawObject_0);
                            });
                            list.Add([.. list2]);
                        }
                        else
                        {
                            List<IDrawObject> list3 = [.. list2.Skip(1).Take(3)];
                            list3.ForEach(idrawObject_0 =>
                            {
                                _ = list_0.Remove(idrawObject_0);
                            });
                            list.Add(list3);
                        }
                        list2.Clear();
                    }
                    else
                    {
                        if (list2.Count <= 0)
                        {
                            continue;
                        }
                        int num3 = i - 1;
                        int num4 = num3 - list2.Count + 1;
                        list2.Reverse();
                        foreach (IDrawObject item2 in list2)
                        {
                            list_0[num4] = item2;
                            num4++;
                        }
                        if (list2.Count == 3)
                        {
                            list2.ForEach(idrawObject_0 =>
                            {
                                _ = list_0.Remove(idrawObject_0);
                            });
                            i -= list2.Count + 1;
                            list.Add([.. list2]);
                        }
                        else
                        {
                            List<IDrawObject> list4 = [.. list2.Skip(1).Take(3)];
                            list4.ForEach(idrawObject_0 =>
                            {
                                _ = list_0.Remove(idrawObject_0);
                            });
                            i -= list4.Count + 1;
                            list.Add(list4);
                        }
                        list2.Clear();
                    }
                }
            }
            List<List<IDrawObject>> list5 = [];
            for (int num5 = 0; num5 < list.Count; num5++)
            {
                List<IDrawObject> list6 = list[num5];
                list6.ForEach(idrawObject_0 =>
                {
                    idrawObject_0.OperationMode.Mode = CommonEnums.EOperationMode.Cutting;
                });
                CloseShapeTool closeShapeTool_1 = CloseShapeTool.CreateCloseShapeFromShapes(list6)
                    ?? throw new InvalidOperationException("The offset contour must contain drawing objects.");
                List<IDrawObject>? list7 = OffsetContour(offsetShape_0, closeShapeTool_1);
                if (list7 == null)
                {
                    continue;
                }
                List<IDrawObject> list8 = list7;
                for (int num6 = 0; num6 < list8.Count; num6++)
                {
                    IDrawObject drawObject2 = list8[num6];
                    if (drawObject2.ObjectType == CommonEnums.EShape.Arc)
                    {
                        ArcTool arcTool_ = (ArcTool)drawObject2;
                        drawObject2 = ArcHelper.ConvertArcToCurve(arcTool_, bool0: true);
                    }
                    drawObject2.OperationMode.Mode = CommonEnums.EOperationMode.Loop;
                    list8[num6] = drawObject2;
                }
                list5.Add(list8);
            }
            List<IDrawObject> list_1 = [];
            for (int num7 = 0; num7 < list_0.Count; num7++)
            {
                IDrawObject drawObject3 = list_0[num7];
                switch (drawObject3.ObjectType)
                {
                    case CommonEnums.EShape.Spline:
                        {
                            UnitPoint[] polylinePoints2 = drawObject3.GetPolylinePoints(isAllPoints: true);
                            if (polylinePoints2[0] == polylinePoints2[^1])
                            {
                                List<UnitPoint> list10 = [.. polylinePoints2.Take(polylinePoints2.Length - 1).Distinct()];
                                list10.Add(polylinePoints2[0]);
                                polylinePoints2 = [.. list10];
                            }
                            else
                            {
                                polylinePoints2 = [.. polylinePoints2.Distinct()];
                            }
                            List<UnitPoint> list11 = DouglasPeucker.DouglasPeuckerReduction([.. polylinePoints2], 0.001);
                            polylinePoints2 = [.. list11];
                            list_1.AddRange(SplineTool.GetLines(polylinePoints2));
                            break;
                        }
                    case CommonEnums.EShape.Arc:
                        {
                            ArcTool arcTool = (ArcTool)drawObject3;
                            if (arcTool.ArcParam.SweepAngle < 0.001)
                            {
                                break;
                            }
                            CurveTool curveTool = ArcHelper.ConvertArcToCurve(arcTool);
                            AssignExistingObjectId(drawObject3, curveTool);
                            drawObject3 = curveTool;
                            goto default;
                        }
                    case CommonEnums.EShape.Line or CommonEnums.EShape.Circle or CommonEnums.EShape.Ellipse or
                        CommonEnums.EShape.Polygon or CommonEnums.EShape.Text or CommonEnums.EShape.ClosedShape or
                        CommonEnums.EShape.LeadInLeadOut or CommonEnums.EShape.CAMShape or
                        CommonEnums.EShape.CuttingTool or CommonEnums.EShape.Arc2 or CommonEnums.EShape.Arc3 or
                        CommonEnums.EShape.BezierCurve or CommonEnums.EShape.PolyBezierCurve or
                        CommonEnums.EShape.Remnant or CommonEnums.EShape.Curve or CommonEnums.EShape.Dimension or
                        CommonEnums.EShape.Insert or CommonEnums.EShape.MText or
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
                        list_1.Add(drawObject3);
                        break;
                    case CommonEnums.EShape.Rectangle:
                    case CommonEnums.EShape.PolyLine:
                        {
                            UnitPoint[] polylinePoints = drawObject3.GetPolylinePoints(isAllPoints: true);
                            if (polylinePoints[0] == polylinePoints[^1])
                            {
                                List<UnitPoint> list9 = [.. polylinePoints.Take(polylinePoints.Length - 1).Distinct()];
                                list9.Add(polylinePoints[0]);
                                polylinePoints = [.. list9];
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
            CommonEnums.EArc3PDirection eArc3PDirection = GetDirection(list_1);
            list_1 = ArrangeShapesInContinuousOrder(list_1, eArc3PDirection, bool0: true);
            if (offsetShape_0.OffsetInside)
            {
                if (eArc3PDirection == CommonEnums.EArc3PDirection.kCW)
                {
                    eArc3PDirection = CommonEnums.EArc3PDirection.kCCW;
                    ReverseShapes(ref list_1);
                }
            }
            else if (eArc3PDirection == CommonEnums.EArc3PDirection.kCCW)
            {
                eArc3PDirection = CommonEnums.EArc3PDirection.kCW;
                ReverseShapes(ref list_1);
            }
            SteelsFab.CadCam.Shared.Graphics.Geometry.RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(list_1);
            IReadOnlyList<int> indicesRectangleLineCurveIntersectionOnly = GetIndicesRectangleLineCurveIntersectionOnly(boundingRectangle, list_1, bool0: true);
            if (indicesRectangleLineCurveIntersectionOnly.Count > 0 && indicesRectangleLineCurveIntersectionOnly[0] != 0)
            {
                int num8 = indicesRectangleLineCurveIntersectionOnly[0];
                List<IDrawObject> list12 = [];
                for (int num9 = 0; num9 < num8; num9++)
                {
                    IDrawObject drawObject4 = list_1[0].Clone();
                    AssignExistingObjectId(list_1[0], drawObject4);
                    list12.Add(drawObject4);
                    list_1.RemoveAt(0);
                }
                list_1.AddRange(list12);
            }
            List<IDrawObject> list13 = [.. list_1.CloneWithSameId()];
            closeShapeTool_0 = CloseShapeTool.CreateCloseShapeFromShapes([.. list_1])
                ?? throw new InvalidOperationException("The bevel contour must contain drawing objects.");
            for (int num10 = 0; num10 < list_1.Count; num10++)
            {
                IBevel? bevel = list_1[num10].ShapeParam.Bevel;
                switch (list_1[num10].ObjectType)
                {
                    case CommonEnums.EShape.Curve:
                        {
                            CurveParameter curveParameter_ = (CurveParameter)list_1[num10].ShapeParam;
                            curveParameter_ = OffsetHelper.OffsetCurve(curveParameter_, offsetShape_0.OffsetBy, offsetShape_0.OffsetInside, eArc3PDirection);
                            if (curveParameter_.Radius > 0.0)
                            {
                                list_1[num10].ShapeParam = curveParameter_;
                                list_1[num10].ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(bevel);
                                break;
                            }
                            CurveParameter curveParameter = list13[num10].ShapeParam as CurveParameter
                                ?? throw new InvalidOperationException("A curve object must have a curve parameter.");
                            LineTool line = LineTool.GetLine(new LineParameter(curveParameter.StartPoint, curveParameter.EndPoint));
                            AssignExistingObjectId(list_1[num10], line);
                            list_1[num10] = line;
                            IDrawObject drawObject5 = line.Clone();
                            AssignExistingObjectId(line, drawObject5);
                            drawObject5.ShapeParam.IsGenerated = true;
                            list13[num10] = drawObject5;
                            list_1[num10].ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(bevel);
                            num10--;
                            break;
                        }
                    case CommonEnums.EShape.Line:
                        list_1[num10].ShapeParam = OffsetHelper.OffsetLine((LineParameter)list_1[num10].ShapeParam, offsetShape_0.OffsetBy, offsetShape_0.OffsetInside, closeShapeTool_0);
                        list_1[num10].ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(bevel);
                        break;
                    case CommonEnums.EShape.Circle or CommonEnums.EShape.Arc or CommonEnums.EShape.Rectangle or
                        CommonEnums.EShape.Ellipse or CommonEnums.EShape.PolyLine or CommonEnums.EShape.Polygon or
                        CommonEnums.EShape.Text or CommonEnums.EShape.ClosedShape or
                        CommonEnums.EShape.LeadInLeadOut or CommonEnums.EShape.CAMShape or
                        CommonEnums.EShape.CuttingTool or CommonEnums.EShape.Arc2 or CommonEnums.EShape.Arc3 or
                        CommonEnums.EShape.BezierCurve or CommonEnums.EShape.PolyBezierCurve or
                        CommonEnums.EShape.Remnant or CommonEnums.EShape.Dimension or CommonEnums.EShape.Insert or
                        CommonEnums.EShape.Spline or CommonEnums.EShape.MText or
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
                        break;
                }
            }
            if (list_1.Count < 2)
            {
                return null;
            }
            if (list_1.Count == 2)
            {
                IDrawObject drawObject6 = list_1[0];
                IDrawObject drawObject7 = list_1[1];
                if (drawObject6.ObjectType == CommonEnums.EShape.Line && drawObject7.ObjectType == CommonEnums.EShape.Line)
                {
                    return null;
                }
            }
            IDrawObject? drawObject8 = null;
            List<IDrawObject> list_2 = [];
            List<IDrawObject>? list14 = null;
            int num11 = 0;
            while (true)
            {
                if (num11 < list_1.Count)
                {
                    int num12 = (num11 + 1) % list_1.Count;
                    IDrawObject drawObject9 = list_1[num11];
                    IDrawObject drawObject10 = list_1[num12];
                    if (drawObject9.ObjectType == CommonEnums.EShape.Line && drawObject10.ObjectType == CommonEnums.EShape.Line)
                    {
                        LineTool lineTool = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, drawObject9.ShapeParam);
                        AssignExistingObjectId(drawObject9, lineTool);
                        AssignExistingBevelObjects(drawObject9, lineTool);
                        LineTool lineTool2 = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, drawObject10.ShapeParam);
                        AssignExistingObjectId(drawObject10, lineTool2);
                        AssignExistingBevelObjects(drawObject10, lineTool2);
                        LineParameter lineParameter = (LineParameter)list13[num11].ShapeParam;
                        list14 = MeetLines(lineTool, lineTool2, offsetShape_0.OffsetBy, offsetShape_0.OffsetInside, lineParameter.EndPoint, eArc3PDirection);
                    }
                    else if (drawObject9.ObjectType == CommonEnums.EShape.Line && drawObject10.ObjectType == CommonEnums.EShape.Curve)
                    {
                        LineTool lineTool3 = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, drawObject9.ShapeParam);
                        AssignExistingObjectId(drawObject9, lineTool3);
                        AssignExistingBevelObjects(drawObject9, lineTool3);
                        CurveTool curveTool2 = (CurveTool)ShapeFactory.CreateShape(CommonEnums.EShape.Curve, drawObject10.ShapeParam);
                        AssignExistingObjectId(drawObject10, curveTool2);
                        AssignExistingBevelObjects(drawObject10, curveTool2);
                        LineParameter lineParameter2 = (LineParameter)list13[num11].ShapeParam;
                        list14 = MeetLineCurve(lineTool3, curveTool2, offsetShape_0.OffsetBy, offsetShape_0.OffsetInside, lineParameter2.EndPoint, eArc3PDirection);
                    }
                    else if (drawObject9.ObjectType == CommonEnums.EShape.Curve && drawObject10.ObjectType == CommonEnums.EShape.Line)
                    {
                        CurveTool curveTool3 = (CurveTool)ShapeFactory.CreateShape(CommonEnums.EShape.Curve, drawObject9.ShapeParam);
                        AssignExistingObjectId(drawObject9, curveTool3);
                        AssignExistingBevelObjects(drawObject9, curveTool3);
                        LineTool lineTool4 = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, drawObject10.ShapeParam);
                        AssignExistingObjectId(drawObject10, lineTool4);
                        AssignExistingBevelObjects(drawObject10, lineTool4);
                        CurveParameter curveParameter2 = (CurveParameter)list13[num11].ShapeParam;
                        list14 = MeetCurveLine(drawObject8 as CurveTool ?? curveTool3, lineTool4, offsetShape_0.OffsetBy, offsetShape_0.OffsetInside, curveParameter2.EndPoint, eArc3PDirection);
                    }
                    else if (drawObject9.ObjectType == CommonEnums.EShape.Curve && drawObject10.ObjectType == CommonEnums.EShape.Curve)
                    {
                        CurveTool curveTool4 = (CurveTool)ShapeFactory.CreateShape(CommonEnums.EShape.Curve, drawObject9.ShapeParam);
                        AssignExistingObjectId(drawObject9, curveTool4);
                        AssignExistingBevelObjects(drawObject9, curveTool4);
                        CurveTool curveTool5 = (CurveTool)ShapeFactory.CreateShape(CommonEnums.EShape.Curve, drawObject10.ShapeParam);
                        AssignExistingObjectId(drawObject10, curveTool5);
                        AssignExistingBevelObjects(drawObject10, curveTool5);
                        CurveParameter curveParameter3 = (CurveParameter)list13[num11].ShapeParam;
                        list14 = MeetCurveCurve(curveTool4, curveTool5, offsetShape_0.OffsetBy, offsetShape_0.OffsetInside, curveParameter3.EndPoint, eArc3PDirection);
                    }
                    else if (drawObject9.ObjectType == CommonEnums.EShape.Circle && drawObject10.ObjectType == CommonEnums.EShape.Circle)
                    {
                        list14 ??= [];
                        list14.Add(drawObject9);
                        list14.Add(drawObject10);
                    }
                    if (list14 == null || list14.Count <= 0)
                    {
                        break;
                    }
                    if (num11 > 0)
                    {
                        IDrawObject previousDrawObject = drawObject8
                            ?? throw new InvalidOperationException("The previous offset segment must exist.");
                        UnitPoint[] array = list14[0].ShapeParam.Points;
                        if (drawObject9.ObjectType == CommonEnums.EShape.Curve && ((CurveParameter)drawObject9.ShapeParam).Direction == CommonEnums.EArc3PDirection.kCW)
                        {
                            array =
                            [
                                previousDrawObject.ShapeParam.Points[2],
                                array[1],
                                array[0]
                            ];
                        }
                        else
                        {
                            ref UnitPoint reference = ref array[0];
                            reference = previousDrawObject.ShapeParam.Points[0];
                        }
                        list14[0].ShapeParam.Points = array;
                    }
                    if (list14.Count == 2)
                    {
                        list_2.Add(list14[0]);
                    }
                    else if (list14.Count > 2)
                    {
                        for (int num13 = 0; num13 < list14.Count - 1; num13++)
                        {
                            list_2.Add(list14[num13]);
                        }
                    }
                    drawObject8 = list14.Last();
                    if (num12 == 0)
                    {
                        IDrawObject drawObject11 = list_2.First();
                        UnitPoint[] array2 = drawObject11.ShapeParam.Points;
                        if (drawObject11.ObjectType == CommonEnums.EShape.Curve && ((CurveParameter)drawObject11.ShapeParam).Direction == CommonEnums.EArc3PDirection.kCW)
                        {
                            array2 =
                            [
                                drawObject8.ShapeParam.Points[2],
                                array2[1],
                                array2[0]
                            ];
                        }
                        else
                        {
                            ref UnitPoint reference2 = ref array2[0];
                            reference2 = drawObject8.ShapeParam.Points[0];
                        }
                        drawObject11.ShapeParam.Points = array2;
                    }
                    num11++;
                    continue;
                }
                ResolveLoops(ref list_2);
                ReverseShapes(ref list_2);
                for (int num14 = 0; num14 < list_2.Count; num14++)
                {
                    IDrawObject drawObject12 = list_2[num14];
                    if (drawObject12.ObjectType == CommonEnums.EShape.Curve)
                    {
                        ArcTool arcTool2 = ArcHelper.ConvertCurveToArc((CurveTool)drawObject12);
                        AssignExistingObjectId(drawObject12, arcTool2);
                        list_2[num14] = arcTool2;
                    }
                }
                list5.ForEach(collection =>
                {
                    list_2.AddRange(collection);
                });
                return list_2;
            }
            return null;
        }

        private static void AddShapeEndPoints(List<PointOfShape> list_0, IDrawObject idrawObject_0)
        {
            PointOfShape pointOfShape = new()
            {
                DrawObject = idrawObject_0,
                PointOfObject = GetStartPoint(idrawObject_0),
                WhichPoint = CommonEnums.EShapePoints.Start
            };
            PointOfShape item = pointOfShape;
            list_0.Add(item);
            PointOfShape pointOfShape2 = new()
            {
                DrawObject = idrawObject_0,
                PointOfObject = GetEndPoint(idrawObject_0),
                WhichPoint = CommonEnums.EShapePoints.End
            };
            PointOfShape item2 = pointOfShape2;
            list_0.Add(item2);
        }

        public static UnitPoint GetStartPoint(IDrawObject? idrawObject0)
        {
            return GetEndpointCoordinates(idrawObject0)?.Start ?? UnitPoint.Empty;
        }

        public static UnitPoint GetEndPoint(IDrawObject? idrawObject0)
        {
            return GetEndpointCoordinates(idrawObject0)?.End ?? UnitPoint.Empty;
        }

        public static StartPointEndPointPair? GetStartPointEndPointPair(IDrawObject? idrawObject0)
        {
            return GetEndpointCoordinates(idrawObject0, useSplineSamples: true) is { } endpoints
                ? new StartPointEndPointPair { StartPoint = endpoints.Start, EndPoint = endpoints.End }
                : null;
        }

        private static (UnitPoint Start, UnitPoint End)? GetEndpointCoordinates(IDrawObject? shape, bool useSplineSamples = false)
        {
            return shape switch
            {
                null => null,
                { ObjectType: CommonEnums.EShape.Curve, ShapeParam: CurveParameter curve } => (curve.StartPoint, curve.EndPoint),
                { ObjectType: CommonEnums.EShape.Arc3, ShapeParam: Arc3Parameter arc } => (arc.P1, arc.P3),
                { ObjectType: CommonEnums.EShape.Line, ShapeParam: LineParameter line } => (line.StartPoint, line.EndPoint),
                { ObjectType: CommonEnums.EShape.Arc or CommonEnums.EShape.Arc2, ShapeParam: ArcParameter arc } => (arc.StartPoint, arc.EndPoint),
                { ObjectType: CommonEnums.EShape.Ellipse, ShapeParam: EllipseParameter ellipse } => (ellipse.GetRotatedStartPoint(), ellipse.GetRotatedEndPoint()),
                { ObjectType: CommonEnums.EShape.Spline, ShapeParam: SplineParameter spline } when useSplineSamples =>
                    spline.SplinePoints is { Count: > 0 } samples ? (samples[0], samples[^1]) : null,
                _ => shape.ShapeParam?.Points is { Length: > 0 } points ? (points[0], points[^1]) : null
            };
        }

        public static List<StartPointEndPointPair?> GetStartPointEdnPointPairCollection(IReadOnlyList<IDrawObject> list0)
        {
            ArgumentNullException.ThrowIfNull(list0);
            StartPointEndPointPair?[] endpoints = new StartPointEndPointPair?[list0.Count];
            _ = Parallel.For(0, list0.Count, index =>
            {
                endpoints[index] = GetStartPointEndPointPair(list0[index]);
            });
            return [.. endpoints];
        }

        public static List<List<IDrawObject>> ArrangeShapesInContinuousOrder(IReadOnlyList<IDrawObject> list0, double double1, bool bool0)
        {
            List<List<IDrawObject>> list = [];
            List<IDrawObject> list2 = [.. list0];
            ArgumentNullException.ThrowIfNull(list0);
            for (int i = 0; i < list0.Count; i++)
            {
                IDrawObject drawObject = list0[i];
                if (drawObject.IsCloseShape)
                {
                    List<IDrawObject> list3 = [drawObject];
                    CloseShapeTool? closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(list3, bool0);
                    if (closeShapeTool != null)
                    {
                        _ = list2.Remove(drawObject);
                        list.Add([.. closeShapeTool.CloseShapeParam.DrawingObjects]);
                    }
                }
            }
            List<IDrawObject> list4 = [];
            for (int j = 0; j < list2.Count; j++)
            {
                IDrawObject drawObject2 = list2[j];
                switch (drawObject2.ObjectType)
                {
                    case CommonEnums.EShape.Arc2:
                    case CommonEnums.EShape.Arc3:
                        drawObject2 = ArcHelper.ConvertArc3ToCurve((Arc3Tool)drawObject2, bool0);
                        goto default;
                    case CommonEnums.EShape.Arc:
                        drawObject2 = ArcHelper.ConvertArcToCurve((ArcTool)drawObject2, bool0);
                        goto default;
                    case CommonEnums.EShape.Line or CommonEnums.EShape.Circle or CommonEnums.EShape.Ellipse or
                        CommonEnums.EShape.Polygon or CommonEnums.EShape.Text or CommonEnums.EShape.ClosedShape or
                        CommonEnums.EShape.LeadInLeadOut or CommonEnums.EShape.CAMShape or
                        CommonEnums.EShape.CuttingTool or CommonEnums.EShape.BezierCurve or
                        CommonEnums.EShape.PolyBezierCurve or CommonEnums.EShape.Remnant or
                        CommonEnums.EShape.Curve or CommonEnums.EShape.Dimension or CommonEnums.EShape.Insert or
                        CommonEnums.EShape.Spline or CommonEnums.EShape.MText or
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
                        list4.Add(drawObject2);
                        break;
                    case CommonEnums.EShape.Rectangle:
                    case CommonEnums.EShape.PolyLine:
                        {
                            UnitPoint[] polylinePoints = drawObject2.GetPolylinePoints(isAllPoints: true);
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
                            list4.AddRange(PolyLineTool.GetLines(polylinePoints));
                            break;
                        }
                }
            }
            if (list4.IsNullOrEmpty())
            {
                return list;
            }
            List<IDrawObject> list6 = [.. list4];
            double num = list0.Min(Utils.CalculatePerimeter);
            if (num < double1)
            {
                double1 = num / 2.0;
            }
            List<IDrawObject> list7 = [];
            for (int num2 = 0; num2 < list6.Count; num2++)
            {
                IDrawObject drawObject3 = list6[num2];
                UnitPoint[] polylinePoints2 = drawObject3.GetPolylinePoints(isAllPoints: false);
                UnitPoint unitPoint = polylinePoints2[0];
                UnitPoint unitPoint2 = polylinePoints2[^1];
                _ = list4.Remove(drawObject3);
                list7.Add(drawObject3);
                for (int num3 = 0; num3 < list4.Count; num3++)
                {
                    IDrawObject drawObject4 = list4[num3];
                    UnitPoint[] polylinePoints3 = drawObject4.GetPolylinePoints(isAllPoints: false);
                    UnitPoint unitPoint3 = polylinePoints3[0];
                    UnitPoint unitPoint4 = polylinePoints3[^1];
                    if (unitPoint2.IsConnected(unitPoint3, double1))
                    {
                        list7.Add(drawObject4);
                        _ = list6.Remove(drawObject4);
                        unitPoint2 = unitPoint4;
                        _ = list4.Remove(drawObject4);
                        num3 = -1;
                    }
                    else if (unitPoint2.IsConnected(unitPoint4, double1))
                    {
                        drawObject4.ShapeParam.ChangeParameterOrder();
                        list7.Add(drawObject4);
                        _ = list6.Remove(drawObject4);
                        unitPoint2 = unitPoint3;
                        _ = list4.Remove(drawObject4);
                        num3 = -1;
                    }
                    else if (unitPoint.IsConnected(unitPoint4, double1))
                    {
                        list7.Insert(0, drawObject4);
                        _ = list6.Remove(drawObject4);
                        unitPoint = unitPoint3;
                        _ = list4.Remove(drawObject4);
                        num3 = -1;
                    }
                    else if (unitPoint.IsConnected(unitPoint3, double1))
                    {
                        drawObject4.ShapeParam.ChangeParameterOrder();
                        list7.Insert(0, drawObject4);
                        _ = list6.Remove(drawObject4);
                        unitPoint = unitPoint4;
                        _ = list4.Remove(drawObject4);
                        num3 = -1;
                    }
                }
                for (int num4 = 0; num4 < list7.Count; num4++)
                {
                    if (list7[num4] is CurveTool { ObjectType: CommonEnums.EShape.Curve } curve)
                    {
                        list7[num4] = ArcHelper.ConvertCurveToArc(curve, bool0);
                    }
                }
                CloseShapeTool? closeShapeTool2 = CloseShapeTool.CreateCloseShapeFromShapes(list7);
                if (closeShapeTool2 != null)
                {
                    list.Add([.. closeShapeTool2.CloseShapeParam.DrawingObjects]);
                    list7.Clear();
                }
            }
            return list;
        }

        public static void ArrangeShapesInStartEndFormat(ref List<IDrawObject> list0)
        {
            ArgumentNullException.ThrowIfNull(list0);
            ConnectShapePair(ref list0);
        }

        private static void ConnectShapePair(ref List<IDrawObject> list_0)
        {
            if (list_0.Count == 2)
            {
                IDrawObject drawObject = list_0[0];
                IDrawObject drawObject2 = list_0[1];
                if (drawObject.ObjectType == CommonEnums.EShape.Circle || drawObject2.ObjectType == CommonEnums.EShape.Circle)
                {
                    return;
                }
                UnitPoint startPoint = GetStartPoint(drawObject);
                UnitPoint endPoint = GetEndPoint(drawObject);
                UnitPoint startPoint2 = GetStartPoint(drawObject2);
                UnitPoint endPoint2 = GetEndPoint(drawObject2);
                if (startPoint.IsConnected(endPoint2) && endPoint.IsConnected(startPoint2))
                {
                    return;
                }
                _ = new List<VertexConnection>();
                double double_ = double.NaN;
                if (startPoint.IsConnected(endPoint2, CommonConstants.ArrangeTolerance, ref double_) && endPoint.IsConnected(startPoint2, CommonConstants.ArrangeTolerance, ref double_))
                {
                    return;
                }
            }
            for (int i = 0; i < list_0.Count - 1; i++)
            {
                IDrawObject drawObject = list_0[i];
                IDrawObject drawObject2 = list_0[i + 1];
                if (drawObject.ObjectType == CommonEnums.EShape.Circle || drawObject2.ObjectType == CommonEnums.EShape.Circle)
                {
                    continue;
                }
                if (drawObject.ObjectType == CommonEnums.EShape.Line)
                {
                    if (drawObject2.ObjectType == CommonEnums.EShape.Line)
                    {
                        ConnectLineToLine((LineTool)drawObject, (LineTool)drawObject2);
                    }
                    else
                    {
                        ConnectLineToCurve((LineTool)drawObject, (CurveTool)drawObject2, bool_0: true);
                    }
                }
                else if (drawObject2.ObjectType == CommonEnums.EShape.Line)
                {
                    ConnectLineToCurve((LineTool)drawObject2, (CurveTool)drawObject, bool_0: false);
                }
                else
                {
                    ConnectCurveToCurve((CurveTool)drawObject, (CurveTool)drawObject2);
                }
            }
        }

        public static void ArrangeConnectedShapesInStartEndFormat(IDrawObject idrawObject0, IDrawObject idrawObject1)
        {
            if (idrawObject0 != null && idrawObject1 != null && !IsObjectsConnected(idrawObject0, idrawObject1, bool0: false, bool1: true))
            {
                if (IsObjectsConnected(idrawObject0, idrawObject1, bool0: true, bool1: true))
                {
                    idrawObject0.ShapeParam.ChangeParameterOrder();
                }
                else if (IsObjectsConnected(idrawObject0, idrawObject1, bool0: true, bool1: false))
                {
                    idrawObject0.ShapeParam.ChangeParameterOrder();
                    idrawObject1.ShapeParam.ChangeParameterOrder();
                }
                else if (IsObjectsConnected(idrawObject0, idrawObject1, bool0: false, bool1: false))
                {
                    idrawObject1.ShapeParam.ChangeParameterOrder();
                }
            }
        }

        public static List<IDrawObject> ArrangeShapesInContinuousOrder(IReadOnlyList<IDrawObject> list0, CommonEnums.EArc3PDirection eArc3PDirection0)
        {
            List<IDrawObject> list_1 = [];
            ArgumentNullException.ThrowIfNull(list0);
            for (int i = 0; i < list0.Count; i++)
            {
                IDrawObject drawObject = list0[i];
                switch (drawObject.ObjectType)
                {
                    case CommonEnums.EShape.Arc:
                        {
                            ArcTool arcTool_ = (ArcTool)drawObject;
                            drawObject = ArcHelper.ConvertArcToCurve(arcTool_);
                            goto default;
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
                        list_1.Add(drawObject);
                        break;
                    case CommonEnums.EShape.Rectangle:
                    case CommonEnums.EShape.PolyLine:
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
            if (list_1 != null && list_1.Count != 0)
            {
                ArrangeShapesInStartEndFormat(ref list_1);
                CommonEnums.EArc3PDirection direction = GetDirection(list_1, [CommonEnums.EOperationMode.Loop]);
                if (eArc3PDirection0 != direction)
                {
                    ReverseShapes(ref list_1);
                }
                return list_1;
            }
            return list_1 ?? [];
        }

        public static List<IDrawObject> ArrangeShapesInContinuousOrder(IReadOnlyList<IDrawObject> list0, CommonEnums.EArc3PDirection eArc3PDirection0, bool bool0)
        {
            List<IDrawObject> list_1 = [];
            ArgumentNullException.ThrowIfNull(list0);
            for (int i = 0; i < list0.Count; i++)
            {
                IDrawObject drawObject = list0[i];
                switch (drawObject.ObjectType)
                {
                    case CommonEnums.EShape.Arc:
                        {
                            ArcTool arcTool_ = (ArcTool)drawObject;
                            CurveTool curveTool = ArcHelper.ConvertArcToCurve(arcTool_);
                            if (bool0)
                            {
                                AssignExistingObjectId(drawObject, curveTool);
                            }
                            drawObject = curveTool;
                            goto default;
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
                        list_1.Add(drawObject);
                        break;
                    case CommonEnums.EShape.Rectangle:
                    case CommonEnums.EShape.PolyLine:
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
            if (list_1 != null && list_1.Count != 0)
            {
                ArrangeShapesInStartEndFormat(ref list_1);
                CommonEnums.EArc3PDirection direction = GetDirection(list_1, [CommonEnums.EOperationMode.Loop]);
                if (eArc3PDirection0 != direction)
                {
                    ReverseShapes(ref list_1);
                }
                return list_1;
            }
            return list_1 ?? [];
        }

        public static List<IDrawObject> ArrangeShapesInContinuousOrderExtended(List<IDrawObject> list0, CommonEnums.EArc3PDirection eArc3PDirection0, double double1 = 0.0001)
        {
            list0 = [.. list0.Where(drawObject3 => drawObject3.OperationMode.Mode != CommonEnums.EOperationMode.Marking)];
            list0 = [.. list0.Where(drawObject3 => drawObject3.OperationMode.Mode != CommonEnums.EOperationMode.OpenShape)];
            list0 = [.. list0.Where(drawObject3 => drawObject3.ObjectType != CommonEnums.EShape.Dimension)];
            list0 = [.. list0.Where(drawObject3 => drawObject3.ObjectType != CommonEnums.EShape.Insert)];
            list0 = [.. list0.Where(drawObject3 => drawObject3.ObjectType != CommonEnums.EShape.MText)];
            List<IDrawObject> list_1 = [];
            for (int num = 0; num < list0.Count; num++)
            {
                IDrawObject drawObject = list0[num];
                switch (drawObject.ObjectType)
                {
                    case CommonEnums.EShape.Arc:
                        {
                            ArcTool arcTool_ = (ArcTool)drawObject;
                            drawObject = ArcHelper.ConvertArcToCurve(arcTool_);
                            goto default;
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
                        list_1.Add(drawObject);
                        break;
                    case CommonEnums.EShape.Rectangle:
                    case CommonEnums.EShape.PolyLine:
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
            if (list_1 != null && list_1.Count != 0)
            {
                List<CloseShapeTool> list2 = [];
                List<PointOfShape> list_2 = [];
                list_1.ForEach(drawObject3 =>
                {
                    if (drawObject3.ObjectType != CommonEnums.EShape.Line || PointHelper.Distance(drawObject3.ShapeParam.Points[0], drawObject3.ShapeParam.Points[1]) != 0.0)
                    {
                        AddShapeEndPoints(list_2, drawObject3);
                    }
                });
                IDrawObject? drawObject2 = null;
                UnitPoint unitPoint_0 = UnitPoint.Empty;
                CommonEnums.EShapePoints eShapePoints_0 = CommonEnums.EShapePoints.Start;
                CloseShapeTool? closeShapeTool = null;
                bool flag = true;
                while (list_2.Count > 0)
                {
                    if (drawObject2 == null)
                    {
                        int num2 = -1;
                        while (num2 < list_2.Count - 1)
                        {
                            num2++;
                            if (list_2[num2].DrawObject.OperationMode.Mode != CommonEnums.EOperationMode.Loop)
                            {
                                break;
                            }
                        }
                        drawObject2 = list_2[num2].DrawObject;
                        unitPoint_0 = list_2[num2].PointOfObject;
                        eShapePoints_0 = list_2[num2].WhichPoint;
                        list_2.RemoveAt(num2);
                        CloseShapeTool newCloseShapeTool = CreateSingleShapeContour(drawObject2);
                        closeShapeTool = newCloseShapeTool;
                        list2.Add(newCloseShapeTool);
                    }
                    CloseShapeTool activeCloseShapeTool = closeShapeTool ?? throw new InvalidOperationException("The current close shape must be initialized before adding connected objects.");
                    int num3 = list_2.FindIndex(pointOfShape4 => pointOfShape4.PointOfObject.IsConnected(unitPoint_0, double1) && pointOfShape4.DrawObject.OperationMode.Mode == CommonEnums.EOperationMode.Loop && pointOfShape4.WhichPoint == CommonEnums.EShapePoints.End);
                    int num4 = num3;
                    if (num4 == -1)
                    {
                        num4 = list_2.FindIndex(pointOfShape4 => pointOfShape4.PointOfObject.IsConnected(unitPoint_0, double1));
                    }
                    if (num4 == -1)
                    {
                        List<VertexConnection2> points = [];
                        for (int num5 = 0; num5 < list_2.Count; num5++)
                        {
                            PointOfShape pointOfShape = list_2[num5];
                            double double_2 = double.NaN;
                            if (pointOfShape.PointOfObject.IsConnected(unitPoint_0, double1, ref double_2))
                            {
                                points.Add(new VertexConnection2
                                {
                                    Index = num5,
                                    Distance = double_2
                                });
                            }
                        }
                        VertexConnection2? vertexConnection = points.FirstOrDefault(vertexConnection2_0 => vertexConnection2_0.Distance == points.Min(vertexConnection2 => vertexConnection2.Distance));
                        if (vertexConnection != null)
                        {
                            num4 = vertexConnection.Index;
                        }
                    }
                    if (num4 != -1)
                    {
                        _ = list_2[num4];
                        IDrawObject idrawObject_0 = list_2[num4].DrawObject;
                        if (eShapePoints_0 == list_2[num4].WhichPoint)
                        {
                            idrawObject_0.ShapeParam.ChangeParameterOrder();
                        }
                        list_2.RemoveAt(num4);
                        if (list_2.Count == 0)
                        {
                            break;
                        }
                        int num6 = list_2.FindIndex(pointOfShape4 => pointOfShape4.DrawObject == idrawObject_0);
                        if (num6 < 0)
                        {
                            drawObject2 = null;
                            continue;
                        }
                        activeCloseShapeTool.CloseShapeParam.DrawingObjects.Insert(0, idrawObject_0);
                        if (idrawObject_0.OperationMode.Mode == CommonEnums.EOperationMode.Loop)
                        {
                            List<PointOfShape> list_3 = [.. list_2.Where(pointOfShape4 => pointOfShape4.DrawObject.OperationMode.Mode == CommonEnums.EOperationMode.Loop)];
                            PointOfShape pointOfShape_0 = list_2[num6];
                            UnitPoint unitPoint_1 = pointOfShape_0.PointOfObject;
                            _ = list_3.RemoveAll(pointOfShape4 => pointOfShape4.DrawObject == pointOfShape_0.DrawObject);
                            list_2.RemoveAt(num6);
                            List<PointOfShape> list_4 = [.. list_3.Where(pointOfShape4 => pointOfShape4.PointOfObject.IsConnected(unitPoint_1, double1))];
                            List<PointOfShape> list3 = [];
                            int int_0;
                            for (int_0 = 0; int_0 < list_4.Count; int_0++)
                            {
                                list3.AddRange([.. list_3.Where(pointOfShape4 => pointOfShape4.DrawObject == list_4[int_0].DrawObject)]);
                            }
                            list3.ForEach(item =>
                            {
                                _ = list_3.Remove(item);
                            });
                            for (int num7 = 0; num7 < list3.Count; num7++)
                            {
                                PointOfShape pointOfShape_1 = list3[num7];
                                List<PointOfShape> list4 = [.. list_3.Where(pointOfShape4 => pointOfShape4.PointOfObject.IsConnected(pointOfShape_1.PointOfObject, double1))];
                                if (list4.Count == 0)
                                {
                                    continue;
                                }
                                list4.ForEach(item =>
                                {
                                    _ = list_3.Remove(item);
                                });
                                List<PointOfShape> list_5 = [];
                                list4.ForEach(pointOfShape4 =>
                                {
                                    list_5.AddRange(list_3.Where(pointOfShape5 => pointOfShape5.DrawObject == pointOfShape4.DrawObject));
                                });
                                list_5.ForEach(item =>
                                {
                                    _ = list_3.Remove(item);
                                });
                                list4.AddRange(list_5);
                                list3.AddRange(list4);
                                if (list_3.Count == 0)
                                {
                                    break;
                                }
                            }
                            PointOfShape? pointOfShape_2 = null;
                            List<UnitPoint> list5 = [unitPoint_1];
                            List<UnitPoint> list6 = list5;
                            list6.AddRange(list3.Select(pointOfShape4 => pointOfShape4.PointOfObject));
                            for (int num8 = 0; num8 < list3.Count; num8++)
                            {
                                PointOfShape pointOfShape_3 = list3[num8];
                                if (Enumerable.Count(list6, unitPoint => unitPoint.IsConnected(pointOfShape_3.PointOfObject, double1)) <= 1)
                                {
                                    pointOfShape_2 = pointOfShape_3;
                                    _ = list3.RemoveAll(pointOfShape4 => pointOfShape4.DrawObject == pointOfShape_3.DrawObject);
                                    break;
                                }
                            }
                            UnitPoint unitPoint_2 = unitPoint_1;
                            for (int num9 = 0; num9 < list3.Count; num9++)
                            {
                                PointOfShape? pointOfShape_4 = list3.FirstOrDefault(pointOfShape4 => pointOfShape4.PointOfObject.IsConnected(unitPoint_2, double1) && pointOfShape4.WhichPoint == eShapePoints_0);
                                if (pointOfShape_4 == null)
                                {
                                    pointOfShape_4 = list3.FirstOrDefault(pointOfShape4 => pointOfShape4.PointOfObject.IsConnected(unitPoint_2, double1));
                                    if (pointOfShape_4 == null)
                                    {
                                        continue;
                                    }
                                }
                                _ = list3.Remove(pointOfShape_4);
                                PointOfShape? pointOfShape2 = list3.FirstOrDefault(pointOfShape4 => pointOfShape4.DrawObject == pointOfShape_4.DrawObject);
                                if (pointOfShape2 != null)
                                {
                                    unitPoint_2 = pointOfShape2.PointOfObject;
                                    _ = list3.Remove(pointOfShape2);
                                    activeCloseShapeTool.CloseShapeParam.DrawingObjects.Insert(0, pointOfShape_4.DrawObject);
                                }
                                else
                                {
                                    unitPoint_2 = pointOfShape_4.PointOfObject;
                                }
                                _ = list_2.RemoveAll(pointOfShape4 => pointOfShape4.DrawObject == pointOfShape_4.DrawObject);
                                num9 = -1;
                            }
                            if (pointOfShape_2 == null)
                            {
                                drawObject2 = null;
                                continue;
                            }
                            List<PointOfShape> list7 = [.. list_2.Where(pointOfShape4 => pointOfShape4.DrawObject == pointOfShape_2.DrawObject)];
                            _ = list7.Remove(pointOfShape_2);
                            list7.ForEach(item =>
                            {
                                _ = list_2.Remove(item);
                            });
                            num6 = list_2.IndexOf(pointOfShape_2);
                            activeCloseShapeTool.CloseShapeParam.DrawingObjects.Insert(0, pointOfShape_2.DrawObject);
                        }
                        PointOfShape pointOfShape3 = list_2[num6];
                        drawObject2 = pointOfShape3.DrawObject;
                        unitPoint_0 = pointOfShape3.PointOfObject;
                        _ = list_2.Remove(pointOfShape3);
                        continue;
                    }
                    flag = false;
                    break;
                }
                if (flag && closeShapeTool is { } completedCloseShapeTool && completedCloseShapeTool.CloseShapeParam.DrawingObjects.Count > 0)
                {
                    list_1 = completedCloseShapeTool.CloseShapeParam.DrawingObjects;
                }
                CommonEnums.EArc3PDirection direction = GetDirection(list_1, [CommonEnums.EOperationMode.Loop]);
                if (eArc3PDirection0 != direction)
                {
                    ReverseShapes(ref list_1);
                }
                List<string?> list_6 = [];
                ArrangeLoopShapes(ref list_1, list_6, double1);
                return list_1;
            }
            return list_1 ?? [];
        }

        public static List<IDrawObject> ArrangeShapesInContinuousOrderExtended(List<IDrawObject> list0, CommonEnums.EArc3PDirection eArc3PDirection0, bool bool0, double double1 = 0.0001)
        {
            if (!bool0)
            {
                return ArrangeShapesInContinuousOrderExtended(list0, eArc3PDirection0);
            }
            list0 = [.. list0.Where(drawObject3 => drawObject3.OperationMode.Mode != CommonEnums.EOperationMode.Marking)];
            list0 = [.. list0.Where(drawObject3 => drawObject3.OperationMode.Mode != CommonEnums.EOperationMode.OpenShape)];
            list0 = [.. list0.Where(drawObject3 => drawObject3.ObjectType != CommonEnums.EShape.Dimension)];
            list0 = [.. list0.Where(drawObject3 => drawObject3.ObjectType != CommonEnums.EShape.Insert)];
            list0 = [.. list0.Where(drawObject3 => drawObject3.ObjectType != CommonEnums.EShape.MText)];
            List<IDrawObject> list_1 = [];
            for (int num = 0; num < list0.Count; num++)
            {
                IDrawObject drawObject = list0[num];
                switch (drawObject.ObjectType)
                {
                    case CommonEnums.EShape.Arc:
                        drawObject = ArcHelper.ConvertArcToCurve((ArcTool)drawObject, bool0: true);
                        goto default;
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
                        list_1.Add(drawObject);
                        break;
                    case CommonEnums.EShape.Rectangle:
                    case CommonEnums.EShape.PolyLine:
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
            if (list_1 != null && list_1.Count != 0)
            {
                List<CloseShapeTool> list2 = [];
                List<PointOfShape> list_2 = [];
                list_1.ForEach(drawObject3 =>
                {
                    if (drawObject3.ObjectType != CommonEnums.EShape.Line || PointHelper.Distance(GetStartPoint(drawObject3), GetEndPoint(drawObject3)) != 0.0)
                    {
                        AddShapeEndPoints(list_2, drawObject3);
                    }
                });
                IDrawObject? drawObject2 = null;
                UnitPoint unitPoint_0 = UnitPoint.Empty;
                CommonEnums.EShapePoints eShapePoints_0 = CommonEnums.EShapePoints.Start;
                CloseShapeTool? closeShapeTool = null;
                bool flag = true;
                while (list_2.Count > 0)
                {
                    if (drawObject2 == null)
                    {
                        int num2 = -1;
                        while (num2 < list_2.Count - 1)
                        {
                            num2++;
                            if (list_2[num2].DrawObject.OperationMode.Mode != CommonEnums.EOperationMode.Loop)
                            {
                                break;
                            }
                        }
                        drawObject2 = list_2[num2].DrawObject;
                        unitPoint_0 = list_2[num2].PointOfObject;
                        eShapePoints_0 = list_2[num2].WhichPoint;
                        list_2.RemoveAt(num2);
                        CloseShapeTool newCloseShapeTool = CreateSingleShapeContour(drawObject2);
                        closeShapeTool = newCloseShapeTool;
                        list2.Add(newCloseShapeTool);
                    }
                    CloseShapeTool activeCloseShapeTool = closeShapeTool ?? throw new InvalidOperationException("The current close shape must be initialized before adding connected objects.");
                    int num3 = list_2.FindIndex(pointOfShape4 => pointOfShape4.PointOfObject.IsConnected(unitPoint_0, double1) && pointOfShape4.DrawObject.OperationMode.Mode == CommonEnums.EOperationMode.Loop && pointOfShape4.WhichPoint == CommonEnums.EShapePoints.End);
                    int num4 = num3;
                    if (num4 == -1)
                    {
                        num4 = list_2.FindIndex(pointOfShape4 => pointOfShape4.PointOfObject.IsConnected(unitPoint_0, double1));
                    }
                    if (num4 == -1)
                    {
                        List<VertexConnection2> points = [];
                        for (int num5 = 0; num5 < list_2.Count; num5++)
                        {
                            PointOfShape pointOfShape = list_2[num5];
                            double double_2 = double.NaN;
                            if (pointOfShape.PointOfObject.IsConnected(unitPoint_0, double1, ref double_2))
                            {
                                points.Add(new VertexConnection2
                                {
                                    Index = num5,
                                    Distance = double_2
                                });
                            }
                        }
                        VertexConnection2? vertexConnection = points.FirstOrDefault(vertexConnection2_0 => vertexConnection2_0.Distance == points.Min(vertexConnection2 => vertexConnection2.Distance));
                        if (vertexConnection != null)
                        {
                            num4 = vertexConnection.Index;
                        }
                    }
                    if (num4 != -1)
                    {
                        _ = list_2[num4];
                        IDrawObject idrawObject_0 = list_2[num4].DrawObject;
                        if (eShapePoints_0 == list_2[num4].WhichPoint)
                        {
                            idrawObject_0.ShapeParam.ChangeParameterOrder();
                        }
                        list_2.RemoveAt(num4);
                        if (list_2.Count == 0)
                        {
                            break;
                        }
                        int num6 = list_2.FindIndex(pointOfShape4 => pointOfShape4.DrawObject == idrawObject_0);
                        if (num6 < 0)
                        {
                            drawObject2 = null;
                            continue;
                        }
                        activeCloseShapeTool.CloseShapeParam.DrawingObjects.Insert(0, idrawObject_0);
                        if (idrawObject_0.OperationMode.Mode == CommonEnums.EOperationMode.Loop)
                        {
                            List<PointOfShape> list_3 = [.. list_2.Where(pointOfShape4 => pointOfShape4.DrawObject.OperationMode.Mode == CommonEnums.EOperationMode.Loop)];
                            PointOfShape pointOfShape_0 = list_2[num6];
                            UnitPoint unitPoint_1 = pointOfShape_0.PointOfObject;
                            _ = list_3.RemoveAll(pointOfShape4 => pointOfShape4.DrawObject == pointOfShape_0.DrawObject);
                            list_2.RemoveAt(num6);
                            List<PointOfShape> list_4 = [.. list_3.Where(pointOfShape4 => pointOfShape4.PointOfObject.IsConnected(unitPoint_1, double1))];
                            List<PointOfShape> list3 = [];
                            int int_0;
                            for (int_0 = 0; int_0 < list_4.Count; int_0++)
                            {
                                list3.AddRange([.. list_3.Where(pointOfShape4 => pointOfShape4.DrawObject == list_4[int_0].DrawObject)]);
                            }
                            list3.ForEach(item =>
                            {
                                _ = list_3.Remove(item);
                            });
                            for (int num7 = 0; num7 < list3.Count; num7++)
                            {
                                PointOfShape pointOfShape_1 = list3[num7];
                                List<PointOfShape> list4 = [.. list_3.Where(pointOfShape4 => pointOfShape4.PointOfObject.IsConnected(pointOfShape_1.PointOfObject, double1))];
                                if (list4.Count == 0)
                                {
                                    continue;
                                }
                                list4.ForEach(item =>
                                {
                                    _ = list_3.Remove(item);
                                });
                                List<PointOfShape> list_5 = [];
                                list4.ForEach(pointOfShape4 =>
                                {
                                    list_5.AddRange(list_3.Where(pointOfShape5 => pointOfShape5.DrawObject == pointOfShape4.DrawObject));
                                });
                                list_5.ForEach(item =>
                                {
                                    _ = list_3.Remove(item);
                                });
                                list4.AddRange(list_5);
                                list3.AddRange(list4);
                                if (list_3.Count == 0)
                                {
                                    break;
                                }
                            }
                            PointOfShape? pointOfShape_2 = null;
                            List<UnitPoint> list5 = [unitPoint_1];
                            List<UnitPoint> list6 = list5;
                            list6.AddRange(list3.Select(pointOfShape4 => pointOfShape4.PointOfObject));
                            for (int num8 = 0; num8 < list3.Count; num8++)
                            {
                                PointOfShape pointOfShape_3 = list3[num8];
                                if (Enumerable.Count(list6, unitPoint => unitPoint.IsConnected(pointOfShape_3.PointOfObject, double1)) <= 1)
                                {
                                    pointOfShape_2 = pointOfShape_3;
                                    _ = list3.RemoveAll(pointOfShape4 => pointOfShape4.DrawObject == pointOfShape_3.DrawObject);
                                    break;
                                }
                            }
                            UnitPoint unitPoint_2 = unitPoint_1;
                            for (int num9 = 0; num9 < list3.Count; num9++)
                            {
                                PointOfShape? pointOfShape_4 = list3.FirstOrDefault(pointOfShape4 => pointOfShape4.PointOfObject.IsConnected(unitPoint_2, double1) && pointOfShape4.WhichPoint == eShapePoints_0);
                                if (pointOfShape_4 == null)
                                {
                                    pointOfShape_4 = list3.FirstOrDefault(pointOfShape4 => pointOfShape4.PointOfObject.IsConnected(unitPoint_2, double1));
                                    if (pointOfShape_4 == null)
                                    {
                                        continue;
                                    }
                                }
                                _ = list3.Remove(pointOfShape_4);
                                PointOfShape? pointOfShape2 = list3.FirstOrDefault(pointOfShape4 => pointOfShape4.DrawObject == pointOfShape_4.DrawObject);
                                if (pointOfShape2 != null)
                                {
                                    unitPoint_2 = pointOfShape2.PointOfObject;
                                    _ = list3.Remove(pointOfShape2);
                                    activeCloseShapeTool.CloseShapeParam.DrawingObjects.Insert(0, pointOfShape_4.DrawObject);
                                }
                                else
                                {
                                    unitPoint_2 = pointOfShape_4.PointOfObject;
                                }
                                _ = list_2.RemoveAll(pointOfShape4 => pointOfShape4.DrawObject == pointOfShape_4.DrawObject);
                                num9 = -1;
                            }
                            if (pointOfShape_2 == null)
                            {
                                drawObject2 = null;
                                continue;
                            }
                            List<PointOfShape> list7 = [.. list_2.Where(pointOfShape4 => pointOfShape4.DrawObject == pointOfShape_2.DrawObject)];
                            _ = list7.Remove(pointOfShape_2);
                            list7.ForEach(item =>
                            {
                                _ = list_2.Remove(item);
                            });
                            num6 = list_2.IndexOf(pointOfShape_2);
                            activeCloseShapeTool.CloseShapeParam.DrawingObjects.Insert(0, pointOfShape_2.DrawObject);
                        }
                        PointOfShape pointOfShape3 = list_2[num6];
                        drawObject2 = pointOfShape3.DrawObject;
                        unitPoint_0 = pointOfShape3.PointOfObject;
                        _ = list_2.Remove(pointOfShape3);
                        continue;
                    }
                    flag = false;
                    break;
                }
                if (flag && closeShapeTool is { } completedCloseShapeTool && completedCloseShapeTool.CloseShapeParam.DrawingObjects.Count > 0)
                {
                    list_1 = completedCloseShapeTool.CloseShapeParam.DrawingObjects;
                }
                CommonEnums.EArc3PDirection direction = GetDirection(list_1, [CommonEnums.EOperationMode.Loop]);
                if (eArc3PDirection0 != direction)
                {
                    ReverseShapes(ref list_1);
                }
                List<string?> list_6 = [];
                ArrangeLoopShapes(ref list_1, list_6, double1);
                return list_1;
            }
            return list_1 ?? [];
        }

        private static void ArrangeLoopShapes(ref List<IDrawObject> list_0, List<string?>? list_1, double double_1)
        {
            if (!LoopHelper.HasLoops(list_0))
            {
                return;
            }
            bool flag = false;
            for (int i = 0; i < list_0.Count; i++)
            {
                IDrawObject idrawObject_0 = list_0[i];
                if (idrawObject_0.OperationMode.Mode != CommonEnums.EOperationMode.Loop || (list_1 != null && list_1.Any(string_0 => string_0 == idrawObject_0.LoopId)))
                {
                    continue;
                }
                List<IDrawObject> loop = LoopHelper.GetLoop(list_0, idrawObject_0.LoopId);
                if (loop == null)
                {
                    continue;
                }
                int previousIndex = GetPreviousIndex(i, list_0.Count);
                IDrawObject idrawObject_1 = list_0[previousIndex];
                List<IDrawObject> list = OrderByConnectionFrom(loop, idrawObject_1, double_1);
                if (list != null)
                {
                    list_0 = ReplaceShapesAt(list_0, list, i);
                    list_1 ??= [];
                    list_1.Add(idrawObject_0.LoopId);
                    flag = true;
                    break;
                }
            }
            if (flag)
            {
                flag = false;
                ArrangeLoopShapes(ref list_0, list_1, double_1);
            }
        }

        private static List<IDrawObject> OrderByConnectionFrom(List<IDrawObject> list_0, IDrawObject idrawObject_0, double double_1)
        {
            list_0 = [.. list_0.OrderBy(drawObject => drawObject.ObjectIndex)];
            IDrawObject idrawObject_1 = idrawObject_0;
            foreach (IDrawObject item in list_0)
            {
                if (IsObjectsConnected(idrawObject_1, item, bool0: false, bool1: true, double_1))
                {
                    idrawObject_1 = item;
                }
                else if (IsObjectsConnected(idrawObject_1, item, bool0: false, bool1: false, double_1))
                {
                    item.ShapeParam.ChangeParameterOrder();
                    idrawObject_1 = item;
                }
            }
            return list_0;
        }

        private static List<IDrawObject> ReplaceShapesAt(List<IDrawObject> list_0, List<IDrawObject> list_1, int int_0)
        {
            list_1.ForEach(idrawObject_0 =>
            {
                IDrawObject? drawObject = list_0.FirstOrDefault(candidate => candidate.Id == idrawObject_0.Id);
                if (drawObject != null)
                {
                    _ = list_0.Remove(drawObject);
                }
            });
            list_0.InsertRange(int_0, list_1);
            return list_0;
        }

        public static List<IDrawObject> ArrangeShapesInOrderAsPerReference(CloseShapeTool? closeShapeTool0, List<IDrawObject> list0)
        {
            if (closeShapeTool0 != null && !list0.IsNullOrEmpty())
            {
                CommonEnums.EArc3PDirection eArc3PDirection_ = (!closeShapeTool0.IsOuterShape) ? CommonEnums.EArc3PDirection.kCCW : CommonEnums.EArc3PDirection.kCW;
                List<IDrawObject> list_1 = closeShapeTool0.CloseShapeParam.DrawingObjects.CloneWithSameId();
                list_1 = ArrangeShapesInContinuousOrder(list_1, eArc3PDirection_, bool0: true);
                List<IDrawObject> list = ConvertShapesToLinesAndCurves(list0, bool0: true);
                List<IDrawObject> list2 = [];
                using (List<IDrawObject>.Enumerator enumerator = list.GetEnumerator())
                {
                    while (enumerator.MoveNext())
                    {
                        Func<IDrawObject, bool>? func = null;
                        IDrawObject idrawObject_0 = enumerator.Current;
                        List<IDrawObject> source = list_1;
                        func = drawObject4 => drawObject4.Id == idrawObject_0.Id;
                        IDrawObject? drawObject = source.FirstOrDefault(func);
                        if (drawObject == null)
                        {
                            list2.Add(idrawObject_0);
                        }
                        else
                        {
                            OrderShape(drawObject, idrawObject_0);
                        }
                    }
                }
                if (list.Count == 0)
                {
                    return [];
                }
                if (list.Count == 1)
                {
                    return list;
                }
                if (!list2.IsNullOrEmpty())
                {
                    foreach (IDrawObject item in list2)
                    {
                        if (item.OperationMode.Mode == CommonEnums.EOperationMode.Loop)
                        {
                            continue;
                        }
                        UnitPoint startPoint = GetStartPoint(item);
                        UnitPoint endPoint = GetEndPoint(item);
                        foreach (IDrawObject item2 in list)
                        {
                            if (item2 != item && IsObjectsConnected(item2, item, CommonConstants.MeetTolerance))
                            {
                                UnitPoint startPoint2 = GetStartPoint(item2);
                                UnitPoint endPoint2 = GetEndPoint(item2);
                                if (endPoint2.EqualsInPrecision(endPoint, CommonConstants.MeetTolerance) || startPoint2.EqualsInPrecision(startPoint, CommonConstants.MeetTolerance))
                                {
                                    item.ShapeParam.ChangeParameterOrder();
                                    break;
                                }
                            }
                        }
                    }
                }
                List<List<IDrawObject>> list3 = [];
                List<IDrawObject> list4 = [];
                for (int num = 0; num < list.Count - 1; num++)
                {
                    IDrawObject idrawObject_1 = list[num];
                    if (!list4.Exists(drawObject4 => drawObject4 == idrawObject_1))
                    {
                        list4.Add(idrawObject_1);
                    }
                    int nextIndex = GetNextIndex(num, list.Count);
                    IDrawObject idrawObject_2 = list[nextIndex];
                    if (!IsObjectsConnected(idrawObject_1, idrawObject_2, bool0: false, bool1: true, CommonConstants.MeetTolerance))
                    {
                        list3.Add([.. list4]);
                        list4.Clear();
                        if (!list4.Exists(drawObject4 => drawObject4 == idrawObject_2))
                        {
                            list4.Add(idrawObject_2);
                        }
                    }
                    else if (!list4.Exists(drawObject4 => drawObject4 == idrawObject_2))
                    {
                        list4.Add(idrawObject_2);
                    }
                    if (nextIndex == list.Count - 1)
                    {
                        list3.Add([.. list4]);
                    }
                }
                int num2 = list3.Count - 1;
                for (int num3 = 0; num3 < list3.Count; num3++)
                {
                    int nextIndex2 = GetNextIndex(num2, list3.Count);
                    if (num2 != nextIndex2)
                    {
                        List<IDrawObject> list5 = list3[num2];
                        List<IDrawObject> list6 = list3[nextIndex2];
                        IDrawObject? drawObject2 = list5.LastOrDefault();
                        IDrawObject? drawObject3 = list6.FirstOrDefault();
                        if (drawObject2 != null && drawObject3 != null && IsObjectsConnected(drawObject2, drawObject3, CommonConstants.MeetTolerance))
                        {
                            list5.AddRange(list6);
                            _ = list3.Remove(list6);
                            num3 = -1;
                            num2 = list3.Count - 1;
                        }
                        else
                        {
                            num2 = nextIndex2;
                        }
                    }
                }
                List<IDrawObject> list_2 = [];
                list3.ForEach(list_2.AddRange);
                return list_2;
            }
            return list0 ?? [];
        }

        public static void OrderShape(IDrawObject idrawObject0, IDrawObject idrawObject1)
        {
            ArgumentNullException.ThrowIfNull(idrawObject0);
            ArgumentNullException.ThrowIfNull(idrawObject1);

            if (idrawObject0 is { ObjectType: CommonEnums.EShape.Line, ShapeParam: LineParameter firstLine })
            {
                if (idrawObject1 is { ObjectType: CommonEnums.EShape.Line, ShapeParam: LineParameter secondLine })
                {
                    double firstAngle = RoundToOneDecimal(firstLine.Angle) % 360.0;
                    double secondAngle = RoundToOneDecimal(secondLine.Angle) % 360.0;
                    if (!firstAngle.Equals(secondAngle) && AreBridgeLinesCrossing(idrawObject0, idrawObject1))
                    {
                        secondLine.ChangeParameterOrder();
                    }
                }
                else if (idrawObject1 is { ObjectType: CommonEnums.EShape.Curve, ShapeParam: CurveParameter secondCurve })
                {
                    LineTool chord = LineTool.GetLine(new LineParameter(secondCurve.StartPoint, secondCurve.EndPoint));
                    double firstAngle = RoundToOneDecimal(firstLine.Angle) % 360.0;
                    double chordAngle = RoundToOneDecimal(chord.LineParam.Angle) % 360.0;
                    if (!firstAngle.Equals(chordAngle) && AreBridgeLinesCrossing(idrawObject0, chord))
                    {
                        secondCurve.ChangeParameterOrder();
                    }
                }
            }
            else if (idrawObject0 is { ObjectType: CommonEnums.EShape.Curve, ShapeParam: CurveParameter firstCurve })
            {
                if (idrawObject1 is { ObjectType: CommonEnums.EShape.Curve, ShapeParam: CurveParameter secondCurve })
                {
                    if (firstCurve.Direction != secondCurve.Direction)
                    {
                        double firstAngle = RoundToOneDecimal(firstCurve.StartAngle) % 360.0;
                        double secondAngle = RoundToOneDecimal(secondCurve.StartAngle) % 360.0;
                        if (!firstAngle.Equals(secondAngle))
                        {
                            secondCurve.ChangeParameterOrder();
                        }
                        else
                        {
                            secondCurve.Direction = firstCurve.Direction;
                        }
                    }
                }
                else if (idrawObject1 is { ObjectType: CommonEnums.EShape.Line, ShapeParam: LineParameter secondLine })
                {
                    LineTool chord = LineTool.GetLine(new LineParameter(firstCurve.StartPoint, firstCurve.EndPoint));
                    double chordAngle = RoundToOneDecimal(chord.LineParam.Angle) % 360.0;
                    double secondAngle = RoundToOneDecimal(secondLine.Angle) % 360.0;
                    if (!chordAngle.Equals(secondAngle) && AreBridgeLinesCrossing(chord, idrawObject1))
                    {
                        secondLine.ChangeParameterOrder();
                    }
                }
            }
        }

        private static double RoundToOneDecimal(double double_1)
        {
            return double_1.Round(1);
        }

        private static bool AreBridgeLinesCrossing(IDrawObject idrawObject_0, IDrawObject idrawObject_1)
        {
            LineTool line = LineTool.GetLine(new LineParameter(idrawObject_0.ShapeParam.Points.First(), idrawObject_1.ShapeParam.Points.First()));
            LineTool line2 = LineTool.GetLine(new LineParameter(idrawObject_0.ShapeParam.Points.Last(), idrawObject_1.ShapeParam.Points.Last()));
            CollisionStatus collisionStatus = IntersectionHelper.LineLineIntersection(line.LineParam, line2.LineParam, 0.0001);
            return collisionStatus.Intersection != CollisionStatus.IntersectionStatus.NoIntersection;
        }

        private static CloseShapeTool CreateSingleShapeContour(IDrawObject idrawObject_0)
        {
            CloseShapeParameter closeShapeParameter = new();
            closeShapeParameter.DrawingObjects.Add(idrawObject_0);
            CloseShapeTool closeShapeTool = (CloseShapeTool)ShapeFactory.CreateShape(CommonEnums.EShape.ClosedShape, closeShapeParameter);
            closeShapeTool.OperationMode = idrawObject_0.OperationMode;
            return closeShapeTool;
        }

        public static List<CloseShapeTool> GetAllCloseShapes(CAMShapeParameter camShapeParam, CommonEnums.EArc3PDirection direction)
        {
            ArgumentNullException.ThrowIfNull(camShapeParam);
            List<CloseShapeTool> list =
            [
                camShapeParam.RequireClosedShapeOuterLayer(),
                .. camShapeParam.ClosedShapeInnerObjects,
                .. camShapeParam.MarkingShapes,
                .. camShapeParam.OpenShapes,
            ];
            list.ForEach(closeShapeTool_0 =>
            {
                if (closeShapeTool_0.CloseShapeParam.DrawingObjects.Count != 1)
                {
                    closeShapeTool_0.CloseShapeParam.DrawingObjects = ArrangeShapesInContinuousOrder(closeShapeTool_0.CloseShapeParam.DrawingObjects, direction);
                    for (int i = 0; i < closeShapeTool_0.CloseShapeParam.DrawingObjects.Count; i++)
                    {
                        IDrawObject drawObject = closeShapeTool_0.CloseShapeParam.DrawingObjects[i];
                        if (drawObject.ObjectType == CommonEnums.EShape.Curve)
                        {
                            closeShapeTool_0.CloseShapeParam.DrawingObjects[i] = ArcHelper.ConvertCurveToArc((CurveTool)drawObject);
                        }
                    }
                }
            });
            return list;
        }

        public static List<List<IDrawObject>>? MergeShapesAccordingToConnection(List<List<IDrawObject>>? list0, bool bool0, bool bool1, double double1 = 0.01)
        {
            if (list0 != null && list0.Count != 0)
            {
                for (int i = 0; i < list0.Count; i++)
                {
                    List<IDrawObject> list_1 = list0[i];
                    if (list_1 != null && list_1.Count != 0)
                    {
                        IDrawObject idrawObject_ = list_1.Last();
                        List<List<IDrawObject>> list_2 = [.. list0.Where(list2 => list2 != list_1)];
                        List<IDrawObject>? list = FindConnectedGroup(idrawObject_, list_2, bool0, bool1, double1);
                        if (list != null && list.Count != 0)
                        {
                            list_1.AddRange(list);
                            _ = list0.Remove(list);
                            i--;
                        }
                    }
                }
                _ = list0.RemoveAll(list2 => list2 == null || list2.Count == 0);
                return list0;
            }
            return null;
        }

        public static List<IDrawObject> ReOrderShapes(int int0, IReadOnlyList<IDrawObject> list0)
        {
            List<IDrawObject> list = [.. list0.Skip(int0), .. list0.Take(int0)];
            return list;
        }

        internal static List<int> GetConnectedShapeIndices(IDrawObject idrawObject_0, List<IDrawObject> list_0)
        {
            List<int> list = [];
            if (idrawObject_0 != null && !list_0.IsNullOrEmpty())
            {
                for (int i = 0; i < list_0.Count; i++)
                {
                    if (IsObjectsConnected(idrawObject_0, list_0[i]))
                    {
                        list.Add(i);
                    }
                }
                list.Sort();
                return list;
            }
            return list;
        }

        internal static IDrawObject? FindConnectedShape(IDrawObject? idrawObject_0, bool bool_0, bool bool_1, List<IDrawObject> list_0, double double_1 = 0.01)
        {
            if (idrawObject_0 != null && list_0 != null && list_0.Count != 0)
            {
                int num = 0;
                IDrawObject drawObject;
                while (true)
                {
                    if (num < list_0.Count)
                    {
                        drawObject = list_0[num];
                        if (drawObject != null && !(idrawObject_0.Id == drawObject.Id) && IsObjectsConnected(idrawObject_0, drawObject, bool_0, bool_1, double_1))
                        {
                            break;
                        }
                        num++;
                        continue;
                    }
                    return null;
                }
                return drawObject;
            }
            return null;
        }

        internal static List<IDrawObject> GetConnectedChain(IDrawObject idrawObject_0, bool bool_0, bool bool_1, List<IDrawObject> list_0, double double_1 = 0.01)
        {
            List<IDrawObject> list_1 = [];
            return CollectConnectedShapes(idrawObject_0, bool_0, bool_1, list_0, list_1, double_1);
        }

        internal static List<List<IDrawObject>> ChainSegmentGroups(List<List<IDrawObject>> list_0, List<List<IDrawObject>> list_1, bool bool_0, bool bool_1, double double_1 = 0.01)
        {
            if (list_0 != null && list_0.Count != 0)
            {
                list_1 ??= [];
                List<IDrawObject>? list = list_1.LastOrDefault();
                if (list == null)
                {
                    List<IDrawObject> item = list_0.First();
                    list_1.Add(item);
                    _ = list_0.Remove(item);
                    list = list_1.LastOrDefault();
                }
                if (list == null)
                {
                    return list_1;
                }
                IDrawObject? idrawObject_ = list.LastOrDefault();
                List<IDrawObject>? list2 = FindConnectedGroup(idrawObject_, list_0, bool_0, bool_1, double_1);
                if (list2 != null)
                {
                    list_1.Add([.. list2]);
                    _ = list_0.Remove(list2);
                    list_1 = ChainSegmentGroups(list_0, list_1, bool_0, bool_1, double_1);
                }
                return list_1;
            }
            return list_1;
        }

        internal static List<CloseShapeTool> ChainContours(List<CloseShapeTool> list_0, List<CloseShapeTool> list_1, bool bool_0, bool bool_1, double double_1 = 0.01)
        {
            if (list_0 != null && list_0.Count != 0)
            {
                CloseShapeTool? closeShapeTool = list_1.LastOrDefault();
                if (closeShapeTool == null)
                {
                    CloseShapeTool item = list_0.First();
                    list_1.Add(item);
                    _ = list_0.Remove(item);
                    closeShapeTool = list_1.LastOrDefault();
                }
                if (closeShapeTool == null)
                {
                    return list_1;
                }
                IDrawObject? idrawObject_ = closeShapeTool.CloseShapeParam.DrawingObjects.LastOrDefault();
                CloseShapeTool? closeShapeTool2 = FindConnectedContour(idrawObject_, list_0, bool_0, bool_1, double_1);
                if (closeShapeTool2 != null)
                {
                    list_1.Add(closeShapeTool2);
                    _ = list_0.Remove(closeShapeTool2);
                    list_1 = ChainContours(list_0, list_1, bool_0, bool_1, double_1);
                }
                return list_1;
            }
            return list_1;
        }

        internal static CloseShapeTool? FindConnectedContour(IDrawObject? idrawObject_0, List<CloseShapeTool> list_0, bool bool_0, bool bool_1, double double_1 = 0.01)
        {
            if (idrawObject_0 == null)
            {
                return null;
            }
            foreach (CloseShapeTool item in list_0)
            {
                if (item != null)
                {
                    List<IDrawObject> drawingObjects = item.CloseShapeParam.DrawingObjects;
                    IDrawObject? idrawObject_1 = bool_1 ? drawingObjects.FirstOrDefault() : drawingObjects.LastOrDefault();
                    if (idrawObject_1 != null && IsObjectsConnected(idrawObject_0, idrawObject_1, bool_0, bool_1, double_1))
                    {
                        return item;
                    }
                }
            }
            return null;
        }

        internal static List<IDrawObject>? FindConnectedGroup(IDrawObject? idrawObject_0, List<List<IDrawObject>> list_0, bool bool_0, bool bool_1, double double_1 = 0.01)
        {
            if (idrawObject_0 != null && list_0 != null && list_0.Count != 0)
            {
                foreach (List<IDrawObject> item in list_0)
                {
                    IDrawObject? idrawObject_1 = bool_1 ? item.FirstOrDefault() : item.LastOrDefault();
                    if (idrawObject_1 != null && IsObjectsConnected(idrawObject_0, idrawObject_1, bool_0, bool_1, double_1))
                    {
                        return item;
                    }
                }
                return null;
            }
            return null;
        }

        private static List<IDrawObject> CollectConnectedShapes(IDrawObject? idrawObject_0, bool bool_0, bool bool_1, List<IDrawObject> list_0, List<IDrawObject> list_1, double double_1)
        {
            if (idrawObject_0 == null)
            {
                return list_1;
            }
            if (list_0 != null && list_0.Count != 0)
            {
                IDrawObject? drawObject = FindConnectedShape(idrawObject_0, bool_0, bool_1, list_0, double_1);
                if (drawObject == null)
                {
                    return list_1;
                }
                list_1.Add(drawObject);
                _ = list_0.Remove(drawObject);
                list_1 = CollectConnectedShapes(list_1.LastOrDefault(), bool_0, bool_1, list_0, list_1, double_1);
                return list_1;
            }
            return list_1;
        }

        public static bool IsObjectsConnected(IDrawObject? idrawObject0, IDrawObject? idrawObject1, double double1 = 0.01)
        {
            if (idrawObject0 != null && idrawObject1 != null)
            {
                UnitPoint startPoint = GetStartPoint(idrawObject0);
                UnitPoint endPoint = GetEndPoint(idrawObject0);
                UnitPoint startPoint2 = GetStartPoint(idrawObject1);
                UnitPoint endPoint2 = GetEndPoint(idrawObject1);
                return startPoint.EqualsInPrecision(startPoint2, double1) || startPoint.EqualsInPrecision(endPoint2, double1) || endPoint.EqualsInPrecision(startPoint2, double1) || endPoint.EqualsInPrecision(endPoint2, double1);
            }
            return false;
        }

        public static bool IsObjectsConnected(IDrawObject idrawObject0, IDrawObject idrawObject1, bool bool0, double double1 = 0.01)
        {
            UnitPoint empty = !bool0 ? GetEndPoint(idrawObject0) : GetStartPoint(idrawObject0);
            UnitPoint startPoint = GetStartPoint(idrawObject1);
            UnitPoint endPoint = GetEndPoint(idrawObject1);
            return empty.EqualsInPrecision(startPoint, double1) || empty.EqualsInPrecision(endPoint, double1);
        }

        public static bool IsObjectsConnected(IDrawObject idrawObject0, IDrawObject idrawObject1, bool bool0, bool bool1, double double1 = 0.01)
        {
            UnitPoint startPoint = GetStartPoint(idrawObject0);
            UnitPoint endPoint = GetEndPoint(idrawObject0);
            UnitPoint startPoint2 = GetStartPoint(idrawObject1);
            UnitPoint endPoint2 = GetEndPoint(idrawObject1);
            if (bool0 && bool1)
            {
                if (startPoint.EqualsInPrecision(startPoint2, double1))
                {
                    return true;
                }
            }
            else if (!bool0 && !bool1)
            {
                if (endPoint.EqualsInPrecision(endPoint2, double1))
                {
                    return true;
                }
            }
            else if (bool0 && !bool1)
            {
                if (startPoint.EqualsInPrecision(endPoint2, double1))
                {
                    return true;
                }
            }
            else if (!bool0 && bool1 && endPoint.EqualsInPrecision(startPoint2, double1))
            {
                return true;
            }
            return false;
        }

        public static bool IsObjectConnected(UnitPoint unitPoint0, IDrawObject idrawObject0, bool bool0, double double1 = 0.01)
        {
            if (bool0)
            {
                UnitPoint startPoint = GetStartPoint(idrawObject0);
                if (unitPoint0.EqualsInPrecision(startPoint, double1))
                {
                    return true;
                }
            }
            else
            {
                UnitPoint endPoint = GetEndPoint(idrawObject0);
                if (unitPoint0.EqualsInPrecision(endPoint, double1))
                {
                    return true;
                }
            }
            return false;
        }

        public static List<IDrawObject> SplitObject(UnitPoint unitPoint0, IDrawObject idrawObject0, double double1 = 0.01)
        {
            List<IDrawObject> list = [];
            ArgumentNullException.ThrowIfNull(idrawObject0);
            switch (idrawObject0)
            {
                case CurveTool curve3 when curve3.ObjectType == CommonEnums.EShape.Curve:
                    {
                        CurveTool curveTool = curve3;
                        if (curveTool.CurveParam.StartPoint.EqualsInPrecision4(curveTool.CurveParam.EndPoint))
                        {
                            return list;
                        }
                        if (!unitPoint0.EqualsInPrecision(curveTool.CurveParam.StartPoint, double1) && !unitPoint0.EqualsInPrecision(curveTool.CurveParam.EndPoint, double1))
                        {
                            CurveTool curve = CurveTool.GetCurve(new CurveParameter(curveTool.CurveParam.CenterPoint, curveTool.CurveParam.Radius, curveTool.CurveParam.StartPoint, unitPoint0, curveTool.CurveParam.Direction));
                            CurveTool curve2 = CurveTool.GetCurve(new CurveParameter(curveTool.CurveParam.CenterPoint, curveTool.CurveParam.Radius, unitPoint0, curveTool.CurveParam.EndPoint, curveTool.CurveParam.Direction));
                            list.Add(curve);
                            list.Add(curve2);
                        }
                        else
                        {
                            list.Add(curveTool);
                        }
                        break;
                    }
                case { ObjectType: CommonEnums.EShape.Line }:
                    {
                        if (idrawObject0 is not LineTool lineTool)
                        {
                            break;
                        }
                        if (!unitPoint0.EqualsInPrecision(lineTool.LineParam.StartPoint, double1) && !unitPoint0.EqualsInPrecision(lineTool.LineParam.EndPoint, double1))
                        {
                            LineTool line = LineTool.GetLine(new LineParameter(lineTool.LineParam.StartPoint, unitPoint0));
                            LineTool line2 = LineTool.GetLine(new LineParameter(unitPoint0, lineTool.LineParam.EndPoint));
                            list.Add(line);
                            list.Add(line2);
                        }
                        else
                        {
                            list.Add(lineTool);
                        }
                        break;
                    }
                case CircleTool circle when circle.ObjectType == CommonEnums.EShape.Circle:
                    {
                        CircleTool circleTool = circle;
                        double num = LineHelper.LineAngle(circleTool.CircleParam.CenterPoint, unitPoint0);
                        double num2 = (num + 180.0) % 360.0;
                        CurveParameter curveParameter = new(circleTool.CircleParam.CenterPoint, circleTool.CircleParam.Radius, num, num2)
                        {
                            Direction = CommonEnums.EArc3PDirection.kCW
                        };
                        CurveParameter curveParameter_ = curveParameter;
                        CurveTool curve = CurveTool.GetCurve(curveParameter_);
                        CurveParameter curveParameter2 = new(circleTool.CircleParam.CenterPoint, circleTool.CircleParam.Radius, num2, num)
                        {
                            Direction = CommonEnums.EArc3PDirection.kCW
                        };
                        CurveParameter curveParameter_2 = curveParameter2;
                        CurveTool curve2 = CurveTool.GetCurve(curveParameter_2);
                        list.Add(curve);
                        list.Add(curve2);
                        break;
                    }
                default:
                    break;
            }
            return list;
        }

        public static UnitPoint GetConnectionPoint(IDrawObject idrawObject0, IDrawObject idrawObject1, double double1 = 0.01)
        {
            ArgumentNullException.ThrowIfNull(idrawObject0);
            if (idrawObject0.ObjectType == CommonEnums.EShape.Circle)
            {
                return UnitPoint.Empty;
            }

            ArgumentNullException.ThrowIfNull(idrawObject1);
            if (idrawObject1.ObjectType != CommonEnums.EShape.Circle)
            {
                UnitPoint startPoint = GetStartPoint(idrawObject0);
                UnitPoint endPoint = GetEndPoint(idrawObject0);
                UnitPoint startPoint2 = GetStartPoint(idrawObject1);
                UnitPoint endPoint2 = GetEndPoint(idrawObject1);
                return !startPoint.EqualsInPrecision(startPoint2, double1) && !startPoint.EqualsInPrecision(endPoint2, double1)
                    ? !endPoint.EqualsInPrecision(startPoint2, double1) && !endPoint.EqualsInPrecision(endPoint2, double1)
                        ? UnitPoint.Empty
                        : endPoint
                    : startPoint;
            }
            return UnitPoint.Empty;
        }

        public static void AssignExistingObjectId(IDrawObject? idrawObject0, IDrawObject? idrawObject1)
        {
            if (idrawObject0 != null && idrawObject1 != null)
            {
                idrawObject1.Id = idrawObject0.Id;
            }
        }

        public static void AssignExistingFamilyId(IDrawObject? idrawObject0, IDrawObject? idrawObject1)
        {
            if (idrawObject0 != null && idrawObject1 != null)
            {
                idrawObject1.FamilyId = idrawObject0.FamilyId;
            }
        }

        public static void AssignExistingBevelObjects(IDrawObject idrawObject0, IDrawObject idrawObject1)
        {
            ArgumentNullException.ThrowIfNull(idrawObject1);
            ArgumentNullException.ThrowIfNull(idrawObject0);
            idrawObject1.BevelObjects.TopBevelObject = idrawObject0.BevelObjects.TopBevelObject;
            idrawObject1.BevelObjects.BottomBevelObject = idrawObject0.BevelObjects.BottomBevelObject;
        }

        public static void AssignExistingBevelParameter(IShapeParameter existingParameter, IShapeParameter clonedParameter)
        {
            ArgumentNullException.ThrowIfNull(existingParameter);
            if (existingParameter.Bevel != null)
            {
                ArgumentNullException.ThrowIfNull(clonedParameter);
                clonedParameter.Bevel = existingParameter.Bevel.Clone();
            }
        }

        [return: NotNullIfNotNull(nameof(closeShapeTool0))]
        public static CloseShapeTool? CloneCloseShapeWithSameId(CloseShapeTool? closeShapeTool0)
        {
            if (closeShapeTool0 == null)
            {
                return null;
            }
            List<IDrawObject> collection = closeShapeTool0.CloseShapeParam.DrawingObjects.CloneWithSameId();
            CloseShapeTool closeShapeTool = (CloseShapeTool)closeShapeTool0.Clone();
            closeShapeTool.Id = closeShapeTool0.Id;
            closeShapeTool.IsOuterShape = closeShapeTool0.IsOuterShape;
            closeShapeTool.IsTopBevelDirty = closeShapeTool0.IsTopBevelDirty;
            closeShapeTool.IsBottomBevelDirty = closeShapeTool0.IsBottomBevelDirty;
            closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
            closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(collection);
            return closeShapeTool;
        }

        [return: NotNullIfNotNull(nameof(list_0))]
        private static List<IDrawObject>? CloneShapesWithSameId(List<IDrawObject>? list_0)
        {
            if (list_0 == null)
            {
                return null;
            }
            List<IDrawObject> list = [];
            foreach (IDrawObject item in list_0)
            {
                IDrawObject drawObject = item.Clone();
                drawObject.Id = item.Id;
                if (item.BevelObjects.TopBevelObject is { } topBevelObject && drawObject.BevelObjects.TopBevelObject is { } clonedTopBevelObject)
                {
                    clonedTopBevelObject.Id = topBevelObject.Id;
                }
                if (item.BevelObjects.TopBevelAttachedObjects != null)
                {
                    for (int i = 0; i < item.BevelObjects.TopBevelAttachedObjects.Count; i++)
                    {
                        drawObject.BevelObjects.TopBevelAttachedObjects[i].Id = item.BevelObjects.TopBevelAttachedObjects[i].Id;
                    }
                }
                if (item.BevelObjects.BottomBevelObject is { } bottomBevelObject && drawObject.BevelObjects.BottomBevelObject is { } clonedBottomBevelObject)
                {
                    clonedBottomBevelObject.Id = bottomBevelObject.Id;
                }
                if (item.BevelObjects.BottomBevelAttachedObjects != null)
                {
                    for (int j = 0; j < item.BevelObjects.BottomBevelAttachedObjects.Count; j++)
                    {
                        drawObject.BevelObjects.BottomBevelAttachedObjects[j].Id = item.BevelObjects.BottomBevelAttachedObjects[j].Id;
                    }
                }
                list.Add(drawObject);
            }
            return list;
        }

        [return: NotNullIfNotNull(nameof(closeShapeTool0))]
        public static CloseShapeTool? CloneCloseShapeWithSameId(CloseShapeTool? closeShapeTool0, bool bool0)
        {
            if (closeShapeTool0 == null)
            {
                return null;
            }
            if (!bool0)
            {
                return CloneCloseShapeWithSameId(closeShapeTool0);
            }
            CloseShapeTool closeShapeTool = (CloseShapeTool)closeShapeTool0.Clone();
            closeShapeTool.Id = closeShapeTool0.Id;
            closeShapeTool.IsTopBevelDirty = closeShapeTool0.IsTopBevelDirty;
            closeShapeTool.IsBottomBevelDirty = closeShapeTool0.IsBottomBevelDirty;
            CloseShapeTool? topBevelCloseShape = CloneCloseShapeWithSameId(closeShapeTool0.TopBevelCloseShape);
            closeShapeTool.SetTopBevelCloseShape(topBevelCloseShape);
            CloseShapeTool? bottomBevelCloseShape = CloneCloseShapeWithSameId(closeShapeTool0.BottomBevelCloseShape);
            closeShapeTool.SetBottomBevelCloseShape(bottomBevelCloseShape);
            List<IDrawObject> list = CloneShapesWithSameId(closeShapeTool0.CloseShapeParam.DrawingObjects);
            if (list != null)
            {
                closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
                closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(list);
            }
            return closeShapeTool;
        }

        public static CAMShapeTool CloneCamShapeWithSameId(CAMShapeTool camshapeTool0)
        {
            ArgumentNullException.ThrowIfNull(camshapeTool0);
            CAMShapeTool cAMShapeTool = (CAMShapeTool)camshapeTool0.Clone();
            cAMShapeTool.Id = camshapeTool0.Id;
            cAMShapeTool.UniqueID = camshapeTool0.UniqueID;
            CloseShapeTool closedShapeOuterLayer = CloneCloseShapeWithSameId(camshapeTool0.CAMShapeParam.RequireClosedShapeOuterLayer(), bool0: true);
            cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer = closedShapeOuterLayer;
            for (int i = 0; i < camshapeTool0.CAMShapeParam.ClosedShapeInnerObjects.Count; i++)
            {
                CloseShapeTool value = CloneCloseShapeWithSameId(camshapeTool0.CAMShapeParam.ClosedShapeInnerObjects[i], bool0: true);
                cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects[i] = value;
            }
            cAMShapeTool.UpdateMeasurementsAndLocation();
            return cAMShapeTool;
        }

        [return: NotNullIfNotNull(nameof(idrawObject0))]
        public static IDrawObject? CloneDrawingObjectWithSameId(IDrawObject? idrawObject0)
        {
            return idrawObject0.CloneDrawingObjectWithSameId();
        }

        public static int GetPreviousIndex(int int0, int int1)
        {
            return int0 < 0 ? int0 : (int0 == 0) ? (int1 - 1) : (int0 - 1);
        }

        public static int GetNextIndex(int int0, int int1)
        {
            return int0 < 0 ? int0 : (int0 != int1 - 1) ? (int0 + 1) : 0;
        }

        public static List<IDrawObject>? GetObjectsBetweenIndexes(IReadOnlyList<IDrawObject> list0, int int0, int int1)
        {
            if (list0 != null && list0.Count != 0)
            {
                List<IDrawObject> list = [];
                int nextIndex = GetNextIndex(int0, list0.Count);
                if (nextIndex == int1)
                {
                    return null;
                }
                while (nextIndex != int1)
                {
                    list.Add(list0[nextIndex]);
                    nextIndex = GetNextIndex(nextIndex, list0.Count);
                }
                return list;
            }
            return null;
        }

        public static List<IDrawObject> RemoveVerySmallObjects(List<IDrawObject> list0, double double1 = 0.01)
        {
            if (list0 != null && list0.Count != 0)
            {
                double1 *= CommonConstants.MMScan;
                List<IDrawObject> list = [];
                foreach (IDrawObject item in list0.ToList())
                {
                    double num = Math.Round(Utils.CalculatePerimeter(item), 4);
                    if (!(num > double1))
                    {
                        list.Add(item);
                    }
                }
                if (list.Count > 0)
                {
                    list.ForEach(idrawObject_0 =>
                    {
                        _ = list0.Remove(idrawObject_0);
                    });
                }
                return list0;
            }
            return list0 ?? [];
        }

        internal static List<IDrawObject>? GetChildLeadObjects(AutoOrderedCommonCutCloseShapeLeadPoint? autoOrderedCommonCutCloseShapeLeadPoint_0)
        {
            if (autoOrderedCommonCutCloseShapeLeadPoint_0 == null)
            {
                return null;
            }
            if (autoOrderedCommonCutCloseShapeLeadPoint_0.AutoOrderedCommonCutLeadPoints != null && autoOrderedCommonCutCloseShapeLeadPoint_0.AutoOrderedCommonCutLeadPoints.Count != 0)
            {
                List<IDrawObject> list = [];
                {
                    foreach (AutoOrderedCommonCutLeadPoint autoOrderedCommonCutLeadPoint in autoOrderedCommonCutCloseShapeLeadPoint_0.AutoOrderedCommonCutLeadPoints)
                    {
                        list.AddRange(autoOrderedCommonCutLeadPoint.DrawObjects);
                    }
                    return list;
                }
            }
            return null;
        }

        internal static bool IsBetweenNeighbours(IDrawObject idrawObject_0, IDrawObject idrawObject_1, List<IDrawObject> list_0, bool bool_0 = true)
        {
            if (idrawObject_0 != null && idrawObject_1 != null)
            {
                int int_ = list_0.IndexOf(idrawObject_0);
                int num = list_0.IndexOf(idrawObject_1);
                int num2;
                int num3;
                if (bool_0)
                {
                    IDrawObject? drawObject = GetPreviousNonLoopShape(idrawObject_0, list_0);
                    IDrawObject? drawObject2 = GetNextNonLoopShape(idrawObject_0, list_0);
                    if (drawObject == null || drawObject2 == null)
                    {
                        return false;
                    }
                    num2 = list_0.IndexOf(drawObject);
                    num3 = list_0.IndexOf(drawObject2);
                }
                else
                {
                    num2 = GetPreviousIndex(int_, list_0.Count);
                    num3 = GetNextIndex(int_, list_0.Count);
                }
                if (num2 != -1 && num3 != -1)
                {
                    bool flag;
                    if (!(flag = num3 == num))
                    {
                        flag = num2 == num;
                    }
                    return flag;
                }
                return false;
            }
            return false;
        }

        internal static IDrawObject? GetPreviousNonLoopShape(IDrawObject idrawObject_0, IList<IDrawObject> list_0, bool bool_0 = true)
        {
            int num = list_0.IndexOf(idrawObject_0);
            if (num < 0)
            {
                return null;
            }
            int previousIndex = GetPreviousIndex(num, list_0.Count);
            IDrawObject drawObject = list_0[previousIndex];
            if (!bool_0)
            {
                return drawObject;
            }
            while (drawObject.OperationMode.Mode == CommonEnums.EOperationMode.Loop)
            {
                previousIndex = GetPreviousIndex(previousIndex, list_0.Count);
                drawObject = list_0[previousIndex];
            }
            return drawObject;
        }

        internal static IDrawObject? GetNextNonLoopShape(IDrawObject idrawObject_0, IList<IDrawObject> list_0, bool bool_0 = true)
        {
            int num = list_0.IndexOf(idrawObject_0);
            if (num < 0)
            {
                return null;
            }
            int nextIndex = GetNextIndex(num, list_0.Count);
            IDrawObject drawObject = list_0[nextIndex];
            if (!bool_0)
            {
                return drawObject;
            }
            while (drawObject.OperationMode.Mode == CommonEnums.EOperationMode.Loop)
            {
                nextIndex = GetNextIndex(nextIndex, list_0.Count);
                drawObject = list_0[nextIndex];
            }
            return drawObject;
        }

        internal static bool IsStartPoint(IDrawObject idrawObject_0, UnitPoint unitPoint_0, double double_1 = 0.001)
        {
            if (idrawObject_0 != null && !(unitPoint_0 == UnitPoint.Empty))
            {
                UnitPoint startPoint = GetStartPoint(idrawObject_0);
                return startPoint.EqualsInPrecision(unitPoint_0, double_1);
            }
            return false;
        }

        internal static bool IsEndPoint(IDrawObject idrawObject_0, UnitPoint unitPoint_0, double double_1 = 0.001)
        {
            if (idrawObject_0 != null && !(unitPoint_0 == UnitPoint.Empty))
            {
                UnitPoint endPoint = GetEndPoint(idrawObject_0);
                return endPoint.EqualsInPrecision(unitPoint_0, double_1);
            }
            return false;
        }

        internal static bool IsStartOrEndPoint(IDrawObject idrawObject_0, UnitPoint unitPoint_0, double double_1 = 0.001)
        {
            if (idrawObject_0 != null && !(unitPoint_0 == UnitPoint.Empty))
            {
                UnitPoint startPoint = GetStartPoint(idrawObject_0);
                if (startPoint.EqualsInPrecision(unitPoint_0, double_1))
                {
                    return true;
                }
                UnitPoint endPoint = GetEndPoint(idrawObject_0);
                return endPoint.EqualsInPrecision(unitPoint_0, double_1);
            }
            return false;
        }

        internal static void SetShapeEndPoint(IDrawObject idrawObject_0, UnitPoint unitPoint_0, bool bool_0)
        {
            if (idrawObject_0 is LineTool lineTool && idrawObject_0.ObjectType == CommonEnums.EShape.Line)
            {
                if (bool_0)
                {
                    lineTool.LineParam.StartPoint = unitPoint_0;
                }
                else
                {
                    lineTool.LineParam.EndPoint = unitPoint_0;
                }
            }
            else if (idrawObject_0.ObjectType == CommonEnums.EShape.Curve)
            {
                CurveTool curveTool = (CurveTool)idrawObject_0;
                if (bool_0)
                {
                    curveTool.CurveParam.StartPoint = unitPoint_0;
                }
                else
                {
                    curveTool.CurveParam.EndPoint = unitPoint_0;
                }
            }
            else if (idrawObject_0.ObjectType == CommonEnums.EShape.Ellipse)
            {
                EllipseTool ellipseTool = (EllipseTool)idrawObject_0;
                double num = LineHelper.LineAngle(ellipseTool.EllipseParam.CenterPoint, unitPoint_0) - ellipseTool.Angle;
                if (bool_0)
                {
                    ellipseTool.EllipseParam.StartAngleR = num * (Math.PI / 180.0);
                }
                else
                {
                    ellipseTool.EllipseParam.EndAngleR = num * (Math.PI / 180.0);
                }
            }
        }

        internal static List<CloseShapeTool>? GetOtherInnerContours(CAMShapeTool? camshapeTool_0, CloseShapeTool closeShapeTool_0, BevelCuttingType bevelCuttingType_0)
        {
            if (camshapeTool_0 != null && closeShapeTool_0 != null && !closeShapeTool_0.IsOuterShape)
            {
                List<CloseShapeTool> list = [];
                List<CloseShapeTool> closedShapeInnerObjects = camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects;
                foreach (CloseShapeTool item in closedShapeInnerObjects)
                {
                    CloseShapeTool? closeShapeTool = item;
                    switch (bevelCuttingType_0)
                    {
                        case BevelCuttingType.Top:
                            closeShapeTool = item.TopBevelCloseShape;
                            break;
                        case BevelCuttingType.Bottom:
                            closeShapeTool = item.BottomBevelCloseShape;
                            break;
                        case BevelCuttingType.Side:
                        default:
                            break;
                    }
                    if (closeShapeTool != closeShapeTool_0 && closeShapeTool != null)
                    {
                        list.Add(closeShapeTool);
                    }
                }
                return SortBySimilarity(list, closeShapeTool_0);
            }
            return null;
        }

        internal static List<CloseShapeTool>? GetOtherContours(BevelCuttingType bevelCuttingType_0, CloseShapeTool closeShapeTool_0, List<CloseShapeTool> list_0)
        {
            if (closeShapeTool_0 != null && list_0 != null && list_0.Count != 0)
            {
                List<CloseShapeTool> list = [];
                foreach (CloseShapeTool item in list_0)
                {
                    if (closeShapeTool_0.IsOuterShape == item.IsOuterShape)
                    {
                        CloseShapeTool? closeShapeTool = item;
                        if (bevelCuttingType_0 == BevelCuttingType.Top)
                        {
                            closeShapeTool = item.TopBevelCloseShape;
                        }
                        if (bevelCuttingType_0 == BevelCuttingType.Bottom)
                        {
                            closeShapeTool = item.BottomBevelCloseShape;
                        }
                        if (closeShapeTool != null && closeShapeTool != closeShapeTool_0)
                        {
                            list.Add(closeShapeTool);
                        }
                    }
                }
                return SortBySimilarity(list, closeShapeTool_0);
            }
            return null;
        }

        internal static List<CloseShapeTool>? ApplyRotationToInnerContours(CAMShapeTool? camshapeTool_0, List<CloseShapeTool>? list_0, BevelCuttingType bevelCuttingType_0)
        {
            if (camshapeTool_0 != null && list_0 != null)
            {
                Dictionary<string, CloseShapeTool> dictionary = [];
                foreach (CloseShapeTool item in list_0)
                {
                    _ = dictionary.TryAdd(item.FamilyId, item);
                }
                List<CloseShapeTool> list = [];
                List<CloseShapeTool> closedShapeInnerObjects = camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects;
                for (int i = 0; i < closedShapeInnerObjects.Count; i++)
                {
                    CloseShapeTool closeShapeTool = closedShapeInnerObjects[i];
                    if (closeShapeTool != null)
                    {
                        CloseShapeTool? closeShapeTool2 = closeShapeTool;
                        if (bevelCuttingType_0 == BevelCuttingType.Top)
                        {
                            closeShapeTool2 = closeShapeTool.TopBevelCloseShape;
                        }
                        if (bevelCuttingType_0 == BevelCuttingType.Bottom)
                        {
                            closeShapeTool2 = closeShapeTool.BottomBevelCloseShape;
                        }
                        if (closeShapeTool2 != null && dictionary.TryGetValue(closeShapeTool2.FamilyId, out CloseShapeTool? value))
                        {
                            closeShapeTool2.RotationAngle = value.RotationAngle;
                            list.Add(closeShapeTool2);
                        }
                    }
                }
                return list;
            }
            return null;
        }

        internal static List<CloseShapeTool>? ApplyRotationToContours(BevelCuttingType bevelCuttingType_0, List<CloseShapeTool> list_0, List<CloseShapeTool> list_1)
        {
            if (list_1 != null && list_1.Count != 0 && list_0 != null && list_0.Count != 0)
            {
                Dictionary<string, CloseShapeTool> dictionary = [];
                foreach (CloseShapeTool item in list_0)
                {
                    _ = dictionary.TryAdd(item.FamilyId, item);
                }
                List<CloseShapeTool> list = [];
                {
                    foreach (CloseShapeTool item2 in list_1)
                    {
                        CloseShapeTool? closeShapeTool = item2;
                        if (bevelCuttingType_0 == BevelCuttingType.Top)
                        {
                            closeShapeTool = item2.TopBevelCloseShape;
                        }
                        if (bevelCuttingType_0 == BevelCuttingType.Bottom)
                        {
                            closeShapeTool = item2.BottomBevelCloseShape;
                        }
                        if (closeShapeTool != null && dictionary.TryGetValue(closeShapeTool.FamilyId, out CloseShapeTool? value))
                        {
                            closeShapeTool.RotationAngle = value.RotationAngle;
                            list.Add(closeShapeTool);
                        }
                    }
                    return list;
                }
            }
            return null;
        }

        internal static List<CloseShapeTool> SortBySimilarity(List<CloseShapeTool> list_0, CloseShapeTool closeShapeTool_0)
        {
            return CompareShapeHelper.Smethod_0(list_0, closeShapeTool_0);
        }

        internal static void ResetRotationAngles(List<CloseShapeTool>? list_0)
        {
            if (list_0 == null)
            {
                return;
            }
            foreach (CloseShapeTool item in list_0)
            {
                if (item != null)
                {
                    item.RotationAngle = 0.0;
                }
            }
        }

        internal static void CopyFamilyId(IDrawObject idrawObject_0, IDrawObject idrawObject_1)
        {
            idrawObject_1.FamilyId = idrawObject_0.FamilyId;
        }

        internal static bool IsSameAngle(double double_1, double double_2, int int_0 = 1)
        {
            return Math.Round(double_1 % 360.0, int_0) == Math.Round(double_2 % 360.0, int_0);
        }

        internal static int FindShapeIndexAtPoint(List<IDrawObject> list_0, UnitPoint unitPoint_0, double double_1 = 0.001)
        {
            for (int i = 0; i < list_0.Count; i++)
            {
                IDrawObject drawObject = list_0[i];
                switch (drawObject)
                {
                    case CurveTool curve when curve.ObjectType == CommonEnums.EShape.Curve:
                        {
                            CurveTool curveTool = curve;
                            if (!curveTool.CurveParam.StartPoint.EqualsInPrecision(unitPoint_0, double_1))
                            {
                                if (curveTool.CurveParam.EndPoint.EqualsInPrecision(unitPoint_0, double_1))
                                {
                                    return i;
                                }
                                break;
                            }
                            return i;
                        }
                    case LineTool lineTool when lineTool.ObjectType == CommonEnums.EShape.Line:
                        {
                            if (!lineTool.LineParam.StartPoint.EqualsInPrecision(unitPoint_0, double_1))
                            {
                                if (lineTool.LineParam.EndPoint.EqualsInPrecision(unitPoint_0, double_1))
                                {
                                    return i;
                                }
                                break;
                            }
                            return i;
                        }
                    case ArcTool arc when arc.ObjectType == CommonEnums.EShape.Arc:
                        {
                            ArcTool arcTool = arc;
                            if (!arcTool.ArcParam.StartPoint.EqualsInPrecision(unitPoint_0, double_1))
                            {
                                if (arcTool.ArcParam.EndPoint.EqualsInPrecision(unitPoint_0, double_1))
                                {
                                    return i;
                                }
                                break;
                            }
                            return i;
                        }
                    default:
                        break;
                }
            }
            return -1;
        }

        internal static double GetShapeLength(IDrawObject? shape)
        {
            return shape switch
            {
                { ObjectType: CommonEnums.EShape.Curve, ShapeParam: CurveParameter curve } => ArcHelper.GetCurveLenght(curve),
                { ObjectType: CommonEnums.EShape.Line, ShapeParam: LineParameter line } => line.Length,
                { ObjectType: CommonEnums.EShape.Arc, ShapeParam: ArcParameter arc } => ArcHelper.GetArcLenght(arc),
                not null when Enum.IsDefined(shape.ObjectType) => -1.0,
                _ => -1.0
            };
        }

        internal static double GetShapeRadius(IDrawObject? shape)
        {
            return shape switch
            {
                { ObjectType: CommonEnums.EShape.Curve, ShapeParam: CurveParameter curve } => curve.Radius,
                { ObjectType: CommonEnums.EShape.Arc3, ShapeParam: Arc3Parameter arc } => arc.Radius,
                { ObjectType: CommonEnums.EShape.Circle, ShapeParam: CircleParameter circle } => circle.Radius,
                { ObjectType: CommonEnums.EShape.Arc or CommonEnums.EShape.Arc2, ShapeParam: ArcParameter arc } => arc.Radius,
                not null when Enum.IsDefined(shape.ObjectType) => -1.0,
                _ => -1.0
            };
        }

        internal static UnitPoint GetShapeCenter(IDrawObject? shape)
        {
            return shape switch
            {
                { ObjectType: CommonEnums.EShape.Curve, ShapeParam: CurveParameter curve } => curve.CenterPoint,
                { ObjectType: CommonEnums.EShape.Arc3, ShapeParam: Arc3Parameter arc } => arc.CenterPoint,
                { ObjectType: CommonEnums.EShape.Circle, ShapeParam: CircleParameter circle } => circle.CenterPoint,
                { ObjectType: CommonEnums.EShape.Arc or CommonEnums.EShape.Arc2, ShapeParam: ArcParameter arc } => arc.CenterPoint,
                not null when Enum.IsDefined(shape.ObjectType) => UnitPoint.Empty,
                _ => UnitPoint.Empty
            };
        }

        internal static List<IDrawObject>? ExplodeToLines(IDrawObject? idrawObject_0)
        {
            if (idrawObject_0 == null)
            {
                return null;
            }
            List<IDrawObject> list = [];
            if (idrawObject_0.ObjectType == CommonEnums.EShape.Rectangle)
            {
                if (idrawObject_0 is not RectangleTool rectangleTool)
                {
                    return null;
                }
                PolyLineTool polyLine = rectangleTool.GetPolyLine();
                if (polyLine == null)
                {
                    return null;
                }
                List<LineTool> list2 = PolylineHelper.DividePolyLineToLines(polyLine);
                if (list2 == null || list2.Count == 0)
                {
                    return null;
                }
                list.AddRange(list2);
            }
            else if (idrawObject_0.ObjectType == CommonEnums.EShape.Polygon)
            {
                if (idrawObject_0 is not PolygonTool polygonTool)
                {
                    return null;
                }
                PolyLineTool polyLine2 = polygonTool.GetPolyLine();
                if (polyLine2 == null)
                {
                    return null;
                }
                List<LineTool> list3 = PolylineHelper.DividePolyLineToLines(polyLine2);
                if (list3 == null || list3.Count == 0)
                {
                    return null;
                }
                list.AddRange(list3);
            }
            else if (idrawObject_0.ObjectType == CommonEnums.EShape.PolyLine)
            {
                if (idrawObject_0 is not PolyLineTool polyLineTool_)
                {
                    return null;
                }
                List<LineTool> list4 = PolylineHelper.DividePolyLineToLines(polyLineTool_);
                if (list4 == null || list4.Count == 0)
                {
                    return null;
                }
                list.AddRange(list4);
            }
            else
            {
                list.Add(idrawObject_0);
            }
            return list;
        }

        internal static Tuple<int, IDrawObject>? FindNearestShapeSegment(List<IDrawObject> list_0, UnitPoint unitPoint_0, double double_1)
        {
            int item = -1;
            double num = -1.0;
            IDrawObject? drawObject = null;
            for (int i = 0; i < list_0.Count; i++)
            {
                bool flag = false;
                IDrawObject drawObject2 = list_0[i];
                if (drawObject2.OperationMode.Mode == CommonEnums.EOperationMode.Marking)
                {
                    continue;
                }
                UnitPoint[] polylinePoints = drawObject2.GetPolylinePoints(isAllPoints: true);
                for (int j = 0; j < polylinePoints.Length - 1; j++)
                {
                    UnitPoint unitPoint = polylinePoints[j];
                    UnitPoint unitPoint2 = polylinePoints[j + 1];
                    if (LineHelper.IsFloatingPointInLine(unitPoint, unitPoint2, unitPoint_0, double_1))
                    {
                        if (unitPoint.EqualsInPrecision4(unitPoint_0) || unitPoint2.EqualsInPrecision4(unitPoint_0))
                        {
                            item = i;
                            drawObject = drawObject2;
                            flag = true;
                            break;
                        }
                        double num2 = PointHelper.Distance(unitPoint_0, unitPoint);
                        double num3 = PointHelper.Distance(unitPoint_0, unitPoint2);
                        double num4 = (num2 < num3) ? num2 : num3;
                        if (drawObject == null || num4 < num)
                        {
                            item = i;
                            num = num4;
                            drawObject = drawObject2;
                        }
                    }
                }
                if (flag)
                {
                    break;
                }
            }
            return drawObject == null ? null : new Tuple<int, IDrawObject>(item, drawObject);
        }

        internal static UnitPoint ProjectPointOntoShape(IDrawObject? shape, UnitPoint point)
        {
            if (point.IsEmpty)
            {
                return UnitPoint.Empty;
            }

            switch (shape)
            {
                case { ObjectType: CommonEnums.EShape.Curve, ShapeParam: CurveParameter curve }:
                    return ArcHelper.GetPointOnCurveAtAngle(curve, LineHelper.LineAngle(curve.CenterPoint, point));
                case { ObjectType: CommonEnums.EShape.Arc3, ShapeParam: Arc3Parameter arc }:
                    return ArcHelper.GetPointOnCurveAtAngle(arc.GetCurveParameter(), LineHelper.LineAngle(arc.CenterPoint, point));
                case { ObjectType: CommonEnums.EShape.Line, ShapeParam: LineParameter line }:
                    UnitPoint start = line.StartPoint;
                    UnitPoint end = line.EndPoint;
                    return LineHelper.NearestPointOnLineShortExtended(ref start, ref end, ref point, bool0: false);
                case { ObjectType: CommonEnums.EShape.Circle, ShapeParam: CircleParameter circle }:
                    return CircleHelper.PointOnCircleAtAngle(circle.CenterPoint, circle.Radius, LineHelper.LineAngle(circle.CenterPoint, point));
                case { ObjectType: CommonEnums.EShape.Arc or CommonEnums.EShape.Arc2, ShapeParam: ArcParameter arc }:
                    return ArcHelper.GetPointOnCurveAtAngle(arc.GetCurveParameter(), LineHelper.LineAngle(arc.CenterPoint, point));
                case EllipseTool { ObjectType: CommonEnums.EShape.Ellipse } ellipse:
                    double angle = LineHelper.LineAngle(ellipse.EllipseParam.CenterPoint, point) - ellipse.EllipseParam.Angle;
                    return EllipseHelper.GetPointOnEllipse(ellipse, angle);
                default:
                    return UnitPoint.Empty;
            }
        }

        internal static bool HasSameRotation(CAMShapeTool camshapeTool_0, CAMShapeTool? camshapeTool_1)
        {
            if (camshapeTool_0 != null && camshapeTool_1 != null)
            {
                double double_ = camshapeTool_1.RotationAngle + camshapeTool_1.RotationAngleAdjusted;
                double double_2 = camshapeTool_0.RotationAngle + camshapeTool_0.RotationAngleAdjusted;
                return double_.EqualsInPrecision4Rounded(double_2);
            }
            return false;
        }

        internal static bool SharesAnyFamily(CloseShapeTool? closeShapeTool_0, CloseShapeTool? closeShapeTool_1)
        {
            if (closeShapeTool_0 == null || closeShapeTool_1 == null)
            {
                return false;
            }
            HashSet<string> familyIds = [];
            foreach (IDrawObject drawingObject in closeShapeTool_1.CloseShapeParam.DrawingObjects)
            {
                if (drawingObject != null)
                {
                    _ = familyIds.Add(drawingObject.FamilyId);
                }
            }
            return closeShapeTool_0.CloseShapeParam.DrawingObjects.Exists(
                drawingObject => drawingObject != null && familyIds.Contains(drawingObject.FamilyId));
        }

        internal static CommonEnums.EShape DetectShapeType(List<IDrawObject> list_0)
        {
            if (list_0.IsNullOrEmpty())
            {
                return CommonEnums.EShape.IrregularShape;
            }
            list_0 = [.. list_0.Where(idrawObject_0 => !idrawObject_0.ShapeParam.IsGeneratedObject())];
            if (list_0 != null && list_0.Count != 0 && list_0.Count <= 4)
            {
                if (list_0.Count == 3)
                {
                    if (list_0.Exists(idrawObject_0 => idrawObject_0.ObjectType != CommonEnums.EShape.Line))
                    {
                        return CommonEnums.EShape.IrregularShape;
                    }
                    bool flag = true;
                    List<LineTool> list = [.. list_0.OfType<LineTool>()];
                    int num = 0;
                    while (true)
                    {
                        if (num < list.Count)
                        {
                            int nextIndex = GetNextIndex(num, list.Count);
                            LineTool lineTool = list[num];
                            LineTool lineTool2 = list[nextIndex];
                            if (!IsObjectsConnected(lineTool, lineTool2, bool0: false, bool1: true))
                            {
                                break;
                            }
                            if (flag)
                            {
                                flag = lineTool.LineParam.Length.EqualsInPrecision4(lineTool2.LineParam.Length);
                            }
                            num++;
                            continue;
                        }
                        return flag ? CommonEnums.EShape.EquilateralTriangle : CommonEnums.EShape.Triangle;
                    }
                    return CommonEnums.EShape.IrregularShape;
                }
                if (list_0.Count == 4)
                {
                    if (list_0.Exists(idrawObject_0 => idrawObject_0.ObjectType != CommonEnums.EShape.Line))
                    {
                        return CommonEnums.EShape.IrregularShape;
                    }
                    bool flag2 = true;
                    List<LineTool> list2 = [.. list_0.OfType<LineTool>()];
                    int num2 = 0;
                    while (true)
                    {
                        if (num2 < list2.Count)
                        {
                            int nextIndex2 = GetNextIndex(num2, list2.Count);
                            LineTool lineTool3 = list2[num2];
                            LineTool lineTool4 = list2[nextIndex2];
                            if (IsObjectsConnected(lineTool3, lineTool4, bool0: false, bool1: true))
                            {
                                double angleBetweenLines = LineHelper.GetAngleBetweenLines(lineTool3, lineTool4, lineTool3.LineParam.EndPoint);
                                if (!angleBetweenLines.EqualsInPrecision(90.0, 0.1))
                                {
                                    break;
                                }
                                if (flag2)
                                {
                                    flag2 = lineTool3.LineParam.Length.EqualsInPrecision4(lineTool4.LineParam.Length);
                                }
                                num2++;
                                continue;
                            }
                            return CommonEnums.EShape.IrregularShape;
                        }
                        return flag2 ? CommonEnums.EShape.Square : CommonEnums.EShape.Rectangle;
                    }
                    return CommonEnums.EShape.IrregularShape;
                }
                return CommonEnums.EShape.IrregularShape;
            }
            return CommonEnums.EShape.IrregularShape;
        }

        internal static UnitPoint GetShapeReferencePoint(CommonEnums.EShape eShape_0, List<IDrawObject> list_0)
        {
            if (list_0.IsNullOrEmpty())
            {
                return UnitPoint.Empty;
            }
            if (!IsRegularShapeType(eShape_0))
            {
                return UnitPoint.Empty;
            }
            if (eShape_0 is not CommonEnums.EShape.Triangle and not CommonEnums.EShape.EquilateralTriangle)
            {
                return RectangleHelper.RectangleCenterPoint(RectangleHelper.GetBoundingRectangle(list_0));
            }
            if (list_0.Count < 3 || list_0[0] is not LineTool lineTool || list_0[1] is not LineTool lineTool2 || list_0[2] is not LineTool lineTool3)
            {
                return UnitPoint.Empty;
            }
            LineTool line = LineTool.GetLine(new LineParameter(LineHelper.LineMidpoint(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint), lineTool2.LineParam.EndPoint));
            LineTool line2 = LineTool.GetLine(new LineParameter(LineHelper.LineMidpoint(lineTool2.LineParam.StartPoint, lineTool2.LineParam.EndPoint), lineTool3.LineParam.EndPoint));
            return LineHelper.FindApparentIntersectPoint(line, line2, bool0: false, bool1: false);
        }

        internal static bool IsRegularShapeType(CommonEnums.EShape eShape_0)
        {
            return eShape_0 is CommonEnums.EShape.Square or CommonEnums.EShape.Rectangle or CommonEnums.EShape.EquilateralTriangle or CommonEnums.EShape.Triangle;
        }

        internal static CommonEnums.DrawingObjectCollectionType GetCollectionType(List<IDrawObject> list_0, bool bool_0 = false)
        {
            if (list_0.IsNullOrEmpty())
            {
                return CommonEnums.DrawingObjectCollectionType.None;
            }
            bool flag = list_0.Exists(idrawObject_0 => idrawObject_0.ObjectType == CommonEnums.EShape.Line);
            bool flag2 = false;
            flag2 = (!bool_0) ? list_0.Exists(idrawObject_0 => idrawObject_0.ObjectType is CommonEnums.EShape.Arc or CommonEnums.EShape.Arc2 or CommonEnums.EShape.Arc3 or CommonEnums.EShape.Curve) : list_0.Exists(idrawObject_0 => !idrawObject_0.ShapeParam.IsGeneratedObject() && (idrawObject_0.ObjectType == CommonEnums.EShape.Arc || idrawObject_0.ObjectType == CommonEnums.EShape.Arc2 || idrawObject_0.ObjectType == CommonEnums.EShape.Arc3 || idrawObject_0.ObjectType == CommonEnums.EShape.Curve));
            return flag && flag2
                ? CommonEnums.DrawingObjectCollectionType.LinesAndArcs
                : flag && !flag2
                ? CommonEnums.DrawingObjectCollectionType.OnlyLines
                : !flag && flag2 ? CommonEnums.DrawingObjectCollectionType.OnlyArcs : CommonEnums.DrawingObjectCollectionType.None;
        }

        internal static bool HasConvexArc(CloseShapeTool closeShapeTool_0, List<IDrawObject> list_0, bool bool_0 = true)
        {
            if (closeShapeTool_0 != null && !list_0.IsNullOrEmpty())
            {
                List<CurveTool> list = [.. list_0.OfType<CurveTool>()];
                if (list.IsNullOrEmpty())
                {
                    return false;
                }
                int num = 0;
                while (true)
                {
                    if (num < list.Count)
                    {
                        CurveTool curveTool = list[num];
                        if (curveTool != null && (!bool_0 || !curveTool.ShapeParam.IsGeneratedObject()) && ArcHelper.IsConvexCurve(curveTool, closeShapeTool_0))
                        {
                            break;
                        }
                        num++;
                        continue;
                    }
                    return false;
                }
                return true;
            }
            return false;
        }

        internal static bool IsPointOnGeometry(IDrawObject? shape, UnitPoint point, double tolerance)
        {
            return shape switch
            {
                { ObjectType: CommonEnums.EShape.Curve, ShapeParam: CurveParameter curve } => ArcHelper.IsPointOnCurve(curve, point, tolerance),
                { ObjectType: CommonEnums.EShape.Line, ShapeParam: LineParameter line } => LineHelper.IsPointInLine(line, point, tolerance),
                { ObjectType: CommonEnums.EShape.Circle, ShapeParam: CircleParameter circle } => CircleHelper.IsPointInCircle(circle.CenterPoint, circle.Radius, point, tolerance),
                { ObjectType: CommonEnums.EShape.Arc, ShapeParam: ArcParameter arc } => ArcHelper.IsPointOnArc(arc, point, tolerance),
                { ObjectType: CommonEnums.EShape.Ellipse, ShapeParam: EllipseParameter ellipse } => EllipseHelper.IsPointOnEllipse(ellipse, point, tolerance),
                PolyLineTool { ObjectType: CommonEnums.EShape.PolyLine } polyline => IsPointOnSegmentChain(polyline.PolyLineParam.PolylinePoints, point, tolerance),
                PolygonTool { ObjectType: CommonEnums.EShape.Polygon } polygon => IsPointOnSegmentChain(polygon.PolygonParam.PolygonPoints, point, tolerance),
                _ => false
            };
        }

        private static bool IsPointOnSegmentChain(List<UnitPoint> points, UnitPoint point, double tolerance)
        {
            for (int i = 1; i < points.Count; i++)
            {
                if (LineHelper.IsPointInLine(points[i - 1], points[i], point, tolerance))
                {
                    return true;
                }
            }
            return false;
        }

        public static bool CanArcOrCurveMakeCircle(double double1, IDrawObject idrawObject0)
        {
            ArgumentNullException.ThrowIfNull(idrawObject0);
            const double sweepTolerance = 0.5;
            return idrawObject0 switch
            {
                { ObjectType: CommonEnums.EShape.Arc, ShapeParam: ArcParameter arc } =>
                    (Math.Abs(arc.SweepAngle) % 360.0).EqualsInPrecision(360.0, sweepTolerance) && arc.StartPoint.IsConnected(arc.EndPoint, double1),
                { ObjectType: CommonEnums.EShape.Arc3, ShapeParam: Arc3Parameter arc } =>
                    (Math.Abs(arc.SweepAngle) % 360.0).EqualsInPrecision(360.0, sweepTolerance) && arc.P1.IsConnected(arc.P3, double1),
                { ObjectType: CommonEnums.EShape.Curve, ShapeParam: CurveParameter curve } =>
                    (Math.Abs(curve.SweepAngle) % 360.0).EqualsInPrecision(360.0, sweepTolerance) && curve.StartPoint.IsConnected(curve.EndPoint, double1),
                _ => false
            };
        }

        public static bool IsPointInsidePolygon(UnitPoint unitPoint0, IReadOnlyList<UnitPoint> list0)
        {
            if (list0.IsNullOrEmpty())
            {
                return false;
            }
            bool flag = false;
            int count = list0.Count;
            int num = 0;
            int index = count - 1;
            while (num < count)
            {
                UnitPoint unitPoint = list0[num];
                UnitPoint unitPoint2 = list0[index];
                bool flag2 = (unitPoint.Y > unitPoint0.Y) != (unitPoint2.Y > unitPoint0.Y);
                bool flag3 = unitPoint0.X < ((unitPoint2.X - unitPoint.X) * (unitPoint0.Y - unitPoint.Y) / (unitPoint2.Y - unitPoint.Y)) + unitPoint.X;
                if (flag2 && flag3)
                {
                    flag = !flag;
                }
                index = num++;
            }
            return flag;
        }

        internal static Tuple<int, T>? FindWithIndex<T>(T gparam_0, List<T> list_0, Func<T, T, bool> func_182)
        {
            if (gparam_0 != null && !list_0.IsNullOrEmpty())
            {
                int num = 0;
                T val;
                while (true)
                {
                    if (num < list_0.Count)
                    {
                        val = list_0[num];
                        if (func_182(gparam_0, val))
                        {
                            break;
                        }
                        num++;
                        continue;
                    }
                    return null;
                }
                return Tuple.Create(num, val);
            }
            return null;
        }

        private const double CamSplineToleranceMillimeters = 0.05;

        public static List<IDrawObject> ConvertSplinesToPolylines(List<IDrawObject> drawing)
        {
            return ConvertSplinesToPolylines(drawing, Configuration.GetConfiguration().MeasurementUnit);
        }

        public static List<IDrawObject> ConvertSplinesToPolylines(List<IDrawObject> drawing, CommonEnums.EMeasurementUnit unit)
        {
            double tolerance = CamSplineToleranceMillimeters * UnitHelper.ConversionFactor(DrawingUnits.Millimeters,
                unit == CommonEnums.EMeasurementUnit.INCH ? DrawingUnits.Inches : DrawingUnits.Millimeters);
            ArgumentNullException.ThrowIfNull(drawing);
            return drawing.ConvertAll(shape => ConvertCamSpline(shape, tolerance));
        }

        private static IDrawObject ConvertCamSpline(IDrawObject shape, double tolerance)
        {
            if (shape is SplineTool spline)
            {
                UnitPoint[] vertices = spline.SplineParam.ApproximateForCam(tolerance) ?? throw new InvalidDataException(string.Format(CultureInfo.CurrentCulture,
                        LocalizedText.GetRequired("Workspace.SplineConversionFailed"), CamSplineToleranceMillimeters));
                PolyLineTool polyline = PolyLineTool.GetPolyLine(vertices);
                polyline.SetProperties(spline);
                return polyline;
            }
            if (shape is JoinTool join)
            {
                List<IDrawObject> source = join.JointToolParameter.DrawingObjects;
                List<IDrawObject> children = source.ConvertAll(child => ConvertCamSpline(child, tolerance));
                if (!children.SequenceEqual(source, ReferenceEqualityComparer.Instance))
                {
                    JoinTool replacement = JoinTool.GetJoinTool(new JointToolParameter { DrawingObjects = children });
                    replacement.SetProperties(join);
                    return replacement;
                }
            }
            return shape;
        }

        public static UnitPoint GetMidPoint(IDrawObject? idrawObject0)
        {
            ArgumentNullException.ThrowIfNull(idrawObject0);
            switch (idrawObject0)
            {
                default:
                    {
                        if (idrawObject0.ShapeParam.Points.IsNullOrEmpty())
                        {
                            return UnitPoint.Empty;
                        }
                        int num = idrawObject0.ShapeParam.Points.Length / 2;
                        return num < idrawObject0.ShapeParam.Points.Length - 1 ? idrawObject0.ShapeParam.Points[num] : UnitPoint.Empty;
                    }
                case CurveTool curve when curve.ObjectType == CommonEnums.EShape.Curve:
                    return curve.CurveParam.ArcCenter;
                case LineTool lineTool when lineTool.ObjectType == CommonEnums.EShape.Line:
                    return LineHelper.LineMidpoint(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint);
                case CircleTool circle when circle.ObjectType == CommonEnums.EShape.Circle:
                    {
                        CircleParameter circleParam = circle.CircleParam;
                        return HitUtil.LineEndpointFloating(circleParam.CenterPoint, 0.0, circleParam.Radius, bool0: false);
                    }
                case ArcTool arc when arc.ObjectType == CommonEnums.EShape.Arc:
                    return arc.ArcParam.ArcCenter;
            }
        }

        public static IDrawObject? GetDrawingObjectToMeasure(UnitPoint unitPoint0, IReadOnlyList<IDrawObject> list0)
        {
            ArgumentNullException.ThrowIfNull(list0);
            foreach (IDrawObject item in list0)
            {
                if (IsPointOnGeometry(item, unitPoint0, 4.0))
                {
                    return item;
                }
            }
            return null;
        }

        public static IDrawObject? GetChildDrawingObject(UnitPoint unitPoint0, IDrawObject? idrawObject0)
        {
            if (idrawObject0 == null)
            {
                return null;
            }
            switch (idrawObject0)
            {
                case JoinTool join when join.ObjectType == CommonEnums.EShape.JoinTool:
                    {
                        IDrawObject? drawObject2 = FindShapeAtPoint(unitPoint0, join.JointToolParameter.DrawingObjects);
                        if (drawObject2 != null)
                        {
                            switch (drawObject2.ObjectType)
                            {
                                case CommonEnums.EShape.Rectangle:
                                case CommonEnums.EShape.PolyLine:
                                case CommonEnums.EShape.Polygon:
                                case CommonEnums.EShape.CAMShape:
                                case CommonEnums.EShape.JoinTool:
                                    return GetChildDrawingObject(unitPoint0, drawObject2);
                                case CommonEnums.EShape.Line or CommonEnums.EShape.Circle or CommonEnums.EShape.Arc or
                                    CommonEnums.EShape.Ellipse or CommonEnums.EShape.Text or
                                    CommonEnums.EShape.ClosedShape or CommonEnums.EShape.LeadInLeadOut or
                                    CommonEnums.EShape.CuttingTool or CommonEnums.EShape.Arc2 or
                                    CommonEnums.EShape.Arc3 or CommonEnums.EShape.BezierCurve or
                                    CommonEnums.EShape.PolyBezierCurve or CommonEnums.EShape.Remnant or
                                    CommonEnums.EShape.Curve or CommonEnums.EShape.Dimension or
                                    CommonEnums.EShape.Insert or CommonEnums.EShape.Spline or
                                    CommonEnums.EShape.MText or CommonEnums.EShape.RectangleUsingHeightWidth or
                                    CommonEnums.EShape.RectangleUsingStartPointEndPoint or
                                    CommonEnums.EShape.LineUsingInputDialog or
                                    CommonEnums.EShape.CircleUsingInputDialog or
                                    CommonEnums.EShape.PolygonUsingInputDialog or
                                    CommonEnums.EShape.EllipseUsingInputDialog or CommonEnums.EShape.ErrorTool or
                                    CommonEnums.EShape.Point or CommonEnums.EShape.Oval or
                                    CommonEnums.EShape.RadiusSlot or CommonEnums.EShape.CommonCutGuide or
                                    CommonEnums.EShape.CommonCutLeadGuide or
                                    CommonEnums.EShape.CommonCutLeadDirectionGuide or CommonEnums.EShape.Square or
                                    CommonEnums.EShape.EquilateralTriangle or CommonEnums.EShape.Triangle or
                                    CommonEnums.EShape.IrregularShape or CommonEnums.EShape.Image or
                                    CommonEnums.EShape.TextMark:
                                default:
                                    break;
                            }
                        }
                        return drawObject2;
                    }
                case CAMShapeTool camShape when camShape.ObjectType == CommonEnums.EShape.CAMShape:
                    {
                        CAMShapeTool cAMShapeTool = camShape;
                        IDrawObject? drawObject = FindContourShapeAtPointOrNull(unitPoint0, cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer);
                        if (drawObject != null)
                        {
                            return drawObject;
                        }
                        List<CloseShapeTool> closedShapeInnerObjects = cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects;
                        int num = 0;
                        while (true)
                        {
                            if (num < closedShapeInnerObjects.Count)
                            {
                                CloseShapeTool closeShapeTool_ = closedShapeInnerObjects[num];
                                drawObject = FindContourShapeAtPointOrNull(unitPoint0, closeShapeTool_);
                                if (drawObject != null)
                                {
                                    break;
                                }
                                num++;
                                continue;
                            }
                            return null;
                        }
                        return drawObject;
                    }
                default:
                    return null;
                case { ObjectType: CommonEnums.EShape.Rectangle }:
                case { ObjectType: CommonEnums.EShape.PolyLine }:
                case { ObjectType: CommonEnums.EShape.Polygon }:
                    {
                        List<IDrawObject> lines = PolyLineTool.GetLines(idrawObject0.GetPolylinePoints(isAllPoints: true));
                        if (lines.IsNullOrEmpty())
                        {
                            return null;
                        }
                        foreach (IDrawObject item in lines)
                        {
                            if (IsPointOnGeometry(item, unitPoint0, 4.0))
                            {
                                return item;
                            }
                        }
                        return null;
                    }
            }
        }

        private static IDrawObject? FindShapeAtPoint(UnitPoint unitPoint_0, List<IDrawObject> list_0)
        {
            if (list_0.IsNullOrEmpty())
            {
                return null;
            }
            int num = 0;
            IDrawObject drawObject;
            while (true)
            {
                if (num < list_0.Count)
                {
                    drawObject = list_0[num];
                    if (IsPointOnGeometry(drawObject, unitPoint_0, 4.0))
                    {
                        break;
                    }
                    num++;
                    continue;
                }
                return null;
            }
            return drawObject;
        }

        private static IDrawObject? FindContourShapeAtPointOrNull(UnitPoint unitPoint_0, CloseShapeTool? closeShapeTool_0)
        {
            if (closeShapeTool_0 == null)
            {
                return null;
            }
            IDrawObject? drawObject = FindContourShapeAtPoint(unitPoint_0, closeShapeTool_0);
            if (drawObject != null)
            {
                return drawObject;
            }
            drawObject = FindContourShapeAtPoint(unitPoint_0, closeShapeTool_0.TopBevelCloseShape);
            if (drawObject != null)
            {
                return drawObject;
            }
            drawObject = FindContourShapeAtPoint(unitPoint_0, closeShapeTool_0.BottomBevelCloseShape);
            return drawObject ?? null;
        }

        private static IDrawObject? FindContourShapeAtPoint(UnitPoint unitPoint_0, CloseShapeTool? closeShapeTool_0)
        {
            return closeShapeTool_0 == null ? null : FindShapeAtPoint(unitPoint_0, closeShapeTool_0.CloseShapeParam.DrawingObjects);
        }

        internal static bool IsRectangleOfLines(List<IDrawObject> list_0)
        {
            if (list_0.IsNullOrEmpty())
            {
                return false;
            }
            list_0 = [.. list_0.Where(idrawObject_0 => !idrawObject_0.ShapeParam.IsGeneratedObject())];
            if (list_0 != null && list_0.Count != 0)
            {
                if (list_0.Exists(idrawObject_0 => idrawObject_0.ObjectType != CommonEnums.EShape.Line))
                {
                    return false;
                }
                List<LineTool> list = [.. list_0.OfType<LineTool>()];
                int num = 0;
                while (true)
                {
                    if (num < list.Count)
                    {
                        int nextIndex = GetNextIndex(num, list.Count);
                        LineTool lineTool = list[num];
                        LineTool lineTool2 = list[nextIndex];
                        if (!IsObjectsConnected(lineTool, lineTool2, bool0: false, bool1: true) || !lineTool.LineParam.Angle.EqualsInPrecision(lineTool2.LineParam.Angle, 0.1))
                        {
                            double angleBetweenLines = LineHelper.GetAngleBetweenLines(lineTool, lineTool2, lineTool.LineParam.EndPoint);
                            if (!angleBetweenLines.EqualsInPrecision(90.0, 0.1))
                            {
                                break;
                            }
                        }
                        num++;
                        continue;
                    }
                    return true;
                }
                return false;
            }
            return false;
        }

    }
}
