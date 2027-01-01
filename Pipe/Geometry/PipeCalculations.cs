using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using NetTopologySuite.Geometries;
using NetTopologySuite.Operation.OverlayNG;
using Region = NetTopologySuite.Geometries.Geometry;

namespace SteelsFab.Pipe.Geometry
{
    internal class PipeCalculations
    {
        public readonly record struct Branch(double Diameter, double Length, double Angle);

        // The branch next to the one being developed: its joint angle, the quarter of the circumference it touches when it is
        // the thinner one, and whether it is in the way at all.
        private readonly record struct Neighbour(double Diameter, double Angle, double FullAngle, double Quarter, bool Applies = true);

        private const double ToRadians = 0.0174532925;

        protected double Circumference;

        protected double PipeLength;

        protected double ToRadian = 0.0174532925;

        public double HA;

        public static void CalculateCylinder(double Diameter, double alength, ArrayList drwList, ArrayList objIdentifier)
        {
            int ix = drwList.Add(new Line(0.0, 0.0, 0.0, Math.PI * 2.0 * (Diameter / 2.0)));
            _ = objIdentifier.Add(new DrawingObject(2, ix));
            ix = drwList.Add(new Line(0.0, Math.PI * 2.0 * (Diameter / 2.0), 0.0 - alength, Math.PI * 2.0 * (Diameter / 2.0), 1));
            _ = objIdentifier.Add(new DrawingObject(2, ix));
            ix = drwList.Add(new Line(0.0 - alength, Math.PI * 2.0 * (Diameter / 2.0), 0.0 - alength, 0.0));
            _ = objIdentifier.Add(new DrawingObject(2, ix));
            ix = drwList.Add(new Line(0.0 - alength, 0.0, 0.0, 0.0, 1));
            _ = objIdentifier.Add(new DrawingObject(2, ix));
        }

        public void CalculatePipeOnFlatSurface(double Diameter, double clength, double Angle, ArrayList drwList, ArrayList objIdentifier, ArrayList otherDrwList, ArrayList otherObjIdentifier)
        {
            if (!double.IsFinite(Diameter) || Diameter <= 0 || !double.IsFinite(clength) || clength <= 0 ||
                !double.IsFinite(Angle) || Angle < 0 || Angle >= 90)
            {
                throw new ArgumentOutOfRangeException(nameof(Angle), "The flat-surface pipe angle must be in the range [0, 90) degrees.");
            }
            double num = Diameter / 2.0;
            double angleRadians = Angle * ToRadian;
            double stepDegrees;
            double startY = 0.0;
            double previousX = 0.0;
            double currentOffset;
            double arcX;
            double stepRadians;
            double endOffset = Angle == 0.0 ? 0.0 : Diameter * Math.Tan(angleRadians);
            double previousOffset = 0.0;
            int ix;
            for (stepDegrees = 0.0; stepDegrees <= 360.0; stepDegrees++)
            {
                stepRadians = stepDegrees * 0.0174532925;
                currentOffset = num * Math.Cos(stepRadians) / Math.Cos(Angle * 0.0174532925);
                arcX = num * Math.Sin(stepRadians);
                if (stepDegrees == 0.0)
                {
                    previousOffset = currentOffset;
                }
                if (stepDegrees != 0.0)
                {
                    ix = drwList.Add(new Line(previousX - num, startY + previousOffset, arcX - num, currentOffset + previousOffset, 0));
                    _ = objIdentifier.Add(new DrawingObject(2, ix));
                }
                previousX = arcX;
                startY = currentOffset;
            }
            startY = 0.0;
            ix = otherDrwList.Add(new Line(0.0, Math.PI * 2.0 * num, 0.0, 0.0));
            _ = otherObjIdentifier.Add(new DrawingObject(2, ix));
            ix = otherDrwList.Add(new Line(0.0, 0.0, 0.0 - clength + endOffset, 0.0, 1));
            _ = otherObjIdentifier.Add(new DrawingObject(2, ix));
            double curveScale = num * Math.Abs(Math.Tan(angleRadians));
            // Chord error for R*cos(theta)*tan(angle) is bounded by R*|tan(angle)|*h^2/8.
            // Keep the development within the 0.05 mm geometric budget used by this path.
            int sampleCount = curveScale == 0.0
                ? 1
                : Math.Max(1, (int)Math.Ceiling(2.0 * Math.PI / Math.Sqrt(8.0 * 0.05 / curveScale)));
            previousX = -num * Math.Tan(angleRadians);
            for (int sample = 1; sample <= sampleCount; sample++)
            {
                stepRadians = 2.0 * Math.PI * sample / sampleCount;
                currentOffset = -num * Math.Cos(stepRadians) * Math.Tan(angleRadians);
                ix = otherDrwList.Add(new Line(0.0 - previousX - (clength - (endOffset / 2.0)), startY,
                    0.0 - currentOffset - (clength - (endOffset / 2.0)), stepRadians * num, 0));
                _ = otherObjIdentifier.Add(new DrawingObject(2, ix));
                previousX = currentOffset;
                startY = stepRadians * num;
            }
            ix = otherDrwList.Add(new Line(0.0 - clength + endOffset, Math.PI * 2.0 * num, 0.0, Math.PI * 2.0 * num, 1));
            _ = otherObjIdentifier.Add(new DrawingObject(2, ix));
        }

        public void CalculateCone(double BuyukR, double R1, double H, ArrayList drwList, ArrayList objIdentifier)
        {
            double difference = BuyukR - R1;
            double slant = Math.Sqrt((difference * difference) + (H * H));
            double outerRadius = slant * BuyukR / difference;
            double innerRadius = slant * R1 / difference;
            double sweep = 2 * Math.PI * difference / slant;
            double start = (Math.PI - sweep) / 2;
            HA = Math.Atan2(H, difference) * 180 / Math.PI;

            const int segments = 360;
            (double X, double Y)[] outline = new (double X, double Y)[innerRadius == 0 ? segments + 2 : 2 * (segments + 1)];
            for (int i = 0; i <= segments; i++)
            {
                double angle = start + (sweep * i / segments);
                double x = Math.Cos(angle);
                double y = Math.Sin(angle);
                outline[i] = (outerRadius * x, outerRadius * y);
                if (innerRadius > 0)
                {
                    outline[outline.Length - 1 - i] = (innerRadius * x, innerRadius * y);
                }
            }

            for (int i = 0; i < outline.Length; i++)
            {
                (double X, double Y) = outline[i];
                (double X, double Y) to = outline[(i + 1) % outline.Length];
                int index = drwList.Add(new Line(X, Y, to.X, to.Y));
                _ = objIdentifier.Add(new DrawingObject(2, index));
            }
        }

        public void CalculateTwoPieceElbow(double Diameter, double Angle, double alength, double blength, ArrayList drwList, ArrayList objIdentifier, ArrayList otherDrwList, ArrayList otherObjIdentifier)
        {
            double num = Diameter / 2.0;
            double stepDegrees;
            double startY;
            double previousX;
            double currentOffset;
            double stepRadians;
            double arcStepLength = Math.PI * 2.0 * num / 360.0;
            Circumference = Math.PI * 2.0 * num;
            PipeLength = alength;
            Angle = 90.0 - (Angle / 2.0);
            double endOffset = Diameter / Math.Tan((90.0 - Angle) * 0.0174532925);
            startY = 0.0;
            previousX = 0.0;
            int ix = drwList.Add(new Line(0.0, Math.PI * 2.0 * num, 0.0, 0.0));
            _ = objIdentifier.Add(new DrawingObject(2, ix));
            ix = drwList.Add(new Line(0.0, 0.0, 0.0 - alength + endOffset, 0.0, 1));
            _ = objIdentifier.Add(new DrawingObject(2, ix));
            ix = otherDrwList.Add(new Line(0.0, Math.PI * 2.0 * num, 0.0, 0.0));
            _ = otherObjIdentifier.Add(new DrawingObject(2, ix));
            ix = otherDrwList.Add(new Line(0.0, 0.0, 0.0 - blength + endOffset, 0.0, 1));
            _ = otherObjIdentifier.Add(new DrawingObject(2, ix));
            for (stepDegrees = 0.0; stepDegrees <= 360.0; stepDegrees++)
            {
                stepRadians = stepDegrees * 0.0174532925;
                currentOffset = -1.0 * (num * Math.Cos(stepRadians)) * Math.Tan(Angle * 0.0174532925);
                if (stepDegrees != 0.0)
                {
                    ix = drwList.Add(new Line(0.0 - previousX - (alength - (endOffset / 2.0)), startY, 0.0 - currentOffset - (alength - (endOffset / 2.0)), stepDegrees * arcStepLength, 0));
                    _ = objIdentifier.Add(new DrawingObject(2, ix));
                    ix = otherDrwList.Add(new Line(0.0 - previousX - (blength - (endOffset / 2.0)), startY, 0.0 - currentOffset - (blength - (endOffset / 2.0)), stepDegrees * arcStepLength, 0));
                    _ = otherObjIdentifier.Add(new DrawingObject(2, ix));
                }
                previousX = currentOffset;
                startY = stepDegrees * arcStepLength;
            }
            ix = drwList.Add(new Line(0.0 - alength + endOffset, Math.PI * 2.0 * num, 0.0, Math.PI * 2.0 * num, 1));
            _ = objIdentifier.Add(new DrawingObject(2, ix));
            ix = otherDrwList.Add(new Line(0.0 - blength + endOffset, Math.PI * 2.0 * num, 0.0, Math.PI * 2.0 * num, 1));
            _ = otherObjIdentifier.Add(new DrawingObject(2, ix));
        }

        public static void CalculateMultiPieceElbow(double Diameter, double Angle, double ParcaSayisi, double dlength, double elength, double rlength, ArrayList drwList, ArrayList objIdentifier, ArrayList otherDrwList, ArrayList otherObjIdentifier, ArrayList secondDrwList, ArrayList secondObjIdentifier)
        {
            double num = Diameter / 2.0;
            double stepDegrees;
            double startY;
            double previousX;
            double currentOffset;
            double stepRadians;
            double arcStepLength = Math.PI * 2.0 * num / 360.0;
            Angle /= (ParcaSayisi * 2.0) + 2.0;
            double endSegmentLength = dlength;
            double middleSegmentLength = elength;
            rlength = (rlength + num) * Math.Sin(Angle * 0.0174532925);
            double cutOffset = Diameter / Math.Tan((90.0 - Angle) * 0.0174532925);
            startY = 0.0;
            previousX = 0.0;
            int ix = drwList.Add(new Line(0.0, Math.PI * 2.0 * num, 0.0, 0.0));
            _ = objIdentifier.Add(new DrawingObject(2, ix));
            ix = drwList.Add(new Line(0.0, 0.0, 0.0 - endSegmentLength + cutOffset, 0.0, 0));
            _ = objIdentifier.Add(new DrawingObject(2, ix));
            ix = secondDrwList.Add(new Line(0.0, Math.PI * 2.0 * num, 0.0, 0.0));
            _ = secondObjIdentifier.Add(new DrawingObject(2, ix));
            ix = secondDrwList.Add(new Line(0.0, 0.0, 0.0 - middleSegmentLength + cutOffset, 0.0, 0));
            _ = secondObjIdentifier.Add(new DrawingObject(2, ix));
            for (stepDegrees = 0.0; stepDegrees <= 360.0; stepDegrees++)
            {
                stepRadians = stepDegrees * 0.0174532925;
                currentOffset = num * Math.Cos(stepRadians) * Math.Tan(Angle * 0.0174532925);
                if (stepDegrees != 0.0)
                {
                    ix = otherDrwList.Add(new Line(0.0 - previousX - (cutOffset / 2.0), startY, 0.0 - currentOffset - (cutOffset / 2.0), stepDegrees * arcStepLength, 0));
                    _ = otherObjIdentifier.Add(new DrawingObject(2, ix));
                }
                previousX = currentOffset;
                startY = stepDegrees * arcStepLength;
            }
            ix = otherDrwList.Add(new Line(0.0 - cutOffset, Math.PI * 2.0 * num, ((0.0 - rlength) * 2.0) + cutOffset, Math.PI * 2.0 * num, 0));
            _ = otherObjIdentifier.Add(new DrawingObject(2, ix));
            startY = 0.0;
            previousX = 0.0;
            for (stepDegrees = 0.0; stepDegrees <= 360.0; stepDegrees++)
            {
                stepRadians = stepDegrees * 0.0174532925;
                currentOffset = -1.0 * (num * Math.Cos(stepRadians)) * Math.Tan(Angle * 0.0174532925);
                if (stepDegrees != 0.0)
                {
                    ix = drwList.Add(new Line(0.0 - previousX - (endSegmentLength - (cutOffset / 2.0)), startY, 0.0 - currentOffset - (endSegmentLength - (cutOffset / 2.0)), stepDegrees * arcStepLength, 0));
                    _ = objIdentifier.Add(new DrawingObject(2, ix));
                    ix = otherDrwList.Add(new Line(0.0 - previousX - ((rlength * 2.0) - (cutOffset / 2.0)), startY, 0.0 - currentOffset - ((rlength * 2.0) - (cutOffset / 2.0)), stepDegrees * arcStepLength, 0));
                    _ = otherObjIdentifier.Add(new DrawingObject(2, ix));
                    ix = secondDrwList.Add(new Line(0.0 - previousX - (middleSegmentLength - (cutOffset / 2.0)), startY, 0.0 - currentOffset - (middleSegmentLength - (cutOffset / 2.0)), stepDegrees * arcStepLength, 0));
                    _ = secondObjIdentifier.Add(new DrawingObject(2, ix));
                }
                previousX = currentOffset;
                startY = stepDegrees * arcStepLength;
            }
            ix = drwList.Add(new Line(0.0 - endSegmentLength + cutOffset, Math.PI * 2.0 * num, 0.0, Math.PI * 2.0 * num, 0));
            _ = objIdentifier.Add(new DrawingObject(2, ix));
            ix = otherDrwList.Add(new Line(((0.0 - rlength) * 2.0) + cutOffset, 0.0, 0.0 - cutOffset, 0.0, 0));
            _ = otherObjIdentifier.Add(new DrawingObject(2, ix));
            ix = secondDrwList.Add(new Line(0.0 - middleSegmentLength + cutOffset, Math.PI * 2.0 * num, 0.0, Math.PI * 2.0 * num, 0));
            _ = secondObjIdentifier.Add(new DrawingObject(2, ix));
        }

