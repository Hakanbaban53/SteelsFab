using SteelsFab.CadCam.Shared.Core;
using System;
using System.Collections.Generic;

namespace SteelsFab.CadCam.Shared.RotatingCalipers
{
    internal class CCOMBB
    {
        private List<UnitPoint>? points;

        private double value;

        private List<UnitPoint>? otherPoints;

        private readonly int number = 15;

        public static UnitPoint IntersectLines(UnitPoint firstUnitPoint, UnitPoint secondUnitPoint, UnitPoint thirdUnitPoint, UnitPoint fourthUnitPoint)
        {
            double num = (secondUnitPoint.XWhole * fourthUnitPoint.YWhole) - (secondUnitPoint.YWhole * fourthUnitPoint.XWhole);
            double deltaX = thirdUnitPoint.XWhole - firstUnitPoint.XWhole;
            double deltaY = thirdUnitPoint.YWhole - firstUnitPoint.YWhole;
            double ratio = ((deltaX * fourthUnitPoint.YWhole) - (deltaY * fourthUnitPoint.XWhole)) / num;
            return new UnitPoint(firstUnitPoint.XWhole + (ratio * secondUnitPoint.XWhole), firstUnitPoint.YWhole + (ratio * secondUnitPoint.YWhole));
        }

        public List<UnitPoint> CalcOmbb(IReadOnlyList<UnitPoint> unitPoints)
        {
            value = double.MaxValue;
            points = [];
            otherPoints = [];
            ArgumentNullException.ThrowIfNull(unitPoints);
            for (int i = 0; i < unitPoints.Count; i++)
            {
                otherPoints.Add(unitPoints[(i + 1) % unitPoints.Count].Difference(unitPoints[i]));
                otherPoints[i] = otherPoints[i].Normalize();
            }
            UnitPoint unitPoint = new(double.PositiveInfinity, double.PositiveInfinity);
            UnitPoint otherUnitPoint = new(double.NegativeInfinity, double.NegativeInfinity);
            int num = 0;
            int bottomIndex = 0;
            int rightIndex = 0;
            int topIndex = 0;
            for (int j = 0; j < unitPoints.Count; j++)
            {
                UnitPoint thirdUnitPoint = unitPoints[j];
                if (thirdUnitPoint.XWhole < unitPoint.XWhole)
                {
                    unitPoint.XWhole = thirdUnitPoint.XWhole;
                    num = j;
                }
                if (thirdUnitPoint.XWhole > otherUnitPoint.XWhole)
                {
                    otherUnitPoint.XWhole = thirdUnitPoint.XWhole;
                    bottomIndex = j;
                }
                if (thirdUnitPoint.YWhole < unitPoint.YWhole)
                {
                    unitPoint.YWhole = thirdUnitPoint.YWhole;
                    topIndex = j;
                }
                if (thirdUnitPoint.YWhole > otherUnitPoint.YWhole)
                {
                    otherUnitPoint.YWhole = thirdUnitPoint.YWhole;
                    rightIndex = j;
                }
            }
            UnitPoint downDirection = new(0.0, -1.0);
            UnitPoint upDirection = new(0.0, 1.0);
            UnitPoint fourthUnitPoint = new(-1.0, 0.0);
            UnitPoint secondUnitPoint = new(1.0, 0.0);
            double[] array = new double[4];
            for (int k = 0; k < unitPoints.Count; k++)
            {
                UnitPoint leftmostVertex = otherPoints[num];
                UnitPoint rightmostVertex = otherPoints[bottomIndex];
                UnitPoint lowestVertex = otherPoints[rightIndex];
                UnitPoint highestVertex = otherPoints[topIndex];
                array[0] = Math.Acos(Math.Round((downDirection.XWhole * leftmostVertex.XWhole) + (downDirection.YWhole * leftmostVertex.YWhole), number));
                array[1] = Math.Acos(Math.Round((upDirection.XWhole * rightmostVertex.XWhole) + (upDirection.YWhole * rightmostVertex.YWhole), number));
                array[2] = Math.Acos(Math.Round((fourthUnitPoint.XWhole * lowestVertex.XWhole) + (fourthUnitPoint.YWhole * lowestVertex.YWhole), number));
                array[3] = Math.Acos(Math.Round((secondUnitPoint.XWhole * highestVertex.XWhole) + (secondUnitPoint.YWhole * highestVertex.YWhole), number));
                double smallestAngle = array[0];
                if (double.IsNaN(smallestAngle))
                {
                    AddBoundingBoxCandidate(unitPoints[num], downDirection, unitPoints[bottomIndex], upDirection, unitPoints[rightIndex], fourthUnitPoint, unitPoints[topIndex], secondUnitPoint);
                    continue;
                }
                int smallestSide = 0;
                int angleIndex = 1;
                while (true)
                {
                    if (angleIndex < array.Length)
                    {
                        double candidateAngle = array[angleIndex];
                        if (!double.IsNaN(candidateAngle))
                        {
                            if (candidateAngle < smallestAngle)
                            {
                                smallestAngle = candidateAngle;
                                smallestSide = angleIndex;
                            }
                            angleIndex++;
                            continue;
                        }

                        break;
                    }
                    switch (smallestSide)
                    {
                        case 0:
                            downDirection = otherPoints[num].Clone();
                            upDirection = downDirection.Clone();
                            upDirection.Negate();
                            fourthUnitPoint = downDirection.Orthogonal();
                            secondUnitPoint = fourthUnitPoint.Clone();
                            secondUnitPoint.Negate();
                            num = (num + 1) % unitPoints.Count;
                            break;
                        case 1:
                            upDirection = otherPoints[bottomIndex].Clone();
                            downDirection = upDirection.Clone();
                            downDirection.Negate();
                            fourthUnitPoint = downDirection.Orthogonal();
                            secondUnitPoint = fourthUnitPoint.Clone();
                            secondUnitPoint.Negate();
                            bottomIndex = (bottomIndex + 1) % unitPoints.Count;
                            break;
                        case 2:
                            fourthUnitPoint = otherPoints[rightIndex].Clone();
                            secondUnitPoint = fourthUnitPoint.Clone();
                            secondUnitPoint.Negate();
                            downDirection = secondUnitPoint.Orthogonal();
                            upDirection = downDirection.Clone();
                            upDirection.Negate();
                            rightIndex = (rightIndex + 1) % unitPoints.Count;
                            break;
                        case 3:
                            secondUnitPoint = otherPoints[topIndex].Clone();
                            fourthUnitPoint = secondUnitPoint.Clone();
                            fourthUnitPoint.Negate();
                            downDirection = secondUnitPoint.Orthogonal();
                            upDirection = downDirection.Clone();
                            upDirection.Negate();
                            topIndex = (topIndex + 1) % unitPoints.Count;
                            break;
                        default:
                            break;
                    }
                    break;
                }
                AddBoundingBoxCandidate(unitPoints[num], downDirection, unitPoints[bottomIndex], upDirection, unitPoints[rightIndex], fourthUnitPoint, unitPoints[topIndex], secondUnitPoint);
            }
            return points;
        }

