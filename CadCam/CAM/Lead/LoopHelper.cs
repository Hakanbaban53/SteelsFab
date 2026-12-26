using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Nesting;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.CAM.Toolpaths;
using SteelsFab.CadCam.Shared.Canvases;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using SteelsFab.CadCam.Shared.UndoRedo;
using System.Diagnostics;
using System;
using System.Collections.Generic;
using System.Linq;
using SteelsFab.CadCam.CAM.Commands;

namespace SteelsFab.CadCam.CAM.Lead
{
    internal static class LoopHelper
    {
        private class LoopLineInfo
        {
            public bool IsReversed;
            private UnitPoint unitPoint;

            private UnitPoint point;

            public bool IsConnected { get; set; }

            public UnitPoint Point
            {
                get => unitPoint;
                set => unitPoint = value;
            }

            public UnitPoint SecondPoint
            {
                get => point;
                set => point = value;
            }
        }

        private class LoopShapeState
        {
            public required CloseShapeTool? CloseShape { get; set; }

            public bool IsOuter { get; set; }
        }

        private class LoopShapeGroup
        {
            public List<LoopShapeState> LoopShapeStates { get; set; }

            public List<LoopShapeState> LoopShapeStates2 { get; set; }

            public LoopShapeGroup()
            {
                LoopShapeStates = [];
                LoopShapeStates2 = [];
            }
        }

        private static readonly double mmScan = CommonConstants.MMScan;

        private static readonly double otherMmScan = CommonConstants.MMScan;

        public static bool CreateLoopsAutomatic(CloseShapeTool? closeShape, LoopSetting? loopSetting, IReadOnlyList<CAMShapeTool>? camShapes)
        {
            if (closeShape != null && loopSetting != null)
            {
                bool flag = false;
                {
                    foreach (IDrawObject item in closeShape.CloseShapeParam.DrawingObjects.ToList())
                    {
                        if (!IsCuttingShape(item))
                        {
                            continue;
                        }
                        IDrawObject? drawObject = null;
                        IDrawObject? secondDrawObject = null;
                        int num = closeShape.CloseShapeParam.DrawingObjects.IndexOf(item);
                        if (num == -1)
                        {
                            continue;
                        }
                        bool inserted = false;
                        if (item.ShapeParam.IsGeneratedObject())
                        {
                            int previousIndex = ShapeHelper.GetPreviousIndex(num, closeShape.CloseShapeParam.DrawingObjects.Count);
                            if (previousIndex < 0)
                            {
                                continue;
                            }
                            int nextIndex = ShapeHelper.GetNextIndex(num, closeShape.CloseShapeParam.DrawingObjects.Count);
                            if (nextIndex < 0)
                            {
                                continue;
                            }
                            drawObject = closeShape.CloseShapeParam.DrawingObjects[previousIndex];
                            secondDrawObject = closeShape.CloseShapeParam.DrawingObjects[nextIndex];
                            inserted = true;
                        }
                        else
                        {
                            int otherNextIndex = ShapeHelper.GetNextIndex(num, closeShape.CloseShapeParam.DrawingObjects.Count);
                            if (otherNextIndex < 0)
                            {
                                continue;
                            }
                            drawObject = item;
                            secondDrawObject = closeShape.CloseShapeParam.DrawingObjects[otherNextIndex];
                            if (secondDrawObject.ShapeParam.IsGeneratedObject())
                            {
                                continue;
                            }
                            num = otherNextIndex;
                        }
                        if (CanInsertLoopBetween(drawObject, secondDrawObject) && (ShapeHelper.IsObjectsConnected(drawObject, secondDrawObject) || inserted))
                        {
                            bool loopInserted = TryInsertLoopAt(closeShape, drawObject, secondDrawObject, num, loopSetting, camShapes, inserted);
                            if (!flag)
                            {
                                flag = loopInserted;
                            }
                        }
                    }
                    return flag;
                }
            }
            return false;
        }

        public static bool CreateLoopsAutomaticOnLeadPoint(CloseShapeTool? closeShape, LoopSetting? loopSetting, IReadOnlyList<CAMShapeTool>? camShapes, bool innerContour = false)
        {
            if (closeShape != null && loopSetting != null)
            {
                bool flag = false;
                {
                    foreach (IDrawObject item in closeShape.CloseShapeParam.DrawingObjects.ToList())
                    {
                        if (!IsCuttingShape(item))
                        {
                            continue;
                        }
                        IDrawObject? drawObject = null;
                        IDrawObject? secondDrawObject = null;
                        int num = closeShape.CloseShapeParam.DrawingObjects.IndexOf(item);
                        if (num == -1)
                        {
                            continue;
                        }
                        bool isTransit = false;
                        if (item.ShapeParam.IsGeneratedObject())
                        {
                            int previousIndex = ShapeHelper.GetPreviousIndex(num, closeShape.CloseShapeParam.DrawingObjects.Count);
                            if (previousIndex < 0)
                            {
                                continue;
                            }
                            int nextIndex = ShapeHelper.GetNextIndex(num, closeShape.CloseShapeParam.DrawingObjects.Count);
                            if (nextIndex < 0)
                            {
                                continue;
                            }
                            drawObject = closeShape.CloseShapeParam.DrawingObjects[previousIndex];
                            secondDrawObject = closeShape.CloseShapeParam.DrawingObjects[nextIndex];
                            isTransit = true;
                        }
                        else
                        {
                            int otherNextIndex = ShapeHelper.GetNextIndex(num, closeShape.CloseShapeParam.DrawingObjects.Count);
                            if (otherNextIndex < 0)
                            {
                                continue;
                            }
                            drawObject = item;
                            secondDrawObject = closeShape.CloseShapeParam.DrawingObjects[otherNextIndex];
                            if (secondDrawObject.ShapeParam.IsGeneratedObject())
                            {
                                continue;
                            }
                            num = otherNextIndex;
                            if (innerContour)
                            {
                                int drawObjectIndex = closeShape.CloseShapeParam.DrawingObjects.IndexOf(drawObject);
                                if (closeShape.CloseShapeParam.DrawingObjects.IndexOf(secondDrawObject) == 0 && drawObjectIndex == closeShape.CloseShapeParam.DrawingObjects.Count - 1)
                                {
                                    continue;
                                }
                            }
                        }
                        if (CanInsertLoopBetween(drawObject, secondDrawObject))
                        {
                            bool loopInserted = TryInsertLoopAt(closeShape, drawObject, secondDrawObject, num, loopSetting, camShapes, isTransit);
                            if (!flag)
                            {
                                flag = loopInserted;
                            }
                        }
                    }
                    return flag;
                }
            }
            return false;
        }

        public static void CreateLoopsAutomaticOnBevelOperation(CommonCanvas commonCanvas, CAMShapeTool? camShapeTool)
        {
            if (commonCanvas is not CamCanvas canvas || camShapeTool == null)
            {
                return;
            }
            CloseShapeTool outer = camShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer();
            if (!HasLoops(outer))
            {
                return;
            }
            CloseShapeTool before = ShapeHelper.CloneCloseShapeWithSameId(outer, includeBevels: true);
            CloseShapeTool? top = CanGenerateLoopsOnBevel(outer, BevelCuttingType.Top) ? outer.TopBevelCloseShape : null;
            CloseShapeTool? bottom = CanGenerateLoopsOnBevel(outer, BevelCuttingType.Bottom) ? outer.BottomBevelCloseShape : null;
            if (top == null && bottom == null)
            {
                return;
            }

            LoopSetting settings = Configuration.GetConfiguration().LoopSetting;
            CAMShapeTool[] otherParts = [.. canvas.GetCamShapes().Where(part => part.UniqueID != camShapeTool.UniqueID)];

            ArrangeBevelContour(top);
            ArrangeBevelContour(bottom);
            bool changedTop = top != null && CreateLoopsAutomatic(top, settings, otherParts);
            bool changedBottom = bottom != null && CreateLoopsAutomatic(bottom, settings, otherParts);
            if (changedTop || changedBottom)
            {
                ShapeHelper.ConvertCurveToArc(outer.CloseShapeParam.DrawingObjects, keepIds: true);
                if (changedTop && top != null)
                {
                    ShapeHelper.ConvertCurveToArc(top.CloseShapeParam.DrawingObjects, keepIds: true);
                }
                if (changedBottom && bottom != null)
                {
                    ShapeHelper.ConvertCurveToArc(bottom.CloseShapeParam.DrawingObjects, keepIds: true);
                }
                canvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoBevelContourOffset(camShapeTool.UniqueID, outer.Id,
                    before.TopBevelCloseShape, before.BottomBevelCloseShape, before.CloseShapeParam.DrawingObjects));
                camShapeTool.InvalidateOverlayGeometry();
            }
        }

        private static void ArrangeBevelContour(CloseShapeTool? contour)
        {
            if (contour == null)
            {
                return;
            }
            List<IDrawObject> edges = contour.CloseShapeParam.DrawingObjects;
            List<IDrawObject> ordered = ShapeHelper.ArrangeShapesInContinuousOrder(edges, CommonEnums.EArc3PDirection.kCW, keepIds: true);
            edges.Clear();
            edges.AddRange(ordered);
        }

        public static bool CreateLoopsManually(BevelCuttingType bevelCuttingType, CloseShapeTool? closeShape, LoopSetting? loopSetting, int num, IReadOnlyList<CAMShapeTool>? camShapes)
        {
            if (closeShape != null && loopSetting != null
                && num >= 0 && num < closeShape.CloseShapeParam.DrawingObjects.Count)
            {
                bool isManual = false;
                IDrawObject otherDrawObject = closeShape.CloseShapeParam.DrawingObjects[num];
                if (!IsCuttingShape(otherDrawObject))
                {
                    return false;
                }
                IDrawObject drawObject;
                IDrawObject secondDrawObject;
                if (otherDrawObject.ShapeParam.IsGeneratedObject())
                {
                    int previousIndex = ShapeHelper.GetPreviousIndex(num, closeShape.CloseShapeParam.DrawingObjects.Count);
                    if (previousIndex < 0)
                    {
                        return false;
                    }
                    int nextIndex = ShapeHelper.GetNextIndex(num, closeShape.CloseShapeParam.DrawingObjects.Count);
                    if (nextIndex < 0)
                    {
                        return false;
                    }
                    drawObject = closeShape.CloseShapeParam.DrawingObjects[previousIndex];
                    secondDrawObject = closeShape.CloseShapeParam.DrawingObjects[nextIndex];
                    isManual = true;
                }
                else
                {
                    int otherNextIndex = ShapeHelper.GetNextIndex(num, closeShape.CloseShapeParam.DrawingObjects.Count);
                    if (otherNextIndex < 0)
                    {
                        return false;
                    }
                    drawObject = otherDrawObject;
                    secondDrawObject = closeShape.CloseShapeParam.DrawingObjects[otherNextIndex];
                    if (secondDrawObject.ShapeParam.IsGeneratedObject())
                    {
                        return false;
                    }
                    num = otherNextIndex;
                }
                return CanInsertLoopBetween(drawObject, secondDrawObject) && (bevelCuttingType == BevelCuttingType.Side
                    ? TryInsertLoopAt(closeShape, drawObject, secondDrawObject, num, loopSetting, camShapes, isManual)
                    : TryInsertLoop(closeShape, drawObject, secondDrawObject, loopSetting, camShapes));
            }
            return false;
        }

        public static bool CreateLoopsManuallyForTransit(BevelCuttingType bevelCuttingType, IDrawObject? firstDrawObject, IDrawObject? secondDrawObject, CloseShapeTool? closeShape, LoopSetting? loopSetting, int num, IReadOnlyList<CAMShapeTool>? camShapes)
        {
            if (closeShape != null && loopSetting != null)
            {
                if (firstDrawObject != null && secondDrawObject != null)
                {
                    bool isManual = false;
                    return CanInsertLoopBetween(firstDrawObject, secondDrawObject) && (bevelCuttingType == BevelCuttingType.Side
                        ? TryInsertLoopAt(closeShape, firstDrawObject, secondDrawObject, num, loopSetting, camShapes, isManual)
                        : TryInsertLoop(closeShape, firstDrawObject, secondDrawObject, loopSetting, camShapes));
                }
                return false;
            }
            return false;
        }

        private static bool TryInsertLoop(CloseShapeTool? closeShape, IDrawObject firstDrawObject, IDrawObject secondDrawObject, LoopSetting loopSetting, IReadOnlyList<CAMShapeTool>? camShapes)
        {
            if (closeShape == null)
            {
                return false;
            }
            List<IDrawObject> drawingObjects = closeShape.CloseShapeParam.DrawingObjects;
            int insertionIndex;
            bool replacesTransition = false;
            if (!ShapeHelper.IsObjectsConnected(firstDrawObject, secondDrawObject))
            {
                int firstDrawObjectIndex = drawingObjects.IndexOf(firstDrawObject);
                int secondDrawObjectIndex = drawingObjects.IndexOf(secondDrawObject);
                List<IDrawObject>? objectsBetweenIndexes = ShapeHelper.GetObjectsBetweenIndexes(drawingObjects, firstDrawObjectIndex, secondDrawObjectIndex);
                if (objectsBetweenIndexes == null || objectsBetweenIndexes.Count == 0)
                {
                    return false;
                }
                if (objectsBetweenIndexes.Count == 1)
                {
                    if (!objectsBetweenIndexes.First().ShapeParam.IsGeneratedObject())
                    {
                        return false;
                    }
                    int num = drawingObjects.IndexOf(objectsBetweenIndexes.First());
                    firstDrawObjectIndex = ShapeHelper.GetPreviousIndex(num, drawingObjects.Count);
                    if (firstDrawObjectIndex < 0)
                    {
                        return false;
                    }
                    secondDrawObjectIndex = ShapeHelper.GetNextIndex(num, drawingObjects.Count);
                    if (secondDrawObjectIndex < 0)
                    {
                        return false;
                    }
                    firstDrawObject = drawingObjects[firstDrawObjectIndex];
                    secondDrawObject = drawingObjects[secondDrawObjectIndex];
                    replacesTransition = true;
                    insertionIndex = num;
                }
                else
                {
                    if (objectsBetweenIndexes.Count is < 2 or > 2)
                    {
                        return false;
                    }
                    firstDrawObject = objectsBetweenIndexes.First();
                    secondDrawObject = objectsBetweenIndexes.Last();
                    insertionIndex = drawingObjects.IndexOf(secondDrawObject);
                }
            }
            else
            {
                insertionIndex = drawingObjects.IndexOf(secondDrawObject);
            }
            return insertionIndex >= 0 && CanInsertLoopBetween(firstDrawObject, secondDrawObject) && TryInsertLoopAt(closeShape, firstDrawObject, secondDrawObject, insertionIndex, loopSetting, camShapes, replacesTransition);
        }

