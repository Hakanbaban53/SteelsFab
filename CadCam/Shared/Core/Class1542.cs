using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam;
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.Canvases;
using SteelsCAM.CommonResources;
using SteelsCAM.DrawingGeometry;
using MessageBoxButtons = SteelsCAM.CadCam.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsCAM.CadCam.CommonEnums.MessageBoxIcon;

internal class Class1542
{
    private class Class1543
    {
        private class Class1544
        {
            [CompilerGenerated]
            private LeadPoint leadPoint_0;

            [CompilerGenerated]
            private bool bool_0;

            [CompilerGenerated]
            private bool bool_1;

            public LeadPoint LeadPoint_0
            {
                [CompilerGenerated]
                get
                {
                    return leadPoint_0;
                }
                [CompilerGenerated]
                set
                {
                    leadPoint_0 = value;
                }
            }

            public bool Boolean_0
            {
                [CompilerGenerated]
                get
                {
                    return bool_0;
                }
                [CompilerGenerated]
                set
                {
                    bool_0 = value;
                }
            }

            public bool Boolean_1
            {
                [CompilerGenerated]
                get
                {
                    return bool_1;
                }
                [CompilerGenerated]
                set
                {
                    bool_1 = value;
                }
            }

            public Class1544(LeadPoint leadPoint_1)
            {
                LeadPoint_0 = leadPoint_1;
                Boolean_1 = false;
            }
        }

        [CompilerGenerated]
        private sealed class Class1545
        {
            public LeadPoint leadPoint_0;

            public bool method_0(KeyValuePair<int, List<Class1544>> keyValuePair_0)
            {
                return keyValuePair_0.Key != leadPoint_0.CommonCutGroupIndex;
            }

            public bool method_1(Class1544 class1544_0)
            {
                return class1544_0.LeadPoint_0.OriginalDrawObject == leadPoint_0.OriginalDrawObject;
            }
        }

        [CompilerGenerated]
        private sealed class Class1546
        {
            public LeadPoint leadPoint_0;

            public bool method_0(Class1544 class1544_0)
            {
                return class1544_0.LeadPoint_0.OriginalDrawObject == leadPoint_0.OriginalDrawObject;
            }
        }

        private ToolPath toolPath_0;

        private CAMShapeTool camshapeTool_0;

        private SortedDictionary<int, List<Class1544>> sortedDictionary_0;

        private int int_0;

        public Class1543(ToolPath toolPath_1, CAMShapeTool camshapeTool_1)
        {
            Func<LeadPoint, bool> func = null;
            int_0 = -1;
            camshapeTool_0 = camshapeTool_1;
            toolPath_0 = toolPath_1;
            ToolPath source = toolPath_0;
            func = (LeadPoint leadPoint_0) => leadPoint_0.CamShape == camshapeTool_0;
            Dictionary<int, List<Class1544>> dictionary = (from leadPoint_0 in source.Where(func)
                                                           select new Class1544(leadPoint_0) into class1544_0
                                                           group class1544_0 by class1544_0.LeadPoint_0.CommonCutGroupIndex).ToDictionary((IGrouping<int, Class1544> igrouping_0) => igrouping_0.First().LeadPoint_0.CommonCutGroupIndex, (IGrouping<int, Class1544> igrouping_0) => igrouping_0.ToList());
            sortedDictionary_0 = new SortedDictionary<int, List<Class1544>>();
            foreach (KeyValuePair<int, List<Class1544>> item in dictionary)
            {
                sortedDictionary_0.Add(item.Key, item.Value);
            }
            if (sortedDictionary_0.Count > 0)
            {
                int_0 = toolPath_0.FindIndex((LeadPoint leadPoint_0) => leadPoint_0.CamShape == camshapeTool_0);
            }
            foreach (Class1544 item2 in sortedDictionary_0.SelectMany((KeyValuePair<int, List<Class1544>> keyValuePair_0) => keyValuePair_0.Value))
            {
                item2.Boolean_0 = true;
            }
        }

        public void method_0(List<LeadPoint> list_0)
        {
            list_0 = list_0.Distinct(new Class1547()).ToList();
            Dictionary<int, List<LeadPoint>> dictionary = (from leadPoint in list_0
                                                           group leadPoint by leadPoint.CommonCutGroupIndex).ToDictionary((IGrouping<int, LeadPoint> igrouping_0) => igrouping_0.First().CommonCutGroupIndex, (IGrouping<int, LeadPoint> igrouping_0) => igrouping_0.ToList());
            foreach (KeyValuePair<int, List<LeadPoint>> item in dictionary)
            {
                using (List<LeadPoint>.Enumerator enumerator2 = item.Value.GetEnumerator())
                {
                    while (enumerator2.MoveNext())
                    {
                        Func<KeyValuePair<int, List<Class1544>>, bool> func = null;
                        LeadPoint leadPoint_0 = enumerator2.Current;
                        SortedDictionary<int, List<Class1544>> source = sortedDictionary_0;
                        func = (KeyValuePair<int, List<Class1544>> keyValuePair_0) => keyValuePair_0.Key != leadPoint_0.CommonCutGroupIndex;
                        foreach (KeyValuePair<int, List<Class1544>> item2 in source.Where(func))
                        {
                            int num = item2.Value.FindIndex((Class1544 class1544_0) => class1544_0.LeadPoint_0.OriginalDrawObject == leadPoint_0.OriginalDrawObject);
                            if (num > -1)
                            {
                                item2.Value[num].Boolean_1 = true;
                            }
                        }
                    }
                }
                if (sortedDictionary_0.ContainsKey(item.Key))
                {
                    using List<LeadPoint>.Enumerator enumerator4 = item.Value.GetEnumerator();
                    while (enumerator4.MoveNext())
                    {
                        Predicate<Class1544> predicate = null;
                        LeadPoint leadPoint_1 = enumerator4.Current;
                        List<Class1544> list = sortedDictionary_0[item.Key];
                        predicate = (Class1544 class1544_0) => class1544_0.LeadPoint_0.OriginalDrawObject == leadPoint_1.OriginalDrawObject;
                        int num2 = list.FindIndex(predicate);
                        if (num2 > -1)
                        {
                            sortedDictionary_0[item.Key][num2].Boolean_1 = true;
                        }
                        sortedDictionary_0[item.Key].Add(new Class1544(leadPoint_1));
                    }
                }
                else
                {
                    sortedDictionary_0.Add(item.Key, item.Value.Select((LeadPoint leadPoint_2) => new Class1544(leadPoint_2)).ToList());
                }
            }
        }

        public void method_1()
        {
            if (int_0 == -1)
            {
                int_0 = toolPath_0.Count;
            }
            IEnumerable<Class1544> enumerable = sortedDictionary_0.SelectMany((KeyValuePair<int, List<Class1544>> keyValuePair_0) => keyValuePair_0.Value);
            foreach (Class1544 item in enumerable)
            {
                if (item.Boolean_0 || item.Boolean_1)
                {
                    toolPath_0.Remove(item.LeadPoint_0);
                }
            }
            foreach (Class1544 item2 in enumerable.Reverse())
            {
                if (!item2.Boolean_1)
                {
                    toolPath_0.Insert(int_0, item2.LeadPoint_0);
                }
            }
        }
    }

    private class Class1547 : IEqualityComparer<LeadPoint>
    {
        public bool Equals(LeadPoint x, LeadPoint y)
        {
            return x.OriginalDrawObject == y.OriginalDrawObject;
        }

        public int GetHashCode(LeadPoint obj)
        {
            return obj.OriginalDrawObject.GetHashCode();
        }
    }

    private class Class1548
    {
        [CompilerGenerated]
        private CloseShapeTool closeShapeTool_0;

        [CompilerGenerated]
        private List<CloseShapeTool> list_0;

        [CompilerGenerated]
        private List<CloseShapeTool> list_1;

        [CompilerGenerated]
        private List<CloseShapeTool> list_2;

        public CloseShapeTool CloseShapeTool_0
        {
            [CompilerGenerated]
            get
            {
                return closeShapeTool_0;
            }
            [CompilerGenerated]
            set
            {
                closeShapeTool_0 = value;
            }
        }

