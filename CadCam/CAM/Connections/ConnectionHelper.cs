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

            public double Num { get; set; }

            public Enum13 Enum132 { get; set; }

            public required IDrawObject DrawObject { get; set; }

            public UnitPoint Point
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
                ConnectionCandidate? @class = FindBestConnection(tolerance, startPointEndPointPair, startPointEdnPointPairCollection, segments, unitPoints);
                if (@class == null || startPointEdnPointPairCollection[@class.Index] is not { } connectedEndpoints)
                {
                    drawObject = null;
                    startPointEndPointPair = null;
                    drawObjects.Add(list);
                    list = [];
                    continue;
                }
                drawObject = @class.DrawObject;
                startPointEndPointPair = connectedEndpoints;
                segments.RemoveAt(@class.Index);
                startPointEdnPointPairCollection.RemoveAt(@class.Index);
                switch (@class.Enum132)
                {
                    case 0:
                        list.Add(@class.DrawObject);
                        break;
                    case (Enum13)1:
                        list.Insert(0, @class.DrawObject);
                        break;
                    case (Enum13)2:
                        @class.DrawObject.ShapeParam.ChangeParameterOrder();
                        list.Add(@class.DrawObject);
                        startPointEndPointPair.ChangeParameterOrder();
                        break;
                    case (Enum13)3:
                        @class.DrawObject.ShapeParam.ChangeParameterOrder();
                        list.Insert(0, @class.DrawObject);
                        startPointEndPointPair.ChangeParameterOrder();
                        break;
                    default:
                        break;
                }
                unitPoints.Add(@class.Point);
            }
            if (!list.IsNullOrEmpty())
            {
                drawObjects.Add(list);
            }
            return drawObjects;
        }

        private static ConnectionCandidate? FindBestConnection(double tolerance, StartPointEndPointPair? startPointEndPointPair, List<StartPointEndPointPair?> startPointEndPointPairs, List<IDrawObject> drawObjects, List<UnitPoint> unitPoints)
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
                    connectionCandidates[index] = CreateConnectionCandidate(index, tolerance, startPointEndPointPair, candidateEndpoints, drawObjects[index]);
                }
            });
            return !ContainsNoPriorityPoint(connectionCandidates, unitPoints) ? null : PickClosestCandidate(connectionCandidates);
        }

        private static bool ContainsNoPriorityPoint(ConnectionCandidate?[] connectionCandidates, List<UnitPoint> unitPoints)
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
                    if (connectionCandidate != null && unitPoints.Any(unitPoint => unitPoint.EqualsInPrecision4(connectionCandidate.Point)))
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

        private static ConnectionCandidate? CreateConnectionCandidate(int index, double arrangeTolerance, StartPointEndPointPair firstStartPointEndPointPair, StartPointEndPointPair secondStartPointEndPointPair, IDrawObject drawObject)
        {
            UnitPoint startPoint = firstStartPointEndPointPair.StartPoint;
            UnitPoint endPoint = firstStartPointEndPointPair.EndPoint;
            UnitPoint otherStartPoint = secondStartPointEndPointPair.StartPoint;
            UnitPoint otherEndPoint = secondStartPointEndPointPair.EndPoint;
            double naN = double.NaN;
            bool flag = endPoint.IsConnected(otherStartPoint, arrangeTolerance, ref naN);
            double otherNaN = double.NaN;
            bool isConnected = endPoint.IsConnected(otherEndPoint, arrangeTolerance, ref otherNaN);
            double secondNaN = double.NaN;
            bool meetsEnd = startPoint.IsConnected(otherEndPoint, arrangeTolerance, ref secondNaN);
            double thirdNaN = double.NaN;
            bool meetsStart = startPoint.IsConnected(otherStartPoint, arrangeTolerance, ref thirdNaN);
            double num = double.MaxValue;
            Enum13 otherEnum = 0;
            UnitPoint point = UnitPoint.Null;
            if (flag)
            {
                num = naN;
                point = endPoint;
            }
            if (isConnected)
            {
                if (num > otherNaN)
                {
                    num = otherNaN;
                    otherEnum = (Enum13)2;
                }
                point = endPoint;
            }
            if (meetsEnd)
            {
                if (num > secondNaN)
                {
                    num = secondNaN;
                    otherEnum = (Enum13)1;
                }
                point = startPoint;
            }
            if (meetsStart)
            {
                if (num > thirdNaN)
                {
                    num = thirdNaN;
                    otherEnum = (Enum13)3;
                }
                point = startPoint;
            }
            if (num == double.MaxValue)
            {
                return null;
            }
            ConnectionCandidate @class = new()
            {
                Index = index,
                Num = num,
                Enum132 = otherEnum,
                DrawObject = drawObject,
                Point = point
            };
            return @class;
        }

        private static ConnectionCandidate? PickClosestCandidate(ConnectionCandidate?[] connectionCandidates)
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
                    else if (@class.Num > class2.Num)
                    {
                        @class = class2;
                    }
                }
            }
            return @class;
        }
    }
}