        private static bool TryInsertLoopAt(CloseShapeTool closeShape, IDrawObject incoming, IDrawObject secondDrawObject, int num, LoopSetting loopSetting, IReadOnlyList<CAMShapeTool>? camShapes, bool isManual)
        {
            List<IDrawObject>? list = CreateCornerLoop(incoming, secondDrawObject, loopSetting);
            if (list == null)
            {
                return false;
            }
            ShapeHelper.ConvertCurveToArc(list, keepIds: true);
            List<IDrawObject> drawingObjects = closeShape.CloseShapeParam.DrawingObjects;
            CloseShapeTool? item = CloseShapeTool.CreateCloseShapeFromShapes(drawingObjects.CloneWithSameId());
            if (item is null)
            {
                return false;
            }
            List<IDrawObject> drawObjects = list.CloneWithSameId();
            CloseShapeTool? closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(drawObjects);
            if (closeShapeTool is null)
            {
                return false;
            }
            if (list.Count > 3)
            {
                IDrawObject drawObject = closeShapeTool.CloseShapeParam.DrawingObjects.First();
                IDrawObject otherDrawObject = closeShapeTool.CloseShapeParam.DrawingObjects.Last();
                _ = closeShapeTool.CloseShapeParam.DrawingObjects.Remove(drawObject);
                _ = closeShapeTool.CloseShapeParam.DrawingObjects.Remove(otherDrawObject);
            }
            List<CloseShapeTool> closeShapes = [item];
            if (IsInsideOrIntersecting(closeShapes, closeShapeTool))
            {
                return false;
            }
            if (IsCollidingWithLoopShapes(CreateLoopShapeGroups(camShapes), closeShapeTool))
            {
                return false;
            }
            if (IsIntersectingUnconnectedEdge(incoming, secondDrawObject, list, drawingObjects))
            {
                return false;
            }
            if (isManual)
            {
                drawingObjects.RemoveAt(num);
            }
            drawingObjects.InsertRange(num, list);
            closeShape.ForceUpdate();
            return true;
        }

        internal static List<IDrawObject>? CreateCornerLoop(IDrawObject? incoming, IDrawObject? outgoing, LoopSetting settings, double tolerance = 0.01)
        {
            if (incoming == null || outgoing == null || !IsCuttingShape(incoming) || !IsCuttingShape(outgoing)
                || incoming.ShapeParam.IsGeneratedObject() || outgoing.ShapeParam.IsGeneratedObject())
            {
                return null;
            }

            bool mixedCircularTypes = (incoming, outgoing) is (ArcTool, CurveTool) or (CurveTool, ArcTool);
            if (mixedCircularTypes)
            {
                return null;
            }

            IDrawObject first = incoming is ArcTool incomingArc ? ArcHelper.ConvertArcToCurve(incomingArc, keepId: true) : incoming;
            IDrawObject second = outgoing is ArcTool outgoingArc ? ArcHelper.ConvertArcToCurve(outgoingArc, keepId: true) : outgoing;
            List<IDrawObject>? loop = (first, second) switch
            {
                (LineTool a, LineTool b) when IsSharpCorner(a, b) => CreateLineLineLoop(b, a, settings),
                (LineTool line, CurveTool curve) when IsSharpCorner(line, curve) => CreateCurveLineLoop(curve, line, settings, tolerance),
                (CurveTool curve, LineTool line) when IsSharpCorner(curve, line) => CreateLineCurveLoop(line, curve, settings, tolerance),
                (CurveTool a, CurveTool b) when IsSharpCorner(a, b) => CreateCurveCurveLoop(b, a, settings, tolerance),
                _ => null
            };
            if (loop == null)
            {
                return null;
            }

            _ = loop.RemoveAll(edge => edge is LineTool { LineParam.Length: 0 });
            if (loop.Count == 0)
            {
                return null;
            }

            foreach (IDrawObject edge in loop)
            {
                edge.OperationMode.Mode = CommonEnums.EOperationMode.Loop;
                edge.ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(first.ShapeParam.Bevel);
            }
            CopyBevel(first, loop[0]);
            CopyBevel(second, loop[^1]);
            if (loop.Count == 5)
            {
                CopyBevel(first, loop[1]);
                CopyBevel(second, loop[3]);
            }

            CutEdgeNotCutEdgeHelper.InheritMode(first, second, loop);
            if (GetMiddleLoopObject(loop) is { } middle)
            {
                CAxisHelper.SetCAxisForIngoredObjects(loop, [middle]);
            }
            return loop;

            static void CopyBevel(IDrawObject source, IDrawObject edge)
            {
                edge.BevelOperationMode = source.BevelOperationMode;
                edge.ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(source.ShapeParam.Bevel);
            }
        }

        private static List<IDrawObject>? CreateLineLineLoop(LineTool firstLine, LineTool secondLine, LoopSetting loopSetting)
        {
            if ((firstLine.LineParam.Angle % 180.0).Round() == (secondLine.LineParam.Angle % 180.0).Round())
            {
                return null;
            }
            List<IDrawObject> list = [];
            UnitPoint unitPoint = LineHelper.FindApparentIntersectPoint(firstLine, secondLine, requireOnFirst: true, requireOnSecond: true);
            if (unitPoint.IsNaN)
            {
                return null;
            }
            double num = ConversionHelper.DegressToRadians(firstLine.LineParam.Angle - 180.0);
            UnitPoint secondUnitPoint = HitUtil.LineEndpointFloating(unitPoint, num, loopSetting.Radius, roundToWhole: false);
            num = ConversionHelper.DegressToRadians(secondLine.LineParam.Angle);
            UnitPoint thirdUnitPoint = HitUtil.LineEndpointFloating(unitPoint, num, loopSetting.Radius, roundToWhole: false);
            UnitPoint p = secondLine.LineParam.EndPoint;
            if (PointHelper.Distance(secondLine.LineParam.EndPoint, unitPoint) > PointHelper.Distance(secondLine.LineParam.StartPoint, unitPoint))
            {
                p = secondLine.LineParam.StartPoint;
                num = ConversionHelper.DegressToRadians(secondLine.LineParam.Angle - 180.0);
                thirdUnitPoint = HitUtil.LineEndpointFloating(unitPoint, num, loopSetting.Radius, roundToWhole: false);
            }
            UnitPoint p2 = firstLine.LineParam.StartPoint;
            if (PointHelper.Distance(firstLine.LineParam.EndPoint, unitPoint) < PointHelper.Distance(firstLine.LineParam.StartPoint, unitPoint))
            {
                p2 = firstLine.LineParam.EndPoint;
                num = ConversionHelper.DegressToRadians(firstLine.LineParam.Angle);
                secondUnitPoint = HitUtil.LineEndpointFloating(unitPoint, num, loopSetting.Radius, roundToWhole: false);
            }
            list.Add(LineTool.GetLine(new LineParameter(p, unitPoint)
            {
                IsGenerated = true
            }));
            list.AddRange(CreateLoopFromCorner(unitPoint, secondUnitPoint, thirdUnitPoint, loopSetting));
            list.Add(LineTool.GetLine(new LineParameter(unitPoint, p2)
            {
                IsGenerated = true
            }));
            return list;
        }

        private static List<IDrawObject>? CreateLineCurveLoop(LineTool line, CurveTool curve, LoopSetting loopSetting, double tolerance = 0.01)
        {
            List<IDrawObject> list = [];
            double firstX = 0.0;
            double firstY = 0.0;
            double secondX = 0.0;
            double secondY = 0.0;
            UnitPoint unitPoint;
            if (curve.CurveParam.EndPoint.EqualsInPrecision4(line.LineParam.StartPoint))
            {
                unitPoint = line.LineParam.StartPoint;
            }
            else
            {
                int num = CircleHelper.FindLineCircleIntersections(curve.CurveParam.CenterPoint.XWhole, curve.CurveParam.CenterPoint.YWhole, curve.CurveParam.Radius, line.LineParam.StartPoint.XWhole, line.LineParam.StartPoint.YWhole, line.LineParam.EndPoint.XWhole, line.LineParam.EndPoint.YWhole, ref firstX, ref firstY, ref secondX, ref secondY);
                if (num == 0)
                {
                    return null;
                }
                unitPoint = new UnitPoint(firstX, firstY);
                UnitPoint otherSecondUnitPoint = new(secondX, secondY);
                if (num == 2)
                {
                    unitPoint = ShapeHelper.SelectLineAndArcIntersectionPointExtended(line, curve, unitPoint, otherSecondUnitPoint, preferFirst: false);
                }
            }
            double angle = ConversionHelper.DegressToRadians(line.LineParam.Angle - 180.0);
            UnitPoint secondUnitPoint = HitUtil.LineEndpointFloating(unitPoint, angle, loopSetting.Radius, roundToWhole: false);
            if (unitPoint.EqualsInPrecision(curve.CurveParam.EndPoint, tolerance))
            {
                LineTool lineSegmentFragmentFromCurve = ShapeHelper.GetLineSegmentFragmentFromCurve(curve, atStart: false);
                angle = ConversionHelper.DegressToRadians(lineSegmentFragmentFromCurve.LineParam.Angle);
            }
            else
            {
                angle = ConversionHelper.DegressToRadians(LineHelper.LineAngle(curve.CurveParam.EndPoint, unitPoint));
            }
            UnitPoint thirdUnitPoint = HitUtil.LineEndpointFloating(unitPoint, angle, loopSetting.Radius, roundToWhole: false);
            list.Add(LineTool.GetLine(new LineParameter(curve.CurveParam.EndPoint, unitPoint)
            {
                IsGenerated = true
            }));
            list.AddRange(CreateLoopFromCorner(unitPoint, secondUnitPoint, thirdUnitPoint, loopSetting));
            list.Add(LineTool.GetLine(new LineParameter(unitPoint, line.LineParam.StartPoint)
            {
                IsGenerated = true
            }));
            return list;
        }

        private static List<IDrawObject>? CreateCurveLineLoop(CurveTool curve, LineTool line, LoopSetting loopSetting, double tolerance = 0.01)
        {
            List<IDrawObject> list = [];
            double firstX = 0.0;
            double firstY = 0.0;
            double secondX = 0.0;
            double secondY = 0.0;
            int num = CircleHelper.FindLineCircleIntersections(curve.CurveParam.CenterPoint.XWhole, curve.CurveParam.CenterPoint.YWhole, curve.CurveParam.Radius, line.LineParam.StartPoint.XWhole, line.LineParam.StartPoint.YWhole, line.LineParam.EndPoint.XWhole, line.LineParam.EndPoint.YWhole, ref firstX, ref firstY, ref secondX, ref secondY);
            if (num == 0)
            {
                return null;
            }
            UnitPoint unitPoint = new(firstX, firstY);
            UnitPoint otherSecondUnitPoint = new(secondX, secondY);
            if (num == 2)
            {
                unitPoint = ShapeHelper.SelectLineAndArcIntersectionPointExtended(line, curve, unitPoint, otherSecondUnitPoint, preferFirst: true);
            }
            double angle;
            if (unitPoint.EqualsInPrecision(curve.CurveParam.StartPoint, tolerance))
            {
                LineTool lineSegmentFragmentFromCurve = ShapeHelper.GetLineSegmentFragmentFromCurve(curve, atStart: true);
                angle = ConversionHelper.DegressToRadians(lineSegmentFragmentFromCurve.LineParam.Angle - 180.0);
            }
            else
            {
                angle = ConversionHelper.DegressToRadians(LineHelper.LineAngle(curve.CurveParam.StartPoint, unitPoint));
            }
            UnitPoint secondUnitPoint = HitUtil.LineEndpointFloating(unitPoint, angle, loopSetting.Radius, roundToWhole: false);
            angle = ConversionHelper.DegressToRadians(line.LineParam.Angle);
            UnitPoint thirdUnitPoint = HitUtil.LineEndpointFloating(unitPoint, angle, loopSetting.Radius, roundToWhole: false);
            list.Add(LineTool.GetLine(new LineParameter(line.LineParam.EndPoint, unitPoint)
            {
                IsGenerated = true
            }));
            list.AddRange(CreateLoopFromCorner(unitPoint, secondUnitPoint, thirdUnitPoint, loopSetting));
            list.Add(LineTool.GetLine(new LineParameter(unitPoint, curve.CurveParam.StartPoint)
            {
                IsGenerated = true
            }));
            return list;
        }

