using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.DrawingGeometry;

namespace SteelsCAM.CadCam.CAM.Lead
{
    public class CuttingOrderHelper
    {
        internal class Class1565
        {
            [CompilerGenerated]
            private UnitPoint unitPoint_0;

            [CompilerGenerated]
            private IDrawObject idrawObject_0;

            [CompilerGenerated]
            private double double_0;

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

            public IDrawObject IDrawObject_0
            {
                [CompilerGenerated]
                get
                {
                    return idrawObject_0;
                }
                [CompilerGenerated]
                set
                {
                    idrawObject_0 = value;
                }
            }

            public double Double_0
            {
                [CompilerGenerated]
                get
                {
                    return double_0;
                }
                [CompilerGenerated]
                set
                {
                    double_0 = value;
                }
            }
        }

        private class Class1566 : IComparer<UnitPoint>
        {
            [CompilerGenerated]
            private CommonEnums.LeadLocationStrategy leadLocationStrategy_0;

            private CommonEnums.LeadLocationStrategy LeadLocationStrategy_0
            {
                [CompilerGenerated]
                get
                {
                    return leadLocationStrategy_0;
                }
                [CompilerGenerated]
                set
                {
                    leadLocationStrategy_0 = value;
                }
            }

            public Class1566(CommonEnums.LeadLocationStrategy leadLocationStrategy_1)
            {
                LeadLocationStrategy_0 = leadLocationStrategy_1;
            }

            public int Compare(UnitPoint x, UnitPoint y)
            {
                if (x.EqualsInPrecision4(y))
                {
                    return -1;
                }
                switch (LeadLocationStrategy_0)
                {
                    default:
                        return -1;
                    case CommonEnums.LeadLocationStrategy.BottomRight:
                        if (x.Y.EqualsInPrecision4(y.Y))
                        {
                            if (x.X.GreaterThanInP4(y.X))
                            {
                                return -1;
                            }
                            return 1;
                        }
                        if (x.Y.LessThanInP4(y.Y) && x.X.GreaterThanInP4(y.X))
                        {
                            return -1;
                        }
                        return 1;
                    case CommonEnums.LeadLocationStrategy.RightBottom:
                        if (x.X.EqualsInPrecision4(y.X))
                        {
                            if (x.Y.LessThanInP4(y.Y))
                            {
                                return -1;
                            }
                            return 1;
                        }
                        if (x.X.GreaterThanInP4(y.X) && x.Y.LessThanInP4(y.Y))
                        {
                            return -1;
                        }
                        return 1;
                    case CommonEnums.LeadLocationStrategy.BottomLeft:
                        if (x.Y.EqualsInPrecision4(y.Y))
                        {
                            if (x.X.LessThanInP4(y.X))
                            {
                                return -1;
                            }
                            return 1;
                        }
                        if (x.Y.LessThanInP4(y.Y) && x.X.LessThanInP4(y.X))
                        {
                            return -1;
                        }
                        return 1;
                    case CommonEnums.LeadLocationStrategy.LeftBottom:
                        if (x.X.EqualsInPrecision4(y.X))
                        {
                            if (x.Y.LessThanInP4(y.Y))
                            {
                                return -1;
                            }
                            return 1;
                        }
                        if (x.X.LessThanInP4(y.X) && x.Y.LessThanInP4(y.Y))
                        {
                            return -1;
                        }
                        return 1;
                    case CommonEnums.LeadLocationStrategy.TopLeft:
                        if (x.Y.EqualsInPrecision4(y.Y))
                        {
                            if (x.X.LessThanInP4(y.X))
                            {
                                return -1;
                            }
                            return 1;
                        }
                        if (x.Y.GreaterThanInP4(y.Y) && x.X.LessThanInP4(y.X))
                        {
                            return -1;
                        }
                        return 1;
                    case CommonEnums.LeadLocationStrategy.LeftTop:
                        if (x.X.EqualsInPrecision4(y.X))
                        {
                            if (x.Y.GreaterThanInP4(y.Y))
                            {
                                return -1;
                            }
                            return 1;
                        }
                        if (x.X.LessThanInP4(y.X) && x.Y.GreaterThanInP4(y.Y))
                        {
                            return -1;
                        }
                        return 1;
                    case CommonEnums.LeadLocationStrategy.TopRight:
                        if (x.Y.EqualsInPrecision4(y.Y))
                        {
                            if (x.X.GreaterThanInP4(y.X))
                            {
                                return -1;
                            }
                            return 1;
                        }
                        if (x.Y.GreaterThanInP4(y.Y) && x.X.GreaterThanInP4(y.X))
                        {
                            return -1;
                        }
                        return 1;
                    case CommonEnums.LeadLocationStrategy.RightTop:
                        if (x.X.EqualsInPrecision4(y.X))
                        {
                            if (x.Y.GreaterThanInP4(y.Y))
                            {
                                return -1;
                            }
                            return 1;
                        }
                        if (x.X.GreaterThanInP4(y.X) && x.Y.GreaterThanInP4(y.Y))
                        {
                            return -1;
                        }
                        return 1;
                }
            }
        }

        public static List<CloseShapeTool> GetInnerCloseShapesInCuttingOrder(IEnumerable<CloseShapeTool> ienumerable_0, Configuration configuration_0)
        {
            new List<CAMShapeTool>();
            foreach (CloseShapeTool item in ienumerable_0)
            {
                item.Children.Clear();
            }
            return smethod_16(configuration_0.InnerCuttingStrategy, configuration_0.InnerXAxisDirection, configuration_0.InnerYAxisDirection, ienumerable_0);
        }

        public static List<CloseShapeTool> OrderShapesAccordingToNearestNeighborAlgorithm(CommonEnums.AxisDirection axisDirection_0, CommonEnums.AxisDirection axisDirection_1, List<CloseShapeTool> list_0)
        {
            return smethod_26(axisDirection_0, axisDirection_1, list_0);
        }

        internal static List<CAMShapeTool> smethod_1(List<CAMShapeTool> list_0)
        {
            if (list_0 != null && list_0.Count != 0)
            {
                List<CAMShapeTool> list = new();
                List<CAMShapeTool> list2 = list_0.Where((CAMShapeTool cAMShapeTool2) => cAMShapeTool2.HasHoles).ToList();
                for (int num = 0; num < list2.Count; num++)
                {
                    CAMShapeTool cAMShapeTool = list2[num];
                    if (cAMShapeTool == null)
                    {
                        continue;
                    }
                    List<CloseShapeTool> closedShapeInnerObjects = cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects;
                    if (closedShapeInnerObjects != null && closedShapeInnerObjects.Count != 0)
                    {
                        for (int num2 = 0; num2 < closedShapeInnerObjects.Count; num2++)
                        {
                            closedShapeInnerObjects[num2]?.Children.Clear();
                        }
                    }
                }
                for (int num3 = 0; num3 < list_0.Count; num3++)
                {
                    CAMShapeTool camshapeTool_0 = list_0[num3];
                    if (camshapeTool_0 == null)
                    {
                        continue;
                    }
                    CloseShapeTool closeShapeTool_0 = null;
                    foreach (CloseShapeTool item in list2.SelectMany((CAMShapeTool cAMShapeTool2) => from closeShapeTool in cAMShapeTool2.CAMShapeParam.ClosedShapeInnerObjects
                                                                                                     where closeShapeTool.BoundingBox.ContainsIn4Precision(camshapeTool_0.BoundingBox)
                                                                                                     where closeShapeTool_0 == null || closeShapeTool_0.BoundingBox.ContainsIn4Precision(closeShapeTool.BoundingBox)
                                                                                                     select closeShapeTool))
                    {
                        closeShapeTool_0 = item;
                    }
                    if (closeShapeTool_0 != null)
                    {
                        closeShapeTool_0.Children.Add(camshapeTool_0);
                    }
                    else
                    {
                        list.Add(camshapeTool_0);
                    }
                }
                return list;
            }
            return null;
        }

        public static List<CAMShapeTool> GetShapesInCuttingOrder(IEnumerable<CAMShapeTool> ienumerable_0)
        {
            if (ienumerable_0 != null && ienumerable_0.Count() != 0)
            {
                Configuration configuration = Configuration.GetConfiguration();
                List<CAMShapeTool> list = new();
                foreach (CAMShapeTool item in ienumerable_0.Where((CAMShapeTool camshapeTool_0) => camshapeTool_0.HasHoles))
                {
                    foreach (CloseShapeTool closedShapeInnerObject in item.CAMShapeParam.ClosedShapeInnerObjects)
                    {
                        closedShapeInnerObject.Children.Clear();
                    }
                    list.Add(item);
                }
                List<CAMShapeTool> list2 = new();
                foreach (CAMShapeTool shape in ienumerable_0)
                {
                    CloseShapeTool closeShapeTool_0 = null;
                    foreach (CloseShapeTool item2 in list.SelectMany((CAMShapeTool camshapeTool_0) => from closeShapeTool in camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects
                                                                                                      where closeShapeTool.BoundingBox.ContainsIn4Precision(shape.BoundingBox)
                                                                                                      where closeShapeTool_0 == null || closeShapeTool_0.BoundingBox.ContainsIn4Precision(closeShapeTool.BoundingBox)
                                                                                                      select closeShapeTool))
                    {
                        closeShapeTool_0 = item2;
                    }
                    if (closeShapeTool_0 != null)
                    {
                        closeShapeTool_0.Children.Add(shape);
                    }
                    else
                    {
                        list2.Add(shape);
                    }
                }
                list2 = SetShapesInOrder(list2, configuration);
                List<CAMShapeTool> list_ = new();
                GetShapes(list2, ref list_);
                return list_;
            }
            return new List<CAMShapeTool>();
        }

