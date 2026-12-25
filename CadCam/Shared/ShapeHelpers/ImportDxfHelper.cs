using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.CAM.Sheets;
using SteelsFab.CadCam.Shared.Canvases;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.DrawingDialogs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SteelsFab.Localization;
using MessageBoxButtons = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;
using MessageBoxResult = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxResult;
using SteelsFab.CadCam.CAM.Commands;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.Shared.ShapeHelpers
{
    internal static class ImportDxfHelper
    {
        public static List<CAMShapeTool> RetriveCamShapesFromFilePath(string path)
        {
            return RetriveCamShapesFromFilePath(path, reportInvalidFormat: true);
        }

        internal static List<CAMShapeTool> RetriveCamShapesFromFilePath(string path, bool reportInvalidFormat)
        {
            List<CAMShapeTool> camShapes = [];
            CAMShapeTool? cAMShapeTool = RetriveCamShapeFromFilePath(path, out List<IDrawObject> drawObjects, bool_0: true, reportInvalidFormat);
            if (cAMShapeTool == null)
            {
                return camShapes;
            }
            camShapes.Add(cAMShapeTool);
            if (cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer == null)
            {
                List<CAMShapeTool> list = RetriveCamShapesFromFilePath(drawObjects);
                if (list.Count > 0)
                {
                    _ = list.RemoveAll(camShape => camShape.BoundingBox.Height < CommonConstants.MMScan || camShape.BoundingBox.Width < CommonConstants.MMScan);
                    if (camShapes.Count == 0)
                    {
                        return camShapes;
                    }
                    list.ForEach(camShapes.Add);
                }
            }
            else if (cAMShapeTool.BoundingBox.Width < CommonConstants.MMScan || cAMShapeTool.BoundingBox.Height < CommonConstants.MMScan)
            {
                camShapes.Clear();
            }
            return camShapes;
        }

        private static CAMShapeTool? RetriveCamShapeFromFilePath(string data, out List<IDrawObject> drawObjects, bool bool_0,
            bool reportInvalidFormat)
        {
            List<IDrawObject> list = reportInvalidFormat
                ? StaticCanvas.OpenFile(data)
                : new DxfImportExport().Open(data, reportInvalidFormat: false);
            list = [.. list.FilterIdrawObjectsForInsertTool().Where(shape => shape.ObjectType is not
                (CommonEnums.EShape.MText or CommonEnums.EShape.Text or CommonEnums.EShape.Insert or CommonEnums.EShape.Dimension))];
            CAMShapeTool cAMShapeTool = new(drawObjects = CorrectContourCommand.CorrectShapesForCam(list), bool_0)
            {
                Data = data
            };
            if (cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer != null)
            {
                double toleranceValue = Configuration.GetConfiguration().ToleranceValue;
                double num = 0.1 * CommonConstants.MMScan;
                if (toleranceValue > num)
                {
                    CAMShapeTool cAMShapeTool3 = new(cAMShapeTool.GetDrawingObjects(), num, bool0: true)
                    {
                        Data = cAMShapeTool.Data,
                        DrawingFillColor = cAMShapeTool.DrawingFillColor
                    };
                    if (cAMShapeTool3.CAMShapeParam.ClosedShapeOuterLayer == null)
                    {
                        list = GetAutoCorrectDrawObjects(cAMShapeTool.GetDrawingObjects());
                        CAMShapeTool cAMShapeTool5 = new(list, toleranceValue, bool_0)
                        {
                            Data = data
                        };
                        return cAMShapeTool5;
                    }
                }
            }
            return cAMShapeTool;
        }

        public static List<CAMShapeTool> RetriveCamShapesFromFilePath(List<IDrawObject> drawObjects)
        {
            return GetCamShapes(drawObjects);
        }

        public static List<IDrawObject> GetAutoCorrectDrawObjects(List<IDrawObject> drawObjects)
        {
            List<IDrawObject>? list = ErrorDisplayCommand.CorrectObjectsForCloseshape(drawObjects, 0.001);
            return list != null && list.Count > 0 ? list : drawObjects;
        }

        public static List<CAMShapeTool> GetCamShapes(List<IDrawObject> drawObjects)
        {
            Configuration configuration = Configuration.GetConfiguration();
            List<CloseShapeTool> closedShape = CloseShapeTool.GetClosedShape(drawObjects, configuration.ToleranceValue, bool0: false, bool1: false);
            if (closedShape.Count == 0)
            {
                return [];
            }
            List<CloseShapeTool> openShapes = OpenShapeHelper.GetOpenShapes([.. drawObjects.Where(idrawObject_0 => idrawObject_0.OperationMode.Mode == CommonEnums.EOperationMode.OpenShape)]);
            List<CloseShapeTool> markingShapes = MarkingHelper.GetMarkingShapes([.. drawObjects.Where(idrawObject_0 => idrawObject_0.OperationMode.Mode == CommonEnums.EOperationMode.Marking)]);
            closedShape.AddRange(openShapes);
            closedShape.AddRange(markingShapes);
            List<CAMShapeTool> list = [];
            List<CloseShapeTool> list2 = [.. closedShape.OrderByDescending(closeShapeTool_0 => closeShapeTool_0.BoundingArea)];
            int num;
            for (num = 0; num < list2.Count; num++)
            {
                List<CloseShapeTool> list3 = [];
                CloseShapeTool closeShapeTool = list2[num];
                if (closeShapeTool.CloseShapeParam.DrawingObjects.Count == 1 && closeShapeTool.CloseShapeParam.DrawingObjects[0].ObjectType != CommonEnums.EShape.Circle && closeShapeTool.CloseShapeParam.DrawingObjects[0].ObjectType != CommonEnums.EShape.PolyLine)
                {
                    list2.RemoveAt(num);
                    num--;
                }
                else
                {
                    list3.Add(closeShapeTool);
                    for (int index = num + 1; index < list2.Count; index++)
                    {
                        CloseShapeTool closeShapeTool2 = list2[index];
                        if (closeShapeTool.CurrentLocation.IntersectsWith(closeShapeTool2.CurrentLocation) && (closeShapeTool.BoundingBox.Contains(closeShapeTool2.BoundingBox) || closeShapeTool2.BoundingBox.Contains(closeShapeTool.BoundingBox) || closeShapeTool2.OperationMode.Mode != CommonEnums.EOperationMode.Cutting))
                        {
                            list3.Add(closeShapeTool2);
                            list2.RemoveAt(index);
                            index--;
                        }
                    }
                    list2.RemoveAt(num);
                    num--;
                    if (list3.Count > 0)
                    {
                        List<CAMShapeTool> camShapes = GetCamShapes(list3.Where(closeShapeTool_0 => closeShapeTool_0.OperationMode.Mode == CommonEnums.EOperationMode.Cutting).ToList());
                        if (camShapes.Count > 0)
                        {
                            foreach (CAMShapeTool item in camShapes.OrderBy(camShape => camShape.BoundingArea))
                            {
                                List<CloseShapeTool> list4 = [.. list3.Where(closeShapeTool_0 => closeShapeTool_0.OperationMode.Mode == CommonEnums.EOperationMode.Marking)];
                                foreach (CloseShapeTool item2 in list4)
                                {
                                    if (item.BoundingBox.Contains(item2.BoundingBox))
                                    {
                                        _ = list3.Remove(item2);
                                        item.CAMShapeParam.MarkingShapes.Add(item2);
                                    }
                                }
                                List<CloseShapeTool> list5 = [.. list3.Where(closeShapeTool_0 => closeShapeTool_0.OperationMode.Mode == CommonEnums.EOperationMode.OpenShape)];
                                foreach (CloseShapeTool item3 in list5)
                                {
                                    if (item.BoundingBox.Contains(item3.BoundingBox))
                                    {
                                        _ = list3.Remove(item3);
                                        item.CAMShapeParam.OpenShapes.Add(item3);
                                    }
                                }
                                list.Add(item);
                            }
                            IEnumerable<CloseShapeTool> collection = list3.Where(closeShapeTool_0 => closeShapeTool_0.OperationMode.Mode == CommonEnums.EOperationMode.Marking);
                            IEnumerable<CloseShapeTool> collection2 = list3.Where(closeShapeTool_0 => closeShapeTool_0.OperationMode.Mode == CommonEnums.EOperationMode.OpenShape);
                            list.Last().CAMShapeParam.MarkingShapes.AddRange(collection);
                            list.Last().CAMShapeParam.OpenShapes.AddRange(collection2);
                        }
                    }
                }
            }
            return list;
        }

        public static List<CAMShapeTool> GetCamShapes(IReadOnlyList<CloseShapeTool> list0)
        {
            List<List<CloseShapeTool>> list = [];
            List<CloseShapeTool> list2 = [.. list0.OrderByDescending(closeShapeTool_0 => closeShapeTool_0.BoundingBox.Area())];
            while (list2.Count > 0)
            {
                CloseShapeTool closeShapeTool = list2[0];
                List<CloseShapeTool> list3 = [closeShapeTool];
                List<CloseShapeTool> list4 = list3;
                list2.RemoveAt(0);
                List<CloseShapeTool> list5 = [];
                for (int num = 0; num < list2.Count; num++)
                {
                    CloseShapeTool closeShapeTool2 = list2[num];
                    if (!closeShapeTool.IsPointInside(closeShapeTool2.CloseShapeParam.Points[0]))
                    {
                        list5.Add(closeShapeTool2);
                        continue;
                    }
                    list4.Add(closeShapeTool2);
                    list2.RemoveAt(num);
                    int num2;
                    for (num2 = 0; num2 < list2.Count; num2++)
                    {
                        CloseShapeTool closeShapeTool3 = list2[num2];
                        if (closeShapeTool2.IsPointInside(closeShapeTool3.CloseShapeParam.Points[0]))
                        {
                            list5.Add(closeShapeTool3);
                        }
                        else
                        {
                            list4.Add(closeShapeTool3);
                        }
                        list2.RemoveAt(num2);
                        num2--;
                    }
                    num--;
                }
                list.Add(list4);
                list2 = list5;
            }
            List<CAMShapeTool> camShapes = [];
            foreach (List<CloseShapeTool> item in list)
            {
                CAMShapeTool? cAMShapeTool = CAMShapeTool.CreateCAMShape([.. item.Where(closeShapeTool_0 => closeShapeTool_0.OperationMode.Mode == CommonEnums.EOperationMode.Cutting).SelectMany(closeShapeTool_0 => closeShapeTool_0.CloseShapeParam.DrawingObjects)]);
                if (cAMShapeTool != null)
                {
                    if (cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer != null)
                    {
                        camShapes.Add(cAMShapeTool);
                    }
                    continue;
                }
                return [];
            }
            return camShapes;
        }

        internal static Task<MessageBoxResult> ShowFailedToLoadDXFSheetAsync(Avalonia.Controls.Window owner)
        {
            return DialogHelper.ShowOwnedMessageAsync(owner, LocalizedText.Get("Wpf.ucoptiondialog.FailedToAddDXFSheet"),
                LocalizedText.Get("Wpf.ucoptiondialog.ImportDxf"), MessageBoxButtons.Ok, MessageBoxIcon.Warning);
        }

        public static bool IsObjectsIntersecting(IDrawObject firstDrawObject, IDrawObject secondDrawObject, ref UnitPoint unitPoint)
        {
            ArgumentNullException.ThrowIfNull(firstDrawObject);
            ArgumentNullException.ThrowIfNull(secondDrawObject);
            UnitPoint intersection = UnitPoint.Empty;
            UnitPoint otherIntersection = UnitPoint.Empty;
            UnitPoint circleIntersection = UnitPoint.Empty;
            UnitPoint otherCircleIntersection = UnitPoint.Empty;
            double tolerance = CommonConstants.IntersectionTestTolerance;

            int count = (firstDrawObject, secondDrawObject) switch
            {
                (LineTool { ObjectType: CommonEnums.EShape.Line } first, LineTool { ObjectType: CommonEnums.EShape.Line } second) =>
                    IntersectionHelper.LineLineIntersection(first.LineParam, second.LineParam, tolerance, ref intersection),
                (LineTool { ObjectType: CommonEnums.EShape.Line } line, CurveTool { ObjectType: CommonEnums.EShape.Curve } curve) =>
                    IntersectionHelper.CurveLineIntersection(curve.CurveParam, line.LineParam, tolerance, ref intersection, ref otherIntersection),
                (CurveTool { ObjectType: CommonEnums.EShape.Curve } curve, LineTool { ObjectType: CommonEnums.EShape.Line } line) =>
                    IntersectionHelper.CurveLineIntersection(curve.CurveParam, line.LineParam, tolerance, ref intersection, ref otherIntersection),
                (CurveTool { ObjectType: CommonEnums.EShape.Curve } first, CurveTool { ObjectType: CommonEnums.EShape.Curve } second) =>
                    IntersectionHelper.CurveCurveIntersection(first.CurveParam, second.CurveParam, tolerance, ref intersection, ref otherIntersection),
                (CircleTool { ObjectType: CommonEnums.EShape.Circle } circle, LineTool { ObjectType: CommonEnums.EShape.Line } line) =>
                    IntersectionHelper.CircleLineIntersection(circle.CircleParam, line.LineParam,
                        ref intersection, ref otherIntersection, ref circleIntersection, ref otherCircleIntersection),
                _ => 0
            };
            if (count <= 0)
            {
                return false;
            }

            unitPoint = intersection;
            return true;
        }

        private static void RemoveIntersection(ref List<IDrawObject> firstDrawObjects, ref List<IDrawObject> secondDrawObjects)
        {
            UnitPoint empty = UnitPoint.Empty;
            bool flag = false;
            ArgumentNullException.ThrowIfNull(secondDrawObjects);
            foreach (IDrawObject item in secondDrawObjects)
            {
                foreach (IDrawObject drawObject in firstDrawObjects)
                {
                    empty = UnitPoint.Empty;
                    if (item is LineTool { ObjectType: CommonEnums.EShape.Line } first && drawObject is LineTool { ObjectType: CommonEnums.EShape.Line } second)
                    {
                        CommonEnums.LineOverLapType lineOverLapType = LineHelper.IsLinesOverlapping(first.LineParam, second.LineParam);
                        if (lineOverLapType != CommonEnums.LineOverLapType.NoOverlap)
                        {
                            continue;
                        }
                    }
                    if (ShapeHelper.IsObjectsConnected(item, drawObject) || !IsObjectsIntersecting(item, drawObject, ref empty))
                    {
                        continue;
                    }
                    if (empty != UnitPoint.Empty)
                    {
                        if (empty.XWhole < 0.0)
                        {
                            empty.XWhole = Math.Abs(empty.XWhole);
                        }
                        if (empty.YWhole < 0.0)
                        {
                            empty.YWhole = Math.Abs(empty.YWhole);
                        }
                    }
                    List<IDrawObject> collection = ShapeHelper.SplitObject(empty, item);
                    List<IDrawObject> collection2 = ShapeHelper.SplitObject(empty, drawObject);
                    int num = secondDrawObjects.IndexOf(item);
                    int drawObjectIndex = firstDrawObjects.IndexOf(drawObject);
                    _ = secondDrawObjects.Remove(item);
                    secondDrawObjects.InsertRange(num, collection);
                    _ = firstDrawObjects.Remove(drawObject);
                    firstDrawObjects.InsertRange(drawObjectIndex, collection2);
                    num = ShapeHelper.GetNextIndex(num, secondDrawObjects.Count);
                    secondDrawObjects = ShapeHelper.ReOrderShapes(num, secondDrawObjects);
                    drawObjectIndex = ShapeHelper.GetNextIndex(drawObjectIndex, firstDrawObjects.Count);
                    firstDrawObjects = ShapeHelper.ReOrderShapes(drawObjectIndex, firstDrawObjects);
                    flag = true;
                    break;
                }
                if (flag)
                {
                    break;
                }
            }
            if (flag)
            {
                RemoveIntersection(ref firstDrawObjects, ref secondDrawObjects);
            }
        }

        private static void SplitOverlappingObjects(ref List<IDrawObject> firstDrawObjects, ref List<IDrawObject> secondDrawObjects)
        {
            bool flag = false;
            double double_ = 0.01;
            ArgumentNullException.ThrowIfNull(secondDrawObjects);
            foreach (IDrawObject item4 in secondDrawObjects)
            {
                if (item4 is not LineTool { ObjectType: CommonEnums.EShape.Line } lineTool)
                {
                    continue;
                }
                foreach (IDrawObject item5 in firstDrawObjects)
                {
                    if (item5 is not LineTool { ObjectType: CommonEnums.EShape.Line } lineTool2)
                    {
                        continue;
                    }
                    CommonEnums.LineOverLapType lineOverLapType = LineHelper.IsLinesOverlapping(lineTool.LineParam, lineTool2.LineParam);
                    if (lineOverLapType == CommonEnums.LineOverLapType.Line1FullyInsideLine2)
                    {
                        List<IDrawObject> list = [];
                        if (lineTool.LineParam.StartPoint.EqualsInPrecision(lineTool2.LineParam.StartPoint, double_))
                        {
                            IDrawObject item = lineTool.Clone();
                            list.Add(item);
                            LineTool line = LineTool.GetLine(new LineParameter(lineTool.LineParam.EndPoint, lineTool2.LineParam.EndPoint));
                            list.Add(line);
                        }
                        else if (lineTool.LineParam.EndPoint.EqualsInPrecision(lineTool2.LineParam.EndPoint, double_))
                        {
                            LineTool line2 = LineTool.GetLine(new LineParameter(lineTool2.LineParam.StartPoint, lineTool.LineParam.StartPoint));
                            list.Add(line2);
                            IDrawObject item2 = lineTool.Clone();
                            list.Add(item2);
                        }
                        else
                        {
                            LineTool line3 = LineTool.GetLine(new LineParameter(lineTool2.LineParam.StartPoint, lineTool.LineParam.StartPoint));
                            list.Add(line3);
                            IDrawObject item3 = lineTool.Clone();
                            list.Add(item3);
                            LineTool line4 = LineTool.GetLine(new LineParameter(lineTool.LineParam.EndPoint, lineTool2.LineParam.EndPoint));
                            list.Add(line4);
                        }
                        int num = firstDrawObjects.IndexOf(item5);
                        _ = firstDrawObjects.Remove(item5);
                        firstDrawObjects.InsertRange(num, list);
                        num = ShapeHelper.GetNextIndex(num, firstDrawObjects.Count);
                        firstDrawObjects = ShapeHelper.ReOrderShapes(num, firstDrawObjects);
                        int int_ = secondDrawObjects.IndexOf(item4);
                        int_ = ShapeHelper.GetNextIndex(int_, secondDrawObjects.Count);
                        secondDrawObjects = ShapeHelper.ReOrderShapes(int_, secondDrawObjects);
                        flag = true;
                        break;
                    }
                }
                if (flag)
                {
                    break;
                }
            }
            if (flag)
            {
                SplitOverlappingObjects(ref firstDrawObjects, ref secondDrawObjects);
            }
        }

        private static void GetMissingSheetObjects(ref PossibleCloseShape possibleCloseShape0, ref List<IDrawObject> drawObjects, bool bool0)
        {
            for (int i = 0; i < possibleCloseShape0.SheetObjects.ToList().Count && i != possibleCloseShape0.SheetObjects.ToList().Count - 1; i++)
            {
                IDrawObject idrawObject_ = possibleCloseShape0.SheetObjects[i];
                int index = (i + 1) % possibleCloseShape0.SheetObjects.ToList().Count;
                IDrawObject secondDrawObject = possibleCloseShape0.SheetObjects[index];
                if (bool0)
                {
                    if (!ShapeHelper.IsObjectsConnected(idrawObject_, secondDrawObject, bool0: false, bool1: true))
                    {
                        IDrawObject? drawObject = ShapeHelper.FindConnectedShape(idrawObject_, bool_0: false, bool_1: true, drawObjects);
                        if (drawObject != null)
                        {
                            possibleCloseShape0.SheetObjects.Insert(index, drawObject);
                            possibleCloseShape0.AllObjects.Add(drawObject);
                            ArgumentNullException.ThrowIfNull(drawObjects);
                            _ = drawObjects.Remove(drawObject);
                        }
                    }
                }
                else if (!ShapeHelper.IsObjectsConnected(idrawObject_, secondDrawObject, bool0: true, bool1: false))
                {
                    IDrawObject? connectedShape = ShapeHelper.FindConnectedShape(idrawObject_, bool_0: true, bool_1: false, drawObjects);
                    if (connectedShape != null)
                    {
                        possibleCloseShape0.SheetObjects.Insert(index, connectedShape);
                        possibleCloseShape0.AllObjects.Add(connectedShape);
                        _ = drawObjects.Remove(connectedShape);
                    }
                }
            }
        }

        private static PossibleCloseShape InitializePossibleCloseShape()
        {
            PossibleCloseShape possibleCloseShape = new()
            {
                SheetObjects = [],
                OuterObjects = [],
                AllObjects = []
            };
            return possibleCloseShape;
        }

        public static IReadOnlyList<CloseShapeTool> GetUsedOuterCloseShapes(CloseShapeTool firstCloseShape, CloseShapeTool secondCloseShape)
        {
            ArgumentNullException.ThrowIfNull(firstCloseShape);
            List<IDrawObject> list_ = firstCloseShape.CloseShapeParam.DrawingObjects.CloneWithSameId();
            ArgumentNullException.ThrowIfNull(secondCloseShape);
            List<IDrawObject> secondDrawObjects = secondCloseShape.CloseShapeParam.DrawingObjects.CloneWithSameId();
            bool bool_ = false;
            List<IDrawObject> list = ConvertShapes(secondDrawObjects, ref bool_);
            if (list != null && list.Count > 0)
            {
                if (bool_)
                {
                    List<IDrawObject>? list2 = ErrorDisplayCommand.CorrectObjectsForCloseshape(list, 0.001);
                    if (list2 != null && list2.Count > 0)
                    {
                        list = list2;
                    }
                }
                secondDrawObjects.Clear();
                secondDrawObjects.AddRange(list);
            }
            ArrangeShapesInContinuousOrder(ref list_, ref secondDrawObjects, CommonEnums.EArc3PDirection.kCW);
            SplitOverlappingObjects(ref list_, ref secondDrawObjects);
            ArrangeShapesInContinuousOrder(ref list_, ref secondDrawObjects, CommonEnums.EArc3PDirection.kCW);
            RemoveIntersection(ref list_, ref secondDrawObjects);
            ArrangeShapesInContinuousOrder(ref list_, ref secondDrawObjects, CommonEnums.EArc3PDirection.kCW);
            foreach (IDrawObject item3 in secondDrawObjects.ToList())
            {
                if (item3 is not LineTool { ObjectType: CommonEnums.EShape.Line } first)
                {
                    continue;
                }
                foreach (IDrawObject item4 in list_.ToList())
                {
                    if (item4 is LineTool { ObjectType: CommonEnums.EShape.Line } second)
                    {
                        CommonEnums.LineOverLapType lineOverLapType = LineHelper.IsLinesOverlapping(first.LineParam, second.LineParam);
                        if (lineOverLapType == CommonEnums.LineOverLapType.FullOverlap)
                        {
                            _ = secondDrawObjects.Remove(item3);
                            _ = list_.Remove(item4);
                            break;
                        }
                    }
                }
            }
            _ = new List<IDrawObject>();
            List<IDrawObject> list3 = [];
            List<CloseShapeObject> closeShapeObjects = [];
            foreach (IDrawObject outerObject in secondDrawObjects)
            {
                bool flag = false;
                IDrawObject? drawObject = ShapeHelper.FindConnectedShape(outerObject, bool_0: true, bool_1: true, list_);
                if (drawObject != null)
                {
                    flag = true;
                    CloseShapeObject closeShapeObject = new()
                    {
                        Id = Guid.NewGuid().ToString(),
                        OuterObject = outerObject,
                        SheetObject = drawObject,
                        ConnectedAtSp = true
                    };
                    CloseShapeObject item = closeShapeObject;
                    closeShapeObjects.Add(item);
                    _ = list_.Remove(drawObject);
                }
                drawObject = ShapeHelper.FindConnectedShape(outerObject, bool_0: false, bool_1: false, list_);
                if (drawObject != null)
                {
                    flag = true;
                    CloseShapeObject closeShapeObject2 = new()
                    {
                        Id = Guid.NewGuid().ToString(),
                        OuterObject = outerObject,
                        SheetObject = drawObject,
                        ConnectedAtSp = false
                    };
                    CloseShapeObject item2 = closeShapeObject2;
                    closeShapeObjects.Add(item2);
                    _ = list_.Remove(drawObject);
                }
                if (!flag)
                {
                    list3.Add(outerObject);
                }
            }
            List<PossibleCloseShape> possibleCloseShapes = [];
            PossibleCloseShape possibleCloseShape_ = InitializePossibleCloseShape();
            int num = 0;
            int index = 0;
            while (closeShapeObjects.ToList().Count > 0)
            {
                bool flag2 = false;
                CloseShapeObject closeShapeObject3 = closeShapeObjects[index];
                if (num == 0)
                {
                    possibleCloseShape_.OuterObjects.Add(closeShapeObject3.OuterObject);
                    possibleCloseShape_.SheetObjects.Add(closeShapeObject3.SheetObject);
                    possibleCloseShape_.AllObjects.Add(closeShapeObject3.OuterObject);
                    possibleCloseShape_.AllObjects.Add(closeShapeObject3.SheetObject);
                    num++;
                }
                if (num <= 0)
                {
                    continue;
                }
                if (closeShapeObject3.ConnectedAtSp)
                {
                    IDrawObject idrawObject_ = closeShapeObject3.OuterObject;
                    bool flag3 = true;
                    while (flag3)
                    {
                        IDrawObject? drawObject2 = ShapeHelper.FindConnectedShape(idrawObject_, bool_0: false, bool_1: true, list3);
                        if (drawObject2 != null)
                        {
                            possibleCloseShape_.OuterObjects.Add(drawObject2);
                            possibleCloseShape_.AllObjects.Add(drawObject2);
                            idrawObject_ = drawObject2;
                            IDrawObject idrawObject_2 = possibleCloseShape_.SheetObjects.Last();
                            if (!ShapeHelper.IsObjectsConnected(drawObject2, idrawObject_2, bool0: false, bool1: false))
                            {
                                _ = list3.Remove(drawObject2);
                                continue;
                            }
                            _ = list3.Remove(drawObject2);
                            flag2 = true;
                            break;
                        }

                        break;
                    }
                }
                else
                {
                    IDrawObject idrawObject_3 = closeShapeObject3.OuterObject;
                    bool flag4 = true;
                    while (flag4)
                    {
                        IDrawObject? drawObject3 = ShapeHelper.FindConnectedShape(idrawObject_3, bool_0: true, bool_1: false, list3);
                        if (drawObject3 != null)
                        {
                            possibleCloseShape_.OuterObjects.Add(drawObject3);
                            possibleCloseShape_.AllObjects.Add(drawObject3);
                            idrawObject_3 = drawObject3;
                            IDrawObject idrawObject_4 = possibleCloseShape_.SheetObjects.Last();
                            if (!ShapeHelper.IsObjectsConnected(drawObject3, idrawObject_4, bool0: true, bool1: true))
                            {
                                _ = list3.Remove(drawObject3);
                                continue;
                            }
                            _ = list3.Remove(drawObject3);
                            flag2 = true;
                            break;
                        }

                        break;
                    }
                }
                if (flag2)
                {
                    GetMissingSheetObjects(ref possibleCloseShape_, ref list_, closeShapeObject3.ConnectedAtSp);
                    possibleCloseShapes.Add(possibleCloseShape_);
                    _ = closeShapeObjects.Remove(closeShapeObject3);
                    num = 0;
                    index = 0;
                    possibleCloseShape_ = InitializePossibleCloseShape();
                    continue;
                }
                IDrawObject firstDrawObject = possibleCloseShape_.OuterObjects.Last();
                _ = possibleCloseShape_.SheetObjects.Last();
                foreach (CloseShapeObject item6 in closeShapeObjects.ToList())
                {
                    if (!(item6.Id == closeShapeObject3.Id))
                    {
                        bool flag5 = false;
                        flag5 = (!closeShapeObject3.ConnectedAtSp) ? ShapeHelper.IsObjectsConnected(firstDrawObject, item6.OuterObject, bool0: true, bool1: false) : ShapeHelper.IsObjectsConnected(firstDrawObject, item6.OuterObject, bool0: false, bool1: true);
                        if (!flag5)
                        {
                            flag5 = firstDrawObject.Id == item6.OuterObject.Id;
                        }
                        if (flag5)
                        {
                            flag2 = true;
                            possibleCloseShape_.OuterObjects.Add(item6.OuterObject);
                            possibleCloseShape_.SheetObjects.Add(item6.SheetObject);
                            possibleCloseShape_.AllObjects.Add(item6.OuterObject);
                            possibleCloseShape_.AllObjects.Add(item6.SheetObject);
                            possibleCloseShapes.Add(possibleCloseShape_);
                        }
                        if (flag2)
                        {
                            GetMissingSheetObjects(ref possibleCloseShape_, ref list_, closeShapeObject3.ConnectedAtSp);
                            _ = closeShapeObjects.Remove(closeShapeObject3);
                            _ = closeShapeObjects.Remove(item6);
                            num = 0;
                            index = 0;
                            possibleCloseShape_ = InitializePossibleCloseShape();
                            break;
                        }
                    }
                }
                if (!flag2)
                {
                    _ = closeShapeObjects.Remove(closeShapeObject3);
                    num = 0;
                    index = 0;
                    possibleCloseShape_ = InitializePossibleCloseShape();
                }
            }
            List<CloseShapeTool> closeShapes = [];
            foreach (PossibleCloseShape possibleCloseShape in possibleCloseShapes)
            {
                List<IDrawObject> list_3 = [.. possibleCloseShape.AllObjects.Distinct()];
                CloseShapeTool? closeShapeTool = CloseShapeTool.GetClosedShape(list_3, 0.5, bool0: false, bool1: false, bool2: false).FirstOrDefault();
                if (closeShapeTool != null)
                {
                    closeShapes.Add(closeShapeTool);
                }
            }
            return closeShapes;
        }

        public static UsedPortionTool CreateUsedPortionTool(CloseShapeTool closeShape, bool isOuterShape)
        {
            UsedPortionTool usedPortionTool = new();
            ArgumentNullException.ThrowIfNull(closeShape);
            CloseShapeTool closeShapeTool = (CloseShapeTool)closeShape.Clone();
            closeShapeTool.IsOuterShape = isOuterShape;
            usedPortionTool.CAMShapeParam.ClosedShapeOuterLayer = closeShapeTool;
            usedPortionTool.UpdateShapeLocation();
            return usedPortionTool;
        }

        public static List<IDrawObject> ConvertShapes(IReadOnlyList<IDrawObject> secondDrawObjects, ref bool bool0)
        {
            List<IDrawObject> list = [];
            ArgumentNullException.ThrowIfNull(secondDrawObjects);
            foreach (IDrawObject item in secondDrawObjects)
            {
                switch (item.ObjectType)
                {
                    case CommonEnums.EShape.Line or CommonEnums.EShape.Circle or CommonEnums.EShape.Arc or
                        CommonEnums.EShape.Rectangle or CommonEnums.EShape.PolyLine or CommonEnums.EShape.Polygon or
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
                        list.Add(item);
                        break;
                    case CommonEnums.EShape.Spline:
                        {
                            bool0 = true;
                            List<IDrawObject> drawObjects = [];
                            List<UnitPoint> unitPoints = [.. item.GetPolyLine().PolyLineParam.Points];
                            while (unitPoints.Count > 1)
                            {
                                IDrawObject drawObject = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(unitPoints[0], unitPoints[1]));
                                drawObject.ShapeParam.IsGenerated = item.ShapeParam.IsGenerated;
                                drawObjects.Add(drawObject);
                                unitPoints.RemoveAt(0);
                            }
                            list.AddRange(drawObjects);
                            break;
                        }
                    case CommonEnums.EShape.Ellipse:
                        {
                            PolyLineTool polyLineTool = (PolyLineTool)ShapeFactory.CreateShape(CommonEnums.EShape.PolyLine, new PolyLineParameter(item.GetPolylinePoints(isAllPoints: true)));
                            polyLineTool.Id = item.Id;
                            list.Add(polyLineTool);
                            break;
                        }
                }
            }
            return list;
        }

        public static void ArrangeShapesInContinuousOrder(ref List<IDrawObject> firstDrawObjects, ref List<IDrawObject> secondDrawObjects, CommonEnums.EArc3PDirection eArc3PDirection0)
        {
            firstDrawObjects = ShapeHelper.ArrangeShapesInContinuousOrder(firstDrawObjects, eArc3PDirection0);
            secondDrawObjects = ShapeHelper.ArrangeShapesInContinuousOrder(secondDrawObjects, eArc3PDirection0);
        }

    }
}