        private static List<IDrawObject>? CreateCurveCurveLoop(CurveTool firstCurve, CurveTool secondCurve, LoopSetting loopSetting, double tolerance = 0.01)
        {
            List<IDrawObject> list = [];
            List<IDrawObject> ordered = [secondCurve, firstCurve];
            ShapeHelper.ArrangeShapesInStartEndFormat(ref ordered);
            if (ordered[0] is not CurveTool incoming || ordered[1] is not CurveTool outgoing)
            {
                return null;
            }
            secondCurve = incoming;
            firstCurve = outgoing;
            LineTool tangentLineAtGivenAngle = ArcHelper.GetTangentLineAtGivenAngle(secondCurve, secondCurve.CurveParam.EndAngle, 5.0);
            LineTool otherTangentLineAtGivenAngle = ArcHelper.GetTangentLineAtGivenAngle(firstCurve, firstCurve.CurveParam.StartAngle, 5.0);
            UnitPoint unitPoint = LineHelper.FindApparentIntersectPoint(tangentLineAtGivenAngle, otherTangentLineAtGivenAngle, requireOnFirst: true, requireOnSecond: true);
            if (unitPoint.IsNaN)
            {
                return null;
            }
            double num = unitPoint.XWhole;
            double unitPointY = unitPoint.YWhole;
            double xWhole = unitPoint.XWhole;
            double centerY = unitPoint.YWhole;
            UnitPoint otherUnitPoint = new(num, unitPointY);
            _ = new UnitPoint(xWhole, centerY);
            double angle;
            if (otherUnitPoint.EqualsInPrecision(firstCurve.CurveParam.StartPoint, tolerance))
            {
                LineTool lineSegmentFragmentFromCurve = ShapeHelper.GetLineSegmentFragmentFromCurve(firstCurve, atStart: true);
                angle = ConversionHelper.DegressToRadians(lineSegmentFragmentFromCurve.LineParam.Angle - 180.0);
            }
            else
            {
                angle = ConversionHelper.DegressToRadians(LineHelper.LineAngle(firstCurve.CurveParam.StartPoint, otherUnitPoint));
            }
            UnitPoint secondUnitPoint = HitUtil.LineEndpointFloating(otherUnitPoint, angle, loopSetting.Radius, roundToWhole: false);
            if (otherUnitPoint.EqualsInPrecision(secondCurve.CurveParam.EndPoint, tolerance))
            {
                LineTool otherLineSegmentFragmentFromCurve = ShapeHelper.GetLineSegmentFragmentFromCurve(secondCurve, atStart: false);
                angle = ConversionHelper.DegressToRadians(otherLineSegmentFragmentFromCurve.LineParam.Angle);
            }
            else
            {
                angle = ConversionHelper.DegressToRadians(LineHelper.LineAngle(secondCurve.CurveParam.EndPoint, otherUnitPoint));
            }
            UnitPoint thirdUnitPoint = HitUtil.LineEndpointFloating(otherUnitPoint, angle, loopSetting.Radius, roundToWhole: false);
            if (!secondCurve.CurveParam.EndPoint.Equals(otherUnitPoint))
            {
                list.Add(LineTool.GetLine(new LineParameter(secondCurve.CurveParam.EndPoint, otherUnitPoint)
                {
                    IsGenerated = true
                }));
            }
            list.AddRange(CreateLoopFromCorner(otherUnitPoint, secondUnitPoint, thirdUnitPoint, loopSetting));
            if (!secondCurve.CurveParam.StartPoint.Equals(otherUnitPoint))
            {
                list.Add(LineTool.GetLine(new LineParameter(otherUnitPoint, firstCurve.CurveParam.StartPoint)
                {
                    IsGenerated = true
                }));
            }
            return list;
        }

        private static List<IDrawObject> CreateLoopFromCorner(UnitPoint firstUnitPoint, UnitPoint secondUnitPoint, UnitPoint thirdUnitPoint, LoopSetting loopSetting)
        {
            List<IDrawObject> list = [];
            if (loopSetting.IsArc)
            {
                LineTool line = LineTool.GetLine(new LineParameter(firstUnitPoint, secondUnitPoint));
                LineTool otherLine = LineTool.GetLine(new LineParameter(firstUnitPoint, thirdUnitPoint));
                ArcTool cornerArc = CreateCornerArc(line, otherLine, loopSetting);
                CurveTool item = ArcHelper.ConvertArcToCurve(cornerArc, keepId: true);
                List<IDrawObject> drawObjects = [otherLine, item, line];
                List<IDrawObject> otherDrawObjects = drawObjects;
                ShapeHelper.ArrangeShapesInStartEndFormat(ref otherDrawObjects);
                if (otherDrawObjects.FirstOrDefault(edge => edge is CurveTool) is CurveTool arrangedCurve)
                {
                    _ = ArcHelper.ConvertCurveToArc(arrangedCurve, keepId: true);
                }
                foreach (IDrawObject drawObject in otherDrawObjects)
                {
                    drawObject.OperationMode.Mode = CommonEnums.EOperationMode.Loop;
                    list.Add(drawObject);
                }
            }
            else
            {
                LineTool secondLine = LineTool.GetLine(new LineParameter(firstUnitPoint, thirdUnitPoint));
                secondLine.OperationMode.Mode = CommonEnums.EOperationMode.Loop;
                list.Add(secondLine);
                LineTool thirdLine = LineTool.GetLine(new LineParameter(thirdUnitPoint, secondUnitPoint));
                thirdLine.OperationMode.Mode = CommonEnums.EOperationMode.Loop;
                list.Add(thirdLine);
                LineTool fourthLine = LineTool.GetLine(new LineParameter(secondUnitPoint, firstUnitPoint));
                fourthLine.OperationMode.Mode = CommonEnums.EOperationMode.Loop;
                list.Add(fourthLine);
            }
            return list;
        }

        private static ArcTool CreateCornerArc(LineTool firstLine, LineTool secondLine, LoopSetting loopSetting)
        {
            double radius = loopSetting.Radius;
            UnitPoint unitPoint = LineHelper.FindApparentIntersectPoint(firstLine, secondLine, requireOnFirst: true, requireOnSecond: true);
            double num = firstLine.LineParam.Angle - secondLine.LineParam.Angle;
            num %= 360.0;
            if (num < 0.0)
            {
                num = 360.0 + num;
            }
            double halfAngle = num / 2.0;
            double startDistance = PointHelper.Distance(unitPoint, secondLine.LineParam.StartPoint);
            double endDistance = PointHelper.Distance(unitPoint, secondLine.LineParam.EndPoint);
            UnitPoint firstUnitPoint = (startDistance > endDistance) ? secondLine.LineParam.StartPoint : secondLine.LineParam.EndPoint;
            double angle = ConversionHelper.DegressToRadians(secondLine.LineParam.Angle + halfAngle);
            UnitPoint otherUnitPoint = HitUtil.LineEndpointFloating(unitPoint, angle, radius, roundToWhole: false);
            double firstDistance = PointHelper.Distance(firstUnitPoint, otherUnitPoint);
            UnitPoint secondUnitPoint = HitUtil.LineEndpointFloating(unitPoint, angle + ConversionHelper.DegressToRadians(180.0), radius, roundToWhole: false);
            double secondDistance = PointHelper.Distance(firstUnitPoint, secondUnitPoint);
            if (secondDistance < firstDistance)
            {
                otherUnitPoint = secondUnitPoint;
                angle += ConversionHelper.DegressToRadians(180.0);
            }
            LineTool line = LineTool.GetLine(new LineParameter(otherUnitPoint, unitPoint));
            double upperAngle = line.LineParam.Angle + (90.0 - halfAngle);
            double lowerAngle = line.LineParam.Angle - (90.0 - halfAngle);
            UnitPoint thirdUnitPoint = CircleHelper.PointOnCircleAtAngle(otherUnitPoint, radius, upperAngle);
            UnitPoint fourthUnitPoint = CircleHelper.PointOnCircleAtAngle(otherUnitPoint, radius, lowerAngle);
            UnitPoint p = HitUtil.LineEndpointFloating(thirdUnitPoint, angle, 10.0, roundToWhole: false);
            LineTool otherLine = LineTool.GetLine(new LineParameter(thirdUnitPoint, p));
            UnitPoint apparentIntersectPoint = LineHelper.FindApparentIntersectPoint(secondLine, otherLine, requireOnFirst: true, requireOnSecond: true);
            UnitPoint p2 = HitUtil.LineEndpointFloating(fourthUnitPoint, angle, 10.0, roundToWhole: false);
            LineTool thirdLine = LineTool.GetLine(new LineParameter(fourthUnitPoint, p2));
            UnitPoint otherApparentIntersectPoint = LineHelper.FindApparentIntersectPoint(firstLine, thirdLine, requireOnFirst: true, requireOnSecond: true);
            if (startDistance < endDistance)
            {
                secondLine.LineParam.EndPoint = apparentIntersectPoint;
            }
            else
            {
                secondLine.LineParam.StartPoint = apparentIntersectPoint;
            }
            startDistance = PointHelper.Distance(unitPoint, firstLine.LineParam.StartPoint);
            endDistance = PointHelper.Distance(unitPoint, firstLine.LineParam.EndPoint);
            if (startDistance < endDistance)
            {
                firstLine.LineParam.EndPoint = otherApparentIntersectPoint;
            }
            else
            {
                firstLine.LineParam.StartPoint = otherApparentIntersectPoint;
            }
            UnitPoint shift = apparentIntersectPoint - thirdUnitPoint;
            otherUnitPoint += shift;
            ArcTool arc = ArcHelper.GetArc(otherUnitPoint, radius, apparentIntersectPoint, otherApparentIntersectPoint);
            UnitPoint arcCenter = arc.ArcParam.ArcCenter;
            double centerAngle = LineHelper.LineAngle(otherUnitPoint, arcCenter).Round();
            double cornerAngle = LineHelper.LineAngle(unitPoint, otherUnitPoint).Round();
            if (Math.Abs(centerAngle - cornerAngle) % 360.0 > 1.0)
            {
                arc = ArcHelper.GetArc(otherUnitPoint, radius, otherApparentIntersectPoint, apparentIntersectPoint);
            }
            return arc;
        }

        public static bool DeleteLoopsAutomaticIncludingBevel(CloseShapeTool? closeShape)
        {
            if (closeShape == null)
            {
                return false;
            }
            bool flag = CanDeleteLoopsFromCloseShape(closeShape);
            bool canDeleteLoopsFromCloseShape = CanDeleteLoopsFromCloseShape(closeShape.TopBevelCloseShape);
            bool hasBottomLoops = CanDeleteLoopsFromCloseShape(closeShape.BottomBevelCloseShape);
            if (!flag && !canDeleteLoopsFromCloseShape && !hasBottomLoops)
            {
                return false;
            }
            bool mainDeleted = false;
            bool topDeleted = false;
            bool bottomDeleted = false;
            if (flag)
            {
                mainDeleted = DeleteLoopsAutomatic(closeShape);
            }
            if (canDeleteLoopsFromCloseShape)
            {
                topDeleted = DeleteLoopsAutomatic(closeShape.TopBevelCloseShape);
            }
            if (hasBottomLoops)
            {
                bottomDeleted = DeleteLoopsAutomatic(closeShape.BottomBevelCloseShape);
            }
            return mainDeleted || topDeleted || bottomDeleted;
        }

        public static bool DeleteLoopsAutomatic(CloseShapeTool? firstCloseShape, BevelCuttingType bevelCuttingType = BevelCuttingType.Side, CloseShapeTool? secondCloseShape = null)
        {
            if (firstCloseShape == null)
            {
                return false;
            }
            List<List<IDrawObject>> loops = GetLoops(firstCloseShape);
            if (loops != null && loops.Count != 0)
            {
                bool flag = false;
                {
                    foreach (List<IDrawObject> item in loops)
                    {
                        if (item.Count < 3)
                        {
                            continue;
                        }
                        List<IDrawObject> drawingObjects = firstCloseShape.CloseShapeParam.DrawingObjects;
                        int num = drawingObjects.IndexOf(item.First());
                        if (num != -1)
                        {
                            int previousIndex = ShapeHelper.GetPreviousIndex(num, drawingObjects.Count);
                            int nextIndex = num + item.Count;
                            if (nextIndex >= drawingObjects.Count)
                            {
                                nextIndex = 0;
                            }
                            IDrawObject otherDrawObject = drawingObjects[previousIndex];
                            IDrawObject drawObject = drawingObjects[nextIndex];
                            bool canDelete = (bevelCuttingType != BevelCuttingType.Bottom || secondCloseShape == null) ? TryReplaceLoopWithCorner(firstCloseShape, item, otherDrawObject, drawObject, num) : TryReplaceBevelLoopWithCorner(bevelCuttingType, firstCloseShape, item, otherDrawObject, drawObject, num, secondCloseShape);
                            if (!flag)
                            {
                                flag = canDelete;
                            }
                            if (canDelete)
                            {
                                firstCloseShape.ForceUpdate();
                            }
                        }
                    }
                    return flag;
                }
            }
            return false;
        }

        public static bool DeleteLoopsManually(BevelCuttingType bevelCuttingType, CloseShapeTool firstCloseShape, List<IDrawObject> drawObjects, CloseShapeTool? secondCloseShape = null)
        {
            ArgumentNullException.ThrowIfNull(firstCloseShape);
            ArgumentNullException.ThrowIfNull(drawObjects);
            if (drawObjects.Count == 0 || (bevelCuttingType == BevelCuttingType.Bottom && secondCloseShape == null))
            {
                return false;
            }
            List<IDrawObject> drawingObjects = firstCloseShape.CloseShapeParam.DrawingObjects;
            int num = drawingObjects.IndexOf(drawObjects[0]);
            if (num == -1)
            {
                return false;
            }
            int previousIndex = ShapeHelper.GetPreviousIndex(num, drawingObjects.Count);
            int nextIndex = num + drawObjects.Count;
            if (nextIndex >= drawingObjects.Count)
            {
                nextIndex = 0;
            }
            IDrawObject otherDrawObject = drawingObjects[previousIndex];
            IDrawObject drawObject = drawingObjects[nextIndex];
            return bevelCuttingType == BevelCuttingType.Side
                ? TryReplaceLoopWithCorner(firstCloseShape, drawObjects, otherDrawObject, drawObject, num)
                : TryRemoveLoop(bevelCuttingType, firstCloseShape, drawObjects, otherDrawObject, drawObject, num, secondCloseShape);
        }

