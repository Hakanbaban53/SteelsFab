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

        public Envelope(int int_0, int int_1, int int_2, int int_3)
        {
            X1 = int_0;
            Y1 = int_1;
            X2 = int_2;
            Y2 = int_3;
        }

        public Envelope(double double_4, double double_5, double double_6, double double_7)
        {
            X1 = double_4;
            Y1 = double_5;
            X2 = double_6;
            Y2 = double_7;
        }

        public Envelope(Envelope envelope_0)
            : this(envelope_0.X1, envelope_0.Y1, envelope_0.X2, envelope_0.Y2)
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

        public void Offset(double double_4, double double_5)
        {
            X1 += double_4;
            Y1 += double_5;
            X2 += double_4;
            Y2 += double_5;
        }
    }
}