        public List<CloseShapeTool> List_0
        {
            [CompilerGenerated]
            get
            {
                return list_0;
            }
            [CompilerGenerated]
            set
            {
                list_0 = value;
            }
        }

        public List<CloseShapeTool> List_1
        {
            [CompilerGenerated]
            get
            {
                return list_1;
            }
            [CompilerGenerated]
            set
            {
                list_1 = value;
            }
        }

        public List<CloseShapeTool> List_2
        {
            [CompilerGenerated]
            get
            {
                return list_2;
            }
            [CompilerGenerated]
            set
            {
                list_2 = value;
            }
        }

        public Class1548(CloseShapeTool closeShapeTool_1, List<CloseShapeTool> list_3, List<CloseShapeTool> list_4, List<CloseShapeTool> list_5)
        {
            CloseShapeTool_0 = closeShapeTool_1;
            List_0 = list_3;
            List_1 = list_4;
            List_2 = list_5;
        }
    }

    private class Class1549
    {
        [CompilerGenerated]
        private int int_0;

        [CompilerGenerated]
        private CAMShapeTool camshapeTool_0;

        [CompilerGenerated]
        private CommonCutType commonCutType_0;

        public int Index
        {
            [CompilerGenerated]
            get
            {
                return int_0;
            }
            [CompilerGenerated]
            set
            {
                int_0 = value;
            }
        }

        public CAMShapeTool CAMShapeTool_0
        {
            [CompilerGenerated]
            get
            {
                return camshapeTool_0;
            }
            [CompilerGenerated]
            set
            {
                camshapeTool_0 = value;
            }
        }

        public CommonCutType CommonCutType_0
        {
            [CompilerGenerated]
            get
            {
                return commonCutType_0;
            }
            [CompilerGenerated]
            set
            {
                commonCutType_0 = value;
            }
        }
    }

    private class Class1550
    {
        [CompilerGenerated]
        private int int_0;

        [CompilerGenerated]
        private CloseShapeTool closeShapeTool_0;

        [CompilerGenerated]
        private CommonCutType commonCutType_0;

        [CompilerGenerated]
        private UnitPoint unitPoint_0;

        public int Index
        {
            [CompilerGenerated]
            get
            {
                return int_0;
            }
            [CompilerGenerated]
            set
            {
                int_0 = value;
            }
        }

        public CloseShapeTool CloseShapeTool_0
        {
            [CompilerGenerated]
            get
            {
                return closeShapeTool_0;
            }
            [CompilerGenerated]
            set
            {
                closeShapeTool_0 = value;
            }
        }

        public CommonCutType CommonCutType_0
        {
            [CompilerGenerated]
            get
            {
                return commonCutType_0;
            }
            [CompilerGenerated]
            set
            {
                commonCutType_0 = value;
            }
        }

        public UnitPoint UnitPoint_0
        {
            [CompilerGenerated]
            get
            {
                return unitPoint_0;
            }
            [CompilerGenerated]
            set
            {
                unitPoint_0 = value;
            }
        }
    }

    internal static List<UnitPoint> smethod_0(List<CommonCutType> list_0, UnitPoint unitPoint_0, double double_0)
    {
        int num = list_0.FindIndex((CommonCutType commonCutType) => commonCutType.ModifiedShape.CAMShapeParam.ClosedShapeOuterLayer.IsPointOnOrInside(unitPoint_0, bool_0: false, double_0));
        if (num < 0)
        {
            return null;
        }
        CommonCutType commonCutType_ = list_0[num];
        UnitPoint unitPoint_1 = smethod_2(commonCutType_, unitPoint_0);
        Dictionary<CommonCutType, UnitPoint> dictionary_0 = new();
        return list_0.Select((CommonCutType commonCutType_2) => smethod_1(commonCutType_2, unitPoint_1, dictionary_0)).ToList();
    }

    private static UnitPoint smethod_1(CommonCutType commonCutType_0, UnitPoint unitPoint_0, Dictionary<CommonCutType, UnitPoint> dictionary_0)
    {
        if (commonCutType_0.Parent != null && dictionary_0.ContainsKey(commonCutType_0.Parent))
        {
            unitPoint_0 = dictionary_0[commonCutType_0.Parent];
        }
        if (commonCutType_0 is NormalCommonCut)
        {
            UnitPoint unitPoint = new(commonCutType_0.ModifiedShape.CurrentLocation.Location);
            dictionary_0[commonCutType_0] = unitPoint_0;
            return unitPoint + unitPoint_0;
        }
        if (commonCutType_0 is MirroredCommonCut)
        {
            MirroredCommonCut mirroredCommonCut = commonCutType_0 as MirroredCommonCut;
            CAMShapeTool cAMShapeTool = commonCutType_0.OriginalShape.Clone() as CAMShapeTool;
            cAMShapeTool.MoveShape(commonCutType_0.ModifiedShape.CurrentLocation.Location);
            cAMShapeTool.UpdateMeasurementsAndLocation();
            CloseShapeTool closeShapeTool_ = cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer;
            UnitPoint unitPoint2 = new(closeShapeTool_.GetBoundingRectangle().Location);
            UnitPoint unitPoint_1 = unitPoint2 + unitPoint_0;
            smethod_5(ref closeShapeTool_, mirroredCommonCut.RefLine);
            unitPoint2 = new UnitPoint(closeShapeTool_.GetBoundingRectangle().Location);
            UnitPoint unitPoint3 = smethod_3(unitPoint_1, mirroredCommonCut.RefLine);
            UnitPoint unitPoint4 = dictionary_0[mirroredCommonCut] = unitPoint3 - unitPoint2;
            UnitPoint unitPoint6 = new(commonCutType_0.ModifiedShape.CurrentLocation.Location);
            return unitPoint6 + unitPoint4;
        }
        if (commonCutType_0 is RotatedCommonCut)
        {
            RotatedCommonCut rotatedCommonCut = commonCutType_0 as RotatedCommonCut;
            CloseShapeTool closedShapeOuterLayer = commonCutType_0.OriginalShape.CAMShapeParam.ClosedShapeOuterLayer;
            UnitPoint unitPoint7 = new(closedShapeOuterLayer.GetBoundingRectangle().Location);
            UnitPoint unitPoint_2 = unitPoint7 + unitPoint_0;
            UnitPoint rotatedPoint = PointHelper.GetRotatedPoint(unitPoint_2, rotatedCommonCut.RefPoint, rotatedCommonCut.Angle);
            UnitPoint unitPoint8 = dictionary_0[rotatedCommonCut] = rotatedPoint - unitPoint7;
            UnitPoint unitPoint10 = new(commonCutType_0.ModifiedShape.CurrentLocation.Location);
            return unitPoint10 + unitPoint8;
        }
        return UnitPoint.Empty;
    }

    private static UnitPoint smethod_2(CommonCutType commonCutType_0, UnitPoint unitPoint_0)
    {
        if (commonCutType_0 is NormalCommonCut)
        {
            UnitPoint unitPoint = new(commonCutType_0.ModifiedShape.CurrentLocation.Location);
            UnitPoint unitPoint2 = unitPoint_0 - unitPoint;
            if (commonCutType_0.Parent != null)
            {
                UnitPoint unitPoint3 = new(commonCutType_0.Parent.ModifiedShape.CAMShapeParam.ClosedShapeOuterLayer.GetBoundingRectangle().Location);
                UnitPoint unitPoint_1 = unitPoint3 + unitPoint2;
                return smethod_2(commonCutType_0.Parent, unitPoint_1);
            }
            return unitPoint2;
        }
        if (commonCutType_0 is MirroredCommonCut)
        {
            MirroredCommonCut mirroredCommonCut = commonCutType_0 as MirroredCommonCut;
            CAMShapeTool modifiedShape = commonCutType_0.ModifiedShape;
            CloseShapeTool closedShapeOuterLayer = modifiedShape.CAMShapeParam.ClosedShapeOuterLayer;
            new UnitPoint(closedShapeOuterLayer.GetBoundingRectangle().Location);
            UnitPoint unitPoint4 = smethod_3(unitPoint_0, mirroredCommonCut.RefLine);
            if (mirroredCommonCut.Parent != null)
            {
                return smethod_2(commonCutType_0.Parent, unitPoint4);
            }
            return unitPoint4;
        }
        if (commonCutType_0 is RotatedCommonCut)
        {
            RotatedCommonCut rotatedCommonCut = commonCutType_0 as RotatedCommonCut;
            CAMShapeTool modifiedShape2 = commonCutType_0.ModifiedShape;
            CloseShapeTool closedShapeOuterLayer2 = modifiedShape2.CAMShapeParam.ClosedShapeOuterLayer;
            UnitPoint unitPoint5 = new(closedShapeOuterLayer2.GetBoundingRectangle().Location);
            UnitPoint rotatedPoint = PointHelper.GetRotatedPoint(unitPoint_0, closedShapeOuterLayer2.CenterOfGravityPoint, rotatedCommonCut.Angle);
            UnitPoint unitPoint6 = rotatedPoint - unitPoint5;
            if (rotatedCommonCut.Parent != null)
            {
                UnitPoint unitPoint7 = new(commonCutType_0.Parent.ModifiedShape.CAMShapeParam.ClosedShapeOuterLayer.GetBoundingRectangle().Location);
                rotatedPoint = unitPoint7 + unitPoint6;
                return smethod_2(commonCutType_0.Parent, rotatedPoint);
            }
            return rotatedPoint;
        }
        return UnitPoint.Empty;
    }