        private static bool TryRemoveLoop(BevelCuttingType bevelCuttingType, CloseShapeTool? firstCloseShape, List<IDrawObject> drawObjects, IDrawObject firstDrawObject, IDrawObject secondDrawObject, int num, CloseShapeTool? secondCloseShape)
        {
            if (firstCloseShape == null)
            {
                return false;
            }
            List<IDrawObject> drawingObjects = firstCloseShape.CloseShapeParam.DrawingObjects;
            if (!ShapeHelper.IsObjectsConnected(firstDrawObject, secondDrawObject))
            {
                int firstDrawObjectIndex = drawingObjects.IndexOf(firstDrawObject);
                int secondDrawObjectIndex = drawingObjects.IndexOf(secondDrawObject);
                List<IDrawObject>? objectsBetweenIndexes = ShapeHelper.GetObjectsBetweenIndexes(drawingObjects, firstDrawObjectIndex, secondDrawObjectIndex);
                if (objectsBetweenIndexes == null || objectsBetweenIndexes.Count == 0 || objectsBetweenIndexes.Count < 2)
                {
                    return false;
                }
                if (objectsBetweenIndexes.Any(drawObject => drawObject.ShapeParam.IsReplacementObject))
                {
                    firstDrawObject = objectsBetweenIndexes.First();
                    secondDrawObject = objectsBetweenIndexes.Last();
                }
            }
            return TryReplaceBevelLoopWithCorner(bevelCuttingType, firstCloseShape, drawObjects, firstDrawObject, secondDrawObject, num, secondCloseShape);
        }

        private static bool TryReplaceLoopWithCorner(CloseShapeTool closeShape, List<IDrawObject> drawObjects, IDrawObject firstDrawObject, IDrawObject secondDrawObject, int num)
        {
            drawObjects.ForEach(item =>
            {
                _ = closeShape.CloseShapeParam.DrawingObjects.Remove(item);
            });
            UnitPoint endPoint = ShapeHelper.GetEndPoint(firstDrawObject);
            UnitPoint startPoint = ShapeHelper.GetStartPoint(secondDrawObject);
            IDrawObject? drawObject = null;
            if (!endPoint.IsConnected(startPoint, CommonConstants.MeetTolerance))
            {
                drawObject = GetCornerShape(firstDrawObject, secondDrawObject, drawObjects);
                if (drawObject == null)
                {
                    return false;
                }
                if (!drawObject.ShapeParam.Points.First().IsEqual(drawObject.ShapeParam.Points.Last()))
                {
                    IDrawObject otherDrawObject = drawObjects.First();
                    drawObject.ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(otherDrawObject.ShapeParam.Bevel);
                    closeShape.CloseShapeParam.DrawingObjects.Insert(num, drawObject);
                    drawObject.ShapeParam.CutEdgeNotCutEdgeInfo.SetInfo(isAppliedAutomatically: true, otherDrawObject.ShapeParam.CutEdgeNotCutEdgeInfo.Mode);
                }
            }
            return true;
        }

        private static bool TryReplaceBevelLoopWithCorner(BevelCuttingType bevelCuttingType, CloseShapeTool firstCloseShape, List<IDrawObject> drawObjects, IDrawObject firstDrawObject, IDrawObject secondDrawObject, int num, CloseShapeTool? secondCloseShape)
        {
            if (bevelCuttingType == BevelCuttingType.Bottom && secondCloseShape == null)
            {
                return false;
            }

            List<IDrawObject> edges = firstCloseShape.CloseShapeParam.DrawingObjects;
            List<IDrawObject> remaining = [.. edges];
            foreach (IDrawObject edge in drawObjects)
            {
                _ = remaining.Remove(edge);
            }
            if (remaining.Count == 0)
            {
                edges.Clear();
                return true;
            }

            UnitPoint endPoint = ShapeHelper.GetEndPoint(firstDrawObject);
            UnitPoint startPoint = ShapeHelper.GetStartPoint(secondDrawObject);
            IDrawObject? replacement = null;
            if (!endPoint.IsConnected(startPoint, CommonConstants.MeetTolerance))
            {
                if (firstDrawObject.ShapeParam.Bevel is not { } offsetBevel)
                {
                    return false;
                }
                OffsetShape offset = new()
                {
                    KeepOriginalShape = true,
                    OffsetBy = bevelCuttingType == BevelCuttingType.Bottom ? offsetBevel.BottomOffsetValue : offsetBevel.TopOffsetValue,
                    OffsetInside = bevelCuttingType != BevelCuttingType.Bottom
                };
                replacement = GetBevelCornerShape(bevelCuttingType, firstDrawObject, secondDrawObject, offset,
                    ShapeHelper.GetDirection(remaining), secondCloseShape);
                if (replacement == null)
                {
                    return false;
                }
            }

            foreach (IDrawObject edge in drawObjects)
            {
                _ = edges.Remove(edge);
            }
            if (replacement?.ShapeParam.Points is { Length: > 1 } points && !points[0].IsEqual(points[^1]))
            {
                IDrawObject originalLoop = drawObjects[0];
                replacement.ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(originalLoop.ShapeParam.Bevel);
                edges.Insert(num, replacement);
                replacement.ShapeParam.CutEdgeNotCutEdgeInfo.SetInfo(isAppliedAutomatically: true, originalLoop.ShapeParam.CutEdgeNotCutEdgeInfo.Mode);
            }
            return true;
        }

        private static IDrawObject? GetCornerShape(IDrawObject firstDrawObject, IDrawObject secondDrawObject, List<IDrawObject> drawObjects)
        {
            List<IDrawObject> list = BuildCornerFromLoop(firstDrawObject, secondDrawObject, drawObjects);
            return list.Count > 2 ? list[1] : null;
        }

        private static List<IDrawObject> BuildCornerFromLoop(IDrawObject firstDrawObject, IDrawObject secondDrawObject, List<IDrawObject> drawObjects)
        {
            List<IDrawObject> list = [];
            if (drawObjects.FirstOrDefault() is LineTool lineTool && drawObjects.LastOrDefault() is LineTool otherLineTool)
            {
                LoopLineInfo @class = GetLoopLineInfo(lineTool, firstDrawObject);
                if (!@class.IsConnected)
                {
                    @class.IsReversed = true;
                    @class = GetLoopLineInfo(lineTool, secondDrawObject);
                }
                LoopLineInfo class2 = GetLoopLineInfo(otherLineTool, secondDrawObject);
                if (!class2.IsConnected)
                {
                    class2.IsReversed = true;
                    class2 = GetLoopLineInfo(otherLineTool, firstDrawObject);
                }
                UnitPoint unitPoint = UnitPoint.Empty;
                UnitPoint endPoint = UnitPoint.Empty;
                LineTool otherLine;
                if (!@class.IsReversed)
                {
                    LineTool line = LineTool.GetLine(new LineParameter(@class.Point, @class.SecondPoint));
                    otherLine = LineTool.GetLine(new LineParameter(line.LineParam.StartPoint, HitUtil.LineEndpointFloating(line.LineParam.StartPoint, ConversionHelper.DegressToRadians(line.LineParam.Angle - 90.0), 1.0, roundToWhole: false)));
                    unitPoint = line.LineParam.StartPoint;
                }
                else
                {
                    LineTool secondLine = LineTool.GetLine(new LineParameter(@class.Point, @class.SecondPoint));
                    otherLine = LineTool.GetLine(new LineParameter(secondLine.LineParam.StartPoint, HitUtil.LineEndpointFloating(secondLine.LineParam.StartPoint, ConversionHelper.DegressToRadians(secondLine.LineParam.Angle + 90.0), 1.0, roundToWhole: false)));
                    endPoint = secondLine.LineParam.StartPoint;
                }
                LineTool thirdLine;
                if (!class2.IsReversed)
                {
                    LineTool fourthLine = LineTool.GetLine(new LineParameter(class2.Point, class2.SecondPoint));
                    thirdLine = LineTool.GetLine(new LineParameter(fourthLine.LineParam.StartPoint, HitUtil.LineEndpointFloating(fourthLine.LineParam.StartPoint, ConversionHelper.DegressToRadians(fourthLine.LineParam.Angle + 90.0), 1.0, roundToWhole: false)));
                    endPoint = fourthLine.LineParam.StartPoint;
                }
                else
                {
                    LineTool fifthLine = LineTool.GetLine(new LineParameter(class2.Point, class2.SecondPoint));
                    thirdLine = LineTool.GetLine(new LineParameter(fifthLine.LineParam.StartPoint, HitUtil.LineEndpointFloating(fifthLine.LineParam.StartPoint, ConversionHelper.DegressToRadians(fifthLine.LineParam.Angle - 90.0), 1.0, roundToWhole: false)));
                    unitPoint = fifthLine.LineParam.StartPoint;
                }
                UnitPoint crossing = UnitPoint.Empty;
                if (!LineHelper.LinesIntersect(otherLine.LineParam.StartPoint, otherLine.LineParam.EndPoint, thirdLine.LineParam.StartPoint, thirdLine.LineParam.EndPoint, ref crossing, requireOnFirst: true, requireOnSecond: true))
                {
                    return list;
                }
                double value = PointHelper.Distance(crossing, unitPoint);
                value = Math.Round(value, 6);
                CurveParameter curveParameter = new(crossing, value, unitPoint, endPoint, CommonEnums.EArc3PDirection.kCW)
                {
                    IsGenerated = true
                };
                CurveParameter shapeParam = curveParameter;
                CurveTool item = (CurveTool)ShapeFactory.CreateShape(CommonEnums.EShape.Curve, shapeParam);
                list.Add(firstDrawObject);
                list.Add(item);
                list.Add(secondDrawObject);
                return list;
            }
            return list;
        }

        private static IDrawObject? GetBevelCornerShape(BevelCuttingType type, IDrawObject incoming, IDrawObject outgoing,
            OffsetShape offset, CommonEnums.EArc3PDirection direction, CloseShapeTool? reference)
        {
            IReadOnlyList<IDrawObject>? meeting = ConnectCloseShapeV2(type, incoming, outgoing, offset, direction, reference);
            return meeting is { Count: > 2 } ? meeting[1] : null;
        }

        public static IReadOnlyList<IDrawObject>? ConnectCloseShapeV2(BevelCuttingType bevelCuttingType, IDrawObject firstDrawObject,
            IDrawObject secondDrawObject, OffsetShape offsetShape, CommonEnums.EArc3PDirection eArc3PDirection0, CloseShapeTool? closeShape)
        {
            ArgumentNullException.ThrowIfNull(firstDrawObject);
            ArgumentNullException.ThrowIfNull(secondDrawObject);
            ArgumentNullException.ThrowIfNull(offsetShape);

            IDrawObject? firstReference = firstDrawObject;
            IDrawObject? secondReference = secondDrawObject;
            if (closeShape != null && bevelCuttingType is BevelCuttingType.Bottom or BevelCuttingType.Side)
            {
                List<IDrawObject> edges = closeShape.CloseShapeParam.DrawingObjects;
                firstReference = FindReferenceEdge(edges, firstDrawObject.Id);
                secondReference = FindReferenceEdge(edges, secondDrawObject.Id);
                if (firstReference == null || secondReference == null)
                {
                    return null;
                }
            }

            double distance = offsetShape.OffsetBy;
            bool inside = offsetShape.OffsetInside;
            UnitPoint intersection = firstReference.ObjectType == firstDrawObject.ObjectType && secondReference.ObjectType == secondDrawObject.ObjectType
                ? FindReferenceIntersection(firstReference, secondReference) : UnitPoint.Null;
            List<IDrawObject>? meeting = (firstDrawObject, secondDrawObject) switch
            {
                (LineTool first, LineTool second) => ShapeHelper.MeetLines(
                    LineTool.GetLine(first.LineParam), LineTool.GetLine(second.LineParam), distance, inside, intersection, eArc3PDirection0),
                (LineTool line, CurveTool curve) => ShapeHelper.MeetLineCurve(
                    LineTool.GetLine(line.LineParam), CurveTool.GetCurve(curve.CurveParam), distance, inside, intersection, eArc3PDirection0),
                (CurveTool curve, LineTool line) => ShapeHelper.MeetCurveLine(
                    CurveTool.GetCurve(curve.CurveParam), LineTool.GetLine(line.LineParam), distance, inside, intersection, eArc3PDirection0),
                (CurveTool first, CurveTool second) => ShapeHelper.MeetCurveCurve(
                    CurveTool.GetCurve(first.CurveParam), CurveTool.GetCurve(second.CurveParam), distance, inside, intersection, eArc3PDirection0),
                (CircleTool, CircleTool) => [firstDrawObject, secondDrawObject],
                _ => null
            };
            return meeting is { Count: > 0 } ? meeting : null;
        }

        private static IDrawObject? FindReferenceEdge(List<IDrawObject> edges, string id)
        {
            IDrawObject? edge = edges.Find(candidate => string.Equals(candidate.Id, id, StringComparison.Ordinal));
            return edge switch
            {
                null => null,
                ArcTool arc => ArcHelper.ConvertArcToCurve((ArcTool)arc.CloneDrawingObjectWithSameId()),
                _ => edge.CloneDrawingObjectWithSameId()
            };
        }