        public static void CalculateYConnection(double Diameter, double Blength, double Clength, double Dlength, double EAngle, double FAngle, ArrayList drwList, ArrayList objIdentifier, ArrayList otherDrwList, ArrayList otherObjIdentifier, ArrayList secondDrwList, ArrayList secondObjIdentifier)
        {
            double num = Diameter / 2.0;
            double stepDegrees;
            double startY;
            double previousX;
            double secondPreviousX = 0.0;
            double thirdPreviousX = 0.0;
            double firstOffset;
            double secondOffset;
            double thirdOffset;
            double stepRadians;
            double arcStepLength = Math.PI * 2.0 * num / 360.0;
            double firstCutAngle;
            double secondCutAngle;
            double thirdCutAngle;
            firstCutAngle = 90.0 - (FAngle / 2.0);
            secondCutAngle = 90.0 - (EAngle / 2.0);
            thirdCutAngle = 90.0 - ((360.0 - (EAngle + FAngle)) / 2.0);
            double firstCutDepth = Diameter / Math.Tan((90.0 - firstCutAngle) * 0.0174532925);
            double secondCutDepth = Diameter / Math.Tan((90.0 - secondCutAngle) * 0.0174532925);
            double thirdCutDepth = Diameter / Math.Tan((90.0 - thirdCutAngle) * 0.0174532925);
            startY = 0.0;
            previousX = 0.0;
            int ix = drwList.Add(new Line(0.0, Math.PI * 2.0 * num, 0.0, 0.0));
            _ = objIdentifier.Add(new DrawingObject(2, ix));
            ix = drwList.Add(new Line(0.0, 0.0, 0.0 - Blength + (firstCutDepth / 2.0), 0.0, 1));
            _ = objIdentifier.Add(new DrawingObject(2, ix));
            ix = otherDrwList.Add(new Line(0.0, Math.PI * 2.0 * num, 0.0, 0.0));
            _ = otherObjIdentifier.Add(new DrawingObject(2, ix));
            ix = otherDrwList.Add(new Line(0.0, 0.0, 0.0 - Dlength + (thirdCutDepth / 2.0), 0.0, 1));
            _ = otherObjIdentifier.Add(new DrawingObject(2, ix));
            ix = secondDrwList.Add(new Line(0.0, Math.PI * 2.0 * num, 0.0, 0.0));
            _ = secondObjIdentifier.Add(new DrawingObject(2, ix));
            ix = secondDrwList.Add(new Line(0.0, 0.0, 0.0 - Clength + (secondCutDepth / 2.0), 0.0, 1));
            _ = secondObjIdentifier.Add(new DrawingObject(2, ix));
            for (stepDegrees = 0.0; stepDegrees <= 360.0; stepDegrees++)
            {
                stepRadians = stepDegrees * 0.0174532925;
                if (stepDegrees is < 90.0 or > 270.0)
                {
                    firstOffset = -1.0 * (num * Math.Cos(stepRadians)) * Math.Tan(firstCutAngle * 0.0174532925);
                    secondOffset = -1.0 * (num * Math.Cos(stepRadians)) * Math.Tan(secondCutAngle * 0.0174532925);
                    thirdOffset = -1.0 * (num * Math.Cos(stepRadians)) * Math.Tan(thirdCutAngle * 0.0174532925);
                    if (stepDegrees != 0.0)
                    {
                        ix = drwList.Add(new Line(0.0 - previousX - Blength, startY, 0.0 - firstOffset - Blength, stepDegrees * arcStepLength, 0));
                        _ = objIdentifier.Add(new DrawingObject(2, ix));
                        ix = otherDrwList.Add(new Line(0.0 - thirdPreviousX - Dlength, startY, 0.0 - thirdOffset - Dlength, stepDegrees * arcStepLength, 0));
                        _ = otherObjIdentifier.Add(new DrawingObject(2, ix));
                        ix = secondDrwList.Add(new Line(0.0 - secondPreviousX - Clength, startY, 0.0 - secondOffset - Clength, stepDegrees * arcStepLength, 0));
                        _ = secondObjIdentifier.Add(new DrawingObject(2, ix));
                    }
                }
                else
                {
                    firstOffset = num * Math.Cos(stepRadians) * Math.Tan(secondCutAngle * 0.0174532925);
                    secondOffset = num * Math.Cos(stepRadians) * Math.Tan(firstCutAngle * 0.0174532925);
                    thirdOffset = num * Math.Cos(stepRadians) * Math.Tan(thirdCutAngle * 0.0174532925);
                    ix = drwList.Add(new Line(0.0 - previousX - Blength, startY, 0.0 - firstOffset - Blength, stepDegrees * arcStepLength, 0));
                    _ = objIdentifier.Add(new DrawingObject(2, ix));
                    ix = otherDrwList.Add(new Line(0.0 - secondPreviousX - Dlength, startY, 0.0 - secondOffset - Dlength, stepDegrees * arcStepLength, 0));
                    _ = otherObjIdentifier.Add(new DrawingObject(2, ix));
                    ix = secondDrwList.Add(new Line(0.0 - thirdPreviousX - Clength, startY, 0.0 - thirdOffset - Clength, stepDegrees * arcStepLength, 0));
                    _ = secondObjIdentifier.Add(new DrawingObject(2, ix));
                }
                previousX = firstOffset;
                startY = stepDegrees * arcStepLength;
                secondPreviousX = secondOffset;
                thirdPreviousX = thirdOffset;
            }
            ix = drwList.Add(new Line(0.0 - Blength + (firstCutDepth / 2.0), Math.PI * 2.0 * num, 0.0, Math.PI * 2.0 * num, 1));
            _ = objIdentifier.Add(new DrawingObject(2, ix));
            ix = otherDrwList.Add(new Line(0.0 - Dlength + (thirdCutDepth / 2.0), Math.PI * 2.0 * num, 0.0, Math.PI * 2.0 * num, 1));
            _ = otherObjIdentifier.Add(new DrawingObject(2, ix));
            ix = secondDrwList.Add(new Line(0.0 - Clength + (secondCutDepth / 2.0), Math.PI * 2.0 * num, 0.0, Math.PI * 2.0 * num, 1));
            _ = secondObjIdentifier.Add(new DrawingObject(2, ix));
        }

        public void CalculateRightAngleConnection(double diameterA, double diameterB, double clength, double dlength, double hlength, double hassasiyet, ArrayList drwList, ArrayList objIdentifier, ArrayList otherDrwList, ArrayList otherObjIdentifier)
        {
            double num = 0.0;
            double complementAngle = 90.0;
            double mainRadius = diameterA / 2.0;
            double branchRadius = diameterB / 2.0;
            double arcPosition;
            double pipeLength;
            double startX = 0.0;
            double startY = 0.0;
            double degreesToRadians = 0.0174532925;
            complementAngle = 90.0 - complementAngle;
            double lateralOffset;
            _ = Math.Asin(num / mainRadius);
            double angleRadians = Math.Asin((num + branchRadius) / mainRadius);
            double arcEnd = Math.PI * 2.0 * mainRadius / 360.0 * (angleRadians * 180.0 / Math.PI);
            double startRadians = Math.Asin((branchRadius - num) / mainRadius);
            double arcStart = Math.PI * 2.0 * mainRadius / 360.0 * (startRadians * 180.0 / Math.PI);
            double chordOffset;
            double sectionDepth;
            double halfCircumference = Math.PI * mainRadius;
            double arcStep;
            arcStep = (!(branchRadius < 100.0)) ? 1.0 : ((arcStart + arcEnd) / (hassasiyet / 2.0));
            int ix;
            for (arcPosition = -1.0 * arcStart; arcPosition <= arcEnd; arcPosition += arcStep)
            {
                lateralOffset = (mainRadius * Math.Sin(arcPosition / mainRadius)) - num;
                sectionDepth = Math.Sqrt(Math.Abs((branchRadius * branchRadius) - (lateralOffset * lateralOffset)));
                pipeLength = (mainRadius * Math.Cos(arcPosition / mainRadius) * Math.Tan(complementAngle * degreesToRadians)) + (sectionDepth * (1.0 / Math.Cos(complementAngle * degreesToRadians)));
                if (arcPosition is > 0.0 and < 1.0)
                {
                    PipeLength = pipeLength;
                    Circumference = pipeLength;
                }
                if (arcPosition != -1.0 * arcStart)
                {
                    ix = drwList.Add(new Line(startX, startY, pipeLength - dlength, arcPosition + halfCircumference));
                    _ = objIdentifier.Add(new DrawingObject(2, ix));
                }
                startX = pipeLength - dlength;
                startY = arcPosition + halfCircumference;
            }
            for (arcPosition = 1.0 * arcEnd; arcPosition >= -1.0 * arcStart; arcPosition -= arcStep)
            {
                lateralOffset = (mainRadius * Math.Sin(arcPosition / mainRadius)) - num;
                sectionDepth = Math.Sqrt(Math.Abs((branchRadius * branchRadius) - (lateralOffset * lateralOffset)));
                pipeLength = (mainRadius * Math.Cos(arcPosition / mainRadius) * Math.Tan(complementAngle * degreesToRadians)) - (1.0 / Math.Cos(complementAngle * degreesToRadians) * sectionDepth);
                ix = drwList.Add(new Line(startX, startY, pipeLength - dlength, arcPosition + halfCircumference));
                _ = objIdentifier.Add(new DrawingObject(2, ix));
                startX = pipeLength - dlength;
                startY = arcPosition + halfCircumference;
            }
            arcPosition = -1.0 * arcStart;
            lateralOffset = (mainRadius * Math.Sin(arcPosition / mainRadius)) - num;
            sectionDepth = Math.Sqrt(Math.Abs((branchRadius * branchRadius) - (lateralOffset * lateralOffset)));
            pipeLength = (mainRadius * Math.Cos(arcPosition / mainRadius) * Math.Tan(complementAngle * degreesToRadians)) - (1.0 / Math.Cos(complementAngle * degreesToRadians) * sectionDepth);
            ix = drwList.Add(new Line(startX, startY, pipeLength - dlength, arcPosition + halfCircumference));
            _ = objIdentifier.Add(new DrawingObject(2, ix));
            ix = drwList.Add(new Line(0.0, 0.0, 0.0, Math.PI * 2.0 * mainRadius, 1));
            _ = objIdentifier.Add(new DrawingObject(2, ix));
            ix = drwList.Add(new Line(0.0, Math.PI * 2.0 * mainRadius, 0.0 - hlength - dlength, Math.PI * 2.0 * mainRadius, 1));
            _ = objIdentifier.Add(new DrawingObject(2, ix));
            ix = drwList.Add(new Line(0.0 - hlength - dlength, Math.PI * 2.0 * mainRadius, 0.0 - hlength - dlength, 0.0, 0));
            _ = objIdentifier.Add(new DrawingObject(2, ix));
            ix = drwList.Add(new Line(0.0 - hlength - dlength, 0.0, 0.0, 0.0, 1));
            _ = objIdentifier.Add(new DrawingObject(2, ix));
            pipeLength = 0.0;
            double branchCircumference = Math.PI * 2.0 * branchRadius;
            int roundedCircumference = (int)branchCircumference;
            double shiftedOffset;
            double minimumLength = 0.0;
            double initialLength = 0.0;
            double finalLength;
            arcStep = (!(branchRadius < 100.0)) ? 1.0 : ((0.0 + (Math.PI * num) + branchCircumference + (Math.PI * num)) / hassasiyet);
            for (arcPosition = 0.0 + (Math.PI * num); arcPosition <= branchCircumference + (Math.PI * num); arcPosition += arcStep)
            {
                shiftedOffset = (branchRadius * Math.Cos((arcPosition + ((branchCircumference + (Math.PI * num)) / 4.0)) / branchRadius)) - num;
                chordOffset = branchRadius * Math.Sin((arcPosition + ((branchCircumference + (Math.PI * num)) / 4.0)) / branchRadius);
                sectionDepth = Math.Sqrt((mainRadius * mainRadius) - (shiftedOffset * shiftedOffset));
                pipeLength = (chordOffset * Math.Tan(complementAngle * degreesToRadians)) + (1.0 / Math.Cos(complementAngle * degreesToRadians) * sectionDepth);
                if (arcPosition == 0.0 + (Math.PI * num))
                {
                    initialLength = minimumLength = pipeLength;
                }
                else if (pipeLength < minimumLength)
                {
                    minimumLength = pipeLength;
                }
            }
            finalLength = pipeLength;
            startY = 0.0;
            startX = 0.0;
            for (arcPosition = 0.0 + (Math.PI * num); arcPosition <= branchCircumference + (Math.PI * num); arcPosition += arcStep)
            {
                shiftedOffset = (branchRadius * Math.Cos((arcPosition + ((branchCircumference + (Math.PI * num)) / 4.0)) / branchRadius)) - num;
                chordOffset = branchRadius * Math.Sin((arcPosition + ((branchCircumference + (Math.PI * num)) / 4.0)) / branchRadius);
                sectionDepth = Math.Sqrt((mainRadius * mainRadius) - (shiftedOffset * shiftedOffset));
                pipeLength = (chordOffset * Math.Tan(complementAngle * degreesToRadians)) + (1.0 / Math.Cos(complementAngle * degreesToRadians) * sectionDepth);
                if (arcPosition == roundedCircumference / 4 * 3)
                {
                    Circumference = pipeLength;
                }
                if (arcPosition != 0.0 + (Math.PI * num))
                {
                    ix = otherDrwList.Add(new Line(startX, startY, 0.0 - pipeLength + minimumLength, arcPosition - (Math.PI * num)));
                    _ = otherObjIdentifier.Add(new DrawingObject(2, ix));
                }
                startY = arcPosition - (Math.PI * num);
                startX = 0.0 - pipeLength + minimumLength;
            }
            ix = otherDrwList.Add(new Line(0.0 - finalLength + minimumLength, Math.PI * 2.0 * branchRadius, 0.0 - clength + minimumLength, Math.PI * 2.0 * branchRadius, 1));
            _ = otherObjIdentifier.Add(new DrawingObject(2, ix));
            ix = otherDrwList.Add(new Line(0.0 - clength + minimumLength, Math.PI * 2.0 * branchRadius, 0.0 - clength + minimumLength, 0.0, 0));
            _ = otherObjIdentifier.Add(new DrawingObject(2, ix));
            ix = otherDrwList.Add(new Line(0.0 - clength + minimumLength, 0.0, 0.0 - initialLength + minimumLength, 0.0, 1));
            _ = otherObjIdentifier.Add(new DrawingObject(2, ix));
        }

        public void CalculateAngledOffsetConnection(double diameterA, double diameterB, double clength, double dlength, double hlength, double angle, double offset, double hassasiyet, ArrayList drwList, ArrayList objIdentifier, ArrayList otherDrwList, ArrayList otherObjIdentifier)
        {
            double num = diameterA / 2.0;
            double branchRadius = diameterB / 2.0;
            double arcPosition;
            double pipeLength;
            double startX = 0.0;
            double startY = 0.0;
            double degreesToRadians = 0.0174532925;
            angle = 90.0 - angle;
            double lateralOffset;
            _ = Math.Asin(offset / num);
            double angleRadians = Math.Asin((offset + branchRadius) / num);
            double arcEnd = Math.PI * 2.0 * num / 360.0 * (angleRadians * 180.0 / Math.PI);
            double startRadians = Math.Asin((branchRadius - offset) / num);
            double arcStart = Math.PI * 2.0 * num / 360.0 * (startRadians * 180.0 / Math.PI);
            double chordOffset;
            double sectionDepth;
            double halfCircumference = Math.PI * num;
            double arcStep;
            arcStep = (!(branchRadius < 100.0)) ? 1.0 : ((arcStart + arcEnd) / hassasiyet);
            int ix;
            for (arcPosition = -1.0 * arcStart; arcPosition <= arcEnd; arcPosition += arcStep)
            {
                lateralOffset = (num * Math.Sin(arcPosition / num)) - offset;
                sectionDepth = Math.Sqrt(Math.Abs((branchRadius * branchRadius) - (lateralOffset * lateralOffset)));
                pipeLength = (num * Math.Cos(arcPosition / num) * Math.Tan(angle * degreesToRadians)) + (sectionDepth * (1.0 / Math.Cos(angle * degreesToRadians)));
                if (arcPosition is > 0.0 and < 1.0)
                {
                    PipeLength = pipeLength;
                    Circumference = pipeLength;
                }
                if (arcPosition != -1.0 * arcStart)
                {
                    ix = drwList.Add(new Line(startX, startY, pipeLength - dlength, arcPosition + halfCircumference));
                    _ = objIdentifier.Add(new DrawingObject(2, ix));
                }
                startX = pipeLength - dlength;
                startY = arcPosition + halfCircumference;
            }
            for (arcPosition = 1.0 * arcEnd; arcPosition >= -1.0 * arcStart; arcPosition -= arcStep)
            {
                lateralOffset = (num * Math.Sin(arcPosition / num)) - offset;
                sectionDepth = Math.Sqrt(Math.Abs((branchRadius * branchRadius) - (lateralOffset * lateralOffset)));
                pipeLength = (num * Math.Cos(arcPosition / num) * Math.Tan(angle * degreesToRadians)) - (1.0 / Math.Cos(angle * degreesToRadians) * sectionDepth);
                ix = drwList.Add(new Line(startX, startY, pipeLength - dlength, arcPosition + halfCircumference));
                _ = objIdentifier.Add(new DrawingObject(2, ix));
                startX = pipeLength - dlength;
                startY = arcPosition + halfCircumference;
            }
            arcPosition = -1.0 * arcStart;
            lateralOffset = (num * Math.Sin(arcPosition / num)) - offset;
            sectionDepth = Math.Sqrt(Math.Abs((branchRadius * branchRadius) - (lateralOffset * lateralOffset)));
            pipeLength = (num * Math.Cos(arcPosition / num) * Math.Tan(angle * degreesToRadians)) - (1.0 / Math.Cos(angle * degreesToRadians) * sectionDepth);
            ix = drwList.Add(new Line(startX, startY, pipeLength - dlength, arcPosition + halfCircumference));
            _ = objIdentifier.Add(new DrawingObject(2, ix));
            ix = drwList.Add(new Line(0.0, 0.0, 0.0, Math.PI * 2.0 * num, 1));
            _ = objIdentifier.Add(new DrawingObject(2, ix));
            ix = drwList.Add(new Line(0.0, Math.PI * 2.0 * num, 0.0 - hlength - dlength, Math.PI * 2.0 * num, 1));
            _ = objIdentifier.Add(new DrawingObject(2, ix));
            ix = drwList.Add(new Line(0.0 - hlength - dlength, Math.PI * 2.0 * num, 0.0 - hlength - dlength, 0.0, 0));
            _ = objIdentifier.Add(new DrawingObject(2, ix));
            ix = drwList.Add(new Line(0.0 - hlength - dlength, 0.0, 0.0, 0.0, 1));
            _ = objIdentifier.Add(new DrawingObject(2, ix));
            pipeLength = 0.0;
            double branchCircumference = Math.PI * 2.0 * branchRadius;
            int roundedCircumference = (int)branchCircumference;
            double shiftedOffset;
            double minimumLength = 0.0;
            double initialLength = 0.0;
            double finalLength;
            arcStep = (!(branchRadius < 100.0)) ? 1.0 : ((0.0 + (Math.PI * offset) + branchCircumference + (Math.PI * offset)) / hassasiyet);
            for (arcPosition = 0.0 + (Math.PI * offset); arcPosition <= branchCircumference + (Math.PI * offset); arcPosition += arcStep)
            {
                shiftedOffset = (branchRadius * Math.Cos((arcPosition + ((branchCircumference + (Math.PI * offset)) / 4.0)) / branchRadius)) - offset;
                chordOffset = branchRadius * Math.Sin((arcPosition + ((branchCircumference + (Math.PI * offset)) / 4.0)) / branchRadius);
                sectionDepth = Math.Sqrt((num * num) - (shiftedOffset * shiftedOffset));
                pipeLength = (chordOffset * Math.Tan(angle * degreesToRadians)) + (1.0 / Math.Cos(angle * degreesToRadians) * sectionDepth);
                if (arcPosition == 0.0 + (Math.PI * offset))
                {
                    initialLength = minimumLength = pipeLength;
                }
                else if (pipeLength < minimumLength)
                {
                    minimumLength = pipeLength;
                }
            }
            finalLength = pipeLength;
            startY = 0.0;
            startX = 0.0;
            for (arcPosition = 0.0 + (Math.PI * offset); arcPosition <= branchCircumference + (Math.PI * offset); arcPosition += arcStep)
            {
                shiftedOffset = (branchRadius * Math.Cos((arcPosition + ((branchCircumference + (Math.PI * offset)) / 4.0)) / branchRadius)) - offset;
                chordOffset = branchRadius * Math.Sin((arcPosition + ((branchCircumference + (Math.PI * offset)) / 4.0)) / branchRadius);
                sectionDepth = Math.Sqrt((num * num) - (shiftedOffset * shiftedOffset));
                pipeLength = (chordOffset * Math.Tan(angle * degreesToRadians)) + (1.0 / Math.Cos(angle * degreesToRadians) * sectionDepth);
                if (arcPosition == roundedCircumference / 4 * 3)
                {
                    Circumference = pipeLength;
                }
                if (arcPosition != 0.0 + (Math.PI * offset))
                {
                    ix = otherDrwList.Add(new Line(startX, startY, 0.0 - pipeLength + minimumLength, arcPosition - (Math.PI * offset)));
                    _ = otherObjIdentifier.Add(new DrawingObject(2, ix));
                }
                startY = arcPosition - (Math.PI * offset);
                startX = 0.0 - pipeLength + minimumLength;
            }
            ix = otherDrwList.Add(new Line(0.0 - finalLength + minimumLength, Math.PI * 2.0 * branchRadius, 0.0 - clength + minimumLength, Math.PI * 2.0 * branchRadius, 1));
            _ = otherObjIdentifier.Add(new DrawingObject(2, ix));
            ix = otherDrwList.Add(new Line(0.0 - clength + minimumLength, Math.PI * 2.0 * branchRadius, 0.0 - clength + minimumLength, 0.0, 0));
            _ = otherObjIdentifier.Add(new DrawingObject(2, ix));
            ix = otherDrwList.Add(new Line(0.0 - clength + minimumLength, 0.0, 0.0 - initialLength + minimumLength, 0.0, 1));
            _ = otherObjIdentifier.Add(new DrawingObject(2, ix));
        }