    private static UnitPoint smethod_3(UnitPoint unitPoint_0, LineTool lineTool_0)
    {
        LineTool lineTool = lineTool_0.Clone() as LineTool;
        double xWhole;
        if (lineTool.LineParam.StartPoint.XWhole.EqualsInPrecision4(lineTool.LineParam.EndPoint.XWhole))
        {
            xWhole = LineHelper.LineMidpoint(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint).XWhole;
            return smethod_4(xWhole, unitPoint_0, CommonEnums.eFlipType.XFlip);
        }
        if (lineTool.LineParam.StartPoint.YWhole.EqualsInPrecision4(lineTool.LineParam.EndPoint.YWhole))
        {
            xWhole = LineHelper.LineMidpoint(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint).YWhole;
            return smethod_4(xWhole, unitPoint_0, CommonEnums.eFlipType.YFlip);
        }
        double num = LineHelper.LineAngle(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint);
        UnitPoint startPoint = lineTool.LineParam.StartPoint;
        lineTool.RotateShape(0.0 - num, startPoint);
        unitPoint_0 = PointHelper.GetRotatedPoint(unitPoint_0, startPoint, 0.0 - num);
        xWhole = LineHelper.LineMidpoint(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint).YWhole;
        UnitPoint unitPoint_1 = smethod_4(xWhole, unitPoint_0, CommonEnums.eFlipType.YFlip);
        return PointHelper.GetRotatedPoint(unitPoint_1, startPoint, num);
    }

    private static UnitPoint smethod_4(double double_0, UnitPoint unitPoint_0, CommonEnums.eFlipType eFlipType_0)
    {
        return PointHelper.GetRotatedPoint(unitPoint_1: (eFlipType_0 != CommonEnums.eFlipType.XFlip) ? new UnitPoint(unitPoint_0.X, double_0) : new UnitPoint(double_0, unitPoint_0.Y), unitPoint_0: unitPoint_0, double_0: 180.0);
    }

    private static void smethod_5(ref CloseShapeTool closeShapeTool_0, LineTool lineTool_0)
    {
        List<IDrawObject> list_ = closeShapeTool_0.CloseShapeParam.DrawingObjects;
        smethod_6(ref list_, lineTool_0);
        closeShapeTool_0.CloseShapeParam.DrawingObjects = list_;
    }

    private static void smethod_6(ref List<IDrawObject> list_0, LineTool lineTool_0)
    {
        LineTool lineTool = lineTool_0.Clone() as LineTool;
        double xWhole;
        if (lineTool.LineParam.StartPoint.XWhole.EqualsInPrecision4(lineTool.LineParam.EndPoint.XWhole))
        {
            xWhole = LineHelper.LineMidpoint(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint).XWhole;
            smethod_7(xWhole, list_0, CommonEnums.eFlipType.XFlip);
            return;
        }
        if (lineTool.LineParam.StartPoint.YWhole.EqualsInPrecision4(lineTool.LineParam.EndPoint.YWhole))
        {
            xWhole = LineHelper.LineMidpoint(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint).YWhole;
            smethod_7(xWhole, list_0, CommonEnums.eFlipType.YFlip);
            return;
        }
        double double_0 = LineHelper.LineAngle(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint);
        UnitPoint unitPoint_0 = lineTool.LineParam.StartPoint;
        lineTool.RotateShape(0.0 - double_0, unitPoint_0);
        list_0.ForEach((IDrawObject idrawObject_0) =>
        {
            idrawObject_0.RotateShape(0.0 - double_0, unitPoint_0);
        });
        xWhole = LineHelper.LineMidpoint(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint).YWhole;
        smethod_7(xWhole, list_0, CommonEnums.eFlipType.YFlip);
        list_0.ForEach((IDrawObject idrawObject_0) =>
        {
            idrawObject_0.RotateShape(double_0, unitPoint_0);
        });
    }

    private static void smethod_7(double double_0, IEnumerable<IDrawObject> ienumerable_0, CommonEnums.eFlipType eFlipType_0)
    {
        foreach (IDrawObject item in ienumerable_0)
        {
            if (item is ArcTool)
            {
                UnitPoint[] points = item.ShapeParam.Points;
                UnitPoint[] array = new UnitPoint[points.Length];
                for (int i = 0; i < points.Length; i++)
                {
                    UnitPoint unitPoint = (eFlipType_0 != CommonEnums.eFlipType.XFlip) ? new UnitPoint(points[i].X, double_0) : new UnitPoint(double_0, points[i].Y);
                    ref UnitPoint reference = ref array[points.Length - i - 1];
                    reference = PointHelper.GetRotatedPoint(points[i], unitPoint, 180.0);
                }
                item.ShapeParam.Points = array;
            }
            else
            {
                UnitPoint[] points2 = item.ShapeParam.Points;
                UnitPoint[] array2 = new UnitPoint[points2.Length];
                for (int j = 0; j < points2.Length; j++)
                {
                    UnitPoint unitPoint2 = (eFlipType_0 != CommonEnums.eFlipType.XFlip) ? new UnitPoint(points2[j].X, double_0) : new UnitPoint(double_0, points2[j].Y);
                    ref UnitPoint reference2 = ref array2[j];
                    reference2 = PointHelper.GetRotatedPoint(points2[j], unitPoint2, 180.0);
                }
                item.ShapeParam.Points = array2;
            }
        }
    }

    internal static void smethod_8(ToolPath toolPath_0, List<LeadPoint> list_0, CAMShapeTool camshapeTool_0)
    {
        Class1543 @class = new(toolPath_0, camshapeTool_0);
        @class.method_0(list_0);
        @class.method_1();
    }

    internal static List<CommonCutType> smethod_9(List<CommonCutType> list_0)
    {
        List<CommonCutType> list = new();
        for (int i = 0; i < list_0.Count; i++)
        {
            list.Add(list_0[i].Clone() as CommonCutType);
            if (list_0[i].Parent != null)
            {
                list[i].Parent = list[list_0.IndexOf(list_0[i].Parent)];
            }
        }
        return list;
    }

