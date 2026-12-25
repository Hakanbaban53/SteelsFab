using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using SteelsFab.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsFab.CadCam.CAM.Lead;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CommonResources;
using MessageBoxButtons = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;
using SteelsFab.CadCam.CAM.Commands;

internal class CommonCutLeadHelper
{
    private class CommonCutLeadBuilder
    {
        private class LeadPointState(LeadPoint leadPoint_1)
        {
            [field: CompilerGenerated]
            public LeadPoint LeadPoint_0
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            } = leadPoint_1;

            [field: CompilerGenerated]
            public bool Boolean_0
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            public bool Boolean_1
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }
        }

        private readonly ToolPath toolPath_0;

        private readonly CAMShapeTool camshapeTool_0;

        private readonly SortedDictionary<int, List<LeadPointState>> sortedDictionary_0;

        private int int_0;

        public CommonCutLeadBuilder(ToolPath toolPath_1, CAMShapeTool camshapeTool_1)
        {
            Func<LeadPoint, bool>? func = null;
            int_0 = -1;
            camshapeTool_0 = camshapeTool_1;
            toolPath_0 = toolPath_1;
            ToolPath source = toolPath_0;
            func = leadPoint_0 => leadPoint_0.CamShape == camshapeTool_0;
            Dictionary<int, List<LeadPointState>> dictionary = (from leadPoint_0 in source.Where(func)
                                                                select new LeadPointState(leadPoint_0) into class1544_0
                                                                group class1544_0 by class1544_0.LeadPoint_0.CommonCutGroupIndex).ToDictionary(igrouping_0 => igrouping_0.First().LeadPoint_0.CommonCutGroupIndex, igrouping_0 => igrouping_0.ToList());
            sortedDictionary_0 = [];
            foreach (KeyValuePair<int, List<LeadPointState>> item in dictionary)
            {
                sortedDictionary_0.Add(item.Key, item.Value);
            }
            if (sortedDictionary_0.Count > 0)
            {
                int_0 = toolPath_0.FindIndex(leadPoint_0 => leadPoint_0.CamShape == camshapeTool_0);
            }
            foreach (LeadPointState item2 in sortedDictionary_0.SelectMany(keyValuePair_0 => keyValuePair_0.Value))
            {
                item2.Boolean_0 = true;
            }
        }

        public void Method0(List<LeadPoint> list_0)
        {
            list_0 = [.. list_0.Distinct(new SameOriginalShapeComparer())];
            Dictionary<int, List<LeadPoint>> dictionary = (from leadPoint in list_0
                                                           group leadPoint by leadPoint.CommonCutGroupIndex).ToDictionary(igrouping_0 => igrouping_0.First().CommonCutGroupIndex, igrouping_0 => igrouping_0.ToList());
            foreach (KeyValuePair<int, List<LeadPoint>> item in dictionary)
            {
                using (List<LeadPoint>.Enumerator enumerator2 = item.Value.GetEnumerator())
                {
                    while (enumerator2.MoveNext())
                    {
                        Func<KeyValuePair<int, List<LeadPointState>>, bool>? func = null;
                        LeadPoint leadPoint_0 = enumerator2.Current;
                        SortedDictionary<int, List<LeadPointState>> source = sortedDictionary_0;
                        func = keyValuePair_0 => keyValuePair_0.Key != leadPoint_0.CommonCutGroupIndex;
                        foreach (KeyValuePair<int, List<LeadPointState>> item2 in source.Where(func))
                        {
                            int num = item2.Value.FindIndex(class1544_0 => class1544_0.LeadPoint_0.OriginalDrawObject == leadPoint_0.OriginalDrawObject);
                            if (num > -1)
                            {
                                item2.Value[num].Boolean_1 = true;
                            }
                        }
                    }
                }
                if (sortedDictionary_0.TryGetValue(item.Key, out List<LeadPointState>? list))
                {
                    using List<LeadPoint>.Enumerator enumerator4 = item.Value.GetEnumerator();
                    while (enumerator4.MoveNext())
                    {
                        Predicate<LeadPointState>? predicate = null;
                        LeadPoint leadPoint_1 = enumerator4.Current;
                        predicate = class1544_0 => class1544_0.LeadPoint_0.OriginalDrawObject == leadPoint_1.OriginalDrawObject;
                        int num2 = list.FindIndex(predicate);
                        if (num2 > -1)
                        {
                            sortedDictionary_0[item.Key][num2].Boolean_1 = true;
                        }

                        list.Add(new LeadPointState(leadPoint_1));
                    }
                }
                else
                {
                    sortedDictionary_0.Add(item.Key, [.. item.Value.Select(leadPoint_2 => new LeadPointState(leadPoint_2))]);
                }
            }
        }

        public void Method_1()
        {
            if (int_0 == -1)
            {
                int_0 = toolPath_0.Count;
            }
            IEnumerable<LeadPointState> enumerable = [.. sortedDictionary_0.SelectMany(keyValuePair_0 => keyValuePair_0.Value)];
            foreach (LeadPointState item in enumerable)
            {
                if (item.Boolean_0 || item.Boolean_1)
                {
                    _ = toolPath_0.Remove(item.LeadPoint_0);
                }
            }
            foreach (LeadPointState item2 in enumerable.Reverse())
            {
                if (!item2.Boolean_1)
                {
                    toolPath_0.Insert(int_0, item2.LeadPoint_0);
                }
            }
        }
    }

    private class SameOriginalShapeComparer : IEqualityComparer<LeadPoint>
    {
        public bool Equals(LeadPoint? x, LeadPoint? y)
        {
            return x is null || y is null ? ReferenceEquals(x, y) : x.OriginalDrawObject == y.OriginalDrawObject;
        }

        public int GetHashCode(LeadPoint obj)
        {
            return obj.RequireOriginalDrawObject().GetHashCode();
        }
    }

    private class ContourNeighbours(CloseShapeTool closeShapeTool_1, List<CloseShapeTool> list_3, List<CloseShapeTool> list_4, List<CloseShapeTool> list_5)
    {
        [field: CompilerGenerated]
        public CloseShapeTool CloseShapeTool_0
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        } = closeShapeTool_1;

        [field: CompilerGenerated]
        public List<CloseShapeTool> List_0
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        } = list_3;

        [field: CompilerGenerated]
        public List<CloseShapeTool> List_1
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        } = list_4;

        [field: CompilerGenerated]
        public List<CloseShapeTool> List_2
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        } = list_5;
    }

    private class CommonCutLink
    {
        [field: CompilerGenerated]
        public int Index
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public required CAMShapeTool CAMShapeTool_0
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public required CommonCutType CommonCutType_0
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }
    }

    private class CommonCutStep
    {
        [CompilerGenerated]
        private UnitPoint unitPoint_0;

        [field: CompilerGenerated]
        public int Index
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public required CloseShapeTool? CloseShapeTool_0
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public required CommonCutType? CommonCutType_0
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
    }

    internal static List<UnitPoint>? Smethod_0(List<CommonCutType> list_0, UnitPoint unitPoint_0, double double_0)
    {
        int num = list_0.FindIndex(commonCutType => commonCutType.RequireModifiedShape().CAMShapeParam.RequireClosedShapeOuterLayer().IsPointOnOrInside(unitPoint_0, bool0: false, double_0));
        if (num < 0)
        {
            return null;
        }
        CommonCutType commonCutType_ = list_0[num];
        UnitPoint unitPoint_1 = Smethod2(commonCutType_, unitPoint_0);
        Dictionary<CommonCutType, UnitPoint> dictionary_0 = [];
        return [.. list_0.Select(commonCutType_2 => Smethod1(commonCutType_2, unitPoint_1, dictionary_0))];
    }

    private static UnitPoint Smethod1(CommonCutType commonCutType_0, UnitPoint unitPoint_0, Dictionary<CommonCutType, UnitPoint> dictionary_0)
    {
        if (commonCutType_0.Parent != null && dictionary_0.TryGetValue(commonCutType_0.Parent, out UnitPoint value))
        {
            unitPoint_0 = value;
        }
        if (commonCutType_0 is NormalCommonCut)
        {
            UnitPoint unitPoint = new(commonCutType_0.RequireModifiedShape().CurrentLocation.Location);
            dictionary_0[commonCutType_0] = unitPoint_0;
            return unitPoint + unitPoint_0;
        }
        if (commonCutType_0 is MirroredCommonCut mirroredCommonCut)
        {
            CAMShapeTool cAMShapeTool = (CAMShapeTool)commonCutType_0.RequireOriginalShape().Clone();
            cAMShapeTool.MoveShape(commonCutType_0.RequireModifiedShape().CurrentLocation.Location);
            cAMShapeTool.UpdateMeasurementsAndLocation();
            CloseShapeTool closeShapeTool_ = cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer();
            UnitPoint unitPoint2 = new(closeShapeTool_.GetBoundingRectangle().Location);
            UnitPoint unitPoint_1 = unitPoint2 + unitPoint_0;
            Smethod5(ref closeShapeTool_, mirroredCommonCut.RequireRefLine());
            unitPoint2 = new UnitPoint(closeShapeTool_.GetBoundingRectangle().Location);
            UnitPoint unitPoint3 = Smethod3(unitPoint_1, mirroredCommonCut.RequireRefLine());
            UnitPoint unitPoint4 = dictionary_0[mirroredCommonCut] = unitPoint3 - unitPoint2;
            UnitPoint unitPoint6 = new(commonCutType_0.RequireModifiedShape().CurrentLocation.Location);
            return unitPoint6 + unitPoint4;
        }
        if (commonCutType_0 is RotatedCommonCut rotatedCommonCut)
        {
            CloseShapeTool closedShapeOuterLayer = commonCutType_0.RequireOriginalShape().CAMShapeParam.RequireClosedShapeOuterLayer();
            UnitPoint unitPoint7 = new(closedShapeOuterLayer.GetBoundingRectangle().Location);
            UnitPoint unitPoint_2 = unitPoint7 + unitPoint_0;
            UnitPoint rotatedPoint = PointHelper.GetRotatedPoint(unitPoint_2, rotatedCommonCut.RefPoint, rotatedCommonCut.Angle);
            UnitPoint unitPoint8 = dictionary_0[rotatedCommonCut] = rotatedPoint - unitPoint7;
            UnitPoint unitPoint10 = new(commonCutType_0.RequireModifiedShape().CurrentLocation.Location);
            return unitPoint10 + unitPoint8;
        }
        return UnitPoint.Empty;
    }

    private static UnitPoint Smethod2(CommonCutType commonCutType_0, UnitPoint unitPoint_0)
    {
        if (commonCutType_0 is NormalCommonCut)
        {
            UnitPoint unitPoint = new(commonCutType_0.RequireModifiedShape().CurrentLocation.Location);
            UnitPoint unitPoint2 = unitPoint_0 - unitPoint;
            if (commonCutType_0.Parent != null)
            {
                UnitPoint unitPoint3 = new(commonCutType_0.Parent.RequireModifiedShape().CAMShapeParam.RequireClosedShapeOuterLayer().GetBoundingRectangle().Location);
                UnitPoint unitPoint_1 = unitPoint3 + unitPoint2;
                return Smethod2(commonCutType_0.Parent, unitPoint_1);
            }
            return unitPoint2;
        }
        if (commonCutType_0 is MirroredCommonCut mirroredCommonCut)
        {
            CAMShapeTool modifiedShape = commonCutType_0.RequireModifiedShape();
            CloseShapeTool closedShapeOuterLayer = modifiedShape.CAMShapeParam.RequireClosedShapeOuterLayer();
            _ = new UnitPoint(closedShapeOuterLayer.GetBoundingRectangle().Location);
            UnitPoint unitPoint4 = Smethod3(unitPoint_0, mirroredCommonCut.RequireRefLine());
            return mirroredCommonCut.Parent != null ? Smethod2(mirroredCommonCut.Parent, unitPoint4) : unitPoint4;
        }
        if (commonCutType_0 is RotatedCommonCut rotatedCommonCut)
        {
            CAMShapeTool modifiedShape2 = commonCutType_0.RequireModifiedShape();
            CloseShapeTool closedShapeOuterLayer2 = modifiedShape2.CAMShapeParam.RequireClosedShapeOuterLayer();
            UnitPoint unitPoint5 = new(closedShapeOuterLayer2.GetBoundingRectangle().Location);
            UnitPoint rotatedPoint = PointHelper.GetRotatedPoint(unitPoint_0, closedShapeOuterLayer2.CenterOfGravityPoint, rotatedCommonCut.Angle);
            UnitPoint unitPoint6 = rotatedPoint - unitPoint5;
            if (rotatedCommonCut.Parent != null)
            {
                UnitPoint unitPoint7 = new(rotatedCommonCut.Parent.RequireModifiedShape().CAMShapeParam.RequireClosedShapeOuterLayer().GetBoundingRectangle().Location);
                rotatedPoint = unitPoint7 + unitPoint6;
                return Smethod2(rotatedCommonCut.Parent, rotatedPoint);
            }
            return rotatedPoint;
        }
        return UnitPoint.Empty;
    }

    private static UnitPoint Smethod3(UnitPoint unitPoint_0, LineTool lineTool_0)
    {
        LineTool lineTool = (LineTool)lineTool_0.Clone();
        double xWhole;
        if (lineTool.LineParam.StartPoint.XWhole.EqualsInPrecision4(lineTool.LineParam.EndPoint.XWhole))
        {
            xWhole = LineHelper.LineMidpoint(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint).XWhole;
            return Smethod4(xWhole, unitPoint_0, CommonEnums.EFlipType.XFlip);
        }
        if (lineTool.LineParam.StartPoint.YWhole.EqualsInPrecision4(lineTool.LineParam.EndPoint.YWhole))
        {
            xWhole = LineHelper.LineMidpoint(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint).YWhole;
            return Smethod4(xWhole, unitPoint_0, CommonEnums.EFlipType.YFlip);
        }
        double num = LineHelper.LineAngle(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint);
        UnitPoint startPoint = lineTool.LineParam.StartPoint;
        lineTool.RotateShape(0.0 - num, startPoint);
        unitPoint_0 = PointHelper.GetRotatedPoint(unitPoint_0, startPoint, 0.0 - num);
        xWhole = LineHelper.LineMidpoint(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint).YWhole;
        UnitPoint unitPoint_1 = Smethod4(xWhole, unitPoint_0, CommonEnums.EFlipType.YFlip);
        return PointHelper.GetRotatedPoint(unitPoint_1, startPoint, num);
    }

    private static UnitPoint Smethod4(double double_0, UnitPoint unitPoint_0, CommonEnums.EFlipType eFlipType_0)
    {
        return PointHelper.GetRotatedPoint(unitPoint1: (eFlipType_0 != CommonEnums.EFlipType.XFlip) ? new UnitPoint(unitPoint_0.X, double_0) : new UnitPoint(double_0, unitPoint_0.Y), unitPoint0: unitPoint_0, double0: 180.0);
    }

    private static void Smethod5(ref CloseShapeTool closeShapeTool_0, LineTool lineTool_0)
    {
        List<IDrawObject> list_ = closeShapeTool_0.CloseShapeParam.DrawingObjects;
        Smethod6(ref list_, lineTool_0);
        closeShapeTool_0.CloseShapeParam.DrawingObjects = list_;
    }

    private static void Smethod6(ref List<IDrawObject> list_0, LineTool lineTool_0)
    {
        LineTool lineTool = (LineTool)lineTool_0.Clone();
        double xWhole;
        if (lineTool.LineParam.StartPoint.XWhole.EqualsInPrecision4(lineTool.LineParam.EndPoint.XWhole))
        {
            xWhole = LineHelper.LineMidpoint(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint).XWhole;
            Smethod7(xWhole, list_0, CommonEnums.EFlipType.XFlip);
            return;
        }
        if (lineTool.LineParam.StartPoint.YWhole.EqualsInPrecision4(lineTool.LineParam.EndPoint.YWhole))
        {
            xWhole = LineHelper.LineMidpoint(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint).YWhole;
            Smethod7(xWhole, list_0, CommonEnums.EFlipType.YFlip);
            return;
        }
        double double_0 = LineHelper.LineAngle(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint);
        UnitPoint unitPoint_0 = lineTool.LineParam.StartPoint;
        lineTool.RotateShape(0.0 - double_0, unitPoint_0);
        list_0.ForEach(idrawObject_0 =>
        {
            idrawObject_0.RotateShape(0.0 - double_0, unitPoint_0);
        });
        xWhole = LineHelper.LineMidpoint(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint).YWhole;
        Smethod7(xWhole, list_0, CommonEnums.EFlipType.YFlip);
        list_0.ForEach(idrawObject_0 =>
        {
            idrawObject_0.RotateShape(double_0, unitPoint_0);
        });
    }

    private static void Smethod7(double double_0, IEnumerable<IDrawObject> ienumerable_0, CommonEnums.EFlipType eFlipType_0)
    {
        foreach (IDrawObject item in ienumerable_0)
        {
            if (item is ArcTool)
            {
                UnitPoint[] points = item.ShapeParam.Points;
                UnitPoint[] array = new UnitPoint[points.Length];
                for (int i = 0; i < points.Length; i++)
                {
                    UnitPoint unitPoint = (eFlipType_0 != CommonEnums.EFlipType.XFlip) ? new UnitPoint(points[i].X, double_0) : new UnitPoint(double_0, points[i].Y);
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
                    UnitPoint unitPoint2 = (eFlipType_0 != CommonEnums.EFlipType.XFlip) ? new UnitPoint(points2[j].X, double_0) : new UnitPoint(double_0, points2[j].Y);
                    ref UnitPoint reference2 = ref array2[j];
                    reference2 = PointHelper.GetRotatedPoint(points2[j], unitPoint2, 180.0);
                }
                item.ShapeParam.Points = array2;
            }
        }
    }

    internal static void Smethod8(ToolPath toolPath_0, List<LeadPoint> list_0, CAMShapeTool camshapeTool_0)
    {
        CommonCutLeadBuilder @class = new(toolPath_0, camshapeTool_0);
        @class.Method0(list_0);
        @class.Method_1();
    }

    internal static List<CommonCutType> Smethod_9(List<CommonCutType> list_0)
    {
        List<CommonCutType> list = [];
        for (int i = 0; i < list_0.Count; i++)
        {
            list.Add((CommonCutType)list_0[i].Clone());
            if (list_0[i].Parent is { } parent)
            {
                list[i].Parent = list[list_0.IndexOf(parent)];
            }
        }
        return list;
    }

    public static List<LeadPoint>? Smethod10(CAMShapeTool camshapeTool_0, CommonCutPartInfo commonCutPartInfo_0, NewLeadPointInput newLeadPointInput_0)
    {
        try
        {
            List<LeadPoint> list = [];
            List<ContourNeighbours> list2 = Smethod11(camshapeTool_0, commonCutPartInfo_0);
            int num = 0;
            List<CloseShapeTool> list3 = [.. camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects];
            camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects.Clear();
            if (list3.Count != list2.Sum(class1548_0 => class1548_0.List_0.Count))
            {
                using (List<CloseShapeTool>.Enumerator enumerator = list3.GetEnumerator())
                {
                    while (enumerator.MoveNext())
                    {
                        Func<ContourNeighbours, int>? func = null;
                        CloseShapeTool closeShapeTool_0 = enumerator.Current;
                        func = class1548_0 => Enumerable.Count(class1548_0.List_0, closeShapeTool => closeShapeTool.Id == closeShapeTool_0.Id);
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
                        LeadPoint? leadPoint = LeadPointFactory.CreateInnerCloseShapeLead(newLeadPointInput_0);
                        if (leadPoint != null)
                        {
                            list.Add(leadPoint);
                        }
                    }
                }
            }
            List<IDrawObject> list4 = [camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer()];
            List<IDrawObject> list5 = [.. list4.Union(camshapeTool_0.CAMShapeParam.CommonCutObjects)];
            if (list2.Count > list5.Count)
            {
                camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects = list3;
                _ = Common.ShowMessage(CustomResourceManager.GetUIMessage("AUTO_COMMON_CUT_LEAD_GENERATION_FAILED"), CustomResourceManager.GetUIMessage("AUTO_COMMON_CUT_LEAD_GENERATION_CAPTION"), MessageBoxButtons.Ok, MessageBoxIcon.Warning);
                return null;
            }
            foreach (ContourNeighbours item in list2)
            {
                if (item.List_1 != null && item.List_1.Count > 0)
                {
                    foreach (CloseShapeTool item2 in item.List_1)
                    {
                        NewLeadPointInput newLeadPointInput_1 = new(item2, newLeadPointInput_0.TargetCamShape, newLeadPointInput_0.NestedShapesOrEmpty, newLeadPointInput_0.Validity, newLeadPointInput_0.WarnIntersectionAction, newLeadPointInput_0.Configuration);
                        LeadPoint? leadPoint2 = LeadPointFactory.CreateMarkingShapeLead(newLeadPointInput_1);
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
                        LeadPoint? leadPoint3 = LeadPointFactory.CreateInnerCloseShapeLead(newLeadPointInput_0);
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
                        NewLeadPointInput newLeadPointInput_2 = new(item3, newLeadPointInput_0.TargetCamShape, newLeadPointInput_0.NestedShapesOrEmpty, newLeadPointInput_0.Validity, newLeadPointInput_0.WarnIntersectionAction, newLeadPointInput_0.Configuration);
                        LeadPoint? leadPoint4 = LeadPointFactory.CreateOpenShapeLead(newLeadPointInput_2);
                        if (leadPoint4 != null)
                        {
                            list.Add(leadPoint4);
                        }
                    }
                }
                newLeadPointInput_0.TargetShape = item.CloseShapeTool_0;
                LeadPoint? leadPoint5 = LeadPointFactory.CreateAutoOrderedCommonCutLead(bool_0: false, newLeadPointInput_0, null, list5[num++]);
                if (leadPoint5 != null)
                {
                    list.Add(leadPoint5);
                }
            }
            return list;
        }
        catch (Exception exception_) when (ErrorPolicy.IsRecoverable(exception_))
        {
            ExceptionHelper.LogError(exception_);
            return null;
        }
    }

    private static List<ContourNeighbours> Smethod11(CAMShapeTool camshapeTool_0, CommonCutPartInfo commonCutPartInfo_0)
    {
        List<ContourNeighbours> list = [];
        CAMShapeTool cAMShapeTool = camshapeTool_0;
        List<IDrawObject> drawingObjects = cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects;
        List<IDrawObject> commonCutObjects = cAMShapeTool.CAMShapeParam.CommonCutObjects;
        List<CloseShapeTool> list2 = [.. cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects];
        Dictionary<UnitPoint, IDrawObject> dictionary = Smethod14(drawingObjects, CommonEnums.EArc3PDirection.kCW).ToDictionary(Smethod13, idrawObject_0 => idrawObject_0);
        Dictionary<UnitPoint, IDrawObject> dictionary2 = Smethod14(commonCutObjects, CommonEnums.EArc3PDirection.kCW).ToDictionary(Smethod13, idrawObject_0 => idrawObject_0);
        List<CommonCutType> list3 = [.. commonCutPartInfo_0.RequireCommonCutTypes()];
        if (list3.Count > 0)
        {
            UnitPoint unitPoint_0 = camshapeTool_0.CenterOfGravityPoint;
            if (camshapeTool_0.RotationAngle != 0.0)
            {
                list3.ForEach(commonCutType_0 =>
                {
                    commonCutType_0.RequireModifiedShape().RotateShape(camshapeTool_0.RotationAngle, unitPoint_0);
                    commonCutType_0.RequireModifiedShape().UpdateMeasurementsAndLocation();
                    commonCutType_0.RequireOriginalShape().RotateShape(camshapeTool_0.RotationAngle, unitPoint_0);
                    commonCutType_0.RequireOriginalShape().UpdateMeasurementsAndLocation();
                });
            }
            RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(list3.Select(commonCutType_0 => commonCutType_0.RequireModifiedShape()).ToList());
            UnitPoint unitPoint_1 = new UnitPoint(camshapeTool_0.CurrentLocation.Location) - new UnitPoint(boundingRectangle.Location);
            if (!unitPoint_1.IsZero)
            {
                list3.ForEach(commonCutType_0 =>
                {
                    commonCutType_0.RequireModifiedShape().Move(unitPoint_1);
                    commonCutType_0.RequireModifiedShape().UpdateMeasurementsAndLocation();
                    commonCutType_0.RequireOriginalShape().Move(unitPoint_1);
                    commonCutType_0.RequireOriginalShape().UpdateMeasurementsAndLocation();
                });
            }
        }
        list3 = Smethod12([.. commonCutPartInfo_0.RequireCommonCutTypes()]);
        List<List<IDrawObject>> list4 = [.. list3.Select(commonCutType_0 =>
        {
            List<IDrawObject> drawingObjects2 = commonCutType_0.RequireModifiedShape().CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects;
            return Smethod14(drawingObjects2, CommonEnums.EArc3PDirection.kCW);
        })];
        for (int num = 0; num < list3.Count; num++)
        {
            CommonCutType commonCutType = list3[num];
            List<IDrawObject> list5 = list4[num];
            List<IDrawObject> list6 = [];
            foreach (IDrawObject item in list5)
            {
                UnitPoint unitPoint_2 = Smethod13(item);
                KeyValuePair<UnitPoint, IDrawObject> keyValuePair = dictionary.FirstOrDefault(keyValuePair_0 => keyValuePair_0.Key.EqualsInPrecision(unitPoint_2, 0.001));
                KeyValuePair<UnitPoint, IDrawObject> keyValuePair2 = dictionary2.FirstOrDefault(keyValuePair_0 => keyValuePair_0.Key.EqualsInPrecision(unitPoint_2, 0.001));
                if (!keyValuePair.Equals(default(KeyValuePair<UnitPoint, IDrawObject>)))
                {
                    list6.Add(keyValuePair.Value);
                    _ = dictionary.Remove(keyValuePair.Key);
                }
                else if (!keyValuePair2.Equals(default(KeyValuePair<UnitPoint, IDrawObject>)))
                {
                    list6.Add(keyValuePair2.Value);
                    _ = dictionary2.Remove(keyValuePair2.Key);
                }
            }
            if (list6.Count <= 0)
            {
                continue;
            }
            List<CloseShapeTool> closedShapeInnerObjects = commonCutType.RequireModifiedShape().CAMShapeParam.ClosedShapeInnerObjects;
            List<CloseShapeTool> list7 = [];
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
            List<CloseShapeTool> list8 = [];
            List<CloseShapeTool> list9 = [];
            list8.AddRange(commonCutType.RequireModifiedShape().CAMShapeParam.MarkingShapes);
            list9.AddRange(commonCutType.RequireModifiedShape().CAMShapeParam.OpenShapes);
            list6.ForEach(idrawObject_0 =>
            {
                idrawObject_0.OperationMode.Mode = CommonEnums.EOperationMode.OpenShape;
            });
            List<CloseShapeTool> openShapes = OpenShapeHelper.GetOpenShapes(list6);
            openShapes.ForEach(closeShapeTool =>
            {
                closeShapeTool.OperationMode.Mode = CommonEnums.EOperationMode.OpenShape;
            });
            CloseShapeTool closeShapeTool_ = openShapes.First();
            list.Add(new ContourNeighbours(closeShapeTool_, list7, list8, list9));
            if (openShapes.Count <= 1)
            {
                continue;
            }
            foreach (CloseShapeTool item4 in openShapes.Skip(1))
            {
                list.Add(new ContourNeighbours(item4, [], list8, list9));
            }
        }
        return list;
    }

    public static List<CommonCutType> Smethod12(List<CommonCutType> list_0)
    {
        RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(list_0.Select(commonCutType_0 => commonCutType_0.RequireModifiedShape()).ToList());
        double height = list_0[0].RequireModifiedShape().BoundingBox.Height;
        double width = list_0[0].RequireModifiedShape().BoundingBox.Width;
        double num = boundingRectangle.Height / height;
        double num2 = boundingRectangle.Width / width;
        List<CommonCutType> list = [];
        for (int num3 = 0; num3 < num2; num3++)
        {
            double double_ = boundingRectangle.Left + (width * num3);
            for (int num4 = 0; num4 < num; num4++)
            {
                double double_2 = boundingRectangle.Top + (height * num4);
                RectangleF rectangleF = new(double_, double_2, width, height);
                for (int num5 = 0; num5 < list_0.Count; num5++)
                {
                    CommonCutType commonCutType = list_0[num5];
                    if (rectangleF.Contains(new PointF(commonCutType.RequireModifiedShape().BoundingBoxCenter.X, commonCutType.RequireModifiedShape().BoundingBoxCenter.Y)))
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

    private static UnitPoint Smethod13(IDrawObject idrawObject_0)
    {
        return idrawObject_0 is LineTool lineTool
            ? lineTool.GetCenterPoint()
            : idrawObject_0 is ArcTool arc ? arc.ArcParam.ArcCenter : idrawObject_0.GetCenterPoint();
    }

    private static List<IDrawObject> Smethod14(List<IDrawObject> list_0, CommonEnums.EArc3PDirection eArc3PDirection_0)
    {
        List<IDrawObject> list_1 = ShapeHelper.ArrangeShapesInContinuousOrder(list_0, eArc3PDirection_0);
        return ShapeHelper.ConvertCurveToArc(list_1);
    }

    public static ToolPath Smethod15(CAMShapeTool camshapeTool_0, CamCanvas wpfcamCanvas_0, CloseShapeTool? closeShapeTool_0, UnitPoint unitPoint_0, ToolPath toolPath_0)
    {
        if (closeShapeTool_0 == null || Smethod16(camshapeTool_0, wpfcamCanvas_0) is not { } matchingPart)
        {
            return toolPath_0;
        }

        CommonCutPartInfo commonCutPart = (CommonCutPartInfo)matchingPart.Clone();
        List<CommonCutType> list_ = Smethod17(camshapeTool_0, commonCutPart);
        List<CommonCutStep> list = Smethod18(closeShapeTool_0, list_, unitPoint_0);
        if (list.Count == 0)
        {
            return toolPath_0;
        }
        list.RemoveAt(0);
        foreach (CommonCutStep class1550_0 in list)
        {
            if (class1550_0.CloseShapeTool_0 is { } matchedContour)
            {
                UnitPoint center = RectangleHelper.RectangleCenterPoint(matchedContour.BoundingBox);
                CloseShapeTool? closeShapeTool = camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects.FirstOrDefault(contour =>
                    RectangleHelper.RectangleCenterPoint(contour.BoundingBox).EqualsInPrecision(center, 0.001));
                if (closeShapeTool != null)
                {
                    _ = Smethod27(closeShapeTool, camshapeTool_0, class1550_0.UnitPoint_0, wpfcamCanvas_0, bool_0: true, LeadPointValidityInput.EnableValidationConditions(), toolPath_0);
                }
            }
        }
        return toolPath_0;
    }

    private static CommonCutPartInfo? Smethod16(CAMShapeTool camshapeTool_0, CamCanvas wpfcamCanvas_0)
    {
        string? data = camshapeTool_0.Data?.ToString();
        return data == null
            ? null
            : wpfcamCanvas_0.PartsCollection.OfType<CommonCutPartInfo>().FirstOrDefault(part =>
                part is not ConnectedPartInfo && string.Equals(part.Data?.ToString(), data, StringComparison.Ordinal));
    }

    private static List<CommonCutType> Smethod17(CAMShapeTool camshapeTool_0, CommonCutPartInfo commonCutPartInfo_0)
    {
        List<CommonCutType> list = [.. commonCutPartInfo_0.RequireCommonCutTypes()];
        if (list.Count > 0)
        {
            UnitPoint unitPoint_0 = camshapeTool_0.CenterOfGravityPoint;
            if (camshapeTool_0.RotationAngle != 0.0)
            {
                list.ForEach(commonCutType_0 =>
                {
                    commonCutType_0.Rotate(unitPoint_0, camshapeTool_0.RotationAngle);
                });
            }
            RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(list.Select(commonCutType_0 => commonCutType_0.RequireModifiedShape()).ToList());
            UnitPoint unitPoint_1 = new UnitPoint(camshapeTool_0.CurrentLocation.Location) - new UnitPoint(boundingRectangle.Location);
            if (!unitPoint_1.IsZero)
            {
                list.ForEach(commonCutType_0 =>
                {
                    commonCutType_0.Move(unitPoint_1);
                });
            }
        }
        return list;
    }

    private static List<CommonCutStep> Smethod18(CloseShapeTool? closeShapeTool_0, List<CommonCutType> list_0, UnitPoint unitPoint_0)
    {
        List<CommonCutStep> list = [];
        if (closeShapeTool_0 == null)
        {
            return list;
        }
        CloseShapeTool? closeShapeTool = null;
        CommonCutType? commonCutType_ = null;
        int num = 0;
        foreach (CommonCutType item3 in list_0)
        {
            closeShapeTool = Smethod26(closeShapeTool_0, item3.RequireModifiedShape().CAMShapeParam.ClosedShapeInnerObjects);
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
            CommonCutStep @class = new()
            {
                Index = num,
                CloseShapeTool_0 = closeShapeTool,
                CommonCutType_0 = commonCutType_,
                UnitPoint_0 = unitPoint_0
            };
            CommonCutStep item = @class;
            list.Add(item);
            CAMShapeTool camshapeTool_ = (CAMShapeTool)list_0[num].RequireModifiedShape().Clone();
            camshapeTool_ = Smethod28(list_0[num].RequireModifiedShape(), camshapeTool_);
            CommonCutLink class2 = new()
            {
                Index = num,
                CAMShapeTool_0 = camshapeTool_,
                CommonCutType_0 = list_0[num]
            };
            CommonCutLink item2 = class2;
            List<CommonCutLink> list2 = [item2];
            list = Smethod19(list2, list_0, list);
        }
        return list;
    }

    private static List<CommonCutStep> Smethod19(List<CommonCutLink> list_0, List<CommonCutType> list_1, List<CommonCutStep> list_2)
    {
        List<CommonCutLink> list = [.. list_0];
        for (int i = 0; i < list_0.Count; i++)
        {
            CAMShapeTool cAMShapeTool_ = list_0[i].CAMShapeTool_0;
            CommonCutType commonCutType_ = list_0[i].CommonCutType_0;
            int int_0 = list_0[i].Index;
            CommonCutStep? source = list_2.FirstOrDefault(item => item.Index == int_0);
            if (source?.CloseShapeTool_0 is not { } sourceContour)
            {
                continue;
            }

            int j;
            for (j = 0; j < list_1.Count; j++)
            {
                if (int_0 == j || list.FirstOrDefault(class1549_0 => class1549_0.Index.Equals(j)) != null)
                {
                    continue;
                }
                CommonCutType commonCutType = list_1[j];
                if (commonCutType is MirroredCommonCut mirroredCommonCut)
                {
                    CloseShapeTool closedShapeOuterLayer = cAMShapeTool_.CAMShapeParam.RequireClosedShapeOuterLayer();
                    if (closedShapeOuterLayer.IsPointOn(mirroredCommonCut.RequireRefLine().LineParam.StartPoint, bool0: false) && closedShapeOuterLayer.IsPointOn(mirroredCommonCut.RequireRefLine().LineParam.EndPoint, bool0: false))
                    {
                        CAMShapeTool camshapeTool_ = (CAMShapeTool)mirroredCommonCut.RequireModifiedShape().Clone();
                        camshapeTool_ = Smethod28(mirroredCommonCut.RequireModifiedShape(), camshapeTool_);
                        CommonCutLink @class = new()
                        {
                            Index = j,
                            CAMShapeTool_0 = camshapeTool_,
                            CommonCutType_0 = commonCutType
                        };
                        CommonCutLink item = @class;
                        list.Add(item);
                        CloseShapeTool closeShapeTool_ = (CloseShapeTool)sourceContour.Clone();
                        UnitPoint unitPoint_ = source.UnitPoint_0;
                        CommonCutStep class2 = Smethod20((CAMShapeTool)cAMShapeTool_.Clone(), commonCutType_, (CAMShapeTool)camshapeTool_.Clone(), commonCutType, closeShapeTool_, unitPoint_);
                        class2.Index = j;
                        list_2.Add(class2);
                    }
                    else
                    {
                        if (commonCutType_ is not MirroredCommonCut originalMirror)
                        {
                            continue;
                        }
                        CloseShapeTool closedShapeOuterLayer2 = commonCutType.RequireModifiedShape().CAMShapeParam.RequireClosedShapeOuterLayer();
                        if (closedShapeOuterLayer2.IsPointOn(originalMirror.RequireRefLine().LineParam.StartPoint, bool0: false) && closedShapeOuterLayer2.IsPointOn(originalMirror.RequireRefLine().LineParam.EndPoint, bool0: false))
                        {
                            CAMShapeTool camshapeTool_2 = (CAMShapeTool)commonCutType.RequireModifiedShape().Clone();
                            camshapeTool_2 = Smethod28(commonCutType.RequireModifiedShape(), camshapeTool_2);
                            CommonCutLink class3 = new()
                            {
                                Index = j,
                                CAMShapeTool_0 = camshapeTool_2,
                                CommonCutType_0 = commonCutType
                            };
                            CommonCutLink item2 = class3;
                            list.Add(item2);
                            CloseShapeTool closeShapeTool_2 = (CloseShapeTool)sourceContour.Clone();
                            UnitPoint unitPoint_2 = source.UnitPoint_0;
                            CommonCutStep class4 = Smethod20((CAMShapeTool)cAMShapeTool_.Clone(), commonCutType, (CAMShapeTool)camshapeTool_2.Clone(), commonCutType_, closeShapeTool_2, unitPoint_2);
                            class4.Index = j;
                            list_2.Add(class4);
                        }
                    }
                }
                else if (commonCutType is RotatedCommonCut rotatedCommonCut)
                {
                    if (cAMShapeTool_.CenterOfGravityPoint.EqualsInPrecision4(rotatedCommonCut.RefPoint))
                    {
                        CAMShapeTool camshapeTool_3 = (CAMShapeTool)rotatedCommonCut.RequireModifiedShape().Clone();
                        camshapeTool_3 = Smethod28(rotatedCommonCut.RequireModifiedShape(), camshapeTool_3);
                        CommonCutLink class5 = new()
                        {
                            Index = j,
                            CAMShapeTool_0 = camshapeTool_3,
                            CommonCutType_0 = commonCutType
                        };
                        CommonCutLink item3 = class5;
                        list.Add(item3);
                        CloseShapeTool closeShapeTool_3 = (CloseShapeTool)sourceContour.Clone();
                        UnitPoint unitPoint_3 = source.UnitPoint_0;
                        CommonCutStep class6 = Smethod20((CAMShapeTool)cAMShapeTool_.Clone(), commonCutType_, (CAMShapeTool)camshapeTool_3.Clone(), commonCutType, closeShapeTool_3, unitPoint_3);
                        class6.Index = j;
                        list_2.Add(class6);
                    }
                    else
                    {
                        if (commonCutType_ is not RotatedCommonCut originalRotation)
                        {
                            continue;
                        }
                        if (commonCutType.RequireModifiedShape().CenterOfGravityPoint.EqualsInPrecision4(originalRotation.RefPoint))
                        {
                            CAMShapeTool camshapeTool_4 = (CAMShapeTool)commonCutType.RequireModifiedShape().Clone();
                            camshapeTool_4 = Smethod28(commonCutType.RequireModifiedShape(), camshapeTool_4);
                            CommonCutLink class7 = new()
                            {
                                Index = j,
                                CAMShapeTool_0 = camshapeTool_4,
                                CommonCutType_0 = commonCutType
                            };
                            CommonCutLink item4 = class7;
                            list.Add(item4);
                            CloseShapeTool closeShapeTool_4 = (CloseShapeTool)sourceContour.Clone();
                            UnitPoint unitPoint_4 = source.UnitPoint_0;
                            CommonCutStep class8 = Smethod20((CAMShapeTool)cAMShapeTool_.Clone(), commonCutType, (CAMShapeTool)camshapeTool_4.Clone(), commonCutType_, closeShapeTool_4, unitPoint_4);
                            class8.Index = j;
                            list_2.Add(class8);
                        }
                    }
                }
                else
                {
                    if (commonCutType is not NormalCommonCut)
                    {
                        continue;
                    }
                    if (commonCutType_ is MirroredCommonCut mirroredCommonCut2)
                    {
                        CloseShapeTool closedShapeOuterLayer3 = commonCutType.RequireModifiedShape().CAMShapeParam.RequireClosedShapeOuterLayer();
                        if (closedShapeOuterLayer3.IsPointOn(mirroredCommonCut2.RequireRefLine().LineParam.StartPoint, bool0: false) && closedShapeOuterLayer3.IsPointOn(mirroredCommonCut2.RequireRefLine().LineParam.EndPoint, bool0: false))
                        {
                            CAMShapeTool camshapeTool_5 = (CAMShapeTool)commonCutType.RequireModifiedShape().Clone();
                            camshapeTool_5 = Smethod28(commonCutType.RequireModifiedShape(), camshapeTool_5);
                            CommonCutLink class9 = new()
                            {
                                Index = j,
                                CAMShapeTool_0 = camshapeTool_5,
                                CommonCutType_0 = commonCutType
                            };
                            CommonCutLink item5 = class9;
                            list.Add(item5);
                            CloseShapeTool closeShapeTool_5 = (CloseShapeTool)sourceContour.Clone();
                            UnitPoint unitPoint_5 = source.UnitPoint_0;
                            CommonCutStep class10 = Smethod20((CAMShapeTool)cAMShapeTool_.Clone(), commonCutType_, (CAMShapeTool)camshapeTool_5.Clone(), commonCutType, closeShapeTool_5, unitPoint_5);
                            class10.Index = j;
                            list_2.Add(class10);
                        }
                    }
                    else if (commonCutType_ is RotatedCommonCut rotatedCommonCut2)
                    {
                        if (commonCutType.RequireModifiedShape().CenterOfGravityPoint.EqualsInPrecision4(rotatedCommonCut2.RefPoint))
                        {
                            CAMShapeTool camshapeTool_6 = (CAMShapeTool)commonCutType.RequireModifiedShape().Clone();
                            camshapeTool_6 = Smethod28(commonCutType.RequireModifiedShape(), camshapeTool_6);
                            CommonCutLink class11 = new()
                            {
                                Index = j,
                                CAMShapeTool_0 = camshapeTool_6,
                                CommonCutType_0 = commonCutType
                            };
                            CommonCutLink item6 = class11;
                            list.Add(item6);
                            CloseShapeTool closeShapeTool_6 = (CloseShapeTool)sourceContour.Clone();
                            UnitPoint unitPoint_6 = source.UnitPoint_0;
                            CommonCutStep class12 = Smethod20((CAMShapeTool)cAMShapeTool_.Clone(), commonCutType_, (CAMShapeTool)camshapeTool_6.Clone(), commonCutType, closeShapeTool_6, unitPoint_6);
                            class12.Index = j;
                            list_2.Add(class12);
                        }
                    }
                    else if (commonCutType_ is NormalCommonCut)
                    {
                        CAMShapeTool camshapeTool_7 = (CAMShapeTool)commonCutType.RequireModifiedShape().Clone();
                        camshapeTool_7 = Smethod28(commonCutType.RequireModifiedShape(), camshapeTool_7);
                        CommonCutLink class13 = new()
                        {
                            Index = j,
                            CAMShapeTool_0 = camshapeTool_7,
                            CommonCutType_0 = commonCutType
                        };
                        CommonCutLink item7 = class13;
                        list.Add(item7);
                        CloseShapeTool closeShapeTool_7 = (CloseShapeTool)sourceContour.Clone();
                        UnitPoint unitPoint_7 = source.UnitPoint_0;
                        CommonCutStep class14 = Smethod20((CAMShapeTool)cAMShapeTool_.Clone(), commonCutType_, (CAMShapeTool)camshapeTool_7.Clone(), commonCutType, closeShapeTool_7, unitPoint_7);
                        class14.Index = j;
                        list_2.Add(class14);
                    }
                }
            }
        }
        bool foundMoreParts = list.Count > list_0.Count;
        list_0.Clear();
        list_0.AddRange(list);
        return foundMoreParts && list_0.Count < list_1.Count ? Smethod19(list_0, list_1, list_2) : list_2;
    }

    private static CommonCutStep Smethod20(CAMShapeTool camshapeTool_0, CommonCutType commonCutType_0, CAMShapeTool camshapeTool_1, CommonCutType commonCutType_1, CloseShapeTool closeShapeTool_0, UnitPoint unitPoint_0)
    {
        return Smethod21(camshapeTool_0, closeShapeTool_0, commonCutType_0, unitPoint_0, camshapeTool_1, commonCutType_1);
    }

    private static CommonCutStep Smethod21(CAMShapeTool camshapeTool_0, CloseShapeTool closeShapeTool_0, CommonCutType commonCutType_0, UnitPoint unitPoint_0, CAMShapeTool camshapeTool_1, CommonCutType commonCutType_1)
    {
        UnitPoint unitPoint_1 = default;
        if (commonCutType_1 is NormalCommonCut)
        {
            if (commonCutType_0 is MirroredCommonCut mirroredCommonCut)
            {
                CommonCutCommand.GetMirroredShape(ref camshapeTool_0, mirroredCommonCut.RequireRefLine());
                UnitPoint unitPoint_2 = new UnitPoint(camshapeTool_1.CurrentLocation.Location) - new UnitPoint(camshapeTool_0.CurrentLocation.Location);
                camshapeTool_0 = Smethod23(camshapeTool_0, unitPoint_2);
                Smethod24(ref unitPoint_0, mirroredCommonCut.RequireRefLine());
                unitPoint_1 = unitPoint_0;
            }
            else if (commonCutType_0 is RotatedCommonCut rotatedCommonCut)
            {
                double double_ = camshapeTool_1.RotationAngle - camshapeTool_0.RotationAngle;
                camshapeTool_0 = Smethod22(camshapeTool_0, double_, rotatedCommonCut.RefPoint);
                UnitPoint unitPoint_3 = new UnitPoint(camshapeTool_1.CurrentLocation.Location) - new UnitPoint(camshapeTool_0.CurrentLocation.Location);
                camshapeTool_0 = Smethod23(camshapeTool_0, unitPoint_3);
                unitPoint_1 = PointHelper.GetRotatedPoint(unitPoint_0, rotatedCommonCut.RefPoint, double_).Add(unitPoint_3);
            }
            else
            {
                UnitPoint unitPoint_4 = new UnitPoint(camshapeTool_1.CurrentLocation.Location) - new UnitPoint(camshapeTool_0.CurrentLocation.Location);
                camshapeTool_0 = Smethod23(camshapeTool_0, unitPoint_4);
                unitPoint_1 = unitPoint_0.Add(unitPoint_4);
            }
        }
        else if (commonCutType_1 is MirroredCommonCut mirroredCommonCut2)
        {
            CommonCutCommand.GetMirroredShape(ref camshapeTool_0, mirroredCommonCut2.RequireRefLine());
            UnitPoint unitPoint_5 = new UnitPoint(camshapeTool_1.CurrentLocation.Location) - new UnitPoint(camshapeTool_0.CurrentLocation.Location);
            camshapeTool_0 = Smethod23(camshapeTool_0, unitPoint_5);
            Smethod24(ref unitPoint_0, mirroredCommonCut2.RequireRefLine());
            unitPoint_1 = unitPoint_0;
        }
        else if (commonCutType_1 is RotatedCommonCut rotatedCommonCut2)
        {
            double double_2 = camshapeTool_1.RotationAngle - camshapeTool_0.RotationAngle;
            camshapeTool_0 = Smethod22(camshapeTool_0, double_2, rotatedCommonCut2.RefPoint);
            UnitPoint unitPoint_6 = new UnitPoint(camshapeTool_1.CurrentLocation.Location) - new UnitPoint(camshapeTool_0.CurrentLocation.Location);
            camshapeTool_0 = Smethod23(camshapeTool_0, unitPoint_6);
            unitPoint_1 = PointHelper.GetRotatedPoint(unitPoint_0, rotatedCommonCut2.RefPoint, double_2).Add(unitPoint_6);
        }
        CloseShapeTool? sourceContour = camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects.FirstOrDefault(contour =>
            string.Equals(contour.FamilyId, closeShapeTool_0.FamilyId, StringComparison.Ordinal));
        CloseShapeTool? closeShapeTool_1 = sourceContour == null
            ? null
            : Smethod26(sourceContour, camshapeTool_1.CAMShapeParam.ClosedShapeInnerObjects);
        CommonCutStep @class = new()
        {
            CommonCutType_0 = commonCutType_1,
            CloseShapeTool_0 = closeShapeTool_1,
            UnitPoint_0 = unitPoint_1
        };
        return @class;
    }

    private static CAMShapeTool Smethod22(CAMShapeTool camshapeTool_0, double double_0, UnitPoint unitPoint_0)
    {
        camshapeTool_0.RotateShape(double_0, unitPoint_0);
        camshapeTool_0.UpdateMeasurementsAndLocation();
        return camshapeTool_0;
    }

    private static CAMShapeTool Smethod23(CAMShapeTool camshapeTool_0, UnitPoint unitPoint_0)
    {
        camshapeTool_0.Move(unitPoint_0);
        camshapeTool_0.UpdateMeasurementsAndLocation();
        return camshapeTool_0;
    }

    private static void Smethod24(ref UnitPoint unitPoint_0, LineTool lineTool_0)
    {
        double xWhole;
        if (lineTool_0.LineParam.StartPoint.XWhole.EqualsInPrecision4(lineTool_0.LineParam.EndPoint.XWhole))
        {
            xWhole = LineHelper.LineMidpoint(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint).XWhole;
            unitPoint_0 = Smethod25(xWhole, unitPoint_0, CommonEnums.EFlipType.XFlip);
            return;
        }
        if (lineTool_0.LineParam.StartPoint.YWhole.EqualsInPrecision4(lineTool_0.LineParam.EndPoint.YWhole))
        {
            xWhole = LineHelper.LineMidpoint(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint).YWhole;
            unitPoint_0 = Smethod25(xWhole, unitPoint_0, CommonEnums.EFlipType.YFlip);
            return;
        }
        double num = LineHelper.LineAngle(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint);
        UnitPoint startPoint = lineTool_0.LineParam.StartPoint;
        lineTool_0.RotateShape(0.0 - num, startPoint);
        unitPoint_0 = PointHelper.GetRotatedPoint(unitPoint_0, startPoint, 0.0 - num);
        xWhole = LineHelper.LineMidpoint(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint).YWhole;
        unitPoint_0 = Smethod25(xWhole, unitPoint_0, CommonEnums.EFlipType.YFlip);
        unitPoint_0 = PointHelper.GetRotatedPoint(unitPoint_0, startPoint, num);
    }

    private static UnitPoint Smethod25(double double_0, UnitPoint unitPoint_0, CommonEnums.EFlipType eFlipType_0)
    {
        return PointHelper.GetRotatedPoint(unitPoint1: (eFlipType_0 != CommonEnums.EFlipType.XFlip) ? new UnitPoint(unitPoint_0.X, double_0) : new UnitPoint(double_0, unitPoint_0.Y), unitPoint0: unitPoint_0, double0: 180.0);
    }

    private static CloseShapeTool? Smethod26(CloseShapeTool closeShapeTool_0, List<CloseShapeTool> list_0)
    {
        CloseShapeTool? result = null;
        UnitPoint unitPoint_ = closeShapeTool_0.PolylinePoints.First();
        foreach (CloseShapeTool item in list_0)
        {
            if (item.IsPointOnOrInside(unitPoint_, bool0: false, 0.001))
            {
                result = item;
                break;
            }
        }
        return result;
    }

    private static bool Smethod27(IDrawObject idrawObject_0, CAMShapeTool camshapeTool_0, UnitPoint unitPoint_0, CamCanvas wpfcamCanvas_0, bool bool_0, LeadPointValidityInput leadPointValidityInput_0, ToolPath toolPath_0)
    {
        Configuration configurationSettings = wpfcamCanvas_0.ConfigurationSettings;
        double num = wpfcamCanvas_0.CoOrdinateSys.GetHitWidth();
        if (num > 3.0)
        {
            num = 3.0;
        }
        int num2 = -1;
        LeadPoint? leadPoint = toolPath_0.FindLeadPoint(idrawObject_0);
        if (leadPoint == null && idrawObject_0 is CloseShapeTool closeShapeTool2)
        {
            CloseShapeTool? closeShapeTool = closeShapeTool2;
            bool isOuterShape = closeShapeTool.IsOuterShape;
            int num3 = toolPath_0.FindIndex(leadPoint_0 => leadPoint_0.CamShape == camshapeTool_0 && leadPoint_0 is AutoCommonCutLeadPoint);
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
        List<CAMShapeTool> list_ = [.. from cAMShapeTool in wpfcamCanvas_0.GetCurrentCamShapes()
                                    where cAMShapeTool.UniqueID != camshapeTool_0.UniqueID
                                    select cAMShapeTool];
        if (num2 < 0)
        {
            LeadPoint? leadPoint2 = LeadHelper.CreateManualLeadPoint(idrawObject_0, camshapeTool_0, unitPoint_0, toolPath_0, out int int_, num, bool_0, list_, configurationSettings, leadPointValidityInput_0);
            if (leadPoint2 != null)
            {
                toolPath_0.Insert(int_, leadPoint2);
                return true;
            }
        }
        else
        {
            LeadPoint? leadPoint3 = LeadHelper.CreateMovedLeadPoint(leadPoint, camshapeTool_0, unitPoint_0, toolPath_0, num, bool_0, list_, leadPointValidityInput_0);
            if (leadPoint3 != null)
            {
                toolPath_0[num2] = leadPoint3;
                return true;
            }
        }
        return false;
    }

    private static CAMShapeTool Smethod28(CAMShapeTool camshapeTool_0, CAMShapeTool camshapeTool_1)
    {
        camshapeTool_1.Id = camshapeTool_0.Id;
        for (int i = 0; i < camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects.Count; i++)
        {
            camshapeTool_1.CAMShapeParam.ClosedShapeInnerObjects[i].Id = camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects[i].Id;
        }
        for (int j = 0; j < camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.Count; j++)
        {
            camshapeTool_1.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects[j].Id = camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects[j].Id;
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