        public static void CalculateVesselWithRadialBranches(double diameterA, double hlength, double hassasiyet, ArrayList PipesArray,
            ArrayList[] drwList, ArrayList[] objIdentifier)
        {
            double radius = diameterA * .5;
            RadialVesselCut[] cuts = [.. PipesArray.Cast<VesselRadialPipes>().Select(branch => new RadialVesselCut(radius, branch))];
            double seam = RadialVesselCut.SheetSeam(cuts);
            drwList[0] = [];
            objIdentifier[0] = [];
            for (int i = 0; i < cuts.Length; i++)
            {
                drwList[i + 1] = [];
                objIdentifier[i + 1] = [];
                cuts[i].Develop(seam, Math.Max(12, Math.Min(1440, (int)hassasiyet)),
                    drwList[0], objIdentifier[0], drwList[i + 1], objIdentifier[i + 1]);
            }

            double circumference = RadialVesselCut.Revolution * radius;
            RadialVesselCut.Add(drwList[0], objIdentifier[0], 0, 0, 0, circumference);
            RadialVesselCut.Add(drwList[0], objIdentifier[0], 0, circumference, -hlength, circumference, 1);
            RadialVesselCut.Add(drwList[0], objIdentifier[0], -hlength, circumference, -hlength, 0);
            RadialVesselCut.Add(drwList[0], objIdentifier[0], -hlength, 0, 0, 0, 1);
        }

        public void CalculateThreeBranchConnection(double diameterA, double diameterB, double thickness, double w1, double w2, double w3, double l1, double l2, double l3, double k1, double k2, ArrayList drwList, ArrayList objIdentifier, ArrayList otherDrwList, ArrayList otherObjIdentifier, ArrayList secondDrwList, ArrayList secondObjIdentifier, ArrayList thirdDrwList, ArrayList thirdObjIdentifier)
        {
            double num = diameterA / 2.0;
            double innerRadius = (diameterB / 2.0) - thickness;
            double branchRadius = diameterB / 2.0;
            w3 = 180.0 - w3;
            double firstComplement = 90.0 - w1;
            double secondComplement = 90.0 - w2;
            double thirdComplement = 90.0 - w3;
            double firstLength = 0.0;
            double firstOverlapLength;
            double secondLength = 0.0;
            double secondOverlapLength;
            double thirdLength = 0.0;
            double firstCutAngle = 90.0 - w1;
            double secondCutAngle = 90.0 - (w2 - w1);
            double thirdCutAngle = 90.0 - (w3 - w2);
            double arcStep;
            double endY;
            double circumference;
            double startX = 0.0;
            double startY = 0.0;
            double secondStartX;
            double thirdStartX;
            double degreesToRadians = 0.0174532925;
            double outerChord;
            double innerChord;
            double sectionDepth;
            double arcLimit = num * Math.Atan(branchRadius / num / Math.Sqrt(1.0 - (branchRadius / num * (branchRadius / num))));
            arcStep = (!(innerRadius < 100.0)) ? 1.0 : (arcLimit / 360.0);
            int ix;
            for (endY = -1.0 * arcLimit; endY <= arcLimit; endY += arcStep)
            {
                outerChord = num * Math.Sin(endY / num);
                sectionDepth = Math.Sqrt(Math.Abs((branchRadius * branchRadius) - (outerChord * outerChord)));
                circumference = (num * Math.Cos(endY / num) * Math.Tan(firstComplement * degreesToRadians)) + (1.0 / Math.Cos(firstComplement * degreesToRadians) * sectionDepth);
                if (endY != -1.0 * arcLimit)
                {
                    ix = drwList.Add(new Line(startX, startY, circumference - k1, endY + arcLimit));
                    _ = objIdentifier.Add(new DrawingObject(2, ix));
                }
                startX = circumference - k1;
                startY = endY + arcLimit;
            }
            for (endY = 1.0 * arcLimit; endY >= -1.0 * arcLimit; endY -= arcStep)
            {
                outerChord = num * Math.Sin(endY / num);
                sectionDepth = Math.Sqrt(Math.Abs((branchRadius * branchRadius) - (outerChord * outerChord)));
                circumference = (num * Math.Cos(endY / num) * Math.Tan(firstComplement * degreesToRadians)) - (1.0 / Math.Cos(firstComplement * degreesToRadians) * sectionDepth);
                ix = drwList.Add(new Line(startX, startY, circumference - k1, endY + arcLimit));
                _ = objIdentifier.Add(new DrawingObject(2, ix));
                startX = circumference - k1;
                startY = endY + arcLimit;
            }
            endY = -1.0 * arcLimit;
            outerChord = num * Math.Sin(endY / num);
            sectionDepth = Math.Sqrt(Math.Abs((branchRadius * branchRadius) - (outerChord * outerChord)));
            circumference = (num * Math.Cos(endY / num) * Math.Tan(firstComplement * degreesToRadians)) - (1.0 / Math.Cos(firstComplement * degreesToRadians) * sectionDepth);
            ix = drwList.Add(new Line(startX, startY, circumference - k1, endY + arcLimit));
            _ = objIdentifier.Add(new DrawingObject(2, ix));
            for (endY = -1.0 * arcLimit; endY <= arcLimit; endY += arcStep)
            {
                outerChord = num * Math.Sin(endY / num);
                sectionDepth = Math.Sqrt(Math.Abs((branchRadius * branchRadius) - (outerChord * outerChord)));
                circumference = (num * Math.Cos(endY / num) * Math.Tan(secondComplement * degreesToRadians)) + (1.0 / Math.Cos(secondComplement * degreesToRadians) * sectionDepth);
                if (endY != -1.0 * arcLimit)
                {
                    ix = drwList.Add(new Line(startX, startY, circumference - k1, endY + arcLimit, 2));
                    _ = objIdentifier.Add(new DrawingObject(2, ix));
                }
                startX = circumference - k1;
                startY = endY + arcLimit;
            }
            for (endY = 1.0 * arcLimit; endY >= -1.0 * arcLimit; endY -= arcStep)
            {
                outerChord = num * Math.Sin(endY / num);
                sectionDepth = Math.Sqrt(Math.Abs((branchRadius * branchRadius) - (outerChord * outerChord)));
                circumference = (num * Math.Cos(endY / num) * Math.Tan(secondComplement * degreesToRadians)) - (1.0 / Math.Cos(secondComplement * degreesToRadians) * sectionDepth);
                ix = drwList.Add(new Line(startX, startY, circumference - k1, endY + arcLimit, 2));
                _ = objIdentifier.Add(new DrawingObject(2, ix));
                startX = circumference - k1;
                startY = endY + arcLimit;
            }
            endY = -1.0 * arcLimit;
            outerChord = num * Math.Sin(endY / num);
            sectionDepth = Math.Sqrt(Math.Abs((branchRadius * branchRadius) - (outerChord * outerChord)));
            circumference = (num * Math.Cos(endY / num) * Math.Tan(secondComplement * degreesToRadians)) - (1.0 / Math.Cos(secondComplement * degreesToRadians) * sectionDepth);
            ix = drwList.Add(new Line(startX, startY, circumference - k1, endY + arcLimit, 2));
            _ = objIdentifier.Add(new DrawingObject(2, ix));
            for (endY = -1.0 * arcLimit; endY <= arcLimit; endY += arcStep)
            {
                outerChord = num * Math.Sin(endY / num);
                sectionDepth = Math.Sqrt(Math.Abs((branchRadius * branchRadius) - (outerChord * outerChord)));
                circumference = (num * Math.Cos(endY / num) * Math.Tan(thirdComplement * degreesToRadians)) + (1.0 / Math.Cos(thirdComplement * degreesToRadians) * sectionDepth);
                if (endY != -1.0 * arcLimit)
                {
                    ix = drwList.Add(new Line(startX, startY, circumference - k1, endY + arcLimit, 3));
                    _ = objIdentifier.Add(new DrawingObject(2, ix));
                }
                startX = circumference - k1;
                startY = endY + arcLimit;
            }
            for (endY = 1.0 * arcLimit; endY >= -1.0 * arcLimit; endY -= arcStep)
            {
                outerChord = num * Math.Sin(endY / num);
                sectionDepth = Math.Sqrt(Math.Abs((branchRadius * branchRadius) - (outerChord * outerChord)));
                circumference = (num * Math.Cos(endY / num) * Math.Tan(thirdComplement * degreesToRadians)) - (1.0 / Math.Cos(thirdComplement * degreesToRadians) * sectionDepth);
                ix = drwList.Add(new Line(startX, startY, circumference - k1, endY + arcLimit, 3));
                _ = objIdentifier.Add(new DrawingObject(2, ix));
                startX = circumference - k1;
                startY = endY + arcLimit;
            }
            endY = -1.0 * arcLimit;
            outerChord = num * Math.Sin(endY / num);
            sectionDepth = Math.Sqrt(Math.Abs((branchRadius * branchRadius) - (outerChord * outerChord)));
            circumference = (num * Math.Cos(endY / num) * Math.Tan(thirdComplement * degreesToRadians)) - (1.0 / Math.Cos(thirdComplement * degreesToRadians) * sectionDepth);
            ix = drwList.Add(new Line(startX, startY, circumference - k1, endY + arcLimit, 3));
            _ = objIdentifier.Add(new DrawingObject(2, ix));
            ix = drwList.Add(new Line(0.0, 0.0, 0.0, Math.PI * 2.0 * num, 1));
            _ = objIdentifier.Add(new DrawingObject(2, ix));
            ix = drwList.Add(new Line(0.0, Math.PI * 2.0 * num, 0.0 - k1 - k2, Math.PI * 2.0 * num, 1));
            _ = objIdentifier.Add(new DrawingObject(2, ix));
            ix = drwList.Add(new Line(0.0 - k1 - k2, Math.PI * 2.0 * num, 0.0 - k1 - k2, 0.0, 0));
            _ = objIdentifier.Add(new DrawingObject(2, ix));
            ix = drwList.Add(new Line(0.0 - k1 - k2, 0.0, 0.0, 0.0, 1));
            _ = objIdentifier.Add(new DrawingObject(2, ix));
            startY = 0.0;
            secondStartX = 0.0;
            thirdStartX = 0.0;
            startX = 0.0;
            circumference = 0.0;
            double firstMinimum = 0.0;
            double secondMinimum = 0.0;
            double thirdMinimum = 0.0;
            double firstInitial = 0.0;
            double secondInitial = 0.0;
            double thirdInitial = 0.0;
            double firstFinal;
            double secondFinal;
            double thirdFinal;
            double innerCircumference = Math.PI * 2.0 * innerRadius;
            int roundedCircumference = (int)innerCircumference;
            double shiftedOffset;
            double lengthDifference;
            arcStep = (!(innerRadius < 100.0)) ? 1.0 : (innerCircumference / 360.0);
            for (endY = 0.0; endY <= innerCircumference / 2.0; endY += arcStep)
            {
                shiftedOffset = innerRadius * Math.Cos(endY / innerRadius);
                innerChord = innerRadius * Math.Sin(endY / innerRadius);
                sectionDepth = Math.Sqrt((num * num) - (shiftedOffset * shiftedOffset));
                firstLength = (innerChord * Math.Tan(firstComplement * degreesToRadians)) + (1.0 / Math.Cos(firstComplement * degreesToRadians) * sectionDepth);
                secondLength = (innerChord * Math.Tan(secondComplement * degreesToRadians)) + (1.0 / Math.Cos(secondComplement * degreesToRadians) * sectionDepth);
                thirdLength = (innerChord * Math.Tan(thirdComplement * degreesToRadians)) + (1.0 / Math.Cos(thirdComplement * degreesToRadians) * sectionDepth);
                firstOverlapLength = (innerRadius * Math.Sin((endY + (Math.PI / 2.0)) / innerRadius) * Math.Tan(secondCutAngle * degreesToRadians)) + (1.0 / Math.Cos(secondCutAngle * degreesToRadians) * Math.Sqrt((innerRadius * innerRadius) - (innerRadius * Math.Cos((endY + (Math.PI / 2.0)) / innerRadius) * (innerRadius * Math.Cos((endY + (Math.PI / 2.0)) / innerRadius)))));
                secondOverlapLength = (innerRadius * Math.Sin((endY + (Math.PI / 2.0)) / innerRadius) * Math.Tan(thirdCutAngle * degreesToRadians)) + (1.0 / Math.Cos(thirdCutAngle * degreesToRadians) * Math.Sqrt((innerRadius * innerRadius) - (innerRadius * Math.Cos((endY + (Math.PI / 2.0)) / innerRadius) * (innerRadius * Math.Cos((endY + (Math.PI / 2.0)) / innerRadius)))));
                lengthDifference = secondLength - firstOverlapLength;
                if (lengthDifference <= 0.0)
                {
                    secondLength -= lengthDifference;
                }
                lengthDifference = thirdLength - secondOverlapLength;
                if (lengthDifference <= 0.0)
                {
                    thirdLength -= lengthDifference;
                }
                if (endY == 0.0)
                {
                    firstInitial = firstMinimum = firstLength;
                    secondInitial = secondMinimum = secondLength;
                    thirdInitial = thirdMinimum = thirdLength;
                    continue;
                }
                if (firstLength < firstMinimum)
                {
                    firstMinimum = firstLength;
                }
                if (secondLength < secondMinimum)
                {
                    secondMinimum = secondLength;
                }
                if (thirdLength < thirdMinimum)
                {
                    thirdMinimum = thirdLength;
                }
            }
            for (endY = innerCircumference / 2.0; endY <= innerCircumference; endY += arcStep)
            {
                shiftedOffset = innerRadius * Math.Cos(endY / innerRadius);
                innerChord = innerRadius * Math.Sin(endY / innerRadius);
                sectionDepth = Math.Sqrt((num * num) - (shiftedOffset * shiftedOffset));
                firstLength = (innerChord * Math.Tan(firstCutAngle * degreesToRadians)) + (1.0 / Math.Cos(firstCutAngle * degreesToRadians) * sectionDepth);
                secondLength = (innerChord * Math.Tan(secondComplement * degreesToRadians)) + (1.0 / Math.Cos(secondComplement * degreesToRadians) * sectionDepth);
                thirdLength = (innerChord * Math.Tan(thirdComplement * degreesToRadians)) + (1.0 / Math.Cos(thirdComplement * degreesToRadians) * sectionDepth);
                firstOverlapLength = (innerRadius * Math.Sin((endY - (innerCircumference / 2.0)) / innerRadius) * Math.Tan(secondCutAngle * degreesToRadians)) + (1.0 / Math.Cos(secondCutAngle * degreesToRadians) * Math.Sqrt((innerRadius * innerRadius) - (innerRadius * Math.Cos((endY - (innerCircumference / 2.0)) / innerRadius) * (innerRadius * Math.Cos((endY - (innerCircumference / 2.0)) / innerRadius)))));
                secondOverlapLength = (innerRadius * Math.Sin((endY - (innerCircumference / 2.0)) / innerRadius) * Math.Tan(thirdCutAngle * degreesToRadians)) + (1.0 / Math.Cos(thirdCutAngle * degreesToRadians) * Math.Sqrt((innerRadius * innerRadius) - (innerRadius * Math.Cos((endY - (innerCircumference / 2.0)) / innerRadius) * (innerRadius * Math.Cos((endY - (innerCircumference / 2.0)) / innerRadius)))));
                lengthDifference = firstLength - firstOverlapLength;
                if (lengthDifference <= 0.0)
                {
                    firstLength -= lengthDifference;
                }
                lengthDifference = secondLength - secondOverlapLength;
                if (lengthDifference <= 0.0)
                {
                    secondLength -= lengthDifference;
                }
                if (endY == 0.0)
                {
                    firstInitial = firstMinimum = firstLength;
                    secondInitial = secondMinimum = secondLength;
                    thirdInitial = thirdMinimum = thirdLength;
                    continue;
                }
                if (firstLength < firstMinimum)
                {
                    firstMinimum = firstLength;
                }
                if (secondLength < secondMinimum)
                {
                    secondMinimum = secondLength;
                }
                if (thirdLength < thirdMinimum)
                {
                    thirdMinimum = thirdLength;
                }
            }
            firstFinal = firstLength;
            secondFinal = secondLength;
            thirdFinal = thirdLength;
            double radiusRatio = Math.PI * 2.0 * branchRadius / innerCircumference;
            double outerCircumference = Math.PI * 2.0 * branchRadius;
            arcStep = (!(innerRadius < 100.0)) ? 1.0 : (innerCircumference / 360.0);
            for (endY = 0.0; endY <= innerCircumference / 2.0; endY += arcStep)
            {
                shiftedOffset = innerRadius * Math.Cos(endY / innerRadius);
                innerChord = innerRadius * Math.Sin(endY / innerRadius);
                sectionDepth = Math.Sqrt((num * num) - (shiftedOffset * shiftedOffset));
                firstLength = (innerChord * Math.Tan(firstComplement * degreesToRadians)) + (1.0 / Math.Cos(firstComplement * degreesToRadians) * sectionDepth);
                secondLength = (innerChord * Math.Tan(secondComplement * degreesToRadians)) + (1.0 / Math.Cos(secondComplement * degreesToRadians) * sectionDepth);
                thirdLength = (innerChord * Math.Tan(thirdComplement * degreesToRadians)) + (1.0 / Math.Cos(thirdComplement * degreesToRadians) * sectionDepth);
                firstOverlapLength = (branchRadius * Math.Sin(endY * radiusRatio / branchRadius) * Math.Tan(secondCutAngle * degreesToRadians)) + (1.0 / Math.Cos(secondCutAngle * degreesToRadians) * Math.Sqrt((branchRadius * branchRadius) - (branchRadius * Math.Cos(endY * radiusRatio / branchRadius) * (branchRadius * Math.Cos(endY * radiusRatio / branchRadius)))));
                secondOverlapLength = (branchRadius * Math.Sin(endY * radiusRatio / branchRadius) * Math.Tan(thirdCutAngle * degreesToRadians)) + (1.0 / Math.Cos(thirdCutAngle * degreesToRadians) * Math.Sqrt((branchRadius * branchRadius) - (branchRadius * Math.Cos(endY * radiusRatio / branchRadius) * (branchRadius * Math.Cos(endY * radiusRatio / branchRadius)))));
                lengthDifference = secondLength - firstOverlapLength;
                if (lengthDifference <= 0.0)
                {
                    secondLength -= lengthDifference;
                }
                lengthDifference = thirdLength - secondOverlapLength;
                if (lengthDifference <= 0.0)
                {
                    thirdLength -= lengthDifference;
                }
                if (endY == roundedCircumference / 4 * 3)
                {
                    Circumference = circumference;
                }
                if (endY != 0.0)
                {
                    ix = otherDrwList.Add(new Line(startY, startX, 0.0 - firstLength + firstMinimum, endY, 2));
                    _ = otherObjIdentifier.Add(new DrawingObject(2, ix));
                    ix = secondDrwList.Add(new Line(secondStartX, startX, 0.0 - secondLength + secondMinimum, endY, 3));
                    _ = secondObjIdentifier.Add(new DrawingObject(2, ix));
                    ix = thirdDrwList.Add(new Line(thirdStartX, startX, 0.0 - thirdLength + thirdMinimum, endY, 4));
                    _ = thirdObjIdentifier.Add(new DrawingObject(2, ix));
                }
                startX = endY;
                startY = 0.0 - firstLength + firstMinimum;
                secondStartX = 0.0 - secondLength + secondMinimum;
                thirdStartX = 0.0 - thirdLength + thirdMinimum;
            }
            for (endY = innerCircumference / 2.0; endY <= innerCircumference; endY += arcStep)
            {
                shiftedOffset = innerRadius * Math.Cos(endY / innerRadius);
                innerChord = innerRadius * Math.Sin(endY / innerRadius);
                sectionDepth = Math.Sqrt((num * num) - (shiftedOffset * shiftedOffset));
                firstLength = (innerChord * Math.Tan(firstCutAngle * degreesToRadians)) + (1.0 / Math.Cos(firstCutAngle * degreesToRadians) * sectionDepth);
                secondLength = (innerChord * Math.Tan(secondComplement * degreesToRadians)) + (1.0 / Math.Cos(secondComplement * degreesToRadians) * sectionDepth);
                thirdLength = (innerChord * Math.Tan(thirdComplement * degreesToRadians)) + (1.0 / Math.Cos(thirdComplement * degreesToRadians) * sectionDepth);
                firstOverlapLength = (branchRadius * Math.Sin(((endY * radiusRatio) - (outerCircumference / 2.0)) / branchRadius) * Math.Tan(secondCutAngle * degreesToRadians)) + (1.0 / Math.Cos(secondCutAngle * degreesToRadians) * Math.Sqrt((branchRadius * branchRadius) - (branchRadius * Math.Cos(((endY * radiusRatio) - (outerCircumference / 2.0)) / branchRadius) * (branchRadius * Math.Cos(((endY * radiusRatio) - (outerCircumference / 2.0)) / branchRadius)))));
                secondOverlapLength = (branchRadius * Math.Sin(((endY * radiusRatio) - (outerCircumference / 2.0)) / branchRadius) * Math.Tan(thirdCutAngle * degreesToRadians)) + (1.0 / Math.Cos(thirdCutAngle * degreesToRadians) * Math.Sqrt((branchRadius * branchRadius) - (branchRadius * Math.Cos(((endY * radiusRatio) - (outerCircumference / 2.0)) / branchRadius) * (branchRadius * Math.Cos(((endY * radiusRatio) - (outerCircumference / 2.0)) / branchRadius)))));
                lengthDifference = firstLength - firstOverlapLength;
                if (lengthDifference <= 0.0)
                {
                    firstLength -= lengthDifference;
                }
                lengthDifference = secondLength - secondOverlapLength;
                if (lengthDifference <= 0.0)
                {
                    secondLength -= lengthDifference;
                }
                if (endY == roundedCircumference / 4 * 3)
                {
                    Circumference = circumference;
                }
                if (endY != 0.0)
                {
                    ix = otherDrwList.Add(new Line(startY, startX, 0.0 - firstLength + firstMinimum, endY, 2));
                    _ = otherObjIdentifier.Add(new DrawingObject(2, ix));
                    ix = secondDrwList.Add(new Line(secondStartX, startX, 0.0 - secondLength + secondMinimum, endY, 3));
                    _ = secondObjIdentifier.Add(new DrawingObject(2, ix));
                    ix = thirdDrwList.Add(new Line(thirdStartX, startX, 0.0 - thirdLength + thirdMinimum, endY, 4));
                    _ = thirdObjIdentifier.Add(new DrawingObject(2, ix));
                }
                startX = endY;
                startY = 0.0 - firstLength + firstMinimum;
                secondStartX = 0.0 - secondLength + secondMinimum;
                thirdStartX = 0.0 - thirdLength + thirdMinimum;
            }
            ix = otherDrwList.Add(new Line(0.0 - firstFinal + firstMinimum, Math.PI * 2.0 * innerRadius, 0.0 - l1 + firstMinimum, Math.PI * 2.0 * innerRadius, 1));
            _ = otherObjIdentifier.Add(new DrawingObject(2, ix));
            ix = otherDrwList.Add(new Line(0.0 - l1 + firstMinimum, Math.PI * 2.0 * innerRadius, 0.0 - l1 + firstMinimum, 0.0, 0));
            _ = otherObjIdentifier.Add(new DrawingObject(2, ix));
            ix = otherDrwList.Add(new Line(0.0 - l1 + firstMinimum, 0.0, 0.0 - firstInitial + firstMinimum, 0.0, 1));
            _ = otherObjIdentifier.Add(new DrawingObject(2, ix));
            ix = secondDrwList.Add(new Line(0.0 - secondFinal + secondMinimum, Math.PI * 2.0 * innerRadius, 0.0 - l2 + secondMinimum, Math.PI * 2.0 * innerRadius, 1));
            _ = secondObjIdentifier.Add(new DrawingObject(2, ix));
            ix = secondDrwList.Add(new Line(0.0 - l2 + secondMinimum, Math.PI * 2.0 * innerRadius, 0.0 - l2 + secondMinimum, 0.0, 0));
            _ = secondObjIdentifier.Add(new DrawingObject(2, ix));
            ix = secondDrwList.Add(new Line(0.0 - l2 + secondMinimum, 0.0, 0.0 - secondInitial + secondMinimum, 0.0, 1));
            _ = secondObjIdentifier.Add(new DrawingObject(2, ix));
            ix = thirdDrwList.Add(new Line(0.0 - thirdFinal + thirdMinimum, Math.PI * 2.0 * innerRadius, 0.0 - l3 + thirdMinimum, Math.PI * 2.0 * innerRadius, 1));
            _ = thirdObjIdentifier.Add(new DrawingObject(2, ix));
            ix = thirdDrwList.Add(new Line(0.0 - l3 + thirdMinimum, Math.PI * 2.0 * innerRadius, 0.0 - l3 + thirdMinimum, 0.0, 0));
            _ = thirdObjIdentifier.Add(new DrawingObject(2, ix));
            ix = thirdDrwList.Add(new Line(0.0 - l3 + thirdMinimum, 0.0, 0.0 - thirdInitial + thirdMinimum, 0.0, 1));
            _ = thirdObjIdentifier.Add(new DrawingObject(2, ix));
        }