    public static List<LeadPoint> smethod_10(CAMShapeTool camshapeTool_0, CommonCutPartInfo commonCutPartInfo_0, NewLeadPointInput newLeadPointInput_0)
    {
        try
        {
            List<LeadPoint> list = new();
            List<Class1548> list2 = smethod_11(camshapeTool_0, commonCutPartInfo_0);
            int num = 0;
            List<CloseShapeTool> list3 = new();
            list3.AddRange(camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects);
            camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects.Clear();
            if (list3.Count != list2.Sum((Class1548 class1548_0) => class1548_0.List_0.Count))
            {
                using (List<CloseShapeTool>.Enumerator enumerator = list3.GetEnumerator())
                {
                    while (enumerator.MoveNext())
                    {
                        Func<Class1548, int> func = null;
                        CloseShapeTool closeShapeTool_0 = enumerator.Current;
                        func = (Class1548 class1548_0) => Enumerable.Count(class1548_0.List_0, (CloseShapeTool closeShapeTool) => closeShapeTool.Id == closeShapeTool_0.Id);
                        if (list2.Sum(func) == 0)
                        {
                            camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects.Add(closeShapeTool_0);
                        }
                    }
                }
                if (camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects.Count > 0)
                {
                    camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects = CuttingOrderHelper.GetInnerCloseShapesInCuttingOrder(camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects, newLeadPointInput_0.Configuration);
                    List<CloseShapeTool> closedShapeInnerObjects = camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects;
                    for (int num2 = 0; num2 < closedShapeInnerObjects.Count; num2++)
                    {
                        CloseShapeTool targetShape = closedShapeInnerObjects[num2];
                        newLeadPointInput_0.TargetShape = targetShape;
                        LeadPoint leadPoint = LeadPointFactory.smethod_6(newLeadPointInput_0);
                        if (leadPoint != null)
                        {
                            list.Add(leadPoint);
                        }
                    }
                }
            }
            List<IDrawObject> list4 = new();
            list4.Add(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer);
            List<IDrawObject> list5 = list4.Union(camshapeTool_0.CAMShapeParam.CommonCutObjects).ToList();
            if (list2.Count > list5.Count)
            {
                camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects = list3;
                Common.ShowMessage(CustomResourceManager.GetUIMessage("AUTO_COMMON_CUT_LEAD_GENERATION_FAILED"), CustomResourceManager.GetUIMessage("AUTO_COMMON_CUT_LEAD_GENERATION_CAPTION"), MessageBoxButtons.Ok, MessageBoxIcon.Warning);
                return null;
            }
            foreach (Class1548 item in list2)
            {
                if (item.List_1 != null && item.List_1.Count > 0)
                {
                    foreach (CloseShapeTool item2 in item.List_1)
                    {
                        NewLeadPointInput newLeadPointInput_1 = new(item2, newLeadPointInput_0.TargetCamShape, newLeadPointInput_0.NestedShapes, newLeadPointInput_0.Validity, newLeadPointInput_0.WarnIntersectionAction, newLeadPointInput_0.Configuration);
                        LeadPoint leadPoint2 = LeadPointFactory.smethod_0(newLeadPointInput_1);
                        if (leadPoint2 != null)
                        {
                            list.Add(leadPoint2);
                        }
                    }
                }
                if (item.List_0 != null && item.List_0.Count > 0)
                {
                    List<CloseShapeTool> innerCloseShapesInCuttingOrder = CuttingOrderHelper.GetInnerCloseShapesInCuttingOrder(item.List_0, newLeadPointInput_0.Configuration);
                    camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects.AddRange(innerCloseShapesInCuttingOrder);
                    for (int num3 = 0; num3 < innerCloseShapesInCuttingOrder.Count; num3++)
                    {
                        CloseShapeTool targetShape2 = innerCloseShapesInCuttingOrder[num3];
                        newLeadPointInput_0.TargetShape = targetShape2;
                        LeadPoint leadPoint3 = LeadPointFactory.smethod_6(newLeadPointInput_0);
                        if (leadPoint3 != null)
                        {
                            list.Add(leadPoint3);
                        }
                    }
                }
                if (item.List_2 != null && item.List_2.Count > 0)
                {
                    foreach (CloseShapeTool item3 in item.List_2)
                    {
                        NewLeadPointInput newLeadPointInput_2 = new(item3, newLeadPointInput_0.TargetCamShape, newLeadPointInput_0.NestedShapes, newLeadPointInput_0.Validity, newLeadPointInput_0.WarnIntersectionAction, newLeadPointInput_0.Configuration);
                        LeadPoint leadPoint4 = LeadPointFactory.smethod_3(newLeadPointInput_2);
                        if (leadPoint4 != null)
                        {
                            list.Add(leadPoint4);
                        }
                    }
                }
                newLeadPointInput_0.TargetShape = item.CloseShapeTool_0;
                LeadPoint leadPoint5 = LeadPointFactory.smethod_20(bool_0: false, newLeadPointInput_0, null, list5[num++]);
                if (leadPoint5 != null)
                {
                    list.Add(leadPoint5);
                }
            }
            return list;
        }
        catch (Exception exception_)
        {
            ExceptionHelper.LogError(exception_);
            return null;
        }
    }

    private static List<Class1548> smethod_11(CAMShapeTool camshapeTool_0, CommonCutPartInfo commonCutPartInfo_0)
    {
        List<Class1548> list = new();
        CAMShapeTool cAMShapeTool = camshapeTool_0;
        List<IDrawObject> drawingObjects = cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects;
        List<IDrawObject> commonCutObjects = cAMShapeTool.CAMShapeParam.CommonCutObjects;
        List<CloseShapeTool> list2 = new();
        list2.AddRange(cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects);
        Dictionary<UnitPoint, IDrawObject> dictionary = smethod_14(drawingObjects, CommonEnums.eArc3PDirection.kCW).ToDictionary((IDrawObject idrawObject_0) => smethod_13(idrawObject_0), (IDrawObject idrawObject_0) => idrawObject_0);
        Dictionary<UnitPoint, IDrawObject> dictionary2 = smethod_14(commonCutObjects, CommonEnums.eArc3PDirection.kCW).ToDictionary((IDrawObject idrawObject_0) => smethod_13(idrawObject_0), (IDrawObject idrawObject_0) => idrawObject_0);
        List<CommonCutType> list3 = commonCutPartInfo_0.CommonCutTypes.ToList();
        if (list3.Count > 0)
        {
            UnitPoint unitPoint_0 = camshapeTool_0.CenterOfGravityPoint;
            if (camshapeTool_0.RotationAngle != 0.0)
            {
                list3.ForEach((CommonCutType commonCutType_0) =>
                {
                    commonCutType_0.ModifiedShape.RotateShape(camshapeTool_0.RotationAngle, unitPoint_0);
                    commonCutType_0.ModifiedShape.UpdateMeasurementsAndLocation();
                    commonCutType_0.OriginalShape.RotateShape(camshapeTool_0.RotationAngle, unitPoint_0);
                    commonCutType_0.OriginalShape.UpdateMeasurementsAndLocation();
                });
            }
            RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(list3.Select((CommonCutType commonCutType_0) => commonCutType_0.ModifiedShape).ToList());
            UnitPoint unitPoint_1 = new UnitPoint(camshapeTool_0.CurrentLocation.Location) - new UnitPoint(boundingRectangle.Location);
            if (!unitPoint_1.IsZero)
            {
                list3.ForEach((CommonCutType commonCutType_0) =>
                {
                    commonCutType_0.ModifiedShape.Move(unitPoint_1);
                    commonCutType_0.ModifiedShape.UpdateMeasurementsAndLocation();
                    commonCutType_0.OriginalShape.Move(unitPoint_1);
                    commonCutType_0.OriginalShape.UpdateMeasurementsAndLocation();
                });
            }
        }
        list3 = smethod_12(commonCutPartInfo_0.CommonCutTypes.ToList());
        List<List<IDrawObject>> list4 = list3.Select((CommonCutType commonCutType_0) =>
        {
            List<IDrawObject> drawingObjects2 = commonCutType_0.ModifiedShape.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects;
            return smethod_14(drawingObjects2, CommonEnums.eArc3PDirection.kCW);
        }).ToList();
        for (int num = 0; num < list3.Count; num++)
        {
            CommonCutType commonCutType = list3[num];
            List<IDrawObject> list5 = list4[num];
            List<IDrawObject> list6 = new();
            foreach (IDrawObject item in list5)
            {
                UnitPoint unitPoint_2 = smethod_13(item);
                KeyValuePair<UnitPoint, IDrawObject> keyValuePair = dictionary.Where((KeyValuePair<UnitPoint, IDrawObject> keyValuePair_0) => keyValuePair_0.Key.EqualsInPrecision(unitPoint_2, 0.001)).FirstOrDefault();
                KeyValuePair<UnitPoint, IDrawObject> keyValuePair2 = dictionary2.Where((KeyValuePair<UnitPoint, IDrawObject> keyValuePair_0) => keyValuePair_0.Key.EqualsInPrecision(unitPoint_2, 0.001)).FirstOrDefault();
                if (!keyValuePair.Equals(default(KeyValuePair<UnitPoint, IDrawObject>)))
                {
                    list6.Add(keyValuePair.Value);
                    dictionary.Remove(keyValuePair.Key);
                }
                else if (!keyValuePair2.Equals(default(KeyValuePair<UnitPoint, IDrawObject>)))
                {
                    list6.Add(keyValuePair2.Value);
                    dictionary2.Remove(keyValuePair2.Key);
                }
            }
            if (list6.Count <= 0)
            {
                continue;
            }
            List<CloseShapeTool> closedShapeInnerObjects = commonCutType.ModifiedShape.CAMShapeParam.ClosedShapeInnerObjects;
            List<CloseShapeTool> list7 = new();
            foreach (CloseShapeTool item2 in closedShapeInnerObjects)
            {
                RectangleF boundingBox = item2.BoundingBox;
                boundingBox.Inflate(CommonConstants.MMScan, CommonConstants.MMScan);
                foreach (CloseShapeTool item3 in list2)
                {
                    if (boundingBox.ContainsIn4Precision(item3.BoundingBox))
                    {
                        list7.Add(item3);
                    }
                }
            }
            List<CloseShapeTool> list8 = new();
            List<CloseShapeTool> list9 = new();
            list8.AddRange(commonCutType.ModifiedShape.CAMShapeParam.MarkingShapes);
            list9.AddRange(commonCutType.ModifiedShape.CAMShapeParam.OpenShapes);
            list6.ForEach((IDrawObject idrawObject_0) =>
            {
                idrawObject_0.OperationMode.Mode = CommonEnums.eOperationMode.OpenShape;
            });
            List<CloseShapeTool> openShapes = OpenShapeHelper.GetOpenShapes(list6);
            openShapes.ForEach((CloseShapeTool closeShapeTool) =>
            {
                closeShapeTool.OperationMode.Mode = CommonEnums.eOperationMode.OpenShape;
            });
            CloseShapeTool closeShapeTool_ = openShapes.First();
            list.Add(new Class1548(closeShapeTool_, list7, list8, list9));
            if (openShapes.Count <= 1)
            {
                continue;
            }
            foreach (CloseShapeTool item4 in openShapes.Skip(1))
            {
                list.Add(new Class1548(item4, new List<CloseShapeTool>(), list8, list9));
            }
        }
        return list;
    }