        private static UnitPoint FindReferenceIntersection(IDrawObject first, IDrawObject second)
        {
            UnitPoint firstPoint = UnitPoint.Empty;
            UnitPoint secondPoint = UnitPoint.Empty;
            int intersections;
            switch (first, second)
            {
                case (LineTool a, LineTool b):
                    UnitPoint intersection = LineHelper.FindApparentIntersectPoint(b, a, requireOnFirst: true, requireOnSecond: true);
                    return intersection.IsNaN ? UnitPoint.Null : intersection;
                case (LineTool line, CurveTool curve):
                    intersections = IntersectionHelper.CurveLineIntersection(curve, line, ref firstPoint, ref secondPoint, nearLineEnd: false);
                    break;
                case (CurveTool curve, LineTool line):
                    intersections = IntersectionHelper.CurveLineIntersection(curve, line, ref firstPoint, ref secondPoint, nearLineEnd: false);
                    break;
                case (CurveTool a, CurveTool b):
                    intersections = IntersectionHelper.CurveCurveIntersection(a.CurveParam, b.CurveParam,
                        CommonConstants.IntersectionTestTolerance, ref firstPoint, ref secondPoint);
                    break;
                default:
                    return UnitPoint.Null;
            }

            return intersections == 0 ? UnitPoint.Null : firstPoint;
        }

        private static LoopLineInfo GetLoopLineInfo(LineTool lineTool, IDrawObject drawObject)
        {
            LoopLineInfo @class = new()
            {
                IsConnected = false
            };
            (UnitPoint Start, UnitPoint End)? ends = drawObject switch
            {
                CurveTool { ObjectType: CommonEnums.EShape.Curve } curve => (curve.CurveParam.StartPoint, curve.CurveParam.EndPoint),
                LineTool { ObjectType: CommonEnums.EShape.Line } line => (line.LineParam.StartPoint, line.LineParam.EndPoint),
                ArcTool { ObjectType: CommonEnums.EShape.Arc } arc => (arc.ArcParam.StartPoint, arc.ArcParam.EndPoint),
                _ => null
            };
            if (ends is not { } other)
            {
                return @class;
            }

            UnitPoint start = lineTool.LineParam.StartPoint;
            UnitPoint end = lineTool.LineParam.EndPoint;
            if (start.IsEqual(other.End) || start.IsEqual(other.Start))
            {
                @class.IsConnected = true;
                @class.Point = start;
                @class.SecondPoint = end;
            }
            else if (end.IsEqual(other.End) || end.IsEqual(other.Start))
            {
                @class.IsConnected = true;
                @class.Point = end;
                @class.SecondPoint = start;
            }
            return @class;
        }

        internal static bool IsInsideOrIntersecting(List<CloseShapeTool> closeShapes, CloseShapeTool closeShape)
        {
            foreach (CloseShapeTool item in closeShapes)
            {
                IEnumerable<IDrawObject> enumerable = (closeShape.CloseShapeParam.DrawingObjects.Count > 3) ? closeShape.CloseShapeParam.DrawingObjects.Skip(1).Take(3) : closeShape.CloseShapeParam.DrawingObjects;
                foreach (IDrawObject drawObject in enumerable)
                {
                    if (item.IsPointInside(drawObject.ShapeParam.Points.First()) && item.IsPointInside(drawObject.ShapeParam.Points.Last()))
                    {
                        return true;
                    }
                }
                foreach (IDrawObject drawingObject in item.CloseShapeParam.DrawingObjects)
                {
                    foreach (IDrawObject otherDrawingObject in closeShape.CloseShapeParam.DrawingObjects)
                    {
                        if (LoopEdgesIntersect(drawingObject, otherDrawingObject))
                        {
                            return true;
                        }
                    }
                }
            }
            return false;
        }

        private static bool LoopEdgesIntersect(IDrawObject first, IDrawObject second)
        {
            return (first, second) switch
            {
                (LineTool line, CurveTool curve) =>
                    IntersectionHelper.LineCurveIntersectionOrConnected(line.LineParam, curve.CurveParam),
                (ArcTool arc, CurveTool curve) =>
                    IntersectionHelper.CurveCurveIntersectionOrConnected(arc.ArcParam.GetCurveParameter(), curve.CurveParam),
                (CurveTool curve, CurveTool other) =>
                    IntersectionHelper.CurveCurveIntersectionOrConnected(curve.CurveParam, other.CurveParam),
                _ => IntersectionHelper.CheckObjectsIntersectingOrConnected(first, second)
            };
        }

