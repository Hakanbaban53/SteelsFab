using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

namespace SteelsCAM.Pipe.Geometry
{
    internal class PipeCalculations
    {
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
            double num3 = 0.0;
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
                    ix = drwList.Add(new Line(num4 - num, num3 + num10, num6 - num, num5 + num10, 0));
                    _ = objIdentifier.Add(new DrawingObject(2, ix));
                }
                num4 = num6;
                num3 = num5;
            }
            num3 = 0.0;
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
                ix = drwList2.Add(new Line(0.0 - num4 - (clength - (num9 / 2.0)), num3,
                    0.0 - num5 - (clength - (num9 / 2.0)), num7 * num, 0));
                _ = objIdentifier2.Add(new DrawingObject(2, ix));
                num4 = num5;
                num3 = num7 * num;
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
            double num3;
            double num4;
            double num5;
            double num6;
            double num7 = Math.PI * 2.0 * num / 360.0;
            Circumference = Math.PI * 2.0 * num;
            PipeLength = alength;
            Angle = 90.0 - (Angle / 2.0);
            double num8 = Diameter / Math.Tan((90.0 - Angle) * 0.0174532925);
            num3 = 0.0;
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
                    ix = drwList.Add(new Line(0.0 - num4 - (alength - (num8 / 2.0)), num3, 0.0 - num5 - (alength - (num8 / 2.0)), num2 * num7, 0));
                    _ = objIdentifier.Add(new DrawingObject(2, ix));
                    ix = drwList2.Add(new Line(0.0 - num4 - (blength - (num8 / 2.0)), num3, 0.0 - num5 - (blength - (num8 / 2.0)), num2 * num7, 0));
                    _ = objIdentifier2.Add(new DrawingObject(2, ix));
                }
                num4 = num5;
                num3 = num2 * num7;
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
            double num3;
            double num4;
            double num5;
            double num6;
            double num7 = Math.PI * 2.0 * num / 360.0;
            Angle /= (ParcaSayisi * 2.0) + 2.0;
            double num8 = dlength;
            double num9 = elength;
            rlength = (rlength + num) * Math.Sin(Angle * 0.0174532925);
            double num10 = Diameter / Math.Tan((90.0 - Angle) * 0.0174532925);
            num3 = 0.0;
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
                    ix = drwList2.Add(new Line(0.0 - num4 - (num10 / 2.0), num3, 0.0 - num5 - (num10 / 2.0), num2 * num7, 0));
                    _ = objIdentifier2.Add(new DrawingObject(2, ix));
                }
                num4 = num5;
                num3 = num2 * num7;
            }
            ix = drwList2.Add(new Line(0.0 - num10, Math.PI * 2.0 * num, ((0.0 - rlength) * 2.0) + num10, Math.PI * 2.0 * num, 0));
            _ = objIdentifier2.Add(new DrawingObject(2, ix));
            num3 = 0.0;
            num4 = 0.0;
            for (num2 = 0.0; num2 <= 360.0; num2++)
            {
                num6 = num2 * 0.0174532925;
                num5 = -1.0 * (num * Math.Cos(num6)) * Math.Tan(Angle * 0.0174532925);
                if (num2 != 0.0)
                {
                    ix = drwList.Add(new Line(0.0 - num4 - (num8 - (num10 / 2.0)), num3, 0.0 - num5 - (num8 - (num10 / 2.0)), num2 * num7, 0));
                    _ = objIdentifier.Add(new DrawingObject(2, ix));
                    ix = drwList2.Add(new Line(0.0 - num4 - ((rlength * 2.0) - (num10 / 2.0)), num3, 0.0 - num5 - ((rlength * 2.0) - (num10 / 2.0)), num2 * num7, 0));
                    _ = objIdentifier2.Add(new DrawingObject(2, ix));
                    ix = drwList3.Add(new Line(0.0 - num4 - (num9 - (num10 / 2.0)), num3, 0.0 - num5 - (num9 - (num10 / 2.0)), num2 * num7, 0));
                    _ = objIdentifier3.Add(new DrawingObject(2, ix));
                }
                num4 = num5;
                num3 = num2 * num7;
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
            double num3;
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
            num3 = 0.0;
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
                        ix = drwList.Add(new Line(0.0 - num4 - Blength, num3, 0.0 - num7 - Blength, num2 * num11, 0));
                        _ = objIdentifier.Add(new DrawingObject(2, ix));
                        ix = drwList2.Add(new Line(0.0 - num6 - Dlength, num3, 0.0 - num9 - Dlength, num2 * num11, 0));
                        _ = objIdentifier2.Add(new DrawingObject(2, ix));
                        ix = drwList3.Add(new Line(0.0 - num5 - Clength, num3, 0.0 - num8 - Clength, num2 * num11, 0));
                        _ = objIdentifier3.Add(new DrawingObject(2, ix));
                    }
                }
                else
                {
                    num7 = num * Math.Cos(num10) * Math.Tan(num13 * 0.0174532925);
                    num8 = num * Math.Cos(num10) * Math.Tan(num12 * 0.0174532925);
                    num9 = num * Math.Cos(num10) * Math.Tan(num14 * 0.0174532925);
                    ix = drwList.Add(new Line(0.0 - num4 - Blength, num3, 0.0 - num7 - Blength, num2 * num11, 0));
                    _ = objIdentifier.Add(new DrawingObject(2, ix));
                    ix = drwList2.Add(new Line(0.0 - num5 - Dlength, num3, 0.0 - num8 - Dlength, num2 * num11, 0));
                    _ = objIdentifier2.Add(new DrawingObject(2, ix));
                    ix = drwList3.Add(new Line(0.0 - num6 - Clength, num3, 0.0 - num9 - Clength, num2 * num11, 0));
                    _ = objIdentifier3.Add(new DrawingObject(2, ix));
                }
                num4 = num7;
                num3 = num2 * num11;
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
            double num6;
            double startX = 0.0;
            double startY = 0.0;
            double num7 = 0.0174532925;
            num2 = 90.0 - num2;
            double num8;
            _ = Math.Asin(num / num3);
            double num12 = Math.Asin((num + num4) / num3);
            double num13 = Math.PI * 2.0 * num3 / 360.0 * (num12 * 180.0 / Math.PI);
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
                num6 = (num3 * Math.Cos(num5 / num3) * Math.Tan(num2 * num7)) + (num17 * (1.0 / Math.Cos(num2 * num7)));
                if (num5 is > 0.0 and < 1.0)
                {
                    PipeLength = num6;
                    Circumference = num6;
                }
                if (num5 != -1.0 * num15)
                {
                    ix = drwList.Add(new Line(startX, startY, num6 - dlength, num5 + num18));
                    _ = objIdentifier.Add(new DrawingObject(2, ix));
                }
                startX = num6 - dlength;
                startY = num5 + num18;
            }
            for (num5 = 1.0 * num13; num5 >= -1.0 * num15; num5 -= num19)
            {
                num8 = (num3 * Math.Sin(num5 / num3)) - num;
                num17 = Math.Sqrt(Math.Abs((num4 * num4) - (num8 * num8)));
                num6 = (num3 * Math.Cos(num5 / num3) * Math.Tan(num2 * num7)) - (1.0 / Math.Cos(num2 * num7) * num17);
                ix = drwList.Add(new Line(startX, startY, num6 - dlength, num5 + num18));
                _ = objIdentifier.Add(new DrawingObject(2, ix));
                startX = num6 - dlength;
                startY = num5 + num18;
            }
            num5 = -1.0 * num15;
            num8 = (num3 * Math.Sin(num5 / num3)) - num;
            num17 = Math.Sqrt(Math.Abs((num4 * num4) - (num8 * num8)));
            num6 = (num3 * Math.Cos(num5 / num3) * Math.Tan(num2 * num7)) - (1.0 / Math.Cos(num2 * num7) * num17);
            ix = drwList.Add(new Line(startX, startY, num6 - dlength, num5 + num18));
            _ = objIdentifier.Add(new DrawingObject(2, ix));
            ix = drwList.Add(new Line(0.0, 0.0, 0.0, Math.PI * 2.0 * num3, 1));
            _ = objIdentifier.Add(new DrawingObject(2, ix));
            ix = drwList.Add(new Line(0.0, Math.PI * 2.0 * num3, 0.0 - hlength - dlength, Math.PI * 2.0 * num3, 1));
            _ = objIdentifier.Add(new DrawingObject(2, ix));
            ix = drwList.Add(new Line(0.0 - hlength - dlength, Math.PI * 2.0 * num3, 0.0 - hlength - dlength, 0.0, 0));
            _ = objIdentifier.Add(new DrawingObject(2, ix));
            ix = drwList.Add(new Line(0.0 - hlength - dlength, 0.0, 0.0, 0.0, 1));
            _ = objIdentifier.Add(new DrawingObject(2, ix));
            num6 = 0.0;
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
                num6 = (num16 * Math.Tan(num2 * num7)) + (1.0 / Math.Cos(num2 * num7) * num17);
                if (num5 == 0.0 + (Math.PI * num))
                {
                    num25 = num24 = num6;
                }
                else if (num6 < num24)
                {
                    num24 = num6;
                }
            }
            num26 = num6;
            startY = 0.0;
            startX = 0.0;
            for (num5 = 0.0 + (Math.PI * num); num5 <= num21 + (Math.PI * num); num5 += num19)
            {
                num23 = (num4 * Math.Cos((num5 + ((num21 + (Math.PI * num)) / 4.0)) / num4)) - num;
                num16 = num4 * Math.Sin((num5 + ((num21 + (Math.PI * num)) / 4.0)) / num4);
                num17 = Math.Sqrt((num3 * num3) - (num23 * num23));
                num6 = (num16 * Math.Tan(num2 * num7)) + (1.0 / Math.Cos(num2 * num7) * num17);
                if (num5 == num22 / 4 * 3)
                {
                    Circumference = num6;
                }
                if (num5 != 0.0 + (Math.PI * num))
                {
                    ix = drwList2.Add(new Line(startX, startY, 0.0 - num6 + num24, num5 - (Math.PI * num)));
                    _ = objIdentifier2.Add(new DrawingObject(2, ix));
                }
                startY = num5 - (Math.PI * num);
                startX = 0.0 - num6 + num24;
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
            double num4;
            double startX = 0.0;
            double startY = 0.0;
            double num5 = 0.0174532925;
            angle = 90.0 - angle;
            double num6;
            _ = Math.Asin(offset / num);
            double num10 = Math.Asin((offset + num2) / num);
            double num11 = Math.PI * 2.0 * num / 360.0 * (num10 * 180.0 / Math.PI);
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
                num4 = (num * Math.Cos(num3 / num) * Math.Tan(angle * num5)) + (num15 * (1.0 / Math.Cos(angle * num5)));
                if (num3 is > 0.0 and < 1.0)
                {
                    PipeLength = num4;
                    Circumference = num4;
                }
                if (num3 != -1.0 * num13)
                {
                    ix = drwList.Add(new Line(startX, startY, num4 - dlength, num3 + num16));
                    _ = objIdentifier.Add(new DrawingObject(2, ix));
                }
                startX = num4 - dlength;
                startY = num3 + num16;
            }
            for (num3 = 1.0 * num11; num3 >= -1.0 * num13; num3 -= num17)
            {
                num6 = (num * Math.Sin(num3 / num)) - offset;
                num15 = Math.Sqrt(Math.Abs((num2 * num2) - (num6 * num6)));
                num4 = (num * Math.Cos(num3 / num) * Math.Tan(angle * num5)) - (1.0 / Math.Cos(angle * num5) * num15);
                ix = drwList.Add(new Line(startX, startY, num4 - dlength, num3 + num16));
                _ = objIdentifier.Add(new DrawingObject(2, ix));
                startX = num4 - dlength;
                startY = num3 + num16;
            }
            num3 = -1.0 * num13;
            num6 = (num * Math.Sin(num3 / num)) - offset;
            num15 = Math.Sqrt(Math.Abs((num2 * num2) - (num6 * num6)));
            num4 = (num * Math.Cos(num3 / num) * Math.Tan(angle * num5)) - (1.0 / Math.Cos(angle * num5) * num15);
            ix = drwList.Add(new Line(startX, startY, num4 - dlength, num3 + num16));
            _ = objIdentifier.Add(new DrawingObject(2, ix));
            ix = drwList.Add(new Line(0.0, 0.0, 0.0, Math.PI * 2.0 * num, 1));
            _ = objIdentifier.Add(new DrawingObject(2, ix));
            ix = drwList.Add(new Line(0.0, Math.PI * 2.0 * num, 0.0 - hlength - dlength, Math.PI * 2.0 * num, 1));
            _ = objIdentifier.Add(new DrawingObject(2, ix));
            ix = drwList.Add(new Line(0.0 - hlength - dlength, Math.PI * 2.0 * num, 0.0 - hlength - dlength, 0.0, 0));
            _ = objIdentifier.Add(new DrawingObject(2, ix));
            ix = drwList.Add(new Line(0.0 - hlength - dlength, 0.0, 0.0, 0.0, 1));
            _ = objIdentifier.Add(new DrawingObject(2, ix));
            num4 = 0.0;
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
                num4 = (num14 * Math.Tan(angle * num5)) + (1.0 / Math.Cos(angle * num5) * num15);
                if (num3 == 0.0 + (Math.PI * offset))
                {
                    num23 = num22 = num4;
                }
                else if (num4 < num22)
                {
                    num22 = num4;
                }
            }
            num24 = num4;
            startY = 0.0;
            startX = 0.0;
            for (num3 = 0.0 + (Math.PI * offset); num3 <= num19 + (Math.PI * offset); num3 += num17)
            {
                num21 = (num2 * Math.Cos((num3 + ((num19 + (Math.PI * offset)) / 4.0)) / num2)) - offset;
                num14 = num2 * Math.Sin((num3 + ((num19 + (Math.PI * offset)) / 4.0)) / num2);
                num15 = Math.Sqrt((num * num) - (num21 * num21));
                num4 = (num14 * Math.Tan(angle * num5)) + (1.0 / Math.Cos(angle * num5) * num15);
                if (num3 == num20 / 4 * 3)
                {
                    Circumference = num4;
                }
                if (num3 != 0.0 + (Math.PI * offset))
                {
                    ix = drwList2.Add(new Line(startX, startY, 0.0 - num4 + num22, num3 - (Math.PI * offset)));
                    _ = objIdentifier2.Add(new DrawingObject(2, ix));
                }
                startY = num3 - (Math.PI * offset);
                startX = 0.0 - num4 + num22;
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
            double num20;
            double num21;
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
            for (num20 = -1.0 * num30; num20 <= num30; num20 += num19)
            {
                num27 = num * Math.Sin(num20 / num);
                num29 = Math.Sqrt(Math.Abs((num3 * num3) - (num27 * num27)));
                num21 = (num * Math.Cos(num20 / num) * Math.Tan(num4 * num26)) + (1.0 / Math.Cos(num4 * num26) * num29);
                if (num20 != -1.0 * num30)
                {
                    ix = drwList.Add(new Line(startX, startY, num21 - k1, num20 + num30));
                    _ = objIdentifier.Add(new DrawingObject(2, ix));
                }
                startX = num21 - k1;
                startY = num20 + num30;
            }
            for (num20 = 1.0 * num30; num20 >= -1.0 * num30; num20 -= num19)
            {
                num27 = num * Math.Sin(num20 / num);
                num29 = Math.Sqrt(Math.Abs((num3 * num3) - (num27 * num27)));
                num21 = (num * Math.Cos(num20 / num) * Math.Tan(num4 * num26)) - (1.0 / Math.Cos(num4 * num26) * num29);
                ix = drwList.Add(new Line(startX, startY, num21 - k1, num20 + num30));
                _ = objIdentifier.Add(new DrawingObject(2, ix));
                startX = num21 - k1;
                startY = num20 + num30;
            }
            num20 = -1.0 * num30;
            num27 = num * Math.Sin(num20 / num);
            num29 = Math.Sqrt(Math.Abs((num3 * num3) - (num27 * num27)));
            num21 = (num * Math.Cos(num20 / num) * Math.Tan(num4 * num26)) - (1.0 / Math.Cos(num4 * num26) * num29);
            ix = drwList.Add(new Line(startX, startY, num21 - k1, num20 + num30));
            _ = objIdentifier.Add(new DrawingObject(2, ix));
            for (num20 = -1.0 * num30; num20 <= num30; num20 += num19)
            {
                num27 = num * Math.Sin(num20 / num);
                num29 = Math.Sqrt(Math.Abs((num3 * num3) - (num27 * num27)));
                num21 = (num * Math.Cos(num20 / num) * Math.Tan(num5 * num26)) + (1.0 / Math.Cos(num5 * num26) * num29);
                if (num20 != -1.0 * num30)
                {
                    ix = drwList.Add(new Line(startX, startY, num21 - k1, num20 + num30, 2));
                    _ = objIdentifier.Add(new DrawingObject(2, ix));
                }
                startX = num21 - k1;
                startY = num20 + num30;
            }
            for (num20 = 1.0 * num30; num20 >= -1.0 * num30; num20 -= num19)
            {
                num27 = num * Math.Sin(num20 / num);
                num29 = Math.Sqrt(Math.Abs((num3 * num3) - (num27 * num27)));
                num21 = (num * Math.Cos(num20 / num) * Math.Tan(num5 * num26)) - (1.0 / Math.Cos(num5 * num26) * num29);
                ix = drwList.Add(new Line(startX, startY, num21 - k1, num20 + num30, 2));
                _ = objIdentifier.Add(new DrawingObject(2, ix));
                startX = num21 - k1;
                startY = num20 + num30;
            }
            num20 = -1.0 * num30;
            num27 = num * Math.Sin(num20 / num);
            num29 = Math.Sqrt(Math.Abs((num3 * num3) - (num27 * num27)));
            num21 = (num * Math.Cos(num20 / num) * Math.Tan(num5 * num26)) - (1.0 / Math.Cos(num5 * num26) * num29);
            ix = drwList.Add(new Line(startX, startY, num21 - k1, num20 + num30, 2));
            _ = objIdentifier.Add(new DrawingObject(2, ix));
            for (num20 = -1.0 * num30; num20 <= num30; num20 += num19)
            {
                num27 = num * Math.Sin(num20 / num);
                num29 = Math.Sqrt(Math.Abs((num3 * num3) - (num27 * num27)));
                num21 = (num * Math.Cos(num20 / num) * Math.Tan(num6 * num26)) + (1.0 / Math.Cos(num6 * num26) * num29);
                if (num20 != -1.0 * num30)
                {
                    ix = drwList.Add(new Line(startX, startY, num21 - k1, num20 + num30, 3));
                    _ = objIdentifier.Add(new DrawingObject(2, ix));
                }
                startX = num21 - k1;
                startY = num20 + num30;
            }
            for (num20 = 1.0 * num30; num20 >= -1.0 * num30; num20 -= num19)
            {
                num27 = num * Math.Sin(num20 / num);
                num29 = Math.Sqrt(Math.Abs((num3 * num3) - (num27 * num27)));
                num21 = (num * Math.Cos(num20 / num) * Math.Tan(num6 * num26)) - (1.0 / Math.Cos(num6 * num26) * num29);
                ix = drwList.Add(new Line(startX, startY, num21 - k1, num20 + num30, 3));
                _ = objIdentifier.Add(new DrawingObject(2, ix));
                startX = num21 - k1;
                startY = num20 + num30;
            }
            num20 = -1.0 * num30;
            num27 = num * Math.Sin(num20 / num);
            num29 = Math.Sqrt(Math.Abs((num3 * num3) - (num27 * num27)));
            num21 = (num * Math.Cos(num20 / num) * Math.Tan(num6 * num26)) - (1.0 / Math.Cos(num6 * num26) * num29);
            ix = drwList.Add(new Line(startX, startY, num21 - k1, num20 + num30, 3));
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
            num21 = 0.0;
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
            for (num20 = 0.0; num20 <= num40 / 2.0; num20 += num19)
            {
                num42 = num2 * Math.Cos(num20 / num2);
                num28 = num2 * Math.Sin(num20 / num2);
                num29 = Math.Sqrt((num * num) - (num42 * num42));
                num7 = (num28 * Math.Tan(num4 * num26)) + (1.0 / Math.Cos(num4 * num26) * num29);
                num9 = (num28 * Math.Tan(num5 * num26)) + (1.0 / Math.Cos(num5 * num26) * num29);
                num11 = (num28 * Math.Tan(num6 * num26)) + (1.0 / Math.Cos(num6 * num26) * num29);
                num8 = (num2 * Math.Sin((num20 + (Math.PI / 2.0)) / num2) * Math.Tan(num14 * num26)) + (1.0 / Math.Cos(num14 * num26) * Math.Sqrt((num2 * num2) - (num2 * Math.Cos((num20 + (Math.PI / 2.0)) / num2) * (num2 * Math.Cos((num20 + (Math.PI / 2.0)) / num2)))));
                num10 = (num2 * Math.Sin((num20 + (Math.PI / 2.0)) / num2) * Math.Tan(num16 * num26)) + (1.0 / Math.Cos(num16 * num26) * Math.Sqrt((num2 * num2) - (num2 * Math.Cos((num20 + (Math.PI / 2.0)) / num2) * (num2 * Math.Cos((num20 + (Math.PI / 2.0)) / num2)))));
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
                if (num20 == 0.0)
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
            for (num20 = num40 / 2.0; num20 <= num40; num20 += num19)
            {
                num42 = num2 * Math.Cos(num20 / num2);
                num28 = num2 * Math.Sin(num20 / num2);
                num29 = Math.Sqrt((num * num) - (num42 * num42));
                num7 = (num28 * Math.Tan(num13 * num26)) + (1.0 / Math.Cos(num13 * num26) * num29);
                num9 = (num28 * Math.Tan(num5 * num26)) + (1.0 / Math.Cos(num5 * num26) * num29);
                num11 = (num28 * Math.Tan(num6 * num26)) + (1.0 / Math.Cos(num6 * num26) * num29);
                num8 = (num2 * Math.Sin((num20 - (num40 / 2.0)) / num2) * Math.Tan(num14 * num26)) + (1.0 / Math.Cos(num14 * num26) * Math.Sqrt((num2 * num2) - (num2 * Math.Cos((num20 - (num40 / 2.0)) / num2) * (num2 * Math.Cos((num20 - (num40 / 2.0)) / num2)))));
                num10 = (num2 * Math.Sin((num20 - (num40 / 2.0)) / num2) * Math.Tan(num16 * num26)) + (1.0 / Math.Cos(num16 * num26) * Math.Sqrt((num2 * num2) - (num2 * Math.Cos((num20 - (num40 / 2.0)) / num2) * (num2 * Math.Cos((num20 - (num40 / 2.0)) / num2)))));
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
                if (num20 == 0.0)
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
            for (num20 = 0.0; num20 <= num40 / 2.0; num20 += num19)
            {
                num42 = num2 * Math.Cos(num20 / num2);
                num28 = num2 * Math.Sin(num20 / num2);
                num29 = Math.Sqrt((num * num) - (num42 * num42));
                num7 = (num28 * Math.Tan(num4 * num26)) + (1.0 / Math.Cos(num4 * num26) * num29);
                num9 = (num28 * Math.Tan(num5 * num26)) + (1.0 / Math.Cos(num5 * num26) * num29);
                num11 = (num28 * Math.Tan(num6 * num26)) + (1.0 / Math.Cos(num6 * num26) * num29);
                num8 = (num3 * Math.Sin(num20 * num44 / num3) * Math.Tan(num14 * num26)) + (1.0 / Math.Cos(num14 * num26) * Math.Sqrt((num3 * num3) - (num3 * Math.Cos(num20 * num44 / num3) * (num3 * Math.Cos(num20 * num44 / num3)))));
                num10 = (num3 * Math.Sin(num20 * num44 / num3) * Math.Tan(num16 * num26)) + (1.0 / Math.Cos(num16 * num26) * Math.Sqrt((num3 * num3) - (num3 * Math.Cos(num20 * num44 / num3) * (num3 * Math.Cos(num20 * num44 / num3)))));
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
                if (num20 == num41 / 4 * 3)
                {
                    Circumference = num21;
                }
                if (num20 != 0.0)
                {
                    ix = drwList2.Add(new Line(startY, startX, 0.0 - num7 + num31, num20, 2));
                    _ = objIdentifier2.Add(new DrawingObject(2, ix));
                    ix = drwList3.Add(new Line(num24, startX, 0.0 - num9 + num32, num20, 3));
                    _ = objIdentifier3.Add(new DrawingObject(2, ix));
                    ix = drwList4.Add(new Line(num25, startX, 0.0 - num11 + num33, num20, 4));
                    _ = objIdentifier4.Add(new DrawingObject(2, ix));
                }
                startX = num20;
                startY = 0.0 - num7 + num31;
                num24 = 0.0 - num9 + num32;
                num25 = 0.0 - num11 + num33;
            }
            for (num20 = num40 / 2.0; num20 <= num40; num20 += num19)
            {
                num42 = num2 * Math.Cos(num20 / num2);
                num28 = num2 * Math.Sin(num20 / num2);
                num29 = Math.Sqrt((num * num) - (num42 * num42));
                num7 = (num28 * Math.Tan(num13 * num26)) + (1.0 / Math.Cos(num13 * num26) * num29);
                num9 = (num28 * Math.Tan(num5 * num26)) + (1.0 / Math.Cos(num5 * num26) * num29);
                num11 = (num28 * Math.Tan(num6 * num26)) + (1.0 / Math.Cos(num6 * num26) * num29);
                num8 = (num3 * Math.Sin(((num20 * num44) - (num46 / 2.0)) / num3) * Math.Tan(num14 * num26)) + (1.0 / Math.Cos(num14 * num26) * Math.Sqrt((num3 * num3) - (num3 * Math.Cos(((num20 * num44) - (num46 / 2.0)) / num3) * (num3 * Math.Cos(((num20 * num44) - (num46 / 2.0)) / num3)))));
                num10 = (num3 * Math.Sin(((num20 * num44) - (num46 / 2.0)) / num3) * Math.Tan(num16 * num26)) + (1.0 / Math.Cos(num16 * num26) * Math.Sqrt((num3 * num3) - (num3 * Math.Cos(((num20 * num44) - (num46 / 2.0)) / num3) * (num3 * Math.Cos(((num20 * num44) - (num46 / 2.0)) / num3)))));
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
                if (num20 == num41 / 4 * 3)
                {
                    Circumference = num21;
                }
                if (num20 != 0.0)
                {
                    ix = drwList2.Add(new Line(startY, startX, 0.0 - num7 + num31, num20, 2));
                    _ = objIdentifier2.Add(new DrawingObject(2, ix));
                    ix = drwList3.Add(new Line(num24, startX, 0.0 - num9 + num32, num20, 3));
                    _ = objIdentifier3.Add(new DrawingObject(2, ix));
                    ix = drwList4.Add(new Line(num25, startX, 0.0 - num11 + num33, num20, 4));
                    _ = objIdentifier4.Add(new DrawingObject(2, ix));
                }
                startX = num20;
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

        public static void CalculateAxialConnection(double ADiamater, double ALength, double k1, double B1Diameter, double B1Thick, double B1Length, double B1Aci, double B2Diameter, double B2Thick, double B2Length, double B2Aci, double B3Diameter, double B3Thick, double B3Length, double B3Aci, ArrayList drwList, ArrayList objIdentifier, ArrayList drwList2, ArrayList objIdentifier2, ArrayList drwList3, ArrayList objIdentifier3, ArrayList drwList4, ArrayList objIdentifier4)
        {
            double num = ADiamater / 2.0;
            double num2 = (B1Diameter / 2.0) - B1Thick;
            double num3 = B1Diameter / 2.0;
            double num4 = (B2Diameter / 2.0) - B2Thick;
            double num5 = B2Diameter / 2.0;
            double num6 = (B3Diameter / 2.0) - B3Thick;
            double num7 = B3Diameter / 2.0;
            double num8 = ALength - k1;
            double num9 = 90.0 - B1Aci;
            double num10 = 90.0 - B2Aci;
            double num11 = 90.0 - B3Aci;
            double num12 = 0.0;
            double num13;
            double num15;
            double num19 = 90.0 - (B2Aci - B1Aci);
            double num21 = 90.0 - (B3Aci - B2Aci);
            double num25;
            double num27;
            double num30;
            double num31;
            double startX = 0.0;
            double startY = 0.0;
            double num36 = 0.0174532925;
            double num37;
            double num38;
            double num39;
            double num40;
            double num41 = num * Math.Atan(num3 / num / Math.Sqrt(1.0 - (num3 / num * (num3 / num))));
            num37 = num * Math.Sin(0.0 / num);
            num39 = Math.Sqrt(Math.Abs((num3 * num3) - (num37 * num37)));
            num25 = (num * Math.Cos(0.0 / num) * Math.Tan(num9 * num36)) - (1.0 / Math.Cos(num9 * num36) * num39);
            num40 = num41 / 360.0;
            int ix;
            for (num30 = -1.0 * num41; num30 <= num41; num30 += num40)
            {
                num37 = num * Math.Sin(num30 / num);
                num39 = Math.Sqrt(Math.Abs((num3 * num3) - (num37 * num37)));
                num31 = (num * Math.Cos(num30 / num) * Math.Tan(num9 * num36)) + (1.0 / Math.Cos(num9 * num36) * num39);
                if (num30 != -1.0 * num41)
                {
                    ix = drwList.Add(new Line(startX, startY, num31 - k1, num30 + (Math.PI * 2.0 * num / 2.0), 2));
                    _ = objIdentifier.Add(new DrawingObject(2, ix));
                }
                startX = num31 - k1;
                startY = num30 + (Math.PI * 2.0 * num / 2.0);
            }
            for (num30 = 1.0 * num41; num30 >= -1.0 * num41; num30 -= num40)
            {
                num37 = num * Math.Sin(num30 / num);
                num39 = Math.Sqrt(Math.Abs((num3 * num3) - (num37 * num37)));
                num31 = (num * Math.Cos(num30 / num) * Math.Tan(num9 * num36)) - (1.0 / Math.Cos(num9 * num36) * num39);
                ix = drwList.Add(new Line(startX, startY, num31 - k1, num30 + (Math.PI * 2.0 * num / 2.0), 2));
                _ = objIdentifier.Add(new DrawingObject(2, ix));
                startX = num31 - k1;
                startY = num30 + (Math.PI * 2.0 * num / 2.0);
            }
            num30 = -1.0 * num41;
            num37 = num * Math.Sin(num30 / num);
            num39 = Math.Sqrt(Math.Abs((num3 * num3) - (num37 * num37)));
            num31 = (num * Math.Cos(num30 / num) * Math.Tan(num9 * num36)) - (1.0 / Math.Cos(num9 * num36) * num39);
            ix = drwList.Add(new Line(startX, startY, num31 - k1, num30 + (Math.PI * 2.0 * num / 2.0), 2));
            _ = objIdentifier.Add(new DrawingObject(2, ix));
            num41 = num * Math.Atan(num5 / num / Math.Sqrt(1.0 - (num5 / num * (num5 / num))));
            num37 = num * Math.Sin(0.0 / num);
            num39 = Math.Sqrt(Math.Abs((num5 * num5) - (num37 * num37)));
            num27 = (num * Math.Cos(0.0 / num) * Math.Tan(num10 * num36)) - (1.0 / Math.Cos(num10 * num36) * num39);
            num40 = num41 / 360.0;
            for (num30 = -1.0 * num41; num30 <= num41; num30 += num40)
            {
                num37 = num * Math.Sin(num30 / num);
                num39 = Math.Sqrt(Math.Abs((num5 * num5) - (num37 * num37)));
                num31 = (num * Math.Cos(num30 / num) * Math.Tan(num10 * num36)) + (1.0 / Math.Cos(num10 * num36) * num39);
                if (num30 != -1.0 * num41)
                {
                    ix = drwList.Add(new Line(startX, startY, num31 - k1, num30 + (Math.PI * 2.0 * num / 2.0), 3));
                    _ = objIdentifier.Add(new DrawingObject(2, ix));
                }
                startX = num31 - k1;
                startY = num30 + (Math.PI * 2.0 * num / 2.0);
            }
            for (num30 = 1.0 * num41; num30 >= -1.0 * num41; num30 -= num40)
            {
                num37 = num * Math.Sin(num30 / num);
                num39 = Math.Sqrt(Math.Abs((num5 * num5) - (num37 * num37)));
                num31 = (num * Math.Cos(num30 / num) * Math.Tan(num10 * num36)) - (1.0 / Math.Cos(num10 * num36) * num39);
                if (num30 == 0.0)
                {
                    num27 = num31;
                }
                ix = drwList.Add(new Line(startX, startY, num31 - k1, num30 + (Math.PI * 2.0 * num / 2.0), 3));
                _ = objIdentifier.Add(new DrawingObject(2, ix));
                startX = num31 - k1;
                startY = num30 + (Math.PI * 2.0 * num / 2.0);
            }
            num30 = -1.0 * num41;
            num37 = num * Math.Sin(num30 / num);
            num39 = Math.Sqrt(Math.Abs((num5 * num5) - (num37 * num37)));
            num31 = (num * Math.Cos(num30 / num) * Math.Tan(num10 * num36)) - (1.0 / Math.Cos(num10 * num36) * num39);
            ix = drwList.Add(new Line(startX, startY, num31 - k1, num30 + (Math.PI * 2.0 * num / 2.0), 3));
            _ = objIdentifier.Add(new DrawingObject(2, ix));
            num41 = num * Math.Atan(num7 / num / Math.Sqrt(1.0 - (num7 / num * (num7 / num))));
            num37 = num * Math.Sin(0.0 / num);
            _ = Math.Sqrt(Math.Abs((num7 * num7) - (num37 * num37)));
            num40 = num41 / 360.0;
            for (num30 = -1.0 * num41; num30 <= num41; num30 += num40)
            {
                num37 = num * Math.Sin(num30 / num);
                num39 = Math.Sqrt(Math.Abs((num7 * num7) - (num37 * num37)));
                num31 = (num * Math.Cos(num30 / num) * Math.Tan(num11 * num36)) + (1.0 / Math.Cos(num11 * num36) * num39);
                if (num30 != -1.0 * num41)
                {
                    ix = drwList.Add(new Line(startX, startY, num31 - k1, num30 + (Math.PI * 2.0 * num / 2.0), 4));
                    _ = objIdentifier.Add(new DrawingObject(2, ix));
                }
                startX = num31 - k1;
                startY = num30 + (Math.PI * 2.0 * num / 2.0);
            }
            for (num30 = 1.0 * num41; num30 >= -1.0 * num41; num30 -= num40)
            {
                num37 = num * Math.Sin(num30 / num);
                num39 = Math.Sqrt(Math.Abs((num7 * num7) - (num37 * num37)));
                num31 = (num * Math.Cos(num30 / num) * Math.Tan(num11 * num36)) - (1.0 / Math.Cos(num11 * num36) * num39);
                if (num30 == 0.0)
                {
                }
                ix = drwList.Add(new Line(startX, startY, num31 - k1, num30 + (Math.PI * 2.0 * num / 2.0), 4));
                _ = objIdentifier.Add(new DrawingObject(2, ix));
                startX = num31 - k1;
                startY = num30 + (Math.PI * 2.0 * num / 2.0);
            }
            num30 = -1.0 * num41;
            num37 = num * Math.Sin(num30 / num);
            num39 = Math.Sqrt(Math.Abs((num7 * num7) - (num37 * num37)));
            num31 = (num * Math.Cos(num30 / num) * Math.Tan(num11 * num36)) - (1.0 / Math.Cos(num11 * num36) * num39);
            ix = drwList.Add(new Line(startX, startY, num31 - k1, num30 + (Math.PI * 2.0 * num / 2.0), 4));
            _ = objIdentifier.Add(new DrawingObject(2, ix));
            ix = drwList.Add(new Line(0.0, 0.0, 0.0, Math.PI * 2.0 * num, 1));
            _ = objIdentifier.Add(new DrawingObject(2, ix));
            ix = drwList.Add(new Line(0.0, Math.PI * 2.0 * num, 0.0 - k1 - num8, Math.PI * 2.0 * num, 1));
            _ = objIdentifier.Add(new DrawingObject(2, ix));
            ix = drwList.Add(new Line(0.0 - k1 - num8, Math.PI * 2.0 * num, 0.0 - k1 - num8, 0.0, 0));
            _ = objIdentifier.Add(new DrawingObject(2, ix));
            ix = drwList.Add(new Line(0.0 - k1 - num8, 0.0, 0.0, 0.0, 1));
            _ = objIdentifier.Add(new DrawingObject(2, ix));
            startY = 0.0;
            startX = 0.0;
            double num42 = 0.0;
            double num45 = 0.0;
            double num48;
            double num51;
            _ = Math.PI * 2.0 * num2;
            _ = Math.PI * 2.0 * num2;
            _ = Math.PI * 2.0 * num4;
            _ = Math.PI * 2.0 * num6;
            double num70;
            double num71 = ADiamater / 2.0;
            double num72 = B1Diameter / 2.0;
            double num53 = 2.0 * num72 * Math.PI;
            double num73 = num9;
            double num74 = B2Diameter;
            double num75 = B1Diameter;
            if (B1Diameter > B2Diameter)
            {
                num75 = B2Diameter;
                num74 = B1Diameter;
            }
            num75 /= 2.0;
            num74 /= 2.0;
            double num76 = num19;
            _ = 2.0 * num75 * Math.PI;
            double num78 = B1Diameter;
            double num79 = B3Diameter;
            if (B3Diameter > B1Diameter)
            {
                num79 = B1Diameter;
                num78 = B3Diameter;
            }
            num79 /= 2.0;
            num78 /= 2.0;
            double num80 = 90.0 - (B3Aci - B1Aci);
            _ = 2.0 * num79 * Math.PI;
            num40 = num53 / 720.0;
            num41 = num74 * Math.Atan(num75 / num74 / Math.Sqrt(Math.Abs(1.0 - (num75 / num74 * (num75 / num74)))));
            double num83;
            double num84 = num78 * Math.Atan(num79 / num78 / Math.Sqrt(Math.Abs(1.0 - (num79 / num78 * (num79 / num78)))));
            double num85 = num53 / 4.0 * 3.0;
            num70 = 0.0 - num41;
            double num87 = 0.0 - num84;
            for (num30 = 0.0; num30 <= num53; num30 += num40)
            {
                num51 = num72 * Math.Cos(num30 / num72);
                num38 = num72 * Math.Sin(num30 / num72);
                num39 = Math.Sqrt((num71 * num71) - (num51 * num51));
                num12 = (num38 * Math.Tan(num73 * num36)) + (1.0 / Math.Cos(num73 * num36) * num39);
                if (B1Diameter > B2Diameter)
                {
                    if (num27 <= num25 && num30 >= num85 - num41 && num30 <= num85 + num41)
                    {
                        num37 = num74 * Math.Sin(num70 / num74);
                        num39 = Math.Sqrt(Math.Abs((num75 * num75) - (num37 * num37)));
                        num13 = (num74 * Math.Cos(num70 / num74) * Math.Tan(num76 * num36)) + (1.0 / Math.Cos(num76 * num36) * num39);
                        if (num12 <= num13)
                        {
                            num12 = num13;
                        }
                        num70 += num40;
                    }
                }
                else
                {
                    num51 = num75 * Math.Cos(num30 / num75);
                    num38 = num75 * Math.Sin(num30 / num75);
                    num39 = Math.Sqrt((num74 * num74) - (num51 * num51));
                    num13 = (num38 * Math.Tan((0.0 - num76) * num36)) + (1.0 / Math.Cos((0.0 - num76) * num36) * num39);
                    if (num12 <= num13)
                    {
                        num12 = num13;
                    }
                }
                if (B1Diameter > B3Diameter)
                {
                    if (num30 >= num85 - num84 && num30 <= num85 + num84)
                    {
                        num37 = num78 * Math.Sin(num87 / num78);
                        num39 = Math.Sqrt(Math.Abs((num79 * num79) - (num37 * num37)));
                        num13 = (num78 * Math.Cos(num87 / num78) * Math.Tan(num80 * num36)) + (1.0 / Math.Cos(num80 * num36) * num39);
                        if (num12 <= num13)
                        {
                            num12 = num13;
                        }
                        num87 += num40;
                    }
                }
                else
                {
                    num51 = num79 * Math.Cos(num30 / num79);
                    num38 = num79 * Math.Sin(num30 / num79);
                    num39 = Math.Sqrt((num78 * num78) - (num51 * num51));
                    num15 = (num38 * Math.Tan((0.0 - num80) * num36)) + (1.0 / Math.Cos((0.0 - num80) * num36) * num39);
                    if (num12 <= num15)
                    {
                        num12 = num15;
                    }
                }
                if (num30 == 0.0)
                {
                    num45 = num42 = num12;
                }
                else if (num12 < num42)
                {
                    num42 = num12;
                }
            }
            num48 = num12;
            num70 = 0.0 - num41;
            num87 = 0.0 - num84;
            for (num30 = 0.0; num30 <= num53; num30 += num40)
            {
                num51 = num72 * Math.Cos(num30 / num72);
                num38 = num72 * Math.Sin(num30 / num72);
                num39 = Math.Sqrt((num71 * num71) - (num51 * num51));
                num12 = (num38 * Math.Tan(num73 * num36)) + (1.0 / Math.Cos(num73 * num36) * num39);
                if (B1Diameter > B2Diameter)
                {
                    if (num27 <= num25 && num30 >= num85 - num41 && num30 <= num85 + num41)
                    {
                        num37 = num74 * Math.Sin(num70 / num74);
                        num39 = Math.Sqrt(Math.Abs((num75 * num75) - (num37 * num37)));
                        num13 = (num74 * Math.Cos(num70 / num74) * Math.Tan(num76 * num36)) + (1.0 / Math.Cos(num76 * num36) * num39);
                        if (num12 <= num13)
                        {
                            num12 = num13;
                        }
                        num70 += num40;
                    }
                }
                else
                {
                    num51 = num75 * Math.Cos(num30 / num75);
                    num38 = num75 * Math.Sin(num30 / num75);
                    num39 = Math.Sqrt((num74 * num74) - (num51 * num51));
                    num13 = (num38 * Math.Tan((0.0 - num76) * num36)) + (1.0 / Math.Cos((0.0 - num76) * num36) * num39);
                    if (num12 <= num13)
                    {
                        num12 = num13;
                    }
                }
                if (B1Diameter > B3Diameter)
                {
                    if (num30 >= num85 - num84 && num30 <= num85 + num84)
                    {
                        num37 = num78 * Math.Sin(num87 / num78);
                        num39 = Math.Sqrt(Math.Abs((num79 * num79) - (num37 * num37)));
                        num13 = (num78 * Math.Cos(num87 / num78) * Math.Tan(num80 * num36)) + (1.0 / Math.Cos(num80 * num36) * num39);
                        if (num12 <= num13)
                        {
                            num12 = num13;
                        }
                        num87 += num40;
                    }
                }
                else
                {
                    num51 = num79 * Math.Cos(num30 / num79);
                    num38 = num79 * Math.Sin(num30 / num79);
                    num39 = Math.Sqrt((num78 * num78) - (num51 * num51));
                    num15 = (num38 * Math.Tan((0.0 - num80) * num36)) + (1.0 / Math.Cos((0.0 - num80) * num36) * num39);
                    if (num12 <= num15)
                    {
                        num12 = num15;
                    }
                }
                if (num30 != 0.0)
                {
                    ix = drwList2.Add(new Line(startY, startX, 0.0 - num12 + num42, num30, 2));
                    _ = objIdentifier2.Add(new DrawingObject(2, ix));
                }
                startX = num30;
                startY = 0.0 - num12 + num42;
            }
            ix = drwList2.Add(new Line(0.0 - num48 + num42, num53, 0.0 - B1Length + num42, num53, 1));
            _ = objIdentifier2.Add(new DrawingObject(2, ix));
            ix = drwList2.Add(new Line(0.0 - B1Length + num42, num53, 0.0 - B1Length + num42, 0.0, 2));
            _ = objIdentifier2.Add(new DrawingObject(2, ix));
            ix = drwList2.Add(new Line(0.0 - B1Length + num42, 0.0, 0.0 - num45 + num42, 0.0, 1));
            _ = objIdentifier2.Add(new DrawingObject(2, ix));
            num71 = ADiamater / 2.0;
            num72 = B2Diameter / 2.0;
            num53 = 2.0 * num72 * Math.PI;
            num73 = num10;
            num74 = B2Diameter;
            num75 = B1Diameter;
            if (B1Diameter > B2Diameter)
            {
                num75 = B2Diameter;
                num74 = B1Diameter;
            }
            num75 /= 2.0;
            num74 /= 2.0;
            num76 = num19;
            _ = 2.0 * num75 * Math.PI;
            num78 = B2Diameter;
            num79 = B3Diameter;
            if (B3Diameter > B2Diameter)
            {
                num79 = B2Diameter;
                num78 = B3Diameter;
            }
            num79 /= 2.0;
            num78 /= 2.0;
            num80 = num21;
            _ = 2.0 * num79 * Math.PI;
            num40 = num53 / 720.0;
            num41 = num74 * Math.Atan(num75 / num74 / Math.Sqrt(Math.Abs(1.0 - (num75 / num74 * (num75 / num74)))));
            num84 = num78 * Math.Atan(num79 / num78 / Math.Sqrt(Math.Abs(1.0 - (num79 / num78 * (num79 / num78)))));
            num83 = num53 / 4.0;
            num85 = num53 / 4.0 * 3.0;
            num70 = 0.0 - num41;
            num87 = 0.0 - num84;
            for (num30 = 0.0; num30 <= num53; num30 += num40)
            {
                num51 = num72 * Math.Cos(num30 / num72);
                num38 = num72 * Math.Sin(num30 / num72);
                num39 = Math.Sqrt((num71 * num71) - (num51 * num51));
                num12 = (num38 * Math.Tan(num73 * num36)) + (1.0 / Math.Cos(num73 * num36) * num39);
                if (B2Diameter > B1Diameter)
                {
                    if (num30 >= num83 - num41 && num30 <= num83 + num41)
                    {
                        num37 = num74 * Math.Sin(num70 / num74);
                        num39 = Math.Sqrt(Math.Abs((num75 * num75) - (num37 * num37)));
                        num13 = (num74 * Math.Cos(num70 / num74) * Math.Tan(num76 * num36)) + (1.0 / Math.Cos(num76 * num36) * num39);
                        if (num12 <= num13)
                        {
                            num12 = num13;
                        }
                        num70 += num40;
                    }
                }
                else
                {
                    num51 = num75 * Math.Cos(num30 / num75);
                    num38 = num75 * Math.Sin(num30 / num75);
                    num39 = Math.Sqrt((num74 * num74) - (num51 * num51));
                    num13 = (num38 * Math.Tan(num76 * num36)) + (1.0 / Math.Cos(num76 * num36) * num39);
                    if (num12 <= num13)
                    {
                        num12 = num13;
                    }
                }
                if (B2Diameter > B3Diameter)
                {
                    if (num30 >= num85 - num84 && num30 <= num85 + num84)
                    {
                        num37 = num78 * Math.Sin(num87 / num78);
                        num39 = Math.Sqrt(Math.Abs((num79 * num79) - (num37 * num37)));
                        num13 = (num78 * Math.Cos(num87 / num78) * Math.Tan(num80 * num36)) + (1.0 / Math.Cos(num80 * num36) * num39);
                        if (num12 <= num13)
                        {
                            num12 = num13;
                        }
                        num87 += num40;
                    }
                }
                else
                {
                    num51 = num79 * Math.Cos(num30 / num79);
                    num38 = num79 * Math.Sin(num30 / num79);
                    num39 = Math.Sqrt((num78 * num78) - (num51 * num51));
                    num15 = (num38 * Math.Tan((0.0 - num80) * num36)) + (1.0 / Math.Cos((0.0 - num80) * num36) * num39);
                    if (num12 <= num15)
                    {
                        num12 = num15;
                    }
                }
                if (num30 == 0.0)
                {
                    num45 = num42 = num12;
                }
                else if (num12 < num42)
                {
                    num42 = num12;
                }
            }
            num48 = num12;
            num70 = 0.0 - num41;
            num87 = 0.0 - num84;
            for (num30 = 0.0; num30 <= num53; num30 += num40)
            {
                num51 = num72 * Math.Cos(num30 / num72);
                num38 = num72 * Math.Sin(num30 / num72);
                num39 = Math.Sqrt((num71 * num71) - (num51 * num51));
                num12 = (num38 * Math.Tan(num73 * num36)) + (1.0 / Math.Cos(num73 * num36) * num39);
                if (B2Diameter > B1Diameter)
                {
                    if (num30 >= num83 - num41 && num30 <= num83 + num41)
                    {
                        num37 = num74 * Math.Sin(num70 / num74);
                        num39 = Math.Sqrt(Math.Abs((num75 * num75) - (num37 * num37)));
                        num13 = (num74 * Math.Cos(num70 / num74) * Math.Tan(num76 * num36)) + (1.0 / Math.Cos(num76 * num36) * num39);
                        if (num12 <= num13)
                        {
                            num12 = num13;
                        }
                        num70 += num40;
                    }
                }
                else
                {
                    num51 = num75 * Math.Cos(num30 / num75);
                    num38 = num75 * Math.Sin(num30 / num75);
                    num39 = Math.Sqrt((num74 * num74) - (num51 * num51));
                    num13 = (num38 * Math.Tan(num76 * num36)) + (1.0 / Math.Cos(num76 * num36) * num39);
                    if (num12 <= num13)
                    {
                        num12 = num13;
                    }
                }
                if (B2Diameter > B3Diameter)
                {
                    if (num30 >= num85 - num84 && num30 <= num85 + num84)
                    {
                        num37 = num78 * Math.Sin(num87 / num78);
                        num39 = Math.Sqrt(Math.Abs((num79 * num79) - (num37 * num37)));
                        num13 = (num78 * Math.Cos(num87 / num78) * Math.Tan(num80 * num36)) + (1.0 / Math.Cos(num80 * num36) * num39);
                        if (num12 <= num13)
                        {
                            num12 = num13;
                        }
                        num87 += num40;
                    }
                }
                else
                {
                    num51 = num79 * Math.Cos(num30 / num79);
                    num38 = num79 * Math.Sin(num30 / num79);
                    num39 = Math.Sqrt((num78 * num78) - (num51 * num51));
                    num15 = (num38 * Math.Tan((0.0 - num80) * num36)) + (1.0 / Math.Cos((0.0 - num80) * num36) * num39);
                    if (num12 <= num15)
                    {
                        num12 = num15;
                    }
                }
                if (num30 != 0.0)
                {
                    ix = drwList3.Add(new Line(startY, startX, 0.0 - num12 + num42, num30, 3));
                    _ = objIdentifier3.Add(new DrawingObject(2, ix));
                }
                startX = num30;
                startY = 0.0 - num12 + num42;
            }
            ix = drwList3.Add(new Line(0.0 - num48 + num42, num53, 0.0 - B2Length + num42, num53, 1));
            _ = objIdentifier3.Add(new DrawingObject(2, ix));
            ix = drwList3.Add(new Line(0.0 - B2Length + num42, num53, 0.0 - B2Length + num42, 0.0, 3));
            _ = objIdentifier3.Add(new DrawingObject(2, ix));
            ix = drwList3.Add(new Line(0.0 - B2Length + num42, 0.0, 0.0 - num45 + num42, 0.0, 1));
            _ = objIdentifier3.Add(new DrawingObject(2, ix));
            num71 = ADiamater / 2.0;
            num72 = B3Diameter / 2.0;
            num53 = 2.0 * num72 * Math.PI;
            num73 = num11;
            num74 = B3Diameter;
            num75 = B2Diameter;
            if (B2Diameter > B3Diameter)
            {
                num75 = B3Diameter;
                num74 = B2Diameter;
            }
            num75 /= 2.0;
            num74 /= 2.0;
            num76 = num21;
            _ = 2.0 * num75 * Math.PI;
            num78 = B3Diameter;
            num79 = B1Diameter;
            if (B1Diameter > B3Diameter)
            {
                num79 = B3Diameter;
                num78 = B1Diameter;
            }
            num79 /= 2.0;
            num78 /= 2.0;
            num80 = 90.0 - (B3Aci - B1Aci);
            _ = 2.0 * num79 * Math.PI;
            num40 = num53 / 720.0;
            num41 = num74 * Math.Atan(num75 / num74 / Math.Sqrt(Math.Abs(1.0 - (num75 / num74 * (num75 / num74)))));
            num84 = num78 * Math.Atan(num79 / num78 / Math.Sqrt(Math.Abs(1.0 - (num79 / num78 * (num79 / num78)))));
            num83 = num53 / 4.0;
            num85 = num53 / 4.0 * 3.0;
            num70 = 0.0 - num41;
            num87 = 0.0 - num84;
            for (num30 = 0.0; num30 <= num53; num30 += num40)
            {
                num51 = num72 * Math.Cos(num30 / num72);
                num38 = num72 * Math.Sin(num30 / num72);
                num39 = Math.Sqrt((num71 * num71) - (num51 * num51));
                num12 = (num38 * Math.Tan(num73 * num36)) + (1.0 / Math.Cos(num73 * num36) * num39);
                if (B3Diameter > B2Diameter)
                {
                    if (num30 >= num83 - num41 && num30 <= num83 + num41)
                    {
                        num37 = num74 * Math.Sin(num70 / num74);
                        num39 = Math.Sqrt(Math.Abs((num75 * num75) - (num37 * num37)));
                        num13 = (num74 * Math.Cos(num70 / num74) * Math.Tan(num76 * num36)) + (1.0 / Math.Cos(num76 * num36) * num39);
                        if (num12 <= num13)
                        {
                            num12 = num13;
                        }
                        num70 += num40;
                    }
                }
                else
                {
                    num51 = num75 * Math.Cos(num30 / num75);
                    num38 = num75 * Math.Sin(num30 / num75);
                    num39 = Math.Sqrt((num74 * num74) - (num51 * num51));
                    num13 = (num38 * Math.Tan(num76 * num36)) + (1.0 / Math.Cos(num76 * num36) * num39);
                    if (num12 <= num13)
                    {
                        num12 = num13;
                    }
                }
                if (B3Diameter > B1Diameter)
                {
                    if (num30 >= num85 - num84 && num30 <= num85 + num84)
                    {
                        num37 = num78 * Math.Sin(num87 / num78);
                        num39 = Math.Sqrt(Math.Abs((num79 * num79) - (num37 * num37)));
                        num13 = (num78 * Math.Cos(num87 / num78) * Math.Tan(num80 * num36)) + (1.0 / Math.Cos(num80 * num36) * num39);
                        if (num12 <= num13)
                        {
                            num12 = num13;
                        }
                        num87 += num40;
                    }
                }
                else
                {
                    num51 = num79 * Math.Cos(num30 / num79);
                    num38 = num79 * Math.Sin(num30 / num79);
                    num39 = Math.Sqrt((num78 * num78) - (num51 * num51));
                    num15 = (num38 * Math.Tan(num80 * num36)) + (1.0 / Math.Cos(num80 * num36) * num39);
                    if (num12 <= num15)
                    {
                        num12 = num15;
                    }
                }
                if (num30 == 0.0)
                {
                    num45 = num42 = num12;
                }
                else if (num12 < num42)
                {
                    num42 = num12;
                }
            }
            num48 = num12;
            num70 = 0.0 - num41;
            num87 = 0.0 - num84;
            for (num30 = 0.0; num30 <= num53; num30 += num40)
            {
                num51 = num72 * Math.Cos(num30 / num72);
                num38 = num72 * Math.Sin(num30 / num72);
                num39 = Math.Sqrt((num71 * num71) - (num51 * num51));
                num12 = (num38 * Math.Tan(num73 * num36)) + (1.0 / Math.Cos(num73 * num36) * num39);
                if (B3Diameter > B2Diameter)
                {
                    if (num30 >= num83 - num41 && num30 <= num83 + num41)
                    {
                        num37 = num74 * Math.Sin(num70 / num74);
                        num39 = Math.Sqrt(Math.Abs((num75 * num75) - (num37 * num37)));
                        num13 = (num74 * Math.Cos(num70 / num74) * Math.Tan(num76 * num36)) + (1.0 / Math.Cos(num76 * num36) * num39);
                        if (num12 <= num13)
                        {
                            num12 = num13;
                        }
                        num70 += num40;
                    }
                }
                else
                {
                    num51 = num75 * Math.Cos(num30 / num75);
                    num38 = num75 * Math.Sin(num30 / num75);
                    num39 = Math.Sqrt((num74 * num74) - (num51 * num51));
                    num13 = (num38 * Math.Tan(num76 * num36)) + (1.0 / Math.Cos(num76 * num36) * num39);
                    if (num12 <= num13)
                    {
                        num12 = num13;
                    }
                }
                if (B3Diameter > B1Diameter)
                {
                    if (num30 >= num85 - num84 && num30 <= num85 + num84)
                    {
                        num37 = num78 * Math.Sin(num87 / num78);
                        num39 = Math.Sqrt(Math.Abs((num79 * num79) - (num37 * num37)));
                        num13 = (num78 * Math.Cos(num87 / num78) * Math.Tan(num80 * num36)) + (1.0 / Math.Cos(num80 * num36) * num39);
                        if (num12 <= num13)
                        {
                            num12 = num13;
                        }
                        num87 += num40;
                    }
                }
                else
                {
                    num51 = num79 * Math.Cos(num30 / num79);
                    num38 = num79 * Math.Sin(num30 / num79);
                    num39 = Math.Sqrt((num78 * num78) - (num51 * num51));
                    num15 = (num38 * Math.Tan(num80 * num36)) + (1.0 / Math.Cos(num80 * num36) * num39);
                    if (num12 <= num15)
                    {
                        num12 = num15;
                    }
                }
                if (num30 != 0.0)
                {
                    ix = drwList4.Add(new Line(startY, startX, 0.0 - num12 + num42, num30, 4));
                    _ = objIdentifier4.Add(new DrawingObject(2, ix));
                }
                startX = num30;
                startY = 0.0 - num12 + num42;
            }
            ix = drwList4.Add(new Line(0.0 - num48 + num42, num53, 0.0 - B3Length + num42, num53, 1));
            _ = objIdentifier4.Add(new DrawingObject(2, ix));
            ix = drwList4.Add(new Line(0.0 - B3Length + num42, num53, 0.0 - B3Length + num42, 0.0, 4));
            _ = objIdentifier4.Add(new DrawingObject(2, ix));
            ix = drwList4.Add(new Line(0.0 - B3Length + num42, 0.0, 0.0 - num45 + num42, 0.0, 1));
            _ = objIdentifier4.Add(new DrawingObject(2, ix));
        }

        public void CalculateExpertPipeConnection(double diameterA, double hlength, ArrayList PipesArray, ArrayList[] drwList, ArrayList[] objIdentifier)
        {
            double num = diameterA / 2.0;
            double num2;
            double num3;
            double num4;
            double num5;
            double num6;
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
                ExpertPipes? expertPipes = (ExpertPipes)PipesArray[i];
                ExpertPipes? expertPipes2 = (ExpertPipes)PipesArray[i + 1];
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
                for (num5 = -1.0 * num20; num5 <= num20; num5++)
                {
                    num16 = num * Math.Sin(num5 / num);
                    num18 = Math.Sqrt(Math.Abs((num2 * num2) - (num16 * num16)));
                    num6 = (num * Math.Cos(num5 / num) * Math.Tan(num3 * num13)) + (1.0 / Math.Cos(num3 * num13) * num18);
                    if (num5 + num15 + num14 > Math.PI * 2.0 * num && num11 == 0)
                    {
                        num9 = num5 + num15 + num14 - (Math.PI * 2.0 * num);
                        num12 = 1;
                        num11 = 1;
                    }
                    else if (num5 + num15 + num14 > Math.PI * 2.0 * num && num11 == 1)
                    {
                        num9 = num5 + num15 + num14 - (Math.PI * 2.0 * num);
                        num12 = 0;
                    }
                    else if (num5 + num15 + num14 < Math.PI * 2.0 * num && num11 == 1)
                    {
                        num9 = num5 + num15 + num14;
                        num12 = 1;
                        num11 = 0;
                    }
                    else if (num5 + num15 + num14 < Math.PI * 2.0 * num && num11 == 0)
                    {
                        num9 = num5 + num15 + num14;
                        num12 = 0;
                    }
                    if (num5 != -1.0 * num20 && num12 == 0)
                    {
                        num10 = drwList[0].Add(new Line(startX, startY, num6 - expertPipes.offsetlengthK, num9, 1));
                        _ = objIdentifier[0].Add(new DrawingObject(2, num10));
                    }
                    startX = num6 - expertPipes.offsetlengthK;
                    startY = num9;
                }
                num11 = 0;
                for (num5 = 1.0 * num20; num5 >= -1.0 * num20; num5--)
                {
                    num16 = num * Math.Sin(num5 / num);
                    num18 = Math.Sqrt(Math.Abs((num2 * num2) - (num16 * num16)));
                    num6 = (num * Math.Cos(num5 / num) * Math.Tan(num3 * num13)) - (1.0 / Math.Cos(num3 * num13) * num18);
                    if (num5 + num15 + num14 > Math.PI * 2.0 * num && num11 == 0)
                    {
                        num9 = num5 + num15 + num14 - (Math.PI * 2.0 * num);
                        num12 = 1;
                        num11 = 1;
                    }
                    if (num5 + num15 + num14 > Math.PI * 2.0 * num && num11 == 1)
                    {
                        num9 = num5 + num15 + num14 - (Math.PI * 2.0 * num);
                        num12 = 0;
                    }
                    else if (num5 + num15 + num14 < Math.PI * 2.0 * num && num11 == 1)
                    {
                        num9 = num5 + num15 + num14;
                        num12 = 1;
                        num11 = 0;
                    }
                    else if (num5 + num15 + num14 < Math.PI * 2.0 * num && num11 == 0)
                    {
                        num9 = num5 + num15 + num14;
                        num12 = 0;
                    }
                    if (num12 == 0)
                    {
                        num10 = drwList[0].Add(new Line(startX, startY, num6 - expertPipes.offsetlengthK, num9, 1));
                        _ = objIdentifier[0].Add(new DrawingObject(2, num10));
                    }
                    startX = num6 - expertPipes.offsetlengthK;
                    startY = num9;
                }
                num5 = -1.0 * num20;
                num16 = num * Math.Sin(num5 / num);
                num18 = Math.Sqrt(Math.Abs((num2 * num2) - (num16 * num16)));
                num6 = (num * Math.Cos(num5 / num) * Math.Tan(num3 * num13)) - (1.0 / Math.Cos(num3 * num13) * num18);
                num9 = (!(num5 + num15 + num14 > Math.PI * 2.0 * num)) ? (num5 + num15 + num14) : (num5 + num15 + num14 - (Math.PI * 2.0 * num));
                num10 = drwList[0].Add(new Line(startX, startY, num6 - expertPipes.offsetlengthK, num9, 1));
                _ = objIdentifier[0].Add(new DrawingObject(2, num10));
                num20 = num * Math.Atan(num21 / num / Math.Sqrt(1.0 - (num21 / num * (num21 / num))));
                for (num5 = -1.0 * num20; num5 <= num20; num5++)
                {
                    num16 = num * Math.Sin(num5 / num);
                    num18 = Math.Sqrt(Math.Abs((num21 * num21) - (num16 * num16)));
                    num6 = (num * Math.Cos(num5 / num) * Math.Tan(num4 * num13)) + (1.0 / Math.Cos(num4 * num13) * num18);
                    if (num5 + num15 + num14 > Math.PI * 2.0 * num && num11 == 0)
                    {
                        num9 = num5 + num15 + num14 - (Math.PI * 2.0 * num);
                        num12 = 1;
                        num11 = 1;
                    }
                    else if (num5 + num15 + num14 > Math.PI * 2.0 * num && num11 == 1)
                    {
                        num9 = num5 + num15 + num14 - (Math.PI * 2.0 * num);
                        num12 = 0;
                    }
                    else if (num5 + num15 + num14 < Math.PI * 2.0 * num && num11 == 1)
                    {
                        num9 = num5 + num15 + num14;
                        num12 = 1;
                        num11 = 0;
                    }
                    else if (num5 + num15 + num14 < Math.PI * 2.0 * num && num11 == 0)
                    {
                        num9 = num5 + num15 + num14;
                        num12 = 0;
                    }
                    if (num5 != -1.0 * num20 && num12 == 0)
                    {
                        num10 = drwList[0].Add(new Line(startX, startY, num6 - expertPipes.offsetlengthK, num9, 2));
                        _ = objIdentifier[0].Add(new DrawingObject(2, num10));
                    }
                    startX = num6 - expertPipes.offsetlengthK;
                    startY = num9;
                }
                num11 = 0;
                for (num5 = 1.0 * num20; num5 >= -1.0 * num20; num5--)
                {
                    num16 = num * Math.Sin(num5 / num);
                    num18 = Math.Sqrt(Math.Abs((num21 * num21) - (num16 * num16)));
                    num6 = (num * Math.Cos(num5 / num) * Math.Tan(num4 * num13)) - (1.0 / Math.Cos(num4 * num13) * num18);
                    if (num5 + num15 + num14 > Math.PI * 2.0 * num && num11 == 0)
                    {
                        num9 = num5 + num15 + num14 - (Math.PI * 2.0 * num);
                        num12 = 1;
                        num11 = 1;
                    }
                    if (num5 + num15 + num14 > Math.PI * 2.0 * num && num11 == 1)
                    {
                        num9 = num5 + num15 + num14 - (Math.PI * 2.0 * num);
                        num12 = 0;
                    }
                    else if (num5 + num15 + num14 < Math.PI * 2.0 * num && num11 == 1)
                    {
                        num9 = num5 + num15 + num14;
                        num12 = 1;
                        num11 = 0;
                    }
                    else if (num5 + num15 + num14 < Math.PI * 2.0 * num && num11 == 0)
                    {
                        num9 = num5 + num15 + num14;
                        num12 = 0;
                    }
                    if (num12 == 0)
                    {
                        num10 = drwList[0].Add(new Line(startX, startY, num6 - expertPipes.offsetlengthK, num9, 2));
                        _ = objIdentifier[0].Add(new DrawingObject(2, num10));
                    }
                    startX = num6 - expertPipes.offsetlengthK;
                    startY = num9;
                }
                num5 = -1.0 * num20;
                num16 = num * Math.Sin(num5 / num);
                num18 = Math.Sqrt(Math.Abs((num21 * num21) - (num16 * num16)));
                num6 = (num * Math.Cos(num5 / num) * Math.Tan(num4 * num13)) - (1.0 / Math.Cos(num4 * num13) * num18);
                num9 = (!(num5 + num15 + num14 > Math.PI * 2.0 * num)) ? (num5 + num15 + num14) : (num5 + num15 + num14 - (Math.PI * 2.0 * num));
                num10 = drwList[0].Add(new Line(startX, startY, num6 - expertPipes.offsetlengthK, num9, 2));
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
                for (num5 = 0.0; num5 <= num22; num5++)
                {
                    num24 = num2 * Math.Cos(num5 / num2);
                    num17 = num2 * Math.Sin(num5 / num2);
                    num18 = Math.Sqrt((num * num) - (num24 * num24));
                    num6 = (num17 * Math.Tan(num3 * num13)) + (1.0 / Math.Cos(num3 * num13) * num18);
                    if (num5 == 0.0)
                    {
                        num25 = num6;
                    }
                    else if (num6 < num25)
                    {
                        num25 = num6;
                    }
                }
                startY = 0.0;
                startX = 0.0;
                for (num5 = 0.0; num5 <= num22; num5++)
                {
                    num24 = num2 * Math.Cos(num5 / num2);
                    num17 = num2 * Math.Sin(num5 / num2);
                    num18 = Math.Sqrt((num * num) - (num24 * num24));
                    num6 = (num17 * Math.Tan(num3 * num13)) + (1.0 / Math.Cos(num3 * num13) * num18);
                    num7 = (num17 * Math.Tan(num4 * num13)) + (1.0 / Math.Cos(num4 * num13) * num18);
                    num8 = num7 - num6;
                    if (num8 <= 0.0)
                    {
                        num6 -= num8;
                    }
                    if (num5 == num23 / 4 * 3)
                    {
                        Circumference = num6;
                    }
                    if (num5 != 0.0)
                    {
                        num10 = drwList[i + 1].Add(new Line(startX, startY, num6, num5));
                        _ = objIdentifier[i + 1].Add(new DrawingObject(2, num10));
                    }
                    startY = num5;
                    startX = num6;
                }
            }
        }

        public static void CalculateRadialConnection(double ADiamater, double ALength, double k1, double B1Diameter, double B1Thick, double B1Length, double B1Aci, double B2Diameter, double B2Thick, double B2Length, double B2Aci, double B3Diameter, double B3Thick, double B3Length, double B3Aci, double StepDaire, ArrayList drwList, ArrayList objIdentifier, ArrayList drwList2, ArrayList objIdentifier2, ArrayList drwList3, ArrayList objIdentifier3, ArrayList drwList4, ArrayList objIdentifier4)
        {
            double num = ADiamater / 2.0;
            double num2 = (B1Diameter / 2.0) - B1Thick;
            double num3 = B1Diameter / 2.0;
            double num4 = (B2Diameter / 2.0) - B2Thick;
            double num5 = B2Diameter / 2.0;
            double num6 = (B3Diameter / 2.0) - B3Thick;
            double num7 = B3Diameter / 2.0;
            double num8 = ALength - k1;
            _ = 90.0 - B1Aci;
            _ = 90.0 - B2Aci;
            _ = 90.0 - B3Aci;
            double num12;
            double num19 = 90.0 - (B2Aci - B1Aci);
            double num20 = 90.0 - (B2Aci - B1Aci);
            double num21 = 90.0 - (B3Aci - B2Aci);
            double num30;
            double num31;
            double startX = 0.0;
            double startY = 0.0;
            double num36 = 0.0174532925;
            double num37;
            double num38;
            double num39;
            double num40;
            double num41;
            int ix;
            if (B1Diameter > 0.0)
            {
                num41 = num * Math.Atan(num3 / num / Math.Sqrt(1.0 - (num3 / num * (num3 / num))));
                num37 = num * Math.Sin(0.0 / num);
                _ = Math.Sqrt(Math.Abs((num3 * num3) - (num37 * num37)));
                num40 = num41 / (StepDaire / 2.0);
                for (num30 = -1.0 * num41; num30 <= num41; num30 += num40)
                {
                    num37 = num * Math.Sin(num30 / num);
                    num39 = Math.Sqrt(Math.Abs((num3 * num3) - (num37 * num37)));
                    num31 = (num * Math.Cos(num30 / num) * Math.Tan(0.0 * num36)) + (1.0 / Math.Cos(0.0 * num36) * num39);
                    if (num31 - k1 < 0.0 && num30 != -1.0 * num41 && num31 - k1 < 0.0)
                    {
                        ix = drwList.Add(new Line(startX, startY, num31 - k1, num30 + (Math.PI * 2.0 * num / 2.0) + (Math.PI * ADiamater / 360.0 * (90.0 - B1Aci)), 2));
                        _ = objIdentifier.Add(new DrawingObject(2, ix));
                    }
                    startX = num31 - k1;
                    startY = num30 + (Math.PI * 2.0 * num / 2.0) + (Math.PI * ADiamater / 360.0 * (90.0 - B1Aci));
                }
                for (num30 = 1.0 * num41; num30 >= -1.0 * num41; num30 -= num40)
                {
                    num37 = num * Math.Sin(num30 / num);
                    num39 = Math.Sqrt(Math.Abs((num3 * num3) - (num37 * num37)));
                    num31 = (num * Math.Cos(num30 / num) * Math.Tan(0.0 * num36)) - (1.0 / Math.Cos(0.0 * num36) * num39);
                    if (num31 - k1 < 0.0)
                    {
                        ix = drwList.Add(new Line(startX, startY, num31 - k1, num30 + (Math.PI * 2.0 * num / 2.0) + (Math.PI * ADiamater / 360.0 * (90.0 - B1Aci)), 2));
                        _ = objIdentifier.Add(new DrawingObject(2, ix));
                    }
                    startX = num31 - k1;
                    startY = num30 + (Math.PI * 2.0 * num / 2.0) + (Math.PI * ADiamater / 360.0 * (90.0 - B1Aci));
                }
                num30 = -1.0 * num41;
                num37 = num * Math.Sin(num30 / num);
                num39 = Math.Sqrt(Math.Abs((num3 * num3) - (num37 * num37)));
                num31 = (num * Math.Cos(num30 / num) * Math.Tan(0.0 * num36)) - (1.0 / Math.Cos(0.0 * num36) * num39);
                ix = drwList.Add(new Line(startX, startY, num31 - k1, num30 + (Math.PI * 2.0 * num / 2.0) + (Math.PI * ADiamater / 360.0 * (90.0 - B1Aci)), 2));
                _ = objIdentifier.Add(new DrawingObject(2, ix));
            }
            if (B2Diameter > 0.0)
            {
                num41 = num * Math.Atan(num5 / num / Math.Sqrt(1.0 - (num5 / num * (num5 / num))));
                num37 = num * Math.Sin(0.0 / num);
                _ = Math.Sqrt(Math.Abs((num5 * num5) - (num37 * num37)));
                num40 = num41 / (StepDaire / 2.0);
                for (num30 = -1.0 * num41; num30 <= num41; num30 += num40)
                {
                    num37 = num * Math.Sin(num30 / num);
                    num39 = Math.Sqrt(Math.Abs((num5 * num5) - (num37 * num37)));
                    num31 = (num * Math.Cos(num30 / num) * Math.Tan(0.0 * num36)) + (1.0 / Math.Cos(0.0 * num36) * num39);
                    if (num30 != -1.0 * num41)
                    {
                        ix = drwList.Add(new Line(startX, startY, num31 - k1, num30 + (Math.PI * 2.0 * num / 2.0) + (Math.PI * ADiamater / 360.0 * (90.0 - B2Aci)), 3));
                        _ = objIdentifier.Add(new DrawingObject(2, ix));
                    }
                    startX = num31 - k1;
                    startY = num30 + (Math.PI * 2.0 * num / 2.0) + (Math.PI * ADiamater / 360.0 * (90.0 - B2Aci));
                }
                for (num30 = 1.0 * num41; num30 >= -1.0 * num41; num30 -= num40)
                {
                    num37 = num * Math.Sin(num30 / num);
                    num39 = Math.Sqrt(Math.Abs((num5 * num5) - (num37 * num37)));
                    num31 = (num * Math.Cos(num30 / num) * Math.Tan(0.0 * num36)) - (1.0 / Math.Cos(0.0 * num36) * num39);
                    if (num30 == 0.0)
                    {
                    }
                    ix = drwList.Add(new Line(startX, startY, num31 - k1, num30 + (Math.PI * 2.0 * num / 2.0) + (Math.PI * ADiamater / 360.0 * (90.0 - B2Aci)), 3));
                    _ = objIdentifier.Add(new DrawingObject(2, ix));
                    startX = num31 - k1;
                    startY = num30 + (Math.PI * 2.0 * num / 2.0) + (Math.PI * ADiamater / 360.0 * (90.0 - B2Aci));
                }
                num30 = -1.0 * num41;
                num37 = num * Math.Sin(num30 / num);
                num39 = Math.Sqrt(Math.Abs((num5 * num5) - (num37 * num37)));
                num31 = (num * Math.Cos(num30 / num) * Math.Tan(0.0 * num36)) - (1.0 / Math.Cos(0.0 * num36) * num39);
                ix = drwList.Add(new Line(startX, startY, num31 - k1, num30 + (Math.PI * 2.0 * num / 2.0) + (Math.PI * ADiamater / 360.0 * (90.0 - B2Aci)), 3));
                _ = objIdentifier.Add(new DrawingObject(2, ix));
            }
            if (B3Diameter > 0.0)
            {
                num41 = num * Math.Atan(num7 / num / Math.Sqrt(1.0 - (num7 / num * (num7 / num))));
                num37 = num * Math.Sin(0.0 / num);
                _ = Math.Sqrt(Math.Abs((num7 * num7) - (num37 * num37)));
                num40 = num41 / (StepDaire / 2.0);
                for (num30 = -1.0 * num41; num30 <= num41; num30 += num40)
                {
                    num37 = num * Math.Sin(num30 / num);
                    num39 = Math.Sqrt(Math.Abs((num7 * num7) - (num37 * num37)));
                    num31 = (num * Math.Cos(num30 / num) * Math.Tan(0.0 * num36)) + (1.0 / Math.Cos(0.0 * num36) * num39);
                    if (num30 != -1.0 * num41)
                    {
                        ix = drwList.Add(new Line(startX, startY, num31 - k1, num30 + (Math.PI * 2.0 * num / 2.0) + (Math.PI * ADiamater / 360.0 * (90.0 - B3Aci)), 4));
                        _ = objIdentifier.Add(new DrawingObject(2, ix));
                    }
                    startX = num31 - k1;
                    startY = num30 + (Math.PI * 2.0 * num / 2.0) + (Math.PI * ADiamater / 360.0 * (90.0 - B3Aci));
                }
                for (num30 = 1.0 * num41; num30 >= -1.0 * num41; num30 -= num40)
                {
                    num37 = num * Math.Sin(num30 / num);
                    num39 = Math.Sqrt(Math.Abs((num7 * num7) - (num37 * num37)));
                    num31 = (num * Math.Cos(num30 / num) * Math.Tan(0.0 * num36)) - (1.0 / Math.Cos(0.0 * num36) * num39);
                    if (num30 == 0.0)
                    {
                    }
                    ix = drwList.Add(new Line(startX, startY, num31 - k1, num30 + (Math.PI * 2.0 * num / 2.0) + (Math.PI * ADiamater / 360.0 * (90.0 - B3Aci)), 4));
                    _ = objIdentifier.Add(new DrawingObject(2, ix));
                    startX = num31 - k1;
                    startY = num30 + (Math.PI * 2.0 * num / 2.0) + (Math.PI * ADiamater / 360.0 * (90.0 - B3Aci));
                }
                num30 = -1.0 * num41;
                num37 = num * Math.Sin(num30 / num);
                num39 = Math.Sqrt(Math.Abs((num7 * num7) - (num37 * num37)));
                num31 = (num * Math.Cos(num30 / num) * Math.Tan(0.0 * num36)) - (1.0 / Math.Cos(0.0 * num36) * num39);
                ix = drwList.Add(new Line(startX, startY, num31 - k1, num30 + (Math.PI * 2.0 * num / 2.0) + (Math.PI * ADiamater / 360.0 * (90.0 - B3Aci)), 4));
                _ = objIdentifier.Add(new DrawingObject(2, ix));
            }
            ix = drwList.Add(new Line(0.0, 0.0, 0.0, Math.PI * 2.0 * num, 1));
            _ = objIdentifier.Add(new DrawingObject(2, ix));
            ix = drwList.Add(new Line(0.0, Math.PI * 2.0 * num, 0.0 - k1 - num8, Math.PI * 2.0 * num, 1));
            _ = objIdentifier.Add(new DrawingObject(2, ix));
            ix = drwList.Add(new Line(0.0 - k1 - num8, Math.PI * 2.0 * num, 0.0 - k1 - num8, 0.0, 0));
            _ = objIdentifier.Add(new DrawingObject(2, ix));
            ix = drwList.Add(new Line(0.0 - k1 - num8, 0.0, 0.0, 0.0, 1));
            _ = objIdentifier.Add(new DrawingObject(2, ix));
            startY = 0.0;
            startX = 0.0;
            num31 = 0.0;
            double num51;
            _ = Math.PI * 2.0 * num2;
            _ = Math.PI * 2.0 * num2;
            _ = Math.PI * 2.0 * num4;
            _ = Math.PI * 2.0 * num6;
            double num71 = ADiamater / 2.0;
            double num72 = B1Diameter / 2.0;
            double num73 = 0.0;
            double num53 = 2.0 * num72 * Math.PI;
            double num74 = B2Diameter;
            double num75 = B1Diameter;
            if (B1Diameter > B2Diameter)
            {
                num75 = B2Diameter;
                num74 = B1Diameter;
            }
            num75 /= 2.0;
            num74 /= 2.0;
            double num76 = num19;
            _ = 2.0 * num75 * Math.PI;
            double num78 = B1Diameter;
            double num79 = B3Diameter;
            if (B3Diameter > B1Diameter)
            {
                num79 = B1Diameter;
                num78 = B3Diameter;
            }
            num79 /= 2.0;
            num78 /= 2.0;
            double num80 = 90.0 - (B3Aci - B1Aci);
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
            num30 = 0.0;
            if (B1Diameter > 0.0)
            {
                num40 = num41 / 180.0;
                for (num85 = 0.0; num85 <= num41 * 4.0; num85 += num40)
                {
                    num37 = num * Math.Sin(num30 / num);
                    num39 = Math.Sqrt(Math.Abs((num3 * num3) - (num37 * num37)));
                    if (num85 <= num41 || num85 > num41 * 3.0)
                    {
                        num31 = (num * Math.Cos(num30 / num) * Math.Tan(0.0 * num36)) + (1.0 / Math.Cos(0.0 * num36) * num39);
                    }
                    else if (num85 > num41 && num85 <= num41 * 3.0)
                    {
                        num31 = (num * Math.Cos(num30 / num) * Math.Tan(0.0 * num36)) - (1.0 / Math.Cos(0.0 * num36) * num39);
                    }
                    array[num84] = num31 - k1;
                    num84++;
                    startX = num31;
                    startY = num30 + (Math.PI * 2.0 * num74 / 2.0) + (Math.PI * ADiamater / 360.0 * (90.0 - B2Aci));
                    if (num85 + num40 <= num41 || num85 + num40 > num41 * 3.0)
                    {
                        num30 += num40;
                    }
                    else if (num85 + num40 > num41 && num85 + num40 <= num41 * 3.0)
                    {
                        num30 -= num40;
                    }
                }
                num84 = 0;
                num40 = num53 / 720.0;
                for (num30 = 0.0; num30 <= num53; num30 += num40)
                {
                    num51 = num72 * Math.Cos((num30 + (num53 / 4.0)) / num72);
                    num38 = num72 * Math.Sin((num30 + (num53 / 4.0)) / num72);
                    num39 = Math.Sqrt((num71 * num71) - (num51 * num51));
                    num12 = (num38 * Math.Tan(num73 * num36)) + (1.0 / Math.Cos(num73 * num36) * num39);
                    array4[num84] = array[num84] <= 0.0 ? num12 : -1.0;
                    num84++;
                }
                if (B2Diameter > 0.0)
                {
                    num41 = num74 * Math.Atan(num75 / num74 / Math.Sqrt(1.0 - (num75 / num74 * (num75 / num74))));
                    num84 = 0;
                    num40 = num41 / 180.0;
                    num30 = 0.0 - num41;
                    for (num85 = 0.0; num85 <= num41 * 4.0; num85 += num40)
                    {
                        num37 = num74 * Math.Sin(num30 / num74);
                        num39 = Math.Sqrt(Math.Abs((num75 * num75) - (num37 * num37)));
                        if (num85 <= num41 * 2.0)
                        {
                            num31 = (num74 * Math.Cos(num30 / num74) * Math.Tan((0.0 - num76) * num36)) + (1.0 / Math.Cos((0.0 - num76) * num36) * num39);
                        }
                        else if (num85 > num41 * 2.0)
                        {
                            num31 = (num74 * Math.Cos(num30 / num74) * Math.Tan((0.0 - num76) * num36)) - (1.0 / Math.Cos((0.0 - num76) * num36) * num39);
                        }
                        array2[num84] = num31;
                        num84++;
                        if (num85 + num40 < num41 * 2.0)
                        {
                            num30 += num40;
                        }
                        else if (num85 + num40 > num41 * 2.0)
                        {
                            num30 -= num40;
                        }
                    }
                }
                if (B3Diameter > 0.0)
                {
                    num41 = num78 * Math.Atan(num79 / num78 / Math.Sqrt(1.0 - (num79 / num78 * (num79 / num78))));
                    num40 = num41 / 180.0;
                    num30 = 0.0 - num41;
                    num84 = 0;
                    for (num85 = 0.0; num85 <= num41 * 4.0; num85 += num40)
                    {
                        num37 = num78 * Math.Sin(num30 / num78);
                        num39 = Math.Sqrt(Math.Abs((num79 * num79) - (num37 * num37)));
                        if (num85 <= num41 * 2.0)
                        {
                            num31 = (num78 * Math.Cos(num30 / num78) * Math.Tan((0.0 - num80) * num36)) + (1.0 / Math.Cos((0.0 - num80) * num36) * num39);
                        }
                        else if (num85 > num41 * 2.0)
                        {
                            num31 = (num78 * Math.Cos(num30 / num78) * Math.Tan((0.0 - num80) * num36)) - (1.0 / Math.Cos((0.0 - num80) * num36) * num39);
                        }
                        array3[num84] = num31;
                        num84++;
                        if (num85 + num40 < num41 * 2.0)
                        {
                            num30 += num40;
                        }
                        else if (num85 + num40 > num41 * 2.0)
                        {
                            num30 -= num40;
                        }
                    }
                }
                if (B2Diameter > 0.0)
                {
                    if (B2Diameter < B1Diameter)
                    {
                        num41 = num74 * Math.Atan(num75 / num74 / Math.Sqrt(1.0 - (num75 / num74 * (num75 / num74))));
                        num84 = 0;
                        num85 = 0.0 - num41;
                        num40 = num53 / 720.0;
                        for (num30 = 0.0; num30 <= num53; num30 += num40)
                        {
                            if (num30 >= (num53 / 4.0 * 3.0) - num41 && num30 <= (num53 / 4.0 * 3.0) + num41)
                            {
                                num37 = num74 * Math.Sin(num85 / num74);
                                num39 = Math.Sqrt(Math.Abs((num75 * num75) - (num37 * num37)));
                                num31 = (num74 * Math.Cos(num85 / num74) * Math.Tan(num76 * num36)) + (1.0 / Math.Cos(num76 * num36) * num39);
                                num85 += num40;
                                if (num31 > array4[num84])
                                {
                                    array4[num84] = num31;
                                }
                            }
                            num84++;
                        }
                    }
                    if (B2Diameter >= B1Diameter)
                    {
                        num84 = 0;
                        num40 = num53 / 720.0;
                        for (num30 = 0.0; num30 <= num53; num30 += num40)
                        {
                            num51 = num75 * Math.Cos(num30 / num75);
                            num38 = num75 * Math.Sin(num30 / num75);
                            num39 = Math.Sqrt((num74 * num74) - (num51 * num51));
                            num12 = (num38 * Math.Tan((0.0 - num76) * num36)) + (1.0 / Math.Cos((0.0 - num76) * num36) * num39);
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
                        for (num30 = 0.0; num30 <= num53; num30 += num40)
                        {
                            if (array5[num84] > array4[num84])
                            {
                                array4[num84] = array5[num84];
                            }
                            num84++;
                        }
                    }
                }
                if (B3Diameter > 0.0)
                {
                    if (B3Diameter < B1Diameter)
                    {
                        num41 = num78 * Math.Atan(num79 / num78 / Math.Sqrt(1.0 - (num79 / num78 * (num79 / num78))));
                        num84 = 0;
                        num85 = 0.0 - num41;
                        num40 = num53 / 720.0;
                        for (num30 = 0.0; num30 <= num53; num30 += num40)
                        {
                            if (num30 >= (num53 / 4.0 * 3.0) - num41 && num30 <= (num53 / 4.0 * 3.0) + num41)
                            {
                                num37 = num78 * Math.Sin(num85 / num78);
                                num39 = Math.Sqrt(Math.Abs((num79 * num79) - (num37 * num37)));
                                num31 = (num78 * Math.Cos(num85 / num78) * Math.Tan(num80 * num36)) + (1.0 / Math.Cos(num80 * num36) * num39);
                                num85 += num40;
                                if (num31 > array4[num84])
                                {
                                    array4[num84] = num31;
                                }
                            }
                            num84++;
                        }
                    }
                    if (B3Diameter >= B1Diameter)
                    {
                        num84 = 0;
                        num40 = num53 / 720.0;
                        for (num30 = 0.0; num30 <= num53; num30 += num40)
                        {
                            num51 = num79 * Math.Cos(num30 / num79);
                            num38 = num79 * Math.Sin(num30 / num79);
                            num39 = Math.Sqrt((num78 * num78) - (num51 * num51));
                            num12 = (num38 * Math.Tan(num80 * num36)) + (1.0 / Math.Cos(num80 * num36) * num39);
                            array5[num84] = array3[num84] <= 0.0 ? num12 : -1.0;
                            num84++;
                        }
                        num84 = 0;
                        for (num30 = 0.0; num30 <= num53; num30 += num40)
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
                for (num30 = 0.0; num30 <= num53; num30 += num40)
                {
                    if (array5[num84] > array4[num84])
                    {
                        array4[num84] = array5[num84];
                    }
                    if (num30 != 0.0 && array4[num84] > -1.0)
                    {
                        ix = drwList2.Add(new Line(startY, startX, 0.0 - array4[num84], num30, 2));
                        _ = objIdentifier2.Add(new DrawingObject(2, ix));
                    }
                    startX = num30;
                    startY = 0.0 - array4[num84];
                    num84++;
                }
                ix = drwList2.Add(new Line(0.0 - array4[719], B1Diameter * Math.PI, 0.0 - B1Length, B1Diameter * Math.PI, 1));
                _ = objIdentifier2.Add(new DrawingObject(2, ix));
                ix = drwList2.Add(new Line(0.0 - B1Length, B1Diameter * Math.PI, 0.0 - B1Length, 0.0, 2));
                _ = objIdentifier2.Add(new DrawingObject(2, ix));
                ix = drwList2.Add(new Line(0.0 - B1Length, 0.0, 0.0 - array4[0], 0.0, 1));
                _ = objIdentifier2.Add(new DrawingObject(2, ix));
            }
            if (B3Diameter > 0.0)
            {
                num71 = ADiamater / 2.0;
                num72 = B3Diameter / 2.0;
                num73 = 0.0;
                num53 = 2.0 * num72 * Math.PI;
                num74 = B3Diameter;
                num75 = B2Diameter;
                if (B2Diameter > B3Diameter)
                {
                    num75 = B3Diameter;
                    num74 = B2Diameter;
                }
                num75 /= 2.0;
                num74 /= 2.0;
                num76 = num21;
                _ = 2.0 * num75 * Math.PI;
                num78 = B3Diameter;
                num79 = B1Diameter;
                if (B1Diameter > B3Diameter)
                {
                    num79 = B3Diameter;
                    num78 = B1Diameter;
                }
                num79 /= 2.0;
                num78 /= 2.0;
                num80 = 90.0 - (B3Aci - B1Aci);
                _ = 2.0 * num79 * Math.PI;
                num84 = 0;
                for (num30 = 0.0; num30 < array.Length; num30++)
                {
                    array[num84] = array2[num84] = array3[num84] = 0.0;
                    num84++;
                }
                num41 = num71 * Math.Atan(num72 / num71 / Math.Sqrt(1.0 - (num72 / num71 * (num72 / num71))));
                num40 = num41 / 180.0;
                num84 = 0;
                for (num85 = 0.0; num85 <= num41 * 4.0; num85 += num40)
                {
                    num37 = num71 * Math.Sin(num30 / num71);
                    num39 = Math.Sqrt(Math.Abs((num72 * num72) - (num37 * num37)));
                    if (num85 <= num41 || num85 > num41 * 3.0)
                    {
                        num31 = (num71 * Math.Cos(num30 / num71) * Math.Tan(0.0 * num36)) + (1.0 / Math.Cos(0.0 * num36) * num39);
                    }
                    else if (num85 > num41 && num85 <= num41 * 3.0)
                    {
                        num31 = (num71 * Math.Cos(num30 / num71) * Math.Tan(0.0 * num36)) - (1.0 / Math.Cos(0.0 * num36) * num39);
                    }
                    array[num84] = num31 - k1;
                    num84++;
                    if (num85 + num40 <= num41 || num85 + num40 > num41 * 3.0)
                    {
                        num30 += num40;
                    }
                    else if (num85 + num40 > num41 && num85 + num40 <= num41 * 3.0)
                    {
                        num30 -= num40;
                    }
                }
                if (B2Diameter > 0.0)
                {
                    num41 = num74 * Math.Atan(num75 / num74 / Math.Sqrt(1.0 - (num75 / num74 * (num75 / num74))));
                    num40 = num41 / 180.0;
                    num84 = 0;
                    num30 = 0.0 - num41;
                    for (num85 = 0.0; num85 <= num41 * 4.0; num85 += num40)
                    {
                        num37 = num74 * Math.Sin(num30 / num74);
                        num39 = Math.Sqrt(Math.Abs((num75 * num75) - (num37 * num37)));
                        if (num85 <= num41 * 2.0)
                        {
                            num31 = (num74 * Math.Cos(num30 / num74) * Math.Tan((0.0 - num76) * num36)) + (1.0 / Math.Cos((0.0 - num76) * num36) * num39);
                        }
                        else if (num85 > num41 * 2.0)
                        {
                            num31 = (num74 * Math.Cos(num30 / num74) * Math.Tan((0.0 - num76) * num36)) - (1.0 / Math.Cos((0.0 - num76) * num36) * num39);
                        }
                        array2[num84] = num31;
                        num84++;
                        if (num85 + num40 < num41 * 2.0)
                        {
                            num30 += num40;
                        }
                        else if (num85 + num40 > num41 * 2.0)
                        {
                            num30 -= num40;
                        }
                    }
                }
                if (B1Diameter > 0.0)
                {
                    num41 = num78 * Math.Atan(num79 / num78 / Math.Sqrt(1.0 - (num79 / num78 * (num79 / num78))));
                    num40 = num41 / 180.0;
                    num84 = 0;
                    num30 = 0.0 - num41;
                    for (num85 = 0.0; num85 <= num41 * 4.0; num85 += num40)
                    {
                        num37 = num78 * Math.Sin(num30 / num78);
                        num39 = Math.Sqrt(Math.Abs((num79 * num79) - (num37 * num37)));
                        if (num85 <= num41 * 2.0)
                        {
                            num31 = (num78 * Math.Cos(num30 / num78) * Math.Tan(num76 * num36)) + (1.0 / Math.Cos(num76 * num36) * num39);
                        }
                        else if (num85 > num41 * 2.0)
                        {
                            num31 = (num78 * Math.Cos(num30 / num78) * Math.Tan(num76 * num36)) - (1.0 / Math.Cos(num76 * num36) * num39);
                        }
                        array3[num84] = num31;
                        num84++;
                        if (num85 + num40 < num41 * 2.0)
                        {
                            num30 += num40;
                        }
                        else if (num85 + num40 > num41 * 2.0)
                        {
                            num30 -= num40;
                        }
                    }
                }
                num84 = 0;
                num40 = num53 / 720.0;
                for (num30 = 0.0; num30 <= num53; num30 += num40)
                {
                    num51 = num72 * Math.Cos((num30 + (num53 / 4.0)) / num72);
                    num38 = num72 * Math.Sin((num30 + (num53 / 4.0)) / num72);
                    num39 = Math.Sqrt((num71 * num71) - (num51 * num51));
                    num12 = (num38 * Math.Tan(num73 * num36)) + (1.0 / Math.Cos(num73 * num36) * num39);
                    array4[num84] = array[num84] <= 0.0 ? num12 : -1.0;
                    num84++;
                }
                if (B2Diameter > 0.0)
                {
                    if (B2Diameter < B3Diameter)
                    {
                        num41 = num74 * Math.Atan(num75 / num74 / Math.Sqrt(1.0 - (num75 / num74 * (num75 / num74))));
                        num84 = 0;
                        num85 = 0.0 - num41;
                        num40 = num53 / 720.0;
                        for (num30 = 0.0; num30 <= num53; num30 += num40)
                        {
                            if (num30 >= (num53 / 4.0 * 3.0) - num41 && num30 <= (num53 / 4.0 * 3.0) + num41)
                            {
                                num37 = num74 * Math.Sin(num85 / num74);
                                num39 = Math.Sqrt(Math.Abs((num75 * num75) - (num37 * num37)));
                                num31 = (num74 * Math.Cos(num85 / num74) * Math.Tan(num76 * num36)) + (1.0 / Math.Cos(num76 * num36) * num39);
                                num85 += num40;
                                if (num31 > array4[num84])
                                {
                                    array4[num84] = num31;
                                }
                            }
                            num84++;
                        }
                    }
                    if (B2Diameter >= B3Diameter)
                    {
                        num84 = 0;
                        num40 = num53 / 720.0;
                        for (num30 = 0.0; num30 <= num53; num30 += num40)
                        {
                            num51 = num75 * Math.Cos(num30 / num75);
                            num38 = num75 * Math.Sin(num30 / num75);
                            num39 = Math.Sqrt((num74 * num74) - (num51 * num51));
                            num12 = (num38 * Math.Tan((0.0 - num76) * num36)) + (1.0 / Math.Cos((0.0 - num76) * num36) * num39);
                            array5[num84] = array2[num84] <= 0.0 ? num12 : -1.0;
                            num84++;
                        }
                        num84 = 0;
                        for (num30 = 0.0; num30 <= num53; num30 += num40)
                        {
                            if (array5[num84] > array4[num84])
                            {
                                array4[num84] = array5[num84];
                            }
                            num84++;
                        }
                    }
                }
                if (B1Diameter > 0.0)
                {
                    if (B1Diameter < B3Diameter)
                    {
                        num41 = num78 * Math.Atan(num79 / num78 / Math.Sqrt(1.0 - (num79 / num78 * (num79 / num78))));
                        num84 = 0;
                        num85 = 0.0 - num41;
                        num40 = num53 / 720.0;
                        for (num30 = 0.0; num30 <= num53; num30 += num40)
                        {
                            if (num30 >= (num53 / 4.0 * 3.0) - num41 && num30 <= (num53 / 4.0 * 3.0) + num41)
                            {
                                num37 = num78 * Math.Sin(num85 / num78);
                                num39 = Math.Sqrt(Math.Abs((num79 * num79) - (num37 * num37)));
                                num31 = (num78 * Math.Cos(num85 / num78) * Math.Tan(num80 * num36)) + (1.0 / Math.Cos(num80 * num36) * num39);
                                num85 += num40;
                                if (num31 > array4[num84])
                                {
                                    array4[num84] = num31;
                                }
                            }
                            num84++;
                        }
                    }
                    if (B1Diameter >= B3Diameter)
                    {
                        num84 = 0;
                        num40 = num53 / 720.0;
                        for (num30 = 0.0; num30 <= num53; num30 += num40)
                        {
                            num51 = num79 * Math.Cos(num30 / num79);
                            num38 = num79 * Math.Sin(num30 / num79);
                            num39 = Math.Sqrt((num78 * num78) - (num51 * num51));
                            num12 = (num38 * Math.Tan(num80 * num36)) + (1.0 / Math.Cos(num80 * num36) * num39);
                            array5[num84] = array3[num84] <= 0.0 ? num12 : -1.0;
                            num84++;
                        }
                        num84 = 0;
                        for (num30 = 0.0; num30 <= num53; num30 += num40)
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
                for (num30 = 0.0; num30 <= num53; num30 += num40)
                {
                    if (num30 != 0.0 && array4[num84] > -1.0)
                    {
                        ix = drwList4.Add(new Line(startY, startX, 0.0 - array4[num84], num30, 4));
                        _ = objIdentifier4.Add(new DrawingObject(2, ix));
                    }
                    startX = num30;
                    startY = 0.0 - array4[num84];
                    num84++;
                }
                ix = drwList4.Add(new Line(0.0 - array4[719], B3Diameter * Math.PI, 0.0 - B3Length, B3Diameter * Math.PI, 1));
                _ = objIdentifier4.Add(new DrawingObject(2, ix));
                ix = drwList4.Add(new Line(0.0 - B3Length, B3Diameter * Math.PI, 0.0 - B3Length, 0.0, 4));
                _ = objIdentifier4.Add(new DrawingObject(2, ix));
                ix = drwList4.Add(new Line(0.0 - B3Length, 0.0, 0.0 - array4[0], 0.0, 1));
                _ = objIdentifier4.Add(new DrawingObject(2, ix));
            }
            if (!(B2Diameter > 0.0))
            {
                return;
            }
            num71 = ADiamater / 2.0;
            num72 = B2Diameter / 2.0;
            num73 = 0.0;
            num53 = 2.0 * num72 * Math.PI;
            num74 = B1Diameter;
            num75 = B2Diameter;
            if (B2Diameter > B1Diameter)
            {
                num75 = B1Diameter;
                num74 = B2Diameter;
            }
            num75 /= 2.0;
            num74 /= 2.0;
            num76 = 0.0 - num20;
            _ = 2.0 * num75 * Math.PI;
            num78 = B2Diameter;
            num79 = B3Diameter;
            if (B3Diameter > B2Diameter)
            {
                num79 = B2Diameter;
                num78 = B3Diameter;
            }
            num79 /= 2.0;
            num78 /= 2.0;
            num80 = 0.0 - num21;
            _ = 2.0 * num79 * Math.PI;
            num84 = 0;
            for (num30 = 0.0; num30 < array.Length; num30++)
            {
                array[num84] = array2[num84] = array3[num84] = 0.0;
                num84++;
            }
            num41 = num71 * Math.Atan(num72 / num71 / Math.Sqrt(1.0 - (num72 / num71 * (num72 / num71))));
            num40 = num41 / 180.0;
            num84 = 0;
            for (num85 = 0.0; num85 <= num41 * 4.0; num85 += num40)
            {
                num37 = num71 * Math.Sin(num30 / num71);
                num39 = Math.Sqrt(Math.Abs((num72 * num72) - (num37 * num37)));
                if (num85 <= num41 || num85 > num41 * 3.0)
                {
                    num31 = (num71 * Math.Cos(num30 / num71) * Math.Tan(0.0 * num36)) + (1.0 / Math.Cos(0.0 * num36) * num39);
                }
                else if (num85 > num41 && num85 <= num41 * 3.0)
                {
                    num31 = (num71 * Math.Cos(num30 / num71) * Math.Tan(0.0 * num36)) - (1.0 / Math.Cos(0.0 * num36) * num39);
                }
                array[num84] = num31 - k1;
                num84++;
                if (num85 + num40 <= num41 || num85 + num40 > num41 * 3.0)
                {
                    num30 += num40;
                }
                else if (num85 + num40 > num41 && num85 + num40 <= num41 * 3.0)
                {
                    num30 -= num40;
                }
            }
            if (B1Diameter > 0.0)
            {
                num41 = num74 * Math.Atan(num75 / num74 / Math.Sqrt(1.0 - (num75 / num74 * (num75 / num74))));
                num40 = num41 / 180.0;
                num84 = 0;
                num30 = 0.0 - num41;
                for (num85 = 0.0; num85 <= num41 * 4.0; num85 += num40)
                {
                    num37 = num74 * Math.Sin(num30 / num74);
                    num39 = Math.Sqrt(Math.Abs((num75 * num75) - (num37 * num37)));
                    if (num85 <= num41 * 2.0)
                    {
                        num31 = (num74 * Math.Cos(num30 / num74) * Math.Tan(num76 * num36)) - (1.0 / Math.Cos(num76 * num36) * num39);
                    }
                    else if (num85 > num41 * 2.0)
                    {
                        num31 = (num74 * Math.Cos(num30 / num74) * Math.Tan(num76 * num36)) + (1.0 / Math.Cos(num76 * num36) * num39);
                    }
                    array2[num84] = num31;
                    num84++;
                    if (num85 + num40 < num41 * 2.0)
                    {
                        num30 += num40;
                    }
                    else if (num85 + num40 > num41 * 2.0)
                    {
                        num30 -= num40;
                    }
                }
            }
            if (B3Diameter > 0.0)
            {
                num41 = num78 * Math.Atan(num79 / num78 / Math.Sqrt(1.0 - (num79 / num78 * (num79 / num78))));
                num40 = num41 / 180.0;
                num84 = 0;
                num30 = 0.0 - num41;
                for (num85 = 0.0; num85 <= num41 * 4.0; num85 += num40)
                {
                    num37 = num78 * Math.Sin(num30 / num78);
                    num39 = Math.Sqrt(Math.Abs((num79 * num79) - (num37 * num37)));
                    if (num85 <= num41 * 2.0)
                    {
                        num31 = (num78 * Math.Cos(num30 / num78) * Math.Tan(num76 * num36)) + (1.0 / Math.Cos(num76 * num36) * num39);
                    }
                    else if (num85 > num41 * 2.0)
                    {
                        num31 = (num78 * Math.Cos(num30 / num78) * Math.Tan(num76 * num36)) - (1.0 / Math.Cos(num76 * num36) * num39);
                    }
                    array3[num84] = num31;
                    num84++;
                    if (num85 + num40 < num41 * 2.0)
                    {
                        num30 += num40;
                    }
                    else if (num85 + num40 > num41 * 2.0)
                    {
                        num30 -= num40;
                    }
                }
            }
            num84 = 0;
            num40 = num53 / 720.0;
            for (num30 = 0.0; num30 <= num53; num30 += num40)
            {
                num51 = num72 * Math.Cos((num30 + (num53 / 4.0)) / num72);
                num38 = num72 * Math.Sin((num30 + (num53 / 4.0)) / num72);
                num39 = Math.Sqrt((num71 * num71) - (num51 * num51));
                num12 = (num38 * Math.Tan(num73 * num36)) + (1.0 / Math.Cos(num73 * num36) * num39);
                array4[num84] = array[num84] <= 0.0 ? num12 : -1.0;
                num84++;
            }
            if (B1Diameter > 0.0)
            {
                if (B1Diameter < B2Diameter)
                {
                    num41 = num74 * Math.Atan(num75 / num74 / Math.Sqrt(1.0 - (num75 / num74 * (num75 / num74))));
                    num84 = 0;
                    num85 = 0.0 - num41;
                    num40 = num53 / 720.0;
                    for (num30 = 0.0; num30 <= num53; num30 += num40)
                    {
                        if (num30 >= (num53 / 4.0) - num41 && num30 <= (num53 / 4.0) + num41)
                        {
                            num37 = num74 * Math.Sin(num85 / num74);
                            num39 = Math.Sqrt(Math.Abs((num75 * num75) - (num37 * num37)));
                            num31 = (num74 * Math.Cos(num85 / num74) * Math.Tan((0.0 - num76) * num36)) + (1.0 / Math.Cos((0.0 - num76) * num36) * num39);
                            num85 += num40;
                            if (num31 > array4[num84])
                            {
                                array4[num84] = num31;
                            }
                        }
                        num84++;
                    }
                }
                if (B1Diameter >= B2Diameter)
                {
                    num84 = 0;
                    num40 = num53 / 720.0;
                    for (num30 = 0.0; num30 <= num53; num30 += num40)
                    {
                        num51 = num75 * Math.Cos(num30 / num75);
                        num38 = num75 * Math.Sin(num30 / num75);
                        num39 = Math.Sqrt((num74 * num74) - (num51 * num51));
                        num12 = (num38 * Math.Tan((0.0 - num76) * num36)) + (1.0 / Math.Cos((0.0 - num76) * num36) * num39);
                        array5[num84] = array2[num84] <= 0.0 ? num12 : -1.0;
                        num84++;
                    }
                    num84 = 0;
                    for (num30 = 0.0; num30 <= num53; num30 += num40)
                    {
                        if (array5[num84] > array4[num84])
                        {
                            array4[num84] = array5[num84];
                        }
                        num84++;
                    }
                }
            }
            if (B3Diameter > 0.0)
            {
                if (B3Diameter < B2Diameter)
                {
                    num41 = num78 * Math.Atan(num79 / num78 / Math.Sqrt(1.0 - (num79 / num78 * (num79 / num78))));
                    num84 = 0;
                    num85 = 0.0 - num41;
                    num40 = num53 / 720.0;
                    for (num30 = 0.0; num30 <= num53; num30 += num40)
                    {
                        if (num30 >= (num53 / 4.0 * 3.0) - num41 && num30 <= (num53 / 4.0 * 3.0) + num41)
                        {
                            num37 = num78 * Math.Sin(num85 / num78);
                            num39 = Math.Sqrt(Math.Abs((num79 * num79) - (num37 * num37)));
                            num31 = (num78 * Math.Cos(num85 / num78) * Math.Tan((0.0 - num80) * num36)) + (1.0 / Math.Cos((0.0 - num80) * num36) * num39);
                            num85 += num40;
                            if (num31 > array4[num84])
                            {
                                array4[num84] = num31;
                            }
                        }
                        num84++;
                    }
                }
                if (B3Diameter >= B2Diameter)
                {
                    num84 = 0;
                    num40 = num53 / 720.0;
                    for (num30 = 0.0; num30 <= num53; num30 += num40)
                    {
                        num51 = num79 * Math.Cos(num30 / num79);
                        num38 = num79 * Math.Sin(num30 / num79);
                        num39 = Math.Sqrt((num78 * num78) - (num51 * num51));
                        num12 = (num38 * Math.Tan(num80 * num36)) + (1.0 / Math.Cos(num80 * num36) * num39);
                        array5[num84] = array3[num84] <= 0.0 ? num12 : -1.0;
                        num84++;
                    }
                    num84 = 0;
                    for (num30 = 0.0; num30 <= num53; num30 += num40)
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
            for (num30 = 0.0; num30 <= num53; num30 += num40)
            {
                if (num30 != 0.0 && array4[num84] > -1.0)
                {
                    ix = drwList3.Add(new Line(startY, startX, 0.0 - array4[num84], num30, 3));
                    _ = objIdentifier3.Add(new DrawingObject(2, ix));
                }
                startX = num30;
                startY = 0.0 - array4[num84];
                num84++;
            }
            ix = drwList3.Add(new Line(0.0 - array4[719], B2Diameter * Math.PI, 0.0 - B2Length, B2Diameter * Math.PI, 1));
            _ = objIdentifier3.Add(new DrawingObject(2, ix));
            ix = drwList3.Add(new Line(0.0 - B2Length, B2Diameter * Math.PI, 0.0 - B2Length, 0.0, 3));
            _ = objIdentifier3.Add(new DrawingObject(2, ix));
            ix = drwList3.Add(new Line(0.0 - B2Length, 0.0, 0.0 - array4[0], 0.0, 1));
            _ = objIdentifier3.Add(new DrawingObject(2, ix));
        }

        public static void CalculateMultiPipeConnection(double ADiamater, double ALength, double k1, double B1Diameter, double B1Thick, double B1Length, double B1Aci, double B2Diameter, double B2Thick, double B2Length, double B2Aci, double B3Diameter, double B3Thick, double B3Length, double B3Aci, double digerCap, double digerAcigelen, ArrayList drwList, ArrayList objIdentifier, ArrayList drwList2, ArrayList objIdentifier2, ArrayList drwList3, ArrayList objIdentifier3, ArrayList drwList4, ArrayList objIdentifier4)
        {
            double num = ADiamater / 2.0;
            double num2 = (B1Diameter / 2.0) - B1Thick;
            double num3 = B1Diameter / 2.0;
            double num4 = (B2Diameter / 2.0) - B2Thick;
            double num5 = B2Diameter / 2.0;
            double num6 = (B3Diameter / 2.0) - B3Thick;
            double num7 = B3Diameter / 2.0;
            double num8 = ALength - k1;
            double num10 = 90.0 - B1Aci;
            double num11 = 90.0 - B2Aci;
            double num12 = 90.0 - B3Aci;
            double num13 = 0.0;
            double num14;
            double num16;
            double num20 = 90.0 - (B2Aci - B1Aci);
            double num22 = 90.0 - (B3Aci - B2Aci);
            double num26;
            double num28;
            double num31;
            double num32;
            double startX = 0.0;
            double startY = 0.0;
            double num37 = 0.0174532925;
            double num38;
            double num39;
            double num40;
            double num41;
            double num42 = num * Math.Atan(num3 / num / Math.Sqrt(1.0 - (num3 / num * (num3 / num))));
            num38 = num * Math.Sin(0.0 / num);
            num40 = Math.Sqrt(Math.Abs((num3 * num3) - (num38 * num38)));
            num26 = (num * Math.Cos(0.0 / num) * Math.Tan(num10 * num37)) - (1.0 / Math.Cos(num10 * num37) * num40);
            num41 = num42 / 360.0;
            int ix;
            for (num31 = -1.0 * num42; num31 <= num42; num31 += num41)
            {
                num38 = num * Math.Sin(num31 / num);
                num40 = Math.Sqrt(Math.Abs((num3 * num3) - (num38 * num38)));
                num32 = (num * Math.Cos(num31 / num) * Math.Tan(num10 * num37)) + (1.0 / Math.Cos(num10 * num37) * num40);
                if (num31 != -1.0 * num42)
                {
                    ix = drwList.Add(new Line(startX, startY, num32 - k1, num31 + (Math.PI * 2.0 * num / 2.0), 2));
                    _ = objIdentifier.Add(new DrawingObject(2, ix));
                }
                startX = num32 - k1;
                startY = num31 + (Math.PI * 2.0 * num / 2.0);
            }
            for (num31 = 1.0 * num42; num31 >= -1.0 * num42; num31 -= num41)
            {
                num38 = num * Math.Sin(num31 / num);
                num40 = Math.Sqrt(Math.Abs((num3 * num3) - (num38 * num38)));
                num32 = (num * Math.Cos(num31 / num) * Math.Tan(num10 * num37)) - (1.0 / Math.Cos(num10 * num37) * num40);
                ix = drwList.Add(new Line(startX, startY, num32 - k1, num31 + (Math.PI * 2.0 * num / 2.0), 2));
                _ = objIdentifier.Add(new DrawingObject(2, ix));
                startX = num32 - k1;
                startY = num31 + (Math.PI * 2.0 * num / 2.0);
            }
            num31 = -1.0 * num42;
            num38 = num * Math.Sin(num31 / num);
            num40 = Math.Sqrt(Math.Abs((num3 * num3) - (num38 * num38)));
            num32 = (num * Math.Cos(num31 / num) * Math.Tan(num10 * num37)) - (1.0 / Math.Cos(num10 * num37) * num40);
            ix = drwList.Add(new Line(startX, startY, num32 - k1, num31 + (Math.PI * 2.0 * num / 2.0), 2));
            _ = objIdentifier.Add(new DrawingObject(2, ix));
            num42 = num * Math.Atan(num5 / num / Math.Sqrt(1.0 - (num5 / num * (num5 / num))));
            num38 = num * Math.Sin(0.0 / num);
            num40 = Math.Sqrt(Math.Abs((num5 * num5) - (num38 * num38)));
            num28 = (num * Math.Cos(0.0 / num) * Math.Tan(num11 * num37)) - (1.0 / Math.Cos(num11 * num37) * num40);
            num41 = num42 / 360.0;
            for (num31 = -1.0 * num42; num31 <= num42; num31 += num41)
            {
                num38 = num * Math.Sin(num31 / num);
                num40 = Math.Sqrt(Math.Abs((num5 * num5) - (num38 * num38)));
                num32 = (num * Math.Cos(num31 / num) * Math.Tan(num11 * num37)) + (1.0 / Math.Cos(num11 * num37) * num40);
                if (num31 != -1.0 * num42)
                {
                    ix = drwList.Add(new Line(startX, startY, num32 - k1, num31 + (Math.PI * 2.0 * num / 2.0), 3));
                    _ = objIdentifier.Add(new DrawingObject(2, ix));
                }
                startX = num32 - k1;
                startY = num31 + (Math.PI * 2.0 * num / 2.0);
            }
            for (num31 = 1.0 * num42; num31 >= -1.0 * num42; num31 -= num41)
            {
                num38 = num * Math.Sin(num31 / num);
                num40 = Math.Sqrt(Math.Abs((num5 * num5) - (num38 * num38)));
                num32 = (num * Math.Cos(num31 / num) * Math.Tan(num11 * num37)) - (1.0 / Math.Cos(num11 * num37) * num40);
                if (num31 == 0.0)
                {
                    num28 = num32;
                }
                ix = drwList.Add(new Line(startX, startY, num32 - k1, num31 + (Math.PI * 2.0 * num / 2.0), 3));
                _ = objIdentifier.Add(new DrawingObject(2, ix));
                startX = num32 - k1;
                startY = num31 + (Math.PI * 2.0 * num / 2.0);
            }
            num31 = -1.0 * num42;
            num38 = num * Math.Sin(num31 / num);
            num40 = Math.Sqrt(Math.Abs((num5 * num5) - (num38 * num38)));
            num32 = (num * Math.Cos(num31 / num) * Math.Tan(num11 * num37)) - (1.0 / Math.Cos(num11 * num37) * num40);
            ix = drwList.Add(new Line(startX, startY, num32 - k1, num31 + (Math.PI * 2.0 * num / 2.0), 3));
            _ = objIdentifier.Add(new DrawingObject(2, ix));
            num42 = num * Math.Atan(num7 / num / Math.Sqrt(1.0 - (num7 / num * (num7 / num))));
            num38 = num * Math.Sin(0.0 / num);
            _ = Math.Sqrt(Math.Abs((num7 * num7) - (num38 * num38)));
            num41 = num42 / 360.0;
            for (num31 = -1.0 * num42; num31 <= num42; num31 += num41)
            {
                num38 = num * Math.Sin(num31 / num);
                num40 = Math.Sqrt(Math.Abs((num7 * num7) - (num38 * num38)));
                num32 = (num * Math.Cos(num31 / num) * Math.Tan(num12 * num37)) + (1.0 / Math.Cos(num12 * num37) * num40);
                if (num31 != -1.0 * num42)
                {
                    ix = drwList.Add(new Line(startX, startY, num32 - k1, num31 + (Math.PI * 2.0 * num / 2.0), 4));
                    _ = objIdentifier.Add(new DrawingObject(2, ix));
                }
                startX = num32 - k1;
                startY = num31 + (Math.PI * 2.0 * num / 2.0);
            }
            for (num31 = 1.0 * num42; num31 >= -1.0 * num42; num31 -= num41)
            {
                num38 = num * Math.Sin(num31 / num);
                num40 = Math.Sqrt(Math.Abs((num7 * num7) - (num38 * num38)));
                num32 = (num * Math.Cos(num31 / num) * Math.Tan(num12 * num37)) - (1.0 / Math.Cos(num12 * num37) * num40);
                if (num31 == 0.0)
                {
                }
                ix = drwList.Add(new Line(startX, startY, num32 - k1, num31 + (Math.PI * 2.0 * num / 2.0), 4));
                _ = objIdentifier.Add(new DrawingObject(2, ix));
                startX = num32 - k1;
                startY = num31 + (Math.PI * 2.0 * num / 2.0);
            }
            num31 = -1.0 * num42;
            num38 = num * Math.Sin(num31 / num);
            num40 = Math.Sqrt(Math.Abs((num7 * num7) - (num38 * num38)));
            num32 = (num * Math.Cos(num31 / num) * Math.Tan(num12 * num37)) - (1.0 / Math.Cos(num12 * num37) * num40);
            ix = drwList.Add(new Line(startX, startY, num32 - k1, num31 + (Math.PI * 2.0 * num / 2.0), 4));
            _ = objIdentifier.Add(new DrawingObject(2, ix));
            ix = drwList.Add(new Line(0.0, 0.0, 0.0, Math.PI * 2.0 * num, 1));
            _ = objIdentifier.Add(new DrawingObject(2, ix));
            ix = drwList.Add(new Line(0.0, Math.PI * 2.0 * num, 0.0 - k1 - num8, Math.PI * 2.0 * num, 1));
            _ = objIdentifier.Add(new DrawingObject(2, ix));
            ix = drwList.Add(new Line(0.0 - k1 - num8, Math.PI * 2.0 * num, 0.0 - k1 - num8, 0.0, 0));
            _ = objIdentifier.Add(new DrawingObject(2, ix));
            ix = drwList.Add(new Line(0.0 - k1 - num8, 0.0, 0.0, 0.0, 1));
            _ = objIdentifier.Add(new DrawingObject(2, ix));
            startY = 0.0;
            startX = 0.0;
            double num43 = 0.0;
            double num46 = 0.0;
            double num49;
            double num52;
            _ = Math.PI * 2.0 * num2;
            _ = Math.PI * 2.0 * num2;
            _ = Math.PI * 2.0 * num4;
            _ = Math.PI * 2.0 * num6;
            double num71;
            double num72 = digerCap / 2.0;
            double num73 = ADiamater / 2.0;
            double num74 = B1Diameter / 2.0;
            double num54 = 2.0 * num74 * Math.PI;
            double num75 = num10;
            double num76 = 90.0 - (B1Aci - digerAcigelen);
            double num77 = B2Diameter;
            double num78 = B1Diameter;
            if (B1Diameter > B2Diameter)
            {
                num78 = B2Diameter;
                num77 = B1Diameter;
            }
            num78 /= 2.0;
            num77 /= 2.0;
            double num79 = num20;
            _ = 2.0 * num78 * Math.PI;
            double num81 = B1Diameter;
            double num82 = B3Diameter;
            if (B3Diameter > B1Diameter)
            {
                num82 = B1Diameter;
                num81 = B3Diameter;
            }
            num82 /= 2.0;
            num81 /= 2.0;
            double num83 = 90.0 - (B3Aci - B1Aci);
            _ = 2.0 * num82 * Math.PI;
            num41 = num54 / 720.0;
            num42 = num77 * Math.Atan(num78 / num77 / Math.Sqrt(Math.Abs(1.0 - (num78 / num77 * (num78 / num77)))));
            double num86;
            double num87 = num81 * Math.Atan(num82 / num81 / Math.Sqrt(Math.Abs(1.0 - (num82 / num81 * (num82 / num81)))));
            double num88 = num54 / 4.0 * 3.0;
            num71 = 0.0 - num42;
            double num90 = 0.0 - num87;
            for (num31 = 0.0; num31 <= num54; num31 += num41)
            {
                num52 = num74 * Math.Cos(num31 / num74);
                num39 = num74 * Math.Sin(num31 / num74);
                num40 = Math.Sqrt((num73 * num73) - (num52 * num52));
                num13 = (num39 * Math.Tan(num75 * num37)) + (1.0 / Math.Cos(num75 * num37) * num40);
                if (B1Diameter > B2Diameter)
                {
                    if (num28 <= num26 && num31 >= num88 - num42 && num31 <= num88 + num42)
                    {
                        num38 = num77 * Math.Sin(num71 / num77);
                        num40 = Math.Sqrt(Math.Abs((num78 * num78) - (num38 * num38)));
                        num14 = (num77 * Math.Cos(num71 / num77) * Math.Tan(num79 * num37)) + (1.0 / Math.Cos(num79 * num37) * num40);
                        if (num13 <= num14)
                        {
                            num13 = num14;
                        }
                        num71 += num41;
                    }
                }
                else
                {
                    num52 = num78 * Math.Cos(num31 / num78);
                    num39 = num78 * Math.Sin(num31 / num78);
                    num40 = Math.Sqrt((num77 * num77) - (num52 * num52));
                    num14 = (num39 * Math.Tan((0.0 - num79) * num37)) + (1.0 / Math.Cos((0.0 - num79) * num37) * num40);
                    if (num13 <= num14)
                    {
                        num13 = num14;
                    }
                }
                if (B1Diameter > B3Diameter)
                {
                    if (num31 >= num88 - num87 && num31 <= num88 + num87)
                    {
                        num38 = num81 * Math.Sin(num90 / num81);
                        num40 = Math.Sqrt(Math.Abs((num82 * num82) - (num38 * num38)));
                        num14 = (num81 * Math.Cos(num90 / num81) * Math.Tan(num83 * num37)) + (1.0 / Math.Cos(num83 * num37) * num40);
                        if (num13 <= num14)
                        {
                            num13 = num14;
                        }
                        num90 += num41;
                    }
                }
                else
                {
                    num52 = num82 * Math.Cos(num31 / num82);
                    num39 = num82 * Math.Sin(num31 / num82);
                    num40 = Math.Sqrt((num81 * num81) - (num52 * num52));
                    num16 = (num39 * Math.Tan((0.0 - num83) * num37)) + (1.0 / Math.Cos((0.0 - num83) * num37) * num40);
                    if (num13 <= num16)
                    {
                        num13 = num16;
                    }
                }
                if (num31 == 0.0)
                {
                    num46 = num43 = num13;
                }
                else if (num13 < num43)
                {
                    num43 = num13;
                }
            }
            num49 = num13;
            num71 = 0.0 - num42;
            num90 = 0.0 - num87;
            for (num31 = 0.0; num31 <= num54; num31 += num41)
            {
                num52 = num74 * Math.Cos(num31 / num74);
                num39 = num74 * Math.Sin(num31 / num74);
                num40 = Math.Sqrt((num73 * num73) - (num52 * num52));
                num13 = (num39 * Math.Tan(num75 * num37)) + (1.0 / Math.Cos(num75 * num37) * num40);
                if (B1Diameter > B2Diameter)
                {
                    if (num28 <= num26 && num31 >= num88 - num42 && num31 <= num88 + num42)
                    {
                        num38 = num77 * Math.Sin(num71 / num77);
                        num40 = Math.Sqrt(Math.Abs((num78 * num78) - (num38 * num38)));
                        num14 = (num77 * Math.Cos(num71 / num77) * Math.Tan(num79 * num37)) + (1.0 / Math.Cos(num79 * num37) * num40);
                        if (num13 <= num14)
                        {
                            num13 = num14;
                        }
                        num71 += num41;
                    }
                }
                else
                {
                    num52 = num78 * Math.Cos(num31 / num78);
                    num39 = num78 * Math.Sin(num31 / num78);
                    num40 = Math.Sqrt((num77 * num77) - (num52 * num52));
                    num14 = (num39 * Math.Tan((0.0 - num79) * num37)) + (1.0 / Math.Cos((0.0 - num79) * num37) * num40);
                    if (num13 <= num14)
                    {
                        num13 = num14;
                    }
                }
                if (B1Diameter > B3Diameter)
                {
                    if (num31 >= num88 - num87 && num31 <= num88 + num87)
                    {
                        num38 = num81 * Math.Sin(num90 / num81);
                        num40 = Math.Sqrt(Math.Abs((num82 * num82) - (num38 * num38)));
                        num14 = (num81 * Math.Cos(num90 / num81) * Math.Tan(num83 * num37)) + (1.0 / Math.Cos(num83 * num37) * num40);
                        if (num13 <= num14)
                        {
                            num13 = num14;
                        }
                        num90 += num41;
                    }
                }
                else
                {
                    num52 = num82 * Math.Cos(num31 / num82);
                    num39 = num82 * Math.Sin(num31 / num82);
                    num40 = Math.Sqrt((num81 * num81) - (num52 * num52));
                    num16 = (num39 * Math.Tan((0.0 - num83) * num37)) + (1.0 / Math.Cos((0.0 - num83) * num37) * num40);
                    if (num13 <= num16)
                    {
                        num13 = num16;
                    }
                }
                if (num31 != 0.0)
                {
                    ix = drwList2.Add(new Line(startY, startX, 0.0 - num13 + num43, num31, 2));
                    _ = objIdentifier2.Add(new DrawingObject(2, ix));
                }
                startX = num31;
                startY = 0.0 - num13 + num43;
            }
            double num91 = 0.0;
            double num92;
            for (num31 = 0.0; num31 <= num54; num31 += num41)
            {
                num52 = num74 * Math.Cos(num31 / num74);
                num39 = num74 * Math.Sin(num31 / num74);
                num40 = Math.Sqrt((num72 * num72) - (num52 * num52));
                num13 = (num39 * Math.Tan((0.0 - num76) * num37)) + (1.0 / Math.Cos((0.0 - num76) * num37) * num40);
                if (num31 != 0.0)
                {
                    ix = drwList2.Add(new Line(startY, startX, num13 - B1Length + num43, num31, 2));
                    _ = objIdentifier2.Add(new DrawingObject(2, ix));
                }
                else
                {
                    num91 = num13;
                }
                startX = num31;
                startY = num13 - B1Length + num43;
            }
            num92 = num13;
            ix = drwList2.Add(new Line(0.0 - num49 + num43, num54, 0.0 - (B1Length - num43 - num92), num54, 1));
            _ = objIdentifier2.Add(new DrawingObject(2, ix));
            ix = drwList2.Add(new Line(0.0 - (B1Length - num43 - num91), 0.0, 0.0 - num46 + num43, 0.0, 1));
            _ = objIdentifier2.Add(new DrawingObject(2, ix));
            num73 = ADiamater / 2.0;
            num74 = B2Diameter / 2.0;
            num54 = 2.0 * num74 * Math.PI;
            num75 = num11;
            num76 = 90.0 - (B2Aci - digerAcigelen);
            num77 = B2Diameter;
            num78 = B1Diameter;
            if (B1Diameter > B2Diameter)
            {
                num78 = B2Diameter;
                num77 = B1Diameter;
            }
            num78 /= 2.0;
            num77 /= 2.0;
            num79 = num20;
            _ = 2.0 * num78 * Math.PI;
            num81 = B2Diameter;
            num82 = B3Diameter;
            if (B3Diameter > B2Diameter)
            {
                num82 = B2Diameter;
                num81 = B3Diameter;
            }
            num82 /= 2.0;
            num81 /= 2.0;
            num83 = num22;
            _ = 2.0 * num82 * Math.PI;
            num41 = num54 / 720.0;
            num42 = num77 * Math.Atan(num78 / num77 / Math.Sqrt(Math.Abs(1.0 - (num78 / num77 * (num78 / num77)))));
            num87 = num81 * Math.Atan(num82 / num81 / Math.Sqrt(Math.Abs(1.0 - (num82 / num81 * (num82 / num81)))));
            num86 = num54 / 4.0;
            num88 = num54 / 4.0 * 3.0;
            num71 = 0.0 - num42;
            num90 = 0.0 - num87;
            for (num31 = 0.0; num31 <= num54; num31 += num41)
            {
                num52 = num74 * Math.Cos(num31 / num74);
                num39 = num74 * Math.Sin(num31 / num74);
                num40 = Math.Sqrt((num73 * num73) - (num52 * num52));
                num13 = (num39 * Math.Tan(num75 * num37)) + (1.0 / Math.Cos(num75 * num37) * num40);
                if (B2Diameter > B1Diameter)
                {
                    if (num31 >= num86 - num42 && num31 <= num86 + num42)
                    {
                        num38 = num77 * Math.Sin(num71 / num77);
                        num40 = Math.Sqrt(Math.Abs((num78 * num78) - (num38 * num38)));
                        num14 = (num77 * Math.Cos(num71 / num77) * Math.Tan(num79 * num37)) + (1.0 / Math.Cos(num79 * num37) * num40);
                        if (num13 <= num14)
                        {
                            num13 = num14;
                        }
                        num71 += num41;
                    }
                }
                else
                {
                    num52 = num78 * Math.Cos(num31 / num78);
                    num39 = num78 * Math.Sin(num31 / num78);
                    num40 = Math.Sqrt((num77 * num77) - (num52 * num52));
                    num14 = (num39 * Math.Tan(num79 * num37)) + (1.0 / Math.Cos(num79 * num37) * num40);
                    if (num13 <= num14)
                    {
                        num13 = num14;
                    }
                }
                if (B2Diameter > B3Diameter)
                {
                    if (num31 >= num88 - num87 && num31 <= num88 + num87)
                    {
                        num38 = num81 * Math.Sin(num90 / num81);
                        num40 = Math.Sqrt(Math.Abs((num82 * num82) - (num38 * num38)));
                        num14 = (num81 * Math.Cos(num90 / num81) * Math.Tan(num83 * num37)) + (1.0 / Math.Cos(num83 * num37) * num40);
                        if (num13 <= num14)
                        {
                            num13 = num14;
                        }
                        num90 += num41;
                    }
                }
                else
                {
                    num52 = num82 * Math.Cos(num31 / num82);
                    num39 = num82 * Math.Sin(num31 / num82);
                    num40 = Math.Sqrt((num81 * num81) - (num52 * num52));
                    num16 = (num39 * Math.Tan((0.0 - num83) * num37)) + (1.0 / Math.Cos((0.0 - num83) * num37) * num40);
                    if (num13 <= num16)
                    {
                        num13 = num16;
                    }
                }
                if (num31 == 0.0)
                {
                    num46 = num43 = num13;
                }
                else if (num13 < num43)
                {
                    num43 = num13;
                }
            }
            num49 = num13;
            num71 = 0.0 - num42;
            num90 = 0.0 - num87;
            for (num31 = 0.0; num31 <= num54; num31 += num41)
            {
                num52 = num74 * Math.Cos(num31 / num74);
                num39 = num74 * Math.Sin(num31 / num74);
                num40 = Math.Sqrt((num73 * num73) - (num52 * num52));
                num13 = (num39 * Math.Tan(num75 * num37)) + (1.0 / Math.Cos(num75 * num37) * num40);
                if (B2Diameter > B1Diameter)
                {
                    if (num31 >= num86 - num42 && num31 <= num86 + num42)
                    {
                        num38 = num77 * Math.Sin(num71 / num77);
                        num40 = Math.Sqrt(Math.Abs((num78 * num78) - (num38 * num38)));
                        num14 = (num77 * Math.Cos(num71 / num77) * Math.Tan(num79 * num37)) + (1.0 / Math.Cos(num79 * num37) * num40);
                        if (num13 <= num14)
                        {
                            num13 = num14;
                        }
                        num71 += num41;
                    }
                }
                else
                {
                    num52 = num78 * Math.Cos(num31 / num78);
                    num39 = num78 * Math.Sin(num31 / num78);
                    num40 = Math.Sqrt((num77 * num77) - (num52 * num52));
                    num14 = (num39 * Math.Tan(num79 * num37)) + (1.0 / Math.Cos(num79 * num37) * num40);
                    if (num13 <= num14)
                    {
                        num13 = num14;
                    }
                }
                if (B2Diameter > B3Diameter)
                {
                    if (num31 >= num88 - num87 && num31 <= num88 + num87)
                    {
                        num38 = num81 * Math.Sin(num90 / num81);
                        num40 = Math.Sqrt(Math.Abs((num82 * num82) - (num38 * num38)));
                        num14 = (num81 * Math.Cos(num90 / num81) * Math.Tan(num83 * num37)) + (1.0 / Math.Cos(num83 * num37) * num40);
                        if (num13 <= num14)
                        {
                            num13 = num14;
                        }
                        num90 += num41;
                    }
                }
                else
                {
                    num52 = num82 * Math.Cos(num31 / num82);
                    num39 = num82 * Math.Sin(num31 / num82);
                    num40 = Math.Sqrt((num81 * num81) - (num52 * num52));
                    num16 = (num39 * Math.Tan((0.0 - num83) * num37)) + (1.0 / Math.Cos((0.0 - num83) * num37) * num40);
                    if (num13 <= num16)
                    {
                        num13 = num16;
                    }
                }
                if (num31 != 0.0)
                {
                    ix = drwList3.Add(new Line(startY, startX, 0.0 - num13 + num43, num31, 3));
                    _ = objIdentifier3.Add(new DrawingObject(2, ix));
                }
                startX = num31;
                startY = 0.0 - num13 + num43;
            }
            num91 = 0.0;
            for (num31 = 0.0; num31 <= num54; num31 += num41)
            {
                num52 = num74 * Math.Cos(num31 / num74);
                num39 = num74 * Math.Sin(num31 / num74);
                num40 = Math.Sqrt((num72 * num72) - (num52 * num52));
                num13 = (num39 * Math.Tan((0.0 - num76) * num37)) + (1.0 / Math.Cos((0.0 - num76) * num37) * num40);
                if (num31 != 0.0)
                {
                    ix = drwList3.Add(new Line(startY, startX, num13 - B2Length + num43, num31, 3));
                    _ = objIdentifier3.Add(new DrawingObject(2, ix));
                }
                else
                {
                    num91 = num13;
                }
                startX = num31;
                startY = num13 - B2Length + num43;
            }
            num92 = num13;
            ix = drwList3.Add(new Line(0.0 - num49 + num43, num54, 0.0 - (B2Length - num43 - num92), num54, 1));
            _ = objIdentifier3.Add(new DrawingObject(2, ix));
            ix = drwList3.Add(new Line(0.0 - (B2Length - num43 - num91), 0.0, 0.0 - num46 + num43, 0.0, 1));
            _ = objIdentifier3.Add(new DrawingObject(2, ix));
            num73 = ADiamater / 2.0;
            num74 = B3Diameter / 2.0;
            num54 = 2.0 * num74 * Math.PI;
            num75 = num12;
            num76 = 90.0 - (B3Aci - digerAcigelen);
            num77 = B3Diameter;
            num78 = B2Diameter;
            if (B2Diameter > B3Diameter)
            {
                num78 = B3Diameter;
                num77 = B2Diameter;
            }
            num78 /= 2.0;
            num77 /= 2.0;
            num79 = num22;
            _ = 2.0 * num78 * Math.PI;
            num81 = B3Diameter;
            num82 = B1Diameter;
            if (B1Diameter > B3Diameter)
            {
                num82 = B3Diameter;
                num81 = B1Diameter;
            }
            num82 /= 2.0;
            num81 /= 2.0;
            num83 = 90.0 - (B3Aci - B1Aci);
            _ = 2.0 * num82 * Math.PI;
            num41 = num54 / 720.0;
            num42 = num77 * Math.Atan(num78 / num77 / Math.Sqrt(Math.Abs(1.0 - (num78 / num77 * (num78 / num77)))));
            num87 = num81 * Math.Atan(num82 / num81 / Math.Sqrt(Math.Abs(1.0 - (num82 / num81 * (num82 / num81)))));
            num86 = num54 / 4.0;
            num88 = num54 / 4.0 * 3.0;
            num71 = 0.0 - num42;
            num90 = 0.0 - num87;
            for (num31 = 0.0; num31 <= num54; num31 += num41)
            {
                num52 = num74 * Math.Cos(num31 / num74);
                num39 = num74 * Math.Sin(num31 / num74);
                num40 = Math.Sqrt((num73 * num73) - (num52 * num52));
                num13 = (num39 * Math.Tan(num75 * num37)) + (1.0 / Math.Cos(num75 * num37) * num40);
                if (B3Diameter > B2Diameter)
                {
                    if (num31 >= num86 - num42 && num31 <= num86 + num42)
                    {
                        num38 = num77 * Math.Sin(num71 / num77);
                        num40 = Math.Sqrt(Math.Abs((num78 * num78) - (num38 * num38)));
                        num14 = (num77 * Math.Cos(num71 / num77) * Math.Tan(num79 * num37)) + (1.0 / Math.Cos(num79 * num37) * num40);
                        if (num13 <= num14)
                        {
                            num13 = num14;
                        }
                        num71 += num41;
                    }
                }
                else
                {
                    num52 = num78 * Math.Cos(num31 / num78);
                    num39 = num78 * Math.Sin(num31 / num78);
                    num40 = Math.Sqrt((num77 * num77) - (num52 * num52));
                    num14 = (num39 * Math.Tan(num79 * num37)) + (1.0 / Math.Cos(num79 * num37) * num40);
                    if (num13 <= num14)
                    {
                        num13 = num14;
                    }
                }
                if (B3Diameter > B1Diameter)
                {
                    if (num31 >= num88 - num87 && num31 <= num88 + num87)
                    {
                        num38 = num81 * Math.Sin(num90 / num81);
                        num40 = Math.Sqrt(Math.Abs((num82 * num82) - (num38 * num38)));
                        num14 = (num81 * Math.Cos(num90 / num81) * Math.Tan(num83 * num37)) + (1.0 / Math.Cos(num83 * num37) * num40);
                        if (num13 <= num14)
                        {
                            num13 = num14;
                        }
                        num90 += num41;
                    }
                }
                else
                {
                    num52 = num82 * Math.Cos(num31 / num82);
                    num39 = num82 * Math.Sin(num31 / num82);
                    num40 = Math.Sqrt((num81 * num81) - (num52 * num52));
                    num16 = (num39 * Math.Tan(num83 * num37)) + (1.0 / Math.Cos(num83 * num37) * num40);
                    if (num13 <= num16)
                    {
                        num13 = num16;
                    }
                }
                if (num31 == 0.0)
                {
                    num46 = num43 = num13;
                }
                else if (num13 < num43)
                {
                    num43 = num13;
                }
            }
            num49 = num13;
            num71 = 0.0 - num42;
            num90 = 0.0 - num87;
            for (num31 = 0.0; num31 <= num54; num31 += num41)
            {
                num52 = num74 * Math.Cos(num31 / num74);
                num39 = num74 * Math.Sin(num31 / num74);
                num40 = Math.Sqrt((num73 * num73) - (num52 * num52));
                num13 = (num39 * Math.Tan(num75 * num37)) + (1.0 / Math.Cos(num75 * num37) * num40);
                if (B3Diameter > B2Diameter)
                {
                    if (num31 >= num86 - num42 && num31 <= num86 + num42)
                    {
                        num38 = num77 * Math.Sin(num71 / num77);
                        num40 = Math.Sqrt(Math.Abs((num78 * num78) - (num38 * num38)));
                        num14 = (num77 * Math.Cos(num71 / num77) * Math.Tan(num79 * num37)) + (1.0 / Math.Cos(num79 * num37) * num40);
                        if (num13 <= num14)
                        {
                            num13 = num14;
                        }
                        num71 += num41;
                    }
                }
                else
                {
                    num52 = num78 * Math.Cos(num31 / num78);
                    num39 = num78 * Math.Sin(num31 / num78);
                    num40 = Math.Sqrt((num77 * num77) - (num52 * num52));
                    num14 = (num39 * Math.Tan(num79 * num37)) + (1.0 / Math.Cos(num79 * num37) * num40);
                    if (num13 <= num14)
                    {
                        num13 = num14;
                    }
                }
                if (B3Diameter > B1Diameter)
                {
                    if (num31 >= num88 - num87 && num31 <= num88 + num87)
                    {
                        num38 = num81 * Math.Sin(num90 / num81);
                        num40 = Math.Sqrt(Math.Abs((num82 * num82) - (num38 * num38)));
                        num14 = (num81 * Math.Cos(num90 / num81) * Math.Tan(num83 * num37)) + (1.0 / Math.Cos(num83 * num37) * num40);
                        if (num13 <= num14)
                        {
                            num13 = num14;
                        }
                        num90 += num41;
                    }
                }
                else
                {
                    num52 = num82 * Math.Cos(num31 / num82);
                    num39 = num82 * Math.Sin(num31 / num82);
                    num40 = Math.Sqrt((num81 * num81) - (num52 * num52));
                    num16 = (num39 * Math.Tan(num83 * num37)) + (1.0 / Math.Cos(num83 * num37) * num40);
                    if (num13 <= num16)
                    {
                        num13 = num16;
                    }
                }
                if (num31 != 0.0)
                {
                    ix = drwList4.Add(new Line(startY, startX, 0.0 - num13 + num43, num31, 4));
                    _ = objIdentifier4.Add(new DrawingObject(2, ix));
                }
                startX = num31;
                startY = 0.0 - num13 + num43;
            }
            num91 = 0.0;
            for (num31 = 0.0; num31 <= num54; num31 += num41)
            {
                num52 = num74 * Math.Cos(num31 / num74);
                num39 = num74 * Math.Sin(num31 / num74);
                num40 = Math.Sqrt((num72 * num72) - (num52 * num52));
                num13 = (num39 * Math.Tan((0.0 - num76) * num37)) + (1.0 / Math.Cos((0.0 - num76) * num37) * num40);
                if (num31 != 0.0)
                {
                    ix = drwList4.Add(new Line(startY, startX, num13 - B3Length + num43, num31, 4));
                    _ = objIdentifier4.Add(new DrawingObject(2, ix));
                }
                else
                {
                    num91 = num13;
                }
                startX = num31;
                startY = num13 - B3Length + num43;
            }
            num92 = num13;
            ix = drwList4.Add(new Line(0.0 - num49 + num43, num54, 0.0 - (B3Length - num43 - num92), num54, 1));
            _ = objIdentifier4.Add(new DrawingObject(2, ix));
            ix = drwList4.Add(new Line(0.0 - (B3Length - num43 - num91), 0.0, 0.0 - num46 + num43, 0.0, 1));
            _ = objIdentifier4.Add(new DrawingObject(2, ix));
        }

        public static void CalculatePlaneConnection(double ADiamater, double ALength, double k1, double B1Diameter, double B1Thick, double B1Length, double B1Aci, double B2Diameter, double B2Thick, double B2Length, double B2Aci, double B3Diameter, double B3Thick, double B3Length, double B3Aci, double digerAcigelen, ArrayList drwList, ArrayList objIdentifier, ArrayList drwList2, ArrayList objIdentifier2, ArrayList drwList3, ArrayList objIdentifier3, ArrayList drwList4, ArrayList objIdentifier4)
        {
            double num = ADiamater / 2.0;
            double num2 = (B1Diameter / 2.0) - B1Thick;
            double num3 = B1Diameter / 2.0;
            double num4 = (B2Diameter / 2.0) - B2Thick;
            double num5 = B2Diameter / 2.0;
            double num6 = (B3Diameter / 2.0) - B3Thick;
            double num7 = B3Diameter / 2.0;
            double num8 = ALength - k1;
            double num10 = 90.0 - B1Aci;
            double num11 = 90.0 - B2Aci;
            double num12 = 90.0 - B3Aci;
            double num13 = 0.0;
            double num14;
            double num16;
            double num20 = 90.0 - (B2Aci - B1Aci);
            double num22 = 90.0 - (B3Aci - B2Aci);
            double num26;
            double num28;
            double num31;
            double num32;
            double startX = 0.0;
            double startY = 0.0;
            double num37 = 0.0174532925;
            double num38;
            double num39;
            double num40;
            double num41;
            double num42 = num * Math.Atan(num3 / num / Math.Sqrt(1.0 - (num3 / num * (num3 / num))));
            num38 = num * Math.Sin(0.0 / num);
            num40 = Math.Sqrt(Math.Abs((num3 * num3) - (num38 * num38)));
            num26 = (num * Math.Cos(0.0 / num) * Math.Tan(num10 * num37)) - (1.0 / Math.Cos(num10 * num37) * num40);
            num41 = num42 / 360.0;
            int ix;
            for (num31 = -1.0 * num42; num31 <= num42; num31 += num41)
            {
                num38 = num * Math.Sin(num31 / num);
                num40 = Math.Sqrt(Math.Abs((num3 * num3) - (num38 * num38)));
                num32 = (num * Math.Cos(num31 / num) * Math.Tan(num10 * num37)) + (1.0 / Math.Cos(num10 * num37) * num40);
                if (num31 != -1.0 * num42)
                {
                    ix = drwList.Add(new Line(startX, startY, num32 - k1, num31 + (Math.PI * 2.0 * num / 2.0), 2));
                    _ = objIdentifier.Add(new DrawingObject(2, ix));
                }
                startX = num32 - k1;
                startY = num31 + (Math.PI * 2.0 * num / 2.0);
            }
            for (num31 = 1.0 * num42; num31 >= -1.0 * num42; num31 -= num41)
            {
                num38 = num * Math.Sin(num31 / num);
                num40 = Math.Sqrt(Math.Abs((num3 * num3) - (num38 * num38)));
                num32 = (num * Math.Cos(num31 / num) * Math.Tan(num10 * num37)) - (1.0 / Math.Cos(num10 * num37) * num40);
                ix = drwList.Add(new Line(startX, startY, num32 - k1, num31 + (Math.PI * 2.0 * num / 2.0), 2));
                _ = objIdentifier.Add(new DrawingObject(2, ix));
                startX = num32 - k1;
                startY = num31 + (Math.PI * 2.0 * num / 2.0);
            }
            num31 = -1.0 * num42;
            num38 = num * Math.Sin(num31 / num);
            num40 = Math.Sqrt(Math.Abs((num3 * num3) - (num38 * num38)));
            num32 = (num * Math.Cos(num31 / num) * Math.Tan(num10 * num37)) - (1.0 / Math.Cos(num10 * num37) * num40);
            ix = drwList.Add(new Line(startX, startY, num32 - k1, num31 + (Math.PI * 2.0 * num / 2.0), 2));
            _ = objIdentifier.Add(new DrawingObject(2, ix));
            num42 = num * Math.Atan(num5 / num / Math.Sqrt(1.0 - (num5 / num * (num5 / num))));
            num38 = num * Math.Sin(0.0 / num);
            num40 = Math.Sqrt(Math.Abs((num5 * num5) - (num38 * num38)));
            num28 = (num * Math.Cos(0.0 / num) * Math.Tan(num11 * num37)) - (1.0 / Math.Cos(num11 * num37) * num40);
            num41 = num42 / 360.0;
            for (num31 = -1.0 * num42; num31 <= num42; num31 += num41)
            {
                num38 = num * Math.Sin(num31 / num);
                num40 = Math.Sqrt(Math.Abs((num5 * num5) - (num38 * num38)));
                num32 = (num * Math.Cos(num31 / num) * Math.Tan(num11 * num37)) + (1.0 / Math.Cos(num11 * num37) * num40);
                if (num31 != -1.0 * num42)
                {
                    ix = drwList.Add(new Line(startX, startY, num32 - k1, num31 + (Math.PI * 2.0 * num / 2.0), 3));
                    _ = objIdentifier.Add(new DrawingObject(2, ix));
                }
                startX = num32 - k1;
                startY = num31 + (Math.PI * 2.0 * num / 2.0);
            }
            for (num31 = 1.0 * num42; num31 >= -1.0 * num42; num31 -= num41)
            {
                num38 = num * Math.Sin(num31 / num);
                num40 = Math.Sqrt(Math.Abs((num5 * num5) - (num38 * num38)));
                num32 = (num * Math.Cos(num31 / num) * Math.Tan(num11 * num37)) - (1.0 / Math.Cos(num11 * num37) * num40);
                if (num31 == 0.0)
                {
                    num28 = num32;
                }
                ix = drwList.Add(new Line(startX, startY, num32 - k1, num31 + (Math.PI * 2.0 * num / 2.0), 3));
                _ = objIdentifier.Add(new DrawingObject(2, ix));
                startX = num32 - k1;
                startY = num31 + (Math.PI * 2.0 * num / 2.0);
            }
            num31 = -1.0 * num42;
            num38 = num * Math.Sin(num31 / num);
            num40 = Math.Sqrt(Math.Abs((num5 * num5) - (num38 * num38)));
            num32 = (num * Math.Cos(num31 / num) * Math.Tan(num11 * num37)) - (1.0 / Math.Cos(num11 * num37) * num40);
            ix = drwList.Add(new Line(startX, startY, num32 - k1, num31 + (Math.PI * 2.0 * num / 2.0), 3));
            _ = objIdentifier.Add(new DrawingObject(2, ix));
            num42 = num * Math.Atan(num7 / num / Math.Sqrt(1.0 - (num7 / num * (num7 / num))));
            num38 = num * Math.Sin(0.0 / num);
            _ = Math.Sqrt(Math.Abs((num7 * num7) - (num38 * num38)));
            num41 = num42 / 360.0;
            for (num31 = -1.0 * num42; num31 <= num42; num31 += num41)
            {
                num38 = num * Math.Sin(num31 / num);
                num40 = Math.Sqrt(Math.Abs((num7 * num7) - (num38 * num38)));
                num32 = (num * Math.Cos(num31 / num) * Math.Tan(num12 * num37)) + (1.0 / Math.Cos(num12 * num37) * num40);
                if (num31 != -1.0 * num42)
                {
                    ix = drwList.Add(new Line(startX, startY, num32 - k1, num31 + (Math.PI * 2.0 * num / 2.0), 4));
                    _ = objIdentifier.Add(new DrawingObject(2, ix));
                }
                startX = num32 - k1;
                startY = num31 + (Math.PI * 2.0 * num / 2.0);
            }
            for (num31 = 1.0 * num42; num31 >= -1.0 * num42; num31 -= num41)
            {
                num38 = num * Math.Sin(num31 / num);
                num40 = Math.Sqrt(Math.Abs((num7 * num7) - (num38 * num38)));
                num32 = (num * Math.Cos(num31 / num) * Math.Tan(num12 * num37)) - (1.0 / Math.Cos(num12 * num37) * num40);
                if (num31 == 0.0)
                {
                }
                ix = drwList.Add(new Line(startX, startY, num32 - k1, num31 + (Math.PI * 2.0 * num / 2.0), 4));
                _ = objIdentifier.Add(new DrawingObject(2, ix));
                startX = num32 - k1;
                startY = num31 + (Math.PI * 2.0 * num / 2.0);
            }
            num31 = -1.0 * num42;
            num38 = num * Math.Sin(num31 / num);
            num40 = Math.Sqrt(Math.Abs((num7 * num7) - (num38 * num38)));
            num32 = (num * Math.Cos(num31 / num) * Math.Tan(num12 * num37)) - (1.0 / Math.Cos(num12 * num37) * num40);
            ix = drwList.Add(new Line(startX, startY, num32 - k1, num31 + (Math.PI * 2.0 * num / 2.0), 4));
            _ = objIdentifier.Add(new DrawingObject(2, ix));
            ix = drwList.Add(new Line(0.0, 0.0, 0.0, Math.PI * 2.0 * num, 1));
            _ = objIdentifier.Add(new DrawingObject(2, ix));
            ix = drwList.Add(new Line(0.0, Math.PI * 2.0 * num, 0.0 - k1 - num8, Math.PI * 2.0 * num, 1));
            _ = objIdentifier.Add(new DrawingObject(2, ix));
            ix = drwList.Add(new Line(0.0 - k1 - num8, Math.PI * 2.0 * num, 0.0 - k1 - num8, 0.0, 0));
            _ = objIdentifier.Add(new DrawingObject(2, ix));
            ix = drwList.Add(new Line(0.0 - k1 - num8, 0.0, 0.0, 0.0, 1));
            _ = objIdentifier.Add(new DrawingObject(2, ix));
            startY = 0.0;
            startX = 0.0;
            double num43 = 0.0;
            double num46 = 0.0;
            double num49;
            double num52;
            _ = Math.PI * 2.0 * num2;
            _ = Math.PI * 2.0 * num2;
            _ = Math.PI * 2.0 * num4;
            _ = Math.PI * 2.0 * num6;
            double num69;
            double num71;
            double num73 = ADiamater / 2.0;
            double num74 = B1Diameter / 2.0;
            double num54 = 2.0 * num74 * Math.PI;
            double num75 = num10;
            double num76 = 90.0 - (B1Aci - digerAcigelen);
            double num77 = B2Diameter;
            double num78 = B1Diameter;
            if (B1Diameter > B2Diameter)
            {
                num78 = B2Diameter;
                num77 = B1Diameter;
            }
            num78 /= 2.0;
            num77 /= 2.0;
            double num79 = num20;
            _ = 2.0 * num78 * Math.PI;
            double num81 = B1Diameter;
            double num82 = B3Diameter;
            if (B3Diameter > B1Diameter)
            {
                num82 = B1Diameter;
                num81 = B3Diameter;
            }
            num82 /= 2.0;
            num81 /= 2.0;
            double num83 = 90.0 - (B3Aci - B1Aci);
            _ = 2.0 * num82 * Math.PI;
            num41 = num54 / 720.0;
            num42 = num77 * Math.Atan(num78 / num77 / Math.Sqrt(Math.Abs(1.0 - (num78 / num77 * (num78 / num77)))));
            double num86;
            double num87 = num81 * Math.Atan(num82 / num81 / Math.Sqrt(Math.Abs(1.0 - (num82 / num81 * (num82 / num81)))));
            double num88 = num54 / 4.0 * 3.0;
            num71 = 0.0 - num42;
            double num90 = 0.0 - num87;
            for (num31 = 0.0; num31 <= num54; num31 += num41)
            {
                num52 = num74 * Math.Cos(num31 / num74);
                num39 = num74 * Math.Sin(num31 / num74);
                num40 = Math.Sqrt((num73 * num73) - (num52 * num52));
                num13 = (num39 * Math.Tan(num75 * num37)) + (1.0 / Math.Cos(num75 * num37) * num40);
                if (B1Diameter > B2Diameter)
                {
                    if (num28 <= num26 && num31 >= num88 - num42 && num31 <= num88 + num42)
                    {
                        num38 = num77 * Math.Sin(num71 / num77);
                        num40 = Math.Sqrt(Math.Abs((num78 * num78) - (num38 * num38)));
                        num14 = (num77 * Math.Cos(num71 / num77) * Math.Tan(num79 * num37)) + (1.0 / Math.Cos(num79 * num37) * num40);
                        if (num13 <= num14)
                        {
                            num13 = num14;
                        }
                        num71 += num41;
                    }
                }
                else
                {
                    num52 = num78 * Math.Cos(num31 / num78);
                    num39 = num78 * Math.Sin(num31 / num78);
                    num40 = Math.Sqrt((num77 * num77) - (num52 * num52));
                    num14 = (num39 * Math.Tan((0.0 - num79) * num37)) + (1.0 / Math.Cos((0.0 - num79) * num37) * num40);
                    if (num13 <= num14)
                    {
                        num13 = num14;
                    }
                }
                if (B1Diameter > B3Diameter)
                {
                    if (num31 >= num88 - num87 && num31 <= num88 + num87)
                    {
                        num38 = num81 * Math.Sin(num90 / num81);
                        num40 = Math.Sqrt(Math.Abs((num82 * num82) - (num38 * num38)));
                        num14 = (num81 * Math.Cos(num90 / num81) * Math.Tan(num83 * num37)) + (1.0 / Math.Cos(num83 * num37) * num40);
                        if (num13 <= num14)
                        {
                            num13 = num14;
                        }
                        num90 += num41;
                    }
                }
                else
                {
                    num52 = num82 * Math.Cos(num31 / num82);
                    num39 = num82 * Math.Sin(num31 / num82);
                    num40 = Math.Sqrt((num81 * num81) - (num52 * num52));
                    num16 = (num39 * Math.Tan((0.0 - num83) * num37)) + (1.0 / Math.Cos((0.0 - num83) * num37) * num40);
                    if (num13 <= num16)
                    {
                        num13 = num16;
                    }
                }
                if (num31 == 0.0)
                {
                    num46 = num43 = num13;
                }
                else if (num13 < num43)
                {
                    num43 = num13;
                }
            }
            num49 = num13;
            num71 = 0.0 - num42;
            num90 = 0.0 - num87;
            for (num31 = 0.0; num31 <= num54; num31 += num41)
            {
                num52 = num74 * Math.Cos(num31 / num74);
                num39 = num74 * Math.Sin(num31 / num74);
                num40 = Math.Sqrt((num73 * num73) - (num52 * num52));
                num13 = (num39 * Math.Tan(num75 * num37)) + (1.0 / Math.Cos(num75 * num37) * num40);
                if (B1Diameter > B2Diameter)
                {
                    if (num28 <= num26 && num31 >= num88 - num42 && num31 <= num88 + num42)
                    {
                        num38 = num77 * Math.Sin(num71 / num77);
                        num40 = Math.Sqrt(Math.Abs((num78 * num78) - (num38 * num38)));
                        num14 = (num77 * Math.Cos(num71 / num77) * Math.Tan(num79 * num37)) + (1.0 / Math.Cos(num79 * num37) * num40);
                        if (num13 <= num14)
                        {
                            num13 = num14;
                        }
                        num71 += num41;
                    }
                }
                else
                {
                    num52 = num78 * Math.Cos(num31 / num78);
                    num39 = num78 * Math.Sin(num31 / num78);
                    num40 = Math.Sqrt((num77 * num77) - (num52 * num52));
                    num14 = (num39 * Math.Tan((0.0 - num79) * num37)) + (1.0 / Math.Cos((0.0 - num79) * num37) * num40);
                    if (num13 <= num14)
                    {
                        num13 = num14;
                    }
                }
                if (B1Diameter > B3Diameter)
                {
                    if (num31 >= num88 - num87 && num31 <= num88 + num87)
                    {
                        num38 = num81 * Math.Sin(num90 / num81);
                        num40 = Math.Sqrt(Math.Abs((num82 * num82) - (num38 * num38)));
                        num14 = (num81 * Math.Cos(num90 / num81) * Math.Tan(num83 * num37)) + (1.0 / Math.Cos(num83 * num37) * num40);
                        if (num13 <= num14)
                        {
                            num13 = num14;
                        }
                        num90 += num41;
                    }
                }
                else
                {
                    num52 = num82 * Math.Cos(num31 / num82);
                    num39 = num82 * Math.Sin(num31 / num82);
                    num40 = Math.Sqrt((num81 * num81) - (num52 * num52));
                    num16 = (num39 * Math.Tan((0.0 - num83) * num37)) + (1.0 / Math.Cos((0.0 - num83) * num37) * num40);
                    if (num13 <= num16)
                    {
                        num13 = num16;
                    }
                }
                if (num31 != 0.0)
                {
                    ix = drwList2.Add(new Line(startY, startX, 0.0 - num13 + num43, num31, 2));
                    _ = objIdentifier2.Add(new DrawingObject(2, ix));
                }
                startX = num31;
                startY = 0.0 - num13 + num43;
            }
            double num91 = 0.0;
            double num92;
            double num93;
            num86 = Math.PI * 2.0 * num74 / 360.0;
            num69 = 0.0;
            for (num31 = 90.0; num31 <= 450.0; num31 += 10.0)
            {
                num93 = num31 * 0.0174532925;
                num13 = 1.0 * (num74 * Math.Cos(num93)) * Math.Tan(num76 * 0.0174532925);
                if (num31 != 90.0)
                {
                    ix = drwList2.Add(new Line(startY, startX, num13 - B1Length + num43, num69 * num86, 2));
                    _ = objIdentifier2.Add(new DrawingObject(2, ix));
                }
                else
                {
                    num91 = num13;
                }
                startX = num69 * num86;
                startY = num13 - B1Length + num43;
                num69 += 10.0;
            }
            num92 = num13;
            ix = drwList2.Add(new Line(0.0 - num49 + num43, num54, 0.0 - (B1Length - num43 - num92), num54, 1));
            _ = objIdentifier2.Add(new DrawingObject(2, ix));
            ix = drwList2.Add(new Line(0.0 - (B1Length - num43 - num91), 0.0, 0.0 - num46 + num43, 0.0, 1));
            _ = objIdentifier2.Add(new DrawingObject(2, ix));
            num73 = ADiamater / 2.0;
            num74 = B2Diameter / 2.0;
            num54 = 2.0 * num74 * Math.PI;
            num75 = num11;
            num76 = 90.0 - (B2Aci - digerAcigelen);
            num77 = B2Diameter;
            num78 = B1Diameter;
            if (B1Diameter > B2Diameter)
            {
                num78 = B2Diameter;
                num77 = B1Diameter;
            }
            num78 /= 2.0;
            num77 /= 2.0;
            num79 = num20;
            _ = 2.0 * num78 * Math.PI;
            num81 = B2Diameter;
            num82 = B3Diameter;
            if (B3Diameter > B2Diameter)
            {
                num82 = B2Diameter;
                num81 = B3Diameter;
            }
            num82 /= 2.0;
            num81 /= 2.0;
            num83 = num22;
            _ = 2.0 * num82 * Math.PI;
            num41 = num54 / 720.0;
            num42 = num77 * Math.Atan(num78 / num77 / Math.Sqrt(Math.Abs(1.0 - (num78 / num77 * (num78 / num77)))));
            num87 = num81 * Math.Atan(num82 / num81 / Math.Sqrt(Math.Abs(1.0 - (num82 / num81 * (num82 / num81)))));
            num86 = num54 / 4.0;
            num88 = num54 / 4.0 * 3.0;
            num71 = 0.0 - num42;
            num90 = 0.0 - num87;
            for (num31 = 0.0; num31 <= num54; num31 += num41)
            {
                num52 = num74 * Math.Cos(num31 / num74);
                num39 = num74 * Math.Sin(num31 / num74);
                num40 = Math.Sqrt((num73 * num73) - (num52 * num52));
                num13 = (num39 * Math.Tan(num75 * num37)) + (1.0 / Math.Cos(num75 * num37) * num40);
                if (B2Diameter > B1Diameter)
                {
                    if (num31 >= num86 - num42 && num31 <= num86 + num42)
                    {
                        num38 = num77 * Math.Sin(num71 / num77);
                        num40 = Math.Sqrt(Math.Abs((num78 * num78) - (num38 * num38)));
                        num14 = (num77 * Math.Cos(num71 / num77) * Math.Tan(num79 * num37)) + (1.0 / Math.Cos(num79 * num37) * num40);
                        if (num13 <= num14)
                        {
                            num13 = num14;
                        }
                        num71 += num41;
                    }
                }
                else
                {
                    num52 = num78 * Math.Cos(num31 / num78);
                    num39 = num78 * Math.Sin(num31 / num78);
                    num40 = Math.Sqrt((num77 * num77) - (num52 * num52));
                    num14 = (num39 * Math.Tan(num79 * num37)) + (1.0 / Math.Cos(num79 * num37) * num40);
                    if (num13 <= num14)
                    {
                        num13 = num14;
                    }
                }
                if (B2Diameter > B3Diameter)
                {
                    if (num31 >= num88 - num87 && num31 <= num88 + num87)
                    {
                        num38 = num81 * Math.Sin(num90 / num81);
                        num40 = Math.Sqrt(Math.Abs((num82 * num82) - (num38 * num38)));
                        num14 = (num81 * Math.Cos(num90 / num81) * Math.Tan(num83 * num37)) + (1.0 / Math.Cos(num83 * num37) * num40);
                        if (num13 <= num14)
                        {
                            num13 = num14;
                        }
                        num90 += num41;
                    }
                }
                else
                {
                    num52 = num82 * Math.Cos(num31 / num82);
                    num39 = num82 * Math.Sin(num31 / num82);
                    num40 = Math.Sqrt((num81 * num81) - (num52 * num52));
                    num16 = (num39 * Math.Tan((0.0 - num83) * num37)) + (1.0 / Math.Cos((0.0 - num83) * num37) * num40);
                    if (num13 <= num16)
                    {
                        num13 = num16;
                    }
                }
                if (num31 == 0.0)
                {
                    num46 = num43 = num13;
                }
                else if (num13 < num43)
                {
                    num43 = num13;
                }
            }
            num49 = num13;
            num71 = 0.0 - num42;
            num90 = 0.0 - num87;
            for (num31 = 0.0; num31 <= num54; num31 += num41)
            {
                num52 = num74 * Math.Cos(num31 / num74);
                num39 = num74 * Math.Sin(num31 / num74);
                num40 = Math.Sqrt((num73 * num73) - (num52 * num52));
                num13 = (num39 * Math.Tan(num75 * num37)) + (1.0 / Math.Cos(num75 * num37) * num40);
                if (B2Diameter > B1Diameter)
                {
                    if (num31 >= num86 - num42 && num31 <= num86 + num42)
                    {
                        num38 = num77 * Math.Sin(num71 / num77);
                        num40 = Math.Sqrt(Math.Abs((num78 * num78) - (num38 * num38)));
                        num14 = (num77 * Math.Cos(num71 / num77) * Math.Tan(num79 * num37)) + (1.0 / Math.Cos(num79 * num37) * num40);
                        if (num13 <= num14)
                        {
                            num13 = num14;
                        }
                        num71 += num41;
                    }
                }
                else
                {
                    num52 = num78 * Math.Cos(num31 / num78);
                    num39 = num78 * Math.Sin(num31 / num78);
                    num40 = Math.Sqrt((num77 * num77) - (num52 * num52));
                    num14 = (num39 * Math.Tan(num79 * num37)) + (1.0 / Math.Cos(num79 * num37) * num40);
                    if (num13 <= num14)
                    {
                        num13 = num14;
                    }
                }
                if (B2Diameter > B3Diameter)
                {
                    if (num31 >= num88 - num87 && num31 <= num88 + num87)
                    {
                        num38 = num81 * Math.Sin(num90 / num81);
                        num40 = Math.Sqrt(Math.Abs((num82 * num82) - (num38 * num38)));
                        num14 = (num81 * Math.Cos(num90 / num81) * Math.Tan(num83 * num37)) + (1.0 / Math.Cos(num83 * num37) * num40);
                        if (num13 <= num14)
                        {
                            num13 = num14;
                        }
                        num90 += num41;
                    }
                }
                else
                {
                    num52 = num82 * Math.Cos(num31 / num82);
                    num39 = num82 * Math.Sin(num31 / num82);
                    num40 = Math.Sqrt((num81 * num81) - (num52 * num52));
                    num16 = (num39 * Math.Tan((0.0 - num83) * num37)) + (1.0 / Math.Cos((0.0 - num83) * num37) * num40);
                    if (num13 <= num16)
                    {
                        num13 = num16;
                    }
                }
                if (num31 != 0.0)
                {
                    ix = drwList3.Add(new Line(startY, startX, 0.0 - num13 + num43, num31, 3));
                    _ = objIdentifier3.Add(new DrawingObject(2, ix));
                }
                startX = num31;
                startY = 0.0 - num13 + num43;
            }
            num91 = 0.0;
            num86 = Math.PI * 2.0 * num74 / 360.0;
            num69 = 0.0;
            for (num31 = 90.0; num31 <= 450.0; num31 += 10.0)
            {
                num93 = num31 * 0.0174532925;
                num13 = 1.0 * (num74 * Math.Cos(num93)) * Math.Tan(num76 * 0.0174532925);
                if (num31 != 90.0)
                {
                    ix = drwList3.Add(new Line(startY, startX, num13 - B2Length + num43, num69 * num86, 2));
                    _ = objIdentifier3.Add(new DrawingObject(2, ix));
                }
                else
                {
                    num91 = num13;
                }
                startX = num69 * num86;
                startY = num13 - B2Length + num43;
                num69 += 10.0;
            }
            num92 = num13;
            ix = drwList3.Add(new Line(0.0 - num49 + num43, num54, 0.0 - (B2Length - num43 - num92), num54, 1));
            _ = objIdentifier3.Add(new DrawingObject(2, ix));
            ix = drwList3.Add(new Line(0.0 - (B2Length - num43 - num91), 0.0, 0.0 - num46 + num43, 0.0, 1));
            _ = objIdentifier3.Add(new DrawingObject(2, ix));
            num73 = ADiamater / 2.0;
            num74 = B3Diameter / 2.0;
            num54 = 2.0 * num74 * Math.PI;
            num75 = num12;
            num76 = 90.0 - (B3Aci - digerAcigelen);
            num77 = B3Diameter;
            num78 = B2Diameter;
            if (B2Diameter > B3Diameter)
            {
                num78 = B3Diameter;
                num77 = B2Diameter;
            }
            num78 /= 2.0;
            num77 /= 2.0;
            num79 = num22;
            _ = 2.0 * num78 * Math.PI;
            num81 = B3Diameter;
            num82 = B1Diameter;
            if (B1Diameter > B3Diameter)
            {
                num82 = B3Diameter;
                num81 = B1Diameter;
            }
            num82 /= 2.0;
            num81 /= 2.0;
            num83 = 90.0 - (B3Aci - B1Aci);
            _ = 2.0 * num82 * Math.PI;
            num41 = num54 / 720.0;
            num42 = num77 * Math.Atan(num78 / num77 / Math.Sqrt(Math.Abs(1.0 - (num78 / num77 * (num78 / num77)))));
            num87 = num81 * Math.Atan(num82 / num81 / Math.Sqrt(Math.Abs(1.0 - (num82 / num81 * (num82 / num81)))));
            num86 = num54 / 4.0;
            num88 = num54 / 4.0 * 3.0;
            num71 = 0.0 - num42;
            num90 = 0.0 - num87;
            for (num31 = 0.0; num31 <= num54; num31 += num41)
            {
                num52 = num74 * Math.Cos(num31 / num74);
                num39 = num74 * Math.Sin(num31 / num74);
                num40 = Math.Sqrt((num73 * num73) - (num52 * num52));
                num13 = (num39 * Math.Tan(num75 * num37)) + (1.0 / Math.Cos(num75 * num37) * num40);
                if (B3Diameter > B2Diameter)
                {
                    if (num31 >= num86 - num42 && num31 <= num86 + num42)
                    {
                        num38 = num77 * Math.Sin(num71 / num77);
                        num40 = Math.Sqrt(Math.Abs((num78 * num78) - (num38 * num38)));
                        num14 = (num77 * Math.Cos(num71 / num77) * Math.Tan(num79 * num37)) + (1.0 / Math.Cos(num79 * num37) * num40);
                        if (num13 <= num14)
                        {
                            num13 = num14;
                        }
                        num71 += num41;
                    }
                }
                else
                {
                    num52 = num78 * Math.Cos(num31 / num78);
                    num39 = num78 * Math.Sin(num31 / num78);
                    num40 = Math.Sqrt((num77 * num77) - (num52 * num52));
                    num14 = (num39 * Math.Tan(num79 * num37)) + (1.0 / Math.Cos(num79 * num37) * num40);
                    if (num13 <= num14)
                    {
                        num13 = num14;
                    }
                }
                if (B3Diameter > B1Diameter)
                {
                    if (num31 >= num88 - num87 && num31 <= num88 + num87)
                    {
                        num38 = num81 * Math.Sin(num90 / num81);
                        num40 = Math.Sqrt(Math.Abs((num82 * num82) - (num38 * num38)));
                        num14 = (num81 * Math.Cos(num90 / num81) * Math.Tan(num83 * num37)) + (1.0 / Math.Cos(num83 * num37) * num40);
                        if (num13 <= num14)
                        {
                            num13 = num14;
                        }
                        num90 += num41;
                    }
                }
                else
                {
                    num52 = num82 * Math.Cos(num31 / num82);
                    num39 = num82 * Math.Sin(num31 / num82);
                    num40 = Math.Sqrt((num81 * num81) - (num52 * num52));
                    num16 = (num39 * Math.Tan(num83 * num37)) + (1.0 / Math.Cos(num83 * num37) * num40);
                    if (num13 <= num16)
                    {
                        num13 = num16;
                    }
                }
                if (num31 == 0.0)
                {
                    num46 = num43 = num13;
                }
                else if (num13 < num43)
                {
                    num43 = num13;
                }
            }
            num49 = num13;
            num71 = 0.0 - num42;
            num90 = 0.0 - num87;
            for (num31 = 0.0; num31 <= num54; num31 += num41)
            {
                num52 = num74 * Math.Cos(num31 / num74);
                num39 = num74 * Math.Sin(num31 / num74);
                num40 = Math.Sqrt((num73 * num73) - (num52 * num52));
                num13 = (num39 * Math.Tan(num75 * num37)) + (1.0 / Math.Cos(num75 * num37) * num40);
                if (B3Diameter > B2Diameter)
                {
                    if (num31 >= num86 - num42 && num31 <= num86 + num42)
                    {
                        num38 = num77 * Math.Sin(num71 / num77);
                        num40 = Math.Sqrt(Math.Abs((num78 * num78) - (num38 * num38)));
                        num14 = (num77 * Math.Cos(num71 / num77) * Math.Tan(num79 * num37)) + (1.0 / Math.Cos(num79 * num37) * num40);
                        if (num13 <= num14)
                        {
                            num13 = num14;
                        }
                        num71 += num41;
                    }
                }
                else
                {
                    num52 = num78 * Math.Cos(num31 / num78);
                    num39 = num78 * Math.Sin(num31 / num78);
                    num40 = Math.Sqrt((num77 * num77) - (num52 * num52));
                    num14 = (num39 * Math.Tan(num79 * num37)) + (1.0 / Math.Cos(num79 * num37) * num40);
                    if (num13 <= num14)
                    {
                        num13 = num14;
                    }
                }
                if (B3Diameter > B1Diameter)
                {
                    if (num31 >= num88 - num87 && num31 <= num88 + num87)
                    {
                        num38 = num81 * Math.Sin(num90 / num81);
                        num40 = Math.Sqrt(Math.Abs((num82 * num82) - (num38 * num38)));
                        num14 = (num81 * Math.Cos(num90 / num81) * Math.Tan(num83 * num37)) + (1.0 / Math.Cos(num83 * num37) * num40);
                        if (num13 <= num14)
                        {
                            num13 = num14;
                        }
                        num90 += num41;
                    }
                }
                else
                {
                    num52 = num82 * Math.Cos(num31 / num82);
                    num39 = num82 * Math.Sin(num31 / num82);
                    num40 = Math.Sqrt((num81 * num81) - (num52 * num52));
                    num16 = (num39 * Math.Tan(num83 * num37)) + (1.0 / Math.Cos(num83 * num37) * num40);
                    if (num13 <= num16)
                    {
                        num13 = num16;
                    }
                }
                if (num31 != 0.0)
                {
                    ix = drwList4.Add(new Line(startY, startX, 0.0 - num13 + num43, num31, 4));
                    _ = objIdentifier4.Add(new DrawingObject(2, ix));
                }
                startX = num31;
                startY = 0.0 - num13 + num43;
            }
            num91 = 0.0;
            num86 = Math.PI * 2.0 * num74 / 360.0;
            num69 = 0.0;
            for (num31 = 90.0; num31 <= 450.0; num31 += 10.0)
            {
                num93 = num31 * 0.0174532925;
                num13 = 1.0 * (num74 * Math.Cos(num93)) * Math.Tan(num76 * 0.0174532925);
                if (num31 != 90.0)
                {
                    ix = drwList4.Add(new Line(startY, startX, num13 - B3Length + num43, num69 * num86, 2));
                    _ = objIdentifier4.Add(new DrawingObject(2, ix));
                }
                else
                {
                    num91 = num13;
                }
                startX = num69 * num86;
                startY = num13 - B3Length + num43;
                num69 += 10.0;
            }
            num92 = num13;
            ix = drwList4.Add(new Line(0.0 - num49 + num43, num54, 0.0 - (B3Length - num43 - num92), num54, 1));
            _ = objIdentifier4.Add(new DrawingObject(2, ix));
            ix = drwList4.Add(new Line(0.0 - (B3Length - num43 - num91), 0.0, 0.0 - num46 + num43, 0.0, 1));
            _ = objIdentifier4.Add(new DrawingObject(2, ix));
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