        public static void CalculateAxialConnection(double mainDiameter, double mainLength, double branchPosition, Branch[] branches, ArrayList[] lines, ArrayList[] indices)
        {
            double radius = mainDiameter / 2.0;
            AddMainDevelopment(radius, mainLength, branchPosition, branches, lines[0], indices[0]);
            for (int i = 0; i < branches.Length; i++)
            {
                (double circumference, List<(double Along, double Depth)> profile) = JointProfile(radius, branches, i);
                double lowest = AddJoint(profile, i + 2, lines[i + 1], indices[i + 1]);
                double far = lowest - branches[i].Length;
                AddLine(lines[i + 1], indices[i + 1], new Line(lowest - profile[^1].Depth, circumference, far, circumference, 1));
                AddLine(lines[i + 1], indices[i + 1], new Line(far, circumference, far, 0.0, i + 2));
                AddLine(lines[i + 1], indices[i + 1], new Line(far, 0.0, lowest - profile[0].Depth, 0.0, 1));
            }
        }

        public void CalculateExpertPipeConnection(double diameterA, double hlength, ArrayList PipesArray, ArrayList[] drwList, ArrayList[] objIdentifier)
        {
            double num = diameterA / 2.0;
            double branchRadius;
            double firstComplement;
            double secondComplement;
            double endY;
            double circumference;
            double secondLength;
            double lengthDifference;
            double startX = 0.0;
            double startY = 0.0;
            double wrappedPosition = 0.0;
            int firstLineIndex;
            int hasWrapped = 0;
            int crossingState = 0;
            double degreesToRadians = 0.0174532925;
            double radialOffset;
            double halfCircumference = Math.PI * num;
            double outerChord;
            double innerChord;
            double sectionDepth;
            double arcLimit;
            for (int i = 0; i <= 0; i++)
            {
                ExpertPipes expertPipes = (ExpertPipes)PipesArray[i]!;
                ExpertPipes otherExpertPipes = (ExpertPipes)PipesArray[i + 1]!;
                if (i == 0)
                {
                    drwList[0] = [];
                    objIdentifier[0] = [];
                }
                drwList[i + 1] = [];
                objIdentifier[i + 1] = [];
                branchRadius = expertPipes.pipediameter / 2.0;
                double secondBranchRadius = otherExpertPipes.pipediameter / 2.0;
                firstComplement = 90.0 - expertPipes.zaxisangleW;
                secondComplement = 90.0 - otherExpertPipes.zaxisangleW;
                radialOffset = Math.PI * 2.0 * num / 360.0 * expertPipes.radialangleVz;
                arcLimit = num * Math.Atan(branchRadius / num / Math.Sqrt(1.0 - (branchRadius / num * (branchRadius / num))));
                for (endY = -1.0 * arcLimit; endY <= arcLimit; endY++)
                {
                    outerChord = num * Math.Sin(endY / num);
                    sectionDepth = Math.Sqrt(Math.Abs((branchRadius * branchRadius) - (outerChord * outerChord)));
                    circumference = (num * Math.Cos(endY / num) * Math.Tan(firstComplement * degreesToRadians)) + (1.0 / Math.Cos(firstComplement * degreesToRadians) * sectionDepth);
                    if (endY + halfCircumference + radialOffset > Math.PI * 2.0 * num && hasWrapped == 0)
                    {
                        wrappedPosition = endY + halfCircumference + radialOffset - (Math.PI * 2.0 * num);
                        crossingState = 1;
                        hasWrapped = 1;
                    }
                    else if (endY + halfCircumference + radialOffset > Math.PI * 2.0 * num && hasWrapped == 1)
                    {
                        wrappedPosition = endY + halfCircumference + radialOffset - (Math.PI * 2.0 * num);
                        crossingState = 0;
                    }
                    else if (endY + halfCircumference + radialOffset < Math.PI * 2.0 * num && hasWrapped == 1)
                    {
                        wrappedPosition = endY + halfCircumference + radialOffset;
                        crossingState = 1;
                        hasWrapped = 0;
                    }
                    else if (endY + halfCircumference + radialOffset < Math.PI * 2.0 * num && hasWrapped == 0)
                    {
                        wrappedPosition = endY + halfCircumference + radialOffset;
                        crossingState = 0;
                    }
                    if (endY != -1.0 * arcLimit && crossingState == 0)
                    {
                        firstLineIndex = drwList[0].Add(new Line(startX, startY, circumference - expertPipes.offsetlengthK, wrappedPosition, 1));
                        _ = objIdentifier[0].Add(new DrawingObject(2, firstLineIndex));
                    }
                    startX = circumference - expertPipes.offsetlengthK;
                    startY = wrappedPosition;
                }
                hasWrapped = 0;
                for (endY = 1.0 * arcLimit; endY >= -1.0 * arcLimit; endY--)
                {
                    outerChord = num * Math.Sin(endY / num);
                    sectionDepth = Math.Sqrt(Math.Abs((branchRadius * branchRadius) - (outerChord * outerChord)));
                    circumference = (num * Math.Cos(endY / num) * Math.Tan(firstComplement * degreesToRadians)) - (1.0 / Math.Cos(firstComplement * degreesToRadians) * sectionDepth);
                    if (endY + halfCircumference + radialOffset > Math.PI * 2.0 * num && hasWrapped == 0)
                    {
                        wrappedPosition = endY + halfCircumference + radialOffset - (Math.PI * 2.0 * num);
                        crossingState = 1;
                        hasWrapped = 1;
                    }
                    if (endY + halfCircumference + radialOffset > Math.PI * 2.0 * num && hasWrapped == 1)
                    {
                        wrappedPosition = endY + halfCircumference + radialOffset - (Math.PI * 2.0 * num);
                        crossingState = 0;
                    }
                    else if (endY + halfCircumference + radialOffset < Math.PI * 2.0 * num && hasWrapped == 1)
                    {
                        wrappedPosition = endY + halfCircumference + radialOffset;
                        crossingState = 1;
                        hasWrapped = 0;
                    }
                    else if (endY + halfCircumference + radialOffset < Math.PI * 2.0 * num && hasWrapped == 0)
                    {
                        wrappedPosition = endY + halfCircumference + radialOffset;
                        crossingState = 0;
                    }
                    if (crossingState == 0)
                    {
                        firstLineIndex = drwList[0].Add(new Line(startX, startY, circumference - expertPipes.offsetlengthK, wrappedPosition, 1));
                        _ = objIdentifier[0].Add(new DrawingObject(2, firstLineIndex));
                    }
                    startX = circumference - expertPipes.offsetlengthK;
                    startY = wrappedPosition;
                }
                endY = -1.0 * arcLimit;
                outerChord = num * Math.Sin(endY / num);
                sectionDepth = Math.Sqrt(Math.Abs((branchRadius * branchRadius) - (outerChord * outerChord)));
                circumference = (num * Math.Cos(endY / num) * Math.Tan(firstComplement * degreesToRadians)) - (1.0 / Math.Cos(firstComplement * degreesToRadians) * sectionDepth);
                wrappedPosition = (!(endY + halfCircumference + radialOffset > Math.PI * 2.0 * num)) ? (endY + halfCircumference + radialOffset) : (endY + halfCircumference + radialOffset - (Math.PI * 2.0 * num));
                firstLineIndex = drwList[0].Add(new Line(startX, startY, circumference - expertPipes.offsetlengthK, wrappedPosition, 1));
                _ = objIdentifier[0].Add(new DrawingObject(2, firstLineIndex));
                arcLimit = num * Math.Atan(secondBranchRadius / num / Math.Sqrt(1.0 - (secondBranchRadius / num * (secondBranchRadius / num))));
                for (endY = -1.0 * arcLimit; endY <= arcLimit; endY++)
                {
                    outerChord = num * Math.Sin(endY / num);
                    sectionDepth = Math.Sqrt(Math.Abs((secondBranchRadius * secondBranchRadius) - (outerChord * outerChord)));
                    circumference = (num * Math.Cos(endY / num) * Math.Tan(secondComplement * degreesToRadians)) + (1.0 / Math.Cos(secondComplement * degreesToRadians) * sectionDepth);
                    if (endY + halfCircumference + radialOffset > Math.PI * 2.0 * num && hasWrapped == 0)
                    {
                        wrappedPosition = endY + halfCircumference + radialOffset - (Math.PI * 2.0 * num);
                        crossingState = 1;
                        hasWrapped = 1;
                    }
                    else if (endY + halfCircumference + radialOffset > Math.PI * 2.0 * num && hasWrapped == 1)
                    {
                        wrappedPosition = endY + halfCircumference + radialOffset - (Math.PI * 2.0 * num);
                        crossingState = 0;
                    }
                    else if (endY + halfCircumference + radialOffset < Math.PI * 2.0 * num && hasWrapped == 1)
                    {
                        wrappedPosition = endY + halfCircumference + radialOffset;
                        crossingState = 1;
                        hasWrapped = 0;
                    }
                    else if (endY + halfCircumference + radialOffset < Math.PI * 2.0 * num && hasWrapped == 0)
                    {
                        wrappedPosition = endY + halfCircumference + radialOffset;
                        crossingState = 0;
                    }
                    if (endY != -1.0 * arcLimit && crossingState == 0)
                    {
                        firstLineIndex = drwList[0].Add(new Line(startX, startY, circumference - expertPipes.offsetlengthK, wrappedPosition, 2));
                        _ = objIdentifier[0].Add(new DrawingObject(2, firstLineIndex));
                    }
                    startX = circumference - expertPipes.offsetlengthK;
                    startY = wrappedPosition;
                }
                hasWrapped = 0;
                for (endY = 1.0 * arcLimit; endY >= -1.0 * arcLimit; endY--)
                {
                    outerChord = num * Math.Sin(endY / num);
                    sectionDepth = Math.Sqrt(Math.Abs((secondBranchRadius * secondBranchRadius) - (outerChord * outerChord)));
                    circumference = (num * Math.Cos(endY / num) * Math.Tan(secondComplement * degreesToRadians)) - (1.0 / Math.Cos(secondComplement * degreesToRadians) * sectionDepth);
                    if (endY + halfCircumference + radialOffset > Math.PI * 2.0 * num && hasWrapped == 0)
                    {
                        wrappedPosition = endY + halfCircumference + radialOffset - (Math.PI * 2.0 * num);
                        crossingState = 1;
                        hasWrapped = 1;
                    }
                    if (endY + halfCircumference + radialOffset > Math.PI * 2.0 * num && hasWrapped == 1)
                    {
                        wrappedPosition = endY + halfCircumference + radialOffset - (Math.PI * 2.0 * num);
                        crossingState = 0;
                    }
                    else if (endY + halfCircumference + radialOffset < Math.PI * 2.0 * num && hasWrapped == 1)
                    {
                        wrappedPosition = endY + halfCircumference + radialOffset;
                        crossingState = 1;
                        hasWrapped = 0;
                    }
                    else if (endY + halfCircumference + radialOffset < Math.PI * 2.0 * num && hasWrapped == 0)
                    {
                        wrappedPosition = endY + halfCircumference + radialOffset;
                        crossingState = 0;
                    }
                    if (crossingState == 0)
                    {
                        firstLineIndex = drwList[0].Add(new Line(startX, startY, circumference - expertPipes.offsetlengthK, wrappedPosition, 2));
                        _ = objIdentifier[0].Add(new DrawingObject(2, firstLineIndex));
                    }
                    startX = circumference - expertPipes.offsetlengthK;
                    startY = wrappedPosition;
                }
                endY = -1.0 * arcLimit;
                outerChord = num * Math.Sin(endY / num);
                sectionDepth = Math.Sqrt(Math.Abs((secondBranchRadius * secondBranchRadius) - (outerChord * outerChord)));
                circumference = (num * Math.Cos(endY / num) * Math.Tan(secondComplement * degreesToRadians)) - (1.0 / Math.Cos(secondComplement * degreesToRadians) * sectionDepth);
                wrappedPosition = (!(endY + halfCircumference + radialOffset > Math.PI * 2.0 * num)) ? (endY + halfCircumference + radialOffset) : (endY + halfCircumference + radialOffset - (Math.PI * 2.0 * num));
                firstLineIndex = drwList[0].Add(new Line(startX, startY, circumference - expertPipes.offsetlengthK, wrappedPosition, 2));
                _ = objIdentifier[0].Add(new DrawingObject(2, firstLineIndex));
                firstLineIndex = drwList[0].Add(new Line(0.0, 0.0, 0.0, Math.PI * 2.0 * num, 1));
                _ = objIdentifier[0].Add(new DrawingObject(2, firstLineIndex));
                firstLineIndex = drwList[0].Add(new Line(0.0, Math.PI * 2.0 * num, 0.0 - hlength, Math.PI * 2.0 * num, 1));
                _ = objIdentifier[0].Add(new DrawingObject(2, firstLineIndex));
                firstLineIndex = drwList[0].Add(new Line(0.0 - hlength, Math.PI * 2.0 * num, 0.0 - hlength, 0.0, 0));
                _ = objIdentifier[0].Add(new DrawingObject(2, firstLineIndex));
                firstLineIndex = drwList[0].Add(new Line(0.0 - hlength, 0.0, 0.0, 0.0, 1));
                _ = objIdentifier[0].Add(new DrawingObject(2, firstLineIndex));
                double roundedCircumference = (int)(Math.PI * 2.0 * branchRadius);
                int wholeCircumference = (int)roundedCircumference;
                double shiftedOffset;
                double minimumLength = 0.0;
                for (endY = 0.0; endY <= roundedCircumference; endY++)
                {
                    shiftedOffset = branchRadius * Math.Cos(endY / branchRadius);
                    innerChord = branchRadius * Math.Sin(endY / branchRadius);
                    sectionDepth = Math.Sqrt((num * num) - (shiftedOffset * shiftedOffset));
                    circumference = (innerChord * Math.Tan(firstComplement * degreesToRadians)) + (1.0 / Math.Cos(firstComplement * degreesToRadians) * sectionDepth);
                    if (endY == 0.0)
                    {
                        minimumLength = circumference;
                    }
                    else if (circumference < minimumLength)
                    {
                        minimumLength = circumference;
                    }
                }
                startY = 0.0;
                startX = 0.0;
                for (endY = 0.0; endY <= roundedCircumference; endY++)
                {
                    shiftedOffset = branchRadius * Math.Cos(endY / branchRadius);
                    innerChord = branchRadius * Math.Sin(endY / branchRadius);
                    sectionDepth = Math.Sqrt((num * num) - (shiftedOffset * shiftedOffset));
                    circumference = (innerChord * Math.Tan(firstComplement * degreesToRadians)) + (1.0 / Math.Cos(firstComplement * degreesToRadians) * sectionDepth);
                    secondLength = (innerChord * Math.Tan(secondComplement * degreesToRadians)) + (1.0 / Math.Cos(secondComplement * degreesToRadians) * sectionDepth);
                    lengthDifference = secondLength - circumference;
                    if (lengthDifference <= 0.0)
                    {
                        circumference -= lengthDifference;
                    }
                    if (endY == wholeCircumference / 4 * 3)
                    {
                        Circumference = circumference;
                    }
                    if (endY != 0.0)
                    {
                        firstLineIndex = drwList[i + 1].Add(new Line(startX, startY, circumference, endY));
                        _ = objIdentifier[i + 1].Add(new DrawingObject(2, firstLineIndex));
                    }
                    startY = endY;
                    startX = circumference;
                }
            }
        }

