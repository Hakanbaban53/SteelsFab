using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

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

        public void CalculatePipeOnFlatSurface(double Diameter, double clength, double Angle, ArrayList drwList, ArrayList objIdentifier, ArrayList drwList2, ArrayList objIdentifier2)
        {
            if (!double.IsFinite(Diameter) || Diameter <= 0 || !double.IsFinite(clength) || clength <= 0 ||
                !double.IsFinite(Angle) || Angle < 0 || Angle >= 90)
            {
                throw new ArgumentOutOfRangeException(nameof(Angle), "The flat-surface pipe angle must be in the range [0, 90) degrees.");
            }
            double num = Diameter / 2.0;
            double angleRadians = Angle * ToRadian;
            double num2;
            double startY = 0.0;
            double num4 = 0.0;
            double num5;
            double num6;
            double num7;
            double num9 = Angle == 0.0 ? 0.0 : Diameter * Math.Tan(angleRadians);
            double num10 = 0.0;
            int ix;
            for (num2 = 0.0; num2 <= 360.0; num2++)
            {
                num7 = num2 * 0.0174532925;
                num5 = num * Math.Cos(num7) / Math.Cos(Angle * 0.0174532925);
                num6 = num * Math.Sin(num7);
                if (num2 == 0.0)
                {
                    num10 = num5;
                }
                if (num2 != 0.0)
                {
                    ix = drwList.Add(new Line(num4 - num, startY + num10, num6 - num, num5 + num10, 0));
                    _ = objIdentifier.Add(new DrawingObject(2, ix));
                }
                num4 = num6;
                startY = num5;
            }
            startY = 0.0;
            ix = drwList2.Add(new Line(0.0, Math.PI * 2.0 * num, 0.0, 0.0));
            _ = objIdentifier2.Add(new DrawingObject(2, ix));
            ix = drwList2.Add(new Line(0.0, 0.0, 0.0 - clength + num9, 0.0, 1));
            _ = objIdentifier2.Add(new DrawingObject(2, ix));
            double curveScale = num * Math.Abs(Math.Tan(angleRadians));
            // Chord error for R*cos(theta)*tan(angle) is bounded by R*|tan(angle)|*h^2/8.
            // Keep the development within the 0.05 mm geometric budget used by this path.
            int sampleCount = curveScale == 0.0
                ? 1
                : Math.Max(1, (int)Math.Ceiling(2.0 * Math.PI / Math.Sqrt(8.0 * 0.05 / curveScale)));
            num4 = -num * Math.Tan(angleRadians);
            for (int sample = 1; sample <= sampleCount; sample++)
            {
                num7 = 2.0 * Math.PI * sample / sampleCount;
                num5 = -num * Math.Cos(num7) * Math.Tan(angleRadians);
                ix = drwList2.Add(new Line(0.0 - num4 - (clength - (num9 / 2.0)), startY,
                    0.0 - num5 - (clength - (num9 / 2.0)), num7 * num, 0));
                _ = objIdentifier2.Add(new DrawingObject(2, ix));
                num4 = num5;
                startY = num7 * num;
            }
            ix = drwList2.Add(new Line(0.0 - clength + num9, Math.PI * 2.0 * num, 0.0, Math.PI * 2.0 * num, 1));
            _ = objIdentifier2.Add(new DrawingObject(2, ix));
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

        public void CalculateTwoPieceElbow(double Diameter, double Angle, double alength, double blength, ArrayList drwList, ArrayList objIdentifier, ArrayList drwList2, ArrayList objIdentifier2)
        {
            double num = Diameter / 2.0;
            double num2;
            double startY;
            double num4;
            double num5;
            double num6;
            double num7 = Math.PI * 2.0 * num / 360.0;
            Circumference = Math.PI * 2.0 * num;
            PipeLength = alength;
            Angle = 90.0 - (Angle / 2.0);
            double num8 = Diameter / Math.Tan((90.0 - Angle) * 0.0174532925);
            startY = 0.0;
            num4 = 0.0;
            int ix = drwList.Add(new Line(0.0, Math.PI * 2.0 * num, 0.0, 0.0));
            _ = objIdentifier.Add(new DrawingObject(2, ix));
            ix = drwList.Add(new Line(0.0, 0.0, 0.0 - alength + num8, 0.0, 1));
            _ = objIdentifier.Add(new DrawingObject(2, ix));
            ix = drwList2.Add(new Line(0.0, Math.PI * 2.0 * num, 0.0, 0.0));
            _ = objIdentifier2.Add(new DrawingObject(2, ix));
            ix = drwList2.Add(new Line(0.0, 0.0, 0.0 - blength + num8, 0.0, 1));
            _ = objIdentifier2.Add(new DrawingObject(2, ix));
            for (num2 = 0.0; num2 <= 360.0; num2++)
            {
                num6 = num2 * 0.0174532925;
                num5 = -1.0 * (num * Math.Cos(num6)) * Math.Tan(Angle * 0.0174532925);
                if (num2 != 0.0)
                {
                    ix = drwList.Add(new Line(0.0 - num4 - (alength - (num8 / 2.0)), startY, 0.0 - num5 - (alength - (num8 / 2.0)), num2 * num7, 0));
                    _ = objIdentifier.Add(new DrawingObject(2, ix));
                    ix = drwList2.Add(new Line(0.0 - num4 - (blength - (num8 / 2.0)), startY, 0.0 - num5 - (blength - (num8 / 2.0)), num2 * num7, 0));
                    _ = objIdentifier2.Add(new DrawingObject(2, ix));
                }
                num4 = num5;
                startY = num2 * num7;
            }
            ix = drwList.Add(new Line(0.0 - alength + num8, Math.PI * 2.0 * num, 0.0, Math.PI * 2.0 * num, 1));
            _ = objIdentifier.Add(new DrawingObject(2, ix));
            ix = drwList2.Add(new Line(0.0 - blength + num8, Math.PI * 2.0 * num, 0.0, Math.PI * 2.0 * num, 1));
            _ = objIdentifier2.Add(new DrawingObject(2, ix));
        }

        public static void CalculateMultiPieceElbow(double Diameter, double Angle, double ParcaSayisi, double dlength, double elength, double rlength, ArrayList drwList, ArrayList objIdentifier, ArrayList drwList2, ArrayList objIdentifier2, ArrayList drwList3, ArrayList objIdentifier3)
        {
            double num = Diameter / 2.0;
            double num2;
            double startY;
            double num4;
            double num5;
            double num6;
            double num7 = Math.PI * 2.0 * num / 360.0;
            Angle /= (ParcaSayisi * 2.0) + 2.0;
            double num8 = dlength;
            double num9 = elength;
            rlength = (rlength + num) * Math.Sin(Angle * 0.0174532925);
            double num10 = Diameter / Math.Tan((90.0 - Angle) * 0.0174532925);
            startY = 0.0;
            num4 = 0.0;
            int ix = drwList.Add(new Line(0.0, Math.PI * 2.0 * num, 0.0, 0.0));
            _ = objIdentifier.Add(new DrawingObject(2, ix));
            ix = drwList.Add(new Line(0.0, 0.0, 0.0 - num8 + num10, 0.0, 0));
            _ = objIdentifier.Add(new DrawingObject(2, ix));
            ix = drwList3.Add(new Line(0.0, Math.PI * 2.0 * num, 0.0, 0.0));
            _ = objIdentifier3.Add(new DrawingObject(2, ix));
            ix = drwList3.Add(new Line(0.0, 0.0, 0.0 - num9 + num10, 0.0, 0));
            _ = objIdentifier3.Add(new DrawingObject(2, ix));
            for (num2 = 0.0; num2 <= 360.0; num2++)
            {
                num6 = num2 * 0.0174532925;
                num5 = num * Math.Cos(num6) * Math.Tan(Angle * 0.0174532925);
                if (num2 != 0.0)
                {
                    ix = drwList2.Add(new Line(0.0 - num4 - (num10 / 2.0), startY, 0.0 - num5 - (num10 / 2.0), num2 * num7, 0));
                    _ = objIdentifier2.Add(new DrawingObject(2, ix));
                }
                num4 = num5;
                startY = num2 * num7;
            }
            ix = drwList2.Add(new Line(0.0 - num10, Math.PI * 2.0 * num, ((0.0 - rlength) * 2.0) + num10, Math.PI * 2.0 * num, 0));
            _ = objIdentifier2.Add(new DrawingObject(2, ix));
            startY = 0.0;
            num4 = 0.0;
            for (num2 = 0.0; num2 <= 360.0; num2++)
            {
                num6 = num2 * 0.0174532925;
                num5 = -1.0 * (num * Math.Cos(num6)) * Math.Tan(Angle * 0.0174532925);
                if (num2 != 0.0)
                {
                    ix = drwList.Add(new Line(0.0 - num4 - (num8 - (num10 / 2.0)), startY, 0.0 - num5 - (num8 - (num10 / 2.0)), num2 * num7, 0));
                    _ = objIdentifier.Add(new DrawingObject(2, ix));
                    ix = drwList2.Add(new Line(0.0 - num4 - ((rlength * 2.0) - (num10 / 2.0)), startY, 0.0 - num5 - ((rlength * 2.0) - (num10 / 2.0)), num2 * num7, 0));
                    _ = objIdentifier2.Add(new DrawingObject(2, ix));
                    ix = drwList3.Add(new Line(0.0 - num4 - (num9 - (num10 / 2.0)), startY, 0.0 - num5 - (num9 - (num10 / 2.0)), num2 * num7, 0));
                    _ = objIdentifier3.Add(new DrawingObject(2, ix));
                }
                num4 = num5;
                startY = num2 * num7;
            }
            ix = drwList.Add(new Line(0.0 - num8 + num10, Math.PI * 2.0 * num, 0.0, Math.PI * 2.0 * num, 0));
            _ = objIdentifier.Add(new DrawingObject(2, ix));
            ix = drwList2.Add(new Line(((0.0 - rlength) * 2.0) + num10, 0.0, 0.0 - num10, 0.0, 0));
            _ = objIdentifier2.Add(new DrawingObject(2, ix));
            ix = drwList3.Add(new Line(0.0 - num9 + num10, Math.PI * 2.0 * num, 0.0, Math.PI * 2.0 * num, 0));
            _ = objIdentifier3.Add(new DrawingObject(2, ix));
        }

        public static void CalculateYConnection(double Diameter, double Blength, double Clength, double Dlength, double EAngle, double FAngle, ArrayList drwList, ArrayList objIdentifier, ArrayList drwList2, ArrayList objIdentifier2, ArrayList drwList3, ArrayList objIdentifier3)
        {
            double num = Diameter / 2.0;
            double num2;
            double startY;
            double num4;
            double num5 = 0.0;
            double num6 = 0.0;
            double num7;
            double num8;
            double num9;
            double num10;
            double num11 = Math.PI * 2.0 * num / 360.0;
            double num12;
            double num13;
            double num14;
            num12 = 90.0 - (FAngle / 2.0);
            num13 = 90.0 - (EAngle / 2.0);
            num14 = 90.0 - ((360.0 - (EAngle + FAngle)) / 2.0);
            double num15 = Diameter / Math.Tan((90.0 - num12) * 0.0174532925);
            double num16 = Diameter / Math.Tan((90.0 - num13) * 0.0174532925);
            double num17 = Diameter / Math.Tan((90.0 - num14) * 0.0174532925);
            startY = 0.0;
            num4 = 0.0;
            int ix = drwList.Add(new Line(0.0, Math.PI * 2.0 * num, 0.0, 0.0));
            _ = objIdentifier.Add(new DrawingObject(2, ix));
            ix = drwList.Add(new Line(0.0, 0.0, 0.0 - Blength + (num15 / 2.0), 0.0, 1));
            _ = objIdentifier.Add(new DrawingObject(2, ix));
            ix = drwList2.Add(new Line(0.0, Math.PI * 2.0 * num, 0.0, 0.0));
            _ = objIdentifier2.Add(new DrawingObject(2, ix));
            ix = drwList2.Add(new Line(0.0, 0.0, 0.0 - Dlength + (num17 / 2.0), 0.0, 1));
            _ = objIdentifier2.Add(new DrawingObject(2, ix));
            ix = drwList3.Add(new Line(0.0, Math.PI * 2.0 * num, 0.0, 0.0));
            _ = objIdentifier3.Add(new DrawingObject(2, ix));
            ix = drwList3.Add(new Line(0.0, 0.0, 0.0 - Clength + (num16 / 2.0), 0.0, 1));
            _ = objIdentifier3.Add(new DrawingObject(2, ix));
            for (num2 = 0.0; num2 <= 360.0; num2++)
            {
                num10 = num2 * 0.0174532925;
                if (num2 is < 90.0 or > 270.0)
                {
                    num7 = -1.0 * (num * Math.Cos(num10)) * Math.Tan(num12 * 0.0174532925);
                    num8 = -1.0 * (num * Math.Cos(num10)) * Math.Tan(num13 * 0.0174532925);
                    num9 = -1.0 * (num * Math.Cos(num10)) * Math.Tan(num14 * 0.0174532925);
                    if (num2 != 0.0)
                    {
                        ix = drwList.Add(new Line(0.0 - num4 - Blength, startY, 0.0 - num7 - Blength, num2 * num11, 0));
                        _ = objIdentifier.Add(new DrawingObject(2, ix));
                        ix = drwList2.Add(new Line(0.0 - num6 - Dlength, startY, 0.0 - num9 - Dlength, num2 * num11, 0));
                        _ = objIdentifier2.Add(new DrawingObject(2, ix));
                        ix = drwList3.Add(new Line(0.0 - num5 - Clength, startY, 0.0 - num8 - Clength, num2 * num11, 0));
                        _ = objIdentifier3.Add(new DrawingObject(2, ix));
                    }
                }
                else
                {
                    num7 = num * Math.Cos(num10) * Math.Tan(num13 * 0.0174532925);
                    num8 = num * Math.Cos(num10) * Math.Tan(num12 * 0.0174532925);
                    num9 = num * Math.Cos(num10) * Math.Tan(num14 * 0.0174532925);
                    ix = drwList.Add(new Line(0.0 - num4 - Blength, startY, 0.0 - num7 - Blength, num2 * num11, 0));
                    _ = objIdentifier.Add(new DrawingObject(2, ix));
                    ix = drwList2.Add(new Line(0.0 - num5 - Dlength, startY, 0.0 - num8 - Dlength, num2 * num11, 0));
                    _ = objIdentifier2.Add(new DrawingObject(2, ix));
                    ix = drwList3.Add(new Line(0.0 - num6 - Clength, startY, 0.0 - num9 - Clength, num2 * num11, 0));
                    _ = objIdentifier3.Add(new DrawingObject(2, ix));
                }
                num4 = num7;
                startY = num2 * num11;
                num5 = num8;
                num6 = num9;
            }
            ix = drwList.Add(new Line(0.0 - Blength + (num15 / 2.0), Math.PI * 2.0 * num, 0.0, Math.PI * 2.0 * num, 1));
            _ = objIdentifier.Add(new DrawingObject(2, ix));
            ix = drwList2.Add(new Line(0.0 - Dlength + (num17 / 2.0), Math.PI * 2.0 * num, 0.0, Math.PI * 2.0 * num, 1));
            _ = objIdentifier2.Add(new DrawingObject(2, ix));
            ix = drwList3.Add(new Line(0.0 - Clength + (num16 / 2.0), Math.PI * 2.0 * num, 0.0, Math.PI * 2.0 * num, 1));
            _ = objIdentifier3.Add(new DrawingObject(2, ix));
        }

        public void CalculateRightAngleConnection(double diameterA, double diameterB, double clength, double dlength, double hlength, double hassasiyet, ArrayList drwList, ArrayList objIdentifier, ArrayList drwList2, ArrayList objIdentifier2)
        {
            double num = 0.0;
            double num2 = 90.0;
            double num3 = diameterA / 2.0;
            double num4 = diameterB / 2.0;
            double num5;
            double pipeLength;
            double startX = 0.0;
            double startY = 0.0;
            double num7 = 0.0174532925;
            num2 = 90.0 - num2;
            double num8;
            _ = Math.Asin(num / num3);
            double angleRadians = Math.Asin((num + num4) / num3);
            double num13 = Math.PI * 2.0 * num3 / 360.0 * (angleRadians * 180.0 / Math.PI);
            double num14 = Math.Asin((num4 - num) / num3);
            double num15 = Math.PI * 2.0 * num3 / 360.0 * (num14 * 180.0 / Math.PI);
            double num16;
            double num17;
            double num18 = Math.PI * num3;
            double num19;
            num19 = (!(num4 < 100.0)) ? 1.0 : ((num15 + num13) / (hassasiyet / 2.0));
            int ix;
            for (num5 = -1.0 * num15; num5 <= num13; num5 += num19)
            {
                num8 = (num3 * Math.Sin(num5 / num3)) - num;
                num17 = Math.Sqrt(Math.Abs((num4 * num4) - (num8 * num8)));
                pipeLength = (num3 * Math.Cos(num5 / num3) * Math.Tan(num2 * num7)) + (num17 * (1.0 / Math.Cos(num2 * num7)));
                if (num5 is > 0.0 and < 1.0)
                {
                    PipeLength = pipeLength;
                    Circumference = pipeLength;
                }
                if (num5 != -1.0 * num15)
                {
                    ix = drwList.Add(new Line(startX, startY, pipeLength - dlength, num5 + num18));
                    _ = objIdentifier.Add(new DrawingObject(2, ix));
                }
                startX = pipeLength - dlength;
                startY = num5 + num18;
            }
            for (num5 = 1.0 * num13; num5 >= -1.0 * num15; num5 -= num19)
            {
                num8 = (num3 * Math.Sin(num5 / num3)) - num;
                num17 = Math.Sqrt(Math.Abs((num4 * num4) - (num8 * num8)));
                pipeLength = (num3 * Math.Cos(num5 / num3) * Math.Tan(num2 * num7)) - (1.0 / Math.Cos(num2 * num7) * num17);
                ix = drwList.Add(new Line(startX, startY, pipeLength - dlength, num5 + num18));
                _ = objIdentifier.Add(new DrawingObject(2, ix));
                startX = pipeLength - dlength;
                startY = num5 + num18;
            }
            num5 = -1.0 * num15;
            num8 = (num3 * Math.Sin(num5 / num3)) - num;
            num17 = Math.Sqrt(Math.Abs((num4 * num4) - (num8 * num8)));
            pipeLength = (num3 * Math.Cos(num5 / num3) * Math.Tan(num2 * num7)) - (1.0 / Math.Cos(num2 * num7) * num17);
            ix = drwList.Add(new Line(startX, startY, pipeLength - dlength, num5 + num18));
            _ = objIdentifier.Add(new DrawingObject(2, ix));
            ix = drwList.Add(new Line(0.0, 0.0, 0.0, Math.PI * 2.0 * num3, 1));
            _ = objIdentifier.Add(new DrawingObject(2, ix));
            ix = drwList.Add(new Line(0.0, Math.PI * 2.0 * num3, 0.0 - hlength - dlength, Math.PI * 2.0 * num3, 1));
            _ = objIdentifier.Add(new DrawingObject(2, ix));
            ix = drwList.Add(new Line(0.0 - hlength - dlength, Math.PI * 2.0 * num3, 0.0 - hlength - dlength, 0.0, 0));
            _ = objIdentifier.Add(new DrawingObject(2, ix));
            ix = drwList.Add(new Line(0.0 - hlength - dlength, 0.0, 0.0, 0.0, 1));
            _ = objIdentifier.Add(new DrawingObject(2, ix));
            pipeLength = 0.0;
            double num21 = Math.PI * 2.0 * num4;
            int num22 = (int)num21;
            double num23;
            double num24 = 0.0;
            double num25 = 0.0;
            double num26;
            num19 = (!(num4 < 100.0)) ? 1.0 : ((0.0 + (Math.PI * num) + num21 + (Math.PI * num)) / hassasiyet);
            for (num5 = 0.0 + (Math.PI * num); num5 <= num21 + (Math.PI * num); num5 += num19)
            {
                num23 = (num4 * Math.Cos((num5 + ((num21 + (Math.PI * num)) / 4.0)) / num4)) - num;
                num16 = num4 * Math.Sin((num5 + ((num21 + (Math.PI * num)) / 4.0)) / num4);
                num17 = Math.Sqrt((num3 * num3) - (num23 * num23));
                pipeLength = (num16 * Math.Tan(num2 * num7)) + (1.0 / Math.Cos(num2 * num7) * num17);
                if (num5 == 0.0 + (Math.PI * num))
                {
                    num25 = num24 = pipeLength;
                }
                else if (pipeLength < num24)
                {
                    num24 = pipeLength;
                }
            }
            num26 = pipeLength;
            startY = 0.0;
            startX = 0.0;
            for (num5 = 0.0 + (Math.PI * num); num5 <= num21 + (Math.PI * num); num5 += num19)
            {
                num23 = (num4 * Math.Cos((num5 + ((num21 + (Math.PI * num)) / 4.0)) / num4)) - num;
                num16 = num4 * Math.Sin((num5 + ((num21 + (Math.PI * num)) / 4.0)) / num4);
                num17 = Math.Sqrt((num3 * num3) - (num23 * num23));
                pipeLength = (num16 * Math.Tan(num2 * num7)) + (1.0 / Math.Cos(num2 * num7) * num17);
                if (num5 == num22 / 4 * 3)
                {
                    Circumference = pipeLength;
                }
                if (num5 != 0.0 + (Math.PI * num))
                {
                    ix = drwList2.Add(new Line(startX, startY, 0.0 - pipeLength + num24, num5 - (Math.PI * num)));
                    _ = objIdentifier2.Add(new DrawingObject(2, ix));
                }
                startY = num5 - (Math.PI * num);
                startX = 0.0 - pipeLength + num24;
            }
            ix = drwList2.Add(new Line(0.0 - num26 + num24, Math.PI * 2.0 * num4, 0.0 - clength + num24, Math.PI * 2.0 * num4, 1));
            _ = objIdentifier2.Add(new DrawingObject(2, ix));
            ix = drwList2.Add(new Line(0.0 - clength + num24, Math.PI * 2.0 * num4, 0.0 - clength + num24, 0.0, 0));
            _ = objIdentifier2.Add(new DrawingObject(2, ix));
            ix = drwList2.Add(new Line(0.0 - clength + num24, 0.0, 0.0 - num25 + num24, 0.0, 1));
            _ = objIdentifier2.Add(new DrawingObject(2, ix));
        }

        public void CalculateAngledOffsetConnection(double diameterA, double diameterB, double clength, double dlength, double hlength, double angle, double offset, double hassasiyet, ArrayList drwList, ArrayList objIdentifier, ArrayList drwList2, ArrayList objIdentifier2)
        {
            double num = diameterA / 2.0;
            double num2 = diameterB / 2.0;
            double num3;
            double pipeLength;
            double startX = 0.0;
            double startY = 0.0;
            double num5 = 0.0174532925;
            angle = 90.0 - angle;
            double num6;
            _ = Math.Asin(offset / num);
            double angleRadians = Math.Asin((offset + num2) / num);
            double num11 = Math.PI * 2.0 * num / 360.0 * (angleRadians * 180.0 / Math.PI);
            double num12 = Math.Asin((num2 - offset) / num);
            double num13 = Math.PI * 2.0 * num / 360.0 * (num12 * 180.0 / Math.PI);
            double num14;
            double num15;
            double num16 = Math.PI * num;
            double num17;
            num17 = (!(num2 < 100.0)) ? 1.0 : ((num13 + num11) / hassasiyet);
            int ix;
            for (num3 = -1.0 * num13; num3 <= num11; num3 += num17)
            {
                num6 = (num * Math.Sin(num3 / num)) - offset;
                num15 = Math.Sqrt(Math.Abs((num2 * num2) - (num6 * num6)));
                pipeLength = (num * Math.Cos(num3 / num) * Math.Tan(angle * num5)) + (num15 * (1.0 / Math.Cos(angle * num5)));
                if (num3 is > 0.0 and < 1.0)
                {
                    PipeLength = pipeLength;
                    Circumference = pipeLength;
                }
                if (num3 != -1.0 * num13)
                {
                    ix = drwList.Add(new Line(startX, startY, pipeLength - dlength, num3 + num16));
                    _ = objIdentifier.Add(new DrawingObject(2, ix));
                }
                startX = pipeLength - dlength;
                startY = num3 + num16;
            }
            for (num3 = 1.0 * num11; num3 >= -1.0 * num13; num3 -= num17)
            {
                num6 = (num * Math.Sin(num3 / num)) - offset;
                num15 = Math.Sqrt(Math.Abs((num2 * num2) - (num6 * num6)));
                pipeLength = (num * Math.Cos(num3 / num) * Math.Tan(angle * num5)) - (1.0 / Math.Cos(angle * num5) * num15);
                ix = drwList.Add(new Line(startX, startY, pipeLength - dlength, num3 + num16));
                _ = objIdentifier.Add(new DrawingObject(2, ix));
                startX = pipeLength - dlength;
                startY = num3 + num16;
            }
            num3 = -1.0 * num13;
            num6 = (num * Math.Sin(num3 / num)) - offset;
            num15 = Math.Sqrt(Math.Abs((num2 * num2) - (num6 * num6)));
            pipeLength = (num * Math.Cos(num3 / num) * Math.Tan(angle * num5)) - (1.0 / Math.Cos(angle * num5) * num15);
            ix = drwList.Add(new Line(startX, startY, pipeLength - dlength, num3 + num16));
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
            double num19 = Math.PI * 2.0 * num2;
            int num20 = (int)num19;
            double num21;
            double num22 = 0.0;
            double num23 = 0.0;
            double num24;
            num17 = (!(num2 < 100.0)) ? 1.0 : ((0.0 + (Math.PI * offset) + num19 + (Math.PI * offset)) / hassasiyet);
            for (num3 = 0.0 + (Math.PI * offset); num3 <= num19 + (Math.PI * offset); num3 += num17)
            {
                num21 = (num2 * Math.Cos((num3 + ((num19 + (Math.PI * offset)) / 4.0)) / num2)) - offset;
                num14 = num2 * Math.Sin((num3 + ((num19 + (Math.PI * offset)) / 4.0)) / num2);
                num15 = Math.Sqrt((num * num) - (num21 * num21));
                pipeLength = (num14 * Math.Tan(angle * num5)) + (1.0 / Math.Cos(angle * num5) * num15);
                if (num3 == 0.0 + (Math.PI * offset))
                {
                    num23 = num22 = pipeLength;
                }
                else if (pipeLength < num22)
                {
                    num22 = pipeLength;
                }
            }
            num24 = pipeLength;
            startY = 0.0;
            startX = 0.0;
            for (num3 = 0.0 + (Math.PI * offset); num3 <= num19 + (Math.PI * offset); num3 += num17)
            {
                num21 = (num2 * Math.Cos((num3 + ((num19 + (Math.PI * offset)) / 4.0)) / num2)) - offset;
                num14 = num2 * Math.Sin((num3 + ((num19 + (Math.PI * offset)) / 4.0)) / num2);
                num15 = Math.Sqrt((num * num) - (num21 * num21));
                pipeLength = (num14 * Math.Tan(angle * num5)) + (1.0 / Math.Cos(angle * num5) * num15);
                if (num3 == num20 / 4 * 3)
                {
                    Circumference = pipeLength;
                }
                if (num3 != 0.0 + (Math.PI * offset))
                {
                    ix = drwList2.Add(new Line(startX, startY, 0.0 - pipeLength + num22, num3 - (Math.PI * offset)));
                    _ = objIdentifier2.Add(new DrawingObject(2, ix));
                }
                startY = num3 - (Math.PI * offset);
                startX = 0.0 - pipeLength + num22;
            }
            ix = drwList2.Add(new Line(0.0 - num24 + num22, Math.PI * 2.0 * num2, 0.0 - clength + num22, Math.PI * 2.0 * num2, 1));
            _ = objIdentifier2.Add(new DrawingObject(2, ix));
            ix = drwList2.Add(new Line(0.0 - clength + num22, Math.PI * 2.0 * num2, 0.0 - clength + num22, 0.0, 0));
            _ = objIdentifier2.Add(new DrawingObject(2, ix));
            ix = drwList2.Add(new Line(0.0 - clength + num22, 0.0, 0.0 - num23 + num22, 0.0, 1));
            _ = objIdentifier2.Add(new DrawingObject(2, ix));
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

        public void CalculateThreeBranchConnection(double diameterA, double diameterB, double thickness, double w1, double w2, double w3, double l1, double l2, double l3, double k1, double k2, ArrayList drwList, ArrayList objIdentifier, ArrayList drwList2, ArrayList objIdentifier2, ArrayList drwList3, ArrayList objIdentifier3, ArrayList drwList4, ArrayList objIdentifier4)
        {
            double num = diameterA / 2.0;
            double num2 = (diameterB / 2.0) - thickness;
            double num3 = diameterB / 2.0;
            w3 = 180.0 - w3;
            double num4 = 90.0 - w1;
            double num5 = 90.0 - w2;
            double num6 = 90.0 - w3;
            double num7 = 0.0;
            double num8;
            double num9 = 0.0;
            double num10;
            double num11 = 0.0;
            double num13 = 90.0 - w1;
            double num14 = 90.0 - (w2 - w1);
            double num16 = 90.0 - (w3 - w2);
            double num19;
            double endY;
            double circumference;
            double startX = 0.0;
            double startY = 0.0;
            double num24;
            double num25;
            double num26 = 0.0174532925;
            double num27;
            double num28;
            double num29;
            double num30 = num * Math.Atan(num3 / num / Math.Sqrt(1.0 - (num3 / num * (num3 / num))));
            num19 = (!(num2 < 100.0)) ? 1.0 : (num30 / 360.0);
            int ix;
            for (endY = -1.0 * num30; endY <= num30; endY += num19)
            {
                num27 = num * Math.Sin(endY / num);
                num29 = Math.Sqrt(Math.Abs((num3 * num3) - (num27 * num27)));
                circumference = (num * Math.Cos(endY / num) * Math.Tan(num4 * num26)) + (1.0 / Math.Cos(num4 * num26) * num29);
                if (endY != -1.0 * num30)
                {
                    ix = drwList.Add(new Line(startX, startY, circumference - k1, endY + num30));
                    _ = objIdentifier.Add(new DrawingObject(2, ix));
                }
                startX = circumference - k1;
                startY = endY + num30;
            }
            for (endY = 1.0 * num30; endY >= -1.0 * num30; endY -= num19)
            {
                num27 = num * Math.Sin(endY / num);
                num29 = Math.Sqrt(Math.Abs((num3 * num3) - (num27 * num27)));
                circumference = (num * Math.Cos(endY / num) * Math.Tan(num4 * num26)) - (1.0 / Math.Cos(num4 * num26) * num29);
                ix = drwList.Add(new Line(startX, startY, circumference - k1, endY + num30));
                _ = objIdentifier.Add(new DrawingObject(2, ix));
                startX = circumference - k1;
                startY = endY + num30;
            }
            endY = -1.0 * num30;
            num27 = num * Math.Sin(endY / num);
            num29 = Math.Sqrt(Math.Abs((num3 * num3) - (num27 * num27)));
            circumference = (num * Math.Cos(endY / num) * Math.Tan(num4 * num26)) - (1.0 / Math.Cos(num4 * num26) * num29);
            ix = drwList.Add(new Line(startX, startY, circumference - k1, endY + num30));
            _ = objIdentifier.Add(new DrawingObject(2, ix));
            for (endY = -1.0 * num30; endY <= num30; endY += num19)
            {
                num27 = num * Math.Sin(endY / num);
                num29 = Math.Sqrt(Math.Abs((num3 * num3) - (num27 * num27)));
                circumference = (num * Math.Cos(endY / num) * Math.Tan(num5 * num26)) + (1.0 / Math.Cos(num5 * num26) * num29);
                if (endY != -1.0 * num30)
                {
                    ix = drwList.Add(new Line(startX, startY, circumference - k1, endY + num30, 2));
                    _ = objIdentifier.Add(new DrawingObject(2, ix));
                }
                startX = circumference - k1;
                startY = endY + num30;
            }
            for (endY = 1.0 * num30; endY >= -1.0 * num30; endY -= num19)
            {
                num27 = num * Math.Sin(endY / num);
                num29 = Math.Sqrt(Math.Abs((num3 * num3) - (num27 * num27)));
                circumference = (num * Math.Cos(endY / num) * Math.Tan(num5 * num26)) - (1.0 / Math.Cos(num5 * num26) * num29);
                ix = drwList.Add(new Line(startX, startY, circumference - k1, endY + num30, 2));
                _ = objIdentifier.Add(new DrawingObject(2, ix));
                startX = circumference - k1;
                startY = endY + num30;
            }
            endY = -1.0 * num30;
            num27 = num * Math.Sin(endY / num);
            num29 = Math.Sqrt(Math.Abs((num3 * num3) - (num27 * num27)));
            circumference = (num * Math.Cos(endY / num) * Math.Tan(num5 * num26)) - (1.0 / Math.Cos(num5 * num26) * num29);
            ix = drwList.Add(new Line(startX, startY, circumference - k1, endY + num30, 2));
            _ = objIdentifier.Add(new DrawingObject(2, ix));
            for (endY = -1.0 * num30; endY <= num30; endY += num19)
            {
                num27 = num * Math.Sin(endY / num);
                num29 = Math.Sqrt(Math.Abs((num3 * num3) - (num27 * num27)));
                circumference = (num * Math.Cos(endY / num) * Math.Tan(num6 * num26)) + (1.0 / Math.Cos(num6 * num26) * num29);
                if (endY != -1.0 * num30)
                {
                    ix = drwList.Add(new Line(startX, startY, circumference - k1, endY + num30, 3));
                    _ = objIdentifier.Add(new DrawingObject(2, ix));
                }
                startX = circumference - k1;
                startY = endY + num30;
            }
            for (endY = 1.0 * num30; endY >= -1.0 * num30; endY -= num19)
            {
                num27 = num * Math.Sin(endY / num);
                num29 = Math.Sqrt(Math.Abs((num3 * num3) - (num27 * num27)));
                circumference = (num * Math.Cos(endY / num) * Math.Tan(num6 * num26)) - (1.0 / Math.Cos(num6 * num26) * num29);
                ix = drwList.Add(new Line(startX, startY, circumference - k1, endY + num30, 3));
                _ = objIdentifier.Add(new DrawingObject(2, ix));
                startX = circumference - k1;
                startY = endY + num30;
            }
            endY = -1.0 * num30;
            num27 = num * Math.Sin(endY / num);
            num29 = Math.Sqrt(Math.Abs((num3 * num3) - (num27 * num27)));
            circumference = (num * Math.Cos(endY / num) * Math.Tan(num6 * num26)) - (1.0 / Math.Cos(num6 * num26) * num29);
            ix = drwList.Add(new Line(startX, startY, circumference - k1, endY + num30, 3));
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
            num24 = 0.0;
            num25 = 0.0;
            startX = 0.0;
            circumference = 0.0;
            double num31 = 0.0;
            double num32 = 0.0;
            double num33 = 0.0;
            double num34 = 0.0;
            double num35 = 0.0;
            double num36 = 0.0;
            double num37;
            double num38;
            double num39;
            double num40 = Math.PI * 2.0 * num2;
            int num41 = (int)num40;
            double num42;
            double num43;
            num19 = (!(num2 < 100.0)) ? 1.0 : (num40 / 360.0);
            for (endY = 0.0; endY <= num40 / 2.0; endY += num19)
            {
                num42 = num2 * Math.Cos(endY / num2);
                num28 = num2 * Math.Sin(endY / num2);
                num29 = Math.Sqrt((num * num) - (num42 * num42));
                num7 = (num28 * Math.Tan(num4 * num26)) + (1.0 / Math.Cos(num4 * num26) * num29);
                num9 = (num28 * Math.Tan(num5 * num26)) + (1.0 / Math.Cos(num5 * num26) * num29);
                num11 = (num28 * Math.Tan(num6 * num26)) + (1.0 / Math.Cos(num6 * num26) * num29);
                num8 = (num2 * Math.Sin((endY + (Math.PI / 2.0)) / num2) * Math.Tan(num14 * num26)) + (1.0 / Math.Cos(num14 * num26) * Math.Sqrt((num2 * num2) - (num2 * Math.Cos((endY + (Math.PI / 2.0)) / num2) * (num2 * Math.Cos((endY + (Math.PI / 2.0)) / num2)))));
                num10 = (num2 * Math.Sin((endY + (Math.PI / 2.0)) / num2) * Math.Tan(num16 * num26)) + (1.0 / Math.Cos(num16 * num26) * Math.Sqrt((num2 * num2) - (num2 * Math.Cos((endY + (Math.PI / 2.0)) / num2) * (num2 * Math.Cos((endY + (Math.PI / 2.0)) / num2)))));
                num43 = num9 - num8;
                if (num43 <= 0.0)
                {
                    num9 -= num43;
                }
                num43 = num11 - num10;
                if (num43 <= 0.0)
                {
                    num11 -= num43;
                }
                if (endY == 0.0)
                {
                    num34 = num31 = num7;
                    num35 = num32 = num9;
                    num36 = num33 = num11;
                    continue;
                }
                if (num7 < num31)
                {
                    num31 = num7;
                }
                if (num9 < num32)
                {
                    num32 = num9;
                }
                if (num11 < num33)
                {
                    num33 = num11;
                }
            }
            for (endY = num40 / 2.0; endY <= num40; endY += num19)
            {
                num42 = num2 * Math.Cos(endY / num2);
                num28 = num2 * Math.Sin(endY / num2);
                num29 = Math.Sqrt((num * num) - (num42 * num42));
                num7 = (num28 * Math.Tan(num13 * num26)) + (1.0 / Math.Cos(num13 * num26) * num29);
                num9 = (num28 * Math.Tan(num5 * num26)) + (1.0 / Math.Cos(num5 * num26) * num29);
                num11 = (num28 * Math.Tan(num6 * num26)) + (1.0 / Math.Cos(num6 * num26) * num29);
                num8 = (num2 * Math.Sin((endY - (num40 / 2.0)) / num2) * Math.Tan(num14 * num26)) + (1.0 / Math.Cos(num14 * num26) * Math.Sqrt((num2 * num2) - (num2 * Math.Cos((endY - (num40 / 2.0)) / num2) * (num2 * Math.Cos((endY - (num40 / 2.0)) / num2)))));
                num10 = (num2 * Math.Sin((endY - (num40 / 2.0)) / num2) * Math.Tan(num16 * num26)) + (1.0 / Math.Cos(num16 * num26) * Math.Sqrt((num2 * num2) - (num2 * Math.Cos((endY - (num40 / 2.0)) / num2) * (num2 * Math.Cos((endY - (num40 / 2.0)) / num2)))));
                num43 = num7 - num8;
                if (num43 <= 0.0)
                {
                    num7 -= num43;
                }
                num43 = num9 - num10;
                if (num43 <= 0.0)
                {
                    num9 -= num43;
                }
                if (endY == 0.0)
                {
                    num34 = num31 = num7;
                    num35 = num32 = num9;
                    num36 = num33 = num11;
                    continue;
                }
                if (num7 < num31)
                {
                    num31 = num7;
                }
                if (num9 < num32)
                {
                    num32 = num9;
                }
                if (num11 < num33)
                {
                    num33 = num11;
                }
            }
            num37 = num7;
            num38 = num9;
            num39 = num11;
            double num44 = Math.PI * 2.0 * num3 / num40;
            double num46 = Math.PI * 2.0 * num3;
            num19 = (!(num2 < 100.0)) ? 1.0 : (num40 / 360.0);
            for (endY = 0.0; endY <= num40 / 2.0; endY += num19)
            {
                num42 = num2 * Math.Cos(endY / num2);
                num28 = num2 * Math.Sin(endY / num2);
                num29 = Math.Sqrt((num * num) - (num42 * num42));
                num7 = (num28 * Math.Tan(num4 * num26)) + (1.0 / Math.Cos(num4 * num26) * num29);
                num9 = (num28 * Math.Tan(num5 * num26)) + (1.0 / Math.Cos(num5 * num26) * num29);
                num11 = (num28 * Math.Tan(num6 * num26)) + (1.0 / Math.Cos(num6 * num26) * num29);
                num8 = (num3 * Math.Sin(endY * num44 / num3) * Math.Tan(num14 * num26)) + (1.0 / Math.Cos(num14 * num26) * Math.Sqrt((num3 * num3) - (num3 * Math.Cos(endY * num44 / num3) * (num3 * Math.Cos(endY * num44 / num3)))));
                num10 = (num3 * Math.Sin(endY * num44 / num3) * Math.Tan(num16 * num26)) + (1.0 / Math.Cos(num16 * num26) * Math.Sqrt((num3 * num3) - (num3 * Math.Cos(endY * num44 / num3) * (num3 * Math.Cos(endY * num44 / num3)))));
                num43 = num9 - num8;
                if (num43 <= 0.0)
                {
                    num9 -= num43;
                }
                num43 = num11 - num10;
                if (num43 <= 0.0)
                {
                    num11 -= num43;
                }
                if (endY == num41 / 4 * 3)
                {
                    Circumference = circumference;
                }
                if (endY != 0.0)
                {
                    ix = drwList2.Add(new Line(startY, startX, 0.0 - num7 + num31, endY, 2));
                    _ = objIdentifier2.Add(new DrawingObject(2, ix));
                    ix = drwList3.Add(new Line(num24, startX, 0.0 - num9 + num32, endY, 3));
                    _ = objIdentifier3.Add(new DrawingObject(2, ix));
                    ix = drwList4.Add(new Line(num25, startX, 0.0 - num11 + num33, endY, 4));
                    _ = objIdentifier4.Add(new DrawingObject(2, ix));
                }
                startX = endY;
                startY = 0.0 - num7 + num31;
                num24 = 0.0 - num9 + num32;
                num25 = 0.0 - num11 + num33;
            }
            for (endY = num40 / 2.0; endY <= num40; endY += num19)
            {
                num42 = num2 * Math.Cos(endY / num2);
                num28 = num2 * Math.Sin(endY / num2);
                num29 = Math.Sqrt((num * num) - (num42 * num42));
                num7 = (num28 * Math.Tan(num13 * num26)) + (1.0 / Math.Cos(num13 * num26) * num29);
                num9 = (num28 * Math.Tan(num5 * num26)) + (1.0 / Math.Cos(num5 * num26) * num29);
                num11 = (num28 * Math.Tan(num6 * num26)) + (1.0 / Math.Cos(num6 * num26) * num29);
                num8 = (num3 * Math.Sin(((endY * num44) - (num46 / 2.0)) / num3) * Math.Tan(num14 * num26)) + (1.0 / Math.Cos(num14 * num26) * Math.Sqrt((num3 * num3) - (num3 * Math.Cos(((endY * num44) - (num46 / 2.0)) / num3) * (num3 * Math.Cos(((endY * num44) - (num46 / 2.0)) / num3)))));
                num10 = (num3 * Math.Sin(((endY * num44) - (num46 / 2.0)) / num3) * Math.Tan(num16 * num26)) + (1.0 / Math.Cos(num16 * num26) * Math.Sqrt((num3 * num3) - (num3 * Math.Cos(((endY * num44) - (num46 / 2.0)) / num3) * (num3 * Math.Cos(((endY * num44) - (num46 / 2.0)) / num3)))));
                num43 = num7 - num8;
                if (num43 <= 0.0)
                {
                    num7 -= num43;
                }
                num43 = num9 - num10;
                if (num43 <= 0.0)
                {
                    num9 -= num43;
                }
                if (endY == num41 / 4 * 3)
                {
                    Circumference = circumference;
                }
                if (endY != 0.0)
                {
                    ix = drwList2.Add(new Line(startY, startX, 0.0 - num7 + num31, endY, 2));
                    _ = objIdentifier2.Add(new DrawingObject(2, ix));
                    ix = drwList3.Add(new Line(num24, startX, 0.0 - num9 + num32, endY, 3));
                    _ = objIdentifier3.Add(new DrawingObject(2, ix));
                    ix = drwList4.Add(new Line(num25, startX, 0.0 - num11 + num33, endY, 4));
                    _ = objIdentifier4.Add(new DrawingObject(2, ix));
                }
                startX = endY;
                startY = 0.0 - num7 + num31;
                num24 = 0.0 - num9 + num32;
                num25 = 0.0 - num11 + num33;
            }
            ix = drwList2.Add(new Line(0.0 - num37 + num31, Math.PI * 2.0 * num2, 0.0 - l1 + num31, Math.PI * 2.0 * num2, 1));
            _ = objIdentifier2.Add(new DrawingObject(2, ix));
            ix = drwList2.Add(new Line(0.0 - l1 + num31, Math.PI * 2.0 * num2, 0.0 - l1 + num31, 0.0, 0));
            _ = objIdentifier2.Add(new DrawingObject(2, ix));
            ix = drwList2.Add(new Line(0.0 - l1 + num31, 0.0, 0.0 - num34 + num31, 0.0, 1));
            _ = objIdentifier2.Add(new DrawingObject(2, ix));
            ix = drwList3.Add(new Line(0.0 - num38 + num32, Math.PI * 2.0 * num2, 0.0 - l2 + num32, Math.PI * 2.0 * num2, 1));
            _ = objIdentifier3.Add(new DrawingObject(2, ix));
            ix = drwList3.Add(new Line(0.0 - l2 + num32, Math.PI * 2.0 * num2, 0.0 - l2 + num32, 0.0, 0));
            _ = objIdentifier3.Add(new DrawingObject(2, ix));
            ix = drwList3.Add(new Line(0.0 - l2 + num32, 0.0, 0.0 - num35 + num32, 0.0, 1));
            _ = objIdentifier3.Add(new DrawingObject(2, ix));
            ix = drwList4.Add(new Line(0.0 - num39 + num33, Math.PI * 2.0 * num2, 0.0 - l3 + num33, Math.PI * 2.0 * num2, 1));
            _ = objIdentifier4.Add(new DrawingObject(2, ix));
            ix = drwList4.Add(new Line(0.0 - l3 + num33, Math.PI * 2.0 * num2, 0.0 - l3 + num33, 0.0, 0));
            _ = objIdentifier4.Add(new DrawingObject(2, ix));
            ix = drwList4.Add(new Line(0.0 - l3 + num33, 0.0, 0.0 - num36 + num33, 0.0, 1));
            _ = objIdentifier4.Add(new DrawingObject(2, ix));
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
            double num2;
            double num3;
            double num4;
            double endY;
            double circumference;
            double num7;
            double num8;
            double startX = 0.0;
            double startY = 0.0;
            double num9 = 0.0;
            int num10;
            int num11 = 0;
            int num12 = 0;
            double num13 = 0.0174532925;
            double num14;
            double num15 = Math.PI * num;
            double num16;
            double num17;
            double num18;
            double num20;
            for (int i = 0; i <= 0; i++)
            {
                ExpertPipes expertPipes = (ExpertPipes)PipesArray[i]!;
                ExpertPipes expertPipes2 = (ExpertPipes)PipesArray[i + 1]!;
                if (i == 0)
                {
                    drwList[0] = [];
                    objIdentifier[0] = [];
                }
                drwList[i + 1] = [];
                objIdentifier[i + 1] = [];
                num2 = expertPipes.pipediameter / 2.0;
                double num21 = expertPipes2.pipediameter / 2.0;
                num3 = 90.0 - expertPipes.zaxisangleW;
                num4 = 90.0 - expertPipes2.zaxisangleW;
                num14 = Math.PI * 2.0 * num / 360.0 * expertPipes.radialangleVz;
                num20 = num * Math.Atan(num2 / num / Math.Sqrt(1.0 - (num2 / num * (num2 / num))));
                for (endY = -1.0 * num20; endY <= num20; endY++)
                {
                    num16 = num * Math.Sin(endY / num);
                    num18 = Math.Sqrt(Math.Abs((num2 * num2) - (num16 * num16)));
                    circumference = (num * Math.Cos(endY / num) * Math.Tan(num3 * num13)) + (1.0 / Math.Cos(num3 * num13) * num18);
                    if (endY + num15 + num14 > Math.PI * 2.0 * num && num11 == 0)
                    {
                        num9 = endY + num15 + num14 - (Math.PI * 2.0 * num);
                        num12 = 1;
                        num11 = 1;
                    }
                    else if (endY + num15 + num14 > Math.PI * 2.0 * num && num11 == 1)
                    {
                        num9 = endY + num15 + num14 - (Math.PI * 2.0 * num);
                        num12 = 0;
                    }
                    else if (endY + num15 + num14 < Math.PI * 2.0 * num && num11 == 1)
                    {
                        num9 = endY + num15 + num14;
                        num12 = 1;
                        num11 = 0;
                    }
                    else if (endY + num15 + num14 < Math.PI * 2.0 * num && num11 == 0)
                    {
                        num9 = endY + num15 + num14;
                        num12 = 0;
                    }
                    if (endY != -1.0 * num20 && num12 == 0)
                    {
                        num10 = drwList[0].Add(new Line(startX, startY, circumference - expertPipes.offsetlengthK, num9, 1));
                        _ = objIdentifier[0].Add(new DrawingObject(2, num10));
                    }
                    startX = circumference - expertPipes.offsetlengthK;
                    startY = num9;
                }
                num11 = 0;
                for (endY = 1.0 * num20; endY >= -1.0 * num20; endY--)
                {
                    num16 = num * Math.Sin(endY / num);
                    num18 = Math.Sqrt(Math.Abs((num2 * num2) - (num16 * num16)));
                    circumference = (num * Math.Cos(endY / num) * Math.Tan(num3 * num13)) - (1.0 / Math.Cos(num3 * num13) * num18);
                    if (endY + num15 + num14 > Math.PI * 2.0 * num && num11 == 0)
                    {
                        num9 = endY + num15 + num14 - (Math.PI * 2.0 * num);
                        num12 = 1;
                        num11 = 1;
                    }
                    if (endY + num15 + num14 > Math.PI * 2.0 * num && num11 == 1)
                    {
                        num9 = endY + num15 + num14 - (Math.PI * 2.0 * num);
                        num12 = 0;
                    }
                    else if (endY + num15 + num14 < Math.PI * 2.0 * num && num11 == 1)
                    {
                        num9 = endY + num15 + num14;
                        num12 = 1;
                        num11 = 0;
                    }
                    else if (endY + num15 + num14 < Math.PI * 2.0 * num && num11 == 0)
                    {
                        num9 = endY + num15 + num14;
                        num12 = 0;
                    }
                    if (num12 == 0)
                    {
                        num10 = drwList[0].Add(new Line(startX, startY, circumference - expertPipes.offsetlengthK, num9, 1));
                        _ = objIdentifier[0].Add(new DrawingObject(2, num10));
                    }
                    startX = circumference - expertPipes.offsetlengthK;
                    startY = num9;
                }
                endY = -1.0 * num20;
                num16 = num * Math.Sin(endY / num);
                num18 = Math.Sqrt(Math.Abs((num2 * num2) - (num16 * num16)));
                circumference = (num * Math.Cos(endY / num) * Math.Tan(num3 * num13)) - (1.0 / Math.Cos(num3 * num13) * num18);
                num9 = (!(endY + num15 + num14 > Math.PI * 2.0 * num)) ? (endY + num15 + num14) : (endY + num15 + num14 - (Math.PI * 2.0 * num));
                num10 = drwList[0].Add(new Line(startX, startY, circumference - expertPipes.offsetlengthK, num9, 1));
                _ = objIdentifier[0].Add(new DrawingObject(2, num10));
                num20 = num * Math.Atan(num21 / num / Math.Sqrt(1.0 - (num21 / num * (num21 / num))));
                for (endY = -1.0 * num20; endY <= num20; endY++)
                {
                    num16 = num * Math.Sin(endY / num);
                    num18 = Math.Sqrt(Math.Abs((num21 * num21) - (num16 * num16)));
                    circumference = (num * Math.Cos(endY / num) * Math.Tan(num4 * num13)) + (1.0 / Math.Cos(num4 * num13) * num18);
                    if (endY + num15 + num14 > Math.PI * 2.0 * num && num11 == 0)
                    {
                        num9 = endY + num15 + num14 - (Math.PI * 2.0 * num);
                        num12 = 1;
                        num11 = 1;
                    }
                    else if (endY + num15 + num14 > Math.PI * 2.0 * num && num11 == 1)
                    {
                        num9 = endY + num15 + num14 - (Math.PI * 2.0 * num);
                        num12 = 0;
                    }
                    else if (endY + num15 + num14 < Math.PI * 2.0 * num && num11 == 1)
                    {
                        num9 = endY + num15 + num14;
                        num12 = 1;
                        num11 = 0;
                    }
                    else if (endY + num15 + num14 < Math.PI * 2.0 * num && num11 == 0)
                    {
                        num9 = endY + num15 + num14;
                        num12 = 0;
                    }
                    if (endY != -1.0 * num20 && num12 == 0)
                    {
                        num10 = drwList[0].Add(new Line(startX, startY, circumference - expertPipes.offsetlengthK, num9, 2));
                        _ = objIdentifier[0].Add(new DrawingObject(2, num10));
                    }
                    startX = circumference - expertPipes.offsetlengthK;
                    startY = num9;
                }
                num11 = 0;
                for (endY = 1.0 * num20; endY >= -1.0 * num20; endY--)
                {
                    num16 = num * Math.Sin(endY / num);
                    num18 = Math.Sqrt(Math.Abs((num21 * num21) - (num16 * num16)));
                    circumference = (num * Math.Cos(endY / num) * Math.Tan(num4 * num13)) - (1.0 / Math.Cos(num4 * num13) * num18);
                    if (endY + num15 + num14 > Math.PI * 2.0 * num && num11 == 0)
                    {
                        num9 = endY + num15 + num14 - (Math.PI * 2.0 * num);
                        num12 = 1;
                        num11 = 1;
                    }
                    if (endY + num15 + num14 > Math.PI * 2.0 * num && num11 == 1)
                    {
                        num9 = endY + num15 + num14 - (Math.PI * 2.0 * num);
                        num12 = 0;
                    }
                    else if (endY + num15 + num14 < Math.PI * 2.0 * num && num11 == 1)
                    {
                        num9 = endY + num15 + num14;
                        num12 = 1;
                        num11 = 0;
                    }
                    else if (endY + num15 + num14 < Math.PI * 2.0 * num && num11 == 0)
                    {
                        num9 = endY + num15 + num14;
                        num12 = 0;
                    }
                    if (num12 == 0)
                    {
                        num10 = drwList[0].Add(new Line(startX, startY, circumference - expertPipes.offsetlengthK, num9, 2));
                        _ = objIdentifier[0].Add(new DrawingObject(2, num10));
                    }
                    startX = circumference - expertPipes.offsetlengthK;
                    startY = num9;
                }
                endY = -1.0 * num20;
                num16 = num * Math.Sin(endY / num);
                num18 = Math.Sqrt(Math.Abs((num21 * num21) - (num16 * num16)));
                circumference = (num * Math.Cos(endY / num) * Math.Tan(num4 * num13)) - (1.0 / Math.Cos(num4 * num13) * num18);
                num9 = (!(endY + num15 + num14 > Math.PI * 2.0 * num)) ? (endY + num15 + num14) : (endY + num15 + num14 - (Math.PI * 2.0 * num));
                num10 = drwList[0].Add(new Line(startX, startY, circumference - expertPipes.offsetlengthK, num9, 2));
                _ = objIdentifier[0].Add(new DrawingObject(2, num10));
                num10 = drwList[0].Add(new Line(0.0, 0.0, 0.0, Math.PI * 2.0 * num, 1));
                _ = objIdentifier[0].Add(new DrawingObject(2, num10));
                num10 = drwList[0].Add(new Line(0.0, Math.PI * 2.0 * num, 0.0 - hlength, Math.PI * 2.0 * num, 1));
                _ = objIdentifier[0].Add(new DrawingObject(2, num10));
                num10 = drwList[0].Add(new Line(0.0 - hlength, Math.PI * 2.0 * num, 0.0 - hlength, 0.0, 0));
                _ = objIdentifier[0].Add(new DrawingObject(2, num10));
                num10 = drwList[0].Add(new Line(0.0 - hlength, 0.0, 0.0, 0.0, 1));
                _ = objIdentifier[0].Add(new DrawingObject(2, num10));
                double num22 = (int)(Math.PI * 2.0 * num2);
                int num23 = (int)num22;
                double num24;
                double num25 = 0.0;
                for (endY = 0.0; endY <= num22; endY++)
                {
                    num24 = num2 * Math.Cos(endY / num2);
                    num17 = num2 * Math.Sin(endY / num2);
                    num18 = Math.Sqrt((num * num) - (num24 * num24));
                    circumference = (num17 * Math.Tan(num3 * num13)) + (1.0 / Math.Cos(num3 * num13) * num18);
                    if (endY == 0.0)
                    {
                        num25 = circumference;
                    }
                    else if (circumference < num25)
                    {
                        num25 = circumference;
                    }
                }
                startY = 0.0;
                startX = 0.0;
                for (endY = 0.0; endY <= num22; endY++)
                {
                    num24 = num2 * Math.Cos(endY / num2);
                    num17 = num2 * Math.Sin(endY / num2);
                    num18 = Math.Sqrt((num * num) - (num24 * num24));
                    circumference = (num17 * Math.Tan(num3 * num13)) + (1.0 / Math.Cos(num3 * num13) * num18);
                    num7 = (num17 * Math.Tan(num4 * num13)) + (1.0 / Math.Cos(num4 * num13) * num18);
                    num8 = num7 - circumference;
                    if (num8 <= 0.0)
                    {
                        circumference -= num8;
                    }
                    if (endY == num23 / 4 * 3)
                    {
                        Circumference = circumference;
                    }
                    if (endY != 0.0)
                    {
                        num10 = drwList[i + 1].Add(new Line(startX, startY, circumference, endY));
                        _ = objIdentifier[i + 1].Add(new DrawingObject(2, num10));
                    }
                    startY = endY;
                    startX = circumference;
                }
            }
        }

        public static void CalculateRadialConnection(double mainDiameter, double mainLength, double branchPosition, Branch[] branches, double circleSteps, ArrayList[] lines, ArrayList[] indices)
        {
            double num = mainDiameter / 2.0;
            double diameter1 = branches[0].Diameter, angle1 = branches[0].Angle, length1 = branches[0].Length;
            double diameter2 = branches[1].Diameter, angle2 = branches[1].Angle, length2 = branches[1].Length;
            double diameter3 = branches[2].Diameter, angle3 = branches[2].Angle, length3 = branches[2].Length;
            for (int i = 0; i < branches.Length; i++)
            {
                if (branches[i].Diameter > 0.0)
                {
                    double shift = Math.PI * mainDiameter / 360.0 * (90.0 - branches[i].Angle);
                    AddHole(lines[0], indices[0], num, branches[i].Diameter / 2.0, 0.0, branchPosition, shift, circleSteps / 2.0, i + 2, i == 0);
                }
            }
            AddMainOutline(num, mainLength, branchPosition, lines[0], indices[0]);
            double num3 = diameter1 / 2.0;
            double num12;
            double num19 = 90.0 - (angle2 - angle1);
            double num20 = 90.0 - (angle2 - angle1);
            double num21 = 90.0 - (angle3 - angle2);
            double endY;
            double num31;
            double startX;
            double startY;
            double toRadians = ToRadians;
            double num37;
            double num38;
            double num39;
            double num40;
            double num41;
            int ix;
            startY = 0.0;
            startX = 0.0;
            num31 = 0.0;
            double num51;
            double num71 = mainDiameter / 2.0;
            double num72 = diameter1 / 2.0;
            double num73 = 0.0;
            double num53 = 2.0 * num72 * Math.PI;
            double num74 = diameter2;
            double num75 = diameter1;
            if (diameter1 > diameter2)
            {
                num75 = diameter2;
                num74 = diameter1;
            }
            num75 /= 2.0;
            num74 /= 2.0;
            double num76 = num19;
            _ = 2.0 * num75 * Math.PI;
            double num78 = diameter1;
            double num79 = diameter3;
            if (diameter3 > diameter1)
            {
                num79 = diameter1;
                num78 = diameter3;
            }
            num79 /= 2.0;
            num78 /= 2.0;
            double num80 = 90.0 - (angle3 - angle1);
            _ = 2.0 * num79 * Math.PI;
            num41 = num * Math.Atan(num3 / num / Math.Sqrt(1.0 - (num3 / num * (num3 / num))));
            double[] array = new double[722];
            double[] array2 = new double[722];
            double[] array3 = new double[722];
            double[] array4 = new double[722];
            double[] array5 = new double[722];
            _ = new double[722];
            int num84 = 0;
            double num85;
            endY = 0.0;
            if (diameter1 > 0.0)
            {
                num40 = num41 / 180.0;
                for (num85 = 0.0; num85 <= num41 * 4.0; num85 += num40)
                {
                    num37 = num * Math.Sin(endY / num);
                    num39 = Math.Sqrt(Math.Abs((num3 * num3) - (num37 * num37)));
                    if (num85 <= num41 || num85 > num41 * 3.0)
                    {
                        num31 = (num * Math.Cos(endY / num) * Math.Tan(0.0 * toRadians)) + (1.0 / Math.Cos(0.0 * toRadians) * num39);
                    }
                    else if (num85 > num41 && num85 <= num41 * 3.0)
                    {
                        num31 = (num * Math.Cos(endY / num) * Math.Tan(0.0 * toRadians)) - (1.0 / Math.Cos(0.0 * toRadians) * num39);
                    }
                    array[num84] = num31 - branchPosition;
                    num84++;
                    startX = num31;
                    startY = endY + (Math.PI * 2.0 * num74 / 2.0) + (Math.PI * mainDiameter / 360.0 * (90.0 - angle2));
                    if (num85 + num40 <= num41 || num85 + num40 > num41 * 3.0)
                    {
                        endY += num40;
                    }
                    else if (num85 + num40 > num41 && num85 + num40 <= num41 * 3.0)
                    {
                        endY -= num40;
                    }
                }
                num84 = 0;
                num40 = num53 / 720.0;
                for (endY = 0.0; endY <= num53; endY += num40)
                {
                    num51 = num72 * Math.Cos((endY + (num53 / 4.0)) / num72);
                    num38 = num72 * Math.Sin((endY + (num53 / 4.0)) / num72);
                    num39 = Math.Sqrt((num71 * num71) - (num51 * num51));
                    num12 = (num38 * Math.Tan(num73 * toRadians)) + (1.0 / Math.Cos(num73 * toRadians) * num39);
                    array4[num84] = array[num84] <= 0.0 ? num12 : -1.0;
                    num84++;
                }
                if (diameter2 > 0.0)
                {
                    num41 = num74 * Math.Atan(num75 / num74 / Math.Sqrt(1.0 - (num75 / num74 * (num75 / num74))));
                    num84 = 0;
                    num40 = num41 / 180.0;
                    endY = 0.0 - num41;
                    for (num85 = 0.0; num85 <= num41 * 4.0; num85 += num40)
                    {
                        num37 = num74 * Math.Sin(endY / num74);
                        num39 = Math.Sqrt(Math.Abs((num75 * num75) - (num37 * num37)));
                        if (num85 <= num41 * 2.0)
                        {
                            num31 = (num74 * Math.Cos(endY / num74) * Math.Tan((0.0 - num76) * toRadians)) + (1.0 / Math.Cos((0.0 - num76) * toRadians) * num39);
                        }
                        else if (num85 > num41 * 2.0)
                        {
                            num31 = (num74 * Math.Cos(endY / num74) * Math.Tan((0.0 - num76) * toRadians)) - (1.0 / Math.Cos((0.0 - num76) * toRadians) * num39);
                        }
                        array2[num84] = num31;
                        num84++;
                        if (num85 + num40 < num41 * 2.0)
                        {
                            endY += num40;
                        }
                        else if (num85 + num40 > num41 * 2.0)
                        {
                            endY -= num40;
                        }
                    }
                }
                if (diameter3 > 0.0)
                {
                    num41 = num78 * Math.Atan(num79 / num78 / Math.Sqrt(1.0 - (num79 / num78 * (num79 / num78))));
                    num40 = num41 / 180.0;
                    endY = 0.0 - num41;
                    num84 = 0;
                    for (num85 = 0.0; num85 <= num41 * 4.0; num85 += num40)
                    {
                        num37 = num78 * Math.Sin(endY / num78);
                        num39 = Math.Sqrt(Math.Abs((num79 * num79) - (num37 * num37)));
                        if (num85 <= num41 * 2.0)
                        {
                            num31 = (num78 * Math.Cos(endY / num78) * Math.Tan((0.0 - num80) * toRadians)) + (1.0 / Math.Cos((0.0 - num80) * toRadians) * num39);
                        }
                        else if (num85 > num41 * 2.0)
                        {
                            num31 = (num78 * Math.Cos(endY / num78) * Math.Tan((0.0 - num80) * toRadians)) - (1.0 / Math.Cos((0.0 - num80) * toRadians) * num39);
                        }
                        array3[num84] = num31;
                        num84++;
                        if (num85 + num40 < num41 * 2.0)
                        {
                            endY += num40;
                        }
                        else if (num85 + num40 > num41 * 2.0)
                        {
                            endY -= num40;
                        }
                    }
                }
                if (diameter2 > 0.0)
                {
                    if (diameter2 < diameter1)
                    {
                        num41 = num74 * Math.Atan(num75 / num74 / Math.Sqrt(1.0 - (num75 / num74 * (num75 / num74))));
                        num84 = 0;
                        num85 = 0.0 - num41;
                        num40 = num53 / 720.0;
                        for (endY = 0.0; endY <= num53; endY += num40)
                        {
                            if (endY >= (num53 / 4.0 * 3.0) - num41 && endY <= (num53 / 4.0 * 3.0) + num41)
                            {
                                num37 = num74 * Math.Sin(num85 / num74);
                                num39 = Math.Sqrt(Math.Abs((num75 * num75) - (num37 * num37)));
                                num31 = (num74 * Math.Cos(num85 / num74) * Math.Tan(num76 * toRadians)) + (1.0 / Math.Cos(num76 * toRadians) * num39);
                                num85 += num40;
                                if (num31 > array4[num84])
                                {
                                    array4[num84] = num31;
                                }
                            }
                            num84++;
                        }
                    }
                    if (diameter2 >= diameter1)
                    {
                        num84 = 0;
                        num40 = num53 / 720.0;
                        for (endY = 0.0; endY <= num53; endY += num40)
                        {
                            num51 = num75 * Math.Cos(endY / num75);
                            num38 = num75 * Math.Sin(endY / num75);
                            num39 = Math.Sqrt((num74 * num74) - (num51 * num51));
                            num12 = (num38 * Math.Tan((0.0 - num76) * toRadians)) + (1.0 / Math.Cos((0.0 - num76) * toRadians) * num39);
                            if (array2[num84] <= 0.0)
                            {
                                array5[num84] = num12;
                                startY = 0.0 - num12;
                            }
                            else
                            {
                                array5[num84] = -1.0;
                            }
                            num84++;
                        }
                        num84 = 0;
                        for (endY = 0.0; endY <= num53; endY += num40)
                        {
                            if (array5[num84] > array4[num84])
                            {
                                array4[num84] = array5[num84];
                            }
                            num84++;
                        }
                    }
                }
                if (diameter3 > 0.0)
                {
                    if (diameter3 < diameter1)
                    {
                        num41 = num78 * Math.Atan(num79 / num78 / Math.Sqrt(1.0 - (num79 / num78 * (num79 / num78))));
                        num84 = 0;
                        num85 = 0.0 - num41;
                        num40 = num53 / 720.0;
                        for (endY = 0.0; endY <= num53; endY += num40)
                        {
                            if (endY >= (num53 / 4.0 * 3.0) - num41 && endY <= (num53 / 4.0 * 3.0) + num41)
                            {
                                num37 = num78 * Math.Sin(num85 / num78);
                                num39 = Math.Sqrt(Math.Abs((num79 * num79) - (num37 * num37)));
                                num31 = (num78 * Math.Cos(num85 / num78) * Math.Tan(num80 * toRadians)) + (1.0 / Math.Cos(num80 * toRadians) * num39);
                                num85 += num40;
                                if (num31 > array4[num84])
                                {
                                    array4[num84] = num31;
                                }
                            }
                            num84++;
                        }
                    }
                    if (diameter3 >= diameter1)
                    {
                        num84 = 0;
                        num40 = num53 / 720.0;
                        for (endY = 0.0; endY <= num53; endY += num40)
                        {
                            num51 = num79 * Math.Cos(endY / num79);
                            num38 = num79 * Math.Sin(endY / num79);
                            num39 = Math.Sqrt((num78 * num78) - (num51 * num51));
                            num12 = (num38 * Math.Tan(num80 * toRadians)) + (1.0 / Math.Cos(num80 * toRadians) * num39);
                            array5[num84] = array3[num84] <= 0.0 ? num12 : -1.0;
                            num84++;
                        }
                        num84 = 0;
                        for (endY = 0.0; endY <= num53; endY += num40)
                        {
                            if (array5[num84] > array4[num84])
                            {
                                array4[num84] = array5[num84];
                            }
                            num84++;
                        }
                    }
                }
                num84 = 0;
                num40 = num53 / 720.0;
                for (endY = 0.0; endY <= num53; endY += num40)
                {
                    if (array5[num84] > array4[num84])
                    {
                        array4[num84] = array5[num84];
                    }
                    if (endY != 0.0 && array4[num84] > -1.0)
                    {
                        ix = lines[1].Add(new Line(startY, startX, 0.0 - array4[num84], endY, 2));
                        _ = indices[1].Add(new DrawingObject(2, ix));
                    }
                    startX = endY;
                    startY = 0.0 - array4[num84];
                    num84++;
                }
                ix = lines[1].Add(new Line(0.0 - array4[719], diameter1 * Math.PI, 0.0 - length1, diameter1 * Math.PI, 1));
                _ = indices[1].Add(new DrawingObject(2, ix));
                ix = lines[1].Add(new Line(0.0 - length1, diameter1 * Math.PI, 0.0 - length1, 0.0, 2));
                _ = indices[1].Add(new DrawingObject(2, ix));
                ix = lines[1].Add(new Line(0.0 - length1, 0.0, 0.0 - array4[0], 0.0, 1));
                _ = indices[1].Add(new DrawingObject(2, ix));
            }
            if (diameter3 > 0.0)
            {
                num71 = mainDiameter / 2.0;
                num72 = diameter3 / 2.0;
                num73 = 0.0;
                num53 = 2.0 * num72 * Math.PI;
                num74 = diameter3;
                num75 = diameter2;
                if (diameter2 > diameter3)
                {
                    num75 = diameter3;
                    num74 = diameter2;
                }
                num75 /= 2.0;
                num74 /= 2.0;
                num76 = num21;
                _ = 2.0 * num75 * Math.PI;
                num78 = diameter3;
                num79 = diameter1;
                if (diameter1 > diameter3)
                {
                    num79 = diameter3;
                    num78 = diameter1;
                }
                num79 /= 2.0;
                num78 /= 2.0;
                num80 = 90.0 - (angle3 - angle1);
                _ = 2.0 * num79 * Math.PI;
                num84 = 0;
                for (endY = 0.0; endY < array.Length; endY++)
                {
                    array[num84] = array2[num84] = array3[num84] = 0.0;
                    num84++;
                }
                num41 = num71 * Math.Atan(num72 / num71 / Math.Sqrt(1.0 - (num72 / num71 * (num72 / num71))));
                num40 = num41 / 180.0;
                num84 = 0;
                for (num85 = 0.0; num85 <= num41 * 4.0; num85 += num40)
                {
                    num37 = num71 * Math.Sin(endY / num71);
                    num39 = Math.Sqrt(Math.Abs((num72 * num72) - (num37 * num37)));
                    if (num85 <= num41 || num85 > num41 * 3.0)
                    {
                        num31 = (num71 * Math.Cos(endY / num71) * Math.Tan(0.0 * toRadians)) + (1.0 / Math.Cos(0.0 * toRadians) * num39);
                    }
                    else if (num85 > num41 && num85 <= num41 * 3.0)
                    {
                        num31 = (num71 * Math.Cos(endY / num71) * Math.Tan(0.0 * toRadians)) - (1.0 / Math.Cos(0.0 * toRadians) * num39);
                    }
                    array[num84] = num31 - branchPosition;
                    num84++;
                    if (num85 + num40 <= num41 || num85 + num40 > num41 * 3.0)
                    {
                        endY += num40;
                    }
                    else if (num85 + num40 > num41 && num85 + num40 <= num41 * 3.0)
                    {
                        endY -= num40;
                    }
                }
                if (diameter2 > 0.0)
                {
                    num41 = num74 * Math.Atan(num75 / num74 / Math.Sqrt(1.0 - (num75 / num74 * (num75 / num74))));
                    num40 = num41 / 180.0;
                    num84 = 0;
                    endY = 0.0 - num41;
                    for (num85 = 0.0; num85 <= num41 * 4.0; num85 += num40)
                    {
                        num37 = num74 * Math.Sin(endY / num74);
                        num39 = Math.Sqrt(Math.Abs((num75 * num75) - (num37 * num37)));
                        if (num85 <= num41 * 2.0)
                        {
                            num31 = (num74 * Math.Cos(endY / num74) * Math.Tan((0.0 - num76) * toRadians)) + (1.0 / Math.Cos((0.0 - num76) * toRadians) * num39);
                        }
                        else if (num85 > num41 * 2.0)
                        {
                            num31 = (num74 * Math.Cos(endY / num74) * Math.Tan((0.0 - num76) * toRadians)) - (1.0 / Math.Cos((0.0 - num76) * toRadians) * num39);
                        }
                        array2[num84] = num31;
                        num84++;
                        if (num85 + num40 < num41 * 2.0)
                        {
                            endY += num40;
                        }
                        else if (num85 + num40 > num41 * 2.0)
                        {
                            endY -= num40;
                        }
                    }
                }
                if (diameter1 > 0.0)
                {
                    num41 = num78 * Math.Atan(num79 / num78 / Math.Sqrt(1.0 - (num79 / num78 * (num79 / num78))));
                    num40 = num41 / 180.0;
                    num84 = 0;
                    endY = 0.0 - num41;
                    for (num85 = 0.0; num85 <= num41 * 4.0; num85 += num40)
                    {
                        num37 = num78 * Math.Sin(endY / num78);
                        num39 = Math.Sqrt(Math.Abs((num79 * num79) - (num37 * num37)));
                        if (num85 <= num41 * 2.0)
                        {
                            num31 = (num78 * Math.Cos(endY / num78) * Math.Tan(num76 * toRadians)) + (1.0 / Math.Cos(num76 * toRadians) * num39);
                        }
                        else if (num85 > num41 * 2.0)
                        {
                            num31 = (num78 * Math.Cos(endY / num78) * Math.Tan(num76 * toRadians)) - (1.0 / Math.Cos(num76 * toRadians) * num39);
                        }
                        array3[num84] = num31;
                        num84++;
                        if (num85 + num40 < num41 * 2.0)
                        {
                            endY += num40;
                        }
                        else if (num85 + num40 > num41 * 2.0)
                        {
                            endY -= num40;
                        }
                    }
                }
                num84 = 0;
                num40 = num53 / 720.0;
                for (endY = 0.0; endY <= num53; endY += num40)
                {
                    num51 = num72 * Math.Cos((endY + (num53 / 4.0)) / num72);
                    num38 = num72 * Math.Sin((endY + (num53 / 4.0)) / num72);
                    num39 = Math.Sqrt((num71 * num71) - (num51 * num51));
                    num12 = (num38 * Math.Tan(num73 * toRadians)) + (1.0 / Math.Cos(num73 * toRadians) * num39);
                    array4[num84] = array[num84] <= 0.0 ? num12 : -1.0;
                    num84++;
                }
                if (diameter2 > 0.0)
                {
                    if (diameter2 < diameter3)
                    {
                        num41 = num74 * Math.Atan(num75 / num74 / Math.Sqrt(1.0 - (num75 / num74 * (num75 / num74))));
                        num84 = 0;
                        num85 = 0.0 - num41;
                        num40 = num53 / 720.0;
                        for (endY = 0.0; endY <= num53; endY += num40)
                        {
                            if (endY >= (num53 / 4.0 * 3.0) - num41 && endY <= (num53 / 4.0 * 3.0) + num41)
                            {
                                num37 = num74 * Math.Sin(num85 / num74);
                                num39 = Math.Sqrt(Math.Abs((num75 * num75) - (num37 * num37)));
                                num31 = (num74 * Math.Cos(num85 / num74) * Math.Tan(num76 * toRadians)) + (1.0 / Math.Cos(num76 * toRadians) * num39);
                                num85 += num40;
                                if (num31 > array4[num84])
                                {
                                    array4[num84] = num31;
                                }
                            }
                            num84++;
                        }
                    }
                    if (diameter2 >= diameter3)
                    {
                        num84 = 0;
                        num40 = num53 / 720.0;
                        for (endY = 0.0; endY <= num53; endY += num40)
                        {
                            num51 = num75 * Math.Cos(endY / num75);
                            num38 = num75 * Math.Sin(endY / num75);
                            num39 = Math.Sqrt((num74 * num74) - (num51 * num51));
                            num12 = (num38 * Math.Tan((0.0 - num76) * toRadians)) + (1.0 / Math.Cos((0.0 - num76) * toRadians) * num39);
                            array5[num84] = array2[num84] <= 0.0 ? num12 : -1.0;
                            num84++;
                        }
                        num84 = 0;
                        for (endY = 0.0; endY <= num53; endY += num40)
                        {
                            if (array5[num84] > array4[num84])
                            {
                                array4[num84] = array5[num84];
                            }
                            num84++;
                        }
                    }
                }
                if (diameter1 > 0.0)
                {
                    if (diameter1 < diameter3)
                    {
                        num41 = num78 * Math.Atan(num79 / num78 / Math.Sqrt(1.0 - (num79 / num78 * (num79 / num78))));
                        num84 = 0;
                        num85 = 0.0 - num41;
                        num40 = num53 / 720.0;
                        for (endY = 0.0; endY <= num53; endY += num40)
                        {
                            if (endY >= (num53 / 4.0 * 3.0) - num41 && endY <= (num53 / 4.0 * 3.0) + num41)
                            {
                                num37 = num78 * Math.Sin(num85 / num78);
                                num39 = Math.Sqrt(Math.Abs((num79 * num79) - (num37 * num37)));
                                num31 = (num78 * Math.Cos(num85 / num78) * Math.Tan(num80 * toRadians)) + (1.0 / Math.Cos(num80 * toRadians) * num39);
                                num85 += num40;
                                if (num31 > array4[num84])
                                {
                                    array4[num84] = num31;
                                }
                            }
                            num84++;
                        }
                    }
                    if (diameter1 >= diameter3)
                    {
                        num84 = 0;
                        num40 = num53 / 720.0;
                        for (endY = 0.0; endY <= num53; endY += num40)
                        {
                            num51 = num79 * Math.Cos(endY / num79);
                            num38 = num79 * Math.Sin(endY / num79);
                            num39 = Math.Sqrt((num78 * num78) - (num51 * num51));
                            num12 = (num38 * Math.Tan(num80 * toRadians)) + (1.0 / Math.Cos(num80 * toRadians) * num39);
                            array5[num84] = array3[num84] <= 0.0 ? num12 : -1.0;
                            num84++;
                        }
                        num84 = 0;
                        for (endY = 0.0; endY <= num53; endY += num40)
                        {
                            if (array5[num84] > array4[num84])
                            {
                                array4[num84] = array5[num84];
                            }
                            num84++;
                        }
                    }
                }
                num84 = 0;
                num40 = num53 / 720.0;
                for (endY = 0.0; endY <= num53; endY += num40)
                {
                    if (endY != 0.0 && array4[num84] > -1.0)
                    {
                        ix = lines[3].Add(new Line(startY, startX, 0.0 - array4[num84], endY, 4));
                        _ = indices[3].Add(new DrawingObject(2, ix));
                    }
                    startX = endY;
                    startY = 0.0 - array4[num84];
                    num84++;
                }
                ix = lines[3].Add(new Line(0.0 - array4[719], diameter3 * Math.PI, 0.0 - length3, diameter3 * Math.PI, 1));
                _ = indices[3].Add(new DrawingObject(2, ix));
                ix = lines[3].Add(new Line(0.0 - length3, diameter3 * Math.PI, 0.0 - length3, 0.0, 4));
                _ = indices[3].Add(new DrawingObject(2, ix));
                ix = lines[3].Add(new Line(0.0 - length3, 0.0, 0.0 - array4[0], 0.0, 1));
                _ = indices[3].Add(new DrawingObject(2, ix));
            }
            if (!(diameter2 > 0.0))
            {
                return;
            }
            num71 = mainDiameter / 2.0;
            num72 = diameter2 / 2.0;
            num73 = 0.0;
            num53 = 2.0 * num72 * Math.PI;
            num74 = diameter1;
            num75 = diameter2;
            if (diameter2 > diameter1)
            {
                num75 = diameter1;
                num74 = diameter2;
            }
            num75 /= 2.0;
            num74 /= 2.0;
            num76 = 0.0 - num20;
            _ = 2.0 * num75 * Math.PI;
            num78 = diameter2;
            num79 = diameter3;
            if (diameter3 > diameter2)
            {
                num79 = diameter2;
                num78 = diameter3;
            }
            num79 /= 2.0;
            num78 /= 2.0;
            num80 = 0.0 - num21;
            _ = 2.0 * num79 * Math.PI;
            num84 = 0;
            for (endY = 0.0; endY < array.Length; endY++)
            {
                array[num84] = array2[num84] = array3[num84] = 0.0;
                num84++;
            }
            num41 = num71 * Math.Atan(num72 / num71 / Math.Sqrt(1.0 - (num72 / num71 * (num72 / num71))));
            num40 = num41 / 180.0;
            num84 = 0;
            for (num85 = 0.0; num85 <= num41 * 4.0; num85 += num40)
            {
                num37 = num71 * Math.Sin(endY / num71);
                num39 = Math.Sqrt(Math.Abs((num72 * num72) - (num37 * num37)));
                if (num85 <= num41 || num85 > num41 * 3.0)
                {
                    num31 = (num71 * Math.Cos(endY / num71) * Math.Tan(0.0 * toRadians)) + (1.0 / Math.Cos(0.0 * toRadians) * num39);
                }
                else if (num85 > num41 && num85 <= num41 * 3.0)
                {
                    num31 = (num71 * Math.Cos(endY / num71) * Math.Tan(0.0 * toRadians)) - (1.0 / Math.Cos(0.0 * toRadians) * num39);
                }
                array[num84] = num31 - branchPosition;
                num84++;
                if (num85 + num40 <= num41 || num85 + num40 > num41 * 3.0)
                {
                    endY += num40;
                }
                else if (num85 + num40 > num41 && num85 + num40 <= num41 * 3.0)
                {
                    endY -= num40;
                }
            }
            if (diameter1 > 0.0)
            {
                num41 = num74 * Math.Atan(num75 / num74 / Math.Sqrt(1.0 - (num75 / num74 * (num75 / num74))));
                num40 = num41 / 180.0;
                num84 = 0;
                endY = 0.0 - num41;
                for (num85 = 0.0; num85 <= num41 * 4.0; num85 += num40)
                {
                    num37 = num74 * Math.Sin(endY / num74);
                    num39 = Math.Sqrt(Math.Abs((num75 * num75) - (num37 * num37)));
                    if (num85 <= num41 * 2.0)
                    {
                        num31 = (num74 * Math.Cos(endY / num74) * Math.Tan(num76 * toRadians)) - (1.0 / Math.Cos(num76 * toRadians) * num39);
                    }
                    else if (num85 > num41 * 2.0)
                    {
                        num31 = (num74 * Math.Cos(endY / num74) * Math.Tan(num76 * toRadians)) + (1.0 / Math.Cos(num76 * toRadians) * num39);
                    }
                    array2[num84] = num31;
                    num84++;
                    if (num85 + num40 < num41 * 2.0)
                    {
                        endY += num40;
                    }
                    else if (num85 + num40 > num41 * 2.0)
                    {
                        endY -= num40;
                    }
                }
            }
            if (diameter3 > 0.0)
            {
                num41 = num78 * Math.Atan(num79 / num78 / Math.Sqrt(1.0 - (num79 / num78 * (num79 / num78))));
                num40 = num41 / 180.0;
                num84 = 0;
                endY = 0.0 - num41;
                for (num85 = 0.0; num85 <= num41 * 4.0; num85 += num40)
                {
                    num37 = num78 * Math.Sin(endY / num78);
                    num39 = Math.Sqrt(Math.Abs((num79 * num79) - (num37 * num37)));
                    if (num85 <= num41 * 2.0)
                    {
                        num31 = (num78 * Math.Cos(endY / num78) * Math.Tan(num76 * toRadians)) + (1.0 / Math.Cos(num76 * toRadians) * num39);
                    }
                    else if (num85 > num41 * 2.0)
                    {
                        num31 = (num78 * Math.Cos(endY / num78) * Math.Tan(num76 * toRadians)) - (1.0 / Math.Cos(num76 * toRadians) * num39);
                    }
                    array3[num84] = num31;
                    num84++;
                    if (num85 + num40 < num41 * 2.0)
                    {
                        endY += num40;
                    }
                    else if (num85 + num40 > num41 * 2.0)
                    {
                        endY -= num40;
                    }
                }
            }
            num84 = 0;
            num40 = num53 / 720.0;
            for (endY = 0.0; endY <= num53; endY += num40)
            {
                num51 = num72 * Math.Cos((endY + (num53 / 4.0)) / num72);
                num38 = num72 * Math.Sin((endY + (num53 / 4.0)) / num72);
                num39 = Math.Sqrt((num71 * num71) - (num51 * num51));
                num12 = (num38 * Math.Tan(num73 * toRadians)) + (1.0 / Math.Cos(num73 * toRadians) * num39);
                array4[num84] = array[num84] <= 0.0 ? num12 : -1.0;
                num84++;
            }
            if (diameter1 > 0.0)
            {
                if (diameter1 < diameter2)
                {
                    num41 = num74 * Math.Atan(num75 / num74 / Math.Sqrt(1.0 - (num75 / num74 * (num75 / num74))));
                    num84 = 0;
                    num85 = 0.0 - num41;
                    num40 = num53 / 720.0;
                    for (endY = 0.0; endY <= num53; endY += num40)
                    {
                        if (endY >= (num53 / 4.0) - num41 && endY <= (num53 / 4.0) + num41)
                        {
                            num37 = num74 * Math.Sin(num85 / num74);
                            num39 = Math.Sqrt(Math.Abs((num75 * num75) - (num37 * num37)));
                            num31 = (num74 * Math.Cos(num85 / num74) * Math.Tan((0.0 - num76) * toRadians)) + (1.0 / Math.Cos((0.0 - num76) * toRadians) * num39);
                            num85 += num40;
                            if (num31 > array4[num84])
                            {
                                array4[num84] = num31;
                            }
                        }
                        num84++;
                    }
                }
                if (diameter1 >= diameter2)
                {
                    num84 = 0;
                    num40 = num53 / 720.0;
                    for (endY = 0.0; endY <= num53; endY += num40)
                    {
                        num51 = num75 * Math.Cos(endY / num75);
                        num38 = num75 * Math.Sin(endY / num75);
                        num39 = Math.Sqrt((num74 * num74) - (num51 * num51));
                        num12 = (num38 * Math.Tan((0.0 - num76) * toRadians)) + (1.0 / Math.Cos((0.0 - num76) * toRadians) * num39);
                        array5[num84] = array2[num84] <= 0.0 ? num12 : -1.0;
                        num84++;
                    }
                    num84 = 0;
                    for (endY = 0.0; endY <= num53; endY += num40)
                    {
                        if (array5[num84] > array4[num84])
                        {
                            array4[num84] = array5[num84];
                        }
                        num84++;
                    }
                }
            }
            if (diameter3 > 0.0)
            {
                if (diameter3 < diameter2)
                {
                    num41 = num78 * Math.Atan(num79 / num78 / Math.Sqrt(1.0 - (num79 / num78 * (num79 / num78))));
                    num84 = 0;
                    num85 = 0.0 - num41;
                    num40 = num53 / 720.0;
                    for (endY = 0.0; endY <= num53; endY += num40)
                    {
                        if (endY >= (num53 / 4.0 * 3.0) - num41 && endY <= (num53 / 4.0 * 3.0) + num41)
                        {
                            num37 = num78 * Math.Sin(num85 / num78);
                            num39 = Math.Sqrt(Math.Abs((num79 * num79) - (num37 * num37)));
                            num31 = (num78 * Math.Cos(num85 / num78) * Math.Tan((0.0 - num80) * toRadians)) + (1.0 / Math.Cos((0.0 - num80) * toRadians) * num39);
                            num85 += num40;
                            if (num31 > array4[num84])
                            {
                                array4[num84] = num31;
                            }
                        }
                        num84++;
                    }
                }
                if (diameter3 >= diameter2)
                {
                    num84 = 0;
                    num40 = num53 / 720.0;
                    for (endY = 0.0; endY <= num53; endY += num40)
                    {
                        num51 = num79 * Math.Cos(endY / num79);
                        num38 = num79 * Math.Sin(endY / num79);
                        num39 = Math.Sqrt((num78 * num78) - (num51 * num51));
                        num12 = (num38 * Math.Tan(num80 * toRadians)) + (1.0 / Math.Cos(num80 * toRadians) * num39);
                        array5[num84] = array3[num84] <= 0.0 ? num12 : -1.0;
                        num84++;
                    }
                    num84 = 0;
                    for (endY = 0.0; endY <= num53; endY += num40)
                    {
                        if (array5[num84] > array4[num84])
                        {
                            array4[num84] = array5[num84];
                        }
                        num84++;
                    }
                }
            }
            num84 = 0;
            num40 = num53 / 720.0;
            for (endY = 0.0; endY <= num53; endY += num40)
            {
                if (endY != 0.0 && array4[num84] > -1.0)
                {
                    ix = lines[2].Add(new Line(startY, startX, 0.0 - array4[num84], endY, 3));
                    _ = indices[2].Add(new DrawingObject(2, ix));
                }
                startX = endY;
                startY = 0.0 - array4[num84];
                num84++;
            }
            ix = lines[2].Add(new Line(0.0 - array4[719], diameter2 * Math.PI, 0.0 - length2, diameter2 * Math.PI, 1));
            _ = indices[2].Add(new DrawingObject(2, ix));
            ix = lines[2].Add(new Line(0.0 - length2, diameter2 * Math.PI, 0.0 - length2, 0.0, 3));
            _ = indices[2].Add(new DrawingObject(2, ix));
            ix = lines[2].Add(new Line(0.0 - length2, 0.0, 0.0 - array4[0], 0.0, 1));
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
            for (int i = 0; i < branches.Length; i++)
            {
                AddHole(lines, indices, radius, branches[i].Diameter / 2.0, 90.0 - branches[i].Angle, branchPosition, 0.0, 360.0, i + 2, false);
            }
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
        private static void AddHole(ArrayList lines, ArrayList indices, double radius, double branchRadius, double lean, double branchPosition, double shift, double steps, int color, bool onlyBeforeAxis)
        {
            double half = radius * Math.Atan(branchRadius / radius / Math.Sqrt(1.0 - (branchRadius / radius * (branchRadius / radius))));
            double step = half / steps;
            double slope = lean * ToRadians;
            double startX = 0.0;
            double startY = 0.0;

            void Next(double along, double side, bool draw)
            {
                double across = radius * Math.Sin(along / radius);
                double depth = Math.Sqrt(Math.Abs((branchRadius * branchRadius) - (across * across)));
                double x = (radius * Math.Cos(along / radius) * Math.Tan(slope)) + (side * (1.0 / Math.Cos(slope) * depth)) - branchPosition;
                double y = along + (Math.PI * 2.0 * radius / 2.0) + shift;
                if (draw && (!onlyBeforeAxis || x < 0.0))
                {
                    AddLine(lines, indices, new Line(startX, startY, x, y, color));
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
            double angle12 = 90.0 - (branches[1].Angle - branches[0].Angle);
            double angle23 = 90.0 - (branches[2].Angle - branches[1].Angle);
            double angle13 = 90.0 - (branches[2].Angle - branches[0].Angle);

            // The first branch gives way to the second only where the second one's hole does not reach past its own.
            double InnerEdge(Branch branch)
            {
                double slope = (90.0 - branch.Angle) * ToRadians;
                return (mainRadius * Math.Tan(slope)) - (1.0 / Math.Cos(slope) * (branch.Diameter / 2.0));
            }

            (Neighbour First, Neighbour Second) = index switch
            {
                0 => (new Neighbour(branches[1].Diameter, angle12, 0.0 - angle12, 3.0, InnerEdge(branches[1]) <= InnerEdge(branches[0])),
                      new Neighbour(branches[2].Diameter, angle13, 0.0 - angle13, 3.0)),
                1 => (new Neighbour(branches[0].Diameter, angle12, angle12, 1.0),
                      new Neighbour(branches[2].Diameter, angle23, 0.0 - angle23, 3.0)),
                _ => (new Neighbour(branches[1].Diameter, angle23, angle23, 1.0),
                      new Neighbour(branches[0].Diameter, angle13, angle13, 3.0)),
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
