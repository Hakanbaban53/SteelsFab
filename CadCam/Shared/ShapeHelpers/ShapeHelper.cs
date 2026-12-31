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

            public ConnectionType Type { get; set; }

            public double Distance { get; set; }
        }

        public class VertexConnection2
        {
            public int Index { get; set; }

            public double Distance { get; set; }
        }

        public const string TransparentColor = CAMShapeTool.TransparentFill;


        public static void CheckForCloseShape(ref CadCanvas? cadCanvas, double tolerance)
        {
            List<IShapeParameter> shapeParameters = [];
            ArgumentNullException.ThrowIfNull(cadCanvas);
            List<IDrawObject> list = [.. cadCanvas.DataModel.SelectedObjects];
            foreach (IDrawObject @object in cadCanvas.DataModel.BackgroundLayer.Objects)
            {
                cadCanvas.DataModel.RemoveFromSelectedObjectList(@object);
            }
            if (TryCloseSelectedShapes(tolerance, ref cadCanvas, ref shapeParameters))
            {
                return;
            }
            if (shapeParameters.Count > 0)
            {
                foreach (IShapeParameter item in shapeParameters)
                {
                    UnitPoint[] array = item switch
                    {
                        LightCurveParameter curve => [new UnitPoint(curve.X1, curve.Y1), new UnitPoint(curve.X2, curve.Y2)],
                        LightLineParameter line => [new UnitPoint(line.X1, line.Y1), new UnitPoint(line.X2, line.Y2)],
                        _ => item.Points
                    };
                    foreach (IDrawObject drawobject in list)
                    {
                        UnitPoint[] points = drawobject.ShapeParam.Points;
                        int num = points.Length;
                        _ = array.Length;
                        if (points.Except(array).Count() < num)
                        {
                            cadCanvas.DataModel.AddObjectToSelectedList(drawobject);
                            break;
                        }
                    }
                }
                return;
            }
            List<IDrawObject> drawObjects = [];
            if (!HitUtil.IsShapeSelfIntersectsForAll(cadCanvas.DataModel.DrawingObjects, tolerance, ref drawObjects))
            {
                return;
            }
            foreach (IDrawObject drawObject in drawObjects)
            {
                cadCanvas.DataModel.AddObjectToSelectedList(drawObject);
            }
        }

        private static bool TryCloseSelectedShapes(double tolerance, ref CadCanvas cadCanvas, ref List<IShapeParameter> shapeParameters)
        {
            if (cadCanvas.DataModel.SelectedCount == 0)
            {
                _ = Common.ShowMessage(CommonFunction.GetUIMessage("SELECTION_ERROR_SELECTSHAPE"), CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
                return false;
            }
            List<IDrawObject> list = [.. cadCanvas.DataModel.SelectedObjects];
            _ = list.RemoveAll(drawObject => drawObject.ObjectType is CommonEnums.EShape.MText or CommonEnums.EShape.Text or CommonEnums.EShape.Insert or CommonEnums.EShape.Dimension or CommonEnums.EShape.ErrorTool);
            List<CloseShapeTool> closedShapes = CloseShapeTool.GetClosedShapes(list, tolerance, ref shapeParameters);
            cadCanvas.DataModel.RemoveSelectedObjects();
            cadCanvas.DataModel.DeselectedAllShapes();
            if (closedShapes.Count > 0 && shapeParameters.Count <= 0)
            {
                try
                {
                    CAMShapeTool cAMShapeTool = new(closedShapes, MarkingHelper.GetMarkingShapes([.. cadCanvas.DataModel.SelectedObjects]), OpenShapeHelper.GetOpenShapes([.. cadCanvas.DataModel.SelectedObjects]), null, keepExisting: true);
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

        private static void ConnectCurveToCurve(CurveTool firstCurve, CurveTool secondCurve)
        {
            if (firstCurve.CurveParam.StartPoint.IsConnected(secondCurve.CurveParam.EndPoint) && firstCurve.CurveParam.EndPoint.IsConnected(secondCurve.CurveParam.StartPoint))
            {
                return;
            }
            if (firstCurve.CurveParam.StartPoint.IsConnected(secondCurve.CurveParam.EndPoint))
            {
                firstCurve.CurveParam.ChangeParameterOrder();
                secondCurve.CurveParam.ChangeParameterOrder();
            }
            else if (firstCurve.CurveParam.StartPoint.IsConnected(secondCurve.CurveParam.StartPoint))
            {
                firstCurve.CurveParam.ChangeParameterOrder();
            }
            else if (firstCurve.CurveParam.EndPoint.IsConnected(secondCurve.CurveParam.EndPoint))
            {
                secondCurve.CurveParam.ChangeParameterOrder();
            }
            else
            {
                if (firstCurve.CurveParam.EndPoint.IsConnected(secondCurve.CurveParam.StartPoint))
                {
                    return;
                }
                List<VertexConnection> vertexConnections = [];
                double naN = double.NaN;
                if (firstCurve.CurveParam.StartPoint.IsConnected(secondCurve.CurveParam.EndPoint, CommonConstants.ArrangeTolerance, ref naN))
                {
                    vertexConnections.Add(new VertexConnection
                    {
                        Type = VertexConnection.ConnectionType.StartEnd,
                        Distance = naN
                    });
                }
                if (firstCurve.CurveParam.StartPoint.IsConnected(secondCurve.CurveParam.StartPoint, CommonConstants.ArrangeTolerance, ref naN))
                {
                    vertexConnections.Add(new VertexConnection
                    {
                        Type = VertexConnection.ConnectionType.StartStart,
                        Distance = naN
                    });
                }
                if (firstCurve.CurveParam.EndPoint.IsConnected(secondCurve.CurveParam.EndPoint, CommonConstants.ArrangeTolerance, ref naN))
                {
                    vertexConnections.Add(new VertexConnection
                    {
                        Type = VertexConnection.ConnectionType.EndEnd,
                        Distance = naN
                    });
                }
                if (firstCurve.CurveParam.EndPoint.IsConnected(secondCurve.CurveParam.StartPoint, CommonConstants.ArrangeTolerance, ref naN))
                {
                    vertexConnections.Add(new VertexConnection
                    {
                        Type = VertexConnection.ConnectionType.EndStart,
                        Distance = naN
                    });
                }
                if (vertexConnections.Count == 0)
                {
                    return;
                }
                VertexConnection? vertexConnection = vertexConnections.FirstOrDefault(otherVertexConnection => otherVertexConnection.Distance == vertexConnections.Min(secondVertexConnection => secondVertexConnection.Distance));
                if (vertexConnection != null)
                {
                    switch (vertexConnection.Type)
                    {
                        case VertexConnection.ConnectionType.StartStart:
                            firstCurve.CurveParam.ChangeParameterOrder();
                            break;
                        case VertexConnection.ConnectionType.StartEnd:
                            firstCurve.CurveParam.ChangeParameterOrder();
                            secondCurve.CurveParam.ChangeParameterOrder();
                            break;
                        case VertexConnection.ConnectionType.EndEnd:
                            secondCurve.CurveParam.ChangeParameterOrder();
                            break;
                        case VertexConnection.ConnectionType.EndStart:
                            break;
                        default:
                            break;
                    }
                }
            }
        }

        public static List<IDrawObject> MeetLines(LineTool firstLine, LineTool secondLine, double offsetBy, bool useInternalJoin, UnitPoint endPoint, CommonEnums.EArc3PDirection eArc3PDirection0)
        {
            List<IDrawObject> list = [];
            ArgumentNullException.ThrowIfNull(firstLine);
            ArgumentNullException.ThrowIfNull(secondLine);
            if (firstLine.LineParam.EndPoint.IsConnected(secondLine.LineParam.StartPoint, CommonConstants.MeetTolerance))
            {
                UnitPoint secondUnitPoint = UnitPoint.Empty;
                if (LineHelper.LinesIntersect(firstLine.LineParam.StartPoint, firstLine.LineParam.EndPoint, secondLine.LineParam.StartPoint, secondLine.LineParam.EndPoint, ref secondUnitPoint, requireOnFirst: true, requireOnSecond: true))
                {
                    if (PointHelper.Distance(firstLine.LineParam.EndPoint, secondUnitPoint) > offsetBy * 2.0)
                    {
                        secondUnitPoint = secondLine.LineParam.StartPoint;
                    }
                    firstLine.LineParam.EndPoint = secondUnitPoint;
                    secondLine.LineParam.StartPoint = secondUnitPoint;
                    list.Add(firstLine);
                    list.Add(secondLine);
                }
                else
                {
                    firstLine.LineParam.EndPoint = secondLine.LineParam.StartPoint;
                    list.Add(firstLine);
                    list.Add(secondLine);
                }
                return list;
            }
            UnitPoint unitPoint = UnitPoint.Empty;
            if (LineHelper.LinesIntersect(firstLine.LineParam.StartPoint, firstLine.LineParam.EndPoint, secondLine.LineParam.StartPoint, secondLine.LineParam.EndPoint, ref unitPoint, requireOnFirst: true, requireOnSecond: true))
            {
                bool flag = LineHelper.IsPointInLine(firstLine.LineParam.StartPoint, firstLine.LineParam.EndPoint, unitPoint, CommonConstants.PointTolerance);
                bool isPointInLine = LineHelper.IsPointInLine(secondLine.LineParam.StartPoint, secondLine.LineParam.EndPoint, unitPoint, CommonConstants.PointTolerance);
                if (flag && isPointInLine)
                {
                    firstLine.LineParam.EndPoint = unitPoint;
                    secondLine.LineParam.StartPoint = unitPoint;
                    list.Add(firstLine);
                    list.Add(secondLine);
                }
                else if (flag)
                {
                    IDrawObject item = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(firstLine.LineParam.EndPoint, secondLine.LineParam.StartPoint));
                    list.Add(firstLine);
                    list.Add(item);
                    list.Add(secondLine);
                }
                else if (isPointInLine)
                {
                    IDrawObject shape = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(firstLine.LineParam.EndPoint, secondLine.LineParam.StartPoint));
                    list.Add(firstLine);
                    list.Add(shape);
                    list.Add(secondLine);
                }
                else
                {
                    UnitPoint p = ShapeOffsetHelper.FindOffsetCenterPoint(firstLine, secondLine, offsetBy, useInternalJoin, endPoint, eArc3PDirection0);
                    CurveParameter curveParameter = new(firstLine.LineParam.EndPoint, p, secondLine.LineParam.StartPoint)
                    {
                        IsGenerated = true
                    };
                    CurveParameter shapeParam = curveParameter;
                    if (!shapeParam.CenterPoint.IsNaN)
                    {
                        IDrawObject drawObject = ShapeFactory.CreateShape(CommonEnums.EShape.Curve, shapeParam);
                        list.Add(firstLine);
                        list.Add(drawObject);
                        list.Add(secondLine);
                    }
                    else
                    {
                        IDrawObject otherShape = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(firstLine.LineParam.EndPoint, secondLine.LineParam.StartPoint));
                        list.Add(firstLine);
                        list.Add(otherShape);
                        list.Add(secondLine);
                    }
                }
            }
            else
            {
                UnitPoint p2 = ShapeOffsetHelper.FindOffsetCenterPoint(firstLine, secondLine, offsetBy, useInternalJoin, endPoint, eArc3PDirection0);
                CurveParameter otherCurveParameter = new(firstLine.LineParam.EndPoint, p2, secondLine.LineParam.StartPoint)
                {
                    IsGenerated = true
                };
                CurveParameter otherShapeParam = otherCurveParameter;
                if (!otherShapeParam.CenterPoint.IsNaN)
                {
                    IDrawObject thirdShape = ShapeFactory.CreateShape(CommonEnums.EShape.Curve, otherShapeParam);
                    list.Add(firstLine);
                    list.Add(thirdShape);
                    list.Add(secondLine);
                }
                else
                {
                    IDrawObject fourthShape = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(firstLine.LineParam.EndPoint, secondLine.LineParam.StartPoint));
                    list.Add(firstLine);
                    list.Add(fourthShape);
                    list.Add(secondLine);
                }
            }
            return list;
        }

        public static List<IDrawObject> MeetLineCurve(LineTool line, CurveTool curve, double offsetBy, bool useInternalJoin, UnitPoint endPoint, CommonEnums.EArc3PDirection eArc3PDirection0)
        {
            List<IDrawObject> list = [];
            ArgumentNullException.ThrowIfNull(line);
            ArgumentNullException.ThrowIfNull(curve);
            if (line.LineParam.EndPoint.IsConnected(curve.CurveParam.StartPoint, CommonConstants.MeetTolerance))
            {
                line.LineParam.EndPoint = curve.CurveParam.StartPoint;
                list.Add(line);
                list.Add(curve);
                return list;
            }
            double firstX = 0.0;
            double firstY = 0.0;
            double secondX = 0.0;
            double secondY = 0.0;
            int num = CircleHelper.FindLineCircleIntersections(curve.CurveParam.CenterPoint.X, curve.CurveParam.CenterPoint.Y, curve.CurveParam.Radius, line.LineParam.StartPoint.X, line.LineParam.StartPoint.Y, line.LineParam.EndPoint.X, line.LineParam.EndPoint.Y, ref firstX, ref firstY, ref secondX, ref secondY);
            if (num == 0)
            {
                LineTool lineSegmentFragmentFromCurve = GetLineSegmentFragmentFromCurve(curve, atStart: true);
                UnitPoint p = ShapeOffsetHelper.FindOffsetCenterPoint(line, lineSegmentFragmentFromCurve, offsetBy, useInternalJoin, endPoint, eArc3PDirection0);
                CurveParameter curveParameter = new(line.LineParam.EndPoint, p, curve.CurveParam.StartPoint)
                {
                    IsGenerated = true
                };
                CurveParameter shapeParam = curveParameter;
                if (!shapeParam.CenterPoint.IsNaN)
                {
                    IDrawObject item = ShapeFactory.CreateShape(CommonEnums.EShape.Curve, shapeParam);
                    list.Add(line);
                    list.Add(item);
                    list.Add(curve);
                }
                else
                {
                    IDrawObject shape = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(line.LineParam.EndPoint, lineSegmentFragmentFromCurve.LineParam.StartPoint));
                    list.Add(line);
                    list.Add(shape);
                    list.Add(curve);
                }
            }
            else
            {
                UnitPoint unitPoint = new(firstX, firstY);
                UnitPoint secondUnitPoint = new(secondX, secondY);
                if (num == 2)
                {
                    unitPoint = SelectLineAndArcIntersectionPointExtended(line, curve, unitPoint, secondUnitPoint, preferFirst: true);
                }
                bool flag = LineHelper.IsPointInLine(line.LineParam.StartPoint, line.LineParam.EndPoint, unitPoint, CommonConstants.PointTolerance);
                bool isPointOnCurve;
                if ((isPointOnCurve = ArcHelper.IsPointOnCurve(curve.CurveParam, unitPoint, CommonConstants.LineIntersectionTolerance)) && flag)
                {
                    line.LineParam.EndPoint = unitPoint;
                    curve.CurveParam.StartPoint = unitPoint;
                    list.Add(line);
                    list.Add(curve);
                }
                else if (isPointOnCurve)
                {
                    IDrawObject drawObject = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(line.LineParam.EndPoint, curve.CurveParam.StartPoint));
                    list.Add(line);
                    list.Add(drawObject);
                    list.Add(curve);
                }
                else if (flag)
                {
                    IDrawObject otherShape = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(line.LineParam.EndPoint, curve.CurveParam.StartPoint));
                    list.Add(line);
                    list.Add(otherShape);
                    list.Add(curve);
                }
                else
                {
                    LineTool otherLineSegmentFragmentFromCurve = GetLineSegmentFragmentFromCurve(curve, atStart: true);
                    UnitPoint otherUnitPoint = ShapeOffsetHelper.FindOffsetCenterPoint(line, otherLineSegmentFragmentFromCurve, offsetBy, useInternalJoin, endPoint, eArc3PDirection0);
                    CurveParameter otherCurveParameter = new(line.LineParam.EndPoint, otherUnitPoint, curve.CurveParam.StartPoint)
                    {
                        IsGenerated = true
                    };
                    CurveParameter otherShapeParam = otherCurveParameter;
                    if (!otherShapeParam.CenterPoint.IsNaN && otherShapeParam.ArcCenter.EqualsInPrecision(otherUnitPoint, CommonConstants.ArrangeTolerance))
                    {
                        IDrawObject thirdShape = ShapeFactory.CreateShape(CommonEnums.EShape.Curve, otherShapeParam);
                        list.Add(line);
                        list.Add(thirdShape);
                        list.Add(curve);
                    }
                    else
                    {
                        IDrawObject fourthShape = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(line.LineParam.EndPoint, curve.CurveParam.StartPoint));
                        list.Add(line);
                        list.Add(fourthShape);
                        list.Add(curve);
                    }
                }
            }
            return list;
        }

        public static List<IDrawObject> MeetCurveLine(CurveTool curve, LineTool line, double offsetBy, bool useInternalJoin, UnitPoint endPoint, CommonEnums.EArc3PDirection eArc3PDirection0)
        {
            List<IDrawObject> list = [];
            ArgumentNullException.ThrowIfNull(curve);
            ArgumentNullException.ThrowIfNull(line);
            if (curve.CurveParam.EndPoint.IsConnected(line.LineParam.StartPoint, CommonConstants.MeetTolerance))
            {
                curve.CurveParam.EndPoint = line.LineParam.StartPoint;
                list.Add(curve);
                list.Add(line);
                return list;
            }
            double firstX = 0.0;
            double firstY = 0.0;
            double secondX = 0.0;
            double secondY = 0.0;
            int num = CircleHelper.FindLineCircleIntersections(curve.CurveParam.CenterPoint.X, curve.CurveParam.CenterPoint.Y, curve.CurveParam.Radius, line.LineParam.StartPoint.X, line.LineParam.StartPoint.Y, line.LineParam.EndPoint.X, line.LineParam.EndPoint.Y, ref firstX, ref firstY, ref secondX, ref secondY);
            if (num == 0)
            {
                LineTool lineSegmentFragmentFromCurve = GetLineSegmentFragmentFromCurve(curve, atStart: false);
                UnitPoint p = ShapeOffsetHelper.FindOffsetCenterPoint(lineSegmentFragmentFromCurve, line, offsetBy, useInternalJoin, endPoint, eArc3PDirection0);
                CurveParameter curveParameter = new(curve.CurveParam.EndPoint, p, line.LineParam.StartPoint)
                {
                    IsGenerated = true
                };
                CurveParameter shapeParam = curveParameter;
                if (!shapeParam.CenterPoint.IsNaN)
                {
                    IDrawObject item = ShapeFactory.CreateShape(CommonEnums.EShape.Curve, shapeParam);
                    list.Add(curve);
                    list.Add(item);
                    list.Add(line);
                }
                else
                {
                    IDrawObject shape = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(lineSegmentFragmentFromCurve.LineParam.EndPoint, line.LineParam.StartPoint));
                    list.Add(curve);
                    list.Add(shape);
                    list.Add(line);
                }
            }
            else
            {
                UnitPoint unitPoint = new(firstX, firstY);
                UnitPoint secondUnitPoint = new(secondX, secondY);
                if (num == 2)
                {
                    unitPoint = SelectLineAndArcIntersectionPointExtended(line, curve, unitPoint, secondUnitPoint, preferFirst: false);
                }
                bool flag = LineHelper.IsPointInLine(line.LineParam.StartPoint, line.LineParam.EndPoint, unitPoint, CommonConstants.PointTolerance);
                bool isPointOnCurve;
                if ((isPointOnCurve = ArcHelper.IsPointOnCurve(curve.CurveParam, unitPoint, CommonConstants.LineIntersectionTolerance)) && flag)
                {
                    line.LineParam.StartPoint = unitPoint;
                    curve.CurveParam.EndPoint = unitPoint;
                    list.Add(curve);
                    list.Add(line);
                }
                else if (isPointOnCurve)
                {
                    IDrawObject drawObject = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(curve.CurveParam.EndPoint, line.LineParam.StartPoint));
                    list.Add(curve);
                    list.Add(drawObject);
                    list.Add(line);
                }
                else if (flag)
                {
                    IDrawObject otherShape = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(curve.CurveParam.EndPoint, line.LineParam.StartPoint));
                    list.Add(curve);
                    list.Add(otherShape);
                    list.Add(line);
                }
                else
                {
                    LineTool otherLineSegmentFragmentFromCurve = GetLineSegmentFragmentFromCurve(curve, atStart: false);
                    UnitPoint otherUnitPoint = ShapeOffsetHelper.FindOffsetCenterPoint(otherLineSegmentFragmentFromCurve, line, offsetBy, useInternalJoin, endPoint, eArc3PDirection0);
                    CurveParameter otherCurveParameter = new(curve.CurveParam.EndPoint, otherUnitPoint, line.LineParam.StartPoint)
                    {
                        IsGenerated = true
                    };
                    CurveParameter otherShapeParam = otherCurveParameter;
                    if (!otherShapeParam.CenterPoint.IsNaN && otherShapeParam.ArcCenter.EqualsInPrecision(otherUnitPoint, CommonConstants.ArrangeTolerance))
                    {
                        IDrawObject thirdShape = ShapeFactory.CreateShape(CommonEnums.EShape.Curve, otherShapeParam);
                        list.Add(curve);
                        list.Add(thirdShape);
                        list.Add(line);
                    }
                    else
                    {
                        IDrawObject fourthShape = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(curve.CurveParam.EndPoint, line.LineParam.StartPoint));
                        list.Add(curve);
                        list.Add(fourthShape);
                        list.Add(line);
                    }
                }
            }
            return list;
        }

        public static List<IDrawObject> MeetCurveCurve(CurveTool firstCurve, CurveTool secondCurve, double offsetBy, bool useInternalJoin, UnitPoint endPoint, CommonEnums.EArc3PDirection eArc3PDirection0)
        {
            List<IDrawObject> list = [];
            ArgumentNullException.ThrowIfNull(firstCurve);
            ArgumentNullException.ThrowIfNull(secondCurve);
            if (firstCurve.CurveParam.EndPoint.IsConnected(secondCurve.CurveParam.StartPoint, CommonConstants.MeetTolerance))
            {
                firstCurve.CurveParam.EndPoint = secondCurve.CurveParam.StartPoint;
                list.Add(firstCurve);
                list.Add(secondCurve);
                return list;
            }
            double hitX = 0.0;
            double hitY = 0.0;
            double secondX = 0.0;
            double secondY = 0.0;
            if (CircleHelper.CircleCirlceIntersection(firstCurve.CurveParam.CenterPoint.X, firstCurve.CurveParam.CenterPoint.Y, firstCurve.CurveParam.Radius, secondCurve.CurveParam.CenterPoint.X, secondCurve.CurveParam.CenterPoint.Y, secondCurve.CurveParam.Radius, ref hitX, ref hitY, ref secondX, ref secondY) == 0)
            {
                LineTool lineSegmentFragmentFromCurve = GetLineSegmentFragmentFromCurve(firstCurve, atStart: false);
                LineTool otherLineSegmentFragmentFromCurve = GetLineSegmentFragmentFromCurve(secondCurve, atStart: true);
                UnitPoint p = ShapeOffsetHelper.FindOffsetCenterPoint(lineSegmentFragmentFromCurve, otherLineSegmentFragmentFromCurve, offsetBy, useInternalJoin, endPoint, eArc3PDirection0);
                CurveParameter curveParameter = new(firstCurve.CurveParam.EndPoint, p, secondCurve.CurveParam.StartPoint)
                {
                    IsGenerated = true
                };
                CurveParameter shapeParam = curveParameter;
                if (!shapeParam.CenterPoint.IsNaN)
                {
                    IDrawObject item = ShapeFactory.CreateShape(CommonEnums.EShape.Curve, shapeParam);
                    list.Add(firstCurve);
                    list.Add(item);
                    list.Add(secondCurve);
                }
                else
                {
                    IDrawObject shape = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(lineSegmentFragmentFromCurve.LineParam.EndPoint, otherLineSegmentFragmentFromCurve.LineParam.StartPoint));
                    list.Add(firstCurve);
                    list.Add(shape);
                    list.Add(secondCurve);
                }
            }
            else
            {
                UnitPoint unitPoint = new(hitX, hitY);
                UnitPoint secondUnitPoint = new(secondX, secondY);
                unitPoint = SelectArcAndArcIntersectionPoint(firstCurve, secondCurve, unitPoint, secondUnitPoint);
                if (firstCurve.CurveParam.EndPoint.IsConnected(unitPoint, CommonConstants.MeetTolerance))
                {
                    firstCurve.CurveParam.EndPoint = unitPoint;
                }
                if (secondCurve.CurveParam.StartPoint.IsConnected(unitPoint, CommonConstants.MeetTolerance))
                {
                    secondCurve.CurveParam.StartPoint = unitPoint;
                }
                bool flag = ArcHelper.IsPointOnCurve(firstCurve.CurveParam, unitPoint, CommonConstants.PointTolerance);
                bool isPointOnCurve = ArcHelper.IsPointOnCurve(secondCurve.CurveParam, unitPoint, CommonConstants.PointTolerance);
                if (flag && isPointOnCurve)
                {
                    ArcHelper.ConnectCurvesToIntersectPoint(firstCurve.CurveParam, secondCurve.CurveParam, unitPoint);
                    list.Add(firstCurve);
                    list.Add(secondCurve);
                }
                else if (!flag && !isPointOnCurve)
                {
                    LineTool secondLineSegmentFragmentFromCurve = GetLineSegmentFragmentFromCurve(firstCurve, atStart: false);
                    LineTool thirdLineSegmentFragmentFromCurve = GetLineSegmentFragmentFromCurve(secondCurve, atStart: true);
                    UnitPoint p2 = ShapeOffsetHelper.FindOffsetCenterPoint(secondLineSegmentFragmentFromCurve, thirdLineSegmentFragmentFromCurve, offsetBy, useInternalJoin, endPoint, eArc3PDirection0);
                    CurveParameter otherCurveParameter = new(firstCurve.CurveParam.EndPoint, p2, secondCurve.CurveParam.StartPoint)
                    {
                        IsGenerated = true
                    };
                    CurveParameter otherShapeParam = otherCurveParameter;
                    if (!otherShapeParam.CenterPoint.IsNaN)
                    {
                        IDrawObject drawObject = ShapeFactory.CreateShape(CommonEnums.EShape.Curve, otherShapeParam);
                        list.Add(firstCurve);
                        list.Add(drawObject);
                        list.Add(secondCurve);
                    }
                    else
                    {
                        IDrawObject otherShape = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(secondLineSegmentFragmentFromCurve.LineParam.EndPoint, thirdLineSegmentFragmentFromCurve.LineParam.StartPoint));
                        list.Add(firstCurve);
                        list.Add(otherShape);
                        list.Add(secondCurve);
                    }
                }
                else
                {
                    IDrawObject thirdShape = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(firstCurve.CurveParam.EndPoint, secondCurve.CurveParam.StartPoint));
                    list.Add(firstCurve);
                    list.Add(thirdShape);
                    list.Add(secondCurve);
                }
            }
            return list;
        }

        public static UnitPoint SelectArcAndArcIntersectionPoint(CurveTool firstCurve, CurveTool secondCurve, UnitPoint firstUnitPoint, UnitPoint secondUnitPoint)
        {
            ArgumentNullException.ThrowIfNull(firstCurve);
            bool flag = ArcHelper.IsPointOnCurve(firstCurve.CurveParam, firstUnitPoint, CommonConstants.PointTolerance);
            ArgumentNullException.ThrowIfNull(secondCurve);
            bool isPointOnCurve = ArcHelper.IsPointOnCurve(secondCurve.CurveParam, firstUnitPoint, CommonConstants.PointTolerance);
            bool isFirstOnBoth = flag && isPointOnCurve;
            bool isSecondOnFirst = ArcHelper.IsPointOnCurve(firstCurve.CurveParam, secondUnitPoint, CommonConstants.PointTolerance);
            bool isSecondOnSecond = ArcHelper.IsPointOnCurve(secondCurve.CurveParam, secondUnitPoint, CommonConstants.PointTolerance);
            bool isSecondOnBoth = isSecondOnFirst && isSecondOnSecond;
            return isFirstOnBoth && isSecondOnBoth
                ? (PointHelper.Distance(firstCurve.CurveParam.EndPoint, firstUnitPoint) < PointHelper.Distance(firstCurve.CurveParam.EndPoint, secondUnitPoint)) ? firstUnitPoint : secondUnitPoint
                : isFirstOnBoth ? firstUnitPoint : isSecondOnBoth ? secondUnitPoint : !flag && !isPointOnCurve ? !isSecondOnFirst && !isSecondOnSecond ? firstUnitPoint : secondUnitPoint : firstUnitPoint;
        }

        public static LineTool GetLineSegmentFragmentFromCurve(CurveTool curve, bool atStart)
        {
            ArgumentNullException.ThrowIfNull(curve);
            UnitPoint[] polylinePoints = curve.GetPolylinePoints(isAllPoints: true);
            List<UnitPoint> list = atStart ? [.. polylinePoints.Take(2)] : [.. polylinePoints.Skip(polylinePoints.Length - 3)];
            return (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(list[0], list.Last()));
        }

        public static UnitPoint SelectLineAndArcIntersectionPointExtended(LineTool line, CurveTool curve, UnitPoint firstUnitPoint, UnitPoint secondUnitPoint, bool preferFirst)
        {
            ArgumentNullException.ThrowIfNull(line);
            bool flag = LineHelper.IsPointInLine(line.LineParam.StartPoint, line.LineParam.EndPoint, firstUnitPoint, 0.0);
            bool isFirstOnCurve;
            ArgumentNullException.ThrowIfNull(curve);
            bool isFirstValid = (isFirstOnCurve = ArcHelper.IsPointOnCurve(curve.CurveParam, firstUnitPoint, CommonConstants.LineIntersectionTolerance)) && flag;
            bool isPointInLine = LineHelper.IsPointInLine(line.LineParam.StartPoint, line.LineParam.EndPoint, secondUnitPoint, 0.0);
            bool isSecondOnCurve;
            bool isSecondValid = (isSecondOnCurve = ArcHelper.IsPointOnCurve(curve.CurveParam, secondUnitPoint, CommonConstants.LineIntersectionTolerance)) && isPointInLine;
            if (isFirstValid && isSecondValid)
            {
                UnitPoint result = (!preferFirst) ? ((PointHelper.Distance(line.LineParam.StartPoint, firstUnitPoint) > PointHelper.Distance(line.LineParam.StartPoint, secondUnitPoint)) ? secondUnitPoint : firstUnitPoint) : ((PointHelper.Distance(line.LineParam.EndPoint, firstUnitPoint) > PointHelper.Distance(line.LineParam.EndPoint, secondUnitPoint)) ? secondUnitPoint : firstUnitPoint);
                return result;
            }
            if (!isFirstOnCurve && !isSecondOnCurve)
            {
                if (!flag && !isPointInLine)
                {
                    return preferFirst
                        ? (PointHelper.Distance(line.LineParam.EndPoint, firstUnitPoint) > PointHelper.Distance(line.LineParam.EndPoint, secondUnitPoint)) ? secondUnitPoint : firstUnitPoint
                        : (PointHelper.Distance(line.LineParam.StartPoint, firstUnitPoint) > PointHelper.Distance(line.LineParam.StartPoint, secondUnitPoint)) ? secondUnitPoint : firstUnitPoint;
                }
                UnitPoint nearestPoint = preferFirst
                    ? (PointHelper.Distance(line.LineParam.EndPoint, firstUnitPoint) > PointHelper.Distance(line.LineParam.EndPoint, secondUnitPoint)) ? secondUnitPoint : firstUnitPoint
                    : (PointHelper.Distance(line.LineParam.StartPoint, firstUnitPoint) > PointHelper.Distance(line.LineParam.StartPoint, secondUnitPoint)) ? secondUnitPoint : firstUnitPoint;
                return nearestPoint;
            }
            UnitPoint otherNearestPoint = preferFirst
                ? (PointHelper.Distance(line.LineParam.EndPoint, firstUnitPoint) > PointHelper.Distance(line.LineParam.EndPoint, secondUnitPoint)) ? secondUnitPoint : firstUnitPoint
                : (PointHelper.Distance(line.LineParam.StartPoint, firstUnitPoint) > PointHelper.Distance(line.LineParam.StartPoint, secondUnitPoint)) ? secondUnitPoint : firstUnitPoint;
            return otherNearestPoint;
        }

        private static void ResolveLoops(ref List<IDrawObject> drawObjects)
        {
            List<IDrawObject> list = [];
            ArgumentNullException.ThrowIfNull(drawObjects);
            foreach (IDrawObject item in drawObjects)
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
            drawObjects = list;
            bool flag = false;
            UnitPoint intersection = UnitPoint.Empty;
            UnitPoint unitPoint = UnitPoint.Empty;
            for (int i = 0; i < drawObjects.Count - 1; i++)
            {
                IDrawObject first = drawObjects[i];
                for (int j = i + 1; j < drawObjects.Count; j++)
                {
                    flag = false;
                    IDrawObject second = drawObjects[j];
                    HitUtil.ResolveIntersectionStatus resolveIntersectionStatus =
                        HitUtil.GetContourIntersection(first, second, ref intersection, ref unitPoint);
                    if (resolveIntersectionStatus != HitUtil.ResolveIntersectionStatus.NonIntersecting && MoveEndsToNearestPoints(drawObjects, intersection, unitPoint))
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
                            drawObjects.RemoveAt(i);
                            flag = true;
                            break;
                        case HitUtil.ResolveIntersectionStatus.Parallel:
                        case HitUtil.ResolveIntersectionStatus.Shape2InsideShape1:
                            drawObjects.RemoveAt(j);
                            flag = true;
                            break;
                        case HitUtil.ResolveIntersectionStatus.IsIntersecting:
                        case HitUtil.ResolveIntersectionStatus.Overlaps:
                            if (IsInnerPathShorter(drawObjects, i, j))
                            {
                                SetContourEndpoint(first, intersection, atStart: false);
                                SetContourEndpoint(second, intersection, atStart: true);
                                for (int k = i + 1; k < j; k++)
                                {
                                    drawObjects.RemoveAt(i + 1);
                                }
                            }
                            else
                            {
                                SetContourEndpoint(first, intersection, atStart: true);
                                SetContourEndpoint(second, intersection, atStart: false);
                                if (i == 0 && j == drawObjects.Count - 1)
                                {
                                    break;
                                }
                                KeepShapesBetween(drawObjects, i, j);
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

        private static UnitPoint GetNearerPoint(UnitPoint firstFirstUnitPoint, UnitPoint secondFirstUnitPoint, UnitPoint secondUnitPoint)
        {
            double num = PointHelper.Distance(firstFirstUnitPoint, secondFirstUnitPoint);
            double distance = PointHelper.Distance(firstFirstUnitPoint, secondUnitPoint);
            return !(num < distance) ? secondUnitPoint : secondFirstUnitPoint;
        }

        private static bool MoveEndsToNearestPoints(List<IDrawObject> drawObjects, UnitPoint firstUnitPoint, UnitPoint secondUnitPoint)
        {
            if (drawObjects.Count != 2)
            {
                return false;
            }
            if (firstUnitPoint.IsEmpty && secondUnitPoint.IsEmpty)
            {
                return true;
            }
            if (firstUnitPoint.EqualsInPrecision4(secondUnitPoint))
            {
                return false;
            }
            if (!firstUnitPoint.IsNaN && !secondUnitPoint.IsNaN)
            {
                IDrawObject drawObject = drawObjects[0];
                IDrawObject otherDrawObject = drawObjects[1];
                switch (drawObject)
                {
                    case CurveTool curve when curve.ObjectType == CommonEnums.EShape.Curve:
                        {
                            CurveTool curveTool = curve;
                            curveTool.CurveParam.StartPoint = GetNearerPoint(curveTool.CurveParam.StartPoint, firstUnitPoint, secondUnitPoint);
                            curveTool.CurveParam.EndPoint = GetNearerPoint(curveTool.CurveParam.EndPoint, firstUnitPoint, secondUnitPoint);
                            break;
                        }
                    case { ObjectType: CommonEnums.EShape.Line }:
                        {
                            if (drawObject is not LineTool lineTool)
                            {
                                return false;
                            }
                            lineTool.LineParam.StartPoint = GetNearerPoint(lineTool.LineParam.StartPoint, firstUnitPoint, secondUnitPoint);
                            lineTool.LineParam.EndPoint = GetNearerPoint(lineTool.LineParam.StartPoint, firstUnitPoint, secondUnitPoint);
                            break;
                        }
                    default:
                        break;
                }
                switch (otherDrawObject)
                {
                    case CurveTool secondCurve when secondCurve.ObjectType == CommonEnums.EShape.Curve:
                        {
                            CurveTool otherCurve = secondCurve;
                            otherCurve.CurveParam.StartPoint = GetNearerPoint(otherCurve.CurveParam.StartPoint, firstUnitPoint, secondUnitPoint);
                            otherCurve.CurveParam.EndPoint = GetNearerPoint(otherCurve.CurveParam.EndPoint, firstUnitPoint, secondUnitPoint);
                            break;
                        }
                    case { ObjectType: CommonEnums.EShape.Line }:
                        {
                            if (otherDrawObject is not LineTool line)
                            {
                                return false;
                            }
                            line.LineParam.StartPoint = GetNearerPoint(line.LineParam.StartPoint, firstUnitPoint, secondUnitPoint);
                            line.LineParam.EndPoint = GetNearerPoint(line.LineParam.EndPoint, firstUnitPoint, secondUnitPoint);
                            break;
                        }
                    default:
                        break;
                }
                return true;
            }
            return false;
        }

        internal static void KeepShapesBetween(List<IDrawObject> drawObjects, int firstIndex, int lastIndex)
        {
            int count = drawObjects.Count;
            for (int i = lastIndex + 1; i < count; i++)
            {
                drawObjects.RemoveAt(lastIndex + 1);
            }
            for (int j = 0; j < firstIndex; j++)
            {
                drawObjects.RemoveAt(0);
            }
        }

        internal static bool IsInnerPathShorter(List<IDrawObject> drawObjects, int firstIndex, int lastIndex)
        {
            if (firstIndex + 1 == lastIndex)
            {
                return true;
            }
            double num = 0.0;
            double innerLength = 0.0;
            for (int i = firstIndex + 1; i < lastIndex; i++)
            {
                IDrawObject drawObject = drawObjects[i];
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
            for (int j = lastIndex + 1; j < drawObjects.Count; j++)
            {
                IDrawObject drawObject = drawObjects[j];
                switch (drawObject)
                {
                    case CurveTool secondCurve when secondCurve.ObjectType == CommonEnums.EShape.Curve:
                        {
                            CurveTool otherCurve = secondCurve;
                            innerLength += Math.Abs(Math.PI * 2.0 * otherCurve.CurveParam.Radius * otherCurve.CurveParam.SweepAngle / 360.0);
                            break;
                        }
                    case { ObjectType: CommonEnums.EShape.Line }:
                        {
                            LineTool line = (LineTool)drawObject;
                            innerLength += PointHelper.Distance(line.LineParam.StartPoint, line.LineParam.EndPoint);
                            break;
                        }
                    default:
                        break;
                }
            }
            if (firstIndex > 0)
            {
                for (int k = 0; k < firstIndex; k++)
                {
                    IDrawObject drawObject = drawObjects[k];
                    switch (drawObject)
                    {
                        case CurveTool fourthCurve when fourthCurve.ObjectType == CommonEnums.EShape.Curve:
                            {
                                CurveTool thirdCurve = fourthCurve;
                                innerLength += Math.Abs(Math.PI * 2.0 * thirdCurve.CurveParam.Radius * thirdCurve.CurveParam.SweepAngle / 360.0);
                                break;
                            }
                        case { ObjectType: CommonEnums.EShape.Line }:
                            {
                                LineTool otherLine = (LineTool)drawObject;
                                innerLength += PointHelper.Distance(otherLine.LineParam.StartPoint, otherLine.LineParam.EndPoint);
                                break;
                            }
                        default:
                            break;
                    }
                }
            }
            return num.LessOrEqualsInPrecision4(innerLength);
        }

        public static CloseShapeTool? OffsetCloseShapeQuick(CloseShapeTool closeShape, OffsetShape offsetShape)
        {
            ArgumentNullException.ThrowIfNull(closeShape);
            ArgumentNullException.ThrowIfNull(offsetShape);
            if (closeShape.CloseShapeParam.DrawingObjects.Count == 1 && closeShape.CloseShapeParam.DrawingObjects[0].IsCloseShape && closeShape.CloseShapeParam.DrawingObjects[0].ObjectType != CommonEnums.EShape.Rectangle)
            {
                IDrawObject? drawObject = closeShape.CloseShapeParam.DrawingObjects[0].Offset(offsetShape.OffsetBy, offsetShape.OffsetInside, closeShape);
                if (drawObject == null)
                {
                    return null;
                }
                closeShape.CloseShapeParam.DrawingObjects[0] = drawObject;
                return closeShape;
            }
            List<IDrawObject>? list = OffsetContourResolvingLoops(offsetShape, closeShape);
            if (list.IsNullOrEmpty())
            {
                return null;
            }
            closeShape.CloseShapeParam.DrawingObjects = list;
            return closeShape;
        }

        public static void OffsetCloseShape(ref CloseShapeTool? closeShape, OffsetShape offsetShape)
        {
            ArgumentNullException.ThrowIfNull(closeShape);
            ArgumentNullException.ThrowIfNull(offsetShape);
            double offsetBy = offsetShape.OffsetBy;
            bool offsetInside = offsetShape.OffsetInside;
            if (closeShape.CloseShapeParam.DrawingObjects.Count == 1 && closeShape.CloseShapeParam.DrawingObjects[0].IsCloseShape && closeShape.CloseShapeParam.DrawingObjects[0].ObjectType != CommonEnums.EShape.Rectangle)
            {
                IDrawObject? drawObject = closeShape.CloseShapeParam.DrawingObjects[0].Offset(offsetBy, offsetInside, closeShape);
                if (drawObject == null)
                {
                    closeShape = null;
                }
                else
                {
                    closeShape.CloseShapeParam.DrawingObjects[0] = drawObject;
                }
            }
            else
            {
                List<IDrawObject>? list = Offset(offsetShape, closeShape);
                if (list == null)
                {
                    closeShape = null;
                }
                else
                {
                    closeShape.CloseShapeParam.DrawingObjects = list;
                }
            }
        }

        public static IReadOnlyList<int> GetIndicesRectangleLineCurveIntersectionOnly(RectangleF rectangle, IReadOnlyList<IDrawObject> drawObjects, bool stopAtFirst = false)
        {
            ArgumentNullException.ThrowIfNull(drawObjects);
            List<int> intersections = [];
            for (int index = 0; index < drawObjects.Count; index++)
            {
                bool intersects = drawObjects[index].ShapeParam switch
                {
                    LineParameter line => RectangleLineIntersectionOnly(rectangle, line),
                    CurveParameter curve => RectangleCurveIntersectionOnly(rectangle, curve),
                    _ => false
                };
                if (!intersects)
                {
                    continue;
                }

                intersections.Add(index);
                if (stopAtFirst)
                {
                    break;
                }
            }
            return intersections;
        }

        private static bool RectangleCurveIntersectionOnly(RectangleF rectanglePara, CurveParameter curve)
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

        public static bool RectangleLineIntersectionOnly(RectangleF rectangle, LineParameter line)
        {
            ArgumentNullException.ThrowIfNull(line);
            return RectangleLineIntersectionOnly(rectangle.Left, rectangle.Top, rectangle.Right, rectangle.Bottom, line.StartPoint.XWhole, line.StartPoint.YWhole, line.EndPoint.XWhole, line.EndPoint.YWhole);
        }

        public static bool RectangleLineIntersectionOnly(double left, double top, double right, double bottom, double firstXWhole, double firstYWhole, double secondXWhole, double secondYWhole)
        {
            double num = firstXWhole;
            double clippedX = secondXWhole;
            if (firstXWhole > secondXWhole)
            {
                num = secondXWhole;
                clippedX = firstXWhole;
            }
            if (clippedX > right)
            {
                clippedX = right;
            }
            if (num < left)
            {
                num = left;
            }
            if (num > clippedX)
            {
                return false;
            }
            double startY = firstYWhole;
            double endY = secondYWhole;
            double deltaX = secondXWhole - firstXWhole;
            if (Math.Abs(deltaX) > 1E-07)
            {
                double slope = (secondYWhole - firstYWhole) / deltaX;
                double intercept = firstYWhole - (slope * firstXWhole);
                startY = (slope * num) + intercept;
                endY = (slope * clippedX) + intercept;
            }
            if (startY > endY)
            {
                (startY, endY) = (endY, startY);
            }
            if (endY > bottom)
            {
                endY = bottom;
            }
            if (startY < top)
            {
                startY = top;
            }
            return startY.EqualsInPrecision4(endY);
        }

        private static List<IDrawObject>? OffsetContourResolvingLoops(OffsetShape offsetShape, CloseShapeTool closeShape)
        {
            List<IDrawObject> drawingObjects = closeShape.CloseShapeParam.DrawingObjects;
            bool flag = drawingObjects.Any(otherDrawObject => otherDrawObject.OperationMode.Mode == CommonEnums.EOperationMode.Loop);
            offsetShape.CanResolveLoop = true;
            if (flag)
            {
                return OffsetContourKeepingLoops(offsetShape, closeShape);
            }
            List<IDrawObject> otherDrawObjects = SplitIntoOpenSegments(drawingObjects);
            List<CloseShapeTool>? closeShapes = ContourChainBuilder.GetCloseShapes(otherDrawObjects);
            if (closeShapes.IsNullOrEmpty())
            {
                return null;
            }
            otherDrawObjects = closeShapes.First().CloseShapeParam.DrawingObjects;
            ArrangeShapesInStartEndFormat(ref otherDrawObjects);
            CommonEnums.EArc3PDirection eArc3PDirection = GetDirection(otherDrawObjects);
            if (offsetShape.OffsetInside)
            {
                if (eArc3PDirection == CommonEnums.EArc3PDirection.kCW)
                {
                    eArc3PDirection = CommonEnums.EArc3PDirection.kCCW;
                    ReverseShapes(ref otherDrawObjects);
                }
            }
            else if (eArc3PDirection == CommonEnums.EArc3PDirection.kCCW)
            {
                eArc3PDirection = CommonEnums.EArc3PDirection.kCW;
                ReverseShapes(ref otherDrawObjects);
            }
            otherDrawObjects = RotateToStartOutsideIntersections(otherDrawObjects);
            List<IDrawObject> list = [];
            foreach (IDrawObject item in otherDrawObjects)
            {
                list.Add(item.Clone());
            }
            closeShape = CloseShapeTool.CreateCloseShapeFromShapes(isSilent: false, list)
                ?? throw new InvalidOperationException("The offset contour must contain drawing objects.");
            for (int num = 0; num < otherDrawObjects.Count; num++)
            {
                switch (otherDrawObjects[num].ObjectType)
                {
                    case CommonEnums.EShape.Curve:
                        {
                            CurveParameter otherCurveParameter = otherDrawObjects[num].ShapeParam as CurveParameter
                                ?? throw new InvalidOperationException("A curve object must have a curve parameter.");
                            otherCurveParameter = OffsetHelper.OffsetCurve(otherCurveParameter, offsetShape.OffsetBy, offsetShape.OffsetInside, eArc3PDirection);
                            if (otherCurveParameter.Radius > 0.0)
                            {
                                otherDrawObjects[num].ShapeParam = otherCurveParameter;
                                break;
                            }
                            LineTool lineTool = (LineTool)(otherDrawObjects[num] = ArcHelper.GetTangentLineAtBisectorAngle((CurveTool)list[num]));
                            list[num] = lineTool.Clone();
                            num--;
                            break;
                        }
                    case CommonEnums.EShape.Line:
                        otherDrawObjects[num].ShapeParam = OffsetHelper.OffsetLine((LineParameter)otherDrawObjects[num].ShapeParam, offsetShape.OffsetBy, offsetShape.OffsetInside, closeShape);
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
            if (otherDrawObjects.Count < 2)
            {
                return null;
            }
            if (otherDrawObjects.Count == 2 && otherDrawObjects[0].ObjectType == CommonEnums.EShape.Line && otherDrawObjects[1].ObjectType == CommonEnums.EShape.Line)
            {
                return null;
            }
            List<IDrawObject>? drawObjects = ResolveOffsetCorners(eArc3PDirection, offsetShape, otherDrawObjects, list);
            if (drawObjects.IsNullOrEmpty())
            {
                return null;
            }
            ResolveLoops(ref drawObjects);
            for (int index = 0; index < drawObjects.Count; index++)
            {
                IDrawObject drawObject = drawObjects[index];
                if (drawObject.ObjectType == CommonEnums.EShape.Curve)
                {
                    CurveParameter curveParameter = drawObject.ShapeParam as CurveParameter
                        ?? throw new InvalidOperationException("A curve object must have a curve parameter.");
                    if (curveParameter.Direction == CommonEnums.EArc3PDirection.kCW)
                    {
                        curveParameter.ChangeParameterOrder();
                    }
                    drawObjects[index] = ShapeFactory.CreateShape(CommonEnums.EShape.Arc, new ArcParameter(curveParameter.CenterPoint, curveParameter.Radius, curveParameter.StartAngle, curveParameter.EndAngle)
                    {
                        IsGenerated = curveParameter.IsGenerated,
                        IsLastCut = curveParameter.IsLastCut,
                        CutEdgeNotCutEdgeInfo = curveParameter.CutEdgeNotCutEdgeInfo.Clone()
                    });
                }
            }
            return drawObjects;
        }

        private static List<IDrawObject> SplitIntoOpenSegments(List<IDrawObject> drawObjects)
        {
            List<IDrawObject> list = [];
            for (int i = 0; i < drawObjects.Count; i++)
            {
                IDrawObject drawObject = drawObjects[i];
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
                            UnitPoint otherUnitPoint = polylinePoints[^1];
                            if (unitPoint == otherUnitPoint)
                            {
                                List<UnitPoint> unitPoints = [.. polylinePoints.Take(polylinePoints.Length - 1).Distinct()];
                                unitPoints.Add(unitPoint);
                                polylinePoints = [.. unitPoints];
                            }
                            else
                            {
                                polylinePoints = [.. polylinePoints.Distinct()];
                            }
                            polylinePoints = [.. DouglasPeucker.DouglasPeuckerReduction([.. polylinePoints], 0.001)];
                            list.AddRange(PolyLineTool.GetLines(polylinePoints));
                            break;
                        }
                    case CommonEnums.EShape.Arc:
                        {
                            ArcParameter arcParameter = drawObject.ShapeParam as ArcParameter
                                ?? throw new InvalidOperationException("An arc object must have an arc parameter.");
                            if (!(ArcHelper.GetArcLenght(arcParameter) < 0.01))
                            {
                                IDrawObject shape = ShapeFactory.CreateShape(CommonEnums.EShape.Curve, new CurveParameter(arcParameter.CenterPoint, arcParameter.Radius, arcParameter.StartPoint, arcParameter.EndPoint, arcParameter.Direction));
                                shape.OperationMode = new OperationInfo(drawObject.OperationMode.Mode);
                                list.Add(shape);
                            }
                            break;
                        }
                    case CommonEnums.EShape.Rectangle:
                    case CommonEnums.EShape.Ellipse:
                    case CommonEnums.EShape.PolyLine:
                        {
                            UnitPoint[] polylinePoints = drawObject.GetPolylinePoints(isAllPoints: true);
                            UnitPoint unitPoint = polylinePoints[0];
                            UnitPoint thirdUnitPoint = polylinePoints[^1];
                            if (unitPoint == thirdUnitPoint)
                            {
                                List<UnitPoint> otherUnitPoints = [.. polylinePoints.Take(polylinePoints.Length - 1).Distinct()];
                                otherUnitPoints.Add(unitPoint);
                                polylinePoints = [.. otherUnitPoints];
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

        private static List<IDrawObject> RotateToStartOutsideIntersections(List<IDrawObject> drawObjects)
        {
            RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(drawObjects);
            IReadOnlyList<int> indicesRectangleLineCurveIntersectionOnly = GetIndicesRectangleLineCurveIntersectionOnly(boundingRectangle, drawObjects, stopAtFirst: true);
            if (indicesRectangleLineCurveIntersectionOnly.IsNullOrEmpty())
            {
                return drawObjects;
            }
            int num = indicesRectangleLineCurveIntersectionOnly[0];
            if (num == 0)
            {
                return drawObjects;
            }
            List<IDrawObject> list = [];
            for (int i = 0; i < num; i++)
            {
                list.Add(drawObjects[0]);
                drawObjects.RemoveAt(0);
            }
            drawObjects.AddRange(list);
            return drawObjects;
        }

        private static List<IDrawObject>? ResolveOffsetCorners(CommonEnums.EArc3PDirection eArc3PDirection, OffsetShape offsetShape, List<IDrawObject> firstDrawObjects, List<IDrawObject> secondDrawObjects)
        {
            IDrawObject? drawObject = null;
            List<IDrawObject> list = [];
            List<IDrawObject>? drawObjects = null;
            int num = 0;
            while (true)
            {
                if (num < firstDrawObjects.Count)
                {
                    int followingIndex = (num + 1) % firstDrawObjects.Count;
                    IDrawObject otherDrawObject = firstDrawObjects[num];
                    IDrawObject thirdDrawObject = firstDrawObjects[followingIndex];
                    if (otherDrawObject.ObjectType == CommonEnums.EShape.Line && thirdDrawObject.ObjectType == CommonEnums.EShape.Line)
                    {
                        LineTool secondShape = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, otherDrawObject.ShapeParam);
                        LineTool shape = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, thirdDrawObject.ShapeParam);
                        LineParameter lineParameter = (LineParameter)secondDrawObjects[num].ShapeParam;
                        drawObjects = MeetLines(secondShape, shape, offsetShape.OffsetBy, offsetShape.OffsetInside, lineParameter.EndPoint, eArc3PDirection);
                    }
                    else if (otherDrawObject.ObjectType == CommonEnums.EShape.Line && thirdDrawObject.ObjectType == CommonEnums.EShape.Curve)
                    {
                        LineTool line = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, otherDrawObject.ShapeParam);
                        CurveTool fifthShape = (CurveTool)ShapeFactory.CreateShape(CommonEnums.EShape.Curve, thirdDrawObject.ShapeParam);
                        LineParameter otherLineParameter = (LineParameter)secondDrawObjects[num].ShapeParam;
                        drawObjects = MeetLineCurve(line, fifthShape, offsetShape.OffsetBy, offsetShape.OffsetInside, otherLineParameter.EndPoint, eArc3PDirection);
                    }
                    else if (otherDrawObject.ObjectType == CommonEnums.EShape.Curve && thirdDrawObject.ObjectType == CommonEnums.EShape.Line)
                    {
                        CurveTool curve = (CurveTool)ShapeFactory.CreateShape(CommonEnums.EShape.Curve, otherDrawObject.ShapeParam);
                        LineTool otherShape = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, thirdDrawObject.ShapeParam);
                        CurveParameter curveParameter = (CurveParameter)secondDrawObjects[num].ShapeParam;
                        drawObjects = MeetCurveLine(drawObject as CurveTool ?? curve, otherShape, offsetShape.OffsetBy, offsetShape.OffsetInside, curveParameter.EndPoint, eArc3PDirection);
                    }
                    else if (otherDrawObject.ObjectType == CommonEnums.EShape.Curve && thirdDrawObject.ObjectType == CommonEnums.EShape.Curve)
                    {
                        CurveTool thirdShape = (CurveTool)ShapeFactory.CreateShape(CommonEnums.EShape.Curve, otherDrawObject.ShapeParam);
                        CurveTool fourthShape = (CurveTool)ShapeFactory.CreateShape(CommonEnums.EShape.Curve, thirdDrawObject.ShapeParam);
                        CurveParameter otherCurveParameter = (CurveParameter)secondDrawObjects[num].ShapeParam;
                        drawObjects = MeetCurveCurve(thirdShape, fourthShape, offsetShape.OffsetBy, offsetShape.OffsetInside, otherCurveParameter.EndPoint, eArc3PDirection);
                    }
                    else if (otherDrawObject.ObjectType == CommonEnums.EShape.Circle && thirdDrawObject.ObjectType == CommonEnums.EShape.Circle)
                    {
                        drawObjects ??= [];
                        drawObjects.Add(otherDrawObject);
                        drawObjects.Add(thirdDrawObject);
                    }
                    if (drawObjects.IsNullOrEmpty())
                    {
                        break;
                    }
                    if (num > 0)
                    {
                        IDrawObject previousDrawObject = drawObject
                            ?? throw new InvalidOperationException("The previous offset segment must exist.");
                        UnitPoint[] array = drawObjects[0].ShapeParam.Points;
                        if (otherDrawObject is { ObjectType: CommonEnums.EShape.Curve, ShapeParam: CurveParameter { Direction: CommonEnums.EArc3PDirection.kCW } })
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
                        drawObjects[0].ShapeParam.Points = array;
                    }
                    if (drawObjects.Count == 2)
                    {
                        list.Add(drawObjects[0]);
                    }
                    else if (drawObjects.Count > 2)
                    {
                        for (int i = 0; i < drawObjects.Count - 1; i++)
                        {
                            list.Add(drawObjects[i]);
                        }
                    }
                    drawObject = drawObjects.Last();
                    if (followingIndex == 0)
                    {
                        IDrawObject fourthDrawObject = list.First();
                        UnitPoint[] points = fourthDrawObject.ShapeParam.Points;
                        if (fourthDrawObject is { ObjectType: CommonEnums.EShape.Curve, ShapeParam: CurveParameter { Direction: CommonEnums.EArc3PDirection.kCW } })
                        {
                            points =
                            [
                                drawObject.ShapeParam.Points[2],
                                points[1],
                                points[0]
                            ];
                        }
                        else
                        {
                            ref UnitPoint otherReference = ref points[0];
                            otherReference = drawObject.ShapeParam.Points[0];
                        }
                        fourthDrawObject.ShapeParam.Points = points;
                    }
                    num++;
                    continue;
                }
                return list;
            }
            return null;
        }

        private static List<IDrawObject>? Offset(OffsetShape offsetShape, CloseShapeTool? closeShape)
        {
            if (closeShape == null)
            {
                return null;
            }
            List<IDrawObject> drawingObjects = closeShape.CloseShapeParam.DrawingObjects;
            if (drawingObjects.Any(secondDrawObject => secondDrawObject.OperationMode.Mode == CommonEnums.EOperationMode.Loop))
            {
                return OffsetContourKeepingLoops(offsetShape, closeShape);
            }
            if (drawingObjects.Any(fifthDrawObject => fifthDrawObject.OperationMode.Mode == CommonEnums.EOperationMode.Loop))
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
                                    CurveParameter secondCurveParameter = new(curveParameter.CenterPoint, curveParameter.Radius, curveParameter.EndAngle, curveParameter.StartAngle);
                                    drawObject = CurveTool.GetCurve(secondCurveParameter);
                                    break;
                                }
                            case CommonEnums.EShape.Line:
                                drawObject.ShapeParam.ChangeParameterOrder();
                                break;
                            case CommonEnums.EShape.Arc:
                                {
                                    ArcParameter arcParameter = drawObject.ShapeParam as ArcParameter
                                        ?? throw new InvalidOperationException("An arc object must have an arc parameter.");
                                    CurveParameter fifthCurveParameter = new(arcParameter.CenterPoint, arcParameter.Radius, arcParameter.EndAngle, arcParameter.StartAngle);
                                    drawObject = CurveTool.GetCurve(fifthCurveParameter);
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
                        int insertPosition = num - 1;
                        int firstPosition = insertPosition - list.Count + 1;
                        list.Reverse();
                        foreach (IDrawObject item in list)
                        {
                            drawingObjects[firstPosition] = item;
                            firstPosition++;
                        }
                        list.Clear();
                    }
                }
            }
            List<IDrawObject> drawObjects = [];
            for (int index = 0; index < drawingObjects.Count; index++)
            {
                IDrawObject otherDrawObject = drawingObjects[index];
                switch (otherDrawObject.ObjectType)
                {
                    case CommonEnums.EShape.Spline:
                        {
                            UnitPoint[] otherPolylinePoints = otherDrawObject.GetPolylinePoints(isAllPoints: true);
                            if (otherPolylinePoints[0] == otherPolylinePoints[^1])
                            {
                                List<UnitPoint> unitPoints = [.. otherPolylinePoints.Take(otherPolylinePoints.Length - 1).Distinct()];
                                unitPoints.Add(otherPolylinePoints[0]);
                                otherPolylinePoints = [.. unitPoints];
                            }
                            else
                            {
                                otherPolylinePoints = [.. otherPolylinePoints.Distinct()];
                            }
                            List<UnitPoint> otherUnitPoints = DouglasPeucker.DouglasPeuckerReduction([.. otherPolylinePoints], 0.001);
                            otherPolylinePoints = [.. otherUnitPoints];
                            drawObjects.AddRange(PolyLineTool.GetLines(otherPolylinePoints));
                            break;
                        }
                    case CommonEnums.EShape.Arc:
                        {
                            ArcTool arcTool = (ArcTool)otherDrawObject;
                            if (arcTool.ArcParam.SweepAngle < 0.001)
                            {
                                break;
                            }
                            otherDrawObject = ShapeFactory.CreateShape(CommonEnums.EShape.Curve, new CurveParameter(arcTool.ArcParam.CenterPoint, arcTool.ArcParam.Radius, arcTool.ArcParam.StartPoint, arcTool.ArcParam.EndPoint, arcTool.ArcParam.Direction));
                            drawObjects.Add(otherDrawObject);
                            break;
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
                        drawObjects.Add(otherDrawObject);
                        break;
                    case CommonEnums.EShape.Rectangle:
                    case CommonEnums.EShape.Ellipse:
                    case CommonEnums.EShape.PolyLine:
                        {
                            UnitPoint[] polylinePoints = otherDrawObject.GetPolylinePoints(isAllPoints: true);
                            if (polylinePoints[0] == polylinePoints[^1])
                            {
                                List<UnitPoint> thirdUnitPoints = [.. polylinePoints.Take(polylinePoints.Length - 1).Distinct()];
                                thirdUnitPoints.Add(polylinePoints[0]);
                                polylinePoints = [.. thirdUnitPoints];
                            }
                            else
                            {
                                polylinePoints = [.. polylinePoints.Distinct()];
                            }
                            drawObjects.AddRange(PolyLineTool.GetLines(polylinePoints));
                            break;
                        }
                }
            }
            List<CloseShapeTool> closedShapes = CloseShapeTool.GetClosedShapes(drawObjects);
            if (closedShapes.Count == 0)
            {
                return null;
            }
            CloseShapeTool closeShapeTool = closedShapes.First();
            drawObjects = closeShapeTool.CloseShapeParam.DrawingObjects;
            for (int objectIndex = 0; objectIndex < drawObjects.Count; objectIndex++)
            {
                IDrawObject thirdDrawObject = drawObjects[objectIndex];
                if (thirdDrawObject.ObjectType == CommonEnums.EShape.Arc)
                {
                    ArcTool otherArcTool = (ArcTool)thirdDrawObject;
                    if (!(otherArcTool.ArcParam.SweepAngle < 0.001))
                    {
                        thirdDrawObject = ShapeFactory.CreateShape(CommonEnums.EShape.Curve, new CurveParameter(otherArcTool.ArcParam.CenterPoint, otherArcTool.ArcParam.Radius, otherArcTool.ArcParam.StartPoint, otherArcTool.ArcParam.EndPoint, otherArcTool.ArcParam.Direction));
                        drawObjects[objectIndex] = thirdDrawObject;
                    }
                }
            }
            ArrangeShapesInStartEndFormat(ref drawObjects);
            CommonEnums.EArc3PDirection eArc3PDirection = GetDirection(drawObjects);
            if (offsetShape.OffsetInside)
            {
                if (eArc3PDirection == CommonEnums.EArc3PDirection.kCW)
                {
                    eArc3PDirection = CommonEnums.EArc3PDirection.kCCW;
                    ReverseShapes(ref drawObjects);
                }
            }
            else if (eArc3PDirection == CommonEnums.EArc3PDirection.kCCW)
            {
                eArc3PDirection = CommonEnums.EArc3PDirection.kCW;
                ReverseShapes(ref drawObjects);
            }
            RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(drawObjects);
            IReadOnlyList<int> indicesRectangleLineCurveIntersectionOnly = GetIndicesRectangleLineCurveIntersectionOnly(boundingRectangle, drawObjects, stopAtFirst: true);
            if (indicesRectangleLineCurveIntersectionOnly.Count > 0 && indicesRectangleLineCurveIntersectionOnly[0] != 0)
            {
                int firstHitIndex = indicesRectangleLineCurveIntersectionOnly[0];
                List<IDrawObject> otherDrawObjects = [];
                for (int leadingIndex = 0; leadingIndex < firstHitIndex; leadingIndex++)
                {
                    otherDrawObjects.Add(drawObjects[0].Clone());
                    drawObjects.RemoveAt(0);
                }
                drawObjects.AddRange(otherDrawObjects);
            }
            List<IDrawObject> thirdDrawObjects = [];
            for (int cloneIndex = 0; cloneIndex < drawObjects.Count; cloneIndex++)
            {
                thirdDrawObjects.Add(drawObjects[cloneIndex].Clone());
            }
            closeShape = CloseShapeTool.CreateCloseShapeFromShapes([.. drawObjects]);
            for (int sourceIndex = 0; sourceIndex < drawObjects.Count; sourceIndex++)
            {
                switch (drawObjects[sourceIndex].ObjectType)
                {
                    case CommonEnums.EShape.Curve:
                        {
                            CurveParameter shapeParam = (CurveParameter)drawObjects[sourceIndex].ShapeParam;
                            shapeParam = OffsetHelper.OffsetCurve(shapeParam, offsetShape.OffsetBy, offsetShape.OffsetInside, eArc3PDirection);
                            if (shapeParam.Radius > 0.0)
                            {
                                drawObjects[sourceIndex].ShapeParam = shapeParam;
                                break;
                            }
                            LineTool lineTool = (LineTool)(drawObjects[sourceIndex] = ArcHelper.GetTangentLineAtBisectorAngle((CurveTool)thirdDrawObjects[sourceIndex]));
                            thirdDrawObjects[sourceIndex] = lineTool.Clone();
                            sourceIndex--;
                            break;
                        }
                    case CommonEnums.EShape.Line:
                        if (closeShape == null)
                        {
                            return null;
                        }
                        drawObjects[sourceIndex].ShapeParam = OffsetHelper.OffsetLine((LineParameter)drawObjects[sourceIndex].ShapeParam, offsetShape.OffsetBy, offsetShape.OffsetInside, closeShape);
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
            if (drawObjects.Count < 2)
            {
                return null;
            }
            if (drawObjects.Count == 2)
            {
                IDrawObject fourthDrawObject = drawObjects[0];
                IDrawObject sixthDrawObject = drawObjects[1];
                if (fourthDrawObject.ObjectType == CommonEnums.EShape.Line && sixthDrawObject.ObjectType == CommonEnums.EShape.Line)
                {
                    return null;
                }
            }
            IDrawObject? seventhDrawObject = null;
            List<IDrawObject> secondDrawObjects = [];
            List<IDrawObject>? fourthDrawObjects = null;
            int edgeIndex = 0;
            while (true)
            {
                if (edgeIndex < drawObjects.Count)
                {
                    int adjacentIndex = (edgeIndex + 1) % drawObjects.Count;
                    IDrawObject eighthDrawObject = drawObjects[edgeIndex];
                    IDrawObject ninthDrawObject = drawObjects[adjacentIndex];
                    if (eighthDrawObject.ObjectType == CommonEnums.EShape.Line && ninthDrawObject.ObjectType == CommonEnums.EShape.Line)
                    {
                        LineTool secondShape = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, eighthDrawObject.ShapeParam);
                        LineTool shape = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, ninthDrawObject.ShapeParam);
                        LineParameter lineParameter = (LineParameter)thirdDrawObjects[edgeIndex].ShapeParam;
                        fourthDrawObjects = MeetLines(secondShape, shape, offsetShape.OffsetBy, offsetShape.OffsetInside, lineParameter.EndPoint, eArc3PDirection);
                    }
                    else if (eighthDrawObject.ObjectType == CommonEnums.EShape.Line && ninthDrawObject.ObjectType == CommonEnums.EShape.Curve)
                    {
                        LineTool line = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, eighthDrawObject.ShapeParam);
                        CurveTool fifthShape = (CurveTool)ShapeFactory.CreateShape(CommonEnums.EShape.Curve, ninthDrawObject.ShapeParam);
                        LineParameter otherLineParameter = (LineParameter)thirdDrawObjects[edgeIndex].ShapeParam;
                        fourthDrawObjects = MeetLineCurve(line, fifthShape, offsetShape.OffsetBy, offsetShape.OffsetInside, otherLineParameter.EndPoint, eArc3PDirection);
                    }
                    else if (eighthDrawObject.ObjectType == CommonEnums.EShape.Curve && ninthDrawObject.ObjectType == CommonEnums.EShape.Line)
                    {
                        CurveTool curve = (CurveTool)ShapeFactory.CreateShape(CommonEnums.EShape.Curve, eighthDrawObject.ShapeParam);
                        LineTool otherShape = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, ninthDrawObject.ShapeParam);
                        CurveParameter otherCurveParameter = (CurveParameter)thirdDrawObjects[edgeIndex].ShapeParam;
                        fourthDrawObjects = MeetCurveLine(seventhDrawObject as CurveTool ?? curve, otherShape, offsetShape.OffsetBy, offsetShape.OffsetInside, otherCurveParameter.EndPoint, eArc3PDirection);
                    }
                    else if (eighthDrawObject.ObjectType == CommonEnums.EShape.Curve && ninthDrawObject.ObjectType == CommonEnums.EShape.Curve)
                    {
                        CurveTool thirdShape = (CurveTool)ShapeFactory.CreateShape(CommonEnums.EShape.Curve, eighthDrawObject.ShapeParam);
                        CurveTool fourthShape = (CurveTool)ShapeFactory.CreateShape(CommonEnums.EShape.Curve, ninthDrawObject.ShapeParam);
                        CurveParameter thirdCurveParameter = (CurveParameter)thirdDrawObjects[edgeIndex].ShapeParam;
                        fourthDrawObjects = MeetCurveCurve(thirdShape, fourthShape, offsetShape.OffsetBy, offsetShape.OffsetInside, thirdCurveParameter.EndPoint, eArc3PDirection);
                    }
                    else if (eighthDrawObject.ObjectType == CommonEnums.EShape.Circle && ninthDrawObject.ObjectType == CommonEnums.EShape.Circle)
                    {
                        fourthDrawObjects ??= [];
                        fourthDrawObjects.Add(eighthDrawObject);
                        fourthDrawObjects.Add(ninthDrawObject);
                    }
                    if (fourthDrawObjects == null || fourthDrawObjects.Count <= 0)
                    {
                        break;
                    }
                    if (edgeIndex > 0)
                    {
                        IDrawObject previousDrawObject = seventhDrawObject
                            ?? throw new InvalidOperationException("The previous offset segment must exist.");
                        UnitPoint[] array = fourthDrawObjects[0].ShapeParam.Points;
                        if (eighthDrawObject.ObjectType == CommonEnums.EShape.Curve && ((CurveParameter)eighthDrawObject.ShapeParam).Direction == CommonEnums.EArc3PDirection.kCW)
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
                        fourthDrawObjects[0].ShapeParam.Points = array;
                    }
                    if (fourthDrawObjects.Count == 2)
                    {
                        secondDrawObjects.Add(fourthDrawObjects[0]);
                    }
                    else if (fourthDrawObjects.Count > 2)
                    {
                        for (int joinedIndex = 0; joinedIndex < fourthDrawObjects.Count - 1; joinedIndex++)
                        {
                            secondDrawObjects.Add(fourthDrawObjects[joinedIndex]);
                        }
                    }
                    seventhDrawObject = fourthDrawObjects.Last();
                    if (adjacentIndex == 0)
                    {
                        IDrawObject tenthDrawObject = secondDrawObjects.First();
                        UnitPoint[] points = tenthDrawObject.ShapeParam.Points;
                        if (tenthDrawObject.ObjectType == CommonEnums.EShape.Curve && ((CurveParameter)tenthDrawObject.ShapeParam).Direction == CommonEnums.EArc3PDirection.kCW)
                        {
                            points =
                            [
                                seventhDrawObject.ShapeParam.Points[2],
                                points[1],
                                points[0]
                            ];
                        }
                        else
                        {
                            ref UnitPoint otherReference = ref points[0];
                            otherReference = seventhDrawObject.ShapeParam.Points[0];
                        }
                        tenthDrawObject.ShapeParam.Points = points;
                    }
                    edgeIndex++;
                    continue;
                }
                if (offsetShape.CanResolveLoop)
                {
                    ResolveLoops(ref secondDrawObjects);
                }
                for (int resultIndex = 0; resultIndex < secondDrawObjects.Count; resultIndex++)
                {
                    IDrawObject eleventhDrawObject = secondDrawObjects[resultIndex];
                    if (eleventhDrawObject.ObjectType == CommonEnums.EShape.Curve)
                    {
                        CurveParameter fourthCurveParameter = (CurveParameter)eleventhDrawObject.ShapeParam;
                        if (fourthCurveParameter.Direction == CommonEnums.EArc3PDirection.kCW)
                        {
                            fourthCurveParameter.ChangeParameterOrder();
                        }
                        IDrawObject twelfthDrawObject = ShapeFactory.CreateShape(CommonEnums.EShape.Arc, new ArcParameter(fourthCurveParameter.CenterPoint, fourthCurveParameter.Radius, fourthCurveParameter.StartAngle, fourthCurveParameter.EndAngle)
                        {
                            IsGenerated = fourthCurveParameter.IsGenerated,
                            IsConvertedToNormal = fourthCurveParameter.IsConvertedToNormal,
                            IsLastCut = fourthCurveParameter.IsLastCut,
                            CutEdgeNotCutEdgeInfo = fourthCurveParameter.CutEdgeNotCutEdgeInfo.Clone()
                        });
                        twelfthDrawObject.OperationMode = new OperationInfo(eleventhDrawObject.OperationMode.Mode);
                        secondDrawObjects[resultIndex] = twelfthDrawObject;
                    }
                }
                return secondDrawObjects;
            }
            return null;
        }

        private static List<IDrawObject>? OffsetContourKeepingLoops(OffsetShape offsetShape, CloseShapeTool closeShape)
        {
            List<IDrawObject> drawObjects = closeShape.CloseShapeParam.DrawingObjects;
            List<List<IDrawObject>> list = [];
            if (drawObjects.Any(secondDrawObject => secondDrawObject.OperationMode.Mode == CommonEnums.EOperationMode.Loop))
            {
                List<IDrawObject> otherDrawObjects = [];
                for (int num = 0; num < drawObjects.Count; num++)
                {
                    if (drawObjects[num].OperationMode.Mode == CommonEnums.EOperationMode.Loop)
                    {
                        IDrawObject drawObject = drawObjects[num].Clone();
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
                                    CurveParameter secondCurveParameter = new(arcParameter.CenterPoint, arcParameter.Radius, arcParameter.EndAngle, arcParameter.StartAngle);
                                    drawObject = CurveTool.GetCurve(secondCurveParameter);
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
                        otherDrawObjects.Add(drawObject);
                        if (num != drawObjects.Count - 1)
                        {
                            continue;
                        }
                        int insertPosition = num;
                        int firstPosition = insertPosition - otherDrawObjects.Count + 1;
                        otherDrawObjects.Reverse();
                        foreach (IDrawObject item in otherDrawObjects)
                        {
                            drawObjects[firstPosition] = item;
                            firstPosition++;
                        }
                        if (otherDrawObjects.Count == 3)
                        {
                            otherDrawObjects.ForEach(fifthDrawObject =>
                            {
                                _ = drawObjects.Remove(fifthDrawObject);
                            });
                            list.Add([.. otherDrawObjects]);
                        }
                        else
                        {
                            List<IDrawObject> thirdDrawObjects = [.. otherDrawObjects.Skip(1).Take(3)];
                            thirdDrawObjects.ForEach(sixthDrawObject =>
                            {
                                _ = drawObjects.Remove(sixthDrawObject);
                            });
                            list.Add(thirdDrawObjects);
                        }
                        otherDrawObjects.Clear();
                    }
                    else
                    {
                        if (otherDrawObjects.Count <= 0)
                        {
                            continue;
                        }
                        int previousPosition = num - 1;
                        int previousStart = previousPosition - otherDrawObjects.Count + 1;
                        otherDrawObjects.Reverse();
                        foreach (IDrawObject otherDrawObject in otherDrawObjects)
                        {
                            drawObjects[previousStart] = otherDrawObject;
                            previousStart++;
                        }
                        if (otherDrawObjects.Count == 3)
                        {
                            otherDrawObjects.ForEach(seventhDrawObject =>
                            {
                                _ = drawObjects.Remove(seventhDrawObject);
                            });
                            num -= otherDrawObjects.Count + 1;
                            list.Add([.. otherDrawObjects]);
                        }
                        else
                        {
                            List<IDrawObject> fourthDrawObjects = [.. otherDrawObjects.Skip(1).Take(3)];
                            fourthDrawObjects.ForEach(eighthDrawObject =>
                            {
                                _ = drawObjects.Remove(eighthDrawObject);
                            });
                            num -= fourthDrawObjects.Count + 1;
                            list.Add(fourthDrawObjects);
                        }
                        otherDrawObjects.Clear();
                    }
                }
            }
            List<List<IDrawObject>> loopGroups = [];
            for (int index = 0; index < list.Count; index++)
            {
                List<IDrawObject> loopGroup = list[index];
                loopGroup.ForEach(ninthDrawObject =>
                {
                    ninthDrawObject.OperationMode.Mode = CommonEnums.EOperationMode.Cutting;
                });
                CloseShapeTool otherCloseShape = CloseShapeTool.CreateCloseShapeFromShapes(loopGroup)
                    ?? throw new InvalidOperationException("The offset contour must contain drawing objects.");
                List<IDrawObject>? offsetResult = Offset(offsetShape, otherCloseShape);
                if (offsetResult == null)
                {
                    continue;
                }
                List<IDrawObject> offsetEdges = offsetResult;
                for (int offsetIndex = 0; offsetIndex < offsetEdges.Count; offsetIndex++)
                {
                    IDrawObject thirdDrawObject = offsetEdges[offsetIndex];
                    if (thirdDrawObject.ObjectType == CommonEnums.EShape.Arc)
                    {
                        ArcTool arcTool = (ArcTool)thirdDrawObject;
                        thirdDrawObject = ShapeFactory.CreateShape(CommonEnums.EShape.Curve, new CurveParameter(arcTool.ArcParam.CenterPoint, arcTool.ArcParam.Radius, arcTool.ArcParam.StartPoint, arcTool.ArcParam.EndPoint, arcTool.ArcParam.Direction));
                    }
                    thirdDrawObject.OperationMode.Mode = CommonEnums.EOperationMode.Loop;
                    offsetEdges[offsetIndex] = thirdDrawObject;
                }
                loopGroups.Add(offsetEdges);
            }
            List<IDrawObject> polylineEdges = [];
            for (int sourceIndex = 0; sourceIndex < drawObjects.Count; sourceIndex++)
            {
                IDrawObject fourthDrawObject = drawObjects[sourceIndex];
                switch (fourthDrawObject.ObjectType)
                {
                    case CommonEnums.EShape.Spline:
                        {
                            UnitPoint[] otherPolylinePoints = fourthDrawObject.GetPolylinePoints(isAllPoints: true);
                            if (otherPolylinePoints[0] == otherPolylinePoints[^1])
                            {
                                List<UnitPoint> unitPoints = [.. otherPolylinePoints.Take(otherPolylinePoints.Length - 1).Distinct()];
                                unitPoints.Add(otherPolylinePoints[0]);
                                otherPolylinePoints = [.. unitPoints];
                            }
                            else
                            {
                                otherPolylinePoints = [.. otherPolylinePoints.Distinct()];
                            }
                            List<UnitPoint> otherUnitPoints = DouglasPeucker.DouglasPeuckerReduction([.. otherPolylinePoints], 0.001);
                            otherPolylinePoints = [.. otherUnitPoints];
                            polylineEdges.AddRange(PolyLineTool.GetLines(otherPolylinePoints));
                            break;
                        }
                    case CommonEnums.EShape.Arc:
                        {
                            ArcTool otherArcTool = (ArcTool)fourthDrawObject;
                            if (otherArcTool.ArcParam.SweepAngle < 0.001)
                            {
                                break;
                            }
                            fourthDrawObject = ShapeFactory.CreateShape(CommonEnums.EShape.Curve, new CurveParameter(otherArcTool.ArcParam.CenterPoint, otherArcTool.ArcParam.Radius, otherArcTool.ArcParam.StartPoint, otherArcTool.ArcParam.EndPoint, otherArcTool.ArcParam.Direction));
                            polylineEdges.Add(fourthDrawObject);
                            break;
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
                        polylineEdges.Add(fourthDrawObject);
                        break;
                    case CommonEnums.EShape.Rectangle:
                    case CommonEnums.EShape.PolyLine:
                        {
                            UnitPoint[] polylinePoints = fourthDrawObject.GetPolylinePoints(isAllPoints: true);
                            if (polylinePoints[0] == polylinePoints[^1])
                            {
                                List<UnitPoint> thirdUnitPoints = [.. polylinePoints.Take(polylinePoints.Length - 1).Distinct()];
                                thirdUnitPoints.Add(polylinePoints[0]);
                                polylinePoints = [.. thirdUnitPoints];
                            }
                            else
                            {
                                polylinePoints = [.. polylinePoints.Distinct()];
                            }
                            polylineEdges.AddRange(PolyLineTool.GetLines(polylinePoints));
                            break;
                        }
                }
            }
            List<CloseShapeTool> closedShapes = CloseShapeTool.GetClosedShapes(polylineEdges);
            if (closedShapes.Count == 0)
            {
                return null;
            }
            CloseShapeTool closeShapeTool = closedShapes.First();
            polylineEdges = closeShapeTool.CloseShapeParam.DrawingObjects;
            for (int edgeIndex = 0; edgeIndex < polylineEdges.Count; edgeIndex++)
            {
                IDrawObject tenthDrawObject = polylineEdges[edgeIndex];
                if (tenthDrawObject.ObjectType == CommonEnums.EShape.Arc)
                {
                    ArcTool secondArcTool = (ArcTool)tenthDrawObject;
                    if (!(secondArcTool.ArcParam.SweepAngle < 0.001))
                    {
                        tenthDrawObject = ShapeFactory.CreateShape(CommonEnums.EShape.Curve, new CurveParameter(secondArcTool.ArcParam.CenterPoint, secondArcTool.ArcParam.Radius, secondArcTool.ArcParam.StartPoint, secondArcTool.ArcParam.EndPoint, secondArcTool.ArcParam.Direction));
                        polylineEdges[edgeIndex] = tenthDrawObject;
                    }
                }
            }
            ArrangeShapesInStartEndFormat(ref polylineEdges);
            CommonEnums.EArc3PDirection eArc3PDirection = GetDirection(polylineEdges);
            if (offsetShape.OffsetInside)
            {
                if (eArc3PDirection == CommonEnums.EArc3PDirection.kCW)
                {
                    eArc3PDirection = CommonEnums.EArc3PDirection.kCCW;
                    ReverseShapes(ref polylineEdges);
                }
            }
            else if (eArc3PDirection == CommonEnums.EArc3PDirection.kCCW)
            {
                eArc3PDirection = CommonEnums.EArc3PDirection.kCW;
                ReverseShapes(ref polylineEdges);
            }
            RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(polylineEdges);
            IReadOnlyList<int> indicesRectangleLineCurveIntersectionOnly = GetIndicesRectangleLineCurveIntersectionOnly(boundingRectangle, polylineEdges, stopAtFirst: true);
            if (indicesRectangleLineCurveIntersectionOnly.Count > 0 && indicesRectangleLineCurveIntersectionOnly[0] != 0)
            {
                int firstHitIndex = indicesRectangleLineCurveIntersectionOnly[0];
                List<IDrawObject> headEdges = [];
                for (int leadingIndex = 0; leadingIndex < firstHitIndex; leadingIndex++)
                {
                    headEdges.Add(polylineEdges[0].Clone());
                    polylineEdges.RemoveAt(0);
                }
                polylineEdges.AddRange(headEdges);
            }
            List<IDrawObject> clonedEdges = [];
            for (int cloneIndex = 0; cloneIndex < polylineEdges.Count; cloneIndex++)
            {
                clonedEdges.Add(polylineEdges[cloneIndex].Clone());
            }
            closeShape = CloseShapeTool.CreateCloseShapeFromShapes([.. polylineEdges])
                ?? throw new InvalidOperationException("The offset contour must contain drawing objects.");
            for (int switchIndex = 0; switchIndex < polylineEdges.Count; switchIndex++)
            {
                switch (polylineEdges[switchIndex].ObjectType)
                {
                    case CommonEnums.EShape.Curve:
                        {
                            CurveParameter shapeParam = (CurveParameter)polylineEdges[switchIndex].ShapeParam;
                            shapeParam = OffsetHelper.OffsetCurve(shapeParam, offsetShape.OffsetBy, offsetShape.OffsetInside, eArc3PDirection);
                            if (shapeParam.Radius > 0.0)
                            {
                                polylineEdges[switchIndex].ShapeParam = shapeParam;
                                break;
                            }
                            CurveParameter curveParameter = clonedEdges[switchIndex].ShapeParam as CurveParameter
                                ?? throw new InvalidOperationException("A curve object must have a curve parameter.");
                            LineTool lineTool = (LineTool)(polylineEdges[switchIndex] = LineTool.GetLine(new LineParameter(curveParameter.StartPoint, curveParameter.EndPoint)));
                            clonedEdges[switchIndex] = lineTool.Clone();
                            switchIndex--;
                            break;
                        }
                    case CommonEnums.EShape.Line:
                        polylineEdges[switchIndex].ShapeParam = OffsetHelper.OffsetLine((LineParameter)polylineEdges[switchIndex].ShapeParam, offsetShape.OffsetBy, offsetShape.OffsetInside, closeShape);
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
            if (polylineEdges.Count < 2)
            {
                return null;
            }
            if (polylineEdges.Count == 2)
            {
                IDrawObject eleventhDrawObject = polylineEdges[0];
                IDrawObject twelfthDrawObject = polylineEdges[1];
                if (eleventhDrawObject.ObjectType == CommonEnums.EShape.Line && twelfthDrawObject.ObjectType == CommonEnums.EShape.Line)
                {
                    return null;
                }
            }
            IDrawObject? drawObject6 = null;
            List<IDrawObject> secondDrawObjects = [];
            List<IDrawObject>? joinedEdges = null;
            int pairIndex = 0;
            while (true)
            {
                if (pairIndex < polylineEdges.Count)
                {
                    int adjacentIndex = (pairIndex + 1) % polylineEdges.Count;
                    IDrawObject drawObject7 = polylineEdges[pairIndex];
                    IDrawObject drawObject8 = polylineEdges[adjacentIndex];
                    if (drawObject7.ObjectType == CommonEnums.EShape.Line && drawObject8.ObjectType == CommonEnums.EShape.Line)
                    {
                        LineTool secondShape = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, drawObject7.ShapeParam);
                        LineTool shape = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, drawObject8.ShapeParam);
                        LineParameter lineParameter = (LineParameter)clonedEdges[pairIndex].ShapeParam;
                        joinedEdges = MeetLines(secondShape, shape, offsetShape.OffsetBy, offsetShape.OffsetInside, lineParameter.EndPoint, eArc3PDirection);
                    }
                    else if (drawObject7.ObjectType == CommonEnums.EShape.Line && drawObject8.ObjectType == CommonEnums.EShape.Curve)
                    {
                        LineTool line = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, drawObject7.ShapeParam);
                        CurveTool fifthShape = (CurveTool)ShapeFactory.CreateShape(CommonEnums.EShape.Curve, drawObject8.ShapeParam);
                        LineParameter otherLineParameter = (LineParameter)clonedEdges[pairIndex].ShapeParam;
                        joinedEdges = MeetLineCurve(line, fifthShape, offsetShape.OffsetBy, offsetShape.OffsetInside, otherLineParameter.EndPoint, eArc3PDirection);
                    }
                    else if (drawObject7.ObjectType == CommonEnums.EShape.Curve && drawObject8.ObjectType == CommonEnums.EShape.Line)
                    {
                        CurveTool curve = (CurveTool)ShapeFactory.CreateShape(CommonEnums.EShape.Curve, drawObject7.ShapeParam);
                        LineTool otherShape = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, drawObject8.ShapeParam);
                        CurveParameter otherCurveParameter = (CurveParameter)clonedEdges[pairIndex].ShapeParam;
                        joinedEdges = MeetCurveLine(drawObject6 as CurveTool ?? curve, otherShape, offsetShape.OffsetBy, offsetShape.OffsetInside, otherCurveParameter.EndPoint, eArc3PDirection);
                    }
                    else if (drawObject7.ObjectType == CommonEnums.EShape.Curve && drawObject8.ObjectType == CommonEnums.EShape.Curve)
                    {
                        CurveTool thirdShape = (CurveTool)ShapeFactory.CreateShape(CommonEnums.EShape.Curve, drawObject7.ShapeParam);
                        CurveTool fourthShape = (CurveTool)ShapeFactory.CreateShape(CommonEnums.EShape.Curve, drawObject8.ShapeParam);
                        CurveParameter thirdCurveParameter = (CurveParameter)clonedEdges[pairIndex].ShapeParam;
                        joinedEdges = MeetCurveCurve(thirdShape, fourthShape, offsetShape.OffsetBy, offsetShape.OffsetInside, thirdCurveParameter.EndPoint, eArc3PDirection);
                    }
                    else if (drawObject7.ObjectType == CommonEnums.EShape.Circle && drawObject8.ObjectType == CommonEnums.EShape.Circle)
                    {
                        joinedEdges ??= [];
                        joinedEdges.Add(drawObject7);
                        joinedEdges.Add(drawObject8);
                    }
                    if (joinedEdges == null || joinedEdges.Count <= 0)
                    {
                        break;
                    }
                    if (pairIndex > 0)
                    {
                        IDrawObject previousDrawObject = drawObject6
                            ?? throw new InvalidOperationException("The previous offset segment must exist.");
                        UnitPoint[] array = joinedEdges[0].ShapeParam.Points;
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
                        joinedEdges[0].ShapeParam.Points = array;
                    }
                    if (joinedEdges.Count == 2)
                    {
                        secondDrawObjects.Add(joinedEdges[0]);
                    }
                    else if (joinedEdges.Count > 2)
                    {
                        for (int joinedIndex = 0; joinedIndex < joinedEdges.Count - 1; joinedIndex++)
                        {
                            secondDrawObjects.Add(joinedEdges[joinedIndex]);
                        }
                    }
                    drawObject6 = joinedEdges.Last();
                    if (adjacentIndex == 0)
                    {
                        IDrawObject drawObject9 = secondDrawObjects.First();
                        UnitPoint[] points = drawObject9.ShapeParam.Points;
                        if (drawObject9.ObjectType == CommonEnums.EShape.Curve && ((CurveParameter)drawObject9.ShapeParam).Direction == CommonEnums.EArc3PDirection.kCW)
                        {
                            points =
                            [
                                drawObject6.ShapeParam.Points[2],
                                points[1],
                                points[0]
                            ];
                        }
                        else
                        {
                            ref UnitPoint otherReference = ref points[0];
                            otherReference = drawObject6.ShapeParam.Points[0];
                        }
                        drawObject9.ShapeParam.Points = points;
                    }
                    pairIndex++;
                    continue;
                }
                ResolveLoops(ref secondDrawObjects);
                for (int resultIndex = 0; resultIndex < secondDrawObjects.Count; resultIndex++)
                {
                    IDrawObject drawObject10 = secondDrawObjects[resultIndex];
                    if (drawObject10.ObjectType == CommonEnums.EShape.Curve)
                    {
                        CurveParameter fourthCurveParameter = (CurveParameter)drawObject10.ShapeParam;
                        if (fourthCurveParameter.Direction == CommonEnums.EArc3PDirection.kCW)
                        {
                            fourthCurveParameter.ChangeParameterOrder();
                        }
                        secondDrawObjects[resultIndex] = ShapeFactory.CreateShape(CommonEnums.EShape.Arc, new ArcParameter(fourthCurveParameter.CenterPoint, fourthCurveParameter.Radius, fourthCurveParameter.StartAngle, fourthCurveParameter.EndAngle)
                        {
                            IsGenerated = fourthCurveParameter.IsGenerated,
                            IsConvertedToNormal = fourthCurveParameter.IsConvertedToNormal,
                            IsLastCut = fourthCurveParameter.IsLastCut,
                            CutEdgeNotCutEdgeInfo = fourthCurveParameter.CutEdgeNotCutEdgeInfo.Clone()
                        });
                    }
                }
                loopGroups.ForEach(collection =>
                {
                    secondDrawObjects.AddRange(collection);
                });
                return secondDrawObjects;
            }
            return null;
        }

        private static CloseShapeTool? OffsetContourAsCloseShape(OffsetShape offsetShape, CloseShapeTool closeShape)
        {
            List<IDrawObject> drawObjects = closeShape.CloseShapeParam.DrawingObjects;
            List<List<IDrawObject>> list = [];
            if (drawObjects.Any(secondDrawObject => secondDrawObject.OperationMode.Mode == CommonEnums.EOperationMode.Loop))
            {
                List<IDrawObject> otherDrawObjects = [];
                for (int num = 0; num < drawObjects.Count; num++)
                {
                    if (drawObjects[num].OperationMode.Mode == CommonEnums.EOperationMode.Loop)
                    {
                        IDrawObject drawObject = drawObjects[num].Clone();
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
                                    CurveParameter secondCurveParameter = new(arcParameter.CenterPoint, arcParameter.Radius, arcParameter.EndAngle, arcParameter.StartAngle);
                                    drawObject = CurveTool.GetCurve(secondCurveParameter);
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
                        otherDrawObjects.Add(drawObject);
                        if (num != drawObjects.Count - 1)
                        {
                            continue;
                        }
                        int insertPosition = num;
                        int firstPosition = insertPosition - otherDrawObjects.Count + 1;
                        otherDrawObjects.Reverse();
                        foreach (IDrawObject item in otherDrawObjects)
                        {
                            drawObjects[firstPosition] = item;
                            firstPosition++;
                        }
                        if (otherDrawObjects.Count == 3)
                        {
                            otherDrawObjects.ForEach(item =>
                            {
                                _ = drawObjects.Remove(item);
                            });
                            list.Add([.. otherDrawObjects]);
                        }
                        else
                        {
                            List<IDrawObject> thirdDrawObjects = [.. otherDrawObjects.Skip(1).Take(3)];
                            thirdDrawObjects.ForEach(item =>
                            {
                                _ = drawObjects.Remove(item);
                            });
                            list.Add(thirdDrawObjects);
                        }
                        otherDrawObjects.Clear();
                    }
                    else
                    {
                        if (otherDrawObjects.Count <= 0)
                        {
                            continue;
                        }
                        int previousPosition = num - 1;
                        int previousStart = previousPosition - otherDrawObjects.Count + 1;
                        otherDrawObjects.Reverse();
                        foreach (IDrawObject otherDrawObject in otherDrawObjects)
                        {
                            drawObjects[previousStart] = otherDrawObject;
                            previousStart++;
                        }
                        if (otherDrawObjects.Count == 3)
                        {
                            otherDrawObjects.ForEach(item =>
                            {
                                _ = drawObjects.Remove(item);
                            });
                            num -= otherDrawObjects.Count + 1;
                            list.Add([.. otherDrawObjects]);
                        }
                        else
                        {
                            List<IDrawObject> fourthDrawObjects = [.. otherDrawObjects.Skip(1).Take(3)];
                            fourthDrawObjects.ForEach(item =>
                            {
                                _ = drawObjects.Remove(item);
                            });
                            num -= fourthDrawObjects.Count + 1;
                            list.Add(fourthDrawObjects);
                        }
                        otherDrawObjects.Clear();
                    }
                }
            }
            List<List<IDrawObject>> loopGroups = [];
            for (int index = 0; index < list.Count; index++)
            {
                List<IDrawObject> loopGroup = list[index];
                loopGroup.ForEach(secondDrawObject =>
                {
                    secondDrawObject.OperationMode.Mode = CommonEnums.EOperationMode.Cutting;
                });
                CloseShapeTool otherCloseShape = CloseShapeTool.CreateCloseShapeFromShapes(loopGroup)
                    ?? throw new InvalidOperationException("The offset contour must contain drawing objects.");
                List<IDrawObject>? offsetResult = Offset(offsetShape, otherCloseShape);
                if (offsetResult == null)
                {
                    continue;
                }
                List<IDrawObject> offsetEdges = offsetResult;
                for (int offsetIndex = 0; offsetIndex < offsetEdges.Count; offsetIndex++)
                {
                    IDrawObject thirdDrawObject = offsetEdges[offsetIndex];
                    if (thirdDrawObject.ObjectType == CommonEnums.EShape.Arc)
                    {
                        ArcTool arcTool = (ArcTool)thirdDrawObject;
                        thirdDrawObject = ShapeFactory.CreateShape(CommonEnums.EShape.Curve, new CurveParameter(arcTool.ArcParam.CenterPoint, arcTool.ArcParam.Radius, arcTool.ArcParam.StartPoint, arcTool.ArcParam.EndPoint, arcTool.ArcParam.Direction));
                    }
                    thirdDrawObject.OperationMode.Mode = CommonEnums.EOperationMode.Loop;
                    offsetEdges[offsetIndex] = thirdDrawObject;
                }
                loopGroups.Add(offsetEdges);
            }
            List<IDrawObject> secondDrawObjects = [];
            for (int sourceIndex = 0; sourceIndex < drawObjects.Count; sourceIndex++)
            {
                IDrawObject fourthDrawObject = drawObjects[sourceIndex];
                switch (fourthDrawObject.ObjectType)
                {
                    case CommonEnums.EShape.Spline:
                        {
                            UnitPoint[] otherPolylinePoints = fourthDrawObject.GetPolylinePoints(isAllPoints: true);
                            if (otherPolylinePoints[0] == otherPolylinePoints[^1])
                            {
                                List<UnitPoint> unitPoints = [.. otherPolylinePoints.Take(otherPolylinePoints.Length - 1).Distinct()];
                                unitPoints.Add(otherPolylinePoints[0]);
                                otherPolylinePoints = [.. unitPoints];
                            }
                            else
                            {
                                otherPolylinePoints = [.. otherPolylinePoints.Distinct()];
                            }
                            List<UnitPoint> otherUnitPoints = DouglasPeucker.DouglasPeuckerReduction([.. otherPolylinePoints], 0.001);
                            otherPolylinePoints = [.. otherUnitPoints];
                            secondDrawObjects.AddRange(PolyLineTool.GetLines(otherPolylinePoints));
                            break;
                        }
                    case CommonEnums.EShape.Arc:
                        {
                            ArcTool otherArcTool = (ArcTool)fourthDrawObject;
                            if (otherArcTool.ArcParam.SweepAngle < 0.001)
                            {
                                break;
                            }
                            fourthDrawObject = ShapeFactory.CreateShape(CommonEnums.EShape.Curve, new CurveParameter(otherArcTool.ArcParam.CenterPoint, otherArcTool.ArcParam.Radius, otherArcTool.ArcParam.StartPoint, otherArcTool.ArcParam.EndPoint, otherArcTool.ArcParam.Direction));
                            secondDrawObjects.Add(fourthDrawObject);
                            break;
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
                        secondDrawObjects.Add(fourthDrawObject);
                        break;
                    case CommonEnums.EShape.Rectangle:
                    case CommonEnums.EShape.PolyLine:
                        {
                            UnitPoint[] polylinePoints = fourthDrawObject.GetPolylinePoints(isAllPoints: true);
                            if (polylinePoints[0] == polylinePoints[^1])
                            {
                                List<UnitPoint> thirdUnitPoints = [.. polylinePoints.Take(polylinePoints.Length - 1).Distinct()];
                                thirdUnitPoints.Add(polylinePoints[0]);
                                polylinePoints = [.. thirdUnitPoints];
                            }
                            else
                            {
                                polylinePoints = [.. polylinePoints.Distinct()];
                            }
                            secondDrawObjects.AddRange(PolyLineTool.GetLines(polylinePoints));
                            break;
                        }
                }
            }
            for (int edgeIndex = 0; edgeIndex < secondDrawObjects.Count; edgeIndex++)
            {
                IDrawObject fifthDrawObject = secondDrawObjects[edgeIndex];
                if (fifthDrawObject.ObjectType == CommonEnums.EShape.Arc)
                {
                    ArcTool secondArcTool = (ArcTool)fifthDrawObject;
                    if (!(secondArcTool.ArcParam.SweepAngle < 0.001))
                    {
                        fifthDrawObject = ShapeFactory.CreateShape(CommonEnums.EShape.Curve, new CurveParameter(secondArcTool.ArcParam.CenterPoint, secondArcTool.ArcParam.Radius, secondArcTool.ArcParam.StartPoint, secondArcTool.ArcParam.EndPoint, secondArcTool.ArcParam.Direction));
                        secondDrawObjects[edgeIndex] = fifthDrawObject;
                    }
                }
            }
            ArrangeShapesInStartEndFormat(ref secondDrawObjects);
            CommonEnums.EArc3PDirection eArc3PDirection = GetDirection(secondDrawObjects);
            if (offsetShape.OffsetInside)
            {
                if (eArc3PDirection == CommonEnums.EArc3PDirection.kCW)
                {
                    eArc3PDirection = CommonEnums.EArc3PDirection.kCCW;
                    ReverseShapes(ref secondDrawObjects);
                }
            }
            else if (eArc3PDirection == CommonEnums.EArc3PDirection.kCCW)
            {
                eArc3PDirection = CommonEnums.EArc3PDirection.kCW;
                ReverseShapes(ref secondDrawObjects);
            }
            RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(secondDrawObjects);
            IReadOnlyList<int> indicesRectangleLineCurveIntersectionOnly = GetIndicesRectangleLineCurveIntersectionOnly(boundingRectangle, secondDrawObjects, stopAtFirst: true);
            if (indicesRectangleLineCurveIntersectionOnly.Count > 0 && indicesRectangleLineCurveIntersectionOnly[0] != 0)
            {
                int firstHitIndex = indicesRectangleLineCurveIntersectionOnly[0];
                List<IDrawObject> headEdges = [];
                for (int leadingIndex = 0; leadingIndex < firstHitIndex; leadingIndex++)
                {
                    headEdges.Add(secondDrawObjects[0].Clone());
                    secondDrawObjects.RemoveAt(0);
                }
                secondDrawObjects.AddRange(headEdges);
            }
            List<IDrawObject> clonedEdges = [];
            for (int cloneIndex = 0; cloneIndex < secondDrawObjects.Count; cloneIndex++)
            {
                clonedEdges.Add(secondDrawObjects[cloneIndex].Clone());
            }
            for (int switchIndex = 0; switchIndex < secondDrawObjects.Count; switchIndex++)
            {
                switch (secondDrawObjects[switchIndex].ObjectType)
                {
                    case CommonEnums.EShape.Curve:
                        {
                            CurveParameter shapeParam = (CurveParameter)secondDrawObjects[switchIndex].ShapeParam;
                            shapeParam = OffsetHelper.OffsetCurve(shapeParam, offsetShape.OffsetBy, offsetShape.OffsetInside, eArc3PDirection);
                            if (shapeParam.Radius > 0.0)
                            {
                                secondDrawObjects[switchIndex].ShapeParam = shapeParam;
                                break;
                            }
                            CurveParameter curveParameter = clonedEdges[switchIndex].ShapeParam as CurveParameter
                                ?? throw new InvalidOperationException("A curve object must have a curve parameter.");
                            LineTool lineTool = (LineTool)(secondDrawObjects[switchIndex] = LineTool.GetLine(new LineParameter(curveParameter.StartPoint, curveParameter.EndPoint)));
                            clonedEdges[switchIndex] = lineTool.Clone();
                            switchIndex--;
                            break;
                        }
                    case CommonEnums.EShape.Line:
                        secondDrawObjects[switchIndex].ShapeParam = OffsetHelper.OffsetLine((LineParameter)secondDrawObjects[switchIndex].ShapeParam, offsetShape.OffsetBy, offsetShape.OffsetInside, closeShape);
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
            if (secondDrawObjects.Count < 2)
            {
                return null;
            }
            if (secondDrawObjects.Count == 2)
            {
                IDrawObject sixthDrawObject = secondDrawObjects[0];
                IDrawObject seventhDrawObject = secondDrawObjects[1];
                if (sixthDrawObject.ObjectType == CommonEnums.EShape.Line && seventhDrawObject.ObjectType == CommonEnums.EShape.Line)
                {
                    return null;
                }
            }
            IDrawObject? eighthDrawObject = null;
            List<IDrawObject> fifthDrawObjects = [];
            List<IDrawObject>? joinedEdges = null;
            int pairIndex = 0;
            CloseShapeTool closeShapeFromDrawObject;
            while (true)
            {
                if (pairIndex < secondDrawObjects.Count)
                {
                    int adjacentIndex = (pairIndex + 1) % secondDrawObjects.Count;
                    IDrawObject ninthDrawObject = secondDrawObjects[pairIndex];
                    IDrawObject tenthDrawObject = secondDrawObjects[adjacentIndex];
                    if (ninthDrawObject.ObjectType == CommonEnums.EShape.Line && tenthDrawObject.ObjectType == CommonEnums.EShape.Line)
                    {
                        LineTool secondShape = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, ninthDrawObject.ShapeParam);
                        LineTool shape = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, tenthDrawObject.ShapeParam);
                        LineParameter lineParameter = (LineParameter)clonedEdges[pairIndex].ShapeParam;
                        joinedEdges = MeetLines(secondShape, shape, offsetShape.OffsetBy, offsetShape.OffsetInside, lineParameter.EndPoint, eArc3PDirection);
                    }
                    else if (ninthDrawObject.ObjectType == CommonEnums.EShape.Line && tenthDrawObject.ObjectType == CommonEnums.EShape.Curve)
                    {
                        LineTool line = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, ninthDrawObject.ShapeParam);
                        CurveTool fifthShape = (CurveTool)ShapeFactory.CreateShape(CommonEnums.EShape.Curve, tenthDrawObject.ShapeParam);
                        LineParameter otherLineParameter = (LineParameter)clonedEdges[pairIndex].ShapeParam;
                        joinedEdges = MeetLineCurve(line, fifthShape, offsetShape.OffsetBy, offsetShape.OffsetInside, otherLineParameter.EndPoint, eArc3PDirection);
                    }
                    else if (ninthDrawObject.ObjectType == CommonEnums.EShape.Curve && tenthDrawObject.ObjectType == CommonEnums.EShape.Line)
                    {
                        CurveTool curve = (CurveTool)ShapeFactory.CreateShape(CommonEnums.EShape.Curve, ninthDrawObject.ShapeParam);
                        LineTool otherShape = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, tenthDrawObject.ShapeParam);
                        CurveParameter otherCurveParameter = (CurveParameter)clonedEdges[pairIndex].ShapeParam;
                        joinedEdges = MeetCurveLine(eighthDrawObject as CurveTool ?? curve, otherShape, offsetShape.OffsetBy, offsetShape.OffsetInside, otherCurveParameter.EndPoint, eArc3PDirection);
                    }
                    else if (ninthDrawObject.ObjectType == CommonEnums.EShape.Curve && tenthDrawObject.ObjectType == CommonEnums.EShape.Curve)
                    {
                        CurveTool thirdShape = (CurveTool)ShapeFactory.CreateShape(CommonEnums.EShape.Curve, ninthDrawObject.ShapeParam);
                        CurveTool fourthShape = (CurveTool)ShapeFactory.CreateShape(CommonEnums.EShape.Curve, tenthDrawObject.ShapeParam);
                        CurveParameter thirdCurveParameter = (CurveParameter)clonedEdges[pairIndex].ShapeParam;
                        joinedEdges = MeetCurveCurve(thirdShape, fourthShape, offsetShape.OffsetBy, offsetShape.OffsetInside, thirdCurveParameter.EndPoint, eArc3PDirection);
                    }
                    else if (ninthDrawObject.ObjectType == CommonEnums.EShape.Circle && tenthDrawObject.ObjectType == CommonEnums.EShape.Circle)
                    {
                        joinedEdges ??= [];
                        joinedEdges.Add(ninthDrawObject);
                        joinedEdges.Add(tenthDrawObject);
                    }
                    if (joinedEdges == null || joinedEdges.Count <= 0)
                    {
                        break;
                    }
                    if (pairIndex > 0)
                    {
                        IDrawObject previousDrawObject = eighthDrawObject
                            ?? throw new InvalidOperationException("The previous offset segment must exist.");
                        UnitPoint[] array = joinedEdges[0].ShapeParam.Points;
                        if (ninthDrawObject.ObjectType == CommonEnums.EShape.Curve && ((CurveParameter)ninthDrawObject.ShapeParam).Direction == CommonEnums.EArc3PDirection.kCW)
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
                        joinedEdges[0].ShapeParam.Points = array;
                    }
                    if (joinedEdges.Count == 2)
                    {
                        fifthDrawObjects.Add(joinedEdges[0]);
                    }
                    else if (joinedEdges.Count > 2)
                    {
                        for (int joinedIndex = 0; joinedIndex < joinedEdges.Count - 1; joinedIndex++)
                        {
                            fifthDrawObjects.Add(joinedEdges[joinedIndex]);
                        }
                    }
                    eighthDrawObject = joinedEdges.Last();
                    if (adjacentIndex == 0)
                    {
                        IDrawObject eleventhDrawObject = fifthDrawObjects.First();
                        UnitPoint[] points = eleventhDrawObject.ShapeParam.Points;
                        if (eleventhDrawObject.ObjectType == CommonEnums.EShape.Curve && ((CurveParameter)eleventhDrawObject.ShapeParam).Direction == CommonEnums.EArc3PDirection.kCW)
                        {
                            points =
                            [
                                eighthDrawObject.ShapeParam.Points[2],
                                points[1],
                                points[0]
                            ];
                        }
                        else
                        {
                            ref UnitPoint otherReference = ref points[0];
                            otherReference = eighthDrawObject.ShapeParam.Points[0];
                        }
                        eleventhDrawObject.ShapeParam.Points = points;
                    }
                    pairIndex++;
                    continue;
                }
                ResolveLoops(ref fifthDrawObjects);
                for (int resultIndex = 0; resultIndex < fifthDrawObjects.Count; resultIndex++)
                {
                    IDrawObject twelfthDrawObject = fifthDrawObjects[resultIndex];
                    if (twelfthDrawObject.ObjectType == CommonEnums.EShape.Curve)
                    {
                        CurveParameter fourthCurveParameter = (CurveParameter)twelfthDrawObject.ShapeParam;
                        if (fourthCurveParameter.Direction == CommonEnums.EArc3PDirection.kCW)
                        {
                            fourthCurveParameter.ChangeParameterOrder();
                        }
                        fifthDrawObjects[resultIndex] = ShapeFactory.CreateShape(CommonEnums.EShape.Arc, new ArcParameter(fourthCurveParameter.CenterPoint, fourthCurveParameter.Radius, fourthCurveParameter.StartAngle, fourthCurveParameter.EndAngle)
                        {
                            IsGenerated = fourthCurveParameter.IsGenerated,
                            IsConvertedToNormal = fourthCurveParameter.IsConvertedToNormal,
                            IsLastCut = fourthCurveParameter.IsLastCut,
                            CutEdgeNotCutEdgeInfo = fourthCurveParameter.CutEdgeNotCutEdgeInfo.Clone()
                        });
                    }
                }
                IDrawObject sixthShape = ShapeFactory.CreateShape(CommonEnums.EShape.Circle, new CircleParameter(new UnitPoint(0.0, 0.0), 1.0));
                closeShapeFromDrawObject = CloseShapeTool.CreateCloseShapeFromDrawObject(sixthShape);
                closeShapeFromDrawObject.CloseShapeParam.DrawingObjects.Clear();
                loopGroups.ForEach(closeShapeFromDrawObject.CloseShapeParam.DrawingObjects.AddRange);
                closeShapeFromDrawObject.CloseShapeParam.DrawingObjects.AddRange(fifthDrawObjects);
                return closeShapeFromDrawObject;
            }
            return null;
        }

        public static CloseShapeTool? OffsetCloseShapeForMovingPartOnly(double offsetBy, CloseShapeTool closeShape)
        {
            ArgumentNullException.ThrowIfNull(closeShape);
            OffsetShape offsetShape = new()
            {
                OffsetBy = offsetBy,
                OffsetInside = !closeShape.IsOuterShape,
                CanResolveLoop = false
            };
            OffsetShape otherOffsetShape = offsetShape;
            CloseShapeTool otherCloseShape = (CloseShapeTool)closeShape.Clone();
            return OffsetContourAsCloseShape(otherOffsetShape, otherCloseShape);
        }

        public static List<IDrawObject> ConvertShapesToLinesAndCurvesCAD(IReadOnlyList<IDrawObject> drawObjects)
        {
            List<IDrawObject> list = [];
            ArgumentNullException.ThrowIfNull(drawObjects);
            foreach (IDrawObject otherDrawObject in drawObjects)
            {
                switch (otherDrawObject.ObjectType)
                {
                    case CommonEnums.EShape.Curve:
                        {
                            IDrawObject item = otherDrawObject;
                            list.Add(item);
                            continue;
                        }
                    case CommonEnums.EShape.Line:
                        {
                            IDrawObject item = otherDrawObject;
                            list.Add(item);
                            continue;
                        }
                    case CommonEnums.EShape.Circle:
                        {
                            IDrawObject item = otherDrawObject;
                            list.Add(item);
                            continue;
                        }
                    case CommonEnums.EShape.Arc:
                        {
                            ArcTool arcTool = (ArcTool)otherDrawObject;
                            IDrawObject item = ArcHelper.ConvertArcToCurve(arcTool);
                            list.Add(item);
                            continue;
                        }
                    case CommonEnums.EShape.Rectangle:
                        {
                            UnitPoint[] polylinePoints = otherDrawObject.GetPolylinePoints(isAllPoints: true);
                            List<IDrawObject> lines = PolyLineTool.GetLines(polylinePoints, skipDuplicates: true);
                            lines.ForEach(drawObject =>
                            {
                                drawObject.ShapeParam.IsGenerated = otherDrawObject.ShapeParam.IsGenerated;
                                drawObject.ShapeParam.IsConvertedToNormal = otherDrawObject.ShapeParam.IsConvertedToNormal;
                                drawObject.ShapeParam.IsLastCut = otherDrawObject.ShapeParam.IsLastCut;
                                drawObject.OperationMode = otherDrawObject.OperationMode;
                                drawObject.ShapeParam.CutEdgeNotCutEdgeInfo = otherDrawObject.ShapeParam.CutEdgeNotCutEdgeInfo.Clone();
                            });
                            list.AddRange(lines);
                            continue;
                        }
                    case CommonEnums.EShape.Ellipse:
                        {
                            IDrawObject item = otherDrawObject;
                            list.Add(item);
                            continue;
                        }
                    case CommonEnums.EShape.PolyLine:
                        {
                            UnitPoint[] points = ((PolyLineTool)otherDrawObject).PolyLineParam.Points;
                            for (int i = 0; i < points.Length - 1; i++)
                            {
                                IDrawObject item = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(points[i], points[i + 1]));
                                item.OperationMode = otherDrawObject.OperationMode;
                                item.ShapeParam.IsGenerated = otherDrawObject.ShapeParam.IsGenerated;
                                item.ShapeParam.IsConvertedToNormal = otherDrawObject.ShapeParam.IsConvertedToNormal;
                                item.ShapeParam.IsLastCut = otherDrawObject.ShapeParam.IsLastCut;
                                item.ShapeParam.CutEdgeNotCutEdgeInfo = otherDrawObject.ShapeParam.CutEdgeNotCutEdgeInfo.Clone();
                                list.Add(item);
                            }
                            continue;
                        }
                    case CommonEnums.EShape.Polygon:
                        {
                            List<UnitPoint> unitPoints = [.. otherDrawObject.GetPolylinePoints(isAllPoints: true)];
                            unitPoints.Add(new UnitPoint(unitPoints[0]));
                            List<IDrawObject> otherLines = PolyLineTool.GetLines(unitPoints);
                            otherLines.ForEach(drawObject =>
                            {
                                drawObject.ShapeParam.IsGenerated = otherDrawObject.ShapeParam.IsGenerated;
                                drawObject.ShapeParam.IsConvertedToNormal = otherDrawObject.ShapeParam.IsConvertedToNormal;
                                drawObject.ShapeParam.IsLastCut = otherDrawObject.ShapeParam.IsLastCut;
                                drawObject.OperationMode = otherDrawObject.OperationMode;
                                drawObject.ShapeParam.CutEdgeNotCutEdgeInfo = otherDrawObject.ShapeParam.CutEdgeNotCutEdgeInfo.Clone();
                            });
                            list.AddRange(otherLines);
                            continue;
                        }
                    case CommonEnums.EShape.Arc3:
                        {
                            Arc3Tool arc3Tool = (Arc3Tool)otherDrawObject;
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
                UnitPoint[] otherPolylinePoints = otherDrawObject.GetPolylinePoints(isAllPoints: true);
                if (otherPolylinePoints.Length > 0)
                {
                    if (otherPolylinePoints[0] == otherPolylinePoints[^1])
                    {
                        List<UnitPoint> otherUnitPoints = [.. otherPolylinePoints.Take(otherPolylinePoints.Length - 1).Distinct()];
                        otherUnitPoints.Add(otherPolylinePoints[0]);
                        otherPolylinePoints = [.. otherUnitPoints];
                    }
                    else
                    {
                        otherPolylinePoints = [.. otherPolylinePoints.Distinct()];
                    }
                    List<IDrawObject> secondLines = PolyLineTool.GetLines(otherPolylinePoints);
                    secondLines.ForEach(drawObject =>
                    {
                        drawObject.ShapeParam.IsGenerated = otherDrawObject.ShapeParam.IsGenerated;
                        drawObject.ShapeParam.IsConvertedToNormal = otherDrawObject.ShapeParam.IsConvertedToNormal;
                        drawObject.ShapeParam.IsLastCut = otherDrawObject.ShapeParam.IsLastCut;
                        drawObject.OperationMode = otherDrawObject.OperationMode;
                        drawObject.ShapeParam.CutEdgeNotCutEdgeInfo = otherDrawObject.ShapeParam.CutEdgeNotCutEdgeInfo.Clone();
                    });
                    list.AddRange(secondLines);
                }
            }
            return list;
        }

        public static List<IDrawObject> ConvertShapesToLinesAndCurves(IReadOnlyList<IDrawObject> drawObjects)
        {
            return ConvertShapesToLineCurveCirclEllipseOnly(drawObjects);
        }

        public static List<IDrawObject> ConvertShapesToLineCurveCirclEllipseOnly(IReadOnlyList<IDrawObject> drawObjects, bool convertFullEllipses = true, bool keepArcIds = false)
        {
            List<IDrawObject> list = [];
            ArgumentNullException.ThrowIfNull(drawObjects);
            foreach (IDrawObject sourceDrawingObject in drawObjects)
            {
                switch (sourceDrawingObject.ObjectType)
                {
                    case CommonEnums.EShape.Arc3:
                        {
                            Arc3Parameter arcParameter = sourceDrawingObject.ShapeParam as Arc3Parameter
                                ?? throw new InvalidOperationException("An arc3 object must have an arc3 parameter.");
                            ArcTool arc = ArcTool.GetArc(arcParameter.GetArcParameter());
                            IDrawObject iDrawForCAM = keepArcIds ? ArcHelper.ConvertArcToCurve(arc, keepId: true) : ArcHelper.ConvertArcToCurve(arc);
                            list.Add(iDrawForCAM);
                            continue;
                        }
                    case CommonEnums.EShape.Arc:
                        {
                            ArcTool arcTool = (ArcTool)sourceDrawingObject;
                            IDrawObject iDrawForCAM = keepArcIds ? ArcHelper.ConvertArcToCurve(arcTool, keepId: true) : ArcHelper.ConvertArcToCurve(arcTool);
                            list.Add(iDrawForCAM);
                            continue;
                        }
                    case CommonEnums.EShape.Rectangle:
                        {
                            UnitPoint[] polylinePoints = sourceDrawingObject.GetPolylinePoints(isAllPoints: true);
                            List<IDrawObject> lines = PolyLineTool.GetLines(polylinePoints, skipDuplicates: true);
                            lines.ForEach(drawObject =>
                            {
                                drawObject.SetProperties(sourceDrawingObject);
                            });
                            list.AddRange(lines);
                            continue;
                        }
                    case CommonEnums.EShape.PolyLine:
                        {
                            UnitPoint[] points = ((PolyLineTool)sourceDrawingObject).PolyLineParam.Points;
                            for (int num = 0; num < points.Length - 1; num++)
                            {
                                IDrawObject iDrawForCAM = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(points[num], points[num + 1]));
                                iDrawForCAM.SetProperties(sourceDrawingObject);
                                list.Add(iDrawForCAM);
                            }
                            continue;
                        }
                    case CommonEnums.EShape.Polygon:
                        {
                            List<UnitPoint> unitPoints = [.. sourceDrawingObject.GetPolylinePoints(isAllPoints: true)];
                            unitPoints.Add(new UnitPoint(unitPoints[0]));
                            List<IDrawObject> otherLines = PolyLineTool.GetLines(unitPoints);
                            otherLines.ForEach(drawObject =>
                            {
                                drawObject.SetProperties(sourceDrawingObject);
                            });
                            list.AddRange(otherLines);
                            continue;
                        }
                    case CommonEnums.EShape.JoinTool:
                        {
                            JoinTool joinTool = sourceDrawingObject as JoinTool
                                ?? throw new InvalidOperationException("A join-tool object must have a join-tool implementation.");
                            List<IDrawObject> drawingObjects = joinTool.JointToolParameter.DrawingObjects;
                            list.AddRange(ConvertShapesToLineCurveCirclEllipseOnly(drawingObjects, convertFullEllipses, keepArcIds));
                            continue;
                        }
                    case CommonEnums.EShape.Point:
                        {
                            PointTool pointTool = sourceDrawingObject as PointTool
                                ?? throw new InvalidOperationException("A point object must have a point-tool implementation.");
                            IDrawObject iDrawForCAM = pointTool.GetIDrawForCAM();
                            list.Add(iDrawForCAM);
                            continue;
                        }
                    case CommonEnums.EShape.Line:
                    case CommonEnums.EShape.Circle:
                    case CommonEnums.EShape.Curve:
                        list.Add(sourceDrawingObject);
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
                if (sourceDrawingObject is EllipseTool ellipseTool)
                {
                    if (ellipseTool.EllipseParam.IsFullEllipse && !convertFullEllipses)
                    {
                        IDrawObject iDrawForCAM = sourceDrawingObject;
                        list.Add(iDrawForCAM);
                        continue;
                    }
                }
                UnitPoint[] otherPolylinePoints = sourceDrawingObject.GetPolylinePoints(isAllPoints: true);
                if (otherPolylinePoints.Length > 0)
                {
                    if (otherPolylinePoints[0] == otherPolylinePoints[^1])
                    {
                        List<UnitPoint> otherUnitPoints = [.. otherPolylinePoints.Take(otherPolylinePoints.Length - 1).Distinct()];
                        otherUnitPoints.Add(otherPolylinePoints[0]);
                        otherPolylinePoints = [.. otherUnitPoints];
                    }
                    else
                    {
                        otherPolylinePoints = [.. otherPolylinePoints.Distinct()];
                    }
                    List<IDrawObject> secondLines = PolyLineTool.GetLines(otherPolylinePoints);
                    secondLines.ForEach(drawObject =>
                    {
                        drawObject.SetProperties(sourceDrawingObject);
                    });
                    list.AddRange(secondLines);
                }
            }
            return list;
        }

        public static List<IDrawObject> ConvertShapesToLinesAndCurves(IReadOnlyList<IDrawObject> drawObjects, bool keepArcIds)
        {
            return !keepArcIds ? ConvertShapesToLinesAndCurves(drawObjects) : ConvertShapesToLineCurveCirclEllipseOnly(drawObjects, convertFullEllipses: true, keepArcIds);
        }

        public static CommonEnums.EArc3PDirection GetDirection(IReadOnlyList<IDrawObject>? drawObjects)
        {
            return drawObjects is not { Count: > 0 } ? CommonEnums.EArc3PDirection.kCCW : GetDirection(GetPolygonPoints(drawObjects));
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

        public static CommonEnums.EArc3PDirection GetDirection(List<IDrawObject> drawObjects, IReadOnlyList<CommonEnums.EOperationMode> eOperationModes)
        {
            List<IDrawObject> list = [];
            list = (eOperationModes == null || eOperationModes.Count <= 0) ? drawObjects : [.. drawObjects.Where(drawObject => eOperationModes.Any(eOperationMode => drawObject.OperationMode.Mode != eOperationMode))];
            UnitPoint[] points = [.. GetShapePoints(list)];
            CommonEnums.ERotationDirection direction = HitUtil.GetDirection(points);
            return direction != CommonEnums.ERotationDirection.CW ? CommonEnums.EArc3PDirection.kCCW : CommonEnums.EArc3PDirection.kCW;
        }

        public static CommonEnums.EArc3PDirection GetShapeDirection(List<IDrawObject> drawObjects, IReadOnlyList<CommonEnums.EOperationMode> eOperationModes)
        {
            List<IDrawObject> list = [];
            list = (eOperationModes == null || eOperationModes.Count <= 0) ? drawObjects : [.. drawObjects.Where(drawObject => eOperationModes.Any(eOperationMode => drawObject.OperationMode.Mode != eOperationMode))];
            UnitPoint[] points = [.. GetShapePointsForDirection(list)];
            CommonEnums.ERotationDirection direction = HitUtil.GetDirection(points);
            return direction != CommonEnums.ERotationDirection.CW ? CommonEnums.EArc3PDirection.kCCW : CommonEnums.EArc3PDirection.kCW;
        }

        public static IEnumerable<UnitPoint> GetShapePointsForDirection(IEnumerable<IDrawObject> drawObjects)
        {
            ArgumentNullException.ThrowIfNull(drawObjects);
            return JoinPolylinePoints(drawObjects.Select(shape => shape.GetPolyLinePointsForDirection()));
        }

        public static CommonEnums.EArc3PDirection GetDirection(IEnumerable<UnitPoint> items)
        {
            CommonEnums.ERotationDirection direction = HitUtil.GetDirection([.. items]);
            return direction != CommonEnums.ERotationDirection.CW ? CommonEnums.EArc3PDirection.kCCW : CommonEnums.EArc3PDirection.kCW;
        }

        public static IEnumerable<UnitPoint> GetShapePoints(IEnumerable<IDrawObject> drawObjects)
        {
            return GetShapePoints(drawObjects, isAllPoints: true);
        }

        public static IEnumerable<UnitPoint> GetShapePoints(IEnumerable<IDrawObject> drawObjects, bool isAllPoints = false)
        {
            ArgumentNullException.ThrowIfNull(drawObjects);
            return JoinPolylinePoints(drawObjects.Select(shape => shape.GetPolylinePoints(isAllPoints)));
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

        public static void ReverseShapes(ref List<IDrawObject> drawObjects)
        {
            ArgumentNullException.ThrowIfNull(drawObjects);
            drawObjects.Reverse();
            for (int i = 0; i < drawObjects.Count; i++)
            {
                drawObjects[i].ShapeParam.ChangeParameterOrder();
            }
        }

        public static double GetShapeAngle(IDrawObject drawObject)
        {
            double num = 0.0;
            ArgumentNullException.ThrowIfNull(drawObject);
            switch (drawObject.ObjectType)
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
                        LineParameter lineParameter = (LineParameter)drawObject.ShapeParam;
                        num = LineHelper.LineAngleR(lineParameter.StartPoint, lineParameter.EndPoint, 0.0);
                        return ConversionHelper.RadiansToDegrees(num);
                    }
                case CommonEnums.EShape.Circle:
                    return ConversionHelper.RadiansToDegrees(num);
                case CommonEnums.EShape.Arc:
                case CommonEnums.EShape.Curve:
                    {
                        CurveParameter curveParameter = (CurveParameter)drawObject.ShapeParam;
                        return curveParameter.EndAngle - 90.0;
                    }
            }
        }

        public static void ConnectShapes(ref List<IDrawObject> drawObjects)
        {
            ArrangeShapesInStartEndFormat(ref drawObjects);
        }

        public static List<IDrawObject> ConvertCurveToArc(List<IDrawObject> drawObjects)
        {
            ArgumentNullException.ThrowIfNull(drawObjects);
            for (int i = 0; i < drawObjects.Count; i++)
            {
                IDrawObject drawObject = drawObjects[i];
                if (drawObject.ObjectType == CommonEnums.EShape.Curve)
                {
                    drawObjects[i] = ArcHelper.ConvertCurveToArc((CurveTool)drawObject);
                }
            }
            return drawObjects;
        }

        public static void ConvertCurveToArc(List<IDrawObject> drawObjects, bool keepIds)
        {
            if (!keepIds)
            {
                _ = ConvertCurveToArc(drawObjects);
                return;
            }
            ArgumentNullException.ThrowIfNull(drawObjects);
            for (int i = 0; i < drawObjects.Count; i++)
            {
                IDrawObject drawObject = drawObjects[i];
                if (drawObject.ObjectType == CommonEnums.EShape.Curve)
                {
                    string id = drawObject.Id;
                    drawObjects[i] = ArcHelper.ConvertCurveToArc((CurveTool)drawObject);
                    drawObjects[i].Id = id;
                }
            }
        }

        public static List<IDrawObject> ConvertArcToCurve(List<IDrawObject> drawObjects)
        {
            ArgumentNullException.ThrowIfNull(drawObjects);
            for (int i = 0; i < drawObjects.Count; i++)
            {
                IDrawObject drawObject = drawObjects[i];
                if (drawObject.ObjectType == CommonEnums.EShape.Arc)
                {
                    drawObjects[i] = ArcHelper.ConvertArcToCurve((ArcTool)drawObject);
                }
            }
            return drawObjects;
        }

        public static void ConvertArcToCurve(List<IDrawObject> drawObjects, bool keepIds)
        {
            if (!keepIds)
            {
                _ = ConvertArcToCurve(drawObjects);
                return;
            }
            ArgumentNullException.ThrowIfNull(drawObjects);
            for (int i = 0; i < drawObjects.Count; i++)
            {
                IDrawObject drawObject = drawObjects[i];
                if (drawObject.ObjectType == CommonEnums.EShape.Arc)
                {
                    string id = drawObject.Id;
                    drawObjects[i] = ArcHelper.ConvertArcToCurve((ArcTool)drawObject);
                    drawObjects[i].Id = id;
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

        public static string ConvertColotToHexString(System.Drawing.Color color)
        {
            return "#" + color.A.ToString("X2", CultureInfo.CurrentCulture) + color.R.ToString("X2", CultureInfo.CurrentCulture) + color.G.ToString("X2", CultureInfo.CurrentCulture) + color.B.ToString("X2", CultureInfo.CurrentCulture);
        }

        public static List<IDrawObject> ConvertShapesToLinesAndCurvesToDraw(IReadOnlyList<IDrawObject> drawObjects)
        {
            List<IDrawObject> list = [];
            ArgumentNullException.ThrowIfNull(drawObjects);
            foreach (IDrawObject item in drawObjects)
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
                            list.AddRange(PolyLineTool.GetLines(polylinePoints, skipDuplicates: true));
                            continue;
                        }
                    case PolyLineTool polyLine when polyLine.ObjectType == CommonEnums.EShape.PolyLine:
                        {
                            UnitPoint[] array = polyLine.PolyLineParam.Points;
                            if (array.Length != 0)
                            {
                                if (array[0] == array[^1])
                                {
                                    List<UnitPoint> unitPoints = [.. array.Take(array.Length - 1).Distinct()];
                                    unitPoints.Add(array[0]);
                                    array = [.. unitPoints];
                                }
                                list.AddRange(PolyLineTool.GetLines(array));
                            }
                            continue;
                        }
                    case { ObjectType: CommonEnums.EShape.Polygon }:
                        {
                            List<UnitPoint> otherUnitPoints = [.. item.GetPolylinePoints(isAllPoints: true)];
                            otherUnitPoints.Add(new UnitPoint(otherUnitPoints[0]));
                            list.AddRange(PolyLineTool.GetLines(otherUnitPoints));
                            continue;
                        }
                    default:
                        break;
                }
                UnitPoint[] otherPolylinePoints = item.GetPolylinePoints(isAllPoints: true);
                if (otherPolylinePoints.Length != 0)
                {
                    if (otherPolylinePoints[0] == otherPolylinePoints[^1])
                    {
                        List<UnitPoint> thirdUnitPoints = [.. otherPolylinePoints.Take(otherPolylinePoints.Length - 1).Distinct()];
                        thirdUnitPoints.Add(otherPolylinePoints[0]);
                        otherPolylinePoints = [.. thirdUnitPoints];
                    }
                    else
                    {
                        otherPolylinePoints = [.. otherPolylinePoints.Distinct()];
                    }
                    list.AddRange(PolyLineTool.GetLines(otherPolylinePoints));
                }
            }
            return list;
        }

        public static ToolPathGeometryDrawingObjects GetToolPathGeometryDrawingObjects(IReadOnlyList<LeadPoint> leadPoints, bool isBevelSideVisible, bool isTopBevelVisible, bool isBottomBevelVisible)
        {
            ToolPathGeometryDrawingObjects toolPathGeometryDrawingObjects = new();
            try
            {
                ArgumentNullException.ThrowIfNull(leadPoints);
                if (leadPoints.Count <= 1)
                {
                    return toolPathGeometryDrawingObjects;
                }
                List<IDrawObject> list = [];
                List<IDrawObject> leadInDrawObjects = [];
                List<IDrawObject> leadOutDrawObjects = [];
                List<IDrawObject> piercingHoleDrawObjects = [];
                List<IDrawObject> bevelPiercingHoleDrawObjects = [];
                List<IDrawObject> zeroLeadInPiercingHoleDrawObjects = [];
                List<LeadPoint> otherLeadPoints = FilterLeadPointsBySide(leadPoints, isBevelSideVisible, isTopBevelVisible, isBottomBevelVisible);
                for (int i = 1; i < otherLeadPoints.Count; i++)
                {
                    LeadPoint leadPoint = otherLeadPoints[i];
                    LeadPoint lead = otherLeadPoints[i - 1];
                    UnitPoint empty = GetShownLeadOutPoint(lead, isBevelSideVisible, isTopBevelVisible, isBottomBevelVisible);
                    UnitPoint otherEmpty = GetShownLeadInPoint(leadPoint, isBevelSideVisible, isTopBevelVisible, isBottomBevelVisible);
                    if (leadPoint is BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint)
                    {
                        for (int j = 0; j < bevelCloseShapeLeadPoint.BevelLeadPoints.Count; j++)
                        {
                            if (j > 0)
                            {
                                otherEmpty = bevelCloseShapeLeadPoint.BevelLeadPoints[j].LeadInPoint;
                            }
                            list.Add(LineTool.GetLine(new LineParameter(empty, otherEmpty)));
                            BevelLeadPoint bevelLeadPoint = bevelCloseShapeLeadPoint.BevelLeadPoints[j];
                            List<Tuple<IDrawObject, CommonEnums.EDrawingColorType>> source = [.. bevelLeadPoint.GetBevelLeadPointIDrawObjs()];
                            List<Tuple<IDrawObject, CommonEnums.EDrawingColorType>> tuples = [.. bevelLeadPoint.GetBevelLeadPointPiercingIDrawObjs()];
                            list.AddRange(from pair in source
                                          where pair.Item2 == CommonEnums.EDrawingColorType.ToolPathColor
                                          select pair.Item1);
                            leadInDrawObjects.AddRange(from otherPair in source
                                                       where otherPair.Item2 == CommonEnums.EDrawingColorType.LeadInColor
                                                       select otherPair.Item1);
                            leadOutDrawObjects.AddRange(from secondPair in source
                                                        where secondPair.Item2 == CommonEnums.EDrawingColorType.LeadOutColor
                                                        select secondPair.Item1);
                            if (tuples != null && tuples.Count > 0)
                            {
                                if (!bevelLeadPoint.IsBevelPiercing)
                                {
                                    piercingHoleDrawObjects.AddRange(from thirdPair in tuples
                                                                     where thirdPair.Item2 == CommonEnums.EDrawingColorType.PiercingHoleColor
                                                                     select thirdPair.Item1);
                                }
                                else
                                {
                                    bevelPiercingHoleDrawObjects.AddRange(from fourthPair in tuples
                                                                          where fourthPair.Item2 == CommonEnums.EDrawingColorType.PiercingHoleColor
                                                                          select fourthPair.Item1);
                                }
                                zeroLeadInPiercingHoleDrawObjects.AddRange(from fifthPair in tuples
                                                                           where fifthPair.Item2 == CommonEnums.EDrawingColorType.ZeroPiercingHoleColor
                                                                           select fifthPair.Item1);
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
                            if ((lastCutEdgeLeadPoint.Type == BevelCuttingType.Side && !isBevelSideVisible) || (lastCutEdgeLeadPoint.Type == BevelCuttingType.Top && !isTopBevelVisible) || (lastCutEdgeLeadPoint.Type == BevelCuttingType.Bottom && !isBottomBevelVisible))
                            {
                                continue;
                            }
                            if (num > 0)
                            {
                                otherEmpty = lastCutCloseShapeLeadPoint.LastCutEdgeLeadPoints[num].LeadInPoint;
                            }
                            list.Add(LineTool.GetLine(new LineParameter(empty, otherEmpty)));
                            List<Tuple<IDrawObject, CommonEnums.EDrawingColorType>> otherSource = [.. lastCutEdgeLeadPoint.GetLastCutEdgeLeadPointIDrawObjs()];
                            List<Tuple<IDrawObject, CommonEnums.EDrawingColorType>> lastCutHoleShapes = [.. lastCutEdgeLeadPoint.GetLastcutEdgeLeadPointPiercingIDrawObjs()];
                            list.AddRange(from sixthPair in otherSource
                                          where sixthPair.Item2 == CommonEnums.EDrawingColorType.ToolPathColor
                                          select sixthPair.Item1);
                            leadInDrawObjects.AddRange(from seventhPair in otherSource
                                                       where seventhPair.Item2 == CommonEnums.EDrawingColorType.LeadInColor
                                                       select seventhPair.Item1);
                            leadOutDrawObjects.AddRange(from eighthPair in otherSource
                                                        where eighthPair.Item2 == CommonEnums.EDrawingColorType.LeadOutColor
                                                        select eighthPair.Item1);
                            if (lastCutHoleShapes != null && lastCutHoleShapes.Count > 0)
                            {
                                if (!lastCutEdgeLeadPoint.IsBevelPiercing)
                                {
                                    piercingHoleDrawObjects.AddRange(from ninthPair in lastCutHoleShapes
                                                                     where ninthPair.Item2 == CommonEnums.EDrawingColorType.PiercingHoleColor
                                                                     select ninthPair.Item1);
                                }
                                else
                                {
                                    bevelPiercingHoleDrawObjects.AddRange(from tenthPair in lastCutHoleShapes
                                                                          where tenthPair.Item2 == CommonEnums.EDrawingColorType.PiercingHoleColor
                                                                          select tenthPair.Item1);
                                }
                                zeroLeadInPiercingHoleDrawObjects.AddRange(from eleventhPair in lastCutHoleShapes
                                                                           where eleventhPair.Item2 == CommonEnums.EDrawingColorType.ZeroPiercingHoleColor
                                                                           select eleventhPair.Item1);
                            }
                            empty = lastCutCloseShapeLeadPoint.LastCutEdgeLeadPoints[num].LeadOutPoint;
                        }
                        continue;
                    }
                    if (leadPoint is CutEdgeNotCutEdgeCloseShapeLeadPoint cutEdgeNotCutEdgeCloseShapeLeadPoint)
                    {
                        for (int index = 0; index < cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints.Count; index++)
                        {
                            CutEdgeNotCutEdgeLeadPoint cutEdgeNotCutEdgeLeadPoint = cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints[index];
                            if ((cutEdgeNotCutEdgeLeadPoint.Type == BevelCuttingType.Side && !isBevelSideVisible) || (cutEdgeNotCutEdgeLeadPoint.Type == BevelCuttingType.Top && !isTopBevelVisible) || (cutEdgeNotCutEdgeLeadPoint.Type == BevelCuttingType.Bottom && !isBottomBevelVisible))
                            {
                                continue;
                            }
                            if (index > 0)
                            {
                                otherEmpty = cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints[index].LeadInPoint;
                            }
                            list.Add(LineTool.GetLine(new LineParameter(empty, otherEmpty)));
                            List<Tuple<IDrawObject, CommonEnums.EDrawingColorType>> secondSource = [.. cutEdgeNotCutEdgeLeadPoint.GetCutEdgeNotCutEdgeLeadPointIDrawObjs()];
                            List<Tuple<IDrawObject, CommonEnums.EDrawingColorType>> cutEdgeHoleShapes = [.. cutEdgeNotCutEdgeLeadPoint.GetCutEdgeNotCutEdgeLeadPointPiercingIDrawObjs()];
                            list.AddRange(from twelfthPair in secondSource
                                          where twelfthPair.Item2 == CommonEnums.EDrawingColorType.ToolPathColor
                                          select twelfthPair.Item1);
                            leadInDrawObjects.AddRange(from pair14 in secondSource
                                                       where pair14.Item2 == CommonEnums.EDrawingColorType.LeadInColor
                                                       select pair14.Item1);
                            leadOutDrawObjects.AddRange(from pair15 in secondSource
                                                        where pair15.Item2 == CommonEnums.EDrawingColorType.LeadOutColor
                                                        select pair15.Item1);
                            if (cutEdgeHoleShapes != null && cutEdgeHoleShapes.Count > 0)
                            {
                                if (!cutEdgeNotCutEdgeLeadPoint.IsBevelPiercing)
                                {
                                    piercingHoleDrawObjects.AddRange(from pair16 in cutEdgeHoleShapes
                                                                     where pair16.Item2 == CommonEnums.EDrawingColorType.PiercingHoleColor
                                                                     select pair16.Item1);
                                }
                                else
                                {
                                    bevelPiercingHoleDrawObjects.AddRange(from pair17 in cutEdgeHoleShapes
                                                                          where pair17.Item2 == CommonEnums.EDrawingColorType.PiercingHoleColor
                                                                          select pair17.Item1);
                                }
                                zeroLeadInPiercingHoleDrawObjects.AddRange(from pair18 in cutEdgeHoleShapes
                                                                           where pair18.Item2 == CommonEnums.EDrawingColorType.ZeroPiercingHoleColor
                                                                           select pair18.Item1);
                            }
                            empty = cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints[index].LeadOutPoint;
                        }
                        continue;
                    }
                    if (leadPoint is AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint)
                    {
                        for (int commonCutIndex = 0; commonCutIndex < autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints.Count; commonCutIndex++)
                        {
                            AutoOrderedCommonCutLeadPoint autoOrderedCommonCutLeadPoint = autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints[commonCutIndex];
                            if (autoOrderedCommonCutLeadPoint.Type == BevelCuttingType.Side && !isBevelSideVisible)
                            {
                                continue;
                            }
                            if (commonCutIndex > 0)
                            {
                                otherEmpty = autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints[commonCutIndex].LeadInPoint;
                            }
                            list.Add(LineTool.GetLine(new LineParameter(empty, otherEmpty)));
                            List<Tuple<IDrawObject, CommonEnums.EDrawingColorType>> thirdSource = [.. autoOrderedCommonCutLeadPoint.GetCutEdgeNotCutEdgeLeadPointIDrawObjs()];
                            List<Tuple<IDrawObject, CommonEnums.EDrawingColorType>> commonCutHoleShapes = [.. autoOrderedCommonCutLeadPoint.GetCutEdgeNotCutEdgeLeadPointPiercingIDrawObjs()];
                            list.AddRange(from pair19 in thirdSource
                                          where pair19.Item2 == CommonEnums.EDrawingColorType.ToolPathColor
                                          select pair19.Item1);
                            leadInDrawObjects.AddRange(from pair20 in thirdSource
                                                       where pair20.Item2 == CommonEnums.EDrawingColorType.LeadInColor
                                                       select pair20.Item1);
                            leadOutDrawObjects.AddRange(from pair21 in thirdSource
                                                        where pair21.Item2 == CommonEnums.EDrawingColorType.LeadOutColor
                                                        select pair21.Item1);
                            if (commonCutHoleShapes != null && commonCutHoleShapes.Count > 0)
                            {
                                if (!autoOrderedCommonCutLeadPoint.IsBevelPiercing)
                                {
                                    piercingHoleDrawObjects.AddRange(from pair22 in commonCutHoleShapes
                                                                     where pair22.Item2 == CommonEnums.EDrawingColorType.PiercingHoleColor
                                                                     select pair22.Item1);
                                }
                                else
                                {
                                    bevelPiercingHoleDrawObjects.AddRange(from pair23 in commonCutHoleShapes
                                                                          where pair23.Item2 == CommonEnums.EDrawingColorType.PiercingHoleColor
                                                                          select pair23.Item1);
                                }
                                zeroLeadInPiercingHoleDrawObjects.AddRange(from pair24 in commonCutHoleShapes
                                                                           where pair24.Item2 == CommonEnums.EDrawingColorType.ZeroPiercingHoleColor
                                                                           select pair24.Item1);
                            }
                            empty = autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints[commonCutIndex].LeadOutPoint;
                        }
                        continue;
                    }
                    list.Add(LineTool.GetLine(new LineParameter(empty, otherEmpty)));
                    List<Tuple<IDrawObject, CommonEnums.EDrawingColorType>> fourthSource = [.. leadPoint.GetLeadPointIDrawObjs()];
                    List<Tuple<IDrawObject, CommonEnums.EDrawingColorType>> leadHoleShapes = [.. leadPoint.GetLeadPointPiercingIDrawObjs()];
                    list.AddRange(from pair25 in fourthSource
                                  where pair25.Item2 == CommonEnums.EDrawingColorType.ToolPathColor
                                  select pair25.Item1);
                    leadInDrawObjects.AddRange(from pair26 in fourthSource
                                               where pair26.Item2 == CommonEnums.EDrawingColorType.LeadInColor
                                               select pair26.Item1);
                    leadOutDrawObjects.AddRange(from pair27 in fourthSource
                                                where pair27.Item2 == CommonEnums.EDrawingColorType.LeadOutColor
                                                select pair27.Item1);
                    if (leadHoleShapes == null || leadHoleShapes.Count <= 0)
                    {
                        continue;
                    }
                    if (!leadPoint.IsBevelPiercing)
                    {
                        piercingHoleDrawObjects.AddRange(from pair28 in leadHoleShapes
                                                         where pair28.Item2 == CommonEnums.EDrawingColorType.PiercingHoleColor
                                                         select pair28.Item1);
                    }
                    else
                    {
                        bevelPiercingHoleDrawObjects.AddRange(from pair29 in leadHoleShapes
                                                              where pair29.Item2 == CommonEnums.EDrawingColorType.PiercingHoleColor
                                                              select pair29.Item1);
                    }
                    zeroLeadInPiercingHoleDrawObjects.AddRange(from pair30 in leadHoleShapes
                                                               where pair30.Item2 == CommonEnums.EDrawingColorType.ZeroPiercingHoleColor
                                                               select pair30.Item1);
                }
                toolPathGeometryDrawingObjects.ToolPathGeometry = list;
                toolPathGeometryDrawingObjects.LeadInDrawObjects = leadInDrawObjects;
                toolPathGeometryDrawingObjects.LeadOutDrawObjects = leadOutDrawObjects;
                toolPathGeometryDrawingObjects.PiercingHoleDrawObjects = piercingHoleDrawObjects;
                toolPathGeometryDrawingObjects.BevelPiercingHoleDrawObjects = bevelPiercingHoleDrawObjects;
                toolPathGeometryDrawingObjects.ZeroLeadInPiercingHoleDrawObjects = zeroLeadInPiercingHoleDrawObjects;
            }
            catch (Exception exception) when (ErrorPolicy.IsRecoverable(exception))
            {
                ExceptionHelper.LogError(exception);
            }
            return toolPathGeometryDrawingObjects;
        }

        public static void GetLeadInOutPointPair(LeadPoint leadPoint, out UnitPoint firstUnitPoint, out UnitPoint secondUnitPoint)
        {
            ArgumentNullException.ThrowIfNull(leadPoint);
            firstUnitPoint = GetShownLeadOutPoint(leadPoint, side: true, top: true, bottom: true);
            secondUnitPoint = GetShownLeadInPoint(leadPoint, side: true, top: true, bottom: true);
        }

        private static List<LeadPoint> FilterLeadPointsBySide(IReadOnlyList<LeadPoint>? leadPoints, bool isBevelSideVisible, bool isTopBevelVisible, bool isBottomBevelVisible)
        {
            List<LeadPoint> list = [];
            if (leadPoints != null && leadPoints.Count != 0)
            {
                list.Add(leadPoints[0]);
                for (int i = 1; i < leadPoints.Count; i++)
                {
                    LeadPoint leadPoint = leadPoints[i];
                    if (leadPoint is LastCutCloseShapeLeadPoint)
                    {
                        list.Add(leadPoint);
                    }
                    else if ((leadPoint.Type != BevelCuttingType.Side || isBevelSideVisible) && (leadPoint.Type != BevelCuttingType.Top || isTopBevelVisible) && (leadPoint.Type != BevelCuttingType.Bottom || isBottomBevelVisible))
                    {
                        list.Add(leadPoint);
                    }
                }
                return list;
            }
            return list;
        }

        private static UnitPoint GetFirstLeadInPoint(LeadPoint leadPoint)
        {
            UnitPoint empty = UnitPoint.Empty;
            return leadPoint is BevelCloseShapeLeadPoint
                ? leadPoint is not BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint
                    ? empty
                    : bevelCloseShapeLeadPoint.BevelLeadPoints != null && bevelCloseShapeLeadPoint.BevelLeadPoints.Count != 0
                    ? bevelCloseShapeLeadPoint.BevelLeadPoints.First().LeadInPoint
                    : empty
                : leadPoint is MicroJointCloseShapeLeadPoint
                ? leadPoint is not MicroJointCloseShapeLeadPoint microJointCloseShapeLeadPoint
                    ? empty
                    : microJointCloseShapeLeadPoint.MicroJointLeadPoints != null && microJointCloseShapeLeadPoint.MicroJointLeadPoints.Count != 0
                    ? microJointCloseShapeLeadPoint.MicroJointLeadPoints.First().LeadInPoint
                    : empty
                : leadPoint.LeadInPoint;
        }

        /// <summary>
        /// Where the lead-in of a lead point is, looking only at the child leads of the sides asked for.
        /// </summary>
        private static UnitPoint GetShownLeadInPoint(LeadPoint lead, bool side, bool top, bool bottom)
        {
            return GetChildLeadPoints(lead) is not { } children
                ? GetFirstLeadInPoint(lead)
                : children.Count == 0 ? UnitPoint.Empty
                : (children.FirstOrDefault(child => IsShown(lead, child, side, top, bottom)) ?? children[0]).LeadInPoint;
        }

        private static UnitPoint GetShownLeadOutPoint(LeadPoint lead, bool side, bool top, bool bottom)
        {
            return GetChildLeadPoints(lead) is not { } children
                ? GetLeadOutPoint(lead)
                : children.Count == 0 ? UnitPoint.Empty
                : (children.LastOrDefault(child => IsShown(lead, child, side, top, bottom)) ?? children[^1]).LeadOutPoint;
        }

        private static IReadOnlyList<LeadPoint>? GetChildLeadPoints(LeadPoint lead)
        {
            return lead switch
            {
                LastCutCloseShapeLeadPoint lastCut => lastCut.LastCutEdgeLeadPoints,
                CutEdgeNotCutEdgeCloseShapeLeadPoint cutEdge => cutEdge.CutEdgeNotCutEdgeLeadPoints,
                AutoOrderedCommonCutCloseShapeLeadPoint commonCut => commonCut.AutoOrderedCommonCutLeadPoints,
                _ => null
            };
        }

        private static bool IsShown(LeadPoint parent, LeadPoint child, bool side, bool top, bool bottom)
        {
            // A common cut has no top or bottom leads to hide.
            return (child.Type != BevelCuttingType.Side || side)
                && (parent is AutoOrderedCommonCutCloseShapeLeadPoint
                    || ((child.Type != BevelCuttingType.Top || top) && (child.Type != BevelCuttingType.Bottom || bottom)));
        }

        public static UnitPoint GetLeadOutPoint(LeadPoint leadPoint)
        {
            ArgumentNullException.ThrowIfNull(leadPoint);
            UnitPoint empty = UnitPoint.Empty;
            return leadPoint is BevelCloseShapeLeadPoint
                ? leadPoint is not BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint
                    ? empty
                    : bevelCloseShapeLeadPoint.BevelLeadPoints != null && bevelCloseShapeLeadPoint.BevelLeadPoints.Count != 0
                    ? bevelCloseShapeLeadPoint.BevelLeadPoints.Last().LeadOutPoint
                    : empty
                : leadPoint is MicroJointCloseShapeLeadPoint
                ? leadPoint is not MicroJointCloseShapeLeadPoint microJointCloseShapeLeadPoint
                    ? empty
                    : microJointCloseShapeLeadPoint.MicroJointLeadPoints != null && microJointCloseShapeLeadPoint.MicroJointLeadPoints.Count != 0
                    ? microJointCloseShapeLeadPoint.MicroJointLeadPoints.Last().LeadOutPoint
                    : empty
                : leadPoint.LeadOutPoint;
        }

        public static void BevelOffsetCloseShape(BevelCuttingType bevelCuttingType, ref CloseShapeTool? closeShape, OffsetShape offsetShape, bool isUniform, bool resolveLoops)
        {
            ArgumentNullException.ThrowIfNull(offsetShape);
            _ = offsetShape.OffsetBy;
            bool offsetInside = offsetShape.OffsetInside;
            ArgumentNullException.ThrowIfNull(closeShape);
            _ = closeShape.IsOuterShape;
            if (closeShape.CloseShapeParam.DrawingObjects.Count == 1 && closeShape.CloseShapeParam.DrawingObjects[0].IsCloseShape && closeShape.CloseShapeParam.DrawingObjects[0].ObjectType != CommonEnums.EShape.Rectangle)
            {
                IBevel? bevel = closeShape.CloseShapeParam.DrawingObjects[0].ShapeParam.Bevel;
                if (bevel == null)
                {
                    closeShape = null;
                    return;
                }
                switch (bevelCuttingType)
                {
                    case BevelCuttingType.Top:
                        if (!bevel.OffsetTopBevel)
                        {
                            if (closeShape.CloseShapeParam.DrawingObjects[0].BevelObjects.TopBevelObject is { } topBevelObject)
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
                            if (closeShape.CloseShapeParam.DrawingObjects[0].BevelObjects.BottomBevelObject is { } bottomBevelObject)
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
                double kerf = bevel.GetKerf(bevelCuttingType, configuration.CuttingOffset, configuration.BevelSetting.CuttingAmperage, configuration.BevelSetting.WorkDistance, configuration, out double cuttingSpeed);
                IDrawObject? drawObject = closeShape.CloseShapeParam.DrawingObjects[0].Offset(kerf, offsetInside, closeShape);
                if (drawObject == null)
                {
                    closeShape = null;
                    return;
                }
                bevel.FeedRate = cuttingSpeed;
                switch (bevelCuttingType)
                {
                    case BevelCuttingType.Top:
                        bevel.TopOffsetValue = kerf;
                        closeShape.CloseShapeParam.DrawingObjects[0].BevelObjects.TopBevelObject = drawObject;
                        drawObject.BevelOperationMode = CommonEnums.BevelOperationMode.Bevel;
                        drawObject.ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(bevel);
                        bevel.OffsetTopBevel = false;
                        closeShape.IsTopBevelDirty = true;
                        break;
                    case BevelCuttingType.Bottom:
                        bevel.BottomOffsetValue = kerf;
                        closeShape.CloseShapeParam.DrawingObjects[0].BevelObjects.BottomBevelObject = drawObject;
                        drawObject.BevelOperationMode = CommonEnums.BevelOperationMode.Bevel;
                        drawObject.ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(bevel);
                        bevel.OffsetBottomBevel = false;
                        closeShape.IsBottomBevelDirty = true;
                        break;
                    case BevelCuttingType.Side:
                    default:
                        break;
                }
                return;
            }
            if (closeShape.CloseShapeParam.DrawingObjects.Count == 1 && (closeShape.CloseShapeParam.DrawingObjects[0].ObjectType == CommonEnums.EShape.Arc || closeShape.CloseShapeParam.DrawingObjects[0].ObjectType == CommonEnums.EShape.Curve))
            {
                IDrawObject otherDrawObject = closeShape.CloseShapeParam.DrawingObjects[0];
                bool flag = false;
                if (otherDrawObject.ObjectType == CommonEnums.EShape.Arc)
                {
                    flag = ArcHelper.IsArcBecomeCircle((ArcTool)otherDrawObject);
                }
                else if (otherDrawObject.ObjectType == CommonEnums.EShape.Curve)
                {
                    flag = ArcHelper.IsCurveBecomeCircle((CurveTool)otherDrawObject);
                }
                if (flag)
                {
                    IBevel? otherBevel = closeShape.CloseShapeParam.DrawingObjects[0].ShapeParam.Bevel;
                    if (otherBevel == null)
                    {
                        closeShape = null;
                        return;
                    }
                    switch (bevelCuttingType)
                    {
                        case BevelCuttingType.Top:
                            if (!otherBevel.OffsetTopBevel)
                            {
                                if (closeShape.CloseShapeParam.DrawingObjects[0].BevelObjects.TopBevelObject is { } topBevelObject)
                                {
                                    topBevelObject.BevelOperationMode = CommonEnums.BevelOperationMode.Bevel;
                                    topBevelObject.ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(otherBevel);
                                }
                                return;
                            }
                            break;
                        case BevelCuttingType.Bottom:
                            if (!otherBevel.OffsetBottomBevel)
                            {
                                if (closeShape.CloseShapeParam.DrawingObjects[0].BevelObjects.BottomBevelObject is { } bottomBevelObject)
                                {
                                    bottomBevelObject.BevelOperationMode = CommonEnums.BevelOperationMode.Bevel;
                                    bottomBevelObject.ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(otherBevel);
                                }
                                return;
                            }
                            break;
                        case BevelCuttingType.Side:
                        default:
                            break;
                    }
                    Configuration otherConfiguration = Configuration.GetConfiguration();
                    double otherKerf = otherBevel.GetKerf(bevelCuttingType, otherConfiguration.CuttingOffset, otherConfiguration.BevelSetting.CuttingAmperage, otherConfiguration.BevelSetting.WorkDistance, otherConfiguration, out double otherCuttingSpeed);
                    IDrawObject? thirdDrawObject = closeShape.CloseShapeParam.DrawingObjects[0].Offset(otherKerf, offsetInside, closeShape);
                    if (thirdDrawObject == null)
                    {
                        closeShape = null;
                        return;
                    }
                    otherBevel.FeedRate = otherCuttingSpeed;
                    switch (bevelCuttingType)
                    {
                        case BevelCuttingType.Top:
                            otherBevel.TopOffsetValue = otherKerf;
                            closeShape.CloseShapeParam.DrawingObjects[0].BevelObjects.TopBevelObject = thirdDrawObject;
                            thirdDrawObject.BevelOperationMode = CommonEnums.BevelOperationMode.Bevel;
                            thirdDrawObject.ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(otherBevel);
                            otherBevel.OffsetTopBevel = false;
                            closeShape.IsTopBevelDirty = true;
                            break;
                        case BevelCuttingType.Bottom:
                            otherBevel.BottomOffsetValue = otherKerf;
                            closeShape.CloseShapeParam.DrawingObjects[0].BevelObjects.BottomBevelObject = thirdDrawObject;
                            thirdDrawObject.BevelOperationMode = CommonEnums.BevelOperationMode.Bevel;
                            thirdDrawObject.ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(otherBevel);
                            otherBevel.OffsetBottomBevel = false;
                            closeShape.IsBottomBevelDirty = true;
                            break;
                        case BevelCuttingType.Side:
                        default:
                            break;
                    }
                    return;
                }
            }
            bool isTopBevelDirty = false;
            bool isBottomBevelDirty = false;
            if (isUniform)
            {
                resolveLoops = false;
            }
            if (resolveLoops)
            {
                resolveLoops = !GeneratedCurveAddRemoveHelper.ShouldRemoveTransitionsForBevel(bevelCuttingType, closeShape.IsOuterShape);
            }
            List<IDrawObject>? list = OffsetBevelContour(bevelCuttingType, offsetShape, closeShape, isUniform, ref isTopBevelDirty, ref isBottomBevelDirty, resolveLoops);
            if (list == null)
            {
                closeShape = null;
                return;
            }
            closeShape.CloseShapeParam.DrawingObjects = list;
            closeShape.IsTopBevelDirty = isTopBevelDirty;
            closeShape.IsBottomBevelDirty = isBottomBevelDirty;
        }

        private static List<IDrawObject>? OffsetBevelContour(BevelCuttingType bevelCuttingType, OffsetShape offsetShape, CloseShapeTool closeShape, bool isUniform, ref bool isTopBevelDirty, ref bool isBottomBevelDirty, bool resolveLoops)
        {
            bool flag = false;
            Dictionary<string, string> dictionary = [];
            _ = new Dictionary<IDrawObject, List<IDrawObject>>();
            IDrawObject? drawObject = null;
            IDrawObject? otherDrawObject = null;
            List<IDrawObject> list = [];
            List<IDrawObject> secondDrawObjects = closeShape.CloseShapeParam.DrawingObjects.CloneWithSameId();
            secondDrawObjects = RemoveVerySmallObjects(secondDrawObjects);
            List<IDrawObject> drawObjects = [];
            for (int i = 0; i < secondDrawObjects.Count; i++)
            {
                string id = secondDrawObjects[i].Id;
                string id2 = secondDrawObjects[i].Id;
                IDrawObject firstDrawObject = secondDrawObjects[i];
                switch (firstDrawObject.ObjectType)
                {
                    case CommonEnums.EShape.Spline:
                        {
                            UnitPoint[] otherPolylinePoints = firstDrawObject.GetPolylinePoints(isAllPoints: true);
                            if (otherPolylinePoints[0] == otherPolylinePoints[^1])
                            {
                                List<UnitPoint> unitPoints = [.. otherPolylinePoints.Take(otherPolylinePoints.Length - 1).Distinct()];
                                unitPoints.Add(otherPolylinePoints[0]);
                                otherPolylinePoints = [.. unitPoints];
                            }
                            else
                            {
                                otherPolylinePoints = [.. otherPolylinePoints.Distinct()];
                            }
                            List<UnitPoint> otherUnitPoints = DouglasPeucker.DouglasPeuckerReduction([.. otherPolylinePoints], 0.001);
                            otherPolylinePoints = [.. otherUnitPoints];
                            drawObjects.AddRange(PolyLineTool.GetLines(otherPolylinePoints));
                            break;
                        }
                    case CommonEnums.EShape.Arc:
                        {
                            ArcTool arcTool = (ArcTool)firstDrawObject;
                            if (arcTool.ArcParam.SweepAngle < 0.001)
                            {
                                break;
                            }
                            CurveTool curveTool = ArcHelper.ConvertArcToCurve(arcTool);
                            AssignExistingObjectId(firstDrawObject, curveTool);
                            firstDrawObject = curveTool;
                            id2 = firstDrawObject.Id;
                            drawObjects.Add(firstDrawObject);
                            dictionary.Add(id, id2);
                            break;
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
                        drawObjects.Add(firstDrawObject);
                        dictionary.Add(id, id2);
                        break;
                    case CommonEnums.EShape.Rectangle:
                    case CommonEnums.EShape.PolyLine:
                        {
                            UnitPoint[] polylinePoints = firstDrawObject.GetPolylinePoints(isAllPoints: true);
                            if (polylinePoints[0] == polylinePoints[^1])
                            {
                                List<UnitPoint> thirdUnitPoints = [.. polylinePoints.Take(polylinePoints.Length - 1).Distinct()];
                                thirdUnitPoints.Add(polylinePoints[0]);
                                polylinePoints = [.. thirdUnitPoints];
                            }
                            else
                            {
                                polylinePoints = [.. polylinePoints.Distinct()];
                            }
                            drawObjects.AddRange(PolyLineTool.GetLines(polylinePoints));
                            break;
                        }
                }
            }
            ArrangeShapesInStartEndFormat(ref drawObjects);
            CommonEnums.EArc3PDirection direction = GetDirection(drawObjects);
            bool flipOffsetSide = !closeShape.IsOuterShape;
            if (bevelCuttingType == BevelCuttingType.Top)
            {
                flipOffsetSide = closeShape.IsOuterShape;
            }
            if (flipOffsetSide)
            {
                direction = CommonEnums.EArc3PDirection.kCCW;
                drawObjects = ArrangeShapesInContinuousOrder(drawObjects, CommonEnums.EArc3PDirection.kCCW);
            }
            else
            {
                direction = CommonEnums.EArc3PDirection.kCW;
                drawObjects = ArrangeShapesInContinuousOrder(drawObjects, CommonEnums.EArc3PDirection.kCW);
            }
            RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(drawObjects);
            IReadOnlyList<int> indicesRectangleLineCurveIntersectionOnly = GetIndicesRectangleLineCurveIntersectionOnly(boundingRectangle, drawObjects, stopAtFirst: true);
            if (indicesRectangleLineCurveIntersectionOnly.Count > 0 && indicesRectangleLineCurveIntersectionOnly[0] != 0)
            {
                int num = indicesRectangleLineCurveIntersectionOnly[0];
                List<IDrawObject> otherDrawObjects = [];
                for (int j = 0; j < num; j++)
                {
                    IDrawObject secondDrawObject = drawObjects[0].Clone();
                    AssignExistingObjectId(drawObjects[0], secondDrawObject);
                    otherDrawObjects.Add(secondDrawObject);
                    drawObjects.RemoveAt(0);
                }
                drawObjects.AddRange(otherDrawObjects);
            }
            List<IDrawObject> referenceSegments = [.. drawObjects.CloneWithSameId()];
            bool isOuterShape = closeShape.IsOuterShape;
            CloseShapeTool closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes([.. drawObjects])
                ?? throw new LeadPointFailedException();
            closeShapeTool.IsOuterShape = isOuterShape;
            Configuration configuration = Configuration.GetConfiguration();
            double cuttingAmperage = configuration.BevelSetting.CuttingAmperage;
            double workDistance = configuration.BevelSetting.WorkDistance;
            double cuttingSpeed = 0.0;
            List<int> removedIndices = [];
            bool hasRemoved = false;
            int index = 0;
            List<IDrawObject> thirdDrawObjects;
            for (; index < drawObjects.Count; index++)
            {
                if (drawObjects[index].ShapeParam.IsGeneratedOrReplacementObjectOrConvertedToNormal())
                {
                    removedIndices.Add(index);
                }
                double offsetBy = 0.0;
                IBevel? bevel = drawObjects[index].ShapeParam.Bevel;
                if (bevel != null)
                {
                    switch (bevelCuttingType)
                    {
                        case BevelCuttingType.Top:
                            if (!bevel.OffsetTopBevel)
                            {
                                if (drawObjects[index].BevelObjects.TopBevelObject is { } bevelSegment)
                                {
                                    IDrawObject otherSecondDrawObject = OrientExistingBevelSegment(bevelSegment, drawObjects[index], referenceSegments, index);
                                    otherSecondDrawObject.ShapeParam.IsConvertedToNormal = drawObjects[index].ShapeParam.IsConvertedToNormal;
                                    otherSecondDrawObject.ShapeParam.IsGenerated = drawObjects[index].ShapeParam.IsGenerated;
                                    otherSecondDrawObject.ShapeParam.IsLastCut = drawObjects[index].ShapeParam.IsLastCut;
                                    AssignExistingObjectId(drawObjects[index], otherSecondDrawObject);
                                    drawObjects[index] = otherSecondDrawObject;
                                    drawObjects[index].BevelOperationMode = CommonEnums.BevelOperationMode.Bevel;
                                }
                                continue;
                            }
                            if (bevel.TopAngle == 0.0 || bevel.TopHeight == 0.0)
                            {
                                drawObjects[index].BevelOperationMode = CommonEnums.BevelOperationMode.Normal;
                                if (drawObjects[index].BevelObjects != null && drawObjects[index].BevelObjects.TopBevelObject != null)
                                {
                                    drawObjects[index].BevelObjects.TopBevelObject = null;
                                    drawObjects[index].BevelObjects.TopBevelAttachedObjects = [];
                                    flag = true;
                                }
                                continue;
                            }
                            break;
                        case BevelCuttingType.Bottom:
                            if (!bevel.OffsetBottomBevel)
                            {
                                if (drawObjects[index].BevelObjects.BottomBevelObject is { } bevelSegment)
                                {
                                    IDrawObject thirdSecondDrawObject = OrientExistingBevelSegment(bevelSegment, drawObjects[index], referenceSegments, index);
                                    thirdSecondDrawObject.ShapeParam.IsConvertedToNormal = drawObjects[index].ShapeParam.IsConvertedToNormal;
                                    thirdSecondDrawObject.ShapeParam.IsGenerated = drawObjects[index].ShapeParam.IsGenerated;
                                    thirdSecondDrawObject.ShapeParam.IsLastCut = drawObjects[index].ShapeParam.IsLastCut;
                                    thirdSecondDrawObject.ShapeParam.CutEdgeNotCutEdgeInfo = drawObjects[index].ShapeParam.CutEdgeNotCutEdgeInfo.Clone();
                                    AssignExistingObjectId(drawObjects[index], thirdSecondDrawObject);
                                    drawObjects[index] = thirdSecondDrawObject;
                                    drawObjects[index].BevelOperationMode = CommonEnums.BevelOperationMode.Bevel;
                                }
                                continue;
                            }
                            if (bevel.BottomAngle == 0.0 || bevel.BottomHeight == 0.0)
                            {
                                drawObjects[index].BevelOperationMode = CommonEnums.BevelOperationMode.Normal;
                                if (drawObjects[index].BevelObjects != null && drawObjects[index].BevelObjects.BottomBevelObject != null)
                                {
                                    drawObjects[index].BevelObjects.BottomBevelObject = null;
                                    drawObjects[index].BevelObjects.BottomBevelAttachedObjects = [];
                                    flag = true;
                                }
                                continue;
                            }
                            break;
                        case BevelCuttingType.Side:
                        default:
                            break;
                    }
                    offsetBy = bevel.GetKerf(bevelCuttingType, configuration.CuttingOffset, cuttingAmperage, workDistance, configuration, out cuttingSpeed, out double calculatedOffset);
                    bevel.FeedRate = cuttingSpeed;
                    switch (bevelCuttingType)
                    {
                        case BevelCuttingType.Top:
                            bevel.TopOffsetValue = offsetBy;
                            break;
                        case BevelCuttingType.Bottom:
                            bevel.BottomOffsetValue = offsetBy;
                            break;
                        case BevelCuttingType.Side:
                        default:
                            break;
                    }
                    if (!(calculatedOffset > 0.0))
                    {
                        return null;
                    }
                    flag = true;
                    bool isConvertedToNormal = drawObjects[index].ShapeParam.IsConvertedToNormal;
                    bool isReplacementObject = drawObjects[index].ShapeParam.IsReplacementObject;
                    bool isLastCut = drawObjects[index].ShapeParam.IsLastCut;
                    bool offsetInside = offsetShape.OffsetInside;
                    if (offsetBy < 0.0)
                    {
                        offsetBy = 0.0 - offsetBy;
                        if (!hasRemoved)
                        {
                            hasRemoved = true;
                            offsetShape.OffsetInside = !offsetInside;
                        }
                    }
                    switch (drawObjects[index].ObjectType)
                    {
                        case CommonEnums.EShape.Curve:
                            {
                                CurveParameter shapeParam = (CurveParameter)drawObjects[index].ShapeParam;
                                shapeParam = OffsetHelper.OffsetCurve(shapeParam, offsetBy, offsetShape.OffsetInside, direction);
                                shapeParam.IsGenerated = drawObjects[index].ShapeParam.IsGenerated;
                                if (shapeParam.Radius > 0.0)
                                {
                                    drawObjects[index].ShapeParam = shapeParam;
                                    drawObjects[index].BevelOperationMode = CommonEnums.BevelOperationMode.Bevel;
                                    drawObjects[index].ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(bevel);
                                    drawObjects[index].ShapeParam.IsConvertedToNormal = isConvertedToNormal;
                                    drawObjects[index].ShapeParam.IsReplacementObject = isReplacementObject;
                                    drawObjects[index].ShapeParam.IsLastCut = isLastCut;
                                    break;
                                }
                                _ = referenceSegments[index].ShapeParam;
                                LineTool tangentLineAtBisectorAngle = ArcHelper.GetTangentLineAtBisectorAngle((CurveTool)referenceSegments[index]);
                                tangentLineAtBisectorAngle.FamilyId = referenceSegments[index].FamilyId;
                                AssignExistingObjectId(referenceSegments[index], tangentLineAtBisectorAngle);
                                drawObjects[index] = tangentLineAtBisectorAngle;
                                IDrawObject fourthSecondDrawObject = tangentLineAtBisectorAngle.Clone();
                                AssignExistingObjectId(tangentLineAtBisectorAngle, fourthSecondDrawObject);
                                referenceSegments[index] = fourthSecondDrawObject;
                                drawObjects[index].ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(bevel);
                                drawObjects[index].BevelOperationMode = CommonEnums.BevelOperationMode.Bevel;
                                drawObjects[index].ShapeParam.IsConvertedToNormal = isConvertedToNormal;
                                drawObjects[index].ShapeParam.IsReplacementObject = isReplacementObject;
                                drawObjects[index].ShapeParam.IsLastCut = isLastCut;
                                if (removedIndices.Contains(index))
                                {
                                    _ = removedIndices.Remove(index);
                                }
                                index--;
                                break;
                            }
                        case CommonEnums.EShape.Line:
                            drawObjects[index].ShapeParam = OffsetHelper.OffsetLine((LineParameter)drawObjects[index].ShapeParam, offsetBy, offsetShape.OffsetInside, closeShapeTool);
                            drawObjects[index].BevelOperationMode = CommonEnums.BevelOperationMode.Bevel;
                            drawObjects[index].ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(bevel);
                            drawObjects[index].ShapeParam.IsConvertedToNormal = isConvertedToNormal;
                            drawObjects[index].ShapeParam.IsReplacementObject = isReplacementObject;
                            drawObjects[index].ShapeParam.IsLastCut = isLastCut;
                            drawObjects[index] = OneBlastingHelper.ExtendToNeighbourLines(drawObjects[index], referenceSegments);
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
            }
            if ((bevelCuttingType == BevelCuttingType.Top && closeShape.IsOuterShape) || (bevelCuttingType == BevelCuttingType.Bottom && !closeShape.IsOuterShape))
            {
                removedIndices.Reverse();
                foreach (int item in removedIndices)
                {
                    drawObjects.RemoveAt(item);
                    referenceSegments.RemoveAt(item);
                }
            }
            if (drawObjects.Count < 2)
            {
                return null;
            }
            if (drawObjects.Count == 2)
            {
                IDrawObject thirdDrawObject = drawObjects[0];
                IDrawObject fourthDrawObject = drawObjects[1];
                if (thirdDrawObject.ObjectType == CommonEnums.EShape.Line && fourthDrawObject.ObjectType == CommonEnums.EShape.Line)
                {
                    return null;
                }
            }
            _ = drawObjects.RemoveAll(fifthDrawObject => fifthDrawObject == null);
            thirdDrawObjects = [];
            if (drawObjects.Count == 1)
            {
                thirdDrawObjects.AddRange(drawObjects);
                if (thirdDrawObjects != null && thirdDrawObjects.Count != 0)
                {
                    IDrawObject? otherFirstDrawObject = closeShape.CloseShapeParam.DrawingObjects.FirstOrDefault(fifthDrawObject => fifthDrawObject.Id == thirdDrawObjects.First().Id);
                    if (otherFirstDrawObject != null)
                    {
                        OrderShape(otherFirstDrawObject, thirdDrawObjects.First());
                    }
                    for (int sourceIndex = 0; sourceIndex < thirdDrawObjects.Count; sourceIndex++)
                    {
                        IDrawObject thirdFirstDrawObject = thirdDrawObjects[sourceIndex];
                        if (thirdFirstDrawObject.ObjectType == CommonEnums.EShape.Curve)
                        {
                            CurveParameter curveParameter = (CurveParameter)thirdFirstDrawObject.ShapeParam;
                            if (curveParameter.Direction == CommonEnums.EArc3PDirection.kCW)
                            {
                                curveParameter.ChangeParameterOrder();
                            }
                            ArcTool otherArcTool = ArcHelper.ConvertCurveToArc((CurveTool)thirdFirstDrawObject);
                            AssignExistingObjectId(thirdFirstDrawObject, otherArcTool);
                            thirdDrawObjects[sourceIndex] = otherArcTool;
                        }
                    }
                    if (flag)
                    {
                        switch (bevelCuttingType)
                        {
                            case BevelCuttingType.Top:
                                closeShape.IsTopBevelDirty = true;
                                isTopBevelDirty = true;
                                break;
                            case BevelCuttingType.Bottom:
                                closeShape.IsBottomBevelDirty = true;
                                isBottomBevelDirty = true;
                                break;
                            case BevelCuttingType.Side:
                            default:
                                break;
                        }
                    }
                    using (List<IDrawObject>.Enumerator enumerator = thirdDrawObjects.GetEnumerator())
                    {
                        while (enumerator.MoveNext())
                        {
                            Func<KeyValuePair<string, string>, bool>? func = null;
                            IDrawObject sixthDrawObject = enumerator.Current;
                            func = keyValuePair => keyValuePair.Value == sixthDrawObject.Id;
                            KeyValuePair<string, string> entry = dictionary.FirstOrDefault(func);
                            if (entry.Key == null)
                            {
                                continue;
                            }
                            IDrawObject? seventhDrawObject = closeShape.CloseShapeParam.DrawingObjects.FirstOrDefault(fifthDrawObject => fifthDrawObject.Id == entry.Key);
                            if (seventhDrawObject == null)
                            {
                                continue;
                            }
                            switch (bevelCuttingType)
                            {
                                case BevelCuttingType.Top:
                                    if (flag && seventhDrawObject.ShapeParam.Bevel != null)
                                    {
                                        seventhDrawObject.ShapeParam.Bevel.OffsetTopBevel = false;
                                    }
                                    seventhDrawObject.BevelObjects.TopBevelObject = sixthDrawObject;
                                    break;
                                case BevelCuttingType.Bottom:
                                    if (flag && seventhDrawObject.ShapeParam.Bevel != null)
                                    {
                                        seventhDrawObject.ShapeParam.Bevel.OffsetBottomBevel = false;
                                    }
                                    seventhDrawObject.BevelObjects.BottomBevelObject = sixthDrawObject;
                                    break;
                                case BevelCuttingType.Side:
                                default:
                                    break;
                            }
                        }
                    }
                    return closeShape.CloseShapeParam.DrawingObjects;
                }
                return null;
            }
            if (isUniform && flag)
            {
                IDrawObject? eighthDrawObject = null;
                List<IDrawObject>? fourthDrawObjects = null;
                bool useInternalJoin = !closeShape.IsOuterShape;
                IDrawObject? ninthDrawObject = referenceSegments.FirstOrDefault(fifthDrawObject => fifthDrawObject.ShapeParam.Bevel != null);
                if (ninthDrawObject == null)
                {
                    return null;
                }
                IBevel? otherBevel = ninthDrawObject.ShapeParam.Bevel
                    ?? throw new InvalidOperationException("A bevel shape must keep its bevel parameters.");
                double kerf = otherBevel.GetKerf(bevelCuttingType, configuration.CuttingOffset, cuttingAmperage, workDistance, configuration, out cuttingSpeed, out double otherCalculatedOffset);
                for (int edgeIndex = 0; edgeIndex < drawObjects.Count; edgeIndex++)
                {
                    int nextEdgeIndex = (edgeIndex + 1) % drawObjects.Count;
                    IDrawObject fourthFirstDrawObject = drawObjects[edgeIndex];
                    IDrawObject tenthDrawObject = drawObjects[nextEdgeIndex];
                    if (otherCalculatedOffset <= 0.0)
                    {
                        continue;
                    }
                    if (fourthFirstDrawObject.ObjectType == CommonEnums.EShape.Line && tenthDrawObject.ObjectType == CommonEnums.EShape.Line)
                    {
                        LineTool line = fourthFirstDrawObject.Clone() as LineTool
                            ?? throw new InvalidOperationException("A line object must clone as a line.");
                        AssignExistingObjectId(fourthFirstDrawObject, line);
                        LineTool otherLine = tenthDrawObject.Clone() as LineTool
                            ?? throw new InvalidOperationException("A line object must clone as a line.");
                        AssignExistingObjectId(tenthDrawObject, otherLine);
                        LineParameter lineParameter = (LineParameter)referenceSegments[edgeIndex].ShapeParam;
                        fourthDrawObjects = MeetBevelLines(line, otherLine, kerf, useInternalJoin, lineParameter.EndPoint, direction);
                    }
                    else if (fourthFirstDrawObject.ObjectType == CommonEnums.EShape.Line && tenthDrawObject.ObjectType == CommonEnums.EShape.Curve)
                    {
                        LineTool thirdLine = fourthFirstDrawObject.Clone() as LineTool
                            ?? throw new InvalidOperationException("A line object must clone as a line.");
                        AssignExistingObjectId(fourthFirstDrawObject, thirdLine);
                        CurveTool curve = tenthDrawObject.Clone() as CurveTool
                            ?? throw new InvalidOperationException("A curve object must clone as a curve.");
                        AssignExistingObjectId(tenthDrawObject, curve);
                        LineParameter otherLineParameter = (LineParameter)referenceSegments[edgeIndex].ShapeParam;
                        fourthDrawObjects = MeetBevelLineCurve(thirdLine, curve, kerf, useInternalJoin, otherLineParameter.EndPoint, direction);
                    }
                    else if (fourthFirstDrawObject.ObjectType == CommonEnums.EShape.Curve && tenthDrawObject.ObjectType == CommonEnums.EShape.Line)
                    {
                        CurveTool otherCurveTool = fourthFirstDrawObject.Clone() as CurveTool
                            ?? throw new InvalidOperationException("A curve object must clone as a curve.");
                        AssignExistingObjectId(fourthFirstDrawObject, otherCurveTool);
                        LineTool fourthLine = tenthDrawObject.Clone() as LineTool
                            ?? throw new InvalidOperationException("A line object must clone as a line.");
                        AssignExistingObjectId(tenthDrawObject, fourthLine);
                        CurveParameter otherCurveParameter = (CurveParameter)referenceSegments[edgeIndex].ShapeParam;
                        fourthDrawObjects = MeetBevelCurveLine(eighthDrawObject as CurveTool ?? otherCurveTool, fourthLine, kerf, useInternalJoin, otherCurveParameter.EndPoint, direction);
                    }
                    else if (fourthFirstDrawObject.ObjectType == CommonEnums.EShape.Curve && tenthDrawObject.ObjectType == CommonEnums.EShape.Curve)
                    {
                        CurveTool otherCurve = fourthFirstDrawObject.Clone() as CurveTool
                            ?? throw new InvalidOperationException("A curve object must clone as a curve.");
                        AssignExistingObjectId(fourthFirstDrawObject, otherCurve);
                        CurveTool thirdCurve = tenthDrawObject.Clone() as CurveTool
                            ?? throw new InvalidOperationException("A curve object must clone as a curve.");
                        AssignExistingObjectId(tenthDrawObject, thirdCurve);
                        CurveParameter thirdCurveParameter = (CurveParameter)referenceSegments[edgeIndex].ShapeParam;
                        fourthDrawObjects = MeetBevelCurveCurve(otherCurve, thirdCurve, kerf, useInternalJoin, thirdCurveParameter.EndPoint, direction);
                    }
                    else if (fourthFirstDrawObject.ObjectType == CommonEnums.EShape.Circle && tenthDrawObject.ObjectType == CommonEnums.EShape.Circle)
                    {
                        fourthDrawObjects ??= [];
                        fourthDrawObjects.Add(fourthFirstDrawObject);
                        fourthDrawObjects.Add(tenthDrawObject);
                    }
                    if (!fourthDrawObjects.IsNullOrEmpty())
                    {
                        for (int headIndex = 0; headIndex < fourthDrawObjects.Count; headIndex++)
                        {
                            IDrawObject eleventhDrawObject = fourthDrawObjects[headIndex];
                            if (eleventhDrawObject.ShapeParam.Bevel == null)
                            {
                                eleventhDrawObject.ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(otherBevel);
                            }
                        }
                        if (edgeIndex > 0)
                        {
                            IDrawObject previousDrawObject = eighthDrawObject
                                ?? throw new InvalidOperationException("The previous offset segment must exist.");
                            UnitPoint[] array = fourthDrawObjects[0].ShapeParam.Points;
                            if (fourthFirstDrawObject is { ObjectType: CommonEnums.EShape.Curve, ShapeParam: CurveParameter { Direction: CommonEnums.EArc3PDirection.kCW } })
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
                            fourthDrawObjects[0].ShapeParam.Points = array;
                        }
                        if (fourthDrawObjects.Count == 2)
                        {
                            thirdDrawObjects.Add(fourthDrawObjects[0]);
                        }
                        else if (fourthDrawObjects.Count > 2)
                        {
                            for (int copyIndex = 0; copyIndex < fourthDrawObjects.Count - 1; copyIndex++)
                            {
                                thirdDrawObjects.Add(fourthDrawObjects[copyIndex]);
                            }
                        }
                        eighthDrawObject = fourthDrawObjects.Last();
                        if (nextEdgeIndex == 0)
                        {
                            IDrawObject twelfthDrawObject = thirdDrawObjects.First();
                            UnitPoint[] points = twelfthDrawObject.ShapeParam.Points;
                            if (twelfthDrawObject is { ObjectType: CommonEnums.EShape.Curve, ShapeParam: CurveParameter { Direction: CommonEnums.EArc3PDirection.kCW } })
                            {
                                points =
                                [
                                    eighthDrawObject.ShapeParam.Points[2],
                                    points[1],
                                    points[0]
                                ];
                            }
                            else
                            {
                                ref UnitPoint otherReference = ref points[0];
                                otherReference = eighthDrawObject.ShapeParam.Points[0];
                            }
                            twelfthDrawObject.ShapeParam.Points = points;
                        }
                        continue;
                    }
                    return null;
                }
                ResolveLoops(ref thirdDrawObjects);
                if (thirdDrawObjects != null && thirdDrawObjects.Count > 0)
                {
                    otherBevel = null;
                    ninthDrawObject = thirdDrawObjects.FirstOrDefault(fifthDrawObject => fifthDrawObject.ShapeParam.Bevel != null);
                    if (ninthDrawObject != null)
                    {
                        otherBevel = ninthDrawObject.ShapeParam.Bevel;
                    }
                    foreach (IDrawObject offsetEdge in thirdDrawObjects)
                    {
                        if (offsetEdge.ShapeParam.Bevel == null)
                        {
                            offsetEdge.ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(otherBevel);
                        }
                    }
                }
            }
            else
            {
                bool shouldRestart = false;
                if (resolveLoops)
                {
                    IDrawObject? drawObject19 = null;
                    List<IDrawObject>? joinedEdges = null;
                    bool otherUseInternalJoin = !closeShape.IsOuterShape;
                    for (int pairIndex = 0; pairIndex < drawObjects.Count; pairIndex++)
                    {
                        int adjacentIndex = (pairIndex + 1) % drawObjects.Count;
                        IDrawObject drawObject20 = drawObjects[pairIndex];
                        IDrawObject drawObject21 = drawObjects[adjacentIndex];
                        if (drawObject20.ShapeParam.HasBevel(bevelCuttingType) && drawObject21.ShapeParam.HasBevel(bevelCuttingType))
                        {
                            if (!BevelShapeHelper.HaveSameBevelAngleAndHeight(bevelCuttingType, drawObject20, drawObject21))
                            {
                                drawObject19 = null;
                                thirdDrawObjects.Add(drawObject20);
                                continue;
                            }
                            IBevel secondBevel = drawObject20.ShapeParam.Bevel;
                            double otherKerf = secondBevel.GetKerf(bevelCuttingType, configuration.CuttingOffset, cuttingAmperage, workDistance, configuration, out cuttingSpeed, out double secondCalculatedOffset);
                            if (secondCalculatedOffset <= 0.0)
                            {
                                drawObject19 = null;
                                thirdDrawObjects.Add(drawObject20);
                                continue;
                            }
                            if (drawObject20.ObjectType == CommonEnums.EShape.Line && drawObject21.ObjectType == CommonEnums.EShape.Line)
                            {
                                LineTool lineTool = drawObject20.Clone() as LineTool
                                    ?? throw new InvalidOperationException("A line object must clone as a line.");
                                AssignExistingObjectId(drawObject20, lineTool);
                                LineTool otherLineTool = drawObject21.Clone() as LineTool
                                    ?? throw new InvalidOperationException("A line object must clone as a line.");
                                AssignExistingObjectId(drawObject21, otherLineTool);
                                LineParameter thirdLineParameter = (LineParameter)referenceSegments[pairIndex].ShapeParam;
                                joinedEdges = MeetBevelLines(lineTool, otherLineTool, otherKerf, otherUseInternalJoin, thirdLineParameter.EndPoint, direction);
                            }
                            else if (drawObject20.ObjectType == CommonEnums.EShape.Line && drawObject21.ObjectType == CommonEnums.EShape.Curve)
                            {
                                LineTool secondLineTool = drawObject20.Clone() as LineTool
                                    ?? throw new InvalidOperationException("A line object must clone as a line.");
                                AssignExistingObjectId(drawObject20, secondLineTool);
                                CurveTool fourthCurve = drawObject21.Clone() as CurveTool
                                    ?? throw new InvalidOperationException("A curve object must clone as a curve.");
                                AssignExistingObjectId(drawObject21, fourthCurve);
                                LineParameter fourthLineParameter = (LineParameter)referenceSegments[pairIndex].ShapeParam;
                                joinedEdges = MeetBevelLineCurve(secondLineTool, fourthCurve, otherKerf, otherUseInternalJoin, fourthLineParameter.EndPoint, direction);
                            }
                            else if (drawObject20.ObjectType == CommonEnums.EShape.Curve && drawObject21.ObjectType == CommonEnums.EShape.Line)
                            {
                                CurveTool secondCurveTool = drawObject20.Clone() as CurveTool
                                    ?? throw new InvalidOperationException("A curve object must clone as a curve.");
                                AssignExistingObjectId(drawObject20, secondCurveTool);
                                LineTool thirdLineTool = drawObject21.Clone() as LineTool
                                    ?? throw new InvalidOperationException("A line object must clone as a line.");
                                AssignExistingObjectId(drawObject21, thirdLineTool);
                                CurveParameter fourthCurveParameter = (CurveParameter)referenceSegments[pairIndex].ShapeParam;
                                joinedEdges = MeetBevelCurveLine(drawObject19 as CurveTool ?? secondCurveTool, thirdLineTool, otherKerf, otherUseInternalJoin, fourthCurveParameter.EndPoint, direction);
                            }
                            else if (drawObject20.ObjectType == CommonEnums.EShape.Curve && drawObject21.ObjectType == CommonEnums.EShape.Curve)
                            {
                                CurveTool thirdCurveTool = drawObject20.Clone() as CurveTool
                                    ?? throw new InvalidOperationException("A curve object must clone as a curve.");
                                AssignExistingObjectId(drawObject20, thirdCurveTool);
                                CurveTool fourthCurveTool = drawObject21.Clone() as CurveTool
                                    ?? throw new InvalidOperationException("A curve object must clone as a curve.");
                                AssignExistingObjectId(drawObject21, fourthCurveTool);
                                CurveParameter secondCurveParameter = (CurveParameter)referenceSegments[pairIndex].ShapeParam;
                                joinedEdges = MeetBevelCurveCurve(thirdCurveTool, fourthCurveTool, otherKerf, otherUseInternalJoin, secondCurveParameter.EndPoint, direction);
                            }
                            else if (drawObject20.ObjectType == CommonEnums.EShape.Circle && drawObject21.ObjectType == CommonEnums.EShape.Circle)
                            {
                                joinedEdges ??= [];
                                joinedEdges.Add(drawObject20);
                                joinedEdges.Add(drawObject21);
                            }
                            if (joinedEdges.IsNullOrEmpty())
                            {
                                drawObject19 = null;
                                thirdDrawObjects.Add(drawObject20);
                                continue;
                            }
                            shouldRestart = true;
                            _ = thirdDrawObjects.Remove(drawObject20);
                            for (int joinedIndex = 0; joinedIndex < joinedEdges.Count; joinedIndex++)
                            {
                                IDrawObject drawObject22 = joinedEdges[joinedIndex];
                                if (drawObject22.ShapeParam.Bevel == null)
                                {
                                    drawObject22.ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(secondBevel);
                                }
                            }
                            if (pairIndex > 0 && drawObject19 != null)
                            {
                                UnitPoint[] otherPoints = joinedEdges[0].ShapeParam.Points;
                                if (drawObject20 is { ObjectType: CommonEnums.EShape.Curve, ShapeParam: CurveParameter { Direction: CommonEnums.EArc3PDirection.kCW } })
                                {
                                    otherPoints =
                                    [
                                        drawObject19.ShapeParam.Points[2],
                                        otherPoints[1],
                                        otherPoints[0]
                                    ];
                                }
                                else
                                {
                                    ref UnitPoint secondReference = ref otherPoints[0];
                                    secondReference = drawObject19.ShapeParam.Points[0];
                                }
                                joinedEdges[0].ShapeParam.Points = otherPoints;
                            }
                            if (joinedEdges.Count == 2)
                            {
                                thirdDrawObjects.Add(joinedEdges[0]);
                            }
                            else if (joinedEdges.Count > 2)
                            {
                                for (int appendIndex = 0; appendIndex < joinedEdges.Count - 1; appendIndex++)
                                {
                                    thirdDrawObjects.Add(joinedEdges[appendIndex]);
                                }
                            }
                            drawObject19 = joinedEdges.Last();
                            if (adjacentIndex == 0)
                            {
                                IDrawObject drawObject23 = thirdDrawObjects.First();
                                UnitPoint[] thirdPoints = drawObject23.ShapeParam.Points;
                                if (drawObject23 is { ObjectType: CommonEnums.EShape.Curve, ShapeParam: CurveParameter { Direction: CommonEnums.EArc3PDirection.kCW } })
                                {
                                    thirdPoints =
                                    [
                                        drawObject19.ShapeParam.Points[2],
                                        thirdPoints[1],
                                        thirdPoints[0]
                                    ];
                                }
                                else
                                {
                                    ref UnitPoint thirdReference = ref thirdPoints[0];
                                    thirdReference = drawObject19.ShapeParam.Points[0];
                                }
                                drawObject23.ShapeParam.Points = thirdPoints;
                            }
                        }
                        else
                        {
                            drawObject19 = null;
                            thirdDrawObjects.Add(drawObject20);
                        }
                    }
                }
                else
                {
                    thirdDrawObjects.AddRange(drawObjects);
                }
                _ = thirdDrawObjects.RemoveAll(fifthDrawObject => fifthDrawObject.BevelOperationMode == CommonEnums.BevelOperationMode.Normal);
                if (shouldRestart)
                {
                    ResolveLoops(ref thirdDrawObjects);
                }
            }
            if (thirdDrawObjects.IsNullOrEmpty())
            {
                return null;
            }
            direction = GetDirection(thirdDrawObjects);
            thirdDrawObjects = !closeShape.IsOuterShape
                ? ArrangeShapesInContinuousOrder(thirdDrawObjects, CommonEnums.EArc3PDirection.kCCW, keepIds: true)
                : ArrangeShapesInContinuousOrder(thirdDrawObjects, CommonEnums.EArc3PDirection.kCW, keepIds: true);
            for (int resultIndex = 0; resultIndex < thirdDrawObjects.Count; resultIndex++)
            {
                IDrawObject drawObject24 = thirdDrawObjects[resultIndex];
                if (drawObject24.ObjectType == CommonEnums.EShape.Curve)
                {
                    ArcTool secondArcTool = ArcHelper.ConvertCurveToArc((CurveTool)drawObject24);
                    AssignExistingObjectId(drawObject24, secondArcTool);
                    thirdDrawObjects[resultIndex] = secondArcTool;
                }
            }
            if (flag)
            {
                switch (bevelCuttingType)
                {
                    case BevelCuttingType.Top:
                        closeShape.IsTopBevelDirty = true;
                        isTopBevelDirty = true;
                        break;
                    case BevelCuttingType.Bottom:
                        closeShape.IsBottomBevelDirty = true;
                        isBottomBevelDirty = true;
                        break;
                    case BevelCuttingType.Side:
                    default:
                        break;
                }
            }
            foreach (IDrawObject drawingObject in closeShape.CloseShapeParam.DrawingObjects)
            {
                if (drawingObject.BevelObjects != null)
                {
                    switch (bevelCuttingType)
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
            otherDrawObject = null;
            list = [];
            for (int bevelIndex = 0; bevelIndex < thirdDrawObjects.Count; bevelIndex++)
            {
                IDrawObject drawObject3 = thirdDrawObjects[bevelIndex];
                if (drawObject3 == null)
                {
                    continue;
                }
                if (drawObject3.ShapeParam.IsGeneratedObject())
                {
                    list.Add(drawObject3);
                }
                KeyValuePair<string, string> otherEntry = dictionary.FirstOrDefault(keyValuePair => keyValuePair.Value == drawObject3.Id);
                if (otherEntry.Key == null)
                {
                    if (!list.Exists(fifthDrawObject => fifthDrawObject == drawObject3))
                    {
                        list.Add(drawObject3);
                    }
                    continue;
                }
                IDrawObject? drawObject25 = closeShape.CloseShapeParam.DrawingObjects.FirstOrDefault(fifthDrawObject => fifthDrawObject.Id == otherEntry.Key);
                if (drawObject25 == null)
                {
                    continue;
                }
                drawObject ??= drawObject25;
                if (otherDrawObject == null && drawObject != drawObject25)
                {
                    otherDrawObject = drawObject25;
                    if (list.Count > 0)
                    {
                        switch (bevelCuttingType)
                        {
                            case BevelCuttingType.Top:
                                if (drawObject.BevelObjects.TopBevelAttachedObjects == null)
                                {
                                    drawObject.BevelObjects.TopBevelAttachedObjects = [];
                                }
                                drawObject.BevelObjects.TopBevelAttachedObjects.AddRange([.. list]);
                                if (otherDrawObject.BevelObjects.TopBevelAttachedObjects == null)
                                {
                                    otherDrawObject.BevelObjects.TopBevelAttachedObjects = [];
                                }
                                otherDrawObject.BevelObjects.TopBevelAttachedObjects.AddRange([.. list]);
                                break;
                            case BevelCuttingType.Bottom:
                                if (drawObject.BevelObjects.BottomBevelAttachedObjects == null)
                                {
                                    drawObject.BevelObjects.BottomBevelAttachedObjects = [];
                                }
                                drawObject.BevelObjects.BottomBevelAttachedObjects.AddRange([.. list]);
                                if (otherDrawObject.BevelObjects.BottomBevelAttachedObjects == null)
                                {
                                    otherDrawObject.BevelObjects.BottomBevelAttachedObjects = [];
                                }
                                otherDrawObject.BevelObjects.BottomBevelAttachedObjects.AddRange([.. list]);
                                break;
                            case BevelCuttingType.Side:
                            default:
                                break;
                        }
                    }
                    drawObject = otherDrawObject;
                    otherDrawObject = null;
                    list.Clear();
                }
                switch (bevelCuttingType)
                {
                    case BevelCuttingType.Top:
                        if (flag && drawObject25.ShapeParam.Bevel != null)
                        {
                            drawObject25.ShapeParam.Bevel.OffsetTopBevel = false;
                        }
                        drawObject25.BevelObjects.TopBevelObject = drawObject3;
                        break;
                    case BevelCuttingType.Bottom:
                        if (flag && drawObject25.ShapeParam.Bevel != null)
                        {
                            drawObject25.ShapeParam.Bevel.OffsetBottomBevel = false;
                        }
                        drawObject25.BevelObjects.BottomBevelObject = drawObject3;
                        break;
                    case BevelCuttingType.Side:
                    default:
                        break;
                }
            }
            if (list.Count > 0)
            {
                switch (bevelCuttingType)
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
                        if (otherDrawObject != null)
                        {
                            if (otherDrawObject.BevelObjects.TopBevelAttachedObjects == null)
                            {
                                otherDrawObject.BevelObjects.TopBevelAttachedObjects = [];
                            }
                            otherDrawObject.BevelObjects.TopBevelAttachedObjects.AddRange([.. list]);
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
                        if (otherDrawObject != null)
                        {
                            if (otherDrawObject.BevelObjects.BottomBevelAttachedObjects == null)
                            {
                                otherDrawObject.BevelObjects.BottomBevelAttachedObjects = [];
                            }
                            otherDrawObject.BevelObjects.BottomBevelAttachedObjects.AddRange([.. list]);
                        }
                        break;
                    case BevelCuttingType.Side:
                    default:
                        break;
                }
            }
            return closeShape.CloseShapeParam.DrawingObjects;
        }

        public static List<IDrawObject> MeetBevelLines(LineTool firstLine, LineTool secondLine, double length, bool useInternalJoin, UnitPoint endPoint, CommonEnums.EArc3PDirection eArc3PDirection0)
        {
            List<IDrawObject> list = [];
            ArgumentNullException.ThrowIfNull(firstLine);
            ArgumentNullException.ThrowIfNull(secondLine);
            if (firstLine.LineParam.EndPoint.IsConnected(secondLine.LineParam.StartPoint, CommonConstants.MeetTolerance))
            {
                firstLine.LineParam.EndPoint = secondLine.LineParam.StartPoint;
                list.Add(firstLine);
                list.Add(secondLine);
                return list;
            }
            UnitPoint otherUnitPoint = UnitPoint.Empty;
            if (LineHelper.LinesIntersect(firstLine.LineParam.StartPoint, firstLine.LineParam.EndPoint, secondLine.LineParam.StartPoint, secondLine.LineParam.EndPoint, ref otherUnitPoint, requireOnFirst: true, requireOnSecond: true))
            {
                bool flag = LineHelper.IsPointInLine(firstLine.LineParam.StartPoint, firstLine.LineParam.EndPoint, otherUnitPoint, CommonConstants.PointTolerance);
                bool isPointInLine = LineHelper.IsPointInLine(secondLine.LineParam.StartPoint, secondLine.LineParam.EndPoint, otherUnitPoint, CommonConstants.PointTolerance);
                if (flag && isPointInLine)
                {
                    firstLine.LineParam.EndPoint = otherUnitPoint;
                    secondLine.LineParam.StartPoint = otherUnitPoint;
                    _ = firstLine.BevelOperationMode;
                    if (firstLine.BevelOperationMode == CommonEnums.BevelOperationMode.Normal)
                    {
                        firstLine.LineParam.Bevel = null;
                        firstLine.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    }
                    _ = secondLine.BevelOperationMode;
                    if (secondLine.BevelOperationMode == CommonEnums.BevelOperationMode.Normal)
                    {
                        secondLine.LineParam.Bevel = null;
                        secondLine.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    }
                    list.Add(firstLine);
                    list.Add(secondLine);
                }
                else if (flag)
                {
                    IDrawObject drawObject = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(firstLine.LineParam.EndPoint, secondLine.LineParam.StartPoint));
                    drawObject.ShapeParam.Bevel = null;
                    drawObject.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    list.Add(firstLine);
                    list.Add(drawObject);
                    list.Add(secondLine);
                }
                else if (isPointInLine)
                {
                    IDrawObject shape = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(firstLine.LineParam.EndPoint, secondLine.LineParam.StartPoint));
                    shape.ShapeParam.Bevel = null;
                    shape.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    list.Add(firstLine);
                    list.Add(shape);
                    list.Add(secondLine);
                }
                else
                {
                    UnitPoint unitPoint = ShapeOffsetHelper.FindOffsetCenterPoint(firstLine, secondLine, length, useInternalJoin, endPoint, eArc3PDirection0);
                    CurveParameter curveParameter = new(firstLine.LineParam.EndPoint, unitPoint, secondLine.LineParam.StartPoint)
                    {
                        IsGenerated = true
                    };
                    CurveParameter shapeParam = curveParameter;
                    if (!shapeParam.CenterPoint.IsNaN && shapeParam.ArcCenter.EqualsInPrecision(unitPoint, CommonConstants.ArrangeTolerance))
                    {
                        IDrawObject otherShape = ShapeFactory.CreateShape(CommonEnums.EShape.Curve, shapeParam);
                        otherShape.ShapeParam.Bevel = null;
                        otherShape.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                        list.Add(firstLine);
                        list.Add(otherShape);
                        list.Add(secondLine);
                    }
                    else
                    {
                        IDrawObject thirdShape = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(firstLine.LineParam.EndPoint, secondLine.LineParam.StartPoint));
                        thirdShape.ShapeParam.IsGenerated = true;
                        thirdShape.ShapeParam.Bevel = null;
                        thirdShape.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                        list.Add(firstLine);
                        list.Add(thirdShape);
                        list.Add(secondLine);
                    }
                }
            }
            else
            {
                UnitPoint thirdUnitPoint = ShapeOffsetHelper.FindOffsetCenterPoint(firstLine, secondLine, length, useInternalJoin, endPoint, eArc3PDirection0);
                CurveParameter otherCurveParameter = new(firstLine.LineParam.EndPoint, thirdUnitPoint, secondLine.LineParam.StartPoint)
                {
                    IsGenerated = true
                };
                CurveParameter otherShapeParam = otherCurveParameter;
                if (!otherShapeParam.CenterPoint.IsNaN && otherShapeParam.ArcCenter.EqualsInPrecision(thirdUnitPoint, CommonConstants.ArrangeTolerance))
                {
                    IDrawObject fourthShape = ShapeFactory.CreateShape(CommonEnums.EShape.Curve, otherShapeParam);
                    fourthShape.ShapeParam.Bevel = null;
                    fourthShape.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    list.Add(firstLine);
                    list.Add(fourthShape);
                    list.Add(secondLine);
                }
                else
                {
                    IDrawObject otherDrawObject = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(firstLine.LineParam.EndPoint, secondLine.LineParam.StartPoint));
                    otherDrawObject.ShapeParam.IsGenerated = true;
                    otherDrawObject.ShapeParam.Bevel = null;
                    otherDrawObject.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    list.Add(firstLine);
                    list.Add(otherDrawObject);
                    list.Add(secondLine);
                }
            }
            return list;
        }

        public static List<IDrawObject> MeetBevelLineCurve(LineTool line, CurveTool curve, double length, bool useInternalJoin, UnitPoint endPoint, CommonEnums.EArc3PDirection eArc3PDirection0)
        {
            List<IDrawObject> list = [];
            ArgumentNullException.ThrowIfNull(line);
            ArgumentNullException.ThrowIfNull(curve);
            if (line.LineParam.EndPoint.IsConnected(curve.CurveParam.StartPoint, CommonConstants.MeetTolerance))
            {
                line.LineParam.EndPoint = curve.CurveParam.StartPoint;
                list.Add(line);
                list.Add(curve);
                return list;
            }
            double firstX = 0.0;
            double firstY = 0.0;
            double secondX = 0.0;
            double secondY = 0.0;
            int num = CircleHelper.FindLineCircleIntersections(curve.CurveParam.CenterPoint.X, curve.CurveParam.CenterPoint.Y, curve.CurveParam.Radius, line.LineParam.StartPoint.X, line.LineParam.StartPoint.Y, line.LineParam.EndPoint.X, line.LineParam.EndPoint.Y, ref firstX, ref firstY, ref secondX, ref secondY);
            if (num == 0)
            {
                LineTool lineSegmentFragmentFromCurve = GetLineSegmentFragmentFromCurve(curve, atStart: true);
                UnitPoint unitPoint = ShapeOffsetHelper.FindOffsetCenterPoint(line, lineSegmentFragmentFromCurve, length, useInternalJoin, endPoint, eArc3PDirection0);
                CurveParameter curveParameter = new(line.LineParam.EndPoint, unitPoint, curve.CurveParam.StartPoint)
                {
                    IsGenerated = true
                };
                CurveParameter shapeParam = curveParameter;
                if (!shapeParam.CenterPoint.IsNaN && shapeParam.ArcCenter.EqualsInPrecision(unitPoint, CommonConstants.ArrangeTolerance))
                {
                    IDrawObject drawObject = ShapeFactory.CreateShape(CommonEnums.EShape.Curve, shapeParam);
                    drawObject.ShapeParam.Bevel = null;
                    drawObject.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    list.Add(line);
                    list.Add(drawObject);
                    list.Add(curve);
                }
                else
                {
                    IDrawObject shape = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(line.LineParam.EndPoint, lineSegmentFragmentFromCurve.LineParam.StartPoint));
                    shape.ShapeParam.Bevel = null;
                    shape.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    shape.ShapeParam.IsGenerated = true;
                    list.Add(line);
                    list.Add(shape);
                    list.Add(curve);
                }
            }
            else
            {
                UnitPoint otherUnitPoint = new(firstX, firstY);
                UnitPoint secondUnitPoint = new(secondX, secondY);
                if (num == 2)
                {
                    otherUnitPoint = SelectLineAndArcIntersectionPointExtended(line, curve, otherUnitPoint, secondUnitPoint, preferFirst: true);
                }
                bool flag = LineHelper.IsPointInLine(line.LineParam.StartPoint, line.LineParam.EndPoint, otherUnitPoint, CommonConstants.PointTolerance);
                bool isPointOnCurve;
                if ((isPointOnCurve = ArcHelper.IsPointOnCurve(curve.CurveParam, otherUnitPoint, CommonConstants.LineIntersectionTolerance)) && flag)
                {
                    line.LineParam.EndPoint = otherUnitPoint;
                    curve.CurveParam.StartPoint = otherUnitPoint;
                    if (line.BevelOperationMode == CommonEnums.BevelOperationMode.Normal)
                    {
                        line.ShapeParam.Bevel = null;
                        line.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    }
                    if (curve.BevelOperationMode == CommonEnums.BevelOperationMode.Normal)
                    {
                        curve.ShapeParam.Bevel = null;
                        curve.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    }
                    list.Add(line);
                    list.Add(curve);
                }
                else if (isPointOnCurve)
                {
                    IDrawObject otherShape = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(line.LineParam.EndPoint, curve.CurveParam.StartPoint));
                    otherShape.ShapeParam.Bevel = null;
                    otherShape.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    otherShape.ShapeParam.IsGenerated = true;
                    list.Add(line);
                    list.Add(otherShape);
                    list.Add(curve);
                }
                else if (flag)
                {
                    IDrawObject thirdShape = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(line.LineParam.EndPoint, curve.CurveParam.StartPoint));
                    thirdShape.ShapeParam.IsGenerated = true;
                    thirdShape.ShapeParam.Bevel = null;
                    thirdShape.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    list.Add(line);
                    list.Add(thirdShape);
                    list.Add(curve);
                }
                else
                {
                    LineTool otherLineSegmentFragmentFromCurve = GetLineSegmentFragmentFromCurve(curve, atStart: true);
                    UnitPoint thirdUnitPoint = ShapeOffsetHelper.FindOffsetCenterPoint(line, otherLineSegmentFragmentFromCurve, length, useInternalJoin, endPoint, eArc3PDirection0);
                    CurveParameter otherCurveParameter = new(line.LineParam.EndPoint, thirdUnitPoint, curve.CurveParam.StartPoint)
                    {
                        IsGenerated = true
                    };
                    CurveParameter otherShapeParam = otherCurveParameter;
                    if (!otherShapeParam.CenterPoint.IsNaN && otherShapeParam.ArcCenter.EqualsInPrecision(thirdUnitPoint, CommonConstants.ArrangeTolerance))
                    {
                        IDrawObject fourthShape = ShapeFactory.CreateShape(CommonEnums.EShape.Curve, otherShapeParam);
                        fourthShape.ShapeParam.Bevel = null;
                        fourthShape.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                        list.Add(line);
                        list.Add(fourthShape);
                        list.Add(curve);
                    }
                    else
                    {
                        IDrawObject otherDrawObject = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(line.LineParam.EndPoint, curve.CurveParam.StartPoint));
                        otherDrawObject.ShapeParam.Bevel = null;
                        otherDrawObject.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                        otherDrawObject.ShapeParam.IsGenerated = true;
                        list.Add(line);
                        list.Add(otherDrawObject);
                        list.Add(curve);
                    }
                }
            }
            return list;
        }

        public static List<IDrawObject> MeetBevelCurveLine(CurveTool curve, LineTool line, double length, bool useInternalJoin, UnitPoint endPoint, CommonEnums.EArc3PDirection eArc3PDirection0)
        {
            List<IDrawObject> list = [];
            ArgumentNullException.ThrowIfNull(curve);
            ArgumentNullException.ThrowIfNull(line);
            if (curve.CurveParam.EndPoint.IsConnected(line.LineParam.StartPoint, CommonConstants.MeetTolerance))
            {
                curve.CurveParam.EndPoint = line.LineParam.StartPoint;
                list.Add(curve);
                list.Add(line);
                return list;
            }
            double firstX = 0.0;
            double firstY = 0.0;
            double secondX = 0.0;
            double secondY = 0.0;
            int num = CircleHelper.FindLineCircleIntersections(curve.CurveParam.CenterPoint.X, curve.CurveParam.CenterPoint.Y, curve.CurveParam.Radius, line.LineParam.StartPoint.X, line.LineParam.StartPoint.Y, line.LineParam.EndPoint.X, line.LineParam.EndPoint.Y, ref firstX, ref firstY, ref secondX, ref secondY);
            if (num == 0)
            {
                LineTool lineSegmentFragmentFromCurve = GetLineSegmentFragmentFromCurve(curve, atStart: false);
                UnitPoint unitPoint = ShapeOffsetHelper.FindOffsetCenterPoint(lineSegmentFragmentFromCurve, line, length, useInternalJoin, endPoint, eArc3PDirection0);
                CurveParameter curveParameter = new(curve.CurveParam.EndPoint, unitPoint, line.LineParam.StartPoint)
                {
                    IsGenerated = true
                };
                CurveParameter shapeParam = curveParameter;
                if (!shapeParam.CenterPoint.IsNaN && shapeParam.ArcCenter.EqualsInPrecision(unitPoint, CommonConstants.ArrangeTolerance))
                {
                    IDrawObject drawObject = ShapeFactory.CreateShape(CommonEnums.EShape.Curve, shapeParam);
                    drawObject.ShapeParam.Bevel = null;
                    drawObject.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    list.Add(curve);
                    list.Add(drawObject);
                    list.Add(line);
                }
                else
                {
                    IDrawObject shape = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(lineSegmentFragmentFromCurve.LineParam.EndPoint, line.LineParam.StartPoint));
                    shape.ShapeParam.Bevel = null;
                    shape.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    list.Add(curve);
                    list.Add(shape);
                    list.Add(line);
                }
            }
            else
            {
                UnitPoint otherUnitPoint = new(firstX, firstY);
                UnitPoint secondUnitPoint = new(secondX, secondY);
                if (num == 2)
                {
                    otherUnitPoint = SelectLineAndArcIntersectionPointExtended(line, curve, otherUnitPoint, secondUnitPoint, preferFirst: false);
                }
                bool flag = LineHelper.IsPointInLine(line.LineParam.StartPoint, line.LineParam.EndPoint, otherUnitPoint, CommonConstants.PointTolerance);
                bool isPointOnCurve;
                if ((isPointOnCurve = ArcHelper.IsPointOnCurve(curve.CurveParam, otherUnitPoint, CommonConstants.LineIntersectionTolerance)) && flag)
                {
                    line.LineParam.StartPoint = otherUnitPoint;
                    curve.CurveParam.EndPoint = otherUnitPoint;
                    if (line.BevelOperationMode == CommonEnums.BevelOperationMode.Normal)
                    {
                        line.ShapeParam.Bevel = null;
                        line.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    }
                    if (curve.BevelOperationMode == CommonEnums.BevelOperationMode.Normal)
                    {
                        curve.ShapeParam.Bevel = null;
                        curve.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    }
                    list.Add(curve);
                    list.Add(line);
                }
                else if (isPointOnCurve)
                {
                    IDrawObject otherShape = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(curve.CurveParam.EndPoint, line.LineParam.StartPoint));
                    otherShape.ShapeParam.Bevel = null;
                    otherShape.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    list.Add(curve);
                    list.Add(otherShape);
                    list.Add(line);
                }
                else if (flag)
                {
                    IDrawObject thirdShape = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(curve.CurveParam.EndPoint, line.LineParam.StartPoint));
                    thirdShape.ShapeParam.Bevel = null;
                    thirdShape.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    list.Add(curve);
                    list.Add(thirdShape);
                    list.Add(line);
                }
                else
                {
                    LineTool otherLineSegmentFragmentFromCurve = GetLineSegmentFragmentFromCurve(curve, atStart: false);
                    UnitPoint thirdUnitPoint = ShapeOffsetHelper.FindOffsetCenterPoint(otherLineSegmentFragmentFromCurve, line, length, useInternalJoin, endPoint, eArc3PDirection0);
                    CurveParameter otherCurveParameter = new(curve.CurveParam.EndPoint, thirdUnitPoint, line.LineParam.StartPoint)
                    {
                        IsGenerated = true
                    };
                    CurveParameter otherShapeParam = otherCurveParameter;
                    if (!otherShapeParam.CenterPoint.IsNaN && otherShapeParam.ArcCenter.EqualsInPrecision(thirdUnitPoint, CommonConstants.ArrangeTolerance))
                    {
                        IDrawObject fourthShape = ShapeFactory.CreateShape(CommonEnums.EShape.Curve, otherShapeParam);
                        fourthShape.ShapeParam.Bevel = null;
                        fourthShape.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                        list.Add(curve);
                        list.Add(fourthShape);
                        list.Add(line);
                    }
                    else
                    {
                        IDrawObject otherDrawObject = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(curve.CurveParam.EndPoint, line.LineParam.StartPoint));
                        otherDrawObject.ShapeParam.Bevel = null;
                        otherDrawObject.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                        list.Add(curve);
                        list.Add(otherDrawObject);
                        list.Add(line);
                    }
                }
            }
            return list;
        }

        public static List<IDrawObject> MeetBevelCurveCurve(CurveTool firstCurve, CurveTool secondCurve, double length, bool useInternalJoin, UnitPoint endPoint, CommonEnums.EArc3PDirection eArc3PDirection0)
        {
            List<IDrawObject> list = [];
            ArgumentNullException.ThrowIfNull(firstCurve);
            ArgumentNullException.ThrowIfNull(secondCurve);
            if (firstCurve.CurveParam.EndPoint.IsConnected(secondCurve.CurveParam.StartPoint, CommonConstants.MeetTolerance))
            {
                firstCurve.CurveParam.EndPoint = secondCurve.CurveParam.StartPoint;
                list.Add(firstCurve);
                list.Add(secondCurve);
                return list;
            }
            double otherHitX = 0.0;
            double otherHitY = 0.0;
            double secondX = 0.0;
            double secondY = 0.0;
            if (CircleHelper.CircleCirlceIntersection(firstCurve.CurveParam.CenterPoint.X, firstCurve.CurveParam.CenterPoint.Y, firstCurve.CurveParam.Radius, secondCurve.CurveParam.CenterPoint.X, secondCurve.CurveParam.CenterPoint.Y, secondCurve.CurveParam.Radius, ref otherHitX, ref otherHitY, ref secondX, ref secondY) == 0)
            {
                LineTool lineSegmentFragmentFromCurve = GetLineSegmentFragmentFromCurve(firstCurve, atStart: false);
                LineTool otherLineSegmentFragmentFromCurve = GetLineSegmentFragmentFromCurve(secondCurve, atStart: true);
                UnitPoint unitPoint = ShapeOffsetHelper.FindOffsetCenterPoint(lineSegmentFragmentFromCurve, otherLineSegmentFragmentFromCurve, length, useInternalJoin, endPoint, eArc3PDirection0);
                CurveParameter curveParameter = new(firstCurve.CurveParam.EndPoint, unitPoint, secondCurve.CurveParam.StartPoint)
                {
                    IsGenerated = true
                };
                CurveParameter shapeParam = curveParameter;
                if (!shapeParam.CenterPoint.IsNaN && shapeParam.ArcCenter.EqualsInPrecision(unitPoint, CommonConstants.ArrangeTolerance))
                {
                    IDrawObject drawObject = ShapeFactory.CreateShape(CommonEnums.EShape.Curve, shapeParam);
                    drawObject.ShapeParam.Bevel = null;
                    drawObject.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    list.Add(firstCurve);
                    list.Add(drawObject);
                    list.Add(secondCurve);
                }
                else
                {
                    IDrawObject shape = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(lineSegmentFragmentFromCurve.LineParam.EndPoint, otherLineSegmentFragmentFromCurve.LineParam.StartPoint));
                    shape.ShapeParam.Bevel = null;
                    shape.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    list.Add(firstCurve);
                    list.Add(shape);
                    list.Add(secondCurve);
                }
            }
            else
            {
                UnitPoint otherUnitPoint = new(otherHitX, otherHitY);
                UnitPoint secondUnitPoint = new(secondX, secondY);
                otherUnitPoint = SelectArcAndArcIntersectionPoint(firstCurve, secondCurve, otherUnitPoint, secondUnitPoint);
                if (firstCurve.CurveParam.EndPoint.IsConnected(otherUnitPoint, CommonConstants.MeetTolerance))
                {
                    firstCurve.CurveParam.EndPoint = otherUnitPoint;
                }
                if (secondCurve.CurveParam.StartPoint.IsConnected(otherUnitPoint, CommonConstants.MeetTolerance))
                {
                    secondCurve.CurveParam.StartPoint = otherUnitPoint;
                }
                bool flag = ArcHelper.IsPointOnCurve(firstCurve.CurveParam, otherUnitPoint, CommonConstants.PointTolerance);
                bool isPointOnCurve = ArcHelper.IsPointOnCurve(secondCurve.CurveParam, otherUnitPoint, CommonConstants.PointTolerance);
                if (flag && isPointOnCurve)
                {
                    ArcHelper.ConnectCurvesToIntersectPoint(firstCurve.CurveParam, secondCurve.CurveParam, otherUnitPoint);
                    list.Add(firstCurve);
                    list.Add(secondCurve);
                }
                else if (!flag && !isPointOnCurve)
                {
                    LineTool secondLineSegmentFragmentFromCurve = GetLineSegmentFragmentFromCurve(firstCurve, atStart: false);
                    LineTool thirdLineSegmentFragmentFromCurve = GetLineSegmentFragmentFromCurve(secondCurve, atStart: true);
                    UnitPoint thirdUnitPoint = ShapeOffsetHelper.FindOffsetCenterPoint(secondLineSegmentFragmentFromCurve, thirdLineSegmentFragmentFromCurve, length, useInternalJoin, endPoint, eArc3PDirection0);
                    CurveParameter otherCurveParameter = new(firstCurve.CurveParam.EndPoint, thirdUnitPoint, secondCurve.CurveParam.StartPoint)
                    {
                        IsGenerated = true
                    };
                    CurveParameter otherShapeParam = otherCurveParameter;
                    if (!otherShapeParam.CenterPoint.IsNaN && otherShapeParam.ArcCenter.EqualsInPrecision(thirdUnitPoint, CommonConstants.ArrangeTolerance))
                    {
                        IDrawObject otherShape = ShapeFactory.CreateShape(CommonEnums.EShape.Curve, otherShapeParam);
                        otherShape.ShapeParam.Bevel = null;
                        otherShape.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                        list.Add(firstCurve);
                        list.Add(otherShape);
                        list.Add(secondCurve);
                    }
                    else
                    {
                        IDrawObject thirdShape = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(secondLineSegmentFragmentFromCurve.LineParam.EndPoint, thirdLineSegmentFragmentFromCurve.LineParam.StartPoint));
                        thirdShape.ShapeParam.Bevel = null;
                        thirdShape.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                        list.Add(firstCurve);
                        list.Add(thirdShape);
                        list.Add(secondCurve);
                    }
                }
                else
                {
                    IDrawObject fourthShape = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(firstCurve.CurveParam.EndPoint, secondCurve.CurveParam.StartPoint));
                    fourthShape.ShapeParam.Bevel = null;
                    fourthShape.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    list.Add(firstCurve);
                    list.Add(fourthShape);
                    list.Add(secondCurve);
                }
            }
            return list;
        }

        public static void ReverseOffsetCloseShape(ref CloseShapeTool? closeShape, OffsetShape offsetShape, bool useFullContourOffset = false)
        {
            ArgumentNullException.ThrowIfNull(closeShape);
            ArgumentNullException.ThrowIfNull(offsetShape);
            double offsetBy = offsetShape.OffsetBy;
            bool offsetInside = offsetShape.OffsetInside;
            if (closeShape.CloseShapeParam.DrawingObjects.Count == 1 && closeShape.CloseShapeParam.DrawingObjects[0].IsCloseShape && closeShape.CloseShapeParam.DrawingObjects[0].ObjectType != CommonEnums.EShape.Rectangle)
            {
                IBevel? bevel = closeShape.CloseShapeParam.DrawingObjects[0].ShapeParam.Bevel;
                IDrawObject? drawObject = closeShape.CloseShapeParam.DrawingObjects[0].Offset(offsetBy, offsetInside, closeShape);
                if (drawObject == null)
                {
                    closeShape = null;
                    return;
                }
                AssignExistingObjectId(closeShape.CloseShapeParam.DrawingObjects[0], drawObject);
                AssignExistingBevelObjects(closeShape.CloseShapeParam.DrawingObjects[0], drawObject);
                closeShape.CloseShapeParam.DrawingObjects[0] = drawObject;
                closeShape.CloseShapeParam.DrawingObjects[0].ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(bevel);
                return;
            }
            if (closeShape.CloseShapeParam.DrawingObjects.Count == 1 && (closeShape.CloseShapeParam.DrawingObjects[0].ObjectType == CommonEnums.EShape.Arc || closeShape.CloseShapeParam.DrawingObjects[0].ObjectType == CommonEnums.EShape.Curve))
            {
                IDrawObject otherDrawObject = closeShape.CloseShapeParam.DrawingObjects[0];
                bool flag = false;
                if (otherDrawObject.ObjectType == CommonEnums.EShape.Arc)
                {
                    flag = ArcHelper.IsArcBecomeCircle((ArcTool)otherDrawObject);
                }
                else if (otherDrawObject.ObjectType == CommonEnums.EShape.Curve)
                {
                    flag = ArcHelper.IsCurveBecomeCircle((CurveTool)otherDrawObject);
                }
                if (flag)
                {
                    IBevel? otherBevel = closeShape.CloseShapeParam.DrawingObjects[0].ShapeParam.Bevel;
                    IDrawObject? secondDrawObject = closeShape.CloseShapeParam.DrawingObjects[0].Offset(offsetBy, offsetInside, closeShape);
                    if (secondDrawObject == null)
                    {
                        closeShape = null;
                        return;
                    }
                    AssignExistingObjectId(closeShape.CloseShapeParam.DrawingObjects[0], secondDrawObject);
                    AssignExistingBevelObjects(closeShape.CloseShapeParam.DrawingObjects[0], secondDrawObject);
                    closeShape.CloseShapeParam.DrawingObjects[0] = secondDrawObject;
                    closeShape.CloseShapeParam.DrawingObjects[0].ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(otherBevel);
                    return;
                }
            }
            List<IDrawObject>? list = useFullContourOffset ? OffsetContour(offsetShape, closeShape) : OffsetSimpleContour(offsetShape, closeShape);
            if (list == null)
            {
                closeShape = null;
            }
            else
            {
                closeShape.CloseShapeParam.DrawingObjects = list;
            }
        }

        private static List<IDrawObject>? OffsetSimpleContour(OffsetShape offsetShape, CloseShapeTool closeShape)
        {
            List<IDrawObject> secondDrawObjects = closeShape.CloseShapeParam.DrawingObjects.CloneWithSameId();
            secondDrawObjects = RemoveVerySmallObjects(secondDrawObjects);
            List<IDrawObject> drawObjects = [];
            for (int i = 0; i < secondDrawObjects.Count; i++)
            {
                IDrawObject drawObject = secondDrawObjects[i];
                switch (drawObject.ObjectType)
                {
                    case CommonEnums.EShape.Spline:
                        {
                            UnitPoint[] otherPolylinePoints = drawObject.GetPolylinePoints(isAllPoints: true);
                            if (otherPolylinePoints[0] == otherPolylinePoints[^1])
                            {
                                List<UnitPoint> unitPoints = [.. otherPolylinePoints.Take(otherPolylinePoints.Length - 1).Distinct()];
                                unitPoints.Add(otherPolylinePoints[0]);
                                otherPolylinePoints = [.. unitPoints];
                            }
                            else
                            {
                                otherPolylinePoints = [.. otherPolylinePoints.Distinct()];
                            }
                            List<UnitPoint> otherUnitPoints = DouglasPeucker.DouglasPeuckerReduction([.. otherPolylinePoints], 0.001);
                            otherPolylinePoints = [.. otherUnitPoints];
                            drawObjects.AddRange(PolyLineTool.GetLines(otherPolylinePoints));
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
                            drawObjects.Add(drawObject);
                            break;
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
                        drawObjects.Add(drawObject);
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
                            drawObjects.AddRange(PolyLineTool.GetLines(polylinePoints));
                            break;
                        }
                }
            }
            ArrangeShapesInStartEndFormat(ref drawObjects);
            CommonEnums.EArc3PDirection eArc3PDirection = GetDirection(drawObjects);
            if (offsetShape.OffsetInside)
            {
                if (eArc3PDirection == CommonEnums.EArc3PDirection.kCW)
                {
                    eArc3PDirection = CommonEnums.EArc3PDirection.kCCW;
                    ReverseShapes(ref drawObjects);
                }
            }
            else if (eArc3PDirection == CommonEnums.EArc3PDirection.kCCW)
            {
                eArc3PDirection = CommonEnums.EArc3PDirection.kCW;
                ReverseShapes(ref drawObjects);
            }
            RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(drawObjects);
            IReadOnlyList<int> indicesRectangleLineCurveIntersectionOnly = GetIndicesRectangleLineCurveIntersectionOnly(boundingRectangle, drawObjects, stopAtFirst: true);
            if (indicesRectangleLineCurveIntersectionOnly.Count > 0 && indicesRectangleLineCurveIntersectionOnly[0] != 0)
            {
                int num = indicesRectangleLineCurveIntersectionOnly[0];
                List<IDrawObject> otherDrawObjects = [];
                for (int j = 0; j < num; j++)
                {
                    IDrawObject secondDrawObject = drawObjects[0].Clone();
                    AssignExistingObjectId(drawObjects[0], secondDrawObject);
                    otherDrawObjects.Add(secondDrawObject);
                    drawObjects.RemoveAt(0);
                }
                drawObjects.AddRange(otherDrawObjects);
            }
            List<IDrawObject> thirdDrawObjects = [.. drawObjects.CloneWithSameId()];
            closeShape = CloseShapeTool.CreateCloseShapeFromShapes([.. drawObjects])
                ?? throw new InvalidOperationException("The bevel contour must contain drawing objects.");
            for (int k = 0; k < drawObjects.Count; k++)
            {
                IBevel? bevel = drawObjects[k].ShapeParam.Bevel;
                switch (drawObjects[k].ObjectType)
                {
                    case CommonEnums.EShape.Curve:
                        {
                            CurveParameter shapeParam = (CurveParameter)drawObjects[k].ShapeParam;
                            shapeParam = OffsetHelper.OffsetCurve(shapeParam, offsetShape.OffsetBy, offsetShape.OffsetInside, eArc3PDirection);
                            if (shapeParam.Radius > 0.0)
                            {
                                drawObjects[k].ShapeParam = shapeParam;
                                drawObjects[k].ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(bevel);
                                break;
                            }
                            _ = thirdDrawObjects[k].ShapeParam;
                            LineTool tangentLineAtBisectorAngle = ArcHelper.GetTangentLineAtBisectorAngle((CurveTool)thirdDrawObjects[k]);
                            AssignExistingObjectId(drawObjects[k], tangentLineAtBisectorAngle);
                            drawObjects[k] = tangentLineAtBisectorAngle;
                            IDrawObject otherSecondDrawObject = tangentLineAtBisectorAngle.Clone();
                            AssignExistingObjectId(tangentLineAtBisectorAngle, otherSecondDrawObject);
                            otherSecondDrawObject.ShapeParam.IsGenerated = true;
                            thirdDrawObjects[k] = otherSecondDrawObject;
                            drawObjects[k].ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(bevel);
                            k--;
                            break;
                        }
                    case CommonEnums.EShape.Line:
                        drawObjects[k].ShapeParam = OffsetHelper.OffsetLine((LineParameter)drawObjects[k].ShapeParam, offsetShape.OffsetBy, offsetShape.OffsetInside, closeShape);
                        drawObjects[k].ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(bevel);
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
            if (drawObjects.Count < 2)
            {
                return null;
            }
            if (drawObjects.Count == 2)
            {
                IDrawObject otherDrawObject = drawObjects[0];
                IDrawObject thirdDrawObject = drawObjects[1];
                if (otherDrawObject.ObjectType == CommonEnums.EShape.Line && thirdDrawObject.ObjectType == CommonEnums.EShape.Line)
                {
                    return null;
                }
            }
            IDrawObject? fourthDrawObject = null;
            List<IDrawObject> fourthDrawObjects = [];
            List<IDrawObject>? joinedEdges = null;
            int edgeIndex = 0;
            while (true)
            {
                if (edgeIndex < drawObjects.Count)
                {
                    int nextEdgeIndex = (edgeIndex + 1) % drawObjects.Count;
                    IDrawObject firstDrawObject = drawObjects[edgeIndex];
                    IDrawObject otherFirstDrawObject = drawObjects[nextEdgeIndex];
                    if (firstDrawObject.ObjectType == CommonEnums.EShape.Line && otherFirstDrawObject.ObjectType == CommonEnums.EShape.Line)
                    {
                        LineTool lineTool = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, firstDrawObject.ShapeParam);
                        AssignExistingObjectId(firstDrawObject, lineTool);
                        AssignExistingBevelObjects(firstDrawObject, lineTool);
                        LineTool shape = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, otherFirstDrawObject.ShapeParam);
                        AssignExistingObjectId(otherFirstDrawObject, shape);
                        AssignExistingBevelObjects(otherFirstDrawObject, shape);
                        LineParameter lineParameter = (LineParameter)thirdDrawObjects[edgeIndex].ShapeParam;
                        joinedEdges = MeetLines(lineTool, shape, offsetShape.OffsetBy, offsetShape.OffsetInside, lineParameter.EndPoint, eArc3PDirection);
                    }
                    else if (firstDrawObject.ObjectType == CommonEnums.EShape.Line && otherFirstDrawObject.ObjectType == CommonEnums.EShape.Curve)
                    {
                        LineTool line = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, firstDrawObject.ShapeParam);
                        AssignExistingObjectId(firstDrawObject, line);
                        AssignExistingBevelObjects(firstDrawObject, line);
                        CurveTool curve = (CurveTool)ShapeFactory.CreateShape(CommonEnums.EShape.Curve, otherFirstDrawObject.ShapeParam);
                        AssignExistingObjectId(otherFirstDrawObject, curve);
                        AssignExistingBevelObjects(otherFirstDrawObject, curve);
                        LineParameter otherLineParameter = (LineParameter)thirdDrawObjects[edgeIndex].ShapeParam;
                        joinedEdges = MeetLineCurve(line, curve, offsetShape.OffsetBy, offsetShape.OffsetInside, otherLineParameter.EndPoint, eArc3PDirection);
                    }
                    else if (firstDrawObject.ObjectType == CommonEnums.EShape.Curve && otherFirstDrawObject.ObjectType == CommonEnums.EShape.Line)
                    {
                        CurveTool otherShape = (CurveTool)ShapeFactory.CreateShape(CommonEnums.EShape.Curve, firstDrawObject.ShapeParam);
                        AssignExistingObjectId(firstDrawObject, otherShape);
                        AssignExistingBevelObjects(firstDrawObject, otherShape);
                        LineTool thirdShape = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, otherFirstDrawObject.ShapeParam);
                        AssignExistingObjectId(otherFirstDrawObject, thirdShape);
                        AssignExistingBevelObjects(otherFirstDrawObject, thirdShape);
                        CurveParameter curveParameter = (CurveParameter)thirdDrawObjects[edgeIndex].ShapeParam;
                        joinedEdges = MeetCurveLine(fourthDrawObject as CurveTool ?? otherShape, thirdShape, offsetShape.OffsetBy, offsetShape.OffsetInside, curveParameter.EndPoint, eArc3PDirection);
                    }
                    else if (firstDrawObject.ObjectType == CommonEnums.EShape.Curve && otherFirstDrawObject.ObjectType == CommonEnums.EShape.Curve)
                    {
                        CurveTool fourthShape = (CurveTool)ShapeFactory.CreateShape(CommonEnums.EShape.Curve, firstDrawObject.ShapeParam);
                        AssignExistingObjectId(firstDrawObject, fourthShape);
                        AssignExistingBevelObjects(firstDrawObject, fourthShape);
                        CurveTool otherCurveTool = (CurveTool)ShapeFactory.CreateShape(CommonEnums.EShape.Curve, otherFirstDrawObject.ShapeParam);
                        AssignExistingObjectId(otherFirstDrawObject, otherCurveTool);
                        AssignExistingBevelObjects(otherFirstDrawObject, otherCurveTool);
                        CurveParameter otherCurveParameter = (CurveParameter)thirdDrawObjects[edgeIndex].ShapeParam;
                        joinedEdges = MeetCurveCurve(fourthShape, otherCurveTool, offsetShape.OffsetBy, offsetShape.OffsetInside, otherCurveParameter.EndPoint, eArc3PDirection);
                    }
                    else if (firstDrawObject.ObjectType == CommonEnums.EShape.Circle && otherFirstDrawObject.ObjectType == CommonEnums.EShape.Circle)
                    {
                        joinedEdges ??= [];
                        joinedEdges.Add(firstDrawObject);
                        joinedEdges.Add(otherFirstDrawObject);
                    }
                    if (joinedEdges == null || joinedEdges.Count <= 0)
                    {
                        break;
                    }
                    if (edgeIndex > 0)
                    {
                        IDrawObject previousDrawObject = fourthDrawObject
                            ?? throw new InvalidOperationException("The previous offset segment must exist.");
                        UnitPoint[] array = joinedEdges[0].ShapeParam.Points;
                        if (firstDrawObject.ObjectType == CommonEnums.EShape.Curve && ((CurveParameter)firstDrawObject.ShapeParam).Direction == CommonEnums.EArc3PDirection.kCW)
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
                        joinedEdges[0].ShapeParam.Points = array;
                    }
                    if (joinedEdges.Count == 2)
                    {
                        fourthDrawObjects.Add(joinedEdges[0]);
                    }
                    else if (joinedEdges.Count > 2)
                    {
                        for (int l = 0; l < joinedEdges.Count - 1; l++)
                        {
                            fourthDrawObjects.Add(joinedEdges[l]);
                        }
                    }
                    fourthDrawObject = joinedEdges.Last();
                    if (nextEdgeIndex == 0)
                    {
                        IDrawObject fifthDrawObject = fourthDrawObjects.First();
                        UnitPoint[] points = fifthDrawObject.ShapeParam.Points;
                        if (fifthDrawObject.ObjectType == CommonEnums.EShape.Curve && ((CurveParameter)fifthDrawObject.ShapeParam).Direction == CommonEnums.EArc3PDirection.kCW)
                        {
                            points =
                            [
                                fourthDrawObject.ShapeParam.Points[2],
                                points[1],
                                points[0]
                            ];
                        }
                        else
                        {
                            ref UnitPoint otherReference = ref points[0];
                            otherReference = fourthDrawObject.ShapeParam.Points[0];
                        }
                        fifthDrawObject.ShapeParam.Points = points;
                    }
                    edgeIndex++;
                    continue;
                }
                ResolveLoops(ref fourthDrawObjects);
                if (offsetShape.CanResolveLoop)
                {
                    ReverseShapes(ref fourthDrawObjects);
                }
                for (int m = 0; m < fourthDrawObjects.Count; m++)
                {
                    IDrawObject thirdFirstDrawObject = fourthDrawObjects[m];
                    if (thirdFirstDrawObject.ObjectType == CommonEnums.EShape.Curve)
                    {
                        ArcTool otherArcTool = ArcHelper.ConvertCurveToArc((CurveTool)thirdFirstDrawObject);
                        AssignExistingObjectId(thirdFirstDrawObject, otherArcTool);
                        fourthDrawObjects[m] = otherArcTool;
                    }
                }
                return fourthDrawObjects;
            }
            return null;
        }

        private static List<IDrawObject>? OffsetContour(OffsetShape offsetShape, CloseShapeTool closeShape)
        {
            bool flag = LoopHelper.HasLoops(closeShape);
            List<IDrawObject> list = closeShape.CloseShapeParam.DrawingObjects.CloneWithSameId();
            if (flag)
            {
                return OffsetLoopContour(offsetShape, closeShape);
            }
            if (flag)
            {
                List<IDrawObject> drawObjects = [];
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
                                drawObject = ArcHelper.ConvertArcToCurve((ArcTool)drawObject, keepId: true);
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
                        drawObjects.Add(drawObject);
                    }
                    else
                    {
                        if (drawObjects.Count <= 0)
                        {
                            continue;
                        }
                        int num = i - 1;
                        int writeIndex = num - drawObjects.Count + 1;
                        drawObjects.Reverse();
                        foreach (IDrawObject item in drawObjects)
                        {
                            list[writeIndex] = item;
                            writeIndex++;
                        }
                        drawObjects.Clear();
                    }
                }
            }
            List<IDrawObject> secondDrawObjects = [];
            for (int j = 0; j < list.Count; j++)
            {
                IDrawObject firstDrawObject = list[j];
                switch (firstDrawObject.ObjectType)
                {
                    case CommonEnums.EShape.Spline:
                        {
                            UnitPoint[] otherPolylinePoints = firstDrawObject.GetPolylinePoints(isAllPoints: true);
                            if (otherPolylinePoints[0] == otherPolylinePoints[^1])
                            {
                                List<UnitPoint> unitPoints = [.. otherPolylinePoints.Take(otherPolylinePoints.Length - 1).Distinct()];
                                unitPoints.Add(otherPolylinePoints[0]);
                                otherPolylinePoints = [.. unitPoints];
                            }
                            else
                            {
                                otherPolylinePoints = [.. otherPolylinePoints.Distinct()];
                            }
                            List<UnitPoint> otherUnitPoints = DouglasPeucker.DouglasPeuckerReduction([.. otherPolylinePoints], 0.001);
                            otherPolylinePoints = [.. otherUnitPoints];
                            secondDrawObjects.AddRange(PolyLineTool.GetLines(otherPolylinePoints));
                            break;
                        }
                    case CommonEnums.EShape.Arc:
                        {
                            ArcTool arcTool = (ArcTool)firstDrawObject;
                            if (arcTool.ArcParam.SweepAngle < 0.001)
                            {
                                break;
                            }
                            CurveTool curveTool = ArcHelper.ConvertArcToCurve(arcTool);
                            AssignExistingObjectId(firstDrawObject, curveTool);
                            firstDrawObject = curveTool;
                            secondDrawObjects.Add(firstDrawObject);
                            break;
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
                        secondDrawObjects.Add(firstDrawObject);
                        break;
                    case CommonEnums.EShape.Rectangle:
                    case CommonEnums.EShape.PolyLine:
                        {
                            UnitPoint[] polylinePoints = firstDrawObject.GetPolylinePoints(isAllPoints: true);
                            if (polylinePoints[0] == polylinePoints[^1])
                            {
                                List<UnitPoint> thirdUnitPoints = [.. polylinePoints.Take(polylinePoints.Length - 1).Distinct()];
                                thirdUnitPoints.Add(polylinePoints[0]);
                                polylinePoints = [.. thirdUnitPoints];
                            }
                            else
                            {
                                polylinePoints = [.. polylinePoints.Distinct()];
                            }
                            secondDrawObjects.AddRange(PolyLineTool.GetLines(polylinePoints));
                            break;
                        }
                }
            }
            ArrangeShapesInStartEndFormat(ref secondDrawObjects);
            CommonEnums.EArc3PDirection eArc3PDirection = GetDirection(secondDrawObjects);
            if (offsetShape.OffsetInside)
            {
                if (eArc3PDirection == CommonEnums.EArc3PDirection.kCW)
                {
                    eArc3PDirection = CommonEnums.EArc3PDirection.kCCW;
                    ReverseShapes(ref secondDrawObjects);
                }
            }
            else if (eArc3PDirection == CommonEnums.EArc3PDirection.kCCW)
            {
                eArc3PDirection = CommonEnums.EArc3PDirection.kCW;
                ReverseShapes(ref secondDrawObjects);
            }
            RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(secondDrawObjects);
            IReadOnlyList<int> indicesRectangleLineCurveIntersectionOnly = GetIndicesRectangleLineCurveIntersectionOnly(boundingRectangle, secondDrawObjects, stopAtFirst: true);
            if (indicesRectangleLineCurveIntersectionOnly.Count > 0 && indicesRectangleLineCurveIntersectionOnly[0] != 0)
            {
                int hitCount = indicesRectangleLineCurveIntersectionOnly[0];
                List<IDrawObject> otherDrawObjects = [];
                for (int k = 0; k < hitCount; k++)
                {
                    IDrawObject secondDrawObject = secondDrawObjects[0].Clone();
                    AssignExistingObjectId(secondDrawObjects[0], secondDrawObject);
                    otherDrawObjects.Add(secondDrawObject);
                    secondDrawObjects.RemoveAt(0);
                }
                secondDrawObjects.AddRange(otherDrawObjects);
            }
            List<IDrawObject> thirdDrawObjects = [.. secondDrawObjects.CloneWithSameId()];
            closeShape = CloseShapeTool.CreateCloseShapeFromShapes([.. secondDrawObjects])
                ?? throw new InvalidOperationException("The bevel contour must contain drawing objects.");
            for (int l = 0; l < secondDrawObjects.Count; l++)
            {
                IBevel? bevel = secondDrawObjects[l].ShapeParam.Bevel;
                switch (secondDrawObjects[l].ObjectType)
                {
                    case CommonEnums.EShape.Curve:
                        {
                            CurveParameter shapeParam = (CurveParameter)secondDrawObjects[l].ShapeParam;
                            shapeParam = OffsetHelper.OffsetCurve(shapeParam, offsetShape.OffsetBy, offsetShape.OffsetInside, eArc3PDirection);
                            if (shapeParam.Radius > 0.0)
                            {
                                secondDrawObjects[l].ShapeParam = shapeParam;
                                secondDrawObjects[l].ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(bevel);
                                break;
                            }
                            _ = thirdDrawObjects[l].ShapeParam;
                            LineTool tangentLineAtBisectorAngle = ArcHelper.GetTangentLineAtBisectorAngle((CurveTool)thirdDrawObjects[l]);
                            AssignExistingObjectId(secondDrawObjects[l], tangentLineAtBisectorAngle);
                            secondDrawObjects[l] = tangentLineAtBisectorAngle;
                            IDrawObject otherSecondDrawObject = tangentLineAtBisectorAngle.Clone();
                            AssignExistingObjectId(tangentLineAtBisectorAngle, otherSecondDrawObject);
                            otherSecondDrawObject.ShapeParam.IsGenerated = true;
                            thirdDrawObjects[l] = otherSecondDrawObject;
                            secondDrawObjects[l].ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(bevel);
                            l--;
                            break;
                        }
                    case CommonEnums.EShape.Line:
                        secondDrawObjects[l].ShapeParam = OffsetHelper.OffsetLine((LineParameter)secondDrawObjects[l].ShapeParam, offsetShape.OffsetBy, offsetShape.OffsetInside, closeShape);
                        secondDrawObjects[l].ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(bevel);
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
            if (secondDrawObjects.Count < 2)
            {
                return null;
            }
            if (secondDrawObjects.Count == 2)
            {
                IDrawObject otherDrawObject = secondDrawObjects[0];
                IDrawObject thirdDrawObject = secondDrawObjects[1];
                if (otherDrawObject.ObjectType == CommonEnums.EShape.Line && thirdDrawObject.ObjectType == CommonEnums.EShape.Line)
                {
                    return null;
                }
            }
            IDrawObject? fourthDrawObject = null;
            List<IDrawObject> fourthDrawObjects = [];
            List<IDrawObject>? joinedEdges = null;
            int edgeIndex = 0;
            while (true)
            {
                if (edgeIndex < secondDrawObjects.Count)
                {
                    int nextEdgeIndex = (edgeIndex + 1) % secondDrawObjects.Count;
                    IDrawObject otherFirstDrawObject = secondDrawObjects[edgeIndex];
                    IDrawObject thirdFirstDrawObject = secondDrawObjects[nextEdgeIndex];
                    if (otherFirstDrawObject.ObjectType == CommonEnums.EShape.Line && thirdFirstDrawObject.ObjectType == CommonEnums.EShape.Line)
                    {
                        LineTool lineTool = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, otherFirstDrawObject.ShapeParam);
                        AssignExistingObjectId(otherFirstDrawObject, lineTool);
                        AssignExistingBevelObjects(otherFirstDrawObject, lineTool);
                        LineTool shape = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, thirdFirstDrawObject.ShapeParam);
                        AssignExistingObjectId(thirdFirstDrawObject, shape);
                        AssignExistingBevelObjects(thirdFirstDrawObject, shape);
                        LineParameter lineParameter = (LineParameter)thirdDrawObjects[edgeIndex].ShapeParam;
                        joinedEdges = MeetLines(lineTool, shape, offsetShape.OffsetBy, offsetShape.OffsetInside, lineParameter.EndPoint, eArc3PDirection);
                    }
                    else if (otherFirstDrawObject.ObjectType == CommonEnums.EShape.Line && thirdFirstDrawObject.ObjectType == CommonEnums.EShape.Curve)
                    {
                        LineTool line = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, otherFirstDrawObject.ShapeParam);
                        AssignExistingObjectId(otherFirstDrawObject, line);
                        AssignExistingBevelObjects(otherFirstDrawObject, line);
                        CurveTool curve = (CurveTool)ShapeFactory.CreateShape(CommonEnums.EShape.Curve, thirdFirstDrawObject.ShapeParam);
                        AssignExistingObjectId(thirdFirstDrawObject, curve);
                        AssignExistingBevelObjects(thirdFirstDrawObject, curve);
                        LineParameter otherLineParameter = (LineParameter)thirdDrawObjects[edgeIndex].ShapeParam;
                        joinedEdges = MeetLineCurve(line, curve, offsetShape.OffsetBy, offsetShape.OffsetInside, otherLineParameter.EndPoint, eArc3PDirection);
                    }
                    else if (otherFirstDrawObject.ObjectType == CommonEnums.EShape.Curve && thirdFirstDrawObject.ObjectType == CommonEnums.EShape.Line)
                    {
                        CurveTool otherShape = (CurveTool)ShapeFactory.CreateShape(CommonEnums.EShape.Curve, otherFirstDrawObject.ShapeParam);
                        AssignExistingObjectId(otherFirstDrawObject, otherShape);
                        AssignExistingBevelObjects(otherFirstDrawObject, otherShape);
                        LineTool thirdShape = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, thirdFirstDrawObject.ShapeParam);
                        AssignExistingObjectId(thirdFirstDrawObject, thirdShape);
                        AssignExistingBevelObjects(thirdFirstDrawObject, thirdShape);
                        CurveParameter curveParameter = (CurveParameter)thirdDrawObjects[edgeIndex].ShapeParam;
                        joinedEdges = MeetCurveLine(fourthDrawObject as CurveTool ?? otherShape, thirdShape, offsetShape.OffsetBy, offsetShape.OffsetInside, curveParameter.EndPoint, eArc3PDirection);
                    }
                    else if (otherFirstDrawObject.ObjectType == CommonEnums.EShape.Curve && thirdFirstDrawObject.ObjectType == CommonEnums.EShape.Curve)
                    {
                        CurveTool fourthShape = (CurveTool)ShapeFactory.CreateShape(CommonEnums.EShape.Curve, otherFirstDrawObject.ShapeParam);
                        AssignExistingObjectId(otherFirstDrawObject, fourthShape);
                        AssignExistingBevelObjects(otherFirstDrawObject, fourthShape);
                        CurveTool otherCurveTool = (CurveTool)ShapeFactory.CreateShape(CommonEnums.EShape.Curve, thirdFirstDrawObject.ShapeParam);
                        AssignExistingObjectId(thirdFirstDrawObject, otherCurveTool);
                        AssignExistingBevelObjects(thirdFirstDrawObject, otherCurveTool);
                        CurveParameter otherCurveParameter = (CurveParameter)thirdDrawObjects[edgeIndex].ShapeParam;
                        joinedEdges = MeetCurveCurve(fourthShape, otherCurveTool, offsetShape.OffsetBy, offsetShape.OffsetInside, otherCurveParameter.EndPoint, eArc3PDirection);
                    }
                    else if (otherFirstDrawObject.ObjectType == CommonEnums.EShape.Circle && thirdFirstDrawObject.ObjectType == CommonEnums.EShape.Circle)
                    {
                        joinedEdges ??= [];
                        joinedEdges.Add(otherFirstDrawObject);
                        joinedEdges.Add(thirdFirstDrawObject);
                    }
                    if (joinedEdges == null || joinedEdges.Count <= 0)
                    {
                        break;
                    }
                    if (edgeIndex > 0)
                    {
                        IDrawObject previousDrawObject = fourthDrawObject
                            ?? throw new InvalidOperationException("The previous offset segment must exist.");
                        UnitPoint[] array = joinedEdges[0].ShapeParam.Points;
                        if (otherFirstDrawObject.ObjectType == CommonEnums.EShape.Curve && ((CurveParameter)otherFirstDrawObject.ShapeParam).Direction == CommonEnums.EArc3PDirection.kCW)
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
                        joinedEdges[0].ShapeParam.Points = array;
                    }
                    if (joinedEdges.Count == 2)
                    {
                        fourthDrawObjects.Add(joinedEdges[0]);
                    }
                    else if (joinedEdges.Count > 2)
                    {
                        for (int m = 0; m < joinedEdges.Count - 1; m++)
                        {
                            fourthDrawObjects.Add(joinedEdges[m]);
                        }
                    }
                    fourthDrawObject = joinedEdges.Last();
                    if (nextEdgeIndex == 0)
                    {
                        IDrawObject fifthDrawObject = fourthDrawObjects.First();
                        UnitPoint[] points = fifthDrawObject.ShapeParam.Points;
                        if (fifthDrawObject.ObjectType == CommonEnums.EShape.Curve && ((CurveParameter)fifthDrawObject.ShapeParam).Direction == CommonEnums.EArc3PDirection.kCW)
                        {
                            points =
                            [
                                fourthDrawObject.ShapeParam.Points[2],
                                points[1],
                                points[0]
                            ];
                        }
                        else
                        {
                            ref UnitPoint otherReference = ref points[0];
                            otherReference = fourthDrawObject.ShapeParam.Points[0];
                        }
                        fifthDrawObject.ShapeParam.Points = points;
                    }
                    edgeIndex++;
                    continue;
                }
                if (offsetShape.CanResolveLoop)
                {
                    ResolveLoops(ref fourthDrawObjects);
                }
                ReverseShapes(ref fourthDrawObjects);
                for (int n = 0; n < fourthDrawObjects.Count; n++)
                {
                    IDrawObject fourthFirstDrawObject = fourthDrawObjects[n];
                    if (fourthFirstDrawObject.ObjectType == CommonEnums.EShape.Curve)
                    {
                        ArcTool otherArcTool = ArcHelper.ConvertCurveToArc((CurveTool)fourthFirstDrawObject);
                        AssignExistingObjectId(fourthFirstDrawObject, otherArcTool);
                        fourthDrawObjects[n] = otherArcTool;
                    }
                }
                return fourthDrawObjects;
            }
            return null;
        }

        private static List<IDrawObject>? OffsetLoopContour(OffsetShape offsetShape, CloseShapeTool closeShape)
        {
            List<IDrawObject> drawObjects = closeShape.CloseShapeParam.DrawingObjects;
            bool flag = LoopHelper.HasLoops(drawObjects);
            List<List<IDrawObject>> list = [];
            if (flag)
            {
                List<IDrawObject> otherDrawObjects = [];
                for (int i = 0; i < drawObjects.Count; i++)
                {
                    if (drawObjects[i].OperationMode.Mode == CommonEnums.EOperationMode.Loop)
                    {
                        IDrawObject drawObject = drawObjects[i].CloneDrawingObjectWithSameId();
                        OperationInfo operationMode = new(drawObject.OperationMode.Mode);
                        switch (drawObject.ObjectType)
                        {
                            case CommonEnums.EShape.Line:
                                drawObject.ShapeParam.ChangeParameterOrder();
                                break;
                            case CommonEnums.EShape.Arc:
                                drawObject = ArcHelper.ConvertArcToCurve((ArcTool)drawObject, keepId: true);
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
                        otherDrawObjects.Add(drawObject);
                        if (i != drawObjects.Count - 1)
                        {
                            continue;
                        }
                        int num = i;
                        int writeIndex = num - otherDrawObjects.Count + 1;
                        otherDrawObjects.Reverse();
                        foreach (IDrawObject item in otherDrawObjects)
                        {
                            drawObjects[writeIndex] = item;
                            writeIndex++;
                        }
                        if (otherDrawObjects.Count == 3)
                        {
                            otherDrawObjects.ForEach(fifthDrawObject =>
                            {
                                _ = drawObjects.Remove(fifthDrawObject);
                            });
                            list.Add([.. otherDrawObjects]);
                        }
                        else
                        {
                            List<IDrawObject> thirdDrawObjects = [.. otherDrawObjects.Skip(1).Take(3)];
                            thirdDrawObjects.ForEach(sixthDrawObject =>
                            {
                                _ = drawObjects.Remove(sixthDrawObject);
                            });
                            list.Add(thirdDrawObjects);
                        }
                        otherDrawObjects.Clear();
                    }
                    else
                    {
                        if (otherDrawObjects.Count <= 0)
                        {
                            continue;
                        }
                        int previousIndex = i - 1;
                        int wrappedIndex = previousIndex - otherDrawObjects.Count + 1;
                        otherDrawObjects.Reverse();
                        foreach (IDrawObject otherDrawObject in otherDrawObjects)
                        {
                            drawObjects[wrappedIndex] = otherDrawObject;
                            wrappedIndex++;
                        }
                        if (otherDrawObjects.Count == 3)
                        {
                            otherDrawObjects.ForEach(seventhDrawObject =>
                            {
                                _ = drawObjects.Remove(seventhDrawObject);
                            });
                            i -= otherDrawObjects.Count + 1;
                            list.Add([.. otherDrawObjects]);
                        }
                        else
                        {
                            List<IDrawObject> fourthDrawObjects = [.. otherDrawObjects.Skip(1).Take(3)];
                            fourthDrawObjects.ForEach(eighthDrawObject =>
                            {
                                _ = drawObjects.Remove(eighthDrawObject);
                            });
                            i -= fourthDrawObjects.Count + 1;
                            list.Add(fourthDrawObjects);
                        }
                        otherDrawObjects.Clear();
                    }
                }
            }
            List<List<IDrawObject>> loopGroups = [];
            for (int index = 0; index < list.Count; index++)
            {
                List<IDrawObject> loopGroup = list[index];
                loopGroup.ForEach(ninthDrawObject =>
                {
                    ninthDrawObject.OperationMode.Mode = CommonEnums.EOperationMode.Cutting;
                });
                CloseShapeTool otherCloseShape = CloseShapeTool.CreateCloseShapeFromShapes(loopGroup)
                    ?? throw new InvalidOperationException("The offset contour must contain drawing objects.");
                List<IDrawObject>? offsetResult = OffsetContour(offsetShape, otherCloseShape);
                if (offsetResult == null)
                {
                    continue;
                }
                List<IDrawObject> offsetEdges = offsetResult;
                for (int offsetIndex = 0; offsetIndex < offsetEdges.Count; offsetIndex++)
                {
                    IDrawObject thirdDrawObject = offsetEdges[offsetIndex];
                    if (thirdDrawObject.ObjectType == CommonEnums.EShape.Arc)
                    {
                        ArcTool otherArcTool = (ArcTool)thirdDrawObject;
                        thirdDrawObject = ArcHelper.ConvertArcToCurve(otherArcTool, keepId: true);
                    }
                    thirdDrawObject.OperationMode.Mode = CommonEnums.EOperationMode.Loop;
                    offsetEdges[offsetIndex] = thirdDrawObject;
                }
                loopGroups.Add(offsetEdges);
            }
            List<IDrawObject> secondDrawObjects = [];
            for (int sourceIndex = 0; sourceIndex < drawObjects.Count; sourceIndex++)
            {
                IDrawObject firstDrawObject = drawObjects[sourceIndex];
                switch (firstDrawObject.ObjectType)
                {
                    case CommonEnums.EShape.Spline:
                        {
                            UnitPoint[] otherPolylinePoints = firstDrawObject.GetPolylinePoints(isAllPoints: true);
                            if (otherPolylinePoints[0] == otherPolylinePoints[^1])
                            {
                                List<UnitPoint> unitPoints = [.. otherPolylinePoints.Take(otherPolylinePoints.Length - 1).Distinct()];
                                unitPoints.Add(otherPolylinePoints[0]);
                                otherPolylinePoints = [.. unitPoints];
                            }
                            else
                            {
                                otherPolylinePoints = [.. otherPolylinePoints.Distinct()];
                            }
                            List<UnitPoint> otherUnitPoints = DouglasPeucker.DouglasPeuckerReduction([.. otherPolylinePoints], 0.001);
                            otherPolylinePoints = [.. otherUnitPoints];
                            secondDrawObjects.AddRange(PolyLineTool.GetLines(otherPolylinePoints));
                            break;
                        }
                    case CommonEnums.EShape.Arc:
                        {
                            ArcTool arcTool = (ArcTool)firstDrawObject;
                            if (arcTool.ArcParam.SweepAngle < 0.001)
                            {
                                break;
                            }
                            CurveTool curveTool = ArcHelper.ConvertArcToCurve(arcTool);
                            AssignExistingObjectId(firstDrawObject, curveTool);
                            firstDrawObject = curveTool;
                            secondDrawObjects.Add(firstDrawObject);
                            break;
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
                        secondDrawObjects.Add(firstDrawObject);
                        break;
                    case CommonEnums.EShape.Rectangle:
                    case CommonEnums.EShape.PolyLine:
                        {
                            UnitPoint[] polylinePoints = firstDrawObject.GetPolylinePoints(isAllPoints: true);
                            if (polylinePoints[0] == polylinePoints[^1])
                            {
                                List<UnitPoint> thirdUnitPoints = [.. polylinePoints.Take(polylinePoints.Length - 1).Distinct()];
                                thirdUnitPoints.Add(polylinePoints[0]);
                                polylinePoints = [.. thirdUnitPoints];
                            }
                            else
                            {
                                polylinePoints = [.. polylinePoints.Distinct()];
                            }
                            secondDrawObjects.AddRange(PolyLineTool.GetLines(polylinePoints));
                            break;
                        }
                }
            }
            ArrangeShapesInStartEndFormat(ref secondDrawObjects);
            CommonEnums.EArc3PDirection eArc3PDirection = GetDirection(secondDrawObjects);
            secondDrawObjects = ArrangeShapesInContinuousOrder(secondDrawObjects, eArc3PDirection, keepIds: true);
            if (offsetShape.OffsetInside)
            {
                if (eArc3PDirection == CommonEnums.EArc3PDirection.kCW)
                {
                    eArc3PDirection = CommonEnums.EArc3PDirection.kCCW;
                    ReverseShapes(ref secondDrawObjects);
                }
            }
            else if (eArc3PDirection == CommonEnums.EArc3PDirection.kCCW)
            {
                eArc3PDirection = CommonEnums.EArc3PDirection.kCW;
                ReverseShapes(ref secondDrawObjects);
            }
            RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(secondDrawObjects);
            IReadOnlyList<int> indicesRectangleLineCurveIntersectionOnly = GetIndicesRectangleLineCurveIntersectionOnly(boundingRectangle, secondDrawObjects, stopAtFirst: true);
            if (indicesRectangleLineCurveIntersectionOnly.Count > 0 && indicesRectangleLineCurveIntersectionOnly[0] != 0)
            {
                int loopCount = indicesRectangleLineCurveIntersectionOnly[0];
                List<IDrawObject> addedEdges = [];
                for (int hitIndex = 0; hitIndex < loopCount; hitIndex++)
                {
                    IDrawObject secondDrawObject = secondDrawObjects[0].Clone();
                    AssignExistingObjectId(secondDrawObjects[0], secondDrawObject);
                    addedEdges.Add(secondDrawObject);
                    secondDrawObjects.RemoveAt(0);
                }
                secondDrawObjects.AddRange(addedEdges);
            }
            List<IDrawObject> clonedEdges = [.. secondDrawObjects.CloneWithSameId()];
            closeShape = CloseShapeTool.CreateCloseShapeFromShapes([.. secondDrawObjects])
                ?? throw new InvalidOperationException("The bevel contour must contain drawing objects.");
            for (int cloneIndex = 0; cloneIndex < secondDrawObjects.Count; cloneIndex++)
            {
                IBevel? bevel = secondDrawObjects[cloneIndex].ShapeParam.Bevel;
                switch (secondDrawObjects[cloneIndex].ObjectType)
                {
                    case CommonEnums.EShape.Curve:
                        {
                            CurveParameter shapeParam = (CurveParameter)secondDrawObjects[cloneIndex].ShapeParam;
                            shapeParam = OffsetHelper.OffsetCurve(shapeParam, offsetShape.OffsetBy, offsetShape.OffsetInside, eArc3PDirection);
                            if (shapeParam.Radius > 0.0)
                            {
                                secondDrawObjects[cloneIndex].ShapeParam = shapeParam;
                                secondDrawObjects[cloneIndex].ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(bevel);
                                break;
                            }
                            CurveParameter curveParameter = clonedEdges[cloneIndex].ShapeParam as CurveParameter
                                ?? throw new InvalidOperationException("A curve object must have a curve parameter.");
                            LineTool line = LineTool.GetLine(new LineParameter(curveParameter.StartPoint, curveParameter.EndPoint));
                            AssignExistingObjectId(secondDrawObjects[cloneIndex], line);
                            secondDrawObjects[cloneIndex] = line;
                            IDrawObject otherSecondDrawObject = line.Clone();
                            AssignExistingObjectId(line, otherSecondDrawObject);
                            otherSecondDrawObject.ShapeParam.IsGenerated = true;
                            clonedEdges[cloneIndex] = otherSecondDrawObject;
                            secondDrawObjects[cloneIndex].ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(bevel);
                            cloneIndex--;
                            break;
                        }
                    case CommonEnums.EShape.Line:
                        secondDrawObjects[cloneIndex].ShapeParam = OffsetHelper.OffsetLine((LineParameter)secondDrawObjects[cloneIndex].ShapeParam, offsetShape.OffsetBy, offsetShape.OffsetInside, closeShape);
                        secondDrawObjects[cloneIndex].ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(bevel);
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
            if (secondDrawObjects.Count < 2)
            {
                return null;
            }
            if (secondDrawObjects.Count == 2)
            {
                IDrawObject fourthDrawObject = secondDrawObjects[0];
                IDrawObject tenthDrawObject = secondDrawObjects[1];
                if (fourthDrawObject.ObjectType == CommonEnums.EShape.Line && tenthDrawObject.ObjectType == CommonEnums.EShape.Line)
                {
                    return null;
                }
            }
            IDrawObject? eleventhDrawObject = null;
            List<IDrawObject> fifthDrawObjects = [];
            List<IDrawObject>? joinedEdges = null;
            int pairIndex = 0;
            while (true)
            {
                if (pairIndex < secondDrawObjects.Count)
                {
                    int adjacentIndex = (pairIndex + 1) % secondDrawObjects.Count;
                    IDrawObject otherFirstDrawObject = secondDrawObjects[pairIndex];
                    IDrawObject thirdFirstDrawObject = secondDrawObjects[adjacentIndex];
                    if (otherFirstDrawObject.ObjectType == CommonEnums.EShape.Line && thirdFirstDrawObject.ObjectType == CommonEnums.EShape.Line)
                    {
                        LineTool lineTool = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, otherFirstDrawObject.ShapeParam);
                        AssignExistingObjectId(otherFirstDrawObject, lineTool);
                        AssignExistingBevelObjects(otherFirstDrawObject, lineTool);
                        LineTool shape = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, thirdFirstDrawObject.ShapeParam);
                        AssignExistingObjectId(thirdFirstDrawObject, shape);
                        AssignExistingBevelObjects(thirdFirstDrawObject, shape);
                        LineParameter lineParameter = (LineParameter)clonedEdges[pairIndex].ShapeParam;
                        joinedEdges = MeetLines(lineTool, shape, offsetShape.OffsetBy, offsetShape.OffsetInside, lineParameter.EndPoint, eArc3PDirection);
                    }
                    else if (otherFirstDrawObject.ObjectType == CommonEnums.EShape.Line && thirdFirstDrawObject.ObjectType == CommonEnums.EShape.Curve)
                    {
                        LineTool otherShape = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, otherFirstDrawObject.ShapeParam);
                        AssignExistingObjectId(otherFirstDrawObject, otherShape);
                        AssignExistingBevelObjects(otherFirstDrawObject, otherShape);
                        CurveTool curve = (CurveTool)ShapeFactory.CreateShape(CommonEnums.EShape.Curve, thirdFirstDrawObject.ShapeParam);
                        AssignExistingObjectId(thirdFirstDrawObject, curve);
                        AssignExistingBevelObjects(thirdFirstDrawObject, curve);
                        LineParameter otherLineParameter = (LineParameter)clonedEdges[pairIndex].ShapeParam;
                        joinedEdges = MeetLineCurve(otherShape, curve, offsetShape.OffsetBy, offsetShape.OffsetInside, otherLineParameter.EndPoint, eArc3PDirection);
                    }
                    else if (otherFirstDrawObject.ObjectType == CommonEnums.EShape.Curve && thirdFirstDrawObject.ObjectType == CommonEnums.EShape.Line)
                    {
                        CurveTool thirdShape = (CurveTool)ShapeFactory.CreateShape(CommonEnums.EShape.Curve, otherFirstDrawObject.ShapeParam);
                        AssignExistingObjectId(otherFirstDrawObject, thirdShape);
                        AssignExistingBevelObjects(otherFirstDrawObject, thirdShape);
                        LineTool fourthShape = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, thirdFirstDrawObject.ShapeParam);
                        AssignExistingObjectId(thirdFirstDrawObject, fourthShape);
                        AssignExistingBevelObjects(thirdFirstDrawObject, fourthShape);
                        CurveParameter otherCurveParameter = (CurveParameter)clonedEdges[pairIndex].ShapeParam;
                        joinedEdges = MeetCurveLine(eleventhDrawObject as CurveTool ?? thirdShape, fourthShape, offsetShape.OffsetBy, offsetShape.OffsetInside, otherCurveParameter.EndPoint, eArc3PDirection);
                    }
                    else if (otherFirstDrawObject.ObjectType == CommonEnums.EShape.Curve && thirdFirstDrawObject.ObjectType == CommonEnums.EShape.Curve)
                    {
                        CurveTool otherCurveTool = (CurveTool)ShapeFactory.CreateShape(CommonEnums.EShape.Curve, otherFirstDrawObject.ShapeParam);
                        AssignExistingObjectId(otherFirstDrawObject, otherCurveTool);
                        AssignExistingBevelObjects(otherFirstDrawObject, otherCurveTool);
                        CurveTool secondCurveTool = (CurveTool)ShapeFactory.CreateShape(CommonEnums.EShape.Curve, thirdFirstDrawObject.ShapeParam);
                        AssignExistingObjectId(thirdFirstDrawObject, secondCurveTool);
                        AssignExistingBevelObjects(thirdFirstDrawObject, secondCurveTool);
                        CurveParameter thirdCurveParameter = (CurveParameter)clonedEdges[pairIndex].ShapeParam;
                        joinedEdges = MeetCurveCurve(otherCurveTool, secondCurveTool, offsetShape.OffsetBy, offsetShape.OffsetInside, thirdCurveParameter.EndPoint, eArc3PDirection);
                    }
                    else if (otherFirstDrawObject.ObjectType == CommonEnums.EShape.Circle && thirdFirstDrawObject.ObjectType == CommonEnums.EShape.Circle)
                    {
                        joinedEdges ??= [];
                        joinedEdges.Add(otherFirstDrawObject);
                        joinedEdges.Add(thirdFirstDrawObject);
                    }
                    if (joinedEdges == null || joinedEdges.Count <= 0)
                    {
                        break;
                    }
                    if (pairIndex > 0)
                    {
                        IDrawObject previousDrawObject = eleventhDrawObject
                            ?? throw new InvalidOperationException("The previous offset segment must exist.");
                        UnitPoint[] array = joinedEdges[0].ShapeParam.Points;
                        if (otherFirstDrawObject.ObjectType == CommonEnums.EShape.Curve && ((CurveParameter)otherFirstDrawObject.ShapeParam).Direction == CommonEnums.EArc3PDirection.kCW)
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
                        joinedEdges[0].ShapeParam.Points = array;
                    }
                    if (joinedEdges.Count == 2)
                    {
                        fifthDrawObjects.Add(joinedEdges[0]);
                    }
                    else if (joinedEdges.Count > 2)
                    {
                        for (int joinedIndex = 0; joinedIndex < joinedEdges.Count - 1; joinedIndex++)
                        {
                            fifthDrawObjects.Add(joinedEdges[joinedIndex]);
                        }
                    }
                    eleventhDrawObject = joinedEdges.Last();
                    if (adjacentIndex == 0)
                    {
                        IDrawObject twelfthDrawObject = fifthDrawObjects.First();
                        UnitPoint[] points = twelfthDrawObject.ShapeParam.Points;
                        if (twelfthDrawObject.ObjectType == CommonEnums.EShape.Curve && ((CurveParameter)twelfthDrawObject.ShapeParam).Direction == CommonEnums.EArc3PDirection.kCW)
                        {
                            points =
                            [
                                eleventhDrawObject.ShapeParam.Points[2],
                                points[1],
                                points[0]
                            ];
                        }
                        else
                        {
                            ref UnitPoint otherReference = ref points[0];
                            otherReference = eleventhDrawObject.ShapeParam.Points[0];
                        }
                        twelfthDrawObject.ShapeParam.Points = points;
                    }
                    pairIndex++;
                    continue;
                }
                ResolveLoops(ref fifthDrawObjects);
                ReverseShapes(ref fifthDrawObjects);
                for (int resultIndex = 0; resultIndex < fifthDrawObjects.Count; resultIndex++)
                {
                    IDrawObject fourthFirstDrawObject = fifthDrawObjects[resultIndex];
                    if (fourthFirstDrawObject.ObjectType == CommonEnums.EShape.Curve)
                    {
                        ArcTool secondArcTool = ArcHelper.ConvertCurveToArc((CurveTool)fourthFirstDrawObject);
                        AssignExistingObjectId(fourthFirstDrawObject, secondArcTool);
                        fifthDrawObjects[resultIndex] = secondArcTool;
                    }
                }
                loopGroups.ForEach(collection =>
                {
                    fifthDrawObjects.AddRange(collection);
                });
                return fifthDrawObjects;
            }
            return null;
        }

        private static void AddShapeEndPoints(List<PointOfShape> pointOfShapes, IDrawObject drawObject)
        {
            PointOfShape pointOfShape = new()
            {
                DrawObject = drawObject,
                PointOfObject = GetStartPoint(drawObject),
                WhichPoint = CommonEnums.EShapePoints.Start
            };
            PointOfShape item = pointOfShape;
            pointOfShapes.Add(item);
            PointOfShape secondPointOfShape = new()
            {
                DrawObject = drawObject,
                PointOfObject = GetEndPoint(drawObject),
                WhichPoint = CommonEnums.EShapePoints.End
            };
            PointOfShape otherPointOfShape = secondPointOfShape;
            pointOfShapes.Add(otherPointOfShape);
        }

        public static UnitPoint GetStartPoint(IDrawObject? drawObject)
        {
            return GetEndpointCoordinates(drawObject)?.Start ?? UnitPoint.Empty;
        }

        public static UnitPoint GetEndPoint(IDrawObject? drawObject)
        {
            return GetEndpointCoordinates(drawObject)?.End ?? UnitPoint.Empty;
        }

        public static StartPointEndPointPair? GetStartPointEndPointPair(IDrawObject? drawObject)
        {
            return GetEndpointCoordinates(drawObject, useSplineSamples: true) is { } endpoints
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
                { ShapeParam: JointToolParameter { DrawingObjects: { Count: > 1 } pieces } } => GetJoinedEnds(pieces, useSplineSamples),
                _ => shape.ShapeParam?.Points is { Length: > 0 } points ? (points[0], points[^1]) : null
            };
        }

        /// <summary>
        /// Follows the pieces of a joined shape from the first to the last. Arcs always run the same way round, so after mirroring
        /// they stand against the direction of the shape.
        /// </summary>
        private static (UnitPoint Start, UnitPoint End)? GetJoinedEnds(List<IDrawObject> pieces, bool useSplineSamples)
        {
            List<(UnitPoint Start, UnitPoint End)> ends = [.. pieces.Select(piece => GetEndpointCoordinates(piece, useSplineSamples)).OfType<(UnitPoint, UnitPoint)>()];
            if (ends.Count == 0)
            {
                return null;
            }

            (UnitPoint start, UnitPoint at) = ends[0];
            if (ends.Count > 1 && Gap(start, ends[1]) < Gap(at, ends[1]))
            {
                (start, at) = (at, start);
            }

            foreach ((UnitPoint from, UnitPoint to) in ends.Skip(1))
            {
                at = PointHelper.Distance(at, to) < PointHelper.Distance(at, from) ? from : to;
            }
            return (start, at);

            static double Gap(UnitPoint point, (UnitPoint Start, UnitPoint End) piece)
            {
                return Math.Min(PointHelper.Distance(point, piece.Start), PointHelper.Distance(point, piece.End));
            }
        }

        public static List<StartPointEndPointPair?> GetStartPointEdnPointPairCollection(IReadOnlyList<IDrawObject> drawObjects)
        {
            ArgumentNullException.ThrowIfNull(drawObjects);
            StartPointEndPointPair?[] endpoints = new StartPointEndPointPair?[drawObjects.Count];
            _ = Parallel.For(0, drawObjects.Count, index =>
            {
                endpoints[index] = GetStartPointEndPointPair(drawObjects[index]);
            });
            return [.. endpoints];
        }

        public static List<List<IDrawObject>> ArrangeShapesInContinuousOrder(IReadOnlyList<IDrawObject> drawObjects, double tolerance, bool keepIds)
        {
            List<List<IDrawObject>> list = [];
            List<IDrawObject> otherDrawObjects = [.. drawObjects];
            ArgumentNullException.ThrowIfNull(drawObjects);
            for (int i = 0; i < drawObjects.Count; i++)
            {
                IDrawObject drawObject = drawObjects[i];
                if (drawObject.IsCloseShape)
                {
                    List<IDrawObject> thirdDrawObjects = [drawObject];
                    CloseShapeTool? closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(thirdDrawObjects, keepIds);
                    if (closeShapeTool != null)
                    {
                        _ = otherDrawObjects.Remove(drawObject);
                        list.Add([.. closeShapeTool.CloseShapeParam.DrawingObjects]);
                    }
                }
            }
            List<IDrawObject> fourthDrawObjects = [];
            for (int j = 0; j < otherDrawObjects.Count; j++)
            {
                IDrawObject otherDrawObject = otherDrawObjects[j];
                switch (otherDrawObject.ObjectType)
                {
                    case CommonEnums.EShape.Arc2:
                    case CommonEnums.EShape.Arc3:
                        otherDrawObject = ArcHelper.ConvertArc3ToCurve((Arc3Tool)otherDrawObject, keepIds);
                        fourthDrawObjects.Add(otherDrawObject);
                        break;
                    case CommonEnums.EShape.Arc:
                        otherDrawObject = ArcHelper.ConvertArcToCurve((ArcTool)otherDrawObject, keepIds);
                        fourthDrawObjects.Add(otherDrawObject);
                        break;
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
                        fourthDrawObjects.Add(otherDrawObject);
                        break;
                    case CommonEnums.EShape.Rectangle:
                    case CommonEnums.EShape.PolyLine:
                        {
                            UnitPoint[] polylinePoints = otherDrawObject.GetPolylinePoints(isAllPoints: true);
                            if (polylinePoints[0] == polylinePoints[^1])
                            {
                                List<UnitPoint> unitPoints = [.. polylinePoints.Take(polylinePoints.Length - 1).Distinct()];
                                unitPoints.Add(polylinePoints[0]);
                                polylinePoints = [.. unitPoints];
                            }
                            else
                            {
                                polylinePoints = [.. polylinePoints.Distinct()];
                            }
                            fourthDrawObjects.AddRange(PolyLineTool.GetLines(polylinePoints));
                            break;
                        }
                }
            }
            if (fourthDrawObjects.IsNullOrEmpty())
            {
                return list;
            }
            List<IDrawObject> pendingShapes = [.. fourthDrawObjects];
            double num = drawObjects.Min(Utils.CalculatePerimeter);
            if (num < tolerance)
            {
                tolerance = num / 2.0;
            }
            List<IDrawObject> orderedChain = [];
            for (int index = 0; index < pendingShapes.Count; index++)
            {
                IDrawObject thirdDrawObject = pendingShapes[index];
                UnitPoint[] otherPolylinePoints = thirdDrawObject.GetPolylinePoints(isAllPoints: false);
                UnitPoint unitPoint = otherPolylinePoints[0];
                UnitPoint otherUnitPoint = otherPolylinePoints[^1];
                _ = fourthDrawObjects.Remove(thirdDrawObject);
                orderedChain.Add(thirdDrawObject);
                for (int scanIndex = 0; scanIndex < fourthDrawObjects.Count; scanIndex++)
                {
                    IDrawObject fourthDrawObject = fourthDrawObjects[scanIndex];
                    UnitPoint[] secondPolylinePoints = fourthDrawObject.GetPolylinePoints(isAllPoints: false);
                    UnitPoint thirdUnitPoint = secondPolylinePoints[0];
                    UnitPoint fourthUnitPoint = secondPolylinePoints[^1];
                    if (otherUnitPoint.IsConnected(thirdUnitPoint, tolerance))
                    {
                        orderedChain.Add(fourthDrawObject);
                        _ = pendingShapes.Remove(fourthDrawObject);
                        otherUnitPoint = fourthUnitPoint;
                        _ = fourthDrawObjects.Remove(fourthDrawObject);
                        scanIndex = -1;
                    }
                    else if (otherUnitPoint.IsConnected(fourthUnitPoint, tolerance))
                    {
                        fourthDrawObject.ShapeParam.ChangeParameterOrder();
                        orderedChain.Add(fourthDrawObject);
                        _ = pendingShapes.Remove(fourthDrawObject);
                        otherUnitPoint = thirdUnitPoint;
                        _ = fourthDrawObjects.Remove(fourthDrawObject);
                        scanIndex = -1;
                    }
                    else if (unitPoint.IsConnected(fourthUnitPoint, tolerance))
                    {
                        orderedChain.Insert(0, fourthDrawObject);
                        _ = pendingShapes.Remove(fourthDrawObject);
                        unitPoint = thirdUnitPoint;
                        _ = fourthDrawObjects.Remove(fourthDrawObject);
                        scanIndex = -1;
                    }
                    else if (unitPoint.IsConnected(thirdUnitPoint, tolerance))
                    {
                        fourthDrawObject.ShapeParam.ChangeParameterOrder();
                        orderedChain.Insert(0, fourthDrawObject);
                        _ = pendingShapes.Remove(fourthDrawObject);
                        unitPoint = fourthUnitPoint;
                        _ = fourthDrawObjects.Remove(fourthDrawObject);
                        scanIndex = -1;
                    }
                }
                for (int chainIndex = 0; chainIndex < orderedChain.Count; chainIndex++)
                {
                    if (orderedChain[chainIndex] is CurveTool { ObjectType: CommonEnums.EShape.Curve } curve)
                    {
                        orderedChain[chainIndex] = ArcHelper.ConvertCurveToArc(curve, keepIds);
                    }
                }
                CloseShapeTool? closeShapeFromShapes = CloseShapeTool.CreateCloseShapeFromShapes(orderedChain);
                if (closeShapeFromShapes != null)
                {
                    list.Add([.. closeShapeFromShapes.CloseShapeParam.DrawingObjects]);
                    orderedChain.Clear();
                }
            }
            return list;
        }

        public static void ArrangeShapesInStartEndFormat(ref List<IDrawObject> drawObjects)
        {
            ArgumentNullException.ThrowIfNull(drawObjects);
            ConnectShapePair(ref drawObjects);
        }

        private static void ConnectShapePair(ref List<IDrawObject> drawObjects)
        {
            if (drawObjects.Count == 2)
            {
                IDrawObject drawObject = drawObjects[0];
                IDrawObject otherDrawObject = drawObjects[1];
                if (drawObject.ObjectType == CommonEnums.EShape.Circle || otherDrawObject.ObjectType == CommonEnums.EShape.Circle)
                {
                    return;
                }
                UnitPoint startPoint = GetStartPoint(drawObject);
                UnitPoint endPoint = GetEndPoint(drawObject);
                UnitPoint otherStartPoint = GetStartPoint(otherDrawObject);
                UnitPoint otherEndPoint = GetEndPoint(otherDrawObject);
                if (startPoint.IsConnected(otherEndPoint) && endPoint.IsConnected(otherStartPoint))
                {
                    return;
                }
                _ = new List<VertexConnection>();
                double naN = double.NaN;
                if (startPoint.IsConnected(otherEndPoint, CommonConstants.ArrangeTolerance, ref naN) && endPoint.IsConnected(otherStartPoint, CommonConstants.ArrangeTolerance, ref naN))
                {
                    return;
                }
            }
            for (int i = 0; i < drawObjects.Count - 1; i++)
            {
                IDrawObject drawObject = drawObjects[i];
                IDrawObject thirdDrawObject = drawObjects[i + 1];
                if (drawObject.ObjectType == CommonEnums.EShape.Circle || thirdDrawObject.ObjectType == CommonEnums.EShape.Circle)
                {
                    continue;
                }
                if (drawObject.ObjectType == CommonEnums.EShape.Line)
                {
                    if (thirdDrawObject.ObjectType == CommonEnums.EShape.Line)
                    {
                        ShapeOffsetHelper.ConnectLineToLine((LineTool)drawObject, (LineTool)thirdDrawObject);
                    }
                    else
                    {
                        ShapeOffsetHelper.ConnectLineToCurve((LineTool)drawObject, (CurveTool)thirdDrawObject, lineComesFirst: true);
                    }
                }
                else if (thirdDrawObject.ObjectType == CommonEnums.EShape.Line)
                {
                    ShapeOffsetHelper.ConnectLineToCurve((LineTool)thirdDrawObject, (CurveTool)drawObject, lineComesFirst: false);
                }
                else
                {
                    ConnectCurveToCurve((CurveTool)drawObject, (CurveTool)thirdDrawObject);
                }
            }
        }

        public static void ArrangeConnectedShapesInStartEndFormat(IDrawObject firstDrawObject, IDrawObject secondDrawObject)
        {
            if (firstDrawObject != null && secondDrawObject != null && !IsObjectsConnected(firstDrawObject, secondDrawObject, useFirstStart: false, useSecondStart: true))
            {
                if (IsObjectsConnected(firstDrawObject, secondDrawObject, useFirstStart: true, useSecondStart: true))
                {
                    firstDrawObject.ShapeParam.ChangeParameterOrder();
                }
                else if (IsObjectsConnected(firstDrawObject, secondDrawObject, useFirstStart: true, useSecondStart: false))
                {
                    firstDrawObject.ShapeParam.ChangeParameterOrder();
                    secondDrawObject.ShapeParam.ChangeParameterOrder();
                }
                else if (IsObjectsConnected(firstDrawObject, secondDrawObject, useFirstStart: false, useSecondStart: false))
                {
                    secondDrawObject.ShapeParam.ChangeParameterOrder();
                }
            }
        }

        public static List<IDrawObject> ArrangeShapesInContinuousOrder(IReadOnlyList<IDrawObject> drawObjects, CommonEnums.EArc3PDirection eArc3PDirection0)
        {
            List<IDrawObject> otherDrawObjects = [];
            ArgumentNullException.ThrowIfNull(drawObjects);
            for (int i = 0; i < drawObjects.Count; i++)
            {
                IDrawObject drawObject = drawObjects[i];
                switch (drawObject.ObjectType)
                {
                    case CommonEnums.EShape.Arc:
                        {
                            ArcTool arcTool = (ArcTool)drawObject;
                            drawObject = ArcHelper.ConvertArcToCurve(arcTool);
                            otherDrawObjects.Add(drawObject);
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
                        otherDrawObjects.Add(drawObject);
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
                            otherDrawObjects.AddRange(PolyLineTool.GetLines(polylinePoints));
                            break;
                        }
                }
            }
            if (otherDrawObjects != null && otherDrawObjects.Count != 0)
            {
                ArrangeShapesInStartEndFormat(ref otherDrawObjects);
                CommonEnums.EArc3PDirection direction = GetDirection(otherDrawObjects, [CommonEnums.EOperationMode.Loop]);
                if (eArc3PDirection0 != direction)
                {
                    ReverseShapes(ref otherDrawObjects);
                }
                return otherDrawObjects;
            }
            return otherDrawObjects ?? [];
        }

        public static List<IDrawObject> ArrangeShapesInContinuousOrder(IReadOnlyList<IDrawObject> drawObjects, CommonEnums.EArc3PDirection eArc3PDirection0, bool keepIds)
        {
            List<IDrawObject> otherDrawObjects = [];
            ArgumentNullException.ThrowIfNull(drawObjects);
            for (int i = 0; i < drawObjects.Count; i++)
            {
                IDrawObject drawObject = drawObjects[i];
                switch (drawObject.ObjectType)
                {
                    case CommonEnums.EShape.Arc:
                        {
                            ArcTool arcTool = (ArcTool)drawObject;
                            CurveTool curveTool = ArcHelper.ConvertArcToCurve(arcTool);
                            if (keepIds)
                            {
                                AssignExistingObjectId(drawObject, curveTool);
                            }
                            drawObject = curveTool;
                            otherDrawObjects.Add(drawObject);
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
                        otherDrawObjects.Add(drawObject);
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
                            otherDrawObjects.AddRange(PolyLineTool.GetLines(polylinePoints));
                            break;
                        }
                }
            }
            if (otherDrawObjects != null && otherDrawObjects.Count != 0)
            {
                ArrangeShapesInStartEndFormat(ref otherDrawObjects);
                CommonEnums.EArc3PDirection direction = GetDirection(otherDrawObjects, [CommonEnums.EOperationMode.Loop]);
                if (eArc3PDirection0 != direction)
                {
                    ReverseShapes(ref otherDrawObjects);
                }
                return otherDrawObjects;
            }
            return otherDrawObjects ?? [];
        }

        public static List<IDrawObject> ArrangeShapesInContinuousOrderExtended(List<IDrawObject> drawObjects, CommonEnums.EArc3PDirection eArc3PDirection0, double arrangeTolerance = 0.0001)
        {
            drawObjects = [.. drawObjects.Where(secondDrawObject => secondDrawObject.OperationMode.Mode != CommonEnums.EOperationMode.Marking)];
            drawObjects = [.. drawObjects.Where(secondDrawObject => secondDrawObject.OperationMode.Mode != CommonEnums.EOperationMode.OpenShape)];
            drawObjects = [.. drawObjects.Where(secondDrawObject => secondDrawObject.ObjectType != CommonEnums.EShape.Dimension)];
            drawObjects = [.. drawObjects.Where(secondDrawObject => secondDrawObject.ObjectType != CommonEnums.EShape.Insert)];
            drawObjects = [.. drawObjects.Where(secondDrawObject => secondDrawObject.ObjectType != CommonEnums.EShape.MText)];
            List<IDrawObject> otherDrawObjects = [];
            for (int num = 0; num < drawObjects.Count; num++)
            {
                IDrawObject drawObject = drawObjects[num];
                switch (drawObject.ObjectType)
                {
                    case CommonEnums.EShape.Arc:
                        drawObject = ArcHelper.ConvertArcToCurve((ArcTool)drawObject, keepId: true);
                        otherDrawObjects.Add(drawObject);
                        break;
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
                        otherDrawObjects.Add(drawObject);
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
                            otherDrawObjects.AddRange(PolyLineTool.GetLines(polylinePoints));
                            break;
                        }
                }
            }
            if (otherDrawObjects != null && otherDrawObjects.Count != 0)
            {
                List<CloseShapeTool> closeShapes = [];
                List<PointOfShape> pointOfShapes = [];
                otherDrawObjects.ForEach(secondDrawObject =>
                {
                    if (secondDrawObject.ObjectType != CommonEnums.EShape.Line || PointHelper.Distance(GetStartPoint(secondDrawObject), GetEndPoint(secondDrawObject)) != 0.0)
                    {
                        AddShapeEndPoints(pointOfShapes, secondDrawObject);
                    }
                });
                IDrawObject? otherDrawObject = null;
                UnitPoint otherUnitPoint = UnitPoint.Empty;
                CommonEnums.EShapePoints eShapePoints = CommonEnums.EShapePoints.Start;
                CloseShapeTool? closeShapeTool = null;
                bool flag = true;
                while (pointOfShapes.Count > 0)
                {
                    if (otherDrawObject == null)
                    {
                        int scanIndex = -1;
                        while (scanIndex < pointOfShapes.Count - 1)
                        {
                            scanIndex++;
                            if (pointOfShapes[scanIndex].DrawObject.OperationMode.Mode != CommonEnums.EOperationMode.Loop)
                            {
                                break;
                            }
                        }
                        otherDrawObject = pointOfShapes[scanIndex].DrawObject;
                        otherUnitPoint = pointOfShapes[scanIndex].PointOfObject;
                        eShapePoints = pointOfShapes[scanIndex].WhichPoint;
                        pointOfShapes.RemoveAt(scanIndex);
                        CloseShapeTool newCloseShapeTool = CreateSingleShapeContour(otherDrawObject);
                        closeShapeTool = newCloseShapeTool;
                        closeShapes.Add(newCloseShapeTool);
                    }
                    CloseShapeTool activeCloseShapeTool = closeShapeTool ?? throw new InvalidOperationException("The current close shape must be initialized before adding connected objects.");
                    int index = pointOfShapes.FindIndex(secondPointOfShape => secondPointOfShape.PointOfObject.IsConnected(otherUnitPoint, arrangeTolerance) && secondPointOfShape.DrawObject.OperationMode.Mode == CommonEnums.EOperationMode.Loop && secondPointOfShape.WhichPoint == CommonEnums.EShapePoints.End);
                    int currentIndex = index;
                    if (currentIndex == -1)
                    {
                        currentIndex = pointOfShapes.FindIndex(secondPointOfShape => secondPointOfShape.PointOfObject.IsConnected(otherUnitPoint, arrangeTolerance));
                    }
                    if (currentIndex == -1)
                    {
                        List<VertexConnection2> points = [];
                        for (int pointIndex = 0; pointIndex < pointOfShapes.Count; pointIndex++)
                        {
                            PointOfShape pointOfShape = pointOfShapes[pointIndex];
                            double distance = double.NaN;
                            if (pointOfShape.PointOfObject.IsConnected(otherUnitPoint, arrangeTolerance, ref distance))
                            {
                                points.Add(new VertexConnection2
                                {
                                    Index = pointIndex,
                                    Distance = distance
                                });
                            }
                        }
                        VertexConnection2? vertexConnection = points.FirstOrDefault(otherVertexConnection => otherVertexConnection.Distance == points.Min(secondVertexConnection => secondVertexConnection.Distance));
                        if (vertexConnection != null)
                        {
                            currentIndex = vertexConnection.Index;
                        }
                    }
                    if (currentIndex != -1)
                    {
                        _ = pointOfShapes[currentIndex];
                        IDrawObject thirdDrawObject = pointOfShapes[currentIndex].DrawObject;
                        if (eShapePoints == pointOfShapes[currentIndex].WhichPoint)
                        {
                            thirdDrawObject.ShapeParam.ChangeParameterOrder();
                        }
                        pointOfShapes.RemoveAt(currentIndex);
                        if (pointOfShapes.Count == 0)
                        {
                            break;
                        }
                        int matchIndex = pointOfShapes.FindIndex(secondPointOfShape => secondPointOfShape.DrawObject == thirdDrawObject);
                        if (matchIndex < 0)
                        {
                            otherDrawObject = null;
                            continue;
                        }
                        activeCloseShapeTool.CloseShapeParam.DrawingObjects.Insert(0, thirdDrawObject);
                        if (thirdDrawObject.OperationMode.Mode == CommonEnums.EOperationMode.Loop)
                        {
                            List<PointOfShape> otherPointOfShapes = [.. pointOfShapes.Where(secondPointOfShape => secondPointOfShape.DrawObject.OperationMode.Mode == CommonEnums.EOperationMode.Loop)];
                            PointOfShape otherPointOfShape = pointOfShapes[matchIndex];
                            UnitPoint thirdUnitPoint = otherPointOfShape.PointOfObject;
                            _ = otherPointOfShapes.RemoveAll(secondPointOfShape => secondPointOfShape.DrawObject == otherPointOfShape.DrawObject);
                            pointOfShapes.RemoveAt(matchIndex);
                            List<PointOfShape> thirdPointOfShapes = [.. otherPointOfShapes.Where(secondPointOfShape => secondPointOfShape.PointOfObject.IsConnected(thirdUnitPoint, arrangeTolerance))];
                            List<PointOfShape> fourthPointOfShapes = [];
                            int otherIndex;
                            for (otherIndex = 0; otherIndex < thirdPointOfShapes.Count; otherIndex++)
                            {
                                fourthPointOfShapes.AddRange([.. otherPointOfShapes.Where(secondPointOfShape => secondPointOfShape.DrawObject == thirdPointOfShapes[otherIndex].DrawObject)]);
                            }
                            fourthPointOfShapes.ForEach(item =>
                            {
                                _ = otherPointOfShapes.Remove(item);
                            });
                            for (int remainingIndex = 0; remainingIndex < fourthPointOfShapes.Count; remainingIndex++)
                            {
                                PointOfShape thirdPointOfShape = fourthPointOfShapes[remainingIndex];
                                List<PointOfShape> candidatePoints = [.. otherPointOfShapes.Where(secondPointOfShape => secondPointOfShape.PointOfObject.IsConnected(thirdPointOfShape.PointOfObject, arrangeTolerance))];
                                if (candidatePoints.Count == 0)
                                {
                                    continue;
                                }
                                candidatePoints.ForEach(item =>
                                {
                                    _ = otherPointOfShapes.Remove(item);
                                });
                                List<PointOfShape> secondPointOfShapes = [];
                                candidatePoints.ForEach(secondPointOfShape =>
                                {
                                    secondPointOfShapes.AddRange(otherPointOfShapes.Where(fifthPointOfShape => fifthPointOfShape.DrawObject == secondPointOfShape.DrawObject));
                                });
                                secondPointOfShapes.ForEach(item =>
                                {
                                    _ = otherPointOfShapes.Remove(item);
                                });
                                candidatePoints.AddRange(secondPointOfShapes);
                                fourthPointOfShapes.AddRange(candidatePoints);
                                if (otherPointOfShapes.Count == 0)
                                {
                                    break;
                                }
                            }
                            PointOfShape? fourthPointOfShape = null;
                            List<UnitPoint> unitPoints = [thirdUnitPoint];
                            List<UnitPoint> otherUnitPoints = unitPoints;
                            otherUnitPoints.AddRange(fourthPointOfShapes.Select(secondPointOfShape => secondPointOfShape.PointOfObject));
                            for (int sharedIndex = 0; sharedIndex < fourthPointOfShapes.Count; sharedIndex++)
                            {
                                PointOfShape sixthPointOfShape = fourthPointOfShapes[sharedIndex];
                                if (Enumerable.Count(otherUnitPoints, unitPoint => unitPoint.IsConnected(sixthPointOfShape.PointOfObject, arrangeTolerance)) <= 1)
                                {
                                    fourthPointOfShape = sixthPointOfShape;
                                    _ = fourthPointOfShapes.RemoveAll(secondPointOfShape => secondPointOfShape.DrawObject == sixthPointOfShape.DrawObject);
                                    break;
                                }
                            }
                            UnitPoint fourthUnitPoint = thirdUnitPoint;
                            for (int restartIndex = 0; restartIndex < fourthPointOfShapes.Count; restartIndex++)
                            {
                                PointOfShape? seventhPointOfShape = fourthPointOfShapes.FirstOrDefault(secondPointOfShape => secondPointOfShape.PointOfObject.IsConnected(fourthUnitPoint, arrangeTolerance) && secondPointOfShape.WhichPoint == eShapePoints);
                                if (seventhPointOfShape == null)
                                {
                                    seventhPointOfShape = fourthPointOfShapes.FirstOrDefault(secondPointOfShape => secondPointOfShape.PointOfObject.IsConnected(fourthUnitPoint, arrangeTolerance));
                                    if (seventhPointOfShape == null)
                                    {
                                        continue;
                                    }
                                }
                                _ = fourthPointOfShapes.Remove(seventhPointOfShape);
                                PointOfShape? eighthPointOfShape = fourthPointOfShapes.FirstOrDefault(secondPointOfShape => secondPointOfShape.DrawObject == seventhPointOfShape.DrawObject);
                                if (eighthPointOfShape != null)
                                {
                                    fourthUnitPoint = eighthPointOfShape.PointOfObject;
                                    _ = fourthPointOfShapes.Remove(eighthPointOfShape);
                                    activeCloseShapeTool.CloseShapeParam.DrawingObjects.Insert(0, seventhPointOfShape.DrawObject);
                                }
                                else
                                {
                                    fourthUnitPoint = seventhPointOfShape.PointOfObject;
                                }
                                _ = pointOfShapes.RemoveAll(secondPointOfShape => secondPointOfShape.DrawObject == seventhPointOfShape.DrawObject);
                                restartIndex = -1;
                            }
                            if (fourthPointOfShape == null)
                            {
                                otherDrawObject = null;
                                continue;
                            }
                            List<PointOfShape> relatedPoints = [.. pointOfShapes.Where(secondPointOfShape => secondPointOfShape.DrawObject == fourthPointOfShape.DrawObject)];
                            _ = relatedPoints.Remove(fourthPointOfShape);
                            relatedPoints.ForEach(item =>
                            {
                                _ = pointOfShapes.Remove(item);
                            });
                            matchIndex = pointOfShapes.IndexOf(fourthPointOfShape);
                            activeCloseShapeTool.CloseShapeParam.DrawingObjects.Insert(0, fourthPointOfShape.DrawObject);
                        }
                        PointOfShape ninthPointOfShape = pointOfShapes[matchIndex];
                        otherDrawObject = ninthPointOfShape.DrawObject;
                        otherUnitPoint = ninthPointOfShape.PointOfObject;
                        _ = pointOfShapes.Remove(ninthPointOfShape);
                        continue;
                    }
                    flag = false;
                    break;
                }
                if (flag && closeShapeTool is { } completedCloseShapeTool && completedCloseShapeTool.CloseShapeParam.DrawingObjects.Count > 0)
                {
                    otherDrawObjects = completedCloseShapeTool.CloseShapeParam.DrawingObjects;
                }
                CommonEnums.EArc3PDirection direction = GetDirection(otherDrawObjects, [CommonEnums.EOperationMode.Loop]);
                if (eArc3PDirection0 != direction)
                {
                    ReverseShapes(ref otherDrawObjects);
                }
                List<string?> texts = [];
                ArrangeLoopShapes(ref otherDrawObjects, texts, arrangeTolerance);
                return otherDrawObjects;
            }
            return otherDrawObjects ?? [];
        }

        private static void ArrangeLoopShapes(ref List<IDrawObject> drawObjects, List<string?>? texts, double arrangeTolerance)
        {
            if (!LoopHelper.HasLoops(drawObjects))
            {
                return;
            }
            bool flag = false;
            for (int i = 0; i < drawObjects.Count; i++)
            {
                IDrawObject drawObject = drawObjects[i];
                if (drawObject.OperationMode.Mode != CommonEnums.EOperationMode.Loop || (texts != null && texts.Any(loopId => loopId == drawObject.LoopId)))
                {
                    continue;
                }
                List<IDrawObject> loop = LoopHelper.GetLoop(drawObjects, drawObject.LoopId);
                if (loop == null)
                {
                    continue;
                }
                int previousIndex = GetPreviousIndex(i, drawObjects.Count);
                IDrawObject otherDrawObject = drawObjects[previousIndex];
                List<IDrawObject> list = OrderByConnectionFrom(loop, otherDrawObject, arrangeTolerance);
                if (list != null)
                {
                    drawObjects = ReplaceShapesAt(drawObjects, list, i);
                    texts ??= [];
                    texts.Add(drawObject.LoopId);
                    flag = true;
                    break;
                }
            }
            if (flag)
            {
                flag = false;
                ArrangeLoopShapes(ref drawObjects, texts, arrangeTolerance);
            }
        }

        private static List<IDrawObject> OrderByConnectionFrom(List<IDrawObject> drawObjects, IDrawObject otherDrawObject, double meetTolerance)
        {
            drawObjects = [.. drawObjects.OrderBy(drawObject => drawObject.ObjectIndex)];
            IDrawObject firstDrawObject = otherDrawObject;
            foreach (IDrawObject item in drawObjects)
            {
                if (IsObjectsConnected(firstDrawObject, item, useFirstStart: false, useSecondStart: true, meetTolerance))
                {
                    firstDrawObject = item;
                }
                else if (IsObjectsConnected(firstDrawObject, item, useFirstStart: false, useSecondStart: false, meetTolerance))
                {
                    item.ShapeParam.ChangeParameterOrder();
                    firstDrawObject = item;
                }
            }
            return drawObjects;
        }

        private static List<IDrawObject> ReplaceShapesAt(List<IDrawObject> firstDrawObjects, List<IDrawObject> secondDrawObjects, int insertIndex)
        {
            secondDrawObjects.ForEach(otherDrawObject =>
            {
                IDrawObject? drawObject = firstDrawObjects.FirstOrDefault(candidate => candidate.Id == otherDrawObject.Id);
                if (drawObject != null)
                {
                    _ = firstDrawObjects.Remove(drawObject);
                }
            });
            firstDrawObjects.InsertRange(insertIndex, secondDrawObjects);
            return firstDrawObjects;
        }

        public static List<IDrawObject> ArrangeShapesInOrderAsPerReference(CloseShapeTool? closeShape, List<IDrawObject> drawObjects)
        {
            if (closeShape != null && !drawObjects.IsNullOrEmpty())
            {
                CommonEnums.EArc3PDirection eArc3PDirection = (!closeShape.IsOuterShape) ? CommonEnums.EArc3PDirection.kCCW : CommonEnums.EArc3PDirection.kCW;
                List<IDrawObject> otherDrawObjects = closeShape.CloseShapeParam.DrawingObjects.CloneWithSameId();
                otherDrawObjects = ArrangeShapesInContinuousOrder(otherDrawObjects, eArc3PDirection, keepIds: true);
                List<IDrawObject> list = ConvertShapesToLinesAndCurves(drawObjects, keepArcIds: true);
                List<IDrawObject> thirdDrawObjects = [];
                using (List<IDrawObject>.Enumerator enumerator = list.GetEnumerator())
                {
                    while (enumerator.MoveNext())
                    {
                        Func<IDrawObject, bool>? func = null;
                        IDrawObject secondDrawObject = enumerator.Current;
                        List<IDrawObject> source = otherDrawObjects;
                        func = thirdDrawObject => thirdDrawObject.Id == secondDrawObject.Id;
                        IDrawObject? drawObject = source.FirstOrDefault(func);
                        if (drawObject == null)
                        {
                            thirdDrawObjects.Add(secondDrawObject);
                        }
                        else
                        {
                            OrderShape(drawObject, secondDrawObject);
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
                if (!thirdDrawObjects.IsNullOrEmpty())
                {
                    foreach (IDrawObject item in thirdDrawObjects)
                    {
                        if (item.OperationMode.Mode == CommonEnums.EOperationMode.Loop)
                        {
                            continue;
                        }
                        UnitPoint startPoint = GetStartPoint(item);
                        UnitPoint endPoint = GetEndPoint(item);
                        foreach (IDrawObject otherDrawObject in list)
                        {
                            if (otherDrawObject != item && IsObjectsConnected(otherDrawObject, item, CommonConstants.MeetTolerance))
                            {
                                UnitPoint otherStartPoint = GetStartPoint(otherDrawObject);
                                UnitPoint otherEndPoint = GetEndPoint(otherDrawObject);
                                if (otherEndPoint.EqualsInPrecision(endPoint, CommonConstants.MeetTolerance) || otherStartPoint.EqualsInPrecision(startPoint, CommonConstants.MeetTolerance))
                                {
                                    item.ShapeParam.ChangeParameterOrder();
                                    break;
                                }
                            }
                        }
                    }
                }
                List<List<IDrawObject>> fourthDrawObjects = [];
                List<IDrawObject> visitedShapes = [];
                for (int num = 0; num < list.Count - 1; num++)
                {
                    IDrawObject firstDrawObject = list[num];
                    if (!visitedShapes.Exists(thirdDrawObject => thirdDrawObject == firstDrawObject))
                    {
                        visitedShapes.Add(firstDrawObject);
                    }
                    int nextIndex = GetNextIndex(num, list.Count);
                    IDrawObject otherSecondDrawObject = list[nextIndex];
                    if (!IsObjectsConnected(firstDrawObject, otherSecondDrawObject, useFirstStart: false, useSecondStart: true, CommonConstants.MeetTolerance))
                    {
                        fourthDrawObjects.Add([.. visitedShapes]);
                        visitedShapes.Clear();
                        if (!visitedShapes.Exists(thirdDrawObject => thirdDrawObject == otherSecondDrawObject))
                        {
                            visitedShapes.Add(otherSecondDrawObject);
                        }
                    }
                    else if (!visitedShapes.Exists(thirdDrawObject => thirdDrawObject == otherSecondDrawObject))
                    {
                        visitedShapes.Add(otherSecondDrawObject);
                    }
                    if (nextIndex == list.Count - 1)
                    {
                        fourthDrawObjects.Add([.. visitedShapes]);
                    }
                }
                int lastChainIndex = fourthDrawObjects.Count - 1;
                for (int index = 0; index < fourthDrawObjects.Count; index++)
                {
                    int otherNextIndex = GetNextIndex(lastChainIndex, fourthDrawObjects.Count);
                    if (lastChainIndex != otherNextIndex)
                    {
                        List<IDrawObject> lastChain = fourthDrawObjects[lastChainIndex];
                        List<IDrawObject> followingChain = fourthDrawObjects[otherNextIndex];
                        IDrawObject? otherFirstDrawObject = lastChain.LastOrDefault();
                        IDrawObject? thirdSecondDrawObject = followingChain.FirstOrDefault();
                        if (otherFirstDrawObject != null && thirdSecondDrawObject != null && IsObjectsConnected(otherFirstDrawObject, thirdSecondDrawObject, CommonConstants.MeetTolerance))
                        {
                            lastChain.AddRange(followingChain);
                            _ = fourthDrawObjects.Remove(followingChain);
                            index = -1;
                            lastChainIndex = fourthDrawObjects.Count - 1;
                        }
                        else
                        {
                            lastChainIndex = otherNextIndex;
                        }
                    }
                }
                List<IDrawObject> secondDrawObjects = [];
                fourthDrawObjects.ForEach(secondDrawObjects.AddRange);
                return secondDrawObjects;
            }
            return drawObjects ?? [];
        }

        public static void OrderShape(IDrawObject firstDrawObject, IDrawObject secondDrawObject)
        {
            ArgumentNullException.ThrowIfNull(firstDrawObject);
            ArgumentNullException.ThrowIfNull(secondDrawObject);

            if (firstDrawObject is { ObjectType: CommonEnums.EShape.Line, ShapeParam: LineParameter firstLine })
            {
                if (secondDrawObject is { ObjectType: CommonEnums.EShape.Line, ShapeParam: LineParameter secondLine })
                {
                    double firstAngle = RoundToOneDecimal(firstLine.Angle) % 360.0;
                    double secondAngle = RoundToOneDecimal(secondLine.Angle) % 360.0;
                    if (!firstAngle.Equals(secondAngle) && AreBridgeLinesCrossing(firstDrawObject, secondDrawObject))
                    {
                        secondLine.ChangeParameterOrder();
                    }
                }
                else if (secondDrawObject is { ObjectType: CommonEnums.EShape.Curve, ShapeParam: CurveParameter secondCurve })
                {
                    LineTool chord = LineTool.GetLine(new LineParameter(secondCurve.StartPoint, secondCurve.EndPoint));
                    double firstAngle = RoundToOneDecimal(firstLine.Angle) % 360.0;
                    double chordAngle = RoundToOneDecimal(chord.LineParam.Angle) % 360.0;
                    if (!firstAngle.Equals(chordAngle) && AreBridgeLinesCrossing(firstDrawObject, chord))
                    {
                        secondCurve.ChangeParameterOrder();
                    }
                }
            }
            else if (firstDrawObject is { ObjectType: CommonEnums.EShape.Curve, ShapeParam: CurveParameter firstCurve })
            {
                if (secondDrawObject is { ObjectType: CommonEnums.EShape.Curve, ShapeParam: CurveParameter secondCurve })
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
                else if (secondDrawObject is { ObjectType: CommonEnums.EShape.Line, ShapeParam: LineParameter secondLine })
                {
                    LineTool chord = LineTool.GetLine(new LineParameter(firstCurve.StartPoint, firstCurve.EndPoint));
                    double chordAngle = RoundToOneDecimal(chord.LineParam.Angle) % 360.0;
                    double secondAngle = RoundToOneDecimal(secondLine.Angle) % 360.0;
                    if (!chordAngle.Equals(secondAngle) && AreBridgeLinesCrossing(chord, secondDrawObject))
                    {
                        secondLine.ChangeParameterOrder();
                    }
                }
            }
        }

        private static double RoundToOneDecimal(double angle)
        {
            return angle.Round(1);
        }

        private static bool AreBridgeLinesCrossing(IDrawObject firstDrawObject, IDrawObject secondDrawObject)
        {
            LineTool line = LineTool.GetLine(new LineParameter(firstDrawObject.ShapeParam.Points.First(), secondDrawObject.ShapeParam.Points.First()));
            LineTool otherLine = LineTool.GetLine(new LineParameter(firstDrawObject.ShapeParam.Points.Last(), secondDrawObject.ShapeParam.Points.Last()));
            CollisionStatus collisionStatus = IntersectionHelper.LineLineIntersection(line.LineParam, otherLine.LineParam, 0.0001);
            return collisionStatus.Intersection != CollisionStatus.IntersectionStatus.NoIntersection;
        }

        private static CloseShapeTool CreateSingleShapeContour(IDrawObject drawObject)
        {
            CloseShapeParameter closeShapeParameter = new();
            closeShapeParameter.DrawingObjects.Add(drawObject);
            CloseShapeTool closeShapeTool = (CloseShapeTool)ShapeFactory.CreateShape(CommonEnums.EShape.ClosedShape, closeShapeParameter);
            closeShapeTool.OperationMode = drawObject.OperationMode;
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
            list.ForEach(closeShape =>
            {
                if (closeShape.CloseShapeParam.DrawingObjects.Count != 1)
                {
                    closeShape.CloseShapeParam.DrawingObjects = ArrangeShapesInContinuousOrder(closeShape.CloseShapeParam.DrawingObjects, direction);
                    for (int i = 0; i < closeShape.CloseShapeParam.DrawingObjects.Count; i++)
                    {
                        IDrawObject drawObject = closeShape.CloseShapeParam.DrawingObjects[i];
                        if (drawObject.ObjectType == CommonEnums.EShape.Curve)
                        {
                            closeShape.CloseShapeParam.DrawingObjects[i] = ArcHelper.ConvertCurveToArc((CurveTool)drawObject);
                        }
                    }
                }
            });
            return list;
        }

        public static List<List<IDrawObject>>? MergeShapesAccordingToConnection(List<List<IDrawObject>>? chains, bool useFirstStart, bool useSecondStart, double meetTolerance = 0.01)
        {
            if (chains != null && chains.Count != 0)
            {
                for (int i = 0; i < chains.Count; i++)
                {
                    List<IDrawObject> drawObjects = chains[i];
                    if (drawObjects != null && drawObjects.Count != 0)
                    {
                        IDrawObject drawObject = drawObjects.Last();
                        List<List<IDrawObject>> otherDrawObjects = [.. chains.Where(chain => chain != drawObjects)];
                        List<IDrawObject>? list = FindConnectedGroup(drawObject, otherDrawObjects, useFirstStart, useSecondStart, meetTolerance);
                        if (list != null && list.Count != 0)
                        {
                            drawObjects.AddRange(list);
                            _ = chains.Remove(list);
                            i--;
                        }
                    }
                }
                _ = chains.RemoveAll(chain => chain == null || chain.Count == 0);
                return chains;
            }
            return null;
        }

        public static List<IDrawObject> ReOrderShapes(int startIndex, IReadOnlyList<IDrawObject> drawObjects)
        {
            List<IDrawObject> list = [.. drawObjects.Skip(startIndex), .. drawObjects.Take(startIndex)];
            return list;
        }

        internal static List<int> GetConnectedShapeIndices(IDrawObject drawObject, List<IDrawObject> drawObjects)
        {
            List<int> list = [];
            if (drawObject != null && !drawObjects.IsNullOrEmpty())
            {
                for (int i = 0; i < drawObjects.Count; i++)
                {
                    if (IsObjectsConnected(drawObject, drawObjects[i]))
                    {
                        list.Add(i);
                    }
                }
                list.Sort();
                return list;
            }
            return list;
        }

        internal static IDrawObject? FindConnectedShape(IDrawObject? firstDrawObject, bool useFirstStart, bool useSecondStart, List<IDrawObject> drawObjects, double meetTolerance = 0.01)
        {
            if (firstDrawObject != null && drawObjects != null && drawObjects.Count != 0)
            {
                int num = 0;
                IDrawObject drawObject;
                while (true)
                {
                    if (num < drawObjects.Count)
                    {
                        drawObject = drawObjects[num];
                        if (drawObject != null && !(firstDrawObject.Id == drawObject.Id) && IsObjectsConnected(firstDrawObject, drawObject, useFirstStart, useSecondStart, meetTolerance))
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

        internal static List<IDrawObject> GetConnectedChain(IDrawObject drawObject, bool useFirstStart, bool useSecondStart, List<IDrawObject> drawObjects, double meetTolerance = 0.01)
        {
            List<IDrawObject> secondDrawObjects = [];
            return CollectConnectedShapes(drawObject, useFirstStart, useSecondStart, drawObjects, secondDrawObjects, meetTolerance);
        }

        internal static List<List<IDrawObject>> ChainSegmentGroups(List<List<IDrawObject>> firstDrawObjects, List<List<IDrawObject>> secondDrawObjects, bool useFirstStart, bool useSecondStart, double meetTolerance = 0.01)
        {
            if (firstDrawObjects != null && firstDrawObjects.Count != 0)
            {
                secondDrawObjects ??= [];
                List<IDrawObject>? list = secondDrawObjects.LastOrDefault();
                if (list == null)
                {
                    List<IDrawObject> item = firstDrawObjects.First();
                    secondDrawObjects.Add(item);
                    _ = firstDrawObjects.Remove(item);
                    list = secondDrawObjects.LastOrDefault();
                }
                if (list == null)
                {
                    return secondDrawObjects;
                }
                IDrawObject? drawObject = list.LastOrDefault();
                List<IDrawObject>? connectedGroup = FindConnectedGroup(drawObject, firstDrawObjects, useFirstStart, useSecondStart, meetTolerance);
                if (connectedGroup != null)
                {
                    secondDrawObjects.Add([.. connectedGroup]);
                    _ = firstDrawObjects.Remove(connectedGroup);
                    secondDrawObjects = ChainSegmentGroups(firstDrawObjects, secondDrawObjects, useFirstStart, useSecondStart, meetTolerance);
                }
                return secondDrawObjects;
            }
            return secondDrawObjects;
        }

        internal static List<CloseShapeTool> ChainContours(List<CloseShapeTool> firstCloseShapes, List<CloseShapeTool> secondCloseShapes, bool useFirstStart, bool useSecondStart, double meetTolerance = 0.01)
        {
            if (firstCloseShapes != null && firstCloseShapes.Count != 0)
            {
                CloseShapeTool? closeShapeTool = secondCloseShapes.LastOrDefault();
                if (closeShapeTool == null)
                {
                    CloseShapeTool item = firstCloseShapes.First();
                    secondCloseShapes.Add(item);
                    _ = firstCloseShapes.Remove(item);
                    closeShapeTool = secondCloseShapes.LastOrDefault();
                }
                if (closeShapeTool == null)
                {
                    return secondCloseShapes;
                }
                IDrawObject? drawObject = closeShapeTool.CloseShapeParam.DrawingObjects.LastOrDefault();
                CloseShapeTool? connectedContour = FindConnectedContour(drawObject, firstCloseShapes, useFirstStart, useSecondStart, meetTolerance);
                if (connectedContour != null)
                {
                    secondCloseShapes.Add(connectedContour);
                    _ = firstCloseShapes.Remove(connectedContour);
                    secondCloseShapes = ChainContours(firstCloseShapes, secondCloseShapes, useFirstStart, useSecondStart, meetTolerance);
                }
                return secondCloseShapes;
            }
            return secondCloseShapes;
        }

        internal static CloseShapeTool? FindConnectedContour(IDrawObject? firstDrawObject, List<CloseShapeTool> closeShapes, bool useFirstStart, bool useSecondStart, double meetTolerance = 0.01)
        {
            if (firstDrawObject == null)
            {
                return null;
            }
            foreach (CloseShapeTool item in closeShapes)
            {
                if (item != null)
                {
                    List<IDrawObject> drawingObjects = item.CloseShapeParam.DrawingObjects;
                    IDrawObject? secondDrawObject = useSecondStart ? drawingObjects.FirstOrDefault() : drawingObjects.LastOrDefault();
                    if (secondDrawObject != null && IsObjectsConnected(firstDrawObject, secondDrawObject, useFirstStart, useSecondStart, meetTolerance))
                    {
                        return item;
                    }
                }
            }
            return null;
        }

        internal static List<IDrawObject>? FindConnectedGroup(IDrawObject? firstDrawObject, List<List<IDrawObject>> drawObjects, bool useFirstStart, bool useSecondStart, double meetTolerance = 0.01)
        {
            if (firstDrawObject != null && drawObjects != null && drawObjects.Count != 0)
            {
                foreach (List<IDrawObject> item in drawObjects)
                {
                    IDrawObject? secondDrawObject = useSecondStart ? item.FirstOrDefault() : item.LastOrDefault();
                    if (secondDrawObject != null && IsObjectsConnected(firstDrawObject, secondDrawObject, useFirstStart, useSecondStart, meetTolerance))
                    {
                        return item;
                    }
                }
                return null;
            }
            return null;
        }

        private static List<IDrawObject> CollectConnectedShapes(IDrawObject? otherDrawObject, bool useFirstStart, bool useSecondStart, List<IDrawObject> firstDrawObjects, List<IDrawObject> secondDrawObjects, double meetTolerance)
        {
            if (otherDrawObject == null)
            {
                return secondDrawObjects;
            }
            if (firstDrawObjects != null && firstDrawObjects.Count != 0)
            {
                IDrawObject? drawObject = FindConnectedShape(otherDrawObject, useFirstStart, useSecondStart, firstDrawObjects, meetTolerance);
                if (drawObject == null)
                {
                    return secondDrawObjects;
                }
                secondDrawObjects.Add(drawObject);
                _ = firstDrawObjects.Remove(drawObject);
                secondDrawObjects = CollectConnectedShapes(secondDrawObjects.LastOrDefault(), useFirstStart, useSecondStart, firstDrawObjects, secondDrawObjects, meetTolerance);
                return secondDrawObjects;
            }
            return secondDrawObjects;
        }

        public static bool IsObjectsConnected(IDrawObject? firstDrawObject, IDrawObject? secondDrawObject, double meetTolerance = 0.01)
        {
            if (firstDrawObject != null && secondDrawObject != null)
            {
                UnitPoint startPoint = GetStartPoint(firstDrawObject);
                UnitPoint endPoint = GetEndPoint(firstDrawObject);
                UnitPoint otherStartPoint = GetStartPoint(secondDrawObject);
                UnitPoint otherEndPoint = GetEndPoint(secondDrawObject);
                return startPoint.EqualsInPrecision(otherStartPoint, meetTolerance) || startPoint.EqualsInPrecision(otherEndPoint, meetTolerance) || endPoint.EqualsInPrecision(otherStartPoint, meetTolerance) || endPoint.EqualsInPrecision(otherEndPoint, meetTolerance);
            }
            return false;
        }

        public static bool IsObjectsConnected(IDrawObject firstDrawObject, IDrawObject secondDrawObject, bool fromStart, double tolerance = 0.01)
        {
            UnitPoint empty = !fromStart ? GetEndPoint(firstDrawObject) : GetStartPoint(firstDrawObject);
            UnitPoint startPoint = GetStartPoint(secondDrawObject);
            UnitPoint endPoint = GetEndPoint(secondDrawObject);
            return empty.EqualsInPrecision(startPoint, tolerance) || empty.EqualsInPrecision(endPoint, tolerance);
        }

        public static bool IsObjectsConnected(IDrawObject firstDrawObject, IDrawObject secondDrawObject, bool useFirstStart, bool useSecondStart, double meetTolerance = 0.01)
        {
            UnitPoint startPoint = GetStartPoint(firstDrawObject);
            UnitPoint endPoint = GetEndPoint(firstDrawObject);
            UnitPoint otherStartPoint = GetStartPoint(secondDrawObject);
            UnitPoint otherEndPoint = GetEndPoint(secondDrawObject);
            if (useFirstStart && useSecondStart)
            {
                if (startPoint.EqualsInPrecision(otherStartPoint, meetTolerance))
                {
                    return true;
                }
            }
            else if (!useFirstStart && !useSecondStart)
            {
                if (endPoint.EqualsInPrecision(otherEndPoint, meetTolerance))
                {
                    return true;
                }
            }
            else if (useFirstStart && !useSecondStart)
            {
                if (startPoint.EqualsInPrecision(otherEndPoint, meetTolerance))
                {
                    return true;
                }
            }
            else if (!useFirstStart && useSecondStart && endPoint.EqualsInPrecision(otherStartPoint, meetTolerance))
            {
                return true;
            }
            return false;
        }

        public static bool IsObjectConnected(UnitPoint unitPoint, IDrawObject drawObject, bool atStart, double tolerance = 0.01)
        {
            if (atStart)
            {
                UnitPoint startPoint = GetStartPoint(drawObject);
                if (unitPoint.EqualsInPrecision(startPoint, tolerance))
                {
                    return true;
                }
            }
            else
            {
                UnitPoint endPoint = GetEndPoint(drawObject);
                if (unitPoint.EqualsInPrecision(endPoint, tolerance))
                {
                    return true;
                }
            }
            return false;
        }

        public static List<IDrawObject> SplitObject(UnitPoint unitPoint, IDrawObject drawObject, double tolerance = 0.01)
        {
            List<IDrawObject> list = [];
            ArgumentNullException.ThrowIfNull(drawObject);
            switch (drawObject)
            {
                case CurveTool otherCurve when otherCurve.ObjectType == CommonEnums.EShape.Curve:
                    {
                        CurveTool curveTool = otherCurve;
                        if (curveTool.CurveParam.StartPoint.EqualsInPrecision4(curveTool.CurveParam.EndPoint))
                        {
                            return list;
                        }
                        if (!unitPoint.EqualsInPrecision(curveTool.CurveParam.StartPoint, tolerance) && !unitPoint.EqualsInPrecision(curveTool.CurveParam.EndPoint, tolerance))
                        {
                            CurveTool curve = CurveTool.GetCurve(new CurveParameter(curveTool.CurveParam.CenterPoint, curveTool.CurveParam.Radius, curveTool.CurveParam.StartPoint, unitPoint, curveTool.CurveParam.Direction));
                            CurveTool secondCurve = CurveTool.GetCurve(new CurveParameter(curveTool.CurveParam.CenterPoint, curveTool.CurveParam.Radius, unitPoint, curveTool.CurveParam.EndPoint, curveTool.CurveParam.Direction));
                            list.Add(curve);
                            list.Add(secondCurve);
                        }
                        else
                        {
                            list.Add(curveTool);
                        }
                        break;
                    }
                case { ObjectType: CommonEnums.EShape.Line }:
                    {
                        if (drawObject is not LineTool lineTool)
                        {
                            break;
                        }
                        if (!unitPoint.EqualsInPrecision(lineTool.LineParam.StartPoint, tolerance) && !unitPoint.EqualsInPrecision(lineTool.LineParam.EndPoint, tolerance))
                        {
                            LineTool line = LineTool.GetLine(new LineParameter(lineTool.LineParam.StartPoint, unitPoint));
                            LineTool otherLine = LineTool.GetLine(new LineParameter(unitPoint, lineTool.LineParam.EndPoint));
                            list.Add(line);
                            list.Add(otherLine);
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
                        double num = LineHelper.LineAngle(circleTool.CircleParam.CenterPoint, unitPoint);
                        double endAngle = (num + 180.0) % 360.0;
                        CurveParameter curveParameter = new(circleTool.CircleParam.CenterPoint, circleTool.CircleParam.Radius, num, endAngle)
                        {
                            Direction = CommonEnums.EArc3PDirection.kCW
                        };
                        CurveParameter secondCurveParameter = curveParameter;
                        CurveTool curve = CurveTool.GetCurve(secondCurveParameter);
                        CurveParameter otherCurveParameter = new(circleTool.CircleParam.CenterPoint, circleTool.CircleParam.Radius, endAngle, num)
                        {
                            Direction = CommonEnums.EArc3PDirection.kCW
                        };
                        CurveParameter thirdCurveParameter = otherCurveParameter;
                        CurveTool secondCurve = CurveTool.GetCurve(thirdCurveParameter);
                        list.Add(curve);
                        list.Add(secondCurve);
                        break;
                    }
                default:
                    break;
            }
            return list;
        }

        public static UnitPoint GetConnectionPoint(IDrawObject firstDrawObject, IDrawObject secondDrawObject, double camCorrectCountourTolerance = 0.01)
        {
            ArgumentNullException.ThrowIfNull(firstDrawObject);
            if (firstDrawObject.ObjectType == CommonEnums.EShape.Circle)
            {
                return UnitPoint.Empty;
            }

            ArgumentNullException.ThrowIfNull(secondDrawObject);
            if (secondDrawObject.ObjectType != CommonEnums.EShape.Circle)
            {
                UnitPoint startPoint = GetStartPoint(firstDrawObject);
                UnitPoint endPoint = GetEndPoint(firstDrawObject);
                UnitPoint otherStartPoint = GetStartPoint(secondDrawObject);
                UnitPoint otherEndPoint = GetEndPoint(secondDrawObject);
                return !startPoint.EqualsInPrecision(otherStartPoint, camCorrectCountourTolerance) && !startPoint.EqualsInPrecision(otherEndPoint, camCorrectCountourTolerance)
                    ? !endPoint.EqualsInPrecision(otherStartPoint, camCorrectCountourTolerance) && !endPoint.EqualsInPrecision(otherEndPoint, camCorrectCountourTolerance)
                        ? UnitPoint.Empty
                        : endPoint
                    : startPoint;
            }
            return UnitPoint.Empty;
        }

        public static void AssignExistingObjectId(IDrawObject? firstDrawObject, IDrawObject? secondDrawObject)
        {
            if (firstDrawObject != null && secondDrawObject != null)
            {
                secondDrawObject.Id = firstDrawObject.Id;
            }
        }

        public static void AssignExistingFamilyId(IDrawObject? firstDrawObject, IDrawObject? secondDrawObject)
        {
            if (firstDrawObject != null && secondDrawObject != null)
            {
                secondDrawObject.FamilyId = firstDrawObject.FamilyId;
            }
        }

        public static void AssignExistingBevelObjects(IDrawObject firstDrawObject, IDrawObject secondDrawObject)
        {
            ArgumentNullException.ThrowIfNull(secondDrawObject);
            ArgumentNullException.ThrowIfNull(firstDrawObject);
            secondDrawObject.BevelObjects.TopBevelObject = firstDrawObject.BevelObjects.TopBevelObject;
            secondDrawObject.BevelObjects.BottomBevelObject = firstDrawObject.BevelObjects.BottomBevelObject;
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

        [return: NotNullIfNotNull(nameof(closeShape))]
        public static CloseShapeTool? CloneCloseShapeWithSameId(CloseShapeTool? closeShape)
        {
            if (closeShape == null)
            {
                return null;
            }
            List<IDrawObject> collection = closeShape.CloseShapeParam.DrawingObjects.CloneWithSameId();
            CloseShapeTool closeShapeTool = (CloseShapeTool)closeShape.Clone();
            closeShapeTool.Id = closeShape.Id;
            closeShapeTool.IsOuterShape = closeShape.IsOuterShape;
            closeShapeTool.IsTopBevelDirty = closeShape.IsTopBevelDirty;
            closeShapeTool.IsBottomBevelDirty = closeShape.IsBottomBevelDirty;
            closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
            closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(collection);
            return closeShapeTool;
        }

        [return: NotNullIfNotNull(nameof(drawObjects))]
        private static List<IDrawObject>? CloneShapesWithSameId(List<IDrawObject>? drawObjects)
        {
            if (drawObjects == null)
            {
                return null;
            }
            List<IDrawObject> list = [];
            foreach (IDrawObject item in drawObjects)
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

        [return: NotNullIfNotNull(nameof(closeShape))]
        public static CloseShapeTool? CloneCloseShapeWithSameId(CloseShapeTool? closeShape, bool includeBevels)
        {
            if (closeShape == null)
            {
                return null;
            }
            if (!includeBevels)
            {
                return CloneCloseShapeWithSameId(closeShape);
            }
            CloseShapeTool closeShapeTool = (CloseShapeTool)closeShape.Clone();
            closeShapeTool.Id = closeShape.Id;
            closeShapeTool.IsTopBevelDirty = closeShape.IsTopBevelDirty;
            closeShapeTool.IsBottomBevelDirty = closeShape.IsBottomBevelDirty;
            CloseShapeTool? topBevelCloseShape = CloneCloseShapeWithSameId(closeShape.TopBevelCloseShape);
            closeShapeTool.SetTopBevelCloseShape(topBevelCloseShape);
            CloseShapeTool? bottomBevelCloseShape = CloneCloseShapeWithSameId(closeShape.BottomBevelCloseShape);
            closeShapeTool.SetBottomBevelCloseShape(bottomBevelCloseShape);
            List<IDrawObject> list = CloneShapesWithSameId(closeShape.CloseShapeParam.DrawingObjects);
            if (list != null)
            {
                closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
                closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(list);
            }
            return closeShapeTool;
        }

        public static CAMShapeTool CloneCamShapeWithSameId(CAMShapeTool camShapeTool)
        {
            ArgumentNullException.ThrowIfNull(camShapeTool);
            CAMShapeTool cAMShapeTool = (CAMShapeTool)camShapeTool.Clone();
            cAMShapeTool.Id = camShapeTool.Id;
            cAMShapeTool.UniqueID = camShapeTool.UniqueID;
            CloseShapeTool closedShapeOuterLayer = CloneCloseShapeWithSameId(camShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer(), includeBevels: true);
            cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer = closedShapeOuterLayer;
            for (int i = 0; i < camShapeTool.CAMShapeParam.ClosedShapeInnerObjects.Count; i++)
            {
                CloseShapeTool value = CloneCloseShapeWithSameId(camShapeTool.CAMShapeParam.ClosedShapeInnerObjects[i], includeBevels: true);
                cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects[i] = value;
            }
            cAMShapeTool.UpdateMeasurementsAndLocation();
            return cAMShapeTool;
        }

        [return: NotNullIfNotNull(nameof(drawObject))]
        public static IDrawObject? CloneDrawingObjectWithSameId(IDrawObject? drawObject)
        {
            return drawObject.CloneDrawingObjectWithSameId();
        }

        public static int GetPreviousIndex(int index, int count)
        {
            return index < 0 ? index : (index == 0) ? (count - 1) : (index - 1);
        }

        public static int GetNextIndex(int index, int count)
        {
            return index < 0 ? index : (index != count - 1) ? (index + 1) : 0;
        }

        public static List<IDrawObject>? GetObjectsBetweenIndexes(IReadOnlyList<IDrawObject> drawObjects, int startIndex, int endIndex)
        {
            if (drawObjects != null && drawObjects.Count != 0)
            {
                List<IDrawObject> list = [];
                int nextIndex = GetNextIndex(startIndex, drawObjects.Count);
                if (nextIndex == endIndex)
                {
                    return null;
                }
                while (nextIndex != endIndex)
                {
                    list.Add(drawObjects[nextIndex]);
                    nextIndex = GetNextIndex(nextIndex, drawObjects.Count);
                }
                return list;
            }
            return null;
        }

        public static List<IDrawObject> RemoveVerySmallObjects(List<IDrawObject> drawObjects, double mmScan = 0.01)
        {
            if (drawObjects != null && drawObjects.Count != 0)
            {
                mmScan *= CommonConstants.MMScan;
                List<IDrawObject> list = [];
                foreach (IDrawObject item in drawObjects.ToList())
                {
                    double num = Math.Round(Utils.CalculatePerimeter(item), 4);
                    if (!(num > mmScan))
                    {
                        list.Add(item);
                    }
                }
                if (list.Count > 0)
                {
                    list.ForEach(drawObject =>
                    {
                        _ = drawObjects.Remove(drawObject);
                    });
                }
                return drawObjects;
            }
            return drawObjects ?? [];
        }

        internal static List<IDrawObject>? GetChildLeadObjects(AutoOrderedCommonCutCloseShapeLeadPoint? autoOrderedCommonCutCloseShapeLeadPoint)
        {
            if (autoOrderedCommonCutCloseShapeLeadPoint == null)
            {
                return null;
            }
            if (autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints != null && autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints.Count != 0)
            {
                List<IDrawObject> list = [];
                {
                    foreach (AutoOrderedCommonCutLeadPoint autoOrderedCommonCutLeadPoint in autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints)
                    {
                        list.AddRange(autoOrderedCommonCutLeadPoint.DrawObjects);
                    }
                    return list;
                }
            }
            return null;
        }

        internal static bool IsBetweenNeighbours(IDrawObject firstDrawObject, IDrawObject secondDrawObject, List<IDrawObject> drawObjects, bool skipLoops = true)
        {
            if (firstDrawObject != null && secondDrawObject != null)
            {
                int firstShapeIndex = drawObjects.IndexOf(firstDrawObject);
                int num = drawObjects.IndexOf(secondDrawObject);
                int drawObjectIndex;
                int nextNonLoopShapeIndex;
                if (skipLoops)
                {
                    IDrawObject? drawObject = GetPreviousNonLoopShape(firstDrawObject, drawObjects);
                    IDrawObject? nextNonLoopShape = GetNextNonLoopShape(firstDrawObject, drawObjects);
                    if (drawObject == null || nextNonLoopShape == null)
                    {
                        return false;
                    }
                    drawObjectIndex = drawObjects.IndexOf(drawObject);
                    nextNonLoopShapeIndex = drawObjects.IndexOf(nextNonLoopShape);
                }
                else
                {
                    drawObjectIndex = GetPreviousIndex(firstShapeIndex, drawObjects.Count);
                    nextNonLoopShapeIndex = GetNextIndex(firstShapeIndex, drawObjects.Count);
                }
                if (drawObjectIndex != -1 && nextNonLoopShapeIndex != -1)
                {
                    bool flag;
                    if (!(flag = nextNonLoopShapeIndex == num))
                    {
                        flag = drawObjectIndex == num;
                    }
                    return flag;
                }
                return false;
            }
            return false;
        }

        internal static IDrawObject? GetPreviousNonLoopShape(IDrawObject otherDrawObject, IList<IDrawObject> drawObjects, bool skipLoops = true)
        {
            int num = drawObjects.IndexOf(otherDrawObject);
            if (num < 0)
            {
                return null;
            }
            int previousIndex = GetPreviousIndex(num, drawObjects.Count);
            IDrawObject drawObject = drawObjects[previousIndex];
            if (!skipLoops)
            {
                return drawObject;
            }
            while (drawObject.OperationMode.Mode == CommonEnums.EOperationMode.Loop)
            {
                previousIndex = GetPreviousIndex(previousIndex, drawObjects.Count);
                drawObject = drawObjects[previousIndex];
            }
            return drawObject;
        }

        internal static IDrawObject? GetNextNonLoopShape(IDrawObject otherDrawObject, IList<IDrawObject> drawObjects, bool skipLoops = true)
        {
            int num = drawObjects.IndexOf(otherDrawObject);
            if (num < 0)
            {
                return null;
            }
            int nextIndex = GetNextIndex(num, drawObjects.Count);
            IDrawObject drawObject = drawObjects[nextIndex];
            if (!skipLoops)
            {
                return drawObject;
            }
            while (drawObject.OperationMode.Mode == CommonEnums.EOperationMode.Loop)
            {
                nextIndex = GetNextIndex(nextIndex, drawObjects.Count);
                drawObject = drawObjects[nextIndex];
            }
            return drawObject;
        }

        internal static bool IsStartPoint(IDrawObject drawObject, UnitPoint unitPoint, double tolerance = 0.001)
        {
            if (drawObject != null && !(unitPoint == UnitPoint.Empty))
            {
                UnitPoint startPoint = GetStartPoint(drawObject);
                return startPoint.EqualsInPrecision(unitPoint, tolerance);
            }
            return false;
        }

        internal static bool IsEndPoint(IDrawObject drawObject, UnitPoint unitPoint, double tolerance = 0.001)
        {
            if (drawObject != null && !(unitPoint == UnitPoint.Empty))
            {
                UnitPoint endPoint = GetEndPoint(drawObject);
                return endPoint.EqualsInPrecision(unitPoint, tolerance);
            }
            return false;
        }

        internal static bool IsStartOrEndPoint(IDrawObject drawObject, UnitPoint unitPoint, double tolerance = 0.001)
        {
            if (drawObject != null && !(unitPoint == UnitPoint.Empty))
            {
                UnitPoint startPoint = GetStartPoint(drawObject);
                if (startPoint.EqualsInPrecision(unitPoint, tolerance))
                {
                    return true;
                }
                UnitPoint endPoint = GetEndPoint(drawObject);
                return endPoint.EqualsInPrecision(unitPoint, tolerance);
            }
            return false;
        }

        internal static void SetShapeEndPoint(IDrawObject drawObject, UnitPoint unitPoint, bool setStart)
        {
            if (drawObject is LineTool lineTool && drawObject.ObjectType == CommonEnums.EShape.Line)
            {
                if (setStart)
                {
                    lineTool.LineParam.StartPoint = unitPoint;
                }
                else
                {
                    lineTool.LineParam.EndPoint = unitPoint;
                }
            }
            else if (drawObject.ObjectType == CommonEnums.EShape.Curve)
            {
                CurveTool curveTool = (CurveTool)drawObject;
                if (setStart)
                {
                    curveTool.CurveParam.StartPoint = unitPoint;
                }
                else
                {
                    curveTool.CurveParam.EndPoint = unitPoint;
                }
            }
            else if (drawObject.ObjectType == CommonEnums.EShape.Ellipse)
            {
                EllipseTool ellipseTool = (EllipseTool)drawObject;
                double num = LineHelper.LineAngle(ellipseTool.EllipseParam.CenterPoint, unitPoint) - ellipseTool.Angle;
                if (setStart)
                {
                    ellipseTool.EllipseParam.StartAngleR = num * (Math.PI / 180.0);
                }
                else
                {
                    ellipseTool.EllipseParam.EndAngleR = num * (Math.PI / 180.0);
                }
            }
        }

        internal static List<CloseShapeTool>? GetOtherInnerContours(CAMShapeTool? camShape, CloseShapeTool closeShape, BevelCuttingType bevelCuttingType)
        {
            if (camShape != null && closeShape != null && !closeShape.IsOuterShape)
            {
                List<CloseShapeTool> list = [];
                List<CloseShapeTool> closedShapeInnerObjects = camShape.CAMShapeParam.ClosedShapeInnerObjects;
                foreach (CloseShapeTool item in closedShapeInnerObjects)
                {
                    CloseShapeTool? closeShapeTool = item;
                    switch (bevelCuttingType)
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
                    if (closeShapeTool != closeShape && closeShapeTool != null)
                    {
                        list.Add(closeShapeTool);
                    }
                }
                return SortBySimilarity(list, closeShape);
            }
            return null;
        }

        internal static List<CloseShapeTool>? GetOtherContours(BevelCuttingType bevelCuttingType, CloseShapeTool closeShape, List<CloseShapeTool> closeShapes)
        {
            if (closeShape != null && closeShapes != null && closeShapes.Count != 0)
            {
                List<CloseShapeTool> list = [];
                foreach (CloseShapeTool item in closeShapes)
                {
                    if (closeShape.IsOuterShape == item.IsOuterShape)
                    {
                        CloseShapeTool? closeShapeTool = item;
                        if (bevelCuttingType == BevelCuttingType.Top)
                        {
                            closeShapeTool = item.TopBevelCloseShape;
                        }
                        if (bevelCuttingType == BevelCuttingType.Bottom)
                        {
                            closeShapeTool = item.BottomBevelCloseShape;
                        }
                        if (closeShapeTool != null && closeShapeTool != closeShape)
                        {
                            list.Add(closeShapeTool);
                        }
                    }
                }
                return SortBySimilarity(list, closeShape);
            }
            return null;
        }

        internal static List<CloseShapeTool>? ApplyRotationToInnerContours(CAMShapeTool? camShape, List<CloseShapeTool>? closeShapes, BevelCuttingType bevelCuttingType)
        {
            if (camShape != null && closeShapes != null)
            {
                Dictionary<string, CloseShapeTool> dictionary = [];
                foreach (CloseShapeTool item in closeShapes)
                {
                    _ = dictionary.TryAdd(item.FamilyId, item);
                }
                List<CloseShapeTool> list = [];
                List<CloseShapeTool> closedShapeInnerObjects = camShape.CAMShapeParam.ClosedShapeInnerObjects;
                for (int i = 0; i < closedShapeInnerObjects.Count; i++)
                {
                    CloseShapeTool closeShapeTool = closedShapeInnerObjects[i];
                    if (closeShapeTool != null)
                    {
                        CloseShapeTool? closeShape = closeShapeTool;
                        if (bevelCuttingType == BevelCuttingType.Top)
                        {
                            closeShape = closeShapeTool.TopBevelCloseShape;
                        }
                        if (bevelCuttingType == BevelCuttingType.Bottom)
                        {
                            closeShape = closeShapeTool.BottomBevelCloseShape;
                        }
                        if (closeShape != null && dictionary.TryGetValue(closeShape.FamilyId, out CloseShapeTool? value))
                        {
                            closeShape.RotationAngle = value.RotationAngle;
                            list.Add(closeShape);
                        }
                    }
                }
                return list;
            }
            return null;
        }

        internal static List<CloseShapeTool>? ApplyRotationToContours(BevelCuttingType bevelCuttingType, List<CloseShapeTool> firstCloseShapes, List<CloseShapeTool> secondCloseShapes)
        {
            if (secondCloseShapes != null && secondCloseShapes.Count != 0 && firstCloseShapes != null && firstCloseShapes.Count != 0)
            {
                Dictionary<string, CloseShapeTool> dictionary = [];
                foreach (CloseShapeTool item in firstCloseShapes)
                {
                    _ = dictionary.TryAdd(item.FamilyId, item);
                }
                List<CloseShapeTool> list = [];
                {
                    foreach (CloseShapeTool closeShape in secondCloseShapes)
                    {
                        CloseShapeTool? closeShapeTool = closeShape;
                        if (bevelCuttingType == BevelCuttingType.Top)
                        {
                            closeShapeTool = closeShape.TopBevelCloseShape;
                        }
                        if (bevelCuttingType == BevelCuttingType.Bottom)
                        {
                            closeShapeTool = closeShape.BottomBevelCloseShape;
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

        internal static List<CloseShapeTool> SortBySimilarity(List<CloseShapeTool> closeShapes, CloseShapeTool closeShape)
        {
            return CompareShapeHelper.FindMatchingContours(closeShapes, closeShape);
        }

        internal static void ResetRotationAngles(List<CloseShapeTool>? closeShapes)
        {
            if (closeShapes == null)
            {
                return;
            }
            foreach (CloseShapeTool item in closeShapes)
            {
                if (item != null)
                {
                    item.RotationAngle = 0.0;
                }
            }
        }

        internal static void CopyFamilyId(IDrawObject firstDrawObject, IDrawObject secondDrawObject)
        {
            secondDrawObject.FamilyId = firstDrawObject.FamilyId;
        }

        internal static bool IsSameAngle(double angle, double otherAngle, int decimals = 1)
        {
            return Math.Round(angle % 360.0, decimals) == Math.Round(otherAngle % 360.0, decimals);
        }

        internal static int FindShapeIndexAtPoint(List<IDrawObject> drawObjects, UnitPoint unitPoint, double tolerance = 0.001)
        {
            for (int i = 0; i < drawObjects.Count; i++)
            {
                IDrawObject drawObject = drawObjects[i];
                switch (drawObject)
                {
                    case CurveTool curve when curve.ObjectType == CommonEnums.EShape.Curve:
                        {
                            CurveTool curveTool = curve;
                            if (!curveTool.CurveParam.StartPoint.EqualsInPrecision(unitPoint, tolerance))
                            {
                                if (curveTool.CurveParam.EndPoint.EqualsInPrecision(unitPoint, tolerance))
                                {
                                    return i;
                                }
                                break;
                            }
                            return i;
                        }
                    case LineTool lineTool when lineTool.ObjectType == CommonEnums.EShape.Line:
                        {
                            if (!lineTool.LineParam.StartPoint.EqualsInPrecision(unitPoint, tolerance))
                            {
                                if (lineTool.LineParam.EndPoint.EqualsInPrecision(unitPoint, tolerance))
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
                            if (!arcTool.ArcParam.StartPoint.EqualsInPrecision(unitPoint, tolerance))
                            {
                                if (arcTool.ArcParam.EndPoint.EqualsInPrecision(unitPoint, tolerance))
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

        internal static List<IDrawObject>? ExplodeToLines(IDrawObject? drawObject)
        {
            if (drawObject == null)
            {
                return null;
            }
            List<IDrawObject> list = [];
            if (drawObject.ObjectType == CommonEnums.EShape.Rectangle)
            {
                if (drawObject is not RectangleTool rectangleTool)
                {
                    return null;
                }
                PolyLineTool polyLine = rectangleTool.GetPolyLine();
                if (polyLine == null)
                {
                    return null;
                }
                List<LineTool> lines = PolylineHelper.DividePolyLineToLines(polyLine);
                if (lines == null || lines.Count == 0)
                {
                    return null;
                }
                list.AddRange(lines);
            }
            else if (drawObject.ObjectType == CommonEnums.EShape.Polygon)
            {
                if (drawObject is not PolygonTool polygonTool)
                {
                    return null;
                }
                PolyLineTool otherPolyLine = polygonTool.GetPolyLine();
                if (otherPolyLine == null)
                {
                    return null;
                }
                List<LineTool> otherLines = PolylineHelper.DividePolyLineToLines(otherPolyLine);
                if (otherLines == null || otherLines.Count == 0)
                {
                    return null;
                }
                list.AddRange(otherLines);
            }
            else if (drawObject.ObjectType == CommonEnums.EShape.PolyLine)
            {
                if (drawObject is not PolyLineTool polyLineTool)
                {
                    return null;
                }
                List<LineTool> thirdLines = PolylineHelper.DividePolyLineToLines(polyLineTool);
                if (thirdLines == null || thirdLines.Count == 0)
                {
                    return null;
                }
                list.AddRange(thirdLines);
            }
            else
            {
                list.Add(drawObject);
            }
            return list;
        }

        internal static Tuple<int, IDrawObject>? FindNearestShapeSegment(List<IDrawObject> drawObjects, UnitPoint liloPointOnShape, double hitWidth)
        {
            int item = -1;
            double num = -1.0;
            IDrawObject? drawObject = null;
            for (int i = 0; i < drawObjects.Count; i++)
            {
                bool flag = false;
                IDrawObject otherDrawObject = drawObjects[i];
                if (otherDrawObject.OperationMode.Mode == CommonEnums.EOperationMode.Marking)
                {
                    continue;
                }
                UnitPoint[] polylinePoints = otherDrawObject.GetPolylinePoints(isAllPoints: true);
                for (int j = 0; j < polylinePoints.Length - 1; j++)
                {
                    UnitPoint unitPoint = polylinePoints[j];
                    UnitPoint secondUnitPoint = polylinePoints[j + 1];
                    if (LineHelper.IsFloatingPointInLine(unitPoint, secondUnitPoint, liloPointOnShape, hitWidth))
                    {
                        if (unitPoint.EqualsInPrecision4(liloPointOnShape) || secondUnitPoint.EqualsInPrecision4(liloPointOnShape))
                        {
                            item = i;
                            drawObject = otherDrawObject;
                            flag = true;
                            break;
                        }
                        double startDistance = PointHelper.Distance(liloPointOnShape, unitPoint);
                        double endDistance = PointHelper.Distance(liloPointOnShape, secondUnitPoint);
                        double nearestDistance = (startDistance < endDistance) ? startDistance : endDistance;
                        if (drawObject == null || nearestDistance < num)
                        {
                            item = i;
                            num = nearestDistance;
                            drawObject = otherDrawObject;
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
                    return LineHelper.NearestPointOnLineShortExtended(ref start, ref end, ref point, isUnbounded: false);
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

        internal static bool HasSameRotation(CAMShapeTool firstCamShape, CAMShapeTool? secondCamShape)
        {
            if (firstCamShape != null && secondCamShape != null)
            {
                double totalRotation = secondCamShape.RotationAngle + secondCamShape.RotationAngleAdjusted;
                double rotation = firstCamShape.RotationAngle + firstCamShape.RotationAngleAdjusted;
                return totalRotation.EqualsInPrecision4Rounded(rotation);
            }
            return false;
        }

        internal static bool SharesAnyFamily(CloseShapeTool? firstCloseShape, CloseShapeTool? secondCloseShape)
        {
            if (firstCloseShape == null || secondCloseShape == null)
            {
                return false;
            }
            HashSet<string> familyIds = [];
            foreach (IDrawObject drawingObject in secondCloseShape.CloseShapeParam.DrawingObjects)
            {
                if (drawingObject != null)
                {
                    _ = familyIds.Add(drawingObject.FamilyId);
                }
            }
            return firstCloseShape.CloseShapeParam.DrawingObjects.Exists(
                drawingObject => drawingObject != null && familyIds.Contains(drawingObject.FamilyId));
        }

        internal static CommonEnums.EShape DetectShapeType(List<IDrawObject> drawObjects)
        {
            if (drawObjects.IsNullOrEmpty())
            {
                return CommonEnums.EShape.IrregularShape;
            }
            drawObjects = [.. drawObjects.Where(drawObject => !drawObject.ShapeParam.IsGeneratedObject())];
            if (drawObjects != null && drawObjects.Count != 0 && drawObjects.Count <= 4)
            {
                if (drawObjects.Count == 3)
                {
                    if (drawObjects.Exists(otherDrawObject => otherDrawObject.ObjectType != CommonEnums.EShape.Line))
                    {
                        return CommonEnums.EShape.IrregularShape;
                    }
                    bool flag = true;
                    List<LineTool> list = [.. drawObjects.OfType<LineTool>()];
                    int num = 0;
                    while (true)
                    {
                        if (num < list.Count)
                        {
                            int nextIndex = GetNextIndex(num, list.Count);
                            LineTool lineTool = list[num];
                            LineTool secondDrawObject = list[nextIndex];
                            if (!IsObjectsConnected(lineTool, secondDrawObject, useFirstStart: false, useSecondStart: true))
                            {
                                break;
                            }
                            if (flag)
                            {
                                flag = lineTool.LineParam.Length.EqualsInPrecision4(secondDrawObject.LineParam.Length);
                            }
                            num++;
                            continue;
                        }
                        return flag ? CommonEnums.EShape.EquilateralTriangle : CommonEnums.EShape.Triangle;
                    }
                    return CommonEnums.EShape.IrregularShape;
                }
                if (drawObjects.Count == 4)
                {
                    if (drawObjects.Exists(thirdDrawObject => thirdDrawObject.ObjectType != CommonEnums.EShape.Line))
                    {
                        return CommonEnums.EShape.IrregularShape;
                    }
                    bool allSidesEqual = true;
                    List<LineTool> lines = [.. drawObjects.OfType<LineTool>()];
                    int lineIndex = 0;
                    while (true)
                    {
                        if (lineIndex < lines.Count)
                        {
                            int otherNextIndex = GetNextIndex(lineIndex, lines.Count);
                            LineTool firstDrawObject = lines[lineIndex];
                            LineTool line = lines[otherNextIndex];
                            if (IsObjectsConnected(firstDrawObject, line, useFirstStart: false, useSecondStart: true))
                            {
                                double angleBetweenLines = LineHelper.GetAngleBetweenLines(firstDrawObject, line, firstDrawObject.LineParam.EndPoint);
                                if (!angleBetweenLines.EqualsInPrecision(90.0, 0.1))
                                {
                                    break;
                                }
                                if (allSidesEqual)
                                {
                                    allSidesEqual = firstDrawObject.LineParam.Length.EqualsInPrecision4(line.LineParam.Length);
                                }
                                lineIndex++;
                                continue;
                            }
                            return CommonEnums.EShape.IrregularShape;
                        }
                        return allSidesEqual ? CommonEnums.EShape.Square : CommonEnums.EShape.Rectangle;
                    }
                    return CommonEnums.EShape.IrregularShape;
                }
                return CommonEnums.EShape.IrregularShape;
            }
            return CommonEnums.EShape.IrregularShape;
        }

        internal static UnitPoint GetShapeReferencePoint(CommonEnums.EShape eShape, List<IDrawObject> drawObjects)
        {
            if (drawObjects.IsNullOrEmpty())
            {
                return UnitPoint.Empty;
            }
            if (!IsRegularShapeType(eShape))
            {
                return UnitPoint.Empty;
            }
            if (eShape is not CommonEnums.EShape.Triangle and not CommonEnums.EShape.EquilateralTriangle)
            {
                return RectangleHelper.RectangleCenterPoint(RectangleHelper.GetBoundingRectangle(drawObjects));
            }
            if (drawObjects.Count < 3 || drawObjects[0] is not LineTool lineTool || drawObjects[1] is not LineTool otherLine || drawObjects[2] is not LineTool thirdLine)
            {
                return UnitPoint.Empty;
            }
            LineTool line = LineTool.GetLine(new LineParameter(LineHelper.LineMidpoint(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint), otherLine.LineParam.EndPoint));
            LineTool secondLine = LineTool.GetLine(new LineParameter(LineHelper.LineMidpoint(otherLine.LineParam.StartPoint, otherLine.LineParam.EndPoint), thirdLine.LineParam.EndPoint));
            return LineHelper.FindApparentIntersectPoint(line, secondLine, requireOnFirst: false, requireOnSecond: false);
        }

        internal static bool IsRegularShapeType(CommonEnums.EShape eShape)
        {
            return eShape is CommonEnums.EShape.Square or CommonEnums.EShape.Rectangle or CommonEnums.EShape.EquilateralTriangle or CommonEnums.EShape.Triangle;
        }

        internal static CommonEnums.DrawingObjectCollectionType GetCollectionType(List<IDrawObject> drawObjects, bool ignoreGenerated = false)
        {
            if (drawObjects.IsNullOrEmpty())
            {
                return CommonEnums.DrawingObjectCollectionType.None;
            }
            bool flag = drawObjects.Exists(drawObject => drawObject.ObjectType == CommonEnums.EShape.Line);
            bool hasArc = false;
            hasArc = (!ignoreGenerated) ? drawObjects.Exists(otherDrawObject => otherDrawObject.ObjectType is CommonEnums.EShape.Arc or CommonEnums.EShape.Arc2 or CommonEnums.EShape.Arc3 or CommonEnums.EShape.Curve) : drawObjects.Exists(secondDrawObject => !secondDrawObject.ShapeParam.IsGeneratedObject() && (secondDrawObject.ObjectType == CommonEnums.EShape.Arc || secondDrawObject.ObjectType == CommonEnums.EShape.Arc2 || secondDrawObject.ObjectType == CommonEnums.EShape.Arc3 || secondDrawObject.ObjectType == CommonEnums.EShape.Curve));
            return flag && hasArc
                ? CommonEnums.DrawingObjectCollectionType.LinesAndArcs
                : flag && !hasArc
                ? CommonEnums.DrawingObjectCollectionType.OnlyLines
                : !flag && hasArc ? CommonEnums.DrawingObjectCollectionType.OnlyArcs : CommonEnums.DrawingObjectCollectionType.None;
        }

        internal static bool HasConvexArc(CloseShapeTool closeShape, List<IDrawObject> drawObjects, bool ignoreGenerated = true)
        {
            if (closeShape != null && !drawObjects.IsNullOrEmpty())
            {
                List<CurveTool> list = [.. drawObjects.OfType<CurveTool>()];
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
                        if (curveTool != null && (!ignoreGenerated || !curveTool.ShapeParam.IsGeneratedObject()) && ArcHelper.IsConvexCurve(curveTool, closeShape))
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

        public static bool CanArcOrCurveMakeCircle(double tolerance, IDrawObject drawObject)
        {
            ArgumentNullException.ThrowIfNull(drawObject);
            const double sweepTolerance = 0.5;
            return drawObject switch
            {
                { ObjectType: CommonEnums.EShape.Arc, ShapeParam: ArcParameter arc } =>
                    (Math.Abs(arc.SweepAngle) % 360.0).EqualsInPrecision(360.0, sweepTolerance) && arc.StartPoint.IsConnected(arc.EndPoint, tolerance),
                { ObjectType: CommonEnums.EShape.Arc3, ShapeParam: Arc3Parameter arc } =>
                    (Math.Abs(arc.SweepAngle) % 360.0).EqualsInPrecision(360.0, sweepTolerance) && arc.P1.IsConnected(arc.P3, tolerance),
                { ObjectType: CommonEnums.EShape.Curve, ShapeParam: CurveParameter curve } =>
                    (Math.Abs(curve.SweepAngle) % 360.0).EqualsInPrecision(360.0, sweepTolerance) && curve.StartPoint.IsConnected(curve.EndPoint, tolerance),
                _ => false
            };
        }

        public static bool IsPointInsidePolygon(UnitPoint testPoint, IReadOnlyList<UnitPoint> unitPoints)
        {
            if (unitPoints.IsNullOrEmpty())
            {
                return false;
            }
            bool flag = false;
            int count = unitPoints.Count;
            int num = 0;
            int index = count - 1;
            while (num < count)
            {
                UnitPoint unitPoint = unitPoints[num];
                UnitPoint otherUnitPoint = unitPoints[index];
                bool straddlesPointY = (unitPoint.Y > testPoint.Y) != (otherUnitPoint.Y > testPoint.Y);
                bool isLeftOfEdge = testPoint.X < ((otherUnitPoint.X - unitPoint.X) * (testPoint.Y - unitPoint.Y) / (otherUnitPoint.Y - unitPoint.Y)) + unitPoint.X;
                if (straddlesPointY && isLeftOfEdge)
                {
                    flag = !flag;
                }
                index = num++;
            }
            return flag;
        }

        internal static Tuple<int, T>? FindWithIndex<T>(T t, List<T> ts, Func<T, T, bool> callback)
        {
            if (t != null && !ts.IsNullOrEmpty())
            {
                int num = 0;
                T val;
                while (true)
                {
                    if (num < ts.Count)
                    {
                        val = ts[num];
                        if (callback(t, val))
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

        public static UnitPoint GetMidPoint(IDrawObject? drawObject)
        {
            ArgumentNullException.ThrowIfNull(drawObject);
            switch (drawObject)
            {
                default:
                    {
                        if (drawObject.ShapeParam.Points.IsNullOrEmpty())
                        {
                            return UnitPoint.Empty;
                        }
                        int num = drawObject.ShapeParam.Points.Length / 2;
                        return num < drawObject.ShapeParam.Points.Length - 1 ? drawObject.ShapeParam.Points[num] : UnitPoint.Empty;
                    }
                case CurveTool curve when curve.ObjectType == CommonEnums.EShape.Curve:
                    return curve.CurveParam.ArcCenter;
                case LineTool lineTool when lineTool.ObjectType == CommonEnums.EShape.Line:
                    return LineHelper.LineMidpoint(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint);
                case CircleTool circle when circle.ObjectType == CommonEnums.EShape.Circle:
                    {
                        CircleParameter circleParam = circle.CircleParam;
                        return HitUtil.LineEndpointFloating(circleParam.CenterPoint, 0.0, circleParam.Radius, roundToWhole: false);
                    }
                case ArcTool arc when arc.ObjectType == CommonEnums.EShape.Arc:
                    return arc.ArcParam.ArcCenter;
            }
        }

        public static IDrawObject? GetDrawingObjectToMeasure(UnitPoint unitPoint, IReadOnlyList<IDrawObject> drawObjects)
        {
            ArgumentNullException.ThrowIfNull(drawObjects);
            foreach (IDrawObject item in drawObjects)
            {
                if (IsPointOnGeometry(item, unitPoint, 4.0))
                {
                    return item;
                }
            }
            return null;
        }

        public static IDrawObject? GetChildDrawingObject(UnitPoint unitPoint, IDrawObject? otherDrawObject)
        {
            if (otherDrawObject == null)
            {
                return null;
            }
            switch (otherDrawObject)
            {
                case JoinTool join when join.ObjectType == CommonEnums.EShape.JoinTool:
                    {
                        IDrawObject? shapeAtPoint = FindShapeAtPoint(unitPoint, join.JointToolParameter.DrawingObjects);
                        if (shapeAtPoint != null)
                        {
                            switch (shapeAtPoint.ObjectType)
                            {
                                case CommonEnums.EShape.Rectangle:
                                case CommonEnums.EShape.PolyLine:
                                case CommonEnums.EShape.Polygon:
                                case CommonEnums.EShape.CAMShape:
                                case CommonEnums.EShape.JoinTool:
                                    return GetChildDrawingObject(unitPoint, shapeAtPoint);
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
                        return shapeAtPoint;
                    }
                case CAMShapeTool camShape when camShape.ObjectType == CommonEnums.EShape.CAMShape:
                    {
                        CAMShapeTool cAMShapeTool = camShape;
                        IDrawObject? drawObject = FindContourShapeAtPointOrNull(unitPoint, cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer);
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
                                CloseShapeTool contour = closedShapeInnerObjects[num];
                                drawObject = FindContourShapeAtPointOrNull(unitPoint, contour);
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
                        List<IDrawObject> lines = PolyLineTool.GetLines(otherDrawObject.GetPolylinePoints(isAllPoints: true));
                        if (lines.IsNullOrEmpty())
                        {
                            return null;
                        }
                        foreach (IDrawObject item in lines)
                        {
                            if (IsPointOnGeometry(item, unitPoint, 4.0))
                            {
                                return item;
                            }
                        }
                        return null;
                    }
            }
        }

        private static IDrawObject? FindShapeAtPoint(UnitPoint unitPoint, List<IDrawObject> drawObjects)
        {
            if (drawObjects.IsNullOrEmpty())
            {
                return null;
            }
            int num = 0;
            IDrawObject drawObject;
            while (true)
            {
                if (num < drawObjects.Count)
                {
                    drawObject = drawObjects[num];
                    if (IsPointOnGeometry(drawObject, unitPoint, 4.0))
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

        private static IDrawObject? FindContourShapeAtPointOrNull(UnitPoint unitPoint, CloseShapeTool? closeShape)
        {
            if (closeShape == null)
            {
                return null;
            }
            IDrawObject? drawObject = FindContourShapeAtPoint(unitPoint, closeShape);
            if (drawObject != null)
            {
                return drawObject;
            }
            drawObject = FindContourShapeAtPoint(unitPoint, closeShape.TopBevelCloseShape);
            if (drawObject != null)
            {
                return drawObject;
            }
            drawObject = FindContourShapeAtPoint(unitPoint, closeShape.BottomBevelCloseShape);
            return drawObject ?? null;
        }

        private static IDrawObject? FindContourShapeAtPoint(UnitPoint unitPoint, CloseShapeTool? closeShape)
        {
            return closeShape == null ? null : FindShapeAtPoint(unitPoint, closeShape.CloseShapeParam.DrawingObjects);
        }

        internal static bool IsRectangleOfLines(List<IDrawObject> drawObjects)
        {
            if (drawObjects.IsNullOrEmpty())
            {
                return false;
            }
            drawObjects = [.. drawObjects.Where(drawObject => !drawObject.ShapeParam.IsGeneratedObject())];
            if (drawObjects != null && drawObjects.Count != 0)
            {
                if (drawObjects.Exists(otherDrawObject => otherDrawObject.ObjectType != CommonEnums.EShape.Line))
                {
                    return false;
                }
                List<LineTool> list = [.. drawObjects.OfType<LineTool>()];
                int num = 0;
                while (true)
                {
                    if (num < list.Count)
                    {
                        int nextIndex = GetNextIndex(num, list.Count);
                        LineTool lineTool = list[num];
                        LineTool line = list[nextIndex];
                        if (!IsObjectsConnected(lineTool, line, useFirstStart: false, useSecondStart: true) || !lineTool.LineParam.Angle.EqualsInPrecision(line.LineParam.Angle, 0.1))
                        {
                            double angleBetweenLines = LineHelper.GetAngleBetweenLines(lineTool, line, lineTool.LineParam.EndPoint);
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