        public static void CalculateRadialConnection(double mainDiameter, double mainLength, double branchPosition, Branch[] branches, double circleSteps, ArrayList[] lines, ArrayList[] indices)
        {
            double num = mainDiameter / 2.0;
            double diameter = branches[0].Diameter, angle = branches[0].Angle, length = branches[0].Length;
            double otherDiameter = branches[1].Diameter, otherAngle = branches[1].Angle, otherLength = branches[1].Length;
            double secondDiameter = branches[2].Diameter, secondAngle = branches[2].Angle, secondLength = branches[2].Length;
            List<List<Line>> holes = [];
            for (int i = 0; i < branches.Length; i++)
            {
                if (branches[i].Diameter > 0.0)
                {
                    double shift = Math.PI * mainDiameter / 360.0 * (90.0 - branches[i].Angle);
                    holes.Add(Hole(num, branches[i].Diameter / 2.0, 0.0, branchPosition, shift, circleSteps / 2.0, i + 2, i == 0));
                }
            }
            AddHoles(holes, lines[0], indices[0]);
            AddMainOutline(num, mainLength, branchPosition, lines[0], indices[0]);
            double branchRadius = diameter / 2.0;
            double secondCutLength;
            double secondSectionComplement = 90.0 - (otherAngle - angle);
            double secondSectionDifference = 90.0 - (otherAngle - angle);
            double thirdSectionDifference = 90.0 - (secondAngle - otherAngle);
            double endY;
            double firstCutLength;
            double startX;
            double startY;
            double toRadians = ToRadians;
            double outerChord;
            double innerChord;
            double sectionDepth;
            double arcStep;
            double arcLimit;
            int ix;
            startY = 0.0;
            startX = 0.0;
            firstCutLength = 0.0;
            double shiftedOffset;
            double mainRadius = mainDiameter / 2.0;
            double innerRadius = diameter / 2.0;
            double obliqueCutAngle = 0.0;
            double innerCircumference = 2.0 * innerRadius * Math.PI;
            double firstSectionRadius = otherDiameter;
            double secondSectionRadius = diameter;
            if (diameter > otherDiameter)
            {
                secondSectionRadius = otherDiameter;
                firstSectionRadius = diameter;
            }
            secondSectionRadius /= 2.0;
            firstSectionRadius /= 2.0;
            double activeCutAngle = secondSectionComplement;
            _ = 2.0 * secondSectionRadius * Math.PI;
            double thirdSectionRadius = diameter;
            double fourthSectionRadius = secondDiameter;
            if (secondDiameter > diameter)
            {
                fourthSectionRadius = diameter;
                thirdSectionRadius = secondDiameter;
            }
            fourthSectionRadius /= 2.0;
            thirdSectionRadius /= 2.0;
            double outerCutAngle = 90.0 - (secondAngle - angle);
            _ = 2.0 * fourthSectionRadius * Math.PI;
            arcLimit = num * Math.Atan(branchRadius / num / Math.Sqrt(1.0 - (branchRadius / num * (branchRadius / num))));
            double[] array = new double[722];
            double[] firstCurveLengths = new double[722];
            double[] secondCurveLengths = new double[722];
            double[] thirdCurveLengths = new double[722];
            double[] fourthCurveLengths = new double[722];
            _ = new double[722];
            int pointIndex = 0;
            double arcPosition;
            endY = 0.0;
            if (diameter > 0.0)
            {
                arcStep = arcLimit / 180.0;
                for (arcPosition = 0.0; arcPosition <= arcLimit * 4.0; arcPosition += arcStep)
                {
                    outerChord = num * Math.Sin(endY / num);
                    sectionDepth = Math.Sqrt(Math.Abs((branchRadius * branchRadius) - (outerChord * outerChord)));
                    if (arcPosition <= arcLimit || arcPosition > arcLimit * 3.0)
                    {
                        firstCutLength = (num * Math.Cos(endY / num) * Math.Tan(0.0 * toRadians)) + (1.0 / Math.Cos(0.0 * toRadians) * sectionDepth);
                    }
                    else if (arcPosition > arcLimit && arcPosition <= arcLimit * 3.0)
                    {
                        firstCutLength = (num * Math.Cos(endY / num) * Math.Tan(0.0 * toRadians)) - (1.0 / Math.Cos(0.0 * toRadians) * sectionDepth);
                    }
                    array[pointIndex] = firstCutLength - branchPosition;
                    pointIndex++;
                    startX = firstCutLength;
                    startY = endY + (Math.PI * 2.0 * firstSectionRadius / 2.0) + (Math.PI * mainDiameter / 360.0 * (90.0 - otherAngle));
                    if (arcPosition + arcStep <= arcLimit || arcPosition + arcStep > arcLimit * 3.0)
                    {
                        endY += arcStep;
                    }
                    else if (arcPosition + arcStep > arcLimit && arcPosition + arcStep <= arcLimit * 3.0)
                    {
                        endY -= arcStep;
                    }
                }
                pointIndex = 0;
                arcStep = innerCircumference / 720.0;
                for (endY = 0.0; endY <= innerCircumference; endY += arcStep)
                {
                    shiftedOffset = innerRadius * Math.Cos((endY + (innerCircumference / 4.0)) / innerRadius);
                    innerChord = innerRadius * Math.Sin((endY + (innerCircumference / 4.0)) / innerRadius);
                    sectionDepth = Math.Sqrt((mainRadius * mainRadius) - (shiftedOffset * shiftedOffset));
                    secondCutLength = (innerChord * Math.Tan(obliqueCutAngle * toRadians)) + (1.0 / Math.Cos(obliqueCutAngle * toRadians) * sectionDepth);
                    thirdCurveLengths[pointIndex] = array[pointIndex] <= 0.0 ? secondCutLength : -1.0;
                    pointIndex++;
                }
                if (otherDiameter > 0.0)
                {
                    arcLimit = firstSectionRadius * Math.Atan(secondSectionRadius / firstSectionRadius / Math.Sqrt(1.0 - (secondSectionRadius / firstSectionRadius * (secondSectionRadius / firstSectionRadius))));
                    pointIndex = 0;
                    arcStep = arcLimit / 180.0;
                    endY = 0.0 - arcLimit;
                    for (arcPosition = 0.0; arcPosition <= arcLimit * 4.0; arcPosition += arcStep)
                    {
                        outerChord = firstSectionRadius * Math.Sin(endY / firstSectionRadius);
                        sectionDepth = Math.Sqrt(Math.Abs((secondSectionRadius * secondSectionRadius) - (outerChord * outerChord)));
                        if (arcPosition <= arcLimit * 2.0)
                        {
                            firstCutLength = (firstSectionRadius * Math.Cos(endY / firstSectionRadius) * Math.Tan((0.0 - activeCutAngle) * toRadians)) + (1.0 / Math.Cos((0.0 - activeCutAngle) * toRadians) * sectionDepth);
                        }
                        else if (arcPosition > arcLimit * 2.0)
                        {
                            firstCutLength = (firstSectionRadius * Math.Cos(endY / firstSectionRadius) * Math.Tan((0.0 - activeCutAngle) * toRadians)) - (1.0 / Math.Cos((0.0 - activeCutAngle) * toRadians) * sectionDepth);
                        }
                        firstCurveLengths[pointIndex] = firstCutLength;
                        pointIndex++;
                        if (arcPosition + arcStep < arcLimit * 2.0)
                        {
                            endY += arcStep;
                        }
                        else if (arcPosition + arcStep > arcLimit * 2.0)
                        {
                            endY -= arcStep;
                        }
                    }
                }
                if (secondDiameter > 0.0)
                {
                    arcLimit = thirdSectionRadius * Math.Atan(fourthSectionRadius / thirdSectionRadius / Math.Sqrt(1.0 - (fourthSectionRadius / thirdSectionRadius * (fourthSectionRadius / thirdSectionRadius))));
                    arcStep = arcLimit / 180.0;
                    endY = 0.0 - arcLimit;
                    pointIndex = 0;
                    for (arcPosition = 0.0; arcPosition <= arcLimit * 4.0; arcPosition += arcStep)
                    {
                        outerChord = thirdSectionRadius * Math.Sin(endY / thirdSectionRadius);
                        sectionDepth = Math.Sqrt(Math.Abs((fourthSectionRadius * fourthSectionRadius) - (outerChord * outerChord)));
                        if (arcPosition <= arcLimit * 2.0)
                        {
                            firstCutLength = (thirdSectionRadius * Math.Cos(endY / thirdSectionRadius) * Math.Tan((0.0 - outerCutAngle) * toRadians)) + (1.0 / Math.Cos((0.0 - outerCutAngle) * toRadians) * sectionDepth);
                        }
                        else if (arcPosition > arcLimit * 2.0)
                        {
                            firstCutLength = (thirdSectionRadius * Math.Cos(endY / thirdSectionRadius) * Math.Tan((0.0 - outerCutAngle) * toRadians)) - (1.0 / Math.Cos((0.0 - outerCutAngle) * toRadians) * sectionDepth);
                        }
                        secondCurveLengths[pointIndex] = firstCutLength;
                        pointIndex++;
                        if (arcPosition + arcStep < arcLimit * 2.0)
                        {
                            endY += arcStep;
                        }
                        else if (arcPosition + arcStep > arcLimit * 2.0)
                        {
                            endY -= arcStep;
                        }
                    }
                }
                if (otherDiameter > 0.0)
                {
                    if (otherDiameter < diameter)
                    {
                        arcLimit = firstSectionRadius * Math.Atan(secondSectionRadius / firstSectionRadius / Math.Sqrt(1.0 - (secondSectionRadius / firstSectionRadius * (secondSectionRadius / firstSectionRadius))));
                        pointIndex = 0;
                        arcPosition = 0.0 - arcLimit;
                        arcStep = innerCircumference / 720.0;
                        for (endY = 0.0; endY <= innerCircumference; endY += arcStep)
                        {
                            if (endY >= (innerCircumference / 4.0 * 3.0) - arcLimit && endY <= (innerCircumference / 4.0 * 3.0) + arcLimit)
                            {
                                outerChord = firstSectionRadius * Math.Sin(arcPosition / firstSectionRadius);
                                sectionDepth = Math.Sqrt(Math.Abs((secondSectionRadius * secondSectionRadius) - (outerChord * outerChord)));
                                firstCutLength = (firstSectionRadius * Math.Cos(arcPosition / firstSectionRadius) * Math.Tan(activeCutAngle * toRadians)) + (1.0 / Math.Cos(activeCutAngle * toRadians) * sectionDepth);
                                arcPosition += arcStep;
                                if (firstCutLength > thirdCurveLengths[pointIndex])
                                {
                                    thirdCurveLengths[pointIndex] = firstCutLength;
                                }
                            }
                            pointIndex++;
                        }
                    }
                    if (otherDiameter >= diameter)
                    {
                        pointIndex = 0;
                        arcStep = innerCircumference / 720.0;
                        for (endY = 0.0; endY <= innerCircumference; endY += arcStep)
                        {
                            shiftedOffset = secondSectionRadius * Math.Cos(endY / secondSectionRadius);
                            innerChord = secondSectionRadius * Math.Sin(endY / secondSectionRadius);
                            sectionDepth = Math.Sqrt((firstSectionRadius * firstSectionRadius) - (shiftedOffset * shiftedOffset));
                            secondCutLength = (innerChord * Math.Tan((0.0 - activeCutAngle) * toRadians)) + (1.0 / Math.Cos((0.0 - activeCutAngle) * toRadians) * sectionDepth);
                            if (firstCurveLengths[pointIndex] <= 0.0)
                            {
                                fourthCurveLengths[pointIndex] = secondCutLength;
                                startY = 0.0 - secondCutLength;
                            }
                            else
                            {
                                fourthCurveLengths[pointIndex] = -1.0;
                            }
                            pointIndex++;
                        }
                        pointIndex = 0;
                        for (endY = 0.0; endY <= innerCircumference; endY += arcStep)
                        {
                            if (fourthCurveLengths[pointIndex] > thirdCurveLengths[pointIndex])
                            {
                                thirdCurveLengths[pointIndex] = fourthCurveLengths[pointIndex];
                            }
                            pointIndex++;
                        }
                    }
                }
                if (secondDiameter > 0.0)
                {
                    if (secondDiameter < diameter)
                    {
                        arcLimit = thirdSectionRadius * Math.Atan(fourthSectionRadius / thirdSectionRadius / Math.Sqrt(1.0 - (fourthSectionRadius / thirdSectionRadius * (fourthSectionRadius / thirdSectionRadius))));
                        pointIndex = 0;
                        arcPosition = 0.0 - arcLimit;
                        arcStep = innerCircumference / 720.0;
                        for (endY = 0.0; endY <= innerCircumference; endY += arcStep)
                        {
                            if (endY >= (innerCircumference / 4.0 * 3.0) - arcLimit && endY <= (innerCircumference / 4.0 * 3.0) + arcLimit)
                            {
                                outerChord = thirdSectionRadius * Math.Sin(arcPosition / thirdSectionRadius);
                                sectionDepth = Math.Sqrt(Math.Abs((fourthSectionRadius * fourthSectionRadius) - (outerChord * outerChord)));
                                firstCutLength = (thirdSectionRadius * Math.Cos(arcPosition / thirdSectionRadius) * Math.Tan(outerCutAngle * toRadians)) + (1.0 / Math.Cos(outerCutAngle * toRadians) * sectionDepth);
                                arcPosition += arcStep;
                                if (firstCutLength > thirdCurveLengths[pointIndex])
                                {
                                    thirdCurveLengths[pointIndex] = firstCutLength;
                                }
                            }
                            pointIndex++;
                        }
                    }
                    if (secondDiameter >= diameter)
                    {
                        pointIndex = 0;
                        arcStep = innerCircumference / 720.0;
                        for (endY = 0.0; endY <= innerCircumference; endY += arcStep)
                        {
                            shiftedOffset = fourthSectionRadius * Math.Cos(endY / fourthSectionRadius);
                            innerChord = fourthSectionRadius * Math.Sin(endY / fourthSectionRadius);
                            sectionDepth = Math.Sqrt((thirdSectionRadius * thirdSectionRadius) - (shiftedOffset * shiftedOffset));
                            secondCutLength = (innerChord * Math.Tan(outerCutAngle * toRadians)) + (1.0 / Math.Cos(outerCutAngle * toRadians) * sectionDepth);
                            fourthCurveLengths[pointIndex] = secondCurveLengths[pointIndex] <= 0.0 ? secondCutLength : -1.0;
                            pointIndex++;
                        }
                        pointIndex = 0;
                        for (endY = 0.0; endY <= innerCircumference; endY += arcStep)
                        {
                            if (fourthCurveLengths[pointIndex] > thirdCurveLengths[pointIndex])
                            {
                                thirdCurveLengths[pointIndex] = fourthCurveLengths[pointIndex];
                            }
                            pointIndex++;
                        }
                    }
                }
                pointIndex = 0;
                arcStep = innerCircumference / 720.0;
                for (endY = 0.0; endY <= innerCircumference; endY += arcStep)
                {
                    if (fourthCurveLengths[pointIndex] > thirdCurveLengths[pointIndex])
                    {
                        thirdCurveLengths[pointIndex] = fourthCurveLengths[pointIndex];
                    }
                    if (endY != 0.0 && thirdCurveLengths[pointIndex] > -1.0)
                    {
                        ix = lines[1].Add(new Line(startY, startX, 0.0 - thirdCurveLengths[pointIndex], endY, 2));
                        _ = indices[1].Add(new DrawingObject(2, ix));
                    }
                    startX = endY;
                    startY = 0.0 - thirdCurveLengths[pointIndex];
                    pointIndex++;
                }
                ix = lines[1].Add(new Line(0.0 - thirdCurveLengths[719], diameter * Math.PI, 0.0 - length, diameter * Math.PI, 1));
                _ = indices[1].Add(new DrawingObject(2, ix));
                ix = lines[1].Add(new Line(0.0 - length, diameter * Math.PI, 0.0 - length, 0.0, 2));
                _ = indices[1].Add(new DrawingObject(2, ix));
                ix = lines[1].Add(new Line(0.0 - length, 0.0, 0.0 - thirdCurveLengths[0], 0.0, 1));
                _ = indices[1].Add(new DrawingObject(2, ix));
            }
            if (secondDiameter > 0.0)
            {
                mainRadius = mainDiameter / 2.0;
                innerRadius = secondDiameter / 2.0;
                obliqueCutAngle = 0.0;
                innerCircumference = 2.0 * innerRadius * Math.PI;
                firstSectionRadius = secondDiameter;
                secondSectionRadius = otherDiameter;
                if (otherDiameter > secondDiameter)
                {
                    secondSectionRadius = secondDiameter;
                    firstSectionRadius = otherDiameter;
                }
                secondSectionRadius /= 2.0;
                firstSectionRadius /= 2.0;
                activeCutAngle = thirdSectionDifference;
                _ = 2.0 * secondSectionRadius * Math.PI;
                thirdSectionRadius = secondDiameter;
                fourthSectionRadius = diameter;
                if (diameter > secondDiameter)
                {
                    fourthSectionRadius = secondDiameter;
                    thirdSectionRadius = diameter;
                }
                fourthSectionRadius /= 2.0;
                thirdSectionRadius /= 2.0;
                outerCutAngle = 90.0 - (secondAngle - angle);
                _ = 2.0 * fourthSectionRadius * Math.PI;
                pointIndex = 0;
                for (endY = 0.0; endY < array.Length; endY++)
                {
                    array[pointIndex] = firstCurveLengths[pointIndex] = secondCurveLengths[pointIndex] = 0.0;
                    pointIndex++;
                }
                arcLimit = mainRadius * Math.Atan(innerRadius / mainRadius / Math.Sqrt(1.0 - (innerRadius / mainRadius * (innerRadius / mainRadius))));
                arcStep = arcLimit / 180.0;
                pointIndex = 0;
                for (arcPosition = 0.0; arcPosition <= arcLimit * 4.0; arcPosition += arcStep)
                {
                    outerChord = mainRadius * Math.Sin(endY / mainRadius);
                    sectionDepth = Math.Sqrt(Math.Abs((innerRadius * innerRadius) - (outerChord * outerChord)));
                    if (arcPosition <= arcLimit || arcPosition > arcLimit * 3.0)
                    {
                        firstCutLength = (mainRadius * Math.Cos(endY / mainRadius) * Math.Tan(0.0 * toRadians)) + (1.0 / Math.Cos(0.0 * toRadians) * sectionDepth);
                    }
                    else if (arcPosition > arcLimit && arcPosition <= arcLimit * 3.0)
                    {
                        firstCutLength = (mainRadius * Math.Cos(endY / mainRadius) * Math.Tan(0.0 * toRadians)) - (1.0 / Math.Cos(0.0 * toRadians) * sectionDepth);
                    }
                    array[pointIndex] = firstCutLength - branchPosition;
                    pointIndex++;
                    if (arcPosition + arcStep <= arcLimit || arcPosition + arcStep > arcLimit * 3.0)
                    {
                        endY += arcStep;
                    }
                    else if (arcPosition + arcStep > arcLimit && arcPosition + arcStep <= arcLimit * 3.0)
                    {
                        endY -= arcStep;
                    }
                }
                if (otherDiameter > 0.0)
                {
                    arcLimit = firstSectionRadius * Math.Atan(secondSectionRadius / firstSectionRadius / Math.Sqrt(1.0 - (secondSectionRadius / firstSectionRadius * (secondSectionRadius / firstSectionRadius))));
                    arcStep = arcLimit / 180.0;
                    pointIndex = 0;
                    endY = 0.0 - arcLimit;
                    for (arcPosition = 0.0; arcPosition <= arcLimit * 4.0; arcPosition += arcStep)
                    {
                        outerChord = firstSectionRadius * Math.Sin(endY / firstSectionRadius);
                        sectionDepth = Math.Sqrt(Math.Abs((secondSectionRadius * secondSectionRadius) - (outerChord * outerChord)));
                        if (arcPosition <= arcLimit * 2.0)
                        {
                            firstCutLength = (firstSectionRadius * Math.Cos(endY / firstSectionRadius) * Math.Tan((0.0 - activeCutAngle) * toRadians)) + (1.0 / Math.Cos((0.0 - activeCutAngle) * toRadians) * sectionDepth);
                        }
                        else if (arcPosition > arcLimit * 2.0)
                        {
                            firstCutLength = (firstSectionRadius * Math.Cos(endY / firstSectionRadius) * Math.Tan((0.0 - activeCutAngle) * toRadians)) - (1.0 / Math.Cos((0.0 - activeCutAngle) * toRadians) * sectionDepth);
                        }
                        firstCurveLengths[pointIndex] = firstCutLength;
                        pointIndex++;
                        if (arcPosition + arcStep < arcLimit * 2.0)
                        {
                            endY += arcStep;
                        }
                        else if (arcPosition + arcStep > arcLimit * 2.0)
                        {
                            endY -= arcStep;
                        }
                    }
                }
                if (diameter > 0.0)
                {
                    arcLimit = thirdSectionRadius * Math.Atan(fourthSectionRadius / thirdSectionRadius / Math.Sqrt(1.0 - (fourthSectionRadius / thirdSectionRadius * (fourthSectionRadius / thirdSectionRadius))));
                    arcStep = arcLimit / 180.0;
                    pointIndex = 0;
                    endY = 0.0 - arcLimit;
                    for (arcPosition = 0.0; arcPosition <= arcLimit * 4.0; arcPosition += arcStep)
                    {
                        outerChord = thirdSectionRadius * Math.Sin(endY / thirdSectionRadius);
                        sectionDepth = Math.Sqrt(Math.Abs((fourthSectionRadius * fourthSectionRadius) - (outerChord * outerChord)));
                        if (arcPosition <= arcLimit * 2.0)
                        {
                            firstCutLength = (thirdSectionRadius * Math.Cos(endY / thirdSectionRadius) * Math.Tan(activeCutAngle * toRadians)) + (1.0 / Math.Cos(activeCutAngle * toRadians) * sectionDepth);
                        }
                        else if (arcPosition > arcLimit * 2.0)
                        {
                            firstCutLength = (thirdSectionRadius * Math.Cos(endY / thirdSectionRadius) * Math.Tan(activeCutAngle * toRadians)) - (1.0 / Math.Cos(activeCutAngle * toRadians) * sectionDepth);
                        }
                        secondCurveLengths[pointIndex] = firstCutLength;
                        pointIndex++;
                        if (arcPosition + arcStep < arcLimit * 2.0)
                        {
                            endY += arcStep;
                        }
                        else if (arcPosition + arcStep > arcLimit * 2.0)
                        {
                            endY -= arcStep;
                        }
                    }
                }
                pointIndex = 0;
                arcStep = innerCircumference / 720.0;
                for (endY = 0.0; endY <= innerCircumference; endY += arcStep)
                {
                    shiftedOffset = innerRadius * Math.Cos((endY + (innerCircumference / 4.0)) / innerRadius);
                    innerChord = innerRadius * Math.Sin((endY + (innerCircumference / 4.0)) / innerRadius);
                    sectionDepth = Math.Sqrt((mainRadius * mainRadius) - (shiftedOffset * shiftedOffset));
                    secondCutLength = (innerChord * Math.Tan(obliqueCutAngle * toRadians)) + (1.0 / Math.Cos(obliqueCutAngle * toRadians) * sectionDepth);
                    thirdCurveLengths[pointIndex] = array[pointIndex] <= 0.0 ? secondCutLength : -1.0;
                    pointIndex++;
                }
                if (otherDiameter > 0.0)
                {
                    if (otherDiameter < secondDiameter)
                    {
                        arcLimit = firstSectionRadius * Math.Atan(secondSectionRadius / firstSectionRadius / Math.Sqrt(1.0 - (secondSectionRadius / firstSectionRadius * (secondSectionRadius / firstSectionRadius))));
                        pointIndex = 0;
                        arcPosition = 0.0 - arcLimit;
                        arcStep = innerCircumference / 720.0;
                        for (endY = 0.0; endY <= innerCircumference; endY += arcStep)
                        {
                            if (endY >= (innerCircumference / 4.0 * 3.0) - arcLimit && endY <= (innerCircumference / 4.0 * 3.0) + arcLimit)
                            {
                                outerChord = firstSectionRadius * Math.Sin(arcPosition / firstSectionRadius);
                                sectionDepth = Math.Sqrt(Math.Abs((secondSectionRadius * secondSectionRadius) - (outerChord * outerChord)));
                                firstCutLength = (firstSectionRadius * Math.Cos(arcPosition / firstSectionRadius) * Math.Tan(activeCutAngle * toRadians)) + (1.0 / Math.Cos(activeCutAngle * toRadians) * sectionDepth);
                                arcPosition += arcStep;
                                if (firstCutLength > thirdCurveLengths[pointIndex])
                                {
                                    thirdCurveLengths[pointIndex] = firstCutLength;
                                }
                            }
                            pointIndex++;
                        }
                    }
                    if (otherDiameter >= secondDiameter)
                    {
                        pointIndex = 0;
                        arcStep = innerCircumference / 720.0;
                        for (endY = 0.0; endY <= innerCircumference; endY += arcStep)
                        {
                            shiftedOffset = secondSectionRadius * Math.Cos(endY / secondSectionRadius);
                            innerChord = secondSectionRadius * Math.Sin(endY / secondSectionRadius);
                            sectionDepth = Math.Sqrt((firstSectionRadius * firstSectionRadius) - (shiftedOffset * shiftedOffset));
                            secondCutLength = (innerChord * Math.Tan((0.0 - activeCutAngle) * toRadians)) + (1.0 / Math.Cos((0.0 - activeCutAngle) * toRadians) * sectionDepth);
                            fourthCurveLengths[pointIndex] = firstCurveLengths[pointIndex] <= 0.0 ? secondCutLength : -1.0;
                            pointIndex++;
                        }
                        pointIndex = 0;
                        for (endY = 0.0; endY <= innerCircumference; endY += arcStep)
                        {
                            if (fourthCurveLengths[pointIndex] > thirdCurveLengths[pointIndex])
                            {
                                thirdCurveLengths[pointIndex] = fourthCurveLengths[pointIndex];
                            }
                            pointIndex++;
                        }
                    }
                }
                if (diameter > 0.0)
                {
                    if (diameter < secondDiameter)
                    {
                        arcLimit = thirdSectionRadius * Math.Atan(fourthSectionRadius / thirdSectionRadius / Math.Sqrt(1.0 - (fourthSectionRadius / thirdSectionRadius * (fourthSectionRadius / thirdSectionRadius))));
                        pointIndex = 0;
                        arcPosition = 0.0 - arcLimit;
                        arcStep = innerCircumference / 720.0;
                        for (endY = 0.0; endY <= innerCircumference; endY += arcStep)
                        {
                            if (endY >= (innerCircumference / 4.0 * 3.0) - arcLimit && endY <= (innerCircumference / 4.0 * 3.0) + arcLimit)
                            {
                                outerChord = thirdSectionRadius * Math.Sin(arcPosition / thirdSectionRadius);
                                sectionDepth = Math.Sqrt(Math.Abs((fourthSectionRadius * fourthSectionRadius) - (outerChord * outerChord)));
                                firstCutLength = (thirdSectionRadius * Math.Cos(arcPosition / thirdSectionRadius) * Math.Tan(outerCutAngle * toRadians)) + (1.0 / Math.Cos(outerCutAngle * toRadians) * sectionDepth);
                                arcPosition += arcStep;
                                if (firstCutLength > thirdCurveLengths[pointIndex])
                                {
                                    thirdCurveLengths[pointIndex] = firstCutLength;
                                }
                            }
                            pointIndex++;
                        }
                    }
                    if (diameter >= secondDiameter)
                    {
                        pointIndex = 0;
                        arcStep = innerCircumference / 720.0;
                        for (endY = 0.0; endY <= innerCircumference; endY += arcStep)
                        {
                            shiftedOffset = fourthSectionRadius * Math.Cos(endY / fourthSectionRadius);
                            innerChord = fourthSectionRadius * Math.Sin(endY / fourthSectionRadius);
                            sectionDepth = Math.Sqrt((thirdSectionRadius * thirdSectionRadius) - (shiftedOffset * shiftedOffset));
                            secondCutLength = (innerChord * Math.Tan(outerCutAngle * toRadians)) + (1.0 / Math.Cos(outerCutAngle * toRadians) * sectionDepth);
                            fourthCurveLengths[pointIndex] = secondCurveLengths[pointIndex] <= 0.0 ? secondCutLength : -1.0;
                            pointIndex++;
                        }
                        pointIndex = 0;
                        for (endY = 0.0; endY <= innerCircumference; endY += arcStep)
                        {
                            if (fourthCurveLengths[pointIndex] > thirdCurveLengths[pointIndex])
                            {
                                thirdCurveLengths[pointIndex] = fourthCurveLengths[pointIndex];
                            }
                            pointIndex++;
                        }
                    }
                }
                pointIndex = 0;
                arcStep = innerCircumference / 720.0;
                for (endY = 0.0; endY <= innerCircumference; endY += arcStep)
                {
                    if (endY != 0.0 && thirdCurveLengths[pointIndex] > -1.0)
                    {
                        ix = lines[3].Add(new Line(startY, startX, 0.0 - thirdCurveLengths[pointIndex], endY, 4));
                        _ = indices[3].Add(new DrawingObject(2, ix));
                    }
                    startX = endY;
                    startY = 0.0 - thirdCurveLengths[pointIndex];
                    pointIndex++;
                }
                ix = lines[3].Add(new Line(0.0 - thirdCurveLengths[719], secondDiameter * Math.PI, 0.0 - secondLength, secondDiameter * Math.PI, 1));
                _ = indices[3].Add(new DrawingObject(2, ix));
                ix = lines[3].Add(new Line(0.0 - secondLength, secondDiameter * Math.PI, 0.0 - secondLength, 0.0, 4));
                _ = indices[3].Add(new DrawingObject(2, ix));
                ix = lines[3].Add(new Line(0.0 - secondLength, 0.0, 0.0 - thirdCurveLengths[0], 0.0, 1));
                _ = indices[3].Add(new DrawingObject(2, ix));
            }
            if (!(otherDiameter > 0.0))
            {
                return;
            }
            mainRadius = mainDiameter / 2.0;
            innerRadius = otherDiameter / 2.0;
            obliqueCutAngle = 0.0;
            innerCircumference = 2.0 * innerRadius * Math.PI;
            firstSectionRadius = diameter;
            secondSectionRadius = otherDiameter;
            if (otherDiameter > diameter)
            {
                secondSectionRadius = diameter;
                firstSectionRadius = otherDiameter;
            }
            secondSectionRadius /= 2.0;
            firstSectionRadius /= 2.0;
            activeCutAngle = 0.0 - secondSectionDifference;
            _ = 2.0 * secondSectionRadius * Math.PI;
            thirdSectionRadius = otherDiameter;
            fourthSectionRadius = secondDiameter;
            if (secondDiameter > otherDiameter)
            {
                fourthSectionRadius = otherDiameter;
                thirdSectionRadius = secondDiameter;
            }
            fourthSectionRadius /= 2.0;
            thirdSectionRadius /= 2.0;
            outerCutAngle = 0.0 - thirdSectionDifference;
            _ = 2.0 * fourthSectionRadius * Math.PI;
            pointIndex = 0;
            for (endY = 0.0; endY < array.Length; endY++)
            {
                array[pointIndex] = firstCurveLengths[pointIndex] = secondCurveLengths[pointIndex] = 0.0;
                pointIndex++;
            }
            arcLimit = mainRadius * Math.Atan(innerRadius / mainRadius / Math.Sqrt(1.0 - (innerRadius / mainRadius * (innerRadius / mainRadius))));
            arcStep = arcLimit / 180.0;
            pointIndex = 0;
            for (arcPosition = 0.0; arcPosition <= arcLimit * 4.0; arcPosition += arcStep)
            {
                outerChord = mainRadius * Math.Sin(endY / mainRadius);
                sectionDepth = Math.Sqrt(Math.Abs((innerRadius * innerRadius) - (outerChord * outerChord)));
                if (arcPosition <= arcLimit || arcPosition > arcLimit * 3.0)
                {
                    firstCutLength = (mainRadius * Math.Cos(endY / mainRadius) * Math.Tan(0.0 * toRadians)) + (1.0 / Math.Cos(0.0 * toRadians) * sectionDepth);
                }
                else if (arcPosition > arcLimit && arcPosition <= arcLimit * 3.0)
                {
                    firstCutLength = (mainRadius * Math.Cos(endY / mainRadius) * Math.Tan(0.0 * toRadians)) - (1.0 / Math.Cos(0.0 * toRadians) * sectionDepth);
                }
                array[pointIndex] = firstCutLength - branchPosition;
                pointIndex++;
                if (arcPosition + arcStep <= arcLimit || arcPosition + arcStep > arcLimit * 3.0)
                {
                    endY += arcStep;
                }
                else if (arcPosition + arcStep > arcLimit && arcPosition + arcStep <= arcLimit * 3.0)
                {
                    endY -= arcStep;
                }
            }
            if (diameter > 0.0)
            {
                arcLimit = firstSectionRadius * Math.Atan(secondSectionRadius / firstSectionRadius / Math.Sqrt(1.0 - (secondSectionRadius / firstSectionRadius * (secondSectionRadius / firstSectionRadius))));
                arcStep = arcLimit / 180.0;
                pointIndex = 0;
                endY = 0.0 - arcLimit;
                for (arcPosition = 0.0; arcPosition <= arcLimit * 4.0; arcPosition += arcStep)
                {
                    outerChord = firstSectionRadius * Math.Sin(endY / firstSectionRadius);
                    sectionDepth = Math.Sqrt(Math.Abs((secondSectionRadius * secondSectionRadius) - (outerChord * outerChord)));
                    if (arcPosition <= arcLimit * 2.0)
                    {
                        firstCutLength = (firstSectionRadius * Math.Cos(endY / firstSectionRadius) * Math.Tan(activeCutAngle * toRadians)) - (1.0 / Math.Cos(activeCutAngle * toRadians) * sectionDepth);
                    }
                    else if (arcPosition > arcLimit * 2.0)
                    {
                        firstCutLength = (firstSectionRadius * Math.Cos(endY / firstSectionRadius) * Math.Tan(activeCutAngle * toRadians)) + (1.0 / Math.Cos(activeCutAngle * toRadians) * sectionDepth);
                    }
                    firstCurveLengths[pointIndex] = firstCutLength;
                    pointIndex++;
                    if (arcPosition + arcStep < arcLimit * 2.0)
                    {
                        endY += arcStep;
                    }
                    else if (arcPosition + arcStep > arcLimit * 2.0)
                    {
                        endY -= arcStep;
                    }
                }
            }
            if (secondDiameter > 0.0)
            {
                arcLimit = thirdSectionRadius * Math.Atan(fourthSectionRadius / thirdSectionRadius / Math.Sqrt(1.0 - (fourthSectionRadius / thirdSectionRadius * (fourthSectionRadius / thirdSectionRadius))));
                arcStep = arcLimit / 180.0;
                pointIndex = 0;
                endY = 0.0 - arcLimit;
                for (arcPosition = 0.0; arcPosition <= arcLimit * 4.0; arcPosition += arcStep)
                {
                    outerChord = thirdSectionRadius * Math.Sin(endY / thirdSectionRadius);
                    sectionDepth = Math.Sqrt(Math.Abs((fourthSectionRadius * fourthSectionRadius) - (outerChord * outerChord)));
                    if (arcPosition <= arcLimit * 2.0)
                    {
                        firstCutLength = (thirdSectionRadius * Math.Cos(endY / thirdSectionRadius) * Math.Tan(activeCutAngle * toRadians)) + (1.0 / Math.Cos(activeCutAngle * toRadians) * sectionDepth);
                    }
                    else if (arcPosition > arcLimit * 2.0)
                    {
                        firstCutLength = (thirdSectionRadius * Math.Cos(endY / thirdSectionRadius) * Math.Tan(activeCutAngle * toRadians)) - (1.0 / Math.Cos(activeCutAngle * toRadians) * sectionDepth);
                    }
                    secondCurveLengths[pointIndex] = firstCutLength;
                    pointIndex++;
                    if (arcPosition + arcStep < arcLimit * 2.0)
                    {
                        endY += arcStep;
                    }
                    else if (arcPosition + arcStep > arcLimit * 2.0)
                    {
                        endY -= arcStep;
                    }
                }
            }
            pointIndex = 0;
            arcStep = innerCircumference / 720.0;
            for (endY = 0.0; endY <= innerCircumference; endY += arcStep)
            {
                shiftedOffset = innerRadius * Math.Cos((endY + (innerCircumference / 4.0)) / innerRadius);
                innerChord = innerRadius * Math.Sin((endY + (innerCircumference / 4.0)) / innerRadius);
                sectionDepth = Math.Sqrt((mainRadius * mainRadius) - (shiftedOffset * shiftedOffset));
                secondCutLength = (innerChord * Math.Tan(obliqueCutAngle * toRadians)) + (1.0 / Math.Cos(obliqueCutAngle * toRadians) * sectionDepth);
                thirdCurveLengths[pointIndex] = array[pointIndex] <= 0.0 ? secondCutLength : -1.0;
                pointIndex++;
            }
            if (diameter > 0.0)
            {
                if (diameter < otherDiameter)
                {
                    arcLimit = firstSectionRadius * Math.Atan(secondSectionRadius / firstSectionRadius / Math.Sqrt(1.0 - (secondSectionRadius / firstSectionRadius * (secondSectionRadius / firstSectionRadius))));
                    pointIndex = 0;
                    arcPosition = 0.0 - arcLimit;
                    arcStep = innerCircumference / 720.0;
                    for (endY = 0.0; endY <= innerCircumference; endY += arcStep)
                    {
                        if (endY >= (innerCircumference / 4.0) - arcLimit && endY <= (innerCircumference / 4.0) + arcLimit)
                        {
                            outerChord = firstSectionRadius * Math.Sin(arcPosition / firstSectionRadius);
                            sectionDepth = Math.Sqrt(Math.Abs((secondSectionRadius * secondSectionRadius) - (outerChord * outerChord)));
                            firstCutLength = (firstSectionRadius * Math.Cos(arcPosition / firstSectionRadius) * Math.Tan((0.0 - activeCutAngle) * toRadians)) + (1.0 / Math.Cos((0.0 - activeCutAngle) * toRadians) * sectionDepth);
                            arcPosition += arcStep;
                            if (firstCutLength > thirdCurveLengths[pointIndex])
                            {
                                thirdCurveLengths[pointIndex] = firstCutLength;
                            }
                        }
                        pointIndex++;
                    }
                }
                if (diameter >= otherDiameter)
                {
                    pointIndex = 0;
                    arcStep = innerCircumference / 720.0;
                    for (endY = 0.0; endY <= innerCircumference; endY += arcStep)
                    {
                        shiftedOffset = secondSectionRadius * Math.Cos(endY / secondSectionRadius);
                        innerChord = secondSectionRadius * Math.Sin(endY / secondSectionRadius);
                        sectionDepth = Math.Sqrt((firstSectionRadius * firstSectionRadius) - (shiftedOffset * shiftedOffset));
                        secondCutLength = (innerChord * Math.Tan((0.0 - activeCutAngle) * toRadians)) + (1.0 / Math.Cos((0.0 - activeCutAngle) * toRadians) * sectionDepth);
                        fourthCurveLengths[pointIndex] = firstCurveLengths[pointIndex] <= 0.0 ? secondCutLength : -1.0;
                        pointIndex++;
                    }
                    pointIndex = 0;
                    for (endY = 0.0; endY <= innerCircumference; endY += arcStep)
                    {
                        if (fourthCurveLengths[pointIndex] > thirdCurveLengths[pointIndex])
                        {
                            thirdCurveLengths[pointIndex] = fourthCurveLengths[pointIndex];
                        }
                        pointIndex++;
                    }
                }
            }
            if (secondDiameter > 0.0)
            {
                if (secondDiameter < otherDiameter)
                {
                    arcLimit = thirdSectionRadius * Math.Atan(fourthSectionRadius / thirdSectionRadius / Math.Sqrt(1.0 - (fourthSectionRadius / thirdSectionRadius * (fourthSectionRadius / thirdSectionRadius))));
                    pointIndex = 0;
                    arcPosition = 0.0 - arcLimit;
                    arcStep = innerCircumference / 720.0;
                    for (endY = 0.0; endY <= innerCircumference; endY += arcStep)
                    {
                        if (endY >= (innerCircumference / 4.0 * 3.0) - arcLimit && endY <= (innerCircumference / 4.0 * 3.0) + arcLimit)
                        {
                            outerChord = thirdSectionRadius * Math.Sin(arcPosition / thirdSectionRadius);
                            sectionDepth = Math.Sqrt(Math.Abs((fourthSectionRadius * fourthSectionRadius) - (outerChord * outerChord)));
                            firstCutLength = (thirdSectionRadius * Math.Cos(arcPosition / thirdSectionRadius) * Math.Tan((0.0 - outerCutAngle) * toRadians)) + (1.0 / Math.Cos((0.0 - outerCutAngle) * toRadians) * sectionDepth);
                            arcPosition += arcStep;
                            if (firstCutLength > thirdCurveLengths[pointIndex])
                            {
                                thirdCurveLengths[pointIndex] = firstCutLength;
                            }
                        }
                        pointIndex++;
                    }
                }
                if (secondDiameter >= otherDiameter)
                {
                    pointIndex = 0;
                    arcStep = innerCircumference / 720.0;
                    for (endY = 0.0; endY <= innerCircumference; endY += arcStep)
                    {
                        shiftedOffset = fourthSectionRadius * Math.Cos(endY / fourthSectionRadius);
                        innerChord = fourthSectionRadius * Math.Sin(endY / fourthSectionRadius);
                        sectionDepth = Math.Sqrt((thirdSectionRadius * thirdSectionRadius) - (shiftedOffset * shiftedOffset));
                        secondCutLength = (innerChord * Math.Tan(outerCutAngle * toRadians)) + (1.0 / Math.Cos(outerCutAngle * toRadians) * sectionDepth);
                        fourthCurveLengths[pointIndex] = secondCurveLengths[pointIndex] <= 0.0 ? secondCutLength : -1.0;
                        pointIndex++;
                    }
                    pointIndex = 0;
                    for (endY = 0.0; endY <= innerCircumference; endY += arcStep)
                    {
                        if (fourthCurveLengths[pointIndex] > thirdCurveLengths[pointIndex])
                        {
                            thirdCurveLengths[pointIndex] = fourthCurveLengths[pointIndex];
                        }
                        pointIndex++;
                    }
                }
            }
            pointIndex = 0;
            arcStep = innerCircumference / 720.0;
            for (endY = 0.0; endY <= innerCircumference; endY += arcStep)
            {
                if (endY != 0.0 && thirdCurveLengths[pointIndex] > -1.0)
                {
                    ix = lines[2].Add(new Line(startY, startX, 0.0 - thirdCurveLengths[pointIndex], endY, 3));
                    _ = indices[2].Add(new DrawingObject(2, ix));
                }
                startX = endY;
                startY = 0.0 - thirdCurveLengths[pointIndex];
                pointIndex++;
            }
            ix = lines[2].Add(new Line(0.0 - thirdCurveLengths[719], otherDiameter * Math.PI, 0.0 - otherLength, otherDiameter * Math.PI, 1));
            _ = indices[2].Add(new DrawingObject(2, ix));
            ix = lines[2].Add(new Line(0.0 - otherLength, otherDiameter * Math.PI, 0.0 - otherLength, 0.0, 3));
            _ = indices[2].Add(new DrawingObject(2, ix));
            ix = lines[2].Add(new Line(0.0 - otherLength, 0.0, 0.0 - thirdCurveLengths[0], 0.0, 1));
            _ = indices[2].Add(new DrawingObject(2, ix));
        }