    public static List<CommonCutType> smethod_12(List<CommonCutType> list_0)
    {
        RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(list_0.Select((CommonCutType commonCutType_0) => commonCutType_0.ModifiedShape).ToList());
        double height = list_0[0].ModifiedShape.BoundingBox.Height;
        double width = list_0[0].ModifiedShape.BoundingBox.Width;
        double num = boundingRectangle.Height / height;
        double num2 = boundingRectangle.Width / width;
        List<CommonCutType> list = new();
        for (int num3 = 0; num3 < num2; num3++)
        {
            double double_ = boundingRectangle.Left + width * num3;
            for (int num4 = 0; num4 < num; num4++)
            {
                double double_2 = boundingRectangle.Top + height * num4;
                RectangleF rectangleF = new(double_, double_2, width, height);
                for (int num5 = 0; num5 < list_0.Count; num5++)
                {
                    CommonCutType commonCutType = list_0[num5];
                    if (rectangleF.Contains(new PointF(commonCutType.ModifiedShape.BoundingBoxCenter.X, commonCutType.ModifiedShape.BoundingBoxCenter.Y)))
                    {
                        list.Add(commonCutType);
                        list_0.RemoveAt(num5);
                        num5--;
                    }
                }
                if (list_0.Count == 0)
                {
                    break;
                }
            }
            if (list_0.Count == 0)
            {
                break;
            }
        }
        return list;
    }

    private static UnitPoint smethod_13(IDrawObject idrawObject_0)
    {
        if (idrawObject_0 is LineTool)
        {
            return (idrawObject_0 as LineTool).GetCenterPoint();
        }
        if (idrawObject_0 is ArcTool)
        {
            return (idrawObject_0.ShapeParam as ArcParameter).ArcCenter;
        }
        return idrawObject_0.GetCenterPoint();
    }

    private static List<IDrawObject> smethod_14(List<IDrawObject> list_0, CommonEnums.eArc3PDirection eArc3PDirection_0)
    {
        List<IDrawObject> list_1 = ShapeHelper.ArrangeShapesInContinuousOrder(list_0, eArc3PDirection_0);
        return ShapeHelper.ConvertCurveToArc(list_1);
    }

    public static ToolPath smethod_15(CAMShapeTool camshapeTool_0, CamCanvas wpfcamCanvas_0, CloseShapeTool closeShapeTool_0, UnitPoint unitPoint_0, ToolPath toolPath_0)
    {
        List<Class1550> list = new();
        CommonCutPartInfo commonCutPartInfo_ = smethod_16(camshapeTool_0, wpfcamCanvas_0).Clone() as CommonCutPartInfo;
        List<CommonCutType> list_ = smethod_17(camshapeTool_0, commonCutPartInfo_);
        list = smethod_18(closeShapeTool_0, list_, unitPoint_0);
        if (list.Count == 0)
        {
            return toolPath_0;
        }
        list.RemoveAt(0);
        foreach (Class1550 class1550_0 in list)
        {
            if (class1550_0.CloseShapeTool_0 != null)
            {
                CloseShapeTool closeShapeTool = camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects.FirstOrDefault((CloseShapeTool closeShapeTool2) => RectangleHelper.RectangleCenterPoint(closeShapeTool2.BoundingBox).EqualsInPrecision(RectangleHelper.RectangleCenterPoint(class1550_0.CloseShapeTool_0.BoundingBox), 0.001));
                if (closeShapeTool != null)
                {
                    smethod_27(closeShapeTool, camshapeTool_0, class1550_0.UnitPoint_0, wpfcamCanvas_0, bool_0: true, LeadPointValidityInput.EnableValidationConditions(), toolPath_0);
                }
            }
        }
        return toolPath_0;
    }

    private static CommonCutPartInfo smethod_16(CAMShapeTool camshapeTool_0, CamCanvas wpfcamCanvas_0)
    {
        return wpfcamCanvas_0.PartsCollection.FirstOrDefault((IPartInfo ipartInfo_0) => ipartInfo_0 is CommonCutPartInfo && !(ipartInfo_0 is ConnectedPartInfo) && ipartInfo_0.Data.ToString() == camshapeTool_0.Data.ToString()) as CommonCutPartInfo;
    }

    private static List<CommonCutType> smethod_17(CAMShapeTool camshapeTool_0, CommonCutPartInfo commonCutPartInfo_0)
    {
        List<CommonCutType> list = commonCutPartInfo_0.CommonCutTypes.ToList();
        if (list.Count > 0)
        {
            UnitPoint unitPoint_0 = camshapeTool_0.CenterOfGravityPoint;
            if (camshapeTool_0.RotationAngle != 0.0)
            {
                list.ForEach((CommonCutType commonCutType_0) =>
                {
                    commonCutType_0.Rotate(unitPoint_0, camshapeTool_0.RotationAngle);
                });
            }
            RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(list.Select((CommonCutType commonCutType_0) => commonCutType_0.ModifiedShape).ToList());
            UnitPoint unitPoint_1 = new UnitPoint(camshapeTool_0.CurrentLocation.Location) - new UnitPoint(boundingRectangle.Location);
            if (!unitPoint_1.IsZero)
            {
                list.ForEach((CommonCutType commonCutType_0) =>
                {
                    commonCutType_0.Move(unitPoint_1);
                });
            }
        }
        return list;
    }

