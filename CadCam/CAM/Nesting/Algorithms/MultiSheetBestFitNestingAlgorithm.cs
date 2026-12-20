using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using Avalonia.Threading;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.Canvases;
using SteelsCAM.CommonResources;
using SteelsCAM.DrawingGeometry;
using MessageBoxButtons = SteelsCAM.CadCam.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsCAM.CadCam.CommonEnums.MessageBoxIcon;
using MessageBoxResult = SteelsCAM.CadCam.CommonEnums.MessageBoxResult;
using SteelsCAM.Data;
using SteelsCAM.CadCam.CAM.Sheets;

namespace SteelsCAM.CadCam.CAM.Nesting.Algorithms
{
    public class MultiSheetBestFitNestingAlgorithm : INestingAlgorithm
    {
        private int int_0 = 4;

        private RectangleF rectangleF_0;

        private UnitPoint unitPoint_0;

        private double double_0;

        private double double_1;

        private double double_2;

        private double double_3;

        private double double_4;

        private double double_5;

        private double double_6 = 1.0;

        private double double_7 = 2.0;

        private double double_8 = 10.0;

        private double double_9 = 10.0;

        private double double_10;

        private double double_11;

        private double double_12;

        private double double_13;

        private int int_1 = 1;

        private int int_2 = 1;

        private int int_3;

        private int int_4;

        private NestingTaskContext nestingTaskContext_0;

        [CompilerGenerated]
        private RectangleF rectangleF_1;

        public RectangleF CanvasRectangle
        {
            [CompilerGenerated]
            get
            {
                return rectangleF_1;
            }
            [CompilerGenerated]
            set
            {
                rectangleF_1 = value;
            }
        }

        public RectangleF SheetRectangle
        {
            get
            {
                return rectangleF_0;
            }
            set
            {
                rectangleF_0 = value;
            }
        }

        public List<CAMShapeTool> GetNestedShapes(List<CAMShapeTool> lstCloseShapes, ICanvas canvas, NestingTaskContext nestingTaskContext)
        {
            int_3 = lstCloseShapes.Count;
            nestingTaskContext_0 = nestingTaskContext;
            CamCanvas wPFCamCanvas = canvas as CamCanvas;
            bool isAddPart = wPFCamCanvas.IsAddPart;
            List<string> multiSheetFileNames = wPFCamCanvas.MultiSheetFileNames;
            int int_ = 0;
            if (isAddPart)
            {
                if (wPFCamCanvas.SelectedPanel != null)
                {
                    int_ = multiSheetFileNames.IndexOf(wPFCamCanvas.SelectedPanel.Name);
                }
                return GetNestedShapesExtendedForAddPart(lstCloseShapes, canvas, multiSheetFileNames, int_, bool_0: true);
            }
            return GetNestedShapesExtended(lstCloseShapes, canvas, bool_0: false);
        }

