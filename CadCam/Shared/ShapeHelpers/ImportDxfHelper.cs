using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.Canvases;
using SteelsCAM.CadCam.DrawingDialogs;
using SteelsCAM.Localization;
using MessageBoxButtons = SteelsCAM.CadCam.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsCAM.CadCam.CommonEnums.MessageBoxIcon;
using MessageBoxResult = SteelsCAM.CadCam.CommonEnums.MessageBoxResult;

namespace SteelsCAM.CadCam.ShapeHelpers
{
    public class ImportDxfHelper
    {
        public static List<CAMShapeTool> RetriveCamShapesFromFilePath(string string_0) =>
            RetriveCamShapesFromFilePath(string_0, reportInvalidFormat: true);

        internal static List<CAMShapeTool> RetriveCamShapesFromFilePath(string string_0, bool reportInvalidFormat)
        {
            List<CAMShapeTool> list_0 = new();
            CAMShapeTool cAMShapeTool = RetriveCamShapeFromFilePath(string_0, out List<IDrawObject> list_1, bool_0: true, reportInvalidFormat);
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
                    list.RemoveAll((CAMShapeTool camshapeTool_0) => camshapeTool_0.BoundingBox.Height < CommonConstants.MMScan || camshapeTool_0.BoundingBox.Width < CommonConstants.MMScan);
                    if (list_0.Count == 0)
                    {
                        return list_0;
                    }
                    list.ForEach((CAMShapeTool camshapeTool_0) =>
                    {
                        list_0.Add(camshapeTool_0);
                    });
                }
            }
            else if (cAMShapeTool.BoundingBox.Width < CommonConstants.MMScan || cAMShapeTool.BoundingBox.Height < CommonConstants.MMScan)
            {
                list_0.Clear();
            }
            return list_0;
        }

        private static CAMShapeTool RetriveCamShapeFromFilePath(string string_0, out List<IDrawObject> list_0, bool bool_0,
            bool reportInvalidFormat)
        {
            List<IDrawObject> list = reportInvalidFormat
                ? StaticCanvas.OpenFile(string_0)
                : new DXFImportExportExtended().Open(string_0, reportInvalidFormat: false);
            list = list.FilterIdrawObjectsForInsertTool();
            list.RemoveAll((IDrawObject idrawObject_0) => idrawObject_0.ObjectType == CommonEnums.eShape.MText || idrawObject_0.ObjectType == CommonEnums.eShape.Text || idrawObject_0.ObjectType == CommonEnums.eShape.Insert || idrawObject_0.ObjectType == CommonEnums.eShape.Dimension);
            CAMShapeTool cAMShapeTool = new(list_0 = CorrectContourCommand.CorrectShapesForCam(list), bool_0);
            cAMShapeTool.Data = string_0;
            CAMShapeTool cAMShapeTool2 = cAMShapeTool;
            if (cAMShapeTool2 != null && cAMShapeTool2.CAMShapeParam.ClosedShapeOuterLayer != null)
            {
                double toleranceValue = Configuration.GetConfiguration().ToleranceValue;
                double num = 0.1 * CommonConstants.MMScan;
                if (toleranceValue > num)
                {
                    CAMShapeTool cAMShapeTool3 = new(cAMShapeTool2.GetDrawingObjects(), num, bool_0: true);
                    cAMShapeTool3.Data = cAMShapeTool2.Data;
                    cAMShapeTool3.DrawingFillColor = cAMShapeTool2.DrawingFillColor;
                    CAMShapeTool cAMShapeTool4 = cAMShapeTool3;
                    if (cAMShapeTool4 == null || cAMShapeTool4.CAMShapeParam.ClosedShapeOuterLayer == null)
                    {
                        list = GetAutoCorrectDrawObjects(cAMShapeTool2.GetDrawingObjects());
                        CAMShapeTool cAMShapeTool5 = new(list, toleranceValue, bool_0);
                        cAMShapeTool5.Data = string_0;
                        return cAMShapeTool5;
                    }
                }
                return cAMShapeTool2;
            }
            return cAMShapeTool2;
        }

        public static List<CAMShapeTool> RetriveCamShapesFromFilePath(List<IDrawObject> list_0)
        {
            return GetCamShapes(list_0);
        }

        public static List<IDrawObject> GetAutoCorrectDrawObjects(List<IDrawObject> list_0)
        {
            List<IDrawObject> list = ErrorDisplayCommand.CorrectObjectsForCloseshape(list_0, 0.001);
            if (list != null && list.Count > 0)
            {
                return list;
            }
            return list_0;
        }

        public static List<CAMShapeTool> GetCamShapes(List<IDrawObject> list_0)
        {
            Configuration configuration = Configuration.GetConfiguration();
            List<CloseShapeTool> closedShape = CloseShapeTool.GetClosedShape(list_0, configuration.ToleranceValue, bool_0: false, bool_1: false);
            if (closedShape.Count == 0)
            {
                return new List<CAMShapeTool>();
            }
            List<CloseShapeTool> openShapes = OpenShapeHelper.GetOpenShapes(list_0.Where((IDrawObject idrawObject_0) => idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.OpenShape).ToList());
            List<CloseShapeTool> markingShapes = MarkingHelper.GetMarkingShapes(list_0.Where((IDrawObject idrawObject_0) => idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.Marking).ToList());
            closedShape.AddRange(openShapes);
            closedShape.AddRange(markingShapes);
            List<CAMShapeTool> list = new();
            List<CloseShapeTool> list2 = closedShape.OrderByDescending((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.BoundingArea).ToList();
            int num;
            for (num = 0; num < list2.Count; num++)
            {
                List<CloseShapeTool> list3 = new();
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
                        List<CAMShapeTool> camShapes = GetCamShapes(list3.Where((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.OperationMode.Mode == CommonEnums.eOperationMode.Cutting).ToList());
                        if (camShapes.Count > 0)
                        {
                            foreach (CAMShapeTool item in camShapes.OrderBy((CAMShapeTool camshapeTool_0) => camshapeTool_0.BoundingArea))
                            {
                                List<CloseShapeTool> list4 = list3.Where((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.OperationMode.Mode == CommonEnums.eOperationMode.Marking).ToList();
                                foreach (CloseShapeTool item2 in list4)
                                {
                                    if (item.BoundingBox.Contains(item2.BoundingBox))
                                    {
                                        list3.Remove(item2);
                                        item.CAMShapeParam.MarkingShapes.Add(item2);
                                    }
                                }
                                List<CloseShapeTool> list5 = list3.Where((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.OperationMode.Mode == CommonEnums.eOperationMode.OpenShape).ToList();
                                foreach (CloseShapeTool item3 in list5)
                                {
                                    if (item.BoundingBox.Contains(item3.BoundingBox))
                                    {
                                        list3.Remove(item3);
                                        item.CAMShapeParam.OpenShapes.Add(item3);
                                    }
                                }
                                list.Add(item);
                            }
                            IEnumerable<CloseShapeTool> collection = list3.Where((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.OperationMode.Mode == CommonEnums.eOperationMode.Marking);
                            IEnumerable<CloseShapeTool> collection2 = list3.Where((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.OperationMode.Mode == CommonEnums.eOperationMode.OpenShape);
                            list.Last().CAMShapeParam.MarkingShapes.AddRange(collection);
                            list.Last().CAMShapeParam.OpenShapes.AddRange(collection2);
                        }
                    }
                }
            }
            return list;
        }

        public static List<CAMShapeTool> GetCamShapes(List<CloseShapeTool> list_0)
        {
            List<List<CloseShapeTool>> list = new();
            List<CloseShapeTool> list2 = list_0.OrderByDescending((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.BoundingBox.Area()).ToList();
            while (list2.Count > 0)
            {
                CloseShapeTool closeShapeTool = list2[0];
                List<CloseShapeTool> list3 = new();
                list3.Add(closeShapeTool);
                List<CloseShapeTool> list4 = list3;
                list2.RemoveAt(0);
                List<CloseShapeTool> list5 = new();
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
            List<CAMShapeTool> list6 = new();
            foreach (List<CloseShapeTool> item in list)
            {
                CAMShapeTool cAMShapeTool = CAMShapeTool.CreateCAMShape(item.Where((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.OperationMode.Mode == CommonEnums.eOperationMode.Cutting).SelectMany((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.CloseShapeParam.DrawingObjects).ToList());
                if (cAMShapeTool != null)
                {
                    if (cAMShapeTool != null && cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer != null)
                    {
                        list6.Add(cAMShapeTool);
                    }
                    continue;
                }
                return new List<CAMShapeTool>();
            }
            return list6;
        }

        internal static Task<MessageBoxResult> ShowFailedToLoadDXFSheetAsync(Avalonia.Controls.Window owner)
        {
            return DialogHelper.ShowOwnedMessageAsync(owner, LocalizedText.Get("Wpf.ucoptiondialog.FailedToAddDXFSheet"),
                LocalizedText.Get("Wpf.ucoptiondialog.ImportDxf"), MessageBoxButtons.Ok, MessageBoxIcon.Warning);
        }

        public static bool IsObjectsIntersecting(IDrawObject idrawObject_0, IDrawObject idrawObject_1, ref UnitPoint unitPoint_0)
        {
            UnitPoint iP = UnitPoint.Empty;
            UnitPoint iP2 = UnitPoint.Empty;
            if (idrawObject_0.ObjectType == CommonEnums.eShape.Line && idrawObject_1.ObjectType == CommonEnums.eShape.Line)
            {
                int num = IntersectionHelper.LineLineIntersection((idrawObject_0 as LineTool).LineParam, (idrawObject_1 as LineTool).LineParam, CommonConstants.IntersectionTestTolerance, ref iP);
                if (num > 0)
                {
                    unitPoint_0 = iP;
                    return true;
                }
            }
            else if (idrawObject_0.ObjectType == CommonEnums.eShape.Line && idrawObject_1.ObjectType == CommonEnums.eShape.Curve)
            {
                int num2 = IntersectionHelper.CurveLineIntersection((idrawObject_1 as CurveTool).CurveParam, (idrawObject_0 as LineTool).LineParam, CommonConstants.IntersectionTestTolerance, ref iP, ref iP2);
                if (num2 > 0)
                {
                    unitPoint_0 = iP;
                    return true;
                }
            }
            else if (idrawObject_0.ObjectType == CommonEnums.eShape.Curve && idrawObject_1.ObjectType == CommonEnums.eShape.Line)
            {
                int num3 = IntersectionHelper.CurveLineIntersection((idrawObject_0 as CurveTool).CurveParam, (idrawObject_1 as LineTool).LineParam, CommonConstants.IntersectionTestTolerance, ref iP, ref iP2);
                if (num3 > 0)
                {
                    unitPoint_0 = iP;
                    return true;
                }
            }
            else if (idrawObject_0.ObjectType == CommonEnums.eShape.Curve && idrawObject_1.ObjectType == CommonEnums.eShape.Curve)
            {
                int num4 = IntersectionHelper.CurveCurveIntersection((idrawObject_0 as CurveTool).CurveParam, (idrawObject_1 as CurveTool).CurveParam, CommonConstants.IntersectionTestTolerance, ref iP, ref iP2);
                if (num4 > 0)
                {
                    unitPoint_0 = iP;
                    return true;
                }
            }
            else if (idrawObject_0.ObjectType == CommonEnums.eShape.Circle && idrawObject_1.ObjectType == CommonEnums.eShape.Line)
            {
                UnitPoint ciP = UnitPoint.Empty;
                UnitPoint ciP2 = UnitPoint.Empty;
                int num5 = IntersectionHelper.CircleLineIntersection((idrawObject_0 as CircleTool).CircleParam, (idrawObject_1 as LineTool).LineParam, ref iP, ref iP2, ref ciP, ref ciP2);
                if (num5 > 0)
                {
                    unitPoint_0 = iP;
                    return true;
                }
            }
            return false;
        }

        public static void RemoveIntersection(ref List<IDrawObject> list_0, ref List<IDrawObject> list_1)
        {
            UnitPoint empty = UnitPoint.Empty;
            bool flag = false;
            foreach (IDrawObject item in list_1)
            {
                foreach (IDrawObject item2 in list_0)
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
                    int num = list_1.IndexOf(item);
                    int num2 = list_0.IndexOf(item2);
                    list_1.Remove(item);
                    list_1.InsertRange(num, collection);
                    list_0.Remove(item2);
                    list_0.InsertRange(num2, collection2);
                    num = ShapeHelper.GetNextIndex(num, list_1.Count);
                    list_1 = ShapeHelper.ReOrderShapes(num, list_1);
                    num2 = ShapeHelper.GetNextIndex(num2, list_0.Count);
                    list_0 = ShapeHelper.ReOrderShapes(num2, list_0);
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
                RemoveIntersection(ref list_0, ref list_1);
            }
        }

        public static void SplitOverlappingObjects(ref List<IDrawObject> list_0, ref List<IDrawObject> list_1)
        {
            bool flag = false;
            double double_ = 0.01;
            foreach (IDrawObject item4 in list_1)
            {
                if (item4.ObjectType != CommonEnums.eShape.Line)
                {
                    continue;
                }
                foreach (IDrawObject item5 in list_0)
                {
                    if (item5.ObjectType != CommonEnums.eShape.Line)
                    {
                        continue;
                    }
                    CommonEnums.LineOverLapType lineOverLapType = LineHelper.IsLinesOverlapping((item4 as LineTool).LineParam, (item5 as LineTool).LineParam);
                    if (lineOverLapType == CommonEnums.LineOverLapType.Line1FullyInsideLine2)
                    {
                        List<IDrawObject> list = new();
                        LineTool lineTool = item4 as LineTool;
                        LineTool lineTool2 = item5 as LineTool;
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
                        int num = list_0.IndexOf(item5);
                        list_0.Remove(item5);
                        list_0.InsertRange(num, list);
                        num = ShapeHelper.GetNextIndex(num, list_0.Count);
                        list_0 = ShapeHelper.ReOrderShapes(num, list_0);
                        int int_ = list_1.IndexOf(item4);
                        int_ = ShapeHelper.GetNextIndex(int_, list_1.Count);
                        list_1 = ShapeHelper.ReOrderShapes(int_, list_1);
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
                SplitOverlappingObjects(ref list_0, ref list_1);
            }
        }

        public static void GetMissingSheetObjects(ref PossibleCloseShape possibleCloseShape_0, ref List<IDrawObject> list_0, bool bool_0)
        {
            for (int i = 0; i < possibleCloseShape_0.SheetObjects.ToList().Count && i != possibleCloseShape_0.SheetObjects.ToList().Count - 1; i++)
            {
                IDrawObject idrawObject_ = possibleCloseShape_0.SheetObjects[i];
                int index = (i + 1) % possibleCloseShape_0.SheetObjects.ToList().Count;
                IDrawObject idrawObject_2 = possibleCloseShape_0.SheetObjects[index];
                if (bool_0)
                {
                    if (!ShapeHelper.IsObjectsConnected(idrawObject_, idrawObject_2, bool_0: false, bool_1: true))
                    {
                        IDrawObject drawObject = ShapeHelper.smethod_52(idrawObject_, bool_0: false, bool_1: true, list_0);
                        if (drawObject != null)
                        {
                            possibleCloseShape_0.SheetObjects.Insert(index, drawObject);
                            possibleCloseShape_0.AllObjects.Add(drawObject);
                            list_0.Remove(drawObject);
                        }
                    }
                }
                else if (!ShapeHelper.IsObjectsConnected(idrawObject_, idrawObject_2, bool_0: true, bool_1: false))
                {
                    IDrawObject drawObject2 = ShapeHelper.smethod_52(idrawObject_, bool_0: true, bool_1: false, list_0);
                    if (drawObject2 != null)
                    {
                        possibleCloseShape_0.SheetObjects.Insert(index, drawObject2);
                        possibleCloseShape_0.AllObjects.Add(drawObject2);
                        list_0.Remove(drawObject2);
                    }
                }
            }
        }

        public static PossibleCloseShape InitializePossibleCloseShape()
        {
            PossibleCloseShape possibleCloseShape = new();
            possibleCloseShape.SheetObjects = new List<IDrawObject>();
            possibleCloseShape.OuterObjects = new List<IDrawObject>();
            possibleCloseShape.AllObjects = new List<IDrawObject>();
            return possibleCloseShape;
        }

        public static List<CloseShapeTool> GetUsedOuterCloseShapes(CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1)
        {
            List<IDrawObject> list_ = closeShapeTool_0.CloseShapeParam.DrawingObjects.CloneWithSameId();
            List<IDrawObject> list_2 = closeShapeTool_1.CloseShapeParam.DrawingObjects.CloneWithSameId();
            bool bool_ = false;
            List<IDrawObject> list = ConvertShapes(list_2, ref bool_);
            if (list != null && list.Count > 0)
            {
                if (bool_)
                {
                    List<IDrawObject> list2 = ErrorDisplayCommand.CorrectObjectsForCloseshape(list, 0.001);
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
                            list_2.Remove(item3);
                            list_.Remove(item4);
                            break;
                        }
                    }
                }
            }
            new List<IDrawObject>();
            List<IDrawObject> list3 = new();
            List<CloseShapeObject> list4 = new();
            foreach (IDrawObject item5 in list_2)
            {
                bool flag = false;
                IDrawObject drawObject = ShapeHelper.smethod_52(item5, bool_0: true, bool_1: true, list_);
                if (drawObject != null)
                {
                    flag = true;
                    CloseShapeObject closeShapeObject = new();
                    closeShapeObject.Id = Guid.NewGuid().ToString();
                    closeShapeObject.OuterObject = item5;
                    closeShapeObject.SheetObject = drawObject;
                    closeShapeObject.ConnectedAtSp = true;
                    CloseShapeObject item = closeShapeObject;
                    list4.Add(item);
                    list_.Remove(drawObject);
                }
                drawObject = ShapeHelper.smethod_52(item5, bool_0: false, bool_1: false, list_);
                if (drawObject != null)
                {
                    flag = true;
                    CloseShapeObject closeShapeObject2 = new();
                    closeShapeObject2.Id = Guid.NewGuid().ToString();
                    closeShapeObject2.OuterObject = item5;
                    closeShapeObject2.SheetObject = drawObject;
                    closeShapeObject2.ConnectedAtSp = false;
                    CloseShapeObject item2 = closeShapeObject2;
                    list4.Add(item2);
                    list_.Remove(drawObject);
                }
                if (!flag)
                {
                    list3.Add(item5);
                }
            }
            List<PossibleCloseShape> list5 = new();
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
                        IDrawObject drawObject2 = ShapeHelper.smethod_52(idrawObject_, bool_0: false, bool_1: true, list3);
                        if (drawObject2 != null)
                        {
                            possibleCloseShape_.OuterObjects.Add(drawObject2);
                            possibleCloseShape_.AllObjects.Add(drawObject2);
                            idrawObject_ = drawObject2;
                            IDrawObject idrawObject_2 = possibleCloseShape_.SheetObjects.Last();
                            if (!ShapeHelper.IsObjectsConnected(drawObject2, idrawObject_2, bool_0: false, bool_1: false))
                            {
                                list3.Remove(drawObject2);
                                continue;
                            }
                            list3.Remove(drawObject2);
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
                        IDrawObject drawObject3 = ShapeHelper.smethod_52(idrawObject_3, bool_0: true, bool_1: false, list3);
                        if (drawObject3 != null)
                        {
                            possibleCloseShape_.OuterObjects.Add(drawObject3);
                            possibleCloseShape_.AllObjects.Add(drawObject3);
                            idrawObject_3 = drawObject3;
                            IDrawObject idrawObject_4 = possibleCloseShape_.SheetObjects.Last();
                            if (!ShapeHelper.IsObjectsConnected(drawObject3, idrawObject_4, bool_0: true, bool_1: true))
                            {
                                list3.Remove(drawObject3);
                                continue;
                            }
                            list3.Remove(drawObject3);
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
                    list4.Remove(closeShapeObject3);
                    num = 0;
                    index = 0;
                    possibleCloseShape_ = InitializePossibleCloseShape();
                    continue;
                }
                IDrawObject drawObject4 = possibleCloseShape_.OuterObjects.Last();
                possibleCloseShape_.SheetObjects.Last();
                foreach (CloseShapeObject item6 in list4.ToList())
                {
                    if (!(item6.Id == closeShapeObject3.Id))
                    {
                        bool flag5 = false;
                        flag5 = (!closeShapeObject3.ConnectedAtSp) ? ShapeHelper.IsObjectsConnected(drawObject4, item6.OuterObject, bool_0: true, bool_1: false) : ShapeHelper.IsObjectsConnected(drawObject4, item6.OuterObject, bool_0: false, bool_1: true);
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
                            list4.Remove(closeShapeObject3);
                            list4.Remove(item6);
                            num = 0;
                            index = 0;
                            possibleCloseShape_ = InitializePossibleCloseShape();
                            break;
                        }
                    }
                }
                if (!flag2)
                {
                    list4.Remove(closeShapeObject3);
                    num = 0;
                    index = 0;
                    possibleCloseShape_ = InitializePossibleCloseShape();
                }
            }
            List<CloseShapeTool> list6 = new();
            foreach (PossibleCloseShape item7 in list5)
            {
                List<IDrawObject> list_3 = item7.AllObjects.Distinct().ToList();
                CloseShapeTool closeShapeTool = CloseShapeTool.GetClosedShape(list_3, 0.5, bool_0: false, bool_1: false, bool_2: false).FirstOrDefault();
                if (closeShapeTool != null)
                {
                    list6.Add(closeShapeTool);
                }
            }
            return list6;
        }

        public static UsedPortionTool CreateUsedPortionTool(CloseShapeTool closeShapeTool_0, bool bool_0)
        {
            UsedPortionTool usedPortionTool = new();
            CloseShapeTool closeShapeTool = closeShapeTool_0.Clone() as CloseShapeTool;
            closeShapeTool.IsOuterShape = bool_0;
            usedPortionTool.CAMShapeParam.ClosedShapeOuterLayer = closeShapeTool;
            usedPortionTool.UpdateShapeLocation();
            return usedPortionTool;
        }

        public static List<IDrawObject> ConvertShapes(List<IDrawObject> list_0, ref bool bool_0)
        {
            List<IDrawObject> list = new();
            foreach (IDrawObject item in list_0)
            {
                switch (item.ObjectType)
                {
                    default:
                        list.Add(item);
                        break;
                    case CommonEnums.eShape.Spline:
                        {
                            bool_0 = true;
                            List<IDrawObject> list2 = new();
                            List<UnitPoint> list3 = item.GetPolyLine().PolyLineParam.Points.ToList();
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

        public static void ArrangeShapesInContinuousOrder(ref List<IDrawObject> list_0, ref List<IDrawObject> list_1, CommonEnums.eArc3PDirection eArc3PDirection_0)
        {
            list_0 = ShapeHelper.ArrangeShapesInContinuousOrder(list_0, eArc3PDirection_0);
            list_1 = ShapeHelper.ArrangeShapesInContinuousOrder(list_1, eArc3PDirection_0);
        }

    }
}