        public static List<CAMShapeTool> SetShapesInOrder(IEnumerable<CAMShapeTool> ienumerable_0, Configuration configuration_0)
        {
            if (!ienumerable_0.Any())
            {
                return ienumerable_0.ToList();
            }
            List<CAMShapeTool> list = null;
            switch (configuration_0.CuttingStrategy)
            {
                case CommonEnums.CuttingStrategy.Strategy1:
                    list = smethod_6(ienumerable_0, configuration_0);
                    break;
                case CommonEnums.CuttingStrategy.Strategy2:
                    list = smethod_8(ienumerable_0, configuration_0);
                    break;
                case CommonEnums.CuttingStrategy.Strategy3:
                    list = smethod_10(ienumerable_0, configuration_0);
                    break;
                case CommonEnums.CuttingStrategy.Strategy4:
                    list = smethod_12(ienumerable_0, configuration_0);
                    break;
            }
            foreach (CAMShapeTool item in list.Where((CAMShapeTool camshapeTool_0) => camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects.Count > 0))
            {
                List<CloseShapeTool> list2 = smethod_16(configuration_0.InnerCuttingStrategy, configuration_0.InnerXAxisDirection, configuration_0.InnerYAxisDirection, item.CAMShapeParam.ClosedShapeInnerObjects);
                item.CAMShapeParam.ClosedShapeInnerObjects.Clear();
                item.CAMShapeParam.ClosedShapeInnerObjects.AddRange(list2);
                foreach (CloseShapeTool item2 in list2.Where((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.Children.Count > 0))
                {
                    List<CAMShapeTool> collection = SetShapesInOrder(item2.Children, configuration_0);
                    item2.Children.Clear();
                    item2.Children.AddRange(collection);
                }
                List<CloseShapeTool> collection2 = smethod_16(CommonEnums.CuttingStrategy.Strategy5, configuration_0.InnerXAxisDirection, configuration_0.InnerYAxisDirection, item.CAMShapeParam.MarkingShapes);
                item.CAMShapeParam.MarkingShapes.Clear();
                item.CAMShapeParam.MarkingShapes.AddRange(collection2);
                List<CloseShapeTool> collection3 = smethod_16(CommonEnums.CuttingStrategy.Strategy5, configuration_0.InnerXAxisDirection, configuration_0.InnerYAxisDirection, item.CAMShapeParam.OpenShapes);
                item.CAMShapeParam.OpenShapes.Clear();
                item.CAMShapeParam.OpenShapes.AddRange(collection3);
            }
            return list;
        }

        internal static List<CAMShapeTool> smethod_2(CommonEnums.CuttingStrategy cuttingStrategy_0, CommonEnums.AxisDirection axisDirection_0, CommonEnums.AxisDirection axisDirection_1, List<CAMShapeTool> list_0)
        {
            if (list_0 != null && list_0.Count >= 2)
            {
                List<CAMShapeTool> result = null;
                switch (cuttingStrategy_0)
                {
                    case CommonEnums.CuttingStrategy.Strategy1:
                        result = smethod_7(axisDirection_0, axisDirection_1, list_0);
                        break;
                    case CommonEnums.CuttingStrategy.Strategy2:
                        result = smethod_9(axisDirection_0, axisDirection_1, list_0);
                        break;
                    case CommonEnums.CuttingStrategy.Strategy3:
                        result = smethod_11(axisDirection_0, axisDirection_1, list_0);
                        break;
                    case CommonEnums.CuttingStrategy.Strategy4:
                        result = smethod_13(axisDirection_0, axisDirection_1, list_0);
                        break;
                }
                return result;
            }
            return list_0;
        }

        internal static List<CAMShapeTool> smethod_3(CommonEnums.CuttingStrategy cuttingStrategy_0, CommonEnums.AxisDirection axisDirection_0, CommonEnums.AxisDirection axisDirection_1, List<CAMShapeTool> list_0)
        {
            if (list_0 != null && list_0.Count >= 2)
            {
                List<CAMShapeTool> result = null;
                switch (cuttingStrategy_0)
                {
                    case CommonEnums.CuttingStrategy.Strategy1:
                        result = smethod_7(axisDirection_0, axisDirection_1, list_0);
                        break;
                    case CommonEnums.CuttingStrategy.Strategy2:
                        result = smethod_9(axisDirection_0, axisDirection_1, list_0);
                        break;
                    case CommonEnums.CuttingStrategy.Strategy3:
                        result = smethod_11(axisDirection_0, axisDirection_1, list_0);
                        break;
                    case CommonEnums.CuttingStrategy.Strategy4:
                        result = smethod_13(axisDirection_0, axisDirection_1, list_0);
                        break;
                    case CommonEnums.CuttingStrategy.Strategy5:
                        result = smethod_15(axisDirection_0, axisDirection_1, list_0);
                        break;
                }
                return result;
            }
            return list_0;
        }

        internal static List<CloseShapeTool> smethod_4(CommonEnums.CuttingStrategy cuttingStrategy_0, CommonEnums.AxisDirection axisDirection_0, CommonEnums.AxisDirection axisDirection_1, List<CloseShapeTool> list_0)
        {
            if (list_0 != null && list_0.Count >= 2)
            {
                List<CloseShapeTool> result = null;
                switch (cuttingStrategy_0)
                {
                    case CommonEnums.CuttingStrategy.Strategy1:
                        result = smethod_18(axisDirection_0, axisDirection_1, list_0);
                        break;
                    case CommonEnums.CuttingStrategy.Strategy2:
                        result = SetCloseShapesAsStrategy2(axisDirection_0, axisDirection_1, list_0);
                        break;
                    case CommonEnums.CuttingStrategy.Strategy3:
                        result = smethod_22(axisDirection_0, axisDirection_1, list_0);
                        break;
                    case CommonEnums.CuttingStrategy.Strategy4:
                        result = SetCloseShapesAsStrategy4(axisDirection_0, axisDirection_1, list_0);
                        break;
                    case CommonEnums.CuttingStrategy.Strategy5:
                        result = smethod_26(axisDirection_0, axisDirection_1, list_0);
                        break;
                }
                return result;
            }
            return list_0;
        }

        private static List<CAMShapeTool> smethod_6(IEnumerable<CAMShapeTool> ienumerable_0, Configuration configuration_0)
        {
            if (configuration_0.XAxisDirection == CommonEnums.AxisDirection.Positive)
            {
                if (configuration_0.YAxisDirection == CommonEnums.AxisDirection.Positive)
                {
                    return (from camshapeTool_0 in ienumerable_0
                            orderby camshapeTool_0.BoundingBox.Left.Round(), camshapeTool_0.BoundingBox.Top.Round(), camshapeTool_0.BoundingBox.Right.Round(), camshapeTool_0.BoundingBox.Bottom.Round()
                            select camshapeTool_0).ToList();
                }
                return (from camshapeTool_0 in ienumerable_0
                        orderby camshapeTool_0.BoundingBox.Left.Round(), camshapeTool_0.BoundingBox.Bottom.Round() descending, camshapeTool_0.BoundingBox.Right.Round(), camshapeTool_0.BoundingBox.Top.Round()
                        select camshapeTool_0).ToList();
            }
            if (configuration_0.YAxisDirection == CommonEnums.AxisDirection.Positive)
            {
                return (from camshapeTool_0 in ienumerable_0
                        orderby camshapeTool_0.BoundingBox.Right.Round() descending, camshapeTool_0.BoundingBox.Top.Round(), camshapeTool_0.BoundingBox.Left.Round() descending, camshapeTool_0.BoundingBox.Bottom.Round()
                        select camshapeTool_0).ToList();
            }
            return (from camshapeTool_0 in ienumerable_0
                    orderby camshapeTool_0.BoundingBox.Bottom.Round() descending
                    orderby camshapeTool_0.BoundingBox.Right.Round() descending
                    select camshapeTool_0).ToList();
        }

        private static List<CAMShapeTool> smethod_7(CommonEnums.AxisDirection axisDirection_0, CommonEnums.AxisDirection axisDirection_1, IEnumerable<CAMShapeTool> ienumerable_0)
        {
            if (axisDirection_0 == CommonEnums.AxisDirection.Positive)
            {
                if (axisDirection_1 == CommonEnums.AxisDirection.Positive)
                {
                    return (from camshapeTool_0 in ienumerable_0
                            orderby camshapeTool_0.BoundingBox.Left.Round(), camshapeTool_0.BoundingBox.Top.Round(), camshapeTool_0.BoundingBox.Right.Round(), camshapeTool_0.BoundingBox.Bottom.Round()
                            select camshapeTool_0).ToList();
                }
                return (from camshapeTool_0 in ienumerable_0
                        orderby camshapeTool_0.BoundingBox.Left.Round(), camshapeTool_0.BoundingBox.Bottom.Round() descending, camshapeTool_0.BoundingBox.Right.Round(), camshapeTool_0.BoundingBox.Top.Round()
                        select camshapeTool_0).ToList();
            }
            if (axisDirection_1 == CommonEnums.AxisDirection.Positive)
            {
                return (from camshapeTool_0 in ienumerable_0
                        orderby camshapeTool_0.BoundingBox.Right.Round() descending, camshapeTool_0.BoundingBox.Top.Round(), camshapeTool_0.BoundingBox.Left.Round() descending, camshapeTool_0.BoundingBox.Bottom.Round()
                        select camshapeTool_0).ToList();
            }
            return (from camshapeTool_0 in ienumerable_0
                    orderby camshapeTool_0.BoundingBox.Bottom.Round() descending
                    orderby camshapeTool_0.BoundingBox.Right.Round() descending
                    select camshapeTool_0).ToList();
        }

        private static List<CAMShapeTool> smethod_8(IEnumerable<CAMShapeTool> ienumerable_0, Configuration configuration_0)
        {
            List<CAMShapeTool> list2;
            if (configuration_0.XAxisDirection == CommonEnums.AxisDirection.Positive)
            {
                if (configuration_0.YAxisDirection == CommonEnums.AxisDirection.Positive)
                {
                    List<CAMShapeTool> list = new();
                    list2 = ienumerable_0.ToList();
                    bool flag = false;
                    while (true)
                    {
                        list2 = (from camshapeTool_0 in list2
                                 orderby camshapeTool_0.BoundingBox.Left.Round(), camshapeTool_0.BoundingBox.Top.Round()
                                 select camshapeTool_0).ToList();
                        if ((list.Count == 0 || flag) && list2.Any())
                        {
                            flag = false;
                            list.Add(list2[0]);
                            list2.RemoveAt(0);
                        }
                        while (true)
                        {
                            if (list2.Count > 0)
                            {
                                int num = 0;
                                while (num < list2.Count)
                                {
                                    CAMShapeTool cAMShapeTool = list2[0];
                                    if (!(cAMShapeTool.BoundingBox.Y < list[list.Count - 1].BoundingBox.Y))
                                    {
                                        list.Add(cAMShapeTool);
                                        list2.Remove(cAMShapeTool);
                                        num = -1;
                                        num = 0;
                                        continue;
                                    }
                                    goto IL_00fa;
                                }
                                if (list2.Count != 0)
                                {
                                    goto IL_00fa;
                                }
                            }
                            return list;
                        IL_00fa:
                            list2 = (from camshapeTool_0 in list2
                                     orderby camshapeTool_0.BoundingBox.Left.Round(), camshapeTool_0.BoundingBox.Bottom.Round() descending
                                     select camshapeTool_0).ToList();
                            list.Add(list2[0]);
                            list2.RemoveAt(0);
                            for (int num2 = 0; num2 < list2.Count; num2 = 0)
                            {
                                CAMShapeTool cAMShapeTool2 = list2[0];
                                if (!(cAMShapeTool2.BoundingBox.Bottom <= list[list.Count - 1].BoundingBox.Bottom))
                                {
                                    goto end_IL_01b6;
                                }
                                list.Add(cAMShapeTool2);
                                list2.Remove(cAMShapeTool2);
                                num2 = -1;
                            }
                            continue;
                        end_IL_01b6:
                            break;
                        }
                        flag = true;
                    }
                }
                List<CAMShapeTool> list3 = new();
                list2 = ienumerable_0.ToList();
                while (true)
                {
                    list2 = (from camshapeTool_0 in list2
                             orderby camshapeTool_0.BoundingBox.Left.Round(), camshapeTool_0.BoundingBox.Bottom.Round() descending
                             select camshapeTool_0).ToList();
                    if (list3.Count == 0)
                    {
                        list3.Add(list2[0]);
                        list2.RemoveAt(0);
                    }
                    while (true)
                    {
                        if (list2.Count > 0)
                        {
                            int num3 = 0;
                            while (num3 < list2.Count)
                            {
                                CAMShapeTool cAMShapeTool3 = list2[0];
                                if (!(cAMShapeTool3.BoundingBox.Y > list3[list3.Count - 1].BoundingBox.Y))
                                {
                                    list3.Add(cAMShapeTool3);
                                    list2.Remove(cAMShapeTool3);
                                    num3 = -1;
                                    num3 = 0;
                                    continue;
                                }
                                goto IL_02c4;
                            }
                            if (list2.Count != 0)
                            {
                                goto IL_02c4;
                            }
                        }
                        return list3;
                    IL_02c4:
                        list2 = (from camshapeTool_0 in list2
                                 orderby camshapeTool_0.BoundingBox.Left.Round(), camshapeTool_0.BoundingBox.Top.Round()
                                 select camshapeTool_0).ToList();
                        list3.Add(list2[0]);
                        list2.RemoveAt(0);
                        for (int num4 = 0; num4 < list2.Count; num4 = 0)
                        {
                            CAMShapeTool cAMShapeTool4 = list2[0];
                            if (cAMShapeTool4.BoundingBox.Bottom < list3[list3.Count - 1].BoundingBox.Bottom)
                            {
                                goto end_IL_0387;
                            }
                            list3.Add(cAMShapeTool4);
                            list2.Remove(cAMShapeTool4);
                            num4 = -1;
                        }
                        continue;
                    end_IL_0387:
                        break;
                    }
                }
            }
            if (configuration_0.YAxisDirection == CommonEnums.AxisDirection.Positive)
            {
                List<CAMShapeTool> list4 = new();
                list2 = ienumerable_0.ToList();
                while (true)
                {
                    list2 = (from camshapeTool_0 in list2
                             orderby camshapeTool_0.BoundingBox.Right.Round() descending, camshapeTool_0.BoundingBox.Top.Round()
                             select camshapeTool_0).ToList();
                    list4.Add(list2[0]);
                    list2.RemoveAt(0);
                    while (true)
                    {
                        if (list2.Count > 0)
                        {
                            int num5 = 0;
                            while (num5 < list2.Count)
                            {
                                CAMShapeTool cAMShapeTool5 = list2[0];
                                if (!(cAMShapeTool5.BoundingBox.Y < list4[list4.Count - 1].BoundingBox.Y))
                                {
                                    list4.Add(cAMShapeTool5);
                                    list2.Remove(cAMShapeTool5);
                                    num5 = -1;
                                    num5 = 0;
                                    continue;
                                }
                                goto IL_048e;
                            }
                            if (list2.Count != 0)
                            {
                                goto IL_048e;
                            }
                        }
                        return list4;
                    IL_048e:
                        list2 = (from camshapeTool_0 in list2
                                 orderby camshapeTool_0.BoundingBox.Right.Round() descending, camshapeTool_0.BoundingBox.Bottom.Round() descending
                                 select camshapeTool_0).ToList();
                        list4.Add(list2[0]);
                        list2.RemoveAt(0);
                        for (int num6 = 0; num6 < list2.Count; num6 = 0)
                        {
                            CAMShapeTool cAMShapeTool6 = list2[0];
                            if (cAMShapeTool6.BoundingBox.Bottom > list4[list4.Count - 1].BoundingBox.Bottom)
                            {
                                goto end_IL_0551;
                            }
                            list4.Add(cAMShapeTool6);
                            list2.Remove(cAMShapeTool6);
                            num6 = -1;
                        }
                        continue;
                    end_IL_0551:
                        break;
                    }
                }
            }
            List<CAMShapeTool> list5 = new();
            list2 = ienumerable_0.ToList();
            while (true)
            {
                list2 = (from camshapeTool_0 in list2
                         orderby camshapeTool_0.BoundingBox.Right.Round() descending, camshapeTool_0.BoundingBox.Bottom.Round() descending
                         select camshapeTool_0).ToList();
                if (list5.Count == 0)
                {
                    list5.Add(list2[0]);
                    list2.RemoveAt(0);
                }
                while (true)
                {
                    if (list2.Count > 0)
                    {
                        int num7 = 0;
                        while (num7 < list2.Count)
                        {
                            CAMShapeTool cAMShapeTool7 = list2[0];
                            if (!(cAMShapeTool7.BoundingBox.Y > list5[list5.Count - 1].BoundingBox.Y))
                            {
                                list5.Add(cAMShapeTool7);
                                list2.Remove(cAMShapeTool7);
                                num7 = -1;
                                num7 = 0;
                                continue;
                            }
                            goto IL_0659;
                        }
                        if (list2.Count != 0)
                        {
                            goto IL_0659;
                        }
                    }
                    return list5;
                IL_0659:
                    list2 = (from camshapeTool_0 in list2
                             orderby camshapeTool_0.BoundingBox.Right.Round() descending, camshapeTool_0.BoundingBox.Top.Round()
                             select camshapeTool_0).ToList();
                    list5.Add(list2[0]);
                    list2.RemoveAt(0);
                    for (int num8 = 0; num8 < list2.Count; num8 = 0)
                    {
                        CAMShapeTool cAMShapeTool8 = list2[0];
                        if (cAMShapeTool8.BoundingBox.Bottom < list5[list5.Count - 1].BoundingBox.Bottom)
                        {
                            goto end_IL_071c;
                        }
                        list5.Add(cAMShapeTool8);
                        list2.Remove(cAMShapeTool8);
                        num8 = -1;
                    }
                    continue;
                end_IL_071c:
                    break;
                }
            }
        }

        private static List<CAMShapeTool> smethod_9(CommonEnums.AxisDirection axisDirection_0, CommonEnums.AxisDirection axisDirection_1, IEnumerable<CAMShapeTool> ienumerable_0)
        {
            List<CAMShapeTool> list2;
            if (axisDirection_0 == CommonEnums.AxisDirection.Positive)
            {
                if (axisDirection_1 == CommonEnums.AxisDirection.Positive)
                {
                    List<CAMShapeTool> list = new();
                    list2 = ienumerable_0.ToList();
                    bool flag = false;
                    while (true)
                    {
                        list2 = (from camshapeTool_0 in list2
                                 orderby camshapeTool_0.BoundingBox.Left.Round(), camshapeTool_0.BoundingBox.Top.Round()
                                 select camshapeTool_0).ToList();
                        if (list.Count == 0 || flag)
                        {
                            flag = false;
                            list.Add(list2[0]);
                            list2.RemoveAt(0);
                        }
                        while (true)
                        {
                            if (list2.Count > 0)
                            {
                                int num = 0;
                                while (num < list2.Count)
                                {
                                    CAMShapeTool cAMShapeTool = list2[0];
                                    if (!(cAMShapeTool.BoundingBox.Y < list[list.Count - 1].BoundingBox.Y))
                                    {
                                        list.Add(cAMShapeTool);
                                        list2.Remove(cAMShapeTool);
                                        num = -1;
                                        num = 0;
                                        continue;
                                    }
                                    goto IL_00e5;
                                }
                                if (list2.Count != 0)
                                {
                                    goto IL_00e5;
                                }
                            }
                            return list;
                        IL_00e5:
                            list2 = (from camshapeTool_0 in list2
                                     orderby camshapeTool_0.BoundingBox.Left.Round(), camshapeTool_0.BoundingBox.Bottom.Round() descending
                                     select camshapeTool_0).ToList();
                            list.Add(list2[0]);
                            list2.RemoveAt(0);
                            for (int num2 = 0; num2 < list2.Count; num2 = 0)
                            {
                                CAMShapeTool cAMShapeTool2 = list2[0];
                                if (!(cAMShapeTool2.BoundingBox.Bottom <= list[list.Count - 1].BoundingBox.Bottom))
                                {
                                    goto end_IL_01a1;
                                }
                                list.Add(cAMShapeTool2);
                                list2.Remove(cAMShapeTool2);
                                num2 = -1;
                            }
                            continue;
                        end_IL_01a1:
                            break;
                        }
                        flag = true;
                    }
                }
                List<CAMShapeTool> list3 = new();
                list2 = ienumerable_0.ToList();
                while (true)
                {
                    list2 = (from camshapeTool_0 in list2
                             orderby camshapeTool_0.BoundingBox.Left.Round(), camshapeTool_0.BoundingBox.Bottom.Round() descending
                             select camshapeTool_0).ToList();
                    if (list3.Count == 0)
                    {
                        list3.Add(list2[0]);
                        list2.RemoveAt(0);
                    }
                    while (true)
                    {
                        if (list2.Count > 0)
                        {
                            int num3 = 0;
                            while (num3 < list2.Count)
                            {
                                CAMShapeTool cAMShapeTool3 = list2[0];
                                if (!(cAMShapeTool3.BoundingBox.Y > list3[list3.Count - 1].BoundingBox.Y))
                                {
                                    list3.Add(cAMShapeTool3);
                                    list2.Remove(cAMShapeTool3);
                                    num3 = -1;
                                    num3 = 0;
                                    continue;
                                }
                                goto IL_02af;
                            }
                            if (list2.Count != 0)
                            {
                                goto IL_02af;
                            }
                        }
                        return list3;
                    IL_02af:
                        list2 = (from camshapeTool_0 in list2
                                 orderby camshapeTool_0.BoundingBox.Left.Round(), camshapeTool_0.BoundingBox.Top.Round()
                                 select camshapeTool_0).ToList();
                        list3.Add(list2[0]);
                        list2.RemoveAt(0);
                        for (int num4 = 0; num4 < list2.Count; num4 = 0)
                        {
                            CAMShapeTool cAMShapeTool4 = list2[0];
                            if (cAMShapeTool4.BoundingBox.Bottom < list3[list3.Count - 1].BoundingBox.Bottom)
                            {
                                goto end_IL_0372;
                            }
                            list3.Add(cAMShapeTool4);
                            list2.Remove(cAMShapeTool4);
                            num4 = -1;
                        }
                        continue;
                    end_IL_0372:
                        break;
                    }
                }
            }
            if (axisDirection_1 == CommonEnums.AxisDirection.Positive)
            {
                List<CAMShapeTool> list4 = new();
                list2 = ienumerable_0.ToList();
                while (true)
                {
                    list2 = (from camshapeTool_0 in list2
                             orderby camshapeTool_0.BoundingBox.Right.Round() descending, camshapeTool_0.BoundingBox.Top.Round()
                             select camshapeTool_0).ToList();
                    list4.Add(list2[0]);
                    list2.RemoveAt(0);
                    while (true)
                    {
                        if (list2.Count > 0)
                        {
                            int num5 = 0;
                            while (num5 < list2.Count)
                            {
                                CAMShapeTool cAMShapeTool5 = list2[0];
                                if (!(cAMShapeTool5.BoundingBox.Y < list4[list4.Count - 1].BoundingBox.Y))
                                {
                                    list4.Add(cAMShapeTool5);
                                    list2.Remove(cAMShapeTool5);
                                    num5 = -1;
                                    num5 = 0;
                                    continue;
                                }
                                goto IL_0474;
                            }
                            if (list2.Count != 0)
                            {
                                goto IL_0474;
                            }
                        }
                        return list4;
                    IL_0474:
                        list2 = (from camshapeTool_0 in list2
                                 orderby camshapeTool_0.BoundingBox.Right.Round() descending, camshapeTool_0.BoundingBox.Bottom.Round() descending
                                 select camshapeTool_0).ToList();
                        list4.Add(list2[0]);
                        list2.RemoveAt(0);
                        for (int num6 = 0; num6 < list2.Count; num6 = 0)
                        {
                            CAMShapeTool cAMShapeTool6 = list2[0];
                            if (cAMShapeTool6.BoundingBox.Bottom > list4[list4.Count - 1].BoundingBox.Bottom)
                            {
                                goto end_IL_0537;
                            }
                            list4.Add(cAMShapeTool6);
                            list2.Remove(cAMShapeTool6);
                            num6 = -1;
                        }
                        continue;
                    end_IL_0537:
                        break;
                    }
                }
            }
            List<CAMShapeTool> list5 = new();
            list2 = ienumerable_0.ToList();
            while (true)
            {
                list2 = (from camshapeTool_0 in list2
                         orderby camshapeTool_0.BoundingBox.Right.Round() descending, camshapeTool_0.BoundingBox.Bottom.Round() descending
                         select camshapeTool_0).ToList();
                if (list5.Count == 0)
                {
                    list5.Add(list2[0]);
                    list2.RemoveAt(0);
                }
                while (true)
                {
                    if (list2.Count > 0)
                    {
                        int num7 = 0;
                        while (num7 < list2.Count)
                        {
                            CAMShapeTool cAMShapeTool7 = list2[0];
                            if (!(cAMShapeTool7.BoundingBox.Y > list5[list5.Count - 1].BoundingBox.Y))
                            {
                                list5.Add(cAMShapeTool7);
                                list2.Remove(cAMShapeTool7);
                                num7 = -1;
                                num7 = 0;
                                continue;
                            }
                            goto IL_063f;
                        }
                        if (list2.Count != 0)
                        {
                            goto IL_063f;
                        }
                    }
                    return list5;
                IL_063f:
                    list2 = (from camshapeTool_0 in list2
                             orderby camshapeTool_0.BoundingBox.Right.Round() descending, camshapeTool_0.BoundingBox.Top.Round()
                             select camshapeTool_0).ToList();
                    list5.Add(list2[0]);
                    list2.RemoveAt(0);
                    for (int num8 = 0; num8 < list2.Count; num8 = 0)
                    {
                        CAMShapeTool cAMShapeTool8 = list2[0];
                        if (cAMShapeTool8.BoundingBox.Bottom < list5[list5.Count - 1].BoundingBox.Bottom)
                        {
                            goto end_IL_0702;
                        }
                        list5.Add(cAMShapeTool8);
                        list2.Remove(cAMShapeTool8);
                        num8 = -1;
                    }
                    continue;
                end_IL_0702:
                    break;
                }
            }
        }

        private static List<CAMShapeTool> smethod_10(IEnumerable<CAMShapeTool> ienumerable_0, Configuration configuration_0)
        {
            if (configuration_0.XAxisDirection == CommonEnums.AxisDirection.Positive)
            {
                if (configuration_0.YAxisDirection == CommonEnums.AxisDirection.Positive)
                {
                    return (from camshapeTool_0 in ienumerable_0
                            orderby camshapeTool_0.BoundingBox.Top.Round(), camshapeTool_0.BoundingBox.Left.Round(), camshapeTool_0.BoundingBox.Right.Round(), camshapeTool_0.BoundingBox.Bottom.Round()
                            select camshapeTool_0).ToList();
                }
                return (from camshapeTool_0 in ienumerable_0
                        orderby camshapeTool_0.BoundingBox.Bottom.Round() descending, camshapeTool_0.BoundingBox.Left.Round(), camshapeTool_0.BoundingBox.Right.Round(), camshapeTool_0.BoundingBox.Top.Round()
                        select camshapeTool_0).ToList();
            }
            if (configuration_0.YAxisDirection == CommonEnums.AxisDirection.Positive)
            {
                return (from camshapeTool_0 in ienumerable_0
                        orderby camshapeTool_0.BoundingBox.Top.Round(), camshapeTool_0.BoundingBox.Right.Round() descending, camshapeTool_0.BoundingBox.Left.Round(), camshapeTool_0.BoundingBox.Bottom.Round()
                        select camshapeTool_0).ToList();
            }
            return (from camshapeTool_0 in ienumerable_0
                    orderby camshapeTool_0.BoundingBox.Bottom.Round() descending, camshapeTool_0.BoundingBox.Right.Round() descending, camshapeTool_0.BoundingBox.Left.Round(), camshapeTool_0.BoundingBox.Top.Round()
                    select camshapeTool_0).ToList();
        }

        private static List<CAMShapeTool> smethod_11(CommonEnums.AxisDirection axisDirection_0, CommonEnums.AxisDirection axisDirection_1, IEnumerable<CAMShapeTool> ienumerable_0)
        {
            if (axisDirection_0 == CommonEnums.AxisDirection.Positive)
            {
                if (axisDirection_1 == CommonEnums.AxisDirection.Positive)
                {
                    return (from camshapeTool_0 in ienumerable_0
                            orderby camshapeTool_0.BoundingBox.Top.Round(), camshapeTool_0.BoundingBox.Left.Round(), camshapeTool_0.BoundingBox.Right.Round(), camshapeTool_0.BoundingBox.Bottom.Round()
                            select camshapeTool_0).ToList();
                }
                return (from camshapeTool_0 in ienumerable_0
                        orderby camshapeTool_0.BoundingBox.Bottom.Round() descending, camshapeTool_0.BoundingBox.Left.Round(), camshapeTool_0.BoundingBox.Right.Round(), camshapeTool_0.BoundingBox.Top.Round()
                        select camshapeTool_0).ToList();
            }
            if (axisDirection_1 == CommonEnums.AxisDirection.Positive)
            {
                return (from camshapeTool_0 in ienumerable_0
                        orderby camshapeTool_0.BoundingBox.Top.Round(), camshapeTool_0.BoundingBox.Right.Round() descending, camshapeTool_0.BoundingBox.Left.Round(), camshapeTool_0.BoundingBox.Bottom.Round()
                        select camshapeTool_0).ToList();
            }
            return (from camshapeTool_0 in ienumerable_0
                    orderby camshapeTool_0.BoundingBox.Bottom.Round() descending, camshapeTool_0.BoundingBox.Right.Round() descending, camshapeTool_0.BoundingBox.Left.Round(), camshapeTool_0.BoundingBox.Top.Round()
                    select camshapeTool_0).ToList();
        }

        private static List<CAMShapeTool> smethod_12(IEnumerable<CAMShapeTool> ienumerable_0, Configuration configuration_0)
        {
            List<CAMShapeTool> list2;
            if (configuration_0.XAxisDirection == CommonEnums.AxisDirection.Positive)
            {
                if (configuration_0.YAxisDirection == CommonEnums.AxisDirection.Positive)
                {
                    List<CAMShapeTool> list = new();
                    list2 = ienumerable_0.ToList();
                    bool flag = false;
                    while (true)
                    {
                        list2 = (from camshapeTool_0 in list2
                                 orderby camshapeTool_0.BoundingBox.Top.Round(), camshapeTool_0.BoundingBox.Left.Round()
                                 select camshapeTool_0).ToList();
                        if (list.Count == 0 || flag)
                        {
                            flag = false;
                            list.Add(list2[0]);
                            list2.RemoveAt(0);
                        }
                        while (true)
                        {
                            if (list2.Count > 0)
                            {
                                int num = 0;
                                while (num < list2.Count)
                                {
                                    CAMShapeTool cAMShapeTool = list2[0];
                                    if (!(cAMShapeTool.BoundingBox.X < list[list.Count - 1].BoundingBox.X))
                                    {
                                        list.Add(cAMShapeTool);
                                        list2.Remove(cAMShapeTool);
                                        num = -1;
                                        num = 0;
                                        continue;
                                    }
                                    goto IL_00ef;
                                }
                                if (list2.Count != 0)
                                {
                                    goto IL_00ef;
                                }
                            }
                            return list;
                        IL_00ef:
                            list2 = (from camshapeTool_0 in list2
                                     orderby camshapeTool_0.BoundingBox.Top.Round(), camshapeTool_0.BoundingBox.Right.Round() descending
                                     select camshapeTool_0).ToList();
                            list.Add(list2[0]);
                            list2.RemoveAt(0);
                            for (int num2 = 0; num2 < list2.Count; num2 = 0)
                            {
                                CAMShapeTool cAMShapeTool2 = list2[0];
                                if (!(cAMShapeTool2.BoundingBox.Right <= list[list.Count - 1].BoundingBox.Right))
                                {
                                    goto end_IL_01ab;
                                }
                                list.Add(cAMShapeTool2);
                                list2.Remove(cAMShapeTool2);
                                num2 = -1;
                            }
                            continue;
                        end_IL_01ab:
                            break;
                        }
                        flag = true;
                    }
                }
                List<CAMShapeTool> list3 = new();
                list2 = ienumerable_0.ToList();
                while (true)
                {
                    list2 = (from camshapeTool_0 in list2
                             orderby camshapeTool_0.BoundingBox.Bottom.Round() descending, camshapeTool_0.BoundingBox.Left.Round()
                             select camshapeTool_0).ToList();
                    if (list3.Count == 0)
                    {
                        list3.Add(list2[0]);
                        list2.RemoveAt(0);
                    }
                    while (true)
                    {
                        if (list2.Count > 0)
                        {
                            int num3 = 0;
                            while (num3 < list2.Count)
                            {
                                CAMShapeTool cAMShapeTool3 = list2[0];
                                if (!(cAMShapeTool3.BoundingBox.X < list3[list3.Count - 1].BoundingBox.X))
                                {
                                    list3.Add(cAMShapeTool3);
                                    list2.Remove(cAMShapeTool3);
                                    num3 = -1;
                                    num3 = 0;
                                    continue;
                                }
                                goto IL_02b9;
                            }
                            if (list2.Count != 0)
                            {
                                goto IL_02b9;
                            }
                        }
                        return list3;
                    IL_02b9:
                        list2 = (from camshapeTool_0 in list2
                                 orderby camshapeTool_0.BoundingBox.Bottom.Round() descending, camshapeTool_0.BoundingBox.Right.Round() descending
                                 select camshapeTool_0).ToList();
                        list3.Add(list2[0]);
                        list2.RemoveAt(0);
                        for (int num4 = 0; num4 < list2.Count; num4 = 0)
                        {
                            CAMShapeTool cAMShapeTool4 = list2[0];
                            if (cAMShapeTool4.BoundingBox.Right > list3[list3.Count - 1].BoundingBox.Right)
                            {
                                goto end_IL_037c;
                            }
                            list3.Add(cAMShapeTool4);
                            list2.Remove(cAMShapeTool4);
                            num4 = -1;
                        }
                        continue;
                    end_IL_037c:
                        break;
                    }
                }
            }
            if (configuration_0.YAxisDirection == CommonEnums.AxisDirection.Positive)
            {
                List<CAMShapeTool> list4 = new();
                list2 = ienumerable_0.ToList();
                while (true)
                {
                    list2 = (from camshapeTool_0 in list2
                             orderby camshapeTool_0.BoundingBox.Top.Round(), camshapeTool_0.BoundingBox.Right.Round() descending
                             select camshapeTool_0).ToList();
                    list4.Add(list2[0]);
                    list2.RemoveAt(0);
                    while (true)
                    {
                        if (list2.Count > 0)
                        {
                            int num5 = 0;
                            while (num5 < list2.Count)
                            {
                                CAMShapeTool cAMShapeTool5 = list2[0];
                                if (!(cAMShapeTool5.BoundingBox.Right > list4[list4.Count - 1].BoundingBox.Right))
                                {
                                    list4.Add(cAMShapeTool5);
                                    list2.Remove(cAMShapeTool5);
                                    num5 = -1;
                                    num5 = 0;
                                    continue;
                                }
                                goto IL_0483;
                            }
                            if (list2.Count != 0)
                            {
                                goto IL_0483;
                            }
                        }
                        return list4;
                    IL_0483:
                        list2 = (from camshapeTool_0 in list2
                                 orderby camshapeTool_0.BoundingBox.Top.Round(), camshapeTool_0.BoundingBox.Left.Round()
                                 select camshapeTool_0).ToList();
                        list4.Add(list2[0]);
                        list2.RemoveAt(0);
                        for (int num6 = 0; num6 < list2.Count; num6 = 0)
                        {
                            CAMShapeTool cAMShapeTool6 = list2[0];
                            if (cAMShapeTool6.BoundingBox.X < list4[list4.Count - 1].BoundingBox.X)
                            {
                                goto end_IL_0546;
                            }
                            list4.Add(cAMShapeTool6);
                            list2.Remove(cAMShapeTool6);
                            num6 = -1;
                        }
                        continue;
                    end_IL_0546:
                        break;
                    }
                }
            }
            List<CAMShapeTool> list5 = new();
            list2 = ienumerable_0.ToList();
            while (true)
            {
                list2 = (from camshapeTool_0 in list2
                         orderby camshapeTool_0.BoundingBox.Bottom.Round() descending, camshapeTool_0.BoundingBox.Right.Round() descending
                         select camshapeTool_0).ToList();
                if (list5.Count == 0)
                {
                    list5.Add(list2[0]);
                    list2.RemoveAt(0);
                }
                while (true)
                {
                    if (list2.Count > 0)
                    {
                        int num7 = 0;
                        while (num7 < list2.Count)
                        {
                            CAMShapeTool cAMShapeTool7 = list2[0];
                            if (!(cAMShapeTool7.BoundingBox.Right > list5[list5.Count - 1].BoundingBox.Right))
                            {
                                list5.Add(cAMShapeTool7);
                                list2.Remove(cAMShapeTool7);
                                num7 = -1;
                                num7 = 0;
                                continue;
                            }
                            goto IL_064e;
                        }
                        if (list2.Count != 0)
                        {
                            goto IL_064e;
                        }
                    }
                    return list5;
                IL_064e:
                    list2 = (from camshapeTool_0 in list2
                             orderby camshapeTool_0.BoundingBox.Bottom.Round() descending, camshapeTool_0.BoundingBox.Left.Round()
                             select camshapeTool_0).ToList();
                    list5.Add(list2[0]);
                    list2.RemoveAt(0);
                    for (int num8 = 0; num8 < list2.Count; num8 = 0)
                    {
                        CAMShapeTool cAMShapeTool8 = list2[0];
                        if (cAMShapeTool8.BoundingBox.X < list5[list5.Count - 1].BoundingBox.X)
                        {
                            goto end_IL_0711;
                        }
                        list5.Add(cAMShapeTool8);
                        list2.Remove(cAMShapeTool8);
                        num8 = -1;
                    }
                    continue;
                end_IL_0711:
                    break;
                }
            }
        }

        private static List<CAMShapeTool> smethod_13(CommonEnums.AxisDirection axisDirection_0, CommonEnums.AxisDirection axisDirection_1, IEnumerable<CAMShapeTool> ienumerable_0)
        {
            List<CAMShapeTool> list2;
            if (axisDirection_0 == CommonEnums.AxisDirection.Positive)
            {
                if (axisDirection_1 == CommonEnums.AxisDirection.Positive)
                {
                    List<CAMShapeTool> list = new();
                    list2 = ienumerable_0.ToList();
                    bool flag = false;
                    while (true)
                    {
                        list2 = (from camshapeTool_0 in list2
                                 orderby camshapeTool_0.BoundingBox.Top.Round(), camshapeTool_0.BoundingBox.Left.Round()
                                 select camshapeTool_0).ToList();
                        if (list.Count == 0 || flag)
                        {
                            flag = false;
                            list.Add(list2[0]);
                            list2.RemoveAt(0);
                        }
                        while (true)
                        {
                            if (list2.Count > 0)
                            {
                                int num = 0;
                                while (num < list2.Count)
                                {
                                    CAMShapeTool cAMShapeTool = list2[0];
                                    if (!(cAMShapeTool.BoundingBox.X < list[list.Count - 1].BoundingBox.X))
                                    {
                                        list.Add(cAMShapeTool);
                                        list2.Remove(cAMShapeTool);
                                        num = -1;
                                        num = 0;
                                        continue;
                                    }
                                    goto IL_00e5;
                                }
                                if (list2.Count != 0)
                                {
                                    goto IL_00e5;
                                }
                            }
                            return list;
                        IL_00e5:
                            list2 = (from camshapeTool_0 in list2
                                     orderby camshapeTool_0.BoundingBox.Top.Round(), camshapeTool_0.BoundingBox.Right.Round() descending
                                     select camshapeTool_0).ToList();
                            list.Add(list2[0]);
                            list2.RemoveAt(0);
                            for (int num2 = 0; num2 < list2.Count; num2 = 0)
                            {
                                CAMShapeTool cAMShapeTool2 = list2[0];
                                if (!(cAMShapeTool2.BoundingBox.Right <= list[list.Count - 1].BoundingBox.Right))
                                {
                                    goto end_IL_01a1;
                                }
                                list.Add(cAMShapeTool2);
                                list2.Remove(cAMShapeTool2);
                                num2 = -1;
                            }
                            continue;
                        end_IL_01a1:
                            break;
                        }
                        flag = true;
                    }
                }
                List<CAMShapeTool> list3 = new();
                list2 = ienumerable_0.ToList();
                while (true)
                {
                    list2 = (from camshapeTool_0 in list2
                             orderby camshapeTool_0.BoundingBox.Bottom.Round() descending, camshapeTool_0.BoundingBox.Left.Round()
                             select camshapeTool_0).ToList();
                    if (list3.Count == 0)
                    {
                        list3.Add(list2[0]);
                        list2.RemoveAt(0);
                    }
                    while (true)
                    {
                        if (list2.Count > 0)
                        {
                            int num3 = 0;
                            while (num3 < list2.Count)
                            {
                                CAMShapeTool cAMShapeTool3 = list2[0];
                                if (!(cAMShapeTool3.BoundingBox.X < list3[list3.Count - 1].BoundingBox.X))
                                {
                                    list3.Add(cAMShapeTool3);
                                    list2.Remove(cAMShapeTool3);
                                    num3 = -1;
                                    num3 = 0;
                                    continue;
                                }
                                goto IL_02af;
                            }
                            if (list2.Count != 0)
                            {
                                goto IL_02af;
                            }
                        }
                        return list3;
                    IL_02af:
                        list2 = (from camshapeTool_0 in list2
                                 orderby camshapeTool_0.BoundingBox.Bottom.Round() descending, camshapeTool_0.BoundingBox.Right.Round() descending
                                 select camshapeTool_0).ToList();
                        list3.Add(list2[0]);
                        list2.RemoveAt(0);
                        for (int num4 = 0; num4 < list2.Count; num4 = 0)
                        {
                            CAMShapeTool cAMShapeTool4 = list2[0];
                            if (cAMShapeTool4.BoundingBox.Right > list3[list3.Count - 1].BoundingBox.Right)
                            {
                                goto end_IL_0372;
                            }
                            list3.Add(cAMShapeTool4);
                            list2.Remove(cAMShapeTool4);
                            num4 = -1;
                        }
                        continue;
                    end_IL_0372:
                        break;
                    }
                }
            }
            if (axisDirection_1 == CommonEnums.AxisDirection.Positive)
            {
                List<CAMShapeTool> list4 = new();
                list2 = ienumerable_0.ToList();
                while (true)
                {
                    list2 = (from camshapeTool_0 in list2
                             orderby camshapeTool_0.BoundingBox.Top.Round(), camshapeTool_0.BoundingBox.Right.Round() descending
                             select camshapeTool_0).ToList();
                    list4.Add(list2[0]);
                    list2.RemoveAt(0);
                    while (true)
                    {
                        if (list2.Count > 0)
                        {
                            int num5 = 0;
                            while (num5 < list2.Count)
                            {
                                CAMShapeTool cAMShapeTool5 = list2[0];
                                if (!(cAMShapeTool5.BoundingBox.Right > list4[list4.Count - 1].BoundingBox.Right))
                                {
                                    list4.Add(cAMShapeTool5);
                                    list2.Remove(cAMShapeTool5);
                                    num5 = -1;
                                    num5 = 0;
                                    continue;
                                }
                                goto IL_0474;
                            }
                            if (list2.Count != 0)
                            {
                                goto IL_0474;
                            }
                        }
                        return list4;
                    IL_0474:
                        list2 = (from camshapeTool_0 in list2
                                 orderby camshapeTool_0.BoundingBox.Top.Round(), camshapeTool_0.BoundingBox.Left.Round()
                                 select camshapeTool_0).ToList();
                        list4.Add(list2[0]);
                        list2.RemoveAt(0);
                        for (int num6 = 0; num6 < list2.Count; num6 = 0)
                        {
                            CAMShapeTool cAMShapeTool6 = list2[0];
                            if (cAMShapeTool6.BoundingBox.X < list4[list4.Count - 1].BoundingBox.X)
                            {
                                goto end_IL_0537;
                            }
                            list4.Add(cAMShapeTool6);
                            list2.Remove(cAMShapeTool6);
                            num6 = -1;
                        }
                        continue;
                    end_IL_0537:
                        break;
                    }
                }
            }
            List<CAMShapeTool> list5 = new();
            list2 = ienumerable_0.ToList();
            while (true)
            {
                list2 = (from camshapeTool_0 in list2
                         orderby camshapeTool_0.BoundingBox.Bottom.Round() descending, camshapeTool_0.BoundingBox.Right.Round() descending
                         select camshapeTool_0).ToList();
                if (list5.Count == 0)
                {
                    list5.Add(list2[0]);
                    list2.RemoveAt(0);
                }
                while (true)
                {
                    if (list2.Count > 0)
                    {
                        int num7 = 0;
                        while (num7 < list2.Count)
                        {
                            CAMShapeTool cAMShapeTool7 = list2[0];
                            if (!(cAMShapeTool7.BoundingBox.Right > list5[list5.Count - 1].BoundingBox.Right))
                            {
                                list5.Add(cAMShapeTool7);
                                list2.Remove(cAMShapeTool7);
                                num7 = -1;
                                num7 = 0;
                                continue;
                            }
                            goto IL_063f;
                        }
                        if (list2.Count != 0)
                        {
                            goto IL_063f;
                        }
                    }
                    return list5;
                IL_063f:
                    list2 = (from camshapeTool_0 in list2
                             orderby camshapeTool_0.BoundingBox.Bottom.Round() descending, camshapeTool_0.BoundingBox.Left.Round()
                             select camshapeTool_0).ToList();
                    list5.Add(list2[0]);
                    list2.RemoveAt(0);
                    for (int num8 = 0; num8 < list2.Count; num8 = 0)
                    {
                        CAMShapeTool cAMShapeTool8 = list2[0];
                        if (cAMShapeTool8.BoundingBox.X < list5[list5.Count - 1].BoundingBox.X)
                        {
                            goto end_IL_0702;
                        }
                        list5.Add(cAMShapeTool8);
                        list2.Remove(cAMShapeTool8);
                        num8 = -1;
                    }
                    continue;
                end_IL_0702:
                    break;
                }
            }
        }

        private static List<CAMShapeTool> smethod_15(CommonEnums.AxisDirection axisDirection_0, CommonEnums.AxisDirection axisDirection_1, IEnumerable<CAMShapeTool> ienumerable_0)
        {
            List<CAMShapeTool> source = ienumerable_0.ToList();
            if (axisDirection_0 != CommonEnums.AxisDirection.Positive)
            {
                source = (axisDirection_1 != CommonEnums.AxisDirection.Positive) ? (from camshapeTool_0 in source
                                                                                    orderby camshapeTool_0.BoundingBox.Bottom.Round() descending, camshapeTool_0.BoundingBox.Right.Round() descending
                                                                                    select camshapeTool_0).ToList() : (from camshapeTool_0 in source
                                                                                                                       orderby camshapeTool_0.BoundingBox.Top.Round(), camshapeTool_0.BoundingBox.Right.Round() descending
                                                                                                                       select camshapeTool_0).ToList();
            }
            else
            {
                source = (axisDirection_1 != CommonEnums.AxisDirection.Positive) ? (from camshapeTool_0 in source
                                                                                    orderby camshapeTool_0.BoundingBox.Bottom.Round() descending, camshapeTool_0.BoundingBox.Left.Round()
                                                                                    select camshapeTool_0).ToList() : (from camshapeTool_0 in source
                                                                                                                       orderby camshapeTool_0.BoundingBox.Top.Round(), camshapeTool_0.BoundingBox.Left.Round()
                                                                                                                       select camshapeTool_0).ToList();
            }
            if (source.Count <= 2)
            {
                return source;
            }
            List<CAMShapeTool> list = new();
            CAMShapeTool cAMShapeTool = null;
            double num = 0.0;
            int num2 = 0;
            CAMShapeTool cAMShapeTool2 = source[0];
            list.Add(cAMShapeTool2);
            source.RemoveAt(0);
            while (source.Count > 0)
            {
                for (; num2 < source.Count; num2++)
                {
                    CAMShapeTool cAMShapeTool3 = source[num2];
                    double num3 = PointHelper.Distance(cAMShapeTool2.CenterOfGravityPoint, cAMShapeTool3.CenterOfGravityPoint);
                    if (num == 0.0 || num > num3)
                    {
                        num = num3;
                        cAMShapeTool = cAMShapeTool3;
                    }
                }
                source.Remove(cAMShapeTool);
                list.Add(cAMShapeTool);
                cAMShapeTool2 = cAMShapeTool;
                num = 0.0;
                num2 = 0;
                if (source.Count == 0)
                {
                    break;
                }
            }
            return list;
        }

        private static List<CloseShapeTool> smethod_16(CommonEnums.CuttingStrategy cuttingStrategy_0, CommonEnums.AxisDirection axisDirection_0, CommonEnums.AxisDirection axisDirection_1, IEnumerable<CloseShapeTool> ienumerable_0)
        {
            return cuttingStrategy_0 switch
            {
                CommonEnums.CuttingStrategy.Strategy1 => smethod_18(axisDirection_0, axisDirection_1, ienumerable_0),
                CommonEnums.CuttingStrategy.Strategy2 => SetCloseShapesAsStrategy2(axisDirection_0, axisDirection_1, ienumerable_0),
                CommonEnums.CuttingStrategy.Strategy3 => smethod_22(axisDirection_0, axisDirection_1, ienumerable_0),
                CommonEnums.CuttingStrategy.Strategy4 => SetCloseShapesAsStrategy4(axisDirection_0, axisDirection_1, ienumerable_0),
                CommonEnums.CuttingStrategy.Strategy5 => smethod_26(axisDirection_0, axisDirection_1, ienumerable_0),
                _ => smethod_18(axisDirection_0, axisDirection_1, ienumerable_0),
            };
        }

        private static List<CloseShapeTool> smethod_17(IEnumerable<CloseShapeTool> ienumerable_0, Configuration configuration_0)
        {
            if (ienumerable_0.Count() == 0)
            {
                return ienumerable_0.ToList();
            }
            if (configuration_0.XAxisDirection == CommonEnums.AxisDirection.Positive)
            {
                if (configuration_0.YAxisDirection == CommonEnums.AxisDirection.Positive)
                {
                    return (from closeShapeTool_0 in ienumerable_0
                            orderby closeShapeTool_0.BoundingBox.Left.Round(), closeShapeTool_0.BoundingBox.Top.Round(), closeShapeTool_0.BoundingBox.Right.Round(), closeShapeTool_0.BoundingBox.Bottom.Round()
                            select closeShapeTool_0).ToList();
                }
                return (from closeShapeTool_0 in ienumerable_0
                        orderby closeShapeTool_0.BoundingBox.Left.Round(), closeShapeTool_0.BoundingBox.Bottom.Round() descending, closeShapeTool_0.BoundingBox.Right.Round(), closeShapeTool_0.BoundingBox.Top.Round()
                        select closeShapeTool_0).ToList();
            }
            if (configuration_0.YAxisDirection == CommonEnums.AxisDirection.Positive)
            {
                return (from closeShapeTool_0 in ienumerable_0
                        orderby closeShapeTool_0.BoundingBox.Right.Round() descending, closeShapeTool_0.BoundingBox.Top.Round()
                        select closeShapeTool_0).ToList();
            }
            return (from closeShapeTool_0 in ienumerable_0
                    orderby closeShapeTool_0.BoundingBox.Bottom.Round() descending
                    orderby closeShapeTool_0.BoundingBox.Right.Round() descending
                    select closeShapeTool_0).ToList();
        }

        private static List<CloseShapeTool> smethod_18(CommonEnums.AxisDirection axisDirection_0, CommonEnums.AxisDirection axisDirection_1, IEnumerable<CloseShapeTool> ienumerable_0)
        {
            if (ienumerable_0.Count() == 0)
            {
                return ienumerable_0.ToList();
            }
            if (axisDirection_0 == CommonEnums.AxisDirection.Positive)
            {
                if (axisDirection_1 == CommonEnums.AxisDirection.Positive)
                {
                    return (from closeShapeTool_0 in ienumerable_0
                            orderby closeShapeTool_0.BoundingBox.Left.Round(), closeShapeTool_0.BoundingBox.Top.Round(), closeShapeTool_0.BoundingBox.Right.Round(), closeShapeTool_0.BoundingBox.Bottom.Round()
                            select closeShapeTool_0).ToList();
                }
                return (from closeShapeTool_0 in ienumerable_0
                        orderby closeShapeTool_0.BoundingBox.Left.Round(), closeShapeTool_0.BoundingBox.Bottom.Round() descending, closeShapeTool_0.BoundingBox.Right.Round(), closeShapeTool_0.BoundingBox.Top.Round()
                        select closeShapeTool_0).ToList();
            }
            if (axisDirection_1 == CommonEnums.AxisDirection.Positive)
            {
                return (from closeShapeTool_0 in ienumerable_0
                        orderby closeShapeTool_0.BoundingBox.Right.Round() descending, closeShapeTool_0.BoundingBox.Top.Round()
                        select closeShapeTool_0).ToList();
            }
            return (from closeShapeTool_0 in ienumerable_0
                    orderby closeShapeTool_0.BoundingBox.Bottom.Round() descending
                    orderby closeShapeTool_0.BoundingBox.Right.Round() descending
                    select closeShapeTool_0).ToList();
        }

        private static List<CloseShapeTool> smethod_20(IEnumerable<CloseShapeTool> ienumerable_0, Configuration configuration_0)
        {
            if (ienumerable_0.Count() == 0)
            {
                return ienumerable_0.ToList();
            }
            List<CloseShapeTool> list2;
            if (configuration_0.XAxisDirection == CommonEnums.AxisDirection.Positive)
            {
                if (configuration_0.YAxisDirection == CommonEnums.AxisDirection.Positive)
                {
                    List<CloseShapeTool> list = new();
                    list2 = ienumerable_0.ToList();
                    while (true)
                    {
                        list2 = (from closeShapeTool_0 in list2
                                 orderby closeShapeTool_0.BoundingBox.Left.Round(), closeShapeTool_0.BoundingBox.Top.Round()
                                 select closeShapeTool_0).ToList();
                        if (list.Count == 0)
                        {
                            list.Add(list2[0]);
                            list2.RemoveAt(0);
                        }
                        while (true)
                        {
                            if (list2.Count > 0)
                            {
                                int num = 0;
                                while (num < list2.Count)
                                {
                                    CloseShapeTool closeShapeTool = list2[0];
                                    if (!(closeShapeTool.BoundingBox.Y < list[list.Count - 1].BoundingBox.Y))
                                    {
                                        list.Add(closeShapeTool);
                                        list2.Remove(closeShapeTool);
                                        num = -1;
                                        num = 0;
                                        continue;
                                    }
                                    goto IL_00f3;
                                }
                                if (list2.Count != 0)
                                {
                                    goto IL_00f3;
                                }
                            }
                            return list;
                        IL_00f3:
                            list2 = (from closeShapeTool_0 in list2
                                     orderby closeShapeTool_0.BoundingBox.Left.Round(), closeShapeTool_0.BoundingBox.Bottom.Round() descending
                                     select closeShapeTool_0).ToList();
                            list.Add(list2[0]);
                            list2.RemoveAt(0);
                            for (int num2 = 0; num2 < list2.Count; num2 = 0)
                            {
                                CloseShapeTool closeShapeTool2 = list2[0];
                                if (closeShapeTool2.BoundingBox.Bottom > list[list.Count - 1].BoundingBox.Bottom)
                                {
                                    goto end_IL_01b2;
                                }
                                list.Add(closeShapeTool2);
                                list2.Remove(closeShapeTool2);
                                num2 = -1;
                            }
                            continue;
                        end_IL_01b2:
                            break;
                        }
                    }
                }
                List<CloseShapeTool> list3 = new();
                list2 = ienumerable_0.ToList();
                while (true)
                {
                    list2 = (from closeShapeTool_0 in list2
                             orderby closeShapeTool_0.BoundingBox.Left.Round(), closeShapeTool_0.BoundingBox.Bottom.Round() descending
                             select closeShapeTool_0).ToList();
                    if (list3.Count == 0)
                    {
                        list3.Add(list2[0]);
                        list2.RemoveAt(0);
                    }
                    while (true)
                    {
                        if (list2.Count > 0)
                        {
                            int num3 = 0;
                            while (num3 < list2.Count)
                            {
                                CloseShapeTool closeShapeTool3 = list2[0];
                                if (!(closeShapeTool3.BoundingBox.Y > list3[list3.Count - 1].BoundingBox.Y))
                                {
                                    list3.Add(closeShapeTool3);
                                    list2.Remove(closeShapeTool3);
                                    num3 = -1;
                                    num3 = 0;
                                    continue;
                                }
                                goto IL_02b9;
                            }
                            if (list2.Count != 0)
                            {
                                goto IL_02b9;
                            }
                        }
                        return list3;
                    IL_02b9:
                        list2 = (from closeShapeTool_0 in list2
                                 orderby closeShapeTool_0.BoundingBox.Left.Round(), closeShapeTool_0.BoundingBox.Top.Round()
                                 select closeShapeTool_0).ToList();
                        list3.Add(list2[0]);
                        list2.RemoveAt(0);
                        for (int num4 = 0; num4 < list2.Count; num4 = 0)
                        {
                            CloseShapeTool closeShapeTool4 = list2[0];
                            if (closeShapeTool4.BoundingBox.Bottom < list3[list3.Count - 1].BoundingBox.Bottom)
                            {
                                goto end_IL_037c;
                            }
                            list3.Add(closeShapeTool4);
                            list2.Remove(closeShapeTool4);
                            num4 = -1;
                        }
                        continue;
                    end_IL_037c:
                        break;
                    }
                }
            }
            if (configuration_0.YAxisDirection == CommonEnums.AxisDirection.Positive)
            {
                List<CloseShapeTool> list4 = new();
                list2 = ienumerable_0.ToList();
                while (true)
                {
                    list2 = (from closeShapeTool_0 in list2
                             orderby closeShapeTool_0.BoundingBox.Right.Round() descending, closeShapeTool_0.BoundingBox.Top.Round()
                             select closeShapeTool_0).ToList();
                    list4.Add(list2[0]);
                    list2.RemoveAt(0);
                    while (true)
                    {
                        if (list2.Count > 0)
                        {
                            int num5 = 0;
                            while (num5 < list2.Count)
                            {
                                CloseShapeTool closeShapeTool5 = list2[0];
                                if (!(closeShapeTool5.BoundingBox.Y < list4[list4.Count - 1].BoundingBox.Y))
                                {
                                    list4.Add(closeShapeTool5);
                                    list2.Remove(closeShapeTool5);
                                    num5 = -1;
                                    num5 = 0;
                                    continue;
                                }
                                goto IL_0483;
                            }
                            if (list2.Count != 0)
                            {
                                goto IL_0483;
                            }
                        }
                        return list4;
                    IL_0483:
                        list2 = (from closeShapeTool_0 in list2
                                 orderby closeShapeTool_0.BoundingBox.Right.Round() descending, closeShapeTool_0.BoundingBox.Bottom.Round() descending
                                 select closeShapeTool_0).ToList();
                        list4.Add(list2[0]);
                        list2.RemoveAt(0);
                        for (int num6 = 0; num6 < list2.Count; num6 = 0)
                        {
                            CloseShapeTool closeShapeTool6 = list2[0];
                            if (closeShapeTool6.BoundingBox.Bottom > list4[list4.Count - 1].BoundingBox.Bottom)
                            {
                                goto end_IL_0546;
                            }
                            list4.Add(closeShapeTool6);
                            list2.Remove(closeShapeTool6);
                            num6 = -1;
                        }
                        continue;
                    end_IL_0546:
                        break;
                    }
                }
            }
            List<CloseShapeTool> list5 = new();
            list2 = ienumerable_0.ToList();
            while (true)
            {
                list2 = (from closeShapeTool_0 in list2
                         orderby closeShapeTool_0.BoundingBox.Right.Round() descending, closeShapeTool_0.BoundingBox.Bottom.Round() descending
                         select closeShapeTool_0).ToList();
                if (list5.Count == 0)
                {
                    list5.Add(list2[0]);
                    list2.RemoveAt(0);
                }
                while (true)
                {
                    if (list2.Count > 0)
                    {
                        int num7 = 0;
                        while (num7 < list2.Count)
                        {
                            CloseShapeTool closeShapeTool7 = list2[0];
                            if (!(closeShapeTool7.BoundingBox.Y > list5[list5.Count - 1].BoundingBox.Y))
                            {
                                list5.Add(closeShapeTool7);
                                list2.Remove(closeShapeTool7);
                                num7 = -1;
                                num7 = 0;
                                continue;
                            }
                            goto IL_064e;
                        }
                        if (list2.Count != 0)
                        {
                            goto IL_064e;
                        }
                    }
                    return list5;
                IL_064e:
                    list2 = (from closeShapeTool_0 in list2
                             orderby closeShapeTool_0.BoundingBox.Right.Round() descending, closeShapeTool_0.BoundingBox.Top.Round()
                             select closeShapeTool_0).ToList();
                    list5.Add(list2[0]);
                    list2.RemoveAt(0);
                    for (int num8 = 0; num8 < list2.Count; num8 = 0)
                    {
                        CloseShapeTool closeShapeTool8 = list2[0];
                        if (closeShapeTool8.BoundingBox.Bottom < list5[list5.Count - 1].BoundingBox.Bottom)
                        {
                            goto end_IL_0711;
                        }
                        list5.Add(closeShapeTool8);
                        list2.Remove(closeShapeTool8);
                        num8 = -1;
                    }
                    continue;
                end_IL_0711:
                    break;
                }
            }
        }

        public static List<CloseShapeTool> SetCloseShapesAsStrategy2(CommonEnums.AxisDirection axisDirection_0, CommonEnums.AxisDirection axisDirection_1, IEnumerable<CloseShapeTool> ienumerable_0)
        {
            if (ienumerable_0.Count() == 0)
            {
                return ienumerable_0.ToList();
            }
            List<CloseShapeTool> list2;
            if (axisDirection_0 == CommonEnums.AxisDirection.Positive)
            {
                if (axisDirection_1 == CommonEnums.AxisDirection.Positive)
                {
                    List<CloseShapeTool> list = new();
                    list2 = ienumerable_0.ToList();
                    while (true)
                    {
                        list2 = (from closeShapeTool_0 in list2
                                 orderby closeShapeTool_0.BoundingBox.Left.Round(), closeShapeTool_0.BoundingBox.Top.Round()
                                 select closeShapeTool_0).ToList();
                        if (list.Count == 0)
                        {
                            list.Add(list2[0]);
                            list2.RemoveAt(0);
                        }
                        while (true)
                        {
                            if (list2.Count > 0)
                            {
                                int num = 0;
                                while (num < list2.Count)
                                {
                                    CloseShapeTool closeShapeTool = list2[0];
                                    if (!(closeShapeTool.BoundingBox.Y < list[list.Count - 1].BoundingBox.Y))
                                    {
                                        list.Add(closeShapeTool);
                                        list2.Remove(closeShapeTool);
                                        num = -1;
                                        num = 0;
                                        continue;
                                    }
                                    goto IL_00e9;
                                }
                                if (list2.Count != 0)
                                {
                                    goto IL_00e9;
                                }
                            }
                            return list;
                        IL_00e9:
                            list2 = (from closeShapeTool_0 in list2
                                     orderby closeShapeTool_0.BoundingBox.Left.Round(), closeShapeTool_0.BoundingBox.Bottom.Round() descending
                                     select closeShapeTool_0).ToList();
                            list.Add(list2[0]);
                            list2.RemoveAt(0);
                            for (int num2 = 0; num2 < list2.Count; num2 = 0)
                            {
                                CloseShapeTool closeShapeTool2 = list2[0];
                                if (closeShapeTool2.BoundingBox.Bottom > list[list.Count - 1].BoundingBox.Bottom)
                                {
                                    goto end_IL_01a8;
                                }
                                list.Add(closeShapeTool2);
                                list2.Remove(closeShapeTool2);
                                num2 = -1;
                            }
                            continue;
                        end_IL_01a8:
                            break;
                        }
                    }
                }
                List<CloseShapeTool> list3 = new();
                list2 = ienumerable_0.ToList();
                while (true)
                {
                    list2 = (from closeShapeTool_0 in list2
                             orderby closeShapeTool_0.BoundingBox.Left.Round(), closeShapeTool_0.BoundingBox.Bottom.Round() descending
                             select closeShapeTool_0).ToList();
                    if (list3.Count == 0)
                    {
                        list3.Add(list2[0]);
                        list2.RemoveAt(0);
                    }
                    while (true)
                    {
                        if (list2.Count > 0)
                        {
                            int num3 = 0;
                            while (num3 < list2.Count)
                            {
                                CloseShapeTool closeShapeTool3 = list2[0];
                                if (!(closeShapeTool3.BoundingBox.Y > list3[list3.Count - 1].BoundingBox.Y))
                                {
                                    list3.Add(closeShapeTool3);
                                    list2.Remove(closeShapeTool3);
                                    num3 = -1;
                                    num3 = 0;
                                    continue;
                                }
                                goto IL_02af;
                            }
                            if (list2.Count != 0)
                            {
                                goto IL_02af;
                            }
                        }
                        return list3;
                    IL_02af:
                        list2 = (from closeShapeTool_0 in list2
                                 orderby closeShapeTool_0.BoundingBox.Left.Round(), closeShapeTool_0.BoundingBox.Top.Round()
                                 select closeShapeTool_0).ToList();
                        list3.Add(list2[0]);
                        list2.RemoveAt(0);
                        for (int num4 = 0; num4 < list2.Count; num4 = 0)
                        {
                            CloseShapeTool closeShapeTool4 = list2[0];
                            if (closeShapeTool4.BoundingBox.Bottom < list3[list3.Count - 1].BoundingBox.Bottom)
                            {
                                goto end_IL_0372;
                            }
                            list3.Add(closeShapeTool4);
                            list2.Remove(closeShapeTool4);
                            num4 = -1;
                        }
                        continue;
                    end_IL_0372:
                        break;
                    }
                }
            }
            if (axisDirection_1 == CommonEnums.AxisDirection.Positive)
            {
                List<CloseShapeTool> list4 = new();
                list2 = ienumerable_0.ToList();
                while (true)
                {
                    list2 = (from closeShapeTool_0 in list2
                             orderby closeShapeTool_0.BoundingBox.Right.Round() descending, closeShapeTool_0.BoundingBox.Top.Round()
                             select closeShapeTool_0).ToList();
                    list4.Add(list2[0]);
                    list2.RemoveAt(0);
                    while (true)
                    {
                        if (list2.Count > 0)
                        {
                            int num5 = 0;
                            while (num5 < list2.Count)
                            {
                                CloseShapeTool closeShapeTool5 = list2[0];
                                if (!(closeShapeTool5.BoundingBox.Y < list4[list4.Count - 1].BoundingBox.Y))
                                {
                                    list4.Add(closeShapeTool5);
                                    list2.Remove(closeShapeTool5);
                                    num5 = -1;
                                    num5 = 0;
                                    continue;
                                }
                                goto IL_0474;
                            }
                            if (list2.Count != 0)
                            {
                                goto IL_0474;
                            }
                        }
                        return list4;
                    IL_0474:
                        list2 = (from closeShapeTool_0 in list2
                                 orderby closeShapeTool_0.BoundingBox.Right.Round() descending, closeShapeTool_0.BoundingBox.Bottom.Round() descending
                                 select closeShapeTool_0).ToList();
                        list4.Add(list2[0]);
                        list2.RemoveAt(0);
                        for (int num6 = 0; num6 < list2.Count; num6 = 0)
                        {
                            CloseShapeTool closeShapeTool6 = list2[0];
                            if (closeShapeTool6.BoundingBox.Bottom > list4[list4.Count - 1].BoundingBox.Bottom)
                            {
                                goto end_IL_0537;
                            }
                            list4.Add(closeShapeTool6);
                            list2.Remove(closeShapeTool6);
                            num6 = -1;
                        }
                        continue;
                    end_IL_0537:
                        break;
                    }
                }
            }
            List<CloseShapeTool> list5 = new();
            list2 = ienumerable_0.ToList();
            while (true)
            {
                list2 = (from closeShapeTool_0 in list2
                         orderby closeShapeTool_0.BoundingBox.Right.Round() descending, closeShapeTool_0.BoundingBox.Bottom.Round() descending
                         select closeShapeTool_0).ToList();
                if (list5.Count == 0)
                {
                    list5.Add(list2[0]);
                    list2.RemoveAt(0);
                }
                while (true)
                {
                    if (list2.Count > 0)
                    {
                        int num7 = 0;
                        while (num7 < list2.Count)
                        {
                            CloseShapeTool closeShapeTool7 = list2[0];
                            if (!(closeShapeTool7.BoundingBox.Y > list5[list5.Count - 1].BoundingBox.Y))
                            {
                                list5.Add(closeShapeTool7);
                                list2.Remove(closeShapeTool7);
                                num7 = -1;
                                num7 = 0;
                                continue;
                            }
                            goto IL_063f;
                        }
                        if (list2.Count != 0)
                        {
                            goto IL_063f;
                        }
                    }
                    return list5;
                IL_063f:
                    list2 = (from closeShapeTool_0 in list2
                             orderby closeShapeTool_0.BoundingBox.Right.Round() descending, closeShapeTool_0.BoundingBox.Top.Round()
                             select closeShapeTool_0).ToList();
                    list5.Add(list2[0]);
                    list2.RemoveAt(0);
                    for (int num8 = 0; num8 < list2.Count; num8 = 0)
                    {
                        CloseShapeTool closeShapeTool8 = list2[0];
                        if (closeShapeTool8.BoundingBox.Bottom < list5[list5.Count - 1].BoundingBox.Bottom)
                        {
                            goto end_IL_0702;
                        }
                        list5.Add(closeShapeTool8);
                        list2.Remove(closeShapeTool8);
                        num8 = -1;
                    }
                    continue;
                end_IL_0702:
                    break;
                }
            }
        }

        private static List<CloseShapeTool> smethod_21(IEnumerable<CloseShapeTool> ienumerable_0, Configuration configuration_0)
        {
            if (ienumerable_0.Count() == 0)
            {
                return ienumerable_0.ToList();
            }
            if (configuration_0.XAxisDirection == CommonEnums.AxisDirection.Positive)
            {
                if (configuration_0.YAxisDirection == CommonEnums.AxisDirection.Positive)
                {
                    return (from closeShapeTool_0 in ienumerable_0
                            orderby closeShapeTool_0.BoundingBox.Top.Round(), closeShapeTool_0.BoundingBox.Left.Round(), closeShapeTool_0.BoundingBox.Right.Round(), closeShapeTool_0.BoundingBox.Bottom.Round()
                            select closeShapeTool_0).ToList();
                }
                return (from closeShapeTool_0 in ienumerable_0
                        orderby closeShapeTool_0.BoundingBox.Bottom.Round() descending, closeShapeTool_0.BoundingBox.Left.Round(), closeShapeTool_0.BoundingBox.Right.Round(), closeShapeTool_0.BoundingBox.Top.Round()
                        select closeShapeTool_0).ToList();
            }
            if (configuration_0.YAxisDirection == CommonEnums.AxisDirection.Positive)
            {
                return (from closeShapeTool_0 in ienumerable_0
                        orderby closeShapeTool_0.BoundingBox.Top.Round(), closeShapeTool_0.BoundingBox.Right.Round() descending, closeShapeTool_0.BoundingBox.Left.Round(), closeShapeTool_0.BoundingBox.Bottom.Round()
                        select closeShapeTool_0).ToList();
            }
            return (from closeShapeTool_0 in ienumerable_0
                    orderby closeShapeTool_0.BoundingBox.Bottom.Round() descending, closeShapeTool_0.BoundingBox.Right.Round() descending, closeShapeTool_0.BoundingBox.Left.Round(), closeShapeTool_0.BoundingBox.Top.Round()
                    select closeShapeTool_0).ToList();
        }

        private static List<CloseShapeTool> smethod_22(CommonEnums.AxisDirection axisDirection_0, CommonEnums.AxisDirection axisDirection_1, IEnumerable<CloseShapeTool> ienumerable_0)
        {
            if (ienumerable_0.Count() == 0)
            {
                return ienumerable_0.ToList();
            }
            if (axisDirection_0 == CommonEnums.AxisDirection.Positive)
            {
                if (axisDirection_1 == CommonEnums.AxisDirection.Positive)
                {
                    return (from closeShapeTool_0 in ienumerable_0
                            orderby closeShapeTool_0.BoundingBox.Top.Round(), closeShapeTool_0.BoundingBox.Left.Round(), closeShapeTool_0.BoundingBox.Right.Round(), closeShapeTool_0.BoundingBox.Bottom.Round()
                            select closeShapeTool_0).ToList();
                }
                return (from closeShapeTool_0 in ienumerable_0
                        orderby closeShapeTool_0.BoundingBox.Bottom.Round() descending, closeShapeTool_0.BoundingBox.Left.Round(), closeShapeTool_0.BoundingBox.Right.Round(), closeShapeTool_0.BoundingBox.Top.Round()
                        select closeShapeTool_0).ToList();
            }
            if (axisDirection_1 == CommonEnums.AxisDirection.Positive)
            {
                return (from closeShapeTool_0 in ienumerable_0
                        orderby closeShapeTool_0.BoundingBox.Top.Round(), closeShapeTool_0.BoundingBox.Right.Round() descending, closeShapeTool_0.BoundingBox.Left.Round(), closeShapeTool_0.BoundingBox.Bottom.Round()
                        select closeShapeTool_0).ToList();
            }
            return (from closeShapeTool_0 in ienumerable_0
                    orderby closeShapeTool_0.BoundingBox.Bottom.Round() descending, closeShapeTool_0.BoundingBox.Right.Round() descending, closeShapeTool_0.BoundingBox.Left.Round(), closeShapeTool_0.BoundingBox.Top.Round()
                    select closeShapeTool_0).ToList();
        }

        private static List<CloseShapeTool> smethod_24(IEnumerable<CloseShapeTool> ienumerable_0, Configuration configuration_0)
        {
            if (ienumerable_0.Count() == 0)
            {
                return ienumerable_0.ToList();
            }
            List<CloseShapeTool> list2;
            if (configuration_0.XAxisDirection == CommonEnums.AxisDirection.Positive)
            {
                if (configuration_0.YAxisDirection == CommonEnums.AxisDirection.Positive)
                {
                    List<CloseShapeTool> list = new();
                    list2 = ienumerable_0.ToList();
                    while (true)
                    {
                        list2 = (from closeShapeTool_0 in list2
                                 orderby closeShapeTool_0.BoundingBox.Top.Round(), closeShapeTool_0.BoundingBox.Left.Round()
                                 select closeShapeTool_0).ToList();
                        if (list.Count == 0)
                        {
                            list.Add(list2[0]);
                            list2.RemoveAt(0);
                        }
                        while (true)
                        {
                            if (list2.Count > 0)
                            {
                                int num = 0;
                                while (num < list2.Count)
                                {
                                    CloseShapeTool closeShapeTool = list2[0];
                                    if (!(closeShapeTool.BoundingBox.X < list[list.Count - 1].BoundingBox.X))
                                    {
                                        list.Add(closeShapeTool);
                                        list2.Remove(closeShapeTool);
                                        num = -1;
                                        num = 0;
                                        continue;
                                    }
                                    goto IL_00f3;
                                }
                                if (list2.Count != 0)
                                {
                                    goto IL_00f3;
                                }
                            }
                            return list;
                        IL_00f3:
                            list2 = (from closeShapeTool_0 in list2
                                     orderby closeShapeTool_0.BoundingBox.Top.Round(), closeShapeTool_0.BoundingBox.Right.Round() descending
                                     select closeShapeTool_0).ToList();
                            list.Add(list2[0]);
                            list2.RemoveAt(0);
                            for (int num2 = 0; num2 < list2.Count; num2 = 0)
                            {
                                CloseShapeTool closeShapeTool2 = list2[0];
                                if (closeShapeTool2.BoundingBox.Right > list[list.Count - 1].BoundingBox.Right)
                                {
                                    goto end_IL_01b2;
                                }
                                list.Add(closeShapeTool2);
                                list2.Remove(closeShapeTool2);
                                num2 = -1;
                            }
                            continue;
                        end_IL_01b2:
                            break;
                        }
                    }
                }
                List<CloseShapeTool> list3 = new();
                list2 = ienumerable_0.ToList();
                while (true)
                {
                    list2 = (from closeShapeTool_0 in list2
                             orderby closeShapeTool_0.BoundingBox.Bottom.Round() descending, closeShapeTool_0.BoundingBox.Left.Round()
                             select closeShapeTool_0).ToList();
                    if (list3.Count == 0)
                    {
                        list3.Add(list2[0]);
                        list2.RemoveAt(0);
                    }
                    while (true)
                    {
                        if (list2.Count > 0)
                        {
                            int num3 = 0;
                            while (num3 < list2.Count)
                            {
                                CloseShapeTool closeShapeTool3 = list2[0];
                                if (!(closeShapeTool3.BoundingBox.X < list3[list3.Count - 1].BoundingBox.X))
                                {
                                    list3.Add(closeShapeTool3);
                                    list2.Remove(closeShapeTool3);
                                    num3 = -1;
                                    num3 = 0;
                                    continue;
                                }
                                goto IL_02b9;
                            }
                            if (list2.Count != 0)
                            {
                                goto IL_02b9;
                            }
                        }
                        return list3;
                    IL_02b9:
                        list2 = (from closeShapeTool_0 in list2
                                 orderby closeShapeTool_0.BoundingBox.Bottom.Round() descending, closeShapeTool_0.BoundingBox.Right.Round() descending
                                 select closeShapeTool_0).ToList();
                        list3.Add(list2[0]);
                        list2.RemoveAt(0);
                        for (int num4 = 0; num4 < list2.Count; num4 = 0)
                        {
                            CloseShapeTool closeShapeTool4 = list2[0];
                            if (closeShapeTool4.BoundingBox.Right > list3[list3.Count - 1].BoundingBox.Right)
                            {
                                goto end_IL_037c;
                            }
                            list3.Add(closeShapeTool4);
                            list2.Remove(closeShapeTool4);
                            num4 = -1;
                        }
                        continue;
                    end_IL_037c:
                        break;
                    }
                }
            }
            if (configuration_0.YAxisDirection == CommonEnums.AxisDirection.Positive)
            {
                List<CloseShapeTool> list4 = new();
                list2 = ienumerable_0.ToList();
                while (true)
                {
                    list2 = (from closeShapeTool_0 in list2
                             orderby closeShapeTool_0.BoundingBox.Top.Round(), closeShapeTool_0.BoundingBox.Right.Round() descending
                             select closeShapeTool_0).ToList();
                    list4.Add(list2[0]);
                    list2.RemoveAt(0);
                    while (true)
                    {
                        if (list2.Count > 0)
                        {
                            int num5 = 0;
                            while (num5 < list2.Count)
                            {
                                CloseShapeTool closeShapeTool5 = list2[0];
                                if (!(closeShapeTool5.BoundingBox.Right > list4[list4.Count - 1].BoundingBox.Right))
                                {
                                    list4.Add(closeShapeTool5);
                                    list2.Remove(closeShapeTool5);
                                    num5 = -1;
                                    num5 = 0;
                                    continue;
                                }
                                goto IL_0483;
                            }
                            if (list2.Count != 0)
                            {
                                goto IL_0483;
                            }
                        }
                        return list4;
                    IL_0483:
                        list2 = (from closeShapeTool_0 in list2
                                 orderby closeShapeTool_0.BoundingBox.Top.Round(), closeShapeTool_0.BoundingBox.Left.Round()
                                 select closeShapeTool_0).ToList();
                        list4.Add(list2[0]);
                        list2.RemoveAt(0);
                        for (int num6 = 0; num6 < list2.Count; num6 = 0)
                        {
                            CloseShapeTool closeShapeTool6 = list2[0];
                            if (closeShapeTool6.BoundingBox.X < list4[list4.Count - 1].BoundingBox.X)
                            {
                                goto end_IL_0546;
                            }
                            list4.Add(closeShapeTool6);
                            list2.Remove(closeShapeTool6);
                            num6 = -1;
                        }
                        continue;
                    end_IL_0546:
                        break;
                    }
                }
            }
            List<CloseShapeTool> list5 = new();
            list2 = ienumerable_0.ToList();
            while (true)
            {
                list2 = (from closeShapeTool_0 in list2
                         orderby closeShapeTool_0.BoundingBox.Bottom.Round() descending, closeShapeTool_0.BoundingBox.Right.Round() descending
                         select closeShapeTool_0).ToList();
                if (list5.Count == 0)
                {
                    list5.Add(list2[0]);
                    list2.RemoveAt(0);
                }
                while (true)
                {
                    if (list2.Count > 0)
                    {
                        int num7 = 0;
                        while (num7 < list2.Count)
                        {
                            CloseShapeTool closeShapeTool7 = list2[0];
                            if (!(closeShapeTool7.BoundingBox.Right > list5[list5.Count - 1].BoundingBox.Right))
                            {
                                list5.Add(closeShapeTool7);
                                list2.Remove(closeShapeTool7);
                                num7 = -1;
                                num7 = 0;
                                continue;
                            }
                            goto IL_064e;
                        }
                        if (list2.Count != 0)
                        {
                            goto IL_064e;
                        }
                    }
                    return list5;
                IL_064e:
                    list2 = (from closeShapeTool_0 in list2
                             orderby closeShapeTool_0.BoundingBox.Bottom.Round() descending, closeShapeTool_0.BoundingBox.Left.Round()
                             select closeShapeTool_0).ToList();
                    list5.Add(list2[0]);
                    list2.RemoveAt(0);
                    for (int num8 = 0; num8 < list2.Count; num8 = 0)
                    {
                        CloseShapeTool closeShapeTool8 = list2[0];
                        if (closeShapeTool8.BoundingBox.X < list5[list5.Count - 1].BoundingBox.X)
                        {
                            goto end_IL_0711;
                        }
                        list5.Add(closeShapeTool8);
                        list2.Remove(closeShapeTool8);
                        num8 = -1;
                    }
                    continue;
                end_IL_0711:
                    break;
                }
            }
        }

        public static List<CloseShapeTool> SetCloseShapesAsStrategy4(CommonEnums.AxisDirection axisDirection_0, CommonEnums.AxisDirection axisDirection_1, IEnumerable<CloseShapeTool> ienumerable_0)
        {
            if (ienumerable_0.Count() == 0)
            {
                return ienumerable_0.ToList();
            }
            List<CloseShapeTool> list2;
            if (axisDirection_0 == CommonEnums.AxisDirection.Positive)
            {
                if (axisDirection_1 == CommonEnums.AxisDirection.Positive)
                {
                    List<CloseShapeTool> list = new();
                    list2 = ienumerable_0.ToList();
                    while (true)
                    {
                        list2 = (from closeShapeTool_0 in list2
                                 orderby closeShapeTool_0.BoundingBox.Top.Round(), closeShapeTool_0.BoundingBox.Left.Round()
                                 select closeShapeTool_0).ToList();
                        if (list.Count == 0)
                        {
                            list.Add(list2[0]);
                            list2.RemoveAt(0);
                        }
                        while (true)
                        {
                            if (list2.Count > 0)
                            {
                                int num = 0;
                                while (num < list2.Count)
                                {
                                    CloseShapeTool closeShapeTool = list2[0];
                                    if (!(closeShapeTool.BoundingBox.X < list[list.Count - 1].BoundingBox.X))
                                    {
                                        list.Add(closeShapeTool);
                                        list2.Remove(closeShapeTool);
                                        num = -1;
                                        num = 0;
                                        continue;
                                    }
                                    goto IL_00e9;
                                }
                                if (list2.Count != 0)
                                {
                                    goto IL_00e9;
                                }
                            }
                            return list;
                        IL_00e9:
                            list2 = (from closeShapeTool_0 in list2
                                     orderby closeShapeTool_0.BoundingBox.Top.Round(), closeShapeTool_0.BoundingBox.Right.Round() descending
                                     select closeShapeTool_0).ToList();
                            list.Add(list2[0]);
                            list2.RemoveAt(0);
                            for (int num2 = 0; num2 < list2.Count; num2 = 0)
                            {
                                CloseShapeTool closeShapeTool2 = list2[0];
                                if (closeShapeTool2.BoundingBox.Right > list[list.Count - 1].BoundingBox.Right)
                                {
                                    goto end_IL_01a8;
                                }
                                list.Add(closeShapeTool2);
                                list2.Remove(closeShapeTool2);
                                num2 = -1;
                            }
                            continue;
                        end_IL_01a8:
                            break;
                        }
                    }
                }
                List<CloseShapeTool> list3 = new();
                list2 = ienumerable_0.ToList();
                while (true)
                {
                    list2 = (from closeShapeTool_0 in list2
                             orderby closeShapeTool_0.BoundingBox.Bottom.Round() descending, closeShapeTool_0.BoundingBox.Left.Round()
                             select closeShapeTool_0).ToList();
                    if (list3.Count == 0)
                    {
                        list3.Add(list2[0]);
                        list2.RemoveAt(0);
                    }
                    while (true)
                    {
                        if (list2.Count > 0)
                        {
                            int num3 = 0;
                            while (num3 < list2.Count)
                            {
                                CloseShapeTool closeShapeTool3 = list2[0];
                                if (!(closeShapeTool3.BoundingBox.X < list3[list3.Count - 1].BoundingBox.X))
                                {
                                    list3.Add(closeShapeTool3);
                                    list2.Remove(closeShapeTool3);
                                    num3 = -1;
                                    num3 = 0;
                                    continue;
                                }
                                goto IL_02af;
                            }
                            if (list2.Count != 0)
                            {
                                goto IL_02af;
                            }
                        }
                        return list3;
                    IL_02af:
                        list2 = (from closeShapeTool_0 in list2
                                 orderby closeShapeTool_0.BoundingBox.Bottom.Round() descending, closeShapeTool_0.BoundingBox.Right.Round() descending
                                 select closeShapeTool_0).ToList();
                        list3.Add(list2[0]);
                        list2.RemoveAt(0);
                        for (int num4 = 0; num4 < list2.Count; num4 = 0)
                        {
                            CloseShapeTool closeShapeTool4 = list2[0];
                            if (closeShapeTool4.BoundingBox.Right > list3[list3.Count - 1].BoundingBox.Right)
                            {
                                goto end_IL_0372;
                            }
                            list3.Add(closeShapeTool4);
                            list2.Remove(closeShapeTool4);
                            num4 = -1;
                        }
                        continue;
                    end_IL_0372:
                        break;
                    }
                }
            }
            if (axisDirection_1 == CommonEnums.AxisDirection.Positive)
            {
                List<CloseShapeTool> list4 = new();
                list2 = ienumerable_0.ToList();
                while (true)
                {
                    list2 = (from closeShapeTool_0 in list2
                             orderby closeShapeTool_0.BoundingBox.Top.Round(), closeShapeTool_0.BoundingBox.Right.Round() descending
                             select closeShapeTool_0).ToList();
                    list4.Add(list2[0]);
                    list2.RemoveAt(0);
                    while (true)
                    {
                        if (list2.Count > 0)
                        {
                            int num5 = 0;
                            while (num5 < list2.Count)
                            {
                                CloseShapeTool closeShapeTool5 = list2[0];
                                if (!(closeShapeTool5.BoundingBox.Right > list4[list4.Count - 1].BoundingBox.Right))
                                {
                                    list4.Add(closeShapeTool5);
                                    list2.Remove(closeShapeTool5);
                                    num5 = -1;
                                    num5 = 0;
                                    continue;
                                }
                                goto IL_0474;
                            }
                            if (list2.Count != 0)
                            {
                                goto IL_0474;
                            }
                        }
                        return list4;
                    IL_0474:
                        list2 = (from closeShapeTool_0 in list2
                                 orderby closeShapeTool_0.BoundingBox.Top.Round(), closeShapeTool_0.BoundingBox.Left.Round()
                                 select closeShapeTool_0).ToList();
                        list4.Add(list2[0]);
                        list2.RemoveAt(0);
                        for (int num6 = 0; num6 < list2.Count; num6 = 0)
                        {
                            CloseShapeTool closeShapeTool6 = list2[0];
                            if (closeShapeTool6.BoundingBox.X < list4[list4.Count - 1].BoundingBox.X)
                            {
                                goto end_IL_0537;
                            }
                            list4.Add(closeShapeTool6);
                            list2.Remove(closeShapeTool6);
                            num6 = -1;
                        }
                        continue;
                    end_IL_0537:
                        break;
                    }
                }
            }
            List<CloseShapeTool> list5 = new();
            list2 = ienumerable_0.ToList();
            while (true)
            {
                list2 = (from closeShapeTool_0 in list2
                         orderby closeShapeTool_0.BoundingBox.Bottom.Round() descending, closeShapeTool_0.BoundingBox.Right.Round() descending
                         select closeShapeTool_0).ToList();
                if (list5.Count == 0)
                {
                    list5.Add(list2[0]);
                    list2.RemoveAt(0);
                }
                while (true)
                {
                    if (list2.Count > 0)
                    {
                        int num7 = 0;
                        while (num7 < list2.Count)
                        {
                            CloseShapeTool closeShapeTool7 = list2[0];
                            if (!(closeShapeTool7.BoundingBox.Right > list5[list5.Count - 1].BoundingBox.Right))
                            {
                                list5.Add(closeShapeTool7);
                                list2.Remove(closeShapeTool7);
                                num7 = -1;
                                num7 = 0;
                                continue;
                            }
                            goto IL_063f;
                        }
                        if (list2.Count != 0)
                        {
                            goto IL_063f;
                        }
                    }
                    return list5;
                IL_063f:
                    list2 = (from closeShapeTool_0 in list2
                             orderby closeShapeTool_0.BoundingBox.Bottom.Round() descending, closeShapeTool_0.BoundingBox.Left.Round()
                             select closeShapeTool_0).ToList();
                    list5.Add(list2[0]);
                    list2.RemoveAt(0);
                    for (int num8 = 0; num8 < list2.Count; num8 = 0)
                    {
                        CloseShapeTool closeShapeTool8 = list2[0];
                        if (closeShapeTool8.BoundingBox.X < list5[list5.Count - 1].BoundingBox.X)
                        {
                            goto end_IL_0702;
                        }
                        list5.Add(closeShapeTool8);
                        list2.Remove(closeShapeTool8);
                        num8 = -1;
                    }
                    continue;
                end_IL_0702:
                    break;
                }
            }
        }

        private static List<CloseShapeTool> smethod_26(CommonEnums.AxisDirection axisDirection_0, CommonEnums.AxisDirection axisDirection_1, IEnumerable<CloseShapeTool> ienumerable_0)
        {
            return smethod_29(axisDirection_0, axisDirection_1, ienumerable_0);
        }

        private static List<CloseShapeTool> smethod_29(CommonEnums.AxisDirection axisDirection_0, CommonEnums.AxisDirection axisDirection_1, IEnumerable<CloseShapeTool> ienumerable_0)
        {
            if (ienumerable_0.Count() == 0)
            {
                return ienumerable_0.ToList();
            }
            List<CloseShapeTool> source = ienumerable_0.ToList();
            if (axisDirection_0 != CommonEnums.AxisDirection.Positive)
            {
                source = (axisDirection_1 != CommonEnums.AxisDirection.Positive) ? (from closeShapeTool_0 in source
                                                                                    orderby closeShapeTool_0.BoundingBox.Bottom.Round() descending, closeShapeTool_0.BoundingBox.Right.Round() descending
                                                                                    select closeShapeTool_0).ToList() : (from closeShapeTool_0 in source
                                                                                                                         orderby closeShapeTool_0.BoundingBox.Top.Round(), closeShapeTool_0.BoundingBox.Right.Round() descending
                                                                                                                         select closeShapeTool_0).ToList();
            }
            else
            {
                source = (axisDirection_1 != CommonEnums.AxisDirection.Positive) ? (from closeShapeTool_0 in source
                                                                                    orderby closeShapeTool_0.BoundingBox.Bottom.Round() descending, closeShapeTool_0.BoundingBox.Left.Round()
                                                                                    select closeShapeTool_0).ToList() : (from closeShapeTool_0 in source
                                                                                                                         orderby closeShapeTool_0.BoundingBox.Top.Round(), closeShapeTool_0.BoundingBox.Left.Round()
                                                                                                                         select closeShapeTool_0).ToList();
            }
            if (source.Count <= 2)
            {
                return source;
            }
            List<CloseShapeTool> list = new();
            CloseShapeTool closeShapeTool = null;
            Dictionary<string, UnitPoint> dictionary = new();
            double num = 0.0;
            int num2 = 0;
            CloseShapeTool closeShapeTool2 = source[0];
            list.Add(closeShapeTool2);
            source.RemoveAt(0);
            while (source.Count > 0)
            {
                UnitPoint unitPoint = smethod_32(closeShapeTool2, dictionary);
                for (; num2 < source.Count; num2++)
                {
                    CloseShapeTool closeShapeTool3 = source[num2];
                    UnitPoint unitPoint2 = UnitPoint.Null;
                    if (dictionary.ContainsKey(closeShapeTool3.Id))
                    {
                        unitPoint2 = dictionary[closeShapeTool3.Id];
                    }
                    else
                    {
                        unitPoint2 = RectangleHelper.RectangleCenterPoint(closeShapeTool3.BoundingBox);
                        dictionary.Add(closeShapeTool3.Id, unitPoint2);
                    }
                    double num3 = PointHelper.Distance(unitPoint.XWhole, unitPoint.YWhole, unitPoint2.XWhole, unitPoint2.YWhole, bool_0: true);
                    if (closeShapeTool == null)
                    {
                        num = num3;
                        closeShapeTool = closeShapeTool3;
                    }
                    else if (num.Round() == num3.Round())
                    {
                        if (unitPoint.XWhole.GreaterThanInP4(unitPoint2.XWhole))
                        {
                            num = num3;
                            closeShapeTool = closeShapeTool3;
                        }
                        else if (unitPoint.XWhole.EqualsInPrecision4(unitPoint2.XWhole) && unitPoint.YWhole.GreaterThanInP4(unitPoint2.YWhole))
                        {
                            num = num3;
                            closeShapeTool = closeShapeTool3;
                        }
                    }
                    else if (num == 0.0 || num > num3)
                    {
                        num = num3;
                        closeShapeTool = closeShapeTool3;
                    }
                }
                source.Remove(closeShapeTool);
                list.Add(closeShapeTool);
                closeShapeTool2 = closeShapeTool;
                closeShapeTool = null;
                num = 0.0;
                num2 = 0;
                if (source.Count == 0)
                {
                    break;
                }
            }
            return list;
        }

        private static UnitPoint smethod_32(CloseShapeTool closeShapeTool_0, Dictionary<string, UnitPoint> dictionary_0)
        {
            if (dictionary_0.ContainsKey(closeShapeTool_0.Id))
            {
                return dictionary_0[closeShapeTool_0.Id];
            }
            UnitPoint unitPoint = RectangleHelper.RectangleCenterPoint(closeShapeTool_0.BoundingBox);
            dictionary_0.Add(closeShapeTool_0.Id, unitPoint);
            return unitPoint;
        }

        public static void GetShapes(IEnumerable<CAMShapeTool> ienumerable_0, ref List<CAMShapeTool> list_0)
        {
            foreach (CAMShapeTool item in ienumerable_0)
            {
                if (!item.HasHoles)
                {
                    list_0.Add(item);
                    continue;
                }
                for (int i = 0; i < item.CAMShapeParam.ClosedShapeInnerObjects.Count; i++)
                {
                    GetShapes(item.CAMShapeParam.ClosedShapeInnerObjects[i].Children, ref list_0);
                }
                list_0.Add(item);
            }
        }

        public static List<IDrawObject> GetBottomRightObjects(CloseShapeTool closeShapeTool_0, List<IDrawObject> list_0, bool bool_0 = false)
        {
            if (bool_0)
            {
                list_0 = list_0.Where((IDrawObject idrawObject_0) => idrawObject_0.OperationMode.Mode != CommonEnums.eOperationMode.Loop).ToList();
            }
            if (list_0.Count == 1 && list_0[0].ObjectType == CommonEnums.eShape.Circle)
            {
                return list_0;
            }
            RectangleF rectangleF_0 = RectangleHelper.GetBoundingRectangleCached(list_0);
            List<UnitPoint> source = (from unitPoint_0 in closeShapeTool_0.GetPolylinePoints(isAllPoints: true)
                                      where Math.Abs(unitPoint_0.Y - rectangleF_0.Top) < CommonConstants.MMScan
                                      select unitPoint_0).ToList();
            List<UnitPoint> list = source.OrderByDescending((UnitPoint unitPoint_0) => unitPoint_0.XWhole).ToList();
            List<IDrawObject> list_1 = new();
            foreach (UnitPoint item in list)
            {
                foreach (IDrawObject item2 in list_0)
                {
                    if (list_1.Contains(item2))
                    {
                        continue;
                    }
                    switch (item2.ObjectType)
                    {
                        case CommonEnums.eShape.Curve:
                            if (ArcHelper.IsPointOnCurve((item2 as CurveTool).CurveParam, item, 4.0))
                            {
                                list_1.Add(item2);
                            }
                            break;
                        case CommonEnums.eShape.Line:
                            if (LineHelper.IsPointInLine((item2 as LineTool).LineParam, item, 4.0))
                            {
                                list_1.Add(item2);
                            }
                            break;
                        case CommonEnums.eShape.Circle:
                            {
                                CircleParameter circleParam = (item2 as CircleTool).CircleParam;
                                if (CircleHelper.IsPointInCircle(circleParam.CenterPoint, circleParam.Radius, item, 4.0))
                                {
                                    list_1.Add(item2);
                                }
                                break;
                            }
                        case CommonEnums.eShape.Arc:
                            if (ArcHelper.IsPointOnArc((item2 as ArcTool).ArcParam, item, 4.0))
                            {
                                list_1.Add(item2);
                            }
                            break;
                    }
                }
            }
            bool flag = false;
            if (list_1.Count == 0)
            {
                flag = true;
                list_1.AddRange(list_0);
            }
            Dictionary<string, UnitPoint[]> dictionary_0 = new();
            foreach (IDrawObject item3 in list_1)
            {
                dictionary_0.Add(item3.Id, item3.GetPolylinePoints(isAllPoints: true));
            }
            list_1 = (from idrawObject_0 in list_1
                      orderby dictionary_0[idrawObject_0.Id].Min((UnitPoint unitPoint_0) => unitPoint_0.Y.RoundToThreePrecision()), dictionary_0[idrawObject_0.Id].Max((UnitPoint unitPoint_0) => unitPoint_0.X.RoundToThreePrecision()) descending
                      select idrawObject_0).ToList();
            if (!flag)
            {
                list_0.ForEach((IDrawObject idrawObject_0) =>
                {
                    if (!list_1.Contains(idrawObject_0))
                    {
                        list_1.Add(idrawObject_0);
                    }
                });
            }
            return list_1;
        }

        public static List<IDrawObject> GetRightBottomObjects(List<IDrawObject> list_0, bool bool_0 = false)
        {
            return smethod_39(CommonEnums.LeadLocationStrategy.BottomRight, list_0, bool_0);
        }

        internal static bool smethod_33(bool bool_0, bool bool_1)
        {
            if (bool_0)
            {
                return bool_1;
            }
            return false;
        }

        internal static CommonEnums.LeadLocationStrategy smethod_34()
        {
            return CommonEnums.LeadLocationStrategy.BottomRight;
        }

        internal static CommonEnums.LeadLocationStrategy smethod_35(CommonEnums.CuttingStrategy cuttingStrategy_0, CommonEnums.AxisDirection axisDirection_0, CommonEnums.AxisDirection axisDirection_1, UnitPoint unitPoint_0, UnitPoint unitPoint_1, bool bool_0)
        {
            if (bool_0 && !unitPoint_0.IsEmpty && !(unitPoint_0 == UnitPoint.Empty))
            {
                return smethod_40(cuttingStrategy_0, axisDirection_0, axisDirection_1, unitPoint_0, unitPoint_1);
            }
            return smethod_34();
        }

        internal static UnitPoint smethod_36(CloseShapeTool closeShapeTool_0)
        {
            RectangleF boundingRect = closeShapeTool_0.GetBoundingRect();
            return new UnitPoint(boundingRect.Left, boundingRect.Top);
        }

        internal static UnitPoint smethod_37(CommonEnums.LeadLocationStrategy leadLocationStrategy_0, IDrawObject idrawObject_0, CommonEnums.TryLeadAt tryLeadAt_0, bool bool_0 = false)
        {
            List<UnitPoint> list = new();
            switch (idrawObject_0.ObjectType)
            {
                case CommonEnums.eShape.Curve:
                    {
                        if (bool_0)
                        {
                            list.Add((idrawObject_0 as CurveTool).CurveParam.StartPoint);
                            list.Add((idrawObject_0 as CurveTool).CurveParam.EndPoint);
                            break;
                        }
                        if (idrawObject_0.ShapeParam.IsGeneratedObject())
                        {
                            list.Add((idrawObject_0 as CurveTool).CurveParam.StartPoint);
                            list.Add((idrawObject_0 as CurveTool).CurveParam.EndPoint);
                            break;
                        }
                        CurveParameter curveParam = (idrawObject_0 as CurveTool).CurveParam;
                        switch (tryLeadAt_0)
                        {
                            case CommonEnums.TryLeadAt.PointAt315Angle:
                                {
                                    UnitPoint unitPoint = smethod_38(leadLocationStrategy_0, idrawObject_0);
                                    if (unitPoint != UnitPoint.Empty)
                                    {
                                        return unitPoint;
                                    }
                                    break;
                                }
                            case CommonEnums.TryLeadAt.MidPoint:
                                return (idrawObject_0 as CurveTool).CurveParam.ArcCenter;
                        }
                        list.Add(curveParam.StartPoint);
                        list.Add(curveParam.EndPoint);
                        break;
                    }
                case CommonEnums.eShape.Line:
                    list.Add((idrawObject_0 as LineTool).LineParam.StartPoint);
                    list.Add((idrawObject_0 as LineTool).LineParam.EndPoint);
                    break;
            }
            list = smethod_41(leadLocationStrategy_0, list);
            return list.FirstOrDefault();
        }

        internal static UnitPoint smethod_38(CommonEnums.LeadLocationStrategy leadLocationStrategy_0, IDrawObject idrawObject_0)
        {
            if (idrawObject_0 == null)
            {
                return UnitPoint.Empty;
            }
            RectangleF boundingRect = idrawObject_0.GetBoundingRect();
            Tuple<double, LineTool> tuple = smethod_49(leadLocationStrategy_0, boundingRect);
            double item = tuple.Item1;
            LineTool item2 = tuple.Item2;
            if (idrawObject_0.ObjectType == CommonEnums.eShape.Line)
            {
                return LineHelper.FindApparentIntersectPoint(idrawObject_0 as LineTool, item2, bool_0: false, bool_1: false);
            }
            if (idrawObject_0.ObjectType == CommonEnums.eShape.Curve)
            {
                CurveTool curveTool = idrawObject_0 as CurveTool;
                UnitPoint startPoint = curveTool.CurveParam.StartPoint;
                UnitPoint endPoint = curveTool.CurveParam.EndPoint;
                double double_ = 0.01;
                UnitPoint pointOnCurveAtAngle = ArcHelper.GetPointOnCurveAtAngle(curveTool.CurveParam, item, MidpointRounding.AwayFromZero);
                if (pointOnCurveAtAngle.IsEmpty && !(pointOnCurveAtAngle != UnitPoint.Empty))
                {
                    UnitPoint unitPoint_ = UnitPoint.Empty;
                    UnitPoint unitPoint_2 = UnitPoint.Empty;
                    if (IntersectionHelper.CurveLineIntersection(curveTool, item2, ref unitPoint_, ref unitPoint_2, bool_0: false) == 0)
                    {
                        return UnitPoint.Empty;
                    }
                    if (!ArcHelper.IsPointOnCurve(curveTool.CurveParam, unitPoint_, MidpointRounding.AwayFromZero))
                    {
                        unitPoint_ = UnitPoint.Empty;
                    }
                    if (!ArcHelper.IsPointOnCurve(curveTool.CurveParam, unitPoint_2, MidpointRounding.AwayFromZero))
                    {
                        unitPoint_2 = UnitPoint.Empty;
                    }
                    if ((!unitPoint_.IsEmpty && !(unitPoint_ == UnitPoint.Empty)) || (!unitPoint_2.IsEmpty && !(unitPoint_2 == UnitPoint.Empty)))
                    {
                        if ((!unitPoint_.IsEmpty && !(unitPoint_ == UnitPoint.Empty)) || (unitPoint_2.IsEmpty && !(unitPoint_2 != UnitPoint.Empty)))
                        {
                            if ((unitPoint_.IsEmpty && !(unitPoint_ != UnitPoint.Empty)) || (!unitPoint_2.IsEmpty && !(unitPoint_2 == UnitPoint.Empty)))
                            {
                                if (unitPoint_.EqualsInPrecision4(unitPoint_2))
                                {
                                    return unitPoint_;
                                }
                                pointOnCurveAtAngle = (!(PointHelper.Distance(item2.LineParam.StartPoint, unitPoint_) < PointHelper.Distance(item2.LineParam.StartPoint, unitPoint_2))) ? unitPoint_2 : unitPoint_;
                                if (startPoint.EqualsInPrecision(pointOnCurveAtAngle, double_))
                                {
                                    return startPoint;
                                }
                                if (endPoint.EqualsInPrecision(pointOnCurveAtAngle, double_))
                                {
                                    return endPoint;
                                }
                                return pointOnCurveAtAngle;
                            }
                            return unitPoint_;
                        }
                        return unitPoint_2;
                    }
                    return UnitPoint.Empty;
                }
                if (startPoint.EqualsInPrecision(pointOnCurveAtAngle, double_))
                {
                    return startPoint;
                }
                if (endPoint.EqualsInPrecision(pointOnCurveAtAngle, double_))
                {
                    return endPoint;
                }
                return pointOnCurveAtAngle;
            }
            if (idrawObject_0.ObjectType == CommonEnums.eShape.Circle)
            {
                CircleParameter circleParameter = idrawObject_0.ShapeParam as CircleParameter;
                return CircleHelper.PointOnCircleAtAngle(circleParameter.CenterPoint, circleParameter.Radius, item);
            }
            return UnitPoint.Empty;
        }

        internal static List<IDrawObject> smethod_39(CommonEnums.LeadLocationStrategy leadLocationStrategy_0, List<IDrawObject> list_0, bool bool_0 = false)
        {
            if (!list_0.IsNullOrEmpty() && list_0.Count != 1)
            {
                if (bool_0)
                {
                    list_0 = list_0.Where((IDrawObject idrawObject_0) => idrawObject_0.OperationMode.Mode != CommonEnums.eOperationMode.Loop).ToList();
                }
                List<UnitPoint> list = new();
                List<Tuple<IDrawObject, List<UnitPoint>>> list2 = new();
                for (int num = 0; num < list_0.Count; num++)
                {
                    IDrawObject drawObject = list_0[num];
                    if (drawObject != null)
                    {
                        UnitPoint[] polylinePoints = drawObject.GetPolylinePoints(isAllPoints: false);
                        if (polylinePoints != null && polylinePoints.Count() != 0)
                        {
                            list.AddRange(polylinePoints.ToList());
                            list2.Add(Tuple.Create(drawObject, polylinePoints.ToList()));
                        }
                    }
                }
                if (list != null && list.Count != 0)
                {
                    list = list.Distinct().ToList();
                    list = smethod_42(leadLocationStrategy_0, list);
                    List<IDrawObject> list3 = new();
                    for (int num2 = 0; num2 < list.Count; num2++)
                    {
                        UnitPoint unitPoint_0 = list[num2];
                        if (unitPoint_0.IsEmpty || unitPoint_0 == UnitPoint.Empty)
                        {
                            continue;
                        }
                        List<Tuple<IDrawObject, List<UnitPoint>>> list4 = list2.Where((Tuple<IDrawObject, List<UnitPoint>> tuple_0) => tuple_0.Item2.Exists((UnitPoint unitPoint_3) => unitPoint_3.EqualsInPrecision4(unitPoint_0))).ToList();
                        if (list4 == null || list4.Count == 0)
                        {
                            continue;
                        }
                        if (list4.Count == 1)
                        {
                            Tuple<IDrawObject, List<UnitPoint>> tuple = list4.First();
                            list3.Add(tuple.Item1);
                            list2.Remove(tuple);
                            continue;
                        }
                        RectangleF boundingRectangleCached = RectangleHelper.GetBoundingRectangleCached(list4.Select((Tuple<IDrawObject, List<UnitPoint>> tuple_0) => tuple_0.Item1).ToList());
                        Tuple<double, LineTool> tuple2 = smethod_49(leadLocationStrategy_0, boundingRectangleCached);
                        LineTool item = tuple2.Item2;
                        List<Tuple<IDrawObject, List<UnitPoint>>> list5 = new();
                        for (int num3 = 0; num3 < list4.Count; num3++)
                        {
                            Tuple<IDrawObject, List<UnitPoint>> tuple3 = list4[num3];
                            if (tuple3 == null)
                            {
                                continue;
                            }
                            if (tuple3.Item1.ObjectType == CommonEnums.eShape.Line)
                            {
                                UnitPoint unitPoint = LineHelper.FindApparentIntersectPoint(tuple3.Item1 as LineTool, item, bool_0: false, bool_1: false);
                                if (unitPoint.IsEmpty || unitPoint == UnitPoint.Empty)
                                {
                                    LineTool lineTool = tuple3.Item1 as LineTool;
                                    if (!(PointHelper.Distance(lineTool.LineParam.StartPoint, item.LineParam.EndPoint) <= CommonConstants.ConnectionTolerance) && !(PointHelper.Distance(lineTool.LineParam.EndPoint, item.LineParam.EndPoint) <= CommonConstants.ConnectionTolerance))
                                    {
                                        continue;
                                    }
                                }
                                list5.Add(tuple3);
                            }
                            else if (tuple3.Item1.ObjectType == CommonEnums.eShape.Curve)
                            {
                                UnitPoint unitPoint_1 = UnitPoint.Empty;
                                UnitPoint unitPoint_2 = UnitPoint.Empty;
                                if (IntersectionHelper.CurveLineIntersection(tuple3.Item1 as CurveTool, item, ref unitPoint_1, ref unitPoint_2, bool_0: false) != 0)
                                {
                                    list5.Add(tuple3);
                                }
                            }
                        }
                        if (list5 != null && list5.Count != 0)
                        {
                            if (list5.Count == 1)
                            {
                                Tuple<IDrawObject, List<UnitPoint>> tuple4 = list5.First();
                                list3.Add(tuple4.Item1);
                                list2.Remove(tuple4);
                                continue;
                            }
                            List<Tuple<Tuple<IDrawObject, List<UnitPoint>>, double>> list6 = new();
                            for (int num4 = 0; num4 < list5.Count; num4++)
                            {
                                Tuple<IDrawObject, List<UnitPoint>> tuple5 = list5[num4];
                                double item2 = PointHelper.Distance(unitPoint_0, ShapeHelper.GetStartPoint(tuple5.Item1));
                                list6.Add(Tuple.Create(tuple5, item2));
                            }
                            Tuple<Tuple<IDrawObject, List<UnitPoint>>, double> tuple6 = list6.OrderBy((Tuple<Tuple<IDrawObject, List<UnitPoint>>, double> tuple_0) => tuple_0.Item2).FirstOrDefault();
                            if (tuple6 != null)
                            {
                                list3.Add(tuple6.Item1.Item1);
                                list2.Remove(tuple6.Item1);
                            }
                        }
                        else
                        {
                            Tuple<IDrawObject, List<UnitPoint>> tuple7 = list4.First();
                            list3.Add(tuple7.Item1);
                            list2.Remove(tuple7);
                        }
                    }
                    if (list3 != null && list3.Count != 0)
                    {
                        return list3;
                    }
                    return list_0;
                }
                return list_0;
            }
            return list_0;
        }

        private static CommonEnums.LeadLocationStrategy smethod_40(CommonEnums.CuttingStrategy cuttingStrategy_0, CommonEnums.AxisDirection axisDirection_0, CommonEnums.AxisDirection axisDirection_1, UnitPoint unitPoint_0, UnitPoint unitPoint_1)
        {
            if (axisDirection_0 == CommonEnums.AxisDirection.Positive && axisDirection_1 == CommonEnums.AxisDirection.Positive)
            {
                switch (cuttingStrategy_0)
                {
                    case CommonEnums.CuttingStrategy.Strategy1:
                        return CommonEnums.LeadLocationStrategy.TopRight;
                    case CommonEnums.CuttingStrategy.Strategy2:
                        if (!unitPoint_1.IsEmpty && !(unitPoint_1 == UnitPoint.Empty))
                        {
                            double double_2 = unitPoint_0.Y - unitPoint_1.Y;
                            if (double_2.GreaterThanInP4(0.0))
                            {
                                return CommonEnums.LeadLocationStrategy.TopRight;
                            }
                            return CommonEnums.LeadLocationStrategy.BottomRight;
                        }
                        return CommonEnums.LeadLocationStrategy.TopRight;
                    case CommonEnums.CuttingStrategy.Strategy3:
                        return CommonEnums.LeadLocationStrategy.BottomRight;
                    case CommonEnums.CuttingStrategy.Strategy4:
                        if (!unitPoint_1.IsEmpty && !(unitPoint_1 == UnitPoint.Empty))
                        {
                            double double_ = unitPoint_0.X - unitPoint_1.X;
                            if (double_.GreaterThanInP4(0.0))
                            {
                                return CommonEnums.LeadLocationStrategy.BottomRight;
                            }
                            return CommonEnums.LeadLocationStrategy.BottomLeft;
                        }
                        return CommonEnums.LeadLocationStrategy.BottomRight;
                }
            }
            else if (axisDirection_0 == CommonEnums.AxisDirection.Positive && axisDirection_1 == CommonEnums.AxisDirection.Negetive)
            {
                switch (cuttingStrategy_0)
                {
                    case CommonEnums.CuttingStrategy.Strategy1:
                        return CommonEnums.LeadLocationStrategy.BottomRight;
                    case CommonEnums.CuttingStrategy.Strategy2:
                        if (!unitPoint_1.IsEmpty && !(unitPoint_1 == UnitPoint.Empty))
                        {
                            double double_4 = unitPoint_1.Y - unitPoint_0.Y;
                            if (double_4.GreaterThanInP4(0.0))
                            {
                                return CommonEnums.LeadLocationStrategy.BottomRight;
                            }
                            return CommonEnums.LeadLocationStrategy.TopRight;
                        }
                        return CommonEnums.LeadLocationStrategy.BottomRight;
                    case CommonEnums.CuttingStrategy.Strategy3:
                        return CommonEnums.LeadLocationStrategy.BottomRight;
                    case CommonEnums.CuttingStrategy.Strategy4:
                        if (!unitPoint_1.IsEmpty && !(unitPoint_1 == UnitPoint.Empty))
                        {
                            double double_3 = unitPoint_0.X - unitPoint_1.X;
                            if (double_3.GreaterThanInP4(0.0))
                            {
                                return CommonEnums.LeadLocationStrategy.BottomRight;
                            }
                            return CommonEnums.LeadLocationStrategy.BottomLeft;
                        }
                        return CommonEnums.LeadLocationStrategy.BottomRight;
                }
            }
            else if (axisDirection_0 == CommonEnums.AxisDirection.Negetive && axisDirection_1 == CommonEnums.AxisDirection.Positive)
            {
                switch (cuttingStrategy_0)
                {
                    case CommonEnums.CuttingStrategy.Strategy1:
                        return CommonEnums.LeadLocationStrategy.TopRight;
                    case CommonEnums.CuttingStrategy.Strategy2:
                        if (!unitPoint_1.IsEmpty && !(unitPoint_1 == UnitPoint.Empty))
                        {
                            double double_6 = unitPoint_0.Y - unitPoint_1.Y;
                            if (double_6.GreaterThanInP4(0.0))
                            {
                                return CommonEnums.LeadLocationStrategy.TopRight;
                            }
                            return CommonEnums.LeadLocationStrategy.BottomRight;
                        }
                        return CommonEnums.LeadLocationStrategy.TopRight;
                    case CommonEnums.CuttingStrategy.Strategy3:
                        return CommonEnums.LeadLocationStrategy.BottomLeft;
                    case CommonEnums.CuttingStrategy.Strategy4:
                        if (!unitPoint_1.IsEmpty && !(unitPoint_1 == UnitPoint.Empty))
                        {
                            double double_5 = unitPoint_1.X - unitPoint_0.X;
                            if (double_5.GreaterThanInP4(0.0))
                            {
                                return CommonEnums.LeadLocationStrategy.BottomLeft;
                            }
                            return CommonEnums.LeadLocationStrategy.BottomRight;
                        }
                        return CommonEnums.LeadLocationStrategy.BottomLeft;
                }
            }
            else if (axisDirection_0 == CommonEnums.AxisDirection.Negetive && axisDirection_1 == CommonEnums.AxisDirection.Negetive)
            {
                switch (cuttingStrategy_0)
                {
                    case CommonEnums.CuttingStrategy.Strategy1:
                        return CommonEnums.LeadLocationStrategy.BottomRight;
                    case CommonEnums.CuttingStrategy.Strategy2:
                        if (!unitPoint_1.IsEmpty && !(unitPoint_1 == UnitPoint.Empty))
                        {
                            double double_8 = unitPoint_1.Y - unitPoint_0.Y;
                            if (double_8.GreaterThanInP4(0.0))
                            {
                                return CommonEnums.LeadLocationStrategy.BottomRight;
                            }
                            return CommonEnums.LeadLocationStrategy.TopRight;
                        }
                        return CommonEnums.LeadLocationStrategy.BottomRight;
                    case CommonEnums.CuttingStrategy.Strategy3:
                        return CommonEnums.LeadLocationStrategy.BottomLeft;
                    case CommonEnums.CuttingStrategy.Strategy4:
                        if (!unitPoint_1.IsEmpty && !(unitPoint_1 == UnitPoint.Empty))
                        {
                            double double_7 = unitPoint_1.X - unitPoint_0.X;
                            if (double_7.GreaterThanInP4(0.0))
                            {
                                return CommonEnums.LeadLocationStrategy.BottomLeft;
                            }
                            return CommonEnums.LeadLocationStrategy.BottomRight;
                        }
                        return CommonEnums.LeadLocationStrategy.BottomLeft;
                }
            }
            return CommonEnums.LeadLocationStrategy.BottomRight;
        }

        private static List<UnitPoint> smethod_41(CommonEnums.LeadLocationStrategy leadLocationStrategy_0, List<UnitPoint> list_0)
        {
            if (list_0 != null && list_0.Count != 0)
            {
                list_0 = smethod_43(leadLocationStrategy_0, list_0);
                return list_0;
            }
            return list_0;
        }

        private static List<UnitPoint> smethod_42(CommonEnums.LeadLocationStrategy leadLocationStrategy_0, List<UnitPoint> list_0)
        {
            if (list_0 != null && list_0.Count != 0)
            {
                list_0 = smethod_45(leadLocationStrategy_0, list_0);
                return list_0;
            }
            return list_0;
        }

        private static List<UnitPoint> smethod_43(CommonEnums.LeadLocationStrategy leadLocationStrategy_0, List<UnitPoint> list_0)
        {
            return smethod_44(leadLocationStrategy_0, list_0);
        }

        private static List<UnitPoint> smethod_44(CommonEnums.LeadLocationStrategy leadLocationStrategy_0, List<UnitPoint> list_0)
        {
            return leadLocationStrategy_0 switch
            {
                CommonEnums.LeadLocationStrategy.BottomRight => (from unitPoint_0 in list_0
                                                                 orderby smethod_47(unitPoint_0.YWhole), smethod_47(unitPoint_0.XWhole) descending
                                                                 select unitPoint_0).ToList(),
                CommonEnums.LeadLocationStrategy.RightBottom => (from unitPoint_0 in list_0
                                                                 orderby smethod_47(unitPoint_0.XWhole) descending, smethod_47(unitPoint_0.YWhole)
                                                                 select unitPoint_0).ToList(),
                CommonEnums.LeadLocationStrategy.BottomLeft => (from unitPoint_0 in list_0
                                                                orderby smethod_47(unitPoint_0.YWhole), smethod_47(unitPoint_0.XWhole)
                                                                select unitPoint_0).ToList(),
                CommonEnums.LeadLocationStrategy.LeftBottom => (from unitPoint_0 in list_0
                                                                orderby smethod_47(unitPoint_0.XWhole), smethod_47(unitPoint_0.YWhole)
                                                                select unitPoint_0).ToList(),
                CommonEnums.LeadLocationStrategy.TopLeft => (from unitPoint_0 in list_0
                                                             orderby smethod_47(unitPoint_0.YWhole) descending, smethod_47(unitPoint_0.XWhole)
                                                             select unitPoint_0).ToList(),
                CommonEnums.LeadLocationStrategy.LeftTop => (from unitPoint_0 in list_0
                                                             orderby smethod_47(unitPoint_0.XWhole), smethod_47(unitPoint_0.YWhole) descending
                                                             select unitPoint_0).ToList(),
                CommonEnums.LeadLocationStrategy.TopRight => (from unitPoint_0 in list_0
                                                              orderby smethod_47(unitPoint_0.YWhole) descending, smethod_47(unitPoint_0.XWhole) descending
                                                              select unitPoint_0).ToList(),
                CommonEnums.LeadLocationStrategy.RightTop => (from unitPoint_0 in list_0
                                                              orderby smethod_47(unitPoint_0.XWhole) descending, smethod_47(unitPoint_0.YWhole) descending
                                                              select unitPoint_0).ToList(),
                _ => list_0,
            };
        }

        private static List<UnitPoint> smethod_45(CommonEnums.LeadLocationStrategy leadLocationStrategy_0, List<UnitPoint> list_0)
        {
            return smethod_46(leadLocationStrategy_0, list_0);
        }

        private static List<UnitPoint> smethod_46(CommonEnums.LeadLocationStrategy leadLocationStrategy_0, List<UnitPoint> list_0)
        {
            int int_0 = 6;
            return leadLocationStrategy_0 switch
            {
                CommonEnums.LeadLocationStrategy.BottomRight => (from unitPoint_0 in list_0
                                                                 orderby smethod_48(unitPoint_0.YWhole, int_0), smethod_48(unitPoint_0.XWhole, int_0) descending
                                                                 select unitPoint_0).ToList(),
                CommonEnums.LeadLocationStrategy.RightBottom => (from unitPoint_0 in list_0
                                                                 orderby smethod_48(unitPoint_0.XWhole, int_0) descending, smethod_48(unitPoint_0.YWhole, int_0)
                                                                 select unitPoint_0).ToList(),
                CommonEnums.LeadLocationStrategy.BottomLeft => (from unitPoint_0 in list_0
                                                                orderby smethod_48(unitPoint_0.YWhole, int_0), smethod_48(unitPoint_0.XWhole, int_0)
                                                                select unitPoint_0).ToList(),
                CommonEnums.LeadLocationStrategy.LeftBottom => (from unitPoint_0 in list_0
                                                                orderby smethod_48(unitPoint_0.XWhole, int_0), smethod_48(unitPoint_0.YWhole, int_0)
                                                                select unitPoint_0).ToList(),
                CommonEnums.LeadLocationStrategy.TopLeft => (from unitPoint_0 in list_0
                                                             orderby smethod_48(unitPoint_0.YWhole, int_0) descending, smethod_48(unitPoint_0.XWhole, int_0)
                                                             select unitPoint_0).ToList(),
                CommonEnums.LeadLocationStrategy.LeftTop => (from unitPoint_0 in list_0
                                                             orderby smethod_48(unitPoint_0.XWhole, int_0), smethod_48(unitPoint_0.YWhole, int_0) descending
                                                             select unitPoint_0).ToList(),
                CommonEnums.LeadLocationStrategy.TopRight => (from unitPoint_0 in list_0
                                                              orderby smethod_48(unitPoint_0.YWhole, int_0) descending, smethod_48(unitPoint_0.XWhole, int_0) descending
                                                              select unitPoint_0).ToList(),
                CommonEnums.LeadLocationStrategy.RightTop => (from unitPoint_0 in list_0
                                                              orderby smethod_48(unitPoint_0.XWhole, int_0) descending, smethod_48(unitPoint_0.YWhole, int_0) descending
                                                              select unitPoint_0).ToList(),
                _ => list_0,
            };
        }

        private static double smethod_47(double double_0)
        {
            return double_0.Round();
        }

        private static double smethod_48(double double_0, int int_0)
        {
            return double_0.Round(int_0);
        }

        private static Tuple<double, LineTool> smethod_49(CommonEnums.LeadLocationStrategy leadLocationStrategy_0, RectangleF rectangleF_0)
        {
            double double_ = Math.Sqrt(rectangleF_0.Width * rectangleF_0.Width + rectangleF_0.Height * rectangleF_0.Height);
            UnitPoint unitPoint = UnitPoint.Empty;
            UnitPoint p = UnitPoint.Empty;
            double item = 0.0;
            switch (leadLocationStrategy_0)
            {
                case CommonEnums.LeadLocationStrategy.BottomRight:
                case CommonEnums.LeadLocationStrategy.RightBottom:
                    item = 315.0;
                    unitPoint = new UnitPoint(rectangleF_0.Right, rectangleF_0.Top);
                    p = HitUtil.LineEndpointFloating(unitPoint, ConversionHelper.DegressToRadians(135.0), double_, bool_0: false);
                    break;
                case CommonEnums.LeadLocationStrategy.BottomLeft:
                case CommonEnums.LeadLocationStrategy.LeftBottom:
                    item = 225.0;
                    unitPoint = new UnitPoint(rectangleF_0.Left, rectangleF_0.Top);
                    p = HitUtil.LineEndpointFloating(unitPoint, ConversionHelper.DegressToRadians(45.0), double_, bool_0: false);
                    break;
                case CommonEnums.LeadLocationStrategy.TopLeft:
                case CommonEnums.LeadLocationStrategy.LeftTop:
                    item = 135.0;
                    unitPoint = new UnitPoint(rectangleF_0.Left, rectangleF_0.Bottom);
                    p = HitUtil.LineEndpointFloating(unitPoint, ConversionHelper.DegressToRadians(315.0), double_, bool_0: false);
                    break;
                case CommonEnums.LeadLocationStrategy.TopRight:
                case CommonEnums.LeadLocationStrategy.RightTop:
                    item = 45.0;
                    unitPoint = new UnitPoint(rectangleF_0.Right, rectangleF_0.Bottom);
                    p = HitUtil.LineEndpointFloating(unitPoint, ConversionHelper.DegressToRadians(225.0), double_, bool_0: false);
                    break;
            }
            LineTool line = LineTool.GetLine(new LineParameter(unitPoint, p));
            return Tuple.Create(item, line);
        }

        public static List<IDrawObject> ArrangeLineObjectsAccordingToWiderAngle(bool bool_0, List<IDrawObject> list_0)
        {
            if (list_0.IsNullOrEmpty())
            {
                return list_0;
            }
            double num = -1.0;
            IDrawObject item = null;
            IDrawObject item2 = null;
            for (int i = 0; i < list_0.Count; i++)
            {
                int previousIndex = ShapeHelper.GetPreviousIndex(i, list_0.Count);
                IDrawObject drawObject = list_0[i];
                IDrawObject drawObject2 = list_0[previousIndex];
                LineTool lineTool = null;
                LineTool lineTool2 = null;
                if (drawObject.ObjectType == CommonEnums.eShape.Line && drawObject2.ObjectType == CommonEnums.eShape.Line)
                {
                    lineTool = drawObject as LineTool;
                    lineTool2 = drawObject2 as LineTool;
                }
                else if (drawObject.ObjectType == CommonEnums.eShape.Line && drawObject2.ObjectType == CommonEnums.eShape.Curve)
                {
                    if (drawObject2.ShapeParam.IsGeneratedObject())
                    {
                        IDrawObject drawObject3 = ShapeHelper.smethod_64(drawObject2, list_0);
                        if (drawObject3.ObjectType == CommonEnums.eShape.Line)
                        {
                            lineTool = drawObject as LineTool;
                            lineTool2 = drawObject3 as LineTool;
                        }
                    }
                }
                else if (drawObject.ObjectType == CommonEnums.eShape.Curve && drawObject2.ObjectType == CommonEnums.eShape.Line && drawObject.ShapeParam.IsGeneratedObject())
                {
                    IDrawObject drawObject4 = ShapeHelper.smethod_65(drawObject, list_0);
                    if (drawObject4.ObjectType == CommonEnums.eShape.Line)
                    {
                        lineTool = drawObject4 as LineTool;
                        lineTool2 = drawObject2 as LineTool;
                    }
                }
                if (lineTool != null && lineTool2 != null && !lineTool.LineParam.Angle.LessOrEqualsInPrecision(lineTool2.LineParam.Angle, 2.0))
                {
                    UnitPoint connectionPoint = ShapeHelper.GetConnectionPoint(lineTool, lineTool2);
                    double num2 = (!connectionPoint.IsEmpty) ? LineHelper.GetAngleBetweenLines(bool_0, bool_1: true, connectionPoint, lineTool, lineTool2) : LineHelper.GetAngleBetweenLines(bool_0, bool_1: true, lineTool, lineTool2);
                    if (!(num2 < 0.0) && (num < 0.0 || num2.GreaterThanInPrecision(num, 1)))
                    {
                        num = num2;
                        item = lineTool2;
                        item2 = lineTool;
                    }
                }
            }
            if (num < 0.0)
            {
                return list_0;
            }
            int num3 = list_0.IndexOf(item2);
            int num4 = list_0.IndexOf(item);
            List<IDrawObject> list = new();
            if (num3 < num4)
            {
                list.AddRange(list_0.Skip(num3).Take(num4).ToList());
                list.AddRange(list_0.Skip(num4).ToList());
                list.AddRange(list_0.Skip(0).Take(num3).ToList());
            }
            else
            {
                list.AddRange(list_0.Skip(num3).ToList());
                list.AddRange(list_0.Skip(0).Take(num4 + 1).ToList());
                list.AddRange(list_0.Skip(num4 + 1).Take(num3 - num4 - 1).ToList());
            }
            return list;
        }

        public static List<IDrawObject> ArrangeDrawingObjectsAccordingToConvexArcOrCurve(CloseShapeTool closeShapeTool_0, List<IDrawObject> list_0, bool bool_0 = true)
        {
            if (closeShapeTool_0 != null && !list_0.IsNullOrEmpty())
            {
                if (!list_0.Exists((IDrawObject idrawObject_0) => idrawObject_0.ObjectType == CommonEnums.eShape.Arc || idrawObject_0.ObjectType == CommonEnums.eShape.Arc2 || idrawObject_0.ObjectType == CommonEnums.eShape.Arc3 || idrawObject_0.ObjectType == CommonEnums.eShape.Curve))
                {
                    return list_0;
                }
                int num = -1;
                for (int num2 = 0; num2 < list_0.Count; num2++)
                {
                    IDrawObject drawObject = list_0[num2];
                    if (drawObject != null && (!bool_0 || !drawObject.ShapeParam.IsGeneratedObject()))
                    {
                        bool flag = false;
                        if (drawObject.ObjectType == CommonEnums.eShape.Arc)
                        {
                            flag = ArcHelper.IsConvexArc(drawObject as ArcTool, closeShapeTool_0);
                        }
                        else if (drawObject.ObjectType == CommonEnums.eShape.Curve)
                        {
                            flag = ArcHelper.IsConvexCurve(drawObject as CurveTool, closeShapeTool_0);
                        }
                        if (flag)
                        {
                            num = num2;
                            break;
                        }
                    }
                }
                if (num < 0)
                {
                    return list_0;
                }
                return ShapeHelper.ReOrderShapes(num, list_0);
            }
            return list_0;
        }

        public static List<IDrawObject> ArrangeDrawingObjectsAccordingToLongestLine(List<IDrawObject> list_0, bool bool_0 = true)
        {
            if (list_0.IsNullOrEmpty())
            {
                return list_0;
            }
            if (!list_0.Exists((IDrawObject idrawObject_0) => idrawObject_0.ObjectType == CommonEnums.eShape.Line))
            {
                return list_0;
            }
            double num = -1.0;
            int num2 = -1;
            for (int num3 = 0; num3 < list_0.Count; num3++)
            {
                IDrawObject drawObject = list_0[num3];
                if (drawObject != null && drawObject.ObjectType == CommonEnums.eShape.Line && (!bool_0 || !drawObject.ShapeParam.IsGeneratedObject()))
                {
                    double length = (drawObject.ShapeParam as LineParameter).Length;
                    if (length.GreaterThanInP4(num))
                    {
                        num2 = num3;
                        num = length;
                    }
                }
            }
            if (!(num < 0.0) && num2 >= 0)
            {
                return ShapeHelper.ReOrderShapes(num2, list_0);
            }
            return list_0;
        }

    }
}