        private static bool IsCollidingWithLoopShapes(List<LoopShapeGroup> loopShapeGroups, CloseShapeTool closeShape)
        {
            ManualNestingCollisionResult manualNestingCollisionResult = new()
            {
                IntersectionResult = IntersectionDetectionHelper.IntersectionResult.NoIntersection
            };
            ManualNestingCollisionResult otherManualNestingCollisionResult = manualNestingCollisionResult;
            bool flag = false;
            bool collides = false;
            for (int i = 0; i < loopShapeGroups.Count; i++)
            {
                LoopShapeGroup @class = loopShapeGroups[i];
                if (@class == null)
                {
                    continue;
                }
                for (int j = 0; j < @class.LoopShapeStates.Count; j++)
                {
                    LoopShapeState class2 = @class.LoopShapeStates[j];
                    if (class2 != null)
                    {
                        otherManualNestingCollisionResult = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersectsIncludingBevel(class2.CloseShape, closeShape, class2.IsOuter, checkMovingOuter: false);
                        if (otherManualNestingCollisionResult.IntersectionResult != IntersectionDetectionHelper.IntersectionResult.NoIntersection)
                        {
                            flag = true;
                            break;
                        }
                    }
                }
                if (otherManualNestingCollisionResult.IntersectionResult != IntersectionDetectionHelper.IntersectionResult.IsInside)
                {
                    continue;
                }
                for (int k = 0; k < @class.LoopShapeStates2.Count; k++)
                {
                    LoopShapeState class3 = @class.LoopShapeStates2[k];
                    if (class3 == null)
                    {
                        continue;
                    }
                    otherManualNestingCollisionResult = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersectsIncludingBevel(class3.CloseShape, closeShape, class3.IsOuter, checkMovingOuter: false);
                    if (otherManualNestingCollisionResult.IntersectionResult != IntersectionDetectionHelper.IntersectionResult.NoIntersection)
                    {
                        if (otherManualNestingCollisionResult.IntersectionResult == IntersectionDetectionHelper.IntersectionResult.IsInside)
                        {
                            flag = false;
                            collides = true;
                        }
                        break;
                    }
                }
            }
            if (flag)
            {
                return true;
            }
            List<IDrawObject> drawObjects = [.. closeShape.CloseShapeParam.DrawingObjects.Where(drawObject => drawObject.ObjectType == CommonEnums.EShape.Line)];
            for (int num = 0; num < loopShapeGroups.Count; num++)
            {
                LoopShapeGroup class4 = loopShapeGroups[num];
                if (class4 == null)
                {
                    continue;
                }
                if (!collides)
                {
                    for (int index = 0; index < class4.LoopShapeStates.Count; index++)
                    {
                        LoopShapeState class5 = class4.LoopShapeStates[index];
                        if (class5 != null && IsOverlappingAnyEdge(class5.CloseShape, drawObjects))
                        {
                            return true;
                        }
                    }
                    continue;
                }
                for (int stateIndex = 0; stateIndex < class4.LoopShapeStates2.Count; stateIndex++)
                {
                    LoopShapeState class6 = class4.LoopShapeStates2[stateIndex];
                    if (class6 != null && IsOverlappingAnyEdge(class6.CloseShape, drawObjects))
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        private static bool IsOverlappingAnyEdge(CloseShapeTool? closeShape, List<IDrawObject> drawObjects)
        {
            if (closeShape != null && drawObjects != null)
            {
                foreach (IDrawObject drawingObject in closeShape.CloseShapeParam.DrawingObjects)
                {
                    if (drawingObject.ObjectType != CommonEnums.EShape.Line)
                    {
                        continue;
                    }
                    foreach (IDrawObject item in drawObjects)
                    {
                        if (!(((LineTool)item).LineParam.Length < 0.001))
                        {
                            CommonEnums.LineOverLapType lineOverLapType = LineHelper.IsLinesOverlapping(((LineTool)drawingObject).LineParam, ((LineTool)item).LineParam);
                            if (lineOverLapType != CommonEnums.LineOverLapType.NoOverlap)
                            {
                                return true;
                            }
                        }
                    }
                }
                return false;
            }
            return false;
        }

        private static bool IsIntersectingUnconnectedEdge(IDrawObject firstDrawObject, IDrawObject secondDrawObject, List<IDrawObject> drawObjects, List<IDrawObject> drawingObjects)
        {
            List<IDrawObject> list = drawObjects.CloneWithSameId();
            List<IDrawObject> otherDrawObjects = drawingObjects.CloneWithSameId();
            foreach (IDrawObject item in list)
            {
                foreach (IDrawObject drawObject in otherDrawObjects)
                {
                    if (drawObject.Id == firstDrawObject.Id || drawObject.Id == secondDrawObject.Id)
                    {
                        continue;
                    }
                    CollisionStatus? collisionStatus = IntersectionHelper.CheckIntersection(item, drawObject);
                    if (collisionStatus?.Intersection is CollisionStatus.IntersectionStatus.Intersection or CollisionStatus.IntersectionStatus.IsInside)
                    {
                        return !ShapeHelper.IsObjectsConnected(item, drawObject);
                    }
                }
            }
            return false;
        }

        private static bool IsSharpCorner(LineTool firstLine, LineTool secondLine)
        {
            LineTool line = (LineTool)firstLine.Clone();
            LineTool otherSecondLine = (LineTool)secondLine.Clone();
            double angleBetweenLines = LineHelper.GetAngleBetweenLines(line, otherSecondLine);
            return angleBetweenLines <= 160.0;
        }

        private static bool IsSharpCorner(LineTool line, CurveTool curve)
        {
            LineTool lineSegmentFragmentFromCurve = ShapeHelper.GetLineSegmentFragmentFromCurve(curve, atStart: true);
            return IsSharpCorner(line, lineSegmentFragmentFromCurve);
        }

        private static bool IsSharpCorner(CurveTool curve, LineTool line)
        {
            LineTool lineSegmentFragmentFromCurve = ShapeHelper.GetLineSegmentFragmentFromCurve(curve, atStart: false);
            return IsSharpCorner(lineSegmentFragmentFromCurve, line);
        }

        private static bool IsSharpCorner(CurveTool firstCurve, CurveTool secondCurve)
        {
            LineTool lineSegmentFragmentFromCurve = ShapeHelper.GetLineSegmentFragmentFromCurve(firstCurve, atStart: false);
            LineTool otherLineSegmentFragmentFromCurve = ShapeHelper.GetLineSegmentFragmentFromCurve(secondCurve, atStart: true);
            return IsSharpCorner(lineSegmentFragmentFromCurve, otherLineSegmentFragmentFromCurve);
        }

        private static bool IsCuttingShape(IDrawObject drawObject)
        {
            return drawObject.OperationMode.Mode is CommonEnums.EOperationMode.Cutting or CommonEnums.EOperationMode.CommonCutConsider;
        }

        public static List<List<IDrawObject>> GetLoops(CloseShapeTool closeShape)
        {
            return GetLoops(closeShape.CloseShapeParam.DrawingObjects);
        }

        public static List<List<IDrawObject>> GetLoops(IReadOnlyList<IDrawObject> drawObjects)
        {
            List<List<IDrawObject>> list = [];
            List<IDrawObject> otherDrawObjects = [];
            ArgumentNullException.ThrowIfNull(drawObjects);
            foreach (IDrawObject item in drawObjects)
            {
                if (item.OperationMode.Mode == CommonEnums.EOperationMode.Loop)
                {
                    otherDrawObjects.Add(item);
                }
                else if (otherDrawObjects.Count > 0)
                {
                    list.Add([.. otherDrawObjects]);
                    otherDrawObjects.Clear();
                }
            }
            if (otherDrawObjects.Count > 0)
            {
                list.Add([.. otherDrawObjects]);
                otherDrawObjects.Clear();
            }
            return list;
        }

        public static List<IDrawObject> GetLoop(IReadOnlyList<IDrawObject> drawObjects, string? loopId)
        {
            return [.. drawObjects.Where(drawObject => drawObject.OperationMode.Mode == CommonEnums.EOperationMode.Loop && drawObject.LoopId == loopId)];
        }

        public static List<List<IDrawObject>>? GetConnectedLoops(IReadOnlyList<List<IDrawObject>>? drawObjects, IDrawObject drawObject)
        {
            if (drawObjects == null)
            {
                return null;
            }
            List<List<IDrawObject>> list = [];
            foreach (List<IDrawObject> item in drawObjects)
            {
                IDrawObject secondDrawObject = item.First();
                bool flag;
                if (!(flag = ShapeHelper.IsObjectsConnected(drawObject, secondDrawObject, CommonConstants.MeetTolerance)))
                {
                    IDrawObject otherSecondDrawObject = item.Last();
                    flag = ShapeHelper.IsObjectsConnected(drawObject, otherSecondDrawObject, CommonConstants.MeetTolerance);
                }
                if (flag)
                {
                    list.Add(item);
                }
            }
            return list;
        }

        public static List<IDrawObject>? GetClickedLoop(CamCanvas? camCanvas, IReadOnlyList<List<IDrawObject>> drawObjects, UnitPoint unitPoint)
        {
            if (camCanvas == null)
            {
                return null;
            }
            if (drawObjects != null && drawObjects.Count != 0)
            {
                double num = camCanvas.CoOrdinateSys.GetHitWidth() / 2.0;
                foreach (List<IDrawObject> item in drawObjects)
                {
                    List<IDrawObject> list = [.. item];
                    if (!camCanvas.ConfigurationSettings.CuttingOffset.EqualsInPrecision4(0.0) && list.Count == 5)
                    {
                        _ = list.Remove(list.First());
                        _ = list.Remove(list.Last());
                    }
                    CloseShapeTool? closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(list);
                    if (closeShapeTool != null && closeShapeTool.IsPointOnOrInside(unitPoint, isAllPoints: false, num))
                    {
                        return item;
                    }
                }
                return null;
            }
            return null;
        }

        private static List<LoopShapeGroup> CreateLoopShapeGroups(IReadOnlyList<CAMShapeTool>? camShapes)
        {
            List<LoopShapeGroup> list = [];
            if (camShapes == null)
            {
                return list;
            }
            for (int i = 0; i < camShapes.Count; i++)
            {
                list.Add(CreateLoopShapeGroup(camShapes[i]));
            }
            return list;
        }

        private static LoopShapeGroup CreateLoopShapeGroup(CAMShapeTool camShape)
        {
            LoopShapeGroup @class = new();
            List<LoopShapeState> list = GetLoopShapeStates(camShape.CAMShapeParam.RequireClosedShapeOuterLayer());
            if (list != null && list.Count > 0)
            {
                @class.LoopShapeStates.AddRange(list);
            }
            List<CloseShapeTool> closedShapeInnerObjects = camShape.CAMShapeParam.ClosedShapeInnerObjects;
            for (int i = 0; i < closedShapeInnerObjects.Count; i++)
            {
                List<LoopShapeState> loopShapeStates = GetLoopShapeStates(closedShapeInnerObjects[i]);
                if (loopShapeStates != null && loopShapeStates.Count > 0)
                {
                    @class.LoopShapeStates2.AddRange(loopShapeStates);
                }
            }
            return @class;
        }

        private static List<LoopShapeState> GetLoopShapeStates(CloseShapeTool closeShape)
        {
            List<LoopShapeState> list = [];
            if (BevelShapeHelper.HasBevelCloseShape(closeShape, BevelCuttingType.Bottom))
            {
                if (BevelShapeHelper.IsBevelAppliedOnEdges(closeShape))
                {
                    list.Add(new LoopShapeState
                    {
                        CloseShape = closeShape.BottomBevelCloseShape,
                        IsOuter = true
                    });
                    list.Add(new LoopShapeState
                    {
                        CloseShape = closeShape,
                        IsOuter = false
                    });
                }
                else
                {
                    list.Add(new LoopShapeState
                    {
                        CloseShape = closeShape.BottomBevelCloseShape,
                        IsOuter = false
                    });
                }
            }
            else
            {
                list.Add(new LoopShapeState
                {
                    CloseShape = closeShape,
                    IsOuter = false
                });
            }
            return list;
        }

        public static bool IsToolPathExist(CamCanvas? camCanvas)
        {
            if (camCanvas == null)
            {
                return false;
            }
            List<CAMShapeTool> camShapes = [.. camCanvas.DataModel.SelectedObjects.Where(drawObject => drawObject.ObjectType != CommonEnums.EShape.Dimension).OfType<CAMShapeTool>()];
            return IsToolPathExist(camShapes, camCanvas.ToolPath);
        }

        public static bool IsToolPathExist(IReadOnlyList<CAMShapeTool>? camShapes, ToolPath toolPath)
        {
            if (camShapes == null)
            {
                return false;
            }
            foreach (CAMShapeTool item in camShapes)
            {
                CloseShapeTool closedShapeOuterLayer = item.CAMShapeParam.RequireClosedShapeOuterLayer();
                if (LeadHelper.HasVaryingBevelSideHeight(closedShapeOuterLayer))
                {
                    ArgumentNullException.ThrowIfNull(toolPath);
                    if (toolPath.FindLeadPointIndexByCloseShapeID(closedShapeOuterLayer.Id, BevelCuttingType.Side) != -1)
                    {
                        return true;
                    }
                    continue;
                }
                ArgumentNullException.ThrowIfNull(toolPath);
                int num = toolPath.FindLeadPointIndexByCloseShapeID(closedShapeOuterLayer.Id, BevelCuttingType.Side);
                if (num == -1)
                {
                    if (!BevelShapeHelper.HasBevelCloseShape(closedShapeOuterLayer, BevelCuttingType.Top) || toolPath.FindLeadPointIndexByCloseShapeID((closedShapeOuterLayer.TopBevelCloseShape ?? throw new UnreachableException("TopBevelCloseShape has no value.")).Id, BevelCuttingType.Top) == -1)
                    {
                        if (BevelShapeHelper.HasBevelCloseShape(closedShapeOuterLayer, BevelCuttingType.Bottom) && toolPath.FindLeadPointIndexByCloseShapeID((closedShapeOuterLayer.BottomBevelCloseShape ?? throw new UnreachableException("BottomBevelCloseShape has no value.")).Id, BevelCuttingType.Bottom) != -1)
                        {
                            return true;
                        }
                        continue;
                    }
                    return true;
                }
                return true;
            }
            return false;
        }

        public static bool HasLoops(CloseShapeTool closeShape)
        {
            ArgumentNullException.ThrowIfNull(closeShape);
            return HasLoops(closeShape.CloseShapeParam.DrawingObjects);
        }

        public static bool HasLoops(IReadOnlyList<IDrawObject> drawObjects)
        {
            return drawObjects.OfType<LineTool>().Any(line => line.OperationMode.Mode == CommonEnums.EOperationMode.Loop);
        }

        public static bool CanDeleteLoopsFromCloseShape(CloseShapeTool? closeShape)
        {
            return closeShape != null && closeShape.IsOuterShape && HasLoops(closeShape);
        }

        public static bool CanDeleteLoopsFromLeadPoint(SelectedLeadPoint? selectedLeadPoint)
        {
            if (selectedLeadPoint?.OriginalLeadPoint.OriginalDrawObject is not CloseShapeTool { IsOuterShape: true })
            {
                return false;
            }

            LeadPoint? lead = LeadHelper.IsChildLeadContainer(selectedLeadPoint.LeadPoint)
                ? selectedLeadPoint.ChildLeadPoint
                : selectedLeadPoint.LeadPoint;
            return lead != null && HasLoops(lead.DrawObjects);
        }

        public static bool CanGenerateLoopsOnBevel(CloseShapeTool closeShape, BevelCuttingType bevelCuttingType)
        {
            if (!BevelShapeHelper.HasBevelCloseShape(closeShape, bevelCuttingType))
            {
                return false;
            }
            bool flag;
            if (!(flag = BevelShapeHelper.IsBevelAppliedOnEdges(closeShape)))
            {
                flag = BevelShapeHelper.IsBevelExistOnEdgesOnly(closeShape, bevelCuttingType);
            }
            return !flag || BevelShapeHelper.CanBevelEdgesMakeCloseShapeBasedOnObjectsConnection(closeShape, bevelCuttingType);
        }

        public static bool CanModifyLoopsOfLeadPoint(SelectedLeadPoint? selectedLeadPoint)
        {
            return CanDeleteLoopsFromLeadPoint(selectedLeadPoint);
        }

        private static bool CanInsertLoopBetween(IDrawObject firstDrawObject, IDrawObject secondDrawObject)
        {
            return firstDrawObject != null && secondDrawObject != null && (!firstDrawObject.ShapeParam.IsReplacementObject || secondDrawObject.ShapeParam.IsReplacementObject) && (firstDrawObject.ShapeParam.IsReplacementObject || !secondDrawObject.ShapeParam.IsReplacementObject) && firstDrawObject != secondDrawObject;
        }

        internal static void UpdateSelectedLeadDrawing(SelectedLeadPoint? selectedLeadPoint, CloseShapeTool? closeShape)
        {
            if (selectedLeadPoint == null || closeShape == null)
            {
                return;
            }

            LeadPoint parent = selectedLeadPoint.LeadPoint;
            List<IDrawObject> edges = closeShape.CloseShapeParam.DrawingObjects;
            if (!LeadHelper.IsChildLeadContainer(parent))
            {
                ReplaceLeadDrawing(parent, edges);
                return;
            }

            LeadPoint? child = selectedLeadPoint.ChildLeadPoint;
            if (child == null)
            {
                return;
            }
            if (child.Type != BevelCuttingType.Side)
            {
                if (parent is BevelCloseShapeLeadPoint bevel && child is BevelLeadPoint bevelChild && edges.Count == 0)
                {
                    _ = bevel.BevelLeadPoints.Remove(bevelChild);
                    return;
                }
                if (edges.Count == 0 || parent.OriginalDrawObject is not CloseShapeTool original)
                {
                    return;
                }
                bool hasPartialBevel = BevelShapeHelper.IsBevelAppliedOnEdges(original)
                    || BevelShapeHelper.IsBevelExistOnEdgesOnly(original, child.Type);
                bool usesCAxis = false;
                edges = CAxisHelper.CalculateCAxis(edges, child.Type, original.IsOuterShape, parent.CuttingDirection,
                    ref usesCAxis, hasPartialBevel);
            }
            ReplaceLeadDrawing(child, edges);
        }

        internal static void UpdateLeadDrawing(LeadPoint? leadPoint, CloseShapeTool closeShape, BevelCuttingType bevelCuttingType, bool includeBevel = true)
        {
            if (leadPoint == null)
            {
                return;
            }

            List<IDrawObject> edges = closeShape.CloseShapeParam.DrawingObjects;
            if (bevelCuttingType != BevelCuttingType.Side && includeBevel && edges.Count != 0)
            {
                if (leadPoint.OriginalDrawObject is not CloseShapeTool original)
                {
                    return;
                }
                bool usesCAxis = false;
                edges = CAxisHelper.CalculateCAxis(edges, bevelCuttingType, original.IsOuterShape,
                    leadPoint.CuttingDirection, ref usesCAxis);
            }
            ReplaceLeadDrawing(leadPoint, edges);
        }

        private static void ReplaceLeadDrawing(LeadPoint lead, List<IDrawObject> edges)
        {
            List<IDrawObject> drawing = lead.DrawObjects;
            if (!ReferenceEquals(drawing, edges))
            {
                drawing.Clear();
                drawing.AddRange(edges);
            }
        }

        internal static bool AreSelectedLeadLoopsAtLeadPoint(SelectedLeadPoint selectedLeadPoint, CloseShapeTool closeShape)
        {
            return selectedLeadPoint != null && closeShape != null && (selectedLeadPoint.LeadPoint is not BevelCloseShapeLeadPoint and not LastCutCloseShapeLeadPoint and not CutEdgeNotCutEdgeCloseShapeLeadPoint and not MicroJointCloseShapeLeadPoint ? AreAllLoopsAtLeadPoint(selectedLeadPoint.LeadPoint, closeShape)
                    : AreAllLoopsAtLeadPoint(selectedLeadPoint.ChildLeadPoint, closeShape));
        }

        internal static bool AreAllLoopsAtLeadPoint(LeadPoint? leadPoint, CloseShapeTool closeShape)
        {
            if (leadPoint != null && closeShape != null)
            {
                List<LoopDetails> loopDetails = LeadHelper.GetLoopDetails(closeShape);
                if (loopDetails != null && loopDetails.Count != 0)
                {
                    foreach (LoopDetails item in loopDetails)
                    {
                        if (!IsLoopAtLeadPoint(item, leadPoint))
                        {
                            return false;
                        }
                    }
                    return true;
                }
                return false;
            }
            return false;
        }

        internal static bool IsLoopAtLeadPoint(LoopDetails loopDetails, LeadPoint leadPoint)
        {
            if (loopDetails != null && leadPoint != null)
            {
                if (leadPoint.IsLiloPointOnShapeDifferent)
                {
                    if (loopDetails.MeetPoint.EqualsInPrecision4(leadPoint.LiPointOnShape))
                    {
                        return false;
                    }
                    if (loopDetails.MeetPoint.EqualsInPrecision4(leadPoint.LoPointOnShape))
                    {
                        return false;
                    }
                }
                else if (loopDetails.MeetPoint.EqualsInPrecision4(leadPoint.LiloPointOnShape))
                {
                    return false;
                }
                return true;
            }
            return false;
        }

        internal static void RebuildChildLeadLoops(LeadPoint? leadPoint)
        {
            if (leadPoint == null)
            {
                return;
            }
            if (leadPoint is MicroJointCloseShapeLeadPoint microJointCloseShapeLeadPoint)
            {
                if (microJointCloseShapeLeadPoint.MicroJointLeadPoints != null && microJointCloseShapeLeadPoint.MicroJointLeadPoints.Count != 0)
                {
                    CloseShapeTool? closeShapeFromLeadPoints = MicroJointHelper.CreateCloseShapeFromLeadPoints(microJointCloseShapeLeadPoint, keepMicroJoints: true);
                    ApplyLoopsToChildLeads(closeShapeFromLeadPoints, [.. microJointCloseShapeLeadPoint.MicroJointLeadPoints.Cast<LeadPoint>()]);
                }
            }
            else if (leadPoint is CutEdgeNotCutEdgeCloseShapeLeadPoint cutEdgeNotCutEdgeCloseShapeLeadPoint)
            {
                if (cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints != null && cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints.Count != 0)
                {
                    CloseShapeTool? closeShape = CutEdgeNotCutEdgeHelper.ToCloseShape(cutEdgeNotCutEdgeCloseShapeLeadPoint);
                    ApplyLoopsToChildLeads(closeShape, [.. cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints.Cast<LeadPoint>()]);
                }
            }
        }

        private static void ApplyLoopsToChildLeads(CloseShapeTool? closeShape, List<LeadPoint> leadPoints)
        {
            if (closeShape == null || !HasLoops(closeShape))
            {
                return;
            }
            if (DeleteLoopsAutomatic(closeShape) && BevelShapeHelper.HasBevelParameters(closeShape))
            {
                GeneratedCurveAddRemoveHelper.RemoveReplaceGeneratedCurves(closeShape);
            }
            foreach (LeadPoint otherLeadPoint in leadPoints)
            {
                if (!HasLoops(otherLeadPoint.DrawObjects) || otherLeadPoint.Clone() is not LeadPoint leadPoint)
                {
                    continue;
                }
                List<List<IDrawObject>> loops = GetLoops(leadPoint.DrawObjects);
                if (loops == null || loops.Count == 0)
                {
                    continue;
                }
                bool flag = false;
                foreach (List<IDrawObject> drawObjects in loops)
                {
                    List<IDrawObject> otherDrawObjects = drawObjects.CloneWithSameId();
                    CloseShapeTool? closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(otherDrawObjects);
                    if (closeShapeTool is null)
                    {
                        continue;
                    }
                    if (drawObjects.Count > 3)
                    {
                        IDrawObject item = closeShapeTool.CloseShapeParam.DrawingObjects.First();
                        IDrawObject drawObject = closeShapeTool.CloseShapeParam.DrawingObjects.Last();
                        _ = closeShapeTool.CloseShapeParam.DrawingObjects.Remove(item);
                        _ = closeShapeTool.CloseShapeParam.DrawingObjects.Remove(drawObject);
                    }
                    List<CloseShapeTool> list = [closeShape];
                    if (!IsInsideOrIntersecting(list, closeShapeTool) || closeShape.Clone() is not CloseShapeTool otherCloseShape)
                    {
                        continue;
                    }
                    otherCloseShape.CloseShapeParam.DrawingObjects.Clear();
                    otherCloseShape.CloseShapeParam.DrawingObjects.AddRange(leadPoint.DrawObjects);
                    if (DeleteLoopsManually(leadPoint.Type, otherCloseShape, drawObjects))
                    {
                        if (BevelShapeHelper.HasBevelParameters(otherCloseShape))
                        {
                            GeneratedCurveAddRemoveHelper.RemoveReplaceGeneratedCurves(otherCloseShape);
                        }
                        UpdateLeadDrawing(leadPoint, otherCloseShape, leadPoint.Type);
                        flag = true;
                    }
                }
                if (flag)
                {
                    otherLeadPoint.DrawObjects.Clear();
                    otherLeadPoint.DrawObjects.AddRange(leadPoint.DrawObjects);
                }
            }
        }

        public static void RemoveIntersectingLoops(CamCanvas camCanvas, List<CAMShapeTool> camShapeTools)
        {
            ArgumentNullException.ThrowIfNull(camCanvas);
            if (camCanvas.ToolPath.Count <= 1)
            {
                return;
            }
            IEnumerable<CAMShapeTool> camShapes = camCanvas.GetCamShapes();
            if (camShapes.Count() == 1)
            {
                return;
            }
            ArgumentNullException.ThrowIfNull(camShapeTools);
            using List<CAMShapeTool>.Enumerator enumerator = camShapeTools.GetEnumerator();
            while (enumerator.MoveNext())
            {
                Func<CAMShapeTool, bool>? func = null;
                CAMShapeTool camShape = enumerator.Current;
                func = cAMShapeTool => cAMShapeTool.UniqueID != camShape.UniqueID;
                List<CAMShapeTool> list = [.. camShapes.Where(func)];
                if (list.Count == 0)
                {
                    continue;
                }
                List<LeadPoint>? shapeLeadPoints = GetShapeLeadPoints(camShape.CAMShapeParam.ClosedShapeOuterLayer);
                if (shapeLeadPoints == null)
                {
                    continue;
                }
                foreach (CAMShapeTool item in list)
                {
                    if (camShape.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId && item.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId && camShape.CommoncutGroupId == item.CommoncutGroupId)
                    {
                        continue;
                    }
                    List<LeadPoint>? leadPoints = GetShapeLeadPoints(item.CAMShapeParam.ClosedShapeOuterLayer);
                    if (leadPoints == null)
                    {
                        List<CAMShapeTool> otherCamShapes = [item];
                        List<LoopShapeGroup> loopShapeGroups = CreateLoopShapeGroups(otherCamShapes);
                        if (loopShapeGroups.Count != 0)
                        {
                            RemoveCollidingLoops(shapeLeadPoints, loopShapeGroups);
                        }
                    }
                    else
                    {
                        CopyLoopsBetweenLeadGroups(shapeLeadPoints, leadPoints);
                    }
                }
            }
        }

        private static void CopyLoopsBetweenLeadGroups(List<LeadPoint> firstLeadPoints, List<LeadPoint> secondLeadPoints)
        {
            foreach (LeadPoint item in firstLeadPoints)
            {
                List<LeadPoint>? list = GetChildLeadPoints(item);
                if (list == null)
                {
                    continue;
                }
                foreach (LeadPoint firstLeadPoint in list)
                {
                    foreach (LeadPoint leadPoint in secondLeadPoints)
                    {
                        List<LeadPoint>? childLeadPoints = GetChildLeadPoints(leadPoint);
                        if (childLeadPoints == null)
                        {
                            continue;
                        }
                        foreach (LeadPoint secondLeadPoint in childLeadPoints)
                        {
                            CopyLoopsBetweenLeads(firstLeadPoint, secondLeadPoint);
                        }
                    }
                }
            }
        }

        private static void CopyLoopsBetweenLeads(LeadPoint firstLeadPoint, LeadPoint secondLeadPoint)
        {
            if (firstLeadPoint == null || secondLeadPoint == null)
            {
                return;
            }
            CloseShapeTool? closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(firstLeadPoint.DrawObjects.CloneWithSameId());
            if (closeShapeTool == null)
            {
                return;
            }
            CloseShapeTool? closeShapeFromShapes = CloseShapeTool.CreateCloseShapeFromShapes(secondLeadPoint.DrawObjects.CloneWithSameId());
            if (closeShapeFromShapes == null || !HasLoops(closeShapeTool))
            {
                return;
            }
            List<List<IDrawObject>> loops = GetLoops(closeShapeTool);
            foreach (List<IDrawObject> drawObjects in loops)
            {
                if (drawObjects.Count < 3)
                {
                    continue;
                }
                CloseShapeTool closeShape = CloseShapeTool.CreateCloseShapeFromShapes(drawObjects.CloneWithSameId())
                    ?? throw new InvalidOperationException("A non-empty loop must produce a close shape.");
                if (drawObjects.Count > 3)
                {
                    IDrawObject item = closeShape.CloseShapeParam.DrawingObjects.First();
                    IDrawObject drawObject = closeShape.CloseShapeParam.DrawingObjects.Last();
                    _ = closeShape.CloseShapeParam.DrawingObjects.Remove(item);
                    _ = closeShape.CloseShapeParam.DrawingObjects.Remove(drawObject);
                }
                List<CloseShapeTool> list = [closeShapeFromShapes];
                if (IsInsideOrIntersecting(list, closeShape) && DeleteLoopsManually(firstLeadPoint.Type, closeShapeTool, drawObjects))
                {
                    if (BevelShapeHelper.HasBevelParameters(closeShapeTool))
                    {
                        GeneratedCurveAddRemoveHelper.RemoveReplaceGeneratedCurves(closeShapeTool);
                    }
                    UpdateLeadDrawing(firstLeadPoint, closeShapeTool, firstLeadPoint.Type);
                }
            }
        }

        private static void RemoveCollidingLoops(List<LeadPoint> leadPoints, List<LoopShapeGroup> loopShapeGroups)
        {
            foreach (LeadPoint item in leadPoints)
            {
                List<LeadPoint>? list = GetChildLeadPoints(item);
                if (list == null)
                {
                    continue;
                }
                foreach (LeadPoint leadPoint in list)
                {
                    RemoveCollidingLoopsFromLead(leadPoint, loopShapeGroups);
                }
            }
        }

        private static void RemoveCollidingLoopsFromLead(LeadPoint leadPoint, List<LoopShapeGroup> loopShapeGroups)
        {
            if (leadPoint == null || loopShapeGroups == null)
            {
                return;
            }
            CloseShapeTool? closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(leadPoint.DrawObjects.CloneWithSameId());
            if (closeShapeTool == null || !HasLoops(closeShapeTool))
            {
                return;
            }
            List<List<IDrawObject>> loops = GetLoops(closeShapeTool);
            foreach (List<IDrawObject> drawObjects in loops)
            {
                if (drawObjects.Count < 3)
                {
                    continue;
                }
                CloseShapeTool closeShape = CloseShapeTool.CreateCloseShapeFromShapes(drawObjects.CloneWithSameId())
                    ?? throw new InvalidOperationException("A non-empty loop must produce a close shape.");
                if (drawObjects.Count > 3)
                {
                    IDrawObject item = closeShape.CloseShapeParam.DrawingObjects.First();
                    IDrawObject drawObject = closeShape.CloseShapeParam.DrawingObjects.Last();
                    _ = closeShape.CloseShapeParam.DrawingObjects.Remove(item);
                    _ = closeShape.CloseShapeParam.DrawingObjects.Remove(drawObject);
                }
                if (IsCollidingWithLoopShapes(loopShapeGroups, closeShape) && DeleteLoopsManually(leadPoint.Type, closeShapeTool, drawObjects))
                {
                    if (BevelShapeHelper.HasBevelParameters(closeShapeTool))
                    {
                        GeneratedCurveAddRemoveHelper.RemoveReplaceGeneratedCurves(closeShapeTool);
                    }
                    UpdateLeadDrawing(leadPoint, closeShapeTool, leadPoint.Type);
                }
            }
        }

        private static List<LeadPoint>? GetShapeLeadPoints(CloseShapeTool? closeShape)
        {
            if (closeShape == null)
            {
                return null;
            }
            LeadPoint? leadPoint = null;
            if (closeShape.BottomBevelCloseShape != null)
            {
                leadPoint = closeShape.BottomBevelCloseShape.LeadPoint;
            }
            LeadPoint? otherLeadPoint = closeShape.LeadPoint;
            if (otherLeadPoint == null && leadPoint == null)
            {
                return null;
            }
            List<LeadPoint> list = [];
            if (leadPoint != null)
            {
                list.Add(leadPoint);
            }
            if (otherLeadPoint != null)
            {
                list.Add(otherLeadPoint);
            }
            return list;
        }

        private static List<LeadPoint>? GetChildLeadPoints(LeadPoint? leadPoint)
        {
            if (leadPoint == null)
            {
                return null;
            }
            List<LeadPoint> list = [];
            if (leadPoint is MicroJointCloseShapeLeadPoint microJointCloseShapeLeadPoint)
            {
                list.AddRange(microJointCloseShapeLeadPoint.MicroJointLeadPoints);
            }
            else if (leadPoint is AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint)
            {
                list.AddRange(autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints);
            }
            else if (leadPoint is BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint)
            {
                list.AddRange(bevelCloseShapeLeadPoint.BevelLeadPoints);
            }
            else if (leadPoint is LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint)
            {
                list.AddRange(lastCutCloseShapeLeadPoint.LastCutEdgeLeadPoints);
            }
            else if (leadPoint is CutEdgeNotCutEdgeCloseShapeLeadPoint cutEdgeNotCutEdgeCloseShapeLeadPoint)
            {
                list.AddRange(cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints);
            }
            else
            {
                list.Add(leadPoint);
            }
            return list;
        }

        public static bool ModifyLoopSize(List<IDrawObject>? drawObjects, UnitPoint unitPoint)
        {
            if (drawObjects == null)
            {
                return false;
            }
            IDrawObject? middleLoopObject = GetMiddleLoopObject(drawObjects);
            return middleLoopObject != null && IsPointOnOuterSideOfCorner(drawObjects, middleLoopObject, unitPoint);
        }

        private static bool IsPointOnOuterSideOfCorner(List<IDrawObject> drawObjects, IDrawObject drawObject, UnitPoint otherSecondUnitPoint)
        {
            if (drawObject is not (LineTool or CurveTool or ArcTool)
                || ShapeHelper.GetPreviousNonLoopShape(drawObject, drawObjects, skipLoops: false) is not LineTool lineTool
                || ShapeHelper.GetNextNonLoopShape(drawObject, drawObjects, skipLoops: false) is not LineTool secondLine)
            {
                return false;
            }
            LineTool? middleLine = drawObject as LineTool;
            double num = LineHelper.GetAngleBetweenLines(lineTool, secondLine) / 2.0;
            double limitAngle = lineTool.LineParam.Angle + num;
            double lineAngle = LineHelper.LineAngle(lineTool.LineParam.StartPoint, otherSecondUnitPoint);
            if (!LineHelper.IsAngleInBetween(lineAngle, limitAngle - 90.0, limitAngle + 90.0))
            {
                return false;
            }
            UnitPoint p = HitUtil.LineEndpointFloating(lineTool.LineParam.StartPoint, ConversionHelper.DegressToRadians(limitAngle), CommonConstants.MMScan, roundToWhole: false);
            LineTool line = LineTool.GetLine(new LineParameter(lineTool.LineParam.StartPoint, p));
            bool isBelowLimit;
            double sideAngle = (isBelowLimit = lineAngle < limitAngle) ? (line.LineParam.Angle + 180.0 + 90.0) : (line.LineParam.Angle + 180.0 - 90.0);
            UnitPoint p2 = HitUtil.LineEndpointFloating(otherSecondUnitPoint, ConversionHelper.DegressToRadians(sideAngle), CommonConstants.MMScan, roundToWhole: false);
            LineTool thirdLine = LineTool.GetLine(new LineParameter(otherSecondUnitPoint, p2));
            UnitPoint unitPoint = LineHelper.LinesIntersectPoint(line.LineParam.StartPoint, line.LineParam.EndPoint, thirdLine.LineParam.StartPoint, thirdLine.LineParam.EndPoint, isFirstSegmentOnly: true, isSecondSegmentOnly: true);
            if (unitPoint == UnitPoint.Empty)
            {
                return false;
            }
            double offsetAngle = 90.0;
            if (middleLine == null)
            {
                offsetAngle = 180.0 - Math.Abs(90.0 + num);
            }
            double rayAngle = isBelowLimit ? (line.LineParam.Angle + 180.0 + offsetAngle) : (line.LineParam.Angle + 180.0 - offsetAngle);
            UnitPoint p3 = HitUtil.LineEndpointFloating(unitPoint, ConversionHelper.DegressToRadians(rayAngle), CommonConstants.MMScan, roundToWhole: false);
            LineTool fourthLine = LineTool.GetLine(new LineParameter(unitPoint, p3));
            LineTool otherLine = isBelowLimit ? lineTool : secondLine;
            UnitPoint secondUnitPoint = LineHelper.LinesIntersectPoint(otherLine.LineParam.StartPoint, otherLine.LineParam.EndPoint, fourthLine.LineParam.StartPoint, fourthLine.LineParam.EndPoint, isFirstSegmentOnly: true, isSecondSegmentOnly: true);
            if (secondUnitPoint == UnitPoint.Empty)
            {
                return false;
            }
            double radius = PointHelper.Distance(unitPoint, secondUnitPoint);
            if (middleLine != null)
            {
                double cornerDistance = radius / Math.Sin(ConversionHelper.DegressToRadians(num));
                if (cornerDistance < mmScan)
                {
                    return false;
                }
            }
            else if (radius < otherMmScan)
            {
                return false;
            }
            if (middleLine != null)
            {
                UnitPoint otherUnitPoint = HitUtil.LineEndpointFloating(unitPoint, ConversionHelper.DegressToRadians(rayAngle + 180.0), radius, roundToWhole: false);
                if (isBelowLimit)
                {
                    middleLine.LineParam.StartPoint = secondUnitPoint;
                    middleLine.LineParam.EndPoint = otherUnitPoint;
                }
                else
                {
                    middleLine.LineParam.StartPoint = otherUnitPoint;
                    middleLine.LineParam.EndPoint = secondUnitPoint;
                }
                lineTool.LineParam.EndPoint = middleLine.LineParam.StartPoint;
                secondLine.LineParam.StartPoint = middleLine.LineParam.EndPoint;
            }
            else if (drawObject is CurveTool curveTool)
            {
                curveTool.CurveParam.CenterPoint = unitPoint;
                curveTool.CurveParam.Radius = radius;
                lineTool.LineParam.EndPoint = curveTool.CurveParam.StartPoint;
                secondLine.LineParam.StartPoint = curveTool.CurveParam.EndPoint;
            }
            else if (drawObject is ArcTool arcTool)
            {
                double startAngle = arcTool.ArcParam.StartAngle;
                double endAngle = arcTool.ArcParam.EndAngle;
                CommonEnums.EArc3PDirection direction = arcTool.ArcParam.Direction;
                arcTool.ArcParam.CenterPoint = unitPoint;
                arcTool.ArcParam.Radius = radius;
                arcTool.ArcParam.StartAngle = startAngle;
                arcTool.ArcParam.EndAngle = endAngle;
                arcTool.ArcParam.Direction = direction;
                lineTool.LineParam.EndPoint = arcTool.ArcParam.StartPoint;
                secondLine.LineParam.StartPoint = arcTool.ArcParam.EndPoint;
            }
            return true;
        }

        public static void ModifyLoopBasedOnAnotherLoop(List<IDrawObject> firstDrawObjects, List<IDrawObject> secondDrawObjects)
        {
            if (firstDrawObjects == null || secondDrawObjects == null)
            {
                return;
            }
            IDrawObject? middleLoopObject = GetMiddleLoopObject(firstDrawObjects);
            IDrawObject? otherMiddleLoopObject = GetMiddleLoopObject(secondDrawObjects);
            if (middleLoopObject == null || otherMiddleLoopObject == null)
            {
                return;
            }
            IDrawObject? drawObject = ShapeHelper.GetPreviousNonLoopShape(middleLoopObject, firstDrawObjects, skipLoops: false);
            IDrawObject? nextNonLoopShape = ShapeHelper.GetNextNonLoopShape(middleLoopObject, firstDrawObjects, skipLoops: false);
            if (drawObject == null || nextNonLoopShape == null)
            {
                return;
            }
            IDrawObject? previousNonLoopShape = ShapeHelper.GetPreviousNonLoopShape(otherMiddleLoopObject, secondDrawObjects, skipLoops: false);
            IDrawObject? otherNextNonLoopShape = ShapeHelper.GetNextNonLoopShape(otherMiddleLoopObject, secondDrawObjects, skipLoops: false);
            if (previousNonLoopShape != null && otherNextNonLoopShape != null)
            {
                if (middleLoopObject.ObjectType == otherMiddleLoopObject.ObjectType)
                {
                    otherMiddleLoopObject.ShapeParam = middleLoopObject.ShapeParam.CloneParameter();
                }
                else if (middleLoopObject.ObjectType == CommonEnums.EShape.Arc && otherMiddleLoopObject.ObjectType == CommonEnums.EShape.Curve)
                {
                    CurveTool curveTool = ArcHelper.ConvertArcToCurve((ArcTool)middleLoopObject);
                    otherMiddleLoopObject.ShapeParam = curveTool.ShapeParam.CloneParameter();
                }
                else if (middleLoopObject.ObjectType == CommonEnums.EShape.Curve && otherMiddleLoopObject.ObjectType == CommonEnums.EShape.Arc)
                {
                    ArcTool arcTool = ArcHelper.ConvertCurveToArc((CurveTool)middleLoopObject);
                    otherMiddleLoopObject.ShapeParam = arcTool.ShapeParam.CloneParameter();
                }
                previousNonLoopShape.ShapeParam = drawObject.ShapeParam.CloneParameter();
                otherNextNonLoopShape.ShapeParam = nextNonLoopShape.ShapeParam.CloneParameter();
            }
        }

        public static List<IDrawObject>? GetMiddleLoopObjects(IReadOnlyList<IDrawObject> drawObjects)
        {
            if (drawObjects != null && drawObjects.Count != 0)
            {
                if (!HasLoops(drawObjects))
                {
                    return null;
                }
                List<List<IDrawObject>> loops = GetLoops(drawObjects);
                if (loops == null)
                {
                    return null;
                }
                List<IDrawObject> list = [];
                {
                    foreach (List<IDrawObject> item in loops)
                    {
                        IDrawObject? middleLoopObject = GetMiddleLoopObject(item);
                        if (middleLoopObject != null)
                        {
                            list.Add(middleLoopObject);
                        }
                    }
                    return list;
                }
            }
            return null;
        }

        public static IDrawObject? GetMiddleLoopObject(IReadOnlyList<IDrawObject>? drawObjects)
        {
            return drawObjects?.Count switch
            {
                3 => drawObjects[1],
                5 => drawObjects[2],
                _ => null
            };
        }

        public static bool IsValidLoop(CamCanvas camCanvas, CAMShapeTool? camShapeTool, CloseShapeTool? closeShape, IReadOnlyList<IDrawObject> closeShapeLoop)
        {
            if (closeShapeLoop != null && camShapeTool != null)
            {
                CloseShapeTool? closeShapeFromShapes = CloseShapeTool.CreateCloseShapeFromShapes(closeShapeLoop.CloneWithSameId());
                if (closeShapeFromShapes is null)
                {
                    return false;
                }
                if (closeShapeLoop.Count > 3)
                {
                    IDrawObject item = closeShapeFromShapes.CloseShapeParam.DrawingObjects.First();
                    IDrawObject otherDrawObject = closeShapeFromShapes.CloseShapeParam.DrawingObjects.Last();
                    _ = closeShapeFromShapes.CloseShapeParam.DrawingObjects.Remove(item);
                    _ = closeShapeFromShapes.CloseShapeParam.DrawingObjects.Remove(otherDrawObject);
                }
                RectangleLight rectangleLight = CanvasCommandHelper.SetSheetRectange(camCanvas);
                List<CloseShapeTool> list = [closeShapeFromShapes];
                RectangleLight boundingRectangleLightCachedIncludingBevel = RectangleHelper.GetBoundingRectangleLightCachedIncludingBevel(list);
                if (!Utils.IsInsideSheet(boundingRectangleLightCachedIncludingBevel, rectangleLight))
                {
                    return false;
                }
                ArgumentNullException.ThrowIfNull(closeShape);
                List<IDrawObject> drawObjects = closeShape.CloseShapeParam.DrawingObjects.CloneWithSameId();
                _ = drawObjects.RemoveAll(secondDrawObject => closeShapeFromShapes.CloseShapeParam.DrawingObjects.Any(drawObject => drawObject.FamilyId == secondDrawObject.FamilyId));
                CloseShapeTool? otherCloseShapeFromShapes = CloseShapeTool.CreateCloseShapeFromShapes(drawObjects);
                if (otherCloseShapeFromShapes is null)
                {
                    return false;
                }
                List<CloseShapeTool> closeShapes = [otherCloseShapeFromShapes];
                if (IsInsideOrIntersecting(closeShapes, closeShapeFromShapes))
                {
                    return false;
                }
                _ = camCanvas.GetCamShapes();
                List<CAMShapeTool> camShapes = [.. from cAMShapeTool in camCanvas.GetCamShapes()
                                            where cAMShapeTool.UniqueID != camShapeTool.UniqueID
                                            select cAMShapeTool];
                if (camShapes != null && camShapes.Count > 0)
                {
                    foreach (CAMShapeTool camShape in camShapes)
                    {
                        List<LeadPoint>? shapeLeadPoints = GetShapeLeadPoints(camShape.CAMShapeParam.ClosedShapeOuterLayer);
                        if (shapeLeadPoints == null)
                        {
                            List<CAMShapeTool> otherCamShapes = [camShape];
                            List<LoopShapeGroup> loopShapeGroups = CreateLoopShapeGroups(otherCamShapes);
                            if (loopShapeGroups.Count != 0 && IsCollidingWithLoopShapes(loopShapeGroups, closeShapeFromShapes))
                            {
                                return false;
                            }
                            continue;
                        }
                        foreach (LeadPoint leadPoint in shapeLeadPoints)
                        {
                            List<LeadPoint>? childLeadPoints = GetChildLeadPoints(leadPoint);
                            if (childLeadPoints == null)
                            {
                                continue;
                            }
                            foreach (LeadPoint otherLeadPoint in childLeadPoints)
                            {
                                _ = otherLeadPoint;
                                CloseShapeTool? closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(leadPoint.DrawObjects.CloneWithSameId());
                                if (closeShapeTool != null)
                                {
                                    List<CloseShapeTool> otherCloseShapes = [closeShapeTool];
                                    if (IsInsideOrIntersecting(otherCloseShapes, closeShapeFromShapes))
                                    {
                                        return false;
                                    }
                                }
                            }
                        }
                    }
                }
                closeShape.SetBoundingBox();
                return true;
            }
            return false;
        }

        public static bool IsValidLoop(CamCanvas camCanvas, CAMShapeTool? camShapeTool, SelectedLeadPoint? selectedLeadPoint, IReadOnlyList<IDrawObject> drawObjects)
        {
            ArgumentNullException.ThrowIfNull(selectedLeadPoint);
            BevelCuttingType bevelCuttingType = (selectedLeadPoint.ChildLeadPoint == null) ? selectedLeadPoint.LeadPoint.Type : selectedLeadPoint.ChildLeadPoint.Type;
            if (selectedLeadPoint.LeadPoint is BevelCloseShapeLeadPoint)
            {
                BevelCloseShapeLeadPoint? bevelCloseShapeLeadPoint = selectedLeadPoint.LeadPoint as BevelCloseShapeLeadPoint;
                bool flag;
                if (!(flag = BevelShapeHelper.IsBevelAppliedOnEdges((bevelCloseShapeLeadPoint ?? throw new UnreachableException("bevelCloseShapeLeadPoint has no value.")).OriginalSideCloseShape)))
                {
                    flag = BevelShapeHelper.IsBevelExistOnEdgesOnly(bevelCloseShapeLeadPoint.OriginalSideCloseShape, bevelCuttingType);
                }
                if (flag)
                {
                    return true;
                }
            }
            CloseShapeTool? bevelContour = LeadHelper.GetBevelContour(selectedLeadPoint.LeadPoint, bevelCuttingType);
            camShapeTool ??= selectedLeadPoint.LeadPoint.CamShape;
            return IsValidLoop(camCanvas, camShapeTool, bevelContour, drawObjects);
        }

        public static LoopSetting? GetLoopSetting(IReadOnlyList<IDrawObject>? drawObjects)
        {
            return (drawObjects, GetMiddleLoopObject(drawObjects)) switch
            {
                (_, ArcTool arc) => new LoopSetting { IsArc = true, Radius = arc.ArcParam.Radius },
                (_, CurveTool curve) => new LoopSetting { IsArc = true, Radius = curve.CurveParam.Radius },
                ([LineTool first, ..], LineTool) => new LoopSetting { IsArc = false, Radius = first.LineParam.Length },
                _ => null
            };
        }

        public static UnitPoint GetConnectionPoint(IReadOnlyList<IDrawObject>? drawObjects)
        {
            return drawObjects != null && drawObjects.Count >= 3
                ? drawObjects.Count == 3
                    ? ShapeHelper.GetStartPoint(drawObjects[0])
                    : drawObjects.Count == 5 ? ShapeHelper.GetStartPoint(drawObjects[1]) : UnitPoint.Empty
                : UnitPoint.Empty;
        }

        public static void DeleteLoopCollectionFromParentLeadPoint(LeadPoint? leadPoint)
        {
            if (leadPoint == null)
            {
                return;
            }
            List<List<IDrawObject>> list = [];
            if (leadPoint is BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint)
            {
                list = bevelCloseShapeLeadPoint.LeadPointsObjectsCollection;
            }
            if (list.IsNullOrEmpty())
            {
                return;
            }
            foreach (List<IDrawObject> item in list)
            {
                if (!HasLoops(item))
                {
                    continue;
                }
                foreach (IDrawObject drawObject in from otherDrawObject in item.ToList()
                                                   where otherDrawObject.OperationMode.Mode == CommonEnums.EOperationMode.Loop
                                                   select otherDrawObject)
                {
                    _ = item.Remove(drawObject);
                }
            }
        }

    }
}