    private static List<Class1550> smethod_18(CloseShapeTool closeShapeTool_0, List<CommonCutType> list_0, UnitPoint unitPoint_0)
    {
        List<Class1550> list = new();
        if (closeShapeTool_0 == null)
        {
            return list;
        }
        CloseShapeTool closeShapeTool = null;
        CommonCutType commonCutType_ = null;
        int num = 0;
        foreach (CommonCutType item3 in list_0)
        {
            closeShapeTool = smethod_26(closeShapeTool_0, item3.ModifiedShape.CAMShapeParam.ClosedShapeInnerObjects);
            if (closeShapeTool == null)
            {
                num++;
                continue;
            }
            commonCutType_ = item3;
            break;
        }
        if (closeShapeTool != null)
        {
            Class1550 @class = new();
            @class.Index = num;
            @class.CloseShapeTool_0 = closeShapeTool;
            @class.CommonCutType_0 = commonCutType_;
            @class.UnitPoint_0 = unitPoint_0;
            Class1550 item = @class;
            list.Add(item);
            CAMShapeTool camshapeTool_ = list_0[num].ModifiedShape.Clone() as CAMShapeTool;
            camshapeTool_ = smethod_28(list_0[num].ModifiedShape, camshapeTool_);
            Class1549 class2 = new();
            class2.Index = num;
            class2.CAMShapeTool_0 = camshapeTool_;
            class2.CommonCutType_0 = list_0[num];
            Class1549 item2 = class2;
            List<Class1549> list2 = new();
            list2.Add(item2);
            list = smethod_19(list2, list_0, list);
        }
        return list;
    }

    private static List<Class1550> smethod_19(List<Class1549> list_0, List<CommonCutType> list_1, List<Class1550> list_2)
    {
        List<Class1549> list = new();
        list.AddRange(list_0);
        for (int i = 0; i < list_0.Count; i++)
        {
            CAMShapeTool cAMShapeTool_ = list_0[i].CAMShapeTool_0;
            CommonCutType commonCutType_ = list_0[i].CommonCutType_0;
            int int_0 = list_0[i].Index;
            int j;
            for (j = 0; j < list_1.Count; j++)
            {
                if (int_0 == j || list.FirstOrDefault((Class1549 class1549_0) => class1549_0.Index.Equals(j)) != null)
                {
                    continue;
                }
                CommonCutType commonCutType = list_1[j];
                if (commonCutType is MirroredCommonCut)
                {
                    MirroredCommonCut mirroredCommonCut = commonCutType as MirroredCommonCut;
                    CloseShapeTool closedShapeOuterLayer = cAMShapeTool_.CAMShapeParam.ClosedShapeOuterLayer;
                    if (closedShapeOuterLayer.IsPointOn(mirroredCommonCut.RefLine.LineParam.StartPoint, bool_0: false) && closedShapeOuterLayer.IsPointOn(mirroredCommonCut.RefLine.LineParam.EndPoint, bool_0: false))
                    {
                        CAMShapeTool camshapeTool_ = mirroredCommonCut.ModifiedShape.Clone() as CAMShapeTool;
                        camshapeTool_ = smethod_28(mirroredCommonCut.ModifiedShape, camshapeTool_);
                        Class1549 @class = new();
                        @class.Index = j;
                        @class.CAMShapeTool_0 = camshapeTool_;
                        @class.CommonCutType_0 = commonCutType;
                        Class1549 item = @class;
                        list.Add(item);
                        CloseShapeTool closeShapeTool_ = list_2.Where((Class1550 class1550_0) => class1550_0.Index == int_0).FirstOrDefault().CloseShapeTool_0.Clone() as CloseShapeTool;
                        UnitPoint unitPoint_ = list_2.Where((Class1550 class1550_0) => class1550_0.Index == int_0).FirstOrDefault().UnitPoint_0;
                        Class1550 class2 = smethod_20(cAMShapeTool_.Clone() as CAMShapeTool, commonCutType_, camshapeTool_.Clone() as CAMShapeTool, commonCutType, closeShapeTool_, unitPoint_);
                        class2.Index = j;
                        list_2.Add(class2);
                    }
                    else
                    {
                        if (!(commonCutType_ is MirroredCommonCut))
                        {
                            continue;
                        }
                        mirroredCommonCut = commonCutType_ as MirroredCommonCut;
                        CloseShapeTool closedShapeOuterLayer2 = commonCutType.ModifiedShape.CAMShapeParam.ClosedShapeOuterLayer;
                        if (closedShapeOuterLayer2.IsPointOn(mirroredCommonCut.RefLine.LineParam.StartPoint, bool_0: false) && closedShapeOuterLayer2.IsPointOn(mirroredCommonCut.RefLine.LineParam.EndPoint, bool_0: false))
                        {
                            CAMShapeTool camshapeTool_2 = commonCutType.ModifiedShape.Clone() as CAMShapeTool;
                            camshapeTool_2 = smethod_28(commonCutType.ModifiedShape, camshapeTool_2);
                            Class1549 class3 = new();
                            class3.Index = j;
                            class3.CAMShapeTool_0 = camshapeTool_2;
                            class3.CommonCutType_0 = commonCutType;
                            Class1549 item2 = class3;
                            list.Add(item2);
                            CloseShapeTool closeShapeTool_2 = list_2.Where((Class1550 class1550_0) => class1550_0.Index == int_0).FirstOrDefault().CloseShapeTool_0.Clone() as CloseShapeTool;
                            UnitPoint unitPoint_2 = list_2.Where((Class1550 class1550_0) => class1550_0.Index == int_0).FirstOrDefault().UnitPoint_0;
                            Class1550 class4 = smethod_20(cAMShapeTool_.Clone() as CAMShapeTool, commonCutType, camshapeTool_2.Clone() as CAMShapeTool, commonCutType_, closeShapeTool_2, unitPoint_2);
                            class4.Index = j;
                            list_2.Add(class4);
                        }
                    }
                }
                else if (commonCutType is RotatedCommonCut)
                {
                    RotatedCommonCut rotatedCommonCut = commonCutType as RotatedCommonCut;
                    if (cAMShapeTool_.CenterOfGravityPoint.EqualsInPrecision4(rotatedCommonCut.RefPoint))
                    {
                        CAMShapeTool camshapeTool_3 = rotatedCommonCut.ModifiedShape.Clone() as CAMShapeTool;
                        camshapeTool_3 = smethod_28(rotatedCommonCut.ModifiedShape, camshapeTool_3);
                        Class1549 class5 = new();
                        class5.Index = j;
                        class5.CAMShapeTool_0 = camshapeTool_3;
                        class5.CommonCutType_0 = commonCutType;
                        Class1549 item3 = class5;
                        list.Add(item3);
                        CloseShapeTool closeShapeTool_3 = list_2.Where((Class1550 class1550_0) => class1550_0.Index == int_0).FirstOrDefault().CloseShapeTool_0.Clone() as CloseShapeTool;
                        UnitPoint unitPoint_3 = list_2.Where((Class1550 class1550_0) => class1550_0.Index == int_0).FirstOrDefault().UnitPoint_0;
                        Class1550 class6 = smethod_20(cAMShapeTool_.Clone() as CAMShapeTool, commonCutType_, camshapeTool_3.Clone() as CAMShapeTool, commonCutType, closeShapeTool_3, unitPoint_3);
                        class6.Index = j;
                        list_2.Add(class6);
                    }
                    else
                    {
                        if (!(commonCutType_ is RotatedCommonCut))
                        {
                            continue;
                        }
                        rotatedCommonCut = commonCutType_ as RotatedCommonCut;
                        if (commonCutType.ModifiedShape.CenterOfGravityPoint.EqualsInPrecision4(rotatedCommonCut.RefPoint))
                        {
                            CAMShapeTool camshapeTool_4 = commonCutType.ModifiedShape.Clone() as CAMShapeTool;
                            camshapeTool_4 = smethod_28(commonCutType.ModifiedShape, camshapeTool_4);
                            Class1549 class7 = new();
                            class7.Index = j;
                            class7.CAMShapeTool_0 = camshapeTool_4;
                            class7.CommonCutType_0 = commonCutType;
                            Class1549 item4 = class7;
                            list.Add(item4);
                            CloseShapeTool closeShapeTool_4 = list_2.Where((Class1550 class1550_0) => class1550_0.Index == int_0).FirstOrDefault().CloseShapeTool_0.Clone() as CloseShapeTool;
                            UnitPoint unitPoint_4 = list_2.Where((Class1550 class1550_0) => class1550_0.Index == int_0).FirstOrDefault().UnitPoint_0;
                            Class1550 class8 = smethod_20(cAMShapeTool_.Clone() as CAMShapeTool, commonCutType, camshapeTool_4.Clone() as CAMShapeTool, commonCutType_, closeShapeTool_4, unitPoint_4);
                            class8.Index = j;
                            list_2.Add(class8);
                        }
                    }
                }
                else
                {
                    if (!(commonCutType is NormalCommonCut))
                    {
                        continue;
                    }
                    if (commonCutType_ is MirroredCommonCut)
                    {
                        MirroredCommonCut mirroredCommonCut2 = commonCutType_ as MirroredCommonCut;
                        CloseShapeTool closedShapeOuterLayer3 = commonCutType.ModifiedShape.CAMShapeParam.ClosedShapeOuterLayer;
                        if (closedShapeOuterLayer3.IsPointOn(mirroredCommonCut2.RefLine.LineParam.StartPoint, bool_0: false) && closedShapeOuterLayer3.IsPointOn(mirroredCommonCut2.RefLine.LineParam.EndPoint, bool_0: false))
                        {
                            CAMShapeTool camshapeTool_5 = commonCutType.ModifiedShape.Clone() as CAMShapeTool;
                            camshapeTool_5 = smethod_28(commonCutType.ModifiedShape, camshapeTool_5);
                            Class1549 class9 = new();
                            class9.Index = j;
                            class9.CAMShapeTool_0 = camshapeTool_5;
                            class9.CommonCutType_0 = commonCutType;
                            Class1549 item5 = class9;
                            list.Add(item5);
                            CloseShapeTool closeShapeTool_5 = list_2.Where((Class1550 class1550_0) => class1550_0.Index == int_0).FirstOrDefault().CloseShapeTool_0.Clone() as CloseShapeTool;
                            UnitPoint unitPoint_5 = list_2.Where((Class1550 class1550_0) => class1550_0.Index == int_0).FirstOrDefault().UnitPoint_0;
                            Class1550 class10 = smethod_20(cAMShapeTool_.Clone() as CAMShapeTool, commonCutType_, camshapeTool_5.Clone() as CAMShapeTool, commonCutType, closeShapeTool_5, unitPoint_5);
                            class10.Index = j;
                            list_2.Add(class10);
                        }
                    }
                    else if (commonCutType_ is RotatedCommonCut)
                    {
                        RotatedCommonCut rotatedCommonCut2 = commonCutType_ as RotatedCommonCut;
                        if (commonCutType.ModifiedShape.CenterOfGravityPoint.EqualsInPrecision4(rotatedCommonCut2.RefPoint))
                        {
                            CAMShapeTool camshapeTool_6 = commonCutType.ModifiedShape.Clone() as CAMShapeTool;
                            camshapeTool_6 = smethod_28(commonCutType.ModifiedShape, camshapeTool_6);
                            Class1549 class11 = new();
                            class11.Index = j;
                            class11.CAMShapeTool_0 = camshapeTool_6;
                            class11.CommonCutType_0 = commonCutType;
                            Class1549 item6 = class11;
                            list.Add(item6);
                            CloseShapeTool closeShapeTool_6 = list_2.Where((Class1550 class1550_0) => class1550_0.Index == int_0).FirstOrDefault().CloseShapeTool_0.Clone() as CloseShapeTool;
                            UnitPoint unitPoint_6 = list_2.Where((Class1550 class1550_0) => class1550_0.Index == int_0).FirstOrDefault().UnitPoint_0;
                            Class1550 class12 = smethod_20(cAMShapeTool_.Clone() as CAMShapeTool, commonCutType_, camshapeTool_6.Clone() as CAMShapeTool, commonCutType, closeShapeTool_6, unitPoint_6);
                            class12.Index = j;
                            list_2.Add(class12);
                        }
                    }
                    else if (commonCutType_ is NormalCommonCut)
                    {
                        CAMShapeTool camshapeTool_7 = commonCutType.ModifiedShape.Clone() as CAMShapeTool;
                        camshapeTool_7 = smethod_28(commonCutType.ModifiedShape, camshapeTool_7);
                        Class1549 class13 = new();
                        class13.Index = j;
                        class13.CAMShapeTool_0 = camshapeTool_7;
                        class13.CommonCutType_0 = commonCutType;
                        Class1549 item7 = class13;
                        list.Add(item7);
                        CloseShapeTool closeShapeTool_7 = list_2.Where((Class1550 class1550_0) => class1550_0.Index == int_0).FirstOrDefault().CloseShapeTool_0.Clone() as CloseShapeTool;
                        UnitPoint unitPoint_7 = list_2.Where((Class1550 class1550_0) => class1550_0.Index == int_0).FirstOrDefault().UnitPoint_0;
                        Class1550 class14 = smethod_20(cAMShapeTool_.Clone() as CAMShapeTool, commonCutType_, camshapeTool_7.Clone() as CAMShapeTool, commonCutType, closeShapeTool_7, unitPoint_7);
                        class14.Index = j;
                        list_2.Add(class14);
                    }
                }
            }
        }
        list_0.Clear();
        list_0.AddRange(list);
        if (list_0.Count < list_1.Count)
        {
            smethod_19(list_0, list_1, list_2);
        }
        return list_2;
    }

