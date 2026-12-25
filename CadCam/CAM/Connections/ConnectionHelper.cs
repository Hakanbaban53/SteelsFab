using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace SteelsFab.CadCam.CAM.Connections
{
    internal static class ConnectionHelper
    {
        private enum Enum13
        {

        }

        private sealed class ConnectionCandidate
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
            public double Double_0
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            public Enum13 Enum13_0
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            public required IDrawObject IDrawObject_0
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

        public static IReadOnlyList<List<IDrawObject>> GetConnectedObjectsCollection(double double0, List<IDrawObject> list0)
        {
            ArgumentNullException.ThrowIfNull(list0);
            IDrawObject? drawObject = null;
            StartPointEndPointPair? startPointEndPointPair = null;
            List<IDrawObject> list = [];
            List<List<IDrawObject>> list2 = [];
            List<StartPointEndPointPair?> startPointEdnPointPairCollection = ShapeHelper.GetStartPointEdnPointPairCollection(list0);
            List<UnitPoint> list3 = [];
            while (list0.Count > 0)
            {
                if (drawObject == null)
                {
                    drawObject = list0[0];
                    startPointEndPointPair = startPointEdnPointPairCollection[0];
                    list0.RemoveAt(0);
                    startPointEdnPointPairCollection.RemoveAt(0);
                    list.Add(drawObject);
                }
                ConnectionCandidate? @class = Smethod0(double0, startPointEndPointPair, startPointEdnPointPairCollection, list0, list3);
                if (@class == null || startPointEdnPointPairCollection[@class.Index] is not { } connectedEndpoints)
                {
                    drawObject = null;
                    startPointEndPointPair = null;
                    list2.Add(list);
                    list = [];
                    continue;
                }
                drawObject = @class.IDrawObject_0;
                startPointEndPointPair = connectedEndpoints;
                list0.RemoveAt(@class.Index);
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
                    default:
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

        private static ConnectionCandidate? Smethod0(double double_0, StartPointEndPointPair? startPointEndPointPair_0, List<StartPointEndPointPair?> list_0, List<IDrawObject> list_1, List<UnitPoint> list_2)
        {
            if (startPointEndPointPair_0 == null || list_1.Count == 0)
            {
                return null;
            }
            int count = list_1.Count;
            ConnectionCandidate?[] class1249_0 = new ConnectionCandidate?[count];
            _ = Parallel.For(0, count, int_0 =>
            {
                if (list_0[int_0] is { } candidateEndpoints)
                {
                    class1249_0[int_0] = Smethod3(int_0, double_0, startPointEndPointPair_0, candidateEndpoints, list_1[int_0]);
                }
            });
            return !Smethod2(class1249_0, list_2) ? null : Smethod4(class1249_0);
        }

        private static bool Smethod2(ConnectionCandidate?[] class1249_0, List<UnitPoint> list_0)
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
                    ConnectionCandidate? class1249_1 = class1249_0[num];
                    if (class1249_1 != null && list_0.Any(unitPoint_0 => unitPoint_0.EqualsInPrecision4(class1249_1.UnitPoint_0)))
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

        private static ConnectionCandidate? Smethod3(int int_0, double double_0, StartPointEndPointPair startPointEndPointPair_0, StartPointEndPointPair startPointEndPointPair_1, IDrawObject idrawObject_0)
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
            ConnectionCandidate @class = new()
            {
                Index = int_0,
                Double_0 = num,
                Enum13_0 = enum13_,
                IDrawObject_0 = idrawObject_0,
                UnitPoint_0 = unitPoint_
            };
            return @class;
        }

        private static ConnectionCandidate? Smethod4(ConnectionCandidate?[] class1249_0)
        {
            ConnectionCandidate? @class = null;
            foreach (ConnectionCandidate? class2 in class1249_0)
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