        public static void CalculateMultiPipeConnection(double mainDiameter, double mainLength, double branchPosition, Branch[] branches, double otherDiameter, double otherAngle, ArrayList[] lines, ArrayList[] indices)
        {
            double radius = mainDiameter / 2.0;
            AddMainDevelopment(radius, mainLength, branchPosition, branches, lines[0], indices[0]);
            for (int i = 0; i < branches.Length; i++)
            {
                (double circumference, List<(double Along, double Depth)> profile) = JointProfile(radius, branches, i);
                double lowest = AddJoint(profile, i + 2, lines[i + 1], indices[i + 1]);
                double diameter = branches[i].Diameter;
                double slope = (0.0 - (90.0 - (branches[i].Angle - otherAngle))) * ToRadians;
                List<(double Along, double Depth)> end = [];
                for (double along = 0.0; along <= circumference; along += circumference / 720.0)
                {
                    end.Add((along, SaddleDepth(along, diameter / 2.0, otherDiameter / 2.0, slope)));
                }
                AddShapedEnd(profile, end, lowest, branches[i].Length, circumference, i + 2, lines[i + 1], indices[i + 1]);
            }
        }

        public static void CalculatePlaneConnection(double mainDiameter, double mainLength, double branchPosition, Branch[] branches, double otherAngle, ArrayList[] lines, ArrayList[] indices)
        {
            double radius = mainDiameter / 2.0;
            AddMainDevelopment(radius, mainLength, branchPosition, branches, lines[0], indices[0]);
            for (int i = 0; i < branches.Length; i++)
            {
                (double circumference, List<(double Along, double Depth)> profile) = JointProfile(radius, branches, i);
                double lowest = AddJoint(profile, i + 2, lines[i + 1], indices[i + 1]);
                double diameter = branches[i].Diameter;
                double slope = (90.0 - (branches[i].Angle - otherAngle)) * ToRadians;
                double perDegree = Math.PI * 2.0 * (diameter / 2.0) / 360.0;
                List<(double Along, double Depth)> end = [];
                for (int degrees = 0; degrees <= 360; degrees += 10)
                {
                    double depth = diameter / 2.0 * Math.Cos((degrees + 90.0) * ToRadians) * Math.Tan(slope);
                    end.Add((degrees * perDegree, depth));
                }
                AddShapedEnd(profile, end, lowest, branches[i].Length, circumference, 2, lines[i + 1], indices[i + 1]);
            }
        }