        private void AddBoundingBoxCandidate(UnitPoint otherFirstUnitPoint, UnitPoint otherSecondUnitPoint, UnitPoint secondFirstUnitPoint, UnitPoint secondSecondUnitPoint, UnitPoint thirdUnitPoint, UnitPoint fourthUnitPoint, UnitPoint firstUnitPoint, UnitPoint secondUnitPoint)
        {
            UnitPoint item = IntersectLines(otherFirstUnitPoint, otherSecondUnitPoint, thirdUnitPoint, fourthUnitPoint);
            UnitPoint unitPoint = IntersectLines(secondFirstUnitPoint, secondSecondUnitPoint, thirdUnitPoint, fourthUnitPoint);
            UnitPoint otherUnitPoint = IntersectLines(firstUnitPoint, secondUnitPoint, otherFirstUnitPoint, otherSecondUnitPoint);
            UnitPoint thirdCorner = IntersectLines(firstUnitPoint, secondUnitPoint, secondFirstUnitPoint, secondSecondUnitPoint);
            double num = item.Distance(unitPoint);
            double distance = item.Distance(otherUnitPoint);
            double candidateArea = num * distance;
            if (candidateArea < value)
            {
                points = [item, otherUnitPoint, thirdCorner, unitPoint];
                value = candidateArea;
            }
        }
    }
}
