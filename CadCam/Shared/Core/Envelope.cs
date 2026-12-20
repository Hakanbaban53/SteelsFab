using System;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam
{
    public class Envelope
    {
        internal double Area => (X2 - X1) * (Y2 - Y1);

        internal double Margin => X2 - X1 + (Y2 - Y1);

        [field: CompilerGenerated]
        public double X1
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            private set;
        }

        [field: CompilerGenerated]
        public double Y1
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            private set;
        }

        [field: CompilerGenerated]
        public double X2
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            private set;
        }

        [field: CompilerGenerated]
        public double Y2
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            private set;
        }

        internal Envelope()
        {
        }

        public Envelope(int int0, int int1, int int2, int int3)
        {
            X1 = int0;
            Y1 = int1;
            X2 = int2;
            Y2 = int3;
        }

        public Envelope(double double4, double double5, double double6, double double7)
        {
            X1 = double4;
            Y1 = double5;
            X2 = double6;
            Y2 = double7;
        }

        public Envelope(Envelope envelope0)
            : this(envelope0.X1, envelope0.Y1, envelope0.X2, envelope0.Y2)
        {
        }

        internal void Extend(Envelope envelope_0)
        {
            X1 = Math.Min(X1, envelope_0.X1);
            Y1 = Math.Min(Y1, envelope_0.Y1);
            X2 = Math.Max(X2, envelope_0.X2);
            Y2 = Math.Max(Y2, envelope_0.Y2);
        }

        public override string ToString()
        {
            return $"({X1},{Y1}) | ({X2},{Y2})";
        }

        internal bool method_0(Envelope envelope_0)
        {
            return envelope_0.X1 <= X2 && envelope_0.Y1 <= Y2 && envelope_0.X2 >= X1 && envelope_0.Y2 >= Y1;
        }

        internal bool method_1(Envelope envelope_0)
        {
            return X1 <= envelope_0.X1 && Y1 <= envelope_0.Y1 && envelope_0.X2 <= X2 && envelope_0.Y2 <= Y2;
        }

        internal bool method_3(double double_4, double double_5, double double_6)
        {
            if (double_4 < X1 - double_6)
            {
                return false;
            }
            if (double_5 < Y1 - double_6)
            {
                return false;
            }
            return double_4 <= X2 + double_6 && double_5 <= Y2 + double_6;
        }

        public void Offset(double double4, double double5)
        {
            X1 += double4;
            Y1 += double5;
            X2 += double4;
            Y2 += double5;
        }
    }
}