    private static Class1550 smethod_20(CAMShapeTool camshapeTool_0, CommonCutType commonCutType_0, CAMShapeTool camshapeTool_1, CommonCutType commonCutType_1, CloseShapeTool closeShapeTool_0, UnitPoint unitPoint_0)
    {
        return smethod_21(camshapeTool_0, closeShapeTool_0, commonCutType_0, unitPoint_0, camshapeTool_1, commonCutType_1);
    }

    private static Class1550 smethod_21(CAMShapeTool camshapeTool_0, CloseShapeTool closeShapeTool_0, CommonCutType commonCutType_0, UnitPoint unitPoint_0, CAMShapeTool camshapeTool_1, CommonCutType commonCutType_1)
    {
        UnitPoint unitPoint_1 = default;
        if (commonCutType_1 is NormalCommonCut)
        {
            if (commonCutType_0 is MirroredCommonCut)
            {
                MirroredCommonCut mirroredCommonCut = commonCutType_0 as MirroredCommonCut;
                CommonCutCommand.GetMirroredShape(ref camshapeTool_0, mirroredCommonCut.RefLine);
                UnitPoint unitPoint_2 = new UnitPoint(camshapeTool_1.CurrentLocation.Location) - new UnitPoint(camshapeTool_0.CurrentLocation.Location);
                camshapeTool_0 = smethod_23(camshapeTool_0, unitPoint_2);
                smethod_24(ref unitPoint_0, mirroredCommonCut.RefLine);
                unitPoint_1 = unitPoint_0;
            }
            else if (commonCutType_0 is RotatedCommonCut)
            {
                RotatedCommonCut rotatedCommonCut = commonCutType_0 as RotatedCommonCut;
                double double_ = camshapeTool_1.RotationAngle - camshapeTool_0.RotationAngle;
                camshapeTool_0 = smethod_22(camshapeTool_0, double_, rotatedCommonCut.RefPoint);
                UnitPoint unitPoint_3 = new UnitPoint(camshapeTool_1.CurrentLocation.Location) - new UnitPoint(camshapeTool_0.CurrentLocation.Location);
                camshapeTool_0 = smethod_23(camshapeTool_0, unitPoint_3);
                unitPoint_1 = PointHelper.GetRotatedPoint(unitPoint_0, rotatedCommonCut.RefPoint, double_).Add(unitPoint_3);
            }
            else
            {
                UnitPoint unitPoint_4 = new UnitPoint(camshapeTool_1.CurrentLocation.Location) - new UnitPoint(camshapeTool_0.CurrentLocation.Location);
                camshapeTool_0 = smethod_23(camshapeTool_0, unitPoint_4);
                unitPoint_1 = unitPoint_0.Add(unitPoint_4);
            }
        }
        else if (commonCutType_1 is MirroredCommonCut)
        {
            MirroredCommonCut mirroredCommonCut2 = commonCutType_1 as MirroredCommonCut;
            CommonCutCommand.GetMirroredShape(ref camshapeTool_0, mirroredCommonCut2.RefLine);
            UnitPoint unitPoint_5 = new UnitPoint(camshapeTool_1.CurrentLocation.Location) - new UnitPoint(camshapeTool_0.CurrentLocation.Location);
            camshapeTool_0 = smethod_23(camshapeTool_0, unitPoint_5);
            smethod_24(ref unitPoint_0, mirroredCommonCut2.RefLine);
            unitPoint_1 = unitPoint_0;
        }
        else if (commonCutType_1 is RotatedCommonCut)
        {
            RotatedCommonCut rotatedCommonCut2 = commonCutType_1 as RotatedCommonCut;
            double double_2 = camshapeTool_1.RotationAngle - camshapeTool_0.RotationAngle;
            camshapeTool_0 = smethod_22(camshapeTool_0, double_2, rotatedCommonCut2.RefPoint);
            UnitPoint unitPoint_6 = new UnitPoint(camshapeTool_1.CurrentLocation.Location) - new UnitPoint(camshapeTool_0.CurrentLocation.Location);
            camshapeTool_0 = smethod_23(camshapeTool_0, unitPoint_6);
            unitPoint_1 = PointHelper.GetRotatedPoint(unitPoint_0, rotatedCommonCut2.RefPoint, double_2).Add(unitPoint_6);
        }
        closeShapeTool_0 = camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects.Where((CloseShapeTool closeShapeTool) => closeShapeTool.FamilyId.Equals(closeShapeTool_0.FamilyId)).FirstOrDefault();
        CloseShapeTool closeShapeTool_1 = null;
        if (closeShapeTool_0 != null)
        {
            closeShapeTool_1 = smethod_26(closeShapeTool_0, camshapeTool_1.CAMShapeParam.ClosedShapeInnerObjects);
        }
        Class1550 @class = new();
        @class.CommonCutType_0 = commonCutType_1;
        @class.CloseShapeTool_0 = closeShapeTool_1;
        @class.UnitPoint_0 = unitPoint_1;
        return @class;
    }

