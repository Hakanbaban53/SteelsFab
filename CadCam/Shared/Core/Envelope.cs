using System;

namespace SteelsFab.CadCam.Shared.Core
{
    internal class Envelope
    {
        internal double Area => (X2 - X1) * (Y2 - Y1);

        internal double Margin => X2 - X1 + (Y2 - Y1);

        public double X1 { get; private set; }

        public double Y1 { get; private set; }

        public double X2 { get; private set; }

        public double Y2 { get; private set; }

        internal Envelope()
        {
        }

        public Envelope(int x1, int y1, int x2, int y2)
        {
            X1 = x1;
            Y1 = y1;
            X2 = x2;
            Y2 = y2;
        }

        public Envelope(double x1, double y1, double x2, double y2)
        {
            X1 = x1;
            Y1 = y1;
            X2 = x2;
            Y2 = y2;
        }

        public Envelope(Envelope other)
            : this((other ?? throw new ArgumentNullException(nameof(other))).X1, other.Y1, other.X2, other.Y2)
        {
        }

        internal void Extend(Envelope other)
        {
            X1 = Math.Min(X1, other.X1);
            Y1 = Math.Min(Y1, other.Y1);
            X2 = Math.Max(X2, other.X2);
            Y2 = Math.Max(Y2, other.Y2);
        }

        public override string ToString()
        {
            return $"({X1},{Y1}) | ({X2},{Y2})";
        }

        internal bool Intersects(Envelope other)
        {
            return other.X1 <= X2 && other.Y1 <= Y2 && other.X2 >= X1 && other.Y2 >= Y1;
        }

        internal bool Contains(Envelope other)
        {
            return X1 <= other.X1 && Y1 <= other.Y1 && other.X2 <= X2 && other.Y2 <= Y2;
        }

        internal bool ContainsPoint(double x, double y, double tolerance)
        {
            return x >= X1 - tolerance && y >= Y1 - tolerance && x <= X2 + tolerance && y <= Y2 + tolerance;
        }

        public void Offset(double dx, double dy)
        {
            X1 += dx;
            Y1 += dy;
            X2 += dx;
            Y2 += dy;
        }
    }
}