        private static void AddLine(ArrayList lines, ArrayList indices, Line line)
        {
            _ = indices.Add(new DrawingObject(2, lines.Add(line)));
        }

        // The holes of all three branches and the outline of the unrolled main pipe.
        private static void AddMainDevelopment(double radius, double mainLength, double branchPosition, Branch[] branches, ArrayList lines, ArrayList indices)
        {
            AddHoles([.. branches.Select((branch, i) =>
                Hole(radius, branch.Diameter / 2.0, 90.0 - branch.Angle, branchPosition, 0.0, 360.0, i + 2, false))], lines, indices);
            AddMainOutline(radius, mainLength, branchPosition, lines, indices);
        }

        private static void AddMainOutline(double radius, double mainLength, double branchPosition, ArrayList lines, ArrayList indices)
        {
            double around = Math.PI * 2.0 * radius;
            double far = 0.0 - branchPosition - (mainLength - branchPosition);
            AddLine(lines, indices, new Line(0.0, 0.0, 0.0, around, 1));
            AddLine(lines, indices, new Line(0.0, around, far, around, 1));
            AddLine(lines, indices, new Line(far, around, far, 0.0, 0));
            AddLine(lines, indices, new Line(far, 0.0, 0.0, 0.0, 1));
        }

        // The hole a branch, leaning by "lean" degrees from square, cuts into the unrolled main pipe.
        private static List<Line> Hole(double radius, double branchRadius, double lean, double branchPosition, double shift, double steps, int color, bool onlyBeforeAxis)
        {
            double half = radius * Math.Atan(branchRadius / radius / Math.Sqrt(1.0 - (branchRadius / radius * (branchRadius / radius))));
            double step = half / steps;
            double slope = lean * ToRadians;
            double startX = 0.0;
            double startY = 0.0;
            List<Line> hole = [];

            void Next(double along, double side, bool draw)
            {
                double across = radius * Math.Sin(along / radius);
                double depth = Math.Sqrt(Math.Abs((branchRadius * branchRadius) - (across * across)));
                double x = (radius * Math.Cos(along / radius) * Math.Tan(slope)) + (side * (1.0 / Math.Cos(slope) * depth)) - branchPosition;
                double y = along + (Math.PI * 2.0 * radius / 2.0) + shift;
                if (draw && (!onlyBeforeAxis || x < 0.0))
                {
                    hole.Add(new Line(startX, startY, x, y, color));
                }
                startX = x;
                startY = y;
            }

            for (double along = -1.0 * half; along <= half; along += step)
            {
                Next(along, 1.0, along != -1.0 * half);
            }
            for (double along = half; along >= -1.0 * half; along -= step)
            {
                Next(along, -1.0, true);
            }
            // The last step rarely lands exactly on the start, so close the hole.
            onlyBeforeAxis = false;
            Next(-1.0 * half, -1.0, true);
            return hole;
        }

