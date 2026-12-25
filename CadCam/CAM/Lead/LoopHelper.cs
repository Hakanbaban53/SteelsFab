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
using System.Runtime.CompilerServices;
using SteelsFab.CadCam.CAM.Commands;

namespace SteelsFab.CadCam.CAM.Lead
{
    internal static class LoopHelper
    {
        private class LoopLineInfo
        {
            public bool bool_0;
            [CompilerGenerated]
            private UnitPoint unitPoint_0;

            [CompilerGenerated]
            private UnitPoint unitPoint_1;

            [field: CompilerGenerated]
            public bool Boolean_0
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            public UnitPoint UnitPoint_0
            {
                [CompilerGenerated]
                get => unitPoint_0; [CompilerGenerated]
                set => unitPoint_0 = value;
            }

            public UnitPoint UnitPoint_1
            {
                [CompilerGenerated]
                get => unitPoint_1; [CompilerGenerated]
                set => unitPoint_1 = value;
            }
        }

        private class LoopShapeState
        {
            [field: CompilerGenerated]
            public required CloseShapeTool? CloseShapeTool_0
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            public bool Boolean_0
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }
        }

        private class LoopShapeGroup
        {
            [field: CompilerGenerated]
            public List<LoopShapeState> List_0
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            public List<LoopShapeState> List_1
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            public LoopShapeGroup()
            {
                List_0 = [];
                List_1 = [];
            }
        }

        private static readonly double double_1 = CommonConstants.MMScan;

        private static readonly double double_2 = CommonConstants.MMScan;

        public static bool CreateLoopsAutomatic(CloseShapeTool? closeShapeTool0, LoopSetting? loopSetting0, IReadOnlyList<CAMShapeTool>? list0)
        {
            if (closeShapeTool0 != null && loopSetting0 != null)
            {
                bool flag = false;
                {
                    foreach (IDrawObject item in closeShapeTool0.CloseShapeParam.DrawingObjects.ToList())
                    {
                        if (!IsCuttingShape(item))
                        {
                            continue;
                        }
                        IDrawObject? drawObject = null;
                        IDrawObject? drawObject2 = null;
                        int num = closeShapeTool0.CloseShapeParam.DrawingObjects.IndexOf(item);
                        if (num == -1)
                        {
                            continue;
                        }
                        bool flag2 = false;
                        if (item.ShapeParam.IsGeneratedObject())
                        {
                            int previousIndex = ShapeHelper.GetPreviousIndex(num, closeShapeTool0.CloseShapeParam.DrawingObjects.Count);
                            if (previousIndex < 0)
                            {
                                continue;
                            }
                            int nextIndex = ShapeHelper.GetNextIndex(num, closeShapeTool0.CloseShapeParam.DrawingObjects.Count);
                            if (nextIndex < 0)
                            {
                                continue;
                            }
                            drawObject = closeShapeTool0.CloseShapeParam.DrawingObjects[previousIndex];
                            drawObject2 = closeShapeTool0.CloseShapeParam.DrawingObjects[nextIndex];
                            flag2 = true;
                        }
                        else
                        {
                            int nextIndex2 = ShapeHelper.GetNextIndex(num, closeShapeTool0.CloseShapeParam.DrawingObjects.Count);
                            if (nextIndex2 < 0)
                            {
                                continue;
                            }
                            drawObject = item;
                            drawObject2 = closeShapeTool0.CloseShapeParam.DrawingObjects[nextIndex2];
                            if (drawObject2.ShapeParam.IsGeneratedObject())
                            {
                                continue;
                            }
                            num = nextIndex2;
                        }
                        if (CanInsertLoopBetween(drawObject, drawObject2) && (ShapeHelper.IsObjectsConnected(drawObject, drawObject2) || flag2))
                        {
                            bool flag3 = TryInsertLoopAt(closeShapeTool0, drawObject, drawObject2, num, loopSetting0, list0, flag2);
                            if (!flag)
                            {
                                flag = flag3;
                            }
                        }
                    }
                    return flag;
                }
            }
            return false;
        }

        public static bool CreateLoopsAutomaticOnLeadPoint(CloseShapeTool? closeShapeTool0, LoopSetting? loopSetting0, IReadOnlyList<CAMShapeTool>? list0, bool bool0 = false)
        {
            if (closeShapeTool0 != null && loopSetting0 != null)
            {
                bool flag = false;
                {
                    foreach (IDrawObject item in closeShapeTool0.CloseShapeParam.DrawingObjects.ToList())
                    {
                        if (!IsCuttingShape(item))
                        {
                            continue;
                        }
                        IDrawObject? drawObject = null;
                        IDrawObject? drawObject2 = null;
                        int num = closeShapeTool0.CloseShapeParam.DrawingObjects.IndexOf(item);
                        if (num == -1)
                        {
                            continue;
                        }
                        bool bool_1 = false;
                        if (item.ShapeParam.IsGeneratedObject())
                        {
                            int previousIndex = ShapeHelper.GetPreviousIndex(num, closeShapeTool0.CloseShapeParam.DrawingObjects.Count);
                            if (previousIndex < 0)
                            {
                                continue;
                            }
                            int nextIndex = ShapeHelper.GetNextIndex(num, closeShapeTool0.CloseShapeParam.DrawingObjects.Count);
                            if (nextIndex < 0)
                            {
                                continue;
                            }
                            drawObject = closeShapeTool0.CloseShapeParam.DrawingObjects[previousIndex];
                            drawObject2 = closeShapeTool0.CloseShapeParam.DrawingObjects[nextIndex];
                            bool_1 = true;
                        }
                        else
                        {
                            int nextIndex2 = ShapeHelper.GetNextIndex(num, closeShapeTool0.CloseShapeParam.DrawingObjects.Count);
                            if (nextIndex2 < 0)
                            {
                                continue;
                            }
                            drawObject = item;
                            drawObject2 = closeShapeTool0.CloseShapeParam.DrawingObjects[nextIndex2];
                            if (drawObject2.ShapeParam.IsGeneratedObject())
                            {
                                continue;
                            }
                            num = nextIndex2;
                            if (bool0)
                            {
                                int num2 = closeShapeTool0.CloseShapeParam.DrawingObjects.IndexOf(drawObject);
                                if (closeShapeTool0.CloseShapeParam.DrawingObjects.IndexOf(drawObject2) == 0 && num2 == closeShapeTool0.CloseShapeParam.DrawingObjects.Count - 1)
                                {
                                    continue;
                                }
                            }
                        }
                        if (CanInsertLoopBetween(drawObject, drawObject2))
                        {
                            bool flag2 = TryInsertLoopAt(closeShapeTool0, drawObject, drawObject2, num, loopSetting0, list0, bool_1);
                            if (!flag)
                            {
                                flag = flag2;
                            }
                        }
                    }
                    return flag;
                }
            }
            return false;
        }