        public List<CAMShapeTool> GetNestedShapesExtended(List<CAMShapeTool> list_0, ICanvas icanvas_0, bool bool_0)
        {
            if (!(icanvas_0 is CamCanvas wPFCamCanvas))
            {
                return new List<CAMShapeTool>();
            }
            double_3 = wPFCamCanvas.ConfigurationSettings.SheetTopMargin;
            double_2 = wPFCamCanvas.ConfigurationSettings.SheetLeftMargin;
            double_4 = wPFCamCanvas.ConfigurationSettings.SheetBottomMargin;
            double_5 = wPFCamCanvas.ConfigurationSettings.SheetRightMargin;
            unitPoint_0 = new UnitPoint(double_2, double_4);
            double_0 = wPFCamCanvas.ConfigurationSettings.SheetHeight - double_3 - double_4;
            double_1 = wPFCamCanvas.ConfigurationSettings.SheetWidth - double_2 - double_5;
            double_6 = wPFCamCanvas.ConfigurationSettings.DistanceBetweenShapes / 2.0;
            double_7 = wPFCamCanvas.ConfigurationSettings.CuttingOffset / 2.0;
            int_0 = wPFCamCanvas.ConfigurationSettings.NoOfRotations;
            double_10 = wPFCamCanvas.ConfigurationSettings.FirstRotation;
            double_11 = wPFCamCanvas.ConfigurationSettings.SecondRotation;
            double_12 = wPFCamCanvas.ConfigurationSettings.ThirdRotation;
            double_13 = wPFCamCanvas.ConfigurationSettings.FourthRotation;
            double_8 = wPFCamCanvas.ConfigurationSettings.HorizontalScanDistance;
            double_9 = wPFCamCanvas.ConfigurationSettings.VerticalScanDistance;
            rectangleF_0 = new RectangleF(0.0, 0.0, double_1, double_0);
            int_1 = (wPFCamCanvas.ConfigurationSettings.ShapesDisplayCount == 0) ? 1 : wPFCamCanvas.ConfigurationSettings.ShapesDisplayCount;
            IDrawObject.BoundingRectCount = 0;
            CanvasRectangle = wPFCamCanvas.CanvasRect;
            Dictionary<string, List<CAMShapeTool>> dictionary = new();
            Dictionary<string, List<CAMShapeTool>> dictionary2 = new();
            smethod_9(ref list_0);
            UnitPoint unitPoint_ = new(0.0, 0.0);
            smethod_6(ref list_0, unitPoint_);
            smethod_9(ref list_0);
            List<CAMShapeTool> list = (from cAMShapeTool7 in list_0.Distinct(new CAMShapeIDComparer())
                                       orderby cAMShapeTool7.Area() descending
                                       select cAMShapeTool7).ToList();
            List<NestingShapeQuantity> list2 = new();
            using (List<CAMShapeTool>.Enumerator enumerator = list.GetEnumerator())
            {
                while (enumerator.MoveNext())
                {
                    Func<CAMShapeTool, bool> func = null;
                    CAMShapeTool camshapeTool_0 = enumerator.Current;
                    NestingShapeQuantity nestingShapeQuantity = new();
                    nestingShapeQuantity.Camshape = camshapeTool_0;
                    List<CAMShapeTool> source = list_0;
                    func = (CAMShapeTool cAMShapeTool7) => cAMShapeTool7.Id == camshapeTool_0.Id;
                    nestingShapeQuantity.Quantity = source.Where(func).Count();
                    nestingShapeQuantity.Nested = 0;
                    list2.Add(nestingShapeQuantity);
                }
            }
            bool bool_1 = false;
            double num = double_7 + double_6;
            int num2 = 0;
            while (true)
            {
                if (num2 < list.Count)
                {
                    CAMShapeTool camshapeTool_1 = new ShapeHelperExtended().OffsetCamShape(list[num2], double_7, out bool_1);
                    if (!smethod_8(bool_1))
                    {
                        break;
                    }
                    CAMShapeTool camshapeTool_2 = ShapeHelperExtended.OffsetCamShape_Test(list[num2], num, out bool_1);
                    List<CAMShapeTool> list_2 = method_5(camshapeTool_1);
                    dictionary.Add(list[num2].Id, list_2);
                    List<CAMShapeTool> list_3 = method_5(camshapeTool_2);
                    dictionary2.Add(list[num2].Id, list_3);
                    smethod_9(ref list_2);
                    smethod_9(ref list_3);
                    UnitPoint unitPoint_2 = new(0.0, 0.0);
                    smethod_6(ref list_2, unitPoint_2);
                    smethod_6(ref list_3, unitPoint_2);
                    smethod_9(ref list_2);
                    smethod_9(ref list_3);
                    num2++;
                    continue;
                }
                UnitPoint unitPoint = UnitPoint.Empty;
                for (int num3 = 0; num3 < list2.Count; num3++)
                {
                    NestingShapeQuantity nestingShapeQuantity2 = list2[num3];
                    string id = nestingShapeQuantity2.Camshape.Id;
                    CAMShapeTool[,] array = new CAMShapeTool[nestingShapeQuantity2.Quantity, int_0];
                    CAMShapeTool[,] array2 = new CAMShapeTool[nestingShapeQuantity2.Quantity, int_0];
                    for (int num4 = 0; num4 < nestingShapeQuantity2.Quantity; num4++)
                    {
                        string uniqueID = IDrawObject.GenerateNewID("CAM");
                        List<CAMShapeTool> list3 = dictionary2[id];
                        List<CAMShapeTool> list4 = dictionary[id];
                        for (int num5 = 0; num5 < list3.Count; num5++)
                        {
                            CAMShapeTool cAMShapeTool = (CAMShapeTool)list3[num5].Clone();
                            cAMShapeTool.Id = list3[num5].Id;
                            cAMShapeTool.UniqueID = uniqueID;
                            cAMShapeTool.Rotation = num5 + 1;
                            array[num4, num5] = cAMShapeTool;
                            CAMShapeTool cAMShapeTool2 = (CAMShapeTool)list4[num5].Clone();
                            cAMShapeTool2.Id = list4[num5].Id;
                            cAMShapeTool2.UniqueID = uniqueID;
                            cAMShapeTool2.Rotation = num5 + 1;
                            array2[num4, num5] = cAMShapeTool2;
                        }
                    }
                    int length = array2.GetLength(0);
                    for (int num6 = 0; num6 < length; num6++)
                    {
                        for (int num7 = 0; num7 < int_0; num7++)
                        {
                            array2[num6, num7].CAMShapeParam.ClosedShapeInnerObjects.Sort(new CloseShapeLocationComparer());
                            array[num6, num7].CAMShapeParam.ClosedShapeInnerObjects.Sort(new CloseShapeLocationComparer());
                        }
                    }
                    list2[num3].ArrObjectsForNestingCopy = array;
                    list2[num3].ArrObjectsForNesting = array2;
                }
                List<CAMShapeTool> list5 = new();
                List<CAMShapeTool> list6 = new();
                List<CAMShapeTool> list7 = new();
                bool flag = false;
                Dictionary<string, CAMShapeTool> dictionary_ = new();
                Dictionary<string, CAMShapeTool> dictionary_2 = new();
                List<CAMShapeTool> list_4 = new();
                wPFCamCanvas.IsAddPart = bool_0;
                wPFCamCanvas.isManualNesting = false;
                if (bool_1)
                {
                    while (list2.Sum((NestingShapeQuantity nestingShapeQuantity5) => nestingShapeQuantity5.Remaining) > 0)
                    {
                        list2.RemoveAll((NestingShapeQuantity nestingShapeQuantity5) => nestingShapeQuantity5.Remaining == 0);
                        bool flag2 = true;
                        wPFCamCanvas.CurrentSheetReplicateCount = 1;
                        for (int num8 = 0; num8 < list2.Count; num8++)
                        {
                            NestingShapeQuantity nestingShapeQuantity3 = list2[num8];
                            CAMShapeTool[,] arrObjectsForNestingCopy = nestingShapeQuantity3.ArrObjectsForNestingCopy;
                            CAMShapeTool[,] arrObjectsForNesting = nestingShapeQuantity3.ArrObjectsForNesting;
                            for (int num9 = nestingShapeQuantity3.Nested; num9 < nestingShapeQuantity3.Quantity; num9++)
                            {
                                method_1(wPFCamCanvas);
                                if (!wPFCamCanvas.IsCancelNesting)
                                {
                                    if (num8 == 0 && flag2)
                                    {
                                        flag2 = false;
                                        list5.Clear();
                                        list_4.Clear();
                                        dictionary_2.Clear();
                                        dictionary_.Clear();
                                        list6.Clear();
                                        list7.Clear();
                                        list5.Clear();
                                        wPFCamCanvas.DataModel.DeleteAllObject();
                                        int num10 = method_18(arrObjectsForNestingCopy);
                                        if (num10 != -1)
                                        {
                                            num10--;
                                            CAMShapeTool cAMShapeTool3 = arrObjectsForNestingCopy[num9, num10];
                                            cAMShapeTool3.IsSelected = false;
                                            CAMShapeTool cAMShapeTool4 = arrObjectsForNesting[num9, num10];
                                            unitPoint = new UnitPoint(cAMShapeTool3.CurrentLocation.Location);
                                            if (!bool_1)
                                            {
                                            }
                                            cAMShapeTool4.MoveShape(unitPoint);
                                            cAMShapeTool4.IsSelected = false;
                                            cAMShapeTool4.ShapeIndex = cAMShapeTool3.ShapeIndex;
                                            cAMShapeTool4.HoleIndex = cAMShapeTool3.HoleIndex;
                                            if (cAMShapeTool4.ShapeIndex != -1)
                                            {
                                                list7[cAMShapeTool4.ShapeIndex].CAMShapeParam.ClosedShapeInnerObjects[cAMShapeTool4.HoleIndex].Children.Add(cAMShapeTool4);
                                            }
                                            list5.Add(cAMShapeTool3);
                                            if (cAMShapeTool3.HasHoles)
                                            {
                                                list6.Add(cAMShapeTool3);
                                                list7.Add(cAMShapeTool4);
                                            }
                                            method_4(wPFCamCanvas, cAMShapeTool4);
                                            list_4 = arrObjectsForNestingCopy.Cast<CAMShapeTool>().Skip(int_0 * num9).Take(int_0)
                                                .ToList();
                                            list_4.ForEach((CAMShapeTool cAMShapeTool7) =>
                                            {
                                                cAMShapeTool7.UpdateMeasurements();
                                            });
                                            if (list2.Sum((NestingShapeQuantity nestingShapeQuantity5) => nestingShapeQuantity5.Remaining) >= 2)
                                            {
                                                list2[num8].Nested++;
                                                continue;
                                            }
                                            method_2(wPFCamCanvas);
                                            wPFCamCanvas.CurrentSheetName = method_7(wPFCamCanvas);
                                            return new List<CAMShapeTool>();
                                        }
                                        Dispatcher.UIThread.Invoke(() =>
                                        {
                                            Common.ShowMessage(CommonFunction.GetUIMessage("SHAPE_OUT_OF_SHEET"), CommonFunction.GetUIMessage("OUT_OF_SHEET"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
                                        });
                                        wPFCamCanvas.isManualNesting = true;
                                        return new List<CAMShapeTool>();
                                    }
                                    smethod_0(ref list_4, ref dictionary_, ref dictionary_2);
                                    list_4.Clear();
                                    List<int> list8 = new();
                                    for (int num11 = 0; num11 < int_0; num11++)
                                    {
                                        CAMShapeTool cAMShapeTool5 = arrObjectsForNestingCopy[num9, num11];
                                        cAMShapeTool5.UpdateMeasurements();
                                        if (!NestingHelper.IsShapeInsideSheet(ref rectangleF_0, cAMShapeTool5))
                                        {
                                            continue;
                                        }
                                        if (!method_16(list6, list5, cAMShapeTool5, dictionary_2, dictionary_))
                                        {
                                            int int_6 = smethod_1(list5, ref dictionary_, cAMShapeTool5);
                                            flag = !method_11(list5, cAMShapeTool5, int_6);
                                        }
                                        else
                                        {
                                            flag = false;
                                        }
                                        if (flag)
                                        {
                                            if (num11 == int_0 - 1)
                                            {
                                                break;
                                            }
                                            continue;
                                        }
                                        list_4.Add(cAMShapeTool5);
                                        list8.Add(num11);
                                        if (cAMShapeTool5.CAMShapeParam.ClosedShapeOuterLayer.IsCircle)
                                        {
                                            break;
                                        }
                                    }
                                    if (list_4.Count > 0)
                                    {
                                        int num10 = smethod_10(list_4);
                                        num10--;
                                        CAMShapeTool cAMShapeTool3 = arrObjectsForNestingCopy[num9, num10];
                                        cAMShapeTool3.IsSelected = false;
                                        CAMShapeTool cAMShapeTool4 = arrObjectsForNesting[num9, num10];
                                        unitPoint = new UnitPoint(cAMShapeTool3.CurrentLocation.Location);
                                        cAMShapeTool4.MoveShape(unitPoint);
                                        cAMShapeTool4.IsSelected = false;
                                        cAMShapeTool4.ShapeIndex = cAMShapeTool3.ShapeIndex;
                                        cAMShapeTool4.HoleIndex = cAMShapeTool3.HoleIndex;
                                        if (cAMShapeTool4.ShapeIndex != -1)
                                        {
                                            list7[cAMShapeTool4.ShapeIndex].CAMShapeParam.ClosedShapeInnerObjects[cAMShapeTool4.HoleIndex].Children.Add(cAMShapeTool4);
                                        }
                                        list5.Add(cAMShapeTool3);
                                        if (cAMShapeTool3.HasHoles)
                                        {
                                            list6.Add(cAMShapeTool3);
                                            list7.Add(cAMShapeTool4);
                                        }
                                        if (num9 % int_1 == 0)
                                        {
                                            method_3(wPFCamCanvas, cAMShapeTool4);
                                        }
                                        else
                                        {
                                            method_4(wPFCamCanvas, cAMShapeTool4);
                                        }
                                        list2[num8].Nested += wPFCamCanvas.CurrentSheetReplicateCount;
                                    }
                                    if (!flag || list_4.Count != 0)
                                    {
                                        if (list2[num8].Remaining == 0)
                                        {
                                            if (num8 == list2.Count - 1)
                                            {
                                                method_2(wPFCamCanvas);
                                                wPFCamCanvas.CurrentSheetName = method_7(wPFCamCanvas);
                                                flag2 = true;
                                            }
                                            num8--;
                                            break;
                                        }
                                        continue;
                                    }
                                    if (num8 == list2.Count - 1)
                                    {
                                        method_2(wPFCamCanvas);
                                        List<int> list9 = new();
                                        List<int> list10 = new();
                                        for (int num12 = 0; num12 < list2.Count; num12++)
                                        {
                                            NestingShapeQuantity nestingShapeQuantity_0 = list2[num12];
                                            int num13 = wPFCamCanvas.DataModel.DrawingObjects.Where((IDrawObject idrawObject_0) => idrawObject_0.Id == nestingShapeQuantity_0.Camshape.Id).Count();
                                            if (num13 > 0)
                                            {
                                                int item = nestingShapeQuantity_0.Remaining / num13;
                                                list9.Add(item);
                                            }
                                            list10.Add(num13);
                                        }
                                        if (list9.Count > 0)
                                        {
                                            int num14 = list9.Min();
                                            if (num14 > 0)
                                            {
                                                for (int num15 = 0; num15 < list2.Count; num15++)
                                                {
                                                    list2[num15].Nested += list10[num15] * num14;
                                                }
                                            }
                                            wPFCamCanvas.CurrentSheetReplicateCount = num14 + 1;
                                            method_0(wPFCamCanvas.DataModel.DrawingObjects.Count * num14);
                                        }
                                        wPFCamCanvas.CurrentSheetName = method_7(wPFCamCanvas);
                                        int_2++;
                                        wPFCamCanvas.IsAddPart = bool_0;
                                        flag2 = true;
                                    }
                                    for (int num16 = 0; num16 < int_0; num16++)
                                    {
                                        smethod_2(arrObjectsForNesting[num9, num16], 0.0, 0.0);
                                        smethod_2(arrObjectsForNestingCopy[num9, num16], 0.0, 0.0);
                                    }
                                    break;
                                }
                                method_2(wPFCamCanvas);
                                wPFCamCanvas.CurrentSheetName = method_7(wPFCamCanvas);
                                return new List<CAMShapeTool>();
                            }
                        }
                    }
                }
                else
                {
                    double double_ = double_6;
                    while (list2.Sum((NestingShapeQuantity nestingShapeQuantity5) => nestingShapeQuantity5.Remaining) > 0)
                    {
                        list2.RemoveAll((NestingShapeQuantity nestingShapeQuantity5) => nestingShapeQuantity5.Remaining == 0);
                        bool flag3 = true;
                        for (int num17 = 0; num17 < list2.Count; num17++)
                        {
                            NestingShapeQuantity nestingShapeQuantity4 = list2[num17];
                            CAMShapeTool[,] arrObjectsForNestingCopy2 = nestingShapeQuantity4.ArrObjectsForNestingCopy;
                            CAMShapeTool[,] arrObjectsForNesting2 = nestingShapeQuantity4.ArrObjectsForNesting;
                            for (int num18 = nestingShapeQuantity4.Nested; num18 < nestingShapeQuantity4.Quantity; num18++)
                            {
                                if (!wPFCamCanvas.IsCancelNesting)
                                {
                                    if (num17 == 0 && flag3)
                                    {
                                        flag3 = false;
                                        list5.Clear();
                                        list_4.Clear();
                                        dictionary_2.Clear();
                                        dictionary_.Clear();
                                        list6.Clear();
                                        list7.Clear();
                                        list5.Clear();
                                        wPFCamCanvas.DataModel.DeleteAllObject();
                                        int num10 = method_18(arrObjectsForNestingCopy2);
                                        if (num10 != -1)
                                        {
                                            num10--;
                                            CAMShapeTool cAMShapeTool3 = arrObjectsForNestingCopy2[num18, num10];
                                            cAMShapeTool3.IsSelected = false;
                                            CAMShapeTool cAMShapeTool4 = arrObjectsForNesting2[num18, num10];
                                            unitPoint = new UnitPoint(cAMShapeTool3.CurrentLocation.Location);
                                            if (double_6 > 0.0)
                                            {
                                                unitPoint += new UnitPoint(double_6, double_6);
                                            }
                                            cAMShapeTool4.MoveShape(unitPoint);
                                            cAMShapeTool4.IsSelected = false;
                                            cAMShapeTool4.ShapeIndex = cAMShapeTool3.ShapeIndex;
                                            cAMShapeTool4.HoleIndex = cAMShapeTool3.HoleIndex;
                                            if (cAMShapeTool4.ShapeIndex != -1)
                                            {
                                                list7[cAMShapeTool4.ShapeIndex].CAMShapeParam.ClosedShapeInnerObjects[cAMShapeTool4.HoleIndex].Children.Add(cAMShapeTool4);
                                            }
                                            list5.Add(cAMShapeTool3);
                                            if (cAMShapeTool3.HasHoles)
                                            {
                                                list6.Add(cAMShapeTool3);
                                                list7.Add(cAMShapeTool4);
                                            }
                                            method_4(wPFCamCanvas, cAMShapeTool4);
                                            list_4 = arrObjectsForNestingCopy2.Cast<CAMShapeTool>().Take(int_0).ToList();
                                            list_4.ForEach((CAMShapeTool cAMShapeTool7) =>
                                            {
                                                cAMShapeTool7.UpdateMeasurements();
                                            });
                                            if (list2.Sum((NestingShapeQuantity nestingShapeQuantity5) => nestingShapeQuantity5.Remaining) != 0)
                                            {
                                                list2[num17].Nested++;
                                                continue;
                                            }
                                            method_2(wPFCamCanvas);
                                            wPFCamCanvas.CurrentSheetName = method_7(wPFCamCanvas);
                                            return new List<CAMShapeTool>();
                                        }
                                        Common.ShowMessage(Localization.LocalizedText.Get("Cam.UseLargerSheet"), Localization.LocalizedText.Get("Cam.OutOfSheet"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
                                        return new List<CAMShapeTool>();
                                    }
                                    list_4.Clear();
                                    List<int> list11 = new();
                                    for (int num19 = 0; num19 < int_0; num19++)
                                    {
                                        CAMShapeTool cAMShapeTool6 = arrObjectsForNestingCopy2[num18, num19];
                                        cAMShapeTool6.UpdateMeasurements();
                                        if (!NestingHelper.IsShapeInsideSheet(ref rectangleF_0, cAMShapeTool6))
                                        {
                                            continue;
                                        }
                                        flag = !method_14(list6, list5, cAMShapeTool6, double_) && !method_10(list5, cAMShapeTool6, double_);
                                        if (flag)
                                        {
                                            if (num19 == int_0 - 1)
                                            {
                                                break;
                                            }
                                        }
                                        else
                                        {
                                            list_4.Add(cAMShapeTool6);
                                            list11.Add(num19);
                                        }
                                    }
                                    if (list_4.Count > 0)
                                    {
                                        int num10 = smethod_10(list_4);
                                        num10--;
                                        CAMShapeTool cAMShapeTool3 = arrObjectsForNestingCopy2[num18, num10];
                                        cAMShapeTool3.IsSelected = false;
                                        CAMShapeTool cAMShapeTool4 = arrObjectsForNesting2[num18, num10];
                                        unitPoint = new UnitPoint(cAMShapeTool3.CurrentLocation.Location);
                                        unitPoint += new UnitPoint(double_6, double_6);
                                        cAMShapeTool4.MoveShape(unitPoint);
                                        cAMShapeTool4.IsSelected = false;
                                        cAMShapeTool4.ShapeIndex = cAMShapeTool3.ShapeIndex;
                                        cAMShapeTool4.HoleIndex = cAMShapeTool3.HoleIndex;
                                        if (cAMShapeTool4.ShapeIndex != -1)
                                        {
                                            list7[cAMShapeTool4.ShapeIndex].CAMShapeParam.ClosedShapeInnerObjects[cAMShapeTool4.HoleIndex].Children.Add(cAMShapeTool4);
                                        }
                                        list5.Add(cAMShapeTool3);
                                        if (cAMShapeTool3.HasHoles)
                                        {
                                            list6.Add(cAMShapeTool3);
                                            list7.Add(cAMShapeTool4);
                                        }
                                        if (num18 % int_1 == 0)
                                        {
                                            method_3(wPFCamCanvas, cAMShapeTool4);
                                        }
                                        else
                                        {
                                            method_4(wPFCamCanvas, cAMShapeTool4);
                                        }
                                        list2[num17].Nested++;
                                    }
                                    if (!flag || list_4.Count != 0)
                                    {
                                        if (list2[num17].Remaining == 0)
                                        {
                                            if (num17 == list2.Count - 1)
                                            {
                                                method_2(wPFCamCanvas);
                                                wPFCamCanvas.CurrentSheetName = method_7(wPFCamCanvas);
                                                flag3 = true;
                                            }
                                            list2.RemoveAt(num17);
                                            num17--;
                                            break;
                                        }
                                        continue;
                                    }
                                    if (num17 == list2.Count - 1)
                                    {
                                        method_2(wPFCamCanvas);
                                        wPFCamCanvas.CurrentSheetName = method_7(wPFCamCanvas);
                                        int_2++;
                                        wPFCamCanvas.IsAddPart = bool_0;
                                        flag3 = true;
                                        List<int> list12 = new();
                                        List<int> list13 = new();
                                        for (int num20 = 0; num20 < list2.Count; num20++)
                                        {
                                            NestingShapeQuantity nestingShapeQuantity_1 = list2[num20];
                                            int num21 = wPFCamCanvas.DataModel.DrawingObjects.Where((IDrawObject idrawObject_0) => idrawObject_0.Id == nestingShapeQuantity_1.Camshape.Id).Count();
                                            if (num21 > 0)
                                            {
                                                int item2 = nestingShapeQuantity_1.Remaining / num21;
                                                list12.Add(item2);
                                            }
                                            list13.Add(num21);
                                        }
                                        if (list12.Count > 0)
                                        {
                                            int num22 = list12.Min();
                                            if (num22 > 0)
                                            {
                                                for (int num23 = 0; num23 < list2.Count; num23++)
                                                {
                                                    list2[num23].Nested += list13[num23] * num22;
                                                }
                                            }
                                            wPFCamCanvas.CurrentSheetReplicateCount = num22;
                                        }
                                    }
                                    for (int num24 = 0; num24 < int_0; num24++)
                                    {
                                        arrObjectsForNesting2[num18, num24].MoveShape(new UnitPoint(0.0, 0.0));
                                        arrObjectsForNesting2[num18, num24].UpdateMeasurementsAndLocation();
                                        arrObjectsForNestingCopy2[num18, num24].MoveShape(new UnitPoint(0.0, 0.0));
                                        arrObjectsForNestingCopy2[num18, num24].UpdateMeasurementsAndLocation();
                                    }
                                    break;
                                }
                                method_2(wPFCamCanvas);
                                wPFCamCanvas.CurrentSheetName = method_7(wPFCamCanvas);
                                return new List<CAMShapeTool>();
                            }
                        }
                    }
                }
                return new List<CAMShapeTool>();
            }
            return new List<CAMShapeTool>();
        }

        public List<CAMShapeTool> GetNestedShapesExtendedForAddPart(List<CAMShapeTool> list_0, ICanvas icanvas_0, List<string> list_1, int int_5, bool bool_0)
        {
            if (!(icanvas_0 is CamCanvas wPFCamCanvas))
            {
                return new List<CAMShapeTool>();
            }
            double_3 = wPFCamCanvas.ConfigurationSettings.SheetTopMargin;
            double_2 = wPFCamCanvas.ConfigurationSettings.SheetLeftMargin;
            double_4 = wPFCamCanvas.ConfigurationSettings.SheetBottomMargin;
            double_5 = wPFCamCanvas.ConfigurationSettings.SheetRightMargin;
            unitPoint_0 = new UnitPoint(double_2, double_4);
            double_0 = wPFCamCanvas.ConfigurationSettings.SheetHeight - double_3 - double_4;
            double_1 = wPFCamCanvas.ConfigurationSettings.SheetWidth - double_2 - double_5;
            double_6 = wPFCamCanvas.ConfigurationSettings.DistanceBetweenShapes / 2.0;
            double_7 = wPFCamCanvas.ConfigurationSettings.CuttingOffset / 2.0;
            int_0 = wPFCamCanvas.ConfigurationSettings.NoOfRotations;
            double_10 = wPFCamCanvas.ConfigurationSettings.FirstRotation;
            double_11 = wPFCamCanvas.ConfigurationSettings.SecondRotation;
            double_12 = wPFCamCanvas.ConfigurationSettings.ThirdRotation;
            double_13 = wPFCamCanvas.ConfigurationSettings.FourthRotation;
            double_8 = wPFCamCanvas.ConfigurationSettings.HorizontalScanDistance;
            double_9 = wPFCamCanvas.ConfigurationSettings.VerticalScanDistance;
            rectangleF_0 = new RectangleF(0.0, 0.0, double_1, double_0);
            int_1 = (wPFCamCanvas.ConfigurationSettings.ShapesDisplayCount == 0) ? 1 : wPFCamCanvas.ConfigurationSettings.ShapesDisplayCount;
            IDrawObject.BoundingRectCount = 0;
            CanvasRectangle = wPFCamCanvas.CanvasRect;
            Dictionary<string, List<CAMShapeTool>> dictionary = new();
            Dictionary<string, List<CAMShapeTool>> dictionary2 = new();
            smethod_9(ref list_0);
            UnitPoint unitPoint_ = new(0.0, 0.0);
            smethod_6(ref list_0, unitPoint_);
            smethod_9(ref list_0);
            List<CAMShapeTool> list = (from cAMShapeTool9 in list_0.Distinct(new CAMShapeIDComparer())
                                       orderby cAMShapeTool9.Area() descending
                                       select cAMShapeTool9).ToList();
            List<NestingShapeQuantity> list2 = new();
            using (List<CAMShapeTool>.Enumerator enumerator = list.GetEnumerator())
            {
                while (enumerator.MoveNext())
                {
                    Func<CAMShapeTool, bool> func = null;
                    CAMShapeTool camshapeTool_0 = enumerator.Current;
                    NestingShapeQuantity nestingShapeQuantity = new();
                    nestingShapeQuantity.Camshape = camshapeTool_0;
                    List<CAMShapeTool> source = list_0;
                    func = (CAMShapeTool cAMShapeTool9) => cAMShapeTool9.Id == camshapeTool_0.Id;
                    nestingShapeQuantity.Quantity = source.Where(func).Count();
                    nestingShapeQuantity.Nested = 0;
                    list2.Add(nestingShapeQuantity);
                }
            }
            bool bool_1 = false;
            double num = double_7 + double_6;
            int num2 = 0;
            while (true)
            {
                if (num2 < list.Count)
                {
                    CAMShapeTool camshapeTool_1 = new ShapeHelperExtended().OffsetCamShape(list[num2], double_7, out bool_1);
                    if (!smethod_8(bool_1))
                    {
                        break;
                    }
                    CAMShapeTool camshapeTool_2 = ShapeHelperExtended.OffsetCamShape_Test(list[num2], num, out bool_1);
                    List<CAMShapeTool> list_2 = method_5(camshapeTool_1);
                    dictionary.Add(list[num2].Id, list_2);
                    List<CAMShapeTool> list_3 = method_5(camshapeTool_2);
                    dictionary2.Add(list[num2].Id, list_3);
                    smethod_9(ref list_2);
                    smethod_9(ref list_3);
                    UnitPoint unitPoint_2 = new(0.0, 0.0);
                    smethod_6(ref list_2, unitPoint_2);
                    smethod_6(ref list_3, unitPoint_2);
                    smethod_9(ref list_2);
                    smethod_9(ref list_3);
                    num2++;
                    continue;
                }
                UnitPoint unitPoint = UnitPoint.Empty;
                for (int num3 = 0; num3 < list2.Count; num3++)
                {
                    NestingShapeQuantity nestingShapeQuantity2 = list2[num3];
                    string id = nestingShapeQuantity2.Camshape.Id;
                    CAMShapeTool[,] array = new CAMShapeTool[nestingShapeQuantity2.Quantity, int_0];
                    CAMShapeTool[,] array2 = new CAMShapeTool[nestingShapeQuantity2.Quantity, int_0];
                    for (int num4 = 0; num4 < nestingShapeQuantity2.Quantity; num4++)
                    {
                        string uniqueID = IDrawObject.GenerateNewID("CAM");
                        List<CAMShapeTool> list3 = dictionary2[id];
                        List<CAMShapeTool> list4 = dictionary[id];
                        for (int num5 = 0; num5 < list3.Count; num5++)
                        {
                            CAMShapeTool cAMShapeTool = (CAMShapeTool)list3[num5].Clone();
                            cAMShapeTool.Id = list3[num5].Id;
                            cAMShapeTool.UniqueID = uniqueID;
                            cAMShapeTool.Rotation = num5 + 1;
                            array[num4, num5] = cAMShapeTool;
                            CAMShapeTool cAMShapeTool2 = (CAMShapeTool)list4[num5].Clone();
                            cAMShapeTool2.Id = list4[num5].Id;
                            cAMShapeTool2.UniqueID = uniqueID;
                            cAMShapeTool2.Rotation = num5 + 1;
                            array2[num4, num5] = cAMShapeTool2;
                        }
                    }
                    int length = array2.GetLength(0);
                    for (int num6 = 0; num6 < length; num6++)
                    {
                        for (int num7 = 0; num7 < int_0; num7++)
                        {
                            array2[num6, num7].CAMShapeParam.ClosedShapeInnerObjects.Sort(new CloseShapeLocationComparer());
                            array[num6, num7].CAMShapeParam.ClosedShapeInnerObjects.Sort(new CloseShapeLocationComparer());
                        }
                    }
                    list2[num3].ArrObjectsForNestingCopy = array;
                    list2[num3].ArrObjectsForNesting = array2;
                }
                List<CAMShapeTool> list5 = new();
                List<CAMShapeTool> list6 = new();
                List<CAMShapeTool> list7 = new();
                bool flag = false;
                Dictionary<string, CAMShapeTool> dictionary_ = new();
                Dictionary<string, CAMShapeTool> dictionary_2 = new();
                List<CAMShapeTool> list_4 = new();
                wPFCamCanvas.IsAddPart = bool_0;
                wPFCamCanvas.isManualNesting = false;
                string text = string.Empty;
                if (bool_1)
                {
                    while (list2.Sum((NestingShapeQuantity nestingShapeQuantity_0) => nestingShapeQuantity_0.Remaining) > 0)
                    {
                        int num8 = 1;
                        if (int_5 < list_1.Count)
                        {
                            text = list_1[int_5];
                            new List<CAMShapeTool>();
                            list6.Clear();
                            list7.Clear();
                            List<CAMShapeTool> list8 = new();
                            SheetHelper.LoadSheet(text, out SheetInfo sheetInfo_);
                            list8.AddRange(sheetInfo_.GetAllCamShapes());
                            num8 = sheetInfo_.ReplicationCount;
                            wPFCamCanvas.CurrentSheetName = text;
                            wPFCamCanvas.CurrentSheetReplicateCount = num8;
                            list_4.Clear();
                            list_4.AddRange(list8);
                            dictionary_2.Clear();
                            dictionary_.Clear();
                            wPFCamCanvas.DataModel.DeleteAllObject();
                            UnitPoint unitPoint2 = new(0.0 - double_2, 0.0 - double_3);
                            foreach (CAMShapeTool item2 in list8)
                            {
                                item2.MoveShape(unitPoint2);
                                item2.UpdateMeasurementsAndLocation();
                                wPFCamCanvas.DataModel.AddObject(item2);
                                CAMShapeTool item = ShapeHelperExtended.OffsetCamShape_Test(item2, double_6, out bool_1);
                                list5.Add(item);
                                if (item2.HasHoles)
                                {
                                    list6.Add(item2);
                                    list7.Add(item);
                                }
                            }
                            wPFCamCanvas.DoInvalidate();
                        }
                        list2.RemoveAll((NestingShapeQuantity nestingShapeQuantity_0) => nestingShapeQuantity_0.Remaining == 0);
                        bool flag2 = int_5 > list_1.Count - 1;
                        if (wPFCamCanvas.DataModel.DrawingObjects.Count == 0)
                        {
                            flag2 = true;
                        }
                        for (int num9 = 0; num9 < list2.Count; num9++)
                        {
                            NestingShapeQuantity nestingShapeQuantity3 = list2[num9];
                            CAMShapeTool[,] arrObjectsForNestingCopy = nestingShapeQuantity3.ArrObjectsForNestingCopy;
                            CAMShapeTool[,] arrObjectsForNesting = nestingShapeQuantity3.ArrObjectsForNesting;
                            for (int num10 = nestingShapeQuantity3.Nested; num10 < nestingShapeQuantity3.Quantity; num10++)
                            {
                                method_1(wPFCamCanvas);
                                if (!wPFCamCanvas.IsCancelNesting)
                                {
                                    if (nestingShapeQuantity3.Remaining >= num8)
                                    {
                                        if (num9 == 0 && flag2)
                                        {
                                            flag2 = false;
                                            list5.Clear();
                                            list_4.Clear();
                                            dictionary_2.Clear();
                                            dictionary_.Clear();
                                            list6.Clear();
                                            list7.Clear();
                                            wPFCamCanvas.DataModel.DeleteAllObject();
                                            wPFCamCanvas.CurrentSheetReplicateCount = 1;
                                            CAMShapeTool[,] array3 = new CAMShapeTool[1, int_0];
                                            for (int num11 = 0; num11 < int_0; num11++)
                                            {
                                                CAMShapeTool cAMShapeTool3 = arrObjectsForNestingCopy[num10, num11];
                                                array3[0, num11] = cAMShapeTool3;
                                            }
                                            int num12 = method_18(array3);
                                            if (num12 != -1)
                                            {
                                                num12--;
                                                CAMShapeTool cAMShapeTool4 = arrObjectsForNestingCopy[num10, num12];
                                                cAMShapeTool4.IsSelected = false;
                                                CAMShapeTool cAMShapeTool5 = arrObjectsForNesting[num10, num12];
                                                unitPoint = new UnitPoint(cAMShapeTool4.CurrentLocation.Location);
                                                if (bool_1 && double_6 > 0.0)
                                                {
                                                    unitPoint += new UnitPoint(double_6, double_6);
                                                }
                                                cAMShapeTool5.MoveShape(unitPoint);
                                                cAMShapeTool5.IsSelected = false;
                                                cAMShapeTool5.ShapeIndex = cAMShapeTool4.ShapeIndex;
                                                cAMShapeTool5.HoleIndex = cAMShapeTool4.HoleIndex;
                                                if (cAMShapeTool5.ShapeIndex != -1)
                                                {
                                                    list7[cAMShapeTool5.ShapeIndex].CAMShapeParam.ClosedShapeInnerObjects[cAMShapeTool5.HoleIndex].Children.Add(cAMShapeTool5);
                                                }
                                                list5.Add(cAMShapeTool4);
                                                if (cAMShapeTool4.HasHoles)
                                                {
                                                    list6.Add(cAMShapeTool4);
                                                    list7.Add(cAMShapeTool5);
                                                }
                                                method_4(wPFCamCanvas, cAMShapeTool5);
                                                list_4 = arrObjectsForNestingCopy.Cast<CAMShapeTool>().Skip(num10 * int_0).Take(int_0)
                                                    .ToList();
                                                list_4.ForEach((CAMShapeTool cAMShapeTool9) =>
                                                {
                                                    cAMShapeTool9.UpdateMeasurements();
                                                });
                                                if (list2.Sum((NestingShapeQuantity nestingShapeQuantity_0) => nestingShapeQuantity_0.Remaining) >= 2)
                                                {
                                                    list2[num9].Nested++;
                                                    continue;
                                                }
                                                method_2(wPFCamCanvas);
                                                wPFCamCanvas.CurrentSheetReplicateCount = 1;
                                                wPFCamCanvas.CurrentSheetName = method_7(wPFCamCanvas);
                                                return new List<CAMShapeTool>();
                                            }
                                            Dispatcher.UIThread.EnsureUIThread(() =>
                                            {
                                                Common.ShowMessage(Localization.LocalizedText.Get("Cam.UseLargerSheet"), Localization.LocalizedText.Get("Cam.OutOfSheet"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
                                            });
                                            return new List<CAMShapeTool>();
                                        }
                                        smethod_0(ref list_4, ref dictionary_, ref dictionary_2);
                                        list_4.Clear();
                                        List<int> list9 = new();
                                        for (int num13 = 0; num13 < int_0; num13++)
                                        {
                                            CAMShapeTool cAMShapeTool6 = arrObjectsForNestingCopy[num10, num13];
                                            cAMShapeTool6.UpdateMeasurements();
                                            if (!NestingHelper.IsShapeInsideSheet(ref rectangleF_0, cAMShapeTool6))
                                            {
                                                continue;
                                            }
                                            if (!method_16(list6, list5, cAMShapeTool6, dictionary_2, dictionary_))
                                            {
                                                int int_6 = smethod_1(list5, ref dictionary_, cAMShapeTool6);
                                                flag = !method_11(list5, cAMShapeTool6, int_6);
                                            }
                                            else
                                            {
                                                flag = false;
                                            }
                                            if (flag)
                                            {
                                                if (num13 == int_0 - 1)
                                                {
                                                    break;
                                                }
                                                continue;
                                            }
                                            list_4.Add(cAMShapeTool6);
                                            list9.Add(num13);
                                            if (cAMShapeTool6.CAMShapeParam.ClosedShapeOuterLayer.IsCircle)
                                            {
                                                break;
                                            }
                                        }
                                        if (list_4.Count > 0)
                                        {
                                            int num12 = smethod_10(list_4);
                                            num12--;
                                            CAMShapeTool cAMShapeTool4 = arrObjectsForNestingCopy[num10, num12];
                                            cAMShapeTool4.IsSelected = false;
                                            CAMShapeTool cAMShapeTool5 = arrObjectsForNesting[num10, num12];
                                            unitPoint = new UnitPoint(cAMShapeTool4.CurrentLocation.Location);
                                            unitPoint += new UnitPoint(double_6, double_6);
                                            cAMShapeTool5.MoveShape(unitPoint);
                                            cAMShapeTool5.IsSelected = false;
                                            cAMShapeTool5.ShapeIndex = cAMShapeTool4.ShapeIndex;
                                            cAMShapeTool5.HoleIndex = cAMShapeTool4.HoleIndex;
                                            if (cAMShapeTool5.ShapeIndex != -1)
                                            {
                                                list7[cAMShapeTool5.ShapeIndex].CAMShapeParam.ClosedShapeInnerObjects[cAMShapeTool5.HoleIndex].Children.Add(cAMShapeTool5);
                                            }
                                            list5.Add(cAMShapeTool4);
                                            if (cAMShapeTool4.HasHoles)
                                            {
                                                list6.Add(cAMShapeTool4);
                                                list7.Add(cAMShapeTool5);
                                            }
                                            if (num10 % int_1 == 0)
                                            {
                                                method_3(wPFCamCanvas, cAMShapeTool5);
                                            }
                                            else
                                            {
                                                method_4(wPFCamCanvas, cAMShapeTool5);
                                            }
                                            list2[num9].Nested += wPFCamCanvas.CurrentSheetReplicateCount;
                                        }
                                        if (!flag || list_4.Count != 0)
                                        {
                                            if (list2[num9].Remaining != 0)
                                            {
                                                continue;
                                            }
                                            if (num9 == list2.Count - 1)
                                            {
                                                method_2(wPFCamCanvas);
                                                if (int_5 < list_1.Count)
                                                {
                                                    method_9(text, wPFCamCanvas);
                                                    wPFCamCanvas.CurrentSheetName = text;
                                                }
                                                else
                                                {
                                                    wPFCamCanvas.CurrentSheetName = method_7(wPFCamCanvas);
                                                    text = wPFCamCanvas.CurrentSheetName;
                                                    flag2 = true;
                                                }
                                                int_5++;
                                            }
                                            num9--;
                                            break;
                                        }
                                        if (num9 == list2.Count - 1)
                                        {
                                            method_2(wPFCamCanvas);
                                            if (int_5 > list_1.Count - 1)
                                            {
                                                wPFCamCanvas.CurrentSheetName = method_7(wPFCamCanvas);
                                                text = wPFCamCanvas.CurrentSheetName;
                                                flag2 = true;
                                            }
                                            else
                                            {
                                                method_9(text, wPFCamCanvas);
                                                wPFCamCanvas.CurrentSheetName = text;
                                            }
                                            int_2++;
                                            int_5++;
                                            wPFCamCanvas.IsAddPart = bool_0;
                                        }
                                        for (int num14 = 0; num14 < int_0; num14++)
                                        {
                                            CAMShapeTool cAMShapeTool7 = arrObjectsForNesting[num10, num14];
                                            cAMShapeTool7.MoveShape(new UnitPoint(0.0 - cAMShapeTool7.BoundingBox.Left, 0.0 - cAMShapeTool7.BoundingBox.Top));
                                            cAMShapeTool7.UpdateMeasurementsAndLocation();
                                            CAMShapeTool cAMShapeTool8 = arrObjectsForNestingCopy[num10, num14];
                                            cAMShapeTool8.MoveShape(new UnitPoint(0.0 - cAMShapeTool8.BoundingBox.Left, 0.0 - cAMShapeTool8.BoundingBox.Top));
                                            cAMShapeTool8.UpdateMeasurementsAndLocation();
                                        }
                                        break;
                                    }
                                    if (num9 == list2.Count - 1)
                                    {
                                        method_2(wPFCamCanvas);
                                        method_9(text, wPFCamCanvas);
                                        int_5++;
                                    }
                                    break;
                                }
                                method_2(wPFCamCanvas);
                                wPFCamCanvas.CurrentSheetName = method_7(wPFCamCanvas);
                                return new List<CAMShapeTool>();
                            }
                        }
                    }
                }
                return new List<CAMShapeTool>();
            }
            return new List<CAMShapeTool>();
        }

        private void method_0(int int_5, string string_0 = null, string string_1 = null)
        {
            int_4 += int_5;
            nestingTaskContext_0.ReportProgress(int_4 / (double)int_3 * 100.0, string_0, string_1);
        }

        private void method_1(CamCanvas wpfcamCanvas_0)
        {
            if (nestingTaskContext_0.CancellationToken.IsCancellationRequested)
            {
                wpfcamCanvas_0.IsCancelNesting = true;
                nestingTaskContext_0.CancellationToken.ThrowIfCancellationRequested();
            }
        }

        private static void smethod_0(ref List<CAMShapeTool> list_0, ref Dictionary<string, CAMShapeTool> dictionary_0, ref Dictionary<string, CAMShapeTool> dictionary_1)
        {
            foreach (CAMShapeTool item in list_0)
            {
                string key = string.Concat(item.Id + item.Rotation);
                if (item.ShapeIndex == -1)
                {
                    dictionary_0[key] = item;
                }
                else
                {
                    dictionary_1[key] = item;
                }
            }
        }

        private void method_2(ICanvas icanvas_0)
        {
            List<CAMShapeTool> currentCamShapes = ((CamCanvas)icanvas_0).GetCurrentCamShapes();
            double num = currentCamShapes.Min((CAMShapeTool camshapeTool_0) => camshapeTool_0.CurrentLocation.Left);
            double num2 = currentCamShapes.Min((CAMShapeTool camshapeTool_0) => camshapeTool_0.CurrentLocation.Top);
            UnitPoint offSet = new(0.0 - num, 0.0 - num2);
            offSet += unitPoint_0;
            foreach (CAMShapeTool item in currentCamShapes)
            {
                item.Move(offSet);
                item.UpdateMeasurements();
            }
        }

        private static int smethod_1(IList<CAMShapeTool> ilist_0, ref Dictionary<string, CAMShapeTool> dictionary_0, CAMShapeTool camshapeTool_0)
        {
            string key = camshapeTool_0.Id + camshapeTool_0.Rotation;
            if (dictionary_0.ContainsKey(key))
            {
                CAMShapeTool camshapeTool_1 = dictionary_0[key];
                smethod_5(ref camshapeTool_0, ref camshapeTool_1);
                return ilist_0.IndexOf(camshapeTool_1);
            }
            CAMShapeTool camshapeTool_2 = ilist_0.LastOrDefault((CAMShapeTool cAMShapeTool) => cAMShapeTool.Id == camshapeTool_0.Id && cAMShapeTool.ShapeIndex == -1);
            if (camshapeTool_2 != null)
            {
                smethod_5(ref camshapeTool_0, ref camshapeTool_2);
                return ilist_0.IndexOf(camshapeTool_2);
            }
            CAMShapeTool camshapeTool_3 = ilist_0[0];
            smethod_5(ref camshapeTool_0, ref camshapeTool_3);
            return 0;
        }

        private static void smethod_2(CAMShapeTool camshapeTool_0, double double_14, double double_15)
        {
            PointF location = camshapeTool_0.CurrentLocation.Location;
            UnitPoint unitPoint = new(0.0 - location.X + double_14, 0.0 - location.Y + double_15);
            camshapeTool_0.MoveShape(unitPoint);
            camshapeTool_0.UpdateMeasurementsAndLocation();
        }

        private static void smethod_3(CAMShapeTool camshapeTool_0, double double_14, double double_15)
        {
            camshapeTool_0.MoveShape(new UnitPoint(0.0, (double_14 < 1.0) ? double_15 : double_14));
        }

        private static void smethod_4(ref CAMShapeTool camshapeTool_0, ref CloseShapeTool closeShapeTool_0)
        {
            RectangleF currentLocation = camshapeTool_0.CurrentLocation;
            RectangleF currentLocation2 = closeShapeTool_0.CurrentLocation;
            camshapeTool_0.MoveShape(new UnitPoint(0.0 - currentLocation.Left + currentLocation2.Left, 0.0 - currentLocation.Top + currentLocation2.Top));
        }

        private static void smethod_5(ref CAMShapeTool camshapeTool_0, ref CAMShapeTool camshapeTool_1)
        {
            RectangleF currentLocation = camshapeTool_0.CurrentLocation;
            RectangleF currentLocation2 = camshapeTool_1.CurrentLocation;
            camshapeTool_0.MoveShape(new UnitPoint(0.0 - currentLocation.Left + currentLocation2.Left, 0.0 - currentLocation.Top + currentLocation2.Top));
            camshapeTool_0.UpdateMeasurementsAndLocation();
        }

        private static void smethod_6(ref List<CAMShapeTool> list_0, UnitPoint unitPoint_1)
        {
            for (int i = 0; i < list_0.Count; i++)
            {
                CAMShapeTool camshapeTool_ = list_0[i];
                smethod_7(ref camshapeTool_, unitPoint_1);
            }
        }

        private static void smethod_7(ref CAMShapeTool camshapeTool_0, UnitPoint unitPoint_1)
        {
            RectangleF currentLocation = camshapeTool_0.CurrentLocation;
            camshapeTool_0.Move(new UnitPoint(0.0 - currentLocation.Left + unitPoint_1.XWhole, 0.0 - currentLocation.Top + unitPoint_1.YWhole));
        }

        private void method_3(CamCanvas wpfcamCanvas_0, CAMShapeTool camshapeTool_0)
        {
            method_4(wpfcamCanvas_0, camshapeTool_0);
            wpfcamCanvas_0.DoInvalidate();
        }

        private void method_4(CamCanvas wpfcamCanvas_0, CAMShapeTool camshapeTool_0)
        {
            camshapeTool_0.UpdateMeasurements();
            wpfcamCanvas_0.DataModel.AddObject(camshapeTool_0);
            method_0(1);
        }

        private static bool smethod_8(bool bool_0)
        {
            if (!bool_0)
            {
                return Common.ShowMessage(MessageContainer.Offset_Failed_Should_Continue_Processing, MessageContainer.Offset_Failure_Warning, MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == MessageBoxResult.Yes;
            }
            return true;
        }

        private static void smethod_9(ref List<CAMShapeTool> list_0)
        {
            foreach (CAMShapeTool item in list_0)
            {
                item.UpdateMeasurements();
            }
        }

        private List<CAMShapeTool> method_5(CAMShapeTool camshapeTool_0)
        {
            List<CAMShapeTool> list = new();
            UnitPoint boundingBoxCenter = camshapeTool_0.BoundingBoxCenter;
            for (int i = 1; i <= int_0; i++)
            {
                double d = method_6(i);
                if (double.IsNaN(d))
                {
                    break;
                }
                list.Add(CAMShapeTool.NewRotation(camshapeTool_0, d, boundingBoxCenter, i));
            }
            return list;
        }

        private double method_6(int int_5)
        {
            return int_5 switch
            {
                1 => double_10,
                2 => double_11,
                3 => double_12,
                4 => double_13,
                _ => double.NaN,
            };
        }

        private string method_7(CamCanvas wpfcamCanvas_0)
        {
            string path = string.Format("{0}_{1}{2}", DateTime.Now.Ticks, int_2, ".CCM");
            string text = Path.Combine(ApplicationPaths.MultiSheetDirectory, path);
            SheetHelper.SaveSheet(wpfcamCanvas_0, text);
            return text;
        }

        private void method_9(string string_0, CamCanvas wpfcamCanvas_0)
        {
            SheetHelper.SaveSheet(wpfcamCanvas_0, string_0);
        }

        private bool method_10(IList<CAMShapeTool> ilist_0, CAMShapeTool camshapeTool_0, double double_14)
        {
            for (int i = 0; i < ilist_0.Count; i++)
            {
                CAMShapeTool cAMShapeTool = ilist_0[i];
                RectangleF boundingBox = cAMShapeTool.BoundingBox;
                RectangleF boundingBox2 = camshapeTool_0.BoundingBox;
                boundingBox.Inflate(double_14, double_14);
                boundingBox2.Inflate(double_14, double_14);
                if (!boundingBox.IntersectsWith(boundingBox2))
                {
                    continue;
                }
                PolygonCollisionResult polygonCollisionResult = CollisionDetection.CheckCollision(cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer, camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer, (int)rectangleF_0.Height, double_14);
                if (polygonCollisionResult.IntersectionResult == CommonEnums.eIntersectionResult.NotIntersect)
                {
                    continue;
                }
                while (polygonCollisionResult.IntersectionResult != CommonEnums.eIntersectionResult.NotIntersect)
                {
                    smethod_3(camshapeTool_0, polygonCollisionResult.MinimumTranslationVector.Y, double_9);
                    if (!NestingHelper.IsShapeInsideCanvas(ref rectangleF_0, camshapeTool_0))
                    {
                        double double_15 = camshapeTool_0.BoundingBox.Left + double_8;
                        smethod_2(camshapeTool_0, double_15, rectangleF_0.Location.Y);
                    }
                    if (camshapeTool_0.BoundingBox.Right <= rectangleF_0.Right)
                    {
                        polygonCollisionResult = CollisionDetection.CheckCollision(cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer, camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer, (int)rectangleF_0.Height, double_14);
                        continue;
                    }
                    return false;
                }
                i = -1;
            }
            return true;
        }

        private bool method_11(IList<CAMShapeTool> ilist_0, CAMShapeTool camshapeTool_0, int int_5)
        {
            int num = -1;
            if (int_5 == -1)
            {
                int_5 = 0;
            }
            for (int i = int_5; i < ilist_0.Count; i++)
            {
                CAMShapeTool cAMShapeTool = (CAMShapeTool)ilist_0[i].Clone();
                List<CloseShapeTool> list = new();
                if (ilist_0[i].Data == null)
                {
                    list = CloseShapeTool.GetClosedShapes(cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects);
                }
                else
                {
                    list.Add(ilist_0[i].CAMShapeParam.ClosedShapeOuterLayer);
                }
                int num2 = -1;
                for (int j = 0; j < list.Count; j++)
                {
                    CloseShapeTool closeShapeTool = list[j];
                    if ((num == i && num2 == j) || !closeShapeTool.CurrentLocation.IntersectsWith(camshapeTool_0.CurrentLocation))
                    {
                        continue;
                    }
                    ShapeIntersectionResult shapeIntersectionResult = ShapeIntersectionRemovalHelper.CheckAndRemoveCollisionQuicklyExtended(closeShapeTool, camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer);
                    if (shapeIntersectionResult.IntersectionResult == CommonEnums.eIntersectionResult.NotIntersect)
                    {
                        continue;
                    }
                    num = i;
                    num2 = j;
                    while (shapeIntersectionResult.IntersectionResult != CommonEnums.eIntersectionResult.NotIntersect)
                    {
                        smethod_3(camshapeTool_0, shapeIntersectionResult.VerticalDistance, double_9);
                        if (!NestingHelper.IsShapeInsideSheet(ref rectangleF_0, camshapeTool_0))
                        {
                            double double_ = camshapeTool_0.CurrentLocation.Left + double_8;
                            smethod_2(camshapeTool_0, double_, rectangleF_0.Location.Y);
                        }
                        if (camshapeTool_0.CurrentLocation.Right <= rectangleF_0.Right)
                        {
                            shapeIntersectionResult = ShapeIntersectionRemovalHelper.CheckAndRemoveCollisionQuicklyExtended(closeShapeTool, camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer);
                            continue;
                        }
                        return false;
                    }
                    j = -1;
                }
                if (num2 != -1)
                {
                    i = -1;
                }
            }
            return true;
        }

        private bool method_14(IList<CAMShapeTool> ilist_0, List<CAMShapeTool> list_0, CAMShapeTool camshapeTool_0, double double_14)
        {
            int num = 0;
            int num2 = 0;
            CAMShapeTool camshapeTool_1 = list_0.Last();
            bool flag;
            if (flag = camshapeTool_1.Id == camshapeTool_0.Id)
            {
                if (camshapeTool_1.ShapeIndex == -1)
                {
                    return false;
                }
                num = (camshapeTool_1.ShapeIndex != -1) ? camshapeTool_1.ShapeIndex : num;
                num2 = (camshapeTool_1.HoleIndex != -1) ? camshapeTool_1.HoleIndex : num2;
            }
            for (int i = num; i < ilist_0.Count; i++)
            {
                CAMShapeTool cAMShapeTool = ilist_0[i];
                if (cAMShapeTool.Id == camshapeTool_0.Id)
                {
                    continue;
                }
                for (int j = num2; j < cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects.Count; j++)
                {
                    CloseShapeTool closeShapeTool_ = cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects[j];
                    if (j == num2 && flag)
                    {
                        flag = false;
                        smethod_5(ref camshapeTool_0, ref camshapeTool_1);
                    }
                    else
                    {
                        smethod_4(ref camshapeTool_0, ref closeShapeTool_);
                    }
                    if (FitInsideShapeHole(camshapeTool_0, closeShapeTool_, list_0, double_14, i, j))
                    {
                        camshapeTool_0.ShapeIndex = i;
                        camshapeTool_0.HoleIndex = j;
                        return true;
                    }
                }
                num2 = 0;
            }
            camshapeTool_0.ShapeIndex = -1;
            camshapeTool_0.HoleIndex = -1;
            return false;
        }

        private bool method_16(IList<CAMShapeTool> ilist_0, List<CAMShapeTool> list_0, CAMShapeTool camshapeTool_0, Dictionary<string, CAMShapeTool> dictionary_0, Dictionary<string, CAMShapeTool> dictionary_1)
        {
            int num = 0;
            int num2 = 0;
            string key = camshapeTool_0.Id + camshapeTool_0.Rotation;
            if (dictionary_1.ContainsKey(key))
            {
                return false;
            }
            bool flag = false;
            if (dictionary_0.ContainsKey(key))
            {
                CAMShapeTool camshapeTool_1 = dictionary_0[key];
                smethod_5(ref camshapeTool_0, ref camshapeTool_1);
                num = camshapeTool_1.ShapeIndex;
                num2 = camshapeTool_1.HoleIndex;
                flag = true;
            }
            else
            {
                CAMShapeTool camshapeTool_2 = list_0.LastOrDefault((CAMShapeTool cAMShapeTool2) => cAMShapeTool2.Id == camshapeTool_0.Id && cAMShapeTool2.ShapeIndex != -1);
                if (camshapeTool_2 != null)
                {
                    smethod_5(ref camshapeTool_0, ref camshapeTool_2);
                    num = camshapeTool_2.ShapeIndex;
                    num2 = camshapeTool_2.HoleIndex;
                    flag = true;
                }
            }
            for (int num3 = num; num3 < ilist_0.Count; num3++)
            {
                CAMShapeTool cAMShapeTool = ilist_0[num3];
                if (cAMShapeTool.Id == camshapeTool_0.Id)
                {
                    continue;
                }
                for (int num4 = num2; num4 < cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects.Count; num4++)
                {
                    CloseShapeTool closeShapeTool_ = cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects[num4];
                    if (flag)
                    {
                        flag = false;
                    }
                    else
                    {
                        smethod_4(ref camshapeTool_0, ref closeShapeTool_);
                    }
                    if (method_17(camshapeTool_0, closeShapeTool_, list_0, cAMShapeTool.UniqueID))
                    {
                        camshapeTool_0.ShapeIndex = num3;
                        camshapeTool_0.HoleIndex = num4;
                        return true;
                    }
                }
                num2 = 0;
            }
            camshapeTool_0.ShapeIndex = -1;
            camshapeTool_0.HoleIndex = -1;
            return false;
        }

        public bool FitInsideShapeHole(CAMShapeTool camshapeTool_0, CloseShapeTool closeShapeTool_0, List<CAMShapeTool> list_0, double double_14, int int_5, int int_6)
        {
            bool flag = false;
            RectangleF boundingBox = closeShapeTool_0.BoundingBox;
            bool isCircle = closeShapeTool_0.IsCircle;
            while (true)
            {
                if (closeShapeTool_0.BoundingBox.ContainsIn4Precision(camshapeTool_0.BoundingBox))
                {
                    PolygonCollisionResult polygonCollisionResult = CollisionDetection.CheckCollision(closeShapeTool_0, camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer, (int)boundingBox.Bottom, double_14);
                    if (polygonCollisionResult.IntersectionResult == CommonEnums.eIntersectionResult.IsInSide && flag)
                    {
                        break;
                    }
                    while (polygonCollisionResult.IntersectionResult != CommonEnums.eIntersectionResult.IsInSide)
                    {
                        double double_15 = isCircle ? double_9 : polygonCollisionResult.MinimumTranslationVector.Y;
                        smethod_3(camshapeTool_0, double_15, double_9);
                        if (!NestingHelper.IsShapeInsideCanvas(ref boundingBox, camshapeTool_0))
                        {
                            smethod_2(camshapeTool_0, camshapeTool_0.BoundingBox.Left + double_8, boundingBox.Location.Y);
                        }
                        if (camshapeTool_0.BoundingBox.Right <= boundingBox.Right)
                        {
                            polygonCollisionResult = CollisionDetection.CheckCollision(closeShapeTool_0, camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer, (int)boundingBox.Bottom, double_14);
                            continue;
                        }
                        return false;
                    }
                    for (int i = 0; i < list_0.Count; i++)
                    {
                        CAMShapeTool cAMShapeTool = list_0[i];
                        if (cAMShapeTool.ShapeIndex != int_5 || cAMShapeTool.HoleIndex != int_6 || !cAMShapeTool.BoundingBox.IntersectsWith(camshapeTool_0.BoundingBox))
                        {
                            continue;
                        }
                        PolygonCollisionResult polygonCollisionResult2 = CollisionDetection.CheckCollision(cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer, camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer, (int)boundingBox.Bottom, double_14);
                        if (polygonCollisionResult2.IntersectionResult == CommonEnums.eIntersectionResult.NotIntersect)
                        {
                            continue;
                        }
                        while (polygonCollisionResult2.IntersectionResult != CommonEnums.eIntersectionResult.NotIntersect)
                        {
                            smethod_3(camshapeTool_0, polygonCollisionResult.MinimumTranslationVector.Y, double_9);
                            if (!NestingHelper.IsShapeInsideCanvas(ref boundingBox, camshapeTool_0))
                            {
                                smethod_2(camshapeTool_0, camshapeTool_0.BoundingBox.Left + double_8, boundingBox.Location.Y);
                            }
                            if (camshapeTool_0.BoundingBox.Right <= boundingBox.Right)
                            {
                                polygonCollisionResult2 = CollisionDetection.CheckCollision(cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer, camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer, (int)boundingBox.Bottom, double_14);
                                continue;
                            }
                            return false;
                        }
                        i = -1;
                    }
                    flag = true;
                    continue;
                }
                return false;
            }
            return true;
        }

        private bool method_17(CAMShapeTool camshapeTool_0, CloseShapeTool closeShapeTool_0, List<CAMShapeTool> list_0, string string_0)
        {
            bool flag = false;
            RectangleF currentLocation = closeShapeTool_0.CurrentLocation;
            int num = (int)currentLocation.Bottom;
            while (true)
            {
                if (closeShapeTool_0.CurrentLocation.ContainsIn4Precision(camshapeTool_0.CurrentLocation))
                {
                    ShapeIntersectionResult shapeIntersectionResult = ShapeIntersectionRemovalHelper.CheckAndRemoveCollisionInHolesQuicklyExtended(closeShapeTool_0, camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer);
                    if (shapeIntersectionResult.IntersectionResult == CommonEnums.eIntersectionResult.IsInSide && flag)
                    {
                        break;
                    }
                    while (shapeIntersectionResult.IntersectionResult != CommonEnums.eIntersectionResult.IsInSide)
                    {
                        double verticalDistance = shapeIntersectionResult.VerticalDistance;
                        smethod_3(camshapeTool_0, verticalDistance, double_9);
                        if (!NestingHelper.IsShapeInsideSheet(ref currentLocation, camshapeTool_0))
                        {
                            smethod_2(camshapeTool_0, camshapeTool_0.CurrentLocation.Left + double_8, currentLocation.Location.Y);
                        }
                        if (camshapeTool_0.CurrentLocation.Right <= currentLocation.Right)
                        {
                            shapeIntersectionResult = ShapeIntersectionRemovalHelper.CheckAndRemoveCollisionInHolesQuicklyExtended(closeShapeTool_0, camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer);
                            continue;
                        }
                        return false;
                    }
                    for (int i = 0; i < list_0.Count; i++)
                    {
                        CAMShapeTool cAMShapeTool = list_0[i];
                        if (cAMShapeTool.UniqueID.ToLowerInvariant() == string_0.ToLowerInvariant() || !cAMShapeTool.CurrentLocation.IntersectsWith(camshapeTool_0.CurrentLocation))
                        {
                            continue;
                        }
                        ShapeIntersectionResult shapeIntersectionResult2 = ShapeIntersectionRemovalHelper.CheckAndRemoveCollisionQuicklyExtended(cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer, camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer);
                        if (shapeIntersectionResult2.IntersectionResult == CommonEnums.eIntersectionResult.NotIntersect)
                        {
                            continue;
                        }
                        while (shapeIntersectionResult2.IntersectionResult != CommonEnums.eIntersectionResult.NotIntersect)
                        {
                            smethod_3(camshapeTool_0, shapeIntersectionResult2.VerticalDistance, double_9);
                            if (!NestingHelper.IsShapeInsideSheet(ref currentLocation, camshapeTool_0))
                            {
                                smethod_2(camshapeTool_0, (int)(camshapeTool_0.CurrentLocation.Left + double_8), currentLocation.Location.Y);
                            }
                            if (camshapeTool_0.CurrentLocation.Right <= currentLocation.Right)
                            {
                                shapeIntersectionResult2 = ShapeIntersectionRemovalHelper.CheckAndRemoveCollisionQuicklyExtended(cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer, camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer);
                                i = -1;
                                continue;
                            }
                            return false;
                        }
                    }
                    flag = true;
                    continue;
                }
                return false;
            }
            return true;
        }

        private int method_18(CAMShapeTool[,] camshapeTool_0)
        {
            IEnumerable<int> enumerable = from cAMShapeTool in camshapeTool_0.Cast<CAMShapeTool>().Take(int_0)
                                          where NestingHelper.IsShapeInsideSheet(ref rectangleF_0, cAMShapeTool)
                                          orderby cAMShapeTool.CenterOfGravityPoint.XWhole, cAMShapeTool.CenterOfGravityPoint.YWhole
                                          select cAMShapeTool.Rotation;
            using (IEnumerator<int> enumerator = enumerable.GetEnumerator())
            {
                if (enumerator.MoveNext())
                {
                    return enumerator.Current;
                }
            }
            return -1;
        }

        private static int smethod_10(IEnumerable<CAMShapeTool> ienumerable_0)
        {
            IEnumerable<int> enumerable = from camshapeTool_0 in ienumerable_0
                                          where camshapeTool_0.ShapeIndex != -1
                                          orderby camshapeTool_0.ShapeIndex, camshapeTool_0.HoleIndex, camshapeTool_0.CenterOfGravityPoint.XWhole, camshapeTool_0.CenterOfGravityPoint.YWhole
                                          select camshapeTool_0.Rotation;
            using (IEnumerator<int> enumerator = enumerable.GetEnumerator())
            {
                if (enumerator.MoveNext())
                {
                    return enumerator.Current;
                }
            }
            IEnumerable<int> enumerable2 = from camshapeTool_0 in ienumerable_0
                                           orderby camshapeTool_0.CenterOfGravityPoint.XWhole, camshapeTool_0.CenterOfGravityPoint.YWhole
                                           select camshapeTool_0.Rotation;
            using (IEnumerator<int> enumerator2 = enumerable2.GetEnumerator())
            {
                if (enumerator2.MoveNext())
                {
                    return enumerator2.Current;
                }
            }
            return -1;
        }

    }
}
