using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SteelsCAM.CadCam.Canvases;
using SteelsCAM.CadCam.DrawingDialogs;
using SteelsCAM.Localization;
using MessageBoxButtons = SteelsCAM.CadCam.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsCAM.CadCam.CommonEnums.MessageBoxIcon;
using MessageBoxResult = SteelsCAM.CadCam.CommonEnums.MessageBoxResult;
using SteelsCAM.CadCam.CAM.Commands;
using SteelsCAM.CadCam.Shared.Commands;

namespace SteelsCAM.CadCam.ShapeHelpers
{
    public static class ImportDxfHelper
    {
        public static List<CAMShapeTool> RetriveCamShapesFromFilePath(string string0)
        {
            return RetriveCamShapesFromFilePath(string0, reportInvalidFormat: true);
        }

        internal static List<CAMShapeTool> RetriveCamShapesFromFilePath(string string_0, bool reportInvalidFormat)
        {
            List<CAMShapeTool> list_0 = [];
            CAMShapeTool? cAMShapeTool = RetriveCamShapeFromFilePath(string_0, out List<IDrawObject> list_1, bool_0: true, reportInvalidFormat);
            if (cAMShapeTool == null)
            {
                return list_0;
            }
            list_0.Add(cAMShapeTool);
            if (cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer == null)
            {
                List<CAMShapeTool> list = RetriveCamShapesFromFilePath(list_1);
                if (list.Count > 0)
                {
                    _ = list.RemoveAll(camshapeTool_0 => camshapeTool_0.BoundingBox.Height < CommonConstants.MMScan || camshapeTool_0.BoundingBox.Width < CommonConstants.MMScan);
                    if (list_0.Count == 0)
                    {
                        return list_0;
                    }
                    list.ForEach(list_0.Add);
                }
            }
            else if (cAMShapeTool.BoundingBox.Width < CommonConstants.MMScan || cAMShapeTool.BoundingBox.Height < CommonConstants.MMScan)
            {
                list_0.Clear();
            }
            return list_0;
        }

