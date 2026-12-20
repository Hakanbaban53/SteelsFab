using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using SteelsCAM.CadCam.ShapeHelpers;

namespace SteelsCAM.CadCam
{
    public class ConnectionHelper
    {
        private enum Enum13
        {

        }

        private class Class1249
        {
            [CompilerGenerated]
            private int int_0;

            [CompilerGenerated]
            private double double_0;

            [CompilerGenerated]
            private Enum13 enum13_0;

            [CompilerGenerated]
            private IDrawObject idrawObject_0;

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

            public Enum13 Enum13_0
            {
                [CompilerGenerated]
                get
                {
                    return enum13_0;
                }
                [CompilerGenerated]
                set
                {
                    enum13_0 = value;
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

        public static List<List<IDrawObject>> GetConnectedObjectsCollection(double double_0, List<IDrawObject> list_0)
        {
            IDrawObject drawObject = null;
            StartPointEndPointPair startPointEndPointPair = null;
            List<IDrawObject> list = new();
            List<List<IDrawObject>> list2 = new();
            List<StartPointEndPointPair> startPointEdnPointPairCollection = ShapeHelper.GetStartPointEdnPointPairCollection(list_0);
            List<UnitPoint> list3 = new();
            while (list_0.Count > 0)
            {
                if (drawObject == null)
                {
                    drawObject = list_0[0];
                    startPointEndPointPair = startPointEdnPointPairCollection[0];
                    list_0.RemoveAt(0);
                    startPointEdnPointPairCollection.RemoveAt(0);
                    list.Add(drawObject);
                }
                Class1249 @class = smethod_0(double_0, startPointEndPointPair, startPointEdnPointPairCollection, list_0, list3);
                if (@class == null)
                {
                    drawObject = null;
                    startPointEndPointPair = null;
                    list2.Add(list);
                    list = new List<IDrawObject>();
                    continue;
                }
                drawObject = @class.IDrawObject_0;
                startPointEndPointPair = startPointEdnPointPairCollection[@class.Index];
                list_0.RemoveAt(@class.Index);
                startPointEdnPointPairCollection.RemoveAt(@class.Index);
                switch (@class.Enum13_0)
                {
                    case 0:
                        list.Add(@class.IDrawObject_0);
                        break;
                    case (Enum13)1:
                        list.Insert(0, @class.IDrawObject_0);
                        break;
                    case (Enum13)2:
                        @class.IDrawObject_0.ShapeParam.ChangeParameterOrder();
                        list.Add(@class.IDrawObject_0);
                        startPointEndPointPair.ChangeParameterOrder();
                        break;
                    case (Enum13)3:
                        @class.IDrawObject_0.ShapeParam.ChangeParameterOrder();
                        list.Insert(0, @class.IDrawObject_0);
                        startPointEndPointPair.ChangeParameterOrder();
                        break;
                }
                list3.Add(@class.UnitPoint_0);
            }
            if (!list.IsNullOrEmpty())
            {
                list2.Add(list);
            }
            return list2;
        }

        private static Class1249 smethod_0(double double_0, StartPointEndPointPair startPointEndPointPair_0, List<StartPointEndPointPair> list_0, List<IDrawObject> list_1, List<UnitPoint> list_2)
        {
            if (list_1.IsNullOrEmpty())
            {
                return null;
            }
            int count = list_1.Count;
            Class1249[] class1249_0 = new Class1249[count];
            Parallel.For(0, count, (int int_0, ParallelLoopState parallelLoopState_0) =>
            {
                IDrawObject idrawObject_ = list_1[int_0];
                StartPointEndPointPair startPointEndPointPair_1 = list_0[int_0];
                class1249_0[int_0] = smethod_3(int_0, double_0, startPointEndPointPair_0, startPointEndPointPair_1, idrawObject_);
            });
            if (!smethod_2(class1249_0, list_2))
            {
                return null;
            }
            return smethod_4(class1249_0);
        }

        private static bool smethod_2(Class1249[] class1249_0, List<UnitPoint> list_0)
        {
            if (list_0.IsNullOrEmpty())
            {
                return true;
            }
            int num = 0;
            while (true)
            {
                if (num < class1249_0.Length)
                {
                    Class1249 class1249_1 = class1249_0[num];
                    if (class1249_1 != null && list_0.Any((UnitPoint unitPoint_0) => unitPoint_0.EqualsInPrecision4(class1249_1.UnitPoint_0)))
                    {
                        break;
                    }
                    num++;
                    continue;
                }
                return true;
            }
            return false;
        }

        private static Class1249 smethod_3(int int_0, double double_0, StartPointEndPointPair startPointEndPointPair_0, StartPointEndPointPair startPointEndPointPair_1, IDrawObject idrawObject_0)
        {
            UnitPoint startPoint = startPointEndPointPair_0.StartPoint;
            UnitPoint endPoint = startPointEndPointPair_0.EndPoint;
            UnitPoint startPoint2 = startPointEndPointPair_1.StartPoint;
            UnitPoint endPoint2 = startPointEndPointPair_1.EndPoint;
            double double_1 = double.NaN;
            bool flag = endPoint.IsConnected(startPoint2, double_0, ref double_1);
            double double_2 = double.NaN;
            bool flag2 = endPoint.IsConnected(endPoint2, double_0, ref double_2);
            double double_3 = double.NaN;
            bool flag3 = startPoint.IsConnected(endPoint2, double_0, ref double_3);
            double double_4 = double.NaN;
            bool flag4 = startPoint.IsConnected(startPoint2, double_0, ref double_4);
            double num = double.MaxValue;
            Enum13 enum13_ = 0;
            UnitPoint unitPoint_ = UnitPoint.Null;
            if (flag)
            {
                num = double_1;
                unitPoint_ = endPoint;
            }
            if (flag2)
            {
                if (num > double_2)
                {
                    num = double_2;
                    enum13_ = (Enum13)2;
                }
                unitPoint_ = endPoint;
            }
            if (flag3)
            {
                if (num > double_3)
                {
                    num = double_3;
                    enum13_ = (Enum13)1;
                }
                unitPoint_ = startPoint;
            }
            if (flag4)
            {
                if (num > double_4)
                {
                    num = double_4;
                    enum13_ = (Enum13)3;
                }
                unitPoint_ = startPoint;
            }
            if (num == double.MaxValue)
            {
                return null;
            }
            Class1249 @class = new();
            @class.Index = int_0;
            @class.Double_0 = num;
            @class.Enum13_0 = enum13_;
            @class.IDrawObject_0 = idrawObject_0;
            @class.UnitPoint_0 = unitPoint_;
            return @class;
        }

        private static Class1249 smethod_4(Class1249[] class1249_0)
        {
            Class1249 @class = null;
            foreach (Class1249 class2 in class1249_0)
            {
                if (class2 != null)
                {
                    if (@class == null)
                    {
                        @class = class2;
                    }
                    else if (@class.Double_0 > class2.Double_0)
                    {
                        @class = class2;
                    }
                }
            }
            return @class;
        }
    }
}