        // Adds the holes of the branches. Branches that lean on each other share one opening, so the torch must follow the
        // outline around all of them and never cross metal that is already gone. A hole that stands alone is left as it is.
        private static void AddHoles(List<List<Line>> holes, ArrayList lines, ArrayList indices)
        {
            Dictionary<Coordinate, int> owners = [];
            List<Region> regions = [];
            List<(int First, List<Line> Outline)> outlines = [];
            for (int i = 0; i < holes.Count; i++)
            {
                List<Line> hole = holes[i];
                if (!IsChain(hole))
                {
                    outlines.Add((i, hole));
                    continue;
                }
                Coordinate[] ring = [.. hole.Select(line => new Coordinate(line.GetStartPointX, line.GetStartPointY)),
                    new Coordinate(hole[0].GetStartPointX, hole[0].GetStartPointY)];
                foreach (Coordinate point in ring)
                {
                    _ = owners.TryAdd(point, i);
                }
                regions.Add(new Polygon(new LinearRing(ring)));
            }

            Region openings = OverlayNGRobust.Union(regions);
            for (int i = 0; i < openings.NumGeometries; i++)
            {
                Coordinate[] ring = ((Polygon)openings.GetGeometryN(i)).ExteriorRing.Coordinates;
                int[] members = [.. ring.Where(owners.ContainsKey).Select(point => owners[point]).Distinct()];
                outlines.Add((members.Min(), members.Length == 1 ? holes[members[0]] : Outline(ring, members[0])));
            }

            foreach (Line line in outlines.OrderBy(outline => outline.First).SelectMany(outline => outline.Outline))
            {
                AddLine(lines, indices, line);
            }

            static bool IsChain(List<Line> hole)
            {
                return hole.Count > 2 && hole.Zip(hole.Skip(1)).All(pair =>
                    pair.First.GetEndPointX == pair.Second.GetStartPointX && pair.First.GetEndPointY == pair.Second.GetStartPointY);
            }

            // Every edge keeps the colour of the branch it belongs to. Only the points where two holes cross have no owner.
            List<Line> Outline(Coordinate[] ring, int owner)
            {
                List<Line> outline = [];
                for (int i = 1; i < ring.Length; i++)
                {
                    if (owners.TryGetValue(ring[i], out int end))
                    {
                        owner = end;
                    }
                    else if (owners.TryGetValue(ring[i - 1], out int start))
                    {
                        owner = start;
                    }
                    outline.Add(new Line(ring[i - 1].X, ring[i - 1].Y, ring[i].X, ring[i].Y, holes[owner][0].GetRenk));
                }
                return outline;
            }
        }

        // Depth at which the wall of a pipe of radius "radius", at "along" on its circumference, meets a pipe of radius "otherRadius".
        private static double SaddleDepth(double along, double radius, double otherRadius, double slope)
        {
            double u = radius * Math.Cos(along / radius);
            double v = radius * Math.Sin(along / radius);
            return (v * Math.Tan(slope)) + (1.0 / Math.Cos(slope) * Math.Sqrt((otherRadius * otherRadius) - (u * u)));
        }

        // The end of one branch where it meets the main pipe and the two other branches.
        private static (double Circumference, List<(double Along, double Depth)> Profile) JointProfile(double mainRadius, Branch[] branches, int index)
        {
            double angle = 90.0 - (branches[1].Angle - branches[0].Angle);
            double otherAngle = 90.0 - (branches[2].Angle - branches[1].Angle);
            double secondAngle = 90.0 - (branches[2].Angle - branches[0].Angle);

            // The first branch gives way to the second only where the second one's hole does not reach past its own.
            double InnerEdge(Branch branch)
            {
                double slope = (90.0 - branch.Angle) * ToRadians;
                return (mainRadius * Math.Tan(slope)) - (1.0 / Math.Cos(slope) * (branch.Diameter / 2.0));
            }

            (Neighbour First, Neighbour Second) = index switch
            {
                0 => (new Neighbour(branches[1].Diameter, angle, 0.0 - angle, 3.0, InnerEdge(branches[1]) <= InnerEdge(branches[0])),
                      new Neighbour(branches[2].Diameter, secondAngle, 0.0 - secondAngle, 3.0)),
                1 => (new Neighbour(branches[0].Diameter, angle, angle, 1.0),
                      new Neighbour(branches[2].Diameter, otherAngle, 0.0 - otherAngle, 3.0)),
                _ => (new Neighbour(branches[1].Diameter, otherAngle, otherAngle, 1.0),
                      new Neighbour(branches[0].Diameter, secondAngle, secondAngle, 3.0)),
            };

            double diameter = branches[index].Diameter;
            double radius = diameter / 2.0;
            double circumference = 2.0 * radius * Math.PI;
            double slope = (90.0 - branches[index].Angle) * ToRadians;
            Func<double, double, double> first = Meeting(First, diameter, circumference);
            Func<double, double, double> second = Meeting(Second, diameter, circumference);
            List<(double Along, double Depth)> profile = [];
            for (double along = 0.0; along <= circumference; along += circumference / 720.0)
            {
                double depth = SaddleDepth(along, radius, mainRadius, slope);
                depth = first(along, depth);
                depth = second(along, depth);
                profile.Add((along, depth));
            }
            return (circumference, profile);
        }

        // Returns a function that raises the depth at a point of the joint to where the neighbouring branch is in the way.
        private static Func<double, double, double> Meeting(Neighbour neighbour, double diameter, double circumference)
        {
            double small = Math.Min(diameter, neighbour.Diameter) / 2.0;
            double big = Math.Max(diameter, neighbour.Diameter) / 2.0;
            double step = circumference / 720.0;
            if (diameter > neighbour.Diameter)
            {
                // The neighbour is thinner: it only touches a window around one side of this branch.
                double half = big * Math.Atan(small / big / Math.Sqrt(Math.Abs(1.0 - (small / big * (small / big)))));
                double center = circumference / 4.0 * neighbour.Quarter;
                double slope = neighbour.Angle * ToRadians;
                double cursor = 0.0 - half;
                return (along, depth) =>
                {
                    if (!neighbour.Applies || along < center - half || along > center + half)
                    {
                        return depth;
                    }
                    double across = big * Math.Sin(cursor / big);
                    double reach = (big * Math.Cos(cursor / big) * Math.Tan(slope)) + (1.0 / Math.Cos(slope) * Math.Sqrt(Math.Abs((small * small) - (across * across))));
                    cursor += step;
                    return depth <= reach ? reach : depth;
                };
            }

            double fullSlope = neighbour.FullAngle * ToRadians;
            return (along, depth) =>
            {
                double reach = SaddleDepth(along, small, big, fullSlope);
                return depth <= reach ? reach : depth;
            };
        }

        // Draws the joint and returns its lowest depth, the zero line of the branch development.
        private static double AddJoint(List<(double Along, double Depth)> profile, int color, ArrayList lines, ArrayList indices)
        {
            double lowest = profile.Min(point => point.Depth);
            for (int i = 1; i < profile.Count; i++)
            {
                AddLine(lines, indices, new Line(lowest - profile[i - 1].Depth, profile[i - 1].Along, lowest - profile[i].Depth, profile[i].Along, color));
            }
            return lowest;
        }

        // The far end of a branch that meets another pipe instead of being cut square.
        private static void AddShapedEnd(List<(double Along, double Depth)> joint, List<(double Along, double Depth)> end, double lowest, double length, double circumference, int color, ArrayList lines, ArrayList indices)
        {
            for (int i = 1; i < end.Count; i++)
            {
                AddLine(lines, indices, new Line(end[i - 1].Depth - length + lowest, end[i - 1].Along, end[i].Depth - length + lowest, end[i].Along, color));
            }
            AddLine(lines, indices, new Line(lowest - joint[^1].Depth, circumference, 0.0 - (length - lowest - end[^1].Depth), circumference, 1));
            AddLine(lines, indices, new Line(0.0 - (length - lowest - end[0].Depth), 0.0, lowest - joint[0].Depth, 0.0, 1));
        }

        internal static bool IsCutLine(Line line)
        {
            return line.GetRenk != 1 && (line.GetStartPointX != line.GetEndPointX || line.GetStartPointY != line.GetEndPointY);
        }

        internal static void WriteDxf(Stream stream, IEnumerable<Line> lines)
        {
            using StreamWriter writer = new(stream, new System.Text.UTF8Encoding(false), 1024, leaveOpen: true);
            Pair(0, "SECTION");
            Pair(2, "ENTITIES");
            bool open = false;
            double previousX = 0;
            double previousY = 0;
            foreach (Line line in lines)
            {
                double x1 = line.GetStartPointX;
                double y1 = line.GetStartPointY;
                double x2 = line.GetEndPointX;
                double y2 = line.GetEndPointY;
                if (!IsCutLine(line))
                {
                    continue;
                }

                if (!open || x1 != previousX || y1 != previousY)
                {
                    EndPolyline();
                    Pair(0, "POLYLINE");
                    Pair(8, "0");
                    Pair(66, "1");
                    Pair(10, "0.0");
                    Pair(20, "0.0");
                    Pair(30, "0.0");
                    Vertex(x1, y1);
                    open = true;
                }
                Vertex(x2, y2);
                previousX = x2;
                previousY = y2;
            }
            EndPolyline();
            Pair(0, "ENDSEC");
            Pair(0, "EOF");

            void EndPolyline()
            {
                if (!open)
                {
                    return;
                }

                Pair(0, "SEQEND");
                Pair(8, "0");
            }

            void Vertex(double x, double y)
            {
                Pair(0, "VERTEX");
                Pair(8, "0");
                Pair(10, x.ToString("0.######", CultureInfo.InvariantCulture));
                Pair(20, y.ToString("0.######", CultureInfo.InvariantCulture));
                Pair(30, "0");
            }

            void Pair(int code, string value)
            {
                writer.WriteLine(code);
                writer.WriteLine(value);
            }
        }
    }
}
