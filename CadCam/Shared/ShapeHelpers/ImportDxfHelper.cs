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
            CAMShapeTool? cAMShapeTool = RetriveCamShapeFromFilePath(path, out List<IDrawObject> drawObjects, otherKeepExisting: true, reportInvalidFormat);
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

        private static CAMShapeTool? RetriveCamShapeFromFilePath(string data, out List<IDrawObject> drawObjects, bool otherKeepExisting,
            bool reportInvalidFormat)
        {
            List<IDrawObject> list = reportInvalidFormat
                ? StaticCanvas.OpenFile(data)
                : new DxfImportExport().Open(data, reportInvalidFormat: false);
            list = [.. list.FilterIdrawObjectsForInsertTool().Where(shape => shape.ObjectType is not
                (CommonEnums.EShape.MText or CommonEnums.EShape.Text or CommonEnums.EShape.Insert or CommonEnums.EShape.Dimension))];
            CAMShapeTool cAMShapeTool = new(drawObjects = CorrectContourCommand.CorrectShapesForCam(list), otherKeepExisting)
            {
                Data = data
            };
            if (cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer != null)
            {
                double toleranceValue = Configuration.GetConfiguration().ToleranceValue;
                double num = 0.1 * CommonConstants.MMScan;
                if (toleranceValue > num)
                {
                    CAMShapeTool camShapeTool = new(cAMShapeTool.GetDrawingObjects(), num, keepExisting: true)
                    {
                        Data = cAMShapeTool.Data,
                        DrawingFillColor = cAMShapeTool.DrawingFillColor
                    };
                    if (camShapeTool.CAMShapeParam.ClosedShapeOuterLayer == null)
                    {
                        list = GetAutoCorrectDrawObjects(cAMShapeTool.GetDrawingObjects());
                        CAMShapeTool otherCamShapeTool = new(list, toleranceValue, otherKeepExisting)
                        {
                            Data = data
                        };
                        return otherCamShapeTool;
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
            List<CloseShapeTool> closedShape = CloseShapeTool.GetClosedShape(drawObjects, configuration.ToleranceValue, keepOpenShapes: false, keepOriginals: false);
            if (closedShape.Count == 0)
            {
                return [];
            }
            List<CloseShapeTool> openShapes = OpenShapeHelper.GetOpenShapes([.. drawObjects.Where(drawObject => drawObject.OperationMode.Mode == CommonEnums.EOperationMode.OpenShape)]);
            List<CloseShapeTool> markingShapes = MarkingHelper.GetMarkingShapes([.. drawObjects.Where(otherDrawObject => otherDrawObject.OperationMode.Mode == CommonEnums.EOperationMode.Marking)]);
            closedShape.AddRange(openShapes);
            closedShape.AddRange(markingShapes);
            List<CAMShapeTool> list = [];
            List<CloseShapeTool> closeShapes = [.. closedShape.OrderByDescending(contour => contour.BoundingArea)];
            int num;
            for (num = 0; num < closeShapes.Count; num++)
            {
                List<CloseShapeTool> otherCloseShapes = [];
                CloseShapeTool closeShapeTool = closeShapes[num];
                if (closeShapeTool.CloseShapeParam.DrawingObjects.Count == 1 && closeShapeTool.CloseShapeParam.DrawingObjects[0].ObjectType != CommonEnums.EShape.Circle && closeShapeTool.CloseShapeParam.DrawingObjects[0].ObjectType != CommonEnums.EShape.PolyLine)
                {
                    closeShapes.RemoveAt(num);
                    num--;
                }
                else
                {
                    otherCloseShapes.Add(closeShapeTool);
                    for (int index = num + 1; index < closeShapes.Count; index++)
                    {
                        CloseShapeTool closeShape = closeShapes[index];
                        if (closeShapeTool.CurrentLocation.IntersectsWith(closeShape.CurrentLocation) && (closeShapeTool.BoundingBox.Contains(closeShape.BoundingBox) || closeShape.BoundingBox.Contains(closeShapeTool.BoundingBox) || closeShape.OperationMode.Mode != CommonEnums.EOperationMode.Cutting))
                        {
                            otherCloseShapes.Add(closeShape);
                            closeShapes.RemoveAt(index);
                            index--;
                        }
                    }
                    closeShapes.RemoveAt(num);
                    num--;
                    if (otherCloseShapes.Count > 0)
                    {
                        List<CAMShapeTool> camShapes = GetCamShapes(otherCloseShapes.Where(otherContour => otherContour.OperationMode.Mode == CommonEnums.EOperationMode.Cutting).ToList());
                        if (camShapes.Count > 0)
                        {
                            foreach (CAMShapeTool item in camShapes.OrderBy(camShape => camShape.BoundingArea))
                            {
                                List<CloseShapeTool> thirdCloseShapes = [.. otherCloseShapes.Where(secondContour => secondContour.OperationMode.Mode == CommonEnums.EOperationMode.Marking)];
                                foreach (CloseShapeTool otherCloseShape in thirdCloseShapes)
                                {
                                    if (item.BoundingBox.Contains(otherCloseShape.BoundingBox))
                                    {
                                        _ = otherCloseShapes.Remove(otherCloseShape);
                                        item.CAMShapeParam.MarkingShapes.Add(otherCloseShape);
                                    }
                                }
                                List<CloseShapeTool> fourthCloseShapes = [.. otherCloseShapes.Where(thirdContour => thirdContour.OperationMode.Mode == CommonEnums.EOperationMode.OpenShape)];
                                foreach (CloseShapeTool thirdCloseShape in fourthCloseShapes)
                                {
                                    if (item.BoundingBox.Contains(thirdCloseShape.BoundingBox))
                                    {
                                        _ = otherCloseShapes.Remove(thirdCloseShape);
                                        item.CAMShapeParam.OpenShapes.Add(thirdCloseShape);
                                    }
                                }
                                list.Add(item);
                            }
                            IEnumerable<CloseShapeTool> collection = otherCloseShapes.Where(fourthContour => fourthContour.OperationMode.Mode == CommonEnums.EOperationMode.Marking);
                            IEnumerable<CloseShapeTool> otherCollection = otherCloseShapes.Where(fifthContour => fifthContour.OperationMode.Mode == CommonEnums.EOperationMode.OpenShape);
                            list.Last().CAMShapeParam.MarkingShapes.AddRange(collection);
                            list.Last().CAMShapeParam.OpenShapes.AddRange(otherCollection);
                        }
                    }
                }
            }
            return list;
        }

        public static List<CAMShapeTool> GetCamShapes(IReadOnlyList<CloseShapeTool> closeShapes)
        {
            List<List<CloseShapeTool>> list = [];
            List<CloseShapeTool> otherCloseShapes = [.. closeShapes.OrderByDescending(contour => contour.BoundingBox.Area())];
            while (otherCloseShapes.Count > 0)
            {
                CloseShapeTool closeShapeTool = otherCloseShapes[0];
                List<CloseShapeTool> thirdCloseShapes = [closeShapeTool];
                List<CloseShapeTool> fourthCloseShapes = thirdCloseShapes;
                otherCloseShapes.RemoveAt(0);
                List<CloseShapeTool> closeShapeTools = [];
                for (int num = 0; num < otherCloseShapes.Count; num++)
                {
                    CloseShapeTool closeShape = otherCloseShapes[num];
                    if (!closeShapeTool.IsPointInside(closeShape.CloseShapeParam.Points[0]))
                    {
                        closeShapeTools.Add(closeShape);
                        continue;
                    }
                    fourthCloseShapes.Add(closeShape);
                    otherCloseShapes.RemoveAt(num);
                    int shapeIndex;
                    for (shapeIndex = 0; shapeIndex < otherCloseShapes.Count; shapeIndex++)
                    {
                        CloseShapeTool otherCloseShape = otherCloseShapes[shapeIndex];
                        if (closeShape.IsPointInside(otherCloseShape.CloseShapeParam.Points[0]))
                        {
                            closeShapeTools.Add(otherCloseShape);
                        }
                        else
                        {
                            fourthCloseShapes.Add(otherCloseShape);
                        }
                        otherCloseShapes.RemoveAt(shapeIndex);
                        shapeIndex--;
                    }
                    num--;
                }
                list.Add(fourthCloseShapes);
                otherCloseShapes = closeShapeTools;
            }
            List<CAMShapeTool> camShapes = [];
            foreach (List<CloseShapeTool> item in list)
            {
                CAMShapeTool? cAMShapeTool = CAMShapeTool.CreateCAMShape([.. item.Where(otherContour => otherContour.OperationMode.Mode == CommonEnums.EOperationMode.Cutting).SelectMany(secondContour => secondContour.CloseShapeParam.DrawingObjects)]);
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
                    List<IDrawObject> otherCollection = ShapeHelper.SplitObject(empty, drawObject);
                    int num = secondDrawObjects.IndexOf(item);
                    int drawObjectIndex = firstDrawObjects.IndexOf(drawObject);
                    _ = secondDrawObjects.Remove(item);
                    secondDrawObjects.InsertRange(num, collection);
                    _ = firstDrawObjects.Remove(drawObject);
                    firstDrawObjects.InsertRange(drawObjectIndex, otherCollection);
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
            double overlapTolerance = 0.01;
            ArgumentNullException.ThrowIfNull(secondDrawObjects);
            foreach (IDrawObject drawObject in secondDrawObjects)
            {
                if (drawObject is not LineTool { ObjectType: CommonEnums.EShape.Line } lineTool)
                {
                    continue;
                }
                foreach (IDrawObject otherDrawObject in firstDrawObjects)
                {
                    if (otherDrawObject is not LineTool { ObjectType: CommonEnums.EShape.Line } otherLine)
                    {
                        continue;
                    }
                    CommonEnums.LineOverLapType lineOverLapType = LineHelper.IsLinesOverlapping(lineTool.LineParam, otherLine.LineParam);
                    if (lineOverLapType == CommonEnums.LineOverLapType.Line1FullyInsideLine2)
                    {
                        List<IDrawObject> list = [];
                        if (lineTool.LineParam.StartPoint.EqualsInPrecision(otherLine.LineParam.StartPoint, overlapTolerance))
                        {
                            IDrawObject item = lineTool.Clone();
                            list.Add(item);
                            LineTool line = LineTool.GetLine(new LineParameter(lineTool.LineParam.EndPoint, otherLine.LineParam.EndPoint));
                            list.Add(line);
                        }
                        else if (lineTool.LineParam.EndPoint.EqualsInPrecision(otherLine.LineParam.EndPoint, overlapTolerance))
                        {
                            LineTool secondLine = LineTool.GetLine(new LineParameter(otherLine.LineParam.StartPoint, lineTool.LineParam.StartPoint));
                            list.Add(secondLine);
                            IDrawObject thirdDrawObject = lineTool.Clone();
                            list.Add(thirdDrawObject);
                        }
                        else
                        {
                            LineTool thirdLine = LineTool.GetLine(new LineParameter(otherLine.LineParam.StartPoint, lineTool.LineParam.StartPoint));
                            list.Add(thirdLine);
                            IDrawObject fourthDrawObject = lineTool.Clone();
                            list.Add(fourthDrawObject);
                            LineTool fourthLine = LineTool.GetLine(new LineParameter(lineTool.LineParam.EndPoint, otherLine.LineParam.EndPoint));
                            list.Add(fourthLine);
                        }
                        int num = firstDrawObjects.IndexOf(otherDrawObject);
                        _ = firstDrawObjects.Remove(otherDrawObject);
                        firstDrawObjects.InsertRange(num, list);
                        num = ShapeHelper.GetNextIndex(num, firstDrawObjects.Count);
                        firstDrawObjects = ShapeHelper.ReOrderShapes(num, firstDrawObjects);
                        int startIndex = secondDrawObjects.IndexOf(drawObject);
                        startIndex = ShapeHelper.GetNextIndex(startIndex, secondDrawObjects.Count);
                        secondDrawObjects = ShapeHelper.ReOrderShapes(startIndex, secondDrawObjects);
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

        private static void GetMissingSheetObjects(ref PossibleCloseShape possibleCloseShape, ref List<IDrawObject> drawObjects, bool isReversed)
        {
            for (int i = 0; i < possibleCloseShape.SheetObjects.ToList().Count && i != possibleCloseShape.SheetObjects.ToList().Count - 1; i++)
            {
                IDrawObject otherDrawObject = possibleCloseShape.SheetObjects[i];
                int index = (i + 1) % possibleCloseShape.SheetObjects.ToList().Count;
                IDrawObject secondDrawObject = possibleCloseShape.SheetObjects[index];
                if (isReversed)
                {
                    if (!ShapeHelper.IsObjectsConnected(otherDrawObject, secondDrawObject, useFirstStart: false, useSecondStart: true))
                    {
                        IDrawObject? drawObject = ShapeHelper.FindConnectedShape(otherDrawObject, useFirstStart: false, useSecondStart: true, drawObjects);
                        if (drawObject != null)
                        {
                            possibleCloseShape.SheetObjects.Insert(index, drawObject);
                            possibleCloseShape.AllObjects.Add(drawObject);
                            ArgumentNullException.ThrowIfNull(drawObjects);
                            _ = drawObjects.Remove(drawObject);
                        }
                    }
                }
                else if (!ShapeHelper.IsObjectsConnected(otherDrawObject, secondDrawObject, useFirstStart: true, useSecondStart: false))
                {
                    IDrawObject? connectedShape = ShapeHelper.FindConnectedShape(otherDrawObject, useFirstStart: true, useSecondStart: false, drawObjects);
                    if (connectedShape != null)
                    {
                        possibleCloseShape.SheetObjects.Insert(index, connectedShape);
                        possibleCloseShape.AllObjects.Add(connectedShape);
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
            List<IDrawObject> firstDrawObjects = firstCloseShape.CloseShapeParam.DrawingObjects.CloneWithSameId();
            ArgumentNullException.ThrowIfNull(secondCloseShape);
            List<IDrawObject> secondDrawObjects = secondCloseShape.CloseShapeParam.DrawingObjects.CloneWithSameId();
            bool hasConverted = false;
            List<IDrawObject> list = ConvertShapes(secondDrawObjects, ref hasConverted);
            if (list != null && list.Count > 0)
            {
                if (hasConverted)
                {
                    List<IDrawObject>? drawObjects = ErrorDisplayCommand.CorrectObjectsForCloseshape(list, 0.001);
                    if (drawObjects != null && drawObjects.Count > 0)
                    {
                        list = drawObjects;
                    }
                }
                secondDrawObjects.Clear();
                secondDrawObjects.AddRange(list);
            }
            ArrangeShapesInContinuousOrder(ref firstDrawObjects, ref secondDrawObjects, CommonEnums.EArc3PDirection.kCW);
            SplitOverlappingObjects(ref firstDrawObjects, ref secondDrawObjects);
            ArrangeShapesInContinuousOrder(ref firstDrawObjects, ref secondDrawObjects, CommonEnums.EArc3PDirection.kCW);
            RemoveIntersection(ref firstDrawObjects, ref secondDrawObjects);
            ArrangeShapesInContinuousOrder(ref firstDrawObjects, ref secondDrawObjects, CommonEnums.EArc3PDirection.kCW);
            foreach (IDrawObject otherDrawObject in secondDrawObjects.ToList())
            {
                if (otherDrawObject is not LineTool { ObjectType: CommonEnums.EShape.Line } first)
                {
                    continue;
                }
                foreach (IDrawObject thirdDrawObject in firstDrawObjects.ToList())
                {
                    if (thirdDrawObject is LineTool { ObjectType: CommonEnums.EShape.Line } second)
                    {
                        CommonEnums.LineOverLapType lineOverLapType = LineHelper.IsLinesOverlapping(first.LineParam, second.LineParam);
                        if (lineOverLapType == CommonEnums.LineOverLapType.FullOverlap)
                        {
                            _ = secondDrawObjects.Remove(otherDrawObject);
                            _ = firstDrawObjects.Remove(thirdDrawObject);
                            break;
                        }
                    }
                }
            }
            _ = new List<IDrawObject>();
            List<IDrawObject> otherDrawObjects = [];
            List<CloseShapeObject> closeShapeObjects = [];
            foreach (IDrawObject outerObject in secondDrawObjects)
            {
                bool flag = false;
                IDrawObject? drawObject = ShapeHelper.FindConnectedShape(outerObject, useFirstStart: true, useSecondStart: true, firstDrawObjects);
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
                    _ = firstDrawObjects.Remove(drawObject);
                }
                drawObject = ShapeHelper.FindConnectedShape(outerObject, useFirstStart: false, useSecondStart: false, firstDrawObjects);
                if (drawObject != null)
                {
                    flag = true;
                    CloseShapeObject secondCloseShapeObject = new()
                    {
                        Id = Guid.NewGuid().ToString(),
                        OuterObject = outerObject,
                        SheetObject = drawObject,
                        ConnectedAtSp = false
                    };
                    CloseShapeObject otherCloseShapeObject = secondCloseShapeObject;
                    closeShapeObjects.Add(otherCloseShapeObject);
                    _ = firstDrawObjects.Remove(drawObject);
                }
                if (!flag)
                {
                    otherDrawObjects.Add(outerObject);
                }
            }
            List<PossibleCloseShape> possibleCloseShapes = [];
            PossibleCloseShape otherPossibleCloseShape = InitializePossibleCloseShape();
            int num = 0;
            int index = 0;
            while (closeShapeObjects.ToList().Count > 0)
            {
                bool hasChanged = false;
                CloseShapeObject fourthCloseShapeObject = closeShapeObjects[index];
                if (num == 0)
                {
                    otherPossibleCloseShape.OuterObjects.Add(fourthCloseShapeObject.OuterObject);
                    otherPossibleCloseShape.SheetObjects.Add(fourthCloseShapeObject.SheetObject);
                    otherPossibleCloseShape.AllObjects.Add(fourthCloseShapeObject.OuterObject);
                    otherPossibleCloseShape.AllObjects.Add(fourthCloseShapeObject.SheetObject);
                    num++;
                }
                if (num <= 0)
                {
                    continue;
                }
                if (fourthCloseShapeObject.ConnectedAtSp)
                {
                    IDrawObject otherOuterObject = fourthCloseShapeObject.OuterObject;
                    bool shouldContinue = true;
                    while (shouldContinue)
                    {
                        IDrawObject? connectedShape = ShapeHelper.FindConnectedShape(otherOuterObject, useFirstStart: false, useSecondStart: true, otherDrawObjects);
                        if (connectedShape != null)
                        {
                            otherPossibleCloseShape.OuterObjects.Add(connectedShape);
                            otherPossibleCloseShape.AllObjects.Add(connectedShape);
                            otherOuterObject = connectedShape;
                            IDrawObject secondDrawObject = otherPossibleCloseShape.SheetObjects.Last();
                            if (!ShapeHelper.IsObjectsConnected(connectedShape, secondDrawObject, useFirstStart: false, useSecondStart: false))
                            {
                                _ = otherDrawObjects.Remove(connectedShape);
                                continue;
                            }
                            _ = otherDrawObjects.Remove(connectedShape);
                            hasChanged = true;
                            break;
                        }

                        break;
                    }
                }
                else
                {
                    IDrawObject otherFirstDrawObject = fourthCloseShapeObject.OuterObject;
                    bool shouldRepeat = true;
                    while (shouldRepeat)
                    {
                        IDrawObject? otherConnectedShape = ShapeHelper.FindConnectedShape(otherFirstDrawObject, useFirstStart: true, useSecondStart: false, otherDrawObjects);
                        if (otherConnectedShape != null)
                        {
                            otherPossibleCloseShape.OuterObjects.Add(otherConnectedShape);
                            otherPossibleCloseShape.AllObjects.Add(otherConnectedShape);
                            otherFirstDrawObject = otherConnectedShape;
                            IDrawObject otherSecondDrawObject = otherPossibleCloseShape.SheetObjects.Last();
                            if (!ShapeHelper.IsObjectsConnected(otherConnectedShape, otherSecondDrawObject, useFirstStart: true, useSecondStart: true))
                            {
                                _ = otherDrawObjects.Remove(otherConnectedShape);
                                continue;
                            }
                            _ = otherDrawObjects.Remove(otherConnectedShape);
                            hasChanged = true;
                            break;
                        }

                        break;
                    }
                }
                if (hasChanged)
                {
                    GetMissingSheetObjects(ref otherPossibleCloseShape, ref firstDrawObjects, fourthCloseShapeObject.ConnectedAtSp);
                    possibleCloseShapes.Add(otherPossibleCloseShape);
                    _ = closeShapeObjects.Remove(fourthCloseShapeObject);
                    num = 0;
                    index = 0;
                    otherPossibleCloseShape = InitializePossibleCloseShape();
                    continue;
                }
                IDrawObject firstDrawObject = otherPossibleCloseShape.OuterObjects.Last();
                _ = otherPossibleCloseShape.SheetObjects.Last();
                foreach (CloseShapeObject thirdCloseShapeObject in closeShapeObjects.ToList())
                {
                    if (!(thirdCloseShapeObject.Id == fourthCloseShapeObject.Id))
                    {
                        bool isNextConnected = false;
                        isNextConnected = (!fourthCloseShapeObject.ConnectedAtSp) ? ShapeHelper.IsObjectsConnected(firstDrawObject, thirdCloseShapeObject.OuterObject, useFirstStart: true, useSecondStart: false) : ShapeHelper.IsObjectsConnected(firstDrawObject, thirdCloseShapeObject.OuterObject, useFirstStart: false, useSecondStart: true);
                        if (!isNextConnected)
                        {
                            isNextConnected = firstDrawObject.Id == thirdCloseShapeObject.OuterObject.Id;
                        }
                        if (isNextConnected)
                        {
                            hasChanged = true;
                            otherPossibleCloseShape.OuterObjects.Add(thirdCloseShapeObject.OuterObject);
                            otherPossibleCloseShape.SheetObjects.Add(thirdCloseShapeObject.SheetObject);
                            otherPossibleCloseShape.AllObjects.Add(thirdCloseShapeObject.OuterObject);
                            otherPossibleCloseShape.AllObjects.Add(thirdCloseShapeObject.SheetObject);
                            possibleCloseShapes.Add(otherPossibleCloseShape);
                        }
                        if (hasChanged)
                        {
                            GetMissingSheetObjects(ref otherPossibleCloseShape, ref firstDrawObjects, fourthCloseShapeObject.ConnectedAtSp);
                            _ = closeShapeObjects.Remove(fourthCloseShapeObject);
                            _ = closeShapeObjects.Remove(thirdCloseShapeObject);
                            num = 0;
                            index = 0;
                            otherPossibleCloseShape = InitializePossibleCloseShape();
                            break;
                        }
                    }
                }
                if (!hasChanged)
                {
                    _ = closeShapeObjects.Remove(fourthCloseShapeObject);
                    num = 0;
                    index = 0;
                    otherPossibleCloseShape = InitializePossibleCloseShape();
                }
            }
            List<CloseShapeTool> closeShapes = [];
            foreach (PossibleCloseShape possibleCloseShape in possibleCloseShapes)
            {
                List<IDrawObject> thirdDrawObjects = [.. possibleCloseShape.AllObjects.Distinct()];
                CloseShapeTool? closeShapeTool = CloseShapeTool.GetClosedShape(thirdDrawObjects, 0.5, keepOpenShapes: false, keepOriginals: false, convertCurves: false).FirstOrDefault();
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

        public static List<IDrawObject> ConvertShapes(IReadOnlyList<IDrawObject> secondDrawObjects, ref bool hasConverted)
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
                            hasConverted = true;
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