        private static CAMShapeTool? RetriveCamShapeFromFilePath(string string_0, out List<IDrawObject> list_0, bool bool_0,
            bool reportInvalidFormat)
        {
            List<IDrawObject> list = reportInvalidFormat
                ? StaticCanvas.OpenFile(string_0)
                : new DXFImportExportExtended().Open(string_0, reportInvalidFormat: false);
            list = [.. list.FilterIdrawObjectsForInsertTool().Where(shape => shape.ObjectType is not
                (CommonEnums.eShape.MText or CommonEnums.eShape.Text or CommonEnums.eShape.Insert or CommonEnums.eShape.Dimension))];
            CAMShapeTool cAMShapeTool = new(list_0 = CorrectContourCommand.CorrectShapesForCam(list), bool_0)
            {
                Data = string_0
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
                            Data = string_0
                        };
                        return cAMShapeTool5;
                    }
                }
            }
            return cAMShapeTool;
        }

        public static List<CAMShapeTool> RetriveCamShapesFromFilePath(List<IDrawObject> list0)
        {
            return GetCamShapes(list0);
        }

        public static List<IDrawObject> GetAutoCorrectDrawObjects(List<IDrawObject> list0)
        {
            List<IDrawObject>? list = ErrorDisplayCommand.CorrectObjectsForCloseshape(list0, 0.001);
            return list != null && list.Count > 0 ? list : list0;
        }

        public static List<CAMShapeTool> GetCamShapes(List<IDrawObject> list0)
        {
            Configuration configuration = Configuration.GetConfiguration();
            List<CloseShapeTool> closedShape = CloseShapeTool.GetClosedShape(list0, configuration.ToleranceValue, bool0: false, bool1: false);
            if (closedShape.Count == 0)
            {
                return [];
            }
            List<CloseShapeTool> openShapes = OpenShapeHelper.GetOpenShapes([.. list0.Where(idrawObject_0 => idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.OpenShape)]);
            List<CloseShapeTool> markingShapes = MarkingHelper.GetMarkingShapes([.. list0.Where(idrawObject_0 => idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.Marking)]);
            closedShape.AddRange(openShapes);
            closedShape.AddRange(markingShapes);
            List<CAMShapeTool> list = [];
            List<CloseShapeTool> list2 = [.. closedShape.OrderByDescending(closeShapeTool_0 => closeShapeTool_0.BoundingArea)];
            int num;
            for (num = 0; num < list2.Count; num++)
            {
                List<CloseShapeTool> list3 = [];
                CloseShapeTool closeShapeTool = list2[num];
                if (closeShapeTool.CloseShapeParam.DrawingObjects.Count == 1 && closeShapeTool.CloseShapeParam.DrawingObjects[0].ObjectType != CommonEnums.eShape.Circle && closeShapeTool.CloseShapeParam.DrawingObjects[0].ObjectType != CommonEnums.eShape.PolyLine)
                {
                    list2.RemoveAt(num);
                    num--;
                }
                else
                {
                    list3.Add(closeShapeTool);
                    for (int num2 = num + 1; num2 < list2.Count; num2++)
                    {
                        CloseShapeTool closeShapeTool2 = list2[num2];
                        if (closeShapeTool.CurrentLocation.IntersectsWith(closeShapeTool2.CurrentLocation) && (closeShapeTool.BoundingBox.Contains(closeShapeTool2.BoundingBox) || closeShapeTool2.BoundingBox.Contains(closeShapeTool.BoundingBox) || closeShapeTool2.OperationMode.Mode != CommonEnums.eOperationMode.Cutting))
                        {
                            list3.Add(closeShapeTool2);
                            list2.RemoveAt(num2);
                            num2--;
                        }
                    }
                    list2.RemoveAt(num);
                    num--;
                    if (list3.Count > 0)
                    {
                        List<CAMShapeTool> camShapes = GetCamShapes(list3.Where(closeShapeTool_0 => closeShapeTool_0.OperationMode.Mode == CommonEnums.eOperationMode.Cutting).ToList());
                        if (camShapes.Count > 0)
                        {
                            foreach (CAMShapeTool item in camShapes.OrderBy(camshapeTool_0 => camshapeTool_0.BoundingArea))
                            {
                                List<CloseShapeTool> list4 = [.. list3.Where(closeShapeTool_0 => closeShapeTool_0.OperationMode.Mode == CommonEnums.eOperationMode.Marking)];
                                foreach (CloseShapeTool item2 in list4)
                                {
                                    if (item.BoundingBox.Contains(item2.BoundingBox))
                                    {
                                        _ = list3.Remove(item2);
                                        item.CAMShapeParam.MarkingShapes.Add(item2);
                                    }
                                }
                                List<CloseShapeTool> list5 = [.. list3.Where(closeShapeTool_0 => closeShapeTool_0.OperationMode.Mode == CommonEnums.eOperationMode.OpenShape)];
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
                            IEnumerable<CloseShapeTool> collection = list3.Where(closeShapeTool_0 => closeShapeTool_0.OperationMode.Mode == CommonEnums.eOperationMode.Marking);
                            IEnumerable<CloseShapeTool> collection2 = list3.Where(closeShapeTool_0 => closeShapeTool_0.OperationMode.Mode == CommonEnums.eOperationMode.OpenShape);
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
            List<CAMShapeTool> list6 = [];
            foreach (List<CloseShapeTool> item in list)
            {
                CAMShapeTool? cAMShapeTool = CAMShapeTool.CreateCAMShape([.. item.Where(closeShapeTool_0 => closeShapeTool_0.OperationMode.Mode == CommonEnums.eOperationMode.Cutting).SelectMany(closeShapeTool_0 => closeShapeTool_0.CloseShapeParam.DrawingObjects)]);
                if (cAMShapeTool != null)
                {
                    if (cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer != null)
                    {
                        list6.Add(cAMShapeTool);
                    }
                    continue;
                }
                return [];
            }
            return list6;
        }

        internal static Task<MessageBoxResult> ShowFailedToLoadDXFSheetAsync(Avalonia.Controls.Window owner)
        {
            return DialogHelper.ShowOwnedMessageAsync(owner, LocalizedText.Get("Wpf.ucoptiondialog.FailedToAddDXFSheet"),
                LocalizedText.Get("Wpf.ucoptiondialog.ImportDxf"), MessageBoxButtons.Ok, MessageBoxIcon.Warning);
        }

        public static bool IsObjectsIntersecting(IDrawObject idrawObject0, IDrawObject idrawObject1, ref UnitPoint unitPoint0)
        {
            UnitPoint iP = UnitPoint.Empty;
            UnitPoint iP2 = UnitPoint.Empty;
            ArgumentNullException.ThrowIfNull(idrawObject0);
            if (idrawObject0.ObjectType == CommonEnums.eShape.Line && idrawObject1.ObjectType == CommonEnums.eShape.Line)
            {
                int num = IntersectionHelper.LineLineIntersection((idrawObject0 as LineTool).LineParam, (idrawObject1 as LineTool).LineParam, CommonConstants.IntersectionTestTolerance, ref iP);
                if (num > 0)
                {
                    unitPoint0 = iP;
                    return true;
                }
            }
            else if (idrawObject0.ObjectType == CommonEnums.eShape.Line && idrawObject1.ObjectType == CommonEnums.eShape.Curve)
            {
                int num2 = IntersectionHelper.CurveLineIntersection(((CurveTool)idrawObject1).CurveParam, (idrawObject0 as LineTool).LineParam, CommonConstants.IntersectionTestTolerance, ref iP, ref iP2);
                if (num2 > 0)
                {
                    unitPoint0 = iP;
                    return true;
                }
            }
            else if (idrawObject0.ObjectType == CommonEnums.eShape.Curve && idrawObject1.ObjectType == CommonEnums.eShape.Line)
            {
                int num3 = IntersectionHelper.CurveLineIntersection(((CurveTool)idrawObject0).CurveParam, (idrawObject1 as LineTool).LineParam, CommonConstants.IntersectionTestTolerance, ref iP, ref iP2);
                if (num3 > 0)
                {
                    unitPoint0 = iP;
                    return true;
                }
            }
            else if (idrawObject0.ObjectType == CommonEnums.eShape.Curve && idrawObject1.ObjectType == CommonEnums.eShape.Curve)
            {
                int num4 = IntersectionHelper.CurveCurveIntersection(((CurveTool)idrawObject0).CurveParam, ((CurveTool)idrawObject1).CurveParam, CommonConstants.IntersectionTestTolerance, ref iP, ref iP2);
                if (num4 > 0)
                {
                    unitPoint0 = iP;
                    return true;
                }
            }
            else if (idrawObject0.ObjectType == CommonEnums.eShape.Circle && idrawObject1.ObjectType == CommonEnums.eShape.Line)
            {
                UnitPoint ciP = UnitPoint.Empty;
                UnitPoint ciP2 = UnitPoint.Empty;
                int num5 = IntersectionHelper.CircleLineIntersection(((CircleTool)idrawObject0).CircleParam, (idrawObject1 as LineTool).LineParam, ref iP, ref iP2, ref ciP, ref ciP2);
                if (num5 > 0)
                {
                    unitPoint0 = iP;
                    return true;
                }
            }
            return false;
        }

        public static void RemoveIntersection(ref List<IDrawObject> list0, ref List<IDrawObject> list1)
        {
            UnitPoint empty = UnitPoint.Empty;
            bool flag = false;
            ArgumentNullException.ThrowIfNull(list1);
            foreach (IDrawObject item in list1)
            {
                foreach (IDrawObject item2 in list0)
                {
                    empty = UnitPoint.Empty;
                    if (item.ObjectType == CommonEnums.eShape.Line && item2.ObjectType == CommonEnums.eShape.Line)
                    {
                        CommonEnums.LineOverLapType lineOverLapType = LineHelper.IsLinesOverlapping((item as LineTool).LineParam, (item2 as LineTool).LineParam);
                        if (lineOverLapType != CommonEnums.LineOverLapType.NoOverlap)
                        {
                            continue;
                        }
                    }
                    if (ShapeHelper.IsObjectsConnected(item, item2) || !IsObjectsIntersecting(item, item2, ref empty))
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
                    List<IDrawObject> collection2 = ShapeHelper.SplitObject(empty, item2);
                    int num = list1.IndexOf(item);
                    int num2 = list0.IndexOf(item2);
                    _ = list1.Remove(item);
                    list1.InsertRange(num, collection);
                    _ = list0.Remove(item2);
                    list0.InsertRange(num2, collection2);
                    num = ShapeHelper.GetNextIndex(num, list1.Count);
                    list1 = ShapeHelper.ReOrderShapes(num, list1);
                    num2 = ShapeHelper.GetNextIndex(num2, list0.Count);
                    list0 = ShapeHelper.ReOrderShapes(num2, list0);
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
                RemoveIntersection(ref list0, ref list1);
            }
        }

        public static void SplitOverlappingObjects(ref List<IDrawObject> list0, ref List<IDrawObject> list1)
        {
            bool flag = false;
            double double_ = 0.01;
            ArgumentNullException.ThrowIfNull(list1);
            foreach (IDrawObject item4 in list1)
            {
                if (item4.ObjectType != CommonEnums.eShape.Line)
                {
                    continue;
                }
                foreach (IDrawObject item5 in list0)
                {
                    if (item5.ObjectType != CommonEnums.eShape.Line)
                    {
                        continue;
                    }
                    CommonEnums.LineOverLapType lineOverLapType = LineHelper.IsLinesOverlapping((item4 as LineTool).LineParam, (item5 as LineTool).LineParam);
                    if (lineOverLapType == CommonEnums.LineOverLapType.Line1FullyInsideLine2)
                    {
                        List<IDrawObject> list = [];
                        LineTool? lineTool = item4 as LineTool;
                        LineTool? lineTool2 = item5 as LineTool;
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
                        int num = list0.IndexOf(item5);
                        _ = list0.Remove(item5);
                        list0.InsertRange(num, list);
                        num = ShapeHelper.GetNextIndex(num, list0.Count);
                        list0 = ShapeHelper.ReOrderShapes(num, list0);
                        int int_ = list1.IndexOf(item4);
                        int_ = ShapeHelper.GetNextIndex(int_, list1.Count);
                        list1 = ShapeHelper.ReOrderShapes(int_, list1);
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
                SplitOverlappingObjects(ref list0, ref list1);
            }
        }

        public static void GetMissingSheetObjects(ref PossibleCloseShape possibleCloseShape0, ref List<IDrawObject> list0, bool bool0)
        {
            for (int i = 0; i < possibleCloseShape0.SheetObjects.ToList().Count && i != possibleCloseShape0.SheetObjects.ToList().Count - 1; i++)
            {
                IDrawObject idrawObject_ = possibleCloseShape0.SheetObjects[i];
                int index = (i + 1) % possibleCloseShape0.SheetObjects.ToList().Count;
                IDrawObject idrawObject_2 = possibleCloseShape0.SheetObjects[index];
                if (bool0)
                {
                    if (!ShapeHelper.IsObjectsConnected(idrawObject_, idrawObject_2, bool0: false, bool1: true))
                    {
                        IDrawObject? drawObject = ShapeHelper.Smethod52(idrawObject_, bool_0: false, bool_1: true, list0);
                        if (drawObject != null)
                        {
                            possibleCloseShape0.SheetObjects.Insert(index, drawObject);
                            possibleCloseShape0.AllObjects.Add(drawObject);
                            ArgumentNullException.ThrowIfNull(list0);
                            _ = list0.Remove(drawObject);
                        }
                    }
                }
                else if (!ShapeHelper.IsObjectsConnected(idrawObject_, idrawObject_2, bool0: true, bool1: false))
                {
                    IDrawObject? drawObject2 = ShapeHelper.Smethod52(idrawObject_, bool_0: true, bool_1: false, list0);
                    if (drawObject2 != null)
                    {
                        possibleCloseShape0.SheetObjects.Insert(index, drawObject2);
                        possibleCloseShape0.AllObjects.Add(drawObject2);
                        _ = list0.Remove(drawObject2);
                    }
                }
            }
        }

        public static PossibleCloseShape InitializePossibleCloseShape()
        {
            PossibleCloseShape possibleCloseShape = new()
            {
                SheetObjects = [],
                OuterObjects = [],
                AllObjects = []
            };
            return possibleCloseShape;
        }

        public static IReadOnlyList<CloseShapeTool> GetUsedOuterCloseShapes(CloseShapeTool closeShapeTool0, CloseShapeTool closeShapeTool1)
        {
            ArgumentNullException.ThrowIfNull(closeShapeTool0);
            List<IDrawObject> list_ = closeShapeTool0.CloseShapeParam.DrawingObjects.CloneWithSameId();
            ArgumentNullException.ThrowIfNull(closeShapeTool1);
            List<IDrawObject> list_2 = closeShapeTool1.CloseShapeParam.DrawingObjects.CloneWithSameId();
            bool bool_ = false;
            List<IDrawObject> list = ConvertShapes(list_2, ref bool_);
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
                list_2.Clear();
                list_2.AddRange(list);
            }
            ArrangeShapesInContinuousOrder(ref list_, ref list_2, CommonEnums.eArc3PDirection.kCW);
            SplitOverlappingObjects(ref list_, ref list_2);
            ArrangeShapesInContinuousOrder(ref list_, ref list_2, CommonEnums.eArc3PDirection.kCW);
            RemoveIntersection(ref list_, ref list_2);
            ArrangeShapesInContinuousOrder(ref list_, ref list_2, CommonEnums.eArc3PDirection.kCW);
            foreach (IDrawObject item3 in list_2.ToList())
            {
                if (item3.ObjectType != CommonEnums.eShape.Line)
                {
                    continue;
                }
                foreach (IDrawObject item4 in list_.ToList())
                {
                    if (item4.ObjectType == CommonEnums.eShape.Line)
                    {
                        CommonEnums.LineOverLapType lineOverLapType = LineHelper.IsLinesOverlapping((item3 as LineTool).LineParam, (item4 as LineTool).LineParam);
                        if (lineOverLapType == CommonEnums.LineOverLapType.FullOverlap)
                        {
                            _ = list_2.Remove(item3);
                            _ = list_.Remove(item4);
                            break;
                        }
                    }
                }
            }
            _ = new List<IDrawObject>();
            List<IDrawObject> list3 = [];
            List<CloseShapeObject> list4 = [];
            foreach (IDrawObject item5 in list_2)
            {
                bool flag = false;
                IDrawObject? drawObject = ShapeHelper.Smethod52(item5, bool_0: true, bool_1: true, list_);
                if (drawObject != null)
                {
                    flag = true;
                    CloseShapeObject closeShapeObject = new()
                    {
                        Id = Guid.NewGuid().ToString(),
                        OuterObject = item5,
                        SheetObject = drawObject,
                        ConnectedAtSp = true
                    };
                    CloseShapeObject item = closeShapeObject;
                    list4.Add(item);
                    _ = list_.Remove(drawObject);
                }
                drawObject = ShapeHelper.Smethod52(item5, bool_0: false, bool_1: false, list_);
                if (drawObject != null)
                {
                    flag = true;
                    CloseShapeObject closeShapeObject2 = new()
                    {
                        Id = Guid.NewGuid().ToString(),
                        OuterObject = item5,
                        SheetObject = drawObject,
                        ConnectedAtSp = false
                    };
                    CloseShapeObject item2 = closeShapeObject2;
                    list4.Add(item2);
                    _ = list_.Remove(drawObject);
                }
                if (!flag)
                {
                    list3.Add(item5);
                }
            }
            List<PossibleCloseShape> list5 = [];
            PossibleCloseShape possibleCloseShape_ = InitializePossibleCloseShape();
            int num = 0;
            int index = 0;
            while (list4.ToList().Count > 0)
            {
                bool flag2 = false;
                CloseShapeObject closeShapeObject3 = list4[index];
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
                        IDrawObject? drawObject2 = ShapeHelper.Smethod52(idrawObject_, bool_0: false, bool_1: true, list3);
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
                        IDrawObject? drawObject3 = ShapeHelper.Smethod52(idrawObject_3, bool_0: true, bool_1: false, list3);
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
                    list5.Add(possibleCloseShape_);
                    _ = list4.Remove(closeShapeObject3);
                    num = 0;
                    index = 0;
                    possibleCloseShape_ = InitializePossibleCloseShape();
                    continue;
                }
                IDrawObject drawObject4 = possibleCloseShape_.OuterObjects.Last();
                _ = possibleCloseShape_.SheetObjects.Last();
                foreach (CloseShapeObject item6 in list4.ToList())
                {
                    if (!(item6.Id == closeShapeObject3.Id))
                    {
                        bool flag5 = false;
                        flag5 = (!closeShapeObject3.ConnectedAtSp) ? ShapeHelper.IsObjectsConnected(drawObject4, item6.OuterObject, bool0: true, bool1: false) : ShapeHelper.IsObjectsConnected(drawObject4, item6.OuterObject, bool0: false, bool1: true);
                        if (!flag5)
                        {
                            flag5 = drawObject4.Id == item6.OuterObject.Id;
                        }
                        if (flag5)
                        {
                            flag2 = true;
                            possibleCloseShape_.OuterObjects.Add(item6.OuterObject);
                            possibleCloseShape_.SheetObjects.Add(item6.SheetObject);
                            possibleCloseShape_.AllObjects.Add(item6.OuterObject);
                            possibleCloseShape_.AllObjects.Add(item6.SheetObject);
                            list5.Add(possibleCloseShape_);
                        }
                        if (flag2)
                        {
                            GetMissingSheetObjects(ref possibleCloseShape_, ref list_, closeShapeObject3.ConnectedAtSp);
                            _ = list4.Remove(closeShapeObject3);
                            _ = list4.Remove(item6);
                            num = 0;
                            index = 0;
                            possibleCloseShape_ = InitializePossibleCloseShape();
                            break;
                        }
                    }
                }
                if (!flag2)
                {
                    _ = list4.Remove(closeShapeObject3);
                    num = 0;
                    index = 0;
                    possibleCloseShape_ = InitializePossibleCloseShape();
                }
            }
            List<CloseShapeTool> list6 = [];
            foreach (PossibleCloseShape item7 in list5)
            {
                List<IDrawObject> list_3 = [.. item7.AllObjects.Distinct()];
                CloseShapeTool? closeShapeTool = CloseShapeTool.GetClosedShape(list_3, 0.5, bool0: false, bool1: false, bool2: false).FirstOrDefault();
                if (closeShapeTool != null)
                {
                    list6.Add(closeShapeTool);
                }
            }
            return list6;
        }

        public static UsedPortionTool CreateUsedPortionTool(CloseShapeTool closeShapeTool0, bool bool0)
        {
            UsedPortionTool usedPortionTool = new();
            ArgumentNullException.ThrowIfNull(closeShapeTool0);
            CloseShapeTool closeShapeTool = (CloseShapeTool)closeShapeTool0.Clone();
            closeShapeTool.IsOuterShape = bool0;
            usedPortionTool.CAMShapeParam.ClosedShapeOuterLayer = closeShapeTool;
            usedPortionTool.UpdateShapeLocation();
            return usedPortionTool;
        }

        public static List<IDrawObject> ConvertShapes(IReadOnlyList<IDrawObject> list0, ref bool bool0)
        {
            List<IDrawObject> list = [];
            ArgumentNullException.ThrowIfNull(list0);
            foreach (IDrawObject item in list0)
            {
                switch (item.ObjectType)
                {
                    case CommonEnums.eShape.Line or CommonEnums.eShape.Circle or CommonEnums.eShape.Arc or
                        CommonEnums.eShape.Rectangle or CommonEnums.eShape.PolyLine or CommonEnums.eShape.Polygon or
                        CommonEnums.eShape.Text or CommonEnums.eShape.ClosedShape or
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
                        list.Add(item);
                        break;
                    case CommonEnums.eShape.Spline:
                        {
                            bool0 = true;
                            List<IDrawObject> list2 = [];
                            List<UnitPoint> list3 = [.. item.GetPolyLine().PolyLineParam.Points];
                            while (list3.Count > 1)
                            {
                                IDrawObject drawObject = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(list3[0], list3[1]));
                                drawObject.ShapeParam.IsGenerated = item.ShapeParam.IsGenerated;
                                list2.Add(drawObject);
                                list3.RemoveAt(0);
                            }
                            list.AddRange(list2);
                            break;
                        }
                    case CommonEnums.eShape.Ellipse:
                        {
                            PolyLineTool polyLineTool = (PolyLineTool)ShapeFactory.CreateShape(CommonEnums.eShape.PolyLine, new PolyLineParameter(item.GetPolylinePoints(isAllPoints: true)));
                            polyLineTool.Id = item.Id;
                            list.Add(polyLineTool);
                            break;
                        }
                }
            }
            return list;
        }

        public static void ArrangeShapesInContinuousOrder(ref List<IDrawObject> list0, ref List<IDrawObject> list1, CommonEnums.eArc3PDirection eArc3PDirection0)
        {
            list0 = ShapeHelper.ArrangeShapesInContinuousOrder(list0, eArc3PDirection0);
            list1 = ShapeHelper.ArrangeShapesInContinuousOrder(list1, eArc3PDirection0);
        }

    }
}