    private static CAMShapeTool smethod_22(CAMShapeTool camshapeTool_0, double double_0, UnitPoint unitPoint_0)
    {
        camshapeTool_0.RotateShape(double_0, unitPoint_0);
        camshapeTool_0.UpdateMeasurementsAndLocation();
        return camshapeTool_0;
    }

    private static CAMShapeTool smethod_23(CAMShapeTool camshapeTool_0, UnitPoint unitPoint_0)
    {
        camshapeTool_0.Move(unitPoint_0);
        camshapeTool_0.UpdateMeasurementsAndLocation();
        return camshapeTool_0;
    }

    private static void smethod_24(ref UnitPoint unitPoint_0, LineTool lineTool_0)
    {
        double xWhole;
        if (lineTool_0.LineParam.StartPoint.XWhole.EqualsInPrecision4(lineTool_0.LineParam.EndPoint.XWhole))
        {
            xWhole = LineHelper.LineMidpoint(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint).XWhole;
            unitPoint_0 = smethod_25(xWhole, unitPoint_0, CommonEnums.eFlipType.XFlip);
            return;
        }
        if (lineTool_0.LineParam.StartPoint.YWhole.EqualsInPrecision4(lineTool_0.LineParam.EndPoint.YWhole))
        {
            xWhole = LineHelper.LineMidpoint(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint).YWhole;
            unitPoint_0 = smethod_25(xWhole, unitPoint_0, CommonEnums.eFlipType.YFlip);
            return;
        }
        double num = LineHelper.LineAngle(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint);
        UnitPoint startPoint = lineTool_0.LineParam.StartPoint;
        lineTool_0.RotateShape(0.0 - num, startPoint);
        unitPoint_0 = PointHelper.GetRotatedPoint(unitPoint_0, startPoint, 0.0 - num);
        xWhole = LineHelper.LineMidpoint(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint).YWhole;
        unitPoint_0 = smethod_25(xWhole, unitPoint_0, CommonEnums.eFlipType.YFlip);
        unitPoint_0 = PointHelper.GetRotatedPoint(unitPoint_0, startPoint, num);
    }

    private static UnitPoint smethod_25(double double_0, UnitPoint unitPoint_0, CommonEnums.eFlipType eFlipType_0)
    {
        return PointHelper.GetRotatedPoint(unitPoint_1: (eFlipType_0 != CommonEnums.eFlipType.XFlip) ? new UnitPoint(unitPoint_0.X, double_0) : new UnitPoint(double_0, unitPoint_0.Y), unitPoint_0: unitPoint_0, double_0: 180.0);
    }

    private static CloseShapeTool smethod_26(CloseShapeTool closeShapeTool_0, List<CloseShapeTool> list_0)
    {
        CloseShapeTool result = null;
        UnitPoint unitPoint_ = closeShapeTool_0.PolylinePoints.First();
        foreach (CloseShapeTool item in list_0)
        {
            if (item.IsPointOnOrInside(unitPoint_, bool_0: false, 0.001))
            {
                result = item;
                break;
            }
        }
        return result;
    }

    private static bool smethod_27(IDrawObject idrawObject_0, CAMShapeTool camshapeTool_0, UnitPoint unitPoint_0, CamCanvas wpfcamCanvas_0, bool bool_0, LeadPointValidityInput leadPointValidityInput_0, ToolPath toolPath_0)
    {
        Configuration configurationSettings = wpfcamCanvas_0.ConfigurationSettings;
        double num = wpfcamCanvas_0.CoOrdinateSys.GetHitWidth();
        if (num > 3.0)
        {
            num = 3.0;
        }
        int num2 = -1;
        LeadPoint leadPoint = toolPath_0.FindLeadPoint(idrawObject_0);
        if (leadPoint == null && idrawObject_0 is CloseShapeTool)
        {
            CloseShapeTool closeShapeTool = idrawObject_0 as CloseShapeTool;
            bool isOuterShape = closeShapeTool.IsOuterShape;
            int num3 = toolPath_0.FindIndex((LeadPoint leadPoint_0) => leadPoint_0.CamShape == camshapeTool_0 && leadPoint_0 is AutoCommonCutLeadPoint);
            if (!isOuterShape || num3 <= -1)
            {
                return false;
            }
            leadPoint = toolPath_0[num3];
        }
        else if (leadPoint == null)
        {
            return false;
        }
        num2 = toolPath_0.IndexOf(leadPoint);
        List<CAMShapeTool> list_ = (from cAMShapeTool in wpfcamCanvas_0.GetCurrentCamShapes()
                                    where cAMShapeTool.UniqueID != camshapeTool_0.UniqueID
                                    select cAMShapeTool).ToList();
        if (num2 < 0)
        {
            LeadPoint leadPoint2 = LeadHelper.smethod_10(idrawObject_0, camshapeTool_0, unitPoint_0, toolPath_0, out int int_, num, bool_0, list_, configurationSettings, leadPointValidityInput_0);
            if (leadPoint2 != null)
            {
                toolPath_0.Insert(int_, leadPoint2);
                return true;
            }
        }
        else
        {
            LeadPoint leadPoint3 = LeadHelper.smethod_6(leadPoint, camshapeTool_0, unitPoint_0, toolPath_0, num, bool_0, list_, leadPointValidityInput_0);
            if (leadPoint3 != null)
            {
                toolPath_0[num2] = leadPoint3;
                return true;
            }
        }
        return false;
    }

    private static CAMShapeTool smethod_28(CAMShapeTool camshapeTool_0, CAMShapeTool camshapeTool_1)
    {
        camshapeTool_1.Id = camshapeTool_0.Id;
        for (int i = 0; i < camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects.Count; i++)
        {
            camshapeTool_1.CAMShapeParam.ClosedShapeInnerObjects[i].Id = camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects[i].Id;
        }
        for (int j = 0; j < camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.Count; j++)
        {
            camshapeTool_1.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects[j].Id = camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects[j].Id;
        }
        for (int k = 0; k < camshapeTool_0.CAMShapeParam.CommonCutObjects.Count; k++)
        {
            camshapeTool_1.CAMShapeParam.CommonCutObjects[k].Id = camshapeTool_0.CAMShapeParam.CommonCutObjects[k].Id;
        }
        for (int l = 0; l < camshapeTool_0.CAMShapeParam.MarkingShapes.Count; l++)
        {
            camshapeTool_1.CAMShapeParam.MarkingShapes[l].Id = camshapeTool_0.CAMShapeParam.MarkingShapes[l].Id;
        }
        return camshapeTool_1;
    }

}