        public static void CreateLoopsAutomaticOnBevelOperation(CommonCanvas wpfcommonCanvas0, CAMShapeTool? camshapeTool0)
        {
            if (wpfcommonCanvas0 is not CamCanvas canvas || camshapeTool0 == null)
            {
                return;
            }
            CloseShapeTool outer = camshapeTool0.CAMShapeParam.RequireClosedShapeOuterLayer();
            if (!HasLoops(outer))
            {
                return;
            }
            CloseShapeTool before = ShapeHelper.CloneCloseShapeWithSameId(outer, bool0: true);
            CloseShapeTool? top = CanGenerateLoopsOnBevel(outer, BevelCuttingType.Top) ? outer.TopBevelCloseShape : null;
            CloseShapeTool? bottom = CanGenerateLoopsOnBevel(outer, BevelCuttingType.Bottom) ? outer.BottomBevelCloseShape : null;
            if (top == null && bottom == null)
            {
                return;
            }

            LoopSetting settings = Configuration.GetConfiguration().LoopSetting;
            CAMShapeTool[] otherParts = [.. canvas.GetCamShapes().Where(part => part.UniqueID != camshapeTool0.UniqueID)];

            ArrangeBevelContour(top);
            ArrangeBevelContour(bottom);
            bool changedTop = top != null && CreateLoopsAutomatic(top, settings, otherParts);
            bool changedBottom = bottom != null && CreateLoopsAutomatic(bottom, settings, otherParts);
            if (changedTop || changedBottom)
            {
                ShapeHelper.ConvertCurveToArc(outer.CloseShapeParam.DrawingObjects, bool0: true);
                if (changedTop && top != null)
                {
                    ShapeHelper.ConvertCurveToArc(top.CloseShapeParam.DrawingObjects, bool0: true);
                }
                if (changedBottom && bottom != null)
                {
                    ShapeHelper.ConvertCurveToArc(bottom.CloseShapeParam.DrawingObjects, bool0: true);
                }
                canvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoBevelContourOffset(camshapeTool0.UniqueID, outer.Id,
                    before.TopBevelCloseShape, before.BottomBevelCloseShape, before.CloseShapeParam.DrawingObjects));
                camshapeTool0.InvalidateOverlayGeometry();
            }
        }

        private static void ArrangeBevelContour(CloseShapeTool? contour)
        {
            if (contour == null)
            {
                return;
            }
            List<IDrawObject> edges = contour.CloseShapeParam.DrawingObjects;
            List<IDrawObject> ordered = ShapeHelper.ArrangeShapesInContinuousOrder(edges, CommonEnums.EArc3PDirection.kCW, bool0: true);
            edges.Clear();
            edges.AddRange(ordered);
        }

        public static bool CreateLoopsManually(BevelCuttingType bevelCuttingType0, CloseShapeTool? closeShapeTool0, LoopSetting? loopSetting0, int int0, IReadOnlyList<CAMShapeTool>? list0)
        {
            if (closeShapeTool0 != null && loopSetting0 != null
                && int0 >= 0 && int0 < closeShapeTool0.CloseShapeParam.DrawingObjects.Count)
            {
                bool bool_ = false;
                IDrawObject drawObject3 = closeShapeTool0.CloseShapeParam.DrawingObjects[int0];
                if (!IsCuttingShape(drawObject3))
                {
                    return false;
                }
                IDrawObject drawObject;
                IDrawObject drawObject2;
                if (drawObject3.ShapeParam.IsGeneratedObject())
                {
                    int previousIndex = ShapeHelper.GetPreviousIndex(int0, closeShapeTool0.CloseShapeParam.DrawingObjects.Count);
                    if (previousIndex < 0)
                    {
                        return false;
                    }
                    int nextIndex = ShapeHelper.GetNextIndex(int0, closeShapeTool0.CloseShapeParam.DrawingObjects.Count);
                    if (nextIndex < 0)
                    {
                        return false;
                    }
                    drawObject = closeShapeTool0.CloseShapeParam.DrawingObjects[previousIndex];
                    drawObject2 = closeShapeTool0.CloseShapeParam.DrawingObjects[nextIndex];
                    bool_ = true;
                }
                else
                {
                    int nextIndex2 = ShapeHelper.GetNextIndex(int0, closeShapeTool0.CloseShapeParam.DrawingObjects.Count);
                    if (nextIndex2 < 0)
                    {
                        return false;
                    }
                    drawObject = drawObject3;
                    drawObject2 = closeShapeTool0.CloseShapeParam.DrawingObjects[nextIndex2];
                    if (drawObject2.ShapeParam.IsGeneratedObject())
                    {
                        return false;
                    }
                    int0 = nextIndex2;
                }
                return CanInsertLoopBetween(drawObject, drawObject2) && (bevelCuttingType0 == BevelCuttingType.Side
                    ? TryInsertLoopAt(closeShapeTool0, drawObject, drawObject2, int0, loopSetting0, list0, bool_)
                    : TryInsertLoop(closeShapeTool0, drawObject, drawObject2, loopSetting0, list0));
            }
            return false;
        }

        public static bool CreateLoopsManuallyForTransit(BevelCuttingType bevelCuttingType0, IDrawObject? idrawObject0, IDrawObject? idrawObject1, CloseShapeTool? closeShapeTool0, LoopSetting? loopSetting0, int int0, IReadOnlyList<CAMShapeTool>? list0)
        {
            if (closeShapeTool0 != null && loopSetting0 != null)
            {
                if (idrawObject0 != null && idrawObject1 != null)
                {
                    bool bool_ = false;
                    return CanInsertLoopBetween(idrawObject0, idrawObject1) && (bevelCuttingType0 == BevelCuttingType.Side
                        ? TryInsertLoopAt(closeShapeTool0, idrawObject0, idrawObject1, int0, loopSetting0, list0, bool_)
                        : TryInsertLoop(closeShapeTool0, idrawObject0, idrawObject1, loopSetting0, list0));
                }
                return false;
            }
            return false;
        }

        private static bool TryInsertLoop(CloseShapeTool? closeShapeTool_0, IDrawObject idrawObject_0, IDrawObject idrawObject_1, LoopSetting loopSetting_0, IReadOnlyList<CAMShapeTool>? list_0)
        {
            if (closeShapeTool_0 == null)
            {
                return false;
            }
            List<IDrawObject> drawingObjects = closeShapeTool_0.CloseShapeParam.DrawingObjects;
            int insertionIndex;
            bool replacesTransition = false;
            if (!ShapeHelper.IsObjectsConnected(idrawObject_0, idrawObject_1))
            {
                int int_1 = drawingObjects.IndexOf(idrawObject_0);
                int int_2 = drawingObjects.IndexOf(idrawObject_1);
                List<IDrawObject>? objectsBetweenIndexes = ShapeHelper.GetObjectsBetweenIndexes(drawingObjects, int_1, int_2);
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
                    int_1 = ShapeHelper.GetPreviousIndex(num, drawingObjects.Count);
                    if (int_1 < 0)
                    {
                        return false;
                    }
                    int_2 = ShapeHelper.GetNextIndex(num, drawingObjects.Count);
                    if (int_2 < 0)
                    {
                        return false;
                    }
                    idrawObject_0 = drawingObjects[int_1];
                    idrawObject_1 = drawingObjects[int_2];
                    replacesTransition = true;
                    insertionIndex = num;
                }
                else
                {
                    if (objectsBetweenIndexes.Count is < 2 or > 2)
                    {
                        return false;
                    }
                    idrawObject_0 = objectsBetweenIndexes.First();
                    idrawObject_1 = objectsBetweenIndexes.Last();
                    insertionIndex = drawingObjects.IndexOf(idrawObject_1);
                }
            }
            else
            {
                insertionIndex = drawingObjects.IndexOf(idrawObject_1);
            }
            return insertionIndex >= 0 && CanInsertLoopBetween(idrawObject_0, idrawObject_1) && TryInsertLoopAt(closeShapeTool_0, idrawObject_0, idrawObject_1, insertionIndex, loopSetting_0, list_0, replacesTransition);
        }

        private static bool TryInsertLoopAt(CloseShapeTool closeShapeTool_0, IDrawObject idrawObject_0, IDrawObject idrawObject_1, int int_0, LoopSetting loopSetting_0, IReadOnlyList<CAMShapeTool>? list_0, bool bool_0)
        {
            List<IDrawObject>? list = CreateCornerLoop(idrawObject_0, idrawObject_1, loopSetting_0);
            if (list == null)
            {
                return false;
            }
            ShapeHelper.ConvertCurveToArc(list, bool0: true);
            List<IDrawObject> drawingObjects = closeShapeTool_0.CloseShapeParam.DrawingObjects;
            CloseShapeTool? item = CloseShapeTool.CreateCloseShapeFromShapes(drawingObjects.CloneWithSameId());
            if (item is null)
            {
                return false;
            }
            List<IDrawObject> list_1 = list.CloneWithSameId();
            CloseShapeTool? closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(list_1);
            if (closeShapeTool is null)
            {
                return false;
            }
            if (list.Count > 3)
            {
                IDrawObject item2 = closeShapeTool.CloseShapeParam.DrawingObjects.First();
                IDrawObject item3 = closeShapeTool.CloseShapeParam.DrawingObjects.Last();
                _ = closeShapeTool.CloseShapeParam.DrawingObjects.Remove(item2);
                _ = closeShapeTool.CloseShapeParam.DrawingObjects.Remove(item3);
            }
            List<CloseShapeTool> list2 = [item];
            if (IsInsideOrIntersecting(list2, closeShapeTool))
            {
                return false;
            }
            if (IsCollidingWithLoopShapes(CreateLoopShapeGroups(list_0), closeShapeTool))
            {
                return false;
            }
            if (IsIntersectingUnconnectedEdge(idrawObject_0, idrawObject_1, list, drawingObjects))
            {
                return false;
            }
            if (bool_0)
            {
                drawingObjects.RemoveAt(int_0);
            }
            drawingObjects.InsertRange(int_0, list);
            closeShapeTool_0.ForceUpdate();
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

            IDrawObject first = incoming is ArcTool incomingArc ? ArcHelper.ConvertArcToCurve(incomingArc, bool0: true) : incoming;
            IDrawObject second = outgoing is ArcTool outgoingArc ? ArcHelper.ConvertArcToCurve(outgoingArc, bool0: true) : outgoing;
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

        private static List<IDrawObject>? CreateLineLineLoop(LineTool lineTool_0, LineTool lineTool_1, LoopSetting loopSetting_0)
        {
            if ((lineTool_0.LineParam.Angle % 180.0).Round() == (lineTool_1.LineParam.Angle % 180.0).Round())
            {
                return null;
            }
            List<IDrawObject> list = [];
            UnitPoint unitPoint = LineHelper.FindApparentIntersectPoint(lineTool_0, lineTool_1, bool0: true, bool1: true);
            if (unitPoint.IsNaN)
            {
                return null;
            }
            double num = ConversionHelper.DegressToRadians(lineTool_0.LineParam.Angle - 180.0);
            UnitPoint unitPoint_ = HitUtil.LineEndpointFloating(unitPoint, num, loopSetting_0.Radius, bool0: false);
            num = ConversionHelper.DegressToRadians(lineTool_1.LineParam.Angle);
            UnitPoint unitPoint_2 = HitUtil.LineEndpointFloating(unitPoint, num, loopSetting_0.Radius, bool0: false);
            UnitPoint p = lineTool_1.LineParam.EndPoint;
            if (PointHelper.Distance(lineTool_1.LineParam.EndPoint, unitPoint) > PointHelper.Distance(lineTool_1.LineParam.StartPoint, unitPoint))
            {
                p = lineTool_1.LineParam.StartPoint;
                num = ConversionHelper.DegressToRadians(lineTool_1.LineParam.Angle - 180.0);
                unitPoint_2 = HitUtil.LineEndpointFloating(unitPoint, num, loopSetting_0.Radius, bool0: false);
            }
            UnitPoint p2 = lineTool_0.LineParam.StartPoint;
            if (PointHelper.Distance(lineTool_0.LineParam.EndPoint, unitPoint) < PointHelper.Distance(lineTool_0.LineParam.StartPoint, unitPoint))
            {
                p2 = lineTool_0.LineParam.EndPoint;
                num = ConversionHelper.DegressToRadians(lineTool_0.LineParam.Angle);
                unitPoint_ = HitUtil.LineEndpointFloating(unitPoint, num, loopSetting_0.Radius, bool0: false);
            }
            list.Add(LineTool.GetLine(new LineParameter(p, unitPoint)
            {
                IsGenerated = true
            }));
            list.AddRange(CreateLoopFromCorner(unitPoint, unitPoint_, unitPoint_2, loopSetting_0));
            list.Add(LineTool.GetLine(new LineParameter(unitPoint, p2)
            {
                IsGenerated = true
            }));
            return list;
        }

        private static List<IDrawObject>? CreateLineCurveLoop(LineTool lineTool_0, CurveTool curveTool_0, LoopSetting loopSetting_0, double double_3 = 0.01)
        {
            List<IDrawObject> list = [];
            double double_4 = 0.0;
            double double_5 = 0.0;
            double double_6 = 0.0;
            double double_7 = 0.0;
            UnitPoint unitPoint;
            if (curveTool_0.CurveParam.EndPoint.EqualsInPrecision4(lineTool_0.LineParam.StartPoint))
            {
                unitPoint = lineTool_0.LineParam.StartPoint;
            }
            else
            {
                int num = CircleHelper.FindLineCircleIntersections(curveTool_0.CurveParam.CenterPoint.XWhole, curveTool_0.CurveParam.CenterPoint.YWhole, curveTool_0.CurveParam.Radius, lineTool_0.LineParam.StartPoint.XWhole, lineTool_0.LineParam.StartPoint.YWhole, lineTool_0.LineParam.EndPoint.XWhole, lineTool_0.LineParam.EndPoint.YWhole, ref double_4, ref double_5, ref double_6, ref double_7);
                if (num == 0)
                {
                    return null;
                }
                unitPoint = new UnitPoint(double_4, double_5);
                UnitPoint unitPoint_ = new(double_6, double_7);
                if (num == 2)
                {
                    unitPoint = ShapeHelper.SelectLineAndArcIntersectionPointExtended(lineTool_0, curveTool_0, unitPoint, unitPoint_, bool0: false);
                }
            }
            double num2 = ConversionHelper.DegressToRadians(lineTool_0.LineParam.Angle - 180.0);
            UnitPoint unitPoint_2 = HitUtil.LineEndpointFloating(unitPoint, num2, loopSetting_0.Radius, bool0: false);
            if (unitPoint.EqualsInPrecision(curveTool_0.CurveParam.EndPoint, double_3))
            {
                LineTool lineSegmentFragmentFromCurve = ShapeHelper.GetLineSegmentFragmentFromCurve(curveTool_0, bool0: false);
                num2 = ConversionHelper.DegressToRadians(lineSegmentFragmentFromCurve.LineParam.Angle);
            }
            else
            {
                num2 = ConversionHelper.DegressToRadians(LineHelper.LineAngle(curveTool_0.CurveParam.EndPoint, unitPoint));
            }
            UnitPoint unitPoint_3 = HitUtil.LineEndpointFloating(unitPoint, num2, loopSetting_0.Radius, bool0: false);
            list.Add(LineTool.GetLine(new LineParameter(curveTool_0.CurveParam.EndPoint, unitPoint)
            {
                IsGenerated = true
            }));
            list.AddRange(CreateLoopFromCorner(unitPoint, unitPoint_2, unitPoint_3, loopSetting_0));
            list.Add(LineTool.GetLine(new LineParameter(unitPoint, lineTool_0.LineParam.StartPoint)
            {
                IsGenerated = true
            }));
            return list;
        }

        private static List<IDrawObject>? CreateCurveLineLoop(CurveTool curveTool_0, LineTool lineTool_0, LoopSetting loopSetting_0, double double_3 = 0.01)
        {
            List<IDrawObject> list = [];
            double double_4 = 0.0;
            double double_5 = 0.0;
            double double_6 = 0.0;
            double double_7 = 0.0;
            int num = CircleHelper.FindLineCircleIntersections(curveTool_0.CurveParam.CenterPoint.XWhole, curveTool_0.CurveParam.CenterPoint.YWhole, curveTool_0.CurveParam.Radius, lineTool_0.LineParam.StartPoint.XWhole, lineTool_0.LineParam.StartPoint.YWhole, lineTool_0.LineParam.EndPoint.XWhole, lineTool_0.LineParam.EndPoint.YWhole, ref double_4, ref double_5, ref double_6, ref double_7);
            if (num == 0)
            {
                return null;
            }
            UnitPoint unitPoint = new(double_4, double_5);
            UnitPoint unitPoint_ = new(double_6, double_7);
            if (num == 2)
            {
                unitPoint = ShapeHelper.SelectLineAndArcIntersectionPointExtended(lineTool_0, curveTool_0, unitPoint, unitPoint_, bool0: true);
            }
            double num2;
            if (unitPoint.EqualsInPrecision(curveTool_0.CurveParam.StartPoint, double_3))
            {
                LineTool lineSegmentFragmentFromCurve = ShapeHelper.GetLineSegmentFragmentFromCurve(curveTool_0, bool0: true);
                num2 = ConversionHelper.DegressToRadians(lineSegmentFragmentFromCurve.LineParam.Angle - 180.0);
            }
            else
            {
                num2 = ConversionHelper.DegressToRadians(LineHelper.LineAngle(curveTool_0.CurveParam.StartPoint, unitPoint));
            }
            UnitPoint unitPoint_2 = HitUtil.LineEndpointFloating(unitPoint, num2, loopSetting_0.Radius, bool0: false);
            num2 = ConversionHelper.DegressToRadians(lineTool_0.LineParam.Angle);
            UnitPoint unitPoint_3 = HitUtil.LineEndpointFloating(unitPoint, num2, loopSetting_0.Radius, bool0: false);
            list.Add(LineTool.GetLine(new LineParameter(lineTool_0.LineParam.EndPoint, unitPoint)
            {
                IsGenerated = true
            }));
            list.AddRange(CreateLoopFromCorner(unitPoint, unitPoint_2, unitPoint_3, loopSetting_0));
            list.Add(LineTool.GetLine(new LineParameter(unitPoint, curveTool_0.CurveParam.StartPoint)
            {
                IsGenerated = true
            }));
            return list;
        }

        private static List<IDrawObject>? CreateCurveCurveLoop(CurveTool curveTool_0, CurveTool curveTool_1, LoopSetting loopSetting_0, double double_3 = 0.01)
        {
            List<IDrawObject> list = [];
            List<IDrawObject> ordered = [curveTool_1, curveTool_0];
            ShapeHelper.ArrangeShapesInStartEndFormat(ref ordered);
            if (ordered[0] is not CurveTool incoming || ordered[1] is not CurveTool outgoing)
            {
                return null;
            }
            curveTool_1 = incoming;
            curveTool_0 = outgoing;
            LineTool tangentLineAtGivenAngle = ArcHelper.GetTangentLineAtGivenAngle(curveTool_1, curveTool_1.CurveParam.EndAngle, 5.0);
            LineTool tangentLineAtGivenAngle2 = ArcHelper.GetTangentLineAtGivenAngle(curveTool_0, curveTool_0.CurveParam.StartAngle, 5.0);
            UnitPoint unitPoint = LineHelper.FindApparentIntersectPoint(tangentLineAtGivenAngle, tangentLineAtGivenAngle2, bool0: true, bool1: true);
            if (unitPoint.IsNaN)
            {
                return null;
            }
            double num = unitPoint.XWhole;
            double num2 = unitPoint.YWhole;
            double num3 = unitPoint.XWhole;
            double num4 = unitPoint.YWhole;
            UnitPoint unitPoint2 = new(num, num2);
            _ = new UnitPoint(num3, num4);
            double num5;
            if (unitPoint2.EqualsInPrecision(curveTool_0.CurveParam.StartPoint, double_3))
            {
                LineTool lineSegmentFragmentFromCurve = ShapeHelper.GetLineSegmentFragmentFromCurve(curveTool_0, bool0: true);
                num5 = ConversionHelper.DegressToRadians(lineSegmentFragmentFromCurve.LineParam.Angle - 180.0);
            }
            else
            {
                num5 = ConversionHelper.DegressToRadians(LineHelper.LineAngle(curveTool_0.CurveParam.StartPoint, unitPoint2));
            }
            UnitPoint unitPoint_ = HitUtil.LineEndpointFloating(unitPoint2, num5, loopSetting_0.Radius, bool0: false);
            if (unitPoint2.EqualsInPrecision(curveTool_1.CurveParam.EndPoint, double_3))
            {
                LineTool lineSegmentFragmentFromCurve2 = ShapeHelper.GetLineSegmentFragmentFromCurve(curveTool_1, bool0: false);
                num5 = ConversionHelper.DegressToRadians(lineSegmentFragmentFromCurve2.LineParam.Angle);
            }
            else
            {
                num5 = ConversionHelper.DegressToRadians(LineHelper.LineAngle(curveTool_1.CurveParam.EndPoint, unitPoint2));
            }
            UnitPoint unitPoint_2 = HitUtil.LineEndpointFloating(unitPoint2, num5, loopSetting_0.Radius, bool0: false);
            if (!curveTool_1.CurveParam.EndPoint.Equals(unitPoint2))
            {
                list.Add(LineTool.GetLine(new LineParameter(curveTool_1.CurveParam.EndPoint, unitPoint2)
                {
                    IsGenerated = true
                }));
            }
            list.AddRange(CreateLoopFromCorner(unitPoint2, unitPoint_, unitPoint_2, loopSetting_0));
            if (!curveTool_1.CurveParam.StartPoint.Equals(unitPoint2))
            {
                list.Add(LineTool.GetLine(new LineParameter(unitPoint2, curveTool_0.CurveParam.StartPoint)
                {
                    IsGenerated = true
                }));
            }
            return list;
        }

        private static List<IDrawObject> CreateLoopFromCorner(UnitPoint unitPoint_0, UnitPoint unitPoint_1, UnitPoint unitPoint_2, LoopSetting loopSetting_0)
        {
            List<IDrawObject> list = [];
            if (loopSetting_0.IsArc)
            {
                LineTool line = LineTool.GetLine(new LineParameter(unitPoint_0, unitPoint_1));
                LineTool line2 = LineTool.GetLine(new LineParameter(unitPoint_0, unitPoint_2));
                ArcTool arcTool_ = CreateCornerArc(line, line2, loopSetting_0);
                CurveTool item = ArcHelper.ConvertArcToCurve(arcTool_, bool0: true);
                List<IDrawObject> list2 = [line2, item, line];
                List<IDrawObject> list_ = list2;
                ShapeHelper.ArrangeShapesInStartEndFormat(ref list_);
                if (list_.FirstOrDefault(edge => edge is CurveTool) is CurveTool arrangedCurve)
                {
                    _ = ArcHelper.ConvertCurveToArc(arrangedCurve, bool0: true);
                }
                foreach (IDrawObject item2 in list_)
                {
                    item2.OperationMode.Mode = CommonEnums.EOperationMode.Loop;
                    list.Add(item2);
                }
            }
            else
            {
                LineTool line3 = LineTool.GetLine(new LineParameter(unitPoint_0, unitPoint_2));
                line3.OperationMode.Mode = CommonEnums.EOperationMode.Loop;
                list.Add(line3);
                LineTool line4 = LineTool.GetLine(new LineParameter(unitPoint_2, unitPoint_1));
                line4.OperationMode.Mode = CommonEnums.EOperationMode.Loop;
                list.Add(line4);
                LineTool line5 = LineTool.GetLine(new LineParameter(unitPoint_1, unitPoint_0));
                line5.OperationMode.Mode = CommonEnums.EOperationMode.Loop;
                list.Add(line5);
            }
            return list;
        }

        private static ArcTool CreateCornerArc(LineTool lineTool_0, LineTool lineTool_1, LoopSetting loopSetting_0)
        {
            double radius = loopSetting_0.Radius;
            UnitPoint unitPoint = LineHelper.FindApparentIntersectPoint(lineTool_0, lineTool_1, bool0: true, bool1: true);
            double num = lineTool_0.LineParam.Angle - lineTool_1.LineParam.Angle;
            num %= 360.0;
            if (num < 0.0)
            {
                num = 360.0 + num;
            }
            double num2 = num / 2.0;
            double num3 = PointHelper.Distance(unitPoint, lineTool_1.LineParam.StartPoint);
            double num4 = PointHelper.Distance(unitPoint, lineTool_1.LineParam.EndPoint);
            UnitPoint unitPoint_ = (num3 > num4) ? lineTool_1.LineParam.StartPoint : lineTool_1.LineParam.EndPoint;
            double num5 = ConversionHelper.DegressToRadians(lineTool_1.LineParam.Angle + num2);
            UnitPoint unitPoint2 = HitUtil.LineEndpointFloating(unitPoint, num5, radius, bool0: false);
            double num6 = PointHelper.Distance(unitPoint_, unitPoint2);
            UnitPoint unitPoint3 = HitUtil.LineEndpointFloating(unitPoint, num5 + ConversionHelper.DegressToRadians(180.0), radius, bool0: false);
            double num7 = PointHelper.Distance(unitPoint_, unitPoint3);
            if (num7 < num6)
            {
                unitPoint2 = unitPoint3;
                num5 += ConversionHelper.DegressToRadians(180.0);
            }
            LineTool line = LineTool.GetLine(new LineParameter(unitPoint2, unitPoint));
            double num8 = line.LineParam.Angle + (90.0 - num2);
            double num9 = line.LineParam.Angle - (90.0 - num2);
            UnitPoint unitPoint4 = CircleHelper.PointOnCircleAtAngle(unitPoint2, radius, num8);
            UnitPoint unitPoint5 = CircleHelper.PointOnCircleAtAngle(unitPoint2, radius, num9);
            UnitPoint p = HitUtil.LineEndpointFloating(unitPoint4, num5, 10.0, bool0: false);
            LineTool line2 = LineTool.GetLine(new LineParameter(unitPoint4, p));
            UnitPoint unitPoint6 = LineHelper.FindApparentIntersectPoint(lineTool_1, line2, bool0: true, bool1: true);
            UnitPoint p2 = HitUtil.LineEndpointFloating(unitPoint5, num5, 10.0, bool0: false);
            LineTool line3 = LineTool.GetLine(new LineParameter(unitPoint5, p2));
            UnitPoint unitPoint7 = LineHelper.FindApparentIntersectPoint(lineTool_0, line3, bool0: true, bool1: true);
            if (num3 < num4)
            {
                lineTool_1.LineParam.EndPoint = unitPoint6;
            }
            else
            {
                lineTool_1.LineParam.StartPoint = unitPoint6;
            }
            num3 = PointHelper.Distance(unitPoint, lineTool_0.LineParam.StartPoint);
            num4 = PointHelper.Distance(unitPoint, lineTool_0.LineParam.EndPoint);
            if (num3 < num4)
            {
                lineTool_0.LineParam.EndPoint = unitPoint7;
            }
            else
            {
                lineTool_0.LineParam.StartPoint = unitPoint7;
            }
            UnitPoint unitPoint8 = unitPoint6 - unitPoint4;
            unitPoint2 += unitPoint8;
            ArcTool arc = ArcHelper.GetArc(unitPoint2, radius, unitPoint6, unitPoint7);
            UnitPoint arcCenter = arc.ArcParam.ArcCenter;
            double num10 = LineHelper.LineAngle(unitPoint2, arcCenter).Round();
            double num11 = LineHelper.LineAngle(unitPoint, unitPoint2).Round();
            if (Math.Abs(num10 - num11) % 360.0 > 1.0)
            {
                arc = ArcHelper.GetArc(unitPoint2, radius, unitPoint7, unitPoint6);
            }
            return arc;
        }

        public static bool DeleteLoopsAutomaticIncludingBevel(CloseShapeTool? closeShapeTool0)
        {
            if (closeShapeTool0 == null)
            {
                return false;
            }
            bool flag = CanDeleteLoopsFromCloseShape(closeShapeTool0);
            bool flag2 = CanDeleteLoopsFromCloseShape(closeShapeTool0.TopBevelCloseShape);
            bool flag3 = CanDeleteLoopsFromCloseShape(closeShapeTool0.BottomBevelCloseShape);
            if (!flag && !flag2 && !flag3)
            {
                return false;
            }
            bool flag4 = false;
            bool flag5 = false;
            bool flag6 = false;
            if (flag)
            {
                flag4 = DeleteLoopsAutomatic(closeShapeTool0);
            }
            if (flag2)
            {
                flag5 = DeleteLoopsAutomatic(closeShapeTool0.TopBevelCloseShape);
            }
            if (flag3)
            {
                flag6 = DeleteLoopsAutomatic(closeShapeTool0.BottomBevelCloseShape);
            }
            return flag4 || flag5 || flag6;
        }

        public static bool DeleteLoopsAutomatic(CloseShapeTool? closeShapeTool0, BevelCuttingType bevelCuttingType0 = BevelCuttingType.Side, CloseShapeTool? closeShapeTool1 = null)
        {
            if (closeShapeTool0 == null)
            {
                return false;
            }
            List<List<IDrawObject>> loops = GetLoops(closeShapeTool0);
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
                        List<IDrawObject> drawingObjects = closeShapeTool0.CloseShapeParam.DrawingObjects;
                        int num = drawingObjects.IndexOf(item.First());
                        if (num != -1)
                        {
                            int previousIndex = ShapeHelper.GetPreviousIndex(num, drawingObjects.Count);
                            int num2 = num + item.Count;
                            if (num2 >= drawingObjects.Count)
                            {
                                num2 = 0;
                            }
                            IDrawObject idrawObject_ = drawingObjects[previousIndex];
                            IDrawObject idrawObject_2 = drawingObjects[num2];
                            bool flag2 = (bevelCuttingType0 != BevelCuttingType.Bottom || closeShapeTool1 == null) ? TryReplaceLoopWithCorner(closeShapeTool0, item, idrawObject_, idrawObject_2, num) : TryReplaceBevelLoopWithCorner(bevelCuttingType0, closeShapeTool0, item, idrawObject_, idrawObject_2, num, closeShapeTool1);
                            if (!flag)
                            {
                                flag = flag2;
                            }
                            if (flag2)
                            {
                                closeShapeTool0.ForceUpdate();
                            }
                        }
                    }
                    return flag;
                }
            }
            return false;
        }

        public static bool DeleteLoopsManually(BevelCuttingType bevelCuttingType0, CloseShapeTool closeShapeTool0, List<IDrawObject> list0, CloseShapeTool? closeShapeTool1 = null)
        {
            ArgumentNullException.ThrowIfNull(closeShapeTool0);
            ArgumentNullException.ThrowIfNull(list0);
            if (list0.Count == 0 || (bevelCuttingType0 == BevelCuttingType.Bottom && closeShapeTool1 == null))
            {
                return false;
            }
            List<IDrawObject> drawingObjects = closeShapeTool0.CloseShapeParam.DrawingObjects;
            int num = drawingObjects.IndexOf(list0[0]);
            if (num == -1)
            {
                return false;
            }
            int previousIndex = ShapeHelper.GetPreviousIndex(num, drawingObjects.Count);
            int num2 = num + list0.Count;
            if (num2 >= drawingObjects.Count)
            {
                num2 = 0;
            }
            IDrawObject idrawObject_ = drawingObjects[previousIndex];
            IDrawObject idrawObject_2 = drawingObjects[num2];
            return bevelCuttingType0 == BevelCuttingType.Side
                ? TryReplaceLoopWithCorner(closeShapeTool0, list0, idrawObject_, idrawObject_2, num)
                : TryRemoveLoop(bevelCuttingType0, closeShapeTool0, list0, idrawObject_, idrawObject_2, num, closeShapeTool1);
        }

        private static bool TryRemoveLoop(BevelCuttingType bevelCuttingType_0, CloseShapeTool? closeShapeTool_0, List<IDrawObject> list_0, IDrawObject idrawObject_0, IDrawObject idrawObject_1, int int_0, CloseShapeTool? closeShapeTool_1)
        {
            if (closeShapeTool_0 == null)
            {
                return false;
            }
            List<IDrawObject> drawingObjects = closeShapeTool_0.CloseShapeParam.DrawingObjects;
            if (!ShapeHelper.IsObjectsConnected(idrawObject_0, idrawObject_1))
            {
                int int_1 = drawingObjects.IndexOf(idrawObject_0);
                int int_2 = drawingObjects.IndexOf(idrawObject_1);
                List<IDrawObject>? objectsBetweenIndexes = ShapeHelper.GetObjectsBetweenIndexes(drawingObjects, int_1, int_2);
                if (objectsBetweenIndexes == null || objectsBetweenIndexes.Count == 0 || objectsBetweenIndexes.Count < 2)
                {
                    return false;
                }
                if (objectsBetweenIndexes.Any(drawObject => drawObject.ShapeParam.IsReplacementObject))
                {
                    idrawObject_0 = objectsBetweenIndexes.First();
                    idrawObject_1 = objectsBetweenIndexes.Last();
                }
            }
            return TryReplaceBevelLoopWithCorner(bevelCuttingType_0, closeShapeTool_0, list_0, idrawObject_0, idrawObject_1, int_0, closeShapeTool_1);
        }

        private static bool TryReplaceLoopWithCorner(CloseShapeTool closeShapeTool_0, List<IDrawObject> list_0, IDrawObject idrawObject_0, IDrawObject idrawObject_1, int int_0)
        {
            list_0.ForEach(item =>
            {
                _ = closeShapeTool_0.CloseShapeParam.DrawingObjects.Remove(item);
            });
            UnitPoint endPoint = ShapeHelper.GetEndPoint(idrawObject_0);
            UnitPoint startPoint = ShapeHelper.GetStartPoint(idrawObject_1);
            IDrawObject? drawObject = null;
            if (!endPoint.IsConnected(startPoint, CommonConstants.MeetTolerance))
            {
                drawObject = GetCornerShape(idrawObject_0, idrawObject_1, list_0);
                if (drawObject == null)
                {
                    return false;
                }
                if (!drawObject.ShapeParam.Points.First().IsEqual(drawObject.ShapeParam.Points.Last()))
                {
                    IDrawObject drawObject2 = list_0.First();
                    drawObject.ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(drawObject2.ShapeParam.Bevel);
                    closeShapeTool_0.CloseShapeParam.DrawingObjects.Insert(int_0, drawObject);
                    drawObject.ShapeParam.CutEdgeNotCutEdgeInfo.SetInfo(bool0: true, drawObject2.ShapeParam.CutEdgeNotCutEdgeInfo.Mode);
                }
            }
            return true;
        }

        private static bool TryReplaceBevelLoopWithCorner(BevelCuttingType bevelCuttingType_0, CloseShapeTool closeShapeTool_0, List<IDrawObject> list_0, IDrawObject idrawObject_0, IDrawObject idrawObject_1, int int_0, CloseShapeTool? closeShapeTool_1)
        {
            if (bevelCuttingType_0 == BevelCuttingType.Bottom && closeShapeTool_1 == null)
            {
                return false;
            }

            List<IDrawObject> edges = closeShapeTool_0.CloseShapeParam.DrawingObjects;
            List<IDrawObject> remaining = [.. edges];
            foreach (IDrawObject edge in list_0)
            {
                _ = remaining.Remove(edge);
            }
            if (remaining.Count == 0)
            {
                edges.Clear();
                return true;
            }

            UnitPoint endPoint = ShapeHelper.GetEndPoint(idrawObject_0);
            UnitPoint startPoint = ShapeHelper.GetStartPoint(idrawObject_1);
            IDrawObject? replacement = null;
            if (!endPoint.IsConnected(startPoint, CommonConstants.MeetTolerance))
            {
                if (idrawObject_0.ShapeParam.Bevel is not { } offsetBevel)
                {
                    return false;
                }
                OffsetShape offset = new()
                {
                    KeepOriginalShape = true,
                    OffsetBy = bevelCuttingType_0 == BevelCuttingType.Bottom ? offsetBevel.BottomOffsetValue : offsetBevel.TopOffsetValue,
                    OffsetInside = bevelCuttingType_0 != BevelCuttingType.Bottom
                };
                replacement = GetBevelCornerShape(bevelCuttingType_0, idrawObject_0, idrawObject_1, offset,
                    ShapeHelper.GetDirection(remaining), closeShapeTool_1);
                if (replacement == null)
                {
                    return false;
                }
            }

            foreach (IDrawObject edge in list_0)
            {
                _ = edges.Remove(edge);
            }
            if (replacement?.ShapeParam.Points is { Length: > 1 } points && !points[0].IsEqual(points[^1]))
            {
                IDrawObject originalLoop = list_0[0];
                replacement.ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(originalLoop.ShapeParam.Bevel);
                edges.Insert(int_0, replacement);
                replacement.ShapeParam.CutEdgeNotCutEdgeInfo.SetInfo(bool0: true, originalLoop.ShapeParam.CutEdgeNotCutEdgeInfo.Mode);
            }
            return true;
        }

        private static IDrawObject? GetCornerShape(IDrawObject idrawObject_0, IDrawObject idrawObject_1, List<IDrawObject> list_0)
        {
            List<IDrawObject> list = BuildCornerFromLoop(idrawObject_0, idrawObject_1, list_0);
            return list.Count > 2 ? list[1] : null;
        }

        private static List<IDrawObject> BuildCornerFromLoop(IDrawObject idrawObject_0, IDrawObject idrawObject_1, List<IDrawObject> list_0)
        {
            List<IDrawObject> list = [];
            if (list_0.FirstOrDefault() is LineTool lineTool && list_0.LastOrDefault() is LineTool lineTool2)
            {
                LoopLineInfo @class = GetLoopLineInfo(lineTool, idrawObject_0);
                if (!@class.Boolean_0)
                {
                    @class.bool_0 = true;
                    @class = GetLoopLineInfo(lineTool, idrawObject_1);
                }
                LoopLineInfo class2 = GetLoopLineInfo(lineTool2, idrawObject_1);
                if (!class2.Boolean_0)
                {
                    class2.bool_0 = true;
                    class2 = GetLoopLineInfo(lineTool2, idrawObject_0);
                }
                UnitPoint unitPoint = UnitPoint.Empty;
                UnitPoint endPoint = UnitPoint.Empty;
                LineTool line2;
                if (!@class.bool_0)
                {
                    LineTool line = LineTool.GetLine(new LineParameter(@class.UnitPoint_0, @class.UnitPoint_1));
                    line2 = LineTool.GetLine(new LineParameter(line.LineParam.StartPoint, HitUtil.LineEndpointFloating(line.LineParam.StartPoint, ConversionHelper.DegressToRadians(line.LineParam.Angle - 90.0), 1.0, bool0: false)));
                    unitPoint = line.LineParam.StartPoint;
                }
                else
                {
                    LineTool line3 = LineTool.GetLine(new LineParameter(@class.UnitPoint_0, @class.UnitPoint_1));
                    line2 = LineTool.GetLine(new LineParameter(line3.LineParam.StartPoint, HitUtil.LineEndpointFloating(line3.LineParam.StartPoint, ConversionHelper.DegressToRadians(line3.LineParam.Angle + 90.0), 1.0, bool0: false)));
                    endPoint = line3.LineParam.StartPoint;
                }
                LineTool line5;
                if (!class2.bool_0)
                {
                    LineTool line4 = LineTool.GetLine(new LineParameter(class2.UnitPoint_0, class2.UnitPoint_1));
                    line5 = LineTool.GetLine(new LineParameter(line4.LineParam.StartPoint, HitUtil.LineEndpointFloating(line4.LineParam.StartPoint, ConversionHelper.DegressToRadians(line4.LineParam.Angle + 90.0), 1.0, bool0: false)));
                    endPoint = line4.LineParam.StartPoint;
                }
                else
                {
                    LineTool line6 = LineTool.GetLine(new LineParameter(class2.UnitPoint_0, class2.UnitPoint_1));
                    line5 = LineTool.GetLine(new LineParameter(line6.LineParam.StartPoint, HitUtil.LineEndpointFloating(line6.LineParam.StartPoint, ConversionHelper.DegressToRadians(line6.LineParam.Angle - 90.0), 1.0, bool0: false)));
                    unitPoint = line6.LineParam.StartPoint;
                }
                UnitPoint unitPoint_ = UnitPoint.Empty;
                if (!LineHelper.LinesIntersect(line2.LineParam.StartPoint, line2.LineParam.EndPoint, line5.LineParam.StartPoint, line5.LineParam.EndPoint, ref unitPoint_, bool0: true, bool1: true))
                {
                    return list;
                }
                double value = PointHelper.Distance(unitPoint_, unitPoint);
                value = Math.Round(value, 6);
                CurveParameter curveParameter = new(unitPoint_, value, unitPoint, endPoint, CommonEnums.EArc3PDirection.kCW)
                {
                    IsGenerated = true
                };
                CurveParameter shapeParam = curveParameter;
                CurveTool item = (CurveTool)ShapeFactory.CreateShape(CommonEnums.EShape.Curve, shapeParam);
                list.Add(idrawObject_0);
                list.Add(item);
                list.Add(idrawObject_1);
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

        public static IReadOnlyList<IDrawObject>? ConnectCloseShapeV2(BevelCuttingType bevelCuttingType0, IDrawObject idrawObject0,
            IDrawObject idrawObject1, OffsetShape offsetShape0, CommonEnums.EArc3PDirection eArc3PDirection0, CloseShapeTool? closeShapeTool0)
        {
            ArgumentNullException.ThrowIfNull(idrawObject0);
            ArgumentNullException.ThrowIfNull(idrawObject1);
            ArgumentNullException.ThrowIfNull(offsetShape0);

            IDrawObject? firstReference = idrawObject0;
            IDrawObject? secondReference = idrawObject1;
            if (closeShapeTool0 != null && bevelCuttingType0 is BevelCuttingType.Bottom or BevelCuttingType.Side)
            {
                List<IDrawObject> edges = closeShapeTool0.CloseShapeParam.DrawingObjects;
                firstReference = FindReferenceEdge(edges, idrawObject0.Id);
                secondReference = FindReferenceEdge(edges, idrawObject1.Id);
                if (firstReference == null || secondReference == null)
                {
                    return null;
                }
            }

            double distance = offsetShape0.OffsetBy;
            bool inside = offsetShape0.OffsetInside;
            UnitPoint intersection = firstReference.ObjectType == idrawObject0.ObjectType && secondReference.ObjectType == idrawObject1.ObjectType
                ? FindReferenceIntersection(firstReference, secondReference) : UnitPoint.Null;
            List<IDrawObject>? meeting = (idrawObject0, idrawObject1) switch
            {
                (LineTool first, LineTool second) => ShapeHelper.MeetLines(
                    LineTool.GetLine(first.LineParam), LineTool.GetLine(second.LineParam), distance, inside, intersection, eArc3PDirection0),
                (LineTool line, CurveTool curve) => ShapeHelper.MeetLineCurve(
                    LineTool.GetLine(line.LineParam), CurveTool.GetCurve(curve.CurveParam), distance, inside, intersection, eArc3PDirection0),
                (CurveTool curve, LineTool line) => ShapeHelper.MeetCurveLine(
                    CurveTool.GetCurve(curve.CurveParam), LineTool.GetLine(line.LineParam), distance, inside, intersection, eArc3PDirection0),
                (CurveTool first, CurveTool second) => ShapeHelper.MeetCurveCurve(
                    CurveTool.GetCurve(first.CurveParam), CurveTool.GetCurve(second.CurveParam), distance, inside, intersection, eArc3PDirection0),
                (CircleTool, CircleTool) => [idrawObject0, idrawObject1],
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
                    UnitPoint intersection = LineHelper.FindApparentIntersectPoint(b, a, bool0: true, bool1: true);
                    return intersection.IsNaN ? UnitPoint.Null : intersection;
                case (LineTool line, CurveTool curve):
                    intersections = IntersectionHelper.CurveLineIntersection(curve, line, ref firstPoint, ref secondPoint, bool0: false);
                    break;
                case (CurveTool curve, LineTool line):
                    intersections = IntersectionHelper.CurveLineIntersection(curve, line, ref firstPoint, ref secondPoint, bool0: false);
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

        private static LoopLineInfo GetLoopLineInfo(LineTool lineTool_0, IDrawObject idrawObject_0)
        {
            LoopLineInfo @class = new()
            {
                Boolean_0 = false
            };
            (UnitPoint Start, UnitPoint End)? ends = idrawObject_0 switch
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

            UnitPoint start = lineTool_0.LineParam.StartPoint;
            UnitPoint end = lineTool_0.LineParam.EndPoint;
            if (start.IsEqual(other.End) || start.IsEqual(other.Start))
            {
                @class.Boolean_0 = true;
                @class.UnitPoint_0 = start;
                @class.UnitPoint_1 = end;
            }
            else if (end.IsEqual(other.End) || end.IsEqual(other.Start))
            {
                @class.Boolean_0 = true;
                @class.UnitPoint_0 = end;
                @class.UnitPoint_1 = start;
            }
            return @class;
        }

        internal static bool IsInsideOrIntersecting(List<CloseShapeTool> list_0, CloseShapeTool closeShapeTool_0)
        {
            foreach (CloseShapeTool item in list_0)
            {
                IEnumerable<IDrawObject> enumerable = (closeShapeTool_0.CloseShapeParam.DrawingObjects.Count > 3) ? closeShapeTool_0.CloseShapeParam.DrawingObjects.Skip(1).Take(3) : closeShapeTool_0.CloseShapeParam.DrawingObjects;
                foreach (IDrawObject item2 in enumerable)
                {
                    if (item.IsPointInside(item2.ShapeParam.Points.First()) && item.IsPointInside(item2.ShapeParam.Points.Last()))
                    {
                        return true;
                    }
                }
                foreach (IDrawObject drawingObject in item.CloseShapeParam.DrawingObjects)
                {
                    foreach (IDrawObject drawingObject2 in closeShapeTool_0.CloseShapeParam.DrawingObjects)
                    {
                        if (LoopEdgesIntersect(drawingObject, drawingObject2))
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

        private static bool IsCollidingWithLoopShapes(List<LoopShapeGroup> list_0, CloseShapeTool closeShapeTool_0)
        {
            ManualNestingCollisionResult manualNestingCollisionResult = new()
            {
                IntersectionResult = IntersectionDetectionHelper.IntersectionResult.NoIntersection
            };
            ManualNestingCollisionResult manualNestingCollisionResult2 = manualNestingCollisionResult;
            bool flag = false;
            bool flag2 = false;
            for (int i = 0; i < list_0.Count; i++)
            {
                LoopShapeGroup @class = list_0[i];
                if (@class == null)
                {
                    continue;
                }
                for (int j = 0; j < @class.List_0.Count; j++)
                {
                    LoopShapeState class2 = @class.List_0[j];
                    if (class2 != null)
                    {
                        manualNestingCollisionResult2 = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersectsIncludingBevel(class2.CloseShapeTool_0, closeShapeTool_0, class2.Boolean_0, bool1: false);
                        if (manualNestingCollisionResult2.IntersectionResult != IntersectionDetectionHelper.IntersectionResult.NoIntersection)
                        {
                            flag = true;
                            break;
                        }
                    }
                }
                if (manualNestingCollisionResult2.IntersectionResult != IntersectionDetectionHelper.IntersectionResult.IsInside)
                {
                    continue;
                }
                for (int k = 0; k < @class.List_1.Count; k++)
                {
                    LoopShapeState class3 = @class.List_1[k];
                    if (class3 == null)
                    {
                        continue;
                    }
                    manualNestingCollisionResult2 = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersectsIncludingBevel(class3.CloseShapeTool_0, closeShapeTool_0, class3.Boolean_0, bool1: false);
                    if (manualNestingCollisionResult2.IntersectionResult != IntersectionDetectionHelper.IntersectionResult.NoIntersection)
                    {
                        if (manualNestingCollisionResult2.IntersectionResult == IntersectionDetectionHelper.IntersectionResult.IsInside)
                        {
                            flag = false;
                            flag2 = true;
                        }
                        break;
                    }
                }
            }
            if (flag)
            {
                return true;
            }
            List<IDrawObject> list_1 = [.. closeShapeTool_0.CloseShapeParam.DrawingObjects.Where(idrawObject_0 => idrawObject_0.ObjectType == CommonEnums.EShape.Line)];
            for (int num = 0; num < list_0.Count; num++)
            {
                LoopShapeGroup class4 = list_0[num];
                if (class4 == null)
                {
                    continue;
                }
                if (!flag2)
                {
                    for (int num2 = 0; num2 < class4.List_0.Count; num2++)
                    {
                        LoopShapeState class5 = class4.List_0[num2];
                        if (class5 != null && IsOverlappingAnyEdge(class5.CloseShapeTool_0, list_1))
                        {
                            return true;
                        }
                    }
                    continue;
                }
                for (int num3 = 0; num3 < class4.List_1.Count; num3++)
                {
                    LoopShapeState class6 = class4.List_1[num3];
                    if (class6 != null && IsOverlappingAnyEdge(class6.CloseShapeTool_0, list_1))
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        private static bool IsOverlappingAnyEdge(CloseShapeTool? closeShapeTool_0, List<IDrawObject> list_0)
        {
            if (closeShapeTool_0 != null && list_0 != null)
            {
                foreach (IDrawObject drawingObject in closeShapeTool_0.CloseShapeParam.DrawingObjects)
                {
                    if (drawingObject.ObjectType != CommonEnums.EShape.Line)
                    {
                        continue;
                    }
                    foreach (IDrawObject item in list_0)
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

        private static bool IsIntersectingUnconnectedEdge(IDrawObject idrawObject_0, IDrawObject idrawObject_1, List<IDrawObject> list_0, List<IDrawObject> list_1)
        {
            List<IDrawObject> list = list_0.CloneWithSameId();
            List<IDrawObject> list2 = list_1.CloneWithSameId();
            foreach (IDrawObject item in list)
            {
                foreach (IDrawObject item2 in list2)
                {
                    if (item2.Id == idrawObject_0.Id || item2.Id == idrawObject_1.Id)
                    {
                        continue;
                    }
                    CollisionStatus? collisionStatus = IntersectionHelper.CheckIntersection(item, item2);
                    if (collisionStatus?.Intersection is CollisionStatus.IntersectionStatus.Intersection or CollisionStatus.IntersectionStatus.IsInside)
                    {
                        return !ShapeHelper.IsObjectsConnected(item, item2);
                    }
                }
            }
            return false;
        }

        private static bool IsSharpCorner(LineTool lineTool_0, LineTool lineTool_1)
        {
            LineTool lineTool_2 = (LineTool)lineTool_0.Clone();
            LineTool lineTool_3 = (LineTool)lineTool_1.Clone();
            double angleBetweenLines = LineHelper.GetAngleBetweenLines(lineTool_2, lineTool_3);
            return angleBetweenLines <= 160.0;
        }

        private static bool IsSharpCorner(LineTool lineTool_0, CurveTool curveTool_0)
        {
            LineTool lineSegmentFragmentFromCurve = ShapeHelper.GetLineSegmentFragmentFromCurve(curveTool_0, bool0: true);
            return IsSharpCorner(lineTool_0, lineSegmentFragmentFromCurve);
        }

        private static bool IsSharpCorner(CurveTool curveTool_0, LineTool lineTool_0)
        {
            LineTool lineSegmentFragmentFromCurve = ShapeHelper.GetLineSegmentFragmentFromCurve(curveTool_0, bool0: false);
            return IsSharpCorner(lineSegmentFragmentFromCurve, lineTool_0);
        }

        private static bool IsSharpCorner(CurveTool curveTool_0, CurveTool curveTool_1)
        {
            LineTool lineSegmentFragmentFromCurve = ShapeHelper.GetLineSegmentFragmentFromCurve(curveTool_0, bool0: false);
            LineTool lineSegmentFragmentFromCurve2 = ShapeHelper.GetLineSegmentFragmentFromCurve(curveTool_1, bool0: true);
            return IsSharpCorner(lineSegmentFragmentFromCurve, lineSegmentFragmentFromCurve2);
        }

        private static bool IsCuttingShape(IDrawObject idrawObject_0)
        {
            return idrawObject_0.OperationMode.Mode is CommonEnums.EOperationMode.Cutting or CommonEnums.EOperationMode.CommonCutConsider;
        }

        public static List<List<IDrawObject>> GetLoops(CloseShapeTool closeShapeTool0)
        {
            return GetLoops(closeShapeTool0.CloseShapeParam.DrawingObjects);
        }

        public static List<List<IDrawObject>> GetLoops(IReadOnlyList<IDrawObject> list0)
        {
            List<List<IDrawObject>> list = [];
            List<IDrawObject> list2 = [];
            ArgumentNullException.ThrowIfNull(list0);
            foreach (IDrawObject item in list0)
            {
                if (item.OperationMode.Mode == CommonEnums.EOperationMode.Loop)
                {
                    list2.Add(item);
                }
                else if (list2.Count > 0)
                {
                    list.Add([.. list2]);
                    list2.Clear();
                }
            }
            if (list2.Count > 0)
            {
                list.Add([.. list2]);
                list2.Clear();
            }
            return list;
        }

        public static List<IDrawObject> GetLoop(IReadOnlyList<IDrawObject> list0, string? string0)
        {
            return [.. list0.Where(idrawObject_0 => idrawObject_0.OperationMode.Mode == CommonEnums.EOperationMode.Loop && idrawObject_0.LoopId == string0)];
        }

        public static List<List<IDrawObject>>? GetConnectedLoops(IReadOnlyList<List<IDrawObject>>? list0, IDrawObject idrawObject0)
        {
            if (list0 == null)
            {
                return null;
            }
            List<List<IDrawObject>> list = [];
            foreach (List<IDrawObject> item in list0)
            {
                IDrawObject idrawObject_1 = item.First();
                bool flag;
                if (!(flag = ShapeHelper.IsObjectsConnected(idrawObject0, idrawObject_1, CommonConstants.MeetTolerance)))
                {
                    IDrawObject idrawObject_2 = item.Last();
                    flag = ShapeHelper.IsObjectsConnected(idrawObject0, idrawObject_2, CommonConstants.MeetTolerance);
                }
                if (flag)
                {
                    list.Add(item);
                }
            }
            return list;
        }

        public static List<IDrawObject>? GetClickedLoop(CamCanvas? wpfcamCanvas0, IReadOnlyList<List<IDrawObject>> list0, UnitPoint unitPoint0)
        {
            if (wpfcamCanvas0 == null)
            {
                return null;
            }
            if (list0 != null && list0.Count != 0)
            {
                double num = wpfcamCanvas0.CoOrdinateSys.GetHitWidth() / 2.0;
                foreach (List<IDrawObject> item in list0)
                {
                    List<IDrawObject> list = [.. item];
                    if (!wpfcamCanvas0.ConfigurationSettings.CuttingOffset.EqualsInPrecision4(0.0) && list.Count == 5)
                    {
                        _ = list.Remove(list.First());
                        _ = list.Remove(list.Last());
                    }
                    CloseShapeTool? closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(list);
                    if (closeShapeTool != null && closeShapeTool.IsPointOnOrInside(unitPoint0, bool0: false, num))
                    {
                        return item;
                    }
                }
                return null;
            }
            return null;
        }

        private static List<LoopShapeGroup> CreateLoopShapeGroups(IReadOnlyList<CAMShapeTool>? list_0)
        {
            List<LoopShapeGroup> list = [];
            if (list_0 == null)
            {
                return list;
            }
            for (int i = 0; i < list_0.Count; i++)
            {
                list.Add(CreateLoopShapeGroup(list_0[i]));
            }
            return list;
        }

        private static LoopShapeGroup CreateLoopShapeGroup(CAMShapeTool camshapeTool_0)
        {
            LoopShapeGroup @class = new();
            List<LoopShapeState> list = GetLoopShapeStates(camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer());
            if (list != null && list.Count > 0)
            {
                @class.List_0.AddRange(list);
            }
            List<CloseShapeTool> closedShapeInnerObjects = camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects;
            for (int i = 0; i < closedShapeInnerObjects.Count; i++)
            {
                List<LoopShapeState> list2 = GetLoopShapeStates(closedShapeInnerObjects[i]);
                if (list2 != null && list2.Count > 0)
                {
                    @class.List_1.AddRange(list2);
                }
            }
            return @class;
        }

        private static List<LoopShapeState> GetLoopShapeStates(CloseShapeTool closeShapeTool_0)
        {
            List<LoopShapeState> list = [];
            if (BevelShapeHelper.HasBevelCloseShape(closeShapeTool_0, BevelCuttingType.Bottom))
            {
                if (BevelShapeHelper.IsBevelAppliedOnEdges(closeShapeTool_0))
                {
                    list.Add(new LoopShapeState
                    {
                        CloseShapeTool_0 = closeShapeTool_0.BottomBevelCloseShape,
                        Boolean_0 = true
                    });
                    list.Add(new LoopShapeState
                    {
                        CloseShapeTool_0 = closeShapeTool_0,
                        Boolean_0 = false
                    });
                }
                else
                {
                    list.Add(new LoopShapeState
                    {
                        CloseShapeTool_0 = closeShapeTool_0.BottomBevelCloseShape,
                        Boolean_0 = false
                    });
                }
            }
            else
            {
                list.Add(new LoopShapeState
                {
                    CloseShapeTool_0 = closeShapeTool_0,
                    Boolean_0 = false
                });
            }
            return list;
        }

        public static bool IsToolPathExist(CamCanvas? wpfcamCanvas0)
        {
            if (wpfcamCanvas0 == null)
            {
                return false;
            }
            List<CAMShapeTool> list_ = [.. wpfcamCanvas0.DataModel.SelectedObjects.Where(idrawObject_0 => idrawObject_0.ObjectType != CommonEnums.EShape.Dimension).OfType<CAMShapeTool>()];
            return IsToolPathExist(list_, wpfcamCanvas0.ToolPath);
        }

        public static bool IsToolPathExist(IReadOnlyList<CAMShapeTool>? list0, ToolPath toolPath0)
        {
            if (list0 == null)
            {
                return false;
            }
            foreach (CAMShapeTool item in list0)
            {
                CloseShapeTool closedShapeOuterLayer = item.CAMShapeParam.RequireClosedShapeOuterLayer();
                if (LeadHelper.HasVaryingBevelSideHeight(closedShapeOuterLayer))
                {
                    ArgumentNullException.ThrowIfNull(toolPath0);
                    if (toolPath0.FindLeadPointIndexByCloseShapeID(closedShapeOuterLayer.Id, BevelCuttingType.Side) != -1)
                    {
                        return true;
                    }
                    continue;
                }
                ArgumentNullException.ThrowIfNull(toolPath0);
                int num = toolPath0.FindLeadPointIndexByCloseShapeID(closedShapeOuterLayer.Id, BevelCuttingType.Side);
                if (num == -1)
                {
                    if (!BevelShapeHelper.HasBevelCloseShape(closedShapeOuterLayer, BevelCuttingType.Top) || toolPath0.FindLeadPointIndexByCloseShapeID((closedShapeOuterLayer.TopBevelCloseShape ?? throw new UnreachableException("TopBevelCloseShape has no value.")).Id, BevelCuttingType.Top) == -1)
                    {
                        if (BevelShapeHelper.HasBevelCloseShape(closedShapeOuterLayer, BevelCuttingType.Bottom) && toolPath0.FindLeadPointIndexByCloseShapeID((closedShapeOuterLayer.BottomBevelCloseShape ?? throw new UnreachableException("BottomBevelCloseShape has no value.")).Id, BevelCuttingType.Bottom) != -1)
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

        public static bool HasLoops(CloseShapeTool closeShapeTool0)
        {
            ArgumentNullException.ThrowIfNull(closeShapeTool0);
            return HasLoops(closeShapeTool0.CloseShapeParam.DrawingObjects);
        }

        public static bool HasLoops(IReadOnlyList<IDrawObject> list0)
        {
            return list0.OfType<LineTool>().Any(lineTool_0 => lineTool_0.OperationMode.Mode == CommonEnums.EOperationMode.Loop);
        }

        public static bool CanDeleteLoopsFromCloseShape(CloseShapeTool? closeShapeTool0)
        {
            return closeShapeTool0 != null && closeShapeTool0.IsOuterShape && HasLoops(closeShapeTool0);
        }

        public static bool CanDeleteLoopsFromLeadPoint(SelectedLeadPoint? selectedLeadPoint0)
        {
            if (selectedLeadPoint0?.OriginalLeadPoint.OriginalDrawObject is not CloseShapeTool { IsOuterShape: true })
            {
                return false;
            }

            LeadPoint? lead = LeadHelper.IsChildLeadContainer(selectedLeadPoint0.LeadPoint)
                ? selectedLeadPoint0.ChildLeadPoint
                : selectedLeadPoint0.LeadPoint;
            return lead != null && HasLoops(lead.DrawObjects);
        }

        public static bool CanGenerateLoopsOnBevel(CloseShapeTool closeShapeTool0, BevelCuttingType bevelCuttingType0)
        {
            if (!BevelShapeHelper.HasBevelCloseShape(closeShapeTool0, bevelCuttingType0))
            {
                return false;
            }
            bool flag;
            if (!(flag = BevelShapeHelper.IsBevelAppliedOnEdges(closeShapeTool0)))
            {
                flag = BevelShapeHelper.IsBevelExistOnEdgesOnly(closeShapeTool0, bevelCuttingType0);
            }
            return !flag || BevelShapeHelper.CanBevelEdgesMakeCloseShapeBasedOnObjectsConnection(closeShapeTool0, bevelCuttingType0);
        }

        public static bool CanModifyLoopsOfLeadPoint(SelectedLeadPoint? selectedLeadPoint0)
        {
            return CanDeleteLoopsFromLeadPoint(selectedLeadPoint0);
        }

        private static bool CanInsertLoopBetween(IDrawObject idrawObject_0, IDrawObject idrawObject_1)
        {
            return idrawObject_0 != null && idrawObject_1 != null && (!idrawObject_0.ShapeParam.IsReplacementObject || idrawObject_1.ShapeParam.IsReplacementObject) && (idrawObject_0.ShapeParam.IsReplacementObject || !idrawObject_1.ShapeParam.IsReplacementObject) && idrawObject_0 != idrawObject_1;
        }

        internal static void UpdateSelectedLeadDrawing(SelectedLeadPoint? selectedLeadPoint_0, CloseShapeTool? closeShapeTool_0)
        {
            if (selectedLeadPoint_0 == null || closeShapeTool_0 == null)
            {
                return;
            }

            LeadPoint parent = selectedLeadPoint_0.LeadPoint;
            List<IDrawObject> edges = closeShapeTool_0.CloseShapeParam.DrawingObjects;
            if (!LeadHelper.IsChildLeadContainer(parent))
            {
                ReplaceLeadDrawing(parent, edges);
                return;
            }

            LeadPoint? child = selectedLeadPoint_0.ChildLeadPoint;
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

        internal static void UpdateLeadDrawing(LeadPoint? leadPoint_0, CloseShapeTool closeShapeTool_0, BevelCuttingType bevelCuttingType_0, bool bool_0 = true)
        {
            if (leadPoint_0 == null)
            {
                return;
            }

            List<IDrawObject> edges = closeShapeTool_0.CloseShapeParam.DrawingObjects;
            if (bevelCuttingType_0 != BevelCuttingType.Side && bool_0 && edges.Count != 0)
            {
                if (leadPoint_0.OriginalDrawObject is not CloseShapeTool original)
                {
                    return;
                }
                bool usesCAxis = false;
                edges = CAxisHelper.CalculateCAxis(edges, bevelCuttingType_0, original.IsOuterShape,
                    leadPoint_0.CuttingDirection, ref usesCAxis);
            }
            ReplaceLeadDrawing(leadPoint_0, edges);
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

        internal static bool AreSelectedLeadLoopsAtLeadPoint(SelectedLeadPoint selectedLeadPoint_0, CloseShapeTool closeShapeTool_0)
        {
            return selectedLeadPoint_0 != null && closeShapeTool_0 != null && (selectedLeadPoint_0.LeadPoint is not BevelCloseShapeLeadPoint and not LastCutCloseShapeLeadPoint and not CutEdgeNotCutEdgeCloseShapeLeadPoint and not MicroJointCloseShapeLeadPoint ? AreAllLoopsAtLeadPoint(selectedLeadPoint_0.LeadPoint, closeShapeTool_0)
                    : AreAllLoopsAtLeadPoint(selectedLeadPoint_0.ChildLeadPoint, closeShapeTool_0));
        }

        internal static bool AreAllLoopsAtLeadPoint(LeadPoint? leadPoint_0, CloseShapeTool closeShapeTool_0)
        {
            if (leadPoint_0 != null && closeShapeTool_0 != null)
            {
                List<LoopDetails> loopDetails = LeadHelper.GetLoopDetails(closeShapeTool_0);
                if (loopDetails != null && loopDetails.Count != 0)
                {
                    foreach (LoopDetails item in loopDetails)
                    {
                        if (!IsLoopAtLeadPoint(item, leadPoint_0))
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

        internal static bool IsLoopAtLeadPoint(LoopDetails loopDetails_0, LeadPoint leadPoint_0)
        {
            if (loopDetails_0 != null && leadPoint_0 != null)
            {
                if (leadPoint_0.IsLiloPointOnShapeDifferent)
                {
                    if (loopDetails_0.MeetPoint.EqualsInPrecision4(leadPoint_0.LiPointOnShape))
                    {
                        return false;
                    }
                    if (loopDetails_0.MeetPoint.EqualsInPrecision4(leadPoint_0.LoPointOnShape))
                    {
                        return false;
                    }
                }
                else if (loopDetails_0.MeetPoint.EqualsInPrecision4(leadPoint_0.LiloPointOnShape))
                {
                    return false;
                }
                return true;
            }
            return false;
        }

        internal static void RebuildChildLeadLoops(LeadPoint? leadPoint_0)
        {
            if (leadPoint_0 == null)
            {
                return;
            }
            if (leadPoint_0 is MicroJointCloseShapeLeadPoint microJointCloseShapeLeadPoint)
            {
                if (microJointCloseShapeLeadPoint.MicroJointLeadPoints != null && microJointCloseShapeLeadPoint.MicroJointLeadPoints.Count != 0)
                {
                    CloseShapeTool? closeShapeTool_ = MicroJointHelper.Smethod5(microJointCloseShapeLeadPoint, bool_0: true);
                    ApplyLoopsToChildLeads(closeShapeTool_, [.. microJointCloseShapeLeadPoint.MicroJointLeadPoints.Cast<LeadPoint>()]);
                }
            }
            else if (leadPoint_0 is CutEdgeNotCutEdgeCloseShapeLeadPoint cutEdgeNotCutEdgeCloseShapeLeadPoint)
            {
                if (cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints != null && cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints.Count != 0)
                {
                    CloseShapeTool? closeShapeTool_2 = CutEdgeNotCutEdgeHelper.ToCloseShape(cutEdgeNotCutEdgeCloseShapeLeadPoint);
                    ApplyLoopsToChildLeads(closeShapeTool_2, [.. cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints.Cast<LeadPoint>()]);
                }
            }
        }

        private static void ApplyLoopsToChildLeads(CloseShapeTool? closeShapeTool_0, List<LeadPoint> list_0)
        {
            if (closeShapeTool_0 == null || !HasLoops(closeShapeTool_0))
            {
                return;
            }
            if (DeleteLoopsAutomatic(closeShapeTool_0) && BevelShapeHelper.HasBevelParameters(closeShapeTool_0))
            {
                GeneratedCurveAddRemoveHelper.RemoveReplaceGeneratedCurves(closeShapeTool_0);
            }
            foreach (LeadPoint item3 in list_0)
            {
                if (!HasLoops(item3.DrawObjects) || item3.Clone() is not LeadPoint leadPoint)
                {
                    continue;
                }
                List<List<IDrawObject>> loops = GetLoops(leadPoint.DrawObjects);
                if (loops == null || loops.Count == 0)
                {
                    continue;
                }
                bool flag = false;
                foreach (List<IDrawObject> item4 in loops)
                {
                    List<IDrawObject> list_1 = item4.CloneWithSameId();
                    CloseShapeTool? closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(list_1);
                    if (closeShapeTool is null)
                    {
                        continue;
                    }
                    if (item4.Count > 3)
                    {
                        IDrawObject item = closeShapeTool.CloseShapeParam.DrawingObjects.First();
                        IDrawObject item2 = closeShapeTool.CloseShapeParam.DrawingObjects.Last();
                        _ = closeShapeTool.CloseShapeParam.DrawingObjects.Remove(item);
                        _ = closeShapeTool.CloseShapeParam.DrawingObjects.Remove(item2);
                    }
                    List<CloseShapeTool> list = [closeShapeTool_0];
                    if (!IsInsideOrIntersecting(list, closeShapeTool) || closeShapeTool_0.Clone() is not CloseShapeTool closeShapeTool2)
                    {
                        continue;
                    }
                    closeShapeTool2.CloseShapeParam.DrawingObjects.Clear();
                    closeShapeTool2.CloseShapeParam.DrawingObjects.AddRange(leadPoint.DrawObjects);
                    if (DeleteLoopsManually(leadPoint.Type, closeShapeTool2, item4))
                    {
                        if (BevelShapeHelper.HasBevelParameters(closeShapeTool2))
                        {
                            GeneratedCurveAddRemoveHelper.RemoveReplaceGeneratedCurves(closeShapeTool2);
                        }
                        UpdateLeadDrawing(leadPoint, closeShapeTool2, leadPoint.Type);
                        flag = true;
                    }
                }
                if (flag)
                {
                    item3.DrawObjects.Clear();
                    item3.DrawObjects.AddRange(leadPoint.DrawObjects);
                }
            }
        }

        public static void RemoveIntersectingLoops(CamCanvas wpfcamCanvas0, List<CAMShapeTool> list0)
        {
            ArgumentNullException.ThrowIfNull(wpfcamCanvas0);
            if (wpfcamCanvas0.ToolPath.Count <= 1)
            {
                return;
            }
            IEnumerable<CAMShapeTool> camShapes = wpfcamCanvas0.GetCamShapes();
            if (camShapes.Count() == 1)
            {
                return;
            }
            ArgumentNullException.ThrowIfNull(list0);
            using List<CAMShapeTool>.Enumerator enumerator = list0.GetEnumerator();
            while (enumerator.MoveNext())
            {
                Func<CAMShapeTool, bool>? func = null;
                CAMShapeTool camshapeTool_0 = enumerator.Current;
                func = cAMShapeTool => cAMShapeTool.UniqueID != camshapeTool_0.UniqueID;
                List<CAMShapeTool> list = [.. camShapes.Where(func)];
                if (list.Count == 0)
                {
                    continue;
                }
                List<LeadPoint>? list2 = GetShapeLeadPoints(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer);
                if (list2 == null)
                {
                    continue;
                }
                foreach (CAMShapeTool item in list)
                {
                    if (camshapeTool_0.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId && item.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId && camshapeTool_0.CommoncutGroupId == item.CommoncutGroupId)
                    {
                        continue;
                    }
                    List<LeadPoint>? list3 = GetShapeLeadPoints(item.CAMShapeParam.ClosedShapeOuterLayer);
                    if (list3 == null)
                    {
                        List<CAMShapeTool> list4 = [item];
                        List<LoopShapeGroup> list5 = CreateLoopShapeGroups(list4);
                        if (list5.Count != 0)
                        {
                            RemoveCollidingLoops(list2, list5);
                        }
                    }
                    else
                    {
                        CopyLoopsBetweenLeadGroups(list2, list3);
                    }
                }
            }
        }

        private static void CopyLoopsBetweenLeadGroups(List<LeadPoint> list_0, List<LeadPoint> list_1)
        {
            foreach (LeadPoint item in list_0)
            {
                List<LeadPoint>? list = GetChildLeadPoints(item);
                if (list == null)
                {
                    continue;
                }
                foreach (LeadPoint item2 in list)
                {
                    foreach (LeadPoint item3 in list_1)
                    {
                        List<LeadPoint>? list2 = GetChildLeadPoints(item3);
                        if (list2 == null)
                        {
                            continue;
                        }
                        foreach (LeadPoint item4 in list2)
                        {
                            CopyLoopsBetweenLeads(item2, item4);
                        }
                    }
                }
            }
        }

        private static void CopyLoopsBetweenLeads(LeadPoint leadPoint_0, LeadPoint leadPoint_1)
        {
            if (leadPoint_0 == null || leadPoint_1 == null)
            {
                return;
            }
            CloseShapeTool? closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(leadPoint_0.DrawObjects.CloneWithSameId());
            if (closeShapeTool == null)
            {
                return;
            }
            CloseShapeTool? closeShapeTool2 = CloseShapeTool.CreateCloseShapeFromShapes(leadPoint_1.DrawObjects.CloneWithSameId());
            if (closeShapeTool2 == null || !HasLoops(closeShapeTool))
            {
                return;
            }
            List<List<IDrawObject>> loops = GetLoops(closeShapeTool);
            foreach (List<IDrawObject> item3 in loops)
            {
                if (item3.Count < 3)
                {
                    continue;
                }
                CloseShapeTool closeShapeTool3 = CloseShapeTool.CreateCloseShapeFromShapes(item3.CloneWithSameId())
                    ?? throw new InvalidOperationException("A non-empty loop must produce a close shape.");
                if (item3.Count > 3)
                {
                    IDrawObject item = closeShapeTool3.CloseShapeParam.DrawingObjects.First();
                    IDrawObject item2 = closeShapeTool3.CloseShapeParam.DrawingObjects.Last();
                    _ = closeShapeTool3.CloseShapeParam.DrawingObjects.Remove(item);
                    _ = closeShapeTool3.CloseShapeParam.DrawingObjects.Remove(item2);
                }
                List<CloseShapeTool> list = [closeShapeTool2];
                if (IsInsideOrIntersecting(list, closeShapeTool3) && DeleteLoopsManually(leadPoint_0.Type, closeShapeTool, item3))
                {
                    if (BevelShapeHelper.HasBevelParameters(closeShapeTool))
                    {
                        GeneratedCurveAddRemoveHelper.RemoveReplaceGeneratedCurves(closeShapeTool);
                    }
                    UpdateLeadDrawing(leadPoint_0, closeShapeTool, leadPoint_0.Type);
                }
            }
        }

        private static void RemoveCollidingLoops(List<LeadPoint> list_0, List<LoopShapeGroup> list_1)
        {
            foreach (LeadPoint item in list_0)
            {
                List<LeadPoint>? list = GetChildLeadPoints(item);
                if (list == null)
                {
                    continue;
                }
                foreach (LeadPoint item2 in list)
                {
                    RemoveCollidingLoopsFromLead(item2, list_1);
                }
            }
        }

        private static void RemoveCollidingLoopsFromLead(LeadPoint leadPoint_0, List<LoopShapeGroup> list_0)
        {
            if (leadPoint_0 == null || list_0 == null)
            {
                return;
            }
            CloseShapeTool? closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(leadPoint_0.DrawObjects.CloneWithSameId());
            if (closeShapeTool == null || !HasLoops(closeShapeTool))
            {
                return;
            }
            List<List<IDrawObject>> loops = GetLoops(closeShapeTool);
            foreach (List<IDrawObject> item3 in loops)
            {
                if (item3.Count < 3)
                {
                    continue;
                }
                CloseShapeTool closeShapeTool2 = CloseShapeTool.CreateCloseShapeFromShapes(item3.CloneWithSameId())
                    ?? throw new InvalidOperationException("A non-empty loop must produce a close shape.");
                if (item3.Count > 3)
                {
                    IDrawObject item = closeShapeTool2.CloseShapeParam.DrawingObjects.First();
                    IDrawObject item2 = closeShapeTool2.CloseShapeParam.DrawingObjects.Last();
                    _ = closeShapeTool2.CloseShapeParam.DrawingObjects.Remove(item);
                    _ = closeShapeTool2.CloseShapeParam.DrawingObjects.Remove(item2);
                }
                if (IsCollidingWithLoopShapes(list_0, closeShapeTool2) && DeleteLoopsManually(leadPoint_0.Type, closeShapeTool, item3))
                {
                    if (BevelShapeHelper.HasBevelParameters(closeShapeTool))
                    {
                        GeneratedCurveAddRemoveHelper.RemoveReplaceGeneratedCurves(closeShapeTool);
                    }
                    UpdateLeadDrawing(leadPoint_0, closeShapeTool, leadPoint_0.Type);
                }
            }
        }

        private static List<LeadPoint>? GetShapeLeadPoints(CloseShapeTool? closeShapeTool_0)
        {
            if (closeShapeTool_0 == null)
            {
                return null;
            }
            LeadPoint? leadPoint = null;
            if (closeShapeTool_0.BottomBevelCloseShape != null)
            {
                leadPoint = closeShapeTool_0.BottomBevelCloseShape.LeadPoint;
            }
            LeadPoint? leadPoint2 = closeShapeTool_0.LeadPoint;
            if (leadPoint2 == null && leadPoint == null)
            {
                return null;
            }
            List<LeadPoint> list = [];
            if (leadPoint != null)
            {
                list.Add(leadPoint);
            }
            if (leadPoint2 != null)
            {
                list.Add(leadPoint2);
            }
            return list;
        }

        private static List<LeadPoint>? GetChildLeadPoints(LeadPoint? leadPoint_0)
        {
            if (leadPoint_0 == null)
            {
                return null;
            }
            List<LeadPoint> list = [];
            if (leadPoint_0 is MicroJointCloseShapeLeadPoint microJointCloseShapeLeadPoint)
            {
                list.AddRange(microJointCloseShapeLeadPoint.MicroJointLeadPoints);
            }
            else if (leadPoint_0 is AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint)
            {
                list.AddRange(autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints);
            }
            else if (leadPoint_0 is BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint)
            {
                list.AddRange(bevelCloseShapeLeadPoint.BevelLeadPoints);
            }
            else if (leadPoint_0 is LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint)
            {
                list.AddRange(lastCutCloseShapeLeadPoint.LastCutEdgeLeadPoints);
            }
            else if (leadPoint_0 is CutEdgeNotCutEdgeCloseShapeLeadPoint cutEdgeNotCutEdgeCloseShapeLeadPoint)
            {
                list.AddRange(cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints);
            }
            else
            {
                list.Add(leadPoint_0);
            }
            return list;
        }

        public static bool ModifyLoopSize(List<IDrawObject>? list0, UnitPoint unitPoint0)
        {
            if (list0 == null)
            {
                return false;
            }
            IDrawObject? middleLoopObject = GetMiddleLoopObject(list0);
            return middleLoopObject != null && IsPointOnOuterSideOfCorner(list0, middleLoopObject, unitPoint0);
        }

        private static bool IsPointOnOuterSideOfCorner(List<IDrawObject> list_0, IDrawObject idrawObject_0, UnitPoint unitPoint_0)
        {
            if (idrawObject_0 is not (LineTool or CurveTool or ArcTool)
                || ShapeHelper.GetPreviousNonLoopShape(idrawObject_0, list_0, bool_0: false) is not LineTool lineTool
                || ShapeHelper.GetNextNonLoopShape(idrawObject_0, list_0, bool_0: false) is not LineTool lineTool2)
            {
                return false;
            }
            LineTool? middleLine = idrawObject_0 as LineTool;
            double num = LineHelper.GetAngleBetweenLines(lineTool, lineTool2) / 2.0;
            double num2 = lineTool.LineParam.Angle + num;
            double num3 = LineHelper.LineAngle(lineTool.LineParam.StartPoint, unitPoint_0);
            if (!LineHelper.IsAngleInBetween(num3, num2 - 90.0, num2 + 90.0))
            {
                return false;
            }
            UnitPoint p = HitUtil.LineEndpointFloating(lineTool.LineParam.StartPoint, ConversionHelper.DegressToRadians(num2), CommonConstants.MMScan, bool0: false);
            LineTool line = LineTool.GetLine(new LineParameter(lineTool.LineParam.StartPoint, p));
            bool flag2;
            double num4 = (flag2 = num3 < num2) ? (line.LineParam.Angle + 180.0 + 90.0) : (line.LineParam.Angle + 180.0 - 90.0);
            UnitPoint p2 = HitUtil.LineEndpointFloating(unitPoint_0, ConversionHelper.DegressToRadians(num4), CommonConstants.MMScan, bool0: false);
            LineTool line2 = LineTool.GetLine(new LineParameter(unitPoint_0, p2));
            UnitPoint unitPoint = LineHelper.LinesIntersectPoint(line.LineParam.StartPoint, line.LineParam.EndPoint, line2.LineParam.StartPoint, line2.LineParam.EndPoint, bool0: true, bool1: true);
            if (unitPoint == UnitPoint.Empty)
            {
                return false;
            }
            double num5 = 90.0;
            if (middleLine == null)
            {
                num5 = 180.0 - Math.Abs(90.0 + num);
            }
            double num6 = flag2 ? (line.LineParam.Angle + 180.0 + num5) : (line.LineParam.Angle + 180.0 - num5);
            UnitPoint p3 = HitUtil.LineEndpointFloating(unitPoint, ConversionHelper.DegressToRadians(num6), CommonConstants.MMScan, bool0: false);
            LineTool line3 = LineTool.GetLine(new LineParameter(unitPoint, p3));
            LineTool lineTool3 = flag2 ? lineTool : lineTool2;
            UnitPoint unitPoint2 = LineHelper.LinesIntersectPoint(lineTool3.LineParam.StartPoint, lineTool3.LineParam.EndPoint, line3.LineParam.StartPoint, line3.LineParam.EndPoint, bool0: true, bool1: true);
            if (unitPoint2 == UnitPoint.Empty)
            {
                return false;
            }
            double num7 = PointHelper.Distance(unitPoint, unitPoint2);
            if (middleLine != null)
            {
                double num8 = num7 / Math.Sin(ConversionHelper.DegressToRadians(num));
                if (num8 < double_1)
                {
                    return false;
                }
            }
            else if (num7 < double_2)
            {
                return false;
            }
            if (middleLine != null)
            {
                UnitPoint unitPoint3 = HitUtil.LineEndpointFloating(unitPoint, ConversionHelper.DegressToRadians(num6 + 180.0), num7, bool0: false);
                if (flag2)
                {
                    middleLine.LineParam.StartPoint = unitPoint2;
                    middleLine.LineParam.EndPoint = unitPoint3;
                }
                else
                {
                    middleLine.LineParam.StartPoint = unitPoint3;
                    middleLine.LineParam.EndPoint = unitPoint2;
                }
                lineTool.LineParam.EndPoint = middleLine.LineParam.StartPoint;
                lineTool2.LineParam.StartPoint = middleLine.LineParam.EndPoint;
            }
            else if (idrawObject_0 is CurveTool curveTool)
            {
                curveTool.CurveParam.CenterPoint = unitPoint;
                curveTool.CurveParam.Radius = num7;
                lineTool.LineParam.EndPoint = curveTool.CurveParam.StartPoint;
                lineTool2.LineParam.StartPoint = curveTool.CurveParam.EndPoint;
            }
            else if (idrawObject_0 is ArcTool arcTool)
            {
                double startAngle = arcTool.ArcParam.StartAngle;
                double endAngle = arcTool.ArcParam.EndAngle;
                CommonEnums.EArc3PDirection direction = arcTool.ArcParam.Direction;
                arcTool.ArcParam.CenterPoint = unitPoint;
                arcTool.ArcParam.Radius = num7;
                arcTool.ArcParam.StartAngle = startAngle;
                arcTool.ArcParam.EndAngle = endAngle;
                arcTool.ArcParam.Direction = direction;
                lineTool.LineParam.EndPoint = arcTool.ArcParam.StartPoint;
                lineTool2.LineParam.StartPoint = arcTool.ArcParam.EndPoint;
            }
            return true;
        }

        public static void ModifyLoopBasedOnAnotherLoop(List<IDrawObject> list0, List<IDrawObject> list1)
        {
            if (list0 == null || list1 == null)
            {
                return;
            }
            IDrawObject? middleLoopObject = GetMiddleLoopObject(list0);
            IDrawObject? middleLoopObject2 = GetMiddleLoopObject(list1);
            if (middleLoopObject == null || middleLoopObject2 == null)
            {
                return;
            }
            IDrawObject? drawObject = ShapeHelper.GetPreviousNonLoopShape(middleLoopObject, list0, bool_0: false);
            IDrawObject? drawObject2 = ShapeHelper.GetNextNonLoopShape(middleLoopObject, list0, bool_0: false);
            if (drawObject == null || drawObject2 == null)
            {
                return;
            }
            IDrawObject? drawObject3 = ShapeHelper.GetPreviousNonLoopShape(middleLoopObject2, list1, bool_0: false);
            IDrawObject? drawObject4 = ShapeHelper.GetNextNonLoopShape(middleLoopObject2, list1, bool_0: false);
            if (drawObject3 != null && drawObject4 != null)
            {
                if (middleLoopObject.ObjectType == middleLoopObject2.ObjectType)
                {
                    middleLoopObject2.ShapeParam = middleLoopObject.ShapeParam.CloneParameter();
                }
                else if (middleLoopObject.ObjectType == CommonEnums.EShape.Arc && middleLoopObject2.ObjectType == CommonEnums.EShape.Curve)
                {
                    CurveTool curveTool = ArcHelper.ConvertArcToCurve((ArcTool)middleLoopObject);
                    middleLoopObject2.ShapeParam = curveTool.ShapeParam.CloneParameter();
                }
                else if (middleLoopObject.ObjectType == CommonEnums.EShape.Curve && middleLoopObject2.ObjectType == CommonEnums.EShape.Arc)
                {
                    ArcTool arcTool = ArcHelper.ConvertCurveToArc((CurveTool)middleLoopObject);
                    middleLoopObject2.ShapeParam = arcTool.ShapeParam.CloneParameter();
                }
                drawObject3.ShapeParam = drawObject.ShapeParam.CloneParameter();
                drawObject4.ShapeParam = drawObject2.ShapeParam.CloneParameter();
            }
        }

        public static List<IDrawObject>? GetMiddleLoopObjects(IReadOnlyList<IDrawObject> list0)
        {
            if (list0 != null && list0.Count != 0)
            {
                if (!HasLoops(list0))
                {
                    return null;
                }
                List<List<IDrawObject>> loops = GetLoops(list0);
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

        public static IDrawObject? GetMiddleLoopObject(IReadOnlyList<IDrawObject>? list0)
        {
            return list0?.Count switch
            {
                3 => list0[1],
                5 => list0[2],
                _ => null
            };
        }

        public static bool IsValidLoop(CamCanvas wpfcamCanvas0, CAMShapeTool? camshapeTool0, CloseShapeTool? closeShapeTool0, IReadOnlyList<IDrawObject> list0)
        {
            if (list0 != null && camshapeTool0 != null)
            {
                CloseShapeTool? closeShapeTool_1 = CloseShapeTool.CreateCloseShapeFromShapes(list0.CloneWithSameId());
                if (closeShapeTool_1 is null)
                {
                    return false;
                }
                if (list0.Count > 3)
                {
                    IDrawObject item = closeShapeTool_1.CloseShapeParam.DrawingObjects.First();
                    IDrawObject item2 = closeShapeTool_1.CloseShapeParam.DrawingObjects.Last();
                    _ = closeShapeTool_1.CloseShapeParam.DrawingObjects.Remove(item);
                    _ = closeShapeTool_1.CloseShapeParam.DrawingObjects.Remove(item2);
                }
                RectangleLight rectangleLight_ = CanvasCommandHelper.SetSheetRectange(wpfcamCanvas0);
                List<CloseShapeTool> list = [closeShapeTool_1];
                RectangleLight boundingRectangleLightCachedIncludingBevel = RectangleHelper.GetBoundingRectangleLightCachedIncludingBevel(list);
                if (!Utils.IsInsideSheet(boundingRectangleLightCachedIncludingBevel, rectangleLight_))
                {
                    return false;
                }
                ArgumentNullException.ThrowIfNull(closeShapeTool0);
                List<IDrawObject> list2 = closeShapeTool0.CloseShapeParam.DrawingObjects.CloneWithSameId();
                _ = list2.RemoveAll(idrawObject_0 => closeShapeTool_1.CloseShapeParam.DrawingObjects.Any(drawObject => drawObject.FamilyId == idrawObject_0.FamilyId));
                CloseShapeTool? item3 = CloseShapeTool.CreateCloseShapeFromShapes(list2);
                if (item3 is null)
                {
                    return false;
                }
                List<CloseShapeTool> list3 = [item3];
                if (IsInsideOrIntersecting(list3, closeShapeTool_1))
                {
                    return false;
                }
                _ = wpfcamCanvas0.GetCamShapes();
                List<CAMShapeTool> list4 = [.. from cAMShapeTool in wpfcamCanvas0.GetCamShapes()
                                            where cAMShapeTool.UniqueID != camshapeTool0.UniqueID
                                            select cAMShapeTool];
                if (list4 != null && list4.Count > 0)
                {
                    foreach (CAMShapeTool item4 in list4)
                    {
                        List<LeadPoint>? list5 = GetShapeLeadPoints(item4.CAMShapeParam.ClosedShapeOuterLayer);
                        if (list5 == null)
                        {
                            List<CAMShapeTool> list6 = [item4];
                            List<LoopShapeGroup> list7 = CreateLoopShapeGroups(list6);
                            if (list7.Count != 0 && IsCollidingWithLoopShapes(list7, closeShapeTool_1))
                            {
                                return false;
                            }
                            continue;
                        }
                        foreach (LeadPoint item5 in list5)
                        {
                            List<LeadPoint>? list8 = GetChildLeadPoints(item5);
                            if (list8 == null)
                            {
                                continue;
                            }
                            foreach (LeadPoint item6 in list8)
                            {
                                _ = item6;
                                CloseShapeTool? closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(item5.DrawObjects.CloneWithSameId());
                                if (closeShapeTool != null)
                                {
                                    List<CloseShapeTool> list9 = [closeShapeTool];
                                    if (IsInsideOrIntersecting(list9, closeShapeTool_1))
                                    {
                                        return false;
                                    }
                                }
                            }
                        }
                    }
                }
                closeShapeTool0.SetBoundingBox();
                return true;
            }
            return false;
        }

        public static bool IsValidLoop(CamCanvas wpfcamCanvas0, CAMShapeTool? camshapeTool0, SelectedLeadPoint? selectedLeadPoint0, IReadOnlyList<IDrawObject> list0)
        {
            ArgumentNullException.ThrowIfNull(selectedLeadPoint0);
            BevelCuttingType bevelCuttingType_ = (selectedLeadPoint0.ChildLeadPoint == null) ? selectedLeadPoint0.LeadPoint.Type : selectedLeadPoint0.ChildLeadPoint.Type;
            if (selectedLeadPoint0.LeadPoint is BevelCloseShapeLeadPoint)
            {
                BevelCloseShapeLeadPoint? bevelCloseShapeLeadPoint = selectedLeadPoint0.LeadPoint as BevelCloseShapeLeadPoint;
                bool flag;
                if (!(flag = BevelShapeHelper.IsBevelAppliedOnEdges((bevelCloseShapeLeadPoint ?? throw new UnreachableException("bevelCloseShapeLeadPoint has no value.")).OriginalSideCloseShape)))
                {
                    flag = BevelShapeHelper.IsBevelExistOnEdgesOnly(bevelCloseShapeLeadPoint.OriginalSideCloseShape, bevelCuttingType_);
                }
                if (flag)
                {
                    return true;
                }
            }
            CloseShapeTool? closeShapeTool_ = LeadHelper.GetBevelContour(selectedLeadPoint0.LeadPoint, bevelCuttingType_);
            camshapeTool0 ??= selectedLeadPoint0.LeadPoint.CamShape;
            return IsValidLoop(wpfcamCanvas0, camshapeTool0, closeShapeTool_, list0);
        }

        public static LoopSetting? GetLoopSetting(IReadOnlyList<IDrawObject>? list0)
        {
            return (list0, GetMiddleLoopObject(list0)) switch
            {
                (_, ArcTool arc) => new LoopSetting { IsArc = true, Radius = arc.ArcParam.Radius },
                (_, CurveTool curve) => new LoopSetting { IsArc = true, Radius = curve.CurveParam.Radius },
                ([LineTool first, ..], LineTool) => new LoopSetting { IsArc = false, Radius = first.LineParam.Length },
                _ => null
            };
        }

        public static UnitPoint GetConnectionPoint(IReadOnlyList<IDrawObject>? list0)
        {
            return list0 != null && list0.Count >= 3
                ? list0.Count == 3
                    ? ShapeHelper.GetStartPoint(list0[0])
                    : list0.Count == 5 ? ShapeHelper.GetStartPoint(list0[1]) : UnitPoint.Empty
                : UnitPoint.Empty;
        }

        public static void DeleteLoopCollectionFromParentLeadPoint(LeadPoint? leadPoint0)
        {
            if (leadPoint0 == null)
            {
                return;
            }
            List<List<IDrawObject>> list = [];
            if (leadPoint0 is BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint)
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
                foreach (IDrawObject item2 in from idrawObject_0 in item.ToList()
                                              where idrawObject_0.OperationMode.Mode == CommonEnums.EOperationMode.Loop
                                              select idrawObject_0)
                {
                    _ = item.Remove(item2);
                }
            }
        }

    }
}
