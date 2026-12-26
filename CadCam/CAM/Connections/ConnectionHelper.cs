using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System;
using System.Collections.Generic;
using System.Linq;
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
            private UnitPoint unitPoint;

            public int Index { get; set; }

            public double Double_0 { get; set; }

            public Enum13 Enum13_0 { get; set; }

            public required IDrawObject IDrawObject_0 { get; set; }

            public UnitPoint UnitPoint_0
            {
                get => unitPoint;
                set => unitPoint = value;
            }
        }

        public static IReadOnlyList<List<IDrawObject>> GetConnectedObjectsCollection(double tolerance, List<IDrawObject> segments)
        {
            ArgumentNullException.ThrowIfNull(segments);
            IDrawObject? drawObject = null;
            StartPointEndPointPair? startPointEndPointPair = null;
            List<IDrawObject> list = [];
            List<List<IDrawObject>> drawObjects = [];
            List<StartPointEndPointPair?> startPointEdnPointPairCollection = ShapeHelper.GetStartPointEdnPointPairCollection(segments);
            List<UnitPoint> unitPoints = [];
            while (segments.Count > 0)
            {
                if (drawObject == null)
                {
                    drawObject = segments[0];
                    startPointEndPointPair = startPointEdnPointPairCollection[0];
                    segments.RemoveAt(0);
                    startPointEdnPointPairCollection.RemoveAt(0);
                    list.Add(drawObject);
                }
                ConnectionCandidate? @class = Smethod0(tolerance, startPointEndPointPair, startPointEdnPointPairCollection, segments, unitPoints);
                if (@class == null || startPointEdnPointPairCollection[@class.Index] is not { } connectedEndpoints)
                {
                    drawObject = null;
                    startPointEndPointPair = null;
                    drawObjects.Add(list);
                    list = [];
                    continue;
                }
                drawObject = @class.IDrawObject_0;
                startPointEndPointPair = connectedEndpoints;
                segments.RemoveAt(@class.Index);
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
                unitPoints.Add(@class.UnitPoint_0);
            }
            if (!list.IsNullOrEmpty())
            {
                drawObjects.Add(list);
            }
            return drawObjects;
        }

        private static ConnectionCandidate? Smethod0(double tolerance, StartPointEndPointPair? startPointEndPointPair, List<StartPointEndPointPair?> startPointEndPointPairs, List<IDrawObject> drawObjects, List<UnitPoint> unitPoints)
        {
            if (startPointEndPointPair == null || drawObjects.Count == 0)
            {
                return null;
            }
            int count = drawObjects.Count;
            ConnectionCandidate?[] connectionCandidates = new ConnectionCandidate?[count];
            _ = Parallel.For(0, count, index =>
            {
                if (startPointEndPointPairs[index] is { } candidateEndpoints)
                {
                    connectionCandidates[index] = Smethod3(index, tolerance, startPointEndPointPair, candidateEndpoints, drawObjects[index]);
                }
            });
            return !Smethod2(connectionCandidates, unitPoints) ? null : Smethod4(connectionCandidates);
        }

        private static bool Smethod2(ConnectionCandidate?[] connectionCandidates, List<UnitPoint> unitPoints)
        {
            if (unitPoints.IsNullOrEmpty())
            {
                return true;
            }
            int num = 0;
            while (true)
            {
                if (num < connectionCandidates.Length)
                {
                    ConnectionCandidate? connectionCandidate = connectionCandidates[num];
                    if (connectionCandidate != null && unitPoints.Any(unitPoint => unitPoint.EqualsInPrecision4(connectionCandidate.UnitPoint_0)))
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

        private static ConnectionCandidate? Smethod3(int index, double arrangeTolerance, StartPointEndPointPair firstStartPointEndPointPair, StartPointEndPointPair secondStartPointEndPointPair, IDrawObject drawObject)
        {
            UnitPoint startPoint = firstStartPointEndPointPair.StartPoint;
            UnitPoint endPoint = firstStartPointEndPointPair.EndPoint;
            UnitPoint startPoint2 = secondStartPointEndPointPair.StartPoint;
            UnitPoint endPoint2 = secondStartPointEndPointPair.EndPoint;
            double naN = double.NaN;
            bool flag = endPoint.IsConnected(startPoint2, arrangeTolerance, ref naN);
            double naN2 = double.NaN;
            bool flag2 = endPoint.IsConnected(endPoint2, arrangeTolerance, ref naN2);
            double naN3 = double.NaN;
            bool flag3 = startPoint.IsConnected(endPoint2, arrangeTolerance, ref naN3);
            double naN4 = double.NaN;
            bool flag4 = startPoint.IsConnected(startPoint2, arrangeTolerance, ref naN4);
            double num = double.MaxValue;
            Enum13 enum13 = 0;
            UnitPoint point4 = UnitPoint.Null;
            if (flag)
            {
                num = naN;
                point4 = endPoint;
            }
            if (flag2)
            {
                if (num > naN2)
                {
                    num = naN2;
                    enum13 = (Enum13)2;
                }
                point4 = endPoint;
            }
            if (flag3)
            {
                if (num > naN3)
                {
                    num = naN3;
                    enum13 = (Enum13)1;
                }
                point4 = startPoint;
            }
            if (flag4)
            {
                if (num > naN4)
                {
                    num = naN4;
                    enum13 = (Enum13)3;
                }
                point4 = startPoint;
            }
            if (num == double.MaxValue)
            {
                return null;
            }
            ConnectionCandidate @class = new()
            {
                Index = index,
                Double_0 = num,
                Enum13_0 = enum13,
                IDrawObject_0 = drawObject,
                UnitPoint_0 = point4
            };
            return @class;
        }

        private static ConnectionCandidate? Smethod4(ConnectionCandidate?[] connectionCandidates)
        {
            ConnectionCandidate? @class = null;
            foreach (ConnectionCandidate? class2 in connectionCandidates)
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
